# Migration Accounting `AddJournalApprovalLevels`: master farmasi ikut dibuat, operasi HR dipangkas

| Field | Nilai |
|---|---|
| Untuk | **BenariDev02** — pemilik katalog barang farmasi/logistik (commit `1c9e0269` dan `d9389c367`, 3 Desember 2026); **Hamzah** — pemilik Performance Management dan Onboarding HR |
| Dari | Rizki — pemilik modul Accounting |
| Tanggal | 7 Desember 2026 |
| Migration yang berlaku | `Migrations/20261207080958_AddJournalApprovalLevels.cs` (branch `rizkiG`; belum di-commit saat catatan ini ditulis). Sudah diterapkan Rizki ke DB dev `QuilvianNewDevRizki` 7 Desember 2026 |
| Task pemicu | `BE-ACC-FIN-004-01` (persetujuan bertingkat jurnal — skema dan master ambang) |
| Keputusan | Rizki, 7 Desember 2026, lewat dua pertanyaan pilihan saat task: (1) **perubahan farmasi ikut** migration ini dan pemiliknya dikabari — pola sama dengan `evidence/21` (`AddAccountGroupLock`); (2) **operasi HR dipangkas** dari `Up`/`Down`, snapshot hasil generate dipertahankan — pola sama dengan perbaikan 25 November 2026 (`BE-ACC-FIN-001-02`) |

## 1. Apa yang terjadi

EF Core membandingkan **seluruh** model aplikasi dengan `ApplicationDbContextModelSnapshot.cs`, bukan per modul. Saat Rizki
menjalankan `dotnet ef migrations add AddJournalApprovalLevels`, migration yang terbentuk memuat tiga kelompok:

| Kelompok | Asal | Perlakuan |
|---|---|---|
| Accounting | Task `BE-ACC-FIN-004-01` | Dipakai |
| Farmasi | Model katalog barang tanpa migration (`1c9e0269`, `d9389c367`) | **Ikut** (keputusan 1) |
| HR | Snapshot lama masih mencatat dua kolom bayangan yang sudah diperbaiki di konfigurasi, dan bawaan `IsRequired` yang sudah dicabut dari model | **Dipangkas** (keputusan 2) |

Percobaan pertama `database update` gagal `42704`: `constraint "FK_HrdFppeCaseLog_HrdFppeEngagement_HrdFppeEngagementId" of
relation "HrdFppeCaseLog" does not exist`. Seluruh migration dibatalkan dalam satu transaksi, sehingga DB tidak berubah. Sesudah
operasi HR dipangkas dan dibuild ulang, `database update` berhasil.

## 2. Untuk BenariDev02 — bagian farmasi yang sudah dibuat

Isinya dihasilkan EF dari model dan konfigurasi farmasi **tanpa disunting**:

| Jenis | Isi |
|---|---|
| Tabel baru | `MstCategoryType` — `CategoryTypeCode` `varchar(50)` wajib, `CategoryTypeName` `varchar(100)` wajib, `IsActive`, kolom `IdentityModel` |
| Index `MstCategoryType` | Unik `CategoryTypeCode` bersaring `"IsDelete" = false`; `(IsActive, CategoryTypeName)` |
| Kolom baru `MstDrug`, semua nullable | `CompoundingEligibility` `varchar(20)`, `UsageType` `varchar(20)`, `RepeatedUseProvision` `varchar(500)`, `ItemSpecification` `varchar(500)`, `ItemSize` `varchar(100)`, `SterilityStatus` `varchar(20)`, `ReuseType` `varchar(20)`, `MaxUsageCount` `integer` |
| Kolom baru `MstDrugCategory` | `CategoryTypeId` `uuid` nullable + index + FK ke `MstCategoryType` |
| Yang **tidak** ada | `BatchNumber`, `SerialNumber`, `HasExpiryDate`, `ExpiryDate` di `MstDrug` — sudah dicabut dari model oleh `d9389c367`, jadi tidak pernah dibuat |
| `DROP`/`ALTER`/`RENAME` farmasi | Nol |

**Yang perlu Anda lakukan:** jangan membuat migration sendiri untuk objek di atas — sudah ada. Tabel `MstCategoryType` dibuat
**kosong**; bila katalog butuh isi awal (misalnya Obat, Medis, Umum), isinya tetap urusan pekerjaan Anda (seeder atau layar).
Sesudah `rizkiG` masuk integration, branch Anda perlu menarik migration ini supaya snapshot Anda tidak membuat objek yang sama
dua kali.

## 3. Untuk Hamzah — operasi HR yang dipangkas

| Operasi yang dibuat EF | Mengapa muncul | Perlakuan |
|---|---|---|
| `DropForeignKey`, `DropIndex`, `DropColumn` `HrdFppeCaseLog.HrdFppeEngagementId` | Snapshot lama mencatat kolom bayangan; konfigurasi Anda (`HrdFppeCaseLogConfiguration.cs`) sudah mengikat relasi ke `FppeEngagementId` dan menyebut kolom itu tidak pernah ada di DB | Dipangkas — kolom memang tidak ada di DB; `DropForeignKey` inilah yang membuat percobaan pertama gagal |
| `DropForeignKey`, `DropIndex`, `DropColumn` `HrdOppeStaffEvaluationDetail.HrdOppeStaffEvaluationId` | Sama (`HrdOppeStaffEvaluationDetailConfiguration.cs`) | Dipangkas |
| `AlterColumn` `MstOnboardingTemplateTask.IsRequired` — mencabut bawaan `true` | Model sudah tidak memakai `HasDefaultValue(true)` | Dipangkas — **DB dev masih punya bawaan `true`** untuk kolom ini |

Snapshot hasil generate **dipertahankan**: ia sudah cocok dengan model Anda (kedua kolom bayangan hilang, relasi terikat ke FK
yang benar, tanpa bawaan `IsRequired`). Akibatnya migration HR berikutnya tidak akan mengulang ketiga butir di atas.

**Yang perlu Anda putuskan:** bawaan `true` pada `MstOnboardingTemplateTask.IsRequired` masih ada di DB dev. Tidak berbahaya bagi
EF (EF selalu mengirim nilai kolom ini), tetapi bila memang ingin dicabut dari DB, buat satu migration kecil berisi
`ALTER TABLE public."MstOnboardingTemplateTask" ALTER COLUMN "IsRequired" DROP DEFAULT;` — snapshot tidak akan menghasilkannya
otomatis lagi.

## 4. Bagian Accounting di migration yang sama

Tabel `AccJournalApprovalRule` dan `AccJournalApprovalRound` beserta FK `Restrict` dan index; `AccJournal.ApprovalRound`
(bawaan `0`) dan `AccJournal.CurrentApprovalLevel`; `AccJournalApproval.ApprovalRound` (bawaan `0`) dan
`AccJournalApproval.ApprovalLevel` beserta dua index unik bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0`. Rincian:
`02-backend-architecture.md` bagian 34.13–34.14 dan laporan `task/report/backend/BE-ACC-FIN-004-01.md`.
