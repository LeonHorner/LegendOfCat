using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class DescentCameraTests
{
    GameObject root;
    static Type Runtime(string name)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name)).First(t=>t!=null);
    static void Call(object value,string method,params object[] args)=>value.GetType().GetMethod(method,
        System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(value,args);
    [UnityTest]
    public IEnumerator CaveCameraShowsTheFloorBelowJumpsWithTheWideCaveViewAndSameRenderers()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        yield return new EnterPlayMode();
        root=new GameObject("Connected cave camera");root.SetActive(false);
        var course=root.AddComponent(Runtime("MovementCourse"));course.GetType().GetField("LevelOne").SetValue(course,true);root.SetActive(true);
        var cat=root.GetComponentInChildren(Runtime("CatController"));((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled=false;
        var follow=root.GetComponentInChildren(Runtime("CatCamera"));var camera=follow.GetComponent<Camera>();
        var scenery=root.GetComponentInChildren(Runtime("SceneryRenderer"));
        var route=Runtime("CaveRoute");float origin=(float)route.GetProperty("Origin").GetValue(null);
        var fissure=root.GetComponentsInChildren<MeshRenderer>().Single(r=>r.name=="Permanent recessed cave rock");
        Assert.That(fissure.bounds.max.y,Is.LessThan(-4.3f),"The cave backdrop must not cover the main route above the riverbed.");
        var mouth=root.GetComponentsInChildren<MeshRenderer>().Single(r=>r.name=="Layered recessed entrance alcove");
        var mouthVertices=mouth.GetComponent<MeshFilter>().sharedMesh.vertices;
        var roof=(Vector2[])Runtime("CaveTerrainLayout").GetField("EntryRoof").GetValue(null);
        foreach(var vertex in mouthVertices.Take(13).Where(v=>v.y>-4.3f)){
            bool underSolid=(bool)route.GetMethod("Contains").Invoke(null,new object[]{roof,(Vector2)vertex});
            Assert.That(underSolid,Is.True,"The upper alcove seam must be buried in solid roof, never across main-route sky.");
        }
        var renderers=root.GetComponentsInChildren<Renderer>();var enabled=renderers.Select(r=>r.enabled).ToArray();
        int mask=camera.cullingMask;var layers=renderers.Select(r=>r.gameObject.layer).ToArray();
        var mode=Physics2D.simulationMode;Physics2D.simulationMode=SimulationMode2D.Script;
        try {
            foreach(var p in new[]{new Vector2(99.4f,-18.08f),new Vector2(44,-12.16f),new Vector2(101.5f,-26.03f),new Vector2(157,-14.28f)}) {
                Call(cat,"RespawnAt",p+new Vector2(origin,.045f));Physics2D.SyncTransforms();
                for(int i=0;i<200;i++){Call(cat,"FixedUpdate");Physics2D.Simulate(.02f);Call(follow,"Follow",.02f);Call(scenery,"LateUpdate");}
                float bottom=camera.transform.position.y-camera.orthographicSize,top=camera.transform.position.y+camera.orthographicSize;
                Assert.That(top,Is.LessThan(-3.2f),"The main route and river must be above the cave view.");
                Assert.That(cat.transform.position.y,Is.InRange(bottom,top));
                // The cave opens the view; the main river stays above it all the same.
                Assert.That(camera.orthographicSize,Is.EqualTo(5.5f*1.3f).Within(.02f));
                // The sky grows with the wider view, so no dark void shows above it at the cave mouths.
                var sky=root.GetComponentsInChildren<MeshRenderer>().First(r=>r.transform.parent.name=="Painted depth 0");
                float halfWidth=camera.orthographicSize*16/9,middle=camera.transform.position.x;
                Assert.That(sky.bounds.min.y<bottom&&sky.bounds.max.y>top&&sky.bounds.min.x<middle-halfWidth&&sky.bounds.max.x>middle+halfWidth,
                    Is.True,"The sky must fill the widened cave view.");
                Assert.That(camera.transform.position.z,Is.EqualTo(-10).Within(.001f));
                Assert.That(camera.cullingMask,Is.EqualTo(mask));
                if(p.x==99.4f)Assert.That(-26.3f,Is.InRange(bottom,top),"The catch below the waterfall shelves is visible before takeoff.");
                if(p.x==157)Assert.That(-17.6f,Is.InRange(bottom,top),"The seep gully is visible from the shelves.");
                if(p.x==101.5f)Assert.That(-26.5f,Is.InRange(bottom,top),"Catch must become visible during a fall.");
            }
            Assert.That(renderers.Select(r=>r.enabled),Is.EqualTo(enabled));
            Assert.That(renderers.Select(r=>r.gameObject.layer),Is.EqualTo(layers));
        } finally {Physics2D.simulationMode=mode;}
        yield return new ExitPlayMode();
    }
    // A developer jump or respawn straight into the cave shows the wide cave view on its first frame.
    [UnityTest]
    public IEnumerator AJumpStraightIntoTheCaveOpensTheCaveViewAtOnce()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        yield return new EnterPlayMode();
        root=new GameObject("Cave jump camera");root.SetActive(false);
        var course=root.AddComponent(Runtime("MovementCourse"));course.GetType().GetField("LevelOne").SetValue(course,true);root.SetActive(true);
        var cat=root.GetComponentInChildren(Runtime("CatController"));((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled=false;
        var follow=root.GetComponentInChildren(Runtime("CatCamera"));var camera=follow.GetComponent<Camera>();
        float origin=(float)Runtime("CaveRoute").GetProperty("Origin").GetValue(null);
        Call(follow,"Follow",.02f);
        Assert.That(camera.orthographicSize,Is.EqualTo(5.5f).Within(.02f),"The surface view.");
        Call(cat,"RespawnAt",new Vector2(origin+44,-12.16f+.045f));Call(follow,"Snap");Call(follow,"Follow",.02f);
        Assert.That(camera.orthographicSize,Is.EqualTo(5.5f*1.3f).Within(.02f),"The first frame in the fountain hall.");
        yield return new ExitPlayMode();
    }
    [UnityTearDown] public IEnumerator Cleanup(){if(Application.isPlaying){if(root)UnityEngine.Object.Destroy(root);yield return null;yield return new ExitPlayMode();}}
}
