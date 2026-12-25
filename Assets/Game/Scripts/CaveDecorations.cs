using System.Collections.Generic;
using UnityEngine;

// Plants, roots, hall dressing, light shafts and the waterfall lake from the cave terrain kit.
// Positions come from the same contours the bands follow and a fixed seed, so the dressing
// follows when terrain moves. Everything sits just behind the solid bodies, so the rock itself
// hides each base or root cap, and each sheet is a single mesh.
public sealed partial class CaveEntryStudy
{
    // Hand-placed paintings and plants keep their space.
    static readonly Vector2[] Reserved ={new Vector2(41,55),new Vector2(91.5f,104.6f),new Vector2(124,142),
        new Vector2(20.2f,23.3f),new Vector2(32.7f,36.1f),new Vector2(77.6f,80.1f),
        new Vector2(104.9f,107.9f),new Vector2(149.9f,152.1f),new Vector2(168.9f,172.2f),new Vector2(187.6f,190.6f)};
    static float Seed(float x, float salt) => Mathf.Repeat(Mathf.Sin(x * 12.9898f + salt * 78.233f) * 43758.5453f, 1);
    static bool IsReserved(float x) { foreach (var span in Reserved) if (x > span.x && x < span.y) return true; return false; }

    void AddDecorations(List<List<Vector2>> floors, IList<Vector2> roof)
    {
        const float depth = 1;
        var floorSheet = new SpriteSheet(CaveTerrainKit.PropSheet);
        foreach (var line in floors)
        {
            var along = ArcLengths(line); float length = along[line.Count - 1];
            for (float s = 2.5f + 3 * Seed(line[0].x, 1); s < length - 1.5f; s += 2.4f + 3.4f * Seed(s + line[0].x, 2))
            {
                var p = PointAlong(line, along, s);
                var tangent = (PointAlong(line, along, s + .6f) - PointAlong(line, along, s - .6f)).normalized;
                // Only on gentle floors inside the cave, never in front of a hand-placed painting.
                if (Mathf.Abs(tangent.y) > .3f || p.x < 10 || p.x > 200 || IsReserved(p.x)) continue;
                var sprite = CaveTerrainKit.FloorSprites[Mathf.FloorToInt(Seed(p.x, 3) * CaveTerrainKit.FloorSprites.Length) % CaveTerrainKit.FloorSprites.Length];
                float scale = (.8f + .35f * Seed(p.x, 4)) / CaveTerrainKit.PropPixelsPerMetre;
                // The base sinks below the contour, where the band and body hide it.
                floorSheet.Add(sprite, new Vector2(p.x, p.y - .15f), scale, Seed(p.x, 5) > .5f, false, depth);
            }
        }
        var floorPath = CaveTerrainLayout.Path(); floorPath.Sort((a, b) => a.x.CompareTo(b.x));
        float FloorBelow(float x)
        {
            for (int i = 1; i < floorPath.Count; i++)
                if (floorPath[i].x >= x)
                    return Mathf.Lerp(floorPath[i - 1].y, floorPath[i].y, Mathf.InverseLerp(floorPath[i - 1].x, floorPath[i].x, x));
            return floorPath[floorPath.Count - 1].y;
        }
        var hangingSheet = new SpriteSheet(CaveTerrainKit.PropSheet);
        var roofAlong = ArcLengths(roof);
        for (float s = 4; s < roofAlong[roof.Count - 1]; s += 2.2f + 3.8f * Seed(s, 6))
        {
            var p = PointAlong(roof, roofAlong, s);
            if (p.x < 12 || p.x > 182 || IsReserved(p.x)) continue;
            // Never hang more than about half way down to the path below.
            float room = .45f * (p.y - FloorBelow(p.x));
            float scale = (.75f + .3f * Seed(p.x, 7)) / CaveTerrainKit.PropPixelsPerMetre;
            int first = Mathf.FloorToInt(Seed(p.x, 8) * CaveTerrainKit.HangingSprites.Length);
            for (int k = 0; k < CaveTerrainKit.HangingSprites.Length; k++)
            {
                var sprite = CaveTerrainKit.HangingSprites[(first + k) % CaveTerrainKit.HangingSprites.Length];
                if ((sprite.height - CaveTerrainKit.HangingCap) * scale > room) continue;
                hangingSheet.Add(sprite, new Vector2(p.x, p.y + CaveTerrainKit.HangingCap * scale), scale, Seed(p.x, 9) > .5f, true, depth);
                break;
            }
        }
        // A dimmer, larger layer on the back wall gives the chamber depth: roots and ivy run down
        // from the roof line and ferns grow along the foot of the wall behind the paths.
        var backSheet = new SpriteSheet(CaveTerrainKit.PropSheet); var backFloor = new SpriteSheet(CaveTerrainKit.PropSheet);
        for (float s = 1.5f; s < roofAlong[roof.Count - 1]; s += 2.6f + 3.2f * Seed(s, 10))
        {
            var p = PointAlong(roof, roofAlong, s);
            if (p.x < 12 || p.x > 182 || p.x > 90 && p.x < 102) continue;
            float scale = (1.3f + .5f * Seed(p.x, 11)) / CaveTerrainKit.PropPixelsPerMetre;
            int pick = new[] { 0, 1, 3, 5 }[Mathf.FloorToInt(Seed(p.x, 12) * 4) % 4];
            backSheet.Add(CaveTerrainKit.HangingSprites[pick], new Vector2(p.x, p.y + .6f), scale, Seed(p.x, 13) > .5f, true, 1.95f);
        }
        foreach (var line in floors)
        {
            var along = ArcLengths(line); float length = along[line.Count - 1];
            for (float s = 1 + 2 * Seed(line[0].x, 14); s < length - 1; s += 2.8f + 3 * Seed(s + line[0].x, 15))
            {
                var p = PointAlong(line, along, s);
                if (p.x < 10 || p.x > 200 || p.x > 90 && p.x < 102) continue;
                var sprite = CaveTerrainKit.FloorSprites[new[] { 0, 3, 5, 7 }[Mathf.FloorToInt(Seed(p.x, 16) * 4) % 4]];
                backFloor.Add(sprite, new Vector2(p.x, p.y - .4f), (1.2f + .5f * Seed(p.x, 17)) / CaveTerrainKit.PropPixelsPerMetre, Seed(p.x, 18) > .5f, false, 1.95f);
            }
        }
        // Richer clusters along the first hall: a few props grouped together rather than one each.
        foreach (var cluster in new[] { new Vector3(24, 0, 2), new Vector3(30.2f, 5, 1), new Vector3(37, 2, 6), new Vector3(39.8f, 4, 0), new Vector3(56.5f, 1, 6) })
        {
            for (int k = 0; k < 3; k++)
            {
                float x = cluster.x + (k - 1) * .55f + .2f * Seed(cluster.x, 20 + k);
                int pick = (int)(k == 1 ? cluster.z : k == 0 ? cluster.y : (cluster.y + cluster.z + 3) % 8);
                var ground = new Vector2(x, FloorAt(floors[0], x));
                float scale = (k == 1 ? 1.05f : .75f) * (.85f + .25f * Seed(x, 21)) / CaveTerrainKit.PropPixelsPerMetre;
                floorSheet.Add(CaveTerrainKit.FloorSprites[pick], ground + Vector2.down * .15f, scale, Seed(x, 22) > .5f, false, depth + .02f * k);
            }
        }
        // A second, denser layer of plants: moss, ferns, mushrooms, ivy and grass tufts along the
        // floors (slopes too) and ivy, roots and moss fringes under the roof, all in one mesh.
        var foliage = new SpriteSheet(CaveTerrainKit.PropSheet);
        foreach (var line in floors)
        {
            var along = ArcLengths(line); float length = along[line.Count - 1];
            for (float s = 1.2f + 2 * Seed(line[0].x, 30); s < length - 1; s += 1.5f + 2.6f * Seed(s + line[0].x, 31))
            {
                var p = PointAlong(line, along, s);
                var tangent = (PointAlong(line, along, s + .5f) - PointAlong(line, along, s - .5f)).normalized;
                if (Mathf.Abs(tangent.y) > .62f || p.x < 5 || p.x > 205 || p.x > 94.5f && p.x < 104.6f || IsReserved(p.x)) continue;
                var sprite = CaveTerrainKit.FoliageStanding[Mathf.FloorToInt(Seed(p.x, 32) * 5) % 5];
                float scale = (.55f + .4f * Seed(p.x, 33)) / CaveTerrainKit.PropPixelsPerMetre;
                // On a slope the base sinks further, so its downhill side never floats.
                float sink = .12f + Mathf.Abs(tangent.y) * sprite.width * scale * .45f;
                foliage.Add(sprite, new Vector2(p.x, p.y - sink), scale, Seed(p.x, 34) > .5f, false, depth + .01f);
            }
        }
        for (float s = 2.6f; s < roofAlong[roof.Count - 1]; s += 2.4f + 2.8f * Seed(s, 35))
        {
            var p = PointAlong(roof, roofAlong, s);
            if (p.x < 6 || p.x > 204 || IsReserved(p.x)) continue;
            float room = .45f * (p.y - FloorBelow(p.x));
            float scale = (.6f + .35f * Seed(p.x, 36)) / CaveTerrainKit.PropPixelsPerMetre;
            var sprite = CaveTerrainKit.FoliageHanging[Mathf.FloorToInt(Seed(p.x, 37) * 3) % 3];
            if (sprite.height * scale > room) sprite = CaveTerrainKit.FoliageHanging[2];
            if (sprite.height * scale > room) continue;
            foliage.Add(sprite, new Vector2(p.x, p.y + .08f), scale, Seed(p.x, 38) > .5f, true, depth + .01f);
        }
        DrawSheet("Cave foliage", foliage, CaveTerrainKit.Foliage);
        DrawSheet("Cave floor plants", floorSheet, CaveTerrainKit.FloorProps);
        DrawSheet("Cave hanging roots", hangingSheet, CaveTerrainKit.HangingProps);
        DrawSheet("Cave back wall roots", backSheet, CaveTerrainKit.HangingProps, .5f);
        DrawSheet("Cave back wall plants", backFloor, CaveTerrainKit.FloorProps, .5f);
        AddHallDepth(floors[0]);
        AddLake(floors[0]);
    }
    static float FloorAt(IList<Vector2> line, float x)
    {
        for (int i = 1; i < line.Count; i++)
            if (line[i].x >= x && line[i - 1].x <= x)
                return Mathf.Lerp(line[i - 1].y, line[i].y, Mathf.InverseLerp(line[i - 1].x, line[i].x, x));
        return line[0].y;
    }
    // The first hall gets depth behind the path: rock formations and ruin fragments in the
    // middle distance, dimmer than the playable stone, and light falling through cracks in the
    // roof under the river, with dust drifting in it.
    void AddHallDepth(IList<Vector2> floor)
    {
        var hall = new SpriteSheet(CaveTerrainKit.PropSheet);
        // x, sprite, height in metres, mirrored
        foreach (var item in new[]{new Vector4(19.6f,0,2.2f,0),new Vector4(23.4f,6,.85f,1),new Vector4(31.4f,1,2.5f,0),
            new Vector4(35.9f,7,1.3f,1),new Vector4(38.6f,3,1.75f,0),new Vector4(41.2f,2,1,0),new Vector4(54.7f,5,2.6f,1)})
        {
            var sprite = CaveTerrainKit.HallSprites[(int)item.y];
            var ground = new Vector2(item.x, FloorAt(floor, item.x) - .22f);
            hall.Add(sprite, ground, item.z / sprite.height, item.w > .5f, false, 1.15f);
        }
        DrawSheet("First hall formations and ruins", hall, CaveTerrainKit.HallDressing, .62f);
        // Light shafts: x at the roof, lean (x shift to the floor), width at the roof.
        var shaft = RockMaterial(1); shaft.EnableKeyword("CAVE_SHAFT"); Translucent(shaft, 3000); animated.Add(shaft);
        var vertices = new List<Vector3>(); var uv = new List<Vector2>(); var phase = new List<Vector4>(); var triangles = new List<int>();
        foreach (var beam in new[] { new Vector3(22.5f, 1.6f, 1), new Vector3(33.2f, 1.9f, 1.5f), new Vector3(48.5f, 1.5f, 1.2f) })
        {
            float top = CaveRoute.Ceiling(beam.x) + .15f, bottom = FloorAt(floor, beam.x + beam.y) - .3f;
            int start = vertices.Count;
            vertices.Add(new Vector3(beam.x - beam.z / 2, top, 1.5f)); vertices.Add(new Vector3(beam.x + beam.z / 2, top, 1.5f));
            vertices.Add(new Vector3(beam.x + beam.y - beam.z * 1.1f, bottom, 1.5f)); vertices.Add(new Vector3(beam.x + beam.y + beam.z * 1.1f, bottom, 1.5f));
            uv.AddRange(new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) });
            for (int k = 0; k < 4; k++) phase.Add(new Vector4(beam.x, 1, 0, 0));
            triangles.AddRange(new[] { start, start + 2, start + 1, start + 1, start + 2, start + 3 });
        }
        Effect("Roof crack light shafts", vertices, uv, phase, triangles, shaft);
    }
    // Effects use premultiplied blending: water covers what is behind it, light is added to it.
    static void Translucent(Material material, int queue)
    {
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0); material.renderQueue = queue;
    }
    MeshRenderer Effect(string name, List<Vector3> vertices, List<Vector2> uv, List<Vector4> phase, List<int> triangles, Material material, int order = 0)
    {
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetUVs(1, phase); mesh.SetTriangles(triangles, 0);
        owned.Add(mesh); mesh.RecalculateBounds();
        var item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        item.transform.SetParent(transform, false);
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = item.GetComponent<MeshRenderer>(); renderer.sharedMaterial = material; renderer.sortingOrder = order;
        return renderer;
    }
    readonly List<Material> animated = new List<Material>();
    // A wide, shallow lake fills the bowl under the waterfall: the main river's water, graded
    // for the cave, fills the space between the bed and the water line and meets the rock at
    // both ends. It is drawn in front of Mika and the river shell, so she wades in it up to her belly; pebbles lie on
    // its bed, soft foam and mist rise where the fall lands. Scenery only: wading changes nothing.
    void AddLake(IList<Vector2> floor)
    {
        float level = CaveTerrainLayout.LakeLevel, left = LakeShore() - .05f, right = 104.06f;
        var lake = new Vector4(level, left, right, 1);
        if (grottoWall) grottoWall.SetVector("_Lake", lake);
        var water = RockMaterial(1); water.mainTexture = Resources.Load<Texture2D>(CaveTerrainKit.RiverWater);
        water.EnableKeyword("CAVE_WATER"); water.SetVector("_Lake", lake); Translucent(water, 3000); animated.Add(water);
        var strip = new List<Vector3>(); var stripUV = new List<Vector2>(); var stripPhase = new List<Vector4>(); var stripTriangles = new List<int>();
        for (float x = left; x <= right + .001f; x = x + .2f > right && x < right ? right : x + .2f)
        {
            int start = strip.Count;
            strip.Add(new Vector3(x, Mathf.Min(FloorAt(floor, x) - .14f, level), -3.12f)); strip.Add(new Vector3(x, level + .05f, -3.12f));
            stripUV.Add(new Vector2(x, 0)); stripUV.Add(new Vector2(x, 1));
            stripPhase.Add(Vector4.zero); stripPhase.Add(Vector4.zero);
            if (x < right) stripTriangles.AddRange(new[] { start, start + 1, start + 2, start + 2, start + 1, start + 3 });
        }
        // Sorted above the curiosities as well as Mika, so the river shell in the lake lies under the water line.
        Effect("Waterfall lake water", strip, stripUV, stripPhase, stripTriangles, water, 24);
        // Soft foam and mist where the fall lands; a thin drift of foam on the water.
        var glow = RockMaterial(1); glow.mainTexture = CaveTerrainKit.Load(CaveTerrainKit.LakeFoam);
        glow.EnableKeyword("CAVE_GLOW"); Translucent(glow, 3000); animated.Add(glow);
        var sheet = new SpriteSheet(CaveTerrainKit.PropSheet); var phase = new List<Vector4>();
        void Light(int sprite, float x, float bottom, float width, float z, float strength, bool flip)
        {
            var rect = CaveTerrainKit.FoamSprites[sprite];
            sheet.Add(rect, new Vector2(x, bottom), width / rect.width, flip, false, z);
            for (int k = 0; k < 4; k++) phase.Add(new Vector4(x * 1.7f + sprite, strength, 0, 0));
        }
        const float fall = 96.3f;
        Light(1, fall + .2f, level - .05f, 3, 1.83f, .3f, false);
        Light(0, fall, level - .04f, 1.9f, 1.8f, .5f, false);
        Light(0, fall + .1f, level - .05f, 1.5f, 1.79f, .35f, true);
        Light(2, fall + 2.2f, level - .06f, 4.6f, 1.8f, .4f, false);
        Effect("Waterfall foam and mist", sheet.Vertices, sheet.UV, phase, sheet.Triangles, glow);
    }
    void DrawSheet(string name, SpriteSheet sheet, string texture, float shade = 1)
    {
        if (sheet.Vertices.Count == 0) return;
        var material = RockMaterial(shade);
        material.mainTexture = CaveTerrainKit.Load(texture);
        material.EnableKeyword("CAVE_SHELF");
        var mesh = new Mesh { name = name };
        mesh.SetVertices(sheet.Vertices); mesh.SetUVs(0, sheet.UV); mesh.SetTriangles(sheet.Triangles, 0);
        owned.Add(mesh); mesh.RecalculateBounds();
        var item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        item.transform.SetParent(transform, false);
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        item.GetComponent<MeshRenderer>().sharedMaterial = material;
    }
    sealed class SpriteSheet
    {
        readonly Vector2Int size;
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Vector2> UV = new List<Vector2>();
        public readonly List<int> Triangles = new List<int>();
        public SpriteSheet(Vector2Int size) { this.size = size; }
        // Anchors a sprite at the middle of its bottom edge, or of its top edge when it hangs.
        public void Add(RectInt sprite, Vector2 anchor, float scale, bool flip, bool hanging, float z)
        {
            float width = sprite.width * scale, height = sprite.height * scale;
            float bottom = hanging ? anchor.y - height : anchor.y;
            int start = Vertices.Count;
            for (int corner = 0; corner < 4; corner++)
            {
                int right = corner & 1, top = corner >> 1;
                Vertices.Add(new Vector3(anchor.x + (right - .5f) * width, bottom + top * height, z));
                int u = (right == 1) != flip ? sprite.xMax : sprite.xMin;
                UV.Add(new Vector2(u / (float)size.x, 1 - (top == 1 ? sprite.yMin : sprite.yMax) / (float)size.y));
            }
            Triangles.AddRange(new[] { start, start + 2, start + 1, start + 1, start + 2, start + 3 });
        }
    }
}
