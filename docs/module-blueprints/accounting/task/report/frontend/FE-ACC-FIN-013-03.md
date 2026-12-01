# Laporan Perubahan Frontend — `FE-ACC-FIN-013-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-013-03` |
| Judul | Aksi persetujuan di rincian |
| Slice | Gelombang pengiriman `FIN-7` |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 4, kartu `FE-ACC-FIN-013-03` |
| Trace | `FR-FIN-071`, `074`; `ACC-DEC-190`, `193`, `197` butir 3, `199` butir 5; `03-frontend-architecture.md` bagian 18.5 (skema `FE-B3`), 18.7 |
| Contract version | `ACC-API-0.20` (`POST /budgets/{id}/submit`, `/withdraw`, `/approve`, `/reject`) — approved Rizki 1 Desember 2026 (`GATE-DESAIN-1201`) |
| Dependency | `BE-ACC-FIN-013-03` ✅ (commit backend `9cb61427`), `FE-ACC-FIN-013-02` ✅ (1 Desember 2026) |
| Task mode | `FRONTEND` — perintah Rizki 1 Desember 2026 "commit dulu, lalu lanjut FE-ACC-FIN-013-03" |
| Target tulis | Repository `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan ini dan baris status roadmap/traceability di repository backend |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `bb485f929` |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-8 terbukti 1 Desember 2026: uji layar Playwright dua akun terhadap `next dev` dan backend Rizki **11/11** (putaran ketiga, lihat bagian 6), uji perbaikan alert **4/4**, `npm run lint` 0 galat, rute terkompilasi `200`. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

Sesudah `FE-ACC-FIN-013-02`, anggaran bisa disusun dan diisi dari layar tetapi tidak bisa diajukan maupun
disetujui. Backend sudah menyediakan alurnya (`BE-ACC-FIN-013-03`); task ini memasang tombolnya di rincian.

## 2. Proses bisnis

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Penyusun (`Budget : Update`) | Rincian Draft/Ditolak: tombol **Ajukan** → konfirmasi → status Diajukan; Ubah Keterangan, Ubah Baris, Hapus hilang |
| 2 | Penyusun yang mengajukan | Rincian Diajukan: tombol **Tarik** → kembali Draft |
| 3a | Penyetuju lain (`Budget : Approve`) | Rincian Diajukan: tombol **Setujui** → Disetujui; tinggal Unduh CSV |
| 3b | Penyetuju lain | Tombol **Tolak** → modal dengan **Alasan Penolakan** wajib (1–500); tombol kirim mati selama kosong |
| 4 | Penyusun | Versi Ditolak: kotak kuning "Ditolak" berisi alasan; Ubah Baris dan Ajukan tersedia lagi |
| — | Semua | Sesudah setiap aksi, sukses maupun gagal, rincian dimuat ulang dari backend; riwayat menampilkan aksi, pelaku, waktu, alasan |

Tombol yang tampil tidak dihitung layar: seluruhnya dibaca dari `AvailableActions` backend. Karena itu
Setujui/Tolak tidak pernah tampil bagi pengaju (backend tidak mengirimnya), termasuk bagi SuperAdmin.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` | + thunk `submitBudget`, `withdrawBudget`, `approveBudget`, `rejectBudget` (`POST /{id}/{aksi}`, pola `accounting-journal-slice.jsx`); reducer pembungkus agar `actionLoading`/`actionError` menyala untuk keempat aksi (factory tidak mengenal thunk di luar dirinya) |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | + `BUDGET_ACTION_BUTTONS` (label, varian, judul/pesan konfirmasi, alasan wajib untuk Tolak), `BUDGET_WORKFLOW_ACTION_ORDER`, `BUDGET_REJECT_REASON_MAX_LENGTH` |
| `src/lib/hooks/corporate/accounting/budget/use-budget-detail.jsx` | + `workflowButtons` dari `AvailableActions`, `openAction`/`closeAction`/`confirmAction`, muat ulang rincian sesudah aksi sukses **dan** gagal, `errorMessage` memuat galat aksi, `clearBudgetError` saat keluar layar; `rejectionReason` hanya untuk status Ditolak |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Tombol aksi alur kerja di antara Unduh CSV dan Hapus (urutan skema `FE-B3`); satu slot `ConfirmModal` (`deleteConfirm` `BaseDetailView`) dipakai bergantian untuk aksi alur kerja dan hapus; label "Menghapus..." hanya saat hapus |

