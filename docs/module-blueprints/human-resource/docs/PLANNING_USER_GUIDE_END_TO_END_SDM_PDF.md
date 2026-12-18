# Planning — User Guide End-to-End SDM (Perencanaan Strategis SDM s.d. Login & Absensi Karyawan Baru — Format PDF Bergambar)

| Field | Nilai |
| --- | --- |
| Tanggal | 17 Desember 2026 |
| Modul | Sumber Daya Manusia — Dokumentasi Klien (Perencanaan Strategis SDM, Rekrutmen & Seleksi, Onboarding, Penjadwalan Roster, Presensi & Layanan Mandiri) |
| Repository terdampak | `NewQuilvianSystemBackend` (dokumen & aset User Guide; **tanpa perubahan source code backend/frontend**, tanpa migration, tanpa penulisan database) |
| Status | **Selesai (17 Desember 2026)** — PDF bergambar, sumber Markdown, 15 tangkapan layar asli, dan pembaruan indeks `UserGuide/README.md` telah dibuat dan diverifikasi |
| Alur kerja | Analisis → Planning → Implementasi → Testing |

---

## 1. Latar belakang

Saat ini folder [UserGuide/README.md](UserGuide/README.md) hanya memuat 13 panduan sub-modul yang berdiri sendiri, melompat langsung dari `02-workforce-core` ke `06-scheduling-roster`. Belum ada satu dokumen utuh untuk klien yang memandu alur kerja nyata rumah sakit sejak **Perencanaan Strategis SDM** hingga **karyawan baru resmi terdaftar di rumah sakit, login ke aplikasi, dan melakukan absensi harian**.

| Aspek | Kondisi Saat Ini | Dampak ke Presentasi Klien |
| --- | --- | --- |
| Panduan Sub-Modul 03, 04, 05 | Belum tersedia di folder `UserGuide/` | Klien tidak punya pegangan tertulis untuk Perencanaan SDM, Rekrutmen, dan Onboarding |
| Panduan 06 & 07 | Nama menu sidebar masih versi lama (`Operasional HR`); panduan 07 belum mencakup langkah Check-In/Check-Out mandiri pegawai | Menyulitkan klien saat mencocokkan panduan dengan layar aktual |
| Kredensial & aktivasi karyawan baru | Belum terdokumentasi di User Guide (format `wfp-yyyyMMdd-xxxx@quilvian.local`, sandi awal tanggal lahir `ddMMMyyyy`, aktivasi saat Catat Hadir Hari Pertama, wajib ganti sandi, izin GPS/geofence) | Klien bingung bagaimana karyawan baru pertama kali login dan mengapa tombol absen butuh lokasi/roster |
| Format presentasi | Hanya file `.md` mentah tanpa tangkapan layar aplikasi | Kurang siap dibagikan langsung ke manajemen rumah sakit / tim HRD klien |

### 1.1 Contoh di rumah sakit

- **Hari ini:** Saat demo ke klien, presenter harus menjelaskan lisan perpindahan antar 5 modul berbeda sambil membuka beberapa file `.md` yang sebagian sudah usang, dan tidak ada dokumen PDF bergambar yang bisa dibawa pulang klien sebagai panduan UAT.
- **Sesudah:** Klien menerima 1 file **PDF Panduan Pengguna End-to-End SDM** yang rapi (ada sampul, daftar isi, ringkasan pencapaian modul SDM, diagram alur proses, pembagian peran akun, langkah operasional per layar, dan tangkapan layar nyata dari aplikasi Quilvian).

---

## 2. Tujuan

Menyusun dokumen **User Guide End-to-End Modul SDM** dalam format **PDF bergambar** (disertai versi Markdown di repositori) yang menjelaskan pencapaian sistem SDM saat ini serta memandu langkah demi langkah dari **Perencanaan Strategis SDM → Rekrutmen & Seleksi → Onboarding & Aktivasi Pegawai → Penjadwalan Roster → Login & Absensi Karyawan Baru** berbasis akun SDM terdaftar.

---

## 3. Gambaran struktur dokumen PDF

