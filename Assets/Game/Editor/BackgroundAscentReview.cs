using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bounded art trial on the real course. Editor-only paintings never enter player packages.
public static class BackgroundAscentReview
{
    const string Art = "Assets/Game/Editor/BackgroundAscentArt/";
    const string Output = "docs/design/golden-river-backgrounds/checkpoint-connection-review";
    const float PixelsPerUnit = 100;
    const float OriginalWidth = 2172f / PixelsPerUnit;
    static Camera liveCamera;
    static Transform livePanels;
    static Vector3 liveAnchor;

    [MenuItem("LegendOfCat/Golden River/Play background ascent trial")]
    public static void Play()
    {
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Single);
        SessionState.SetBool("BackgroundAscentPlayable", true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("LegendOfCat/Golden River/Capture background ascent trial")]
    public static void Record()
    {
        foreach (string name in new[] { "wooded-valley-v1", "distant-ridges-v1",
            "wooded-valley-continuation-v1", "distant-ridges-continuation-v1",
            "wooded-valley-connected-v1", "distant-ridges-connected-v1" }) {
            string path = Art + name + ".png";
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        SessionState.SetBool(nameof(BackgroundAscentReview), true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Install()
    {
        EditorApplication.playModeStateChanged -= Entered;
        EditorApplication.playModeStateChanged += Entered;
        // A script reload clears the runtime renderer's nonserialized caches.
        // Restart this disposable review scene instead of keeping a half-restored course.
        if (EditorApplication.isPlaying && GameObject.Find("Playable Golden River background trial")) {
            SessionState.SetBool("BackgroundAscentRestart", true);
            EditorApplication.delayCall += () => EditorApplication.isPlaying = false;
        }
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool("BackgroundAscentRestart", false)) {
            SessionState.SetBool("BackgroundAscentRestart", false);
            EditorApplication.delayCall += Play;
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundAscentPlayable", false)) {
            SessionState.SetBool("BackgroundAscentPlayable", false);
            StartPlayable();
            return;
        }
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(nameof(BackgroundAscentReview), false)) return;
        SessionState.SetBool(nameof(BackgroundAscentReview), false);
        int result = 0;
        try { Capture(); }
        catch (Exception error) { Debug.LogException(error); result = 1; }
        if (Application.isBatchMode) EditorApplication.Exit(result);
        else EditorApplication.ExitPlaymode();
    }

    static void StartPlayable()
    {
        var root = new GameObject("Playable Golden River background trial");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        var platform = MovementCourse.AscentPlatforms[77];
        var spawn = new Vector2(platform.x, platform.y + .52f);
        course.Run.TryActivateCheckpoint(1, spawn, true);
        course.Cat.RespawnAt(spawn);
        var follow = root.GetComponentInChildren<CatCamera>();
        follow.Snap(); follow.Follow(0);
        liveCamera = follow.GetComponent<Camera>();
        liveAnchor = liveCamera.transform.position;
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        scenery.transform.Find("Painted depth 1").gameObject.SetActive(false);
        scenery.transform.Find("Painted depth 2").gameObject.SetActive(false);
        livePanels = new GameObject("Native-density trial paintings").transform;
        livePanels.SetParent(root.transform, false);
        for (int i = 0; i < 2; i++) {
            var texture = LoadConnected(i);
            AddPanel(livePanels, texture, i, 0, .5f);
            AddPanel(livePanels, texture, i, .5f, 1);
        }
        Position(livePanels, liveAnchor, liveAnchor);
        Camera.onPreCull -= FollowLiveCamera;
        Camera.onPreCull += FollowLiveCamera;
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType);
        gameView.Show(); gameView.maximized = true; gameView.Focus();
        Debug.Log("Playable background trial ready at ascent platform 77; connected artwork covers the route to checkpoint 2.");
    }

    static void FollowLiveCamera(Camera camera)
    {
        if (!EditorApplication.isPlaying || !liveCamera || !livePanels) {
            Camera.onPreCull -= FollowLiveCamera;
            return;
        }
        if (camera != liveCamera) return;
        Position(livePanels, liveAnchor, liveCamera.transform.position);
    }

