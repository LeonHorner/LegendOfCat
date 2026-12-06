# Late ascent to checkpoint 2: connected landscape review

## Scope and owner decisions

The owner accepted the initial actual Unity trial on 2026-12-06 and authorized
expanding it through checkpoint 2. This revision joins a newly generated next
painting to each existing near/far plane and extends the Editor-only playable
preview. The rest of issue #73 remains unfinished. No production scene or runtime
renderer has been replaced, and this is not whole-level visual acceptance.

The previous live preview exposed right-hand image ends when walking beyond its
short coverage. The new source coverage is checked through the checkpoint camera
position, not merely around the initial spawn.

## What changed

- Both original 2172 x 724 sources have independently generated rightward
  continuations with the corresponding existing painting supplied as spatial
  and style reference. Exact prompts are in `../continuation-generation.json`.
- PhotoCraft places each continuation at source coordinate (1788, 0), retaining
  384 pixels of shared context. Canvas size becomes 3960 x 724. No geometric
  scaling, perspective correction, mirrored reuse or runtime crossfade is used.
- PhotoCraft's panorama Auto-Blend chooses overlap masks and matches tones. A
  first hard-mask join had a visible color break and was replaced. Native source
  documents retain original layers, masks and the composite for further editing.
- The unchanged 100 texels/course unit and 0.14/0.08 travel remain. Source x = 0
  keeps its original world position when the canvas grows: the wider painting is
  not recentered over the old scene.
- Play mode starts on ascent platform 77, with a temporary local retry spawn.
  The pre-cull hook places artwork against the actual camera each rendered frame.
  A disposable play scene restarts safely after a script reload.

All six source/export PNGs remain under `Assets/Game/Editor/BackgroundAscentArt`;
player packages do not gain prototype artwork. ASSETS.md records source,
generator disclosure, license and creative decisions. Unity creates metadata.

## Evidence and checks

`route-77`, `route-81`, `route-85`, `route-89` and `route-93` capture the actual
course through the checkpoint. Each includes 1920 x 1080, 960 x 540 and 640 x 360
color/grayscale views. `*-before.png` captures the previous route scenery at the
same location. Mika settles through actual local 2D physics before each still.
Git retains representative full-HD color views, all five 960 color and 640
grayscale views, and before views. Other generated stills remain ignored locally
to avoid storing redundant review media.

`camera-sweep.mp4` is a scripted forward/reverse camera sweep over the complete
reviewed interval, with a 1.5-unit vertical excursion. It is not a human playtest,
physics traversal, timing estimate or frame-pacing measurement.

The capture fails if either texture is downscaled on import or if a horizontal
source boundary enters the viewport at any still or sweep position. The new
paintings remain 3960 x 724 at import. At 1080p the camera requires approximately
98.18 texels/course unit, below the supplied 100. This does not claim native 4K.

The split/control check compares the same final composite rendered as adjacent
panels versus one mesh at 12 sweep positions. Its mean RGB tolerance is 0.1 on
the 0-255 scale. This catches panel sampling/placement faults; it does not judge
whether the authored visual connection is attractive. See `measurements.txt`
for the measured result. The source join additionally requires visual review.

Local validation on 2026-12-06: Unity 6000.3.27f2 compiled/imported this revision,
rendered all five route views and the 120-frame sweep, and passed all coverage
assertions. Maximum split/control mean RGB error was 0.012972 / 255. Existing
SceneryRendererTests passed 13/13, zero failures or skips. Read-only alpha checks
found zero pixels below alpha 242 in the opaque overlap ground (source x
1788..2171, y 500..723) on either connected export. Logs and test XML remain under
ignored `artifacts/background-ascent/`. No final player/launcher builds ran;
the package lockfile remained unchanged. New metadata retains Unity's GUIDs.

## Reproduce

With PhotoCraft CLI 0.24.1 (0cae04336, 2026-12-05) installed:

```powershell
./tools/prepare-background-ascent-connection.ps1
```

This composes existing paintings without generating new content or resizing them.
Sources are `../sources/near-connection-v1.pcraft` and `far-connection-v1.pcraft`.

Use the pinned Unity Editor and this checkout's own Library:

```powershell
& 'D:/Programs/Unity/Editors/6000.3.27f2/Editor/Unity.exe' -batchmode `
  -projectPath '<checkout>' -executeMethod BackgroundAscentReview.Record `
  -logFile '<checkout>/artifacts/background-ascent/connection.log'
```

For live review, open the checkout and choose **LegendOfCat > Golden River > Play
background ascent trial**. A/D or arrows move, Space jumps and R retries locally.
The command creates a disposable empty Editor scene; use it with a saved project.
The prototype has coverage from platform 77 through checkpoint 2, not the entire
level. Travel beyond that interval still needs future artwork. No release or
merge is authorized.

Intermediate motion frames are ignored by Git. Encode the 120 frames at 12 fps
for the full-quality clip; a smaller GIF is only a conversation preview.

## Remaining work

- Owner review of this extended Unity result, including the authored connection.
- Human forward/reverse play through the interval, jumps, falls and local retry.
- Join to the earlier route and later roof gardens without exposing artwork ends.
- Full-level composition, compatible cave coverage and visual acceptance.
- Performance/package observations and final exact-head platform validation once
  the whole feature is complete. Draft PR #97 remains open for #73; no closure,
  release, merge-ready status or platform-build success is claimed here.
