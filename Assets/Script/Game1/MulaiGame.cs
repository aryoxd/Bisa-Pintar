using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class MainMenuController : MonoBehaviour
{
    [Header("Panel Pemilihan Kategori (Pop-up)")]
    [SerializeField] private GameObject categoryPopupPanel;
    [SerializeField] private GameObject videoCategoryPopupPanel;

    [Header("Panel Utama & Video")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject videoIPAPanel;
    [SerializeField] private GameObject videoIPSPanel;

    [Header("Video Clips (IPA)")]
    [SerializeField] private VideoClip[] ipaVideoClips;

    [Header("Video Clips (IPS)")]
    [SerializeField] private VideoClip[] ipsVideoClips;

    [Header("Video Player Setup")]
    [SerializeField] private GameObject videoPlayerPanel;
    [SerializeField] private RawImage videoRawImage;
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Video Controls Setup")]
    [SerializeField] private Slider videoProgressBar;
    [SerializeField] private Slider videoVolumeSlider;
    [SerializeField] private TMPro.TextMeshProUGUI playPauseText;
    [SerializeField] private TMPro.TextMeshProUGUI videoTimeText;

    private RenderTexture videoRenderTexture;
    private bool isUpdatingProgressFromVideo = false;

    private void Awake()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoEnd;
        }

        if (videoVolumeSlider != null)
        {
            videoVolumeSlider.value = 1f; // Default volume to max
            videoVolumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
    }

    void Start()
    {
        // Pastikan pop-up tersembunyi di awal game
        if (categoryPopupPanel != null)
        {
            categoryPopupPanel.SetActive(false);
        }
        if (videoCategoryPopupPanel != null)
        {
            videoCategoryPopupPanel.SetActive(false);
        }
        if (videoIPAPanel != null)
        {
            videoIPAPanel.SetActive(false);
        }
        if (videoIPSPanel != null)
        {
            videoIPSPanel.SetActive(false);
        }
        if (videoPlayerPanel != null)
        {
            videoPlayerPanel.SetActive(false);
        }
    }

    private string FormatTime(double timeInSeconds)
    {
        int minutes = Mathf.FloorToInt((float)timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt((float)timeInSeconds % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void UpdateTimeText(double currentTime, double totalDuration)
    {
        if (videoTimeText != null)
        {
            videoTimeText.text = $"{FormatTime(currentTime)} / {FormatTime(totalDuration)}";
        }
    }

    void Update()
    {
        if (videoPlayer != null && videoPlayer.isPlaying && videoProgressBar != null && !isUpdatingProgressFromVideo)
        {
            isUpdatingProgressFromVideo = true;
            videoProgressBar.value = videoPlayer.length > 0 ? (float)(videoPlayer.time / videoPlayer.length) : 0f;
            isUpdatingProgressFromVideo = false;

            UpdateTimeText(videoPlayer.time, videoPlayer.length);
        }
    }

    private void OnVideoEnd(VideoPlayer source)
    {
        if (playPauseText != null)
        {
            playPauseText.text = "PLAY";
        }
        if (videoTimeText != null && videoPlayer != null)
        {
            UpdateTimeText(videoPlayer.length, videoPlayer.length);
        }
    }

    public void OnStartButtonClicked()
    {
        // Tampilkan pop-up pemilihan kategori
        if (categoryPopupPanel != null)
        {
            categoryPopupPanel.SetActive(true);
        }
        else
        {
            // Fallback jika panel belum di-assign, langsung mainkan IPA (default)
            Debug.LogWarning("categoryPopupPanel belum di-assign di Inspector. Langsung memulai kategori IPA.");
            PlayIPA();
        }
    }

    public void OnVideoButtonClicked()
    {
        // Tampilkan pop-up pemilihan kategori untuk Video
        if (videoCategoryPopupPanel != null)
        {
            videoCategoryPopupPanel.SetActive(true);
        }
    }

    public void PlayIPA()
    {
        if (LifeManager.Instance != null)
            LifeManager.Instance.ResetLives();

        SceneOrderManager.Instance?.StartGameSequence(SceneOrderManager.QuizCategory.IPA);
        ClosePopup();
    }

    public void PlayIPS()
    {
        if (LifeManager.Instance != null)
            LifeManager.Instance.ResetLives();

        SceneOrderManager.Instance?.StartGameSequence(SceneOrderManager.QuizCategory.IPS);
        ClosePopup();
    }

    public void ShowVideoIPA()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (videoIPAPanel != null)
            videoIPAPanel.SetActive(true);

        ClosePopup();
    }

    public void ShowVideoIPS()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (videoIPSPanel != null)
            videoIPSPanel.SetActive(true);

        ClosePopup();
    }

    public void CloseVideoPanel()
    {
        if (videoIPAPanel != null)
            videoIPAPanel.SetActive(false);

        if (videoIPSPanel != null)
            videoIPSPanel.SetActive(false);

        if (menuPanel != null)
            menuPanel.SetActive(true);

        CloseVideoPlayer();
    }

    public void PlayVideoIPA(int index)
    {
        if (ipaVideoClips != null && index >= 0 && index < ipaVideoClips.Length)
        {
            if (ipaVideoClips[index] == null)
            {
                Debug.LogWarning($"Video IPA pada index {index} bernilai null! Harap masukkan file video pada slot index {index} di Inspector MainMenuController.");
            }
            PlayVideo(ipaVideoClips[index]);
        }
        else
        {
            Debug.LogWarning($"Index video IPA {index} di luar batas atau array bernilai null!");
        }
    }

    public void PlayVideoIPS(int index)
    {
        if (ipsVideoClips != null && index >= 0 && index < ipsVideoClips.Length)
        {
            if (ipsVideoClips[index] == null)
            {
                Debug.LogWarning($"Video IPS pada index {index} bernilai null! Harap masukkan file video pada slot index {index} di Inspector MainMenuController.");
            }
            PlayVideo(ipsVideoClips[index]);
        }
        else
        {
            Debug.LogWarning($"Index video IPS {index} di luar batas atau array bernilai null!");
        }
    }

    private void PlayVideo(VideoClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("VideoClip is null! Silakan masukkan file video Anda pada Inspector MainMenuController.");
            return;
        }

        if (videoPlayerPanel != null)
        {
            videoPlayerPanel.SetActive(true);
        }

        if (videoPlayer != null)
        {
            if (videoRenderTexture == null)
            {
                videoRenderTexture = new RenderTexture(1920, 1080, 24);
                videoRenderTexture.Create();
            }

            videoPlayer.source = VideoSource.VideoClip;
            videoPlayer.clip = clip;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = videoRenderTexture;

            if (videoRawImage != null)
            {
                videoRawImage.texture = videoRenderTexture;
            }

            if (videoProgressBar != null)
            {
                videoProgressBar.value = 0f;
            }

            if (playPauseText != null)
            {
                playPauseText.text = "PAUSE";
            }

            UpdateTimeText(0, clip.length);

            if (videoVolumeSlider != null)
            {
                for (ushort i = 0; i < videoPlayer.controlledAudioTrackCount; i++)
                {
                    videoPlayer.SetDirectAudioVolume(i, videoVolumeSlider.value);
                }
            }

            videoPlayer.Play();
            BackgroundMusic.LowerVolume(0.15f); // Kurangi volume musik latar menjadi 15%
        }
    }

    public void CloseVideoPlayer()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        if (videoPlayerPanel != null)
        {
            videoPlayerPanel.SetActive(false);
        }

        BackgroundMusic.RestoreVolume(); // Kembalikan volume musik latar ke semula
    }

    public void TogglePlayPause()
    {
        if (videoPlayer != null)
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Pause();
                if (playPauseText != null) playPauseText.text = "PLAY";
            }
            else
            {
                videoPlayer.Play();
                if (playPauseText != null) playPauseText.text = "PAUSE";
            }
        }
    }

    public void SkipForward()
    {
        if (videoPlayer != null && videoPlayer.length > 0)
        {
            videoPlayer.time = Mathf.Clamp((float)videoPlayer.time + 10f, 0f, (float)videoPlayer.length);
        }
    }

    public void SkipBackward()
    {
        if (videoPlayer != null && videoPlayer.length > 0)
        {
            videoPlayer.time = Mathf.Clamp((float)videoPlayer.time - 10f, 0f, (float)videoPlayer.length);
        }
    }

    public void OnProgressBarValueChanged(float value)
    {
        if (!isUpdatingProgressFromVideo && videoPlayer != null && videoPlayer.length > 0)
        {
            videoPlayer.time = value * videoPlayer.length;
        }
    }

    public void OnVolumeChanged(float value)
    {
        if (videoPlayer != null)
        {
            for (ushort i = 0; i < videoPlayer.controlledAudioTrackCount; i++)
            {
                videoPlayer.SetDirectAudioVolume(i, value);
            }
        }
    }

    public void OpenVideoURL(string url)
    {
        if (!string.IsNullOrEmpty(url))
        {
            Application.OpenURL(url);
        }
    }

    public void ClosePopup()
    {
        if (categoryPopupPanel != null)
        {
            categoryPopupPanel.SetActive(false);
        }
        if (videoCategoryPopupPanel != null)
        {
            videoCategoryPopupPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (videoRenderTexture != null)
        {
            Destroy(videoRenderTexture);
            videoRenderTexture = null;
        }
        BackgroundMusic.RestoreVolume(); // Pastikan volume dikembalikan jika komponen hancur
    }
}



