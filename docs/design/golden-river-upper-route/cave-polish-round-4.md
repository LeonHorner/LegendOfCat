# River cave polish, round 4 (2026-12-18)

Maintainer feedback on commit `2f7d1e0` (round 3): "Already looks very good", plus seven
points with screenshots. Coordinates are cave-local metres (`CaveTerrainLayout`).
Before/after at each spot: [sheet](cave-polish-round-4-before-after.jpg).

The maintainers' rule still holds: a wrong texture or a new shape gets new art generated
with Codex `image_gen`, not pieces cut from existing textures and stitched together.

| # | Feedback | Cause | Change |
| --- | --- | --- | --- |
| 1, 7 | The river shows above the cave roof from inside | Inside, the view's top edge stops at y −3.3, but the roof's top (the riverbed) is at about −4.45. Near x 181–183 the roof was thinner than the riverbed's waves, so water also showed below the roof line | While Mika is in the cave, a layer of the roof's own stone (same world mapping and grade) covers everything above the roof's top line from the entrance overhang to the exit cliff. It fades in and out over 0.4 s and switches at once on a respawn, so the river and the upper path look unchanged from outside. The roof now ends 0.35 m lower at x 183 (−4.95), and the river mask also removes water inside the roof |
| 2, 3, 6 | "This texture has been overlaid over the other one" (seep column, spillway wall, hall boulder) | Painted corner pieces and cliff bands were laid over the floor band and over each other | Each formation is one painting, generated to its collision silhouette (`tools/cave-kit/formation-masks/`) and clipped to it, with its ends and lower edge cut along gaps between stones. The floor bands give way to it. The same was done for the entrance edge, the daylight hollow's drop and riser, the new cleft steps and the spillway steps. The corner pieces are gone |
| 4 | The lake doesn't look like water, doesn't fill the space, and its animation looks bad | A thin painted strip floated on boulder tops, with a neon splash | The bowl is deeper (water line −26.38, bed down to −26.85, so Mika wades in belly deep) and reaches from the last catch step to the wall. The water is the main river's painting, translucent and darker with depth, with a thin bright water line, slow ripples and the fall mirrored under the surface. It is drawn in front of Mika and meets the rock at both ends. Generated pebbles lie on its bed and soft white foam and mist rise where the fall lands. The painted surface strip and the splash sheet are deleted |
| 5 | The first platforms were low enough to walk across; the barrier at the end of that path can be jumped | The bed's hump lay right under the first shelf at the second shelf's height, and the catch's top step was 1.4 m below the fourth shelf | After the lip (64, −14.6) two ledges step down into a deep cleft. Every floor under the shelves is at least 2.9 m below any shelf in jumping reach: the cleft floor runs from −19.8 to −22.4, and the catch steps lie at −23.2, −24.3 and −25.2. A miss lands in the cleft, on the catch or in the lake, and the way back leads up the catch and the cleft and climbs the two ledges to the lip |

## Checks (local Unity Editor)

- Route walk (`CaveRebuildReview.Run`): passes. It covers the forward path, the climb back from the lake through the cleft to the lip, the hops at the riser and the hall boulder, both seep gullies, the entrance climb-back, water, pause, retry and restart.
- New bypass search in the route walk: from every half metre of the cleft, the catch and the lake, running jumps in both directions with run-ups of 0, 1.5 and 3 m. None lands on a waterfall shelf.
- Full-speed race: the cave takes 34.32 s and the surface 36.06 s.
- `CaveMaskBakingTests`, `DescentHazardTests`, `CaveGeometryTests` and `DescentCameraTests`: 10 of 10 pass. The whole-level tests were not run, because of the machine's memory.
- Render time per frame with the cave camera (1920 x 1080, median of 90 frames, three runs, same editor run): first hall 0.86 ms before and 0.82 ms after; lake 0.78 ms before and 0.71 ms after; daylight exit 0.74 ms before and 0.72 ms after.

## Playtest follow-up: the daylight exit (2026-12-18)

Maintainer feedback on commit `d348263`: leaving the cave, the sky floats in as a rectangle with a black void above it, and running up the bending exit slope Mika flickers between standing straight and following the curve.

| Feedback | Cause | Change |
| --- | --- | --- |
| Sky floating in, black void behind | The cave widens the view to 1.3 times the normal size and eases it back over the exit climb. The sky and the distant valley are painted for the normal view, so in the wider view the sky panel no longer reached the top of the frame and the camera's dark clear colour showed above it | `SceneryRenderer` scales the three distant layers (sky, valley, ridges) with the view whenever it is wider than normal, so the backdrop looks the same at every zoom and always fills the frame. At the normal zoom nothing changes |
| Flicker on the bending climb | Where the slope bends, the running cat leaves the rock for one to four physics steps or stops for one. The controller's grounded flag drops, and the drawing switched to the jump, landing and idle drawings each time | `MikaSpritePresentation` keeps Mika drawn running on cave rock through those moments (see [Mika animation](../mika-animation/README.md)). A real jump, a walk-off and a fall still switch at once |

Checks (local Unity Editor, simulated at 50 physics steps and 100 drawn frames per second):

- Running from the daylight hollow to the top of the exit climb (x 200 to 236): 75 of 272 physics steps are airborne. Before, the drawing changed between run, jump and landing 89 times; after, it stays on the run drawing throughout. The stance angle changes by at most 3.6 degrees per step in both cases.
- The spillway path (x 112 to 146), the entrance ramp both ways and the exit climb downhill also keep the run drawing; the deliberate drop at the entrance edge still shows its fall and landing.
- Frames of the exit with the follow camera: the sky fills the frame at every zoom, before the change a dark band showed above it.
- The route walk now also runs the exit climb and the entrance ramp and fails if any drawing but the run shows; `DescentCameraTests` checks that the sky covers the widened cave view.

Still open: the maintainer playtest of the new cleft, the lake and the formation paintings.
