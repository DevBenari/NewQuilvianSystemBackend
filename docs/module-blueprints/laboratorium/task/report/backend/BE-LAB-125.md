# Laporan Perubahan Backend — `BE-LAB-125`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-125` |
| Judul | `LabResultContentCodec`: potret, bandingkan, sahkan, dan terapkan isi hasil per disiplin |
| Slice | `S6-1` koreksi ganti nilai sesudah rilis — gelombang `MVP-21c` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ba.4 |
| Trace | `FR-26.2` (bentuk isi), `FR-26.4` (penerapan); `LAB-DEC-340`; `02-backend-architecture.md` 38.4, 38.5 (ajukan langkah 8–9, setujui langkah 4 dan 8), 38.10 butir 4, 6, 7, 11, 14; `ARCH-GAP-LAB-39`, `43`; `INV-101`, `INV-108`, `INV-116` |
| Contract version | `LAB-API-v1` `r55` 50.3; `LAB-VAL-v1` `r26` `VAL-209`, `VAL-210` — seluruhnya **`approved` 2026-12-16** (manifest rev 161) |
| Dependency | `BE-LAB-122` — ✅ Selesai 2026-12-17 |
| Klasifikasi | `HIGH RISK` — skor 7: berkas diperiksa ±30 (2), berkas diubah 6 (1), logika tinggi: jalur simpan tiga disiplin dipisah (2), tanpa endpoint (0), tanpa migration (0), aturan klinis dipakai ulang (1), satu repository (0). Risiko roadmap **Tinggi** |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab dan laporan ini. Wewenang: *"lanjut kerjakan BE-LAB-125"* (pemilik modul, 2026-12-17). Tanpa migration, tanpa eksekusi database, tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + working tree (termasuk `BE-LAB-122`..`124`) |
| Tanggal | 2026-12-17 |
| Status | ✅ **Selesai** 2026-12-17 — build lulus, nol warning pada berkas yang disentuh; harness 24/24; dua mutasi kontrol negatif tertangkap (5 gagal tepat sasaran) dan uji ulang 24/24; regresi S117 29/29, S118 24/24, S119 32/32, S120 18/18, S4e 19/19 |

---

## 1. Masalah yang diselesaikan

Koreksi hasil terrilis (`BE-LAB-126`, `127`) butuh satu komponen yang mengerti **isi** hasil tiap disiplin. Komponen
itu harus bisa:

1. **Memotret** isi berlaku menjadi JSON bernomor skema. Potret ini menjadi versi 1 dan isi usulan.
2. **Membandingkan** dua isi, supaya usulan yang sama persis dengan isi berlaku ditolak (`VAL-210`).
3. **Mengesahkan** isi usulan dengan aturan simpan hasil disiplinnya, terhadap data induk **saat ini** (`VAL-209`).
4. **Menerapkan** isi yang disetujui ke kolom hasil **tanpa** mengubah fakta isian pertama, validasi, rilis, batas nilai,
   status, maupun tagihan (`INV-108`, `INV-116`).

**Risikonya tinggi.** Jalur simpan hasil yang dipakai ulang menolak hasil yang sudah Final atau dirilis. Codec harus
melewati penjaga itu **tanpa** melemahkannya bagi simpan hasil biasa (`INV-101`).

**Contoh alur (samaran, `r55` 50.1).** Kalium *Rina Kartika* dirilis 7,2 padahal seharusnya 4,2:

| Langkah | Panggilan codec | Hasil |
| --- | --- | --- |
| Ajukan (`BE-LAB-126`) | `CaptureCurrentAsync(pemeriksaan)` | `{"schema":1,"clinicalPathology":{"resultNumeric":7.2,"resultUnit":"mmol/L"}}` |
| | `ValidateAsync(pemeriksaan, usulan 4,2)` | Lolos: angka pada batas nilai **asli** hasil itu |
| | `AreEqual(berlaku, usulan)` | `false` — usulan boleh disimpan |
| Setujui (`BE-LAB-127`) | `ApplyAsync(pemeriksaan, usulan, now, penyetuju)` | `ResultNumeric = 4,2`, `Version + 1`; `ReleasedAt`, perilis, `ResultValueBoundId`, dan lainnya tetap |

