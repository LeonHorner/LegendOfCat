# First ascent background trial

This is a bounded **actual Unity render review**, not another generated gameplay
mockup. Both approved concepts remain the direction reference. New trial artwork
and its in-game appearance are awaiting owner review. Issue #73 remains open.

The actual Golden River course, Mika, platforms, collision and camera framing
are reused. Only the two continuous distant landscape planes are replaced inside
this isolated Editor capture. The existing sky, world-space scenery, terrain and
water remain. The player-facing level is not switched to this trial.

## Review files

- `before-1920.png` and `after-1920.png`: full 1920 x 1080 renders.
- Matching 960 x 540 and 640 x 360 color/grayscale pairs.
- `camera-sweep.mp4` and `camera-sweep.gif`: scripted forward/reverse camera
  motion with a small height change. This is not human traversal footage.
- `measurements.txt`: imported dimensions, camera position, density and the
  split-versus-continuous render comparison measured by the capture itself.

## Native scale and matching edges

Each new source is 2172 x 724, imported uncompressed without NPOT resizing or
mipmaps. Uniform scale is 100 source texels per course unit, preserving aspect.
The unchanged camera sees 11 course units vertically: full-HD sampling needs
approximately 98.18 texels/unit. The new landscapes are therefore slightly
downsampled at 1080p rather than enlarged. This does not establish 1440p/4K
quality; those resolutions require additional native artwork/detail.

Two adjacent meshes use the left and right regions of the **same continuous
painting**. Both share UV 0.5 at the join and sample the same texture, including
bilinear filtering across the boundary. No source resizing, mirroring, repeated
landmark or opacity crossfade is used. Absolute camera-relative positioning uses
the retained 0.14/0.08 travel factors and cannot accumulate reversal drift.

The automated render comparison checks the split meshes against a full-width
control at six points of the camera sweep and fails if mean RGB difference
exceeds 0.1 on the 0-255 scale. See the measured result rather than treating
this as final visual acceptance. It checks an internal panel join, **not** an
independently generated next painting or transition to the old route panoramas.

This native-density source covers only a short camera sweep. Wider travel and
large vertical falls require further authored coverage; no automatic edge clamp,
stretch or whole-level replacement is enabled. Existing source world landmarks
are deliberately preserved for this first trial.

## Reproduce

Use the pinned Unity 6000.3.27f2 and this worktree's own Library:

```powershell
& 'D:/Programs/Unity/Editors/6000.3.27f2/Editor/Unity.exe' -batchmode `
  -projectPath '<checkout>' -executeMethod BackgroundAscentReview.Record `
  -logFile '<checkout>/artifacts/background-ascent/trial.log'
```

The Editor command imports only its own trial paintings and captures the real
course. No serialized scene edits or runtime renderer changes are required.
Intermediate motion frames are ignored by Git; encode them at 12 fps to reproduce
the review clip. Source prompts and provenance are in `../ascent-generation.json`
and ASSETS.md. All trial assets are under `Assets/Game/Editor`, excluded from
player packages. Unity-created metadata must accompany them.

## Remaining work

Local validation on 2026-12-06: Unity 6000.3.27f2 compiled the review and rendered
the before/after sets and 60-frame camera sweep. The shared-source split/control
comparison passed with maximum mean RGB error 0.003510 / 255. Existing
SceneryRendererTests passed 13/13, with zero failures or skips. Results/logs are
under ignored `artifacts/background-ascent/`; no final platform builds were run.
Unity generated new metadata; the package lockfile remained unchanged. Whitespace
normalization of new metadata preserves all generated values and GUIDs.

- Owner review of these actual-game views against the approved concept quality.
- Broader native-resolution coverage and a genuinely authored connection to the
  adjacent route section, including matching terrain/horizon/lighting.
- Full forward/reverse traversal, falls, height changes and route-wide continuity.
- Later roof-garden/ruin treatment, compatible cave integration and final visual
  acceptance. Preserve the accepted gameplay and overlapping PRs.
- Final exact-head Unity tests, Windows/Linux player/launcher builds, package
  auditing and merge-ready checks after the complete feature is ready.

No release or merge is authorized. The first rendering check is not a claim that
the full feature, performance or higher-resolution support has been verified.
