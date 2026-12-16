# Laporan Perubahan Backend — `BE-CRM-103`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-103` |
| Judul | Master Data: kategori pengaduan, target tingkat, pengaturan |
| Slice | `MVP-5`, `EPIC CRM-15`, `CRM-23` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-103` |
| Trace | `FR-CRM-165`, `FR-CRM-241`; `G-05`, `G-06`; `CRM-ASM-007`; `CRM-DEC-059`; `DSN-CRM-17`; `VAL-38`, `VAL-64`, `VAL-17` (409); `NFR-017` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Corporate / Customer Relationship Management / Master Data"; `02-backend-architecture.md` 24.1; kamus data `MstCrmSetting` |
| Dependency | `BE-CRM-102` ✅ |
| Klasifikasi | `MEDIUM`: tujuh endpoint baru di modul baru, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/MasterData/` (Controllers, Services, DTOs), `Shared/Controllers`, `Shared/Services/CrmRequestExceptions.cs`, registrasi DI modul, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit (termasuk `BE-CRM-100` s.d. `102`) |
| Tanggal | 2026-12-16 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-103" (2026-12-16) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `MasterData` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE`. Berkas lama tidak disentuh; entity master dari `BE-CRM-101` dipakai apa adanya |
| QBE ID yang berlaku | Controller tipis tanpa `ApplicationDbContext` langsung (logika di `CrmMasterDataService`), `[AccessController]` + `[AccessAction]` + `[AccessPermission]` pada setiap endpoint, larangan generic repository, tanpa `SortOrder` generik |
| QBE ID tidak berlaku | `QBE-ENT-001`/`CFG-001`/`MOD-002` (tidak ada entity baru), `QBE-CODE-006` (tidak ada nomor dokumen), migration |
| Drift SHA | BE `120cceed` = SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tidak ada perubahan skema). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Pengaduan dan survei `MVP-5` bergantung pada data master yang bisa diatur rumah sakit sendiri: kategori pengaduan, target selesai per tingkat (Hijau/Kuning/Merah), dan pengaturan CRM. Pengaturan itu meliputi batas tanggapan awal, jendela kirim survei, ambang NPS/IKM rendah, kalender kerja, dan daftar kata klinis. Sebelum task ini nilainya hanya bisa diisi seeder `BE-CRM-101`. Halaman pengaturan juga perlu memperingatkan data yang membuat fitur CRM diam-diam tidak bekerja (`DSN-CRM-17`), misalnya unit layanan yang belum dipetakan ke departemen sehingga kedatangannya tidak muncul di tablet survei.

## 2. Proses bisnis

