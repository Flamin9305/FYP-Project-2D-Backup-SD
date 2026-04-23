using System.Collections.Generic;
using System.Text;
using UnityEngine;

public struct PlayerStatSnapshot
{
    public int energy;
    public int mood;
    public int social;
    public int anxiety;
    public int cleanliness;
    public int hunger;

    public int maxEnergy;
    public int maxMood;
    public int maxSocial;
    public int maxAnxiety;
    public int maxCleanliness;
    public int maxHunger;
}

public class PlayerData : MonoBehaviour
{
    [Header("Core Stats")]
    public int energy = 100;
    public int mood = 50;
    public int social = 50;
    public int anxiety = 0;

    [Header("Additional Stats")]
    public int cleanliness = 50;
    public int hunger = 2;

    [Header("Limits")]
    public int maxEnergy = 100;
    public int minEnergy = 0;

    public int maxMood = 100;
    public int minMood = 0;

    public int maxSocial = 100;
    public int minSocial = 0;

    public int maxAnxiety = 100;
    public int minAnxiety = 0;

    public int maxCleanliness = 100;
    public int minCleanliness = 0;

    public int maxHunger = 2;
    public int minHunger = 0;

    [Header("Hunger Timing")]
    public int hungerDecayMinutes = 480;
    [SerializeField] private int hungerTimerMinutes = 0;

    [Header("Cleanliness Timing")]
    public int cleanlinessDecayMinutes = 480;
    [SerializeField] private int cleanlinessTimerMinutes = 0;

    [Header("Lifetime Stats")]
    public int totalStudyCount = 0;
    public int totalRelaxCount = 0;
    public int totalNapCount = 0;
    public int totalSleepCount = 0;

    public Dictionary<string, int> lifetimeActions = new Dictionary<string, int>();

    private int defaultEnergy;
    private int defaultMood;
    private int defaultSocial;
    private int defaultAnxiety;
    private int defaultCleanliness;
    private int defaultHunger;

    private List<string> actionLogs = new List<string>();
    private bool loggingEnabled = false;

    private TimeManager timeManager;
    private PlayerStatSnapshot logStartSnapshot;

    void Awake()
    {
        defaultEnergy = energy;
        defaultMood = mood;
        defaultSocial = social;
        defaultAnxiety = anxiety;
        defaultCleanliness = cleanliness;
        defaultHunger = hunger;

        timeManager = FindObjectOfType<TimeManager>();
        logStartSnapshot = GetCurrentSnapshot();
    }

    public PlayerStatSnapshot GetCurrentSnapshot()
    {
        PlayerStatSnapshot snapshot = new PlayerStatSnapshot();

        snapshot.energy = energy;
        snapshot.mood = mood;
        snapshot.social = social;
        snapshot.anxiety = anxiety;
        snapshot.cleanliness = cleanliness;
        snapshot.hunger = hunger;

        snapshot.maxEnergy = maxEnergy;
        snapshot.maxMood = maxMood;
        snapshot.maxSocial = maxSocial;
        snapshot.maxAnxiety = maxAnxiety;
        snapshot.maxCleanliness = maxCleanliness;
        snapshot.maxHunger = maxHunger;

        return snapshot;
    }

    public void ModifyStats(int energyChange, int moodChange, int socialChange, int anxietyChange, int cleanlinessChange)
    {
        energy = Mathf.Clamp(energy + energyChange, minEnergy, maxEnergy);
        mood = Mathf.Clamp(mood + moodChange, minMood, maxMood);
        social = Mathf.Clamp(social + socialChange, minSocial, maxSocial);
        anxiety = Mathf.Clamp(anxiety + anxietyChange, minAnxiety, maxAnxiety);
        cleanliness = Mathf.Clamp(cleanliness + cleanlinessChange, minCleanliness, maxCleanliness);
    }

