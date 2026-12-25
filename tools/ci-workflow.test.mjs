import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import test from 'node:test';

import yaml from 'js-yaml';

const prWorkflow = yaml.load(readFileSync(new URL('../.github/workflows/pull-request.yml', import.meta.url), 'utf8'));
const releaseWorkflow = yaml.load(readFileSync(new URL('../.github/workflows/release.yml', import.meta.url), 'utf8'));
const linuxUpdateWorkflow = yaml.load(readFileSync(new URL('../.github/workflows/linux-appimage-update.yml', import.meta.url), 'utf8'));
const titleWorkflow = yaml.load(readFileSync(new URL('../.github/workflows/pr-title.yml', import.meta.url), 'utf8'));
const allWorkflows = [prWorkflow, releaseWorkflow, linuxUpdateWorkflow, titleWorkflow];
const scopeRules = fileURLToPath(new URL('./pr-scope.mjs', import.meta.url));
const AsyncFunction = Object.getPrototypeOf(async function () {}).constructor;

// Execute the actual github-script step from the parsed workflow, not a copied
// implementation or a line-indentation approximation.
function githubScript(job, id, workflow = prWorkflow) {
  const steps = workflow.jobs[job]?.steps ?? [];
  const matches = steps.filter(step => step.uses?.startsWith('actions/github-script@') && (id === undefined || step.id === id));
  assert.equal(matches.length, 1, `Expected one github-script step in ${job}`);
  assert.equal(typeof matches[0].with?.script, 'string');
  const script = new AsyncFunction('github', 'context', 'core', 'process', 'require', matches[0].with.script);
  return (github, context, core, process) => script(github, context, core, process, createRequire(import.meta.url));
}

const runPreflight = githubScript('preflight', 'pr');
const runScope = githubScript('preflight', 'scope');
const runGate = githubScript('gate');

function mock(options = {}) {
  const pr = structuredClone({
    number: 32,
    state: 'open',
    draft: false,
    title: 'ci: automate PR checks',
    mergeable: true,
    merge_commit_sha: 'test-merge',
    base: { ref: 'main', sha: 'main-commit' },
    head: { sha: 'pr-commit', repo: { full_name: 'LeonHorner/LegendOfCat' } }
  });
  if (options.pr) {
    for (const [key, value] of Object.entries(options.pr)) pr[key] = value;
  }
  const statuses = [];
  const outputs = {};
  const failures = [];
  const results = { PREFLIGHT: 'success', TEST: 'success', BUILD: 'success', STARTUP: 'success', PACKAGE: 'success', ...options.results };
  return {
    pr,
    statuses,
    outputs,
    failures,
    github: {
      paginate: async (_method, _parameters) => (options.files ?? []).map(file =>
        typeof file === 'string' ? { filename: file } : file),
      rest: {
        pulls: { get: async () => ({ data: pr }), listFiles: async () => ({ data: [] }) },
        repos: {
          createCommitStatus: async status => { statuses.push(status); },
        },
        git: {
          // The test merge of the PR with main.
          getCommit: async ({ commit_sha: sha }) => ({
            data: { sha, parents: options.mergeParents ?? [{ sha: 'main-commit' }, { sha: 'pr-commit' }] }
          })
        }
      }
    },
    context: {
      repo: { owner: 'LeonHorner', repo: 'LegendOfCat' },
      eventName: options.eventName ?? 'workflow_dispatch',
      sha: options.eventName ? 'event-commit' : 'main-commit',
      payload: { before: 'previous-main', pull_request: options.eventName === 'pull_request' ? pr : { number: pr.number } },
      serverUrl: 'https://github.com',
      runId: 321
    },
    core: {
      setOutput: (key, value) => { outputs[key] = value; },
      setFailed: message => { failures.push(message); },
      notice: () => {}
    },
    process: {
      env: {
        PR_NUMBER: options.input ?? '32',
        CHECKED_SHA: 'pr-commit',
        SCOPE: options.scope ?? 'full',
        SCOPE_RULES: options.rules ?? scopeRules,
        ...results
      }
    }
  };
}

