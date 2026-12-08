using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Milestone 3 Editor-only continuous first-half preview (Opening River Valley x=-17 -> Checkpoint 2 / Overlook x=1198.3)
// including Watermill, Aqueduct, Stone Cat King, Weeping Willow (_WillowMotion), Hillside Fortress, and seamless non-mirrored Sky.
public static class BackgroundIntroReview
{
    const string IntroArt = "Assets/Game/Editor/BackgroundIntroArt/";
    const string Output = "docs/design/golden-river-backgrounds/intro-review";

    const float StripPixelsPerUnit = 100f;
    const float StripAnchorX = -7.22f;
    const float StripLeftMargin = -16f;
    const float IntroCameraY = 1.0f;

    struct LandmarkSpec
    {
        public string Name;
        public string AssetPath;
        public float AnchorX;
        public float RefY;
        public float Z;
        public float TravelX;
        public float TravelY;
        public float PixelsPerUnit;
        public float BaseLocalY;
        public float Fog;
        public float Sat;
        public float Bright;
        public Color FogTint;
        public bool WillowMotion;
    }

    static readonly LandmarkSpec[] Landmarks = {
        new LandmarkSpec {
            Name = "Watermill on wooded hill",
            AssetPath = IntroArt + "intro-watermill-v1-grounded.png",
            AnchorX = 84f,
            RefY = 1.0f,
            Z = 6f,
            TravelX = 0.42f,
            TravelY = 0.25f,
            PixelsPerUnit = 102f,
            BaseLocalY = -3.25f - 325f / 102f,
            Fog = 0.06f,
            Sat = 0.94f,
            Bright = 0.97f,
            FogTint = new Color(0.75f, 0.75f, 0.80f)
        },
        new LandmarkSpec {
            Name = "Three-arch Aqueduct",
            AssetPath = IntroArt + "intro-aqueduct-v1-grounded.png",
            AnchorX = 216f,
            RefY = 1.0f,
            Z = 13f,
            TravelX = 0.20f,
            TravelY = 0.25f,
            PixelsPerUnit = 92f,
            BaseLocalY = -4.90f - 325f / 92f,
            Fog = 0.14f,
            Sat = 0.88f,
            Bright = 0.97f,
            FogTint = new Color(0.68f, 0.69f, 0.84f)
        },
        new LandmarkSpec {
            Name = "Stone Cat King Castle",
            AssetPath = IntroArt + "intro-cat-king-castle-v1-grounded.png",
            AnchorX = 318f,
            RefY = 1.0f,
            Z = 14.5f,
            TravelX = 0.15f,
            TravelY = 0.24f,
            PixelsPerUnit = 108f,
            BaseLocalY = -4.25f - 325f / 108f,
            Fog = 0.22f,
            Sat = 0.82f,
            Bright = 0.98f,
            FogTint = new Color(0.69f, 0.70f, 0.85f)
        },
        new LandmarkSpec {
            Name = "Ancient Weeping Willow",
            AssetPath = IntroArt + "intro-willow-v1-grounded.png",
            AnchorX = 354f,
            RefY = 1.0f,
            Z = 9f,
            TravelX = 0.30f,
            TravelY = 0.25f,
            PixelsPerUnit = 104f,
            BaseLocalY = -3.80f - 325f / 104f,
            Fog = 0.09f,
            Sat = 0.92f,
            Bright = 0.97f,
            FogTint = new Color(0.70f, 0.72f, 0.82f),
            WillowMotion = true
        },
        new LandmarkSpec {
            Name = "Hillside Colonnade Fortress",
            AssetPath = IntroArt + "ascent-hillside-fortress-v1-grounded.png",
            AnchorX = 774f,
            RefY = 4.5f,
            Z = 10f,
            TravelX = 0.25f,
            TravelY = 0.26f,
            PixelsPerUnit = 80f,
            BaseLocalY = -5.45f - 325f / 80f,
            Fog = 0.16f,
            Sat = 0.86f,
            Bright = 0.98f,
            FogTint = new Color(0.68f, 0.68f, 0.83f)
        }
    };

