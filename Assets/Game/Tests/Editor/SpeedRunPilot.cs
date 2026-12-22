using System;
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
    readonly Component cat;
    readonly object motion;
    readonly Rigidbody2D body;
    readonly float[] takeoffs;
    readonly Component lift;
    readonly Vector3 liftBank, nextBank;
    int next;
    public int Jumps => next;
    public static SpeedRunPilot Surface(Component course) => new SpeedRunPilot(course, SurfaceTakeoffs, true);
    public static SpeedRunPilot Cave(Component course)
    {
        float origin = (float)course.GetType().Assembly.GetType("CaveRoute").GetProperty("Origin").GetValue(null);
        return new SpeedRunPilot(course, Array.ConvertAll(CaveTakeoffs, x => origin + x), false);
    }
    public SpeedRunPilot(Component course, float[] courseTakeoffs, bool surface)
    {
        cat = (Component)course.GetType().GetProperty("Cat").GetValue(course);
        motion = cat.GetType().GetField("Motion").GetValue(cat);
        body = cat.GetComponent<Rigidbody2D>();
        takeoffs = courseTakeoffs;
        var ascent = (Vector3[])course.GetType().GetField("AscentPlatforms").GetValue(null);
        liftBank = ascent[31]; nextBank = ascent[32];
        if (surface)
            foreach (var support in course.GetComponentsInChildren(course.GetType().Assembly.GetType("MovingSupport")))
                if (Mathf.Abs(support.transform.localPosition.x - liftBank.x) < 2) lift = support;
    }
    public void Command()
    {
        bool grounded = (bool)cat.GetType().GetProperty("Grounded").GetValue(cat);
        // Nothing else is under her between banks 30 and 32.
        if (lift && grounded && Mathf.Abs(body.position.x - lift.transform.position.x) < liftBank.z / 2 + .3f) {
            float sole = cat.GetComponent<BoxCollider2D>().bounds.min.y;
            bool ready = nextBank.y + .75f - sole <= LiftLeaveRise;
            motion.GetType().GetMethod("SetMove").Invoke(motion, new object[] { ready ? 1f : 0f });
            if (ready) cat.GetType().GetMethod("PressJump").Invoke(cat, null);
            return;
        }
        motion.GetType().GetMethod("SetMove").Invoke(motion, new object[] { 1f });
        // Coyote time and the jump buffer cover a step either side of the takeoff point.
        if (next < takeoffs.Length && body.position.x >= takeoffs[next]) {
            cat.GetType().GetMethod("PressJump").Invoke(cat, null);
            next++;
        }
    }
}
