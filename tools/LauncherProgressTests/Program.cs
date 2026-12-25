using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Velopack;
using Velopack.Locators;
using Velopack.Sources;

// Exercise the actual pinned-downloader override with in-memory HTTP responses.
// No external network, installation, update application or test framework is needed.
var snapshots = new List<(int Percent, long Received, long Total)>();
var type = typeof(DownloadProgress).Assembly.GetType("ReportingDownloader")!;
var report = new Action<int, long, long>((p, received, total) => snapshots.Add((p, received, total)));
var downloader = Activator.CreateInstance(type, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
    null, new object[] { report }, null)!;
var full = new VelopackAsset { FileName = "full.nupkg", Size = 1000 };
var a = new VelopackAsset { FileName = "a-delta.nupkg", Size = 200 };
var b = new VelopackAsset { FileName = "b-delta.nupkg", Size = 300 };
type.GetMethod("Configure")!.Invoke(downloader, new object[] { new UpdateInfo(full, false, null, new[] { a, b }) });
var root = Path.Combine(Path.GetTempPath(), "LegendOfCat-progress-" + Guid.NewGuid());
Directory.CreateDirectory(root);
try
{
    await Task.WhenAll(Download(a), Download(b));
    Check(snapshots[^1].Received == 500 && snapshots[^1].Total == 500, "Concurrent Delta payloads must aggregate.");
    type.GetMethod("ReportOverall")!.Invoke(downloader, new object[] { 70 });
    int start = snapshots.Count;
    await Download(full, partial: true);
    Check(snapshots[start] == (0, 0L, 1000L), "Full fallback must switch totals and reset old progress.");
    Check(snapshots[^1].Received == 1000 && snapshots[^1].Total == 1000, "Full payload count must finish correctly.");
    start = snapshots.Count;
    await Download(full, partial: true);
    Check(snapshots[start].Received == 0 && snapshots[^1].Received == 1000, "A retry must restart its package count.");
    type.GetMethod("Configure")!.Invoke(downloader, new object[] { new UpdateInfo(full, false) });
    type.GetMethod("ReportOverall")!.Invoke(downloader, new object[] { 0 });
    Check(snapshots[^1] == (0, 0L, 0L), "New update attempts must clear stale byte metadata.");
    Console.WriteLine("Launcher download byte integration checks passed (chunked responses, concurrent Deltas, full fallback, retries and reset).");
}
finally { Directory.Delete(root, true); }
await BetaUpdateTests.Run();

async Task Download(VelopackAsset asset, bool partial = false)
{
    using var client = new HttpClient(new PayloadHandler(new byte[(int)asset.Size]));
    using var file = File.Create(Path.Combine(root, asset.FileName + (partial ? ".partial" : "")));
    var method = type.GetMethod("DownloadToStreamInternal", BindingFlags.Instance | BindingFlags.NonPublic)!;
    await (Task)method.Invoke(downloader, new object?[] { client, "https://unused.invalid/package", file, null, CancellationToken.None })!;
    Check(file.CanWrite && file.Length == asset.Size, "Observation must leave Velopack's destination intact and open.");
}
static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

sealed class PayloadHandler(byte[] payload) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new UnknownLengthPayload(payload) });
}
sealed class UnknownLengthPayload(byte[] payload) : HttpContent
{
    protected override bool TryComputeLength(out long length) { length = 0; return false; }
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => stream.WriteAsync(payload, 0, payload.Length);
}

// Runs the real Velopack update check of the launcher against an in-memory GitHub repository.
static class BetaUpdateTests
{
    static readonly FakeGitHub.Release[] Repository = [
        new("0.10.0-beta.1", HasDelta: true),  // from 0.9.0
        new("0.9.0", HasDelta: true),          // from 0.8.0
        new("0.9.0-beta.10", HasDelta: true),  // from 0.9.0-beta.2
        new("0.9.0-beta.2", HasDelta: true),   // from 0.8.0
        new("0.8.0", HasDelta: true),          // from a version outside this list
    ];

