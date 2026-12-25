using System.Diagnostics;
using System.Runtime.InteropServices;

// Temporarily clip the Unity window to an empty region without minimizing or
// embedding it. Unity can keep its normal swap chain and repaint the menu.
internal sealed class PlayerWindowGate(Process player) : IDisposable
{
    nint window, backgroundWindow;
    X11PlayerWindow? x11;
    bool revealed;
    public bool Covered => window != 0;
    public void Align(SplashWindow splash)
    {
        if (window == 0) return;
        if (OperatingSystem.IsWindows())
        {
            if (!GetClientRect(splash.NativeHandle, out var rect) || rect.Right <= 0 || rect.Bottom <= 0) return;
            var origin = new Point();
            if (!ClientToScreen(splash.NativeHandle, ref origin)) return;
            var target = new Rect { Left = origin.X, Top = origin.Y, Right = origin.X + rect.Right, Bottom = origin.Y + rect.Bottom };
            if (!AdjustWindowRectEx(ref target, GetWindowLong(window, -16), false, GetWindowLong(window, -20))) return;
            if (GetWindowRect(window, out var current) && current.Left == target.Left && current.Top == target.Top &&
                current.Right == target.Right && current.Bottom == target.Bottom) return;
            // Keep the visible loading window stationary. Prepare Unity underneath it.
            SetWindowPos(window, 0, target.Left, target.Top, target.Right - target.Left,
                target.Bottom - target.Top, 0x0014 /* NOZORDER | NOACTIVATE */);
        }
        else x11?.Align(window, splash);
    }
    // A window manager may activate the newly mapped player even after the
    // user has switched away. Remember their foreground selection while loading.
    public void PreserveFocus(SplashWindow splash)
    {
        nint foreground = OperatingSystem.IsWindows() ? GetForegroundWindow() : x11!.Foreground();
        if (foreground == 0 || splash.NativeHandle == 0) return;
        if (foreground == splash.NativeHandle) backgroundWindow = 0;
        else if (foreground != window)
        {
            backgroundWindow = foreground;
            splash.KeepAbovePlayer(false);
        }
        else if (backgroundWindow != 0) Activate(backgroundWindow);
        else splash.Raise();
        if (backgroundWindow == 0) splash.KeepAbovePlayer(true);
    }

    public void Cover()
    {
        if (window != 0) return;
        if (OperatingSystem.IsWindows())
        {
            EnumWindows((handle, _) =>
            {
                GetWindowThreadProcessId(handle, out int pid);
                if (pid != player.Id) return true;
                var className = new System.Text.StringBuilder(64);
                GetClassName(handle, className, className.Capacity);
                if (className.ToString() != "UnityWndClass") return true;
                nint region = CreateRectRgn(0, 0, 0, 0);
                if (region == 0) return true;
                if (SetWindowRgn(handle, region, false) == 0) { DeleteObject(region); return true; }
                window = handle; // The system now owns the region.
                int enabled = 1;
                DwmSetWindowAttribute(handle, 3 /* DWMWA_TRANSITIONS_FORCEDISABLED */, ref enabled, sizeof(int));
                DwmSetWindowAttribute(handle, 13 /* DWMWA_CLOAK */, ref enabled, sizeof(int));
                // STARTUPINFO starts the player hidden. Map it only after clipping
                // so Unity can render without exposing its initializing window.
                ShowWindow(handle, 4 /* SW_SHOWNOACTIVATE */);
                return false;
            }, 0);
        }
        else
        {
            x11 ??= new X11PlayerWindow();
            window = x11.Cover(player.Id);
        }
    }

    public void Reveal()
    {
        if (revealed) return;
        if (OperatingSystem.IsWindows())
        {
            if (window != 0)
            {
                SetWindowRgn(window, 0, true);
                int disabled = 0;
                DwmSetWindowAttribute(window, 13 /* DWMWA_CLOAK */, ref disabled, sizeof(int));
                ShowWindow(window, 4 /* SW_SHOWNOACTIVATE */);
            }
        }
        else if (window != 0) x11?.Reveal(window);
        revealed = true;
    }

    public void Focus()
    {
        if (window != 0 && backgroundWindow == 0) Activate(window);
    }

    void Activate(nint target)
    {
        if (OperatingSystem.IsWindows()) SetForegroundWindow(target);
        else x11?.Focus(target);
    }

    public void Dispose()
    {
        try
        {
            Reveal();
            if (OperatingSystem.IsWindows() && window != 0)
            {
                int disabled = 0;
                DwmSetWindowAttribute(window, 3 /* DWMWA_TRANSITIONS_FORCEDISABLED */, ref disabled, sizeof(int));
            }
        }
        finally { x11?.Dispose(); }
    }
    delegate bool WindowCallback(nint window, nint context);
    [StructLayout(LayoutKind.Sequential)] struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct Point { public int X, Y; }
    [DllImport("user32.dll")] static extern bool GetClientRect(nint window, out Rect rect);
    [DllImport("user32.dll")] static extern bool GetWindowRect(nint window, out Rect rect);
    [DllImport("user32.dll")] static extern bool ClientToScreen(nint window, ref Point point);
    [DllImport("user32.dll")] static extern bool AdjustWindowRectEx(ref Rect rect, int style, bool menu, int extendedStyle);
    [DllImport("user32.dll")] static extern bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] static extern int GetWindowLong(nint window, int index);
    [DllImport("user32.dll")] static extern bool EnumWindows(WindowCallback callback, nint context);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(nint window, out int pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(nint window, System.Text.StringBuilder buffer, int size);
    [DllImport("gdi32.dll")] static extern nint CreateRectRgn(int left, int top, int right, int bottom);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(nint region);
    [DllImport("user32.dll")] static extern int SetWindowRgn(nint window, nint region, bool redraw);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32.dll")] static extern bool ShowWindow(nint hwnd, int command);
    [DllImport("user32.dll")] static extern nint GetForegroundWindow();
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
