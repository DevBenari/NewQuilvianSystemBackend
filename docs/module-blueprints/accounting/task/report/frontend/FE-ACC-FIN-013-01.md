# Laporan Perubahan Frontend — `FE-ACC-FIN-013-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-013-01` |
| Judul | Menu, daftar, buat, dan rincian anggaran |
| Slice | Gelombang pengiriman `FIN-6` |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 4, kartu `FE-ACC-FIN-013-01` |
| Trace | `FR-FIN-067`, `073`, `075`; `ACC-DEC-190`, `193`, `195`, `196`; `03-frontend-architecture.md` bagian 18.2–18.5, 18.7–18.9 (skema `FE-B1`, `FE-B2`, `FE-B3`) |
| Contract version | `ACC-API-0.20` (`GET /budgets`, `GET /budgets/{id}`, `POST /budgets`, `PUT /budgets/{id}`, `DELETE /budgets/{id}`) — approved Rizki 1 Desember 2026 (`GATE-DESAIN-1201`) |
| Dependency | `BE-ACC-FIN-013-01` ✅ (1 Desember 2026), `FE-ACC-FIN-008-04` ✅ |
| Task mode | `FRONTEND` — perintah Rizki 1 Desember 2026 "commit dulu dokumennya, lalu lanjut module" |
| Target tulis | Repository `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan ini dan baris status roadmap/traceability di repository backend |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `58d24a802` (sesudah merge integration #226) |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-9 terbukti 1 Desember 2026: uji layar Playwright terhadap `next dev` dan backend Rizki **11/11** (putaran ketiga; dua putaran awal gagal karena backend mati dan predikat skrip — bagian 6), ESLint 0 galat 0 peringatan, keempat rute baru terkompilasi `200`. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

## 1. Masalah yang diperbaiki

Backend anggaran sudah berdiri (`BE-ACC-FIN-013-01`), tetapi belum ada butir menu, daftar, form, maupun
rincian. Staf anggaran belum bisa membuat anggaran tahun buku atau melihat isinya tanpa Swagger.

## 2. Proses bisnis

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Staf (`Budget : Read`) | Membuka **Akuntansi → Anggaran** (tepat sesudah Rasio Keuangan). Daftar versi tampil, terbaru di atas; dapat disaring Tahun buku dan Status |
| 2 | Staf (`Budget : Create`) | Menekan **+ Buat Anggaran**, memilih Tahun Buku (hanya tahun yang sudah punya periode), mengisi Keterangan opsional, menekan **Buat Anggaran** |
| 3 | Sistem | Membuka rincian versi baru: "Anggaran 2026 · Versi 1", lencana Draft, ringkasan 12 bulan bernilai Rp 0, baris kosong dengan petunjuk "Ubah Baris atau unggah CSV", riwayat kosong |
| 4 | Staf (`Budget : Update`) | **Ubah Keterangan** membuka form yang sama dalam mode ubah; sesudah simpan kembali ke rincian |
| 5 | Staf (`Budget : Delete`) | **Hapus** meminta konfirmasi; sesudah dihapus kembali ke daftar |

**Jalur tidak normal.** Tahun yang sudah punya versi → pesan backend `409` tampil di bawah isian Tahun
Buku, lengkap dengan saran membuka versi yang ada atau membuat revisi, dan pengguna tetap di form. Tahun
tanpa periode tidak bisa dipilih, jadi `422` dicegah dari layar. Tanpa `Budget : Read` → layar **Akses
Ditolak**. Tombol Ubah Keterangan dan Hapus hanya muncul bila `AvailableActions` dari backend memuatnya
(status Draft/Ditolak **dan** hak pengguna); tombol Buat hanya muncul bila `usePermission("Budget",
"Create")` mengizinkan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Status | Perubahan |
|---|---|---|
| `src/app/corporate/accounting/budgets/page.jsx`, `budget-client.jsx` | Baru | Rute daftar (`FE-B1`) |
| `src/app/corporate/accounting/budgets/create/page.jsx` | Baru | Rute Buat (`FE-B2`) |
| `src/app/corporate/accounting/budgets/[slug]/page.jsx` | Baru | Rute rincian (`FE-B3`), token rute privat, pola rute Jurnal |
| `src/app/corporate/accounting/budgets/[slug]/update/page.jsx` | Baru | Rute Ubah Keterangan (bagian 3.2) |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | Baru | `BUDGET_CONFIG`, status/label/nada, nama bulan, alasan kosong, field editor |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` | Baru | Slice dari `createMasterDataResourceSlice` (factory yang sama dengan Jurnal): `getBudgetList`, `getBudgetById`, `createBudget`, `updateBudget`, `deleteBudget` |
| `src/lib/state/store.jsx` | Diperbarui | +2 baris: impor dan `accountingBudget` |
| `src/lib/hooks/corporate/accounting/budget/use-budget.jsx` | Baru | Daftar: saringan, paging, pilihan tahun dari periode, hak Create, buka rincian lewat token privat |
| `src/lib/hooks/corporate/accounting/budget/use-budget-detail.jsx` | Baru | Rincian: kepala, ringkasan bulan, baris, riwayat, `AvailableActions`, hapus |
| `src/lib/hooks/corporate/accounting/budget/use-budget-editor.jsx` | Baru | Buat dan Ubah Keterangan; `409`/`422` ke isian Tahun Buku |
| `src/components/view/corporate/accounting/budget/budget-view.jsx` | Baru | View daftar |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Baru | View rincian di atas `BaseDetailView` |
| `src/components/view/corporate/accounting/budget/form/budget-form-view.jsx` | Baru | View form di atas `BaseEditorView` |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui | Butir **Anggaran** sesudah Rasio Keuangan (`RiMoneyDollarCircleLine`, sudah diimpor) |
| `src/lib/constants/corporate/accounting/accounting-constants.jsx` | Diperbarui | Kartu beranda Akuntansi "Anggaran" |

