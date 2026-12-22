# River cave polish, round 5 (2026-12-19)

Maintainer playtest of commit `d56f260`: the cave is close to final, with eleven
small points for the final polish, each with a screenshot. Coordinates are
cave-local metres (`CaveTerrainLayout`). Before/after at the reported spots:
[sheet](cave-polish-round-5-before-after.jpg).

The maintainers' rules still hold: a wrong texture or a new shape gets new art
generated with Codex `image_gen`, not pieces cut from existing textures and
stitched together; the art keeps the look of the main route; cave performance must
not get worse.

Items 6 to 9 are cave terrain (the sections "Daylight shore", "Main exit cliff"
and "Massive entrance overhang" in `CaveTerrainLayout`), drawn by the cave kit;
none of them is main-route bank art.

| # | Feedback | Cause | Change |
| --- | --- | --- | --- |
| 1 | A spike behind the platform where the cave section begins | At the left end of the upstream bank (x −16.7), the corner of the stone body behind the painted bank poked out above its rounded turf end | The drawn stone of that section tucks its top corner in under the painted bank (`Section.VisualOutline`); collision keeps the bank's full length, so the jump onto it is unchanged |
| 2 | The water ends strangely | The river is removed in a straight diagonal at the upstream shore opening (x −7.7 to −5.6), so it ended in a straight cut across the rock behind it | A generated rock outcrop (`cave-kit-formation-shore-spur`) stands in the river in front of that cut, with foam where the water meets it |
| 3 | The waterfall flickers | The fall was brightened and displaced by a fine sine ripple moving down the column, which showed as moving horizontal bands | The fall's own painted streaks slide down instead: two copies offset by half a cycle, each faded out while it jumps back. In 16 rendered frames of the fall the mean frame-to-frame change fell from 0.13 to 0.06 grey levels (largest 8.7 to 4.1), and the bands are gone |
| 4 | Move the shell into the water below | Placement choice | The river shell lies in the shallow water of the waterfall lake near the spillway wall (x 102.4), its lower part under the water line: the lake water now sorts in front of curiosities as well as Mika. See [rewards](../rewards.md) |
| 5 | A section that doesn't match the rest of the cave | The face at the end of the second seep gully (x 184.5 to 185.3) is steeper than the cliff band's limit and was drawn with the smooth, vertically streaked cliff band | One generated painting of the whole gully end (`cave-kit-formation-gully-end`) in the faceted stone of the rest of the cave |
| 6 | The walking platform at the end is too straight | The exit climb from x 225.6 to 234.2 was one straight 29-degree line | Rises of about 28 to 38 degrees alternate with two short shoulders (x 227.5 to 228.9 and 230.6 to 231.6). The climb stays at or below the old line, so Mika's head still clears surface bank 38, and every angle stays well inside the walkable limit |
| 7 | The cliff at the end goes straight down | The daylight shore ended in one straight 64-degree cut | A broken cliff that steps down to the river in ledges, painted as one piece (`cave-kit-formation-shore-end`) |
| 8 | The texture looks strange (the step on the bluff) | On the upper path's bluff over the exit, the turf stopped at a sheer 0.6 m step, and the bluff's left face was a straight slant | The step is a short slope of about 29 degrees, and the broken left face, the top and the slope are one painting (`cave-kit-formation-bluff`) |
| 9 | Same problem (another straight cut) | The entrance crown above the river ended in a straight slope, and the river beside it ended in a vertical cut | A broken face stepping down to boulders at the water line, painted as one piece (`cave-kit-formation-crown-end`); the boulders cover the river's end |
| 10 | Walking down the ramp, the cut between the top texture and the one below is obvious | The boulder band lay on the stone tile along the 30- to 37-degree entrance ramp and read as a separate rope | Two generated paintings cover the ramp (`cave-kit-formation-ramp-upper` and `-ramp-lower`): slabs and boulders that grow out of the bedrock, with the hand-over from turf to cave rock painted in |
| 11 | More foliage | | A new generated plant sheet (`cave-kit-foliage`: fern clumps, pale mushrooms, ivy over stone, moss cushions, grass tufts, ivy curtains, root tangles and moss fringes) adds a second, denser layer along the floors, slopes included, and under the roof, in one mesh |

All seven new formation paintings were generated from their collision silhouettes
(`tools/cave-kit/formation-masks/`) with the cave's own stone tile, bands and
earlier formations and the main route's banks as references, and fitted with
`tools/cave-kit/process-kit.py`. Prompts: `tools/cave-kit/prompt-formation-*.txt`
and `prompt-foliage.txt`.

