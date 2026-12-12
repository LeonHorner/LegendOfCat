# Mika water recovery — approved storyboard revision

Issue #60. Maintainers authorized an integrated first version on 2026-10-31 after
requesting a splash, sinking face close-up, short blackout and checkpoint return.
Maintainers liked the first version's zoom and fade, rejected its floating-body
animation, and approved the six-panel storyboard for implementation. The current
revision follows that storyboard; final in-game acceptance and merge validation
remain open.

Subsequent feedback accepted the revised animation and asked for Mika to appear
farther forward within the water. The close-up now moves 0.65 course units below
the far-bank water edge as the zoom approaches. Her head, splash, ripples and
submersion mask share this presentation offset; the physical entry threshold and
checkpoint behavior are unchanged. Camera close framing follows that offset.

Follow-up feedback identified a flat neck cutoff in the opening frames. The
contact now uses a shallow water-tinted alpha transition, fading from 0.045 units
below to 0.11 units above the local waterline. A small animated foreground wash
overlaps the neck edge and clears as she sinks. Both scale with the course;
the head artwork, expression timing and foreground placement are retained.

[Normal-speed Unity preview](recovery.mp4) · [Half-speed preview](recovery-slow.mp4)

![Face close-up](face-closeup.png)

![Head submerging](head-submerging.png)

## Playback

Open the normal main scene in Unity 6000.3.27f2, restart Play Mode after importing
this branch, enter the movement lab and walk off a platform into the river.
Mika continues through the initial splash using her existing falling drawing.
The splash overlaps the transition to a submerged neck and eight connected
head-turn drawings. Her gaze turns toward the camera, she blinks, then the
water covers her face and ears. The camera zoom and fade retain their first-version
parameters.
The screen fades to black and returns to the last activated checkpoint, or the
course start before any checkpoint. The sequence takes 2.5 seconds.

For quicker repetition, while playing the movement course select
`LegendOfCat > Water recovery > Preview first gap`. It places Mika over the first
gap; normal falling triggers entry. Outside Play Mode the command opens an unsaved
course preview after offering to save the current scene, then enters Play; invoke
it again to drop Mika. R retries immediately; Backspace restarts the whole run;
Escape or P toggles pause; choose Main menu while paused to return. Pause freezes the recovery clock. Movement
and jump cannot interrupt submersion. Manual retry clears all recovery effects.
Water recovery attaches to MovementCourse alongside SceneryRenderer, including the Golden River route.

## Implementation and limits

`WaterRecovery` intercepts descending collider contact at course-local y=-3.25,
registered with the foreground water. It suspends body simulation and continues
the original impact drawing downward for
0.14 seconds, then presents connected head-and-neck drawings through a world-space
waterline clip. A breaking shoulder splash clears within 0.4 seconds; droplets and
ripples follow. The head keeps descending during the turn and blink. The sequence
calls the course's existing retry callback once under black. `CatCamera`
yields during the close-up; scenery follows that camera before rendering.
The presentation waterline moves into the visible river with the zoom; it does
not change the physics water-entry plane. No persistent format, checkpoint policy
or movement ability is added.

The surface is a level plane matching the prototype river, not per-pixel buoyancy
or freely swimmable water. The waterline mask has a small wave. Maintainers accepted
the revised animation; the subsequent foreground placement still awaits in-game
review. The approved
[storyboard](storyboard/approved-storyboard.png) sets the staging; it is not a
screenshot of the implemented effect. [Source generation and exact prompt](storyboard/generation.md)
record the new atlas. One common pixel scale preserves the skull size; a bottom-row
pivot offset corrects its authored registration without runtime deformation.
There is no new sound. Generated expressions are prototype artwork, not
acceptance of a replacement locomotion set. Current running/airborne drawings are
retained outside recovery. Close framing may expose scenery reuse more clearly.

