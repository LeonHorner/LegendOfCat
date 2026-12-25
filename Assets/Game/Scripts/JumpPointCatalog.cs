using System;
using System.Collections.Generic;
using UnityEngine;

// A place Mika can be moved to by developer tools or tests. Positions are course-local.
// Checkpoint is the highest checkpoint Mika would have reached when arriving there on foot.
public sealed class JumpPoint
{
    public string Name { get; }
    public string Group { get; }
    public Vector2 Position { get; }
    public int Checkpoint { get; }

    public JumpPoint(string name, string group, Vector2 position, int checkpoint)
    {
        Name = name; Group = group; Position = position; Checkpoint = checkpoint;
    }

    public override string ToString() => Group + ": " + Name;
}

// Builds a level's jump list from its checkpoints and named places, so new points
// appear in the developer menu without any menu changes.
public static class JumpPointCatalog
{
    public const string MainRoute = "Main route";
    public const string Custom = "Custom";

    public struct Named
    {
        public string Name, Group;
        public Vector2 Position;
        public Named(string name, string group, Vector2 position) { Name = name; Group = group; Position = position; }
    }

    // Checkpoints must be in route order. Groups keep the order of their first point;
    // within a group, points follow the route from left to right.
    public static IReadOnlyList<JumpPoint> Build(IReadOnlyList<Vector2> checkpoints, IEnumerable<Named> named, string checkpointGroup = MainRoute)
    {
        var points = new List<JumpPoint>();
        for (int i = 0; i < checkpoints.Count; i++)
            points.Add(new JumpPoint("Checkpoint " + (i + 1), checkpointGroup, checkpoints[i], i + 1));
        foreach (var place in named)
            points.Add(new JumpPoint(place.Name, place.Group, place.Position, ReachedBefore(checkpoints, place.Position)));
        var groups = new List<string>();
        foreach (var point in points) if (!groups.Contains(point.Group)) groups.Add(point.Group);
        if (groups.Remove(checkpointGroup)) groups.Insert(0, checkpointGroup);
        var ordered = new List<JumpPoint>(points);
        ordered.Sort((a, b) =>
        {
            int group = groups.IndexOf(a.Group).CompareTo(groups.IndexOf(b.Group));
            if (group != 0) return group;
            int route = a.Position.x.CompareTo(b.Position.x);
            return route != 0 ? route : a.Checkpoint.CompareTo(b.Checkpoint);
        });
        return ordered;
    }

    // The checkpoints Mika passes on foot before a point: every checkpoint at or left of it.
    public static int ReachedBefore(IReadOnlyList<Vector2> checkpoints, Vector2 position)
    {
        int reached = 0;
        for (int i = 0; i < checkpoints.Count; i++)
            if (checkpoints[i].x <= position.x + .01f) reached = i + 1;
        return reached;
    }

    public static Vector2 Spawn(IReadOnlyList<Vector2> checkpoints, Vector2 start, int checkpoint)
    {
        if (checkpoint < 0 || checkpoint > checkpoints.Count) throw new ArgumentOutOfRangeException(nameof(checkpoint));
        return checkpoint == 0 ? start : checkpoints[checkpoint - 1];
    }
}
