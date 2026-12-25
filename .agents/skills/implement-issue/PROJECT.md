# Implementing issues in LegendOfCat

The binding rules for branches, pull requests, validation and merging are in the [issue-to-PR workflow of AGENTS.md](../../../AGENTS.md#issue-to-pr-workflow).

- **Read** the documents that AGENTS.md names for the area: game and art direction, the implementation plan, the level design guide for level work, the Mika animation records for animation work, data migrations for save and settings changes.
- **Reuse** an existing feature branch or pull request instead of opening competing work.
- **Test-first is required** for game logic: movement, combat, run and checkpoint state, progress, save data and migrations, update and release logic. It is recommended for behavior across components. Content, scenery, layout and visual presentation get content validation tests after implementation and a playtest review.
- **Look, feel and fun** cannot be tested automatically. List such criteria as review items for the [playtest-review skill](../playtest-review/SKILL.md) and the maintainer.
- **Observable behavior:** until the restructuring planned in [#100](https://github.com/LeonHorner/LegendOfCat/issues/100), write tests against position, run state, checkpoint and saved data rather than against internal classes that it replaces (decision of 2026-12-12 in the [implementation plan](../../../docs/design/implementation-plan.md)).
- **Without a local Unity Editor**, EditMode tests run only in CI on ready pull requests. Do not start workflows to observe red and green without asking.

Additional self-review:

- [ ] New game logic is a plain calculation that `MonoBehaviour` code calls; no new wall-clock time or unseeded randomness in game logic.
- [ ] Persistent-data changes follow [data migrations](../../../docs/data-migrations.md); no player save is silently reset.
- [ ] New assets have `.meta` files, provenance in `ASSETS.md` and prompts in `docs/design` where required.

List open review items for the maintainer, such as a playtest of a changed level, under **Remaining work** in the pull request.
