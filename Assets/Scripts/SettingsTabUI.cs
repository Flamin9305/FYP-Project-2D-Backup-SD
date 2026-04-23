using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsTabUI : MonoBehaviour
{
    [Header("References")]
    public GameSettingsManager settingsManager;

    [Header("SFX")]
    public Slider sfxSlider;
    public TMP_Text sfxValueText;

    [Header("Music")]
    public Slider musicSlider;
    public TMP_Text musicValueText;

    [Header("Game Speed")]
    public Slider speedSlider;
    public TMP_Text speedValueText;
    public TMP_Text speedInfoText;

    [Header("Brightness")]
    public Slider brightnessSlider;
    public TMP_Text brightnessValueText;

    void Start()
    {
        if (settingsManager == null)
            settingsManager = FindObjectOfType<GameSettingsManager>();

        SetupSlider(sfxSlider, OnSfxChanged, 0f, 100f);
        SetupSlider(musicSlider, OnMusicChanged, 0f, 100f);
        SetupSlider(speedSlider, OnSpeedChanged, 1f, 60f);
        SetupSlider(brightnessSlider, OnBrightnessChanged, 0f, 100f);

        if (speedInfoText != null)
            speedInfoText.text = "Set how many real life seconds pass for 1 in game minute.";
        RefreshUIFromSavedSettings();
    }

    void SetupSlider(Slider slider, UnityEngine.Events.UnityAction<float> callback, float minValue, float maxValue)
    {
        if (slider == null)
            return;

        slider.minValue = minValue;
        slider.maxValue = maxValue;
        slider.wholeNumbers = true;

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(callback);
    }

    void RefreshUIFromSavedSettings()
    {
        if (settingsManager == null)
            return;

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(settingsManager.GetSfxVolume());

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(settingsManager.GetMusicVolume());

        if (speedSlider != null)
            speedSlider.SetValueWithoutNotify(settingsManager.GetGameSpeed());

        if (brightnessSlider != null)
            brightnessSlider.SetValueWithoutNotify(settingsManager.GetBrightness());

        RefreshTexts();
        settingsManager.ApplyAllSettings();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(settingsManager.GetSfxVolume());
            AudioManager.Instance.SetMusicVolume(settingsManager.GetMusicVolume());
        }
    }

    void RefreshTexts()
    {
        if (settingsManager == null)
            return;

        if (sfxValueText != null)
            sfxValueText.text = Mathf.RoundToInt(settingsManager.GetSfxVolume()).ToString();

        if (musicValueText != null)
            musicValueText.text = Mathf.RoundToInt(settingsManager.GetMusicVolume()).ToString();

        if (speedValueText != null)
            speedValueText.text = Mathf.RoundToInt(settingsManager.GetGameSpeed()).ToString();

        if (brightnessValueText != null)
            brightnessValueText.text = Mathf.RoundToInt(settingsManager.GetBrightness()).ToString();
    }

    void OnSfxChanged(float value)
    {
        if (settingsManager == null)
            return;

        settingsManager.SetSfxVolume(value);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSfxVolume(value);

        RefreshTexts();
    }

    void OnMusicChanged(float value)
    {
        if (settingsManager == null)
            return;

        settingsManager.SetMusicVolume(value);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(value);

        RefreshTexts();
    }

    void OnSpeedChanged(float value)
    {
        if (settingsManager == null)
            return;

        settingsManager.SetGameSpeed(value);
        RefreshTexts();
    }

    void OnBrightnessChanged(float value)
    {
        if (settingsManager == null)
            return;

        settingsManager.SetBrightness(value);
        RefreshTexts();
    }
}