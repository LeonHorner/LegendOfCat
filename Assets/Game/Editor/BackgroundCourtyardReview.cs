using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Milestone 1 Editor-only forest-plus-ruin sample on the real Broken Courtyard course.
// Keeps all prototype artwork under Assets/Game/Editor, outside player packages and runtime SceneryRenderer.
public static class BackgroundCourtyardReview
{
    const string CourtyardArt = "Assets/Game/Editor/BackgroundCourtyardArt/";
    const string AscentArt = "Assets/Game/Editor/BackgroundAscentArt/";
    const string Output = "docs/design/golden-river-backgrounds/courtyard-sample-review";
    const float PixelsPerUnit = 100f;
    const float RuinPixelsPerUnit = 108f;
    const float RuinAnchorX = 1416f;
    const float BaseCameraY = 10.5f;

    static Camera liveCamera;
    static Transform livePanels;

    [MenuItem("LegendOfCat/Golden River/Play background courtyard sample")]
    public static void Play()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool("BackgroundCourtyardPlayable", true);
        EditorApplication.EnterPlaymode();
    }

    // Invocable via -executeMethod BackgroundCourtyardReview.OpenForLiveReview when launching interactive Unity.
    public static void OpenForLiveReview()
    {
        ImportTextures();
        EditorApplication.delayCall += () => {
            if (!EditorApplication.isPlayingOrWillChangePlaymode) Play();
        };
    }

    [MenuItem("LegendOfCat/Golden River/Capture background courtyard sample")]
    public static void Record()
    {
        ImportTextures();
        SessionState.SetBool(nameof(BackgroundCourtyardReview), true);
        EditorApplication.EnterPlaymode();
    }

    // Fast 2-shot live-iteration preview (switchback + exit at 1920x1080) without generating the full 30-PNG pack.
    public static void RecordQuick()
    {
        ImportTextures();
        SessionState.SetBool("BackgroundCourtyardQuick", true);
        EditorApplication.EnterPlaymode();
    }

    static void ImportTextures()
    {
        foreach (string path in new[] {
            CourtyardArt + "courtyard-ruin-magenta-v1.png",
            CourtyardArt + "courtyard-taper-right-v1.png",
            CourtyardArt + "courtyard-ruin-connected-v1.png"
        }) {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new InvalidOperationException("Missing texture importer for " + path);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    static double autoLaunchReadyAt = -1;

    [InitializeOnLoadMethod]
    static void Install()
    {
        EditorApplication.playModeStateChanged -= Entered;
        EditorApplication.playModeStateChanged += Entered;
        if (EditorApplication.isPlaying && GameObject.Find("Playable Golden River courtyard sample")) {
            SessionState.SetBool("BackgroundCourtyardRestart", true);
            EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
            return;
        }
        const string autoLaunchFlag = "artifacts/background-courtyard/open-live.flag";
        if (!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && File.Exists(autoLaunchFlag)) {
            autoLaunchReadyAt = -1;
            EditorApplication.update -= WaitForMainWindowThenPlay;
            EditorApplication.update += WaitForMainWindowThenPlay;
        }
    }

    static void WaitForMainWindowThenPlay()
    {
        const string autoLaunchFlag = "artifacts/background-courtyard/open-live.flag";
        if (!File.Exists(autoLaunchFlag) || EditorApplication.isPlayingOrWillChangePlaymode) {
            EditorApplication.update -= WaitForMainWindowThenPlay;
            return;
        }
        if (EditorWindow.focusedWindow == null) return;
        if (autoLaunchReadyAt < 0) {
            autoLaunchReadyAt = EditorApplication.timeSinceStartup + 0.5;
            return;
        }
        if (EditorApplication.timeSinceStartup < autoLaunchReadyAt) return;
        EditorApplication.update -= WaitForMainWindowThenPlay;
        File.Delete(autoLaunchFlag);
        Play();
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool("BackgroundCourtyardRestart", false)) {
            SessionState.SetBool("BackgroundCourtyardRestart", false);
            EditorApplication.delayCall += Play;
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundCourtyardPlayable", false)) {
            SessionState.SetBool("BackgroundCourtyardPlayable", false);
            StartPlayable();
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundCourtyardQuick", false)) {
            SessionState.SetBool("BackgroundCourtyardQuick", false);
            int qResult = 0;
            try { CaptureQuick(); }
            catch (Exception error) { Debug.LogException(error); qResult = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(qResult);
            else EditorApplication.ExitPlaymode();
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(nameof(BackgroundCourtyardReview), false)) return;
        SessionState.SetBool(nameof(BackgroundCourtyardReview), false);
        int result = 0;
        try { Capture(); }
        catch (Exception error) { Debug.LogException(error); result = 1; }
        if (Application.isBatchMode) EditorApplication.Exit(result);
        else EditorApplication.ExitPlaymode();
    }

    static void StartPlayable()
    {
        var root = new GameObject("Playable Golden River courtyard sample");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        course.StartFinalePreview();
        // Spawn Mika on the lower Broken Courtyard wall bank so the switchback, ruin and forest approach are right in view.
        var bank = FinaleRoute.Platforms[FinaleRoute.BeatStarts[1]];
        var spawn = new Vector2(bank.x - 4f, bank.y + 1.27f);
        course.Run.TryActivateCheckpoint(2, spawn, true);
        course.Cat.RespawnAt(spawn);
        var follow = root.GetComponentInChildren<CatCamera>();
        follow.Snap(); follow.Follow(0);
        liveCamera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        ToggleReplacedProductionScenery(scenery, false);
        livePanels = BuildSampleLayers(root.transform, LoadTextures(), split: true);
        PositionLayers(livePanels, liveCamera.transform.position);
        Camera.onPreCull -= FollowLiveCamera;
        Camera.onPreCull += FollowLiveCamera;
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType);
        gameView.Show(); gameView.maximized = true; gameView.Focus();
        Debug.Log("Playable Broken Courtyard forest-plus-ruin sample ready. A/D move, Space jumps, R retries locally.");
    }

    static void FollowLiveCamera(Camera camera)
    {
        if (!EditorApplication.isPlaying || !liveCamera || !livePanels) {
            Camera.onPreCull -= FollowLiveCamera;
            return;
        }
        if (camera != liveCamera) return;
        PositionLayers(livePanels, liveCamera.transform.position);
    }

    static Texture2D[] LoadTextures()
    {
        var ruin = AssetDatabase.LoadAssetAtPath<Texture2D>(CourtyardArt + "courtyard-ruin-connected-v1.png");
        var near = AssetDatabase.LoadAssetAtPath<Texture2D>(AscentArt + "wooded-valley-connected-v1.png");
        var far = AssetDatabase.LoadAssetAtPath<Texture2D>(AscentArt + "distant-ridges-connected-v1.png");
        if (!ruin || !near || !far) throw new InvalidOperationException("Failed to load courtyard sample textures.");
        return new[] { ruin, near, far };
    }

    static void ToggleReplacedProductionScenery(SceneryRenderer scenery, bool active)
    {
        foreach (string child in new[] { "Painted depth 1", "Painted depth 2", "Unique crown hillside" }) {
            var t = scenery.transform.Find(child);
            if (t) t.gameObject.SetActive(active);
        }
    }

    static Transform BuildSampleLayers(Transform parent, Texture2D[] textures, bool split)
    {
        var container = new GameObject(split ? "Courtyard sample layers (split)" : "Courtyard sample layers (whole)").transform;
        container.SetParent(parent, false);
        for (int i = 0; i < textures.Length; i++) {
            if (split) {
                AddPanel(container, textures[i], i, 0f, 0.5f);
                AddPanel(container, textures[i], i, 0.5f, 1f);
            } else {
                AddPanel(container, textures[i], i, 0f, 1f);
            }
        }
        return container;
    }

    static void AddPanel(Transform parent, Texture2D texture, int layer, float start, float end)
    {
        var item = new GameObject($"Layer {layer} UV {start:0.##}");
        item.transform.SetParent(parent, false);
        float density = layer == 0 ? RuinPixelsPerUnit : PixelsPerUnit;
        float width = texture.width / density;
        float height = texture.height / density;
        float left = -width * 0.5f;
        var mesh = new Mesh { name = item.name + " mesh" };
        mesh.vertices = new[] {
            new Vector3(left + start * width, 0f, 0f),
            new Vector3(left + end * width, 0f, 0f),
            new Vector3(left + start * width, height, 0f),
            new Vector3(left + end * width, height, 0f)
        };
        mesh.uv = new[] {
            new Vector2(start, 0f), new Vector2(end, 0f),
            new Vector2(start, 1f), new Vector2(end, 1f)
        };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateBounds();
        item.AddComponent<MeshFilter>().sharedMesh = mesh;
        var material = new Material(Shader.Find("LegendOfCat/BackgroundStudy"));
        material.mainTexture = texture;
        material.SetFloat("_Cutout", 1f);
        material.SetFloat("_AlphaFloor", 0.5f);
        if (layer == 0) {
            // Mid-distance Broken Courtyard ruin: crispest background plane, calmer than playable platforms.
            material.SetFloat("_Fog", 0.08f);
            material.SetFloat("_Saturation", 0.92f);
            material.SetFloat("_Brightness", 0.97f);
            material.SetColor("_FogTint", new Color(0.68f, 0.68f, 0.83f));
        } else if (layer == 1) {
            // Near wooded valley behind the open arches: noticeably softer atmospheric haze so closer ruin dominates.
            material.SetFloat("_Fog", 0.34f);
            material.SetFloat("_Saturation", 0.70f);
            material.SetFloat("_Brightness", 0.99f);
            material.SetColor("_FogTint", new Color(0.69f, 0.70f, 0.85f));
        } else {
            // Distant lavender wooded ridges: quietest land plane.
            material.SetFloat("_Fog", 0.45f);
            material.SetFloat("_Saturation", 0.52f);
            material.SetFloat("_Brightness", 1.01f);
            material.SetColor("_FogTint", new Color(0.70f, 0.71f, 0.86f));
        }
        item.AddComponent<MeshRenderer>().sharedMaterial = material;
        float z = layer == 0 ? 11f : layer == 1 ? 16f : 24f;
        item.transform.localPosition = new Vector3(0f, -5.5f, z);
    }

    static void PositionLayers(Transform parent, Vector3 view)
    {
        parent.position = new Vector3(view.x, view.y, 0f);
        float climb = Mathf.Max(0f, view.y - BaseCameraY);
        foreach (Transform child in parent) {
            var p = child.localPosition;
            if (Mathf.Approximately(p.z, 11f)) {
                p.x = -(view.x - RuinAnchorX) * SceneryRenderer.FinaleRuinTravel;
                p.y = -5.5f - climb * 0.16f;
            } else if (Mathf.Approximately(p.z, 16f)) {
                p.x = -(view.x - RuinAnchorX) * SceneryRenderer.ValleyTravel;
                p.y = -5.5f - climb * 0.12f;
            } else {
                p.x = -(view.x - RuinAnchorX) * SceneryRenderer.CanopyTravel;
                p.y = -4.6f - climb * 0.08f;
            }
            child.localPosition = p;
        }
    }

    static void CaptureQuick()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Background courtyard quick preview", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Actual Golden River course");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        course.StartFinalePreview();
        var cat = course.Cat;
        cat.GetComponent<CatInput>().enabled = false;
        var follow = root.GetComponentInChildren<CatCamera>();
        var camera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        scenery.SetWaterTime(12);
        var textures = LoadTextures();
        var layers = BuildSampleLayers(root.transform, textures, split: true);
        ToggleReplacedProductionScenery(scenery, false);
        foreach (var shot in new (string Name, int Index)[] {
            ("quick-switchback", FinaleRoute.CourtyardTurn),
            ("quick-exit", FinaleRoute.CourtyardTurn + 8)
        }) {
            var p = FinaleRoute.Platforms[shot.Index];
            cat.RespawnAt(new Vector2(p.x, p.y + 1.22f));
            Physics2D.SyncTransforms();
            for (int step = 0; step < 20; step++) {
                cat.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
            }
            cat.transform.position = cat.GetComponent<Rigidbody2D>().position;
            cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(0);
            follow.Snap(); follow.Follow(0);
            Vector3 view = camera.transform.position;
            scenery.ApplyView(view.x, view.y);
            PositionLayers(layers, view);
            var tex = Render(camera, 1920);
            File.WriteAllBytes($"{Output}/{shot.Name}-1920.png", tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
        Debug.Log("Quick 2-shot courtyard preview captured.");
    }

    static void Capture()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Background courtyard sample", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Actual Golden River course");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        course.StartFinalePreview();
        var cat = course.Cat;
        cat.GetComponent<CatInput>().enabled = false;
        var follow = root.GetComponentInChildren<CatCamera>();
        var camera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        scenery.SetWaterTime(12);
        var textures = LoadTextures();
        if (textures[0].width != 2220 || textures[0].height != 768)
            throw new InvalidOperationException($"Courtyard ruin texture resized on import: {textures[0].width}x{textures[0].height}");
        if (textures[1].width != 3960 || textures[1].height != 724 || textures[2].width != 3960 || textures[2].height != 724)
            throw new InvalidOperationException("Connected forest textures resized on import.");

        var split = BuildSampleLayers(root.transform, textures, split: true);
        var whole = BuildSampleLayers(root.transform, textures, split: false);
        whole.gameObject.SetActive(false);

        var shots = new (string Name, int FinaleIndex, float OffsetX)[] {
            ("01-forest-approach", 19, 0f),
            ("02-courtyard-base", FinaleRoute.BeatStarts[1], -1f),
            ("03-courtyard-switchback", FinaleRoute.CourtyardTurn, 0f),
            ("04-courtyard-terrace", FinaleRoute.CourtyardTurn + 4, 0f),
            ("05-courtyard-exit", FinaleRoute.CourtyardTurn + 8, 0f)
        };

        string log = $"Unity {Application.unityVersion}\n"
            + $"Ruin texture: {textures[0].width}x{textures[0].height} ({textures[0].width / PixelsPerUnit:F2}x{textures[0].height / PixelsPerUnit:F2} units @ {PixelsPerUnit} tx/u)\n"
            + $"Near forest: {textures[1].width}x{textures[1].height}, Far ridges: {textures[2].width}x{textures[2].height}\n"
            + $"1080p demand: {1080f / 11f:F3} tx/u. Travel: 0.22 (ruin) / 0.14 (near) / 0.08 (far).\n";

        Vector3 firstView = Vector3.zero, lastView = Vector3.zero;
        for (int s = 0; s < shots.Length; s++) {
            var p = FinaleRoute.Platforms[shots[s].FinaleIndex];
            cat.RespawnAt(new Vector2(p.x + shots[s].OffsetX, p.y + 1.22f));
            Physics2D.SyncTransforms();
            for (int step = 0; step < 20; step++) {
                cat.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
            }
            cat.transform.position = cat.GetComponent<Rigidbody2D>().position;
            cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(0);
            follow.Snap(); follow.Follow(0);
            Vector3 view = camera.transform.position;
            if (s == 0) firstView = view;
            lastView = view;
            scenery.ApplyView(view.x, view.y);

            // Before (existing production SceneryRenderer)
            split.gameObject.SetActive(false);
            ToggleReplacedProductionScenery(scenery, true);
            Save(camera, 960, shots[s].Name + "-before");

            // After (Milestone 1 forest-plus-ruin sample)
            ToggleReplacedProductionScenery(scenery, false);
            split.gameObject.SetActive(true);
            PositionLayers(split, view);
            CheckCoverage(textures, view, shots[s].Name);
            foreach (int width in new[] { 1920, 960, 640 }) Save(camera, width, shots[s].Name + "-" + width);
            log += $"Shot {shots[s].Name}: platform[{shots[s].FinaleIndex}] cam=({view.x:F2}, {view.y:F2})\n";
        }

        // Split-vs-continuous equivalence check across the courtyard sweep
        double maxError = 0;
        for (int i = 0; i <= 10; i++) {
            float t = i / 10f;
            var view = Vector3.Lerp(firstView, lastView, t);
            view.y = Mathf.Lerp(10.5f, 15.5f, Mathf.Sin(t * Mathf.PI));
            scenery.ApplyView(view.x, view.y);
            PositionLayers(split, view);
            PositionLayers(whole, view);
            whole.gameObject.SetActive(false); split.gameObject.SetActive(true);
            var aTex = Render(camera, 960);
            split.gameObject.SetActive(false); whole.gameObject.SetActive(true);
            var bTex = Render(camera, 960);
            var a = aTex.GetPixels32(); var b = bTex.GetPixels32();
            double err = 0;
            for (int k = 0; k < a.Length; k++)
                err += Math.Abs(a[k].r - b[k].r) + Math.Abs(a[k].g - b[k].g) + Math.Abs(a[k].b - b[k].b);
            maxError = Math.Max(maxError, err / (a.Length * 3));
            UnityEngine.Object.Destroy(aTex); UnityEngine.Object.Destroy(bTex);
        }
        log += $"Max split-vs-continuous mean RGB error (0-255): {maxError:F6}\n";
        File.WriteAllText(Output + "/measurements.txt", log);
        if (maxError > 0.1) throw new InvalidOperationException("Split panel rendering diverged from continuous texture.");
        Debug.Log("Courtyard forest-plus-ruin sample capture completed successfully.");
    }

    static void CheckCoverage(Texture2D[] textures, Vector3 view, string label)
    {
        const float halfView = 5.5f * 16f / 9f;
        for (int i = 1; i < textures.Length; i++) {
            float travel = i == 1 ? SceneryRenderer.ValleyTravel : SceneryRenderer.CanopyTravel;
            float halfW = textures[i].width / PixelsPerUnit * 0.5f;
            float drift = (view.x - RuinAnchorX) * travel;
            if (-halfW - drift > -halfView || halfW - drift < halfView)
                throw new InvalidOperationException($"Forest layer {i} ends inside viewport at {label} (camX={view.x:F2}).");
        }
        // Landmark slopes naturally taper to alpha=0 on both sides; no core-viewport side-edge assertion needed beyond forest coverage.
    }

    static Texture2D Render(Camera camera, int width)
    {
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(width, width * 9 / 16, 24);
        camera.targetTexture = target; camera.rect = new Rect(0, 0, 1, 1); camera.aspect = 16f / 9f;
        camera.Render(); RenderTexture.active = target;
        var pixels = new Texture2D(width, width * 9 / 16, TextureFormat.RGB24, false);
        pixels.ReadPixels(new Rect(0, 0, pixels.width, pixels.height), 0, 0); pixels.Apply();
        camera.targetTexture = null; RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target);
        return pixels;
    }

    static void Save(Camera camera, int width, string name)
    {
        var pixels = Render(camera, width);
        File.WriteAllBytes($"{Output}/{name}.png", pixels.EncodeToPNG());
        var colors = pixels.GetPixels();
        for (int i = 0; i < colors.Length; i++) { float g = colors[i].grayscale; colors[i] = new Color(g, g, g); }
        pixels.SetPixels(colors); pixels.Apply();
        File.WriteAllBytes($"{Output}/{name}-gray.png", pixels.EncodeToPNG());
        UnityEngine.Object.Destroy(pixels);
    }
}
