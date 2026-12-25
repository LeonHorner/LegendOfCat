using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using System.Reflection;
using Unity.Collections;

public class StompCombatTests
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    Type type;
    object combat;
    object Call(string name, params object[] args) => type.GetMethod(name).Invoke(combat, args);
    T Read<T>(string name) => (T)type.GetProperty(name).GetValue(combat);
    [SetUp]
    public void SetUp()
    {
        type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("StompCombat")).First(t => t != null);
        combat = Activator.CreateInstance(type);
    }
    [Test]
    public void OnlyRecoveryAllowsOneTopHitPerCycle()
    {
        Assert.That(Call("TryStomp", true), Is.False);
        Call("Advance", 1.2f); Assert.That(Read<object>("Phase").ToString(), Is.EqualTo("Attack"));
        Assert.That(Call("TryStomp", true), Is.False);
        Call("Advance", .35f);
        Assert.That(Call("TryStomp", false), Is.False);
        Assert.That(Call("TryStomp", true), Is.True);
        Assert.That(Read<int>("BossHealth"), Is.EqualTo(2));
        Assert.That(Call("TryStomp", true), Is.False);
    }
    [Test]
    public void DamageProtectionExpiresAndRetryRestoresEverything()
    {
        Assert.That(Call("TryDamage"), Is.True);
        Assert.That(Call("TryDamage"), Is.False);
        Call("Advance", 1.26f);
        Assert.That(Call("TryDamage"), Is.True);
        Call("Advance", 1.26f); Call("TryDamage");
        Assert.That(Read<bool>("Finished"), Is.True);
        Call("Reset");
        Assert.That(Read<int>("PlayerHealth"), Is.EqualTo(3));
        Assert.That(Read<int>("BossHealth"), Is.EqualTo(3));
        Assert.That(Read<float>("Invulnerability"), Is.Zero);
        Assert.That(Read<float>("PhaseTime"), Is.Zero);
        Assert.That(Read<bool>("Finished"), Is.False);
    }
    [Test]
    public void BossDefeatDisablesFurtherDamageAndHits()
    {
        for (int i = 0; i < 3; i++) { Call("Advance", 1.551f); Assert.That(Call("TryStomp", true), Is.True); }
        Assert.That(Read<bool>("Finished"), Is.True);
        Assert.That(Call("TryDamage"), Is.False);
        Assert.That(Call("TryStomp", true), Is.False);
    }
    [TestCase(0, 3, 0, 0, true)]
    [TestCase(0, 0, 0, 3, false)]
    [TestCase(2, 1, 0, 1, false)]
    [TestCase(3, 3, 3, 0, false)]
    public void SweptFeetRejectSideUndersideAndMisses(float x0, float y0, float x1, float y1, bool expected)
    {
        Assert.That(Call("CrossedHead", new Vector2(x0, y0), new Vector2(x1, y1),
            Vector2.one * .45f, new Rect(-.85f, 0, 1.7f, 1.35f)), Is.EqualTo(expected));
    }
    [Test]
    public void AutomaticBounceIgnoresReleasedJumpAndResetClearsIt()
    {
        var motionType = type.Assembly.GetType("CatMotion");
        var motion = Activator.CreateInstance(motionType);
        motionType.GetMethod("Launch").Invoke(motion, new object[] { new Vector2(0, 10) });
        var velocity = (Vector2)motionType.GetMethod("Step").Invoke(motion, new object[] { .02f, false, new Vector2(0, 10) });
        Assert.That(velocity.y, Is.EqualTo(9.4f).Within(.001f));
        motionType.GetMethod("Reset").Invoke(motion, null);
        velocity = (Vector2)motionType.GetMethod("Step").Invoke(motion, new object[] { .02f, false, new Vector2(0, 10) });
        Assert.That(velocity.y, Is.LessThan(5));
    }
    [Test]
    public void RetryAndRestartRestoreArenaAndUnpausePhysics()
    {
        var root = new GameObject("Stomp lifecycle test");
        try
        {
            var arenaType = type.Assembly.GetType("StompArena");
            var arena = root.AddComponent(arenaType);
            arenaType.GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(arena, null);
            var state = arenaType.GetField("Combat").GetValue(arena);
            var cat = (Component)arenaType.GetProperty("Cat").GetValue(arena);
            cat.GetType().GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(cat, null);
            var input = cat.GetComponent(type.Assembly.GetType("CatInput"));
            input.GetType().GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(input, null);
            type.GetMethod("TryDamage").Invoke(state, null);
            arenaType.GetMethod("TogglePause").Invoke(arena, null);
            Assert.That(cat.GetComponent<Rigidbody2D>().simulated, Is.False);
            arenaType.GetMethod("Retry").Invoke(arena, null);
            Assert.That(cat.GetComponent<Rigidbody2D>().simulated, Is.True);
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(3));
            Assert.That(cat.GetComponent<Rigidbody2D>().linearVelocity, Is.EqualTo(Vector2.zero));
            arenaType.GetMethod("Restart").Invoke(arena, null);
            Assert.That(cat.transform.localPosition.x, Is.EqualTo(-4).Within(.001));
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
    [TestCase(-1.1f, 7f)]
    [TestCase(1.1f, -7f)]
    [TestCase(0f, 0f)]
    public void DamageHopPreservesHorizontalMotionAndProtectionPulses(float x, float expectedVelocity)
    {
        var root = new GameObject("Stomp damage test");
        try
        {
            var arenaType = type.Assembly.GetType("StompArena");
            var arena = root.AddComponent(arenaType);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            arenaType.GetMethod("Awake", flags).Invoke(arena, null);
            var cat = (Component)arenaType.GetProperty("Cat").GetValue(arena);
            cat.GetType().GetMethod("Awake", flags).Invoke(cat, null);
            var input = cat.GetComponent(type.Assembly.GetType("CatInput"));
            input.GetType().GetMethod("Awake", flags).Invoke(input, null);
            var body = cat.GetComponent<Rigidbody2D>();
            var start = new Vector2(x, .5f);
            body.position = start;
            body.linearVelocity = new Vector2(expectedVelocity, -2);
            arenaType.GetField("previous", flags).SetValue(arena, start);
            var fixedStep = arenaType.GetMethod("FixedUpdate", flags);
            var present = arenaType.GetMethod("Present", flags);
            var state = arenaType.GetField("Combat").GetValue(arena);
            fixedStep.Invoke(arena, null);
            Assert.That(body.position, Is.EqualTo(start));
            Assert.That(body.linearVelocity, Is.EqualTo(new Vector2(expectedVelocity, 7)));
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(2));
            var burst = (Transform)arenaType.GetField("damageBurst", flags).GetValue(arena);
            Vector3 contact = burst.localPosition;
            float burstBefore = (float)arenaType.GetField("burstTime", flags).GetValue(arena);
            Assert.That(burst.gameObject.activeSelf, Is.True);
            Assert.That(arenaType.GetField("flash", flags).GetValue(arena), Is.EqualTo(0));
            Assert.That(arenaType.GetField("enemyHeadFlashTime", flags).GetValue(arena), Is.EqualTo(0));
            var audio = cat.GetComponent<AudioSource>();
            Assert.That(audio.clip, Is.Not.Null);
            Assert.That(audio.clip.name, Is.EqualTo("StompDamageVoice"));
            Assert.That(audio.clip.length, Is.EqualTo(.9f).Within(.005f));
            Assert.That(audio.playOnAwake || audio.loop, Is.False);
            Assert.That(audio.spatialBlend, Is.Zero);
            body.linearVelocity = Vector2.zero;
            fixedStep.Invoke(arena, null);
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero), "Protected contact must not launch again");
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(2));
            Assert.That(burst.localPosition, Is.EqualTo(contact), "The star stays at the original contact");
            Assert.That((float)arenaType.GetField("burstTime", flags).GetValue(arena), Is.LessThan(burstBefore));
            var sprite = cat.GetComponentInChildren<SpriteRenderer>();
            float initialAlpha = ((Color)arenaType.GetField("playerColor", flags).GetValue(arena)).a;
            type.GetMethod("Advance").Invoke(state, new object[] { .125f - 2 * Time.fixedDeltaTime });
            present.Invoke(arena, null);
            Assert.That(sprite.color.a, Is.EqualTo(initialAlpha * .5f).Within(.002f));
            arenaType.GetMethod("TogglePause").Invoke(arena, null);
            float remaining = (float)type.GetProperty("Invulnerability").GetValue(state);
            float alpha = sprite.color.a;
            float targetX = (float)type.GetProperty("TargetX").GetValue(state);
            float burstPaused = (float)arenaType.GetField("burstTime", flags).GetValue(arena);
            fixedStep.Invoke(arena, null);
            Assert.That(type.GetProperty("Invulnerability").GetValue(state), Is.EqualTo(remaining));
            Assert.That(sprite.color.a, Is.EqualTo(alpha));
            Assert.That(arenaType.GetField("burstTime", flags).GetValue(arena), Is.EqualTo(burstPaused));
            Assert.That(type.GetProperty("TargetX").GetValue(state), Is.EqualTo(targetX));
            arenaType.GetMethod("Retry").Invoke(arena, null);
            Assert.That(sprite.color.a, Is.EqualTo(initialAlpha));
            Assert.That(burst.gameObject.activeSelf, Is.False);
            Assert.That(audio.isPlaying, Is.False);
            Assert.That(type.GetProperty("Invulnerability").GetValue(state), Is.EqualTo(0));
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    [Test]
    public void ProtectionLastsTheFullLegacyDuration()
    {
        Call("TryDamage");
        Call("Advance", 1.249f);
        Assert.That(Call("TryDamage"), Is.False);
        Call("Advance", .002f);
        Assert.That(Call("TryDamage"), Is.True);
    }
    [TestCase(-1f)]
    [TestCase(1f)]
    public void DamageHopKeepsHeldRunDirectionAndIgnoresJumpRelease(float direction)
    {
        var motionType = type.Assembly.GetType("CatMotion");
        var motion = Activator.CreateInstance(motionType);
        var velocity = new Vector2(direction * 7, 7);
        motionType.GetMethod("SetMove").Invoke(motion, new object[] { direction });
        motionType.GetMethod("Launch").Invoke(motion, new object[] { velocity });
        velocity = (Vector2)motionType.GetMethod("Step").Invoke(motion, new object[] { .02f, false, velocity });
        Assert.That(velocity.x, Is.EqualTo(direction * 7).Within(.001f));
        Assert.That(velocity.y, Is.EqualTo(6.4f).Within(.001f));
        motionType.GetMethod("Reset").Invoke(motion, null);
        velocity = (Vector2)motionType.GetMethod("Step").Invoke(motion, new object[] { .02f, false, Vector2.zero });
        Assert.That(velocity.x, Is.Zero);
    }

    [Test]
    public void TargetKeepsMovingThroughoutRecoveryAndResetsOnRetry()
    {
        Call("Advance", 1.56f);
        float before = Read<float>("TargetX");
        Assert.That(Read<object>("Phase").ToString(), Is.EqualTo("Recovery"));
        Call("Advance", .3f);
        Assert.That(Read<float>("TargetX"), Is.GreaterThan(before));
        Call("TryStomp", true);
        Assert.That(Read<float>("TargetX"), Is.GreaterThan(before), "A hit must not teleport the target");
        Call("Reset");
        Assert.That(Read<float>("TargetX"), Is.Zero);
    }
    [Test]
    public void MovingHeadCrossingUsesRelativeMotion()
    {
        // Stationary player's descending feet; target moves under the landing.
        var before = new Vector2(1.4f, 2.5f) - new Vector2(0, 0);
        var after = new Vector2(1.4f, 1.5f) - new Vector2(1, 0);
        Assert.That(Call("CrossedHead", before, after, Vector2.one * .45f,
            new Rect(-.85f, 0, 1.7f, 1.35f)), Is.True);
    }

    [Test]
    public void TargetMotionIsBoundedAndContinuousAcrossTurns()
    {
        float previousX = 0;
        for (int i = 0; i < 600; i++)
        {
            Call("Advance", .02f);
            float x = Read<float>("TargetX");
            Assert.That(x, Is.InRange(-2f, 2f));
            Assert.That(Mathf.Abs(x - previousX), Is.LessThanOrEqualTo(.0241f));
            previousX = x;
        }
    }
    [Test]
    public void SignalsFollowTheExactAttackAndRecoveryState()
    {
        var root = new GameObject("Stomp signal state test");
        try
        {
            var arenaType = type.Assembly.GetType("StompArena");
            var arena = root.AddComponent(arenaType);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            arenaType.GetMethod("Awake", flags).Invoke(arena, null);
            var cat = (Component)arenaType.GetProperty("Cat").GetValue(arena);
            cat.GetType().GetMethod("Awake", flags).Invoke(cat, null);
            var input = cat.GetComponent(type.Assembly.GetType("CatInput"));
            input.GetType().GetMethod("Awake", flags).Invoke(input, null);
            var state = arenaType.GetField("Combat").GetValue(arena);
            var present = arenaType.GetMethod("Present", flags);
            var arrows = (SpriteRenderer[])arenaType.GetField("headArrows", flags).GetValue(arena);
            var locks = (SpriteRenderer[])arenaType.GetField("headLocks", flags).GetValue(arena);
            var marks = (SpriteRenderer[])arenaType.GetField("attackMarks", flags).GetValue(arena);
            Assert.That(locks.All(r => r.enabled), Is.True);
            Assert.That(arrows.Any(r => r.enabled) || marks.Any(r => r.enabled), Is.False);
            type.GetMethod("Advance").Invoke(state, new object[] { 1.2f });
            present.Invoke(arena, null);
            Assert.That(marks.All(r => r.enabled), Is.True);
            foreach (var mark in marks)
            {
                float half = mark.transform.localScale.y * .5f;
                Assert.That(mark.transform.localPosition.y - half, Is.GreaterThanOrEqualTo(0));
                Assert.That(mark.transform.localPosition.y + half, Is.LessThanOrEqualTo(.35f));
            }
            type.GetMethod("Advance").Invoke(state, new object[] { .351f });
            present.Invoke(arena, null);
            Assert.That(arrows.All(r => r.enabled), Is.True);
            Assert.That(locks.Any(r => r.enabled) || marks.Any(r => r.enabled), Is.False);
            arenaType.GetMethod("Retry").Invoke(arena, null);
            Assert.That(locks.All(r => r.enabled), Is.True);
            Assert.That(arrows.Any(r => r.enabled), Is.False);
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    [TestCase(true, false, false)]
    [TestCase(false, false, false)]
    [TestCase(true, true, false)]
    [TestCase(false, true, false)]
    [TestCase(true, true, true)]
    [TestCase(false, true, true)]
    public void AcceptedHitsHaveDistinctFeedbackAndTerminalEffectsFinish(bool enemyHit, bool finalHit, bool restart)
    {
        var root = new GameObject("Distinct hit feedback test");
        try
        {
            var arenaType = type.Assembly.GetType("StompArena");
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var arena = root.AddComponent(arenaType);
            arenaType.GetMethod("Awake", flags).Invoke(arena, null);
            var cat = (Component)arenaType.GetProperty("Cat").GetValue(arena);
            cat.GetType().GetMethod("Awake", flags).Invoke(cat, null);
            var input = cat.GetComponent(type.Assembly.GetType("CatInput"));
            input.GetType().GetMethod("Awake", flags).Invoke(input, null);
            var state = arenaType.GetField("Combat").GetValue(arena);
            Action<float> advance = dt => type.GetMethod("Advance").Invoke(state, new object[] { dt });
            if (finalHit)
            {
                for (int i = 0; i < 2; i++)
                {
                    if (enemyHit) { advance(1.56f); type.GetMethod("TryStomp").Invoke(state, new object[] { true }); }
                    else { type.GetMethod("TryDamage").Invoke(state, null); advance(1.26f); }
                }
                if (!enemyHit) advance(1f);
            }
            if (enemyHit) advance(1.56f);
            float targetX = (float)type.GetProperty("TargetX").GetValue(state);
            var body = cat.GetComponent<Rigidbody2D>();
            body.position = new Vector2(targetX, 1.7f);
            body.linearVelocity = new Vector2(0, -2);
            arenaType.GetField("previous", flags).SetValue(arena, new Vector2(targetX, 2));
            arenaType.GetField("previousTargetX", flags).SetValue(arena, targetX);
            var fixedStep = arenaType.GetMethod("FixedUpdate", flags);
            fixedStep.Invoke(arena, null);
            var ring = (MeshRenderer)arenaType.GetField("impact", flags).GetValue(arena);
            var headFlash = (SpriteRenderer)arenaType.GetField("enemyHeadFlash", flags).GetValue(arena);
            var burst = (Transform)arenaType.GetField("damageBurst", flags).GetValue(arena);
            Assert.That(ring.enabled, Is.EqualTo(enemyHit));
            Assert.That(headFlash.enabled, Is.EqualTo(enemyHit));
            Assert.That(burst.gameObject.activeSelf, Is.EqualTo(!enemyHit));
            Assert.That(type.GetProperty("BossHealth").GetValue(state), Is.EqualTo(enemyHit ? finalHit ? 0 : 2 : 3));
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(enemyHit ? 3 : finalHit ? 0 : 2));
            Vector3 ringPosition = ring.transform.localPosition;
            float ringTime = (float)arenaType.GetField("flash", flags).GetValue(arena);
            if (!finalHit)
            {
                arenaType.GetMethod("TogglePause").Invoke(arena, null);
                fixedStep.Invoke(arena, null);
                Assert.That(arenaType.GetField("flash", flags).GetValue(arena), Is.EqualTo(ringTime));
                arenaType.GetMethod("TogglePause").Invoke(arena, null);
            }
            for (int i = 0; i < 12; i++)
            {
                // Move away to inspect decay without introducing a second contact.
                body.position = new Vector2(-5, 3);
                fixedStep.Invoke(arena, null);
            }
            Assert.That(ring.transform.localPosition, Is.EqualTo(ringPosition));
            Assert.That(ring.enabled || headFlash.enabled || burst.gameObject.activeSelf, Is.False);
            arenaType.GetMethod(restart ? "Restart" : "Retry").Invoke(arena, null);
            Assert.That(ring.enabled || headFlash.enabled || burst.gameObject.activeSelf, Is.False);
            Assert.That(type.GetProperty("Finished").GetValue(state), Is.False);
            Assert.That(type.GetProperty("BossHealth").GetValue(state), Is.EqualTo(3));
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(3));
            Assert.That(body.simulated, Is.True);
            Assert.That(body.position, Is.EqualTo(new Vector2(-4, .5f)));
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(cat.GetComponent<AudioSource>().isPlaying, Is.False);
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }

    [TestCase(0f, 0f, true)]
    [TestCase(1.24f, -7f, true)]
    [TestCase(-1.24f, 7f, true)]
    [TestCase(1.24f, 7f, true)]
    [TestCase(-1.24f, -7f, true)]
    [TestCase(0f, 35f, true)]
    [TestCase(1.34f, 0f, false)]
    [TestCase(-1.34f, 0f, false)]
    public void PhysicsStompUsesMovingHeadContact(float offset, float velocityX, bool hit)
    {
        var priorSimulation = Physics2D.simulationMode;
        Physics2D.simulationMode = SimulationMode2D.Script;
        var root = new GameObject("Physics arena");
        try
        {
            var arenaType = type.Assembly.GetType("StompArena");
            var arena = root.AddComponent(arenaType);
            arenaType.GetMethod("Awake", Private).Invoke(arena, null);
            var cat = (Component)arenaType.GetProperty("Cat").GetValue(arena);
            cat.GetType().GetMethod("Awake", Private).Invoke(cat, null);
            var input = cat.GetComponent(type.Assembly.GetType("CatInput"));
            input.GetType().GetMethod("Awake", Private).Invoke(input, null);
            var state = arenaType.GetField("Combat").GetValue(arena);
            type.GetMethod("Advance").Invoke(state, new object[] { 1.56f });
            var body = cat.GetComponent<Rigidbody2D>();
            body.interpolation = RigidbodyInterpolation2D.None;
            float targetNow = (float)type.GetProperty("TargetX").GetValue(state);
            // Store a real preceding patrol sample, then simulate a fast descending crossing.
            arenaType.GetField("previousTargetX", Private).SetValue(arena, targetNow);
            var before = new Vector2(targetNow + offset, 1.86f);
            body.position = before;
            body.linearVelocity = new Vector2(velocityX, -8);
            arenaType.GetField("previous", Private).SetValue(arena, before);
            type.GetMethod("Advance").Invoke(state, new object[] { Time.fixedDeltaTime });
            float targetAfter = (float)type.GetProperty("TargetX").GetValue(state);
            Assert.That(targetAfter, Is.GreaterThan(targetNow));
            Physics2D.SyncTransforms();
            Physics2D.Simulate(Time.fixedDeltaTime);
            var simulated = body.position;
            Assert.That(simulated.y, Is.LessThan(1.8f));
            float fraction = (before.y - 1.8f) / (before.y - simulated.y);
            float targetContact = Mathf.Lerp(targetNow, targetAfter, fraction);
            float expectedX = Mathf.Clamp(Mathf.Lerp(before.x, simulated.x, fraction), targetContact - .85f, targetContact + .85f);
            arenaType.GetMethod("FixedUpdate", Private).Invoke(arena, null);
            Assert.That(type.GetProperty("BossHealth").GetValue(state), Is.EqualTo(hit ? 2 : 3));
            Assert.That(body.position.x, Is.EqualTo(simulated.x).Within(.0001f), "No horizontal correction or teleport");
            if (!hit) return;
            Assert.That(type.GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(3));
            Assert.That(type.GetProperty("Phase").GetValue(state).ToString(), Is.EqualTo("Anticipation"));
            Assert.That(body.position.y, Is.EqualTo(1.82f).Within(.0001f));
            Assert.That(body.linearVelocity, Is.EqualTo(new Vector2(velocityX, 10)));
            var ring = (MeshRenderer)arenaType.GetField("impact", Private).GetValue(arena);
            Assert.That(ring.transform.localPosition.x, Is.EqualTo(expectedX).Within(.0001f));
            Assert.That(ring.transform.localPosition.y, Is.EqualTo(1.35f));
            foreach (string marker in new[] { "head", "enemyHeadFlash" })
            {
                var edge = (SpriteRenderer)arenaType.GetField(marker, Private).GetValue(arena);
                Assert.That(edge.bounds.max.y, Is.EqualTo(1.35f).Within(.0001f));
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
            Physics2D.simulationMode = priorSimulation;
        }
    }

    [UnityTest]
    public IEnumerator DamageAudioPausesResumesAndProtectedContactDoesNotRestartIt()
    {
        yield return new EnterPlayMode();
        var arenaType = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("StompArena")).First(t => t != null);
        var root = new GameObject("Stomp audio regression");
        var arena = (Behaviour)root.AddComponent(arenaType);
        arena.enabled = false;
        var cat = (Behaviour)arenaType.GetProperty("Cat").GetValue(arena);
        cat.enabled = false;
        ((Behaviour)cat.GetComponent(cat.GetType().Assembly.GetType("CatInput"))).enabled = false;
        var body = cat.GetComponent<Rigidbody2D>();
        var audio = cat.GetComponent<AudioSource>();
        var fixedStep = arenaType.GetMethod("FixedUpdate", Private);
        var state = arenaType.GetField("Combat").GetValue(arena);
        int priorCaptureRate = Time.captureFramerate;
        bool recording = false;
        try
        {
            // Render the real mixer explicitly: CI has no physical audio clock/device.
            Time.captureFramerate = 50;
            Assert.That(AudioSettings.speakerMode, Is.EqualTo(AudioSpeakerMode.Stereo));
            recording = AudioRenderer.Start();
            Assert.That(recording, Is.True, "The test requires Unity's offline audio renderer");
            body.position = new Vector2(0, .5f);
            arenaType.GetField("previous", Private).SetValue(arena, body.position);
            fixedStep.Invoke(arena, null);
            body.simulated = false;
            float energy = 0;
            for (int i = 0; i < 3; i++) { yield return null; energy += RenderAudioEnergy(); }
            Assert.That(audio.isPlaying, Is.True);
            Assert.That(energy, Is.GreaterThan(0), "Accepted damage must produce actual mixed voice samples");
            int sample = audio.timeSamples;
            float burst = (float)arenaType.GetField("burstTime", Private).GetValue(arena);
            fixedStep.Invoke(arena, null);
            Assert.That(audio.timeSamples, Is.GreaterThanOrEqualTo(sample), "Protected contact must not rewind the clip");
            for (int i = 0; i < 3; i++) { yield return null; RenderAudioEnergy(); }
            Assert.That(audio.timeSamples, Is.GreaterThan(sample), "Protected contact must preserve playback progress");
            Assert.That((float)arenaType.GetField("burstTime", Private).GetValue(arena), Is.LessThan(burst));
            Assert.That(state.GetType().GetProperty("PlayerHealth").GetValue(state), Is.EqualTo(2));
            arenaType.GetMethod("TogglePause").Invoke(arena, null);
            sample = audio.timeSamples;
            fixedStep.Invoke(arena, null);
            for (int i = 0; i < 3; i++) { yield return null; RenderAudioEnergy(); }
            Assert.That(audio.isPlaying, Is.False);
            Assert.That(audio.timeSamples, Is.EqualTo(sample));
            arenaType.GetMethod("TogglePause").Invoke(arena, null);
            energy = 0;
            for (int i = 0; i < 3; i++) { yield return null; energy += RenderAudioEnergy(); }
            Assert.That(audio.isPlaying, Is.True);
            Assert.That(audio.timeSamples, Is.GreaterThan(sample));
            Assert.That(energy, Is.GreaterThan(0), "Resume must restore actual voice output");
            arenaType.GetMethod("Restart").Invoke(arena, null);
            Assert.That(audio.isPlaying, Is.False);
            Assert.That(body.simulated, Is.True);
        }
        finally
        {
            if (recording) AudioRenderer.Stop();
            Time.captureFramerate = priorCaptureRate;
            UnityEngine.Object.Destroy(root);
        }
        yield return new ExitPlayMode();
    }

    static float RenderAudioEnergy()
    {
        using (var samples = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * 2, Allocator.Temp))
        {
            Assert.That(AudioRenderer.Render(samples), Is.True);
            float energy = 0;
            for (int i = 0; i < samples.Length; i++) energy += samples[i] * samples[i];
            return energy;
        }
    }
}