```text
┌───────────────────────────────────────────────────────────────────┐
│  HALAMAN SAMPUL (COVER)                                           │
│  Buku Panduan Pengguna (User Guide) — Modul SDM Quilvian SIMRS    │
│  Alur End-to-End: Perencanaan Strategis SDM s.d. Login & Absensi  │
│  Versi Demo & UAT Klien · Desember 2026                           │
├───────────────────────────────────────────────────────────────────┤
│  BAB 1 — Ringkasan Pencapaian & Kebutuhan SDM yang Sudah Siap     │
│  • Peta 7 Area Kebutuhan SDM Rumah Sakit (siap pakai vs catatan)  │
│  • Diagram Alur Besar (Hire-to-Attendance)                        │
├───────────────────────────────────────────────────────────────────┤
│  BAB 2 — Daftar Akun & Pembagian Peran                            │
│  • 4 Akun SDM Utama (Hartini, Yudha, Endang, Novi)                │
│  • Catatan Jalur Cepat (4 akun) vs Jalur Penuh (7 akun + Dirut,   │
│    Manajer Finance, Petugas Rekrutmen)                            │
├───────────────────────────────────────────────────────────────────┤
│  BAB 3 — Tahap 1: Perencanaan Strategis SDM (+ Screenshot)        │
│  BAB 4 — Tahap 2: Rekrutmen & Seleksi (+ Screenshot)              │
│  BAB 5 — Tahap 3: Onboarding & Aktivasi Pegawai (+ Screenshot)    │
│  BAB 6 — Tahap 4: Penjadwalan Dinas / Roster (+ Screenshot)       │
│  BAB 7 — Tahap 5: Login Karyawan Baru & Absensi (+ Screenshot)    │
│  BAB 8 — Verifikasi Kehadiran oleh HR & Penutup / FAQ Klien       │
└───────────────────────────────────────────────────────────────────┘
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Cakupan skenario akun dalam panduan | **Fokus pada 4 akun SDM Anda** (Hartini, Yudha, Endang, Novi) sebagai alur utama (Jalur Cepat dari pengajuan dalam formasi `T11` + Offer `T13`), **disertai kotak catatan khusus** kapan peran **Manajer Finance** & **Direktur Utama** diperlukan (untuk `T9`/`T10`/`T12`/Offer `T14`) | Memakai 7 akun penuh di setiap langkah (lebih kompleks untuk demo awal) atau membuang catatan Finance/Dirut (berisiko membingungkan klien saat menguji `T10`/`T12`) |
| 2 | Keamanan kata sandi di PDF klien | **Tampilkan tabel akun uji DB Dev** sesuai permintaan Anda, dengan banner penanda jelas *"Khusus Lingkungan Demo / UAT — bukan untuk produksi"* | Menyembunyikan kata sandi di PDF (harus kirim terpisah saat UAT) |
| 3 | Sumber gambar pada PDF | **Tangkapan layar (screenshot) asli** dari aplikasi lokal (`http://localhost:3000`, mode **read-only** tanpa menulis database) login memakai akun Yudha, Hartini, Endang, dan Novi + **diagram alur visual (SVG)** per tahap | Hanya memakai diagram/mockup tanpa screenshot layar asli |
| 4 | Format & lokasi penyimpanan | **PDF siap kirim** (`UserGuide/PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.pdf`) + sumber **Markdown** (`.md`) + pembaruan indeks `UserGuide/README.md` | Hanya PDF tanpa Markdown (sulit diperbarui tim di kemudian hari) |
| 5 | Alat pembuatan PDF | **HTML terstruktur → render Chromium (Playwright `page.pdf()`)** ukuran A4, margin rapi, header/footer nomor halaman, proteksi anti-terpotong pada gambar & tabel | Konversi Markdown polos via CLI (tampilan tabel & gambar sering terpotong) |

---

## 5. Isi dokumen & daftar tangkapan layar

