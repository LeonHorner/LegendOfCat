using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class DescentCameraTests
{
    GameObject root;
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static void Call(object value, string method, params object[] args) => value.GetType().GetMethod(method,
        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(value, args);
    [UnityTest]
    public IEnumerator CaveCameraShowsTheFloorBelowJumpsWithTheWideCaveViewAndSameRenderers()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Connected cave camera"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = root.GetComponentInChildren(Runtime("CatController")); ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var follow = root.GetComponentInChildren(Runtime("CatCamera")); var camera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren(Runtime("SceneryRenderer")); var cave = root.GetComponentInChildren(Runtime("CaveEntryStudy"));
        var route = Runtime("CaveRoute"); float origin = (float)route.GetProperty("Origin").GetValue(null);
        var fissure = root.GetComponentsInChildren<MeshRenderer>().Single(r => r.name == "Permanent recessed cave rock");
        Assert.That(fissure.bounds.max.y, Is.LessThan(-4.3f), "The cave backdrop must not cover the main route above the riverbed.");
        var mouth = root.GetComponentsInChildren<MeshRenderer>().Single(r => r.name == "Layered recessed entrance alcove");
        var mouthVertices = mouth.GetComponent<MeshFilter>().sharedMesh.vertices;
        var roof = (Vector2[])Runtime("CaveTerrainLayout").GetField("EntryRoof").GetValue(null);
        foreach (var vertex in mouthVertices.Take(13).Where(v => v.y > -4.3f))
        {
            bool underSolid = (bool)route.GetMethod("Contains").Invoke(null, new object[] { roof, (Vector2)vertex });
            Assert.That(underSolid, Is.True, "The upper alcove seam must be buried in solid roof, never across main-route sky.");
        }
        var renderers = root.GetComponentsInChildren<Renderer>(); var enabled = renderers.Select(r => r.enabled).ToArray();
        int mask = camera.cullingMask; var layers = renderers.Select(r => r.gameObject.layer).ToArray();
        var mode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try
        {
            foreach (var p in new[] { new Vector2(99.4f, -18.08f), new Vector2(44, -12.16f), new Vector2(101.5f, -26.03f), new Vector2(157, -14.28f) })
            {
                Call(cat, "RespawnAt", p + new Vector2(origin, .045f)); Physics2D.SyncTransforms();
                for (int i = 0; i < 200; i++) Frame(cat, cave, follow, scenery);
                float bottom = camera.transform.position.y - camera.orthographicSize, top = camera.transform.position.y + camera.orthographicSize;
                Assert.That(top, Is.LessThan(-3.2f), "The main route and river must be above the cave view.");
                Assert.That(cat.transform.position.y, Is.InRange(bottom, top));
                // The cave opens the view; the main river stays above it all the same.
                Assert.That(camera.orthographicSize, Is.EqualTo(5.5f * 1.3f).Within(.02f));
                // The sky grows with the wider view, so no dark void shows above it at the cave mouths.
                var sky = root.GetComponentsInChildren<MeshRenderer>().First(r => r.transform.parent.name == "Painted depth 0");
                float halfWidth = camera.orthographicSize * 16 / 9, middle = camera.transform.position.x;
                Assert.That(sky.bounds.min.y < bottom && sky.bounds.max.y > top && sky.bounds.min.x < middle - halfWidth && sky.bounds.max.x > middle + halfWidth,
                    Is.True, "The sky must fill the widened cave view.");
                Assert.That(camera.transform.position.z, Is.EqualTo(-10).Within(.001f));
                Assert.That(camera.cullingMask, Is.EqualTo(mask));
                if (p.x == 99.4f) Assert.That(-26.3f, Is.InRange(bottom, top), "The catch below the waterfall shelves is visible before takeoff.");
                if (p.x == 157) Assert.That(-17.6f, Is.InRange(bottom, top), "The seep gully is visible from the shelves.");
                if (p.x == 101.5f) Assert.That(-26.5f, Is.InRange(bottom, top), "Catch must become visible during a fall.");
            }
            // The camera switches no renderers; only the roof cover over the river comes on in the cave.
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i].name == "Roof cover seen from inside") Assert.That(renderers[i].enabled, Is.True, "In the cave the roof hides the river.");
                else Assert.That(renderers[i].enabled, Is.EqualTo(enabled[i]), renderers[i].name);
            Assert.That(renderers.Select(r => r.gameObject.layer), Is.EqualTo(layers));
        }
        finally { Physics2D.simulationMode = mode; }
        yield return new ExitPlayMode();
    }
    // A developer jump or respawn straight into the cave shows the wide cave view on its first frame.
    [UnityTest]
    public IEnumerator AJumpStraightIntoTheCaveOpensTheCaveViewAtOnce()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Cave jump camera"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = root.GetComponentInChildren(Runtime("CatController")); ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var follow = root.GetComponentInChildren(Runtime("CatCamera")); var camera = follow.GetComponent<Camera>();
        float origin = (float)Runtime("CaveRoute").GetProperty("Origin").GetValue(null);
        Call(follow, "Follow", .02f);
        Assert.That(camera.orthographicSize, Is.EqualTo(5.5f).Within(.02f), "The surface view.");
        Call(cat, "RespawnAt", new Vector2(origin + 44, -12.16f + .045f)); Call(follow, "Snap"); Call(follow, "Follow", .02f);
        Assert.That(camera.orthographicSize, Is.EqualTo(5.5f * 1.3f).Within(.02f), "The first frame in the fountain hall.");
        yield return new ExitPlayMode();
    }
    // One rendered frame in the engine's order: physics, then Update (the cave's visuals, such as the
    // roof cover), then LateUpdate (the camera and scenery).
    static void Frame(Component cat, Component cave, Component follow, Component scenery, bool physics = true)
    {
        if (physics) { Call(cat, "FixedUpdate"); Physics2D.Simulate(.02f); }
        Call(cave, "AdvanceVisuals", .02f); Call(follow, "Follow", .02f); if (scenery) Call(scenery, "LateUpdate");
    }
    // How strongly the roof cover over the river is drawn: zero while its renderer is off.
    static float CoverShown(GameObject root)
    {
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            if (renderer.name == "Roof cover seen from inside") return renderer.enabled ? renderer.sharedMaterial.GetFloat("_Opacity") : 0;
        Assert.Fail("No roof cover"); return 0;
    }
    // A jump straight into the cave hides the river above it from the first frame on: the roof cover
    // knows Mika is underground before the camera has moved.
    [UnityTest]
    public IEnumerator AJumpStraightIntoTheCaveHidesTheRiverFromTheFirstFrame()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Cave jump cover"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = root.GetComponentInChildren(Runtime("CatController")); ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var follow = root.GetComponentInChildren(Runtime("CatCamera")); var cave = root.GetComponentInChildren(Runtime("CaveEntryStudy"));
        float origin = (float)Runtime("CaveRoute").GetProperty("Origin").GetValue(null);
        Frame(cat, cave, follow, null, false);
        Assert.That(CoverShown(root), Is.Zero, "On the surface the river shows.");
        Call(cat, "RespawnAt", new Vector2(origin + 44, -12.16f + .045f)); Call(follow, "Snap");
        Frame(cat, cave, follow, null, false);
        Assert.That(CoverShown(root), Is.EqualTo(1), "The first frame in the fountain hall covers the river.");
        yield return new ExitPlayMode();
    }
    // Developer flight out of the cave and back onto the main route returns the view to the surface.
    [UnityTest]
    public IEnumerator FlyingOutOfTheCaveReturnsTheViewToTheSurface()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Cave flight camera"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = root.GetComponentInChildren(Runtime("CatController")); ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var follow = root.GetComponentInChildren(Runtime("CatCamera")); var camera = follow.GetComponent<Camera>();
        var cave = root.GetComponentInChildren(Runtime("CaveEntryStudy"));
        float origin = (float)Runtime("CaveRoute").GetProperty("Origin").GetValue(null);
        var bank15 = ((Vector3[])Runtime("MovementCourse").GetField("AscentPlatforms").GetValue(null))[15];
        var mode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try
        {
            Call(cat, "RespawnAt", new Vector2(origin + 44, -12.16f + .045f)); Physics2D.SyncTransforms();
            for (int i = 0; i < 60; i++) Frame(cat, cave, follow, null);
            Assert.That(camera.transform.position.y, Is.LessThan(-3.2f), "The view is in the cave.");
            var body = cat.GetComponent<Rigidbody2D>();
            var target = (Vector2)course.transform.TransformPoint(new Vector3(bank15.x, bank15.y + 1.4f));
            cat.GetType().GetProperty("FlyCollision").SetValue(cat, false); cat.GetType().GetProperty("Flying").SetValue(cat, true);
            for (int i = 0; i < 400 && Vector2.Distance(body.position, target) > .3f; i++)
            {
                cat.GetType().GetProperty("FlyDirection").SetValue(cat, (target - body.position).normalized); Frame(cat, cave, follow, null);
            }
            cat.GetType().GetProperty("FlyDirection").SetValue(cat, Vector2.zero); cat.GetType().GetProperty("Flying").SetValue(cat, false);
            for (int i = 0; i < 120; i++) Frame(cat, cave, follow, null);
            Assert.That((bool)cat.GetType().GetProperty("Grounded").GetValue(cat), Is.True, "Mika stands on bank 15.");
            Assert.That(camera.transform.position.y, Is.GreaterThan(0), "The view returned to the surface.");
            Assert.That(camera.orthographicSize, Is.EqualTo(5.5f).Within(.02f), "The surface zoom.");
            Assert.That(CoverShown(root), Is.Zero, "The river shows again.");
        }
        finally { Physics2D.simulationMode = mode; }
        yield return new ExitPlayMode();
    }
    // An invulnerable cat may fly out of the cave and stop on the river, beside the cave or right
    // above it: the view and the river come back as on the surface.
    [UnityTest]
    public IEnumerator FlyingOutOfTheCaveOntoTheRiverReturnsTheViewToTheSurface()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Cave flight to the river"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        var cat = root.GetComponentInChildren(Runtime("CatController")); ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        var follow = root.GetComponentInChildren(Runtime("CatCamera")); var camera = follow.GetComponent<Camera>();
        var cave = root.GetComponentInChildren(Runtime("CaveEntryStudy"));
        float origin = (float)Runtime("CaveRoute").GetProperty("Origin").GetValue(null);
        float surface = (float)Runtime("WaterRecovery").GetField("SurfaceY").GetValue(null);
        cat.GetType().GetProperty("Invulnerable").SetValue(cat, true);
        var body = cat.GetComponent<Rigidbody2D>();
        var mode = Physics2D.simulationMode; Physics2D.simulationMode = SimulationMode2D.Script;
        try
        {
            foreach (float x in new[] { -30f, 28 })
            {
                Call(cat, "RespawnAt", new Vector2(origin + 44, -12.16f + .045f)); Physics2D.SyncTransforms();
                for (int i = 0; i < 60; i++) Frame(cat, cave, follow, null);
                Assert.That(CoverShown(root), Is.EqualTo(1), "In the cave the roof hides the river.");
                var target = (Vector2)course.transform.TransformPoint(new Vector3(origin + x, surface + .6f));
                cat.GetType().GetProperty("FlyCollision").SetValue(cat, false); cat.GetType().GetProperty("Flying").SetValue(cat, true);
                for (int i = 0; i < 600 && Vector2.Distance(body.position, target) > .3f; i++)
                {
                    cat.GetType().GetProperty("FlyDirection").SetValue(cat, (target - body.position).normalized); Frame(cat, cave, follow, null);
                }
                cat.GetType().GetProperty("FlyDirection").SetValue(cat, Vector2.zero); cat.GetType().GetProperty("Flying").SetValue(cat, false);
                for (int i = 0; i < 120; i++) Frame(cat, cave, follow, null);
                Assert.That((bool)cat.GetType().GetProperty("Grounded").GetValue(cat), Is.True, "Mika stands on the river at " + x);
                Assert.That(CoverShown(root), Is.Zero, "The river shows again at " + x);
                Assert.That(camera.orthographicSize, Is.EqualTo(5.5f).Within(.02f), "The surface zoom at " + x);
                Assert.That(camera.transform.position.y, Is.GreaterThan(-1), "The view returned to the surface at " + x);
            }
        }
        finally { Physics2D.simulationMode = mode; }
        yield return new ExitPlayMode();
    }
    // The wet rock and rippling light on the back wall follow the waterfall lake's real shore.
    [UnityTest]
    public IEnumerator TheBackWallLightsTheWaterfallLakeWhereItIs()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        root = new GameObject("Cave lake wall"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        Material water = null; int walls = 0;
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>()) if (renderer.name == "Waterfall lake water") water = renderer.sharedMaterial;
        Assert.That(water, Is.Not.Null);
        // Every renderer drawing the back wall (the CAVE_WALL shader path) lights the same lake.
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            if (renderer.sharedMaterial && renderer.sharedMaterial.IsKeywordEnabled("CAVE_WALL"))
            {
                walls++; Assert.That(renderer.sharedMaterial.GetVector("_Lake"), Is.EqualTo(water.GetVector("_Lake")), renderer.name + " uses the lake's own water line and shores.");
            }
        Assert.That(walls, Is.GreaterThan(0), "The back wall is drawn.");
        yield return new ExitPlayMode();
    }
    [UnityTearDown] public IEnumerator Cleanup() { if (Application.isPlaying) { if (root) UnityEngine.Object.Destroy(root); yield return null; yield return new ExitPlayMode(); } }
}
