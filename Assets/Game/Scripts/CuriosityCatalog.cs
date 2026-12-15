using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One optional curiosity: a stable id (never changed once shipped), its name and a short hint.
// Position is course-local and marks the curiosity's center.
public sealed class CuriosityDefinition
{
    public string Id { get; }
    public string Name { get; }
    public string Hint { get; }
    public Vector2 Position { get; }

    public CuriosityDefinition(string id, string name, string hint, Vector2 position)
    {
        if (!CampaignProgress.IsValidCuriosityId(id)) throw new ArgumentException("Invalid curiosity id: " + id);
        Id = id; Name = name; Hint = hint; Position = position;
    }
}

// Every level's curiosities in one place, so the level and the collection menu read the same list.
// Adding a curiosity here places it in the level and lists it in the collection.
public static class CuriosityCatalog
{
    public sealed class Level
    {
        public string Id { get; }
        public string Title { get; }
        public IReadOnlyList<CuriosityDefinition> Curiosities { get; }
        public Level(string id, string title, params CuriosityDefinition[] curiosities)
        {
            Id = id; Title = title; Curiosities = curiosities;
            if (curiosities.Select(k => k.Id).Distinct(StringComparer.Ordinal).Count() != curiosities.Length)
                throw new ArgumentException("Curiosity ids must be unique within a level.");
        }
    }

    // Placeholder placement for review in play: above the broad bank at the start of the climb,
    // one deliberate jump off the required route. The final place is the river cave beneath Golden River.
    static readonly Vector2 ClimbBank = MovementCourse.UpperRouteEntrance;

    public static readonly IReadOnlyList<Level> Levels = new[] {
        new Level("golden-river", "Golden River",
            new CuriosityDefinition("river-shell", "River shell",
                "Polished by the river and left high above the broad bank where the climb begins.",
                ClimbBank + new Vector2(1.5f, 1.9f)))
    };

    public static IReadOnlyList<CuriosityDefinition> ForLevel(string id) =>
        Levels.FirstOrDefault(level => level.Id == id)?.Curiosities ?? (IReadOnlyList<CuriosityDefinition>)new CuriosityDefinition[0];

    public static int Count => Levels.Sum(level => level.Curiosities.Count);
}
