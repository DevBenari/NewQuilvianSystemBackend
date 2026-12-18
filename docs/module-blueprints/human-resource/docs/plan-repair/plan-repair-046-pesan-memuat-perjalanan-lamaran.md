# PLAN-REPAIR-046 — Halaman Pelamar menampilkan galat saat data masih dimuat

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Rekrutmen & Seleksi › Pelamar, `/hr/recruitment/candidates/[id]` |
| Ditemukan saat | Testing untuk penyeragaman halaman detail |
| Planning asal | [PLANNING_SERAGAM_HALAMAN_DETAIL_SIKLUS_KEPEGAWAIAN.md](../PLANNING_SERAGAM_HALAMAN_DETAIL_SIKLUS_KEPEGAWAIAN.md), bagian 10.4 |
| Repository terdampak | QuilvianSystemFrontendDev. Backend tidak diubah |
| Status | Selesai, lulus uji ulang 15 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Panel Panduan Berikutnya menampilkan kotak merah "Data Journey Tidak Tersedia" selama data masih dimuat | P3 | Bedakan "masih dimuat" dari "gagal dimuat" | ✅ |
| M2 | Tab Ringkasan dan Riwayat menulis "Belum ada …" selama data masih dimuat | P4 | Tampilkan pesan sedang memuat | ✅ |
| M3 | Berpindah tab sebelum data selesai dimuat membuat halaman berhenti di Tahap 1, bukan tahap yang sedang aktif | P3 | Tahap baru dicatat di alamat halaman sesudah datanya ada | ✅ |

**Ringkasan: 3 dari 3 perbaikan selesai.**

---

## 2. Rincian masalah

Ketiganya sudah ada sebelum penyeragaman halaman detail. Lokasi relatif terhadap `src/`.

### M1 — Kotak merah saat memuat

- **Gejala:** kotak merah "Data Journey Tidak Tersedia — Data perjalanan lamaran belum berhasil dimuat dari server sehingga tindakan mutasi dinonaktifkan" muncul beberapa saat, lalu hilang sendiri.
- **Penyebab:** `utils/hr/recruitment/recruitment-workspace-utils.js:104` menganggap setiap pelamar yang punya lamaran tetapi datanya belum ada sebagai galat. Fungsi itu tidak diberi tahu bahwa permintaan ke server masih berjalan.
- **Contoh di rumah sakit:** staf rekrutmen membuka halaman pelamar Perawat IGD, melihat kotak merah, lalu melapor ke IT padahal datanya muncul sesaat kemudian.
- **Perbaikan:** halaman menyimpan jawaban server bersama ID lamarannya, sehingga "belum dijawab" bisa dibedakan dari "dijawab tetapi gagal". Selama belum dijawab, panel menulis "Memuat perjalanan lamaran…". Tombol tindakan tetap tidak tampil sampai data ada, sama seperti sekarang.

### M2 — "Belum ada …" saat memuat

- **Gejala:** tab Ringkasan menulis "Belum ada ringkasan lamaran aktif" dan tab Riwayat menulis "Belum ada catatan kronologi untuk lamaran terpilih", lalu berganti menjadi isi sebenarnya.
- **Penyebab:** `components/view/hr/recruitment/candidate-workspace-tabs.jsx:588` dan `:847` hanya memeriksa ada tidaknya data.
- **Perbaikan:** memakai penanda yang sama dengan M1.

### M3 — Tahap tersangkut di Pendaftaran

- **Gejala:** menekan tab Lamaran sebelum data selesai dimuat mengubah alamat menjadi `stage=registration`. Sesudah data datang, halaman menampilkan Tahap 1 Pendaftaran, bukan tahap aktif.
- **Penyebab:** `components/view/hr/recruitment/candidate-detail-screening-view.jsx`, `handleSelectTab`, menulis tahap bawaan ke alamat walaupun daftar tahap masih kosong.
- **Perbaikan:** selama data belum ada, tahap di alamat dibiarkan apa adanya.

### Berkas

| Berkas | Perubahan |
| --- | --- |
| `utils/hr/recruitment/recruitment-workspace-utils.js` | `resolveWorkspaceNextGuide` menerima `journeyPending` |
| `components/view/hr/recruitment/candidate-detail-screening-view.jsx` | Penanda `journeyPending`, dan M3 |
| `components/view/hr/recruitment/candidate-workspace-tabs.jsx` | Pesan memuat di panel samping, Ringkasan, dan Riwayat |
| `tests/unit/recruitment-workspace-utils.test.mjs` | Kasus memuat dan kasus gagal |

---

## 3. Sebelum → sesudah

```text
Selama memuat, sebelum                 Selama memuat, sesudah
Panduan Berikutnya                     Panduan Berikutnya
Status kandidat: Diterima              Status kandidat: Diterima
┌ merah ──────────────────────────┐    Memuat perjalanan lamaran…
│ Data Journey Tidak Tersedia …   │
└─────────────────────────────────┘
```

Bila server benar-benar gagal menjawab, kotak merah dan tombol Coba Lagi tetap tampil.

---

## 4. Uji ulang

Uji browser memperlambat jawaban server 4 detik supaya masa memuat terlihat jelas, dan memalsukan jawaban 500 untuk menguji kegagalan. Skrip yang sama dijalankan sebelum dan sesudah perbaikan. Tidak ada perintah tulis yang terkirim.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | M1–M3 pada kode lama | Masalah tertangkap | 7 dari 15 uji gagal |
| 2 | M1–M3 sesudah perbaikan, 1362 piksel dan 390 piksel | PASS | 15/15 di kedua lebar |
| 3 | Server benar-benar gagal | Kotak merah dan tombol Coba Lagi tetap tampil | PASS. Coba Lagi kembali ke pesan memuat, lalu data tampil |
| 4 | Tahap yang dipilih pengguna | Tetap diingat saat pindah tab | PASS |
| 5 | Interaksi lain di halaman Pelamar | Enam tahap, lima tab, Tampilkan NIK berfungsi | PASS. Perpindahan tab 25/25, paling lama 0,26 detik |
| 6 | ESLint dan pemeriksa CSS | Tanpa temuan baru | 0 temuan |
| 7 | Unit test penuh dibanding sebelum perubahan | Tidak ada regresi | 6.410 test, 6.246 lulus. 164 gagal, sama persis dengan sebelumnya |
| 8 | `npm run build` | Berhasil | Berhasil |
