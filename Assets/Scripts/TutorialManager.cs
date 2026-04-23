using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public enum TutorialStage
    {
        Inactive,
        Welcome,
        MovementInfo,
        TaskButtonInfo,
        WaitForTaskPanelOpen,
        HouseTasksInfo,
        WaitForHouseTasks,
        PromptUniversity,
        WaitForUniversityTravel,
        UniversityInfo,
        WaitForUniversityLecture,
        WaitForUniversityReturn,
        PromptWalk,
        WaitForWalkTravel,
        WalkInfo,
        WaitForWalkReturn,
        FinalInfo,
        WaitForFinalSleep
    }

    [Header("UI")]
    public GameObject tutorialPanel;
    public TextMeshProUGUI tutorialText;
    public Button continueButton;
    public Button skipButton;
    public Button openReflectionButton;

    [Header("Tutorial Hint UI")]
    public GameObject tutorialHintPanel;
    public TextMeshProUGUI tutorialHintText;

    [Header("Tutorial Visuals")]
    public GameObject tutorialLabel;
    public GameObject tutorialIconsParent;

    [Header("Notification UI")]
    public GameObject notificationPanel;
    public TextMeshProUGUI notificationText;

    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;
    public TaskManager taskManager;

    private TutorialStage currentStage = TutorialStage.Inactive;
    private bool tutorialActive = false;

    private bool didStudy = false;
    private bool didRelax = false;
    private bool didNap = false;
    private bool didShower = false;
    private bool didSnack = false;
    private bool didUniversityLecture = false;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (taskManager == null)
            taskManager = FindObjectOfType<TaskManager>();

        if (continueButton != null)
            continueButton.onClick.AddListener(ContinueTutorial);

        if (skipButton != null)
            skipButton.onClick.AddListener(SkipTutorial);

        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        if (timeManager != null && timeManager.day == 0)
        {
            BeginTutorial();

            if (openReflectionButton != null)
                openReflectionButton.gameObject.SetActive(false);
        }
        else
        {
            SetTutorialVisuals(false);
            CloseTutorialPanel();

            if (tutorialHintPanel != null)
                tutorialHintPanel.SetActive(false);

            if (openReflectionButton != null)
                openReflectionButton.gameObject.SetActive(true);
        }
    }

        void BeginTutorial()
        {
            tutorialActive = true;
            currentStage = TutorialStage.Welcome;

            if (openReflectionButton != null)
                openReflectionButton.gameObject.SetActive(false);   

            if (tutorialHintPanel != null)
                tutorialHintPanel.SetActive(true);

            UpdateTutorialHint();

        didStudy = false;
        didRelax = false;
        didNap = false;
        didShower = false;
        didSnack = false;
        didUniversityLecture = false;

        if (playerData != null)
        {
            playerData.DisableLogging();
            playerData.ClearLogs();
        }

        if (timeManager != null)
            timeManager.lockDayAtZero = true;

        SetTutorialVisuals(true);

        if (taskManager != null)
            taskManager.StartTutorialTasks();

        ShowTutorialStep(
            "Welcome to Mindful Quest.\n\nYou can skip the tutorial by pressing Skip.\nYou can also end the tutorial later by going to the bed and choosing Sleep when sleep is available.\n\nIf you would like to continue, press Continue.",
            true,
            true
        );
    }

    public void ContinueTutorial()
    {
        switch (currentStage)
        {
            case TutorialStage.Welcome:
                currentStage = TutorialStage.MovementInfo;
                UpdateTutorialHint();
                ShowTutorialStep(
                    "To move your character, press WASD.\nTo interact with objects, press E.",
                    true,
                    false
                );
                break;

            case TutorialStage.MovementInfo:
                currentStage = TutorialStage.TaskButtonInfo;
                UpdateTutorialHint();
                ShowTutorialStep(
                    "There is a goals button on the top right underneath the date and time.\nOpen it to view your tasks.",
                    true,
                    false
                );
                break;

            case TutorialStage.TaskButtonInfo:
                currentStage = TutorialStage.WaitForTaskPanelOpen;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.HouseTasksInfo:
                currentStage = TutorialStage.WaitForHouseTasks;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.PromptUniversity:
                currentStage = TutorialStage.WaitForUniversityTravel;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.UniversityInfo:
                currentStage = TutorialStage.WaitForUniversityLecture;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.PromptWalk:
                currentStage = TutorialStage.WaitForWalkTravel;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.WalkInfo:
                currentStage = TutorialStage.WaitForWalkReturn;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;

            case TutorialStage.FinalInfo:
                currentStage = TutorialStage.WaitForFinalSleep;
                UpdateTutorialHint();
                CloseTutorialPanel();
                break;
        }
    }

    public void SkipTutorial()
    {
        if (!tutorialActive)
            return;

        if (playerData != null)
        {
            playerData.ResetStatsToDefaults();
            playerData.ClearLogs();
            playerData.EnableLogging();
        }

        if (timeManager != null)
            timeManager.StartFirstDay();

        if (taskManager != null)
            taskManager.StartDefaultTasks();

        tutorialActive = false;
        currentStage = TutorialStage.Inactive;

        SetTutorialVisuals(false);
        CloseTutorialPanel();

        if (tutorialHintPanel != null)
            tutorialHintPanel.SetActive(false);

        if (openReflectionButton != null)
            openReflectionButton.gameObject.SetActive(true);
    }

    public void NotifyTaskPanelOpened()
    {
        if (!tutorialActive)
            return;

        if (currentStage == TutorialStage.WaitForTaskPanelOpen)
        {
            currentStage = TutorialStage.HouseTasksInfo;
            UpdateTutorialHint();
            ShowTutorialStep(
                "Each timed activity uses 30-minute blocks. The slider lets you choose how long to do an activity for.\nSome actions increase your time and can positively or negatively affect your mood.\n\nGo ahead and complete your tasks.",
                true,
                false
            );
        }
    }

    public void NotifyAction(string actionID)
    {
        if (!tutorialActive || string.IsNullOrEmpty(actionID))
            return;

        if (actionID == "sleep")
        {
            CompleteTutorial();
            return;
        }

        switch (actionID)
        {
            case "study":
                didStudy = true;
                break;

            case "relax":
                didRelax = true;
                break;

            case "nap":
                didNap = true;
                break;

            case "shower":
                didShower = true;
                break;

            case "snack":
                didSnack = true;
                break;

            case "university":
                didUniversityLecture = true;
                break;
        }

        if (currentStage == TutorialStage.WaitForHouseTasks && CompletedHouseTasks())
        {
            currentStage = TutorialStage.PromptUniversity;
            UpdateTutorialHint();
            ShowTutorialStep(
                "You can attend your university lectures, go out on a walk, or go to the gym by walking down the hallway and pressing E at the end. The gym is optional.\n\nLet us go to your university.",
                true,
                false
            );
            return;
        }

        if (actionID == "travel_university" && currentStage == TutorialStage.WaitForUniversityTravel)
        {
            currentStage = TutorialStage.UniversityInfo;
            UpdateTutorialHint();
            ShowTutorialStep(
                "You can walk forward to find your campus building and interact with the door to attend a lecture.\nTo go back home, come back to this side and press E.",
                true,
                false
            );
            return;
        }

        if (actionID == "university" && currentStage == TutorialStage.WaitForUniversityLecture)
        {
            currentStage = TutorialStage.WaitForUniversityReturn;
            UpdateTutorialHint();
            return;
        }

        if (actionID == "travel_home" && currentStage == TutorialStage.WaitForUniversityLecture)
        {
            ShowNotification("Attend your lecture before heading home.");
            return;
        }

        if (actionID == "travel_home" && currentStage == TutorialStage.WaitForUniversityReturn)
        {
            currentStage = TutorialStage.PromptWalk;
            UpdateTutorialHint();
            ShowTutorialStep(
                "Now go on a walk using the hallway exit. The gym is also available, but it is optional.",
                true,
                false
            );
            return;
        }

        if (actionID == "travel_walk" && currentStage == TutorialStage.WaitForWalkTravel)
        {
            currentStage = TutorialStage.WalkInfo;
            UpdateTutorialHint();
            ShowTutorialStep(
                "You can come back home at any time when you are done with your walk.",
                true,
                false
            );
            return;
        }

        if (actionID == "travel_home" && currentStage == TutorialStage.WaitForWalkReturn)
        {
            currentStage = TutorialStage.FinalInfo;
            UpdateTutorialHint();
            ShowTutorialStep(
                "Thanks for completing the tutorial.\n\nAll actions performed will affect your character's mental health, even when it is not directly shown.\nIf you want to begin the real game, go to bed and choose Sleep. This will end the tutorial and start Day 1.",
                true,
                false
            );
            return;
        }
    }

    bool CompletedHouseTasks()
    {
        return didStudy && didRelax && didNap && didShower && didSnack;
    }

    void CompleteTutorial()
    {
        tutorialActive = false;
        currentStage = TutorialStage.Inactive;

        if (tutorialHintPanel != null)
            tutorialHintPanel.SetActive(false);

        if (playerData != null)
        {
            playerData.ResetStatsToDefaults();
            playerData.ClearLogs();
            playerData.EnableLogging();
        }

        if (timeManager != null)
            timeManager.lockDayAtZero = false;

        SetTutorialVisuals(false);
        CloseTutorialPanel();

        if (taskManager != null)
            if (openReflectionButton != null)
                openReflectionButton.gameObject.SetActive(true);
            taskManager.StartDefaultTasks();
    }

    void CancelTutorial()
    {
        tutorialActive = false;
        currentStage = TutorialStage.Inactive;

        if (tutorialHintPanel != null)
            tutorialHintPanel.SetActive(false);

        if (playerData != null)
        {
            playerData.ResetStatsToDefaults();
            playerData.ClearLogs();
            playerData.EnableLogging();
        }

        if (timeManager != null)
            timeManager.lockDayAtZero = false;

        SetTutorialVisuals(false);
        CloseTutorialPanel();

        if (taskManager != null)
            if (openReflectionButton != null)
                openReflectionButton.gameObject.SetActive(true);
            taskManager.StartDefaultTasks();

        ShowNotification("Tutorial has ended.");
    }

    void ShowTutorialStep(string message, bool showContinue, bool showSkip)
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        if (tutorialText != null)
            tutorialText.text = message;

        Time.timeScale = 0f;
    }

    void CloseTutorialPanel()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void SetTutorialVisuals(bool state)
    {
        if (tutorialLabel != null)
            tutorialLabel.SetActive(state);

        if (tutorialIconsParent != null)
            tutorialIconsParent.SetActive(state);
    }

    void UpdateTutorialHint()
    {
        if (tutorialHintText == null)
            return;

        switch (currentStage)
        {
            case TutorialStage.Welcome:
                tutorialHintText.text = "Read the introduction and press Continue.";
                break;

            case TutorialStage.MovementInfo:
                tutorialHintText.text = "Use WASD to move and E to interact.";
                break;

            case TutorialStage.TaskButtonInfo:
                tutorialHintText.text = "Open the goals button on the top right.";
                break;

            case TutorialStage.WaitForTaskPanelOpen:
                tutorialHintText.text = "Open the goals button to continue.";
                break;

            case TutorialStage.HouseTasksInfo:
                tutorialHintText.text = "Read the task instructions and press Continue.";
                break;

            case TutorialStage.WaitForHouseTasks:
                tutorialHintText.text = "Walk up to the \"!\" icons and press E to interact.";
                break;

            case TutorialStage.PromptUniversity:
                tutorialHintText.text = "Read the university instructions and press Continue.";
                break;

            case TutorialStage.WaitForUniversityTravel:
                tutorialHintText.text = "Go to the hallway exit and travel to university.";
                break;

            case TutorialStage.UniversityInfo:
                tutorialHintText.text = "Read how university works and press Continue.";
                break;

            case TutorialStage.WaitForUniversityLecture:
                tutorialHintText.text = "Find the university building and attend your lecture.";
                break;

            case TutorialStage.WaitForUniversityReturn:
                tutorialHintText.text = "Return home after your lecture.";
                break;

            case TutorialStage.PromptWalk:
                tutorialHintText.text = "Read the walk instructions and press Continue.";
                break;

            case TutorialStage.WaitForWalkTravel:
                tutorialHintText.text = "Go to the hallway exit and start a walk.";
                break;

            case TutorialStage.WalkInfo:
                tutorialHintText.text = "Read the walk message and press Continue.";
                break;

            case TutorialStage.WaitForWalkReturn:
                tutorialHintText.text = "Return home when you are done walking.";
                break;

            case TutorialStage.FinalInfo:
                tutorialHintText.text = "Read the final tutorial message and press Continue.";
                break;

            case TutorialStage.WaitForFinalSleep:
                tutorialHintText.text = "Go to bed and choose Sleep to begin Day 1.";
                break;

            default:
                tutorialHintText.text = "";
                break;
        }
    }

    void ShowNotification(string message)
    {
        if (notificationPanel == null || notificationText == null)
            return;

        StopAllCoroutines();
        StartCoroutine(NotificationRoutine(message));
    }

    IEnumerator NotificationRoutine(string message)
    {
        notificationPanel.SetActive(true);
        notificationText.text = message;

        yield return new WaitForSecondsRealtime(2f);

        notificationPanel.SetActive(false);
    }
}