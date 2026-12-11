# Laporan Perubahan Backend — `BE-ACC-FIN-008-05`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-008-05` |
| Judul | Target lawan realisasi pendapatan |
| Slice | `FIN-8` — analisis target pendapatan (ACC-FIN-008) |
| Roadmap | `roadmap/backend-roadmap-finishing.md` revisi 5, kartu `BE-ACC-FIN-008-05` |
| Trace | `FR-FIN-076`..`083`; `ACC-DEC-159`, `199` butir 9, `200`..`210`; `ACC-VALIDATION-0.16` `VAL-TGT-01`..`09` |
| Contract version | `ACC-API-0.21` — `approved` (`GATE-DESAIN-1202`, Rizki, 2 Desember 2026) |
| Dependency | `BE-ACC-FIN-008-02` ✅, `BE-ACC-FIN-013-04` ✅ |
| Klasifikasi | `MEDIUM` — satu berkas `partial` baru, empat DTO, dua action; nol tabel/kolom, nol migration |
| Task mode | `BACKEND` — perintah Rizki 2 Desember 2026 "commit dulu, lalu lanjut BE-ACC-FIN-008-05" |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/AccountingManagement/GeneralLedger/**`, `docs/module-blueprints/accounting/**`; frontend hanya skrip uji `test-with-agy/accounting/fin-008-05-20261202/` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `c7b97db7` (branch `rizkiG`) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji API T1–T10 **9/9** + lapis 2 T8b **1/1** (putaran pertama); build Rizki `PASS` (DLL 2 Desember 2026 09:26:13 WIB); QBE Strict `PASS` 4/4. AC-1..AC-4, AC-6..AC-9 `RUNTIME VERIFIED`; AC-5 `SOURCE VERIFIED` (DB dev tidak punya akun Pendapatan bermutasi yang tidak dianggarkan; diizinkan DoD kartu). UAT `F69`..`F79` milik tim UAT |

### Backend Governance Preflight

| Butir | Nilai |
|---|---|
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `GeneralLedger` |
| Registry | `Corporate \| AccountingManagement / Accounting \| Acc \| ACTIVE` — folder `GeneralLedger/` dan `Budget/` tercakup pemilik `Acc` |
| Keberlakuan | `NEW CODE` (`AccGeneralLedgerService.RevenueTarget.cs`); berkas lain kode Accounting yang ada, disentuh secara aditif |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-DTO-001` |
| QBE yang tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-CODE-*`, `QBE-DB-*`, `QBE-TXN-*` — tidak ada entity, konfigurasi, nomor bisnis, migration, maupun penulisan data |

---

## 1. Masalah yang diperbaiki

Sesudah fondasi anggaran (ACC-FIN-013), rumah sakit punya target pendapatan resmi, tetapi tidak ada laporan
yang membandingkannya dengan pendapatan yang benar-benar terjadi. Task ini menambah laporan itu di sisi
backend: per akun Pendapatan, untuk bulan terpilih, sejak awal tahun, dan setahun.

Contoh dari DB dev, November 2026: akun 4001 Pendapatan Rawat Jalan bertarget Rp 100.000.000 untuk November
dan Rp 1.101.000.000 untuk Januari–November (Anggaran 2026 versi 2). Realisasinya Rp 0 pada November dan
Rp 2.000.000 sejak Januari. Laporan menulis capaian November 0,00 %, capaian kumulatif 0,18 %, dan sisa target
setahun Rp 1.199.000.000. Angka Rp 2.000.000 itu sama persis dengan kolom YTD Laba Rugi November 2026.

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi | Aturan |
|---|---|---|---|
| 1 | Staf keuangan (`GeneralLedger : Read` **dan** `Budget : Read`) | Meminta laporan untuk satu periode | Tanpa salah satu hak → `403` |
| 2 | Sistem | Memeriksa periode | Bentuk salah `400`; tidak ada `404` |
| 3 | Sistem | Menghitung realisasi akun Pendapatan bulan itu dan sejak awal tahun buku | Jalur Laba Rugi: jurnal `Posted`, tanpa `JT`, nilai bertanda |
| 4 | Sistem | Mengambil target dari versi anggaran Disetujui tahun itu | Satu versi berlaku; Digantikan tidak dipakai; tanpa versi → target kosong + alasan |
| 5 | Sistem | Menyusun hierarki akun, subtotal, selisih, capaian, sisa | Akun nol disembunyikan; capaian dari jumlah; target ≤ 0 → capaian kosong |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md` backend, `BACKEND_ENGINEERING_CONTRACT.md` dan registry (rules suite); desain bagian 29,
`ACC-API-0.21`, `ACC-VALIDATION-0.16`, `ACC-PERMISSION-0.12`; `AccGeneralLedgerService.FinancialStatement.cs`
(jalur Laba Rugi dan `SusunBagian`), `AccGeneralLedgerService.Export.cs` (CSV Laba Rugi),
`GeneralLedgerController.cs`, `BudgetController#AmbilIzinAsync`, `AccessPermissionService.HasAccessAsync`,
`AccessPermissionAttribute` (tanpa `AllowMultiple`), `AccessPermissionFilter` (pesan `403`),
`AccBudgetService.NilaiBertanda`/`NilaiBulan`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `GeneralLedger/Services/AccGeneralLedgerService.RevenueTarget.cs` | Baru — `GetRevenueTargetAsync`, `AmbilTargetBerlakuAsync`, `SusunBarisTarget` (algoritma `SusunBagian`), kelas nilai `NilaiTarget` (selisih, capaian dua desimal `AwayFromZero`, sisa), `KeteranganTarget` |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildRevenueTargetCsvAsync`, `BarisTargetPendapatan` |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | + `AccessPermissionService` di konstruktor; + `GetRevenueTargets`, `ExportRevenueTargets`; + `TolakTanpaHakAnggaranAsync` (lapis 2) |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | + `RevenueTargetQuery`, `RevenueTargetResponse`, `RevenueTargetRowResponse`, `RevenueTargetAmountsResponse` |

Nol baris komentar. `AccGeneralLedgerService.FinancialStatement.cs`, `SusunBagian`, `GetIncomeStatementAsync`, dan
seluruh `Budget/**` **tidak** disunting. Nol tabel, kolom, migration, Resource/Action hak, baris `Program.cs`.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint baru persis `ACC-API-0.21`; tanpa delta |
| Database | Baca saja (`AsNoTracking`), tanpa transaksi |
| Keamanan/Auth | Lapis 1 atribut `GeneralLedger : Read`; lapis 2 `Budget : Read` di controller sebelum service; pesan `403` lapis 2 sama dengan filter. Akses Role tidak berubah (action "Read" yang ada) |

---

## 4. Dokumentasi endpoint

#### Corporate / Accounting / General Ledger

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/accounting/general-ledger/revenue-targets?legalEntityId=…&periodCode=2026-11` | Target lawan realisasi akun Pendapatan: bulan, kumulatif, setahun, sisa | `GeneralLedger : Read` + `Budget : Read` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/revenue-targets/export?…` | Unduh `target-pendapatan_{periode}.csv` | Sama |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE Strict `-Path` 4 berkas | 4/4, `VIOLATION: 0`, `REVIEW: 0` | `PASS` | Keluaran `Invoke-QbeConformanceCheck.ps1` |
| Build Rizki | DLL 09:26:13 WIB (> source terakhir 09:17:40) | `PASS` | Waktu berkas `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API (`01-uji-api.mjs`) | **9/9 `PASS`**, putaran pertama | `PASS` | `01-uji-api.json`, `01-revenue-targets-2026-11.json`, `01-target-pendapatan_2026-11.csv`, `01-kutipan-log.txt` |
| Lapis 2 dengan hak sementara (`02-lapis-dua-sementara.mjs`) | **1/1 `PASS`**; policy dipulihkan persis (9 izin) | `PASS` | `02-lapis-dua.json`, `02-cadangan-policy-sebelum.json` |

| ID | AC | Hasil sebenarnya |
|---|---|---|
| T1 | AC-1 | 2026-11 `200`, versi 2; 4001: target bulan 100.000.000, realisasi 0, selisih −100.000.000, capaian 0,00; kumulatif target 1.101.000.000, realisasi 2.000.000, selisih −1.099.000.000, capaian 0,18; setahun 1.201.000.000, sisa 1.199.000.000 |
| T2 | AC-2 | Tiga baris (4-0000, 4-1000, 4001) dan Total: realisasi bulan dan kumulatif sama persis dengan `income-statement` 2026-11 |
| T3 | AC-3 | 2026-01: target Januari 4001 = 101.000.000 (v2), bukan 100.000.000 (v1 Digantikan) |
| T4 | AC-4 | 2020-06 `200`, `TargetAvailable = false`, "Belum ada anggaran disetujui untuk 2020.", seluruh target/selisih/capaian/sisa `null`, realisasi 0 |
| T6 | AC-6 | Hanya kode berawalan 4; 5-1001 tidak ada; hierarki `4-0000` (Group, 0) → `4-1000` (Group, 1) → `4001` (Account, 2); induk = anak; 2019-03 menampilkan target 4001 Rp 10.000.000 tanpa realisasi |
| T7 | AC-7 | `2026/11` → `400`; `2099-01` → `404` |
| T8 | AC-8 lapis 1 | LOKET → `403` (laporan dan unduhan); penyetuju (punya `Budget : Read`, tanpa `GeneralLedger : Read`) → `403` |
| T8b | AC-8 lapis 2 | Policy Logistik × Staff Logistik sementara: + `GeneralLedger : Read`, − `Budget : Read` → Laba Rugi `200` (lapis 1 lolos), target pendapatan `403` dan unduhan `403` dengan pesan filter; log Warning "Akses target pendapatan ditolak: tanpa hak Budget : Read." pada kedua aksi. Policy dipulihkan; himpunan izin sama persis dengan cadangan; penyetuju kembali `200` di Anggaran |
| T9 | AC-9 | CSV `target-pendapatan_2026-11.csv`, BOM, `;`, 12 kolom, kepala "Anggaran 2026 versi 2", baris 4001 `100000000,00;0,00;-100000000,00;0,00;1101000000,00;2000000,00;…;0,18;…`, baris Total Pendapatan; CSV 2020-06 menulis alasan tanpa target |
| T10 | AC-9 | 8 baris log: Info dengan badan hukum, periode, versi (atau "belum ada anggaran disetujui"); Warning untuk `400`/`404`; Export dengan jumlah baris; tanpa nominal |

Kutipan log (`01-kutipan-log.txt`):

```text
FinancialStatement.RevenueTarget [Information]: Target pendapatan November 2026 badan hukum PT Metropolitan Medical Centre berhasil diambil; target: Anggaran 2026 versi 2.
FinancialStatement.RevenueTarget [Information]: Target pendapatan Juni 2020 badan hukum PT Metropolitan Medical Centre berhasil diambil; belum ada anggaran disetujui untuk 2020.
FinancialStatement.RevenueTarget [Warning]: Periode akuntansi tidak ditemukan.
GeneralLedger.Export [Information]: Target pendapatan November 2026 badan hukum PT Metropolitan Medical Centre diunduh: 3 baris; target: Anggaran 2026 versi 2.
```

Uji manual: `PASS` lewat skrip API. **Tidak dijalankan:** unit test (kesepakatan kerja Rizki, `ACC-DEC-081`).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 2026-11 versi 2; target, selisih, capaian, sisa (`F69`) | Terpenuhi | T1 |
| AC-2 Realisasi = Laba Rugi (`F70`) | Terpenuhi | T2 |
| AC-3 Versi Digantikan tidak dipakai (`F73`) | Terpenuhi | T3 |
| AC-4 Tanpa versi Disetujui (`F72`) | Terpenuhi | T4 |
| AC-5 Akun tak dianggarkan → target 0, capaian `null` (`F71`) | `SOURCE VERIFIED` — DB dev hanya punya realisasi di 4001 yang dianggarkan. Di source: akun tanpa baris anggaran diberi `NilaiTarget.Kosong(true)` (target 0) lalu `Capaian` mengembalikan `null` untuk target ≤ 0 (`AccGeneralLedgerService.RevenueTarget.cs`); jalur `null` yang sama terbukti runtime pada T4 | Source + T4 |
| AC-6 Hanya Pendapatan, hierarki, akun nol tersembunyi (`F76`) | Terpenuhi | T6 |
| AC-7 `400`/`404` (`F74`) | Terpenuhi | T7 |
| AC-8 `403` kedua lapis (`F75`) | Terpenuhi | T8, T8b |
| AC-9 CSV dan log tanpa nominal (`F78`, `F79`) | Terpenuhi | T9, T10 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari task ini |
| Perubahan data dev | Policy Logistik × Staff Logistik diubah sementara untuk T8b lalu **dipulihkan persis** (9 izin; terverifikasi). Tidak ada data lain yang ditulis |
| Masalah yang diketahui | Sel angka negatif di CSV ditulis apa adanya (`-100000000,00`), sama dengan CSV Laba Rugi |
| Risiko tersisa | AC-5 runtime menunggu data akun Pendapatan tak dianggarkan; task FE menguji tampilannya lewat simulasi |
| Perubahan sampingan | `NONE` |
| Status Git | `M` `GeneralLedgerController.cs`, `FinancialStatementDtos.cs`, `AccGeneralLedgerService.Export.cs`; baru `AccGeneralLedgerService.RevenueTarget.cs`, laporan ini; roadmap dan traceability — belum di-commit |
| Langkah berikutnya | `FE-ACC-FIN-008-05` — layar Target Pendapatan |
