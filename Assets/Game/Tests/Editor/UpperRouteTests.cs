using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class UpperRouteTests
{
    GameObject root;
    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    [UnityTest]
    public IEnumerator WholeLevelCompletesWithTheOptionalLoopAndBothMainCheckpoints() => WholeLevel(true);
    [UnityTest] public IEnumerator WholeLevelCanSkipTheCave() => WholeLevel(false);
    IEnumerator WholeLevel(bool includeCave)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        using (var level = LevelTesting.Load("golden-river"))
        {
            var pilot = new UpperLevelPhysicsPilot(level, includeCave);
            for (int tick = 0; tick < 25000 && !pilot.Complete; tick++) { pilot.Command(); level.Step(); }
            Assert.That(pilot.Complete, Is.True, "Whole level stopped at " + level.Mika.Position);
            Assert.That(level.Run.Checkpoint, Is.EqualTo(2));
        }
        yield return new ExitPlayMode();
    }

    // The cave is a secret shortcut: a fast run through it must clearly beat a fast run over the
    // surface between the same two banks. Both runs use the same pilot: hold right the whole way and
    // jump at fixed takeoff points. Both routes are equally long, so the surface is slower only by the
    // wait for the bank 31 lift; that depends on when Mika arrives, so the surface runs start at eight
    // points of the lift's cycle and the cave must beat their average by a second. (Arriving just as
    // the lift tops out, the surface still ties the cave.)
    [UnityTest]
    public IEnumerator CaveIsFasterThanTheSurfaceAtFullSpeed()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        // One level for all nine runs: restarting the run resets the run, the checkpoints and the
        // lifts' phase between them, and each run gets a fresh pilot.
        using (var level = LevelTesting.Load("golden-river"))
        {
            var cave = level.Description.Segment("cave");
            float period = level.Description.Platform("Ascent bank 31").Period;
            float Run(bool throughCave, float delay)
            {
                string route = throughCave ? "Cave" : "Surface";
                level.RestartRun();
                level.StartAt(cave.Entrance);
                var pilot = throughCave ? SpeedRunPilot.Cave(level) : SpeedRunPilot.Surface(level);
                // Mika waits at the entrance while the lifts move on, then the run starts.
                for (int tick = 0; tick < Mathf.RoundToInt(delay / level.StepSeconds); tick++) level.Step();
                for (int tick = 0; tick < 6000; tick++)
                {
                    if (level.Mika.Position.x >= cave.Exit.x && level.Mika.Position.y > 4) return tick * level.StepSeconds;
                    pilot.Command();
                    level.Step();
                    Assert.That(level.Run.Retries, Is.Zero, route + " run fell at " + level.Mika.Position);
                }
                Assert.Fail(route + " run stopped at " + level.Mika.Position);
                return 0;
            }
            float caveSeconds = Run(true, 0);
            var surface = new System.Collections.Generic.List<float>();
            for (int phase = 0; phase < 8; phase++) surface.Add(Run(false, period * phase / 8));
            float average = surface.Average();
            Debug.Log($"Entrance to rejoin at full speed: cave {caveSeconds:F2} s; surface {average:F2} s on average over the bank 31 lift's cycle ({surface.Min():F2} to {surface.Max():F2} s): {string.Join(", ", surface.Select(t => t.ToString("F2")))}.");
            Assert.That(caveSeconds, Is.LessThan(average - 1), "The cave must be clearly the faster route.");
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator ConnectedCaveSupportsTraversalCatchReverseWaterAndLifecycle()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        Runtime("IntegratedCaveReview").GetMethod("Verify").Invoke(null, null);
        yield return new ExitPlayMode();
    }
    [UnityTest]
    public IEnumerator ShoreReplacementsAreUniqueAndWaterMaskEndsInsideSolidRock()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); yield return new EnterPlayMode();
        root = new GameObject("Permanent shore registration"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse")); course.GetType().GetField("LevelOne").SetValue(course, true); root.SetActive(true);
        Runtime("IntegratedCaveReview").GetMethod("VerifyShoreRegistration").Invoke(null, new object[] { course });
        yield return new ExitPlayMode();
    }
    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        if (Application.isPlaying) { if (root) UnityEngine.Object.Destroy(root); yield return null; yield return new ExitPlayMode(); }
    }
}