`WaterRecoveryPreview.Prepare` reproducibly imports the source without power-of-two
distortion, mipmaps or texture compression. `WaterRecoveryPreview.Capture` renders
76 deterministic frames at 30 fps under ignored `Logs/water-review`. Camera.Render
does not invoke IMGUI, so this authoring capture applies the same fade numerically.
These are Unity-rendered presentation captures, not a recording of player input.

## Coordination

Ownership: water entry/recovery, the controller's recovery lock, camera handoff,
course/study attachment, the new reaction sheet, authoring tool and scoped tests.
Open PRs #51 (Blender character authoring), #53 (keepsake decision docs) and #59
(CI/licensing) have no overlapping files. New PR #62 (stomp combat) shares
CatController with the original water feature. This storyboard revision only edits
WaterRecovery, the authoring tool/tests and water assets/documentation; it leaves
CatController and CatMotion untouched. This water PR owns recovery-lock integration
when the shared controller is reconciled before readiness. Preserve both independent
ASSETS.md provenance sections during integration. Issue #60 has no native blocked-by
relationships at inspection. Existing local Linux toolchain package edits are
unrelated and excluded from this branch's commits. No serialized scene/prefab
editing is needed; runtime course construction attaches the behavior.

## Validation

- Unity 6000.3.27f2 imported and compiled the first version.
- Initial-version focused EditMode tests passed in an isolated project with its own Library:
  descending entry and single checkpoint retry after blackout, pause/manual retry
  cleanup, and rejection of upward entry. A translated/scaled course is exercised.
- The initial-version scoped regression run passed 14/14 tests across WaterRecoveryTests,
  CatCollisionTests and RunLifecycleTests, with zero failures or skipped tests.
- The revised scoped regression run passed 16/16 tests across the same fixtures,
  with zero failures/skips, using an isolated project with its own Library.
- Foreground-placement rendering was inspected with water visible behind Mika.
  Existing both-direction regression coverage now also checks the shifted mask
  and ripple alignment in a scaled/translated course, with full submersion measured
  against that local presentation surface. This scoped run passed 16/16 tests
  with zero failures/skips.
- The softened contact band and foreground wash were inspected in the opening
  Unity-rendered frames. This is a compositing refinement using existing source
  pixels, not a new full-body drawing or a change to gameplay physics. All five
  focused WaterRecoveryTests passed after the change, with zero failures/skips;
  broader movement/checkpoint tests were not repeated for this contact refinement.
- Revised Unity-rendered review frames were inspected for impact continuity,
  neck immersion, three-quarter gaze and visible blink before the ears disappear.
  Both source rows use one scale with a registered baseline. Camera/fade timing
  matches the accepted first version. Added regression coverage exercises the
  original-drawing handoff, descending head turn, full submersion before the fade
  and both facing directions.
- Final regression results are recorded in the PR. User Play Mode visual review,
  Windows/Linux player and launcher builds, and exact-revision merge validation
  remain pending. Keep the PR draft. No merge or release is authorized.

### Shark encounter — 2026-11-13

Each water entry rolls once for a 1-in-100 chance of the shark sequence.
All builds use these odds. The Unity Editor command **Preview first gap** forces
a single encounter for review.

The 5.56-second shark sequence opens with the earlier side-view breach.
The shark bends into a deeper arch as it pitches over, catches Mika on the descent and dives
below the surface.
Bubbles rise and camera shake builds for about two seconds before the second
breach. The shark closes the distance faster and its open jaws pass beyond
the edges of the frame. Blackout leads to the usual checkpoint recovery.

[Watch the shark preview](shark.mp4) · [Artwork and prompt](shark-lunge-art.md)

## Selected entry sound - 2026-11-22

The owner approved the quieter clear-attack splash after rejecting the over-softened proposal. WaterRecovery owns a non-looping entry source and freezes/resumes it with pause; retry, disable and menu cleanup stop it immediately. Clip/source/processing/CC0 provenance: `art/audio/water-entry-review/README.md` and ASSETS.md. No separate shark or underwater-loop sound is selected.
