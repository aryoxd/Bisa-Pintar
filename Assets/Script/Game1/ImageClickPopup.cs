using UnityEngine;

public class ImageClickPopup : MonoBehaviour
{
    public GameObject popupPanel;

    public void ShowPopup()
    {
        popupPanel.SetActive(true);
        popupPanel.transform.SetAsLastSibling();
    }

    public void HidePopup()
    {
        popupPanel.SetActive(false);
    }
}
