using UnityEngine;
using TMPro;

public class MainMenuWarningPanel : MonoBehaviour
{
    [Header("UI")]
    public GameObject warningPanel;

    void Start()
    {

        if (warningPanel != null)
            warningPanel.SetActive(true);
    }

    public void CloseWarningPanel()
    {
        if (warningPanel != null)
            warningPanel.SetActive(false);
    }
}