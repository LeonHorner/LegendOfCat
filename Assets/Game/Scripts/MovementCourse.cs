using System.Collections.Generic;
using UnityEngine;

// A painted checkpoint prototype, reusable from the menu without campaign/save dependencies.
public sealed class MovementCourse : MonoBehaviour
{
    public static readonly Vector3[] Platforms = {
        new Vector3(0, -0.75f, 10), new Vector3(9, -0.75f, 4),
        new Vector3(15, 0.25f, 4), new Vector3(22.5f, 0.25f, 3),
        new Vector3(28.5f, 1.25f, 3), new Vector3(34, 0.25f, 4),
        new Vector3(42, -0.75f, 10), new Vector3(52, -0.75f, 4),
        new Vector3(58.5f, 0.25f, 3), new Vector3(65, 0.25f, 4),
        new Vector3(73, -0.75f, 6), new Vector3(83, -0.75f, 8),
        new Vector3(92, 0.25f, 4), new Vector3(100, -0.75f, 8)
    };
    // First show a gentle rise, then vary height/width in bounded climbing and descending groups.
    // Broad banks separate suspended crossings; no new traversal ability is required.
    public static readonly Vector3[] LevelOnePlatforms = {
        new Vector3(7f, -0.75f, 24f),
        new Vector3(30f, -0.75f, 18f),
        new Vector3(43.5f, -0.25f, 5f),
        new Vector3(50f, 0.25f, 4f),
        new Vector3(56f, 0.75f, 4f),
        new Vector3(65.5f, 0f, 11f),
        new Vector3(84f, -0.75f, 22f),
        new Vector3(100f, -0.25f, 6f),
        new Vector3(107.5f, 0.5f, 5f),
        new Vector3(114.75f, 1f, 4.5f),
        new Vector3(121.25f, 0.25f, 3.5f),
        new Vector3(128.5f, -0.25f, 7f),
        new Vector3(138.5f, -0.75f, 9f),
        new Vector3(148.5f, -0.5f, 7f),
        new Vector3(156f, 0.25f, 4f),
        new Vector3(162f, 1f, 4f),
        new Vector3(168.5f, 0.25f, 5f),
        new Vector3(181f, -0.5f, 14f),
        new Vector3(194f, -1f, 6f),
        new Vector3(202f, -1.5f, 4f),
        new Vector3(210.5f, -1f, 7f),
        new Vector3(221.5f, -0.25f, 9f),
        new Vector3(231.25f, 0.5f, 4.5f),
        new Vector3(238f, 1f, 4f),
        new Vector3(245.75f, 0.25f, 6.5f),
        new Vector3(255f, -0.5f, 6f),
        new Vector3(272f, -1f, 22f),
        new Vector3(288f, -0.5f, 6f),
        new Vector3(295f, -1.25f, 4f),
        new Vector3(302.5f, -1.75f, 5f),
        new Vector3(309f, -1.5f, 4f),
        new Vector3(315.5f, -1f, 5f),
        new Vector3(324f, -0.75f, 8f),
        new Vector3(338f, -1f, 14f),
        new Vector3(350f, -0.25f, 6f),
        new Vector3(357f, 0.5f, 4f),
        new Vector3(363f, 1f, 4f),
        new Vector3(369f, 0.25f, 4f),
        new Vector3(379f, -0.5f, 10f),
        new Vector3(390f, 0f, 8f),
        new Vector3(398f, 0.75f, 4f),
        new Vector3(404f, 0f, 4f),
        new Vector3(417f, -0.75f, 16f),
    };
    public static readonly Vector3[] AscentPlatforms = BuildAscent();
    static Vector3[] BuildAscent()
    {
        var result = new System.Collections.Generic.List<Vector3>();
        float edge = 425;
        float[][] widths = {
            new[] { 9f, 5f, 7f, 4f, 10f }, new[] { 7f, 4f, 6f, 5f, 11f },
            new[] { 8f, 4f, 6f, 3.5f, 10f }, new[] { 6f, 3.5f, 7f, 4f, 12f },
            new[] { 5f, 4f, 8f, 3f, 10f }, new[] { 7f, 3f, 5f, 4f, 11f },
            new[] { 10f, 5f, 9f, 5f, 12f }, new[] { 6f, 4f, 7f, 3.5f, 10f },
            new[] { 8f, 3f, 5f, 4f, 12f }, new[] { 7f, 4f, 6f, 3f, 11f },
            new[] { 10f, 5f, 8f, 4f, 12f }, new[] { 6f, 3.5f, 7f, 3f, 10f },
            new[] { 7f, 3f, 6f, 4f, 12f }, new[] { 8f, 4f, 5f, 3.5f, 12f },
            new[] { 6f, 3f, 7f, 4f, 12f }
        };
        float[][] heights = {
            new[] { 0f, 0.5f, 1.2f, 0.4f, 0f }, new[] { 0f, 0.8f, 0.2f, 0.6f, 0f },
            new[] { 0f, 0.8f, 1f, 0.5f, 0f }, new[] { 0f, 1f, 0.3f, 0.8f, 0f },
            new[] { 0f, 0.8f, 1.4f, 0.6f, 0f }, new[] { 0f, 0.55f, 1.2f, 0.5f, 0f },
            new[] { 0f, -1.55f, 1.4f, 0.6f, 0f }, new[] { 0f, 0.8f, 0.2f, 1f, 0f },
            new[] { 0f, 1f, 1.4f, 0.4f, 0f }, new[] { 0f, 0.8f, 1.3f, 0.7f, 0f },
            new[] { 0f, 1.2f, 3.6f, 2.2f, 1.05f }, new[] { 0f, 0.7f, 0.2f, 0.9f, 0f },
            new[] { 0f, 1f, 1.5f, 0.6f, 0f }, new[] { 0f, 0.8f, 1.2f, 0.7f, 0f },
            new[] { 0f, 0.8f, 1.4f, 0.5f, 0f }
        };
        float[] gaps = { 1.8f, 2f, 1.6f, 2.2f, 1.8f };
        for (int group = 0; group < 15; group++)
        {
            float baseline = group < 3 ? 0 : (group - 2) * 1.05f;
            for (int step = 0; step < 5; step++)
            {
                float width = widths[group][step];
                float height = baseline + heights[group][step];
                if (group == 1) height -= 1.2f;
                edge += group == 6 || group == 10 ? 1.8f : gaps[(step + group) % gaps.Length];
                result.Add(new Vector3(edge + width / 2, height - 0.75f, width));
                edge += width;
            }
        }
        // Two distinct late beats: broken climbing masonry, then a rooted dip and return.
        float[][] extraWidths = { new[] { 7f, 3f, 4f, 3f, 6f, 4f, 3f, 14f },
            new[] { 5f, 3.5f, 7f, 3f, 4f, 6f, 3f, 5f, 4f, 12f } };
        float[][] extraHeights = { new[] { 0f, 1.1f, 2.2f, 1.4f, 2.7f, 1.7f, 3f, 1.6f },
            new[] { .5f, -.8f, -2f, -.9f, .2f, 1.4f, .3f, 1.5f, .6f, 0f } };
        for (int beat = 0; beat < extraWidths.Length; beat++)
            for (int step = 0; step < extraWidths[beat].Length; step++)
            {
                float width = extraWidths[beat][step];
                edge += step % 2 == 0 ? 1.8f : 2.1f;
                result.Add(new Vector3(edge + width / 2, 11.85f + extraHeights[beat][step], width));
                edge += width;
            }
        result.Add(new Vector3(edge + 10, 11.85f, 16));
        return result.ToArray();
    }
    static Vector3[] FullRoute()
    {
        FinaleRoute.Initialize(AscentPlatforms[AscentPlatforms.Length - 1].x + 8);
        var result = new Vector3[LevelOnePlatforms.Length + AscentPlatforms.Length + FinaleRoute.Platforms.Length];
        LevelOnePlatforms.CopyTo(result, 0);
        AscentPlatforms.CopyTo(result, LevelOnePlatforms.Length);
        FinaleRoute.Platforms.CopyTo(result, LevelOnePlatforms.Length + AscentPlatforms.Length);
        return result;
    }
    public static readonly Vector3[] CompletePlatforms = FullRoute();
    // Height of Mika's collision box, in course units.
    public const float CatHeight = .9f;
    public static readonly int[] LevelOneFloatingPlatforms = { 3, 4, 8, 9, 10, 14, 15, 16, 19, 20, 22, 23, 24, 28, 29, 30, 31, 35, 36, 37, 40, 41 };
    // Keep each connected suspended sequence in one material family.
    public static readonly int[] LevelOneRootPlatforms = { 3, 4, 8, 9, 10, 28, 29, 30, 31, 35, 36, 37, 40, 41 };
    // The cave advances to a later bank; the overlook still owns checkpoint 2.
    public static Vector2 UpperRouteEntrance => CaveRoute.Entrance;
    public static readonly int OverlookIndex = AscentPlatforms.Length - 1;
    public static Vector2 UpperRouteRejoin => CaveRoute.Rejoin;
    public static readonly Vector2 LevelOneExit = new Vector2(FinaleRoute.Last.x + 4.5f, FinaleRoute.Last.y + 1.27f);
    public static readonly Vector2 LevelOneGateCenter = new Vector2(FinaleRoute.Last.x + 1f, FinaleRoute.Last.y + 1.27f);
    Vector3[] ActivePlatforms => LevelOne ? CompletePlatforms : Platforms;
    public static readonly Vector2 LabFinish = new Vector2(100, 0.52f);
    public LevelProgress Progress { get; private set; }
    public CatController Cat { get; private set; }
    public RunLifecycle Run { get; private set; }
    public static readonly Vector2[] CheckpointSpawns = {
        new Vector2(9, 0.52f), new Vector2(34, 1.52f),
        new Vector2(65, 1.52f), new Vector2(83, 0.52f)
    };
    public static readonly Vector2[] LevelOneCheckpointSpawns = {
        new Vector2(420, 0.52f), new Vector2(AscentPlatforms[OverlookIndex].x, 13.12f)
    };
    // Configure before enabling the object. The movement lab retains its original course.
    public bool LevelOne;
    public event System.Action ExitReached;
    public event System.Action<LevelCompletion> Completed;
    public const float FinishPresentationDuration = 2.2f;
    public LevelCompletion Completion { get; private set; }
    public bool HasReachedExit { get; private set; }
    public float FinishPresentationElapsed { get; private set; }
    public bool FinishMenuReady => HasReachedExit && (!LevelOne || FinishPresentationElapsed >= FinishPresentationDuration);
    public void RevealFinishMenuNow() { if (HasReachedExit) FinishPresentationElapsed = FinishPresentationDuration; }
    SceneryRenderer sceneryRenderer;
    // Session time includes retries, excludes pauses; frozen on the first checkpoint.
    public float IntroductionSeconds { get; private set; } = -1;
    float ascentFinished = -1, ascentStarted = -1;
    float finaleStarted = -1, finaleFinished = -1;
    public float FinaleSeconds => finaleStarted < 0 ? -1 : finaleFinished >= 0 ? finaleFinished : Mathf.Max(0, Run.ElapsedSeconds - finaleStarted);
    public float AscentSeconds => IntroductionSeconds < 0 ? -1 :
        ascentFinished >= 0 ? ascentFinished : Mathf.Max(0, Run.ElapsedSeconds - ascentStarted);
    public IReadOnlyList<Vector2> ProgressCheckpoints => ActiveCheckpoints;
    static readonly float[] LabCheckpointHalfWidths = System.Array.ConvertAll(CheckpointSpawns, spawn =>
        System.Array.Find(Platforms, platform => platform.x == spawn.x).z / 2);

