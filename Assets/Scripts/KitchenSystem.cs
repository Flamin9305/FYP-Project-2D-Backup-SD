using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class KitchenSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject kitchenPanel;

    [Header("References")]
    public ActionNotificationUI actionNotificationUI;
    public MultiplierManager multiplierManager;
    public PlayerData playerData;
    public TimeManager timeManager;
    public AudioManager audioManager;

    [Header("Snack Effects")]
    public int snackEnergyChange = 5;
    public int snackMoodChange = 0;
    public int snackSocialChange = 0;
    public int snackAnxietyChange = 0;
    public int snackCleanlinessChange = 0;
    public int snackHungerRestore = 1;
    public int snackTimeIncrease = 1;

    [Header("Heavy Meal Effects")]
    public int mealEnergyChange = 10;
    public int mealMoodChange = 0;
    public int mealSocialChange = 0;
    public int mealAnxietyChange = 0;
    public int mealCleanlinessChange = 0;
    public int mealHungerRestore = 2;
    public int mealTimeIncrease = 2;

    [Header("Energy Drink Effects")]
    public int drinkEnergyChange = 15;
    public int drinkMoodChange = 0;
    public int drinkSocialChange = 0;
    public int drinkAnxietyChange = 5;
    public int drinkCleanlinessChange = 0;
    public int drinkTimeIncrease = 0;

    private bool isPlayerNearby = false;
    private TaskManager taskManager;
    private TutorialManager tutorialManager;

    void Start()
    {
        taskManager = FindObjectOfType<TaskManager>();
        tutorialManager = FindObjectOfType<TutorialManager>();

        if (actionNotificationUI == null)
            actionNotificationUI = FindObjectOfType<ActionNotificationUI>();

        if (multiplierManager == null)
            multiplierManager = FindObjectOfType<MultiplierManager>();

        if (audioManager == null)
            audioManager = FindObjectOfType<AudioManager>();
    }

    void Update()
    {
        if (isPlayerNearby && Keyboard.current.eKey.wasPressedThisFrame)
            OpenKitchenUI();
    }

    void OpenKitchenUI()
    {
        if (kitchenPanel != null)
        {
            kitchenPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void MakeSnack()
    {
        ExecuteKitchenAction(
            "snack",
            "cooked a snack",
            snackEnergyChange,
            snackMoodChange,
            snackSocialChange,
            snackAnxietyChange,
            snackCleanlinessChange,
            snackHungerRestore,
            snackTimeIncrease
        );

        if (taskManager != null)
            taskManager.UpdateTaskProgress("snack");
        else if (playerData != null)
            playerData.TrackAction("snack");

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock("snack");

        if (tutorialManager != null)
            tutorialManager.NotifyAction("snack");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You made a snack and ate it. It took 30 minutes.");

        if (audioManager != null)
            audioManager.PlayGenericActivity();

        CloseKitchenUI();
    }

    public void MakeHeavyMeal()
    {
        ExecuteKitchenAction(
            "heavy_meal",
            "cooked a meal",
            mealEnergyChange,
            mealMoodChange,
            mealSocialChange,
            mealAnxietyChange,
            mealCleanlinessChange,
            mealHungerRestore,
            mealTimeIncrease
        );

        if (playerData != null)
            playerData.TrackAction("heavy_meal");

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock("heavy_meal");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You made a heavy meal and ate it. It took 1 hour.");

        if (audioManager != null)
            audioManager.PlayGenericActivity();

        CloseKitchenUI();
    }

    public void DrinkEnergyDrink()
    {
        ExecuteKitchenAction(
            "energy_drink",
            "drank an energy drink",
            drinkEnergyChange,
            drinkMoodChange,
            drinkSocialChange,
            drinkAnxietyChange,
            drinkCleanlinessChange,
            0,
            drinkTimeIncrease
        );

        if (playerData != null)
            playerData.TrackAction("energy_drink");

        if (multiplierManager != null)
            multiplierManager.RegisterActivityBlock("energy_drink");

        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You drank an energy drink.");

        if (audioManager != null)
            audioManager.PlayGenericActivity();

        CloseKitchenUI();
    }

    void ExecuteKitchenAction(
        string activityID,
        string pastTenseVerb,
        int energy,
        int mood,
        int social,
        int anxiety,
        int cleanliness,
        int hungerRestore,
        int timeIncrease)
    {
        if (playerData == null || timeManager == null)
            return;

        int startDay = timeManager.day;
        int startTime = timeManager.currentTime;
        PlayerStatSnapshot startSnapshot = playerData.GetCurrentSnapshot();

        ActivityStatChanges baseChanges = new ActivityStatChanges(
            energy,
            mood,
            social,
            anxiety,
            cleanliness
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

        if (hungerRestore > 0)
            playerData.RestoreHunger(hungerRestore);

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

    public void Cancel()
    {
        if (actionNotificationUI != null)
            actionNotificationUI.ShowMessage("You decided not to eat or drink anything.");

        CloseKitchenUI();
    }

    void CloseKitchenUI()
    {
        if (kitchenPanel != null)
        {
            kitchenPanel.SetActive(false);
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