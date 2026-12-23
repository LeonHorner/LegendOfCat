import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { execFileSync } from 'node:child_process';
import config from '../release.config.js';
import { MAX_BETAS, nextBetaVersion, planBeta, publishBeta, releaseChannel } from './beta-release.mjs';
import { readBundledReleaseNotes, writeBundledReleaseNotes } from './bundled-release-notes.mjs';
import { runSnapshotRelease } from './release-snapshot.mjs';

const analyzer = config.plugins.find(plugin => plugin[0] === '@semantic-release/commit-analyzer');
const [changelog, changelogOptions] = config.plugins.find(plugin => plugin[0] === './tools/release-changelog.mjs');
// The production plugins that need neither GitHub nor staged packages.
const options = {
  branches: ['main'], tagFormat: 'v${version}',
  plugins: [analyzer, resolve('tools/release-approval.mjs'), resolve('tools/release-notes.mjs'),
    [resolve(changelog), changelogOptions]]
};

function git(cwd, ...args) {
  return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
}
function commit(cwd, message) {
  git(cwd, 'commit', '--allow-empty', '-m', message);
  return git(cwd, 'rev-parse', 'HEAD');
}
async function repository(run) {
  const cwd = mkdtempSync(join(tmpdir(), 'loc-beta-'));
  try {
    git(cwd, 'init', '-b', 'main');
    git(cwd, 'config', 'user.name', 'Test');
    git(cwd, 'config', 'user.email', 'test@example.invalid');
    commit(cwd, 'chore: baseline');
    git(cwd, 'tag', 'v0.8.0');
    await run(cwd);
  } finally { rmSync(cwd, { recursive: true, force: true }); }
}
function environment(sha, extra = {}) {
  const env = { ...process.env, CI: 'true', GITHUB_ACTIONS: 'true', GITHUB_EVENT_NAME: 'push',
    GITHUB_REF: 'refs/heads/main', GITHUB_SHA: sha, RELEASE_DATE: '2026-12-23', ...extra };
  delete env.GITHUB_TOKEN; delete env.GH_TOKEN;
  return env;
}
const plan = (cwd, extra) => planBeta({ cwd, env: environment(git(cwd, 'rev-parse', 'HEAD'), extra), options });

test('the release channel is stable unless beta is chosen, and unknown channels fail', () => {
  assert.equal(releaseChannel({}), 'stable');
  assert.equal(releaseChannel({ RELEASE_CHANNEL: 'stable' }), 'stable');
  assert.equal(releaseChannel({ RELEASE_CHANNEL: 'beta' }), 'beta');
  for (const value of ['Beta', 'nightly', ' beta'])
    assert.throws(() => releaseChannel({ RELEASE_CHANNEL: value }), /channel/);
});

test('beta numbers count up numerically per base version', () => {
  const next = (tags, headTags = []) => nextBetaVersion('0.9.0', '0.8.0', tags, headTags);
  assert.equal(next(['v0.8.0']), '0.9.0-beta.1');
  assert.equal(next(['v0.9.0-beta.1']), '0.9.0-beta.2');
  assert.equal(nextBetaVersion('0.9.0', '0.8.9', ['v0.9.0-beta.7', 'v0.9.0-beta.6'], []), '0.9.0-beta.8');
  assert.equal(next(['v0.8.1-beta.4', 'v0.9.0-rc.3', 'v0.9.0-beta.x', 'v0.9.0-beta.0']), '0.9.0-beta.1');
  assert.equal(nextBetaVersion('0.1.0', undefined, [], []), '0.1.0-beta.1');
});

test('a commit is published as a beta only once', () => {
  assert.throws(() => nextBetaVersion('0.9.0', '0.8.0', ['v0.9.0-beta.1'], ['v0.9.0-beta.1']), /already/);
});

test('betas stop before they push the stable release out of the updater window', () => {
  const betas = count => Array.from({ length: count }, (_, index) => `v0.9.0-beta.${index + 1}`);
  assert.equal(nextBetaVersion('0.9.0', '0.8.0', betas(MAX_BETAS - 1), []), `0.9.0-beta.${MAX_BETAS}`);
  assert.throws(() => nextBetaVersion('0.9.0', '0.8.0', betas(MAX_BETAS), []), /stable release first/);
  assert.throws(() => nextBetaVersion('1.0.0', '0.8.0', betas(MAX_BETAS), []), /stable release first/);
  assert.equal(nextBetaVersion('1.0.0', '0.9.0', betas(MAX_BETAS), []), '1.0.0-beta.1');
});

