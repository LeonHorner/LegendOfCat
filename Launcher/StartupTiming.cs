internal sealed class StartupTiming
{
    public const double MinimumSeconds = 1.5, FadeSeconds = 0.25;
    double nextPrompt = 30;
    double? fadeStart;
    public bool Fading => fadeStart.HasValue;
    public bool ShowActions(double elapsed) => !Fading && elapsed >= nextPrompt;
    public void KeepWaiting(double elapsed) => nextPrompt = elapsed + 30;
    public double Opacity(double elapsed, bool ready)
    {
        if (ready && elapsed >= MinimumSeconds) fadeStart ??= elapsed;
        return fadeStart.HasValue ? Math.Clamp(1 - (elapsed - fadeStart.Value) / FadeSeconds, 0, 1) : 1;
    }

    public static bool Interactive(string[] args)
    {
        string? ci = Environment.GetEnvironmentVariable("CI");
        bool desktop = Environment.UserInteractive && (OperatingSystem.IsWindows() ||
            OperatingSystem.IsLinux() && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")));
        return IncludesSplash(args, desktop, ci == "1" || string.Equals(ci, "true", StringComparison.OrdinalIgnoreCase));
    }

    public static bool IncludesSplash(string[] args, bool desktop, bool ci)
    {
        if (!desktop || ci) return false;
        // Unrecognized tool modes opt out. Only ordinary player display overrides opt in.
        for (int i = 0; i < args.Length; i++) {
            switch (args[i].ToLowerInvariant()) {
                case "-screen-width": case "-screen-height": case "-screen-fullscreen":
                case "-monitor": case "-window-mode": case "-logfile":
                    if (++i >= args.Length || args[i].StartsWith('-')) return false;
                    break;
                case "-force-d3d11": case "-force-vulkan": case "-popupwindow": break;
                default: return false;
            }
        }
        return true;
    }
}
