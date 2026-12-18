import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import test from 'node:test';

import { classify, DOCUMENTATION, GAME, PACKAGING } from './pr-scope.mjs';

test('documentation-only PRs skip Unity and packaging', () => {
  assert.equal(classify(['docs/ci-validation.md']), 'docs');
  assert.equal(classify(['README.md', 'AGENTS.md', 'docs/design/rewards.md', 'art/mika/mika.blend']), 'docs');
  assert.equal(classify(['Assets/Game/Scripts/README.md']), 'docs');
});

test('game code and content run Unity tests, builds and startup but not packaging', () => {
  assert.equal(classify(['Assets/Game/Scripts/StarterScreen.cs', 'Assets/Game/Scripts/StarterScreen.cs.meta']), 'game');
  assert.equal(classify(['Assets/Game/Resources/GoldenRiverAudio/river-loop.wav', 'docs/design/level-one-atmosphere.md']), 'game');
  assert.equal(classify(['Assets/Game/Tests/Editor/CampaignProgressTests.cs', 'Assets/Game/Editor/GoldenRiverAudioImport.cs']), 'game');
});

test('packaging, launcher, tools, workflows, settings and unknown paths run everything', () => {
  for (const path of [
    'Assets/Game/Editor/BuildGame.cs',
    'Assets/Game/Branding/icon.png',
    'Launcher/Program.cs',
    'Launcher.WorkflowTests/Program.cs',
    'tools/pr-scope.mjs',
    '.github/workflows/pull-request.yml',
    'ProjectSettings/ProjectSettings.asset',
    'Packages/manifest.json',
    'Assets/Plugins/Native.dll',
    'Assets/Levels/GoldenRiver.unity',
    'package.json',
    'LICENSE'
  ]) {
    assert.equal(classify(['Assets/Game/Scripts/StarterScreen.cs', path]), 'full', path);
  }
});

test('missing or empty file lists run everything', () => {
  assert.equal(classify([]), 'full');
  assert.equal(classify(undefined), 'full');
});

test('every listed path still exists, so a move cannot silently change the scope', () => {
  for (const rule of [...DOCUMENTATION, ...GAME, ...PACKAGING]) {
    if (rule.prefix === undefined) continue;
    assert.ok(existsSync(new URL('../' + rule.prefix, import.meta.url)), `Update tools/pr-scope.mjs: ${rule.prefix} no longer exists`);
  }
});
