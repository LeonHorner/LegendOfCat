---
name: implement-issue
description: Workflow for implementing a LegendOfCat issue as a pull request - understanding the issue, deriving test cases from the acceptance criteria, test-first development (red, green, refactor) for game logic and bug fixes, and a self-review before the pull request is marked ready. Use when asked to implement, fix or work on an issue, a bug or a feature.
---

# Implement an issue

The binding rules for branches, pull requests, validation and merging are in
the [issue-to-PR workflow of AGENTS.md](../../../AGENTS.md#issue-to-pr-workflow).
This skill describes how to do the work within them.

## 1. Understand

1. Read the issue, its acceptance criteria, linked issues, blocked-by
   relationships, open pull requests and active branches. If a blocking issue
   is still open, stop and ask. Reuse an existing feature branch or pull
   request instead of opening competing work.
2. Read the documents that AGENTS.md names for the area: game and art
   direction, the implementation plan, the level design guide for level work,
   the Mika animation records for animation work, data migrations for save
   and settings changes.
3. Inspect the current code; do not rely on an issue's description of older
   code.
4. If an acceptance criterion is ambiguous, conflicts with a recorded decision
   or needs a product choice, ask before implementing.

## 2. Derive test cases

Turn every acceptance criterion into concrete test cases before writing
production code, using equivalence partitioning and boundary value analysis
(see the [testing skill](../testing/SKILL.md)). Record the list in the pull
request description; it is the specification the tests implement.

Criteria about look, feel or fun cannot be tested automatically. List them
separately as review items for the [playtest-review
skill](../playtest-review/SKILL.md) and the maintainer.

## 3. Red, green, refactor

Test-first development is **required** for game logic (movement, combat, run
and checkpoint state, progress, save data and migrations, update and release
logic) and for **every bug fix**. It is recommended for behavior across
components. Content, scenery, layout and visual presentation get content
validation tests after implementation and a playtest review.

For each test case or small group of cases:

1. **Red:** write the test and run it. It must fail **because an assertion
   fails**, not because of a compile error or a broken setup. If it passes
   immediately, it does not test the new behavior: fix the test.
2. **Green:** write the simplest production code that makes the test pass.
   Do not change the test in this phase. If the test turns out to be wrong,
   stop, fix the test deliberately and state the reason in the pull request.
3. **Refactor:** improve names, structure and duplication in production and
   test code while all tests stay green.

For a bug fix, the first test reproduces the bug and fails on current `main`.

Until the restructuring planned in [#100](https://github.com/LeonHorner/LegendOfCat/issues/100),
write these tests against observable behavior (position, run state,
checkpoint, saved data) rather than against internal classes that the
restructuring replaces (decision of 2026-12-12 in the
[implementation plan](../../../docs/design/implementation-plan.md)).

Without a local Unity Editor, EditMode tests run only in CI on ready pull
requests. Still write each test before its implementation, check by reading
that it would fail on the old code, and say in the pull request that red and
green were not observed locally. Do not start workflows to observe them
without asking.

## 4. Self-review

Before marking the pull request ready, review the full diff:

- [ ] Every acceptance criterion is implemented and covered by a test or
      listed as a review item.
- [ ] Tests follow the testing skill: deterministic, Arrange-Act-Assert,
      descriptive names, boundaries covered, no test smells, observable
      results instead of internals.
- [ ] New game logic is a plain calculation that `MonoBehaviour` code calls;
      no new wall-clock time or unseeded randomness in game logic.
- [ ] Persistent-data changes follow [data migrations](../../../docs/data-migrations.md);
      no player save is silently reset.
- [ ] New assets have `.meta` files, provenance in `ASSETS.md` and prompts in
      `docs/design` where required.
- [ ] No unrelated changes, leftover debug code, commented-out code or TODOs
      without an issue.
- [ ] Documentation, dated decisions and skills are updated where behavior or
      conventions changed.

## 5. Pull request

Follow the pull request template. In addition:

- **Feature:** what and why, with `Closes #<issue>` only for completed issues.
- **Final validation:** the test cases from step 2, which tests failed before
  the implementation and pass after it, the commands and environments in
  which they ran, and what could not run.
- **Remaining work:** open review items for the maintainer, such as a
  playtest of a changed level.

Report the pull request URL, the implemented criteria, the validation results
and open points. Do not merge unless explicitly asked.
