internal sealed class StartupTiming
{
    public const double MinimumSeconds = 2.5, FinishSeconds = 0.65, FinishHoldSeconds = 0.12, FadeSeconds = 0.25;
    double nextPrompt = 30;
    double? fadeStart;
    double? finishStart;
    public bool Finishing => finishStart.HasValue;
    public double FinishProgress(double elapsed) => finishStart.HasValue
        ? Math.Clamp((elapsed - finishStart.Value) / FinishSeconds, 0, 1) : 0;
    public bool Fading => fadeStart.HasValue;
    public bool ShowActions(double elapsed) => !Fading && elapsed >= nextPrompt;
    public void KeepWaiting(double elapsed) => nextPrompt = elapsed + 30;
    public double Opacity(double elapsed, bool ready)
    {
        if (ready && elapsed >= MinimumSeconds) finishStart ??= elapsed;
        if (finishStart.HasValue && elapsed >= finishStart.Value + FinishSeconds + FinishHoldSeconds)
            fadeStart ??= elapsed;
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
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i].ToLowerInvariant())
            {
                case "-screen-width":
                case "-screen-height":
                case "-screen-fullscreen":
                case "-monitor":
                case "-window-mode":
                case "-logfile":
                    if (++i >= args.Length || args[i].StartsWith('-')) return false;
                    break;
                case "-force-d3d11": case "-force-vulkan": case "-popupwindow": break;
                default: return false;
            }
        }
        return true;
    }
}
