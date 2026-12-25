import { planBeta, releaseChannel } from './beta-release.mjs';
import { runSnapshotRelease } from './release-snapshot.mjs';
import { writeBundledReleaseNotes } from './bundled-release-notes.mjs';
import { releaseDate } from './release-changelog.mjs';
import { appendFileSync } from 'node:fs';

// Fix the changelog date once so the published notes equal the bundled notes.
process.env.RELEASE_DATE = releaseDate(process.env);
const result = releaseChannel(process.env) === 'beta'
  ? await planBeta() : await runSnapshotRelease({ dryRun: true });
const version = result ? result.nextRelease.version : '';
const notesFile = process.env.RELEASE_NOTES_OUTPUT || 'artifacts/release-notes/release-notes.json';
if (version) writeBundledReleaseNotes(notesFile, version, result.nextRelease.notes);
if (process.env.GITHUB_OUTPUT)
  appendFileSync(process.env.GITHUB_OUTPUT, `version=${version}\ndate=${process.env.RELEASE_DATE}\n`);
console.log(version ? `Planned release: ${version} (${process.env.RELEASE_DATE}); notes written to ${notesFile}` : 'No releasable changes.');