1. Pengelola CRM (izin `CrmMasterData : Read`) membuka master data dan melihat kategori, target tingkat, dan pengaturan beserta peringatannya.
2. Pengelola dengan izin `CrmMasterData : Update` menambah kategori atau mengubah nama, keterangan, dan status aktifnya. Kode kategori tidak bisa diubah sesudah dibuat.
3. Pengelola mengubah target satu tingkat, misalnya Kuning 3 → 5 hari kerja. Target baru dipakai pengaduan yang diterima sesudahnya. Pengaduan yang sudah ada tetap memakai `ResolutionDueAt` miliknya.
4. Pengelola mengubah pengaturan. Nilai di luar rentang kamus data ditolak 400 `VAL-64` dengan pesan per isian. Bila orang lain lebih dulu menyimpan, simpanan ditolak 409 dan layar diminta memuat ulang.
5. Setiap perubahan tercatat di log audit beserta nilai sebelum dan sesudahnya.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` grup Master Data (`contracts/api-contract.md` baris 236–254), `contracts/validation-matrix.md` (`VAL-38`, `VAL-64`), kamus data `MstCrmSetting`, `02-backend-architecture.md` 24.1.
- Entity `MstCrmComplaintCategory`, `MstCrmComplaintLevelTarget`, `MstCrmSetting` dan `CrmMasterDataSeeder` (`BE-CRM-101`); `CrmWorkingDayCalculator` (`BE-CRM-102`).
- `MstServiceUnit.OrganizationUnitId` → `MstOrganizationUnit.DepartmentId` (pemetaan unit), `MstWorkCalendar`, `SmtpEmailOptions`.
- `AccessPermissionAttribute`, `PermissionRegistryValidator`, `OpticalPermissionRegistryTests` (pola uji registri), `LoggerService.AuditAsync`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `MasterData/Controllers/CrmMasterDataController.cs` | Tujuh endpoint di `api/v1/corporate/customer-relationship-management/master-data`. `[AccessController("CORPORATE_CRM_MASTER_DATA", …, ControllerName = "CrmMasterData")]`. Tiga `GET` dijaga `CrmMasterData : Read`; satu `POST` dan tiga `PUT` dijaga `CrmMasterData : Update`. Tanpa `<summary>` aksi |
| `MasterData/Services/CrmMasterDataService.cs` | Kategori: daftar urut nama (`includeInactive`), tambah (kode `^[A-Z0-9_-]{1,20}$`, ganda → 409, juga saat bentrok serentak di index unik), ubah (kode tetap). Target tingkat: nama ≤ 30, warna `#RRGGBB`, 1–8760 jam atau 1–260 hari kerja, `RowVersion` → 409. Pengaturan: bawaan bila belum ada baris, rentang `VAL-64`, jendela kirim mulai < akhir, daftar kata klinis dirapikan dan ≤ 1000 karakter, kalender wajib aktif, `RowVersion` → 409. Peringatan data. Audit `LoggerService` dengan isi perubahan di teks pesan |
| `MasterData/DTOs/CrmMasterDataDtos.cs` | `CrmComplaintCategoryResponse`, `UpsertCrmComplaintCategoryRequest`, `CrmComplaintLevelTargetResponse`, `UpdateCrmComplaintLevelTargetRequest`, `CrmSettingResponse` (`IsSaved`, `WorkCalendarName`, `RowVersion`, `Warnings`), `CrmDataWarningResponse` (`Code`, `Message`, `Count`), `UpdateCrmSettingRequest` |
| `Shared/Controllers/CrmControllerBase.cs` | Membungkus hasil ke `ApiResponse<T>`. Galat validasi → 400 dengan `{ code, errors[] }`, tidak ditemukan → 404, konflik → 409 |
| `Shared/Services/CrmRequestExceptions.cs` | `CrmValidationException` (kode + daftar `CrmFieldError`), `CrmNotFoundException` |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `CrmMasterDataService` didaftarkan `AddScoped` |
| `Tests/QuilvianSystemBackend.CrmTests/Be103MasterDataTests.cs` | 25 uji (12 fakta + 13 kasus rentang `VAL-64`) |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-103` ✅ |
| `task/report/backend/BE-CRM-103.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

- API: tujuh endpoint grup Master Data dari kontrak `v4` sekarang tersedia. Jenis kegiatan kampanye (`/campaign-activity-types`, `MVP-7`) tetap milik `BE-CRM-150`.
- Database: tidak ada perubahan skema, tidak ada migration. Endpoint baru bekerja di basis data yang sudah menerapkan `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`, **belum diterapkan** ke devYoga maupun dev).
- Keamanan: semua endpoint `[Authorize]` + `[AccessPermission]`. Respons tidak memuat data pasien. Pemindai `AT-75` tetap lulus dengan DTO baru. Log audit mencatat pelaku dari konteks HTTP dan isi perubahan di teks pesan, tanpa objek payload.

## 4. Dokumentasi endpoint

Base path: `api/v1/corporate/customer-relationship-management/master-data`. Tag Swagger: `Corporate / Customer Relationship Management / Master Data`.