Tidak ada CSS baru, `globals.css` tidak disentuh, dan tidak ada baris komentar pada kode baru.

### 3.2 Delta terhadap desain

| Hal | Desain | Yang dikerjakan | Alasan |
|---|---|---|---|
| Letak Ubah Keterangan | `DEV_DISCRETION` (bagian 18.1) | Rute `/budgets/[slug]/update` memakai form yang sama | Pola Jurnal (`/journals/[slug]/update`); `BaseEditorView` dipakai apa adanya |
| Slice "pola `requestId`" (bagian 18.8) | Slice baru dengan `requestId` | Factory `createMasterDataResourceSlice` + `abort()` saat effect dibersihkan | Sama dengan slice Jurnal; respons basi dibatalkan, bukan ditimpa. Thunk aksi alur kerja menyusul di `013-03` |
| Hook | `use-budget`, `use-budget-detail`, `use-budget-lines-editor` | + `use-budget-editor` (form kepala) | `use-budget-lines-editor` milik `013-02` |
| Selisih baris **Total** | Angka dibaca dari respons | Total Pendapatan dan Total Beban dari respons; Selisih total = keduanya dikurangkan di layar | Backend tidak mengirim selisih tahunan; selisih per bulan tetap dari `MonthTotals` |
| Pilihan Tahun Buku | Tahun yang sudah punya periode | `extractFiscalYearOptions` (dipakai ulang dari Tutup Tahun): tahun yang punya periode apa pun | Backend tetap menolak tahun yang periodenya tidak lengkap (`422`) |

## 4. Gerbang keputusan base component

`UI GATE: 10 elemen — REUSE 8, EXTEND 0, COMPOSE 2, WRAP 0, NEW 0`

| Kebutuhan UI | Kandidat base | Bukti | Status | Rekomendasi |
|---|---|---|---|---|
| Hero daftar + badan hukum | `Hero`, `AccountingHeroLegalEntity` | `journal-view.jsx` | REUSE | Sama dengan Jurnal |
| Saringan Tahun buku, Status, ukuran halaman | `DataFilter`, `FilterSelect` | Tanpa `onSearchChange` → kotak cari tidak dirender (`data-filter.jsx` `hasSearch`) | REUSE | Endpoint tidak punya pencarian |
| Tombol Buat Anggaran | `BaseButton` di `actions` `DataFilter` | `journal-view.jsx` | REUSE | — |
| Tabel daftar | `DataTable`, `StatusBadge`, `RegionPagination` | `sortLatestFirst={false}` agar urutan backend dipertahankan | REUSE | — |
| Gagal muat + Coba lagi | `InformationAlert` (`children`) + `BaseButton` | `information-alert.jsx` menerima `children` | COMPOSE | Tanpa komponen baru |
| Form Buat / Ubah Keterangan | `BaseEditorView` (select, textarea, `fieldErrors`) | `chart-of-account-form-view.jsx` | REUSE | — |
| Kerangka rincian, Kembali/Ubah Keterangan/Hapus, konfirmasi, toast | `BaseDetailView` (`heroActions`, `detailRows`, `deleteConfirm`, `toasts`) | `administrator-bank-detail-view.jsx`; `Hero` `onUpdate`/`onDelete` hanya tampil bila diberi fungsi | REUSE | — |
| Seksi ringkasan bulan, baris, riwayat | `BaseDetailSection` + `DataTable` (`pagination={false}`) | `.tableWrapper` `overflow-x: auto` untuk 15 kolom baris | COMPOSE | Tanpa komponen baru |
| Akses ditolak | `AccessDeniedGate` | Pesan `403` backend dikenali `getAccessDeniedMessage` | REUSE | — |
| Butir menu + kartu beranda | `menu-items.jsx`, `ACCOUNTING_AREAS` | Pola Rasio Keuangan | REUSE | — |

