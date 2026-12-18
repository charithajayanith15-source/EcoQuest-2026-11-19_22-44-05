using UnityEngine;

/// <summary>Creates and plays a short pickup chime without requiring an audio asset.</summary>
public static class PickupSoundEffect
{
    private static AudioClip pickupClip;

    public static void Play(Vector3 position)
    {
        if (pickupClip == null)
            pickupClip = CreatePickupClip();

        AudioSource.PlayClipAtPoint(pickupClip, position, 0.45f);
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
            samples[i] = (firstTone + secondTone) * envelope * 0.22f;
        }

        var clip = AudioClip.Create("EcoQuest Pickup Chime", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
