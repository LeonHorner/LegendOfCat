# Optional keepsakes

## Approved choice

For issue #15, maintainers selected optional keepsakes for exploration, without a
gameplay bonus, on 2026-10-24. Keepsakes give optional detours a visible reward
without changing Mika's movement, combat strength or access to the main route.
This choice does not approve coins, a shop, temporary powers or extra abilities.

Keep the approved [six-level adventure](six-level-adventure.md) and its
ability-independent detours. Missing a keepsake must never prevent an exit,
boss victory or campaign progression. No keepsake is consumed by gameplay.

Maintainers additionally selected permanent retention after level completion and a
collection menu showing collected keepsakes and previews of missing keepsakes.
New pickups are pending during the run; successfully completing the level adds
them to the saved collection. Previously saved keepsakes remain collected across
retries, full-run restarts and application restarts. Do not save new pickups
permanently at pickup time or erase saved collection entries on a later run.

On 2026-12-05 maintainers decided the checkpoint retry rule for pending pickups
(recorded in #15): a pending keepsake survives a checkpoint retry when it was
found before the active checkpoint was reached. A keepsake found after the
active checkpoint is discarded on retry, its object returns and it can be found
again. A full-run restart discards all pending pickups and restores their
objects; it never clears the saved collection.

The collection menu must distinguish saved collected entries from missing
entries, with a preview for each missing keepsake. Exact artwork and preview
presentation remain visual design work. Pending pickups must not be presented
as permanently unlocked before level completion.

## Proposed small demonstration

After the native issue dependencies are resolved, demonstrate a single optional
detour with one keepsake using the established movement and run lifecycle.
Do not populate all six levels. The exact object, artwork and placement remain
prototype choices to review in play; they are not approved production assets.

Use a distinct silhouette and restrained pickup feedback that remain readable
at small window sizes and in grayscale. Keep landing edges and hazard warnings
visible. Reaching the object must require only already taught movement, and the
detour must rejoin the main route safely.

Session rules for the demonstration:

- A keepsake can be collected only once during a run, and a saved keepsake is
  never awarded again.
- Checkpoint retry and full-run restart follow the decision above.
- Pause prevents collection; pickup feedback cannot delay movement or respawn.
  This remains a proposal to verify in play.

Permanent keepsakes are stored per level in the campaign progress file
(`campaign-progress.json`, #17) by stable lowercase identifier, not in a second
save. The format and its protection of existing and unknown data follow
[data migrations](../data-migrations.md); the store (#94) and the pending-pickup
logic `KeepsakeRun` (#95) document it there when they land. The playable feature must include the level-completion
save boundary and collection menu rather than claim completion with
session-only pickups.

## Current implementation

- `KeepsakeCatalog` lists every level's keepsakes (stable id, name, hint and
  course-local position). The level places a `KeepsakePickup` for each entry
  and the collection menu reads the same list; adding an entry needs no other
  code.
- Touching an available keepsake makes it pending (`KeepsakeRun`) and shows a
  short notice that it is kept once the level is finished. Pause and the
  finish presentation prevent collection.
- Checkpoint retry (R, falls, water recovery and the pause menu) and full-run
  restart (Backspace, Restart, Play again) follow the decided rules; the
  object returns when a pending find is discarded.
- A saved level completion adds pending finds to `campaign-progress.json` and
  the finish screen lists each new keepsake. A completion that cannot be saved
  awards nothing. Saved keepsakes show as a faint outline in the level and are
  never awarded again.
- Each keepsake shows its artwork from `Resources/Keepsakes/<id>.png` in the
  level (0.75 units square, a small find next to Mika) and on the collection
  page. A keepsake without artwork falls back to a generated placeholder
  diamond. `KeepsakeArtworkImport` imports new keepsake artwork as a single
  bilinear sprite without mipmaps.
- The main menu has a **Keepsakes** page with a count, the names and full-color
  artwork of collected keepsakes and gray silhouettes with hints for missing ones.

Placement until the river cave exists: the only keepsake (`river-shell`) sits
one deliberate jump above the broad bank where the Golden River climb begins.
Its final place is the river cave beneath Golden River; moving it there belongs
to the cave work.

## Keepsake artwork

Decision (2026-12-15): maintainers chose a river-polished snail shell as the
Golden River keepsake, replacing the unreleased placeholder id `river-feather`
with `river-shell`. Its cream and gold body, dark outline and light core stay
readable at about 32 pixels, in grayscale and against light and dark scenery.
Maintainers also kept the golden feather as an option for a keepsake in another
level; its artwork waits in `art/keepsakes/feather.png` until that level assigns
it an id and moves it to `Assets/Game/Resources/Keepsakes/`. A glowing cave
pebble (lost against dark scenery, veins vanish in grayscale) and a brass bell
were the other candidates and are not kept.

- **Tool:** Antigravity image generation (`image-generator` subagent of the
  Antigravity CLI, driven by `agy -p`), model identifier not exposed.
- **Date:** 2026-12-15.
- **Background:** the generator returned 1024 x 1024 RGBA PNGs with a real alpha
  channel; no chroma key was needed.
- **Processing:** cropped to the visible pixels and scaled with bicubic
  filtering into a 256 x 256 transparent canvas with a 10 percent margin. No
  repainting or color changes.
- **CLI notes:** `agy -p` exits when the agent ends its turn, so the prompt
  tells it to wait for the subagent and to run no shell commands; the reply is
  the saved file path.

Shared prompt opening for both objects:

> Hand-painted 2D platformer game item icon in the Golden River style: warm golden late-afternoon light from the upper left, palette of warm gold, deep teal and cool blue-violet, crisp painterly brushwork, never blurry. One single centered object filling about 70 percent of a square 1:1 canvas, with a clear bold silhouette, a darker painted outline all around the object and a bright light core or highlight so it stays readable at 32 pixels, in grayscale and against both light and dark scenery. Background: genuinely transparent, output a 32-bit RGBA PNG with a real alpha channel, fully transparent around the object with clean anti-aliased edges, no fake checkerboard, no white or colored backdrop, no halo. No cast shadow, no ground plane, no water, no rocks under it, no sparkles detached from the object, no text, no frame, no border, no watermark, no cat, no character.

Shell subject (`river-shell.png`):

> Subject: a small river-polished spiral snail shell found in a river cave, smooth worn cream and gold surface with soft blue-violet bands, a glossy pale highlight on its top curve.

Feather subject (`art/keepsakes/feather.png`):

> Subject: a single long golden feather with deep teal tips, its quill end wrapped once by a thin dark twisted root, drawn as one compact diagonal object.

## Completion evidence still required

- Review the placement, pickup feedback and collection page in play, at a
  small size and in grayscale; attach a screenshot or short recording to the PR.
- Move the keepsake into the river cave once the cave is on the branch.
- Developer-mode runs (#111) must not save keepsakes; this follows from the
  developer-mode completion rule once both features are on `main`.
- Complete exact-revision tests and Windows/Linux player and launcher builds
  through the repository's final merge validation workflow.

Issue #15 remains incomplete until its placement review and validation are done.
