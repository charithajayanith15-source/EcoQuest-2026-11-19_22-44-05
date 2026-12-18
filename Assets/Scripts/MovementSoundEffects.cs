using UnityEngine;

/// <summary>Procedural footstep and jump sounds for the player.</summary>
public static class MovementSoundEffects
{
    private static AudioClip footstepClip;
    private static AudioClip jumpClip;

    public static AudioClip Footstep
    {
        get
        {
            if (footstepClip == null)
                footstepClip = CreateFootstepClip();
            return footstepClip;
        }
    }

    public static AudioClip Jump
    {
        get
        {
            if (jumpClip == null)
                jumpClip = CreateJumpClip();
            return jumpClip;
        }
    }

    static AudioClip CreateFootstepClip()
    {
        const int sampleRate = 22050;
        const float duration = 0.14f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];
        uint noiseState = 0xA341316Cu;

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            noiseState = NextNoise(noiseState);
            float noise = (noiseState & 0xFFFFu) / 32767.5f - 1f;
            float thump = Mathf.Sin(2f * Mathf.PI * 92f * time) * Mathf.Exp(-32f * time) * 0.55f;
            float tap = Mathf.Sin(2f * Mathf.PI * 420f * time) * Mathf.Exp(-65f * time) * 0.15f;
            samples[i] = thump + tap + noise * Mathf.Exp(-55f * time) * 0.2f;
        }

        AudioClip clip = AudioClip.Create("EcoQuest Footstep", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    static AudioClip CreateJumpClip()
    {
        const int sampleRate = 22050;
        const float duration = 0.28f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        var samples = new float[sampleCount];
        uint noiseState = 0xC8013EA4u;

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            noiseState = NextNoise(noiseState);
            float noise = (noiseState & 0xFFFFu) / 32767.5f - 1f;
            float risingTone = Mathf.Sin(2f * Mathf.PI * (180f * time + 380f * time * time)) * Mathf.Exp(-9f * time);
            float swish = noise * Mathf.Sin(Mathf.PI * Mathf.Clamp01(time / duration)) * Mathf.Exp(-3f * time);
            samples[i] = risingTone * 0.28f + swish * 0.16f;
        }

        AudioClip clip = AudioClip.Create("EcoQuest Jump", sampleCount, 1, sampleRate, false);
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
