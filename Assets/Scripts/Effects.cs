using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// هزة الكاميرا لما العربية تتخبط.
/// </summary>
public class CameraShake : MonoBehaviour
{
    Vector3 basePos;
    float timeLeft;
    float magnitude;

    void Awake() { basePos = transform.localPosition; }

    public void Shake(float duration, float strength)
    {
        timeLeft = duration;
        magnitude = strength;
    }

    void LateUpdate()
    {
        if (timeLeft > 0f)
        {
            timeLeft -= Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(timeLeft * 4f);
            transform.localPosition = basePos + (Vector3)(Random.insideUnitCircle * magnitude * k);
        }
        else
        {
            transform.localPosition = basePos;
        }
    }
}

/// <summary>
/// حتت صغيرة بتطير لما العربية تتخبط (انفجار بسيط).
/// </summary>
public class Debris : MonoBehaviour
{
    static readonly List<Debris> All = new List<Debris>();

    Vector3 velocity;
    float life, maxLife, spin;
    Color baseColor;
    SpriteRenderer sr;

    public static void Explode(Vector3 pos, Color carColor)
    {
        Color[] palette =
        {
            carColor,
            new Color(1f, 0.55f, 0.1f),
            new Color(1f, 0.85f, 0.2f),
            new Color(0.25f, 0.25f, 0.25f),
        };

        for (int i = 0; i < 22; i++)
        {
            var go = new GameObject("Debris");
            go.transform.position = pos + (Vector3)(Random.insideUnitCircle * 0.3f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Square();
            sr.sortingOrder = 20;
            SpriteFactory.ApplyMaterial(sr);

            var d = go.AddComponent<Debris>();
            d.sr = sr;
            d.baseColor = palette[Random.Range(0, palette.Length)];
            sr.color = d.baseColor;

            float s = Random.Range(0.08f, 0.22f);
            go.transform.localScale = new Vector3(s, s, 1f);
            d.velocity = (Vector3)(Random.insideUnitCircle.normalized * Random.Range(2f, 7f));
            d.maxLife = d.life = Random.Range(0.5f, 1f);
            d.spin = Random.Range(-720f, 720f);
        }
    }

    public static void ResetStatics() { All.Clear(); }

    public static void ClearAll()
    {
        foreach (var d in new List<Debris>(All)) Destroy(d.gameObject);
    }

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Update()
    {
        float dt = Time.deltaTime;
        transform.position += velocity * dt;
        velocity *= Mathf.Clamp01(1f - 3f * dt);
        transform.Rotate(0f, 0f, spin * dt);

        life -= dt;
        Color c = baseColor;
        c.a = Mathf.Clamp01(life / maxLife);
        sr.color = c;
        if (life <= 0f) Destroy(gameObject);
    }
}