To keep the frame time, every formation now draws only the half-metre cells of
its frame that hold paint (listed in `CaveTerrainKit`, printed by
`process-kit.py`), and formations are drawn before the rock bodies, so the stone
they cover is not shaded.

## Checks (local Unity Editor)

- Route walk (`CaveRebuildReview.Run`): passes on the final code. The shell check
  now drops off a waterfall shelf into the lake and finds the shell there; the
  stride check runs the new exit climb and the entrance ramp with only the run
  drawing.
- Full-speed race: the cave takes 34.26 s (34.32 s before) and the surface 36.06 s.
- `CaveMaskBakingTests`, `DescentHazardTests`, `CaveGeometryTests`,
  `DescentCameraTests`: 10 of 10 pass. `CuriosityIntegrationTests` and
  `CuriosityRunTests` 10 of 10, `DeveloperModeTests` 13 of 13,
  `SceneryRendererTests` 13 of 13.
- The coverage mask's pixels are unchanged; its hash is updated for the edited
  sources.
- Render time per frame with the cave camera (1920 x 1080, median of 90 frames,
  five runs each, same editor session, round-4 code against round-5 code): first
  hall 0.82 and 0.81 ms, lake 0.75 and 0.75 ms, daylight exit 0.75 and 0.76 ms,
  entrance ramp 0.81 and 0.82 ms. The differences are within the run-to-run spread.
