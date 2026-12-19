# River cave playtest

The cave under Golden River is a secret shortcut between ascent banks 10 and 39
(issue #72): harder than the surface, and faster. Jumping the gap at bank 10 keeps
Mika on the surface, as at every other bank. Dropping off the bank edge instead
lands on the slope into the cave. While Mika is inside, rock covers the river above
the cave roof; from the upper path the river stays visible.

## Route, 2026-12-18

Positions are cave-local metres, as in `CaveTerrainLayout`.

1. **Entrance and fountain hall.** A ramp leads down into a hall with the rooted
   fountain. A rounded boulder (x 25 to 28.5) has 70-degree flanks: running into it
   stops at its face, so it takes a hop.
2. **Lip and first shelves.** The bed descends to a short level lip (x 62 to 64),
   the takeoff for a running jump onto the first shelf. Below the first shelves a
   deep cleft drops away in two ledges.
3. **Waterfall crossing.** Four precise shelves cross the falls. Every floor below
   lies at least 2.9 m under any shelf in jumping reach, so the shelves are the only
   way on. A miss lands in the cleft, on the catch steps or in the lake; the way
   back leads up the catch and the cleft and climbs the two ledges to the lip. The
   route walk checks that no running jump from below reaches a shelf.
4. **Waterfall lake.** A wide, shallow lake fills the bowl under the waterfall
   (x 95.5 to 104, water line at −26.38). Mika wades through it up to her belly; it
   is not a hazard and never triggers the water recovery of the surface river. The
   old spillway wall closes its far end. The Golden River curiosity, the river
   shell, lies in the shallow water near that wall: a deliberate drop off the
   waterfall shelves finds it, and the way back leads up the catch and the cleft
   ([placement decision](../../rewards.md)).
5. **Spillway.** A short level breather along the spillway.
6. **Seep shelves.** Six shelves climb toward daylight over two gullies that never
   lead forward. The first returns up the spillway slope; the second has a rock
   column back up to the widest shelf.
7. **Daylight bank.** A hollow in the bank takes a hop out. The last climb to
   bank 39 alternates rises of about 28 to 38 degrees with two short shoulders,
   well inside the walkable limit of about 45 degrees.

Inside, the camera view widens to 1.3 times the normal size and stays below the
main river. Over both jump sections it lowers, so the floor a miss would land on is
in view before takeoff. At the cave mouths the sky and the distant valley grow with
the widened view, so they always fill the frame.

## Maintainer playtest

Automated checks prove reachability, not readability or fun. A maintainer
playtest on the current revision covers, following the
[playtest-review skill](../../../../.agents/skills/playtest-review/SKILL.md):

- **Entrance.** The drop is findable on purpose and not taken by accident.
- **Jumps.** The waterfall and seep shelves feel hard but fair, and each landing is
  in view before the jump.
- **Lake versus river.** The lake reads as water, and a first-time player can tell
  that it is safe to wade, unlike the hazardous surface river, despite its
  waterfall and bright water. This needs a live check.
- **River shell.** It is noticed in the lake from the shelves above, it reads as
  lying in the water, and the detour feels worth it.
- **Cave exit.** No dark band above the sky while the view eases back, and Mika's
  run stays steady up the bending climb.
- **Small window and grayscale.** The route stays readable at 1280 x 720 and
  smaller, and in grayscale.
- **Frame pacing.** See below.

## Automated checks

- `UpperRouteTests.ConnectedCaveSupportsTraversalCatchReverseWaterAndLifecycle`
  runs the cave route walk (`CaveRebuildReview.Run`): the forward path, the river
  shell detour, the climb back from the lake, the shelf bypass search, the hops at
  the boulder and the riser, both seep gullies, the entrance and exit slopes with
  only the run drawing, the entrance climb-back, water, pause, retry and restart.
- `UpperRouteTests.CaveIsFasterThanTheSurfaceAtFullSpeed` runs both routes from
  the bank 10 lip to bank 39 and fails unless the cave beats the faster of two
  surface runs. The cave run holds right and only jumps at edges. One surface run
  does the same and lets go in a running jump only where full speed would overshoot
  the next bank; the other also eases off over the first half of each landing. The
  lifts dominate the surface time, so the second is faster (2026-12-19: cave
  34.26 s; surface 36.06 s easing landings, 39.30 s holding right). The runs and
  the cave's takeoff points are in `UpperLevelPhysicsPilot` and `CaveSpeedPilot`.
  Scripted times prove reachability and relative speed, not human timing.

## Frame pacing during real play

Start any build with `--frame-log <folder>` and play through Golden River. On quit,
`frame-times-<date-time>.csv` holds every frame's duration and Mika's position, and
`frame-summary-<date-time>.txt` compares the cave with the surface: median, 95th and
99th percentile, worst frame, and the number of frames over 25 ms and over 34 ms.
Paused frames are left out, and each run keeps its own files. See
[the earlier camera draw measurements](performance.md) for GPU cost per view.

## Play on Linux

Build the cave preview with `BuildGame.BuildLinuxCavePreview` (it also re-bakes the
cave coverage mask) and run the executable. It starts at the bank 10 lip. Use A/D or the
arrow keys to move and Space to jump. R returns to the first main checkpoint. The
regular game starts at the beginning. The `level-one-curiosity` preview view starts
beside the river shell.

## Terrain kit

The cave is skinned with a modular kit instead of single paintings stretched over
each piece. One seamless stone tile (`cave-kit-stone`) fills every solid body and
the back wall in world space. Bands follow the contours by arc length at 170 source
pixels per metre: boulders along floors (`cave-kit-ledge`), lobes under the roof
(`cave-kit-ceiling`), sunlit turf at both mouths (`cave-kit-turf`), a cliff band on
faces steeper than 58 degrees (`cave-kit-side`), the hand-over from bare rock to
grass (`cave-kit-transition`), slabs and scree down the entrance ramp
(`cave-kit-slope`) and pebbles on the lake bed (`cave-kit-lake-bed`). Along the ramp a soft
band of moss, soil and shadow (`cave-kit-underside`) is blended over the stone below the
stones.
Each rock formation is one painting generated to its collision silhouette, so no
pieces overlap: the entrance edge, the hall boulder, the cleft steps, the
spillway wall and steps, the seep column, the face at the end of the second gully,
the daylight hollow's drop and riser, and outside the cave the broken ends of the
entrance crown and the exit bluff, and a rock outcrop where the river ends at the
upstream bank. The daylight shore's broken end is drawn in the bank's own stone.

To move or add terrain, edit the contours in `CaveTerrainLayout.cs`; the bands
follow without new artwork. After changing contours, bake the coverage mask with **LegendOfCat >
Scenery > Bake cave coverage mask**; `CaveMaskBakingTests` fails while the saved mask
differs from the contours. A changed formation needs a new painting: generate it
with the prompts and silhouettes in `tools/cave-kit/` and fit it with
`tools/cave-kit/process-kit.py`. Band sizes, registration rows and formation frames
are in `CaveTerrainKit.cs`.

Plants, hanging roots and hall dressing come from kit sprite sheets and are placed
along the same contours from a fixed seed (`CaveDecorations.cs`), with a larger
dimmed layer on the back wall. `CaveKitReview.Capture` (call it in play mode)
renders stills along the whole cave for a visual check of seams and scale.
Provenance of every kit texture is in [ASSETS.md](../../../../ASSETS.md); the review
rounds are in [round 3](../cave-polish-round-3.md),
[round 4](../cave-polish-round-4.md) and [round 5](../cave-polish-round-5.md).
