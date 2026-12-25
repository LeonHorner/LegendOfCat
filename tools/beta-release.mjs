import { execFileSync } from 'node:child_process';
import config from '../release.config.js';
import { prepare as verifyPlannedNotes } from './bundled-release-notes.mjs';
import { compareVersions } from './delta-release.mjs';
import { generateNotes as generateChangelog } from './release-changelog.mjs';
import { publish as publishToGitHub } from './release-github.mjs';
import { downloadNotes } from './release-notes.mjs';
import { runSnapshotRelease } from './release-snapshot.mjs';

const BETA_TAG = /^v(\d+\.\d+\.\d+)-beta\.([1-9]\d*)$/;

// Installed updaters read only the ten newest GitHub Releases. More betas than this
// would hide the latest stable release from players who have not installed it yet.
export const MAX_BETAS = 9;

export function releaseChannel(env) {
  const channel = env.RELEASE_CHANNEL || 'stable';
  if (!['stable', 'beta'].includes(channel)) throw new Error('Unsupported release channel: ' + channel);
  return channel;
}

export function nextBetaVersion(base, lastStable, tags, headTags) {
  const prefix = `v${base}-beta.`;
  const published = headTags.find(tag => BETA_TAG.test(tag) && tag.startsWith(prefix));
  if (published) throw new Error('This commit is already published as ' + published);
  const betas = tags.filter(tag => BETA_TAG.test(tag));
  const sinceStable = betas.filter(tag => !lastStable || compareVersions(tag.slice(1), lastStable) > 0);
  if (sinceStable.length >= MAX_BETAS)
    throw new Error(`${sinceStable.length} betas since the last stable release. Publish a stable release first.`);
  const numbers = betas.filter(tag => tag.startsWith(prefix)).map(tag => Number(BETA_TAG.exec(tag)[2]));
  return `${base}-beta.${Math.max(0, ...numbers) + 1}`;
}

// semantic-release calculates the next stable version without publishing. The beta
// number and the notes for the beta tag are derived from that result.
export async function planBeta({ cwd = process.cwd(), env = process.env, options } = {}) {
  // EXPECTED names the beta; the approval plugin would compare it with the stable version.
  const result = await runSnapshotRelease({ cwd, env: { ...env, EXPECTED: '' }, dryRun: true, options });
  if (!result) return false;
  const tags = (...args) => execFileSync('git', ['tag', '--list', ...args], { cwd, encoding: 'utf8' }).split('\n').filter(Boolean);
  const version = nextBetaVersion(result.nextRelease.version, result.lastRelease.version,
    tags(), tags('--points-at', env.GITHUB_SHA));
  const gitTag = 'v' + version;
  const nextRelease = { ...result.nextRelease, version, gitTag, name: gitTag, channel: 'beta' };
  const changelogOptions = config.plugins.find(plugin => plugin[0] === './tools/release-changelog.mjs')[1];
  const changelog = await generateChangelog(changelogOptions, {
    cwd, env, options: {}, logger: console, commits: result.commits, lastRelease: result.lastRelease, nextRelease
  });
  nextRelease.notes = downloadNotes(gitTag) + '\n\n' + changelog.trim();
  return { ...result, nextRelease };
}

export async function publishBeta({ cwd = process.cwd(), env = process.env, options, publish = publishToGitHub } = {}) {
  const result = await planBeta({ cwd, env, options });
  if (!result) return false;
  if (result.nextRelease.version !== env.EXPECTED)
    throw new Error('Calculated release version differs from the validated build.');
  verifyPlannedNotes({}, { nextRelease: result.nextRelease, env, options: {} });
  const githubOptions = config.plugins.find(plugin => plugin[0] === './tools/release-github.mjs')[1];
  await publish(githubOptions, {
    ...result, cwd, env, options: {}, logger: console,
    // The GitHub publisher turns this branch type into a pre-release that is never "latest".
    branch: { name: 'main', type: 'prerelease', channel: 'beta', prerelease: 'beta' }
  });
  return result;
}
