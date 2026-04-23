using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FinalStatsBarsUI : MonoBehaviour
{
    [Header("References")]
    public PlayerData playerData;

    [Header("Bar Fill Images")]
    public Image moodFill;
    public Image anxietyFill;
    public Image energyFill;
    public Image hungerFill;
    public Image socialFill;
    public Image cleanlinessFill;

    [Header("Percentage Text")]
    public TMP_Text moodPercentText;
    public TMP_Text anxietyPercentText;
    public TMP_Text energyPercentText;
    public TMP_Text hungerPercentText;
    public TMP_Text socialPercentText;
    public TMP_Text cleanlinessPercentText;

    [Header("Animation")]
    public float fillLerpSpeed = 6f;
    public float colorLerpSpeed = 6f;

    private float displayedMood;
    private float displayedAnxiety;
    private float displayedEnergy;
    private float displayedHunger;
    private float displayedSocial;
    private float displayedCleanliness;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        SetImmediateValues();
    }

    void OnEnable()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        SetImmediateValues();
    }

    void Update()
    {
        if (playerData == null)
            return;

        UpdateStatBar(
            ref displayedMood,
            GetNormalized(playerData.mood, playerData.maxMood),
            moodFill,
            moodPercentText,
            GetMoodColor(playerData.mood, playerData.maxMood)
        );

        UpdateStatBar(
            ref displayedAnxiety,
            GetNormalized(playerData.anxiety, playerData.maxAnxiety),
            anxietyFill,
            anxietyPercentText,
            GetAnxietyColor(playerData.anxiety, playerData.maxAnxiety)
        );

        UpdateStatBar(
            ref displayedEnergy,
            GetNormalized(playerData.energy, playerData.maxEnergy),
            energyFill,
            energyPercentText,
            Color.Lerp(HexToColor("#F4A875"), HexToColor("#FFD500"), GetNormalized(playerData.energy, playerData.maxEnergy))
        );

        UpdateStatBar(
            ref displayedHunger,
            GetNormalized(playerData.hunger, playerData.maxHunger),
            hungerFill,
            hungerPercentText,
            Color.Lerp(HexToColor("#AF6E6E"), HexToColor("#FFA91F"), GetNormalized(playerData.hunger, playerData.maxHunger))
        );

        UpdateStatBar(
            ref displayedSocial,
            GetNormalized(playerData.social, playerData.maxSocial),
            socialFill,
            socialPercentText,
            HexToColor("#00E5FF")
        );

        UpdateStatBar(
            ref displayedCleanliness,
            GetNormalized(playerData.cleanliness, playerData.maxCleanliness),
            cleanlinessFill,
            cleanlinessPercentText,
            Color.Lerp(HexToColor("#A1BCDE"), HexToColor("#00A2FF"), GetNormalized(playerData.cleanliness, playerData.maxCleanliness))
        );
    }

    void SetImmediateValues()
    {
        if (playerData == null)
            return;

        displayedMood = GetNormalized(playerData.mood, playerData.maxMood);
        displayedAnxiety = GetNormalized(playerData.anxiety, playerData.maxAnxiety);
        displayedEnergy = GetNormalized(playerData.energy, playerData.maxEnergy);
        displayedHunger = GetNormalized(playerData.hunger, playerData.maxHunger);
        displayedSocial = GetNormalized(playerData.social, playerData.maxSocial);
        displayedCleanliness = GetNormalized(playerData.cleanliness, playerData.maxCleanliness);

        ApplyImmediate(moodFill, displayedMood, GetMoodColor(playerData.mood, playerData.maxMood), moodPercentText);
        ApplyImmediate(anxietyFill, displayedAnxiety, GetAnxietyColor(playerData.anxiety, playerData.maxAnxiety), anxietyPercentText);
        ApplyImmediate(energyFill, displayedEnergy, Color.Lerp(HexToColor("#F4A875"), HexToColor("#FFD500"), displayedEnergy), energyPercentText);
        ApplyImmediate(hungerFill, displayedHunger, Color.Lerp(HexToColor("#AF6E6E"), HexToColor("#FFA91F"), displayedHunger), hungerPercentText);
        ApplyImmediate(socialFill, displayedSocial, HexToColor("#00E5FF"), socialPercentText);
        ApplyImmediate(cleanlinessFill, displayedCleanliness, Color.Lerp(HexToColor("#A1BCDE"), HexToColor("#00A2FF"), displayedCleanliness), cleanlinessPercentText);
    }

    void ApplyImmediate(Image fillImage, float fillAmount, Color targetColor, TMP_Text percentText)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = fillAmount;
            fillImage.color = targetColor;
        }

        if (percentText != null)
        {
            percentText.text = Mathf.RoundToInt(fillAmount * 100f) + "%";
        }
    }

    void UpdateStatBar(ref float displayedValue, float targetValue, Image fillImage, TMP_Text percentText, Color targetColor)
    {
        displayedValue = Mathf.Lerp(displayedValue, targetValue, Time.unscaledDeltaTime * fillLerpSpeed);

        if (fillImage != null)
        {
            fillImage.fillAmount = displayedValue;
            fillImage.color = Color.Lerp(fillImage.color, targetColor, Time.unscaledDeltaTime * colorLerpSpeed);
        }

        if (percentText != null)
        {
            percentText.text = Mathf.RoundToInt(targetValue * 100f) + "%";
        }
    }

    float GetNormalized(int currentValue, int maxValue)
    {
        if (maxValue <= 0)
            return 0f;

        return Mathf.Clamp01((float)currentValue / maxValue);
    }

    Color GetMoodColor(int currentValue, int maxValue)
    {
        float normalized = GetNormalized(currentValue, maxValue);

        Color low = HexToColor("#FF0011");
        Color mid = HexToColor("#FF8C00");
        Color high = HexToColor("#1AFF00");

        if (normalized <= 0.5f)
            return Color.Lerp(low, mid, normalized / 0.5f);

        return Color.Lerp(mid, high, (normalized - 0.5f) / 0.5f);
    }

    Color GetAnxietyColor(int currentValue, int maxValue)
    {
        float normalized = GetNormalized(currentValue, maxValue);

        Color low = HexToColor("#1AFF00");
        Color mid = HexToColor("#FF8C00");
        Color high = HexToColor("#FF0011");

        if (normalized <= 0.5f)
            return Color.Lerp(low, mid, normalized / 0.5f);

        return Color.Lerp(mid, high, (normalized - 0.5f) / 0.5f);
    }

    Color HexToColor(string hex)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(hex, out color))
            return color;

        return Color.white;
    }
}