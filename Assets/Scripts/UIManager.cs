using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;

    [Header("UI Elements")]
    public TextMeshProUGUI energyText;
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI timeText;

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerData != null)
        {
            energyText.text = "Energy: " + playerData.energy + "%";
        }

        if (timeManager != null)
        {
            dayText.text = "Day: " + timeManager.day;
            timeText.text = timeManager.GetFormattedTime();
        }
    }
}