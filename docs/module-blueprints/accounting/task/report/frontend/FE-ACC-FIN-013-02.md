# Laporan Perubahan Frontend — `FE-ACC-FIN-013-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-013-02` |
| Judul | Ubah Baris, sebar rata, dan CSV |
| Slice | Gelombang pengiriman `FIN-6` |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 4, kartu `FE-ACC-FIN-013-02` |
| Trace | `FR-FIN-068`, `069`, `070`; `ACC-DEC-188`, `189`, `192`, `194`, `197` butir 8, `199` butir 3, 8; `03-frontend-architecture.md` bagian 18.6 (skema `FE-B4`) |
| Contract version | `ACC-API-0.20` (`PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import`, `GET /budgets/{id}/lines/export`) — approved Rizki 1 Desember 2026 (`GATE-DESAIN-1201`); plus delta aditif `BE-ACC-FIN-013-02` (`errors` pada `400` `PUT lines`) |
| Dependency | `BE-ACC-FIN-013-02` ✅, `FE-ACC-FIN-013-01` ✅ (1 Desember 2026) |
| Task mode | `FRONTEND` — perintah Rizki 1 Desember 2026 "commit dulu, lalu lanjut FE-ACC-FIN-013-02" |
| Target tulis | Repository `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan ini dan baris status roadmap/traceability di repository backend |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `2b9564db4` |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-9 terbukti 1 Desember 2026: uji layar Playwright terhadap `next dev` dan backend Rizki **13/13** (putaran kedua; putaran pertama 12/12 tetapi tangkapan layar membuktikan cacat tata letak yang lalu diperbaiki dan dipagari skenario L9), ESLint 0/0, rute `/lines` terkompilasi `200`. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

Sesudah `FE-ACC-FIN-013-01`, anggaran bisa dibuat dan dilihat tetapi isinya tidak bisa diisi dari layar.
Backend sudah menerima baris dan CSV (`BE-ACC-FIN-013-02`), sedangkan layar Ubah Baris belum ada.

## 2. Proses bisnis

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Staf (`Budget : Read`) | Rincian anggaran Draft/Ditolak menampilkan **Ubah Baris** (bila berhak Update) dan **Unduh CSV** |
| 2 | Staf | **Unduh CSV** pada versi kosong menghasilkan templat `anggaran_{tahun}_v{versi}.csv` berisi semua akun Pendapatan/Beban |
| 3 | Staf (`Budget : Update`) | Mengisi templat di Excel lalu **Unggah dan Ganti Baris** → konfirmasi "Ganti Seluruh Baris?" → baris tampil di grid |
| 4 | Staf | Atau langsung di grid: **+ Tambah Baris**, pilih akun dan unit, isi **Tahunan** lalu **Sebar rata**, ubah bulan bila perlu, **Simpan** |
| 5 | Sistem | Simpan berhasil → kembali ke rincian yang menampilkan baris dan ringkasan per bulan dari respons |

Contoh Sebar rata: Tahunan Rp 1.000.000 → Januari–November Rp 83.333, Desember Rp 83.337 (sisa pembulatan ke
Desember, rupiah utuh).

**Jalur tidak normal.** Baris salah saat Simpan → pesan backend tampil tepat di bawah baris yang bersangkutan
dan pengguna tetap di editor. CSV salah → daftar galat (Baris, Kolom, Pesan) tampil di bawah unggahan, grid
tetap. Berkas > 2 MB ditolak di layar sebelum dikirim (`BaseFileUpload` `maxSizeMb`) dan juga di backend.
Versi bukan Draft/Ditolak → peringatan "Baris hanya dapat diubah…" dan semua isian mati. Tanpa hak → Akses
Ditolak.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Status | Perubahan |
|---|---|---|
| `src/app/corporate/accounting/budgets/[slug]/lines/page.jsx` | Baru | Rute `FE-B4`, pola rute `[slug]/update` |
| `src/components/view/corporate/accounting/budget/lines/budget-lines-editor-view.jsx` | Baru | View editor: hero (Kembali, Unduh CSV, Simpan), grid baris (`BudgetLineRow`), kartu Unggah CSV, daftar galat, konfirmasi |
| `src/lib/hooks/corporate/accounting/budget/use-budget-lines-editor.jsx` | Baru | State grid, sebar rata (`spreadEvenly`), simpan, unduh, unggah, pemetaan `errors` ke baris |
| `src/lib/services/corporate/accounting/budget-lines-service.js` | Baru | `saveBudgetLines`, `importBudgetLines` (multipart), `downloadBudgetCsv` — pola `asset-import-service.js` |
| `src/style/corporate/accounting/budget-lines-editor.module.css` | Baru | Gaya grid dan kartu, token saja |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | Diperbarui | `apiBase`, `BUDGET_ACCOUNT_TYPE`, `BUDGET_IMPORT_MAX_SIZE_MB`, `BUDGET_LINES_COPY` |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` | Diperbarui | Endpoint dibaca dari `BUDGET_CONFIG.apiBase` |
| `src/lib/hooks/corporate/accounting/budget/use-budget-detail.jsx` | Diperbarui | `canEditLines`, `canExport`, `handleOpenLines`, `handleDownload` |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Diperbarui | Tombol hero lewat `renderDetailActions`: Kembali, Ubah Keterangan, Ubah Baris, Unduh CSV, Hapus |

