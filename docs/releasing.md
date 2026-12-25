# Releasing and updates

Maintainer documentation. Do not trigger or publish a release without an explicit user request. See [Development](development.md) for merge preparation.

## Release
Configure GitHub Actions secrets `UNITY_EMAIL` and `UNITY_PASSWORD` for Unity Personal account activation in GameCI. No machine-bound `UNITY_LICENSE` file is required or passed to the workflows. GameCI uses account activation when only these credentials are provided. Ensure each CI job releases its temporary Unity activation normally; do not suppress activation or license return.
Run **Actions > Release** manually on `main` only after explicit authorization. Each job checks out the dispatched commit. semantic-release calculates the version and release notes from Conventional Commits and tags reachable from the dispatched commit. A temporary local remote pins its main branch to that commit for planning and publication; the GitHub publisher uploads the staged assets. The `allow_minor` input defaults to true and `allow_major` defaults to false. Patch releases are always allowed; an unapproved minor or major fails before Unity tests and builds. Version input and automatic downgrades are not supported. Before publishing, the version and release commit are checked against the validated snapshot. Later merges to main do not change the release: builds, notes and the tag remain tied to the dispatched commit, and later commits remain eligible for a subsequent release. A narrow adapter atomically creates the version tag through GitHub and verifies its target before publication. An existing release or tag, changed version, failed verification or invalid approval stops the run. The adapter never overwrites an existing tag or release.

### Release channels

The `channel` input selects what the run publishes. Both channels use the same commit rules, minor/major approvals, tests, builds and verification.

- **`stable`** (default) publishes `vX.Y.Z` as the latest GitHub Release.
- **`beta`** publishes the next stable version as a GitHub pre-release `vX.Y.Z-beta.N`. `N` counts up per base version. The pre-release is never "latest", so the README download links stay on the stable version.

Beta tags do not change stable versioning: the next stable release keeps its calculated version, and its notes list all changes since the last stable release. A commit can be published as a beta only once. `tools/beta-release.mjs` derives the beta version and notes from the semantic-release dry run.

Any number of betas can follow a stable release. Velopack's own GitHub source reads only the ten newest releases, so `Launcher/ReleaseSource.cs` replaces that query and reads the release list back to the installed version. Versions up to v0.8.0 still have the old query: when ten or more betas follow a stable release, those players do not find it and are offered the next stable release once it is published.

Each release carries at most one Delta. A stable version builds on the previous stable version, so players without betas keep small updates. A beta builds on the newest earlier release, stable or beta. `tools/delta-release.mjs` selects these predecessors, and `Launcher/ReleaseSource.cs` follows the same chain: updates from stable to beta and between betas use Deltas. The full package is downloaded when no complete chain exists, which includes every update from a beta to a stable version, chains across a release whose Delta was omitted, and chains of more than ten Deltas, which is Velopack's limit.

Decision (2026-12-23): players opt in to betas under **Settings > Versions & updates > Beta updates**, which is off by default. When a player turns it off while a beta is installed, the beta stays installed until a newer stable version is available. Rationale: downgrades are not supported, and an older version may not be able to read newer save data.

Breaking headers such as `feat!:`, `fix!:`, and `fix(api)!:` or exact uppercase footers `BREAKING CHANGE:` and `BREAKING-CHANGE:` calculate a major release. Lowercase or mixed-case footer text does not. Inspect an unexpected major before authorizing it. Docs/chore/test alone produce no release. Tags are the version source; no bot version commits are made.

Unity EditMode tests and Windows/Linux builds run after planning. Packaging retains the launcher, smoke checks, installers, feeds and Delta verification. Publication waits for all required jobs. Linux startup uses Xvfb; this is not a graphical installation test.

### Bundled release notes

Each package contains the installed version's own release notes, so Versions & Updates shows them on a first launch without internet access.

1. **Plan.** `npm run release:plan` fixes the changelog date (`RELEASE_DATE`, UTC, exposed as the `date` output), runs the semantic-release dry run on the dispatched commit and writes the generated notes to `artifacts/release-notes/release-notes.json`. The workflow keeps them as the `bundled-release-notes` artifact. The format is `{ "schemaVersion": 0, "version": "1.2.3", "tag": "v1.2.3", "url": "https://github.com/LeonHorner/LegendOfCat/releases/tag/v1.2.3", "notes": "<complete release body>" }`. Generation fails on empty notes or a version other than `X.Y.Z` and `X.Y.Z-beta.N`.
2. **Build.** Unity receives `-releaseNotes release-notes/release-notes.json`. `BuildGame.Build` rejects notes for another version, tag or URL before building and afterwards writes them to `<Player>_Data/StreamingAssets/release-notes.json`, read-only installed content. Pull-request validation builds pass no notes and therefore ship none.
3. **Package.** Before Velopack packaging, `node tools/bundled-release-notes.mjs verify` checks that each player contains exactly the planned notes for the planned version.
4. **Publish.** The publish job passes `RELEASE_DATE` and `PLANNED_NOTES`. The `tools/bundled-release-notes.mjs` semantic-release step runs after note generation and before the tag or GitHub Release exist. If the regenerated notes differ from the bundled notes in any way, publication stops untagged; inspect before recovery. The GitHub Release body, download links and metadata are unchanged.

