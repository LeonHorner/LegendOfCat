# Golden River Background Generation Prompts

Verbatim image-generation prompts for the 25 source paintings behind the runtime scenery textures in `Assets/Game/Resources/GoldenRiver/Scenery/`.

Target paths match the extracted source files as they appeared at commit `9ece491` before intermediate and source artwork was pruned ahead of merging PR #97. Superseded drafts are omitted. Reference paths under `docs/design/golden-river-backgrounds/examples/` and `Assets/Game/Editor/Background*Art/` also refer to repository paths at commit `9ece491`.

---

## Ascent Panoramas

### `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Built-in OpenAI image generation tool, model identifier not exposed
- **Reference images:** `docs/design/golden-river-backgrounds/examples/a-wooded-ridges.png`
- **Chroma key:** None (direct transparent PNG)

> Create an original production bitmap asset for Golden River, a charming hand-painted 2D platformer. Input image is ONLY a style and palette reference approved by the owner; do not reproduce the cat, platforms or sky. Deliver one very wide 3:1 transparent-background panorama, requested 3072 x 1024 pixels or higher native resolution, detailed brushwork with no blur. Subject: continuous middle-distance forested valley with irregular clusters of deep teal conifers and muted golden deciduous crowns, varied soft blue-violet rocky outcrops and a broad gently recessed valley in the center. Forested hills run continuously from the left border to the right border. Skyline at approximately 25 to 40 percent from top; irregular natural tree crowns and rolling wooded slopes, never straight polygon cuts. Below the skyline paint rich opaque wooded land ALL THE WAY to bottom and both side borders: a substantial connected landscape, no floating island. Genuinely transparent empty sky ABOVE the skyline, clean authored alpha without cloudy halo or detached specks. No clouds or baked sky. Lower contrast than playable stone, painterly atmospheric medium-distance quality matching reference but retain beautiful visible brushwork at full resolution. Golden late-afternoon light with cool violet shaded rocks and teal foliage. No buildings, bridges, arches, platforms, grass-topped horizontal landing shelves, river, characters, text, frame or watermark. One coherent continuous painting; no panels, no repetition, no mirrored motifs. Preserve left/right continuity internally across every column.

### `Assets/Game/Editor/BackgroundAscentArt/distant-ridges-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Built-in OpenAI image generation tool, model identifier not exposed
- **Reference images:** `docs/design/golden-river-backgrounds/examples/a-wooded-ridges.png`
- **Chroma key:** None (direct transparent PNG)

> Create an original production bitmap asset for Golden River, a charming hand-painted 2D platformer. Input is ONLY approved style/palette reference, never copy its cat/platforms/sky. One continuous very wide 3:1 panorama, requested 3072 x 1024 pixels or higher native resolution. Distant landscape layer: irregular softly painted blue-lavender forested hill ridges with several gently overlapping cool muted silhouettes, subtle irregular distant treetops and a low open saddle toward the middle-right. A quieter distant plane, less contrast and smaller detail than the middle-distance forest, but clean full-resolution painterly edges without global blur or pixelation. Skyline stays approximately 40 to 55 percent from top, varying naturally, no ruler-straight segments or polygon zigzags. Upper sky region genuinely transparent, no clouds, no haze rectangle, no copied sky, clean antialiased tree contour. Below skyline continuous opaque cool wooded land to entire bottom and both side borders, not a floating island. Match warm golden-afternoon Golden River palette with restrained lavender/cool-teal distance and subtle gold highlights. No imposing mountains, buildings, water, bridges, platforms, characters, text, border, disconnected marks or watermark. One coherent full-width painting, not a sheet of panels, never mirrored or repeating.

### `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-continuation-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Built-in OpenAI image generation tool, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** None (direct transparent PNG)

> Create the NEXT landscape immediately to the RIGHT of the attached transparent panorama for Golden River 2D game. This is a continuation asset, NOT a new version of the full reference. Same 3:1 aspect ratio, same native height and scale of brushwork. The LEFTMOST approximately 18 percent must reproduce the reference's RIGHTMOST approximately 18 percent as overlapping shared context: its rising irregular violet distant hill, dark teal conifers, golden crowns, broad violet rock cluster and lower forest, with matching vertical registration, tree size and exactly matching light/colors. After this shared left strip, continue into a gently descending wooded saddle and a distinct sheltered forested valley opening, then a low golden wooded ridge. Do not copy the full old landscape. No new major landmarks or buildings. Continuous opaque wooded ground reaches the bottom and side edges, transparent sky above natural irregular skyline; no baked sky, clouds, haze rectangle, floating island, straight polygon cut, disconnected pixels, characters, platforms, text or borders. Match beautiful approved hand-painted 2D Golden River style, gold/teal/blue-violet palette, soft atmospheric depth but crisp painted detail without blur. One full-width continuous painting. This must connect spatially with the old right edge, not reset the horizon or change lighting abruptly.

### `Assets/Game/Editor/BackgroundAscentArt/distant-ridges-continuation-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Built-in OpenAI image generation tool, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/distant-ridges-v1.png`
- **Chroma key:** None (direct transparent PNG)

> Create the NEXT distant landscape immediately to the RIGHT of the attached transparent Golden River panorama, NOT a remake of the full reference. Same 3:1 shape, same native height, painting scale, afternoon light, muted lavender/teal and gold palette. LEFTMOST approximately 18 percent repeats the reference's RIGHTMOST approximately 18 percent as overlap: the gently rising lavender wooded ridge at about 45 percent from top, muted teal conifers and small golden foliage, matching vertical heights and color exactly. Continue beyond that into a quiet, irregular low wooded saddle and several receding distant lavender ridges; let the terrain gradually open toward the right while keeping the bottom continuously opaque. Beautiful restrained hand-painted 2D game landscape, lower contrast than near forest, no global blur. Transparent sky above natural skyline with clean alpha. Never include sky, clouds, white fringe, haze rectangle, floating ground, new buildings, cliffs, platforms, characters, labels or borders. No ruler-straight skyline. Shared left edge should continue existing landforms, never jump in horizon, scale, hue or brightness.

---

## Milestone 1: Broken Courtyard

### `Assets/Game/Editor/BackgroundCourtyardArt/courtyard-ruin-magenta-v1.png`

