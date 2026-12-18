using UnityEngine;

/// <summary>Plays an original upbeat arcade loop during gameplay.</summary>
public class BackgroundMusicController : MonoBehaviour
{
    private static BackgroundMusicController instance;
    private static AudioClip arcadeClip;
    private AudioSource source;

    public static void Play()
    {
        if (instance == null)
        {
            instance = FindFirstObjectByType<BackgroundMusicController>();
            if (instance == null)
                instance = new GameObject("EcoQuest Background Music").AddComponent<BackgroundMusicController>();
        }

        if (instance.source == null)
            instance.SetupSource();
        if (!instance.source.isPlaying)
            instance.source.Play();
    }

    public static void Stop()
    {
        if (instance == null) return;
        BackgroundMusicController oldInstance = instance;
        instance = null;
        Destroy(oldInstance.gameObject);
    }

    public static void Pause()
    {
        if (instance != null && instance.source != null && instance.source.isPlaying)
            instance.source.Pause();
    }

    public static void Resume()
    {
        if (instance != null && instance.source != null && !instance.source.isPlaying)
            instance.source.UnPause();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SetupSource();
    }

    void SetupSource()
    {
        if (arcadeClip == null)
            arcadeClip = CreateArcadeClip();

        source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.clip = arcadeClip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.55f;
    }

    static AudioClip CreateArcadeClip()
    {
        const int sampleRate = 22050;
        const float bpm = 116f;
        const int bars = 8;
        float beatDuration = 60f / bpm;
        float duration = beatDuration * 4f * bars;
        int sampleCount = Mathf.RoundToInt(sampleRate * duration);
        var samples = new float[sampleCount];

        float[] bassRoots = { 110f, 87.31f, 130.81f, 98f }; // Am, F, C, G
        float[][] chordNotes =
        {
            new[] { 220f, 261.63f, 329.63f },
            new[] { 174.61f, 220f, 261.63f },
            new[] { 261.63f, 329.63f, 392f },
            new[] { 196f, 246.94f, 293.66f }
        };
        float[][] melodies =
        {
            new[] { 659.25f, 0f, 880f, 0f, 783.99f, 0f, 659.25f, 523.25f },
            new[] { 698.46f, 0f, 880f, 0f, 783.99f, 0f, 698.46f, 587.33f },
            new[] { 783.99f, 0f, 987.77f, 0f, 880f, 0f, 783.99f, 659.25f },
            new[] { 783.99f, 0f, 987.77f, 0f, 880f, 0f, 783.99f, 587.33f }
        };
        uint noiseState = 0x6D2B79F5u;

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float beatPosition = time / beatDuration;
            int beatIndex = Mathf.FloorToInt(beatPosition);
            int beatInBar = beatIndex % 4;
            int chordIndex = (beatIndex / 4) % 4;
            float beatTime = (beatPosition - beatIndex) * beatDuration;

            float kick = 0f;
            if (beatTime < 0.24f)
            {
                float envelope = Mathf.Exp(-15f * beatTime);
                float phase = 2f * Mathf.PI * (52f * beatTime + 8f * beatTime * beatTime);
                kick = Mathf.Sin(phase) * envelope * 0.52f;
            }

            float snare = 0f;
            if ((beatInBar == 1 || beatInBar == 3) && beatTime < 0.18f)
            {
                noiseState = NextNoise(noiseState);
                float noise = (noiseState & 0xFFFFu) / 32767.5f - 1f;
                snare = noise * Mathf.Exp(-24f * beatTime) * 0.18f;
                snare += Mathf.Sin(2f * Mathf.PI * 185f * beatTime) * Mathf.Exp(-18f * beatTime) * 0.12f;
            }

            float eighthDuration = beatDuration * 0.5f;
            float eighthPosition = time / eighthDuration;
            int eighthIndex = Mathf.FloorToInt(eighthPosition);
            float eighthTime = (eighthPosition - eighthIndex) * eighthDuration;
            float hat = 0f;
            if (eighthTime < 0.045f)
            {
                noiseState = NextNoise(noiseState);
                float noise = (noiseState & 0xFFFFu) / 32767.5f - 1f;
                float accent = eighthIndex % 2 == 0 ? 1f : 0.65f;
                hat = noise * Mathf.Exp(-85f * eighthTime) * 0.045f * accent;
            }

            float root = bassRoots[chordIndex];
            float bassFrequency = root * (beatInBar == 2 ? 1.5f : 1f);
            float bassEnvelope = 0.35f + 0.65f * Mathf.Exp(-3.5f * beatTime);
            float bass = Mathf.Sin(2f * Mathf.PI * bassFrequency * time) * bassEnvelope * 0.22f;

            float stab = 0f;
            if (eighthIndex % 2 == 1 && eighthTime < 0.2f)
            {
                for (int note = 0; note < chordNotes[chordIndex].Length; note++)
                    stab += Mathf.Sin(2f * Mathf.PI * chordNotes[chordIndex][note] * time) * 0.035f;
                stab *= Mathf.Exp(-12f * eighthTime);
            }

            float leadFrequency = melodies[chordIndex][eighthIndex % 8];
            float lead = 0f;
            if (leadFrequency > 0f)
            {
                float envelope = Mathf.Exp(-7f * eighthTime) * Mathf.Clamp01(eighthTime / 0.015f);
                lead = (Mathf.Sin(2f * Mathf.PI * leadFrequency * time)
                    + 0.28f * Mathf.Sin(2f * Mathf.PI * leadFrequency * 2f * time)) * envelope * 0.13f;
            }

            float fadeIn = Mathf.Clamp01(time / 0.02f);
            float fadeOut = Mathf.Clamp01((duration - time) / 0.03f);
            samples[i] = (kick + snare + hat + bass + stab + lead) * fadeIn * fadeOut;
        }

        AudioClip clip = AudioClip.Create("EcoQuest Urban Arcade Loop", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    static uint NextNoise(uint state)
    {
        state ^= state << 13;
        state ^= state >> 17;
        state ^= state << 5;
        return state;
    }
}
