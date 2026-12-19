using UnityEngine;

// The modular cave terrain kit. Every texture is drawn at one texel density (170 source pixels
// per metre), so contours can be moved, lengthened or added without new artwork: the stone tile
// fills solid bodies in world space and each band follows a contour by arc length, laid over the
// stone as a cut-out. A few formations are single paintings made for their silhouette. The art is
// generated from the main route's paintings (prompts and processing in tools/cave-kit/).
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
        // Pebbles on the lake bed, under the water.
        public static readonly Band LakeBed=new Band("cave-kit-lake-bed",1344,300,68,60,240,false);
    }
    // Formations that read as one object (a boulder, a rock column, a wall, a bank edge, a step)
    // are single paintings, generated to the collision silhouette and clipped to it, instead of
    // bands and corner pieces laid over each other. Frame: cave-local metres, x and y of the lower
    // left corner, width, height. Between Left and Right the floor bands give way to the painting.
    public sealed class Formation
    {
        public readonly string Texture;
        public readonly Rect Frame;
        public readonly bool Turf;
        // On the floor line the floor bands give way to the painting; elsewhere it owns its spot.
        public readonly bool OnFloor;
        // Depth in front of the cave's solid bodies (sunlit turf pieces sit a little further forward).
        public readonly float Depth;
        public Formation(string texture,float x,float y,float width,float height,bool turf=false,bool onFloor=true,float depth=0)
        {Texture=texture;Frame=new Rect(x,y,width,height);Turf=turf;OnFloor=onFloor;Depth=depth!=0?depth:turf?-3.07f:-3.04f;}
        public float Left=>Frame.xMin+.7f;
        public float Right=>Frame.xMax-.7f;
    }
    public static readonly Formation[] Formations={
        // A rock outcrop in the river hides where the water ends at the upstream bank: it stands in
        // front of the water.
        new Formation("cave-kit-formation-shore-spur",-9.2f,-5.8f,4.6f,4.6f,true,false,-3.1f),
        new Formation("cave-kit-formation-entrance-edge",-.5f,-3.6f,7.2f,4.8f,true),
        // The ramp down into the cave: stones grown into the rock, with no line between band and stone.
        new Formation("cave-kit-formation-ramp-upper",6,-10,7.8f,7.8f),
        new Formation("cave-kit-formation-ramp-lower",13.1f,-13.9f,8.2f,8.2f,depth:-3.045f),
        // The entrance crown's broken end above the river, with boulders at the water line.
        new Formation("cave-kit-formation-crown-end",16.6f,-4.6f,7.2f,7.2f,true,false),
        new Formation("cave-kit-formation-hall-boulder",22.6f,-15,8.4f,5.6f),
        new Formation("cave-kit-formation-cleft-steps",60.8f,-20.3f,9,6),
        new Formation("cave-kit-formation-spillway-wall",102.6f,-27.6f,7,7),
        new Formation("cave-kit-formation-spillway-steps",108.4f,-22.8f,7.2f,4.8f),
        new Formation("cave-kit-formation-seep-column",161.2f,-19.9f,9.9f,6.6f),
        // The broken face at the end of the second seep gully, below the daylight hollow.
        new Formation("cave-kit-formation-gully-end",180.2f,-16.2f,8.4f,8.4f),
        // The upper path's bluff over the exit: its broken left face and the slope between its treads.
        new Formation("cave-kit-formation-bluff",184.2f,-3.6f,9,9,true,false),
        new Formation("cave-kit-formation-hollow-drop",188.6f,-11.6f,7.2f,4.8f),
        new Formation("cave-kit-formation-riser",194.8f,-11.5f,7.2f,4.8f),
        // The daylight shore's end: a broken cliff stepping down to the river.
        new Formation("cave-kit-formation-shore-end",243.6f,-5,7,10.5f,true)};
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
    // More cave plants: a fern clump, pale mushrooms, ivy over a stone, a moss cushion and a grass
    // tuft stand on their bottom edge; an ivy curtain, a root tangle and a moss fringe hang from
    // their top edge.
    public const string Foliage="cave-kit-foliage";
    public static readonly RectInt[] FoliageStanding={
        new RectInt(389,111,378,212),new RectInt(841,139,205,186),new RectInt(1110,159,403,164),
        new RectInt(26,204,344,120),new RectInt(46,546,362,208)};
    public static readonly RectInt[] FoliageHanging={
        new RectInt(496,452,220,511),new RectInt(829,453,205,491),new RectInt(1154,446,294,266)};
    // Mid-ground hall dressing: stalagmites, a broken column, a fallen arch, an outcrop, ruin
    // blocks, a rock pillar, a pebble pile and a pedestal.
    public static readonly RectInt[] HallSprites={
        new RectInt(38,123,315,321),new RectInt(426,81,252,364),new RectInt(728,264,371,181),new RectInt(1138,174,363,272),
        new RectInt(32,725,365,218),new RectInt(447,530,272,413),new RectInt(768,806,338,140),new RectInt(1193,692,288,253)};
    // The back wall of a cave hall: recesses between rock pillars, wrapping left to right.
    public const string BackWall="cave-kit-back-wall";
    public static readonly Vector2Int BackWallSize=new Vector2Int(1536,1024);
    // The lake: its water is the main river's painting, graded for the cave; its bed a band of
    // submerged pebbles; foam and mist where the fall lands are light painted on black.
    public const string RiverWater="GoldenRiver/river-water-v2";
    public const string LakeFoam="cave-kit-lake-foam";
    // Splash, mist, floating foam.
    public static readonly RectInt[] FoamSprites={new RectInt(37,253,647,241),new RectInt(786,148,689,388),new RectInt(196,779,1144,63)};
    public static readonly string[] Textures={StoneTexture,Band.Ledge.Texture,Band.Ceiling.Texture,Band.Turf.Texture,Band.Side.Texture,
        Band.Transition.Texture,Band.LakeBed.Texture,BackWall};
    public static readonly string[] Sprites=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(
        new[]{FloorProps,HangingProps,HallDressing,LakeFoam,Foliage},System.Linq.Enumerable.Select(Formations,f=>f.Texture)));
    public static Texture2D Load(string name)=>Resources.Load<Texture2D>(Folder+name);
}
