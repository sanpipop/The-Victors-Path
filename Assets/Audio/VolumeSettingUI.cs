using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VolumeSettingUI : MonoBehaviour
{
    [Header("BGM")]
    public Slider bgmSlider;
    public TextMeshProUGUI bgmPercentText;
    public Button bgmButton;
    public TextMeshProUGUI bgmOnOffText;

    [Header("SFX")]
    public Slider sfxSlider;
    public TextMeshProUGUI sfxPercentText;
    public Button sfxButton;
    public TextMeshProUGUI sfxOnOffText;

    void Start()
    {
        // ===== INIT SLIDER =====
        bgmSlider.value = AudioManager.instance.musicSource.volume;
        sfxSlider.value = AudioManager.instance.sfxSource.volume;

        UpdateBGM(bgmSlider.value);
        UpdateSFX(sfxSlider.value);

        bgmSlider.onValueChanged.AddListener(UpdateBGM);
        sfxSlider.onValueChanged.AddListener(UpdateSFX);

        // ===== INIT BUTTON =====
        bgmButton.onClick.AddListener(OnBGMToggle);
        sfxButton.onClick.AddListener(OnSFXToggle);

        UpdateToggleText();
    }

    // ===== BUTTON =====
    void OnBGMToggle()
    {
        bool isOn = AudioManager.instance.ToggleBGM();
        bgmOnOffText.text = isOn ? "ON" : "OFF";
    }

    void OnSFXToggle()
    {
        bool isOn = AudioManager.instance.ToggleSFX();
        sfxOnOffText.text = isOn ? "ON" : "OFF";
    }

    // ===== SLIDER =====
    void UpdateBGM(float value)
    {
        AudioManager.instance.SetBGMVolume(value);
        bgmPercentText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    void UpdateSFX(float value)
    {
        AudioManager.instance.SetSFXVolume(value);
        sfxPercentText.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    // ===== INIT TEXT =====
    void UpdateToggleText()
    {
        bool bgmMuted = PlayerPrefs.GetInt("BGM_MUTE", 0) == 1;
        bool sfxMuted = PlayerPrefs.GetInt("SFX_MUTE", 0) == 1;

        bgmOnOffText.text = bgmMuted ? "OFF" : "ON";
        sfxOnOffText.text = sfxMuted ? "OFF" : "ON";
    }
}
