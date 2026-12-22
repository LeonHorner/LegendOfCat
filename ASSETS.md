# Asset provenance

This file records the provenance of every asset currently in the repository. It
describes the current state: one entry per asset or asset group, with its files,
source or generator, date, license and the human creative decisions behind it.
Removed assets, rejected variants and review history are not listed here; they
remain available in Git history and in the linked design documents.

## Conventions

- **Generated artwork.** "OpenAI image generation" means the built-in OpenAI
  image generation tool. "Antigravity image generation" means the built-in `image-generator` tool of
  Google Antigravity. Neither tool exposed an exact model identifier.
- **Project license.** Original and generated project artwork, models and audio
  are offered under [ASSET-LICENSE.md](ASSET-LICENSE.md) (CC BY-NC 4.0) only to
  the extent the project rights holders own applicable rights. A license notice
  does not create copyright in otherwise unprotected AI output, and generation
  does not establish exclusivity. Code and scripts follow [LICENSE](LICENSE)
  (PolyForm Noncommercial 1.0.0).
- **No other third-party content.** Except for the sources listed under
  [Third-party sources](#third-party-sources), no third-party artwork, character,
  brand, font, music or sample is included. Built-in Unity resources remain Unity
  dependencies.
- **Unity metadata.** `.meta` files, sprite metadata, materials and prefabs listed
  here were created by the Unity Editor or Editor tooling. Original source pixels
  are preserved unless an entry names a processing step.

## Third-party sources

| Source | Author | License | Used by |
|---|---|---|---|
| [Tabby Cat](https://grab3d.com/models/animals/cat/) (downloaded 2026-10-24) | Grab3D | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | `art/blender/mika-v3/source/`, Mika Blender models |
| [Cat Angry Meow.WAV](https://freesound.org/people/softcoresoft/sounds/327438/) | softcoresoft | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | `Assets/Game/Resources/StompDamageVoice.wav` |
| [Fantasy Achievement Unlock - Magical Stinger](https://freesound.org/people/TommasoMotteran/sounds/859080/) (published 2026-06-16) | TommasoMotteran | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | `Assets/Game/Resources/GoldenRiverAudio/checkpoint.wav` |
| [Flowing River](https://freesound.org/people/Ultra-Edward/sounds/808370/) | Ultra-Edward | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | `Assets/Game/Resources/GoldenRiverAudio/river-loop.wav` |
| [WoodThrushinMorningShawneeForestMay272012.wav](https://freesound.org/people/kvgarlic/sounds/156826/) | kvgarlic | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | `Assets/Game/Resources/GoldenRiverAudio/bird-01.wav` to `bird-04.wav` |
| [jump-into-water.flac](https://freesound.org/people/yurkobb/sounds/280219/) (published 2015-07-06) | yurkobb | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | `Assets/Game/Resources/GoldenRiverAudio/water-entry.wav` |

CC BY 4.0 credits ship with the player: the stomp voice in
`Assets/StreamingAssets/THIRD-PARTY-NOTICES.txt`, and all sound credits in
Settings > Sound credits. Attribution must accompany redistribution of the CC BY
sources and their derivatives; no endorsement is implied.

## Mika

### Playable sprites

- **Files:** `Assets/Game/Art/Mika/mika-movement-candidate.png`;
  `Assets/Game/Art/Mika/Original/original-frame-00.asset` to
  `original-frame-16.asset`; `Assets/Game/Resources/MikaOriginal.prefab`.
- **Source:** OpenAI image generation, 2026-10-23. References were earlier
  original project images of Mika.
- **License:** project license.
- **Human decisions:** a natural orange-and-cream quadruped with modest head and
  eyes, striped tail, sturdy paws and grounded movement. Maintainers selected the
  four-frame run (poses 4-7) on 2026-10-24 and rejected the cutout rig and
  optical-flow inbetweens. Sprite slot 16 reuses tucked pose 6 as the apex pose.
  The Editor registers sole pivots and ignores disconnected pixels; the source
  drawing is unchanged. See [Mika animation](docs/design/mika-animation/README.md).

### Apex sprite

- **Files:** `Assets/Game/Art/Mika/Original/original-apex-isolated.png`.
- **Source:** Unity Editor copy of the apex cell of `mika-movement-candidate.png`
  with a two-pixel transparent border, 2026-10-24. No generator.
- **License:** project license.
- **Human decisions:** remove a neighboring atlas speck and keep the accepted
  apex alignment (-2, -14 source pixels). Maintainers accepted the in-game result.

### Jump transitions

- **Files:** `Assets/Game/Art/Mika/Transitions/jump-transition-17.png` to
  `jump-transition-20.png`.
- **Source:** OpenAI image generation, 2026-10-24, four complete-character
  drawings using the playable sprites as identity reference.
- **License:** project license.
- **Human decisions:** keep the four-frame run and sturdy paws; draw complete
  characters instead of a rig; smooth the flight and landing transitions. Local
  processing applies alpha cleanup, one uniform scale and translation only.
  Prompt and registration: [movement completion](docs/design/mika-animation/movement-completion/README.md).

### Water-recovery reactions

- **Files:** `Assets/Game/Resources/WaterRecovery/turn-reactions.png` (active),
  `Assets/Game/Resources/WaterRecovery/reactions.png` (first prototype sheet),
  `docs/design/water-recovery/storyboard/approved-storyboard.png`.
- **Source:** OpenAI image generation, 2026-10-31. The first sheet used
  `original-apex-isolated.png` as reference. The storyboard used the playable
  sprites and a game screenshot; the turn atlas used the approved storyboard.
- **License:** project license.
- **Human decisions:** a splash, a zoom on the face, head submersion, a short
  black fade and checkpoint return. The turn atlas submerges chest and shoulders
  early, turns the head toward the viewer and blinks while descending. One pixel
  scale and a registered pivot; no rig, morphing or deformation. Prompts:
  [storyboard generation](docs/design/water-recovery/storyboard/generation.md).

### Progress portrait

- **Files:** `Assets/Game/Resources/LevelProgress/mika-progress-head.png`.
- **Source:** OpenAI image generation, 2026-11-13, using the playable apex sprite
  and the movement identity artwork as references. The selected output was
  cropped and downsampled for the HUD.
- **License:** project license.
- **Human decisions:** a straight-on portrait with the playable cat's narrow face,
  tall pink ears, olive eyes, irregular orange tabby markings and cream muzzle.

### Blender look study

- **Files:** `art/blender/mika-v3/` (`mika-look.blend`, `create_mika.py`,
  `preview-*.png`, `source/tabby-cat.glb`, `source/LICENSE.txt`,
  `source/manifest.json`, `source/SHA256SUMS`).
- **Source:** Grab3D Tabby Cat (CC0 1.0, see [Third-party sources](#third-party-sources)).
  Grab3D describes an AI-assisted Meshy image-to-3D base with cleanup and
  texturing in Blender; model revision and prompt are not provided. The source
  license and manifest are preserved verbatim. Material adaptation with Blender
  5.2.3 LTS, 2026-10-24.
- **License:** CC0 1.0 for the source; project license for local changes.
- **Human decisions:** after two rejected Blender revisions, prioritize a natural
  cat matching the concept art; ginger and cream coat, preserved facial colors and
  fur detail, slightly narrower trunk. Maintainers accepted the appearance on
  2026-10-24. The previews are actual Blender renders.

### Blender rig and run

- **Files:** `art/blender/mika-rig/` (`mika-rig.blend`, `mika-basecolor.png`,
  `mika-normal.png`, authoring and verification scripts, reports).
- **Source:** the look study above, 2026-10-31 to 2026-11-02, Blender 5.2.3 LTS.
  Voxel cleanup, surface fitting, UV and texture baking, skeleton, weights, paw IK
  and keyed run animation. No new external character or generator. A run
  reference GIF supplied during review was not redistributed or used as data.
- **License:** CC0 1.0 for the source; project license for local changes.
- **Human decisions:** keep the accepted appearance, open eyes, four resting paw
  contacts, independent ear and tail motion and an editable Unity export.
  Maintainers approved the run and tail revisions on 2026-11-02 as authoring work;
  Unity integration is tracked in issue #78. Details: [rig README](art/blender/mika-rig/README.md).

## Golden River scenery

### Background panoramas and landmarks

- **Files:** `Assets/Game/Resources/GoldenRiver/Scenery/` (`bg-sky-seamless-v1.png`,
  `bg-near-valley-00.png` to `-08.png`, `bg-far-ridges-00.png` to `-05.png`,
  13 `bg-landmark-*-v1.png`).
- **Source:** Antigravity image generation, 2026-12-06 to 2026-12-08, on flat
  magenta chroma backgrounds. Style references were the approved concepts
  `a-wooded-ridges.png` and `b-open-ruins.png` and earlier project paintings.
  Alpha extraction with `tools/extract-chroma-alpha.ps1`; composition with
  PhotoCraft CLI 0.24.1 through `tools/build-runtime-golden-river-scenery.ps1` and
  `tools/build-all-highlights-final.ps1` (final edge audit 2026-12-11). The
  generated source paintings were not committed; the runtime textures are the
  retained form.
- **License:** project license.
- **Human decisions:** forested gold, teal and violet terrain with irregular
  skylines; a non-mirrored sky; unique landmarks (watermill, aqueduct, Stone Cat
  King, willow shrine, hillside fortress, roof gardens, courtyard, crown keep,
  watchtower) and two multi-screen complexes (abbey, cliff citadel); a highland
  biome in the second half; seamless joins checked at 1:1; solid bases down to
  the river. Maintainers accepted the courtyard sample on 2026-12-07 and the
  second-half set on 2026-12-08. See [Golden River backgrounds](docs/design/golden-river-backgrounds.md).
  Prompts: [generation prompts](docs/design/golden-river-backgrounds/generation-prompts.md).

### Terrain modules

- **Files:** `Assets/Game/Resources/GoldenRiver/` `bank-narrow-v3.png`,
  `bank-medium-v3.png`, `bank-wide-v3.png`, `bank-tall-ascent-v1.png`,
  `shelf-root.png`, `shelf-masonry.png`, `shelf-root-compact-v3.png`,
  `shelf-masonry-compact-v3.png`, `shelf-ascent-masonry-v1.png`.
- **Source:** OpenAI image generation, 2026-11-01 to 2026-11-04. Edits used
  `painted-bank-v2.png` and the original shelves as style references;
  `bank-wide-v3.png` is a pixel-identical copy of `painted-bank-v2.png`. PhotoCraft
  0.19.0 vector masks removed detached paint specks (2026-11-03).
- **License:** project license.
- **Human decisions:** varied platform heights and silhouettes, grounded banks
  matched to span widths, stout suspended shelves, a common slate, grass and ivy
  palette, one material family per connected crossing, and no raised buttress on
  standable tops. Collision contours are hand-authored polygons. Prompts:
  `variety-prompts.md`, `continuity-prompts.md`, `original-style-prompts.md` and
  `ascent-prompts.md` in [golden-river-main-route](docs/design/golden-river-main-route/).

### Finale structures

- **Files:** `Assets/Game/Resources/GoldenRiver/` `finale-wall-v1.png`,
  `finale-pier-v1.png`, `finale-garden-v1.png`, `finale-gate-v1.png`,
  `finale-guide-v1.png`, `finale-vertical-guide-v1.png`, `finale-rubble-v1.png`.
- **Source:** OpenAI image generation, 2026-11-08.
- **License:** project license.
- **Human decisions:** distinct wall, pier and garden forms; no raised stumps on
  playable tops; a pointed final gate; painted counterweight frames for moving
  platforms; low fallen masonry instead of a floating grass shelf. Prompts and
  contact rows: [finale art](docs/design/golden-river-main-route/finale-art.md).

### River water and rocks

- **Files:** `Assets/Game/Resources/GoldenRiver/river-water-v2.png`,
  `river-rock-groups-v1.png`, `river-rock-groups-v2.png`, `river-rock-groups-v3.png`.
- **Source:** OpenAI image generation, 2026-11-02 and 2026-11-03.
- **License:** project license.
- **Human decisions:** repeating water without stones; eighteen distinct rock
  formations, each placed once with hand-selected location, size and depth.
  Prompts: [water and statue prompts](docs/design/golden-river-main-route/water-and-statue-prompts.md).

### Checkpoints

- **Files:** `Assets/Game/Resources/GoldenRiver/checkpoint-states-v1.png`,
  `checkpoint-tree-v1.png`, `checkpoint-arch-v1.png`, `checkpoint-material.mat`.
- **Source:** OpenAI image generation, 2026-11-05.
- **License:** project license.
- **Human decisions:** distinct tree and ruin settings with grounded feet; a dark
  unvisited paw, a warm glowing current paw and a burnt-orange passed paw.
  Activation sparks, grass overlaps and the finish bloom are code-drawn. Prompts:
  [checkpoints and pacing](docs/design/golden-river-main-route/checkpoints-and-pacing.md).

### Decorative easter eggs

- **Files:** `Assets/Game/Resources/GoldenRiver/egg-watching-fish.png`,
  `egg-no-cats-sign.png`.
- **Source:** OpenAI image generation, 2026-11-02, with edits that used
  `painted-bank-v2.png` as style reference.
- **License:** project license.
- **Human decisions:** round blue-grey and gold fish drifting below the water; a
  physically supported "No cats" sign with a sleeping cat under a broad roof.
  Prompts: [round fish](docs/design/golden-river-main-route/round-fish-prompt.md),
  [sign style](docs/design/golden-river-main-route/sign-style-prompt.md).

### River cave (upper route)

- **Files:** `Assets/Game/Resources/GoldenRiver/Descent/`: the modular cave kit,
  that is the seamless stone tile `cave-kit-stone.png`, the contour bands
  `cave-kit-ledge.png`, `cave-kit-turf.png`, `cave-kit-ceiling.png`,
  `cave-kit-side.png`, `cave-kit-transition.png`, `cave-kit-slope.png`,
  `cave-kit-underside.png` and `cave-kit-lake-bed.png`,
  the hall back wall `cave-kit-back-wall.png`, the sprite sheets
  `cave-kit-hall-dressing.png`, `cave-kit-floor-props.png`,
  `cave-kit-hanging-props.png`, `cave-kit-foliage.png` and
  `cave-kit-lake-foam.png`, and one painting per rock formation
  (`cave-kit-formation-entrance-edge.png`, `-hall-boulder`, `-cleft-steps`,
  `-spillway-wall`, `-spillway-steps`, `-seep-column`, `-gully-end`,
  `-hollow-drop`, `-riser`, and outside the cave `-shore-spur`, `-crown-end` and
  `-bluff`); the fern grotto, spillway,
  daylight arch, plant sheet and fountain ruin (`fern-falls.png`,
  `old-spillway.png`, `fern-arch.png`, `cave-plants.png`, `ruin-v1.png`); and
  the materials `cave-rock-material.mat` and `entry-study-material.mat`.
- **Source:** the cave kit comes from OpenAI Codex CLI 0.162.1 (agent model
  gpt-6.1-terra, low reasoning effort) calling its built-in `image_gen` tool,
  one image per texture: the stone, bands, back wall and the first sprite sheets
  on 2026-12-12, the first eight formations, lake bed and lake foam on
  2026-12-18, the other four formations, the foliage sheet and the slope and
  underside bands on 2026-12-19.
  The image
  model revision is not exposed by the tool. References were downscaled copies
  of the main route's `bank-wide-v3`, `bank-tall-ascent-v1`,
  `river-rock-groups-v3`, `shelf-root`, `river-water-v2` and `ruin-v1`, earlier
  kit pieces (stone tile, ledge and turf bands, formations, plant sheets), a
  capture of the main route's start (no longer in the repository) and the
  approved entrance concept
  (`docs/design/golden-river-upper-route/approved-entrance-concept.jpg`); each formation prompt also attached its collision
  silhouette from `tools/cave-kit/formation-masks/` as a layout template.
  Prompts: `tools/cave-kit/prompt-*.txt`. The grotto, spillway, arch, plants
  and ruin come from OpenAI image generation, 2026-11-10 to 2026-11-21; prompts
  and source identifiers are in `descent-assets.json` and
  `river-channel-assets.json` in `docs/design/golden-river-upper-route/`.
- **Processing:** `tools/cave-kit/process-kit.py` (with
  `tools/make-seamless-texture.py` and `tools/key-sprite-sheet.py`) keys the
  flat magenta background, wraps the repeating textures along least-difference
  seams, ends bands and formations along dark gaps between stones, fits each
  formation to its silhouette (columns of the painted top move at most 40
  pixels, small open spots are filled from the nearest painted pixel) and grades
  every piece to the mean colour and value spread of the main-route paintings.
  The underside band's alpha fades out downwards over a soft added contact
  shadow. No piece is cut out of another texture.
- **Generated data:** `cave-coverage-v1.png` is a procedural mask that Unity
  bakes from the cave contours (`CaveRoute`, `CaveTerrainLayout`); no image
  model is involved.
- **License:** project license.
- **Human decisions:** a modular kit, one world-space stone tile plus bands that
  follow the contours by arc length at 170 pixels per metre, so geometry can
  change without new artwork; colours taken from the main route instead of the
  earlier violet cave; generated art rather than stitched pieces for every new
  shape, with one painting per rock formation instead of overlapping bands; a
  wide, shallow lake that Mika wades through, drawn with the main river's water
  graded in the cave shader; and rock that covers the river only while Mika is
  inside the cave, so the upper path keeps its view of the water; and broken
  cliff ends instead of straight cuts. Review notes:
  [cave polish round 3](docs/design/golden-river-upper-route/cave-polish-round-3.md),
  [round 4](docs/design/golden-river-upper-route/cave-polish-round-4.md) and
  [round 5](docs/design/golden-river-upper-route/cave-polish-round-5.md).

## Curiosities

- **Files:** `Assets/Game/Resources/Curiosities/river-shell.png` (Golden River
  curiosity), `art/curiosities/feather.png` (reserved for a later level, not shipped).
- **Source:** Antigravity image generation, 2026-12-15, with a transparent RGBA
  background from the generator. Cropped to the visible object and scaled into a
  256-pixel square RGBA canvas with a 10 percent margin; no repainting.
- **License:** project license.
- **Human decisions:** a river-polished snail shell in cream, gold and soft
  blue-violet bands, chosen from four candidates (shell, feather, cave pebble,
  brass bell) for its readability at small sizes; the golden feather with teal
  tips and a root around its quill is kept for another level. Prompts:
  [curiosity artwork](docs/design/rewards.md#curiosity-artwork).

## Movement lab and background study

- **Files:** `Assets/Game/Resources/BackgroundStudy/` (`painted-atlas.png`,
  `foreground-corners.png`, `foreground-river.png`, `painted-bank-v2.png`,
  `painted-pillar-v2.png`, `painted-shelf-v3.png`, `painted-shore-v2.png`,
  `distant-canopy-v3.png`, `recessed-valley-v4.png`, three `.mat` files);
  `Assets/Game/Tests/Editor/Fixtures/MovementCourse.prefab`.
- **Source:** OpenAI image generation, 2026-10-24 to 2026-10-29. Style reference:
  `docs/design/references/golden-river-ruins-v2.png`.
- **License:** project license.
- **Human decisions:** a warm painted 2D river valley with soft backgrounds and
  unambiguous gameplay edges; grounded platforms with hanging foliage; separate
  background, gameplay and foreground water. The course prefab is an Editor-only
  test fixture since the Movement Lab was removed from the game on 2026-11-22.
  Prompts: `atlas-prompt.md` and `*-prompts.md` in [background study](docs/design/background-study/).

## Water-recovery shark

- **Files:** `Assets/Game/Resources/WaterRecovery/shark-frames.png`,
  `shark-breach-frames.png`, `shark-splash-frames.png`, `shark-lunge-frames.png`.
- **Source:** `shark-frames.png` was drawn from filled curves and ellipses in
  PhotoCraft 0.23.1, without a generator. The breach, splash and lunge atlases
  use OpenAI image generation, cropped and exported with PhotoCraft 0.23.1.
  All 2026-11-13.
- **License:** project license.
- **Human decisions:** a rare, bloodless shark encounter; realistic great white
  anatomy with muted shading; a high breach, a lunge from below toward the camera
  and painted water sheets. Prompts: [shark breach](docs/design/water-recovery/shark-breach-art.md),
  [shark lunge](docs/design/water-recovery/shark-lunge-art.md).

## Interface and branding

### Application icon

- **Files:** `tools/icon.ico`, `Assets/Game/Branding/icon.png`.
- **Source:** original icon from the project's legacy version, imported unchanged
  on 2026-10-23; creation date and authoring software unknown. The PNG is the
  exact 256 x 256 entry extracted with `node tools/application-icon.mjs`.
- **License:** project license.
- **Human decisions:** an orange cat on a blue rounded square for every
  application surface, without redesign.

### Menu backdrop

- **Files:** `Assets/Game/Resources/Menu/painted-valley.png`.
- **Source:** OpenAI image generation, 2026-10-23.
- **License:** project license.
- **Human decisions:** a charming painted river valley with a quiet dark left area
  for the menu panel. Decorative only; it does not define levels.
- **Prompt:** [reference prompts](docs/design/reference-prompts.md#main-menu-backdrop).

### Run stopwatch

- **Files:** `Assets/Game/Resources/Menu/run-stopwatch.png`.
- **Source:** OpenAI image generation, 2026-11-14, with two edits that removed the
  hands and simplified the detail. Cropped and downsampled to a 128-pixel RGBA
  texture. The moving hand is code-drawn.
- **License:** project license.
- **Human decisions:** a brass rim, ivory dial, four hour marks and one ivy leaf;
  a classic tapered hand that advances each second.

### Level progress fills

- **Files:** `Assets/Game/Resources/LevelProgress/golden-river-fill.png`,
  `movement-lab-fill.png`, `UnreachedCheckpoint.mat`.
- **Source:** original layered PhotoCraft shape artwork, 2026-11-13, without a
  generator, followed by a deterministic pigment and brush pass with
  [paint-progress.py](docs/design/level-progress/paint-progress.py).
- **License:** project license.
- **Human decisions:** violet masonry, ivy and gold pigment for Golden River;
  river stones and a blue-green fill for the Movement Lab.

### Launcher splash

- **Files:** `Launcher/splash.bgra.gz`, `Launcher/splash-landscape.bgra.gz`.
- **Source:** composed on 2026-11-27 and 2026-12-02 by
  `tools/prepare-launcher-splash.ps1` from the menu backdrop, the Golden River
  progress paint and run poses 4-7 of the playable sprites. Georgia and Segoe UI
  were rasterized on the authoring PC; no font files are distributed.
- **License:** project license.
- **Human decisions:** Mika runs on a brass-edged loading track over a clear
  landscape, with playful cat lines instead of technical status text.

## Audio

### Golden River runtime sounds

All files are in `Assets/Game/Resources/GoldenRiverAudio/`. No generative audio
model is used. Preparation scripts are original code under [LICENSE](LICENSE);
scripts that are no longer in the repository remain in Git history.

| Files | Source | License | Processing and human decisions |
|---|---|---|---|
| `river-loop.wav` | Flowing River by Ultra-Edward | CC0 1.0 | 110 Hz high-pass, -24 LUFS, 0.6 s equal-power loop join (2026-12-08). Maintainers chose a calm river that fades out once Mika climbs out of sight of the water. |
| `bird-01.wav` to `bird-04.wav` | WoodThrushinMorningShawneeForestMay272012.wav by kvgarlic | CC0 1.0 | Four 8.7-10 s song passages, 950 Hz high-pass, 7.8 kHz low-pass, fades, -24 LUFS (2026-12-08). Sparse calls with 10-20 s gaps. |
| `checkpoint.wav` | Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran | CC BY 4.0 | Excerpt and level, opening effect removed, 220 ms soft entry, upper-band transient reduction, middle bell layer removed, early shimmer stretched (2026-11-22). Maintainers approved this exact file. |
| `water-entry.wav` | jump-into-water.flac by yurkobb | CC0 1.0 | Excerpt, low and high filtering, normalization, fades, half gain (2026-11-22). A clear natural plunge at a restrained level. |
| `wind-01.wav` to `wind-04.wav` | Original filtered pink-noise synthesis, `tools/prepare-runtime-wind.py` | Project license | 2026-11-22. Long airy retreats with short crests, no rain or rumble; random order with 10-24 s gaps. |
| `finish.wav` | Original synthesized D-major-add9 harmonic bloom | Project license | 2026-12-08. Maintainers chose this option over two harp and jingle auditions. |

### Stomp damage voice

- **Files:** `Assets/Game/Resources/StompDamageVoice.wav`.
- **Source:** Cat Angry Meow.WAV by softcoresoft (CC BY 4.0), 2026-10-31. Source
  seconds 0.9-2.1, pitch-preserving 4/3 tempo, mono PCM16 48 kHz, short fades,
  gain 0.65.
- **License:** CC BY 4.0, credited in `Assets/StreamingAssets/THIRD-PARTY-NOTICES.txt`.
- **Human decisions:** a real cat voice with an abrupt, surprised, slightly rough
  ending instead of synthesized tones or a human voice.

### Rejected audio test fixtures

- **Files:** `Assets/Game/Tests/Editor/Fixtures/RejectedGoldenRiverAudio/`
  (`river.wav`, `jump.wav`, `land.wav`, `checkpoint.wav`, `complete.wav`).
- **Source:** original deterministic synthesis by `tools/generate-golden-river-audio.py`,
  2026-11-21.
- **License:** project license.
- **Human decisions:** maintainers rejected these sounds for gameplay. They remain
  Editor-only technical fixtures and are not loaded by the game.

## Code-drawn presentation

The following are original procedural geometry, shaders or UI drawn in code under
[LICENSE](LICENSE), without image generators or external assets:

- Stomp arena greybox, impact star, enemy-hit ring and combat signals
  (`StompArena.cs`, 2026-10-31 to 2026-11-01). See [stomp prototype](docs/design/stomp-prototype/README.md).
- Ranged lab pulse, orb, paw icon and ammunition HUD (`RangedArena.cs`, 2026-11-15).
- Water shaders, checkpoint sparks, grass overlaps, the sunlit-gate finish bloom,
  stopwatch hand, volume slider and menu palette.

## Captures and design references

### Game captures

- **Files:** `Assets/Game/VisualEvidence/movement-lab-start.png`,
  `movement-lab-small-grayscale.png` (2026-10-23); `docs/design/ranged-prototype/*.png`
  and `*.gif` (2026-11-15 and 2026-11-21).
- **Source:** actual Unity Editor or player captures; FFmpeg for grayscale and
  GIF encoding. No generator.
- **License:** project license; the captured artwork keeps its own provenance.

### Concept references

- **Files:** `docs/design/references/golden-river-ruins-v2.png`,
  `autumn-sky-mills-v2.png`, `moonlit-observatory-v2.png`.
- **Source:** OpenAI image generation, 2026-10-23, edits of earlier generated
  concepts.
- **License:** project license.
- **Human decisions:** a naturally proportioned cat, a cartoon owl influence and
  painted 2D worlds with clear platform and background separation; 2.5D rejected.
  See [reference prompts](docs/design/reference-prompts.md).

### River cave concept references

- **Files:** `docs/design/golden-river-upper-route/approved-entrance-concept.jpg`,
  `descent-entry-reference.jpg`, `descent-niche-reference.jpg`.
- **Source:** OpenAI image generation, November 2026 (the entry and niche
  references by 2026-11-10, the entrance concept by 2026-11-14). Their own
  prompts are not in the repository. Converted from PNG to JPEG (quality 88, full
  1672 x 941 resolution) on 2026-12-19.
- **License:** project license.
- **Human decisions:** maintainers approved the entrance concept as the visual
  target of the cave entrance; the entry and niche references set the style of the
  first cave paintings. Of the paintings generated from them, `ruin-v1` is still in
  use; its prompt is in `descent-assets.json` in the same folder.

### Legacy boss references

- **Files:** `docs/design/references/legacy-bosses/` (five PNG sheets with JSON
  metadata and prompt records).
- **Source:** archive of the project's earlier Java version; the records identify
  OpenAI image generation. Exact model, reference images and generation dates are
  unknown. Archived 2026-10-23.
- **License:** project license.
- **Human decisions:** keep the stomp guardian, flying owl and dragon ideas as
  optional inspiration; new boss art may be redesigned. See the
  [archive README](docs/design/references/legacy-bosses/README.md).
