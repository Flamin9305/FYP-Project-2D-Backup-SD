using System.Collections;
using UnityEngine;
using TMPro;

public class ActionNotificationUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject notificationPanel;
    public TextMeshProUGUI notificationText;

    [Header("Settings")]
    public float displayDuration = 2f;

    private Coroutine currentRoutine;

    public void ShowMessage(string message)
    {
        if (notificationPanel == null || notificationText == null)
            return;

        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(ShowMessageRoutine(message));
    }

    IEnumerator ShowMessageRoutine(string message)
    {
        notificationPanel.SetActive(true);
        notificationText.text = message;

        yield return new WaitForSecondsRealtime(displayDuration);

        notificationPanel.SetActive(false);
        currentRoutine = null;
    }
}