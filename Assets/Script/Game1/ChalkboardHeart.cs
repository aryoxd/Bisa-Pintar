using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class ChalkboardHeart : MonoBehaviour
{
    private Image heartImage;
    private Vector3 originalScale;
    private Color originalColor;
    
    private Sequence activeSequence;
    private List<GameObject> activeDustParticles = new List<GameObject>();

    private void Awake()
    {
        heartImage = GetComponent<Image>();
        originalScale = transform.localScale;
        originalColor = heartImage.color;
    }

    private void OnDestroy()
    {
        transform.DOKill();
        KillActiveSequence();
        ClearDustParticles();
    }

    private void KillActiveSequence()
    {
        if (activeSequence != null)
        {
            activeSequence.Kill();
            activeSequence = null;
        }
    }

    private void ClearDustParticles()
    {
        foreach (var p in activeDustParticles)
        {
            if (p != null) Destroy(p);
        }
        activeDustParticles.Clear();
    }

    public void SetState(bool active)
    {
        // Instantly show or hide without animation
        transform.DOKill();
        KillActiveSequence();

        transform.localScale = active ? originalScale : Vector3.zero;
        Color c = originalColor;
        c.a = active ? originalColor.a : 0f;
        heartImage.color = c;
    }

    public void Draw(float delay)
    {
        transform.DOKill();
        KillActiveSequence();

        // Start from hidden state
        transform.localScale = Vector3.zero;
        Color c = originalColor;
        c.a = 0f;
        heartImage.color = c;

        // Sequence for delayed draw
        activeSequence = DOTween.Sequence();
        activeSequence.AppendInterval(delay);
        activeSequence.AppendCallback(() =>
        {
            if (this == null) return;

            // Bouncy scale up
            transform.DOScale(originalScale, 0.5f).SetEase(Ease.OutBack);
            
            // Fade in
            heartImage.DOFade(originalColor.a, 0.5f);

            // Sketchy wiggle
            transform.DOShakeRotation(0.5f, 15f, 15);

            // Spawn a few particles to simulate chalk drawing dust
            Vector2 centerPos = ((RectTransform)transform).anchoredPosition;
            for (int i = 0; i < 4; i++)
            {
                float spawnDelay = i * 0.1f;
                DOVirtual.DelayedCall(spawnDelay, () =>
                {
                    if (this == null) return;
                    SpawnDustParticle(centerPos + new Vector2(Random.Range(-10f, 10f), Random.Range(-10f, 10f)), true);
                });
            }
        });
    }

    public void Erase(System.Action onComplete)
    {
        transform.DOKill();
        KillActiveSequence();

        Vector2 centerPos = ((RectTransform)transform).anchoredPosition;

        // Shake the heart (to look like it's being rubbed)
        transform.DOShakePosition(0.4f, 6f, 20, 90f, false, false);
        
        // Scale down and fade out
        transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack);
        heartImage.DOFade(0f, 0.4f);

        // Spawn a burst of chalk dust particles (disintegration effect)
        for (int i = 0; i < 10; i++)
        {
            SpawnDustParticle(centerPos + new Vector2(Random.Range(-15f, 15f), Random.Range(-15f, 15f)), false);
        }

        // Complete callback
        activeSequence = DOTween.Sequence();
        activeSequence.AppendInterval(0.4f);
        activeSequence.AppendCallback(() =>
        {
            onComplete?.Invoke();
        });
    }

    private void SpawnDustParticle(Vector2 position, bool isDrawing)
    {
        if (this == null || transform.parent == null) return;

        GameObject dust = new GameObject("ChalkDust");
        dust.transform.SetParent(transform.parent, false);
        activeDustParticles.Add(dust);

        RectTransform dustRect = dust.AddComponent<RectTransform>();
        dustRect.sizeDelta = new Vector2(Random.Range(3f, 6f), Random.Range(3f, 6f));
        dustRect.anchoredPosition = position;

        Image dustImg = dust.AddComponent<Image>();
        dustImg.color = new Color(0.95f, 0.95f, 0.95f, Random.Range(0.6f, 0.9f));

        float duration = Random.Range(0.4f, 0.7f);

        // Drawing particles float upwards slightly; erasing particles fall downwards
        float yOffset = isDrawing ? Random.Range(10f, 30f) : -Random.Range(20f, 40f);
        
        dustRect.DOAnchorPosY(position.y + yOffset, duration).SetEase(Ease.OutQuad);
        dustRect.DOAnchorPosX(position.x + Random.Range(-15f, 15f), duration).SetEase(Ease.OutQuad);
        dustImg.DOFade(0f, duration);
        dustRect.DOScale(0f, duration).OnComplete(() =>
        {
            if (activeDustParticles != null)
                activeDustParticles.Remove(dust);
            Destroy(dust);
        });
    }
}
