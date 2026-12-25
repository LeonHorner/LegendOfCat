# Agent instructions

## Skills

| Skill | Use it when |
|---|---|
| [implement-issue](.agents/skills/implement-issue/SKILL.md) | implementing an issue, feature or bug fix (test cases, test-first development, self-review) |
| [testing](.agents/skills/testing/SKILL.md) | writing or reviewing tests, or making game code deterministic |
| [asset-provenance](.agents/skills/asset-provenance/SKILL.md) | adding, changing or removing artwork, models, sounds or interface graphics (license, sources, prompts, `.meta` files, ASSETS.md) |
| [playtest-review](.agents/skills/playtest-review/SKILL.md) | reviewing a level or gameplay feature for usability, playability and accessibility, or preparing a maintainer playtest |

The skills `implement-issue` and `testing` are shared; edit only their `PROJECT.md`.

## Project overview

LegendOfCat is a 2D adventure platformer starring Mika the cat, built in Unity for Windows x64 and Linux x64. A separate .NET launcher starts the game and owns installation updates. Stable and beta builds are published only through this repository's GitHub Releases. The repository is public, and the code and assets are licensed for noncommercial use (see LICENSE and ASSET-LICENSE.md).

Before gameplay or visual work, read [game direction](docs/design/game-direction.md), [art direction](docs/design/art-direction.md) and the [implementation plan](docs/design/implementation-plan.md).

## Repository map

