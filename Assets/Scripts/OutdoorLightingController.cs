using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OutdoorLightingController : MonoBehaviour
{
    [Header("References")]
    public TimeManager timeManager;
    public Light2D nightLight;
    public Light2D dayLight;

    [Header("Night Light")]
    public Color nightBlueColor = new Color32(0x44, 0x35, 0x93, 0xFF);   // #443593
    public Color nightDayColor = new Color32(0xFF, 0xFF, 0xFF, 0xFF);    // #FFFFFF
    public float nightLightIntensity = 0.6f;

    [Header("Day Light")]
    public Color noonColor = new Color32(0xFF, 0xEE, 0xC2, 0xFF);        // #FFEEC2
    public Color sunsetColor = new Color32(0xFF, 0x61, 0x00, 0xFF);      // #FF6100
    public Color sunriseColor = new Color32(0xFF, 0x80, 0x00, 0xFF);     // #FF8000
    public Color blackColor = new Color32(0x00, 0x00, 0x00, 0xFF);       // #000000

    public float noonIntensity = 0.5f;
    public float sunsetIntensity = 1f;
    public float sunriseIntensity = 0.7f;
    public float nightDayLightIntensity = 1f;

    void Start()
    {
        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        ApplyLighting();
    }

    void Update()
    {
        ApplyLighting();
    }

    void ApplyLighting()
    {
        if (timeManager == null)
            return;

        float hour = timeManager.currentTime / 60f;

        ApplyNightLight(hour);
        ApplyDayLight(hour);
    }

    void ApplyNightLight(float hour)
    {
        if (nightLight == null)
            return;

        nightLight.intensity = nightLightIntensity;

        if (hour >= 20f || hour < 5f)
        {
            nightLight.color = nightBlueColor;
        }
        else if (hour >= 5f && hour < 6f)
        {
            float t = Mathf.InverseLerp(5f, 6f, hour);
            nightLight.color = Color.Lerp(nightBlueColor, nightDayColor, t);
        }
        else if (hour >= 6f && hour < 18f)
        {
            nightLight.color = nightDayColor;
        }
        else if (hour >= 18f && hour < 20f)
        {
            float t = Mathf.InverseLerp(18f, 20f, hour);
            nightLight.color = Color.Lerp(nightDayColor, nightBlueColor, t);
        }
    }

    void ApplyDayLight(float hour)
    {
        if (dayLight == null)
            return;

        if (hour >= 9f && hour < 16f)
        {
            dayLight.color = noonColor;
            dayLight.intensity = noonIntensity;
        }
        else if (hour >= 16f && hour < 18f)
        {
            float t = Mathf.InverseLerp(16f, 18f, hour);
            dayLight.color = Color.Lerp(noonColor, sunsetColor, t);
            dayLight.intensity = Mathf.Lerp(noonIntensity, sunsetIntensity, t);
        }
        else if (hour >= 18f && hour < 20f)
        {
            float t = Mathf.InverseLerp(18f, 20f, hour);
            dayLight.color = Color.Lerp(sunsetColor, blackColor, t);
            dayLight.intensity = nightDayLightIntensity;
        }
        else if (hour >= 20f || hour < 5f)
        {
            dayLight.color = blackColor;
            dayLight.intensity = nightDayLightIntensity;
        }
        else if (hour >= 5f && hour < 7f)
        {
            float t = Mathf.InverseLerp(5f, 7f, hour);
            dayLight.color = Color.Lerp(blackColor, sunriseColor, t);
            dayLight.intensity = Mathf.Lerp(nightDayLightIntensity, sunriseIntensity, t);
        }
        else if (hour >= 7f && hour < 9f)
        {
            float t = Mathf.InverseLerp(7f, 9f, hour);
            dayLight.color = Color.Lerp(sunriseColor, noonColor, t);
            dayLight.intensity = Mathf.Lerp(sunriseIntensity, noonIntensity, t);
        }
    }
}