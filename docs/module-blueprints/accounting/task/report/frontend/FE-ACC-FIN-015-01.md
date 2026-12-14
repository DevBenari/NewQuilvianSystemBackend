# Laporan Perubahan Frontend — `FE-ACC-FIN-015-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-015-01` |
| Judul | Menu dan layar Realisasi Anggaran Beban |
| Slice | Gelombang pengiriman `FIN-15` (ACC-FIN-015 realisasi anggaran beban) |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 13, kartu `FE-ACC-FIN-015-01` beserta catatan bersama ACC-FIN-015 (12 aturan build) |
| Trace | `FR-FIN-161`; sisi layar `FR-FIN-155`..`160`, `162`; `ACC-DEC-314`, `316`..`319`, `321`, `322`, `324` butir 5; desain `03-frontend-architecture.md` bagian 26.1–26.7, 26.9 (skema `FE-RB1`) |
| Contract version | `ACC-API-0.28` (`GET /general-ledger/expense-budget-actuals`, `/expense-budget-actuals/export`, enum `BudgetUsageFlag`), `ACC-PERMISSION-0.19` (`GeneralLedger : Read` + `Budget : Read`) — `approved` Rizki 14 Desember 2026 (`GATE-DESAIN-1214`) |
| Dependency | `BE-ACC-FIN-015-01` ✅ 14 Desember 2026 (kode belum di-commit; DLL dibangun Rizki), `FE-ACC-FIN-008-05` ✅ |
| Klasifikasi | `MEDIUM` — satu layar laporan baru meniru Target Pendapatan, satu thunk di slice yang ada, satu perluasan aditif `FinancialStatementTable`, satu butir menu |
| Task mode | `FRONTEND` — perintah Rizki 14 Desember 2026 (`build-module-frontend FE-ACC-FIN-015-01`); laporan ini di backend lewat wewenang sempit laporan task |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` (`src/**`); skrip uji `test-with-agy/accounting/fe-015-01-20261214/` (tidak dilacak) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `26abb332b` (`RizkiV2`); perubahan task ini di-commit `3f52fd02e` dan di-push atas perintah Rizki 14 Desember 2026 |
| Commit backend yang dijadikan rujukan | `ba7b30e6` (`rizkiG`) + kode `BE-ACC-FIN-015-01` yang belum di-commit (DLL berjalan di server Rizki) |
| Tanggal | 14 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-10 terbukti 14 Desember 2026. Uji layar Playwright 16 skenario terhadap `next dev` dan backend Rizki: putaran 2 15 `PASS` + 1 `FAIL` (L02, asersi kartu peka huruf di skrip); penilaian ulang `01b` 2/2 `PASS`. `npx eslint` 10 berkas tersentuh 0 galat; `npm run lint` penuh 0 galat (1284 peringatan lama, nol dari berkas tersentuh); rute `200`. `npm run build` dijalankan Rizki 14 Desember 2026 (berhasil menurut Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

`BE-ACC-FIN-015-01` sudah menyediakan laporan anggaran Beban lawan realisasi beban langsung per akun. Laporan itu belum punya
layar. Task ini menambah butir menu dan layar Realisasi Anggaran Beban.

## 2. Proses bisnis dari sisi pengguna

Contoh: staf keuangan PT Metropolitan Medical Centre memeriksa pemakaian anggaran beban Januari 2031.

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Staf (`GeneralLedger : Read` + `Budget : Read`) | Menu Akuntansi → **Realisasi Anggaran Beban**, tepat sesudah Target Pendapatan dan sebelum Rekap Akun Pajak. Sebelum periode dipilih: "Pilih periode untuk menampilkan realisasi anggaran beban."; Unduh CSV dan Cetak mati |
| 2 | Staf | Pilih periode "Januari 2031 (2031-01)"; unit bawaan "Semua unit" |
| 3 | Sistem | Kotak info "Anggaran: Anggaran 2031 versi 5 · disetujui …" dan "Unit biaya: Semua unit"; catatan alokasi "Realisasi adalah beban langsung. Akun alokasi biaya 5-2004 dan 5-2005 tidak dihitung."; empat kartu (terpakai bulan, terpakai kumulatif, realisasi kumulatif, sisa anggaran setahun); tabel hierarki 12 kolom angka/tanda + kolom akun, subtotal induk, dan baris Total Beban |
| 4 | Staf | Pilih unit "CC-MMC-00001 · Pusat Biaya Pelayanan Medis" → catatan unit "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung."; baris 5-2002 110,00 % bertanda "Melebihi anggaran" |
| 5 | Staf | Klik realisasi bulan atau kumulatif sebuah akun → Buku Besar akun itu pada rentang yang sama, ikut tersaring unit bila unit dipilih |
| 6 | Staf | Tahun tanpa versi Disetujui (2020) → catatan "Belum ada anggaran disetujui untuk 2020." + **Buka Anggaran** |
| 7 | Staf | Unduh CSV, Cetak, Muat Ulang |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/app/corporate/accounting/expense-budget-actuals/page.jsx`, `expense-budget-actuals-client.jsx` | Baru | Rute, pola `revenue-targets` (metadata "Realisasi Anggaran Beban") |
| `src/components/view/corporate/accounting/general-ledger/expense-budget-actual-view.jsx` | Baru (285 baris) | Skema `FE-RB1`: hero, saringan periode + unit, tombol, tiga catatan, kotak cakupan, kartu ringkasan, tabel, `AccessDeniedGate` |
| `src/lib/hooks/corporate/accounting/general-ledger/use-expense-budget-actual.jsx` | Baru (437 baris) | Meniru `use-revenue-target.jsx` + pemilih unit; parameter `legalEntityId`, `periodCode`, `costCenterId`; unduhan blob lewat `InstanceAxios`; cetak; buka Buku Besar (akun, rentang, unit); buka Anggaran; ganti periode/unit/badan hukum membatalkan hasil lama |
| `src/lib/constants/corporate/accounting/general-ledger/expense-budget-actual-constants.jsx` | Baru (117 baris) | Config layar, sumber pemilih unit, peta tanda (`1` Melebihi anggaran, `2` Tanpa anggaran), keadaan kosong, salinan teks dan label kolom, kunci nilai |
| `src/utils/corporate/accounting/general-ledger/expense-budget-actual-utils.js` | Baru (140 baris) | Normalisasi baris + baris Total Beban, pemformat terpakai ("—" berbunyi "tidak ada anggaran") dan tanda, rentang tautan Buku Besar, label unit "{kode} · {nama} (nonaktif)", nama berkas CSV |
| `src/style/corporate/accounting/expense-budget-actual-view.module.css` | Baru (41 baris) | Salinan aturan cetak `revenue-target-view.module.css` + `.scopeLines` (token `--space-1`) |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+51) | Thunk `getExpenseBudgetActuals`, potongan state `expenseBudgetActuals*` dengan penjaga `requestId` dan abort, `clearExpenseBudgetActuals`, tiga selector |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui (+4/−1, EXTEND aditif) | `column.format` boleh berupa fungsi pemformat; kunci `percent`/`signed`/kosong tetap seperti semula |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+6, CRLF terjaga) | Butir `corporateAccountingExpenseBudgetActuals` (ikon `RiWallet3Line`, sudah diimpor) di antara Target Pendapatan dan Rekap Akun Pajak; tanpa `requiredPermission` |

Nol baris komentar. Layar Target Pendapatan, Laba Rugi, Laba Rugi per Unit, Anggaran, dan `globals.css` tidak disunting. Nol
perubahan backend.

### 3.2 Delta terhadap desain

| Hal | Isi |
|---|---|
| Sumber pemilih unit | Desain merujuk pemilih unit Laba Rugi (`useSelectResource("costCenters")`, endpoint `/cost-centers/options`). Endpoint itu **tidak mengirim `IsActive`** (`CostCenterOptionResponse`), sehingga keterangan "(nonaktif)" (AC-4) tidak bisa dibentuk. Dipakai `GET /v1/corporate/human-resource/master-data/cost-centers` (hak sama `CostCenter : Read`, tersaring `legalEntityId`) lewat konfigurasi select berbentuk objek + `mapOption` (preseden `BLOOD_ORDER_SERVICE_UNIT_SELECT_RESOURCE`) — keputusan 2 bagian 4 |
| Nama berkas CSV | Header `Content-Disposition` tidak diekspos CORS (backend tanpa `WithExposedHeaders`), sehingga peramban tidak bisa membacanya. Nama dibentuk di klien dengan aturan backend (`realisasi-anggaran-beban_{periode}[_{kode unit}].csv`), pola yang sama dengan Laba Rugi dan Target Pendapatan. L08 membuktikan namanya sama persis dengan `Content-Disposition` backend |
| Label unit di kotak cakupan | Ditambahkan baris "Unit biaya: {Semua unit / kode · nama}" di bawah baris versi. Pemilih unit tidak tercetak, padahal AC-8 menuntut unit terpilih ada di cetakan |
| Baris versi | Ditaruh dalam `InformationAlert` info di luar wilayah saringan supaya ikut tercetak (sama dengan Target Pendapatan) |
| Catatan "Belum ada anggaran disetujui" + Buka Anggaran | Bertombol, sehingga ikut wilayah layar saja (tidak tercetak), sesuai AC-8 "tanpa catatan interaktif" |

Tidak ada delta kontrak. Bentuk respons, kode status, dan teks pesan dibaca apa adanya.

## 4. Gerbang keputusan base component

Rujukan visual: layar Target Pendapatan (`FE-T1`) + pemilih unit Laba Rugi (`FE-L3`).

`UI GATE: 8 elemen — REUSE 6, EXTEND 1, COMPOSE 1, WRAP 0, NEW 0`

| Kebutuhan UI | Base component | Bukti | Status |
|---|---|---|---|
| Hero + badan hukum | `Hero`, `AccountingHeroLegalEntity` | `revenue-target-view.jsx` | `REUSE` |
| Saringan periode, unit, Unduh/Cetak/Muat Ulang | `DataFilter`, `FilterSelect`, `ResourceFilterSelect`, `BaseButton` | `income-statement-view.jsx` | `REUSE` (opsi "Semua unit" dirangkai di hook) |
| Baris versi + unit, catatan alokasi/unit/tanpa anggaran + Buka Anggaran, galat | `InformationAlert`, `BaseButton` | `revenue-target-view.jsx` | `REUSE` |
| Kartu ringkasan + tanda Total | `SummaryGrid` (`subtitle`) | `summary-grid.jsx` | `REUSE` |
| Tabel hierarki + tautan Buku Besar | `FinancialStatementTable` | enam pemakai | `REUSE` |
| Terpakai "—" berbunyi "tidak ada anggaran" + dua kolom tanda | `FinancialStatementTable` | `format` hanya kunci `percent`/`signed`; "—" berbunyi "tidak tersedia" | `EXTEND` aditif |
| Akses ditolak | `AccessDeniedGate` | pola layar Akuntansi | `REUSE` |
| Aturan cetak | pola `printRoot` | `revenue-target-view.module.css` | `COMPOSE` (module CSS baru, salinan pola + token) |

**Keputusan 1 — kolom Terpakai dan dua kolom Tanda.**
- **A. `EXTEND` aditif: `column.format` boleh berupa fungsi pemformat — dipilih (rekomendasi).** Perubahannya satu fungsi di
  `StatementAmount`. Kunci lama berjalan sama, jadi enam pemakai lain tidak berubah (regresi L13). Tanda tampil sebagai teks
  bertipografi tabel. Biayanya paling kecil.
- B. `EXTEND` dengan `renderValue(row)` + `StatusBadge` di sel tanda: lebih mencolok, tetapi menambah jalur render kedua dan warna
  lencana bisa hilang saat dicetak.
- C. Tanda ditulis di dalam sel persen: tetap butuh perluasan yang sama dengan A, dan tanda bulan/kumulatif bercampur dengan angka.

**Keputusan 2 — sumber pemilih unit.**
- **A. `GET /cost-centers` + `mapOption` → "(nonaktif)" — dipilih (rekomendasi).** Nol perubahan backend dan base component.
- B. Tetap `/options` seperti Laba Rugi: unit nonaktif dapat dipilih tanpa keterangan, sehingga AC-4 hanya sebagian.

Kedua keputusan tidak mengubah perilaku bawaan base component, sehingga dijalankan tanpa menunggu keputusan Rizki dan dicatat di sini.

## 5. Checklist konsistensi UI

| Pemeriksaan | Hasil |
|---|---|
| Grep warna literal (`#hex`, `rgb(a)`), `font-*`/`line-height`, `!important`, `<button`, `<table`, `btn-*`/`fw-*`/`fs-N` pada tujuh berkas baru | 0 temuan |
| Komentar pada berkas baru dan baris tambahan diff | 0 temuan |
| `fs-4` | Hanya pada ikon butir menu, pola seluruh `menu-items.jsx` |
| CSS baru | Aturan cetak salinan Target Pendapatan + `.scopeLines` (token `--space-1`); tanpa tipografi |
| Salinan teks | Bahasa Indonesia; terpakai "110,00 %"; `null` → "—" berbunyi "tidak ada anggaran"; tanda tertulis sebagai teks |
| Tangkapan diperiksa sendiri | `L02-2026-11-semua-unit`, `L02b-kartu-2026-11`, `L03b-kartu-2031-02` |

## 6. Verifikasi

| Butir | Hasil | Bukti |
|---|---|---|
| `npx eslint` 10 berkas tersentuh (9 JS/JSX + CSS) | `PASS` — 0 galat; CSS hanya "File ignored" | Keluaran terminal |
| `npm run lint` | `PASS` — 0 galat, 1284 peringatan lama; nol peringatan dari berkas tersentuh | `02-npm-run-lint.log` |
| Kompilasi `next dev` (server Rizki) | `/expense-budget-actuals`, `/revenue-targets`, `/income-statement`, `/unit-income-statement`, `/balance-sheet`, `/tax-account-summary`, `/budgets` → `200` | `curl` |
| `npm run build` | Dijalankan Rizki 14 Desember 2026 — berhasil menurut Rizki | Pernyataan Rizki |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik (tanpa unit test) | — |

**MANUAL TEST** (Playwright msedge, `ignoreHTTPSErrors` + geolokasi kantor, `next dev` dan backend Rizki, 14 Desember 2026; skrip
`test-with-agy/accounting/fe-015-01-20261214/01-uji-layar.mjs`, hasil `01-uji-layar.json`, nilai ulang `01b-nilai-ulang-l02.json`).
Setiap pemeriksaan tabel membandingkan sel layar lawan JSON `GET` yang sama.

| ID | AC | Hasil | Tangkapan |
|---|---|---|---|
| L01 | AC-1 | Menu … Anggaran → Target Pendapatan → **Realisasi Anggaran Beban** → Rekap Akun Pajak; urutan 14 butir Akuntansi tetap; klik membuka rute; teks belum pilih periode; Unduh dan Cetak mati | `L01-belum-pilih` |
| L02 + L02b | AC-2 | 2026-11 Semua unit: respons layar = JSON API; 13 kepala kolom; 48 sel sama (beda 0); "Anggaran: Anggaran 2026 versi 2 · disetujui 1 Des 2026"; "Unit biaya: Semua unit"; halaman 1585 ≤ 1600 px. Kartu: "Terpakai November 2026" 0,00 %, "Terpakai Jan–Nov 2026" 0,00 %, "Realisasi Jan–Nov 2026" Rp 0, "Sisa Anggaran Setahun" Rp 1.080.000 = Total JSON | `L02-2026-11-semua-unit`, `L02b-kartu-2026-11` |
| L03 + L03b | AC-3 | 2031-02 Semua unit, 72 sel sama. Baris 5-2002: anggaran Rp 0, realisasi Rp 300.000, terpakai "—" berbunyi "tidak ada anggaran", tanda "Tanpa anggaran"; kumulatif 106,67 % "Melebihi anggaran"; sisa (Rp 100.000). Kartu 1,67 % / 4,27 % / Rp 1.600.000 / Rp 215.900.000 = Total JSON | `L03-2031-02-tanpa-anggaran`, `L03b-kartu-2031-02` |
| L04 | AC-5 | Catatan alokasi persis "Realisasi adalah beban langsung. Akun alokasi biaya 5-2004 dan 5-2005 tidak dihitung."; kedua akun tidak ada di tabel; 72 sel sama | — |
| L05 | AC-3, AC-4 | Pilihan: "Semua unit" + lima unit "kode · nama". 2031-01 CC-MMC-00001: catatan unit; 5-2002 Rp 1.000.000 / Rp 1.100.000 / Rp 100.000 / **110,00 %** / **Melebihi anggaran** (`F202` dari data nyata, tanpa simulasi); 72 sel sama | `L05-2031-01-cc-mmc-00001-melebihi` |
| L06 | AC-7 | Realisasi bulan 5-2002 (CC-MMC-00001, 2031-01) → Buku Besar akun itu 2031-01-01..2031-01-31 bertoken unit; permintaan Buku Besar membawa `accountId`, `dateFrom`, `dateTo`, dan `costCenterId`. Realisasi kumulatif (2031-02 Semua unit) → 2031-01-01..2031-02-28 tanpa unit | `L06a-buku-besar-unit-bulan`, `L06b-buku-besar-kumulatif` |
| L07 | AC-4 | Pusat Laba CC-MMC-00002 2031-01: API 0 baris → keadaan kosong + catatan unit dan label unit; Total 0 | `L07-pusat-laba-cc-mmc-00002` |
| L08 | AC-8 | Unduh `realisasi-anggaran-beban_2026-11.csv` dan `realisasi-anggaran-beban_2026-11_CC-MMC-00001.csv`; nama = `Content-Disposition` backend; isi sama dengan unduhan API kecuali baris "Diunduh"; BOM; 14 kolom | berkas CSV `L08-*` |
| L09 | AC-8 | Cetak: saringan, tombol, dan sidebar tidak tercetak; baris versi, unit terpilih, catatan alokasi, catatan unit, dan tabel tercetak. Lebar A4 lanskap: tabel 2018 px lawan wadah 1076 px (bagian 8) | `L09-cetak`, `L09-cetak-a4-landscape.pdf` |
| L10 | AC-6 | 2020-12: "Belum ada anggaran disetujui untuk 2020."; baris versi tidak tampil; 5-2003 realisasi Rp 40.000, anggaran/selisih/terpakai/sisa "—", tanda kosong; sel sama dengan JSON; **Buka Anggaran** → `/corporate/accounting/budgets` | `L10-2020-tanpa-anggaran` |
| L11 | AC-4 | Simulasi daftar unit (`route.fulfill` `GET /cost-centers`, CC-MMC-00005 `isActive=false`; izin Rizki — master HR tidak disentuh): pilihan "CC-MMC-00005 · Pusat Biaya Departemen Keperawatan (nonaktif)" dapat dipilih, pemicu menampilkan label nonaktif, laporan berunit dari API sungguhan `200` | `L11-simulasi-unit-nonaktif` |
| L12 | AC-9 | Respons 2026-11 ditunda 6 detik (`route` tunda) sesudah periode diganti ke 2031-01 → tampilan tetap 2031 versi 5, sel sama dengan JSON 2031-01 | `L12-respons-terlambat` |
| L13 | AC-10 | Regresi: Target Pendapatan 2026-11 40 sel sama dengan JSON (tabel yang diperluas) dan baris versi tetap; Laba Rugi 16 baris, Laba Rugi per Unit 11, Neraca 21, Rekap Akun Pajak 1 — semuanya `200` | `L13a`..`L13e` |
| L14 | AC-9 lapis 1 | LOKET dan penyetuju aset (hak asli 9 izin: tanpa `GeneralLedger : Read`, dengan `Budget : Read`) melihat "Ups! Akses Ditolak" | `L14a-loket-ditolak`, `L14b-penyetuju-asli-ditolak` |
| L15 | AC-9 lapis 2 | Role-access sementara (izin Rizki) pada pasangan Logistik × Staff Logistik: hak asli + `GeneralLedger : Read` + `AccountingPeriod : Read` **tanpa** `Budget : Read` → laporan `403` dan layar Akses Ditolak, Laba Rugi tetap `200`; dengan kedua hak → `200`, 72 sel sama, versi 5. Policy dipulihkan persis 9/9; sesudahnya `403` lagi | `L15a-lapis2-tanpa-budget-read-ditolak`, `L15b-kedua-hak-tampil` |
| L16 | — | Audit jaringan: 49 permintaan laporan, daftar unit, dan periode milik SuperAdmin semuanya `200`; nol `pageerror`. Galat konsol hanya CSP foto profil (`api-dev`, bawaan lingkungan) dan `403` yang diharapkan pada akun tanpa hak | — |

**Putaran yang gagal (dicatat apa adanya).**
1. Putaran 1 (`01a-uji-layar-putaran1.*`): galat skrip pada langkah pertama. Butir menu tidak ditemukan karena skrip membuka
   `/corporate/accounting`, tempat grup sidebar laporan masih tertutup. Diagnosis `00-diag-menu.mjs` membuktikan butirnya ada di urutan
   yang benar. Skrip dibetulkan agar membuka Target Pendapatan lebih dulu. Kode aplikasi tidak berubah.
2. Putaran 2: 15 `PASS`, 1 `FAIL`. L02 gagal hanya pada asersi kartu: skrip mencari "Terpakai November 2026" di `innerText`, padahal
   judul kartu `SummaryGrid` dibuat kapital oleh `text-transform: uppercase`. `innerText` mengembalikan "TERPAKAI NOVEMBER 2026"; isi DOM
   tetap "Terpakai November 2026". Seluruh sel tabel L02 cocok (beda 0).
3. Nilai ulang `01b-nilai-ulang-l02.mjs`: kartu dibaca per bagian (judul, nilai, subjudul) lewat `textContent` lalu dibandingkan dengan
   Total JSON 2026-11 dan 2031-02 → 2/2 `PASS`. Gaya terhitung judul terbukti `uppercase`. Kode aplikasi tidak berubah.

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Menu sesudah Target Pendapatan, sebelum Rekap Akun Pajak; keadaan belum pilih; Unduh/Cetak mati (`F209`) | Terpenuhi | L01 |
| AC-2 2026-11 versi 2; setiap angka sama dengan `GET`; layar tidak menghitung sendiri (`F198`, `F205` tampilan) | Terpenuhi | L02, L02b |
| AC-3 Terpakai dua desimal "%"; `null` → "—" berbunyi "tidak ada anggaran"; tanda tertulis (`F203`, `F209`, `F202`) | Terpenuhi — `F202` dari data nyata Anggaran 2031 versi 5 | L03, L05 |
| AC-4 "Semua unit" + unit termasuk nonaktif berketerangan; Pusat Laba berunit sama dengan API; unit nonaktif dapat dipilih (`F200`, `F206`) | Terpenuhi — keterangan nonaktif lewat simulasi daftar unit (DB dev tanpa unit nonaktif; izin Rizki) | L05, L07, L11 |
| AC-5 Catatan alokasi persis; kedua akun alokasi tidak di tabel (`F201`) | Terpenuhi | L04 |
| AC-6 2020 catatan + Buka Anggaran; kolom anggaran "—"; realisasi tetap; baris versi tidak tampil (`F204`, `F209`) | Terpenuhi | L10 |
| AC-7 Tautan Buku Besar rentang bulan dan kumulatif, tersaring unit bila dipilih (`F209`) | Terpenuhi | L06 |
| AC-8 Nama CSV Semua unit dan satu unit; cetakan tanpa saringan/tombol, memuat versi, unit, alokasi, tabel (`F210`) | Terpenuhi — dengan keterbatasan lebar cetak (bagian 8) | L08, L09 |
| AC-9 Tanpa salah satu hak → akses ditolak (`F208` tampilan); respons terlambat tidak menimpa | Terpenuhi — lapis 1 dan lapis 2 diuji langsung lewat role-access; tunda respons lewat simulasi | L12, L14, L15 |
| AC-10 Regresi Target Pendapatan, Laba Rugi, Laba Rugi per Unit, Rekap Akun Pajak, Neraca; urutan menu; lint; rute `200` | Terpenuhi | L01, L13, bagian 6 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini; roadmap dan traceability 14 Desember 2026 |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Skema `FE-RB1`; `DEV_DISCRETION` (`ACC-DEC-319`, `322`): rupa tanda (teks bertipografi tabel, tanpa warna), urutan kartu, ikon menu `RiWallet3Line`, bunyi keadaan kosong |
| Keterbatasan cetak | Tabel 13 kolom (±2018 px) lebih lebar dari kertas A4 lanskap (wadah 1076 px), sehingga kolom paling kanan terpotong saat dicetak. Sama dengan keterbatasan Target Pendapatan `FE-ACC-FIN-008-05`. Membuatnya muat menuntut perubahan lebar kolom bawaan `FinancialStatementTable` atau aturan cetak `!important`, keduanya di luar wewenang task. CSV memuat 14 kolom lengkap |
| Subjudul tanda pada kartu | Tidak teramati berisi: di semua kombinasi data uji (2031-01 dan 2031-02 × Semua unit + lima unit; `01c-cek-tanda-total.json`), Total tidak pernah bertanda karena realisasi total tidak melampaui anggaran total. Fungsi labelnya sama dengan kolom tanda yang teruji di L03/L05 |
| Pemilih unit tanpa `CostCenter : Read` | Pemilih menulis "Anda tidak memiliki akses ke menu atau fitur ini." sementara laporan Semua unit tetap tampil (L15). Perilakunya sama dengan Laba Rugi, sesuai risiko kartu |
| Catatan uji lapis 2 | `AccountingPeriod : Read` ditambahkan sementara bersama `GeneralLedger : Read`. Tanpa hak itu, daftar periode sudah `403` lebih dulu, sehingga penolakan tidak terbukti berasal dari ketiadaan `Budget : Read` |
| Dependency backend | Tidak ada delta kontrak. Catatan: `Content-Disposition` tidak diekspos CORS (bagian 3.2), sama untuk semua unduhan laporan |
| Data uji | Tidak ada data bisnis yang ditulis. Satu-satunya tulisan: policy role-access sementara (dicadangkan di `01-cadangan-policy.json`, dipulihkan persis 9/9). Simulasi peramban: daftar unit (L11) dan respons tertunda (L12) |
| Status Git frontend | Sepuluh berkas task ini (bagian 3.1) di-commit `3f52fd02e` di `RizkiV2` dan di-push 14 Desember 2026. Berkas lain yang ber-`M`/`??` di working tree (Anggaran, rekonsiliasi pajak, jurnal, dll.) bukan milik task ini, tidak disentuh, dan tidak ikut commit |
| Langkah Rizki | Merge ke integration (pemeriksaan read-only: merge-tree bersih, nol migration) |
| Langkah berikutnya | `BE-ACC-FIN-015-02` (penjagaan akun alokasi) → `FE-ACC-FIN-015-02` |
