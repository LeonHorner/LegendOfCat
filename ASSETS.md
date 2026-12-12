# Asset provenance

## Mika character authoring and articulated preview

`Assets/Game/Art/Mika/` contains original generated character studies, retained
pose-sheet experiments, and the rejected articulated experiment. The built-in OpenAI
image generation tool produced the pose sources on 2026-10-23 and the cutout source
and seam-cleanup edit on 2026-10-24. Exact model IDs were not exposed. References
were the project's earlier original Mika images; no third-party character, font,
music or asset was imported. Terms: `ASSET-LICENSE.md` where rights exist; generation
does not establish exclusivity or copyright.

Human direction selected the natural orange-and-cream quadruped, modest head/eyes,
striped tail, smooth motion and grounded paws. Maintainers explicitly authorized local
image cleanup/registration. `tools/prepare-mika-sprites.py` registers pose frames;
`tools/interpolate-mika-sprites.py` produced experimental optical-flow inbetweens
that were rejected for running. These pose experiments are retained for provenance
and are not the default character preview. `tools/prepare-mika-rig.py` extracts
eight cutout parts from `mika-rig-clean-source.png`, removes stray alpha pixels and
registers joint axes. Original sources are preserved. Pillow/numpy/OpenCV are
authoring-only tools, not Unity runtime dependencies. Unity generated the sprite
metadata and candidate prefabs. No serialized scene was hand-edited.

Implementation decisions: a fixed torso/head silhouette, constant limb lengths,
alternating diagonal support feet, world-locked stance contacts, and leg flexion
for landing. No whole-body scaling or gameplay timing change is used. Full prompts,
review limitations and revision history are in `docs/design/mika-animation/`.
Maintainers rejected the articulated experiment on 2026-10-24: feet/legs are too thin,
the assembled anatomy is unsuitable and the jump animation does not fit. The
optical-flow run experiment was also rejected. These assets/captures remain only
as provenance and negative examples, not accepted production content. The agreed
replacement is a consistently drawn complete-character run loop reviewed before
gameplay integration, followed by authored jump/landing sequences. See the decision
in `docs/design/art-direction.md` and `docs/design/mika-animation/README.md`.

`docs/design/mika-animation/rig-*.png` and the movement review video are actual local
Unity Camera.Render captures of the controller in an isolated local Physics2D
scene at 60 Hz on 2026-10-24, encoded with FFmpeg; no image generator was used for
the captures. Terms: project captures under `ASSET-LICENSE.md` where rights exist,
with underlying character provenance above. The recording reviews running, turns,
held/short jumps, landing and stopping; it does not verify installed builds or updates.

