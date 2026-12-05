using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// Offline-first release history: bundled installed-version notes plus the last successful GitHub snapshot.
public class ReleaseHistoryOfflineTests
{
    const string TagUrl = "https://github.com/LeonHorner/LegendOfCat/releases/tag/";
    const string Notes =
        "## Download LegendOfCat\n\n" +
        "- **Windows x64 (installer):** [Download Installer.exe](https://github.com/LeonHorner/LegendOfCat/releases/download/v1.0.0/LegendOfCat-Windows-Installer.exe)\n\n" +
        "## [1.0.0](https://github.com/LeonHorner/LegendOfCat/compare/v0.9.0...v1.0.0) (2026-12-05)\n\n" +
        "### ⚠ BREAKING CHANGES\n\n" +
        "* **saves:** older campaign saves must be migrated\n\n" +
        "### Features\n\n" +
        "* show the installed release notes offline ([#99](https://github.com/LeonHorner/LegendOfCat/issues/99)) ([abcdef1](https://github.com/LeonHorner/LegendOfCat/commit/abcdef1))\n";

    string directory;
    GameObject screenObject;

    [SetUp]
    public void SetUp()
    {
        directory = Path.Combine(Path.GetTempPath(), "LegendOfCat-history-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
    }

    [TearDown]
    public void TearDown()
    {
        if (screenObject != null) UnityEngine.Object.DestroyImmediate(screenObject);
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }

    static Type RuntimeType(string name) => AppDomain.CurrentDomain.GetAssemblies()
        .Select(assembly => assembly.GetType(name)).First(type => type != null);
    static Type History => RuntimeType("ReleaseHistory");
    static Type ReleaseType => RuntimeType("StarterScreen+Release");
    static object Call(string method, params object[] args) => History.GetMethod(method).Invoke(null, args);

    static object Release(string version, string notes = "Notes", string url = null)
    {
        var release = Activator.CreateInstance(ReleaseType);
        ReleaseType.GetField("version").SetValue(release, version);
        ReleaseType.GetField("notes").SetValue(release, notes);
        ReleaseType.GetField("url").SetValue(release, url ?? TagUrl + "v" + version.TrimStart('v'));
        return release;
    }
    static Array Releases(params object[] items)
    {
        var array = Array.CreateInstance(ReleaseType, items.Length);
        for (int i = 0; i < items.Length; i++) array.SetValue(items[i], i);
        return array;
    }
    static string[] Versions(object releases) =>
        ((Array)releases).Cast<object>().Select(r => (string)ReleaseType.GetField("version").GetValue(r)).ToArray();
    static string Field(object release, string name) => (string)ReleaseType.GetField(name).GetValue(release);

    static string Bundled(string version, string tag = null, string url = null, int schema = 0, string notes = Notes) =>
        "{\"schemaVersion\":" + schema + ",\"version\":\"" + version + "\",\"tag\":\"" + (tag ?? "v" + version) +
        "\",\"url\":\"" + (url ?? TagUrl + "v" + version) + "\",\"notes\":" + Newtonsoft.Json.JsonConvert.SerializeObject(notes) + "}";

    object LoadCache(string path, out long fetchedAt)
    {
        var args = new object[] { path, 0L };
        var result = Call("LoadCache", args);
        fetchedAt = (long)args[1];
        return result;
    }
    bool SaveCache(string path, Array releases, long fetchedAt) => (bool)Call("SaveCache", path, releases, fetchedAt);
    string CachePath => Path.Combine(directory, "release-history.json");

    [Test]
    public void BundledNotesDescribeOnlyTheInstalledStableRelease()
    {
        var release = History.GetMethod("ParseBundled").Invoke(null, new object[] { Bundled("1.0.0"), "1.0.0" });
        Assert.That(Field(release, "version"), Is.EqualTo("v1.0.0"));
        Assert.That(Field(release, "url"), Is.EqualTo(TagUrl + "v1.0.0"));
        Assert.That(Field(release, "notes"), Is.EqualTo(Notes));

        foreach (var (json, installed) in new[] {
            (Bundled("1.0.0"), "1.0.1"),                                  // a different installed executable
            (Bundled("1.0.0"), "0.0.0-preview"),                          // preview build
            (Bundled("1.0.0"), "0.1"),                                    // editor/development default
            (Bundled("1.0.0", tag: "v1.0.1"), "1.0.0"),
            (Bundled("1.0.0", url: "https://example.org/v1.0.0"), "1.0.0"),
            (Bundled("1.0.0", schema: 1), "1.0.0"),
            (Bundled("1.0.0", notes: "  "), "1.0.0"),
            ("{\"schemaVersion\":0,", "1.0.0") }) {
            var path = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".json");
            File.WriteAllText(path, json);
            Assert.That(Call("LoadBundled", path, installed), Is.Null, json + " / " + installed);
        }
        Assert.That(Call("LoadBundled", Path.Combine(directory, "missing.json"), "1.0.0"), Is.Null);
    }

