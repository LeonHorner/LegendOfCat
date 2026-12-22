using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class UpperRouteTests
{
    GameObject root;
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static object Get(object item, string name) => item.GetType().GetProperty(name).GetValue(item);
    static void Call(object item, string name, params object[] args) => item.GetType().GetMethod(name,
        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(item, args);
    [UnityTest]
    public IEnumerator WholeLevelCompletesWithTheOptionalLoopAndBothMainCheckpoints() => WholeLevel(true);
    [UnityTest] public IEnumerator WholeLevelCanSkipTheCave() => WholeLevel(false);
    IEnumerator WholeLevel(bool includeCave)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Whole level optional integration"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse"));
        course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = (Component)Get(course, "Cat");
        ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var movers = root.GetComponentsInChildren(Runtime("MovingSupport"));
        foreach (var mover in movers) Call(mover, "Start");
        var pilot = new UpperLevelPhysicsPilot(course,includeCave);
        var oldMode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try {
            Physics2D.SyncTransforms();
            for (int tick = 0; tick < 25000 && !pilot.Complete; tick++) {
                foreach (var mover in movers) Call(mover, "FixedUpdate");
                pilot.Command(); Call(cat, "FixedUpdate"); Physics2D.Simulate(Time.fixedDeltaTime); Call(course, "Update");
            }
            Assert.That(pilot.Complete, Is.True, "Whole level stopped at " + cat.transform.position);
            Assert.That((int)Get(Get(course, "Run"), "Checkpoint"), Is.EqualTo(2));
        } finally { Physics2D.simulationMode = oldMode; }
        yield return new ExitPlayMode();
    }

    // The cave is a secret shortcut: a fast run through it must clearly beat a fast run over the
    // surface between the same two banks. Both runs use the same pilot: hold right the whole way and
    // jump at fixed takeoff points. Both routes are equally long, so the surface is slower only by the
    // wait for the bank 31 lift; that depends on when Mika arrives, so the surface runs start at eight
    // points of the lift's cycle and the cave must beat their average by a second. (Arriving just as
    // the lift tops out, the surface still ties the cave.)
    [UnityTest]
    public IEnumerator CaveIsFasterThanTheSurfaceAtFullSpeed()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        var route = Runtime("CaveRoute");
        var entrance = (Vector2)route.GetProperty("Entrance").GetValue(null);
        float rejoin = ((Vector2)route.GetProperty("Rejoin").GetValue(null)).x;
        // One level for all nine runs: restarting the run resets the run, the checkpoints and the
        // lifts' phase between them, and each run gets a fresh pilot.
        root = new GameObject("Shortcut timing"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse"));
        course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = (Component)Get(course, "Cat");
        ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var movers = root.GetComponentsInChildren(Runtime("MovingSupport"));
        foreach (var mover in movers) Call(mover, "Start");
        float lift31 = ((Vector3[])course.GetType().GetField("AscentPlatforms").GetValue(null))[31].x;
        float period = 0;
        foreach (var mover in movers)
            if (Mathf.Abs(mover.transform.localPosition.x - lift31) < 2) period = (float)mover.GetType().GetField("Period").GetValue(mover);
        var body = cat.GetComponent<Rigidbody2D>();
        var oldMode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try {
            void Step() { foreach (var mover in movers) Call(mover, "FixedUpdate"); Call(cat, "FixedUpdate"); Physics2D.Simulate(Time.fixedDeltaTime); Call(course, "Update"); }
            float Run(bool cave, float delay)
            {
                Call(course, "RestartRun");
                Call(cat, "RespawnAt", entrance);
                Physics2D.SyncTransforms();
                var pilot = cave ? SpeedRunPilot.Cave(course) : SpeedRunPilot.Surface(course);
                // Mika waits at the entrance while the lifts move on, then the run starts.
                for (int tick = 0; tick < Mathf.RoundToInt(delay / Time.fixedDeltaTime); tick++) Step();
                for (int tick = 0; tick < 6000; tick++) {
                    if (body.position.x >= rejoin && body.position.y > 4) return tick * Time.fixedDeltaTime;
                    foreach (var mover in movers) Call(mover, "FixedUpdate");
                    pilot.Command();
                    Call(cat, "FixedUpdate"); Physics2D.Simulate(Time.fixedDeltaTime); Call(course, "Update");
                    Assert.That((int)Get(Get(course, "Run"), "Retries"), Is.Zero, (cave ? "Cave" : "Surface") + " run fell at " + body.position);
                }
                Assert.Fail((cave ? "Cave" : "Surface") + " run stopped at " + body.position);
                return 0;
            }
            float caveSeconds = Run(true, 0);
            var surface = new System.Collections.Generic.List<float>();
            for (int phase = 0; phase < 8; phase++) surface.Add(Run(false, period * phase / 8));
            float average = surface.Average();
            Debug.Log($"Entrance to rejoin at full speed: cave {caveSeconds:F2} s; surface {average:F2} s on average over the bank 31 lift's cycle ({surface.Min():F2} to {surface.Max():F2} s): {string.Join(", ", surface.Select(t => t.ToString("F2")))}.");
            Assert.That(caveSeconds, Is.LessThan(average - 1), "The cave must be clearly the faster route.");
        } finally { Physics2D.simulationMode = oldMode; }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ConnectedCaveSupportsTraversalCatchReverseWaterAndLifecycle()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        yield return new EnterPlayMode();
        Runtime("IntegratedCaveReview").GetMethod("Verify").Invoke(null,null);
        yield return new ExitPlayMode();
    }
    [UnityTest]
    public IEnumerator ShoreReplacementsAreUniqueAndWaterMaskEndsInsideSolidRock()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);yield return new EnterPlayMode();
        root=new GameObject("Permanent shore registration");root.SetActive(false);
        var course=root.AddComponent(Runtime("MovementCourse"));course.GetType().GetField("LevelOne").SetValue(course,true);root.SetActive(true);
        Runtime("IntegratedCaveReview").GetMethod("VerifyShoreRegistration").Invoke(null,new object[]{course});
        yield return new ExitPlayMode();
    }
    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        if(Application.isPlaying){if(root)UnityEngine.Object.Destroy(root);yield return null;yield return new ExitPlayMode();}
    }
}
