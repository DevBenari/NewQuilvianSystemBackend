# Laporan Perubahan Frontend — `FE-ACC-FIN-013-04`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-013-04` |
| Judul | Revisi dan bulan terkunci |
| Slice | Gelombang pengiriman `FIN-7` |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 4, kartu `FE-ACC-FIN-013-04` |
| Trace | `FR-FIN-072`; `ACC-DEC-191`, `197` butir 5, `199` butir 1, 4; `03-frontend-architecture.md` bagian 18.5, 18.6 |
| Contract version | `ACC-API-0.20` (`POST /budgets/{id}/revise`; `LockedMonths`, `SourceVersionNo`, `SupersededAt`) — approved Rizki 1 Desember 2026 (`GATE-DESAIN-1201`) |
| Dependency | `BE-ACC-FIN-013-04` ✅ (commit backend `b11b76c5`), `FE-ACC-FIN-013-03` ✅ (`4381d962d`) |
| Task mode | `FRONTEND` — perintah Rizki 1 Desember 2026 "commit dulu, lalu lanjut FE-ACC-FIN-013-04" |
| Target tulis | Repository `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan ini dan baris status roadmap/traceability di repository backend |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `4381d962d` |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-7 terbukti 1 Desember 2026: uji layar Playwright terhadap `next dev` dan backend Rizki **10/10** (putaran ketiga; dua putaran sebelumnya gagal karena skrip, bagian 6), `npm run lint` 0 galat, rute terkompilasi `200`. AC-6 campuran bulan terkunci/Terbuka lewat simulasi `route.fulfill` (diizinkan DoD kartu); AC-3, AC-4 runtime nyata. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

Backend sudah bisa merevisi anggaran dan mengunci bulan yang periodenya ditutup (`BE-ACC-FIN-013-04`),
tetapi layar belum punya tombol Revisi, dan editor baris masih membiarkan bulan terkunci diisi sehingga
petugas baru tahu salahnya sesudah ditolak backend.

## 2. Proses bisnis

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Penyusun (`Budget : Create`) | Rincian versi Disetujui: tombol **Revisi** → konfirmasi → langsung pindah ke rincian versi baru (Draft), "Asal Revisi: Revisi dari versi N" |
| 2 | Penyusun | Ringkasan per bulan versi revisi berkolom **Status Bulan** (Terkunci/Terbuka) |
| 3 | Penyusun (`Budget : Update`) | Ubah Baris: catatan "Bulan Jan–Jun terkunci: nilainya harus sama dengan versi berlaku."; isian bulan terkunci mati; Sebar rata hanya mengisi bulan Terbuka |
| 4 | Penyusun | Unggah CSV yang mengubah bulan terkunci → pesan `422` backend tampil menetap di atas editor; isian tidak berubah |
| 5 | Penyetuju | Sesudah revisi disetujui: daftar memuat versi baru Disetujui dan versi lama Digantikan; rincian versi lama hanya Unduh CSV dan menyebut waktu Digantikan |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` | + thunk `reviseBudget` (pabrik aksi `013-03`, ikut reducer `actionLoading`/`actionError`) |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | + `BUDGET_REVISE_ACTION` (salinan konfirmasi), `revise` di `BUDGET_WORKFLOW_ACTION_ORDER`, `BUDGET_LOCKED_MONTH_TONE`, `formatLockedMonthRanges` (`[1..6]` → "Jan–Jun", `[1,2,5]` → "Jan–Feb, Mei") |
| `src/lib/hooks/corporate/accounting/budget/use-budget-detail.jsx` | Aksi `revise`: sukses → daftarkan token rute versi baru lalu `router.push` ke rinciannya; gagal → galat di atas kepala dan muat ulang (pola `013-03`). `monthRows[].locked`, `isRevision` |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Kolom "Status Bulan" (`StatusBadge` Terkunci/Terbuka) dan keterangan ringkasan khusus versi revisi |
| `src/lib/hooks/corporate/accounting/budget/use-budget-lines-editor.jsx` | `lockedMonths`, `allMonthsLocked`, `lockedNotice`; `spreadEvenly` menghormati bulan terkunci; pesan gagal simpan/impor menetap di `errorMessage` |
| `src/components/view/corporate/accounting/budget/lines/budget-lines-editor-view.jsx` | Isian bulan terkunci `disabled`; Sebar rata mati bila semua bulan terkunci; `InformationAlert` `info` berisi `lockedNotice` |

Nol baris komentar, nol CSS baru, nol komponen baru, nol rute baru.

### 3.2 `DEV_DISCRETION` — Sebar rata pada versi revisi

