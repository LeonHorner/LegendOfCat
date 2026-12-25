using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// One jump at full speed over level ground, measured from takeoff until Mika is back at the same height.
sealed class JumpArc
{
    // Offsets from the takeoff point, one per step.
    readonly List<Vector2> points = new List<Vector2> { Vector2.zero };
    public float Height { get; private set; }
    public float Distance => points[points.Count - 1].x;

    // Mika must stand still with room to run and land on her right.
    public static JumpArc Measure(IMikaSession session, bool held)
    {
        session.Move(1);
        for (int step = 0; step < 20; step++) session.Step();
        Assert.That(session.Mika.Grounded, Is.True, "The jump must start from the ground.");
        var arc = new JumpArc();
        float x = session.Mika.Position.x, sole = session.Mika.Sole;
        session.PressJump();
        if (!held) session.ReleaseJump();
        do
        {
            session.Step();
            var point = new Vector2(session.Mika.Position.x - x, session.Mika.Sole - sole);
            arc.points.Add(point);
            arc.Height = Mathf.Max(arc.Height, point.y);
            Assert.That(arc.points.Count, Is.LessThan(200), "Mika must land again.");
        } while (session.Mika.Velocity.y > 0 || arc.points[arc.points.Count - 1].y > .01f);
        return arc;
    }

    // How far Mika gets before she sinks below a landing this much higher; negative when it is too high.
    // A lower landing counts as level, although Mika gets further.
    public float Reach(float rise)
    {
        rise = Mathf.Max(rise, 0);
        if (rise > Height) return -1;
        for (int i = points.Count - 1; i > 0; i--)
            if (points[i - 1].y >= rise)
                return Mathf.Lerp(points[i - 1].x, points[i].x, Mathf.InverseLerp(points[i - 1].y, points[i].y, rise));
        return 0;
    }
}
