using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ActivityStatChanges
{
    public int energyChange;
    public int moodChange;
    public int socialChange;
    public int anxietyChange;
    public int cleanlinessChange;

    public ActivityStatChanges(int energy, int mood, int social, int anxiety, int cleanliness)
    {
        energyChange = energy;
        moodChange = mood;
        socialChange = social;
        anxietyChange = anxiety;
        cleanlinessChange = cleanliness;
    }
}

public class MultiplierManager : MonoBehaviour
{
    [Header("References")]
    public PlayerData playerData;

    [Header("Hunger Multiplier")]
    public bool blockMoodGainWhenHungerIsZero = true;

    [Header("Low Mood Anxiety Multiplier")]
    public int lowMoodThreshold = 25;
    public int lowMoodAnxietyIncreasePercent = 25;

    [Header("Study Streak Multiplier")]
    public int studyStreakThreshold = 3;
    public int extraStudyAnxietyPerBlock = 1;
    public int extraStudyMoodPenaltyPerBlock = 1;

    [Header("Pattern Thresholds")]
    public int lowCleanlinessPatternThreshold = 20;
    public int lowEnergyDrinkThreshold = 50;

    private int consecutiveStudyBlocks = 0;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();
    }

    public ActivityStatChanges GetModifiedChanges(string activityID, ActivityStatChanges baseChanges)
    {
        ActivityStatChanges modifiedChanges = baseChanges;

        if (playerData == null)
            return modifiedChanges;

        if (blockMoodGainWhenHungerIsZero && playerData.hunger <= 0 && modifiedChanges.moodChange > 0)
        {
            modifiedChanges.moodChange = 0;
        }

        if (playerData.mood <= lowMoodThreshold && modifiedChanges.anxietyChange > 0)
        {
            float multiplier = 1f + (lowMoodAnxietyIncreasePercent / 100f);
            modifiedChanges.anxietyChange = Mathf.CeilToInt(modifiedChanges.anxietyChange * multiplier);
        }

            /*
            if (activityID == "study" && consecutiveStudyBlocks >= studyStreakThreshold - 1)
            {
                modifiedChanges.anxietyChange += extraStudyAnxietyPerBlock;
                modifiedChanges.moodChange -= extraStudyMoodPenaltyPerBlock;
            }
            */
        return modifiedChanges;
    }

    public void AddPatternNotes(
        string activityID,
        PlayerStatSnapshot startSnapshot,
        ActivityStatChanges baseChanges,
        ActivityStatChanges finalChanges,
        List<string> patternNotes)
    {
        if (patternNotes == null)
            return;

        if (activityID == "sleep")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.cleanliness <= lowCleanlinessPatternThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with cleanliness at {startSnapshot.cleanliness}/{startSnapshot.maxCleanliness}.");
            }
        }

        if (activityID == "study")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.energy == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with energy at {startSnapshot.energy}/{startSnapshot.maxEnergy}.");
            }

            if (startSnapshot.mood <= lowMoodThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with mood at {startSnapshot.mood}/{startSnapshot.maxMood}.");
            }
        }

        if (activityID == "relax")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.cleanliness <= lowCleanlinessPatternThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with cleanliness at {startSnapshot.cleanliness}/{startSnapshot.maxCleanliness}.");
            }
        }

        if (activityID == "energy_drink")
        {
            if (startSnapshot.energy < lowEnergyDrinkThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with energy at {startSnapshot.energy}/{startSnapshot.maxEnergy}.");
            }
        }

        if (activityID == "university" || activityID == "travel_university")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.cleanliness <= lowCleanlinessPatternThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with cleanliness at {startSnapshot.cleanliness}/{startSnapshot.maxCleanliness}.");
            }

            if (startSnapshot.energy == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with energy at {startSnapshot.energy}/{startSnapshot.maxEnergy}.");
            }
        }

        if (activityID == "walk")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.cleanliness <= lowCleanlinessPatternThreshold)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with cleanliness at {startSnapshot.cleanliness}/{startSnapshot.maxCleanliness}.");
            }
        }

        if (activityID == "gym")
        {
            if (startSnapshot.hunger == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with hunger at {startSnapshot.hunger}/{startSnapshot.maxHunger}.");
            }

            if (startSnapshot.energy == 0)
            {
                AddUnique(patternNotes, $"Pattern noted: The player began this activity with energy at {startSnapshot.energy}/{startSnapshot.maxEnergy}.");
            }
        }

        if (blockMoodGainWhenHungerIsZero && startSnapshot.hunger == 0 && baseChanges.moodChange > 0 && finalChanges.moodChange == 0)
        {
            AddUnique(patternNotes, "Multiplier noted: Positive mood gain was blocked by the hunger multiplier.");
        }

        if (startSnapshot.mood <= lowMoodThreshold && baseChanges.anxietyChange > 0 && finalChanges.anxietyChange > baseChanges.anxietyChange)
        {
            AddUnique(patternNotes, "Multiplier noted: Anxiety increase was amplified by the low mood multiplier.");
        }

            /*
            if (activityID == "study" && consecutiveStudyBlocks >= studyStreakThreshold - 1)
            {
                AddUnique(patternNotes, "Multiplier noted: Study streak penalties were applied.");
            }
            */
    }

    void AddUnique(List<string> patternNotes, string note)
    {
        if (!patternNotes.Contains(note))
            patternNotes.Add(note);
    }

    public void RegisterActivityBlock(string activityID)
    {
        if (activityID == "study")
            consecutiveStudyBlocks++;
        else
            consecutiveStudyBlocks = 0;
    }

    public void ResetStudyStreak()
    {
        consecutiveStudyBlocks = 0;
    }

    public int GetConsecutiveStudyBlocks()
    {
        return consecutiveStudyBlocks;
    }
}