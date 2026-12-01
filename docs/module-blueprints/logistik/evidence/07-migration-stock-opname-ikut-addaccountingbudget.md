# Tabel Stock Opname sudah dibuat lewat migration Accounting `AddAccountingBudget`

| Field | Nilai |
|---|---|
| Untuk | Pemilik dan developer Stock Opname (task `FIN-LGS-083`..`094`, commit `3b9c6f84`) |
| Dari | Rizki — pemilik modul Accounting |
| Tanggal | 1 Desember 2026 |
| Migration | `Migrations/20261201032053_AddAccountingBudget.cs` (+ `.Designer.cs`, snapshot), branch `rizkiG` |
| Status migration | Dibuat dan diterapkan di DB dev Rizki (`QuilvianNewDevRizki`) saja. **Belum di-commit dan belum di-push**; akan masuk ke integration lewat commit dan merge `rizkiG` oleh Rizki |
| Inti permintaan | **Jangan membuat migration baru untuk `PhmStockOpname` dan `PhmStockOpnameLine`.** Kedua tabel itu sudah tercakup migration di atas |

## 1. Apa yang terjadi

Laporan logistik Anda (`task/report/FIN-LGS-LAPORAN-FINISHING.md`, bagian *Stock Opname — transaksi sesi
dan integrasi halaman*) mencatat langkah tertunda nomor 1: **migrasi tabel `PhmStockOpname` dan
`PhmStockOpnameLine`** oleh pihak berwenang. Selama itu belum dilakukan, setiap endpoint sesi menjawab
`503 PHM039` dan halaman berjalan dalam mode terbatas.

Pada 1 Desember 2026 Rizki membuat migration untuk modul Accounting (fondasi anggaran, task
`BE-ACC-FIN-013-01`). Sebelum migration dibuat, model aplikasi dicocokkan dengan snapshot EF. Hasilnya, ada
lima entity yang belum punya migration: tiga milik Accounting (`AccBudget`, `AccBudgetLine`,
`AccBudgetApproval`) dan **dua milik Stock Opname** (`PhmStockOpname`, `PhmStockOpnameLine`). Model Stock
Opname masuk ke branch `rizkiG` lewat merge integration bersama commit `3b9c6f84`.

EF Core selalu membandingkan **seluruh** model aplikasi dengan snapshot, bukan per modul. Karena itu,
migration siapa pun yang dibuat sesudah `3b9c6f84` masuk pasti ikut membawa dua tabel Stock Opname.
Pilihannya hanya dua: mengikutkannya atau menunggu migration Stock Opname lebih dulu. Rizki memutuskan
**mengikutkan** dan mengabari Anda lewat dokumen ini. Preseden yang sama pernah terjadi 19 November 2026,
saat tabel HR ikut migration `AddAssetMovement`.

Contoh sederhananya: bila Anda menjalankan `dotnet ef migrations add AddPharmacyStockOpname` di branch yang
sudah berisi migration Accounting ini, EF tidak akan membuat apa-apa untuk Stock Opname karena snapshot-nya
sudah memuat kedua tabel. Sebaliknya, bila Anda membuatnya di branch yang **belum** berisi migration ini lalu
kedua branch digabung, akan ada dua `CreateTable` untuk tabel yang sama, dan `database update` gagal dengan
galat `42P07 relation "PhmStockOpname" already exists`.

## 2. Isi migration yang menyangkut Stock Opname

Isinya dihasilkan EF langsung dari model dan konfigurasi Anda (`PhmStockOpnameConfiguration`,
`PhmStockOpnameLineConfiguration`) **tanpa disunting**.

