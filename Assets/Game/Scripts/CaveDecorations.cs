using System.Collections.Generic;
using UnityEngine;

// Plants, roots and the plunge pool from the cave terrain kit. Positions come from the same
// contours the bands follow and a fixed seed, so the dressing follows when terrain moves.
// Everything sits just behind the solid bodies, so the rock itself hides each base or root
// cap, and each sheet is a single mesh.
public sealed partial class CaveEntryStudy
{
    // Hand-placed paintings and plants keep their space.
    static readonly Vector2[] Reserved={new Vector2(41,55),new Vector2(93,100),new Vector2(124,142),
        new Vector2(20.2f,23.3f),new Vector2(32.7f,36.1f),new Vector2(60.7f,63.3f),new Vector2(77.6f,80.1f),
        new Vector2(104.9f,107.9f),new Vector2(149.9f,152.1f),new Vector2(168.9f,172.2f),new Vector2(187.6f,190.6f)};
    static float Seed(float x,float salt)=>Mathf.Repeat(Mathf.Sin(x*12.9898f+salt*78.233f)*43758.5453f,1);
    static bool IsReserved(float x){foreach(var span in Reserved)if(x>span.x&&x<span.y)return true;return false;}

    void AddDecorations(List<List<Vector2>> floors,IList<Vector2> roof)
    {
        const float depth=1;
        var floorSheet=new SpriteSheet(CaveTerrainKit.PropSheet);
        foreach(var line in floors){
            var along=ArcLengths(line);float length=along[line.Count-1];
            for(float s=2.5f+3*Seed(line[0].x,1);s<length-1.5f;s+=2.4f+3.4f*Seed(s+line[0].x,2)){
                var p=PointAlong(line,along,s);
                var tangent=(PointAlong(line,along,s+.6f)-PointAlong(line,along,s-.6f)).normalized;
                // Only on gentle floors inside the cave, never in front of a hand-placed painting.
                if(Mathf.Abs(tangent.y)>.3f||p.x<10||p.x>200||IsReserved(p.x))continue;
                var sprite=CaveTerrainKit.FloorSprites[Mathf.FloorToInt(Seed(p.x,3)*CaveTerrainKit.FloorSprites.Length)%CaveTerrainKit.FloorSprites.Length];
                float scale=(.8f+.35f*Seed(p.x,4))/CaveTerrainKit.PropPixelsPerMetre;
                // The base sinks below the contour, where the band and body hide it.
                floorSheet.Add(sprite,new Vector2(p.x,p.y-.15f),scale,Seed(p.x,5)>.5f,false,depth);
            }
        }
        var floorPath=CaveTerrainLayout.Path();floorPath.Sort((a,b)=>a.x.CompareTo(b.x));
        float FloorBelow(float x){
            for(int i=1;i<floorPath.Count;i++)if(floorPath[i].x>=x)
                return Mathf.Lerp(floorPath[i-1].y,floorPath[i].y,Mathf.InverseLerp(floorPath[i-1].x,floorPath[i].x,x));
            return floorPath[floorPath.Count-1].y;
        }
        var hangingSheet=new SpriteSheet(CaveTerrainKit.PropSheet);
        var roofAlong=ArcLengths(roof);
        for(float s=4;s<roofAlong[roof.Count-1];s+=2.2f+3.8f*Seed(s,6)){
            var p=PointAlong(roof,roofAlong,s);
            if(p.x<12||p.x>182||IsReserved(p.x))continue;
            // Never hang more than about half way down to the path below.
            float room=.45f*(p.y-FloorBelow(p.x));
            float scale=(.75f+.3f*Seed(p.x,7))/CaveTerrainKit.PropPixelsPerMetre;
            int first=Mathf.FloorToInt(Seed(p.x,8)*CaveTerrainKit.HangingSprites.Length);
            for(int k=0;k<CaveTerrainKit.HangingSprites.Length;k++){
                var sprite=CaveTerrainKit.HangingSprites[(first+k)%CaveTerrainKit.HangingSprites.Length];
                if((sprite.height-CaveTerrainKit.HangingCap)*scale>room)continue;
                hangingSheet.Add(sprite,new Vector2(p.x,p.y+CaveTerrainKit.HangingCap*scale),scale,Seed(p.x,9)>.5f,true,depth);
                break;
            }
        }
        // A dimmer, larger layer on the back wall gives the chamber depth: roots and ivy run down
        // from the roof line and ferns grow along the foot of the wall behind the paths.
        var backSheet=new SpriteSheet(CaveTerrainKit.PropSheet);var backFloor=new SpriteSheet(CaveTerrainKit.PropSheet);
        for(float s=1.5f;s<roofAlong[roof.Count-1];s+=2.6f+3.2f*Seed(s,10)){
            var p=PointAlong(roof,roofAlong,s);
            if(p.x<12||p.x>182||p.x>90&&p.x<102)continue;
            float scale=(1.3f+.5f*Seed(p.x,11))/CaveTerrainKit.PropPixelsPerMetre;
            int pick=new[]{0,1,3,5}[Mathf.FloorToInt(Seed(p.x,12)*4)%4];
            backSheet.Add(CaveTerrainKit.HangingSprites[pick],new Vector2(p.x,p.y+.6f),scale,Seed(p.x,13)>.5f,true,1.95f);
        }
        foreach(var line in floors){
            var along=ArcLengths(line);float length=along[line.Count-1];
            for(float s=1+2*Seed(line[0].x,14);s<length-1;s+=2.8f+3*Seed(s+line[0].x,15)){
                var p=PointAlong(line,along,s);
                if(p.x<10||p.x>200||p.x>90&&p.x<102)continue;
                var sprite=CaveTerrainKit.FloorSprites[new[]{0,3,5,7}[Mathf.FloorToInt(Seed(p.x,16)*4)%4]];
                backFloor.Add(sprite,new Vector2(p.x,p.y-.4f),(1.2f+.5f*Seed(p.x,17))/CaveTerrainKit.PropPixelsPerMetre,Seed(p.x,18)>.5f,false,1.95f);
            }
        }
        DrawSheet("Cave floor plants",floorSheet,CaveTerrainKit.FloorProps);
        DrawSheet("Cave hanging roots",hangingSheet,CaveTerrainKit.HangingProps);
        DrawSheet("Cave back wall roots",backSheet,CaveTerrainKit.HangingProps,.5f);
        DrawSheet("Cave back wall plants",backFloor,CaveTerrainKit.FloorProps,.5f);
        // The waterfall lands in a shallow pool on the catch floor. It sits behind the floor's
        // front edge, like the river behind its banks: Mika wades through it, nothing changes.
        var pool=new SpriteSheet(CaveTerrainKit.PoolSheet);
        var catchFloor=CaveTerrainLayout.Recovery[0];
        pool.Add(CaveTerrainKit.Pool,new Vector2(96.3f,catchFloor.y-.06f),5.2f/CaveTerrainKit.Pool.width,false,false,-2.95f);
        DrawSheet("Waterfall plunge pool",pool,CaveTerrainKit.PlungePool);
    }
    void DrawSheet(string name,SpriteSheet sheet,string texture,float shade=1)
    {
        if(sheet.Vertices.Count==0)return;
        var material=RockMaterial(shade);
        material.mainTexture=CaveTerrainKit.Load(texture);
        material.EnableKeyword("CAVE_SHELF");
        var mesh=new Mesh{name=name};
        mesh.SetVertices(sheet.Vertices);mesh.SetUVs(0,sheet.UV);mesh.SetTriangles(sheet.Triangles,0);
        owned.Add(mesh);mesh.RecalculateBounds();
        var item=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        item.transform.SetParent(transform,false);
        item.GetComponent<MeshFilter>().sharedMesh=mesh;
        item.GetComponent<MeshRenderer>().sharedMaterial=material;
    }
    sealed class SpriteSheet
    {
        readonly Vector2Int size;
        public readonly List<Vector3> Vertices=new List<Vector3>();
        public readonly List<Vector2> UV=new List<Vector2>();
        public readonly List<int> Triangles=new List<int>();
        public SpriteSheet(Vector2Int size){this.size=size;}
        // Anchors a sprite at the middle of its bottom edge, or of its top edge when it hangs.
        public void Add(RectInt sprite,Vector2 anchor,float scale,bool flip,bool hanging,float z)
        {
            float width=sprite.width*scale,height=sprite.height*scale;
            float bottom=hanging?anchor.y-height:anchor.y;
            int start=Vertices.Count;
            for(int corner=0;corner<4;corner++){
                int right=corner&1,top=corner>>1;
                Vertices.Add(new Vector3(anchor.x+(right-.5f)*width,bottom+top*height,z));
                int u=(right==1)!=flip?sprite.xMax:sprite.xMin;
                UV.Add(new Vector2(u/(float)size.x,1-(top==1?sprite.yMin:sprite.yMax)/(float)size.y));
            }
            Triangles.AddRange(new[]{start,start+2,start+1,start+1,start+2,start+3});
        }
    }
}