Tidak ada baris komentar pada kode baru; `globals.css` tidak disentuh.

### 3.2 Delta terhadap desain

| Hal | Desain | Yang dikerjakan | Alasan |
|---|---|---|---|
| Penyimpanan baris, impor, unduh | Slice anggaran | Service `budget-lines-service.js` + state lokal hook | Hasilnya dipakai satu layar; berkas/blob tidak boleh masuk Redux (non-serializable). Pola `asset-import-service.js` |
| Unggah CSV di `FE-B4` | Tombol di bilah atas | Kartu "Unggah CSV" terpisah di bawah grid (`BaseFileUpload` + tombol Unggah dan Ganti Baris) | `DEV_DISCRETION` bagian 18.1; `BaseFileUpload` sudah membawa pilih/ganti/hapus berkas dan batas ukuran |
| Tombol rincian | Hero detail bawaan (Kembali/Perbarui/Hapus) | `renderDetailActions` dengan lima tombol | Hero detail bawaan tidak punya slot Ubah Baris/Unduh CSV; prop `renderDetailActions` sudah tersedia di `Hero` |
| Total baris di grid | Dihitung layar sebagai tampilan | Sama | Bagian 18.8: hanya tampilan; angka resmi dari respons sesudah Simpan |

## 4. Gerbang keputusan base component

`UI GATE: 11 elemen — REUSE 8, EXTEND 0, COMPOSE 3, WRAP 0, NEW 0`

| Kebutuhan UI | Kandidat base | Bukti | Status | Rekomendasi |
|---|---|---|---|---|
| Hero + Kembali, Unduh CSV, Simpan | `Hero` `actions` + `BaseButton` | `hero.jsx` | REUSE | — |
| Pilihan akun per baris | `BaseSelectField` | `journal-form-view.jsx` `JournalLineRow` | REUSE | Opsi dari `GET /chart-of-accounts/options`, disaring jenis 4/5 |
| Pilihan unit biaya per baris | `ResourceFilterSelect` + `useSelectResource("costCenters")` | `journal-form-view.jsx` | REUSE | — |
| Isian Tahunan dan 12 bulan | `BaseTextField` + `FIELD_NORMALIZER_TYPES.currencyIdr` | `journal-form-view.jsx` | REUSE | Label bulan + akun tetap terbaca pembaca layar (tersembunyi visual, bukan `display: none`) |
| Sebar rata, Tambah/Hapus baris | `BaseButton` | — | REUSE | — |
| Grid baris yang dapat diedit | Tabel milik view + module CSS bertoken | Pola Form Jurnal; `DataTable` sel `overflow: hidden` memotong menu pilihan | COMPOSE | A (dipilih): tabel `data-flat-table="true"` + CSS token. B: `DataTable` berisi isian — menu terpotong |
| Unggah CSV | `BaseFileUpload` | `base-file-upload.jsx` (`accept`, `maxSizeMb`, `actions`) | REUSE | — |
| Konfirmasi ganti seluruh baris | `ConfirmModal` | Varian `warning` tersedia | REUSE | — |
| Daftar galat impor | `InformationAlert` (`children`) + `DataTable` | — | COMPOSE | — |
| Toast, akses ditolak | `ToastStack`, `AccessDeniedGate` | — | REUSE | — |
| Tombol Ubah Baris + Unduh CSV di rincian | `BaseDetailView` `renderDetailActions` + `BaseButton` | `hero.jsx` `HeroDetailActions` | COMPOSE | — |

