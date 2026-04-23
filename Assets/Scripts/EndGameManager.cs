using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    [Header("End Game Settings")]
    public int endTriggerDay = 8;
    public string mainMenuSceneName = "Main Menu";

    [Header("End Screen UI")]
    public GameObject blackOverlay;
    public GameObject endGamePanel;
    public TMP_Text summaryText;
    public Button openLogButton;
    public Button returnToMenuButton;

    [Header("Log UI")]
    public GameObject logPanel;
    public TMP_Text logText;
    public Button closeLogButton;
    public Button downloadLogButton;

    [Header("Download Confirmation UI")]
    public GameObject downloadConfirmationPanel;
    public TMP_Text downloadConfirmationText;

    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;
    public TaskManager taskManager;

    private bool hasEnded = false;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();
        
        if (taskManager == null)
            taskManager = FindObjectOfType<TaskManager>();

        if (blackOverlay != null)
            blackOverlay.SetActive(false);

        if (endGamePanel != null)
            endGamePanel.SetActive(false);

        if (logPanel != null)
            logPanel.SetActive(false);
        
        if (downloadConfirmationPanel != null)
            downloadConfirmationPanel.SetActive(false);

        if (openLogButton != null)
            openLogButton.onClick.AddListener(OpenLogPanel);

        if (returnToMenuButton != null)
            returnToMenuButton.onClick.AddListener(ReturnToMenu);

        if (closeLogButton != null)
            closeLogButton.onClick.AddListener(CloseLogPanel);

        if (downloadLogButton != null)
            downloadLogButton.onClick.AddListener(DownloadLogs);
    }

    void Update()
    {
        if (hasEnded || timeManager == null)
            return;

        if (timeManager.day >= endTriggerDay)
        {
            ShowEndScreen();
        }
    }

    void ShowEndScreen()
    {
        hasEnded = true;

        if (taskManager != null)
            taskManager.RecordFinalWeeklyGoalResult();
            
        Time.timeScale = 0f;

        if (blackOverlay != null)
            blackOverlay.SetActive(true);

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        if (summaryText != null && playerData != null)
            summaryText.text = BuildSummaryText();
    }

    string BuildSummaryText()
    {
        return
            "Thank you for playing.\n\n" +
            "Your character's final stats were:\n\n" +
            $"Energy: {playerData.energy}/{playerData.maxEnergy}\n" +
            $"Mood: {playerData.mood}/{playerData.maxMood}\n" +
            $"Social: {playerData.social}/{playerData.maxSocial}\n" +
            $"Anxiety: {playerData.anxiety}/{playerData.maxAnxiety}\n" +
            $"Cleanliness: {playerData.cleanliness}/{playerData.maxCleanliness}\n" +
            $"Hunger: {playerData.hunger}/{playerData.maxHunger}\n\n" +
            "You can open the full log of your character's actions, patterns, and multipliers using the button below.";
    }

    void OpenLogPanel()
    {
        if (logPanel != null)
            logPanel.SetActive(true);

        if (logText != null && playerData != null)
            logText.text = playerData.GetActionLogText();

        Time.timeScale = 0f;
    }

    void CloseLogPanel()
    {
        if (logPanel != null)
            logPanel.SetActive(false);

        Time.timeScale = 0f;
    }

    void DownloadLogs()
    {
        if (playerData == null)
            return;

        string fileName = "MindfulQuest_Log.txt";
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        File.WriteAllText(filePath, playerData.GetActionLogText());

        Debug.Log("Log saved to: " + filePath);

        if (downloadConfirmationPanel != null)
            downloadConfirmationPanel.SetActive(true);

        if (downloadConfirmationText != null)
            downloadConfirmationText.text = "Log saved to:\n" + filePath;
    }

    void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}