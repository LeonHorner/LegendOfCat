# Golden River: unified whole-level background plan

## Decision and authority — 2026-12-06

The owner approved a complete background art pass after observing the strong
style difference between the new forest trial and the old scenery. Preserve the
level's ideas and special places while rebuilding their background presentation
in one coherent painted style. The owner requested this complete plan and a
handoff to another agent. Continue **issue #73, branch
`feat/golden-river-backgrounds`, draft PR #97**; do not create competing work.

This document supersedes the earlier spot-repair proposal in
`../golden-river-backgrounds.md`. AGENTS.md, game-direction.md, art-direction.md,
implementation-plan.md and level-design-guide.md remain authoritative. Native
GitHub blocked-by relationships remain the dependency source of truth.

## Desired result and protected scope

From the first view to the exit, Golden River should look like the same painted
world: warm afternoon light, gold foliage, teal forest and blue-violet shaded
stone, with naturally connected scenery, consistent scale and clear depth.

The full surface background is in scope: sky/cloud presentation, far ridges,
valley/forest planes, supported background hills, scenic architecture, landmark
vegetation, their compositing and transitions. Evaluate every old background
asset against the new standard; retain an asset only if it actually matches.
Repaint/rebuild scenic landmarks where necessary, retaining their identities.
Reusing their old oversized bitmaps unchanged is not the plan.

Preserve accepted playable platforms and their art, terrain/collisions, motor,
camera gameplay framing, movers, checkpoints, entrance/exit contracts, foreground
water/recovery, Mika and animation, menus, pause/audio, results and curiosities.
Background work must not move or reinterpret actual landings. Preserve existing
Easter Eggs, their unique placement and behavior; introduce no new jokes or lore.
No new rendering framework, gameplay ability, scene-wide geometry redesign or
persistent-data format is needed.

The stone cat king is baked into the existing valley panorama; its GameObject
is only a non-rendering review anchor. Inventory it as an embedded motif and
preserve both the statue and its supporting castle when replacing that panorama.

## Visual standard

The approved reference set is `examples/a-wooded-ridges.png`,
`examples/b-open-ruins.png` and the initial actual Unity ascent trial. The owner
accepted the initial live appearance. The extended checkpoint connection is a
candidate awaiting its own review, not blanket approval of all future artwork.
Generated cat/platform details in the concepts are not replacement requirements.

| Attribute | Standard |
| --- | --- |
| Medium | Cohesive hand-painted 2D; visible intentional brushwork, organic contours, consistent rock/tree anatomy. |
| Light | One warm afternoon lighting direction and compatible highlights/shadows across neighboring images. No unexplained time-of-day jumps. |
| Palette | Gold leaves/highlights, dark teal foliage and violet stone; cool lavender distance. Compare rendered values as well as hues. |
| Detail | Gameplay remains crisp and dominant. Near scenic landmarks have readable forms; middle distance is quieter; far ridges have less contrast and detail. Avoid a wall of uniformly sharp trees. |
| Scale | Trees, masonry blocks, arches and brush marks retain coherent perceived scale across panels and places. No stretched landscape or oversized low-resolution landmark. |
| Depth | Several believable planes and open valley intervals. Architecture has supported bases and transparent openings. Foreground/background separation works in grayscale. |
| Variation | Distinct places within the same style, alternating open views and sheltered ruins. Recognizable landmarks appear once. |

Create a small style sheet using the approved examples plus a new representative
background ruin integrated with the forest. Document palette/value hierarchy,
brush scale, tree/stone vocabulary, lighting and rejected mismatches. Reuse this
sheet in every generation/edit brief. Do not mass-produce art before the ruin
sample is reviewed in actual Unity gameplay.

## Complete section and landmark map

These are composition briefs, not authority to change playable layout. Extract
exact current camera ranges and anchors from code before drawing final coverage.
The introduction anchors 84/216/342 and fortress anchor 800 are current code
references, not alternative routes. Derive later ranges from MovementCourse and
FinaleRoute instead of hard-coding estimated distances into new production art.

