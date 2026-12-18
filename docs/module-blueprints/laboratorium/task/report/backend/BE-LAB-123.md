# Laporan Perubahan Backend — `BE-LAB-123`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-123` |
| Judul | `LabFourEyesExceptionPolicy` diangkat tanpa perubahan perilaku |
| Slice | `S6-1` koreksi ganti nilai sesudah rilis — gelombang `MVP-21a` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ba.2 |
| Trace | `FR-26.12`; `CAP-P43-04`; `LAB-DEC-346` (empat mata dipakai ulang oleh persetujuan koreksi) |
| Contract version | `LAB-API-v1` `r55` 50.7 baris *`ResolveFourEyesExceptionAsync` diangkat — tanpa perubahan perilaku* — **`approved` 2026-12-16** (manifest rev 161) |
| Dependency | `BE-LAB-122` — ✅ Selesai 2026-12-17 (hanya urutan; task ini tidak memakai tabel baru) |
| Klasifikasi | `STANDARD` — skor 4: berkas diperiksa ±12 (1), berkas diubah 2 (0), logika sedang (1), kontrak API tidak berubah (0), tanpa migration (0), menyentuh jalur keamanan empat mata (1), workflow validasi/rilis (1), satu repository (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab dan laporan ini. Wewenang: *"lanjut kerjakan BE-LAB-123"* (pemilik modul, 2026-12-17). Tanpa migration, tanpa eksekusi database, tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + working tree (termasuk `BE-LAB-122`) |
| Tanggal | 2026-12-17 |
| Status | ✅ **Selesai** 2026-12-17 — build lulus; karakterisasi 44 baris **identik** sebelum dan sesudah pemindahan; harness 60/60; regresi `S4e` 19/19, `S5` 24 + 32 + 18; kontrol negatif tertangkap |

---

## 1. Masalah yang diselesaikan

Aturan **empat mata** mewajibkan dua orang berbeda pada hasil laboratorium. Contohnya, dokter yang memvalidasi hasil
Kalium tidak boleh merilisnya sendiri. Kalau terpaksa (misalnya hanya satu dokter jaga malam itu), dokter wajib memilih
**alasan pengecualian** yang aktif dari daftar master, dan menulis catatan bila alasannya mewajibkan.

Aturan penilaian alasan itu selama ini tersimpan sebagai metode `private` di dalam `LabResultValidationService`, sehingga
hanya validasi dan rilis yang bisa memakainya. Slice `S6-1` membutuhkan aturan yang **sama persis** untuk persetujuan
koreksi ganti nilai (`BE-LAB-127`): penyetuju yang juga pengaju koreksi tunduk pada alasan pengecualian yang sama
(`LAB-DEC-346`).

Task ini **memindahkan** aturan itu ke kelas sendiri, `LabFourEyesExceptionPolicy`, tanpa mengubah satu pun perilaku:
urutan penilaian, bunyi pesan, jenis galat (`422`), dan data yang tersimpan tetap sama. Pengguna tidak melihat perbedaan
apa pun.

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** |
| Branch | `yoga` — tanpa switch |
| Keberlakuan | `NEW CODE` untuk `LabFourEyesExceptionPolicy.cs`; `TOUCHED LEGACY` untuk `LabResultValidationService.cs` (dua pemanggilan diganti, satu metode privat dihapus) |
| QBE yang berlaku | `QBE-NAM-001`/`002` (nama kelas berprefix `Lab`, berkas = kelas), `QBE-MOD-001` (penempatan `Areas/HealthServices/LaboratoryManagement/Services`), `QBE-CODE-004` (tanpa logika ganda — satu sumber aturan) |
| Sumber tata kelola | `AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, `rules/backend/` suite Skill — terbaca |

## 3. Aturan yang dipindahkan

Urutan penilaian (tidak berubah):

1. **Pelaku tidak merangkap** → tidak boleh membawa alasan maupun catatan. Pesan: *"Alasan pengecualian hanya diisi bila
   Anda merangkap peran pada hasil ini."* Alasannya: penanda pengecualian tercetak dan dibaca dokter pemesan.
2. **Pelaku merangkap tanpa alasan** → ditolak dengan pesan milik pemanggil:
   - validasi: *"Anda yang mengisi hasil ini. Validasi oleh orang yang sama memerlukan alasan pengecualian."*
   - rilis: *"Anda yang memvalidasi hasil ini. Rilis oleh orang yang sama memerlukan alasan pengecualian."*
3. **Alasan tidak ada, terhapus, atau nonaktif** → *"Alasan pengecualian tidak ditemukan atau sudah nonaktif."*
4. **Alasan `RequiresNote` tanpa catatan** → *"Alasan ini mewajibkan catatan."*
5. **Catatan lebih dari 500 karakter** sesudah dipangkas → *"Catatan paling panjang 500 karakter."*

Catatan dipangkas lebih dulu; catatan berisi spasi saja dianggap kosong. Pemeriksaan *pengisi hasil tidak tercatat*
(`VAL-130`) tetap milik validasi dan tetap dijalankan **sebelum** kebijakan ini.

**Di luar cakupan.** Pengesahan Patologi Anatomi (`LabPathologyReportSignOffService`) tidak memakai alasan pengecualian:
orang yang sama selalu ditolak (`INV-84`). Roadmap menulis *"bila memakai jalur yang sama"*, dan source menunjukkan
tidak, sehingga layanan itu tidak disentuh.

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`roadmap/backend-roadmap.md` 6ba.2; `contracts/api-contract.md` 50.7; `testing/acceptance-test-matrix.md` `T-S6-22`;
`LabResultValidationService.cs`; `LabPathologyReportSignOffService.cs`; `LabFourEyesExceptionReason.cs`;
`LabResultSignOffRequest` (`LabExaminationResultDtos.cs`); `LabPatientDeliveryGate.cs` (pola kelas statis);
`LabExaminationService.cs` (jenis galat); laporan `BE-LAB-73`, `BE-LAB-78`; harness `S4e`, `S118`..`S120`.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabFourEyesExceptionPolicy.cs` (baru, 103 baris) | Kelas statis `LabFourEyesExceptionPolicy.ResolveAsync(dbContext, merangkap, reasonId, note, pesanTanpaAlasan, ct)`; konstanta `MaxNoteLength = 500`. Isinya salinan kata per kata dari metode lama, dengan masukan berupa nilai mentah, bukan DTO permintaan |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultValidationService.cs` | `ValidateAsync` dan `ReleaseAsync` memanggil kebijakan dengan `request?.ExceptionReasonId` dan `request?.ExceptionNote`; metode privat `ResolveFourEyesExceptionAsync` dihapus (+8 / −60 baris) |

### 4.3 Keputusan rancangan

**Kelas statis yang menerima `ApplicationDbContext`**, mengikuti pola `LabPatientDeliveryGate` dan
`LabSafetyProposalRules`, bukan service DI. Alasannya:

- **Konstruktor `LabResultValidationService` tidak berubah.** Jika kebijakan disuntikkan lewat DI, konstruktornya
  bertambah satu parameter dan seluruh harness lama yang membangun service ini gagal terkompilasi. Padahal 6ba.2
  mewajibkan harness lama tetap lulus *"apa adanya"*.
- **Tanpa pendaftaran DI baru.** `BE-LAB-127` cukup memanggil `LabFourEyesExceptionPolicy.ResolveAsync` dengan
  `DbContext`-nya sendiri.

**Masukan berupa nilai, bukan `LabResultSignOffRequest`**, karena permintaan persetujuan koreksi (`r55` 50.3) punya
DTO sendiri.

**Jenis galat tetap `LabExaminationValidationException`.** Controller validasi dan rilis sudah memetakannya ke `422`.
Pemakai berikutnya (`BE-LAB-127`) menentukan pemetaannya sendiri di controller koreksi.

### 4.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `NONE` — endpoint, DTO, kode status, dan pesan sama |
| Database | `NONE` — tanpa migration; kueri alasan identik (`AsNoTracking`, saring `!IsDelete && IsActive`) |
| Keamanan/Auth | Aturan empat mata tidak berubah; kini satu sumber, sehingga koreksi tidak bisa menyimpang dari validasi/rilis |

## 5. Dokumentasi endpoint

`NOT APPLICABLE` — tidak ada endpoint yang dibuat atau diubah.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Karakterisasi pada kode **lama** (sebelum pemindahan; harness dibangun terhadap DLL yang ada, tanpa build ulang proyek utama) | **44/44 lulus** | `PASS` — baseline | 6.1 |
| `dotnet build` sesudah pemindahan (`-p:RunAnalyzers=False`) | 0 error; nol warning baru pada kedua berkas | `PASS` | Log harness |
| Harness `S123` sesudah pemindahan — 44 karakterisasi + 16 uji kebijakan langsung | **60/60 lulus**; daftar 44 nama karakterisasi **identik** dengan baseline (`diff` kosong) | `PASS` | 6.1, 6.2 |
| Regresi `S5` yang memakai `LabResultValidationService` | `S118` **24/24**, `S119` **32/32**, `S120` **18/18** — sama dengan baseline 2026-12-14 | `PASS` | 6.3 |
| Regresi `S4e` | **19/19** | `PASS` | 6.3 — dengan catatan perbaikan kompilasi |
| Kontrol negatif — kebijakan menerima alasan nonaktif | **7 gagal / 53 lulus** — tepat seluruh baris alasan nonaktif | `PASS` | 6.4 |
| Source dipulihkan + build + uji ulang | **60/60 lulus**, `EXIT 0` | `PASS` | 6.4 |

Uji manual HTTP: `NOT APPLICABLE` — perilaku endpoint tidak berubah. Bukti kesamaan perilaku diberikan oleh
karakterisasi lewat service yang sama yang dipanggil controller.

### 6.1 Karakterisasi sebelum dan sesudah

Harness lama `S4` (`BE-LAB-73`) dan `S4d-1` (`BE-LAB-78`) dari Oktober **sudah tidak ada** di scratchpad (terhapus
bersama sesi lamanya). Sebagai pengganti, saya menulis **uji karakterisasi** yang memanggil `ValidateAsync` dan
`ReleaseAsync` sungguhan (PK dan MB, SQLite di memori, data samaran).

Berkas karakterisasinya sengaja tidak menyebut kelas baru, sehingga terkompilasi pada kedua versi kode:

1. dijalankan pada kode **lama** → 44/44 lulus (baseline);
2. pemindahan dikerjakan;
3. berkas yang sama dijalankan lagi → 44/44 lulus, dengan daftar nama uji identik.

Setiap uji memeriksa **pesan kata per kata**, jenis galat, kolom pemeriksaan (`Validated*`/`Released*`,
`*ExceptionReasonId`, `*ExceptionReasonNameSnapshot`), dan baris riwayat (`ReasonCode`, `ReasonNote`). Penolakan juga
wajib meninggalkan **nol perubahan** (kolom kosong, nol riwayat).

| Kelompok | Baris | Membuktikan |
| --- | --- | --- |
| Validasi tidak merangkap tanpa alasan (PK, MB) | 2 | Lolos tanpa penanda; riwayat tanpa kode/catatan |
| Validasi tidak merangkap, catatan spasi saja (PK, MB) | 2 | Spasi dianggap kosong — tidak ditolak |
| Validasi tidak merangkap membawa alasan/catatan | 5 | `VAL-132` sisi *tidak merangkap*, termasuk alasan nonaktif yang tidak sempat dinilai |
| Validasi merangkap ditolak | 13 | `VAL-129`, alasan asing/nonaktif/terhapus, `RequiresNote` tanpa catatan (kosong dan spasi), catatan 501, urutan *alasan sebelum panjang* |
| Validasi merangkap lolos | 5 | Kode dan nama alasan tercatat; catatan dipangkas; tepat 500 karakter lolos |
| Pengisi tidak tercatat | 1 | `VAL-130` tetap lebih dulu daripada empat mata |
| Rilis tidak merangkap (lolos; membawa alasan ditolak) | 4 | `VAL-131` sisi tidak merangkap |
| Rilis merangkap ditolak | 9 | Termasuk **rilis rangkap dengan alasan nonaktif** — sasaran kontrol negatif 6ba.2 |
| Rilis merangkap lolos (PK, MB) | 2 | Penanda dan catatan terpangkas tercatat |
| Pengisi yang juga merilis | 1 | Rilis hanya membandingkan dengan pemvalidasi |

### 6.2 Uji kebijakan langsung (16)

Alasan aktif diterima dan catatan dipangkas, **tanpa entitas terlacak** di `DbContext`. Alasan nonaktif, terhapus, dan
asing ditolak. `RequiresNote` dengan catatan kosong, string kosong, atau spasi ditolak, sedangkan dengan catatan
diterima. Pelaku merangkap tanpa alasan menerima **pesan pemanggil** apa adanya. Pelaku tidak merangkap tanpa isian
menghasilkan `(null, null)`, dan dengan isian ditolak. Batas 500 karakter berlaku sesudah pemangkasan. Alasan dinilai
sebelum panjang catatan.

### 6.3 Regresi harness lama

Harness `S118`, `S119`, dan `S120` disalin dari scratchpad sesi pembuatnya **tanpa diubah**, lalu dijalankan terhadap
DLL hasil pemindahan: 24/24, 32/32, 18/18.

Harness `S4e` (2026-12-10) **tidak lagi terkompilasi**, dan itu bukan karena task ini: konstruktor
`LabResultValidationService`, `LabPathologyReportSignOffService`, `LabPathologyReportService`, dan
`LabExaminationService` bertambah parameter sejak `S5` (`BE-LAB-117`/`118`). Salinannya diperbaiki **hanya pada
argumen konstruktor**, ditambah satu helper pembuat `LabCriticalEventOpener`. Isi uji tidak diubah (28 baris diff,
seluruhnya pemanggilan konstruktor). Hasil: 19/19.

`S114`..`S117` tidak memanggil `LabResultValidationService` dan tidak dijalankan.

### 6.4 Kontrol negatif

Mutasi: saring `x.IsActive` dibuang dari kueri alasan di `LabFourEyesExceptionPolicy`, sehingga alasan nonaktif diterima.

| Uji yang gagal | Jumlah |
| --- | --- |
| Rilis merangkap — alasan nonaktif (PK, MB) — **sasaran 6ba.2** | 2 |
| Validasi merangkap — alasan nonaktif (PK, MB) dan alasan nonaktif + catatan 501 (PK) | 3 |
| Kebijakan langsung — alasan nonaktif; alasan sebelum panjang catatan | 2 |

Baris alasan **terhapus** dan **asing** tetap lulus, sehingga mutasinya tertangkap secara spesifik. Berkas dipulihkan dari
cadangan dengan mtime baru dan dibandingkan byte per byte (`cmp` sama), lalu dibangun dan diuji ulang.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Outcome 6ba.2 — isi metode pindah ke `LabFourEyesExceptionPolicy.cs`; validasi dan rilis PK/MB memanggilnya | Terpenuhi | 4.2 |
| Nol perubahan perilaku, pesan, dan kode status | Terpenuhi | 6.1 — karakterisasi identik |
| `T-S6-22` bagian empat mata — uji lama tetap lulus | Terpenuhi sebagian besar | `S4e` dan `S5` lulus; `S4`/`S4d-1` lama sudah tidak ada dan digantikan karakterisasi 6.1 |
| Kontrol negatif tertangkap | Terpenuhi | 6.4 |
| DoD — laporan `BE-LAB-123.md` | Terpenuhi | Dokumen ini |

`T-S6-22` juga mencakup index kejadian per versi (`AC-404`, rilis ulang tetap nol kejadian kedua). Bagian itu sudah
dibuktikan `BE-LAB-122` (index) dan `S118` 24/24 di sini (opener rilis).

## 8. Delta dan catatan untuk task berikutnya

- **`BE-LAB-127`** memanggil `LabFourEyesExceptionPolicy.ResolveAsync(_dbContext, merangkap: pengaju == penyetuju,
  request.ExceptionReasonId, request.ExceptionNote, "<pesan koreksi>", ct)`. Galatnya `LabExaminationValidationException`;
  controller koreksi wajib memetakannya ke `422` atau membungkusnya.
- Nama parameter `merangkap` dan `pesanTanpaAlasan` dipertahankan dari metode lama agar diff pemanggil minimal.
- Ringkasan dokumentasi XML metode lama dipindah ke kelas baru dan diperluas dengan urutan penilaian; tidak ada
  `<summary>` pada action controller.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NU1902`/`NU1903` `SixLabors.ImageSharp` — sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Rendah. Harness `S4`/`S4d-1` asli tidak tersedia untuk dijalankan ulang; karakterisasi sebelum/sesudah menggantikannya |
| Perubahan sampingan | `NONE` di repository. Harness dan log di scratchpad sesi (`S123Harness`, `reg123`, `mut123`) |
| Interupsi | Tidak ada tabrakan. Sebelum setiap build, saya memeriksa proses `dotnet` lain: sesi CRM hanya menjalankan uji `--no-build`. Build memakai `UseSharedCompilation=false` agar tidak membebani compiler server bersama |
| Langkah berikutnya | `BE-LAB-124` (aktivasi koreksi) dan `BE-LAB-125` (penyandi isi hasil) — keduanya siap; `BE-LAB-127` menunggu `BE-LAB-126` |

### 9.1 Status Git

Branch `yoga`, HEAD `ba0e9b75`; tidak ada stage, commit, atau push. Berkas milik task ini:

- Diubah (`M`): `LabResultValidationService.cs`, serta `roadmap/backend-roadmap.md` dan `roadmap/traceability.md`
  (status task).
- Baru (`??`): `LabFourEyesExceptionPolicy.cs` dan laporan ini.

Perubahan `BE-LAB-122` dan sesi CRM tetap di working tree dan tidak disentuh task ini.
