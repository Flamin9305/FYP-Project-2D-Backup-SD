using UnityEngine;
using UnityEngine.UI;

public class MoodUI : MonoBehaviour
{
    public PlayerData playerData;
    public Image moodImage;

    [Header("Sprites")]
    public Sprite lowMoodSprite;
    public Sprite midMoodSprite;
    public Sprite highMoodSprite;

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();
    }

    void Update()
    {
        if (playerData == null || moodImage == null)
            return;

        int mood = playerData.mood;

        if (mood <= 25)
        {
            moodImage.sprite = lowMoodSprite;
        }
        else if (mood <= 50)
        {
            moodImage.sprite = midMoodSprite;
        }
        else
        {
            moodImage.sprite = highMoodSprite;
        }
    }
}