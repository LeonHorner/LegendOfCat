# CI validation, safety and timing

## Workflow responsibilities

- `.github/workflows/pull-request.yml` (**Prepare merge**) responds automatically to ready same-repository PRs on opening, reopening, ready-for-review and new commits. Draft pushes skip full validation; converting to Draft invalidates merge readiness. Title and description edits do not restart it. A manual `workflow_dispatch` with `pr_number` remains available.
- `.github/workflows/pr-title.yml` (**PR title**) checks on opening, reopening, edits, new commits and ready-for-review that the title is an English Conventional Commit, because the title becomes the squash commit and release-note entry. The rule comes from the shared [Gantryline](https://github.com/LeonHorner/gantryline) action, whose updates arrive as pull requests (`.github/gantryline.yml`). Its job is the `pr-title` check.
- A per-PR concurrency group cancels superseded attempts without cancelling other PRs. Preflight resolves the live head and base, marks `merge-ready` pending on that **head SHA**, rejects fork branches and stale bases, decides the [validation scope](#validation-scope), and runs the workflow contract, release, launcher and icon tests and the agent skill pointer check before allocating Unity jobs.
- Depending on the scope, Unity EditMode tests and the Windows/Linux player builds start independently after preflight. The startup jobs then start the complete payload (self-contained launcher plus player) on native Windows and on Linux under Xvfb. The packaging jobs assemble the same Windows installer/update feed and Linux AppImage/update feed as Release, check icons, splash payload and the Windows taskbar, and run the real mounted AppImage N → N+1 update with the splash focus check, without publication.
- The final gate requires the jobs of the preflight scope to succeed and accepts only skipped or successful results for jobs outside it. It re-reads the PR head, base and draft/state and checks that the branch is still up to date. Failure and cancellation never grant `merge-ready`; an unknown scope requires every job.
- `.github/workflows/release.yml` is explicitly manual on `main` and always runs every check. After a successful version-producing plan, tests and the Windows/Linux player builds can overlap. Packaging starts only after the platform builds; publication depends **explicitly** on successful plan, tests, both platform builds and both packages. The calculated release type is checked against `allow_major` (default off); patch and minor releases are always allowed. Authorization is checked before builds and immediately before publication. The final version recheck and `stable-release` concurrency remain.
- Both GameCI Test Runner invocations pass `githubToken: ''` to suppress the redundant neutral `Test Results` check. The Action still fails on its real test result and XML/log artifacts are uploaded regardless of test outcome.

A GitHub PR check marked `merge-ready` is not permission to merge, and no PR-triggered workflow can publish a release. Main requires the `merge-ready` and `pr-title` statuses, an up-to-date branch, resolved conversations and an approving review that a later commit dismisses. Merging still requires explicit authorization and an unchanged exact head SHA.

## Validation scope

`tools/pr-scope.mjs` classifies the changed files of a PR. Renamed files count with both their old and new path.

| Scope | Changed files | Required jobs |
| --- | --- | --- |
| `docs` | Only `docs/`, `art/` or `*.md` | Preflight |
| `game` | Additionally `Assets/Game/`, except `Assets/Game/Editor/BuildGame.cs` and `Assets/Game/Branding/` | Preflight, Unity tests, both builds, both startup smoke tests |
| `full` | Anything else, including the launcher, tools, workflows, `ProjectSettings`, `Packages` and any new folder | Every job, including packaging and the AppImage update |

Every path outside these lists runs everything, so moving or adding folders can only add checks. `tools/pr-scope.test.mjs` fails when a listed path no longer exists. Preflight reads the rules from `main`, not from the PR, so a PR cannot loosen the rules that judge it; without rules on `main`, or with GitHub's limit of 3000 listed files reached, the scope is `full`. A packaging regression caused by a `game` change surfaces at the latest in the release workflow, which always runs every check.

Decision (2026-12-13): merge validation is scoped by the changed paths, and the title is checked separately. Rationale: documentation changes ran the full Unity, packaging and update pipeline, the packaging and update jobs are the slowest and the most dependent on the network, and every description edit restarted and cancelled a running validation. Game changes still run Unity tests, both builds and the startup of both platforms.

Decision (2026-12-22): `Prepare merge` no longer runs the `Real Velopack Delta` fixture jobs against published `v0.1.0` and `v0.2.0` packages. Rationale: those jobs repeated the same historical package pair rather than testing PR changes and broke when Linux runner image updates changed archive ordering; Delta feed and contract tests remain in `PR preflight`, and real Delta reconstruction remains gated in `.github/workflows/release.yml` on the newly built packages.

## Nonpublishing gate verification

`node --test tools/ci-workflow.test.mjs tools/pr-scope.test.mjs` executes the actual embedded preflight, scope and gate scripts using mock GitHub API responses. Cases include:

| Case | Required behavior |
| --- | --- |
| Exact same-repository ready head, current base, all jobs of the scope successful | `merge-ready: success` |
| Required job failed, skipped or cancelled | `merge-ready: failure` |
| Job outside the scope failed or cancelled | `merge-ready: failure` |
| Missing or unknown scope | Every job required |
| Changed files: documentation, game, launcher, rename, 3000 files, no rules on `main` | `docs`, `game`, `full`, `full`, `full`, `full` |
| Preflight failure | `merge-ready: failure` |
| Head or base SHA changed since preflight | `merge-ready: failure` |
| Draft, closed, retargeted or behind-base PR | `merge-ready: failure` |
| Draft push or fork event | No full Unity jobs |
| Release plan/test/build/package incomplete | `publish` cannot run |
| Release PR event | Not a supported workflow trigger |

The tests and structural assertions are *nonpublishing*. They cannot simulate Unity licensing, GitHub's scheduler/concurrency edge cases, runner availability, branch protection or actual installer behavior. Validate the real ready-PR run before merging.

## Timing and caches

Measured on 2026-12-12: complete Prepare merge runs took 8 to 11 minutes. Unity tests took about 5 minutes, each player build about 4 minutes, and packaging with the AppImage update about 2 to 3 minutes after the builds. Fresh GitHub-hosted runners download the `unityci/editor` image for every Unity job.

The Unity `Library` caches are keyed by the Unity version and the package files only. Before 2026-12-13 they were keyed per commit and filled 11 GB in 31 entries, above GitHub's 10 GB repository limit, while the builders still reported rebuilding the asset database. Caches created by a PR are only visible to that PR branch. Do not add Docker-image caches, self-hosted runners or custom images without reproducible evidence; Unity seats, runner capacity and storage quotas still matter.
