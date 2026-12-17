# 2D Adventure — Panduan Setup Unity

Game edukasi 2D platformer untuk **Android & PC** (C#).
Proyek ini sudah disiapkan dengan Unity **6000.0.51f1** dan **scene lengkap sudah digenerate**.

Cara pakai tercepat:
1. Buka `Assets/Scenes/gameplay.unity` (index 0) atau `Assets/Scenes/menu.unity` (index 1).
2. Tekan **Play**. Kontrol keyboard: **←/A**, **→/D**, **Space/↑**; kontrol sentuh: tombol `<`, `>`, `^`.
3. Jika ingin regenerate seluruh scene/UI/animasi/audio: menu **2D Adventure > Build Full Game (Scene + UI + Audio)**.

> Catatan versi: `player.cs` memakai `Rigidbody2D.linearVelocity` (API Unity 6). Jika membuka proyek di Unity 2020–2022, ganti `linearVelocity` menjadi `velocity` pada baris 72, 73, 104, 117, 125, 132, dan 133.

---

## 0. Persiapan Proyek

1. Buka folder proyek ini di Unity Hub dengan editor **6000.0.51f1**.
2. Tunggu proses import selesai (progress bar di pojok kanan bawah).
3. Buka **Edit > Project Settings > Player > Resolution and Presentation**, centang **Run In Background** (opsional).
4. Input Manager tidak perlu diubah — script memakai `Input.GetKey`/`GetKeyDown` langsung.

Semua langkah manual di bawah (bagian 1–4) **sudah dilakukan otomatis** oleh `AdventureSceneBuilder.cs` di scene yang sudah ada. Bagian tersebut tetap berguna jika ingin memodifikasi atau membuat scene ulang secara manual.

### Daftar aset yang sudah disalin

| Folder | Isi |
|---|---|
| `Assets/Sprites/Character/` | Sprite karakter `Idle`, `Walk`, `Run`, `Jump`, `Dead` (@cutegirlfiles) |
| `Assets/Sprites/Background/` | `BG.png` (@freetileset) |
| `Assets/Sprites/Object/` | Pohon, batu, jamur, crate, dll (@freetileset) |
| `Assets/Sprites/UI/` | Tempat tombol UI & panel (boleh diisi sprite sendiri) |
| `Assets/Sprites/PosSoal/` | Tempat sprite penanda pos soal |
| `Assets/Sprites/Finish/` | Tempat sprite finish/flag |
| `Assets/Tiles/` | 18 tile lantai @freetileset |
| `Assets/Animations/` | `popup.anim`, dan hasil builder animator |
| `Assets/Sounds/` | Referensi SFX (lihat bagian 8) |

### Tag yang harus dibuat

**Edit > Project Settings > Tags and Layers > Tags**, tambahkan tag baru: `pos`.
Tag `Finish`, `Untagged`, dan `MainCamera` sudah disediakan Unity.

---

## 1. Setup Tilemap, Bahaya, Pos Soal, dan Finish

### 1.1 Scene baru

1. **File > New Scene** (2D Template), simpan sebagai `Assets/Scenes/gameplay.unity`.
2. Hapus Camera default jika ingin kamera mengikuti player, atau biarkan lalu dijadikan child Player (lihat bagian 2.4).
3. Tambahkan **GameObject > 2D Object > Tilemap > Rectangular** — Unity akan membuat `Grid` + `Tilemap`.

### 1.2 Tile lantai

1. Buka jendela **Window > 2D Tilemap Editor > Tile Palette**.
2. Buat palette baru di `Assets/Tiles/` (mis. `Palette.prefab`).
3. Drag sprite-sprite dari `Assets/Tiles/` ke palette tersebut.
4. Cat lantai di scene dengan tools **Paint** pada Tilemap.
5. Pada objek `Tilemap`, tambahkan **Tilemap Collider 2D**. Jika ingin lantai menyatu tanpa tabrakan antar tile, tambahkan juga **Composite Collider 2D** + **Rigidbody 2D (Body Type: Static)** lalu centang **Used By Composite** pada Tilemap Collider 2D.

### 1.3 Bahaya `water`

1. Buat GameObject bernama **persis** `water` (huruf kecil, tanpa spasi).
2. Tambahkan **SpriteRenderer** (boleh pakai tile air / warna biru) dan **BoxCollider2D**.
3. Centang **Is Trigger** pada BoxCollider2D.
4. Letakkan di bawah lantai / jurang.
5. **Nama objek harus `water`** karena `player.cs` mengecek `obj.name == "water"`.

### 1.4 Lima Pos Soal

1. Buat satu GameObject induk bernama `Pos Soal`.
2. Di dalamnya buat 5 child dengan urutan hierarchy sebagai berikut (urutan = `GetSiblingIndex()`):

   | Sibling index | Nama child | Tag |
   |---|---|---|
   | 0 | `pos (1)` | `pos` |
   | 1 | `pos (2)` | `pos` |
   | 2 | `pos (3)` | `pos` |
   | 3 | `pos (4)` | `pos` |
   | 4 | `pos (5)` | `pos` |

3. Setiap child: **SpriteRenderer** (opsional, dari `Assets/Sprites/PosSoal/`) + **BoxCollider2D** dengan **Is Trigger = true**, dan **Tag = `pos`**.
4. Tempatkan kelima pos tersebut berurutan dari kiri ke kanan di sepanjang level.
5. Urutan ini **harus sama** dengan urutan panel `soal (1)`..`soal (5)` di Canvas (bagian 4.3).

### 1.5 Finish

1. Buat GameObject bernama `Finish` (huruf pertama kapital).
2. Tambahkan **SpriteRenderer** (bisa pakai sprite di `Assets/Sprites/Finish/`) dan **BoxCollider2D** dengan **Is Trigger = true**.
3. Set **Tag = `Finish`**.
4. Letakkan di ujung level.

---

## 2. Setup Player

### 2.1 Objek utama

1. Buat GameObject bernama `Player`, posisikan di atas lantai.
2. Tambahkan komponen:
   - **SpriteRenderer** → sprite `Idle (1)` dari `Assets/Sprites/Character/`.
   - **Rigidbody2D** → `Body Type: Dynamic`, **Freeze Rotation: Z ✓**, Gravity Scale `1` (atau `2` untuk lompat lebih terasa).
   - **CapsuleCollider2D** (atau BoxCollider2D) → **Is Trigger = false**, sesuaikan dengan badan karakter.
   - **Animator** → akan diisi di bagian 3.3.
   - Script **`player`** (`Assets/Scripts/player.cs`).
3. Di script `player`, isi:
   - `Speed` = `5`
   - `Jump Scale` = `8`
   - `Soal` → GameObject **induk** dari 5 panel soal di Canvas (objek yang memegang script `soalmanager`).
   - `Game Over Panel` → panel `Game Over`.
   - `Finish Panel` → panel `Congratulation`.

> `player.cs` juga memaksa `FreezeRotation` lewat kode di `Awake()`, jadi lompatan tidak membuat karakter berputar.

### 2.2 GroundDetector

1. Buat child `GroundDetector` di bawah `Player`, posisikan sedikit di bawah kaki (mis. `y = -0.45`).
2. Tambahkan **BoxCollider2D**, ukuran kecil (mis. `0.6 x 0.1`), centang **Is Trigger = true**.
3. Tambahkan script **`grounddetector`**, lalu isi field **Target** dengan objek `Player` (jika dikosongkan, script akan mencari otomatis).

### 2.3 WallDetector

1. Buat child `WallDetector` di bawah `Player`, posisikan di sisi kanan badan (mis. `x = 0.35, y = 0`).
2. Tambahkan **BoxCollider2D** kecil (mis. `0.1 x 0.6`), **Is Trigger = true**.
3. Tambahkan script **`walldetector`**, isi **Target** = `Player`.

> Detektor hanya menghitung collider **solid** (`isTrigger == false`), sehingga trigger `pos`, `Finish`, dan `water` tidak salah terdeteksi sebagai lantai/dinding.
> Jika ingin deteksi di kedua sisi, tambahkan child `WallDetector Kiri` dengan script `walldetector` yang sama.

### 2.4 Kamera mengikuti Player

1. Jadikan **Main Camera** sebagai child dari `Player` (drag di Hierarchy).
2. **Nama harus `Main Camera`** (default Unity sudah demikian).
3. Set posisi relatif kamera mis. `x = 0, y = 0, z = -10`.
4. Saat player jatuh ke `water`, `player.cs` akan melepaskan parent kamera (`transform.Find("Main Camera").parent = null;`) sehingga kamera tidak ikut jatuh.

---

## 3. Animasi Karakter

### 3.1 Cara otomatis (direkomendasikan)

Buka menu **2D Adventure > Build Animator & Clips**.

Builder akan:
- Mengubah import setting sprite karakter menjadi **Sprite / Pixels Per Unit 32 / Filter Point**.
- Membuat `idle.anim`, `run.anim`, `jump.anim` dari `Idle (*)`, `Run (*)`, `Jump (*)` di `Assets/Sprites/Character/`.
- Menimpa `popup.anim` dengan clip scale `0 → 1` selama `0.2 detik`, **tanpa loop**.
- Membuat `player.controller` dengan parameter **`state` (Int)** dan 3 state: `Idle (0)`, `Run (1)`, `Jump (2)`.
- Menempelkan controller tersebut ke Animator milik `Player` (jika `Player` ada di scene yang sedang dibuka).

### 3.2 Cara manual (jika tidak memakai builder)

1. Di jendela **Animation**, buat clip `idle`, `run`, `jump` dan masukkan frame sprite yang sesuai. Centang **Loop Time** untuk `idle` & `run`, matikan untuk `jump`.
2. Buat **Animator Controller** di `Assets/Animations/player.controller`.
3. Tambahkan parameter **Int** bernama **`state`**.
4. Buat 3 state `Idle`, `Run`, `Jump` dengan motion clip masing-masing.
5. Tambahkan transisi **Any State → Idle** (`state Equals 0`), **Any State → Run** (`state Equals 1`), **Any State → Jump** (`state Equals 2`), **Has Exit Time = false**, `Duration = 0.05`.
6. Tempel controller ke komponen **Animator** pada `Player`.

Nilai `state` diatur langsung oleh `player.cs`:
`0 = idle`, `1 = run`, `2 = jump/fall`.

### 3.3 Pop-up panel soal

`Assets/Animations/popup.anim` sudah disediakan (scale `0 → 1`, `Wrap Mode = Once`).
Untuk memakainya:
1. Pilih panel `soal (1)`..`soal (5)` satu per satu, tambahkan **Animator**.
2. Buat/menetapkan controller dengan satu state default yang memakai `popup.anim` (**Loop Time = false**).
3. Biarkan panel dalam kondisi **nonaktif** di awal game. Saat `player.cs` mengaktifkannya lewat `SetActive(true)`, animasi pop-up akan langsung diputar.

---

## 4. Setup Canvas (UI)

### 4.1 Hierarchy Canvas yang disarankan

```
Canvas
├── HUD
│   ├── Skor        (TextMeshProUGUI)
│   └── Soal        (TextMeshProUGUI)
├── Tombol Touch
│   ├── btn kiri    (Button + EventTrigger)
│   ├── btn kanan   (Button + EventTrigger)
│   ├── btn jump    (Button + EventTrigger)
│   └── btn pause   (Button)
├── Soal            (soalmanager)   <- induk ke-5 panel
│   ├── soal (1)
│   ├── soal (2)
│   ├── soal (3)
│   ├── soal (4)
│   └── soal (5)
├── Game Over       (Panel)
└── Congratulation  (Panel)
```

1. Buat **Canvas** (`Render Mode: Screen Space - Overlay`) dan pastikan ada **EventSystem** (Unity akan menambahkannya otomatis saat membuat Button).
2. Jika TextMeshPro belum terpasang, buka **Window > TextMeshPro > Import TMP Essential Resources**.

### 4.2 HUD & tombol sentuh

1. Buat `Skor` dan `Soal` sebagai **Text - TextMeshPro**, lalu drag keduanya ke field `skor_T` dan `terjawab_T` pada script `soalmanager`.
2. Buat 3 Button: `btn kiri`, `btn kanan`, `btn jump`.
3. Tambahkan **EventTrigger** pada masing-masing tombol dan atur sebagai berikut:

| Tombol | Event | Panggil | Fungsi |
|---|---|---|---|
| `btn kiri` | Pointer Down | `player.runleft` | jalan kiri |
| `btn kiri` | Pointer Up | `player.stop` | berhenti |
| `btn kanan` | Pointer Down | `player.runright` | jalan kanan |
| `btn kanan` | Pointer Up | `player.stop` | berhenti |
| `btn jump` | Pointer Down | `player.jump` | lompat |

> Klik **+** pada EventTrigger, pilih event, lalu drag objek `Player` ke kolom objek dan pilih method di dropdown `player`.

4. Tombol `btn pause`: pada **OnClick()**, pilih objek yang memegang script `navigation`, lalu method **`TogglePause`** (atau `Pause`/`Resume` terpisah).
5. Semua kontrol keyboard juga aktif: **← / A** = kiri, **→ / D** = kanan, **Space / ↑** = lompat.

### 4.3 Lima panel soal

1. Buat GameObject `Soal`, tempel script **`soalmanager`**.
2. Di dalamnya buat 5 panel dengan **urutan hierarchy persis**: `soal (1)`, `soal (2)`, `soal (3)`, `soal (4)`, `soal (5)`.
3. **Nonaktifkan kelima panel** (`SetActive(false)`) di awal — hanya akan muncul saat player menyentuh pos.
4. Di setiap panel, buat dua Button dan **beri nama persis `A` dan `B`** (huruf besar). `soalmanager.jawab()` membandingkan `tombol.name` dengan `kuncijawaban[nomor()]`.
5. Pada masing-masing tombol, **OnClick()** → objek `Soal` → method **`jawab(GameObject)`**, lalu drag tombol itu sendiri ke kolom argumen GameObject.
6. Isi teks soal & pilihan ganda dengan TextMeshPro (boleh dari sprite/teks sendiri).
7. Pada script `soalmanager`, isi:
   - `Skor T` = HUD `Skor`, `Terjawab T` = HUD `Soal`
   - `Warna Tombol Benar` / `Warna Tombol Salah` = warna hijau / merah
   - `Kunci Jawaban`: ukuran array `5`, isi berurutan: `A`, `B`, `A`, `A`, `B`.

### 4.4 Panel Game Over & Congratulation

1. `Game Over`: panel berisi teks "GAME OVER" dan tombol **Main Lagi** (`navigation.MainLagi`) serta **Menu** (`navigation.Menu`).
2. `Congratulation`: panel berisi:
   - `NILAI KAMU` → TextMeshPro bernama mis. `Nilai` (field `nilai_T`)
   - predikat → TextMeshPro bernama mis. `Predikat` (field `predikat_T`)
   - tombol **Main Lagi** dan **Menu**.
3. Keduanya **nonaktif** di awal.
4. Buat satu GameObject bernama `Navigation`, tempel script **`navigation`**, lalu isi:
   - `Pause Panel` → panel pause (jika ada)
   - `Game Over Panel` → panel `Game Over`
   - `Finish Panel` → panel `Congratulation`
   - `Nilai T` / `Predikat T` → teks di panel `Congratulation`
   - `Manager` → objek `Soal` (script `soalmanager`)

### 4.5 Predikat nilai

`navigation.cs` memakai pemetaan ini:

| Nilai | Predikat |
|---|---|
| 100 | SEMPURNA |
| 80 – 99 | SANGAT BAIK |
| 60 – 79 | CUKUP BAIK |
| 40 – 59 | CUKUP |
| < 40 | BELAJAR LAGI |

Dengan 5 soal × 20 poin, nilai yang mungkin: `0, 20, 40, 60, 80, 100`.
Jika dosen/guru menginginkan **tepat `80 = CUKUP BAIK`** dan `60 = CUKUP`, tukar dua baris `if` pada method `navigation.Predikat(int nilai)`.

---

## 5. Alur Kerja Singkat Script

1. Player menyentuh pos ke-*n* → panel `soal (n+1)` aktif → pos dinonaktifkan agar tidak terpicu ulang.
2. Selama panel soal aktif, `soalaktif()` mengembalikan `n` (bukan `-1`) → semua gerak terkunci.
3. Tombol `A`/`B` dipilih → `soalmanager.jawab(...)` mematikan semua Button bersaudara, mewarnai tombol, menambah skor `+20` jika benar, `soalterjawab++`.
4. Setelah `1.5 detik`, `tutupsoal()` menonaktifkan panel → `soalaktif()` kembali `-1` → player bisa jalan lagi.
5. Player jatuh ke `water` → kamera dilepas dari parent, kontrol mati, panel **Game Over** muncul.
6. Player mencapai `Finish` → panel **Congratulation** muncul dengan nilai dari `GetSkor()` dan predikatnya.

---

## 6. Audio (SFX)

Lima file placeholder `.wav` sudah dibuat di `Assets/Sounds/` dan **sudah terhubung otomatis** ke `player` (`jumpSfx`, `gameOverSfx`, `winSfx`) dan `soalmanager` (`benarSfx`, `salahSfx`). Ganti file-file ini dengan audio asli bila diinginkan (nama file tetap sama).

| Nama file disarankan | Dipakai untuk |
|---|---|
| `jump.wav` | Efek lompat |
| `benar.wav` | Jawaban benar |
| `salah.wav` | Jawaban salah |
| `gameover.wav` | Jatuh ke air |
| `menang.wav` | Mencapai Finish |

Cara cepat: tambahkan **Audio Source** pada `Player` / `Soal` / `Navigation`, lalu panggil dari method terkait, atau pakai **AudioSource.PlayClipAtPoint(clip, transform.position)**.

---

## 7. Build Settings & Export

### Android (APK)

1. **File > Build Settings**, pilih platform **Android**, klik **Switch Platform**. Tunggu proses import selesai.
2. Klik **Add Open Scenes** (atau drag `Assets/Scenes/gameplay.unity` dan `Assets/Scenes/menu.unity`).
   - `gameplay.unity` harus berada di **index 0** (Scene pertama saat game dibuka).
   - `menu.unity` opsional; jika tidak dibuat, tombol **Menu** akan memuat ulang scene `gameplay`.
3. **Edit > Project Settings > Player**:
   - **Company Name** & **Product Name**: `2D Adventure`
   - **Package Name**: `com.<nama>.adventure2d` (harus unik)
   - **Minimum API Level**: `Android 6.0 (API 23)` atau sesuai kebutuhan
   - **Default Orientation**: `Landscape Left` (disarankan untuk platformer)
   - **Other Settings > Scripting Backend**: `IL2CPP` (wajib untuk Android 64-bit / Google Play)
   - **Target Architectures**: centang **ARM64** (dan **ARMv7** jika perangkat lama perlu didukung)
4. Klik **Build** atau **Build and Run**, lalu simpan sebagai `2D Adventure.apk`.

### PC (Windows)

1. Di **Build Settings**, pilih **PC, Mac & Linux Standalone**.
2. **Target Platform** = `Windows`, **Architecture** = `x86_64`.
3. Klik **Build**, lalu simpan folder build dan jalankan file `.exe`.

---

## 8. Checklist Sebelum Build

- [ ] Tag `pos` sudah dibuat dan 5 Pos Soal memakainya.
- [ ] Nama objek bahaya persis `water`, Tag Finish persis `Finish`.
- [ ] Sibling index Pos Soal `0..4` cocok dengan urutan `soal (1)..soal (5)`.
- [ ] Tombol jawaban bernama persis `A` dan `B`.
- [ ] Semua panel soal, Game Over, dan Congratulation **nonaktif** saat scene dibuka.
- [ ] `Main Camera` menjadi child `Player` dengan nama persis `Main Camera`.
- [ ] EventTrigger tombol touch sudah di-mapping ke `runleft`, `runright`, `stop`, `jump`.
- [ ] `player.controller` memiliki parameter **Int `state`**.
- [ ] `gameplay.unity` ada di Build Settings index `0`.

Selamat bermain dan belajar!
