# Laporan Perubahan Backend — `BE-CRM-101`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-101` |
| Judul | Model, konfigurasi, migration pertama, dan seeder |
| Slice | `MVP-5`, `EPIC CRM-23` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-101` |
| Trace | `FR-CRM-240`, `FR-CRM-241`; `CRM-DEC-055`, `059`, `062`; `G-05`, `G-06`; `DSN-CRM-14`, `17` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): `erd/customer-relationship.md`, `erd/data-dictionary.md` revisi 2, `02-backend-architecture.md` 27, 28. Roadmap revisi 2 `approved` 2026-12-16 |
| Dependency | `BE-CRM-100` ✅ (registry `Crm` `ACTIVE`, 2026-12-16) |
| Klasifikasi | `HEAVY`: 17 tabel baru, migration pertama modul, seeder startup |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/`, `Repositories/Configurations/Corporate/CustomerRelationshipManagement/`, `Repositories/ApplicationDbContext.cs`, `Program.cs`, `Migrations/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit |
| Tanggal | 2026-12-16 |
| Status | Selesai. Migration **dibuat, belum diterapkan** ke database mana pun |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-101" (2026-12-16), termasuk instruksi membuat migration |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `MasterData`, `Shared`, `ServiceComplaint`, `Survey`, `FollowUp`, `ContactProfile` |
| Registry | `Corporate \| CustomerRelationshipManagement / CRM \| BUSINESS DOMAIN / MODULE \| Crm \| ACTIVE` (`BE-CRM-100`). Prefix master data `Mst` (baris lintas modul) |
| Keberlakuan | `NEW CODE` seluruhnya. Tidak ada berkas legacy yang disentuh selain titik registrasi (`ApplicationDbContext`, `Program.cs`, snapshot) |
| QBE ID yang berlaku | `QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-001`, `QBE-MOD-002`, `QBE-MOD-003`, `QBE-NAM-002`, `QBE-NAM-004`, larangan `SortOrder` generik untuk kode baru |
| QBE ID tidak berlaku | DTO, controller, endpoint, permission (tidak ada endpoint pada task ini), `QBE-NAM-003`/`QBE-DB-001`/`QBE-DB-002` (bukan legacy migration) |
| Drift SHA | BE `120cceed` dan FE `e822eaef3` sama dengan SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Pembuatan migration: ya (instruksi eksplisit). Eksekusi database: **tidak**. Deployment: tidak |

## 1. Masalah yang diselesaikan

Revisi 2 CRM (pengaduan layanan, survei kepuasan IKM, tugas tindak lanjut, profil kontak) belum punya tabel. Seluruh task `MVP-5` berikutnya (`BE-CRM-102` dan seterusnya) bergantung pada model, konfigurasi, dan data master bawaan dari task ini.

## 2. Proses bisnis

Belum ada proses bisnis yang berjalan: tidak ada endpoint, layanan, atau job. Startup sekarang menyisipkan data master bawaan (kategori pengaduan, tiga target tingkat, pengaturan `DEFAULT`, empat kuesioner IKM aktif) bila tabelnya sudah ada dan barisnya belum ada.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `erd/customer-relationship.md`, `erd/data-dictionary.md` revisi 2 (kolom, index, CHECK, `DeleteBehavior`)
- `02-backend-architecture.md` 27 (struktur folder), 28 (migration dan seeder)
- `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, `AGENTS.md`
- Preseden: konfigurasi Asset Management dan Optik, `OptReferenceDataSeeder` (lewati tabel yang belum ada), `RunStartupSeederAsync` di `Program.cs`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/CustomerRelationshipManagement/CustomerRelationshipManagementServiceCollectionExtensions.cs` | `AddCustomerRelationshipManagement(services, configuration)` kosong-awal |
| `Areas/Corporate/CustomerRelationshipManagement/MasterData/` | `MstCrmComplaintCategory`, `MstCrmComplaintLevelTarget`, `MstCrmSetting`, enum `CrmTargetUnit`, `Seeders/CrmMasterDataSeeder.cs` |
| `Areas/Corporate/CustomerRelationshipManagement/Shared/` | `CrmStatusHistory`, `CrmEmailAttempt`, `CrmJobCheckpoint`, enum bersama (`CrmSubjectType`, `CrmContactChannel`, `CrmContactBlockReason`, `CrmStatusHistoryAggregate`, `CrmEmailSourceType`, `CrmEmailAttemptOutcome`) |
| `Areas/Corporate/CustomerRelationshipManagement/ServiceComplaint/` | `CrmServiceComplaint`, `CrmServiceComplaintEvent`, `CrmServiceComplaintResponse`, enum pengaduan |
| `Areas/Corporate/CustomerRelationshipManagement/Survey/` | `CrmSurveyQuestionnaire`, `CrmSurveyQuestion`, `CrmSurveyInvitation`, `CrmSurveyResponse`, `CrmSurveyAnswer`, enum survei |
| `Areas/Corporate/CustomerRelationshipManagement/FollowUp/` | `CrmFollowUpTask`, enum tindak lanjut |
| `Areas/Corporate/CustomerRelationshipManagement/ContactProfile/` | `CrmContactProfile`, `CrmContactProfileEvent`, enum profil kontak |
| `Repositories/Configurations/Corporate/CustomerRelationshipManagement/**` | 17 `IEntityTypeConfiguration<T>` |
| `Repositories/ApplicationDbContext.cs` | 6 `using` + region `CORPORATE - CUSTOMER RELATIONSHIP MANAGEMENT` berisi 17 `DbSet` (+30 baris) |
| `Program.cs` | `AddCustomerRelationshipManagement` sesudah `AddAssetManagement`; `RunStartupSeederAsync("CrmMasterDataSeeder", …)` sesudah `OptReferenceDataSeeder` (+9 baris) |
| `Migrations/20261216031855_AddCrmFoundationComplaintSurvey.cs`, `.Designer.cs` | Migration baru |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | +1.794 baris, penambahan saja |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-101` ✅ |
| `task/report/backend/BE-CRM-101.md` | Laporan ini |

Jumlah: 42 berkas baru di `Areas/` dan `Repositories/Configurations/` (25 + 17), 2 berkas migration baru, 3 berkas terlacak berubah. Semua berkas kode baru CRLF tanpa BOM.

### 3.3 Ringkasan model

| Kelompok | Tabel | Catatan |
| --- | --- | --- |
| Master | `MstCrmComplaintCategory`, `MstCrmComplaintLevelTarget`, `MstCrmSetting` | Pengaturan tunggal ber-kode `DEFAULT`; `RowVersion` pada target tingkat dan pengaturan |
| Bersama | `CrmStatusHistory`, `CrmEmailAttempt`, `CrmJobCheckpoint` | Riwayat status lintas agregat, jejak email, titik periksa job |
| Pengaduan | `CrmServiceComplaint`, `CrmServiceComplaintEvent`, `CrmServiceComplaintResponse` | CHECK insiden hanya tingkat Merah, penutupan lengkap |
| Survei | `CrmSurveyQuestionnaire`, `CrmSurveyQuestion`, `CrmSurveyInvitation`, `CrmSurveyResponse`, `CrmSurveyAnswer` | Satu kuesioner Aktif per jenis kedatangan; satu undangan per kedatangan |
| Tindak lanjut | `CrmFollowUpTask` | CHECK satu subjek; tugas selesai wajib ber-hasil. `LeadId` tanpa FK (FK menyusul di migration `AddCrmLeadAndProfile`, `BE-CRM-140`) |
| Profil kontak | `CrmContactProfile`, `CrmContactProfileEvent` | Satu profil per pasien. `LeadId` tanpa FK (sama seperti di atas) |

FK eksternal ke `MstPatient`, `MstDepartment`, `MstServiceUnit`, `MstWorkCalendar`, `RegPatientEncounter`, `InpEpisode`; seluruhnya `Restrict`.

### 3.4 Seeder `CrmMasterDataSeeder`

- Mengikuti `SeedDefaultData:Enabled`, dipanggil dalam blok `runWebRuntime`.
- Pencocokan per kode, termasuk baris yang sudah dihapus lunak. Baris yang ada tidak pernah ditimpa.
- 7 kategori: `PLY` Pelayanan petugas, `WTG` Waktu tunggu, `FAS` Fasilitas dan kebersihan, `BYA` Biaya dan tagihan, `INF` Informasi, `KES` Keselamatan, `LLN` Lainnya.
- 3 target tingkat: Hijau (ringan) 24 jam; Kuning (sedang) 3 hari kerja; Merah (berat) 7 hari kerja, eskalasi ke manajemen.
- Pengaturan `DEFAULT` dengan nilai bawaan kamus data.
- 4 kuesioner `Active`: `IKM-RJ`, `IKM-IGD`, `IKM-RI`, `IKM-MCU`, masing-masing 11 pertanyaan: U1–U9 Likert (rumusan Permenpan RB 14/2017, unsur 1–9, wajib), NPS, komentar bebas (tidak wajib). Kuesioner dilewati bila kodenya sudah ada atau jenis kedatangannya sudah punya kuesioner `Active` lain.
- Tabel yang belum ada (`42P01`) dilewati dengan peringatan, sehingga startup tidak gagal sebelum migration diterapkan.

### 3.5 Dampak kontrak API, database, dan keamanan

- API: tidak ada endpoint baru atau yang berubah.
- Database: 17 tabel baru di migration `AddCrmFoundationComplaintSurvey`. **Belum diterapkan** ke devYoga maupun database lain.
- Keamanan: tidak ada izin baru. Data pribadi (identitas pelapor, nomor kontak) baru akan diakses lewat layanan pada task berikutnya.

## 4. Dokumentasi endpoint

Tidak ada endpoint.

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | PASS, 0 error, 651 warning (bawaan), 35 menit 27 detik |
| `dotnet ef migrations add AddCrmFoundationComplaintSurvey --no-build` | Terbentuk `20261216031855_AddCrmFoundationComplaintSurvey` |
| Isi migration | 17 `CreateTable`, 50 `CreateIndex`, 17 `DropTable` di `Down`. Tidak ada operasi pada tabel lain |
| Index unik | 16 unik, 7 di antaranya tersaring dan sesuai DDL kamus data (mis. `IX_CrmSurveyQuestionnaire_ActivePerArrivalType` filter `"Status" = 2`, `IX_MstCrmComplaintCategory_CategoryCode` filter `"IsDelete" = false`, undangan per `EncounterId`/`InpatientEpisodeId`, profil per `PatientId`/`LeadId` `IS NOT NULL`) |
| CHECK | 9, sama dengan DDL kamus data |
| FK | 22, seluruhnya `Restrict` |
| Tipe khusus | `date` ×2, `time` ×2, `numeric(5,2)` |
| `migrations script 20261210074632_AddLabCriticalEventReporting AddCrmFoundationComplaintSurvey --idempotent --no-build` | 914 baris: 17 `CREATE TABLE`, 34 `CREATE INDEX` + 16 `CREATE UNIQUE INDEX`, 1 `INSERT` riwayat, 68 penjaga `MigrationId`. **Tanpa** `DROP`/`ALTER`/`UPDATE`/`DELETE`. `REFERENCES` hanya ke enam tabel eksternal di § 3.3 |
| QBE checker Strict (44 berkas: CRM + kontrol `ZzzProbe`) di salinan repo sekali pakai | Hanya `ZzzProbe` ditandai `QBE-MOD-002`. Ke-17 entity CRM lolos `ENT`/`CFG`/`MOD` |
| Harness seeder SQLite (scratchpad sesi, 8 uji) | 8/8 PASS |

Rincian uji harness:

1. Seeder pertama mengisi seluruh nilai bawaan (7 kategori, 3 target, 1 pengaturan, 4 kuesioner, 44 pertanyaan).
2. Seeder kedua menambah 0 baris; jumlah tetap 7/3/1/4/44.
3. Nilai yang diubah dan baris yang dihapus lunak tidak ditimpa atau dihidupkan lagi, termasuk pengaturan bernilai 0.
4. Kuesioner `Active` ber-kode lain untuk satu jenis kedatangan dihormati: hanya 3 kuesioner ditambahkan.
5. CHECK `IncidentIsRed`, `Closed`, `OneSubject`, `DoneHasOutcome` menolak baris yang melanggar.

Percobaan QBE pertama menandai 3 model di folder `Common/` dengan `QBE-MOD-002`: baris registry `Corporate / Procurement | ProcurementManagement / Common` menangkap setiap folder `Corporate/*/Common`. Atas keputusan Yoga Aji Pratama, folder diganti menjadi `Shared/` (namespace, `using` di `ApplicationDbContext`, Designer, snapshot). Pemeriksaan ulang lolos.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Skrip migration hanya `CREATE TABLE`/index/CHECK untuk 17 tabel, tanpa menyentuh tabel lain | ✅ | Skrip idempoten § 5 |
| (2) Index unik tersaring sesuai kamus data | ✅ | Migration dan skrip § 5. Lihat risiko 1 |
| (3) Seeder dua kali tidak menggandakan dan tidak menimpa | ✅ | Harness uji 2–4 |
| (4) QBE checker PASS untuk folder baru, dengan kontrol `Zzz*` | ✅ | § 5 |
| DoD: migration belum diterapkan kecuali diotorisasi | ✅ | Tidak ada perintah `database update` atau eksekusi SQL |
| DoD: laporan task tertulis; rujukan baris registry (`BE-CRM-100`) | ✅ | Laporan ini, preflight |

## 7. Risiko yang tersisa

1. Keunikan index tersaring hanya dibuktikan dari isi migration dan skrip. Harness SQLite mencabut `IsUnique` pada index ber-filter dan PostgreSQL portabel tidak tersedia di sesi ini. Bukti provider asli menyusul saat migration diterapkan.
2. Startup sebelum migration diterapkan: seeder melewati tabel yang belum ada dengan peringatan (`42P01`). Ini bukan galat.
3. Migration ini adalah migration besar pertama modul. Penerapan ke devYoga butuh otorisasi terpisah, disarankan lewat skrip idempoten yang sudah dibaca ulang.

## 8. Delta terhadap blueprint (untuk pass blueprint)

Artefak blueprint terkunci hash dan tidak disunting saat delivery. Penyegaran berikut dicatat untuk pass berikutnya:

1. `SortOrder` (kamus data) diganti field semantik: `CrmSurveyQuestion.QuestionNumber`; `MstCrmComplaintCategory` tanpa kolom urutan, diurut berdasarkan nama. Keputusan Yoga Aji Pratama, sesuai larangan `SortOrder` generik untuk kode baru.
2. Folder `Common/` di `02-backend-architecture.md` 27 menjadi `Shared/`. Task berikutnya wajib memakai `Shared/`.
3. Nilai `CrmContactBlockReason` (`Deceased=1`, `DoNotContact=2`, `Anonymized=3`, `NoContactAddress=4`, `NoPromotionConsent=5`) diturunkan dari teks desain karena kamus data tidak menetapkan angkanya.
4. Rumusan pertanyaan kuesioner bawaan memakai Permenpan RB 14/2017 (keputusan Yoga Aji Pratama).
5. `DisplayName` target tingkat: "Hijau (ringan)", "Kuning (sedang)", "Merah (berat)".
6. `MstCrmSetting` tanpa default kolom di database: nilai bawaan diisi seeder dan inisialisasi C#, karena 0 adalah nilai sah.
7. `02-backend-architecture.md` 30.3: baris registry `ACTIVE`, bukan `PLANNED` (sudah dicatat di laporan `BE-CRM-100`).

## 9. Catatan penutup

Status git task ini: `Program.cs`, `Repositories/ApplicationDbContext.cs`, `Migrations/ApplicationDbContextModelSnapshot.cs` berubah; folder CRM di `Areas/` dan `Repositories/Configurations/` serta dua berkas migration belum dilacak. Perubahan lain di working tree (Lab `LabCriticalSlaService.cs`, `LabSafetyProposalRules.cs`, dokumen Lab, laporan FE-LAB-70/71) bukan milik task ini. Tidak ada stage, commit, atau push.

Berikutnya: `BE-CRM-102` (layanan bersama) butuh approval task tersendiri.
