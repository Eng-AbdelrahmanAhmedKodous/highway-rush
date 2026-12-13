using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// بيرسم كل صور اللعبة بالكود (العربيات، التريلات، الشجر، العملات...)
/// عشان المشروع يشتغل من غير ما نحتاج أي ملفات صور.
/// لو عايزين صور حقيقية: بدلوا الـ sprite في PlayerCar.Create و TrafficCar.Create.
/// </summary>
public static class SpriteFactory
{
    static Sprite square, circle, tree, coin;
    static readonly Dictionary<Color, Sprite> carCache = new Dictionary<Color, Sprite>();
    static readonly Dictionary<Color, Sprite> truckCache = new Dictionary<Color, Sprite>();

    static Material unlitMaterial;
    static bool materialChecked;

    /// بيمسح الصور المحفوظة (مهم في Unity 6.7 لأنه مش بيعمل Reset للـ static بين كل Play والتاني)
    public static void ResetCache()
    {
        square = circle = tree = coin = null;
        carCache.Clear();
        truckCache.Clear();
        unlitMaterial = null;
        materialChecked = false;
    }

    /// بيخلي الـ sprite يبان بألوانه الحقيقية حتى لو المشروع URP ومفيش إضاءة
    public static void ApplyMaterial(SpriteRenderer sr)
    {
        if (!materialChecked)
        {
            materialChecked = true;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader != null) unlitMaterial = new Material(shader);
        }
        if (unlitMaterial != null) sr.sharedMaterial = unlitMaterial;
    }

    // ================== أشكال بسيطة ==================

    /// مربع أبيض مقاسه 1×1 وحدة (بنكبره بالـ scale)
    public static Sprite Square()
    {
        if (square != null) return square;
        var px = new Color32[16];
        for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
        square = Build(px, 4, 4, 4f, FilterMode.Point);
        return square;
    }

    public static Sprite Circle()
    {
        if (circle != null) return circle;
        const int S = 64;
        var px = new Color32[S * S];
        Blob(px, S, S, new Vector2(S / 2f, S / 2f), S / 2f - 1f, Color.white);
        circle = Build(px, S, S, S);
        return circle;
    }

    public static Sprite Tree()
    {
        if (tree != null) return tree;
        const int S = 96;
        var px = new Color32[S * S];
        var c = new Vector2(S / 2f, S / 2f);
        Blob(px, S, S, c, 46f, new Color(0.10f, 0.30f, 0.12f));
        Blob(px, S, S, c + new Vector2(-5, 5), 36f, new Color(0.16f, 0.44f, 0.18f));
        Blob(px, S, S, c + new Vector2(-12, 14), 17f, new Color(0.30f, 0.60f, 0.28f));
        tree = Build(px, S, S, S);
        return tree;
    }

    public static Sprite Coin()
    {
        if (coin != null) return coin;
        const int S = 48;
        var px = new Color32[S * S];
        var c = new Vector2(S / 2f, S / 2f);
        Blob(px, S, S, c, 22f, new Color(1f, 0.78f, 0.10f));
        Blob(px, S, S, c, 17f, new Color(0.85f, 0.58f, 0.05f));
        Blob(px, S, S, c, 14f, new Color(1f, 0.88f, 0.30f));
        Blob(px, S, S, c + new Vector2(-5, 5), 4f, new Color(1f, 1f, 0.85f));
        coin = Build(px, S, S, 80f);
        return coin;
    }

    // ================== العربيات ==================

    /// عربية ملاكي من فوق، وشها لفوق. مقاسها تقريبًا 0.9 × 1.6 وحدة
    public static Sprite Car(Color body)
    {
        if (carCache.TryGetValue(body, out var cached)) return cached;
        const int W = 64, H = 112;
        var px = new Color32[W * H];

        Color outline = Darken(body, 0.55f);
        Color roof = Color.Lerp(body, Color.white, 0.18f);
        Color glass = new Color(0.14f, 0.19f, 0.27f);
        Color tire = new Color(0.07f, 0.07f, 0.07f);
        Color headlight = new Color(1f, 0.97f, 0.80f);
        Color taillight = new Color(0.85f, 0.05f, 0.05f);

        // الكاوتش
        FillRect(px, W, H, 1, 14, 8, 32, tire);
        FillRect(px, W, H, 55, 14, 62, 32, tire);
        FillRect(px, W, H, 1, 78, 8, 96, tire);
        FillRect(px, W, H, 55, 78, 62, 96, tire);
        // جسم العربية
        FillRoundRect(px, W, H, 5, 2, 58, 109, 14, outline);
        FillRoundRect(px, W, H, 7, 4, 56, 107, 12, body);
        // السقف
        FillRoundRect(px, W, H, 13, 30, 50, 84, 6, roof);
        // الزجاج الأمامي والخلفي
        FillRoundRect(px, W, H, 13, 74, 50, 88, 4, glass);
        FillRoundRect(px, W, H, 14, 24, 49, 34, 3, glass);
        // المرايات
        FillRect(px, W, H, 2, 70, 6, 76, outline);
        FillRect(px, W, H, 57, 70, 61, 76, outline);
        // الفوانيس
        FillRect(px, W, H, 10, 102, 19, 106, headlight);
        FillRect(px, W, H, 44, 102, 53, 106, headlight);
        FillRect(px, W, H, 9, 4, 18, 7, taillight);
        FillRect(px, W, H, 45, 4, 54, 7, taillight);

        var s = Build(px, W, H, 70f);
        carCache[body] = s;
        return s;
    }

    /// تريلا/عربية نقل، أطول من الملاكي (حوالي 2.4 وحدة)
    public static Sprite Truck(Color cab)
    {
        if (truckCache.TryGetValue(cab, out var cached)) return cached;
        const int W = 64, H = 168;
        var px = new Color32[W * H];

        Color tire = new Color(0.07f, 0.07f, 0.07f);
        Color box = new Color(0.88f, 0.88f, 0.86f);
        Color boxOutline = new Color(0.45f, 0.45f, 0.45f);
        Color rib = new Color(0.76f, 0.76f, 0.74f);
        Color glass = new Color(0.14f, 0.19f, 0.27f);
        Color cabOutline = Darken(cab, 0.55f);

        // الكاوتش
        FillRect(px, W, H, 1, 12, 8, 30, tire);
        FillRect(px, W, H, 55, 12, 62, 30, tire);
        FillRect(px, W, H, 1, 34, 8, 52, tire);
        FillRect(px, W, H, 55, 34, 62, 52, tire);
        FillRect(px, W, H, 1, 128, 8, 146, tire);
        FillRect(px, W, H, 55, 128, 62, 146, tire);
        // الصندوق
        FillRoundRect(px, W, H, 4, 2, 59, 120, 6, boxOutline);
        FillRoundRect(px, W, H, 6, 4, 57, 118, 5, box);
        for (int y = 12; y < 114; y += 14) FillRect(px, W, H, 8, y, 55, y + 1, rib);
        // الوصلة
        FillRect(px, W, H, 20, 119, 43, 126, new Color(0.15f, 0.15f, 0.15f));
        // الكابينة
        FillRoundRect(px, W, H, 6, 124, 57, 166, 10, cabOutline);
        FillRoundRect(px, W, H, 8, 126, 55, 164, 9, cab);
        FillRoundRect(px, W, H, 13, 146, 50, 156, 3, glass);
        FillRect(px, W, H, 2, 144, 6, 150, cabOutline);
        FillRect(px, W, H, 57, 144, 61, 150, cabOutline);
        // الفوانيس
        FillRect(px, W, H, 10, 161, 18, 164, new Color(1f, 0.97f, 0.8f));
        FillRect(px, W, H, 45, 161, 53, 164, new Color(1f, 0.97f, 0.8f));
        FillRect(px, W, H, 8, 3, 16, 6, new Color(0.85f, 0.05f, 0.05f));
        FillRect(px, W, H, 47, 3, 55, 6, new Color(0.85f, 0.05f, 0.05f));

        var s = Build(px, W, H, 70f);
        truckCache[cab] = s;
        return s;
    }

    // ================== أدوات الرسم ==================

    static Sprite Build(Color32[] px, int w, int h, float ppu, FilterMode filter = FilterMode.Bilinear)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = filter;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
    }

    static Color Darken(Color c, float k)
    {
        return new Color(c.r * k, c.g * k, c.b * k, 1f);
    }

    static void FillRect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
    {
        for (int y = Mathf.Max(0, y0); y <= Mathf.Min(h - 1, y1); y++)
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(w - 1, x1); x++)
                px[y * w + x] = c;
    }

    static void FillRoundRect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, int r, Color c)
    {
        for (int y = Mathf.Max(0, y0); y <= Mathf.Min(h - 1, y1); y++)
        {
            for (int x = Mathf.Max(0, x0); x <= Mathf.Min(w - 1, x1); x++)
            {
                int dx = Mathf.Max(0, Mathf.Max(x0 + r - x, x - (x1 - r)));
                int dy = Mathf.Max(0, Mathf.Max(y0 + r - y, y - (y1 - r)));
                if (dx * dx + dy * dy <= r * r) px[y * w + x] = c;
            }
        }
    }

    /// دايرة ناعمة الأطراف
    static void Blob(Color32[] px, int w, int h, Vector2 center, float r, Color c)
    {
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float a = Mathf.Clamp01(r - d + 0.5f);
                if (a <= 0f) continue;
                int i = y * w + x;
                Color dst = px[i];
                Color outC;
                if (dst.a <= 0f) outC = new Color(c.r, c.g, c.b, a);
                else
                {
                    outC = Color.Lerp(dst, c, a);
                    outC.a = Mathf.Max(dst.a, a);
                }
                px[i] = outC;
            }
        }
    }
}
