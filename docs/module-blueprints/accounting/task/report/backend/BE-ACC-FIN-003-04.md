# Laporan Perubahan Backend — `BE-ACC-FIN-003-04`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-003-04` |
| Judul | Laporan Laba Rugi per Unit dan CSV |
| Slice | `FIN-11` — alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 8, kartu `BE-ACC-FIN-003-04` |
| Trace | `FR-FIN-113`..`115`; `ACC-DEC-240`, `250`..`252`, `253` butir 1, `255` butir 13; `VAL-ALC-16`, `31`; `ACC-PERMISSION-0.15`; desain bagian 32.14, 32.16, 32.17 |
| Contract version | `ACC-API-0.24` — `approved` (`GATE-DESAIN-1203B`) |
| Dependency | `BE-ACC-FIN-003-03` ✅ (`1291031e`) |
| Klasifikasi | `MEDIUM` — laporan baca saja, tanpa tulis, tanpa migration |
| Task mode | `BACKEND` (perintah Rizki 4 Desember 2026) |
| Target tulis | `NewQuilvianSystemBackend` `rizkiG`: lima berkas kartu; tanpa migration, tanpa `Program.cs` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `8cdd9689`; perubahan task ini belum di-commit |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — QBE Strict 5/5 `PASS`; build Rizki (DLL 10:31:25 WIB); uji API 15/15 `PASS` (4 Desember 2026 10:35 WIB) |

---

## 1. Masalah yang diperbaiki

Alokasi biaya sudah dapat dihitung dan dibukukan (`003-01`..`003-03`), tetapi belum ada laporan yang menunjukkan laba
tiap unit sebelum dan sesudah alokasi. Laba Rugi yang ada hanya dapat disaring per unit menurut unit di baris jurnal,
tanpa atribusi pendapatan lewat peta dan tanpa kolom alokasi.

## 2. Proses bisnis

1. Pengguna dengan `GeneralLedger : Read` memilih periode → ringkasan berkelompok Pusat Laba, Unit Penunjang, Belum
   Diklasifikasi, Belum Teratribusi dengan lima kolom, subtotal, dan total.
2. Total Laba Sesudah Alokasi sama dengan laba bersih Laba Rugi periode yang sama; total Alokasi nol.
3. Klik satu baris → rincian per akun dalam hierarki COA, kolom Sebelum dan Sesudah Alokasi.
4. Unduh CSV ringkasan; baca dan unduh tercatat di log tanpa rupiah.

Contoh dari uji: Cr 4-1002 Rp 500.000 berunit CC-MMC-00002 tampil di CC-MMC-00003 karena 4-1002 terpeta ke
CC-MMC-00003; CC-MMC-00003 Laba Sebelum Rp 500.000, Alokasi −Rp 382.608,70, Laba Sesudah Rp 117.391,30.

## 3. Perubahan yang dikerjakan

| Berkas | Status | Isi |
| --- | --- | --- |
| `GeneralLedger/Enums/UnitIncomeStatementGroupKind.cs` | Baru | `1` Pusat Laba, `2` Unit Penunjang, `3` Belum Diklasifikasi, `4` Belum Teratribusi |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui | Query ringkasan dan rincian; `UnitIncomeStatementResponse`, `GroupResponse`, `RowResponse`, `AmountsResponse`, `DetailResponse`, `DetailSectionResponse`, `DetailLineResponse` (tanpa `[Required]`) |
| `GeneralLedger/Services/AccGeneralLedgerService.UnitIncomeStatement.cs` | Baru, `partial` | `GetUnitIncomeStatementAsync`, `GetUnitIncomeStatementDetailAsync`; satu query `GROUP BY (AccountId, CostCenterId)` di atas `BarisTanpaTutupTahunAsync`; atribusi bagian 32.7; rincian memakai `SusunBagian`/`IndukTampilan` yang ada |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui | `BuildUnitIncomeStatementCsvAsync` + `BarisLabaRugiUnit` |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui | Tiga action `GET /unit-income-statement`, `/detail`, `/export`, masing-masing `[AccessAction("Read", …)]` + `[AccessPermission("GeneralLedger", "Read")]`; log `FinancialStatement.UnitIncomeStatement` dan `GeneralLedger.Export` |

Dipakai tanpa diubah: static `AccCostAllocationService.KlasifikasiAsync`, `PetaEfektifAsync`, `IdAkunAlokasiAsync`,
`KeadaanAlokasiPeriodeAsync`, `NamaKeadaan`, `FormatRupiah`; `SiapkanPeriodeLaporanAsync`, `MuatAkunLaporanAsync`,
`BarisTanpaTutupTahunAsync`, `SusunBagian`, `NamaBadanHukumAsync`, `AccLedgerCsv`. `GetIncomeStatementAsync`,
`SusunBagian`, dan saringan unit biaya Laba Rugi tidak disunting — diff hanya menambah baris.

### Delta terhadap kontrak