Nol baris komentar, nol CSS baru, nol komponen baru, nol rute baru.

### 3.2 Perbaikan atas kode `FE-ACC-FIN-013-01` yang ikut tersentuh

| Temuan | Perbaikan |
|---|---|
| Kotak kuning "Ditolak: {alasan}" tetap tampil sesudah versi itu diajukan ulang, ditarik, bahkan **Disetujui** — backend menyimpan `RejectionReason` lama, layar menampilkannya tanpa melihat status (terlihat di tangkapan `F07`, `F04`) | Alert hanya untuk status Ditolak (kartu task butir 4). Baris kepala "Ditolak: pelaku · waktu" tetap tampil sebagai jejak, alasannya tetap ada di riwayat |
| Selama Ajukan berjalan, tombol Hapus berlabel "Menghapus..." karena `actionLoading` kini dipakai bersama (terlihat di `F06`, cacat dari kode task ini sendiri) | `loading` tombol Hapus hanya saat modal hapus terbuka; dipagari skenario F6 |

## 4. Gerbang keputusan base component

`UI GATE: 4 elemen — REUSE 4, EXTEND 0, COMPOSE 0, WRAP 0, NEW 0`

| Elemen | Status | Bukti |
|---|---|---|
| Tombol Ajukan/Tarik/Setujui/Tolak | `REUSE` `BaseButton` | Dipakai `renderDetailActions` rincian anggaran sejak `013-01` |
| Modal konfirmasi + alasan tolak wajib | `REUSE` `ConfirmModal` lewat `deleteConfirm` `BaseDetailView` | `requireReason`, batas bawaan 500 (`confirm-modal.jsx`), tombol kirim mati saat kosong; `BaseDetailView` meneruskan `variant`, `requireReason`, `reasonLabel`, `reasonPlaceholder` |
| Galat aksi di atas kepala | `REUSE` `errorMessage` → `InformationAlert` `BaseDetailView` | Diletakkan sesudah hero, sebelum kartu kepala |
| Alert alasan Ditolak, tabel riwayat | `REUSE` — sudah ada dari `013-01` | `InformationAlert`, `DataTable` |

Tidak ada pilihan yang menunggu keputusan Rizki.

## 5. Checklist konsistensi UI

| Pemeriksaan | Hasil |
|---|---|
| Grep warna literal, `font-size`/`font-weight`/`line-height`, `<button`/`btn-*`, `<table`, `fw-*`/`fs-*`, `!important` pada baris tambahan keempat berkas | 0 temuan |
| Nilai visual literal | Tidak ada — tidak ada CSS baru |
| Salinan teks | Bahasa Indonesia; judul konfirmasi bentuk tanya ("Ajukan anggaran?"), tombol "Ya, …"/"Batal" seperti Jurnal |
| Ikon modal Tolak | Tempat sampah — ikon bawaan varian `danger` `ConfirmModal`, sama dengan modal Tolak Jurnal; slot `deleteConfirm` tidak meneruskan `icon`. Dibiarkan demi konsistensi dengan acuan |

## 6. Verifikasi

| Butir | Hasil | Bukti |
|---|---|---|
| `npm run lint` | `PASS` — 0 galat (1.278 peringatan, seluruhnya di berkas lain; `npx eslint` keempat berkas 0/0) | Keluaran terminal |
| Kompilasi `next dev` (server Rizki) | `/corporate/accounting/budgets`, `/journals` → `200` sesudah suntingan | `curl` |
| `npm run build` | `NOT RUN` — milik Rizki | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja Rizki | — |

