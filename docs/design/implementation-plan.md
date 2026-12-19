# Implementation plan

See [game direction](game-direction.md) and [art direction](art-direction.md) before implementation. This roadmap names the current priorities. GitHub milestones group the work, and native GitHub blocked-by relationships are the source of truth for dependencies; do not duplicate dependency lists in issue bodies. Product choices remain review gates; this is not a literal Java port. Nothing in this plan authorizes merging or releasing.

## Roadmap

The project finishes the first level before building more content. Automated tests then protect the completed level, and the codebase is restructured before further levels are produced.

| Order | Milestone | Outcome | Issues |
| --- | --- | --- | --- |
| 1 | [Golden River complete](https://github.com/LeonHorner/LegendOfCat/milestone/1) | Level 1 is finished and playable end to end: river cave, atmosphere and sound, a clear level exit, optional curiosities, and saved completion with best times. All open Level 1 branches are merged or deliberately closed before the milestone ends. | [#16](https://github.com/LeonHorner/LegendOfCat/issues/16), [#72](https://github.com/LeonHorner/LegendOfCat/issues/72), [#74](https://github.com/LeonHorner/LegendOfCat/issues/74), [#15](https://github.com/LeonHorner/LegendOfCat/issues/15), [#17](https://github.com/LeonHorner/LegendOfCat/issues/17) |
| 2 | [Test safety net](https://github.com/LeonHorner/LegendOfCat/milestone/2) | Behavior tests protect the player-visible behavior of the completed Level 1, including the river cave, before refactoring. | [#99](https://github.com/LeonHorner/LegendOfCat/issues/99) |
| 3 | [Architecture ready for more levels](https://github.com/LeonHorner/LegendOfCat/milestone/3) | A shared test-writing skill guides agents first. The codebase is then restructured into data-driven, maintainable modules, test-driven where logic is involved, so that further levels can be built without changing core code. The first-slice review scopes the remaining campaign levels. | [#100](https://github.com/LeonHorner/LegendOfCat/issues/100), [#21](https://github.com/LeonHorner/LegendOfCat/issues/21), [#106](https://github.com/LeonHorner/LegendOfCat/issues/106) |

The detailed scope of milestones 2 and 3 is decided when each milestone starts. Their planning issues turn that decision into individually scoped follow-up issues.

Until milestone 3, Level 1 receives finishing work only. New areas, levels, bosses and gameplay systems wait for the restructured architecture. Art work that does not touch code being restructured, such as Mika's animation variants, may continue in parallel.

## Decisions

Decision (2026-12-12): levels and content become data-driven. Golden River is currently assembled entirely in code: platform positions come from formulas, art and collision registration is computed at runtime, assets load through `Resources`, and the interface uses IMGUI. This grew without a deliberate architecture decision. Milestone 3 restructures the game into extensible, maintainable modules that follow current Unity practice, for example levels as scenes, reusable prefabs, configuration in ScriptableObjects, serialized references instead of `Resources`, logic separated from MonoBehaviours, and assembly definitions per module. The concrete target structure, conventions and migration order are decided in [#100](https://github.com/LeonHorner/LegendOfCat/issues/100). Rationale: more levels require content that can be edited and validated as data, and code that can be tested and changed in isolation.

Decision (2026-12-12): Level 1 is finished in its current structure before the restructuring. The river cave is integrated first. Rationale: a complete level is a fixed reference that behavior tests can capture and the migration must reproduce. Building it twice is avoided, and the extra migration effort is limited to one level.

Decision (2026-12-12): milestone 2 writes behavior tests only. They observe what the player experiences, such as route timing, jump reach, checkpoint progress and collider positions, through a small stable test interface rather than internal classes, so that they survive the restructuring. Unit tests of current internal classes are not written, because those classes change during the restructuring. Rationale: the tests exist to prove that the restructuring preserves the game feel.

Decision (2026-12-12): a shared test-writing skill in `.agents/skills/` is written after milestone 2 and before the restructuring starts. Agents then write unit tests with every change and develop logic test-first where it pays off. Rationale: testability is designed into the new modules from the start instead of added later. The skill builds on the experience of milestone 2 and on the target structure from #100, and the first restructuring PR serves as its trial.

Decision (2026-12-18): a first version of the test-writing skill and the skills `implement-issue`, `playtest-review` and `asset-provenance` are added before milestone 2, adapted from a related project's skills to Unity. The testing skill states general rules (determinism, test selection, tolerances, test smells) and the current reflection constraint, and test-first changes before the restructuring test observable behavior as decided above; #106 extends it with the milestone 2 test interface and the #100 target structure, and the first restructuring PR remains its trial. Rationale: the general rules already apply to every change, the Level 1 acceptance review needs a structured playtest method now, and the asset rules were spread across several files.

Decision (2026-12-18): the `playtest-review` skill lists the steps agents run on their own: static checks from code and level data for every agent, captures and measurements in batch mode for local agents with Unity, and only the judgment of feel and the acceptance for maintainers. Rationale: reviews should not wait for a maintainer session when data and still images already reveal reachability, retry-cost and visibility problems.

## After the roadmap

Milestones for further levels are created once [#21](https://github.com/LeonHorner/LegendOfCat/issues/21) has scoped them. The [six-level adventure](six-level-adventure.md) defines the approved journey and boss order. These issues have no milestone yet:

- Boss encounters: [stomp boss #18](https://github.com/LeonHorner/LegendOfCat/issues/18), [clockwork owl #19](https://github.com/LeonHorner/LegendOfCat/issues/19), [dragon #20](https://github.com/LeonHorner/LegendOfCat/issues/20).
- Parallel art track: [varied Mika animations #78](https://github.com/LeonHorner/LegendOfCat/issues/78).
- Parked until a playable campaign exists: [cat skins #25](https://github.com/LeonHorner/LegendOfCat/issues/25), [Steam release #26](https://github.com/LeonHorner/LegendOfCat/issues/26), [mobile prototype #27](https://github.com/LeonHorner/LegendOfCat/issues/27), [endless mode #39](https://github.com/LeonHorner/LegendOfCat/issues/39).

## Completed foundation

- [Six-level adventure and challenge curve #8](https://github.com/LeonHorner/LegendOfCat/issues/8): see the [six-level adventure](six-level-adventure.md).
- [Responsive cat movement and camera #9](https://github.com/LeonHorner/LegendOfCat/issues/9): see the [movement prototype](movement-prototype.md).
- [Mika's playable character and movement animation baseline #10](https://github.com/LeonHorner/LegendOfCat/issues/10).
- [Restyled start menu, settings and update views #11](https://github.com/LeonHorner/LegendOfCat/issues/11).
- [Stomp combat and boss attack readability prototype #12](https://github.com/LeonHorner/LegendOfCat/issues/12).
- [Ranged combat against a flying target #13](https://github.com/LeonHorner/LegendOfCat/issues/13): see the [ranged prototype](ranged-prototype.md).
- [Checkpoint, retry and run lifecycle #14](https://github.com/LeonHorner/LegendOfCat/issues/14).
- Reward scope for [#15](https://github.com/LeonHorner/LegendOfCat/issues/15): optional exploration curiosities without gameplay bonuses, see [rewards](rewards.md).
