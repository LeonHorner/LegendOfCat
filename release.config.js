// Shared semantic-release configuration for planning and publishing.
// The standard noteKeywords parser is case-insensitive; notesPattern is not.
// Footers must be UPPERCASE; bang headers retain their conventional MAJOR meaning.
const strictBreaking = {
  noteKeywords: ['BREAKING CHANGE', 'BREAKING-CHANGE'],
  notesPattern: keywords => new RegExp('^(' + keywords + '):[ \\t]+(.+)$'),
  // Preserve the conventionalcommits preset's default breakingHeaderPattern:
  // feat!:, fix!:, fix(api)!: and other bang headers are major releases.
  // Only explicit footer markers (not bang headers) must be uppercase.
};

export default {
  branches: ['main'],
  tagFormat: 'v${version}',
  plugins: [
    ['@semantic-release/commit-analyzer', {
      preset: 'conventionalcommits',
      parserOpts: strictBreaking
    }],
    './tools/release-approval.mjs',
    './tools/release-notes.mjs',
    ['./tools/release-changelog.mjs', {
      preset: 'conventionalcommits',
      parserOpts: strictBreaking
    }],
    // Publication must use exactly the notes bundled into the packages.
    './tools/bundled-release-notes.mjs',
    ['./tools/release-github.mjs', {
      successComment: false, failComment: false,
      assets: [{ path: 'artifacts/published/*' }]
    }]
  ]
};
