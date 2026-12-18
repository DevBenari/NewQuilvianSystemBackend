# Laporan Perubahan Backend — `BE-LAB-122`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-122` |
| Judul | Skema `S6-1`, enum, izin, seeder, dan migration `AddLabResultCorrection` |
| Slice | `S6-1` koreksi ganti nilai sesudah rilis — gelombang `MVP-21a` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ba.1 |
| Trace | `FR-26.12` (bagian izin), `FR-26.13` (index kueri); `LAB-DEC-348`, `350`; `02-backend-architecture.md` 38.4, 38.6–38.8, 38.10 butir 1, 2, 3, 14, 15 |
| Contract version | `erd/data-dictionary.md` bagian 27; `LAB-PERM-v1` rev 23 bagian 25; `LAB-API-v1` `r55` 50.3 (`ContentSchemaVersion = 1`) — seluruhnya **`approved` 2026-12-16** (manifest rev 161) |
| Dependency | Kontrak `approved` — terpenuhi; izin membuat migration dan izin menerapkannya — **keduanya diberikan** 2026-12-17 |
| Klasifikasi | `HEAVY` — skor 10: berkas diperiksa > 20 (2), berkas diubah > 8 (2), logika sedang (1), kontrak API tidak berubah (0), migration (2), keamanan berkaitan lewat izin (1), workflow terbatas (1), satu repository (0); ditambah satu tingkat tidak dinaikkan karena hanya skema |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab, migration, dan laporan ini. Migration **dibuat** dan **diterapkan** ke devYoga atas izin pemilik modul 2026-12-17 (*"lanjut kerjakan BE-LAB-122 beserta migration-nya"*, jawaban atas pertanyaan izin membuat **dan** menerapkan). Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + working tree |
| Tanggal | 2026-12-17 |
| Status | ✅ **Selesai** 2026-12-17 — build lulus, harness 14/14, kontrol negatif tertangkap, migration diterapkan ke devYoga sesudah uji kering `ROLLBACK` (riwayat 469 → 470) |

---

## 1. Masalah yang diselesaikan

Sesudah hasil laboratorium dirilis, belum ada cara resmi untuk membetulkan nilai yang salah, misalnya salah ketik
Kalium 42 yang seharusnya 4,2. Slice `S6-1` membuat jalur **koreksi ganti nilai**: satu orang mengajukan isi pengganti,
orang kedua menyetujui, lalu hasil berganti versi tanpa menghapus versi lamanya.

Agar jalur itu bisa dibangun, database butuh tempat untuk:

- **pengajuan koreksi** beserta isi usulannya, alasannya, pengaju, dan pemutusnya;
- **versi hasil beku** — salinan isi hasil per versi, supaya *"hasil sebelum dikoreksi"* tetap bisa dibaca;
- **aktivasi per disiplin** — koreksi PK, PA, dan MB dinyalakan sendiri-sendiri;
- **notifikasi koreksi** kepada dokter pemesan dan DPJP bila versi barunya tidak kritis;
- **penanda versi pada kejadian kritis** — kejadian kritis kini dikunci per (sumber, versi hasil), bukan per sumber saja.

