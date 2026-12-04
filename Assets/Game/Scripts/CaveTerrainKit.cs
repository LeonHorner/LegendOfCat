using UnityEngine;

// The modular cave terrain kit. Every texture wraps seamlessly and is drawn at one texel
// density (170 source pixels per metre), so contours can be moved, lengthened or added
// without new artwork: the stone tile fills solid bodies in world space and each band
// follows a contour by arc length, laid over the stone as a cut-out.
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
        // Rows are measured in the processed 1344 x 360 source. The contour sits at the deepest
        // gap between boulder tops (or roof lobes), so the solid body's straight edge never
        // shows between them; the turf contour is the top of its moss mat, below the flowers.
        public static readonly Band Ledge=new Band("cave-kit-ledge",1344,360,60,26,334,false);
        public static readonly Band Turf=new Band("cave-kit-turf",1344,360,80,30,304,false);
        public static readonly Band Ceiling=new Band("cave-kit-ceiling",1344,360,225,326,36,true);
    }
    public static readonly string[] Textures={StoneTexture,Band.Ledge.Texture,Band.Ceiling.Texture,Band.Turf.Texture};
    public static Texture2D Load(string name)=>Resources.Load<Texture2D>(Folder+name);
}
