using UnityEngine;
using UnityEngine.UI;

public class EnergyBarUI : MonoBehaviour
{
    public PlayerData playerData;
    public Image energyFill;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();
    }

    void Update()
    {
        if (playerData == null || energyFill == null)
            return;

        if (playerData.maxEnergy <= 0)
            return;

        float fill = (float)playerData.energy / playerData.maxEnergy;

        energyFill.fillAmount = fill;
    }
}