| Section / place to retain | Background treatment | Transition to author and review |
| --- | --- | --- |
| Opening river valley | Establish the new forested palette, modest hills and welcoming open depth; review the old sky's softness against new native-detail scenery. Preserve river/shore interaction. | Opening camera bounds and scenery beyond the left boundary; woodland approach to the mill. |
| Watermill | Keep the recognizable mill, wheel, supported wooded bank and existing wheel motion. Repaint architecture/vegetation at appropriate depth and scale. | Forest into mill hill and back to valley; preserve wheel center/radius registration or deliberately update its cosmetic mask. |
| Aqueduct | Keep the unique aqueduct and real supporting landscape. Quieter masonry, readable open arches and recessed valley. | Hill/forest contours, arch transparency, visible base during falls and reversal; no false playable bridge. |
| Willow | Keep the distinct willow and supported bank. Natural gold/teal canopy with restrained brightness; retain the existing branch-motion intent. | Canopy into neighboring woods without pasted edges; any motion mask must fit the new drawing. |
| First checkpoint / lower ascent | Retain the checkpoint tree and orientation cues; the river recedes naturally as elevation increases. | Introduction/ascent horizon, vertical camera transition and falls toward the river. |
| Fortress ascent | Keep the supported hillside fortress and its identity. Repaint oversized architecture in the new vocabulary and native-detail pieces if needed. | Landscape behind/through ruins and the complete hill beneath them; avoid continuous screen-filling masonry. |
| Upper ascent / wooded ridge | Use the accepted trial as a starting reference, with varied forested ridges and quieter distant valleys. | Connect the earlier ascent, trial origins, independently generated neighbors and checkpoint approach. |
| Checkpoint 2 / overlook | Retain the distinct checkpoint arch and established safe ground. Provide a scenic breathing space and clear approach to the next place. | Preserve source registration while joining the reviewed ascent to the roof-garden vista; no new cliff at a bitmap end. |
| Roof gardens | Keep the planted ruin-terrace identity and first glimpse of the eventual destination. Alternate architecture with open valley. | Vegetation and masonry transition from overlook into courtyard without changing time of day or tree scale. |
| Broken courtyard | Preserve the sheltered courtyard, broken wall and readable gameplay reversal. Rebuild background ruins around calm landing backdrops and open arches. | Supported foundations, underpasses, return travel and re-emergence into open scenery. |
| Counterweight crossing | Preserve the crossing's architectural identity and real bearing feet. Keep cosmetic support structures aligned to accepted movers and landings. | Register new painting to existing bearings/footings; coordinate any world-space support-art change separately, without changing collision or phases. |
| Crown / watchtower | Preserve the asymmetric crown ruins and collapsed watchtower. Open selected views to forest/valley; consistent masonry and brush scale. | Forward/reverse switchbacks, diagonal-support sightlines and supported tower base over the full falling view. |
| Sunlit gateway / exit | Keep the existing unique final gate and safe destination. Calm warm framing with believable landscape beyond the end. | Final camera reveal, gate feet/ground overlap and coverage beyond the exit boundary. Completion effects/audio remain #74's work. |
| Cave approaches and rejoin | Match the eventual compatible surface entrances/exits to the same palette and depth. | Coordinate with #72 / PRs #79 and #90. Do not overwrite their local cave art, geometry or unaccepted work. Establish a separate agreed cave-art scope if a full underground restyle becomes necessary. |

Checkpoint markers, the final gate and counterweight bearings straddle scenic and
gameplay cues. Preserve their identity, states, contacts and registration. Any
cosmetic replacement must explicitly show it retains those contracts; broad
background authorization does not authorize replacing accepted platform sprites.

## Coverage and resolution contract

1. Capture the actual camera envelope by section: x/y extrema, look-ahead in both
   directions, zoom/letterbox behavior, grounded travel, jumps, falls, catches,
   retries, mover endpoints, camera reversals and final reveal. Include scenery
   beyond level boundaries. Save a simple per-plane placement/coverage manifest.
2. Derive source dimensions from world extent and actual camera pixel density.
   For an 11-unit-high viewport at 1080p, demand is about 98.18 texels/unit;
   the trial supplies 100. This is the current measured baseline, not a 4K claim.
   Higher target resolutions require a native-detail budget and render review;
   do not silently advertise them or upscale a small painting to satisfy them.
