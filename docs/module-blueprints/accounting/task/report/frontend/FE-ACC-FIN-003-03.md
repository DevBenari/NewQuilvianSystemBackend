# Laporan Perubahan Frontend — `FE-ACC-FIN-003-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-003-03` |
| Judul | Layar Laba Rugi per Unit dan rincian unit |
| Slice | `FIN-11` — alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 8, kartu `FE-ACC-FIN-003-03` |
| Trace | `ACC-DEC-250`, `251`, `253`, `255` butir 13, 28; `FR-FIN-113`..`115`, `117`; desain `03-frontend-architecture.md` bagian 22.2, 22.7, 22.9, 22.10 |
| Contract version | `ACC-API-0.24` — `approved`; diuji runtime di `BE-ACC-FIN-003-04` |
| Wewenang UI | Skema 22.7; `DEV_DISCRETION`: keadaan alokasi sebagai baris info, rincian memakai susunan layar laporan (bukan `BaseDetailView`) |
| Dependency | `BE-ACC-FIN-003-04` ✅ (belum di-commit), `FE-ACC-FIN-003-01` ✅ (`83cf8df41`), `FE-ACC-FIN-008-02` ✅ |
| Klasifikasi | `MEDIUM` — dua layar baca, satu perluasan aditif komponen bersama |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` `RizkiV2` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `de165b419`; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `8cdd9689` + perubahan `BE-ACC-FIN-003-04` yang belum di-commit |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — `npm run lint` 0 galat; rute `200`; uji layar 14/14 `PASS` (putaran 2, L1–L8) + 4/4 `PASS` (L9–L10); peta dan hak penyetuju dipulihkan |

---

## 1. Keadaan yang ditemukan di awal

Backend laporan per unit sudah tersedia (`BE-ACC-FIN-003-04`). Belum ada butir menu, rute, thunk, maupun layar.
`FinancialStatementTable` hanya mendukung kolom pertama "Akun" dan tautan pada kode akun ke Buku Besar.

## 2. Proses bisnis dari sisi pengguna

1. Menu **Akuntansi → Laba Rugi per Unit** (sesudah Laba Rugi, sebelum Neraca) → pilih periode.
2. Ringkasan: baris info periode dan keadaan alokasi, catatan dari backend, tabel kelompok Pusat Laba / Unit Penunjang /
   Belum Diklasifikasi / Belum Teratribusi dengan lima kolom, subtotal, dan Total; kolom Alokasi bertanda "+" untuk
   unit penunjang dan kurung untuk pusat laba.
3. Catatan unit belum diklasifikasi dan pendapatan belum teratribusi bertombol **Buka Alokasi Biaya** bila pengguna
   punya `CostAllocation : Read`.
4. Klik unit (atau "Belum teratribusi") → **Rincian Laba Rugi Unit**: Pendapatan dan Beban dalam hierarki COA, kolom
   Sebelum/Sesudah Alokasi, baris akun alokasi berpenanda "Akun alokasi", baris Laba. **Kembali** membuka ringkasan
   pada periode yang sama.
5. **Unduh CSV** dari backend; **Cetak** tanpa menu, saringan, tombol, dan catatan bertaut.

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | + butir Laba Rugi per Unit sesudah Laba Rugi, ikon `RiBarChartGroupedLine` (CRLF dipertahankan) |
| `src/app/corporate/accounting/unit-income-statement/page.jsx`, `unit-income-statement-client.jsx`, `[slug]/page.jsx` | Baru — FE-U1 (dibungkus `Suspense` untuk `?periodCode=`) dan FE-U2 (pola rute bertoken FE-A5) |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | + thunk `getUnitIncomeStatement`, `getUnitIncomeStatementDetail` (pola `requestId`), 2 potongan state, 2 reducer bersih, selector; galat rincian menyimpan `statusCode` untuk membedakan `404` |
| `src/lib/constants/corporate/accounting/general-ledger/unit-income-statement-constants.jsx` | Baru — config, hak `CostAllocation : Read`, alasan kosong, salinan teks |
| `src/utils/corporate/accounting/general-ledger/unit-income-statement-utils.js` | Baru — perataan baris ringkasan dan rincian, deteksi catatan bertaut, id rute `periode|rowKey` |
| `src/lib/hooks/corporate/accounting/general-ledger/use-unit-income-statement.jsx` | Baru — periode (awal dari `?periodCode=`), unduh blob, cetak, buka baris lewat token rute, hak tautan |
| `src/lib/hooks/corporate/accounting/general-ledger/use-unit-income-statement-detail.jsx` | Baru — FE-U2 |
| `src/components/view/corporate/accounting/general-ledger/unit-income-statement-view.jsx`, `unit-income-statement-detail-view.jsx` | Baru |
| `src/style/corporate/accounting/unit-income-statement-view.module.css` | Baru — pola cetak layar laporan yang ada; hanya token desain |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | **EXTEND aditif**: prop `accountHeader` (bawaan "Akun"), `onOpenRow` + `openRowAria` (label baris `openable` jadi tombol), format kolom `signed`, `row.marker` |
| `src/utils/corporate/accounting/general-ledger/financial-statement-utils.js`, `financial-statement-constants.jsx` | + `formatStatementSignedAmount`, salinan `plusSpoken` |

**UI GATE: 8 elemen — REUSE 6, EXTEND 1 (aditif, bawaan tidak berubah), COMPOSE 1, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Hero + badan hukum | `Hero` + `AccountingHeroLegalEntity` | REUSE | Pola Rekap Akun Pajak |
| Pemilih periode + Unduh/Cetak/Muat Ulang | `DataFilter` + `FilterSelect` + `BaseButton` | REUSE | — |
| Info periode, keadaan alokasi, catatan, keterangan kaki | `InformationAlert` | REUSE | Catatan bertaut membungkus tombol di `alertBody` |
| Tabel ringkasan lima kolom berkelompok | `FinancialStatementTable` | EXTEND (aditif) | Lihat pilihan di bawah |
| Nama unit dapat diklik | `FinancialStatementTable` + `BaseButton` ghost | EXTEND (aditif) | Bagian dari perluasan yang sama |
| Tabel rincian dua kolom berhierarki + penanda akun alokasi | `FinancialStatementTable` | REUSE (+`row.marker` aditif) | Gaya penanda sama dengan "Subtotal" |
| Tombol Kembali/Cetak rincian | `BaseButton` dalam bilah `screenOnly` | COMPOSE | Hero rincian memuat badan hukum, tombol di bawahnya |
| Akses ditolak | `AccessDeniedGate` | REUSE | — |

Pilihan untuk tabel ringkasan:

1. **(Rekomendasi) EXTEND aditif `FinancialStatementTable`** — empat prop/format opsional, bawaan tidak berubah. Visual
   sama dengan Laba Rugi; risiko regresi rendah (dibuktikan L8: Laba Rugi tetap "Akun" dan 14 tautan Buku Besar).
2. COMPOSE `DataTable` sendiri di view baru — tanpa menyentuh komponen bersama, tetapi menyalin perenderan angka,
   indentasi, dan gaya baris total; visual dapat menyimpang di kemudian hari.
3. REUSE apa adanya — kolom pertama "Akun", hanya kode yang bertaut (baris "Belum teratribusi" tanpa kode tidak dapat
   dibuka), aria "Buka buku besar", tanpa tanda "+"; tidak memenuhi skema 22.7.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Belum pilih periode | "Pilih periode untuk menampilkan laba rugi per unit." — Unduh/Cetak mati |
| Memuat | "Menyusun laba rugi per unit...", "Menyusun rincian laba rugi unit..." |
| Kosong | "Tidak ada pendapatan maupun beban pada periode ini."; rincian "Unit ini tidak memiliki pendapatan maupun beban pada periode ini." |
| Gagal | Alert merah + Coba lagi; unduh gagal "Berkas gagal diunduh." |
| `404` rincian | "Unit tidak ditemukan pada badan hukum ini." |
| Token rincian tak dikenal | "Tautan rincian tidak dikenali atau sesinya sudah berakhir. Buka kembali dari layar Laba Rugi per Unit." |
| Tanpa hak | `GeneralLedger : Read` → `AccessDeniedGate`; tanpa `CostAllocation : Read` → catatan tanpa tautan |
| Basi | Ganti periode/badan hukum membuang hasil lama (`requestId`); rincian dicocokkan dengan badan hukum, periode, dan `rowKey` |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / General Ledger`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/general-ledger/unit-income-statement` | FE-U1 | `GeneralLedger : Read` |
| `GET` | `/v1/corporate/accounting/general-ledger/unit-income-statement/detail` | FE-U2 | `GeneralLedger : Read` |
| `GET` | `/v1/corporate/accounting/general-ledger/unit-income-statement/export` | Unduh CSV | `GeneralLedger : Read` |

#### `Corporate / Accounting / Accounting Period`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/periods` | Pemilih periode | `AccountingPeriod : Read` |

