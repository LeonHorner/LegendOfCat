# River cave polish, round 3 (2026-12-12)

Maintainer feedback on commit `c61f6f1` (branch `claude/project-thread-4o0nc1`), nine
screenshots in this order. Each item below names where it is in the code, why it
looks wrong, and the planned fix. Coordinates are cave-local metres
(`CaveTerrainLayout`), not course coordinates.

Maintainer guidance for this round: when a texture is wrong or a new shape needs art,
generate that texture with Codex (`image_gen`) instead of cutting an existing
texture into pieces and stitching it back together. The kit must stay modular
(contours can move without regenerating art), old textures must be removed when
replaced, and cave performance must not get worse.

## Measured mismatch with the rest of the map

Average colours, measured on the in-game main route (a capture of the main route's start, no longer in the repository)
and on the maintainers' cave screenshots:

| Surface | Main route in game | Cave in game |
| --- | --- | --- |
| Grass mat | rgb 139 123 51, sat .59, value .56 | rgb 223 175 24, sat .88, value .88 |
| Boulders under the grass | rgb 67 70 62, sat .31, value .31 | rgb 112 83 68 (pink-brown), value .47 |
| Rock body | `bank-tall-ascent-v1`: rgb 93 86 104, value contrast .15 | rgb 75–96 71–85 122–124, value contrast .05 |

So the cave kit is far brighter, more saturated, bluer, and almost flat in value,
and its turf has orange grass over pink boulders. Two causes:

1. The 2026-12-04 kit was generated with the older purple cave paintings as style
   references and a "cool violet-blue slate, violet/lavender/indigo" prompt, and
   its stone was painted as smooth wavy strata rather than the faceted, lichen-
   spotted rock of the main route and the approved entrance concept.
2. `StudyTerrain.shader` grades every main-route painting (20 % desaturation,
   `0.95 0.98 1.02` tint, 6–17 % sage `0.57 0.64 0.57` blend). `CaveRock.shader`
   applies none of it, so even matching source art would read differently.

## Items

| # | Screenshot | Where | Cause | Fix |
| --- | --- | --- | --- | --- |
| 1 | Textures differ from the map | Connected approach shore, x −8…3 (turf band and stone tile) and the whole cave | See above | Regenerate every kit texture with the main-route paintings as references (below) and give `CaveRock` the same grade as `StudyTerrain` in daylight; inside, a darker version of the same grade. Check the averages against the table. |
| 2 | Should follow the curve | Entrance bank drop at x 2.9…3.9 (`LeftShore`, 1.7 m near-vertical drop, not rounded) | One band is used for every face angle; on the drop the turf band is turned part-way to the face, so the boulder rows get squeezed into a thin strip while the stone body keeps its own straight edge | Round the corner (generous convex fillet) and draw faces by angle: top band on gentle faces, a generated side (cliff) band on steep faces, joined by a generated convex corner piece so the turf and boulders wrap the curve together. |
| 3 | Looks a bit empty | First hall, x 18…56 (fountain channel bed, roof at about −7) | Flat back wall, few props | Add depth: a generated back-wall panorama strip with recesses and pillars, mid-ground rock formations and ruin fragments behind the path, light shafts through roof cracks under the river with dust, more varied floor clusters. Keep the playable edge readable. Also soften the box-shaped bump at x 25.2…28.55. |
| 4 | Platform can be removed | `Floors[0]` (58.7, −13.6, 7.6), the "flood bench" over the descending bed, plus `Plant(1,61.1…)` and its reserved span | — | Remove the tread, its painted shelf, the plant and the reserved span. The bed already runs at −13.6…−15 there; the jump from the bed crest near x 63.8 to shelf (68, −15) is about 4.2 m at equal height (5.6 m maximum), so the route stays. If the walk-through shows otherwise, extend the bed's crest rather than adding a platform. |
| 5 | Much bigger, more detailed lake | Catch floor under the waterfall, x 94…104 at −26.5 (5.2 m pool sprite) | Pool is a thin decal | Lake across the catch floor (about 10 m) with a gently carved basin, layered translucent water, foam and mist where the fall lands (x ≈ 96.3), ripples, submerged stones, wet rock rim and caustic light on the wall. Maintainers chose a shallow lake that Mika wades through (2026-12-12): no water recovery, a missed shelf still only costs the climb back; a translucent front water layer covers her paws. |
| 6 | Spike too sharp | Junction of "Spillway bank" and "Upper seep bank" at (145.4, −16.1) | `RoundedEdge` keeps shared endpoints, so the corner between two adjacent bed sections is never rounded | Round across section joins (fillet the shared point with a large radius) and ease the start of the gully descent. |
| 7 | Same issue | Exit-bank riser at x 197.55…197.8 (−9.7 → −8.14, near-vertical, 0.9 m fillets) | Box-like step | Keep the hop (face steeper than the 45° walk limit) but lean it to about 65–70° with larger fillets, so it reads as a worn rock step. |
| 8 | Looks stretched | Seep gully face at x 184.5…185.3 (−14.6 → −9.55) and the spillway wall at x 104 (−26.5 → −22.4) | Top band rotated onto a vertical face: boulder rows and strata turn into vertical streaks | Steep faces use the generated side (cliff) band, painted for vertical faces, at the same texel density. |
| 9 | Bad transition, grass differs | Daylight exit, x 203.5 (`daylightExit`): boulder band hands over to turf; same at the entrance, x 8 | Turf band simply starts with a taper over the boulders; turf art is orange over pink boulders | Generate a transition band (bare cave boulders gaining moss, then grass) and place it where the bands meet; regenerate the turf to match the main-route grass. |

## Kit textures to generate

All with Codex `image_gen`, attaching downscaled main-route references:
`bank-wide-v3.png`, `bank-tall-ascent-v1.png`, `river-rock-groups-v3.png`,
`shelf-root.png`, a capture of the main route's start and the approved
`approved-entrance-concept.jpg`. Not the older cave paintings.

- Stone tile (seamless, square): faceted mauve-grey rock with ochre lichen and
  teal ivy flecks, warm top light, real value contrast (target value about .40,
  contrast about .15, low blue cast).
- Top band for cave floors: dark slate boulders like `bank-wide-v3`, sparse moss.
- Turf band for daylight: the main route's grass mat (golden olive, tiny white
  flowers, teal ivy) over dark slate boulders.
