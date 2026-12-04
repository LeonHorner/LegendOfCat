using UnityEngine;

// The modular cave terrain kit. Every texture wraps seamlessly and is drawn at one texel
// density (170 source pixels per metre), so contours can be moved, lengthened or added
// without new artwork: the stone tile fills solid bodies in world space and each strip
// follows a contour by arc length.
public static class CaveTerrainKit
{
    public const string Folder="GoldenRiver/Descent/";
    public const string StoneTexture="cave-kit-stone";
    public const float PixelsPerMetre=170;
    // The 1024 pixel stone tile.
    public const float StoneSize=1024/PixelsPerMetre;

    public sealed class Strip
    {
        public readonly string Texture;
        // Width and height in metres, the contour's v coordinate in the strip, and how far the
        // painted silhouette reaches past the contour (above a floor, below a roof).
        public readonly Vector4 Size;
        // Depth into the rock, in metres, over which the strip hands over to the stone tile.
        public readonly Vector2 Fade;
        public readonly bool Hanging;
        Strip(string texture,int width,int height,int contourRow,float outside,Vector2 fade,bool hanging)
        {
            Texture=texture;Hanging=hanging;Fade=fade;
            Size=new Vector4(width/PixelsPerMetre,height/PixelsPerMetre,1-contourRow/(float)height,outside);
        }
        public float Outside=>Size.w;
        // Contour rows are measured in the processed source: the boulder tops for floors,
        // the mean underside for the roof, and the turf mat (below the flowers) for banks.
        public static readonly Strip Ledge=new Strip("cave-kit-ledge",1344,824,95,.6f,new Vector2(1.4f,2.7f),false);
        public static readonly Strip Ceiling=new Strip("cave-kit-ceiling",1344,820,650,1.05f,new Vector2(1.5f,2.8f),true);
        public static readonly Strip Turf=new Strip("cave-kit-turf",1344,824,105,.65f,new Vector2(1.5f,2.8f),false);
    }
    public static readonly string[] Textures={StoneTexture,Strip.Ledge.Texture,Strip.Ceiling.Texture,Strip.Turf.Texture};
    public static Texture2D Load(string name)=>Resources.Load<Texture2D>(Folder+name);
}