**MANUAL TEST** (Playwright msedge, `next dev` dan backend Rizki, 1 Desember 2026; skrip
`test-with-agy/accounting/fin-013-03-20261201/05-uji-layar.mjs`, hasil `05-uji-layar.json`). Akun: pengaju
SuperAdmin, penyetuju Staff Logistik (`QUILVIAN_ASET_APPROVER_*`), tanpa hak `QUILVIAN_LOKET_*`. Data:
Anggaran 2031 versi 1 (izin Rizki: tertinggal permanen Disetujui).

| ID | AC | Hasil | Tangkapan |
|---|---|---|---|
| S0 | prasyarat | 2031 kosong → buat `201`, baris `200` | — |
| F0 | — | Draft: Ubah Keterangan, Ubah Baris, Unduh CSV, Ajukan, Hapus; tanpa Tarik/Setujui/Tolak | `F01-draft-tombol` |
| F6 | AC-6 | Permintaan `submit` ditahan 2 detik: Ajukan, Hapus, dan Batal modal mati; lencana tetap Draft, riwayat tetap kosong; Hapus tidak berlabel "Menghapus..." | `F06-konfirmasi-ajukan`, `F06-selama-aksi` |
| F1 | AC-1 | Ajukan `200` → Diajukan; pengaju melihat `Unduh CSV`, `Tarik` saja | `F01-diajukan-pengaju` |
| F2 | AC-2 | Tarik `200` → Draft (Ajukan, Ubah Baris kembali); ajukan ulang `200` → Diajukan | `F02-ajukan-ulang` |
| F3a | AC-3 | Penyetuju melihat `Unduh CSV`, `Setujui`, `Tolak` (tanpa Tarik); "Ya, Tolak" mati saat kosong **dan** saat hanya spasi; `maxlength` 500; beralasan → `200` Ditolak, alasan tampil | `F03-modal-tolak`, `F03-ditolak-penyetuju` |
| F3b | AC-3 | Penyusun melihat alasan dan tombol Ubah Baris/Ajukan; baris diperbaiki (lewat API, layar Ubah Baris sudah terbukti di `FE-013-02`), Ajukan dari layar `200` → Diajukan | `F04-ditolak-pengaju` |
| F7 | AC-7 | Penyetuju membuka versi Diajukan; pengaju menariknya diam-diam lewat API; penyetuju menekan Setujui → `409` "Anggaran berstatus Draft tidak dapat disetujui." tampil **di atas** kartu kepala; rincian dimuat ulang → Draft, Setujui hilang | `F07-galat-basi` |
| F4 | AC-4 | Setujui `200` → Disetujui; riwayat layar 8 baris berurutan Diajukan, Ditarik, Diajukan, Ditolak (+alasan), Diajukan, Ditarik, Diajukan, Disetujui; tombol tinggal `Unduh CSV` | `F04-disetujui` |
| F4b | AC-4 | Pengaju pada versi Disetujui juga hanya melihat `Unduh CSV` | — |
| F5 | AC-5 | LOKET (tanpa hak `Budget`) → "Akses Ditolak", tidak ada Setujui/Tolak | `F05-tanpa-hak` |

**Uji perbaikan alert** (`09-uji-alert-tolak.mjs`, `09-uji-alert-tolak.json`) sesudah perbaikan bagian 3.2:

| ID | Hasil |
|---|---|
| A0 | Versi 2019 dibuat, diajukan, ditolak lewat API |
| A1 | 2031 v1 Disetujui yang pernah ditolak: alasan muncul 1 kali (hanya di riwayat) — alert tidak tampil (`A01-disetujui-tanpa-alert`) |
| A2 | 2019 v1 Ditolak: alasan muncul 2 kali (alert + riwayat); Ubah Baris, Ajukan, Hapus tersedia (`A02-ditolak-dengan-alert`) |
| A9 | Versi 2019 dihapus `200`, sisa 0 |