`tools/bundled-release-notes.test.mjs` and `tools/release-integration.test.mjs` cover the format, the package check and a real plan/publish cycle across a changed UTC day.

### Interrupted release recovery

semantic-release treats an existing reachable version tag as a release boundary, even if publication failed. Do not blindly rerun or move/delete a tag. Inspect the original run, tag target, GitHub Release, uploaded assets and feeds, and preserve the original artifacts. Determine a manual recovery with explicit authorization; do not publish incomplete assets or overwrite a release. A rerun uses the original workflow commit, not later fixes. Builds remain unsigned until signing is configured.

## Public download assets

The release workflow first lets Velopack create its normal Windows/Linux packages. After
both platform builds and packaging succeed, `tools/release-assets.mjs` verifies the
`releases.win.json` and `releases.linux.json` feeds against their original referenced
`.nupkg` files, then stages the public release assets separately.

The three fixed player-facing asset names are:

- `LegendOfCat-Windows-Installer.exe` (the Velopack `*-Setup.exe` payload, renamed)
- `LegendOfCat-Windows-Portable.zip` (optional, not a self-contained save-data folder)
- `LegendOfCat-Linux-x86_64.AppImage` (the original Velopack AppImage, renamed)

The `LeonHorner.LegendOfCat` package ID, the `releases.*.json` feed contents,
all referenced `.nupkg` files and updater channels `win`/`linux` stay unchanged.
The `assets.*.json` upload manifests (only needed for Velopack deployment commands)
and legacy Squirrel `RELEASES` files are not attached to GitHub Releases.
Do not remove the feed files or `.nupkg` packages: `GithubSource` needs them for updates.
The staging script fails closed on missing, inconsistent or duplicate publish assets.
The packaging outputs themselves are not renamed or rewritten.


## Delta packages and publication gate

The **manually triggered** Release workflow uses the pinned Velopack CLI (v1.2.161)
and a separate packaging job for each channel (`win`, `linux`).

1. `node tools/delta-release.mjs prepare <channel> <target-version> <output-dir>`
   asks GitHub for the latest *stable published release*, or for a beta the newest earlier
   published release of either kind. Without a predecessor it deliberately uses full-only
   mode. Otherwise, it checks that the predecessor tag is older, both channel feed and correct full archive
   exist, downloads them by exact name, and verifies the archive size/SHA-1
   against that release's feed. A missing/incorrect asset, download problem or
   checksum error aborts the job rather than silently disabling Delta generation.
2. `dotnet vpk pack --delta BestSpeed` builds a new full archive and a Delta
   using the predecessor package in the same output directory.
3. `node tools/delta-release.mjs finalize ...` validates the new feed and
   its full/Delta SHA-1, optional SHA-256 and size, applies the new Delta to the downloaded
   previous full archive using `dotnet vpk delta patch`, and checks that the
   reconstructed new full archive has the same **SHA-256** as the built full
   archive. Missing or invalid Deltas block release publication, with one exception:
   a Delta that exceeds the updater's decoding window is omitted (see the decision below).
4. A Delta is published only when it uses **at most 90%** of the new full
   package's size (at least 10% bandwidth savings). An oversized *verified*
   Delta is omitted, leaving a usable full-only release. A broken Delta never
   silently falls back. Previous version packages are removed from staging.
5. The public `releases.<channel>.json` is restricted to the exact new-version
   full and optional Delta. `tools/release-assets.mjs` independently verifies
   filenames, package ID, version, type, SHA-1, optional SHA-256 and byte size before publication.
   Output contains exactly the public player downloads and new packages/feeds.
   Package verification and Unity tests/Windows/Linux builds must all pass
   before any release becomes visible.

Decision (2026-12-23): when `vpk delta patch` rejects a Delta because its zstd window is
larger than the decoder allows, the release is published full-only for that channel and
the workflow summary states the reason. Rationale: Velopack sizes the decoding window
from the previous version of a file, both in the CLI and in the installed updater, so
players could not apply a Delta for a file that outgrew this window. Every other patch
error or checksum mismatch still blocks publication.

In `Prepare merge`, `PR preflight` runs the Delta feed and contract tests
(`tools/delta-release.test.mjs`). Real end-to-end Delta generation and SHA-256
reconstruction against the newly built packages run in `.github/workflows/release.yml`
before any release is published.

GitHub's `GithubSource` can discover Deltas across tagged releases; each
GitHub Release includes only its own version's full and optional Delta.
The updater decides between Delta chains and full-package downloads.
A first update on Linux normally downloads the full package because an AppImage
installation does not have an existing local full-package Delta base.
The workflow reports package sizes and estimated bandwidth savings, not actual
runtime download savings. Real graphical N→N+1 and skipped-version updates must
still be tested separately on Windows and Linux as described in
[release test runbook](release-test.md). The maintainer's successful
Windows v0.1.0→v0.2.0 test used the old full-only system and is not Delta evidence.