Bila usulannya `4,20`, `AreEqual` bernilai `true` dan pengajuan ditolak `VAL-210`.

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** |
| Branch | `yoga` — tanpa switch |
| Keberlakuan | `NEW CODE` (codec, DTO) dan `TOUCHED LEGACY` (tiga service simpan hasil: pemisahan method tanpa mengubah perilaku) |
| QBE yang berlaku | `QBE-NAM-001`/`002` (prefix `Lab`, berkas = kelas), `QBE-MOD-001` (penempatan modul), `QBE-CODE-004` (satu sumber aturan: aturan isi tiga disiplin tidak disalin), `QBE-AUD-001` (tidak berlaku langsung — codec tidak menulis log; audit milik pemanggil) |
| Sumber tata kelola | `AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, `rules/backend/` suite Skill — terbaca |

## 3. Rancangan

### 3.1 Aturan isi dipakai ulang, penjaga keadaan tidak

Setiap jalur simpan hasil dipisah menjadi **aturan isi** dan **penjaga keadaan**. Hanya aturan isi yang dipanggil codec.

| Disiplin | Aturan isi (dipanggil simpan biasa **dan** codec) | Penjaga keadaan (tetap hanya di simpan biasa) |
| --- | --- | --- |
| PK | `LabExaminationService.CheckResultAgainstBoundAsync` — `VAL-80`, `VAL-81` | `VAL-78` (codec memeriksanya sendiri), `VAL-120`, `VAL-82` |
| MB | `LabMicrobiologyResultService.EnsureFindingAndProfileAsync` (`VAL-103`, `VAL-118`) dan `PrepareIsolatesAsync` (`VAL-85`..`87`, `VAL-112`..`117`, penghitung kepekaan) | `VAL-83` (codec memeriksanya sendiri), `VAL-120`, `VAL-89` |
| PA | `LabPathologyReportService.CheckReportContentAsync` (`VAL-93`, `94`, `99`, `201`), `EnsureRequiredFieldsFilled` (`VAL-95`), `ResolveAnatomicalPathologyOrderAsync` (`VAL-92`), `UncategorizedOrderMessage` (`VAL-100`) | `VAL-181`, `VAL-182`, `VAL-96` |

Penulisan juga satu salinan. `ReplaceIsolatesAsync` (MB) dan `WriteReportContentAsync` (PA) dipakai simpan biasa dan
codec. Penjaga keadaan tidak berpindah, sehingga simpan biasa atas hasil terrilis tetap ditolak dengan pesan yang sama
(6.1, `INV-101`).

**Satu perubahan urutan di MB.** Isolat baru kini disahkan **sebelum** isolat lama ditandai hapus (dulu sesudahnya).
Dari luar tidak ada beda, karena permintaan yang ditolak tetap tidak menyimpan apa pun. Manfaatnya, pengesahan codec saat
pengajuan tidak meninggalkan perubahan di `DbContext`.

### 3.2 API codec

| Method | Isi |
| --- | --- |
| `CaptureCurrentAsync(LabExamination)` / `(LabPathologyReport)` | Isi **tersimpan**, termasuk ruas hanya-respons dari salinan nama. PK: angka/pilihan, kualifikasi, label pilihan, satuan. MB: temuan, jenis biakan, metode, seluruh isolat dan kepekaan. PA: tingkat temuan, nilai, kondisi kritis aktif |
| `Serialize` / `Deserialize` | JSON `{"schema":1,…}` (camelCase, enum angka, ruas kosong tidak ditulis); skema selain 1 ditolak |
| `WithoutServerFields` | Salinan tanpa `resultOptionLabel`, `resultUnit`, `organismName`, `antibioticName`, `isCritical` — untuk isi kiriman pemanggil |
| `AreEqual` | Bentuk kanonik: urutan isolat, kepekaan, nilai, dan kondisi tidak berpengaruh; angka dibandingkan sebagai nilai (`4,2 = 4,20`); teks dirapikan seperti jalur simpan; ruas hanya-respons dan `isResultOverridden` (ditentukan server) diabaikan |
| `ValidateAsync(pemeriksaan / laporan, isi)` | Bentuk (`VAL-209`: tepat satu bagian, bagian cocok disiplin), lalu aturan isi 3.1. Tidak menulis apa pun. Gagal → `LabResultCorrectionValidationException` (`422`) berpesan **aturan asal** |
| `ApplyAsync(pemeriksaan / laporan, isi, now, pelaku)` | Mengesahkan ulang, lalu mengganti kolom isi; `UpdateDateTime`/`UpdateBy`, `Version + 1`. **Tidak menyimpan** — ikut unit kerja pemanggil (38.4) |

**Yang tidak pernah diubah `ApplyAsync`:** `ExaminedAt`, `ResultEnteredAt`/`By`, `FinalizedAt`/`By`, `ReopenCount`,
validasi (waktu, pelaku, jabatan, kewenangan, pengecualian), rilis (waktu, pelaku, jabatan, kewenangan, pengecualian),
`ResultValueBoundId`, `ResultUnitSnapshot`, `ResultQualifier`, `ExaminationStatus`, fakta tagih (`TariffId`,
`UnitPriceSnapshot`, `ChargeEligibleAt`), penanda kritis (dinilai pemanggil, 38.5 langkah 9), status pesanan, dan
`AnalystUserId` laporan PA.

**Batas nilai PK.** Codec memakai `ResultValueBoundId` **asli** hasil itu, bukan batas yang berlaku sekarang
(38.10 butir 4). Bila batas itu dinonaktifkan dan batas baru berbentuk lain, angka pada batas asli tetap sah (6.1).

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`roadmap/backend-roadmap.md` 6ba.4; `contracts/api-contract.md` 50.1–50.4; `contracts/validation-matrix.md` `VAL-78`..`103`,
`VAL-112`..`120`, `VAL-181`, `182`, `VAL-201`, `VAL-209`, `VAL-210`; `02-backend-architecture.md` 38.4, 38.5, 38.10, diagram
kelas 38; `00-interview-decisions.md` `LAB-DEC-171`; `LabExaminationService.cs`, `LabMicrobiologyResultService.cs`,
`LabPathologyReportService.cs`, `LabSusceptibilityInterpreter.cs`, `LabPathologyCriticalConditionService.cs`,
`LabProcedureMicrobiologyProfileService.cs`, `LabCriticalFlagEvaluator.cs`; model `LabExamination`,
`LabPathologyReport`, `LabMicrobiologyIsolate`, `LabIsolateSusceptibility`, `LabValueOption`, `LabResultVersion`,
`LabResultCorrectionRequest`; DTO `LabMicrobiologyResultDtos`, `LabPathologyReportDtos`, `LabExaminationResultDtos`;
`Program.cs`.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultContentCodec.cs` (baru) | Codec 3.2 |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabResultContentDtos.cs` (baru) | `LabResultContent` dan bagian-bagiannya, sesuai `r55` 50.3 |
| `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs` | Blok `VAL-80`/`81` di `SetResultAsync` dipindah utuh ke `internal static CheckResultAgainstBoundAsync`; `SetResultAsync` memanggilnya |
| `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs` | `VAL-103`/`118` → `EnsureFindingAndProfileAsync`; `ReplaceIsolatesAsync` dipecah menjadi `PrepareIsolatesAsync` (sahkan dan susun tanpa `DbContext`) + tulis; keduanya `internal` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportService.cs` | `CheckReportContentAsync`, `WriteReportContentAsync`, `EnsureRequiredFieldsFilled` dipisah dari `SaveReportAsync`/`FinalizeAsync`; konstanta `UncategorizedOrderMessage` (`VAL-100`, dipakai tiga tempat); `ResolveFormAsync`, `ResolveAnatomicalPathologyOrderAsync`, `PathologyForm` menjadi `internal` |
| `Program.cs` | `AddScoped<LabResultContentCodec>()` |

