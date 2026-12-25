using NUnit.Framework;
using UnityEngine;

// Reference values for how Mika's movement feels. An intentional tuning change updates the value here
// in the same pull request and explains it; any other change must leave these tests passing.
public sealed class MovementMetricsTests
{
    const float GroundEnd = 30;
    IMikaSession session;

    [SetUp]
    public void StandOnLevelGround()
    {
        session = LevelTesting.LoadGround(new Rect(-10, -1, GroundEnd + 10, 1));
        session.PlaceMika(new Vector2(0, .46f));
        for (int step = 0; step < 10; step++) session.Step();
        Assert.That(session.Mika.Grounded, Is.True, "Mika must stand on the ground first.");
    }

    [TearDown] public void Leave() => session.Dispose();

    // About 2% of the held jump: the highest step of Level 1 leaves only a few percent beyond the reserve.
    [TestCase(true, 2.28f, .05f, TestName = "HeldJumpHeight")]
    // About 5%: a tap must stay the same small, controlled hop.
    [TestCase(false, .368f, .02f, TestName = "ShortJumpHeight")]
    public void JumpHeight(bool held, float expected, float tolerance) =>
        Assert.That(JumpArc.Measure(session, held).Height, Is.EqualTo(expected).Within(tolerance));

    // Within one physics step at full speed (0.14), because landing is only noticed once per step.
    [TestCase(true, 5.46f, TestName = "HeldJumpDistanceAtFullSpeed")]
    [TestCase(false, 2.24f, TestName = "ShortJumpDistanceAtFullSpeed")]
    public void JumpDistance(bool held, float expected) =>
        Assert.That(JumpArc.Measure(session, held).Distance, Is.EqualTo(expected).Within(.15f));

    // About 2%: a smaller difference is not noticeable.
    [Test]
    public void TopSpeed() => Assert.That(RunAtTopSpeed(), Is.EqualTo(7).Within(.14f));

    // Starting must feel immediate; one step of tolerance.
    [Test]
    public void TimeToTopSpeed()
    {
        float topSpeed = RunAtTopSpeed();
        session.Move(0);
        for (int step = 0; step < 50; step++) session.Step();
        Assert.That(session.Mika.Velocity.x, Is.Zero, "Mika must start from rest.");
        session.Move(1);
        int steps = 0;
        while (session.Mika.Velocity.x < topSpeed - .01f && steps < 100) { session.Step(); steps++; }
        Assert.That(steps * session.StepSeconds, Is.EqualTo(.14f).Within(.021f));
    }

    float RunAtTopSpeed()
    {
        session.Move(1);
        for (int step = 0; step < 50; step++) session.Step();
        return session.Mika.Velocity.x;
    }

    // Landing on narrow banks depends on a short, predictable stop: a tenth of Mika's width.
    [Test]
    public void StoppingDistanceFromTopSpeed()
    {
        session.Move(1);
        for (int step = 0; step < 20; step++) session.Step();
        float start = session.Mika.Position.x;
        session.Move(0);
        for (int step = 0; step < 50; step++) session.Step();
        Assert.That(session.Mika.Velocity.x, Is.Zero);
        Assert.That(session.Mika.Position.x - start, Is.EqualTo(.24f).Within(.09f));
    }

    // Coyote time is 0.10 s, five steps. The fifth lies on the boundary itself, where rounding decides,
    // so the steps on both sides of it are tested.
    [TestCase(4, true)]
    [TestCase(6, false)]
    public void JumpAfterLeavingAnEdge(int stepInAir, bool jumps)
    {
        session.PlaceMika(new Vector2(GroundEnd - 5, .46f));
        session.Move(1);
        int steps = 0;
        do { session.Step(); steps++; } while (session.Mika.Grounded && steps < 200);
        Assert.That(session.Mika.Position.x, Is.GreaterThan(GroundEnd), "Mika must have run off the edge.");
        // The loop ended with the first step in the air.
        for (int step = 2; step < stepInAir; step++) session.Step();
        session.PressJump();
        session.Step();
        Assert.That(session.Mika.Velocity.y > 0, Is.EqualTo(jumps));
    }

    // The jump buffer is 0.12 s, six steps with the press before the first. The seventh lies on the
    // boundary itself, where rounding decides.
    [TestCase(6, true)]
    [TestCase(8, false)]
    public void JumpPressedBeforeLanding(int stepsToLanding, bool jumps)
    {
        var start = new Vector2(0, 2.5f);
        session.PlaceMika(start);
        int landing = 0;
        do { session.Step(); landing++; } while (!session.Mika.Grounded && landing < 200);
        Assert.That(landing, Is.InRange(10, 199), "Mika must fall long enough and land.");
        session.PlaceMika(start);
        for (int step = 0; step < landing - stepsToLanding; step++) session.Step();
        session.PressJump();
        for (int step = 0; step < stepsToLanding; step++) session.Step();
        Assert.That(session.Mika.Velocity.y > 0, Is.EqualTo(jumps));
    }
}
