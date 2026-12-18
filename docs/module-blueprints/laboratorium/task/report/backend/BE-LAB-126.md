# Laporan Perubahan Backend — `BE-LAB-126`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-126` |
| Judul | Ajukan, tarik, daftar *Koreksi Menunggu*, rincian, riwayat per order, dan ruas `correction` |
| Slice | `S6-1` koreksi ganti nilai sesudah rilis — gelombang `MVP-21c` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ba.5 |
| Trace | `FR-26.2`, `FR-26.11` (bagian backend), `FR-26.13`; `LAB-DEC-340`, `345`, `348`, `178`, `179`, `082`; `02-backend-architecture.md` 38.5 (*Ajukan* langkah 1–11), 38.10 butir 8, 10, 12, 38.11, 38.12; `INV-102`, `INV-103`, `INV-105` |
| Contract version | `LAB-API-v1` `r55` 50.2 (enam dari delapan endpoint; `approve`/`reject` milik `BE-LAB-127`), 50.3, 50.4, 50.6 baris pertama; `LAB-VAL-v1` `r26` `VAL-205`..`211`, `VAL-214`, `VAL-216`, `VAL-217`, `VAL-222` — seluruhnya **`approved` 2026-12-16** (manifest rev 161) |
| Dependency | `BE-LAB-124` ✅, `BE-LAB-125` ✅ — keduanya Selesai 2026-12-17 |
| Klasifikasi | `HIGH RISK` — skor 7: berkas diperiksa ±35 (2), berkas diubah 9 (1), logika tinggi: urutan pemeriksaan 11 langkah + balapan index unik (2), enam endpoint baru dan tiga respons diperluas (1), tanpa migration (0), kewenangan klinis dipakai ulang (1), satu repository (0). Risiko roadmap **Sedang** (kolom sensitif) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab dan laporan ini. Wewenang: *"BE-LAB-126 … sudah siap dikerjakan. kerjakan"* (pemilik modul, 2026-12-17). Tanpa migration, tanpa eksekusi database, tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + working tree (termasuk `BE-LAB-122`..`125`) |
| Tanggal | 2026-12-17 – 2026-12-18 |
| Status | ✅ **Selesai** 2026-12-18 — build lulus, nol warning pada berkas yang disentuh; harness 29/29; dua mutasi kontrol negatif tertangkap (4 gagal tepat sasaran) dan uji ulang 29/29; regresi S117 29/29, S118 24/24, S119 32/32, S120 18/18, S4e 19/19, S124 30/30, S125 24/24 |

---

## 1. Masalah yang diselesaikan

Sesudah `BE-LAB-124` (aktivasi per disiplin) dan `BE-LAB-125` (codec isi hasil), pemegang kode `LAB-VAL-*` belum bisa
**mengajukan** koreksi atas hasil yang sudah dirilis. Pemegang `LAB-REL-*` juga belum punya **daftar** pengajuan yang
menunggu. Task ini menyediakan sisi pengajuan: ajukan, tarik, daftar, rincian, riwayat per order, dan ringkasan
`correction` pada respons hasil. Keputusan setujui/tolak tetap milik `BE-LAB-127`.

**Contoh alur (samaran, `r55` 50.1).** Kalium *Rina Kartika* (RM-UJI-0041) dirilis 7,2 padahal seharusnya 4,2.