### 4.3 Bentuk JSON skema 1

```json
{"schema":1,"microbiology":{"microbiologyFinding":2,"cultureType":1,"susceptibilityMethod":1,"isolates":[
  {"labOrganismId":"a1…01","isSusceptibilityTested":true,"note":"Koloni banyak","organismName":"Escherichia coli",
   "susceptibilities":[{"labAntibioticId":"a2…01","zoneDiameterMm":20,"result":3,"isResultOverridden":false,"antibioticName":"Ampisilin"}]}]}}
```

Harness membuktikan seluruh nama ruas berada di dalam daftar 50.3, dan tepat satu bagian terisi (6.1).

### 4.4 Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| **`clinicalPathology.resultQualifier` wajib kosong** (`422` *"Hasil Patologi Klinik tidak memakai kualifikasi hasil."*) | 50.3 menulis *"Seperti simpan hasil PK"*, padahal `LabExaminationResultRequest` tidak punya kualifikasi; kolom `ResultQualifier` hanya diisi simpan MB. Menerima nilai berarti membuat keadaan yang tidak bisa dibuat simpan PK |
| **Kualifikasi MB tidak termasuk isi koreksi**; `ApplyAsync` tidak mengubah `ResultQualifier` | 50.3 tidak mencantumkannya pada bagian `microbiology`, dan `LAB-DEC-171` menetapkan *Sementara* → *Definitif* sebagai tahap berikutnya, **bukan** koreksi `S6`. **Usul untuk pass blueprint:** pindahkan `resultQualifier` dari bagian `clinicalPathology` atau tegaskan statusnya di 50.3 |
| `VAL-120` (MB) dalam daftar `VAL-209` **tidak** ditegakkan codec | `VAL-120` menolak hasil Final, padahal hasil terrilis selalu Final; bila ditegakkan, koreksi MB tidak pernah bisa lolos. Itu penjaga keadaan, bukan aturan isi (3.1). `VAL-89` dan `VAL-82` (waktu periksa) tidak berlaku karena isi tidak membawa `examinedAt` |
| `findingStatus` PA **wajib** (`422` *"Tingkat temuan wajib dipilih."*) | Kontrak menandai *Ya*; simpan PA biasa masih menerima kosong |
| `VAL-95` (ruas wajib PA) dan `VAL-100` (pesanan belum digolongkan) ditegakkan saat koreksi | Laporan terrilis selalu Final; pengganti isinya harus tetap lengkap. Pesannya pesan asal (*"Laporan belum dapat diselesaikan. Isian berikut masih kosong: …"*) |
| Pesan bentuk `VAL-209` | Kontrak tidak memberi bunyi; dipakai *"Isi hasil koreksi wajib diisi."*, *"… harus memuat tepat satu bagian …"*, *"Bagian isi hasil koreksi tidak cocok dengan disiplin hasil ini."* |
| Potret ditulis `CaptureCurrentAsync` (asinkron) | Diagram kelas 38 menulis `CaptureCurrent`; isolat, nilai, dan label dibaca dari database |
| `isolates[].isCritical` dibiarkan kosong pada potret | Tidak ada kolom penanda kritis per isolat; diisi pembaca respons (`BE-LAB-126`) bila dibutuhkan |
| `AreEqual` membandingkan isi **kiriman** apa adanya (setelah dirapikan) | Usulan yang hanya berbeda pada ruas turunan server (`result` kosong yang akan dihitung sama, `resultOverrideReason` pada baris tanpa penimpaan) dianggap berbeda. Pengaju tetap mendapat hasil yang sama sesudah diterapkan; kasus ini dicatat, tidak ditutup |

