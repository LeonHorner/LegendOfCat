using System.Collections.Generic;
using UnityEngine;

// Hidden developer tools for testing levels quickly. Session-only by design:
// nothing in this class is ever written to settings, saves or any other file,
// and every game start begins with the mode locked or unlocked, but switched off.
public static class DeveloperMode
{
    public const int UnlockClicks = 5;
    public static bool Unlocked { get; private set; }
    public static bool Enabled { get; private set; }
    public static bool Invulnerable { get; private set; }
    public static bool Fly { get; private set; }
    public static bool FlyCollision { get; private set; } = true;
    public static bool ShowColliders { get; private set; }
    public static bool ShowCameraBounds { get; private set; }
    public static bool ShowPosition { get; private set; }
    static int versionClicks;

    public enum Option { Invulnerable, Fly, FlyCollision, ShowColliders, ShowCameraBounds, ShowPosition }

    public static readonly Option[] Options = {
        Option.Invulnerable, Option.Fly, Option.FlyCollision,
        Option.ShowColliders, Option.ShowCameraBounds, Option.ShowPosition
    };

    // Editors and preview builds start unlocked; release builds need --dev or the hidden version clicks.
    public static void StartSession(bool unlocked)
    {
        Unlocked = unlocked;
        Enabled = false;
        versionClicks = 0;
        ResetOptions();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticState() => StartSession(false);

    static void ResetOptions()
    {
        Invulnerable = Fly = ShowColliders = ShowCameraBounds = ShowPosition = false;
        FlyCollision = true;
    }

    // Returns true for the click that unlocks the hidden setting.
    public static bool RegisterVersionClick()
    {
        if (Unlocked) return false;
        versionClicks++;
        if (versionClicks < UnlockClicks) return false;
        Unlocked = true;
        return true;
    }

    // The mode is switched freely outside runs. During a run it can only be turned on,
    // which makes that run a developer run; it can never be turned off mid-run.
    public static bool TrySetEnabled(bool value, bool runActive)
    {
        if ((runActive && !value) || (value && !Unlocked)) return false;
        Enabled = value;
        if (!value) ResetOptions();
        return true;
    }

    // Turning the mode off as part of starting a run is the start warning's choice, made before the run exists.
    public static void DisableBeforeStart() => TrySetEnabled(false, false);

    public static bool Get(Option option)
    {
        switch (option)
        {
            case Option.Invulnerable: return Invulnerable;
            case Option.Fly: return Fly;
            case Option.FlyCollision: return FlyCollision;
            case Option.ShowColliders: return ShowColliders;
            case Option.ShowCameraBounds: return ShowCameraBounds;
            default: return ShowPosition;
        }
    }

    // Options can change during a run, but only while the mode itself is on.
    public static bool Toggle(Option option)
    {
        if (!Enabled) return false;
        bool value = !Get(option);
        switch (option)
        {
            case Option.Invulnerable: Invulnerable = value; break;
            case Option.Fly: Fly = value; break;
            case Option.FlyCollision: FlyCollision = value; break;
            case Option.ShowColliders: ShowColliders = value; break;
            case Option.ShowCameraBounds: ShowCameraBounds = value; break;
            default: ShowPosition = value; break;
        }
        return true;
    }

    public static string Label(Option option)
    {
        switch (option)
        {
            case Option.Invulnerable: return "Invulnerable";
            case Option.Fly: return "Fly";
            case Option.FlyCollision: return "Fly collision";
            case Option.ShowColliders: return "Show colliders";
            case Option.ShowCameraBounds: return "Show camera bounds";
            default: return "Show position and FPS";
        }
    }

    public static string Explanation(Option option)
    {
        switch (option)
        {
            case Option.Invulnerable: return "Water no longer resets Mika, no shark appears and combat hazards deal no damage. Mika can walk on the water surface.";
            case Option.Fly: return "No gravity. Move with the arrow keys, WASD or the left stick. Hold Shift to fly faster.";
            case Option.FlyCollision: return "While flying, Mika still collides with platforms and walls. Turn off to fly through them.";
            case Option.ShowColliders: return "Outlines solid platforms, moving supports, checkpoint zones, the water surface and Mika's own collider.";
            case Option.ShowCameraBounds: return "Shows the camera's left and right limits, the vertical dead zone and the fixed-height section.";
            default: return "Shows Mika's position in level coordinates and the current frame rate.";
        }
    }

    public static string Shortcut(Option option)
    {
        switch (option)
        {
            case Option.Invulnerable: return "F2";
            case Option.Fly: return "F3";
            case Option.FlyCollision: return "F4";
            case Option.ShowColliders: return "F5";
            case Option.ShowCameraBounds: return "F6";
            default: return "F7";
        }
    }

    // Badge text, for example "DEV · invulnerable · fly". Default options are not listed.
    public static string Summary()
    {
        var parts = new List<string> { "DEV" };
        if (Invulnerable) parts.Add("invulnerable");
        if (Fly) parts.Add(FlyCollision ? "fly" : "fly without collision");
        if (ShowColliders) parts.Add("colliders");
        if (ShowCameraBounds) parts.Add("camera");
        if (ShowPosition) parts.Add("position");
        return string.Join(" · ", parts);
    }
}
