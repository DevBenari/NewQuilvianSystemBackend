# Laporan Perubahan Backend — `BE-LAB-117`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-117` |
| Judul | Penilai penanda kritis, kondisi kritis PA pada laporan, dan urutan antrean Validasi |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20c` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.5 |
| Trace | `FR-25.1`..`FR-25.3`; `LAB-DEC-331`, `LAB-DEC-334`, `LAB-DEC-335`, `LAB-DEC-336`; `02-backend-architecture.md` 37.1, 37.4–37.6, 37.10 butir 4 dan 6, 37.11–37.12 |
| Contract version | `LAB-API-v1` `r53` bagian 48.7, `LAB-VAL-v1` `r25` (`VAL-201`), `LAB-STATE-v1` `r15` 17.1 — **`approved`** 2026-12-10 (Yoga Aji Pratama). Hash masukan sama dengan tabel *Traceability `MVP-20`* |
| Dependency | `BE-LAB-114` — `LabCriticalBoundApprovalReader.LoadInForceAsync` (batas kritis PK yang disetujui dan berlaku). `BE-LAB-116` — `LoadRuleSetAtAsync`, `IsIsolateCritical`, `LabPathologyCriticalConditionService.GetOptionsAsync`. `BE-LAB-113` — kolom `IsCritical`/`CriticalSource`/`CriticalEvaluatedAt` pada `LabExamination` dan tabel `LabPathologyReportCriticalCondition`; migration sudah diterapkan ke devYoga 2026-12-11 |
| Klasifikasi | `HEAVY` — skor 11: berkas diperiksa > 20 (2), berkas diubah 9 + 1 baru (2), logika bisnis kompleks — penilaian pada waktu simpan dan pembekuan (2), kontrak API bertambah ruas dan urutan antrean berubah (2), database query/persistence tanpa schema baru (1), keamanan — tanpa izin baru (0), keselamatan pasien — penanda kritis (2), UI tidak ada (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — `Areas/HealthServices/LaboratoryManagement/**`, satu baris `Program.cs`, dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`) + working tree `BE-LAB-114`..`116` yang belum di-commit |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** 2026-12-16: build lulus, harness 29/29 lulus, delapan kontrol negatif tertangkap (termasuk kontrol wajib *penilai mengabaikan `ApprovedByUserId`*), regresi `BE-LAB-114`..`116` lulus; HTTP devYoga PK/MB/PA 2026-12-15, Swagger dan index unik PostgreSQL 2026-12-16 (bagian 5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) |

---

## 1. Masalah yang diperbaiki

**Hasil kritis tidak pernah bertanda.** Sampai task ini, `IsCritical`, `CriticalSource`, dan `CriticalEvaluatedAt`
pada `LabExamination` (dibuat `BE-LAB-113`) selalu kosong. Simpan hasil PK hanya menghitung penanda rujukan
(`ReferenceFlag`) dari rentang normal. Simpan hasil Mikrobiologi hanya menilai baris kepekaan **pada saat
dibaca**, memakai aturan yang berlaku **sekarang**. Akibatnya:

- kalium 7,2 mmol/L dengan batas kritis 6,5 yang sudah disetujui tidak terbaca sebagai hasil kritis;
- penanda Mikrobiologi berubah setiap kali aturan berubah, termasuk pada hasil yang sudah dirilis;
- isolat yang cocok aturan *hanya kuman* tidak pernah bertanda (`BE-LAB-116` 3.4);
- antrean Validasi tidak mendahulukan hasil kritis.

**Laporan PA tidak dapat menyebut kondisi kritisnya.** Daftar kondisi sudah ada (`BE-LAB-116`), tetapi laporan
belum dapat memilihnya. Temuan *Kritis* tanpa kondisi tetap dapat difinalkan (`LAB-DEC-335`).

---

## 2. Proses bisnis

**Tujuan:** setiap hasil yang disimpan langsung dinilai terhadap batas atau aturan kritis yang **disetujui dan
berlaku pada saat simpan**. Penandanya disimpan, tidak berubah sesudah dirilis, dan hasil kritis naik ke atas
antrean Validasi.

**Pelaku:** analis yang menyimpan hasil PK/Mikro (`LabExaminationResult : Update`), patolog yang menulis laporan
PA (`LabExamination : Update`), pemvalidasi yang membaca antrean (`LabWorklist : Read`). Tidak ada izin baru.

**Langkah normal — PK**

1. Analis menyimpan hasil (`PUT /lab-examinations/{id}/result`).
2. Server memilih batas nilai yang berlaku untuk pasien (jalur yang sama dengan sebelumnya).
3. `LabCriticalFlagEvaluator.LoadCriticalBoundsAtAsync(batas, saatSimpan)` membaca riwayat batas kritis yang
   **ber-`ApprovedByUserId`** dan sudah berlaku pada saat simpan (`LabCriticalBoundApprovalReader.LoadInForceAsync`).
   Nilai di kolom `CriticalLow`/`CriticalHigh` yang belum pernah disetujui **tidak dipakai** (`LAB-DEC-334`).
4. Angka `< batas bawah` atau `> batas atas` → `ClinicalPathologyNumeric`; kode pilihan yang tercantum pada
   pilihan kritis disetujui → `ClinicalPathologyOption`; selain itu `None`. Sama dengan batas bukan kritis.
5. Tiga kolom penanda diisi di unit kerja yang sama dengan hasilnya (`CriticalEvaluatedAt` = waktu simpan).

**Langkah normal — Mikrobiologi**

1. Analis menyimpan hasil (`PUT /lab-examinations/{id}/result/microbiology`).
2. Isi lama diganti utuh seperti sebelumnya. Kuman dan interpretasi akhir tiap baris yang disimpan dikumpulkan.
3. Aturan yang disetujui dan berlaku pada saat simpan dimuat sekali (`LoadRuleSetAtAsync(saatSimpan)`).
4. Isolat yang kumannya cocok aturan *hanya kuman* → `MicrobiologyIsolate`, ada atau tanpa uji kepekaan
   (`AC-414`). Bila tidak ada, baris kepekaan yang cocok aturan berantibiotik/berinterpretasi →
   `MicrobiologySusceptibility`. Selain itu `None`.
5. Saat dibaca, penanda **per isolat** dan **per baris** dihitung ulang terhadap aturan yang berlaku pada
   `criticalEvaluatedAt`, bukan pada saat dibaca. Aturan yang disetujui atau dipensiunkan sesudahnya tidak
   mengubah tampilan hasil itu.

**Langkah normal — laporan PA**

1. Patolog menyimpan laporan dengan `findingStatus: "Critical"` dan `criticalConditionIds: [...]`.
2. Kondisi wajib termasuk daftar yang berlaku sekarang (`GET /lab-pathology-critical-conditions/options`).
3. Pilihan diganti utuh: kondisi yang tidak lagi dipilih dicabut (soft delete), yang baru ditambahkan.
4. Saat difinalkan, `VAL-201` diperiksa lagi terhadap pilihan yang tersimpan.

**Antrean Validasi:** butir kritis lebih dulu, lalu cito, lalu yang paling lama menunggu, di atas gabungan
pemeriksaan PK/Mikro dan laporan PA sebelum dipotong per halaman. Pemeriksaan kritis = penanda tersimpan; laporan
PA kritis = tingkat temuan `Critical`.

**Contoh berangka (Kalium, batas kritis disetujui 2,5–6,5 mmol/L)**

| Hasil | Penanda | Keterangan |
| --- | --- | --- |
| 7,2 | `ClinicalPathologyNumeric` | di atas 6,5 |
| 6,5 | `None` | sama dengan batas |
| 2,1 | `ClinicalPathologyNumeric` | di bawah 2,5 |
| 9,9, kolom batas 6,5 **belum disetujui** | `None` | `AC-412` |
| 9,9, persetujuan berlaku mulai +1 jam | `None` saat ini | `AC-413`; hasil yang disimpan sesudah +1 jam akan kritis |

**Jalur tidak normal**

| Keadaan | Hasil |
| --- | --- |
| Hasil PK tidak sah (angka kosong, pilihan asing, dll.) | `400`/`422` seperti sebelumnya; penanda tidak tertulis |
| Simpan hasil PK atau Mikro yang sudah Final/dirilis | `409` seperti sebelumnya; penanda tetap |
| Token `Version` naik oleh petugas lain | `409`; hasil dan penanda tidak tersimpan |
| Satu baris Mikro ditolak | `400`; seluruh transaksi batal, penanda tidak tertulis |
| Laporan PA *Kritis* tanpa kondisi, daftar berlaku tidak kosong | `422` `VAL-201` — *Pilih kondisi kritis yang sesuai untuk temuan Kritis.* |
| Kondisi pada tingkat temuan *Normal*/*Perlu Perhatian* | `422` `VAL-201` — *Kondisi kritis hanya dipilih bila tingkat temuan Kritis.* |
| Kondisi masih diajukan, terjadwal, atau tidak dikenal | `422` `VAL-201` — bunyi pertama |
| Daftar kondisi berlaku kosong | *Kritis* tanpa kondisi **diterima** (37.10 butir 6) |
| Finalkan laporan *Kritis* tanpa kondisi sesudah daftar menjadi tidak kosong | `422` `VAL-201`; laporan tetap belum final |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- **Governance:** `AGENTS.md`, `CLAUDE.md`, `BACKEND_ENGINEERING_CONTRACT.md`,
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`Lab` `ACTIVE`), aturan backend suite (sama seperti `BE-LAB-116`).
- **Blueprint:** `backend-roadmap.md` 6az.5; `api-contract.md` 48.7–48.8; `validation-matrix.md` `VAL-201`;
  `02-backend-architecture.md` 37; decision log `LAB-DEC-331`/`334`/`335`/`336`, `AC-403`/`412`/`413`/`414`.