### 4.5 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Nol endpoint baru atau berubah. DTO `LabResultContent` belum dipakai controller mana pun (dipakai `BE-LAB-126`) |
| Database | Tanpa migration, tanpa eksekusi database. Codec tidak menyimpan; pemanggil yang menyimpan |
| Keamanan/Auth | Tidak ada permukaan baru. Isi hasil bersifat sensitif: codec tidak menulis log apa pun |
| Perilaku lama | Pesan dan urutan aturan simpan PK/MB/PA sama; satu-satunya beda adalah urutan internal MB pada 3.1 |

## 5. Dokumentasi endpoint

Tidak ada endpoint dalam task ini. DTO `LabResultContent` membawa `<summary>` per properti dan akan muncul di Swagger
saat `BE-LAB-126` memakainya.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (`-p:RunAnalyzers=False`) | 0 error; nol warning pada berkas yang disentuh | `PASS` | Log harness |
| Harness `S125` (SQLite di memori, data samaran) | **24/24 lulus** | `PASS` | 6.1 |
| Kontrol negatif — M1 dan M2 sekaligus | **5 gagal / 19 lulus**, tepat uji yang dituju | `PASS` | 6.2 |
| Source dipulihkan (`cmp` identik) + build + uji ulang | **24/24 lulus** | `PASS` | 6.2 |
| Regresi harness yang memakai jalur simpan dan rilis | S117 29/29, S118 24/24, S119 32/32, S120 18/18, S4e 19/19 | `PASS` | 6.3 |

