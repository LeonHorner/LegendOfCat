# Separated background and foreground test — 2026-10-29

Maintainers rejected the connected world-space river experiment and explicitly
authorized testing independent distant scenery, gameplay cliffs and foreground
water. This is a prototype decision, not final artwork acceptance.

## Recessed valley

Saved as Assets/Game/Resources/BackgroundStudy/recessed-valley-v4.png.
Built-in OpenAI image generation with transparent output; exact model ID not
exposed. Output identifier: exec-ed48a19b-f145-4dd9-b986-7cf3a7746273.
Reference: the project's Golden River Ruins v2, style/palette/lighting only. License:
ASSET-LICENSE.md where rights exist. Original generated PNG pixels preserved.

Original 2D side-scrolling game DISTANT BACKGROUND layer on genuinely transparent sky, hand-painted storybook gouache inspired by the Golden River Ruins reference palette/style only. Panoramic wide 3:1 canvas, no characters or gameplay platforms. A recessed wooded canyon with atmospheric blue-sage forest, mossy ruined arches/towers set far back, small narrow waterfalls cascading between distant rock terraces and disappearing into pale mist inside the gorge. CRITICAL this is a distant landscape, NOT a continuous river extending toward the viewer. NO foreground water surface, NO close waves, NO beach horizon, NO close water stones, NO bottom edge water strip. Lower third is shadowed forested ravine and dry rock silhouettes, muted low contrast; the small waterfalls terminate in mist before reaching that lower third. Distant wooded banks do not meet or form playable platform edges. Warm restrained late afternoon edge light from upper left, cool lavender-blue atmospheric shadows. Complete natural tree crowns and ruin silhouettes with generous transparent sky headroom above every tree; no clipped tops or abruptly cut trunks. Quiet matching low forest/rock shapes at left/right edges for repeatable scenery. Bottom edge fully opaque land/forest to hide any lower image boundary. Broad soft brush shapes, no photoreal texture, no bright yellow neon, no outlines, no text. Composition must remain a visually separate distant valley behind independently authored gameplay cliffs and independent foreground water.

Output review: complete tree/ruin silhouettes, waterfalls recessed into mist,
opaque shadowed forest at the lower image edge, no foreground river plane.
Atmospheric grading is applied in the shader, not to source pixels. Repeated
ruins and mirrored side clusters remain prototype limitations.

## Independent foreground water

Reused source: Assets/Game/Resources/BackgroundStudy/foreground-river.png.
No new pixels or regeneration. Original generation/source/license records are in
ASSETS.md and depth-and-foliage-prompts.md. Its earlier rejection concerned the
attempt to connect it to another river painting. The new test explicitly removes
that connection. It contains only nearby waves and stones, with transparent upper
space. It is rendered with its own material, world-space tiling, alpha edge,
scale, saturation and atmospheric tint; it shares no source or UV registration
with the distant valley. Its natural wave silhouette replaces the old clipped
duplicate-water pass.
