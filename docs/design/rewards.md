# Optional curiosities

Decision (2026-12-15): maintainers renamed keepsakes to **curiosities**
everywhere: player text ("Curiosity found", "New curiosity", the **Curiosities**
menu page), code, artwork paths and the save field `curiosities`. The name
rewards a curious cat for exploring. The feature had not been released, so no
save migration is needed. Earlier dated decisions below originally used the
term *keepsakes*.

Decision (2026-12-15): each saved curiosity records the date it was found and a
"New" marker that clears once the player opens the Curiosities page. A saved
curiosity is not collected again in later runs, and no fastest find time is
kept: a timed find would compete with the level's best time and turn an
optional, relaxed detour into pressure.

## Approved choice

For issue #15, maintainers selected optional curiosities for exploration, without a
gameplay bonus, on 2026-10-24. Curiosities give optional detours a visible reward
without changing Mika's movement, combat strength or access to the main route.
This choice does not approve coins, a shop, temporary powers or extra abilities.

Keep the approved [six-level adventure](six-level-adventure.md) and its
ability-independent detours. Missing a curiosity must never prevent an exit,
boss victory or campaign progression. No curiosity is consumed by gameplay.

Maintainers additionally selected permanent retention after level completion and a
collection menu showing collected curiosities and previews of missing curiosities.
New pickups are pending during the run; successfully completing the level adds
them to the saved collection. Previously saved curiosities remain collected across
retries, full-run restarts and application restarts. Do not save new pickups
permanently at pickup time or erase saved collection entries on a later run.

On 2026-12-05 maintainers decided the checkpoint retry rule for pending pickups
(recorded in #15): a pending curiosity survives a checkpoint retry when it was
found before the active checkpoint was reached. A curiosity found after the
active checkpoint is discarded on retry, its object returns and it can be found
again. A full-run restart discards all pending pickups and restores their
objects; it never clears the saved collection.

The collection menu must distinguish saved collected entries from missing
entries, with a preview for each missing curiosity. Exact artwork and preview
presentation remain visual design work. Pending pickups must not be presented
as permanently unlocked before level completion.

## Proposed small demonstration

After the native issue dependencies are resolved, demonstrate a single optional
detour with one curiosity using the established movement and run lifecycle.
Do not populate all six levels. The exact object, artwork and placement remain
prototype choices to review in play; they are not approved production assets.

Use a distinct silhouette and restrained pickup feedback that remain readable
at small window sizes and in grayscale. Keep landing edges and hazard warnings
visible. Reaching the object must require only already taught movement, and the
detour must rejoin the main route safely.

Session rules for the demonstration:

- A curiosity can be collected only once during a run, and a saved curiosity is
  never awarded again.
- Checkpoint retry and full-run restart follow the decision above.
- Pause prevents collection; pickup feedback cannot delay movement or respawn.
  This remains a proposal to verify in play.

Permanent curiosities are stored per level in the campaign progress file
(`campaign-progress.json`, #17) by stable lowercase identifier, not in a second
save. The format and its protection of existing and unknown data follow
[data migrations](../data-migrations.md); the store (#94) and the pending-pickup
logic `CuriosityRun` (#95) document it there when they land. The playable feature must include the level-completion
save boundary and collection menu rather than claim completion with
session-only pickups.

## Current implementation

- `CuriosityCatalog` lists every level's curiosities (stable id, name, hint and
  course-local position). The level places a `CuriosityPickup` for each entry
  and the collection menu reads the same list; adding an entry needs no other
  code.
- Touching an available curiosity makes it pending (`CuriosityRun`) and shows a
  short notice that it is kept once the level is finished. Pause and the
  finish presentation prevent collection.
- Checkpoint retry (R, falls, water recovery and the pause menu) and full-run
  restart (Backspace, Restart, Play again) follow the decided rules; the
  object returns when a pending find is discarded.
- A saved level completion adds pending finds to `campaign-progress.json` and
  the finish screen lists each new curiosity. A completion that cannot be saved
  awards nothing. Saved curiosities show as a faint outline in the level and are
  never awarded again.
- Each curiosity shows its artwork from `Resources/Curiosities/<id>.png` in the
  level (0.75 units square, a small find next to Mika) and on the collection
  page. A curiosity without artwork falls back to a generated placeholder
  diamond. `CuriosityArtworkImport` imports new curiosity artwork as a single
  bilinear sprite without mipmaps.
- The main menu has a **Curiosities** page with a count, the names and full-color
  artwork of collected curiosities and gray silhouettes with hints for missing ones.
  Each collected curiosity shows the local date it was found ("Found 15 Dec 2026").
  New finds carry a "New" marker on the page and on the menu button ("Curiosities
  1/1 - New") until the page has been opened once.

Placement decision (2026-12-18): the only curiosity (`river-shell`) rests in the
river cave beneath Golden River, on the old spillway wall at the far end of the
waterfall lake, below the jump from the last waterfall shelf to the spillway
path. Finding it takes a deliberate drop off the required route; two short steps
lead back up to the spillway path, so the detour costs a few seconds and no climb
back through the cleft. It lies on dry stone, outside the lake and the river's
water, and `CuriosityCatalog` places it in cave coordinates on the wall's top, so
it follows the cave layout. A maintainer asked for the move before the cave work
merges, with the waterfall lake or the first hall as candidate areas; the
spillway wall keeps the find beside the waterfall, matching its hint, without
putting it under water. The temporary spot above the broad bank where the climb
begins is retired.

## Curiosity artwork

Decision (2026-12-15): maintainers chose a river-polished snail shell as the
Golden River curiosity, replacing the unreleased placeholder id `river-feather`
with `river-shell`. Its cream and gold body, dark outline and light core stay
readable at about 32 pixels, in grayscale and against light and dark scenery.
Maintainers also kept the golden feather as an option for a curiosity in another
level; its artwork waits in `art/curiosities/feather.png` until that level assigns
it an id and moves it to `Assets/Game/Resources/Curiosities/`. A glowing cave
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

Feather subject (`art/curiosities/feather.png`):

> Subject: a single long golden feather with deep teal tips, its quill end wrapped once by a thin dark twisted root, drawn as one compact diagonal object.

Decision (2026-12-15): maintainers reviewed the river shell in play at its
temporary spot (1280 x 720 preview window) and accepted its artwork, size and
pickup, and the Curiosities page with its found date and "New" marker. Readability in grayscale and at about 32 pixels was checked on the
candidate sheet; PR #95 has screenshots of the level and the collection page.

Developer mode (#111): a run in developer mode never saves curiosities,
because its completion is not recorded at all. A developer jump treats pending
finds like a checkpoint retry to the target checkpoint: finds made at or after
it are offered again.

## Completion evidence still required

- Complete exact-revision tests and Windows/Linux player and launcher builds
  through the repository's final merge validation workflow.

The curiosity sits in the river cave (see the placement decision above); issue #15
is complete once the cave work passes that validation and merges.