| Method | Path | Izin | Body / query | Respons sukses | Galat |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/complaint-categories` | `Read` | `includeInactive` (bawaan `false`) | `ApiResponse<List<CrmComplaintCategoryResponse>>` | 403 |
| `POST` | `/complaint-categories` | `Update` | `UpsertCrmComplaintCategoryRequest` | `ApiResponse<CrmComplaintCategoryResponse>` | 400, 403, 409 (kode ganda) |
| `PUT` | `/complaint-categories/{id}` | `Update` | `UpsertCrmComplaintCategoryRequest` (kode boleh kosong; bila diisi harus sama) | sama | 400, 403, 404 |
| `GET` | `/complaint-level-targets` | `Read` | — | `ApiResponse<List<CrmComplaintLevelTargetResponse>>` | 403 |
| `PUT` | `/complaint-level-targets/{level}` | `Update` | `UpdateCrmComplaintLevelTargetRequest` (`ExpectedRowVersion` wajib) | `ApiResponse<CrmComplaintLevelTargetResponse>` | 400, 403, 404, 409 |
| `GET` | `/settings` | `Read` | — | `ApiResponse<CrmSettingResponse>` | 403 |
| `PUT` | `/settings` | `Update` | `UpdateCrmSettingRequest` (`ExpectedRowVersion` wajib bila baris sudah ada) | `ApiResponse<CrmSettingResponse>` | 400, 403, 409 |

`{level}` menerima `Green`/`Yellow`/`Red` atau `1`/`2`/`3`. Galat 400 berbentuk `ApiResponse` dengan `message` = pesan isian pertama dan `errors = { code: "VAL-64", errors: [{ field, message }] }`.

Rentang pengaturan (`VAL-64`, kamus data `MstCrmSetting`):

| Isian | Rentang |
| --- | --- |
| `InitialResponseHours` | 1–168 jam |
| `ComplaintDueSoonHours` | 1–72 jam |
| `SurveyLinkValidityDays` | 1–30 hari |
| `SurveySendDelayMinutes` | 0–1440 menit |
| `SurveySendWindowStart` < `SurveySendWindowEnd` | — |
| `LowNpsMax` | 0–10 |
| `LowIkmItemMax` | 1–4 |
| `MembershipExpiryReminderDays` | 1–90 hari |
| `LeadUncontactedDays` | 1–30 hari |
| `PostDischargeCallDay` | 1–30 hari |
| `CampaignEmailBatchSize` | 1–500 |
| `ClinicalKeywordBlocklist` | dipisah koma, dipotong spasi, tanpa ganda, ≤ 1000 karakter |
| `WorkCalendarId` | kosong (pakai kalender bawaan) atau kalender kerja aktif |

Peringatan data di `CrmSettingResponse.Warnings`:

| Kode | Kapan |
| --- | --- |
| `CONFIGURED_CALENDAR_INACTIVE` | Kalender pilihan sudah nonaktif; target memakai kalender bawaan |
| `DEFAULT_CALENDAR_MISSING` | Tidak ada kalender yang dapat dipakai; target hanya mengecualikan Sabtu-Minggu |
| `SERVICE_UNIT_WITHOUT_DEPARTMENT` | Unit layanan aktif tanpa `OrganizationUnitId`, atau unit organisasinya nonaktif atau tanpa departemen. `Count` = jumlahnya, pesan diawali angka yang sama |
| `EMAIL_DISABLED` | `Smtp:Enabled = false`; undangan survei dan email kampanye tidak dikirim |

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` (ikut membangun proyek utama) | PASS, 0 error, tidak ada warning di berkas CRM, 3 menit 40 detik |
| `dotnet test Tests/QuilvianSystemBackend.CrmTests` | **60/60 PASS** (35 uji `BE-CRM-101`/`102` + 25 uji baru, termasuk `AT-75`) |
| Kontrol negatif: izin `PUT /settings` diturunkan ke `Read`, dan syarat unit organisasi aktif dibuang dari hitungan peringatan | 2 uji gagal (kriteria 3 refleksi izin, kriteria 4 jumlah unit). Berkas dipulihkan, dibangun ulang, 60/60 PASS lagi |
| `PermissionRegistryValidator` pada namespace CRM | 0 temuan; validator melihat 7 endpoint CRM |
| QBE checker Strict (6 berkas source baru/berubah) | PASS, 0 temuan |
| Panggilan HTTP dengan akun asli | **Belum**: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga, sehingga tabel master CRM belum ada |

Rincian uji per kriteria:

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| (1) Target Kuning 5 hari kerja | Pengaduan Kuning diterima Senin 14 Des dengan `ResolutionDueAt` Kamis 17 Des. Target diubah 3 → 5 hari kerja. Baris target berubah (pelaku tercatat, `RowVersion` baru), `ResolutionDueAt` pengaduan lama tetap. Hitungan untuk pengaduan baru pada saat yang sama memberi Senin 21 Des 23.59.59 WIB | ✅ |
| (2) `VAL-64` → 400 | 13 kasus di luar rentang (batas bawah dan atas tiap isian) ditolak dengan kode `VAL-64` dan satu galat pada isian itu; baris tidak berubah. Pesan kontrak "Masa berlaku tautan survei harus 1–30 hari." tepat sama. Jendela mulai ≥ akhir dan kalender nonaktif dilaporkan bersama. Lewat controller: 400 dengan pesan yang sama | ✅ |
| (3) Tanpa `Update` → 403 | Refleksi: ketujuh aksi ber-`[AccessPermission]`; `GET` = `CrmMasterData : Read`, `POST`/`PUT` = `CrmMasterData : Update`; controller ber-`[Authorize]`. `PermissionRegistryValidator` lolos. Pengguna yang hanya memegang `Read` tidak termasuk pemegang `Update` (penyaring sama dengan `AccessPermissionService`) | ✅ (harness) |
| (4) Peringatan unit menyebut jumlah | Enam unit layanan: 1 terpetakan, 3 tidak berujung ke departemen (tanpa unit organisasi, unit organisasi tanpa departemen, unit organisasi nonaktif), 1 nonaktif, 1 terhapus. `Count = 3`, pesan "3 unit layanan aktif belum dipetakan ke departemen…" | ✅ |

