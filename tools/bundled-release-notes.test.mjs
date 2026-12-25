import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import {
  bundledReleaseNotes, prepare, readBundledReleaseNotes, validateBundledReleaseNotes,
  verifyPackagedReleaseNotes, writeBundledReleaseNotes
} from './bundled-release-notes.mjs';
import { releaseDate } from './release-changelog.mjs';
import config from '../release.config.js';

// Realistic semantic-release output: download links, version heading and BREAKING CHANGES.
const NOTES = [
  '## Download LegendOfCat',
  '',
  '- **Windows x64 (installer):** [Download Installer.exe](https://github.com/LeonHorner/LegendOfCat/releases/download/v1.0.0/LegendOfCat-Windows-Installer.exe)',
  '',
  '## [1.0.0](https://github.com/LeonHorner/LegendOfCat/compare/v0.9.0...v1.0.0) (2026-12-05)',
  '',
  '### ⚠ BREAKING CHANGES',
  '',
  '* **saves:** older campaign saves must be migrated',
  '',
  '### Features',
  '',
  '* show the installed release notes offline ([#99](https://github.com/LeonHorner/LegendOfCat/issues/99)) ([abcdef1](https://github.com/LeonHorner/LegendOfCat/commit/abcdef1))'
].join('\n');

function scratch() { return mkdtempSync(join(tmpdir(), 'loc-bundled-notes-')); }

test('bundled notes describe exactly one release with its canonical GitHub page', () => {
  assert.deepEqual(bundledReleaseNotes('1.0.0', NOTES), {
    schemaVersion: 0, version: '1.0.0', tag: 'v1.0.0',
    url: 'https://github.com/LeonHorner/LegendOfCat/releases/tag/v1.0.0', notes: NOTES
  });
  assert.equal(bundledReleaseNotes('1.0.0-beta.2', NOTES).url,
    'https://github.com/LeonHorner/LegendOfCat/releases/tag/v1.0.0-beta.2');
  for (const version of ['', 'v1.0.0', '1.0', '1.0.0-beta', '1.0.0-beta.0', '1.0.0-rc.1', '0.0.0-preview', '1.0.0 (preview example)', undefined])
    assert.throws(() => bundledReleaseNotes(version, NOTES), /stable or beta version/);
  for (const notes of ['', '   \n', undefined, 42])
    assert.throws(() => bundledReleaseNotes('1.0.0', notes), /empty/);
});

test('validation rejects documents for another version, tag, URL or schema', () => {
  const good = bundledReleaseNotes('1.0.0', NOTES);
  assert.equal(validateBundledReleaseNotes({ ...good }, '1.0.0').notes, NOTES);
  assert.throws(() => validateBundledReleaseNotes(good, '1.0.1'), /version/);
  assert.throws(() => validateBundledReleaseNotes({ ...good, tag: 'v1.0.1' }, '1.0.0'), /tag/);
  assert.throws(() => validateBundledReleaseNotes({ ...good, url: 'https://example.org/v1.0.0' }, '1.0.0'), /url/);
  assert.throws(() => validateBundledReleaseNotes({ ...good, schemaVersion: 1 }, '1.0.0'), /schemaVersion/);
  assert.throws(() => validateBundledReleaseNotes(null, '1.0.0'), /object/);
  assert.throws(() => validateBundledReleaseNotes([good], '1.0.0'), /object/);
});

test('written notes round-trip and packaged copies must match the planned notes', () => {
  const dir = scratch();
  try {
    const planned = join(dir, 'planned', 'release-notes.json');
    const packaged = join(dir, 'LegendOfCat_Data', 'StreamingAssets', 'release-notes.json');
    writeBundledReleaseNotes(planned, '1.0.0', NOTES);
    assert.equal(readBundledReleaseNotes(planned, '1.0.0').notes, NOTES);
    writeBundledReleaseNotes(packaged, '1.0.0', NOTES);
    assert.equal(verifyPackagedReleaseNotes(packaged, '1.0.0', planned).tag, 'v1.0.0');
    writeBundledReleaseNotes(packaged, '1.0.0', NOTES + '\n* an unplanned change');
    assert.throws(() => verifyPackagedReleaseNotes(packaged, '1.0.0', planned), /differ/);
    assert.throws(() => verifyPackagedReleaseNotes(planned, '1.0.1'), /version/);
    writeFileSync(packaged, '{"schemaVersion":0,');
    assert.throws(() => verifyPackagedReleaseNotes(packaged, '1.0.0'), SyntaxError);
  } finally { rmSync(dir, { recursive: true, force: true }); }
});

test('the command-line verifier fails for a mismatched package', () => {
  const dir = scratch();
  try {
    const file = join(dir, 'release-notes.json');
    writeBundledReleaseNotes(file, '1.0.0', NOTES);
    const cli = resolve('tools/bundled-release-notes.mjs');
    assert.match(execFileSync(process.execPath, [cli, 'verify', file, '1.0.0', file], { encoding: 'utf8' }), /match 1\.0\.0/);
    assert.throws(() => execFileSync(process.execPath, [cli, 'verify', file, '1.0.1'], { stdio: 'pipe' }));
  } finally { rmSync(dir, { recursive: true, force: true }); }
});

test('publication refuses missing or different planned notes and skips dry runs', () => {
  const dir = scratch();
  try {
    const file = join(dir, 'release-notes.json');
    writeBundledReleaseNotes(file, '1.0.0', NOTES);
    const nextRelease = { version: '1.0.0', notes: NOTES };
    prepare({}, { nextRelease, env: { PLANNED_NOTES: file }, options: {} });
    prepare({}, { nextRelease, env: {}, options: { dryRun: true } });
    assert.throws(() => prepare({}, { nextRelease, env: {}, options: {} }), /PLANNED_NOTES/);
    assert.throws(() => prepare({}, { nextRelease: { ...nextRelease, notes: NOTES.replace('2026-12-05', '2026-12-06') }, env: { PLANNED_NOTES: file }, options: {} }), /differ/);
    assert.throws(() => prepare({}, { nextRelease: { ...nextRelease, version: '1.0.1' }, env: { PLANNED_NOTES: file }, options: {} }), /version/);
  } finally { rmSync(dir, { recursive: true, force: true }); }
});

test('the release date is fixed by planning and validated', () => {
  assert.equal(releaseDate({ RELEASE_DATE: '2026-12-05' }), '2026-12-05');
  assert.match(releaseDate({}), /^\d{4}-\d{2}-\d{2}$/);
  assert.throws(() => releaseDate({ RELEASE_DATE: '05.12.2026' }), /RELEASE_DATE/);
});

test('the notes check runs after note generation and before the GitHub release', () => {
  const names = config.plugins.map(plugin => Array.isArray(plugin) ? plugin[0] : plugin);
  const check = names.indexOf('./tools/bundled-release-notes.mjs');
  assert.ok(check > names.indexOf('./tools/release-changelog.mjs'));
  assert.ok(check < names.indexOf('./tools/release-github.mjs'));
});