| Langkah | Panggilan | Hasil |
| --- | --- | --- |
| Layar hasil PK | `GET lab-examinations/{id}/result-form` | `correction = { currentVersionNumber: 1, isCorrected: false, resultVersion: 6, canSubmit: true }` |
| Ajukan | `POST lab-result-corrections` `{ labExaminationId, expectedResultVersion: 6, reasonId, content: { schema: 1, clinicalPathology: { resultNumeric: 4.2 } } }` | `201`, status `Submitted`, nilai di hasil **tetap 7,2**, nol baris versi |
| Ajukan lagi | sama | `409` `CorrectionAlreadyOpen` — *"Hasil ini sudah punya pengajuan koreksi yang belum diputuskan."* |
| Daftar | `GET lab-result-corrections` | Satu baris `Submitted` tanpa nilai: nomor order, pasien, nama pemeriksaan, alasan, pengaju, lama menunggu |
| Tarik | `POST lab-result-corrections/{id}/withdraw` `{ version: 1 }` | `200`, status `Withdrawn`; hasil boleh diajukan lagi |

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** |
| Branch | `yoga` — tanpa switch |
| Keberlakuan | `NEW CODE` (service, controller, DTO koreksi) dan `TOUCHED LEGACY` (tiga GET hasil diberi ruas `correction`: parameter `[FromServices]`, tanpa mengubah konstruktor atau perilaku lama) |
| QBE yang berlaku | `QBE-NAM-001`/`002` (prefix `Lab`, berkas = kelas), `QBE-MOD-001` (penempatan modul), `QBE-SVC-001` (controller tanpa `DbContext`; orkestrasi di service), `QBE-API-001` (rute `api/v1/health-services/laboratory-management/…`, `ApiResponse`, kode status mapan), `QBE-PERM-001` (`[AccessController]` + `AccessPermission` per action), `QBE-VAL-001` (urutan 38.5, invarian `INV-102`/`103`/`105`), `QBE-TXN-001` (satu `SaveChangesAsync` per tulis; index unik dan token `Version` → `409`), `QBE-DTO-001` (respons lewat DTO; entity tidak diekspos), `QBE-PAGE-001` (daftar berhalaman, cari, urut), `QBE-OPT-001` (`filters/metadata` dikonsumsi `FE-LAB-76`/`79`), `QBE-LOG-001`/`QBE-AUD-001` (audit ajukan/tarik beraktor, tanpa isi sensitif). Tidak berlaku: `QBE-CODE-*` (tidak ada nomor bisnis baru), `QBE-DB-*`/`QBE-ENT-*` (tanpa skema baru) |
| Sumber tata kelola | `AGENTS.md`, `CLAUDE.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, `rules/backend/` suite Skill — terbaca |

## 3. Rancangan

### 3.1 Urutan pemeriksaan *Ajukan* (38.5 langkah 1–11)

| # | Pemeriksaan | Gagal |
| --- | --- | --- |
| 1 | Tepat satu sasaran (`labExaminationId` **atau** `labPathologyReportId`); isi ada; tepat satu bagian isi | `422` `VAL-209` |
| 2 | Sasaran ada; **disiplin diturunkan dari sasaran** (`LabOrder.Discipline ?? Procedure.LabDiscipline`; laporan = PA), bukan dari body; bagian isi cocok disiplin; pemeriksaan PA ditolak (dikoreksi lewat laporan) | `404`; `422` `VAL-209` |
| 3 | Disiplin aktif (`LabResultCorrectionSettingService.IsActiveAsync`) | `409` `CorrectionNotActivated` `VAL-205`, nol baris |
| 4 | Sudah dirilis (`ReleasedAt`) | `409` `ResultNotReleased` `VAL-206` |
| 5 | Kode `LAB-VAL-*` disiplin itu (`LabClinicalPrivilegeResolver`, `Validation`) | `403` `VAL-211`; gagal baca `503` |
| 6 | Alasan aktif; catatan wajib bila `RequiresNote`; catatan ≤ 500 | `422` `VAL-208` |
| 7 | `expectedResultVersion` = `Version` sasaran | `409` `StaleVersion` `VAL-217` |
| 8 | `LabResultContentCodec.ValidateAsync` (aturan isi asal) | `422` `VAL-209` |
| 9 | Isi berbeda dari isi berlaku (`AreEqual`) | `422` `VAL-210` |
| 10 | Belum ada pengajuan *Submitted* atas sasaran itu | `409` `CorrectionAlreadyOpen` `VAL-207` |
| 11 | Tulis: jabatan pengaju, `BaseVersionNumber` (versi berlaku atau 1), `ProposedContentSnapshot = Serialize(WithoutServerFields(isi))`, snapshot nama alasan | `DbUpdateException` 23505 (index unik `INV-103`) → `409` `VAL-207` |

Hasil, status pesanan, dan versi hasil **tidak** disentuh pengajuan. Log audit hanya memuat id, disiplin, nomor versi,
kode alasan, dan pelaku.

### 3.2 Tarik

Urutan: `404` → bukan *Submitted* `409` `CorrectionAlreadyDecided` (`VAL-214`) → token `version` basi `409`
`StaleVersion` (`VAL-217`) → bukan pengaju `403` (`VAL-216`) → catatan > 500 `422`. Sukses: `Withdrawn`,
`DecidedByUserId` = pengaju, `DecidedAt`, `DecisionNote`, `Version + 1`. `DbUpdateConcurrencyException` → `409`
`StaleVersion`.

### 3.3 Daftar, rincian, riwayat, ringkasan

| Bacaan | Isi |
| --- | --- |
| `GET /` | Bawaan `Submitted`, paling lama di atas (`ProposedAt` naik, lalu `Id`). Penyaring disiplin, status (`All` atau satu status), cari (nomor order, nama pasien, No. RM), rentang `proposedFrom`/`proposedTo`, urutan, halaman 1–100. **Proyeksi hanya kolom tidak sensitif** — `ProposedContentSnapshot`, `ReasonNote`, `DecisionNote`, `SelfApprovalExceptionNote` tidak pernah dibaca (38.11) |
| `GET /{id}` | `currentContent` (potret codec dari sasaran) dan `proposedContent` (snapshot, diperkaya satuan, label pilihan, nama kuman/antibiotik); catatan; data keputusan; `allowedActions` dan `approveBlockedReason` (3.4) |
| `GET /by-order/{labOrderId}` | Per hasil yang sudah dirilis atau pernah dikoreksi: `versions[]` (isi diperkaya) dan `corrections[]`; PA diwakili laporannya |
| `correction` pada GET hasil | `LabResultCorrectionSummary` pada `result-form`, `result-sheet` per order, hasil MB, laporan PA. Satu pembacaan untuk seluruh baris lembar per order. Gagal baca kewenangan **tidak** menggagalkan GET; menjadi `submitBlockedReason` |

Sebab `canSubmit = false`, urutan pertama yang kena: tanpa izin `LabResultCorrection : Submit` → disiplin tidak dikenal →
belum dirilis → sudah ada pengajuan terbuka → disiplin nonaktif → pesan resolver kewenangan (termasuk gagal baca).

### 3.4 `allowedActions` pada rincian

| Aksi | Syarat |
| --- | --- |
| `Withdraw` | Izin `Submit` dan pengguna = pengaju |
| `Reject` | Izin `Approve` (satu aksi izin untuk setujui dan tolak), kode `LAB-REL-*` disiplin itu, pengguna ≠ pengaju |
| `Approve` | Izin `Approve`, kode `LAB-REL-*`, disiplin aktif, dan **bukan** pengaju PA. Pengaju PK/MB tetap mendapat `Approve` dengan `selfApprovalRequiresReason = true` (alasan pengecualian empat mata, `BE-LAB-123`) |

Bila kode `LAB-REL-*` tidak ada atau gagal dibaca, `Approve`/`Reject` tidak muncul dan `approveBlockedReason` berisi pesan
resolver. Urutan keluaran tetap `Approve`, `Reject`, `Withdraw`.

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`roadmap/backend-roadmap.md` 6ba.5; `contracts/api-contract.md` 50; `contracts/validation-matrix.md` 28;
`02-backend-architecture.md` 38; `erd/data-dictionary.md` 27.1; `testing/acceptance-test-matrix.md` `T-S6-*`; laporan
`BE-LAB-124`, `BE-LAB-125`; model `LabResultCorrectionRequest`, `LabResultVersion`, `LabResultCorrectionReason`,
`LabFourEyesExceptionReason`; `LabResultCorrectionSettingService`/`Controller`, `LabResultContentCodec`,
`LabClinicalPrivilegeResolver`, `LabCriticalEventService`/`Controller` (pola daftar), `LabFilterMetadataFactory`,
`LabSafetyProposalRules`, `AccessPermissionService`, `LoggerService`; controller hasil PK/MB/PA; `Program.cs`.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultCorrectionService.cs` (baru) | Service 3.1–3.4 |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabResultCorrectionController.cs` (baru) | Enam endpoint (bagian 5); pemetaan galat ke kode status |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabResultCorrectionDtos.cs` (baru) | Permintaan, respons daftar/rincian/riwayat/metadata, `LabResultCorrectionSummary` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultCorrectionExceptions.cs` | `LabResultCorrectionForbiddenException` (`403`) |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs`, `LabMicrobiologyResultDtos.cs`, `LabPathologyReportDtos.cs` | Ruas `Correction` (`LabResultCorrectionSummary?`) |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabExaminationController.cs` | `GetResultForm`, `GetResultSheetByOrder`, `GetMicrobiologyResult` mengisi `correction` (parameter `[FromServices]`; konstruktor tetap) |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyReportController.cs` | `GetReport` mengisi `correction` (kosong bila laporan belum ada) |
| `Program.cs` | `AddScoped<LabResultCorrectionService>()` |

