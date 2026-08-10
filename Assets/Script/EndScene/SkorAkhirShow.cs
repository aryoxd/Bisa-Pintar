using UnityEngine;
using TMPro;
using DG.Tweening; // Tambahkan DOTween
using UnityEngine.UI; // Tambahkan untuk Image

public class EndSceneUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;      // Text untuk skor akhir
    [SerializeField] private TMP_Text correctText;    // Text untuk jumlah benar/total soal

    [Header("Pengaturan Background (Pilih salah satu metode)")]
    [Header("Metode 1: Ganti Sprite pada satu Image")]
    [SerializeField] private Image backgroundImage;      // Komponen Image background
    [SerializeField] private Sprite ipaBackgroundSprite; // Sprite background untuk IPA
    [SerializeField] private Sprite ipsBackgroundSprite; // Sprite background untuk IPS

    [Header("Metode 2: Aktifkan/Matikan GameObject Background")]
    [SerializeField] private GameObject ipaBackgroundObject; // GameObject background IPA
    [SerializeField] private GameObject ipsBackgroundObject; // GameObject background IPS

    void Start()
    {
        // 1. Tentukan kategori kuis (IPA/IPS) dari SceneOrderManager atau PlayerPrefs
        SceneOrderManager.QuizCategory category = SceneOrderManager.QuizCategory.IPA;
        if (SceneOrderManager.Instance != null)
        {
            category = SceneOrderManager.Instance.selectedCategory;
        }
        else if (PlayerPrefs.HasKey("SelectedCategory"))
        {
            string savedCategory = PlayerPrefs.GetString("SelectedCategory");
            System.Enum.TryParse(savedCategory, out category);
        }

        // 2. Terapkan background sesuai kategori
        // Metode 1: Ganti Sprite
        if (backgroundImage != null)
        {
            if (category == SceneOrderManager.QuizCategory.IPA)
            {
                if (ipaBackgroundSprite != null) backgroundImage.sprite = ipaBackgroundSprite;
            }
            else
            {
                if (ipsBackgroundSprite != null) backgroundImage.sprite = ipsBackgroundSprite;
            }
        }

        // Metode 2: Toggle GameObject
        if (ipaBackgroundObject != null)
        {
            ipaBackgroundObject.SetActive(category == SceneOrderManager.QuizCategory.IPA);
        }
        if (ipsBackgroundObject != null)
        {
            ipsBackgroundObject.SetActive(category == SceneOrderManager.QuizCategory.IPS);
        }

        if (scoreText == null || correctText == null)
        {
            TMP_Text[] texts = GetComponentsInChildren<TMP_Text>();
            if (texts.Length > 0) scoreText = texts[0];
            if (texts.Length > 1) correctText = texts[1];
        }

        if (scoreText != null)
        {
            int finalScore = ScoreManager.Instance.GetSkorAkhir();
            scoreText.text = $"Nilai anda adalah {finalScore} dari total 100 poin";

            // Atur skala awal ke 0
            scoreText.transform.localScale = Vector3.zero;

            // Mainkan animasi bouncy scale-up (seperti tombol MainMenu) dengan delay
            scoreText.transform.DOScale(Vector3.one, 0.75f)
                .SetEase(Ease.OutBack)
                .SetDelay(0.2f)
                .SetUpdate(true); // Abaikan Time.timeScale
        }
        else
        {
            Debug.LogWarning("TMP_Text untuk skor tidak ditemukan!");
        }

        if (correctText != null)
        {
            int benar = ScoreManager.Instance.totalCorrect;
            int total = ScoreManager.Instance.totalQuestions;
            correctText.text = $"Anda menjawab benar sebanyak {benar} dari {total} pertanyaan";

            // Atur skala awal ke 0
            correctText.transform.localScale = Vector3.zero;

            // Mainkan animasi bouncy scale-up ter-stagger setelah skor muncul
            correctText.transform.DOScale(Vector3.one, 0.75f)
                .SetEase(Ease.OutBack)
                .SetDelay(0.5f)
                .SetUpdate(true); // Abaikan Time.timeScale
        }
        else
        {
            Debug.LogWarning("TMP_Text untuk benar/total tidak ditemukan!");
        }
    }

    public void BackToMenu()
    {
        ScoreManager.Instance.ResetSkor();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        SceneOrderManager.Instance?.RestartGame();
    }
}
