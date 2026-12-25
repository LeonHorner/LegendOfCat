# Agent instructions

AGENTS.md is the single instruction file for all AI coding agents in this repository. Do not add tool-specific instruction files such as CLAUDE.md or GEMINI.md.

## Skills

Shared agent skills live in `.agents/skills/` and are edited only there. Claude Code discovers skills only in `.claude/skills/`, which holds generated pointers: after adding, renaming or removing a skill, or changing its `name` or `description`, run `node tools/sync-claude-skills.mjs` and commit the result. CI checks the pointers.

| Skill | Use it when |
|---|---|
| [implement-issue](.agents/skills/implement-issue/SKILL.md) | implementing an issue, feature or bug fix (test cases, test-first development, self-review) |
| [testing](.agents/skills/testing/SKILL.md) | writing or reviewing tests, or making game code deterministic |
| [asset-provenance](.agents/skills/asset-provenance/SKILL.md) | adding, changing or removing artwork, models, sounds or interface graphics (license, sources, prompts, `.meta` files, ASSETS.md) |
| [playtest-review](.agents/skills/playtest-review/SKILL.md) | reviewing a level or gameplay feature for usability, playability and accessibility, or preparing a maintainer playtest |

When a convention changes, update its skill in the same pull request.

## Project overview

LegendOfCat is a 2D adventure platformer starring Mika the cat, built in Unity for Windows x64 and Linux x64. A separate .NET launcher starts the game and owns installation updates. Stable and beta builds are published only through this repository's GitHub Releases. The repository is public, and the code and assets are licensed for noncommercial use (see LICENSE and ASSET-LICENSE.md).

Before gameplay or visual work, read [game direction](docs/design/game-direction.md), [art direction](docs/design/art-direction.md) and the [implementation plan](docs/design/implementation-plan.md).

## Repository map