README links target `/releases/latest/download/<fixed-asset-name>`, while each release
description links to the exact release tag and puts the downloads above the changelog.
The README direct links will not resolve against v0.2.0, which still uses Velopack's
original names: coordinate merging the README change with the next separately authorized
release; do not claim new links are live until that release is available.

## Updates
Launcher/ is a self-contained C# launcher using Velopack.
The package entry opens the Unity start menu immediately without a launcher window.
Play opens a test view; Settings contains the future Language option and Versions & Updates.
The updater checks public GitHub Releases in the background. Each new available version
prompts once with Update now / Later; Later persists across restarts and leaves a Settings badge.
Versions & Updates shows the release history and release notes, with one View on GitHub button that opens https://github.com/LeonHorner/LegendOfCat/releases. Older versions cannot be installed.

Release history is offline-first. At startup the game shows, without waiting for the network, the last successfully fetched GitHub history (`release-history.json`) merged with the installed version's bundled notes. Entries are deduplicated by version (`v1.2.3` equals `1.2.3`; GitHub's copy wins), sorted newest first and limited to 100. A successful **complete** paginated GitHub response replaces the snapshot atomically; the launcher sends nothing for timeouts, rate limits, malformed responses or failed pages, and an empty or invalid list never replaces the saved snapshot. The history is refreshed only by the launcher's existing update check: once at game start and when the player chooses Check for updates or Retry. Opening the page or a timer never triggers a request. The page does not label where entries came from; the newest successful fetch simply replaces the list. Editor, preview and development builds bundle no notes and show no invented entries. The update check and its warnings are independent of this history.
Only the latest newer compatible version can be installed. Pre-releases are excluded from the update check and the release history unless the player turns on Beta updates; then the newest beta or stable version is offered. The setting exists from the first stable release after v0.8.0; earlier versions only find stable releases.
Downloads show progress while Unity remains open. Once ready, Unity exits and the background
helper waits for both game and package entry to exit, installs the update and restarts the game.
Network/download failures leave the current game playable with Retry / Later. Settings and
update diagnostics are stored under Application.persistentDataPath; incomplete installation
attempts show a warning on the next successful game start.
Editor/uninstalled builds and the internal Unity executable launched without the package entry
do not offer installation. Use the normal installed shortcut or AppImage for updates.
## User data and install paths

Unity's release builds set company name `LeonHorner` and product name `LegendOfCat`.
Current menu/update state is stored under `Application.persistentDataPath`:

- Windows: `%USERPROFILE%\AppData\LocalLow\LeonHorner\LegendOfCat\`
- Linux: `~/.config/unity3d/LeonHorner/LegendOfCat/` (or below
  `$XDG_CONFIG_HOME/unity3d/LeonHorner/LegendOfCat/` when set)

`menu-settings.json` stores versioned menu/update reminder settings.
`release-history.json` caches the last successful release history for offline use
(see [the cache format](data-migrations.md#release-history-cache)); it never touches settings or saves.
`updates.log` and `update-pending.txt` support update diagnostics and recovery;
versioned settings backups may also exist. Gameplay saves/editable levels are **not yet
implemented**; when added, they must use this persistent-data directory and the
[storage migration contract](data-migrations.md). Preview builds use a separate product
directory to avoid overwriting release data.

Windows installs to `%LOCALAPPDATA%\LeonHorner.LegendOfCat\` by default
(per-user Velopack installation). On Linux, users choose where to keep the
self-updating AppImage. The Windows portable ZIP still stores settings in the
standard Unity directory, not next to the portable executable. Updates replace
application files, not this separate user data. Do not change the Unity
company/product names just to change the public installer filenames.

Menu settings use a versioned format with backup-before-migration and atomic writes. The
[persistent data contract](data-migrations.md) governs future settings, save and level formats.
Keep update packages and feeds attached to releases. Old Java builds cannot self-update to this project.
Actual installation and N -> N+1 updates on Windows/Linux still require verification before promoting releases to players.
Follow [the first release test runbook](release-test.md) and record both platforms' actual results.

## Setup status
Unity Personal account credentials (`UNITY_EMAIL`, `UNITY_PASSWORD`) are configured. The old `UNITY_LICENSE` secret is unused and may be removed after successful account-only CI validation. The setup PR tracks final Windows/Linux validation.
Ready PRs automatically trigger Prepare merge checks; Draft PRs skip them. Release remains separately and manually triggered.
Release tooling audit reports transitive braces/micromatch and npm/ip-address advisories even with current direct dependencies. Recheck before the first release.

## Asset provenance

Third-party components retain their own licenses. Record origins and human creative decisions in [ASSETS.md](../ASSETS.md). AI provenance does not guarantee copyright protection.
