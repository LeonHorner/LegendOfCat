using UnityEngine;

// Four level-owned voices; wind and sparse birds are environmental, never driven by movement.
[DefaultExecutionOrder(100)]
public sealed class GoldenRiverAudio : MonoBehaviour
{
    public const float RiverFadeStartHeight = 1.5f;
    public const float RiverSilentHeight = 6.5f;
    public const float RiverValleyVolume = .14f;

    // Chooses clips and pauses. The game keeps this unseeded source; tests supply a seeded one.
    public System.Random Variation { get; set; } = new System.Random();

    MovementCourse course;
    AudioSource river, wind, birds, landmark;
    AudioClip checkpoint, finish;
    AudioClip[] gusts, birdClips;
    int previousCheckpoint, previousGust, previousBird;
    float windWait, gustAge = -1;
    float birdWait, birdAge = -1;
    bool wasPaused, finished;

    public void Initialize(MovementCourse owner)
    {
        course = owner;
        river = Source("River ambience", RiverValleyVolume);
        river.clip = Resources.Load<AudioClip>("GoldenRiverAudio/river-loop");
        river.loop = true;
        wind = Source("Passing wind", .4f);
        birds = Source("Distant birds", .24f);
        landmark = Source("Checkpoint sound", .7f);
        gusts = new[] { Resources.Load<AudioClip>("GoldenRiverAudio/wind-01"),
            Resources.Load<AudioClip>("GoldenRiverAudio/wind-02"),
            Resources.Load<AudioClip>("GoldenRiverAudio/wind-03"),
            Resources.Load<AudioClip>("GoldenRiverAudio/wind-04") };
        birdClips = new[] { Resources.Load<AudioClip>("GoldenRiverAudio/bird-01"),
            Resources.Load<AudioClip>("GoldenRiverAudio/bird-02"),
            Resources.Load<AudioClip>("GoldenRiverAudio/bird-03"),
            Resources.Load<AudioClip>("GoldenRiverAudio/bird-04") };
        checkpoint = Resources.Load<AudioClip>("GoldenRiverAudio/checkpoint");
        finish = Resources.Load<AudioClip>("GoldenRiverAudio/finish");
        course.Run.ResetTransientState += ResetSounds;
        course.ExitReached += Finish;
        ResetSounds();
    }
    AudioSource Source(string label, float volume)
    {
        var child = new GameObject(label);
        child.transform.SetParent(transform, false);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.volume = volume;
        return source;
    }
    public static float RiverVolumeForHeight(float height) =>
        Mathf.SmoothStep(RiverValleyVolume, 0f, Mathf.InverseLerp(RiverFadeStartHeight, RiverSilentHeight, height));

    void ResetSounds()
    {
        StopSources();
        previousCheckpoint = course.Run.Checkpoint;
        wasPaused = finished = false;
        previousGust = previousBird = -1;
        gustAge = birdAge = -1;
        windWait = 4;
        birdWait = 6;
        UpdateElevationMix();
        if (isActiveAndEnabled && Application.isPlaying && river.clip) river.Play();
    }
    void Finish()
    {
        finished = true;
        if (river) river.Stop();
        if (wind) wind.Stop();
        if (birds) birds.Stop();
        if (landmark)
        {
            landmark.Stop();
            if (finish && Application.isPlaying)
            {
                landmark.clip = finish;
                landmark.volume = .72f;
                landmark.Play();
            }
        }
    }
    public void SynchronizePause()
    {
        if (!course) return;
        bool paused = course.Run.Paused;
        if (paused != wasPaused)
        {
            foreach (var source in new[] { river, wind, birds, landmark })
            {
                if (!source) continue;
                if (paused) source.Pause(); else source.UnPause();
            }
            wasPaused = paused;
        }
    }
    void UpdateElevationMix()
    {
        if (!course || !course.Cat || !river || !birds) return;
        float height = course.transform.InverseTransformPoint(course.Cat.transform.position).y;
        river.volume = RiverVolumeForHeight(height);
        // As Mika climbs out of sight of the river, open-air bird calls become slightly clearer.
        birds.volume = Mathf.Lerp(.20f, .32f, Mathf.InverseLerp(RiverFadeStartHeight, RiverSilentHeight, height));
    }
    void LateUpdate()
    {
        if (!course) return;
        SynchronizePause();
        if (course.Run.Paused || finished) return;
        if (course.Run.Checkpoint > previousCheckpoint && checkpoint && Application.isPlaying)
        {
            landmark.Stop(); landmark.clip = checkpoint; landmark.volume = .7f; landmark.Play();
        }
        previousCheckpoint = course.Run.Checkpoint;
        UpdateElevationMix();
        AdvanceAmbience(Time.deltaTime);
    }
    void AdvanceAmbience(float deltaSeconds)
    {
        if (course.Run.Paused || finished || !isActiveAndEnabled) return;
        AdvanceWind(deltaSeconds);
        AdvanceBirds(deltaSeconds);
    }
    void AdvanceWind(float deltaSeconds)
    {
        if (gustAge >= 0)
        {
            gustAge += deltaSeconds;
            if (gustAge >= wind.clip.length)
            {
                wind.Stop(); gustAge = -1;
                windWait = 10 + (float)Variation.NextDouble() * 14;
            }
            return;
        }
        windWait -= deltaSeconds;
        if (windWait > 0) return;
        int selected = Variation.Next(previousGust < 0 ? gusts.Length : gusts.Length - 1);
        if (previousGust >= 0 && selected >= previousGust) selected++;
        previousGust = selected;
        wind.clip = gusts[selected];
        if (!wind.clip) { windWait = 8; return; }
        gustAge = 0;
        if (Application.isPlaying) wind.Play();
    }
    void AdvanceBirds(float deltaSeconds)
    {
        if (birdClips == null || birdClips.Length == 0 || !birds) return;
        if (birdAge >= 0)
        {
            birdAge += deltaSeconds;
            if (birdAge >= birds.clip.length)
            {
                birds.Stop(); birdAge = -1;
                birdWait = 10 + (float)Variation.NextDouble() * 10;
            }
            return;
        }
        birdWait -= deltaSeconds;
        if (birdWait > 0) return;
        int selected = Variation.Next(previousBird < 0 ? birdClips.Length : birdClips.Length - 1);
        if (previousBird >= 0 && selected >= previousBird) selected++;
        previousBird = selected;
        birds.clip = birdClips[selected];
        if (!birds.clip) { birdWait = 12; return; }
        birdAge = 0;
        if (Application.isPlaying) birds.Play();
    }
    void StopSources()
    {
        if (river) river.Stop();
        if (wind) wind.Stop();
        if (birds) birds.Stop();
        if (landmark) landmark.Stop();
    }
    void OnDisable() => StopSources();
    void OnDestroy()
    {
        if (!course) return;
        course.Run.ResetTransientState -= ResetSounds;
        course.ExitReached -= Finish;
    }
}
