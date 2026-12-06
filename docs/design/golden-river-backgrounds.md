# Golden River background improvement proposal

## Superseded scope — whole-level plan now authoritative

The owner approved a unified whole-level background art pass on 2026-12-06,
retaining the ideas and special places while rebuilding their background
presentation in the new style. The [full-level plan](golden-river-backgrounds/full-level-plan.md)
and [agent handoff](golden-river-backgrounds/handoff.md) now govern implementation.
The earlier spot-repair recommendations below are historical context. PR #97
owns this feature on `feat/golden-river-backgrounds`; the current work is no
longer limited to repairing a few ridges or leaving the introduction unchanged.

## Connected checkpoint preview — 2026-12-06

The owner accepted the initial actual Unity appearance after playing it and
authorized extension through checkpoint 2. Two independently generated next
paintings now extend the original layers via a 384-pixel shared context. Native
PhotoCraft documents preserve editable source layers and overlap masks; the
3960 x 724 exports retain 100 texels/unit and the original source registration.
See [checkpoint connection review](golden-river-backgrounds/checkpoint-connection-review/README.md).
Five actual route views and a full forward/reverse camera sweep check source
coverage and panel sampling through the checkpoint. The authored connection is
a new visual-review candidate; the earlier route, later finale and whole-level
integration remain open. No player-facing level replacement is shipped yet.

## First implementation trial — 2026-12-06

The owner authorized starting the first section. An Editor-only trial now renders
the actual late-ascent course with two newly generated transparent landscape
planes. See [Unity before/after evidence and reproduction](golden-river-backgrounds/ascent-review/README.md).
Imported sources retain native dimensions and aspect; 100 texels per course unit
exceeds the unchanged camera's approximately 98.18 demand at 1080p. A scripted
forward/reverse camera sweep compares adjacent shared-source panels against a
continuous control. The current maximum mean RGB error is 0.003510 / 255, below
the 0.1 threshold. This does not verify transitions to independently generated
artwork or to the existing whole-level backgrounds. No runtime scene, platform,
gameplay renderer or player-package asset has been replaced. Visual review of
the actual Unity result remains open before widening coverage.

## Status and scope