test('preflight uses the exact PR head and marks it pending', async () => {
  const r = mock();
  await runPreflight(r.github, r.context, r.core, r.process);
  assert.deepEqual(r.outputs, {
    number: '32',
    sha: 'pr-commit',
    tested: 'test-merge',
    base: 'main-commit'
  });
  assert.equal(r.statuses.at(-1).state, 'pending');
  assert.equal(r.statuses.at(-1).sha, 'pr-commit');
  assert.equal(r.statuses.at(-1).context, 'merge-ready');
});

test('automatic PR event reads the event PR number', async () => {
  const r = mock({ eventName: 'pull_request', input: '' });
  await runPreflight(r.github, r.context, r.core, r.process);
  assert.equal(r.outputs.number, '32');
  assert.equal(r.outputs.tested, 'event-commit', 'The merge commit of the event is tested.');
});

test('a branch behind main is tested as its merge with main', async () => {
  const r = mock({ pr: { base: { ref: 'main', sha: 'newer-main' } }, mergeParents: [{ sha: 'newer-main' }, { sha: 'pr-commit' }] });
  await runPreflight(r.github, r.context, r.core, r.process);
  assert.equal(r.outputs.tested, 'test-merge');
  assert.equal(r.outputs.base, 'newer-main');
});

test('main is tested as it is, without a status for a PR', async () => {
  const r = mock({ eventName: 'push' });
  await runPreflight(r.github, r.context, r.core, r.process);
  assert.deepEqual(r.outputs, { tested: 'event-commit', base: 'previous-main' });
  assert.deepEqual(r.statuses, []);
});

test('manual preflight rejects invalid PR numbers before reading an issue', async () => {
  for (const input of ['', '0', '-1', '01', 'abc', '1.5', '9007199254740992']) {
    const r = mock({ input });
    await assert.rejects(runPreflight(r.github, r.context, r.core, r.process), undefined, input);
    assert.deepEqual(r.statuses, [], input);
  }
});

test('preflight rejects closed PRs and unexpected target branches', async () => {
  for (const pr of [
    { state: 'closed' },
    { base: { ref: 'develop', sha: 'main-commit' } }
  ]) {
    const r = mock({ pr });
    await assert.rejects(runPreflight(r.github, r.context, r.core, r.process));
    assert.ok(!r.statuses.some(status => status.state === 'success'));
  }
});

test('draft, conflicting, changed and external PRs are not approved in preflight', async () => {
  for (const options of [
    { pr: { draft: true } },
    { pr: { mergeable: false } },
    { pr: { merge_commit_sha: null } },
    { mergeParents: [{ sha: 'main-commit' }, { sha: 'older-pr-commit' }] },
    { pr: { head: { sha: 'pr-commit', repo: { full_name: 'external/LegendOfCat' } } } }
  ]) {
    const r = mock(options);
    await assert.rejects(runPreflight(r.github, r.context, r.core, r.process));
    assert.ok(!r.statuses.some(s => s.state === 'success'));
  }
});

test('the gate accepts an unchanged PR with all jobs successful, also after main moved on', async () => {
  const r = mock({ pr: { base: { ref: 'main', sha: 'newer-main' } } });
  await runGate(r.github, r.context, r.core, r.process);
  assert.equal(r.statuses.at(-1).state, 'success');
  assert.deepEqual(r.failures, []);
});