## 5. Checklist konsistensi UI

| Pemeriksaan (berkas baru/diubah) | Hasil |
|---|---|
| `style={{` inline | 0 |
| Warna literal `#hex` / `rgb(` di JSX dan CSS | 0 |
| `<button>`, `<input>`, `<select>` mentah | 0 |
| `<table>` tanpa `data-flat-table="true"` | 0 |
| `fw-*`, `fs-*`, `btn-*`, `!important` | 0 |
| `font-size`/`font-weight`/`line-height` tanpa token | 0 |
| Komentar baris | 0 |
| `globals.css` | Tidak disentuh |
| Lebar halaman editor (L9) | Dokumen 1585 px pada viewport 1600 px; tabel 16 kolom (± 2.496 px) bergulir di dalam kartunya |

**Cacat tata letak yang ditemukan dan diperbaiki dalam task ini.** Uji putaran pertama lulus 12/12, tetapi
tangkapan layar `L03-galat-baris.png` menunjukkan halaman melebar ke ± 2.500 px dan sidebar menimpa isi.
Pengukuran rantai leluhur (`04-ukur-lebar.mjs`) menemukan dua sebab: (1) kartu editor sebagai *grid item*
melebar mengikuti isi → `min-width: 0` + `grid-template-columns: minmax(0, 1fr)`; (2) label tersembunyi
(`position: absolute`) di sel tidak terpotong `overflow-x: auto` karena pembungkus tabel bukan acuan posisi →
`position: relative` pada pembungkus. Skenario L9 ditambahkan agar cacat ini tertangkap otomatis.

**Temuan `EXISTING` (tidak diubah).** Ornamen dekoratif `Hero` (`region-hero-ornament`) meluber 27 px ke
kanan kartu hero ber-`overflow: hidden` di semua layar. Pemanggilan `scrollIntoView` (klik Playwright, atau
fokus keyboard) dapat menggeser isi hero hingga 27 px sehingga judul tampak terpotong di tangkapan layar uji.
Milik base component `hero.jsx`; tidak disentuh.

## 6. Verifikasi

| Pemeriksaan | Hasil | Bukti |
| --- | --- | --- |
| `npx eslint` pada berkas/folder tersentuh | 0 galat, 0 peringatan | Keluaran perintah |
| Kompilasi rute `/budgets/[slug]/lines` di `next dev` Rizki | `200` (7,7 dtk pertama kali) | `curl` |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja Rizki | — |
| `npm run build` | `NOT RUN` — dijalankan Rizki | — |

**MANUAL TEST** (Playwright msedge, `next dev` dan backend Rizki, 1 Desember 2026;
`test-with-agy/accounting/fin-013-02-20261201/03-uji-layar.mjs`, hasil `03-uji-layar.json`): **13/13 PASS**.