Uji tambahan:

- Target tingkat: `RowVersion` usang ditolak 409. Nilai 0 dan 261 hari kerja, warna bukan heksadesimal, dan satuan tak dikenal ditolak 400. Tingkat tak dikenal → 404. Satuan jam 48 diterima.
- Pengaturan: nilai sah tersimpan dengan nama kalender, daftar kata dirapikan, dan `RowVersion` baru; `RowVersion` lama → 409. Tanpa baris: `GET` memberi nilai bawaan dengan `IsSaved = false`, lalu `PUT` membuat baris.
- Peringatan: tanpa masalah data hasilnya kosong; kalender pilihan yang nonaktif menghasilkan tepat satu peringatan; email mati dan kalender bawaan kosong diperingatkan.
- Kategori: tambah (kode dirapikan ke huruf besar), kode ganda → 409, kode dan nama tidak sah → 400, ubah nama/aktif, ganti kode → 400, id tak dikenal → 404, `includeInactive`, urutan nama.
- Controller: 400, 404, 409, dan 200 berbentuk `ApiResponse`; pelaku diambil dari klaim `user_id`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Target baru untuk pengaduan baru, bukan yang sudah ada | ✅ | § 5. Penerapan target pada pencatatan pengaduan dibuktikan penuh di `BE-CRM-110` |
| (2) Di luar rentang → 400 `VAL-64` | ✅ | § 5 |
| (3) Tanpa `Update` → 403 | ✅ harness | § 5; uji HTTP akun asli menunggu migration diterapkan |
| (4) Peringatan unit menyebut jumlah | ✅ | § 5 |
| DoD: kriteria 1–4 lulus | ✅ | 60/60 PASS |

## 7. Risiko yang tersisa

1. 403 dibuktikan lewat anotasi, validator registri, dan penyaring izin di harness, bukan lewat panggilan HTTP. Uji akun asli dapat dijalankan sesudah migration `AddCrmFoundationComplaintSurvey` diterapkan dan jabatan pengelola CRM diberi `CrmMasterData : Read` saja.
2. Batas atas kategori yang sedang dipakai belum ada: kategori boleh dinonaktifkan meski masih dipakai pengaduan terbuka. Pengaduan lama tidak terpengaruh, dan `VAL-38` menolak kategori nonaktif hanya saat mencatat atau mengoreksi (`BE-CRM-110`).
3. Index unik kode kategori bersifat tersaring (`IsDelete = false`). Harness SQLite melepas keunikan itu, jadi jalur 409 karena bentrok serentak hanya dibuktikan lewat jalur pemeriksaan awal, tidak lewat `DbUpdateException`.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. Kontrak `PUT /complaint-categories/{id}` menulis "Ubah nama, urutan, aktif", tetapi `MstCrmComplaintCategory` (kamus data, `BE-CRM-101`) tidak punya kolom urutan, dan QBE melarang `SortOrder` generik. Daftar diurutkan menurut nama. Bila urutan tetap dibutuhkan, desain perlu kolom semantik.
2. Batas nilai target tingkat (1–8760 jam, 1–260 hari kerja) tidak ada di kamus data. Nilai ini ditetapkan saat delivery; 260 mengikuti `CrmWorkingDayCalculator.MaxWorkingDays`.
3. Peringatan `CONFIGURED_CALENDAR_INACTIVE` dan `EMAIL_DISABLED` ditambahkan di samping dua peringatan yang disebut kontrak. Kodenya ditetapkan saat delivery.
4. Bentuk galat 400: `errors = { code, errors[] }` di dalam `ApiResponse`, dari `CrmControllerBase` di `CRM/Shared/Controllers`. Bentuk ini dipakai seluruh controller CRM berikutnya.
5. `CrmSettingResponse.IsSaved` dan `RowVersion` (kosong bila baris belum ada) tidak disebut kontrak; keduanya dibutuhkan untuk `VAL-17`.

## 9. Catatan penutup

Status git task ini: folder `Areas/Corporate/CustomerRelationshipManagement/` dan `Tests/QuilvianSystemBackend.CrmTests/` tetap belum dilacak (bersama `BE-CRM-101`/`102`). Perubahan Lab di working tree milik sesi lain. Tidak ada stage, commit, push, migration, atau eksekusi database.

Berikutnya: `BE-CRM-104` (scheduler, `FR-CRM-244`) dan `BE-CRM-110`/`120` yang dapat sejajar. Masing-masing butuh approval task tersendiri. Untuk uji HTTP `BE-CRM-103` dengan akun asli, migration `AddCrmFoundationComplaintSurvey` perlu diterapkan lebih dulu atas instruksi terpisah.
