using UnityEngine;

// Painted parallax, terrain and water renderer for the playable course.
[DefaultExecutionOrder(100)]
public sealed partial class SceneryRenderer : MonoBehaviour
{
    public const float SkyTravel = 0.05f, ValleyTravel = 0.14f, CanopyTravel = 0.08f;
    public const float NearValleyTravelY = 0.22f, FarRidgesTravelY = 0.14f;
    public const float FinaleRuinTravel = .22f;
    public Camera View { get; private set; }
    public const float CameraFloor = 1f;
    // Half the height of the normal course view (the camera's orthographic size at zoom 1).
    public const float NormalViewHalfHeight = 5.5f;
    public static bool IsFloating(int index) => index == 3 || index == 4 || index == 8 || index == 12;
    public CatController Cat { get; private set; }
    // Optional course-owned styling; null retains the original Movement Lab selection.
    public int[] FloatingPlatforms, RootPlatforms;
    public bool RouteLandmarks;
    public static readonly float[] LandmarkAnchors = { 84, 216, 354 };

    struct RouteBackdropSpec
    {
        public string Name;
        public string ResourcePath;
        public float AnchorX, RefY, Z, TravelX, TravelY, PixelsPerUnit, BaseLocalY;
        public float Fog, Sat, Bright, AlphaFloor;
        public Color FogTint;
        public bool MillMotion, WillowMotion;
        public Vector2 MillCenter, MillRadius;
        public int AlignEdge; // -1 = right edge at anchor (west half), 0 = centered, +1 = left edge at anchor (east half)
    }

    sealed class RouteBackdropEntry
    {
        public Transform Transform;
        public float AnchorX, RefY, TravelX, TravelY, OffsetX, BaseY, HalfWidth, CenterOffsetX;
        public bool IsPanoramaTile;
    }

    const string SceneryRoot = "GoldenRiver/Scenery/";
    const float StripPixelsPerUnit = 100f;
    const float StripAnchorX = -7.22f;
    const float StripLeftMargin = -16f;
    const float VisibilityMargin = 36f;

    static readonly string[] RouteNearTiles = {
        SceneryRoot + "bg-near-valley-00", SceneryRoot + "bg-near-valley-01",
        SceneryRoot + "bg-near-valley-02", SceneryRoot + "bg-near-valley-03",
        SceneryRoot + "bg-near-valley-04", SceneryRoot + "bg-near-valley-05",
        SceneryRoot + "bg-near-valley-06", SceneryRoot + "bg-near-valley-07",
        SceneryRoot + "bg-near-valley-08"
    };

    static readonly string[] RouteFarTiles = {
        SceneryRoot + "bg-far-ridges-00", SceneryRoot + "bg-far-ridges-01",
        SceneryRoot + "bg-far-ridges-02", SceneryRoot + "bg-far-ridges-03",
        SceneryRoot + "bg-far-ridges-04", SceneryRoot + "bg-far-ridges-05"
    };