| ID | AC | Hasil sebenarnya |
|---|---|---|
| L1 | AC-8 | Rincian Draft: tombol Kembali, Ubah Keterangan, **Ubah Baris**, **Unduh CSV**, Hapus |
| L4 | AC-4 | Editor versi kosong: Unduh CSV menyimpan `anggaran_2026_v1.csv` berisi 9 akun |
| L6 | AC-6 | Unggah meminta konfirmasi "Ganti Seluruh Baris?" sebelum dikirim |
| L9 | — | Halaman 1585 px pada viewport 1600; tabel bergulir di dalam kartu |
| L4b | AC-4 | Templat diisi (Beban diberi unit `CC-MMC-00002`) lalu diunggah → `200`, grid 9 baris sama dengan berkas |
| L5 | AC-5 | Berkas dengan kode `9-9999` → `400`; tabel "Galat per baris" menampilkan baris 5, kolom Kode Akun, pesan; grid tetap 9 baris |
| L1b | AC-1 | Tahunan Rp 1.000.000 + Sebar rata → Jan–Nov `Rp 83.333`, Des `Rp 83.337` |
| L3 | AC-3 | Baris ke-10 akun 5-1001 tanpa unit → `PUT` `400`; pesan "Baris 10: akun beban 5-1001 wajib memiliki unit biaya." tampil di bawah baris 10; tetap di editor |
| L2 | AC-2 | Baris 10 dihapus → Simpan `200` → rincian: Januari Pendapatan Rp 10.000.000, Beban Rp 5.000.000, Selisih Rp 5.000.000 (dari respons) |
| L7 | AC-7 | Tombol berubah "Menyimpan..." selama permintaan; Simpan/Unggah juga dimatikan dari kode saat `saving`/`importing` |
| L4c | AC-4 | Unduh CSV dari rincian menyimpan `anggaran_2026_v1.csv` |
| L8 | AC-8 | Akun tanpa hak `Budget` → Akses Ditolak, tanpa Ubah Baris |
| S9 | — | Anggaran uji dihapus (`200`) |

## 7. Acceptance criteria

| # | Kriteria | Status | Bukti |
|---|---|---|---|
| AC-1 | Tahunan Rp 1.000.000 + Sebar rata → Jan–Nov Rp 83.333, Des Rp 83.337 (`F57`) | Terpenuhi | L1b |
| AC-2 | Simpan Pendapatan tanpa unit + Beban berunit → rincian menampilkan baris dan ringkasan dari respons (`F55`) | Terpenuhi | L4b, L2 |
| AC-3 | Baris tidak sah → pesan backend di baris yang benar; tidak ada yang tersimpan (`F56`) | Terpenuhi | L3 |
| AC-4 | Unduh pada versi kosong menyimpan templat; templat diisi lalu diunggah → baris sama dengan berkas (`F58`) | Terpenuhi | L4, L4b, L4c |
| AC-5 | Unggah berkas dengan kode salah → daftar galat bernomor baris; baris lama tetap (`F59`) | Terpenuhi | L5 |
| AC-6 | Unggah meminta konfirmasi penggantian seluruh baris | Terpenuhi | L6 |
| AC-7 | Simpan/Unggah mati selama permintaan; tidak ada kiriman ganda | Terpenuhi — keadaan memuat terlihat (L7); pengunci `saving`/`importing` di source | L7; source |
| AC-8 | Ubah Baris tidak tampil tanpa `Budget : Update` | Terpenuhi untuk akun tanpa hak (L8); tombol bergantung `AvailableActions` `lines` yang backend beri hanya bila berhak Update (`BE-ACC-FIN-013-02`) | L1, L8; source |
| AC-9 | `npm run lint` nol galat; rute editor terbuka di server Rizki | Terpenuhi | Bagian 6 |

Tidak ada butir DoD yang dikecualikan.

## 8. Catatan penutup

| Hal | Isi |
|---|---|
| Wewenang UI yang dipakai | `DEV_DISCRETION` bagian 18.1: susunan grid, letak Sebar rata, kartu Unggah CSV terpisah |
| Risiko | Grid dengan ratusan baris akan berat (setiap baris memasang satu `useSelectResource` unit biaya, sama dengan Form Jurnal); jalur massal yang dianjurkan adalah CSV |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git frontend | `M` `budget-detail-view.jsx`, `budget-constants.jsx`, `use-budget-detail.jsx`, `accounting-budget-slice.jsx`; baru rute `[slug]/lines/`, `budget/lines/`, `use-budget-lines-editor.jsx`, `lib/services/corporate/accounting/`, `budget-lines-editor.module.css` — belum di-commit |
| Task berikutnya | `BE-ACC-FIN-013-03` — ajukan, tarik, setujui, tolak |
