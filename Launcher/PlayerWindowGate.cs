using System.Diagnostics;
using System.Runtime.InteropServices;

// Windows starts Unity as a clipped child, then promotes its ready surface to
// a desktop window. The loading window owns the taskbar button until handoff.
internal sealed class PlayerWindowGate(Process player) : IDisposable
{
    nint window, backgroundWindow;
    X11PlayerWindow? x11;
    bool revealed;
    nint originalOwner;
    int originalExtendedStyle;
    bool temporaryOwnership;
    bool embedded;
    nint loadingWindow;
    public bool Covered => window != 0;
    public void Align(SplashWindow splash)
    {
        if (window == 0 || embedded) return;
        if (OperatingSystem.IsWindows()) AlignToLoadingWindow();
        else x11?.Align(window, splash);
    }
    // A window manager may activate the newly mapped player even after the
    // user has switched away. Remember their foreground selection while loading.
    public void PreserveFocus(SplashWindow splash)
    {
        nint foreground = OperatingSystem.IsWindows() ? GetForegroundWindow() : x11!.Foreground();
        if (foreground == 0 || splash.NativeHandle == 0) return;
        if (foreground == splash.NativeHandle) backgroundWindow = 0;
        else if (foreground != window) backgroundWindow = foreground;
        else if (backgroundWindow != 0) Activate(backgroundWindow);
        else splash.Raise();
    }

    public void Cover(SplashWindow splash)
    {
        if (window != 0) return;
        if (OperatingSystem.IsWindows()) {
            loadingWindow = splash.NativeHandle;
            WindowCallback find = (handle, _) => {
                GetWindowThreadProcessId(handle, out int pid);
                if (pid != player.Id) return true;
                var className = new System.Text.StringBuilder(64);
                GetClassName(handle, className, className.Capacity);
                if (className.ToString() != "UnityWndClass") return true;
                nint region = CreateRectRgn(0, 0, 0, 0);
                if (region == 0) return true;
                if (SetWindowRgn(handle, region, false) == 0) { DeleteObject(region); return true; }
                window = handle; // The system now owns the region.
                embedded = (GetWindowLong(handle, -16) & 0x40000000) != 0;
                originalOwner = embedded ? 0 : GetWindowLongPtr(handle, -8 /* GWLP_HWNDPARENT */);
                originalExtendedStyle = GetWindowLong(handle, -20);
                // A clipped window is still eligible for a taskbar button.
                // Keep Unity owned by the loading window until the fade finishes.
                if (!embedded) SetWindowLongPtr(handle, -8, splash.NativeHandle);
                SetWindowLongPtr(handle, -20, (nint)((originalExtendedStyle & ~0x40000) | 0x80));
                temporaryOwnership = true;
                // STARTUPINFO starts the player hidden. Map it only after clipping
                // so Unity can render without exposing its initializing window.
                ShowWindow(handle, 4 /* SW_SHOWNOACTIVATE */);
                return false;
            };
            EnumWindows(find, 0);
            if (window == 0) EnumChildWindows(splash.NativeHandle, find, 0);
        } else {
            x11 ??= new X11PlayerWindow();
            window = x11.Cover(player.Id);
        }
    }

    public void Reveal()
    {
        if (revealed) return;
        if (OperatingSystem.IsWindows()) {
            if (window != 0) {
                if (embedded) {
                    SetParent(window, 0);
                    int style = GetWindowLong(window, -16) & ~0x40000000;
                    style = StartupDisplay.Read().Fullscreen ? style | unchecked((int)0x80000000) : style | 0x00cf0000;
                    SetWindowLongPtr(window, -16, (nint)style);
                    SetWindowLongPtr(window, -8, loadingWindow);
                    // Reapply outer bounds after changing from child to desktop decorations.
                    AlignToLoadingWindow();
                }
                SetWindowRgn(window, 0, true);
                ShowWindow(window, 4 /* SW_SHOWNOACTIVATE */);
            }
        } else if (window != 0) x11?.Reveal(window);
        revealed = true;
    }

    public void Focus()
    {
        if (window != 0 && backgroundWindow == 0) Activate(window);
    }

    void AlignToLoadingWindow()
    {
        if (!GetClientRect(loadingWindow, out var rect)) return;
        var point = new Point();
        if (!ClientToScreen(loadingWindow, ref point)) return;
        rect.Left = point.X;
        rect.Top = point.Y;
        rect.Right += point.X;
        rect.Bottom += point.Y;
        if (!AdjustWindowRectEx(ref rect, GetWindowLong(window, -16), false, GetWindowLong(window, -20))) return;
        if (GetWindowRect(window, out var current) && current.Left == rect.Left && current.Top == rect.Top &&
            current.Right == rect.Right && current.Bottom == rect.Bottom) return;
        SetWindowPos(window, 0, rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top, 0x0034);
    }

    void Activate(nint target)
    {
        if (OperatingSystem.IsWindows()) SetForegroundWindow(target);
        else x11?.Focus(target);
    }

    public void Dispose()
    {
        try {
            Reveal();
            CompleteOwnership();
        } finally { x11?.Dispose(); }
    }
    public void CompleteOwnership()
    {
        if (!temporaryOwnership) return;
        temporaryOwnership = false;
        if (!IsWindow(window)) return;
        SetWindowLongPtr(window, -8, originalOwner);
        SetWindowLongPtr(window, -20, (nint)originalExtendedStyle);
        SetWindowPos(window, 0, 0, 0, 0, 0, 0x0037 /* FRAMECHANGED | NOMOVE | NOSIZE | NOZORDER | NOACTIVATE */);
        ShowWindow(window, 4 /* SW_SHOWNOACTIVATE */);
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
    [DllImport("user32.dll")] static extern bool EnumChildWindows(nint parent, WindowCallback callback, nint context);
    [DllImport("user32.dll")] static extern nint SetParent(nint window, nint parent);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(nint window, out int pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(nint window, System.Text.StringBuilder buffer, int size);
    [DllImport("gdi32.dll")] static extern nint CreateRectRgn(int left, int top, int right, int bottom);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(nint region);
    [DllImport("user32.dll")] static extern int SetWindowRgn(nint window, nint region, bool redraw);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32.dll")] static extern bool ShowWindow(nint hwnd, int command);
    [DllImport("user32.dll")] static extern bool IsWindow(nint hwnd);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern nint GetWindowLongPtr(nint window, int index);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern nint SetWindowLongPtr(nint window, int index, nint value);
    [DllImport("user32.dll")] static extern nint GetForegroundWindow();
}
