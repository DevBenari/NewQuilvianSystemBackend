# Laporan Perubahan Frontend — `FE-ACC-FIN-008-05`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-008-05` |
| Judul | Layar Target Pendapatan |
| Slice | Gelombang pengiriman `FIN-8` |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 5, kartu `FE-ACC-FIN-008-05` |
| Trace | `FR-FIN-076`..`080`, `082`, `083`; `ACC-DEC-200`..`210`; `03-frontend-architecture.md` bagian 19 (skema `FE-T1`) |
| Contract version | `ACC-API-0.21` (`GET /general-ledger/revenue-targets`, `/revenue-targets/export`) — approved Rizki 2 Desember 2026 (`GATE-DESAIN-1202`) |
| Dependency | `BE-ACC-FIN-008-05` ✅ (commit backend `4d4d52ba`), `FE-ACC-FIN-013-01` ✅ |
| Task mode | `FRONTEND` — perintah Rizki 2 Desember 2026 "commit dulu, lalu lanjut FE-ACC-FIN-008-05" |
| Target tulis | Repository `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan ini dan baris status roadmap/traceability di repository backend |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `48ca312a4` |
| Tanggal | 2 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-8 terbukti 2 Desember 2026: uji layar Playwright terhadap `next dev` dan backend Rizki **8/8** (putaran ketiga, bagian 6) + regresi Laba Rugi 1/1, `npm run lint` 0 galat, rute terkompilasi `200`. AC-3 (akun tak dianggarkan) dan kolom "—" AC-4 lewat simulasi `route.fulfill` (diizinkan DoD kartu). Keterbatasan cetak tercatat di bagian 8. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

Backend sudah menghitung target lawan realisasi pendapatan (`BE-ACC-FIN-008-05`), tetapi belum ada layar untuk
membacanya. Task ini menambah menu dan layar Target Pendapatan.

## 2. Proses bisnis

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Staf keuangan (`GeneralLedger : Read` + `Budget : Read`) | Menu Akuntansi → **Target Pendapatan** (sesudah Anggaran) → pilih periode |
| 2 | Sistem | Baris "Target: Anggaran 2026 versi 2 · disetujui 1 Des 2026"; empat kartu (capaian bulan, capaian kumulatif, realisasi kumulatif, sisa target); tabel hierarki sebelas kolom angka |
| 3 | Staf | Klik realisasi bulan/kumulatif sebuah akun → Buku Besar akun itu pada rentang yang sama |
| 4 | Staf | Tahun tanpa anggaran Disetujui → catatan kuning + **Buka Anggaran** |
| 5 | Staf | Unduh CSV, Cetak, Muat Ulang |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/app/corporate/accounting/revenue-targets/page.jsx`, `revenue-targets-client.jsx` | Baru | Rute, pola `income-statement` |
| `src/components/view/corporate/accounting/general-ledger/revenue-target-view.jsx` | Baru | Skema `FE-T1` |
| `src/lib/hooks/corporate/accounting/general-ledger/use-revenue-target.jsx` | Baru | Periode, muat ulang, unduhan, cetak, buka Buku Besar/Anggaran; galat laporan **dan** 403 daftar periode diteruskan ke `AccessDeniedGate` |
| `src/lib/constants/corporate/accounting/general-ledger/revenue-target-constants.jsx` | Baru | Config, salinan teks, keadaan kosong, kunci nilai |
| `src/utils/corporate/accounting/general-ledger/revenue-target-utils.js` | Baru | Normalisasi nilai dan baris (bentuk sama dengan baris laporan keuangan) + baris Total Pendapatan |
| `src/style/corporate/accounting/revenue-target-view.module.css` | Baru | Salinan aturan cetak `income-statement-view.module.css` |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui | + `getRevenueTargets`, potongan state `revenueTargets*` (pola `requestId`), `clearRevenueTargets`, tiga selector |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui (EXTEND aditif) | Kolom boleh membawa `format: "percent"`; tanpa itu tetap rupiah |
| `src/utils/corporate/accounting/general-ledger/financial-statement-utils.js` | Diperbarui | + `formatStatementPercent` (dua desimal, `null` → "—") |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui | + butir Target Pendapatan sesudah Anggaran (ikon `RiFocus2Line`) |

Nol baris komentar. Layar Laba Rugi, Neraca, Rasio, dan Anggaran tidak disunting.

### 3.2 Delta terhadap desain