    public void TrackAction(string actionID)
    {
        if (string.IsNullOrEmpty(actionID))
            return;

        if (lifetimeActions.ContainsKey(actionID))
            lifetimeActions[actionID]++;
        else
            lifetimeActions[actionID] = 1;

        switch (actionID)
        {
            case "study":
                totalStudyCount++;
                break;

            case "relax":
                totalRelaxCount++;
                break;

            case "nap":
                totalNapCount++;
                break;

            case "sleep":
                totalSleepCount++;
                break;
        }
    }

    public void AdvanceHungerTimer(int minutesPassed)
    {
        if (minutesPassed <= 0)
            return;

        hungerTimerMinutes += minutesPassed;

        while (hungerTimerMinutes >= hungerDecayMinutes)
        {
            hungerTimerMinutes -= hungerDecayMinutes;

            if (hunger > minHunger)
            {
                hunger--;

                if (hunger == 0 && AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayStomachGrowl();
                }

                RecordTimedStatLog("Hunger", -1, hunger, maxHunger, hungerDecayMinutes);
            }
        }
    }                       

    public void AdvanceCleanlinessTimer(int minutesPassed)
    {
        if (minutesPassed <= 0)
            return;

        cleanlinessTimerMinutes += minutesPassed;

        while (cleanlinessTimerMinutes >= cleanlinessDecayMinutes)
        {
            cleanlinessTimerMinutes -= cleanlinessDecayMinutes;

            if (cleanliness > minCleanliness)
            {
                cleanliness--;
            }
        }
    }

    public void ResetHungerTimer()
    {
        hungerTimerMinutes = 0;
    }

    public void ResetCleanlinessTimer()
    {
        cleanlinessTimerMinutes = 0;
    }

    public void RestoreHunger(int amount)
    {
        hunger = Mathf.Clamp(hunger + amount, minHunger, maxHunger);
        ResetHungerTimer();
    }

    public void ResetStatsToDefaults()
    {
        energy = defaultEnergy;
        mood = defaultMood;
        social = defaultSocial;
        anxiety = defaultAnxiety;
        cleanliness = defaultCleanliness;
        hunger = defaultHunger;
        hungerTimerMinutes = 0;
        cleanlinessTimerMinutes = 0;
    }

    public void EnableLogging()
    {
        loggingEnabled = true;
        logStartSnapshot = GetCurrentSnapshot();
    }

    public void DisableLogging()
    {
        loggingEnabled = false;
    }

    public void ClearLogs()
    {
        actionLogs.Clear();
    }

    public void RecordManualLogEntry(string entry)
    {
        if (!loggingEnabled || string.IsNullOrEmpty(entry))
            return;

        actionLogs.Add(entry);
    }

    public void RecordStructuredActionLog(
        string actionVerbPastTense,
        int startDay,
        int startTime,
        int endDay,
        int endTime,
        PlayerStatSnapshot startSnapshot,
        PlayerStatSnapshot endSnapshot,
        List<string> patternNotes)
    {
        if (!loggingEnabled || string.IsNullOrEmpty(actionVerbPastTense))
            return;

        string timeRangeText = BuildTimeRangeText(startDay, startTime, endDay, endTime);
        int durationMinutes = GetDurationMinutes(startDay, startTime, endDay, endTime);

        List<string> statClauses = new List<string>();
        AddStatClause(statClauses, actionVerbPastTense, "Energy", startSnapshot.energy, endSnapshot.energy, endSnapshot.maxEnergy);
        AddStatClause(statClauses, actionVerbPastTense, "Mood", startSnapshot.mood, endSnapshot.mood, endSnapshot.maxMood);
        AddStatClause(statClauses, actionVerbPastTense, "Social", startSnapshot.social, endSnapshot.social, endSnapshot.maxSocial);
        AddStatClause(statClauses, actionVerbPastTense, "Anxiety", startSnapshot.anxiety, endSnapshot.anxiety, endSnapshot.maxAnxiety);
        AddStatClause(statClauses, actionVerbPastTense, "Cleanliness", startSnapshot.cleanliness, endSnapshot.cleanliness, endSnapshot.maxCleanliness);
        AddStatClause(statClauses, actionVerbPastTense, "Hunger", startSnapshot.hunger, endSnapshot.hunger, endSnapshot.maxHunger);

        StringBuilder builder = new StringBuilder();
        builder.Append($"{timeRangeText}: The player {actionVerbPastTense} for {FormatDuration(durationMinutes)}.");

        if (statClauses.Count > 0)
        {
            builder.Append(" ");
            builder.Append(JoinClauses(statClauses));
            builder.Append(".");
        }
        else
        {
            builder.Append(" No tracked stat changes were recorded.");
        }

        if (patternNotes != null)
        {
            for (int i = 0; i < patternNotes.Count; i++)
            {
                builder.AppendLine();
                builder.Append(patternNotes[i]);
            }
        }

        actionLogs.Add(builder.ToString());
    }