### 4.3 Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| **`resultVersion`** ditambahkan ke `LabResultCorrectionSummary` | Respons laporan PA tidak membawa token `Version`, padahal pengajuan wajib mengirim `expectedResultVersion` (`VAL-217`). Ruas aditif; untuk PK/MB sama dengan `version` respons |
| **`disciplineName`** ditambahkan ke butir daftar | Label disiplin dari `LabFilterMetadataFactory`, agar layar tidak menerjemahkan enum sendiri |
| Pesan `VAL-211` = pesan resolver (*"Anda belum ditunjuk sebagai pemegang kewenangan validasi {disiplin}…"* beserta sebabnya) | Satu sumber pesan kewenangan dengan validasi/rilis; bunyi tetap kontrak tidak menyebut sebab |
| `discipline` bukan angka pada kueri → `400` (model binding); angka tak dikenal → `422` `VAL-222` | Perilaku standar ASP.NET untuk enum angka (enum Lab dikirim sebagai angka) |
| `VAL-222` berpesan per sebab (status, disiplin, ukuran halaman, rentang) | Kontrak memberi satu kode tanpa bunyi per sebab |
| Langkah 1 dipecah: jumlah sasaran dan jumlah bagian **sebelum** `404`; kecocokan bagian dengan disiplin **sesudah** sasaran terbaca | Disiplin hanya bisa diketahui dari sasaran |
| Urutan sebab `canSubmit = false` seperti 3.3 | Kontrak tidak menetapkan urutan |
| `by-order` memuat hasil yang dirilis **atau** pernah dikoreksi | Hasil yang belum pernah dirilis tidak punya riwayat koreksi |
| Tarik mengisi `DecidedByUserId` = pengaju | `data-dictionary.md` 27.1: pemutus = pelaku perubahan status |

