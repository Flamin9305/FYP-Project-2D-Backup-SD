using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class ReflectionSystem : MonoBehaviour
{
    [Header("UI")]
    public GameObject reflectionPanel;
    public TextMeshProUGUI reflectionText;

    [Header("Saved Reflection UI")]
    public GameObject savedReflectionPanel;
    public TextMeshProUGUI savedReflectionText;

    private string lastReflectionText = "";
    private bool hasSavedReflection = false;

    [Header("References")]
    public PlayerData playerData;
    public TimeManager timeManager;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (timeManager == null)
            timeManager = FindObjectOfType<TimeManager>();

        if (savedReflectionPanel != null)
            savedReflectionPanel.SetActive(false);
    }

    void Update()
    {
        if (timeManager != null &&
            timeManager.HasPendingMidnightReflection() &&
            reflectionPanel != null &&
            !reflectionPanel.activeSelf)
        {
            ShowReflection();
            timeManager.ClearPendingMidnightReflection();
        }

        if (reflectionPanel != null &&
            reflectionPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CloseReflection();
        }
        if (savedReflectionPanel != null &&
            savedReflectionPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CloseSavedReflectionPanel();
        }
    }

    public void ShowReflection()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (reflectionPanel != null)
        {
            reflectionPanel.SetActive(true);
            Time.timeScale = 0f;
        }

        string generatedText = GenerateReflectionText();

        lastReflectionText = generatedText;
        hasSavedReflection = true;

        if (reflectionText != null)
        {
            reflectionText.text = generatedText;
        }
    }

    public void CloseReflection()
    {
        if (reflectionPanel != null)
        {
            reflectionPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void ToggleSavedReflectionPanel()
    {
        if (savedReflectionPanel == null)
            return;

        if (savedReflectionPanel.activeSelf)
        {
            CloseSavedReflectionPanel();
            return;
        }

        savedReflectionPanel.SetActive(true);
        Time.timeScale = 0f;

        if (savedReflectionText != null)
        {
            if (hasSavedReflection)
                savedReflectionText.text = lastReflectionText;
            else
                savedReflectionText.text = "No previous reflection is available yet.";
        }
    }

    public void CloseSavedReflectionPanel()
    {
        if (savedReflectionPanel != null)
            savedReflectionPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    string GenerateReflectionText()
    {
        if (playerData == null)
            return "You take a moment to reflect on your day.";

        string anxietyLine = GetAnxietyLine();
        string moodLine = GetMoodLine();
        string energyLine = GetEnergyLine();
        string hungerLine = GetHungerLine();
        string cleanlinessLine = GetCleanlinessLine();
        string combinedLine = GetCombinedLine();

        string finalText = "";
        finalText += anxietyLine;
        finalText += "\n\n" + moodLine;
        finalText += "\n\n" + energyLine;

        if (!string.IsNullOrEmpty(hungerLine))
            finalText += "\n\n" + hungerLine;

        if (!string.IsNullOrEmpty(cleanlinessLine))
            finalText += "\n\n" + cleanlinessLine;

        if (!string.IsNullOrEmpty(combinedLine))
            finalText += "\n\n" + combinedLine;

        return finalText;
    }

    string GetAnxietyLine()
    {
        if (playerData.anxiety >= 85)
            return "You end the day with a lot still on your mind, and it is difficult to fully relax.";

        if (playerData.anxiety >= 65)
            return "Your thoughts still feel busy, and it is not easy to fully settle.";

        if (playerData.anxiety >= 40)
            return "There is still some tension sitting in the background of your thoughts.";

        if (playerData.anxiety >= 20)
            return "Your mind feels mostly steady, though a little tension still lingers.";

        return "Your thoughts feel relatively calm at the end of the day.";
    }

    string GetMoodLine()
    {
        if (playerData.mood >= 85)
            return "You feel very positive today, and it is easier to notice the good parts of the moment.";

        if (playerData.mood >= 65)
            return "You feel quite positive today, and your mood feels fairly light.";

        if (playerData.mood >= 40)
            return "Your mood feels fairly neutral, without leaning too strongly in either direction.";

        if (playerData.mood >= 20)
            return "Your mood feels low today, and things seem a little heavier than usual.";

        return "You feel deeply low today, and it is difficult to find much comfort in the moment.";
    }

    string GetEnergyLine()
    {
        if (playerData.energy >= 85)
            return "You feel well rested, and you still have plenty of energy left.";

        if (playerData.energy >= 65)
            return "You still feel reasonably rested, with enough energy left to feel steady.";

        if (playerData.energy >= 40)
            return "Your energy feels moderate, and you can notice the day beginning to catch up with you.";

        if (playerData.energy >= 20)
            return "You feel tired, and your energy is running low.";

        return "You feel exhausted, and your body is asking for rest.";
    }

    string GetHungerLine()
    {
        if (playerData.hunger <= 0)
            return "You feel like having a meal.";

        if (playerData.hunger == 1)
            return "You feel like having a snack.";

        return "";
    }

    string GetCleanlinessLine()
    {
        if (playerData.cleanliness <= 10)
            return "You feel very physically uncomfortable, and it is hard to ignore it.";

        if (playerData.cleanliness <= 20)
            return "Physical discomfort is still present, and it is easy to notice.";

        if (playerData.cleanliness <= 40)
            return "You feel somewhat physically uncomfortable by the end of the day.";

        if (playerData.cleanliness >= 80)
            return "You feel physically comfortable and refreshed.";

        return "";
    }

    string GetCombinedLine()
    {
        if (playerData.energy >= 70 && playerData.mood >= 70 && playerData.anxiety <= 30)
            return "Altogether, you feel fairly settled, and things seem manageable right now.";

        if (playerData.energy <= 25 && playerData.anxiety >= 75)
            return "Taken together, the day has left you drained, and it feels hard to properly unwind.";

        if (playerData.energy <= 25 && playerData.mood <= 25)
            return "Taken together, you feel worn down both physically and emotionally.";

        if (playerData.cleanliness <= 20 && playerData.anxiety >= 40)
            return "The combination of tension and physical discomfort makes it harder to fully relax.";

        if (playerData.mood >= 65 && playerData.energy >= 65)
            return "Overall, you feel fairly steady, with a sense that you can carry yourself into tomorrow.";

        if (playerData.mood <= 25 && playerData.anxiety >= 65)
            return "Overall, the day feels heavy, and it is difficult to fully settle at the end of it.";

        if (playerData.energy <= 40)
            return "Overall, the day seems to have taken a lot out of you.";

        return "Overall, you take in the day as it was and sit with how it has left you feeling.";
    }
}