using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// Reference values that need the real level: the camera and the reach of every jump on the route.
public sealed class LevelMetricsTests
{
    // Golden River's level design guide asks for this share of every jump to stay unused.
    const float ReachReserve = .2f;
    ILevelSession level;

    [UnitySetUp]
    public IEnumerator LoadLevel()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        level = LevelTesting.Load("golden-river");
        for (int step = 0; step < 25; step++) level.Step();
    }

    // The view looks two units ahead of Mika. A longer delay shows less of the way ahead at full speed,
    // a shorter one makes every small correction shake the picture.
    [UnityTest]
    public IEnumerator CameraFollowDelay()
    {
        const float lookAhead = 2;
        float Behind() => lookAhead - (level.CameraView.center.x - level.Mika.Position.x);
        Assert.That(Behind(), Is.EqualTo(0).Within(.05f), "The view must rest ahead of Mika.");
        level.Move(1);
        for (int step = 0; step < 60; step++) level.Step();
        Assert.That(Behind() / level.Mika.Velocity.x, Is.EqualTo(.115f).Within(.01f), "Seconds the view trails at full speed.");
        level.Move(0);
        int steps = 0;
        while (Behind() > .05f && steps < 200) { level.Step(); steps++; }
        Assert.That(steps * level.StepSeconds, Is.EqualTo(.4f).Within(.05f), "Seconds until the view rests after Mika stops.");
        yield return null;
    }

    // The jump arc is measured, not calculated, so a change of movement fails here as well. Distances
    // run from edge to edge, although Mika's paws reach a little further.
    [UnityTest]
    public IEnumerator EveryJumpOfTheRouteKeepsTheReachReserve()
    {
        var arc = JumpArc.Measure(level, true);
        level.RestartRun();
        var jumps = RouteJumps();
        foreach (var segment in level.Description.Segments)
            Assert.That(jumps.Any(jump => jump.Segment == segment.Name), Is.True, "No jump was checked in " + segment.Name + ".");
        // A lift only has to come within reach at some point of its cycle.
        float cycle = level.Description.Platforms.Max(platform => platform.Period);
        for (float time = 0; time <= cycle; time += level.StepSeconds) {
            foreach (var jump in jumps) if (time == 0 || jump.Moving) jump.Measure(arc);
            level.Step();
        }
        var failures = jumps.Where(jump => jump.Use > 1 - ReachReserve).Select(jump => jump.ToString()).ToArray();
        Assert.That(failures, Is.Empty, "Jumps beyond the reach reserve:\n" + string.Join("\n", failures));
        var tightest = jumps.OrderByDescending(jump => jump.Use).First();
        Debug.Log("Checked " + jumps.Count + " jumps. Tightest: " + tightest);
        yield return null;
    }

    sealed class RouteJump
    {
        public string Segment;
        public LevelPlatform From, To;
        public bool Moving => From.Moving || To.Moving;
        // Share of Mika's reach that the jump needs, at its best moment.
        public float Use { get; private set; } = float.PositiveInfinity;

        public void Measure(JumpArc arc)
        {
            float gap = To.Top.x > From.Top.x ? To.Left - From.Right : From.Left - To.Right;
            float rise = To.Top.y - From.Top.y, reach = arc.Reach(rise);
            if (reach > 0) Use = Mathf.Min(Use, Mathf.Max(gap / reach, rise / arc.Height));
        }
        public override string ToString() => Segment + ": " + From + " to " + To + " needs " + (Use * 100).ToString("F0") + "% of the reach";
    }

    // Every step from one platform to the next: along the required route, which runs on from segment to
    // segment, and within each optional segment.
    List<RouteJump> RouteJumps()
    {
        var jumps = new List<RouteJump>();
        void Add(IEnumerable<LevelSegment> segments)
        {
            LevelPlatform previous = null;
            foreach (var segment in segments)
                foreach (var platform in segment.Platforms) {
                    if (previous != null && !Joined(previous, platform))
                        jumps.Add(new RouteJump { Segment = segment.Name, From = previous, To = platform });
                    previous = platform;
                }
        }
        Add(level.Description.Segments.Where(segment => !segment.Optional));
        foreach (var segment in level.Description.Segments.Where(segment => segment.Optional)) Add(new[] { segment });
        return jumps;
    }

    // Connected terrain with solid ground between two platforms: Mika walks, or hops up a step.
    // EveryStepOfAnAuthoredPathKeepsTheReachReserve covers those steps.
    static bool Joined(LevelPlatform a, LevelPlatform b)
    {
        if (a.Collider != b.Collider) return false;
        var between = new Vector2(a.Top.x < b.Top.x ? (a.Right + b.Left) / 2 : (a.Left + b.Right) / 2, Mathf.Min(a.Top.y, b.Top.y) - .3f);
        return a.Collider.OverlapPoint(between);
    }

    [UnityTest]
    public IEnumerator EveryStepOfAnAuthoredPathKeepsTheReachReserve()
    {
        float highest = JumpArc.Measure(level, true).Height * (1 - ReachReserve);
        int hops = 0;
        foreach (var segment in level.Description.Segments)
            for (int i = 1; i < segment.Waypoints.Count; i++) {
                if (!segment.Waypoints[i].Jump) continue;
                hops++;
                Assert.That(segment.Waypoints[i].Ground.y - segment.Waypoints[i - 1].Ground.y, Is.LessThanOrEqualTo(highest),
                    segment.Name + ": the hop to " + segment.Waypoints[i].Ground + " is too high.");
            }
        Assert.That(hops, Is.GreaterThan(0), "The cave path contains hops.");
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
