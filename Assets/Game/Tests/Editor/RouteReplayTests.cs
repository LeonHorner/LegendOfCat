using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Recorded input must still carry Mika through Level 1. After an intentional change of a route or of
// the movement, record the routes again with RouteRecorder and explain it in the pull request.
public sealed class RouteReplayTests
{
    // The input is the same every time, so only a changed level or movement shifts the time. At a tenth
    // of a second Mika is up to .7 units off, as much as the pilots jump before an edge.
    const float Tolerance = .1f;
    ILevelSession level;

    [UnitySetUp]
    public IEnumerator LoadLevel()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        level = LevelTesting.Load("golden-river");
    }

    static RouteRecording Load(string name) =>
        RouteRecording.Parse(File.ReadAllText("Assets/Game/Tests/Editor/Fixtures/Routes/" + name + ".txt"));

    void Replay(string name, params string[] reached)
    {
        var recording = Load(name);
        Assert.That(recording.Expected.Select(expected => expected.Name), Is.EqualTo(reached), "The recording must cover its whole route.");
        Assert.That(RouteRun.Replay(level, recording, Tolerance), Is.Null);
    }

    [UnityTest]
    public IEnumerator MainRoute()
    {
        Replay("main-route", "checkpoint 1", "checkpoint 2", "finish");
        yield return null;
    }

    [UnityTest]
    public IEnumerator UpperRouteAtFullSpeed()
    {
        Replay("upper-route", "exit");
        yield return null;
    }

    [UnityTest]
    public IEnumerator CaveWithTheRiverShell()
    {
        Replay("cave-with-river-shell", "curiosity river-shell", "exit");
        yield return null;
    }

    [UnityTest]
    public IEnumerator FinaleFromItsCheckpoint()
    {
        Replay("finale", "finish");
        yield return null;
    }

    [UnityTest]
    public IEnumerator AFailedReplayNamesTheProblemTheLastCheckpointAndMikasPosition()
    {
        var recording = Load("main-route");
        // Without its jumps, the run ends in the river before the first checkpoint.
        recording.Inputs.RemoveAll(input => input.Action == RouteRecording.Jump);
        Assert.That(RouteRun.Replay(level, recording, Tolerance),
            Does.Contain("Mika needed a recovery. Last checkpoint: 0. Mika at (" + level.Mika.Position.x.ToString("F2", CultureInfo.InvariantCulture)));

        recording = Load("upper-route");
        recording.Expected[0] = new RouteEvent("exit", 50);
        Assert.That(RouteRun.Replay(level, recording, Tolerance), Does.Contain("Did not reach exit by 1.00 s. Last checkpoint: 1. Mika at ("));

        recording.Expected[0] = new RouteEvent("checkpoint 2", Load("upper-route").Expected[0].Step);
        Assert.That(RouteRun.Replay(level, recording, Tolerance), Does.Contain("Reached exit instead of checkpoint 2."));
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator LeavePlay()
    {
        level?.Dispose();
        yield return null;
        yield return new ExitPlayMode();
    }
}
