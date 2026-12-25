using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Connects LevelTesting to the current game code. Tests and tools use only LevelTesting, so a
// restructuring of the game replaces this file and leaves them unchanged.
public sealed class GameLevelAdapter : LevelTesting.IAdapter
{
    [InitializeOnLoadMethod]
    static void Register() => LevelTesting.Register(new GameLevelAdapter());

    public ILevelSession Load(string levelId) => new Session(LevelRegistry.Create(levelId), true);
    public ILevelSession Attach(Component level) => new Session((MovementCourse)level, false);

    public IMikaSession LoadGround(Rect[] solids) => new GroundSession(solids);

    static readonly ContactPoint2D[] contacts = new ContactPoint2D[8];
    static MikaState Read(CatController cat, Rigidbody2D body, BoxCollider2D shape, Func<Vector2, Vector2> toLevel)
    {
        bool left = false, right = false;
        int count = shape.GetContacts(contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.x > .7f) left = true;
            if (contacts[i].normal.x < -.7f) right = true;
        }
        return new MikaState(toLevel(body.position), toLevel(shape.bounds.min).y, body.linearVelocity, cat.Grounded, left, right);
    }

    sealed class GroundSession : IMikaSession
    {
        readonly GameObject root;
        readonly CatController cat;
        readonly Rigidbody2D body;
        readonly BoxCollider2D shape;
        readonly Action fixedUpdate;
        readonly SimulationMode2D previousMode;

        public float StepSeconds => Time.fixedDeltaTime;

        public GroundSession(Rect[] solids)
        {
            previousMode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;
            root = new GameObject("Test ground");
            foreach (var solid in solids)
            {
                var block = new GameObject("Solid");
                block.transform.SetParent(root.transform, false);
                block.transform.position = solid.center;
                block.AddComponent<BoxCollider2D>().size = solid.size;
            }
            var player = new GameObject("Mika");
            player.transform.SetParent(root.transform, false);
            body = player.AddComponent<Rigidbody2D>();
            shape = player.AddComponent<BoxCollider2D>();
            shape.size = new Vector2(.9f, MovementCourse.CatHeight);
            cat = player.AddComponent<CatController>();
            // Edit mode sends no Unity messages, so the session calls them itself.
            if (Application.isPlaying) cat.enabled = false; else Message("Awake")();
            fixedUpdate = Message("FixedUpdate");
            Physics2D.SyncTransforms();
        }

        Action Message(string name) => (Action)Delegate.CreateDelegate(typeof(Action), cat,
            typeof(CatController).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic));

        public void Move(float axis) => cat.Motion.SetMove(axis);
        public void PressJump() => cat.PressJump();
        public void ReleaseJump() => cat.Motion.ReleaseJump();
        public void PlaceMika(Vector2 position) { cat.RespawnAt(position); Physics2D.SyncTransforms(); }
        public void Step() { fixedUpdate(); root.scene.GetPhysicsScene2D().Simulate(StepSeconds); }
        public MikaState Mika => Read(cat, body, shape, position => position);

        public void Dispose()
        {
            Physics2D.simulationMode = previousMode;
            if (Application.isPlaying) { Object.Destroy(root); return; }
            // The controller created this material and would otherwise leave it behind in Edit mode.
            var material = shape.sharedMaterial;
            shape.sharedMaterial = null;
            Object.DestroyImmediate(material);
            Object.DestroyImmediate(root);
        }
    }

    sealed class Session : ILevelSession
    {
        readonly MovementCourse course;
        readonly bool owned;
        readonly CatController cat;
        readonly Rigidbody2D body;
        readonly BoxCollider2D shape;
        readonly WaterRecovery water;
        readonly MovingSupport[] supports;
        readonly SimulationMode2D previousMode;
        // The parts that would otherwise advance the level with the rendered frames.
        readonly List<Behaviour> frameDriven = new List<Behaviour>();

        public LevelDescription Description { get; }
        public float StepSeconds => Time.fixedDeltaTime;

        public Session(MovementCourse course, bool owned)
        {
            this.course = course; this.owned = owned;
            cat = course.Cat;
            body = cat.GetComponent<Rigidbody2D>();
            shape = cat.GetComponent<BoxCollider2D>();
            water = cat.GetComponent<WaterRecovery>();
            supports = course.GetComponentsInChildren<MovingSupport>();
            // Lifts register their rest position in Start, which otherwise waits for the first frame.
            foreach (var support in supports) support.SendMessage("Start");
            // Only the given input may move Mika, and only Step may advance the level: frames can pass
            // between two steps. Disabled parts still take the direct calls below. Disabling the cat also
            // stops Mika (CatController.OnDisable), and disabling the water ends a fall in progress.
            Freeze(cat.GetComponent<CatInput>());
            Freeze(cat); Freeze(water); Freeze(course); Freeze(course.CameraFollow);
            foreach (var support in supports) Freeze(support);
            foreach (var pickup in course.CuriosityPickups) Freeze(pickup);
            previousMode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;
            Physics2D.SyncTransforms();
            Description = Describe();
        }

        void Freeze(Behaviour part)
        {
            if (!part || !part.enabled) return;
            part.enabled = false;
            frameDriven.Add(part);
        }

        public void Move(float axis) => cat.Motion.SetMove(axis);
        public void PressJump() => cat.PressJump();
        public void ReleaseJump() => cat.Motion.ReleaseJump();
        public void TogglePause() => course.TogglePause();
        public void RetryCheckpoint() => course.RetryCheckpoint();
        public void RestartRun() { course.RestartRun(); Physics2D.SyncTransforms(); }
        public void StartAt(Vector2 position) { course.JumpTo(course.PointAt("Test start", position)); Physics2D.SyncTransforms(); }
        public void PlaceMika(Vector2 position) { cat.RespawnAt(course.transform.TransformPoint(position)); Physics2D.SyncTransforms(); }
        public void UseRandom(System.Random source) => water.SharkRolls = source;

        // The order of one frame in play: fixed updates, physics, updates, then the camera.
        public void Step()
        {
            float seconds = StepSeconds;
            foreach (var support in supports) support.SendMessage("FixedUpdate");
            cat.SendMessage("FixedUpdate");
            course.gameObject.scene.GetPhysicsScene2D().Simulate(seconds);
            // Scripted physics does not move the render transform that the camera follows.
            cat.transform.position = body.position;
            course.Advance(seconds);
            water.Advance(seconds);
            foreach (var pickup in course.CuriosityPickups) pickup.Advance(seconds);
            course.CameraFollow.Follow(seconds);
        }

        public MikaState Mika => Read(cat, body, shape, ToLevel);

        public RunState Run => new RunState(
            course.HasReachedExit ? RunPhase.Finished : cat.Recovering ? RunPhase.Recovering : RunPhase.Running,
            course.Run.Paused, course.Run.Checkpoint, course.Run.Retries, course.Run.ElapsedSeconds);

        public Rect CameraView
        {
            get
            {
                float height = 2 * course.View.orthographicSize, width = height * 16 / 9;
                Vector2 center = course.View.transform.position;
                Vector2 min = ToLevel(center - new Vector2(width, height) / 2), max = ToLevel(center + new Vector2(width, height) / 2);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
        }

        Vector2 ToLevel(Vector2 world) => course.transform.InverseTransformPoint(world);

        // Golden River's data is spread over several classes; this is the one place that collects it.
        LevelDescription Describe()
        {
            var main = MainRoutePlatforms();
            int ascent = MovementCourse.LevelOnePlatforms.Length, finale = ascent + MovementCourse.AscentPlatforms.Length;
            int upperStart = ascent + CaveRoute.EntranceIndex, upperEnd = ascent + CaveRoute.RejoinIndex;
            var checkpoints = MovementCourse.LevelOneCheckpointSpawns;
            var segments = new[] {
                new LevelSegment("approach", false, course.Run.Start, CaveRoute.Entrance, main.GetRange(0, upperStart)),
                new LevelSegment("upper route", false, CaveRoute.Entrance, CaveRoute.Rejoin, main.GetRange(upperStart, upperEnd - upperStart)),
                new LevelSegment("cave", true, CaveRoute.Entrance, CaveRoute.Rejoin, CavePlatforms(),
                    CaveTerrainLayout.Path().Select(point => new LevelWaypoint(CaveRoute.ToCourse(point), point.z > 0)).ToArray()),
                new LevelSegment("late ascent", false, CaveRoute.Rejoin, checkpoints[1], main.GetRange(upperEnd, finale - upperEnd)),
                new LevelSegment("finale", false, checkpoints[1], MovementCourse.LevelOneGateCenter, main.GetRange(finale, main.Count - finale))
            };
            var markers = course.GetComponentsInChildren<CheckpointMarker>();
            return new LevelDescription("golden-river", course.Run.Start, MovementCourse.LevelOneGateCenter, segments,
                checkpoints.Select((spawn, i) => new LevelCheckpoint(i + 1, spawn, markers[i].GetComponent<Collider2D>())).ToArray(),
                new[] {
                    new LevelHazard("river", position => CaveRoute.TouchesRiver(position, position)),
                    new LevelHazard("out of bounds", position => CaveRoute.ShouldRecover(position, position))
                },
                course.CuriosityPickups.Select(pickup => new LevelCuriosity(pickup.Definition.Id, pickup.Definition.Position,
                    pickup.GetComponent<Collider2D>(), () => pickup.State != CuriosityPickup.PickupState.Available)).ToArray());
        }

        List<LevelPlatform> MainRoutePlatforms()
        {
            // The level creates one object per platform in route order; at the cave's shores the
            // cave terrain is the solid ground instead.
            var objects = course.transform.Cast<Transform>()
                .Where(child => child.name == "Standable platform" || child.name == "Native shore contact registration").ToArray();
            var result = new List<LevelPlatform>();
            for (int i = 0; i < MovementCourse.CompletePlatforms.Length; i++)
            {
                var block = MovementCourse.CompletePlatforms[i];
                int ascent = i - MovementCourse.LevelOnePlatforms.Length, finale = ascent - MovementCourse.AscentPlatforms.Length;
                string name = finale >= 0 ? "Finale bank " + finale : ascent >= 0 ? "Ascent bank " + ascent : "Introduction bank " + i;
                var collider = objects[i].GetComponents<Collider2D>().FirstOrDefault(shape => shape.enabled) ?? CaveTerrain;
                var support = objects[i].GetComponent<MovingSupport>();
                var fixedTop = new Vector2(block.x, block.y + .75f);
                if (support)
                {
                    var mover = support.transform;
                    result.Add(new LevelPlatform(name, () => (Vector2)mover.localPosition + Vector2.up * .75f, block.z, collider, support.Period));
                }
                else result.Add(new LevelPlatform(name, () => fixedTop, block.z, collider));
            }
            return result;
        }

        Collider2D CaveTerrain => course.GetComponentInChildren<CaveEntryStudy>().TerrainCollider;

        LevelPlatform[] CavePlatforms()
        {
            LevelPlatform Platform(string name, float left, float height, float width)
            {
                var top = CaveRoute.ToCourse(new Vector2(left + width / 2, height));
                return new LevelPlatform(name, () => top, width, CaveTerrain);
            }
            // The end of the fountain bed is the takeoff to the first shelf.
            const float lip = 63.2f, lipEnd = 64;
            var platforms = new List<LevelPlatform> { Platform("Cave lip", lip, CaveTerrainLayout.AlongFace(CaveTerrainLayout.BedCrest, lip), lipEnd - lip) };
            platforms.AddRange(CaveTerrainLayout.Floors.Select((floor, i) => Platform("Cave floor " + i, floor.x, floor.y, floor.z)));
            return platforms.ToArray();
        }

        public void Dispose()
        {
            Physics2D.simulationMode = previousMode;
            if (!course) return;
            if (owned) Object.Destroy(course.gameObject);
            else foreach (var part in frameDriven) if (part) part.enabled = true;
        }
    }
}