    Vector2[] ActiveCheckpoints => LevelOne ? LevelOneCheckpointSpawns : CheckpointSpawns;
    // Optional curiosities of this level. Finds stay pending until the completion is saved.
    public CuriosityRun Curiosities { get; private set; } = new CuriosityRun(null);
    public IReadOnlyList<CuriosityPickup> CuriosityPickups => curiosityPickups;
    public event System.Action<CuriosityDefinition> CuriosityFound;
    readonly List<CuriosityPickup> curiosityPickups = new List<CuriosityPickup>();
    // Developer and test jump targets. Checkpoints are included automatically; a new
    // named place only needs an entry in NamedJumpPoints to appear in the developer menu.
    public IReadOnlyList<JumpPoint> JumpPoints { get; private set; }
    public Camera View => courseCamera;
    public CatCamera CameraFollow { get; private set; }
    IEnumerable<JumpPointCatalog.Named> NamedJumpPoints()
    {
        yield return new JumpPointCatalog.Named("Start", JumpPointCatalog.MainRoute, Run.Start);
        if (!LevelOne) yield break;
        var lift = AscentPlatforms[50];
        yield return new JumpPointCatalog.Named("Vertical lift", JumpPointCatalog.MainRoute, new Vector2(lift.x, lift.y + 1.27f));
        var approach = FinaleRoute.Platforms[FinaleRoute.Platforms.Length - 2];
        yield return new JumpPointCatalog.Named("Finale gate approach", JumpPointCatalog.MainRoute, new Vector2(approach.x, approach.y + 1.27f));
    }
    public System.Action BackToMenu;
    readonly System.Collections.Generic.List<MovingSupport> supports = new System.Collections.Generic.List<MovingSupport>();
    Sprite square;
    Texture2D texture;
    Camera courseCamera;
    Rigidbody2D catBody;
    BoxCollider2D catShape;
    Transform visual;
    Transform[] feet = new Transform[4];
    float stride, facing = 1;
    string previousPose;
    float landing;
    bool originalMika;
    readonly System.Collections.Generic.List<CheckpointMarker> checkpointMarkers = new System.Collections.Generic.List<CheckpointMarker>();

