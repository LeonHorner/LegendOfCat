# Golden River Milestone 2 Second-Half Background Review

Editor-only continuous painted background pass covering Checkpoint 2 / Overlook (`x = 1198.3`) through Roof Gardens, Broken Courtyard, Counterweight Vertical Lift & Roots, Asymmetric Crown Keep, Diagonal Crossing, Collapsed Watchtower, and the Sunlit Gateway / Exit (`x = 2093.3+`).

## Accepted Composition & Depth Standard
- **Continuous Near Wooded Valley (`z = 16`, `travelX = 0.14`, `travelY = 0.24`, `100 tx/u`)**:
  - Four zero-seam `3960×1284` tiles (`finale-near-valley-a..d-v1.png`) sliced from a single continuous `17,520×724` PhotoCraft panorama (`seamlessTones = true`, tuck-under skyline overlaps `180–390 px`, `max 1px skyline jump = 11 px`) and extended `+560 px` downward with staggered deep-canyon forest rows (`tools/extend-finale-bottoms.ps1`).
  - Atmospheric shader settings: `_Fog = 0.34`, `_Saturation = 0.70`, `_Brightness = 0.99`, `_FogTint = (0.69, 0.70, 0.85)`.
- **Continuous Distant Lavender Ridges (`z = 24`, `travelX = 0.08`, `travelY = 0.16`, `100 tx/u`)**:
  - Three zero-seam `3960×1164` tiles (`finale-far-ridges-a..c-v1.png`) sliced from a single continuous `13,470×724` PhotoCraft panorama (`max 1px skyline jump = 7 px`) and extended `+440 px` downward.
  - Atmospheric shader settings: `_Fog = 0.45`, `_Saturation = 0.52`, `_Brightness = 1.01`, `_FogTint = (0.70, 0.71, 0.86)`.
- **Four Distinct Mid-Distance Landmarks (`z = 11`, `travelX = 0.22`, `travelY = 0.26`)**:
  - **Roof Gardens (`x = 1285`)**: `finale-roof-gardens-v2-grounded.png` (`1896×1071`, `90 tx/u`) — sunlit stepped hanging stone terraces, wooden pergolas, and mossy gazebo.
  - **Broken Courtyard (`x = 1416`)**: `finale-courtyard-grounded.png` (`2740×1124`, `100 tx/u`) — Milestone 1 broken archway ruin extended solidly to river depth.
  - **Asymmetric Crown Keep (`x = 1738`)**: `finale-crown-keep-v2-grounded.png` (`1896×1134`, `86 tx/u`) — medieval hilltop keep tower, round bastion, and timber hoardings.
  - **Collapsed Watchtower (`x = 1918`)**: `finale-watchtower-v1-grounded.png` (`1896×1023`, `86 tx/u`) — lone cliffside watchtower turret with broken stairs.
  - All four landmarks were generated on flat `#FF00FF` chroma magenta (single-attempt workflow, no copied courtyard flanks) and extended `+323..366 px` downward with solid-core mountain slopes (`tools/build-deep-mountain-bases.ps1`) so full falls down to river level (`camY = 1..2`) never expose bottom borders or floating fades.
- **Open Breathing Spaces & Protected Gameplay Cues**:
  - Open wooded valleys frame `finale-vertical-guide-v1`, `finale-guide-v1`, and `finale-gate-v1` + `RegisteredFinaleGrass`. All platforms, collisions, checkpoints, movers, foreground water, corner foliage, and Mika remain untouched.

## Verification
- Inspected all 9 near-valley and 5 far-ridge PhotoCraft joins at 1:1 pixel zoom plus GPU tile borders and downward extensions: zero visible seams, zero contrast breaks.
- Verified all 7 gameplay sections (`01-overlook` through `07-sunlit-gateway`) plus 4 river-level (`camY = 2.0`) fall checks (`08a-fall-roof` through `08d-fall-watchtower`) in actual Unity Game View (`BackgroundFinaleReview.cs`).
- Accepted by the owner on 2026-12-08 after live Play Mode testing and 1:1 seam inspection. Remains Editor-only until Milestone 4 runtime integration.
