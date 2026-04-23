using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class UniversityInteractable : MonoBehaviour
{
    [Header("Stat Changes Per 30 Minutes")]
    public int energyChange;
    public int moodChange;
    public int socialChange;
    public int anxietyChange;
    public int cleanlinessChange;

    [Header("Tutorial Settings")]
    public int tutorialDurationMinutes = 240;

    [Header("References")]
    public ActionNotificationUI actionNotificationUI;
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TaskManager taskManager;
    public TimeManager timeManager;
    public AudioManager audioManager;

    private TutorialManager tutorialManager;
    private bool playerInRange = false;

    void Start()
    {
        tutorialManager = FindObjectOfType<TutorialManager>();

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

        if (audioManager == null)
            audioManager = FindObjectOfType<AudioManager>();
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
            Interact();
    }

    void Interact()
    {
        if (playerData == null || timeManager == null)
            return;

        if (timeManager.day == 0)
            HandleTutorialUniversity();
        else
            HandleScheduledUniversity();
    }

    void HandleTutorialUniversity()
    {
        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        List<string> patternNotes = new List<string>();
        int totalMinutes = tutorialDurationMinutes;
        int blocks = Mathf.Max(1, Mathf.CeilToInt(totalMinutes / 30f));

        for (int i = 0; i < blocks; i++)
        {
            ActivityStatChanges baseChanges = new ActivityStatChanges(
                energyChange,
                moodChange,
                socialChange,
                anxietyChange,
                cleanlinessChange
            );

            ActivityStatChanges finalChanges = baseChanges;

            if (multiplierManager != null)
            {
                finalChanges = multiplierManager.GetModifiedChanges("university", baseChanges);

                if (i == 0)
                {
                    multiplierManager.AddPatternNotes(
                        "university",
                        startSnapshot,
                        baseChanges,
                        finalChanges,
                        patternNotes
                    );
                }

                multiplierManager.RegisterActivityBlock("university");
            }

            playerData.ModifyStats(
                finalChanges.energyChange,
                finalChanges.moodChange,
                finalChanges.socialChange,
                finalChanges.anxietyChange,
                finalChanges.cleanlinessChange
            );
        }

        playerData.ModifyStats(0, 0, 0, 35, 0);

        timeManager.AdvanceMinutes(totalMinutes);
        playerData.TrackAction("university");

        if (tutorialManager != null)
            tutorialManager.NotifyAction("university");

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        string universityVerb = Random.value < 0.5f ? "attended a class" : "attended a lecture";

        playerData.RecordStructuredActionLog(
            universityVerb,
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
                universityVerb == "attended a class"
                    ? "You attended a class for 4 hours."
                    : "You attended a lecture for 4 hours."
            );
        }
    }

    void HandleScheduledUniversity()
    {
        if (taskManager == null)
            return;

        TaskManager.UniversityAttendanceResult result;
        bool canAttend = taskManager.TryRegisterUniversityAttendance(out result);

        if (!canAttend)
        {
            if (actionNotificationUI != null && !string.IsNullOrEmpty(result.notificationMessage))
                actionNotificationUI.ShowMessage(result.notificationMessage);

            return;
        }

        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        List<string> patternNotes = new List<string>();

        if (result.arrivedEarly)
        {
            patternNotes.Add(
                $"Pattern noted: The player attended class early. The class was scheduled for {FormatClock(result.scheduledStartMinutes)} and the player attended at {FormatClock(result.attendedAtMinutes)}."
            );
        }
        else if (result.arrivedOnTime)
        {
            patternNotes.Add(
                $"Pattern noted: The player attended class on time. The class was scheduled for {FormatClock(result.scheduledStartMinutes)} and the player attended at {FormatClock(result.attendedAtMinutes)}."
            );
        }
        else if (result.arrivedLate)
        {
            patternNotes.Add(
                $"Pattern noted: The player attended class late. The class was scheduled for {FormatClock(result.scheduledStartMinutes)} and the player attended at {FormatClock(result.attendedAtMinutes)}."
            );
        }

        int totalMinutes = Mathf.Max(0, result.remainingDurationMinutes);
        int blocks = Mathf.Max(1, Mathf.CeilToInt(totalMinutes / 30f));

        for (int i = 0; i < blocks; i++)
        {
            ActivityStatChanges baseChanges = new ActivityStatChanges(
                energyChange,
                moodChange,
                socialChange,
                anxietyChange,
                cleanlinessChange
            );

            ActivityStatChanges finalChanges = baseChanges;

            if (multiplierManager != null)
            {
                finalChanges = multiplierManager.GetModifiedChanges("university", baseChanges);

                if (i == 0)
                {
                    multiplierManager.AddPatternNotes(
                        "university",
                        startSnapshot,
                        baseChanges,
                        finalChanges,
                        patternNotes
                    );
                }

                multiplierManager.RegisterActivityBlock("university");
            }

            playerData.ModifyStats(
                finalChanges.energyChange,
                finalChanges.moodChange,
                finalChanges.socialChange,
                finalChanges.anxietyChange,
                finalChanges.cleanlinessChange
            );
        }

        playerData.ModifyStats(0, 0, 0, 35, 0);

        playerData.TrackAction("university");
        timeManager.AdvanceMinutes(totalMinutes);

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        string universityVerb = Random.value < 0.5f ? "attended a class" : "attended a lecture";

        playerData.RecordStructuredActionLog(
            universityVerb,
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
            if (result.arrivedLate)
                actionNotificationUI.ShowMessage("You attended your university class late.");
            else
                actionNotificationUI.ShowMessage("You attended your university class.");
        }
    }

    string FormatClock(int minutes)
    {
        int hours = minutes / 60;
        int mins = minutes % 60;
        return hours.ToString("00") + ":" + mins.ToString("00");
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