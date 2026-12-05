using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// A deliberately small, bounded Markdown subset for compact release summaries.
// Full Markdown (including tables, images and code) remains available on GitHub.
public static class ReleaseHistory
{
    public struct Block
    {
        public string Text;
        public bool Heading;
        public Block(string text, bool heading) { Text = text; Heading = heading; }
    }
    public const int MaxReleases = 100;
    public const int MaxBlocks = 120;
    const int MaxCharacters = 32768;

    // Installed-version notes, written by BuildGame into <Player>_Data/StreamingAssets.
    public const string BundledFileName = "release-notes.json";
    // Last successful GitHub history, under Application.persistentDataPath.
    public const string CacheFileName = "release-history.json";
    public const int CacheSchemaVersion = 0;
    public const string ReleaseTagUrl = "https://github.com/LeonHorner/LegendOfCat/releases/tag/";
    const int MaxStoredNotes = 256 * 1024;
    static readonly System.Text.RegularExpressions.Regex StableVersion =
        new System.Text.RegularExpressions.Regex(@"^v?[0-9]+\.[0-9]+\.[0-9]+$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    // "v1.2.3" and "1.2.3" name the same release; previews and development builds have no stable version.
    public static string NormalizeVersion(string version)
    {
        version = (version ?? "").Trim();
        return StableVersion.IsMatch(version) ? (version[0] == 'v' ? version.Substring(1) : version) : null;
    }

    public static StarterScreen.Release ParseBundled(string json, string installedVersion)
    {
        string version = NormalizeVersion(installedVersion);
        if (version == null || version != (installedVersion ?? "").Trim())
            throw new InvalidDataException("This build has no published stable version.");
        var data = JObject.Parse(json, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
        var schema = data["schemaVersion"];
        if (schema == null || schema.Type != JTokenType.Integer || schema.Value<long>() != 0)
            throw new InvalidDataException("Unsupported bundled release-notes format.");
        string Field(string name) {
            var token = data[name];
            if (token == null || token.Type != JTokenType.String) throw new InvalidDataException(name + " must be a string.");
            return token.Value<string>();
        }
        string tag = "v" + version;
        if (Field("version") != version || Field("tag") != tag || Field("url") != ReleaseTagUrl + tag)
            throw new InvalidDataException("Bundled release notes belong to a different release.");
        string notes = Field("notes");
        if (notes.Trim().Length == 0 || notes.Length > MaxStoredNotes)
            throw new InvalidDataException("Bundled release notes are empty or too large.");
        return new StarterScreen.Release { version = tag, notes = notes, url = ReleaseTagUrl + tag };
    }

    // Missing, mismatched or invalid files mean "no bundled notes", never a fabricated entry.
    public static StarterScreen.Release LoadBundled(string path, string installedVersion)
    {
        try { return File.Exists(path) ? ParseBundled(File.ReadAllText(path), installedVersion) : null; }
        catch (Exception) { return null; }
    }

    static bool IsValid(StarterScreen.Release release) => release != null &&
        Version.TryParse(NormalizeVersion(release.version) ?? "", out _) &&
        UpdatePolicy.IsReleaseUrl(release.url) && release.notes != null && release.notes.Length <= MaxStoredNotes;

    // Valid stable releases only, one per version (the first occurrence wins), newest first, bounded.
    public static StarterScreen.Release[] Valid(IEnumerable<StarterScreen.Release> releases)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        return (releases ?? Enumerable.Empty<StarterScreen.Release>())
            .Where(release => IsValid(release) && seen.Add(NormalizeVersion(release.version)))
            .Select(release => new StarterScreen.Release { version = release.version.Trim(), notes = release.notes, url = release.url })
            .OrderByDescending(release => Version.Parse(NormalizeVersion(release.version)))
            .Take(MaxReleases)
            .ToArray();
    }

    // GitHub's copy is preferred; the bundled installed version fills in when it is missing.
    public static StarterScreen.Release[] Merge(StarterScreen.Release bundled, IEnumerable<StarterScreen.Release> history)
        => Valid((history ?? Enumerable.Empty<StarterScreen.Release>()).Concat(new[] { bundled }));

    static VersionedJsonFile OpenCache(string path) => new VersionedJsonFile(path, CacheSchemaVersion,
        () => new JObject { ["fetchedAt"] = 0, ["releases"] = new JArray() },
        data => {
            var fetched = data["fetchedAt"];
            if (fetched == null || fetched.Type != JTokenType.Integer || fetched.Value<long>() < 0)
                throw new InvalidDataException("fetchedAt must be a non-negative Unix time in seconds.");
            if (!(data["releases"] is JArray releases) || releases.Count > MaxReleases)
                throw new InvalidDataException("releases must be a bounded array.");
            foreach (var item in releases) {
                var entry = item as JObject;
                if (entry == null || entry["version"]?.Type != JTokenType.String ||
                    entry["notes"]?.Type != JTokenType.String || entry["url"]?.Type != JTokenType.String ||
                    !IsValid(ToRelease(entry)))
                    throw new InvalidDataException("Invalid cached release entry.");
            }
        });

    static StarterScreen.Release ToRelease(JObject entry) => new StarterScreen.Release {
        version = entry.Value<string>("version"), notes = entry.Value<string>("notes"), url = entry.Value<string>("url")
    };

    // An absent, unreadable, invalid or newer cache yields no entries; the file itself is left untouched.
    public static StarterScreen.Release[] LoadCache(string path, out long fetchedAt)
    {
        fetchedAt = 0;
        try {
            if (!File.Exists(path)) return new StarterScreen.Release[0];
            var file = OpenCache(path);
            if (!file.CanWrite) return new StarterScreen.Release[0];
            fetchedAt = file.Data.Value<long>("fetchedAt");
            return Valid(((JArray)file.Data["releases"]).Select(item => ToRelease((JObject)item)));
        } catch (Exception) {
            fetchedAt = 0;
            return new StarterScreen.Release[0];
        }
    }

    // Replaces the snapshot only with a non-empty validated history, atomically. Returns false
    // and keeps the previous file when nothing valid arrived, the cache is from a newer game,
    // or the write fails. An unreadable cache is kept as a backup and then replaced.
    public static bool SaveCache(string path, IEnumerable<StarterScreen.Release> releases, long fetchedAt)
    {
        var valid = Valid(releases);
        if (valid.Length == 0 || fetchedAt < 0) return false;
        try {
            var file = OpenCache(path);
            if (!file.CanWrite) {
                if (file.NewerFormat || !File.Exists(path)) return false;
                File.Move(path, path + ".invalid." + Guid.NewGuid().ToString("N") + ".bak");
                file = OpenCache(path);
                if (!file.CanWrite) return false;
            }
            file.Data["fetchedAt"] = fetchedAt;
            file.Data["releases"] = new JArray(valid.Select(release => new JObject {
                ["version"] = release.version, ["notes"] = release.notes, ["url"] = release.url
            }));
            file.Save();
            return true;
        } catch (Exception) {
            return false;
        }
    }

    // States where the list came from, so an offline copy is never presented as freshly verified.
    public static string Freshness(string source, long fetchedAt)
    {
        switch (source) {
            case "live": return "Loaded from GitHub during this session.";
            case "cached":
                return "Offline copy from the last successful check" +
                    (fetchedAt > 0 ? " on " + DateTimeOffset.FromUnixTimeSeconds(fetchedAt).UtcDateTime.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : "") +
                    ". Newer releases appear after the next successful check.";
            case "bundled": return "Showing the notes included with this version. Check for updates while online to load the full history.";
            default: return "No release history is available yet. Published builds include their own release notes; development builds do not.";
        }
    }

    // semantic-release adds linked closing issues after the subject and PR/commit references.
    // Only remove a complete trailing closure clause, never ordinary prose or breaking notes.
    static readonly System.Text.RegularExpressions.Regex ClosingIssueSuffix =
        new System.Text.RegularExpressions.Regex(
            @",\s*(?:closes|fixes|resolves)\s+(?:(?:\[#\d+\]\([^)]*\)|#\d+)[\s,;]*)+$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase |
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    public static bool IsVersionHeading(string heading, string version)
    {
        if (string.IsNullOrEmpty(version)) return false;
        heading = (heading ?? "").TrimStart('v');
        version = version.TrimStart('v');
        return heading == version || heading.StartsWith(version + " (", StringComparison.Ordinal);
    }

    public static Block[] Parse(string markdown)
    {
        if (string.IsNullOrEmpty(markdown)) return new Block[0];
        markdown = markdown.Substring(0, Math.Min(markdown.Length, MaxCharacters));
        var blocks = new List<Block>();
        bool downloads = false, fenced = false;
        foreach (var raw in markdown.Replace("\r", "").Split('\n')) {
            string line = raw.Trim();
            int level = 0;
            while (level < line.Length && line[level] == '#') level++;
            bool heading = level > 0 && level <= 6 && level < line.Length && line[level] == ' ';
            if (heading) {
                string title = Inline(line.Substring(level).Trim().TrimEnd('#').TrimEnd());
                if (title == "Download LegendOfCat") { downloads = true; continue; }
                // semantic-release starts the following changelog with a level-one version heading.
                downloads = false;
                line = title;
            }
            if (downloads) continue;
            if (line.StartsWith("```", StringComparison.Ordinal) || line.StartsWith("~~~", StringComparison.Ordinal)) {
                fenced = !fenced; continue;
            }
            if (fenced || line.Length == 0 || line.StartsWith("<!--", StringComparison.Ordinal) ||
                line == "---" || line == "***" || line.StartsWith("|", StringComparison.Ordinal)) continue;
            // Reference definitions are metadata; inline references keep only their label.
            if (line[0] == '[' && line.IndexOf("]:", StringComparison.Ordinal) > 0) continue;
            while (line.StartsWith(">", StringComparison.Ordinal)) line = line.Substring(1).TrimStart();
            bool list = line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal) || line.StartsWith("+ ", StringComparison.Ordinal);
            if (list) line = line.Substring(2);
            else {
                int n = 0;
                while (n < line.Length && char.IsDigit(line[n])) n++;
                if (n > 0 && n + 1 < line.Length && (line[n] == '.' || line[n] == ')') && line[n + 1] == ' ') {
                    list = true; line = line.Substring(n + 2);
                }
            }
            if (line.StartsWith("[x] ", StringComparison.OrdinalIgnoreCase) || line.StartsWith("[ ] ", StringComparison.Ordinal)) line = line.Substring(4);
            line = Inline(ClosingIssueSuffix.Replace(line, "")).Trim();
            if (line.Length == 0) continue;
            if (blocks.Count == MaxBlocks) { blocks.Add(new Block("More details on GitHub.", false)); break; }
            blocks.Add(new Block((list ? "• " : "") + line, heading));
        }
        return blocks.ToArray();
    }

    static bool IsHash(string value)
    {
        if (value.Length < 7 || value.Length > 40) return false;
        foreach (char c in value) if (!Uri.IsHexDigit(c)) return false;
        return true;
    }

    static bool IsIssueReference(string value)
    {
        if (value.Length < 2 || value[0] != '#') return false;
        for (int i = 1; i < value.Length; i++) if (!char.IsDigit(value[i])) return false;
        return true;
    }

    public static string Inline(string text)
    {
        var output = new StringBuilder();
        for (int i = 0; i < text.Length; i++) {
            char c = text[i];
            if (c == '\\' && i + 1 < text.Length) { output.Append(text[++i]); continue; }
            if (c == '!' && i + 1 < text.Length && text[i + 1] == '[') continue;
            if (c == '[') {
                int close = text.IndexOf(']', i + 1);
                if (close >= 0) {
                    string label = text.Substring(i + 1, close - i - 1);
                    if (!IsHash(label) && !IsIssueReference(label)) output.Append(label.Replace("*", "").Replace("`", "").Replace("_", ""));
                    i = close;
                    if (i + 1 < text.Length && text[i + 1] == '(') {
                        int depth = 1; i += 2;
                        while (i < text.Length && depth > 0) {
                            if (text[i] == '(') depth++;
                            if (text[i] == ')') depth--;
                            if (depth > 0) i++;
                        }
                    } else if (i + 1 < text.Length && text[i + 1] == '[') {
                        int end = text.IndexOf(']', i + 2);
                        if (end >= 0) i = end;
                    }
                    continue;
                }
            }
            if (c == '<') {
                int close = text.IndexOf('>', i + 1);
                if (close >= 0) { i = close; continue; }
            }
            if ((i + 8 <= text.Length && string.Compare(text, i, "https://", 0, 8, StringComparison.OrdinalIgnoreCase) == 0) ||
                (i + 7 <= text.Length && string.Compare(text, i, "http://", 0, 7, StringComparison.OrdinalIgnoreCase) == 0)) {
                while (i + 1 < text.Length && !char.IsWhiteSpace(text[i + 1])) i++;
                continue;
            }
            if (c == '(') {
                int close = text.IndexOf(')', i + 1);
                if (close >= 0 && IsHash(text.Substring(i + 1, close - i - 1))) { i = close; continue; }
            }
            if (Uri.IsHexDigit(c) && (i == 0 || !char.IsLetterOrDigit(text[i - 1]))) {
                int end = i;
                while (end < text.Length && Uri.IsHexDigit(text[end])) end++;
                if ((end == text.Length || !char.IsLetterOrDigit(text[end])) && IsHash(text.Substring(i, end - i))) {
                    i = end - 1; continue;
                }
            }
            if (c == '*' || c == '`' || c == '~') continue;
            if (c == '_' && (i == 0 || !char.IsLetterOrDigit(text[i - 1]) || i + 1 == text.Length || !char.IsLetterOrDigit(text[i + 1]))) continue;
            output.Append(c);
        }
        // Removing inline PR, issue and SHA links may leave doubled spaces.
        var compact = System.Text.RegularExpressions.Regex.Replace(
            output.ToString().Replace("()", ""), @"[ \t]{2,}", " ").Trim();
        return compact.Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">")
            .Replace("&quot;", "\"").Replace("&#39;", "'");
    }
}