    [Test]
    public void FirstOfflineLaunchShowsTheBundledInstalledVersion()
    {
        var path = Path.Combine(directory, "release-notes.json");
        File.WriteAllText(path, Bundled("1.0.0"));
        var bundled = Call("LoadBundled", path, "1.0.0");
        var cached = LoadCache(CachePath, out long fetchedAt);
        Assert.That(((Array)cached).Length, Is.Zero);
        Assert.That(fetchedAt, Is.Zero);
        var shown = Call("Merge", bundled, cached);
        Assert.That(Versions(shown), Is.EqualTo(new[] { "v1.0.0" }));
        var blocks = (Array)History.GetMethod("Parse").Invoke(null, new object[] { Field(((Array)shown).GetValue(0), "notes") });
        var text = blocks.Cast<object>().Select(b => (string)b.GetType().GetField("Text").GetValue(b)).ToArray();
        Assert.That(text, Does.Contain("⚠ BREAKING CHANGES"));
        Assert.That(text, Does.Not.Contain("Download LegendOfCat"));
    }

    [Test]
    public void FullHistorySurvivesRepeatedOfflineRestartsAndUpdates()
    {
        var github = Releases(Release("v1.1.0", Notes.Replace("1.0.0", "1.1.0")), Release("v1.0.0", Notes), Release("v0.9.0"));
        Assert.That(SaveCache(CachePath, github, 1764921600), Is.True);
        var bytes = File.ReadAllBytes(CachePath);
        Assert.That(File.ReadAllText(CachePath), Does.Contain("\"schemaVersion\": 0"));

        for (int restart = 0; restart < 3; restart++) {
            var cached = LoadCache(CachePath, out long fetchedAt);
            Assert.That(Versions(cached), Is.EqualTo(new[] { "v1.1.0", "v1.0.0", "v0.9.0" }));
            Assert.That(fetchedAt, Is.EqualTo(1764921600));
            Assert.That(File.ReadAllBytes(CachePath), Is.EqualTo(bytes), "Loading must never rewrite the cache.");
        }

        // An update installs 1.2.0, newer than the snapshot: its bundled notes join the cached list once.
        var bundled = Release("v1.2.0", Notes.Replace("1.0.0", "1.2.0"));
        Assert.That(Versions(Call("Merge", bundled, LoadCache(CachePath, out _))),
            Is.EqualTo(new[] { "v1.2.0", "v1.1.0", "v1.0.0", "v0.9.0" }));
        // When GitHub already lists the installed version, that copy is shown, only once.
        var installed = Release("1.1.0", "Bundled copy");
        var merged = (Array)Call("Merge", installed, LoadCache(CachePath, out _));
        Assert.That(Versions(merged), Is.EqualTo(new[] { "v1.1.0", "v1.0.0", "v0.9.0" }));
        Assert.That(Field(merged.GetValue(0), "notes"), Does.Contain("1.1.0"));
    }

