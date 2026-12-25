using System.Diagnostics;

internal static class StartupLaunch
{
    const string DirectoryVariable = "LEGENDOFCAT_STARTUP_DIRECTORY";
    static string LogPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
        Environment.SpecialFolderOption.Create), "LeonHorner", "LegendOfCat", "startup.log");

    public static int Run(ProcessStartInfo start, bool interactive)
    {
        SplashWindow? splash = null;
        DirectoryInfo? directory = null;
        Process? player = null;
        start.Environment.Remove(DirectoryVariable);
        try
        {
            if (interactive)
            {
                try
                {
                    directory = Directory.CreateTempSubdirectory("LegendOfCat-");
                    splash = SplashWindow.Open();
                    start.Environment[DirectoryVariable] = directory.FullName;
                    if (OperatingSystem.IsWindows())
                    {
                        start.WindowStyle = ProcessWindowStyle.Hidden;
                    }
                }
                catch (Exception e) { Log("Starting without splash: " + e.Message); }
            }
            var time = Stopwatch.StartNew();
            if (splash != null) Trace("Splash visible");
            player = Process.Start(start) ?? throw new IOException("Could not start " + start.FileName);
            if (splash != null)
            {
                var timing = new StartupTiming();
                var signal = Path.Combine(directory!.FullName, "menu.ready");
                var runtimeSignal = Path.Combine(directory.FullName, "runtime.ready");
                bool runtimeReady = false, menuReady = false;
                using var gate = new PlayerWindowGate(player);
                bool showGame = false;
                try
                {
                    while (!player.HasExited)
                    {
                        double elapsed = time.Elapsed.TotalSeconds;
                        bool actions = timing.ShowActions(elapsed);
                        var action = splash.Poll(actions);
                        if (action == SplashAction.Cancel)
                        {
                            StartupSession.Cancel(player);
                            return 0;
                        }
                        if (action == SplashAction.Wait) timing.KeepWaiting(elapsed);
                        if (action == SplashAction.Show) showGame = true;
                        bool wasFading = timing.Fading;
                        runtimeReady = runtimeReady || File.Exists(runtimeSignal);
                        menuReady = menuReady || File.Exists(signal);
                        double opacity = timing.Opacity(elapsed, showGame || menuReady);
                        if (!timing.Fading)
                        {
                            gate.Cover();
                            if (menuReady) gate.Align(splash);
                            gate.PreserveFocus(splash);
                        }
                        else if (!wasFading)
                        {
                            Trace($"Handoff after {elapsed:F3}s (menu ready: {menuReady}, window covered: {gate.Covered})");
                            gate.Reveal();
                        }
                        if (opacity <= 0)
                        {
                            if (splash.HasFocus) gate.Focus();
                            break;
                        }
                        splash.Draw(elapsed, opacity, timing.ShowActions(elapsed),
                            timing.Finishing ? StartupStage.Menu : runtimeReady ? StartupStage.Runtime : StartupStage.Player,
                            timing.FinishProgress(elapsed));
                        Thread.Sleep(16);
                    }
                    if (player.HasExited && !timing.Fading)
                    {
                        Report("The game closed before its menu was ready. Check Player.log.", splash);
                        return player.ExitCode == 0 ? 1 : player.ExitCode;
                    }
                }
                catch (Exception e)
                {
                    Log("Continuing with the game window: " + e.Message);
                }
                splash.RetireTaskbarButton();
                splash.Dispose();
                Trace($"Splash closed after {time.Elapsed.TotalSeconds:F3}s");
                splash = null;
                StartupSession.Clean(directory);
                directory = null;
            }
            player.WaitForExit();
            return player.ExitCode;
        }
        catch (Exception e)
        {
            Report("Could not launch the game. Check the installed Game folder. " + e.Message, splash);
            return 1;
        }
        finally
        {
            player?.Dispose();
            splash?.Dispose();
            StartupSession.Clean(directory);
        }
    }

    static void Report(string message, SplashWindow? splash)
    {
        Log(message);
        splash?.Error(message + Environment.NewLine + LogPath);
    }

    internal static void Log(string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
            File.AppendAllText(LogPath, $"{DateTimeOffset.UtcNow:O} {message}{Environment.NewLine}");
        }
        catch (Exception) { Console.Error.WriteLine(message); }
    }

    static void Trace(string message)
    {
        if (Environment.GetEnvironmentVariable("LEGENDOFCAT_STARTUP_TRACE") == "1") Log(message);
    }
}
