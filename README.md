# PLANTOPIA - APLIKASI SIMULASI PERTUMBUHAN POHON

Proyek simulasi edukasi 3D interaktif untuk mata kuliah Komputer Grafika yang dibuat menggunakan Unity 6 dan Universal Render Pipeline (URP) dengan gaya visual 3D pixelated retro. Di dalam aplikasi ini, pengguna menemani karakter bernama Tibby untuk mengenal siklus hidup pohon cemara dari awal hingga akhir, mulai dari menanam benih, merawat pohon hingga tumbuh dewasa, menebang, mengangkut hasil kayu dengan truk dinas kehutanan, sampai menanam kembali lahan untuk reboisasi.

## Anggota Tim

| No | Nama | NIM |
| --- | --- | --- |
| 1 | Edgar Jason Husin | 245150201111047 |
| 2 | Muhammad Alif Hisyam | 245150207111100 |
| 3 | Dave Carnegie Ongsah | 245150200111070 |
| 4 | Chelsea Kimiko Chan | 245150201111023 |

## Fitur Utama

* **Tampilan 3D Pixelated Retro:** Resolusi render diturunkan melalui pengaturan URP RenderScale (`0.55x`) serta dipadukan dengan tekstur prosedural tanpa blur (*point filtering*) agar tampilan terlihat seperti game 3D klasik.
* **Lingkungan dan Pohon Prosedural:** Pemandangan terdiri dari pegunungan bersalju, perbukitan, awan, padang rumput dengan bunga kecil, serta model pohon cemara 5 tingkat yang bentuk dan ukurannya berubah di tiap fase pertumbuhan.
* **Karakter Tibby dan Efek Fisika:** Karakter 3D Tibby dilengkapi animasi menanam, menyiram, menebang dengan kapak, dan selebrasi, disertai efek partikel serta animasi pohon tumbang yang jatuh memantul di tanah menjadi gelondongan kayu.
* **Siklus Siang dan Malam Dinamis:** Cahaya matahari berputar secara otomatis dengan transisi warna langit pada fase Morning, Afternoon, Sunset, dan Night, bintang berkelip di malam hari, serta tombol kontrol untuk beralih antara mode otomatis dan manual.
* **Dialog Edukasi Interaktif:** Kotak dialog berbahasa Inggris yang sederhana dan mudah dipahami dengan efek teks mengetik huruf per huruf (*typewriter*), dilengkapi tombol `Skip >>` dan `Close [X]`.
* **Truk Dinas Kehutanan dan Reboisasi:** Animasi truk 3D masuk ke layar, berhenti di dekat kayu, memuat gelondongan kayu ke bak belakang dengan asap knalpot, lalu melaju pergi sebelum membuka aksi tanam ulang.
* **Antarmuka Lengkap:** Bilah atas berlatar gelap agar teks judul dan progres tetap terbaca jelas, indikator tahap pertumbuhan, jendela `Credits`, serta tombol `Exit`.

## Teknologi yang Digunakan

* Unity 6 (`6000.6.9f1`)
* Universal Render Pipeline (URP)
* Bahasa pemrograman C#
* TextMeshPro (TMP) dengan Tipografi Retro (Header: *Press Start 2P*, Caption & Body Text: *Geist Pixel*)

## Cara Menjalankan Proyek

### Kebutuhan Sistem
* Unity Hub
* Unity Editor versi `6000.6.9f1`

### Langkah Menjalankan
1. Clone repository ini ke komputer Anda.
2. Buka folder proyek `Computer-Graphics` melalui Unity Hub.
3. Di dalam Unity Editor, buka scene `Assets/Scenes/SampleScene.unity`.
4. Pada menu bar bagian atas Unity Editor, pilih `Kompgraf` -> `Build Stage 6 Scene (Story & Final Polish)` untuk menyusun seluruh objek 3D, pencahayaan, dan antarmuka secara otomatis.
5. Setelah jendela konfirmasi muncul dan ditutup, tekan tombol `Play` pada Unity Editor.

## Cara Menggunakan Simulasi

1. Baca dialog sapaan awal dari Tibby di bagian atas layar.
2. Klik tombol `Plant` untuk menanam benih cemara ke dalam tanah.
3. Klik tombol `Water` sebanyak 3 kali sampai pohon cemara tumbuh besar dan dewasa.
4. Klik tombol `Chop` agar Tibby menebang pohon tersebut hingga jatuh menjadi gelondongan kayu.
5. Klik tombol `Transport Wood` untuk memanggil truk dinas kehutanan dan mengangkut kayu ke bak truk.
6. Setelah truk pergi, klik tombol `Plant Again` untuk menanam benih baru sebagai langkah reboisasi.
7. Gunakan tombol waktu di kanan atas layar (`Morning`, `Afternoon`, `Sunset`, `Night`) untuk mengatur waktu secara otomatis atau manual, tombol `Credits` untuk melihat daftar anggota tim, dan tombol `Exit` untuk keluar dari simulasi.

## Struktur Skrip Utama (`Assets/Scripts/`)

| Nama File | Fungsi Utama |
| --- | --- |
| `ByanCharacterController.cs` | Mengatur animasi karakter saat diam, menanam, menyiram, menebang, dan merayakan panen. |
| `DayNightCycleManager.cs` | Mengatur rotasi matahari, warna langit, bintang malam hari, serta perpindahan mode waktu otomatis dan manual. |
| `DialogueManager.cs` | Mengelola tampilan kotak dialog, efek ketik huruf per huruf, serta fungsi tombol `Skip >>` dan `Close [X]`. |
| `PixelationCamera.cs` | Mengatur skala resolusi render URP untuk menghasilkan tampilan visual 3D pixelated. |
| `PixelTextureGenerator.cs` | Membuat tekstur pixel secara prosedural untuk rumput, tanah, kulit kayu, dan daun cemara. |
| `ProceduralMeshHelper.cs` | Membantu pembentukan mesh 3D sederhana secara prosedural untuk elemen pohon dan lingkungan. |
| `TreeSimulationManager.cs` | Mengatur alur utama simulasi dari menanam, menyiram, menebang, memanggil truk, hingga reboisasi dan dialog karakter. |
| `TruckController.cs` | Mengendalikan pergerakan truk dinas, putaran roda, animasi pengangkatan kayu ke bak truk, dan efek asap knalpot. |
| `UIManager.cs` | Mengatur tombol aksi, teks progres tahap pertumbuhan, indikator waktu, jendela `Credits`, dan tombol keluar. |
| `Editor/SceneSetupWizard.cs` | Alat bantu di Unity Editor untuk membangun seluruh scene, pencahayaan, objek 3D, dan UI secara otomatis. |

## Tahapan Pengembangan (Branch Git)

* `feature/stage-1-environment-pine`: Penataan kamera 3D pixelated, lingkungan pegunungan, dan model pohon cemara bertingkat.
* `feature/stage-2-byan-character`: Pembuatan karakter 3D Tibby beserta animasi dasar dan fisika pohon tumbang.
* `feature/stage-3-day-night-cycle`: Penambahan siklus siang dan malam dinamis, bintang malam, dan indikator waktu pada UI.
* `feature/stage-4-dialogue-system`: Pembuatan sistem kotak dialog bergaya retro dan naskah edukasi botani.
* `feature/stage-5-government-truck`: Penambahan model truk dinas kehutanan 3D dan animasi pengangkutan kayu untuk reboisasi.
* `feature/stage-6-story-integration`: Penambahan dialog pembuka, pengisian data tim pada jendela Credits, penyesuaian seluruh teks ke bahasa Inggris, dan perbaikan tampilan bilah atas.
