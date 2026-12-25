using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// One run along a route, either replayed from a recording or played by a pilot to make one.
// Both start and count in the same way, so a recording fits its replay.
public sealed class RouteRun
{
    readonly ILevelSession level;
    readonly RouteRecording recording;
    readonly LevelSegment last;
    readonly HashSet<string> found = new HashSet<string>();
    readonly List<RouteEvent> reached = new List<RouteEvent>();
    int steps, checkpoint;
    bool complete;

    RouteRun(ILevelSession level, RouteRecording recording)
    {
        this.level = level; this.recording = recording;
        last = level.Description.Segment(recording.To);
        level.RestartRun();
        level.Move(0); level.ReleaseJump();
        // The route needs no luck; a fixed source keeps even a failing run the same every time.
        level.UseRandom(new System.Random(1));
        level.StartAt(level.Description.Segment(recording.From).Entrance);
        checkpoint = level.Run.Checkpoint;
    }

    // Plays the recorded input alone, without looking at the level. Returns null when everything
    // expected was reached in order and in time, and otherwise what went wrong and where.
    public static string Replay(ILevelSession level, RouteRecording recording, float toleranceSeconds)
    {
        var run = new RouteRun(level, recording);
        int tolerance = Mathf.RoundToInt(toleranceSeconds / level.StepSeconds), input = 0;
        while (!run.complete || run.reached.Count < recording.Expected.Count)
        {
            for (; input < recording.Inputs.Count && recording.Inputs[input].Step <= run.steps; input++)
                Apply(level, recording.Inputs[input]);
            int before = run.reached.Count;
            run.Step();
            if (run.Fell) return run.Report("Mika needed a recovery.");
            for (int i = before; i < run.reached.Count; i++)
            {
                string name = run.reached[i].Name;
                if (i >= recording.Expected.Count) return run.Report("Unexpected: " + name + ".");
                var expected = recording.Expected[i];
                if (name != expected.Name) return run.Report("Reached " + name + " instead of " + expected.Name + ".");
                if (Mathf.Abs(run.steps - expected.Step) > tolerance)
                    return run.Report("Reached " + name + " at " + run.Seconds(run.steps) + " instead of " + run.Seconds(expected.Step) + ".");
            }
            if (run.reached.Count < recording.Expected.Count && run.steps > recording.Expected[run.reached.Count].Step + tolerance)
            {
                var missing = recording.Expected[run.reached.Count];
                return run.Report("Did not reach " + missing.Name + " by " + run.Seconds(missing.Step) + ".");
            }
        }
        return null;
    }

    // Lets a pilot play the route and writes down its input and what it reached. The pilot decides
    // before every step, given the session it must play through.
    public static RouteRecording Record(ILevelSession level, string from, string to, Func<ILevelSession, Action> pilot, float limitSeconds = 600)
    {
        var recording = new RouteRecording { Level = level.Description.Id, From = from, To = to };
        var run = new RouteRun(level, recording);
        var command = pilot(new InputRecorder(level, recording.Inputs, () => run.steps));
        while (!run.complete)
        {
            command();
            run.Step();
            if (run.Fell) throw new InvalidOperationException(run.Report("The pilot needed a recovery."));
            if (run.steps * level.StepSeconds > limitSeconds) throw new InvalidOperationException(run.Report("The pilot did not arrive."));
        }
        recording.Expected.AddRange(run.reached);
        return recording;
    }

    static void Apply(ILevelSession level, RouteInput input)
    {
        if (input.Action == RouteRecording.Move) level.Move(input.Axis);
        else if (input.Action == RouteRecording.Jump) level.PressJump();
        else level.ReleaseJump();
    }

    bool Fell => level.Run.Phase == RunPhase.Recovering || level.Run.Retries > 0;

    void Step()
    {
        level.Step();
        steps++;
        if (level.Run.Checkpoint != checkpoint)
        {
            checkpoint = level.Run.Checkpoint;
            Reach("checkpoint " + checkpoint);
        }
        foreach (var curiosity in level.Description.Curiosities)
            if (curiosity.Found && found.Add(curiosity.Id)) Reach("curiosity " + curiosity.Id);
        if (complete) return;
        if (level.Run.Phase == RunPhase.Finished) { complete = true; Reach("finish"); }
        else if (last != level.Description.Segments[level.Description.Segments.Count - 1] && AtExit()) { complete = true; Reach("exit"); }
    }

    // Standing or running over the exit; half a unit is more than one step at full speed.
    bool AtExit()
    {
        var offset = level.Mika.Position - last.Exit;
        return level.Mika.Grounded && Mathf.Abs(offset.x) < .5f && Mathf.Abs(offset.y) < .5f;
    }

    void Reach(string name) => reached.Add(new RouteEvent(name, steps));
    string Seconds(int count) => (count * level.StepSeconds).ToString("F2", CultureInfo.InvariantCulture) + " s";
    string Report(string problem) => recording.From + " to " + recording.To + ": " + problem + " Last checkpoint: " + checkpoint
        + ". Mika at " + level.Mika.Position.ToString("F2") + " after " + Seconds(steps) + ".";
}
