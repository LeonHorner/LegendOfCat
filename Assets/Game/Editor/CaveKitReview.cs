using UnityEngine;
using UnityEngine.SceneManagement;

// Stills of the cave terrain kit along the whole cave, for visual review of seams and scale.
// Call CaveKitReview.Capture in play mode; -reviewOutput <folder> overrides the output folder.
public static class CaveKitReview
{
    // Cave-local camera centres covering every kind of contour: banks, rims, roof, back wall.
    static readonly Vector2[] Views ={
        new Vector2(-3,-1),new Vector2(9,-5),new Vector2(24,-9.5f),new Vector2(46,-9.5f),new Vector2(68,-14),
        new Vector2(92,-21),new Vector2(116,-16),new Vector2(152,-12.5f),new Vector2(176,-11),new Vector2(192,-7),
        new Vector2(202,-3.5f),new Vector2(216,-.5f),new Vector2(194,3.5f),new Vector2(231,3),new Vector2(98,-23.5f)};
    public static void Capture()
    {
        var args = System.Environment.GetCommandLineArgs();
        int index = System.Array.IndexOf(args, "-reviewOutput");
        string output = index >= 0 && index + 1 < args.Length ? args[index + 1] : "artifacts/cave-kit-review";
        System.IO.Directory.CreateDirectory(output);
        // The course builds itself in play mode. A separate scene leaves the open scene untouched.
        if (!Application.isPlaying) throw new System.InvalidOperationException("Run CaveKitReview.Capture in play mode.");
        var previous = SceneManager.GetActiveScene();
        var scene = SceneManager.CreateScene("Cave kit review");
        SceneManager.SetActiveScene(scene);
        var root = new GameObject("Cave kit review");
        try
        {
            root.SetActive(false);
            var course = root.AddComponent<MovementCourse>(); course.LevelOne = true; root.SetActive(true);
            course.StartDescentPreview();
            var scenery = root.GetComponentInChildren<SceneryRenderer>();
            var cat = course.Cat;
            for (int i = 0; i < Views.Length; i++)
            {
                var centre = root.transform.TransformPoint(CaveRoute.ToCourse(Views[i]));
                cat.transform.position = centre + new Vector3(-2.5f, -1.5f, 0);
                scenery.ApplyView(centre.x, centre.y);
                Save(scenery.View, System.IO.Path.Combine(output, "view-" + i.ToString("D2") + "-x" + Views[i].x + ".png"));
            }
        }
        finally
        {
            Object.DestroyImmediate(root);
            if (previous.IsValid()) SceneManager.SetActiveScene(previous);
            SceneManager.UnloadSceneAsync(scene);
        }
        Debug.Log("Cave kit review stills written to " + output);
    }
    static void Save(Camera view, string path)
    {
        const int width = 1280, height = 720;
        var target = new RenderTexture(width, height, 24); target.Create();
        var previous = view.targetTexture; var active = RenderTexture.active; var rect = view.rect;
        var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            view.rect = new Rect(0, 0, 1, 1); view.targetTexture = target; view.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); System.IO.File.WriteAllBytes(path, image.EncodeToPNG());
        }
        finally { view.rect = rect; view.targetTexture = previous; RenderTexture.active = active; Object.DestroyImmediate(image); target.Release(); Object.DestroyImmediate(target); }
    }
}
