using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Hidden developer mode: start warning, developer pages, shortcuts, badge and overlays.
// See DeveloperMode for the session-only state; nothing here is saved.
public sealed partial class StarterScreen
{
    // True when the current run was started with developer mode on. Such runs never save results.
    bool developerRun;
    // Custom jump target typed on the jump page and a remembered position; session only.
    string jumpX = "", jumpY = "", jumpError = "";
    JumpPoint rememberedPoint;
    bool editingCoordinates;
    bool lastCompletionDeveloper;
    // The in-run confirmation before developer mode is turned on for the current run.
    bool confirmDeveloperInRun;
    // A run start waiting for the developer-mode warning to be answered.
    Action pendingDeveloperStart;
    bool wasDeveloperWarning;
    // 0: none, 1: developer options, 2: jump list.
    int developerPage;
    Vector2 developerScroll;
    float framesPerSecond;
    GUIStyle developerBadgeStyle, developerInfoStyle;
    Transform overlayRoot;
    Collider2D[] overlayColliders = new Collider2D[0];
    float overlayCollidersAt;

    static readonly Color SolidColliderColor = new Color(.35f, 1, .45f);
    static readonly Color SupportColliderColor = new Color(.25f, .9f, 1);
    static readonly Color ZoneColliderColor = new Color(1, .86f, .2f);
    static readonly Color CatColliderColor = new Color(1, .45f, .95f);
    static readonly Color WaterColor = new Color(.3f, .55f, 1);
    static readonly Color CameraLimitColor = new Color(1, .3f, .25f);
    static readonly Color DeadZoneColor = new Color(1, .6f, .15f);
    static readonly Color FixedHeightColor = new Color(.72f, .45f, 1);
    static readonly Color BadgeColor = new Color(.86f, .2f, .45f, .92f);

    const string StartDeveloperLabel = "Start in developer mode";

    CatController ActiveCat => course != null ? course.Cat : rangedArena != null ? rangedArena.Cat : stompArena != null ? stompArena.Cat : null;
    Camera RunCamera => course != null ? course.View : rangedArena != null ? rangedArena.ArenaCamera : stompArena != null ? stompArena.ArenaCamera : null;
    Transform RunRoot => course != null ? course.transform : rangedArena != null ? rangedArena.transform : stompArena != null ? stompArena.transform : null;
    IReadOnlyList<JumpPoint> JumpTargets => course != null && course.JumpPoints != null ? course.JumpPoints : (IReadOnlyList<JumpPoint>)new JumpPoint[0];
    bool Modal => popup || pendingDeveloperStart != null;

    void StartDeveloperSession()
    {
        bool requested = Environment.GetCommandLineArgs().Contains("--dev");
        DeveloperMode.StartSession(Application.isEditor || Preview || requested);
    }

    // Every run start, including Restart and Play again from the menus, asks first while the mode is on.
    // R and Backspace inside a run restart directly and keep the run's mode.
    void BeginRun(Action start)
    {
        Action begin = () =>
        {
            start();
            developerRun = DeveloperMode.Enabled;
            developerPage = 0;
        };
        if (!DeveloperMode.Enabled) { begin(); return; }
        pendingDeveloperStart = begin;
        previousFocus.Clear();
        gameplayMenuVisible = false;
    }

    void SetDeveloperMode(bool value)
    {
        // The menu shows the switch only outside runs; this guard keeps that rule for every caller.
        DeveloperMode.TrySetEnabled(value, ActiveRun != null);
    }

    // Turning the mode on during a run makes the whole run a developer run: its result is never saved.
    // There is no way back during the run; the mode is turned off only in the main-menu settings.
    void EnableDeveloperModeDuringRun()
    {
        if (ActiveRun == null || DeveloperMode.Enabled) return;
        if (!DeveloperMode.TrySetEnabled(true, true)) return;
        developerRun = true;
        confirmDeveloperInRun = false;
        gameplaySettings = false;
        developerPage = 1;
        developerScroll = Vector2.zero;
        gameplayMenuVisible = false;
    }

