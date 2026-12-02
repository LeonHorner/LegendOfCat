using System.IO.Compression;
using System.Runtime.InteropServices;
using static SDL2.SDL;

internal enum SplashAction { None, Wait, Show, Cancel }
internal enum StartupStage { Opening, Player, Runtime, Menu }

internal sealed class SplashWindow : IDisposable
{
    const int Width = 480, Height = 256;
    IntPtr window, renderer, artwork, landscape;
    double runnerX = 53, stageStart, stageOrigin = 53;
    StartupStage displayedStage;
    int drawOffsetX, drawOffsetY;
    public bool HasFocus => SDL_GetKeyboardFocus() == window;
    public nint NativeHandle { get; private set; }
    public void Raise() => SDL_RaiseWindow(window);
    public void RetireTaskbarButton()
    {
        if (!OperatingSystem.IsWindows()) return;
        var style = GetWindowLongPtr(NativeHandle, -20);
        SetWindowLongPtr(NativeHandle, -20, (style & ~0x40000) | 0x80);
        // The splash has finished fading. Remove it before promoting the player.
        SDL_HideWindow(window);
    }
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern nint GetWindowLongPtr(nint window, int index);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern nint SetWindowLongPtr(nint window, int index, nint value);

    public static SplashWindow Open()
    {
        var splash = new SplashWindow();
        try {
            SDL_SetMainReady();
            if (OperatingSystem.IsWindows()) SDL_SetHint("SDL_WINDOWS_DPI_AWARENESS", "permonitorv2");
            if (OperatingSystem.IsLinux()) SDL_SetHint("SDL_VIDEODRIVER", "x11");
            Check(SDL_Init(SDL_INIT_VIDEO));
            var display = StartupDisplay.Read();
            splash.window = Required(SDL_CreateWindow("Legend of Cat", SDL_WINDOWPOS_CENTERED,
                SDL_WINDOWPOS_CENTERED, display.Width, display.Height, SDL_WindowFlags.SDL_WINDOW_HIDDEN));
            if (display.Fullscreen) Check(SDL_SetWindowFullscreen(splash.window, (uint)SDL_WindowFlags.SDL_WINDOW_FULLSCREEN_DESKTOP));
            var wm = new SDL_SysWMinfo();
            SDL_VERSION(out wm.version);
            if (SDL_GetWindowWMInfo(splash.window, ref wm) == SDL_bool.SDL_TRUE)
                splash.NativeHandle = OperatingSystem.IsWindows() ? wm.info.win.window : wm.info.x11.window;
            splash.renderer = Required(SDL_CreateRenderer(splash.window, -1, SDL_RendererFlags.SDL_RENDERER_SOFTWARE));
            SDL_SetHint("SDL_RENDER_SCALE_QUALITY", "linear");
            splash.artwork = splash.LoadTexture("StartupArtwork", Width, 832);
            splash.landscape = splash.LoadTexture("StartupLandscape", 1536, 1024);
            splash.Draw(0, 1, false);
            SDL_ShowWindow(splash.window);
            splash.Draw(0, 1, false);
            return splash;
        } catch { splash.Dispose(); throw; }
    }

