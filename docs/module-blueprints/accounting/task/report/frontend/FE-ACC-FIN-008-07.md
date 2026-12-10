# Laporan Perubahan Frontend — `FE-ACC-FIN-008-07`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-008-07` |
| Judul | Layar Transaksi dan Rekonsiliasi Pajak (Cakupan B) |
| Slice | `FIN-12` — transaksi dan rekonsiliasi pajak (ACC-FIN-008 Cakupan B) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 12, kartu `FE-ACC-FIN-008-07` |
| Trace | `FR-FIN-128`, `129`; tampilan `FR-FIN-121`, `123`..`127`; `ACC-DEC-218`, `221`, `258`, `269`..`272`; desain `03-frontend-architecture.md` bagian 23 (skema `FE-P2`) |
| Contract version | `ACC-API-0.25` (lima endpoint `tax-reconciliation`) dan `ACC-PERMISSION-0.16` — `approved` (`GATE-DESAIN-1207`); diuji runtime di `BE-ACC-FIN-008-07` |
| Wewenang UI | Skema bagian 23.4. Gerbang komponen tabel pembanding dan tabel transaksi diputuskan saat build (bagian 23.7) → pilihan A dan B di bawah. Risiko kartu "kolom bawaan vs tersembunyi" `DEV_DISCRETION` → pilihan B |
| Dependency | `BE-ACC-FIN-008-07` ✅ (commit lokal `1836002d` + `89412ac4` di `rizkiG`, belum di-push); `FE-ACC-FIN-008-06` ✅ (butir menu Rekap Akun Pajak sebagai jangkar) |
| Klasifikasi | `MEDIUM` — satu layar laporan baru mengikuti pola Rekap Akun Pajak dan Laba Rugi per Unit, tiga thunk baru di slice yang ada, satu butir menu |
| Task mode | `FRONTEND` (perintah Rizki "lanjutkan FE-ACC-FIN-008-07"); laporan ini di backend lewat wewenang sempit laporan task |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` (`src/**`); skrip uji `test-with-agy/accounting/fe-008-07-20261210/` (tidak dilacak) |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `aca96094f` (`RizkiV2`, 0/0 dengan `origin`); perubahan task ini di-commit `7b4c4acb9` atas perintah Rizki |
| Commit backend yang dijadikan rujukan | `89412ac4` (`rizkiG`); DLL backend yang berjalan dibangun Rizki 10 Desember 2026 11.19 |
| Tanggal | 10 Desember 2026 |
| Status | ✅ **Selesai (development)** — `npx eslint` 9 berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh 0 galat (1278 peringatan lama); rute `/corporate/accounting/tax-reconciliation` `200`; uji layar putaran 2: 18 `PASS` + L17 `FAIL` (asersi sampingan skrip) dinilai ulang dari bukti → `PASS`; uji menu 4/4 `PASS`. `npm run build` dijalankan Rizki 10 Desember 2026 (berhasil menurut Rizki). UAT milik tim UAT |

---

## 1. Keadaan yang ditemukan di awal

- **Backend** `BE-ACC-FIN-008-07` sudah menyediakan lima endpoint di bawah `/v1/corporate/accounting/general-ledger`:
  - `GET /tax-reconciliation` — ringkasan: sumber, setoran, sebelas baris, catatan;
  - `GET /tax-reconciliation/transactions` — berhalaman, bersaring;
  - `GET /tax-reconciliation/journal-lines` — per jenis pajak;
  - dua `/export` CSV.

  Semuanya dijaga `GeneralLedger : ReadTaxTransaction`.
- **Frontend** belum punya layar, rute, thunk, maupun butir menu untuk Cakupan B. Layar terdekat:
  - Rekap Akun Pajak (`FE-ACC-FIN-008-06`): pola layar laporan, pemilih periode, unduh blob, cetak `printRoot`;
  - Laba Rugi per Unit: `?periodCode=`, catatan bertaut, token rute;
  - Alokasi Biaya (`FE-A1`): pesan khusus bila daftar periode ditolak `403`.
- **Sumber transaksi.** Belum ada modul sumber yang terdaftar. Finance, Payroll, dan Billing menjawab "Belum menyediakan
  antarmuka", dan setoran Finance juga.

Data awal DB dev (PT Metropolitan Medical Centre, Agustus 2026):
- tidak ada akun bertanda jenis pajak;
- akun `2-2001` dan `1-6001` nonaktif tanpa tanda;
- jurnal uji `JU/2026/08/00001`–`00002` dan `JB/2026/08/00001`–`00002` dari `BE-ACC-FIN-008-07` berstatus disahkan.

## 2. Proses bisnis dari sisi pengguna

Contoh: staf pajak PT Metropolitan Medical Centre memeriksa masa Agustus 2026.

1. **Menu** Akuntansi → **Transaksi & Rekonsiliasi Pajak**, tepat di bawah Rekap Akun Pajak dan di atas Alokasi Biaya.
   Butir ini hanya tampil bagi pemegang `GeneralLedger : ReadTaxTransaction`. Layar terbuka dengan keadaan "Pilih bulan
   untuk merekonsiliasi transaksi pajak."; belum ada permintaan ke backend.
2. **Pilih bulan** "Agustus 2026 (2026-08)". Layar menampilkan:
   - baris periode "Agustus 2026 · 1 Agu 2026 – 31 Agu 2026";
   - tabel **Ketersediaan Sumber**: Transaksi pajak Finance/Payroll/Billing dan Setoran pajak Finance, masing-masing dengan
     lencana keadaan, jumlah baris dibaca, dan jumlah baris tidak dihitung;
   - catatan dari backend, satu per kotak peringatan. Catatan "Belum ada akun bertanda Jenis Pajak. Tandai akun pajak di
     Bagan Akun." bertombol **Buka Bagan Akun**.
3. **Pembanding Sumber dan Buku Besar** — sebelas baris jenis pajak × sisi:
   - kolom: jenis · sisi (dengan nama akun pembanding di bawahnya), sumber diharapkan, nilai sumber, buku besar, selisih, dan
     status (lencana + catatan);
   - contoh berdata: PPh 21 · Kredit akun utang → buku besar Rp 1.550.000, selisih (Rp 1.550.000), "Sumber Belum Lengkap —
     Payroll, Finance tidak tersedia";
   - tiga baris tidak direkonsiliasi (PPh 25/29, Pajak Lainnya, PPh 22) tampil "—", bukan nol;
   - kolom **Telusur**: "Lihat transaksi", "Tanpa jurnal (n)", dan "Jurnal tanpa sumber (n)".
4. **Setoran Masa Ini** — tabel setoran, atau "Status setor tidak tersedia." beserta alasan dari backend.
5. **Transaksi Pajak** — 25 baris per halaman, disaring jenis pajak, modul, dan "Hanya tanpa jurnal". Tombol **Atur Ulang**
   mengosongkan saringan. Selama belum ada sumber: "Belum ada modul sumber yang menyediakan transaksi pajak."
6. **Jurnal Tanpa Sumber — PPh 21** — diisi dari hitungan "Jurnal tanpa sumber (2)" atau pemilih jenis. Contoh berdata:
   `JU/2026/08/00001` (Rp 1.250.000, Manual · UJI-008-07-A) dan `JB/2026/08/00002` (Rp 300.000, Koreksi). Nomor jurnal
   membuka Rincian Jurnal lewat token rute.
7. **Unduh Ringkasan / Unduh Transaksi** — berkas `rekonsiliasi-pajak-2026-08.csv` dan `transaksi-pajak-2026-08.csv` dari
   backend. Unduhan transaksi memakai saringan yang aktif.
8. **Cetak** — saringan, tombol, tautan, dan paginasi tidak tercetak. Nomor jurnal dan hitungan telusur tercetak sebagai teks
   ("Tanpa jurnal: 0", "Jurnal tanpa sumber: 2"), dan sidebar disembunyikan.
9. **Tanpa hak** `ReadTaxTransaction`, termasuk pemegang `GeneralLedger : Read` saja: butir menu tidak tampil, dan bila
   rutenya dibuka langsung muncul "Ups! Akses Ditolak".

   Pemegang `ReadTaxTransaction` tanpa `AccountingPeriod : Read` tetap dapat membuka layar:
   - pemilih bulan menampilkan "Memilih bulan membutuhkan hak Baca Periode Akuntansi. Hubungi admin untuk menambahkannya di
     Akses Role.";
   - tautan `?periodCode=2026-08` tetap memuat bulan itu.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kartu roadmap, `03-frontend-architecture.md` bagian 23, laporan `BE-ACC-FIN-008-07`, DTO dan enum backend
  (`TaxReconciliationSide`, `TaxSourceAvailability`), `AccGeneralLedgerService.TaxReconciliation.cs` (bunyi catatan dan
  pesan sumber).
- Pola frontend:
  - `tax-account-summary-view.jsx` + `use-tax-account-summary.jsx`;
  - `unit-income-statement-view.jsx` + hook-nya;
  - `use-cost-allocation.jsx` (pesan hak periode);
  - `general-ledger-view.jsx` (tombol nomor jurnal);
  - `journal-approval-rule-view.jsx` (`BaseDetailSection` di layar daftar);
  - `accounting-general-ledger-slice.jsx`;
  - `financial-statement-table.jsx` dan `financial-statement-utils.js`;
  - `menu-items.jsx`.
- `base-features/*`: `Hero`, `DataFilter`, `FilterSelect`, `DataTable`, `BaseDetailSection`, `StatusBadge`,
  `InformationAlert`, `BaseButton`, `AccessDeniedGate`; `pagination/pagination` (`RegionPagination`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/accounting/tax-reconciliation/page.jsx` | Baru — metadata judul "Transaksi & Rekonsiliasi Pajak", dibungkus `Suspense` untuk `?periodCode=` |
| `src/app/corporate/accounting/tax-reconciliation/tax-reconciliation-client.jsx` | Baru — pembungkus client |
| `src/components/view/corporate/accounting/general-ledger/tax-reconciliation-view.jsx` | Baru — susunan layar sesuai skema 23.4 |
| `src/components/view/corporate/accounting/general-ledger/tax-reconciliation-table-columns.jsx` | Baru — kolom lima tabel: sumber, pembanding (tombol telusur + teks cetak), setoran, transaksi (13 kolom bertumpuk), jurnal tanpa sumber; nilai uang memakai `formatStatementAmount` + label baca; nomor jurnal = tombol ghost di layar, teks saat cetak |
| `src/lib/constants/corporate/accounting/general-ledger/tax-reconciliation-constants.jsx` | Baru — `TAX_RECONCILIATION_CONFIG`, enum dan peta tone lencana, opsi saringan, alasan keadaan kosong, `TAX_RECONCILIATION_COPY` |
| `src/lib/hooks/corporate/accounting/general-ledger/use-tax-reconciliation.jsx` | Baru — bulan dari `?periodCode=`, tiga fetch yang dapat dibatalkan, saringan dan halaman transaksi, jenis daftar jurnal, telusur (isi saringan + gulir ke bagian), dua unduhan blob, cetak, tautan Bagan Akun, Kotak Masuk Kejadian, dan jurnal bertoken, pesan hak periode, galat penolakan untuk `AccessDeniedGate` |
| `src/utils/corporate/accounting/general-ledger/tax-reconciliation-utils.js` | Baru — perataan sumber + setoran, catatan bertaut, sebelas baris, setoran, transaksi, baris jurnal, label sisi, tarif persen |
| `src/style/corporate/accounting/tax-reconciliation-view.module.css` | Baru — tata letak sel bertumpuk, bilah saringan, teks layar/cetak, blok `@media print`; hanya token desain, tanpa warna literal dan tanpa `!important` |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | +167 baris — thunk `getTaxReconciliation`, `getTaxReconciliationTransactions`, `getTaxReconciliationJournalLines` (`requestId`, `signal`), galat `{message, statusCode}`, reducer `clearTaxReconciliation`/`clearTaxTransactions`/`clearTaxJournalLines`, selektor |
| `src/utils/menu-sidebar/menu-items.jsx` | +7 baris — butir "Transaksi & Rekonsiliasi Pajak" (`corporateAccountingTaxReconciliation`, ikon `RiArrowLeftRightLine`) sesudah Rekap Akun Pajak, sebelum Alokasi Biaya, dengan `requiredPermission: { resource: "GeneralLedger", action: "ReadTaxTransaction" }` |

Sepuluh berkas: 8 baru (2.105 baris), 2 diubah (+174 baris); `npx eslint` mencakup 9 berkas JS/JSX (CSS module tidak
dilint). Tidak ada baris komentar. `globals.css` dan komponen base
tidak disentuh. Akhir baris dipertahankan: `menu-items.jsx` tetap CRLF penuh (6.317 CR = 6.317 LF, tanpa LF telanjang),
slice tetap LF (0 CR).

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi tetap rute → client → view → hook → slice → `InstanceAxios`. Unduhan blob memakai `InstanceAxios` di hook,
sama seperti Rekap Akun Pajak. Tidak ada arsitektur state atau HTTP baru. Tidak ada hitungan nilai, status, atau status setor
di peramban: semua angka dan status dibaca dari respons.

**UI GATE: 13 elemen — REUSE 6, EXTEND 0, COMPOSE 7, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| E0 Butir menu bersyarat hak | `menu-items.jsx` + `requiredPermission` (penyaring sidebar `FE-BD-006`) | REUSE | Desain 23.5: pemegang `GeneralLedger : Read` saja tidak melihat menu ini |
| E1 Hero + badan hukum | `Hero` + `AccountingHeroLegalEntity` | REUSE | Sama dengan Rekap Akun Pajak |
| E2 Bilah judul, empat tombol, pemilih bulan | `DataFilter` + `FilterSelect searchable` + `BaseButton` | REUSE | Sama dengan Rekap Akun Pajak; label memuat unduhan memakai `GENERAL_LEDGER_COPY.downloadLoading` |
| E3 Pesan hak periode, galat + Coba lagi, baris periode, keterangan kaki | `InformationAlert` | REUSE | Bunyi dari konstanta |
| E4 Catatan `notices` bertaut Bagan Akun | `InformationAlert` warning + `BaseButton` | COMPOSE | Pilihan D |
| E5 Ketersediaan Sumber | `BaseDetailSection` + `DataTable` + `StatusBadge` | COMPOSE | Pilihan C |
| E6 Tabel pembanding sebelas baris + telusur | `DataTable` + `StatusBadge` + `BaseButton ghost` | COMPOSE | Pilihan A |
| E7 Setoran Masa Ini | `BaseDetailSection` + `DataTable` (`emptyTitle`/`emptyDescription`) | COMPOSE | Pilihan C |
| E8 Daftar transaksi bersaring berhalaman | `BaseDetailSection` + 3 `FilterSelect` + `BaseButton` + `DataTable` + `RegionPagination` | COMPOSE | Pilihan B |
| E9 Daftar jurnal tanpa sumber per jenis | `BaseDetailSection` + `FilterSelect` + `DataTable` | COMPOSE | Pilihan B (bentuk sama dengan E8, tanpa halaman) |
| E10 Nomor jurnal bertaut | `BaseButton ghost` + teks cetak | COMPOSE | Pilihan E |
| E11 Lencana keadaan sumber, status, setor, tautan, baris | `StatusBadge` + peta tone di konstanta | REUSE | Teks keadaan selalu ada (bukan warna saja) |
| E12 Akses ditolak | `AccessDeniedGate` | REUSE | Galat penolakan pertama di antara badan hukum, ringkasan, transaksi, jurnal |

Pilihan A — tabel pembanding (gerbang bagian 23.7):

1. **(Rekomendasi, dipakai) `DataTable` langsung** dengan kolom sendiri, yaitu `StatusBadge` + catatan dan tiga tombol
   telusur per baris. Nilai uang memakai `formatStatementAmount` dan label baca yang sama dengan `FinancialStatementTable`,
   sehingga tampilan angka seragam dengan laporan lain. Nol perubahan komponen bersama.
2. `FinancialStatementTable`. Visual identik dengan Rekap Akun Pajak, tetapi komponen itu hanya mengenal kolom akun + kolom
   angka (`rows`, `amountColumns`). Lencana status dan tombol telusur menuntut `EXTEND` komponen bersama yang dipakai tujuh
   layar laporan, sehingga risiko regresinya lebih besar.

Pilihan B — tabel transaksi dan daftar jurnal (gerbang bagian 23.7; risiko kartu "kolom bawaan vs tersembunyi"):

1. **(Rekomendasi, dipakai) `DataTable` 13 kolom dengan sel bertumpuk.** Contohnya Tanggal · Masa, Dokumen + jenis +
   keterangan, Jenis · Arah · Sisi, dan Status Setor + tanggal + NTPN + catatan. Semua isian respons tetap tampil tanpa
   kolom tersembunyi; tabel menggulir mendatar di layar. Daftar jurnal memakai bentuk yang sama, tanpa halaman.
2. `DataTable` datar per isian respons (sekitar 21 kolom). Tiap isian berkolom sendiri, tetapi tabel dua kali lebih lebar dan
   kolom keadaan (tidak dihitung, koreksi, tautan) terpisah dari nilainya.
3. Kolom bawaan + kolom tersembunyi yang dapat dibuka. `DataTable` tidak punya pengatur kolom, sehingga butuh `EXTEND` atau
   `NEW` dan menunggu keputusan Rizki.

Pilihan C — wadah ketersediaan sumber dan setoran:

1. **(Rekomendasi, dipakai) Tabel kecil di `BaseDetailSection`**, seperti layar Aturan Persetujuan. Keadaan, jumlah baris
   dibaca, jumlah baris tidak dihitung, dan "Penyamaran diperbaiki Accounting" terbaca per kolom dan tercetak utuh.
2. Deret lencana di bilah pemilih seperti skema 23.4. Lebih ringkas, tetapi jumlah baris dan tidak dihitung sulit dibaca, dan
   tidak ada tempat untuk alasan setoran yang tidak tersedia.

Pilihan D — catatan bertaut:

1. **(Rekomendasi, dipakai) Satu `InformationAlert` warning per catatan.** Catatan "belum ada akun bertanda" diberi
   `BaseButton` Buka Bagan Akun yang disembunyikan saat cetak. Ini pola yang sama dengan galat + Coba lagi di layar ini.
2. Satu kotak gabungan berisi daftar catatan. Hemat ruang, tetapi tombol bertaut tercampur di daftar.

Pilihan E — nomor jurnal:

1. **(Rekomendasi, dipakai) `BaseButton ghost` dengan `aria-label` "Buka rincian jurnal …"**, seperti Buku Besar. Token rute
   didaftarkan saat diklik; saat cetak tampil sebagai teks.
2. Tautan `<a href>` bertoken. Dapat dibuka di tab baru, tetapi token harus didaftarkan untuk setiap baris sebelum diklik.

### 3.4 Delta terhadap skema dan rancangan

| Hal | Skema / rancangan | Dikerjakan | Alasan |
| --- | --- | --- | --- |
| Ketersediaan sumber | Deret lencana di bilah pemilih | Bagian tabel sendiri | Pilihan C |
| Alasan sumber | — | Tidak ada kolom pesan di tabel sumber | Backend sudah memasukkan pesan tiap sumber ke `notices`, sehingga kolom pesan hanya menggandakan |
| "Hanya tanpa jurnal" | Kotak centang | `FilterSelect` "Semua transaksi" / "Hanya tanpa jurnal" | Seragam dengan dua saringan lain di bilah yang sama dan ikut Atur Ulang |
| Daftar jurnal tanpa sumber | Kolom "Kredit" | Kolom Sisi + Nilai | Jenis PPh 23 memakai sisi debit; sisi dibaca dari respons |
| Berkas | Bagian 23.7 | + `tax-reconciliation-table-columns.jsx` | Lima definisi kolom dipisah dari view agar view tetap terbaca |
| Pesan hak periode | Pola `FE-A1` | Sama dengan `use-cost-allocation.jsx` | — |
| Butir menu | 23.5: pemegang `GeneralLedger : Read` saja tidak melihat menu; "menu mengikuti aturan menu yang ada" | `requiredPermission` `GeneralLedger`/`ReadTaxTransaction` | Butir Akuntansi pertama yang memakai penyaring `FE-BD-006`; butir Akuntansi lain tidak bersyarat hak dan tidak diubah |

Tidak ada delta kontrak: semua isian yang dibaca ada di respons `BE-ACC-FIN-008-07`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Badan hukum belum dipilih | Tabel pembanding kosong "Badan hukum belum dipilih." |
| Belum memilih bulan | "Pilih bulan untuk merekonsiliasi transaksi pajak."; tanpa permintaan; bagian lain tidak tampil |
| Badan hukum tanpa periode | "Badan hukum ini belum memiliki periode akuntansi." |
| Tanpa `AccountingPeriod : Read` | Peringatan hak periode; `?periodCode=` tetap memuat |
| Memuat | Tombol mati; tabel "Menyusun rekonsiliasi pajak...", "Mengambil transaksi pajak...", "Mengambil baris jurnal..." |
| Galat ringkasan / transaksi / jurnal | `InformationAlert` danger berpesan backend + Coba lagi, per bagian |
| Galat unduhan | `InformationAlert` danger berpesan backend |
| Sumber tidak tersedia | Lencana keadaan + catatan; nilai sumber tidak pernah dihitung sebagai nol oleh layar |
| Baris tidak direkonsiliasi | "—" pada nilai dan selisih; hanya tombol "Lihat transaksi" |
| Setoran tidak tersedia / kosong | "Status setor tidak tersedia." + alasan / "Belum ada setoran tercatat untuk masa ini." |
| Transaksi kosong | Tanpa sumber: "Belum ada modul sumber yang menyediakan transaksi pajak."; bersaring: "Tidak ada transaksi pajak yang cocok dengan saringan."; tanpa saringan: "Tidak ada transaksi pajak pada bulan ini dari modul yang tersedia." |
| Jurnal tanpa sumber | Belum pilih jenis: "Pilih jenis pajak untuk melihat baris jurnal tanpa sumber."; kosong: "Semua baris jurnal akun pajak jenis ini dirujuk transaksi sumber." |
| Respons basi | Ganti bulan membuang ketiga data; respons terlambat dibuang (`requestId`) dan permintaan lama dibatalkan (`signal`) |
| Tanpa `ReadTaxTransaction` | `AccessDeniedGate` "Ups! Akses Ditolak" |
| Cetak | Hanya hero, baris periode, tabel, catatan, dan keterangan kaki |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / General Ledger`

| Method | Alamat | Dipakai untuk |
| --- | --- | --- |
| GET | `/v1/corporate/accounting/general-ledger/tax-reconciliation` | Ringkasan: sumber, setoran sumber, sebelas baris, setoran, catatan (`legalEntityId`, `periodCode`) |
| GET | `/v1/corporate/accounting/general-ledger/tax-reconciliation/transactions` | Daftar transaksi (`taxType`, `sourceModule`, `onlyUnlinked`, `pageNumber`, `pageSize` 25) |
| GET | `/v1/corporate/accounting/general-ledger/tax-reconciliation/journal-lines` | Baris jurnal tanpa sumber (`taxType` wajib) |
| GET | `/v1/corporate/accounting/general-ledger/tax-reconciliation/export` | Unduh Ringkasan (blob) |
| GET | `/v1/corporate/accounting/general-ledger/tax-reconciliation/transactions/export` | Unduh Transaksi (blob, saringan aktif) |

#### `Corporate / Accounting / Accounting Period`

| Method | Alamat | Dipakai untuk |
| --- | --- | --- |
| GET | `/v1/corporate/accounting/periods` | Pemilih bulan (thunk yang sudah ada) |

## 6. Verifikasi

| Pemeriksaan | Hasil | Angka | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 9 berkas tersentuh | `PASS` | 0 galat, 0 peringatan | keluaran perintah |
| `npx eslint menu-items.jsx` sesudah `requiredPermission` | `PASS` | 0 galat, 0 peringatan | keluaran perintah |
| `npm run lint` penuh | `PASS` | 0 galat, 1278 peringatan lama di luar task | keluaran perintah |
| Sintaks `node --check` konstanta, util, slice | `PASS` | — | keluaran perintah |
| Komentar baru | `PASS` | 0 baris `//`, `/*`, `*` | grep berkas baru + `git diff -U0` |
| Grep anti-regresi (warna literal, tipografi, `<button>`/`btn`, `<table>`, `fw-`/`fs-`, `!important`, `style={{`) | `PASS` | 0 temuan | grep 8 berkas baru |
| Rute `/corporate/accounting/tax-reconciliation` | `PASS` | `200` | `curl` server Rizki; L01, L07 |
| Uji layar Playwright | `PASS` sesudah nilai ulang | 18 `PASS` + L17 `FAIL` skrip → `PASS` | `01-uji-layar.json`, `01b-nilai-ulang-l17.json`, 12 PNG, 2 CSV |
| Uji menu bersyarat hak | `PASS` | 4/4 | `02-uji-menu.json`, 3 PNG |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik | — | — |
| `npm run build` | `PASS` (dijalankan Rizki) | — | pernyataan Rizki, 10 Desember 2026 |

Uji layar dijalankan terhadap server Rizki (FE `localhost:3000`, BE `localhost:7184`) pada 10 Desember 2026 14.32–14.34
WIB (putaran 2), dengan akun SuperAdmin, LOKET, dan Uji Penyetuju Aset (Logistik × Staff Logistik). Bukti ada di
`QuilvianSystemFrontendDev/test-with-agy/accounting/fe-008-07-20261210/` (tidak dilacak). Kecocokan layar–respons dihitung
dengan membaca angka tampil (`span[aria-hidden]`) dan membandingkannya dengan respons API pada saat yang sama.

| # | Skenario | Hasil |
| --- | --- | --- |
| L01 | Menu "Rekap Akun Pajak" → "Transaksi & Rekonsiliasi Pajak" → "Alokasi Biaya" berurutan; klik membuka rute; judul tab | `PASS` |
| L02 | Sebelum memilih bulan: "Pilih bulan…", 0 permintaan rekonsiliasi, tanpa bagian sumber/transaksi | `PASS` |
| L03 | Pilih Agustus 2026 → `200`; empat baris sumber = respons (keadaan, baris dibaca, tidak dihitung); keempat catatan tampil; tiga baris tak direkonsiliasi "—" | `PASS` |
| L04 | Sebelas baris = respons (label, sumber diharapkan, nilai sumber, buku besar, selisih, status + catatan); tanpa akun bertanda delapan baris "Sumber belum lengkap" | `PASS` |
| L05 | Catatan "Belum ada akun bertanda…" + satu tombol Buka Bagan Akun; "Status setor tidak tersedia." + alasan backend; "Belum ada modul sumber…"; "Pilih jenis pajak…"; keterangan kaki | `PASS` |
| L06 | Buka Bagan Akun → `/corporate/accounting/chart-of-accounts` | `PASS` |
| L07 | `?periodCode=2026-08` langsung memuat; pemilih "Agustus 2026 (2026-08)" | `PASS` |
| L08 | Sesudah `2-2001` = PPh 21 dan `1-6001` = PPh 23: sebelas baris = respons; PPh 21 kredit Rp 1.550.000 dan PPh 23 debit Rp 550.000 sama dengan Kredit/Debit Rekap Akun Pajak; selisih "(Rp 1.550.000)"; catatan akun bertanda hilang | `PASS` |
| L09 | "Jurnal tanpa sumber (2)" PPh 21 → `journal-lines?taxType=1` `200`; judul "Jurnal Tanpa Sumber — PPh 21"; 2 baris = respons (`JU/2026/08/00001`, `JB/2026/08/00002`) | `PASS` |
| L10 | "Tanpa jurnal (0)" PPh 23 debit → `transactions?taxType=3&onlyUnlinked=true&pageNumber=1&pageSize=25`; saringan tampil "PPh 23" dan "Hanya tanpa jurnal" | `PASS` |
| L11 | + modul Payroll → `sourceModule=Payroll&taxType=3&onlyUnlinked=true&pageNumber=1`; Atur Ulang → tanpa saringan, halaman 1 | `PASS` |
| L12 | Unduh dari layar: `rekonsiliasi-pajak-2026-08.csv` (BOM, baris `"PPh 21";"Kredit akun utang PPh 21"` bernilai `1550000,00`) dan `transaksi-pajak-2026-08.csv` (BOM) | `PASS` |
| L13 | Media cetak: tombol unduh, saringan, tombol telusur, tombol nomor jurnal, dan sidebar tersembunyi; nomor jurnal, "Jurnal tanpa sumber: 2", baris periode, pembanding, keterangan kaki terlihat | `PASS` |
| L14 | Nomor `JU/2026/08/00001` → `/corporate/accounting/journals/ju-2026-08-00001-496ae13b9813` (tanpa GUID), Rincian Jurnal nomor itu | `PASS` |
| L15 | Regresi `F155`: Rekap Akun Pajak Agustus 2026 `200` dengan "Subtotal PPh 21 — Liabilitas"; Alokasi Biaya dan Laba Rugi per Unit terbuka | `PASS` |
| L16 | LOKET membuka rute langsung → "Ups! Akses Ditolak"; ringkasan dan transaksi `403` | `PASS` |
| L17 | Pemegang `GeneralLedger : Read` saja → ringkasan `403`, "Ups! Akses Ditolak" | `FAIL` skrip → `PASS` (lihat di bawah) |
| L18 | + `ReadTaxTransaction` → layar terbuka; tanpa `AccountingPeriod : Read` peringatan hak periode tampil; `?periodCode=` memuat sebelas baris = respons | `PASS` |
| L19 | Sesudah pembersihan: nol akun bertanda, `2-2001`/`1-6001` nonaktif tanpa tanda seperti awal, policy akun uji pulih persis 9 izin | `PASS` |

L01–L19 dijalankan sebelum `requiredPermission` ditambahkan ke butir menu. Sesudah baris itu ditambahkan, `02-uji-menu.mjs`
(14.43–14.44 WIB) memeriksa sidebar lewat kotak "Cari menu", sehingga tidak bergantung pada daftar virtual:

| # | Skenario | Hasil |
| --- | --- | --- |
| M01 | SuperAdmin: cari "Pajak" → Rekap Akun Pajak dan Transaksi & Rekonsiliasi Pajak, berurutan | `PASS` |
| M02 | Pemegang `GeneralLedger : Read` saja: cari "Pajak" → hanya Rekap Akun Pajak ("1 menu ditemukan"); cari "Transaksi & Rekonsiliasi" → kosong | `PASS` |
| M03 | + `ReadTaxTransaction` → butir tampil | `PASS` |
| M04 | Policy akun uji dipulihkan persis 9 izin | `PASS` |

**L17 — analisis `FAIL`.** Inti AC-1 terpenuhi: ringkasan rekonsiliasi `403` dan layar menampilkan "Ups! Akses Ditolak".
Yang gagal adalah asersi sampingan skrip "Rekap Akun Pajak tetap terbuka". Akun uji tidak memegang `AccountingPeriod :
Read` (`periodRead: false` di prasyarat; L18 menampilkan pesan hak periode). Hook Rekap Akun Pajak yang sudah ada meneruskan
`403` daftar periode ke gerbang akses (`use-tax-account-summary.jsx` baris 285), sehingga layar itu ditolak seluruhnya untuk
akun ini. Berkas itu tidak diubah task ini (`git status`), dan regresi Rekap dibuktikan L15. Penilaian ulang
`01b-nilai-ulang-l17.mjs` membaca bukti tercatat dan baris hook: kelima kondisinya terpenuhi. Tidak ada perubahan kode
karena kekeliruan ada di harapan skrip.

**Putaran 1** (14.29–14.31 WIB, disimpan sebagai `01a-*`): 9 `PASS`, 5 `FAIL`, lalu berhenti di L14. Semua `FAIL` berasal dari
skrip, dan skrip diperbaiki sebelum putaran 2:
- L03, L04, L08 — pembanding peka huruf terhadap label `StatusBadge` yang dikapitalkan CSS bersama.
- L12 — membandingkan `sideName`, padahal CSV memakai `ledgerSideLabel`.
- L13, L14 — memakai `first()` pada salinan teks yang memang tersembunyi.

Pembersihan putaran 1 tetap berjalan, dan policy belum sempat diubah.

**Galat konsol** putaran 2: 39 baris.
- 29 penolakan Content Security Policy untuk foto profil dari `api-dev` (perilaku aplikasi di luar task).
- 10 "Failed to load resource: 403" milik L16 dan L17 yang memang disengaja.

**Perubahan data dev** (izin Rizki 10 Desember 2026, tanpa SQL tulis):
- Akun `2-2001` dan `1-6001` diaktifkan, ditandai PPh 21 / PPh 23, lalu dikosongkan dan dinonaktifkan lagi — dua kali (putaran 1
  dan 2). Keadaan akhir sama dengan awal.
- Hak Logistik × Staff Logistik dicadangkan (`01-cadangan-policy.json`, `02-cadangan-policy.json`). Ditambah `GeneralLedger :
  Read`, lalu ditambah `ReadTaxTransaction`, lalu dipulihkan persis ke 9 izin — dua kali (putaran 2 dan uji menu).
- Tidak ada jurnal baru; jurnal uji `BE-ACC-FIN-008-07` hanya dibaca.

## 7. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Menu sesudah Rekap Akun Pajak, sebelum Alokasi Biaya; tanpa `ReadTaxTransaction` ditolak, termasuk `GeneralLedger : Read` saja | ✅ | L01, L16, L17 (nilai ulang), L18, M01–M03; `menu-items.jsx`, `AccessDeniedGate` |
| AC-2 | Ketersediaan sumber sebagai teks keadaan beserta alasan; tidak tampil nol; `null` → "—" | ✅ | L03, L05; `buildTaxSourceColumns`, `TaxAmount` |
| AC-3 | Sebelas baris = respons, status berupa teks, tanpa hitungan di peramban | ✅ | L04, L08, L18; `buildTaxComparisonRows` hanya meratakan isian |
| AC-4 | Hitungan telusur membuka daftar; saringan jenis/modul/tanpa jurnal/halaman terkirim; nomor jurnal bertoken | ✅ | L09, L10, L11, L14 |
| AC-5 | Catatan `notices` tampil; "Belum ada akun bertanda" bertaut ke Bagan Akun; setoran atau keadaan kosongnya | ✅ | L03, L05, L06, L08 |
| AC-6 | Dua unduhan dari backend; cetak tanpa saringan, tombol, dan tautan | ✅ | L12, L13 |
| AC-7 | `npm run lint` nol galat; rute `200` | ✅ | bagian 6 |

**Batas uji** (`ACC-DEC-266`): tampilan baris transaksi berisi (pembalik bertanda minus, status setor, keadaan tautan, pihak
tersamar, `F144`..`F152`) belum dapat dilihat dari layar karena belum ada sumber terdaftar. Bagian itu diuji ulang pada task
antarmuka Finance dan tidak menahan ✅ kartu ini. Tidak ada data tiruan di layar maupun di permintaan.

Definition of Done: kode, lint, uji layar, laporan, dan tanda roadmap/traceability terpenuhi. `npm run build` dijalankan
Rizki 10 Desember 2026 (berhasil menurut Rizki). Perubahan di-commit `7b4c4acb9` (`RizkiV2`).

## 8. Catatan penutup

- **Cetak tabel transaksi.** Tabel 13 kolom (lebar minimum sekitar 2.170 px) terpotong di kertas mulai kolom Pihak. Selama
  batas uji tabelnya kosong, sehingga tidak ada isi yang hilang. Bila sumber sudah berdata, pilihannya:
  - menyembunyikan sebagian kolom saat cetak (butuh dukungan kolom-cetak di `DataTable`); atau
  - mencetak ringkasan saja dan mengandalkan Unduh Transaksi untuk rincian.

  Ditinjau ulang bersama `F144`..`F152`.
- **Rekap Akun Pajak tanpa `AccountingPeriod : Read`** menolak seluruh layar, sedangkan layar ini dan Alokasi Biaya hanya
  menampilkan pesan hak periode. Ini perilaku `FE-ACC-FIN-008-06` yang sudah ada. Dicatat di sini dan tidak diubah.
- **Label `StatusBadge`** tampil dikapitalkan oleh CSS bersama, misalnya "Belum Menyediakan Antarmuka" dan "Sumber Belum
  Lengkap". Teks di DOM tetap sama dengan respons.
- **Tangkapan halaman penuh** menampilkan footer dan sidebar berposisi tetap di tengah halaman (L08). Itu efek tangkapan,
  bukan tata letak layar.
- Berikutnya menurut roadmap: tidak ada kartu frontend tersisa di roadmap finishing. Dengan kartu ini, ACC-FIN-008 tuntas
  di sisi frontend, kecuali uji ulang `F144`..`F152` saat sumber tersedia.
