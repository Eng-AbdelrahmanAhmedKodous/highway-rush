using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// عملة على الطريق: لما تلمسها تاخد +5 نقاط.
/// </summary>
public class Coin : MonoBehaviour
{
    public static readonly List<Coin> Active = new List<Coin>();
    static readonly Vector2 HitSize = new Vector2(0.5f, 0.5f);

    float spin;

    public static Coin Create(Vector3 pos)
    {
        var go = new GameObject("Coin");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Coin();
        sr.sortingOrder = 4;
        SpriteFactory.ApplyMaterial(sr);
        go.transform.position = pos;
        return go.AddComponent<Coin>();
    }

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Update()
    {
        // العملة واقفة على الأرض فبتنزل بسرعة الطريق
        transform.position += Vector3.down * GameManager.Instance.WorldSpeed * Time.deltaTime;

        // لفّة بسيطة
        spin += Time.deltaTime * 5f;
        transform.localScale = new Vector3(Mathf.Abs(Mathf.Cos(spin)) * 0.85f + 0.15f, 1f, 1f);

        if (transform.position.y < -7f) Destroy(gameObject);
    }

    public Rect HitRect
    {
        get
        {
            Vector3 p = transform.position;
            return new Rect(p.x - HitSize.x / 2f, p.y - HitSize.y / 2f, HitSize.x, HitSize.y);
        }
    }

    public void Collect()
    {
        Active.Remove(this);
        Destroy(gameObject);
    }
}
