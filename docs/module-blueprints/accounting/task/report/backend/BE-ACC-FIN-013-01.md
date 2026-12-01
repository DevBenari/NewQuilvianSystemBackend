# Laporan Perubahan Backend — `BE-ACC-FIN-013-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-013-01` |
| Judul | Versi anggaran: tabel, buat, rincian, ubah keterangan, hapus |
| Slice | `FIN-6` — fondasi anggaran Accounting (ACC-FIN-013) |
| Roadmap | `roadmap/backend-roadmap-finishing.md` revisi 4, kartu `BE-ACC-FIN-013-01` |
| Trace | `ACC-DEC-159`, `185`, `186`, `190`, `193`, `196`, `197` butir 4 dan 7, `198`, `199` butir 1; `ACC-VALIDATION-0.15` `VAL-BGT-01`..`03`, `09`, `15`; `ACC-STATE-0.7` bagian 6; `ACC-PERMISSION-0.11`; kamus data bagian 23 |
| Contract version | `ACC-API-0.20` — `approved` (`GATE-DESAIN-1201`, Rizki, 1 Desember 2026) |
| Dependency | Tidak ada task prasyarat. Izin migration `AddAccountingBudget` diberikan Rizki 1 Desember 2026 |
| Klasifikasi | `MEDIUM` — tiga entity baru + migration (dibuat Rizki), satu controller dan satu service baru, satu baris `Program.cs`; tidak menyentuh alur lama |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/AccountingManagement/Budget/**`, `Repositories/Configurations/Corporate/AccountingManagement/Budget/**`, satu baris `Program.cs`, `docs/module-blueprints/accounting/**` (laporan, roadmap, traceability). Frontend: hanya skrip uji di `test-with-agy/accounting/fin-013-01-20261201/` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `97ff725b` (branch `rizkiG`, sesudah merge integration #386) |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **Selesai (development)** — AC-1..AC-9 `RUNTIME VERIFIED`: uji API J0–J10 13/13, Akses Role 1/1, berkas migration diperiksa. Migration `20261201032053_AddAccountingBudget` dibuat dan diterapkan Rizki; build Rizki `PASS` (`dotnet run --no-build` menyala, 1 Desember 2026 ±10.25 WIB). UAT `F53`, `F54`, `F67` (Draft), `F68` milik tim UAT |

---

## 1. Masalah yang diperbaiki

Accounting belum punya tempat menyimpan anggaran. Target pendapatan dan rencana beban per tahun
hanya bisa dicatat di luar aplikasi (misalnya Excel), sehingga laporan realisasi lawan target
(`008-05`) tidak punya data untuk dibandingkan. Task ini membuat fondasi datanya: tiga tabel anggaran,
serta lima endpoint untuk membuat versi pertama anggaran sebuah tahun buku, melihat daftar dan
rinciannya, mengubah keterangan, dan menghapusnya selagi masih Draft.

Contoh: staf anggaran membuat "Anggaran 2026" untuk PT Metropolitan Medical Centre. Sistem
memberinya versi 1 berstatus Draft dengan dua belas bulan bernilai Rp 0, karena baris anggaran baru
diisi di task berikutnya (`013-02`).

---

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi | Aturan |
|---|---|---|---|
| 1 | Staf anggaran (`Budget : Create`) | Memilih tahun buku lalu menekan Buat | Tahun buku harus sudah punya dua belas periode; badan hukum = badan hukum utama yang sedang dipakai Accounting |
| 2 | Sistem | Mengunci badan hukum × tahun, memastikan tahun itu belum punya versi, lalu menyimpan versi 1 Draft | Dua permintaan serentak: hanya satu berhasil, yang lain `409` |
| 3 | Siapa pun dengan `Budget : Read` | Melihat daftar (tahun turun, versi turun) dan rincian | Rincian membawa total per bulan, baris, riwayat, dan tombol yang boleh dipakai |
| 4 | Staf (`Budget : Update`) | Mengubah keterangan | Hanya Draft/Ditolak |
| 5 | Staf (`Budget : Delete`) | Menghapus versi | Hanya Draft/Ditolak; hapus lunak, sesudahnya tahun itu boleh dibuat ulang sebagai versi 1 |

**Jalur tidak normal.** Tahun belum dibangkitkan → `422` dengan petunjuk ke layar Periode
Akuntansi. Tahun sudah punya versi → `409` dengan saran membuka versi yang ada atau membuat revisi.
Versi tidak ada atau milik badan hukum lain → `404`. Mengubah/menghapus versi Diajukan, Disetujui,
atau Digantikan → `409` "Anggaran berstatus … tidak dapat diubah/dihapus." (status itu baru dapat
terjadi mulai `013-03`).

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`
(baris `Corporate | AccountingManagement / Accounting | Acc | ACTIVE`); `rules/backend/TASK_RULES.md`,
`DATABASE_RULES.md`, `REPORT_TEMPLATE.md`; desain `02-backend-architecture.md` bagian 28, kamus data
bagian 23, `ACC-API-0.20`, `ACC-VALIDATION-0.15`; pola pembanding `JournalController`,
`AccJournalService` (`GetPagedAsync`, `DeleteAsync`, `AmbilNamaAktorAsync`, `PetakanRincianAsync`),
`AccJournal`/`AccJournalApproval` beserta konfigurasinya, `AccountingLegalEntityGuard`,
`AccountingServiceResult`, `AccChartOfAccountService.Code.cs` (kunci advisory),
`AccAccountingPeriod`, `AccountingPeriodStatus`, `AccountType`, `NormalBalance`, `MstCostCenter`,
`MstLegalEntity`, `tooling/qbe/Invoke-QbeConformanceCheck.ps1`, `Migrations/ApplicationDbContextModelSnapshot.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AccountingManagement/Budget/Enums/BudgetStatus.cs` | Baru — `Draft = 1`, `Submitted = 2`, `Approved = 3`, `Rejected = 4`, `Superseded = 5` |
| `Areas/Corporate/AccountingManagement/Budget/Enums/BudgetApprovalAction.cs` | Baru — `Submitted = 1`, `Withdrawn = 2`, `Approved = 3`, `Rejected = 4` (dipakai mulai `013-03`, dibuat sekarang karena tabelnya ikut migration yang sama) |
| `Areas/Corporate/AccountingManagement/Budget/Models/AccBudget.cs` | Baru — satu versi anggaran, kolom persis kamus data 23.1 |
| `Areas/Corporate/AccountingManagement/Budget/Models/AccBudgetLine.cs` | Baru — akun × unit biaya × `Amount01`..`Amount12`, kamus data 23.2 |
| `Areas/Corporate/AccountingManagement/Budget/Models/AccBudgetApproval.cs` | Baru — riwayat aksi, kamus data 23.3 |
| `Repositories/Configurations/Corporate/AccountingManagement/Budget/AccBudgetConfiguration.cs` | Baru — tiga index unik bernama (versi; satu Disetujui `BudgetStatus = 3`; satu dalam proses `BudgetStatus IN (1, 2, 4)`, semuanya bersaring `IsDelete = false`), index `BudgetStatus` dan `SourceBudgetId`, FK `Restrict` ke `MstLegalEntity` dan ke diri sendiri |
| `Repositories/Configurations/Corporate/AccountingManagement/Budget/AccBudgetLineConfiguration.cs` | Baru — presisi 18,2 bawaan 0, unik `(BudgetId, AccountId, CostCenterId)` bersaring, FK `Cascade` ke anggaran, `Restrict` ke akun dan unit biaya |
| `Repositories/Configurations/Corporate/AccountingManagement/Budget/AccBudgetApprovalConfiguration.cs` | Baru — FK `Cascade` ke anggaran, index `BudgetId` |
| `Areas/Corporate/AccountingManagement/Budget/DTOs/BudgetDtos.cs` | Baru — `BudgetPagedQuery`, `CreateBudgetRequest`, `UpdateBudgetHeaderRequest`, `BudgetListResponse`, `BudgetDetailResponse`, `BudgetMonthTotalResponse`, `BudgetLineResponse`, `BudgetApprovalResponse`, `BudgetActorPermissions` |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.cs` | Baru — `GetPagedAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateHeaderAsync`, `DeleteAsync`; kunci `ACC_ANGGARAN_{LegalEntityId:N}_{FiscalYear}` dalam transaksi; tangkapan pelanggaran unik `23505` → `409` |
| `Areas/Corporate/AccountingManagement/Budget/Controllers/BudgetController.cs` | Baru — modul akses `ACCOUNTING_BUDGET`, lima action, log `Budget.Create/Update/Delete` |
| `Program.cs` | Satu baris `AddScoped<…Budget.Services.AccBudgetService>()` di blok CORPORATE - ACCOUNTING (nama lengkap supaya tidak perlu baris `using` kedua) |
| `docs/module-blueprints/accounting/task/report/backend/BE-ACC-FIN-013-01.md` | Laporan ini |
| `docs/module-blueprints/accounting/roadmap/*-finishing.md`, `requirement-traceability-finishing.md` | Tanda ✅ dan tautan laporan |

Nol baris komentar pada kode baru. `ApplicationDbContext` tidak disentuh: konfigurasi terbaca otomatis
oleh `ApplyConfigurationsFromAssembly`, service memakai `_db.Set<T>()` (desain bagian 28.3 dan 28.14).

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Lima endpoint baru sesuai `ACC-API-0.20`; tidak ada endpoint lama yang berubah |
| Database | Tiga tabel baru `AccBudget`, `AccBudgetLine`, `AccBudgetApproval`. Migration `20261201032053_AddAccountingBudget` dibuat dan diterapkan Rizki sendiri, 1 Desember 2026. Migration itu **juga memuat `PhmStockOpname` dan `PhmStockOpnameLine`** (lihat bagian 7) atas keputusan Rizki; pemiliknya dikabari lewat `docs/module-blueprints/logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md` |
| Keamanan/Auth | Resource baru `Budget` (Read, Create, Update, Delete; Approve menyusul `013-03`). `[AccessPermission]` argumen pertama = `ControllerName` `Budget`, argumen kedua = argumen pertama `[AccessAction]`. Tanpa hardcode peran. `AvailableActions` disaring status dan hak pengguna (pola `JournalController.AmbilIzinAsync`) |

---

## 4. Dokumentasi endpoint

#### Corporate / Accounting / Budget

Base URL `api/v1/corporate/accounting/budgets`.

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar versi anggaran badan hukum (`LegalEntityId` wajib; saring `FiscalYear`, `Status`; `PageSize` 1–100, bawaan 25) | `Budget : Read` |
| `GET` | `/{id}` | Rincian: kepala, `MonthTotals` dua belas butir, `Lines`, `Approvals`, `LockedMonths` (kosong sampai `013-04`), `AvailableActions` | `Budget : Read` |
| `POST` | `/` | Buat versi 1 Draft — `201` | `Budget : Create` |
| `PUT` | `/{id}` | Ubah keterangan (≤ 500) | `Budget : Update` |
| `DELETE` | `/{id}` | Hapus lunak versi Draft/Ditolak | `Budget : Delete` |

Contoh `POST /` → `201`, pesan "Anggaran 2026 versi 1 dibuat.":

```json
{ "legalEntityId": "<badan hukum utama>", "fiscalYear": 2026, "description": "Anggaran operasional 2026" }
```

**Total per jenis.** Nilai baris disimpan dalam arah saldo normal akun (`ACC-DEC-197` butir 1). Saat
dijumlah, akun Pendapatan bersaldo normal Kredit dan akun Beban bersaldo normal Debit ditambahkan,
sedangkan akun kontra (mis. potongan pendapatan bersaldo normal Debit) dikurangkan. Contoh: 4-1001
Rp 100.000.000 + potongan 4-9001 Rp 5.000.000 → Pendapatan bulan itu Rp 95.000.000. Jalur hitung ini
sudah ada di rincian dan daftar, tetapi baru dapat diuji sesudah baris dapat disimpan (`013-02`).

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE Strict `-Path` untuk 11 berkas baru + `Program.cs` | 12/12 `Final result: PASS`, `VIOLATION: 0` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict`, 1 Desember 2026 |
| Pencocokan entity source lawan snapshot (skrip baca-saja) | Source 1103 entity, snapshot 1098. Yang belum ada di snapshot: `AccBudget`, `AccBudgetApproval`, `AccBudgetLine`, **`PhmStockOpname`, `PhmStockOpnameLine`**. Yang ada di snapshot tapi tidak di source: nihil | `PASS` (temuan dilaporkan) | Bagian 7 |
| `GET /v1/health-services/pharmacy-management/stock-opnames` (baca-saja, akun SuperAdmin) | `503` "tabel PhmStockOpname dan PhmStockOpnameLine belum dibuat di basis data (migrasi belum dijalankan)" | `EXISTING / ENVIRONMENT ISSUE` | `test-with-agy/accounting/fin-013-01-20261201/00-cek-tabel-phm.mjs` |
| `dotnet ef migrations add AddAccountingBudget` (Rizki) | `20261201032053_AddAccountingBudget.cs` + Designer; snapshot `+677 −0` | `PASS` | Pemeriksaan agent, bagian 6 AC-1 |
| `dotnet ef database update` (Rizki) | Migration terakhir di daftar `20261201032053_AddAccountingBudget` | `PASS` | Tangkapan terminal Rizki |
| Build + jalankan (Rizki) | `dotnet run --no-build` menyala; hanya peringatan lama Turnstile `SecretKey` kosong (bukan dari task ini) | `PASS` | Tangkapan terminal Rizki |
| `GET stock-opnames` sesudah migration | `200` "Daftar stock opname berhasil diambil." (sebelumnya `503`) | `PASS` | `00-jajak.mjs` |
| Uji API J0–J10 (`01-uji-api.mjs`, SuperAdmin + akun penyetuju uji tanpa hak `Budget`) | **13/13 `PASS`** | `PASS` | `01-uji-api.json`, `01-kutipan-log.txt` |
| Akses Role (`GET /administrator/setting/role-access/resources`) | Modul `ACCOUNTING_BUDGET` "Corporate / Accounting Budget", 1 controller `Budget`, 4 aksi | `PASS` | `02-akses-role.json` |

Rincian uji API (tahun uji 2026, badan hukum utama; tahun tanpa periode 2028):

| ID | AC | Hasil sebenarnya |
|---|---|---|
| J0 | prasyarat | Tahun berperiode lengkap di DB dev: 2019, 2020, 2026, 2031; belum ada anggaran 2026 |
| J1 | AC-2 | `201` "Anggaran 2026 versi 1 dibuat.", versi 1, status Draft, 12 bulan bernilai 0, baris/riwayat/bulan terkunci kosong, `AvailableActions` `["update","delete"]` |
| J2 | AC-2 | `409` "Anggaran 2026 sudah punya versi. Buka versi yang ada atau buat revisi dari versi yang disetujui." |
| J3 | AC-3 | `422` "Tahun buku 2028 belum dibangkitkan. Bangkitkan periodenya di layar Periode Akuntansi lebih dahulu." |
| J3b | negatif | Tanpa tahun `400`; badan hukum bukan utama `400` |
| J4 | AC-4 | Daftar 2026 = 1 versi, total Pendapatan/Beban 0, 0 baris; saring status Diajukan 0; tanpa `LegalEntityId` `400`; rincian `200` |
| J5 | AC-5 | `PUT` `200` "Keterangan anggaran 2026 versi 1 diubah.", terbaca ulang; 501 karakter `400` |
| J5b | negatif | Id acak: `GET` `404` "Anggaran tidak ditemukan.", `DELETE` `404` |
| J6 | AC-6 | `DELETE` `200` "Anggaran 2026 versi 1 dihapus."; `GET` sesudahnya `404`; daftar kosong |
| J7 | AC-6, AC-9 | Dua `POST` serentak sesudah hapus → `[201, 409]`; yang berhasil versi 1 |
| J8 | AC-7 | Akun tanpa hak `Budget`: `GET`, `GET {id}`, `POST`, `PUT`, `DELETE` semuanya `403` |
| J9 | pembersihan | Versi hasil J7 dihapus; sisa anggaran 0 |
| J10 | AC-8 | 10 baris log `Corporate.Accounting.Budget`: dibuat, diubah, dihapus (Info) + `409`/`422` (Warning); tanpa nominal |

Uji manual: `PASS` lewat skrip API agent terhadap backend yang dinyalakan Rizki.

**Tidak dijalankan:** unit test (kesepakatan kerja Rizki, `ACC-DEC-081`). Data uji: dua baris
`AccBudget` 2026 terhapus lunak (`IsDelete = true`) tertinggal di DB dev — tidak terlihat di aplikasi
dan tidak menghalangi pembuatan anggaran 2026 berikutnya (index unik bersaring `IsDelete = false`).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Migration hanya memuat tiga `CreateTable` + index bagian 28.10; snapshot hanya bertambah tiga blok entity anggaran; `ApplicationDbContext` tidak berubah | Terpenuhi dengan penyimpangan yang disetujui Rizki: `20261201032053_AddAccountingBudget.cs` berisi 5 `CreateTable` (`AccBudget`, `AccBudgetApproval`, `AccBudgetLine` + `PhmStockOpname`, `PhmStockOpnameLine`), 18 `CreateIndex`, `Down` 5 `DropTable` (anak dulu); **nol** operasi lain (tanpa `AddColumn`/`AlterColumn`/`DropColumn`/`Sql`). Kolom, FK (`Restrict`/`Cascade`), dan tiga index unik bersaring anggaran persis bagian 28.10. Snapshot `+677 −0`. FK Phm merujuk `MstDrugStorageLocation`, `MstDrug`, `PhmDrugBatch`, `PhmDrugStockBalance`, `PhmDrugStockMutation` yang sudah ada di snapshot sebelumnya. `ApplicationDbContext` tidak berubah | Berkas migration (dibuat Rizki 1 Desember 2026 10:20 WIB), `git diff --numstat` snapshot |
| AC-2 `POST` 2026 → `201` v1 Draft; ulang → `409` (`F53`) | Terpenuhi | J1, J2 |
| AC-3 Tahun tanpa periode → `422` (`F54`) | Terpenuhi | J3 (2028) |
| AC-4 Daftar tersaring dan terurut; rincian v1 sesuai contoh | Terpenuhi | J1, J4 |
| AC-5 `PUT` Draft → `200`; 501 karakter → `400` | Terpenuhi | J5 |
| AC-6 `DELETE` Draft → `200`; `GET` → `404`; buat ulang → `201` v1 (`F67` Draft) | Terpenuhi | J6, J7 |
| AC-7 Tanpa `Budget : Read` → `403`; modul `ACCOUNTING_BUDGET` di Akses Role dengan Read/Create/Update/Delete | Terpenuhi | J8; `02-akses-role.json` (1 controller, 4 aksi) |
| AC-8 Log `Budget.Create/Update/Delete` memuat tahun dan versi di teks pesan, tanpa nominal | Terpenuhi | J10, `01-kutipan-log.txt` |
| AC-9 Dua `POST` serentak → satu `201`, satu `409` | Terpenuhi | J7 |
| DoD: laporan, roadmap, traceability | Terpenuhi — tidak ada butir DoD yang dikecualikan | Berkas ini; roadmap dan traceability bertanda ✅ |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Peringatan lama saat backend menyala: Turnstile `SecretKey` kosong (pendaftaran online) — bukan dari task ini |
| Masalah yang diketahui | **Tabel Stock Opname ikut migration anggaran** (sesudah migration: `availability` Stock Opname `READY`, `03-cek-stock-opname.json`; laporan untuk pemiliknya: `logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md`). `PhmStockOpname` dan `PhmStockOpnameLine` (commit `3b9c6f84`, BenariDev02, 26 November 2026, terbawa merge integration) punya model, konfigurasi, dan `DbSet`, tetapi tidak punya migration dan tidak ada di snapshot; DB dev menjawab `503` karena tabelnya belum ada. Rizki memutuskan 1 Desember 2026: migration `AddAccountingBudget` dipakai apa adanya (3 tabel Acc + 2 tabel Phm) dan **pemilik Stock Opname dikabari** supaya tidak membuat migration Phm ganda — preseden 19 November 2026 (tabel HR di `AddAssetMovement`) |
| Risiko tersisa | **Migration ganda Stock Opname di branch `Yasmina`**: `20261130062236_AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname` (commit `1ac53dd1`, 30 November 2026) juga membuat `PhmStockOpname`/`PhmStockOpnameLine` dengan isi identik. Bila masuk integration apa adanya, database baru menjalankan migration Yasmina lebih dulu lalu `AddAccountingBudget` gagal `42P07` dan tabel anggaran tidak terbentuk. Keputusan Rizki 1 Desember 2026: `AddAccountingBudget` dipertahankan (sudah di integration), Yasmina membuang bagian Phm dari migration-nya sebelum merge — rincian di `logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md` bagian 5.1. Branch deploy belum memuat keduanya. Jalur hitung total per jenis (termasuk akun kontra) baru teruji di `013-02` |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Seluruh perubahan task ini di-commit dan di-push Rizki: `e3ae3c3c` "membuat model baru dan migration baru AddAccountingBudget", digabung ke `QuilvianIntegrationBackend` lewat PR #388 dan kembali ke `rizkiG` (`fe60fcaa`), 1 Desember 2026. Pembaruan laporan ini dan `logistik/evidence/07-…md` sesudahnya belum di-commit. Frontend: skrip uji `test-with-agy/accounting/fin-013-01-20261201/` (tidak dilacak) |
| Langkah berikutnya | `FE-ACC-FIN-013-01` (menu, daftar, buat, rincian) lewat `build-module-frontend`; lalu `BE-ACC-FIN-013-02` |