    // In-run settings: offer turning the mode on (never off) once it is unlocked.
    void DrawInRunDeveloperSetting()
    {
        if (!DeveloperMode.Unlocked) return;
        GUILayout.Space(12);
        Label("Developer", headingStyle);
        if (DeveloperMode.Enabled)
        {
            Label("Developer mode is on for this run. It can only be turned off in the main menu settings.", smallStyle);
            return;
        }
        if (Button("Turn on developer mode...", "developer-enable"))
        {
            confirmDeveloperInRun = true;
            gameplayMenuVisible = false;
        }
        Label("Turning it on during a run cannot be undone until you return to the main menu.", smallStyle);
    }

    // Returns 1 to turn the mode on for this run, 2 to go back.
    int DrawInRunDeveloperConfirmation()
    {
        Label("Turn on developer mode?", headingStyle);
        Label("The current run's progress will no longer count: nothing from this run will be saved, " +
            "including best times and completion. Developer mode cannot be turned off during this run; " +
            "turn it off in the main menu settings.", smallStyle);
        GUILayout.Space(8);
        if (Button("Turn on developer mode", "developer-enable-confirm", true)) return 1;
        if (Button("Back to settings", "developer-enable-back", true)) return 2;
        return 0;
    }

    bool RunFinished()
    {
        bool levelFinished = course != null && course.LevelOne && course.HasReachedExit;
        return levelFinished || (rangedArena != null ? rangedArena.Combat.Finished : stompArena != null && stompArena.Combat.Finished);
    }

    void PauseOrResumeRun()
    {
        if (course != null) course.TogglePause();
        else if (rangedArena != null) rangedArena.TogglePause();
        else if (stompArena != null) stompArena.TogglePause();
    }

    void OpenDeveloperPage(int target)
    {
        if (ActiveRun == null || !DeveloperMode.Enabled || pendingDeveloperStart != null) return;
        bool finished = RunFinished();
        if (developerPage == target)
        {
            developerPage = 0;
            if (ActiveRun.Paused && !finished) PauseOrResumeRun();
            return;
        }
        if (!ActiveRun.Paused && !finished) PauseOrResumeRun();
        if (!ActiveRun.Paused && !finished) return;
        if (target == 2 && JumpTargets.Count == 0) target = 1;
        gameplaySettings = false;
        developerPage = target;
        developerScroll = Vector2.zero;
        gameplayMenuVisible = false;
    }