- **Source:** `LabExaminationService` (simpan hasil, bentuk hasil, lembar hasil per order, pemilihan batas),
  `LabMicrobiologyResultService`, `LabPathologyReportService` dan controller-nya, `LabWorklistService`
  (antrean Validasi), `LabCriticalBoundApprovalReader`, `LabMicrobiologyCriticalRuleService`,
  `LabPathologyCriticalConditionService`, model `LabExamination`/`LabValueBound`/`LabValueOption`/
  `LabValueBoundHistory`/`LabPathologyReportCriticalCondition`, `AppDateTimeHelper`, `Program.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalFlagEvaluator.cs` | **Baru.** `LoadCriticalBoundsAtAsync(batas, at)`; `EvaluateClinicalPathologyAsync` dan `EvaluateMicrobiologyAsync` (mengisi tiga kolom, tidak menyimpan; menolak mengubah pemeriksaan yang sudah dirilis); keputusan murni `DecideClinicalPathology`/`DecideMicrobiology`; record `LabCriticalBoundsAt`, `LabMicrobiologyIsolateFact` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs` | Konstruktor +penilai; `SetResultAsync` menilai sebelum `Version++` dan menulis sumber penanda di teks audit; respons simpan, `GetResultFormAsync`, dan `GetResultSheetByOrderAsync` membawa `IsCritical`/`CriticalSource`/`CriticalEvaluatedAt`; komentar batas method diperbarui |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs` | +3 ruas penanda pada `LabExaminationResultResponse` dan `LabExaminationResultFormResponse` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs` | Konstruktor +penilai; `ReplaceIsolatesAsync` mengembalikan fakta isolat/baris; penilaian di dalam transaksi; `GetResultAsync` menilai isolat dan baris pada `CriticalEvaluatedAt` (Kind ditegaskan UTC); ringkasan kelas diperbarui |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyResultDtos.cs` | +3 ruas penanda pemeriksaan; +`IsCritical` per isolat; keterangan `IsCritical` baris dan `CriticalRuleAvailable` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportService.cs` | Konstruktor +`LabPathologyCriticalConditionService`; `VAL-201` sebelum tulis pada simpan dan sebelum final; ganti-utuh pilihan kondisi; respons +`CriticalConditions` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyReportDtos.cs` | Request +`CriticalConditionIds`; respons +`CriticalConditions`; kelas baru `LabPathologyReportCriticalConditionResponse` { `Id`, `Code`, `Name` } |