Dipilih: **(isian Tahunan − jumlah nilai bulan terkunci) dibagi rata ke bulan Terbuka**, sisa pembulatan
ke bulan Terbuka terakhir. Dengan begitu "Tahunan" tetap berarti total setahun baris itu, dan bulan
terkunci tidak tersentuh. Tahunan lebih kecil dari jumlah bulan terkunci → dibatalkan dengan pesan
"Isian tahunan lebih kecil dari jumlah nilai bulan terkunci pada baris ini."; semua bulan terkunci → tombol
mati. Tanpa bulan terkunci hasilnya identik dengan sebar rata `013-02` (11 bulan rata, sisa di Desember).
Alternatif yang ditolak: mematikan Sebar rata pada setiap versi revisi (kehilangan kemudahan saat revisi
tengah tahun).

### 3.3 Delta terhadap desain

| Hal | Isi |
|---|---|
| Penanda bulan terkunci di ringkasan | Desain 18.5 menulis "Bulan terkunci ditandai"; diwujudkan sebagai kolom "Status Bulan" yang hanya tampil pada versi revisi, karena `LockedMonths` hanya bermakna di sana |
| Keterangan kartu Baris Anggaran | Kalimat lama "…membagi ke dua belas bulan" tidak diubah; pada versi revisi catatan biru di atasnya menjelaskan bulan terkunci |

## 4. Gerbang keputusan base component

`UI GATE: 6 elemen — REUSE 6, EXTEND 0, COMPOSE 0, WRAP 0, NEW 0`

| Elemen | Status | Bukti |
|---|---|---|
| Tombol Revisi | `REUSE` `BaseButton` lewat `workflowButtons` | Pola `013-03` |
| Konfirmasi Revisi | `REUSE` `ConfirmModal` lewat `deleteConfirm` `BaseDetailView` | Pola `013-03` |
| Penanda Terkunci/Terbuka | `REUSE` `StatusBadge` dalam kolom `DataTable` | Sudah dipakai rincian untuk status versi |
| Catatan bulan terkunci | `REUSE` `InformationAlert` varian `info` | `information-alert.jsx` |
| Isian bulan mati | `REUSE` `BaseTextField` prop `disabled` | Editor `013-02` |
| Pesan `422` menetap | `REUSE` `InformationAlert` `danger` yang sudah ada di editor (`errorMessage`) | Editor `013-02` |

Tidak ada pilihan yang menunggu keputusan Rizki.

## 5. Checklist konsistensi UI

| Pemeriksaan | Hasil |
|---|---|
| Grep warna literal, `font-*`/`line-height`, `<button`/`btn-*`, `<table`, `fw-*`/`fs-*`, `!important`, komentar pada baris tambahan keenam berkas | 0 temuan |
| Salinan teks | Bahasa Indonesia; "Buat revisi anggaran?" / "Ya, Buat Revisi"; catatan kunci sesuai skema `FE-B4` |
| Tangkapan diperiksa | `G03-rincian-2019-terkunci` (12 lencana Terkunci), `G03-editor-2019-terkunci` (catatan Jan–Des, isian abu-abu), `G06-sebar-rata-campuran` (catatan Jan–Jun) |

## 6. Verifikasi

| Butir | Hasil | Bukti |
|---|---|---|
| `npm run lint` | `PASS` — 0 galat (1.278 peringatan, sama dengan sebelum task; `npx eslint` berkas anggaran 0/0) | Keluaran terminal |
| Kompilasi `next dev` (server Rizki) | `/corporate/accounting/budgets`, `/budgets/x/lines`, `/journals` → `200` | `curl` |
| `npm run build` | `NOT RUN` — milik Rizki | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja Rizki | — |

**MANUAL TEST** (Playwright msedge, `next dev` dan backend Rizki, 1 Desember 2026; skrip
`test-with-agy/accounting/fin-013-04-20261201/02-uji-layar.mjs`, hasil `02-uji-layar.json`). Data: 2026 v2
Disetujui + v1 Digantikan, 2019 v1 Disetujui (dari `BE-013-04`); periode 2026 semua Terbuka, 2019 semua
Tutup Sementara. Versi Draft hasil uji dihapus di akhir.

