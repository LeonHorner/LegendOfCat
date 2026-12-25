using System.Text.Json;
using System.Text.Json.Serialization;
using Velopack;
using Velopack.Logging;
using Velopack.Sources;

// Velopack's GithubSource reads only the ten newest GitHub Releases, so ten betas would hide the
// latest stable version. This source reads the list back to the installed version. It also keeps only
// Deltas that really follow each other, because betas and stable versions have separate predecessors.
sealed class ReleaseSource(string repository, bool betaUpdates, IFileDownloader downloader)
    : GithubSource(repository, null, betaUpdates, downloader)
{
    // Velopack's default for MaximumDeltasBeforeFallback: a longer chain downloads the full package.
    const int MaxDeltas = 10;
    const int PageSize = 100;

    // GetReleaseFeed of the base class calls GetReleases without these values.
    string feedName = "";
    SemanticVersion? installed;

    sealed class TaggedRelease : GithubRelease
    {
        [JsonPropertyName("tag_name")] public string TagName { get; set; } = "";
        [JsonIgnore] public SemanticVersion Version => SemanticVersion.Parse(TagName.TrimStart('v'));
    }

    public override async Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string? appId, string channel,
        Guid? stagingId = null, VelopackAsset? latestLocalRelease = null)
    {
        feedName = $"releases.{channel}.json";
        installed = latestLocalRelease?.Version;
        var feed = await base.GetReleaseFeed(logger, appId, channel, stagingId, latestLocalRelease).ConfigureAwait(false);
        var versions = feed.Assets.Where(asset => asset.Type == VelopackAssetType.Full).Select(asset => asset.Version).ToArray();
        var deltas = feed.Assets.Where(asset => asset.Type == VelopackAssetType.Delta).Select(asset => asset.Version).ToHashSet();
        // Without a Delta for every step from the installed version, the full package is used.
        if (versions.Contains(installed) && versions.All(version => version <= installed || deltas.Contains(version))) return feed;
        return new VelopackAssetFeed { Assets = feed.Assets.Where(asset => asset.Type != VelopackAssetType.Delta).ToArray() };
    }

    // Returns the newest version and the predecessors that its Deltas are built on, back to the installed version.
    protected override async Task<GithubRelease[]> GetReleases(bool includePrereleases)
    {
        var releases = await ReadReleases(includePrereleases).ConfigureAwait(false);
        var chain = new List<GithubRelease>();
        for (var release = releases.MaxBy(release => release.Version); release != null; release = Predecessor(releases, release.Version))
        {
            chain.Add(release);
            if (installed == null || release.Version <= installed) break;
        }
        // Each release costs one more download. Only the newest one matters when its Deltas would not be used.
        return chain.Count > MaxDeltas + 1 ? [chain[0]] : [.. chain];
    }

    async Task<List<TaggedRelease>> ReadReleases(bool includePrereleases)
    {
        var releases = new List<TaggedRelease>();
        for (var page = 1; ; page++)
        {
            var url = new Uri(GetApiBaseUrl(RepoUri), $"repos{RepoUri.AbsolutePath}/releases?per_page={PageSize}&page={page}");
            var json = await Downloader.DownloadString(url.ToString(), GetRequestHeaders("application/vnd.github.v3+json")).ConfigureAwait(false);
            var batch = JsonSerializer.Deserialize<TaggedRelease[]>(json) ?? [];
            releases.AddRange(batch.Where(release => UpdatePolicy.IsPublishedVersion(release.TagName) &&
                UpdatePolicy.IsOfferedRelease(draft: false, release.Prerelease, includePrereleases) &&
                release.Assets.Any(asset => asset.Name == feedName)));
            // GitHub lists the newest releases first.
            if (batch.Length < PageSize || releases.Any(release => installed == null || release.Version <= installed)) return releases;
        }
    }

    // A stable version is built on the previous stable version, a beta on the previous version of either kind.
    // tools/delta-release.mjs selects the same predecessors when it builds the Deltas.
    static TaggedRelease? Predecessor(List<TaggedRelease> releases, SemanticVersion version) =>
        releases.Where(other => other.Version < version && (version.IsPrerelease || !other.Version.IsPrerelease))
            .MaxBy(other => other.Version);
}
