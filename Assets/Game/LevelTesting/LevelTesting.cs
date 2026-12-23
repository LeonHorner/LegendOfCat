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
    }

    static IAdapter adapter;
    public static void Register(IAdapter value) => adapter = value;
    static IAdapter Adapter => adapter ?? throw new InvalidOperationException("No level adapter is registered.");

    // Creates the level in the active scene (Play mode). Disposing the session removes it.
    public static ILevelSession Load(string levelId) => Adapter.Load(levelId);
    // Plays a level that a menu or tool already created. Disposing the session leaves it in place.
    public static ILevelSession Attach(Component level) => Adapter.Attach(level);
}
