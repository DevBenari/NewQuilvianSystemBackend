# PLAN-REPAIR-019 — Galat 500 `handoffs/generate` akibat `FixedTermSeriesStartDate` tanpa zona UTC

| Field | Nilai |
| --- | --- |
| Tanggal | 2 Desember 2026 |
| Modul | Sumber Daya Manusia › Rekrutmen & Siklus Kepegawaian — Serah Terima ke Onboarding & Kontrak Kerja (`POST /api/v1/corporate/human-resource/recruitment/handoffs/generate`) |
| Ditemukan saat | Laporan pengguna atas kegagalan `500 Internal Server Error` saat mengirim serah terima kandidat PKWT (`offerId: 65f9b3ec-8167-4c33-b891-36bbd5c984cd`) |
| Planning asal | — (bug pada layanan eksisting; terkait alur [PLANNING_PERSETUJUAN_T15_T18_KONTRAK_DAN_MASA_KERJA.md](../PLANNING_PERSETUJUAN_T15_T18_KONTRAK_DAN_MASA_KERJA.md)) |
| Repository terdampak | `NewQuilvianSystemBackend` (`MHamzah`, HEAD `3583d289`) |
| Status | Selesai, lulus uji ulang di scratch 2 Desember 2026 (menunggu restart server backend pada port 7184) |
| Alur | Masalah (laporan pengguna) → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | `POST /api/v1/corporate/human-resource/recruitment/handoffs/generate` membalas `500 Internal Server Error` untuk penawaran kerja berjenis **PKWT** karena `FixedTermSeriesStartDate` bernilai `DateTimeKind.Unspecified` saat disimpan ke kolom PostgreSQL `timestamp with time zone` | P0 | Normalkan `FixedTermSeriesStartDate` ke `DateTimeKind.Utc` di `HrdEmploymentContractService.CreateDraftFromOfferAsync` dan pasang penjaga terpusat di `WfpContractHistoryWriteService` | ✅ |
| M2 | Masalah laten serupa pada penulisan `FixedTermSeriesStartDate` dengan `DateTimeKind.Unspecified` di perpanjangan kontrak (`CreateFollowUpDraftAsync`) dan penerapan batch data awal kontrak (`HrdInitialContractBatchService.ApplyInitialBatchAsync`) | P1 | Normalkan `FixedTermSeriesStartDate` ke `DateTimeKind.Utc` pada kedua jalur pembuatan kontrak lanjutan dan batch data awal | ✅ |

**Ringkasan: 2 dari 2 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — `POST /handoffs/generate` gagal `500` untuk penawaran kerja PKWT

- **Gejala:** Saat staf HRD memicu `POST /api/v1/corporate/human-resource/recruitment/handoffs/generate` untuk penawaran `65f9b3ec-8167-4c33-b891-36bbd5c984cd` (`OFR-20261126-0001`, Perawat IGD), server mengembalikan HTTP `500` dengan pesan `"Data belum dapat disimpan karena gangguan pada basis data. Silakan coba lagi; bila masalah berlanjut, hubungi admin sistem."`
- **Bukti:**
  - Log `NewQuilvianSystemBackend/Logs/quilvian-backend-20261202.json` pukul `14:54:16` dan `14:56:20` WIB mencatat `DbUpdateException` pada perintah `INSERT INTO public."WfpContractHistory"`: `System.ArgumentException: Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone', only UTC is supported.` dengan parameter `@p16='?' (DbType = DateTime)` (`FixedTermSeriesStartDate`).
  - Stack trace menunjuk ke `WfpContractHistoryWriteService.CreateInitialContractAsync` (`line 38`) ← `HrdEmploymentContractService.CreateDraftFromOfferAsync` (`line 134`) ← `HrdOnboardingCaseService.CreateFromHandoffAsync` (`line 453`) ← `HiringHandoffService.GenerateHandoffAsync` (`line 477`).
  - Audit read-only database `QuilvianNewDevHamzah` menunjukkan penawaran `OFR-20261126-0001` berjenis `PKWT` (`RequiresEndDate = true`, `ContractDurationMonths = 12`, `ProposedJoinDate = 2026-12-05`), kursi formasi `SeatNumber = 1` berstatus `Open`, transaksi ter-rollback bersih (`0` baris handoff/kontrak nyangkut), dan kolom `"WfpContractHistory"."FixedTermSeriesStartDate"` di PostgreSQL bertipe `timestamp with time zone` (sedangkan `StartDate`, `EndDate`, `SignedDate`, dan `ProbationEndDate` bertipe `date`).
