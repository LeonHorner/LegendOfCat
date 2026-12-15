using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

// Permanent campaign records. Only a successful level completion writes this file;
// retry, restart and quitting a run never change it. Format: docs/data-migrations.md.
public sealed class CampaignProgress
{
    public const string FileName = "campaign-progress.json";
    public const int CurrentVersion = 0;
    const double MaxSeconds = 360000;
    const int MaxCuriositiesPerLevel = 256;
    static readonly Regex CuriosityId = new Regex("^[a-z0-9]+(-[a-z0-9]+)*$");

    // Campaign order. Increase a level's layout revision when its route changes enough
    // that old times are no longer comparable; older records are retired, not deleted.
    public static readonly string[] CampaignLevels = { "golden-river" };
    public static readonly int[] CampaignLayouts = { 1 };

    public sealed class Result
    {
        public bool Saved { get; internal set; }
        public bool NewBest { get; internal set; }
        public bool NewCleanBest { get; internal set; }
        public string[] NewCuriosities { get; internal set; } = new string[0];
        public string Warning { get; internal set; } = "";
    }

    readonly VersionedJsonFile file;
    readonly string[] order;
    readonly Dictionary<string, int> layouts = new Dictionary<string, int>(StringComparer.Ordinal);

    // False when the file is unreadable, invalid or from a newer game. The original file is
    // preserved, nothing is written and the player must not be shown an empty save as real.
    public bool Available => file.CanWrite;
    public string Warning => Available ? "" :
        "Campaign progress could not be loaded. Your saved progress was left untouched, " +
        "and new results will not be saved until this is resolved. " + file.Warning;

    CampaignProgress(string path, string[] levelIds, int[] layoutRevisions)
    {
        if (levelIds == null || layoutRevisions == null || levelIds.Length == 0 || levelIds.Length != layoutRevisions.Length)
            throw new ArgumentException("Provide one layout revision for each campaign level.");
        order = (string[])levelIds.Clone();
        for (int i = 0; i < order.Length; i++) {
            if (string.IsNullOrEmpty(order[i]) || layoutRevisions[i] < 0 || layouts.ContainsKey(order[i]))
                throw new ArgumentException("Campaign levels need unique ids and non-negative layout revisions.");
            layouts[order[i]] = layoutRevisions[i];
        }
        file = new VersionedJsonFile(path, CurrentVersion, () => new JObject { ["levels"] = new JObject() }, Validate);
    }

    public static CampaignProgress Open(string path) => Open(path, CampaignLevels, CampaignLayouts);

    public static CampaignProgress Open(string path, string[] levelIds, int[] layoutRevisions) =>
        new CampaignProgress(path, levelIds, layoutRevisions);

    static void Validate(JObject data)
    {
        if (!(data["levels"] is JObject levels)) throw new InvalidDataException("levels must be an object.");
        foreach (var property in levels.Properties()) {
            if (!(property.Value is JObject level)) throw new InvalidDataException("Each level record must be an object.");
            if (level["completed"]?.Type != JTokenType.Boolean) throw new InvalidDataException("completed must be a boolean.");
            var layout = level["layout"];
            if (layout?.Type != JTokenType.Integer || layout.Value<long>() < 0 || layout.Value<long>() > int.MaxValue)
                throw new InvalidDataException("layout must be a non-negative integer.");
            ValidateTimes(level);
            var curiosities = level["curiosities"];
            if (curiosities != null) {
                if (!(curiosities is JArray ids) || ids.Count > MaxCuriositiesPerLevel ||
                    ids.Any(id => id.Type != JTokenType.String || !IsValidCuriosityId((string)id)) ||
                    ids.Select(id => (string)id).Distinct(StringComparer.Ordinal).Count() != ids.Count)
                    throw new InvalidDataException("curiosities must be a list of unique curiosity ids.");
            }
            var retired = level["retiredRecords"];
            if (retired == null) continue;
            if (!(retired is JArray records)) throw new InvalidDataException("retiredRecords must be an array.");
            foreach (var token in records) {
                if (!(token is JObject record) || record["layout"]?.Type != JTokenType.Integer || record["layout"].Value<long>() < 0)
                    throw new InvalidDataException("Each retired record needs a non-negative layout.");
                ValidateTimes(record);
            }
        }
    }

    static void ValidateTimes(JObject record)
    {
        double? best = Seconds(record, "bestSeconds"), clean = Seconds(record, "bestCleanSeconds");
        if (clean.HasValue && !best.HasValue) throw new InvalidDataException("A clean record requires an overall record.");
        if (clean < best) throw new InvalidDataException("The overall record cannot be slower than the clean record.");
    }

    static double? Seconds(JObject record, string name)
    {
        var token = record[name];
        if (token == null || token.Type == JTokenType.Null) return null;
        if (token.Type != JTokenType.Float && token.Type != JTokenType.Integer)
            throw new InvalidDataException(name + " must be a number.");
        double value = token.Value<double>();
        if (double.IsNaN(value) || !(value > 0) || value > MaxSeconds)
            throw new InvalidDataException(name + " is outside the supported range.");
        return value;
    }

