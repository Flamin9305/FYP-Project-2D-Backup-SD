using UnityEngine;
using UnityEngine.UI;

public class HungerBarUI : MonoBehaviour
{
    public PlayerData playerData;
    public Image hungerFill;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();
    }

    void Update()
    {
        if (playerData == null || hungerFill == null)
            return;

        float fill = (float)playerData.hunger / playerData.maxHunger;

        hungerFill.fillAmount = fill;
    }
}