| Hal | Isi |
|---|---|
| Baris versi target | Skema menaruhnya di bawah pemilih periode; dibuat sebagai `InformationAlert` info di luar wilayah filter supaya ikut tercetak |
| 403 daftar periode | Ditemukan saat uji: akun tanpa hak membaca periode akuntansi melihat "Badan hukum ini belum memiliki periode akuntansi." — menyesatkan. Hook meneruskan 403 itu ke `AccessDeniedGate` (layar ini saja; Laba Rugi punya pola yang sama dan tidak disentuh) |

## 4. Gerbang keputusan base component

`UI GATE: 6 elemen — REUSE 5, EXTEND 1 (aditif), COMPOSE 0, WRAP 0, NEW 0`

| Elemen | Status | Bukti / keputusan |
|---|---|---|
| Hero + badan hukum | `REUSE` `Hero`, `AccountingHeroLegalEntity` | Layar Laba Rugi |
| Filter periode + Unduh/Cetak/Muat Ulang | `REUSE` `DataFilter`, `FilterSelect`, `BaseButton` | Layar Laba Rugi |
| Versi target, catatan tanpa target, galat | `REUSE` `InformationAlert` | Layar Laba Rugi |
| Kartu ringkasan | `REUSE` `SummaryGrid` | Layar Laba Rugi |
| Akses ditolak | `REUSE` `AccessDeniedGate` | Pola layar Akuntansi |
| Tabel hierarki + kolom capaian | `REUSE` `FinancialStatementTable` + **`EXTEND` aditif** `format: "percent"` | Pilihan: (1) EXTEND aditif — **dipilih (rekomendasi)**: satu gaya dengan laporan lain, bawaan tidak berubah, regresi Laba Rugi dibuktikan W9; (2) `DataTable` sendiri dengan label hierarki disalin — ditolak karena menduplikasi logika indentasi/subtotal. Tidak mengubah perilaku bawaan, sehingga tidak menunggu keputusan Rizki |

## 5. Checklist konsistensi UI

| Pemeriksaan | Hasil |
|---|---|
| Grep warna literal, `font-*`/`line-height`, `<button`/`btn-*`, `<table`, `fw-*`/`fs-*` (selain `fs-4` ikon menu yang memang pola menu), `!important`, komentar pada baris tambahan | 0 temuan |
| CSS baru | Hanya salinan aturan cetak Laba Rugi (token `--space-3`, variabel sidebar) |
| Salinan teks | Bahasa Indonesia; capaian "0,18 %", `null` "—" dengan label baca "tidak tersedia" |
| Tangkapan diperiksa | `W02-2026-11` (versi, kartu, tabel), `W06-cetak`, `W07-penyetuju-tanpa-gl` |

## 6. Verifikasi

| Butir | Hasil | Bukti |
|---|---|---|
| `npm run lint` | `PASS` — 0 galat (1.278 peringatan, sama dengan sebelum task) | Keluaran terminal |
| Kompilasi `next dev` (server Rizki) | `/revenue-targets`, `/income-statement`, `/balance-sheet`, `/budgets` → `200` | `curl` |
| `npm run build` | `NOT RUN` — milik Rizki | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja Rizki | — |

**MANUAL TEST** (Playwright msedge, `next dev` dan backend Rizki, 2 Desember 2026; skrip
`test-with-agy/accounting/fin-008-05-20261202/03-uji-layar.mjs`, hasil `03-uji-layar.json`).