Tidak ada elemen yang menunggu keputusan pengguna.

## 5. Checklist konsistensi UI

| Pemeriksaan (berkas baru) | Hasil |
|---|---|
| `style={{` inline | 0 |
| Warna literal `#hex` / `rgb(` | 0 |
| `<button>`, `<table>`, `<input>`, `<select>` mentah | 0 |
| `fw-*`, `fs-*`, `btn-*`, `!important` | 0 |
| Komentar baris (`//`, `/* */`, `{/* */}`) | 0 |
| `InstanceAxios` di view | 0 |
| `globals.css` | Tidak disentuh |
| Tangkapan layar diperiksa | Daftar kosong, form Buat, galat `409`, rincian baru, Ubah Keterangan, konfirmasi hapus, akses ditolak — tata letak dan tipografi mengikuti base component |

Catatan tampilan: footer aplikasi `position: fixed` tampak menimpa tengah tangkapan halaman penuh — artefak
tangkapan `fullPage`, bukan cacat layar (sama pada layar Accounting lain).

## 6. Verifikasi

| Pemeriksaan | Hasil | Bukti |
| --- | --- | --- |
| `npx eslint` pada 13 berkas/folder tersentuh | 0 galat, 0 peringatan | Keluaran perintah |
| Kompilasi rute di `next dev` Rizki (`curl`) | `/budgets` `200` (5,9 dtk), `/create` `200`, `/[slug]` `200`, `/[slug]/update` `200` | Keluaran perintah |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja Rizki | — |
| `npm run build` | `NOT RUN` — dijalankan Rizki | — |

**MANUAL TEST** (Playwright msedge, `next dev` dan backend milik Rizki, 1 Desember 2026;
`test-with-agy/accounting/fin-013-01-20261201/04-uji-layar.mjs`, hasil `04-uji-layar.json`): **11/11 PASS**.

| ID | AC | Hasil sebenarnya |
|---|---|---|
| V1 | AC-1 | Urutan menu Akuntansi: … Neraca, Rasio Keuangan, **Anggaran**, Rekonsiliasi Control Account, Tutup Tahun; klik membuka daftar, `GET /budgets` `200` |
| V2 | AC-2 | Daftar kosong: "Belum ada anggaran." / "Buat anggaran untuk tahun buku yang sudah dibangkitkan." |
| V2b | AC-2 | Saring Status = Diajukan → permintaan `?status=2&…&legalEntityId=…`, bunyi "Tidak ada anggaran yang cocok dengan penyaring." |
| V4 | AC-4 | Pilihan Tahun Buku: 2031, 2026, 2020, 2019 (tahun berperiode di DB dev); 2028 tidak ada → `422` dicegah dari layar |
| V3 | AC-3 | Buat 2026 → `POST` `201`, pindah ke "Anggaran 2026 · Versi 1" lencana Draft; alamat memakai token privat (tanpa GUID) |
| V5 | AC-5 | Ringkasan 12 bulan + Total masing-masing Rp 0; "Belum ada baris." + petunjuk Ubah Baris/CSV; "Belum ada riwayat." |
| V3b | AC-3 | Buat 2026 lagi → `POST` `409`, pesan "Anggaran 2026 sudah punya versi. Buka versi yang ada atau buat revisi dari versi yang disetujui." di bawah isian Tahun Buku; tetap di `/create` |
| V6 | AC-6 | Ubah Keterangan: isian terisi "Uji layar FE-ACC-FIN-013-01" dari server, diubah, `PUT` `200`, rincian menampilkan keterangan baru |
| V7 | AC-7 | Hapus → modal "Hapus Anggaran?" → Ya, Hapus → `DELETE` `200`, kembali ke daftar kosong |
| V9 | — | Beranda Akuntansi memuat tautan ke Anggaran (kartu + menu) |
| V8 | AC-8 | Akun penyetuju uji tanpa hak `Budget`: `GET /budgets` `403`, layar "Ups! Akses Ditolak", tombol Buat tidak ada |