### 4.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Enam endpoint baru; tiga GET hasil dan GET laporan PA mendapat ruas aditif `correction` |
| Database | Tanpa migration, tanpa eksekusi database. Skema dari `BE-LAB-122` (index unik `INV-103`, token `Version`) |
| Keamanan/Auth | `[Authorize]` di kelas; `AccessPermission` per action (tabel bagian 5); kewenangan klinis tetap diperiksa di service. Daftar tanpa nilai dan tanpa kolom sensitif; respons `403`/`409` hanya membawa pesan dan `code` |
| Aktivasi | Tidak ada disiplin yang diaktifkan (`INV-110` — menunggu `BE-LAB-128`) |

## 5. Dokumentasi endpoint

Rute dasar `api/v1/health-services/laboratory-management/lab-result-corrections`, tag Swagger
*Health Services / Laboratory Management / Lab Result Correction*, `[AccessController]` `LabResultCorrection` urutan 33.
Action tanpa `<summary>`; keterangan perilaku pada `<summary>` properti DTO.

| Method | Rute | Izin | Sukses | Galat |
| --- | --- | --- | --- | --- |
| GET | `filters/metadata` | `LabResultCorrection : Read` | `200` | `401`/`403` |
| GET | `/` | `LabResultCorrection : Read` | `200` berhalaman | `422` `VAL-222` |
| GET | `{id}` | `LabResultCorrection : Read` | `200` | `404`, `503` |
| GET | `by-order/{labOrderId}` | `LabExamination : Read` | `200` | `404` |
| POST | `/` | `LabResultCorrection : Submit` | `201` | `403`, `404`, `409` + `code`, `422`, `503` |
| POST | `{id}/withdraw` | `LabResultCorrection : Submit` | `200` | `403`, `404`, `409` + `code`, `422` |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (`-p:RunAnalyzers=False`) | 0 error; nol warning pada berkas yang disentuh | `PASS` | Log build harness |
| Harness `S126` (SQLite di memori, data samaran, index unik ditegakkan) | **29/29 lulus** | `PASS` | 6.1 |
| Kontrol negatif — M1 dan M2 sekaligus | **4 gagal / 25 lulus**, tepat uji yang dituju | `PASS` | 6.2 |
| Source dipulihkan (`cmp` identik) + build + uji ulang | **29/29 lulus** | `PASS` | 6.2 |
| Regresi harness yang memakai jalur hasil, rilis, aktivasi, dan codec | S117 29/29, S118 24/24, S119 32/32, S120 18/18, S4e 19/19, S124 30/30, S125 24/24 | `PASS` | 6.3 |