3. Keep uniform world scaling and native proportions. Large 30–70-unit landmarks
   need correspondingly large authored coverage or several coherent native-detail
   pieces. A 1536-pixel image enlarged over 70 units cannot meet the trial density.
   A requested generator size is not proof of the returned image's dimensions.
4. Preserve source/world registration when appending imagery. The wider source's
   center must not displace previously accepted landforms. Avoid recycling unique
   architecture or clamping the last landscape tile at late camera positions.
5. Inspect effective Windows/Linux import settings, imported dimensions, platform
   overrides, filtering, alpha and packed textures. Avoid relying solely on source
   PNG headers or an Editor screenshot. Keep selected artwork unblurred; use
   authored atmospheric perspective rather than a blanket blur to hide defects.
6. Plan bounded visible texture sets and measure memory, package size and frame
   pacing. The current connected planes cost about 10.94 MiB each at uncompressed
   RGBA32 before overhead; many large paintings cannot all be loaded blindly.
   Add simple section loading only if measured requirements justify it. Preserve
   continuity when turning back and never unload a currently visible plane.

## Authored connection workflow

- Block the whole route's horizon, depth planes, palette and landmark sequence
  before generating final panels. Adjacent sections share one spatial plan.
- Generate the next painting with the preceding edge as spatial/style reference
  and a substantial shared context. The present 384-pixel overlap is a tested
  trial value, not a universal seam width or automatic quality guarantee.
- Keep editable source layers and masks. Align terrain shapes, horizon heights,
  lighting and brush scale at native density. Redraw an incompatible connection;
  reject vertical cuts, duplicated recognizable forms, abrupt value changes,
  matte rectangles, halos, floating fragments and unsupported building feet.
- PhotoCraft panorama blending with tone matching is an available authoring aid.
  Preserve layers and inspect what it changes. A successful command or smooth
  average pixel metric does not approve the skyline or architecture connection.
  No broad runtime crossfade should conceal incompatible scenery.
- Export connected pieces/atlases at native scale with shared sampling edges.
  Verify every affected depth plane in actual Unity motion and at camera extrema.
  Internal split-mesh equivalence and two separately generated paintings joining
  naturally are distinct checks; require both.

## Runtime integration boundaries

Use the existing SceneryRenderer and explicit small section/plane data where
needed. Avoid a general scenery engine. Preserve absolute camera-relative
positioning, pause/retry lifecycle and ownership of meshes/materials/textures.
Sky/valley/canopy travel starts at 0.05/0.14/0.08; the accepted finale ruin travel
is 0.22. Intro landmarks use their existing individual travel factors. Changes
to those factors or the composition model require an explicit visual comparison.

The current Editor trial follows camera y fully and excludes the old landscape
planes; production SceneryRenderer has different vertical coupling after x=425.
This difference is not implicitly approved. Validate production framing during
integration, comparing the retained baseline and proposed movement before
settling a visual-model change. A static camera-relative trial is insufficient
proof of production parallax/height behavior.

Wheel/branch animation masks, checkpoint states, gate footing overlap and
counterweight registration are source-dependent integration points. Preserve or
re-author their cosmetic mappings alongside new artwork. Do not remove working
effects accidentally during a texture swap. Preserve #89 pause-aware clocks.

## Ordered milestones and review gates

| Milestone | Deliverable | Completion gate |
| --- | --- | --- |
| 0. Audit and overview | Current-main/PR coordination check, full-route contact sheet, camera/asset inventory and a route-wide composition map with all places above. | Every section, plane and landmark has an owner, source, intended coverage and integration note; unknowns are explicit. |
| 1. Forest plus architecture standard | Style sheet and one representative supported ruin joined to the new forest in actual Unity, plus the neighboring landscape connection. Use a fortress or courtyard sample with existing gameplay in view. | Owner reviews normal-speed motion, full-HD, 960/640 and grayscale before mass artwork or route-wide runtime replacement. |
| 2. Second-half production | Upper ascent through overlook, roof gardens, courtyard, crossings, crown/watchtower and gateway, using the accepted standard. | Each pair of adjacent sections works in forward/reverse motion and falls, followed by one continuous checkpoint-to-exit review. |
| 3. Introduction and remaining ascent | Mill, aqueduct, willow, lower ascent and fortress rebuilt to the same standard; retained sky passes the same style review or is replaced. | Complete opening-to-checkpoint-2 visual continuity, including the link into milestone 2. No old/new style island remains. |
| 4. Integration and complete-level acceptance | Compatible cave joins, current-main/PR integration, asset packaging/retirement, performance observations and full-route review. | Owner accepts the complete revised background and readability. Exact-head tests and Windows/Linux player/launcher/package checks pass before ready/merge-ready completion. |

