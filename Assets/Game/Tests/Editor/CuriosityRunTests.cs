using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

// Pending curiosities in one run: checkpoint retry, full restart and completion.
public class CuriosityRunTests
{
    static Type RunType => AppDomain.CurrentDomain.GetAssemblies()
        .Select(assembly => assembly.GetType("CuriosityRun")).First(type => type != null);

    sealed class Run
    {
        readonly object instance;
        public Run(params string[] permanent) { instance = Activator.CreateInstance(RunType, new object[] { permanent }); }
        object Call(string name, params object[] args)
        {
            try { return RunType.GetMethod(name).Invoke(instance, args); }
            catch (TargetInvocationException error) { throw error.InnerException; }
        }
        public bool Collect(string id, int checkpoint) => (bool)Call("TryCollect", id, checkpoint);
        public bool Collected(string id) => (bool)Call("IsCollected", id);
        public bool Permanent(string id) => (bool)Call("IsPermanent", id);
        public void Retry(int checkpoint) => Call("Retry", checkpoint);
        public void Restart() => Call("Restart");
        public void Commit() => Call("Commit");
        public string[] Pending => (string[])RunType.GetProperty("Pending").GetValue(instance);
    }

    [Test]
    public void AFindStaysPendingUntilTheLevelIsCompleted()
    {
        var run = new Run();
        Assert.That(run.Collect("river-shell", 0), Is.True);
        Assert.That(run.Collected("river-shell"), Is.True);
        Assert.That(run.Permanent("river-shell"), Is.False);
        Assert.That(run.Pending, Is.EqualTo(new[] { "river-shell" }));

        run.Commit();
        Assert.That(run.Permanent("river-shell"), Is.True);
        Assert.That(run.Pending, Is.Empty);
    }

    [Test]
    public void CheckpointRetryKeepsFindsMadeBeforeTheActiveCheckpoint()
    {
        var run = new Run();
        run.Collect("river-shell", 0);
        run.Collect("moss-stone", 1);
        run.Collect("old-bell", 2);

        // Mika reached checkpoint 2 and falls: the bell was found after it and lies ahead again.
        run.Retry(2);
        Assert.That(run.Pending, Is.EqualTo(new[] { "moss-stone", "river-shell" }));
        Assert.That(run.Collected("old-bell"), Is.False);
        Assert.That(run.Collect("old-bell", 2), Is.True, "The discarded find can be found again.");
    }

    [Test]
    public void RetryWithoutAnyCheckpointDiscardsAllPendingFinds()
    {
        var run = new Run();
        run.Collect("river-shell", 0);
        run.Retry(0);
        Assert.That(run.Pending, Is.Empty);
    }

    [Test]
    public void RestartDiscardsPendingFindsButNeverPermanentOnes()
    {
        var run = new Run("river-shell");
        run.Collect("moss-stone", 1);
        run.Restart();
        Assert.That(run.Pending, Is.Empty);
        Assert.That(run.Permanent("river-shell"), Is.True);
        Assert.That(run.Collected("river-shell"), Is.True);
    }

    [Test]
    public void ACuriosityIsNeverAwardedTwice()
    {
        var run = new Run("river-shell");
        Assert.That(run.Collect("river-shell", 0), Is.False, "Already permanent.");
        Assert.That(run.Collect("moss-stone", 0), Is.True);
        Assert.That(run.Collect("moss-stone", 1), Is.False, "Already pending.");
        run.Commit();
        Assert.That(run.Collect("moss-stone", 0), Is.False);
    }

    [Test]
    public void InvalidFindsAreRejected()
    {
        var run = new Run();
        Assert.Throws<ArgumentException>(() => run.Collect("River Shell", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => run.Collect("river-shell", -1));
        Assert.That(run.Pending, Is.Empty);
    }
}
