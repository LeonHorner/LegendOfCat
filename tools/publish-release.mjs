import { publishBeta, releaseChannel } from './beta-release.mjs';
import { runSnapshotRelease } from './release-snapshot.mjs';

if (!process.env.EXPECTED) throw new Error('Missing validated release version.');
const result = releaseChannel(process.env) === 'beta'
  ? await publishBeta() : await runSnapshotRelease();
if (!result) throw new Error('No release was published.');