| Butir | Keputusan | Alasan |
| --- | --- | --- |
| Pesan periode | Bunyi `VAL-ALC-16` ("Kode periode harus berbentuk YYYY-MM." / "Periode akuntansi {kode} tidak ditemukan."); `SiapkanPeriodeLaporanAsync` tetap dipakai, hanya pesannya diganti | Bunyi `SiapkanPeriodeLaporanAsync` milik Laba Rugi berbeda dari matriks validasi. `2031-13` → `400` (bentuk salah), sama dengan `003-03`; `F127` menulis `404` untuk `2031-13`, yang `404` dibuktikan dengan `2099-01` |
| Field tambahan | `legalEntityName` (ringkasan dan rincian); `groupKind`/`groupName` juga di baris ringkasan; `accountType` pada bagian rincian; `parentAccountId` dan `isActive` pada baris rincian | Kepala cetak dan teks log butuh nama badan hukum; baris rincian butuh induk untuk hierarki |
| `accountLevel` | Kedalaman tampil dari `SusunBagian` (0 = akar), bukan `AccountLevel` COA | Sama dengan `depth` Laba Rugi agar indentasi FE seragam |
| Catatan keadaan `Stale` dan `ReversalInProgress` | "Alokasi biaya periode ini usang — beban unit penunjang berubah sesudah jurnal alokasi {nomor} disahkan. Lakukan Alokasi Ulang di Alokasi Biaya." / "Jurnal alokasi {nomor} sedang dibalik — kolom Alokasi masih memuat jurnal itu sampai pembaliknya disahkan." | Desain menulis "…" untuk `Stale` dan tidak menulis bunyi `ReversalInProgress` |
| `rowKey` | `UNATTRIBUTED` persis huruf besar; unit badan hukum yang sudah dihapus tetap dapat dibuka | Baris unit terhapus yang masih bertransaksi tampil di ringkasan, jadi rinciannya harus dapat dibuka |

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Backend Governance Preflight | `Corporate` / `AccountingManagement` (`Acc`, `ACTIVE`); enum dan `.UnitIncomeStatement.cs` `NEW CODE`, tiga lainnya `TOUCHED LEGACY`; tanpa entity baru | `PASS` |
| QBE Strict 5 berkas | `VIOLATION: 0`, `REVIEW: 0` | `PASS` |
| Nol baris komentar baru | 0 | `PASS` |
| Build | Rizki; DLL 10:31:25 WIB | `PASS` |
| Uji API `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-003-04-20261204/01-uji-api.mjs` | 15/15 `PASS` | `PASS` |

