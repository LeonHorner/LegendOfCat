---
name: playtest-review
description: Review a LegendOfCat level or gameplay feature for usability, playability and accessibility without a formal player study - a walkthrough of every route segment, a heuristic evaluation with game-specific heuristics, an accessibility check against the Game Accessibility Guidelines and a structured maintainer playtest, with findings rated by severity and confirmed by a maintainer. Use when asked for a playtest, level review or acceptance review, before a release, or after larger level, control or menu changes.
---

# Playtest review

A review finds likely problems by inspection and by watching real play. Scripted
runs, screenshots and passing tests prove reachability, not that a level is
readable, fair or fun. Every finding stays **potential** until a maintainer
confirms it, and only a maintainer accepts a level.

## Preparation

1. Name the exact revision, the scope (level, segments, menus) and the routes:
   the main route and every optional route, such as the river cave.
2. Read the [level design guide](../../../docs/design/level-design-guide.md),
   the [game direction](../../../docs/design/game-direction.md) and the
   [art direction](../../../docs/design/art-direction.md). Their lessons and
   readability requirements are review criteria.
3. Split each route into segments between checkpoints; each segment has a
   teaching goal or challenge.
4. Get the real game in motion: **LegendOfCat > Golden River > Play whole
   Golden River level** in the Editor, or a preview build (see
   [development](../../../docs/development.md#local-windows-ui-preview)).
   Use the [developer mode](../../../docs/development.md#developer-mode) to
   jump to segments and to show colliders and camera bounds; review the final
   impression with the developer mode off.
5. Review at 960×540 and 640×360 and in grayscale, including reverse travel,
   falls and underpasses. Capture screenshots and short recordings for the
   report; attach recordings to the issue or pull request, never commit them.

An agent without Unity or a display can only review code, captures and
recordings supplied to it. State what was seen in motion and what was not.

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

Every "no" is a finding. Note the segment and the position from the
developer mode (F7).

## 2. Heuristic evaluation

Play each route at least twice: once to understand the flow, once to inspect
each segment. Check these game usability heuristics (after Pinelle, Wong and
Stach):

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

The agent prepares the session and the maintainer plays:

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
- State what was reviewed (revision, routes, window sizes, grayscale, input
  devices) and what was not.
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