**Tidak dijalankan:**

- **Backend lokal, Swagger, dan devYoga.** Pemanggilan controller sungguhan (kode status, atribut, rute) diuji di
  harness. Startup lokal butuh devYoga dan seeder izin; tidak diminta pada task ini. Izin `LabResultCorrection : Read/
  Submit/Approve` sudah ditanam seeder `BE-LAB-122`; pemetaan ke jabatan lewat *Role Access* dilakukan saat UAT `FE-LAB-76`.
- **Balapan di PostgreSQL.** Index unik tersaring ditegakkan di harness (`TegakkanKunciUnikAsync`, 2 index terpasang);
  pengenalan `23505` memakai `LabSafetyProposalRules.IsUniqueViolation` yang sudah diuji di PostgreSQL devYoga
  2026-12-16 (`BE-LAB-115`..`119`).

### 6.1 Harness `S126`

| Uji | Membuktikan |
| --- | --- |
| `Ajukan_PK_berhasil_tanpa_menyentuh_hasil_dan_tanpa_baris_versi` | `201`, `Submitted`, snapshot tanpa ruas server, jabatan pengaju, `BaseVersionNumber = 1`; nilai dan `Version` hasil tetap; nol `LabResultVersion` (`AC-425`) |
| `Ajukan_PA_berhasil_sesudah_hanya_PA_diaktifkan_sedangkan_PK_409` | Aktivasi per disiplin; PA lewat laporan |
| `Ajukan_MB_berhasil_disiplin_tersimpan_dari_sasaran` | Disiplin dari sasaran |
| `Ajukan_belum_dirilis_409_VAL206` | `VAL-206`, nol baris |
| `Ajukan_tanpa_kode_LAB_VAL_403_VAL211_dan_tanpa_profil` | `VAL-211` untuk analis tanpa kode dan pengguna tanpa profil; nol baris |
| `Ajukan_kewenangan_tak_terbaca_503_nol_tersimpan` | Resolver gagal → `503` (pencegat SQL `WfpClinicalPrivilege`) |
| `Ajukan_alasan_VAL208` | Alasan kosong/nonaktif, catatan wajib, catatan > 500 |
| `Ajukan_token_basi_409_VAL217` | Token basi PK dan PA |
| `Ajukan_isi_sama_422_VAL210_dan_isi_tak_sah_422_VAL209` | `4,2 = 4,20` ditolak; isi melanggar aturan asal → pesan asal |
| `Ajukan_sasaran_dan_bentuk_isi_422_VAL209_serta_404` | Nol/dua sasaran, isi kosong, dua bagian, bagian salah, pemeriksaan PA, sasaran tak ada |
| `Disiplin_diturunkan_dari_sasaran_bukan_dari_body` | Isi MB untuk pemeriksaan PK (hanya MB aktif) → `422` bagian salah, bukan diterima |
| `Pengajuan_kedua_409_VAL207_lalu_boleh_lagi_sesudah_ditarik` | `VAL-207`; sesudah ditarik boleh diajukan ulang |
| `Balapan_dua_pengajuan_index_unik_menjadi_409_VAL207` | Pengajuan lain disisipkan tepat sebelum simpan → index unik → `409` `VAL-207`, satu baris |
| `Tarik_bukan_pengaju_403_token_409_berhasil_lalu_sudah_diputus_409` | `VAL-216`, `VAL-217`, sukses (`Version + 1`, pemutus = pengaju), `VAL-214` |
| `Rincian_tombol_menurut_izin_kode_rilis_aktivasi_dan_peran` | Matriks `allowedActions` 3.4, termasuk PA swa-setuju dan kode `LAB-REL-*` hilang |
| `Daftar_bawaan_Submitted_paling_lama_di_atas_dan_penyaring` | Bawaan, urutan, penyaring disiplin/status/cari/rentang/urut, `waitingMinutes` |
| `Daftar_penyaring_tak_sah_422_VAL222` | Empat sebab `VAL-222` |
| `Daftar_tanpa_nilai_dan_tanpa_kolom_sensitif` | SQL daftar tidak memuat keempat kolom sensitif; JSON daftar tanpa nilai dan catatan |
| `Data_laporan_kelak_terkueri_per_DecidedAt_dan_disiplin_tanpa_log` | `T-S6-21`: rentang `DecidedAt` + disiplin memuat seluruh isian `LAB-DEC-348` |
| `Ringkasan_canSubmit_dan_sebabnya` | Setiap sebab 3.3 berhuruf; `resultVersion` |
| `Ringkasan_laporan_PA_null_bila_belum_ada_dan_terisi_bila_ada` | Ringkasan PA |
| `Riwayat_per_order_versi_dan_pengajuan`, `Riwayat_per_order_PA_diwakili_laporan` | `by-order` |
| `Metadata_alasan_aktif_saja_berurutan` | `reasonOptions[]`, `exceptionReasonOptions[]` aktif dan berurutan |
| `Log_audit_tanpa_nilai_nama_pasien_nama_pemeriksaan_maupun_catatan` | `T-S6-20` bagian ajukan/tarik |
| `Controller_rute_tag_dan_izin_per_action` | Rute, tag, urutan action (`filters/metadata` pertama), izin per action, tanpa `AllowAnonymous` |
| `Controller_kode_status_201_403_404_409_422_503` | Pemetaan galat controller, `409` membawa `code` |
| `Respons_hasil_MB_dan_PA_membawa_correction`, `Respons_hasil_PK_lembar_per_order_membawa_correction` | Ruas `correction` pada GET hasil |

