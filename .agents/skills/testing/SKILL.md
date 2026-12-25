---
name: testing
description: Rules and patterns for writing and reviewing automated tests in LegendOfCat (Unity EditMode tests with NUnit, Node tool tests and launcher tests). Use whenever adding or changing behavior, writing or fixing tests, choosing test cases, making game code deterministic, or reviewing test quality.
---

# Testing

Every behavior change comes with tests in the same pull request. Test code is
production-quality code: it is read far more often than it is written, and a
neglected test suite ends up ignored.

This is the first version of the skill. It is extended with the test interface
from the Test safety net milestone ([#99](https://github.com/LeonHorner/LegendOfCat/issues/99))
and the target structure from [#100](https://github.com/LeonHorner/LegendOfCat/issues/100);
see [#106](https://github.com/LeonHorner/LegendOfCat/issues/106).

## Choose the right kind of test

| Kind | Location | Checks | Example |
|---|---|---|---|
| Logic | `Assets/Game/Tests/Editor` | One class or calculation without a scene, for example motion, progress or save data | `CatMovementTests`, `MigrationTests` |
| Behavior | `Assets/Game/Tests/Editor` | What the player experiences, through simulated physics steps on the real course: reach, route, checkpoints, recovery | `MenuMovementIntegrationTests`, `WaterRecoveryTests` |
| Content validation | `Assets/Game/Tests/Editor` | Data and assets without logic: collider and art registration, layout fixtures, asset presence | `RouteLayoutTests`, `MikaAssetTests` |
| Tool | `tools/*.test.mjs` | Build, release, CI and scope scripts | `pr-scope.test.mjs` |
| Launcher | `Launcher.WorkflowTests` | Installation and update workflows | – |

Prefer the fastest kind that can verify the behavior. Logic tests run in
milliseconds; behavior tests simulate many physics steps and belong to
behavior that only appears when parts work together. Write a content
validation test where there is no logic to develop test-first, for example a
new platform, checkpoint or painted layer.

Test what the player can observe (position, velocity, checkpoint, run state,
collider bounds, saved data), not private fields or the order of internal
calls. A test that breaks when the implementation is restructured without a
visible change is fragile.

## Run the tests

- **Unity EditMode:** in the Editor through **Window > General > Test Runner**,
  or in batch mode with `-runTests -testPlatform EditMode -testResults <file>`.
  In CI, ready pull requests run them automatically (see
  [CI validation](../../../docs/ci-validation.md)).
- **Node tools:** `npm ci --ignore-scripts`, then `node --test tools/<name>.test.mjs`.
- **Launcher:** `dotnet run --project Launcher.WorkflowTests/Launcher.WorkflowTests.csproj --configuration Release`.

An environment without Unity (for example a cloud container) cannot run
EditMode tests. Say so in the pull request and rely on CI; never claim that an
unrun test passed. Do not start workflows without asking (see
[AGENTS.md](../../../AGENTS.md)).

## FIRST

- **Fast:** a logic test finishes in milliseconds. Simulate only as many
  physics steps as the behavior needs; start near the situation under test,
  for example with `MovementCourse.JumpTo`, instead of replaying the whole level.
- **Independent:** each test creates the objects it needs in `[SetUp]` or in
  the test, and destroys them in `[TearDown]` (`Object.DestroyImmediate`).
  Never rely on state that another test left behind: static fields, open
  scenes, `PlayerPrefs`, settings or save files. Tests that touch persistent
  data use a temporary directory, never `Application.persistentDataPath` of a
  player.
- **Repeatable:** same result on every machine, at every time and frame rate.
  - Step physics with the game's fixed time step (`0.02` seconds): switch
    `Physics2D.simulationMode` to `SimulationMode2D.Script`, call
    `Physics2D.Simulate(0.02f)` directly instead of waiting for frames, and
    restore the previous mode in `[TearDown]`.
  - Never depend on wall-clock time, frame rate or `Time.realtimeSinceStartup`.
    Production code that reads the current time receives it as a parameter or
    from a replaceable source, so tests can set it.
  - Random values only with a fixed seed. Production code that rolls dice
    takes the random source or the rolled value as an input, so a test can
    choose the outcome: `WaterRecovery.SharkRolls` and
    `GoldenRiverAudio.Variation` are unseeded in the game; set them to a
    seeded or fixed `System.Random` before testing behavior that depends on
    them.
  - Drive frame-based game state with the fixed step through the public
    `Advance(seconds)` of `MovementCourse`, `WaterRecovery` and
    `CuriosityPickup`, not through their `Update`, which uses the frame time.
  - No network access; use local fixtures, as the update and release history
    tests do.
- **Self-validating:** a test passes or fails through assertions, never
  through log output, screenshots or recordings that someone has to inspect.
- **Timely:** write tests together with the code, test-first where it pays off
  (see the [implement-issue skill](../implement-issue/SKILL.md)). Hard-to-test
  code is a design problem: separate the calculation from the `MonoBehaviour`
  and test the calculation.

A failing or flaky test is a defect. Never disable, skip (`[Ignore]`),
retry-until-green or weaken a test to make CI pass; fix the cause or report it.

## Structure: Arrange, Act, Assert

Each test checks one behavior in three visible steps: arrange the objects and
inputs, act once, assert the outcome. Several assertions are fine when they
describe the same outcome; give each one a message that names what it checks,
because the bundled NUnit version stops at the first failure. Do not test
several scenarios in one test.

## Naming

The name states the behavior and its condition as a sentence, so a failure is
understandable from the test report alone:
`CoyoteJumpWorksShortlyAfterLeavingButExpires`,
`PressAndReleaseBetweenPhysicsStepsStillJumpWithShortHeight`. Name the test
class after the feature (`WaterRecoveryTests`), not after a private class.

## Selecting test cases

1. **Equivalence partitioning:** split the input space into classes that are
   processed the same way and test one representative per class, including
   invalid input (a corrupt or future save file, an unknown level id).
2. **Boundary value analysis:** defects cluster at boundaries; test the values
   on both sides of each boundary.

Boundaries in this game: the last physics step of coyote time and jump
buffering, the widest reachable gap (with the recorded reach reserve), the
edge of a platform collider, the moment a checkpoint trigger is entered, a
moving support at both reversals, the water surface height, the first and
the last save-format version.

Use `[TestCase]` or `[TestCaseSource]` for tables of representatives and
boundaries.

## Tolerances and reference values

Physics produces floating-point values. Compare with an explicit tolerance
(`Is.EqualTo(expected).Within(0.0001f)`) and choose it from the behavior: a
position check in world units, a timing check in physics steps. A reference
value that captures tuning (jump height, route time, approved layout) changes
only together with an intentional tuning change, in the same pull request and
with the rationale. Never update a reference value or fixture to make a
refactoring pass.

`MovementMetricsTests` and `LevelMetricsTests` hold the reference values for
movement feel, the camera delay and the reach of every jump. An intentional
tuning change updates them in the same pull request, with the rationale in the
comment next to the value and in the pull request text.

## Readability over reuse

Tests are not protected by other tests, so they must be obvious. Prefer
descriptive, slightly repetitive test code over clever helpers. Extract
helpers for construction noise, but keep the values that matter to the test
visible in the test itself.

## Test doubles

Use the real object when it is fast and deterministic, including real Unity
physics in EditMode. Replace only what is slow, random, time-dependent or
external (network, file system of a player, launcher process): prefer a
simple fake or stub over a mocking library, and check the resulting state
rather than which methods were called.

## Playing a level in a test

Behavior tests and Editor review tools play a level through `LevelTesting`
(`Assets/Game/LevelTesting`), never through game classes:

```csharp
using (var level = LevelTesting.Load("golden-river")) {   // in Play mode
    level.StartAt(level.Description.Segment("cave").Entrance);
    level.Move(1);
    for (int step = 0; step < 50; step++) level.Step();   // one fixed step each
    Assert.That(level.Run.Checkpoint, Is.EqualTo(1));
}
```

- `ILevelSession` takes input (`Move`, `PressJump`, `ReleaseJump`, retry,
  restart, pause) and reads Mika's position, velocity and ground contact, the
  run state and the camera view. `UseRandom` fixes every random outcome.
  Only `Step` advances the level; frames that pass between steps change nothing.
- `StartAt` starts at a position as if Mika had walked there. `PlaceMika` only
  sets her down and keeps the run and the lifts going. `Attach` plays a level
  that a menu already opened.
- `LevelTesting.LoadGround` puts Mika alone on plain blocks. It works in Edit
  mode and takes milliseconds; use it for movement that needs no level.
- `LevelDescription` lists segments, platforms, checkpoints, the finish,
  hazards and curiosities in level coordinates. Every later level exposes the
  same description, so route and reachability tests work without
  level-specific code.
- `GameLevelAdapter` in `Assets/Game/Editor` is the only file that connects
  the interface to game classes. A restructuring reconnects it there; the
  tests do not change.

## Current constraints

The game code has no assembly definition yet, so logic tests of single game
classes still reach them through reflection (see `CatMovementTests`). Keep
reflection in small helpers at the top of the test class, refer to members by
name in one place, and test observable results. Do not add new reflection on
private fields. Assembly definitions follow from #100; then update this section.

## Test smells to avoid

Obscure tests, conditional logic in tests, duplicated setup that hides intent,
test-only code paths in shipped game code, assertion roulette, erratic
(flaky) tests, tests coupled to implementation details, tests that need a
person to inspect output, and slow tests.

## Before finishing

Report which tests were added, what they cover and which test runs happened
where (local Editor, CI or not run).

Further reading: R. C. Martin, *Clean Code* (FIRST); G. Meszaros, *xUnit Test
Patterns* (test doubles and smells).
