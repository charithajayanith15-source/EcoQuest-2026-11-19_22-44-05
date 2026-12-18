using UnityEngine;

/// <summary>Creates and plays a short pickup chime without requiring an audio asset.</summary>
public static class PickupSoundEffect
{
    private static AudioClip pickupClip;
    private static AudioClip correctSortClip;
    private static AudioClip wrongSortClip;

    public static void Play(Vector3 position)
    {
        if (pickupClip == null)
            pickupClip = CreatePickupClip();

        AudioSource.PlayClipAtPoint(pickupClip, position, 0.9f);
    }

    public static void PlaySort(Vector3 position, bool correct)
    {
        if (correctSortClip == null)
            correctSortClip = CreateSortClip(true);
        if (wrongSortClip == null)
            wrongSortClip = CreateSortClip(false);

        AudioSource.PlayClipAtPoint(correct ? correctSortClip : wrongSortClip, position, 0.9f);
    }

    private static AudioClip CreatePickupClip()
    {
        const int sampleRate = 44100;
        const float duration = 0.36f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float envelope = Mathf.Exp(-7f * time);
            float firstTone = Mathf.Sin(2f * Mathf.PI * 880f * time);
            float secondTone = time > 0.07f
                ? Mathf.Sin(2f * Mathf.PI * 1174.66f * (time - 0.07f)) * 0.65f
                : 0f;
            samples[i] = (firstTone + secondTone) * envelope * 0.45f;
        }

        var clip = AudioClip.Create("EcoQuest Pickup Chime", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateSortClip(bool correct)
    {
        const int sampleRate = 44100;
        float duration = correct ? 0.42f : 0.32f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float envelope = Mathf.Exp(-(correct ? 6f : 8f) * time);
            float tone;
            if (correct)
            {
                tone = Mathf.Sin(2f * Mathf.PI * 784f * time) * 0.55f;
                if (time > 0.08f)
                    tone += Mathf.Sin(2f * Mathf.PI * 1046.5f * (time - 0.08f)) * 0.65f;
                if (time > 0.17f)
                    tone += Mathf.Sin(2f * Mathf.PI * 1318.5f * (time - 0.17f)) * 0.75f;
            }
            else
            {
                tone = Mathf.Sin(2f * Mathf.PI * 330f * time) * 0.75f;
                if (time > 0.1f)
                    tone += Mathf.Sin(2f * Mathf.PI * 247f * (time - 0.1f)) * 0.65f;
            }

            samples[i] = tone * envelope * 0.35f;
        }

        var clip = AudioClip.Create(correct ? "Correct Sort Chime" : "Wrong Bin Buzzer", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
