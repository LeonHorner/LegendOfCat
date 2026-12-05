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
        public Outcome Record(string id, double seconds, int retries, params string[] keepsakes) =>
            new Outcome(Call("RecordCompletion", id, seconds, retries, keepsakes));
        public string[] Keepsakes(string id) => (string[])Call("Keepsakes", id);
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
        public string[] NewKeepsakes => Get<string[]>("NewKeepsakes");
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
            "\"golden-river\":{\"completed\":false,\"layout\":1,\"keepsakes\":[\"feather\"]}}}");
        var result = Open().Record("golden-river", 100, 0);
        Assert.That(result.Saved, Is.True);
        string json = File.ReadAllText(path);
        StringAssert.Contains("\"note\": \"keep\"", json);
        StringAssert.Contains("movement-lab", json);
        StringAssert.Contains("feather", json);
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
    public void CompletionMakesFoundKeepsakesPermanentWithoutDuplicates()
    {
        var first = Open().Record("golden-river", 150, 1, "river-feather", "moss-stone");
        Assert.That(first.Saved, Is.True);
        Assert.That(first.NewKeepsakes, Is.EquivalentTo(new[] { "river-feather", "moss-stone" }));

        var again = Open().Record("golden-river", 160, 0, "river-feather", "river-feather", "old-bell");
        Assert.That(again.NewKeepsakes, Is.EqualTo(new[] { "old-bell" }), "Earlier keepsakes are not awarded twice.");
        Assert.That(Open().Keepsakes("golden-river"), Is.EquivalentTo(new[] { "river-feather", "moss-stone", "old-bell" }));
    }

    [Test]
    public void KeepsakesSurviveALayoutRevision()
    {
        Open(riverLayout: 1).Record("golden-river", 150, 0, "river-feather");
        var revised = Open(riverLayout: 2);
        Assert.That(revised.Best("golden-river"), Is.Null);
        Assert.That(revised.Keepsakes("golden-river"), Is.EqualTo(new[] { "river-feather" }));
        revised.Record("golden-river", 170, 0);
        Assert.That(Open(riverLayout: 2).Keepsakes("golden-river"), Is.EqualTo(new[] { "river-feather" }));
    }

    [Test]
    public void AFailedSaveAwardsNoKeepsakes()
    {
        var store = Open();
        store.Record("golden-river", 150, 0);
        File.WriteAllText(path, File.ReadAllText(path).Replace("150", "149"));
        var result = store.Record("golden-river", 100, 0, "river-feather");
        Assert.That(result.Saved, Is.False);
        Assert.That(result.NewKeepsakes, Is.Empty);
        Assert.That(store.Keepsakes("golden-river"), Is.Empty);
    }

    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"keepsakes\":\"river-feather\"}}}")]
    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"keepsakes\":[\"Feather!\"]}}}")]
    [TestCase("{\"schemaVersion\":0,\"levels\":{\"golden-river\":{\"completed\":true,\"layout\":1,\"keepsakes\":[\"a\",\"a\"]}}}")]
    public void InvalidKeepsakeListsProtectTheSave(string contents)
    {
        File.WriteAllText(path, contents);
        var store = Open();
        Assert.That(store.Available, Is.False);
        Assert.That(store.Record("golden-river", 100, 0, "river-feather").Saved, Is.False);
        Assert.That(File.ReadAllText(path), Is.EqualTo(contents));
    }

    [Test]
    public void InvalidKeepsakeIdsAreRejectedWithoutWriting()
    {
        var store = Open();
        Assert.Throws<ArgumentException>(() => store.Record("golden-river", 100, 0, "River Feather"));
        Assert.Throws<ArgumentException>(() => store.Record("golden-river", 100, 0, new string[] { null }));
        Assert.That(File.Exists(path), Is.False);
    }
}
