using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class WaterRecoveryTests
{
    internal static void CompleteCourseRecovery(Component cat)
    {
        var recovery = cat.GetComponent("WaterRecovery");
        Assert.That(recovery, Is.Not.Null);
        var type = recovery.GetType();
        var active = type.GetProperty("Active");
        Assert.That(active.GetValue(recovery), Is.True, "A fall must start the water sequence.");
        var advance = type.GetMethod("Advance");
        float duration = (float)type.GetProperty("SequenceDuration").GetValue(recovery);
        var cameraHeld = type.GetProperty("CameraHeld");
        const int steps = 100;
        for (int i = 0; i < steps && (bool)cameraHeld.GetValue(recovery); i++)
            advance.Invoke(recovery, new object[] { duration / steps });
        Assert.That(cameraHeld.GetValue(recovery), Is.False, "The sequence must reach the checkpoint swap.");
        advance.Invoke(recovery, new object[] { duration });
        Assert.That(active.GetValue(recovery), Is.False);
    }

    GameObject root, player, cameraObject;
    Component cat, recovery;
    Rigidbody2D body;
    int retries;
    readonly Vector2 checkpoint = new Vector2(9, 0.52f);
    static Type Find(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static object Call(object target, string method, params object[] args) => target.GetType().GetMethod(method,
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, args);
    static T Read<T>(object target, string name) => (T)target.GetType().GetProperty(name).GetValue(target);

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("Water recovery test course");
        root.transform.position = new Vector3(30, 2, 0);
        root.transform.localScale = Vector3.one * 1.2f;
        player = new GameObject("Test Mika");
        player.transform.SetParent(root.transform, false);
        body = player.AddComponent<Rigidbody2D>();
        player.AddComponent<BoxCollider2D>().size = Vector2.one * 0.9f;
        cat = player.AddComponent(Find("CatController")); Call(cat, "Awake");
        cameraObject = new GameObject("Test camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true; camera.orthographicSize = 6.6f;
        recovery = player.AddComponent(Find("WaterRecovery"));
        Action retry = () => { retries++; Call(cat, "RespawnAt", (Vector2)root.transform.TransformPoint(checkpoint)); };
        Call(recovery, "Initialize", cat, camera, root.transform, retry);
        RollSharksWith(new FixedRoll(1));
    }

    // Always rolls the same value, so a test chooses the outcome.
    internal sealed class FixedRoll : System.Random
    {
        readonly int value;
        public FixedRoll(int value) { this.value = value; }
        public override int Next(int maxValue) => value;
    }

    void RollSharksWith(System.Random source)
    {
        var rolls = recovery.GetType().GetProperty("SharkRolls");
        Assert.That(rolls, Is.Not.Null, "The shark roll must take a replaceable random source.");
        rolls.SetValue(recovery, source);
    }

    // The shark encounter plays a longer sequence than an ordinary fall into the water.
    bool NextFallMeetsTheShark()
    {
        Position(-3.1f);
        Assert.That((bool)Call(recovery, "TryEnter"), Is.True);
        float ordinary = (float)recovery.GetType().GetField("Duration").GetRawConstantValue();
        bool shark = Read<float>(recovery, "SequenceDuration") > ordinary;
        Call(recovery, "Cancel");
        return shark;
    }

    void Position(float y, float velocity = -20)
    {
        body.position = root.transform.TransformPoint(new Vector3(6, y));
        player.transform.position = body.position;
        body.linearVelocity = new Vector2(0, velocity);
        Physics2D.SyncTransforms();
    }

    [TearDown]
    public void TearDown()
    {
        // Let runtime destruction release its generated meshes/materials in normal Play;
        // EditMode tests explicitly release transient objects after cancellation.
        Call(recovery, "Cancel");
        foreach (string field in new[] { "effects", "submerge", "foamMaterial", "drawings", "sharkFrames", "splashFrames", "breachMesh" })
        {
            var info = recovery.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance);
            var value = info.GetValue(recovery);
            if (value is Sprite[] sprites) foreach (var sprite in sprites) UnityEngine.Object.DestroyImmediate(sprite);
            else if (value is UnityEngine.Object owned) UnityEngine.Object.DestroyImmediate(owned);
            info.SetValue(recovery, null);
        }
        var material = player.GetComponent<BoxCollider2D>().sharedMaterial;
        cat.GetType().GetField("material", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(cat, null);
        UnityEngine.Object.DestroyImmediate(material);
        UnityEngine.Object.DestroyImmediate(root); UnityEngine.Object.DestroyImmediate(cameraObject);
        retries = 0;
    }

    [Test]
    public void EntryStopsFallingAndRetriesExactlyOnceAtCheckpointAfterBlackout()
    {
        Position(-2); Assert.That((bool)Call(recovery, "TryEnter"), Is.False);
        Position(-3.1f); Call(cat, "FixedUpdate");
        Assert.That(Read<bool>(recovery, "Active"), Is.True);
        Assert.That(body.simulated, Is.False);
        Call(cat, "FixedUpdate"); Call(cat, "PressJump");
        Assert.That((bool)Call(recovery, "TryEnter"), Is.False);
        Call(recovery, "Advance", 2f);
        Assert.That(retries, Is.Zero);
        Assert.That(Read<float>(recovery, "Fade"), Is.EqualTo(1));
        Call(recovery, "Advance", 0.11f);
        Assert.That(retries, Is.EqualTo(1));
        Assert.That(body.position, Is.EqualTo((Vector2)root.transform.TransformPoint(checkpoint)));
        Assert.That(Read<bool>(recovery, "CameraHeld"), Is.False);
        Call(recovery, "Advance", 1f); Call(recovery, "Advance", 10f);
        Assert.That(retries, Is.EqualTo(1));
        Assert.That(Read<bool>(recovery, "Active"), Is.False);
        Assert.That(body.simulated, Is.True);
        Assert.That(Read<float>(recovery, "Fade"), Is.Zero);
    }

    [Test]
    public void PauseFreezesSinkingAndManualRetryRestoresCameraAndPhysics()
    {
        Position(-3.1f); Assert.That((bool)Call(recovery, "TryEnter"), Is.True);
        Call(recovery, "Advance", 0.5f); Call(recovery, "LateUpdate");
        Assert.That(cameraObject.GetComponent<Camera>().orthographicSize, Is.LessThan(6.6f));
        Call(cat, "SetPaused", true); Call(recovery, "Advance", 10f);
        Assert.That(Read<float>(recovery, "Elapsed"), Is.EqualTo(0.5f));
        Assert.That(retries, Is.Zero);
        Call(cat, "SetPaused", false);
        Assert.That(body.simulated, Is.False, "Resuming must not resume falling during submersion.");
        Call(cat, "RespawnAt", checkpoint);
        Assert.That(Read<bool>(recovery, "Active"), Is.False);
        Assert.That(body.simulated, Is.True);
        Assert.That(cameraObject.GetComponent<Camera>().orthographicSize, Is.EqualTo(6.6f));
        Assert.That(Read<float>(recovery, "Fade"), Is.Zero);
    }

    [Test]
    public void UpwardMotionCannotTriggerWaterEntry()
    {
        Position(-3.1f, 2); Assert.That((bool)Call(recovery, "TryEnter"), Is.False);
        Assert.That(body.simulated, Is.True);
    }

    [Test]
    public void PreviewSharkDivesBeforeSecondBreachAndRetriesOnce()
    {
        Call(recovery, "PreviewSharkOnNextEntry");
        Position(-3.1f);
        Assert.That((bool)Call(recovery, "TryEnter"), Is.True);
        var effects = root.GetComponentsInChildren<Renderer>();
        var shark = effects.Single(renderer => renderer.name == "Shark");
        var head = effects.Single(renderer => renderer.name == "Mika facial reaction");
        var breach = effects.Single(renderer => renderer.name == "Shark side-view breach");
        Call(recovery, "Advance", 1.38f); Call(recovery, "LateUpdate");
        Assert.That(breach.enabled, Is.True);
        Assert.That(breach.transform.position.y, Is.GreaterThan(head.transform.position.y + 2f));
        Assert.That(shark.enabled, Is.False);
        Assert.That(head.enabled, Is.True);
        Call(recovery, "Advance", 0.62f); Call(recovery, "LateUpdate");
        Assert.That(head.enabled, Is.False);
        Assert.That(breach.enabled, Is.True);
        Call(recovery, "Advance", 0.78f); Call(recovery, "LateUpdate");
        Assert.That(breach.enabled, Is.False);
        Assert.That(shark.enabled, Is.False);
        Assert.That(root.GetComponentsInChildren<LineRenderer>()
            .Any(renderer => renderer.name == "Shark bubble" && renderer.enabled), Is.True);
        Assert.That(Read<float>(recovery, "Fade"), Is.Zero);
        Assert.That(retries, Is.Zero);
        Call(cat, "SetPaused", true);
        Call(recovery, "Advance", 2f);
        Assert.That(retries, Is.Zero);
        Call(cat, "SetPaused", false);
        Call(recovery, "Advance", 1.30f); Call(recovery, "LateUpdate");
        Assert.That(shark.enabled, Is.False);
        Assert.That(root.GetComponentsInChildren<LineRenderer>()
            .Any(renderer => renderer.name == "Shark bubble" && renderer.enabled), Is.True);
        Call(recovery, "Advance", 0.73f); Call(recovery, "LateUpdate");
        Assert.That(shark.enabled, Is.True);
        Assert.That(shark.transform.localScale.x, Is.GreaterThan(3f));
        Call(recovery, "Advance", 0.11f); Call(recovery, "LateUpdate");
        Assert.That(Read<float>(recovery, "Fade"), Is.EqualTo(1f));
        Assert.That(retries, Is.Zero);
        Call(recovery, "Advance", 1f);
        Assert.That(retries, Is.EqualTo(1));
        Assert.That(shark.gameObject.activeInHierarchy, Is.False);
    }

    [TestCase(0, true)]
    [TestCase(1, false)]
    [TestCase(99, false)]
    public void ChosenRollDecidesTheSharkEncounter(int roll, bool shark)
    {
        RollSharksWith(new FixedRoll(roll));
        Assert.That(NextFallMeetsTheShark(), Is.EqualTo(shark));
    }

    [Test]
    public void SameSeedGivesTheSameSharkEncounters()
    {
        const int seed = 27, falls = 12;
        var expectedRolls = new System.Random(seed);
        var expected = Enumerable.Range(0, falls).Select(_ => expectedRolls.Next(100) == 0).ToArray();
        Assert.That(expected, Does.Contain(true), "The seed must include an encounter to prove anything.");
        RollSharksWith(new System.Random(seed));
        Assert.That(Enumerable.Range(0, falls).Select(_ => NextFallMeetsTheShark()).ToArray(), Is.EqualTo(expected));
    }

    [Test]
    public void NormalSharkChanceHasOneWinningRoll()
    {
        var roll = recovery.GetType().GetMethod("SharkRollHits", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(Enumerable.Range(0, 100).Count(i => (bool)roll.Invoke(null, new object[] { i })), Is.EqualTo(1));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void SplashBridgesOriginalFallToDescendingHeadTurnInBothDirections(bool faceLeft)
    {
        var renderer = new GameObject("Original falling drawing").AddComponent<SpriteRenderer>();
        renderer.transform.SetParent(player.transform, false);
        renderer.sprite = Resources.Load<GameObject>("MikaOriginal").GetComponent<SpriteRenderer>().sprite;
        renderer.flipX = faceLeft;
        recovery.GetType().GetField("originalRenderer", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(recovery, renderer);
        Position(-3.1f);
        Assert.That((bool)Call(recovery, "TryEnter"), Is.True);
        var impact = root.GetComponentsInChildren<SpriteRenderer>().Single(r => r.name == "Original fall through impact");
        var head = root.GetComponentsInChildren<SpriteRenderer>().Single(r => r.name == "Mika facial reaction");
        Assert.That(impact.enabled, Is.True, "Keep the real falling drawing at initial contact.");
        Assert.That(head.enabled, Is.False, "Reveal the head through the early splash instead of popping it in at contact.");

        Call(recovery, "Advance", 0.2f); Call(recovery, "LateUpdate");
        Assert.That(impact.enabled, Is.False);
        Assert.That(head.enabled, Is.True);
        Assert.That(head.flipX, Is.EqualTo(faceLeft));
        var initialDrawing = head.sprite;
        float initialHeight = head.transform.position.y;
        float surface = root.transform.TransformPoint(new Vector3(0, -3.25f)).y;
        Assert.That(head.bounds.max.y - surface, Is.LessThan(0.9f * root.transform.lossyScale.y),
            "The close-up must not expose a full airborne body above the water.");
        Call(recovery, "Advance", 0.5f); Call(recovery, "LateUpdate");
        Assert.That(head.sprite, Is.Not.EqualTo(initialDrawing), "The head should turn toward the viewer.");
        Assert.That(head.transform.position.y, Is.LessThan(initialHeight), "Mika must keep descending during the turn.");
        float inset = (float)recovery.GetType().GetField("ForegroundInset").GetRawConstantValue();
        float visualSurface = surface - inset * root.transform.lossyScale.y;
        Assert.That(head.sharedMaterial.GetFloat("_Surface"), Is.EqualTo(visualSurface).Within(0.001f),
            "The submersion mask must follow Mika into the visible river instead of clipping her at the far bank.");
        var ripple = root.GetComponentsInChildren<LineRenderer>().First(r => r.name == "Expanding surface ripple");
        Assert.That(ripple.GetPosition(0).y, Is.EqualTo(visualSurface).Within(0.001f),
            "Surface effects and Mika must share the foreground waterline.");
        float turningHeight = head.transform.position.y;
        Call(recovery, "Advance", 0.9f); Call(recovery, "LateUpdate");
        Assert.That(head.transform.position.y, Is.LessThan(turningHeight));
        Assert.That(head.bounds.max.y, Is.LessThan(visualSurface), "Even the ears should be under water before the fade.");
        Call(cat, "RespawnAt", checkpoint);
        Assert.That(renderer.enabled, Is.True, "Retry restores the original character drawing.");
    }
}
