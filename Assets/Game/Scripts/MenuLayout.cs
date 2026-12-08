using System.Collections.Generic;
using UnityEngine;

public static class MenuLayout
{
    public static Rect Letterbox16By9(int width, int height)
    {
        if (width <= 0 || height <= 0) return new Rect(0, 0, 1, 1);
        float ratio = (float)width / height;
        const float target = 16f / 9f;
        return ratio > target
            ? new Rect((1f - target / ratio) * 0.5f, 0, target / ratio, 1)
            : new Rect(0, (1f - ratio / target) * 0.5f, 1, ratio / target);
    }

    // Screen.safeArea uses a bottom-left origin; IMGUI uses top-left.
    public static Rect ContentRegion(int width, int height, Rect safeArea)
    {
        float x = Mathf.Clamp(safeArea.x, 0, width);
        float top = Mathf.Clamp(height - safeArea.yMax, 0, height);
        float right = Mathf.Clamp(safeArea.xMax, x, width);
        float bottom = Mathf.Clamp(height - safeArea.y, top, height);
        return new Rect(x, top, right - x, bottom - top);
    }

    public static float Scale(Rect region)
        => Mathf.Clamp(Mathf.Min(region.width / 420f, region.height / 600f), 0.85f, 1.2f);
}

// Keyboard focus rules for the IMGUI menus, kept free of GUI calls so they can be tested.
public static class MenuFocus
{
    // Space kept above a focused control when the content scrolls to reveal it.
    public const float RevealMargin = 80;

    // Tab/Down move forward, Shift+Tab/Up backward, wrapping around. Without a focused
    // control, forward starts at the first control and backward at the last.
    // Returns null when the key does not navigate or there is nothing to focus.
    public static string Next(IList<string> controls, string focused, KeyCode key, bool shift)
    {
        if (controls == null || controls.Count == 0) return null;
        if (key != KeyCode.Tab && key != KeyCode.DownArrow && key != KeyCode.UpArrow) return null;
        bool backward = shift || key == KeyCode.UpArrow;
        int index = controls.IndexOf(focused);
        if (index < 0) return controls[backward ? controls.Count - 1 : 0];
        return controls[(index + (backward ? -1 : 1) + controls.Count) % controls.Count];
    }

    // Enter activates the focused control; Alt+Enter is reserved for fullscreen.
    public static bool Activates(KeyCode key, bool alt) => !alt && (key == KeyCode.Return || key == KeyCode.KeypadEnter);

    // Scroll position that reveals a newly focused control. Pinned controls sit outside the
    // scrolling content (for example Back to settings), so focusing them keeps the content in place.
    public static float Reveal(float currentScroll, float controlTop, bool pinned)
        => pinned ? currentScroll : Mathf.Max(0, controlTop - RevealMargin);
}