## 6. Verifikasi

Skrip: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-003-04-20261204/03-uji-layar.mjs` (Playwright, Edge
headless, server `next dev` milik Rizki).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npm run lint` | 0 galat (1278 peringatan lama; tidak ada dari berkas task ini); `npx eslint` berkas tersentuh tanpa keluaran | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/unit-income-statement`, `/unit-income-statement/abc123token`, `/income-statement` → `200` | `PASS` | `curl` |
| L1 menu dan keadaan awal | Urutan "Neraca Saldo, Laba Rugi, **Laba Rugi per Unit**, Neraca, Rasio Keuangan"; keadaan belum pilih periode; Unduh/Cetak mati | `PASS` | `L01-menu-dan-keadaan-awal.png` |
| L2 ringkasan 2031-01 | Kepala Unit + lima kolom; setiap baris unit, subtotal, dan Total sama dengan respons API (mis. CC-MMC-00002 Rp 450.000 / Rp 0 / Rp 450.000 / (Rp 717.391) / (Rp 267.391); CC-MMC-00001 Alokasi +Rp 1.100.000) | `PASS` | `L02-ringkasan-2031-01.png` |
| L3 catatan | "1 unit belum diklasifikasi." + "Keadaan alokasi biaya: Berlaku."; tombol Buka Alokasi Biaya membuka FE-A1 | `PASS` | `03-uji-layar-putaran2.json` |
| L4 rincian CC-MMC-00003 | URL bertoken (tanpa Guid); aria "Buka rincian laba rugi CC-MMC-00003 Pusat Biaya Instalasi Rawat Inap Januari 2031"; kolom Akun/Sebelum/Sesudah; 4-0000 › 4-1000 › 4-1002 Rp 500.000; 5-2005 "Akun alokasi" Rp 0 / Rp 382.609; Laba Rp 500.000 / Rp 117.391 = respons; Kembali → `?periodCode=2031-01` dimuat ulang | `PASS` | `L04-rincian-CC-MMC-00003.png` |
| L5 unduh dan cetak | `laba-rugi-per-unit-2031-01.csv` isinya sama dengan export API (18 baris, selain waktu unduh); cetak ringkasan tanpa menu, saringan, tombol, dan catatan bertaut, keadaan dan tabel tetap; cetak rincian tanpa Kembali/Cetak | `PASS` | `L05c-cetak-ringkasan.png`, `L05b-cetak-rincian.png`, `L05-laba-rugi-per-unit-2031-01.csv` |
| L6 Februari 2031 | Keadaan Belum dijalankan; catatan "Alokasi biaya periode ini belum disahkan — kolom Alokasi belum terisi." ikut tercetak; hanya CC-MMC-00001 tampil | `PASS` | `L06-februari-cetak.png` |
| L7 Belum teratribusi (peta 4-1000 dilepas sementara) | Catatan "Pendapatan Rp 370.000 belum teratribusi …" bertaut; baris Belum teratribusi Rp 370.000 dapat diklik → rincian Laba Rp 370.000 / Rp 370.000; peta dipulihkan | `PASS` (putaran 2) | `L07a-belum-teratribusi.png`, `L07b-rincian-belum-teratribusi.png` |
| L8 regresi Laba Rugi | Kepala kolom pertama tetap "Akun"; 14 tautan kode akun ke Buku Besar | `PASS` | `L08-regresi-laba-rugi.png` |
| L9 tanpa `CostAllocation : Read` | Penyetuju aset diberi sementara `GeneralLedger : Read` + `AccountingPeriod : Read`, tanpa hak Alokasi: catatan tampil, tombol Buka Alokasi Biaya tidak ada | `PASS` | `L09-tanpa-hak-alokasi.png`, `03-uji-layar-L9-L10.json` |
| L10 LOKET | `403` dan "Ups! Akses Ditolak" | `PASS` | `L10-loket-akses-ditolak.png` |
| Pemulihan | Peta 4-1000 = CC-MMC-00002; policy penyetuju 9 izin sama dengan cadangan (tiap putaran) | `PASS` | `03-uji-layar*.json` |
| `npm run build` | Dijalankan Rizki | `NOT RUN` | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja | — | — |

**Riwayat putaran:** putaran 1 (11/12) gagal di L7 karena pemilih skrip `hasText` tidak peka huruf besar sehingga
mengenai judul kelompok "Belum Teratribusi"; tangkapan menunjukkan layar benar. Putaran 2 (14/15) gagal di L9 karena
akun penyetuju tidak punya `AccountingPeriod : Read` sehingga daftar periode `403` dan layar menolak akses — perilaku
yang sama dengan Laba Rugi dan Rekap Akun Pajak (desain: pemilih periode "sama dengan FE-L3"); L9–L10 diulang dengan
hak periode sementara, 4/4 `PASS`.

**UI consistency:** hanya token desain (`var(--space-*)`); tanpa `!important`, tanpa `:global` selain pola cetak yang
ada; tanpa gaya inline baru selain `--statement-depth` yang sudah dipakai komponen; tanpa komentar kode.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 menu sesudah Laba Rugi; tanpa `GeneralLedger : Read` ditolak | `PASS` | L1, L10 |
| AC-2 ringkasan = respons, Alokasi bertanda, tanpa hitungan di peramban | `PASS` | L2 |
| AC-3 catatan; tautan hanya bagi `CostAllocation : Read` | `PASS` | L3, L7, L9 |
| AC-4 klik unit → FE-U2 Sebelum/Sesudah berhierarki, akun alokasi ditandai | `PASS` | L4, L7 |
| AC-5 unduh CSV dari backend; cetak tanpa filter, tombol, catatan bertaut | `PASS` | L5 |
| AC-6 lint 0 galat; rute `200` | `PASS` | Bagian 6 |

**Definition of Done:** terpenuhi. Belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

**Temuan:** seperti layar laporan lain, Laba Rugi per Unit membutuhkan `AccountingPeriod : Read` di samping
`GeneralLedger : Read`; tanpa itu seluruh layar tampil Akses Ditolak walaupun endpoint laporan menjawab `200`. Admin
perlu mencentang keduanya untuk pembaca laporan (direksi, kepala unit).

**Data:** tidak ada data permanen baru di task ini; peta 4-1000 dilepas sementara dan hak penyetuju diubah sementara,
keduanya dipulihkan.

**Task berikutnya:** ACC-FIN-003 selesai di BE dan FE; commit/push menunggu perintah Rizki.
