using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Bounded art trial on the real course. Editor-only paintings never enter player packages.
public static class BackgroundAscentReview
{
    const string Art = "Assets/Game/Editor/BackgroundAscentArt/";
    const string Output = "docs/design/golden-river-backgrounds/ascent-review";
    const float PixelsPerUnit = 100;

    [MenuItem("LegendOfCat/Golden River/Capture background ascent trial")]
    public static void Record()
    {
        foreach (string name in new[] { "wooded-valley-v1", "distant-ridges-v1" }) {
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
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(nameof(BackgroundAscentReview), false)) return;
        SessionState.SetBool(nameof(BackgroundAscentReview), false);
        int result = 0;
        try { Capture(); }
        catch (Exception error) { Debug.LogException(error); result = 1; }
        if (Application.isBatchMode) EditorApplication.Exit(result);
        else EditorApplication.ExitPlaymode();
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
            sources[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + (i == 0 ? "wooded-valley-v1" : "distant-ridges-v1") + ".png");
            AddPanel(whole.transform, sources[i], i, 0, 1);
            AddPanel(split.transform, sources[i], i, 0, .5f);
            AddPanel(split.transform, sources[i], i, .5f, 1);
        }
        File.WriteAllText(Output + "/measurements.txt", $"Unity {Application.unityVersion}\nCamera anchor: {anchor}\nSource sizes: {sources[0].width}x{sources[0].height}, {sources[1].width}x{sources[1].height}\nImported density: {PixelsPerUnit} texels/course unit. 1080p demand: {1080 / 11f:F3}.\nTravel: 0.14 / 0.08. Limited camera sweep: +/- 3 course units.\n");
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
        foreach (var t in old) t.gameObject.SetActive(false);
        Directory.CreateDirectory(Output + "/motion");
        double maximumError = 0;
        for (int frame = 0; frame < 60; frame++) {
            float phase = frame / 59f * Mathf.PI * 2;
            var view = anchor + new Vector3(Mathf.Sin(phase) * 3, Mathf.Sin(phase) * .15f, 0);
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

    static void AddPanel(Transform parent, Texture2D texture, int layer, float start, float end)
    {
        var item = new GameObject("Painting " + layer + " UV " + start);
        item.transform.SetParent(parent, false);
        float width = texture.width / PixelsPerUnit, height = texture.height / PixelsPerUnit;
        var mesh = new Mesh();
        mesh.vertices = new[] { new Vector3((start-.5f)*width,0), new Vector3((end-.5f)*width,0),
            new Vector3((start-.5f)*width,height), new Vector3((end-.5f)*width,height) };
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