    public static async Task Run()
    {
        await Offers("0.8.0", beta: false, "0.9.0", "Stable players must never see a beta.");
        await Offers("0.8.0", beta: true, "0.10.0-beta.1", "Beta players get the newest beta.");
        await Offers("0.9.0-beta.2", beta: false, "0.9.0", "An installed beta must move on to its stable version.");
        await Offers("0.9.0-beta.2", beta: true, "0.9.0-beta.10", "Betas must be ordered by number.", Repository[2..]);
        await Offers("0.9.0-beta.10", beta: true, "0.9.0", "The stable version follows its betas.", Repository[1..]);
        await Offers("0.10.0-beta.1", beta: false, null, "Turning beta updates off must not downgrade.");

        // Any number of betas may follow a stable release, also across several pages of the GitHub list.
        foreach (var count in new[] { 9, 10, 40, 100, 250 })
        {
            FakeGitHub.Release[] releases = [.. Betas("0.10.0", count), Repository[1], Repository[4]];
            await Offers("0.8.0", beta: false, "0.9.0", $"{count} betas must not hide the stable version.", releases);
            await Offers("0.8.0", beta: true, $"0.10.0-beta.{count}", $"The newest of {count} betas must be offered.", releases);
            await Offers("0.10.0-beta.1", beta: false, null, "An installed beta stays until its stable version.", releases);
        }
        await Offers("0.8.0", beta: false, "0.9.0", "A release without an update feed must be skipped.",
            [new("0.10.0", HasDelta: false, HasFeed: false), Repository[1], Repository[4]]);

        await UsesDeltas("0.8.0", beta: false, Repository, "0.9.0");
        await UsesDeltas("0.8.0", beta: true, Repository, "0.10.0-beta.1", "0.9.0");
        await UsesDeltas("0.8.0", beta: true, Repository[1..], "0.9.0");
        await UsesDeltas("0.8.0", beta: true, Repository[2..], "0.9.0-beta.10", "0.9.0-beta.2");
        await UsesDeltas("0.9.0-beta.2", beta: true, Repository[2..], "0.9.0-beta.10");
        // No Delta leads from a beta to a stable version, nor across a release without one.
        await UsesDeltas("0.9.0-beta.10", beta: false, Repository);
        await UsesDeltas("0.9.0-beta.10", beta: true, Repository);
        await UsesDeltas("0.8.0", beta: true, [Repository[2], new("0.9.0-beta.2", HasDelta: false), Repository[4]]);

        // Velopack applies at most ten Deltas. A longer chain needs only the newest version, so the check stays fast.
        var ten = Betas("0.9.0", 10);
        await UsesDeltas("0.8.0", beta: true, [.. ten, Repository[4]], [.. ten.Select(release => release.Version)]);
        await UsesDeltas("0.8.0", beta: true, [.. Betas("0.9.0", 11), Repository[4]]);
        await ReadsFeeds("0.8.0", beta: true, [.. ten, Repository[4]], 11);
        await ReadsFeeds("0.8.0", beta: true, [.. Betas("0.9.0", 40), Repository[4]], 1);
        await ReadsFeeds("0.8.0", beta: false, [.. Betas("0.10.0", 40), Repository[1], Repository[4]], 2);
        Console.WriteLine("Launcher beta update checks passed (offers per channel, any number of betas, no downgrade, Delta chains).");
    }

    // Newest first, as GitHub lists them.
    static FakeGitHub.Release[] Betas(string version, int count) =>
        [.. Enumerable.Range(1, count).Reverse().Select(number => new FakeGitHub.Release($"{version}-beta.{number}", HasDelta: true))];

    static async Task Offers(string installed, bool beta, string? expected, string message, FakeGitHub.Release[]? releases = null) =>
        await WithManager(installed, beta, releases ?? Repository, async (manager, _) =>
        {
            var found = (await manager.CheckForUpdatesAsync())?.TargetFullRelease.Version.ToString();
            Check(found == expected, $"{message} Installed {installed}, beta {beta}: expected {expected ?? "none"}, found {found ?? "none"}.");
        });

    static async Task UsesDeltas(string installed, bool beta, FakeGitHub.Release[] releases, params string[] versions) =>
        await WithManager(installed, beta, releases, async (manager, github) =>
        {
            var update = await manager.CheckForUpdatesAsync();
            await manager.DownloadUpdatesAsync(update!);
            var found = github.Packages.Where(file => file.EndsWith("-delta.nupkg")).Order().ToArray();
            var expected = versions.Select(version => FakeGitHub.Asset(version, "Delta").FileName).Order().ToArray();
            Check(found.SequenceEqual(expected), $"Installed {installed}, beta {beta}: expected Deltas [{string.Join(", ", expected)}], downloaded [{string.Join(", ", found)}].");
        });

    static async Task ReadsFeeds(string installed, bool beta, FakeGitHub.Release[] releases, int expected) =>
        await WithManager(installed, beta, releases, async (manager, github) =>
        {
            await manager.CheckForUpdatesAsync();
            Check(github.Feeds == expected, $"Installed {installed}, beta {beta}, {releases.Length} releases: expected {expected} feeds, read {github.Feeds}.");
        });