    void UpdateDeveloperTools()
    {
        framesPerSecond = Mathf.Lerp(framesPerSecond <= 0 ? 60 : framesPerSecond,
            1 / Mathf.Max(.0001f, Time.unscaledDeltaTime), .1f);
        var cat = ActiveCat;
        if (cat == null) return;
        bool on = DeveloperMode.Enabled;
        cat.Invulnerable = on && DeveloperMode.Invulnerable;
        cat.Flying = on && DeveloperMode.Fly;
        cat.FlyCollision = DeveloperMode.FlyCollision;
        // Typing coordinates must not trigger gameplay keys such as Backspace (restart run) or R (retry).
        var input = cat.GetComponent<CatInput>();
        bool typing = editingCoordinates && developerPage == 2 && pendingDeveloperStart == null;
        if (input != null && input.enabled == typing) input.enabled = !typing;
        var keyboard = Keyboard.current;
        var gamepad = Gamepad.current;
        if (cat.Flying)
        {
            var direction = Vector2.zero;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.y -= 1;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.y += 1;
            }
            if (gamepad != null) direction += gamepad.leftStick.ReadValue();
            cat.FlyDirection = direction;
            cat.FlyFast = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
        }
        if (!on || keyboard == null || pendingDeveloperStart != null || typing) return;
        if (keyboard.f1Key.wasPressedThisFrame) OpenDeveloperPage(1);
        if (keyboard.f8Key.wasPressedThisFrame) OpenDeveloperPage(2);
        if (keyboard.f2Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.Invulnerable);
        if (keyboard.f3Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.Fly);
        if (keyboard.f4Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.FlyCollision);
        if (keyboard.f5Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.ShowColliders);
        if (keyboard.f6Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.ShowCameraBounds);
        if (keyboard.f7Key.wasPressedThisFrame) DeveloperMode.Toggle(DeveloperMode.Option.ShowPosition);
    }

    // Main-menu settings only; the switch is never offered during a run.
    void DrawDeveloperSetting()
    {
        if (!DeveloperMode.Unlocked) return;
        GUILayout.Space(12);
        Label("Developer", headingStyle);
        if (Button(DeveloperMode.Enabled ? "Developer mode: On" : "Developer mode: Off")) SetDeveloperMode(!DeveloperMode.Enabled);
        Label("Testing tools for levels: invulnerability, flight, overlays and jump points. " +
            "Runs in developer mode never save best times or progress. The mode turns off when the game closes.", smallStyle);
    }

    // Returns 1 to start in developer mode, 2 to turn it off and start, 3 to go back.
    int DrawDeveloperStartWarning()
    {
        Label("Developer mode is on", headingStyle);
        Label("This run will not save best times, completion or other progress. Developer options can be changed during the run.", smallStyle);
        GUILayout.Space(8);
        int choice = 0;
        if (Button(StartDeveloperLabel, fixedNavigation: true)) choice = 1;
        if (Button("Turn developer mode off and start", fixedNavigation: true)) choice = 2;
        if (Button("Back", "Back from developer warning", true)) choice = 3;
        return choice;
    }

    void ApplyDeveloperStartChoice(int choice)
    {
        if (choice == 0 || pendingDeveloperStart == null) return;
        var start = pendingDeveloperStart;
        pendingDeveloperStart = null;
        previousFocus.Clear();
        gameplayMenuVisible = false;
        if (choice == 3) return;
        if (choice == 2) DeveloperMode.DisableBeforeStart();
        start();
    }

    // Draws the main-menu version of the start warning over the menu.
    void DrawDeveloperWarningPopup(float width, float height)
    {
        if (pendingDeveloperStart == null) { wasDeveloperWarning = false; return; }
        focusable.Clear();
        GUI.color = new Color(0, 0, 0, 0.72f);
        GUI.DrawTexture(new Rect(0, 0, width, height), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.enabled = true;
        float popupWidth = Mathf.Min(480, width - 24), popupHeight = Mathf.Min(330, height - 24);
        GUILayout.BeginArea(new Rect((width - popupWidth) / 2, (height - popupHeight) / 2, popupWidth, popupHeight), panelStyle);
        int choice = DrawDeveloperStartWarning();
        GUILayout.EndArea();
        if (!wasDeveloperWarning) GUI.FocusControl(StartDeveloperLabel);
        wasDeveloperWarning = true;
        ApplyDeveloperStartChoice(choice);
    }

    // Developer options page inside the pause menu. Returns true when Back was chosen.
    bool DrawDeveloperOptions(out bool openJumps)
    {
        Label("Developer", headingStyle);
        developerScroll = GUILayout.BeginScrollView(developerScroll);
        foreach (var option in DeveloperMode.Options)
        {
            string onOff = DeveloperMode.Get(option) ? "On" : "Off";
            if (Button(DeveloperMode.Label(option) + ": " + onOff + "  (" + DeveloperMode.Shortcut(option) + ")", "developer-" + option))
                DeveloperMode.Toggle(option);
            Label(DeveloperMode.Explanation(option), smallStyle);
        }
        openJumps = JumpTargets.Count > 0 && Button("Jump to...  (F8)", "developer-jumps");
        Label("F1 opens this page. Developer mode itself can only be switched in the main menu settings.", smallStyle);
        GUILayout.EndScrollView();
        return Button("Back to pause", "developer-back", true);
    }

    // Jump list grouped by area and in route order. Returns true when Back was chosen.
    // Accepts a dot or a comma as the decimal separator, independent of the system language.
    internal static bool TryParseCoordinate(string text, out float value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        return float.TryParse(text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out value) && !float.IsNaN(value) && !float.IsInfinity(value);
    }

    // Returns the typed position as a jump point, or null with jumpError set.
    JumpPoint TypedJumpPoint()
    {
        if (course == null) return null;
        if (!TryParseCoordinate(jumpX, out float x) || !TryParseCoordinate(jumpY, out float y))
        {
            jumpError = "Enter two numbers, for example 512.5 and 7.";
            return null;
        }
        jumpError = "";
        return course.PointAt($"x {x:0.##}, y {y:0.##}", new Vector2(x, y));
    }

    void RememberCurrentPosition()
    {
        if (course == null) return;
        var position = course.CatPosition;
        rememberedPoint = course.PointAt($"Remembered position (x {position.x:0.##}, y {position.y:0.##})", position);
    }

    bool DrawJumpList(out JumpPoint target)
    {
        target = null;
        Label("Jump to", headingStyle);
        Label("Mika arrives as if on foot: earlier checkpoints count as reached, later ones do not. The run timer keeps running.", smallStyle);
        developerScroll = GUILayout.BeginScrollView(developerScroll);
        string group = null;
        foreach (var point in JumpTargets)
        {
            if (point.Group != group) { group = point.Group; GUILayout.Space(6); Label(group, textStyle); }
            string detail = point.Checkpoint == 0 ? "no checkpoint reached" : "checkpoint " + point.Checkpoint + " active";
            if (Button(point.Name + "  -  " + detail, "jump-" + point)) target = point;
        }
        if (course != null)
        {
            GUILayout.Space(6);
            Label(JumpPointCatalog.Custom, textStyle);
            Label("Coordinates are course-local, as shown by the position overlay (F7). Mika is placed with her center at that point.", smallStyle);
            GUILayout.BeginHorizontal();
            Label("x", smallStyle);
            GUI.SetNextControlName("jump-x");
            jumpX = GUILayout.TextField(jumpX, 12, GUILayout.Width(110));
            GUILayout.Space(12);
            Label("y", smallStyle);
            GUI.SetNextControlName("jump-y");
            jumpY = GUILayout.TextField(jumpY, 12, GUILayout.Width(110));
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();
            if (Button("Go to x, y", "jump-typed")) target = TypedJumpPoint();
            if (jumpError.Length > 0) Label(jumpError, smallStyle);
            var current = course.CatPosition;
            if (Button($"Remember current position (x {current.x:0.##}, y {current.y:0.##})", "jump-remember")) RememberCurrentPosition();
            if (rememberedPoint != null && Button("Jump to " + rememberedPoint.Name, "jump-remembered")) target = rememberedPoint;
        }
        if (Event.current.type == EventType.Repaint)
        {
            string focused = GUI.GetNameOfFocusedControl();
            editingCoordinates = focused == "jump-x" || focused == "jump-y";
        }
        GUILayout.EndScrollView();
        return Button("Back to developer", "jump-back", true);
    }

    void PrepareDeveloperStyles()
    {
        if (developerBadgeStyle != null) return;
        developerBadgeStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            padding = new RectOffset(10, 10, 4, 4)
        };
        developerBadgeStyle.normal.textColor = Color.white;
        developerInfoStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, padding = new RectOffset(8, 8, 4, 4) };
        developerInfoStyle.normal.textColor = Color.white;
    }

    // Always visible while the mode is on: "DEV" in menus, the active options during a run.
    void DrawDeveloperBadge(bool inRun)
    {
        if (!DeveloperMode.Enabled || Event.current.type != EventType.Repaint) return;
        PrepareDeveloperStyles();
        var content = new GUIContent(inRun ? DeveloperMode.Summary() : "DEV");
        var size = developerBadgeStyle.CalcSize(content);
        var region = MenuLayout.ContentRegion(Screen.width, Screen.height, Screen.safeArea);
        float right = region.xMax - 12, top = region.y + 10;
        if (inRun)
        {
            var viewport = MenuLayout.Letterbox16By9(Screen.width, Screen.height);
            right = Mathf.Min(region.xMax, viewport.xMax * Screen.width) - 12;
            // Below the run timer.
            top = Mathf.Max(region.y, (1 - viewport.yMax) * Screen.height) + 52;
        }
        var rect = new Rect(right - size.x, top, size.x, size.y);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, BadgeColor, 0, 4);
        GUI.Label(rect, content, developerBadgeStyle);
    }

    void DrawDeveloperOverlays()
    {
        if (!DeveloperMode.Enabled || Event.current.type != EventType.Repaint) return;
        var view = RunCamera;
        var root = RunRoot;
        var cat = ActiveCat;
        if (view == null || root == null || cat == null) return;
        PrepareDeveloperStyles();
        var legend = new List<KeyValuePair<Color, string>>();
        if (DeveloperMode.ShowColliders)
        {
            DrawColliders(view, root);
            legend.Add(new KeyValuePair<Color, string>(SolidColliderColor, "Solid platform or wall"));
            legend.Add(new KeyValuePair<Color, string>(SupportColliderColor, "Moving support"));
            legend.Add(new KeyValuePair<Color, string>(ZoneColliderColor, "Checkpoint or trigger zone"));
            legend.Add(new KeyValuePair<Color, string>(CatColliderColor, "Mika's collider"));
            if (course != null)
            {
                float water = root.TransformPoint(new Vector3(0, WaterRecovery.SurfaceY)).y;
                HorizontalLine(view, water, WaterColor, 2);
                legend.Add(new KeyValuePair<Color, string>(WaterColor, "Water surface"));
            }
        }
        if (DeveloperMode.ShowCameraBounds && course != null && course.CameraFollow != null)
        {
            DrawCameraBounds(view, root, course.CameraFollow, cat);
            legend.Add(new KeyValuePair<Color, string>(CameraLimitColor, "Camera left and right limit"));
            legend.Add(new KeyValuePair<Color, string>(DeadZoneColor, "Vertical dead zone"));
            legend.Add(new KeyValuePair<Color, string>(FixedHeightColor, "Fixed-height section"));
        }
        var viewport = view.pixelRect;
        float top = Screen.height - viewport.yMax;
        if (DeveloperMode.ShowPosition)
        {
            Vector2 local = root.InverseTransformPoint(cat.transform.position);
            string text = $"x {local.x:0.00}   y {local.y:0.00}" +
                (ActiveRun != null ? $"   checkpoint {ActiveRun.Checkpoint}" : "") +
                $"\n{Mathf.RoundToInt(framesPerSecond)} FPS";
            var content = new GUIContent(text);
            var size = developerInfoStyle.CalcSize(content);
            var rect = new Rect(viewport.x + 10, top + 10, size.x, size.y);
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, new Color(0, 0, 0, .6f), 0, 4);
            GUI.Label(rect, content, developerInfoStyle);
        }
        if (legend.Count > 0)
        {
            float lineHeight = 20, width = 250;
            var box = new Rect(viewport.x + 10, top + viewport.height - 10 - legend.Count * lineHeight - 8, width, legend.Count * lineHeight + 8);
            GUI.DrawTexture(box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, new Color(0, 0, 0, .6f), 0, 4);
            for (int i = 0; i < legend.Count; i++)
            {
                var line = new Rect(box.x + 6, box.y + 4 + i * lineHeight, width - 12, lineHeight);
                GUI.DrawTexture(new Rect(line.x, line.y + 6, 18, 8), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, legend[i].Key, 0, 0);
                GUI.Label(new Rect(line.x + 22, line.y - 2, line.width - 22, lineHeight + 4), legend[i].Value, developerInfoStyle);
            }
        }
    }

    void DrawColliders(Camera view, Transform root)
    {
        if (overlayRoot != root || Time.unscaledTime >= overlayCollidersAt)
        {
            overlayRoot = root;
            overlayColliders = root.GetComponentsInChildren<Collider2D>();
            overlayCollidersAt = Time.unscaledTime + 1;
        }
        var screen = new Rect(0, 0, Screen.width, Screen.height);
        var outline = new List<Vector2>();
        foreach (var collider in overlayColliders)
        {
            if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy) continue;
            var bounds = collider.bounds;
            var min = ToGui(view, bounds.min);
            var max = ToGui(view, bounds.max);
            if (!screen.Overlaps(Rect.MinMaxRect(min.x, max.y, max.x, min.y))) continue;
            Color color = collider.GetComponent<CatController>() ? CatColliderColor :
                collider.isTrigger ? ZoneColliderColor :
                collider.GetComponent<MovingSupport>() ? SupportColliderColor : SolidColliderColor;
            outline.Clear();
            if (collider is PolygonCollider2D polygon)
            {
                for (int path = 0; path < polygon.pathCount; path++)
                {
                    outline.Clear();
                    foreach (var point in polygon.GetPath(path))
                        outline.Add(ToGui(view, polygon.transform.TransformPoint(point + polygon.offset)));
                    Polyline(outline, color);
                }
                continue;
            }
            if (collider is BoxCollider2D box)
            {
                Vector2 half = box.size / 2;
                foreach (var corner in new[] { new Vector2(-half.x, -half.y), new Vector2(half.x, -half.y), new Vector2(half.x, half.y), new Vector2(-half.x, half.y) })
                    outline.Add(ToGui(view, box.transform.TransformPoint(box.offset + corner)));
            }
            else
            {
                outline.Add(ToGui(view, new Vector3(bounds.min.x, bounds.min.y)));
                outline.Add(ToGui(view, new Vector3(bounds.max.x, bounds.min.y)));
                outline.Add(ToGui(view, new Vector3(bounds.max.x, bounds.max.y)));
                outline.Add(ToGui(view, new Vector3(bounds.min.x, bounds.max.y)));
            }
            Polyline(outline, color);
        }
    }

    void DrawCameraBounds(Camera view, Transform root, CatCamera follow, CatController cat)
    {
        var viewport = view.pixelRect;
        float top = Screen.height - viewport.yMax, bottom = Screen.height - viewport.y;
        foreach (float boundary in new[] { follow.leftBoundary, follow.rightBoundary })
        {
            float x = ToGui(view, root.TransformPoint(new Vector3(boundary, 0))).x;
            if (x >= viewport.x && x <= viewport.xMax) Fill(new Rect(x - 1.5f, top, 3, viewport.height), CameraLimitColor);
        }
        float fixedEnd = follow.ascent ? CatCamera.FixedHeightEndX : follow.rightBoundary;
        float fixedLeft = Mathf.Max(viewport.x, ToGui(view, root.TransformPoint(new Vector3(follow.leftBoundary, 0))).x);
        float fixedRight = Mathf.Min(viewport.xMax, ToGui(view, root.TransformPoint(new Vector3(fixedEnd, 0))).x);
        if (follow.fixedHeight && fixedRight > fixedLeft)
        {
            Fill(new Rect(fixedLeft, top, fixedRight - fixedLeft, 8), FixedHeightColor);
            Fill(new Rect(fixedLeft, bottom - 8, fixedRight - fixedLeft, 8), FixedHeightColor);
            if (follow.ascent && fixedRight < viewport.xMax) Fill(new Rect(fixedRight - 1, top, 2, viewport.height), FixedHeightColor);
        }
        float catX = root.InverseTransformPoint(cat.transform.position).x;
        if (follow.ascent && catX >= CatCamera.FixedHeightEndX)
        {
            float upper = ToGui(view, root.TransformPoint(new Vector3(0, follow.TrackedHeight + CatCamera.UpperEdge))).y;
            float lower = ToGui(view, root.TransformPoint(new Vector3(0, follow.TrackedHeight + CatCamera.LowerEdge))).y;
            var band = Rect.MinMaxRect(viewport.x, Mathf.Max(top, upper), viewport.xMax, Mathf.Min(bottom, lower));
            if (band.height > 0)
            {
                Fill(band, new Color(DeadZoneColor.r, DeadZoneColor.g, DeadZoneColor.b, .12f));
                Fill(new Rect(band.x, band.y - 1, band.width, 2), DeadZoneColor);
                Fill(new Rect(band.x, band.yMax - 1, band.width, 2), DeadZoneColor);
            }
        }
    }

    static Vector2 ToGui(Camera view, Vector3 world)
    {
        var screen = view.WorldToScreenPoint(world);
        return new Vector2(screen.x, Screen.height - screen.y);
    }

    static void Fill(Rect rect, Color color) =>
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 0);

    static void HorizontalLine(Camera view, float worldY, Color color, float thickness)
    {
        var viewport = view.pixelRect;
        float y = Screen.height - view.WorldToScreenPoint(new Vector3(view.transform.position.x, worldY)).y;
        if (y < Screen.height - viewport.yMax || y > Screen.height - viewport.y) return;
        Fill(new Rect(viewport.x, y - thickness / 2, viewport.width, thickness), color);
    }

    static void Polyline(List<Vector2> points, Color color)
    {
        for (int i = 0; i < points.Count; i++) Line(points[i], points[(i + 1) % points.Count], color, 2);
    }

    static void Line(Vector2 from, Vector2 to, Color color, float thickness)
    {
        var delta = to - from;
        float length = delta.magnitude;
        if (length < .5f) return;
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, from);
        Fill(new Rect(from.x, from.y - thickness / 2, length, thickness), color);
        GUI.matrix = matrix;
    }
}
