using System.Collections.Generic;
using UnityEngine;

// Shared permanent contours for the level connection, water and checkpoint recovery.
public static class CaveRoute
{
    public const int EntranceIndex = 10, RejoinIndex = 39;
    public const float VerticalOffset = .045f, DeathFloor = -34;
    public static float Origin => MovementCourse.AscentPlatforms[EntranceIndex].x + MovementCourse.AscentPlatforms[EntranceIndex].z / 2 - 3.79f;
    public static Vector2 Entrance => ToCourse(new Vector2(2.6f, .52f));
    public static Vector2 Approach { get { var p = MovementCourse.AscentPlatforms[9]; return new Vector2(p.x, p.y + 1.27f); } }
    public static Vector2 Rejoin { get { var p = MovementCourse.AscentPlatforms[RejoinIndex]; return new Vector2(p.x, p.y + 1.27f); } }
    public static Vector2 ToLocal(Vector2 p) => p - new Vector2(Origin, VerticalOffset);
    public static Vector2 ToCourse(Vector2 p) => p + new Vector2(Origin, VerticalOffset);
    public static float RejoinLocal => Rejoin.x - Origin;
    public static Rect MaskBounds => new Rect(Origin - 44, -44, 334, 60);
    public static bool ReplacesAscent(int index) => index == 9 || index == 10 || index == 11 || index == 12 || index == 33 || index == 34 || index == 39;
    static Vector2[] Box(float x, float y, float width, float height) => new[] { new Vector2(x, y), new Vector2(x + width, y), new Vector2(x + width, y + height), new Vector2(x, y + height) };
    // These are shore envelopes, not the shape of the stairs through the air.
    public static readonly Vector2[][] ShoreOpenings ={
        new[]{new Vector2(-5.6f,-2.8f),new Vector2(12,-2.8f),new Vector2(13.4f,-4.8f),new Vector2(22,-8),
            new Vector2(22,-44),new Vector2(-18,-44),new Vector2(-18,-8),new Vector2(-7.7f,-5.1f)},
        // The river runs on until it meets the exit shore's rock, so no open gap shows beside it.
        new[]{new Vector2(185,-2.8f),new Vector2(247.6f,-2.8f),new Vector2(249.2f,-6),new Vector2(249.3f,-44),new Vector2(183,-44),new Vector2(183,-6)}};
    // Only recovery solids intersecting the actual entrance/exit air are carved.
    public static readonly Vector2[][] Openings = { Box(3.8f, -12, 9, 12), Box(185, -14, 50.6f, 17.5f) };
    public static bool InOpening(Vector2 local) { foreach (var p in ShoreOpenings) if (Contains(p, local)) return true; return false; }
    public static bool InAir(Vector2 local) { foreach (var p in Openings) if (Contains(p, local)) return true; return false; }
    public static bool IsDry(Vector2 course)
    {
        var p = ToLocal(course);
        if (InAir(p)) return true;
        return InOpening(p) || p.x >= 10 && p.x <= 205.8f && p.y > DeathFloor - 1 && p.y < Ceiling(p.x);
    }
    public static float Ceiling(float x)
    {
        if (x < 18) return -8.6f;
        // The first hall leaves room for a full jump from the boulder (roof raised by about one unit).
        if (x < 34) return Mathf.Lerp(Mathf.Lerp(-8.6f, -7.1f, Mathf.InverseLerp(18, 24, x)), -6.9f, Mathf.InverseLerp(24, 34, x));
        // The roof opens over the fountain, drops across the deep cleft, and
        // rises with the channel towards the far bank. Keep rock above the roof.
        var bay = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(34, 46, x));
        var fissure = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(58, 86, x));
        var climb = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(107, 174, x));
        float bed = -6.9f + 1.35f * bay - 7.6f * fissure + 7.3f * climb;
        float erosion = (.43f * Mathf.Sin(x * .27f) + .19f * Mathf.Sin(x * .81f)) * bay;
        // Near the exit the roof thins, but stays a third of a metre thick under the riverbed.
        return Mathf.Lerp(bed + erosion, -4.95f, Mathf.InverseLerp(178, 183, x));
    }
    // River contact starts the water sequence once Mika's sole (her centre is passed in) reaches the
    // water surface. Below the riverbed only the cave and its shore openings are dry, so a sample
    // deeper than the river outside them (a fast fall, or the first sample after a respawn) is in the
    // river too. A millimetre covers the rounding of a sole placed exactly on the water.
    public static bool TouchesRiver(Vector2 previous, Vector2 current)
    {
        const float half = MovementCourse.CatHeight / 2;
        const float touching = WaterRecovery.SurfaceY + half + .001f;
        bool InRiver(Vector2 p) => p.y < touching && !InOpening(ToLocal(p - Vector2.up * half)) && (p.y > -4.4f || !IsDry(p));
        if (InRiver(previous)) return true;
        if (previous.y >= touching && current.y < touching)
        {
            var crossing = Vector2.Lerp(previous, current, (touching - previous.y) / (current.y - previous.y));
            if (!InOpening(ToLocal(crossing - Vector2.up * half))) return true;
        }
        return InRiver(current);
    }
    // Out of bounds only: below the cave's floor, or below the river where there is no cave. River
    // contact is the water sequence's job, so an invulnerable cat standing on the river stays there.
    public static bool ShouldRecover(Vector2 previous, Vector2 current)
    {
        return current.y < (IsDry(current) ? DeathFloor + VerticalOffset : -7);
    }
    public static bool WaterRemoved(Vector2 local)
    {
        if (InOpening(local)) return true;
        // The rock overhang hides the river behind the recessed entrance wall.
        if (local.x >= 8 && local.x <= 22 && local.y < -.8f) return true;
        // Never below the cave roof: where the roof thins near the exit, no river shows in the cave air.
        // The margin inside the roof covers the coarse mask's soft edge without opening the riverbed.
        if (local.x > 22 && local.x < 186 &&
            local.y < Mathf.Min(Ceiling(local.x) + .45f, CaveTerrainLayout.RiverbedSurface(local.x) - .08f)) return true;
        // The lower render boundary lies inside the permanent solid riverbed, never in open air.
        return local.y < -5.2f;
    }
    public static bool Contains(Vector2[] polygon, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            var a = polygon[i]; var b = polygon[j];
            if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        return inside;
    }
    public static Texture2D CreateMask(bool readable = false)
    {
        var result = new Texture2D(4096, 256, TextureFormat.RGBA32, false, true) { name = "Permanent level cave contours", wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[result.width * result.height]; var b = MaskBounds;
        for (int y = 0; y < result.height; y++)
            for (int x = 0; x < result.width; x++)
            {
                var p = new Vector2(b.x + (x + .5f) / result.width * b.width, b.y + (y + .5f) / result.height * b.height); var local = ToLocal(p);
                pixels[y * result.width + x] = new Color32(WaterRemoved(local) ? (byte)255 : (byte)0, IsDry(p) ? (byte)255 : (byte)0, InAir(local) ? (byte)255 : (byte)0, 255);
            }
        result.SetPixels32(pixels); result.Apply(false, !readable); return result;
    }
}