    static async Task WithManager(string installed, bool beta, FakeGitHub.Release[] releases, Func<UpdateManager, FakeGitHub, Task> test)
    {
        var directory = Directory.CreateTempSubdirectory("LegendOfCat-beta-");
        try
        {
            var github = new FakeGitHub(releases);
            var local = FakeGitHub.Asset(installed, "Full");
            await File.WriteAllBytesAsync(Path.Combine(directory.FullName, local.FileName), FakeGitHub.Content(local.FileName));
            // An updater path is required to start applying Deltas; the fake packages then fall back to the full download.
            var updater = Path.Combine(directory.FullName, "no-updater");
            await File.WriteAllTextAsync(updater, "");
            var locator = new TestVelopackLocator("LeonHorner.LegendOfCat", installed, directory.FullName,
                directory.FullName, directory.FullName, updater, "win", null, local);
            var create = typeof(DownloadProgress).Assembly.GetType("UpdateService")!
                .GetMethod("CreateManager", BindingFlags.Static | BindingFlags.NonPublic)!;
            await test((UpdateManager)create.Invoke(null, [beta, github, locator])!, github);
        }
        finally { directory.Delete(true); }
    }

    static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}

sealed class FakeGitHub(FakeGitHub.Release[] releases) : IFileDownloader
{
    public sealed record Release(string Version, bool HasDelta, bool HasFeed = true);
    public int Feeds { get; private set; }
    public List<string> Packages { get; } = [];

    // Velopack skips Deltas that are larger than the full package.
    public static byte[] Content(string file) => Encoding.UTF8.GetBytes(file.EndsWith("-delta.nupkg") ? "delta" : "content of " + file);
    public static VelopackAsset Asset(string version, string type)
    {
        var file = $"LeonHorner.LegendOfCat-{version}-{type.ToLowerInvariant()}.nupkg";
        return new VelopackAsset
        {
            PackageId = "LeonHorner.LegendOfCat",
            Version = SemanticVersion.Parse(version),
            FileName = file,
            Type = Enum.Parse<VelopackAssetType>(type),
            Size = Content(file).Length,
            SHA1 = Convert.ToHexString(SHA1.HashData(Content(file))),
            SHA256 = Convert.ToHexString(SHA256.HashData(Content(file)))
        };
    }
    static IEnumerable<VelopackAsset> Assets(Release release) =>
        release.HasDelta ? [Asset(release.Version, "Full"), Asset(release.Version, "Delta")] : [Asset(release.Version, "Full")];

    // Pages the list like the GitHub API: 30 entries by default, at most 100.
    public Task<string> DownloadString(string url, IDictionary<string, string>? headers = null, double timeout = 30)
    {
        var query = new Uri(url).Query.TrimStart('?').Split('&').Select(part => part.Split('=')).ToDictionary(part => part[0], part => int.Parse(part[1]));
        int size = Math.Min(query.GetValueOrDefault("per_page", 30), 100), page = query.GetValueOrDefault("page", 1);
        return Task.FromResult(JsonSerializer.Serialize(releases.Select((release, index) => new
        {
            name = "v" + release.Version,
            tag_name = "v" + release.Version,
            prerelease = release.Version.Contains("-beta."),
            published_at = new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc).AddDays(-index),
            assets = Assets(release).Select(asset => asset.FileName).Concat(release.HasFeed ? ["releases.win.json"] : [])
                .Select(file => new { name = file, browser_download_url = $"https://unused.invalid/{release.Version}/{file}" })
        }).Skip((page - 1) * size).Take(size)));
    }

    public Task<byte[]> DownloadBytes(string url, IDictionary<string, string>? headers = null, double timeout = 30)
    {
        var release = releases.Single(release => url == $"https://unused.invalid/{release.Version}/releases.win.json");
        Feeds++;
        return Task.FromResult(JsonSerializer.SerializeToUtf8Bytes(new
        {
            Assets = Assets(release).Select(asset => new
            {
                asset.PackageId,
                Version = asset.Version.ToString(),
                Type = asset.Type.ToString(),
                asset.FileName,
                asset.SHA1,
                asset.SHA256,
                asset.Size
            })
        }));
    }

    public Task DownloadFile(string url, string targetFile, Action<int> progress,
        IDictionary<string, string>? headers = null, double timeout = 30, CancellationToken cancelToken = default)
    {
        var file = url[(url.LastIndexOf('/') + 1)..];
        lock (Packages) Packages.Add(file);
        return File.WriteAllBytesAsync(targetFile, Content(file), cancelToken);
    }
}