| `Areas/HealthServices/LaboratoryManagement/Services/LabWorklistService.cs` | Kunci antrean +`IsCritical` (pemeriksaan: kolom tersimpan; laporan PA: `FindingStatus == Critical`); urutan kritis → cito → menunggu → `Id`; butir +`IsCritical` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabWorklistDtos.cs` | `LabValidationQueueItemResponse` +`IsCritical` |
| `Program.cs` | +`AddScoped<LabCriticalFlagEvaluator>()` (satu baris; berkas tetap CRLF) |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-117.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.5 dan ringkasan |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20c`, `FR-25.1`..`25.3` |

### 3.3 Aturan yang dikodekan

**Waktu penilaian = waktu simpan (`INV-98`).** Penilai dipanggil dengan `now` yang sama dengan
`ResultEnteredAt`. Batas PK dibaca dari riwayat yang disetujui dengan `(EffectiveAt ?? OccurredAt) ≤ now`;
yang terbaru menang per ruas. Aturan MB dibaca dengan predikat keberlakuan `BE-LAB-116`.

**Pembekuan (`INV-101`).** Dua penjaga:

1. jalur simpan hasil PK dan Mikro sudah menolak hasil Final (`VAL-120`), sehingga hasil tervalidasi/dirilis
   tidak pernah sampai ke penilai;
2. penilai sendiri tidak mengubah pemeriksaan ber-`ReleasedAt`, supaya pemanggil baru pun tidak dapat menimpa
   penanda yang sudah dibekukan.

Penanda **tersimpan**, jadi lembar hasil dan antrean membacanya tanpa menilai ulang. Batas yang berubah sesudah
simpan tidak mengubahnya; menyimpan ulang hasil Draft menilai ulang.

**Mikrobiologi per isolat dan per baris.** Tidak ada kolom penanda per isolat atau per baris (skema
`BE-LAB-113`). Keduanya dihitung saat dibaca terhadap aturan pada `criticalEvaluatedAt` — hasil yang sama untuk
setiap pembacaan, karena aturan yang berlaku pada waktu lampau tidak berubah. Hasil yang belum pernah dinilai
(disimpan sebelum `S5`) tidak menampilkan penanda isolat/baris.

