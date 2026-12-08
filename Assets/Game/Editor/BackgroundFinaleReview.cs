using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Milestone 2 Editor-only continuous second-half preview (Checkpoint 2 / Overlook -> Sunlit Gateway / Exit).
// Keeps all prototype artwork under Assets/Game/Editor, outside player packages and runtime SceneryRenderer.
public static class BackgroundFinaleReview
{
    const string FinaleArt = "Assets/Game/Editor/BackgroundFinaleArt/";
    const string CourtyardArt = "Assets/Game/Editor/BackgroundCourtyardArt/";
    const string Output = "docs/design/golden-river-backgrounds/finale-review";

    const float StripPixelsPerUnit = 100f;
    const float StripAnchorX = 1198.3f;
    const float StripLeftMargin = -16f;
    const float ValleyRefY = 7.5f;

    struct LandmarkSpec
    {
        public string Name;
        public string AssetPath;
        public float AnchorX;
        public float RefY;
        public float PixelsPerUnit;
        public float BaseLocalY;
        public float VertTravel;
    }

    static readonly LandmarkSpec[] Landmarks = {
        new LandmarkSpec {
            Name = "Roof Gardens terraces",
            AssetPath = FinaleArt + "finale-roof-gardens-v2-grounded.png",
            AnchorX = 1285f,
            RefY = 8.2f,
            PixelsPerUnit = 90f,
            BaseLocalY = -5.75f - 351f / 90f,
            VertTravel = 0.26f
        },
        new LandmarkSpec {
            Name = "Broken Courtyard ruin",
            AssetPath = FinaleArt + "finale-courtyard-grounded.png",
            AnchorX = 1416f,
            RefY = 7.8f,
            PixelsPerUnit = 100f,
            BaseLocalY = -5.80f - 356f / 100f,
            VertTravel = 0.26f
        },
        new LandmarkSpec {
            Name = "Asymmetric Crown Keep",
            AssetPath = FinaleArt + "finale-crown-keep-v2-grounded.png",
            AnchorX = 1738f,
            RefY = 10.5f,
            PixelsPerUnit = 86f,
            BaseLocalY = -6.30f - 366f / 86f,
            VertTravel = 0.26f
        },
        new LandmarkSpec {
            Name = "Collapsed Watchtower",
            AssetPath = FinaleArt + "finale-watchtower-v1-grounded.png",
            AnchorX = 1918f,
            RefY = 12.2f,
            PixelsPerUnit = 86f,
            BaseLocalY = -5.95f - 255f / 86f,
            VertTravel = 0.26f
        }
    };

    static readonly string[] NearStripPaths = {
        FinaleArt + "finale-near-valley-a-v1.png",
        FinaleArt + "finale-near-valley-b-v1.png",
        FinaleArt + "finale-near-valley-c-v1.png",
        FinaleArt + "finale-near-valley-d-v1.png"
    };

    static readonly string[] FarStripPaths = {
        FinaleArt + "finale-far-ridges-a-v1.png",
        FinaleArt + "finale-far-ridges-b-v1.png",
        FinaleArt + "finale-far-ridges-c-v1.png"
    };

    sealed class LayerEntry
    {
        public Transform Transform;
        public float TravelX;
        public float TravelY;
        public float AnchorX;
        public float RefY;
        public float OffsetX;
        public float BaseY;
    }

    static Camera liveCamera;
    static Transform liveContainer;
    static LayerEntry[] liveEntries;