test('the gate accepts jobs skipped by the preflight scope, and only those', async () => {
  const skipped = names => Object.fromEntries(names.map(name => [name, 'skipped']));
  const accepted = [
    { scope: 'docs', results: skipped(['TEST', 'BUILD', 'STARTUP', 'PACKAGE']) },
    { scope: 'game', results: skipped(['PACKAGE']) },
    { scope: 'game' }
  ];
  for (const scenario of accepted) {
    const r = mock(scenario);
    await runGate(r.github, r.context, r.core, r.process);
    assert.equal(r.statuses.at(-1).state, 'success', JSON.stringify(scenario));
  }
  const rejected = [
    { scope: 'docs', results: { TEST: 'failure' } },
    { scope: 'game', results: { STARTUP: 'skipped' } },
    { scope: 'game', results: { TEST: 'skipped' } },
    { scope: 'game', results: { PACKAGE: 'failure' } },
    { scope: 'game', results: { PACKAGE: 'cancelled' } },
    { scope: 'full', results: skipped(['PACKAGE']) },
    { scope: '', results: skipped(['PACKAGE']) },
    { scope: 'everything', results: skipped(['PACKAGE']) }
  ];
  for (const scenario of rejected) {
    const r = mock(scenario);
    await runGate(r.github, r.context, r.core, r.process);
    assert.equal(r.statuses.at(-1).state, 'failure', JSON.stringify(scenario));
  }
});

test('preflight scope comes from the changed files and fails safe', async () => {
  const scopeOf = async options => {
    const r = mock(options);
    await runScope(r.github, r.context, r.core, r.process);
    return r.outputs.scope;
  };
  assert.equal(await scopeOf({ files: ['docs/ci-validation.md'] }), 'docs');
  assert.equal(await scopeOf({ files: ['docs/ci-validation.md'], eventName: 'push' }), 'full', 'main runs everything it cannot reuse.');
  assert.equal(await scopeOf({ files: ['Assets/Game/Scripts/StarterScreen.cs', 'docs/design/rewards.md'] }), 'game');
  assert.equal(await scopeOf({ files: ['Assets/Game/Scripts/StarterScreen.cs', 'Launcher/Program.cs'] }), 'full');
  assert.equal(await scopeOf({ files: [{ filename: 'docs/launcher.md', previous_filename: 'Launcher/README.txt' }] }), 'full',
    'A rename counts both its old and new path.');
  assert.equal(await scopeOf({ files: Array.from({ length: 3000 }, (_, i) => `docs/page-${i}.md`) }), 'full',
    'A possibly truncated file list runs everything.');
  assert.equal(await scopeOf({ files: ['docs/ci-validation.md'], rules: '/missing/pr-scope.mjs' }), 'full',
    'Without scope rules on main, everything runs.');
});

test('the title check runs the shared action on every title change', () => {
  assert.equal(titleWorkflow.jobs['pr-title'].name, 'pr-title', 'The rules for main require this check name.');
  assert.match(titleWorkflow.jobs['pr-title'].steps[0].uses, /^LeonHorner\/gantryline\/pr-title@/);
  assert.ok(titleWorkflow.on.pull_request.types.includes('edited'));
});

test('the gate rejects failures, cancellations, skips and stale PR revisions', async () => {
  const scenarios = [
    { results: { TEST: 'failure' } },
    { results: { TEST: 'cancelled' } },
    { results: { TEST: 'skipped' } },
    { results: { BUILD: 'failure' } },
    { results: { BUILD: 'cancelled' } },
    { results: { BUILD: 'skipped' } },
    { results: { STARTUP: 'failure' } },
    { results: { STARTUP: 'cancelled' } },
    { results: { STARTUP: 'skipped' } },
    { results: { PACKAGE: 'failure' } },
    { results: { PACKAGE: 'cancelled' } },
    { results: { PACKAGE: 'skipped' } },
    { results: { PREFLIGHT: 'failure' } },
    { pr: { head: { sha: 'different-commit', repo: { full_name: 'LeonHorner/LegendOfCat' } } } },
    { pr: { draft: true } },
    { pr: { state: 'closed' } },
    { pr: { base: { ref: 'development', sha: 'main-commit' } } }
  ];
  for (const scenario of scenarios) {
    const r = mock(scenario);
    await runGate(r.github, r.context, r.core, r.process);
    assert.equal(r.statuses.at(-1).state, 'failure', JSON.stringify(scenario));
    assert.equal(r.failures.length, 1, JSON.stringify(scenario));
  }
});


