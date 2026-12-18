using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Golden River completion is saved, shown on the finish screen and in the main menu.
public class CampaignProgressMenuTests
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static object Read(object item, string property) => item.GetType().GetProperty(property, Members).GetValue(item);
    static object Field(object item, string name) => item.GetType().GetField(name, Members).GetValue(item);
    static void SetField(object item, string name, object value) => item.GetType().GetField(name, Members).SetValue(item, value);
    static object Call(object item, string method, params object[] args)
    {
        try { return item.GetType().GetMethod(method, Members).Invoke(item, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }
    static string Format(double seconds) => (string)Runtime("CampaignProgress").GetMethod("FormatSeconds").Invoke(null, new object[] { seconds });

    // Entering Play Mode reloads the test, so each Play Mode test creates its own directory afterwards.
    static string NewDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "LegendOfCat-campaign-menu-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    [TestCase(0.0, "00:00.00")]
    [TestCase(9.999, "00:09.99")]
    [TestCase(135.437, "02:15.43")]
    [TestCase(3725.5, "62:05.50")]
    public void RecordTimesMatchTheRunTimerAndShowHundredths(double seconds, string expected)
    {
        Assert.That(Format(seconds), Is.EqualTo(expected));
    }

    static Behaviour Menu(string progressPath)
    {
        var host = new GameObject("Campaign progress menu");
        var menu = (Behaviour)host.AddComponent(Runtime("StarterScreen"));
        menu.enabled = false;
        SetField(menu, "campaignProgressPath", progressPath);
        Call(menu, "LoadCampaignProgress");
        return menu;
    }

    // Drives Mika onto the real exit with physics, after the run has lasted the given time.
    static IEnumerator Finish(Behaviour course, float seconds)
    {
        var cat = (Behaviour)Read(course, "Cat");
        var run = Read(course, "Run");
        Call(run, "Advance", seconds - (float)Read(run, "ElapsedSeconds"));
        var exit = (Vector2)Runtime("MovementCourse").GetField("LevelOneGateCenter").GetValue(null);
        Call(cat, "RespawnAt", exit);
        Physics2D.SyncTransforms();
        for (int i = 0; i < 12 && !(bool)Read(course, "HasReachedExit"); i++) {
            Call(cat, "FixedUpdate"); Physics2D.Simulate(.02f); Call(course, "Update");
        }
        Assert.That(Read(course, "HasReachedExit"), Is.True, "Mika must reach the real Golden River exit.");
        yield return null;
    }

    static string[] Summary(Behaviour menu) => (string[])Call(menu, "CompletionSummary");

    [UnityTest]
    public IEnumerator CompletingGoldenRiverSavesRecordsAndShowsThemOnTheFinishScreenAndMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        string directory = NewDirectory(), path = Path.Combine(directory, "campaign-progress.json");
        var mode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var menu = Menu(path);
        try {
            Assert.That(Call(menu, "LevelSummary", "golden-river"), Is.Empty, "An unplayed level shows no progress.");
            Call(menu, "OpenLevel", "golden-river");
            var course = (Behaviour)Field(menu, "course");
            yield return null;

            // First completion with one checkpoint retry: an overall record, no clean record yet.
            Call(course, "RetryCheckpoint");
            yield return Finish(course, 150);
            Assert.That(File.Exists(path), Is.True, "Completion writes the campaign save.");
            var summary = Summary(menu);
            Assert.That(summary[0], Does.Match(@"^Time 02:3\d\.\d\d, 1 fall or retry$"));
            Assert.That(summary, Does.Contain("New best time!"));
            Assert.That(summary.Last(), Does.StartWith("Finish without falling"));

            // The retry key cannot reopen the finished run; the finish menu offers Play again instead.
            var completion = Read(course, "Completion");
            var input = ((Component)Read(course, "Cat")).GetComponent(Runtime("CatInput"));
            ((Action)Field(input, "RetryCheckpoint"))();
            Assert.That(Read(course, "Completion"), Is.SameAs(completion));
            Assert.That(Read(course, "HasReachedExit"), Is.True);

            // Restart, then a slower run without retries: no overall record, a new clean record.
            Call(course, "RestartRun");
            Assert.That(Summary(menu), Is.Empty, "Restart clears the finished result.");
            yield return Finish(course, 170);
            summary = Summary(menu);
            Assert.That(summary[0], Does.EndWith("no falls"));
            Assert.That(summary[1], Does.Match(@"^Best time 02:3\d\.\d\d$"));
            Assert.That(summary[2], Is.EqualTo("New best without a fall!"));

            Call(menu, "CloseCourse");
            Assert.That(Call(menu, "LevelSummary", "golden-river"),
                Does.Match(@"^Completed - best 02:3\d\.\d\d, without a fall 02:5\d\.\d\d$"));

            // A new menu after restarting the game reads the same records.
            var reopened = Menu(path);
            Assert.That(Call(reopened, "LevelSummary", "golden-river"), Is.EqualTo(Call(menu, "LevelSummary", "golden-river")));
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

    [UnityTest]
    public IEnumerator AnUnreadableSaveIsKeptAndTheFinishScreenSaysTheResultWasNotSaved()
    {
        const string corrupt = "{ not a save";
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        string directory = NewDirectory(), path = Path.Combine(directory, "campaign-progress.json");
        File.WriteAllText(path, corrupt);
        var mode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var menu = Menu(path);
        try {
            Assert.That((string)Field(menu, "warning"), Does.Contain("Campaign progress could not be loaded"),
                "The main menu explains that progress is unavailable.");
            Call(menu, "OpenLevel", "golden-river");
            var course = (Behaviour)Field(menu, "course");
            yield return null;
            yield return Finish(course, 120);
            var summary = Summary(menu);
            Assert.That(summary.Length, Is.EqualTo(2));
            Assert.That(summary[1], Does.Contain("could not be loaded"));
            Assert.That(File.ReadAllText(path), Is.EqualTo(corrupt), "The original save is never replaced.");
            Assert.That(Directory.GetFiles(directory), Has.Length.EqualTo(1));
        } finally {
            Physics2D.simulationMode = mode;
            var course = (Behaviour)Field(menu, "course");
            if (course != null) UnityEngine.Object.Destroy(course.gameObject);
            UnityEngine.Object.Destroy(menu.gameObject);
            Directory.Delete(directory, true);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator WithoutAStartedMenuNothingIsSaved()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        string directory = NewDirectory(), path = Path.Combine(directory, "campaign-progress.json");
        var mode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var menu = Menu(null);
        try {
            Call(menu, "OpenLevel", "golden-river");
            var course = (Behaviour)Field(menu, "course");
            yield return null;
            yield return Finish(course, 100);
            Assert.That(Summary(menu), Has.Length.EqualTo(1), "The run time is shown even when no save is attached.");
            Assert.That(Directory.GetFiles(directory), Is.Empty);
        } finally {
            Physics2D.simulationMode = mode;
            var course = (Behaviour)Field(menu, "course");
            if (course != null) UnityEngine.Object.Destroy(course.gameObject);
            UnityEngine.Object.Destroy(menu.gameObject);
            Directory.Delete(directory, true);
        }
        yield return new ExitPlayMode();
    }
}
