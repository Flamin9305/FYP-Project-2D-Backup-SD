using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskManager : MonoBehaviour
{
    [System.Serializable]
    public class Task
    {
        public string taskID;
        public string description;
        public int currentProgress;
        public int requiredProgress;
        public bool isCompleted;

        public bool isUniversityTask;
        public int scheduledStartMinutes;
        public int scheduledEndMinutes;
        public bool attendanceRegistered;
        public bool wasAbsent;
    }

    public class UniversityAttendanceResult
    {
        public bool canAttend;
        public bool countsAsCompleted;
        public bool arrivedEarly;
        public bool arrivedLate;
        public bool arrivedOnTime;

        public string notificationMessage;
        public string taskID;
        public string description;
        public int remainingDurationMinutes;
        public int scheduledStartMinutes;
        public int attendedAtMinutes;
    }

    [Header("Task Data")]
    public List<Task> tasks = new List<Task>();

    [Header("University Settings")]
    public int universityGraceMinutes = 15;
    public int universityEarlyAccessMinutes = 15;
    public int universityClassDurationMinutes = 240;

    [Header("UI References")]
    public GameObject taskPanel;
    public TMP_Text taskText;
    public Button toggleButton;
    public TMP_Text weeklyGoalText;

    [Header("Weekly Goal")]
    public int weeklyStudyGoalBlocks = 1;

    private int currentWeeklyStudyProgressBlocks = 0;
    private int todayWeeklyStudyProgressBlocks = 0;
    private bool finalWeeklyGoalLogged = false;

    [Header("References")]
    public TimeManager timeManager;
    public PlayerData playerData;

    private bool isPanelOpen = false;
    private int lastResetDay = -1;
    private TutorialManager tutorialManager;

    void Start()
    {
        tutorialManager = FindObjectOfType<TutorialManager>();

        GenerateTasksForCurrentDay();
        UpdateTaskUI();

        if (taskPanel != null)
            taskPanel.SetActive(false);

        if (toggleButton != null)
            toggleButton.onClick.AddListener(TogglePanel);

        if (timeManager != null)
        {
            lastResetDay = timeManager.day;
            timeManager.OnMinutePassed += HandleMinutePassed;
        }
    }

    void OnDestroy()
    {
        if (timeManager != null)
            timeManager.OnMinutePassed -= HandleMinutePassed;
    }

    void HandleMinutePassed()
    {
        if (timeManager == null)
            return;

        if (timeManager.day != lastResetDay)
        {
            FinalizeUnfinishedUniversityTasks(lastResetDay);
            ApplyEndOfDayMoodChange(lastResetDay);
            RecordCompletedDayTaskSummary(lastResetDay);
            ResetTasksForNewDay();
            return;
        }

        CheckForMissedUniversityTasks();
    }

    void GenerateTasksForCurrentDay()
    {
        tasks.Clear();

        if (timeManager != null && timeManager.day == 0)
        {
            GenerateTutorialTasks();
            return;
        }

        switch (timeManager.day)
        {
            case 1:
                GenerateDay1Tasks();
                break;

            case 2:
                GenerateDay2Tasks();
                break;

            case 3:
                GenerateDay3Tasks();
                break;

            case 4:
                GenerateDay4Tasks();
                break;

            case 5:
                GenerateDay5Tasks();
                break;

            case 6:
                GenerateDay6Tasks();
                break;

            case 7:
                GenerateDay7Tasks();
                break;

            default:
                GenerateFallbackTasks();
                break;
        }
    }

    void GenerateFallbackTasks()
    {
        AddTimedTask("study", "Study", 4);
        AddTimedTask("relax", "Relax", 2);
    }

    void GenerateDay1Tasks()
    {
        AddTimedTask("study", "Study", 6);
        AddUniversityTask("university_day1_1000", "Attend university class at 10:00", 10, 0);
        AddTimedTask("gym", "Go to the gym", 2);
    }

    void GenerateDay2Tasks()
    {
        AddTimedTask("study", "Study", 12);
        AddUniversityTask("university_day2_0830", "Attend university class at 08:30", 8, 30);
        AddTimedTask("gym", "Go to the gym", 3);
    }

    void GenerateDay3Tasks()
    {
        AddUniversityTask("university_day3_0900", "Attend university class at 09:00", 9, 0);
        AddUniversityTask("university_day3_1400", "Attend university class at 14:00", 14, 0);
        AddTimedTask("study", "Study", 1);
        AddTimedTask("relax", "Relax", 2);
    }

    void GenerateDay4Tasks()
    {
        AddTimedTask("study", "Study", 4);
        AddUniversityTask("university_day4_1100", "Attend university class at 11:00", 11, 0);
        AddTimedTask("gym", "Go to the gym", 3);
    }

    void GenerateDay5Tasks()
    {
        AddTimedTask("study", "Study", 14);
        AddTimedTask("walk", "Walk", 1);
    }

    void GenerateDay6Tasks()
    {
        AddTimedTask("relax", "Relax", 4);
    }

    void GenerateDay7Tasks()
    {
        AddTimedTask("study", "Study", 5);
        AddTimedTask("gym", "Go to the gym", 2);
        AddTimedTask("relax", "Relax", 2);
        AddUniversityTask("university_day7_0800", "Attend university class at 08:00", 8, 0);
    }

    void GenerateTutorialTasks()
    {
        AddTimedTask("study", "Study", 1);
        AddTimedTask("relax", "Relax", 1);
        AddTimedTask("nap", "Nap", 1);
        AddTimedTask("shower", "Shower", 1);
        AddTimedTask("snack", "Snack", 1);
    }

    void AddTimedTask(string taskID, string description, int requiredProgress)
    {
        tasks.Add(new Task
        {
            taskID = taskID,
            description = description,
            currentProgress = 0,
            requiredProgress = requiredProgress,
            isCompleted = false,
            isUniversityTask = false,
            scheduledStartMinutes = -1,
            scheduledEndMinutes = -1,
            attendanceRegistered = false,
            wasAbsent = false
        });
    }

    void AddUniversityTask(string taskID, string description, int startHour, int startMinute)
    {
        int startMinutes = (startHour * 60) + startMinute;

        tasks.Add(new Task
        {
            taskID = taskID,
            description = description,
            currentProgress = 0,
            requiredProgress = 1,
            isCompleted = false,
            isUniversityTask = true,
            scheduledStartMinutes = startMinutes,
            scheduledEndMinutes = startMinutes + universityClassDurationMinutes,
            attendanceRegistered = false,
            wasAbsent = false
        });
    }

    public void StartDefaultTasks()
    {
        GenerateTasksForCurrentDay();
        UpdateTaskUI();

        if (timeManager != null)
            lastResetDay = timeManager.day;
    }

    public void StartTutorialTasks()
    {
        GenerateTutorialTasks();
        UpdateTaskUI();

        if (timeManager != null)
            lastResetDay = timeManager.day;
    }

    public void UpdateTaskProgress(string taskID)
    {
        if (playerData != null)
            playerData.TrackAction(taskID);

            if (taskID == "study" && timeManager != null && timeManager.day >= 1 && timeManager.day <= 7)
            {
                currentWeeklyStudyProgressBlocks++;
                todayWeeklyStudyProgressBlocks++;
            }

        foreach (Task task in tasks)
        {
            if (task.isUniversityTask)
                continue;

            if (task.taskID == taskID && !task.isCompleted)
            {
                task.currentProgress++;

                if (task.currentProgress >= task.requiredProgress)
                    task.isCompleted = true;

                UpdateTaskUI();
                break;
            }
        }
    }

    public bool TryRegisterUniversityAttendance(out UniversityAttendanceResult result)
    {
        result = new UniversityAttendanceResult();

        if (timeManager == null)
        {
            result.notificationMessage = "University timing is unavailable.";
            return false;
        }

        if (timeManager.day == 0)
        {
            result.notificationMessage = "Tutorial university attendance is handled separately.";
            return false;
        }

        CheckForMissedUniversityTasks();

        List<Task> universityTasks = new List<Task>();

        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].isUniversityTask && !tasks[i].attendanceRegistered)
                universityTasks.Add(tasks[i]);
        }

        universityTasks.Sort((a, b) => a.scheduledStartMinutes.CompareTo(b.scheduledStartMinutes));

        if (universityTasks.Count == 0)
        {
            result.notificationMessage = "There are no more classes today.";
            return false;
        }

        int currentTimeMinutes = timeManager.currentTime;

        for (int i = 0; i < universityTasks.Count; i++)
        {
            Task task = universityTasks[i];
            int openTime = task.scheduledStartMinutes - universityEarlyAccessMinutes;
            int graceEnd = task.scheduledStartMinutes + universityGraceMinutes;
            int classEnd = task.scheduledEndMinutes;

            if (currentTimeMinutes < openTime)
            {
                result.notificationMessage = $"You are too early. Your next class starts at {FormatClock(task.scheduledStartMinutes)}.";
                return false;
            }

            if (currentTimeMinutes >= openTime && currentTimeMinutes <= classEnd)
            {
                task.attendanceRegistered = true;
                task.wasAbsent = false;

                result.canAttend = true;
                result.taskID = task.taskID;
                result.description = task.description;
                result.remainingDurationMinutes = classEnd - currentTimeMinutes;
                result.scheduledStartMinutes = task.scheduledStartMinutes;
                result.attendedAtMinutes = currentTimeMinutes;

                if (currentTimeMinutes < task.scheduledStartMinutes)
                    result.arrivedEarly = true;
                else if (currentTimeMinutes <= graceEnd)
                    result.arrivedOnTime = true;
                else
                    result.arrivedLate = true;

                result.countsAsCompleted = true;
                task.currentProgress = 1;
                task.isCompleted = true;

                UpdateTaskUI();
                return true;
            }
        }

        result.notificationMessage = "There are no more classes today.";
        return false;
    }

    void CheckForMissedUniversityTasks()
    {
        if (timeManager == null || playerData == null)
            return;

        for (int i = 0; i < tasks.Count; i++)
        {
            Task task = tasks[i];

            if (!task.isUniversityTask)
                continue;

            if (task.attendanceRegistered)
                continue;

            if (timeManager.currentTime > task.scheduledEndMinutes)
            {
                task.attendanceRegistered = true;
                task.isCompleted = false;
                task.wasAbsent = true;

                string logEntry =
                    $"Day {timeManager.day}, {FormatClock(task.scheduledStartMinutes)} to {FormatClock(task.scheduledEndMinutes)}: Class not attended.";

                playerData.RecordManualLogEntry(logEntry);
            }
        }

        UpdateTaskUI();
    }

    void FinalizeUnfinishedUniversityTasks(int completedDay)
    {
        if (completedDay < 1 || playerData == null)
            return;

        for (int i = 0; i < tasks.Count; i++)
        {
            Task task = tasks[i];

            if (!task.isUniversityTask)
                continue;

            if (task.attendanceRegistered)
                continue;

            task.attendanceRegistered = true;
            task.isCompleted = false;
            task.wasAbsent = true;

            string logEntry =
                $"Day {completedDay}, {FormatClock(task.scheduledStartMinutes)} to {FormatClock(task.scheduledEndMinutes)}: Class not attended.";

            playerData.RecordManualLogEntry(logEntry);
        }
    }

    void ApplyEndOfDayMoodChange(int completedDay)
    {
        if (completedDay < 1 || playerData == null || tasks == null || tasks.Count == 0)
            return;

        int incompleteCount = 0;

        for (int i = 0; i < tasks.Count; i++)
        {
            if (!tasks[i].isCompleted)
                incompleteCount++;
        }

        int moodChange;

        if (incompleteCount == 0)
        {
            moodChange = 10;
        }
        else
        {
            moodChange = 5 - (incompleteCount * 5);
        }

        playerData.ModifyStats(0, moodChange, 0, 0, 0);

        if (moodChange > 0)
        {
            playerData.RecordManualLogEntry(
                $"Day {completedDay}, 00:00: {moodChange} mood was added for completing all goals/tasks for the day."
            );
        }
        else if (moodChange < 0)
        {
            playerData.RecordManualLogEntry(
                $"Day {completedDay}, 00:00: {Mathf.Abs(moodChange)} mood was reduced for not completing goals/tasks for the day."
            );
        }
        else
        {
            playerData.RecordManualLogEntry(
                $"Day {completedDay}, 00:00: 0 mood was added for completing/not completing goals/tasks for the day."
            );
        }
    }   

    void RecordCompletedDayTaskSummary(int completedDay)
    {
        if (completedDay < 1 || playerData == null)
            return;

        List<string> summaryLines = new List<string>();

        for (int i = 0; i < tasks.Count; i++)
        {
            Task task = tasks[i];

            if (task.isUniversityTask)
            {
                string status = task.isCompleted ? "Completed" : "Absent";
                summaryLines.Add($"{task.description}: {status}");
            }
            else
            {
                string currentTimeText = ConvertToTime(task.currentProgress);
                string requiredTimeText = ConvertToTime(task.requiredProgress);
                summaryLines.Add($"{task.description}: {currentTimeText}/{requiredTimeText}");
            }
        }

        playerData.RecordDaySummary(completedDay, summaryLines);
        playerData.RecordManualLogEntry(
            $"Weekly goal progressed by {ConvertToTime(todayWeeklyStudyProgressBlocks)} today ({ConvertToTime(currentWeeklyStudyProgressBlocks)} / {ConvertToTime(weeklyStudyGoalBlocks)})."
        );
    }

    void UpdateTaskUI()
    {
        if (taskText == null)
            return;

        if (weeklyGoalText != null)
        {
            weeklyGoalText.text =
                "Weekly Goal:\n" +
                $"Study for {ConvertToTime(currentWeeklyStudyProgressBlocks)} / {ConvertToTime(weeklyStudyGoalBlocks)} this week";
        }

        taskText.text = "Daily Goals:\n";

        for (int i = 0; i < tasks.Count; i++)
        {
            Task task = tasks[i];

            if (task.isUniversityTask)
            {
                string status = GetUniversityStatusText(task);
                taskText.text += $"{task.description}: {status}\n";
            }
            else
            {
                string status = task.isCompleted ? "Completed" : "";
                string currentTimeText = ConvertToTime(task.currentProgress);
                string requiredTimeText = ConvertToTime(task.requiredProgress);

                taskText.text += $"{task.description}: {currentTimeText} / {requiredTimeText} {status}\n";
            }
        }
    }

    string GetUniversityStatusText(Task task)
    {
        if (task.isCompleted)
            return "Completed";

        if (task.wasAbsent)
            return "Absent";

        return "Pending";
    }

    string ConvertToTime(int units)
    {
        int totalMinutes = units * 30;
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        if (hours > 0 && minutes > 0)
            return $"{hours}h {minutes}m";
        else if (hours > 0)
            return $"{hours}h";
        else
            return $"{minutes}m";
    }

    string FormatClock(int minutes)
    {
        int hours = minutes / 60;
        int mins = minutes % 60;
        return hours.ToString("00") + ":" + mins.ToString("00");
    }

    void TogglePanel()
    {
        isPanelOpen = !isPanelOpen;

        if (taskPanel != null)
            taskPanel.SetActive(isPanelOpen);

        if (isPanelOpen && tutorialManager != null)
            tutorialManager.NotifyTaskPanelOpened();
    }

    public void ResetTasksForNewDay()
    {
        todayWeeklyStudyProgressBlocks = 0;

        GenerateTasksForCurrentDay();
        UpdateTaskUI();

        if (timeManager != null)
            lastResetDay = timeManager.day;
    }

    public void ResetTasksFromSleep()
    {
        GenerateTasksForCurrentDay();
        UpdateTaskUI();

        if (timeManager != null)
            lastResetDay = timeManager.day;
    }
    
    public void RecordFinalWeeklyGoalResult()
    {
        if (playerData == null || finalWeeklyGoalLogged)
            return;

        finalWeeklyGoalLogged = true;

        string resultText = currentWeeklyStudyProgressBlocks >= weeklyStudyGoalBlocks
            ? "Weekly goal completed"
            : "Weekly goal incomplete";

        playerData.RecordManualLogEntry(
            $"{resultText} ({ConvertToTime(currentWeeklyStudyProgressBlocks)} / {ConvertToTime(weeklyStudyGoalBlocks)})."
        );
    }   
}