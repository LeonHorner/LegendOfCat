using System;
using UnityEngine;

// Mika played step by step: set the input, call Step, read the state. Nothing advances between
// steps, so the same input always gives the same run.
public interface IMikaSession : IDisposable
{
    // Input. Move and the jump button hold until changed, like a real controller.
    void Move(float axis);
    void PressJump();
    void ReleaseJump();
    // Puts Mika at rest at a position without changing the run or the moving platforms, for example
    // to land on a lift at a chosen point of its cycle.
    void PlaceMika(Vector2 position);

    // Advances everything the session plays by one fixed step.
    void Step();
    float StepSeconds { get; }

    MikaState Mika { get; }
}

// One whole level: its description, run state and camera. All positions are in level coordinates.
public interface ILevelSession : IMikaSession
{
    LevelDescription Description { get; }

    void TogglePause();
    void RetryCheckpoint();
    void RestartRun();
    // Starts at a position as if Mika had walked there, with the checkpoints before it reached.
    void StartAt(Vector2 position);
    // Replaces the source of every random gameplay outcome, such as the shark roll.
    void UseRandom(System.Random source);

    RunState Run { get; }
    // The visible part of the level.
    Rect CameraView { get; }
}

public enum RunPhase { Running, Recovering, Finished }

public readonly struct MikaState
{
    // Center of the collision box, and its lower edge.
    public Vector2 Position { get; }
    public float Sole { get; }
    public Vector2 Velocity { get; }
    public bool Grounded { get; }
    // A wall that stops movement to that side, such as fallen masonry.
    public bool BlockedLeft { get; }
    public bool BlockedRight { get; }

    public MikaState(Vector2 position, float sole, Vector2 velocity, bool grounded, bool blockedLeft, bool blockedRight)
    {
        Position = position; Sole = sole; Velocity = velocity; Grounded = grounded;
        BlockedLeft = blockedLeft; BlockedRight = blockedRight;
    }
}

public readonly struct RunState
{
    public RunPhase Phase { get; }
    public bool Paused { get; }
    // The last checkpoint reached; 0 is the start.
    public int Checkpoint { get; }
    public int Retries { get; }
    public float ElapsedSeconds { get; }

    public RunState(RunPhase phase, bool paused, int checkpoint, int retries, float elapsedSeconds)
    {
        Phase = phase; Paused = paused; Checkpoint = checkpoint; Retries = retries; ElapsedSeconds = elapsedSeconds;
    }
}