| No | Bab / Tahap | Isi Utama | Tangkapan Layar (Read-Only dari `localhost:3000`) | Akun Pengambil Gambar |
| ---: | --- | --- | --- | --- |
| 1 | **Ringkasan & Peran** | Kebutuhan SDM yang sudah tercapai, batas transparansi, diagram alur besar, tabel 4 akun (+ catatan 3 akun lintas-direktorat) | Dashboard SDM (`/hr/dashboard`) | Hartini |
| 2 | **Tahap 1: Perencanaan Strategis SDM** | Formasi Pegawai, Pengajuan Kebutuhan Tenaga (`T11`/`T12`), Persetujuan, Antrean Rekrutmen | `/hr/workforce-planning/position-formations`, `/hr/workforce-planning/headcount-requests`, `/hr/workforce-planning/recruitment-queue` | Yudha |
| 3 | **Tahap 2: Rekrutmen & Seleksi** | Permintaan Rekrutmen → Lowongan → Pelamar (syarat tanggal lahir & STR) → Seleksi → Wawancara → Offer (`T13`) → MCU | `/hr/recruitment/vacancies`, `/hr/recruitment/candidates`, `/hr/recruitment/offers` | Yudha |
| 4 | **Tahap 3: Onboarding & Aktivasi Pegawai** | Serah Terima Onboarding → Catat Hadir Hari Pertama (otomatis buat `MstEmployee`, salin STR/MCU, aktifkan akun `wfp-...@quilvian.local` & sandi `ddMMMyyyy`) → Pendampingan Klinis → Siap Kerja | `/hr/recruitment/handoffs`, `/hr/lifecycle/onboarding-cases` (+ rincian/tahap onboarding) | Yudha |
| 5 | **Tahap 4: Penjadwalan Dinas (Roster)** | Buat & publikasikan Jadwal Bulanan unit (Instalasi Rawat Inap) agar shift & syarat Check-Out aktif | `/hr/scheduling/roster` | Endang / Yudha |
| 6 | **Tahap 5: Login Karyawan Baru & Absensi** | Login perdana (izin lokasi/GPS), wajib ganti sandi, akses Layanan Mandiri, Absen Masuk (Check-In) & Absen Pulang (Check-Out) | Layar Login, `/self-services` (Ruang Kerja Saya), `/self-services/human-resource/attendance` | Novi (sebagai representasi karyawan baru Perawat Rawat Inap) |
| 7 | **Tahap 6: Monitoring & Persetujuan HR** | Kotak Masuk Persetujuan Terpadu & Rekap Kehadiran Harian | `/hr/workflow/approval-inbox`, `/hr/attendance` | Hartini |

---

## 6. File yang dibuat dan diubah

*Tidak ada perubahan source code aplikasi di `QuilvianSystemFrontendDev` maupun `NewQuilvianSystemBackend`.*

### 6.1 File baru

| File (relatif terhadap `NewQuilvianSystemBackend/`) | Isi |
| --- | --- |
| `docs/module-blueprints/human-resource/docs/PLANNING_USER_GUIDE_END_TO_END_SDM_PDF.md` | Dokumen planning ini |
| `docs/module-blueprints/human-resource/docs/UserGuide/PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.md` | Sumber teks Markdown panduan lengkap (untuk pemeliharaan tim) |
| `docs/module-blueprints/human-resource/docs/UserGuide/PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.pdf` | Dokumen PDF final bergambar siap kirim ke klien |
| `docs/module-blueprints/human-resource/docs/UserGuide/assets/end-to-end-sdm/*.png` | Folder gambar tangkapan layar aplikasi yang disematkan di Markdown & PDF |

*(Skrip sementara untuk mengambil screenshot dan merender PDF disimpan di `QuilvianSystemFrontendDev/test-with-agy/` yang di-gitignore, tidak mengotori repo.)*

### 6.2 File yang diubah

| File (relatif terhadap `NewQuilvianSystemBackend/`) | Perubahan |
| --- | --- |
| `docs/module-blueprints/human-resource/docs/UserGuide/README.md` | Menambahkan tautan ke Panduan End-to-End SDM (Markdown & PDF) di bagian atas indeks |

---

## 7. Urutan pengerjaan

### Fase 1 — Pengambilan tangkapan layar nyata (Read-Only)
1. Menjalankan skrip Playwright Chromium terhadap `http://localhost:3000` (tanpa POST/PUT/DELETE ke database).
2. Login bergantian dengan akun **Hartini**, **Yudha**, **Endang**, dan **Novi** untuk mengambil 12–14 tangkapan layar bersih (lebar desktop 1440×900, bebas toast error, menu sidebar jelas).
3. Memverifikasi setiap gambar terbaca jelas dan tidak berisi error 403/500.