The implementation order prioritizes the weaker second half after the
representative architecture gate. It does not leave the introduction permanently
in the old style. Stop at a reviewable milestone when owner visual feedback is
required; report completed work and the exact outstanding decision.

## Acceptance and evidence matrix

| Check | Required evidence |
| --- | --- |
| Unified style and retained places | Before/after contact sheets for every section and named landmark; approved style sheet and source inventory. |
| Native quality | Actual returned/imported/packed dimensions and world scales, rendered at the agreed resolutions; no invented higher-resolution claim. |
| Spatial continuity | Whole-route normal-speed gameplay plus seam-focused forward/reverse/height/fall views, including start/end boundaries and all depth planes. |
| Readability | 960x540/640x360 color and grayscale: Mika, hazards, landing edges, reversals, optional entrances and checkpoints remain unmistakable. |
| Gameplay preservation | Existing approved-layout fixture remains unchanged; real collision/traversal, movers, catches, water, checkpoints, retry/restart, pause/finish/menu regressions pass. |
| Lifecycle/resource behavior | Render/loading checks exercise actual assets and shaders, reversal without pop-in, repeated entry/exit/retry and pause-aware motion. No source-text proxy tests. |
| Delivery integrity | Provenance, editable sources and Unity metadata retained; selected art/materials present and obsolete experiments absent in both player packages. |
| Performance | Comparable hardware/resolution/route measurements for memory, package size and frame pacing. Camera-draw time alone is not whole-game performance. |
| Final revision | Normally merge current main, preserve compatible feature work, pass all exact-head tests and Windows/Linux player and launcher builds, then automatic merge-ready validation. No merge or release without explicit request. |

## Current evidence and limitations

At implementation snapshot `4e183a72ec12c81ebbf9336f84967f3320b08ba1`, all new art
is Editor-only. The ordinary shipped level is unchanged. The connected candidate
covers camera x 1076.40 through 1200.30 with 3960x724 near/far sources and native
100 texels/unit. Five route views and a 120-frame camera sweep passed coverage
checks. Split/control mean RGB error was 0.012972/255; opaque overlap ground had
no low-alpha holes in the sampled region. Thirteen existing scenery tests passed
during development. A later scene-save safeguard compiled in the live Editor.
The original live trial was accepted; extended connection acceptance remains open.

These results do not establish full traversal, whole-level coverage, independent
source aesthetics, production parallax equivalence, 4K, packaged quality or final
cross-platform validation. The owner stopped Computer Use with Escape; do not
resume desktop input merely to perform this handoff. A preview Editor may still
be open in the original checkout; leave it and its Library alone.

## Ownership and delivery

Reuse PR #97 and its feature branch. The receiving agent owns background art,
composition and scoped renderer integration. #72 / PR #79 and its follow-up #90
own cave geometry/local artwork; #89 owns audio/pause/finish and its clocks;
#94/#95 own campaign/results and curiosities. Recheck current heads and native
relationships before editing shared files. The last planning audit found no
blocked-by relationships for #73 and main at `7abd3fb`.

The receiving audit confirmed that PR #90 also changes SceneryRenderer and
MovementCourse; PR #89 changes those files, CatCamera and scene regression tests.
Compare their current heads and reconcile these integration points before runtime
background work.

Sequence shared SceneryRenderer, ASSETS.md, scenes, packages, project settings,
prefabs and metadata. Use an isolated worktree and Unity Library. Do not introduce
another feature branch/PR for this same background pass or update layout fixtures
to make a visual change appear compatible. Keep PR title/body/checklist current,
use Closes #73 only when every criterion is complete, and leave #16 open.

Read `handoff.md` for the receiving agent's exact starting instructions.
