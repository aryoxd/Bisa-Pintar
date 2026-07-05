using UnityEngine;

public class ButtonClickSound : MonoBehaviour
{
    public AudioClip clickSound;
    [Range(0f, 1f)] public float sfxVolume = 0.5f;

    private AudioSource audioSource;

    public void OnButtonClicked()
    {
        audioSource = Camera.main != null ? Camera.main.GetComponent<AudioSource>() : null;
        if (audioSource == null)
        {
            GameObject existingObj = GameObject.Find("UIAudioSource");
            if (existingObj != null)
            {
                audioSource = existingObj.GetComponent<AudioSource>();
            }
            else
            {
                GameObject audioObj = new GameObject("UIAudioSource");
                audioSource = audioObj.AddComponent<AudioSource>();
                DontDestroyOnLoad(audioObj);
            }
        }

        if (clickSound != null && audioSource != null)
        {
            float savedSfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
            audioSource.PlayOneShot(clickSound, sfxVolume * savedSfxVol);
        }
    }
}
