---
name: asset-provenance
description: Workflow for adding or changing an asset in LegendOfCat - artwork, sprites, models, sounds and interface graphics - so that its license, editable source, prompt, Unity metadata and ASSETS.md entry are complete when the pull request is reviewed. Use when generating, importing, processing, replacing or removing any asset.
---

# Asset provenance

The binding rules are in the sections "What to commit" and "Assets and
licensing" of [AGENTS.md](../../../AGENTS.md) and in the conventions of
[ASSETS.md](../../../ASSETS.md). This skill applies them to one asset at a
time. It covers new and changed assets; missing sources of existing assets
are out of scope.

## 1. Check the license before using a source

- Original and generated assets are offered under the project license (see
  ASSETS.md). Name the generator as the ASSETS.md conventions do, for example
  "OpenAI image generation" or "Antigravity image generation"; never invent a
  model identifier.
- Third-party sources need a license that allows public source
  redistribution, such as CC0 1.0 or CC BY 4.0. Record the source page, author,
  license and download or publication date.
- CC BY sources need attribution that ships with the player: add it to
  `Assets/StreamingAssets/THIRD-PARTY-NOTICES.txt` and, for sounds, to the
  sound credits in Settings.
- Never use unlicensed or unclear sources, or anything that resembles a
  protected character, brand, font or piece of music. Ask maintainers when in
  doubt.

## 2. Decide what to commit

| Kind of asset | Commit | Record |
|---|---|---|
| Generated, lightly processed (cropping, scaling, alpha cleanup) | Final asset only | Prompt, ASSETS.md entry with the processing steps |
| Composed or masked by hand | Final asset and one layered source file under `art/` | Prompt, ASSETS.md entry naming the source file |
| Produced or processed by script | Script under `tools/` and the final asset | ASSETS.md entry with the command that regenerates it |
| Model | Blender file under `art/blender/`, saved with compression enabled, and the exported asset | ASSETS.md entry |
| Third-party file | The file, converted if needed | Row in "Third-party sources", ASSETS.md entry, shipped attribution |

Never commit rejected variants, raw generator outputs, image series from
review rounds, intermediate states, videos or files that a committed script
regenerates. Attach review images and recordings to the pull request or issue
instead. A single file larger than 10 MB needs a justification in the pull
request description.

## 3. Record the prompt

For generated assets, record in `docs/design`, next to the design document of
the feature (for example `docs/design/rewards.md#curiosity-artwork` or a
`*-prompts.md` file in the feature folder):

- the tool and the date,
- the edit target or reference images, if any,
- the prompt verbatim,
- which candidate was chosen and why.

## 4. Add it to Unity

- Commit every new file under `Assets/` with its `.meta` file after the first
  Editor import.
- Move or rename assets only in the Unity Editor. Never delete or regenerate
  `.meta` files, and never create a second `.meta` file for an asset that
  another branch already added.
- Use Editor tooling for import settings, materials and prefabs instead of
  editing serialized files by hand.

## 5. Update ASSETS.md

ASSETS.md describes the current state, one entry per asset or asset group,
in the section of its area:

- **Files:** every shipped path, and the editable source if one exists.
- **Source:** generator or third-party source, date and processing steps.
- **License:** project license or the third-party license.
- **Human decisions:** what was chosen and why, with a link to the prompts.

When an asset changes, update its entry in place. When an asset is removed,
remove its entry, but keep the entries of shipped assets derived from it.
Review history belongs in `docs/design`, not in ASSETS.md.

## 6. Review in the game

An asset is accepted by maintainers in the running game, not by a passing
test or a single screenshot. Follow the readability requirements of the
[art direction](../../../docs/design/art-direction.md) and review it with the
[playtest-review skill](../playtest-review/SKILL.md): in motion, at small
window sizes and in grayscale. For Mika animation, follow the review gate of
2026-10-24 in the art direction and
[Mika animation](../../../docs/design/mika-animation/README.md) before
gameplay integration.

## Before finishing

- [ ] The license of every source allows public redistribution; CC BY
      attribution ships with the player.
- [ ] Every new file under `Assets/` has its `.meta` file.
- [ ] Every new or changed asset has a current ASSETS.md entry.
- [ ] Prompts are recorded for generated assets; editable sources or scripts
      are committed where the table above requires them.
- [ ] No rejected variants, raw outputs, recordings or regenerable files are
      committed.
- [ ] The pull request names the assets that still need maintainer review in
      the game.