### 6.2 Kontrol negatif

Dua mutasi dipasang bersamaan di `LabResultCorrectionService.cs`:

- **M1:** disiplin pemeriksaan dibaca dari bagian isi body (`microbiology` → MB, `pathology` → PA, selain itu PK), bukan
  dari sasaran.
- **M2:** proyeksi daftar menyambung `ProposedContentSnapshot` ke `ReasonName`.

| Uji yang gagal | Mutasi | Bunyi kegagalan |
| --- | --- | --- |
| `Disiplin_diturunkan_dari_sasaran_bukan_dari_body` | M1 | Diharapkan `422`, didapat `409` *Koreksi hasil Mikrobiologi belum diaktifkan* |
| `Ajukan_sasaran_dan_bentuk_isi_422_VAL209_serta_404` | M1 | Sama |
| `Daftar_tanpa_nilai_dan_tanpa_kolom_sensitif` | M2 | SQL daftar memuat `ProposedContentSnapshot` |
| `Daftar_bawaan_Submitted_paling_lama_di_atas_dan_penyaring` | M2 | `reasonName` berisi JSON isi usulan |

Uji lain tetap lulus (25). Berkas dipulihkan dari cadangan dengan mtime baru, dibandingkan byte per byte (`cmp` sama),
lalu dibangun dan diuji ulang: 29/29. DLL hasil build pemulihan bertanggal sesudah pemulihan source.

### 6.3 Regresi

Salinan harness lama dijalankan dari scratchpad sesi ini terhadap build sesudah pemulihan (S117..S4e dari salinan
`BE-LAB-125`, S124/S125 dari scratchpad sesi `BE-LAB-125`).

| Harness | Jalur yang tercakup | Hasil |
| --- | --- | --- |
| S117 | Simpan hasil PK/MB/PA dan `LabPathologyReportController` (konstruktor tetap) | 29/29 |
| S118 | Rilis PK/MB dan laporan PA | 24/24 |
| S119 | Pelaporan kejadian kritis | 32/32 |
| S120 | Pekerja eskalasi | 18/18 |
| S4e | Validasi dan rilis laporan PA | 19/19 |
| S124 | Aktivasi koreksi per disiplin (`IsActiveAsync` dipakai service ini) | 30/30 |
| S125 | Codec isi hasil (dipakai service ini) | 24/24 |