    [Test]
    public void FailedOrUnusableRefreshesNeverReplaceTheLastGoodSnapshot()
    {
        Assert.That(SaveCache(CachePath, Releases(Release("v1.0.0", Notes)), 100), Is.True);
        var bytes = File.ReadAllBytes(CachePath);
        Assert.That(SaveCache(CachePath, Releases(), 200), Is.False);
        Assert.That(SaveCache(CachePath, Releases(Release("v2.0.0", "x", "https://example.org/v2.0.0"),
            Release("2.0.0-beta.1"), Release("0.1.0 (preview example)")), 200), Is.False);
        Assert.That(SaveCache(CachePath, null, 200), Is.False);
        Assert.That(File.ReadAllBytes(CachePath), Is.EqualTo(bytes));
        Assert.That(Directory.GetFiles(directory).Length, Is.EqualTo(1), "No temporary or backup files remain.");
    }

    [Test]
    public void CorruptCachesAreIgnoredThenPreservedAsBackupOnTheNextSuccessfulRefresh()
    {
        foreach (var invalid in new[] {
            "{\"schemaVersion\":0,\"fetchedAt\":1,\"releases\":[",                             // partial write
            "{\"fetchedAt\":1,\"releases\":[]}",                                              // no schema
            "{\"schemaVersion\":0,\"fetchedAt\":-1,\"releases\":[]}",
            "{\"schemaVersion\":0,\"fetchedAt\":1,\"releases\":[{\"version\":\"v1.0.0\",\"notes\":\"x\",\"url\":\"https://example.org\"}]}",
            "[]" }) {
            File.WriteAllText(CachePath, invalid);
            Assert.That(((Array)LoadCache(CachePath, out long fetchedAt)).Length, Is.Zero, invalid);
            Assert.That(fetchedAt, Is.Zero);
            Assert.That(File.ReadAllText(CachePath), Is.EqualTo(invalid), "Loading keeps the file for diagnosis.");

            Assert.That(SaveCache(CachePath, Releases(Release("v1.0.0", Notes)), 5), Is.True, invalid);
            Assert.That(Versions(LoadCache(CachePath, out _)), Is.EqualTo(new[] { "v1.0.0" }));
            var backup = Directory.GetFiles(directory, "release-history.json.invalid.*.bak").Single();
            Assert.That(File.ReadAllText(backup), Is.EqualTo(invalid));
            File.Delete(backup);
            File.Delete(CachePath);
        }
    }

    [Test]
    public void ACacheFromANewerGameIsNeverOverwritten()
    {
        const string future = "{\"schemaVersion\":1,\"fetchedAt\":9,\"releases\":[],\"futureField\":true}";
        File.WriteAllText(CachePath, future);
        Assert.That(((Array)LoadCache(CachePath, out _)).Length, Is.Zero);
        Assert.That(SaveCache(CachePath, Releases(Release("v1.0.0", Notes)), 10), Is.False);
        Assert.That(File.ReadAllText(CachePath), Is.EqualTo(future));
        Assert.That(Directory.GetFiles(directory).Length, Is.EqualTo(1));
    }

    [Test]
    public void OnlineHistoryIsDeduplicatedSortedNewestFirstAndBounded()
    {
        var valid = Call("Valid", Releases(Release("v1.9.0"), Release("1.10.0"), Release("v1.9.0", "duplicate"),
            Release("1.9.0", "duplicate without v"), Release("v0.1.0-beta.1"), Release("v1.0.0", null), null, Release("v99999999999.0.0")));
        Assert.That(Versions(valid), Is.EqualTo(new[] { "1.10.0", "v1.9.0" }));
        Assert.That(Field(((Array)valid).GetValue(1), "notes"), Is.EqualTo("Notes"));

        var many = Releases(Enumerable.Range(0, 150).Select(i => Release("v0." + i + ".0")).ToArray());
        var bounded = (Array)Call("Valid", many);
        Assert.That(bounded.Length, Is.EqualTo(History.GetField("MaxReleases").GetValue(null)));
        Assert.That(Versions(bounded)[0], Is.EqualTo("v0.149.0"));
    }

