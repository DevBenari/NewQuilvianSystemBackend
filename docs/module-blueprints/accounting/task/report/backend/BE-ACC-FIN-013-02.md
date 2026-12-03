# Laporan Perubahan Backend — `BE-ACC-FIN-013-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-013-02` |
| Judul | Baris anggaran dan CSV |
| Slice | `FIN-6` — fondasi anggaran Accounting (ACC-FIN-013) |
| Roadmap | `roadmap/backend-roadmap-finishing.md` revisi 4, kartu `BE-ACC-FIN-013-02` |
| Trace | `FR-FIN-068`, `070`; `ACC-DEC-187`, `188`, `192`, `194`, `197` butir 1–2, `199` butir 2, 3, 7, 8; `ACC-VALIDATION-0.15` `VAL-BGT-05`..`09`, `16` |
| Contract version | `ACC-API-0.20` — `approved` (`GATE-DESAIN-1201`, Rizki, 1 Desember 2026) |
| Dependency | `BE-ACC-FIN-013-01` ✅ (1 Desember 2026) |
| Klasifikasi | `MEDIUM` — dua berkas `partial` baru, DTO, tiga action; nol tabel/kolom, nol migration |
| Task mode | `BACKEND` — perintah Rizki 1 Desember 2026 "commit dulu, lalu lanjut BE-ACC-FIN-013-02" |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/AccountingManagement/Budget/**`, `docs/module-blueprints/accounting/**`; frontend hanya skrip uji `test-with-agy/accounting/fin-013-02-20261201/` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `6fed5634` (branch `rizkiG`) |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji API K0–K9 **10/10**; build Rizki `PASS` (DLL 1 Desember 2026 11:46:48 WIB); QBE Strict `PASS` 5/5. AC-1..AC-5, AC-7, AC-8 `RUNTIME VERIFIED`; AC-6 dan AC-9 `SOURCE VERIFIED` (alasan di bagian 6, diizinkan DoD kartu). UAT `F55`, `F56`, `F58`, `F59` milik tim UAT |

### Backend Governance Preflight

| Butir | Nilai |
|---|---|
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `Budget` |
| Registry | `Corporate \| AccountingManagement / Accounting \| Acc \| ACTIVE` — folder `Budget/` tercakup pemilik `Acc` |
| Keberlakuan | `NEW CODE` (berkas baru) dan `TOUCHED LEGACY` tidak ada — berkas yang diubah adalah kode `013-01` milik task yang sama |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-AUD-001` |
| QBE yang tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-CODE-*`, `QBE-DB-*` — tidak ada entity, konfigurasi, nomor bisnis, atau migration baru |

---

## 1. Masalah yang diperbaiki

Sesudah `013-01`, anggaran sudah bisa dibuat tetapi selalu kosong: belum ada cara mengisi angka per akun dan
per bulan. Task ini menambah tiga kemampuan: menyimpan seluruh baris dari layar, mengunduh templat atau
baris tersimpan sebagai CSV, dan mengunggah CSV yang mengganti seluruh baris.

Contoh: staf mengunduh templat Anggaran 2026, mendapat 9 akun (4 Pendapatan + 5 Beban) bernilai 0. Ia mengisi
Pendapatan Rp 2.500.000 per bulan, menulis `CC-MMC-00002` sebagai unit untuk setiap akun Beban, menambah satu
baris 5-1001 untuk unit `CC-MMC-00003`, lalu mengunggahnya: 10 baris tersimpan, dan unduhan ulang berisi
data yang sama persis.

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi | Aturan |
|---|---|---|---|
| 1 | Staf (`Budget : Read`) | Mengunduh CSV | Versi tanpa baris → templat satu baris per akun Pendapatan/Beban aktif penerima transaksi, nilai 0, unit kosong; versi berbaris → baris tersimpan urut kode akun lalu kode unit |
| 2 | Staf (`Budget : Update`) | Menyimpan baris dari layar **atau** mengunggah CSV | Hanya versi Draft/Ditolak |
| 3 | Sistem | Memeriksa **seluruh** baris lebih dulu | `VAL-BGT-05`..`08`; satu baris salah → tidak ada yang disimpan |
| 4 | Sistem | Dalam satu transaksi berkunci `ACC_ANGGARAN_{badan hukum}_{tahun}`: hapus fisik semua baris lama, sisipkan baris baru | `ACC-DEC-199` butir 3 |
| 5 | Sistem | Mengembalikan rincian baru: baris, total per bulan Pendapatan/Beban/Selisih, total tahunan | Akun kontra mengurangi total jenisnya (`ACC-DEC-197` butir 1) |

**Jalur tidak normal.** Baris salah → `400` dengan daftar galat per nomor baris (paling banyak 50 disebut).
CSV tanpa kepala kolom yang sesuai, berkas > 2 MB, atau > 10.000 baris data → `400`. Versi bukan
Draft/Ditolak → `409`. Versi milik badan hukum lain atau tidak ada → `404`. Tanpa hak → `403`.

**Cara membaca angka CSV.** Format Excel Indonesia diterima: `1.000.000` = satu juta, `1000000,5` = satu juta
koma lima, `Rp 2.500.000` = dua juta lima ratus ribu, sel kosong = 0. Teks seperti `abc` ditolak.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan registry (dibaca pada `013-01`, sesi yang
sama, tidak berubah); desain bagian 28.7 dan 28.9, `ACC-API-0.20`, `ACC-VALIDATION-0.15`;
`GeneralLedger/Services/AccLedgerCsv.cs`, action unduhan `GeneralLedgerController`, pola unggahan
`AttendanceCorrectionController` (`[FromForm] IFormFile`, `[RequestSizeLimit]`), `Responses/ApiResponse.cs`
(`Fail(..., errors)`), `AccChartOfAccount`, `MstCostCenter`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.Lines.cs` | Baru — `ReplaceLinesAsync`, `ValidasiBarisAsync` (dipakai bersama simpan layar dan impor), `SimpanBarisAsync` (hapus fisik + sisip dalam satu transaksi berkunci), pembentuk pesan galat |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.Csv.cs` | Baru — `BuildLinesCsvAsync` (templat/baris, format `AccLedgerCsv`), `ImportLinesAsync`, pengurai sel CSV (kutip, `;`, penjaga rumus `'`), pengurai angka Indonesia |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.cs` | `partial`; `AvailableActions` + `lines` (Draft/Ditolak, hak Update) dan `export` |
| `Areas/Corporate/AccountingManagement/Budget/DTOs/BudgetDtos.cs` | + `ReplaceBudgetLinesRequest`, `BudgetLineRequest`, `BudgetImportResultResponse`, `BudgetImportErrorResponse`, `BudgetCsvFile` |
| `Areas/Corporate/AccountingManagement/Budget/Controllers/BudgetController.cs` | + `PUT /{id}/lines`, `POST /{id}/lines/import`, `GET /{id}/lines/export`; pemeta respons gagal yang membawa `errors` |

Nol baris komentar. Nol tabel, kolom, dan migration. `Program.cs` dan `ApplicationDbContext` tidak disentuh.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tiga endpoint baru sesuai `ACC-API-0.20`. **Delta aditif**: `400` dari `PUT /{id}/lines` juga membawa `errors` berbentuk `BudgetImportErrorResponse` (kontrak hanya menuliskannya untuk impor), supaya layar Ubah Baris (`FE-ACC-FIN-013-02`) dapat menyorot baris yang salah. `AvailableActions` `013-01` kini memuat `lines` dan `export` sesuai rencana roadmap |
| Database | Tidak ada perubahan skema. Penulisan baris: `ExecuteDeleteAsync` atas `AccBudgetLine` milik versi itu lalu `INSERT`, di dalam transaksi `JalankanBerkunciAsync` |
| Keamanan/Auth | `PUT lines` dan `import` `[AccessPermission("Budget", "Update")]`, `export` `[AccessPermission("Budget", "Read")]`; tanpa hardcode peran. Batas unggahan diperiksa service (2 MB → `400`); `[RequestSizeLimit]` 3 MB sebagai pagar Kestrel. Isi CSV unduhan memakai penjaga rumus `AccLedgerCsv.Teks` |

---

## 4. Dokumentasi endpoint

#### Corporate / Accounting / Budget

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/api/v1/corporate/accounting/budgets/{id}/lines` | Ganti seluruh baris (0–10.000) | `Budget : Update` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/lines/import` | Unggah CSV (`multipart/form-data`, field `file`), ganti seluruh baris | `Budget : Update` |
| `GET` | `/api/v1/corporate/accounting/budgets/{id}/lines/export` | Unduh `anggaran_{tahun}_v{versi}.csv` — templat bila versi tanpa baris | `Budget : Read` |

Bentuk CSV (BOM UTF-8, pemisah `;`, koma desimal): lima baris keterangan (Anggaran, Badan hukum, Status, Isi,
Diunduh), satu baris kosong, lalu kepala `Kode Akun;Nama Akun;Kode Unit Biaya;Jan;…;Des`. Impor mencari baris
kepala itu sehingga baris keterangan boleh diubah atau dihapus. Kolom Nama Akun diabaikan saat impor.

Contoh galat `400` impor:

```json
{
  "success": false,
  "statusCode": 400,
  "message": "Impor dibatalkan: 1 galat ditemukan, tidak ada baris yang disimpan: Baris 5 kolom Kode Akun: kode akun 9-9999 tidak ditemukan pada badan hukum ini.",
  "errors": [ { "rowNumber": 5, "column": "Kode Akun", "message": "Baris 5 kolom Kode Akun: kode akun 9-9999 tidak ditemukan pada badan hukum ini." } ]
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE Strict `-Path` 5 berkas | 5/5 `PASS`, `VIOLATION: 0` | `PASS` | Keluaran `Invoke-QbeConformanceCheck.ps1` |
| Build Rizki | DLL 11:46:48 WIB, backend menyala | `PASS` | Waktu berkas `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API K0–K9 (`01-uji-api.mjs`) | **10/10 `PASS`** | `PASS` | `01-uji-api.json`, `K1-templat.csv`, `K4-isian.csv`, `K4-unduh-ulang.csv`, `01-kutipan-log.txt` |

| ID | AC | Hasil sebenarnya |
|---|---|---|
| K0 | prasyarat | Akun Pendapatan sah 4, Beban sah 5, unit aktif 5; akun kontra pendapatan 0 |
| K0b | — | Versi 1 Draft baru: `AvailableActions` `["update","lines","delete","export"]` |
| K1 | AC-3 | Templat versi kosong: `200`, `anggaran_2026_v1.csv`, BOM, kepala 15 kolom persis, 9 akun = seluruh akun Pendapatan/Beban aktif penerima transaksi, unit kosong, nilai `0,00` |
| K2 | AC-1 | 4001 tanpa unit Rp 100.000.000/bulan + 5-1001 unit `CC-MMC-00001` Rp 83.333 × 11 + Rp 83.337 → `200` "Baris anggaran 2026 versi 1 disimpan: 2 baris."; 12 `MonthTotals` benar (Des beban 83.337); daftar: Pendapatan 1.200.000.000, Beban 1.000.000, 2 baris |
| K3 | AC-2 | 9 baris salah → `400`, 8 galat bernomor: (1) akun Aset 1-1003, (2) akun induk 4-0000, (3) Beban tanpa unit, (4) Februari negatif, (5) tiga desimal, (6) sebelas nilai, (7) unit tidak dikenal, (9) "sudah ada di baris 8"; baris tersimpan tetap 2 |
| K4 | AC-4 | Kosongkan baris (`200`), unduh templat, isi (Beban diberi unit `CC-MMC-00002`, + satu 5-1001 `CC-MMC-00003` Rp 1.234.567,89), unggah → `200`, 10 baris "(impor CSV)"; unduh ulang: isi data **identik** |
| K5 | AC-5 | Satu kode akun salah → `400` [baris 5, Kode Akun], baris tetap 10; 60 baris salah → 50 galat disebut, pesan "50 pertama disebut"; kepala salah → `400`; berkas > 2 MB → `400`; `1.000.000` dan `1000000,5` sah, `abc` → galat kolom Mar |
| K8 | AC-8 | Akun tanpa hak `Budget`: `PUT lines` `403`, `import` `403`, `export` `403` |
| K9 | pembersihan | Versi uji dihapus `200` |
| K7 | AC-7 | 9 baris log `Budget.Lines` (bagian kutipan di bawah); tanpa nominal |

Kutipan log (`01-kutipan-log.txt`):

```text
Baris anggaran 2026 versi 1 disimpan: 2 baris.
Baris anggaran tidak disimpan: Baris 1: akun 1-1003 bukan akun Pendapatan atau Beban penerima transaksi yang aktif. Ada 7 galat lain.
Baris anggaran 2026 versi 1 disimpan: 10 baris (impor CSV).
Impor dibatalkan: 60 galat ditemukan, tidak ada baris yang disimpan: Baris 3 kolom Kode Akun: kode akun X-0 tidak ditemukan pada badan hukum ini. Ada 59 galat lain; 50 pertama disebut.
Berkas melebihi batas 2 MB. Pecah isinya atau hapus baris yang tidak dipakai.
```

**Putaran yang gagal (dicatat apa adanya).** Putaran 1: 2/10 — backend menjalankan DLL lama (11:24:14,
sebelum kode task ini ditulis); endpoint baru `404`. Rizki build ulang. Putaran 2: 9/10 — K7 FAIL karena
skrip membaca field log `@m`, padahal `LoggerService` menulis `LogMessage`; isi log sudah benar. Skrip
dibetulkan, uji penuh diulang: 10/10.

Uji manual: `PASS` lewat skrip API. **Tidak dijalankan:** unit test (kesepakatan kerja Rizki, `ACC-DEC-081`).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Pendapatan tanpa unit + Beban berunit → `200`; `MonthTotals` per bulan; daftar memuat total dan jumlah baris (`F55`) | Terpenuhi | K2 |
| AC-2 Setiap jenis baris salah → `400` menyebut nomor baris; tidak ada yang tersimpan (`F56`) | Terpenuhi | K3 |
| AC-3 Templat versi kosong: kepala persis, satu baris per akun Pendapatan/Beban aktif penerima transaksi, nilai 0 (`F58`) | Terpenuhi | K1 |
| AC-4 Templat diisi lalu diunggah → baris sama dengan berkas; unduh ulang isi sama (`F58`) | Terpenuhi | K4 |
| AC-5 Satu kode salah → `400` daftar galat, baris lama tetap; > 50 galat → 50; kepala salah `400`; > 2 MB `400` (`F59`) | Terpenuhi | K5 |
| AC-6 Akun kontra pendapatan positif dan mengurangi total Pendapatan | `SOURCE VERIFIED` — DB dev tidak punya akun Pendapatan bersaldo normal Debit (K0: 0). Rumus `NilaiBertanda` (`AccBudgetService.cs`, sejak `013-01`) dipakai `MonthTotals`, total rincian, dan total daftar. Membuat akun kontra di DB dev tidak diminta | Source |
| AC-7 Log `Budget.Lines` dengan tahun, versi, jumlah baris, "(impor CSV)", tanpa nominal | Terpenuhi | K7 |
| AC-8 Tanpa `Update` → `403` pada `PUT lines` dan `import`; tanpa `Read` → `403` pada `export` | Terpenuhi | K8 |
| AC-9 `VAL-BGT-09` untuk baris (`SOURCE VERIFIED`, runtime di `013-03` AC-4) | `SOURCE VERIFIED` — `PeriksaDapatDiubah` dipanggil sebelum validasi dan diulang di dalam kunci (`SimpanBarisAsync`) | Source |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari task ini |
| Masalah yang diketahui | Impor hanya membaca UTF-8. Excel yang menyimpan "CSV (Comma delimited)" ber-ANSI tetap terbaca untuk kode dan angka; nama akun dengan huruf khusus bisa rusak tetapi kolom itu diabaikan saat impor |
| Risiko tersisa | Uji pulang-pergi memakai berkas teks, bukan Excel komputer rumah sakit (setara `F20`, milik tim UAT) |
| Perubahan sampingan | `NONE` |
| Interupsi | Backend dua kali belum siap (DLL lama, lalu startup 141 detik); uji dijalankan ulang tanpa perubahan kode backend |
| Status Git | `M` `BudgetController.cs`, `BudgetDtos.cs`, `AccBudgetService.cs`; baru `AccBudgetService.Lines.cs`, `AccBudgetService.Csv.cs`, laporan ini; roadmap dan traceability — belum di-commit |
| Langkah berikutnya | `FE-ACC-FIN-013-02` — layar Ubah Baris, sebar rata, unduh/unggah CSV |
