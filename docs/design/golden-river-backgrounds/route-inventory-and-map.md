# Golden River: Route-Wide Camera/Asset Inventory and Composition Map

Milestone 0 audit and overview for issue #73 / draft PR #97 (`feat/golden-river-backgrounds`), derived directly from `MovementCourse.cs`, `FinaleRoute.cs`, `CatCamera.cs`, `SceneryRenderer.cs`, `CheckpointMarker.cs`, `BackgroundStudy.shader`, and `Assets/Game/Resources/` on 2026-12-06.

This document records exact code-derived geometry, camera envelopes, current asset densities, source-dependent integration hooks, open-PR boundaries, and the section-by-section background composition plan. It authorizes no changes to accepted platforms, collisions, traversal, checkpoints, moving supports, foreground water, or Mika.

---

## 1. Coordination and Open-PR Audit (2026-12-06)

- **Native GitHub `blocked_by` for #73**: none (`[]`).
- **Branch base**: `main` at `7abd3fb`.
- **Active PR overlap**:
  - **PR #79** (`02b664e5`, draft, `feat/golden-river-upper-route`) and **PR #90** (`450301fc`, draft, `claude/project-thread-3mnocs`): own cave layout, local cave art, `MovementCourse.cs`, `SceneryRenderer.cs`, `BuildScenery.cs`, `GoldenRiverReview.cs`, and `ASSETS.md`. Cave entrance is reserved at `UpperRouteEntrance = (517.40, 0.52)` (`AscentPlatforms[10]`); rejoin is at `UpperRouteRejoin = (1198.30, 13.12)` (`OverlookIndex = 93`).
  - **PR #89** (`ff42c66a`, ready, `feat/level-one-atmosphere`): owns audio, pause controls, finish flow, pause-aware shader/animation clocks, and modifies `SceneryRenderer.cs`, `MovementCourse.cs`, `CatCamera.cs`, `BackgroundStudy.shader`, `StudyWater.shader`, and `SceneryRendererTests.cs`.
  - **PR #94** (`45ed9ac1`, draft) and **PR #95** (`2750c6ba`, draft): own `CampaignProgress.cs`, `CuriosityRun.cs`, and `docs/data-migrations.md` (no scenery overlap).
- **Boundary for Milestones 0 and 1**: keep all new sample paintings, composition sources, and preview/capture tooling strictly **Editor-only** (`Assets/Game/Editor/...` and `docs/design/golden-river-backgrounds/...`). Leave runtime `SceneryRenderer.cs`, `MovementCourse.cs`, `CatCamera.cs`, `BackgroundStudy.shader`, serialized scenes, and `Assets/Game/Resources/` untouched until after Milestone 1 visual approval and PR reconciliation.

---

## 2. Exact Camera Envelope and Parallax Coupling

### Viewport and horizontal limits
- **Orthographic camera**: `orthographicSize = 5.5` (fixed 16:9 letterbox via `MenuLayout.Letterbox16By9`).
- **Visible world span**: `19.556` units wide × `11.000` units tall (`halfWidth = 9.778`, `halfHeight = 5.500`).
- **1080p native pixel demand**: `1080 / 11.0 = 98.182` texels/course unit. Baseline target supplied by the accepted ascent trial: **100 texels/course unit** (not a 4K claim).
- **Horizontal camera bounds** (`MovementCourse.cs` / `CatCamera.cs`):
  - `leftBoundary = -17.00` → minimum camera center `camX = -7.22` (left viewport edge at `-17.00`).
  - `rightBoundary = FinaleRoute.Last.x + 9 + 12 = 2093.30` → maximum camera center `camX = 2083.52` (right viewport edge at `2093.30`).
  - Total camera horizontal travel: `2090.74` world units.
- **Look-ahead**:
  - `x < 1206.30`: fixed `+2.0` units right.
  - `x >= 1206.30` (`FinaleRoute.StartX`): directional `±2.0` units (`SmoothDamp` 0.3s) driven by rider-relative presentation velocity so reversals reveal the next landing.

