using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// كل الشاشات: Main Menu ، HUD (السكور والسرعة) ، Pause ، Game Over (Restart / Quit).
/// كلها معمولة بالكود.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    static readonly Color Yellow = new Color(1f, 0.8f, 0.15f);
    static readonly Color Dark = new Color(0.08f, 0.08f, 0.1f);
    static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    Font font;
    Transform root;
    GameObject hud, menu, pause, gameOver;
    Text p1Text, p2Text, speedText, bestHudText, menuBestText, gameOverTitle, gameOverBody;

    public void Build()
    {
        Instance = this;
        font = LoadFont();

        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();
        root = canvasGO.transform;
        EnsureEventSystem();

        var gm = GameManager.Instance;

        // ===== HUD =====
        hud = Panel("HUD", Color.clear);
        p1Text = MakeText(hud.transform, "", 60, new Vector2(0, 1), new Vector2(40, -30), new Vector2(800, 100), TextAnchor.UpperLeft, FontStyle.Bold, Color.white);
        p2Text = MakeText(hud.transform, "", 60, new Vector2(1, 1), new Vector2(-40, -30), new Vector2(800, 100), TextAnchor.UpperRight, FontStyle.Bold, Color.white);
        bestHudText = MakeText(hud.transform, "", 40, new Vector2(0.5f, 1), new Vector2(0, -35), new Vector2(600, 80), TextAnchor.UpperCenter, FontStyle.Normal, Yellow);
        speedText = MakeText(hud.transform, "", 52, new Vector2(1, 0), new Vector2(-40, 30), new Vector2(600, 90), TextAnchor.LowerRight, FontStyle.Bold, Color.white);
        MakeText(hud.transform, "Esc = Pause    M = Mute", 32, new Vector2(0, 0), new Vector2(40, 30), new Vector2(800, 60), TextAnchor.LowerLeft, FontStyle.Normal, new Color(1, 1, 1, 0.75f));

        // ===== Main Menu =====
        menu = Panel("Menu", new Color(0, 0, 0, 0.55f));
        MakeText(menu.transform, "HIGHWAY RUSH", 140, Center, new Vector2(0, 330), new Vector2(1600, 180), TextAnchor.MiddleCenter, FontStyle.Bold, Yellow);
        MakeText(menu.transform, "Dodge the traffic  -  Overtake cars to score  -  Coins = +5", 40, Center, new Vector2(0, 215), new Vector2(1700, 70), TextAnchor.MiddleCenter, FontStyle.Normal, Color.white);
        MakeButton(menu.transform, "1 PLAYER", new Vector2(0, 80), () => gm.StartGame(false));
        MakeButton(menu.transform, "2 PLAYERS", new Vector2(0, -40), () => gm.StartGame(true));
        MakeButton(menu.transform, "QUIT", new Vector2(0, -160), () => gm.QuitGame());
        menuBestText = MakeText(menu.transform, "", 44, Center, new Vector2(0, -270), new Vector2(1000, 70), TextAnchor.MiddleCenter, FontStyle.Bold, Yellow);
        MakeText(menu.transform, "1 Player: A/D or Arrows     2 Players: P1 = A/D , P2 = Arrows     Enter = Start", 32, Center, new Vector2(0, -360), new Vector2(1800, 60), TextAnchor.MiddleCenter, FontStyle.Normal, new Color(1, 1, 1, 0.8f));

        // ===== Pause =====
        pause = Panel("Pause", new Color(0, 0, 0, 0.6f));
        MakeText(pause.transform, "PAUSED", 120, Center, new Vector2(0, 250), new Vector2(1200, 160), TextAnchor.MiddleCenter, FontStyle.Bold, Yellow);
        MakeButton(pause.transform, "RESUME", new Vector2(0, 90), () => gm.Resume());
        MakeButton(pause.transform, "RESTART", new Vector2(0, -30), () => gm.StartGame(gm.TwoPlayers));
        MakeButton(pause.transform, "MAIN MENU", new Vector2(0, -150), () => gm.ShowMenu());

        // ===== Game Over =====
        gameOver = Panel("GameOver", new Color(0.15f, 0f, 0f, 0.65f));
        gameOverTitle = MakeText(gameOver.transform, "GAME OVER", 130, Center, new Vector2(0, 320), new Vector2(1600, 170), TextAnchor.MiddleCenter, FontStyle.Bold, new Color(1f, 0.3f, 0.25f));
        gameOverBody = MakeText(gameOver.transform, "", 52, Center, new Vector2(0, 170), new Vector2(1600, 200), TextAnchor.MiddleCenter, FontStyle.Normal, Color.white);
        MakeButton(gameOver.transform, "PLAY AGAIN", new Vector2(0, 10), () => gm.StartGame(gm.TwoPlayers));
        MakeButton(gameOver.transform, "MAIN MENU", new Vector2(0, -110), () => gm.ShowMenu());
        MakeButton(gameOver.transform, "QUIT", new Vector2(0, -230), () => gm.QuitGame());
        MakeText(gameOver.transform, "Press ENTER to play again", 34, Center, new Vector2(0, -340), new Vector2(1000, 60), TextAnchor.MiddleCenter, FontStyle.Normal, new Color(1, 1, 1, 0.8f));

        HideAll();
    }

    // ================== عرض الشاشات ==================

    void HideAll()
    {
        hud.SetActive(false);
        menu.SetActive(false);
        pause.SetActive(false);
        gameOver.SetActive(false);
    }

    public void ShowMenu(int best)
    {
        HideAll();
        menu.SetActive(true);
        menuBestText.text = "BEST SCORE: " + best;
    }

    public void ShowHUD(bool twoPlayers)
    {
        HideAll();
        hud.SetActive(true);
        p2Text.gameObject.SetActive(twoPlayers);
    }

    public void UpdateHUD(List<PlayerCar> players, bool twoPlayers, int kmh, int best)
    {
        if (players.Count == 0) return;
        if (!twoPlayers)
        {
            p1Text.text = "SCORE  " + players[0].Score;
            p1Text.color = Color.white;
        }
        else
        {
            p1Text.text = "P1  " + players[0].Score + (players[0].Alive ? "" : "  (OUT)");
            p1Text.color = new Color(1f, 0.45f, 0.45f);
            if (players.Count > 1)
            {
                p2Text.text = (players[1].Alive ? "" : "(OUT)  ") + players[1].Score + "  P2";
                p2Text.color = new Color(0.5f, 0.7f, 1f);
            }
        }
        bestHudText.text = "BEST  " + best;
        speedText.text = kmh + " km/h";
    }

    public void ShowPause(bool show)
    {
        pause.SetActive(show);
    }

    public void ShowGameOver(string title, string body)
    {
        pause.SetActive(false);
        gameOver.SetActive(true);
        gameOverTitle.text = title;
        gameOverBody.text = body;
    }

    // ================== أدوات بناء الـ UI ==================

    GameObject Panel(string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(root, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        if (color.a > 0f)
        {
            var img = go.AddComponent<Image>();
            img.color = color;
        }
        return go;
    }

    Text MakeText(Transform parent, string s, int size, Vector2 anchor, Vector2 pos, Vector2 box,
                  TextAnchor align, FontStyle style, Color color, bool shadow = true)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.font = font;
        t.text = s;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;

        var rt = t.rectTransform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;

        if (shadow)
        {
            var sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.7f);
            sh.effectDistance = new Vector2(3, -3);
        }
        return t;
    }

    Button MakeButton(Transform parent, string label, Vector2 pos, UnityAction action)
    {
        var go = new GameObject(label + " Button", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Center;
        rt.anchorMax = Center;
        rt.pivot = Center;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(460, 100);

        var img = go.AddComponent<Image>();
        img.color = Color.white;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.normalColor = Yellow;
        colors.highlightedColor = new Color(1f, 0.92f, 0.5f);
        colors.pressedColor = new Color(0.8f, 0.62f, 0.1f);
        colors.selectedColor = Yellow;
        btn.colors = colors;

        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlayClick();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            action();
        });

        var txt = MakeText(go.transform, label, 48, Center, Vector2.zero, new Vector2(460, 100),
                           TextAnchor.MiddleCenter, FontStyle.Bold, Dark, false);
        txt.raycastTarget = false;
        return btn;
    }

    static Font LoadFont()
    {
        Font f;
#if UNITY_2022_2_OR_NEWER
        f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        f = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return f;
    }

    static void EnsureEventSystem()
    {
        if (GameBootstrap.FindOne<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        var module = es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        module.AssignDefaultActions();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }
}
