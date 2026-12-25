using System.Text.Json;

internal sealed record StartupDisplay(int Width, int Height, bool Fullscreen)
{
    public static StartupDisplay Read()
    {
        var fallback = new StartupDisplay(1280, 720, false);
        string directory = OperatingSystem.IsWindows()
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "LocalLow", "LeonHorner", "LegendOfCat")
            : Path.Combine(Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") ??
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config"),
                "unity3d", "LeonHorner", "LegendOfCat");
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "display-settings.json")));
            var data = json.RootElement;
            if (!data.TryGetProperty("schemaVersion", out var schema) || !schema.TryGetInt32(out int version) || version != 0)
                return fallback;
            int width = data.GetProperty("width").GetInt32(), height = data.GetProperty("height").GetInt32();
            return width is >= 320 and <= 16384 && height is >= 180 and <= 16384
                ? new StartupDisplay(width, height, data.GetProperty("fullscreen").GetBoolean()) : fallback;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or KeyNotFoundException or FormatException)
        {
            return fallback;
        }
    }
}