- **Generation date:** 2026-12-07
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `docs/design/golden-river-backgrounds/examples/b-open-ruins.png`, `docs/design/golden-river-backgrounds/examples/a-wooded-ridges.png`, `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> A wide panoramic hand-painted 2D side-scrolling game mid-distance background landmark asset: a complete, self-contained Broken Courtyard Ruin resting on a Naturally Tapering Wooded Hillside, isolated on a 100% solid flat pure bright chroma-key magenta (#FF00FF) background. Match the exact stonework architecture, proportions, and weathered palette of the mid-distance ruins in the first reference image (b-open-ruins.png), the warm golden afternoon light and blue-violet stone hues of the second reference image (a-wooded-ridges.png), and the crisp, tight painterly brushwork and fine mid-distance tree scale of the third reference image (wooded-valley-v1.png). In the center (occupying roughly the middle 50% of the width), paint a quiet, finely detailed ruined stone courtyard: a broad, graceful open broken stone archway in the middle, flanked on the right by a crumbling asymmetric low watch-buttress tower with a clean open arched window, and flanked on the left by a stepped broken stone courtyard wall featuring a smaller open archway. The stonework consists of crisp, finely detailed weathered blue-violet and muted lavender-taupe irregular coursed ashlar blocks, with warm golden-peach late-afternoon sunlight grazing upper-left stone edges, draped with crisp deep-teal ivy vines and small warm golden moss and shrubs. Keep values calm and mid-distance, yet razor-crisp and finely painted (never blurry, soft, or muddy). The ruins sit solidly atop rounded blue-violet rocky outcrops and dense, tightly painted clusters of muted teal-green conifers and warm golden-ochre deciduous trees at a uniform, small mid-distance scale (strictly no oversized or close-up foreground trees). Both the left wooded hillside slope and the right wooded hillside slope taper gently and organically all the way down to the bottom edge well BEFORE reaching the left and right edges of the image, leaving clean margins so the entire left vertical edge and entire right vertical edge are 100% flat pure chroma magenta (#FF00FF) from top to bottom, while the central wooded hillside base under the ruins remains continuously solid and opaque along the bottom edge (never a floating island). CRITICAL CHROMA-KEY ISOLATION: The entire sky above the ruins and tapering slopes, both outer side margins, AND the entire open interior seen through the central archway, the smaller left archway, and the right tower window MUST all be 100% uniform, flat, pure bright chroma magenta (#FF00FF) with zero clouds, zero sky gradients, zero distant hills or trees behind the arches, and zero pink or magenta spill, glow, or bounce light on the stones or foliage; keep clean, crisp silhouette edges directly against #FF00FF. Strictly NO cat, NO floating foreground platforms, NO flat horizontal walkable grass ledges, NO close-up cliffs or giant foreground trees, NO text, NO frame, NO watermark.

### `Assets/Game/Editor/BackgroundCourtyardArt/courtyard-flank-left-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** Earlier working draft of the Broken Courtyard ruin (superseded, not committed), `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FFFFFF` (white)