// Config tests inspect parsed workflow topology, not incidental YAML formatting.
// Script behavior is tested above by running the actual embedded scripts.
test('PR workflow triggers and job graph keep validation on ready PRs', () => {
  assert.deepEqual(prWorkflow.on.pull_request.types, [
    'opened', 'reopened', 'ready_for_review', 'synchronize', 'converted_to_draft'
  ]);
  assert.equal(prWorkflow.on.workflow_dispatch.inputs.pr_number.required, true);
  assert.deepEqual(prWorkflow.on.push, { branches: ['main'] });
  assert.equal(prWorkflow.concurrency['cancel-in-progress'], "${{ github.event_name != 'push' }}");
  assert.equal(prWorkflow.jobs.preflight.needs, 'reuse');
  assert.equal(prWorkflow.jobs.preflight.if, "needs.reuse.outputs.reused != 'true'");
  assert.deepEqual(prWorkflow.jobs.gate.needs,
    ['preflight', 'test', 'build', 'startup', 'package']);
  assert.equal(prWorkflow.jobs.test.needs, 'preflight');
  assert.equal(prWorkflow.jobs.build.needs, 'preflight');
  assert.deepEqual(prWorkflow.jobs.startup.needs, ['preflight', 'build']);
  assert.deepEqual(prWorkflow.jobs.package.needs, ['preflight', 'build']);
  assert.equal(prWorkflow.jobs['delta-integration'], undefined);
  // Code runs Unity and startup on both platforms; packaging and updates only for the full scope.
  assert.equal(prWorkflow.jobs.test.if, "needs.preflight.outputs.scope != 'docs'");
  assert.equal(prWorkflow.jobs.build.if, "needs.preflight.outputs.scope != 'docs'");
  assert.equal(prWorkflow.jobs.startup.if, undefined);
  assert.equal(prWorkflow.jobs.package.if, "needs.preflight.outputs.scope == 'full'");
  assert.deepEqual(prWorkflow.jobs.startup.strategy.matrix.include.map(({ os }) => os), ['windows-2022', 'ubuntu-22.04']);
  const scopeRulesCheckout = prWorkflow.jobs.preflight.steps.find(step => step.name === 'Read validation scope rules from main');
  assert.equal(scopeRulesCheckout.with.ref, '${{ steps.pr.outputs.base }}', 'Scope rules must come from main, not the PR');
  assert.equal(prWorkflow.jobs.preflight.steps[0].uses, 'actions/github-script@v9');
  assert.deepEqual(prWorkflow.jobs.preflight.steps[0].env, {
    PR_NUMBER: '${{ inputs.pr_number }}'
  });
  assert.match(prWorkflow.jobs.reuse.if, /head\.repo\.full_name == github\.repository/, 'Forks must not reach the Unity secrets');
});

test('release is manual and publishing is gated on required jobs', () => {
  assert.deepEqual(Object.keys(releaseWorkflow.on), ['workflow_dispatch']);
  assert.deepEqual(releaseWorkflow.jobs.package.needs, ['plan', 'build']);
  assert.equal(releaseWorkflow.jobs.build.needs, 'plan');
  assert.deepEqual(releaseWorkflow.jobs.publish.needs, ['plan', 'test', 'build', 'package']);
  const publishRequirements = new Set(
    releaseWorkflow.jobs.publish.if.split('&&').map(term => term.trim()));
  assert.deepEqual(publishRequirements, new Set(
    ['plan', 'test', 'build', 'package'].map(name =>
      `needs.${name}.result == 'success'`)));
});