### Vertical behavior and background coupling
- **Introduction (`x < 425`)**: `trackedHeight = 1.0` (fixed `camY = 1.0`, viewport `y ∈ [-4.50, 6.50]`). Foreground river stays visible at world height (`z = -2`, local `y = -0.64`).
- **Ascent and Finale (`x >= 425`)**:
  - Vertical dead zone: `[trackedHeight - 2.2, trackedHeight + 2.6]`, clamped `trackedHeight >= 1.0`.
  - Lift and diagonal clamps (`FinaleRoute.CameraMinimum`): raises `trackedHeight` near `LiftIndex` (`x = 1560.80`) and `DiagonalIndex` (`x = 1849.60`) so upper destinations remain visible.
  - Final reveal (`x > 2037.30` while `y > 12.75`): blends `trackedHeight` toward `>= 15.55` to frame the sunlit gateway and terminal cliff.
  - **Highest gameplay contact**: `y = 22.20` (watchtower reversal, `camY` reaches ~`20.5`–`22.0`, viewport top ~`27.5`).
  - **Falling views**: camera follows genuine falls down toward `trackedHeight = 1.0` (viewport bottom down to `y = -4.50` in the intro/low ascent, and ~`5.5–10.0` units below elevated terraces during finale drops/recoveries).
- **Critical production vs. Editor-trial vertical coupling difference**:
  - In production `SceneryRenderer.ApplyView`:
    - Sky (`layers[0]`): follows `camY` at **100%** (`y = camY`).
    - Near and far panoramas (`layers[1]`, `layers[2]`): follow `camY` at **100%** for `x <= 425`, and at **75%** (`y = 1 + (camY - 1) * 0.75`) for `x > 425`. At `camY = 20`, those planes drop `4.75` units relative to the camera, revealing elevation.
    - Intro landmarks (mill/aqueduct/willow), `hillside` fortress (`y = 7`), `finaleSite` crown (`y = 7`), and world-space architecture (`finale-watchtower-v1` at `y = 8`): **0%** vertical camera coupling (fixed world-space `y`).
  - By contrast, the existing Editor trial (`BackgroundAscentReview.cs`) attaches its trial panels to `(camX, camY)` (**100%** vertical coupling). Production integration must explicitly compare 75% vs. 100% coupling and size painted vertical bases so neither bottom borders nor clipped skies enter view at any fall or summit.

---

## 3. Existing Background and Scenic Asset Inventory

All sizes measured directly from `Assets/Game/Resources/` PNG headers and `SceneryRenderer.cs` / `CheckpointMarker.cs` placement math.

