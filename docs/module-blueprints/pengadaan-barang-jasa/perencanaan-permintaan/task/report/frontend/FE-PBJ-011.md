# Laporan Perubahan Frontend — `FE-PBJ-011`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-011` |
| Judul | Review Keuangan |
| Roadmap | `../../../roadmap/frontend-roadmap.md` — tabel task dan kartu `FE-PBJ-011` |
| Trace | `PBJ-DEC-099`; `PBJ-PP-API` 1.5 (`finance-corrections`) |
| Dependency | `FE-PBJ-010` 🟡, `BE-PBJ-014` 🟡 (kode di working tree backend) |
| Task mode | `CROSS-REPO` — frontend sebagai target tulis |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `5845f90b` (branch `sukmagpV2`, belum di-commit) |
| Tanggal | 30 November 2026 |
| Status | 🟡 Sebagian — kode selesai dan lint bersih; build dan uji layar tidak dijalankan |

## 1. Keadaan yang ditemukan di awal

Belum ada layar atau service untuk koreksi Keuangan.

## 2. Proses bisnis dari sisi pengguna

1. Petugas Keuangan yang memegang tugas Review Keuangan membuka rincian rencana, lalu menekan **Review Keuangan**.
2. Tabel menampilkan nilai awal (sebelum koreksi pertama), jumlah dan harga sekarang, isian koreksi, alasan, dan
   perkiraan nilai koreksi.
3. Hanya baris yang berubah dikirim. Server menghitung total; galat per baris tampil di bawah baris itu.
4. Setelah tersimpan, halaman dimuat ulang dan riwayat koreksi bertambah. Persetujuan dilanjutkan dari Antrean
   Persetujuan.
5. Pengguna lain membuka halaman yang sama dalam mode baca.

**Contoh:** Kursi Roda 10 @Rp 3.000.000 diubah menjadi 8 @Rp 2.900.000 dengan alasan "harga kontrak 2026" →
perkiraan Rp 23.200.000; setelah tersimpan, kolom Nilai Awal menampilkan "10 × Rp 3.000.000 = Rp 30.000.000".

## 3. Perubahan yang dikerjakan

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/services/corporate/procurement/need-plan-service.js` | `fetchNeedPlanFinanceCorrections`, `submitNeedPlanFinanceCorrection` |
| `src/app/corporate/procurement/planning/need-plans/[slug]/finance-review/page.jsx` | Route anak rincian rencana |
| `src/components/view/corporate/procurement/planning/need-plan-finance-review-view.jsx` | Halaman Review Keuangan |
| `src/components/view/corporate/procurement/planning/need-plan-detail-view.jsx` | Tombol "Review Keuangan" / "Lihat koreksi Keuangan" |

### 3.3 Kepatuhan arsitektur frontend

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Halaman proses | `COMPOSE` | Hero + kartu + tabel baris seperti rincian rencana; bukan modal beruntun |
| Isian | `REUSE` | `BaseInputField`, `BaseTextField` |
| Konfirmasi, toast, alert | `REUSE` | `ConfirmModal`, `ToastStack`, `InformationAlert` |

`UI GATE: PASS` — tanpa komponen `NEW`. Grep warna literal/inline style: 0 temuan.

## 4. State yang ditangani di layar

Loading, galat dengan "Coba lagi", akses ditolak, 404, mode baca, data basi (`PBJ-VAL-090`) dengan "Muat ulang",
galat per baris (`lineNo`), tombol simpan nonaktif tanpa perubahan atau saat menyimpan.

## 5. Endpoint yang dikonsumsi

#### Corporate / Procurement Management / Planning / Need Plan

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/need-plans/{id}` | Rincian dan `canFinanceCorrect` | `ProcurementNeedPlan : Read` |
| `GET` | `/need-plans/{id}/finance-corrections` | Riwayat koreksi | `ProcurementNeedPlan : Read` |
| `POST` | `/need-plans/{id}/finance-corrections` | Simpan koreksi | `ProcurementNeedPlan : FinanceCorrect` |

## 6. Verifikasi

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| `npx eslint` 5 berkas | 0 error, 0 warning | `PASS` |
| `npm run build` | Tidak dijalankan | `NOT RUN` (dilarang task) |
| `MANUAL TEST` | `NOT FEASIBLE` — server dev dilarang dijalankan | `NOT RUN` |
| `AUTOMATED TEST` | `SKIPPED (opsional)` | — |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-78` nilai awal vs koreksi, angka tertutup | Belum terpenuhi (belum diuji layar) | `need-plan-finance-review-view.jsx` |
| Laporan task | Terpenuhi | Berkas ini |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Persetujuan tetap lewat Antrean Persetujuan; halaman ini tidak menggabungkan koreksi dan persetujuan |
| Perubahan sampingan | `NONE` |
| Langkah berikutnya | Uji layar dengan aktor Keuangan yang ditugaskan dan aktor Keuangan lain |