| Asset | Source / generator and model | Date | License / terms | Human creative decisions |
|---|---|---|---|---|
| docs/design/desktop-window-history/*.png | Actual local Unity 6000.3.27f1 Windows preview-player ScreenCapture; no generator/model | 2026-10-23 | Project captures under ASSET-LICENSE.md where rights exist; backdrop provenance below | Inspect fixed navigation with 60 release cards at standard, minimum, narrow and ultrawide sizes; preserve readable painted-menu layout and inspect remaining/total MB using simulated download data. |
| docs/design/menu-movement-integration/*.png | Actual local Unity Editor ScreenCapture of the integrated painted menu and movement lab; no image generator | 2026-10-23 | Project captures under ASSET-LICENSE.md where rights exist; underlying painted art provenance is recorded below | Preserve the approved painted menu and temporary readable course; explicitly label prototype gameplay and document the round trip. |
| Assets/Game/VisualEvidence/*.png; docs/design/references/movement-lab-playthrough.mp4 | Captures of the local Unity movement lab; Unity Pipeline capture / ScreenCapture, FFmpeg video encoding; no image generator | 2026-10-23 | Project screenshot/recording under ASSET-LICENSE.md where rights exist; Unity text resources remain Unity dependencies | Review the temporary cat and platform readability in normal and small grayscale views; record the easy and precision jumps without treating the greybox as final art. |
| Movement lab platforms, geometric cat, background silhouettes and labels | Original procedural Unity geometry; OpenAI Codex (GPT-6 family), no external assets or image generator | 2026-10-23 | Code under repository code license; original visual artwork under ASSET-LICENSE.md where rights exist; built-in Unity text resources remain Unity dependencies | Existing human direction requires an orange/cream quadruped, a clear playable plane and subdued backgrounds; this implementation uses temporary geometry pending character-art work in #10. Numerical course tuning is provisional. |
| docs/design/references/legacy-bosses/* (five PNG sheets, five JSON metadata files and generation records) | Java boss-art archive; records identify built-in OpenAI image generation; exact model, original reference images and generation dates unavailable | Archived 2026-10-23; generation dates unknown | ASSET-LICENSE.md where rights exist; historical reference only, provenance limitations in archive README | Preserve stomp guardian, flying owl and dragon ideas as optional inspiration; new character art may be refined or redesigned. PNG/JSON copies verified against originals. |
| docs/design/references/*-v2.png (three initial scene concepts) | Built-in OpenAI image generation; exact model ID not exposed; edits of earlier generated concepts in the same design conversation | 2026-10-23 | Project reference artwork under ASSET-LICENSE.md where rights exist; generated provenance does not establish copyright or exclusivity | User selected naturally proportioned cat, cartoon owl influence, painted 2D worlds; rejected 2.5D; required clear platform/background separation. See docs/design/reference-prompts.md. |
| Start menu and update UI | Original procedural layout; OpenAI Codex, model identifier not exposed | 2026-10-23 | Repository code license (PolyForm Noncommercial 1.0.0); no new image/font/audio assets | Original plain dark menu, superseded by the painted presentation below. Updates remain inside Settings with one reminder per new stable version. Existing Unity GUI resources are used. |

No third-party game assets have been imported.

## Mika movement completion and archive

The bounded apex experiment generated one pre-apex candidate with built-in OpenAI
image generation on 2026-10-24 (exact model ID not exposed). Source, endpoint
reference, exact prompt and rejection notes are in movement-completion/apex-pair.
Terms: ASSET-LICENSE.md where rights exist. Maintainers requested two targeted added
frames, conditional on the first being visually sound. The first still mismatches
head/trunk proportions and was not integrated; no second candidate was created.
An independent alpha-only cleanup removes disconnected specks from the four
active transition textures, preserving RGB and connected silhouette pixels,
dimensions and pivots. tools/clean-mika-transition-specks.py records the operation.

Maintainers rejected the cute legacy sample and retained the current in-game design.
movement-completion/in-game-inbetweens contains eight new whole-character midpoint
drawings generated with built-in OpenAI image generation on 2026-10-24 (exact
model ID not exposed), followed by a targeted recovery-pose edit. Exact prompts,
actual-game endpoint reference, mappings and registration choices are preserved.
Terms: ASSET-LICENSE.md where rights exist. Human direction requests more frames
between existing transitions, preserving character design, proportions and the
four-frame run. Processing uses one uniform scale, alpha cleanup and translation;
original endpoint drawings and overall preview duration are unchanged. This is
documentation-only review artwork, with no Unity integration or acceptance claim.

A small legacy-inspired style example is stored in movement-completion/legacy-cute-example.
Built-in OpenAI image generation created its eight complete-cat drawings on
2026-10-24; exact model ID was not exposed. The reference is the generated legacy
cat atlas (assets/images/cat/cat-actions-v1.png), whose PROMPT.md identifies built-in
image generation; its earlier generation date/model remain unknown. Only the cat
reference cells were cropped/mirrored, not legacy tile sheets or game code. Human
direction requested cuter round proportions, blue eyes, sturdy paws, curved body
postures and head/gaze following the jump. The exact prompt and processing choices
are preserved with the source. Terms: ASSET-LICENSE.md where rights exist. This
documentation-only example uses one 0.5 nearest-neighbor scale across all poses;
it does not alter Unity assets, the legacy checkout, physics or input timing.

Proportion review 3 is in movement-completion/revision-3: a coherent eight-pose
sheet generated with built-in OpenAI image generation on 2026-10-24 and refined
by a targeted head-consistency edit (exact model ID not exposed). Its sole identity
reference is original standing Mika; both prompts and the selected source are
preserved. Terms: ASSET-LICENSE.md where rights exist. Human direction rejected
flight-time shrinking and requires head/trunk consistency. Every pose uses one
global 0.72 scale, with translation-only shoulder registration and alpha cleanup.
Normal/slowed and stationary size-check loops remain documentation-only review
artifacts. No Unity integration or user acceptance is claimed.

Following the maintainers' report of abrupt transitions, movement-completion/revision-2
contains a review-only four-pose sheet from built-in OpenAI image generation,
2026-10-24, exact model ID not exposed. Terms: ASSET-LICENSE.md where rights exist.
Its identity reference uses the existing Mika drawings. The exact prompt and
uniform scale/toe-registration decisions are recorded alongside the source.
Human direction: shallower takeoff and more gradual recovery. No revision-2 art
is imported into Unity; it is not accepted production content.

Rejected Mika rig/optical-flow source, assets, code and tests have moved outside
Unity to docs/design/mika-animation/archive. Historical paths in this document
resolve through that prefix. Original Unity .meta files and exact source bytes
are preserved in manifest.json with SHA-256 hashes; archive checkout disables
line-ending conversion to preserve those hashes on both platforms.

Built-in OpenAI image generation created the four complete-character transition
drawings on 2026-10-24; exact model ID was not exposed. Source, exact prompt,
identity reference, normal/slowed review loops and manual registration decisions
are in docs/design/mika-animation/movement-completion. Active derived PNGs are
Assets/Game/Art/Mika/Transitions. Terms: ASSET-LICENSE.md where rights exist;
generation does not establish exclusivity or copyright. Human direction retained
the original four-frame run and sturdy paws, selected full-character drawing
instead of rejected rig/optical flow, and requested smoother flight/landing
transitions. Local processing only cleans alpha, applies one uniform scale and
translates drawings. The original active sheet has alpha-only speck cleanup;
all RGB values, dimensions, poses and retained alpha are unchanged. Its exact
original PNG and metadata remain archived. No new abilities or idle/fish behavior
were added. The integrated recording/strips are regenerated from Unity playback.

## Integrated Mika review evidence

`docs/design/mika-animation/integrated-movement-review.mp4`, the two
`integrated-review-*.png` strips and `integrated-review.json` were captured from
the original course/prefab in Unity 6000.3.27f1 on 2026-10-24 using
MikaMovementReview.Record. No image generator/model or third-party artwork was
used. FFmpeg encoded the video; Pillow cropped/labeled the strips and derived
grayscale. Terms follow the original project artwork under ASSET-LICENSE.md
where rights exist. Human direction retained the approved four-pose run and
requested real-character integration checks. The original source drawing is
unchanged; the Editor corrected run pose 6's sole pivot by ignoring disconnected
pixels. Review evidence is not acceptance of the remaining movement artwork.

## Complete-character Mika run study

On 2026-10-24 maintainers selected the earlier four-frame run for prototype
integration after comparing animated loops. `Assets/Game/Art/Mika/Original/`
contains Editor-created sprite metadata referencing the unchanged original
`mika-movement-candidate.png`; `Assets/Game/Resources/MikaOriginal.prefab` is
the corresponding cosmetic presentation. No new generated artwork is involved.
Human decisions: preserve original run poses 4â7 and substantial paws, remove
inbetweens, register visible sole pivots and retain physics/input timing.
Other original poses remain temporary; this does not accept the full movement set.
The apex transition reuses original tucked pose 6 as sprite slot 16 with the
airborne pivot shared by takeoff/fall. No image generation or repainting was used;
the human request was an additional pose at the ascent/descent transition.

`docs/design/mika-animation/frame-run-study/` contains an original generated
complete-cat run sheet and derived review artwork, produced with built-in OpenAI
image generation on 2026-10-24; exact model ID was not exposed. Terms:
ASSET-LICENSE.md where rights exist. The identity crop comes from the earlier
generated Mika movement source. Human direction selected fuller paws and
complete-character frames after rejecting the cutout rig. Local processing only
cleans alpha and translates frames; no optical flow or anatomical deformation.
See the study README for generation direction, processing and known defects.
This is review artwork with unresolved proportions and stride continuity, not
accepted production animation. No runtime assets or gameplay were replaced.

## Application icon

`tools/icon.ico` is the single authoritative original icon supplied by Leon Horner
from the legacy project's `assets/legendofcat.ico`, imported unchanged on 2026-10-23.
Original creation date and authoring software/model were not supplied; no image
generator was used for this import. Terms: project original artwork under
ASSET-LICENSE.md where rights exist. Human direction explicitly selected this
orange cat on a blue rounded square for all application surfaces, without redesign.
`Assets/Game/Branding/icon.png` is the exact 256 x 256 PNG entry extracted from the
ICO with `node tools/application-icon.mjs`; no resampling, recoloring or synthesis.
Unity generates platform icon sizes at build time. The launcher embeds the ICO;
Velopack uses the ICO on Windows and the PNG for Linux AppImage/desktop integration.
The earlier generated placeholder icons have been replaced/removed.

## Painted menu backdrop

`Assets/Game/Resources/Menu/painted-valley.png` is original generated menu scenery.
Built-in OpenAI image generation produced it on 2026-10-23; the tool did not expose
an exact model ID. Terms: ASSET-LICENSE.md where rights exist. No external font,
character, music or image was imported.

Human direction: maintainers selected a charming painted 2D adventure and required
clear foreground/background separation. Implementation decisions: a quiet dark
left area supports the readable menu panel; a warm valley vista fills wide windows.
The image is decorative scenery and does not establish campaign themes or routes.

Generation prompt (built-in tool):

> Use case: stylized-concept. Asset type: original 2D game main-menu background, landscape 1536x1024. A charming hand-painted forest river valley at warm golden hour, soft atmospheric blue-green distant hills and old mossy stone ruins, amber foliage framing the far edges, winding glimmering stream toward the distance. Painterly gouache brushwork, entirely 2D, warm adventure mood. Composition: left half tranquil low-detail deep teal woodland shadow to support a separate opaque UI panel, right half luminous misty valley vista; no sharp foreground platforms or apparent gameplay routes. Natural lighting, restrained contrast, soft edges. No characters, animals, text, logos, UI, buttons, buildings with recognizable brands, or watermark. This is decorative menu scenery, not a level layout.

## Mika apex atlas-edge correction â 2026-10-24

`Assets/Game/Art/Mika/Original/original-apex-isolated.png` is a local Unity
Editor-derived copy of the existing apex atlas cell with a two-pixel transparent
sampling border. No new image generator/model, drawing or scaling was used.
Source: the previously documented generated Mika movement atlas; existing
ASSET-LICENSE.md terms apply where rights exist. Human direction: remove the
neighboring atlas speck and retain the accepted apex alignment (-2, -14 source
pixels). Maintainers accepted the in-game result after playtesting. Original visible
RGBA and alpha are preserved; the atlas and sprite GUID remain intact.

## Mika natural look study, revision 3 â 2026-10-24

- Files: `art/blender/mika-v3/`, including the original source GLB, native Blender
  look study, editable material authoring script and actual Blender review renders.
- Human direction: both prior Blender revisions were rejected. Prioritize a
  natural-looking cat matching the concept art, especially anatomy, coat, eyes
  and ears; add bones later after the appearance works.
- Third-party source: Grab3D, **Tabby Cat**,
  https://grab3d.com/models/animals/cat/ (downloaded 2026-10-24).
  Source mesh and all source textures are dedicated to CC0 1.0. The original
  `source/LICENSE.txt` and `source/manifest.json` are preserved verbatim.
  The CC0 dedication permits modification and public source redistribution.
- Generator/model disclosure: Grab3D identifies an AI-assisted Meshy image-to-3D
  base, followed by cleanup, scaling, texturing and checking in Blender. Exact
  model revision and prompt are not provided. This source is not represented as
  original Codex sculpture or as a generation made from the maintainers' concepts.
- Local work: Codex/Blender 5.2.3 LTS material adaptation to ginger and cream,
  preserving source facial colors and fur detail; slightly narrower trunk; packed
  project concept references and studio cameras for full-body and face review.
  Known concept-image provenance remains as recorded in the earlier entries.
- Review: maintainers accepted the visible model on 2026-10-24 and requested a
  work-in-progress push linked to issue #49. This acceptance covers appearance
  only. Production topology, skeleton, animation, Unity validation and gameplay
  integration remain unfinished. Previous Blender models remain rejected.

## Mika Blender rig and motion candidates â 2026-10-31

- Files: `art/blender/mika-rig/`, including the native rig, baked FBX, texture
  maps, authoring/verification scripts and actual Blender motion review renders.
- Source and license: the accepted revision 3 Grab3D Tabby Cat adaptation above;
  its preserved CC0 license and Meshy AI-assisted source disclosure still apply.
  No new external character or image generator was used.
- Authoring: Codex and Blender 5.2.3 LTS, 2026-10-31. A working duplicate received
  voxel cleanup, regular-quad un-subdivision, surface fitting, UV/texture baking,
  skeleton, constrained heat weights, paw IK and keyed motion candidates. The
  accepted dense look study remains unchanged. The working mesh has mixed
  topology; it is not represented as anatomical hand retopology.
- Human decisions: retain the accepted natural appearance, open eyes, four
  resting paw contacts, independent ear/tail motion and editable Unity export.
  Normal/slowed loops are rendered from the actual rig, not generated motion
  illustrations. The inherited dark underarm marking remains visible.
- Validation: normalized four-influence weights, native support measurements and
  FBX reimport passed. Motion appearance, Unity import/materials and game
  integration remain unaccepted/unverified. See the folder README and validation
  report. Keep issue #49 incomplete and the existing 2D playable character intact.
- Revision 2, 2026-11-01: maintainers rejected the first gait as unnatural. Codex and
  Blender reauthored the run with pelvis/spine/shoulder coordination, forward
  head/neck alignment, staggered contacts, gathered/extended recovery and a
  trailing tail. New side/three-quarter loops are actual Blender renders. The
  same CC0 source and editable skin are retained; no new generated imagery or
  copied motion footage is used. Reference reading is linked in the folder
  README. Visual acceptance and Unity validation remain pending.

- Revision 3, 2026-11-01: human feedback requested stronger body movement for the
  paired-leg run. Codex and Blender 5.2.3 LTS authored increased spinal flexion,
  pelvic tuck/extension, body pitch/heave and tail follow-through on the same
  CC0-derived skin. Local motion reference: user-supplied
  `tumblr_n0r2iuDJRW1sg7h2jo1_1280-2378486781.gif`; creator and license unverified.
  This reference is not redistributed, embedded or used as a texture. No motion
  capture data was extracted; the animation curves are locally authored. Actual
  Blender renders show the revised candidate. Visual acceptance remains pending.

- Publication decision, 2026-11-02: maintainers approved pushing the current rig/run
  and moving PR #51 out of draft. Issue #78 records further motion improvements,
  varied runs with random selection, walking, idle animations and integration.
  Existing source, license and generator disclosures remain unchanged. This is
  approval of the authoring deliverable, not a Unity/gameplay validation result.

- Tail revision 4, 2026-11-02: maintainers found the running tail too stiff. Codex
  and Blender 5.2.3 LTS authored progressively delayed joint flexion and subtle
  sideways follow-through. Only the Run tail curves changed; the same CC0-derived
  skin and textures are used. No external artwork or new generation was used.
  Maintainers reviewed the actual Blender previews and approved adding the tail
  refinement to the original PR on 2026-11-02.

## Golden River background study â 2026-10-24

`Assets/Game/Resources/BackgroundStudy/painted-atlas.png` is original generated
prototype scenery, made with the built-in OpenAI image generation tool. Exact
model ID was not exposed. License: ASSET-LICENSE.md where rights exist. Source
reference: the project's archived `docs/design/references/golden-river-ruins-v2.png`, used
only for palette and painterly style. No external assets or fonts were imported.
Human direction: compare approximately three depth layers with a calm panorama;
retain warm painted 2D art, softer backgrounds and unambiguous gameplay edges.
Implementation decisions: three equal panoramic strips, runtime UV composition,
atmospheric fades and mirrored reuse; no character art changes. This atlas is
prototype artwork, with no user approval of final production background direction.

Built-in generation prompt:

> Use case: stylized-concept. Create a single 1536x1024 background layer ATLAS for a warm hand-painted 2D side-scrolling Golden River Path game prototype. Reference image is STYLE AND PALETTE ONLY. No cat, owl, characters, gameplay platforms, foreground, text or borders. Atlas has precisely THREE equal horizontal strips stacked vertically, each its own very wide panoramic landscape, no margin. TOP third: ONLY warm pale golden sunset sky, soft clouds and extremely distant lavender hills, no trees/buildings. MIDDLE third: atmospheric blue sage distant riverside forest, small recessed ruined tower silhouettes, river mist; fill entire strip with pale atmospheric sky above and soft river below. BOTTOM third: closer soft sage and muted ochre riverside trees and vegetation with open gaps, fill strip with pale atmospheric sky above and mist below. All three strips low contrast, painterly brush texture, no dark outlines, no horizontal walkable ledges or bridges. In EACH strip left and right edges have identical low-detail mist colors and landscape heights for horizontal reuse; broad subtle forms rather than obvious repeating landmarks. The result must be beautiful painted scenery, separated into the specified three strip regions for runtime composition, not a screenshot of a game.

## Golden River transparent replacement layers â 2026-10-25

`Assets/Game/Art/BackgroundStudyArchive/middle-cutout.png` and `near-cutout.png`
are original RGBA paintings generated with the built-in OpenAI image tool; exact
model ID was not exposed. Source reference: the project's archived Golden River Ruins v2,
used for palette/style. License: ASSET-LICENSE.md where rights exist. No third-party
asset or font was added. Original generated pixels are preserved. Prompts and
composition constraints: docs/design/background-study/cutout-prompts.md.
Human decision: maintainers identified insufficient lower scenery and blurry layer
transitions in Unity. Implementation: enforce the existing 16:9 presentation,
lower camera framing, use independent transparent silhouettes rather than broad
strip crossfades, retain image proportions, reject low-alpha halos at runtime and
place smaller near vegetation below the gameplay plane. This feedback does not
select A/B/C or approve final production backgrounds.

## Golden River painted terrain and corner framing â 2026-10-25

`Assets/Game/Art/BackgroundStudyArchive/painted-terrain.png` and
`foreground-corners.png` were generated with the built-in OpenAI image tool;
exact model ID was not exposed. Source reference: the project's Golden River Ruins v2
archive for style/palette only. License: ASSET-LICENSE.md where rights exist.
No external assets/fonts were added. Original PNG pixels are preserved; runtime
sampling separates the turf cap from repeatable stone fill and rejects corner
alpha halos. Full prompts: docs/design/background-study/terrain-and-corner-prompts.md.
Human direction: add foreground accents in the corners, at least double the test
length, and make platforms look grounded and fit the reference; some suspended
jump platforms are also acceptable. Implementation: a 109-unit lab with ten
massive stone/earth fronts and four tapered stationary floating rocks, clear
flat collision-aligned grass tops, and sparse dark lower-corner foliage outside
the landing plane. This remains prototype art and does not approve a final
background concept, level layout or campaign expansion.

## Golden River painted depth and hanging foliage â 2026-10-25

`Assets/Game/Resources/BackgroundStudy/foreground-river.png`, `meadow-surface.png`
and `hanging-foliage.png` are original generations from the built-in OpenAI image
tool, exact model ID not exposed. Source: the project's Golden River Ruins v2 archive for
style/palette. License: ASSET-LICENSE.md where rights exist. Original PNG pixels
are preserved; the renderer samples foliage atlas columns and rejects low-alpha
halos. Full prompts: docs/design/background-study/depth-and-foliage-prompts.md.
Human direction: visible spatial depth like the reference, small stones/water in
front, varied platforms behind them and backgrounds farther back; hanging leaves
and greenery with differing shapes/lengths are important. Implementation: a shallow
painted meadow face recedes behind each exact collision lip, different rock tints
and registration break repetition, ivy/moss/fern patches hang across fronts and
sides, and a separate foreground river overlaps the lower cliff bases. This is
painted depth within the 2D prototype, with no new swimming, moving-platform or
3D gameplay behavior. No final production art or A/B/C selection is implied.

## Golden River composition refinement â 2026-10-27

No new images or generators were used. Existing documented PNGs remain unchanged.
Human feedback rejected the high water, exaggerated platform perspective and
front-rim stance, requesting foreground/background coherence like the concept.
Rendering decisions: smaller lower river motifs aligned to world-space platforms,
quieter water saturation, narrow grass bands surrounding the unchanged contact
line, restrained side shading, larger rock motifs and mipmapped ground textures.
The original movement/collision geometry and Mika artwork are preserved. This
records a revision target, not user acceptance of final artwork or an A/B/C choice.

## Connected Golden River painting â 2026-10-27

`Assets/Game/Art/BackgroundStudyArchive/connected-river.png` is an original RGBA
painting generated with the built-in OpenAI image tool; exact model ID was not
exposed. Source reference: the project's Golden River Ruins v2 archive for palette/style.
License: ASSET-LICENSE.md where rights exist. Original generated pixels are
preserved. Full prompt: docs/design/background-study/connected-river-prompt.md.
Human direction: foreground water must connect to background water, potentially
using one image. Implementation: replace the separate foreground-river and
middle-cutout water paintings with a single river/bank/waterfall composition.
The full scene and lower cliff-base overlap sample the same texture and UVs on
registered background/foreground quads, with shared tint, scale and movement. Sky, foliage and playable
terrain remain separate. Superseded paintings are retained but not loaded by
this lab. No final production or A/B/C selection is implied.

## River composition correction â 2026-10-28

User review showed floating-looking cliff bases and missing foreground water.
No new pixels or external assets were introduced. The same river painting now
uses registered foreground copies drawn after nearby bank vegetation, replacing
the incorrect multipass order. Grounded cliffs have subtly broadened submerged
feet, and this bounded course keeps camera height fixed during jumps to retain
the water. Collision contacts and the four intentional suspended rocks are
unchanged. These are human-directed prototype refinements, pending visual review.

## Painted terrain modules â 2026-10-28

Sources: painted-pillar-v2.png and painted-bank-v2.png under
Assets/Game/Resources/BackgroundStudy/. Original generated PNG pixels are
preserved. Built-in OpenAI image generation; exact model ID not exposed.
Reference: the project's archived Golden River Ruins v2, for palette, brushwork and lighting.
License: ASSET-LICENSE.md where rights exist. Full prompts and output identifiers:
docs/design/background-study/terrain-module-prompts.md.

Human direction rejected the repeating rectangular-wall prototype, especially the
right platform. The replacement uses whole painted rock silhouettes, integrated
golden turf, asymmetric ivy, flowers and broad boulder feet. A wide bank painting
serves broad ground; a compact pillar serves narrow supports. Code registers the
painted landing row to collision independently of decorative crown and submerged
body height. No change to Mika, collision layout or physics. Shader alpha clipping
rejects generated outer haze; pixels remain unmodified. Two-source reuse and body
stretching remain prototype limitations, with visual acceptance pending.

## Terrain integration grading â 2026-10-28

No new generated assets. The original pillar/bank PNGs are unchanged. In response
to feedback about detached-looking platforms, shader grading reduces yellow
saturation, introduces restrained shared sage atmosphere and cool wet coloration
at grounded feet. A lower, narrowly irregular water mask reveals the boulder
silhouettes. No painted fake foam or independent water texture was introduced.
Human direction: connect platform lighting and shore contact to the environment;
final visual acceptance is pending.

## Shore connection and grass registration â 2026-10-28

painted-shore-v2.png under Assets/Game/Resources/BackgroundStudy/ is an original
transparent painting generated with the built-in OpenAI image tool; exact model
ID not exposed. Style reference: the project's archived Golden River Ruins v2. License:
ASSET-LICENSE.md where rights exist. Original generated pixels preserved. Full
prompt/output identifier: docs/design/background-study/terrain-module-prompts.md.

Human direction: join the right land-adjacent platform to surrounding banks and
remove Mika's slight apparent hover. A low mossy boulder/fern buttress connects
five selected banks below the playable plane, with no added collision. Existing
pillar/bank paintings are unchanged; UV registration now uses the actual central
load-bearing grass rows (pillar 0.748, bank 0.587), rather than brighter leaf tips.
Mika's prefab, presentation and collision physics remain unchanged. Final visual
acceptance remains pending.

## World-space shore and distant parallax â 2026-10-29

Maintainers rejected the moving shore contact and clipped middle/near trees, and
requested a more reliable layered composition. The lab now keeps connected river
banks, water and platform contact in world coordinates in every preset. Only sky
and an independent distant landscape parallax. The clipped near-cutout painting
is archived and no longer loaded. This supersedes the all-depths-moving study;
production direction and final visuals remain pending review.

New original generated PNGs under Assets/Game/Resources/BackgroundStudy/:
- painted-shelf-v3.png: shallow suspended fragment, jagged underside, no standing
  boulder feet; replaces vertically compressed pillar art on floating platforms.
- distant-canopy-v3.png: complete tree/tower silhouettes with transparent headroom,
  no river or connected foreground, placed behind the fixed world-space banks.

Generator: built-in OpenAI image generation, exact model ID not exposed.
Date: 2026-10-29. Reference: the project's Golden River Ruins v2 for style/palette/lighting.
License: ASSET-LICENSE.md where rights exist. Original pixels preserved.
Full prompts, output identifiers and creative decisions:
docs/design/background-study/world-shore-prompts.md.
Human decisions: preserve atmospheric parallax at a distance, stop contact drift,
replace cut trees, keep suspended bodies shallow without changing collision tops.
Two-point contact registration, existing paw alignment and separate shore
buttresses remain; no Mika source or movement physics changes were introduced.

## Separated valley and foreground test â 2026-10-29

New original source: Assets/Game/Resources/BackgroundStudy/recessed-valley-v4.png.
Built-in OpenAI image generation with transparent output; exact model ID not
exposed. Reference: the project's Golden River Ruins v2 for style/palette/lighting. License:
ASSET-LICENSE.md where rights exist. Original PNG pixels preserved. Full prompt
and output identifier: docs/design/background-study/separated-depth-prompts.md.

Human direction rejected the connected-river variants and explicitly requested
testing separate background, gameplay scenery and foreground. The valley has
recessed waterfalls terminating in mist and a forested lower edge, without a near
river plane. Existing foreground-river.png is reused independently, with its
original generation records above; no regeneration or pixel edit. Its earlier
rejection concerned attempted connection to background water. It now uses its own
material, world-space tiling and authored wave contour, with saturation/tint
applied only in the shader. The connected-river painting and StudyRiver pass are
archived and no longer loaded. Existing shelf/pillar/bank art, Mika and physics
remain unchanged. This is an experimental composition pending visual acceptance.

## Foreground water motion â 2026-10-30

No new bitmap assets or image generation. Existing foreground-river.png pixels
remain unchanged. Human direction selected Subtle distance, removed comparison
controls and requested animated near water. The StudyWater shader introduces
small color-masked refraction and moving highlights in bright cyan water while
retaining the original alpha shoreline and fixed warm/dark rocks. Its phase is
world-space and driven by explicit time for reproducible captures. Source,
generator and license records for the painting remain above. The selected
background factors are sky 0.05, valley 0.14 and canopy 0.08.

## Visible water flow revision â 2026-10-30

No new source artwork or generation. In response to invisible-looking motion,
StudyWater increases water/neutral-foam refraction and adds moving light streaks.
A second source-color mask prevents pulling rock colors into nearby water.
Normal animation uses the shader game clock; explicit time is opt-in for capture.
Original source pixels, warm/dark rocks, alpha wave contour and terrain are
unchanged. Previous subpixel shimmer is superseded.

## Running water activity â 2026-10-30

No source pixels or generator changes. Human direction requested stronger water
motion and more waves during running. Grounded body speed drives a smoothly
blended shader activity value, extra accumulated flow phase and additional fine
crests. Full running gives approximately 2.2 times baseline flow and 35% more
refraction; rock colors and authored alpha remain fixed. The dedicated
water-running.mp4 is an explicit full-activity render for visual comparison;
actual body-driven transitions are covered by motor/physics tests.

## Background study review archive (2026-10-30)

The curated evidence in `docs/design/background-study/archive/` contains exact
copies of historical repository media and seven user-provided feedback uploads,
plus H.264 review derivatives of existing local capture frames. No new artwork
was generated or retouched. Original paintings retain the source, generator and
license records elsewhere in this document; user screenshots document this project's Unity review,
and the reposted concept retains its existing generated-reference provenance.
Human curation selected thirteen major iterations, representative stills and
clips, and start/midpoint/end keyframes. The archive README records decisions;
`manifest.json` records source revisions, original upload names, SHA-256 hashes
and encoding details. Unknown capture dates/revisions are explicitly recorded.
All 291 raw capture frames remain untouched locally; the committed videos are
lossy review copies, not lossless backups of those frames.

## Golden River checkpoint prototype integration - 2026-10-30

The existing selected BackgroundStudy paintings now also dress the menu's
MovementCourse prototype. No new generated images or modified source pixels are
introduced. Human decisions: reuse fixed Subtle distance, painted ground/shelves,
separate foreground water and running-responsive waves; preserve the original
seven-platform layout and both checkpoint positions. The course camera holds
y=1 with a 5.5-unit orthographic half-height to retain the river during jumps.
Three Unity Editor-created Resources materials retain references to the original
scenery shaders in standalone builds. Their metadata is preserved.

The checkpoint-prototype evidence uses the actual Resources course, controller,
presentation and lifecycle in an isolated Unity physics scene. Scripted fixtures
place Mika at each checkpoint, induce falls, pause/retry and restart. The recording
is reproducible with BuildBackgroundStudy.RecordCheckpointPrototype; it is not a
claim of a continuous manually played traversal. No imported artwork or new license
is involved. Existing generator and license records still apply.

## Extended checkpoint prototype and trimmed water geometry - 2026-10-30

Existing paintings are reused unchanged for a 109-unit, fourteen-platform course
with four checkpoints. No new images, source-pixel edits or licensed assets were
introduced. Human choices: preserve the opening route, extend using existing
grounded and shallow suspended modules, reduce the default overlay to 350x52
pixels, and keep detailed controls behind Controls/pause.

The foreground water source's opaque content ends below v=0.242. A mesh covering
v=0..0.25 preserves world/UV registration and a filtering margin while omitting
75% empty quad area. The wave shader and source images are unchanged. The existing
takeoff drawing is selected immediately on grounded jump input; no character art
or jump-force constants changed. Actual Windows preview screenshots, the render
comparison and measurement limitations are recorded in
docs/design/background-study/extended-prototype/README.md. The earlier shader
branch experiment was discarded after showing no measured benefit.

## Background study review corrections - 2026-10-31

Six unused historical paintings (connected-river, middle-cutout, near-cutout,
painted-terrain, meadow-surface and hanging-foliage) now live under
Assets/Game/Art/BackgroundStudyArchive/ rather than Resources. Images, original
GUIDs, metadata and generation/license records are preserved. Current locations
and SHA-256 hashes are indexed in docs/design/background-study/historical-asset-locations.json.
The earlier grouped meadow/foliage generation records remain historical; only
foreground-river from that group is part of the selected runtime.

Active artwork and texture importer settings are unchanged. Mipmaps remain off
for the fixed orthographic alpha-cutout art pending a separate coverage-aware
minification review. This avoids changing grass/leaf contours and adding mip
storage in this correction; it is not a measured performance improvement.
Geometry/camera/parallax now use the placed course coordinate frame so translated
and uniformly scaled courses retain visual/collider contact and stable water UVs.
No new artwork, animation, traversal mechanic or source-pixel edit was introduced.
See docs/design/background-study/review-2026-10-31.md for tests and limitations.

## Stomp prototype greybox - 2026-10-31

- Source: original runtime rectangles, labels and impact marker in `StompArena.cs`; authored by Codex (GPT-6), no image generator or external asset source.
- License: repository project license. No third-party artwork was added. Existing MikaOriginal keeps its existing provenance.
- Human direction: issue #12 requests a small greybox head-jump encounter with readable anticipation/attack/recovery; exact rules and difficulty require user review.
- Creative choices proposed for review: stationary anonymous target, striped warning/solid ground attack, white exposed head, restrained impact flash and short damage protection.
- Evidence: `docs/design/stomp-prototype/{anticipation,attack,recovery}.png`, generated from the actual Unity runtime arena by `StompReview.Record`. These are review screenshots, not production background/character assets.

- Damage feedback revision (2026-10-31): user selected recoil without teleport and a smooth half-opacity protection pulse. No source art changed. `damage-{left,right,closed-head,ground}.gif` and corresponding CSVs were captured from Unity local-scene physics by `StompReview.Record`; FFmpeg encodes the generated frame sequence at its recorded speed. Loop resets are demonstration boundaries.

- Moving-head/feedback revision (2026-10-31): user selected a moving vulnerable head, a brief hit flash and a discreet tone, excluding new heart-loss/health UI. The bounded sinusoidal patrol, original sprite flash shader and 120 ms softly enveloped descending sine tone were authored with Codex (GPT-6), under the repository project license. No external audio, image generator or source-art edits are used. `damage-moving-head.gif`/CSV capture actual Unity local-scene physics; `damage-tone.wav` exports the generated runtime waveform at the configured source volume. Exact tuning and final encounter acceptance remain provisional.

- Damage-hop/contact-star revision (2026-10-31): maintainers rejected the lateral recoil and first sine tone, selected a vertical hop preserving running, and approved a small cream impact star with sparks and a reduced white flash. The star is original native six-point mesh geometry in StompArena, authored with Codex (GPT-6), under the repository project license; no raster generator or external asset is used. New contact-star/run-left/run-right evidence comes from actual Unity local-scene physics.
- The three unselected `docs/design/stomp-prototype/sound-options/*.wav` previews are original deterministic filtered-noise synthesis from `tools/generate-stomp-sound-previews.py`, authored with Codex (GPT-6) on 2026-10-31 under the repository project license. No third-party samples or pitched voices are used. Human direction requested discreet alternatives without the rejected tone/pitch glide; selection remains pending and gameplay currently has no damage sound. Earlier `damage-tone.wav` is a rejected historical preview.

- Cat damage vocal candidate (2026-10-31): **Angry Cat Meow** by **bevibeldesign**, source https://freesound.org/people/bevibeldesign/sounds/350411/, source license **CC0 1.0**, https://creativecommons.org/publicdomain/zero/1.0/. Original is a performed pitch-bent human voice; no AI generator/model is involved. The public HQ MP3 preview and source/derived SHA256 hashes are retained in `docs/design/stomp-prototype/sound-options/cat-reaction/`. Codex edited a 420 ms excerpt with short fades and restrained peak level, with no further pitch change; reproduce using `tools/prepare-cat-reaction-preview.py`. Human direction rejected the three abstract noise proposals and satisfied/attention-seeking meow, requesting an abrupt, surprised, slightly rough damage cry. This vocal candidate is unselected and not enabled in gameplay; subjective approval remains pending.

- Real-cat vocal auditions (2026-10-31): **Cat Angry Meow.WAV** by **softcoresoft**, https://freesound.org/people/softcoresoft/sounds/327438/, licensed **CC BY 4.0**, https://creativecommons.org/licenses/by/4.0/. Actual cat hissing/meowing per creator; no AI generator/model. Public HQ source preview retained in `docs/design/stomp-prototype/sound-options/real-cat/` with hashes/attribution. Codex prepared source seconds 0.9-2.1 as a natural-speed 1.2-second excerpt and a pitch-preserving 4/3-tempo 0.9-second edit; mono PCM16/48 kHz, short fades and gain 0.65. Reproduce via `tools/prepare-real-cat-preview.py`. Human direction rejected the previous human-voice clip as too short/not cat-like and requested a real-cat voice with a longer recognizable ending. Both new auditions remain unselected and are not enabled in gameplay; attribution and modification disclosure must accompany redistribution.

- Selected damage voice (2026-10-31): user chose the second real-cat audition, `real-cat/short-reaction.wav` (0.9 seconds), copied unchanged to `Assets/Game/Resources/StompDamageVoice.wav`. **Cat Angry Meow.WAV** by **softcoresoft**, source https://freesound.org/people/softcoresoft/sounds/327438/, **CC BY 4.0**, https://creativecommons.org/licenses/by/4.0/. Edits remain the source 0.9-2.1-second excerpt, pitch-preserving 4/3 tempo, mono PCM16/48 kHz, short fades and gain 0.65; gameplay volume is 0.5. Editor import preloads PCM. Attribution and edit disclosure are bundled in `Assets/StreamingAssets/THIRD-PARTY-NOTICES.txt` for player redistribution. Prior audition-only status is superseded for this selected clip; all rejected variants remain inactive.

- Combat-signal refinement (2026-10-31): user requested both a better contact effect and clearer warning/attack/open-head cues. Codex (GPT-6) authored original native mesh geometry with an irregular feathered cream core, warm rim and tapered brush strokes, plus closed-head crosses, open-head chevrons, pulsing diagonal hatching and active strike marks within the collision band. No raster generator, external art or new audio was used; existing source artwork and selected voice remain unchanged. Prototype code follows the repository code license. `damage-signals.gif`, `signals-small-grayscale.gif`, refreshed contact/movement captures and the grayscale recovery PNG derive from actual Unity camera renders; FFmpeg creates the scaled/grayscale review copies. These are review evidence, not accepted production boss art.

- Distinct enemy-hit feedback (2026-10-31): maintainers selected separate forms for player and enemy damage. Codex (GPT-6) authored an original native feathered annulus mesh for a flat expanding ring and a separate narrow head-edge overlay. The ring stays at the contact point; the overlay follows the head without changing closed-head marks. Existing warm player burst and selected real-cat voice remain unchanged. No new external asset, image generator or audio is introduced; code follows the repository code license. Color/grayscale camera captures document both hit types and terminal fade for review. User also requested main-menu order Movement lab, then Simple combat lab.
- Review corrections (2026-11-01): original procedural cap/flash geometry now ends at the existing collision surface; ring placement uses the uncorrected swept contact and the moving head interval. Native Unity Game View captures include the responsive HUD and letterboxed arena at small/narrow window sizes; FFmpeg produces grayscale review copies. Authored with Codex (GPT-6), under the repository code license. No new source artwork, generated bitmap asset, external dependency or audio edit was introduced. Human direction requested exact contact alignment and small-window motion readability while preserving the selected damage behavior.
- Final-review readability pass (2026-11-01): the existing HUD title includes a compact phase hint in its original UI font, while world-space geometric signals stay unchanged. Pause is omitted on results. The `integration-review/` recordings are actual resized Unity Game View frames after normal main integration; FFmpeg encodes color/grayscale copies. Authored with Codex (GPT-6), under the repository code license. Human direction requested readable small-window labels without obstructing gameplay, preserving the approved artwork, audio and mechanics. No new art source, raster generator, font or audio edit was introduced.

## Golden River introduction variety - 2026-11-01

- Source: five original transparent PNG paintings generated with the built-in OpenAI image generation tool; exact model identifier was not exposed. No third-party reference image, font, brand or character was supplied.
- Runtime paths: `Assets/Game/Resources/GoldenRiver/{shelf-root,shelf-masonry,landmark-waterwheel,landmark-viaduct,landmark-willow}.png`. Generated source pixels and alpha are preserved; Unity imports clamp edges, disable mipmaps and use uncompressed textures with a 2048 maximum dimension.
- License: project original-art policy in ASSET-LICENSE.md (CC BY-NC 4.0 only to the extent project rights holders own applicable rights; no copyright claim is created for otherwise unprotected AI output). No additional third-party dependency or license.
- Human creative direction: maintainers measured the earlier introduction at 61 seconds but rejected it as very boring, requesting different platform heights/sizes, different floating-platform graphics and significant unique background locations. This authorizes this bounded gameplay/visual iteration, not final art acceptance or completion of #73.
- Creative implementation: rooted slate island and broken masonry shelf have distinct silhouettes and registered landing contacts, with their natural roughly 3:1 source proportions retained. One abandoned watermill, one broken aqueduct and one ancient willow mark separate sections; each is instantiated once with absolute anchor-based parallax, without tiling or mirrored duplicates. Atmospheric tint/saturation keep background landmarks behind the crisp playable plane. Existing bank, shelf, valley, water and Mika provenance remains applicable.
- Exact generation prompts: `docs/design/golden-river-main-route/variety-prompts.md`. `GoldenRiverReview.Record` captures actual Unity course views at 960x540 and 640x360, plus grayscale versions of the smaller renders; these static authoring captures are not player-input recordings.

### Golden River composition refinement - 2026-11-01

Maintainers reported 60.7 seconds and rejected pasted/cut-out landmark boundaries,
mixed styles within floating sequences and the pale willow. The existing five
generated source PNGs remain unchanged. Original shader/code changes preserve
painted landmark partial alpha, apply per-landmark brightness/fog and assign one
art family per connected floating sequence. The willow is darker and retains more
source color instead of pale atmospheric mixing. No new image generator request,
source-pixel edit or third-party asset is involved. Existing generation prompts,
model disclosure and original-art license caveat above remain authoritative.

### Landmark base transitions and lower crossings - 2026-11-01

Maintainers circled remaining lower mill mist/ground patches and requested the same
correction across the other landmark paintings, together with lower floating
supports near the water. All three landmark materials now use the same local
source-UV base/side alpha transition. The five original source PNGs and their
license/generation disclosures are unchanged. Geometry lowers two existing
suspended sequences; registered platform art follows their unchanged colliders'
widths. No new generated or third-party image is involved. Review captures now
also cover lower boundaries and the two low crossings.

## Supported Golden River landmark hills - 2026-11-01

- Source: built-in OpenAI image generation EDIT tool, two separate edit passes per landmark (six calls total); exact model identifier not exposed. First pass referenced the original project landmark; second pass referenced its intermediate solid-hill composition. Final source PNGs retain generated pixels/alpha without manual raster processing.
- Active files: `Assets/Game/Resources/GoldenRiver/landmark-{waterwheel,viaduct,willow}-hill-v2.png`. The two shelf PNGs keep their existing paths and provenance. Original isolated landmark PNGs and their GUID-bearing metadata are retained under `Assets/Game/Art/GoldenRiverArchive/`, moved with Unity AssetDatabase and excluded from player packages. The intermediate edit outputs are not runtime assets.
- License: the same original-art policy in ASSET-LICENSE.md, CC BY-NC 4.0 only to the extent project rights holders own applicable rights; no copyright claim in otherwise unprotected AI output. No third-party artwork or license was introduced.
- Human creative direction: maintainers rejected the latest mist/opacity blend as stranger than before and requested a real ground plane under the landmark, descending out of the image like a hill without an abrupt or blurred edge. This supersedes the local base/side feathering approach above.
- Creative decisions: paint complete rounded supporting hills in the same layer as each landmark, expand the surrounding landscape/headroom, retain recognizable landmark identity, render the source's natural grass/stone silhouette with the existing cutout policy, and position the solid lower canvas below the camera. Remove the experimental opacity feather and partial-alpha halo path; keep existing brightness/fog grading, reversible unique anchors, independent foreground river and gameplay geometry.
- Full prompts: `docs/design/golden-river-main-route/hill-prompts.md`. Final edited composition remains subject to in-game review. Static Unity center/entry/exit/low-crossing captures document the proposed result, not final acceptance.

## Continuous Golden River scenery and coherent terrain variants - 2026-11-02

- Source: seven original outputs from the built-in OpenAI image generation tool, exact model identifier not exposed. Two new-generation calls created valley/canopy panoramas; five edit calls referenced the existing original `shelf-root.png` or `shelf-masonry.png` to preserve material/lighting while authoring different grounded/compact shapes. No third-party image or character was supplied. Generated source pixels/alpha are preserved.
- Active additions under `Assets/Game/Resources/GoldenRiver/`: `valley-panorama-v3.png`, `canopy-panorama-v3.png`, `bank-{narrow,medium,wide}-v3.png`, `shelf-root-compact-v3.png`, `shelf-masonry-compact-v3.png`. Existing shelves/hill paintings and their provenance remain applicable. Unity-generated .meta files and importer policy accompany the additions.
- License: existing original-art policy in ASSET-LICENSE.md, CC BY-NC 4.0 only to the extent project rights holders own applicable rights, without asserting copyright in otherwise unprotected AI output. No third-party license or dependency added.
- Human direction: remove conspicuous scenery repetition before the clouds, match suspended platforms to grounded ones and stop relying only on scaled copies. Creative choices: two continuous asymmetric natural panoramas without repeating castles, three grounded rock structures matched to span widths, two stout compact suspended forms, common slate/limestone/grass/light palette and preservation of material families across each connected crossing. Existing clouds, foreground water, supported landmark hills and gameplay remain unchanged.
- Prompts/reference roles: `docs/design/golden-river-main-route/continuity-prompts.md`. Capture utility includes earlier problem locations, opening banks and late/exit panorama coverage. Easter egg ideas are recorded as proposals only; none was embedded into this asset set.

## Unique ruins and decorative easter eggs - 2026-11-02

- Source: built-in OpenAI image generation tool, exact model ID not exposed. Two edits restore different original ruins in the new panoramas, four new-generation calls create the original cat king/fish pair/noticeboard/cat-rock, and two follow-up edits enlarge the keep and replace the physically implausible thin-edge sleeping-cat sign with a broad roof. Intermediate candidates are not runtime assets. Generated final pixels/alpha are preserved.
- Active additions: `Assets/Game/Resources/GoldenRiver/egg-{cat-king,watching-fish,no-cats-sign,cat-rock}.png`; final panorama paths remain valley-panorama-v3.png/canopy-panorama-v3.png. No borrowed character, brand, text font file or other third-party image was used.
- Human direction: preserve cool ruins as unique different structures, allow one larger ruin, implement each of the four suggested jokes once, distribute them beyond the intro, make the sleeping cat physically supported and let the fish drift in water instead of remaining static.
- Creative implementation: unique keep battlement statue, independently bobbing/tilting fish sharing a single pair texture with separate UV regions, broad two-post rain-roof noticeboard with exact "No cats" text, and subtle boulder pareidolia embedded in the final bank. Fish bodies are occluded by the existing river. Decorative movement/placement code is original repository code; no new gameplay, music, sound, collectibles or durable data.
- License: existing original-art policy in ASSET-LICENSE.md (CC BY-NC 4.0 only to the extent applicable rights are owned; no copyright claim is created for unprotected AI output). Full prompts, edit references and rejected sign correction: `docs/design/golden-river-main-route/ruin-egg-prompts.md`. User visual acceptance remains pending.

2026-11-02: valley-panorama-v3.png revised using the built-in image-generation tool (model identifier not exposed), two edits from the existing original generated panorama. Original generated project artwork; no third-party source. Human direction: replace the rejected sharp floating cat-king cutout with a smaller stone carving supported by the castle parapet, sharing painted lighting and depth. Exact prompts: docs/design/golden-river-main-route/integrated-king-prompt.md. Rejected cutout archived with its Unity metadata.

2026-11-02: egg-watching-fish.png replaced with a built-in image-generation edit of the original rounded fish pair (model identifier not exposed). Human direction: retain round blue-grey and gold characters; horizontal swimming pose, smaller eyes, bodies below the water with turquoise attenuation. Slender trout experiment rejected and unused. Exact prompt: docs/design/golden-river-main-route/round-fish-prompt.md. Original generated artwork; no third-party sources.

2026-11-02 original-style correction: restored bank-wide-v3 from the original painted-bank-v2 without pixel changes; regenerated narrow/medium bank geology and the valley from original painted style references using the built-in image tool. The rejected pale limestone/flat mountain direction is superseded. Added river-stones-slab-v1 as an edit of the original foreground river, with a long flat slab, split angular stones and pebbles. Model identifier not exposed; original generated sources, no third-party inputs. Exact prompts and human decisions: docs/design/golden-river-main-route/original-style-prompts.md.

The same original-style restoration also repaints both long and compact root/masonry shelves from their own silhouettes using painted-bank-v2 as the style reference (four built-in image edits). Their original contact heights and family silhouettes are retained; prompts are in original-style-prompts.md.

2026-11-02 water/statue correction: river-water-v2 and river-rock-groups-v1 are original built-in generated images; repeated water contains no stones and six separate painted groups are each used once. Prior repeating slab artwork archived through Unity with metadata. A generated high-resolution stone cat study was vector-masked and composited onto the existing castle using PhotoCraft 0.19.0; sources/cat-king-composite.pcraft preserves the layers, with source/cutout PNGs alongside. The rejected full-panorama refinement is unused. Model identifier not exposed. Exact prompts and human composition decisions: docs/design/golden-river-main-route/water-and-statue-prompts.md.

2026-11-02: egg-no-cats-sign.png repainted with the built-in image tool using original painted-bank-v2 as the style reference, preserving the supporting roof, sleeping cat and exact text. Original generated assets, model identifier not exposed; prompt and creative decisions in docs/design/golden-river-main-route/sign-style-prompt.md. PhotoCraft layered statue source also removes residual old foreleg pixels behind the new carving; the remainder of the panorama stays intact.
2026-11-03. river-rock-groups-v2.png adds six unique river formations generated with the built-in image tool. Original project art. The six additional motifs are a broken ring, stepped strata, tilted blade, double shelf, uneven slabs and fractured boulder. Each motif has one fixed placement.
The standalone cat rock was archived with its Unity metadata. The statue was composited in PhotoCraft from its original cutout at twice the previous resolution, on a 4344 by 1448 valley canvas.
2026-11-03. river-rock-groups-v3.png adds six more individual river formations, created with the built-in image generator as original project artwork. The new locations, sizes, water depths and atlas cell bounds were selected by hand. PhotoCraft vector masks remove sky pixels from the statue cutout before compositing it onto the parapet.
2026-11-03. PhotoCraft vector masks remove detached paint specks from the Golden River bank and shelf textures. The masks target isolated alpha regions and preserve the attached terrain and larger flowers.

2026-11-03. far-valley-panorama-v4.png is an original built-in Imagegen edit of canopy-panorama-v3. Human direction sets three skyline shapes and valley fog, with the former canopy archived. The game positions the new painting higher behind the near valley, and cools its atmospheric color. Exact prompt:

> Edit this transparent 3:1 painted game panorama into a distant atmospheric landscape layer with fully transparent sky above the silhouette. Preserve canvas and opaque coverage at bottom. Shift the main skyline upward into the middle third so distant ridges remain visible behind a nearer forest. At 25â37% across, a densely forested tall ridge with irregular treetops and warm golden rim. At 40â54% across, a broad open valley notch framed by a pair of receding blue-violet ridges, the biggest open distant vista. At 55â70% across, overlapping lower rounded hills with alternating woodland and open slopes. Smoothly connect the three views, soft broad color masses and varied silhouettes, cool blue lavender distance, warm subtle sunset light, mist collected low in valleys, distinct crisp ridge contours, original storybook brushwork. No buildings, no repeated mountains, no white or black sky fill, no frames or text.

## Golden River ascent â 2026-11-04
Two original PNGs, landmark-hillside-fortress-v1 and shelf-ascent-masonry-v1, generated with the built-in OpenAI image generation tool. Exact model identifier was not exposed. No third-party artwork was used. License follows ASSET-LICENSE.md and its original/generated-art rights caveat. Human direction approved the original painted blue-violet rock, golden foliage and teal ivy style, unique supported ruins and varied platform shapes. The fortress has a continuous opaque hillside below its ruins. The shelf uses a cropped left UV margin to exclude the raised buttress from its standable silhouette. Exact prompts are in docs/design/golden-river-main-route/ascent-prompts.md. Original code supplies platform guides and deterministic motion. Existing source provenance remains applicable. Visual acceptance and human timing remain pending.

The fortress received one additional built-in image edit to fit its entire silhouette inside the canvas and remove the clipped left boundary. The final PNG replaces the intermediate at the same path; its Unity GUID is preserved.

## Ascent preview corrections â 2026-11-04
Maintainers rejected clipped shelf ends, bare guides and stretched cliff banks. The built-in OpenAI image generation tool edited the original generated masonry shelf to create a complete broken end without the raised buttress. A new original tall cliff source was generated for high banks. Exact model identifier is not exposed. Existing ASSET-LICENSE.md original/generated-art policy applies. Human direction preserves golden foliage, blue-violet rock and teal ivy. Full prompts are appended to ascent-prompts.md. Shader grading retains more aqueduct/willow color without brightening the willow. Physics changes and removal of debug-like guides introduce no external asset or dependency.

Final tall-bank source bank-tall-ascent-v1.png is 1060x1484. The renderer retains its native aspect ratio and anchors the authored grass row to the collision surface; the full rocky foot remains below the foreground river. It is used only for high banks after the intro. One late narrow high bank was widened to preserve a submerged base at native proportions. The corrected shelf uses full UVs; the earlier cropped-left treatment is superseded. Bare platform guide lines are removed following user rejection.

## Continuous ascent landscape and matching cliff rim â 2026-11-04
Five built-in OpenAI image-generation edits (model identifier not exposed): two extended landscape compositions, two localized join repairs and one tall-bank vegetation correction. Only original project images were supplied. PhotoCraft 0.19.0 resized the extension studies, masked their generated left halves, preserved the original intro layers, aligned copied layers, and evaluated localized painted join studies. The final two-layer composite keeps the original intro over the continuous extension study with a narrow 32-source-pixel edge transition beyond the intro framing; the localized patch studies were excluded after render review. Layered sources are near-extended-panorama.pcraft and far-extended-panorama.pcraft under docs/design/golden-river-main-route/sources. Final PNGs are near-extended-panorama-v1 (8688x1448) and far-extended-panorama-v1 (4344x724). Unity imports the wider panorama with an 8192 cap; landscape height and original intro texel density are retained. Original source panoramas remain preserved. The tall rim edit uses bank-wide-v3 as the grass/ivy style reference, with detached upper paint specks masked in PhotoCraft. Exact prompts are in ascent-prompts.md. Existing ASSET-LICENSE.md original/generated-art rights caveat applies; no external licensed asset was introduced. Human decisions require continuous background motion, solid platforms, a matching leafy rim and removal of the easy crossing's catch shelf.

## Shelf collision contours â 2026-11-04
Codex authored original native polygon geometry against the five existing root/masonry shelf paintings. Contours follow the load-bearing stone body, excluding hanging foliage and roots, and share the exact rendered source registration. No bitmap pixels, character drawings, third-party asset or image-generation request were introduced. Human direction requested silhouette-matched hitboxes, smoother camera motion and correction of an edge-induced airborne hold. Geometry/code follow the repository code license; existing painting provenance remains applicable.
# Golden River checkpoint landmarks â 2026-11-05

Original generated artwork: `Assets/Game/Resources/GoldenRiver/checkpoint-states-v1.png`, `checkpoint-tree-v1.png`, and `checkpoint-arch-v1.png`. Created with the built-in image generation tool; underlying model identifier not exposed. No external asset/license dependency; generated for this repository and public redistribution. Human decisions: distinct tree/ruin checkpoint settings, clean transparent cutouts, complete grounded feet, blue-violet stone and golden foliage; dark unvisited paw, warm glowing current paw, dark burnt-orange passed paw without emission. Maintainers rejected the initial pale passed state. Final sprite atlas removes the intermediate white halo. Runtime shader adds restrained engraving-only pulsing, no external bloom. Prompt specifications and generation/edit decisions: [checkpoint authoring](docs/design/golden-river-main-route/checkpoints-and-pacing.md).

2026-11-05 checkpoint grounding correction: original code-authored, UV-registered grass overlap meshes reuse the corresponding existing platform painting/material without editing bitmap pixels. Stone, tree roots and arch feet are embedded 0.08 world units. No new generator, third-party asset or license dependency. Human direction: visible contact should activate the checkpoint, with vegetation hiding the pasted-looking bottom seams.

2026-11-05 checkpoint activation presentation: original code-authored shader interpolation and fourteen procedural soft radial spark quads reuse the existing checkpoint atlas. Human direction: gradually brighten only the touched checkpoint and release warm rising sparks; keep the distant passed marker change immediate. The fixed stone silhouette is preserved while engraving colors blend. No new bitmap generation or third-party asset/license dependency.
# Golden River finale paintings â 2026-11-08

Original generated project artwork made with the built-in OpenAI image generation tool (exact underlying model ID not exposed), with no third-party sources or additional third-party redistribution restriction. Files in `Assets/Game/Resources/GoldenRiver`: `finale-wall-v1.png`, `finale-pier-v1.png`, `finale-garden-v1.png`, `finale-hillside-v1.png`, `finale-gate-v1.png`, `finale-guide-v1.png` and `finale-vertical-guide-v1.png`. Two additional original generated landscape strips extend the existing near/far panoramas through PhotoCraft native compositions in `docs/design/golden-river-main-route/sources/finale-{near,far}-panorama.pcraft`.

Human decisions: retain painted golden grass/daisies, violet stone and deep teal ivy; author distinct wall, compact pier and rooted garden forms; remove raised wall stumps from playable tops; create one supported hillside ruin and a distinct final pointed gate; give moving platforms credible painted counterweight frames; preserve complete feet, clean transparent openings and original intro/ascent registration. No new character artwork or Easter Eggs. Final prompt specifications, extraction edits, contact rows, collision/footing choices, landscape composition and provenance are recorded in [Finale art](docs/design/golden-river-main-route/finale-art.md). Unity-generated metadata is preserved. This records asset origin, not final player acceptance.

Follow-up on 2026-11-08: `finale-rubble-v1.png` is an additional original built-in OpenAI image generation asset (exact model not exposed), with no third-party source or additional third-party redistribution restriction. Human direction rejected a floating grass-topped shelf on top of a terrace and instead selected a low, flat-based stack of blue-violet fallen masonry, small teal moss and warm edges, without a lawn, hanging underside, scenery or halo. It is integrated with a stepped solid contour and registered grass at its base. The full final prompt specification is in the linked Finale art record.


## Golden River watchtower detour  2026-11-08

`Assets/Game/Resources/GoldenRiver/finale-watchtower-v1.png` is an original generated transparent painting made with the built-in OpenAI image generation tool (exact model identifier not exposed). Source output: `exec-c32edae8-5c5e-4fbe-9ab3-f8a6619a7ad6.png`. Existing `ASSET-LICENSE.md` generated-art policy applies; no external asset or licensed reference was supplied. Human creative direction: lengthen the measured 100-second finale through a collapsed tower with a short reversal, varied landings and local recovery, preserving golden vegetation, violet masonry and teal ivy. Full prompt and integration decisions are recorded in `docs/design/golden-river-main-route/finale-art.md`.

The existing near panorama is extended to 14332×1448 using an original generated right-hand continuation (`exec-85ff45e6-365c-4214-ace3-bd4154ece0d6.png`, built-in image generation, exact model not exposed) and PhotoCraft composition. The original project's terminal edge was the only reference; the original intro/ascent mapping is preserved. Editable source: `docs/design/golden-river-main-route/sources/watchtower-near-panorama.pcraft`. The generated-art policy above applies. Prompt, rejected low-ridge study and contour/ground decisions are documented in `finale-art.md`.

## Mika water-recovery prototype â 2026-10-31

- Asset: `Assets/Game/Resources/WaterRecovery/reactions.png`, four complete-character
  reaction drawings in a horizontal atlas. Original generated artwork from the
  built-in OpenAI image generation tool; exact model ID was not exposed.
- Reference: existing original Mika artwork, specifically
  `Assets/Game/Art/Mika/Original/original-apex-isolated.png`. No third-party input.
- License: project `ASSET-LICENSE.md` where rights exist; no claim that a license
  creates copyright in unprotectable generated output.
- Human direction: user requested a splash, zoom focused on facial animation,
  head submersion, brief black fade and checkpoint return, and explicitly asked
  to evaluate an implemented first version. Natural orange/cream quadruped identity
  retained; surprised eyes, lifted chin, blink and closed eyes selected for review.
- Generation specification: transparent four-cell horizontal sheet, complete cat
  facing right, same dimensions/markings/registration, sturdy paws tucked downward,
  green eyes, ears slightly back, restrained expressions, no water/background/text,
  no stretched body or detached pieces. The original reference was supplied as
  identity/style guidance. Source pixels are retained in the atlas.
- Integration decisions: rigid frame changes and mirrored facing, world-space
  submersion mask, code-drawn droplets/ripples and camera zoom. No optical flow,
  cutout rig or whole-body deformation. Editor import preserves native proportions
  without mipmaps or compression. Visual acceptance remains pending under #60.

## Mika storyboard water-entry revision â 2026-10-31

- Active asset: `Assets/Game/Resources/WaterRecovery/turn-reactions.png`, eight
  connected head-and-neck drawings in a four-column/two-row atlas. Original
  generated artwork from the built-in OpenAI image generation tool; exact model
  ID was not exposed. Uses project `ASSET-LICENSE.md` where rights exist.
- Reference: original generated six-panel storyboard archived at
  `docs/design/water-recovery/storyboard/approved-storyboard.png`, accepted by the
  user after rejecting the first version's floating-body animation.
  The storyboard itself used existing Mika and the game screenshot as references.
  No third-party input or new outside dependency is used.
- Human decisions: preserve the accepted zoom/fade; submerge chest/shoulders early;
  turn Mika's eyes and head from profile toward the viewer in three-quarter view;
  blink while descending; use an early shoulder splash to connect the drawings.
- Full generation prompt, selection and registration notes are in
  `docs/design/water-recovery/storyboard/generation.md`. An initial atlas attempt
  lacked adequate cell separation; the selected second atlas added explicit
  padding constraints. Native alpha/source pixels are retained.
- Implementation uses one pixel scale for all drawings and a registered bottom-row
  pivot. No optical flow, cutout rig, morphing or whole-body deformation is used.
  The current falling drawing continues through initial impact for 0.14 seconds;
  the original prototype reaction sheet above is superseded at runtime. New
  source is confined to water recovery, with existing locomotion artwork retained.
- Concept approval permits implementation; final in-game visual acceptance
  remains pending.

## Golden River shark â 2026-11-13

- Water recovery shark frames at `Assets/Game/Resources/WaterRecovery/shark-frames.png`.
- Original artwork drawn and exported through PhotoCraft 0.23.1 MCP using manually specified filled curves and ellipses. The four registered poses cover approach, opening jaws, full gape and closing jaws. No external source artwork or generative model was used.
- The requested creative direction was a rare shark encounter. The artwork uses a stylized blue-gray silhouette and a bloodless bite followed by checkpoint recovery. License is the repository license.

## Golden River shark breach â 2026-11-13

- Runtime atlas: `Assets/Game/Resources/WaterRecovery/shark-breach-frames.png`.
- Original OpenAI ImageGen artwork, exact model ID unavailable. PhotoCraft 0.23.1 MCP cropped and exported the registered transparent atlas. The earlier PhotoCraft drawing remains archived in Git history.
- Human direction: realistic great white anatomy and muted shading, high breach, downward catch and larger water impacts. Repository asset terms apply. See [artwork and prompt](docs/design/water-recovery/shark-breach-art.md).

## Golden River shark splash â 2026-11-13

- Runtime atlas at `Assets/Game/Resources/WaterRecovery/shark-splash-frames.png`.
- Original OpenAI ImageGen artwork, exact model ID unavailable. PhotoCraft 0.23.1 MCP resized and exported the alpha atlas. Repository asset terms apply.
- Human direction used irregular water sheets, foam and receding surface ripples to match the painted river. See [artwork and prompt](docs/design/water-recovery/shark-breach-art.md).

## Golden River camera-facing shark â 2026-11-13

- Runtime atlas at `Assets/Game/Resources/WaterRecovery/shark-lunge-frames.png`.
- Original OpenAI ImageGen artwork, exact model ID unavailable. PhotoCraft 0.23.1 MCP resized and exported the alpha atlas. Repository asset terms apply.
- Human direction specified a jump scare with an attack from directly below Mika and an open-jaw lunge toward the camera. See [artwork and prompt](docs/design/water-recovery/shark-lunge-art.md).

## Level progress HUD

- **Golden River and Movement Lab progress artwork**, 2026-11-13. Original layered
  PhotoCraft shape artwork authored for this project, with no external assets or image
  generation model. The first concept was selected for implementation. Golden River
  uses violet masonry, ivy, and gold pigment. Movement Lab uses rounded river stones
  and a blue-green fill. Both use a diamond for the active checkpoint and a pennant
  for the finish. The editable PhotoCraft review files live in
  `docs/design/level-progress/`. Transparent runtime exports live in
  `Assets/Game/Resources/LevelProgress/`. Licensed under the repository license.
  The top-center revision adds a deterministic pigment and brush-texture pass
  with Pillow, using the PhotoCraft exports as source. No external texture or
  generation model was used.

- **Mika progress portrait**, 2026-11-13. Original layered PhotoCraft illustration
  with a warm tabby coat, striped forehead, and pale muzzle. Licensed under the
  repository license. The HUD checkpoint markers reuse each course's world
  renderer artwork. The stroke retains each course's painted fill.

- The revised progress portrait crops Mika's existing original gameplay
  sprite at the neck and downsamples it for HUD use. It retains the source
  artwork's license and uses no new generation model.
  The portrait now uses the near-frontal frame from Mika's existing painted
  water-recovery turn atlas. The frame preserves the source colors and is
  cropped and downsampled for the HUD.

- **Front-facing Mika progress portrait**, 2026-11-13. Original layered
  PhotoCraft illustration based on Mika's painted orange coat, tabby markings,
  pale muzzle, and green eyes. The symmetric eye and nose placement establishes
  a head-on view. Licensed under the repository license. No generation model
  or external artwork was used.

- **Playable Mika reference portrait**, 2026-11-13. Generated with OpenAI
  ImageGen (built-in image model, exact revision undisclosed), using the
  playable apex sprite and revision 3 movement identity artwork as references.
  The brief specified the playable cat's narrow face, tall pink ears,
  olive eyes, irregular orange tabby markings and cream muzzle, with a
  straight-on gaze. The selected output was cropped and downsampled for HUD
  use. Distributed under the repository license.

- **Run stopwatch**, 2026-11-14. Runtime asset
  `Assets/Game/Resources/Menu/run-stopwatch.png`. Original artwork generated
  with the built-in OpenAI ImageGen tool (exact model revision undisclosed).
  Maintainers supplied a painted river and waterwheel scene as a style reference
  and asked for a fresh, detailed clock with no HUD backdrop. The generation
  brief specified a weathered brass stopwatch, an ivory face with bold hands,
  and gold-green ivy. The selected image was cropped and downsampled to fit a
  128-pixel RGBA texture with transparent padding. See ASSET-LICENSE.md for
  the project's CC BY-NC 4.0 terms.

  The animated revision uses a built-in ImageGen edit of the same icon. The
  edit brief removed the fixed hands and retained the brass case, ivory
  dial, gold pin, hour marks, ivy, and transparent edges. The game draws
  a decorative hand that snaps forward 30 degrees each elapsed second.

  The simplified HUD trial uses a built-in ImageGen edit of the handless
  revision. At the maintainers' request the brief reduced detail to a clean brass
  rim, ivory dial, four hour marks, simple crown, and one ivy leaf. The icon
  was cropped and downsampled with alpha, and the moving hand was aligned
  to the new dial pin.

  The pointer is an original code-drawn tapered hand with filtered alpha
  edges. Maintainers requested a classic profile and more consistent visual
  weight across tick positions. No new image model or external asset was used.


## Golden River audio review - 2026-11-21

- Assets: Assets/Game/Resources/GoldenRiverAudio/{river,jump,land,checkpoint,complete}.wav.
- Source: original procedural PCM authored with tools/generate-golden-river-audio.py; deterministic Python standard-library synthesis, no recordings, external samples or third-party music. Generator: OpenAI Codex-authored script; no generative audio model.
- License: project PolyForm Noncommercial 1.0.0 license; source script and generated waveforms may be publicly redistributed under its terms.
- Human creative direction: issue #74 requests restrained river ambience and meaningful jump/landing/checkpoint/completion sounds. The initial candidate uses cyclic filtered noise, soft contacts and short ascending chimes; no background music. Final timbre, mix and in-game presentation remain pending player review.


## Golden River audio rejection and listening gate - 2026-11-21

The owner rejected the original procedural river, movement and checkpoint candidate. All five original clips now live in Assets/Game/Tests/Editor/Fixtures/RejectedGoldenRiverAudio as Editor-only technical fixtures; they are not production-approved and are no longer loaded by the playable level. Their source and original license remain as recorded above. The existing generator now reproduces only these rejected fixtures.

New sound candidates must first be presented as standalone auditions outside Assets and approved explicitly before any game integration. This applies to replacement water, movement, checkpoint and completion sounds. Technical test success is not artistic acceptance.


## Standalone Golden River listening samples - 2026-11-21

Location: art/audio/auditions-2026-11-21, outside Unity Assets and player packaging. Status: unapproved auditions only; no gameplay references.

River: Park ambiences by Thimras, https://opengameart.org/content/park-ambiences, CC0 1.0. Movement: Fantozzi recordings from https://opengameart.org/content/fantozzis-footsteps-grasssand-stone, CC0 1.0. Original checkpoint studies: OpenAI Codex-authored deterministic modal synthesis, project PolyForm Noncommercial 1.0.0 license. No generative audio model. Third-party recordings and derivatives retain their CC0 license.

Exact source URLs, checksums, excerpt times, processing, licenses, creative response to the rejection and reproduction steps are in the audition README and tools/prepare-golden-river-auditions.py. Integration requires the owner to hear and approve the actual clips first. These recordings are candidates, not approved cat-paw recordings or final loop/mix assets.


## Golden River river approval and wind/magic auditions - 2026-11-21

Owner decision: art/audio/auditions-2026-11-21/river-natural.wav is approved as the river sound; final loop/mix review remains. Movement sounds are deferred and may be omitted. The owner requested occasional softly fading wind instead, plus a magical checkpoint sound matching the orange glow and sparks. Dry material checkpoint taps are superseded.

New unapproved standalone samples: art/audio/wind-and-magic-review/wind-gusts.wav and checkpoint-magic-comparison.wav. No new Unity import, gameplay references or integration. Wind source: Park ambiences by Thimras, https://opengameart.org/content/park-ambiences, CC0 1.0; source WAV SHA-256 5c381856745b4706e7eba55eb9271a61a530e90c05df8126adb2db89ecfa6c5a. Field recording and derivatives retain CC0.

Checkpoint variants: original deterministic synthesis authored through OpenAI Codex, project PolyForm Noncommercial 1.0.0 license; no generative audio model or external sampled instrument. Preparation uses Python and FFmpeg. Exact excerpt times, processing, envelopes, synthesis decisions and reproduction are in the review README and tools/prepare-golden-river-wind-and-magic.py. Actual clips require owner listening approval before integration; fixed production wind intervals are not yet decided.


## Approved wind and shortened magical checkpoint audition - 2026-11-21

The owner approved wind-gusts.wav and requested a shorter checkpoint sound matching the brief orange flash. River and wind clips are selected; movement sounds remain deferred. New standalone checkpoint-magic-short.wav contains two 0.6-second variants with rapid bloom, concentrated sparks and compact reflections. It remains outside Assets and requires listening approval before integration. Source/generator: original deterministic OpenAI Codex-authored tools/prepare-short-checkpoint-audition.py, no external samples or generative audio model, project PolyForm Noncommercial 1.0.0 license. Earlier long magical cues are superseded; wind cadence and final mix remain review work.


## Checkpoint rejection and short magical success audition - 2026-11-21

The owner explicitly rejected the previous short checkpoint A/B as completely unsuitable. The replacement should be magical and clearly communicate accomplishment. New standalone checkpoint-success-cue.wav lasts 0.75 seconds; checkpoint-success-audition.wav repeats it twice for listening. Both remain in art/audio/wind-and-magic-review outside Assets, unapproved for integration. River and wind approvals remain; movement is deferred.

Source/generator: original deterministic OpenAI Codex-authored tools/prepare-checkpoint-success-audition.py, project PolyForm Noncommercial 1.0.0 license, no external samples, copied tune or generative audio model. Creative decisions: rapid consonant rising glass/harp-like voices, warm resolving harmony and concentrated fine sparks with a compact fade. This is a proposed response to feedback, not a claim that the sound is accepted.


## Fuller magical checkpoint success audition - 2026-11-22

Owner feedback: the 0.75-second success direction is better, but should be more epic and may last somewhat longer. New art/audio/wind-and-magic-review/checkpoint-epic-success.wav lasts 1.65 seconds; checkpoint-epic-audition.wav repeats it twice. Both remain unapproved standalone review files outside Unity Assets and gameplay. River/wind selections remain approved; movement is deferred.

Source/generator: original deterministic OpenAI Codex-authored tools/prepare-epic-checkpoint-audition.py using Python standard library; project PolyForm Noncommercial 1.0.0 license. No external samples, copied tune or generative audio model. Creative decisions: retain the rising glass-like success gesture, broaden its arrival with a low foundation and warm major voicing, add fine sparks and a gently fading stereo space. The owner must hear and approve the actual replacement before integration.


## Wordless choir and crystal checkpoint audition - 2026-11-22

Owner-selected direction after rejecting the previous fanfare: success/reward plus magical awakening; floating wordless choir plus crystal/soft bells; immediate magical burst and soft decay; one continuous 2-3-second cue without pauses or repeated blocks. New art/audio/checkpoint-choir-review/checkpoint-choir-crystal.wav lasts 2.7 seconds and remains unapproved outside Unity Assets/gameplay. River and wind remain selected; movement is deferred.

Choral source: Short Choir by Breviceps, https://freesound.org/people/Breviceps/sounds/444491/, published 2018-10-24, CC0 1.0. The unmodified public high-quality MP3 preview is retained under the audition sources folder; SHA-256 6ee2b2b3db396c81ed6544f254b8470c6293e1d0eb349e7f896f1aa2ad8e5f83. It is third-party material, not a project recording. Source and choral derivatives retain CC0.

Adaptation/original crystal design: OpenAI Codex-authored tools/prepare-choir-checkpoint-audition.py with Python and FFmpeg, project PolyForm Noncommercial 1.0.0 license for script/original synthesis, no generative audio model or copied tune. Creative decisions: harmonized immediate choral arrival, simultaneous crystal accents, fine sparks and continuous soft spatial decay. Exact processing, source URLs, licenses and reproduction are in the audition README. Direction choice does not approve the rendered clip; listening approval remains required before integration.


## Crystal-only checkpoint correction - 2026-11-22

The owner corrected sound-color answer 2 to B only: crystals and soft bells, without choir. Success/reward plus magical awakening, immediate burst/soft decay and a continuous 2-3-second format remain selected. The choir candidate is superseded. New standalone art/audio/checkpoint-crystal-review/checkpoint-crystal-bloom.wav lasts 2.7 seconds and remains unapproved outside Unity Assets/gameplay. River/wind approvals remain; movement stays deferred.

Source/generator: original deterministic OpenAI Codex-authored tools/prepare-crystal-checkpoint-audition.py, Python standard library, project PolyForm Noncommercial 1.0.0 license; no external samples, third-party tune or generative audio model. This cue does not use the Breviceps choir source. Creative decisions: aligned soft crystal/bell arrival, subtle inharmonic modes, fine sparks and continuous stereo decay; no voice or stepped fanfare. Source, reproduction and listening gate are documented in the review README.


## Concrete achievement reference and separate attributed audition - 2026-11-22

Owner reference: Achievement Unlock by Universfield, https://pixabay.com/sound-effects/film-special-effects-achievement-unlock-243762/. Its page describes a triumphant orchestral achievement fanfare. The Pixabay recording is reference-only, not acquired, analyzed or committed; no aural match is claimed. Its Content License restricts standalone redistribution, so this is not a source asset for the public repository.

Separate new audition: art/audio/checkpoint-achievement-reference/checkpoint-achievement-audition.wav, three seconds adapted from Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Published 2026-06-16. Required credit: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, CC BY 4.0; adapted for audition by lead-in removal, loudness adjustment, three-second excerpt and edge fades. No endorsement implied. Original and derivative retain CC BY 4.0. No sampled recreation of the Universfield reference.

Unmodified public MP3 preview retained under the audition sources folder, SHA-256 689d41efd0585c2e034436d64c1ef00c655c2d2a92eec0103574ff9b1c5ed2e9. Preparation: FFmpeg through OpenAI Codex-authored tools/prepare-achievement-reference-audition.py, project license for script only. The source author describes handcrafted design with VST/royalty-free sounds and no AI; this adaptation uses no generative audio model. Exact source URL, processing, author/license and credits are in the audition README. This is an unapproved standalone alternative outside Unity Assets/gameplay; reference selection does not approve it. River/wind remain selected, movement remains deferred.


## Achievement entrance correction - 2026-11-22

Owner feedback: the attributed achievement direction is closer, but the opening sound is unwanted. New standalone art/audio/checkpoint-achievement-reference/checkpoint-achievement-clean-start.wav removes the first 0.4 seconds of the retained audition and adds a 20 ms entry fade; all subsequent main/tail PCM is unchanged. Approximately 2.58 seconds, not repeated. Still unapproved and outside Unity Assets/gameplay.

Source remains Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Additional changes: opening-effect removal and short entry fade. Original/derivative retain CC BY 4.0, with required credit and earlier adaptation details in the audition README. Preparation: original OpenAI Codex-authored tools/prepare-achievement-clean-start.py, Python PCM editing; script under project license, no generative audio model or added sample. River/wind approvals and deferred movement remain unchanged.


## Softer checkpoint entrance audition - 2026-11-22

Owner feedback: the entrance is still abrupt. No extra tool installation is needed. New standalone art/audio/checkpoint-achievement-reference/checkpoint-achievement-soft-start.wav retains the 0.4-second opening-effect cut and changes only the entry to a 220 ms sine-squared rise, replacing the 20 ms linear fade. Main/tail PCM remains identical after the fade; approximately 2.58 seconds. Unapproved and outside Unity Assets/gameplay.

Source/credit remains Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Additional adaptation: longer smooth entry fade; retain existing required attribution and source/change records. Preparation: OpenAI Codex-authored tools/prepare-achievement-clean-start.py --soft-start, Python PCM processing, project license for script, no new sample or generative audio model. River/wind approvals and deferred movement remain unchanged.

## Ranged combat lab primitives - 2026-11-15

- Source: original procedural geometry in RangedArena.cs; authored with OpenAI
  Codex on 2026-11-15, no external asset or image-generation model used.
- License: project-owned original code/geometry, under the repository license.
- Human creative decisions: separate immediate paw pulse and charged arcing light
  orb; J/K controls, height based on hold duration, movement-facing release.
- Prototype interpretation: cool narrow pulse, warm round orb, growing charge,
  square closed shield versus round open target, restrained hit/block marks.
- Existing MikaOriginal artwork is reused with its recorded provenance unchanged.


Ranged lab update (2026-11-15): maintainers selected a shared attack button, weapon
switching, independent magazines and active-weapon-only reload. The original
procedural presentation now labels the selected weapon, remaining rounds, charge
and reload percentage; no additional external or generated artwork was used.

Maintainers requested filled/hollow ammunition dots on 2026-11-15. The HUD reuses
the original procedural disc texture to draw cream circles with dark centers
for spent rounds; no additional artwork or external asset was introduced.
The follow-up HUD adds a reload progress bar and reuses the pulse/orb silhouettes
as selected-weapon icons, alongside their English names.
The compact weapon/ammo/reload HUD is anchored at bottom center at the maintainers'
request; the former upper control/debug panel is removed.

Accepted initial visual revision (2026-11-15): maintainers selected an original
procedural paw with a small light spark to replace the pulse HUD stripe. The paw
uses five existing disc-texture stamps and a small cross-shaped spark. The
permanent blue facing bar in front of Mika is removed. No external artwork, new
image model or additional source asset was used.

The local direct-attack trial shows the paw and orb indicators together, retaining
their original procedural symbols and filled/hollow ammunition dots. Maintainers
requested a larger pause menu with directly visible input descriptions. No new
external artwork or image generator is involved; the owner accepted this initial prototype on 2026-11-15.


## Selected Golden River in-game sound review - 2026-11-22

The owner explicitly authorized integrating the latest soft-entry checkpoint, selected river and wind for an in-game feel test. Water should stay quiet; gusts should become noticeable occasionally and fade. This is playable review authorization, not final mix acceptance or merge/release approval.

Runtime assets: Assets/Game/Resources/GoldenRiverAudio/river-loop.wav (15.4-second loop from the selected Thimras river audition; omit audition edge fades and crossfade the same source over 0.6 seconds), wind-01.wav and wind-02.wav (the selected eight-second gusts, with their original envelopes), and checkpoint.wav (byte-for-byte copy of the selected checkpoint-achievement-soft-start.wav). Exact preparation: tools/prepare-level-one-audio.py. Source generation/model: Thimras field recordings and TommasoMotteran handcrafted stinger; no new generative audio model. Preparation uses OpenAI Codex-authored Python and Unity import settings.

River/wind: Park ambiences by Thimras, https://opengameart.org/content/park-ambiences, CC0 1.0 https://creativecommons.org/publicdomain/zero/1.0/. Original download URLs/checksums and approved audition processing are recorded above and in the audition READMEs. Recordings and derivatives retain CC0.

Required checkpoint attribution: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Adapted: excerpt, loudness adjustment, first 0.4-second removal, 220 ms smooth entry and retained ending fade. Source and derivative retain CC BY 4.0. No endorsement implied. Credit/source/license links appear in Settings > Sound credits. No Pixabay recording is included.

Human decisions: keep movement sounds absent, quieter river background, more audible isolated passing wind, selected softened checkpoint entrance. Initial review mix/timing and reproducible build/playtest steps: docs/design/level-one-audio-playtest.md. Asset metadata is generated by the pinned Editor; all older rejected sounds stay Editor-only, and unselected audition sources remain outside Unity.


## Varied forest wind audition - 2026-11-22

The owner rejected the repetitive in-game wind and its thunderstorm-like ending. Replacement proposals remain outside Unity pending listening approval: art/audio/wind-variety-review. Source: Forest, close up of trees rustling in the wind.wav by Anya_Media, https://freesound.org/people/Anya_Media/sounds/523389/, published 2020-06-22, CC0 1.0 https://creativecommons.org/publicdomain/zero/1.0/. The unmodified public MP3 preview is retained with its SHA-256 in the review README; recordings and derivatives retain CC0.

Prepared 2026-11-22 with Python/FFmpeg and OpenAI Codex-authored tools/prepare-varied-wind-auditions.py; no generative audio model. Human direction: varied passing gusts, gentle endings, reduced low rumble, quiet river unchanged. Four different sections have varied durations, envelopes and relative strengths; two 260 Hz high-pass stages reduce rumble and a 6 kHz low-pass softens the top. Runtime clips and credits are unchanged. Subjective sound acceptance and integration remain pending.


## Long receding wind study - 2026-11-22

The owner rejected the forest gusts as rain-like and requested longer receding wind. New standalone art/audio/long-wind-review/long-receding-wind.wav is 17 seconds, with a gentle rise and long continuous release, made from original deterministic filtered pink-noise synthesis in tools/prepare-long-wind-audition.py. Generator: OpenAI Codex-authored Python and FFmpeg, 2026-11-22; no generative audio model, external recording or sample. Original code and sound: project PolyForm Noncommercial 1.0.0 license. Human direction: avoid leaf/rain patter and thunder-like rumble; emphasize sustained passing air and slow retreat. Listening acceptance remains pending; runtime and existing river/checkpoint are unchanged. See review README for reproduction and processing.


## Selected continuous-air runtime wind variations - 2026-11-22

After hearing the 17-second wind study, the owner requested a shorter loud section and multiple irregular in-game variations, authorizing this scoped revision. Four original deterministic filtered-pink-noise variants replace the earlier Thimras wind clips in Assets/Game/Resources/GoldenRiverAudio/wind-01.wav through wind-04.wav. Lengths: 12.5, 14, 11.5 and 13.5 seconds. Earlier fourth-power cosine release, independent noise seeds, subtle air-band balance/frequency changes and peak strengths 0.32/0.288/0.304/0.272 preserve a long fading tail while shortening the loud crest. No field recordings, rain, leaves or thunder samples are used.

Generator/source: original OpenAI Codex-authored tools/prepare-runtime-wind.py, Python and FFmpeg, prepared 2026-11-22; no generative audio model. Code and generated sounds follow the project PolyForm Noncommercial 1.0.0 license. Human decisions: shorten the loud part, retain the airy long retreat, vary environmental gusts irregularly. Runtime randomly excludes the previous clip and leaves 10-24-second quiet gaps. Settings credits now distinguish the original wind from the unchanged CC0 Thimras river and CC BY 4.0 TommasoMotteran checkpoint. Final in-game acceptance remains pending. Existing Unity metadata is preserved; new clip metadata comes from Editor import.


## Checkpoint upper-band knock reduction audition - 2026-11-22

The owner asks to remove knocking among the higher tones of the integrated checkpoint cue. Standalone proposal: art/audio/checkpoint-achievement-reference/checkpoint-achievement-reduced-knock.wav, 2.582 seconds, same stereo timing/soft entry. Source: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. The original retained preview and earlier excerpt/level/entrance adaptations remain documented above; new changes attenuate upper-band transient attacks and high-frequency ringing. Source/derivative retain CC BY 4.0; attribution required, no endorsement implied.

Generator/processing: original OpenAI Codex-authored tools/prepare-checkpoint-reduced-knock.py, Python standard library, prepared 2026-11-22; no generative audio model, external added sample or replacement melody. Preparation code: project PolyForm Noncommercial 1.0.0. Human direction: remove the unwanted knocking/high-tone artifact while retaining the selected achievement cue. Mixed-source separation is approximate; explicit owner listening remains required. The runtime and player credits remain unchanged until selection.


## Residual checkpoint ringing audition - 2026-11-22

The owner still hears a very quiet background bing in the reduced-knock proposal. New standalone art/audio/checkpoint-achievement-reference/checkpoint-achievement-reduced-ring.wav attenuates five narrow measured resonances (1238, 1394, 1556, 1857 and 2336 Hz) in that proposal, without new sound, timing changes or normalization. Source: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Source/derivative retain CC BY 4.0; retain earlier adaptation notices and add narrow resonance attenuation. No endorsement implied.

Prepared 2026-11-22 with original OpenAI Codex-authored tools/prepare-checkpoint-reduced-ring.py and FFmpeg; no generative audio model or new sample. Preparation code: project PolyForm Noncommercial 1.0.0. Human direction: remove the residual background bing while retaining the warm achievement body. Spectral analysis informs candidate bands but does not verify the subjective artifact; owner hearing remains required. Runtime audio and player credits remain unchanged.


## Diagnosed checkpoint bell-layer reduction - 2026-11-22

The owner hears the delayed repeating bing in diagnostic middle-band B and more clearly at the end of high-band C. New standalone art/audio/checkpoint-achievement-reference/checkpoint-achievement-warm-body.wav omits the middle band of a 12th-order crossover at 800/2500 Hz, keeps the low body and fades the half-level high band from 0.15 to 0.8 seconds. This is a stronger correction after unsuccessful narrow notches and deliberately loses more bright musical content. Listening acceptance is pending; no isolated-stem removal or final suitability is claimed. Runtime, river/wind and player credits unchanged.

Source: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Retain previous excerpt/entry/transient adaptation notices and add middle-band omission/early upper-band fade. Source/derivative retain CC BY 4.0; attribution required, no endorsement implied. Prepared 2026-11-22 with original OpenAI Codex-authored tools/prepare-checkpoint-warm-body.py and Python/FFmpeg, no generative audio model or new samples. Preparation code follows the project PolyForm Noncommercial 1.0.0 license. Human direction: remove the delayed repeated bing, preserve the warm achievement body, present for listening first.


## Longer checkpoint entrance shimmer audition - 2026-11-22

The owner finds the warm-body correction much better but its shiny entrance too short. New standalone art/audio/checkpoint-achievement-reference/checkpoint-achievement-long-shimmer.wav keeps the low body and omitted middle layer, stretching only the early already-gated upper layer with pitch-preserving FFmpeg atempo=0.55, nominally 0.8 to 1.45 seconds. Later source ringing stays excluded, total cue duration stays 2.582 seconds. No new sample, notes, delay feedback or normalization added.

Source: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Source/derivative retain CC BY 4.0; retain previous adaptation notices and add early-shimmer pitch-preserving stretching. No endorsement implied. Prepared 2026-11-22 with original OpenAI Codex-authored tools/prepare-checkpoint-warm-body.py --long-shimmer and Python/FFmpeg; no generative audio model. Preparation code follows the project PolyForm Noncommercial 1.0.0 license. Human decision: retain the improved warm-body correction but extend its shiny entrance. Listening acceptance pending; runtime, river/wind and player credits unchanged.


## Approved long-shimmer checkpoint gameplay integration - 2026-11-22

The owner approved checkpoint-achievement-long-shimmer.wav and requested gameplay integration. Assets/Game/Resources/GoldenRiverAudio/checkpoint.wav now copies that reviewed file byte-for-byte; existing Unity metadata retained. Exact source preparation and listening history are in art/audio/checkpoint-achievement-reference/README.md; tools/prepare-level-one-audio.py selects this final audition. Source: Fantasy Achievement Unlock - Magical Stinger by TommasoMotteran, https://freesound.org/people/TommasoMotteran/sounds/859080/, CC BY 4.0 https://creativecommons.org/licenses/by/4.0/. Source and derivative retain CC BY 4.0, attribution required, no endorsement implied.

Adaptations: excerpt/level and softer entry, upper-band transient attenuation, middle bell-layer omission, early upper-layer fade and pitch-preserving stretch of that early shimmer. Prepared with original OpenAI Codex-authored Python/FFmpeg tools, 2026-11-22, no generative audio model or added sample. Preparation code follows the project PolyForm Noncommercial 1.0.0 license. Human decisions: the stronger bell-free warm-body direction was much better; extend the shiny entrance; approve this resulting actual file for gameplay. Player credits reflect these changes. River/wind unchanged. No completion artwork, animation or sound created for the separate unapproved ending recommendation.


## Pause-aware existing presentation - 2026-11-22

The owner requests the whole world to freeze after losing focus, including moving platforms, as expected during normal pause. Existing water, mill/willow and fish-ripple shaders now receive the course animation clock; recovery surface ripples use the sequence clock. Existing Mika presentation and camera smoothing freeze, with no new frames, deformation, geometry, textures, sampled audio or image/audio generator. Platform pause/resume changes physics simulation state while preserving phase. All original artwork, source notices and licenses remain unchanged. This is a pause-correctness change, not acceptance of new artwork or the separate unapproved finish proposal.


## Selected natural water-entry sound - 2026-11-22

The owner requested a water-fall effect. Initial approval of the base splash was revised to quieter/softer before integration; the strongly softened version was rejected as too soft. The owner explicitly approved water-entry-splash-quiet.wav, keeping a clear natural attack at lower level. Runtime Assets/Game/Resources/GoldenRiverAudio/water-entry.wav is its byte-identical copy. Human direction: a recognizable, restrained plunge when Mika hits the river; no added shark or underwater loop.

Source: jump-into-water.flac by yurkobb, published 2015-07-06, https://freesound.org/people/yurkobb/sounds/280219/, CC0 1.0 https://creativecommons.org/publicdomain/zero/1.0/. Public MP3 preview retained with checksum in art/audio/water-entry-review/README.md. The author describes a lake jump recorded on Zoom H1 and normalized; this project does not claim the recording. Source/derivatives retain CC0. Prepared 2026-11-22 with FFmpeg and original OpenAI Codex-authored tools/prepare-water-entry-audition.py --quiet, no generative audio model or new sample. Preparation code follows the project PolyForm Noncommercial 1.0.0 license. Adapted: excerpt, low/high filtering, level normalization, edge/tail fades and half-gain quiet version, preserving natural attack. Original and rejected auditions stay outside Unity; only the selected quiet clip is packed. Settings > Sound credits includes the optional source credit.


## Volume slider presentation - 2026-11-22

The owner requested a slider instead of discrete volume buttons. The original procedural menu palette supplies a thin centered rail and thumb; no external artwork, new font or image generator was used. Actual Windows player settings views are retained under docs/design/level-one-audio-review/volume-slider-640.png and volume-slider-960.png. Existing underlying art provenance/licenses are unchanged.


## Wind mix trim and retired movement fixture - 2026-11-22

The owner requests less prominent wind: source volume changes from 0.75 to 0.4 (about -5.5 dB), retaining all four approved original synthesized files, envelopes and random scheduling. No new recording/model/assets introduced.

The owner requests removing the Movement Lab from the game. Unity AssetDatabase moved Assets/Game/Resources/MovementCourse.prefab to Assets/Game/Tests/Editor/Fixtures/MovementCourse.prefab, preserving its original GUID and source data. The prefab remains Editor-only for authoring/regression coverage and is no longer a registered/selectable player level. Existing asset provenance/licenses remain unchanged. Round settings reuse the existing procedural menu palette and controls; no new artwork/font/model.

## Launcher splash

On 2026-11-27, the launcher reused the original painted menu valley, Golden River
HUD paint and Mika's four selected gameplay run drawings (poses 4â7 with their
existing sole pivots). Source and generator records appear in the corresponding
art entries above. No new image model was used. The artwork remains under
ASSET-LICENSE.md. Human direction placed Mika on a brass-edged painted loading
track, kept the landscape clear and replaced technical status text with playful
cat lines. Georgia and Segoe UI were rasterized on the authoring PC. Font files
are not distributed. Run tools/prepare-launcher-splash.ps1 to reproduce the atlas.

The December 2 startup refinement uses the original 1536 by 1024 menu painting
in a separate embedded compressed pixel resource. It avoids enlarging the small
UI atlas as scenery. The title is centered and the running track sits near the
bottom edge. No new external artwork or generator was used.


## PR #89 review river replacement, sparse birds and sunlit-gate finish — 2026-12-08

In response to PR #89 review feedback (`Suzkapu`: earlier river loop sounded like rain with occasional thunder, water remained audible when climbing out of sight of the river, and occasional bird calls were suggested) and owner approval of a finish sound and sunlit-gate completion presentation:

- **River loop (`Assets/Game/Resources/GoldenRiverAudio/river-loop.wav`):** Replaces the earlier Thimras park river loop. Source: *Flowing River* by Ultra-Edward, https://freesound.org/people/Ultra-Edward/sounds/808370/, CC0 1.0 (https://creativecommons.org/publicdomain/zero/1.0/). Unmodified HQ preview retained with SHA-256 in `art/audio/pr89-review-auditions/README.md`. Adapted via FFmpeg and `tools/prepare-pr89-review-auditions.py` (110 Hz high-pass, -24 LUFS normalization, 0.6 s equal-power loop join). Human decisions: rejected brook/drip/lapping/muffled auditions and explicitly selected Calm C; river fades smoothly to silence (`0.0`) as Mika climbs out of sight of the valley water (`height >= 6.5`).
- **Sparse woodland birds (`Assets/Game/Resources/GoldenRiverAudio/bird-01.wav`–`bird-04.wav`):** Source: *WoodThrushinMorningShawneeForestMay272012.wav* by kvgarlic, https://freesound.org/people/kvgarlic/sounds/156826/, CC0 1.0. Unmodified HQ preview retained with SHA-256 in `art/audio/pr89-review-auditions/README.md`. Adapted via FFmpeg and `tools/prepare-pr89-review-auditions.py` into four connected 8.7–10.0 s multi-phrase song passages (950 Hz high-pass, 7.8 kHz low-pass, soft fade-in/out, -24 LUFS) after playtest feedback requested longer phrases instead of brief single chirps; plays with non-repeating 10–20 s quiet intervals and becomes slightly clearer as Mika climbs.
- **Finish sound (`Assets/Game/Resources/GoldenRiverAudio/finish.wav`):** Original 3.0 s warm D-major-add9 sunlit harmonic bloom synthesized in `tools/prepare-pr89-review-auditions.py` (no generative audio model or external sample; project license PolyForm Noncommercial 1.0.0). Owner explicitly selected option C over two CC0 harp/jingle auditions.
- **Sunlit-gate finish presentation:** Reuses the existing painted `finale-gate-v1` gateway and `GoldenRiver/checkpoint-material` spark shader for a 2.2 s warm brightness bloom and 20 rising golden light motes before revealing the completion menu (skippable via Enter/Space/Esc). No new external artwork, texture or image generator was used. Settings > Sound credits updated accordingly.

## Golden River background review concepts - 2026-12-06

Two original generated paintovers for issue #73 are stored in
docs/design/golden-river-backgrounds/examples/: a-wooded-ridges.png and
b-open-ruins.png. Generator: built-in OpenAI image generation tool; the exact
underlying model identifier was not exposed. Inputs are the owner's attached
gameplay screenshot and the project's existing finale-16-960.png capture.
No external stock images, characters, fonts or third-party references were
introduced. These project-owned generated derivatives follow ASSET-LICENSE.md;
existing input asset notices remain applicable.

Human direction preserves the painted gold/violet/teal world, replaces angular
ridge contours with irregular forested hills, and creates breathing room and
layered valley depth around later ruins. Exact prompts, input roles and review
limits are recorded in the examples README. These are unapproved background
direction concepts, outside Unity's Assets directory. Generated changes to the
cat or playable platforms are not accepted replacements or layout requirements.
No runtime assets have been changed; still-image review does not satisfy the
subsequent in-game motion, small-window, grayscale or performance review gates.

Owner review update (2026-12-06): both background concept directions and their
visual quality are approved. Preserve that quality without visible pixelation or
stretched artwork. Additional generated paintings are permitted where useful;
adjacent edges must match without sudden changes. This supersedes the pending
concept approval above. Actual Unity integration and in-motion acceptance remain
outstanding; no generated cat/platform changes are approved.

## Golden River ascent trial paintings - 2026-12-06

Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png and
distant-ridges-v1.png are original generated transparent paintings. Source:
built-in OpenAI image generation tool; exact model identifier not exposed.
Style input: the approved project concept a-wooded-ridges.png. No third-party
references introduced; ASSET-LICENSE.md applies to the extent applicable rights
exist. Human direction selects forested gold/teal/violet terrain, irregular
skyline contours, separate near/far depth planes and no gameplay objects.
Exact prompts are in docs/design/golden-river-backgrounds/ascent-generation.json.

These are Editor-only trial assets, not replacements in player packages. The
review uses native 100 texels per course unit, uniform aspect-preserving scale,
and two adjacent regions of each continuous source sharing the exact same UV
boundary. This proves an internal panel join; transitions from this bounded
trial to the existing whole-level artwork remain future work. New paintings
and their actual Unity appearance still require review.

## Golden River checkpoint connection - 2026-12-06

The owner approved the first actual Unity trial and requested expansion to the
second checkpoint. New original paintings wooded-valley-continuation-v1.png and
distant-ridges-continuation-v1.png use the corresponding first trial layers as
style and spatial references. Generator: built-in OpenAI image generation tool;
exact underlying model identifier not exposed. Exact prompts and human direction
are in docs/design/golden-river-backgrounds/continuation-generation.json.
No external references or new third-party licenses were introduced. These assets
follow ASSET-LICENSE.md to the extent applicable rights exist.

Human direction continues the existing landforms through a shared 384-pixel
context, retaining gold/teal/violet brushwork, native detail and transparent sky.
PhotoCraft CLI 0.24.1 (0cae04336, 2026-12-05) places each new 2172x724 painting at
(1788,0) alongside its original, at 100 percent scale, yielding 3960x724.
The hand-positioned overlap is joined using PhotoCraft's panorama Auto-Blend
with seamless tones and haloControl 1; the source layers, masks and result are
retained in sources/near-connection-v1.pcraft and far-connection-v1.pcraft.
A simple hard mask showed a color break and was superseded. No source stretching,
perspective warp, mirrored tiling or runtime crossfade is used. The reproducible
native composition command is tools/prepare-background-ascent-connection.ps1.

The connected exports and source paintings remain Editor-only review assets.
Their actual Unity connection and coverage are subject to review; this is not
whole-level acceptance or final release validation.

## Golden River Milestone 1 courtyard forest-plus-ruin sample - 2026-12-07

`Assets/Game/Editor/BackgroundCourtyardArt/courtyard-ruin-magenta-v1.png`
(`1376x768`), `courtyard-flank-left-v1.png`, and `courtyard-taper-right-v1.png`
are original generated paintings produced on 2026-12-06/07 using the built-in
Antigravity `image-generator` tool (exact underlying image model identifier not
exposed), anchored on the owner-approved project references
`examples/b-open-ruins.png`, `examples/a-wooded-ridges.png`, and
`BackgroundAscentArt/wooded-valley-v1.png`. No external third-party stock or
licensed references were introduced. Terms: `ASSET-LICENSE.md` to the extent
applicable rights exist.

Owner review identified white edge specks and inverted sharpness on earlier
white-background (`#FFFFFF`) iterations and established the production workflow:
single-attempt generation on flat chroma magenta (`#FF00FF`) extracted with
`tools/extract-chroma-alpha.ps1` (spill suppression and edge decontamination).
PhotoCraft CLI 0.24.1 (`tools/prepare-courtyard-sample.ps1`) composes the final
`courtyard-ruin-connected-v1.png` (`2220x768`, placed at `108 tx/u` ahead of
receding `wooded-valley-connected-v1.png` at `_Fog=0.34` and
`distant-ridges-connected-v1.png` at `_Fog=0.45`), preserving editable PhotoCraft
sources in `docs/design/golden-river-backgrounds/sources/`.

Accepted by the owner on 2026-12-07 as the Milestone 1 baseline before batched
Milestone 2 production. All artwork and `BackgroundCourtyardReview.cs` remain
Editor-only and outside player packages.

## Golden River Milestone 2 second-half backgrounds - 2026-12-07 / 2026-12-08

`Assets/Game/Editor/BackgroundFinaleArt/` contains Editor-only painted scenery
for the continuous Checkpoint 2 / Overlook through Sunlit Gateway / Exit route
(`x = 1198.3` to `2093.3+`):

- Original single-attempt generated paintings (produced on 2026-12-07 and
  2026-12-08 via the built-in Antigravity `image-generator` tool on flat chroma
  magenta `#FF00FF`; exact underlying model identifier not exposed; anchored on
  existing project style reference `BackgroundAscentArt/wooded-valley-v1.png`
  with no third-party stock or external licenses introduced; terms:
  `ASSET-LICENSE.md` where applicable rights exist):
  - `finale-roof-gardens-v2.png` (`1376x720`): sunlit stepped hanging stone
    terraces, timber pergolas, and mossy gazebo.
  - `finale-crown-keep-v2.png` (`1376x768`): asymmetric hilltop medieval castle
    keep tower, round bastion, and curtain wall.
  - `finale-watchtower-v1.png` (`1376x768`): lone weathered cliffside
    watchtower turret and broken stone stair.
  - `finale-exit-valley-v1.png` (`1376x768`): crisp wooded valley continuation
    matching `wooded-valley-v1.png`.
- Local alpha extraction and reproducible composition (no additional AI calls):
  - `tools/extract-chroma-alpha.ps1` (`-KeyMode magenta`) extracted clean
    halo-free alpha with spill suppression.
  - `tools/prepare-finale-landmarks.ps1` used PhotoCraft CLI 0.24.1
    (`edit.autoBlendLayers`, `seamlessTones: true`) to stitch continuous
    near-valley (`17,520x724`, 9 joins) and far-ridge (`13,470x724`, 5 joins)
    masters at 100% scale with skyline-tucked overlaps, sliced into zero-seam
    `3960px` tiles.
  - `tools/extend-finale-bottoms.ps1` extended `finale-near-valley-a..d-v1.png`
    (`3960x1284`) and `finale-far-ridges-a..c-v1.png` (`3960x1164`) downward
    for full-depth river-fall coverage.
  - `tools/build-deep-mountain-bases.ps1` extended all four mid-distance
    landmarks (`*-grounded.png`) downward by `+323..366 px` using PhotoCraft
    blended solid-core slopes from the same artwork so falls to river level
    (`camY = 1..2`) never reveal bottom edges or floating fades.
- Human creative decisions: rejected early arch-clone drafts and hazy valley
  mismatches; required four genuinely distinct architectural silhouettes,
  1:1-verified seamless transitions, world-grounded vertical parallax
  (`TravelY = 0.26/0.24/0.16`), and solid mountain bases down to the river.
  Accepted by the owner on 2026-12-08 after live Unity review and 1:1 seam
  inspection. All assets and `BackgroundFinaleReview.cs` remain Editor-only
  outside player packages until Milestone 4 integration.

## Golden River Milestone 3 intro, ascent, and seamless sky backgrounds - 2026-12-08

`Assets/Game/Editor/BackgroundIntroArt/` contains painted scenery for the first
half of Golden River (`x = -17` to Overlook / Checkpoint 2 `x = 1198.3`) and the
whole-level non-mirrored sunset sky:

- Original single-attempt generated paintings (produced on 2026-12-08 via the
  built-in Antigravity `image-generator` tool; exact underlying model identifier
  not exposed; anchored on existing project style references
  `BackgroundAscentArt/wooded-valley-v1.png` and `BackgroundStudy/painted-atlas.png`
  with no third-party stock or external licenses introduced; terms:
  `ASSET-LICENSE.md` where applicable rights exist):
  - `intro-watermill-v1.png` (`1376x768`, `#FF00FF` chroma): timber-framed
    riverside watermill with wooden waterwheel and conifers.
  - `intro-aqueduct-v1.png` (`1376x768`, `#FF00FF` chroma): three-arch ruined
    limestone aqueduct on a pine hill.
  - `intro-cat-king-castle-v1.png` (`1376x768`, `#FF00FF` chroma): mossy ruined
    watchtower with crowned Stone Cat King statue on a battlement pedestal.
  - `intro-willow-v1.png` (`1376x768`, `#FF00FF` chroma): gnarled weeping willow
    with mossy stone shrine arch at its roots.
  - `ascent-hillside-fortress-v1.png` (`1376x768`, `#FF00FF` chroma): five-arch
    hillside colonnade fortress with golden tree, bell tower, and stone steps.
  - `golden-river-sky-seamless-v1.png` (`1096x768`): warm golden-peach sunset
    sky and drifting clouds, wrapped seamlessly without horizontal mirroring via
    `tools/prepare-seamless-sky.ps1`.
- Local alpha extraction and reproducible composition (no additional AI calls):
  - `tools/extract-chroma-alpha.ps1` (`-KeyMode magenta`) extracted halo-free
    alpha with spill suppression for all five landmarks.
  - `tools/prepare-intro-panoramas.ps1` used PhotoCraft CLI 0.24.1
    (`edit.autoBlendLayers`, `seamlessTones: true`) to stitch continuous
    near-valley (`intro-near-valley-a..e-v1.png`, `3960x1284` each) and
    far-ridge (`intro-far-ridges-a..c-v1.png`, `3960x1164` each) tiles with
    downward river-fall extensions.
  - `tools/build-intro-mountain-bases.ps1` extended all five landmarks
    (`*-grounded.png`) downward using PhotoCraft blended solid-core forested
    slopes (with a wider `2256px` slope on the Hillside Fortress) so falls to
    river level never expose cut-off bottom edges.
- Human creative decisions: eliminate horizontal sky mirroring/Rorschach cloud
  symmetry, match the painterly gouache style directly at image generation,
  preserve the Stone Cat King and willow shrine story beats, and verify every
  tile join at 1:1 zoom before whole-level runtime integration.

## Golden River Milestone 4 unified whole-level runtime scenery - 2026-12-08

`Assets/Game/Resources/GoldenRiver/Scenery/` contains the unified runtime
background set wired into `Assets/Game/Scripts/SceneryRenderer.cs` for the full
Golden River course (`x = -17` through Sunlit Gateway / Exit `x = 2093.3+`):

- No new AI image generations were introduced in Milestone 4; all runtime
  textures are composed deterministically from the owner-reviewed Milestone 1–3
  sources via `tools/build-runtime-golden-river-scenery.ps1` and PhotoCraft CLI
  0.24.1:
  - `bg-sky-seamless-v1.png` (`1096x768`, `TextureWrapMode.Repeat`): non-mirrored
    sunset sky rendered through `LegendOfCat/BackgroundStudy` (`TRANSFORM_TEX`).
  - `bg-near-valley-00..08.png` (9 tiles, `3960x1284` each, `35,640 px` total)
    and `bg-far-ridges-00..05.png` (6 tiles, `3960x1164` each, `23,760 px`
    total): built via rolling-window single-master skyline-tucked PhotoCraft
    blending with zero skyline jumps (`<= 20 px` across all `59,400 px`,
    regression-tested in `SceneryRendererTests.cs`) and solid river-depth
    downward forest extensions.
  - 9 unique grounded landmarks (`bg-landmark-watermill-v1.png`,
    `bg-landmark-aqueduct-v1.png`, `bg-landmark-cat-king-v1.png`,
    `bg-landmark-willow-v1.png`, `bg-landmark-fortress-v1.png`,
    `bg-landmark-roof-gardens-v1.png`, `bg-landmark-courtyard-v1.png`,
    `bg-landmark-crown-keep-v1.png`, `bg-landmark-watchtower-v1.png`) with
    `_WillowMotion` canopy sway and world-grounded vertical parallax
    (`TravelY = 0.24..0.26`); `_MillMotion` is kept disabled on the
    3/4-perspective watermill so the painted wheel, spokes, and stone pier stay
    crisp without 2D rim smear.
- Packaging, compression, and cleanup:
  - All 25 runtime scenery textures use desktop `CompressedHQ` (BC7) at
    `maxTextureSize = 4096` and `mipmapEnabled = false` (`BuildScenery.cs`),
    with camera-windowed activation (`VisibilityMargin = 36` units) in
    `SceneryRenderer.ApplyView`.
  - Removed 10 superseded background PNGs (`near-extended-panorama-v1`,
    `far-extended-panorama-v1`, `valley-panorama-v3`, `far-valley-panorama-v4`,
    `landmark-waterwheel-hill-v2`, `landmark-viaduct-hill-v2`,
    `landmark-willow-hill-v2`, `landmark-hillside-fortress-v1`,
    `finale-hillside-v1`, `finale-watchtower-v1`) from
    `Assets/Game/Resources/GoldenRiver/` so player builds do not ship dead art.
  - `MovementLab` (`Assets/Game/Resources/BackgroundStudy/`) remains unchanged.

## Golden River grand ruins & highland biome progression - 2026-12-08

Added two monumental ascent ruins and a visible second-half highland/alpine
biome progression requested during owner review:

- Original single-attempt generated paintings (produced on 2026-12-08 via the
  built-in Antigravity `image-generator` tool on flat chroma magenta `#FF00FF`;
  exact underlying model identifier not exposed; anchored on existing project
  style references `BackgroundAscentArt/wooded-valley-v1.png` and
  `BackgroundAscentArt/distant-ridges-v1.png`; no third-party stock or external
  licenses introduced; terms: `ASSET-LICENSE.md` where applicable rights exist):
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-ruins-v1.png`
    (`1344x756`, grounded to `2224x1081` → `Scenery/bg-landmark-abbey-ruins-v1.png`):
    roofless Gothic abbey nave with broken rose-window gable, open lancet arches,
    and autumn birch trees on a broad wooded hill (`AnchorX = 575`, Lower Ascent).
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-cliff-citadel-v1.png`
    (`1344x756`, grounded to `2224x1081` → `Scenery/bg-landmark-cliff-citadel-v1.png`):
    multi-tiered cliffside sanctuary with slender spire, broken viaduct arches,
    and sunlit canyon waterfall (`AnchorX = 1140`, Upper Ascent root-island gorge).
  - `Assets/Game/Editor/BackgroundIntroArt/biome-autumn-crags-valley-v1.png`
    (`1344x756`): sunlit granite cliff bluffs, highland waterfalls, and warm
    golden-autumn canopies seamlessly blended into the second-half near-valley
    tiles (`bg-near-valley-04..08`).
  - `Assets/Game/Editor/BackgroundIntroArt/biome-high-peaks-ridges-v1.png`
    (`1344x756`): tall sunlit alpine mountain peaks with peach-gold alpenglow
    seamlessly blended into the second-half far-ridge tiles (`bg-far-ridges-02..05`).
- Local processing & runtime integration:
  - `tools/extract-chroma-alpha.ps1` (`-KeyMode magenta`) extracted halo-free
    alpha; `tools/build-intro-mountain-bases.ps1` grounded both ruins cleanly
    from `y = 0` down to river level with zero floating side edges;
    `tools/build-runtime-golden-river-scenery.ps1` rebuilt both single-master
    panoramas (`35,640 px` near valley, `23,760 px` far ridges) with zero
    skyline jumps (`<= 20 px` across all `59,400 px`).
  - `SceneryRenderer.cs` applies a continuous camera-X atmospheric warming curve
    (shared identically across adjacent panorama tiles for zero tint seams) from
    cool river-valley haze to warm golden sunset alpenglow toward the exit.

## Golden River sprawling multi-screen ruin complexes & wide rolling landmark flanks - 2026-12-09

Expanded both ascent ruins into multi-screen sprawling complexes that stay
alongside the player over extended runs (~285–325 world units each), and
extended all 11 route highlights with wide, gently descending forested foothill
flanks so no landmark terminates in a steep cut edge:

- Original single-attempt generated architectural wing paintings (produced on
  2026-12-08 via the built-in Antigravity `image-generator` tool on flat chroma
  magenta `#FF00FF`; exact underlying model identifier not exposed; anchored on
  the existing project paintings `ascent-abbey-ruins-v1.png` and
  `ascent-cliff-citadel-v1.png`; no third-party stock or external licenses
  introduced; terms: `ASSET-LICENSE.md` where applicable rights exist):
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-west-wing-v1.png`
    (`1344x756`): crenellated abbey gatehouse and gothic cloister arcade joining
    into the rose-window facade of the Great Sunken Abbey.
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-east-wing-v1.png`
    (`1344x756`): eastern ruined chapter house and terraced stone steps
    continuing from the main abbey nave.
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-citadel-west-viaduct-v1.png`
    (`1344x756`): five-arch canyon viaduct with central watchtower leading toward
    the cliffside waterfall sanctuary.
  - `Assets/Game/Editor/BackgroundIntroArt/ascent-citadel-east-walls-v1.png`
    (`1344x756`): sweeping eastern ramparts, double-tier bridge arches, stone
    staircases, and round bastion tower extending past the waterfall sanctuary.
- Local processing & runtime integration:
  - `tools/extract-chroma-alpha.ps1` (`-KeyMode magenta`) extracted clean alpha;
    `tools/build-opaque-tree-highlights.ps1` and `tools/build-all-highlights-final.ps1`
    rebuilt all **11 highlights** (9 single landmarks + both 3-screen complexes)
    at 100% opacity (`AlphaFloor = 0.40f`, zero semi-transparent ghosting) with
    100% uncut original silhouettes, sky-flood-stripped distant lavender ridges
    on Abbey outer corners, native 1:1 PhotoCraft `autoBlendLayers`
    (`seamlessTones`) painted tree/bush/rock outer flanks, and bottom-aligned
    `0.76x` Citadel West Viaduct joining directly into Citadel Center's ruined
    round tower with full architectural depth.
  - All 15 panorama tiles (`bg-near-valley-00..08.png` and
    `bg-far-ridges-00..05.png`) received gentle 3x3 skyline anti-aliasing paired
    with `alphaFloor = 0.10f` in `SceneryRenderer.cs` for smooth mountain ridge
    silhouettes against the sunset sky.
  - Both complexes split cleanly into edge-aligned runtime halves
    (`bg-landmark-abbey-west-v1.png` + `bg-landmark-abbey-east-v1.png`,
    `bg-landmark-citadel-west-v1.png` + `bg-landmark-citadel-east-v1.png`),
    replacing the superseded single-screen `bg-landmark-abbey-ruins-v1.png` and
    `bg-landmark-cliff-citadel-v1.png`, wired via `AlignEdge` in
    `SceneryRenderer.cs` and BC7 `CompressedHQ` (`maxTextureSize = 4096`) in
    `BuildScenery.cs`.
  - Final edge & chroma-fringe audit (2026-12-11): fixed remaining vertical/horizontal
    silhouette cuts on `crown-keep`, `abbey-west`, `willow`, `citadel-east`, and
    `aqueduct` plus pink-magenta alpha-edge fringes on `watchtower` and all other
    landmarks via `tools/build-all-highlights-final.ps1`. Pruned superseded
    Milestone 1–3 Editor review scripts (`Background*Review.cs`), intermediate
    `tools/` scripts, temporary review captures, and raw `Assets/Game/Editor/Background*Art/`
    source images from the repository before merge so only the final runtime scenery,
    code, tests, and provenance remain in Git.