    static readonly RouteBackdropSpec[] RouteLandmarkSpecs = {
        new RouteBackdropSpec {
            Name = "Unique landmark waterwheel", ResourcePath = SceneryRoot + "bg-landmark-watermill-v1",
            AnchorX = 84f, RefY = 1.0f, Z = 6f, TravelX = 0.42f, TravelY = 0.25f, PixelsPerUnit = 102f,
            BaseLocalY = -3.25f - 325f / 102f, Fog = 0.06f, Sat = 0.94f, Bright = 0.97f, AlphaFloor = 0.40f,
            FogTint = new Color(0.75f, 0.75f, 0.80f)
        },
        new RouteBackdropSpec {
            Name = "Unique landmark viaduct", ResourcePath = SceneryRoot + "bg-landmark-aqueduct-v1",
            AnchorX = 216f, RefY = 1.0f, Z = 13f, TravelX = 0.20f, TravelY = 0.25f, PixelsPerUnit = 92f,
            BaseLocalY = -4.90f - 325f / 92f, Fog = 0.14f, Sat = 0.88f, Bright = 0.97f, AlphaFloor = 0.40f,
            FogTint = new Color(0.68f, 0.69f, 0.84f)
        },
        new RouteBackdropSpec {
            Name = "Unique landmark cat king", ResourcePath = SceneryRoot + "bg-landmark-cat-king-v1",
            AnchorX = 318f, RefY = 1.0f, Z = 14.5f, TravelX = 0.15f, TravelY = 0.24f, PixelsPerUnit = 108f,
            BaseLocalY = -4.25f - 325f / 108f, Fog = 0.22f, Sat = 0.82f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.69f, 0.70f, 0.85f)
        },
        new RouteBackdropSpec {
            Name = "Unique landmark willow", ResourcePath = SceneryRoot + "bg-landmark-willow-v1",
            AnchorX = 354f, RefY = 1.0f, Z = 9f, TravelX = 0.30f, TravelY = 0.25f, PixelsPerUnit = 104f,
            BaseLocalY = -3.80f - 325f / 104f, Fog = 0.09f, Sat = 0.92f, Bright = 0.97f, AlphaFloor = 0.40f,
            FogTint = new Color(0.70f, 0.72f, 0.82f), WillowMotion = true
        },
        new RouteBackdropSpec {
            Name = "Unique landmark abbey west", ResourcePath = SceneryRoot + "bg-landmark-abbey-west-v1",
            AnchorX = 580f, RefY = 2.0f, Z = 11.5f, TravelX = 0.22f, TravelY = 0.25f, PixelsPerUnit = 74f,
            BaseLocalY = -5.45f - 345f / 74f, Fog = 0.16f, Sat = 0.87f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.69f, 0.70f, 0.85f), AlignEdge = -1
        },
        new RouteBackdropSpec {
            Name = "Unique landmark abbey east", ResourcePath = SceneryRoot + "bg-landmark-abbey-east-v1",
            AnchorX = 580f, RefY = 2.0f, Z = 11.5f, TravelX = 0.22f, TravelY = 0.25f, PixelsPerUnit = 74f,
            BaseLocalY = -5.45f - 345f / 74f, Fog = 0.16f, Sat = 0.87f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.69f, 0.70f, 0.85f), AlignEdge = 1
        },
        new RouteBackdropSpec {
            Name = "Unique hillside fortress", ResourcePath = SceneryRoot + "bg-landmark-fortress-v1",
            AnchorX = 774f, RefY = 4.5f, Z = 10f, TravelX = 0.25f, TravelY = 0.26f, PixelsPerUnit = 80f,
            BaseLocalY = -5.45f - 325f / 80f, Fog = 0.16f, Sat = 0.86f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.68f, 0.68f, 0.83f)
        },
        new RouteBackdropSpec {
            Name = "Unique landmark citadel west", ResourcePath = SceneryRoot + "bg-landmark-citadel-west-v1",
            AnchorX = 1105f, RefY = 11.5f, Z = 11.5f, TravelX = 0.21f, TravelY = 0.25f, PixelsPerUnit = 72f,
            BaseLocalY = -5.45f - 345f / 72f, Fog = 0.16f, Sat = 0.88f, Bright = 0.99f, AlphaFloor = 0.40f,
            FogTint = new Color(0.74f, 0.71f, 0.82f), AlignEdge = -1
        },
        new RouteBackdropSpec {
            Name = "Unique landmark citadel east", ResourcePath = SceneryRoot + "bg-landmark-citadel-east-v1",
            AnchorX = 1105f, RefY = 11.5f, Z = 11.5f, TravelX = 0.21f, TravelY = 0.25f, PixelsPerUnit = 72f,
            BaseLocalY = -5.45f - 345f / 72f, Fog = 0.16f, Sat = 0.88f, Bright = 0.99f, AlphaFloor = 0.40f,
            FogTint = new Color(0.74f, 0.71f, 0.82f), AlignEdge = 1
        },
        new RouteBackdropSpec {
            Name = "Unique landmark roof gardens", ResourcePath = SceneryRoot + "bg-landmark-roof-gardens-v1",
            AnchorX = 1356f, RefY = 12.5f, Z = 11f, TravelX = 0.24f, TravelY = 0.26f, PixelsPerUnit = 92f,
            BaseLocalY = -4.40f - 351f / 92f, Fog = 0.15f, Sat = 0.90f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.68f, 0.69f, 0.84f)
        },
        new RouteBackdropSpec {
            Name = "Unique landmark courtyard", ResourcePath = SceneryRoot + "bg-landmark-courtyard-v1",
            AnchorX = 1605f, RefY = 12.5f, Z = 11.5f, TravelX = 0.24f, TravelY = 0.26f, PixelsPerUnit = 104f,
            BaseLocalY = -5.40f - 356f / 104f, Fog = 0.14f, Sat = 0.90f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.68f, 0.69f, 0.84f)
        },
        new RouteBackdropSpec {
            Name = "Unique crown hillside", ResourcePath = SceneryRoot + "bg-landmark-crown-keep-v1",
            AnchorX = 1805f, RefY = 12.5f, Z = 12f, TravelX = 0.22f, TravelY = 0.26f, PixelsPerUnit = 92f,
            BaseLocalY = -4.90f - 366f / 92f, Fog = 0.16f, Sat = 0.88f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.68f, 0.69f, 0.84f)
        },
        new RouteBackdropSpec {
            Name = "Collapsed watchtower", ResourcePath = SceneryRoot + "bg-landmark-watchtower-v1",
            AnchorX = 1948f, RefY = 12.5f, Z = 10.5f, TravelX = 0.24f, TravelY = 0.26f, PixelsPerUnit = 98f,
            BaseLocalY = -4.55f - 323f / 98f, Fog = 0.11f, Sat = 0.92f, Bright = 0.98f, AlphaFloor = 0.40f,
            FogTint = new Color(0.69f, 0.70f, 0.84f)
        }
    };

    readonly System.Collections.Generic.List<RouteBackdropEntry> routeBackdrops = new System.Collections.Generic.List<RouteBackdropEntry>();
    readonly System.Collections.Generic.List<Material> ownedMaterials = new System.Collections.Generic.List<Material>();
    readonly System.Collections.Generic.List<Material> nearPanoramaMaterials = new System.Collections.Generic.List<Material>();
    readonly System.Collections.Generic.List<Material> farPanoramaMaterials = new System.Collections.Generic.List<Material>();
    Material landmarkMaterial, finaleMaterial, routeSkyMaterial;
    float routeSkyTileWorldWidth;
    Transform catKingLandmark;
    MeshRenderer finaleGateRenderer;
    MaterialPropertyBlock finaleGateBlock;
    Mesh finishMotesMesh;
    Material finishMotesMaterial;
    MeshRenderer finishMotesRenderer;
    readonly Vector3[] finishMoteVertices = new Vector3[80];
    readonly Color[] finishMoteColors = new Color[80];
    readonly Transform[] easterEggs = new Transform[3];
    float fishClock, waterCaptureTime = -1;
    readonly Transform[] layers = new Transform[3];
    readonly Material[] materials = new Material[3];
    readonly System.Collections.Generic.List<Mesh> terrainMeshes = new System.Collections.Generic.List<Mesh>();
    Material terrainMaterial, cornerMaterial, riverFrontMaterial;
    Transform riverFront;
    Mesh quadMesh;
    bool initialized;
    Vector3[] coursePlatforms;
    static readonly float[] TravelFactors = { SkyTravel, ValleyTravel, CanopyTravel };

    public void InitializeForCourse(Camera camera, CatController cat, Vector3[] platforms)
    {
        View = camera;
        Cat = cat;
        coursePlatforms = platforms;
        Initialize();
    }

    static Material PaintedMaterial(string name, string shader)
    {
        var source = Resources.Load<Material>("BackgroundStudy/" + name);
        return source ? new Material(source) : new Material(Shader.Find(shader));
    }

    // Camera-relative travel, calculated absolutely: reversals and teleports cannot accumulate drift.
    public static float Offset(float cameraX, float speed) => cameraX * (1 - speed);
    public static float TileCenter(float cameraX, float speed, float width) =>
        Mathf.Floor(cameraX * speed / width + 0.5f) * width;

    void Initialize()
    {
        if (initialized) return;
        initialized = true;
        // Render-only unit quad: never create a primitive's temporary MeshCollider.
        quadMesh = new Mesh { name = "Scenery unit quad" };
        quadMesh.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f),
            new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f) };
        quadMesh.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        quadMesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        quadMesh.RecalculateBounds();
        var atlas = Resources.Load<Texture2D>("BackgroundStudy/painted-atlas");
        var textures = new[] { atlas, Resources.Load<Texture2D>("BackgroundStudy/recessed-valley-v4"),
            Resources.Load<Texture2D>("BackgroundStudy/distant-canopy-v3") };
        for (int i = 0; i < 3; i++)
        {
            layers[i] = new GameObject("Painted depth " + i).transform;
            layers[i].SetParent(transform, false);
            if (RouteLandmarks)
            {
                if (i == 0)
                {
                    BuildRouteSky(layers[i]);
                }
                else if (i == 1)
                {
                    BuildRoutePanorama(layers[i], RouteNearTiles, "Continuous valley tile ", 16f,
                        ValleyTravel, NearValleyTravelY, -9.60f, 0.34f, 0.70f, 0.99f, new Color(0.69f, 0.70f, 0.85f));
                }
                else
                {
                    BuildRoutePanorama(layers[i], RouteFarTiles, "Continuous ridge tile ", 24f,
                        CanopyTravel, FarRidgesTravelY, -7.90f, 0.45f, 0.52f, 1.01f, new Color(0.70f, 0.71f, 0.86f));
                }
                continue;
            }
            materials[i] = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
            materials[i].mainTexture = textures[i];
            materials[i].SetFloat("_Cutout", i == 0 ? 0 : 1);
            if (i == 1)
            {
                materials[i].SetFloat("_Fog", 0.32f);
                materials[i].SetFloat("_Saturation", 0.8f);
            }
            if (i == 2)
            {
                materials[i].SetFloat("_Fog", 0.42f);
                materials[i].SetFloat("_Saturation", 0.75f);
            }
            float width = LayerWidth(i);
            for (int tile = -1; tile <= 1; tile++)
            {
                var panel = Quad();
                panel.name = "Mirrored scenery tile " + tile;
                panel.transform.SetParent(layers[i], false);
                panel.transform.localPosition = new Vector3(tile * width, i == 0 ? 0 : -1,
                    i == 0 ? 30 : i == 1 ? 16 : 24);
                // Preserve the painting's proportions instead of stretching thin atlas strips.
                panel.transform.localScale = new Vector3(width, i == 0 ? width / 4.5f : width / 3, 1);
                panel.GetComponent<MeshRenderer>().sharedMaterial = materials[i];
            }
        }
        // Independent foreground water: no texture, geometry or perspective join to the valley.
        riverFront = new GameObject("Foreground water").transform;
        riverFront.SetParent(transform, false);
        riverFrontMaterial = PaintedMaterial("water-material", "LegendOfCat/StudyWater");
        riverFrontMaterial.mainTexture = Resources.Load<Texture2D>(RouteLandmarks ? "GoldenRiver/river-water-v2" : "BackgroundStudy/foreground-river");
        riverFrontMaterial.SetFloat("_Fog", 0.20f);
        riverFrontMaterial.SetFloat("_Saturation", 0.70f);
        // Keep transparent headroom: clipping at the old wave height cuts new crests into a rectangle.
        // Retain the original world/UV mapping for both the lab and route paintings.
        var waterMesh = new Mesh { name = "Visible foreground water" };
        waterMesh.vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f),
            new Vector3(-0.5f, 0), new Vector3(0.5f, 0) };
        waterMesh.uv = new[] { Vector2.zero, Vector2.right, new Vector2(0, 0.5f), new Vector2(1, 0.5f) };
        waterMesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        waterMesh.RecalculateBounds(); terrainMeshes.Add(waterMesh);
        for (int tile = 0; tile < 3; tile++)
        {
            var front = Quad();
            front.name = "Foreground water tile " + tile;
            front.transform.SetParent(riverFront, false);
            front.transform.localPosition = new Vector3((tile - 1) * 16, RouteLandmarks ? -0.64f : -0.32f, -2);
            front.transform.localScale = new Vector3(16, 16 / 1.5f, 1);
            front.GetComponent<MeshRenderer>().sharedMaterial = riverFrontMaterial;
            front.GetComponent<MeshFilter>().sharedMesh = waterMesh;
        }
        terrainMaterial = PaintedMaterial("terrain-material", "LegendOfCat/StudyTerrain");
        terrainMaterial.mainTexture = Resources.Load<Texture2D>("BackgroundStudy/painted-pillar-v2");
        var platforms = coursePlatforms;
        for (int index = 0; index < platforms.Length; index++)
        {
            var p = platforms[index];
            if (RouteLandmarks && index >= MovementCourse.LevelOnePlatforms.Length && CaveRoute.ReplacesAscent(index - MovementCourse.LevelOnePlatforms.Length))
            {
                var registration = new GameObject("Native shore visual registration"); registration.transform.SetParent(transform, false); TerrainVisuals.Add(registration.transform);
            }
            else Terrain(p, FloatingAt(index), index);
        }
        if (RouteLandmarks)
        {
            CreateRouteLandmarks();
            CreateFinaleScenery();
            CreateEasterEggs();
            CreateRiverRocks();
        }
        cornerMaterial = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
        cornerMaterial.mainTexture = Resources.Load<Texture2D>("BackgroundStudy/foreground-corners");
        cornerMaterial.SetFloat("_Cutout", 1); cornerMaterial.SetFloat("_Fog", 0);
        cornerMaterial.SetFloat("_Corner", 1);
        float halfView = View.orthographicSize * 16 / 9;
        for (int side = 0; side < 2; side++)
        {
            var corners = Quad();
            corners.name = "Foreground corner foliage " + side;
            corners.transform.SetParent(View.transform, false);
            // Each half of the source retains its aspect ratio. Scaling the entire
            // painting leaves natural leaf contours instead of clipping a straight top.
            corners.transform.localPosition = new Vector3((side == 0 ? -1 : 1) * (halfView - 2.25f), -2.5f, 1);
            corners.transform.localScale = new Vector3(4.5f, 6, 1);
            var renderer = corners.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = cornerMaterial; renderer.sortingOrder = 10;
            var parameters = new MaterialPropertyBlock(); parameters.SetFloat("_CornerSide", side);
            renderer.SetPropertyBlock(parameters);
        }
        ApplyViewport(Screen.width, Screen.height);
        ApplyView(6, CameraFloor);
    }

    public readonly System.Collections.Generic.List<Transform> TerrainVisuals = new System.Collections.Generic.List<Transform>();
    public bool FloatingAt(int index)
    {
        int finaleIndex = index - MovementCourse.LevelOnePlatforms.Length - MovementCourse.AscentPlatforms.Length;
        if (RouteLandmarks && finaleIndex >= 0)
            return FinaleRoute.Definitions[finaleIndex].Material != FinaleRoute.Form.Garden || coursePlatforms[index].z < 14;
        return RouteLandmarks && index >= MovementCourse.LevelOnePlatforms.Length && coursePlatforms[index].z < 10 ||
            (FloatingPlatforms == null ? IsFloating(index) : System.Array.IndexOf(FloatingPlatforms, index) >= 0);
    }


    public static void MatchFloatingCollider(GameObject platform, Transform visual)
    {
        var properties = new MaterialPropertyBlock(); visual.GetComponent<MeshRenderer>().GetPropertyBlock(properties);
        string name = properties.GetTexture("_MainTex").name;
        var profile = TerrainArtProfile.Find(name);
        if (profile == null) return;
        var underside = profile.Underside;
        var old = platform.GetComponent<BoxCollider2D>(); old.enabled = false;
        var polygon = platform.AddComponent<PolygonCollider2D>();
        var points = new Vector2[underside.Count + 2];
        points[0] = new Vector2(-.5f, .5f); points[1] = new Vector2(.5f, .5f);
        var bounds = visual.GetComponent<MeshFilter>().sharedMesh.bounds;
        for (int i = 0; i < underside.Count; i++)
        {
            Vector2 uv = underside[i];
            var painted = new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, uv.x), Mathf.Lerp(bounds.min.y, bounds.max.y, uv.y), 0);
            points[i + 2] = platform.transform.InverseTransformPoint(visual.TransformPoint(painted));
        }
        if (profile.TopLeftUV.HasValue)
        {
            for (int i = 0; i < 2; i++)
            {
                var uv = i == 0 ? profile.TopLeftUV.Value : profile.TopRightUV.Value;
                var painted = new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, uv.x), Mathf.Lerp(bounds.min.y, bounds.max.y, uv.y), 0);
                points[i] = platform.transform.InverseTransformPoint(visual.TransformPoint(painted));
            }
        }
        polygon.points = points;
        Object.Destroy(old);
    }

    public Transform AddFinaleObstacle(Vector3 platform) => Terrain(platform, true, -2, true);
    public void GroundFinaleObstacle(Transform bank) => RegisteredFinaleGrass(bank, "Rubble footing grass");
    public Transform AddRecoveryTerrain(Vector3 platform) => Terrain(platform, true, 0);
    public void GroundRecovery(Transform floor) => RegisteredFinaleGrass(floor, "Counterweight footing grass");

    Transform Terrain(Vector3 platform, bool floating, int variant, bool rubble = false)
    {
        // Artwork owns its silhouette; the collider owns the exact standable span.
        bool bank = platform.z >= 6;
        float contact = platform.y + 0.75f;
        // Register contact independently from the authored grass tufts above it.
        bool variedCourse = FloatingPlatforms != null;
        bool distinctShelf = floating && variedCourse;
        bool rootShelf = distinctShelf && (System.Array.IndexOf(RootPlatforms, variant) >= 0 ||
            variant >= MovementCourse.LevelOnePlatforms.Length + 83 && variant < MovementCourse.LevelOnePlatforms.Length + MovementCourse.OverlookIndex);
        int finaleIndex = variant - MovementCourse.LevelOnePlatforms.Length - MovementCourse.AscentPlatforms.Length;
        if (RouteLandmarks && finaleIndex >= 0 && finaleIndex < FinaleRoute.Definitions.Count)
            rootShelf = distinctShelf && FinaleRoute.Definitions[finaleIndex].Material == FinaleRoute.Form.Root;
        bool compactShelf = distinctShelf && platform.z <= (rootShelf ? 4.25f : 4.5f);
        string texturePath;
        float contactUV, landingFraction;
        if (distinctShelf)
        {
            var shelf = TerrainArtProfile.Find((rootShelf ? "shelf-root" : "shelf-masonry") + (compactShelf ? "-compact-v3" : ""));
            texturePath = shelf.TexturePath; contactUV = shelf.ContactUV; landingFraction = shelf.LandingFraction;
        }
        else if (variedCourse)
        {
            string form = platform.z >= 18 ? "wide" : platform.z >= 10 ? "medium" : "narrow";
            texturePath = "GoldenRiver/bank-" + form + "-v3";
            contactUV = form == "narrow" ? 0.66f : 0.587f;
            landingFraction = form == "narrow" ? 0.94f : 0.89f;
        }
        else
        {
            texturePath = floating ? "BackgroundStudy/painted-shelf-v3" : bank ? "BackgroundStudy/painted-bank-v2" : "BackgroundStudy/painted-pillar-v2";
            contactUV = floating ? 0.66f : bank ? 0.587f : 0.748f;
            landingFraction = floating ? 0.90f : bank ? 0.89f : 0.76f;
        }
        bool ascentShelf = distinctShelf && variant >= MovementCourse.LevelOnePlatforms.Length && !compactShelf && !rootShelf;
        if (ascentShelf) texturePath = "GoldenRiver/shelf-ascent-masonry-v1";
        bool tallBank = variedCourse && !floating && platform.x > 425 && contact >= 1.5f;
        if (tallBank) { texturePath = "GoldenRiver/bank-tall-ascent-v1"; contactUV = 0.914f; landingFraction = 0.86f; }
        bool finaleArt = RouteLandmarks && finaleIndex >= 0 && finaleIndex < FinaleRoute.Definitions.Count && distinctShelf && !rootShelf;
        TerrainArtProfile profile = null;
        if (finaleArt) profile = TerrainArtProfile.ForFinale(FinaleRoute.Definitions[finaleIndex].Material);
        else if (rubble) profile = TerrainArtProfile.Find("finale-rubble-v1");
        else if (distinctShelf) profile = TerrainArtProfile.Find(texturePath.Substring("GoldenRiver/".Length));
        if (profile != null)
        {
            texturePath = profile.TexturePath; contactUV = profile.ContactUV; landingFraction = profile.LandingFraction;
        }
        float width = platform.z / landingFraction;
        float sourceAspect = compactShelf ? 2 : 3;
        if (tallBank || finaleArt || rubble)
        {
            var source = Resources.Load<Texture2D>(texturePath);
            sourceAspect = (float)source.width / source.height;
        }
        float bottom = distinctShelf || tallBank ? contact - width / sourceAspect * contactUV : floating ? contact - 0.90f : -4.5f;
        float crown = distinctShelf || tallBank ? contact + width / sourceAspect * (1 - contactUV) : contact + (floating ? 0.35f : 0.60f);
        float half = width * 0.5f;
        var vertices = new[] {
            new Vector3(-half, bottom, 2), new Vector3(half, bottom, 2),
            new Vector3(-half, contact, 2), new Vector3(half, contact, 2),
            new Vector3(-half, crown, 2), new Vector3(half, crown, 2)
        };
        bool mirror = !variedCourse && variant % 3 == 1;
        float left = mirror ? 1 : 0, right = 1 - left;
        var mesh = new Mesh { name = distinctShelf ? (rootShelf ? "Root island" : "Masonry shelf") + (compactShelf ? " compact" : " long") : variedCourse ? "Painted grounded bank" : floating ? "Painted floating rock" : "Painted grounded cliff" };
        mesh.vertices = vertices;
        mesh.uv = new[] { new Vector2(left, 0), new Vector2(right, 0),
            new Vector2(left, contactUV), new Vector2(right, contactUV),
            new Vector2(left, 1), new Vector2(right, 1) };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5 };
        mesh.RecalculateBounds(); terrainMeshes.Add(mesh);
        if (finaleArt) mesh.name = "Finale " + FinaleRoute.Definitions[finaleIndex].Material + " terrain";
        if (rubble) mesh.name = "Grounded rubble";
        var visual = new GameObject(mesh.name); visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(platform.x, 0, 0);
        visual.AddComponent<MeshFilter>().sharedMesh = mesh;
        TerrainVisuals.Add(visual.transform);
        var renderer = visual.AddComponent<MeshRenderer>(); renderer.sharedMaterial = terrainMaterial;
        var parameters = new MaterialPropertyBlock();
        parameters.SetTexture("_MainTex", Resources.Load<Texture2D>(texturePath));
        renderer.SetPropertyBlock(parameters);
        if (!variedCourse && !floating && (variant == 0 || variant == 2 || variant == 6 || variant == 10 || variant == 13))
            ShoreFoot(platform, variant == 0 || variant == 10 ? -1 : 1);
        return visual.transform;
    }

    void CreateFinaleScenery()
    {
        finaleMaterial = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
        finaleMaterial.SetFloat("_Cutout", 1);
        finaleMaterial.SetFloat("_Fog", .28f); finaleMaterial.SetFloat("_Saturation", .86f);
        Transform Painting(string name, string texture, Vector3 center, float width, float fog)
        {
            var image = Resources.Load<Texture2D>("GoldenRiver/" + texture);
            var item = Quad(); item.name = name; item.transform.SetParent(transform, false);
            item.transform.localPosition = center; item.transform.localScale = new Vector3(width, width * image.height / image.width, 1);
            item.GetComponent<MeshRenderer>().sharedMaterial = finaleMaterial;
            var block = new MaterialPropertyBlock(); block.SetTexture("_MainTex", image); block.SetFloat("_Fog", fog); block.SetFloat("_Brightness", .96f);
            item.GetComponent<MeshRenderer>().SetPropertyBlock(block); return item.transform;
        }
        var last = FinaleRoute.Last;
        var gate = Painting("Sunlit final gateway", "finale-gate-v1", new Vector3(last.x + 1, last.y + .75f + 10f / 3 - .22f, 1), 10, .03f);
        finaleGateRenderer = gate.GetComponent<MeshRenderer>();
        finaleGateBlock = new MaterialPropertyBlock();
        finaleGateRenderer.GetPropertyBlock(finaleGateBlock);
        CreateFinishMotes(new Vector3(last.x + 1, last.y + .75f, -.15f));
        var diagonal = FinaleRoute.Platforms[FinaleRoute.DiagonalIndex];
        Painting("Inclined counterweight bearings", "finale-guide-v1", new Vector3(diagonal.x, diagonal.y + .08f, 3), 9, .12f);
        var lift = FinaleRoute.Platforms[FinaleRoute.LiftIndex];
        Painting("Vertical counterweight tower", "finale-vertical-guide-v1", new Vector3(lift.x, lift.y + .85f, 3), 4, .12f);
        // The registered bank crown covers gateway foot seams, using the original pixels.
        var ground = TerrainVisuals[MovementCourse.CompletePlatforms.Length - 1];
        RegisteredFinaleGrass(ground, "Gateway ground overlap");
    }

    void BuildRouteSky(Transform parent)
    {
        var skyTex = Resources.Load<Texture2D>(SceneryRoot + "bg-sky-seamless-v1");
        float skyHeight = 11.4f;
        routeSkyTileWorldWidth = skyHeight * skyTex.width / skyTex.height;
        float skyQuadW = 22.0f;
        float uSpan = skyQuadW / routeSkyTileWorldWidth;
        var mesh = new Mesh { name = "Seamless sky mesh" };
        mesh.vertices = new[] {
            new Vector3(-skyQuadW * 0.5f, -skyHeight * 0.5f, 0f),
            new Vector3( skyQuadW * 0.5f, -skyHeight * 0.5f, 0f),
            new Vector3(-skyQuadW * 0.5f,  skyHeight * 0.5f, 0f),
            new Vector3( skyQuadW * 0.5f,  skyHeight * 0.5f, 0f)
        };
        mesh.uv = new[] {
            new Vector2(0f, 0f), new Vector2(uSpan, 0f),
            new Vector2(0f, 1f), new Vector2(uSpan, 1f)
        };
        mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
        mesh.RecalculateBounds();
        terrainMeshes.Add(mesh);
        routeSkyMaterial = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
        routeSkyMaterial.mainTexture = skyTex;
        routeSkyMaterial.SetFloat("_Cutout", 1f);
        routeSkyMaterial.SetFloat("_AlphaFloor", 0f);
        routeSkyMaterial.SetFloat("_Fog", 0f);
        routeSkyMaterial.SetFloat("_Saturation", 1f);
        routeSkyMaterial.SetFloat("_Brightness", 1f);
        materials[0] = routeSkyMaterial;
        var sky = new GameObject("Seamless sunset sky", typeof(MeshFilter), typeof(MeshRenderer));
        sky.transform.SetParent(parent, false);
        sky.transform.localPosition = new Vector3(0f, 0f, 30f);
        sky.GetComponent<MeshFilter>().sharedMesh = mesh;
        sky.GetComponent<MeshRenderer>().sharedMaterial = routeSkyMaterial;
    }

    void BuildRoutePanorama(Transform parent, string[] resourcePaths, string namePrefix, float z,
        float travelX, float travelY, float baseY, float fog, float sat, float bright, Color fogTint)
    {
        float cursor = StripLeftMargin;
        var targetList = z < 20f ? nearPanoramaMaterials : farPanoramaMaterials;
        for (int i = 0; i < resourcePaths.Length; i++)
        {
            var tex = Resources.Load<Texture2D>(resourcePaths[i]);
            float w = tex.width / StripPixelsPerUnit;
            float h = tex.height / StripPixelsPerUnit;
            var item = CreateAnchoredQuad(parent, namePrefix + i, tex, w, h, alignEdge: 1, z,
                fog, sat, bright, fogTint, alphaFloor: 0.10f, millMotion: false, willowMotion: false,
                Vector2.zero, Vector2.zero);
            targetList.Add(item.GetComponent<MeshRenderer>().sharedMaterial);
            routeBackdrops.Add(new RouteBackdropEntry
            {
                Transform = item,
                AnchorX = StripAnchorX,
                RefY = CameraFloor,
                TravelX = travelX,
                TravelY = travelY,
                OffsetX = cursor,
                BaseY = baseY,
                HalfWidth = w * 0.5f,
                CenterOffsetX = w * 0.5f,
                IsPanoramaTile = true
            });
            cursor += w;
        }
    }

    void CreateRouteLandmarks()
    {
        landmarkMaterial = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
        landmarkMaterial.SetFloat("_Cutout", 1);
        landmarkMaterial.SetFloat("_Fog", 0.24f);
        landmarkMaterial.SetFloat("_Saturation", 0.72f);
        foreach (var spec in RouteLandmarkSpecs)
        {
            var tex = Resources.Load<Texture2D>(spec.ResourcePath);
            float w = tex.width / spec.PixelsPerUnit;
            float h = tex.height / spec.PixelsPerUnit;
            var item = CreateAnchoredQuad(transform, spec.Name, tex, w, h, spec.AlignEdge, spec.Z,
                spec.Fog, spec.Sat, spec.Bright, spec.FogTint, spec.AlphaFloor,
                spec.MillMotion, spec.WillowMotion, spec.MillCenter, spec.MillRadius);
            if (spec.Name == "Unique landmark cat king") catKingLandmark = item;
            routeBackdrops.Add(new RouteBackdropEntry
            {
                Transform = item,
                AnchorX = spec.AnchorX,
                RefY = spec.RefY,
                TravelX = spec.TravelX,
                TravelY = spec.TravelY,
                OffsetX = 0f,
                BaseY = spec.BaseLocalY,
                HalfWidth = w * 0.5f,
                CenterOffsetX = spec.AlignEdge * (w * 0.5f),
                IsPanoramaTile = false
            });
        }
    }

    Transform CreateAnchoredQuad(Transform parent, string name, Texture2D texture, float width, float height,
        int alignEdge, float z, float fog, float sat, float bright, Color fogTint, float alphaFloor,
        bool millMotion, bool willowMotion, Vector2 millCenter, Vector2 millRadius)
    {
        var item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        item.transform.SetParent(parent, false);
        float left = alignEdge < 0 ? -width : alignEdge > 0 ? 0f : -width * 0.5f;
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
        terrainMeshes.Add(mesh);
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        var material = PaintedMaterial("background-material", "LegendOfCat/BackgroundStudy");
        material.mainTexture = texture;
        material.SetFloat("_Cutout", 1f);
        material.SetFloat("_AlphaFloor", alphaFloor);
        material.SetFloat("_Fog", fog);
        material.SetFloat("_Saturation", sat);
        material.SetFloat("_Brightness", bright);
        material.SetColor("_FogTint", fogTint);
        if (millMotion)
        {
            material.SetFloat("_MillMotion", 1f);
            material.SetVector("_MillCenter", new Vector4(millCenter.x, millCenter.y, 0f, 0f));
            material.SetVector("_MillRadius", new Vector4(millRadius.x, millRadius.y, 0f, 0f));
        }
        if (willowMotion) material.SetFloat("_WillowMotion", 1f);
        ownedMaterials.Add(material);
        item.GetComponent<MeshRenderer>().sharedMaterial = material;
        item.transform.localPosition = new Vector3(0f, -5.5f, z);
        return item.transform;
    }

    void RegisteredFinaleGrass(Transform ground, string name)
    {
        var source = ground.GetComponent<MeshFilter>().sharedMesh;
        var vertices = source.vertices; var uv = source.uv;
        float bottom = vertices[2].y - .5f;
        float bottomUV = Mathf.Lerp(uv[0].y, uv[2].y, Mathf.InverseLerp(vertices[0].y, vertices[2].y, bottom));
        for (int j = 0; j < vertices.Length; j++) vertices[j].z = .5f;
        vertices[0].y = vertices[1].y = bottom; uv[0].y = uv[1].y = bottomUV;
        var mesh = new Mesh { name = "Registered gate grass" }; mesh.vertices = vertices; mesh.uv = uv; mesh.triangles = source.triangles; mesh.RecalculateBounds(); terrainMeshes.Add(mesh);
        var grass = Quad(); grass.name = name; grass.transform.SetParent(ground, false);
        grass.GetComponent<MeshFilter>().sharedMesh = mesh; grass.GetComponent<MeshRenderer>().sharedMaterial = terrainMaterial;
        var parameters = new MaterialPropertyBlock(); ground.GetComponent<MeshRenderer>().GetPropertyBlock(parameters); grass.GetComponent<MeshRenderer>().SetPropertyBlock(parameters);
    }

    void CreateFinishMotes(Vector3 origin)
    {
        var checkpointMaterial = Resources.Load<Material>("GoldenRiver/checkpoint-material");
        if (!checkpointMaterial) return;
        finishMotesMesh = new Mesh { name = "Sunlit gateway finish motes" };
        var uv = new Vector2[80]; var triangles = new int[120];
        for (int i = 0; i < 20; i++)
        {
            int v = i * 4, t = i * 6;
            uv[v] = Vector2.zero; uv[v + 1] = Vector2.right; uv[v + 2] = Vector2.up; uv[v + 3] = Vector2.one;
            triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
        }
        finishMotesMesh.vertices = finishMoteVertices;
        finishMotesMesh.uv = uv;
        finishMotesMesh.triangles = triangles;
        var motes = new GameObject("Sunlit gateway motes", typeof(MeshFilter), typeof(MeshRenderer));
        motes.transform.SetParent(transform, false);
        motes.transform.localPosition = origin;
        motes.GetComponent<MeshFilter>().sharedMesh = finishMotesMesh;
        finishMotesMaterial = new Material(checkpointMaterial);
        finishMotesMaterial.SetFloat("_Spark", 1);
        finishMotesRenderer = motes.GetComponent<MeshRenderer>();
        finishMotesRenderer.sharedMaterial = finishMotesMaterial;
        finishMotesRenderer.enabled = false;
    }

    public void SetFinishPresentation(bool active, float elapsedSeconds)
    {
        if (finaleGateRenderer && finaleGateBlock != null)
        {
            float bloom = active ? Mathf.Sin(Mathf.Clamp01(elapsedSeconds / 1.4f) * Mathf.PI * .5f) * .16f
                + Mathf.Sin(Mathf.Clamp01(elapsedSeconds / 2.2f) * Mathf.PI) * .10f : 0f;
            finaleGateBlock.SetFloat("_Brightness", .96f + bloom);
            finaleGateRenderer.SetPropertyBlock(finaleGateBlock);
        }
        if (!finishMotesRenderer || !finishMotesMesh) return;
        finishMotesRenderer.enabled = active;
        if (!active) return;
        for (int i = 0; i < 20; i++)
        {
            float seed = Mathf.Repeat(i * .618034f, 1);
            float age = elapsedSeconds - i * .06f;
            float life = 1.6f + seed * .8f;
            float progress = Mathf.Clamp01(age / life);
            float alpha = age < 0 ? 0 : Mathf.Sin(progress * Mathf.PI) * .88f;
            var center = new Vector3((seed - .5f) * 4.4f + Mathf.Sin(age * 2.1f + i) * .28f,
                .45f + (i % 4) * .45f + progress * (2.6f + seed * 1.4f));
            float size = .05f + seed * .055f;
            int v = i * 4;
            finishMoteVertices[v] = center + new Vector3(-size, -size);
            finishMoteVertices[v + 1] = center + new Vector3(size, -size);
            finishMoteVertices[v + 2] = center + new Vector3(-size, size);
            finishMoteVertices[v + 3] = center + new Vector3(size, size);
            for (int j = 0; j < 4; j++) finishMoteColors[v + j] = new Color(1f, .82f + seed * .14f, .32f, alpha);
        }
        finishMotesMesh.vertices = finishMoteVertices;
        finishMotesMesh.colors = finishMoteColors;
        finishMotesMesh.RecalculateBounds();
    }

    void CreateEasterEggs()
    {
        // Review anchor only: the statue is painted into the valley so it shares its depth and masonry.
        var king = new GameObject("Easter egg cat king");
        king.transform.SetParent(transform, false);
        easterEggs[0] = king.transform;
        var fish = new GameObject("Easter egg watching fish");
        fish.transform.SetParent(transform, false);
        fish.transform.localPosition = new Vector3(96, -3.30f, -2.2f);
        easterEggs[1] = fish.transform;
        for (int i = 0; i < 2; i++)
        {
            var item = Quad();
            item.name = i == 0 ? "Drifting fish left" : "Drifting fish right";
            item.transform.SetParent(fish.transform, false);
            item.transform.localScale = new Vector3(0.95f, 0.95f, 1);
            var mesh = Instantiate(quadMesh);
            mesh.name = item.name + " mesh";
            float left = i * 0.5f, right = left + 0.5f;
            mesh.uv = new[] { new Vector2(left, 0), new Vector2(right, 0), new Vector2(left, 1), new Vector2(right, 1) };
            terrainMeshes.Add(mesh);
            item.GetComponent<MeshFilter>().sharedMesh = mesh;
            item.GetComponent<MeshRenderer>().sharedMaterial = landmarkMaterial;
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_MainTex", Resources.Load<Texture2D>("GoldenRiver/egg-watching-fish"));
            properties.SetFloat("_Fog", 0.02f); properties.SetFloat("_Brightness", 0.95f);
            properties.SetFloat("_Submerged", 1);
            item.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        }
        // These two belong after the introduction, without blocking the playable plane.
        var signBank = MovementCourse.AscentPlatforms[44];
        easterEggs[2] = Egg("no cats sign", "egg-no-cats-sign", new Vector3(signBank.x + 1, signBank.y + 1.79f, 3), new Vector2(2.2f, 2.2f), true);
        UpdateFish(fishClock);
    }

    Transform Egg(string name, string source, Vector3 position, Vector2 size, bool foreground)
    {
        var item = Quad();
        item.name = "Easter egg " + name;
        item.transform.SetParent(transform, false);
        item.transform.localPosition = position;
        item.transform.localScale = new Vector3(size.x, size.y, 1);
        item.GetComponent<MeshRenderer>().sharedMaterial = foreground ? terrainMaterial : landmarkMaterial;
        var properties = new MaterialPropertyBlock();
        properties.SetTexture("_MainTex", Resources.Load<Texture2D>("GoldenRiver/" + source));
        properties.SetFloat("_Fog", 0.28f); properties.SetFloat("_Brightness", 0.90f);
        item.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        return item.transform;
    }

    Texture2D descentCoverage;
    Rect descentWorldBounds;
    public void SetDescentCoverage(Texture2D coverage, Rect worldBounds)
    {
        descentCoverage = coverage;
        descentWorldBounds = worldBounds;
        terrainMaterial.SetTexture("_DryMask", coverage);
        riverFrontMaterial.SetTexture("_DryMask", coverage);
        terrainMaterial.SetFloat("_UseDryMask", 1);
        riverFrontMaterial.SetFloat("_UseDryMask", 1);
    }
    void UpdateDescentCoverage()
    {
        if (!descentCoverage) return;
        var bounds = descentWorldBounds;
        var minimum = transform.TransformPoint(new Vector3(bounds.xMin, bounds.yMin));
        var maximum = transform.TransformPoint(new Vector3(bounds.xMax, bounds.yMax));
        var rect = new Vector4(minimum.x, minimum.y, maximum.x - minimum.x, maximum.y - minimum.y);
        terrainMaterial.SetVector("_DryRect", rect);
        riverFrontMaterial.SetVector("_DryRect", rect);
    }

    void UpdateFish(float seconds)
    {
        if (!easterEggs[1]) return;
        easterEggs[1].localPosition = new Vector3(96 + 0.18f * Mathf.Sin(seconds * 0.7f), -3.30f, -2.2f);
        for (int i = 0; i < 2; i++)
        {
            float phase = seconds * 1.6f + i * 1.8f;
            var fish = easterEggs[1].GetChild(i);
            // The current slowly wins, then a short swimming stroke recovers the lost ground.
            float cycle = Mathf.Repeat(seconds / 2.4f + i * 0.43f, 1);
            float recovery = Mathf.SmoothStep(0, 1, Mathf.Clamp01((cycle - 0.76f) / 0.24f));
            float drift = 0.16f * (cycle - recovery);
            fish.localPosition = new Vector3((i == 0 ? -0.48f : 0.48f) + drift,
                0.055f * Mathf.Sin(phase), 0);
            Vector3 target = Cat ? transform.InverseTransformPoint(Cat.transform.position) : Vector3.zero;
            Vector3 position = easterEggs[1].localPosition + fish.localPosition;
            bool watching = Cat && Mathf.Abs(target.x - 96) < 9 && Vector2.Distance(target, position) < 11;
            float facing = watching ? (target.x >= position.x ? 1 : -1) : -1;
            // Both painted heads look upward; turn the silhouette and incline the head toward Mika.
            float nativeFacing = -1;
            fish.localScale = new Vector3(0.95f * facing * nativeFacing, 0.95f, 1);
            float gaze = watching ? Mathf.Clamp((target.x - position.x) * -2, -12, 12) : 0;
            float stroke = Mathf.Sin(recovery * Mathf.PI) * 6;
            fish.localRotation = Quaternion.Euler(0, 0, gaze + facing * stroke + 3 * Mathf.Sin(phase * 0.8f));
        }
    }

    void CreateRiverRocks()
    {
        float[] anchors = { 22, 78, 163, 273, 394, 487, 43, 120, 212, 327, 425, 511, 55, 138, 235, 303, 365, 455 };
        var atlases = new[] {
            Resources.Load<Texture2D>("GoldenRiver/river-rock-groups-v1"),
            Resources.Load<Texture2D>("GoldenRiver/river-rock-groups-v2"),
            Resources.Load<Texture2D>("GoldenRiver/river-rock-groups-v3")
        };
        float[] extraWidths = { 2.6f, 1.85f, 2.4f, 2.8f, 2.1f, 2.65f };
        float[] extraColumns = { 0, 490f / 1536, 1018f / 1536, 1 };
        for (int i = 0; i < anchors.Length; i++)
        {
            var rock = Quad();
            rock.name = "Unique river rock group " + i;
            rock.transform.SetParent(transform, false);
            int cell = i % 6;
            bool extra = i >= 12;
            rock.transform.localPosition = new Vector3(anchors[i], extra ? -3.82f : -4.47f, -2.3f);
            rock.transform.localScale = extra ? new Vector3(extraWidths[cell], 1.65f, 1) : new Vector3(2.2f, 2.2f, 1);
            var mesh = Instantiate(quadMesh);
            mesh.name = rock.name + " mesh";
            int column = cell % 3;
            float left = extra ? extraColumns[column] : column / 3f;
            float right = extra ? extraColumns[column + 1] : (column + 1) / 3f;
            float bottom = cell < 3 ? 0.5f : 0, top = bottom + 0.5f;
            mesh.uv = new[] { new Vector2(left, bottom), new Vector2(right, bottom),
                new Vector2(left, top), new Vector2(right, top) };
            terrainMeshes.Add(mesh);
            rock.GetComponent<MeshFilter>().sharedMesh = mesh;
            rock.GetComponent<MeshRenderer>().sharedMaterial = landmarkMaterial;
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_MainTex", atlases[i / 6]);
            if (i >= 6 && i < 12) properties.SetFloat("_AlphaFloor", 0.85f);
            properties.SetFloat("_Fog", 0.08f);
            properties.SetFloat("_Brightness", 0.9f);
            rock.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
        }
    }

    void ShoreFoot(Vector3 platform, int side)
    {
        // A low decorative buttress joins the cliff to its bank below the landing plane.
        var foot = Quad();
        foot.name = "Painted shore footing"; foot.transform.SetParent(transform, false);
        foot.transform.localPosition = new Vector3(platform.x + side * (platform.z * 0.5f + 1.25f), -2.65f, 3);
        foot.transform.localScale = new Vector3(4.8f * side, 2.6f, 1);
        var renderer = foot.GetComponent<MeshRenderer>(); renderer.sharedMaterial = terrainMaterial;
        var parameters = new MaterialPropertyBlock();
        parameters.SetTexture("_MainTex", Resources.Load<Texture2D>("BackgroundStudy/painted-shore-v2"));
        renderer.SetPropertyBlock(parameters);
    }
    GameObject Quad()
    {
        var item = new GameObject("Scenery quad", typeof(MeshFilter), typeof(MeshRenderer));
        item.GetComponent<MeshFilter>().sharedMesh = quadMesh;
        return item;
    }

    static float LayerWidth(int layer) => layer == 0 ? 64 : layer == 1 ? 40 : 48;

    public void ApplyView(float x, float y)
    {
        UpdateDescentCoverage();
        // Keep the damp-foot tint registered with the placed shore/water grid too.
        terrainMaterial.SetFloat("_CourseOriginY", transform.position.y);
        terrainMaterial.SetFloat("_CourseScale", transform.lossyScale.y);
        View.transform.position = new Vector3(x, y, -10);
        var localView = transform.InverseTransformPoint(new Vector3(x, y, 0));
        if (descentCoverage) cornerMaterial.SetFloat("_CornerDaylight", Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-6, 0, localView.y)));
        // Distant scenery has no physical join to the world-space terrain or foreground water.
        if (RouteLandmarks)
        {
            // The sky and the distant valley are painted for the normal view. Where the cave widens the
            // view, they grow with it, so they still fill the frame instead of floating in a dark void.
            float backdropScale = Mathf.Max(1, View.orthographicSize / (NormalViewHalfHeight * transform.lossyScale.y));
            for (int i = 0; i < 3; i++)
            {
                layers[i].localPosition = new Vector3(localView.x, localView.y, 0f);
                layers[i].localScale = new Vector3(backdropScale, backdropScale, 1);
            }
            if (routeSkyMaterial)
            {
                float uOffset = Mathf.Repeat(localView.x * SkyTravel / routeSkyTileWorldWidth, 1f);
                routeSkyMaterial.mainTextureOffset = new Vector2(uOffset, 0f);
            }
            // Smooth continuous atmospheric warming from misty green river valley toward sunlit golden highlands
            // (shared identically across adjacent panorama tiles so tile joins never show a tint step).
            float warmMix = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(650f, 1950f, localView.x));
            Color nearTint = Color.Lerp(new Color(0.69f, 0.70f, 0.85f), new Color(0.84f, 0.74f, 0.78f), warmMix * 0.72f);
            Color farTint = Color.Lerp(new Color(0.70f, 0.71f, 0.86f), new Color(0.87f, 0.75f, 0.79f), warmMix * 0.75f);
            float nearSat = Mathf.Lerp(0.70f, 0.77f, warmMix);
            float farSat = Mathf.Lerp(0.52f, 0.60f, warmMix);
            float nearBright = Mathf.Lerp(0.99f, 1.02f, warmMix);
            float farBright = Mathf.Lerp(1.01f, 1.04f, warmMix);
            for (int i = 0; i < nearPanoramaMaterials.Count; i++)
            {
                nearPanoramaMaterials[i].SetColor("_FogTint", nearTint);
                nearPanoramaMaterials[i].SetFloat("_Saturation", nearSat);
                nearPanoramaMaterials[i].SetFloat("_Brightness", nearBright);
            }
            for (int i = 0; i < farPanoramaMaterials.Count; i++)
            {
                farPanoramaMaterials[i].SetColor("_FogTint", farTint);
                farPanoramaMaterials[i].SetFloat("_Saturation", farSat);
                farPanoramaMaterials[i].SetFloat("_Brightness", farBright);
            }
            for (int i = 0; i < routeBackdrops.Count; i++)
            {
                var e = routeBackdrops[i];
                var p = e.Transform.localPosition;
                float camRelX = e.OffsetX - (localView.x - e.AnchorX) * e.TravelX;
                float camRelY = e.BaseY - (localView.y - e.RefY) * e.TravelY;
                if (e.IsPanoramaTile)
                {
                    p.x = camRelX;
                    p.y = camRelY;
                }
                else
                {
                    p.x = localView.x + camRelX;
                    p.y = localView.y + camRelY;
                }
                e.Transform.localPosition = p;
                float centerFromCam = camRelX + e.CenterOffsetX;
                bool visible = Mathf.Abs(centerFromCam) <= e.HalfWidth + VisibilityMargin;
                if (e.Transform.gameObject.activeSelf != visible) e.Transform.gameObject.SetActive(visible);
            }
            if (easterEggs[0] && catKingLandmark)
            {
                // Keep the Stone Cat King review anchor registered to the statue battlement.
                var k = catKingLandmark.localPosition;
                easterEggs[0].localPosition = new Vector3(k.x + 2.6f, k.y + 6.9f, 12f);
            }
            UpdateFish(waterCaptureTime >= 0 ? waterCaptureTime : fishClock);
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                float width = LayerWidth(i);
                float center = TileCenter(localView.x, TravelFactors[i], width);
                layers[i].localPosition = new Vector3(Offset(localView.x, TravelFactors[i]) + center, localView.y, 0);
                int tileIndex = Mathf.RoundToInt(center / width);
                for (int j = 0; j < 3; j++)
                {
                    var panel = layers[i].GetChild(j);
                    var scale = panel.localScale;
                    scale.x = ((tileIndex + j - 1) & 1) == 0 ? width : -width;
                    panel.localScale = scale;
                }
            }
        }
        PositionForegroundWater(localView.x);
    }

    void PositionForegroundWater(float cameraX)
    {
        float center = TileCenter(cameraX, 1, 16);
        riverFront.localPosition = new Vector3(center, 0, 0);
        int tileIndex = Mathf.RoundToInt(center / 16);
        for (int tile = 0; tile < 3; tile++)
        {
            var scale = riverFront.GetChild(tile).localScale;
            scale.x = ((tileIndex + tile - 1) & 1) == 0 ? 16 : -16;
            riverFront.GetChild(tile).localScale = scale;
        }
    }

    public void SetWaterTime(float seconds)
    {
        waterCaptureTime = seconds;
        UpdateFish(seconds >= 0 ? seconds : fishClock);
        ApplyAnimationTime();
    }

    void ApplyAnimationTime()
    {
        float seconds = waterCaptureTime >= 0 ? waterCaptureTime : fishClock;
        riverFrontMaterial.SetFloat("_WaterTime", seconds);
        riverFrontMaterial.SetFloat("_UseCaptureTime", 1);
        if (landmarkMaterial) landmarkMaterial.SetFloat("_SceneryTime", seconds);
        // Route landmarks own their materials; the mill wheel and willow sway follow the pausable clock.
        foreach (var material in ownedMaterials) if (material) material.SetFloat("_SceneryTime", seconds);
    }

    public void ApplyViewport(int width, int height)
    {
        View.rect = MenuLayout.Letterbox16By9(width, height);
        View.aspect = 16f / 9f;
    }

    void FixedUpdate()
    {
        if (!Cat || Cat.Paused) return;
        fishClock += Time.fixedDeltaTime;
        if (RouteLandmarks)
        {
            if (waterCaptureTime < 0) UpdateFish(fishClock);
        }

    }

    void LateUpdate()
    {
        if (!View) return;
        ApplyViewport(Screen.width, Screen.height);
        ApplyView(View.transform.position.x, View.transform.position.y);
        ApplyAnimationTime();
    }

    void OnDestroy()
    {
        foreach (var material in materials) Release(material);
        foreach (var material in ownedMaterials) Release(material);
        foreach (var mesh in terrainMeshes) Release(mesh);
        Release(quadMesh);
        Release(finishMotesMesh); Release(finishMotesMaterial);
        Release(terrainMaterial); Release(cornerMaterial); Release(riverFrontMaterial); Release(landmarkMaterial); Release(finaleMaterial);
    }

    static void Release(Object owned)
    {
        if (!owned) return;
        if (Application.isPlaying) Destroy(owned);
        else DestroyImmediate(owned); // Edit-mode previews have no deferred destruction loop.
    }
}