test('main reuses only results of jobs that exist and requires all others', () => {
  const names = Object.values(prWorkflow.jobs).map(job => job.name.replace(/ \(.*$/, ''));
  const reused = prWorkflow.jobs.reuse.steps[0].with.jobs.trim().split('\n');
  for (const job of reused) assert.ok(names.includes(job), job);
  assert.equal(reused.length, 5);

  const { main } = prWorkflow.jobs;
  assert.equal(main.if, "always() && github.event_name == 'push'");
  assert.deepEqual(main.needs, ['reuse', 'preflight', 'test', 'build', 'startup', 'package']);
  const run = RESULTS => spawnSync('bash', ['-e', '-c', main.steps[0].run], { env: { ...process.env, RESULTS } }).status;
  if (process.platform === 'win32') return;
  assert.equal(run('success'), 0);
  for (const results of ['success failure', 'success skipped', 'cancelled']) assert.equal(run(results), 1, results);
});

test('merge gate receives the exact scope and required job results', () => {
  const gate = prWorkflow.jobs.gate.steps.find(step => step.uses?.startsWith('actions/github-script@'));
  assert.deepEqual(Object.fromEntries(['SCOPE', 'PREFLIGHT', 'TEST', 'BUILD', 'STARTUP', 'PACKAGE'].map(key =>
    [key, gate.env[key]])), {
    SCOPE: '${{ needs.preflight.outputs.scope }}',
    PREFLIGHT: '${{ needs.preflight.result }}',
    TEST: '${{ needs.test.result }}',
    BUILD: '${{ needs.build.result }}',
    STARTUP: '${{ needs.startup.result }}',
    PACKAGE: '${{ needs.package.result }}'
  });
  assert.equal(gate.env.DELTA_INTEGRATION, undefined);
});

test('release checks and builds both platforms before publishing artifacts', () => {
  const pkg = releaseWorkflow.jobs.package;
  assert.deepEqual(pkg.strategy.matrix.include.map(({ platform }) => platform), ['win', 'linux']);
  const steps = pkg.steps;
  const names = steps.map(step => step.name);
  const fetch = names.indexOf('Fetch and verify previous full package');
  const pack = names.indexOf('Package installer and update feed');
  const verify = names.indexOf('Verify Delta reconstruction and release feed');
  const upload = steps.findIndex((step, index) => index > verify && step.uses?.startsWith('actions/upload-artifact@'));
  assert.ok(fetch >= 0 && fetch < pack && pack < verify && verify < upload,
    'Baseline verification, packing and Delta reconstruction must precede artifact upload');
  assert.ok(releaseWorkflow.jobs.publish.steps.some(step =>
    step.name === 'Publish verified commit'));
});

test('all referenced GitHub and GameCI actions use reviewed Node.js 24-capable releases', () => {
  const versions = new Map([
    ['actions/checkout', 'v7'],
    ['actions/cache', 'v6'],
    ['actions/setup-node', 'v7'],
    ['actions/setup-dotnet', 'v6'],
    ['actions/upload-artifact', 'v7'],
    ['actions/download-artifact', 'v8'],
    ['actions/github-script', 'v9'],
    ['game-ci/unity-builder', 'v6'],
    ['game-ci/unity-test-runner', 'v4.4.0']
  ]);
  for (const workflow of allWorkflows) {
    for (const [jobName, job] of Object.entries(workflow.jobs)) {
      for (const step of job.steps) {
        if (!step.uses) continue;
        const action = step.uses.split('@')[0];
        if (action.startsWith('LeonHorner/gantryline/')) {
          // Gantryline updates these references itself, always to a released commit.
          assert.match(step.uses, /@[0-9a-f]{40}$/, `${jobName}: ${action}`);
          continue;
        }
        assert.ok(versions.has(action), `Unreviewed action ${step.uses} in ${jobName}`);
        assert.equal(step.uses, `${action}@${versions.get(action)}`, `${jobName}: ${action}`);
      }
    }
  }
});

test('GameCI actions activate Unity Personal using account secrets, never a machine-bound file', () => {
  let count = 0;
  for (const workflow of allWorkflows) {
    for (const job of Object.values(workflow.jobs)) {
      for (const step of job.steps) {
        if (!step.uses?.startsWith('game-ci/')) continue;
        count++;
        assert.deepEqual(Object.keys(step.env).filter(key => key.startsWith('UNITY_')).sort(),
          ['UNITY_EMAIL', 'UNITY_PASSWORD']);
        assert.equal(step.env.UNITY_EMAIL, '${{ secrets.UNITY_EMAIL }}');
        assert.equal(step.env.UNITY_PASSWORD, '${{ secrets.UNITY_PASSWORD }}');
      }
    }
  }
  assert.equal(count, 5, 'Expected test, PR builds, release builds and Linux AppImage update');
});

test('Unity credential preflights succeed without a license file and reject missing credentials', {
  skip: process.platform === 'win32'
}, () => {
  const checks = [
    prWorkflow.jobs.preflight.steps.find(step => step.name === 'Check Unity account credentials'),
    releaseWorkflow.jobs.plan.steps.find(step => step.name === 'Check Unity account credentials')
  ];
  for (const step of checks) {
    assert.ok(step, 'Unity credential guard must exist');
    assert.deepEqual(Object.keys(step.env).sort(), ['UNITY_EMAIL', 'UNITY_PASSWORD']);
    const environment = { ...process.env, UNITY_EMAIL: 'ci@example.invalid', UNITY_PASSWORD: 'test-password', UNITY_LICENSE: '' };
    const run = env => spawnSync('bash', ['-e', '-c', step.run], { env, encoding: 'utf8' });
    assert.equal(run(environment).status, 0, 'Account-only activation must be accepted');
    for (const key of ['UNITY_EMAIL', 'UNITY_PASSWORD']) {
      const result = run({ ...environment, [key]: '' });
      assert.notEqual(result.status, 0, `Missing ${key} must be rejected`);
    }
  }
});

test('Linux AppImage validation remains manual and release dispatch is unchanged', () => {
  assert.deepEqual(Object.keys(linuxUpdateWorkflow.on), ['workflow_dispatch']);
  assert.deepEqual(Object.keys(releaseWorkflow.on), ['workflow_dispatch']);
  assert.equal(prWorkflow.jobs.gate.needs.includes('package'), true);
});

test('release dispatch offers a stable default channel and independent minor and major approvals', () => {
  const inputs = releaseWorkflow.on.workflow_dispatch.inputs;
  assert.deepEqual(Object.keys(inputs), ['channel', 'allow_minor', 'allow_major']);
  assert.equal(inputs.channel.type, 'choice');
  assert.equal(inputs.channel.default, 'stable');
  assert.deepEqual(inputs.channel.options, ['stable', 'beta']);
  assert.equal(inputs.allow_minor.type, 'boolean');
  assert.equal(inputs.allow_minor.default, true);
  assert.equal(inputs.allow_minor.required, false);
  assert.equal(inputs.allow_major.type, 'boolean');
  assert.equal(inputs.allow_major.default, false);
  assert.equal(inputs.allow_major.required, false);
  // Check gates at plan and final publish, without exposing a version field.
  for (const step of [
    releaseWorkflow.jobs.plan.steps.find(s => s.id === 'plan'),
    releaseWorkflow.jobs.publish.steps.find(s => s.name === 'Publish verified commit')
  ]) {
    assert.ok(step, 'Release authorization step missing');
    assert.equal(step.env.RELEASE_CHANNEL, '${{ inputs.channel }}');
    assert.equal(step.env.ALLOW_MINOR, '${{ inputs.allow_minor }}');
    assert.equal(step.env.ALLOW_MAJOR, '${{ inputs.allow_major }}');
    assert.equal(step.env.EXPECTED_VERSION, undefined);
  }
  assert.ok(prWorkflow.jobs.preflight.steps.some(s =>
    s.run?.includes('tools/release-analyzer.test.mjs')));
  assert.ok(releaseWorkflow.jobs.publish.steps.some(s =>
    s.run?.includes('tools/release-analyzer.test.mjs')));
});

test('release checkouts are pinned to workflow github.sha across all jobs', () => {
  for (const [jobName, job] of Object.entries(releaseWorkflow.jobs)) {
    const checkouts = job.steps.filter(step => step.uses?.startsWith('actions/checkout@'));
    assert.equal(checkouts.length, 1, 'Expected one checkout in ' + jobName);
    assert.equal(checkouts[0].with?.ref, '${{ github.sha }}', 'Unpinned checkout in ' + jobName);
  }
  assert.equal(releaseWorkflow.jobs.plan.if, "github.ref == 'refs/heads/main'");
  const plan = releaseWorkflow.jobs.plan.steps.find(s => s.id === 'plan');
  const publish = releaseWorkflow.jobs.publish.steps.find(s => s.name === 'Publish verified commit');
  assert.equal(plan.run, 'npm run release:plan');
  assert.ok(publish.run.includes('npm run release'));
  assert.equal(publish.env.EXPECTED, '${{ needs.plan.outputs.version }}');
  for (const step of [plan, publish]) {
    assert.equal(step.env.ALLOW_MINOR, '${{ inputs.allow_minor }}');
    assert.equal(step.env.ALLOW_MAJOR, '${{ inputs.allow_major }}');
  }
});

test('the planned version is passed to Unity, launcher, Velopack and asset staging', () => {
  const build = releaseWorkflow.jobs.build.steps.find(step => step.uses?.startsWith('game-ci/unity-builder@'));
  assert.equal(build.with.version, '${{ needs.plan.outputs.version }}');
  assert.match(build.with.customParameters, /-releaseVersion \$\{\{ needs\.plan\.outputs\.version \}\}/);
  const steps = releaseWorkflow.jobs.package.steps;
  assert.match(steps.find(s => s.name === 'Publish launcher').run, /-p:Version=\$\{\{ needs\.plan\.outputs\.version \}\}/);
  assert.match(steps.find(s => s.name === 'Package installer and update feed').run, /--packVersion \$\{\{ needs\.plan\.outputs\.version \}\}/);
  assert.match(releaseWorkflow.jobs.publish.steps.find(s => s.name === 'Stage clean player downloads and update packages').run, /\$\{\{ needs\.plan\.outputs\.version \}\}/);
});

test('planned release notes are bundled into both players, verified in packages and checked at publication', () => {
  const plan = releaseWorkflow.jobs.plan;
  assert.equal(plan.outputs.date, '${{ steps.plan.outputs.date }}');
  const upload = plan.steps.find(s => s.name === 'Keep planned release notes for bundling');
  assert.equal(upload.with.name, 'bundled-release-notes');
  assert.equal(upload.with.path, 'artifacts/release-notes');
  assert.equal(upload.with['if-no-files-found'], 'error');
  // The publish job merges release-* artifacts into the package folder; the notes must not match it.
  assert.doesNotMatch(upload.with.name, /^release-/);

  const buildSteps = releaseWorkflow.jobs.build.steps;
  const fetchIndex = buildSteps.findIndex(s => s.uses?.startsWith('actions/download-artifact@') && s.with?.name === 'bundled-release-notes');
  const unityIndex = buildSteps.findIndex(s => s.uses?.startsWith('game-ci/unity-builder@'));
  assert.ok(fetchIndex >= 0 && fetchIndex < unityIndex);
  assert.match(buildSteps[unityIndex].with.customParameters, new RegExp('-releaseNotes ' + buildSteps[fetchIndex].with.path + '/release-notes\.json'));

  const packageSteps = releaseWorkflow.jobs.package.steps;
  const verifyIndex = packageSteps.findIndex(s => s.name === 'Verify bundled installed-version release notes');
  assert.ok(verifyIndex >= 0 && verifyIndex < packageSteps.findIndex(s => s.name === 'Package installer and update feed'));
  assert.match(packageSteps[verifyIndex].run, /bundled-release-notes\.mjs verify publish\/Game\/\$\{\{ matrix\.data \}\}\/StreamingAssets\/release-notes\.json \$\{\{ needs\.plan\.outputs\.version \}\} artifacts\/release-notes\/release-notes\.json/);
  for (const entry of releaseWorkflow.jobs.package.strategy.matrix.include) assert.equal(entry.data, 'LegendOfCat_Data');

  const publish = releaseWorkflow.jobs.publish.steps.find(s => s.name === 'Publish verified commit');
  assert.equal(publish.env.RELEASE_DATE, '${{ needs.plan.outputs.date }}');
  assert.equal(publish.env.PLANNED_NOTES, 'artifacts/release-notes/release-notes.json');
  assert.ok(releaseWorkflow.jobs.publish.steps.some(s => s.with?.name === 'bundled-release-notes' && s.with?.path === 'artifacts/release-notes'));
});
