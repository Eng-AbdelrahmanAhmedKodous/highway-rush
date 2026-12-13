using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { Menu, Playing, Paused, GameOver }

/// <summary>
/// "مخ" اللعبة: حالة اللعبة، السرعة، السكور، التصادم، Game Over، Restart و Quit.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // ========== إعدادات سهل تغيروها لو الدكتورة طلبت ==========
    public const int LaneCount = 4;          // عدد الحارات
    public const float LaneWidth = 1.4f;     // عرض الحارة
    public const float StartSpeed = 6f;      // السرعة في الأول
    public const float MaxSpeed = 15f;       // أقصى سرعة
    public const float Acceleration = 0.12f; // السرعة بتزيد قد إيه كل ثانية
    public const float MenuSpeed = 4f;       // سرعة الطريق ورا المنيو
    public const int CoinValue = 5;          // العملة بكام نقطة

    public static readonly Color P1Color = new Color(0.85f, 0.12f, 0.12f); // لاعب 1 أحمر
    public static readonly Color P2Color = new Color(0.10f, 0.45f, 0.95f); // لاعب 2 أزرق
    // ==========================================================

    public GameState State { get; private set; }
    public float WorldSpeed { get; private set; }
    public bool TwoPlayers { get; private set; }
    public int BestScore { get; private set; }
    public readonly List<PlayerCar> Players = new List<PlayerCar>();

    public float Difficulty01 { get { return Mathf.InverseLerp(StartSpeed, MaxSpeed, WorldSpeed); } }

    public bool AnyPlayerAlive
    {
        get
        {
            foreach (var p in Players) if (p.Alive) return true;
            return false;
        }
    }

    /// مكان الحارة على محور X
    public static float LaneX(int lane)
    {
        return (lane - (LaneCount - 1) / 2f) * LaneWidth;
    }

    TrafficSpawner spawner;
    CameraShake shake;
    bool gameOverPanelShown;
    int roundId;

    void Awake()
    {
        Instance = this;
        BestScore = PlayerPrefs.GetInt("HighScore", 0); // أعلى سكور محفوظ على الجهاز
    }

    public void Init(TrafficSpawner trafficSpawner, CameraShake cameraShake)
    {
        spawner = trafficSpawner;
        shake = cameraShake;
    }

    void Update()
    {
        if (InputHelper.Down(GameKey.M)) AudioManager.Instance.ToggleMute();

        switch (State)
        {
            case GameState.Menu:
                WorldSpeed = MenuSpeed;
                if (InputHelper.Down(GameKey.Enter)) StartGame(false);
                break;

            case GameState.Playing:
                WorldSpeed = Mathf.Min(MaxSpeed, WorldSpeed + Acceleration * Time.deltaTime);
                CheckCollisions();
                if (State == GameState.Playing &&
                    (InputHelper.Down(GameKey.Escape) || InputHelper.Down(GameKey.P)))
                    Pause();
                UIManager.Instance.UpdateHUD(Players, TwoPlayers, Mathf.RoundToInt(WorldSpeed * 12f), BestScore);
                break;

            case GameState.Paused:
                if (InputHelper.Down(GameKey.Escape) || InputHelper.Down(GameKey.P)) Resume();
                break;

            case GameState.GameOver:
                // الطريق بيهدى لحد ما يقف
                WorldSpeed = Mathf.MoveTowards(WorldSpeed, 0f, 10f * Time.deltaTime);
                if (gameOverPanelShown && (InputHelper.Down(GameKey.Enter) || InputHelper.Down(GameKey.Space)))
                    StartGame(TwoPlayers);
                break;
        }

        AudioManager.Instance.SetEngine(State == GameState.Playing && AnyPlayerAlive, Difficulty01);
    }

    // ================== التحكم في اللعبة ==================

    public void ShowMenu()
    {
        ClearWorld();
        roundId++;
        Time.timeScale = 1f;
        State = GameState.Menu;
        WorldSpeed = MenuSpeed;
        spawner.ResetSpawner();
        UIManager.Instance.ShowMenu(BestScore);
    }

    public void StartGame(bool twoPlayers)
    {
        ClearWorld();
        roundId++;
        Time.timeScale = 1f;
        TwoPlayers = twoPlayers;
        WorldSpeed = StartSpeed;
        gameOverPanelShown = false;

        if (twoPlayers)
        {
            Players.Add(PlayerCar.Create(0, 1, P1Color, false));
            Players.Add(PlayerCar.Create(1, 2, P2Color, false));
        }
        else
        {
            Players.Add(PlayerCar.Create(0, 1, P1Color, true));
        }

        spawner.ResetSpawner();
        State = GameState.Playing;
        UIManager.Instance.ShowHUD(twoPlayers);
        UIManager.Instance.UpdateHUD(Players, TwoPlayers, Mathf.RoundToInt(WorldSpeed * 12f), BestScore);
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        State = GameState.Paused;
        Time.timeScale = 0f;
        UIManager.Instance.ShowPause(true);
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;
        State = GameState.Playing;
        Time.timeScale = 1f;
        UIManager.Instance.ShowPause(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void ClearWorld()
    {
        spawner.ClearAll();
        foreach (var p in Players) if (p != null) Destroy(p.gameObject);
        Players.Clear();
        Debris.ClearAll();
    }

    // ================== السكور والتصادم ==================

    /// بتتنده لما عربية تعدي اللاعب
    public void OnCarOvertaken()
    {
        if (State != GameState.Playing) return;
        bool any = false;
        foreach (var p in Players)
        {
            if (!p.Alive) continue;
            p.Score++;
            any = true;
        }
        if (any) AudioManager.Instance.PlayPoint();
    }

    void CheckCollisions()
    {
        foreach (var p in Players)
        {
            if (!p.Alive) continue;
            Rect pr = p.HitRect;

            foreach (var car in TrafficCar.Active)
            {
                if (pr.Overlaps(car.HitRect))
                {
                    p.Crash();
                    break;
                }
            }
            if (!p.Alive) continue;

            for (int i = Coin.Active.Count - 1; i >= 0; i--)
            {
                var coin = Coin.Active[i];
                if (pr.Overlaps(coin.HitRect))
                {
                    p.Score += CoinValue;
                    AudioManager.Instance.PlayCoin();
                    coin.Collect();
                }
            }
        }
    }

    public void OnPlayerCrashed(PlayerCar p)
    {
        AudioManager.Instance.PlayCrash();
        shake.Shake(0.35f, 0.25f);
        Debris.Explode(p.transform.position, p.BodyColor);

        if (!AnyPlayerAlive) EndGame();
    }

    void EndGame()
    {
        State = GameState.GameOver;

        int top = 0;
        foreach (var p in Players) top = Mathf.Max(top, p.Score);
        bool newBest = top > BestScore;
        if (newBest)
        {
            BestScore = top;
            PlayerPrefs.SetInt("HighScore", BestScore);
            PlayerPrefs.Save();
        }

        StartCoroutine(ShowGameOverLater(roundId, newBest));
    }

    IEnumerator ShowGameOverLater(int id, bool newBest)
    {
        yield return new WaitForSeconds(1.2f); // نسيب الانفجار يبان الأول
        if (id != roundId || State != GameState.GameOver) yield break;

        string title, body;
        if (!TwoPlayers)
        {
            title = "GAME OVER";
            body = "Score: " + Players[0].Score + "\nBest: " + BestScore + (newBest ? "\nNEW BEST!" : "");
        }
        else
        {
            int a = Players[0].Score, b = Players[1].Score;
            title = a > b ? "PLAYER 1 WINS!" : b > a ? "PLAYER 2 WINS!" : "DRAW!";
            body = "Player 1: " + a + "      Player 2: " + b + "\nBest: " + BestScore;
        }

        UIManager.Instance.ShowGameOver(title, body);
        gameOverPanelShown = true;
    }
}
