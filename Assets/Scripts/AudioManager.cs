using UnityEngine;

[DefaultExecutionOrder(-200)]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip jumpClip;
    private AudioClip coinClip;
    private AudioClip hurtClip;
    private AudioClip correctClip;
    private AudioClip wrongClip;
    private AudioClip chestClip;
    private AudioClip attackClip;
    private AudioClip checkpointClip;
    private AudioClip uiClip;

    private const string MusicEnabledKey = "MathRunner.Audio.MusicEnabled";
    private const string SfxEnabledKey = "MathRunner.Audio.SfxEnabled";
    private const string MusicVolumeKey = "MathRunner.Audio.MusicVolume";
    private const string SfxVolumeKey = "MathRunner.Audio.SfxVolume";
    private bool masterMuted;

    public bool MusicEnabled { get; private set; }
    public bool SfxEnabled { get; private set; }
    public float MusicVolume { get; private set; }
    public float SfxVolume { get; private set; }
    // Kept for the existing HUD pause-menu mute button.
    public bool IsMuted => masterMuted;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        MusicEnabled = PlayerPrefs.GetInt(MusicEnabledKey, 1) != 0;
        SfxEnabled = PlayerPrefs.GetInt(SfxEnabledKey, 1) != 0;
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, 0.23f));
        SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 0.72f));
        musicSource.volume = MusicVolume;
        musicSource.mute = !MusicEnabled;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = SfxVolume;
        sfxSource.mute = !SfxEnabled;

        AudioClip music = Resources.Load<AudioClip>("MathRunnerAudio/PirateTheme");
        jumpClip = Resources.Load<AudioClip>("MathRunnerAudio/Jump");
        coinClip = Resources.Load<AudioClip>("MathRunnerAudio/Coin");
        hurtClip = Resources.Load<AudioClip>("MathRunnerAudio/Hurt");
        correctClip = Resources.Load<AudioClip>("MathRunnerAudio/Correct");
        wrongClip = Resources.Load<AudioClip>("MathRunnerAudio/Wrong");
        chestClip = Resources.Load<AudioClip>("MathRunnerAudio/Chest");
        attackClip = Resources.Load<AudioClip>("MathRunnerAudio/Attack");
        checkpointClip = Resources.Load<AudioClip>("MathRunnerAudio/Checkpoint");
        uiClip = Resources.Load<AudioClip>("MathRunnerAudio/UI");

        if (music != null)
        {
            musicSource.clip = music;
            musicSource.Play();
        }
    }

    // Global temporary mute is used by the existing in-game Pause panel.
    // Independent persisted preferences are not destroyed by this shortcut.
    public void ToggleMute()
    {
        masterMuted = !masterMuted;
        ApplyAudioSettings();
    }

    public void ClearTemporaryMute()
    {
        masterMuted = false;
        ApplyAudioSettings();
    }

    public void SetMusicEnabled(bool enabled)
    {
        MusicEnabled = enabled;
        PlayerPrefs.SetInt(MusicEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }

    public void SetSfxEnabled(bool enabled)
    {
        SfxEnabled = enabled;
        PlayerPrefs.SetInt(SfxEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }

    private void ApplyAudioSettings()
    {
        if (musicSource != null)
        {
            musicSource.volume = MusicVolume;
            musicSource.mute = masterMuted || !MusicEnabled;
        }
        if (sfxSource != null)
        {
            sfxSource.volume = SfxVolume;
            sfxSource.mute = masterMuted || !SfxEnabled;
        }
    }

    private void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null && SfxEnabled && !masterMuted)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    public void PlayJump() => Play(jumpClip, 0.75f);
    public void PlayCoin() => Play(coinClip, 0.9f);
    public void PlayHurt() => Play(hurtClip, 0.9f);
    public void PlayCorrect() => Play(correctClip, 0.9f);
    public void PlayWrong() => Play(wrongClip, 0.8f);
    public void PlayChest() => Play(chestClip, 1f);
    public void PlayAttack() => Play(attackClip, 0.65f);
    public void PlayCheckpoint() => Play(checkpointClip, 0.8f);
    public void PlayUI() => Play(uiClip, 0.45f);
}
