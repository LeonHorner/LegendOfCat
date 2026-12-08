import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import test from 'node:test';
import { largestPng, source, variant } from './application-icon.mjs';

// Embedded executable/installer icons are checked on the built packages by tools/check-package-icons.ps1.
test('authoritative user icon and lossless platform variant are present', () => {
  const ico = readFileSync(source);
  assert.equal(createHash('sha256').update(ico).digest('hex'), 'c2da18f97c6d8f27e8a476102cf3b4665bba737d5be257a642be8ae7395d5c08');
  assert.deepEqual(readFileSync(variant), largestPng(ico));
  assert.equal(readFileSync(variant).readUInt32BE(16), 256);
});
