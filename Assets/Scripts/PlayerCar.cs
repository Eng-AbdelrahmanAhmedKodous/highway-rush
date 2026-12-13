using UnityEngine;

/// <summary>
/// عربية اللاعب: بتتحرك بين الحارات يمين وشمال.
/// Single player: A/D أو الأسهم — Multiplayer: لاعب 1 = A/D ، لاعب 2 = الأسهم
/// </summary>
public class PlayerCar : MonoBehaviour
{
    public const float Y = -3.4f;                                   // مكان العربية تحت الشاشة
    public static readonly Vector2 HitSize = new Vector2(0.72f, 1.4f); // مقاس التصادم
    const float LaneChangeSpeed = 10f;

    public int Index;
    public int Score;
    public bool Alive = true;
    public int Lane;
    public Color BodyColor;

    bool singlePlayer;
    SpriteRenderer sr;

    public static PlayerCar Create(int index, int lane, Color color, bool singlePlayer)
    {
        var go = new GameObject("Player " + (index + 1));
        var p = go.AddComponent<PlayerCar>();
        p.Index = index;
        p.Lane = lane;
        p.BodyColor = color;
        p.singlePlayer = singlePlayer;

        p.sr = go.AddComponent<SpriteRenderer>();
        p.sr.sprite = SpriteFactory.Car(color);
        p.sr.sortingOrder = 10;
        SpriteFactory.ApplyMaterial(p.sr);

        go.transform.position = new Vector3(GameManager.LaneX(lane), Y, 0f);
        return p;
    }

    void Update()
    {
        var gm = GameManager.Instance;

        // العربية المتكسرة بتفضل واقفة على الطريق فبتنزل مع الطريق
        if (!Alive)
        {
            transform.position += Vector3.down * gm.WorldSpeed * Time.deltaTime;
            return;
        }
        if (gm.State != GameState.Playing) return;

        int dir = ReadInput();
        if (dir != 0) TryChangeLane(Lane + dir);

        // حركة ناعمة للحارة الجديدة + ميلان بسيط
        float targetX = GameManager.LaneX(Lane);
        Vector3 p = transform.position;
        p.x = Mathf.MoveTowards(p.x, targetX, LaneChangeSpeed * Time.deltaTime);
        p.y = Y;
        transform.position = p;
        float tilt = Mathf.Clamp((targetX - p.x) * -14f, -14f, 14f);
        transform.rotation = Quaternion.Euler(0f, 0f, tilt);
    }

    int ReadInput()
    {
        bool left, right;
        if (singlePlayer)
        {
            left = InputHelper.Down(GameKey.A) || InputHelper.Down(GameKey.Left);
            right = InputHelper.Down(GameKey.D) || InputHelper.Down(GameKey.Right);
        }
        else if (Index == 0)
        {
            left = InputHelper.Down(GameKey.A);
            right = InputHelper.Down(GameKey.D);
        }
        else
        {
            left = InputHelper.Down(GameKey.Left);
            right = InputHelper.Down(GameKey.Right);
        }
        if (left) return -1;
        if (right) return 1;
        return 0;
    }

    void TryChangeLane(int lane)
    {
        if (lane < 0 || lane >= GameManager.LaneCount) return;
        // في الـ Multiplayer: متدخلش حارة فيها اللاعب التاني
        foreach (var other in GameManager.Instance.Players)
            if (other != this && other.Alive && other.Lane == lane) return;
        Lane = lane;
    }

    public Rect HitRect
    {
        get
        {
            Vector3 p = transform.position;
            return new Rect(p.x - HitSize.x / 2f, p.y - HitSize.y / 2f, HitSize.x, HitSize.y);
        }
    }

    public void Crash()
    {
        if (!Alive) return;
        Alive = false;
        sr.color = new Color(0.55f, 0.55f, 0.55f);
        transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-35f, 35f));
        GameManager.Instance.OnPlayerCrashed(this);
    }
}
