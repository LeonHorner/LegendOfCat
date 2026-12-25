using System;
using UnityEngine;

// Entry point for behavior tests and Editor review tools. This assembly describes how a level is
// played and measured without naming any game class. The game side is one adapter in Assets/Game/Editor,
// the only file to reconnect when the game code is restructured.
public static class LevelTesting
{
    // Implemented once per game structure; see GameLevelAdapter.
    public interface IAdapter
    {
        ILevelSession Load(string levelId);
        ILevelSession Attach(Component level);
        IMikaSession LoadGround(Rect[] solids);
    }

    static IAdapter adapter;
    public static void Register(IAdapter value) => adapter = value;
    static IAdapter Adapter => adapter ?? throw new InvalidOperationException("No level adapter is registered.");

    // Creates the level in the active scene (Play mode). Disposing the session removes it.
    public static ILevelSession Load(string levelId) => Adapter.Load(levelId);
    // Plays a level that a menu or tool already created. Mika comes to rest and a fall in progress
    // ends, so attach before the stretch to play. Disposing the session leaves the level in place
    // and lets it run with the rendered frames again.
    public static ILevelSession Attach(Component level) => Adapter.Attach(level);
    // Mika alone on plain solid blocks, for measuring movement without a level. Works in Edit mode, so
    // these tests take milliseconds. She starts at rest at the origin until PlaceMika moves her.
    public static IMikaSession LoadGround(params Rect[] solids) => Adapter.LoadGround(solids);
}
