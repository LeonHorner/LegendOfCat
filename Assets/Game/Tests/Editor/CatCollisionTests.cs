using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class CatCollisionTests
{
    GameObject cat, floor;
    Component controller;
    Rigidbody2D body;
    object motion;
    SimulationMode2D previousMode;
    void Invoke(string name) => controller.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(controller, null);
    void Input(string name, params object[] args) => motion.GetType().GetMethod(name).Invoke(motion, args);
    void Tick()
    {
        Invoke("FixedUpdate"); Physics2D.Simulate(Time.fixedDeltaTime);
    }
    [SetUp]
    public void SetUp()
    {
        previousMode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        floor = new GameObject("Test floor"); floor.transform.position = new Vector2(0, -0.5f);
        floor.AddComponent<BoxCollider2D>().size = new Vector2(20, 1);
        cat = new GameObject("Test cat"); cat.transform.position = new Vector2(0, 0.46f);
        body = cat.AddComponent<Rigidbody2D>(); cat.AddComponent<BoxCollider2D>().size = Vector2.one * 0.9f;
        var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("CatController")).First(t => t != null);
        controller = cat.AddComponent(type); Invoke("Awake");
        motion = type.GetField("Motion").GetValue(controller);
        Physics2D.SyncTransforms();
        for (int i = 0; i < 10; i++) Tick();
    }
    [TearDown]
    public void TearDown()
    {
        // The runtime owns the transient material; detach it before EditMode destruction.
        var material = cat.GetComponent<BoxCollider2D>().sharedMaterial;
        cat.GetComponent<BoxCollider2D>().sharedMaterial = null;
        controller.GetType().GetField("material", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(controller, null);
        UnityEngine.Object.DestroyImmediate(cat); UnityEngine.Object.DestroyImmediate(floor);
        UnityEngine.Object.DestroyImmediate(material); Physics2D.simulationMode = previousMode;
    }
    [Test]
    public void HeldDirectionAgainstWallShowsIdleAndResumesWhenClear()
    {
        var wall = new GameObject("Animation obstruction");
        try
        {
            wall.transform.position = new Vector2(2, 1);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 2);
            Physics2D.SyncTransforms();
            Input("SetMove", 1f);
            for (int tick = 0; tick < 80; tick++) Tick();
            Assert.That(controller.GetType().GetProperty("Pose").GetValue(controller), Is.EqualTo("Idle"));
            var velocity = (Vector2)controller.GetType().GetProperty("PresentationVelocity").GetValue(controller);
            Assert.That(Mathf.Abs(velocity.x), Is.LessThan(.1f));
            wall.SetActive(false);
            float stopped = body.position.x;
            for (int tick = 0; tick < 15; tick++) Tick();
            Assert.That(body.position.x, Is.GreaterThan(stopped + 1));
            Assert.That(controller.GetType().GetProperty("Pose").GetValue(controller), Is.EqualTo("Run"));
        }
        finally { UnityEngine.Object.DestroyImmediate(wall); }
    }

    [TestCase(-1)]
    [TestCase(1)]
    public void GentleStaticInclineSupportsStandingWalkingAndJumping(int direction)
    {
        UnityEngine.Object.DestroyImmediate(floor.GetComponent<BoxCollider2D>());
        floor.transform.position = Vector3.zero;
        floor.AddComponent<PolygonCollider2D>().points = new[] { new Vector2(-5, -2), new Vector2(5, -2), new Vector2(5, 2), new Vector2(-5, 0) };
        controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(0, 1.7f) });
        Physics2D.SyncTransforms(); for (int i = 0; i < 40; i++) Tick(); var start = body.position;
        for (int i = 0; i < 100; i++) Tick();
        Assert.That(Vector2.Distance(body.position, start), Is.LessThan(.05f), "Idle must not slide down the shore.");
        Input("SetMove", (float)direction); for (int i = 0; i < 18; i++) Tick();
        Assert.That((body.position.x - start.x) * direction, Is.GreaterThan(.8f));
        Assert.That(controller.GetType().GetProperty("Grounded").GetValue(controller), Is.True);
        controller.GetType().GetMethod("PressJump").Invoke(controller, null); Tick();
        Assert.That(body.linearVelocity.y, Is.GreaterThan(5), "A running slope contact must permit a fresh jump.");
    }

    [Test]
    public void SteepBevelCannotHoldMikaInMidair()
    {
        var bevel = new GameObject("Steep shelf bevel");
        try
        {
            bevel.AddComponent<PolygonCollider2D>().points = new[] {
                new Vector2(0,0), new Vector2(3,0), new Vector2(3,2), new Vector2(60f / 55f,2)
            };
            controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(.2f, 1.65f) });
            Physics2D.SyncTransforms(); Input("SetMove", 1f);
            for (int tick = 0; tick < 100; tick++) Tick();
            bool grounded = (bool)controller.GetType().GetProperty("Grounded").GetValue(controller);
            Assert.That(grounded || body.position.y < 1.35f, Is.True, "Mika remained wedged at " + body.position);
        }
        finally { UnityEngine.Object.DestroyImmediate(bevel); }
    }

    [Test]
    public void PressingIntoShelfCornersCannotHoldMikaAirborne()
    {
        var ledge = new GameObject("Shelf corner regression");
        try
        {
            ledge.transform.position = new Vector2(2, 1);
            ledge.AddComponent<BoxCollider2D>().size = new Vector2(2, 2);
            foreach (float x in new[] { 0.52f, 0.54f, 0.55f, 0.56f })
                foreach (float y in new[] { 2.32f, 2.40f, 2.44f, 2.46f })
                {
                    controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(x, y) });
                    Physics2D.SyncTransforms(); Input("SetMove", 1f);
                    for (int tick = 0; tick < 100; tick++) Tick();
                    bool grounded = (bool)controller.GetType().GetProperty("Grounded").GetValue(controller);
                    Assert.That(grounded || body.position.y < 1.8f, Is.True,
                        "Airborne corner hold from " + x + ", " + y + " at " + body.position);
                }
        }
        finally { UnityEngine.Object.DestroyImmediate(ledge); }
    }

    [Test]
    public void SolidShelfBlocksJumpFromBelowWithoutGroundingOnItsUnderside()
    {
        var ceiling = new GameObject("Solid shelf underside");
        try
        {
            ceiling.transform.position = new Vector2(0, 1.5f);
            ceiling.AddComponent<BoxCollider2D>().size = new Vector2(4, 0.5f);
            Physics2D.SyncTransforms();
            Input("PressJump");
            float peak = body.position.y;
            for (int tick = 0; tick < 70; tick++) { Tick(); peak = Mathf.Max(peak, body.position.y); }
            Assert.That(peak, Is.LessThan(0.83f));
            Assert.That(body.position.y, Is.InRange(0.43f, 0.49f));
        }
        finally { UnityEngine.Object.DestroyImmediate(ceiling); }
    }

    [Test]
    public void OneWayUndersideCannotBecomeGroundOrBlockHorizontalTravel()
    {
        var shelf = new GameObject("One-way underside regression");
        try
        {
            shelf.transform.position = new Vector2(0, 1.2f);
            var collider = shelf.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(3, 0.12f); collider.usedByEffector = true;
            shelf.AddComponent<PlatformEffector2D>().surfaceArc = 120;
            controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(0, 1.1f) });
            Physics2D.SyncTransforms(); Tick();
            Assert.That((bool)controller.GetType().GetProperty("Grounded").GetValue(controller), Is.False);
            controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(-2.5f, 0.46f) });
            Input("SetMove", 1f);
            for (int tick = 0; tick < 45; tick++) Tick();
            Assert.That(body.position.x, Is.GreaterThan(2), "No invisible side wall below the shelf.");
            controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(0, 0.46f) });
            for (int tick = 0; tick < 10; tick++) Tick();
            Input("PressJump");
            bool roseThrough = false;
            for (int tick = 0; tick < 80; tick++)
            {
                Tick();
                if (body.position.y > 2) roseThrough = true;
            }
            Assert.That(roseThrough, Is.True);
            Assert.That(body.position.y, Is.EqualTo(1.72f).Within(0.04f));
        }
        finally { UnityEngine.Object.DestroyImmediate(shelf); }
    }

    [Test]
    public void CatLandsAndCanJumpAgainWithoutHeldAutoJump()
    {
        Assert.That((bool)controller.GetType().GetProperty("Grounded").GetValue(controller), Is.True);
        Input("PressJump"); Tick(); Assert.That(body.linearVelocity.y, Is.GreaterThan(10));
        for (int i = 0; i < 70; i++) Tick();
        Assert.That(body.position.y, Is.InRange(0.43f, 0.49f));
        Assert.That((bool)controller.GetType().GetProperty("Grounded").GetValue(controller), Is.True);
        Input("ReleaseJump"); Input("PressJump"); Tick(); Assert.That(body.linearVelocity.y, Is.GreaterThan(10));
    }
    // Verify actual rigidbody motion with explicit physics steps, independent of
    // headless Play Mode focus, fixed-update scheduling, and Transform interpolation.
    [TestCase(-1f)]
    [TestCase(1f)]
    public void ScriptedPhysicsMovesAndJumpsInBothDirections(float direction)
    {
        Assert.That((bool)controller.GetType().GetProperty("Grounded").GetValue(controller), Is.True,
            "The cat must start grounded for the jump to trigger.");
        var start = body.position;
        Input("SetMove", direction);
        Input("PressJump");
        for (int i = 0; i < 5; i++) Tick();

        var displacement = body.position - start;
        var state = $"Direction={direction}, start={start}, actual={body.position}, " +
            $"velocity={body.linearVelocity}, simulation={Physics2D.simulationMode}";
        Assert.That(displacement.x * direction, Is.GreaterThan(0.05f), state);
        Assert.That(displacement.y, Is.GreaterThan(0.05f), state);
    }
    [TestCase(false)]
    [TestCase(true)]
    public void PausedJumpResumesWithHeldOrReleasedInput(bool releaseDuringPause)
    {
        Input("SetMove", 1f); Input("PressJump"); Tick();
        var velocity = body.linearVelocity;
        var position = body.position;
        var pause = controller.GetType().GetMethod("SetPaused");
        pause.Invoke(controller, new object[] { true });
        for (int i = 0; i < 20; i++) Tick();
        Assert.That(body.position, Is.EqualTo(position));
        if (releaseDuringPause) Input("ReleaseJump");
        pause.Invoke(controller, new object[] { false });
        Tick();
        float expectedY = (releaseDuringPause ? Mathf.Min(velocity.y, 5f) : velocity.y)
            - 30f * Time.fixedDeltaTime;
        Assert.That(body.linearVelocity.y, Is.EqualTo(expectedY).Within(0.001f),
            "Only releasing jump should shorten the resumed ascent.");
        Assert.That(body.linearVelocity.x, Is.GreaterThan(velocity.x),
            "Held movement must continue without another key press.");
    }
    [Test]
    public void PausingStopsPhysicsAndRespawnClearsThePause()
    {
        Input("SetMove", 1f); Tick();
        var priorVelocity = body.linearVelocity;
        controller.GetType().GetMethod("SetPaused").Invoke(controller, new object[] { true });
        Assert.That(body.simulated, Is.False);
        Assert.That(body.linearVelocity, Is.EqualTo(priorVelocity),
            "Pausing should preserve in-flight momentum instead of changing the jump trajectory.");
        Input("PressJump");
        controller.GetType().GetMethod("RespawnAt").Invoke(controller, new object[] { new Vector2(3, 1) });
        Assert.That(body.simulated, Is.True);
        Assert.That(body.position, Is.EqualTo(new Vector2(3, 1)));
        Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
        Tick();
        Assert.That(body.linearVelocity.x, Is.Zero);
        Assert.That((bool)motion.GetType().GetProperty("Jumped").GetValue(motion), Is.False);
    }
    [Test]
    public void RetryRestoresPositionAndClearsVelocityAndBufferedInput()
    {
        Input("SetMove", 1f); Input("PressJump"); Tick();
        controller.GetType().GetMethod("ReturnToStart").Invoke(controller, null);
        Assert.That(body.position.x, Is.EqualTo(0).Within(0.001));
        Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
        Tick(); Assert.That(body.linearVelocity.x, Is.Zero);
        Assert.That(body.linearVelocity.y, Is.LessThanOrEqualTo(0));
    }
}
