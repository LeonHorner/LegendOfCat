using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CaveRebuildReview
{
    public static void VerifyGeometry()
    {
        BuildScenery.ImportGoldenRiverArt(); SessionState.SetBool("CaveRebuildReview", true); EditorApplication.EnterPlaymode();
    }
    [InitializeOnLoadMethod] static void Install() { EditorApplication.playModeStateChanged -= Changed; EditorApplication.playModeStateChanged += Changed; }
    static void Changed(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CaveRebuildReview", false)) return;
        SessionState.SetBool("CaveRebuildReview", false); int result = 0;
        try { Run(true); } catch (System.Exception e) { Debug.LogException(e); result = 1; }
        if (Application.isBatchMode) EditorApplication.Exit(result); else EditorApplication.ExitPlaymode();
    }
    public static HashSet<Texture> BoundTextures(CaveEntryStudy cave)
    {
        var textures = new HashSet<Texture>();
        foreach (var renderer in cave.GetComponentsInChildren<Renderer>())
            foreach (var material in renderer.sharedMaterials)
                foreach (var property in material.GetTexturePropertyNames())
                {
                    var texture = material.GetTexture(property);
                    if (texture) textures.Add(texture);
                }
        return textures;
    }
    public static void Run(bool capture)
    {
        if (capture) Stencils();
        var scene = SceneManager.CreateScene("Shared cave geometry review", new CreateSceneParameters(LocalPhysicsMode.Physics2D)); SceneManager.SetActiveScene(scene);
        var startup = System.Diagnostics.Stopwatch.StartNew();
        var root = new GameObject("Cave geometry review"); root.SetActive(false); var course = root.AddComponent<MovementCourse>(); course.LevelOne = true; root.SetActive(true);
        Debug.Log("Golden River review construction: " + startup.Elapsed.TotalMilliseconds.ToString("F1") + " ms"); course.StartDescentPreview();
        if (Vector2.Distance(course.Cat.transform.localPosition, CaveRoute.Entrance) > .01f ||
            course.Run.Checkpoint != 1 || course.Run.Spawn != MovementCourse.LevelOneCheckpointSpawns[0])
            throw new System.InvalidOperationException("Cave preview must start at the mouth with the main checkpoint active.");
        course.Cat.RespawnAt(CaveRoute.Approach);
        IntegratedCaveReview.VerifyShoreRegistration(course);
        var cat = course.Cat; cat.GetComponent<CatInput>().enabled = false; cat.GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.None;
        var movers = root.GetComponentsInChildren<MovingSupport>(); foreach (var m in movers) m.SendMessage("Start");
        var follow = root.GetComponentInChildren<CatCamera>(); var scenery = root.GetComponentInChildren<SceneryRenderer>();
        var cave = root.GetComponentInChildren<CaveEntryStudy>();
        if (capture)
        {
            var textures = BoundTextures(root.GetComponentInChildren<CaveEntryStudy>());
            long bytes = 0; foreach (var texture in textures) bytes += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(texture);
            System.IO.Directory.CreateDirectory("artifacts/cave-rebuild-review"); System.IO.File.WriteAllText("artifacts/cave-rebuild-review/texture-memory.txt",
                "Distinct cave renderer textures and coverage masks: " + textures.Count + "\nUnity runtime memory estimate: " + bytes + " bytes\nThis is not a hardware frame-rate benchmark.\n");
        }
        bool recording = capture; int motionTick = 0; string motion = "entrance-motion";
        if (capture) System.IO.Directory.CreateDirectory("artifacts/cave-rebuild-review/" + motion);
        var water = cat.GetComponent<WaterRecovery>();
        void Tick()
        {
            water.Advance(.02f); foreach (var m in movers) m.SendMessage("FixedUpdate"); cat.SendMessage("FixedUpdate"); scene.GetPhysicsScene2D().Simulate(.02f); course.SendMessage("Update"); cave.AdvanceVisuals(.02f); follow.Follow(.02f); scenery.SendMessage("LateUpdate");
            if (recording)
            {
                cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(.02f); scenery.SetWaterTime(motionTick * .02f);
                if (motionTick % 5 == 0) SaveFrame(follow.GetComponent<Camera>(), "artifacts/cave-rebuild-review/" + motion + "/frame-" + (motionTick / 5).ToString("D4") + ".png"); motionTick++;
            }
        }
        void Reach(Vector3 point)
        {
            var target = CaveRoute.ToCourse(new Vector2(point.x, point.y + .46f)); bool jumped = false, reached = false;
            for (int i = 0; i < 600; i++)
            {
                var p = (Vector2)cat.transform.localPosition; if (cat.Grounded && Mathf.Abs(p.x - target.x) < .25f && Mathf.Abs(p.y - target.y) < .2f) { reached = true; cat.Motion.SetMove(0); for (int j = 0; j < 8; j++) Tick(); break; }
                cat.Motion.SetMove(Mathf.Clamp((target.x - p.x) * 3, -1, 1)); if (point.z > 0 && !jumped && cat.Grounded) { cat.PressJump(); jumped = true; }
                Tick();
            }
            Debug.Log("Shared cave target " + point + " reached=" + reached + " actual=" + CaveRoute.ToLocal(cat.transform.localPosition));
            if (!reached) throw new System.InvalidOperationException("Unreachable shared cave target " + point);
        }
        for (int i = 0; i < 15; i++) Tick(); Reach(new Vector3(-6.6f, -1.2f, 0));
        if (capture) { cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(.25f); Save(follow.GetComponent<Camera>(), -1); }
        System.IO.Directory.CreateDirectory("artifacts/cave-rebuild-review");
        var path = CaveTerrainLayout.Path(); path[0] = new Vector3(2.6f, -.045f, 1); int index = 0; foreach (var p in path) { Reach(p); if (capture && index < 13) { cat.GetComponentInChildren<MikaSpritePresentation>().RenderPose(.25f); Save(root.GetComponentInChildren<Camera>(), index); } if (capture && index == 9) { recording = false; System.IO.File.WriteAllText("artifacts/cave-rebuild-review/" + motion + "/frames.txt", ((motionTick + 4) / 5).ToString()); } index++; }
        Debug.Log("Shared cave full forward geometry passed.");
        void RequireNoShortcut() => RequireNoShortcutIn(cat, Tick);
        void DropToFloor(float x, float release, float floor)
        {
            cat.RespawnAt(CaveRoute.ToCourse(new Vector2(x, release)));
            cat.Motion.SetMove(0);
            for (int i = 0; i < 100; i++) Tick();
            var landed = CaveRoute.ToLocal(cat.transform.localPosition);
            if (!cat.Grounded || Mathf.Abs(landed.x - x) > .5f || Mathf.Abs(landed.y - floor - .5f) > .3f)
                throw new System.InvalidOperationException("Miss at " + x + " did not land on its bank: " + landed);
        }
        void WalkTo(float x)
        {
            var start = CaveRoute.ToLocal(cat.transform.localPosition);
            float direction = Mathf.Sign(x - start.x);
            cat.Motion.SetMove(direction);
            for (int i = 0; i < 650; i++)
            {
                var previous = CaveRoute.ToLocal(cat.transform.localPosition);
                Tick();
                var current = CaveRoute.ToLocal(cat.transform.localPosition);
                if (water.Active || Vector2.Distance(previous, current) > .8f)
                    throw new System.InvalidOperationException("Recovery interrupted the walk from " + start + " to " + x);
                if (direction * (current.x - x) >= 0 && cat.Grounded)
                {
                    cat.Motion.SetMove(0);
                    for (int j = 0; j < 8; j++) Tick();
                    return;
                }
            }
            throw new System.InvalidOperationException("Walk from " + start + " to " + x + " stopped at " + CaveRoute.ToLocal(cat.transform.localPosition));
        }
        // The river shell lies in the waterfall lake, off the required route: the forward path leaves
        // it behind, and a deliberate drop off the waterfall shelves into the lake finds it.
        var routeEnd = (Vector2)cat.transform.localPosition;
        CuriosityPickup shell = null; foreach (var pickup in course.CuriosityPickups) if (pickup.Definition.Id == "river-shell") shell = pickup;
        if (shell == null || shell.State != CuriosityPickup.PickupState.Available) throw new System.InvalidOperationException("The required cave route collects the river shell.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(100.2f, -18.1f))); for (int i = 0; i < 15; i++) Tick();
        Reach(new Vector3(102.4f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.BedCrest, 102.4f), 0));
        if (shell.State != CuriosityPickup.PickupState.FoundThisRun) throw new System.InvalidOperationException("The river shell is not found in the waterfall lake.");
        Debug.Log("River shell found in the waterfall lake after a drop off the waterfall shelves.");
        // Running up the bending daylight climb and down the entrance ramp, Mika is drawn running the
        // whole way: where a bend lifts her off the rock for a moment, no jump or landing drawing shows.
        void RequireSteadyStride(Vector2 start, float to)
        {
            var presentation = cat.GetComponentInChildren<MikaSpritePresentation>();
            cat.RespawnAt(CaveRoute.ToCourse(start)); for (int i = 0; i < 15; i++) Tick();
            float direction = Mathf.Sign(to - start.x); cat.Motion.SetMove(direction);
            for (int i = 0; i < 900 && direction * (CaveRoute.ToLocal(cat.transform.localPosition).x - to) < 0; i++)
            {
                Tick(); presentation.RenderPose(.02f);
                if (i > 20 && presentation.Animation.Current != MikaAnimation.Pose.Run)
                    throw new System.InvalidOperationException("Running the slope from " + start + " shows " + presentation.Animation.Current + " at " + CaveRoute.ToLocal(cat.transform.localPosition));
            }
            cat.Motion.SetMove(0);
            if (direction * (CaveRoute.ToLocal(cat.transform.localPosition).x - to) < 0) throw new System.InvalidOperationException("Running the slope from " + start + " stopped at " + CaveRoute.ToLocal(cat.transform.localPosition));
        }
        // A short jump (pressed and released before it starts, so it rises at only 4.4) is drawn as a
        // jump at once, not held on the rock like a lift-off at a bend, and the drawing rises as high
        // as Mika does instead of being pulled back to the rock under her.
        void RequireVisibleShortJump(Vector2 start, string place)
        {
            var presentation = cat.GetComponentInChildren<MikaSpritePresentation>();
            var sole = cat.GetComponent<BoxCollider2D>();
            cat.RespawnAt(CaveRoute.ToCourse(start)); for (int i = 0; i < 20; i++) { Tick(); presentation.RenderPose(.02f); }
            float Sole() => sole.bounds.min.y;
            float soleStart = Sole(), drawnStart = presentation.transform.position.y, rise = 0, drawnRise = 0;
            cat.Motion.PressJump(); cat.Motion.ReleaseJump();
            bool drawnAsJump = false;
            for (int i = 0; i < 40; i++)
            {
                Tick(); presentation.RenderPose(.02f);
                if (i < 3) drawnAsJump |= presentation.Animation.Current == MikaAnimation.Pose.Jump;
                rise = Mathf.Max(rise, Sole() - soleStart); drawnRise = Mathf.Max(drawnRise, presentation.transform.position.y - drawnStart);
            }
            if (!drawnAsJump) throw new System.InvalidOperationException("A short jump " + place + " was drawn as running on the rock.");
            if (rise < .25f || drawnRise < rise * .9f)
                throw new System.InvalidOperationException("A short jump " + place + " rises " + rise.ToString("F3") + " but is drawn rising only " + drawnRise.ToString("F3") + ".");
        }
        RequireVisibleShortJump(new Vector2(228.5f, 1.6f), "on the exit climb");
        RequireVisibleShortJump(new Vector2(44, -11), "on the fountain hall floor");
        RequireSteadyStride(new Vector2(200, -7.6f), 235);
        RequireSteadyStride(new Vector2(6.5f, -2.4f), 19.5f);
        Debug.Log("Mika runs the daylight climb and the entrance ramp without jump or landing drawings.");
        cat.RespawnAt(routeEnd); for (int i = 0; i < 15; i++) Tick();
        WalkTo(200); WalkTo(240);
        DropToFloor(203.5f, -5.8f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.ExitBank, 203.5f));
        WalkTo(199.5f); WalkTo(216);
        // The daylight hollow needs a hop out; walking alone stays inside it.
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(195.3f, -9.2f))); for (int i = 0; i < 20; i++) Tick();
        cat.Motion.SetMove(1); for (int i = 0; i < 60; i++) Tick(); cat.Motion.SetMove(0);
        if (CaveRoute.ToLocal(cat.transform.localPosition).x > 197.9f) throw new System.InvalidOperationException("The daylight hollow can be left without a hop.");
        Reach(new Vector3(200.4f, -8.14f, 1));
        // The fountain hall's boulder also needs a hop: running into it stops at its face.
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(22.4f, -11.5f))); for (int i = 0; i < 20; i++) Tick();
        cat.Motion.SetMove(1); for (int i = 0; i < 60; i++) Tick(); cat.Motion.SetMove(0);
        if (CaveRoute.ToLocal(cat.transform.localPosition).x > 25.2f) throw new System.InvalidOperationException("The hall boulder can be crossed without a hop.");
        // A miss over the first seep gully returns only backwards, up the spillway slope.
        DropToFloor(160, -12, CaveTerrainLayout.AlongFace(CaveTerrainLayout.SeepGully, 160));
        cat.Motion.SetMove(1); for (int i = 0; i < 120; i++) Tick(); cat.Motion.SetMove(0);
        if (CaveRoute.ToLocal(cat.transform.localPosition).x > 164.9f) throw new System.InvalidOperationException("The first seep gully leads forward.");
        WalkTo(146);
        // A miss over the second gully climbs the rock column back to the widest shelf.
        DropToFloor(180, -11.5f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.SeepGully, 180));
        cat.Motion.SetMove(1); for (int i = 0; i < 120; i++) Tick(); cat.Motion.SetMove(0);
        // The broken end face starts at x 185.05, so a cat pressed against it stays left of 185.2.
        if (CaveRoute.ToLocal(cat.transform.localPosition).x > 185.2f) throw new System.InvalidOperationException("The second seep gully leads forward: " + CaveRoute.ToLocal(cat.transform.localPosition));
        Reach(new Vector3(168.8f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.SeepGully, 168.8f), 0));
        Reach(new Vector3(166.1f, -14.6f, 1)); Reach(new Vector3(170.5f, -12.6f, 1));
        DropToFloor(8, .755f + 1.5f, .755f);
        WalkTo(14); WalkTo(7);
        Debug.Log("Seep gullies return backwards only. The daylight bank and upper entrance crown pass in both directions.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(101.5f, -19.49f))); for (int i = 0; i < 100; i++) Tick();
        if (!cat.Grounded || Mathf.Abs(CaveRoute.ToLocal(cat.transform.localPosition).y - (CaveTerrainLayout.AlongFace(CaveTerrainLayout.BedCrest, 101.5f) + .51f)) > .2f)
            throw new System.InvalidOperationException("The local miss did not reach the lake bed.");
        // The spillway wall closes the catch, so a miss costs the climb back.
        cat.Motion.SetMove(1); for (int i = 0; i < 60; i++) Tick(); cat.Motion.SetMove(0);
        if (CaveRoute.ToLocal(cat.transform.localPosition).x > 104.2f) throw new System.InvalidOperationException("The catch leads forward past the spillway wall.");
        // The way back leads up the catch and the cleft, then two ledges to the bed's lip.
        WalkTo(69); Reach(new Vector3(67.1f, -18, 1)); Reach(new Vector3(65.1f, -16.3f, 1)); Reach(new Vector3(63.2f, -14.55f, 1));
        Reach(new Vector3(72.2f, -15, 1));
        RequireNoShortcut();
        Debug.Log("Shared cave local recovery geometry passed; the waterfall shelves cannot be bypassed from below.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(31, -11.49f))); for (int i = 0; i < 15; i++) Tick();
        Reach(new Vector3(35.3f, -12, 0)); Reach(new Vector3(31, -12, 0));
        Debug.Log("Shared cave formerly mismatched seam passed in both directions without jumping.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(21.6f, -11.49f))); for (int i = 0; i < 15; i++) Tick();
        if (capture) { motion = "entrance-reverse"; motionTick = 0; recording = true; System.IO.Directory.CreateDirectory("artifacts/cave-rebuild-review/" + motion); }
        Reach(new Vector3(4.4f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.LeftShore, 4.4f), 0));
        Reach(new Vector3(2.4f, -.045f, 1));
        Debug.Log("Shared cave entrance climbs back with one hop at the bank edge.");
        Reach(new Vector3(-10, -1.245f, 0)); Reach(new Vector3(2.6f, -.045f, 0));
        Debug.Log("Connected approach shore passed in both directions.");
        if (capture) { recording = false; System.IO.File.WriteAllText("artifacts/cave-rebuild-review/" + motion + "/frames.txt", ((motionTick + 4) / 5).ToString()); }
        // Back out by the entrance edge and straight on along the main route: the view returns to
        // the surface without Mika ever passing the bank 10 lip.
        // Where Mika's box rests: the highest ground under its width.
        float Ground(float x)
        {
            float top = float.NegativeInfinity;
            foreach (float dx in new[] { -.42f, 0, .42f })
            {
                var hit = scene.GetPhysicsScene2D().Raycast(root.transform.TransformPoint(CaveRoute.ToCourse(new Vector2(x + dx, 4))), Vector2.down, 20);
                if (hit.collider) top = Mathf.Max(top, CaveRoute.ToLocal(root.transform.InverseTransformPoint(hit.point)).y);
            }
            return top;
        }
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(21.6f, -11.49f))); for (int i = 0; i < 15; i++) Tick();
        Reach(new Vector3(4.4f, CaveTerrainLayout.AlongFace(CaveTerrainLayout.LeftShore, 4.4f), 0));
        // A hop up onto the edge that stops short of the bank 10 lip.
        float leftmost = 99; cat.Motion.SetMove(-1); cat.PressJump();
        for (int i = 0; i < 60; i++) { var at = CaveRoute.ToLocal(cat.transform.localPosition); leftmost = Mathf.Min(leftmost, at.x); if (at.x < 3.75f) cat.Motion.SetMove(0); Tick(); }
        var edge = CaveRoute.ToLocal(cat.transform.localPosition);
        if (!cat.Grounded || edge.x < 3.25f || edge.x > 3.9f || leftmost < 3.25f) throw new System.InvalidOperationException("The hop onto the entrance edge ended at " + edge + " (leftmost " + leftmost + ").");
        Reach(new Vector3(8.5f, Ground(8.5f), 1)); Reach(new Vector3(16.9f, Ground(16.9f), 1));
        for (int i = 0; i < 90; i++) Tick();
        // In the cave the view would sit as low as it can while keeping Mika in frame (about -2), and
        // the roof cover would hide the river.
        var view = follow.GetComponent<Camera>(); Renderer cover = null;
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true)) if (renderer.name == "Roof cover seen from inside") cover = renderer;
        if (view.transform.position.y < 0 || cover.enabled)
            throw new System.InvalidOperationException("After leaving the entrance by its edge, the view stayed in the cave at " + view.transform.position + " (roof cover " + (cover.enabled ? "on" : "off") + ").");
        Debug.Log("Leaving the entrance by its edge (from " + edge + ") returns the view to the main route.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(-4.3f, .5f))); for (int i = 0; i < 80; i++) Tick();
        var standing = cat.transform.localPosition; for (int i = 0; i < 100; i++) Tick();
        if (!cat.Grounded || Vector2.Distance(standing, cat.transform.localPosition) > .06f) throw new System.InvalidOperationException("Natural bank incline drifts while idle.");
        cat.PressJump(); Tick(); if (cat.GetComponent<Rigidbody2D>().linearVelocity.y < 5) throw new System.InvalidOperationException("Jump from the natural bank incline failed.");
        Debug.Log("Natural bank incline supports idle and jumping.");
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(10, CaveTerrainLayout.AlongFace(CaveTerrainLayout.LeftShore, 10) + 1)));
        for (int i = 0; i < 75; i++) Tick();
        var pose = cat.GetComponentInChildren<MikaSpritePresentation>();
        pose.RenderPose(0);
        var pivot = CaveRoute.ToLocal(pose.transform.position);
        var tangent = pose.transform.right;
        foreach (float side in new[] { -.28f, .28f })
        {
            var paw = pivot + (Vector2)tangent * side;
            if (!cat.Grounded || Mathf.Abs(paw.y - CaveTerrainLayout.AlongFace(CaveTerrainLayout.LeftShore, paw.x)) > .09f)
                throw new System.InvalidOperationException("The cave ramp leaves a visible gap beneath the planted stance.");
        }
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(44, -12.16f))); for (int i = 0; i < 15; i++) Tick();
        course.TogglePause(); var paused = cat.transform.position; for (int i = 0; i < 20; i++) Tick();
        if (cat.transform.position != paused) throw new System.InvalidOperationException("Pause moved the cave player."); course.TogglePause();
        course.RetryCheckpoint();
        if (Vector2.Distance(cat.transform.localPosition, MovementCourse.LevelOneCheckpointSpawns[0]) > .01f) throw new System.InvalidOperationException("Cave retry changed the main checkpoint.");
        foreach (float x in new[] { 28, 55, 95, 150 })
        {
            cat.RespawnAt(CaveRoute.ToCourse(new Vector2(x, -2.9f))); cat.Launch(new Vector2(0, -20)); for (int i = 0; i < 10; i++) Tick();
            if (!water.Active) throw new System.InvalidOperationException("Main river missed the water reaction at " + x);
            for (int i = 0; i < 340 && water.Active; i++) Tick();
            if (cat.transform.localPosition.x >= CaveRoute.Origin - 20) throw new System.InvalidOperationException("Main water admitted a fall into the cave at " + x);
        }
        // An invulnerable cat stands on the river above the cave: no water sequence and no retry.
        cat.Invulnerable = true; int retries = course.Run.Retries;
        foreach (float x in new[] { 28, 150 })
        {
            cat.RespawnAt(CaveRoute.ToCourse(new Vector2(x, -2.2f))); for (int i = 0; i < 60; i++) Tick();
            if (water.Active || course.Run.Retries != retries || !cat.Grounded)
                throw new System.InvalidOperationException("An invulnerable cat did not stand on the river at " + x);
        }
        cat.Invulnerable = false;
        // Developer flight from the surface down into the dry fountain hall: when flight ends there,
        // the flight path is not mistaken for a fall through the river.
        cat.RespawnAt(CaveRoute.ToCourse(new Vector2(2.6f, .52f))); for (int i = 0; i < 15; i++) Tick();
        retries = course.Run.Retries; cat.Flying = true;
        var hall = CaveRoute.ToCourse(new Vector2(44, -11.6f));
        for (int i = 0; i < 600 && Vector2.Distance(cat.transform.localPosition, hall) > .3f; i++) { cat.FlyDirection = (hall - (Vector2)cat.transform.localPosition).normalized; Tick(); }
        cat.FlyDirection = Vector2.zero; cat.Flying = false;
        for (int i = 0; i < 40; i++) Tick();
        if (water.Active || course.Run.Retries != retries || !cat.Grounded || CaveRoute.ToLocal(cat.transform.localPosition).y > -11)
            throw new System.InvalidOperationException("Ending developer flight in the fountain hall started a recovery at " + CaveRoute.ToLocal(cat.transform.localPosition));
        course.RestartRun(); if (course.Run.Checkpoint != 0 || cat.transform.localPosition.x >= 0) throw new System.InvalidOperationException("Restart did not return to the level beginning.");
        Debug.Log("Shared cave water, pause, retry and restart passed; an invulnerable cat stands on the river; flight into the hall ends there.");
        Object.DestroyImmediate(root);
    }
    // Every running jump from the cleft and the catch, in either direction and from several run-ups,
    // must land below the shelves: none may reach a waterfall shelf except the first one, from the lip.
    static void RequireNoShortcutIn(CatController cat, System.Action tick)
    {
        var shelves = System.Array.FindAll(CaveTerrainLayout.Floors, f => f.x >= 68 && f.x < 111);
        var failures = new System.Text.StringBuilder();
        for (float x = 68.6f; x <= 104; x += .5f)
            foreach (float direction in new[] { -1f, 1f })
                foreach (float runUp in new[] { 0f, 1.5f, 3f })
                {
                    float start = x - direction * runUp;
                    if (start < 68.4f || start > 103.8f) continue;
                    cat.RespawnAt(CaveRoute.ToCourse(new Vector2(start, CaveTerrainLayout.AlongFace(CaveTerrainLayout.BedCrest, start) + .6f)));
                    for (int i = 0; i < 10; i++) tick();
                    cat.Motion.SetMove(direction); bool jumped = false;
                    for (int i = 0; i < 140; i++)
                    {
                        var p = CaveRoute.ToLocal(cat.transform.localPosition);
                        if (!jumped && cat.Grounded && direction * (p.x - x) >= 0) { cat.PressJump(); jumped = true; }
                        tick();
                        if (jumped && cat.Grounded && i > 8)
                        {
                            p = CaveRoute.ToLocal(cat.transform.localPosition);
                            foreach (var shelf in shelves) if (p.x > shelf.x - .3f && p.x < shelf.x + shelf.z + .3f && Mathf.Abs(p.y - .5f - shelf.y) < .3f)
                                    failures.Append(" from x " + x.ToString("F1") + (direction > 0 ? " right" : " left") + " run-up " + runUp + " onto " + shelf);
                            break;
                        }
                    }
                    cat.Motion.SetMove(0);
                }
        if (failures.Length > 0) throw new System.InvalidOperationException("The waterfall shelves can be reached from below:" + failures);
    }
    static void Save(Camera view, int index)
    {
        foreach (int width in new[] { 960, 640 })
        {
            int height = width * 9 / 16; var target = new RenderTexture(width, height, 24); target.Create(); var previous = view.targetTexture; var active = RenderTexture.active; var rect = view.rect;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                view.rect = new Rect(0, 0, 1, 1); view.targetTexture = target; view.Render(); RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
                string name = "artifacts/cave-rebuild-review/entry-" + index + "-" + width; System.IO.File.WriteAllBytes(name + ".png", image.EncodeToPNG());
                if (width == 640) { var pixels = image.GetPixels32(); for (int i = 0; i < pixels.Length; i++) { byte v = (byte)(pixels[i].r * .2126f + pixels[i].g * .7152f + pixels[i].b * .0722f); pixels[i] = new Color32(v, v, v, 255); } image.SetPixels32(pixels); image.Apply(); System.IO.File.WriteAllBytes(name + "-gray.png", image.EncodeToPNG()); }
            }
            finally { view.rect = rect; view.targetTexture = previous; RenderTexture.active = active; Object.DestroyImmediate(image); target.Release(); Object.DestroyImmediate(target); }
        }
    }
    static void SaveFrame(Camera view, string path)
    {
        const int width = 640, height = 360; var target = new RenderTexture(width, height, 24); target.Create(); var previous = view.targetTexture; var active = RenderTexture.active; var rect = view.rect;
        var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try { view.rect = new Rect(0, 0, 1, 1); view.targetTexture = target; view.Render(); RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply(); System.IO.File.WriteAllBytes(path, image.EncodeToPNG()); }
        finally { view.rect = rect; view.targetTexture = previous; RenderTexture.active = active; Object.DestroyImmediate(image); target.Release(); Object.DestroyImmediate(target); }
    }
    public static void Stencils()
    {
        System.IO.Directory.CreateDirectory("artifacts/cave-rebuild-stencils");
        var frames = new[] { new Rect(-2.21f, -6.045f, 6, 6), new Rect(-6, -8.8f, 6, 6), new Rect(3.4f, -6.4f, 6, 6), new Rect(5.99f, -5.245f, 6, 6), new Rect(9, -13, 6, 6), new Rect(12, -10.5f, 6, 6) };
        for (int k = 0; k < frames.Length; k++)
        {
            var image = new Texture2D(1536, 1536, TextureFormat.RGBA32, false); var pixels = new Color32[1536 * 1536]; var frame = frames[k];
            for (int y = 0; y < 1536; y++)
                for (int x = 0; x < 1536; x++)
                {
                    var point = new Vector2(frame.x + (x + .5f) / 256, frame.y + (y + .5f) / 256);
                    bool solid = CaveRoute.Contains(k == 3 || k == 5 ? CaveTerrainLayout.EntryRoof : CaveTerrainLayout.LeftShore, point);
                    pixels[y * 1536 + x] = solid ? new Color32(116, 100, 142, 255) : new Color32(0, 0, 0, 0);
                }
            image.SetPixels32(pixels); image.Apply(); System.IO.File.WriteAllBytes("artifacts/cave-rebuild-stencils/entry-" + k + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image);
        }
    }
}
