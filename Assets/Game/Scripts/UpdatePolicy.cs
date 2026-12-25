using System;
using System.Text.RegularExpressions;

// Shared by Unity and the updater so UI and installation use the same rules.
public static class UpdatePolicy
{
    static readonly Regex PublishedVersion = new Regex(
        @"^v?(?<core>[0-9]+\.[0-9]+\.[0-9]+)(?:-beta\.(?<beta>[1-9][0-9]*))?$", RegexOptions.CultureInvariant);

    public static bool IsOfferedRelease(bool draft, bool prerelease, bool betaUpdates) =>
        !draft && (betaUpdates || !prerelease);

    // Accepts "1.2.3" and "1.2.3-beta.4", each with an optional "v". A stable version follows all of its betas.
    static bool TryParse(string version, out Version core, out int beta)
    {
        core = new Version();
        beta = int.MaxValue;
        var match = PublishedVersion.Match(version ?? "");
        if (!match.Success || !Version.TryParse(match.Groups["core"].Value, out var parsed)) return false;
        core = parsed;
        return !match.Groups["beta"].Success || int.TryParse(match.Groups["beta"].Value, out beta);
    }

    public static bool IsPublishedVersion(string version) => TryParse(version, out _, out _);

    public static bool IsBetaVersion(string version) => TryParse(version, out _, out int beta) && beta != int.MaxValue;

    // Only for published versions; anything else sorts first.
    public static int CompareVersions(string left, string right)
    {
        bool leftValid = TryParse(left, out var leftCore, out int leftBeta);
        bool rightValid = TryParse(right, out var rightCore, out int rightBeta);
        if (!leftValid || !rightValid) return leftValid.CompareTo(rightValid);
        int order = leftCore.CompareTo(rightCore);
        return order != 0 ? order : leftBeta.CompareTo(rightBeta);
    }

    // Never offers a downgrade: an installed beta stays until a newer version is published.
    public static bool IsNewerVersion(string candidate, string installed, bool betaUpdates) =>
        IsPublishedVersion(candidate) && IsPublishedVersion(installed) &&
        (betaUpdates || !IsBetaVersion(candidate)) && CompareVersions(candidate, installed) > 0;

    public const string CheckCommand = "check";
    public const string CheckBetaCommand = "check-beta";

    public static bool ShouldOffer(string available, string lastOffered)
        => !string.IsNullOrEmpty(available) && available != lastOffered;

    public const string ReleasesPageUrl = "https://github.com/LeonHorner/LegendOfCat/releases";

    public static bool IsReleaseUrl(string url) => url != null &&
        url.StartsWith("https://github.com/LeonHorner/LegendOfCat/releases/", StringComparison.Ordinal);
}
