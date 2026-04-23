using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ActivityDurationUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public TMP_Text titleText;
    public Slider durationSlider;
    public TMP_Text previewText;
    public Button confirmButton;
    public Button cancelButton;

    [Header("References")]
    public ActionNotificationUI actionNotificationUI;
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TaskManager taskManager;
    public TimeManager timeManager;
    public TutorialManager tutorialManager;
    public AudioManager audioManager;

    private string currentTaskID;
    private string currentTaskName;
    private string currentActionVerb;
    private string currentPastTenseVerb;

    private int currentEnergyChange;
    private int currentMoodChange;
    private int currentSocialChange;
    private int currentAnxietyChange;
    private int currentCleanlinessChange;

    private bool isOpen = false;
    private bool isInitialized = false;

    void Awake()
    {
        InitializeIfNeeded();
    }

    void Start()
    {
        InitializeIfNeeded();
    }

    void InitializeIfNeeded()
    {
        if (isInitialized)
            return;

        if (actionNotificationUI == null)
            actionNotificationUI = FindObjectOfType<ActionNotificationUI>();

        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();

        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (taskManager == null)
            taskManager = FindObjectOfType<TaskManager>();

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (tutorialManager == null)
            tutorialManager = FindObjectOfType<TutorialManager>();
        
        if (audioManager == null)
            audioManager = FindObjectOfType<AudioManager>();

        if (durationSlider != null)
        {
            durationSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
            durationSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveListener(ConfirmSelection);
            confirmButton.onClick.AddListener(ConfirmSelection);
        }

        if (cancelButton != null)
        {
            cancelButton.onClick.RemoveListener(CancelSelection);
            cancelButton.onClick.AddListener(CancelSelection);
        }

        if (panel != null)
            panel.SetActive(false);

        isInitialized = true;
    }

    public void OpenForActivity(
        string taskID,
        string taskName,
        string actionVerb,
        string pastTenseVerb,
        int energyChange,
        int moodChange,
        int socialChange,
        int anxietyChange,
        int cleanlinessChange,
        int minBlocks,
        int maxBlocks)
    {
        InitializeIfNeeded();

        currentTaskID = taskID;
        currentTaskName = taskName;
        currentActionVerb = actionVerb;
        currentPastTenseVerb = pastTenseVerb;

        currentEnergyChange = energyChange;
        currentMoodChange = moodChange;
        currentSocialChange = socialChange;
        currentAnxietyChange = anxietyChange;
        currentCleanlinessChange = cleanlinessChange;

        if (titleText != null)
            titleText.text = currentTaskName;

        if (durationSlider != null)
        {
            durationSlider.wholeNumbers = true;
            durationSlider.minValue = Mathf.Max(1, minBlocks);
            durationSlider.maxValue = Mathf.Max(durationSlider.minValue, maxBlocks);
            durationSlider.SetValueWithoutNotify(durationSlider.minValue);
        }

        if (panel != null)
            panel.SetActive(true);

        isOpen = true;
        Time.timeScale = 0f;

        Canvas.ForceUpdateCanvases();
        UpdatePreviewText();
    }

    void OnSliderValueChanged(float value)
    {
        if (!isOpen)
            return;

        UpdatePreviewText();
    }

    void UpdatePreviewText()
    {
        if (previewText == null || timeManager == null || durationSlider == null)
            return;

        int selectedBlocks = Mathf.RoundToInt(durationSlider.value);
        int totalMinutes = selectedBlocks * 30;

        string startTime = timeManager.GetFormattedTime();
        string endTime = timeManager.GetFormattedTimeAfterMinutes(totalMinutes);

        previewText.text = $"You will {currentActionVerb} from {startTime} until {endTime}.";
    }

    void ConfirmSelection()
    {
        if (!isOpen || durationSlider == null || timeManager == null || playerData == null)
            return;

        int selectedBlocks = Mathf.RoundToInt(durationSlider.value);

        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        List<string> patternNotes = new List<string>();

        int startingStudyStreakBlocks = 0;

        if (currentTaskID == "study" && multiplierManager != null)
            startingStudyStreakBlocks = multiplierManager.GetConsecutiveStudyBlocks();

        for (int i = 0; i < selectedBlocks; i++)
        {
            ActivityStatChanges baseChanges = new ActivityStatChanges(
                currentEnergyChange,
                currentMoodChange,
                currentSocialChange,
                currentAnxietyChange,
                currentCleanlinessChange
            );

            ActivityStatChanges finalChanges = baseChanges;

            if (multiplierManager != null)
            {
                finalChanges = multiplierManager.GetModifiedChanges(currentTaskID, baseChanges);

                if (i == 0)
                {
                    multiplierManager.AddPatternNotes(
                        currentTaskID,
                        startSnapshot,
                        baseChanges,
                        finalChanges,
                        patternNotes
                    );
                }
            }

            playerData.ModifyStats(
                finalChanges.energyChange,
                finalChanges.moodChange,
                finalChanges.socialChange,
                finalChanges.anxietyChange,
                finalChanges.cleanlinessChange
            );

            timeManager.IncreaseTime(1);

            if (taskManager != null && !string.IsNullOrEmpty(currentTaskID))
            {
                taskManager.UpdateTaskProgress(currentTaskID);
            }
            else if (!string.IsNullOrEmpty(currentTaskID))
            {
                playerData.TrackAction(currentTaskID);
            }

            if (multiplierManager != null)
            {
                multiplierManager.RegisterActivityBlock(currentTaskID);
            }
        }

        if (currentTaskID == "study" && multiplierManager != null)
        {
            int endingStudyStreakBlocks = multiplierManager.GetConsecutiveStudyBlocks();

            if (startingStudyStreakBlocks < multiplierManager.studyStreakThreshold &&
                endingStudyStreakBlocks >= multiplierManager.studyStreakThreshold)
            {
                patternNotes.Add(
                    $"Pattern noted: The player has studied for {FormatDuration(endingStudyStreakBlocks)} in a row without a break."
                );
            }
        }
        
        if (tutorialManager != null && !string.IsNullOrEmpty(currentTaskID))
        {
            tutorialManager.NotifyAction(currentTaskID);
        }

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        playerData.RecordStructuredActionLog(
            currentPastTenseVerb,
            startDay,
            startTime,
            endDay,
            endTime,
            startSnapshot,
            endSnapshot,
            patternNotes
        );

        if (audioManager != null)
            audioManager.PlayGenericActivity();

        if (actionNotificationUI != null)
        {
            actionNotificationUI.ShowMessage(
                $"You {currentPastTenseVerb} for {FormatDuration(selectedBlocks)}."
            );
        }

        ClosePanel();
    }

    void CancelSelection()
    {
        if (actionNotificationUI != null && !string.IsNullOrEmpty(currentActionVerb))
        {
            actionNotificationUI.ShowMessage($"You decided not to {currentActionVerb}.");
        }

        ClosePanel();
    }

    void ClosePanel()
    {
        if (panel != null)
            panel.SetActive(false);

        isOpen = false;
        Time.timeScale = 1f;
    }

    string FormatDuration(int blocks)
    {
        int totalMinutes = blocks * 30;
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        if (hours > 0 && minutes > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")} {minutes} minutes";

        if (hours > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")}";

        return $"{minutes} minutes";
    }
}