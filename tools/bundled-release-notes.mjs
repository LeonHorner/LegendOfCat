import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { downloadNotes } from './release-notes.mjs';

// The installed game reads this file from <Player>_Data/StreamingAssets. The
// same document travels from release planning to Unity, packaging and publication.
export const BUNDLED_NOTES_FILE = 'release-notes.json';
export const RELEASE_TAG_URL = 'https://github.com/LeonHorner/LegendOfCat/releases/tag/';
const RELEASE_VERSION = /^[0-9]+\.[0-9]+\.[0-9]+(?:-beta\.[1-9][0-9]*)?$/;
const MAX_NOTES_LENGTH = 1024 * 1024;

export function bundledReleaseNotes(version, notes) {
  if (typeof version !== 'string' || !RELEASE_VERSION.test(version))
    throw new Error('Bundled release notes require a stable or beta version, got: ' + version);
  if (typeof notes !== 'string' || notes.trim() === '')
    throw new Error('Generated release notes are empty for ' + version);
  if (notes.length > MAX_NOTES_LENGTH)
    throw new Error('Generated release notes are unexpectedly large for ' + version);
  const tag = 'v' + version;
  return { schemaVersion: 0, version, tag, url: RELEASE_TAG_URL + tag, notes };
}

export function validateBundledReleaseNotes(data, version) {
  if (!data || typeof data !== 'object' || Array.isArray(data))
    throw new Error('Bundled release notes must be a JSON object.');
  const expected = bundledReleaseNotes(version, data.notes);
  for (const key of Object.keys(expected)) {
    if (data[key] !== expected[key])
      throw new Error(`Bundled release notes field "${key}" does not match release ${version}.`);
  }
  return data;
}

export function readBundledReleaseNotes(file, version) {
  return validateBundledReleaseNotes(JSON.parse(readFileSync(file, 'utf8')), version);
}

export function writeBundledReleaseNotes(file, version, notes) {
  const data = bundledReleaseNotes(version, notes);
  mkdirSync(dirname(resolve(file)), { recursive: true });
  writeFileSync(file, JSON.stringify(data, null, 2) + '\n', 'utf8');
  return data;
}

// Packaged copies must be byte-for-byte equivalent in content to the planned notes.
export function verifyPackagedReleaseNotes(packagedFile, version, plannedFile) {
  const packaged = readBundledReleaseNotes(packagedFile, version);
  if (plannedFile) {
    const planned = readBundledReleaseNotes(plannedFile, version);
    if (packaged.notes !== planned.notes)
      throw new Error('Packaged release notes differ from the planned release notes.');
  }
  return packaged;
}

// Completes the notes of the release plan before the build, so the game, its packages and the
// GitHub release all contain the same text.
export function planReleaseNotes(directory, version) {
  const file = join(directory, 'release-notes.md');
  const changelog = readFileSync(file, 'utf8').trim();
  if (!changelog) throw new Error('Generated release notes are empty for ' + version);
  const notes = downloadNotes('v' + version) + '\n\n' + changelog;
  writeBundledReleaseNotes(join(directory, BUNDLED_NOTES_FILE), version, notes);
  writeFileSync(file, notes, 'utf8');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [command, file, version, planned] = process.argv.slice(2);
  if (command === 'plan' && file && version) {
    planReleaseNotes(file, version);
    console.log('Release notes for ' + version + ' are complete.');
  } else if (command === 'verify' && file && version) {
    verifyPackagedReleaseNotes(file, version, planned);
    console.log('Bundled release notes match ' + version + '.');
  } else {
    console.error('Usage: node tools/bundled-release-notes.mjs plan <directory> <version> | verify <packaged-file> <version> [planned-file]');
    process.exit(2);
  }
}
