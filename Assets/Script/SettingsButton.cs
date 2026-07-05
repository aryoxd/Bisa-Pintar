using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    public void OnButtonClicked()
    {
        // Find Canvas
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            canvas = Object.FindFirstObjectByType<Canvas>();
        }

        if (canvas != null)
        {
            // Check if SettingsPanel already exists under Canvas
            Transform settingsPanelTransform = canvas.transform.Find("SettingsPanel");
            GameObject settingsPanelObj = null;

            if (settingsPanelTransform != null)
            {
                settingsPanelObj = settingsPanelTransform.gameObject;
            }
            else
            {
                // Load and instantiate prefab
                GameObject prefab = Resources.Load<GameObject>("SettingsPanel");
                if (prefab != null)
                {
                    settingsPanelObj = Instantiate(prefab, canvas.transform, false);
                    settingsPanelObj.name = "SettingsPanel"; // remove "(Clone)"
                }
                else
                {
                    Debug.LogError("SettingsPanel prefab not found in Resources folder.");
                }
            }

            if (settingsPanelObj != null)
            {
                settingsPanelObj.SetActive(true);
                settingsPanelObj.transform.SetAsLastSibling();
            }
        }
    }
}