**Tidak dijalankan:**

- **Backend lokal dan devYoga.** Codec tidak punya endpoint, jadi tidak ada rute yang bisa dipanggil. Pemakaian lewat
  HTTP diuji pada `BE-LAB-126`/`127`.
- **PostgreSQL.** Urutan hapus-lalu-sisip isolat dalam satu `SaveChanges` sama dengan jalur simpan MB yang sudah
  berjalan di devYoga.

### 6.1 Harness `S125`

| Uji | Membuktikan |
| --- | --- |
| PK angka, PK pilihan, MB, PA: potret → JSON → baca ulang → `AreEqual` benar dan JSON ulang identik byte per byte; label pilihan dan satuan terbaca; kualifikasi MB tidak ikut dipotret | Potret dan skema 1 |
| Seluruh nama ruas JSON ⊂ daftar 50.3; `schema = 1`; tepat satu bagian | Tanpa ruas di luar 50.3 |
| Skema 2 atau tanpa `schema` ditolak | Skema bernomor (38.10 butir 14) |
| `WithoutServerFields` membuang ruas hanya-respons, ruas isi tetap | Isi kiriman |
| MB: isolat dan kepekaan dibalik → sama; PA: nilai dibalik, spasi tepi, nilai kosong, kondisi ganda → sama; PK `4,2 = 4,20`, ruas respons diabaikan | `VAL-210` tidak peka urutan |
| Zona, isolat, catatan, nilai PA, tingkat temuan, kualifikasi PK berbeda, atau bagian berbeda → tidak sama | `VAL-210` |
| PK: tanpa isi, nol/dua bagian, bagian salah, angka kosong, pilihan pada bentuk angka, kualifikasi terisi, pilihan kosong, angka pada bentuk pilihan, pilihan milik batas lain → `422` berpesan asal; nol perubahan pada `DbContext` | `VAL-209`, `VAL-80`, `VAL-81` |
| PK: batas asli dinonaktifkan, batas baru berbentuk pilihan → angka tetap sah | 38.10 butir 4 |
| MB: temuan kosong, organisme nonaktif, antibiotik nonaktif, antibiotik ganda, kuman tak diuji berbaris, kadar tanpa satuan, zona negatif, penimpaan tanpa alasan, tanpa breakpoint dan tanpa interpretasi, pemeriksaan tanpa set bakteri → `422`; isolat tersimpan utuh | `VAL-103`, `85`..`87`, `112`..`118` |
| PA: bagian salah, temuan kosong, parameter ganda, parameter nonaktif, ruas wajib kosong, Kritis tanpa kondisi, kondisi pada temuan Normal, kondisi tak berlaku, pesanan tanpa kategori → `422` | `VAL-92`..`100`, `VAL-201` |
| Terapkan PK angka (7,2 → 4,2) dan PK pilihan: 33 fakta terjaga identik; `Version + 1`; `UpdateBy` = penyetuju; status pesanan tetap; potret ulang = usulan | `INV-108`, `INV-116`, `AC-425` |
| Terapkan MB: himpunan isolat diganti utuh, interpretasi dihitung ulang dari breakpoint, kualifikasi *Sementara* tetap, fakta terjaga | `ReplaceIsolatesAsync`, `LAB-DEC-171` |
| Terapkan PA: temuan, nilai, kondisi diganti; kondisi lama dicabut lunak; 15 fakta laporan terjaga; `Version + 1` | 38.5 langkah 8 |
| Terapkan isi tidak sah (MB organisme nonaktif, PK pilihan pada bentuk angka) → `422`, nol perubahan, `Version` tetap | Disahkan ulang saat setujui (38.10 butir 11) |
| Simpan biasa atas hasil terrilis: PK dan MB → `409` `VAL-120`; PA → `409` *"Laporan yang sudah dirilis hanya dapat diubah lewat koreksi."*; isi tetap | `INV-101` |
| Regresi simpan biasa draft: MB zona negatif ditolak tanpa menyentuh isolat, lalu simpan sah (`Intermediate` dihitung, `Version` naik); PK pilihan milik batas lain ditolak, pilihan sah tersimpan; PA ganda ditolak, simpan sah (nilai dipangkas), finalisasi menyebut ruas wajib kosong | Pemisahan jalur simpan tidak mengubah perilaku |

