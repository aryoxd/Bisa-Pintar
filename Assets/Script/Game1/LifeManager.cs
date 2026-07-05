using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using DG.Tweening; // Tambahkan DOTween

public class LifeManager : MonoBehaviour
{
    public static LifeManager Instance;

    [Header("List ikon hati")]
    public List<GameObject> heartIcons;

    private int livesRemaining;

    // Referensi kontainer untuk animasi masuk
    private RectTransform heartContainerRect;
    private Vector2 originalContainerPos;
    private bool hasContainerPos = false;

    [Header("Pengaturan Animasi Masuk")]
    [Tooltip("Durasi geser masuk dalam detik (bisa diperlambat di sini)")]
    public float entranceDuration = 1.5f;
    [Tooltip("Jarak geser masuk dari posisi asli di bawah")]
    public float entranceOffset = 302.96f;
    [Tooltip("Tipe kurva easing untuk gerakan masuk")]
    public Ease entranceEase = Ease.InOutQuad;

    void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Matikan Animator bawaan pada LifeManager agar tidak konflik atau memunculkan warning log
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.enabled = false;
        }

        // Pasang komponen animasi papan tulis secara dinamis ke setiap ikon hati
        foreach (var icon in heartIcons)
        {
            if (icon != null && icon.GetComponent<ChalkboardHeart>() == null)
            {
                icon.AddComponent<ChalkboardHeart>();
            }
        }

        // Simpan referensi kontainer hati (parent dari ikon-ikon hati)
        if (heartIcons.Count > 0 && heartIcons[0] != null)
        {
            heartContainerRect = heartIcons[0].transform.parent.GetComponent<RectTransform>();
            if (heartContainerRect != null)
            {
                originalContainerPos = heartContainerRect.anchoredPosition;
                hasContainerPos = true;
            }
        }

        // Set jumlah nyawa awal sesuai jumlah hati
        livesRemaining = heartIcons.Count;

        // Inisialisasi tampilan UI secara instan
        InitializeHearts();

        // Dengarkan perubahan scene
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Cek apakah scene saat ini adalah Game1–Game10 atau IPS_Game1-IPS_Game10
        if (scene.name.StartsWith("Game") || scene.name.StartsWith("IPS_Game"))
        {
            // Aktifkan Canvas hati dan jalankan animasi masuk
            if (heartContainerRect != null)
            {
                heartContainerRect.gameObject.SetActive(true);
                PlayContainerEntranceAnimation();
            }
        }
        else
        {
            // Sembunyikan Canvas hati di MainMenu, EndScene, dll
            if (heartContainerRect != null)
                heartContainerRect.gameObject.SetActive(false);
        }

        // Saat masuk EndScene atau MainMenu, reset nyawa untuk game berikutnya secara instan
        if (scene.name == "EndScene" || scene.name == "MainMenu")
        {
            livesRemaining = heartIcons.Count;
            InitializeHearts();
        }
        else
        {
            // Tampilkan jumlah hati tersisa secara instan saat pindah scene game
            InitializeHearts();
        }
    }

    private void PlayContainerEntranceAnimation()
    {
        if (heartContainerRect == null || !hasContainerPos) return;

        // Hentikan animasi sebelumnya jika ada
        heartContainerRect.DOKill();

        // Ambil atau tambahkan CanvasGroup untuk efek fade-in
        CanvasGroup cg = heartContainerRect.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = heartContainerRect.gameObject.AddComponent<CanvasGroup>();
        }
        cg.DOKill();

        // Set posisi awal di bawah (menggunakan parameter offset) dan transparan
        heartContainerRect.anchoredPosition = originalContainerPos - new Vector2(0f, entranceOffset);
        cg.alpha = 0f;

        // Jalankan tween masuk: bergeser ke atas + memudar masuk menggunakan parameter durasi dan ease
        heartContainerRect.DOAnchorPos(originalContainerPos, entranceDuration).SetEase(entranceEase).SetUpdate(true);
        cg.DOFade(1f, entranceDuration).SetEase(entranceEase).SetUpdate(true);
    }

    public void UseLife()
    {
        if (livesRemaining <= 0) return;

        livesRemaining--;
        
        // Mainkan animasi penghapusan hati (erase)
        if (livesRemaining >= 0 && livesRemaining < heartIcons.Count)
        {
            var heartAnim = heartIcons[livesRemaining].GetComponent<ChalkboardHeart>();
            if (heartAnim != null)
            {
                heartAnim.Erase(null);
            }
        }

        if (livesRemaining == 0)
        {
            Debug.Log("Game Over! Nyawa habis.");
            // Pindahkan ke EndScene setelah delay kecil agar animasi selesai
            Invoke(nameof(GoToEndScene), 1.0f);
        }
    }

    private void GoToEndScene()
    {
        SceneManager.LoadScene("EndScene");
    }

    public bool CanUseLife()
    {
        return livesRemaining > 0;
    }

    public void ResetLives()
    {
        livesRemaining = heartIcons.Count;
        
        // Mainkan animasi menggambar hati secara berurutan (staggered draw)
        for (int i = 0; i < heartIcons.Count; i++)
        {
            var heartAnim = heartIcons[i].GetComponent<ChalkboardHeart>();
            if (heartAnim != null)
            {
                heartAnim.Draw(i * 0.15f);
            }
        }
    }

    public int GetRemainingLives()
    {
        return livesRemaining;
    }

    private void InitializeHearts()
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {
            var heartAnim = heartIcons[i].GetComponent<ChalkboardHeart>();
            if (heartAnim != null)
            {
                heartAnim.SetState(i < livesRemaining);
            }
        }
    }
}