- `Assets/Game/Scripts`: game runtime code. `Assets/Game/Editor`: Editor tooling. `Assets/Game/Tests/Editor`: EditMode tests.
- `Assets/Game/Resources`, `Assets/Game/Scenes`: game content.
- `Launcher`, `Launcher.WorkflowTests`: desktop launcher and its tests.
- `tools`: build, packaging, release and validation scripts with their tests.
- `art`: editable sources of shipped artwork and models.
- `.agents/skills`: shared agent skills (see [Skills](#skills)); `.claude/skills`: generated pointers to them.
- `docs`: development, release and CI documentation; `docs/design`: product and design decisions; `docs/archive`: completed one-off records. See [where documentation belongs](#where-documentation-belongs).
- `ASSETS.md`: provenance of all assets.

## Setup, build and test

- Unity version is pinned in `ProjectSettings/ProjectVersion.txt`. See [development](docs/development.md) for setup.
- Unity EditMode tests run in CI. Node tests: `node --test tools/<name>.test.mjs` after `npm ci --ignore-scripts`. Launcher tests: `dotnet run --project Launcher.WorkflowTests/Launcher.WorkflowTests.csproj --configuration Release`.
- Compilation and static inspection are allowed during development. Never claim that an unrun check passed.

## Conventions

- Use English for all repository content: code identifiers, comments, documentation, filenames, branch names, commits, PR titles and descriptions, maintainer-authored issues, UI text, logs and release notes, even when instructions are given in another language. Preserve third-party legal notices and proper names verbatim.
- Keep the project small. Add structure only for a concrete, current need.
- Change the Unity version or packages only in a dedicated PR, never as a side effect of a feature. Commit `Packages/packages-lock.json` after an Editor import.
- Commit every new asset together with its `.meta` file, and commit generated scenes and asset metadata after the first Editor import. Never delete or regenerate `.meta` files; move or rename assets in the Unity Editor. Never hand-edit serialized scenes or prefabs when Editor tooling is available.
- Keep Editor agent connections (such as the Unity Pipeline package) local, Editor-only and pinned to a reviewed version.
- Store saves and settings under `Application.persistentDataPath`, never inside the install folder.
- Follow [data migrations](docs/data-migrations.md) for every persistent-data format change. Never silently reset a player's save.
- The launcher owns updates; Unity must not overwrite its running installation. Downloads and updates come only from this repository's GitHub Releases.
- Do not commit machine-specific paths or local tool configuration.

## Where documentation belongs

| File | Audience and content |
|---|---|
| `README.md` | Players: what the game is, downloads, current status, feedback and license summary. No development, build or agent instructions. |
| `CONTRIBUTING.md` | Visitors: how to give feedback and how to clone the repository. |
| `AGENTS.md` | Agents: binding rules and workflow. Link to details instead of repeating them. |
| `docs/development.md` | Maintainers: setup, local tools, previews and day-to-day workflows. |
| `docs/ci-validation.md`, `docs/releasing.md`, `docs/release-test.md`, `docs/data-migrations.md` | CI, release, installation and update testing, and persistent-data procedures. |
| `docs/design/` | Product and design decisions, design guides, prompts and review records. |
| `docs/archive/` | Completed one-off records, such as finished migrations and upgrade assessments, when no other file covers them. |
| `ASSETS.md`, `ASSET-LICENSE.md`, `LICENSE` | Asset provenance and licenses. |
| Release notes | Players; generated from Conventional Commit PR titles. |

Put new documentation into the matching file instead of creating a new top-level file. Move a record to `docs/archive/` once it only describes completed work, and update links to it.

## Writing style for a public repository

- Write for a public audience without access to private chats, sessions or internal context. Use neutral, factual third person.
- Do not write "the user", "I", "we", "in this chat" or similar conversational references. Refer to approvals as "maintainers approved" or "accepted".
- Do not name or refer to individual contributors, except for required attribution in ASSETS.md and license notices.
- Do not link to private chats, agent sessions or project threads. Link only to public repository content, issues, PRs and public sources.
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
- Secrets, build output, `Library`, `Temp` or `Logs`.

A single file larger than 10 MB needs a justification in the PR description. When a file is removed, also remove its ASSETS.md entry, but keep the entries of shipped assets derived from it.

## Assets and licensing

- Use only original or generated assets, or assets whose license allows public source redistribution.
- Record asset source, generator or model, date, license and human creative decisions in ASSETS.md.
- Keep ASSETS.md a record of the current state: one entry per current asset or asset group, updated in place when the asset changes. List every third-party source in its table. Put review history and prompts in `docs/design`, not in ASSETS.md.
- No unlicensed characters, brands, fonts, music or copied code. Pin new dependencies to a version, check their license and preserve their notices.

## Planning

- GitHub milestones and the [implementation plan](docs/design/implementation-plan.md) define current priorities. Ask before starting work outside the current milestone.
- Track issue dependencies only with native GitHub blocked-by relationships, never as lists in issue bodies.
- Ask maintainers about unresolved product choices before locking them in, and record the decision in `docs/design`.

## Issue-to-PR workflow

Follow the [implement-issue skill](.agents/skills/implement-issue/SKILL.md) for the work itself.

1. Read the requested issue, linked issues, acceptance criteria, blocked-by relationships, open PRs and active branches before editing. Identify overlapping files, shared Unity assets, project settings and integration points.
2. The unit of work is a coherent feature, not an issue. Several related issues may share one branch and one PR. Reuse an existing feature branch or PR instead of opening competing work. Never work directly on `main`.
3. Implement the agreed feature, update documentation and asset provenance, and add meaningful tests for the behavior. Do not expand into unrelated issues.
4. Open a draft PR early for multi-issue features. Use "Closes #123" only for fully completed issues and list incomplete ones as remaining work. Keep the title, summary and checklist current.
5. Use an English Conventional Commit PR title describing the complete user-visible result; it becomes the squash commit and release-note entry. Keep implementation details in the PR description. `!` or an uppercase `BREAKING CHANGE:`/`BREAKING-CHANGE:` footer produces a major version; use them only intentionally (see [releasing](docs/releasing.md)).
6. When implementation, documentation and self-review are complete, merge current `main` normally into the feature branch, resolve conflicts preserving both features' intended behavior, and update the PR's integration notes and remaining risks. Then mark the PR ready for review.
7. Ready PRs validate automatically on creation and each relevant change; draft PRs skip full validation. Inspect the results and fix failures. Every test and both Windows and Linux player and launcher builds must pass on the exact PR revision.
8. Report the PR URL, implemented issues, documentation changes, validation results and remaining blockers. "Implement issue #123" authorizes work up to a validated ready PR, not merging or releasing.

## Review, merge, workflows and releases

- A squash merge into `main` requires the `merge-ready` and `pr-title` statuses on the exact head, resolved review threads and one approving review from a maintainer other than the PR author. Only the automatic updates of [Gantryline](https://github.com/LeonHorner/gantryline) need no review.
- Agents never approve PRs and merge only when explicitly asked, using squash merge and the validated head SHA. Merging into `main` is squash-only.
- Agents never start GitHub Actions workflows without asking first. The automatic validation of ready PRs is the only exception.
- Agents never start or publish releases. Releases are started by a person; see [releasing](docs/releasing.md).
- Never force-push any branch, rewrite published history, delete `main` or bypass repository rules. A normal merge from `main` into a feature branch is allowed.

## Git safety

- Never discard another contributor's changes. Inspect the working tree before switching branches.
- Stage only task-related files. Never commit credentials, license secrets, build directories or unrelated assets.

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