**Putaran yang gagal (dicatat apa adanya).** Putaran 1 dan 2 berhenti di login karena backend
`https://localhost:7184` mati (`ERR_CONNECTION_REFUSED`); dinyalakan ulang Rizki. Putaran 3 awal V8 FAIL
karena predikat skrip menangkap navigasi halaman Next.js `/corporate/accounting/budgets` (`200`), bukan
API — dibuktikan `07-uji-v8.json` (`403 GET /api/v1/corporate/accounting/budgets`) dan `06-cek-hak-approver.mjs`;
predikat diperketat ke `/api/v1/…` lalu seluruh uji diulang: 11/11.

**Data uji.** Satu anggaran 2026 v1 dibuat lalu dihapus dari layar; tidak ada anggaran tersisa yang
terlihat (baris terhapus lunak tertinggal di DB dev, seperti uji `BE-ACC-FIN-013-01`).

## 7. Acceptance criteria

| # | Kriteria | Status | Bukti |
|---|---|---|---|
| AC-1 | Butir menu Anggaran tepat sesudah Rasio Keuangan membuka `FE-B1`; menu Akuntansi lain tetap urutannya | Terpenuhi | V1 |
| AC-2 | Daftar urut tahun turun lalu versi turun; saringan Tahun dan Status bekerja; keadaan kosong berbunyi sesuai skema | Terpenuhi — urutan dari backend (`sortLatestFirst={false}`, diuji backend J4); saringan V2b | V2, V2b |
| AC-3 | Buat 2026 → rincian v1 Draft; buat lagi → pesan `409` di bawah isian Tahun dengan saran | Terpenuhi | V3, V3b |
| AC-4 | Tahun tanpa periode: `422` tampil, atau dicatat sebagai pencegahan di layar | Terpenuhi sebagai pencegahan di layar | V4 |
| AC-5 | Rincian v1: dua belas bulan bernilai 0, baris kosong berbunyi skema, `StatusBadge` Draft berteks | Terpenuhi | V5, V03-rincian-baru.png |
| AC-6 | Ubah Keterangan tersimpan dan terbaca ulang dari server | Terpenuhi | V6 |
| AC-7 | Hapus Draft dengan konfirmasi → kembali ke daftar, versi hilang | Terpenuhi | V7 |
| AC-8 | Tanpa `Budget : Read` → `AccessDeniedGate`; tombol Buat/Ubah/Hapus tersembunyi tanpa hak | Terpenuhi untuk Read (V8). Penyembunyian tombol per hak terpisah dibuktikan dari source + respons backend: Buat dari `usePermission("Budget","Create")`, Ubah/Hapus dari `AvailableActions` yang backend saring menurut hak (J1). Akun uji dengan Read tanpa Create/Delete tidak tersedia di DB dev | V8; source |
| AC-9 | `npm run lint` nol galat; rute baru terbuka di server Rizki | Terpenuhi (ESLint pada berkas tersentuh) | Bagian 6 |

Tidak ada butir DoD yang dikecualikan.

## 8. Catatan penutup

| Hal | Isi |
|---|---|
| Wewenang UI yang dipakai | `DEV_DISCRETION` bagian 18.1: letak Ubah Keterangan, urutan tombol, bunyi kosong |
| Risiko | Lencana status di bawah hero kecil; status juga tertulis di kartu kepala. Tampilan Total tidak ditebalkan oleh `DataTable` walau sel memakai `<strong>` — tidak memengaruhi angka |
| Perubahan sampingan | `NONE` |
| Interupsi | Backend mati di tengah uji; dilanjutkan sesudah dinyalakan Rizki, tanpa perubahan kode |
| Status Git frontend | `M` `accounting-constants.jsx`, `store.jsx`, `menu-items.jsx`; baru `src/app/corporate/accounting/budgets/`, `src/components/view/corporate/accounting/budget/`, `src/lib/constants/corporate/accounting/budget/`, `src/lib/hooks/corporate/accounting/budget/`, `accounting-budget-slice.jsx` — belum di-commit |
| Task berikutnya | `BE-ACC-FIN-013-02` — baris anggaran dan CSV |
