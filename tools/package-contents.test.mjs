import { test } from 'node:test';
import assert from 'node:assert/strict';
import { crc32, deflateRawSync } from 'node:zlib';
import { assertSamePackageContents, packageContents } from './package-contents.mjs';

const READABLE = 0o100644, EXECUTABLE = 0o100755;

const game = { name: 'lib/app/Game.AppImage', content: 'game '.repeat(200) };
const relations = { name: '_rels/.rels', content: '<Relationships/>' };

// Writes a minimal ZIP archive with the entries in the given order.
function zip(entries, level = 6) {
  const locals = [], directory = [];
  let offset = 0;
  for (const { name, content, mode = READABLE } of entries) {
    const data = Buffer.from(content), packed = deflateRawSync(data, { level });
    const local = Buffer.alloc(30);
    local.writeUInt32LE(0x04034b50, 0);
    local.writeUInt16LE(8, 8);
    local.writeUInt32LE(crc32(data), 14);
    local.writeUInt32LE(packed.length, 18);
    local.writeUInt32LE(data.length, 22);
    local.writeUInt16LE(Buffer.byteLength(name), 26);
    const central = Buffer.alloc(46);
    central.writeUInt32LE(0x02014b50, 0);
    central.writeUInt16LE(8, 10);
    central.writeUInt32LE(crc32(data), 16);
    central.writeUInt32LE(packed.length, 20);
    central.writeUInt32LE(data.length, 24);
    central.writeUInt16LE(Buffer.byteLength(name), 28);
    central.writeUInt32LE(mode * 0x10000, 38);
    central.writeUInt32LE(offset, 42);
    locals.push(local, Buffer.from(name), packed);
    directory.push(central, Buffer.from(name));
    offset += 30 + Buffer.byteLength(name) + packed.length;
  }
  const end = Buffer.alloc(22);
  end.writeUInt32LE(0x06054b50, 0);
  end.writeUInt16LE(entries.length, 8);
  end.writeUInt16LE(entries.length, 10);
  end.writeUInt32LE(Buffer.concat(directory).length, 12);
  end.writeUInt32LE(offset, 16);
  return Buffer.concat([...locals, ...directory, end]);
}

test('packages with the same files in a different folder order match', () => {
  const published = zip([game, relations]), rebuilt = zip([relations, game]);
  assert.notDeepEqual(rebuilt, published, 'The archives must differ for this case to mean anything');
  assert.doesNotThrow(() => assertSamePackageContents(rebuilt, published));
});

test('packages with the same files compressed differently match', () => {
  const published = zip([game, relations], 9), rebuilt = zip([game, relations], 0);
  assert.notDeepEqual(rebuilt, published, 'The archives must differ for this case to mean anything');
  assert.doesNotThrow(() => assertSamePackageContents(rebuilt, published));
});

for (const [difference, rebuilt, message] of [
  ['changed content of the same size', [{ ...game, content: game.content.replace('g', 'G') }, relations], /different content in lib\/app\/Game\.AppImage/],
  ['a missing file', [game], /missing _rels\/\.rels/],
  ['an additional file', [game, relations, { name: 'extra.txt', content: 'x' }], /unexpected extra\.txt/],
  ['changed file permissions', [{ ...game, mode: EXECUTABLE }, relations], /different attributes on lib\/app\/Game\.AppImage/]
]) test(`packages with ${difference} do not match`, () => {
  assert.throws(() => assertSamePackageContents(zip(rebuilt), zip([game, relations])), message);
});

test('ambiguous or unreadable packages are rejected', () => {
  assert.throws(() => packageContents(zip([game, game])), /Duplicate package entry/);
  assert.throws(() => packageContents(Buffer.from('not a package, only some text')), /Not a ZIP package/);
});
