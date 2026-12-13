# Golden River: Unified Background Style Sheet

Authoritative visual reference brief for all Golden River background and landmark artwork under issue #73 / PR #97. Anchored on the owner-approved references:

- **Concept A — Wooded ridges**: `examples/a-wooded-ridges.png`
- **Concept B — Open ruins**: `examples/b-open-ruins.png`
- **Accepted Unity ascent trial**: `ascent-review/after-1920.png`
- **Milestone 1 architecture standard**: Broken Courtyard sample (`courtyard-sample-review/`)

Reuse these rules in every generation and composition brief.

---

## 1. Depth & Value Hierarchy (Color and Grayscale)

Backgrounds must always read **quieter** than the playable plane in both full color and 640×360 grayscale.

| Plane | Z / Travel | Value & Contrast Role | Color & Atmospheric Character | Edge & Brushwork Character |
| --- | --- | --- | --- | --- |
| **Playable platforms & Mika** *(protected)* | `z = 0..2` / `1.00` | Highest contrast: bright sunlit golden grass crowns, dark solid shadowed rock fronts, crisp silhouettes | Warm golden-yellow grass, cool blue-violet stone shadows, deep teal hanging ivy, bright orange-cream Mika | Crisp, detailed, unbroken top contact edges |
| **Mid-distance scenic ruins & landmarks** | `z = 6..13` / `0.19–0.48` (finale `0.22`) | Medium-low contrast; softer darks and muted highlights so platforms pop effortlessly in front | Weathered lavender-violet stone blocks with warm peach-gold sunlit edges, muted olive/teal ivy, warm golden shrub crowns | Visible hand-painted brushwork at ~100 tx/u; no black ink outlines, no razor-sharp photographic stone noise |
| **Near wooded valley** | `z = 16` / `0.14` | Quieter mid-tone band; softer contrast than mid-distance ruins | Deep muted teal-green conifers, soft golden-ochre deciduous crowns, rounded lavender-grey granite outcrops, warm misty hollows | Painterly clusters of foliage with organic irregular tree silhouettes; clean alpha against sky |
| **Far wooded ridges** | `z = 24` / `0.08` | Lowest contrast land plane; compressed value range | Cool lavender-blue and dusty slate-violet distant ridges with subtle muted teal slopes and tiny warm distant treetop hints | Gentle layered ridge silhouettes with fine irregular treetop texture; no flat polygon lines and no blanket Gaussian blur |
| **Afternoon sky & clouds** | `z = 30` / `0.05` | High-key luminous backdrop framing dark/mid silhouettes | Warm peach-gold sunlit clouds drifting across soft periwinkle/lavender upper sky | Soft painterly clouds; open sky space above hills so scenes breathe |

---

## 2. Lighting, Palette, and Anatomy Vocabulary

- **Lighting direction**: consistent warm late-afternoon sun from the **upper-left / front-left**, casting soft warm golden-peach rims on upper-left rock faces, tree crowns, and broken arch tops, with cool blue-violet shadows on right/lower faces and inside arch soffits. Never flip lighting direction or shift time of day between adjacent panels.
- **Tree vocabulary**:
  - **Conifers**: layered tapering spruce/pine crowns in muted teal-slate green with warm sunlit olive-gold tips (never flat geometric triangles or neon pine green).
  - **Deciduous trees**: soft clumped autumn-gold / ochre-honey crowns echoing the warm grass palette without matching its peak saturation.
  - **Outcrops**: rounded, weathered blue-violet / warm-grey boulders nestled naturally inside the canopy (not jagged alpine spikes).
- **Architecture vocabulary** *(from `b-open-ruins.png`)*:
  - **Stonework**: weathered irregular coursed ashlar blocks in muted blue-violet / warm lavender-taupe, warm afternoon light grazing broken crenellations and arch extrados.
  - **Proportion & breathing room**: ruins occupy a calm, well-proportioned mid-distance scale—never giant screen-filling boulders whose individual bricks are larger than Mika.
  - **Openings**: ruined arches and broken window apertures have **genuinely transparent openings** showing the receding wooded valley and lavender ridges behind them.
  - **Supported bases**: every wall, pier, and tower rests solidly on a painted wooded hillside / rock foundation extending continuously to the bottom image border—never floating ruins or soft-feathered mist cutoffs.
  - **No false gameplay cues**: never paint horizontal grass-topped ledges, bright level walkways, or bridges that could be mistaken for standable platforms or jump targets.