**`VAL-201`** — diperiksa sebelum satu baris pun ditulis:

| Keadaan | Bunyi |
| --- | --- |
| Kondisi dipilih, temuan bukan `Critical` | *Kondisi kritis hanya dipilih bila tingkat temuan Kritis.* |
| Temuan `Critical`, kondisi bukan anggota `/options` saat ini | *Pilih kondisi kritis yang sesuai untuk temuan Kritis.* |
| Temuan `Critical`, tanpa kondisi, `/options` tidak kosong | *Pilih kondisi kritis yang sesuai untuk temuan Kritis.* |

Id kembar dibuang lebih dulu. Saat final, yang diperiksa: jumlah kondisi tersimpan terhadap tingkat temuan dan
isi `/options`. Kondisi tersimpan tidak diperiksa ulang keberlakuannya — ia merujuk versi yang berlaku saat
laporan disimpan.

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Aditif.** Ruas baru pada respons hasil PK (simpan, bentuk, lembar per order), hasil Mikro (pemeriksaan + per isolat), laporan PA (`criticalConditions[]`), butir antrean (`isCritical`); request laporan PA +`criticalConditionIds` (opsional). **Perubahan perilaku:** urutan antrean Validasi kini kritis → cito → menunggu; `isCritical` baris Mikro kini dinilai pada `criticalEvaluatedAt`; laporan PA *Kritis* tanpa kondisi ditolak `422` begitu daftar kondisi berlaku tidak kosong |
| Database | **Tanpa perubahan schema dan tanpa migration.** Menulis kolom `S5` yang sudah ada dan tabel `LabPathologyReportCriticalCondition` |
| Keamanan/Auth | Tanpa izin baru; endpoint yang sama dengan penjaga yang sama |
| Log | Teks audit simpan PK dan Mikro menyebut sumber penanda (`None`/`ClinicalPathologyNumeric`/…). Payload laporan PA tetap tanpa isi diagnosis atau status temuan (9.3) |
| Data lama di devYoga | Hasil yang disimpan sebelum versi ini tetap `IsCritical = false`/`CriticalEvaluatedAt` kosong; tidak dinilai mundur. Aturan MB lama hasil migration `BE-LAB-113` masih `Submitted` dan tidak menandai sampai disetujui ulang (`BE-LAB-116` 7) |

**Delta terhadap kontrak dan roadmap** (ditetapkan saat implementasi; kontrak tidak diubah):

1. `criticalEvent?` pada respons hasil PK/laporan PA, `criticalEvents[]` pada `GET /lab-orders/{id}`, dan
   `VAL-202` pada penyelesaian order (48.7) **tidak dipasang di task ini** — semuanya outcome `BE-LAB-118`
   (kejadian kritis saat rilis). Ruasnya belum muncul di respons, bukan muncul kosong.
2. `LoadCriticalBoundsAtAsync` ditempatkan di `LabCriticalFlagEvaluator`, bukan di `LabExaminationService`
   sebagai saudara `LoadNormalRangesAtResultAsync` (roadmap *Kemampuan dipakai ulang*). Alasannya: satu penilai
   dipakai PK dan MB, dan pembacaannya memakai `LabCriticalBoundApprovalReader` (`BE-LAB-114`) yang sudah
   menyaring persetujuan — bukan riwayat rentang normal.
3. Penanda laporan PA **tidak** ditulis ke kolom `LabExamination`; antrean membaca `FindingStatus` laporan.
   Satu laporan mewakili seluruh pemeriksaan PA pesanannya (`r52` 47.4).
4. Hasil Mikro tanpa `criticalEvaluatedAt` (disimpan sebelum `S5`) tidak menampilkan penanda isolat/baris,
   walau aturan yang berlaku sekarang cocok. Menilainya pada saat dibaca akan melanggar `INV-101`.
5. Kondisi yang tidak berlaku atau tidak dikenal memakai bunyi pertama `VAL-201`; matriks tidak memberi bunyi
   ketiga.
6. Kolom *Status* tabel 48.7 masih *Rencana*. Kontrak terkunci hash; penyegaran dicatat untuk pass blueprint
   berikutnya.

---

## 4. Dokumentasi endpoint

Tidak ada endpoint baru. Endpoint yang bertambah ruas:

