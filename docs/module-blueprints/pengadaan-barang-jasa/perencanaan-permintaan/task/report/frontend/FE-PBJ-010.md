# Laporan Perubahan Frontend — `FE-PBJ-010`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-010` |
| Judul | Pengajuan, Riwayat Pengajuan, dan halaman utama bertahap |
| Roadmap | `../../../roadmap/frontend-roadmap.md` — tabel task dan kartu `FE-PBJ-010` |
| Trace | `PBJ-DEC-100`, `101`, `102`; `PBJ-PP-API` 1.5 |
| Dependency | `FE-PBJ-006` ✅, `BE-PBJ-013` 🟡 (kode di working tree backend) |
| Task mode | `CROSS-REPO` — frontend sebagai target tulis; laporan di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `5845f90b` (branch `sukmagpV2`, belum di-commit) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — ESLint bersih; `npm run build` pengguna berhasil sesudah perubahan menu baris; uji layar P1–P3 lulus (bagian 9) |

## 1. Keadaan yang ditemukan di awal

Menu hanya punya "Rencana Kebutuhan Tahunan". Daftar selalu menampilkan "Nilai Perkiraan" dan tidak punya
Edit/Hapus. Tombol Batalkan di detail memeriksa izin `ProcurementNeedPlan : Cancel` yang tidak terdaftar di
backend, sehingga tombol itu tidak pernah tampil bagi pengguna non-SuperAdmin.

## 2. Proses bisnis dari sisi pengguna

1. Penyusun unit membuka **Pengajuan Rencana Kebutuhan Tahunan**. Tab **Pengajuan** menampilkan draf, rencana yang
   dikembalikan, dan rencana yang menunggu Kepala Departemen. Tombol "+ Buat Rencana" ada di sini.
2. Tab **Riwayat Pengajuan** menampilkan semua pengajuan unit sendiri: nomor, tanggal dibuat, pembuat, unit, tahun,
   revisi, status, dan status tiga tahap.
3. **Rencana Kebutuhan Tahunan** (halaman utama) menampilkan rencana yang sudah lewat Kepala Departemen, dengan
   kolom Kepala Departemen, Review Keuangan, Persetujuan Akhir, dan Jumlah Item.
4. Petugas Pengadaan berizin `Update` melihat juga draf dan rencana dikembalikan, dengan tombol **Edit** dan
   **Hapus**. Hapus meminta alasan, lalu membatalkan rencana (soft); data tetap tercatat.
5. Angka yang ditutup server tampil "Tertutup", bukan "Rp 0".

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`plan-document-list-view.jsx`, `need-plan-detail-view.jsx`, `planning-revision-view.jsx`,
`procurement-document-tabs.jsx`, `procurement-status-badge.jsx`, `use-procurement-document-list.jsx`,
`use-procurement-action.jsx`, `procurement-utils.jsx`, `procurement-constants.jsx`, `menu-items.jsx`,
`base-features/` (BaseButton, ConfirmModal, ToastStack, DataTable, StatusBadge, InformationAlert).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Butir menu "Pengajuan Rencana Kebutuhan Tahunan" (`ProcurementNeedPlan : Read`) |
| `src/app/corporate/procurement/planning/need-plan-submissions/page.jsx` | Route baru |
| `src/components/view/corporate/procurement/planning/need-plan-submission-view.jsx` | Tab Pengajuan / Riwayat Pengajuan |
| `src/components/view/corporate/procurement/planning/plan-document-list-view.jsx` | Varian `needPlanSubmissions`, `needPlanHistory`; `view` terkunci; kolom tahap; nilai "Tertutup"; Edit/Hapus dengan alasan; prop `tabs` |
| `src/components/view/corporate/procurement/planning/need-plan-detail-view.jsx` | Kartu Tahap Persetujuan; angka tertutup; nilai awal setelah koreksi; Batalkan memakai izin `Update` |
| `src/components/view/corporate/procurement/planning/planning-revision-view.jsx` | Nilai versi `null` tampil "Tertutup" |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | `kind="stage"` |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Route, `NEED_PLAN_STAGE_STATUS`, `NEED_PLAN_VIEWS`, `NEED_PLAN_STEP_LABELS`, label riwayat `FINANCE_CORRECT` |
| `src/utils/corporate/procurement/procurement-utils.jsx` | `formatPlanValue`, `HIDDEN_VALUE_LABEL` |

