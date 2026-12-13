using UnityEngine;

/// <summary>
/// مسؤول عن كل الصوت: موسيقى الخلفية، صوت الموتور، والمؤثرات.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    AudioSource music, engine, sfx;
    AudioClip crashClip, pointClip, coinClip, clickClip;
    float engineTargetVolume;
    float engineTargetPitch = 1f;
    bool muted;

    public void Init(GameBootstrap b)
    {
        Instance = this;

        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = 0.3f;
        music.clip = b.musicClip != null ? b.musicClip : SoundFactory.Music();
        music.Play();

        engine = gameObject.AddComponent<AudioSource>();
        engine.playOnAwake = false;
        engine.loop = true;
        engine.volume = 0f;
        engine.clip = b.engineClip != null ? b.engineClip : SoundFactory.Engine();
        engine.Play();

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;

        crashClip = b.crashClip != null ? b.crashClip : SoundFactory.Crash();
        pointClip = b.pointClip != null ? b.pointClip : SoundFactory.Point();
        coinClip = b.coinClip != null ? b.coinClip : SoundFactory.Coin();
        clickClip = b.clickClip != null ? b.clickClip : SoundFactory.Click();
    }

    void Update()
    {
        // unscaledDeltaTime عشان الصوت يهدى حتى واللعبة Paused
        float dt = Time.unscaledDeltaTime;
        engine.volume = Mathf.MoveTowards(engine.volume, engineTargetVolume, dt * 0.6f);
        engine.pitch = Mathf.Lerp(engine.pitch, engineTargetPitch, dt * 3f);
    }

    /// صوت الموتور بيعلى كل ما السرعة تزيد
    public void SetEngine(bool running, float speed01)
    {
        engineTargetVolume = running ? 0.22f : 0f;
        engineTargetPitch = 0.8f + speed01 * 0.9f;
    }

    public void PlayCrash() { sfx.PlayOneShot(crashClip, 0.9f); }
    public void PlayPoint() { sfx.PlayOneShot(pointClip, 0.35f); }
    public void PlayCoin() { sfx.PlayOneShot(coinClip, 0.5f); }
    public void PlayClick() { sfx.PlayOneShot(clickClip, 0.5f); }

    public void ToggleMute()
    {
        muted = !muted;
        AudioListener.volume = muted ? 0f : 1f;
    }
}
