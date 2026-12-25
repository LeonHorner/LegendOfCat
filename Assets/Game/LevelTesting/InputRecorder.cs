using System;
using System.Collections.Generic;
using UnityEngine;

// Passes a session through to a pilot and writes down every input that changes something.
public sealed class InputRecorder : ILevelSession
{
    readonly ILevelSession level;
    readonly List<RouteInput> inputs;
    readonly Func<int> step;
    float axis;

    public InputRecorder(ILevelSession level, List<RouteInput> inputs, Func<int> step)
    {
        this.level = level; this.inputs = inputs; this.step = step;
    }

    public void Move(float value)
    {
        // Quarter steps keep a pilot's fine corrections from filling the recording.
        value = Mathf.Round(value * 4) / 4;
        if (value == axis) return;
        axis = value;
        inputs.Add(new RouteInput(step(), RouteRecording.Move, value));
        level.Move(value);
    }
    public void PressJump() { inputs.Add(new RouteInput(step(), RouteRecording.Jump)); level.PressJump(); }
    public void ReleaseJump() { inputs.Add(new RouteInput(step(), RouteRecording.Release)); level.ReleaseJump(); }

    public MikaState Mika => level.Mika;
    public RunState Run => level.Run;
    public Rect CameraView => level.CameraView;
    public LevelDescription Description => level.Description;
    public float StepSeconds => level.StepSeconds;

    // A pilot only gives input. Anything else would be missing from the recording.
    static Exception NotInput() => new NotSupportedException("A recorded pilot may only move and jump.");
    public void Step() => throw NotInput();
    public void PlaceMika(Vector2 position) => throw NotInput();
    public void StartAt(Vector2 position) => throw NotInput();
    public void TogglePause() => throw NotInput();
    public void RetryCheckpoint() => throw NotInput();
    public void RestartRun() => throw NotInput();
    public void UseRandom(System.Random source) => throw NotInput();
    public void Dispose() { }
}
