using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// بيطلع عربيات وعملات من فوق الشاشة. بيضمن إن فيه دايمًا حارة فاضية
/// عشان اللعبة متبقاش مستحيلة. كل ما السرعة تزيد العربيات بتكتر.
/// </summary>
public class TrafficSpawner : MonoBehaviour
{
    static readonly Color[] CarColors =
    {
        new Color(0.95f, 0.95f, 0.95f), // أبيض
        new Color(0.70f, 0.72f, 0.75f), // فضي
        new Color(0.15f, 0.15f, 0.17f), // أسود
        new Color(0.12f, 0.25f, 0.55f), // كحلي
        new Color(0.50f, 0.08f, 0.10f), // نبيتي
        new Color(0.95f, 0.78f, 0.10f), // تاكسي أصفر
        new Color(0.15f, 0.40f, 0.25f), // أخضر
        new Color(0.35f, 0.60f, 0.85f), // لبني
    };

    static readonly Color[] TruckColors =
    {
        new Color(0.15f, 0.35f, 0.75f),
        new Color(0.75f, 0.15f, 0.12f),
        new Color(0.92f, 0.92f, 0.92f),
        new Color(0.95f, 0.50f, 0.10f),
    };

    float carTimer;
    float coinTimer;

    public void ResetSpawner()
    {
        carTimer = 0.6f;
        coinTimer = 3f;
    }

    public void ClearAll()
    {
        foreach (var c in new List<TrafficCar>(TrafficCar.Active))
        {
            c.gameObject.SetActive(false);
            Destroy(c.gameObject);
        }
        TrafficCar.Active.Clear();

        foreach (var c in new List<Coin>(Coin.Active))
        {
            c.gameObject.SetActive(false);
            Destroy(c.gameObject);
        }
        Coin.Active.Clear();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm.State == GameState.GameOver || gm.State == GameState.Paused) return;

        carTimer -= Time.deltaTime;
        if (carTimer <= 0f)
        {
            TrySpawnCar();
            float gap = gm.State == GameState.Menu ? 1.3f : Mathf.Lerp(1.05f, 0.4f, gm.Difficulty01);
            carTimer = gap * Random.Range(0.75f, 1.25f);
        }

        if (gm.State == GameState.Playing)
        {
            coinTimer -= Time.deltaTime;
            if (coinTimer <= 0f)
            {
                TrySpawnCoin();
                coinTimer = Random.Range(2.5f, 5f);
            }
        }
    }

    void TrySpawnCar()
    {
        bool[] busy = LanesBusy(1f, true);
        int busyCount = 0;
        foreach (bool b in busy) if (b) busyCount++;

        // لازم يفضل فيه حارة فاضية على الأقل
        if (busyCount >= GameManager.LaneCount - 1) return;

        var free = new List<int>();
        for (int i = 0; i < busy.Length; i++) if (!busy[i]) free.Add(i);
        int lane = free[Random.Range(0, free.Count)];

        bool truck = Random.value < 0.2f;
        Color color = truck ? TruckColors[Random.Range(0, TruckColors.Length)]
                            : CarColors[Random.Range(0, CarColors.Length)];
        float ownSpeed = truck ? Random.Range(0.3f, 1.5f) : Random.Range(0.8f, 3.2f);

        TrafficCar.Create(lane, truck, color, ownSpeed);
    }

    void TrySpawnCoin()
    {
        // العملة تنزل بس في حارة مفيهاش عربية قدام اللاعب
        bool[] busy = LanesBusy(-2f, true);
        var free = new List<int>();
        for (int i = 0; i < busy.Length; i++) if (!busy[i]) free.Add(i);
        if (free.Count == 0) return;

        int lane = free[Random.Range(0, free.Count)];
        Coin.Create(new Vector3(GameManager.LaneX(lane), 6.5f, 0f));
    }

    /// الحارات اللي فيها عربية (أو عملة) فوق ارتفاع معين
    bool[] LanesBusy(float aboveY, bool includeCoins)
    {
        var busy = new bool[GameManager.LaneCount];
        foreach (var c in TrafficCar.Active)
            if (c.transform.position.y - c.HitSize.y / 2f > aboveY) busy[c.Lane] = true;

        if (includeCoins)
        {
            foreach (var coin in Coin.Active)
            {
                if (coin.transform.position.y <= aboveY) continue;
                int lane = Mathf.RoundToInt(coin.transform.position.x / GameManager.LaneWidth + (GameManager.LaneCount - 1) / 2f);
                if (lane >= 0 && lane < busy.Length) busy[lane] = true;
            }
        }
        return busy;
    }
}
