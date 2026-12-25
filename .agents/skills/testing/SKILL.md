---
name: testing
description: Rules for writing and reviewing automated tests. Use whenever adding or changing behavior, writing or fixing tests, choosing test cases, replacing collaborators with test doubles, or reviewing test quality.
---

<!-- Shared skill from https://github.com/LeonHorner/gantryline. Change it there; project details are in PROJECT.md. -->

# Testing

Read [PROJECT.md](PROJECT.md) first. It lists the test levels, tools, commands and typical boundaries of this project, and wins where it differs.

Every behavior change comes with tests in the same pull request. Extend an existing test before adding a file, and remove a test together with the behavior it covers, never because it fails.

## Choose the level

Prefer the lowest and fastest level that can show the behavior. Test what a user or caller can observe, not private fields or the order of internal calls. A test that breaks when the implementation is restructured without a visible change is fragile.

## Choose the cases

1. **Equivalence partitioning:** split the inputs into classes that are processed the same way and test one representative per class, including invalid ones.
2. **Boundary value analysis:** test the values on both sides of each boundary, because faults cluster there.

Use parameterized tests for tables of such values.

## Write the test

- **One behavior per test** in three visible steps: arrange, act once, assert. Several assertions are fine when they describe the same outcome.
- **The name** states the condition and the expected result, so a failure is understandable from the report alone.
- **Fast:** a unit test finishes in milliseconds.
- **Independent:** a test sets up its own state, cleans up even after a failure and runs in any order.
- **Repeatable:** the same result on every machine and at every time. Pass in the clock, time zone, locale and random seed. No network, no sleeping.
- **Self-validating:** assertions decide, not output that someone has to read.
- **Obvious before reusable:** repeat a little instead of hiding the values that matter in helpers. Extract only construction noise.

Code that is hard to test has a design problem. Separate the calculation from its surroundings and test the calculation.

## Test doubles

Use the real collaborator when it is fast and deterministic. Replace only what is slow, random, time-dependent or external, with the simplest fake, and check the resulting state rather than the calls.

## Quality of the tests

- A flaky test is a defect. Never disable, skip, repeat or weaken a test to get a green result.
- Never change an expected value or fixture only to make a refactoring pass.
- Coverage shows which code ran, not whether a test would notice a fault. Where the project has mutation tests, a surviving mutant in a calculation or boundary usually means a missing test.
- Avoid conditional logic in tests, code paths in production that exist only for tests, and assertions whose failure does not say what is wrong.

Report which tests were added, what they cover and what could not run.
