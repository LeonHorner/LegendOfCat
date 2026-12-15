# Background art implementation handoff

## Assignment

The owner requested a complete plan and transfer to another agent on 2026-12-06.
Take over **issue #73 / draft PR #97 / `feat/golden-river-backgrounds`**.
The objective is a unified background style across the whole level, including
scenic landmark artwork, preserving every special place and all accepted
platforms/gameplay. The previous narrow forest trial is a reference, not the
finished runtime implementation.

This handoff is self-contained for an independent AI environment. It requires no
access to the originating conversation, model memory or internal sub-agent. No
internal agent is continuing implementation. Maintainers clarified that the next
implementation owner will be an independent agent selected by them.

Start with [the authoritative full-level plan](full-level-plan.md). It contains
the complete section/landmark map, style standard, native-density and connection
contracts, integration boundaries, milestones, review gates and acceptance matrix.
Do not treat historical pending/finished statements elsewhere as overriding it.

## Portable checkout and local worktree option

Repository: https://github.com/LeonHorner/LegendOfCat

Fetch and check out the existing remote branch `feat/golden-river-backgrounds`.
Read this file and full-level-plan.md from the latest pushed branch revision,
then inspect issue #73 and draft PR #97. Use an isolated clone/worktree with its
own Unity Library. Local Windows paths below are optional conveniences on the
original machine; they are not required on another machine or cloud environment.

The original checkout is `D:/Codex/worktrees/03e1/LegendOfCat`. A Unity preview
may remain open there; do not close it, reuse its Library, or start a second
Editor against that project. The previous owner leaves that checkout detached at
the handoff revision after saving/pushing the planning documents.

An already prepared local receiving checkout is
`D:/Codex/worktrees/background-handoff/LegendOfCat`, on the existing feature
branch. On this machine use it explicitly as the work directory. On another
machine use your own isolated checkout. The previous internal agent was stopped;
the next independently selected agent takes background integration ownership.

Before writing, verify git status, branch/HEAD, origin tracking, open PRs and
native blocked-by relationships. Preserve unexpected local changes. Read
AGENTS.md and the design references required there. Keep all repository content
English. Do not fork another background feature branch or open a competing PR.

## What exists

- Code/art snapshot before this planning pass: `4e183a72ec12c81ebbf9336f84967f3320b08ba1`.
  The handoff branch also contains the subsequent full-level plan commit.
- Approved concept images: `examples/a-wooded-ridges.png` and `b-open-ruins.png`.
- Accepted initial actual Unity trial: `ascent-review/` and owner live play.
- New connected candidate: `checkpoint-connection-review/`; acceptance of this
  extension remains open. It spans camera x 1076.40 to 1200.30, through checkpoint
  2, using 3960x724 near/far sources at 100 texels/unit.
- `Assets/Game/Editor/BackgroundAscentReview.cs` supplies menu commands to capture
  the isolated real course or play from ascent platform 77, with local R retry.
  Its output currently targets checkpoint-connection-review, not the old folder.
- Art is under `Assets/Game/Editor/BackgroundAscentArt/`, excluded from player
  packages. Source PNGs, generated continuations, connected exports and Unity
  metadata are committed; editable PhotoCraft sources are in `sources/`.
- `tools/prepare-background-ascent-connection.ps1` reproduces native composition
  with installed PhotoCraft CLI 0.24.1. Exact prompts and provenance are committed.
- No production SceneryRenderer, serialized scene, platform, persistent format
  or player-level background has been replaced by this feature yet.

## Evidence limits and known integration work

Thirteen scenery regression tests passed during development. Five route views,
120 camera-sweep frames and source-coverage assertions passed; split/control
mean RGB error was 0.012972/255. These are not full traversal, source-join aesthetic
approval, whole-level coverage, packaged quality, 4K or final merge validation.
The last scene-save guard compiled in a live Editor after the test run.

The Editor trial follows camera y fully, whereas production background coupling
changes after x=425. Do not silently port the trial model over production. Existing
mill/willow shader masks, gate/checkpoint/counterweight registration and footprint
support need explicit attention when their source artwork changes. The stone cat
king is baked into the old valley panorama; its GameObject is only a non-rendering
review anchor. Record it as an embedded motif in the inventory and preserve both
the statue and its supporting castle when replacing that panorama.

Large old scenic paintings (30–70 units wide) are below the trial's native detail
budget if reused as small textures. Plan enough native artwork/pieces rather than
scaling them up. The full-level plan explains resolution and memory constraints.

## First implementation steps

1. Acknowledge branch/PR ownership and inspect the complete plan plus approved
   images/evidence in the receiving checkout.
2. Audit the plan for omissions or contradictions using current source and open
   PR boundaries. Report concrete corrections before modifying its requirements.
3. Execute the first milestone: a whole-route asset/camera inventory
   and composition map, followed by one supported background ruin joined to the
   new forest for owner review. Do not mass-generate the entire level immediately.
4. Report the inventory/map and prepare the bounded forest-plus-architecture
   Unity sample. Request owner visual review at that gate before mass production.
   You may work autonomously within the approved plan; you do not need the
   original agent to explain or authorize routine implementation choices.

After the landscape-plus-architecture sample is accepted, execute milestones
2–4 from the full-level plan. Keep PR #97 draft until implementation and visual
acceptance are complete. Before ready, normally merge current main and pass all
exact-head Unity, Windows/Linux player/launcher/package and merge-ready gates.

## Coordination and permissions

#72 / PRs #79 and #90 own cave layout and local art; #89 owns audio/pause/finish
and pause-aware clocks; #94/#95 own campaign/results and curiosities. Recheck their
current heads before shared-file edits. Native blocked-by relationships are the
only dependency graph; none existed for #73 at the planning audit. The receiving
audit confirmed that PR #90 also changes SceneryRenderer and MovementCourse;
PR #89 changes those files, CatCamera and scene regression tests. Compare their
current heads and reconcile these integration points before runtime background
work.

Maintainers stopped Computer Use with physical Escape. No fresh desktop input is
authorized merely by this handoff. Leave the old preview alone and request fresh
desktop interaction only when needed. Use CLI/Editor batch tooling in the new
isolated project where possible. The previous work used built-in OpenAI ImageGen
(exact model identifier unavailable) and PhotoCraft CLI 0.24.1 for native layer
composition. The connected PhotoCraft bridge was unavailable; the installed CLI
worked at `C:/Program Files/PhotoCraft/photocraft-cli.exe`. An independent agent
needs its own authorized image-generation and composition capabilities, the pinned
Unity 6000.3.27f2 and GitHub access for PR work. It may inspect all committed PNGs,
prompts and evidence without those authoring tools. Record any new tools/models
and provenance; do not assume access to tools or credentials from earlier sessions. Do not
search/read authentication tokens to reconnect a tool. Other operating systems
must adapt the reproduction commands and accurately report unavailable checks.

No merge or release authorization exists. Keep issue #73 and parent #16 open.
