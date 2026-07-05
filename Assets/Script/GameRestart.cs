using UnityEngine;

public class GameRestart : MonoBehaviour
{
    public void RestartGame()
    {
        if (SceneOrderManager.Instance == null)
        {
            Debug.LogWarning("SceneOrderManager.Instance tidak ditemukan. Pastikan objek SceneOrderManager ada di scene awal.");
            return;
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetSkor();

        if (LifeManager.Instance != null)
            LifeManager.Instance.ResetLives();

        SceneOrderManager.Instance.RestartGame();
    }
}
