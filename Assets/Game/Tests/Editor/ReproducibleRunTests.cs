using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

// The same input must always produce the same run, or replays and movement metrics cannot be trusted.
public sealed class ReproducibleRunTests
{
    const float Step = .02f;
    GameObject root;
    SimulationMode2D previousMode;

    static Type Runtime(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static object Get(object item, string name) => item.GetType().GetProperty(name).GetValue(item);
    static void Call(object item, string name, params object[] args) => item.GetType().GetMethod(name,
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(item, args);
    static void Advance(Component part)
    {
        var advance = part.GetType().GetMethod("Advance");
        Assert.That(advance, Is.Not.Null, part.GetType().Name + " must take its time step from the caller.");
        advance.Invoke(part, new object[] { Step });
    }

    Component OpenLevel()
    {
        root = new GameObject("Reproducible run"); root.SetActive(false);
        var course = root.AddComponent(Runtime("MovementCourse"));
        course.GetType().GetField("LevelOne").SetValue(course, true);
        root.SetActive(true);
        var cat = (Component)Get(course, "Cat");
        ((Behaviour)cat.GetComponent(Runtime("CatInput"))).enabled = false;
        foreach (var support in root.GetComponentsInChildren(Runtime("MovingSupport"))) Call(support, "Start");
        Physics2D.SyncTransforms();
        return course;
    }

    // Holds right and jumps at fixed steps: first into the river, then on from the start again.
    // No frame passes during the run, so only the given steps can move anything.
    List<string> PlayFixedInput(Component course, int steps)
    {
        var cat = (Component)Get(course, "Cat");
        var run = Get(course, "Run");
        var body = cat.GetComponent<Rigidbody2D>();
        var motion = cat.GetType().GetField("Motion").GetValue(cat);
        var water = cat.GetComponent(Runtime("WaterRecovery"));
        water.GetType().GetProperty("SharkRolls").SetValue(water, new WaterRecoveryTests.FixedRoll(1));
        var supports = root.GetComponentsInChildren(Runtime("MovingSupport"));
        var pickups = root.GetComponentsInChildren(Runtime("CuriosityPickup"));
        var states = new List<string>();
        for (int step = 0; step < steps; step++) {
            foreach (var support in supports) Call(support, "FixedUpdate");
            Call(motion, "SetMove", 1f);
            if (step >= 400 && step % 45 == 0) Call(cat, "PressJump");
            Call(cat, "FixedUpdate");
            Physics2D.Simulate(Step);
            Advance(course); Advance(water);
            foreach (var pickup in pickups) Advance(pickup);
            states.Add(string.Join(" ", new object[] { step, Exact(body.position), Exact(body.linearVelocity), Get(cat, "Grounded"),
                Get(run, "Checkpoint"), Get(run, "Retries"), ((float)Get(run, "ElapsedSeconds")).ToString("R"),
                string.Join(",", pickups.Select(pickup => Exact(pickup.transform.localPosition))) }));
        }
        return states;
    }
    static string Exact(Vector2 value) => value.x.ToString("R") + "/" + value.y.ToString("R");

    [UnitySetUp]
    public IEnumerator EnterPlay()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        previousMode = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
    }

    [UnityTest]
    public IEnumerator SameInputGivesTheSamePositionsAndRunState()
    {
        const int steps = 1000;
        var course = OpenLevel();
        var first = PlayFixedInput(course, steps);
        Assert.That((int)Get(Get(course, "Run"), "Retries"), Is.GreaterThan(0), "The input must include a fall into the river.");
        UnityEngine.Object.Destroy(root);
        yield return null;
        var second = PlayFixedInput(OpenLevel(), steps);
        for (int step = 0; step < steps; step++)
            Assert.That(second[step], Is.EqualTo(first[step]), "The runs differ from this step on.");
    }

    [UnityTest]
    public IEnumerator RunTimeCountsOnlyTheGivenSteps()
    {
        var course = OpenLevel();
        for (int step = 0; step < 50; step++) Advance(course);
        Assert.That((float)Get(Get(course, "Run"), "ElapsedSeconds"), Is.EqualTo(1f).Within(.0001f));
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator LeavePlay()
    {
        Physics2D.simulationMode = previousMode;
        if (root) UnityEngine.Object.Destroy(root);
        yield return null;
        yield return new ExitPlayMode();
    }
}