### 3.3 Kepatuhan arsitektur frontend

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Tab Pengajuan/Riwayat | `COMPOSE` | `BaseButton role="tab"` + `styles.tabs`, sama dengan `procurement-document-tabs.jsx` |
| Daftar | `REUSE` | `PlanDocumentListView` (DataTable, DataFilter, SummaryGrid, Pagination) |
| Badge tahap | `EXTEND` | `ProcurementStatusBadge` + peta status baru; perilaku default tidak berubah |
| Konfirmasi Hapus | `REUSE` | `ConfirmModal requireReason` |
| Toast | `REUSE` | `ToastStack` + `useProcurementAction` |

`UI GATE: PASS` — tidak ada komponen `NEW`; `EXTEND` hanya menambah peta status tanpa mengubah perilaku default.
Grep warna literal/inline style pada berkas yang berubah: 0 temuan.

## 4. State yang ditangani di layar

Loading, empty, error dengan "Coba lagi", akses ditolak (`AccessDeniedGate`), angka tertutup, konfirmasi beralasan,
toast berhasil/gagal, dan klik ganda dicegah `useProcurementAction`.

## 5. Endpoint yang dikonsumsi

#### Corporate / Procurement Management / Planning / Need Plan

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/need-plans?view=plan\|submission\|history` | Daftar per tampilan | `ProcurementNeedPlan : Read` |
| `POST` | `/need-plans/{id}/cancel` | Hapus (soft) | `ProcurementNeedPlan : Update` |

## 6. Verifikasi

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| `npx eslint` 8 berkas daftar/detail/menu/util | 0 error; 2 warning lama `react-hooks/set-state-in-effect` di `planning-revision-view.jsx` | `PASS` / `EXISTING` |
| `npm run build` | Dijalankan pengguna, berhasil (sesudah perubahan menu baris) | `PASS` (dilaporkan pengguna) |
| `MANUAL TEST` | `NOT FEASIBLE` — server dev dilarang dijalankan task ini | `NOT RUN` |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kebijakan test repository | — |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-77` submenu, tab, halaman utama, Edit/Hapus | Terpenuhi (uji layar bagian 9) | Berkas pada 3.2 |
| Bagian FE `AT-PP-69`/`71` angka tertutup | Terpenuhi (uji layar bagian 9) | `formatPlanValue` |
| Laporan task | Terpenuhi | Berkas ini |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | — (lanjutan 30 November 2026: ringkasan mengirim `view` sesuai tab; label banding versi `HIDDEN` = "Tertutup") |
| Perubahan sampingan | `NONE` |
| Langkah berikutnya | Uji layar dengan aktor penyusun, Kepala Departemen, Keuangan, dan Pengadaan setelah backend dibangun |

## 9. Uji layar Playwright 30 November 2026 (lanjutan)

Dev server `next dev` di `http://localhost:3000` terhadap backend 7184, Chromium headless 1600×1000, geolokasi dalam
geofence RS, aktor non-SuperAdmin `TEST-PBJ RKB`. Skrip `rkb_pw.cjs`, bukti `rkb.pw.results.json` dan `shots/*.png` di
scratchpad sesi. `npm run build` dijalankan pengguna dan berhasil **sebelum** perubahan menu baris (lihat di bawah).

| ID | Skenario | Hasil |
| --- | --- | --- |
| P1 | Penyusun: butir menu "Pengajuan Rencana Kebutuhan Tahunan"; tab Pengajuan memuat draf 2026 dan tombol "+ Buat Rencana"; tab Riwayat Pengajuan memuat RKB-000009 (empat status Disetujui) dan RKB-000010 Dibatalkan (AT-PP-77) | `PASS` |
| P2 | `procR`: baris tahap Keuangan bernilai "Tertutup", baris final Rp 28.200.000, menu baris hanya "Buka"; rincian menampilkan peringatan angka belum dibuka dan sel "Tertutup" | `PASS` |
| P3 | `procE`: menu baris draf memuat Edit dan Hapus; Hapus dengan alasan membatalkan draf (status `CANCELLED`) | `PASS` |

**Perbaikan dari uji layar:** pada lebar 1600 px kolom Aksi (tiga tombol) terdorong ke luar layar karena 10 kolom data.
Aksi baris diganti `RowActionMenu` (base component, keputusan `REUSE`, dipakai modul Aset) dan lebar kolom tahap
dikurangi. ESLint 0 error; P2 dan P3 dijalankan sesudah perubahan ini. `npm run build` diulang pengguna sesudahnya dan berhasil (30 November 2026).
