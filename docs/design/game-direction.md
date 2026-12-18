# Game direction

## Agreed intent
A charming, adventurous cat platformer in Unity, presented entirely in 2D. The Java game is a reference for the existing experience, not a specification to copy. Six levels may have entirely new themes, routes, arenas, mechanics and rewards. A new difficulty curve is welcome; overall challenge should remain comparable to the first six Java levels. Per-level difficulty, numerical timings, thirty coins, the old power-ups and exact boss health are not fixed requirements.

Retain three boss ideas: one grounded boss defeated by jumping on its head, a flying owl fought at range, and a flying dragon fought at range. Refine their identities and attacks as needed. The ranged weapon may be entirely different and does not have to be a pickup. Movement, attacks and animation should feel fluid, responsive and readable.

## Decisions and review gates
Maintainers selected optional exploration curiosities without gameplay bonuses for issue #15 on 2026-10-24. See [reward scope and remaining demonstration work](rewards.md). This does not approve additional abilities or a currency economy.

The cat remains the protagonist. Art direction and initial concepts are in [art-direction.md](art-direction.md). Do not prescribe new dash/double-jump abilities, weapon resources, collectibles, campaign themes or save import without checking with maintainers. Propose bounded options and use small playable prototypes before committing production content. Ask when requirements are unclear before creating a replacement issue plan.

Difficulty is experiential: compare learning load, jump precision, attack density, recovery windows and checkpoint retry cost. Java constants may inform prototype tuning but are not immutable. Improving animation must not delay input or hide actual collision timing. Telegraph, active attack and recovery should be distinguishable.

## Current implementation boundary
Inspected origin/main ab70aa45faf945828df38d94afd5f8b1f4b79f3e (PR #7). StarterScreen already supplies start menu, settings/update views and update-service integration. UpdatePolicy and VersionedJsonFile supply policy and versioned persistence. Restyle those views through a dedicated issue; preserve their existing behavior and launcher ownership. Do not recreate the update system. New gameplay must integrate with that foundation.

For level-building tasks, use the concise [level design guide](level-design-guide.md) to find reusable player-feedback lessons and the relevant implementation and review references.

## Delivery strategy

The [six-level adventure proposal](six-level-adventure.md) describes campaign pacing, checkpoint policy and the maintainer decision gate. Its approval status is recorded in that document; concept themes and boss placement do not become production requirements implicitly.
Small coherent feature branches and PRs, with dependencies and user-facing acceptance criteria. Several related issues may share a branch. First prove movement and both combat modes, then one complete level, then expand the campaign. Scene concepts do not fix boss placement or campaign themes. Automated checks follow AGENTS.md: manual final merge preparation and explicitly requested releases, not every commit. Nothing in this plan authorizes merging or releasing.

## Legacy reference
Use the self-contained [Legacy gameplay reference](legacy-gameplay-reference.md) for historical controls, movement, checkpoints, bosses, weapon behavior, records and audiovisual context. No local Java source folder is required. This historical reference does not override the agreed redesign. If a needed detail is not documented, ask maintainers and record the decision instead of depending on a private disk path.

## Golden River ascent decision — 2026-11-04
Maintainers approved a roughly two-minute ascent after the introduction, combining vertical exploration, tighter jumps and safely introduced moving platforms. The camera follows height and may leave the river below the viewport. Most errors should land on lower recovery terraces. This advances the moving-support introduction from the original later-level proposal. See golden-river-main-route/ascent.md.

On 2026-11-05 the measured ascent was 92.6 seconds (intro 62.2). Maintainers approved additional varied traversal toward 110–140 seconds and diegetic paw-carved checkpoints: a tree at the first, a distinct ruin arch at the second. Current paws glow warm gold with a gentle pulse; passed paws stay dark orange without emission. No checkpoint toast. See golden-river-main-route/checkpoints-and-pacing.md.

Maintainers subsequently approved planning and implementing a 120–150-second final traversal after checkpoint 2: roof gardens, courtyard and crown switchbacks, physical rubble/wall obstacles, vertical and diagonal counterweight supports, and a safe sunlit gateway. Both the playable surfaces and the background express those places in the retained painted style. No enemies, abilities, third checkpoint or additional Easter Eggs are introduced. See golden-river-main-route/finale.md for implementation and acceptance boundaries.


## Ranged prototype decision - 2026-11-15

After rejecting explicit weapon switching and F/Q beside WASD, maintainers accepted
J/left mouse for an immediate paw pulse and K/right mouse hold/release for the
arcing light orb. Both magazines appear together with paw/orb icons and ammo dots.
Pulse has 8 shots / 0.2-second recovery / 1-second reload; orb has 3 shots /
0.4-second recovery after throw / 1.5-second reload. Only the last-used attack
reloads; using the other interrupts charge/reload. R reloads early. Movement and
jump stay free; mouse position does not aim. The enlarged pause menu shows keys
beside its actions. See [prototype rules](ranged-prototype.md).

Maintainers accepted this initial prototype and its visual layout, allowing tests
and final PR validation to resume. No production owl/dragon encounters, mobile
touch controls, merging or release are authorized by that acceptance.
