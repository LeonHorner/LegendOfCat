using System.Linq;
using UnityEngine;

// Fast-player input for the shortcut race, the same on both routes: hold right the whole way and
// press jump at fixed takeoff points, like a practised player. Nothing is decided in flight. On the
// surface the bank 31 lift is timed like a player would: stand on it until it has risen enough for
// the jump up to bank 32, then jump at once.
public sealed class SpeedRunPilot
{
    // Course x of each surface takeoff from the bank 10 lip to bank 39, searched so that every jump
    // lands on the next bank at full speed (two banks are crossed by running off their edge).
    public static readonly float[] SurfaceTakeoffs = { 520.9f, 552.2f, 560.4f, 574.5f, 594.1f, 600.9f,
        606.7f, 621.3f, 633.5f, 642.3f, 647.71f, 672.9f, 684.7f, 709.1f, 722.9f, 730.5f, 745.5f };
    // The highest step up from the lift to bank 32 that a full jump clears (2.45 fails).
    public const float LiftLeaveRise = 2.3f;
    // Local cave x of each takeoff: boulder, the fountain bed's lip, four waterfall shelves and the
    // bank, six seep shelves, daylight hollow.
    public static readonly float[] CaveTakeoffs = { 24.3f, 63.75f, 80.65f, 87.65f, 94.05f, 100.65f, 107.45f,
        145f, 151.25f, 157.75f, 164.05f, 172.25f, 178.25f, 195.9f };
    readonly ILevelSession level;
    readonly float[] takeoffs;
    readonly LevelPlatform lift, nextBank;
    int next;
    public int Jumps => next;
    public static SpeedRunPilot Surface(ILevelSession level) => new SpeedRunPilot(level, SurfaceTakeoffs, true);
    public static SpeedRunPilot Cave(ILevelSession level)
    {
        // The cave entrance is at local x 2.6.
        float origin = level.Description.Segment("cave").Entrance.x - 2.6f;
        return new SpeedRunPilot(level, CaveTakeoffs.Select(x => origin + x).ToArray(), false);
    }
    public SpeedRunPilot(ILevelSession level, float[] courseTakeoffs, bool surface)
    {
        this.level = level;
        takeoffs = courseTakeoffs;
        nextBank = level.Description.Platform("Ascent bank 32");
        if (surface) lift = level.Description.Platform("Ascent bank 31");
    }
    public void Command()
    {
        var mika = level.Mika;
        // Nothing else is under her between banks 30 and 32.
        if (lift != null && mika.Grounded && Mathf.Abs(mika.Position.x - lift.Top.x) < lift.Width / 2 + .3f)
        {
            bool ready = nextBank.Top.y - mika.Sole <= LiftLeaveRise;
            level.Move(ready ? 1 : 0);
            if (ready) level.PressJump();
            return;
        }
        level.Move(1);
        // Coyote time and the jump buffer cover a step either side of the takeoff point.
        if (next < takeoffs.Length && mika.Position.x >= takeoffs[next])
        {
            level.PressJump();
            next++;
        }
    }
}
