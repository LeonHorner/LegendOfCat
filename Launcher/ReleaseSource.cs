using Velopack;
using Velopack.Logging;
using Velopack.Sources;

// Velopack applies every Delta between the installed and the target version. Betas and stable
// versions have separate predecessors, so keep only the Deltas that really follow each other.
sealed class ReleaseSource(string repository, bool betaUpdates, IFileDownloader downloader)
    : GithubSource(repository, null, betaUpdates, downloader)
{
    public override async Task<VelopackAssetFeed> GetReleaseFeed(IVelopackLogger logger, string? appId, string channel,
        Guid? stagingId = null, VelopackAsset? latestLocalRelease = null)
    {
        var feed = await base.GetReleaseFeed(logger, appId, channel, stagingId, latestLocalRelease).ConfigureAwait(false);
        var chain = DeltaChain(feed.Assets, latestLocalRelease?.Version);
        return new VelopackAssetFeed {
            Assets = feed.Assets.Where(asset => asset.Type != VelopackAssetType.Delta || chain.Contains(asset.Version)).ToArray()
        };
    }

    // Walks back from the newest version to the installed one. An incomplete chain is empty: the full package is used.
    // tools/delta-release.mjs selects the same predecessors when it builds the Deltas.
    static HashSet<SemanticVersion> DeltaChain(VelopackAsset[] assets, SemanticVersion? installed)
    {
        var versions = assets.Where(asset => asset.Type == VelopackAssetType.Full).Select(asset => asset.Version).ToArray();
        var deltas = assets.Where(asset => asset.Type == VelopackAssetType.Delta).Select(asset => asset.Version).ToHashSet();
        var chain = new HashSet<SemanticVersion>();
        var version = versions.Max();
        while (installed != null && version != null && version > installed && deltas.Contains(version)) {
            chain.Add(version);
            // A stable version is built on the previous stable version, a beta on the previous version of either kind.
            version = versions.Where(other => other < version && (version.IsPrerelease || !other.IsPrerelease)).Max();
        }
        return version == installed ? chain : [];
    }
}
