using UnityEditor;
using UnityEngine;
using System.Linq;

public static class CaveTerrainImport
{
    public static readonly string[] MaskNames = { "cave-coverage-v1" };
    public static void Prepare()
    {
        PrepareKit();
        foreach (var pair in new[] { new[] { "cave-rock-material", "LegendOfCat/CaveRock" } })
        {
            string path = "Assets/Game/Resources/GoldenRiver/Descent/" + pair[0] + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path)) continue;
            var shader = Shader.Find(pair[1]); if (!shader) throw new System.InvalidOperationException("Missing cave terrain shader: " + pair[1]);
            AssetDatabase.CreateAsset(new Material(shader), path);
        }
        BakeMasks(); AssetDatabase.SaveAssets();
    }
    // The coverage mask is baked explicitly (here, from Prepare and from the cave preview build), not
    // on every Play: CaveMaskBakingTests fails while the saved mask differs from the current contours.
    // The file and its import settings are only rewritten when its pixels actually change.
    [MenuItem("LegendOfCat/Scenery/Bake cave coverage mask")]
    public static void BakeMasks()
    {
        const string folder = "Assets/Game/Resources/GoldenRiver/Descent/";
        foreach (var name in MaskNames)
        {
            var texture = CaveRoute.CreateMask(true);
            string path = folder + name + ".png";
            bool changed;
            try { var bytes = texture.EncodeToPNG(); changed = !System.IO.File.Exists(path) || !System.IO.File.ReadAllBytes(path).SequenceEqual(bytes); if (changed) System.IO.File.WriteAllBytes(path, bytes); }
            finally { Object.DestroyImmediate(texture); }
            if (changed) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (!changed && HasMaskSettings(importer)) continue;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = false; importer.alphaIsTransparency = false; importer.mipmapEnabled = false; importer.isReadable = false;
            importer.npotScale = TextureImporterNPOTScale.None; importer.wrapMode = TextureWrapMode.Clamp; importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = MaskSize; importer.textureCompression = TextureImporterCompression.Uncompressed;
            var platform = importer.GetPlatformTextureSettings("Standalone"); platform.overridden = true; platform.maxTextureSize = MaskSize;
            platform.format = TextureImporterFormat.RGBA32; importer.SetPlatformTextureSettings(platform); importer.userData = ""; importer.SaveAndReimport();
        }
    }
    const int MaskSize = 4096;
    // Every import setting the mask needs: exact, linear, uncompressed data at full size.
    public static bool HasMaskSettings(TextureImporter importer)
    {
        var platform = importer.GetPlatformTextureSettings("Standalone");
        return importer.textureType == TextureImporterType.Default && !importer.sRGBTexture && !importer.alphaIsTransparency &&
            !importer.mipmapEnabled && !importer.isReadable && importer.npotScale == TextureImporterNPOTScale.None &&
            importer.wrapMode == TextureWrapMode.Clamp && importer.filterMode == FilterMode.Bilinear && importer.maxTextureSize == MaskSize &&
            importer.textureCompression == TextureImporterCompression.Uncompressed && platform.overridden &&
            platform.maxTextureSize == MaskSize && platform.format == TextureImporterFormat.RGBA32 && string.IsNullOrEmpty(importer.userData);
    }
    // The kit wraps in every direction it is sampled. Mipmaps keep the minified tiles calm
    // and cheap to sample; block compression keeps the whole kit at a few megabytes.
    public static void PrepareKit()
    {
        foreach (var name in System.Linq.Enumerable.Concat(CaveTerrainKit.Textures, CaveTerrainKit.Sprites))
        {
            string path = "Assets/Game/Resources/" + CaveTerrainKit.Folder + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!importer) throw new System.InvalidOperationException("Missing cave kit texture: " + path);
            bool stone = name == CaveTerrainKit.StoneTexture, sprite = System.Array.IndexOf(CaveTerrainKit.Sprites, name) >= 0;
            importer.textureType = TextureImporterType.Default; importer.alphaIsTransparency = !stone;
            importer.wrapModeU = sprite ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; importer.wrapModeV = stone ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None; importer.mipmapEnabled = true; importer.isReadable = false;
            importer.filterMode = FilterMode.Trilinear; importer.anisoLevel = 1;
            importer.maxTextureSize = 2048; importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var platform = importer.GetPlatformTextureSettings("Standalone"); platform.overridden = true; platform.maxTextureSize = 2048;
            platform.format = TextureImporterFormat.BC7; platform.compressionQuality = 100; importer.SetPlatformTextureSettings(platform);
            importer.mipMapsPreserveCoverage = !stone; importer.alphaTestReferenceValue = .5f;
            importer.SaveAndReimport();
        }
    }
    public static void ReportBudget()
    {
        Prepare(); long total = 0;
        foreach (var name in BuildScenery.GoldenRiverArt)
        {
            if (!name.StartsWith("Descent/", System.StringComparison.Ordinal)) continue;
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game/Resources/GoldenRiver/" + name + ".png");
            long bytes = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(texture); total += bytes;
            Debug.Log(name + " " + texture.width + "x" + texture.height + " " + texture.format + " " + bytes + " bytes");
        }
        Debug.Log("Complete active descent imported texture memory: " + total);
    }
}
