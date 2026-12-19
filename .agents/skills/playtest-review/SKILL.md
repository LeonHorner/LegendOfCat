---
name: playtest-review
description: Review a LegendOfCat level or gameplay feature for usability, playability and accessibility without a formal player study - static checks any agent can run from code and level data, captures and measurements a local agent runs with Unity in batch mode, a segment walkthrough, game heuristics, an accessibility check against the Game Accessibility Guidelines and a structured maintainer playtest, with findings rated by severity and confirmed by a maintainer. Use when asked for a playtest, level review or acceptance review, before a release, or after larger level, control or menu changes.
---

# Playtest review

A review finds likely problems by inspection, measurement and watching real
play. Scripted runs, screenshots and passing tests prove reachability, not that
a level is readable, fair or fun. Every finding stays **potential** until a
maintainer confirms it, and only a maintainer accepts a level.

## Who runs which step

Run every step your environment allows, without asking, and state in the
report which tiers ran.

| Tier | Who | Steps |
|---|---|---|
| A | Any agent, including cloud agents without Unity | [Preparation](#preparation), [A. Static review](#a-static-review), then sections 1 to 3 on code, data and existing captures |
| B | A local agent with the pinned Unity Editor | Tier A, [B. Captures and measurements](#b-captures-and-measurements), then sections 1 to 3 on the new captures |
| C | A maintainer, prepared by an agent | [4. Maintainer playtest](#4-maintainer-playtest) and acceptance |

Tiers A and B answer what can be seen in data and still images: reachability
margins, retry cost, visibility of the next landing, contrast and settings.
Only tier C judges feel, fun, confusion of a first-time player and timing of
human play. Never report a tier A or B result as player acceptance.

## Preparation

1. Name the exact revision, the scope (level, segments, menus) and the routes:
   the main route and every optional route, such as the river cave.
2. Read the [level design guide](../../../docs/design/level-design-guide.md),
   the [game direction](../../../docs/design/game-direction.md) and the
   [art direction](../../../docs/design/art-direction.md). Their lessons and
   numbers (such as the 20 percent reach reserve and 3-unit precision
   landings) are review criteria.
3. Split each route into segments between checkpoints; each segment has a
   teaching goal or challenge. The route data lives in `MovementCourse`
   (`CompletePlatforms`, `AscentPlatforms`, `LevelOneCheckpointSpawns`,
   `UpperRouteEntrance`, `UpperRouteRejoin`) and `FinaleRoute`.
4. Collect existing evidence: screenshots and recordings attached to the
   related issues and pull requests, and the review records in `docs/design`.

## A. Static review

Any agent can run these checks from the repository. Write a small throwaway
script in a scratch directory when a calculation helps; do not commit it
unless it becomes a maintained test.

1. **Reach margins.** Compute the jump envelope from `CatMotion` and
   `CatController` (run speed, jump height, gravity, coyote time, jump buffer)
   and compare every gap and rise along each route with it. Flag jumps below
   the 20 percent reach reserve, landings narrower than 3 units (2.5 for brief
   harder steps) and jumps whose headroom is blocked by a platform above.
2. **Retry cost.** For every hazard and fall, find where Mika returns (catch
   terrace, checkpoint or start) and estimate the time back to the failed jump
   from the distance and run speed. Flag long returns before hard jumps and
   waits for movers on the way back.
3. **New demands.** List where each action (run, jump, high jump, ride, wait
   for a mover, drop down) appears first, and check that it appears first
   without a fall into a hazard.
4. **Controls and settings.** Read `CatInput`, the pause and settings menus:
   remapping, keyboard and gamepad parity, pause from every state, separate
   volume controls, no required rapid tapping or long holds.
5. **Text and signals.** Check text sizes at 640×360, information shown only
   by color or only by sound, and flashing effects.
6. **Contrast of art.** Convert platform and background artwork to grayscale
   and to the 640×360 scale and compare the brightness of playable surfaces
   with the scenery behind them. Look at the results yourself.
7. **Existing captures.** Review the screenshots and recordings collected in
   preparation with sections 1 to 3, and note their revision.

## B. Captures and measurements

A local agent with the pinned Editor runs these in batch mode and inspects the
results itself.

1. **Tests.** Run the EditMode tests (see the [testing
   skill](../testing/SKILL.md)); route, collision and recovery tests show what
   is already proven.
2. **Route captures.** Run the review capture with the real runtime course:

   ```
   Unity -batchmode -projectPath <project> -executeMethod GoldenRiverReview.Record -reviewOutput <scratch-folder> [-ascentReview | -checkpointReview | -finaleReview [-finaleMotion]]
   ```

   It writes each review point at 960×540 and 640×360 and in grayscale. Run
   every variant that covers the scope. When a segment in scope, such as a new
   route, has no review point, add its points to `GoldenRiverReview` in the
   pull request that changes the segment.
3. **Menu and finish captures.** Build the development player with
   `BuildGame.BuildPreview` (see
   [development](../../../docs/development.md)) and use `--preview-view` and
   `--preview-capture` for menus and the level exit.
4. **Inspect every image.** Answer the segment questions 1, 2 and 4 and the
   visual heuristics 4 and 10 for each capture, compare color and grayscale,
   and check that the next landing is in view at each takeoff point.
5. Keep captures in the scratch folder; attach the relevant ones to the issue
   or pull request with the report and never commit review series.

## 1. Segment walkthrough

For every segment, answer as a first-time player who knows platformers but not
this level:

1. Is it clear where to go next?
2. Is the next landing, hazard or mover visible before the jump that needs it?
3. Is it clear which action the segment asks for (run, jump, ride, wait), and
   is that action already taught?
4. Does the game confirm success (landing, checkpoint pulse, progress, sound)?
5. Is a failure understandable, and how long does recovery take (local catch
   terrace, checkpoint, or restart of a longer section)?

Every "no" is a finding. Note the segment and the world position (from
the route data or the developer mode, F7). Questions 3 and 5 can be answered
from data; questions 1, 2 and 4 need captures or play.

## 2. Heuristic evaluation

Check these game usability heuristics (after Pinelle, Wong and Stach).
Tiers A and B can check heuristics 2, 4, 5, 6, 8, 9 and 10 from code, data and
captures; heuristics 1, 3 and 7 and how the playability items feel need play
and belong to the maintainer playtest unless a measurement settles them.

1. Actions get consistent, immediate responses.
2. Players can adjust video, audio and difficulty-related settings.
3. Enemies, movers and other game-controlled objects behave predictably.
4. The view shows what the current action needs; nothing important is hidden.
5. Players can skip non-playable and frequently repeated content.
6. Controls are intuitive and can be remapped.
7. Controls are easy to manage, with suitable sensitivity and responsiveness.
8. The game shows the player's status: progress, checkpoint, time.
9. The game teaches its actions and offers help when needed.
10. Visuals are easy to interpret and need no micromanagement.

Also check playability (after the PLAY heuristics of Desurvire and Wiberg):

- Challenge rises gradually; each new demand is introduced safely first.
- Failure feels fair: the cause is visible and the player can tell what to
  change.
- Retry cost matches the challenge; no long walks or waits to try again.
- The pace varies between tension and rest; optional exploration is rewarded
  and never required.
- The player feels in control of Mika, and Mika's animation never delays input
  or hides collision timing.

## 3. Accessibility check

Check the basic level of the [Game Accessibility
Guidelines](https://gameaccessibilityguidelines.com/) and note which ones the
game meets:

- **Motor:** remappable controls, no required rapid tapping or long holds,
  generous timing windows, pause available everywhere.
- **Cognitive:** actions taught before they are tested, clear goals, text
  readable at the player's own pace.
- **Vision:** important information never by color alone (check grayscale),
  sufficient contrast of text and playable surfaces, readable text size at
  640×360, no strong flashing.
- **Hearing:** no essential information by sound alone, separate volume
  controls.

A missing accessibility feature is a finding with a severity. Whether to add
it is a product decision for maintainers; propose it, do not implement it as
part of the review.

## 4. Maintainer playtest

The agent prepares the session from the findings of tiers A and B, and the
maintainer plays:

1. List the tasks: for example, a first complete run without developer mode,
   a run with every optional route, deliberate falls at each segment, pause,
   restart, retry and the return to the menu.
2. While playing, the maintainer thinks aloud; the agent or a recording notes
   time per segment, failures and their cause, recovery cost, waiting, unclear
   landings and moments of confusion, against the revision.
3. Distinguish first-run time, retry time and optional-route time.
4. Rapid iteration (RITE): when a problem and its fix are clear, fix it before
   the next session and check in that session that it is solved and caused no
   new problem.
5. Play in the Editor with **LegendOfCat > Golden River > Play whole Golden
   River level** or in a preview build. The [developer
   mode](../../../docs/development.md#developer-mode) jumps to segments and
   shows colliders and camera bounds; judge the final impression with it off.
   Review at 960×540 and 640×360 and in grayscale, including reverse travel,
   falls and underpasses. Attach recordings to the issue or pull request, never
   commit them.

## Severity

Rate each finding from 0 to 4, considering how often it occurs, how much it
hinders players and whether they overcome it once or every time:

| Rating | Meaning |
|---|---|
| 0 | Not a problem |
| 1 | Cosmetic; fix if time allows |
| 2 | Minor; low priority |
| 3 | Major; fix before the level is accepted or released |
| 4 | Blocks play; fix before anything else |

## Report

Write the report as a table, one finding per row, sorted by severity:

| # | Route, segment and position | Finding | Heuristic or guideline | Severity | Evidence | Suggested fix |
|---|---|---|---|---|---|---|

- Merge duplicates that appear in several segments into one finding.
- State the tiers that ran and what was reviewed (revision, routes, window
  sizes, grayscale, input devices), and what was not.
- Post the report on the issue or pull request. Mark every finding as
  potential; the maintainer confirms or rejects it. Confirmed findings of
  severity 2 or higher become issues or remaining work; severity 3 and 4 block
  acceptance. Record accepted product decisions as dated entries in
  `docs/design`.

## Sources

- David Pinelle, Nelson Wong and Tadeusz Stach, *Heuristic Evaluation for
  Games: Usability Principles for Video Game Design*, CHI 2008.
- Heather Desurvire and Charlotte Wiberg, *Game Usability Heuristics (PLAY)
  for Evaluating and Designing Better Games*, HCI International 2009.
- Michael Medlock et al., *The Rapid Iterative Test and Evaluation Method*,
  in *Cost-Justifying Usability*, 2005.
- *Game Accessibility Guidelines*, gameaccessibilityguidelines.com.
- Jakob Nielsen, *Severity Ratings for Usability Problems*, Nielsen Norman
  Group.