Planning pass for [issue #73](https://github.com/LeonHorner/LegendOfCat/issues/73),
2026-12-06. The owner reports angular, unattractive background areas, especially
in the second half of the level. The owner approved both background concept
directions and their visual quality on 2026-12-06. Actual Unity integration and
whole-level acceptance remain outstanding; #73 is not complete.

Two [background concept examples](golden-river-backgrounds/examples/README.md)
were generated on 2026-12-06 for owner review: wooded ridges and open ruins.
They are paintovers, not new Unity captures. Approval covers their background
direction and quality; generated changes to gameplay surfaces or Mika are not
implementation requirements.

## Owner quality requirements and proposed first sections

The owner permits generating many paintings where useful, requires retaining
the examples' quality without visible pixelation or stretched artwork, and
requires matching edges without sudden scenery changes.

Author to the actual camera envelope and target display resolutions. Establish
and verify sufficient imported texel density in Unity, preserve native artwork
proportions, and add authored coverage when needed rather than stretching an
image over a longer section. Check effective platform import settings, render
scale, filtering and packaged texture dimensions before attributing softness to
the source art. Assess texture memory and frame pacing as the inventory grows.

Build adjacent images from shared overlapping landscape context with registered
horizons, terrain forms, lighting, palette, brushwork and scale. Review joins
across every affected depth plane during forward/reverse motion and changes in
camera height. Generate/edit a shared transition where needed; do not rely on
an arbitrary crossfade to conceal incompatible scenery. The scene must remain
spatially coherent at the seam in both travel directions.

Recommended implementation order, pending the owner's response:

1. Late ascent matching the reported angular-ridge screenshot: a bounded trial
   of concept A that establishes quality, scale and one adjacent-image join.
2. Checkpoint 2 into roof gardens: establish the second half's open valley view
   and a continuous handoff from the improved ascent.
3. Courtyard and watchtower/crown: apply concept B's quieter supported ruins and
   valley openings, retaining each section's identity.
4. Final gateway and remaining continuity pass: frame the destination and review
   the complete route, including the introduction's connections and eventual
   compatible cave integration.

Branch: `feat/golden-river-backgrounds`, based on current `origin/main`
`7abd3fbd406d45615bb189c6f1311e26cc5eefcc`. The old local
`feat/level-one-background-study` branch contains historical prototype work;
its selected scenery was integrated through #54 and the standalone study retired
through #63. PR #97 now owns #73.

Preserve the accepted platforms, collisions, route, checkpoints, moving supports,
camera gameplay behavior, Mika presentation and foreground water. Retain the
painted golden foliage, blue-violet stone and teal ivy. This is a background art
and composition feature under #16, not a platform or level-layout redesign.

## Evidence inspected

- The owner's attached gameplay screenshot: long, conspicuously straight ridge
  segments and abrupt changes of slope contrast with the painted platforms.
  The remote hills read as broad bands behind a much more textured forest.
- Existing [ascent views](golden-river-main-route/ascent-evidence/) and finale
  views [0](golden-river-main-route/finale-evidence/finale-0-960.png),
  [8](golden-river-main-route/finale-evidence/finale-8-960.png),
  [16](golden-river-main-route/finale-evidence/finale-16-960.png) and
  [20](golden-river-main-route/finale-evidence/finale-20-960.png): angular ridge
  contours recur; large architecture and dense vegetation often occupy most of
  the later frame. Background masonry can compete with playable stone.
- Runtime panoramas: `near-extended-panorama-v1.png` (14332 x 1448) and
  `far-extended-panorama-v1.png` (6392 x 724). Their overall forested composition
  is worth retaining; changes should target visible weak areas.
- `SceneryRenderer.Initialize` uses segmented near-panorama UV registration to
  preserve earlier artwork while extending coverage. `ApplyView` changes vertical
  background coupling at camera-local x = 425. These are inspection targets for
  stretching and motion discontinuities, not established causes of this report.
- [Finale art history](golden-river-main-route/finale-art.md) records contour-mask
  edits at extension joins. Review those source masks before repainting whole
  panoramas. Layered sources are in `golden-river-main-route/sources/`.

The saved gameplay captures are historical implementation evidence. No fresh
Unity traversal, current-player recording, performance measurement or build was
performed for this planning pass. In-motion seams, popping, filtering and the
actual imported resolution still require reproduction in the current player.

## Recommended visual changes

| Priority | Change | Intended result |
| --- | --- | --- |
| 1 | Repaint the exposed angular ridge sections and repair their authored alpha contours, including extension joins. Use irregular wooded slopes and occasional rock outcrops with coherent scale. | Natural painted silhouettes without long ruler-straight cuts or abrupt skyline steps. |
| 2 | Recompose the second half with alternating open valley views and sheltered ruin sections. Let selected windows, arches and broken walls reveal quieter distant scenery. | More spatial depth and visual rhythm instead of a continuous wall of similarly detailed scenery. |
| 3 | Separate depth through authored values and detail: distant blue-lavender hills, a quieter forest middle distance and selected warmer landmarks. | Clearer depth while landing edges and Mika retain the strongest local readability. |
| 4 | Give the existing roof gardens, courtyard, crown and gateway distinct background compositions. Reuse suitable paintings and show each recognizable landmark once. | The later journey feels intentional and varied without adding unrelated structures everywhere. |
| 5 | Repair coverage, scale and transitions where fresh motion review identifies faults. Preserve supported building bases and native proportions. | Continuous scenery during forward/reverse travel, height changes and falls. |

Avoid a global blur pass: it would hide brushwork without repairing silhouettes
or composition. Do not revive faded building feet, broad crossfades, mirrored
landmark repetition, pale realistic mountains or player-triggered scenery reveals.
Keep sky/valley/canopy travel at 0.05/0.14/0.08 and the finale ruin at 0.22 as the
baseline. Any proposed factor or composition-model change needs an explicit
visual comparison and owner decision.

## Section proposals

| Section | Proposed treatment |
| --- | --- |
| Introduction | Preserve its established river, forest and landmarks; repair only confirmed contour or continuity defects. |
| Later ascent | Replace exposed geometric ridge cuts with varied wooded contours; reveal more distant valley as elevation rises. |
| Checkpoint 2 and roof gardens | Establish a readable distant destination and an open valley interval before the denser ruins. |
| Courtyard | Retain shelter and architectural identity; simplify the backdrop behind landing edges and use selected openings for depth. |
| Broken crown and watchtower | Alternate architecture with quieter forest/valley openings; keep the supporting hills visible and distinct from jump routes. |
| Final gateway | Frame the existing destination with restrained warm light and a calmer surrounding composition; completion effects remain #74's scope. |

These are recommendations, not accepted new scenic layouts. The proposed balance
is a forested ruin world with more breathing room in its second half.

## Implementation and review sequence

1. Capture the current main-route baseline in Unity 6000.3.27f2: introduction,
   late ascent, checkpoint 2, roof gardens, courtyard, crown, watchtower and exit.
   Record forward and reverse travel, skyline joins, elevated camera views and
   falls. Associate each view with camera position and revision.
2. Select two bounded trials: an exposed angular ridge matching the owner's
   screenshot, and a dense later ruin view. Compare the same camera positions
   before and after contour/artwork repair and composition changes.
3. Present both trials in actual Unity gameplay, still and moving, at 960 x 540
   and 640 x 360, with grayscale checks. Obtain feedback before producing the
   remaining artwork or settling changes to landmark placement or parallax.
4. Apply the accepted treatment section by section, then review the entire route
   and integrate compatible cave coverage once its layout is established.
5. Record original/generated asset provenance and creative decisions in ASSETS.md,
   preserve metadata, inspect Windows/Linux package contents and measure observed
   texture memory and frame pacing against the baseline. Use Editor import tooling
   for importer changes rather than hand-editing metadata or serialized scenes.
6. Add focused behavioral/render regressions for any changed coverage, registration
   or motion behavior; preserve existing layout and gameplay regressions. Complete
   exact-head Unity, Windows/Linux player/launcher and merge-ready checks only
   after implementation, integration and visual review are complete.

## Coordination notes for the eventual PR

This feature owns the surface background paintings, their source documents and
scoped background presentation. Planning currently changes only this document.

- #72 / PR #79 and its follow-up PR #90 own cave layout, local cave artwork,
  shore integration and related review tooling. Their incomplete cave acceptance
  stays with that work; do not edit their geometry or replace their assets here.
- #74 / PR #89 owns audio, pause, finish presentation and pause-aware scenery
  clocks. Preserve those hooks when integrating changes in SceneryRenderer.
- PRs #94 and #95 own campaign/results and keepsakes. Coordinate any shared
  entry-point or documentation changes without taking over their behavior.
- SceneryRenderer, ASSETS.md, shared review tools and any shared Unity assets need
  sequential edits or a named integration owner in the PR before implementation.
  This branch is the integration owner for its background changes; it does not
  claim other branches' components. Keep each worktree's Unity Library isolated.

GitHub reported no native blocked-by relationships for #73 on 2026-12-06. Recheck
relationships, active branches and open PR heads before implementation. Keep the
eventual PR draft until visual acceptance and implementation are complete. This
planning request does not authorize merging or releasing.
