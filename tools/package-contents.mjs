// Describes what a .nupkg (ZIP) installs, independently of how the archive was
// written. Velopack adds folders in file-system order, which differs between Linux
// machines, and compressed bytes depend on the .NET version. Neither affects an update.
import { createHash } from 'node:crypto';
import { inflateRawSync } from 'node:zlib';

const END_OF_DIRECTORY = 0x06054b50;
const DIRECTORY_ENTRY = 0x02014b50;
const LOCAL_ENTRY = 0x04034b50;

function endOfDirectory(archive) {
  for (let at = archive.length - 22; at >= 0; at--)
    if (archive.readUInt32LE(at) === END_OF_DIRECTORY &&
        at + 22 + archive.readUInt16LE(at + 20) === archive.length) return at;
  throw new Error('Not a ZIP package');
}

function expectSignature(archive, at, signature) {
  if (archive.readUInt32LE(at) !== signature) throw new Error('Corrupt ZIP package structure');
}

function decompress(method, data, name) {
  if (method === 0) return data;
  if (method === 8) return inflateRawSync(data);
  throw new Error(`Unsupported compression method ${method} for ${name}`);
}

// Returns every file with its attributes, size and content hash, sorted by name.
export function packageContents(archive) {
  const end = endOfDirectory(archive);
  const count = archive.readUInt16LE(end + 10);
  const files = new Map();
  let at = archive.readUInt32LE(end + 16);
  for (let index = 0; index < count; index++) {
    expectSignature(archive, at, DIRECTORY_ENTRY);
    const nameLength = archive.readUInt16LE(at + 28);
    const name = archive.toString('utf8', at + 46, at + 46 + nameLength);
    const compressedSize = archive.readUInt32LE(at + 20);
    const local = archive.readUInt32LE(at + 42);
    expectSignature(archive, local, LOCAL_ENTRY);
    const start = local + 30 + archive.readUInt16LE(local + 26) + archive.readUInt16LE(local + 28);
    const content = decompress(archive.readUInt16LE(at + 10),
      archive.subarray(start, start + compressedSize), name);
    if (content.length !== archive.readUInt32LE(at + 24))
      throw new Error('Unexpected uncompressed size for ' + name);
    if (files.has(name)) throw new Error('Duplicate package entry: ' + name);
    files.set(name, {
      name,
      attributes: archive.readUInt32LE(at + 38),
      size: content.length,
      sha256: createHash('sha256').update(content).digest('hex')
    });
    at += 46 + nameLength + archive.readUInt16LE(at + 30) + archive.readUInt16LE(at + 32);
  }
  return [...files.keys()].sort().map(name => files.get(name));
}

export function assertSamePackageContents(actual, expected) {
  const actualFiles = new Map(packageContents(actual).map(file => [file.name, file]));
  const expectedFiles = new Map(packageContents(expected).map(file => [file.name, file]));
  const differences = [];
  for (const name of new Set([...expectedFiles.keys(), ...actualFiles.keys()])) {
    const found = actualFiles.get(name), wanted = expectedFiles.get(name);
    if (!found) differences.push('missing ' + name);
    else if (!wanted) differences.push('unexpected ' + name);
    else if (found.sha256 !== wanted.sha256) differences.push('different content in ' + name);
    else if (found.attributes !== wanted.attributes) differences.push('different attributes on ' + name);
  }
  if (differences.length) throw new Error('Package contents differ: ' + differences.join('; '));
}
