using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// بيرسم الطريق (أسفلت، خطوط، رصيف، شجر) ويحركه لتحت
/// عشان يبان إن العربية ماشية لقدام.
/// </summary>
public class RoadScroller : MonoBehaviour
{
    const float DashLength = 0.9f;
    const float DashPeriod = 1.8f;
    const int DashCount = 8;

    readonly List<Transform> dashes = new List<Transform>();
    readonly List<Transform> decor = new List<Transform>();
    float roadHalf;

    void Start()
    {
        roadHalf = GameManager.LaneCount * GameManager.LaneWidth / 2f;
        Color white = new Color(0.95f, 0.95f, 0.95f);

        // الأسفلت
        Quad("Asphalt", Vector2.zero, new Vector2(roadHalf * 2f + 0.4f, 14f), new Color(0.22f, 0.22f, 0.24f), 0);

        // الرصيف والخط الأبيض على الجناب
        for (int side = -1; side <= 1; side += 2)
        {
            Quad("Shoulder", new Vector2(side * (roadHalf + 0.35f), 0f), new Vector2(0.3f, 14f), new Color(0.55f, 0.53f, 0.48f), 0);
            Quad("EdgeLine", new Vector2(side * (roadHalf + 0.08f), 0f), new Vector2(0.08f, 14f), white, 1);
        }

        // الخطوط المتقطعة بين الحارات
        for (int lane = 1; lane < GameManager.LaneCount; lane++)
        {
            float x = GameManager.LaneX(lane) - GameManager.LaneWidth / 2f;
            for (int k = 0; k < DashCount; k++)
            {
                var dash = Quad("Dash", new Vector2(x, -6f + k * DashPeriod), new Vector2(0.08f, DashLength), white, 1);
                dashes.Add(dash.transform);
            }
        }

        // بقع عشب غامقة + شجر على الجناب
        for (int i = 0; i < 10; i++)
        {
            var sr = Sprite("Grass", SpriteFactory.Circle(), -1);
            sr.color = new Color(0.17f, 0.42f, 0.19f, 0.6f);
            float s = Random.Range(1.2f, 2.6f);
            sr.transform.localScale = new Vector3(s, s * 0.7f, 1f);
            PlaceDecor(sr.transform, Random.Range(-7f, 7f));
            decor.Add(sr.transform);
        }
        for (int i = 0; i < 16; i++)
        {
            var sr = Sprite("Tree", SpriteFactory.Tree(), 2);
            float tint = Random.Range(0.8f, 1f);
            sr.color = new Color(tint, tint, tint);
            float s = Random.Range(0.8f, 1.5f);
            sr.transform.localScale = new Vector3(s, s, 1f);
            PlaceDecor(sr.transform, Random.Range(-7f, 7f));
            decor.Add(sr.transform);
        }
    }

    void Update()
    {
        float move = GameManager.Instance.WorldSpeed * Time.deltaTime;

        foreach (var d in dashes)
        {
            d.position += Vector3.down * move;
            if (d.position.y < -6f - DashPeriod) d.position += Vector3.up * DashPeriod * DashCount;
        }

        foreach (var t in decor)
        {
            t.position += Vector3.down * move;
            if (t.position.y < -7f) PlaceDecor(t, t.position.y + 14f);
        }
    }

    void PlaceDecor(Transform t, float y)
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        float x = side * Random.Range(roadHalf + 1.4f, roadHalf + 6.5f);
        t.position = new Vector3(x, y, 0f);
    }

    SpriteRenderer Quad(string name, Vector2 pos, Vector2 size, Color color, int order)
    {
        var sr = Sprite(name, SpriteFactory.Square(), order);
        sr.color = color;
        sr.transform.position = pos;
        sr.transform.localScale = new Vector3(size.x, size.y, 1f);
        return sr;
    }

    SpriteRenderer Sprite(string name, Sprite sprite, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        SpriteFactory.ApplyMaterial(sr);
        return sr;
    }
}