---

## 3. Native Density, Alpha, and Seam Contract

- **Target density**: **~100 texels per course unit** (matching 1080p demand of `98.18 tx/u` at `orthographicSize = 5.5`). Never stretch a `1536 px` painting across `50–70` world units.
- **Import settings**: `Uncompressed` (for trial/review), `npotScale = None`, `mipmapEnabled = false`, `alphaIsTransparency = true`, `wrapMode = Clamp`, `filterMode = Bilinear`, `maxTextureSize = 4096`.
- **Alpha hygiene**:
  - Above skyline and inside open arches: clean `alpha = 0`, zero white/lavender halos, zero detached floating specks (`BackgroundStudy.shader` applies `smoothstep(_AlphaFloor, 0.95, a)`).
  - Solid ground and masonry foundations below the skyline: continuously opaque (`alpha >= 242`) down to the bottom edge so no sky or void leaks during camera drops.
- **Neighboring connections**:
  - Author adjacent panels using shared spatial context (~18% overlap) and editable layers/masks (`PhotoCraft` `.pcraft` or preserved layer sources).
  - Verify both **internal UV split equivalence** and **visual continuity in motion** (forward, reverse, climb, fall) at 1920×1080, 960×540, and 640×360 color + grayscale.

---

## 4. Production Workflow Rules (Quality & Speed)

Adopted on 2026-12-07 for Milestones 1–3 to preserve image-generation quota, eliminate white edge specks, and speed up full-level delivery:

- **Single-attempt generation**: always instruct `image-generator` explicitly to run **exactly 1 attempt (no automatic retries)** so the ~14-images/5h budget is spent on distinct motifs rather than discarded retries.
- **Bright magenta (`#FF00FF`) cutout key**: request flat pure `#FF00FF` background (instead of `#FFFFFF`) for every new transparent asset—magenta does not occur in the gold/teal/violet palette, avoiding white JPEG specks trapped in pine needles. Extract alpha through the single reusable script `tools/extract-chroma-alpha.ps1` (`-KeyMode magenta`).
- **Complete self-contained landmarks**: author each landmark from the start as one complete wide motif whose wooded hillside tapers naturally down on both sides (zero vertical side cutoffs), rather than stitching 4–5 separate fragments afterward.
- **Depth-ordered density & fog hierarchy**: keep mid-distance landmarks sharper than farther forest layers (e.g., ~`120–140 tx/u` with lighter fog `_Fog ≈ 0.08`) while pushing the receding wooded valley (`_Fog ≈ 0.34`, `_Sat ≈ 0.70`) and far ridges (`_Fog ≈ 0.45`, `_Sat ≈ 0.52`) clearly back in atmosphere. Avoid oversized blurry foreground trees on landmark layers.
- **Fast iteration loops**: inspect intermediate changes directly in the live open Unity Editor via Unity MCP (or 1–2 quick shots) instead of rendering the full 30-PNG 1920/960/640 color+grayscale suite on every tweak. Generate the complete evidence pack once per completed section, and batch independent Milestone 2/3 motifs for grouped Unity review after Milestone 1 acceptance.

---

## 5. Rejected Mismatches (Do Not Reproduce)

- Oversized low-resolution landmarks (`22–31 tx/u`) that blur or fill the entire viewport (`finale-hillside-v1`, `landmark-hillside-fortress-v1`, `finale-watchtower-v1`).
- Photographic high-frequency yellow-grass domes that clash with painterly foliage (`landmark-*-hill-v2`).
- Angular cutout ridgelines, flat horizontal mountain bands, or globally blurred panoramas (`near-extended-panorama-v1`, `far-extended-panorama-v1`).
- Floating ruin bases, alpha-feathered ground skirts, baked sky/clouds inside transparent layers, or mirrored/tiled recognizable landmarks.
- Unintentional edits to Mika, playable platforms, collision silhouettes, or foreground water.
