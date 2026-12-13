using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class MikaAssetTests
{
    [Test]
    public void ProductionCharacterHasNoRejectedAssetDependenciesOrMissingScripts()
    {
        const string prefabPath = "Assets/Game/Resources/MikaOriginal.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        Assert.That(prefab, Is.Not.Null);
        foreach (var child in prefab.GetComponentsInChildren<Transform>(true))
            Assert.That(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject), Is.Zero);
        var dependencies = AssetDatabase.GetDependencies(prefabPath, true);
        Assert.That(dependencies.Any(p => p.Contains("rig-part") || p.Contains("mika-rig")
            || p.Contains("movement-smooth") || p.Contains("movement-refined") || p.Contains("candidate-frame-")), Is.False);
        Assert.That(AssetDatabase.FindAssets("MikaGait t:MonoScript"), Is.Empty);
        Assert.That(AssetDatabase.FindAssets("MikaRigPresentation t:MonoScript"), Is.Empty);
    }
}
