using UnityEngine;

// The modular cave terrain kit. Every texture is drawn at one texel density (170 source pixels
// per metre), so contours can be moved, lengthened or added without new artwork: the stone tile
// fills solid bodies in world space, each band follows a contour by arc length, laid over the
// stone as a cut-out, and painted corner pieces wrap convex corners. The art is generated from
// the main route's paintings (prompts and processing in tools/cave-kit/).
public static class CaveTerrainKit
{
    public const string Folder="GoldenRiver/Descent/";
    public const string StoneTexture="cave-kit-stone";
    public const float PixelsPerMetre=170;
    // The 1024 pixel stone tile.
    public const float StoneSize=1024/PixelsPerMetre;

    public sealed class Band
    {
        public readonly string Texture;
        // Width and height in metres and the contour's v coordinate in the band.
        public readonly Vector4 Size;
        // How far the painted band reaches past the contour into the air, and into the rock.
        public readonly float Outside,Inside;
        public readonly bool Hanging;
        Band(string texture,int width,int height,int contourRow,int outerRow,int innerRow,bool hanging)
        {
            Texture=texture;Hanging=hanging;
            Size=new Vector4(width/PixelsPerMetre,height/PixelsPerMetre,1-contourRow/(float)height,0);
            Outside=Mathf.Abs(contourRow-outerRow)/PixelsPerMetre;Inside=Mathf.Abs(innerRow-contourRow)/PixelsPerMetre;
        }
        // Rows are measured in the processed textures by tools/cave-kit/process-kit.py. The contour
        // sits at the deepest gap between boulder tops (or roof lobes, or cliff facets), so the solid
        // body's straight edge never shows between them; the turf contour is the top of its grass mat.
        public static readonly Band Ledge=new Band("cave-kit-ledge",1344,380,86,65,315,false);
        public static readonly Band Turf=new Band("cave-kit-turf",1344,380,94,49,332,false);
        // Steep faces: the cliff runs along the face, air on the top rows, rock below.
        public static readonly Band Side=new Band("cave-kit-side",1344,325,45,14,297,false);
        public static readonly Band Ceiling=new Band("cave-kit-ceiling",1344,380,282,324,57,true);
        // One piece, not repeated: bare cave boulders on the left gain moss, then the turf's grass.
        public static readonly Band Transition=new Band("cave-kit-transition",1205,380,111,65,322,false);
    }
    // A convex corner painted with the air above and to the right: the top arm runs left from the
    // vertex (where the top and face lines meet), the face arm runs down from it. Its painted arc
    // has CaveTerrainLayout.CornerArtRadius; mirrored, it serves corners facing the other way.
    public sealed class Corner
    {
        public readonly string Texture;
        public readonly Vector2Int Size;
        public readonly Vector2 Vertex;
        Corner(string texture,int width,int height,float vertexX,float vertexY)
        {Texture=texture;Size=new Vector2Int(width,height);Vertex=new Vector2(vertexX,vertexY);}
        public static readonly Corner Turf=new Corner("cave-kit-corner-turf",398,374,369,56);
        public static readonly Corner Ledge=new Corner("cave-kit-corner-ledge",439,460,431,15);
    }
    // Decoration sheets (1536 x 1024), drawn at their own density.
    public const string FloorProps="cave-kit-floor-props",HangingProps="cave-kit-hanging-props",HallDressing="cave-kit-hall-dressing";
    public const float PropPixelsPerMetre=220;
    public static readonly Vector2Int PropSheet=new Vector2Int(1536,1024);
    // Sprite rectangles in source pixels: x, y from the top, width, height. Floor sprites stand on
    // their bottom edge; hanging sprites start with a small rock cap that is buried in the roof.
    public static readonly RectInt[] FloorSprites={
        new RectInt(29,178,403,267),new RectInt(464,306,341,137),new RectInt(895,257,223,185),new RectInt(1211,152,253,288),
        new RectInt(60,714,257,119),new RectInt(365,626,385,211),new RectInt(789,629,364,209),new RectInt(1215,645,269,193)};
    public static readonly RectInt[] HangingSprites={
        new RectInt(43,150,205,753),new RectInt(332,151,168,534),new RectInt(570,150,180,283),
        new RectInt(821,151,176,465),new RectInt(1072,151,196,264),new RectInt(1344,152,130,641)};
    public const int HangingCap=44;
    // Mid-ground hall dressing: stalagmites, a broken column, a fallen arch, an outcrop, ruin
    // blocks, a rock pillar, a pebble pile and a pedestal.
    public static readonly RectInt[] HallSprites={
        new RectInt(38,123,315,321),new RectInt(426,81,252,364),new RectInt(728,264,371,181),new RectInt(1138,174,363,272),
        new RectInt(32,725,365,218),new RectInt(447,530,272,413),new RectInt(768,806,338,140),new RectInt(1193,692,288,253)};
    // The back wall of a cave hall: recesses between rock pillars, wrapping left to right.
    public const string BackWall="cave-kit-back-wall";
    public static readonly Vector2Int BackWallSize=new Vector2Int(1536,1024);
    // The lake: a surface band (far shore at row 51, near water line at row 229 of 280) and light
    // painted on black, drawn additively: a splash, mist, floating foam and ripple rings.
    public const string LakeSurface="cave-kit-lake-surface",LakeSplash="cave-kit-lake-splash";
    public static readonly Vector2Int LakeSurfaceSize=new Vector2Int(1344,280);
    public const int LakeFarShore=51,LakeWaterLine=229;
    public static readonly RectInt[] SplashSprites={
        new RectInt(65,205,629,313),new RectInt(804,199,659,326),new RectInt(54,740,689,62),new RectInt(864,753,600,51)};
    public static readonly string[] Textures={StoneTexture,Band.Ledge.Texture,Band.Ceiling.Texture,Band.Turf.Texture,Band.Side.Texture,
        Band.Transition.Texture,BackWall,LakeSurface};
    public static readonly string[] Sprites={FloorProps,HangingProps,HallDressing,Corner.Turf.Texture,Corner.Ledge.Texture,LakeSplash};
    public static Texture2D Load(string name)=>Resources.Load<Texture2D>(Folder+name);
}
