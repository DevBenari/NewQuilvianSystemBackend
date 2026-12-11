# Tabel Stock Opname sudah dibuat lewat migration Accounting `AddAccountingBudget`

| Field | Nilai |
|---|---|
| Untuk | (1) Pemilik dan developer Stock Opname — Ikbal (task `FIN-LGS-083`..`094`, commit `3b9c6f84`); (2) Yasmina — pemilik migration `20261130062236_AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname` |
| Dari | Rizki — pemilik modul Accounting |
| Tanggal | 1 Desember 2026 |
| Migration yang berlaku | `Migrations/20261201032053_AddAccountingBudget.cs` — sudah di `QuilvianIntegrationBackend` (commit `e3ae3c3c`, PR #388, 1 Desember 2026 10.33 WIB) |
| Keputusan | Rizki, 1 Desember 2026: **`AddAccountingBudget` menjadi satu-satunya migration yang membuat `PhmStockOpname` dan `PhmStockOpnameLine`.** Migration lain yang juga membuat kedua tabel itu wajib membuang bagian Phm-nya sebelum masuk integration |

## 1. Apa yang terjadi

Laporan logistik (`task/report/FIN-LGS-LAPORAN-FINISHING.md`, bagian *Stock Opname — transaksi sesi dan
integrasi halaman*) mencatat langkah tertunda nomor 1: **migrasi tabel `PhmStockOpname` dan
`PhmStockOpnameLine`**. Selama itu belum dilakukan, setiap endpoint sesi menjawab `503 PHM039`.

Model Stock Opname masuk ke integration lewat commit `3b9c6f84` **tanpa migration**. EF Core selalu
membandingkan **seluruh** model aplikasi dengan snapshot, bukan per modul. Akibatnya, siapa pun yang membuat
migration sesudah itu otomatis ikut membawa dua tabel Stock Opname, dan itu terjadi dua kali:

| Migration | Pemilik | Tanggal | Isi selain Phm | Posisi |
|---|---|---|---|---|
| `20261130062236_AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname` | Yasmina (commit `1ac53dd1`) | 30 November 2026 16.24 | `MstDirectPaymentThresholdProposal`, `MstDirectPaymentThresholdEvent` | Hanya di branch `Yasmina`; **belum** di integration |
| `20261201032053_AddAccountingBudget` | Rizki | 1 Desember 2026 10.20 | `AccBudget`, `AccBudgetLine`, `AccBudgetApproval` | **Sudah** di integration dan diterapkan di DB dev Rizki |

Bagian Stock Opname di kedua migration **identik**, karena sama-sama dihasilkan EF dari model dan
konfigurasi yang sama (`PhmStockOpnameConfiguration`, `PhmStockOpnameLineConfiguration`) tanpa disunting.
Branch `Ikbal` sendiri (commit terakhir `971af33a`, 27 November 2026) **tidak** punya migration Stock Opname.

## 2. Mengapa hanya satu yang boleh dipertahankan

Bila keduanya masuk integration, ada dua migration yang sama-sama menjalankan `CreateTable "PhmStockOpname"`:

| Lingkungan | Yang terjadi |
|---|---|
| Database baru, misalnya staging sesudah deploy | Migration Yasmina (30 November) jalan lebih dulu. `AddAccountingBudget` lalu gagal `42P07 relation "PhmStockOpname" already exists`, transaksinya dibatalkan, dan **tabel anggaran ikut tidak terbentuk** |
| DB dev Rizki | `AddAccountingBudget` sudah diterapkan, jadi migration Yasmina yang gagal |

Karena `AddAccountingBudget` sudah ada di integration dan sudah diterapkan, migration itulah yang dipertahankan.

## 3. Isi bagian Stock Opname di `AddAccountingBudget`

| Tabel | Yang dibuat |
|---|---|
| `PhmStockOpname` | Seluruh kolom model; check constraint `CK_PhmStockOpname_RejectedHasReason`; FK `Restrict` ke `MstDrugStorageLocation` dan ke dirinya sendiri (`PreviousStockOpnameId`); index unik `IX_PhmStockOpname_OpnameNumber` (bersaring `IsDelete = false`) dan `UX_PhmStockOpname_ActiveLocation` (bersaring `Status IN (1, 2) AND IsDelete = false`); index `PreviousStockOpnameId`, `Status`, `(StorageLocationId, OpnameDate)` |
| `PhmStockOpnameLine` | Seluruh kolom model; check constraint `CK_PhmStockOpnameLine_PhysicalNotNegative` dan `CK_PhmStockOpnameLine_TypeMatchesBalance`; FK `Restrict` ke `PhmStockOpname`, `MstDrug`, `PhmDrugBatch`, `PhmDrugStockBalance`, `PhmDrugStockMutation`; index unik `AdjustmentMutationId` (bersaring tidak kosong), `(StockOpnameId, DrugStockBalanceId)`, `(StockOpnameId, LineNumber)`; index `DrugBatchId`, `DrugId`, `DrugStockBalanceId` |

Tidak ada operasi lain pada tabel mana pun (tanpa `AddColumn`, `AlterColumn`, `DropColumn`, maupun SQL manual).

## 4. Bukti di DB dev Rizki

| Pemeriksaan (akun SuperAdmin) | Sebelum migration | Sesudah migration |
|---|---|---|
| `GET /api/v1/health-services/pharmacy-management/stock-opnames` | `503` "Penyimpanan Stock Opname belum tersedia: tabel PhmStockOpname dan PhmStockOpnameLine belum dibuat di basis data (migrasi belum dijalankan)." | `200` "Daftar stock opname berhasil diambil." (0 sesi) |
| `GET …/stock-opnames/availability` | — | `200`, `status: READY`, `isPersistenceReady: true` |

Tidak ada data Stock Opname yang dibuat, diubah, atau dihapus. Transaksi sesi (buat, hitung, verifikasi,
setujui, tolak) **belum diuji**; itu tetap bagian UAT Stock Opname.

## 5. Yang perlu dilakukan

### 5.1 Yasmina — sebelum branch `Yasmina` masuk integration

| No | Tindakan |
|---:|---|
| 1 | Di `Migrations/20261130062236_AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname.cs`, **hapus** blok `CreateTable` `PhmStockOpname` dan `PhmStockOpnameLine` serta seluruh `CreateIndex` milik kedua tabel itu di `Up` |
| 2 | Hapus `DropTable` `PhmStockOpnameLine` dan `PhmStockOpname` di `Down` |
| 3 | Biarkan bagian `MstDirectPaymentThreshold*`, berkas `.Designer.cs`, dan snapshot apa adanya |
| 4 | Bila migration itu **sudah** diterapkan di DB dev Yasmina, tabel Phm sudah ada di sana dan `AddAccountingBudget` akan gagal `42P07` di DB itu saja. Selama kedua tabel masih kosong, cukup hapus kedua tabel itu di DB dev sendiri lalu jalankan `dotnet ef database update` lagi |
| 5 | Sesudah merge integration ke branch `Yasmina`, pastikan `dotnet ef migrations list` memuat kedua migration dan `database update` berjalan tanpa galat |

### 5.2 Ikbal — pemilik Stock Opname

| No | Tindakan |
|---:|---|
| 1 | **Jangan membuat migration baru** untuk `PhmStockOpname` dan `PhmStockOpnameLine`; tarik integration ke branch `Ikbal`, lalu jalankan `dotnet ef database update` di DB dev sendiri |
| 2 | Perubahan skema Stock Opname berikutnya dibuat sebagai migration baru **sesudah** menarik integration, supaya snapshot sudah memuat kedua tabel |
| 3 | Lanjutkan langkah tertunda nomor 2 di laporan logistik: izin `StockOpname:Read`, `Create`, `Approve` lewat Akses Role, lalu UAT |

## 6. Hal yang perlu diketahui

| Hal | Isi |
|---|---|
| Rollback | `Down` `AddAccountingBudget` menghapus **lima** tabel sekaligus, termasuk dua tabel Stock Opname. Rollback hanya atas sepengetahuan pemilik Accounting dan Stock Opname |
| Lingkungan | Diterapkan di DB dev Rizki. Branch deploy (`QuilvianDevDeploy`, `QuilvianStaDeploy`, `QuilvianProductionDeploy`) per 1 Desember 2026 belum memuat migration mana pun dari keduanya |
| Kepemilikan | Tabel dan kode Stock Opname tetap milik pemilik Stock Opname. Accounting tidak membaca maupun menulis kedua tabel itu |
| Kontak | Rizki (pemilik modul Accounting) |

Rujukan: laporan task Accounting `docs/module-blueprints/accounting/task/report/backend/BE-ACC-FIN-013-01.md`
bagian 7.
