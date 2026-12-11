using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Production packed-art validation and authoring imports; historical captures live in docs.
public static class BuildScenery
{
    const string ResourcesDirectory = "Assets/Game/Resources/BackgroundStudy/";
    static readonly string[] ActiveLayers = {
        "painted-atlas", "foreground-river", "recessed-valley-v4", "foreground-corners",
        "painted-pillar-v2", "painted-bank-v2", "painted-shore-v2", "painted-shelf-v3", "distant-canopy-v3"
    };

    public static void ValidatePackedArt(BuildReport report)
    {
        var paths = new System.Collections.Generic.HashSet<string>(report.packedAssets.SelectMany(p => p.contents)
            .Select(p => p.sourceAssetPath));
        if (paths.Count == 0)
            throw new BuildFailedException("Packed-art auditing requires a complete clean build report.");
        if (paths.Any(p => p.StartsWith("Assets/Game/Art/BackgroundStudyArchive/", System.StringComparison.Ordinal)
            || p.StartsWith("Assets/Game/Art/GoldenRiverArchive/", System.StringComparison.Ordinal)))
            throw new BuildFailedException("Historical background artwork must not be packed into the player.");
        foreach (string name in ActiveLayers)
            if (!paths.Contains(ResourcesDirectory + name + ".png"))
                throw new BuildFailedException("Missing selected scenery in player build: " + name);
        foreach (string name in GoldenRiverArt)
            if (!paths.Contains("Assets/Game/Resources/GoldenRiver/" + name + ".png"))
                throw new BuildFailedException("Missing Golden River route art: " + name);
        foreach (string name in new[] { "background-material", "terrain-material", "water-material" })
            if (!paths.Contains(ResourcesDirectory + name + ".mat"))
                throw new BuildFailedException("Missing scenery shader-reference material: " + name);
        Debug.Log("Packed scenery verified: " + (ActiveLayers.Length + GoldenRiverArt.Length) + " active paintings and three shader-reference materials; historical art excluded.");
    }

    public static readonly string[] GoldenRiverArt = {
        "finale-rubble-v1", "finale-gate-v1", "finale-guide-v1", "finale-vertical-guide-v1", "finale-wall-v1", "finale-pier-v1", "finale-garden-v1",
        "checkpoint-states-v1", "checkpoint-tree-v1", "checkpoint-arch-v1",
        "bank-tall-ascent-v1", "shelf-ascent-masonry-v1", "shelf-root", "shelf-masonry",
        "bank-narrow-v3", "bank-medium-v3", "bank-wide-v3",
        "shelf-root-compact-v3", "shelf-masonry-compact-v3",
        "egg-watching-fish", "egg-no-cats-sign", "river-water-v2", "river-rock-groups-v1", "river-rock-groups-v2", "river-rock-groups-v3",
        "Scenery/bg-sky-seamless-v1",
        "Scenery/bg-near-valley-00", "Scenery/bg-near-valley-01", "Scenery/bg-near-valley-02",
        "Scenery/bg-near-valley-03", "Scenery/bg-near-valley-04", "Scenery/bg-near-valley-05",
        "Scenery/bg-near-valley-06", "Scenery/bg-near-valley-07", "Scenery/bg-near-valley-08",
        "Scenery/bg-far-ridges-00", "Scenery/bg-far-ridges-01", "Scenery/bg-far-ridges-02",
        "Scenery/bg-far-ridges-03", "Scenery/bg-far-ridges-04", "Scenery/bg-far-ridges-05",
        "Scenery/bg-landmark-watermill-v1", "Scenery/bg-landmark-aqueduct-v1", "Scenery/bg-landmark-cat-king-v1",
        "Scenery/bg-landmark-willow-v1", "Scenery/bg-landmark-abbey-west-v1", "Scenery/bg-landmark-abbey-east-v1",
        "Scenery/bg-landmark-fortress-v1", "Scenery/bg-landmark-citadel-west-v1", "Scenery/bg-landmark-citadel-east-v1",
        "Scenery/bg-landmark-roof-gardens-v1", "Scenery/bg-landmark-courtyard-v1", "Scenery/bg-landmark-crown-keep-v1",
        "Scenery/bg-landmark-watchtower-v1"
    };