| Asset (`Assets/Game/Resources/...`) | Source px | Placed world size | Effective density (tx/u) | Travel / Z | Special hooks / constraints | Disposition |
| --- | --- | --- | --- | --- | --- | --- |
| `BackgroundStudy/painted-atlas.png` (top 1/3 sky strip) | `1536×1024` (~`1536×337` used) | `64.0 × 14.22` (3 mirrored tiles) | **24.0** | `0.05` / `z=30` | Shader `_Cutout=0` slices `v ∈ [0.669, 0.998]`; 100% `camY` follow | **Review in M3** (soft clouds tolerate lower density, but check softness & mirroring against new 100 tx/u silhouettes) |
| `GoldenRiver/near-extended-panorama-v1.png` | `14332×1448` | `343.13 × 34.67` (4 uneven UV spans) | **34.8–52.2** | `0.14` / `z=16` | **Embeds Stone Cat King + castle** at `Offset(camX, 0.14) + 45.28` (`camX ≈ 323.4`); 75% `camY` after `x=425` | **Replace** with native-density (~100 tx/u) authored wooded-valley panels; preserve Stone Cat King & castle motif |
| `GoldenRiver/far-extended-panorama-v1.png` | `6392×724` | `235.42 × 26.67` | **27.2** | `0.08` / `z=24` | 75% `camY` after `x=425` | **Replace** with native-density (~100 tx/u) authored distant-ridge panels |
| `GoldenRiver/landmark-waterwheel-hill-v2.png` | `1536×1024` | `30.0 × 20.0` at `x=84, y=-0.5` | **51.2** | `0.48` / `z=6` | Shader `_MillMotion` rotates spokes around UV `(0.433, 0.571)`, radius `(0.041, 0.083)`, with pier occlusion mask | **Rebuild in M3** in unified painted style at higher native density; preserve or re-author wheel UV mask |
| `GoldenRiver/landmark-viaduct-hill-v2.png` | `1536×1024` | `34.0 × 22.67` at `x=216, y=-0.5` | **45.2** | `0.19` / `z=13` | Open transparent arches; solid hill base descends below river | **Rebuild in M3** in unified painted style; preserve open arches & supported base |
| `GoldenRiver/landmark-willow-hill-v2.png` | `1536×1024` | `29.0 × 19.33` at `x=342, y=-0.5` | **53.0** | `0.32` / `z=9` | Shader `_WillowMotion` sways canopy band `v ∈ [0.48, 0.81]`, `|u - 0.5| > 0.045` | **Rebuild in M3** in unified painted style; preserve or re-author branch-motion UV band |
| `GoldenRiver/landmark-hillside-fortress-v1.png` | `1536×1024` | `70.0 × 46.67` at `x=800, y=7` | **21.9** | `0.25` / `z=10` | Visible `camX ≈ 621..979`; currently oversized/soft screen-filling masonry | **Rebuild in M3** at native density (multi-piece or appropriately scaled supported hillside ruin with open valley views) |
| `GoldenRiver/finale-hillside-v1.png` | `1536×1024` | `70.0 × 46.67` at `x=1639.30, y=7` | **21.9** | `0.22` / `z=9` | Visible `camX ≈ 1436..1843`; leaves Broken Courtyard (`1381..1435`) empty while crowding Crown (`1720`) | **Replace in M2** with distinct native-density ruins per section (Courtyard, Crown) joined to the wooded valley |
| `GoldenRiver/finale-watchtower-v1.png` | `1536×1024` | `50.0 × 33.33` at `x=1919.60, y=8` | **30.7** | `1.00` (world) / `z=3` | World-space masonry immediately behind `TowerTurn` (`x=1916.6`); too close/dominant (original source for Concept B) | **Rebuild in M2** per Concept B direction: quieter mid-distance supported watchtower with open valley depth |
| `GoldenRiver/finale-gate-v1.png` | `1536×1024` | `10.0 × 6.67` at `x=2073.30, y=17.61` | **153.6** | `1.00` (world) / `z=1` | Registered bank-crown grass overlap (`RegisteredFinaleGrass`); frames `LevelOneExit` | **Retain (protected cue)**; evaluate tone harmony against M2 exit valley |
| `GoldenRiver/finale-guide-v1.png` & `finale-vertical-guide-v1.png` | `1536×1024`, `1024×1536` | `9×6` at `x=1849.6`, `4×6` at `x=1560.8` | **170.7 / 256.0** | `1.00` (world) / `z=3` | Bearing alignment with diagonal & vertical `MovingSupport` paths and recovery catches | **Retain (protected cue)**; harmonize surrounding backdrop without moving bearings |
| `GoldenRiver/checkpoint-tree-v1.png`, `checkpoint-arch-v1.png`, `checkpoint-states-v1.png` | `1774×887`, `1536×1024`, `2172×724` | `10×5` at CP1 (`x=420`), `4.8×3.2` at CP2 (`x=1198.3`) | **177–320** | `1.00` (world) / `z=1..2` | `CheckpointMarker` trigger polygon, 3-state shader (`_State`, `_Active`, `_Visited`, `_Pulse`), footing grass overlap | **Retain (protected gameplay cue)** |
| `GoldenRiver/river-water-v2.png`, `river-rock-groups-v1..v3.png`, `BackgroundStudy/foreground-corners.png` | `1536×1024` | World-space water (`16` wide tiles), 18 rock groups, camera-locked corner foliage | **96–171** | `1.00` / `z=-2.3..-2`, cam `z=1` | Animated `StudyWater` shader; PR #89 pause-aware clock | **Retain (protected foreground)** |
| `GoldenRiver/egg-watching-fish.png`, `egg-no-cats-sign.png` | `1774×887`, `1254×1254` | `x=96, y=-3.3` (submerged), `x=799.7, y=7.34` (`Ascent[44]`) | **570–933** | `1.00` (world) | Fish drift/gaze + `_Submerged` shader; sign sits behind playable plane on broad bank | **Retain (protected Easter Eggs)** |
| All `bank-*`, `shelf-*`, `finale-garden/wall/pier/rubble-v1.png` | `1060–2172` | Playable platforms, obstacles, recoveries | Protected | `1.00` (world) / `z=2` | Matched `PolygonCollider2D` / `BoxCollider2D` contact UVs (`TerrainArtProfile`) | **Frozen / protected (#71 / PR #77)** |

### Key audit findings (concrete defects in current production backgrounds)
1. **Severe under-sampling on large background art**: `far-extended-panorama-v1` (27.2 tx/u), `landmark-hillside-fortress-v1` (21.9 tx/u), `finale-hillside-v1` (21.9 tx/u), `finale-watchtower-v1` (30.7 tx/u), and `painted-atlas` sky (24.0 tx/u) are 3–4.5× below the 98.18 tx/u 1080p baseline.
2. **Style split across the route**: intro landmark hills use high-frequency sunlit meadow stubble, the panoramas use soft blurred hills with angular silhouettes, and large ruins use crisp oversized stone blocks—none match the approved painterly teal/gold wooded standard (`a-wooded-ridges.png` / `b-open-ruins.png`).
3. **Broken Courtyard gap**: `finaleSite` (`x=1639.30`, width `70`, travel `0.22`) only enters the viewport around `camX ≈ 1436`. The entire Broken Courtyard switchback (`x = 1381.6..1422`, `CourtyardTurn = 1394.6`) currently sits in front of bare, blurry valley hills with no courtyard architecture at all—making it the ideal Milestone 1 forest-plus-ruin sample target.
4. **Non-uniform UV distortion in `near-extended-panorama-v1`**: `SceneryRenderer` lines 102–114 map four unequal horizontal world intervals to fixed UV fractions (`34.8` vs `52.2` vs `41.8` tx/u), causing visible scale inconsistency.

---

## 4. Route-Wide Section and Landmark Composition Map

Parallax spans over the full camera travel (`camX ∈ [-7.22, 2083.52]`, span `2090.74` units):
- **Far Ridges (`0.08` travel)**: total parallax world width required = `2090.74 × 0.08 + 19.56 = 186.8` units → ~`18,700` native pixels (~5–6 authored ~`3960 px` connected strips).
- **Near Wooded Valley (`0.14` travel)**: total parallax world width required = `2090.74 × 0.14 + 19.56 = 312.3` units → ~`31,250` native pixels (~8–9 authored ~`3960 px` connected strips).
- **Memory planning**: at uncompressed RGBA32 (`10.94 MiB` per `3960×724`), loading all 14–15 full-route strips simultaneously would consume ~`155–165 MiB` before landmarks. Milestone 2/4 integration will evaluate (a) high-quality GPU compression (BC7/ASTC) vs. uncompressed import fidelity and (b) simple distance-windowed loading/activation so only the active section plus generous forward/reverse neighbors stay resident, with zero pop-in on reversal.

| # | Section / Special Place | World `x` span (platforms) | Contact `y` / Cam `y` envelope | Depth & Composition Plan | Protected Cues / Integration Hooks | Milestone |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | **Opening river valley** | `-5.0 .. 71.0` (`L1[0..5]`), left edge `-17.0` | `y ∈ [-0.25, 1.50]`, `camY = 1.0` | Welcoming sunlit woodland valley, modest rounded hills, open sky framing left past `-17`. Verify sky compatibility against crisp tree contours. | Foreground river (`z=-2`), river rocks, corner foliage, start boundary scenery beyond `-17`. | M3 |
| 2 | **Watermill** | `73.0 .. 171.0` (anchor `84.0`) | `y ∈ [-0.25, 1.75]`, `camY = 1.0` | Repainted watermill + wheel nestled in wooded gold/teal hillside (`z=6`, travel `0.48`), naturally blending into valley foliage without harsh stubble dome. | Preserve `_MillMotion` wheel rotation (re-register UV center/radius/pier mask) and nearby watching fish (`x=96`). | M3 |
| 3 | **Aqueduct** | `174.0 .. 283.0` (anchor `216.0`) | `y ∈ [-0.75, 1.75]`, `camY = 1.0` | Quieter weathered violet-stone aqueduct on supported wooded slope (`z=13`, travel `0.19`), clean transparent arches revealing far ridges. No false walkable bridge cue. | Open arch alpha, base extends below river, reversible parallax. | M3 |
| 4 | **Willow & Stone Cat King** | `285.0 .. 406.0` (willow `342.0`, statue `camX ≈ 323.4`) | `y ∈ [-1.00, 1.75]`, `camY = 1.0` | Restrained dark-teal/gold weeping willow (`z=9`, travel `0.32`) integrated into wooded bank; **preserve embedded Stone Cat King statue + supporting castle** in the new near-valley panorama around `camX ≈ 323.4`. | Re-author `_WillowMotion` canopy UV band; keep `easterEggs[0]` anchor registered to the statue. | M3 |
| 5 | **Checkpoint 1 & lower ascent** | `409.0 .. 640.0` (`CP1 = 420.0`, `Ascent[0..25]`) | `y ∈ [-1.20, 4.50]`, `camY: 1.0 → 3.5` | Checkpoint tree stands against open transitional forest as the foreground river naturally recedes below viewport (`x > 425` vertical coupling begins). | Preserve `CheckpointMarker` 1 (`checkpoint-tree-v1`, footing grass, glow states) and `UpperRouteEntrance` (`x=517.4`, PR #79/#90 cave join). | M3 / M4 |
| 6 | **Fortress ascent** | `640.0 .. 1056.7` (`Ascent[26..74]`, anchor `800.0`) | `y ∈ [3.50, 14.00]`, `camY: 3.5 → 12.0` | Replace stretched 70-unit bitmap with native-density supported hillside fortress (multi-panel or balanced mid-distance cluster at `z=10`, travel `0.25`) opening to woodland between ruined wings. | Preserve horizontal mover (`x=689.5`), **"No cats" sign** (`x=799.7`, `Ascent[44]`), vertical mover (`x=861.2`), and recovery terraces. | M3 |
| 7 | **Upper ascent / wooded ridge** | `1058.5 .. 1188.3` (`Ascent[75..92]`, trial starts `[77]` at `1074.4`) | `y ∈ [10.60, 15.60]`, `camY: 10.0 → 13.5` | Reference wooded ridges & forested valley (building on accepted ascent trial `wooded-valley-v1` + `distant-ridges-v1` and connected continuation). | Reconcile 100% trial `camY` vs. 75% production coupling; connect seamlessly to Fortress (left) and Overlook (right). | M2 |
| 8 | **Checkpoint 2 / overlook** | `1190.3 .. 1206.3` (`OverlookIndex = 93`, `x = 1198.3`) | `y = 12.60`, `camY ≈ 11.5–12.0` | Scenic open breathing space framing Checkpoint 2 ruin arch and first distant hint of the finale terraces beyond. | Preserve `CheckpointMarker` 2 (`checkpoint-arch-v1`), `UpperRouteRejoin` (`x=1198.3`, PR #79/#90). | M2 |
| 9 | **Roof gardens** | `1208.5 .. 1379.6` (`Finale[0..19]`) | `y ∈ [10.40, 14.80]`, `camY ≈ 10.0–13.0` | Open forested valley alternating with low distant planted terrace ruins; warm afternoon continuity from Overlook into Broken Courtyard. | Preserve grounded rubble obstacles (`Finale[0]`, `Finale[9]`) and garden catch terraces. | M2 |
| 10 | **Broken courtyard *(Milestone 1 sample)*** | `1381.6 .. 1542.5` (`Finale[20..42]`, `CourtyardTurn = 1394.6`) | `y ∈ [10.00, 17.50]`, `camY ≈ 10.0–15.5` | **Representative Forest + Ruin Standard**: quiet mid-distance weathered violet-stone courtyard arches & broken parapet (`z=12`, travel `0.22`, ~100 tx/u) solidly grounded into wooded hill base, with clean open arches revealing receding wooded valley (`0.14`) and lavender ridges (`0.08`), joining open woodland on both sides. | Preserve courtyard switchback reversal, underpass readability, `Wall`/`Pier`/`Garden` landings, and look-ahead flip. | **M1 (sample)** → M2 |
| 11 | **Counterweight crossing (vertical lift & roots)** | `1544.5 .. 1708.8` (`Finale[43..63]`, `LiftIndex = 1560.8`) | `y ∈ [13.30, 16.90]`, `camY ≈ 12.5–15.5` | Calm open woodland valley behind the vertical lift and rooted descent, giving unobstructed visual contrast for the vertical counterweight guide and recovery shelf. | Preserve `finale-vertical-guide-v1`, grounded rubble (`Finale[43]`), lift mover & catch terrace, `CameraMinimum` clamp. | M2 |
| 12 | **Crown & diagonal crossing** | `1710.8 .. 1866.6` (`Finale[64..85]`, `CrownTurn = 1719.8`, `DiagonalIndex = 1849.6`) | `y ∈ [13.30, 19.25]`, `camY ≈ 12.5–17.5` | Native-density asymmetric crown ruin in middle distance (`z=10`, travel `0.22`) replacing the stretched 70-unit `finale-hillside-v1`, with open forest intervals around the diagonal crossing so `finale-guide-v1` reads cleanly. | Preserve crown switchback, `finale-guide-v1` bearing alignment, diagonal mover & catch floor. | M2 |
| 13 | **Collapsed watchtower** | `1868.6 .. 2020.8` (`Finale[86..107]`, `TowerTurn = 1916.6`) | `y ∈ [14.40, 22.20]`, `camY ≈ 14.0–20.5` | Rebuilt per approved Concept B (`b-open-ruins.png`): quieter mid-distance collapsed watchtower + arched wall with supported base extending well below falling views (`y < 10`) and spacious wooded valley visible through/around the arches. | Preserve watchtower reversal, tall garden flank (`Finale[97]`), recovery floor (`y=14.6`), and high-elevation vertical framing. | M2 |
| 14 | **Sunlit gateway / exit** | `2022.8 .. 2081.3` (`Finale[108..113]`, `Exit = 2076.8`, right edge `2093.3`) | `y ∈ [14.40, 16.20]`, `camY` reveals `>= 15.55` | Warm, serene open vista continuing past the terminal cliff (`x > 2093.3`) so the sunlit gateway silhouettes calmly against golden sky and receding lavender ridges. | Preserve `finale-gate-v1`, `RegisteredFinaleGrass` footing overlap, exit trigger, and PR #89 finish hook. | M2 / M4 |

---

## 5. Open Decisions / Unknowns Tracked Explicitly

1. **Production vertical coupling (`x > 425`)**: Milestone 1 validates the forest-plus-ruin composition with full falling/climbing coverage in the Broken Courtyard (`y = 10.0..17.5`). Before Milestone 2 runtime integration, compare 75% vs. 100% panorama vertical coupling in motion so neither horizon drop nor bottom edge exposure occurs from `y = 1` to `y = 22`.
2. **Sky strip (`painted-atlas.png`)**: Retained unchanged during Milestones 1–2; explicitly reviewed in Milestone 3 to decide whether its 24 tx/u soft clouds harmonize with the complete native-density world or merit a higher-resolution non-repeating sky repaint.
3. **Runtime texture memory budget**: Confirm compression format (uncompressed RGBA32 vs. high-quality BC7/ASTC) and section-loading threshold once Milestone 2 establishes the actual strip count and Windows/Linux package footprint.
4. **Cave joins (#72 / PR #79 / PR #90)**: Re-verify surface entrance (`x=517.4`) and overlook rejoin (`x=1198.3`) after PR #90 / PR #89 land or stabilize.
