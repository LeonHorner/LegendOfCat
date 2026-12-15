using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Hidden developer mode: unlocking, the run boundary, jump placement and no saved progress.
public sealed class DeveloperModeTests
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    static Type RuntimeType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    static Type Mode => RuntimeType("DeveloperMode");
    static object Static(string name, params object[] args)
    {
        try { return Mode.GetMethod(name, Members).Invoke(null, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }
    static bool ModeFlag(string name) => (bool)Mode.GetProperty(name).GetValue(null);
    static object Option(string name) => Enum.Parse(RuntimeType("DeveloperMode+Option"), name);
    static object Read(object item, string property) => item.GetType().GetProperty(property, Members).GetValue(item);
    static object Field(object item, string name) => item.GetType().GetField(name, Members).GetValue(item);
    static void SetField(object item, string name, object value) => item.GetType().GetField(name, Members).SetValue(item, value);
    static object Call(object item, string method, params object[] args)
    {
        try { return item.GetType().GetMethod(method, Members).Invoke(item, args); }
        catch (TargetInvocationException error) { throw error.InnerException; }
    }

    [TearDown]
    public void ResetSession() => Static("StartSession", false);

    [Test]
    public void TheSettingStaysHiddenUntilFiveVersionClicksUnlockIt()
    {
        Static("StartSession", false);
        for (int click = 1; click < 5; click++) {
            Assert.That(Static("RegisterVersionClick"), Is.False);
            Assert.That(ModeFlag("Unlocked"), Is.False, "click " + click);
        }
        Assert.That(Static("RegisterVersionClick"), Is.True, "The fifth click unlocks the setting.");
        Assert.That(ModeFlag("Unlocked"), Is.True);
        Assert.That(ModeFlag("Enabled"), Is.False, "Unlocking only reveals the setting; the mode stays off.");
        Assert.That(Static("TrySetEnabled", true, false), Is.True);
        Static("StartSession", false);
        Assert.That(ModeFlag("Unlocked"), Is.False, "A new game session starts locked again.");
        Assert.That(ModeFlag("Enabled"), Is.False);
    }

    [Test]
    public void TheModeCannotBeEnabledWhileLockedOrTurnedOffDuringARun()
    {
        Static("StartSession", false);
        Assert.That(Static("TrySetEnabled", true, false), Is.False, "A locked mode cannot be turned on.");
        Static("StartSession", true);
        Assert.That(Static("TrySetEnabled", true, true), Is.True, "A run can be switched to developer mode.");
        Assert.That(Static("TrySetEnabled", false, true), Is.False, "It can never be turned off during a run.");
        Assert.That(ModeFlag("Enabled"), Is.True);
        Assert.That(Static("TrySetEnabled", false, false), Is.True, "Outside runs it switches freely.");
    }

    [Test]
    public void OptionsChangeOnlyWhileTheModeIsOnAndResetWithIt()
    {
        Static("StartSession", true);
        Assert.That(Static("Toggle", Option("Fly")), Is.False);
        Assert.That(ModeFlag("Fly"), Is.False);
        Assert.That(ModeFlag("FlyCollision"), Is.True, "Fly collision defaults to on.");
        Static("TrySetEnabled", true, false);
        Assert.That(Static("Summary"), Is.EqualTo("DEV"));
        Static("Toggle", Option("Invulnerable"));
        Static("Toggle", Option("Fly"));
        Assert.That(Static("Summary"), Is.EqualTo("DEV · invulnerable · fly"));
        Static("Toggle", Option("FlyCollision"));
        Assert.That(Static("Summary"), Does.Contain("fly without collision"));
        foreach (var option in (Array)Mode.GetField("Options").GetValue(null)) {
            Assert.That(Static("Explanation", option), Is.Not.Empty, option.ToString());
            Assert.That(Static("Shortcut", option), Does.Match("^F[2-7]$"), option.ToString());
        }
        Static("TrySetEnabled", false, false);
        Assert.That(ModeFlag("Invulnerable") || ModeFlag("Fly"), Is.False, "Turning the mode off resets its options.");
        Assert.That(ModeFlag("FlyCollision"), Is.True);
    }

    [Test]
    public void JumpPointsIncludeEveryCheckpointAndFollowTheRouteWithinAreaGroups()
    {
        var checkpoints = new List<Vector2> { new Vector2(10, 0), new Vector2(30, 5) };
        var named = RuntimeType("JumpPointCatalog+Named");
        var places = Array.CreateInstance(named, 4);
        places.SetValue(Activator.CreateInstance(named, "Cave mouth", "Cave", new Vector2(15, -2)), 0);
        places.SetValue(Activator.CreateInstance(named, "Lift", "Main route", new Vector2(20, 1)), 1);
        places.SetValue(Activator.CreateInstance(named, "Start", "Main route", new Vector2(-3, 0)), 2);
        places.SetValue(Activator.CreateInstance(named, "Gate", "Main route", new Vector2(40, 6)), 3);
        var build = RuntimeType("JumpPointCatalog").GetMethod("Build");
        var points = ((IEnumerable)build.Invoke(null, new object[] { checkpoints, places, "Main route" })).Cast<object>().ToList();
        Assert.That(points.Select(p => (string)Read(p, "Name")),
            Is.EqualTo(new[] { "Start", "Checkpoint 1", "Lift", "Checkpoint 2", "Gate", "Cave mouth" }));
        Assert.That(points.Select(p => (int)Read(p, "Checkpoint")), Is.EqualTo(new[] { 0, 1, 1, 2, 2, 1 }),
            "Each point counts the checkpoints Mika passes on foot before it.");
        Assert.That(points.Select(p => (string)Read(p, "Group")).Distinct(), Is.EqualTo(new[] { "Main route", "Cave" }));
    }

    [TestCase("512.5", 512.5f)]
    [TestCase(" 12,25 ", 12.25f)]
    [TestCase("-3", -3f)]
    public void TypedCoordinatesAcceptDotOrComma(string text, float expected)
    {
        var parse = RuntimeType("StarterScreen").GetMethod("TryParseCoordinate", Members);
        var args = new object[] { text, 0f };
        Assert.That(parse.Invoke(null, args), Is.True);
        Assert.That((float)args[1], Is.EqualTo(expected).Within(1e-4f));
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("NaN")]
    public void InvalidTypedCoordinatesAreRejected(string text)
    {
        var parse = RuntimeType("StarterScreen").GetMethod("TryParseCoordinate", Members);
        Assert.That(parse.Invoke(null, new object[] { text, 0f }), Is.False);
    }

    [Test]
    public void RunJumpsKeepTimeAndRetriesAndSetTheRetrySpawn()
    {
        var run = Activator.CreateInstance(RuntimeType("RunLifecycle"), new Vector2(-3, 0));
        Call(run, "Advance", 12f);
        Call(run, "Retry");
        Call(run, "JumpTo", 2, new Vector2(30, 5));
        Assert.That(Read(run, "Checkpoint"), Is.EqualTo(2));
        Assert.That(Read(run, "ElapsedSeconds"), Is.EqualTo(12f), "The timer keeps running across jumps.");
        Assert.That(Read(run, "Retries"), Is.EqualTo(1));
        Assert.That(Call(run, "Retry"), Is.EqualTo(new Vector2(30, 5)));
        Call(run, "JumpTo", 0, new Vector2(99, 99));
        Assert.That(Read(run, "Checkpoint"), Is.EqualTo(0), "Backward jumps reset later checkpoints.");
        Assert.That(Call(run, "Retry"), Is.EqualTo(new Vector2(-3, 0)), "Before checkpoint 1, retry returns to the start.");
    }

    [UnityTest]
    public IEnumerator GoldenRiverJumpsLeaveCheckpointsAsIfMikaArrivedOnFoot()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        var host = new GameObject("Developer jump test");
        var menu = (Behaviour)host.AddComponent(RuntimeType("StarterScreen"));
        menu.enabled = false;
        try {
            Call(menu, "OpenLevel", "golden-river");
            var course = (Behaviour)Field(menu, "course");
            yield return null;
            var run = Read(course, "Run");
            var progress = Read(course, "Progress");
            var spawns = (Vector2[])course.GetType().GetField("LevelOneCheckpointSpawns").GetValue(null);
            var points = ((IEnumerable)Read(course, "JumpPoints")).Cast<object>().ToList();
            object Point(string name) => points.Single(p => (string)Read(p, "Name") == name);
            string State(int sequence) => Call(progress, "GetCheckpointState", sequence, (int)Read(run, "Checkpoint")).ToString();
            Vector2 Local() => course.transform.InverseTransformPoint(((Component)Read(course, "Cat")).transform.position);

            Assert.That(points.Count(p => ((string)Read(p, "Name")).StartsWith("Checkpoint ")), Is.EqualTo(spawns.Length),
                "Every checkpoint is a jump point without menu changes.");
            Assert.That((string)Read(points[0], "Name"), Is.EqualTo("Start"));

            Call(run, "Advance", 20f);
            // The first frame already advanced the timer; jumps must not change it.
            float elapsed = (float)Read(run, "ElapsedSeconds");
            var gate = Point("Finale gate approach");
            Call(course, "JumpTo", gate);
            Assert.That(Vector2.Distance(Local(), (Vector2)Read(gate, "Position")), Is.LessThan(.01f));
            Assert.That(Read(run, "Checkpoint"), Is.EqualTo(2));
            Assert.That(State(1), Is.EqualTo("Reached"));
            Assert.That(State(2), Is.EqualTo("Active"));
            Assert.That(Read(run, "ElapsedSeconds"), Is.EqualTo(elapsed));

            var lift = Point("Vertical lift");
            Call(course, "JumpTo", lift);
            Assert.That(Read(run, "Checkpoint"), Is.EqualTo(1), "A backward jump resets later checkpoints.");
            Assert.That(State(2), Is.EqualTo("Unreached"));
            Call(course, "RetryCheckpoint");
            Assert.That(Vector2.Distance(Local(), spawns[0]), Is.LessThan(.01f), "Retry returns to the last reached checkpoint.");

            // Typed coordinates and remembered positions use the same placement and checkpoint rules.
            var typed = new Vector2(spawns[0].x + 6, spawns[0].y + 2);
            var custom = Call(course, "PointAt", "Typed", typed);
            Assert.That(Read(custom, "Checkpoint"), Is.EqualTo(1));
            Call(course, "JumpTo", custom);
            Assert.That(Vector2.Distance(Local(), typed), Is.LessThan(.01f));
            Call(menu, "RememberCurrentPosition");
            var remembered = Field(menu, "rememberedPoint");
            Assert.That(Vector2.Distance((Vector2)Read(remembered, "Position"), typed), Is.LessThan(.01f));
            Call(course, "JumpTo", gate);
            Call(course, "JumpTo", remembered);
            Assert.That(Vector2.Distance(Local(), typed), Is.LessThan(.01f));
            Assert.That(Read(run, "Checkpoint"), Is.EqualTo(1));

            // A curiosity found after checkpoint 1 is offered again after a jump back to the start.
            Call(course, "JumpTo", lift);
            var curiosity = ((IEnumerable)Read(course, "CuriosityPickups")).Cast<object>().First();
            var curiosityAt = (Vector2)Read(Read(curiosity, "Definition"), "Position");
            Call(Read(course, "Cat"), "RespawnAt", (Vector2)course.transform.TransformPoint(curiosityAt));
            Physics2D.SyncTransforms();
            Call(course, "Update");
            Assert.That((string[])Read(Read(course, "Curiosities"), "Pending"), Is.Not.Empty);
            // The course update advanced the run timer; the jump below must not change it.
            elapsed = (float)Read(run, "ElapsedSeconds");
            Call(course, "JumpTo", Point("Start"));
            Assert.That((string[])Read(Read(course, "Curiosities"), "Pending"), Is.Empty);
            Assert.That(Read(curiosity, "State").ToString(), Is.EqualTo("Available"));
            Assert.That(Read(run, "Checkpoint"), Is.EqualTo(0));
            Assert.That(State(1), Is.EqualTo("Unreached"));
            Assert.That(Read(run, "ElapsedSeconds"), Is.EqualTo(elapsed));
        } finally {
            var course = (Behaviour)Field(menu, "course");
            if (course != null) UnityEngine.Object.Destroy(course.gameObject);
            UnityEngine.Object.Destroy(host);
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ADeveloperRunNeverSavesProgressOrBestTimes()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        string directory = Path.Combine(Path.GetTempPath(), "LegendOfCat-developer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "campaign-progress.json");
        var mode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var host = new GameObject("Developer progress test");
        var menu = (Behaviour)host.AddComponent(RuntimeType("StarterScreen"));
        menu.enabled = false;
        try {
            SetField(menu, "campaignProgressPath", path);
            Call(menu, "LoadCampaignProgress");
            // The run starts normally; developer mode is turned on in the middle of it.
            Static("StartSession", true);
            Call(menu, "OpenLevel", "golden-river");
            var course = (Behaviour)Field(menu, "course");
            yield return null;
            Assert.That(Field(menu, "developerRun"), Is.False);
            Call(menu, "EnableDeveloperModeDuringRun");
            Assert.That(ModeFlag("Enabled"), Is.True);
            Assert.That(Field(menu, "developerRun"), Is.True, "Turning the mode on makes the whole run a developer run.");
            Assert.That(Static("TrySetEnabled", false, true), Is.False, "The run keeps its mode.");

            var cat = (Behaviour)Read(course, "Cat");
            var exit = (Vector2)course.GetType().GetField("LevelOneGateCenter").GetValue(null);
            Call(cat, "RespawnAt", exit);
            Physics2D.SyncTransforms();
            for (int i = 0; i < 12 && !(bool)Read(course, "HasReachedExit"); i++) {
                Call(cat, "FixedUpdate"); Physics2D.Simulate(.02f); Call(course, "Update");
            }
            Assert.That(Read(course, "HasReachedExit"), Is.True, "Mika must reach the real Golden River exit.");
            Assert.That(File.Exists(path), Is.False, "A developer run writes no campaign save.");
            Assert.That(Call(menu, "LevelSummary", "golden-river"), Is.Empty, "No completion or best time is recorded.");
            var summary = (string[])Call(menu, "CompletionSummary");
            Assert.That(summary.Last(), Is.EqualTo("Developer mode: this result was not saved."));
        } finally {
            Physics2D.simulationMode = mode;
            var course = (Behaviour)Field(menu, "course");
            if (course != null) UnityEngine.Object.Destroy(course.gameObject);
            UnityEngine.Object.Destroy(host);
            Static("StartSession", false);
            Directory.Delete(directory, true);
        }
        yield return new ExitPlayMode();
    }
}
