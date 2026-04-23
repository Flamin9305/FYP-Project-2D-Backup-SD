using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DevUIManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject devPanel;
    public TMP_Text devText;
    public Button toggleButton;

    [Header("Log UI")]
    public GameObject logPanel;
    public TMP_Text logText;
    public Button openLogButton;
    public Button endScreenOpenLogButton;
    public Button closeLogButton;

    [Header("Pause Menu Reference")]
    public GameObject pauseMenuCanvas;

    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;

    private bool isOpen = false;

    void Start()
    {
        if (devPanel != null)
            devPanel.SetActive(false);

        if (logPanel != null)
            logPanel.SetActive(false);

        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveAllListeners();
            toggleButton.onClick.AddListener(TogglePanel);
        }

        if (openLogButton != null)
        {
            openLogButton.onClick.RemoveAllListeners();
            openLogButton.onClick.AddListener(OpenLogPanel);
        }

        if (endScreenOpenLogButton != null)
        {
            endScreenOpenLogButton.onClick.RemoveAllListeners();
            endScreenOpenLogButton.onClick.AddListener(OpenLogPanel);
        }

        if (closeLogButton != null)
        {
            closeLogButton.onClick.RemoveAllListeners();
            closeLogButton.onClick.AddListener(CloseLogPanelAndOpenPauseMenu);
        }
    }

    void Update()
    {
        if (isOpen)
            UpdateUI();

        if (logPanel != null &&
            logPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseLogPanelAndOpenPauseMenu();
        }
    }

    void TogglePanel()
    {
        isOpen = !isOpen;

        if (devPanel != null)
            devPanel.SetActive(isOpen);
    }

    void UpdateUI()
    {
        if (devText == null || playerData == null || timeManager == null)
            return;

        devText.text =
            $"Energy: {playerData.energy}/{playerData.maxEnergy}\n" +
            $"Mood: {playerData.mood}/{playerData.maxMood}\n" +
            $"Social: {playerData.social}/{playerData.maxSocial}\n" +
            $"Anxiety: {playerData.anxiety}/{playerData.maxAnxiety}\n" +
            $"Cleanliness: {playerData.cleanliness}/{playerData.maxCleanliness}\n" +
            $"Hunger: {playerData.hunger}/{playerData.maxHunger}\n\n" +
            $"Time: {timeManager.GetFormattedTime()}\n" +
            $"Day: {timeManager.day}";
    }

    public void OpenLogPanel()
    {
        if (pauseMenuCanvas != null)
            pauseMenuCanvas.SetActive(false);

        if (logPanel != null)
            logPanel.SetActive(true);

        if (logText != null && playerData != null)
            logText.text = playerData.GetActionLogText();

        Time.timeScale = 0f;
    }

    public void CloseLogPanelAndOpenPauseMenu()
    {
        if (logPanel != null)
            logPanel.SetActive(false);

        if (pauseMenuCanvas != null)
            pauseMenuCanvas.SetActive(true);

        Time.timeScale = 0f;
    }
}