    public void RecordTimedStatLog(string statName, int delta, int currentValue, int maxValue, int minutesElapsed)
    {
        if (!loggingEnabled || string.IsNullOrEmpty(statName))
            return;

        if (statName == "Cleanliness")
            return;

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        StringBuilder builder = new StringBuilder();

        if (timeManager != null)
            builder.Append($"Day {timeManager.day}, {timeManager.GetFormattedTime()}: ");
        else
            builder.Append("Day ?, ??:??: ");

        builder.Append($"{statName} has ");
        builder.Append(delta < 0 ? "decreased" : "increased");
        builder.Append($" by {FormatDelta(delta)} after {FormatHoursFromMinutes(minutesElapsed)}. ");
        builder.Append($"{statName} is now {currentValue}/{maxValue}.");

        actionLogs.Add(builder.ToString());
    }

    public void RecordDaySummary(int completedDay, List<string> summaryLines)
    {
        if (!loggingEnabled || completedDay < 1)
            return;

        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"Goals the player completed on Day {completedDay}:");

        if (summaryLines != null && summaryLines.Count > 0)
        {
            for (int i = 0; i < summaryLines.Count; i++)
                builder.AppendLine(summaryLines[i]);
        }
        else
        {
            builder.AppendLine("(No task summary available.)");
        }

