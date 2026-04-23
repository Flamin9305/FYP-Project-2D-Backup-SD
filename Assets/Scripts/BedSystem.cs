using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class BedSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject bedPanel;
    public Button napButton;
    public Button sleepButton;
    public TextMeshProUGUI napBlockedText;
    public TextMeshProUGUI sleepBlockedText;

    [Header("Nap Availability")]
    public int napDisabledStartHour = 21;
    public int napDisabledEndHour = 9;

    [Header("Sleep Availability")]
    public int sleepDisabledStartHour = 6;
    public int sleepDisabledEndHour = 18;

    [Header("Nap Settings Per 30 Minutes")]
    public int napEnergyChange = 25;
    public int napMoodChange = 0;
    public int napSocialChange = 0;
    public int napAnxietyChange = 0;
    public int napCleanlinessChange = 0;
    public int napMinDurationBlocks = 1;
    public int napMaxDurationBlocks = 48;

    [Header("Sleep Settings")]
    public int sleepEnergyPerBlock = 7;
    public int maxSleepHours = 10;

    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;
    public ReflectionSystem reflectionSystem;
    public TaskManager taskManager;
    public ActionNotificationUI actionNotificationUI;
    public ActivityDurationUI activityDurationUI;
    public MultiplierManager multiplierManager;
    public AudioManager audioManager;

    private bool isPlayerNearby = false;
    private TutorialManager tutorialManager;

    void Start()
    {
        tutorialManager = FindObjectOfType<TutorialManager>();

        if (actionNotificationUI == null)
            actionNotificationUI = FindObjectOfType<ActionNotificationUI>();

        if (activityDurationUI == null)
            activityDurationUI = FindObjectOfType<ActivityDurationUI>();

        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();

        if (audioManager == null)
            audioManager = FindObjectOfType<AudioManager>();

        UpdateBedAvailabilityUI();
    }

    void Update()
    {
        if (isPlayerNearby && Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenBedUI();
        }
    }

    void OpenBedUI()
    {
        UpdateBedAvailabilityUI();

        if (bedPanel != null)
        {
            bedPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    void UpdateBedAvailabilityUI()
    {
        bool canNap = CanNapNow();
        bool canSleep = CanSleepNow();

        if (napButton != null)
            napButton.interactable = canNap;

        if (sleepButton != null)
            sleepButton.interactable = canSleep;

        if (napBlockedText != null)
            napBlockedText.gameObject.SetActive(!canNap);

        if (sleepBlockedText != null)
            sleepBlockedText.gameObject.SetActive(!canSleep);
    }

    bool CanNapNow()
    {
        if (timeManager == null)
            return true;

        return IsHourOutsideDisabledRange(timeManager.GetCurrentHour(), napDisabledStartHour, napDisabledEndHour);
    }

    bool CanSleepNow()
    {
        if (timeManager == null)
            return true;

        return IsHourOutsideDisabledRange(timeManager.GetCurrentHour(), sleepDisabledStartHour, sleepDisabledEndHour);
    }

    bool IsHourOutsideDisabledRange(int currentHour, int startHour, int endHour)
    {
        if (startHour == endHour)
            return false;

        if (startHour < endHour)
            return !(currentHour >= startHour && currentHour < endHour);

        return !(currentHour >= startHour || currentHour < endHour);
    }

    public void Nap()
    {
        if (!CanNapNow())
        {
            if (actionNotificationUI != null)
                actionNotificationUI.ShowMessage("I shouldn't nap at this time.");

            return;
        }

        if (bedPanel != null)
            bedPanel.SetActive(false);

        if (activityDurationUI != null)
        {
            activityDurationUI.OpenForActivity(
                "nap",
                "Nap",
                "nap",
                "napped",
                napEnergyChange,
                napMoodChange,
                napSocialChange,
                napAnxietyChange,
                napCleanlinessChange,
                napMinDurationBlocks,
                napMaxDurationBlocks
            );
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void Sleep()
    {
        if (!CanSleepNow())
        {
            if (actionNotificationUI != null)
                actionNotificationUI.ShowMessage("I shouldn't sleep now.");

            return;
        }

        if (playerData == null || timeManager == null)
        {
            CloseBedUI();
            return;
        }

        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        CloseBedUI();

        int totalSleepMinutes = CalculateSleepMinutes();

        if (totalSleepMinutes <= 0)
            return;

        int energyGain = CalculateSleepEnergyGain(totalSleepMinutes);
        int moodGain = CalculateSleepMoodChange(totalSleepMinutes);

        List<string> patternNotes = new List<string>();

        if (multiplierManager != null)
        {
            ActivityStatChanges baseChanges = new ActivityStatChanges(energyGain, moodGain, 0, 0, 0);
            ActivityStatChanges finalChanges = multiplierManager.GetModifiedChanges("sleep", baseChanges);

            multiplierManager.AddPatternNotes("sleep", startSnapshot, baseChanges, finalChanges, patternNotes);

            energyGain = finalChanges.energyChange;
            moodGain = finalChanges.moodChange;
        }

        playerData.TrackAction("sleep");
        playerData.ModifyStats(energyGain, moodGain, 0, 0, 0);

        if (tutorialManager != null)
            tutorialManager.NotifyAction("sleep");

        timeManager.AdvanceMinutes(totalSleepMinutes);

        if (taskManager != null)
            taskManager.ResetTasksFromSleep();

        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        playerData.RecordStructuredActionLog(
            "slept",
            startDay,
            startTime,
            timeManager.day,
            timeManager.currentTime,
            startSnapshot,
            endSnapshot,
            patternNotes
        );

        if (audioManager != null)
            audioManager.PlayGenericActivity();

        if (actionNotificationUI != null)
        {
            actionNotificationUI.ShowMessage($"You slept for {FormatSleepDuration(totalSleepMinutes)}.");
        }
    }

    int CalculateSleepMinutes()
    {
        if (timeManager == null)
            return 0;

        int minutesUntilMorning = timeManager.GetMinutesUntilTargetTime(6, 0);
        int maxSleepMinutes = maxSleepHours * 60;

        return Mathf.Min(minutesUntilMorning, maxSleepMinutes);
    }

    int CalculateSleepEnergyGain(int totalSleepMinutes)
    {
        float halfHourBlocks = totalSleepMinutes / 30f;
        return Mathf.RoundToInt(halfHourBlocks * sleepEnergyPerBlock);
    }

    int CalculateSleepMoodChange(int totalSleepMinutes)
    {
        float hoursSlept = totalSleepMinutes / 60f;

        if (hoursSlept < 1f)
            return -30;

        if (hoursSlept < 6f)
            return Mathf.RoundToInt(-(30f / hoursSlept));

        if (hoursSlept < 7f)
            return 0;

        if (hoursSlept <= 8f)
            return 10;

        return 15;
    }

    string FormatSleepDuration(int totalSleepMinutes)
    {
        int hours = totalSleepMinutes / 60;
        int minutes = totalSleepMinutes % 60;

        if (hours > 0 && minutes > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")} {minutes} minutes";

        if (hours > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")}";

        return $"{minutes} minutes";
    }

    public void Cancel()
    {
        if (actionNotificationUI != null)
        {
            actionNotificationUI.ShowMessage("You decided not to nap or sleep.");
        }

        CloseBedUI();
    }

    void CloseBedUI()
    {
        if (bedPanel != null)
        {
            bedPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerNearby = false;
    }
}