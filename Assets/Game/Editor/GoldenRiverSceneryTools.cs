using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Whole-level runtime Golden River playtest & verification tools (uses the real SceneryRenderer directly,
// with zero Editor-only scenery overrides).
public static class GoldenRiverSceneryTools
{
    const string Output = "docs/design/golden-river-backgrounds/whole-level-review";

    [MenuItem("LegendOfCat/Golden River/Play whole Golden River level")]
    public static void PlayWholeLevel()
    {
        BuildScenery.ImportGoldenRiverArt();
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Game/Scenes/Main.unity", OpenSceneMode.Single);
        SessionState.SetBool("GoldenRiverWholePlay", true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("LegendOfCat/Golden River/Capture whole-level runtime preview")]
    public static void CaptureWholeLevel()
    {
        BuildScenery.ImportGoldenRiverArt();
        SessionState.SetBool("GoldenRiverWholeCapture", true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Install()
    {
        EditorApplication.playModeStateChanged -= Entered;
        EditorApplication.playModeStateChanged += Entered;
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("GoldenRiverWholePlay", false))
        {
            SessionState.SetBool("GoldenRiverWholePlay", false);
            StartPlayable();
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("GoldenRiverWholeCapture", false))
        {
            SessionState.SetBool("GoldenRiverWholeCapture", false);
            int result = 0;
            try { CaptureAllBeats(); }
            catch (Exception error) { Debug.LogException(error); result = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(result);
            else EditorApplication.ExitPlaymode();
        }
    }

    static (string Name, Vector2 Spawn)[] WholeLevelWaypoints()
    {
        var start = MovementCourse.LevelOnePlatforms[0];
        var mill = MovementCourse.LevelOnePlatforms[6];
        var viaduct = MovementCourse.LevelOnePlatforms[21];
        var willow = MovementCourse.LevelOnePlatforms[33];
        var cp1 = MovementCourse.LevelOnePlatforms[MovementCourse.LevelOnePlatforms.Length - 1];
        var abbeyWest = MovementCourse.AscentPlatforms[8];
        var abbeyMid = MovementCourse.AscentPlatforms[18];
        var abbeyEast = MovementCourse.AscentPlatforms[28];
        var fortress = MovementCourse.AscentPlatforms[41];
        var citadelWest = MovementCourse.AscentPlatforms[68];
        var citadelMid = MovementCourse.AscentPlatforms[80];
        var citadelEast = MovementCourse.AscentPlatforms[89];
        var overlook = MovementCourse.AscentPlatforms[MovementCourse.AscentPlatforms.Length - 1];
        var roof = FinaleRoute.Platforms[17];
        var courtyard = FinaleRoute.Platforms[FinaleRoute.BeatStarts[1]];
        var crown = FinaleRoute.Platforms[FinaleRoute.BeatStarts[3]];
        var watchtower = FinaleRoute.Platforms[FinaleRoute.TowerTurn + 3];
        var exit = FinaleRoute.Last;
        return new (string, Vector2)[] {
            ("01-opening-valley", new Vector2(start.x - 4f, start.y + 1.27f)),
            ("02-watermill", new Vector2(mill.x - 2f, mill.y + 1.27f)),
            ("03-aqueduct", new Vector2(viaduct.x - 4f, viaduct.y + 1.27f)),
            ("04-catking-willow", new Vector2(willow.x - 6f, willow.y + 1.27f)),
            ("04a-catking-left", new Vector2(MovementCourse.LevelOnePlatforms[27].x, MovementCourse.LevelOnePlatforms[27].y + 1.27f)),
            ("05-checkpoint1", new Vector2(cp1.x - 2f, cp1.y + 1.27f)),
            ("05a-abbey-west", new Vector2(abbeyWest.x, abbeyWest.y + 1.27f)),
            ("05b-abbey-center", new Vector2(abbeyMid.x, abbeyMid.y + 1.27f)),
            ("05c-abbey-east", new Vector2(abbeyEast.x, abbeyEast.y + 1.27f)),
            ("06-hillside-fortress", new Vector2(fortress.x - 2f, fortress.y + 1.27f)),
            ("06a-citadel-west", new Vector2(citadelWest.x, citadelWest.y + 1.27f)),
            ("06b-citadel-center", new Vector2(citadelMid.x, citadelMid.y + 1.27f)),
            ("06c-citadel-east", new Vector2(citadelEast.x, citadelEast.y + 1.27f)),
            ("07-overlook-cp2", new Vector2(overlook.x, overlook.y + 1.27f)),
            ("08-roof-gardens", new Vector2(roof.x, roof.y + 1.27f)),
            ("09-broken-courtyard", new Vector2(courtyard.x - 2f, courtyard.y + 1.27f)),
            ("10-crown-keep", new Vector2(crown.x, crown.y + 1.27f)),
            ("11-watchtower", new Vector2(watchtower.x, watchtower.y + 1.27f)),
            ("12-sunlit-exit", new Vector2(exit.x - 5.5f, exit.y + 1.27f))
        };
    }

    static void StartPlayable()
    {
        var screen = UnityEngine.Object.FindFirstObjectByType<StarterScreen>();
        if (!screen)
        {
            var host = new GameObject("Starter screen host");
            screen = host.AddComponent<StarterScreen>();
        }
        screen.OpenLevel("golden-river");
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType);
        gameView.Show(); gameView.maximized = true; gameView.Focus();
    }

    static void CaptureAllBeats()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Golden River whole-level capture", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Golden River course");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        var cat = course.Cat;
        cat.GetComponent<CatInput>().enabled = false;
        var follow = root.GetComponentInChildren<CatCamera>();
        var camera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        scenery.SetWaterTime(12);
        foreach (var shot in WholeLevelWaypoints())
        {
            cat.RespawnAt(shot.Spawn);
            Physics2D.SyncTransforms();
            for (int step = 0; step < 20; step++)
            {
                cat.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
            }
            cat.transform.position = cat.GetComponent<Rigidbody2D>().position;
            cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(0);
            var caveStudy = root.GetComponentInChildren<CaveEntryStudy>();
            if (caveStudy) caveStudy.AdvanceVisuals(0);
            follow.Snap(); follow.Follow(0);
            Vector3 view = camera.transform.position;
            scenery.ApplyView(view.x, view.y);
            var tex = Render(camera, 1920);
            File.WriteAllBytes($"{Output}/{shot.Name}-1920.png", tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
        // River-level fall checks under Crown Keep and Hillside Fortress
        foreach (var fall in new (string Name, float X, float Y)[] {
            ("12-fall-fortress", 774f, 1.5f),
            ("13-fall-crown-keep", 1805f, 2.0f)
        })
        {
            scenery.ApplyView(fall.X, fall.Y);
            var tex = Render(camera, 1920);
            File.WriteAllBytes($"{Output}/{fall.Name}-1920.png", tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
        Debug.Log("Captured 13 whole-level Golden River runtime stills into " + Output);
    }

    static Texture2D Render(Camera camera, int width)
    {
        int height = Mathf.RoundToInt(width * 9f / 16f);
        var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        var previousTarget = camera.targetTexture;
        var previousRect = camera.rect;
        var previousAspect = camera.aspect;
        var previousActive = RenderTexture.active;
        camera.targetTexture = target;
        camera.rect = new Rect(0, 0, 1, 1);
        camera.aspect = 16f / 9f;
        camera.Render();
        RenderTexture.active = target;
        var shot = new Texture2D(width, height, TextureFormat.RGB24, false);
        shot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        shot.Apply();
        camera.targetTexture = previousTarget;
        camera.rect = previousRect;
        camera.aspect = previousAspect;
        RenderTexture.active = previousActive;
        target.Release();
        UnityEngine.Object.Destroy(target);
        return shot;
    }
}
