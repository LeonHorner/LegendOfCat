using System.Diagnostics;
using System.Runtime.InteropServices;

// Temporarily clip the Unity window to an empty region without minimizing or
// embedding it. Unity can keep its normal swap chain and repaint the menu.
internal sealed class PlayerWindowGate(Process player) : IDisposable
{
    nint window;
    X11PlayerWindow? x11;
    bool revealed;
    public bool Covered => window != 0;
    public bool OwnsFocus => window != 0 && (OperatingSystem.IsWindows()
        ? GetForegroundWindow() == window : x11!.HasFocus(window));

    public void Cover()
    {
        if (window != 0) return;
        if (OperatingSystem.IsWindows()) {
            EnumWindows((handle, _) => {
                GetWindowThreadProcessId(handle, out int pid);
                if (pid != player.Id) return true;
                var className = new System.Text.StringBuilder(64);
                GetClassName(handle, className, className.Capacity);
                if (className.ToString() != "UnityWndClass") return true;
                nint region = CreateRectRgn(0, 0, 0, 0);
                if (region == 0) return true;
                if (SetWindowRgn(handle, region, false) == 0) { DeleteObject(region); return true; }
                window = handle; // The system now owns the region.
                return false;
            }, 0);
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
                SetWindowRgn(window, 0, true);
            }
        } else if (window != 0) x11?.Reveal(window);
        revealed = true;
    }

    public void Focus()
    {
        if (window == 0) return;
        if (OperatingSystem.IsWindows()) SetForegroundWindow(window);
        else x11?.Focus(window);
    }

    public void Dispose()
    {
        try { Reveal(); } finally { x11?.Dispose(); }
    }
    delegate bool WindowCallback(nint window, nint context);
    [DllImport("user32.dll")] static extern bool EnumWindows(WindowCallback callback, nint context);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(nint window, out int pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(nint window, System.Text.StringBuilder buffer, int size);
    [DllImport("gdi32.dll")] static extern nint CreateRectRgn(int left, int top, int right, int bottom);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(nint region);
    [DllImport("user32.dll")] static extern int SetWindowRgn(nint window, nint region, bool redraw);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32.dll")] static extern nint GetForegroundWindow();
}
