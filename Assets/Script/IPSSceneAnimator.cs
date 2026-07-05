using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class IPSSceneAnimator : MonoBehaviour
{
    [Header("UI References (Auto-assigned if left empty)")]
    public RectTransform papanTulis;
    public RectTransform soal;
    public RectTransform soalText;
    public RectTransform soundButton;
    public RectTransform restartButton;
    public RectTransform balikHome;
    public RectTransform soundToggle;
    public RectTransform panelInfoSoal;

    // Store original Transform values to ensure they return to their exact editor layout positions
    private Vector2 origPapanTulisPos;
    private Vector3 origPapanTulisScale;
    private Quaternion origPapanTulisRot;

    private Vector2 origSoalPos;
    private Vector3 origSoalScale;
    private Quaternion origSoalRot;

    private Vector2 origSoalTextPos;
    private Vector3 origSoalTextScale;
    private Quaternion origSoalTextRot;

    private void Awake()
    {
        // Fallback auto-detection if references are not assigned in inspector
        if (papanTulis == null) papanTulis = FindChildRect("Papan Tulis");
        if (soal == null)
        {
            soal = FindChildRect("Soal");
            if (soal == null) soal = FindChildRect("Soal (1)"); // For IPS_Game8 compatibility
        }
        if (soalText == null) soalText = FindChildRect("SoalText");
        if (soundButton == null)
        {
            soundButton = FindChildRect("Settings Button");
            if (soundButton == null) soundButton = FindChildRect("Sound Button");
        }
        if (restartButton == null) restartButton = FindChildRect("Restart Button");
        if (balikHome == null) balikHome = FindChildRect("BalikHome");
        if (soundToggle == null) soundToggle = FindChildRect("SoundToggle");
        if (panelInfoSoal == null) panelInfoSoal = FindChildRect("Panel Info Soal");

        // Record original values before modifying them for animations
        if (papanTulis != null)
        {
            origPapanTulisPos = papanTulis.anchoredPosition;
            origPapanTulisScale = papanTulis.localScale;
            origPapanTulisRot = papanTulis.localRotation;
        }
        if (soal != null)
        {
            origSoalPos = soal.anchoredPosition;
            origSoalScale = soal.localScale;
            origSoalRot = soal.localRotation;
        }
        if (soalText != null)
        {
            origSoalTextPos = soalText.anchoredPosition;
            origSoalTextScale = soalText.localScale;
            origSoalTextRot = soalText.localRotation;
        }

        // Disable standard Animator components to avoid conflict with DOTween RectTransform modifications
        DisableAnimator(papanTulis);
        DisableAnimator(soal);
        DisableAnimator(soalText);
        DisableAnimator(panelInfoSoal);
    }

    private RectTransform FindChildRect(string childName)
    {
        Transform child = transform.Find(childName);
        return child != null ? child.GetComponent<RectTransform>() : null;
    }

    private void DisableAnimator(RectTransform rect)
    {
        if (rect != null)
        {
            Animator animator = rect.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = false;
            }
        }
    }

    private void Start()
    {
        PlayIntroAnimation();
    }

    private void PlayIntroAnimation()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        
        // Hide all elements initially
        SetInitialState();

        // Staggered fade/scale for utility buttons (Sound, Restart, Home, SoundToggle, Info Soal)
        System.Action playButtonsIntro = () =>
        {
            float btnDelay = 0f;
            AnimateButton(soundButton, ref btnDelay);
            AnimateButton(restartButton, ref btnDelay);
            AnimateButton(balikHome, ref btnDelay);
            AnimateButton(soundToggle, ref btnDelay);
            AnimateButton(panelInfoSoal, ref btnDelay);
        };

        float introDuration = 0f;
        int gameNum = GetGameNumber(sceneName);

        // Select animation scheme based on the active scene
        if (gameNum == 1)
        {
            introDuration = 1.2f;

            if (papanTulis != null)
            {
                papanTulis.DOScale(origPapanTulisScale, 1.2f).SetEase(Ease.OutElastic);
            }

            if (soal != null)
            {
                soal.DOAnchorPosX(origSoalPos.x, 0.8f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.3f);
            }

            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 1.0f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.5f);
            }
        }
        else if (gameNum == 2)
        {
            introDuration = 1.2f;

            if (papanTulis != null)
            {
                papanTulis.DOAnchorPosX(origPapanTulisPos.x, 1.0f)
                    .SetEase(Ease.OutCubic);
            }

            if (soal != null)
            {
                soal.DOAnchorPosX(origSoalPos.x, 1.0f)
                    .SetEase(Ease.OutCubic);
            }

            if (soalText != null)
            {
                soalText.DOAnchorPosY(origSoalTextPos.y, 0.8f)
                    .SetEase(Ease.OutBounce)
                    .SetDelay(0.4f);
            }
        }
        else if (gameNum == 3)
        {
            introDuration = 1.4f;

            if (papanTulis != null)
            {
                papanTulis.DOScale(origPapanTulisScale, 1.2f).SetEase(Ease.OutBack);
                papanTulis.DORotate(origPapanTulisRot.eulerAngles, 1.2f, RotateMode.FastBeyond360).SetEase(Ease.OutBack);
            }

            if (soal != null)
            {
                soal.DOScale(origSoalScale, 1.2f).SetEase(Ease.OutBack).SetDelay(0.2f);
                soal.DORotate(origSoalRot.eulerAngles, 1.2f, RotateMode.FastBeyond360).SetEase(Ease.OutBack).SetDelay(0.2f);
            }

            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 1.0f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.4f);
            }
        }
        else if (gameNum == 4)
        {
            introDuration = 1.4f;

            if (papanTulis != null)
            {
                papanTulis.DOAnchorPosY(origPapanTulisPos.y, 1.2f)
                    .SetEase(Ease.OutBounce);
            }

            if (soal != null)
            {
                soal.DOScale(origSoalScale, 1.0f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.4f);
            }

            if (soalText != null)
            {
                CanvasGroup cg = soalText.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(1f, 0.8f).SetDelay(0.6f);
            }
        }
        else if (gameNum == 5)
        {
            introDuration = 1.2f;

            if (papanTulis != null)
            {
                papanTulis.DORotate(origPapanTulisRot.eulerAngles, 0.9f).SetEase(Ease.OutQuad);
                CanvasGroup cg = papanTulis.GetComponent<CanvasGroup>();
                if (cg == null) cg = papanTulis.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(1f, 0.9f);
            }

            if (soal != null)
            {
                soal.DORotate(origSoalRot.eulerAngles, 0.9f).SetEase(Ease.OutQuad).SetDelay(0.3f);
                soal.DOScale(origSoalScale, 0.9f).SetEase(Ease.OutQuad).SetDelay(0.3f);
            }

            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 1.0f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.5f);
            }
        }
        else if (gameNum == 6)
        {
            introDuration = 1.4f;

            if (papanTulis != null)
            {
                papanTulis.DOScale(origPapanTulisScale, 1.2f).SetEase(Ease.OutQuint);
                papanTulis.DOShakeRotation(0.6f, 3f, 10).SetDelay(0.8f);
            }

            if (soal != null)
            {
                CanvasGroup cg = soal.GetComponent<CanvasGroup>();
                if (cg == null) cg = soal.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(1f, 0.8f).SetDelay(0.3f);
            }

            if (soalText != null)
            {
                CanvasGroup cg = soalText.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(1f, 0.8f).SetDelay(0.4f);
                soalText.DOShakeRotation(0.5f, 5f, 8).SetDelay(0.8f);
            }
        }
        else if (gameNum == 7)
        {
            introDuration = 1.2f;

            if (papanTulis != null)
            {
                papanTulis.DOAnchorPosY(origPapanTulisPos.y, 0.8f).SetEase(Ease.OutQuad);
            }

            if (soal != null)
            {
                soal.DOAnchorPosY(origSoalPos.y, 0.8f).SetEase(Ease.OutQuad).SetDelay(0.2f);
            }

            if (soalText != null)
            {
                soalText.DOAnchorPosY(origSoalTextPos.y, 0.8f).SetEase(Ease.OutQuad).SetDelay(0.4f);
            }
        }
        else if (gameNum == 8)
        {
            introDuration = 1.2f;

            if (papanTulis != null)
            {
                Sequence seq = DOTween.Sequence();
                seq.Append(papanTulis.DOScale(new Vector3(origPapanTulisScale.x, origPapanTulisScale.y * 0.05f, origPapanTulisScale.z), 0.5f).SetEase(Ease.OutCubic));
                seq.Append(papanTulis.DOScale(origPapanTulisScale, 0.5f).SetEase(Ease.OutCubic));
            }

            if (soal != null)
            {
                soal.DOScale(origSoalScale, 1.0f).SetEase(Ease.OutElastic).SetDelay(0.5f);
            }

            if (soalText != null)
            {
                CanvasGroup cg = soalText.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.DOFade(1f, 0.5f).SetDelay(0.7f);
            }
        }
        else if (gameNum == 9)
        {
            introDuration = 1.0f;

            if (papanTulis != null)
            {
                papanTulis.DOScale(origPapanTulisScale, 0.8f).SetEase(Ease.OutSine);
                papanTulis.DORotate(origPapanTulisRot.eulerAngles, 0.8f).SetEase(Ease.OutSine);
            }

            if (soal != null)
            {
                soal.DOScale(origSoalScale, 0.8f).SetEase(Ease.OutSine).SetDelay(0.2f);
                soal.DORotate(origSoalRot.eulerAngles, 0.8f).SetEase(Ease.OutSine).SetDelay(0.2f);
            }

            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 1.0f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.4f);
            }
        }
        else if (gameNum == 10)
        {
            introDuration = 1.4f;

            if (papanTulis != null)
            {
                papanTulis.DOAnchorPos(origPapanTulisPos, 1.4f).SetEase(Ease.OutElastic);
            }

            if (soal != null)
            {
                soal.DOAnchorPos(origSoalPos, 1.4f).SetEase(Ease.OutElastic);
            }

            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 1.0f).SetEase(Ease.OutElastic).SetDelay(0.3f);
            }
        }
        // Fallback for any other scene (e.g. IPA scenes Game1 - Game10)
        else
        {
            if (papanTulis != null)
            {
                papanTulis.DOScale(origPapanTulisScale, 0.5f).SetEase(Ease.OutBack);
                introDuration = Mathf.Max(introDuration, 0.5f);
            }
            
            if (soal != null)
            {
                soal.DOScale(origSoalScale, 0.5f).SetEase(Ease.OutBack).SetDelay(0.15f);
                introDuration = Mathf.Max(introDuration, 0.65f); // 0.15s delay + 0.5s duration
            }
            
            if (soalText != null)
            {
                soalText.DOScale(origSoalTextScale, 0.5f).SetEase(Ease.OutBack).SetDelay(0.3f);
                introDuration = Mathf.Max(introDuration, 0.8f); // 0.3s delay + 0.5s duration
            }

            if (introDuration == 0f)
            {
                introDuration = 0.5f; // default delay if nothing is animated
            }
        }

        // Run buttons intro after introDuration has elapsed
        DOVirtual.DelayedCall(introDuration, () => playButtonsIntro());
    }

    private void SetInitialState()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        int gameNum = GetGameNumber(sceneName);

        // Configure initial states based on scene specific animations
        if (gameNum == 1)
        {
            if (papanTulis != null) papanTulis.localScale = Vector3.zero;
            if (soal != null) soal.anchoredPosition = new Vector2(-1200f, origSoalPos.y);
            if (soalText != null) soalText.localScale = Vector3.zero;
        }
        else if (gameNum == 2)
        {
            if (papanTulis != null) papanTulis.anchoredPosition = new Vector2(1200f, origPapanTulisPos.y);
            if (soal != null) soal.anchoredPosition = new Vector2(-1200f, origSoalPos.y);
            if (soalText != null) soalText.anchoredPosition = new Vector2(origSoalTextPos.x, 600f);
        }
        else if (gameNum == 3)
        {
            if (papanTulis != null)
            {
                papanTulis.localScale = Vector3.zero;
                papanTulis.localRotation = Quaternion.Euler(0f, 0f, -180f);
            }
            if (soal != null)
            {
                soal.localScale = Vector3.zero;
                soal.localRotation = Quaternion.Euler(0f, 0f, 180f);
            }
            if (soalText != null) soalText.localScale = Vector3.zero;
        }
        else if (gameNum == 4)
        {
            if (papanTulis != null) papanTulis.anchoredPosition = new Vector2(origPapanTulisPos.x, 800f);
            if (soal != null) soal.localScale = Vector3.zero;
            if (soalText != null)
            {
                CanvasGroup cg = soalText.gameObject.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
        }
        else if (gameNum == 5)
        {
            if (papanTulis != null)
            {
                papanTulis.localRotation = Quaternion.Euler(0f, 90f, 0f);
                CanvasGroup cg = papanTulis.gameObject.GetComponent<CanvasGroup>();
                if (cg == null) cg = papanTulis.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
            if (soal != null)
            {
                soal.localRotation = Quaternion.Euler(90f, 0f, 0f);
                soal.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            }
            if (soalText != null) soalText.localScale = Vector3.zero;
        }
        else if (gameNum == 6)
        {
            if (papanTulis != null) papanTulis.localScale = new Vector3(origPapanTulisScale.x * 0.6f, origPapanTulisScale.y * 0.6f, origPapanTulisScale.z);
            if (soal != null)
            {
                CanvasGroup cg = soal.gameObject.GetComponent<CanvasGroup>();
                if (cg == null) cg = soal.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
            if (soalText != null)
            {
                CanvasGroup cg = soalText.gameObject.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
        }
        else if (gameNum == 7)
        {
            if (papanTulis != null) papanTulis.anchoredPosition = new Vector2(origPapanTulisPos.x, -800f);
            if (soal != null) soal.anchoredPosition = new Vector2(origSoalPos.x, -800f);
            if (soalText != null) soalText.anchoredPosition = new Vector2(origSoalTextPos.x, -800f);
        }
        else if (gameNum == 8)
        {
            if (papanTulis != null) papanTulis.localScale = new Vector3(origPapanTulisScale.x * 0.1f, 0.0f, origPapanTulisScale.z);
            if (soal != null) soal.localScale = Vector3.zero;
            if (soalText != null)
            {
                CanvasGroup cg = soalText.GetComponent<CanvasGroup>();
                if (cg == null) cg = soalText.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
            }
        }
        else if (gameNum == 9)
        {
            if (papanTulis != null)
            {
                papanTulis.localScale = new Vector3(origPapanTulisScale.x * 0.2f, origPapanTulisScale.y * 0.2f, origPapanTulisScale.z);
                papanTulis.localRotation = Quaternion.Euler(0f, 0f, 15f);
            }
            if (soal != null)
            {
                soal.localScale = new Vector3(origSoalScale.x * 0.2f, origSoalScale.y * 0.2f, origSoalScale.z);
                soal.localRotation = Quaternion.Euler(0f, 0f, -15f);
            }
            if (soalText != null) soalText.localScale = Vector3.zero;
        }
        else if (gameNum == 10)
        {
            if (papanTulis != null) papanTulis.anchoredPosition = new Vector2(-1000f, -600f);
            if (soal != null) soal.anchoredPosition = new Vector2(1000f, 600f);
            if (soalText != null) soalText.localScale = Vector3.zero;
        }
        else
        {
            // Default fallback initial states
            if (papanTulis != null) papanTulis.localScale = Vector3.zero;
            if (soal != null) soal.localScale = Vector3.zero;
            if (soalText != null) soalText.localScale = Vector3.zero;
        }

        // Hide utility buttons initially
        SetButtonInitialState(soundButton);
        SetButtonInitialState(restartButton);
        SetButtonInitialState(balikHome);
        SetButtonInitialState(soundToggle);
        SetButtonInitialState(panelInfoSoal);
    }

    private void SetButtonInitialState(RectTransform btn)
    {
        if (btn != null)
        {
            btn.localScale = Vector3.zero;
        }
    }

    private void AnimateButton(RectTransform btn, ref float delay)
    {
        if (btn != null)
        {
            btn.DOScale(Vector3.one, 0.5f)
                .SetEase(Ease.OutBack)
                .SetDelay(delay)
                .SetUpdate(true); // ignore time scale in case of pause
            delay += 0.1f;
        }
    }

    private int GetGameNumber(string sceneName)
    {
        for (int i = 10; i >= 1; i--)
        {
            if (sceneName.Contains("Game" + i))
            {
                return i;
            }
        }
        return -1;
    }
}
