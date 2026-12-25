using System.Collections.Generic;
using UnityEngine;

public sealed partial class CaveEntryStudy
{
    Material grottoWall;
    bool travelling;
    List<CaveTerrainLayout.Section> terrain;
    public CompositeCollider2D TerrainCollider { get; private set; }
    public void AttachToLevel(CatController cat, Camera view, CatCamera follow, SceneryRenderer scenery)
    {
        var started = Time.realtimeSinceStartupAsDouble;
        Cat = cat; View = view; Follow = follow; AddEmbeddedLand();
        var presentation = cat.GetComponentInChildren<MikaSpritePresentation>();
        if (presentation) presentation.RiverbankTerrain = TerrainCollider;
        if (Debug.isDebugBuild) Debug.Log("Cave terrain startup: " + ((Time.realtimeSinceStartupAsDouble - started) * 1000).ToString("F1") + " ms"); started = Time.realtimeSinceStartupAsDouble;
        var coverage = Resources.Load<Texture2D>("GoldenRiver/Descent/cave-coverage-v1");
        if (!coverage) { coverage = CaveRoute.CreateMask(); owned.Add(coverage); }
        scenery.SetDescentCoverage(coverage, CaveRoute.MaskBounds);
        if (Debug.isDebugBuild) Debug.Log("Cave coverage startup: " + ((Time.realtimeSinceStartupAsDouble - started) * 1000).ToString("F1") + " ms");
        foreach (var item in owned)
            if (item is Material material && material.HasProperty("_UseDryMask"))
            {
                var bounds = CaveRoute.MaskBounds; material.SetTexture("_DryMask", coverage); material.SetVector("_DryRect", new Vector4(bounds.x, bounds.y, bounds.width, bounds.height)); material.SetFloat("_UseDryMask", 1);
            }
        var water = Cat.GetComponent<WaterRecovery>();
        if (water) water.RiverContact = CaveRoute.TouchesRiver;
        Cat.RecoveryBoundary = CaveRoute.ShouldRecover; Cat.ReturnedToStart += ResetLevelView;
        Follow.PassageHeightGuide = LevelHeight;
        Follow.PassageZoom = LevelZoom;
    }
    void ResetLevelView() { travelling = false; cameraHeight = 1 + FollowAbove; }
    // Whether Mika is travelling through the cave: from when she is below the riverbed in the cave's
    // dry air until she is outside that air and above the river's surface again, however she left
    // (either mouth, the entrance edge, a jump onto a surface bank, or developer flight that ends on
    // the river). Between the two, at the mouths, the state holds. The roof cover and the camera
    // both ask, whichever comes first in a frame.
    bool InPassage(Vector2 coursePosition)
    {
        var p = CaveRoute.ToLocal(coursePosition);
        bool dry = CaveRoute.IsDry(coursePosition);
        if (!travelling && p.y < -.5f && dry) { travelling = true; cameraHeight = p.y + FollowAbove; }
        else if (travelling && !dry && coursePosition.y > WaterRecovery.SurfaceY) travelling = false;
        return travelling;
    }
    float? LevelHeight(Vector2 coursePosition)
    {
        if (!InPassage(coursePosition)) return null;
        var p = CaveRoute.ToLocal(coursePosition);
        // Over a jump section the floor below is framed from where Mika stands, whatever the dead zone holds.
        float look = ShelfLookDown(p);
        float target = Mathf.Min(GuideHeight(p) + look, look < 0 ? p.y + FollowAbove + look : float.PositiveInfinity) + CaveRoute.VerticalOffset;
        // Inside, the view stays below the main river: its top edge never rises past -3.3.
        float ceiling = -3.3f - 5.5f * CaveZoom;
        return Mathf.Lerp(target, Mathf.Min(target, ceiling), Inside(p));
    }
    static float Inside(Vector2 p) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(10, 16, p.x)) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(203.5f, 210, p.x)));
    float LevelZoom(Vector2 coursePosition)
    {
        if (!travelling) return 1;
        var p = CaveRoute.ToLocal(coursePosition);
        return Mathf.Lerp(1, CaveZoom, Inside(p) * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.5f, -4, p.y)));
    }
    // Over a jump section, frame the floor a miss would land on before takeoff.
    // The offset fades once Mika drops into the catch, so the way back up stays in view.
    static float ShelfLookDown(Vector2 p)
    {
        float waterfall = Mathf.InverseLerp(74, 78, p.x) * (1 - Mathf.InverseLerp(108, 112, p.x));
        // Only once Mika is up on the shelves: climbing the catch steps the view follows her up.
        waterfall *= Mathf.InverseLerp(-21f, -20.2f, p.y);
        float floor = CaveTerrainLayout.AlongFace(CaveTerrainLayout.SeepGully, p.x);
        float seep = Mathf.InverseLerp(146, 149, p.x) * (1 - Mathf.InverseLerp(184, 186, p.x)) * Mathf.InverseLerp(floor + 1, floor + 2, p.y);
        return -1.5f * waterfall - .8f * seep;
    }
    void RegisterMaterial(Material material)
    {
        if (material.HasProperty("_CaveOrigin")) { material.SetVector("_CaveOrigin", transform.position); material.SetFloat("_CaveScale", transform.lossyScale.x); }
        if (material.HasProperty("_Origin")) material.SetVector("_Origin", new Vector4(transform.position.x, transform.position.y, transform.lossyScale.x, 1));
    }
    // Every cave surface shares the kit's stone tile, so strips, bodies and the back wall match.
    Material RockMaterial(float shade = 1)
    {
        var material = new Material(Resources.Load<Material>("GoldenRiver/Descent/cave-rock-material")); owned.Add(material); RegisterMaterial(material);
        material.SetTexture("_Stone", CaveTerrainKit.Load(CaveTerrainKit.StoneTexture));
        material.SetFloat("_StoneSize", CaveTerrainKit.StoneSize);
        material.SetFloat("_Shade", shade); return material;
    }
    Material BandMaterial(CaveTerrainKit.Band band, float shade = 1)
    {
        var material = RockMaterial(shade);
        material.mainTexture = CaveTerrainKit.Load(band.Texture);
        material.SetVector("_Strip", band.Size);
        material.SetFloat("_Ceiling", band.Hanging ? 1 : 0);
        material.EnableKeyword("CAVE_RIM");
        // Bands are cut-outs in front of the solid bodies. Drawn before them, like the formation
        // paintings, so the stone a band covers is never shaded.
        material.renderQueue = 1991;
        return material;
    }
    void AddEmbeddedLand()
    {
        terrain = CaveTerrainLayout.Build();
        var body = gameObject.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Static;
        TerrainCollider = gameObject.AddComponent<CompositeCollider2D>(); TerrainCollider.geometryType = CompositeCollider2D.GeometryType.Polygons;
        TerrainCollider.generationType = CompositeCollider2D.GenerationType.Manual; TerrainCollider.vertexDistance = .001f;
        // The solid fronts stay a little darker than the walkable edges laid over them.
        var stone = RockMaterial(.9f);
        var shelfMaterials = new Dictionary<TerrainArtProfile, Material>();
        foreach (var section in terrain)
        {
            // The upstream bank stays behind the river; the dry throat remains in front.
            bool upstream = section.Name == "Connected approach shore" || section.Name == "Entrance shore";
            float depth = upstream ? -1.8f : -3;
            if (section.Shelf == null)
                MeshObject(section.Name, section.VisualOutline ?? section.Outline, new Rect(0, 0, 8, 8), depth, stone);
            else
            {
                if (!shelfMaterials.TryGetValue(section.Shelf, out var painted))
                {
                    painted = RockMaterial();
                    painted.mainTexture = Resources.Load<Texture2D>(section.Shelf.TexturePath);
                    painted.EnableKeyword("CAVE_SHELF");
                    shelfMaterials.Add(section.Shelf, painted);
                }
                MeshObject(section.Name, Rectangle(section.ArtFrame), section.ArtFrame, -3.06f, painted);
            }
            var item = new GameObject(section.Name + " collision source"); item.transform.SetParent(transform, false);
            var collider = item.AddComponent<PolygonCollider2D>(); collider.points = section.Outline; collider.compositeOperation = Collider2D.CompositeOperation.Merge;
        }
        TerrainCollider.GenerateGeometry(); Physics2D.SyncTransforms();
        // The back wall's material exists before the margins and decorations, which give it the lake.
        var background = RockMaterial(.52f);
        grottoWall = background;
        AddCaveMargins();
        background.SetTexture("_Falls", Resources.Load<Texture2D>("GoldenRiver/Descent/fern-falls"));
        // The first hall's back wall shows recesses and pillars; the floor line of the painting hides behind the bed.
        background.SetTexture("_BackWall", CaveTerrainKit.Load(CaveTerrainKit.BackWall));
        background.SetVector("_WallStrip", new Vector4(15, 61, -13.2f, 8.6f));
        background.EnableKeyword("CAVE_WALL");
        // The back wall stays solid up to a ragged mouth just inside the exit bluff, so the cave
        // ends at a clear rock opening and the valley is only seen through it.
        var mouthEdge = new[]{new Vector2(205.45f,-12),new Vector2(205.2f,-9.3f),new Vector2(205.55f,-8.2f),
            new Vector2(205.05f,-7.1f),new Vector2(205.3f,-6.2f),new Vector2(204.85f,-5.3f),new Vector2(204.95f,-4.6f),new Vector2(204.6f,-4.5f)};
        var rear = new List<Vector2> { new Vector2(8, -42), new Vector2(205.45f, -42) };
        rear.AddRange(mouthEdge);
        rear.AddRange(new[]{new Vector2(34,-4.5f),
            // Kept above the roof's underside, so no sky shows between the roof lobes.
            new Vector2(18,-7.2f),new Vector2(14,-6.8f),new Vector2(12.3f,-5.7f),new Vector2(11.8f,-6.1f),
            new Vector2(11.5f,-6.5f),new Vector2(11.1f,-6.4f),new Vector2(10.8f,-6.8f),new Vector2(10.2f,-7.2f),
            new Vector2(10.4f,-7.6f),new Vector2(10,-7.9f),new Vector2(9.7f,-8.2f),new Vector2(9.8f,-8.7f),
            new Vector2(9.4f,-8.9f),new Vector2(9,-9.1f),new Vector2(9.1f,-9.5f),new Vector2(8.8f,-9.7f),new Vector2(8.7f,-10.1f),new Vector2(8,-10.5f)});
        MeshObject("Permanent recessed cave rock", rear.ToArray(), new Rect(0, 0, 24, 24), 2, background);
        // A boulder lip frames the opening against the daylight.
        var lip = BandMaterial(CaveTerrainKit.Band.Ledge, .85f);
        var lipLine = new List<Vector2>(mouthEdge); lipLine.Reverse();
        DrawBand(lipLine, lip, CaveTerrainKit.Band.Ledge, 1.9f);
        Painting("Disused spring spillway", new Rect(125.9f, -16.8f, 14.4f, 7.2f), 1.45f, "GoldenRiver/Descent/old-spillway");
        AddUnderstory();
        AddRecessedMouth(background);
        AddRoofCover();
        var buttress = Painting("Entrance root buttress", new Rect(6, -6.8f, 9.4f, 7.72f), 1.6f, "GoldenRiver/Descent/fern-arch");
        buttress.sharedMaterial.SetFloat("_RightFeather", .34f);
        Painting("Rooted fountain landmark", new Rect(43, -12.976f, 10.2f, 6.8f), 1.4f, "GoldenRiver/Descent/ruin-v1");
        AddDiscoveryDust();
    }
    void AddUnderstory()
    {
        // Crop each isolated plant at its original aspect ratio and bury its roots in a tread.
        var material = RockMaterial();
        material.mainTexture = Resources.Load<Texture2D>("GoldenRiver/Descent/cave-plants");
        material.EnableKeyword("CAVE_SHELF");
        int[] columns = { 0, 499, 896, 1536 };
        void Plant(int cell, float x, float ground, float width)
        {
            float scale = width / (columns[cell + 1] - columns[cell]);
            var frame = new Rect(x - columns[cell] * scale, ground - 212 * scale, 1536 * scale, 1024 * scale);
            var bounds = new Rect(x, ground - 20 * scale, width, 688 * scale);
            MeshObject("Cave bank understory", Rectangle(bounds), frame, 1.2f, material);
        }
        Plant(0, 20.6f, -12, 2.25f);
        Plant(2, 33.1f, -12, 2.6f);
        Plant(0, 78, -18.5f, 1.7f);
        Plant(0, 92.1f, -25.2f, 2.1f);
        Plant(2, 105.3f, -18.6f, 2.2f);
        Plant(1, 150.3f, -14.8f, 1.4f);
        Plant(2, 169.3f, -12.6f, 2.5f);
        Plant(0, 188, -8.14f, 2.15f);
    }
    // From inside, the river and the surface above the cave would show over the roof's top edge.
    // While Mika is in the cave a layer of the roof's own stone covers everything above that edge,
    // from the entrance overhang to the exit cliff; it fades out as she leaves, so the river and
    // the upper path look unchanged from outside.
    MeshRenderer roofCover; Material roofCoverMaterial; float coverOpacity; Vector2 coverCat;
    void AddRoofCover()
    {
        var outline = new List<Vector2>{new Vector2(17.79f,.955f),new Vector2(18.25f,.55f),new Vector2(18.7f,-.6f),
            new Vector2(19.2f,-1.7f),new Vector2(20.3f,-3.1f)};
        for (float x = 22; x <= 183.01f; x += .5f) outline.Add(new Vector2(x, CaveTerrainLayout.RiverbedSurface(x) - .04f));
        outline.AddRange(new[]{new Vector2(183,-3.5f),new Vector2(184.5f,-3.14f),new Vector2(185,-1.74f),new Vector2(186.2f,.62f),
            new Vector2(186.2f,6),new Vector2(17.79f,6)});
        roofCoverMaterial = RockMaterial(.9f); roofCoverMaterial.EnableKeyword("CAVE_COVER");
        roofCoverMaterial.SetFloat("_ZWrite", 0); roofCoverMaterial.renderQueue = 3000;
        roofCover = MeshObject("Roof cover seen from inside", outline.ToArray(), new Rect(0, 0, 8, 8), -2.4f, roofCoverMaterial);
        roofCover.enabled = false;
    }
    void UpdateRoofCover(float seconds)
    {
        if (!roofCover || !Cat) return;
        // A respawn moves Mika (and the view) at once, so the cover follows at once too.
        var cat = (Vector2)Cat.transform.localPosition; bool jumped = (cat - coverCat).sqrMagnitude > 9; coverCat = cat;
        bool inside = InPassage(cat);
        coverOpacity = jumped ? (inside ? 1 : 0) : Mathf.MoveTowards(coverOpacity, inside ? 1 : 0, seconds / .4f);
        roofCoverMaterial.SetFloat("_Opacity", coverOpacity);
        roofCover.enabled = coverOpacity > .001f;
    }
    void AddRecessedMouth(Material wall)
    {
        // The back wall continues under the entrance overhang, behind the outer flank. Its upper
        // edge runs inside the opaque roof, rather than cutting across the opening.
        var outline = new[]{new Vector2(5.9f,-24),new Vector2(36,-24),new Vector2(36,-7.8f),new Vector2(24,-7.9f),
            new Vector2(20,-7),new Vector2(18,-6.4f),new Vector2(16,-5.3f),new Vector2(14,-4.15f),new Vector2(12,-3.2f),
            new Vector2(10,-1.55f),new Vector2(8,-.35f),new Vector2(7,.03f),new Vector2(6.4f,.32f),
            new Vector2(6.7f,-1.4f),new Vector2(6.8f,-4.5f),new Vector2(6.1f,-8),new Vector2(5.9f,-11.6f)};
        MeshObject("Layered recessed entrance alcove", outline, new Rect(5.9f, -20, 30.1f, 20.06667f), 1.8f, wall);
    }
    // Every exposed floor is drawn by face angle: a top band (turf in daylight, boulders inside the
    // cave) on gentle faces and a cliff band on long steep ones. Formations that read as one object
    // are single paintings instead, and the bands give way to them; under the lake the bed is a band
    // of pebbles. Where daylight turf meets the cave boulders, a transition piece in which the
    // boulders gain moss and then grass covers both band ends. Roofs carry a lobe band.
    const float daylightEntry = 7.2f, daylightExit = 204;
    void AddCaveMargins()
    {
        var ledge = CaveTerrainKit.Band.Ledge; var turf = CaveTerrainKit.Band.Turf; var hanging = CaveTerrainKit.Band.Ceiling;
        var boulders = BandMaterial(ledge, 1.08f); boulders.SetFloat("_TopLight", .45f);
        var grass = BandMaterial(turf); grass.renderQueue = 1992;
        var cliff = BandMaterial(CaveTerrainKit.Band.Side); cliff.renderQueue = 1990;
        // One floor line from the main route's bank, down the entrance, along the cave bed and
        // out over the daylight bank.
        var left = MovementCourse.AscentPlatforms[9];
        var floor = new List<Vector2> { new Vector2(left.x - left.z / 2 - CaveRoute.Origin + .12f, -1.245f) };
        for (int i = 0; i <= 24; i++)
        {
            float x = Mathf.Lerp(CaveTerrainLayout.ApproachRiseStart, CaveTerrainLayout.ApproachRiseEnd, i / 24f);
            floor.Add(new Vector2(x, CaveTerrainLayout.ApproachHeight(x)));
        }
        foreach (var p in CaveTerrainLayout.LeftShore)
        {
            if (p.x > 20.34f || p.y < -12.01f) break;
            if (p.x > CaveTerrainLayout.ApproachRiseEnd) floor.Add(p);
        }
        foreach (var line in new[] { CaveTerrainLayout.BedCrest, CaveTerrainLayout.ExitBank })
            for (int i = (line[0] - floor[floor.Count - 1]).sqrMagnitude < .0001f ? 1 : 0; i < line.Length; i++) floor.Add(line[i]);
        var along = ArcLengths(floor);
        float entry = ArcAt(floor, along, daylightEntry), exit = ArcAt(floor, along, daylightExit);
        var transition = CaveTerrainKit.Band.Transition; float half = transition.Size.x / 2;
        // The upstream bank stays behind the river, so its turf starts behind the water too.
        System.Func<float, float> turfDepth = x => Mathf.Lerp(-1.815f, -3.055f, Mathf.InverseLerp(-5.9f, -3.4f, x));
        // The bands give way to the formation paintings and, under the lake, to the pebble bed.
        var gaps = new List<Vector2>();
        foreach (var formation in CaveTerrainKit.Formations)
            if (formation.OnFloor)
                gaps.Add(new Vector2(ArcAt(floor, along, formation.Left), ArcAt(floor, along, formation.Right)));
        // Below the turf's hand-over, the entrance ramp carries leaning slabs and scree instead of the
        // boulder row; the two bands overlap where they meet, so no gap opens between them.
        float rampFrom = ArcAt(floor, along, 10.2f), rampTo = ArcAt(floor, along, 21.2f);
        gaps.Add(new Vector2(rampFrom + .6f, rampTo - .9f));
        float shore = LakeShore();
        var wall = System.Array.Find(CaveTerrainKit.Formations, f => f.Texture.EndsWith("spillway-wall"));
        var lake = new Vector2(ArcAt(floor, along, shore - .6f), ArcAt(floor, along, wall.Right));
        gaps.Add(lake);
        // Each band ends half a metre past the middle of the transition piece, tapering beneath it.
        // The upstream bank's free end breaks off like rock instead of tapering to a round point.
        DrawFloor(floor, along, 0, entry + .5f, grass, turf, turfDepth, cliff, gaps, rockyStart: true);
        DrawFloor(floor, along, entry - .5f, exit + .5f, boulders, ledge, _ => -3.025f, cliff, gaps);
        DrawFloor(floor, along, exit - .5f, along[floor.Count - 1], grass, turf, _ => -3.055f, cliff, gaps, rockyEnd: true);
        var slope = CaveTerrainKit.Band.Slope; var slabs = BandMaterial(slope, 1.08f); slabs.SetFloat("_TopLight", .45f);
        DrawBand(floor, slabs, slope, -3.024f, true, true, from: rampFrom, to: rampTo);
        // Under the entrance ramp's stones, moss, soil and pebbles hang down over the rock and fade
        // out, so the bands and the rock meet softly, from the outside bank to the hall floor.
        var underside = CaveTerrainKit.Band.Underside; var soft = BandMaterial(underside);
        soft.DisableKeyword("CAVE_RIM"); soft.EnableKeyword("CAVE_SOFT"); soft.SetFloat("_ZWrite", 0); soft.renderQueue = 2449;
        DrawBand(floor, soft, underside, -3.02f, true, true, from: ArcAt(floor, along, 5.6f), to: ArcAt(floor, along, 21.6f), shift: .3f);
        var pebbles = BandMaterial(CaveTerrainKit.Band.LakeBed, .9f);
        DrawBand(floor, pebbles, CaveTerrainKit.Band.LakeBed, -3.025f, true, true, from: lake.x, to: ArcAt(floor, along, 104.2f));
        foreach (var formation in CaveTerrainKit.Formations) DrawFormation(formation);
        // The transition piece runs from turf to boulders at the entrance (mirrored) and from
        // boulders to turf at the exit.
        var moss = BandMaterial(transition); moss.renderQueue = 1993;
        // At the entrance the ramp painting carries the turf's hand-over to cave rock itself.
        if (!Painted(daylightEntry))
            DrawBand(floor, moss, transition, -3.06f, true, true, from: entry - half, to: entry + half, uStart: entry + half, flip: -1);
        DrawBand(floor, moss, transition, -3.06f, true, true, from: exit - half, to: exit + half, uStart: -(exit - half));
        // The entrance crown and the upper path's exit cliff carry the surface turf. The cliff's
        // two treads share one band that rounds over the step between them.
        // Both end at the paintings of their broken ends.
        var crown = CaveTerrainLayout.EntranceCrown; var crownEnd = Formation("crown-end");
        DrawBand(crown, grass, turf, -3.055f, true, true,
            insideOf: p => p.y - CaveTerrainLayout.AlongFace(CaveTerrainLayout.EntranceSoffit, p.x), to: ArcAt(crown, ArcLengths(crown), crownEnd.Left));
        foreach (var section in terrain)
            if (section.Name == "Main exit cliff")
            {
                var upper = section.Treads[0]; var lower = section.Treads[1];
                var top = CaveTerrainLayout.RoundedEdge(new[]{new Vector2(upper.x,upper.y),new Vector2(upper.x+upper.z,upper.y),
                new Vector2(lower.x,lower.y),new Vector2(lower.x+lower.z,lower.y)}, .35f);
                DrawBand(top, grass, turf, -3.055f, true, true, from: ArcAt(top, ArcLengths(top), Formation("bluff").Right), rockyEnd: true);
            }
        // This inset ledge seats the entire ruined drain behind the playable shelves.
        var plinth = new[]{new Vector2(120,-20),new Vector2(123.6f,-17.15f),new Vector2(126.2f,-15.81f),
            new Vector2(128,-15.72f),new Vector2(134,-15.95f),new Vector2(138.5f,-15.85f),
            new Vector2(140.5f,-16.35f),new Vector2(143,-18.8f),new Vector2(146,-20)};
        var backing = new List<Vector2>(plinth) { new Vector2(146, -26), new Vector2(120, -26) };
        MeshObject("Spillway stone footing", backing.ToArray(), new Rect(120, -26, 26, 10), 1.38f, RockMaterial(.75f));
        DrawBand(plinth, boulders, ledge, 1.31f);

        // One roof band crosses all roof collider sections and wraps around the daylight bluff.
        var vault = BandMaterial(hanging);
        var soffit = new List<Vector2>(CaveTerrainLayout.EntranceSoffit);
        for (float x = 34.25f; x < 183; x += .25f) soffit.Add(new Vector2(x, CaveRoute.Ceiling(x)));
        soffit.AddRange(CaveTerrainLayout.DaylightSoffit);
        DrawBand(soffit, vault, hanging, -3.052f, true, true, insideOf: p =>
        {
            // The roof is thin under the river: the band never pokes up through it.
            float top = p.x < 18 ? .72f : p.x < 186 ? CaveTerrainLayout.RiverbedSurface(p.x) : 4.155f;
            return top - p.y - .07f;
        }, facing: Facing.Hanging);
        AddDecorations(new List<List<Vector2>> { floor }, soffit);
    }
    static float ArcAt(IList<Vector2> line, float[] along, float x)
    {
        for (int i = 1; i < line.Count; i++)
            if (line[i].x >= x && line[i - 1].x <= x)
                return Mathf.Lerp(along[i - 1], along[i], Mathf.InverseLerp(line[i - 1].x, line[i].x, x));
        // Past the far end of the line (a formation that reaches beyond it) the whole line counts.
        return x > line[line.Count - 1].x ? along[line.Count - 1] : 0;
    }
    // Faces steeper than this (in degrees, sin .85) use the cliff band.
    const float SteepSine = .85f;
    // Draws one stretch of a floor line: top band runs on gentle faces, the cliff band on steep
    // runs. Top bands end under the painted corner piece of a convex corner, or round over it
    // with a taper where no corner piece fits; at the foot of a face they simply meet it.
    void DrawFloor(List<Vector2> line, float[] along, float from, float to, Material top, CaveTerrainKit.Band band,
        System.Func<float, float> depthOf, Material cliff, List<Vector2> gaps, bool rockyStart = false, bool rockyEnd = false)
    {
        var pieces = new List<Vector2> { new Vector2(from, to) };
        foreach (var gap in gaps)
        {
            var next = new List<Vector2>();
            foreach (var piece in pieces)
            {
                if (gap.y <= piece.x || gap.x >= piece.y) { next.Add(piece); continue; }
                if (gap.x > piece.x) next.Add(new Vector2(piece.x, gap.x));
                if (gap.y < piece.y) next.Add(new Vector2(gap.y, piece.y));
            }
            pieces = next;
        }
        foreach (var piece in pieces) if (piece.y - piece.x > .3f) DrawStretch(line, along, piece.x, piece.y, top, band, depthOf, cliff, rockyStart, rockyEnd);
    }
    void DrawStretch(List<Vector2> line, float[] along, float from, float to, Material top, CaveTerrainKit.Band band,
        System.Func<float, float> depthOf, Material cliff, bool rockyStart, bool rockyEnd)
    {
        // Steep runs, measured on a short tangent so each face is found where it really is. Faces
        // shorter than a metre (a boulder's flank) keep the top band, which wraps them whole.
        const float shortest = .95f;
        var runs = new List<Vector2>(); float runStart = -1;
        for (float s = from; s <= to; s += .05f)
        {
            var tangent = (PointAlong(line, along, s + .2f) - PointAlong(line, along, s - .2f)).normalized;
            bool steep = Mathf.Abs(tangent.y) > SteepSine;
            if (steep && runStart < 0) runStart = s;
            if (!steep && runStart >= 0) { if (s - runStart > shortest) runs.Add(new Vector2(runStart, s)); runStart = -1; }
        }
        if (runStart >= 0 && to - runStart > shortest) runs.Add(new Vector2(runStart, to));
        bool Convex(float s)
        {
            var before = (PointAlong(line, along, s) - PointAlong(line, along, s - .6f)).normalized;
            var after = (PointAlong(line, along, s + .6f) - PointAlong(line, along, s)).normalized;
            return before.x * after.y - before.y * after.x < 0;
        }
        float cursor = from; bool taper = true;
        foreach (var run in runs)
        {
            bool convexStart = Convex(run.x), convexEnd = Convex(run.y);
            // The top band rounds over a convex corner and simply meets the foot of a face.
            float topEnd = convexStart ? run.x + .6f : run.x + .12f;
            DrawBand(line, top, band, 0, taper, convexStart, depthOf, from: cursor, to: topEnd, rockyStart: rockyStart, rockyEnd: rockyEnd);
            bool rising = PointAlong(line, along, run.y).y > PointAlong(line, along, run.x).y;
            DrawBand(line, cliff, CaveTerrainKit.Band.Side, -3.015f, true, true,
                from: run.x - .3f, to: run.y + .3f, facing: Facing.Normal, flip: rising ? -1 : 1, rockyStart: rockyStart, rockyEnd: rockyEnd);
            cursor = convexEnd ? run.y - .6f : run.y - .12f;
            taper = convexEnd;
        }
        DrawBand(line, top, band, 0, taper, true, depthOf, from: cursor, to: to, rockyStart: rockyStart, rockyEnd: rockyEnd);
    }
    // A formation painting: one quad over its frame, clipped to the collision silhouette it was painted for.
    void DrawFormation(CaveTerrainKit.Formation formation)
    {
        var material = RockMaterial(); material.mainTexture = CaveTerrainKit.Load(formation.Texture);
        // Drawn before the solid bodies: the stone a painting covers is then never shaded at all.
        material.EnableKeyword("CAVE_SHELF"); material.renderQueue = 1990;
        var frame = formation.Frame;
        if (string.IsNullOrEmpty(formation.Cells)) { MeshObject("Cave formation " + formation.Texture, Rectangle(frame), frame, formation.Depth, material); return; }
        // Only the painted cells: each row's runs of cells become one quad.
        var parts = formation.Cells.Split(':'); int columns = int.Parse(parts[0]); var rows = parts[1].Split(',');
        float cellWidth = frame.width / columns, cellHeight = frame.height / rows.Length;
        var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var triangles = new List<int>();
        for (int r = 0; r < rows.Length; r++)
        {
            long bits = System.Convert.ToInt64(rows[r], 16);
            float top = frame.yMax - r * cellHeight, bottom = top - cellHeight;
            for (int c = 0; c < columns;)
            {
                if ((bits >> c & 1) == 0) { c++; continue; }
                int end = c; while (end < columns && (bits >> end & 1) == 1) end++;
                float left = frame.x + c * cellWidth, right = frame.x + end * cellWidth;
                int start = vertices.Count;
                foreach (var corner in new[] { new Vector2(left, bottom), new Vector2(right, bottom), new Vector2(left, top), new Vector2(right, top) })
                {
                    vertices.Add(new Vector3(corner.x, corner.y, formation.Depth));
                    uv.Add(new Vector2((corner.x - frame.x) / frame.width, (corner.y - frame.y) / frame.height));
                }
                triangles.AddRange(new[] { start, start + 2, start + 1, start + 1, start + 2, start + 3 });
                c = end;
            }
        }
        var mesh = new Mesh { name = "Cave formation " + formation.Texture }; owned.Add(mesh);
        mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(triangles, 0); mesh.RecalculateBounds();
        var item = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer)); item.transform.SetParent(transform, false);
        item.GetComponent<MeshFilter>().sharedMesh = mesh; item.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
    static CaveTerrainKit.Formation Formation(string name) =>
        System.Array.Find(CaveTerrainKit.Formations, f => f.Texture.EndsWith(name));
    // Whether a floor-line painting covers the floor at this x.
    static bool Painted(float x) => System.Array.Exists(CaveTerrainKit.Formations, f => f.OnFloor && f.Left <= x && x <= f.Right);
    // Where the bed slopes into the water line on the lake's left side.
    static float LakeShore()
    {
        var bed = CaveTerrainLayout.BedCrest;
        for (int i = 1; i < bed.Length; i++)
            if (bed[i].x > 90 && bed[i - 1].y >= CaveTerrainLayout.LakeLevel && bed[i].y < CaveTerrainLayout.LakeLevel)
                return Mathf.Lerp(bed[i - 1].x, bed[i].x, Mathf.InverseLerp(bed[i - 1].y, bed[i].y, CaveTerrainLayout.LakeLevel));
        return 95.6f;
    }
    static float[] ArcLengths(IList<Vector2> line)
    {
        var along = new float[line.Count];
        for (int i = 1; i < line.Count; i++) along[i] = along[i - 1] + Vector2.Distance(line[i], line[i - 1]);
        return along;
    }
    static Vector2 PointAlong(IList<Vector2> line, float[] along, float distance)
    {
        if (distance <= 0) return line[0];
        if (distance >= along[line.Count - 1]) return line[line.Count - 1];
        int i = System.Array.BinarySearch(along, distance);
        if (i >= 0) return line[i];
        i = ~i;
        return Vector2.Lerp(line[i - 1], line[i], Mathf.InverseLerp(along[i - 1], along[i], distance));
    }
    enum Facing { Upright, Normal, Hanging }
    // Lays one kit band along a contour, or the stretch from..to of it, at constant scale: u is arc
    // length (times flip, from uStart), so the band never stretches. Upright bands stand straight
    // on gentle faces and turn with steeper ones; Normal bands (cliff faces) follow the face;
    // roof bands hang straight except where they wrap the daylight bluff. rockyStart and rockyEnd
    // break a band off like rock where it starts or ends with its contour (a free bank end).
    void DrawBand(IList<Vector2> line, Material material, CaveTerrainKit.Band band, float depth,
        bool taperStart = false, bool taperEnd = false, System.Func<float, float> depthOf = null, System.Func<Vector2, float> insideOf = null,
        float from = 0, float to = float.MaxValue, Facing facing = Facing.Upright, float flip = 1, float uStart = 0, float shift = 0,
        bool rockyStart = false, bool rockyEnd = false)
    {
        var full = ArcLengths(line);
        from = Mathf.Max(0, from); to = Mathf.Min(full[line.Count - 1], to);
        if (to - from < .05f) return;
        // Every vertex of the contour, plus a station every half metre, so the tapered ends (a
        // distance interpolated across each quad) stay round even along long straight stretches.
        var stations = new List<float> { from };
        for (int i = 0; i < line.Count; i++)
        {
            float s = full[i];
            if (s <= from + .01f || s >= to - .01f) continue;
            while (stations[stations.Count - 1] + .5f < s - .05f) stations.Add(stations[stations.Count - 1] + .5f);
            stations.Add(s);
        }
        while (stations[stations.Count - 1] + .5f < to - .05f) stations.Add(stations[stations.Count - 1] + .5f);
        stations.Add(to);
        int count = stations.Count;
        var vertices = new Vector3[count * 2];
        var uv = new Vector2[vertices.Length];
        var ends = new List<Vector4>(vertices.Length);
        var triangles = new int[(count - 1) * 6];
        float smoothing = facing == Facing.Normal ? .5f : 1.6f;
        for (int i = 0; i < count; i++)
        {
            float s = stations[i];
            var p = PointAlong(line, full, s);
            var tangent = (PointAlong(line, full, s + smoothing) - PointAlong(line, full, s - smoothing)).normalized;
            var normal = band.Hanging ? new Vector2(-tangent.y, tangent.x) : new Vector2(tangent.y, -tangent.x);
            Vector2 inside = band.Hanging ? Vector2.up : Vector2.down;
            float steep = facing == Facing.Normal ? 1 : facing == Facing.Hanging ? (p.x > 202 ? 1 : 0) :
                Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.57f, SteepSine, Mathf.Abs(normal.x)));
            inside = Vector2.Lerp(inside, normal, steep).normalized;
            float outside = band.Outside, body = band.Inside;
            if (insideOf != null) body = Mathf.Clamp(insideOf(p), .05f, body);
            float z = depthOf != null ? depthOf(p.x) : depth;
            int j = 2 * i;
            vertices[j] = (Vector3)(p + inside * (shift - outside)) + Vector3.forward * z;
            vertices[j + 1] = (Vector3)(p + inside * (shift + body)) + Vector3.forward * z;
            float u = uStart + flip * s;
            uv[j] = new Vector2(u, -outside); uv[j + 1] = new Vector2(u, body);
            float toEnd = Mathf.Min(taperStart ? s - from : 99, taperEnd ? to - s : 99);
            // Free bank ends break off like rock (see the shader); other free ends taper round.
            bool end = full[line.Count - 1] - to < .01f;
            float rocky = rockyStart && taperStart && from < .01f && s - from < 2 || rockyEnd && taperEnd && end && to - s < 2 ? 1 : 0;
            ends.Add(new Vector4(toEnd, outside, body, rocky)); ends.Add(new Vector4(toEnd, outside, body, rocky));
            if (i + 1 == count) continue;
            int t = 6 * i;
            triangles[t] = j; triangles[t + 1] = j + 1; triangles[t + 2] = j + 2;
            triangles[t + 3] = j + 2; triangles[t + 4] = j + 1; triangles[t + 5] = j + 3;
        }
        var mesh = new Mesh { name = "Cave kit band", vertices = vertices, uv = uv, triangles = triangles };
        mesh.SetUVs(1, ends);
        owned.Add(mesh); mesh.RecalculateBounds();
        var item = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
        item.transform.SetParent(transform, false);
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        item.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