| Tabel | Yang dibuat |
|---|---|
| `PhmStockOpname` | Seluruh kolom model; check constraint `CK_PhmStockOpname_RejectedHasReason`; FK `Restrict` ke `MstDrugStorageLocation` dan ke dirinya sendiri (`PreviousStockOpnameId`); index unik `IX_PhmStockOpname_OpnameNumber` (bersaring `IsDelete = false`) dan `UX_PhmStockOpname_ActiveLocation` (bersaring `Status IN (1, 2) AND IsDelete = false`); index `PreviousStockOpnameId`, `Status`, `(StorageLocationId, OpnameDate)` |
| `PhmStockOpnameLine` | Seluruh kolom model; check constraint `CK_PhmStockOpnameLine_PhysicalNotNegative` dan `CK_PhmStockOpnameLine_TypeMatchesBalance`; FK `Restrict` ke `PhmStockOpname`, `MstDrug`, `PhmDrugBatch`, `PhmDrugStockBalance`, `PhmDrugStockMutation`; index unik `AdjustmentMutationId` (bersaring tidak kosong), `(StockOpnameId, DrugStockBalanceId)`, `(StockOpnameId, LineNumber)`; index `DrugBatchId`, `DrugId`, `DrugStockBalanceId` |

Migration tidak berisi operasi lain: tidak ada `AddColumn`, `AlterColumn`, `DropColumn`, maupun SQL manual
pada tabel mana pun. Snapshot hanya bertambah (+677 baris, nol baris dihapus).

## 3. Bukti di DB dev Rizki

Diuji dengan akun SuperAdmin terhadap backend lokal Rizki:

| Pemeriksaan | Sebelum migration | Sesudah migration |
|---|---|---|
| `GET /api/v1/health-services/pharmacy-management/stock-opnames` | `503` "Penyimpanan Stock Opname belum tersedia: tabel PhmStockOpname dan PhmStockOpnameLine belum dibuat di basis data (migrasi belum dijalankan)." | `200` "Daftar stock opname berhasil diambil." (0 sesi) |
| `GET …/stock-opnames/availability` | — | `200`, `status: READY`, `isPersistenceReady: true` |

Tidak ada data Stock Opname yang dibuat, diubah, atau dihapus. Transaksi sesi (buat, hitung, verifikasi,
setujui, tolak) **belum diuji** di sini; itu tetap bagian UAT Stock Opname di DEV.

## 4. Yang perlu Anda lakukan

| No | Tindakan | Alasan |
|---:|---|---|
| 1 | **Jangan membuat migration baru** untuk `PhmStockOpname` dan `PhmStockOpnameLine` | Sudah tercakup `20261201032053_AddAccountingBudget` |
| 2 | Bila Anda sudah terlanjur membuat migration Stock Opname yang **belum** di-push, hapus berkas migration itu (beserta `.Designer.cs`) dan kembalikan snapshot sebelum merge; bila sudah di-push, kabari Rizki sebelum merge supaya salah satunya disesuaikan | Mencegah dua `CreateTable` untuk tabel yang sama |
| 3 | Di branch dan database lain (termasuk DB dev Anda), endpoint Stock Opname tetap `503` **sampai** migration ini masuk lewat merge `rizkiG` lalu `dotnet ef database update` dijalankan di sana | Migration baru diterapkan di DB dev Rizki |
| 4 | Perubahan skema Stock Opname berikutnya dibuat sebagai migration baru **sesudah** merge ini, supaya snapshot Anda sudah memuat kedua tabel | Snapshot menjadi satu-satunya acuan EF |
| 5 | Lanjutkan langkah tertunda nomor 2 di laporan logistik: izin `StockOpname:Read`, `Create`, `Approve` lewat Akses Role, lalu UAT di DEV | Belum dikerjakan; di luar wewenang Accounting |

## 5. Hal yang perlu diketahui

| Hal | Isi |
|---|---|
| Rollback | `Down` migration ini menghapus **lima** tabel sekaligus, termasuk dua tabel Stock Opname. Rollback hanya boleh dilakukan atas sepengetahuan kedua pemilik |
| Lingkungan | Hanya DB dev Rizki. Database bersama, staging, dan production **belum** tersentuh |
| Kepemilikan | Tabel dan kode Stock Opname tetap milik Anda. Accounting tidak membaca maupun menulis kedua tabel itu |
| Kontak | Rizki (pemilik modul Accounting) |

Rujukan: laporan task Accounting `docs/module-blueprints/accounting/task/report/backend/BE-ACC-FIN-013-01.md`
bagian 7.
