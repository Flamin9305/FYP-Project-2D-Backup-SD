using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    [Header("Stat Changes Per 30 Minutes")]
    public int energyChange;
    public int moodChange;
    public int socialChange;
    public int anxietyChange;
    public int cleanlinessChange;

    [Header("Time")]
    public int timeIncrease = 1;

    [Header("Task")]
    public string taskID;
    public string taskName = "Activity";
    public string actionVerb = "do this activity";
    public string pastTenseVerb = "did this activity";

    [Header("Duration Slider")]
    public bool useDurationSlider = false;
    public int minDurationBlocks = 1;
    public int maxDurationBlocks = 48;

    [Header("References")]
    public ActionNotificationUI actionNotificationUI;
    public ActivityDurationUI activityDurationUI;
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TimeManager timeManager;

    private TaskManager taskManager;
    private TutorialManager tutorialManager;
    private bool playerInRange = false;

    void Start()
    {
        taskManager = FindObjectOfType<TaskManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();

        if (actionNotificationUI == null)
            actionNotificationUI = FindObjectOfType<ActionNotificationUI>();

        if (activityDurationUI == null)
            activityDurationUI = FindObjectOfType<ActivityDurationUI>();

        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (useDurationSlider)
                OpenDurationSlider();
            else
                Interact();
        }
    }

    void OpenDurationSlider()
    {
        if (activityDurationUI == null)
            return;

        activityDurationUI.OpenForActivity(
            taskID,
            taskName,
            actionVerb,
            pastTenseVerb,
            energyChange,
            moodChange,
            socialChange,
            anxietyChange,
            cleanlinessChange,
            minDurationBlocks,
            maxDurationBlocks
        );
    }

    void Interact()
    {
        if (playerData == null || timeManager == null)
            return;

        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        ActivityStatChanges baseChanges = new ActivityStatChanges(
            energyChange,
            moodChange,
            socialChange,
            anxietyChange,
            cleanlinessChange
        );

        ActivityStatChanges finalChanges = baseChanges;
        List<string> patternNotes = new List<string>();

        int startingStudyStreakBlocks = 0;

        if (taskID == "study" && multiplierManager != null)
            startingStudyStreakBlocks = multiplierManager.GetConsecutiveStudyBlocks();

        if (multiplierManager != null)
        {
            finalChanges = multiplierManager.GetModifiedChanges(taskID, baseChanges);
            multiplierManager.AddPatternNotes(
                taskID,
                startSnapshot,
                baseChanges,
                finalChanges,
                patternNotes
            );
        }

        playerData.ModifyStats(
            finalChanges.energyChange,
            finalChanges.moodChange,
            finalChanges.socialChange,
            finalChanges.anxietyChange,
            finalChanges.cleanlinessChange
        );

        timeManager.IncreaseTime(timeIncrease);

        if (taskManager != null && !string.IsNullOrEmpty(taskID))
        {
            taskManager.UpdateTaskProgress(taskID);
        }
        else if (!string.IsNullOrEmpty(taskID))
        {
            playerData.TrackAction(taskID);
        }

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock(taskID);

        if (taskID == "study" && multiplierManager != null)
        {
            int endingStudyStreakBlocks = multiplierManager.GetConsecutiveStudyBlocks();

            if (startingStudyStreakBlocks < multiplierManager.studyStreakThreshold &&
                endingStudyStreakBlocks >= multiplierManager.studyStreakThreshold)
            {
                patternNotes.Add(
                    $"Pattern noted: The player has studied for {FormatTime(endingStudyStreakBlocks)} in a row without a break."
                );
            }
        }

        if (tutorialManager != null && !string.IsNullOrEmpty(taskID))
            tutorialManager.NotifyAction(taskID);

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        string logVerb = pastTenseVerb;

        if (taskID == "shower")
            logVerb = "showered";

        playerData.RecordStructuredActionLog(
            logVerb,
            startDay,
            startTime,
            endDay,
            endTime,
            startSnapshot,
            endSnapshot,
            patternNotes
        );      

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage(BuildInteractionMessage());

        Debug.Log("Interacted with object: " + gameObject.name);
    }

    string BuildInteractionMessage()
    {
        switch (taskID)
        {
            case "study":
                return "You studied for 30 minutes.";
            case "relax":
                return "You relaxed for 30 minutes.";
            case "shower":
                return "You took a shower for 30 minutes.";
            case "university":
                return Random.value < 0.5f
                    ? "You attended a class for 4 hours."
                    : "You attended a lecture for 4 hours.";
            default:
                return $"You completed {taskID} for {FormatTime(timeIncrease)}.";
        }
    }

    string FormatTime(int units)
    {
        int totalMinutes = units * 30;
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        if (hours > 0 && minutes > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")} {minutes} minutes";
        if (hours > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")}";
        return $"{minutes} minutes";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInRange = false;
    }
}