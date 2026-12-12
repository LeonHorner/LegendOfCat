# Implementation plan

See [game direction](game-direction.md) and [art direction](art-direction.md) before implementation. This roadmap names the current priorities. GitHub milestones group the work, and native GitHub blocked-by relationships are the source of truth for dependencies; do not duplicate dependency lists in issue bodies. Product choices remain review gates; this is not a literal Java port. Nothing in this plan authorizes merging or releasing.

## Roadmap

The project finishes the first level before building more content. Automated tests then protect the completed level, and the codebase is restructured before further levels are produced.

| Order | Milestone | Outcome | Issues |
| --- | --- | --- | --- |
| 1 | [Golden River complete](https://github.com/LeonHorner/LegendOfCat/milestone/1) | Level 1 is finished and playable end to end: river cave, atmosphere and sound, a clear level exit, optional keepsakes, and saved completion with best times. All open Level 1 branches are merged or deliberately closed before the milestone ends. | [#16](https://github.com/LeonHorner/LegendOfCat/issues/16), [#72](https://github.com/LeonHorner/LegendOfCat/issues/72), [#74](https://github.com/LeonHorner/LegendOfCat/issues/74), [#15](https://github.com/LeonHorner/LegendOfCat/issues/15), [#17](https://github.com/LeonHorner/LegendOfCat/issues/17) |
| 2 | [Test safety net](https://github.com/LeonHorner/LegendOfCat/milestone/2) | Targeted automated tests protect the player-visible behavior of the completed Level 1 before refactoring. | [#99](https://github.com/LeonHorner/LegendOfCat/issues/99) |
| 3 | [Architecture ready for more levels](https://github.com/LeonHorner/LegendOfCat/milestone/3) | The codebase is restructured so that further levels can be built without changing core code. The first-slice review scopes the remaining campaign levels. | [#100](https://github.com/LeonHorner/LegendOfCat/issues/100), [#21](https://github.com/LeonHorner/LegendOfCat/issues/21) |

The scope and approach of milestones 2 and 3 are decided when each milestone starts. Their planning issues turn that decision into individually scoped follow-up issues.

New level and boss work waits for milestone 3. Art work that does not touch code being restructured, such as Mika's animation variants, may continue in parallel.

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
- Reward scope for [#15](https://github.com/LeonHorner/LegendOfCat/issues/15): optional exploration keepsakes without gameplay bonuses, see [rewards](rewards.md).
