using System;
using System.Linq;
using UnityEngine;

// Whole-level evidence uses real move and jump input, including the optional loop and finale.
public sealed class UpperLevelPhysicsPilot
{
    readonly ILevelSession level;
    // The required route in order; the optional cave is played by its own pilot.
    readonly LevelPlatform[] platforms;
    readonly float entrance;
    int next;
    bool entered;
    UpperRoutePhysicsPilot upper;
    FinalePhysicsPilot finale;
    public bool Complete => level.Run.Phase == RunPhase.Finished;
    public UpperLevelPhysicsPilot(ILevelSession level, bool includeCave = true)
    {
        this.level = level;
        platforms = level.Description.Segments.Where(segment => !segment.Optional).SelectMany(segment => segment.Platforms).ToArray();
        entrance = level.Description.Segment("cave").Entrance.x;
        entered = !includeCave;
    }
    public void Command()
    {
        var mika = level.Mika;
        if (level.Run.Retries != 0) throw new InvalidOperationException("Whole-level capture fell at " + mika.Position);
        if (!entered && mika.Position.x >= entrance - .6f)
        {
            level.Move(0);
            if (mika.Grounded && Mathf.Abs(mika.Velocity.x) < .1f) { entered = true; upper = new UpperRoutePhysicsPilot(level); }
            return;
        }
        if (upper != null && !upper.Complete) { upper.Command(); return; }
        if (level.Run.Checkpoint == 2 && finale == null) finale = new FinalePhysicsPilot(level);
        if (finale != null) { finale.Command(); return; }
        while (next < platforms.Length - 1 && mika.Position.x > platforms[next].Right) next++;
        var bank = platforms[next];
        // On the ascent's narrow banks Mika lets go in the air to land; the introduction is run through.
        bool overBank = mika.Position.x >= bank.Left + bank.Width / 2 && mika.Position.x < bank.Right - 1;
        float axis = !mika.Grounded && !bank.Name.StartsWith("Introduction") && overBank ? 0 : 1;
        // Stand on a lift until the next bank is within a jump.
        bool wait = bank.Moving && mika.Grounded && platforms[next + 1].Top.y - bank.Top.y > 1.8f;
        if (wait && mika.Position.x > bank.Right - 1.5f) axis = 0;
        level.Move(axis);
        if (mika.Grounded && !wait && next < platforms.Length - 1 && mika.Position.x >= bank.Right - .7f) level.PressJump();
    }
}