### 6.2 Kontrol negatif

Dua mutasi dipasang bersamaan di `LabResultContentCodec.cs`:

- **M1:** `ApplyAsync` menulis `ReleasedAt = now` pada pemeriksaan dan laporan. Ini kontrol wajib 38.12.
- **M2:** pengurutan kanonik isolat di `AreEqual` dicabut, sehingga perbandingan menjadi peka urutan.

| Uji yang gagal | Mutasi |
| --- | --- |
| `Apply_PK_Angka_…`, `Apply_PK_Pilihan_…`, `Apply_MB_…`, `Apply_PA_…` | M1 |
| `AreEqual_MB_UrutanIsolatDanKepekaan_TidakBerpengaruh` | M2 |

Uji lain tetap lulus (19), sehingga mutasinya tertangkap secara spesifik. Berkas dipulihkan dari cadangan dengan mtime
baru, dibandingkan byte per byte (`cmp` sama), lalu dibangun dan diuji ulang: 24/24.

### 6.3 Regresi

Harness lama dijalankan terhadap build sesudah pemulihan. Salinan S117 diambil dari scratchpad sesi `BE-LAB-117`, dan
S118/S119/S120/S4e dari salinan `BE-LAB-123`. Seluruhnya dijalankan dari scratchpad sesi ini. Angkanya sama dengan
baseline yang tercatat (S117 29, S118 24, S119 32, S120 18, S4e 19).

