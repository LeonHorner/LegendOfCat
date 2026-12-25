using NUnit.Framework;
using UnityEngine;

// Shared stretches of play for tests whose level was opened by the menu.
static class LevelRuns
{
    // Sets Mika down at the real exit and lets physics complete the run.
    public static void Finish(Component course)
    {
        using (var level = LevelTesting.Attach(course))
        {
            level.StartAt(level.Description.Finish);
            for (int step = 0; step < 12 && level.Run.Phase != RunPhase.Finished; step++) level.Step();
            Assert.That(level.Run.Phase, Is.EqualTo(RunPhase.Finished), "Mika must reach the real exit.");
        }
    }
}
