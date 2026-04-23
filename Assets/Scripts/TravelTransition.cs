using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class TravelTransition : MonoBehaviour
{
    public enum TravelMode
    {
        HomeExit,
        ReturnHome
    }

    [Header("Travel Type")]
    public TravelMode travelMode;

    [Header("UI")]
    public InteractionUI interactionUI;

    [Header("References")]
    public ActionNotificationUI actionNotificationUI;
    public ActivityDurationUI activityDurationUI;
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TimeManager timeManager;
    public WalkManager walkManager;

    [Header("Teleport Settings")]
    [SerializeField] private Transform homeWaypoint;
    [SerializeField] private Transform universityWaypoint;
    [SerializeField] private Transform walkWaypoint;
    [SerializeField] private Vector2 playerOffset;

    [Header("Camera Settings")]
    [SerializeField] private PolygonCollider2D homeCameraBounds;
    [SerializeField] private PolygonCollider2D universityCameraBounds;
    [SerializeField] private PolygonCollider2D walkCameraBounds;

    [Header("Home To University Effects")]
    public int universityEnergyChange = -15;
    public int universityMoodChange = 0;
    public int universitySocialChange = 0;
    public int universityAnxietyChange = 0;
    public int universityCleanlinessChange = 0;
    public int universityTimeIncrease = 2;

    [Header("Gym Settings Per 30 Minutes")]
    public int gymEnergyChange = -5;
    public int gymMoodChange = 2;
    public int gymSocialChange = 0;
    public int gymAnxietyChange = -1;
    public int gymCleanlinessChange = -100;
    public int gymMinDurationBlocks = 1;
    public int gymMaxDurationBlocks = 48;

    [Header("Return Home Effects")]
    public bool applyReturnHomeEffects = true;
    public int returnEnergyChange = -5;
    public int returnMoodChange = 0;
    public int returnSocialChange = 0;
    public int returnAnxietyChange = 0;
    public int returnCleanlinessChange = 0;
    public int returnTimeIncrease = 0;

    private CinemachineConfiner2D confiner;
    private TutorialManager tutorialManager;
    private AudioManager audioManager;
    private bool playerInRange = false;
    private Transform currentPlayer;

    void Awake()
    {
        confiner = FindObjectOfType<CinemachineConfiner2D>();
        tutorialManager = FindObjectOfType<TutorialManager>();
        audioManager = FindObjectOfType<AudioManager>();

        if (actionNotificationUI == null)
            actionNotificationUI = FindObjectOfType<ActionNotificationUI>();

        if (activityDurationUI == null)
            activityDurationUI = FindObjectOfType<ActivityDurationUI>();

        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();

        if (walkManager == null)
            walkManager = FindObjectOfType<WalkManager>();
    }

    void Update()
    {
        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (interactionUI != null)
                interactionUI.OpenUI();
        }
    }

    public void TravelToUniversity()
    {
        ExecuteTravelAction(
            "traveled to university",
            "travel_university",
            universityEnergyChange,
            universityMoodChange,
            universitySocialChange,
            universityAnxietyChange,
            universityCleanlinessChange,
            universityTimeIncrease
        );

        if (walkManager != null)
            walkManager.EndWalk(false);

        TeleportPlayer(universityWaypoint, universityCameraBounds);

        if (tutorialManager != null)
            tutorialManager.NotifyAction("travel_university");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You travelled to university. It took 1 hour.");

        if (audioManager != null)
            audioManager.PlayDoor();

        CloseUI();
    }

    public void TravelForWalk()
    {
        if (walkManager != null)
            walkManager.StartWalk();

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock("walk");

        TeleportPlayer(walkWaypoint, walkCameraBounds);

        if (tutorialManager != null)
            tutorialManager.NotifyAction("travel_walk");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You went outside for a walk.");

        if (audioManager != null)
            audioManager.PlayDoor();

        CloseUI();
    }

    public void TravelToGym()
    {
        if (activityDurationUI != null)
        {
            CloseUI();

            activityDurationUI.OpenForActivity(
                "gym",
                "Gym",
                "go to the gym",
                "went to the gym",
                gymEnergyChange,
                gymMoodChange,
                gymSocialChange,
                gymAnxietyChange,
                gymCleanlinessChange,
                gymMinDurationBlocks,
                gymMaxDurationBlocks
            );
        }
        else
        {
            CloseUI();
        }
    }

    public void TravelHome()
    {
        bool wasWalking = walkManager != null && walkManager.isWalking;

        if (wasWalking)
        {
            if (applyReturnHomeEffects && walkManager != null)
            {
                walkManager.ApplyReturnHomeAdjustments(
                    returnEnergyChange,
                    returnMoodChange,
                    returnSocialChange,
                    returnAnxietyChange,
                    returnCleanlinessChange
                );
            }

            if (walkManager != null)
                walkManager.EndWalk(true);

            TeleportPlayer(homeWaypoint, homeCameraBounds);

            if (tutorialManager != null)
                tutorialManager.NotifyAction("travel_home");

            if (actionNotificationUI != null)
                actionNotificationUI.ShowMessage("You went home.");

            if (audioManager != null)
                audioManager.PlayDoor();

            CloseUI();
            return;
        }

        if (applyReturnHomeEffects)
        {
            ExecuteTravelAction(
                "returned home",
                "travel_home",
                returnEnergyChange,
                returnMoodChange,
                returnSocialChange,
                returnAnxietyChange,
                returnCleanlinessChange,
                returnTimeIncrease
            );
        }

        TeleportPlayer(homeWaypoint, homeCameraBounds);

        if (tutorialManager != null)
            tutorialManager.NotifyAction("travel_home");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You went home.");

        if (audioManager != null)
            audioManager.PlayDoor();

        CloseUI();
    }

    public void CancelTravel()
    {
        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You decided not to go anywhere.");

        CloseUI();
    }

    void ExecuteTravelAction(string pastTenseVerb, string activityID, int energyChange, int moodChange, int socialChange, int anxietyChange, int cleanlinessChange, int timeIncrease)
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

        if (multiplierManager != null)
        {
            finalChanges = multiplierManager.GetModifiedChanges(activityID, baseChanges);
            multiplierManager.AddPatternNotes(
                activityID,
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

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock(activityID);

        if (timeIncrease > 0)
            timeManager.IncreaseTime(timeIncrease);

        int endDay = timeManager.day;
        int endTime = timeManager.currentTime;
        PlayerStatSnapshot endSnapshot = playerData.GetCurrentSnapshot();

        playerData.RecordStructuredActionLog(
            pastTenseVerb,
            startDay,
            startTime,
            endDay,
            endTime,
            startSnapshot,
            endSnapshot,
            patternNotes
        );
    }

    void TeleportPlayer(Transform targetWaypoint, PolygonCollider2D targetBounds)
    {
        if (currentPlayer == null || targetWaypoint == null)
            return;

        Vector3 targetPosition = targetWaypoint.position + new Vector3(playerOffset.x, playerOffset.y, 0f);
        currentPlayer.position = targetPosition;

        if (confiner != null && targetBounds != null)
        {
            confiner.BoundingShape2D = targetBounds;
            confiner.InvalidateCache();
        }
    }

    void CloseUI()
    {
        if (interactionUI != null)
            interactionUI.CloseUI();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInRange = true;
        currentPlayer = collision.transform;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerInRange = false;
        currentPlayer = null;
    }
}