- **Penyebab:** Sudah ada di `HEAD`. Pada `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdEmploymentContractService.cs:95-122`, `startDate` dibentuk dari `offer.ProposedJoinDate.ToDateTime(TimeOnly.MinValue)` yang bertipe `DateTimeKind.Unspecified`. Untuk PKWT (`contractType.RequiresEndDate && offer.ContractDurationMonths.HasValue`), `seriesStartDate` ikut diisi `startDate` dan disimpan ke `FixedTermSeriesStartDate` yang dipetakan sebagai `timestamp with time zone` di `Repositories/Configurations/Corporate/HumanResource/WorkforceCore/WfpContractHistoryConfiguration.cs:32` (diselaraskan migrasi `Migrations/20261111040000_ResolveHrdSchemaResidualDrift.cs:71`). Npgsql menolak `DateTimeKind.Unspecified` untuk `timestamp with time zone`, dan `Middlewares/GlobalExceptionMiddleware.cs:106-110` mengembalikan `500` karena bukan `PostgresException`.
- **Contoh di rumah sakit:** Staf SDM melakukan serah terima Perawat IGD yang baru diterima dengan kontrak PKWT 12 bulan ke tahap onboarding. Alih-alih menerbitkan dokumen serah terima, kasus onboarding, dan draf kontrak awal, sistem menolak dengan galat `500` sehingga kandidat tertahan di rekrutmen. (Sebaliknya, kandidat PKWTT tidak gagal karena `FixedTermSeriesStartDate` bernilai `null`.)
- **Perbaikan:** Menormalkan nilai tanggal seri PKWT ke `DateTimeKind.Utc` memakai `DateTime.SpecifyKind(..., DateTimeKind.Utc)` / `ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)` (tanpa menggeser `-7` jam WIB, agar pembaca tanggal kalender di `HrdFixedTermPolicyService.cs:52` dan `EmployeeEmploymentRecordService.cs:43` tetap memperoleh tanggal `2026-12-05`). Alternatif: migrasi kolom `FixedTermSeriesStartDate` kembali ke `date` (memerlukan migrasi EF Core baru dan sinkronisasi database tim).
- **Berkas:**
  - `Areas/Corporate/HumanResource/WorkforceCore/Services/WfpContractHistoryWriteService.cs` — tambah helper terpusat `EnsureUtcCalendarDate` & normalisasi sebelum `SaveChangesAsync`.
  - `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdEmploymentContractService.cs` — ubah pembentukan `seriesStartDate` di `CreateDraftFromOfferAsync` agar ber-`Kind = Utc`.

### M2 — Penulisan `FixedTermSeriesStartDate` tanpa `Kind = Utc` di alur lanjutan & batch awal

- **Gejala:** Jalur perpanjangan kontrak (`CreateFollowUpDraftAsync`) saat fallback ke `parent.StartDate`, serta jalur penerapan batch data awal kontrak (`ApplyInitialBatchAsync`), membentuk `FixedTermSeriesStartDate` dengan `DateTimeKind.Unspecified` sehingga berpotensi gagal `500` yang sama pada PostgreSQL.
- **Bukti:**
  - `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdEmploymentContractService.cs:1208`: fallback `parent.FixedTermSeriesStartDate ?? parent.StartDate` (`parent.StartDate` dibaca dari kolom `date` PostgreSQL dengan `Kind = Unspecified`).
  - `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdInitialContractBatchService.cs:497`: `row.FixedTermSeriesStartDate?.ToDateTime(TimeOnly.MinValue)` (`Kind = Unspecified`).
- **Penyebab:** Sudah ada di `HEAD`; pola konversi `DateOnly` ke `DateTime` tidak menyertakan `DateTimeKind.Utc` untuk kolom `timestamp with time zone`.
- **Perbaikan:** Gunakan helper terpusat `WfpContractHistoryWriteService.EnsureUtcCalendarDate(...)` pada `CreateFollowUpDraftAsync` dan `ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)` pada `HrdInitialContractBatchService.ApplyInitialBatchAsync`.
- **Berkas:**
  - `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdEmploymentContractService.cs` — normalkan `FixedTermSeriesStartDate` di `CreateFollowUpDraftAsync`.
  - `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdInitialContractBatchService.cs` — gunakan `DateTimeKind.Utc` untuk `FixedTermSeriesStartDate` di `ApplyInitialBatchAsync`.
  - `Tests/QuilvianSystemBackend.HumanResourceTests/FixedTermSeriesStartDateUtcTests.cs` — 5 kasus uji regresi untuk `GenerateHandoffAsync` (PKWT), `CreateDraftFromOfferAsync` (PKWTT), `CreateFollowUpDraftAsync`, `ApplyInitialBatchAsync`, dan `WfpContractHistoryWriteService` dengan `TimestamptzKindGuardInterceptor`.

---

## 3. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Uji regresi `FixedTermSeriesStartDateUtcTests` lewat `HrRepairTests.csproj` (SQLite + `TimestamptzKindGuardInterceptor`) | 5/5 PASS | **5/5 PASS** (`GenerateHandoff_PKWT`, `CreateDraftFromOffer_PKWTT`, `CreateFollowUpDraft_Fallback`, `InitialContractBatch_ApplyInitialBatch`, `WfpContractHistoryWriteService`) |
| 2 | Uji regresi suite `RecruitmentJourneyWorkflowTests` & `InitialFormationBatchWorkflowTests` lewat `HrRepairTests.csproj` | Tidak ada regresi | **14/14 PASS** (total **19/19 PASS**, `0` gagal dalam `1,6030` menit) |
| 3 | Kompilasi `QuilvianSystemBackend.csproj` ke folder scratch (`--artifacts-path ... -p:SkipMigrationMetadata=true`) | 0 error kompilasi | **Build succeeded**: **0 Error(s)** (`617 Warning(s)` pra-eksisting) |
| 4 | Verifikasi `QuilvianSystemBackend.HumanResourceTests.csproj` penuh di HEAD | Catatan baseline | Tidak terkompilasi penuh di HEAD akibat error pra-eksisting di `WorkforcePayrollDataContractTests.cs` & `WorkforcePayrollDataSaveTests.cs`; uji relevan dijalankan via proyek uji scratch `HrRepairTests.csproj` |
| 5 | Uji live HTTP ke `https://localhost:7184/api/v1/corporate/human-resource/recruitment/handoffs/generate` | — | Belum dijalankan karena proses backend eksisting (`PID 20740` pada `bin\Debug\net9.0\QuilvianSystemBackend.exe`) masih memakai build lama dan penulisan DB butuh persetujuan/eksekusi pengguna |