    static readonly string[] NearStripPaths = {
        IntroArt + "intro-near-valley-a-v1.png",
        IntroArt + "intro-near-valley-b-v1.png",
        IntroArt + "intro-near-valley-c-v1.png",
        IntroArt + "intro-near-valley-d-v1.png",
        IntroArt + "intro-near-valley-e-v1.png"
    };

    static readonly string[] FarStripPaths = {
        IntroArt + "intro-far-ridges-a-v1.png",
        IntroArt + "intro-far-ridges-b-v1.png",
        IntroArt + "intro-far-ridges-c-v1.png"
    };

    const string SkyPath = IntroArt + "golden-river-sky-seamless-v1.png";

    sealed class LayerEntry
    {
        public Transform Transform;
        public float TravelX;
        public float TravelY;
        public float AnchorX;
        public float RefY;
        public float OffsetX;
        public float BaseY;
        public bool IsSky;
        public Material SkyMaterial;
        public float SkyTileWorldWidth;
    }

    static Camera liveCamera;
    static Transform liveContainer;
    static LayerEntry[] liveEntries;

    [MenuItem("LegendOfCat/Golden River/Play Milestone 3 intro and ascent preview")]
    public static void Play()
    {
        ImportTextures();
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool("BackgroundIntroPlayable", true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("LegendOfCat/Golden River/Capture Milestone 3 quick preview")]
    public static void RecordQuick()
    {
        ImportTextures();
        SessionState.SetBool("BackgroundIntroQuick", true);
        EditorApplication.EnterPlaymode();
    }

    static void ImportTextures()
    {
        var allPaths = new System.Collections.Generic.List<string>();
        allPaths.AddRange(NearStripPaths);
        allPaths.AddRange(FarStripPaths);
        foreach (var l in Landmarks) allPaths.Add(l.AssetPath);
        allPaths.Add(SkyPath);
        foreach (string path in allPaths) {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new InvalidOperationException("Missing texture importer for " + path);
            bool isSky = path == SkyPath;
            var wrap = isSky ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            bool changed =
                importer.textureCompression != TextureImporterCompression.Uncompressed ||
                importer.maxTextureSize != 4096 ||
                importer.npotScale != TextureImporterNPOTScale.None ||
                importer.mipmapEnabled ||
                importer.alphaIsTransparency != !isSky ||
                importer.wrapMode != wrap ||
                importer.filterMode != FilterMode.Bilinear;
            if (!changed) continue;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = !isSky;
            importer.wrapMode = wrap;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
    }

    [InitializeOnLoadMethod]
    static void Install()
    {
        EditorApplication.playModeStateChanged -= Entered;
        EditorApplication.playModeStateChanged += Entered;
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundIntroPlayable", false)) {
            SessionState.SetBool("BackgroundIntroPlayable", false);
            StartPlayable();
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundIntroQuick", false)) {
            SessionState.SetBool("BackgroundIntroQuick", false);
            int result = 0;
            try { CaptureQuick(); }
            catch (Exception error) { Debug.LogException(error); result = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(result);
            else EditorApplication.ExitPlaymode();
        }
    }

    static (string Name, Vector2 Spawn)[] SectionWaypoints()
    {
        var start = MovementCourse.LevelOnePlatforms[0];
        var mill = MovementCourse.LevelOnePlatforms[6];      // x = 84
        var viaduct = MovementCourse.LevelOnePlatforms[21];  // x = 221.5
        var willow = MovementCourse.LevelOnePlatforms[33];   // x = 338
        var cp1 = MovementCourse.LevelOnePlatforms[MovementCourse.LevelOnePlatforms.Length - 1]; // x = 417
        var fortress = MovementCourse.AscentPlatforms[41];   // Open ascent crossing facing Hillside Fortress before "No cats" bank
        var overlook = MovementCourse.AscentPlatforms[MovementCourse.AscentPlatforms.Length - 1]; // x = 1198.3
        return new (string, Vector2)[] {
            ("01-opening-valley", new Vector2(start.x - 4f, start.y + 1.27f)),
            ("02-watermill", new Vector2(mill.x - 2f, mill.y + 1.27f)),
            ("03-aqueduct", new Vector2(viaduct.x - 4f, viaduct.y + 1.27f)),
            ("04-catking-willow", new Vector2(willow.x - 6f, willow.y + 1.27f)),
            ("05-checkpoint1", new Vector2(cp1.x - 2f, cp1.y + 1.27f)),
            ("06-hillside-fortress", new Vector2(fortress.x - 2f, fortress.y + 1.27f)),
            ("07-overlook-cp2", new Vector2(overlook.x, overlook.y + 1.27f))
        };
    }

    static void StartPlayable()
    {
        var root = new GameObject("Playable Milestone 3 intro and ascent preview");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        var follow = root.GetComponentInChildren<CatCamera>();
        follow.Snap(); follow.Follow(0);
        liveCamera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        ToggleReplacedProductionScenery(scenery, false);
        liveContainer = BuildLayers(root.transform, out liveEntries);
        PositionLayers(liveContainer, liveEntries, liveCamera.transform.position);
        var teleporter = root.AddComponent<Milestone3Teleporter>();
        teleporter.Initialize(course, follow, SectionWaypoints());
        Camera.onPreCull -= FollowLiveCamera;
        Camera.onPreCull += FollowLiveCamera;
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType);
        gameView.Show(); gameView.maximized = true; gameView.Focus();
        Debug.Log("Milestone 3 intro & ascent preview ready (Start -> Overlook CP2). Keys 1-7 jump sections; A/D move, Space jumps, R retries.");
    }

    static void FollowLiveCamera(Camera camera)
    {
        if (!EditorApplication.isPlaying || !liveCamera || !liveContainer || liveEntries == null) {
            Camera.onPreCull -= FollowLiveCamera;
            return;
        }
        if (camera != liveCamera) return;
        PositionLayers(liveContainer, liveEntries, liveCamera.transform.position);
    }

    static void ToggleReplacedProductionScenery(SceneryRenderer scenery, bool active)
    {
        foreach (string child in new[] {
            "Painted depth 0", "Painted depth 1", "Painted depth 2",
            "Unique landmark waterwheel", "Unique landmark viaduct", "Unique landmark willow",
            "Unique hillside fortress"
        }) {
            var t = scenery.transform.Find(child);
            if (t) t.gameObject.SetActive(active);
        }
    }

    static Transform BuildLayers(Transform parent, out LayerEntry[] entries)
    {
        var container = new GameObject("Milestone 3 background layers").transform;
        container.SetParent(parent, false);
        var list = new System.Collections.Generic.List<LayerEntry>();

        // 0. Seamless non-mirrored sunset sky (z = 30, travelX = 0.05, locked to camera Y)
        var skyTex = AssetDatabase.LoadAssetAtPath<Texture2D>(SkyPath);
        if (!skyTex) throw new InvalidOperationException("Failed to load sky texture: " + SkyPath);
        float skyHeight = 11.4f;
        float skyTileW = skyHeight * skyTex.width / skyTex.height; // ~16.27 units at 70 tx/u
        float skyQuadW = 22.0f; // wider than 19.56 viewport
        var skyObj = new GameObject("Seamless sunset sky");
        skyObj.transform.SetParent(container, false);
        var skyMesh = new Mesh { name = "Seamless sky mesh" };
        float uSpan = skyQuadW / skyTileW;
        skyMesh.vertices = new[] {
            new Vector3(-skyQuadW * 0.5f, -skyHeight * 0.5f, 0f),
            new Vector3( skyQuadW * 0.5f, -skyHeight * 0.5f, 0f),
            new Vector3(-skyQuadW * 0.5f,  skyHeight * 0.5f, 0f),
            new Vector3( skyQuadW * 0.5f,  skyHeight * 0.5f, 0f)
        };
        skyMesh.uv = new[] {
            new Vector2(0f, 0f), new Vector2(uSpan, 0f),
            new Vector2(0f, 1f), new Vector2(uSpan, 1f)
        };
        skyMesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        skyMesh.RecalculateBounds();
        skyObj.AddComponent<MeshFilter>().sharedMesh = skyMesh;
        var skyMat = new Material(Shader.Find("Unlit/Texture"));
        skyMat.mainTexture = skyTex;
        skyObj.AddComponent<MeshRenderer>().sharedMaterial = skyMat;
        skyObj.transform.localPosition = new Vector3(0f, 0f, 30f);
        list.Add(new LayerEntry {
            Transform = skyObj.transform,
            TravelX = SceneryRenderer.SkyTravel,
            IsSky = true,
            SkyMaterial = skyMat,
            SkyTileWorldWidth = skyTileW
        });

        // 1. All 5 Milestone 3 unique grounded landmarks
        foreach (var spec in Landmarks) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.AssetPath);
            if (!tex) throw new InvalidOperationException("Failed to load landmark texture: " + spec.AssetPath);
            var t = CreateQuad(container, spec.Name, tex, spec.PixelsPerUnit, centered: true, z: spec.Z,
                fog: spec.Fog, sat: spec.Sat, bright: spec.Bright, fogTint: spec.FogTint, alphaFloor: 0.45f,
                willowMotion: spec.WillowMotion);
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = spec.TravelX,
                TravelY = spec.TravelY,
                AnchorX = spec.AnchorX,
                RefY = spec.RefY,
                OffsetX = 0f,
                BaseY = spec.BaseLocalY
            });
        }

        // 2. Continuous First-Half near wooded valley tiles (z = 16, travelX = 0.14, travelY = 0.24)
        float cursor = StripLeftMargin;
        for (int i = 0; i < NearStripPaths.Length; i++) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(NearStripPaths[i]);
            if (!tex) throw new InvalidOperationException("Failed to load intro near valley tile: " + NearStripPaths[i]);
            var t = CreateQuad(container, $"Intro near valley tile {i}", tex, StripPixelsPerUnit, centered: false, z: 16f,
                fog: 0.34f, sat: 0.70f, bright: 0.99f, fogTint: new Color(0.69f, 0.70f, 0.85f), alphaFloor: 0.5f);
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = SceneryRenderer.ValleyTravel,
                TravelY = 0.24f,
                AnchorX = StripAnchorX,
                RefY = IntroCameraY,
                OffsetX = cursor,
                BaseY = -4.10f - 5.60f
            });
            cursor += tex.width / StripPixelsPerUnit;
        }

        // 3. Continuous First-Half distant lavender ridges tiles (z = 24, travelX = 0.08, travelY = 0.16)
        cursor = StripLeftMargin;
        for (int i = 0; i < FarStripPaths.Length; i++) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(FarStripPaths[i]);
            if (!tex) throw new InvalidOperationException("Failed to load intro far ridge tile: " + FarStripPaths[i]);
            var t = CreateQuad(container, $"Intro far ridges tile {i}", tex, StripPixelsPerUnit, centered: false, z: 24f,
                fog: 0.45f, sat: 0.52f, bright: 1.01f, fogTint: new Color(0.70f, 0.71f, 0.86f), alphaFloor: 0.5f);
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = SceneryRenderer.CanopyTravel,
                TravelY = 0.16f,
                AnchorX = StripAnchorX,
                RefY = IntroCameraY,
                OffsetX = cursor,
                BaseY = -3.45f - 4.40f
            });
            cursor += tex.width / StripPixelsPerUnit;
        }

        entries = list.ToArray();
        return container;
    }

    static Transform CreateQuad(Transform parent, string name, Texture2D texture, float pixelsPerUnit, bool centered,
        float z, float fog, float sat, float bright, Color fogTint, float alphaFloor = 0.45f, bool willowMotion = false)
    {
        var item = new GameObject(name);
        item.transform.SetParent(parent, false);
        float width = texture.width / pixelsPerUnit;
        float height = texture.height / pixelsPerUnit;
        float left = centered ? -width * 0.5f : 0f;
        var mesh = new Mesh { name = name + " mesh" };
        mesh.vertices = new[] {
            new Vector3(left, 0f, 0f),
            new Vector3(left + width, 0f, 0f),
            new Vector3(left, height, 0f),
            new Vector3(left + width, height, 0f)
        };
        mesh.uv = new[] {
            new Vector2(0f, 0f), new Vector2(1f, 0f),
            new Vector2(0f, 1f), new Vector2(1f, 1f)
        };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateBounds();
        item.AddComponent<MeshFilter>().sharedMesh = mesh;
        var material = new Material(Shader.Find("LegendOfCat/BackgroundStudy"));
        material.mainTexture = texture;
        material.SetFloat("_Cutout", 1f);
        material.SetFloat("_AlphaFloor", alphaFloor);
        material.SetFloat("_Fog", fog);
        material.SetFloat("_Saturation", sat);
        material.SetFloat("_Brightness", bright);
        material.SetColor("_FogTint", fogTint);
        if (willowMotion) material.SetFloat("_WillowMotion", 1f);
        item.AddComponent<MeshRenderer>().sharedMaterial = material;
        item.transform.localPosition = new Vector3(0f, -5.5f, z);
        return item.transform;
    }

    static void PositionLayers(Transform container, LayerEntry[] entries, Vector3 view)
    {
        container.position = new Vector3(view.x, view.y, 0f);
        foreach (var e in entries) {
            if (e.IsSky) {
                float uOffset = Mathf.Repeat(view.x * e.TravelX / e.SkyTileWorldWidth, 1f);
                e.SkyMaterial.mainTextureOffset = new Vector2(uOffset, 0f);
                continue;
            }
            var p = e.Transform.localPosition;
            p.x = e.OffsetX - (view.x - e.AnchorX) * e.TravelX;
            p.y = e.BaseY - (view.y - e.RefY) * e.TravelY;
            e.Transform.localPosition = p;
        }
    }

    static void CaptureQuick()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Milestone 3 quick preview", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Actual Golden River course");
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
        var container = BuildLayers(root.transform, out var entries);
        ToggleReplacedProductionScenery(scenery, false);
        foreach (var shot in SectionWaypoints()) {
            cat.RespawnAt(shot.Spawn);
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
            PositionLayers(container, entries, view);
            var tex = Render(camera, 1920);
            File.WriteAllBytes($"{Output}/quick-{shot.Name}-1920.png", tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
        // River-level fall test under Hillside Fortress (camX = 774, camY = 1.5f)
        camera.transform.position = new Vector3(774f, 1.5f, -10f);
        scenery.ApplyView(774f, 1.5f);
        PositionLayers(container, entries, camera.transform.position);
        var fallTex = Render(camera, 1920);
        File.WriteAllBytes($"{Output}/quick-08-fall-fortress-1920.png", fallTex.EncodeToPNG());
        UnityEngine.Object.Destroy(fallTex);
        Debug.Log("Captured 8 Milestone 3 quick preview stills into " + Output);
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

    sealed class Milestone3Teleporter : MonoBehaviour
    {
        MovementCourse course;
        CatCamera follow;
        (string Name, Vector2 Spawn)[] waypoints;

        public void Initialize(MovementCourse c, CatCamera f, (string Name, Vector2 Spawn)[] w)
        {
            course = c;
            follow = f;
            waypoints = w;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null || course == null || waypoints == null) return;
            Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7 };
            for (int i = 0; i < keys.Length && i < waypoints.Length; i++) {
                if (kb[keys[i]].wasPressedThisFrame) {
                    var wp = waypoints[i];
                    course.Cat.RespawnAt(wp.Spawn);
                    follow.Snap();
                    follow.Follow(0);
                    Debug.Log($"[Milestone 3] Teleported to {i + 1}: {wp.Name} ({wp.Spawn.x:0.0}, {wp.Spawn.y:0.0})");
                    break;
                }
            }
        }
    }
}