| Method | Path | Ruas baru | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/lab-examinations/{id}/result` | Respons `isCritical`, `criticalSource`, `criticalEvaluatedAt` | `LabExaminationResult : Update` |
| `GET` | `/lab-examinations/{id}/result`, `/lab-examinations/by-order/{labOrderId}/results` | sama | `LabExamination : Read` |
| `GET`/`PUT` | `/lab-examinations/{id}/result/microbiology` | Pemeriksaan: tiga ruas di atas; `isolates[].isCritical`; `isolates[].susceptibilities[].isCritical` dinilai pada `criticalEvaluatedAt` | `LabExamination : Read` / `LabExaminationResult : Update` |
| `GET`/`PUT` | `/lab-orders/{labOrderId}/pathology-report` | Request `criticalConditionIds`; respons `criticalConditions[]` | `LabExamination : Read`/`Update` |
| `POST` | `/lab-orders/{labOrderId}/pathology-report/finalize` | `422` `VAL-201` | `LabExamination : Update` |
| `GET` | `/lab-worklists/validation-queue` | Butir `isCritical`; urutan kritis → cito → menunggu | `LabWorklist : Read` |

`criticalSource`: `None`, `ClinicalPathologyNumeric`, `ClinicalPathologyOption`, `MicrobiologyIsolate`,
`MicrobiologySusceptibility`.

Contoh simpan laporan PA:

```json
PUT …/lab-orders/{labOrderId}/pathology-report
{
  "findingStatus": "Critical",
  "criticalConditionIds": ["5d0c…"],
  "values": [{ "labPathologyParameterId": "e1a4…", "value": "Adenokarsinoma" }]
}
```

Potongan respons:

```json
{ "findingStatus": "Critical", "criticalConditions": [{ "id": "5d0c…", "code": "KEG-01", "name": "Keganasan tak terduga" }] }
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning (sama dengan baseline) | `PASS` | Build 2026-12-11 sesudah pemulihan mutasi |
| Harness `S117Harness` (xUnit + SQLite in-memory, scratchpad sesi; jalur service asli PK/Mikro/PA/antrean) | **29/29 lulus** | `PASS` | `dotnet test` 2026-12-11 |
| PK angka di luar batas **disetujui** (atas dan bawah) → kritis `ClinicalPathologyNumeric`; tersimpan; `criticalEvaluatedAt = resultEnteredAt` | Lulus | `PASS` | `PK_AngkaDiLuarBatasDisetujui_Kritis` |
| Sama dengan batas atau di dalam → `None` | Lulus | `PASS` | `PK_SamaDenganBatasAtauDiDalam_BukanKritis` |
| **`AC-412`** — kolom batas terisi + pengajuan belum disetujui (angka dan pilihan) → bukan kritis | Lulus | `PASS` | `PK_BatasBelumDisetujui_BukanKritis_AC412` |
| **`AC-413`** — persetujuan berlaku +1 jam: simpan sekarang bukan kritis; batas terbaca pada +1 jam 1 menit dan menandai | Lulus | `PASS` | `PK_PersetujuanTerjadwal…_AC413` |
| Persetujuan terbaru menang; angka desimal InvariantCulture (`8.25`) | Lulus | `PASS` | `PK_PersetujuanTerbaruMenang_…` |
| Pilihan kritis disetujui → `ClinicalPathologyOption`; pilihan lain `None` | Lulus | `PASS` | `PK_OpsiKritisDisetujui_Kritis` |
| Simpan ulang Draft menilai ulang; bentuk hasil dan lembar per order membaca penanda tersimpan walau batas berubah sesudahnya | Lulus | `PASS` | `PK_SimpanUlang_…` |
| **`INV-101`** — sudah dirilis: penilai menolak mengubah (`false`), jalur simpan `409`, penanda dan waktu penilaian tetap | Lulus | `PASS` | `PK_SudahDirilis_PenandaBeku_INV101` |
| Validasi gagal → penanda tidak tertulis | Lulus | `PASS` | `PK_Validasi_GagalTanpaMenulisPenanda` |
| **Konkurensi dan rollback PK** — token `Version` dinaikkan pihak lain → `409`; hasil dan penanda tidak tersimpan | Lulus | `PASS` | `PK_BentrokVersi_409_…` (interceptor) |
| **`AC-414`** — aturan *hanya kuman*, isolat tanpa uji kepekaan → `MicrobiologyIsolate`; isolat bertanda | Lulus | `PASS` | `MB_AturanHanyaKuman_…_AC414` |
| Aturan berantibiotik tanpa baris cocok (antibiotik lain; interpretasi lain) → `None` | Lulus | `PASS` | `MB_AturanAntibiotikTanpaBarisCocok_BukanKritis` |
| Baris cocok → `MicrobiologySusceptibility`; hanya baris itu bertanda, isolat tidak | Lulus | `PASS` | `MB_BarisCocok_…` |
| Aturan belum disetujui → bukan kritis; kultur steril → `None` dengan waktu penilaian | Lulus | `PASS` | `MB_AturanBelumDisetujui_…` |
| **Pembacaan pada `criticalEvaluatedAt`**: sesudah simpan aturan dipensiunkan dan aturan baru disetujui → penanda isolat/baris tetap seperti saat simpan | Lulus | `PASS` | `MB_PembacaanMemakaiWaktuPenilaian_…` |
| Hasil sebelum `S5` (tanpa waktu penilaian) → tanpa penanda | Lulus | `PASS` | `MB_HasilLamaTanpaWaktuPenilaian_TanpaPenanda` |
| **Rollback MB** — satu baris kembar ditolak → seluruh transaksi batal, nol isolat, penanda kosong | Lulus | `PASS` | `MB_BarisDitolak_…` |
| MB sudah dirilis → penilai menolak mengubah | Lulus | `PASS` | `MB_SudahDirilis_PenilaiMenolakMengubah` |
| PA *Kritis* + kondisi → tersimpan, id kembar dibuang, respons urut kode dengan `id`/`code`/`name`; `GET` sama | Lulus | `PASS` | `PA_KritisDenganKondisi_…` |
| PA ganti-utuh: dicabut soft delete dengan `DeleteBy` pelaku; ke *Normal* tanpa kondisi | Lulus | `PASS` | `PA_GantiUtuh_…` |
| **`VAL-201`** *Kritis* tanpa kondisi, daftar berisi → `422` lewat service dan controller; nol laporan tertulis | Lulus | `PASS` | `PA_KritisTanpaKondisi_DaftarBerisi_422` |
| `VAL-201` kondisi pada *Normal*/*Perlu Perhatian* → `422`, nol tulis | Lulus | `PASS` | `PA_KondisiPadaTemuanBukanKritis_…` |
| `VAL-201` kondisi terjadwal, diajukan, tak dikenal → `422` | Lulus | `PASS` | `PA_KondisiTidakBerlaku_…` |
| Daftar kondisi kosong → *Kritis* tanpa kondisi diterima dan dapat difinalkan (37.10 butir 6) | Lulus | `PASS` | `PA_DaftarKondisiKosong_…` |
| Final `VAL-201`: daftar menjadi tidak kosong sesudah simpan → `422`, `FinalizedAt` tetap kosong; sesudah kondisi dipilih → final | Lulus | `PASS` | `PA_Final_VAL201_KondisiMenjadiWajibSesudahSimpan` |
| Final `VAL-201`: kondisi tersimpan pada temuan bukan *Kritis* → `422` | Lulus | `PASS` | `PA_Final_VAL201_KondisiPadaTemuanBukanKritis` |
| **Antrean** — tujuh butir campuran PK + PA: kritis → cito → menunggu; `isCritical` per butir; halaman ukuran 2 berisi dua butir kritis, `totalData` 7 | Lulus | `PASS` | `Antrean_KritisLaluCitoLaluMenunggu_DanIsCritical` |
| Bentuk kontrak (JSON camelCase): `isCritical`, `criticalSource: "None"`, `criticalEvaluatedAt`; isolat `isCritical`; `criticalConditions: []`; antrean `isCritical`; request `CriticalConditionIds`; `{Id, Code, Name}` | Lulus | `PASS` | `Kontrak_RuasPenandaPadaRespons` |
| Keputusan murni (pilihan tidak peka huruf, batas kosong tidak menandai) | Lulus | `PASS` | `Keputusan_MurniPk_DanMb` |
| **Kontrol negatif kelompok 1:** M1 **penilai mengabaikan `ApprovedByUserId`** (wajib roadmap); M3 penanda isolat *hanya kuman* dicabut; M5 `VAL-201` saat simpan dicabut; M6 urutan kritis antrean dicabut | 7 gagal sesuai sasaran: `PK_BatasBelumDisetujui_AC412`; `MB_AturanHanyaKuman_AC414`, `MB_PembacaanMemakaiWaktuPenilaian`; tiga uji `PA_…_422`; `Antrean_…` | `PASS` | `mut117/mut.mjs g1` |
| **Kontrol negatif kelompok 2:** M2 penilai membaca kolom batas yang tidak disetujui; M4 penjaga *sudah dirilis* PK dicabut; M7 pembacaan MB memakai waktu baca; M8 `VAL-201` saat final dicabut | 7 gagal sesuai sasaran: `PK_BatasBelumDisetujui_AC412`, `PK_…AC413`, `PK_PersetujuanTerbaruMenang`; `PK_SudahDirilis_INV101`; `MB_PembacaanMemakaiWaktuPenilaian`; dua uji `PA_Final_VAL201_…` | `PASS` | `mut117/mut.mjs g2` |
| Pemulihan sesudah mutasi (tulis ulang dengan `mtime` baru, build ulang) | Nol sisa `MUT-`; S117 **29/29** | `PASS` | `grep` + `dotnet test` |
| Regresi `BE-LAB-114`, `BE-LAB-115`, `BE-LAB-116` | **17/17** / **34/34** / **26/26** | `PASS` | `S114Harness`, `S115Harness`, `S116Harness` |
| Pemanggil konstruktor service yang berubah di luar DI (`Tests/` dan source) | Tidak ada | `NOT APPLICABLE` | `grep` |
| Jalur tulis hasil lain yang melewati penilai | Tidak ada; hanya `SetResultAsync` PK dan Mikro yang menulis hasil | `PASS` | `grep` `ResultNumeric =`/`ResultOptionId =`/isolat |
| Startup backend, Swagger | Tidak dijalankan | `NOT RUN` | Startup ke devYoga menjalankan seeder izin (`BE-LAB-115`/`116`) yang menulis Role Access. Belum diizinkan |
| HTTP devYoga: simpan hasil kritis, laporan PA dengan kondisi, antrean | Tidak dijalankan | `NOT RUN` | Butuh izin tulis dan batas/aturan/kondisi yang disetujui dua akun berbeda (37.12) |

**Temuan saat pengujian, sudah diperbaiki:** pembacaan Mikro meneruskan `CriticalEvaluatedAt` apa adanya ke
`LoadRuleSetAtAsync`, yang mengubah `Kind` *Unspecified* menjadi UTC dengan anggapan waktu WIB. Pada SQLite
(harness) waktu itu bergeser 7 jam sehingga aturan yang berlaku saat simpan tampak belum berlaku. Npgsql tanpa
mode *legacy timestamp* membaca `timestamptz` sebagai UTC, jadi devYoga tidak terdampak; nilainya kini ditegaskan
`DateTimeKind.Utc` sebelum dipakai, karena kolom itu selalu ditulis dari `DateTime.UtcNow`. Kontrol M7
membuktikan uji pembacaan menangkap regresinya.

Uji manual: `NOT FEASIBLE` — layar penanda kritis dan pemilih kondisi PA belum ada (task frontend `MVP-20`).

---

## 5a. Verifikasi penutup 2026-12-15..16

Butir `NOT RUN` di atas ditutup dengan bukti berikut. Skrip ada di scratchpad sesi `907146007384` (`s5/`).

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`, `Seeders__ContinueOnFailure=true`) 2026-12-16 | `/health` `200`; satu-satunya seeder gagal `ProcurementContractMasterSeeder` (Pengadaan, bukan Lab) | `PASS` | `s5/be.log` |
| Swagger grup *04 - Health Services* 2026-12-16 | `PUT`/`GET …/lab-examinations/{id}/result`, `GET …/by-order/{labOrderId}/results`, `GET …/result/microbiology` membawa `isCritical`, `criticalSource`, `criticalEvaluatedAt` (MB juga `isolates[].isCritical`, `susceptibilities[].isCritical`); `PUT …/pathology-report` menerima `criticalConditionIds`, `GET` membawa `criticalConditions`; `GET /lab-worklists/validation-queue` membawa `isCritical` | `PASS` | `s5/swag.cjs` atas `swagger-hs.json` |
| HTTP devYoga PK 2026-12-15 (UAT layar S5, akun analis + Kepala Instalasi, `LAB-RSMMC-000002`) | Kalium 7,2 terhadap batas kritis yang disetujui dan berlaku 15 Des → `isCritical: true`; Antrean Validasi menaruh yang kritis lebih dulu | `PASS` | `backend-roadmap.md` 6az.5; `FE-LAB-68` |
| HTTP devYoga MB 2026-12-15 (`LAB-RSMMC-000035`) | `PUT …/result/microbiology` menandai baris Ampicillin R kritis menurut aturan uji; isolat tidak (aturan berantibiotik); antrean MB kritis lebih dulu | `PASS` | `FE-LAB-68` |
| HTTP devYoga PA 2026-12-15 (`LAB-RSMMC-000036`) | `PUT …/pathology-report` tingkat Kritis tanpa kondisi `422` `VAL-201`; dengan `UJI-UAT-68` `200` + `criticalConditions[]` | `PASS` | `FE-LAB-68` |
| Index unik kondisi PA pada laporan di PostgreSQL devYoga (uji kering `ROLLBACK` 2026-12-16) | Kondisi ganda pada satu laporan ditolak `23505` `IX_LabPathologyReportCriticalCondition_…`; nol perubahan tersimpan | `PASS` | `s5/bentrok.mjs`; `BE-LAB-113` 4a |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `LabCriticalFlagEvaluator` dipanggil saat simpan PK dan MB; `LoadCriticalBoundsAtAsync` | Terpenuhi | `PK_*`, `MB_*`; kontrol M1/M2 |
| Penanda dibekukan sesudah rilis | Terpenuhi (dua penjaga) | `PK_SudahDirilis_…`, `MB_SudahDirilis_…`; kontrol M4 |
| Respons hasil membawa ruas penanda | Terpenuhi, kecuali `criticalEvent?` (`BE-LAB-118`, delta 1) | `Kontrak_…` |
| MB per isolat dan per baris dinilai pada `CriticalEvaluatedAt` | Terpenuhi | `MB_PembacaanMemakaiWaktuPenilaian_…`; kontrol M7 |
| Laporan PA `criticalConditionIds` + `VAL-201` | Terpenuhi pada simpan dan final | `PA_*`; kontrol M5/M8 |
| Antrean `isCritical` dan urutan kritis → cito → menunggu | Terpenuhi | `Antrean_…`; kontrol M6 |
| Verifikasi roadmap: di luar batas disetujui; belum disetujui; pilihan kritis; isolat *hanya kuman*; berantibiotik tanpa baris cocok; tidak berubah sesudah rilis walau batas berubah | Terpenuhi | Bagian 5 |
| Kontrol negatif wajib: penilai yang mengabaikan `ApprovedByUserId` tertangkap | Terpenuhi | M1 (pembaca) dan M2 (kolom batas) |
| `AC-403` (pelaporan kritis PA — bagian pilihan kondisi) | Terpenuhi pada sisi pilihan dan `VAL-201`. Kejadian kritis saat rilis = `BE-LAB-118` | `PA_*` |
| `AC-412`, `AC-413` (hasil), `AC-414` | Terpenuhi | Bagian 5 |
| DoD: laporan `BE-LAB-117.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Penanda kritis hanya menyala bila batas kritis PK, aturan MB, atau kondisi PA **sudah disetujui** dan berlaku. Di devYoga, batas kritis lama belum punya riwayat persetujuan (`BE-LAB-114`) dan aturan MB lama masih `Submitted` (`BE-LAB-116`), jadi sesudah versi ini berjalan hasil baru tetap `None` sampai keduanya disetujui. Ini perilaku yang diputuskan (`LAB-DEC-334`), bukan kerusakan |
| Masalah yang diketahui | Antrean menempatkan laporan PA berdasar tingkat temuan, bukan kondisi terpilih; laporan *Kritis* tanpa kondisi (daftar kosong) tetap naik sebagai kritis — sesuai 48.7 |
| Risiko tersisa | Belum ada bukti HTTP di PostgreSQL; perilaku `Kind` waktu dibuktikan lewat analisis (Npgsql tanpa mode legacy) dan dikunci di kode. Kejadian kritis, penerima, dan `VAL-202` belum ada sampai `BE-LAB-118` |
| Perubahan sampingan | Komentar batas di `LabExaminationService.SetResultAsync` dan ringkasan kelas `LabMicrobiologyResultService` diperbarui karena tidak lagi benar. Mutasi kontrol negatif sudah dipulihkan. Selain itu `NONE` |
| Interupsi | Konteks percakapan diringkas sekali di tengah pekerjaan. Dilanjutkan dari working tree terverifikasi (penilai, PK, MB, PA sudah terpasang), tanpa penyuntingan ganda |
| Langkah berikutnya | `BE-LAB-118`: kejadian kritis saat rilis, penentu penerima, `criticalEvent?`/`criticalEvents[]`, penjaga penyelesaian order `VAL-202`. Bila diizinkan: startup backend dan uji HTTP dua akun di devYoga (setujui batas/aturan/kondisi, simpan hasil kritis, cek antrean) |

Status Git di akhir pekerjaan (termasuk working tree `BE-LAB-114`..`116` yang belum di-commit):

```text
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabMicrobiologyCriticalRuleController.cs
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyCriticalRuleDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyResultDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyReportDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabWorklistDtos.cs
 M Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyCriticalRuleService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabWorklistService.cs
 M Program.cs
 M docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md
 M docs/module-blueprints/laboratorium/roadmap/traceability.md
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyCriticalConditionController.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyCriticalConditionDtos.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalFlagEvaluator.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabPathologyCriticalConditionService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-115.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-116.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-117.md
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` |
| Keberlakuan | `NEW CODE` (`LabCriticalFlagEvaluator`, `LabPathologyReportCriticalConditionResponse`) + `TOUCHED LEGACY` (`LabExaminationService`, `LabMicrobiologyResultService`, `LabPathologyReportService`, `LabWorklistService`, DTO hasil/laporan/antrean, `Program.cs`) |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik), `QBE-SVC-001` (logika di service, controller tanpa context), `QBE-API-001` (`ApiResponse<T>`, `PagedResult<T>`, `409`/`422`), `QBE-VAL-001` (`VAL-201`), `QBE-DTO-001` (entity tidak diekspos), `QBE-LOG-001` (isi di teks pesan), `QBE-TXN-001` (penanda ditulis di unit kerja/transaksi simpan hasil; validasi sebelum tulis) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DB-*` — tanpa entity, configuration, atau migration baru. `QBE-PERM-*` — tanpa action atau izin baru. `QBE-CODE-*` — tanpa kode yang dibangkitkan |
| Pengecualian | Tidak ada |
