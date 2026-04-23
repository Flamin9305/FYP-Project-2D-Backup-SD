using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource footstepSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip buttonClickClip;
    public AudioClip footstepClip;
    public AudioClip genericActivityClip;
    public AudioClip doorClip;
    public AudioClip stomachGrowlClip;

    [Header("Anxiety Music Dimming")]
    public PlayerData playerData;
    [Range(0f, 1f)] public float minMusicMultiplierAtMaxAnxiety = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;

            if (!musicSource.isPlaying)
                musicSource.Play();
        }

        if (footstepSource != null && footstepClip != null)
        {
            footstepSource.clip = footstepClip;
            footstepSource.loop = true;
            footstepSource.playOnAwake = false;
        }

        ApplyVolumes();
    }

    void Update()
    {
        if (playerData == null)
            playerData = FindObjectOfType<PlayerData>();

        ApplyVolumes();
    }

    void ApplyVolumes()
    {
        float sfxVolume = 1f;
        float musicVolume = 1f;

        if (GameSettingsManager.Instance != null)
        {
            sfxVolume = GameSettingsManager.Instance.GetSfxVolume() / 100f;
            musicVolume = GameSettingsManager.Instance.GetMusicVolume() / 100f;
        }

        float anxietyMultiplier = 1f;

        if (playerData != null && playerData.maxAnxiety > 0)
        {
            float anxietyPercent = (float)playerData.anxiety / playerData.maxAnxiety;
            anxietyMultiplier = Mathf.Lerp(1f, minMusicMultiplierAtMaxAnxiety, anxietyPercent);
        }

        if (musicSource != null)
            musicSource.volume = musicVolume * anxietyMultiplier;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;

        if (footstepSource != null)
            footstepSource.volume = sfxVolume;
    }
    
    public void SetSfxVolume(float value)
    {
        if (GameSettingsManager.Instance != null)
            GameSettingsManager.Instance.SetSfxVolume(value);

        ApplyVolumes();
    }

    public void SetMusicVolume(float value)
    {
        if (GameSettingsManager.Instance != null)
            GameSettingsManager.Instance.SetMusicVolume(value);

        ApplyVolumes();
    }

    public void PlayButtonClick()
    {
        if (sfxSource == null || buttonClickClip == null)
            return;

        sfxSource.PlayOneShot(buttonClickClip);
    }

    public void PlayGenericActivity()
    {
        if (sfxSource == null || genericActivityClip == null)
            return;

        sfxSource.PlayOneShot(genericActivityClip);
    }

    public void PlayDoor()
    {
        if (sfxSource == null || doorClip == null)
            return;

        sfxSource.PlayOneShot(doorClip);
    }

    public void PlayStomachGrowl()
    {
        if (sfxSource == null || stomachGrowlClip == null)
            return;

        sfxSource.PlayOneShot(stomachGrowlClip);
    }

    public void StartFootsteps()
    {
        if (footstepSource == null || footstepClip == null)
            return;

        if (!footstepSource.isPlaying)
            footstepSource.Play();
    }

    public void StopFootsteps()
    {
        if (footstepSource == null)
            return;

        if (footstepSource.isPlaying)
            footstepSource.Stop();
    }
}