| ID | Hasil sebenarnya |
| --- | --- |
| AC-1/`F127a` | Januari 2031 `200` "Laba rugi per unit Januari 2031 berhasil diambil."; kelompok Pusat Laba, Unit Penunjang, Belum Diklasifikasi; total Pendapatan Rp 950.000, Beban Langsung Rp 1.300.000, Alokasi 0, Laba Sesudah −Rp 350.000 = laba bersih `GET /income-statement` −Rp 350.000; keadaan Berlaku |
| AC-1/`F127b` | CC-MMC-00002: Pendapatan 450.000, Alokasi −717.391,30, Sesudah −267.391,30. CC-MMC-00003: 500.000, −382.608,70, 117.391,30. CC-MMC-00001: Beban 1.100.000, Alokasi +1.100.000, Sesudah 0. CC-MMC-00004 Belum Diklasifikasi −200.000. Subtotal = jumlah baris; rumus Sebelum/Sesudah berlaku di semua baris |
| AC-2/`F127c` | Peta menang: JU/2031/01/00019 Cr 4-1002 berunit CC-MMC-00002 → CC-MMC-00003; 4001 tanpa unit dan 4-1003 berunit CC-MMC-00001 → CC-MMC-00002 lewat warisan peta 4-1000; CC-MMC-00005 tanpa transaksi tidak tampil; `notices` `["1 unit belum diklasifikasi."]` |
| AC-2/`F127e` | Peta 4-1000 dilepas sementara: Belum teratribusi Rp 370.000 (4001 tanpa unit + 4-1003 berunit Unit Penunjang), `costCenterCode` `null`, kelompok "Belum Teratribusi"; 4-1004 berunit CC-MMC-00002 (Pusat Laba) tetap di CC-MMC-00002 Rp 80.000; total tidak berubah; `notices[0]` "Pendapatan Rp 370.000 belum teratribusi ke pusat laba. Petakan akun pendapatannya di Alokasi Biaya."; rincian `UNATTRIBUTED` Pendapatan 370.000 |
| `F127d` | Februari 2031 (JA/2031/02/00003 digantikan JB/2031/02/00001): keadaan Belum dijalankan, Alokasi bersih 0, CC-MMC-00002/00003 bernilai nol disembunyikan, CC-MMC-00001 Beban 300.000, total = laba bersih Laba Rugi, catatan "Alokasi biaya periode ini belum disahkan — kolom Alokasi belum terisi." |
| AC-3/`F128a` | Rincian CC-MMC-00003: bagian Pendapatan, Beban; 4-0000 › 4-1000 › 4-1002 500.000/500.000; 5-0000 › 5-2000 › 5-2005 UJI Alokasi Biaya Masuk `isAllocationAccount` Sebelum 0, Sesudah 382.608,70; laba 500.000 / 117.391,30 = ringkasan |
| AC-3/`F128b` | Rincian CC-MMC-00001: 5-2004 Keluar Sebelum 0, Sesudah −1.100.000; laba −1.100.000 / 0 |
| `VAL-ALC-31`/`F128c` | `abc`, kosong, `unattributed` → `400` "Baris laporan tidak dikenali."; Id unit tak dikenal → `404` "Unit biaya tidak ditemukan."; CC-MMC-00005 → `200` Belum Diklasifikasi, nol |
| AC-4/`F129` | `text/csv`, BOM, `laba-rugi-per-unit-2031-01.csv`; kepala (Laporan, Badan Hukum, Periode, Rentang, Keadaan Alokasi, Keterangan, Catatan, Diunduh); kolom Kelompok, Kode Unit, Nama Unit, Pendapatan, Beban Langsung, Laba Sebelum Alokasi, Alokasi, Laba Sesudah Alokasi; baris subtotal per kelompok dan Total `950000,00;1300000,00;-350000,00;0,00;-350000,00` |
| AC-4 log | `FinancialStatement.UnitIncomeStatement` "Laba rugi per unit Januari 2031 berhasil diambil. Badan hukum PT Metropolitan Medical Centre: 4 baris unit dalam 3 kelompok; keadaan alokasi Berlaku." dan "Rincian laba rugi CC-MMC-00003 … baris yang dibuka: CC-MMC-00003 Pusat Biaya Instalasi Rawat Inap (Pusat Laba)."; `GeneralLedger.Export` "… diunduh: 4 baris unit, berkas laba-rugi-per-unit-2031-01.csv."; penolakan `WarningAsync` dengan badan hukum, periode, baris. Tanpa rupiah (diperiksa di `Logs/quilvian-backend-20261204.json`) |
| AC-5 | `2031-13` → `400` "Kode periode harus berbentuk YYYY-MM." (ringkasan, CSV); `2099-01` → `404` "Periode akuntansi 2099-01 tidak ditemukan." (ringkasan, rincian); LOKET → `403` "Anda tidak memiliki akses ke menu atau fitur ini." di ketiga endpoint |
| AC-6 | Saringan unit Laba Rugi CC-MMC-00002 tetap membaca unit di baris: Pendapatan 580.000 (500.000 + 80.000), Beban 717.391,30; Neraca seimbang, Laba (Rugi) Tahun Berjalan = Laba Rugi YTD; Neraca Saldo seimbang; diff hanya menambah baris |
| Pemulihan | Peta 4-1000 kembali CC-MMC-00002; policy penyetuju 9 izin sama dengan cadangan |

**Data permanen (izin Rizki 4 Desember 2026):** JU/2031/01/00019 (Cr 4-1002 Rp 500.000, CC-MMC-00002), 00020 (Cr 4001
Rp 250.000, tanpa unit), 00021 (Cr 4-1003 Rp 120.000, CC-MMC-00001), 00022 (Cr 4-1004 Rp 80.000, CC-MMC-00002), semua
Dr 1002, tanggal 20 Januari 2031, Sah. Keadaan alokasi Januari tetap Berlaku. **Sementara (izin Rizki):** peta 4-1000
dilepas lalu dipulihkan (dua log `CostAllocation.RevenueMapping`); `Journal : Approve` penyetuju aset diberi lalu
dicabut. Bukti JSON/CSV di folder uji yang sama.

## 5. Acceptance criteria

| # | Status |
| --- | --- |
| AC-1 ringkasan, total = Laba Rugi, Alokasi 0 | `PASS` (`F127`) |
| AC-2 peta menang, Belum teratribusi, `notices` | `PASS` (`F127`) |
| AC-3 rincian Sebelum/Sesudah, `VAL-ALC-31` | `PASS` (`F128`) |
| AC-4 CSV dan log tanpa rupiah | `PASS` (`F129`) |
| AC-5 `400`/`404`/`403` | `PASS` (`F127`, `F130`) |
| AC-6 regresi | `PASS` |

**Definition of Done:** terpenuhi. Belum di-commit.

## 6. Risiko tersisa

- Performa: satu query `GROUP BY (AccountId, CostCenterId)` per periode; belum diukur pada data besar.
- Catatan keadaan `Stale` dan `ReversalInProgress` memakai bunyi yang dilengkapi di task ini; belum ada data uji
  `Stale` di Januari 2031 sesudah JA/2031/01/00002.

**Task berikutnya:** `FE-ACC-FIN-003-03`.
