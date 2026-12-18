using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

// Permanent campaign records: completion, best times, sequential unlocks and safe persistence.
public class CampaignProgressTests
{
    string directory, path;

    [SetUp]
    public void SetUp()
    {
        directory = Path.Combine(Path.GetTempPath(), "LegendOfCat-campaign-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        path = Path.Combine(directory, "campaign-progress.json");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }

    static Type Progress => AppDomain.CurrentDomain.GetAssemblies()
        .Select(assembly => assembly.GetType("CampaignProgress")).First(type => type != null);

    sealed class Store
    {
        readonly object instance;
        public Store(object instance) { this.instance = instance; }
        object Call(string name, params object[] args)
        {
            try { return Progress.GetMethod(name).Invoke(instance, args); }
            catch (TargetInvocationException error) { throw error.InnerException; }
        }
        T Get<T>(string name) => (T)Progress.GetProperty(name).GetValue(instance);
        public bool Available => Get<bool>("Available");
        public string Warning => Get<string>("Warning");
        public bool Completed(string id) => (bool)Call("IsCompleted", id);
        public bool Unlocked(string id) => (bool)Call("IsUnlocked", id);
        public double? Best(string id) => (double?)Call("BestSeconds", id);
        public double? Clean(string id) => (double?)Call("BestCleanSeconds", id);
        public Outcome Record(string id, double seconds, int retries, params string[] curiosities) =>
            new Outcome(Call("RecordCompletion", id, seconds, retries, curiosities));
        public string[] Curiosities(string id) => (string[])Call("Curiosities", id);
        public DateTime? FoundAt(string level, string id) => (DateTime?)Call("CuriosityFoundAt", level, id);
        public bool IsNew(string level, string id) => (bool)Call("IsCuriosityNew", level, id);
        public bool HasNew => Get<bool>("HasNewCuriosities");
        public bool MarkSeen() => (bool)Call("MarkCuriositiesSeen");
        public DateTime Now { set { Progress.GetProperty("Clock").SetValue(instance, (Func<DateTime>)(() => value)); } }
    }

    sealed class Outcome
    {
        readonly object value;
        public Outcome(object value) { this.value = value; }
        T Get<T>(string name) => (T)value.GetType().GetProperty(name).GetValue(value);
        public bool Saved => Get<bool>("Saved");
        public bool NewBest => Get<bool>("NewBest");
        public bool NewCleanBest => Get<bool>("NewCleanBest");
        public string Warning => Get<string>("Warning");
        public string[] NewCuriosities => Get<string[]>("NewCuriosities");
    }

    Store Open(int riverLayout = 1, int ruinsLayout = 1) => new Store(Progress
        .GetMethod("Open", new[] { typeof(string), typeof(string[]), typeof(int[]) })
        .Invoke(null, new object[] { path, new[] { "golden-river", "ruins" }, new[] { riverLayout, ruinsLayout } }));

    [Test]
    public void FirstLaunchStartsEmptyWithOnlyTheFirstLevelUnlockedAndWritesNothing()
    {
        var store = Open();
        Assert.That(store.Available, Is.True);
        Assert.That(store.Unlocked("golden-river"), Is.True);
        Assert.That(store.Unlocked("ruins"), Is.False);
        Assert.That(store.Completed("golden-river"), Is.False);
        Assert.That(store.Best("golden-river"), Is.Null);
        Assert.That(File.Exists(path), Is.False, "Opening progress must not create a save file.");
    }

    [Test]
    public void CompletionUnlocksTheNextLevelAndSurvivesARestart()
    {
        var result = Open().Record("golden-river", 182.5, 3);
        Assert.That(result.Saved && result.NewBest, Is.True);
        Assert.That(result.NewCleanBest, Is.False, "A run with retries is not a clean record.");

        var reopened = Open();
        Assert.That(reopened.Completed("golden-river"), Is.True);
        Assert.That(reopened.Unlocked("ruins"), Is.True);
        Assert.That(reopened.Best("golden-river"), Is.EqualTo(182.5));
        Assert.That(reopened.Clean("golden-river"), Is.Null);
    }

    [Test]
    public void BestTimesOnlyImproveAndCleanRunsUpdateBothRecords()
    {
        var store = Open();
        store.Record("golden-river", 150, 2);
        var slower = store.Record("golden-river", 170, 0);
        Assert.That(slower.Saved, Is.True);
        Assert.That(slower.NewBest, Is.False);
        Assert.That(slower.NewCleanBest, Is.True, "The first run without retries sets the clean record.");
        Assert.That(store.Best("golden-river"), Is.EqualTo(150));
        Assert.That(store.Clean("golden-river"), Is.EqualTo(170));

        var faster = store.Record("golden-river", 140, 0);
        Assert.That(faster.NewBest && faster.NewCleanBest, Is.True);
        Assert.That(store.Best("golden-river"), Is.EqualTo(140));
        Assert.That(store.Clean("golden-river"), Is.EqualTo(140));

        var worse = Open().Record("golden-river", 200, 5);
        Assert.That(worse.NewBest || worse.NewCleanBest, Is.False);
        Assert.That(Open().Best("golden-river"), Is.EqualTo(140));
    }

    [Test]
    public void ChangedLayoutsRetireOldTimesButKeepCompletionAndUnlocks()
    {
        Open(riverLayout: 1).Record("golden-river", 120, 0);

        var revised = Open(riverLayout: 2);
        Assert.That(revised.Completed("golden-river"), Is.True);
        Assert.That(revised.Unlocked("ruins"), Is.True);
        Assert.That(revised.Best("golden-river"), Is.Null, "Times from an older route are not current records.");

        var result = revised.Record("golden-river", 160, 1);
        Assert.That(result.NewBest, Is.True, "A slower time on the new route is still its first record.");
        string json = File.ReadAllText(path);
        StringAssert.Contains("\"retiredRecords\"", json);
        StringAssert.Contains("120", json);
        Assert.That(Open(riverLayout: 2).Best("golden-river"), Is.EqualTo(160));
    }

    [Test]
    public void RecordsFromANewerLevelLayoutAreLeftUnchanged()
    {
        Open(riverLayout: 3).Record("golden-river", 90, 0);
        string original = File.ReadAllText(path);

        var older = Open(riverLayout: 2);
        Assert.That(older.Best("golden-river"), Is.Null);
        var result = older.Record("golden-river", 80, 0);
        Assert.That(result.Saved, Is.False);
        Assert.That(result.Warning, Is.Not.Empty);
        Assert.That(File.ReadAllText(path), Is.EqualTo(original));
    }

    [TestCase("{ not json")]
    [TestCase("{\"schemaVersion\":0,\"levels\":[]}")]
    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":\"yes\",\"layout\":1}}}")]
    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"bestSeconds\":-4}}}")]
    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"bestSeconds\":90,\"bestCleanSeconds\":80}}}")]
    [TestCase("{\"schemaVersion\":1,\"levels\":{}}")]
    public void UnreadableInvalidOrNewerSavesAreNeverReplaced(string contents)
    {
        File.WriteAllText(path, contents);
        var store = Open();
        Assert.That(store.Available, Is.False);
        Assert.That(store.Warning, Is.Not.Empty);
        Assert.That(store.Unlocked("golden-river"), Is.True, "The first level stays playable.");
        Assert.That(store.Completed("golden-river"), Is.False);

        var result = store.Record("golden-river", 100, 0);
        Assert.That(result.Saved, Is.False);
        Assert.That(result.Warning, Is.Not.Empty);
        Assert.That(File.ReadAllText(path), Is.EqualTo(contents));
        Assert.That(Directory.GetFiles(directory), Has.Length.EqualTo(1));
    }

    [Test]
    public void AFailedWriteKeepsTheEarlierRecordsInMemoryAndOnDisk()
    {
        var store = Open();
        store.Record("golden-river", 150, 0);
        string saved = File.ReadAllText(path);
        File.WriteAllText(path, saved.Replace("150", "149"));

        var result = store.Record("golden-river", 100, 0);
        Assert.That(result.Saved, Is.False, "A file changed by someone else must not be overwritten.");
        Assert.That(result.NewBest, Is.False);
        Assert.That(store.Best("golden-river"), Is.EqualTo(150));
        StringAssert.Contains("149", File.ReadAllText(path));
    }

    [Test]
    public void UnknownLevelsAndFieldsArePreserved()
    {
        File.WriteAllText(path, "{\"schemaVersion\":0,\"note\":\"keep\",\"levels\":{" +
            "\"movement-lab\":{\"completed\":true,\"layout\":0,\"bestSeconds\":12}," +
            "\"golden-river\":{\"completed\":false,\"layout\":1,\"curiosities\":{\"feather\":" +
            "{\"foundAt\":\"2026-01-02T03:04:05Z\",\"seen\":true,\"mood\":\"keep\"}}}}}");
        var result = Open().Record("golden-river", 100, 0);
        Assert.That(result.Saved, Is.True);
        string json = File.ReadAllText(path);
        StringAssert.Contains("\"note\": \"keep\"", json);
        StringAssert.Contains("movement-lab", json);
        StringAssert.Contains("feather", json);
        StringAssert.Contains("\"mood\": \"keep\"", json);
        StringAssert.Contains("2026-01-02T03:04:05Z", json);
    }

    [Test]
    public void InvalidResultsAndUnknownLevelsAreRejectedWithoutWriting()
    {
        var store = Open();
        Assert.Throws<ArgumentException>(() => store.Record("unknown", 100, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => store.Record("golden-river", 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => store.Record("golden-river", double.NaN, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => store.Record("golden-river", 100, -1));
        Assert.That(File.Exists(path), Is.False);
    }

    [Test]
    public void TheShippedCampaignStartsWithGoldenRiver()
    {
        var levels = (string[])Progress.GetField("CampaignLevels").GetValue(null);
        var layouts = (int[])Progress.GetField("CampaignLayouts").GetValue(null);
        Assert.That(levels.First(), Is.EqualTo("golden-river"));
        Assert.That(layouts, Has.Length.EqualTo(levels.Length));
        var store = new Store(Progress.GetMethod("Open", new[] { typeof(string) }).Invoke(null, new object[] { path }));
        Assert.That(store.Unlocked("golden-river"), Is.True);
    }

    [Test]
    public void CompletionMakesFoundCuriositiesPermanentWithoutDuplicates()
    {
        var first = Open().Record("golden-river", 150, 1, "river-shell", "moss-stone");
        Assert.That(first.Saved, Is.True);
        Assert.That(first.NewCuriosities, Is.EquivalentTo(new[] { "river-shell", "moss-stone" }));

        var again = Open().Record("golden-river", 160, 0, "river-shell", "river-shell", "old-bell");
        Assert.That(again.NewCuriosities, Is.EqualTo(new[] { "old-bell" }), "Earlier curiosities are not awarded twice.");
        Assert.That(Open().Curiosities("golden-river"), Is.EquivalentTo(new[] { "river-shell", "moss-stone", "old-bell" }));
    }

    [Test]
    public void CuriositiesSurviveALayoutRevision()
    {
        Open(riverLayout: 1).Record("golden-river", 150, 0, "river-shell");
        var revised = Open(riverLayout: 2);
        Assert.That(revised.Best("golden-river"), Is.Null);
        Assert.That(revised.Curiosities("golden-river"), Is.EqualTo(new[] { "river-shell" }));
        revised.Record("golden-river", 170, 0);
        Assert.That(Open(riverLayout: 2).Curiosities("golden-river"), Is.EqualTo(new[] { "river-shell" }));
    }

    [Test]
    public void AFailedSaveAwardsNoCuriosities()
    {
        var store = Open();
        store.Record("golden-river", 150, 0);
        File.WriteAllText(path, File.ReadAllText(path).Replace("150", "149"));
        var result = store.Record("golden-river", 100, 0, "river-shell");
        Assert.That(result.Saved, Is.False);
        Assert.That(result.NewCuriosities, Is.Empty);
        Assert.That(store.Curiosities("golden-river"), Is.Empty);
    }

    [TestCase("\"river-shell\"")]
    [TestCase("[\"river-shell\"]")]
    [TestCase("{\"Feather!\":{\"foundAt\":\"2026-12-15T16:20:00Z\"}}")]
    [TestCase("{\"river-shell\":true}")]
    [TestCase("{\"river-shell\":{}}")]
    [TestCase("{\"river-shell\":{\"foundAt\":\"yesterday\"}}")]
    [TestCase("{\"river-shell\":{\"foundAt\":\"2026-12-15T16:20:00\"}}")]
    [TestCase("{\"river-shell\":{\"foundAt\":\"2026-12-15T16:20:00Z\",\"seen\":\"no\"}}")]
    public void InvalidCuriosityRecordsProtectTheSave(string curiosities)
    {
        string contents = "{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"curiosities\":" + curiosities + "}}}";
        File.WriteAllText(path, contents);
        var store = Open();
        Assert.That(store.Available, Is.False);
        Assert.That(store.Record("golden-river", 100, 0, "river-shell").Saved, Is.False);
        Assert.That(File.ReadAllText(path), Is.EqualTo(contents));
    }

    [Test]
    public void InvalidCuriosityIdsAreRejectedWithoutWriting()
    {
        var store = Open();
        Assert.Throws<ArgumentException>(() => store.Record("golden-river", 100, 0, "River Shell"));
        Assert.Throws<ArgumentException>(() => store.Record("golden-river", 100, 0, new string[] { null }));
        Assert.That(File.Exists(path), Is.False);
    }

    [Test]
    public void CuriositiesRememberWhenTheyWereFoundAndStayNewUntilSeen()
    {
        var store = Open();
        store.Now = new DateTime(2026, 12, 15, 16, 20, 5, DateTimeKind.Utc);
        store.Record("golden-river", 150, 0, "river-shell");
        Assert.That(store.FoundAt("golden-river", "river-shell"), Is.EqualTo(new DateTime(2026, 12, 15, 16, 20, 5, DateTimeKind.Utc)));
        StringAssert.Contains("2026-12-15T16:20:05Z", File.ReadAllText(path));

        var reopened = Open();
        Assert.That(reopened.FoundAt("golden-river", "river-shell"), Is.EqualTo(new DateTime(2026, 12, 15, 16, 20, 5, DateTimeKind.Utc)));
        Assert.That(reopened.FoundAt("golden-river", "river-shell").Value.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(reopened.IsNew("golden-river", "river-shell"), Is.True);
        Assert.That(reopened.HasNew, Is.True);
        Assert.That(reopened.MarkSeen(), Is.True);

        var seen = Open();
        Assert.That(seen.IsNew("golden-river", "river-shell"), Is.False);
        Assert.That(seen.HasNew, Is.False);
        seen.Now = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        seen.Record("golden-river", 140, 0, "river-shell", "moss-stone");
        Assert.That(seen.FoundAt("golden-river", "river-shell").Value.Year, Is.EqualTo(2026), "Finding it again keeps the first date.");
        Assert.That(seen.IsNew("golden-river", "river-shell"), Is.False);
        Assert.That(seen.IsNew("golden-river", "moss-stone"), Is.True);
    }

    [Test]
    public void SeeingCuriositiesWritesNothingWithoutNewOnesAndKeepsMarkersWhenSavingFails()
    {
        var store = Open();
        Assert.That(store.MarkSeen(), Is.True);
        Assert.That(File.Exists(path), Is.False, "Opening the page without new finds writes nothing.");

        store.Record("golden-river", 150, 0, "river-shell");
        File.WriteAllText(path, File.ReadAllText(path).Replace("150", "149"));
        Assert.That(store.MarkSeen(), Is.False, "A file changed by someone else must not be overwritten.");
        Assert.That(store.IsNew("golden-river", "river-shell"), Is.True);
        StringAssert.Contains("149", File.ReadAllText(path));
    }
}
