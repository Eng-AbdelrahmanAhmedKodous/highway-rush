using UnityEngine;

/// <summary>
/// نقطة البداية: بيبني اللعبة كلها أول ما تدوسوا Play.
/// مش لازم تضيفوه لأي GameObject — بيتعمل لوحده في أي Scene.
/// (لو عايزين تحطوا أصوات حقيقية: اعملوا GameObject فاضي، ضيفوا عليه السكربت ده، وحطوا الأصوات في الـ Inspector)
/// </summary>
public class GameBootstrap : MonoBehaviour
{
    [Header("Optional sounds (leave empty = generated sounds)")]
    public AudioClip musicClip;
    public AudioClip engineClip;
    public AudioClip crashClip;
    public AudioClip pointClip;
    public AudioClip coinClip;
    public AudioClip clickClip;

    // Unity 6.7 بيشغّل الـ Play من غير Domain Reload، فلازم نفضّي الـ static بإيدينا قبل كل Play
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        TrafficCar.Active.Clear();
        Coin.Active.Clear();
        Debris.ResetStatics();
        SpriteFactory.ResetCache();
        AudioListener.volume = 1f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCreate()
    {
        if (FindOne<GameBootstrap>() == null)
            new GameObject("Game").AddComponent<GameBootstrap>();
    }

    public static T FindOne<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return Object.FindAnyObjectByType<T>();
#else
        return Object.FindObjectOfType<T>();
#endif
    }

    void Awake()
    {
        Application.targetFrameRate = 60;

        // ===== الكاميرا =====
        var cam = Camera.main;
        if (cam == null)
        {
            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.transform.rotation = Quaternion.identity;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.22f, 0.5f, 0.24f); // لون العشب
        if (FindOne<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
        var shake = cam.gameObject.AddComponent<CameraShake>();

        // ===== المديرين =====
        var gm = gameObject.AddComponent<GameManager>();
        var audioManager = gameObject.AddComponent<AudioManager>();
        audioManager.Init(this);

        new GameObject("Road").AddComponent<RoadScroller>();
        var spawner = new GameObject("Traffic Spawner").AddComponent<TrafficSpawner>();

        var ui = gameObject.AddComponent<UIManager>();
        ui.Build();

        gm.Init(spawner, shake);
        gm.ShowMenu();
    }
}
