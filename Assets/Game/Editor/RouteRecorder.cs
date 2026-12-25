using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Records the routes that RouteReplayTests replays: pilots play the real level and their input is
// written to the test fixtures. Run it from the menu or in batch mode with
// -executeMethod RouteRecorder.Record after an intentional change of a route or of the movement.
public static class RouteRecorder
{
    const string Folder = "Assets/Game/Tests/Editor/Fixtures/Routes/", Pending = "RouteRecorder";

    [MenuItem("LegendOfCat/Golden River/Record route replays")]
    public static void Record()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool(Pending, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Install() => EditorApplication.playModeStateChanged += StateChanged;

    static void StateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
        SessionState.SetBool(Pending, false);
        int result = 0;
        try { RecordAll(); }
        catch (Exception error) { Debug.LogException(error); result = 1; }
        if (Application.isBatchMode) EditorApplication.Exit(result);
        else EditorApplication.ExitPlaymode();
    }

    static void RecordAll()
    {
        using (var level = LevelTesting.Load("golden-river"))
        {
            // The whole required route, played calmly.
            Save("main-route", RouteRun.Record(level, "approach", "finale", session => new UpperLevelPhysicsPilot(session, false).Command));
            // The surface above the cave at full speed, like a practised player.
            Save("upper-route", RouteRun.Record(level, "upper route", "upper route", session => SpeedRunPilot.Surface(session).Command));
            Save("cave-with-river-shell", RouteRun.Record(level, "cave", "cave", session => new UpperRoutePhysicsPilot(session, ShellRoute(session)).Command));
            Save("finale", RouteRun.Record(level, "finale", "finale", session => new FinalePhysicsPilot(session).Command));
        }
        AssetDatabase.Refresh();
    }

    static void Save(string name, RouteRecording recording)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder + name + ".txt", "# Written by RouteRecorder. Record it again instead of editing it.\n" + recording);
        Debug.Log("Recorded " + name + ": " + string.Join(", ", recording.Expected.Select(reached => reached.Name + " at step " + reached.Step))
            + "; " + recording.Inputs.Count + " inputs.");
    }

    // The way through the cave with a drop off the third waterfall shelf to the river shell in the
    // lake, and back up through the cleft to the takeoff for the first shelf.
    static IReadOnlyList<LevelWaypoint> ShellRoute(ILevelSession level)
    {
        var cave = level.Description.Segment("cave");
        var shell = level.Description.Curiosities.First(curiosity => curiosity.Id == "river-shell").Position;
        int first = cave.Waypoints.ToList().FindIndex(point => point.Jump && point.Ground.x > cave.Platforms[1].Left);
        int drop = cave.Waypoints.ToList().FindIndex(point => point.Ground.x > cave.Platforms[6].Left);
        var route = cave.Waypoints.Take(drop + 1).ToList();
        // The shell floats .42 above the lake bed.
        route.Add(new LevelWaypoint(shell + Vector2.down * .42f, false));
        route.Add(new LevelWaypoint(CaveRoute.ToCourse(new Vector2(69, CaveTerrainLayout.AlongFace(CaveTerrainLayout.BedCrest, 69))), false));
        route.Add(new LevelWaypoint(CaveRoute.ToCourse(new Vector2(67.1f, -18)), true));
        route.Add(new LevelWaypoint(CaveRoute.ToCourse(new Vector2(65.1f, -16.3f)), true));
        route.Add(new LevelWaypoint(cave.Waypoints[first - 1].Ground, true));
        route.AddRange(cave.Waypoints.Skip(first));
        return route;
    }
}
