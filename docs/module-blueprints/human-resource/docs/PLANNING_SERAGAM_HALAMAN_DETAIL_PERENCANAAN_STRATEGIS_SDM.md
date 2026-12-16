# Planning — Penyeragaman Halaman Detail Perencanaan Strategis SDM (mengikuti Detail Departemen)

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Perencanaan Strategis SDM |
| Halaman acuan | Detail Departemen, `/hr/master-data/organization/departments/[id]` |
| Repository terdampak | QuilvianSystemFrontendDev. Backend, database, dan hak akses tidak diubah |
| Permintaan | Mencari dan menyempurnakan halaman detail yang belum mengikuti tampilan baru |
| Status | Disetujui dan diimplementasikan 16 Desember 2026, seluruh keputusan mengikuti rekomendasi (belum di-commit) — lihat bagian 10 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Halaman detail Siklus Kepegawaian sudah diseragamkan pada 15 Desember 2026, lihat [PLANNING_SERAGAM_HALAMAN_DETAIL_SIKLUS_KEPEGAWAIAN.md](PLANNING_SERAGAM_HALAMAN_DETAIL_SIKLUS_KEPEGAWAIAN.md). Perencanaan Strategis SDM belum. Kelima halaman detailnya masih memakai kartu polos (`HrPanel` dan `HrInfoGrid`).

Kerangka baru, `HrDetailPage`, sudah ada di `src/components/features/hr/shared/hr-detail.jsx` dan dipakai ulang di sini.

### 1.1 Peta halaman

Lokasi relatif terhadap `src/components/view/hr/workforce-planning/`.

| Menu | Berkas | Jenis |
| --- | --- | --- |
| Pengajuan Kebutuhan Tenaga | `headcount-request-detail-view.jsx:367` | Rincian, sekaligus formulir buat dan ubah |
| Rencana Tahunan | `manpower-plan-detail-view.jsx:136` | Rincian, sekaligus penyusun draf |
| Formasi Pegawai | `position-formation-detail-view.jsx:192` | Rincian, hanya baca |
| Batch Formasi Awal | `initial-formation-batch-detail-view.jsx:612` | Halaman kerja dua kolom |
| Pengaturan Perencanaan | `workforce-planning-settings-detail-view.jsx:344` | Halaman kerja dua kolom |

Antrean Rekrutmen tidak mempunyai halaman detail. Penautan kursinya memakai jendela.

### 1.2 Temuan

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | "Catatan Perubahan" di Formasi Pegawai selalu "-" karena server tidak menyimpan dan tidak mengirim datanya | `position-formation-detail-view.jsx:205`; `PositionFormationResponse` tidak mempunyai kolom itu | Pengguna mengira catatannya belum diisi |
| T2 | Saat Rencana Tahunan dimuat, judul dan tombol Kembali tidak tampil | `manpower-plan-detail-view.jsx:131` | Layar hanya berisi satu baris pesan |
| T3 | Justifikasi Rencana Tahunan tampil tanpa label | `manpower-plan-detail-view.jsx:136` | Teks muncul tanpa penjelasan |
| T4 | Alasan pengajuan tampil sebagai teks kecil di bawah judul kartu. Unit dan jabatan hanya ada di judul itu | `headcount-request-detail-view.jsx:367` | Data penting tidak ada di daftar data |
| T5 | Di Formasi Pegawai, jumlah kursi, tanggal mulai, dan status masing-masing tampil dua kali | `position-formation-detail-view.jsx:152` dan `:197` | Layar penuh tanpa informasi baru |
| T6 | Di Batch Formasi Awal, status batch tampil dua kali | `initial-formation-batch-detail-view.jsx:612` dan `:928` | Sama seperti T5 |
| T7 | Pengaturan Perencanaan mengirim tanggal **dan** nama pengubah. Batch mengirim tanggal dibuat. Tiga halaman lain tidak mengirim keduanya | `WorkforcePlanningSettingResponse`, `InitialFormationBatchResponse` | Strip tanggal bisa diisi di dua halaman |
| T8 | Daftar pilihan di formulir Pengajuan, kursi, dan Batch akan terpotong kartu baru bila `menuPortal` tidak dinyalakan | `.detailSectionCard` memakai `overflow: hidden` | Harus ditangani saat pemindahan |

### 1.3 Contoh di rumah sakit

