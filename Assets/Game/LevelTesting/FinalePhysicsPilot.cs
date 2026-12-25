using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Plays the finale with real move and jump input: no teleports or velocity writes.
public sealed class FinalePhysicsPilot
{
    public int Current = -1;
    readonly ILevelSession level;
    readonly IReadOnlyList<LevelPlatform> route;
    readonly float finish;
    readonly Vector3 overlook;
    public FinalePhysicsPilot(ILevelSession level)
    {
        this.level = level;
        route = level.Description.Segment("finale").Platforms;
        finish = level.Description.Finish.x;
        var spawn = level.Description.Checkpoints.Last().Spawn;
        overlook = new Vector3(spawn.x, spawn.y - .52f, 16);
    }
    // Center x, top y and width of a bank now; -1 is the overlook the finale starts from.
    Vector3 Surface(int index) => index < 0 ? overlook : new Vector3(route[index].Top.x, route[index].Top.y, route[index].Width);
    public void Command()
    {
        var mika = level.Mika;
        var position = mika.Position;
        int next = Current + 1;
        if (next < route.Count)
        {
            var target = Surface(next);
            if (mika.Grounded && Mathf.Abs(position.y - (target.y + .45f)) < .22f && Mathf.Abs(position.x - target.x) < target.z / 2 + .2f)
            {
                if (Mathf.Abs(position.x - target.x) > .35f)
                {
                    level.Move(Mathf.Sign(target.x - position.x));
                    return;
                }
                Current++; next++;
            }
        }
        if (next >= route.Count) { level.Move(position.x < finish ? 1 : 0); return; }
        var from = Surface(Current); var to = Surface(next);
        float direction = Mathf.Sign(to.x - from.x);
        float axis = mika.Grounded ? direction : Mathf.Abs(position.x - to.x) < .35f ? 0 : Mathf.Sign(to.x - position.x);
        bool nearEdge = direction * (position.x - from.x) >= from.z / 2 - .8f;
        bool waiting = to.y - from.y > 1.8f;
        if (mika.Grounded && nearEdge && waiting) axis = 0;
        level.Move(axis);
        bool blocked = axis > 0 && mika.BlockedRight || axis < 0 && mika.BlockedLeft;
        if (mika.Grounded && !waiting && (blocked || nearEdge)) level.PressJump();
    }
    public override string ToString() => Current + " from=" + Surface(Current) + " to=" + Surface(Mathf.Min(Current + 1, route.Count - 1));
}