test('planning creates beta notes for the beta tag and leaves the repository untagged', () => repository(async cwd => {
  commit(cwd, 'feat: add a lantern');
  const first = await plan(cwd);
  assert.equal(first.nextRelease.version, '0.9.0-beta.1');
  assert.equal(first.nextRelease.gitTag, 'v0.9.0-beta.1');
  assert.match(first.nextRelease.notes, /releases\/download\/v0\.9\.0-beta\.1\/LegendOfCat-Windows-Installer\.exe/);
  assert.match(first.nextRelease.notes, /beta version/i);
  assert.match(first.nextRelease.notes, /compare\/v0\.8\.0\.\.\.v0\.9\.0-beta\.1/);
  assert.match(first.nextRelease.notes, /add a lantern/);
  assert.doesNotMatch(first.nextRelease.notes, /v0\.9\.0[/)]/);
  assert.equal(git(cwd, 'tag', '--list'), 'v0.8.0');

  git(cwd, 'tag', 'v0.9.0-beta.1');
  await assert.rejects(plan(cwd), /already/);
  commit(cwd, 'fix: dim the lantern');
  assert.equal((await plan(cwd)).nextRelease.version, '0.9.0-beta.2');
}));

test('planning reports nothing to release and honors the minor and major approval', () => repository(async cwd => {
  commit(cwd, 'docs: describe the lantern');
  assert.equal(await plan(cwd), false);
  commit(cwd, 'feat: add a lantern');
  await assert.rejects(plan(cwd, { ALLOW_MINOR: 'false' }), /allow_minor/);
  commit(cwd, 'feat!: replace every save');
  await assert.rejects(plan(cwd), /allow_major/);
  assert.equal((await plan(cwd, { ALLOW_MAJOR: 'true' })).nextRelease.version, '1.0.0-beta.1');
}));

test('a stable release after betas keeps its version and lists all changes since the last stable release', () => repository(async cwd => {
  commit(cwd, 'feat: add a lantern');
  git(cwd, 'tag', 'v0.9.0-beta.1');
  commit(cwd, 'fix: dim the lantern');
  git(cwd, 'tag', 'v0.9.0-beta.2');
  const sha = git(cwd, 'rev-parse', 'HEAD');
  const stable = await runSnapshotRelease({ cwd, env: environment(sha), dryRun: true, options });
  assert.equal(stable.nextRelease.version, '0.9.0');
  assert.match(stable.nextRelease.notes, /add a lantern/);
  assert.match(stable.nextRelease.notes, /dim the lantern/);
  assert.match(stable.nextRelease.notes, /compare\/v0\.8\.0\.\.\.v0\.9\.0\)/);
}));

test('publication marks a GitHub pre-release with the planned notes on the snapshot commit', () => repository(async cwd => {
  const sha = commit(cwd, 'feat: add a lantern');
  const notesFile = join(cwd, 'release-notes.json');
  writeBundledReleaseNotes(notesFile, '0.9.0-beta.1', (await plan(cwd)).nextRelease.notes);
  const published = [];
  const run = extra => publishBeta({ cwd, options,
    env: environment(sha, { EXPECTED: '0.9.0-beta.1', PLANNED_NOTES: notesFile, ...extra }),
    publish: async (pluginConfig, context) => { published.push({ pluginConfig, context }); return { url: 'mock' }; } });

  await assert.rejects(run({ EXPECTED: '0.9.0-beta.2' }), /differs/);
  await assert.rejects(run({ RELEASE_DATE: '2026-12-24' }), /differ/);
  await assert.rejects(run({ PLANNED_NOTES: '' }), /PLANNED_NOTES/);
  assert.equal(published.length, 0);

  await run();
  assert.equal(published.length, 1);
  const { pluginConfig, context } = published[0];
  assert.deepEqual(pluginConfig.assets, [{ path: 'artifacts/published/*' }]);
  assert.equal(context.branch.type, 'prerelease');
  assert.equal(context.nextRelease.gitTag, 'v0.9.0-beta.1');
  assert.equal(context.nextRelease.gitHead, sha);
  assert.equal(context.nextRelease.notes, readBundledReleaseNotes(notesFile, '0.9.0-beta.1').notes);
}));
