using UnityEditor;
using UnityEngine;

// Curiosity artwork in Resources/Curiosities imports as one bilinear sprite without mipmaps, so a new
// curiosity only needs its PNG. Applied on the first import; later Inspector changes are kept.
sealed class CuriosityArtworkImport : AssetPostprocessor
{
    const string Folder = "Assets/Game/Resources/Curiosities/";

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Folder) || !assetImporter.importSettingsMissing) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}
