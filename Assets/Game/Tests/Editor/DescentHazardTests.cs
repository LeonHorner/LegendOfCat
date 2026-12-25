using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class DescentHazardTests
{
    static Type Route => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("CaveRoute")).First(t => t != null);
    static float Origin => (float)Route.GetProperty("Origin").GetValue(null);
    static bool OutOfBounds(Vector2 a, Vector2 b) => (bool)Route.GetMethod("ShouldRecover").Invoke(null, new object[] { a, b });
    static bool River(Vector2 a, Vector2 b) => (bool)Route.GetMethod("TouchesRiver").Invoke(null, new object[] { a, b });
    // Caught either by the water sequence or by the out-of-bounds retry.
    static bool Recover(Vector2 a, Vector2 b) => River(a, b) || OutOfBounds(a, b);
    [Test]
    public void AnInvulnerableCatStandingOnTheRiverIsNotOutOfBounds()
    {
        // Standing on the surface (sole at -3.25), Mika touches the river: the water sequence
        // would take a vulnerable cat, but the out-of-bounds retry must not take an invulnerable one.
        foreach (float x in new[] { -30f, 28, 150 })
        {
            var standing = new Vector2(Origin + x, -3.25f + .45f);
            Assert.That(River(standing, standing), Is.True, "River at " + x);
            Assert.That(OutOfBounds(standing, standing), Is.False, "Standing on the river at " + x + " is not out of bounds.");
        }
    }
    [Test]
    public void TheWaterSequenceStartsWhenMikasSoleReachesTheWaterNotAbove()
    {
        var types = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("WaterRecovery")).First(t => t != null).Assembly;
        float surface = (float)types.GetType("WaterRecovery").GetField("SurfaceY").GetValue(null);
        float half = (float)types.GetType("MovementCourse").GetField("CatHeight").GetValue(null) / 2;
        foreach (float x in new[] { -30f, 28, 150 })
        {
            Vector2 Sole(float aboveWater) => new Vector2(Origin + x, surface + aboveWater + half);
            Assert.That(River(Sole(.05f), Sole(.05f)), Is.False, "Five centimetres above the water at " + x);
            Assert.That(River(Sole(.5f), Sole(.05f)), Is.False, "Falling towards the water at " + x);
            Assert.That(River(Sole(0), Sole(0)), Is.True, "Touching the water at " + x);
            Assert.That(River(Sole(.05f), Sole(0)), Is.True, "Reaching the water at " + x);
        }
    }
    [Test]
    public void ADeepFirstSampleBelowTheRiverStartsTheWaterSequence()
    {
        // After a respawn the previous sample is the current one: a cat placed deep below the river
        // must still meet the water, not skip straight to a retry.
        foreach (float x in new[] { -30f, -100, 320 })
        {
            var deep = new Vector2(Origin + x, -8);
            Assert.That(River(deep, deep), Is.True, "Deep below the river at " + x);
        }
        // Inside the cave the same depth is dry air.
        var hall = new Vector2(Origin + 44, -11);
        Assert.That(River(hall, hall), Is.False);
    }
    [Test]
    public void FeetEnteringTheRiverRecoverBeforeTheBodyCanRestOnTheRiverbed()
    {
        Assert.That(Recover(new Vector2(Origin + 28, -2.5f), new Vector2(Origin + 28, -2.95f)), Is.True);
        Assert.That(Recover(new Vector2(Origin + 7, -2.5f), new Vector2(Origin + 7, -2.95f)), Is.False);
    }
    [Test]
    public void EntryAirDoesNotGrantWaterImmunityAboveThePassage()
    {
        Assert.That(Recover(new Vector2(Origin + 12.4f, -7.6f), new Vector2(Origin + 12.4f, -8.1f)), Is.False);
        Assert.That(Recover(new Vector2(Origin + 12.4f, -2.5f), new Vector2(Origin + 12.4f, -3)), Is.True);
    }
    [Test]
    public void MainWaterCannotBeBypassedByFallingIntoTheCaveBelow()
    {
        foreach (float x in new[] { -20f, -10, 28, 55, 95, 150, 180, 250, 320, 350 })
        {
            var before = new Vector2(Origin + x, -2.9f);
            Assert.That(Recover(before, new Vector2(before.x, -3.3f)), Is.True, "Main water at " + x);
            Assert.That(Recover(before, new Vector2(before.x, -20)), Is.True, "A fast fall must cross the water first.");
        }
    }
    [Test]
    public void OnlyTheTwoAuthoredShoreOpeningsPermitCrossingTheSurface()
    {
        foreach (float x in new[] { 7.5f, 202 })
            Assert.That(Recover(new Vector2(Origin + x, -2.9f), new Vector2(Origin + x, -3.3f)), Is.False);
        Assert.That(Recover(new Vector2(Origin + 28, -2.9f), new Vector2(Origin + 28, -3.3f)), Is.True);
        Assert.That(Recover(new Vector2(Origin, -11), new Vector2(Origin, -12)), Is.False);
        Assert.That(Recover(new Vector2(Origin, -33), new Vector2(Origin, -35)), Is.True);
        Assert.That(Recover(new Vector2(Origin - 100, -6), new Vector2(Origin - 100, -8)), Is.True);
    }
    [Test]
    public void CoverageMaskAndHazardsUseTheSameTwoDimensionalContours()
    {
        var mask = (Texture2D)Route.GetMethod("CreateMask").Invoke(null, new object[] { true });
        var bounds = (Rect)Route.GetProperty("MaskBounds").GetValue(null);
        try
        {
            foreach (var p in new[] { new Vector2(0, -3.1f), new Vector2(7.5f, -3.1f), new Vector2(28, -3.1f), new Vector2(40, -3.1f), new Vector2(93, -18) })
            {
                bool dry = (bool)Route.GetMethod("WaterRemoved").Invoke(null, new object[] { p - new Vector2(0, .045f) });
                int x = Mathf.Clamp((int)((p.x + Origin - bounds.xMin) / bounds.width * mask.width), 0, mask.width - 1);
                int y = Mathf.Clamp((int)((p.y - bounds.yMin) / bounds.height * mask.height), 0, mask.height - 1);
                Assert.That(mask.GetPixel(x, y).r > .5f, Is.EqualTo(dry), "Coverage at " + p);
                bool air = (bool)Route.GetMethod("InAir").Invoke(null, new object[] { p - new Vector2(0, .045f) });
                Assert.That(mask.GetPixel(x, y).b > .5f, Is.EqualTo(air), "Recovery-air coverage at " + p);
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(mask); }
    }
}