    void Awake()
    {
        texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white); texture.Apply();
        square = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 1);
        var platformObjects = new System.Collections.Generic.List<GameObject>();
        var platforms = ActivePlatforms;
        var supportIndices = new System.Collections.Generic.Dictionary<MovingSupport, int>();
        int finaleStart = LevelOnePlatforms.Length + AscentPlatforms.Length;
        for (int platformIndex = 0; platformIndex < platforms.Length; platformIndex++)
        {
            var p = platforms[platformIndex];
            if (LevelOne && platformIndex >= LevelOnePlatforms.Length && CaveRoute.ReplacesAscent(platformIndex - LevelOnePlatforms.Length))
            {
                var registration = new GameObject("Native shore contact registration"); registration.transform.SetParent(transform, false); registration.transform.localPosition = p; platformObjects.Add(registration); continue;
            }
            var platform = Block("Standable platform", new Vector2(p.x, p.y), new Vector2(p.z, 1.5f), new Color(0.22f, 0.28f, 0.28f));
            platformObjects.Add(platform);
            var collider = platform.AddComponent<BoxCollider2D>();
            int ascentIndex = LevelOne && platformIndex >= LevelOnePlatforms.Length && platformIndex < finaleStart ? platformIndex - LevelOnePlatforms.Length : -1;
            if (LevelOne && ascentIndex >= 0)
            {
                float thickness = p.z >= 10 ? 1.5f : p.z / (p.z <= 4.5f ? 0.96f : 0.9f) /
                    (p.z <= 4.5f ? 2 : 3) * (p.z <= 4.5f ? 0.46f : 0.42f);
                collider.size = new Vector2(1, thickness / 1.5f);
                collider.offset = new Vector2(0, (0.75f - thickness / 2) / 1.5f);
                if (ascentIndex == 31 || ascentIndex == 51)
                {
                    var support = platform.AddComponent<MovingSupport>();
                    support.Axis = Vector2.up;
                    // Bank 31's slow lift sits low: bank 32 is within a jump only near the top of its
                    // cycle, so the surface costs a wait that the cave shortcut does not.
                    support.Amplitude = ascentIndex == 31 ? 1.2f : 0.7f;
                    support.Period = ascentIndex == 31 ? 8 : 5;
                    supports.Add(support); supportIndices.Add(support, platformIndex);
                }
            }
            int finaleIndex = LevelOne && platformIndex >= finaleStart ? platformIndex - finaleStart : -1;
            if (LevelOne && finaleIndex >= 0 && FinaleRoute.Definitions[finaleIndex].Material == FinaleRoute.Form.Garden && p.z >= 14)
            {
                float height = p.y + .75f + 8;
                collider.size = new Vector2(1, height / 1.5f);
                collider.offset = new Vector2(0, (.75f - height / 2) / 1.5f);
            }
            if (LevelOne && (finaleIndex == FinaleRoute.LiftIndex || finaleIndex == FinaleRoute.DiagonalIndex))
            {
                var support = platform.AddComponent<MovingSupport>();
                support.Axis = finaleIndex == FinaleRoute.LiftIndex ? Vector2.up : new Vector2(1, .75f);
                support.Amplitude = finaleIndex == FinaleRoute.LiftIndex ? .7f : 1;
                supports.Add(support); supportIndices.Add(support, platformIndex);
            }
            platform.GetComponent<SpriteRenderer>().enabled = false;
        }
        var player = new GameObject("Mika prototype");
        player.transform.SetParent(transform, false);
        player.transform.localPosition = new Vector3(-3, 0.48f);
        catBody = player.AddComponent<Rigidbody2D>();
        catShape = player.AddComponent<BoxCollider2D>(); catShape.size = new Vector2(.9f, CatHeight);
        Cat = player.AddComponent<CatController>();
        Cat.fallReference = transform;
        // Session spawn coordinates belong to this course, not its current world placement.
        Run = new RunLifecycle(player.transform.localPosition);
        Progress = LevelProgress.ForCourse(LevelOne, Run.Start);
        JumpPoints = JumpPointCatalog.Build(ActiveCheckpoints, NamedJumpPoints());
        Cat.FellOutOfBounds += RetryCheckpoint;
        var input = player.AddComponent<CatInput>();
        input.controller = Cat;
        input.BackToMenu = () => BackToMenu?.Invoke();
        // A checkpoint retry after the finish can only produce a slower time; the finish menu offers Play again instead.
        input.RetryCheckpoint = () => { if (!(LevelOne && HasReachedExit)) RetryCheckpoint(); };
        input.RestartRun = RestartRun;
        input.TogglePause = TogglePause;
        visual = new GameObject("Temporary quadruped silhouette").transform;
        visual.SetParent(player.transform, false);
        var original = Resources.Load<GameObject>("MikaOriginal");
        if (original)
        {
            if (Application.isPlaying) Destroy(visual.gameObject);
            else DestroyImmediate(visual.gameObject);
            visual = Instantiate(original, player.transform).transform;
            visual.GetComponent<MikaSpritePresentation>().controller = Cat;
            originalMika = true;
        }
        if (!originalMika)
        {
            Part("Body", new Vector2(-0.04f, 0.03f), new Vector2(0.94f, 0.4f), new Color(0.95f, 0.53f, 0.2f));
            Part("Chest", new Vector2(0.3f, 0), new Vector2(0.22f, 0.38f), new Color(1, 0.86f, 0.62f));
            Part("Head", new Vector2(0.4f, 0.25f), new Vector2(0.35f, 0.32f), new Color(0.95f, 0.53f, 0.2f));
            Part("Ear", new Vector2(0.32f, 0.46f), new Vector2(0.13f, 0.18f), new Color(0.95f, 0.53f, 0.2f));
            Part("Eye", new Vector2(0.5f, 0.29f), new Vector2(0.045f, 0.055f), new Color(0.1f, 0.12f, 0.12f));
            var tail = Part("Tail", new Vector2(-0.65f, 0.18f), new Vector2(0.45f, 0.12f), new Color(0.8f, 0.36f, 0.12f));
            tail.localRotation = Quaternion.Euler(0, 0, -30);
            for (int i = 0; i < 4; i++) feet[i] = Part("Leg", new Vector2(-0.32f + i * 0.2f, -0.27f), new Vector2(0.1f, 0.32f), new Color(1, 0.79f, 0.5f));
        }
        courseCamera = new GameObject("Course camera").AddComponent<Camera>();
        courseCamera.transform.SetParent(transform, false);
        courseCamera.orthographic = true;
        courseCamera.orthographicSize = 5.5f;
        courseCamera.clearFlags = CameraClearFlags.SolidColor;
        courseCamera.backgroundColor = new Color(0.09f, 0.13f, 0.18f);
        courseCamera.depth = 1;
        // A lower camera clears the whole surface; the gameplay camera only clears its viewport.
        var bars = new GameObject("Viewport bars").AddComponent<Camera>();
        bars.transform.SetParent(transform, false);
        bars.depth = 0.5f;
        bars.clearFlags = CameraClearFlags.SolidColor;
        bars.backgroundColor = Color.black;
        bars.cullingMask = 0;
        var follow = courseCamera.gameObject.AddComponent<CatCamera>();
        CameraFollow = follow;
        follow.target = player.transform;
        if (LevelOne && !FindFirstObjectByType<AudioListener>())
            courseCamera.gameObject.AddComponent<AudioListener>();
        follow.courseRoot = transform;
        follow.fixedHeight = true;
        var last = ActivePlatforms[ActivePlatforms.Length - 1];
        follow.leftBoundary = LevelOne ? -17 : -5;
        follow.rightBoundary = last.x + last.z * 0.5f + (LevelOne ? 12 : 1);
        Cat.ReturnedToStart += follow.Snap;
        var scenery = new GameObject("Golden River scenery");
        scenery.transform.SetParent(transform, false);
        sceneryRenderer = scenery.AddComponent<SceneryRenderer>();
        if (LevelOne)
        {
            sceneryRenderer.FloatingPlatforms = LevelOneFloatingPlatforms;
            sceneryRenderer.RootPlatforms = LevelOneRootPlatforms;
            sceneryRenderer.RouteLandmarks = true;
        }
        sceneryRenderer.InitializeForCourse(courseCamera, Cat, ActivePlatforms);
        Cat.gameObject.AddComponent<WaterRecovery>().Initialize(Cat, courseCamera, transform, RetryCheckpoint);
        if (LevelOne)
            for (int i = 0; i < platformObjects.Count; i++)
                if (sceneryRenderer.FloatingAt(i) && !CaveRoute.ReplacesAscent(i - LevelOnePlatforms.Length)) SceneryRenderer.MatchFloatingCollider(platformObjects[i], sceneryRenderer.TerrainVisuals[i]);
        foreach (var support in supports)
        {
            support.Cat = Cat;
            support.Visual = sceneryRenderer.TerrainVisuals[supportIndices[support]];
        }
        if (LevelOne)
        {
            follow.ascent = true;
            for (int i = 0; i < 75; i += 5)
            {
                if (i == 30) continue; // The low bank 31 lift leaves no room for a catch shelf below it.
                if (i == 10) continue; // Native shore ledges replace this catch at the cave entrance.
                if (i == 35) continue; // The permanent exit cliff and outer stairs supply this landing.
                var first = AscentPlatforms[i]; var lastInGroup = AscentPlatforms[i + 4];
                var landing = AscentPlatforms[i + 1];
                var catchPoint = new Vector3(landing.x + (i == 50 ? 1.6f : 0), first.y - 1f, i == 50 ? 9 : 10);
                var catchFloor = Block("Recovery terrace", catchPoint, new Vector2(catchPoint.z, 0.5f), Color.gray);
                catchFloor.GetComponent<SpriteRenderer>().enabled = false;
                var catchCollider = catchFloor.AddComponent<BoxCollider2D>();
                catchCollider.size = new Vector2(1, 2.2f);
                catchCollider.offset = new Vector2(0, -0.6f);
                sceneryRenderer.AddRecoveryTerrain(new Vector3(catchPoint.x, catchPoint.y - 0.5f, catchPoint.z));
                SceneryRenderer.MatchFloatingCollider(catchFloor, sceneryRenderer.TerrainVisuals[sceneryRenderer.TerrainVisuals.Count - 1]);
            }
            // A missed first precision landing costs height, with a short jump back to the entry shelf.
            var lateCatch = new Vector3(AscentPlatforms[76].x + 2, 11.15f, 9);
            var lateFloor = Block("Late ruin recovery", lateCatch, new Vector2(lateCatch.z, .5f), Color.gray);
            lateFloor.GetComponent<SpriteRenderer>().enabled = false;
            lateFloor.AddComponent<BoxCollider2D>();
            sceneryRenderer.AddRecoveryTerrain(new Vector3(lateCatch.x, lateCatch.y - .5f, lateCatch.z));
            SceneryRenderer.MatchFloatingCollider(lateFloor, sceneryRenderer.TerrainVisuals[sceneryRenderer.TerrainVisuals.Count - 1]);
        }
        if (LevelOne)
        {
            for (int i = 0; i < FinaleRoute.Recoveries.Count; i++)
            {
                var recovery = FinaleRoute.Recoveries[i];
                var p = recovery.Floor.Geometry;
                var floor = Block("Finale recovery " + i, p, new Vector2(p.z, 1.5f), Color.gray);
                floor.GetComponent<SpriteRenderer>().enabled = false;
                floor.AddComponent<BoxCollider2D>();
                var floorVisual = sceneryRenderer.AddRecoveryTerrain(p);
                SceneryRenderer.MatchFloatingCollider(floor, floorVisual);
                sceneryRenderer.GroundRecovery(floorVisual);
                if (recovery.SupportPlatformIndex >= 0)
                    platformObjects[finaleStart + recovery.SupportPlatformIndex].GetComponent<MovingSupport>().RecoveryFloor = floor.GetComponent<PolygonCollider2D>();
            }
            foreach (int index in FinaleRoute.ObstacleBanks)
            {
                var bank = FinaleRoute.Platforms[index];
                var p = new Vector3(bank.x + 1.7f, bank.y + .82f, 3);
                var rubble = Block("Solid fallen masonry", p, new Vector2(p.z, 1.5f), Color.gray);
                rubble.GetComponent<SpriteRenderer>().enabled = false;
                rubble.AddComponent<BoxCollider2D>();
                var rubbleVisual = sceneryRenderer.AddFinaleObstacle(p);
                SceneryRenderer.MatchFloatingCollider(rubble, rubbleVisual);
                sceneryRenderer.GroundFinaleObstacle(sceneryRenderer.TerrainVisuals[finaleStart + index]);
            }
            // The terminal cliff is visible beyond the gate; scenery continues past its edge.

        }
        if (LevelOne)
        {
            var caveRoot = new GameObject("Integrated river cave"); caveRoot.SetActive(false); caveRoot.transform.SetParent(transform, false);
            caveRoot.transform.localPosition = new Vector3(CaveRoute.Origin, CaveRoute.VerticalOffset, 0);
            var cave = caveRoot.AddComponent<CaveEntryStudy>(); caveRoot.SetActive(true);
            cave.AttachToLevel(Cat, courseCamera, follow, sceneryRenderer);
            var frameLog = gameObject.AddComponent<FrameTimeLog>(); frameLog.Cat = Cat.transform; frameLog.Paused = () => Run.Paused;
            frameLog.InCave = coursePoint => { var caveLocal = CaveRoute.ToLocal(coursePoint); return caveLocal.x > 3 && caveLocal.x < 236 && caveLocal.y < -1 && CaveRoute.IsDry(coursePoint); };
        }
        for (int i = 0; i < ActiveCheckpoints.Length; i++)
        {
            var point = ActiveCheckpoints[i];
            if (LevelOne)
            {
                int bankIndex = i == 0 ? LevelOnePlatforms.Length - 1 : LevelOnePlatforms.Length + OverlookIndex;
                var marker = CheckpointMarker.Create(transform, point, i + 1, Run, sceneryRenderer.TerrainVisuals[bankIndex]);
                checkpointMarkers.Add(marker);
                Progress.SetCheckpointVisual(i + 1, marker.WorldVisual, CheckpointMarker.ActiveArtworkUv);
                continue;
            }
            var post = Block("Safe checkpoint " + (i + 1), new Vector2(point.x, point.y + 0.45f),
                new Vector2(0.14f, 0.9f), new Color(0.95f, 0.75f, 0.36f));
            // Match the world post's aspect ratio in the centered HUD icon.
            Progress.SetCheckpointVisual(i + 1, post.GetComponent<SpriteRenderer>(), new Rect(0, 0, 1, 1));
            Label("CHECKPOINT " + (i + 1), new Vector2(point.x, point.y + 1.2f));
        }
        // Main-route landmarks and platform silhouettes communicate progression without floating labels.
        if (!LevelOne) Label("FINISH / return or retry", LabFinish + Vector2.up * .48f);
        if (LevelOne)
            foreach (var definition in CuriosityCatalog.ForLevel("golden-river"))
                curiosityPickups.Add(CuriosityPickup.Create(transform, definition));
        RefreshCuriosities();
        if (LevelOne) gameObject.AddComponent<GoldenRiverAudio>().Initialize(this);
    }
    GameObject Block(string name, Vector2 position, Vector2 size, Color color)
    {
        var item = new GameObject(name);
        item.transform.SetParent(transform, false);
        item.transform.localPosition = position;
        item.transform.localScale = size;
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = square; renderer.color = color;
        return item;
    }
    Transform Part(string name, Vector2 position, Vector2 size, Color color)
    {
        var part = Block(name, Vector2.zero, size, color).transform;
        part.SetParent(visual, false); part.localPosition = position;
        part.GetComponent<SpriteRenderer>().sortingOrder = 3;
        return part;
    }
    void Label(string text, Vector2 position)
    {
        var label = new GameObject(text).AddComponent<TextMesh>();
        label.transform.SetParent(transform, false); label.transform.localPosition = position;
        label.text = text; label.characterSize = 0.13f; label.fontSize = 32;
        label.anchor = TextAnchor.MiddleCenter; label.color = new Color(0.85f, 0.87f, 0.85f);
    }
    void Update() => Advance(Time.deltaTime);

    // Run time, checkpoints, curiosities and the finish. Tests pass the fixed time step.
    public void Advance(float seconds)
    {
        if (Run == null) return;
        Run.Advance(seconds);
        foreach (var marker in checkpointMarkers) marker.Refresh(seconds);
        if (Run.Paused) return;
        Vector2 position = transform.InverseTransformPoint(catBody.position);
        Vector2 finish = LevelOne ? LevelOneExit : LabFinish;
        float exitMinX = LevelOne ? LevelOneGateCenter.x - 0.15f : finish.x - 1;
        bool atExit = Cat.Grounded && position.x >= exitMinX &&
            position.x <= finish.x + 3 && Mathf.Abs(position.y - finish.y) <= 0.2f;
        Progress.UpdatePosition(position, atExit);
        if (!HasReachedExit)
            foreach (var pickup in curiosityPickups)
                if (pickup.Touches(catShape) && Curiosities.TryCollect(pickup.Definition.Id, Run.Checkpoint))
                {
                    pickup.SetState(CuriosityPickup.PickupState.FoundThisRun);
                    CuriosityFound?.Invoke(pickup.Definition);
                }
        if (!LevelOne && !Cat.Grounded) return;
        for (int i = 0; i < ActiveCheckpoints.Length; i++)
        {
            Vector2 point = ActiveCheckpoints[i];
            // Marker/spawn follow the course transform when reused in another scene.
            // Touching the stone activates it; the saved spawn remains fixed on safe ground.
            bool inside = LevelOne ? checkpointMarkers[i].Touches(catShape)
                : Mathf.Abs(position.x - point.x) <= LabCheckpointHalfWidths[i] && Mathf.Abs(position.y - point.y) <= .2f;
            if (inside) Progress.MarkCheckpointReached(i + 1);
            if (inside &&
                Run.TryActivateCheckpoint(i + 1, point, true) && LevelOne && i == 0)
            {
                IntroductionSeconds = Run.ElapsedSeconds;
                ascentStarted = Run.ElapsedSeconds;
            }
        }
        if (LevelOne && Run.Checkpoint == 2 && ascentFinished < 0) { ascentFinished = Mathf.Max(0, AscentSeconds); finaleStarted = Run.ElapsedSeconds; }
        if (HasReachedExit && LevelOne)
        {
            if (FinishPresentationElapsed < FinishPresentationDuration)
                FinishPresentationElapsed = Mathf.Min(FinishPresentationDuration, FinishPresentationElapsed + seconds);
            sceneryRenderer?.SetFinishPresentation(true, FinishPresentationElapsed);
            return;
        }
        if (atExit && !HasReachedExit)
        {
            HasReachedExit = true;
            FinishPresentationElapsed = 0;
            finaleFinished = FinaleSeconds;
            Run.Complete();
            if (LevelOne)
            {
                Completion = new LevelCompletion("golden-river", Run.ElapsedSeconds, Run.Retries);
                if (Mathf.Abs(position.x - LevelOneGateCenter.x) <= 1.5f)
                {
                    var gateWorld = transform.TransformPoint(LevelOneGateCenter);
                    catBody.position = new Vector2(gateWorld.x, catBody.position.y);
                    Cat.transform.position = new Vector3(gateWorld.x, Cat.transform.position.y, Cat.transform.position.z);
                }
                Cat.SetPaused(true);
                Cat.GetComponentInChildren<MikaSpritePresentation>()?.SetFinishIdlePose(1);
                foreach (var support in supports) support.SynchronizePause();
                sceneryRenderer?.SetFinishPresentation(true, 0);
                Completed?.Invoke(Completion);
            }
            ExitReached?.Invoke();
        }
    }

    public void StartFinalePreview()
    {
        StartAscentPreview();
        Run.TryActivateCheckpoint(2, LevelOneCheckpointSpawns[1], true);
        Progress.MarkCheckpointReached(2);
        ascentFinished = 0; finaleStarted = Run.ElapsedSeconds; finaleFinished = -1;
        RespawnWithProgress(LevelOneCheckpointSpawns[1]);
    }
    // Leaves the run as if Mika had walked there: earlier checkpoints reached, later ones
    // not, and Retry returns to the last reached checkpoint. The run timer keeps running.
    public void JumpTo(JumpPoint point)
    {
        if (point == null) throw new System.ArgumentNullException(nameof(point));
        int checkpoint = point.Checkpoint;
        Run.JumpTo(checkpoint, JumpPointCatalog.Spawn(ActiveCheckpoints, Run.Start, checkpoint));
        Progress.SetReachedCheckpoints(checkpoint);
        // Pending curiosities found at or after the target checkpoint are offered again, as on a retry.
        Curiosities.Retry(checkpoint);
        RefreshCuriosities();
        if (LevelOne)
        {
            float now = Run.ElapsedSeconds;
            if (checkpoint == 0) { IntroductionSeconds = -1; ascentStarted = ascentFinished = -1; finaleStarted = finaleFinished = -1; }
            if (checkpoint >= 1)
            {
                if (IntroductionSeconds < 0) IntroductionSeconds = now;
                ascentStarted = now; ascentFinished = -1; finaleStarted = finaleFinished = -1;
            }
            if (checkpoint >= 2) { ascentFinished = 0; finaleStarted = now; }
        }
        foreach (var support in supports) support.ResetPhase();
        HasReachedExit = false;
        RespawnWithProgress(point.Position, true);
        foreach (var support in supports) support.SynchronizePause();
        GetComponent<GoldenRiverAudio>()?.SynchronizePause();
    }

    // An arbitrary course-local position, with the checkpoints Mika passes on foot before it.
    public JumpPoint PointAt(string name, Vector2 position) =>
        new JumpPoint(name, JumpPointCatalog.Custom, position, JumpPointCatalog.ReachedBefore(ActiveCheckpoints, position));

    public Vector2 CatPosition => transform.InverseTransformPoint(Cat.transform.position);

    public void StartAscentPreview() => StartPreviewAt(LevelOneCheckpointSpawns[0]);
    public void StartDescentPreview()
    {
        StartAscentPreview();
        RespawnWithProgress(CaveRoute.Entrance, true);
    }
    public void StartVerticalLiftPreview()
    {
        var bank = AscentPlatforms[50];
        StartPreviewAt(new Vector2(bank.x, bank.y + 1.27f));
    }
    void StartPreviewAt(Vector2 spawn)
    {
        Run.TryActivateCheckpoint(1, spawn, true);
        Progress.MarkCheckpointReached(1);
        IntroductionSeconds = 0;
        ascentStarted = Run.ElapsedSeconds;
        RespawnWithProgress(spawn, true);
    }
    public void RetryCheckpoint() { Curiosities.Retry(Run.Checkpoint); RefreshCuriosities(); if (LevelOne && Run.Checkpoint == 2) { finaleStarted = Run.ElapsedSeconds; finaleFinished = -1; } if (LevelOne && Run.Checkpoint == 1) ascentStarted = Run.ElapsedSeconds; foreach (var support in supports) support.ResetPhase(); HasReachedExit = false; RespawnWithProgress(Run.Retry(), LevelOne && Run.Checkpoint == 1 && Run.Spawn != LevelOneCheckpointSpawns[0]); }
    public void RestartRun() { Curiosities.Restart(); RefreshCuriosities(); finaleStarted = finaleFinished = -1; ascentStarted = ascentFinished = -1; foreach (var support in supports) support.ResetPhase(); IntroductionSeconds = -1; HasReachedExit = false; RespawnWithProgress(Run.Restart()); }
    // The menu supplies the permanently collected curiosities before play starts.
    public void LoadCuriosities(IEnumerable<string> permanent)
    {
        Curiosities = new CuriosityRun(permanent);
        RefreshCuriosities();
    }

    // After the completion was saved, this run's finds become permanent.
    public void CommitCuriosities()
    {
        Curiosities.Commit();
        RefreshCuriosities();
    }

    void RefreshCuriosities()
    {
        foreach (var pickup in curiosityPickups)
        {
            string id = pickup.Definition.Id;
            pickup.SetState(Curiosities.IsPermanent(id) ? CuriosityPickup.PickupState.Saved :
                Curiosities.IsCollected(id) ? CuriosityPickup.PickupState.FoundThisRun : CuriosityPickup.PickupState.Available);
        }
    }

    void RespawnWithProgress(Vector2 spawn, bool preview = false)
    {
        Completion = null;
        FinishPresentationElapsed = 0;
        sceneryRenderer?.SetFinishPresentation(false, 0);
        Cat.RespawnAt(transform.TransformPoint(spawn));
        Progress.Reset(spawn, Run.Checkpoint, preview);
    }

    public void TogglePause()
    {
        if (LevelOne && HasReachedExit) return;
        Cat.SetPaused(Run.TogglePause());
        foreach (var support in supports) support.SynchronizePause();
        GetComponent<GoldenRiverAudio>()?.SynchronizePause();
    }

    void LateUpdate()
    {
        if (courseCamera != null)
        {
            courseCamera.rect = MenuLayout.Letterbox16By9(Screen.width, Screen.height);
            courseCamera.aspect = 16f / 9f;
        }
        if (Cat.Paused) return;
        var velocity = Cat.Motion.Velocity;
        if (originalMika) return;
        if (Mathf.Abs(velocity.x) > 0.1f) facing = Mathf.Sign(velocity.x);
        visual.localScale = new Vector3(facing, 1, 1);
        stride += Mathf.Abs(velocity.x) * Time.deltaTime * 2;
        if (previousPose == "Fall" && Cat.Grounded) landing = 0.1f;
        landing = Mathf.Max(0, landing - Time.deltaTime);
        for (int i = 0; i < feet.Length; i++)
        {
            float angle = Cat.Grounded ? Mathf.Sin(stride * 6 + i * Mathf.PI) * Mathf.Min(Mathf.Abs(velocity.x) * 5, 28)
                : (velocity.y > 0 ? -25 : 20);
            feet[i].localRotation = Quaternion.Euler(0, 0, angle);
        }
        previousPose = Cat.Pose;
    }
    void OnGUI()
    {
        if (Run == null || !courseCamera || !Progress.Visible || !Progress.HasArtwork) return;
        var viewport = courseCamera.pixelRect;
        float width = Mathf.Min(LevelProgress.Width, viewport.width - 20);
        if (width <= 0) return;
        float height = Mathf.Min(1, width / 290) * LevelProgress.Height;
        float top = Screen.height - viewport.yMax + 10;
        Progress.Draw(new Rect(viewport.center.x - width / 2, top, width, height), Run.Checkpoint);
    }
    void OnDestroy() { Destroy(square); Destroy(texture); }
}