- Not run: the whole-level tests and the full suite (the machine's memory), and no
  CI. The level-one-curiosity preview was not launched.

## Round 6 follow-up (2026-12-19)

Maintainer playtest of commit `0660a82`: six more points. Before/after:
[sheet](cave-polish-round-6-before-after.jpg).

| # | Feedback | Cause | Change |
| --- | --- | --- | --- |
| 1, 2 | The ramp's transition looks bad, with a gap; its painting looks laid on top of the rock; maintainers preferred the earlier ramp | The two round-5 ramp paintings met the entrance edge with a step and ended in a visible line over the stone | Reverted: the ramp is drawn by the boulder band again, as in round 4. Both paintings, their prompts and silhouettes are deleted |
| 3 | The end cliff's texture doesn't match the platform, and its grass doesn't line up | The generated painting of the daylight shore's end used lighter, flatter stone and larger grass than the platform | The painting is deleted. The broken end is drawn in the platform's own stone tile, and its steps now only ever lead down and out, so nothing overhangs |
| 4 | A bit of overhanging rock | Location not identified with certainty; the round-5 shore end leaned back under its ledges | The shore end no longer overhangs (see 3); the exact spot is being confirmed with maintainers |
| 5 | This edge looks too round | The upstream bank's top band ended in the standard taper, a near semicircle over its last metre | That one free end now breaks off like rock: the grass rounds over in its last third of a metre and the stones below end along an almost upright edge that follows the dark gaps between them, judged on a blurred sample so it follows whole stones. An angular face of the bank's stone carries it down to the water |
| 6 | The waterfall still flickers badly | Captured in Play mode, the flicker was not in the fall: the foam and mist where it lands pulsed about ten times a second. Their brightness swell used the sprite's position, about 96 to 104, as part of its rate. This dates from round 4 | The swell is slow (well under once a second) and gentle, independent of position. In 40 consecutive play frames, the frame-to-frame change in the foam fell from 2.7 to 0.3 grey levels and the component that flips every frame from 0.34 to 0.05 |

Checks (local Unity Editor): route walk passes; full-speed race cave 34.26 s,
surface 36.06 s; `CaveMaskBakingTests`, `DescentHazardTests`, `CaveGeometryTests`,
`DescentCameraTests` and `SceneryRendererTests` 23 of 23. The coverage mask's
pixels are unchanged. Not run: the whole-level tests, the full suite and CI.

Point 4 turned out to be the same fault as round 7's first two points below.

## Round 7 follow-up (2026-12-19)

Maintainer playtest of commit `91d3a7f`: three points. Before/after:
[sheet](cave-polish-round-7-before-after.jpg).

| # | Feedback | Cause | Change |
| --- | --- | --- | --- |
| 1 | A little overhang of the stone underneath (the daylight shore's end) | The broken end's face started 0.2 to 0.3 m right of where the grass ends, and the grass tapered back a further metre in a rounded cap, so the stone below stuck out past it | The face now starts just inside the end of the grass, and the grass band's free end breaks off like rock (as at the upstream bank) instead of tapering back |
| 2 | Also here (the end of the upper path over the exit, x 205.8) | Same: the rounded cap of the grass band left the top of the stone face below exposed, and that face started 0.06 m further out | The same rocky break for this band's free end; the face's top two points move 0.2 m in |
| 3 | Give the two textures colliding in the middle of the entrance ramp another go | The boulder band laid along the 30- to 37-degree ramp reads as a rope on the faceted stone, with a clean seam along its underside | Two generated bands. From the end of the turf's hand-over (moved up from x 8.6 to 7.2) to the hall floor, a slope band of leaning slabs, wedged boulders and scree that frays into separate stones replaces the boulder row (`cave-kit-slope`). Under the whole ramp, a soft band of moss, soil, pebbles and a contact shadow, blended over the stone and fading out downwards, seats the stones on the rock (`cave-kit-underside`). The bands overlap where they meet, so no gap opens |

The ramp's top and bottom joins keep the existing pieces: the entrance edge painting and the turf's
hand-over at the top, the boulder band of the hall floor at the bottom.

To keep the frame time, all kit bands, like the formation paintings, are now drawn before the
rock bodies, so the stone a band covers is never shaded. Render time per frame with the cave
camera (1920 x 1080, median of 90 frames, three runs, same editor session): upper ramp 0.79 ms
before the new bands, 0.81 ms with them; lower ramp 0.80 and 0.80 ms; first hall 0.78 ms, lake
0.72 ms and daylight exit 0.73 ms with them (0.81, 0.75 and 0.76 ms in the round-6 measurements).

Checks (local Unity Editor): route walk passes; full-speed race cave 34.26 s, surface 36.06 s;
`CaveMaskBakingTests`, `DescentHazardTests`, `CaveGeometryTests`, `DescentCameraTests` and
`SceneryRendererTests` 23 of 23; the coverage mask's pixels are unchanged. Not run: the
whole-level tests, the full suite and CI.

## Code review follow-up (2026-12-19)

A code review of the branch reported four defects and several simplifications. Each
defect was confirmed by a test that failed before the fix.

| Finding | Outcome |
| --- | --- |
| An invulnerable cat standing on the river was retried at the last checkpoint: the out-of-bounds boundary (`CaveRoute.ShouldRecover`) also reported river contact | Fixed. The boundary is out-of-bounds only; river contact stays with the water sequence. `DescentHazardTests.AnInvulnerableCatStandingOnTheRiverIsNotOutOfBounds` and a route-walk check of an invulnerable cat on the river over the cave |
| A first sample deep below the river after a respawn skipped the water sequence and retried at once (`MenuMovementIntegrationTests.MenuRoundTripPreservesUpdatesAndDisablesTheOldCourse` failed) | Fixed. Below the riverbed, a sample outside the cave's dry volume counts as river contact. `DescentHazardTests.ADeepFirstSampleBelowTheRiverStartsTheWaterSequence`; the menu test passes |
| The shortcut race let the surface pilot ease off in the air while the cave pilot held right | Measured. A surface run that holds right and lets go only to avoid overshooting is slower (39.30 s) than the easing pilot (36.06 s), because the lifts dominate. The race now takes the faster of both; the cave (34.26 s) still wins |
| A short jump on cave rock (rising at 4.4, below the 6 used to tell jumps from slope lift-offs) was drawn as running | Fixed. The drawing counts real jump starts (`CatMotion.JumpStarts`). Route-walk check of a short jump on the exit climb |
| Recovery terraces were carved against the cave openings, but none overlaps one | Removed the carving, the polygon subtraction and its shader path; `MenuMovementIntegrationTests` now asserts that no recovery terrace reaches into an opening |
| The coverage mask was rebaked whenever any of five source files changed, mostly without pixel changes | The mask is baked explicitly (**LegendOfCat > Scenery > Bake cave coverage mask**, the cave preview build and `CaveTerrainImport.Prepare`) and rewritten only when its pixels change; `CaveMaskBakingTests` catches a stale mask |
| Unused cave properties in `StudyTerrain` | Removed `_WorldMapped`, `_CaveBoundary`, `_UseCaveBoundary`, `_CaveLayer`, `_Backdrop` |
| The paw rays were cast twice per frame, everywhere in the level | Cast once per drawn frame and only near the cave's rock |
| Unused `FutureCollectibleAnchor` and `CatCamera.HeightGuide`; the frame log recorded paused frames and overwrote earlier runs | Removed; the frame log skips paused frames and writes time-stamped files |
| Consolidate the review tools, pilots and capture code | Deferred to the planned restructuring |

Twelve stills across the cave render pixel-identical before and after these changes.

## Second code review follow-up (2026-12-19)

| Finding | Outcome |
| --- | --- |
| The race pilot that held right braked right after takeoff (it still aimed at the bank it had left) | Replaced by one shared pilot for both routes (`SpeedRunPilot`): hold right and jump at fixed takeoff points. The lifts did not dominate the surface time; the only lift before bank 39 is at bank 31. With perfect play both routes tied (surface 34.06 s, cave 34.26 s), and maintainers chose to make the surface wait at the bank 31 lift (see [Golden River upper route](../golden-river-upper-route.md)) |
| Short jumps on cave rock rose only about 0.14 of their 0.37 units on screen, because the drawing still followed the rock below | Fixed: during a jump the drawing is level and exactly where Mika is (0.38 drawn for 0.37). The route walk checks the drawn rise on the exit climb and the fountain hall floor; a play-mode frame sequence shows the same |
| Ending developer flight inside the cave counted the whole flight as a fall through the river | Fixed: leaving flight restarts the fall tracking, as a respawn does. The route walk flies from the surface into the fountain hall |
| The water sequence started up to 0.15 units above the water | Fixed: it starts when Mika's sole reaches `WaterRecovery.SurfaceY`, from Mika's box height (`MovementCourse.CatHeight`) |
| Unused cave members (`ExitStart`, `RiverbedTop`, `ReturnFloors`, `CatchFloors`, `CatchAir`, `levelFrame`) and drawing flags | Removed; the rocky band ends are explicit parameters |
| A mask with wrong import settings could survive a bake | Every required setting is checked (`CaveTerrainImport.HasMaskSettings`, also in `CaveMaskBakingTests`); this found and cleared a stale setting on the committed mask |
| The terrace overlap check tested only corners | It also tests crossing edges |
| A jump straight into the cave first showed the surface zoom | The passage is found before the zoom (`DescentCameraTests.AJumpStraightIntoTheCaveOpensTheCaveViewAtOnce`) |

An asset sweep found every cave texture, mask, material, shader, prompt, formation
mask and processing script in use. Five design records of artwork that no longer
exists, which nothing linked, were removed.

## Third to fifth code review follow-up (2026-12-22)

| Finding | Outcome |
| --- | --- |
| After developer flight from the fountain hall back onto the main route, the camera stayed in cave mode | Fixed: in flight the cave passage simply follows where Mika is (`DescentCameraTests.FlyingOutOfTheCaveReturnsTheViewToTheSurface`) |
| The roof cover read the passage state before the camera updated it, so a jump straight into the cave showed the river for the first 0.4 s | Fixed: the cover and the camera share one passage check, whichever runs first (`AJumpStraightIntoTheCaveHidesTheRiverFromTheFirstFrame`). `DescentCameraTests`, the route walk and the review captures now run the cave's visuals before the camera, as in play |
| The back wall's lake light was set before the wall's material existed | Fixed: the wall uses the lake's real shore (95.51 instead of the shader default 95.90). Lake stills change by at most 3 of 255 in a few thousand pixels |
| The shortcut race built the whole level nine times | It builds the level once and restarts the run between the nine runs; the times are unchanged and the test takes 6.5 s instead of 8.5 s |
| Leaving the entrance by its edge (a hop onto the edge at x 3.6, then on along the main route) kept the cave view and the roof cover, because only x < 3.2 ended the passage | Fixed: Mika is in the cave from when she is below the riverbed in its dry air until she is above it outside that air, with no position thresholds. The route walk takes this path. At the exit the view now turns to the surface about 3 m earlier on the last climb, as Mika rises out of the exit's air (the camera differs by at most 0.45 units there) |
| The new camera tests read private fields | They check what is drawn: the roof cover's renderer and opacity, and the lake setting of every renderer that draws the back wall |
| Developer flight out of the cave that stopped on the river (invulnerable) kept the cave view and roof cover | Fixed: the passage ends once Mika is outside the cave's dry air and above the river's surface (`WaterRecovery.SurfaceY`), beside the cave or above it (`FlyingOutOfTheCaveOntoTheRiverReturnsTheViewToTheSurface`). The camera over the entrance and the exit in a full cave run is unchanged |
| The edge-exit walk scenario ran inside the reverse-route recording | It runs after the recording ends |

Still open: the maintainer playtest of these changes.
