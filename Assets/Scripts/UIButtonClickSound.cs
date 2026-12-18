using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays a short UI click without requiring a separate audio asset.</summary>
public static class UIButtonClickSound
{
    private static AudioClip clickClip;
    private static AudioSource audioSource;

    public static void AddTo(Button button)
    {
        if (button != null)
            button.onClick.AddListener(Play);
    }

    private static void Play()
    {
        if (clickClip == null)
            clickClip = CreateClickClip();

        if (audioSource == null)
        {
            var soundObject = new GameObject("UI Click Sound");
            Object.DontDestroyOnLoad(soundObject);
            audioSource = soundObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 0.25f;
        }

        audioSource.PlayOneShot(clickClip);
    }

    private static AudioClip CreateClickClip()
    {
        const int sampleRate = 44100;
        const float duration = 0.09f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float envelope = Mathf.Exp(-38f * time);
            float tone = Mathf.Sin(2f * Mathf.PI * 1180f * time) * 0.7f
                + Mathf.Sin(2f * Mathf.PI * 760f * time) * 0.3f;
            samples[i] = tone * envelope * 0.28f;
        }

        var clip = AudioClip.Create("EcoQuest UI Click", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