Hari ini: Kepala Bagian SDM membuka pengajuan Apoteker untuk Instalasi Farmasi. Unitnya harus dibaca dari judul kartu, dan alasannya muncul sebagai teks kecil tanpa keterangan.

Sesudah: unit, jabatan, golongan, dan tanggal dibutuhkan ada di Informasi Utama. Alasannya berlabel di Informasi Tambahan. Susunannya sama dengan Permintaan Rekrutmen yang dibuat dari pengajuan ini.

---

## 2. Tujuan

Kelima halaman detail memakai kerangka dan gaya yang sama dengan Siklus Kepegawaian dan Detail Departemen. Tombol, izin, perhitungan, dan alur persetujuannya tidak berubah.

---

## 3. Gambaran layar

Gambar usulan dirender dari komponen aslinya dengan data samaran, tanpa menu kiri. Gambar "sekarang" diambil dari uji 26 November dan 3 Desember 2026.

| Halaman | Sekarang | Usulan |
| --- | --- | --- |
| Pengajuan Kebutuhan Tenaga | ![Pengajuan sekarang](mockup/detail-perencanaan-strategis/sekarang-pengajuan.png) | ![Usulan Pengajuan](mockup/detail-perencanaan-strategis/usulan-pengajuan.png) |
| Formasi Pegawai | ![Formasi sekarang](mockup/detail-perencanaan-strategis/sekarang-formasi.png) | ![Usulan Formasi](mockup/detail-perencanaan-strategis/usulan-formasi.png) |
| Batch Formasi Awal | ![Batch sekarang](mockup/detail-perencanaan-strategis/sekarang-batch.png) | ![Usulan Batch](mockup/detail-perencanaan-strategis/usulan-batch.png) |

Ponsel: [Usulan Pengajuan 390 px](mockup/detail-perencanaan-strategis/usulan-ponsel-pengajuan.png). Kondisi sekarang halaman lain: [Rencana Tahunan](mockup/detail-perencanaan-strategis/sekarang-rencana.png) dan [Pengaturan Perencanaan](mockup/detail-perencanaan-strategis/sekarang-pengaturan.png).

### 3.1 Rencana Tahunan

```text
┌ PLN-000004 · Rencana Tahunan · 2027            [Kembali] [Buat Addendum] ┐
│ Informasi Utama ──────────────────────────────── [5 item] [Disetujui]     │
│   Rumah Sakit │ Periode │ Tanggal Acuan │ Diajukan │ Disetujui            │
│ Informasi Tambahan ───────────────────────────────────────── [1 item]     │
│   Justifikasi                                                             │
│ Estimasi Biaya ───────────────────────────────────────────── [1 item]     │
│   Total Biaya │ Koreksi Finance │ Alasan Koreksi                          │
│ Baris Rencana ──────────────────────── [12 item] [+ Tambah Baris]  tabel  │
│ Potret Gap Pengajuan ─────────────────────────────── [1 item]      tabel  │
└───────────────────────────────────────────────────────────────────────────┘
Draf: Informasi Tambahan diganti "Isian Rencana" berisi Tanggal Acuan Gap dan Justifikasi.
```

### 3.2 Pengaturan Perencanaan

