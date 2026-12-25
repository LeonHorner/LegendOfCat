---
name: implement-issue
description: Workflow for implementing an issue as a pull request - understanding it, deriving test cases from the acceptance criteria, test-first development (red, green, refactor) and a self-review before the pull request is marked ready. Use when asked to implement, fix or work on an issue, a bug or a feature.
---

<!-- Shared skill from https://github.com/LeonHorner/gantryline. Change it there; project details are in PROJECT.md. -->

# Implement an issue

Read [PROJECT.md](PROJECT.md) first. It names the documents, the areas that need test-first development and the additional checks of this project, and wins where it differs.

## 1. Understand

1. Read the issue, its acceptance criteria, linked issues, blocked-by relationships and open pull requests for the same area. If a blocking issue is open, stop and ask.
2. Read the skills and documents for the affected area.
3. Inspect the current code; an issue may describe older code.
4. Ask when a criterion is ambiguous, contradicts a recorded decision or needs a product choice. Continue with the parts that do not depend on the answer.

## 2. Derive test cases

Turn every acceptance criterion into concrete test cases before writing production code: one representative per class of inputs, including invalid ones, and the values on both sides of each boundary (see the [testing skill](../testing/SKILL.md)). List them in the pull request. Name separately what no test can show, such as look and feel or behavior on a real device.

## 3. Red, green, refactor

Test-first is **required** for every bug fix and for the areas that PROJECT.md names. Configuration, content and visual layout may be tested afterwards.

1. **Red:** write the test and run it. It must fail because an assertion fails, not because of a compile error or a broken setup. If it passes at once, it does not test the new behavior. For a bug, it reproduces the bug on the current `main`.
2. **Green:** write the simplest production code that passes. Do not change the test in this step. If the test is wrong, fix it deliberately and say why in the pull request.
3. **Refactor:** improve names, structure and duplication in the touched code while all tests stay green.

If the tests cannot run locally, write them first anyway, check by reading that they would fail on the old code, and say in the pull request that red and green were not observed.

## 4. Self-review

Read the full diff before marking the pull request ready:

- [ ] Every acceptance criterion is implemented and tested, or listed as open.
- [ ] The tests follow the testing skill.
- [ ] No unrelated changes, debug code, commented-out code or TODOs without an issue.
- [ ] Documentation, decisions and skills match the new behavior.
- [ ] The additional points in PROJECT.md are met.
- [ ] The project's checks pass, or the pull request says which ones could not run.

## 5. Pull request

Follow the pull request template and check that title and description fit this diff. Use `Closes #<issue>` only for completed issues. State which tests failed before the change and pass after it, which commands ran and what could not run. Keep the pull request a draft while work is incomplete.

Report its URL, the implemented criteria and the open points.
