using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class UIDraggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 originalPosition;
    private Transform originalParent;
    private Vector2 originalAnchorMin;
    private Vector2 originalAnchorMax;
    private Vector2 originalPivot;

    [SerializeField] private DropZone assignedDropZone;
    [SerializeField] private List<DropZone> alternativeDropZones;

    private DropZone currentDropZone;
    private bool isSnapped = false;

    private Vector2 originalSize;

    private AudioSource audioSource;

    public AudioClip snapSound;
    public AudioClip failSound;

    private bool hasCountedCorrect = false; // untuk memastikan jawaban benar hanya dihitung 1x

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
        originalAnchorMin = rectTransform.anchorMin;
        originalAnchorMax = rectTransform.anchorMax;
        originalPivot = rectTransform.pivot;
        originalSize = rectTransform.sizeDelta;

        audioSource = GetComponent<AudioSource>();

        if (assignedDropZone == null)
            Debug.LogWarning($"DropZone belum di-assign di {gameObject.name}");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (hasCountedCorrect)
        {
            Debug.Log("Jawaban sudah benar, tidak bisa memindahkan object.");
            eventData.pointerDrag = null;
            return;
        }

        if (isSnapped && !LifeManager.Instance.CanUseLife())
        {
            Debug.Log("Nyawa habis, tidak bisa memindahkan object yang sudah ditempatkan.");
            eventData.pointerDrag = null;
            return;
        }

        rectTransform.sizeDelta = originalSize;
        var col = GetComponent<BoxCollider2D>();
        if (col != null) col.size = originalSize;

        if (isSnapped && currentDropZone != null)
        {
            currentDropZone.RemoveSnappedItem(this);
            currentDropZone.SetOccupied(false);

            if (hasCountedCorrect && ScoreManager.Instance != null)
            {
                ScoreManager.Instance.KurangiBenar();
                hasCountedCorrect = false;
            }

            currentDropZone = null;
            isSnapped = false;

            LifeManager.Instance.UseLife();
        }

        transform.SetParent(canvas.transform);
    }


    public void OnDrag(PointerEventData eventData)
    {
        if (hasCountedCorrect) return;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (hasCountedCorrect) return;
        bool droppedOnDropZone = false;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            DropZone dz = result.gameObject.GetComponent<DropZone>();
            if (dz != null && !dz.IsOccupied())
            {
                droppedOnDropZone = true;

                transform.SetParent(dz.transform);
                if (dz.capacity == 1)
                {
                    rectTransform.localPosition = Vector2.zero;
                }
                else
                {
                    Vector2 targetSize = new Vector2(100f, 100f);
                    rectTransform.sizeDelta = targetSize;
                    var col = GetComponent<BoxCollider2D>();
                    if (col != null) col.size = targetSize;
                }

                dz.AddSnappedItem(this);
                dz.SetOccupied(true);
                currentDropZone = dz;
                isSnapped = true;

                if (dz == assignedDropZone || (alternativeDropZones != null && alternativeDropZones.Contains(dz)))
                {
                    if (!hasCountedCorrect && ScoreManager.Instance != null)
                    {
                        ScoreManager.Instance.TambahBenar();
                        hasCountedCorrect = true;
                    }

                    if (snapSound != null)
                    {
                        float savedSfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
                        audioSource.PlayOneShot(snapSound, savedSfxVol);
                    }
                }
                else
                {
                    if (failSound != null)
                    {
                        float savedSfxVol = PlayerPrefs.GetFloat("SFXVolume", 0.5f);
                        audioSource.PlayOneShot(failSound, savedSfxVol);
                    }
                }

                break;
            }
        }

        if (!droppedOnDropZone)
        {
            transform.SetParent(originalParent);
            rectTransform.anchorMin = originalAnchorMin;
            rectTransform.anchorMax = originalAnchorMax;
            rectTransform.pivot = originalPivot;
            rectTransform.sizeDelta = originalSize;
            var col = GetComponent<BoxCollider2D>();
            if (col != null) col.size = originalSize;
            rectTransform.anchoredPosition = originalPosition;
        }
    }

    public void ResetPosition()
    {
        transform.SetParent(originalParent);
        rectTransform.anchorMin = originalAnchorMin;
        rectTransform.anchorMax = originalAnchorMax;
        rectTransform.pivot = originalPivot;
        rectTransform.sizeDelta = originalSize;
        var col = GetComponent<BoxCollider2D>();
        if (col != null) col.size = originalSize;
        rectTransform.anchoredPosition = originalPosition;

        if (currentDropZone != null)
        {
            currentDropZone.RemoveSnappedItem(this);
            currentDropZone.SetOccupied(false);
            currentDropZone = null;
        }

        isSnapped = false;

        // Kalau reset & sudah dihitung benar, kurangi skor
        if (hasCountedCorrect && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.KurangiBenar();
            hasCountedCorrect = false;
        }
    }
}