    static void Capture()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Background ascent trial", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Actual Golden River course");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        var cat = course.Cat;
        cat.GetComponent<CatInput>().enabled = false;
        var p = MovementCourse.AscentPlatforms[77];
        cat.RespawnAt(new Vector2(p.x, p.y + 1.22f));
        Physics2D.SyncTransforms();
        for (int step = 0; step < 20; step++) {
            cat.SendMessage("FixedUpdate");
            scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
        }
        cat.transform.position = cat.GetComponent<Rigidbody2D>().position;
        var follow = root.GetComponentInChildren<CatCamera>();
        follow.Snap(); follow.Follow(0);
        var camera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        scenery.SetWaterTime(12);
        cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(0);
        Vector3 anchor = camera.transform.position;
        var trial = new GameObject("Native-density background trial");
        trial.transform.SetParent(root.transform, false);
        var old = new[] { scenery.transform.Find("Painted depth 1"), scenery.transform.Find("Painted depth 2") };
        // Two adjacent UV regions share the same source and boundary sample, without crossfade.
        var whole = new GameObject("Continuous control");
        var split = new GameObject("Adjacent panels");
        whole.transform.SetParent(trial.transform, false);
        split.transform.SetParent(trial.transform, false);
        var sources = new Texture2D[2];
        for (int i = 0; i < 2; i++) {
            sources[i] = LoadConnected(i);
            AddPanel(whole.transform, sources[i], i, 0, 1);
            AddPanel(split.transform, sources[i], i, 0, .5f);
            AddPanel(split.transform, sources[i], i, .5f, 1);
        }
        File.WriteAllText(Output + "/measurements.txt", $"Unity {Application.unityVersion}\nCamera anchor: {anchor}\nSource sizes: {sources[0].width}x{sources[0].height}, {sources[1].width}x{sources[1].height}\nImported density: {PixelsPerUnit} texels/course unit. 1080p demand: {1080 / 11f:F3}.\nTravel: 0.14 / 0.08. Authored source overlap: 384 pixels.\n");
        foreach (int width in new[] { 1920, 960, 640 }) {
            trial.SetActive(false);
            scenery.ApplyView(anchor.x, anchor.y);
            Save(camera, width, "before-" + width);
            foreach (var t in old) t.gameObject.SetActive(false);
            trial.SetActive(true); whole.SetActive(false); split.SetActive(true);
            Position(split.transform, anchor, anchor);
            Save(camera, width, "after-" + width);
            foreach (var t in old) t.gameObject.SetActive(true);
        }
        var checkpointView = anchor;
        foreach (int index in new[] { 77, 81, 85, 89, MovementCourse.OverlookIndex }) {
            var platform = MovementCourse.AscentPlatforms[index];
            cat.RespawnAt(new Vector2(platform.x, platform.y + 1.22f));
            Physics2D.SyncTransforms();
            for (int step = 0; step < 20; step++) {
                cat.SendMessage("FixedUpdate");
                scene.GetPhysicsScene2D().Simulate(Time.fixedDeltaTime);
            }
            cat.transform.position = cat.GetComponent<Rigidbody2D>().position;
            PresentationPose(cat);
            follow.Snap(); follow.Follow(0);
            checkpointView = camera.transform.position;
            scenery.ApplyView(checkpointView.x, checkpointView.y);
            trial.SetActive(false);
            foreach (var t in old) t.gameObject.SetActive(true);
            Save(camera, 960, "route-" + index + "-before");
            trial.SetActive(true); whole.SetActive(false); split.SetActive(true);
            foreach (var t in old) t.gameObject.SetActive(false);
            Position(split.transform, anchor, checkpointView);
            CheckCoverage(sources, anchor, checkpointView);
            foreach (int width in new[] { 1920, 960, 640 }) Save(camera, width, "route-" + index + "-" + width);
        }
        File.AppendAllText(Output + "/measurements.txt", $"Checkpoint camera: {checkpointView}\nHorizontal coverage assertions passed for all five route views.\n");
        foreach (var t in old) t.gameObject.SetActive(false);
        Directory.CreateDirectory(Output + "/motion");
        double maximumError = 0;
        for (int frame = 0; frame < 120; frame++) {
            float phase = frame / 119f * Mathf.PI * 2;
            float progress = (1 - Mathf.Cos(phase)) * .5f;
            var view = Vector3.Lerp(anchor, checkpointView, progress);
            view.y += Mathf.Sin(phase) * 1.5f;
            CheckCoverage(sources, anchor, view);
            scenery.ApplyView(view.x, view.y);
            Position(split.transform, anchor, view);
            Position(whole.transform, anchor, view);
            whole.SetActive(false); split.SetActive(true);
            var panels = Render(camera, 960);
            File.WriteAllBytes($"{Output}/motion/frame-{frame:000}.png", panels.EncodeToPNG());
            if (frame % 10 == 0) {
                split.SetActive(false); whole.SetActive(true);
                var control = Render(camera, 960);
                var a = panels.GetPixels32(); var b = control.GetPixels32();
                double error = 0;
                for (int k = 0; k < a.Length; k++) error += Math.Abs(a[k].r - b[k].r) + Math.Abs(a[k].g - b[k].g) + Math.Abs(a[k].b - b[k].b);
                maximumError = Math.Max(maximumError, error / (a.Length * 3));
                UnityEngine.Object.Destroy(control);
            }
            UnityEngine.Object.Destroy(panels);
        }
        File.AppendAllText(Output + "/measurements.txt", $"Maximum split-vs-continuous mean RGB error (0-255): {maximumError:F6}\nScripted camera sweep, not human gameplay or frame-pacing evidence.\n");
        if (maximumError > .1) throw new InvalidOperationException("Panel seam rendering differs from the continuous source.");
        Debug.Log("Background ascent review completed; split panel render equivalence passed.");
    }

    static void PresentationPose(CatController cat) => cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(0);

    static Texture2D LoadConnected(int layer) => AssetDatabase.LoadAssetAtPath<Texture2D>(
        Art + (layer == 0 ? "wooded-valley" : "distant-ridges") + "-connected-v1.png");

    static void CheckCoverage(Texture2D[] sources, Vector3 anchor, Vector3 view)
    {
        const float halfView = 5.5f * 16f / 9;
        for (int i = 0; i < sources.Length; i++) {
            float drift = (view.x-anchor.x) * (i == 0 ? SceneryRenderer.ValleyTravel : SceneryRenderer.CanopyTravel);
            float left = -OriginalWidth / 2 - drift;
            float right = left + sources[i].width / PixelsPerUnit;
            if (left > -halfView || right < halfView) throw new InvalidOperationException("Background ends inside the reviewed viewport.");
            if (sources[i].width != 3960 || sources[i].height != 724) throw new InvalidOperationException("Connected source was resized during import.");
        }
    }

    static void AddPanel(Transform parent, Texture2D texture, int layer, float start, float end)
    {
        var item = new GameObject("Painting " + layer + " UV " + start);
        item.transform.SetParent(parent, false);
        float width = texture.width / PixelsPerUnit, height = texture.height / PixelsPerUnit;
        var mesh = new Mesh();
        float left = -OriginalWidth / 2;
        mesh.vertices = new[] { new Vector3(left+start*width,0), new Vector3(left+end*width,0),
            new Vector3(left+start*width,height), new Vector3(left+end*width,height) };
        mesh.uv = new[] { new Vector2(start,0), new Vector2(end,0), new Vector2(start,1), new Vector2(end,1) };
        mesh.triangles = new[] { 0,2,1,1,2,3 }; mesh.RecalculateBounds();
        item.AddComponent<MeshFilter>().sharedMesh = mesh;
        var material = new Material(Shader.Find("LegendOfCat/BackgroundStudy"));
        material.mainTexture = texture;
        material.SetFloat("_Cutout", 1); material.SetFloat("_Fog", layer == 0 ? .08f : .28f);
        material.SetFloat("_Saturation", layer == 0 ? 1 : .65f);
        material.SetColor("_FogTint", new Color(.66f,.66f,.81f));
        item.AddComponent<MeshRenderer>().sharedMaterial = material;
        item.transform.localPosition = new Vector3(0, layer == 0 ? -5.5f : -4.8f, layer == 0 ? 16 : 24);
    }

    static void Position(Transform parent, Vector3 anchor, Vector3 view)
    {
        parent.position = new Vector3(view.x, view.y, 0);
        foreach (Transform child in parent) {
            var p = child.localPosition;
            float travel = p.z == 16 ? SceneryRenderer.ValleyTravel : SceneryRenderer.CanopyTravel;
            p.x = -(view.x-anchor.x)*travel;
            child.localPosition = p;
        }
    }

    static Texture2D Render(Camera camera, int width)
    {
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(width, width*9/16, 24);
        camera.targetTexture = target; camera.rect = new Rect(0,0,1,1); camera.aspect = 16f/9;
        camera.Render(); RenderTexture.active = target;
        var pixels = new Texture2D(width,width*9/16,TextureFormat.RGB24,false);
        pixels.ReadPixels(new Rect(0,0,pixels.width,pixels.height),0,0); pixels.Apply();
        camera.targetTexture = null; RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target);
        return pixels;
    }

    static void Save(Camera camera, int width, string name)
    {
        var pixels = Render(camera,width);
        File.WriteAllBytes(Output + "/" + name + ".png",pixels.EncodeToPNG());
        var colors = pixels.GetPixels();
        for (int i=0;i<colors.Length;i++) { float g=colors[i].grayscale; colors[i]=new Color(g,g,g); }
        pixels.SetPixels(colors); pixels.Apply();
        File.WriteAllBytes(Output + "/" + name + "-gray.png",pixels.EncodeToPNG());
        UnityEngine.Object.Destroy(pixels);
    }
}