- Side band for steep faces: vertical cliff facets like `bank-tall-ascent-v1`.
- Convex corner pieces for turf and boulders.
- Roof band: lobes in the same stone.
- Turf-to-boulder transition band.
- Lake set, back-wall strip and new hall dressing.

Replaced textures are deleted with their `.meta` files; provenance goes into
`ASSETS.md` and the prompts into `tools/cave-kit/`.

## Checks before handing back

- Render stills of every item above and compare with the maintainers' screenshots.
- Compare kit colour averages against the table.
- Walk the route (including the removed platform's jump, the riser hop and the
  lake) in the editor; Unity runs on the development machine run short of memory, so
  run single targeted tests rather than the full suite.
- Frame time in the first hall and at the lake must not be worse than before.

## Result (2026-12-12)

Rendered before (commit `c61f6f1`) and after, at the places of the maintainers'
screenshots: [before/after sheet](cave-polish-round-3-before-after.jpg).

| # | What changed |
| --- | --- |
| 1 | The whole kit was regenerated with the main-route paintings as references (prompts and processing in `tools/cave-kit/`, provenance in `ASSETS.md`) and graded to those paintings' colours. `CaveRock.shader` now applies the `StudyTerrain` grade (20 % desaturation, `0.95 0.98 1.02` tint, 6 % sage `0.57 0.64 0.57`) to every cave surface; inside the cave the same grade is darkened by a neutral `0.70 0.70 0.72` instead of the old blue `0.77 0.81 0.93`. Wet rock darkens just above the lake. |
| 2 | The entrance bank's edge is a circular arc (radius 1.16 m) carrying the painted turf corner, so grass, ivy and boulders wrap the curve that Mika walks on. Floors are drawn by face angle: top bands on faces up to 58°, the generated cliff band on steeper faces longer than about a metre, and painted corner pieces on the convex corners that need them (entrance, hall boulder, spillway wall, seep column, hollow drop, riser). |
| 3 | The first hall has a painted back wall of recesses and pillars (mirrored repeats, fading into the plain wall at both ends), seven mid-ground formations and ruin fragments, three light shafts from roof cracks with drifting dust, and grouped floor clusters. The box boulder is now a rounded boulder (70° flanks, 0.92 m arcs) sitting on the boulder floor; it still takes a hop. |
| 4 | The flood bench, its plant and its reserved span are gone. The bed descends to a short level lip at about x 63.2, y −14.55; a running jump from it lands on the shelf at x 68, y −15 (about 4.3 m, slightly downhill). `Path()` and `CaveSpeedPilot` take off from the lip. |
| 5 | A wide shallow lake fills the catch from x 95.6 to 104.2: the bed dips gently (−26.5 → −26.66), the water line sits at −26.38 (0.12–0.28 m deep). Behind Mika: a generated lake surface band and additive splash, mist, foam and ripple rings where the fall lands; in front of her: a clear layer up to the water line over her paws. Caustics ripple on the wall above the water. No water recovery; the catch steps and climb-back are unchanged. |
| 6 | The fountain bed, catch, spillway and seep gully are one continuous bed now, so every join is rounded; the spillway rolls into the gully on a 1.75 m fillet. |
| 7 | The daylight riser leans at about 67° with a 1.08 m arc at the top under a boulder corner and a crisp foot, so running into it does not ramp Mika up; it still takes a hop. |
| 8 | The seep gully face, the spillway wall and the other faces steeper than 58° use the generated cliff band (vertical facets, same texel density) instead of a rotated top band. |
| 9 | A generated transition piece (bare boulders gaining moss, then grass) covers both ends where turf meets the cave boulders, at x 8.6 (mirrored) and x 204. |

