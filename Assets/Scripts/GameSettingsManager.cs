using UnityEngine;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance;

    [Header("Current Settings Values")]
    [Range(0f, 100f)] public float sfxVolume = 100f;
    [Range(0f, 100f)] public float musicVolume = 100f;
    [Range(1f, 60f)] public float gameSpeedValue = 2f;
    [Range(0f, 100f)] public float brightnessValue = 100f;

    [Header("References")]
    public TimeManager timeManager;
    public Image brightnessOverlay;

    private const string SfxKey = "Settings_SFX";
    private const string MusicKey = "Settings_Music";
    private const string SpeedKey = "Settings_Speed";
    private const string BrightnessKey = "Settings_Brightness";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
        FindReferencesIfNeeded();
        ApplyAllSettings();
    }

    void Start()
    {
        FindReferencesIfNeeded();
        ApplyAllSettings();
    }

    void FindReferencesIfNeeded()
    {
        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (brightnessOverlay == null)
        {
            GameObject overlayObject = GameObject.FindWithTag("BrightnessOverlay");
            if (overlayObject != null)
                brightnessOverlay = overlayObject.GetComponent<Image>();
        }
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp(value, 0f, 100f);
        SaveSettings();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp(value, 0f, 100f);
        SaveSettings();
    }

        public void SetGameSpeed(float value)
        {
            gameSpeedValue = Mathf.Clamp(value, 1f, 60f);
            ApplyGameSpeed();
            SaveSettings();
        }

    public void SetBrightness(float value)
    {
        brightnessValue = Mathf.Clamp(value, 0f, 100f);
        ApplyBrightness();
        SaveSettings();
    }

    public float GetSfxVolume()
    {
        return sfxVolume;
    }

    public float GetMusicVolume()
    {
        return musicVolume;
    }

    public float GetGameSpeed()
    {
        return gameSpeedValue;
    }

    public float GetBrightness()
    {
        return brightnessValue;
    }

    public float GetSfxVolumeNormalized()
    {
        return sfxVolume / 100f;
    }

    public float GetMusicVolumeNormalized()
    {
        return musicVolume / 100f;
    }

    public void ApplyAllSettings()
    {
        FindReferencesIfNeeded();
        ApplyGameSpeed();
        ApplyBrightness();
    }

        void ApplyGameSpeed()
    {
        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (timeManager == null)
            return;

        timeManager.passiveWaitSeconds = gameSpeedValue;
    }
    

    void ApplyBrightness()
    {
        if (brightnessOverlay == null)
        {
            GameObject overlayObject = GameObject.FindWithTag("BrightnessOverlay");
            if (overlayObject != null)
                brightnessOverlay = overlayObject.GetComponent<Image>();
        }

        if (brightnessOverlay == null)
            return;

        Color color = brightnessOverlay.color;

        float darknessAlpha = Mathf.Lerp(0.75f, 0f, brightnessValue / 100f);
        color.a = darknessAlpha;

        brightnessOverlay.color = color;
    }

    void SaveSettings()
    {
        PlayerPrefs.SetFloat(SfxKey, sfxVolume);
        PlayerPrefs.SetFloat(MusicKey, musicVolume);
        PlayerPrefs.SetFloat(SpeedKey, gameSpeedValue);
        PlayerPrefs.SetFloat(BrightnessKey, brightnessValue);
        PlayerPrefs.Save();
    }

    void LoadSettings()
    {
        sfxVolume = PlayerPrefs.GetFloat(SfxKey, 100f);
        musicVolume = PlayerPrefs.GetFloat(MusicKey, 100f);
        gameSpeedValue = PlayerPrefs.GetFloat(SpeedKey, 2f);
        brightnessValue = PlayerPrefs.GetFloat(BrightnessKey, 100f);
    }
}