Angkanya sama dengan baseline yang tercatat di laporan `BE-LAB-124` dan `BE-LAB-125`.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-425` — pengajuan lengkap; hasil tidak berubah sebelum diputus | Terpenuhi (sisi ajukan) | 6.1 baris pertama |
| `AC-427` — penolakan saat disiplin nonaktif, nol baris | Terpenuhi | 6.1 baris PA/PK |
| `AC-421` — daftar *Koreksi Menunggu* | Terpenuhi (sisi backend) | 6.1 baris daftar |
| `AC-424` — data dapat dikueri (`T-S6-21`) | Terpenuhi | 6.1 baris `DecidedAt` |
| Verifikasi 6ba.5 — urutan 38.5 *Ajukan*, tarik, daftar, `canSubmit` beralasan, log audit tanpa nilai | Terpenuhi | 6.1 |
| Kontrol negatif 6ba.5 — disiplin dari body dan daftar memuat snapshot | Terpenuhi | 6.2 |
| DoD — laporan `BE-LAB-126.md` | Terpenuhi | Dokumen ini |

## 8. Catatan untuk task berikutnya

- **`BE-LAB-127` (setujui/tolak):** aksi izin `LabResultCorrection : Approve` sudah ditanam seeder `BE-LAB-122` dan
  dipakai `allowedActions` untuk `Approve` dan `Reject`; `FillAllowedActionsAsync` sudah memeriksa `LAB-REL-*`,
  swa-setuju PA, dan aktivasi. Pakai `PathologySelfApprovalMessage`
  dan konstanta kode `409` yang ada. Token pengajuan = `Version` (tarik sudah menaikkannya).
- **`BE-LAB-130` (penjaga penyelesaian):** pengajuan terbuka dibaca seperti `OpenRequestExistsAsync`
  (`RequestStatus = Submitted`).
- **`BE-LAB-133` (kartu Beranda):** hitungan bisa memakai kueri dasar `ReadQueueAsync` (bawaan `Submitted`) per disiplin.
- **`FE-LAB-76`:** token pengajuan = `correction.resultVersion`; `correction.submitBlockedReason` siap ditampilkan.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NU1902`/`NU1903` `SixLabors.ImageSharp` — sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Sedang. Endpoint belum dipanggil lewat HTTP nyata (Swagger/`401`/devYoga); `Approve`/`Reject` baru bermakna sesudah `BE-LAB-127` |
| Perubahan sampingan | Harness, log, dan skrip di scratchpad sesi (`S126Harness`, `bak126`, `reg126`, `build*.log`, `s126-*.log`, `tunggu-build.sh`) |
| Interupsi | Konteks percakapan diringkas di tengah build pertama; dilanjutkan dari working tree terverifikasi. Build pertama gagal karena nama enum (`LabPrivilegeKind.Validation`), lalu dua kegagalan harness sendiri (konstanta `internal` codec tak terlihat; atribut izin dibaca lewat properti). Sesi CRM menjalankan `dotnet test` saat build mutasi akan dimulai; build saya menunggu lewat skrip tunggu-senggang |
| Langkah berikutnya | `BE-LAB-127`, `BE-LAB-130`, `BE-LAB-133` — siap dikerjakan |

### 9.1 Status Git

Branch `yoga`, HEAD `ba0e9b75`; tidak ada stage, commit, atau push. Berkas milik task ini:

- Diubah (`M`): `LabExaminationController.cs`, `LabPathologyReportController.cs`, `LabExaminationResultDtos.cs`,
  `LabMicrobiologyResultDtos.cs`, `LabPathologyReportDtos.cs`, `Program.cs` (satu pendaftaran DI), serta `roadmap/backend-roadmap.md` dan `roadmap/traceability.md` (status task).
- Baru (`??`): `LabResultCorrectionService.cs`, `LabResultCorrectionController.cs`, `LabResultCorrectionDtos.cs`, dan
  laporan ini. `LabResultCorrectionExceptions.cs` juga `??` (dibuat `BE-LAB-122`); task ini menambah satu kelas di dalamnya.

Perubahan `BE-LAB-122`..`125` dan sesi lain tetap di working tree dan tidak disentuh task ini.
