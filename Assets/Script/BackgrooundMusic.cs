using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    private static BackgroundMusic instance;
    private AudioSource audioSource;
    private float originalVolume = 1f;
    private bool isVolumeLowered = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                float savedVolume = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
                audioSource.volume = savedVolume;
                originalVolume = savedVolume;
                audioSource.mute = false; // ensure not muted by legacy toggle
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void SetVolume(float volume)
    {
        if (instance != null)
        {
            instance.originalVolume = volume;
            if (instance.audioSource != null && !instance.isVolumeLowered)
            {
                instance.audioSource.volume = volume;
            }
        }
        PlayerPrefs.SetFloat("BGMVolume", volume);
        PlayerPrefs.Save();
    }

    public static void SetMute(bool mute)
    {
        if (instance != null && instance.audioSource != null)
        {
            instance.audioSource.mute = mute;
        }
    }

    public static void LowerVolume(float multiplier = 0.2f)
    {
        if (instance != null && instance.audioSource != null)
        {
            if (!instance.isVolumeLowered)
            {
                instance.originalVolume = instance.audioSource.volume;
                instance.isVolumeLowered = true;
            }
            instance.audioSource.volume = instance.originalVolume * multiplier;
        }
    }

    public static void RestoreVolume()
    {
        if (instance != null && instance.audioSource != null && instance.isVolumeLowered)
        {
            instance.audioSource.volume = instance.originalVolume;
            instance.isVolumeLowered = false;
        }
    }
}