> 2D hand-painted game background illustration in 16:9 aspect ratio, continuing the wooded hillside IMMEDIATELY TO THE LEFT of the first reference image (courtyard_ruin_v3_raw_1796591695385.jpg), matching its exact painterly brushwork, color palette, tree scale, and warm late-afternoon lighting from the upper-left, as well as the forest foliage and rock rendering style of the second reference image (wooded-valley-v1.png).
>
> CRITICAL SPATIAL CONTINUATION ON THE RIGHTMOST 25%:
> - The rightmost 25% of this painting must align seamlessly in vertical height, scale, and terrain with the leftmost 25% of the courtyard reference image: place the same tall dark teal conifer silhouettes on the upper ridge (peaking around 22% to 28% from the top edge), the warm golden-ochre deciduous tree crown tucked right behind the rounded blue-violet rock outcrop (around 30% to 50% from the top), the layered misty teal pine forest sloping down the hillside, and the warm golden-ochre deciduous crowns with a prominent dark teal foreground conifer spire in the lower 30% of the frame.
> - Do NOT include any stone ruins, brick walls, arches, towers, or masonry anywhere in the image—replace the area where the stepped ruin wall starts in the reference with continuous natural forest canopy and hillside so the pieces can be cleanly panorama-blended.
>
> LEFTWARD WOODED SLOPE ACROSS THE REMAINING 75%:
> - Extending leftward from that right-side ridge and rock outcrop, paint a natural wooded hillside of irregular muted teal-green conifers, warm golden-ochre deciduous tree crowns, and one low rounded blue-violet boulder outcrop with warm golden top-left highlights and cool lavender-blue shadows, matching the exact rock and tree scale of the reference images.
> - The hillside ridge and treetops gently descend downward toward the bottom-left corner so that across the leftmost 10% to 15% of the frame, the treetops and foliage taper down low and cleanly toward the lower-left edge rather than forming an abrupt tall vertical wall of trees cut off at the left border.
> - Keep the wooded terrain, tree trunks, and undergrowth continuously solid and opaque along the entire bottom edge from the far left to the far right (no floating island, no white gaps at the bottom).
>
> BACKGROUND ISOLATION AND CONSTRAINTS:
> - Everything above the hillside and tree crowns must be 100% uniform, flat, pure white (#FFFFFF) empty sky—NO sky gradient, NO clouds, NO distant blue mountain ranges, NO misty atmosphere fading into white. Clean, crisp hand-painted foliage silhouettes directly against pure solid white.
> - Strictly NO buildings, NO ruins, NO stone arches, NO walls, NO platforms, NO cat, NO characters, NO text, NO borders.

### `Assets/Game/Editor/BackgroundCourtyardArt/courtyard-taper-right-v1.png`

- **Generation date:** 2026-12-06
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** Cropped right-edge strip of the Milestone 1 courtyard panorama (working intermediate, not committed)
- **Chroma key:** `#FFFFFF` (white)

> Hand-painted 2D platformer game background illustration matching the exact painterly brushwork, color palette, and warm late-afternoon lighting from the upper-left of the reference image. The composition depicts the short, natural descending RIGHT-END tail of the wooded hillside sloping smoothly and continuously downward from left to bottom-right against a 100% pure flat solid white (#FFFFFF) background. On the leftmost 30% of the image, the wooded hillside ridge begins at roughly 45% to 55% down from the top edge, matching the gently sloping muted teal-green pine and spruce treetop ridge, rounded blue-violet rock outcrop with warm golden rim highlights, and golden-ochre deciduous foliage from the middle of the reference image. Moving rightward across the remaining 70% of the canvas, the entire wooded hillside slopes continuously and organically downward at a steady natural angle without ever rising back up—no tall rising bushes or trees on the right. The mid-slope features layered muted teal conifers, soft atmospheric blue-green shadows, a small rounded lavender-grey rock outcrop, and clusters of warm golden-ochre and olive bushes bathed in upper-left sunlight. On the rightmost 20%, the hillside tapers gracefully lower and lower into small descending golden-ochre bushes, low scrub, and low conifer tips that meet the bottom edge of the image around 85% to 90% of the way across, leaving the final rightmost 10% to 15% and the ENTIRE right vertical border 100% pure solid white (#FFFFFF) from top to bottom. Along the bottom edge underneath the hillside from the bottom-left corner all the way to where the slope meets the bottom border near the bottom-right, the foliage, earth, and shaded forest floor remain continuously solid and opaque. Strictly 100% uniform flat pure solid white (#FFFFFF) everywhere above the sloping tree silhouettes and all along the right edge—no sky gradient, no clouds, no distant mountains, no mist fading into white at the top, crisp painterly foliage edges against pure white, no borders, no text.

---

## Milestone 2: Finale and Exit Valley

### `Assets/Game/Editor/BackgroundFinaleArt/finale-roof-gardens-v2.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache game background illustration matching ONLY the brushwork texture, warm golden-hour color palette, lavender-grey weathered stone tones, and deep spruce-green and ochre-gold foliage style of the reference image — DO NOT copy the reference image's layout, valley shape, or white background.
>
> Subject: A wide, low, self-contained wooded hillside featuring a sunlit stepped hanging roof garden landmark (NO giant archway, NO castle keep, NO triumphal arch):
> - Built into the center of a lush, rounded hillside are 3 to 4 broad, horizontal terraced stone retaining walls and stepped limestone planters overflowing with golden wildflowers, trailing emerald ivy, cascading flowering vines, and ornamental bushes.
> - Delicate low stone balustrades and warm weathered timber-and-stone garden pergolas and trellises with slender posts run horizontally along the terraces, draped in climbing greenery and blossoms.
> - A tiny, charming mossy stone garden gazebo / pavilion roof peeks gently from one of the upper-middle terraces among the trees.
> - Surrounding and framing the terraces are layered spruce trees, sunlit golden-ochre deciduous trees, rounded mossy boulders, and leafy shrubs that taper organically downward toward the bottom-left and bottom-right.
> - Warm golden-hour sunlight shines from the upper-right, illuminating the tops of the warm limestone steps, timber beams, and golden-ochre foliage, balanced by soft lavender-slate shadows.
>
> Composition & Framing (CRITICAL):
> - Self-contained hill silhouette centered horizontally in the lower two-thirds of the 16:9 frame.
> - The left and right slopes taper naturally down toward the bottom edge, leaving at least 10% empty solid chroma magenta margin along both the left border and right border, and leaving the entire top 35% of the frame completely empty chroma magenta sky. The hill and trees must NOT touch the left edge, right edge, or top edge.
> - Along the bottom center edge, the hillside and foliage form a solid, grounded, opaque base (not a floating island).
>
> Background (CRITICAL FOR CHROMA KEYING):
> - The entire sky and all empty space above and around the hillside must be 100% flat, uniform, unshaded bright chroma key magenta (#FF00FF), with a clean, crisp silhouette edge against the foliage and stone.
> - Absolutely NO distant background mountains, NO sky gradient, NO clouds, NO sun, NO pink atmospheric glow or halo, NO vignette, NO drop shadow, NO text, NO characters, and NO animals.

### `Assets/Game/Editor/BackgroundFinaleArt/finale-crown-keep-v2.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache illustration for a side-scrolling video game background asset, matching ONLY the painterly gouache brushwork, golden-hour lighting, lavender-grey weathered stone, deep spruce green conifers, and warm sunlit ochre-gold autumn foliage palette of the reference image (do NOT copy the reference image's horizontal valley layout or wide mountain range).
>
> SUBJECT: A dramatic, self-contained asymmetric hilltop medieval castle keep and citadel crowning a single steep rocky-pine peak, centered in the frame against a flat solid chroma magenta background:
> - Offset slightly left-of-center stands one tall, imposing main square stone keep tower with sturdy buttressed fortress walls, narrow vertical arrow-slit windows, crenellated stone battlements, and a partially weathered and collapsed gabled/turreted stone crown. Solid fortress masonry throughout — NO open central courtyard archway.
> - Stepping down to the right from the main keep is a lower secondary round bastion tower and a stepped defensive stone curtain wall with a fortified parapet, weathered timber hoardings, and clinging ivy-draped masonry.
> - Below the citadel walls, steep rugged crags of lavender-grey stone, dark deep-green spruce conifers, and sunlit golden-ochre autumn bushes cling to the rocky cliffside and hill slopes.
> - Warm golden-hour sunlight hits from the upper-right, creating crisp warm highlights along upper stone edges, timber, and golden foliage, balanced by cool lavender-blue shadows in the stone crevices and shaded faces.
>
> COMPOSITION & FRAMING:
> - Isolated single mountain-top citadel landmark, completely self-contained within the frame.
> - The steep rocky hill and pine-covered base sit firmly grounded along the bottom edge of the frame (solid opaque rocky and forested base touching the bottom edge, NOT a floating island), tapering organically downward and outward while leaving at least 10% empty flat magenta margin along the entire left edge, at least 10% empty flat magenta margin along the entire right edge, and at least 25% empty flat magenta sky across the top of the frame. No rocks, trees, or castle parts touch the left or right borders.
>
> CRITICAL CHROMA-KEY BACKGROUND:
> - Every bit of empty sky and space surrounding and above the citadel and rocky hill MUST be 100% flat, uniform, solid bright chroma magenta (#FF00FF), with sharp clean painted silhouettes against the magenta.
> - NO sky gradient, NO clouds, NO sun, NO atmospheric glow or haze, NO distant background mountains behind the hill, NO vignette, NO drop shadows, NO text, NO characters, NO animals.

### `Assets/Game/Editor/BackgroundFinaleArt/finale-watchtower-v1.png`

- **Generation date:** 2026-12-07
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `docs/design/golden-river-backgrounds/examples/b-open-ruins.png`, `Assets/Game/Resources/GoldenRiver/finale-watchtower-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D fantasy platformer game background landmark asset isolated on a 100% solid uniform pure bright magenta (#FF00FF) chroma-key background. Match the painterly brushwork, airy mid-distance landmark scale, and color harmony of the first reference image, combined with the asymmetric collapsed stone watchtower character of the second reference image (at mid-distance hill scale, NOT a close-up). In the CENTER 65% of the 16:9 frame sits a self-contained rocky wooded hill crowned by a single asymmetric tall broken stone watchtower rising on the right-center, with one tall open arched window aperture passing cleanly through the tower and a crumbling low stone ruin wall spur stepping down to the left along the hilltop (NO twin towers, NO symmetrical courtyard arch). Crisp weathered blue-violet coursed ashlar stonework and rocky outcrop facets are warmly lit by golden-peach late-afternoon sunlight coming from the upper-left, draped with deep-teal hanging ivy, mossy tufts, and warm golden-yellow and olive-teal mid-distance trees and shrubs along the slopes. Both the left wooded slope and the right wooded slope taper cleanly down and meet the bottom edge well inside the frame, leaving wide, generous, completely flat pure bright magenta (#FF00FF) margins along the entire left vertical edge and entire right vertical edge from top to bottom, and plenty of magenta space above the tower. The bottom center is a continuous solid opaque wooded hill base resting cleanly along the bottom edge (never floating). Every open arch, broken window, and gap through the stonework and tree branches shows exact flat pure bright magenta (#FF00FF). Strictly NO sky, NO clouds, NO distant mountain layers behind the hill, NO magenta color cast or halo on stone or leaves, NO oversized blurry foreground pines, NO foreground cliffs, NO floating platforms or ledges, NO cat, NO text, NO borders.

### `Assets/Game/Editor/BackgroundFinaleArt/finale-exit-valley-v1.png`

- **Generation date:** 2026-12-07
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `docs/design/golden-river-backgrounds/examples/a-wooded-ridges.png`, `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D fantasy game background layer matching the exact painterly brushwork, serene woodland palette, and crisp layered silhouette style of the reference images, depicting a calm, open, sunlit late-afternoon low wooded valley ridge. Keep the horizon skyline fairly low and open, sitting roughly 50% to 65% down from the top edge of the 16:9 frame, with gently rolling low distant blue-violet wooded hills softly dipping across the center and rolling gently toward the left and right edges. Across the mid-ground and lower slopes, paint lush clusters of muted teal-green conifers interspersed with warm sunlit golden-ochre and amber deciduous tree canopies, gentle soft misty valley pockets between the ridges, and a couple of small rounded blue-violet rocky outcrops catching warm late-afternoon golden highlights on their upper faces. Keep all trees at a harmonious valley/mid-ground scale without any oversized close-up foreground trees. Paint rich, dense, fully opaque woodland foliage and slopes continuously all the way down to the very bottom edge and all the way to the left and right edges. CRITICAL CHROMA KEY REQUIREMENT: The entire sky area above the treetop and distant ridge skyline must be 100% uniform, flat, solid pure bright magenta (#FF00FF) — zero sky gradients, zero clouds, zero sun, zero mist or haze bleeding upward into the magenta, with crisp, clean painterly tree and ridge silhouettes directly against solid #FF00FF. Strictly no buildings, no ruins, no towers, no gateways, no cat, no floating stone platforms, no oversized foreground trees, no text, and no borders.

---

## Milestone 3: Intro Landmarks, Hillside Fortress, and Sky

### `Assets/Game/Editor/BackgroundIntroArt/intro-watermill-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> A hand-painted 2D gouache game background landmark in the exact painterly style, brushwork, and golden-hour palette of the reference image (wooded-valley-v1.png), isolated on a 100% flat solid bright chroma magenta (#FF00FF) background. SUBJECT: A charming, weathered medieval stone watermill cottage nestled atop a lush, rounded wooded hillside. The watermill features weathered lavender-grey masonry stone walls with creeping olive-green ivy, rustic dark timber framing, small cozy recessed windows, and a warm mossy terracotta-tiled and timber gable roof. Attached prominently to the left-center side of the cottage is a large circular rustic wooden waterwheel, with the wheel's center positioned roughly 43% from the left edge and 43% from the top edge of the frame; a small weathered lavender-grey stone axle pier supports the lower-left of the wheel hub so the wooden rim, spokes, and paddles read clearly in crisp 2D silhouette. LIGHTING & STYLE: Warm golden-hour sunlight from the upper-right, casting rich warm ochre-gold highlights on the right sides of the roof, stonework, boulders, and tree foliage, balanced with deep spruce-green and cool slate-blue shadows. Soft, clean hand-painted gouache brushwork throughout, matching the spruce conifers, sunlit golden-ochre deciduous bushes and trees, mossy lavender-grey boulders, and smooth painterly grassy clearings of the reference image—strictly NO photorealistic noisy grass stubble or photographic textures. COMPOSITION & FRAMING: A self-contained, isolated hillside island silhouette. The lush wooded hillside is solid and opaque across the bottom center edge, tapering organically downward toward both the bottom-left and bottom-right corners with rounded slopes, boulders, conifers, and golden bushes, leaving at least 8% empty flat chroma magenta margin along the entire left edge, the entire right edge, and the top 30% of the frame so no trees, rocks, or structures touch the left, right, or top borders. BACKGROUND: The entire empty area and sky around and above the watermill and hillside MUST be a 100% flat, uniform, solid bright chroma magenta (#FF00FF) color with crisp, clean painted edges—NO sky gradient, NO clouds, NO sun, NO distant hills or mountains behind it, NO watermist haze, NO text, NO characters, and NO animals.

### `Assets/Game/Editor/BackgroundIntroArt/intro-aqueduct-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache game background landmark illustration matching the exact brushwork, soft painterly foliage clusters, warm golden-hour sunlight from the upper-right, deep spruce-green conifers, sunlit ochre-gold trees, and weathered lavender-grey stone palette of the reference image (zero photorealism, no noisy grass stubble). Subject: A graceful, ancient weathered three-arch Roman/medieval stone aqueduct ruin crowning a self-contained rolling wooded hillside. The aqueduct has one tall central stone arch flanked symmetrically by two slightly lower side arches, sturdy weathered masonry piers painted with soft gouache lavender-grey stone blocks and warm golden sunlit edges, and a partially broken, crumbling upper stone channel draped with hanging emerald ivy and small golden-ochre bushes. CRITICAL OPEN ARCHES: All three stone arches are completely hollow and open—the entire interior space inside all three arches, right down to the low grassy/bushy hill crest at the base of the arches, is filled 100% with flat, solid, uniform chroma-key magenta (#FF00FF) with no distant mountains, no mist, and no trees visible through the arches. Supporting hillside: Below and flanking the aqueduct piers is a lush wooded hill of spruce conifers, sunlit ochre-gold deciduous trees, mossy shrubs, and rounded lavender-grey boulders painted in the exact gouache style of the reference image. CRITICAL FRAMING & CHROMA BACKGROUND: The wooded hill tapers organically down toward the bottom-left and bottom-right so that nothing touches the left or right borders, leaving at least 8% solid flat magenta margin along the left edge, right edge, and top 30% of the frame, while maintaining a solid opaque forested hill base along the bottom center edge. The entire sky and all three open arch interiors are 100% flat, uniform, solid bright chroma magenta (#FF00FF)—no sky gradient, no clouds, no distant hills, no text, no characters, and no animals.

### `Assets/Game/Editor/BackgroundIntroArt/intro-cat-king-castle-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache landscape asset in the exact brushwork, lighting, and color palette of the reference image: warm golden-hour sunlight coming from the upper-right, deep spruce-green conifers, sunlit ochre-gold deciduous trees, and weathered lavender-grey stone with cool slate-blue shadows and warm golden sunlit edges. Centered in the lower two-thirds of a 16:9 frame is a self-contained ruined castle landmark nestled atop a wooded hilltop: on the left-center rises a weathered mossy rectangular ruined stone castle tower with crumbling crenellations, narrow arched windows, and trailing emerald ivy; extending to the right is a stepped stone castle battlement wall leading to a lower right-hand battlement turret. Standing proudly atop that right-hand lower battlement turret is a noble carved weathered lavender-grey stone statue of a sitting cat wearing a small carved stone crown, sitting upright in clean profile facing right and gazing serenely out across the valley, catching warm golden-hour sunlight along its face, crown, chest, and back. Surrounding the base of the ruined castle and tapering naturally down toward the bottom-left and bottom-right corners is a dense wooded hillside of dark spruce conifers, sunlit golden-ochre deciduous trees, and weathered mossy lavender-grey rock outcrops, forming a solid opaque wooded hillside along the bottom center edge while tapering down cleanly so nothing touches the left border, right border, or top 25% of the image. The entire background sky around the castle, Stone Cat King statue, and hillside is 100% flat, uniform, solid bright chroma-key magenta (#FF00FF) with crisp, clean gouache edges against the magenta—absolutely no sky gradients, no clouds, no distant mountains, no mist, no text, and no live animals (only the carved stone cat statue).

### `Assets/Game/Editor/BackgroundIntroArt/intro-willow-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D storybook gouache game asset illustration matching the exact painterly brushwork, color palette, and warm golden-hour upper-right sunlight of the reference image. A centered, self-contained wooded hillside mound crowned by a majestic gnarled ancient weeping willow tree, isolated cleanly against a 100% flat, uniform, solid bright chroma-key magenta (#FF00FF) background. Composition: the entire top 22% of the frame and at least an 8% margin along both the left edge and right edge are completely empty flat solid magenta (#FF00FF), with nothing touching the left, right, or top borders. Centered horizontally at 50% width sits the gnarled weathered willow trunk, with a wide graceful cascading canopy spanning roughly 25% to 75% horizontally and 22% to 55% vertically from the top, painted with luminous drooping curtains of golden-sage and deep-teal willow foliage catching warm golden late-afternoon sunlight on the upper-right surfaces and deep teal-green shadows underneath. Tucked quietly beside the willow's gnarled roots is a tiny, charming, mossy weathered lavender-grey stone shrine arch. Beneath the willow, a lush hand-painted wooded hillside tapers smoothly downward toward the bottom-left and bottom-right corners while remaining solid and opaque across the bottom center edge; the hillside is composed of dark spruce pine trees, golden-ochre bushes, mossy weathered lavender-grey boulders with warm sunlit faces, and soft painterly woodland ferns matching the exact clean gouache cluster brushwork of the reference (no photorealistic noisy grass stubble, no tiny sharp grain). Crisp clean cutout silhouette edges with no atmospheric haze, no magenta tinting or soft glow in the foliage, no sky gradient, no clouds, no distant hills, no mist, no text, no characters, and no animals—strictly flat unshaded #FF00FF magenta behind the entire silhouette.

### `Assets/Game/Editor/BackgroundIntroArt/ascent-hillside-fortress-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache game background landmark matching the exact painterly brushwork, warm golden-hour upper-right sunlight, deep spruce-green conifers, sunlit ochre-gold deciduous trees, and weathered lavender-grey rounded granite outcrops of the reference image. Subject: a sprawling, wide horizontal ruined stone colonnade fortress crowning a broad wooded rocky hillside ridge, isolated as a self-contained foreground/midground island silhouette against a 100% flat, uniform, solid bright chroma magenta (#FF00FF) background. Architecture: on the left, a broken stone watch-wing with a sunlit golden-ochre autumn tree growing atop its crumbling parapet; stretching across the center, a long weathered stone arched gallery / arcade of 5 slender open Romanesque stone arches; on the right, a taller ruined stone bell-tower with open arched belfry windows and a stepped stone terrace balustrade descending to the right. CRITICAL OPEN ARCHES: every single open arch of the central gallery arcade and the bell-tower windows is completely open straight through, showing ONLY 100% flat solid chroma magenta (#FF00FF) inside the archways with no back walls, no haze, and no distant mountains behind them. Warm golden-hour sunlight from the upper-right highlights the right-facing edges of the weathered lavender-grey stone masonry, crumbling cornices, and cascading emerald-green ivy draping over the stone walls, while cool dusty slate-lavender shadows fill the left-facing planes. The fortress sits solidly atop a lush, densely painted hillside of dark spruce conifers, warm ochre-gold autumn trees, and rounded golden-lit granite boulders matching the reference image. CRITICAL FRAMING & CHROMA KEYING: the wooded hillside tapers organically downward toward the bottom-left and bottom-right corners, leaving at least 8% pure flat solid chroma magenta (#FF00FF) margin along the entire left edge, the entire right edge, and the top 25% of the frame—nothing touches the left or right borders, while the bottom center edge is solid opaque wooded rocky hillside. Unlike the white sky in the reference image, the ENTIRE sky and all open arch interiors must be 100% flat, uniform, unshaded solid bright chroma magenta (#FF00FF) with ZERO gradients, ZERO clouds, ZERO distant hills, ZERO mist, ZERO text, ZERO characters, and ZERO animals.

### `Assets/Game/Editor/BackgroundIntroArt/golden-river-sky-seamless-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Resources/BackgroundStudy/painted-atlas.png`
- **Chroma key:** None (full-frame opaque sky, later wrapped horizontally)

> Full-bleed seamless panoramic 2D hand-painted gouache sky backdrop filling the entire 16:9 canvas from top edge to bottom edge, matching only the warm late-afternoon golden-hour sky color palette, painterly brushwork, and fluffy cumulus clouds from the top sky section of the reference image (ignore the mountains, ruins, water, trees, and multi-strip layout of the reference). A single continuous open sky with no borders and no horizontal dividers: serene soft periwinkle-lavender and dusty blue-violet at the top edge, smoothly blending downward through warm coral-peach and rose-apricot into luminous butter-yellow and soft golden-apricot warmth. Painterly, sunlit golden-peach and butter-yellow cumulus cloud banks with gentle lavender-periwinkle shaded undersides drift across the upper and middle sky in varied, organic, asymmetric cloud clusters (not mirrored or symmetric). No sun disc. The bottom 25% of the canvas transitions into calm, open, luminous pale golden-apricot and soft misty pale-lavender atmospheric horizon haze with gentle low wispy mist—completely empty of any mountains, hills, buildings, ruins, trees, water, or foreground land. Designed for seamless horizontal panorama tiling: the left edge and right edge share the exact same vertical color gradient heights (matching periwinkle-lavender top, soft coral-peach middle, and pale golden-apricot horizon bottom) with calm open sky and low gentle clouds near both outer edges. Rich painterly 2D anime background art aesthetic, clean edge-to-edge full-bleed sky, no text, no birds, no characters, no watermark, no borders, no magenta.

---

## Grand Ruins and Second-Half Biomes

### `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-ruins-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D side-scrolling game gouache illustration matching the exact brushwork, muted painterly color harmony, crisp foliage clusters, and lighting style of the reference image. Subject: a large, majestic, wide roofless medieval Gothic stone abbey and cloister ruin perched across a broad rocky hillside covered in spruce pines and golden-ochre autumn birch trees. Architecture: a grand ruined stone cathedral nave spanning horizontally across the center, featuring a tall broken stone gable on the left-center with a partially collapsed circular Gothic rose-window frame, beside 3 to 4 tall weathered Gothic pointed-arch window openings and a ruined cloister arcade extending rightward. Every Gothic pointed-arch window, the broken rose-window frame, and every archway is completely open and hollow so the flat solid #FF00FF magenta sky shows cleanly right through them. Weathered stone buttresses, mossy crumbled stone blocks, creeping dark-green ivy, and golden autumn birch trees growing up inside the roofless courtyard. Composition: wide horizontal architectural landmark spanning about 80% of the canvas width, tapering naturally downward on both the left and right flanks into painted dark teal-green spruce trees, warm golden-yellow birch foliage, and mossy slate-lavender boulders extending solidly down to the bottom edge. Leave generous flat #FF00FF magenta sky margin above the gable and at least 60 pixels of flat #FF00FF magenta margin on the far left and far right sides above the lower forested slopes so no spires, gables, or stones are clipped by the top or side borders. Lighting: warm peach-gold sunset rim light from the upper-right catching the stone edges, foliage tips, and boulders, paired with cool slate-lavender and dusty blue stone shadows. CRITICAL BACKGROUND REQUIREMENT: The entire sky and all open spaces seen through the windows, rose-window frame, and archways must be 100% flat, solid, uniform bright chroma-key magenta (#FF00FF) with crisp clean silhouette edges—no clouds, no gradients, no glow, no haze, no birds, no foreground platforms, no characters, no text, no borders, no photorealism, no heavy black ink outlines, and no 3D render look.

### `Assets/Game/Editor/BackgroundIntroArt/ascent-cliff-citadel-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D side-scrolling game background asset in the exact gouache illustration style, brushwork, muted painterly color harmony, crisp painterly foliage clusters, and soft warm peach-gold sunset rim lighting with cool slate-lavender rock shadows of the reference image. No photorealism, no heavy black outlines, no 3D render look.
>
> Subject: A dramatic, monumental, multi-tiered ruined stone cliffside citadel and mountain sanctuary built across sheer craggy autumn-forested cliffs, with a luminous foaming waterfall cascading from a ruined stone archway down between mossy rocks into misty canyon pines below.
> Architecture & Composition:
> - Wide monumental landmark spanning roughly 82% of the canvas width, tapering naturally down on both the far left and far right flanks into sunlit golden-amber mountain maples, dark green-teal conifers, and jagged mossy boulders that stretch solidly all the way across the bottom edge.
> - On the right-center rises a grand tiered weathered stone citadel crowned by a tall, slender weathered stone spire / bell-tower, leaving generous clear sky margin (at least 60 pixels) above the highest spire tip and on the far upper left and upper right flanks so nothing is clipped by the edges of the frame.
> - In the center, dramatic broken stone viaduct bridge arches span across a rocky gorge, with crisp open background visible cleanly through the stone archways and ruined window openings.
> - Weathered stone retaining walls, carved stone stairs, creeping vines, mossy crags, and clinging golden-amber autumn trees and dark pines integrated across the cliffs.
> - Lighting: warm peach-gold sunset rim highlights catching the top edges of the citadel stones, broken arches, autumn leaves, and foaming waterfall spray, contrasted with cool slate-lavender and muted periwinkle-blue shadows in the cliff crevices and recessed stonework.
>
> CRITICAL CHROMA-KEY BACKGROUND REQUIREMENT:
> - The ENTIRE sky AND every open space visible through all broken bridge archways, ruined arches, and open windows MUST be 100% flat, uniform, solid bright chroma-key magenta (#FF00FF).
> - Crisp, clean painted edges between the architecture/foliage silhouettes and the flat #FF00FF magenta background—NO clouds, NO gradients, NO glow, NO haze or mist bleeding into the #FF00FF sky, NO vignette, NO characters, NO foreground platforms, NO text, and NO borders.

### `Assets/Game/Editor/BackgroundIntroArt/biome-autumn-crags-valley-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/wooded-valley-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> A wide 16:9 side-scrolling 2D game parallax background panorama in the EXACT same painterly gouache brushwork, foliage cluster scale, sunset lighting, and distant-to-midground depth perspective as the reference image wooded-valley-v1.png, showing a seamless right-hand continuation into a Golden-Autumn Highland Crags and Rocky Bluffs Valley biome.
>
> CRITICAL CHROMA-KEY SKY REQUIREMENT:
> The entire top 38% to 42% of the image above the undulating ridge and treetop skyline MUST be 100% flat, uniform, solid bright chroma-key magenta (#FF00FF) with ZERO gradients, ZERO clouds, ZERO atmospheric haze, ZERO birds, and ZERO borders. Keep the skyline contour at approximately 38–40% down from the top edge on both the far left and far right edges so it stitches cleanly alongside the reference image, with a clean, crisp silhouette edge against the flat #FF00FF magenta sky.
>
> SUBJECT & BIOME PROGRESSION:
> Below the skyline, the entire bottom 58% to 62% is 100% solid, dense, opaque layered highland terrain extending all the way to the bottom edge with no gaps:
> - Dramatic sculpted warm sunlit granite cliff bluffs, craggy ledges, and rugged rocky mountain outcrops rising out of the forest, painted with warm amber-ochre sunlit rock planes and cool violet-slate gouache shadow facets matching the reference style.
> - Subtle slender silver-blue highland waterfall ribbons trickling down distant rocky cliff faces into soft warm valley mist between the ridges.
> - Richly layered autumn woodland: vibrant golden-amber, russet-ochre, burnt-orange, and copper-gold autumn birch and maple canopies mixed with deep pine-spruce evergreens (clearly warmer and more autumnal than the greener opening valley, while sharing the exact same harmonious sunset gouache palette and brushwork).
> - Distant layered blue-violet highland ridges receding behind sunlit midground crags, transitioning smoothly into dense detailed foreground pine trees, rocky ledges, and glowing golden-copper autumn tree crowns along the bottom edge.
>
> STRICT EXCLUSIONS:
> NO buildings, NO ruins, NO castles, NO bridges, NO characters, NO cats, NO foreground gameplay platforms, NO text, NO borders, NO magenta tint on the trees or rocks.

### `Assets/Game/Editor/BackgroundIntroArt/biome-high-peaks-ridges-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundAscentArt/distant-ridges-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Wide 16:9 panoramic distant alpine mountain ridge strip in the exact soft painterly gouache storybook illustration style, brushwork, and atmospheric color palette of the reference image. Instead of low rolling valley hills, the skyline rises into majestic, tall, sculpted, slightly jagged alpine mountain peaks and dramatic rocky crag massifs in hazy lavender-blue and dusty violet-indigo, featuring delicate warm peach-gold alpenglow sunset rim lighting along the sunlit right-facing ridges, rocky faces, and upper slopes. Below the towering alpine peaks lie layered distant conifer forest ridges and misty slopes in soft blue-grey and muted sage atmospheric mist, transitioning smoothly into dense, solid, opaque misty pine ridges and subtle sunlit rocky outcrops all the way down to the very bottom edge. At both the far left and far right edges, the mountain ridge line slopes gently downward to about 45-52% height from the top so it stitches seamlessly alongside the reference ridge strip without any sharp cliff. The entire top 25-38% of the image above the crisp mountain skyline is completely empty, 100% flat solid bright chroma-key magenta (#FF00FF) sky, with clean crisp edges against the mountains and absolutely NO clouds, NO gradients, NO glow, NO atmospheric haze bleeding into the sky, NO birds, NO buildings, NO ruins, NO castles, NO characters, NO foreground platforms, NO text, and NO borders. The bottom 50% is 100% solid opaque painted mountain slopes and distant misty conifer forest extending cleanly to the bottom edge.

---

## Sprawling Abbey and Citadel Wings

### `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-west-wing-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-ruins-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> Hand-painted 2D gouache side-scrolling game environment illustration that seamlessly extends directly onto the LEFT side of the reference abbey ruins image, matching its exact warm limestone and sandstone masonry colors, cool lavender-grey shadows, warm peach-gold sunset rim lighting from the upper left, crisp storybook brushwork, deep teal-green spruce conifers, golden-amber autumn birch trees and bushes, and mossy rounded boulders. Depict the Western Cloister and Ruined Abbey Gatehouse (the lower left wing of the medieval Gothic abbey complex, without repeating the tall rose-window nave): on the right side of the canvas, aligning in horizon, ground slope, and perspective with the left edge of the reference image, stands a weathered ruined Gothic stone cloister wall with 4 tall open pointed stone arches, crumbling stone buttresses, broken wall tops, creeping green ivy, and low ruined monastic outbuildings perched on the rocky forested hillside. Toward the center-left, the cloister steps down into a weathered low medieval stone abbey gatehouse and arched entrance pavilion with a wide open pointed stone archway and a broken mossy stone wall descending naturally westward. On the far-left outer flank, the ruined stone wall tapers organically down into lush painted spruce conifers, golden-amber autumn foliage, and mossy boulders, ending the abbey complex naturally with a large open expanse (well over 100px) of clean sky above the left slope. Across the entire bottom 30% of the canvas, 100% solid opaque painted dark spruce pine trees, golden autumn bushes, and mossy boulders extend continuously to the bottom edge. CRITICAL CHROMA-KEY REQUIREMENT: the ENTIRE sky above the ruins and treeline, as well as every open space visible through every pointed archway, gatehouse opening, and ruined window, MUST be 100% flat, uniform, solid bright chroma-key magenta (#FF00FF, RGB 255,0,255) with sharp clean edges, NO clouds, NO gradients, NO glow, NO atmospheric haze, NO distant sky tint, NO characters, NO foreground platforms, NO text, and NO borders.

### `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-east-wing-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundIntroArt/ascent-abbey-ruins-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> A seamless right-wing continuation of the Gothic abbey ruins from the reference image, matching the exact same hand-painted gouache storybook illustration style, weathered limestone masonry colors, cool violet-grey shadows, warm peach-gold sunset rim lighting, moss, creeping ivy, dark teal-green spruce pine trees, golden-yellow autumn birch trees, and rounded purplish-grey boulders. On the left side of the canvas, joining smoothly from the right edge of the reference abbey's broken masonry and hillside forest, stand weathered Gothic stone chapter house ruins featuring three open pointed-arch Gothic windows with partial stone tracery, mossy broken vault ribs, and hanging green ivy. Toward the center-right, the ruins step down into lower terraced monastic garden walls, a crumbling mossy stone arch, and weathered stone stairways descending down the hillside nestled among golden autumn birch trees and dark spruce conifers. Toward the far-right edge, the architecture ends completely and tapers organically down into lush painted dark spruce conifers, golden autumn bushes, and mossy purplish-grey boulders with low distant misty blue-purple hillside ridges behind the trees on the far right, leaving open sky above the right slope so the ruin complex terminates naturally on the right. The entire bottom 30% of the canvas is 100% solid opaque painted pine-and-autumn forest and mossy boulders extending continuously to the bottom edge. CRITICAL: The ENTIRE sky above the ruins and trees, AND every open space seen through every pointed-arch window and crumbling stone archway, MUST be 100% flat, uniform, solid bright chroma-key magenta (#FF00FF) with crisp clean edges—absolutely NO clouds, NO gradients, NO glow, NO haze, NO magenta tint on the stones, NO characters, NO foreground platforms, NO text, and NO borders.

### `Assets/Game/Editor/BackgroundIntroArt/ascent-citadel-west-viaduct-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundIntroArt/ascent-cliff-citadel-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> 2D hand-painted fantasy game background illustration, seamlessly extending the left side of the reference image as the western wing of the cliffside citadel complex. Match the EXACT painterly style, crisp masonry detail, pale warm limestone blocks, craggy lavender-grey and peach-lit cliffs, dark evergreen spruce pines, golden-amber and burnt-orange autumn trees, and warm peach-gold sunset rim lighting from the reference image. Across the center and right of the canvas, depict a sweeping, monumental series of 5 tall ruined Romanesque medieval pale limestone viaduct bridge arches spanning a rocky autumn pine ravine. The viaduct features broken crumbled stone parapets, weathered stone piers, hanging green vines, and a weathered low cliffside stone watch-bastion / guardhouse with arched windows anchoring the middle pier. On the far-right edge, the viaduct walkway and rocky forested cliffside align naturally at mid-height with the far-left ruined wall, cliff ledge, and trees of the reference image. Toward the far-left edge, the ruined viaduct ends in a jagged broken stone abutment and tapers organically downward into dark spruce pines, golden autumn foliage, and mossy craggy rock ledges, leaving wide open sky above the far-left edge. The entire bottom 32% of the canvas is 100% solid opaque painted dark green pine forest, golden-yellow autumn trees, and mossy canyon boulders extending continuously from left edge to right edge down to the bottom border. CRITICAL BACKGROUND REQUIREMENT: The ENTIRE sky AND every open space visible through every tall viaduct arch, gap, and guardhouse window MUST be 100% flat, uniform, solid bright chroma-key magenta (#FF00FF) with razor-sharp clean silhouettes—NO clouds, NO gradients, NO glow, NO haze, NO distant mountains behind the arches, NO characters, NO foreground platforms, NO text, and NO borders.

### `Assets/Game/Editor/BackgroundIntroArt/ascent-citadel-east-walls-v1.png`

- **Generation date:** 2026-12-08
- **Tool:** Antigravity image-generator, model identifier not exposed
- **Reference images:** `Assets/Game/Editor/BackgroundIntroArt/ascent-cliff-citadel-v1.png`
- **Chroma key:** `#FF00FF` (magenta)

> 2D hand-painted fantasy game background illustration designed to stitch seamlessly onto the RIGHT side of the reference citadel image, matching its exact painterly brushwork, scale, pale weathered limestone masonry, craggy grey-violet cliff rocks, dark green pine trees, golden-amber autumn trees, and warm peach-gold sunset rim lighting from the upper left with cool slate-violet shadows. Subject is the sweeping east wing of the cliffside citadel complex: starting from the left edge at mid-height (continuing naturally from the right curtain wall and forest slope of the reference image), sweeping weathered pale limestone curtain walls with crenellations, open arched mountain galleries and buttresses, weathered stone stairs, and creeping green and amber ivy extend across the left and center of the canvas along craggy mossy cliff ledges. Perched prominently on a rugged rocky outcrop in the center-right is a dramatic half-ruined round cliffside bastion tower with arched window openings, broken battlements, and clinging vines, matching the exact architectural style and stone texture of the ruined round tower in the reference image. Toward the far-right edge (outer flank), the outer stone rampart crumbles into mossy scattered blocks and tapers organically downward into dense dark green pines, golden-amber autumn foliage, and rocky mountain bluffs, leaving clean open sky above the right slope. The entire bottom 32% of the canvas is 100% solid opaque painted forest of deep green pine trees, warm golden-yellow autumn trees, and mossy crags extending continuously to the bottom edge at the exact same scale and density as the reference foreground forest. CRITICAL BACKGROUND REQUIREMENT: The ENTIRE sky AND all open spaces visible through every wall arch, gallery opening, and tower window MUST be 100% flat solid bright chroma-key magenta (#FF00FF), completely uniform and crisp with NO clouds, NO gradients, NO glow, NO atmospheric haze over the sky, NO characters, NO foreground platforms, NO text, and NO borders.

