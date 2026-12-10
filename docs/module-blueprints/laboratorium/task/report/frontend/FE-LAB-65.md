# Laporan Perubahan Frontend — `FE-LAB-65`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-65` |
| Judul | Halaman laporan PA: keadaan, pengesahan, Validasi, Rilis, *Kembalikan ke penulis* |
| Slice | `S4e` validasi dan rilis Patologi Anatomi — gelombang `MVP-19d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-19`* — `FE-LAB-65` |
| Trace | `FR-24.1`..`FR-24.4`, `FR-24.9`; `F22-1`, `F22-2`, `F22-5`; `LAB-DEC-319`, `320` |
| Contract version | `LAB-API-v1` **`r52`** 47.2–47.3; `VAL-181`..`VAL-187` — **`approved` 2026-12-10** |
| Wewenang UI | `DEV_DISCRETION`: letak kartu *Pengesahan Laporan*, kata pemberitahuan sukses. **Dipatuhi persis:** tombol menurut keadaan × izin (`F22-1`), Rilis nonaktif **beralasan sebagai teks** bagi penulis/pemvalidasi (`F22-2`), satu konfirmasi tanpa alasan untuk Validasi/Rilis (`VAL-184`), alasan dari daftar untuk *Kembalikan* |
| Dependency | `BE-LAB-109` — selesai di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `ca4d2335e` (branch `YogaV2`) + working tree |
| Commit backend rujukan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — uji unit 9/9 baru (berkas fe65), E2E **4/4** untuk task ini (spec 6/6) terhadap API tiruan `r52`, kontrol mutasi tertangkap, lint 0 error, build produksi lulus; UAT dua akun Sp.PA asli di layar devYoga lulus 2026-12-10 (bagian 4) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `lab-pathology-report-constants.jsx` | Alamat `validate`/`release`/`return`; teks pengesahan (judul, baris *Ditulis/Divalidasi/Dirilis oleh*, konfirmasi, alasan Rilis nonaktif, pemberitahuan terkunci); `LAB_PATHOLOGY_SIGN_OFF_PERMISSION` |
| `lab-pathology-report.service.js` | `validateLabPathologyReport`, `releaseLabPathologyReport` (badan `{}`), `returnLabPathologyReport` |
| `lab-pathology-report-rules.js` | `readReportResultStatus` (`resultStatus` server, cadangan dari waktu), `readReportSignOffLines`, `readReportSignOffActions` (perbandingan pengguna tanpa beda huruf) |
| `lab-pathology-report-slice.jsx` | Thunk validasi/rilis/kembalikan; `actionErrorStatus` |
| `use-lab-pathology-report.jsx` | Izin jabatan ketat (`loaded && allowed`), `currentUserId`, konfirmasi, panel kembalikan (alasan koreksi aktif), `409` memuat ulang laporan |
| `lab-result-v1-layout.jsx` | `LabResultV1ActionBar` menerima `extraActions` |
| `lab-pathology-report-view.jsx` | Kartu *Pengesahan Laporan* (lencana keadaan, baris penanda tangan, alasan Rilis nonaktif sebagai `role="note"`, panel kembalikan); tombol di bilah aksi; `ConfirmModal`; `503` → kalimat kontrak; *Buka Kembali* hanya pada *Menunggu Validasi*; tulisan lama *belum tersedia* dicabut |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `tests/unit/lab-pathology-report-fe65-rules.test.mjs` | 9/9; bersama fe42 24/24. Kontrol mutasi unit (pemeriksaan pemvalidasi dicabut) → 1 gagal |
| E2E `tests/e2e/lab-pathology-sign-off.spec.mjs` (dev 3711, API tiruan `r52`) | (1) *Menunggu Validasi*: hanya Validasi + Buka Kembali; penulis memvalidasi sendiri; dialog tanpa isian; badan `{}`; sesudahnya *Tervalidasi*, baris pemvalidasi + jabatan, Rilis nonaktif dengan teks `F22-2`. (2) Tervalidasi orang lain: Rilis aktif → *Dirilis*, nol tombol tersisa. (3) Pemvalidasi sendiri: Rilis nonaktif; Kembalikan tanpa alasan → pesan, nol permintaan; dengan alasan → badan `{correctionReasonId, note: null}`, kembali *Draft*. (4) `409` memuat ulang laporan; `503` kalimat kontrak, pesan teknis tidak tampil; tanpa izin nol tombol |
| Kontrol mutasi E2E | Alasan Rilis nonaktif dicabut → uji (1) dan (3) gagal; dipulihkan (`cmp` identik), 6/6 |
| Regresi | `lab-patient-result`, `lab-result-entry`, `lab-patient-delivery` 24/24 |
| Lint | 0 error; 1 peringatan lama (`Date.now` di `baruSaja`, sudah ada sebelum task) |
| Build | `npm run build` lulus |

## 3. Sisa

- ~~UAT `T-S4E-*` dengan dua akun Sp.PA (`MVP-19e` no. 6).~~ Dijalankan 2026-12-10 — bagian 4.

## 4. UAT devYoga 2026-12-10

Dijalankan di layar asli devYoga 2026-12-10 pada `LAB-RSMMC-000009` dengan akun asli dr. Citra Maharani, Sp.PA dan dr. Rina Kusuma, Sp.PA (`backend-roadmap.md` 6ay.6), lewat peramban (Playwright, login di layar, sandi tidak dicatat). Diamati di halaman laporan PA:

| Langkah | Teramati |
|---|---|
| Menunggu Validasi (penulis Vina) | *Buka Kembali* dan *Validasi* tampil; *Rilis*/*Kembalikan* tidak |
| dr. Citra *Buka Kembali* | Dialog meminta alasan; sesudah konfirmasi keadaan Draft, *Selesaikan* tampil |
| dr. Citra *Selesaikan* → *Validasi* | Satu konfirmasi tanpa isian; keadaan *Tervalidasi*; baris *Divalidasi oleh* memuat jabatan *Dokter Spesialis Patologi Anatomi*; pesan "Laporan divalidasi. Laporan ini belum dirilis."; *Buka Kembali* hilang |
| dr. Citra sesudah validasi | *Rilis* tampil **nonaktif** dengan catatan "Rilis harus oleh Sp.PA lain — Anda menulis atau memvalidasi laporan ini." |
| dr. Rina membuka laporan tervalidasi | *Rilis* aktif; *Kembalikan ke penulis* membuka panel beralasan — daftar alasan dari server (*Sampel tertukar*, *Salah ketik hasil*) |
| dr. Rina *Kembalikan ke penulis* | Pesan "Laporan dikembalikan kepada penulisnya."; keadaan Draft |
| dr. Rina *Rilis* (sesudah validasi ulang dr. Citra) | Konfirmasi rilis; keadaan *Dirilis*; tiga baris pelaku (ditulis, divalidasi, dirilis + jabatan); pesan "Laporan dirilis dan tercatat pada rekam medis pasien."; seluruh tombol pengesahan hilang |

Setiap tindakan layar menghasilkan `200` dari server asli; penolakan `422`/`403` lewat API dicatat di `backend-roadmap.md` 6ay.6.