Colour averages, measured from rendered stills the same way as the table above:

| Surface | Main route | Cave before | Cave after |
| --- | --- | --- | --- |
| Grass mat | rgb 168 145 49, sat .69, value .66 | rgb 197 160 33, sat .81 | rgb 177 156 53, sat .68, value .70 |
| Boulders under the grass | rgb 59 62 62, value .28 | pink-brown rgb 112 83 68 | rgb 51 58 63, value .26 |
| Cave stone in the first hall | — | rgb 77 74 124, value .49 (blue) | rgb 53 53 66, value .26 (darker inside, no blue cast) |

Checks run in a local Unity Editor on the final layout:

- Route walk (`CaveRebuildReview.Run`, the body of `UpperRouteTests.ConnectedCaveSupportsTraversalCatchReverseWaterAndLifecycle`): the full forward path including the jump from the lip, the hops out of the daylight hollow and over the hall boulder, both seep gullies, the catch and lake with the climb back to the shelves, the entrance climb-back, the approach shore, water, pause, retry and restart all pass.
- Full-speed race (the pilots of `UpperRouteTests.CaveIsFasterThanTheSurfaceAtFullSpeed`): cave 34.30 s, surface 36.06 s.
- `CaveMaskBakingTests`, `DescentHazardTests`, `CaveGeometryTests` and `DescentCameraTests` (10 tests) pass. The whole-level tests were not run: the machine's swap was full.
- Render time per frame at 1920 x 1080 with a one-pixel read-back (median of 90 frames, three runs each): first hall 4.79 ms before, 4.59 ms after; lake 4.58 ms before, 4.52 ms after; daylight exit 4.80 ms before, 4.49 ms after. Editor measurements, not a player benchmark.

Still open: player acceptance of the new look and of the lake, the hall dressing density and the hop over the rounded boulder.

Round 4 (2026-12-18) replaced the corner pieces with single formation paintings and rebuilt the lake and the floor under the waterfall shelves: see [round 4](cave-polish-round-4.md).
