using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// The same input must always produce the same run, or replays and movement metrics cannot be trusted.
public sealed class ReproducibleRunTests
{
    ILevelSession level;

    // Holds right and jumps at fixed steps: first into the river, then on from the start again.
    List<string> PlayFixedInput(int steps)
    {
        level.UseRandom(new WaterRecoveryTests.FixedRoll(1));
        var states = new List<string>();
        for (int step = 0; step < steps; step++)
        {
            level.Move(1);
            if (step >= 400 && step % 45 == 0) level.PressJump();
            level.Step();
            states.Add(step + " " + State());
        }
        return states;
    }
    string State()
    {
        var mika = level.Mika; var run = level.Run;
        return string.Join(" ", new object[] { Exact(mika.Position), Exact(mika.Velocity), mika.Grounded,
            run.Phase, run.Checkpoint, run.Retries, run.ElapsedSeconds.ToString("R"),
            string.Join(",", level.Description.Platforms.Where(platform => platform.Moving).Select(platform => Exact(platform.Top))),
            string.Join(",", level.Description.Curiosities.Select(curiosity => Exact(curiosity.Trigger.transform.localPosition))) });
    }
    static string Exact(Vector2 value) => value.x.ToString("R") + "/" + value.y.ToString("R");

    [UnitySetUp]
    public IEnumerator EnterPlay()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        level = LevelTesting.Load("golden-river");
    }

    [UnityTest]
    public IEnumerator SameInputGivesTheSamePositionsAndRunState()
    {
        const int steps = 1000;
        var first = PlayFixedInput(steps);
        Assert.That(level.Run.Retries, Is.GreaterThan(0), "The input must include a fall into the river.");
        level.Dispose();
        yield return null;
        level = LevelTesting.Load("golden-river");
        var second = PlayFixedInput(steps);
        for (int step = 0; step < steps; step++)
            Assert.That(second[step], Is.EqualTo(first[step]), "The runs differ from this step on.");
    }

    [UnityTest]
    public IEnumerator OnlyStepsAdvanceTheLevel()
    {
        level.Move(1);
        for (int step = 0; step < 50; step++) level.Step();
        Assert.That(level.Run.ElapsedSeconds, Is.EqualTo(50 * level.StepSeconds).Within(.0001f));
        string before = State();
        for (int frame = 0; frame < 5; frame++) yield return null;
        Assert.That(State(), Is.EqualTo(before), "Rendered frames between two steps must not move anything.");
    }

    [UnityTearDown]
    public IEnumerator LeavePlay()
    {
        level?.Dispose();
        yield return null;
        yield return new ExitPlayMode();
    }
}
