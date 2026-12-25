using System.Diagnostics;

internal static class StartupSession
{
    public static void Cancel(Process player)
    {
        try { if (!player.HasExited) player.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) when (player.HasExited) { }
        player.WaitForExit();
    }

    public static void Clean(DirectoryInfo? directory)
    {
        if (directory == null) return;
        try
        {
            foreach (var name in new[] { "runtime.tmp", "runtime.ready", "menu.tmp", "menu.ready" })
                File.Delete(Path.Combine(directory.FullName, name));
            directory.Delete();
        }
        catch (IOException e) { Console.Error.WriteLine("Startup cleanup: " + e.Message); }
        catch (UnauthorizedAccessException e) { Console.Error.WriteLine("Startup cleanup: " + e.Message); }
    }
}