    IntPtr LoadTexture(string name, int width, int height)
    {
        using var packed = typeof(SplashWindow).Assembly.GetManifestResourceStream(name)
            ?? throw new IOException("Missing embedded startup artwork.");
        using var gzip = new GZipStream(packed, CompressionMode.Decompress);
        var data = new byte[width * height * 4];
        gzip.ReadExactly(data);
        var pinned = GCHandle.Alloc(data, GCHandleType.Pinned);
        try {
            var surface = Required(SDL_CreateRGBSurfaceFrom(pinned.AddrOfPinnedObject(), width, height, 32,
                width * 4, 0x00ff0000, 0x0000ff00, 0x000000ff, 0xff000000));
            try { return Required(SDL_CreateTextureFromSurface(renderer, surface)); }
            finally { SDL_FreeSurface(surface); }
        } finally { pinned.Free(); }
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
                SDL_GetWindowSize(window, out int width, out int height);
                int localX = e.button.x - (width - Width) / 2;
                int localY = e.button.y - Math.Max(0, height - Height - 32);
                if (actions && localY is >= 149 and < 188 && localX is >= 60 and < 420) {
                    if (localX < 180) return SplashAction.Wait;
                    if (localX < 310) return SplashAction.Show;
                    return SplashAction.Cancel;
                }
            }
        }
        return SplashAction.None;
    }

    public void Align(int x, int y, int width, int height, bool fullscreen)
    {
        SDL_GetWindowSize(window, out int oldWidth, out int oldHeight);
        SDL_GetWindowPosition(window, out int oldX, out int oldY);
        if (width <= 0 || height <= 0) return;
        SDL_SetWindowBordered(window, fullscreen ? SDL_bool.SDL_FALSE : SDL_bool.SDL_TRUE);
        SDL_GetWindowBordersSize(window, out int top, out int left, out _, out _);
        x -= left;
        y -= top;
        if (oldWidth != width || oldHeight != height) SDL_SetWindowSize(window, width, height);
        if (oldX != x || oldY != y) SDL_SetWindowPosition(window, x, y);
        if ((oldWidth != width || oldHeight != height || oldX != x || oldY != y) &&
            Environment.GetEnvironmentVariable("LEGENDOFCAT_STARTUP_TRACE") == "1")
            StartupLaunch.Log($"Loading surface aligned from {oldX},{oldY} {oldWidth}x{oldHeight} to {x},{y} {width}x{height}");
    }

    public void Draw(double elapsed, double opacity, bool actions, StartupStage stage = StartupStage.Opening,
        double finishProgress = 0)
    {
        SDL_GetWindowSize(window, out int width, out int height);
        var fullViewport = new SDL_Rect { w = width, h = height };
        SDL_RenderSetViewport(renderer, ref fullViewport);
        drawOffsetX = drawOffsetY = 0;
        var background = new SDL_Rect { w = width, h = height };
        // Crop the original-resolution painting to fill the surface without distortion.
        double scale = Math.Max(width / 1536.0, height / 1024.0);
        var scenery = new SDL_Rect { w = (int)(width / scale), h = (int)(height / scale) };
        scenery.x = (1536 - scenery.w) / 2;
        scenery.y = (1024 - scenery.h) / 2;
        Check(SDL_RenderCopy(renderer, landscape, ref scenery, ref background));
        SDL_SetRenderDrawBlendMode(renderer, SDL_BlendMode.SDL_BLENDMODE_BLEND);
        SDL_SetRenderDrawColor(renderer, 12, 32, 34, 120);
        SDL_RenderFillRect(renderer, ref background);
        Blit(18, 70, 230, 60, (width - 230) / 2, Math.Max(16, height / 4));
        drawOffsetX = (width - Width) / 2;
        drawOffsetY = Math.Max(0, height - Height - 32);
        // The landscape fills the game surface; retain crisp UI at its authored size.
        Blit(0, 200, 480, 24, 0, 200);
        if (elapsed < 0.55) stage = StartupStage.Opening;
        if (stage != displayedStage) {
            displayedStage = stage;
            stageOrigin = runnerX;
            stageStart = elapsed;
        }
        int milestone = stage switch { StartupStage.Player => 151, StartupStage.Runtime => 303, StartupStage.Menu => 427, _ => 53 };
        double t = stage == StartupStage.Menu ? finishProgress : Math.Clamp((elapsed - stageStart) / 0.8, 0, 1);
        runnerX = stageOrigin + (milestone - stageOrigin) * t * t * (3 - 2 * t);
        int x = (int)Math.Round(runnerX);
        Blit(25, 313, x - 25, 7, 25, 208);
        Blit(((int)(elapsed * 9) % 4) * 72, 256, 72, 56, x - 36, 207 - 46);
        Blit(0, 322 + (int)stage * 19, 430, 19, 22, 228);
        if (actions) Blit(0, 400, 360, 136, 60, 60);
        if (opacity < 1) SDL_SetWindowOpacity(window, (float)opacity);
        SDL_RenderSetViewport(renderer, ref fullViewport);
        SDL_RenderPresent(renderer);
    }

    void Blit(int sourceX, int sourceY, int width, int height, int x, int y)
    {
        var source = new SDL_Rect { x = sourceX, y = sourceY, w = width, h = height };
        var target = new SDL_Rect { x = x + drawOffsetX, y = y + drawOffsetY, w = width, h = height };
        Check(SDL_RenderCopy(renderer, artwork, ref source, ref target));
    }

    public void Error(string message) => SDL_ShowSimpleMessageBox(SDL_MessageBoxFlags.SDL_MESSAGEBOX_ERROR,
        "Legend of Cat", message, window);
    static IntPtr Required(IntPtr value) => value != IntPtr.Zero ? value : throw new IOException(SDL_GetError());
    static void Check(int result) { if (result < 0) throw new IOException(SDL_GetError()); }
    public void Dispose()
    {
        if (artwork != IntPtr.Zero) SDL_DestroyTexture(artwork);
        if (landscape != IntPtr.Zero) SDL_DestroyTexture(landscape);
        if (renderer != IntPtr.Zero) SDL_DestroyRenderer(renderer);
        if (window != IntPtr.Zero) SDL_DestroyWindow(window);
        artwork = landscape = renderer = window = IntPtr.Zero;
        SDL_Quit();
    }
}
