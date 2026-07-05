using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneOrderManager : MonoBehaviour
{
    public enum QuizCategory
    {
        IPA,
        IPS
    }

    public static SceneOrderManager Instance;

    [Header("Pilihan Kategori")]
    public QuizCategory selectedCategory = QuizCategory.IPA;

    [Header("Daftar Scene IPA")]
    public List<string> ipaScenes = new List<string> {
        "Game1", "Game2", "Game3", "Game4", "Game5",
        "Game6", "Game7", "Game8", "Game9", "Game10"
    };

    [Header("Daftar Scene IPS (Ubah di Inspector setelah membuat Scene IPS)")]
    public List<string> ipsScenes = new List<string> {
        "IPS_Game1", "IPS_Game2", "IPS_Game3", "IPS_Game4", "IPS_Game5",
        "IPS_Game6", "IPS_Game7", "IPS_Game8", "IPS_Game9", "IPS_Game10"
    };

    private List<string> sceneOrder = new List<string>();
    private int currentIndex = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSceneOrder();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void InitializeSceneOrder()
    {
        List<string> sourceList = (selectedCategory == QuizCategory.IPA) ? ipaScenes : ipsScenes;
        sceneOrder = new List<string>(sourceList);

        Shuffle(sceneOrder);
        currentIndex = 0;
    }

    private void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            string temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public string GetNextSceneName()
    {
        if (currentIndex < sceneOrder.Count)
            return sceneOrder[currentIndex++];
        else
            return null;
    }

    public void ResetAndShuffle()
    {
        InitializeSceneOrder();
    }

    public void RestartGame()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetSkor();

        if (LifeManager.Instance != null)
            LifeManager.Instance.ResetLives();

        ResetAndShuffle();
        string firstScene = GetNextSceneName();
        if (!string.IsNullOrEmpty(firstScene))
        {
            SceneManager.LoadScene(firstScene);
        }
    }

    // Dipanggil untuk memulai dengan kategori default (IPA)
    public void StartGameSequence()
    {
        StartGameSequence(QuizCategory.IPA);
    }

    // Dipanggil dari menu pemilihan kategori
    public void StartGameSequence(QuizCategory category)
    {
        selectedCategory = category;
        PlayerPrefs.SetString("SelectedCategory", category.ToString());
        PlayerPrefs.Save();
        
        if (LifeManager.Instance != null)
            LifeManager.Instance.ResetLives();

        ResetAndShuffle();
        string firstScene = GetNextSceneName();
        if (!string.IsNullOrEmpty(firstScene))
        {
            SceneManager.LoadScene(firstScene);
        }
        else
        {
            Debug.LogError($"Tidak ada scene yang ditemukan untuk kategori {category}!");
        }
    }

    public int GetCurrentQuestionNumber()
    {
        return currentIndex;
    }

    public int GetTotalQuestionsCount()
    {
        return sceneOrder.Count;
    }
}