| ID | AC | Hasil | Tangkapan |
|---|---|---|---|
| W1 | AC-1 | Menu: … Anggaran → **Target Pendapatan** → Rekonsiliasi Control Account; belum pilih periode → "Pilih periode untuk menampilkan target pendapatan."; Unduh/Cetak mati | `W01-belum-pilih` |
| W2 | AC-2 | 2026-11: "Target: Anggaran 2026 versi 2 · disetujui 1 Des 2026"; sebelas kolom; 4001: Rp 100.000.000, Rp 0, (Rp 100.000.000), 0,00 %, Rp 1.101.000.000, Rp 2.000.000, (Rp 1.099.000.000), 0,18 %, Rp 1.201.000.000, Rp 1.199.000.000 — sama dengan API; kartu Capaian Jan–Nov 2026 dan Sisa Target Setahun | `W02-2026-11` |
| W8 | — | Tabel lebar bergulir di dalam kartu; halaman tidak melebar (1585 ≤ 1600) | — |
| W5 | AC-5 | Klik realisasi kumulatif 4001 → Buku Besar 4001 `from=2026-01-01&to=2026-11-30` | — |
| W6 | AC-6 | Unduh `target-pendapatan_2026-11.csv` (berisi versi dan Total Pendapatan); cetak: filter dan tombol hilang, baris versi dan tabel tercetak | `W06-cetak` |
| W3 | AC-3 | Simulasi baris 4009 tak dianggarkan (`route.fulfill`): target Rp 0, capaian "—" (bukan 0,00 %) | `W03-simulasi-tak-dianggarkan` |
| W4 | AC-4 | 2020-06 nyata: catatan "Belum ada anggaran disetujui untuk 2020." tanpa baris versi; **Buka Anggaran** membuka `/corporate/accounting/budgets`; simulasi satu baris realisasi: delapan sel "—", realisasi Rp 500.000 | `W04-2020-tanpa-target` |
| W7 | AC-7 | LOKET dan penyetuju (tanpa `GeneralLedger : Read`) melihat "Akses Ditolak" | `W07-penyetuju-tanpa-gl` |
| W9 | regresi | Laba Rugi 2026-11 tetap rupiah, tanpa format persen (`05-regresi-laba-rugi.mjs`) | `W09-regresi-laba-rugi` |

**Putaran yang gagal (dicatat apa adanya).**
1. Putaran 1: 4/8. W2–W4 gagal karena skrip membaca teks sel beserta teks pembaca layar ("Rp 100.000.000Rp
   100.000.000"). Nilai di layar benar. W7 gagal sungguhan: penyetuju melihat "Badan hukum ini belum memiliki
   periode akuntansi." karena daftar periode `403` — diperbaiki di hook (bagian 3.2).
2. Putaran 2: 5/8. Regex `\s` di skrip kehilangan backslash, sehingga huruf "s" ikut terhapus dari nama akun.
   Skrip dibetulkan; tidak ada perubahan kode aplikasi.
3. Putaran 3: 8/8.

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Menu sesudah Anggaran; keadaan kosong; Unduh/Cetak mati (`F77`) | Terpenuhi | W1 |
| AC-2 2026-11 versi 2 dan angka 4001 sama dengan API, tanpa hitung ulang (`F69`, `F77`) | Terpenuhi | W2 |
| AC-3 Capaian dua desimal "%"; `null` → "—", bukan "0,00 %" (`F71`) | Terpenuhi — simulasi `route.fulfill` (DB dev tanpa akun tak dianggarkan) | W3 |
| AC-4 2020-06 catatan + Buka Anggaran; target "—"; realisasi tetap (`F72`) | Terpenuhi — catatan dan tautan nyata; sel "—" lewat simulasi baris | W4 |
| AC-5 Realisasi bertaut ke Buku Besar dengan rentang sesuai (`F77`) | Terpenuhi | W5 |
| AC-6 CSV `target-pendapatan_{periode}.csv`; cetak tanpa filter, tombol, catatan (`F78`) | Terpenuhi | W6 |
| AC-7 Tanpa salah satu hak → akses ditolak (`F75`) | Terpenuhi | W7 |
| AC-8 `npm run lint` nol galat; rute `200` | Terpenuhi | Bagian 6 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Skema `FE-T1`; `DEV_DISCRETION` susunan kartu dan ikon menu |
| Keterbatasan cetak | Tabel sebelas kolom (lebar ±1773 px) lebih lebar dari kertas; saat dicetak, kolom paling kanan (Target Setahun, Sisa Target) terpotong oleh wadah tabel yang bergulir. Membuatnya muat menuntut mengubah lebar kolom bawaan `FinancialStatementTable` atau aturan cetak `!important` — keduanya di luar wewenang task tanpa keputusan. CSV memuat dua belas kolom lengkap |
| Temuan bersama | Laba Rugi (dan layar laporan lain dengan pola yang sama) juga menampilkan "belum memiliki periode akuntansi" ketika daftar periode `403`; tidak diubah |
| Risiko tersisa | `ApprovedAt` ditulis dengan tanggal UTC; persetujuan antara pukul 00.00–07.00 WIB dapat tertulis sehari lebih awal |
| Dependency backend | Tidak ada delta kontrak |
| Data uji | Tidak ada data yang ditulis |
| Status Git frontend | `M` empat berkas, baru enam berkas/folder di bagian 3.1 — belum di-commit |
| Langkah berikutnya | ACC-FIN-008 tinggal ⛔ `008-06` laporan pajak (`OQ-160-1`) |
