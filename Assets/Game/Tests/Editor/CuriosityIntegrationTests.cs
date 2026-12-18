using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Golden River curiosities in play: pickup, retry, restart, saved completion and the collection.
public sealed class CuriosityIntegrationTests
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    static Type RuntimeType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    static object Read(object item, string property) => item.GetType().GetProperty(property, Members).GetValue(item);
    static object Field(object item, string name) => item.GetType().GetField(name, Members).GetValue(item);
    static void SetField(object item, string name, object value) => item.GetType().GetField(name, Members).SetValue(item, value);
    static object Call(object item, string method, params object[] args)
    {
        try { return item.GetType().GetMethod(method, Members).Invoke(item, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    static Behaviour Menu(string path)
    {
        var host = new GameObject("Curiosity menu");
        var menu = (Behaviour)host.AddComponent(RuntimeType("StarterScreen"));
        menu.enabled = false;
        SetField(menu, "campaignProgressPath", path);
        Call(menu, "LoadCampaignProgress");
        return menu;
    }

    static Behaviour Open(Behaviour menu)
    {
        Call(menu, "OpenLevel", "golden-river");
        return (Behaviour)Field(menu, "course");
    }

    static object Pickup(Behaviour course) => ((IEnumerable)Read(course, "CuriosityPickups")).Cast<object>().Single();
    static string State(Behaviour course) => Read(Pickup(course), "State").ToString();
    static string[] Pending(Behaviour course) => (string[])Read(Read(course, "Curiosities"), "Pending");

    static void Touch(Behaviour course)
    {
        var position = (Vector2)Read(Read(Pickup(course), "Definition"), "Position");
        Call(Read(course, "Cat"), "RespawnAt", (Vector2)course.transform.TransformPoint(position));
        Physics2D.SyncTransforms();
        Call(course, "Update");
    }

    [UnityTest]
    public IEnumerator CuriositiesStayPendingThroughTheRunAndAreKeptOnlyByASavedCompletion()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        string directory = Path.Combine(Path.GetTempPath(), "LegendOfCat-curiosities-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "campaign-progress.json");
        var mode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var menu = Menu(path);
        try {
            Assert.That(Call(menu, "CollectedCuriosities"), Is.EqualTo(0));
            var course = Open(menu);
            yield return null;
            var run = Read(course, "Run");
            var spawns = (Vector2[])course.GetType().GetField("LevelOneCheckpointSpawns").GetValue(null);
            Assert.That(State(course), Is.EqualTo("Available"));

            // Found after the active checkpoint: a retry offers it again.
            Touch(course);
            Assert.That(Pending(course), Is.EqualTo(new[] { "river-shell" }));
            Assert.That(State(course), Is.EqualTo("FoundThisRun"));
            Assert.That((string)Field(menu, "curiosityNotice"), Does.Contain("Finish the level to keep it"));
            Call(course, "RetryCheckpoint");
            Assert.That(Pending(course), Is.Empty);
            Assert.That(State(course), Is.EqualTo("Available"));

            // Found before the active checkpoint was reached: kept through a retry, cleared by a restart.
            Touch(course);
            Assert.That(Call(run, "TryActivateCheckpoint", 1, spawns[0], true), Is.True);
            Call(course, "RetryCheckpoint");
            Assert.That(Pending(course), Is.EqualTo(new[] { "river-shell" }));
            Assert.That(State(course), Is.EqualTo("FoundThisRun"));
            Call(course, "RestartRun");
            Assert.That(Pending(course), Is.Empty);
            Assert.That(State(course), Is.EqualTo("Available"));
            Assert.That(File.Exists(path), Is.False, "Finding a curiosity never writes the save by itself.");

            // A saved completion makes the find permanent.
            Touch(course);
            Call(run, "Advance", 120f);
            var cat = (Behaviour)Read(course, "Cat");
            Call(cat, "RespawnAt", (Vector2)course.GetType().GetField("LevelOneGateCenter").GetValue(null));
            Physics2D.SyncTransforms();
            for (int i = 0; i < 12 && !(bool)Read(course, "HasReachedExit"); i++) {
                Call(cat, "FixedUpdate"); Physics2D.Simulate(.02f); Call(course, "Update");
            }
            Assert.That(Read(course, "HasReachedExit"), Is.True, "Mika must reach the real Golden River exit.");
            Assert.That(File.ReadAllText(path), Does.Contain("river-shell"));
            Assert.That((string[])Call(menu, "CompletionSummary"), Does.Contain("New curiosity: River shell!"));
            Assert.That(State(course), Is.EqualTo("Saved"));
            Assert.That(Call(menu, "CollectedCuriosities"), Is.EqualTo(1));
            Assert.That((string)Call(menu, "CuriositiesButtonLabel"), Does.EndWith(" - New"));
            StringAssert.Contains("\"foundAt\"", File.ReadAllText(path));

            // Opening the collection marks the find as seen; the marker stays only while the page is open.
            Call(menu, "OpenCuriosities");
            Assert.That(Field(menu, "page"), Is.EqualTo("curiosities"));
            Assert.That((string)Call(menu, "CuriositiesButtonLabel"), Does.Not.Contain("New"));
            StringAssert.Contains("\"seen\": true", File.ReadAllText(path));

            // A new session shows the saved curiosity and never awards it again.
            Call(menu, "CloseCourse");
            yield return null;
            var reopened = Menu(path);
            var again = Open(reopened);
            yield return null;
            Assert.That(State(again), Is.EqualTo("Saved"));
            Touch(again);
            Assert.That(Pending(again), Is.Empty);
            Call(reopened, "CloseCourse");
            UnityEngine.Object.Destroy(reopened.gameObject);
        } finally {
            Physics2D.simulationMode = mode;
            var course = (Behaviour)Field(menu, "course");
            if (course != null) UnityEngine.Object.Destroy(course.gameObject);
            UnityEngine.Object.Destroy(menu.gameObject);
            Directory.Delete(directory, true);
        }
        yield return new ExitPlayMode();
    }

    [Test]
    public void EveryCatalogCuriosityHasAValidUniqueIdAndAHint()
    {
        var catalog = RuntimeType("CuriosityCatalog");
        var levels = ((IEnumerable)catalog.GetField("Levels").GetValue(null)).Cast<object>().ToList();
        Assert.That(levels, Is.Not.Empty);
        var ids = new System.Collections.Generic.List<string>();
        foreach (var level in levels)
            foreach (var curiosity in ((IEnumerable)Read(level, "Curiosities")).Cast<object>()) {
                string id = (string)Read(curiosity, "Id");
                Assert.That(RuntimeType("CampaignProgress").GetMethod("IsValidCuriosityId").Invoke(null, new object[] { id }), Is.True, id);
                Assert.That((string)Read(curiosity, "Hint"), Is.Not.Empty, id);
                ids.Add((string)Read(level, "Id") + "/" + id);
            }
        Assert.That(ids, Is.Unique);
    }

    // Every curiosity ships its own artwork, imported as a single bilinear sprite without mipmaps,
    // and the level and the collection page show that texture instead of the placeholder.
    [Test]
    public void EveryCatalogCuriosityHasImportedArtwork()
    {
        var catalog = RuntimeType("CuriosityCatalog");
        var pickup = RuntimeType("CuriosityPickup");
        foreach (var level in ((IEnumerable)catalog.GetField("Levels").GetValue(null)).Cast<object>())
            foreach (var curiosity in ((IEnumerable)Read(level, "Curiosities")).Cast<object>()) {
                string id = (string)Read(curiosity, "Id");
                var importer = UnityEditor.AssetImporter.GetAtPath("Assets/Game/Resources/Curiosities/" + id + ".png") as UnityEditor.TextureImporter;
                Assert.That(importer, Is.Not.Null, id + " has no artwork.");
                Assert.That(importer.textureType, Is.EqualTo(UnityEditor.TextureImporterType.Sprite), id);
                Assert.That(importer.spriteImportMode, Is.EqualTo(UnityEditor.SpriteImportMode.Single), id);
                Assert.That(importer.alphaIsTransparency, Is.True, id);
                Assert.That(importer.mipmapEnabled, Is.False, id);
                Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Bilinear), id);
                var texture = Resources.Load<Texture2D>("Curiosities/" + id);
                Assert.That(texture.width, Is.EqualTo(256), id);
                Assert.That(texture.height, Is.EqualTo(256), id);
                var shown = (Texture2D)pickup.GetMethod("TextureFor").Invoke(null, new object[] { id });
                Assert.That(shown, Is.SameAs(texture), id);
            }
    }

    [Test]
    public void ACuriosityWithoutArtworkShowsThePlaceholder()
    {
        var pickup = RuntimeType("CuriosityPickup");
        var shown = (Sprite)pickup.GetMethod("SpriteFor").Invoke(null, new object[] { "no-such-curiosity" });
        Assert.That(shown, Is.SameAs(pickup.GetProperty("PlaceholderSprite").GetValue(null)));
    }
}
