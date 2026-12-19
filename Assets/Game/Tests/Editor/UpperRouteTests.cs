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

    // The cave is a secret shortcut: a fast run through it must beat the faster of two surface runs
    // between the same two banks. The cave run holds right and only jumps at edges; one surface run
    // does the same and lets go in a running jump only where full speed would overshoot the next
    // bank, the other also lets go over the first half of a landing (the whole-level pilot). The
    // surface timing is dominated by the lifts, so the second is usually the faster.
    [UnityTest]
    public IEnumerator CaveIsFasterThanTheSurfaceAtFullSpeed()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        var route = Runtime("CaveRoute");
        var entrance = (Vector2)route.GetProperty("Entrance").GetValue(null);
        float rejoin = ((Vector2)route.GetProperty("Rejoin").GetValue(null)).x;
        float Run(bool cave, bool holdRight = false)
        {
            root = new GameObject("Shortcut timing"); root.SetActive(false);
            var course = root.AddComponent(Runtime("MovementCourse"));
            course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
            var cat = (Component)Get(course, "Cat");
            ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
            var movers = root.GetComponentsInChildren(Runtime("MovingSupport"));
            foreach (var mover in movers) Call(mover, "Start");
            Call(cat, "RespawnAt", entrance);
            var surface = new UpperLevelPhysicsPilot(course, false, holdRight);
            var shortcut = new CaveSpeedPilot(course);
            var body = cat.GetComponent<Rigidbody2D>();
            var oldMode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
            try {
                Physics2D.SyncTransforms();
                for (int tick = 0; tick < 6000; tick++) {
                    if (body.position.x >= rejoin && body.position.y > 4) return tick * Time.fixedDeltaTime;
                    foreach (var mover in movers) Call(mover, "FixedUpdate");
                    if (cave) shortcut.Command(); else surface.Command();
                    Call(cat, "FixedUpdate"); Physics2D.Simulate(Time.fixedDeltaTime); Call(course, "Update");
                    Assert.That((int)Get(Get(course, "Run"), "Retries"), Is.Zero, (cave ? "Cave" : "Surface") + " run fell at " + body.position);
                }
                Assert.Fail((cave ? "Cave" : "Surface") + " run stopped at " + body.position);
                return 0;
            } finally { Physics2D.simulationMode = oldMode; UnityEngine.Object.DestroyImmediate(root); }
        }
        float holding = Run(false, true), landing = Run(false), caveSeconds = Run(true);
        float surfaceSeconds = Mathf.Min(holding, landing);
        Debug.Log($"Entrance to rejoin at full speed: surface {holding:F2} s holding right, {landing:F2} s easing landings; cave {caveSeconds:F2} s.");
        Assert.That(caveSeconds, Is.LessThan(surfaceSeconds), "The cave must be the faster route.");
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