    [Test]
    public void FreshnessDistinguishesLiveCachedBundledAndDevelopmentStates()
    {
        string Freshness(string source, long time) => (string)Call("Freshness", source, time);
        Assert.That(Freshness("live", 0), Does.Contain("from GitHub during this session"));
        Assert.That(Freshness("cached", 1764921600), Does.Contain("Offline copy").And.Contain("2025-12-05"));
        Assert.That(Freshness("bundled", 0), Does.Contain("included with this version"));
        Assert.That(Freshness("", 0), Does.Contain("development builds do not"));
    }

    [Test]
    public void MenuShowsCachedHistoryOfflineAndRefreshesItOnline()
    {
        var screenType = RuntimeType("StarterScreen");
        Component Screen() {
            if (screenObject != null) UnityEngine.Object.DestroyImmediate(screenObject);
            screenObject = new GameObject("History test");
            var screen = screenObject.AddComponent(screenType);
            screenType.GetField("historyCachePath", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(screen, CachePath);
            screenType.GetField("bundledNotesPath", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(screen, Path.Combine(directory, "none.json"));
            screenType.GetMethod("LoadReleaseHistory", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(screen, null);
            return screen;
        }
        object Get(Component screen, string name) => screenType.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(screen);
        void Receive(Component screen, string json) {
            var queue = (System.Collections.Concurrent.ConcurrentQueue<string>)Get(screen, "messages");
            queue.Enqueue(json);
            screenType.GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(screen, null);
        }

        var first = Screen();
        Assert.That(Get(first, "historySource"), Is.EqualTo(""));
        Receive(first, "{\"state\":\"history\",\"releases\":[" +
            "{\"version\":\"v1.0.0\",\"notes\":\"First\",\"url\":\"" + TagUrl + "v1.0.0\"}," +
            "{\"version\":\"v1.1.0\",\"notes\":\"Second\",\"url\":\"" + TagUrl + "v1.1.0\"}]}");
        Assert.That(Get(first, "historySource"), Is.EqualTo("live"));
        Assert.That(Versions(Get(first, "releases")), Is.EqualTo(new[] { "v1.1.0", "v1.0.0" }));
        Assert.That(File.Exists(CachePath), Is.True);

        // An offline restart shows the saved list immediately; a failed refresh leaves it in place.
        var offline = Screen();
        Assert.That(Get(offline, "historySource"), Is.EqualTo("cached"));
        Assert.That(Versions(Get(offline, "releases")), Is.EqualTo(new[] { "v1.1.0", "v1.0.0" }));
        var bytes = File.ReadAllBytes(CachePath);
        Receive(offline, "{\"state\":\"warning\",\"message\":\"Release history is temporarily unavailable. Update checking continues.\"}");
        Receive(offline, "{\"state\":\"history\",\"releases\":[]}");
        Assert.That(Get(offline, "historySource"), Is.EqualTo("cached"));
        Assert.That(Versions(Get(offline, "releases")), Is.EqualTo(new[] { "v1.1.0", "v1.0.0" }));
        Assert.That(File.ReadAllBytes(CachePath), Is.EqualTo(bytes));

        // Back online, newer releases replace the snapshot.
        Receive(offline, "{\"state\":\"history\",\"releases\":[" +
            "{\"version\":\"v1.2.0\",\"notes\":\"Third\",\"url\":\"" + TagUrl + "v1.2.0\"}," +
            "{\"version\":\"v1.1.0\",\"notes\":\"Second\",\"url\":\"" + TagUrl + "v1.1.0\"}," +
            "{\"version\":\"v1.0.0\",\"notes\":\"First\",\"url\":\"" + TagUrl + "v1.0.0\"}]}");
        Assert.That(Get(offline, "historySource"), Is.EqualTo("live"));
        Assert.That(Versions(LoadCache(CachePath, out _)), Is.EqualTo(new[] { "v1.2.0", "v1.1.0", "v1.0.0" }));
    }
}
