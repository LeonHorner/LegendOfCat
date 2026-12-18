// Decides how much merge validation a PR needs from the paths it changes.
// Anything not listed below, including new or moved folders, runs full validation,
// so restructuring the repository can only add checks, never remove them.

// Documentation and editable art sources never reach a build.
export const DOCUMENTATION = [{ prefix: 'docs/' }, { prefix: 'art/' }, { suffix: '.md' }];

// Game code and content: Unity tests, both player builds and the startup smoke test still run.
export const GAME = [{ prefix: 'Assets/Game/' }];

// Parts of Assets/Game that shape installers, icons or packaging and therefore need full validation.
export const PACKAGING = [{ prefix: 'Assets/Game/Editor/BuildGame.cs' }, { prefix: 'Assets/Game/Branding/' }];

const matches = (path, rules) => rules.some(rule =>
  (rule.prefix === undefined || path.startsWith(rule.prefix)) &&
  (rule.suffix === undefined || path.endsWith(rule.suffix)));

// 'docs': documentation only. 'game': game code or content only. 'full': everything else.
export function classify(paths) {
  if (!Array.isArray(paths) || paths.length === 0) return 'full';
  if (paths.every(path => matches(path, DOCUMENTATION))) return 'docs';
  if (paths.every(path => matches(path, DOCUMENTATION) || (matches(path, GAME) && !matches(path, PACKAGING)))) return 'game';
  return 'full';
}
