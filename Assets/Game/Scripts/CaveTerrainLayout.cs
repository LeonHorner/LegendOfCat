using System.Collections.Generic;
using UnityEngine;

// One authored solid contour supplies both the visible rock and static collision.
public static class CaveTerrainLayout
{
    public const float Bottom = -42, CatchHeight = -26.5f;
    public sealed class Section
    {
        public readonly string Name;
        public readonly Vector2[] Outline;
        public readonly Vector3[] Treads;
        // The drawn stone body, where it differs from the collision outline.
        public Vector2[] VisualOutline;
        internal TerrainArtProfile Shelf;
        internal Rect ArtFrame;
        public Section(string name, Vector2[] outline, params Vector3[] treads) { Name = name; Outline = outline; Treads = treads; }
    }
    public static readonly Vector3[] Floors ={
        // From the level lip of the descending fountain bed, a running jump crosses to shorter shelves.
        new Vector3(68,-15,4.9f),
        new Vector3(74,-16.6f,3), new Vector3(77,-18.5f,4),
        // Four precise shelves cross the waterfall. A miss drops onto the catch and costs a climb back.
        new Vector3(85.2f,-19.9f,2.8f), new Vector3(92,-19.9f,2.4f),
        new Vector3(97.8f,-18.6f,3.2f), new Vector3(104.8f,-18.6f,3),
        // The spillway path is a short level breather.
        new Vector3(111.6f,-18.7f,6), new Vector3(119.1f,-17.35f,6.5f),
        new Vector3(127,-15.95f,3.6f), new Vector3(132,-16.05f,7.2f),
        new Vector3(141,-16.1f,4.4f),
        // Six varied seep shelves climb to daylight over two separate gullies.
        new Vector3(148.8f,-14.8f,2.8f), new Vector3(155.7f,-14.8f,2.4f),
        new Vector3(161.4f,-13.3f,3), new Vector3(168,-12.6f,4.6f),
        new Vector3(176,-11.1f,2.6f), new Vector3(181.4f,-9.6f,2.8f),
        new Vector3(187,-8.14f,5.6f), new Vector3(193.4f,-9.7f,3.8f),
        new Vector3(198.4f,-8.14f,4), new Vector3(204.18f,-6.65f,1.8f),
        new Vector3(214,-3.5f,3.6f), new Vector3(219,-2.15f,3.7f),
        new Vector3(223.6f,-.85f,2), new Vector3(235.69f,5.205f,10)
    };
    // Below the waterfall shelves the catch lies at least 2.9 m under every shelf in jumping
    // reach, so the shelves are the only way on: a miss lands on the catch or in the lake and
    // costs the walk back up through the cleft and the climb to the bed's lip.
    public static readonly Vector3[] Recovery ={new Vector3(96.1f,CatchHeight,7.9f),new Vector3(91.9f,-25.2f,2.1f),
        new Vector3(86.6f,-24.3f,3.9f),new Vector3(80.5f,-23.2f,4.5f)};
    // The bank edge rounds over into a short drop: only a deliberate drop finds the cave.
    // Rounded convex corners are circular arcs (knot z is the radius; keep each arc's tangent
    // shorter than half of both neighbouring segments, or it shrinks).
    static readonly Vector3 EntranceEdge = new Vector3(3.5f, -.045f, 1.16f);
    public static readonly Vector2[] LeftShore = RoundWetShore(RoundedEdge(new[]{new Vector3(-2.65f,-.045f),EntranceEdge,
        new Vector3(3.58f,-1.72f,-.12f),new Vector3(5,-2.2f)}, 0), new[]{
        new Vector2(8,-3.95f), new Vector2(12,-6.95f), new Vector2(16,-9.57f),
        new Vector2(18.5f,-11.46f), new Vector2(19.7f,-12), new Vector2(20.34f,-12),new Vector2(20.34f,Bottom),new Vector2(-14,Bottom),
        new Vector2(-14,-7),new Vector2(-11.8f,-6.4f),new Vector2(-10.6f,-5.9f),new Vector2(-10.1f,-5.4f),
        new Vector2(-9.7f,-5.3f),new Vector2(-9.1f,-4.9f),new Vector2(-8.9f,-4.4f),new Vector2(-8.2f,-4.2f),
        new Vector2(-8,-3.7f),new Vector2(-7.3f,-3.6f),new Vector2(-7.1f,-3.05f),new Vector2(-6.6f,-2.85f),
        new Vector2(-6.4f,-2.6f),new Vector2(-5.8f,-2.55f),new Vector2(-5.5f,-2.1f),new Vector2(-4.2f,-1.45f),new Vector2(-3.3f,-.7f)});
    static Vector2[] RoundWetShore(Vector2[] top, Vector2[] rest)
    {
        var source = new List<Vector2>(top); source.AddRange(rest);
        return RoundWetShore(source.ToArray());
    }
    static Vector2[] RoundWetShore(Vector2[] source)
    {
        var result = new List<Vector2>(); bool wet = false;
        for (int i = 0; i < source.Length; i++)
        {
            if (source[i] == new Vector2(-14, -7)) { wet = true; result.Add(source[i]); continue; }
            if (!wet || i == source.Length - 1) { result.Add(source[i]); continue; }
            var start = Vector2.Lerp(source[i - 1], source[i], .65f); var end = Vector2.Lerp(source[i], source[i + 1], .35f);
            for (int sample = 0; sample <= 5; sample++) { float t = sample / 5f; result.Add((1 - t) * (1 - t) * start + 2 * (1 - t) * t * source[i] + t * t * end); }
        }
        return result.ToArray();
    }
    public const float ApproachRiseStart = -5.86f, ApproachRiseEnd = -2.65f;
    public static float ApproachHeight(float x) => Mathf.Lerp(-1.245f, -.045f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(ApproachRiseStart, ApproachRiseEnd, x)));
    static Section ApproachShore()
    {
        var platform = MovementCourse.AscentPlatforms[9];
        float left = platform.x - platform.z / 2 - CaveRoute.Origin;
        const float floor = -1.245f;
        var outline = new List<Vector2> { new Vector2(left + .12f, floor) };
        for (int i = 0; i <= 24; i++) { float x = Mathf.Lerp(ApproachRiseStart, ApproachRiseEnd, i / 24f); outline.Add(new Vector2(x, ApproachHeight(x))); }
        // The painted bank's rounded end owns the silhouette; the plain stone body stays tucked
        // behind it so no flat slab shows past the boulders.
        outline.AddRange(new[]{new Vector2(-2.2f,-.045f),new Vector2(-2.2f,Bottom),new Vector2(left+.75f,Bottom),
            new Vector2(left+.75f,-4.8f),new Vector2(left+.85f,-3.5f),new Vector2(left+.7f,-2.6f),new Vector2(left+.45f,-1.75f),new Vector2(left+.2f,-1.36f)});
        // Collision keeps the bank's full length; the drawn stone's top corner tucks in under the
        // painted bank's rounded end, so no corner of it pokes out past the turf.
        // Below that, an angular rock face carries the bank's rounded end down to the water.
        var visual = new List<Vector2>(outline);
        visual.RemoveRange(visual.Count - 5, 5);
        visual[0] = new Vector2(left + .62f, floor - .02f);
        visual.AddRange(new[]{new Vector2(left+.6f,-4.8f),new Vector2(left+.15f,-4.2f),new Vector2(left+.25f,-3.6f),new Vector2(left+.05f,-3f),
            new Vector2(left+.2f,-2.5f),new Vector2(left+.12f,-2f),new Vector2(left+.32f,-1.6f)});
        return new Section("Connected approach shore", outline.ToArray(), new Vector3(left + .12f, floor, ApproachRiseStart - left - .12f)) { VisualOutline = visual.ToArray() };
    }
    public static float RiverbedSurface(float x) => -4.45f + .16f * Mathf.Sin(x * 2.7f) + .07f * Mathf.Sin(x * 5.9f);
    // Quadratic fillets preserve the authored endpoints and round changes of direction.
    public static Vector2[] RoundedEdge(Vector2[] knots, float radius)
    {
        var edge = new List<Vector2> { knots[0] };
        for (int i = 1; i < knots.Length - 1; i++)
        {
            var p = knots[i];
            var incoming = p - knots[i - 1];
            var outgoing = knots[i + 1] - p;
            float cut = Mathf.Min(radius, .38f * Mathf.Min(incoming.magnitude, outgoing.magnitude));
            var start = p - incoming.normalized * cut;
            var end = p + outgoing.normalized * cut;
            for (int k = 0; k <= 4; k++)
            {
                float t = k * .25f;
                edge.Add(Vector2.Lerp(Vector2.Lerp(start, p, t), Vector2.Lerp(p, end, t), t));
            }
        }
        edge.Add(knots[knots.Length - 1]);
        return edge.ToArray();
    }
    // Per-knot rounding: z>0 is a circular arc of that radius, z<0 a quadratic fillet cutting -z
    // metres, and z==0 the shared quadratic fillet of the given radius (none when it is zero).
    public static Vector2[] RoundedEdge(Vector3[] knots, float radius)
    {
        var edge = new List<Vector2> { knots[0] };
        for (int i = 1; i < knots.Length - 1; i++)
        {
            Vector2 p = knots[i], incoming = p - (Vector2)knots[i - 1], outgoing = (Vector2)knots[i + 1] - p;
            float limit = .5f * Mathf.Min(incoming.magnitude, outgoing.magnitude);
            if (knots[i].z > 0)
            {
                float turn = Vector2.Angle(incoming, outgoing) * Mathf.Deg2Rad;
                float tangent = Mathf.Min(knots[i].z * Mathf.Tan(turn / 2), limit);
                if (turn < .001f || tangent < .001f) { edge.Add(p); continue; }
                float arc = tangent / Mathf.Tan(turn / 2);
                var start = p - incoming.normalized * tangent;
                var inward = new Vector2(-incoming.y, incoming.x).normalized;
                if (Vector2.Dot(inward, outgoing) < 0) inward = -inward;
                var centre = start + inward * arc;
                int samples = Mathf.Max(4, Mathf.CeilToInt(turn * arc / .12f));
                float from = Mathf.Atan2(start.y - centre.y, start.x - centre.x);
                float sweep = Vector2.SignedAngle(incoming, outgoing) * Mathf.Deg2Rad;
                for (int k = 0; k <= samples; k++)
                {
                    float angle = from + sweep * k / samples;
                    edge.Add(centre + arc * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
                }
                continue;
            }
            float cut = knots[i].z < 0 ? Mathf.Min(-knots[i].z, limit) : Mathf.Min(radius, .38f * Mathf.Min(incoming.magnitude, outgoing.magnitude));
            if (cut < .0001f) { edge.Add(p); continue; }
            var a = p - incoming.normalized * cut; var b = p + outgoing.normalized * cut;
            for (int k = 0; k <= 4; k++) { float t = k * .25f; edge.Add(Vector2.Lerp(Vector2.Lerp(a, p, t), Vector2.Lerp(p, b, t), t)); }
        }
        edge.Add(knots[knots.Length - 1]);
        return edge.ToArray();
    }
    public static readonly Vector2[] EntranceSoffit = RoundedEdge(new[] {
        new Vector2(5.99f,.64f),new Vector2(5.98f,.48f),new Vector2(6.12f,.23f),
        new Vector2(6.45f,.02f),new Vector2(7,-.18f),new Vector2(8,-.55f),new Vector2(10,-1.8f),
        new Vector2(12,-3.45f),new Vector2(14,-4.4f),new Vector2(16,-5.6f),new Vector2(18,-6.7f),
        new Vector2(20,-7.3f),new Vector2(24,-7.1f),new Vector2(29,-7f),new Vector2(34,-6.9f)}, 1.4f);
    public static readonly Vector2[] DaylightSoffit = RoundedEdge(new[] {
        new Vector2(183,-4.95f),new Vector2(187.8f,-4.75f),new Vector2(192,-4.88f),
        new Vector2(198,-4.54f),new Vector2(202.4f,-4.66f),new Vector2(204.35f,-4.43f),
        new Vector2(205.08f,-3.96f),new Vector2(205.28f,-3.22f),new Vector2(205.04f,-2.3f),
        new Vector2(205.58f,-.86f),new Vector2(205.66f,.45f),new Vector2(205.47f,1.95f),
        // The face under the upper path's grass starts just inside its end, so no stone pokes out.
        new Vector2(205.66f,3.15f),new Vector2(205.79f,4.155f)}, .85f);
    public static readonly Vector2[] EntranceCrown = RoundedEdge(new[] {
        new Vector2(5.99f,.64f),new Vector2(6.15f,.735f),new Vector2(6.48f,.755f),
        new Vector2(9.65f,.755f),new Vector2(11.9f,.955f),new Vector2(17.79f,.955f)}, .8f);
    public static readonly Vector2[] EntryRoof = BuildEntranceRoof();
    static Vector2[] BuildEntranceRoof()
    {
        var points = new List<Vector2>(EntranceCrown) {
            new Vector2(18.2f,.62f),new Vector2(18.42f,.05f),new Vector2(18.98f,-.4f),new Vector2(18.84f,-1.05f),
            new Vector2(19.5f,-1.6f),new Vector2(19.42f,-2.25f),new Vector2(20.15f,-2.75f),new Vector2(20.3f,-3.1f) };
        for (float x = 22; x <= 34; x += .5f) points.Add(new Vector2(x, RiverbedSurface(x)));
        for (int i = EntranceSoffit.Length - 1; i > 0; i--) points.Add(EntranceSoffit[i]);
        return points.ToArray();
    }
    // Register the native Golden River shelf painting and the stone underside together.
    static Section RootShelf(Vector3 tread)
    {
        bool compact = tread.z <= 4.25f;
        var profile = TerrainArtProfile.Find(compact ? "shelf-root-compact-v3" : "shelf-root");
        float width = tread.z / profile.LandingFraction;
        float height = width / (compact ? 2f : 3f);
        var frame = new Rect(tread.x - (width - tread.z) / 2, tread.y - profile.ContactUV * height, width, height);
        var edge = new List<Vector2> { new Vector2(tread.x, tread.y), new Vector2(tread.x + tread.z, tread.y) };
        foreach (var uv in profile.Underside) edge.Add(frame.min + Vector2.Scale(uv, frame.size));
        return new Section("Painted rooted shelf", edge.ToArray(), tread) { Shelf = profile, ArtFrame = frame };
    }
    // Heights along the entrance and exits are sampled from the same segments that paint them.
    public static float AlongFace(Vector2[] outline, float x)
    {
        for (int i = 1; i < outline.Length; i++)
        {
            var a = outline[i - 1]; var b = outline[i];
            if (a.x <= x && x <= b.x && a.x < b.x) return Mathf.Lerp(a.y, b.y, (x - a.x) / (b.x - a.x));
        }
        return outline[0].y;
    }
    // Broad rests divide the outer bank into a shaded hollow, the daylight sill and the last climb.
    public static readonly Vector2[] ExitBank = RoundedEdge(new[] {
        new Vector3(188,-8.14f),new Vector3(192.55f,-8.14f,1.08f),new Vector3(192.95f,-9.7f,-.15f),
        // A worn rock step leaning at about 67 degrees, steeper than the walkable limit, so
        // leaving the hollow still takes a hop. Its top is rounded; its foot
        // stays crisp, so running into it never ramps Mika up the face.
        new Vector3(196.73f,-9.7f),new Vector3(197.13f,-9.7f,-.02f),
        new Vector3(197.8f,-8.14f,1.08f),new Vector3(202.7f,-8.14f),
        new Vector3(205.12f,-6.65f),new Vector3(206.2f,-6.65f),new Vector3(208,-6.05f),
        new Vector3(212.4f,-3.88f),new Vector3(214,-3.5f),new Vector3(217.1f,-3.5f),
        new Vector3(219.5f,-2.15f),new Vector3(222.1f,-2.15f),new Vector3(224.5f,-.85f),
        // The last climb alternates rises of about 28 to 38 degrees, well inside the walkable slope
        // limit, with two short shoulders. It stays at or below the old straight 30-degree line, so it
        // passes low enough under surface bank 38 (whose underside is about 5.4) for Mika's head.
        new Vector3(225.6f,-.7f),new Vector3(227.5f,.3f),new Vector3(228.9f,.62f),new Vector3(230.6f,1.78f),
        new Vector3(231.6f,2.08f),new Vector3(233.8f,3.75f),
        new Vector3(235.69f,5.205f),new Vector3(245.69f,5.205f)}, .9f);
    // The bed's collision crest, for heights along it.
    public static Vector2[] BedCrest => bedCrest ?? (bedCrest = RoundedEdge(BedKnots, 1.3f));
    static Vector2[] bedCrest;
    // Two gullies under the seep shelves. Neither leads forward: the first returns up the
    // spillway slope, the second climbs a rock column back to the widest shelf.
    public static readonly Vector2[] SeepGully ={
        new Vector2(145.4f,-16.1f),new Vector2(149,-18.55f),new Vector2(153,-18.4f),new Vector2(158,-17.7f),
        new Vector2(164.6f,-17.6f),new Vector2(164.85f,-14.6f),new Vector2(167.25f,-14.6f),new Vector2(167.6f,-16.4f),
        new Vector2(172,-16.1f),new Vector2(178,-15.3f),new Vector2(185.05f,-14.6f),
        // A broken rock face rather than a straight wall. It leans back under the lip, so the
        // gully still never leads forward, and the lip still meets the last seep shelf.
        new Vector2(185.3f,-13.5f),new Vector2(184.95f,-12.7f),new Vector2(185.2f,-11.7f),
        new Vector2(184.7f,-10.8f),new Vector2(184.85f,-10.2f),new Vector2(184.45f,-9.75f),
        new Vector2(184.6f,-9.6f),new Vector2(184.75f,-9.55f),ExitBank[0]};

    // The water line of the shallow lake that the waterfall feeds. Mika wades through it.
    public const float LakeLevel = -26.38f;
    // One continuous bed runs from the entrance shore to the daylight bank, so every join
    // between its stretches is rounded like any other bend.
    static readonly Vector3[] BedKnots = BuildBedKnots();
    static Vector3[] BuildBedKnots()
    {
        var knots = new List<Vector3>{new Vector3(20.34f,-12),
            // A rounded boulder in the fountain hall. Its flanks lean at 70 degrees, so it takes a hop:
            // a running start cannot carry Mika up them.
            new Vector3(25.07f,-12,-.02f),new Vector3(25.45f,-10.95f,.92f),
            new Vector3(28.1f,-10.95f,.92f),new Vector3(28.48f,-12,-.02f),
            new Vector3(35.5f,-12),new Vector3(36.65f,-12.3f),new Vector3(37.9f,-12.3f),new Vector3(39.5f,-12.67f),new Vector3(56.1f,-12.67f),
            // The bed descends to a short level lip, the takeoff for a running jump to the first shelf.
            new Vector3(58.1f,-13.6f),new Vector3(60.2f,-13.6f),new Vector3(62.2f,-14.45f),new Vector3(64,-14.6f,-.12f),
            // Two ledges step down into a deep cleft under the first shelves: the way back up to the lip.
            new Vector3(64.2f,-16.3f,-.1f),new Vector3(66,-16.3f,-.12f),new Vector3(66.2f,-18,-.1f),new Vector3(68,-18,-.12f),
            new Vector3(68.25f,-19.8f,-.1f),new Vector3(72,-21.2f),new Vector3(76,-22.4f)};
        // The catch steps down from the cleft to the lake.
        for (int i = Recovery.Length - 1; i > 0; i--)
        {
            var ledge = Recovery[i];
            if (((Vector2)knots[knots.Count - 1] - new Vector2(ledge.x, ledge.y)).sqrMagnitude > .0001f) knots.Add(new Vector3(ledge.x, ledge.y));
            knots.Add(new Vector3(ledge.x + ledge.z, ledge.y));
        }
        // A bowl under the waterfall: Mika wades in up to her belly in the middle.
        knots.AddRange(new[]{new Vector3(95.6f,-26.5f),new Vector3(97.3f,-26.75f),new Vector3(99.6f,-26.85f),
            new Vector3(101.8f,-26.78f),new Vector3(103.2f,-26.58f),new Vector3(104,-26.45f,-.15f),
            // The spillway wall closes the catch; its top rounds over.
            new Vector3(104.3f,-21.9f,1.54f),new Vector3(109.6f,-21.9f),
            new Vector3(110,-20.4f),new Vector3(111,-20.4f),new Vector3(111.4f,-18.7f),new Vector3(117.6f,-18.7f),new Vector3(120,-17.35f),new Vector3(125.3f,-17.35f),
            new Vector3(127.7f,-15.95f),new Vector3(130.6f,-15.95f),new Vector3(133.2f,-16.12f),
            new Vector3(138.7f,-16.05f),new Vector3(141.8f,-16.22f),
            // The spillway rolls over into the seep gully on a long, soft curve.
            new Vector3(145.4f,-16.1f,-1.75f)});
        // The second gully's rock column is rounded on both sides.
        for (int i = 1; i < SeepGully.Length; i++)
        {
            var p = SeepGully[i];
            float z = p == new Vector2(164.85f, -14.6f) || p == new Vector2(167.25f, -14.6f) ? .85f :
                p == new Vector2(164.6f, -17.6f) || p == new Vector2(167.6f, -16.4f) ? -.15f : 0;
            knots.Add(new Vector3(p.x, p.y, z));
        }
        return knots.ToArray();
    }
    static Section ChannelBed(string name, Vector3[] crest)
    {
        var edge = RoundedEdge(crest, 1.3f);
        var outline = new List<Vector2>(edge) {
            new Vector2(edge[edge.Length-1].x,Bottom),new Vector2(edge[0].x,Bottom) };
        return new Section(name, outline.ToArray());
    }
    // The daylight shore ends in a broken cliff that steps down to the river in short ledges,
    // instead of one straight cut. Its face starts just inside the end of the grass, every step
    // lies below and beyond the one above, so no rock overhangs, and at the water line the rock
    // reaches past the river's cut.
    public static Vector2[] DaylightShoreEnd(Vector2 end) => new[]{
        end+new Vector2(-.08f,-.3f),end+new Vector2(.02f,-1.05f),end+new Vector2(.6f,-1.55f),end+new Vector2(.75f,-2.5f),
        end+new Vector2(1.35f,-3.0f),end+new Vector2(1.45f,-4.0f),end+new Vector2(2.0f,-4.6f),end+new Vector2(2.15f,-5.7f),
        end+new Vector2(2.8f,-6.4f),end+new Vector2(3.0f,-7.6f),end+new Vector2(3.6f,-8.4f),end+new Vector2(4.0f,-10.4f),
        end+new Vector2(4.7f,-12.2f)};
    public static List<Section> Build()
    {
        var result = new List<Section>{ApproachShore(),new Section("Entrance shore",LeftShore),
            new Section("Massive entrance overhang",EntryRoof)};
        result.Add(ChannelBed("River cave bed", BedKnots));
        for (float x = 34; x < 183; x += 8)
        {
            float right = Mathf.Min(183, x + 8); var outline = new List<Vector2>();
            for (float sample = x; sample < right; sample += .5f) outline.Add(new Vector2(sample, RiverbedSurface(sample)));
            outline.Add(new Vector2(right, RiverbedSurface(right))); outline.Add(new Vector2(right, CaveRoute.Ceiling(right)));
            for (float sample = right - .5f; sample > x; sample -= .5f) outline.Add(new Vector2(sample, CaveRoute.Ceiling(sample)));
            outline.Add(new Vector2(x, CaveRoute.Ceiling(x)));
            result.Add(new Section("Cave roof " + x, outline.ToArray()));
        }
        // The upper path's bluff over the exit: a broken left face, and between its two treads a short
        // slope of about 29 degrees instead of a sheer step.
        var exitCliff = new List<Vector2> {new Vector2(183,-3.45f),new Vector2(184.6f,-3.05f),new Vector2(184.85f,-2.1f),
            new Vector2(185.45f,-1.35f),new Vector2(185.3f,-.45f),new Vector2(185.95f,.3f),new Vector2(185.85f,1.2f),
            new Vector2(186.5f,1.9f),new Vector2(186.4f,2.8f),new Vector2(186.85f,3.6f),new Vector2(186.75f,4.35f),
            new Vector2(186.99f,4.755f),new Vector2(191.45f,4.755f),new Vector2(192.55f,4.155f)};
        for (int i = DaylightSoffit.Length - 1; i >= 0; i--) exitCliff.Add(DaylightSoffit[i]);
        result.Add(new Section("Main exit cliff", exitCliff.ToArray(), new Vector3(186.99f, 4.755f, 4.46f),
            new Vector3(192.55f, 4.155f, 13.24f)));
        foreach (var tread in Floors)
            // The first spillway tread is the bank stone itself, so it carries no separate shelf.
            if (tread.x < 111 || tread.x >= 147 && tread.x < 187) result.Add(RootShelf(tread));
        var exitOutline = new List<Vector2>(ExitBank);
        var end = ExitBank[ExitBank.Length - 1];
        exitOutline.AddRange(RoundedEdge(DaylightShoreEnd(end), .35f));
        exitOutline.Add(new Vector2(end.x + 4.7f, Bottom));
        exitOutline.Add(new Vector2(ExitBank[0].x, Bottom));
        result.Add(new Section("Daylight shore", exitOutline.ToArray()));
        foreach (var side in new[] { new Vector2(-44, -5.8f), new Vector2(247, 290) })
        {
            float left = side.x, right = side.y; var edge = new List<Vector2>();
            for (float x = left; x < right; x += .4f) edge.Add(new Vector2(x, -4.85f + .1f * Mathf.Sin(x * 2.7f) + .06f * Mathf.Sin(x * 5.9f)));
            edge.Add(new Vector2(right, -4.85f + .1f * Mathf.Sin(right * 2.7f) + .06f * Mathf.Sin(right * 5.9f)));
            edge.Add(new Vector2(right, Bottom)); edge.Add(new Vector2(left, Bottom)); result.Add(new Section("Outer river foundation", edge.ToArray()));
        }
        return result;
    }
    public static List<Vector3> Path()
    {
        // The bed's level lip above the dip is the takeoff for the first shelf.
        const float crest = 63.2f;
        var result = new List<Vector3>{new Vector3(2.6f,-.045f,0),new Vector3(21.9f,-12,0),new Vector3(23.6f,-12,0),new Vector3(27.6f,-10.95f,1),
            new Vector3(34,-12,0),new Vector3(37.5f,-12.3f,0),new Vector3(44,-12.67f,0),new Vector3(55.8f,-12.67f,0),
            new Vector3(crest,AlongFace(BedCrest,crest),0)};
        float previous = AlongFace(BedCrest, crest), end = crest + .4f, previousTarget = crest;
        for (int i = 0; i < Floors.Length; i++)
        {
            var p = Floors[i];
            float target = p.x + p.z - .7f;
            // Jump up, or across any gap wider than a walk-off clears.
            bool jump = p.y > previous + .15f || p.x > end + 1.5f || Mathf.Abs(p.y - previous) < .15f && p.x > end + .1f;
            if (p.x >= 113 && p.x < 147) jump = false;
            if (p.x >= 187)
            {
                target = p.x + p.z * .5f;
                result.Add(new Vector3(target, AlongFace(ExitBank, target), MaxSlope(ExitBank, previousTarget, target) > 46 ? 1 : 0));
            }
            else result.Add(new Vector3(target, p.y, jump ? 1 : 0));
            previous = p.y; end = p.x + p.z; previousTarget = target;
        }
        var exit = CaveRoute.ToLocal(CaveRoute.Rejoin); result.Add(new Vector3(exit.x, exit.y - .52f, 0)); return result;
    }
    // Steepest rising segment, in degrees, between two positions along a face.
    public static float MaxSlope(Vector2[] face, float from, float to)
    {
        float steepest = 0;
        for (int i = 1; i < face.Length; i++)
        {
            var a = face[i - 1]; var b = face[i];
            if (b.x <= from || a.x >= to || b.x - a.x < .0001f) continue;
            steepest = Mathf.Max(steepest, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
        }
        return steepest;
    }
}
