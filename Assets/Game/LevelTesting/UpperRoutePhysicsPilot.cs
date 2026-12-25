using System.Collections.Generic;
using UnityEngine;

// Input pilot for the connected cave, shared by whole-level regression and capture.
public sealed class UpperRoutePhysicsPilot
{
    readonly ILevelSession level;
    readonly IReadOnlyList<LevelWaypoint> route;
    bool launched;
    int settle;
    public int Next { get; private set; }
    public bool Complete => Next >= route.Count;
    public UpperRoutePhysicsPilot(ILevelSession level) : this(level, level.Description.Segment("cave").Waypoints) { }
    public UpperRoutePhysicsPilot(ILevelSession level, IReadOnlyList<LevelWaypoint> route)
    {
        this.level = level;
        this.route = route;
    }
    public void Command()
    {
        if (Complete) { level.Move(0); return; }
        var mika = level.Mika;
        var target = route[Next].Ground + Vector2.up * .46f;
        if (mika.Grounded && Mathf.Abs(mika.Position.x - target.x) < .3f && Mathf.Abs(mika.Position.y - target.y) < .25f)
        {
            level.Move(0);
            if (++settle >= 8) { Next++; settle = 0; launched = false; }
            return;
        }
        level.Move(Mathf.Clamp((target.x - mika.Position.x) * 3, -1, 1));
        if (route[Next].Jump && !launched && mika.Grounded) { level.PressJump(); launched = true; }
    }
}