        builder.Append("--------");
        actionLogs.Add(builder.ToString());
    }

    string BuildTimeRangeText(int startDay, int startTime, int endDay, int endTime)
    {
        string startTimeText = FormatMinutesAsClock(startTime);
        string endTimeText = FormatMinutesAsClock(endTime);

        if (startDay == endDay)
            return $"Day {startDay}, {startTimeText} to {endTimeText}";

        return $"Day {startDay}, {startTimeText} to Day {endDay}, {endTimeText}";
    }

    void AddStatClause(List<string> clauses, string actionVerbPastTense, string statName, int startValue, int endValue, int maxValue)
    {
        int delta = endValue - startValue;
        int displayedDelta = Mathf.Clamp(delta, -100, 100);

        if (displayedDelta == 0)
            return;

        string loweredVerb = actionVerbPastTense.ToLower();

        if (statName == "Cleanliness")
        {
            if (loweredVerb.Contains("showered"))
            {
                clauses.Add($"Cleanliness was restored from {startValue}/{maxValue} to {endValue}/{maxValue}.");
                return;
            }

            if (loweredVerb.Contains("went to the gym"))
            {
                clauses.Add($"Cleanliness has been set to {endValue}/{maxValue}.");
                return;
            }

            return;
        }

        string direction = displayedDelta > 0 ? "increased" : "decreased";
        clauses.Add($"{statName} {direction} to {endValue}/{maxValue} ({FormatDelta(displayedDelta)})");
    }

    string JoinClauses(List<string> clauses)
    {
        if (clauses.Count == 1)
            return clauses[0];

        if (clauses.Count == 2)
            return $"{clauses[0]}, and {clauses[1]}";

        StringBuilder builder = new StringBuilder();

        for (int i = 0; i < clauses.Count; i++)
        {
            if (i == clauses.Count - 1)
                builder.Append($"and {clauses[i]}");
            else
                builder.Append($"{clauses[i]}, ");
        }

        return builder.ToString();
    }

    int GetDurationMinutes(int startDay, int startTime, int endDay, int endTime)
    {
        int startTotal = (startDay * 1440) + startTime;
        int endTotal = (endDay * 1440) + endTime;
        return Mathf.Max(0, endTotal - startTotal);
    }

    string FormatDuration(int totalMinutes)
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        if (hours > 0 && minutes > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")} and {minutes} minutes";

        if (hours > 0)
            return $"{hours} hour{(hours == 1 ? "" : "s")}";

        return $"{minutes} minutes";
    }

    string FormatHoursFromMinutes(int totalMinutes)
    {
        float hours = totalMinutes / 60f;
        int roundedHours = Mathf.RoundToInt(hours);

        if (Mathf.Approximately(hours, roundedHours))
            return $"{roundedHours} hour{(roundedHours == 1 ? "" : "s")}";

        return $"{hours:0.#} hours";
    }

    string FormatMinutesAsClock(int minutes)
    {
        int hours = minutes / 60;
        int mins = minutes % 60;
        return hours.ToString("00") + ":" + mins.ToString("00");
    }

    string FormatDelta(int delta)
    {
        int clampedDelta = Mathf.Clamp(delta, -100, 100);

        if (clampedDelta > 0)
            return $"+{clampedDelta}";

        return clampedDelta.ToString();
    }

    string BuildLogHeader()
    {
        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        StringBuilder builder = new StringBuilder();

        builder.AppendLine("Therapist Log Summary");
        builder.AppendLine("--------------------");

        if (timeManager != null)
            builder.AppendLine($"In this version of the game, 1 in-game minute is equivalent to {timeManager.passiveWaitSeconds} seconds in real life.");
        else
            builder.AppendLine("In this version of the game, 1 in-game minute is equivalent to the configured real-life time value.");

        builder.AppendLine("Players are allowed to perform activities in 30-minute sets.");
        builder.AppendLine();
        builder.AppendLine("Base stats at the start of Day 1:");
        builder.AppendLine($"Energy: {logStartSnapshot.energy}/{logStartSnapshot.maxEnergy}");
        builder.AppendLine($"Mood: {logStartSnapshot.mood}/{logStartSnapshot.maxMood}");
        builder.AppendLine($"Social: {logStartSnapshot.social}/{logStartSnapshot.maxSocial}");
        builder.AppendLine($"Anxiety: {logStartSnapshot.anxiety}/{logStartSnapshot.maxAnxiety}");
        builder.AppendLine($"Cleanliness: {logStartSnapshot.cleanliness}/{logStartSnapshot.maxCleanliness} (This stat automatically decreases after {FormatHoursFromMinutes(cleanlinessDecayMinutes)} or under other circumstances.)");
        builder.AppendLine($"Hunger: {logStartSnapshot.hunger}/{logStartSnapshot.maxHunger} (This stat automatically decreases after {FormatHoursFromMinutes(hungerDecayMinutes)} or under other circumstances.)");
        builder.AppendLine();
        builder.AppendLine("Log entries:");

        return builder.ToString();
    }

    public string GetActionLogText()
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendLine(BuildLogHeader());

        if (actionLogs.Count == 0)
        {
            builder.AppendLine("No logs recorded yet.");
            return builder.ToString();
        }

        for (int i = 0; i < actionLogs.Count; i++)
        {
            builder.AppendLine(actionLogs[i]);
            builder.AppendLine();
        }

        return builder.ToString();
    }
}