| Harness | Jalur yang tercakup | Hasil |
| --- | --- | --- |
| S117 | Simpan hasil PK/MB/PA menilai penanda kritis (`SetResultAsync`, simpan MB, `SaveReportAsync`) | 29/29 |
| S118 | Rilis PK/MB dan laporan PA membuka kejadian kritis | 24/24 |
| S119 | Pelaporan kejadian kritis | 32/32 |
| S120 | Pekerja eskalasi | 18/18 |
| S4e | Validasi dan rilis laporan PA | 19/19 |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-425` — isi lengkap; fakta rilis tidak berubah | Terpenuhi (sisi codec) | 6.1 baris terapkan |
| Outcome 6ba.4 — `CaptureCurrent`, `AreEqual`, `Validate`, `ApplyAsync` lewat jalur simpan yang ada | Terpenuhi | 3, 4.2 |
| Verifikasi 6ba.4 — potret → JSON → baca ulang identik; `AreEqual` tidak peka urutan; isi tak sah → rincian `VAL-209`; sesudah terapkan, kolom hasil berganti dan fakta terjaga; skema tanpa ruas di luar 50.3 | Terpenuhi | 6.1 |
| Kontrol negatif — M1 (menimpa `ReleasedAt`) dan M2 (peka urutan isolat) tertangkap | Terpenuhi | 6.2 |
| Risiko — penjaga *sudah dirilis* tidak melemah bagi simpan biasa (`INV-101`) | Terpenuhi | 6.1 baris `INV-101`, 6.3 |
| DoD — laporan `BE-LAB-125.md` | Terpenuhi | Dokumen ini |

## 8. Catatan untuk task berikutnya

- **`BE-LAB-126` (ajukan):**
  - Isi kiriman dirapikan dengan `WithoutServerFields`, lalu `ValidateAsync`.
  - Bandingkan dengan `AreEqual(CaptureCurrentAsync(…), usulan)` dan tolak bila sama (`VAL-210`).
  - Simpan `Serialize(usulan)` ke `ProposedContentSnapshot`.
  - Galat `LabResultCorrectionValidationException` sudah berpesan aturan asal (`422`).
- **`BE-LAB-127` (setujui):**
  - Bila belum ada versi, tulis versi 1 dari `CaptureCurrentAsync` **sebelum** `ApplyAsync`. Potret membaca database,
    sehingga yang terbaca adalah isi lama.
  - `ApplyAsync` sudah mengesahkan ulang. Untuk pesan *"Isi usulan tidak lagi sah: {rincian}…"*, bungkus pesannya di
    pemanggil.
  - Penanda kritis versi baru dinilai pemanggil (38.5 langkah 9). Untuk MB, bahan penilaiannya bisa diambil dari potret
    sesudah simpan.
  - PA: naikkan juga `Version` pemeriksaan PA pesanan (38.5 langkah 13). Codec hanya menaikkan `Version` laporan.
- **Pass blueprint:** tinjau letak `resultQualifier` di 50.3 dan status `VAL-120` dalam daftar `VAL-209` (4.4).

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NU1902`/`NU1903` `SixLabors.ImageSharp` — sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Sedang. Codec belum dipakai alur HTTP nyata, jadi integrasinya baru teruji di `BE-LAB-127`. `AreEqual` membandingkan ruas kiriman apa adanya (4.4 baris terakhir) |
| Perubahan sampingan | Harness, log, dan skrip di scratchpad sesi (`S125Harness`, `mut125`, `reg125`, `c125`, `bak125`) |
| Interupsi | Build sesi CRM berjalan saat build pertama saya akan dimulai; build saya menunggu lewat skrip tunggu-senggang, sesuai instruksi bergantian. Dua putaran harness pertama gagal karena harness sendiri (konstanta `internal` tak terlihat; seed kondisi kritis tanpa `DecidedAt`), bukan karena kode |
| Langkah berikutnya | `BE-LAB-126` — siap dikerjakan |

### 9.1 Status Git

Branch `yoga`, HEAD `ba0e9b75`; tidak ada stage, commit, atau push. Berkas milik task ini:

- Diubah (`M`): `LabExaminationService.cs`, `LabMicrobiologyResultService.cs`, `LabPathologyReportService.cs`,
  `Program.cs` (satu pendaftaran DI), serta `roadmap/backend-roadmap.md` dan `roadmap/traceability.md` (status task).
- Baru (`??`): `LabResultContentCodec.cs`, `LabResultContentDtos.cs`, dan laporan ini.

Perubahan `BE-LAB-122`..`124` dan sesi CRM tetap di working tree dan tidak disentuh task ini.