- `Assets/Game/Scripts`: game runtime code. `Assets/Game/Editor`: Editor tooling. `Assets/Game/Tests/Editor`: EditMode tests.
- `Assets/Game/Resources`, `Assets/Game/Scenes`: game content.
- `Launcher`, `Launcher.WorkflowTests`: desktop launcher and its tests.
- `tools`: build, packaging, release and validation scripts with their tests.
- `art`: editable sources of shipped artwork and models.
- `.agents/skills`: agent skills (see [Skills](#skills)); `.claude/skills`: generated pointers to them.
- `docs`: development, release and CI documentation; `docs/design`: product and design decisions; `docs/archive`: completed one-off records. See [where documentation belongs](#where-documentation-belongs).
- `ASSETS.md`: provenance of all assets.

## Setup, build and test

- Unity version is pinned in `ProjectSettings/ProjectVersion.txt`. See [development](docs/development.md) for setup.
- Unity EditMode tests run in CI. Node tests: `node --test tools/<name>.test.mjs` after `npm ci --ignore-scripts`. Launcher tests: `dotnet run --project Launcher.WorkflowTests/Launcher.WorkflowTests.csproj --configuration Release`.
- C# formatting: `dotnet format whitespace . --folder` (rules in `.editorconfig`). CI checks it.
- Compilation and static inspection are allowed during development.

## Conventions

- UI text, logs, filenames and branch names are English too. Preserve third-party legal notices and proper names verbatim.
- Change the Unity version or packages only in a dedicated PR, never as a side effect of a feature. Commit `Packages/packages-lock.json` after an Editor import.
- Commit every new asset together with its `.meta` file, and commit generated scenes and asset metadata after the first Editor import. Never delete or regenerate `.meta` files; move or rename assets in the Unity Editor. Never hand-edit serialized scenes or prefabs when Editor tooling is available.
- Keep Editor agent connections (such as the Unity Pipeline package) local, Editor-only and pinned to a reviewed version.
- Store saves and settings under `Application.persistentDataPath`, never inside the install folder.
- Follow [data migrations](docs/data-migrations.md) for every persistent-data format change. Never silently reset a player's save.
- The launcher owns updates; Unity must not overwrite its running installation. Downloads and updates come only from this repository's GitHub Releases.
- Do not commit local tool configuration.

## Where documentation belongs

| File | Audience and content |
|---|---|
| `README.md` | Players: what the game is, downloads, current status, feedback and license summary. No development, build or agent instructions. |
| `CONTRIBUTING.md` | Visitors: how to give feedback and how to clone the repository. |
| `SECURITY.md` | Visitors: how to report a vulnerability privately and which versions receive fixes. |
| `AGENTS.md` | Agents: binding rules and workflow. Link to details instead of repeating them. |
| `docs/development.md` | Maintainers: setup, local tools, previews and day-to-day workflows. |
| `docs/ci-validation.md`, `docs/releasing.md`, `docs/release-test.md`, `docs/data-migrations.md` | CI, release, installation and update testing, and persistent-data procedures. |
| `docs/design/` | Product and design decisions, design guides, prompts and review records. |
| `docs/archive/` | Completed one-off records, such as finished migrations and upgrade assessments, when no other file covers them. |
| `ASSETS.md`, `ASSET-LICENSE.md`, `LICENSE` | Asset provenance and licenses. |
| Release notes | Players; generated from Conventional Commit PR titles. |

Put new documentation into the matching file instead of creating a new top-level file. Move a record to `docs/archive/` once it only describes completed work, and update links to it.

## Writing style for a public repository

- The repository is public. Use neutral, factual third person.
- Do not write "the user", "I", "we", "in this chat" or similar conversational references. Refer to approvals as "maintainers approved" or "accepted".
- Name individuals only for required attribution in ASSETS.md and license notices. Link only to public repository content, issues, PRs and public sources.
- Record decisions as dated entries with the decision and its rationale, for example "Decision (2026-12-12): …". Describe the current state in present tense.
- Keep technical documentation concise and factual. Player-facing text (README, release notes, UI) may be warm but must not promise unfinished features.

## What to commit

Commit:
- Everything the game and its builds need: `Assets` with `.meta` files, `Packages`, `ProjectSettings`, launcher and tools.
- One editable source per shipped artwork or model where one exists, in the version currently used: Blender files for models (saved with compression enabled), one layered file for images composed or masked by hand, and the script for assets produced or processed by script.
- Generated artwork with only light processing (cropping, scaling, alpha cleanup) has no editable source: commit the final asset, record its prompt in `docs/design` and its provenance in ASSETS.md.
- Scripts that regenerate assets, and provenance in ASSETS.md.
- A few small images in documentation that support a decision, preferably JPEG or WebP of about 1 MB or less.

Do not commit:
- Videos or review recordings. Attach them to PR or issue comments instead.
- Rejected variants, intermediate states, raw generator outputs or image series from review rounds.
- Files that can be regenerated from a committed source and script.
- License secrets, build output, `Library`, `Temp` or `Logs`.

A single file larger than 10 MB needs a justification in the PR description. When a file is removed, also remove its ASSETS.md entry, but keep the entries of shipped assets derived from it.

## Assets and licensing

- Use only original or generated assets, or assets whose license allows public source redistribution.
- Record asset source, generator or model, date, license and human creative decisions in ASSETS.md.
- Keep ASSETS.md a record of the current state: one entry per current asset or asset group, updated in place when the asset changes. List every third-party source in its table. Put review history and prompts in `docs/design`, not in ASSETS.md.
- No unlicensed characters, brands, fonts, music or copied code. Preserve the notices of dependencies.

## Planning

- GitHub milestones and the [implementation plan](docs/design/implementation-plan.md) define current priorities. Ask before starting work outside the current milestone.
- Record product decisions in `docs/design`.

## Issue-to-PR workflow

Follow the [implement-issue skill](.agents/skills/implement-issue/SKILL.md) for the work itself.

1. Before editing, also check active branches and identify overlapping files, shared Unity assets, project settings and integration points.
2. The unit of work is a coherent feature, not an issue. Several related issues may share one branch and one PR. Reuse an existing feature branch or PR instead of opening competing work.
3. Update asset provenance together with the feature. Do not expand into unrelated issues.
4. Open a draft PR early for multi-issue features. Use "Closes #123" only for fully completed issues and list incomplete ones as remaining work. Keep the title, summary and checklist current.
5. The PR title describes the complete user-visible result; keep implementation details in the PR description. [Releasing](docs/releasing.md) describes how titles determine the version.
6. When implementation, documentation and self-review are complete, merge current `main` normally into the feature branch, resolve conflicts preserving both features' intended behavior, and update the PR's integration notes and remaining risks. Then mark the PR ready for review.
7. Ready PRs validate automatically on creation and each relevant change; draft PRs skip full validation. Inspect the results and fix failures. Every test and both Windows and Linux player and launcher builds must pass on the exact PR revision.
8. Report the PR URL, implemented issues, documentation changes, validation results and remaining blockers. "Implement issue #123" authorizes work up to a validated ready PR, not merging or releasing.

## Review, merge, workflows and releases

- A squash merge into `main` requires the `ci` and `pr-title` statuses on the exact head, resolved review threads and one approving review from a maintainer other than the PR author. Only the automatic updates of [Gantryline](https://github.com/LeonHorner/gantryline) need no review.
- When asked to merge, agents use squash merge and the validated head SHA. Merging into `main` is squash-only.
- Agents never start or publish releases. Releases are started by a person; see [releasing](docs/releasing.md).
- Never delete `main` or bypass repository rules.

## Git safety

- Inspect the working tree before switching branches. Stage only task-related files.

## Parallel work and ownership

- Before editing, establish component boundaries and any overlap in the PR's coordination notes; independent changes may simply say none.
- Concurrent agents use separate Git worktrees and isolated Unity project directories. Each working copy owns its `Library`; never share a mutable `Library` directory or run Editors against the same project concurrently.
- Prefer small, stable interfaces to modifying another agent's component. Avoid simultaneous ownership of shared entry points, scenes, prefabs, `.meta` files, package configuration and project settings. Never create competing metadata for the same Unity asset or silently replace another feature's changes.
- Ask before resolving merge conflicts in scenes, prefabs or `.asset` files.
- If tasks must change the same component, name an integration owner in the PR coordination notes or sequence the tasks with blocked-by relationships. Create a separate integration issue only for meaningful independent work.

## Design references

- For level layout, terrain, platform collision, moving supports, camera corridors or scenic landmarks, start with the [level design guide](docs/design/level-design-guide.md).
- For Mika animation work, first read the 2026-10-24 rejection and replacement workflow in [art direction](docs/design/art-direction.md) and [Mika animation](docs/design/mika-animation/README.md). The cutout/IK rig and optical-flow run experiments were rejected; passing contact tests does not make their artwork accepted. Follow the recorded run-loop review gate before gameplay integration.
- For release operations, follow [releasing](docs/releasing.md). Smoke-test actual Windows and Linux installs and N → N+1 updates before claiming update support is verified.

<!-- gantryline:start (shared rules, overwritten by updates; own rules belong outside) -->

## Shared rules

These rules are the same in every project. Where the project's own rules in this file differ, they win.

### Content

- Use English for all repository content: code, comments, documentation, commits, pull requests and maintainer-authored issues, even when instructions are given in another language. Translate user-facing text the way the project does.
- Write neutrally and factually for readers without context: no references to private conversations, agent sessions or individuals.
- Never commit secrets, credentials, personal or production data, or machine-specific paths. Test data is synthetic, and examples use placeholders.
- Keep the project small. Add structure and dependencies only for a concrete, current need. Pin new dependencies to a version and check their license.
- Record decisions with their date and rationale where the project keeps them.

### Changes

- Read the issue, its acceptance criteria, its blocked-by relationships and related open pull requests before editing. Do not start an issue whose blocking issues are open unless asked. Track such dependencies only with GitHub's blocked-by relationships.
- Ask before choosing when a requirement is ambiguous, contradicts a recorded decision or needs a product choice.
- Never work directly on `main`. Keep a pull request to one coherent change without unrelated cleanup. Upgrade major versions of toolchains and frameworks in a pull request of their own.
- Tests and documentation change together with the behavior they describe. When a convention changes, update its rule or skill in the same pull request.

### Checks

- Never claim that a check passed without running it. Say what could not run and why.
- Never skip, disable or weaken a check, and never repeat it until it is green. Fix the cause or report it.
- If CI fails on `main`, fixing or reverting the cause comes before any other work.

### Git and pull requests

- The pull request title is an English Conventional Commit that describes the complete change. It becomes the squash commit and the release note. Use `!` or a `BREAKING CHANGE:` footer only for a breaking change.
- Update a branch by merging `main` into it. Never force-push, rewrite published history or discard the changes of others.
- Open pull requests and mark finished ones ready for review without asking, even though this starts the automatic checks.
- Merge, start a workflow by hand, release, deploy or change repository settings only when explicitly asked.
- Never submit an approving review. That is up to a person.

### Workflows

- Never use `pull_request_target`, `workflow_run` with code from a pull request, or self-hosted runners. Pull requests from forks get no secrets and only a read-only token.
- Give each workflow and job only the permissions it needs. Pin actions to a full commit SHA with the version in a comment.
- Pass untrusted values such as titles, branch names and issue text to scripts through `env`, never through `${{ }}` inside `run`.
- Never print secrets. Use them only in jobs that run on `main` or are started by a maintainer.

### Agent files

- `AGENTS.md` holds the rules for all agents. `CLAUDE.md` contains only the line `@AGENTS.md`; add no other tool-specific instruction files.
- Skills live in `.agents/skills/`. After adding, renaming or removing one, or changing its `name` or `description`, run `node .agents/sync-skills.mjs`, which writes the pointers in `.claude/skills/`.
- This block and the files marked as shared are maintained in [Gantryline](https://github.com/LeonHorner/gantryline) and overwritten by its updates. Change them there. What only this project needs belongs outside the block, or into the `PROJECT.md` next to a shared skill.

<!-- gantryline:end -->
