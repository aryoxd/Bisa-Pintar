using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestionNumberUI : MonoBehaviour
{
    [Header("UI Text Components (Pilih salah satu)")]
    [SerializeField] private TMP_Text tmpText; // Untuk TextMeshPro
    [SerializeField] private Text legacyText;  // Untuk Legacy UI Text

    void Start()
    {
        // Cari otomatis jika belum di-assign di Inspector
        if (tmpText == null && legacyText == null)
        {
            tmpText = GetComponent<TMP_Text>();
            if (tmpText == null)
            {
                legacyText = GetComponent<Text>();
            }
        }

        UpdateQuestionNumberText();
    }

    public void UpdateQuestionNumberText()
    {
        int currentQuestion = 1;
        int totalQuestions = 10;

        if (SceneOrderManager.Instance != null)
        {
            currentQuestion = SceneOrderManager.Instance.GetCurrentQuestionNumber();
            totalQuestions = SceneOrderManager.Instance.GetTotalQuestionsCount();
        }
        else
        {
            // Fallback jika dimainkan langsung dari scene game tertentu di Unity Editor
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (sceneName.StartsWith("Game"))
            {
                string numStr = sceneName.Replace("Game", "");
                if (int.TryParse(numStr, out int parsedNum))
                {
                    currentQuestion = parsedNum;
                }
            }
            else if (sceneName.StartsWith("IPS_Game"))
            {
                string numStr = sceneName.Replace("IPS_Game", "");
                if (int.TryParse(numStr, out int parsedNum))
                {
                    currentQuestion = parsedNum;
                }
            }
        }

        string displayText = $"Soal No {currentQuestion}";

        if (tmpText != null)
        {
            tmpText.text = displayText;
        }
        else if (legacyText != null)
        {
            legacyText.text = displayText;
        }
        else
        {
            Debug.LogWarning("QuestionNumberUI: Tidak ada komponen TMP_Text atau Text yang ditemukan untuk menampilkan info soal!");
        }
    }
}
