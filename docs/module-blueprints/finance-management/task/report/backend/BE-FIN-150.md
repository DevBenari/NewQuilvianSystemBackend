# Laporan Perubahan Backend — `BE-FIN-150`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-150` |
| Judul | Penyerahan jasa bukan pegawai menjadi utang Finance dan dapat dilihat |
| Slice | `MVP-J3` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-285`, `286`, `287`; `FIN-DES-143`, `144`, `150`; `FIN-VAL-327`..`329`; `JM-UAT-01`..`03`; `X.T1`..`X.T4`; keputusan pemilik 4 Desember 2026 (bagian 1) |
| Contract version | `FIN-API-1.14` (Medical Service Payable), state/permission/integration bagian X — Blueprint Revisi 24 (disetujui pemilik 3 Desember 2026 menurut manifest), ditambah tiga keputusan pemilik 4 Desember 2026 |
| Dependency | `BE-FIN-148` 🟡 (model ada, belum di-build), `BE-FIN-149` 🟡 (berkas migration ada, belum diterapkan; kini juga memuat tiga index daftar), `BE-MDF-020` ✅ [MDF] |
| Klasifikasi | `HIGH` — transaksi lintas modul (Finance + Medical Fee + outbox Accounting), hosted service baru, 4 endpoint baru, resource dan penanda hak akses baru |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`, `BE-FIN-149`, dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 (putaran 1: implementasi; putaran 2: keputusan pemilik dan efisiensi query GET) |
| Status | 🟡 — source selesai; kriteria 1–6 terpenuhi menurut review. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). Migration `BE-FIN-149` diterapkan oleh pemilik (7 Desember 2026). **Belum:** UAT `JM-UAT-01`..`03` dan `X.T1`..`X.T4` pada data uji. Saklar worker tetap `false` |

## 1. Keputusan pemilik yang diterapkan (4 Desember 2026)

Ketiga pertanyaan terbuka dari putaran 1 dijawab pemilik:

| Pertanyaan | Keputusan pemilik | Penerapan di source |
| --- | --- | --- |
| Nama penerima | Tersamar secara bawaan; tambahkan permission `ReadPayeeIdentity` | Penanda `[assembly: AccessExplicitPermission("CORPORATE_FINANCE_MANAGEMENT_MEDICAL_SERVICE_PAYABLE", "FinanceMedicalServicePayable", "ReadPayeeIdentity", …)]` — muncul di layar Akses Role tanpa endpoint sendiri, dibaca controller lewat `AccessPermissionService.HasAccessAsync` pada `GET /` dan `GET /{id}`. Respons membawa `isPayeeNameMasked` |
| Tanggal pengakuan akuntansi | Tanggal terjadinya kewajiban/periode jasa, bukan tanggal utang diterima AP | Tanggal kewajiban = `MdfFeePeriod.PeriodEnd` hasil jasa. Dipakai sebagai `AccountingDate` kejadian `PENGAKUAN-HUTANG-DOKTER` **dan** `BusinessDate` mutasi `PENGAKUAN` (pola utang supplier: keduanya = tanggal faktur). `RecognizedAt` tetap waktu diterima AP |
| Periode akuntansi tertutup | Wajib mengikuti prosedur penyesuaian/koreksi Accounting | Finance mengirim tanggal kewajiban apa adanya dan **tidak** menggesernya. Prosedur Accounting yang sudah ada (`AccAccountingEventService.TentukanTanggalAkuntansiAsync` + `AccAccountingPeriodService.AlasanPenolakanJenisJurnal`): periode Terbuka → jurnal di tanggal itu; Tutup Sementara → hanya jurnal penyesuaian/pembalikan/penutup tahun; selain itu jurnal masuk ke awal periode terbuka berikutnya, atau kejadian ditahan beralasan bila belum ada periode terbuka |

