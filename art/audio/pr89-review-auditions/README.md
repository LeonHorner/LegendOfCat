# PR #89 review audio selections — 2026-12-08

## Owner decisions

In response to `Suzkapu`'s review on PR #89 (the earlier Thimras river loop sounded like rain with occasional thunder, water remained audible when climbing out of sight of the river, and occasional bird calls were suggested) and the owner's request for a warm finish sound:

- **River loop:** Owner approved `river-calm-C-flowing-river.wav` (*Flowing River* by Ultra-Edward, CC0 1.0, 110 Hz high-pass, -24 LUFS, 0.6 s equal-power loop join). Earlier brook, lake-lapping and heavily low-passed blends were rejected as too splashy, drippy, shore-like or muffled.
- **Bird calls:** Owner approved `bird-01.wav`–`bird-04.wav`, revised during playtest to four connected 8.7–10.0 s multi-phrase Wood Thrush passages from *WoodThrushinMorningShawneeForestMay272012.wav* by kvgarlic (CC0 1.0, 950 Hz HP / 7.8 kHz LP, soft fade-in/out).
- **Finish sound:** Owner approved `finish-C-warm-sunlit-chord.wav` (original warm D-major-add9 sunlit bloom, 3.0 s, PolyForm Noncommercial 1.0.0).

## Retained sources and SHA-256

All third-party sources are unmodified Freesound HQ previews licensed under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/):

| File | Source | License | SHA-256 |
| --- | --- | --- | --- |
| `sources/ultraedward-808370-hq.mp3` | https://freesound.org/people/Ultra-Edward/sounds/808370/ | CC0 1.0 | `3bf0e4005c6fc5f2a401f4cd9e6a86e2a6b0ee05d623fc80c258b0b0eaa1de2c` |
| `sources/kvgarlic-156826-hq.mp3` | https://freesound.org/people/kvgarlic/sounds/156826/ | CC0 1.0 | `5718adf60cc088107678cce6dcfc75d8e42c83d826fd692405ae8407cf377231` |

Reproduce approved clips with `python tools/prepare-pr89-review-auditions.py` and install runtime clips into `Assets/Game/Resources/GoldenRiverAudio/` with `python tools/prepare-level-one-audio.py`.