**Putaran yang gagal (dicatat apa adanya).**
1. Putaran 1: F6 `FAIL` karena pemeriksaan skrip keliru (kata "Diajukan" selalu ada sebagai label kepala).
   Tangkapan F6 justru memperlihatkan perilaku benar, sekaligus cacat label "Menghapus..." yang lalu
   diperbaiki. Skrip lalu berhenti karena penyetuju tidak bisa membuka daftar (butir 2). Versi 2031 yang
   tertinggal Diajukan ditarik dan dihapus lewat API (`07-bersihkan-2031.mjs`).
2. Penyetuju melihat "Akses Ditolak" di daftar karena `GET legal-entities/options` (`LegalEntity : Read`)
   dijawab `403`. Hook bersama `useAccountingLegalEntity` dipakai 24 layar Akuntansi, sehingga seluruh
   layar Akuntansi mensyaratkan hak itu. Atas keputusan Rizki, hak `LegalEntity : Read` ditambahkan ke
   policy Logistik × Staff Logistik lewat API SuperAdmin (8 → 9 izin, izin lama utuh;
   `08-cadangan-policy-sebelum.json`, `08-hasil-beri-hak.json`). Kode tidak diubah.
3. Putaran 3: 11/11. Pemeriksaan tangkapan menemukan alert Ditolak pada versi Disetujui; diperbaiki lalu
   dibuktikan ulang 4/4 tanpa data permanen tambahan (putaran penuh tidak dapat diulang karena 2031 v1
   sudah Disetujui).

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Ajukan → Diajukan; Setujui/Tolak tidak tampil bagi pengaju (`F60`) | Terpenuhi | F1 |
| AC-2 Tarik → Draft; ajukan ulang → Diajukan (`F61`) | Terpenuhi | F2 |
| AC-3 Tolak: kirim mati selama alasan kosong; beralasan → Ditolak, alasan tampil; penyusun mengubah baris dan mengajukan ulang (`F62`) | Terpenuhi | F3a, F3b, A2 |
| AC-4 Setujui → Disetujui; riwayat berurutan; Ubah Baris/Hapus/Ajukan hilang (`F63`) | Terpenuhi | F4, F4b, A1 |
| AC-5 Tanpa `Budget : Approve` tidak melihat Setujui/Tolak (`F68`) | Terpenuhi | F5 (LOKET tanpa hak Budget sama sekali); pengaju ber-hak Approve juga tidak melihatnya (F1, F4b) karena tombol bersumber dari `AvailableActions` |
| AC-6 Selama aksi tombol mati; status tidak diubah sebelum respons | Terpenuhi | F6 |
| AC-7 Galat backend tampil di atas kepala dan rincian dimuat ulang | Terpenuhi | F7 |
| AC-8 `npm run lint` nol galat | Terpenuhi | Bagian 6 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Skema `FE-B3` dan tabel 18.7 desain; tanpa keputusan UI baru |
| Langkah operasional | Peran penyetuju anggaran butuh `Budget : Read`, `Approve` **dan** `LegalEntity : Read` (syarat bersama layar Akuntansi). Perlu diketahui admin saat mengatur Akses Role |
| Data uji permanen | Anggaran 2031 versi 1 Disetujui, 2 baris (izin Rizki 1 Desember 2026), di samping 2026 v1 dari `BE-013-03` |
| Perubahan data dev | Policy Logistik × Staff Logistik + `LegalEntity : Read` (cadangan `08-cadangan-policy-sebelum.json`) |
| Risiko tersisa | Kepala versi yang pernah ditolak tetap memuat baris "Ditolak: pelaku · waktu" setelah disetujui — jejak sejarah, bukan status; alasannya di riwayat |
| Dependency backend | Tidak ada delta kontrak |
| Status Git frontend | `M` `budget-detail-view.jsx`, `budget-constants.jsx`, `use-budget-detail.jsx`, `accounting-budget-slice.jsx` — belum di-commit |
| Langkah berikutnya | `BE-ACC-FIN-013-04` — revisi berversi dan bulan terkunci |