### Fase 2 — Penyusunan konten Markdown & template HTML profesional
1. Menulis konten lengkap berbahasa Indonesia yang mudah dipahami manajemen & staf RS (mengikuti 5 aturan wajib dokumentasi Quilvian).
2. Menyusun diagram alur SVG per tahap, kotak tips/peringatan penting (kredensial otomatis, GPS/geofence, syarat roster, batas 4 akun vs 7 akun), serta contoh skenario nyata Perawat Rawat Inap.

### Fase 3 — Generasi PDF & verifikasi visual
1. Merender HTML ke `PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.pdf` memakai Chromium Playwright (A4, print background aktif, nomor halaman).
2. Memeriksa hasil halaman PDF (jumlah halaman, gambar tidak pecah/terpotong, tabel rapi, teks tidak meluber).
3. Memperbarui `UserGuide/README.md` dan mencatat hasil pada dokumen planning ini.

---

## 8. Testing & verifikasi kualitas dokumen

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | Pengambilan screenshot read-only | Tidak ada perubahan data di database; seluruh gambar menampilkan layar asli tanpa error |
| 2 | Kelengkapan alur | Seluruh 5 tahap (Perencanaan → Rekrutmen → Onboarding → Roster → Login & Absensi) dan 4 akun SDM tercakup runtut |
| 3 | Verifikasi PDF | File `.pdf` terbuka normal, seluruh gambar & diagram SVG tampil tajam, tidak ada tabel/judul yang terpotong canggung antar halaman |
| 4 | Verifikasi tautan Markdown | Tautan di `UserGuide/README.md` dan gambar di `.md` valid |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Perubahan kode frontend/backend atau perbaikan bug aplikasi | Fokus saat ini adalah penyusunan dokumen User Guide klien dari kondisi sistem berjalan |
| Penulisan data simulasi baru ke database dev | Pengambilan gambar dilakukan secara read-only agar data DB dev tetap bersih |
| Pembaruan seluruh 13 panduan sub-modul lama satu per satu | Cukup disatukan dalam Panduan End-to-End klien + pembaruan indeks `UserGuide/README.md` (bisa dilanjutkan terpisah bila dibutuhkan) |

---

## 10. Hasil implementasi (17 Desember 2026)

### 10.1 Penyimpangan dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Pengambilan tangkapan layar | Menjalankan `next dev` | Menjalankan server produksi `.next/standalone` (sudah tersedia) + backend `--no-build` dengan `Seeders:ContinueOnFailure=true`, lalu dimatikan kembali setelah selesai | Menghindari timeout kompilasi dev per rute dan tidak menyentuh skema/data database (tabel baru `MstWorkflowCategory` belum dimigrasi di DB dev) |
| Akun pengambil gambar Roster | Endang / Yudha | Yudha (`yudha.hermawan@rsmmc.local`) | Memastikan daftar roster unit tampil penuh tanpa kendala izin |

### 10.2 Hasil verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| Pengambilan screenshot read-only | **Lulus (15/15 gambar)** — seluruh layar terbuka dengan `apiErrors: []`, tanpa penulisan database |
| Spot-check visual screenshot | **Lulus** — diperiksa langsung (`01-login.png`, `02-dashboard-sdm.png`, `10-onboarding-pegawai.png`, `14-presensi-mandiri.png`), tampilan tajam dan bersih tanpa overlay dev |
| Generasi PDF (`page.pdf()` A4) | **Lulus** — `PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.pdf` (7.256 KB), sampul penuh, diagram SVG, 15 gambar berbingkai, header & footer bernomor halaman |
| Pembaruan indeks & Markdown | **Lulus** — `PANDUAN_END_TO_END_SDM_PERENCANAAN_KE_ABSENSI.md` dan `UserGuide/README.md` tersinkron |
| Pembersihan proses sementara | **Lulus** — server frontend dan backend sementara sudah dimatikan kembali |
