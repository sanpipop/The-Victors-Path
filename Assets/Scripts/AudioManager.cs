using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Source")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip bgm;

    [Header("SFX")]
    public AudioClip slashNormal;
    public AudioClip slashHigh;
    public AudioClip waveSlash;
    public AudioClip jump;
    public AudioClip slide;
    public AudioClip collectItem;
    public AudioClip hitObstacle;
    public AudioClip playerHurt;
    public AudioClip playerDie;

    const string BGM_VOL_KEY = "BGM_VOLUME";
    const string SFX_VOL_KEY = "SFX_VOLUME";
    const string BGM_MUTE_KEY = "BGM_MUTE";
    const string SFX_MUTE_KEY = "SFX_MUTE";

    float lastBGMVolume = 1f;
    float lastSFXVolume = 1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadVolume();
        PlayBGM();
    }

    // ===== MUSIC =====
    public void PlayBGM()
    {
        if (!musicSource.isPlaying)
        {
            musicSource.clip = bgm;
            musicSource.Play();
        }
    }

    // ===== SFX =====
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    // ===== SLIDER =====
    public void SetBGMVolume(float value)
    {
        musicSource.volume = value;
        lastBGMVolume = value;
        PlayerPrefs.SetFloat(BGM_VOL_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
        lastSFXVolume = value;
        PlayerPrefs.SetFloat(SFX_VOL_KEY, value);
    }

    // ===== BUTTON TOGGLE (สลับเอง) =====
    public bool ToggleBGM()
    {
        bool isMuted = PlayerPrefs.GetInt(BGM_MUTE_KEY, 0) == 1;

        if (isMuted)
        {
            musicSource.volume = lastBGMVolume;
            PlayerPrefs.SetInt(BGM_MUTE_KEY, 0);
            return true; // ON
        }
        else
        {
            lastBGMVolume = musicSource.volume;
            musicSource.volume = 0f;
            PlayerPrefs.SetInt(BGM_MUTE_KEY, 1);
            return false; // OFF
        }
    }

    public bool ToggleSFX()
    {
        bool isMuted = PlayerPrefs.GetInt(SFX_MUTE_KEY, 0) == 1;

        if (isMuted)
        {
            sfxSource.volume = lastSFXVolume;
            PlayerPrefs.SetInt(SFX_MUTE_KEY, 0);
            return true;
        }
        else
        {
            lastSFXVolume = sfxSource.volume;
            sfxSource.volume = 0f;
            PlayerPrefs.SetInt(SFX_MUTE_KEY, 1);
            return false;
        }
    }

    void LoadVolume()
    {
        float bgmVol = PlayerPrefs.GetFloat(BGM_VOL_KEY, 1f);
        float sfxVol = PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);

        int bgmMute = PlayerPrefs.GetInt(BGM_MUTE_KEY, 0);
        int sfxMute = PlayerPrefs.GetInt(SFX_MUTE_KEY, 0);

        lastBGMVolume = bgmVol;
        lastSFXVolume = sfxVol;

        musicSource.volume = (bgmMute == 1) ? 0f : bgmVol;
        sfxSource.volume = (sfxMute == 1) ? 0f : sfxVol;
    }
}