```text
┌ Pengaturan Perencanaan · Metropolitan Medical Centre   [Kembali ke Daftar]┐
│ [Tanggal diubah 26 Nov 2026, 12.37 │ Diubah oleh Kepala Bagian SDM]       │
│ Parameter Perencanaan ── [Lengkap]   │ Informasi Pengaturan               │
│   Rumah Sakit                        │   Batas Cuti Panjang Berlaku       │
│   Batas Hari Cuti Panjang            │   Batas Umur Permintaan Berlaku    │
│   Batas Umur Permintaan              │   Alasan Perubahan Terakhir        │
│   Alasan Perubahan                   │ Aksi Pengaturan                    │
│                                      │   [Simpan Pengaturan] [Batal]      │
└───────────────────────────────────────────────────────────────────────────┘
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Cakupan | Lima halaman. Pengajuan, Rencana, dan Formasi diganti penuh. Batch dan Pengaturan tetap dua kolom, kartunya yang diseragamkan | Hanya tiga halaman pertama |
| 2 | Gaya | Mengikuti keputusan Siklus Kepegawaian: status di judul bagian pertama, dua kolom data, data kosong tampil "-", label Indonesia | — |
| 3 | Susunan Formasi Pegawai | Satu kolom. Dokumen Sumber pindah dari panel samping ke bawah Informasi Utama, sehingga tabel Riwayat Versi lebih lebar | Tetap dengan panel samping |
| 4 | Data ganda Formasi Pegawai (T5) | Jumlah kursi dan tanggal berlaku cukup di kartu angka, status cukup di lencana. Kartu "Status Efektif" diganti "Berlaku Sampai" | Biarkan tampil dua kali |
| 5 | Catatan Perubahan (T1) | Dihapus, karena datanya tidak pernah disimpan | Menambah penyimpanannya di backend |
| 6 | Status batch ganda (T6) | Cukup di judul bagian pertama. Panel samping tetap memuat status workflow, tahap, dan penyetuju | Cukup di panel samping, tetapi di ponsel letaknya paling bawah |
| 7 | Batch yang tidak bisa disunting | Nomor SK, catatan, dan berkas tampil sebagai kotak data | Tetap sebagai isian yang dimatikan |
| 8 | Jejak perubahan Pengaturan (T7) | Tanggal dan nama pengubah pindah ke strip di atas, seperti Departemen | Tetap di panel samping |

---

## 5. Isi

Semua halaman memakai data dan endpoint yang sama. Tidak ada endpoint baru.

| No | Halaman | Strip tanggal | Bagian dan isinya | Izin baca |
| ---: | --- | --- | --- | --- |
| 1 | Pengajuan Kebutuhan Tenaga | Tidak ada | Informasi Utama (unit, jabatan, rumah sakit, golongan gaji, jenis, dibutuhkan, total kursi, dan data bersyarat) · Informasi Tambahan (alasan) · Sisa Kursi Formasi · Estimasi Biaya · Kursi (tabel) | `WorkforceHeadcountRequest:Read` |
| 2 | Rencana Tahunan | Tidak ada | Sesuai bagian 3.1. Perbandingan potret gap tetap muncul sesudah tombol Bandingkan ditekan | `WorkforceManpowerPlan:Read` |
| 3 | Formasi Pegawai | Tidak ada | Kartu angka (FTE, versi, berlaku mulai, berlaku sampai) · Informasi Utama (unit, jabatan, rumah sakit) · Dokumen Sumber · Riwayat Versi (tabel) | `WorkforcePositionFormation:Read` |
| 4 | Batch Formasi Awal | Dibuat | Kartu angka · Informasi Dokumen Sumber · Tabel Baris Formasi · Dokumen SK · Riwayat Persetujuan · samping: Status & Persetujuan, Aksi Batch | `WorkforceInitialFormationBatch:Read` |
| 5 | Pengaturan Perencanaan | Diubah, diubah oleh | Sesuai bagian 3.2. Tombol Simpan tetap di panel Aksi, tidak di judul halaman | `WorkforcePlanningSetting:Read` |

### 5.1 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Data sedang dimuat | Judul dan tombol Kembali tetap tampil, isinya "Memuat rincian…" (memperbaiki T2) |
| Gagal memuat | Pesan galat di bawah judul, tombol Kembali tetap ada |
| Akun tanpa izin baca | Pesan akses saja, sama seperti sekarang |
| Biaya tidak boleh dilihat | Estimasi Biaya berisi "Biaya tidak ditampilkan untuk peran Anda", sama seperti sekarang |
| Draf atau dikembalikan | Formulir tampil di dalam kartu baru. Isian, validasi, dan tombolnya tidak berubah |
| Membuat pengajuan atau batch baru | Kerangka yang sama, langsung menampilkan formulir |
| Formasi terjadwal | Pemberitahuan tanggal mulai berlaku tetap tampil di bawah judul |
| Pengaturan diubah orang lain | Peringatan dan tombol Muat Konfigurasi Terbaru tetap tampil |

---

## 6. File yang dibuat dan diubah

Path relatif terhadap QuilvianSystemFrontendDev. Tidak ada berkas aplikasi baru.

| File | Perubahan |
| --- | --- |
| `src/components/view/hr/workforce-planning/headcount-request-detail-view.jsx` | Kerangka, kartu, dan grid baru. Daftar pilihan memakai `menuPortal` |
| `src/components/view/hr/workforce-planning/headcount-seat-editor.jsx` | Dua daftar pilihan memakai `menuPortal` |
| `src/components/view/hr/workforce-planning/manpower-plan-detail-view.jsx` | Sama, ditambah T2 dan T3 |
| `src/components/view/hr/workforce-planning/position-formation-detail-view.jsx` | Sama, ditambah T1 dan T5 |
| `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` | Sama, ditambah T6. Tiga daftar pilihan memakai `menuPortal` |
| `src/components/view/hr/workforce-planning/workforce-planning-settings-detail-view.jsx` | Sama, ditambah T7 |
| `src/components/features/hr/shared/hr-detail.jsx`, `src/utils/hr/hr-detail-utils.js` | Strip tanggal menerima nama pembuat dan pengubah, hanya tampil bila ada |
| `src/style/hr/shared/hr-detail.module.css` | Kotak data menjadi satu kolom di kartu sempit, misalnya panel samping |

Unit test yang disesuaikan:

| File | Alasan |
| --- | --- |
| `tests/unit/hr-detail-components.test.mjs` | Lima halaman masuk daftar yang wajib memakai kerangka baru. Kasus nama pengubah ditambah |
| `tests/unit/workforce-planning-settings.test.mjs` | Mengunci pemakaian `<Hero`. Maksudnya dipertahankan: tombol Simpan tidak boleh ada di judul halaman |
| `tests/unit/workforce-planning-salary-grade-wfp024.test.mjs` | Mengunci `<HrInfoGrid` untuk biaya. Maksudnya dipertahankan: biaya hanya tampil bila `costVisible` |
| `tests/unit/initial-formation-batch-workflow.test.mjs` | Mengunci tulisan "Status Batch" yang dihapus pada keputusan 6. Susunan dua kolom tetap diperiksa |

---

## 7. Urutan pengerjaan

Gambar di bagian 3 menjadi contoh yang disetujui, jadi pengerjaan tidak berhenti di antara fase.

### Fase 1 — Rekaman awal, pondasi, dan Pengajuan

1. Rekam teks, tombol, dan jendela kelima halaman sebelum kode diubah, sebagai pembanding.
2. Tambah nama pengubah pada strip dan aturan satu kolom di kartu sempit, beserta unit test-nya.
3. Pindahkan Pengajuan Kebutuhan Tenaga, termasuk formulir buat dan ubah.

### Fase 2 — Rencana Tahunan dan Formasi Pegawai

### Fase 3 — Batch Formasi Awal dan Pengaturan Perencanaan

### Fase 4 — Testing

Sesuai bagian 8. Masalah yang ditemukan masuk ke Plan & Repair, lalu hasilnya ditulis di bagian 10.

---

## 8. Testing

Uji browser membutuhkan backend menyala di `:7184`. Semua perintah tulis dicegat sehingga database tidak berubah.

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint dan pemeriksa CSS pada berkas yang berubah | Tanpa galat baru |
| 2 | Unit test penuh dibanding sebelum perubahan | Tidak ada test baru yang gagal |
| 3 | `npm run build` | Berhasil |
| 4 | Kesamaan isi sebelum dan sesudah | Yang berbeda hanya butir pada bagian 4 dan 5 |
| 5 | Setiap tombol di lima halaman, untuk status draf, diajukan, dikembalikan, disetujui, dan siap direkrut | Membuka jendela atau halaman yang sama |
| 6 | Formulir: buat pengajuan, ubah kursi, ubah baris rencana, tambah baris batch, impor Excel, simpan pengaturan | Data yang dikirim sama dengan sebelumnya |
| 7 | Daftar pilihan dan kalender di dalam kartu | Terbuka utuh dan bisa dipilih |
| 8 | Peran: Kepala Bagian SDM, Staf SDM, Kepala Unit | Tombol dan biaya yang terlihat sama dengan sebelumnya |
| 9 | Ponsel 390 piksel | Tidak ada halaman yang meluap |
| 10 | Regresi 14 halaman Siklus Kepegawaian | Tampilannya tidak berubah, karena berbagi `hr-detail` |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Antrean Rekrutmen dan semua halaman daftar | Bukan halaman detail |
| Detail Kebutuhan Tenaga Per-shift dan Tenaga Terjadwal | Menunya ada di Penjadwalan & Kehadiran, sebaiknya dikerjakan bersama menu itu |
| Tabel Baris Rencana dan Baris Formasi yang digeser ke samping | Jumlah kolomnya memang banyak. Tetap digeser di dalam kartunya, seperti sekarang |
| Riwayat perubahan rencana pemenuhan kursi | Belum dikirim server, perlu perubahan backend |

---

## 10. Hasil implementasi (16 Desember 2026)

Kelima halaman selesai. Perubahan di QuilvianSystemFrontendDev: 10 berkas aplikasi dan 4 unit test, tanpa berkas baru, belum di-commit. Backend dan database tidak diubah.

### 10.1 Hasil tampilan

[Pengajuan Kebutuhan Tenaga](mockup/detail-perencanaan-strategis/hasil-pengajuan.png) · [Rencana Tahunan](mockup/detail-perencanaan-strategis/hasil-rencana.png) · [Formasi Pegawai](mockup/detail-perencanaan-strategis/hasil-formasi.png) · [Batch Formasi Awal](mockup/detail-perencanaan-strategis/hasil-batch.png) · [Pengaturan Perencanaan](mockup/detail-perencanaan-strategis/hasil-pengaturan.png)

### 10.2 Penyesuaian dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Pesan memuat Rencana Tahunan (T2) | Cukup dengan kerangka baru | Ditambah satu perbaikan: permintaan yang dibatalkan tidak lagi mematikan penanda memuat | Uji menunjukkan pesannya belum tampil |
| Sisa Kursi Formasi | Kalimat perhitungan tetap | Diberi label "Rincian Perhitungan" | Sebelumnya teks tanpa label, sama seperti T3 |
| Akun tanpa izin Batch | Sama seperti sekarang | Hanya pesan akses yang tampil | Sebelumnya juga muncul formulir "Draf" kosong yang menyesatkan |
| Judul bagian di kartu sempit | Tidak disebut | Tombol turun ke baris sendiri bila tidak muat | Tiga tombol pada Tabel Baris Formasi |

### 10.3 Hasil pengujian

Backend `:7184` mati selama pengerjaan. Pengujian memakai salinan backend di port terpisah `:7186` dengan 72 worker latar dilepas, dan dimatikan lagi sesudahnya. Semua perintah tulis dicegat. Status yang tidak ada contohnya dibuat dengan mengubah jawaban server di browser.

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | ESLint, pemeriksa nama yang hilang, dan pemeriksa CSS | 0 temuan |
| 2 | Unit test penuh | 6.430 test, 6.261 lulus. 169 gagal, sama persis dengan sebelum perubahan |
| 3 | `npm run build` | Berhasil |
| 4 | Kesamaan isi, 23 skenario × 4 peran | Yang berbeda hanya butir pada bagian 4, 5, dan 10.2 |
| 5 | Tombol | 141 tombol diklik sebelum perubahan, lalu diulang sesudahnya. Jendela dan halaman tujuannya sama |
| 6 | Formulir: pengajuan baru, baris rencana, baris batch, impor Excel, pengaturan | Pesan wajib isi dan data yang dikirim sama. Susunan data pengajuan dan logika penyimpanannya tidak berubah satu baris pun |
| 7 | Daftar pilihan dan kalender di dalam kartu | Semuanya terbuka utuh dan bisa dipilih |
| 8 | Memuat, gagal, dan ditolak | 12 dari 12 lulus |
| 9 | Ponsel 390 piksel | Tidak ada halaman yang meluap. Tabel lebar digeser di dalam kartunya |
| 10 | Regresi 14 halaman Siklus Kepegawaian, 46 skenario | Sama. Yang berbeda hanya tanggal yang maju sehari |

Satu kesalahan sempat terjadi dan langsung diperbaiki: impor gaya yang masih dipakai tabel ikut terhapus di dua halaman. ESLint proyek tidak memeriksa nama yang hilang, sehingga pemeriksaan itu ditambahkan pada pengujian.

### 10.4 Temuan yang tidak dikerjakan

| Temuan | Keterangan |
| --- | --- |
| Riwayat Persetujuan batch menampilkan kode mentah seperti `MoveNext` dan `Complete` | Sudah ada sebelumnya. Sebaiknya diberi label Indonesia |
| Backend versi terbaru berhenti saat dinyalakan karena tabel `MstWorkflowCategory` belum ada | Milik pekerjaan Kategori Alur Kerja. Migrasinya belum ada di repository. Untuk pengembangan, `Seeders:ContinueOnFailure` bisa dinyalakan |