    [MenuItem("LegendOfCat/Golden River/Play Milestone 2 second-half preview")]
    public static void Play()
    {
        ImportTextures();
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool("BackgroundFinalePlayable", true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("LegendOfCat/Golden River/Capture Milestone 2 quick preview")]
    public static void RecordQuick()
    {
        ImportTextures();
        SessionState.SetBool("BackgroundFinaleQuick", true);
        EditorApplication.EnterPlaymode();
    }

    static void ImportTextures()
    {
        var allPaths = new System.Collections.Generic.List<string>();
        allPaths.AddRange(NearStripPaths);
        allPaths.AddRange(FarStripPaths);
        foreach (var l in Landmarks) allPaths.Add(l.AssetPath);
        foreach (string path in allPaths) {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer == null) throw new InvalidOperationException("Missing texture importer for " + path);
            bool changed =
                importer.textureCompression != TextureImporterCompression.Uncompressed ||
                importer.maxTextureSize != 4096 ||
                importer.npotScale != TextureImporterNPOTScale.None ||
                importer.mipmapEnabled ||
                !importer.alphaIsTransparency ||
                importer.wrapMode != TextureWrapMode.Clamp ||
                importer.filterMode != FilterMode.Bilinear;
            if (!changed) continue;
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

    [InitializeOnLoadMethod]
    static void Install()
    {
        EditorApplication.playModeStateChanged -= Entered;
        EditorApplication.playModeStateChanged += Entered;
    }

    static void Entered(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundFinalePlayable", false)) {
            SessionState.SetBool("BackgroundFinalePlayable", false);
            StartPlayable();
            return;
        }
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("BackgroundFinaleQuick", false)) {
            SessionState.SetBool("BackgroundFinaleQuick", false);
            int result = 0;
            try { CaptureQuick(); }
            catch (Exception error) { Debug.LogException(error); result = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(result);
            else EditorApplication.ExitPlaymode();
        }
    }

    static (string Name, Vector2 Spawn)[] SectionWaypoints()
    {
        var overlook = MovementCourse.AscentPlatforms[MovementCourse.AscentPlatforms.Length - 1];
        var roof = FinaleRoute.Platforms[6];
        var courtyard = FinaleRoute.Platforms[FinaleRoute.BeatStarts[1]];
        var lift = FinaleRoute.Platforms[FinaleRoute.LiftIndex - 1];
        var crown = FinaleRoute.Platforms[FinaleRoute.BeatStarts[3]];
        var watchtower = FinaleRoute.Platforms[FinaleRoute.TowerTurn + 3];
        var gateway = FinaleRoute.Last;
        return new (string, Vector2)[] {
            ("01-overlook", new Vector2(overlook.x, overlook.y + 1.27f)),
            ("02-roof-gardens", new Vector2(roof.x, roof.y + 1.27f)),
            ("03-broken-courtyard", new Vector2(courtyard.x - 2f, courtyard.y + 1.27f)),
            ("04-vertical-lift", new Vector2(lift.x, lift.y + 1.27f)),
            ("05-crown-keep", new Vector2(crown.x, crown.y + 1.27f)),
            ("06-watchtower", new Vector2(watchtower.x, watchtower.y + 1.27f)),
            ("07-sunlit-gateway", new Vector2(gateway.x - 5.5f, gateway.y + 1.27f))
        };
    }

    static void StartPlayable()
    {
        var root = new GameObject("Playable Milestone 2 second-half preview");
        root.SetActive(false);
        root.AddComponent<MovementCourse>().LevelOne = true;
        root.SetActive(true);
        var course = root.GetComponent<MovementCourse>();
        course.StartFinalePreview();
        var follow = root.GetComponentInChildren<CatCamera>();
        follow.Snap(); follow.Follow(0);
        liveCamera = follow.GetComponent<Camera>();
        var scenery = root.GetComponentInChildren<SceneryRenderer>();
        ToggleReplacedProductionScenery(scenery, false);
        liveContainer = BuildLayers(root.transform, out liveEntries);
        PositionLayers(liveContainer, liveEntries, liveCamera.transform.position);
        var teleporter = root.AddComponent<Milestone2Teleporter>();
        teleporter.Initialize(course, follow, SectionWaypoints());
        Camera.onPreCull -= FollowLiveCamera;
        Camera.onPreCull += FollowLiveCamera;
        var gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
        var gameView = EditorWindow.GetWindow(gameViewType);
        gameView.Show(); gameView.maximized = true; gameView.Focus();
        Debug.Log("Milestone 2 second-half preview ready (Checkpoint 2 -> Exit). Keys 1-7 jump sections; A/D move, Space jumps, R retries.");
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
        foreach (string child in new[] { "Painted depth 1", "Painted depth 2", "Unique crown hillside", "Collapsed watchtower" }) {
            var t = scenery.transform.Find(child);
            if (t) t.gameObject.SetActive(active);
        }
    }

    static Transform BuildLayers(Transform parent, out LayerEntry[] entries)
    {
        var container = new GameObject("Milestone 2 background layers").transform;
        container.SetParent(parent, false);
        var list = new System.Collections.Generic.List<LayerEntry>();

        // 1. Mid-distance unique landmarks (z = 11, horizontal travel = 0.22, world-grounded vertical parallax = 0.42..0.45)
        foreach (var spec in Landmarks) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(spec.AssetPath);
            if (!tex) throw new InvalidOperationException("Failed to load landmark texture: " + spec.AssetPath);
            var t = CreateQuad(container, spec.Name, tex, spec.PixelsPerUnit, centered: true, z: 11f,
                fog: 0.08f, sat: 0.92f, bright: 0.97f, fogTint: new Color(0.68f, 0.68f, 0.83f));
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = SceneryRenderer.FinaleRuinTravel,
                TravelY = spec.VertTravel,
                AnchorX = spec.AnchorX,
                RefY = spec.RefY,
                OffsetX = 0f,
                BaseY = spec.BaseLocalY
            });
        }

        // 2. Continuous near wooded valley tiles (z = 16, travelX = 0.14, travelY = 0.24, extended +560px downward)
        float cursor = StripLeftMargin;
        for (int i = 0; i < NearStripPaths.Length; i++) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(NearStripPaths[i]);
            if (!tex) throw new InvalidOperationException("Failed to load near valley tile: " + NearStripPaths[i]);
            var t = CreateQuad(container, $"Near valley tile {i}", tex, StripPixelsPerUnit, centered: false, z: 16f,
                fog: 0.34f, sat: 0.70f, bright: 0.99f, fogTint: new Color(0.69f, 0.70f, 0.85f), alphaFloor: 0.5f);
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = SceneryRenderer.ValleyTravel,
                TravelY = 0.24f,
                AnchorX = StripAnchorX,
                RefY = ValleyRefY,
                OffsetX = cursor,
                BaseY = -5.65f - 5.60f
            });
            cursor += tex.width / StripPixelsPerUnit;
        }

        // 3. Continuous distant lavender ridges tiles (z = 24, travelX = 0.08, travelY = 0.16, extended +440px downward)
        cursor = StripLeftMargin;
        for (int i = 0; i < FarStripPaths.Length; i++) {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(FarStripPaths[i]);
            if (!tex) throw new InvalidOperationException("Failed to load far ridge tile: " + FarStripPaths[i]);
            var t = CreateQuad(container, $"Far ridges tile {i}", tex, StripPixelsPerUnit, centered: false, z: 24f,
                fog: 0.45f, sat: 0.52f, bright: 1.01f, fogTint: new Color(0.70f, 0.71f, 0.86f), alphaFloor: 0.5f);
            list.Add(new LayerEntry {
                Transform = t,
                TravelX = SceneryRenderer.CanopyTravel,
                TravelY = 0.16f,
                AnchorX = StripAnchorX,
                RefY = ValleyRefY,
                OffsetX = cursor,
                BaseY = -4.75f - 4.40f
            });
            cursor += tex.width / StripPixelsPerUnit;
        }

        entries = list.ToArray();
        return container;
    }

    static Transform CreateQuad(Transform parent, string name, Texture2D texture, float pixelsPerUnit, bool centered,
        float z, float fog, float sat, float bright, Color fogTint, float alphaFloor = 0.45f)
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
        item.AddComponent<MeshRenderer>().sharedMaterial = material;
        item.transform.localPosition = new Vector3(0f, -5.85f, z);
        return item.transform;
    }

    static void PositionLayers(Transform container, LayerEntry[] entries, Vector3 view)
    {
        container.position = new Vector3(view.x, view.y, 0f);
        foreach (var e in entries) {
            var p = e.Transform.localPosition;
            p.x = e.OffsetX - (view.x - e.AnchorX) * e.TravelX;
            p.y = e.BaseY - (view.y - e.RefY) * e.TravelY;
            e.Transform.localPosition = p;
        }
    }

    static void CaptureQuick()
    {
        Directory.CreateDirectory(Output);
        var scene = SceneManager.CreateScene("Milestone 2 quick preview", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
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
        // Also capture low-altitude river-level falling checks (camY = 2.0f) under ALL 4 landmarks!
        foreach (var fall in new (string Name, float CamX, float CamY)[] {
            ("08a-fall-roof", 1285f, 2.0f),
            ("08b-fall-courtyard", 1416f, 2.0f),
            ("08c-fall-crown", 1716f, 2.0f),
            ("08d-fall-watchtower", 1918f, 2.0f)
        }) {
            camera.transform.position = new Vector3(fall.CamX, fall.CamY, -10f);
            scenery.ApplyView(fall.CamX, fall.CamY);
            PositionLayers(container, entries, camera.transform.position);
            var tex = Render(camera, 1920);
            File.WriteAllBytes($"{Output}/quick-{fall.Name}-1920.png", tex.EncodeToPNG());
            UnityEngine.Object.Destroy(tex);
        }
        Debug.Log("Captured 9 Milestone 2 quick preview stills (including camY=2.0 fall checks) into " + Output);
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

    sealed class Milestone2Teleporter : MonoBehaviour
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
                    course.Run.TryActivateCheckpoint(2, wp.Spawn, true);
                    course.Cat.RespawnAt(wp.Spawn);
                    follow.Snap();
                    follow.Follow(0);
                    Debug.Log($"[Milestone 2] Teleported to {i + 1}: {wp.Name} ({wp.Spawn.x:0.0}, {wp.Spawn.y:0.0})");
                    break;
                }
            }
        }
    }
}
