using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [Header("UI Panel")]
    public GameObject panel;

    public void OpenUI()
    {
        if (panel != null)
        {
            panel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void CloseUI()
    {
        if (panel != null)
        {
            panel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}