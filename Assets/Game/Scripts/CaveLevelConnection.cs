using System.Collections.Generic;
using UnityEngine;

public sealed partial class CaveEntryStudy
{
    Transform levelFrame;
    Material grottoWall;
    bool travelling;
    List<CaveTerrainLayout.Section> terrain;
    public CompositeCollider2D TerrainCollider { get; private set; }
    public void AttachToLevel(CatController cat,Camera view,CatCamera follow,SceneryRenderer scenery,Transform frame)
    {
        var started=Time.realtimeSinceStartupAsDouble;
        Cat=cat;View=view;Follow=follow;levelFrame=frame;AddEmbeddedLand();
        var presentation=cat.GetComponentInChildren<MikaSpritePresentation>();
        if (presentation) presentation.RiverbankTerrain=TerrainCollider;
        if(Debug.isDebugBuild)Debug.Log("Cave terrain startup: "+((Time.realtimeSinceStartupAsDouble-started)*1000).ToString("F1")+" ms");started=Time.realtimeSinceStartupAsDouble;
        var coverage=Resources.Load<Texture2D>("GoldenRiver/Descent/cave-coverage-v1");
        if(!coverage){coverage=CaveRoute.CreateMask();owned.Add(coverage);}
        scenery.SetDescentCoverage(coverage,CaveRoute.MaskBounds);
        if(Debug.isDebugBuild)Debug.Log("Cave coverage startup: "+((Time.realtimeSinceStartupAsDouble-started)*1000).ToString("F1")+" ms");
        foreach(var item in owned)if(item is Material material&&material.HasProperty("_UseDryMask")){
            var bounds=CaveRoute.MaskBounds;material.SetTexture("_DryMask",coverage);material.SetVector("_DryRect",new Vector4(bounds.x,bounds.y,bounds.width,bounds.height));material.SetFloat("_UseDryMask",1);
        }
        var water = Cat.GetComponent<WaterRecovery>();
        if (water) water.RiverContact = CaveRoute.TouchesRiver;
        Cat.RecoveryBoundary=CaveRoute.ShouldRecover;Cat.ReturnedToStart+=ResetLevelView;
        Follow.PassageHeightGuide=LevelHeight;
        Follow.PassageZoom=LevelZoom;
    }
    void ResetLevelView(){travelling=false;cameraHeight=1+FollowAbove;}
    float? LevelHeight(Vector2 coursePosition)
    {
        var p=CaveRoute.ToLocal(coursePosition);
        if(!travelling&&p.y<-.5f&&CaveRoute.IsDry(coursePosition)){travelling=true;cameraHeight=p.y+FollowAbove;}
        if(!travelling)return null;
        if(p.x<3.2f&&p.y>-.5f||p.x>235.69f&&p.y>4.9f||p.x>250){travelling=false;return null;}
        // Over a jump section the floor below is framed from where Mika stands, whatever the dead zone holds.
        float look=ShelfLookDown(p);
        float target=Mathf.Min(GuideHeight(p)+look,look<0?p.y+FollowAbove+look:float.PositiveInfinity)+CaveRoute.VerticalOffset;
        // Inside, the view stays below the main river: its top edge never rises past -3.3.
        float ceiling=-3.3f-5.5f*CaveZoom;
        return Mathf.Lerp(target,Mathf.Min(target,ceiling),Inside(p));
    }
    static float Inside(Vector2 p)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(10,16,p.x))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(203.5f,210,p.x)));
    float LevelZoom(Vector2 coursePosition)
    {
        if(!travelling)return 1;
        var p=CaveRoute.ToLocal(coursePosition);
        return Mathf.Lerp(1,CaveZoom,Inside(p)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.5f,-4,p.y)));
    }
    // Over a jump section, frame the floor a miss would land on before takeoff.
    // The offset fades once Mika drops into the catch, so the way back up stays in view.
    static float ShelfLookDown(Vector2 p)
    {
        float waterfall=Mathf.InverseLerp(74,78,p.x)*(1-Mathf.InverseLerp(108,112,p.x));
        // Only once Mika is up on the shelves: climbing the catch steps the view follows her up.
        waterfall*=Mathf.InverseLerp(-21f,-20.2f,p.y);
        float floor=CaveTerrainLayout.AlongFace(CaveTerrainLayout.SeepGully,p.x);
        float seep=Mathf.InverseLerp(146,149,p.x)*(1-Mathf.InverseLerp(184,186,p.x))*Mathf.InverseLerp(floor+1,floor+2,p.y);
        return -1.5f*waterfall-.8f*seep;
    }
    void RegisterMaterial(Material material)
    {
        if(material.HasProperty("_CaveOrigin")){material.SetVector("_CaveOrigin",transform.position);material.SetFloat("_CaveScale",transform.lossyScale.x);}
        if(material.HasProperty("_Origin"))material.SetVector("_Origin",new Vector4(transform.position.x,transform.position.y,transform.lossyScale.x,1));
    }
    // Every cave surface shares the kit's stone tile, so strips, bodies and the back wall match.
    Material RockMaterial(float shade=1)
    {
        var material=new Material(Resources.Load<Material>("GoldenRiver/Descent/cave-rock-material"));owned.Add(material);RegisterMaterial(material);
        material.SetTexture("_Stone",CaveTerrainKit.Load(CaveTerrainKit.StoneTexture));
        material.SetFloat("_StoneSize",CaveTerrainKit.StoneSize);
        material.SetFloat("_Shade",shade);return material;
    }
    Material BandMaterial(CaveTerrainKit.Band band,float shade=1)
    {
        var material=RockMaterial(shade);
        material.mainTexture=CaveTerrainKit.Load(band.Texture);
        material.SetVector("_Strip",band.Size);
        material.SetFloat("_Ceiling",band.Hanging?1:0);
        material.EnableKeyword("CAVE_RIM");
        // Bands are cut-outs laid over the solid bodies drawn before them.
        material.renderQueue=2450;
        return material;
    }
    void AddEmbeddedLand()
    {
        terrain=CaveTerrainLayout.Build();
        var body=gameObject.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Static;
        TerrainCollider=gameObject.AddComponent<CompositeCollider2D>();TerrainCollider.geometryType=CompositeCollider2D.GeometryType.Polygons;
        TerrainCollider.generationType=CompositeCollider2D.GenerationType.Manual;TerrainCollider.vertexDistance=.001f;
        var stone=RockMaterial();
        var shelfMaterials = new Dictionary<TerrainArtProfile, Material>();
        foreach(var section in terrain){
            // The upstream bank stays behind the river; the dry throat remains in front.
            bool upstream=section.Name=="Connected approach shore" || section.Name=="Entrance shore";
            float depth=upstream ? -1.8f : -3;
            if (section.Shelf == null)
                MeshObject(section.Name,section.Outline,new Rect(0,0,8,8),depth,stone);
            else {
                if (!shelfMaterials.TryGetValue(section.Shelf, out var painted)) {
                    painted = RockMaterial();
                    painted.mainTexture = Resources.Load<Texture2D>(section.Shelf.TexturePath);
                    painted.EnableKeyword("CAVE_SHELF");
                    shelfMaterials.Add(section.Shelf, painted);
                }
                MeshObject(section.Name,Rectangle(section.ArtFrame),section.ArtFrame,-3.06f,painted);
            }
            var item=new GameObject(section.Name+" collision source");item.transform.SetParent(transform,false);
            var collider=item.AddComponent<PolygonCollider2D>();collider.points=section.Outline;collider.compositeOperation=Collider2D.CompositeOperation.Merge;
        }
        TerrainCollider.GenerateGeometry();Physics2D.SyncTransforms();AddCaveMargins();
        var background=RockMaterial(.52f);
        grottoWall = background;
        background.SetTexture("_Falls", Resources.Load<Texture2D>("GoldenRiver/Descent/fern-falls"));
        background.EnableKeyword("CAVE_WALL");
        // The back wall stays solid up to a ragged mouth just inside the exit bluff, so the cave
        // ends at a clear rock opening and the valley is only seen through it.
        var mouthEdge=new[]{new Vector2(205.45f,-12),new Vector2(205.2f,-9.3f),new Vector2(205.55f,-8.2f),
            new Vector2(205.05f,-7.1f),new Vector2(205.3f,-6.2f),new Vector2(204.85f,-5.3f),new Vector2(204.95f,-4.6f),new Vector2(204.6f,-4.5f)};
        var rear=new List<Vector2>{new Vector2(8,-42),new Vector2(205.45f,-42)};
        rear.AddRange(mouthEdge);
        rear.AddRange(new[]{new Vector2(34,-4.5f),
            // Kept above the roof's underside, so no sky shows between the roof lobes.
            new Vector2(18,-7.2f),new Vector2(14,-6.8f),new Vector2(12.3f,-5.7f),new Vector2(11.8f,-6.1f),
            new Vector2(11.5f,-6.5f),new Vector2(11.1f,-6.4f),new Vector2(10.8f,-6.8f),new Vector2(10.2f,-7.2f),
            new Vector2(10.4f,-7.6f),new Vector2(10,-7.9f),new Vector2(9.7f,-8.2f),new Vector2(9.8f,-8.7f),
            new Vector2(9.4f,-8.9f),new Vector2(9,-9.1f),new Vector2(9.1f,-9.5f),new Vector2(8.8f,-9.7f),new Vector2(8.7f,-10.1f),new Vector2(8,-10.5f)});
        MeshObject("Permanent recessed cave rock",rear.ToArray(),new Rect(0,0,24,24),2,background);
        // A boulder lip frames the opening against the daylight.
        var lip=BandMaterial(CaveTerrainKit.Band.Ledge,.85f);
        var lipLine=new List<Vector2>(mouthEdge);lipLine.Reverse();
        DrawBand(lipLine,lip,CaveTerrainKit.Band.Ledge,1.9f);
        Painting("Disused spring spillway",new Rect(125.9f,-16.8f,14.4f,7.2f),1.45f,"GoldenRiver/Descent/old-spillway");
        AddUnderstory();
        AddRecessedMouth(background);
        var buttress=Painting("Entrance root buttress",new Rect(6,-6.8f,9.4f,7.72f),1.6f,"GoldenRiver/Descent/fern-arch");
        buttress.sharedMaterial.SetFloat("_RightFeather",.34f);
        Painting("Rooted fountain landmark",new Rect(43,-12.976f,10.2f,6.8f),1.4f,"GoldenRiver/Descent/ruin-v1");
        var future=new GameObject("FutureCollectibleAnchor");future.transform.SetParent(transform,false);future.transform.localPosition=new Vector3(54.8f,-12.5f,0);
        AddDiscoveryDust();
    }
    void AddUnderstory()
    {
        // Crop each isolated plant at its original aspect ratio and bury its roots in a tread.
        var material=RockMaterial();
        material.mainTexture=Resources.Load<Texture2D>("GoldenRiver/Descent/cave-plants");
        material.EnableKeyword("CAVE_SHELF");
        int[] columns={0,499,896,1536};
        void Plant(int cell,float x,float ground,float width) {
            float scale=width/(columns[cell+1]-columns[cell]);
            var frame=new Rect(x-columns[cell]*scale,ground-212*scale,1536*scale,1024*scale);
            var bounds=new Rect(x,ground-20*scale,width,688*scale);
            MeshObject("Cave bank understory",Rectangle(bounds),frame,1.2f,material);
        }
        Plant(0,20.6f,-12,2.25f);
        Plant(2,33.1f,-12,2.6f);
        Plant(1,61.1f,-13.6f,1.75f);
        Plant(0,78,-18.5f,1.7f);
        Plant(0,96,-26.5f,2.1f);
        Plant(2,105.3f,-18.6f,2.2f);
        Plant(1,150.3f,-14.8f,1.4f);
        Plant(2,169.3f,-12.6f,2.5f);
        Plant(0,188,-8.14f,2.15f);
    }
    void AddRecessedMouth(Material wall)
    {
        // The back wall continues under the entrance overhang, behind the outer flank. Its upper
        // edge runs inside the opaque roof, rather than cutting across the opening.
        var outline=new[]{new Vector2(5.9f,-24),new Vector2(36,-24),new Vector2(36,-7.8f),new Vector2(24,-7.9f),
            new Vector2(20,-7),new Vector2(18,-6.4f),new Vector2(16,-5.3f),new Vector2(14,-4.15f),new Vector2(12,-3.2f),
            new Vector2(10,-1.55f),new Vector2(8,-.35f),new Vector2(7,.03f),new Vector2(6.4f,.32f),
            new Vector2(6.7f,-1.4f),new Vector2(6.8f,-4.5f),new Vector2(6.1f,-8),new Vector2(5.9f,-11.6f)};
        MeshObject("Layered recessed entrance alcove",outline,new Rect(5.9f,-20,30.1f,20.06667f),1.8f,wall);
    }
    // Every exposed contour gets one band of the kit: turf in daylight, boulders inside the
    // cave, lobes under the roof. Where turf gives way to boulders the two bands overlap by a
    // metre and both taper, so the turf ends on the boulders instead of crossfading into them.
    void AddCaveMargins()
    {
        var ledge=CaveTerrainKit.Band.Ledge;var turf=CaveTerrainKit.Band.Turf;var hanging=CaveTerrainKit.Band.Ceiling;
        var boulders=BandMaterial(ledge);
        var grass=BandMaterial(turf);grass.renderQueue=2451;
        const float daylightEntry=8,daylightExit=203.5f;
        // The entrance bank: turf from the main route down to the cave throat.
        var left=MovementCourse.AscentPlatforms[9];
        var approach=new List<Vector2>{new Vector2(left.x-left.z/2-CaveRoute.Origin+.12f,-1.245f)};
        for(int i=0;i<=24;i++){
            float x=Mathf.Lerp(CaveTerrainLayout.ApproachRiseStart,CaveTerrainLayout.ApproachRiseEnd,i/24f);
            approach.Add(new Vector2(x,CaveTerrainLayout.ApproachHeight(x)));
        }
        var shore=new List<Vector2>();
        foreach(var p in CaveTerrainLayout.LeftShore){
            if(p.x>20.34f||p.y<-12.01f)break;
            if(p.x>CaveTerrainLayout.ApproachRiseEnd)shore.Add(p);
        }
        approach.AddRange(Until(shore,daylightEntry+1));
        DrawBand(approach,grass,turf,-3.055f,true,true,
            depthOf:x=>Mathf.Lerp(-1.815f,-3.055f,Mathf.InverseLerp(-5.9f,-3.4f,x)));
        // Inside, one boulder run continues from the throat across every adjoining cave bed,
        // so no seam appears where two banks meet.
        var run=From(shore,daylightEntry);
        var lines=new List<List<Vector2>>();
        foreach(var section in terrain)
            if(section.ExposedBed!=null){
                var line=section.ExposedBed;
                bool joined=run.Count>0&&(line[0]-run[run.Count-1]).sqrMagnitude<.0001f;
                if(run.Count>0&&!joined){lines.Add(run);run=new List<Vector2>();}
                for(int i=joined?1:0;i<line.Length;i++)run.Add(line[i]);
            }
        // The seep gully runs on into the shaded hollow of the daylight bank.
        if((run[run.Count-1]-CaveTerrainLayout.ExitBank[0]).sqrMagnitude<.0001f){
            var hollow=Until(CaveTerrainLayout.ExitBank,daylightExit+1);
            for(int i=1;i<hollow.Count;i++)run.Add(hollow[i]);
        }
        lines.Add(run);
        foreach(var line in lines)DrawBand(line,boulders,ledge,-3.025f,true,true);
        DrawBand(From(CaveTerrainLayout.ExitBank,daylightExit),grass,turf,-3.055f,true,true);
        // The entrance crown and the upper path's exit cliff carry the surface turf. The cliff's
        // two treads share one band that rounds over the step between them.
        DrawBand(CaveTerrainLayout.EntranceCrown,grass,turf,-3.055f,true,true,
            insideOf:p=>p.y-CaveTerrainLayout.AlongFace(CaveTerrainLayout.EntranceSoffit,p.x));
        foreach(var section in terrain)if(section.Name=="Main exit cliff"){
            var upper=section.Treads[0];var lower=section.Treads[1];
            DrawBand(CaveTerrainLayout.RoundedEdge(new[]{new Vector2(upper.x,upper.y),new Vector2(upper.x+upper.z,upper.y),
                new Vector2(lower.x,lower.y),new Vector2(lower.x+lower.z,lower.y)},.35f),grass,turf,-3.055f,true,true);
        }
        // This inset ledge seats the entire ruined drain behind the playable shelves.
        var plinth=new[]{new Vector2(120,-20),new Vector2(123.6f,-17.15f),new Vector2(126.2f,-15.81f),
            new Vector2(128,-15.72f),new Vector2(134,-15.95f),new Vector2(138.5f,-15.85f),
            new Vector2(140.5f,-16.35f),new Vector2(143,-18.8f),new Vector2(146,-20)};
        var backing=new List<Vector2>(plinth){new Vector2(146,-26),new Vector2(120,-26)};
        MeshObject("Spillway stone footing",backing.ToArray(),new Rect(120,-26,26,10),1.38f,RockMaterial(.75f));
        DrawBand(plinth,boulders,ledge,1.31f);

        // One roof band crosses all roof collider sections and wraps around the daylight bluff.
        var vault=BandMaterial(hanging);
        var soffit=new List<Vector2>(CaveTerrainLayout.EntranceSoffit);
        for(float x=34.25f;x<183;x+=.25f)soffit.Add(new Vector2(x,CaveRoute.Ceiling(x)));
        soffit.AddRange(CaveTerrainLayout.DaylightSoffit);
        DrawBand(soffit,vault,hanging,-3.052f,true,true,insideOf:p=>{
            // The roof is thin under the river: the band never pokes up through it.
            float top=p.x<18 ? .72f : p.x<186 ? CaveTerrainLayout.RiverbedSurface(p.x) : 4.155f;
            return top-p.y-.07f;
        });
        AddDecorations(lines,soffit);
    }
    // The part of a left-to-right contour before (Until) or after (From) a given x.
    static List<Vector2> Until(IList<Vector2> line,float x)
    {
        var result=new List<Vector2>();
        for(int i=0;i<line.Count;i++){
            if(line[i].x>=x){if(i>0)result.Add(Vector2.Lerp(line[i-1],line[i],Mathf.InverseLerp(line[i-1].x,line[i].x,x)));break;}
            result.Add(line[i]);
        }
        return result;
    }
    static List<Vector2> From(IList<Vector2> line,float x)
    {
        var result=new List<Vector2>();
        for(int i=0;i<line.Count;i++){
            if(line[i].x<=x)continue;
            if(result.Count==0&&i>0)result.Add(Vector2.Lerp(line[i-1],line[i],Mathf.InverseLerp(line[i-1].x,line[i].x,x)));
            result.Add(line[i]);
        }
        return result;
    }
    static float[] ArcLengths(IList<Vector2> line)
    {
        var along=new float[line.Count];
        for(int i=1;i<line.Count;i++)along[i]=along[i-1]+Vector2.Distance(line[i],line[i-1]);
        return along;
    }
    static Vector2 PointAlong(IList<Vector2> line,float[] along,float distance)
    {
        if(distance<=0)return line[0];
        for(int i=1;i<line.Count;i++)if(along[i]>=distance)
            return Vector2.Lerp(line[i-1],line[i],Mathf.InverseLerp(along[i-1],along[i],distance));
        return line[line.Count-1];
    }
    // Lays one kit band along a contour at constant scale: u is arc length, so the band never
    // stretches. The direction into the rock follows the face over a few metres, so corners and
    // small zigzags never fan the band into streaks. Floor bands turn with steep faces; roof
    // bands hang straight except where they wrap the daylight bluff.
    void DrawBand(IList<Vector2> line,Material material,CaveTerrainKit.Band band,float depth,
        bool taperStart=false,bool taperEnd=false,System.Func<float,float> depthOf=null,System.Func<Vector2,float> insideOf=null)
    {
        var vertices=new Vector3[line.Count*2];
        var uv=new Vector2[vertices.Length];
        var ends=new List<Vector4>(vertices.Length);
        var triangles=new int[(line.Count-1)*6];
        var along=ArcLengths(line);
        float length=along[line.Count-1];
        for(int i=0;i<line.Count;i++){
            var p=line[i];
            var tangent=(PointAlong(line,along,along[i]+1.6f)-PointAlong(line,along,along[i]-1.6f)).normalized;
            var normal=band.Hanging?new Vector2(-tangent.y,tangent.x):new Vector2(tangent.y,-tangent.x);
            Vector2 inside=band.Hanging?Vector2.up:Vector2.down;
            float steep=band.Hanging?(p.x>202?1:0):Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,.85f,Mathf.Abs(normal.x)));
            inside=Vector2.Lerp(inside,normal,steep).normalized;
            float outside=band.Outside,body=band.Inside;
            if(insideOf!=null)body=Mathf.Clamp(insideOf(p),.05f,body);
            float z=depthOf!=null?depthOf(p.x):depth;
            int j=2*i;
            vertices[j]=(Vector3)(p-inside*outside)+Vector3.forward*z;
            vertices[j+1]=(Vector3)(p+inside*body)+Vector3.forward*z;
            uv[j]=new Vector2(along[i],-outside);uv[j+1]=new Vector2(along[i],body);
            float toEnd=Mathf.Min(taperStart?along[i]:99,taperEnd?length-along[i]:99);
            ends.Add(new Vector4(toEnd,outside,body,0));ends.Add(new Vector4(toEnd,outside,body,0));
            if(i+1==line.Count)continue;
            int t=6*i;
            triangles[t]=j;triangles[t+1]=j+1;triangles[t+2]=j+2;
            triangles[t+3]=j+2;triangles[t+4]=j+1;triangles[t+5]=j+3;
        }
        var mesh=new Mesh{name="Cave kit band",vertices=vertices,uv=uv,triangles=triangles};
        mesh.SetUVs(1,ends);
        owned.Add(mesh);mesh.RecalculateBounds();
        var item=new GameObject(mesh.name,typeof(MeshFilter),typeof(MeshRenderer));
        item.transform.SetParent(transform,false);
        item.GetComponent<MeshFilter>().sharedMesh=mesh;
        item.GetComponent<MeshRenderer>().sharedMaterial=material;
    }
    public static void CarveRecovery(GameObject floor,Transform visual,Transform frame)
    {
        foreach(var shape in floor.GetComponents<PolygonCollider2D>()) {
            var points=shape.points;
            for(int i=0;i<points.Length;i++)points[i]=CaveRoute.ToLocal(frame.InverseTransformPoint(shape.transform.TransformPoint(points[i])));
            var pieces=new List<Vector2[]>{points};
            foreach(var opening in CaveRoute.Openings)pieces=CaveGeometry.Subtract(pieces,opening);
            bool changed=pieces.Count!=1||pieces[0].Length!=points.Length;
            if(!changed)for(int i=0;i<points.Length;i++)if(points[i]!=pieces[0][i]){changed=true;break;}
            if(changed)floor.name="Shore opening recovery";
            if(pieces.Count==0){shape.enabled=false;continue;}
            shape.pathCount=pieces.Count;
            for(int path=0;path<pieces.Count;path++) {
                var piece=pieces[path];
                for(int i=0;i<piece.Length;i++)piece[i]=shape.transform.InverseTransformPoint(frame.TransformPoint(CaveRoute.ToCourse(piece[i])));
                shape.SetPath(path,piece);
            }
        }
        var renderer=visual.GetComponent<MeshRenderer>();var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);
        block.SetFloat("_CutCaveAir",1);renderer.SetPropertyBlock(block);
    }
}
