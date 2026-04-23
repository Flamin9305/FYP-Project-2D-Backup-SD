using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [Header("Time Settings")]
    public int currentTime = 360;
    public int day = 0;

    [Header("Passive Time Progression")]
    public int passiveMinuteIncrease = 1;
    public float passiveWaitSeconds = 2f;

    [Header("Activity Time Conversion")]
    public int activityMinutesPerUnit = 30;

    [Header("Placeholder Stat Tick")]
    public float statTickSeconds = 1f;

    [Header("Tutorial Day Lock")]
    public bool lockDayAtZero = false;

    [Header("References")]
    public PlayerData playerData;

    public event Action OnMinutePassed;

    private float passiveTimeTimer = 0f;
    private float statTickTimer = 0f;
    private bool pendingMidnightReflection = false;

    void Update()
    {
        HandlePassiveTime();
        HandlePlaceholderStatTick();
    }

    void HandlePassiveTime()
    {
        if (passiveWaitSeconds <= 0f || passiveMinuteIncrease <= 0)
            return;

        passiveTimeTimer += Time.deltaTime;

        if (passiveTimeTimer >= passiveWaitSeconds)
        {
            passiveTimeTimer -= passiveWaitSeconds;
            AdvanceMinutes(passiveMinuteIncrease);
        }
    }

    void HandlePlaceholderStatTick()
    {
        if (statTickSeconds <= 0f)
            return;

        statTickTimer += Time.deltaTime;

        if (statTickTimer >= statTickSeconds)
        {
            statTickTimer -= statTickSeconds;

            if (playerData != null)
            {
                playerData.ModifyStats(0, 0, 0, 0, 0);
            }
        }
    }

    public void IncreaseTime(int amount)
    {
        if (amount <= 0)
            return;

        int minutesToAdd = amount * activityMinutesPerUnit;
        AdvanceMinutes(minutesToAdd);
    }

    public void AdvanceMinutes(int minutesToAdd)
    {
        if (minutesToAdd <= 0)
            return;

        for (int i = 0; i < minutesToAdd; i++)
        {
            currentTime++;

            if (playerData != null)
            {
                playerData.AdvanceHungerTimer(1);
                playerData.AdvanceCleanlinessTimer(1);
            }

            if (currentTime >= 1440)
            {
                currentTime = 0;

                if (!(lockDayAtZero && day == 0))
                {
                    day++;
                    pendingMidnightReflection = true;
                    Debug.Log("Day advanced: " + day);
                }
            }

            OnMinutePassed?.Invoke();
        }

        Debug.Log("Time: " + GetFormattedTime());
    }

    public void NextDay()
    {
        if (day == 0 && lockDayAtZero)
        {
            lockDayAtZero = false;
            day = 1;
            currentTime = 360;
            ResetInternalTimers();
            Debug.Log("Next Day: " + day + " Time: " + GetFormattedTime());
            return;
        }

        int nextMorningMinutes = GetMinutesUntilTargetTime(6, 0);
        AdvanceMinutes(nextMorningMinutes);
        ResetInternalTimers();
        Debug.Log("Next Day: " + day + " Time: " + GetFormattedTime());
    }

    public void StartFirstDay()
    {
        lockDayAtZero = false;
        day = 1;
        currentTime = 360;
        ResetInternalTimers();
    }

    public string GetFormattedTime()
    {
        int hours = currentTime / 60;
        int minutes = currentTime % 60;

        return hours.ToString("00") + ":" + minutes.ToString("00");
    }

    public string GetFormattedTimeAfterMinutes(int minutesToAdd)
    {
        int futureTime = currentTime + minutesToAdd;

        while (futureTime >= 1440)
        {
            futureTime -= 1440;
        }

        int hours = futureTime / 60;
        int minutes = futureTime % 60;

        return hours.ToString("00") + ":" + minutes.ToString("00");
    }

    public int GetCurrentHour()
    {
        return currentTime / 60;
    }

    public bool HasPendingMidnightReflection()
    {
        return pendingMidnightReflection;
    }

    public void ClearPendingMidnightReflection()
    {
        pendingMidnightReflection = false;
    }

    public void ResetTime()
    {
        currentTime = 360;
        day = 0;
        pendingMidnightReflection = false;
        ResetInternalTimers();
    }

    public int GetMinutesUntilTargetTime(int targetHour, int targetMinute)
    {
        int targetTotalMinutes = (targetHour * 60) + targetMinute;

        if (targetTotalMinutes >= currentTime)
            return targetTotalMinutes - currentTime;

        return (1440 - currentTime) + targetTotalMinutes;
    }

    void ResetInternalTimers()
    {
        passiveTimeTimer = 0f;
        statTickTimer = 0f;
    }
}