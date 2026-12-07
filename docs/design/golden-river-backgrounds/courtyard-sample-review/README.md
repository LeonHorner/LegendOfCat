# Broken Courtyard Forest-Plus-Ruin Sample (Milestone 1)

Editor-only Milestone 1 review sample for issue #73 / draft PR #97 (`feat/golden-river-backgrounds`), accepted by the owner on 2026-12-07 as the visual baseline before batched Milestone 2 production.

## Scope and composition

- **Playable section**: Broken Courtyard (`FinaleRoute.Platforms[19..30]`, `x ≈ 1376..1450`), covering Roof Gardens approach (`01-forest-approach`), lower wall bank (`02-courtyard-base`), vertical switchback (`03-courtyard-switchback`), upper garden terrace (`04-courtyard-terrace`), and courtyard wall exit (`05-courtyard-exit`).
- **Protected gameplay**: all accepted platforms, collisions, traversal, Mika, sky, corner foliage, and foreground water remain unchanged. Runtime `SceneryRenderer` and player packages are untouched; all new assets live under `Assets/Game/Editor/BackgroundCourtyardArt/`.
- **Native-density layered depth** (1080p demand `98.182 tx/u`):
  - Mid-distance Broken Courtyard ruin (`z = 11`, travel `0.22` matching `FinaleRuinTravel`): `courtyard-ruin-connected-v1.png` (`2220 × 768`, placed at `108 tx/u` = `20.56 × 7.11` units, `_Fog = 0.08`, `_Saturation = 0.92`). Hero ruin generated in a single attempt on flat chroma magenta (`#FF00FF`) and extracted via `tools/extract-chroma-alpha.ps1 -KeyMode magenta`, joined via PhotoCraft CLI (`tools/prepare-courtyard-sample.ps1`) with naturally descending left/right woodland edges (`LeftEdgeMaxA = 0`, `RightEdgeMaxA = 0`).
  - Near wooded valley (`z = 16`, travel `0.14`): `wooded-valley-connected-v1.png` (`3960 × 724` @ `100 tx/u`, `_Fog = 0.34`, `_Saturation = 0.70`).
  - Distant lavender ridges (`z = 24`, travel `0.08`): `distant-ridges-connected-v1.png` (`3960 × 724` @ `100 tx/u`, `_Fog = 0.45`, `_Saturation = 0.52`).

## Verification

- Unity `6000.3.27f2` imported all textures uncompressed at exact native dimensions (`2220×768`, `3960×724`, `3960×724`) with `mipmapEnabled = false` and `npotScale = None`.
- Coverage assertions passed across all five route views.
- Split-panel vs. continuous control equivalence passed across 11 sweep positions: max mean RGB error **`0.011664 / 255`** (threshold `0.1 / 255`).
- Read-only alpha checks confirmed `LeftEdgeMaxA = 0` and `RightEdgeMaxA = 0` (zero vertical cutoff at outer borders).
- Existing `SceneryRendererTests` passed 13/13 (`0` failed, `0` skipped) during Milestone 1 validation.
- Git retains representative 1920×1080 color views (`01`, `03`, `05`), all five 960×540 color views, all five 640×360 grayscale views, and before views.

## Reproduce

Extract `#FF00FF` alpha and recompose native panorama with PhotoCraft CLI 0.24.1:

```powershell
./tools/prepare-courtyard-sample.ps1
```

In Unity, choose **LegendOfCat > Golden River > Play background courtyard sample** (or **Capture background courtyard sample**). Controls: `A/D` or arrows, `Space` to jump, `R` for local retry.