    [MenuItem("LegendOfCat/Scenery/Import Golden River variety art")]
    public static void ImportGoldenRiverArt()
    {
        const string checkpointMaterial = "Assets/Game/Resources/GoldenRiver/checkpoint-material.mat";
        if (!AssetDatabase.LoadAssetAtPath<Material>(checkpointMaterial))
            AssetDatabase.CreateAsset(new Material(Shader.Find("LegendOfCat/Checkpoint")), checkpointMaterial);
        ArchiveLandmarkCutouts();
        const string repeatingStones = "Assets/Game/Resources/GoldenRiver/river-stones-slab-v1.png";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(repeatingStones)) {
            string error = AssetDatabase.MoveAsset(repeatingStones, "Assets/Game/Art/GoldenRiverArchive/river-stones-slab-v1.png");
            if (!string.IsNullOrEmpty(error)) throw new System.InvalidOperationException(error);
        }
        const string rejectedKing = "Assets/Game/Resources/GoldenRiver/egg-cat-king.png";
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(rejectedKing)) {
            string error = AssetDatabase.MoveAsset(rejectedKing, "Assets/Game/Art/GoldenRiverArchive/egg-cat-king.png");
            if (!string.IsNullOrEmpty(error)) throw new System.InvalidOperationException(error);
        }
        foreach (string name in GoldenRiverArt) {
            var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Game/Resources/GoldenRiver/" + name + ".png");
            bool isUnifiedScenery = name.StartsWith("Scenery/", System.StringComparison.Ordinal);
            bool isSky = name == "Scenery/bg-sky-seamless-v1";
            importer.textureCompression = isUnifiedScenery ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.isReadable = false;
            importer.alphaIsTransparency = !isSky;
            importer.wrapMode = isSky ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = isUnifiedScenery || name == "checkpoint-states-v1" ? 4096 : 2048;
            importer.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
    }

    static void ArchiveLandmarkCutouts()
    {
        const string archive = "Assets/Game/Art/GoldenRiverArchive";
        foreach (string name in new[] { "waterwheel", "viaduct", "willow" }) {
            string source = "Assets/Game/Resources/GoldenRiver/landmark-" + name + ".png";
            if (!AssetDatabase.LoadAssetAtPath<Texture2D>(source)) continue;
            if (!AssetDatabase.IsValidFolder(archive)) AssetDatabase.CreateFolder("Assets/Game/Art", "GoldenRiverArchive");
            // Unity moves the asset and its GUID-bearing metadata together.
            string error = AssetDatabase.MoveAsset(source, archive + "/landmark-" + name + ".png");
            if (!string.IsNullOrEmpty(error)) throw new System.InvalidOperationException(error);
        }
    }

    // Resources materials retain shader references in player builds; Shader.Find alone does not.
    [MenuItem("LegendOfCat/Scenery/Prepare runtime materials")]
    public static void PrepareRuntimeMaterials()
    {
        foreach (var pair in new[] {
            new[] { "background-material", "LegendOfCat/BackgroundStudy" },
            new[] { "terrain-material", "LegendOfCat/StudyTerrain" },
            new[] { "water-material", "LegendOfCat/StudyWater" }
        }) {
            string path = ResourcesDirectory + pair[0] + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path)) continue;
            var shader = Shader.Find(pair[1]);
            if (!shader) throw new System.InvalidOperationException("Missing scenery shader: " + pair[1]);
            AssetDatabase.CreateAsset(new Material(shader), path);
        }
        AssetDatabase.SaveAssets();
    }

    [MenuItem("LegendOfCat/Scenery/Import painted layers")]
    public static void ImportLayers()
    {
        foreach (string name in ActiveLayers) {
            var importer = (TextureImporter)AssetImporter.GetAtPath($"Assets/Game/Resources/BackgroundStudy/{name}.png");
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // Retain crisp alpha-cutout grass/ivy in the fixed orthographic course.
            // Mips need a separate coverage/minification review, not a global toggle.
            importer.mipmapEnabled = false;
            importer.isReadable = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp; importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
    }
}