    // Player-facing record time, truncated like the run timer: 02:15.43.
    public static string FormatSeconds(double seconds)
    {
        long hundredths = (long)Math.Floor(Math.Max(0, seconds) * 100);
        return $"{hundredths / 6000:00}:{hundredths / 100 % 60:00}.{hundredths % 100:00}";
    }

    // Stable lowercase ids such as "river-shell"; they never change once shipped.
    public static bool IsValidCuriosityId(string id) => id != null && id.Length <= 64 && CuriosityId.IsMatch(id);

    JObject Level(string id) => Available ? file.Data["levels"][id] as JObject : null;

    // Records count only for the current layout of a known campaign level.
    JObject CurrentRecord(string id) =>
        layouts.TryGetValue(id, out int layout) && Level(id) is JObject level && level["layout"].Value<int>() == layout
            ? level : null;

    public bool IsCompleted(string id) => Level(id)?["completed"].Value<bool>() ?? false;

    public bool IsUnlocked(string id)
    {
        int index = Array.IndexOf(order, id);
        return index == 0 || index > 0 && IsCompleted(order[index - 1]);
    }

    public double? BestSeconds(string id) => CurrentRecord(id) is JObject level ? Seconds(level, "bestSeconds") : null;
    public double? BestCleanSeconds(string id) => CurrentRecord(id) is JObject level ? Seconds(level, "bestCleanSeconds") : null;

    // Permanent curiosities survive layout revisions; they are a collection, not a record.
    public string[] Curiosities(string id) =>
        (Level(id)?["curiosities"] as JArray)?.Select(token => (string)token).ToArray() ?? new string[0];

    public Result RecordCompletion(string id, double seconds, int retries, IEnumerable<string> curiosities = null)
    {
        var found = (curiosities ?? Enumerable.Empty<string>()).ToArray();
        if (found.Any(curiosity => !IsValidCuriosityId(curiosity)))
            throw new ArgumentException("Invalid curiosity id.", nameof(curiosities));
        if (!layouts.TryGetValue(id, out int layout)) throw new ArgumentException("Unknown campaign level: " + id);
        if (double.IsNaN(seconds) || !(seconds > 0) || seconds > MaxSeconds || retries < 0)
            throw new ArgumentOutOfRangeException(nameof(seconds), "A completion needs a positive time and non-negative retries.");
        var result = new Result();
        if (!Available) { result.Warning = Warning; return result; }

        var levels = (JObject)file.Data["levels"];
        var previous = levels.DeepClone();
        var level = levels[id] as JObject;
        if (level != null && level["layout"].Value<int>() > layout) {
            result.Warning = "These records belong to a newer version of this level and were left unchanged.";
            return result;
        }
        var existing = Curiosities(id);
        var added = found.Distinct(StringComparer.Ordinal).Where(curiosity => !existing.Contains(curiosity)).ToArray();
        if (existing.Length + added.Length > MaxCuriositiesPerLevel)
            throw new ArgumentException("Too many curiosities for one level.", nameof(curiosities));
        if (level == null) levels[id] = level = new JObject { ["completed"] = false, ["layout"] = layout };
        if (level["layout"].Value<int>() < layout) Retire(level, layout);

        level["completed"] = true;
        double? best = Seconds(level, "bestSeconds"), clean = Seconds(level, "bestCleanSeconds");
        result.NewBest = !best.HasValue || seconds < best;
        if (result.NewBest) level["bestSeconds"] = seconds;
        result.NewCleanBest = retries == 0 && (!clean.HasValue || seconds < clean);
        if (result.NewCleanBest) level["bestCleanSeconds"] = seconds;
        var collected = level["curiosities"] as JArray ?? new JArray();
        foreach (var curiosity in added) collected.Add(curiosity);
        if (collected.Count > 0) level["curiosities"] = collected;
        result.NewCuriosities = added;
        try {
            file.Save();
            result.Saved = true;
        } catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidDataException) {
            file.Data["levels"] = previous;
            result.NewBest = result.NewCleanBest = false;
            result.NewCuriosities = new string[0];
            result.Warning = "This result could not be saved. Your earlier progress is unchanged. " + error.Message;
        }
        return result;
    }

    static void Retire(JObject level, int layout)
    {
        if (level["bestSeconds"] != null && level["bestSeconds"].Type != JTokenType.Null) {
            var retired = level["retiredRecords"] as JArray ?? new JArray();
            var record = new JObject { ["layout"] = level["layout"], ["bestSeconds"] = level["bestSeconds"] };
            if (level["bestCleanSeconds"] != null) record["bestCleanSeconds"] = level["bestCleanSeconds"];
            retired.Add(record);
            level["retiredRecords"] = retired;
        }
        level.Remove("bestSeconds");
        level.Remove("bestCleanSeconds");
        level["layout"] = layout;
    }
}
