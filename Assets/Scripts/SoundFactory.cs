using UnityEngine;

/// <summary>
/// بيعمل كل أصوات اللعبة بالكود (موسيقى، موتور، خبطة، نقطة، عملة، كليك)
/// عشان المشروع يشتغل من غير ملفات صوت. لو عايزين أصوات حقيقية،
/// حطوها في GameBootstrap من الـ Inspector وهي هتتستخدم بدل دول.
/// </summary>
public static class SoundFactory
{
    const int Rate = 44100;
    const float TwoPi = Mathf.PI * 2f;

    static AudioClip Make(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static void Normalize(float[] d, float peak)
    {
        float max = 0.0001f;
        for (int i = 0; i < d.Length; i++) max = Mathf.Max(max, Mathf.Abs(d[i]));
        float k = peak / max;
        for (int i = 0; i < d.Length; i++) d[i] *= k;
    }

    static float MidiToHz(int midi)
    {
        return 440f * Mathf.Pow(2f, (midi - 69) / 12f);
    }

    // صوت النقطة لما تعدي عربية
    public static AudioClip Point()
    {
        int n = (int)(Rate * 0.12f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float env = Mathf.Exp(-t * 35f) * Mathf.Clamp01(t * 400f);
            d[i] = (Mathf.Sin(TwoPi * 880f * t) + 0.3f * Mathf.Sin(TwoPi * 1760f * t)) * env;
        }
        Normalize(d, 0.6f);
        return Make("Point", d);
    }

    // صوت العملة (نغمتين ورا بعض)
    public static AudioClip Coin()
    {
        int n = (int)(Rate * 0.3f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            bool first = t < 0.08f;
            float f = first ? 988f : 1319f;
            float tt = first ? t : t - 0.08f;
            float env = Mathf.Exp(-tt * 14f) * Mathf.Clamp01(tt * 400f);
            d[i] = (Mathf.Sin(TwoPi * f * t) + 0.25f * Mathf.Sin(TwoPi * 2f * f * t)) * env;
        }
        Normalize(d, 0.6f);
        return Make("Coin", d);
    }

    // كليك الزراير
    public static AudioClip Click()
    {
        int n = (int)(Rate * 0.06f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            d[i] = Mathf.Sin(TwoPi * 700f * t) * Mathf.Exp(-t * 70f) * Mathf.Clamp01(t * 600f);
        }
        Normalize(d, 0.5f);
        return Make("Click", d);
    }

    // صوت الخبطة
    public static AudioClip Crash()
    {
        int n = Rate;
        var d = new float[n];
        var rng = new System.Random(7);
        float lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += 0.18f * (noise - lp);
            float noisePart = lp * Mathf.Exp(-t * 4f) * 1.2f;
            float phase = TwoPi * (45f * t + (90f / 25f) * (1f - Mathf.Exp(-25f * t)));
            float thump = Mathf.Sin(phase) * Mathf.Exp(-t * 7f) * 0.8f;
            float clang = (Mathf.Sin(TwoPi * 523f * t) + Mathf.Sin(TwoPi * 787f * t)) * Mathf.Exp(-t * 9f) * 0.15f;
            d[i] = noisePart + thump + clang;
        }
        Normalize(d, 0.9f);
        return Make("Crash", d);
    }

    // صوت الموتور (ثانية واحدة بتتكرر)
    public static AudioClip Engine()
    {
        int n = Rate;
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float pulse = 0.7f + 0.3f * Mathf.Abs(Mathf.Sin(TwoPi * 20f * t));
            float wobble = 0.88f + 0.12f * Mathf.Sin(TwoPi * 6f * t);
            float s = 0.5f * Mathf.Sin(TwoPi * 55f * t)
                    + 0.3f * Mathf.Sin(TwoPi * 110f * t + 0.5f)
                    + 0.15f * Mathf.Sin(TwoPi * 165f * t)
                    + 0.08f * Mathf.Sin(TwoPi * 220f * t);
            d[i] = s * pulse * wobble;
        }
        Normalize(d, 0.7f);
        return Make("Engine", d);
    }

    // موسيقى الخلفية: 8 مازورات بتتكرر (Am F C G Am F G E)
    public static AudioClip Music()
    {
        const float bpm = 120f;
        float beat = 60f / bpm;
        float eighth = beat / 2f;
        float barLen = beat * 4f;

        int[][] chords =
        {
            new[] { 57, 60, 64 }, // Am
            new[] { 53, 57, 60 }, // F
            new[] { 48, 52, 55 }, // C
            new[] { 55, 59, 62 }, // G
            new[] { 57, 60, 64 }, // Am
            new[] { 53, 57, 60 }, // F
            new[] { 55, 59, 62 }, // G
            new[] { 52, 56, 59 }, // E
        };
        int[] pattern = { 0, 1, 2, 3, 2, 1, 2, 1 }; // 3 = أوكتاف الأساس

        int n = (int)(Rate * barLen * chords.Length);
        var d = new float[n];
        var rng = new System.Random(3);

        for (int bar = 0; bar < chords.Length; bar++)
        {
            float start = bar * barLen;
            int[] ch = chords[bar];

            for (int k = 0; k < 8; k++)
            {
                int idx = pattern[k];
                int midi = (idx == 3 ? ch[0] + 12 : ch[idx]) + 12;
                AddTone(d, start + k * eighth, eighth * 1.8f, MidiToHz(midi), 0.16f, 7f);
            }

            int bass = ch[0] - 12;
            for (int b = 0; b < 4; b++)
                AddTone(d, start + b * beat, beat * 0.95f, MidiToHz(bass), 0.32f, 3.5f);

            AddKick(d, start);
            AddKick(d, start + 2f * beat);
            for (int b = 0; b < 4; b++) AddHat(d, start + b * beat + eighth, rng);
        }

        Normalize(d, 0.8f);
        return Make("Music", d);
    }

    static void AddTone(float[] d, float start, float dur, float hz, float vol, float decay)
    {
        int s0 = (int)(start * Rate);
        int len = (int)(dur * Rate);
        for (int i = 0; i < len; i++)
        {
            int idx = s0 + i;
            if (idx >= d.Length) break;
            float t = (float)i / Rate;
            float env = Mathf.Clamp01(t * 200f) * Mathf.Exp(-t * decay) * Mathf.Clamp01((dur - t) * 50f);
            float s = Mathf.Sin(TwoPi * hz * t) + 0.25f * Mathf.Sin(TwoPi * 2f * hz * t) + 0.1f * Mathf.Sin(TwoPi * 3f * hz * t);
            d[idx] += s * env * vol;
        }
    }

    static void AddKick(float[] d, float start)
    {
        int s0 = (int)(start * Rate);
        int len = (int)(0.35f * Rate);
        for (int i = 0; i < len; i++)
        {
            int idx = s0 + i;
            if (idx >= d.Length) break;
            float t = (float)i / Rate;
            float phase = TwoPi * (50f * t + (110f / 30f) * (1f - Mathf.Exp(-30f * t)));
            d[idx] += Mathf.Sin(phase) * Mathf.Exp(-t * 9f) * 0.55f;
        }
    }

    static void AddHat(float[] d, float start, System.Random rng)
    {
        int s0 = (int)(start * Rate);
        int len = (int)(0.05f * Rate);
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            int idx = s0 + i;
            if (idx >= d.Length) break;
            float t = (float)i / Rate;
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float bright = noise - prev;
            prev = noise;
            d[idx] += bright * Mathf.Exp(-t * 90f) * 0.06f;
        }
    }
}