Task ini hanya membuat **skemanya** beserta hak akses bawaannya. Belum ada endpoint maupun service yang memakai
tabel-tabel ini; semuanya dikerjakan `BE-LAB-123`..`133`. Karena itu **tidak ada perubahan perilaku** yang terlihat
pengguna hari ini.

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** (`MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 32 dan riwayat 2026-09-02) |
| Branch | `yoga` — branch kerja modul Lab yang dipakai seluruh gelombang sebelumnya; tidak ada switch |
| Keberlakuan | `NEW CODE` untuk 4 tabel baru dan seeder; `TOUCHED LEGACY` untuk `LabCriticalEvent` dan `LabPatientResultVersion` (kolom + index) |
| QBE yang berlaku | `QBE-ENT-001` (mewarisi `IdentityModel`), `QBE-ENT-002` (Guid, nullability sesuai kamus data), `QBE-NAM-001/002/004` (tanpa `Trx*`; entity = berkas = configuration = tabel tunggal PascalCase di `public`; `DbSet` jamak), `QBE-CFG-001` (`IEntityTypeConfiguration` dengan key, index, relasi), `QBE-MOD-001` (penempatan di `Areas/HealthServices/LaboratoryManagement` dan `Repositories/Configurations/HealthServices/LaboratoryManagement`), `QBE-ENUM-001` (enum milik modul, disimpan `int`), `QBE-PERM-001` (resource/aksi izin), `QBE-AUD-001` (kolom jejak lewat `IdentityModel`, terpisah dari logging) |
| Sumber tata kelola | `AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, dan `rules/backend/` suite Skill — seluruhnya terbaca |

## 3. Proses bisnis yang disiapkan skema ini

Urutan kerja yang kelak dijalankan `BE-LAB-124`..`133` di atas tabel ini:

1. **Kepala Instalasi mengaktifkan koreksi untuk satu disiplin.** Satu baris `LabResultCorrectionActivation` per
   perubahan. PK dan MB **hanya bisa** diaktifkan dengan centang *teken klinis `LAB-SIGN-002` sudah ada* — database
   sendiri menolaknya bila centang kosong. Tanpa baris sama sekali = nonaktif. Hari ini **nol baris**: ketiga
   disiplin nonaktif.
2. **Pemegang kode `LAB-VAL-*` mengajukan koreksi** atas hasil yang sudah dirilis. Satu baris
   `LabResultCorrectionRequest` berstatus *Submitted* dengan isi usulan utuh (JSON skema 1). **Paling banyak satu
   pengajuan terbuka** per pemeriksaan atau laporan PA. Pengajuan yang sudah ditolak, ditarik, atau disetujui tidak
   menghalangi pengajuan berikutnya.
3. **Pemegang kode `LAB-REL-*` menyetujui atau menolak.** Bila menyetujui:
   - versi 1 (isi rilis pertama) disalin ke `LabResultVersion` bila belum ada, lalu ditandai *Superseded*;
   - versi baru dicatat sebagai *Current* — **tepat satu versi berlaku** per hasil;
   - kejadian kritis lama yang belum dilaporkan ditutup *digantikan koreksi*; bila versi baru kritis, kejadian baru
     dibuka untuk versi itu.
4. **Bila versi baru tidak kritis,** notifikasi koreksi dicatat di `LabResultCorrectionNotificationAttempt` — satu
   per akun dokter penerima, dengan kunci anti-ganda.

**Jalur tidak normal yang sudah dijaga database:**

| Keadaan | Penjaga |
| --- | --- |
| Dua orang mengajukan koreksi bersamaan untuk hasil yang sama | Index unik tersaring *pengajuan terbuka* — yang kedua ditolak |
| Persetujuan rangkap (pengaju sendiri) tanpa alasan pengecualian | CHECK `CK_LabResultCorrectionRequest_SelfApproval` |
| Dua versi berlaku sekaligus, atau nomor versi kembar | Index unik `CurrentPer*` dan `*_Number` |
| Versi 2 tanpa pengajuan, atau versi 1 berasal dari pengajuan | CHECK `CK_LabResultVersion_Origin` |
| Kejadian kritis ganda untuk versi yang sama | Index unik `(sumber, ResultVersionNumber)` |
| Kejadian ditutup *digantikan* tanpa pengajuan penutupnya | CHECK `CK_LabCriticalEvent_Superseded` |
| Koreksi PK/MB diaktifkan tanpa teken klinis | CHECK `CK_LabResultCorrectionActivation_SignOff` |

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`roadmap/backend-roadmap.md` 6ba; `erd/data-dictionary.md` 27; `02-backend-architecture.md` 38.4–38.10;
`contracts/permission-audit-matrix.md` 25; `contracts/api-contract.md` 50 (nilai enum); `AGENTS.md`;
`BACKEND_ENGINEERING_CONTRACT.md`; registry; `rules/backend/` (TASK, DATABASE, REVIEW, CLASSIFICATION, REPORT);
model dan configuration pembanding `LabCriticalEvent`, `LabCriticalNotificationAttempt`, `LabPatientDeliveryActivation`,
`LabPatientResultVersion`, `LabResultCorrectionReason`; `LaboratoryEnums.cs`; `LabCriticalEventPermissionSeeder.cs`;
`Program.cs` (urutan seeder); `ApplicationDbContext.cs`; `IdentityModel.cs`; model `Sys*`.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Models/LabResultCorrectionRequest.cs` (baru) | Akar `AGG-LAB-06` — 29 kolom sesuai kamus data 27.1 |
| `Areas/HealthServices/LaboratoryManagement/Models/LabResultVersion.cs` (baru) | Versi hasil beku — kamus data 27.2 |
| `Areas/HealthServices/LaboratoryManagement/Models/LabResultCorrectionActivation.cs` (baru) | Aktivasi per disiplin berhistori — kamus data 27.3 |
| `Areas/HealthServices/LaboratoryManagement/Models/LabResultCorrectionNotificationAttempt.cs` (baru) | Notifikasi koreksi tidak kritis — kamus data 27.4 |
| `Repositories/Configurations/HealthServices/LaboratoryManagement/LabResultCorrection*Configuration.cs`, `LabResultVersionConfiguration.cs` (4 baru) | Index, CHECK, FK `Restrict`, nilai bawaan |
| `Areas/HealthServices/LaboratoryManagement/Models/LabCriticalEvent.cs` + configuration | +`ResultVersionNumber` (bawaan 1), `SupersededAt`, `SupersededByCorrectionRequestId`; index unik per sumber **diganti** per (sumber, versi); CHECK `CK_LabCriticalEvent_Superseded` |
| `Areas/HealthServices/LaboratoryManagement/Models/LabPatientResultVersion.cs` + configuration | +`LabResultCorrectionRequestId` (FK `Restrict`) |
| `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` | Baru `LabResultVersionStatus` (`Current = 1`, `Superseded = 2`), `LabResultVersionOrigin` (`FirstRelease = 1`, `Correction = 2`); `LabCriticalNotificationOutcome` +`Superseded = 5` |
| `Repositories/ApplicationDbContext.cs` | 4 `DbSet`: `LabResultCorrectionRequests`, `LabResultVersions`, `LabResultCorrectionActivations`, `LabResultCorrectionNotificationAttempts` |
| `Areas/HealthServices/LaboratoryManagement/Seeders/LabResultCorrectionPermissionSeeder.cs` (baru) | Lima aksi sasaran — pemetaan pada 4.4 |
| `Program.cs` | Seeder didaftarkan tepat sesudah `LabCriticalEventPermissionSeeder` (artinya sesudah `AccessMenuSeeder`) |
| `Migrations/20261217023600_AddLabResultCorrection.cs` + `.Designer.cs` (baru), `Migrations/ApplicationDbContextModelSnapshot.cs` | Migration tunggal — bagian 4.5 |

### 4.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `NOT APPLICABLE` — nol endpoint, nol DTO. Nilai enum `Superseded = 5` baru akan muncul di respons sesudah `BE-LAB-128` menulisnya |
| Database | 4 tabel baru, 4 kolom pada 2 tabel lama, 2 index unik diganti. **Diterapkan ke devYoga** 2026-12-17 (riwayat 470) |
| Keamanan/Auth | Dua resource izin baru (`LabResultCorrection` : `Read`/`Submit`/`Approve`; `LabResultCorrectionSetting` : `Read`/`Update`) lewat seeder. `Approve` **tidak pernah** diberikan kepada pemegang `Validate` saja |

### 4.4 Seeder `LabResultCorrectionPermissionSeeder`

Pola `LabCriticalEventPermissionSeeder`: sekali jalan per aksi; aksi yang pernah punya kebijakan, termasuk yang sudah
dicabut admin, tidak disentuh lagi; tidak mencabut apa pun. Pemetaan `LAB-PERM-v1` 25.4:

| Aksi sasaran | Disalin dari pemegang |
| --- | --- |
| `LabResultCorrection : Read` | `LabExaminationResult : Validate` **atau** `: Release` |
| `LabResultCorrection : Submit` | `LabExaminationResult : Validate` |
| `LabResultCorrection : Approve` | `LabExaminationResult : Release` |
| `LabResultCorrectionSetting : Read` / `Update` | `LabPatientDeliverySetting : Read` / `Update` |

Aksi sasaran baru terdaftar oleh `AccessMenuSeeder` sesudah endpointnya ada (`BE-LAB-124`, `126`, `127`). **Sampai
saat itu seeder ini tidak melakukan apa pun** — dibuktikan uji *"sebelum endpoint ada"*.

**Contoh.** Jabatan *Dokter Penanggung Jawab Laboratorium* memegang `LabExaminationResult : Release` → menerima
`LabResultCorrection : Read` dan `: Approve`. Jabatan *Analis* yang hanya memegang `LabExaminationResult : Update`
tidak menerima apa pun yang baru.

### 4.5 Migration `20261217023600_AddLabResultCorrection`

`Up` dibangkitkan EF dan **hanya menyentuh tabel Lab** (ditambah FK ke `MstDoctor`). Urutannya: `DROP` dua index
unik lama per sumber → tambah kolom → buat empat tabel → `CREATE` index pengganti per (sumber, versi) → CHECK → FK.
Seluruhnya dalam satu transaksi, sehingga jendela tanpa index unik tidak terlihat dari luar. **Nol pengisian data**
selain nilai bawaan: kejadian kritis lama terisi `ResultVersionNumber = 1`; versi dokumen lama
`LabResultCorrectionRequestId = null`; nol baris aktivasi (38.6).

`Down` membuang tabel dan kolom baru lalu memasang ulang index lama. **`Down` akan gagal** bila sudah ada dua kejadian
kritis untuk satu sumber (artinya koreksi kritis pernah disetujui) — sesudah go-live, mundur = rilis kode perbaikan,
bukan `Down` (38.7).

**Snapshot model.** Diff snapshot terlihat besar (908 baris tambah, 306 hapus) karena EF menyusun ulang urutan enam
blok entity CRM (`CrmEmailAttempt`, `CrmJobCheckpoint`, `CrmStatusHistory`, `CrmSurvey*`) yang pada snapshot
sebelumnya tidak berurutan baku. Isinya identik — tidak ada satu pun operasi CRM di migration ini.

Index tambahan yang dibangkitkan konvensi FK EF (di luar daftar kamus data, tanpa mengubah arti):
`IX_LabResultCorrectionRequest_ReasonId`, `_SelfApprovalExceptionReasonId`, `IX_LabResultVersion_LabResultCorrectionRequestId`,
`IX_LabResultCorrectionNotificationAttempt_RecipientDoctorId`, `IX_LabCriticalEvent_SupersededByCorrectionRequestId`,
`IX_LabPatientResultVersion_LabResultCorrectionRequestId`.

## 5. Dokumentasi endpoint

`NOT APPLICABLE` — task ini tidak membuat maupun mengubah endpoint.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (`-p:RunAnalyzers=False`) | 0 error | `PASS` | Log build sesi |
| Isi migration | Seluruh operasi di tabel Lab; skrip SQL idempoten hanya memuat `20261217023600_AddLabResultCorrection` | `PASS` | Tinjauan `Up`/`Down`; `up.sql` 388 baris, `down.sql` 112 baris |
| Harness xUnit (SQLite, `EnsureCreated`) — 11 uji skema + 3 uji seeder | **14/14 lulus** | `PASS` | Bagian 6.1 |
| Kontrol negatif (dua mutasi source sekaligus) | Tepat dua uji yang dituju gagal, 12 lainnya lulus | `PASS` | Bagian 6.2 |
| Source dipulihkan + build + uji ulang | **14/14 lulus**, `EXIT 0` | `PASS` | Bagian 6.2 |
| Preflight baca-saja devYoga | Bagian 6.3 | `PASS` | — |
| Uji kering `BEGIN` → `Up` → periksa → `Down` → `ROLLBACK` | Bagian 6.3 | `PASS` | — |
| Penerapan (`COMMIT`) + verifikasi baca-saja | Bagian 6.3 | `PASS` | — |

Uji manual: `NOT APPLICABLE` — tidak ada endpoint atau layar.

### 6.1 Harness

Harness ada di scratchpad sesi (`S122Harness`), memakai pola `TestDatabase` S5. Karena harness SQLite **mencabut**
keunikan setiap index unik tersaring, setiap uji bentrok memanggil `TegakkanKunciUnikAsync` yang memasang ulang index
itu **persis dari metadata model** (kolom dan saringan sama). Tanpa itu uji bentrok akan lulus sia-sia.

| Uji | Membuktikan |
| --- | --- |
| Pengajuan terbuka kedua untuk pemeriksaan sama ditolak; pemeriksaan lain tidak terhalang | `INV-103`, `AC-421` |
| Pengajuan baru diterima sesudah ditolak, ditarik, atau disetujui | Saringan `"RequestStatus" = 1` |
| Pengajuan terbuka kedua untuk laporan PA sama ditolak | `INV-103` sisi PA |
| Rangkap tanpa alasan pengecualian ditolak; dengan alasan diterima | `LAB-DEC-346` |
| Satu versi berlaku per sasaran; nomor versi kembar ditolak (PK dan PA) | `INV-107`, `AC-425` |
| Asal versi dijaga (3 bentuk salah ditolak, 1 benar diterima) | CHECK `Origin` |
| Kejadian kritis versi 1 ganda ditolak; versi 1 dan 2 diterima (PK dan PA) | `INV-110`, `AC-418` |
| `ResultVersionNumber` bawaan 1 di model dan database; `SupersededAt` dan pengajuannya wajib berpasangan | 38.6, CHECK `Superseded` |
| Database baru nol baris aktivasi; PK/MB tanpa teken ditolak; PA tanpa teken diterima | `AC-427`, `LAB-DEC-350` |
| Satu notifikasi per akun penerima; kunci dedup unik; baris tanpa akun boleh berulang | Pola `INV-96` |
| Nama dan kolom index sesuai kamus data; index lama per sumber sudah diganti | `AC-424` |
| Seeder: pemetaan lima aksi; `Approve` tidak sampai ke pemegang `Validate`; jabatan tanpa sumber tidak menerima apa pun | `LAB-PERM-v1` 25.4 |
| Seeder: start kedua nol tambahan; pencabutan admin tidak dipulihkan | Sekali jalan |
| Seeder: sebelum endpoint ada, nol efek | Urutan sesudah `AccessMenuSeeder` |

### 6.2 Kontrol negatif

Dua mutasi dipasang bersamaan pada source aplikasi, lalu build dan uji dijalankan:

| Mutasi | Uji yang wajib gagal | Hasil |
| --- | --- | --- |
| Saringan `"RequestStatus" = 1` dibuang dari `IX_LabResultCorrectionRequest_OpenPerExamination` | *Pengajuan kedua sesudah ditolak/ditarik/disetujui diterima* | **Gagal** (`Assert.True` → `False`) — tertangkap |
| Seeder memberi `Approve` kepada pemegang `Validate` | *Pemegang sumber menerima aksi baru sesuai pemetaan* | **Gagal** (`DoesNotContain` — `LabResultCorrection:Approve` ditemukan) — tertangkap |

Dua belas uji lainnya tetap lulus. Kedua berkas dipulihkan dari cadangan dengan `writeFileSync` + `utimes` (mtime baru),
dibandingkan byte-per-byte (`cmp` sama), lalu build dan uji ulang dijalankan.

### 6.3 Database devYoga (`QuilvianNewDevYoga`, PostgreSQL 15.15)

| Tahap | Hasil |
| --- | --- |
| Preflight baca-saja (`BEGIN READ ONLY`) | Riwayat 469; tabel baru belum ada; 8 tabel rujukan ada; kedua index lama yang akan di-`DROP` ada; nol sumber dengan > 1 kejadian; nol sesi lain aktif |
| Migration modul lain yang tertunda (dicatat, **tidak** ikut diterapkan) | 9: `20261109110000`..`20261109150000` (5 HR), `20261204020000`, `20261204030000` (Procurement), `20261210060000_RemoveMedicalEquipmentAndUsageTables`, `20261216031855_AddCrmFoundationComplaintSurvey` |
| Uji kering | `before` 469 → `after-up` 470, 4 tabel, 4 kolom → `after-down` 469 → `after-rollback` 469. Tanda tangan md5 data lama **identik** di keempat tahap (`LabCriticalEvent` 7 baris, `LabPatientResultVersion` 2 baris). Sesudah naik: 7 kejadian lama `ResultVersionNumber = 1`, 2 versi dokumen `LabResultCorrectionRequestId` kosong. Sesudah turun: index lama per sumber terpasang kembali |
| Penerapan 2026-12-17 (`BEGIN` → `Up` → `COMMIT`, skrip idempoten migration tunggal) | `committed` riwayat **470**; data lama identik |
| Verifikasi baca-saja sesudah penerapan | `20261217023600_AddLabResultCorrection` tercatat; 10 index unik tersaring baru sesuai kamus data (definisi `pg_indexes` cocok kata per kata); 6 CHECK baru + `CK_LabCriticalEvent_OneSource` tetap; 13 FK baru seluruhnya `RESTRICT`; index lama `IX_LabCriticalEvent_LabExaminationId` / `_LabPathologyReportId` sudah tidak ada |

**Tidak dijalankan:** bentrok index unik **di PostgreSQL** (sisipan uji dalam transaksi `ROLLBACK`) — penegakannya
dibuktikan lewat harness dengan index yang dipasang ulang persis dari model, dan definisinya di PostgreSQL dibaca
langsung dari `pg_indexes`. Seeder pada start backend nyata — tidak ada efek sampai endpoint `BE-LAB-124`/`126`/`127`
ada.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-421` bagian skema — satu pengajuan terbuka | Terpenuhi | Harness 6.1 baris 1–3; index di devYoga |
| `AC-425` — satu versi berlaku | Terpenuhi | Harness 6.1 baris 5 |
| `AC-418` — kejadian per versi | Terpenuhi | Harness 6.1 baris 7; index di devYoga |
| `AC-427` — nol baris aktivasi = nonaktif | Terpenuhi (bagian skema) | Harness 6.1 baris 9; devYoga nol baris. Pembacaan *nonaktif* oleh service: `BE-LAB-124` |
| `AC-424` — index kueri | Terpenuhi | `IX_LabResultCorrectionRequest_Queue`, `_Decided`, `_LabOrderId` di model dan devYoga |
| Kontrol negatif tertangkap | Terpenuhi | 6.2 |
| DoD — laporan ini; riwayat migration devYoga dicatat | Terpenuhi | Riwayat 470 (6.3) |

## 8. Delta terhadap kontrak dan catatan untuk task berikutnya

- **Lokasi seeder.** Kontrak menulis `Seeders/LabResultCorrectionPermissionSeeder.cs`; seeder pembanding yang ada
  tinggal di `Areas/HealthServices/LaboratoryManagement/Seeders/`, jadi seeder baru mengikuti lokasi itu.
- **Kolom pelaku tanpa FK.** Kamus data 27 tidak menetapkan FK untuk `ProposedByUserId`, `DecidedByUserId`,
  `ApprovedByUserId`, `ChangedByUserId`, jabatan, maupun penunjukan — semuanya tanpa FK (`REG-ACTOR-FK`).
  `LabPatientDeliveryActivation` memang ber-FK ke `AspNetUsers`, tetapi kamus data 27.3 tidak memintanya.
- **Enum khusus respons belum ditambahkan:** `LabCriticalEventState.SupersededByCorrection` dan
  `LabResultCorrectionDecisionAction`. Keduanya tidak disimpan, kontrak tidak menetapkan angkanya, dan pembuatnya
  adalah `BE-LAB-128` dan `BE-LAB-126`.
- **`LabCriticalEventOpener` belum mengisi `ResultVersionNumber`** — kejadian baru tetap bernilai 1 lewat bawaan
  sampai `BE-LAB-128` membuka kejadian versi koreksi.
- **`LabResultVersion` ↔ pengajuan memakai relasi banyak-ke-satu** (index FK biasa, bukan unik). Satu pengajuan
  melahirkan satu versi dijaga service `BE-LAB-127`.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NU1902`/`NU1903` `SixLabors.ImageSharp` 3.1.11 — sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | `Down` gagal bila sudah ada dua kejadian untuk satu sumber (38.7). Tidak satu disiplin pun boleh diaktifkan — juga di devYoga, kecuali harness — sebelum `BE-LAB-128` selesai (`INV-110`) |
| Perubahan sampingan | Snapshot model: urutan enam blok CRM berpindah (isi sama). Dua berkas mutasi dipulihkan dan dicocokkan byte-per-byte |
| Interupsi | Build bertabrakan dengan build sesi CRM dua kali. Atas instruksi pemilik modul, build dijalankan bergantian; pada tabrakan kedua compiler server bersama (37 GB) dan build CRM yang macet dihentikan atas izin pemilik modul, lalu build diulang. Sesi agen sempat terputus sekali saat build pertama; build itu ternyata selesai (0 error) dan pekerjaan dilanjutkan dari working tree |
| Status Git | Bagian 9.1 |
| Langkah berikutnya | `BE-LAB-123` (`LabFourEyesExceptionPolicy` diangkat), `BE-LAB-124` (aktivasi), `BE-LAB-125` (penyandi isi hasil) — ketiganya kini terbuka |

### 9.1 Status Git

Branch `yoga`, HEAD `ba0e9b75`; tidak ada stage, commit, atau push. Berkas milik task ini:

- Diubah (`M`): `LaboratoryEnums.cs`, `LabCriticalEvent.cs`, `LabPatientResultVersion.cs`,
  `LabCriticalEventConfiguration.cs`, `LabPatientResultVersionConfiguration.cs`, `ApplicationDbContext.cs`,
  `Program.cs`, `Migrations/ApplicationDbContextModelSnapshot.cs`, serta `roadmap/backend-roadmap.md` dan
  `roadmap/traceability.md` (status task).
- Baru (`??`): empat model, empat configuration, `LabResultCorrectionPermissionSeeder.cs`, migration
  `20261217023600_AddLabResultCorrection` (+ `.Designer.cs`), dan laporan ini.

Working tree juga memuat perubahan **sesi lain** yang tidak disentuh task ini: berkas `CustomerRelationshipManagement`,
`Tests/QuilvianSystemBackend.CrmTests`, dokumen `crm-membership`, serta dokumen blueprint Lab dari pass blueprint
`S6-1` (manifest rev 162 dan kontrak).
