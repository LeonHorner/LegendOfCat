using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class CaveMaskBakingTests
{
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);

    [Test]
    public void PreparedMasksPreserveEveryGeneratedCoveragePixel()
    {
        {
            const string name = "cave-coverage-v1";
            string path = "Assets/Game/Resources/GoldenRiver/Descent/" + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            Assert.That(importer, Is.Not.Null, "Missing prepared mask: " + name);
            Assert.That(importer.sRGBTexture, Is.False, "Coverage is linear data.");
            var settings = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("CaveTerrainImport")).First(t => t != null).GetMethod("HasMaskSettings");
            Assert.That((bool)settings.Invoke(null, new object[] { importer }), Is.True, "Coverage is imported as exact, uncompressed, full-size data.");
            var actual = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            Texture2D expected = null;
            try
            {
                actual.LoadImage(File.ReadAllBytes(path));
                expected = (Texture2D)Runtime("CaveRoute").GetMethod("CreateMask").Invoke(null, new object[] { true });
                Assert.That(actual.width, Is.EqualTo(expected.width)); Assert.That(actual.height, Is.EqualTo(expected.height));
                var saved = actual.GetPixels32(); var generated = expected.GetPixels32();
                for (int pixel = 0; pixel < saved.Length; pixel++)
                    if (!saved[pixel].Equals(generated[pixel]))
                        Assert.Fail("Prepared mask differs from current world contours: " + name + " pixel " + pixel + ". Bake it with LegendOfCat > Scenery > Bake cave coverage mask.");
            }
            finally { UnityEngine.Object.DestroyImmediate(actual); if (expected) UnityEngine.Object.DestroyImmediate(expected); }
        }
    }
}