**Contoh.** Jasa dr. Budi periode Juli 2027 (`PeriodEnd` 31 Juli 2027) diterima AP 5 Agustus 2027:
`RecognizedAt` = 5 Agustus; mutasi `PENGAKUAN` `BusinessDate` = 31 Juli; kejadian `AccountingDate` = 31 Juli. Bila
periode Juli di Accounting masih Terbuka, jurnal bertanggal 31 Juli. Bila sudah ditutup, Accounting yang memindahkan
jurnal ke periode terbuka berikutnya sesuai prosedurnya.

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 14) |
| Keberlakuan | `NEW CODE` (service intake, worker, opsi, service baca, controller, DTO, penanda hak akses); `TOUCHED LEGACY` (`FinanceSubledgerMovementService`, `FinMedicalServicePayableConfiguration`, registrasi DI, `Program.cs`, `appsettings.json`) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-API-001` (`ApiResponse<T>`, `PagedResult<T>`), `QBE-CODE-002/003` (nomor utang tanpa Count/Max/Last+1), `QBE-NAM-001`, `QBE-DB-001` (index lewat migration `BE-FIN-149`, bukan SQL langsung) |
| Arketipe endpoint | Transaksi — **worklist + read-only**. Utang lahir dari penyerahan (aksi `POST /intake`), bukan dari form; tidak ada `POST /`, `PUT`, `DELETE`, `GET /options`, atau `PATCH /status` |
| Hak akses | Resource `FinanceMedicalServicePayable` lewat `[AccessController]`. Action `Read` (`AccessTypes.Read`), `Intake` (`AccessTypes.Create`), dan penanda `ReadPayeeIdentity` (`AccessTypes.Read`). Argumen `[AccessPermission]` sama persis dengan `ControllerName` dan argumen pertama `[AccessAction]` pada keempat endpoint. `ReadPayeeIdentity` diberikan admin di layar Akses Role — tanpa `IsInRole`, nama peran, atau `UserType` |
| Lintas modul | Panggilan in-process `MedicalFeeHandoffService.AcknowledgeAsync`/`FailAsync`. Finance hanya **membaca** `MdfFinanceHandoff` (+ navigasi ke `MdfServiceFee.Period.PeriodEnd`), `MstDoctor`, `MstWorkforceProfile`, `MstEmployee` |
| Wewenang | Source: dipakai. Migration: tidak ada migration baru; tiga index ditambahkan ke migration `BE-FIN-149` yang belum diterapkan (bagian 6). Database dan deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 2. Proses bisnis

Medical Fee menyetujui hasil jasa tenaga medis bukan pegawai dan membuat **penyerahan** (`MdfFinanceHandoff`,
status `Created`). Petugas AP menekan **Ambil Penyerahan**, atau worker berjalan setiap 15 menit bila saklarnya
dinyalakan. Setiap penyerahan menjadi satu utang jasa medis yang dapat dilihat dan nantinya dibayar (`BE-FIN-154`).

**Contoh `JM-UAT-01`.** Dua penyerahan `Created` periode Juli 2027: dr. Budi Rp 20.000.000 dan dr. Andi Rp 8.000.000.
Satu kali Ambil Penyerahan menghasilkan:

| Per penyerahan | dr. Budi | dr. Andi |
| --- | --- | --- |
| Utang `OUTSTANDING` | `APJM-…`, Rp 20.000.000 | `APJM-…`, Rp 8.000.000 |
| Item | "Jasa tenaga medis periode 2027-07", Rp 20.000.000 | idem, Rp 8.000.000 |
| Mutasi `PENGAKUAN` (tanggal 31 Juli 2027) | 0 → 20.000.000 | 0 → 8.000.000 |
| Outbox `PENGAKUAN-HUTANG-DOKTER` (`AccountingDate` 31 Juli 2027) | Rp 20.000.000 | Rp 8.000.000 |
| Penyerahan Medical Fee | `Acknowledged` | `Acknowledged` |

Ambil Penyerahan diulang (`JM-UAT-02`): tidak ada lagi penyerahan `Created`, jadi `acceptedCount = 0`. Penyerahan
`Withdrawn` milik dr. Sari (`JM-UAT-03`) tidak pernah terbaca.

## 3. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServicePayableIntakeService.cs` | Baru | Intake per penyerahan dalam satu transaksi (bagian 4); tanggal kewajiban = akhir periode jasa |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServicePayableIntakeWorker.cs` | Baru | `BackgroundService`, `PeriodicTimer`, berhenti sesudah satu baris log bila saklar mati |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServicePayableIntakeOptions.cs` | Baru | `Enabled = false`, `IntervalMinutes = 15`, `MaxPerCycle = 200`, `SystemActorUserId` |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServicePayableService.cs` | Baru | Daftar, detail (item, mutasi, pembayaran), status intake — dioptimalkan untuk data besar (bagian 6) |
| `Areas/Corporate/FinanceManagement/Payable/Controllers/FinanceMedicalServicePayablesController.cs` | Baru | 4 endpoint; membaca penanda `ReadPayeeIdentity` |
| `Areas/Corporate/FinanceManagement/Payable/Dtos/FinanceMedicalServicePayableDtos.cs` | Baru | Query, list item (+ `isPayeeNameMasked`), detail, item, mutasi, pembayaran, status intake, request/response intake |
| `Areas/Corporate/FinanceManagement/Payable/FinanceMedicalServicePayableExplicitPermissions.cs` | Baru | Penanda `ReadPayeeIdentity` |
| `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerMovementService.cs` | Diperbarui (+84/−1) | `RecordMedicalServicePayableMovementAsync` |
| `Repositories/Configurations/Corporate/FinanceManagement/Payable/FinMedicalServicePayableConfiguration.cs` | Diperbarui (+14) | Tiga index partial daftar (bagian 6) |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui (+4) | `AddScoped` dua service baru |
| `Program.cs` | Diperbarui (+7) | `Configure<FinanceMedicalServicePayableIntakeOptions>` (di luar blok worker); `AddHostedService<FinanceMedicalServicePayableIntakeWorker>` di dalam blok `runBackgroundJobs` |
| `appsettings.json` | Diperbarui (+5) | `Finance:MedicalServicePayableIntake` = `{ Enabled: false, IntervalMinutes: 15, MaxPerCycle: 200 }` |

Total: 7 berkas baru (1.134 baris), 5 berkas diperbarui (+114/−1). Perubahan migration, snapshot, dan Designer untuk
index tercatat di laporan `BE-FIN-149`.

## 4. Alur intake per penyerahan

| Langkah | Isi | Bila gagal |
| ---: | --- | --- |
| 1 | Ambil paling banyak `maxCount` penyerahan `Created`, urut dari yang paling lama (index Medical Fee `(Status, CreateDateTime)`), hanya kolom yang dipakai + `PeriodEnd` periode jasa | — |
| 2 | Transaksi `Serializable` + `pg_advisory_xact_lock("FIN_MSP_INTAKE_<ServiceFeeId>")`, supaya tombol dan worker tidak mengolah penyerahan yang sama | Kendala teknis → `ERROR` |
| 3 | Baca ulang status di dalam kunci; bukan `Created` lagi → tidak diolah | `SKIPPED` |
| 4 | Utang bersumber hasil jasa yang sama sudah ada → hanya `AcknowledgeAsync` (`FIN-VAL-328`, `X.T2`) | `SKIPPED` beralasan |
| 5 | Validasi: nilai > 0; jenis penerima `Doctor`/`Workforce`; periode terisi; penerima ada di data master; **periode jasa ditemukan** | `FailAsync` beralasan → `FAILED` (`X.T4`) |
| 6 | Buat `FinMedicalServicePayable` (`OUTSTANDING`, `Doctor`→`DOCTOR`, `Workforce`→`OTHER_PRACTITIONER`, `RecognizedAt` = sekarang) + satu item | — |
| 7 | Mutasi `PENGAKUAN` 0 → nilai, `BusinessDate` = tanggal kewajiban | — |
| 8 | Outbox `PENGAKUAN-HUTANG-DOKTER`, `AccountingDate` = tanggal kewajiban | Badan hukum utama tidak ada → `ERROR` dengan pesan outbox |
| 9 | `SaveChangesAsync`, lalu `AcknowledgeAsync(HandoffKey, ExpectedRowVersion)` di transaksi yang sama | Bentrok `RowVersion` → rollback → `ERROR` |
| 10 | Commit; kosongkan change tracker | — |

## 5. Endpoint

Base URL `/api/v1/corporate/finance-management/medical-service-payables`, grup `[Tags("Corporate / Finance Management / Medical Service Payable")]`.

| Method | Path | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | `[AccessPermission("FinanceMedicalServicePayable", "Read")]`; nama utuh bila juga berhak `ReadPayeeIdentity` | `periodCode`, `payeeReferenceId`, `status`, `search` (nomor utang/periode, maks. 100 karakter), `pageNumber`, `pageSize` (maks. 100) | `PagedResult<MedicalServicePayableListItem>` | 200, 403 |
| `GET` | `/{id}` | `FinanceMedicalServicePayable:Read`; nama utuh bila berhak `ReadPayeeIdentity` | — | `MedicalServicePayableDetail` (item, mutasi, pembayaran) | 200, 403, 404 |
| `GET` | `/intake-status` | `FinanceMedicalServicePayable:Read` | — | `pendingCount`, `pendingAmount`, `workerEnabled`, `lastRunAt` | 200, 403 |
| `POST` | `/intake` | `[AccessPermission("FinanceMedicalServicePayable", "Intake")]` | `maxCount` (1–500, bawaan 200; badan boleh kosong) | `acceptedCount`, `failedCount`, `skippedCount`, `errorCount`, `items[]` | 200, 400, 403 |

**Contoh satu baris daftar** — tanpa `ReadPayeeIdentity`:
`{ "payableNumber": "APJM-20270805-…", "periodCode": "2027-07", "payeeDisplayName": "B**** S*****", "isPayeeNameMasked": true, "outstandingAmount": 20000000 }`;
dengan `ReadPayeeIdentity`: `"payeeDisplayName": "Budi Santoso", "isPayeeNameMasked": false`.

## 6. Efisiensi query GET untuk data besar (permintaan pemilik 4 Desember 2026)

| Query | Sebelum | Sesudah |
| --- | --- | --- |
| Daftar: kolom yang dibaca | Entity utuh dimuat lalu dipetakan | Proyeksi 13 kolom langsung di SQL (`Select(ToRow)`), `AsNoTracking` |
| Daftar: urutan bawaan `RecognizedAt` turun | Tanpa index → pindai seluruh tabel + sort | Index partial `IX_FinMedicalServicePayable_RecognizedAt_Id` (`RecognizedAt`, `Id`) `WHERE "IsDelete" = false` — dibaca mundur, berhenti di `pageSize` baris |
| Daftar: filter `periodCode` | Index yang ada berawalan `PayeeType`, tidak terpakai | `IX_FinMedicalServicePayable_PeriodCode_RecognizedAt` — filter dan urutan dari satu index |
| Daftar: filter `payeeReferenceId` | Idem | `IX_FinMedicalServicePayable_PayeeReferenceId_RecognizedAt` |
| Daftar: pencarian | `ToLower().Contains()` pada dua kolom | `ILIKE` PostgreSQL, wildcard pengguna (`%`, `_`, `\`) di-escape, panjang dibatasi 100 karakter |
| Daftar: halaman kosong | Query halaman tetap dijalankan | Dilewati bila total 0 atau halaman di luar jangkauan |
| Nama penerima | Satu query dokter dengan `OR` pada dua kolom | Paling banyak 3 query IN-list per halaman (maks. 100 Id) pada kunci ber-index; query dokter-per-profil hanya untuk profil yang tidak punya data pegawai |
| Detail | Entity + `Include` | Proyeksi baris utang; item, mutasi, dan pembayaran masing-masing satu query proyeksi lewat index FK-nya |
| `lastRunAt` | `OrderByDescending().First()` tanpa index | `MAX(RecognizedAt)` pada index `RecognizedAt_Id` |
| Status intake | — | `COUNT` lalu `SUM` hanya bila ada penyerahan, keduanya lewat index `(Status, CreateDateTime)` milik Medical Fee |

**Yang sengaja belum dilakukan:**

- Pencarian `ILIKE '%…%'` tetap memindai baris yang lolos filter lain. Index trigram (`pg_trgm` + GIN) membutuhkan extension database dan keputusan DBA, jadi baru diusulkan.
- Paginasi tetap `pageNumber`/`pageSize` sesuai kontrak. `OFFSET` pada halaman yang sangat dalam tetap mahal; paginasi keyset membutuhkan perubahan kontrak.

## 7. Delta terhadap kontrak dan kartu (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| Penanda hak akses baru `FinanceMedicalServicePayable : ReadPayeeIdentity` dan field `isPayeeNameMasked` | Keputusan pemilik 4 Desember 2026. `permission-audit-matrix.md` X dan `api-contract.md` X belum memuatnya |
| `AccountingDate` dan `BusinessDate` mutasi = akhir periode jasa | Keputusan pemilik 4 Desember 2026 |
| Finance membaca `MdfServiceFee.Period.PeriodEnd` (baca-saja, lewat navigasi penyerahan) | Penyerahan tidak membawa tanggal akhir periode, dan `PeriodCode` berformat bebas. Preseden: `PayrollMedicalFeeIntakeService` membaca `MdfServiceFee` + `Period` langsung. Integrasi X hanya menyebut "baca `MdfFinanceHandoff`" |
| Penolakan baru: periode jasa tidak ditemukan → `FailAsync` | Tanpa periode, tanggal kewajiban tidak dapat ditentukan |
| Tiga index daftar ditambahkan ke migration `BE-FIN-149` | Permintaan efisiensi pemilik. Migration itu belum diterapkan, jadi tidak ada migration baru |
| `errorCount` dan hasil `ERROR` pada respons intake | Kendala teknis bukan penolakan data; penyerahan tetap `Created` untuk dicoba lagi |
| `skippedCount` mencakup "utang sudah ada" dan "status berubah" | Alasan per item membedakan keduanya |
| `lastRunAt` = utang terakhir diterima | Tidak ada tabel riwayat proses |
| Mutasi detail diurutkan menurut waktu dicatat (`OccurredAt`), bukan `BusinessDate` | Sejalan dengan index `(MedicalServicePayableId, OccurredAt)`. Sesudah keputusan tanggal kewajiban, `BusinessDate` mutasi bisa lebih awal dari waktu dicatatnya |
| Penulis mutasi di `FinanceSubledgerMovementService` | Satu-satunya penulis buku mutasi Finance (`FIN-DES-079`); dipakai ulang `BE-FIN-154` |
| Penerimaan tidak memeriksa jalur bayar (`PaymentRoute`) | Pengamannya aturan rilis: saklar dinyalakan hanya sesudah `BE-MDF-024` |
| Nomor utang `APJM-yyyyMMdd-<guid>` | Kontrak tidak menetapkan format |

## 8. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Per penyerahan `Created`: utang + item + mutasi `PENGAKUAN` + outbox + ACK dalam satu transaksi | Terpenuhi menurut review | Bagian 4 langkah 2–10 |
| (2) `Withdrawn` tidak pernah dibaca | Terpenuhi menurut review | Kueri langkah 1 dan pemeriksaan ulang langkah 3 hanya menerima `Created` |
| (3) Ulang → nol utang baru | Terpenuhi menurut review | Langkah 4 + unique `IX_FinMedicalServicePayable_SourceFee` |
| (4) Tidak sah → `FailAsync` beralasan | Terpenuhi menurut review | Langkah 5; enam pemeriksaan (tujuh kalimat alasan), semuanya ≥ 10 karakter |
| (5) Worker mati secara bawaan; `POST /intake` tetap berjalan | Terpenuhi | `Enabled = false` di opsi dan `appsettings.json`; endpoint tidak memeriksa saklar |
| (6) Daftar/detail/intake-status sesuai kontrak dan hak akses | Terpenuhi dengan delta | Bagian 5–7 |

## 9. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus |
| Review diff dan scope | 7 berkas baru, 5 berkas diperbarui; tidak menyentuh `FinancePaymentService` atau model |
| Kecocokan atribut akses | 4/4 endpoint cocok; penanda `ReadPayeeIdentity` menunjuk `moduleCode` dan resource yang sama dengan `[AccessController]` |
| Bentrok nama tipe antar-namespace yang diimpor | 0 bentrok |
| Panjang nama index baru | Semua ≤ 57 karakter (batas PostgreSQL 63) |
| Designer `BE-FIN-149` = snapshot sesudah index ditambahkan | `PASS` (identik, perbandingan string penuh) |
| `appsettings.json` valid | `PASS` |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| UAT `JM-UAT-01`..`03`, `X.T1`..`X.T4` | **NOT RUN** — butuh build, `BE-FIN-149` diterapkan, dan data uji |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

## 10. Langkah uji pemilik (sesudah `dotnet build` dan `BE-FIN-149` diterapkan)

1. Akses Role: centang `FinanceMedicalServicePayable` › `Read` dan `Intake` untuk peran AP; `Read Payee Identity` hanya untuk peran yang boleh melihat nama utuh.
2. `GET /intake-status` → `workerEnabled: false`, `pendingCount` = jumlah penyerahan `Created`.
3. `POST /intake` dengan `{}` → `JM-UAT-01`. Periksa utang, item, mutasi `PENGAKUAN` (tanggal = akhir periode jasa), outbox `PENGAKUAN-HUTANG-DOKTER` (`AccountingDate` = akhir periode jasa), dan penyerahan `Acknowledged`.
4. Ulangi `POST /intake` → `acceptedCount: 0` (`JM-UAT-02`). Penyerahan `Withdrawn` tetap tidak menjadi utang (`JM-UAT-03`).
5. `GET /` tanpa `ReadPayeeIdentity` → nama tersamar, `isPayeeNameMasked: true`; dengan hak itu → nama utuh.
6. `POST /intake` dengan `{ "maxCount": 0 }` → 400.
7. (Pilihan) Tutup periode akuntansi Juli di Accounting, lalu terima jasa periode Juli → kejadian tetap `AccountingDate` 31 Juli; Accounting membukukannya ke periode terbuka berikutnya atau menahannya.
8. (Pilihan, efisiensi) `EXPLAIN` kueri daftar tanpa filter dan dengan `periodCode` → memakai `IX_FinMedicalServicePayable_RecognizedAt_Id` / `_PeriodCode_RecognizedAt` setelah tabel berisi cukup data.

## 11. Risiko

| Hal | Penjelasan | Pemilik |
| --- | --- | --- |
| **Menyalakan saklar terlalu dini** | Sebelum `BE-MDF-024`, penyerahan milik pegawai lama dapat menjadi utang Finance (dibayar dua kali bersama slip gaji) | Pemilik (aturan rilis `MVP-J3`) |
| Selisih subledger vs buku besar untuk periode tertutup | Mutasi bertanggal 31 Juli masuk posisi subledger Juli, sementara jurnalnya dipindah Accounting ke periode terbuka berikutnya. Pola yang sama sudah berlaku pada utang supplier bertanggal faktur lampau; ditangani rekonsiliasi akun kontrol | Accounting |
| Periode jasa yang berakhir sesudah hari diterima | Tanggal kewajiban jatuh di masa depan; mutasi dan kejadian bertanggal ke depan. Tidak dibatasi karena keputusan menetapkan tanggal periode jasa | Pemilik Finance/Medical Fee |
| Penyerahan yang terus `ERROR` | Dicoba ulang tiap siklus di urutan depan; bila ≥ `MaxPerCycle`, penyerahan lain tertahan | Operasional |
| Tanpa migration `BE-FIN-149` | Intake gagal (`ERROR`) dan layar pembayaran galat | Pemilik |

## 12. Catatan penutup

| Hal | Isi |
| --- | --- |
| Migration / database | Tidak ada migration baru; tiga index masuk migration `BE-FIN-149` yang belum diterapkan. Tidak ada eksekusi database |
| Dokumen blueprint yang perlu menyusul | `contracts/permission-audit-matrix.md` X (`ReadPayeeIdentity`), `contracts/api-contract.md` X (`isPayeeNameMasked`, `errorCount`), `contracts/integration-contract.md` X (tanggal akuntansi = akhir periode jasa; baca `PeriodEnd`), `00-interview-decisions.md` (tiga keputusan 4 Desember 2026). Di luar wewenang builder; perlu `MODULE BLUEPRINT MODE` |
| Perubahan sampingan | `NONE` |
| Interupsi | Satu — permintaan efisiensi query GET di tengah putaran 2; diterapkan pada service baca dan index (bagian 6) |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik, tabel gelombang, tabel task, register, traceability `FR-FIN-285`..`287` |
| Langkah berikutnya | Pemilik: build, terapkan `BE-FIN-149`, langkah uji bagian 10, lalu task ini dapat dinaikkan ke ✅. Source berikutnya: `BE-FIN-151` dan `FE-FIN-108` |
