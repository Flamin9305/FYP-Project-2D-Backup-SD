using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    public Image[] tabImages;
    public GameObject[] pages;

    [Header("Tab Colors")]
    public Color activeColor = new Color32(0x43, 0x3B, 0x6F, 255);   // #433B6F
    public Color inactiveColor = new Color32(0x2D, 0x28, 0x49, 255); // #2D2849

    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int tabNo)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
            tabImages[i].color = inactiveColor;
        }

        pages[tabNo].SetActive(true);
        tabImages[tabNo].color = activeColor;
    }
}