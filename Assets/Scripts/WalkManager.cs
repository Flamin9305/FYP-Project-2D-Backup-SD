using System.Collections.Generic;
using UnityEngine;

public class WalkManager : MonoBehaviour
{
    [Header("References")]
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TimeManager timeManager;
    public TaskManager taskManager;

    [Header("Per Minute Walk Effects")]
    public int energyChangePerMinute = 0;
    public int moodChangePerMinute = 1;
    public int socialChangePerMinute = 0;
    public int anxietyChangePerMinute = 0;
    public int cleanlinessChangePerMinute = 0;

    [Header("State")]
    public bool isWalking = false;

    private int walkStartDay;
    private int walkStartTime;
    private PlayerStatSnapshot walkStartSnapshot;

    private int totalEnergyChange;
    private int totalMoodChange;
    private int totalSocialChange;
    private int totalAnxietyChange;
    private int totalCleanlinessChange;

    private List<string> walkPatternNotes = new List<string>();
    private bool walkPatternsCaptured = false;
    private int walkTaskProgressMinuteCounter = 0;

    void Start()
    {
        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();

        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (taskManager == null)
            taskManager = FindObjectOfType<TaskManager>();

        if (timeManager != null)
            timeManager.OnMinutePassed += ApplyWalkEffects;
    }

    void OnDestroy()
    {
        if (timeManager != null)
            timeManager.OnMinutePassed -= ApplyWalkEffects;
    }

    public void StartWalk()
    {
        if (playerData == null || timeManager == null)
            return;

        isWalking = true;
        walkStartDay = timeManager.day;
        walkStartTime = timeManager.currentTime;
        walkStartSnapshot = playerData.GetCurrentSnapshot();

        totalEnergyChange = 0;
        totalMoodChange = 0;
        totalSocialChange = 0;
        totalAnxietyChange = 0;
        totalCleanlinessChange = 0;

        walkPatternNotes.Clear();
        walkPatternsCaptured = false;
        walkTaskProgressMinuteCounter = 0;
    }

    public void ApplyReturnHomeAdjustments(int energyChange, int moodChange, int socialChange, int anxietyChange, int cleanlinessChange)
    {
        if (!isWalking || playerData == null)
            return;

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
            finalChanges = multiplierManager.GetModifiedChanges("walk", baseChanges);

            if (!walkPatternsCaptured)
            {
                multiplierManager.AddPatternNotes(
                    "walk",
                    walkStartSnapshot,
                    baseChanges,
                    finalChanges,
                    walkPatternNotes
                );

                walkPatternsCaptured = true;
            }
        }

        playerData.ModifyStats(
            finalChanges.energyChange,
            finalChanges.moodChange,
            finalChanges.socialChange,
            finalChanges.anxietyChange,
            finalChanges.cleanlinessChange
        );

        totalEnergyChange += finalChanges.energyChange;
        totalMoodChange += finalChanges.moodChange;
        totalSocialChange += finalChanges.socialChange;
        totalAnxietyChange += finalChanges.anxietyChange;
        totalCleanlinessChange += finalChanges.cleanlinessChange;
    }

    public void EndWalk(bool shouldLog)
    {
        if (!isWalking)
            return;

        isWalking = false;

        if (!shouldLog || playerData == null || timeManager == null)
            return;

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        playerData.RecordStructuredActionLog(
            "Walk",
            walkStartDay,
            walkStartTime,
            endDay,
            endTime,
            walkStartSnapshot,
            endSnapshot,
            walkPatternNotes
        );
    }

    void ApplyWalkEffects()
    {
        if (!isWalking || playerData == null)
            return;

        ActivityStatChanges baseChanges = new ActivityStatChanges(
            energyChangePerMinute,
            moodChangePerMinute,
            socialChangePerMinute,
            anxietyChangePerMinute,
            cleanlinessChangePerMinute
        );

        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();
        ActivityStatChanges finalChanges = baseChanges;

        if (multiplierManager != null)
        {
            finalChanges = multiplierManager.GetModifiedChanges("walk", baseChanges);

            if (!walkPatternsCaptured)
            {
                multiplierManager.AddPatternNotes(
                    "walk",
                    walkStartSnapshot,
                    baseChanges,
                    finalChanges,
                    walkPatternNotes
                );

                walkPatternsCaptured = true;
            }

            multiplierManager.RegisterActivityBlock("walk");
        }

        playerData.ModifyStats(
            finalChanges.energyChange,
            finalChanges.moodChange,
            finalChanges.socialChange,
            finalChanges.anxietyChange,
            finalChanges.cleanlinessChange
        );

        totalEnergyChange += finalChanges.energyChange;
        totalMoodChange += finalChanges.moodChange;
        totalSocialChange += finalChanges.socialChange;
        totalAnxietyChange += finalChanges.anxietyChange;
        totalCleanlinessChange += finalChanges.cleanlinessChange;

        walkTaskProgressMinuteCounter++;

        if (walkTaskProgressMinuteCounter >= 30)
        {
            walkTaskProgressMinuteCounter -= 30;

            if (taskManager != null)
                taskManager.UpdateTaskProgress("walk");
            else if (playerData != null)
                playerData.TrackAction("walk");
        }
    }
}