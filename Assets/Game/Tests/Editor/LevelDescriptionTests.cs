using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Every level must describe itself completely enough for route and reachability checks.
public sealed class LevelDescriptionTests
{
    ILevelSession level;

    [UnitySetUp]
    public IEnumerator LoadLevel()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        level = LevelTesting.Load("golden-river");
    }

    bool StandsOnAPlatform(Vector2 position) =>
        level.Description.Platforms.Any(platform => platform.Collider.OverlapPoint(position + Vector2.down * .6f));

    [UnityTest]
    public IEnumerator EveryCheckpointAndTheFinishLieOnAPlatform()
    {
        foreach (var checkpoint in level.Description.Checkpoints)
            Assert.That(StandsOnAPlatform(checkpoint.Spawn), Is.True, "Checkpoint " + checkpoint.Sequence + " at " + checkpoint.Spawn);
        Assert.That(StandsOnAPlatform(level.Description.Finish), Is.True, "Finish at " + level.Description.Finish);
        yield return null;
    }

    [UnityTest]
    public IEnumerator RequiredSegmentsConnectTheStartToTheFinish()
    {
        var required = level.Description.Segments.Where(segment => !segment.Optional).ToArray();
        Assert.That(required.First().Entrance, Is.EqualTo(level.Description.Start));
        for (int i = 1; i < required.Length; i++)
            Assert.That(required[i].Entrance, Is.EqualTo(required[i - 1].Exit), required[i].Name + " must start where the previous segment ends.");
        Assert.That(required.Last().Exit, Is.EqualTo(level.Description.Finish));
        yield return null;
    }

    [UnityTest]
    public IEnumerator PlatformSurfacesMatchTheirColliders()
    {
        // The described top must be the solid top: solid just below it, free just above it.
        foreach (var platform in level.Description.Segments.Where(segment => !segment.Optional).SelectMany(segment => segment.Platforms))
        {
            Assert.That(platform.Collider.OverlapPoint(platform.Top + Vector2.down * .1f), Is.True, platform + " must be solid below its top.");
            Assert.That(platform.Collider.OverlapPoint(platform.Top + Vector2.up * .1f), Is.False, platform + " must be free above its top.");
        }
        yield return null;
    }

    [UnityTest]
    public IEnumerator RiverHazardCoversTheWaterButNotTheBanks()
    {
        var river = level.Description.Hazards.Single(hazard => hazard.Name == "river");
        var bank = level.Description.Platforms.First();
        Assert.That(river.Covers(bank.Top + Vector2.up * .45f), Is.False);
        Assert.That(river.Covers(new Vector2(bank.Right + 1, -4)), Is.True);
        yield return null;
    }

    [UnityTest]
    public IEnumerator InputMovesMikaAndTheCameraShowsHer()
    {
        for (int step = 0; step < 25; step++) level.Step();
        Assert.That(level.Mika.Grounded, Is.True, "Mika must land on the first bank.");
        float before = level.Mika.Position.x;
        level.Move(1);
        for (int step = 0; step < 50; step++) level.Step();
        Assert.That(level.Mika.Position.x, Is.GreaterThan(before + 4));
        Assert.That(level.CameraView.Contains(level.Mika.Position), Is.True);
        Assert.That(level.Run.Phase, Is.EqualTo(RunPhase.Running));
        Assert.That(level.Run.ElapsedSeconds, Is.EqualTo(75 * level.StepSeconds).Within(.001f));
        yield return null;
    }

    [UnityTest]
    public IEnumerator PlacingMikaKeepsTheRunAndTheLiftsGoing()
    {
        var lift = level.Description.Platforms.First(platform => platform.Moving);
        for (int step = 0; step < 30; step++) level.Step();
        var top = lift.Top; float seconds = level.Run.ElapsedSeconds;
        level.PlaceMika(top + Vector2.up);
        Assert.That(level.Mika.Position, Is.EqualTo(top + Vector2.up));
        Assert.That(level.Mika.Velocity, Is.EqualTo(Vector2.zero));
        Assert.That(lift.Top, Is.EqualTo(top));
        Assert.That(level.Run.ElapsedSeconds, Is.EqualTo(seconds));
        Assert.That(level.Run.Checkpoint, Is.Zero);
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
