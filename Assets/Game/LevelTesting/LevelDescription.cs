using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a level consists of, for tests and tools. Every level exposes the same description.
// All positions are in level coordinates. Colliders answer in world coordinates, which are the same
// only while the level stands at the origin, as Level 1 does.
public sealed class LevelDescription
{
    public string Id { get; }
    public Vector2 Start { get; }
    // Where Mika stands when she reaches the exit.
    public Vector2 Finish { get; }
    // In route order; a segment's platforms are in route order too.
    public IReadOnlyList<LevelSegment> Segments { get; }
    public IReadOnlyList<LevelCheckpoint> Checkpoints { get; }
    public IReadOnlyList<LevelHazard> Hazards { get; }
    public IReadOnlyList<LevelCuriosity> Curiosities { get; }

    public LevelDescription(string id, Vector2 start, Vector2 finish, IReadOnlyList<LevelSegment> segments,
        IReadOnlyList<LevelCheckpoint> checkpoints, IReadOnlyList<LevelHazard> hazards, IReadOnlyList<LevelCuriosity> curiosities)
    {
        Id = id; Start = start; Finish = finish; Segments = segments;
        Checkpoints = checkpoints; Hazards = hazards; Curiosities = curiosities;
    }

    public IEnumerable<LevelPlatform> Platforms => Segments.SelectMany(segment => segment.Platforms);
    public LevelSegment Segment(string name) => Segments.First(segment => segment.Name == name);
    public LevelPlatform Platform(string name) => Platforms.First(platform => platform.Name == name);
}

// A stretch of the level with one way through it.
public sealed class LevelSegment
{
    public string Name { get; }
    // An optional segment can be skipped; the others together form a complete route.
    public bool Optional { get; }
    public Vector2 Entrance { get; }
    public Vector2 Exit { get; }
    public IReadOnlyList<LevelPlatform> Platforms { get; }
    // Authored path through terrain that is not made of separate platforms; empty elsewhere.
    public IReadOnlyList<LevelWaypoint> Waypoints { get; }

    public LevelSegment(string name, bool optional, Vector2 entrance, Vector2 exit,
        IReadOnlyList<LevelPlatform> platforms, IReadOnlyList<LevelWaypoint> waypoints = null)
    {
        Name = name; Optional = optional; Entrance = entrance; Exit = exit;
        Platforms = platforms; Waypoints = waypoints ?? Array.Empty<LevelWaypoint>();
    }
}

public sealed class LevelPlatform
{
    readonly Func<Vector2> top;
    public string Name { get; }
    // Center of the walkable top edge, now. Moving platforms change it with every step.
    public Vector2 Top => top();
    public float Width { get; }
    public bool Moving { get; }
    // Seconds for one full cycle of a moving platform; 0 for a fixed one.
    public float Period { get; }
    // The solid shape. Connected terrain shares one collider between its platforms.
    public Collider2D Collider { get; }
    public float Left => Top.x - Width / 2;
    public float Right => Top.x + Width / 2;

    public LevelPlatform(string name, Func<Vector2> top, float width, Collider2D collider, float period = 0)
    {
        Name = name; this.top = top; Width = width; Collider = collider; Period = period; Moving = period > 0;
    }
    public override string ToString() => Name + " at " + Top + ", width " + Width;
}

// A point Mika stands at on the way through a segment, and whether she jumps to get there.
public readonly struct LevelWaypoint
{
    public Vector2 Ground { get; }
    public bool Jump { get; }
    public LevelWaypoint(Vector2 ground, bool jump) { Ground = ground; Jump = jump; }
}

public sealed class LevelCheckpoint
{
    // 1 for the first checkpoint on the route.
    public int Sequence { get; }
    // Where Mika returns to after a retry.
    public Vector2 Spawn { get; }
    // The zone that activates it.
    public Collider2D Trigger { get; }
    public LevelCheckpoint(int sequence, Vector2 spawn, Collider2D trigger) { Sequence = sequence; Spawn = spawn; Trigger = trigger; }
}

// Something that ends a stretch of play. A hazard without its own collider, such as a river
// drawn through the whole level, is described by the positions it covers.
public sealed class LevelHazard
{
    readonly Func<Vector2, bool> covers;
    public string Name { get; }
    public Collider2D Collider { get; }
    public LevelHazard(string name, Func<Vector2, bool> covers, Collider2D collider = null) { Name = name; this.covers = covers; Collider = collider; }
    // Whether Mika, centered at this position, is caught by the hazard.
    public bool Covers(Vector2 mikaPosition) => covers(mikaPosition);
}

public sealed class LevelCuriosity
{
    readonly Func<bool> found;
    public string Id { get; }
    public Vector2 Position { get; }
    public Collider2D Trigger { get; }
    // Whether Mika has it now, from this run or an earlier one.
    public bool Found => found();
    public LevelCuriosity(string id, Vector2 position, Collider2D trigger, Func<bool> found)
    {
        Id = id; Position = position; Trigger = trigger; this.found = found;
    }
}
