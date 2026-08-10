# 🎓 Bisa Pintar - Game Kuis & Edukasi Interaktif (IPA & IPS)

[![Unity Version](https://img.shields.io/badge/Unity-6000.5.4f1-blue.svg?logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/C%23-10.0-green.svg?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-PC%20%7C%20Android-orange.svg)](#)

**Bisa Pintar** adalah aplikasi game edukasi dan kuis interaktif berbasis Unity yang dirancang untuk mendukung proses pembelajaran anak-anak dan siswa. Berfokus pada dua mata pelajaran utama, **Ilmu Pengetahuan Alam (IPA)** dan **Ilmu Pengetahuan Sosial (IPS)**, game ini menggabungkan materi video pembelajaran dengan tantangan kuis interaktif berbasis *Drag & Drop*.

---

## 📸 Screenshots

| Menu Utama & Kategori | Pemutar Video Pembelajaran |
| :---: | :---: |
| ![Menu Utama](Assets/Screenshots/screenshot-20260625-103437.png) | ![Video Player](Assets/Screenshots/screenshot-20260625-142237.png) |

| Kuis Drag & Drop (IPA) | Kuis Interaktif (IPS) |
| :---: | :---: |
| ![Game IPA](Assets/Screenshots/screenshot-20260625-103439.png) | ![Game IPS](Assets/Screenshots/screenshot-20260625-142242.png) |

---

## ✨ Fitur Utama

- 📚 **Dua Kategori Pembelajaran Utama**:
  - **IPA (Ilmu Pengetahuan Alam)**: Terdiri dari 10 modul kuis dan materi video sains.
  - **IPS (Ilmu Pengetahuan Sosial)**: Terdiri dari 10 modul kuis dan materi pemahaman sosial & sejarah.
- 🎬 **Video Pembelajaran Interaktif**:
  - Pemutar video terintegrasi dengan kontrol lengkap (Play/Pause, Slider Timeline/Seekbar, Volume Control, dan Time Display).
- 🧩 **Mekanika Kuis Drag & Drop**:
  - Tantangan interaktif menyeret objek ke zona yang tepat (*DropZone*) untuk melatih daya ingat dan logika.
- ❤️ **Sistem Nyawa & Kesempatan (Life System)**:
  - Indikator sisa nyawa berbentuk animasi kapur/papan tulis (*Chalkboard Heart*) yang responsif.
- 🔀 **Acak Soal Otomatis (Scene Randomizer)**:
  - Urutan level/scene diacak secara dinamis setiap kali permainan dimulai kembali agar pembelajaran tidak monoton.
- 🏆 **Rekap Skor & Evaluasi**:
  - Penghitungan skor otomatis di akhir permainan berdasarkan persentase jawaban benar.
- 🎨 **UI / UX Modern & Animasi Halus**:
  - Tampilan visual bertema papan tulis interaktif dengan animasi UI yang intuitif menggunakan **DOTween**.
- 🎵 **Pengaturan Audio (BGM & SFX)**:
  - Pengontrol volume background music dan sound effect tombol.

---

## 🛠️ Teknologi & Library

- **Engine**: Unity 6 (`6000.5.4f1`)
- **Bahasa Pemrograman**: C#
- **UI Framework**: Unity UI (uGUI) & TextMeshPro (TMP)
- **Animasi UI**: [DOTween (DG.Tweening)](http://dotween.demigiant.com/)
- **Media Player**: Unity Video Player & AudioSource
- **Input Handling**: Unity New Input System

---

## 📂 Struktur Proyek

```text
Bisa-Pintar/
├── Assets/
│   ├── Animator/              # Pengatur animasi controller
│   ├── Font/                  # Font kustom untuk UI TextMeshPro
│   ├── Prefabs/               # Prefab UI, tombol, dan zona drop
│   ├── Resources/             # Asset dinamis yang di-load runtime
│   ├── Scenes/                # Kumpulan scene Unity (MainMenu, Game1-10, IPS_Game1-10, EndScene)
│   ├── Screenshots/           # Pratinjau gambar tampilan game
│   ├── Script/                # Kode sumber C#
│   │   ├── EndScene/          # Logika layar akhir & skor
│   │   ├── Game1/             # Logika gameplay drag & drop, nyawa, & urutan level
│   │   ├── IPSSceneAnimator.cs# Controller animasi UI bidang studi IPS
│   │   ├── MulaiGame.cs       # Controller menu utama & pemutar video
│   │   ├── SkorManager.cs     # Manager akumulasi skor pemain
│   │   └── ...
│   └── Sound/                 # File audio efek dan musik latar
├── Packages/                  # Dependensi paket Unity
└── ProjectSettings/           # Konfigurasi proyek Unity
```

---

## 🚀 Cara Menjalankan Proyek

### Prasyarat
- [Unity Hub](https://unity.com/download)
- Unity Editor versi **6000.5.4f1** (atau versi Unity 6 yang kompatibel)

### Langkah Pemasangan
1. **Clone repositori ini**:
   ```bash
   git clone https://github.com/aryoxd/Bisa-Pintar.git
   ```
2. **Buka proyek di Unity**:
   - Jalankan **Unity Hub**.
   - Klik **Add** / **Open** dan pilih folder `Bisa-Pintar`.
   - Pastikan menggunakan Unity versi `6000.5.4f1`.
3. **Jalankan Permainan**:
   - Buka folder `Assets/Scenes/`.
   - Buka scene `MainMenu.unity`.
   - Tekan tombol **Play** ▶️ di Editor Unity.

---

## 📜 Lisensi

Proyek ini dilisensikan di bawah [MIT License](LICENSE) - Copyright (c) 2026 **Muhammad Aryo Daffani H**.

---

⭐ *Jika proyek ini bermanfaat, jangan ragu untuk memberikan Star di GitHub!*
