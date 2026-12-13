using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// عربيات الطريق (ملاكي وتريلات). ماشية في نفس اتجاهنا بس أبطأ مننا،
/// فبتبان نازلة لتحت. كل عربية نعديها = نقطة.
/// </summary>
public class TrafficCar : MonoBehaviour
{
    public static readonly List<TrafficCar> Active = new List<TrafficCar>();

    public int Lane;
    public float OwnSpeed;   // سرعة العربية نفسها (كل ما تزيد كل ما تنزل أبطأ على الشاشة)
    public Vector2 HitSize;
    public bool Counted;     // اتحسبت نقطة ولا لأ

    public static TrafficCar Create(int lane, bool truck, Color color, float ownSpeed)
    {
        var go = new GameObject(truck ? "Truck" : "Car");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = truck ? SpriteFactory.Truck(color) : SpriteFactory.Car(color);
        sr.sortingOrder = 5;
        SpriteFactory.ApplyMaterial(sr);

        var t = go.AddComponent<TrafficCar>();
        t.Lane = lane;
        t.OwnSpeed = ownSpeed;
        t.HitSize = truck ? new Vector2(0.78f, 2.25f) : new Vector2(0.72f, 1.4f);

        float x = GameManager.LaneX(lane) + Random.Range(-0.08f, 0.08f);
        go.transform.position = new Vector3(x, 6.5f, 0f);
        return t;
    }

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Update()
    {
        var gm = GameManager.Instance;
        float myY = transform.position.y;

        // متخبطش في العربية اللي قدامك في نفس الحارة: امشي بسرعتها
        for (int i = 0; i < Active.Count; i++)
        {
            var other = Active[i];
            if (other == this || other.Lane != Lane) continue;
            float gap = myY - other.transform.position.y;
            float minGap = (HitSize.y + other.HitSize.y) / 2f + 0.9f;
            if (gap > 0f && gap < minGap) OwnSpeed = Mathf.Max(OwnSpeed, other.OwnSpeed);
        }

        transform.position += Vector3.down * (gm.WorldSpeed - OwnSpeed) * Time.deltaTime;
        float y = transform.position.y;

        // لو عدينا العربية خالص = نقطة
        if (!Counted && gm.State == GameState.Playing &&
            y + HitSize.y / 2f < PlayerCar.Y - PlayerCar.HitSize.y / 2f)
        {
            Counted = true;
            gm.OnCarOvertaken();
        }

        if (y < -8f || y > 9f) Destroy(gameObject);
    }

    public Rect HitRect
    {
        get
        {
            Vector3 p = transform.position;
            return new Rect(p.x - HitSize.x / 2f, p.y - HitSize.y / 2f, HitSize.x, HitSize.y);
        }
    }
}
