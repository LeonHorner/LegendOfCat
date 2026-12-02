using System.IO.Compression;
using System.Runtime.InteropServices;
using static SDL2.SDL;

internal enum SplashAction { None, Wait, Show, Cancel }
internal enum StartupStage { Opening, Player, Runtime, Menu }

internal sealed class SplashWindow : IDisposable
{
    const int Width = 480, Height = 256;
    IntPtr window, renderer, artwork;
    double runnerX = 53, stageStart, stageOrigin = 53;
    StartupStage displayedStage;
    public bool HasFocus => SDL_GetKeyboardFocus() == window;
    public nint NativeHandle { get; private set; }
    public void Raise() => SDL_RaiseWindow(window);

    public static SplashWindow Open()
    {
        var splash = new SplashWindow();
        try {
            SDL_SetMainReady();
            if (OperatingSystem.IsLinux()) SDL_SetHint("SDL_VIDEODRIVER", "x11");
            Check(SDL_Init(SDL_INIT_VIDEO));
            splash.window = Required(SDL_CreateWindow("Legend of Cat", SDL_WINDOWPOS_CENTERED,
                SDL_WINDOWPOS_CENTERED, Width, Height, SDL_WindowFlags.SDL_WINDOW_HIDDEN | SDL_WindowFlags.SDL_WINDOW_BORDERLESS));
            var wm = new SDL_SysWMinfo();
            SDL_VERSION(out wm.version);
            if (SDL_GetWindowWMInfo(splash.window, ref wm) == SDL_bool.SDL_TRUE)
                splash.NativeHandle = OperatingSystem.IsWindows() ? wm.info.win.window : wm.info.x11.window;
            splash.renderer = Required(SDL_CreateRenderer(splash.window, -1, SDL_RendererFlags.SDL_RENDERER_SOFTWARE));
            using var packed = typeof(SplashWindow).Assembly.GetManifestResourceStream("StartupArtwork")
                ?? throw new IOException("Missing embedded startup artwork.");
            using var gzip = new GZipStream(packed, CompressionMode.Decompress);
            var data = new byte[Width * 576 * 4];
            gzip.ReadExactly(data);
            var pinned = GCHandle.Alloc(data, GCHandleType.Pinned);
            try {
                var surface = Required(SDL_CreateRGBSurfaceFrom(pinned.AddrOfPinnedObject(), Width, 576, 32,
                    Width * 4, 0x00ff0000, 0x0000ff00, 0x000000ff, 0xff000000));
                try { splash.artwork = Required(SDL_CreateTextureFromSurface(splash.renderer, surface)); }
                finally { SDL_FreeSurface(surface); }
            } finally { pinned.Free(); }
            splash.Draw(0, 1, false);
            SDL_ShowWindow(splash.window);
            splash.Draw(0, 1, false);
            return splash;
        } catch { splash.Dispose(); throw; }
    }

    public SplashAction Poll(bool actions)
    {
        while (SDL_PollEvent(out var e) == 1) {
            if (e.type == SDL_EventType.SDL_QUIT || (e.type == SDL_EventType.SDL_WINDOWEVENT &&
                e.window.windowEvent == SDL_WindowEventID.SDL_WINDOWEVENT_CLOSE)) return SplashAction.Cancel;
            if (e.type == SDL_EventType.SDL_KEYDOWN) {
                if (e.key.keysym.sym == SDL_Keycode.SDLK_ESCAPE) return SplashAction.Cancel;
                if (actions && e.key.keysym.sym == SDL_Keycode.SDLK_w) return SplashAction.Wait;
                if (actions && e.key.keysym.sym == SDL_Keycode.SDLK_s) return SplashAction.Show;
            }
            if (e.type == SDL_EventType.SDL_MOUSEBUTTONUP && e.button.button == SDL_BUTTON_LEFT) {
                if (actions && e.button.y is >= 149 and < 188 && e.button.x is >= 60 and < 420) {
                    if (e.button.x < 180) return SplashAction.Wait;
                    if (e.button.x < 310) return SplashAction.Show;
                    return SplashAction.Cancel;
                }
            }
        }
        return SplashAction.None;
    }

    public void Draw(double elapsed, double opacity, bool actions, StartupStage stage = StartupStage.Opening)
    {
        var frame = new SDL_Rect { w = Width, h = Height };
        Check(SDL_RenderCopy(renderer, artwork, ref frame, ref frame));
        if (stage != displayedStage) {
            displayedStage = stage;
            stageOrigin = runnerX;
            stageStart = elapsed;
        }
        int milestone = stage switch { StartupStage.Player => 151, StartupStage.Runtime => 303, StartupStage.Menu => 427, _ => 53 };
        double t = Math.Clamp((elapsed - stageStart) / (stage == StartupStage.Menu ? 0.23 : 0.8), 0, 1);
        runnerX = stageOrigin + (milestone - stageOrigin) * t * t * (3 - 2 * t);
        int x = (int)Math.Round(runnerX);
        Blit(25, 313, x - 25, 7, 25, 208);
        Blit(((int)(elapsed * 9) % 4) * 72, 256, 72, 56, x - 36, 207 - 46);
        Blit(0, 322 + (int)stage * 19, 430, 19, 22, 228);
        if (actions) Blit(0, 400, 360, 136, 60, 60);
        if (opacity < 1) SDL_SetWindowOpacity(window, (float)opacity);
        SDL_RenderPresent(renderer);
    }

    void Blit(int sourceX, int sourceY, int width, int height, int x, int y)
    {
        var source = new SDL_Rect { x = sourceX, y = sourceY, w = width, h = height };
        var target = new SDL_Rect { x = x, y = y, w = width, h = height };
        Check(SDL_RenderCopy(renderer, artwork, ref source, ref target));
    }

    public void Error(string message) => SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags.SDL_MESSAGEBOX_ERROR,
        "Legend of Cat", message, window);
    static IntPtr Required(IntPtr value) => value != IntPtr.Zero ? value : throw new IOException(SDL_GetError());
    static void Check(int result) { if (result < 0) throw new IOException(SDL_GetError()); }
    public void Dispose()
    {
        if (artwork != IntPtr.Zero) SDL_DestroyTexture(artwork);
        if (renderer != IntPtr.Zero) SDL_DestroyRenderer(renderer);
        if (window != IntPtr.Zero) SDL_DestroyWindow(window);
        artwork = renderer = window = IntPtr.Zero;
        SDL_Quit();
    }
}