| ID | AC | Hasil | Tangkapan |
|---|---|---|---|
| S0 | prasyarat | 2026 `[[2,Disetujui],[1,Digantikan]]`, 2019 `[[1,Disetujui]]` | — |
| G5 | AC-5 | Daftar memuat 2026 v2 Disetujui dan v1 Digantikan; rincian v1 hanya `Unduh CSV`, menyebut waktu Digantikan | `G05-daftar`, `G05-v1-digantikan` |
| G2 | AC-2 | Rincian v2 menawarkan Revisi; revisi dibuat diam-diam lewat API; menekan Revisi → `409` "Anggaran 2026 versi 3 masih dalam proses. Selesaikan atau hapus dulu." tampil; sesudah muat ulang Revisi hilang | `G02-revisi-409` |
| G1 | AC-1 | Revisi dari layar → `201`, langsung di rincian "Anggaran 2026 · Versi 3" Draft, baris identik dengan v2, "Revisi dari versi 2"; tombol Ubah Baris/Ajukan, tanpa Revisi; 12 bulan "Terbuka" | `G01-rincian-revisi` |
| G3a | AC-3 | Editor v3 (tanpa bulan terkunci): 24 isian aktif, tanpa catatan kunci; ubah Januari lalu Simpan → `200` | — |
| G6 | AC-6 | Simulasi `LockedMonths` `[1..6]` (`route.fulfill` atas `GET /budgets/{v3}`): catatan "Bulan Jan–Jun terkunci: …"; Jan–Jun mati, Jul–Des aktif; Tahunan = (jumlah Jan–Jun) + 600.000.006 → Sebar rata: Jan–Jun tidak berubah, Jul–Des masing-masing 100.000.001, total baris = Tahunan | `G06-sebar-rata-campuran` |
| G6b | AC-6 | Tahunan < jumlah bulan terkunci → "Sebar Rata Dibatalkan", nilai tidak berubah | — |
| G3b | AC-3 | Revisi 2019 dari layar → v2; ringkasan 12 lencana Terkunci; editor "Bulan Jan–Des terkunci: …", 24 isian mati, Sebar rata mati | `G03-rincian-2019-terkunci`, `G03-editor-2019-terkunci` |
| G4 | AC-4 | Unggah CSV (Januari 5-1001 diubah) + konfirmasi → `422` "Nilai bulan Januari 2019 tidak boleh berubah karena periodenya sudah tidak Terbuka: 5-1001 · Pusat Biaya Pelayanan Medis." tampil di layar; isian layar dan baris tersimpan tetap | `G04-impor-422` |
| S9 | pembersihan | 2026 v3 dan 2019 v2 dihapus `200`; data kembali seperti S0 | — |

**Putaran yang gagal (dicatat apa adanya).** Putaran 1 dan 2: skrip memilih baris daftar dengan teks
"2026", padahal setiap baris memuat tanggal "01 Des 2026", sehingga rincian yang terbuka salah dan
`waitForResponse` habis waktu; perbaikan regex lewat `sed` juga tidak berlaku. Pemilihan diganti
pencocokan sel tahun dan versi secara persis. Tidak ada perubahan kode aplikasi; tidak ada data tertinggal
(pembersihan S9 jalan di setiap putaran).

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Revisi v Disetujui → rincian versi baru Draft, baris sama, menyebut asal (`F64`) | Terpenuhi | G1, G3b |
| AC-2 Revisi tidak tampil selama versi lain dalam proses; bila dipaksa, `409` tampil (`F64`) | Terpenuhi | G2 |
| AC-3 Editor versi revisi: isian bulan terkunci mati dan dijelaskan; simpan perubahan bulan Terbuka berhasil (`F65`) | Terpenuhi | G3b (terkunci, runtime 2019), G3a (Terbuka, runtime 2026), G6 (campuran, simulasi) |
| AC-4 Unggah CSV yang mengubah bulan terkunci → `422` menyebut baris tampil; baris lama tetap (`F65`) | Terpenuhi | G4 |
| AC-5 Sesudah revisi disetujui: daftar v baru Disetujui dan v lama Digantikan; rincian v lama hanya Unduh CSV (`F66`) | Terpenuhi | G5 (data dari persetujuan `BE-013-04`) |
| AC-6 Sebar rata pada versi revisi tidak mengubah bulan terkunci | Terpenuhi — simulasi `route.fulfill` karena DB dev tidak punya tahun campuran (diizinkan DoD kartu) | G6, G6b |
| AC-7 `npm run lint` nol galat | Terpenuhi | Bagian 6 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Skema `FE-B3`, `FE-B4`; `DEV_DISCRETION` sebar rata (bagian 3.2) |
| Risiko tersisa | Baris yang dihapus atau akunnya diganti pada versi revisi dapat mengubah nilai bulan terkunci; layar tidak mencegahnya, backend menolak `422` dan pesannya tampil. UAT `F65` sebaiknya memakai tahun yang sebagian periodenya sudah ditutup |
| Dependency backend | Tidak ada delta kontrak |
| Data uji | Tidak ada data baru tertinggal |
| Status Git frontend | `M` enam berkas di bagian 3.1 — belum di-commit |
| Langkah berikutnya | Seluruh task `FIN-6` dan `FIN-7` anggaran selesai; sisa ACC-FIN-008 (`008-05`, `008-06`) masih ⛔ menunggu desain/keputusan |
