# Planning — Penyeragaman Halaman Detail Siklus Kepegawaian (mengikuti Detail Departemen)

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian |
| Halaman acuan | Detail Departemen, `/hr/master-data/organization/departments/[id]` |
| Repository terdampak | QuilvianSystemFrontendDev. Backend, database, dan hak akses tidak diubah |
| Permintaan | Halaman detail yang masih polos disamakan dengan tampilan Detail Departemen dan memakai base component |
| Status | Disetujui dan diimplementasikan 15 Desember 2026, seluruh keputusan mengikuti rekomendasi (belum di-commit) — lihat bagian 10 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Siklus Kepegawaian mempunyai 16 halaman detail. Sepuluh di antaranya hanya menampilkan teks berjajar di satu kartu putih, empat tampil campuran, dan dua sudah baik. Keenam belasnya sudah dibuka dengan akun Kepala Bagian SDM pada 15 Desember 2026, kecuali Onboarding Pegawai yang sudah diuji terpisah di hari yang sama.

Penyebabnya satu: halaman polos memakai komponen `HrPanel` dan `HrInfoGrid`, sedangkan Detail Departemen memakai base component `BaseDetailView`.

| Sekarang | Acuan |
| --- | --- |
| ![Permintaan sekarang](mockup/detail-siklus-kepegawaian/sekarang-permintaan.png) | Detail Departemen: bingkai bergradasi, strip tanggal, judul bagian bergaris dengan jumlah item, tiap data dalam kotak, dua kolom |

### 1.1 Peta halaman

Lokasi relatif terhadap `src/components/`.

| Kelompok | Halaman | Berkas |
| --- | --- | --- |
| A. Polos (10) | Permintaan Rekrutmen | `view/hr/recruitment/requisition-detail-view.jsx:117` |
| | Lowongan Kerja | `view/hr/recruitment/vacancy-detail-view.jsx:170` |
| | Surat Penawaran | `view/hr/recruitment/job-offer-detail-view.jsx:217` |
| | MCU Pra-Kerja | `view/hr/recruitment/mcu-detail-view.jsx:209` |
| | Talent Pool | `view/hr/recruitment/talent-pool-detail-view.jsx:78` |
| | Pendampingan Klinis | `view/hr/lifecycle/clinical-preceptorship-detail-view.jsx:13` |
| | Template Onboarding | `view/hr/lifecycle/onboarding-template-detail-view.jsx:203` |
| | Perjanjian Kerja | `view/hr/lifecycle/employment-contract-detail-view.jsx:288` |
| | Masa Percobaan | `view/hr/lifecycle/probation-detail-view.jsx:193` |
| | Batch Data Awal Kontrak | `view/hr/lifecycle/initial-contract-batch-detail-view.jsx:12` |
| B. Halaman kerja, setengah polos (4) | Pelamar | `view/hr/recruitment/candidate-workspace-tabs.jsx:631` |
| | Seleksi Administrasi | `view/hr/recruitment/screening-detail-view.jsx:230` |
| | Wawancara HR dan Asesmen Klinis | `features/hr/recruitment/CandidateEvaluationWorkspace.jsx:350` (satu komponen untuk dua halaman) |
| C. Sudah baik (2) | Surat Keputusan | `view/hr/workforce-core/personnel-action-order-detail-view.jsx` |
| | Onboarding Pegawai | `view/hr/lifecycle/onboarding-case-detail-view.jsx` |

### 1.2 Temuan yang memengaruhi rancangan

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Catatan Permintaan dan deskripsi Lowongan tampil tanpa label | `requisition-detail-view.jsx:128`, `vacancy-detail-view.jsx:180` | Tulisan "Uji 1215" muncul tanpa penjelasan |
| T2 | `HrPanel`/`HrInfoGrid` dipakai 164 berkas, termasuk modul lain dan jendela modal | Pencarian di `src/` | Tidak boleh diubah langsung |
| T3 | `BaseDetailCard` menebak kelompok data dari labelnya. Label berakhiran "id" dianggap ID lalu disembunyikan, data kosong dibuang, dan label "dibuat" ditarik ke strip tanggal | `features/base-features/base-detail-card.jsx`, fungsi `sanitizeRows` dan `splitAuditRows`; sudah dijalankan dengan data contoh | Baris "Valid" di Batch Kontrak akan hilang bila halaman dipindah begitu saja |
| T4 | Akibat T3, "Tanggal Dibuat" tidak pernah tampil di Surat Keputusan | `personnel-action-order-detail-view.jsx:206`, dikonfirmasi pada SK-RSMMC-20261215-0001 | Data hilang tanpa pemberitahuan |
| T5 | `BaseDetailSection` belum punya tempat untuk tombol | `features/base-features/base-detail-section.jsx` | Tombol "Tarik Usulan" dan "Tambah Butir" tidak punya tempat di judul bagian |
| T6 | Kartu bagian memakai `overflow: hidden` | `style/components/features/base-features/base-detail.module.css`, `.detailSectionCard` | Daftar pilihan di dalam kartu bisa terpotong. `BaseSelectField` sudah punya opsi `menuPortal` untuk ini |
| T7 | Wawancara dan Asesmen Klinis menampilkan kode mentah, contohnya `HandoffCompletedPendingOnboarding` | `CandidateEvaluationWorkspace.jsx:382` | Pengguna SDM tidak memahami artinya |
| T8 | Server mengirim tanggal dibuat/diubah untuk halaman rekrutmen tanpa nama orangnya, dan tidak mengirim keduanya untuk lima halaman onboarding dan kontrak di kelompok A | Jawaban server 15 Desember 2026 | Strip tanggal hanya bisa diisi sebagian |

### 1.3 Contoh di rumah sakit

Hari ini: staf SDM membuka JRQ-000005 untuk memastikan unit dan jumlah kursi sebelum membuat lowongan Perawat IGD. Enam data berjajar dengan jarak yang sama, dan "Uji 1215" muncul di bawahnya tanpa keterangan.

Sesudah: ia membuka halaman yang sama dan melihat susunan yang sudah dikenalnya dari menu Departemen. Kursi di atas, tanggal di strip, data pokok di Informasi Utama, dan catatan berlabel di Informasi Tambahan. Kontrak, MCU, dan penawaran memakai susunan yang sama.

---

## 2. Tujuan

Keempat belas halaman kelompok A dan B memakai base component dan gaya yang sama dengan Detail Departemen. Data, tombol, izin, dan alur kerjanya tidak berubah.

---

## 3. Gambaran layar

Gambar usulan dibuat di browser dengan gaya asli halaman Departemen dan data uji yang nyata. Menu kiri pada gambar masih menyorot Departemen karena halaman itulah yang dipakai sebagai cetakan.

### 3.1 Permintaan Rekrutmen

![Usulan Permintaan](mockup/detail-siklus-kepegawaian/usulan-permintaan.png)

### 3.2 Perjanjian Kerja

| Sekarang | Usulan |
| --- | --- |
| ![Kontrak sekarang](mockup/detail-siklus-kepegawaian/sekarang-kontrak.png) | ![Usulan Kontrak](mockup/detail-siklus-kepegawaian/usulan-kontrak.png) |

### 3.3 Ponsel 390 px

[Usulan Permintaan di ponsel](mockup/detail-siklus-kepegawaian/usulan-ponsel-permintaan.png)

### 3.4 Susunan baku

```text
┌ bingkai bergradasi ───────────────────────────────────────────┐
│ [Judul hijau: eyebrow, judul, keterangan]   [tombol tindakan] │
│ [Kartu angka]                  hanya Permintaan dan Penawaran │
│ [Tanggal dibuat │ Tanggal diubah]       hanya bila ada datanya │
│ Informasi Utama ─────────────────────── [5 item] [Disetujui]  │
│   ┌ label ────────┐ ┌ label ────────┐                         │
│   │ nilai         │ │ nilai         │                         │
│   └───────────────┘ └───────────────┘                         │
│ Informasi Tambahan ──────────────────────────────── [1 item]  │
│ Bagian lain: tabel, formulir, atau keputusan                  │
└───────────────────────────────────────────────────────────────┘
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Cakupan | 14 halaman: 10 polos diganti penuh, 4 halaman kerja diseragamkan kartunya saja | Hanya 10 halaman polos |
| 2 | Letak status | Lencana tetap di kanan atas judul bagian pertama, seperti sekarang, sehingga langsung terlihat | Menjadi kotak di Informasi Tambahan seperti Departemen, tetapi posisinya di bawah |
| 3 | Strip tanggal | Hanya kolom yang ada datanya. Halaman onboarding dan kontrak tanpa strip | Empat kolom persis Departemen dengan tanda "-" pada nama, atau menambah nama pembuat di backend |
| 4 | Kolom data | Dua kolom seperti Departemen. Bila jumlahnya ganjil, kotak terakhir memenuhi baris | Tiga kolom supaya halaman lebih pendek |
| 5 | Data kosong | Tetap tampil dengan tanda "-" supaya kekurangannya terlihat | Disembunyikan seperti di Departemen |
| 6 | Label | Tetap bahasa Indonesia. Label Inggris di Departemen tidak ditiru | — |
| 7 | Cara memasang | Satu pembungkus khusus SDM di atas `BaseDetailView` dan `BaseDetailSection`, sehingga masalah T3 tidak terulang | Memakai `BaseDetailCard` langsung dan menjaga tiap label satu per satu |
| 8 | Kode tahap mentah (T7) | Diberi label Indonesia. Kode yang belum dikenal tidak ditampilkan | Biarkan |

Konsekuensi keputusan 4: halaman menjadi lebih panjang. Pada contoh di layar 1362 px, Permintaan naik dari 931 ke 1.167 px dan Perjanjian Kerja dari 931 ke 1.380 px.

---

## 5. Isi

Semua halaman tetap memakai data dan endpoint yang sama. Tidak ada endpoint baru.

### 5.1 Kelompok A

| No | Halaman | Strip tanggal | Bagian dan isinya | Izin baca |
| ---: | --- | --- | --- | --- |
| 1 | Permintaan Rekrutmen | Dibuat, diubah | Informasi Utama (nomor, headcount, jabatan, unit, rumah sakit) · Informasi Tambahan (catatan) | `JobRequisition:Read` |
| 2 | Lowongan Kerja | Dibuat, diubah | Informasi Utama (nomor, jenis, kuota, tayang, tutup) · Informasi Tambahan (deskripsi) · Pelamar (tab dan tabel) | `JobVacancy:Read` |
| 3 | Surat Penawaran | Dibuat, diubah | Ketentuan Penawaran (6 data) · Riwayat Persetujuan (tabel) | `JobOffer:Read` |
| 4 | MCU Pra-Kerja | Dibuat | Informasi Rujukan (8 data) · Kesimpulan & Dokumen (catatan dokter, sertifikat, penyesuaian kerja) · Konfirmasi Penyesuaian · Pencatatan Hasil | `OccupationalHealthClearance:Read` |
| 5 | Talent Pool | Dibuat, menggantikan "Dicatat Pada" | Informasi Utama (kandidat, NIK tersamar, lowongan asal, peringkat, skor, masa retensi) · Informasi Tambahan (ringkasan kualifikasi) | `TalentPool:Read` |
| 6 | Pendampingan Klinis | Tidak ada | Data Pendampingan (4 data) · Informasi Tambahan (catatan asesmen, berkas bukti; hanya bila ada) · Riwayat Preceptor (tabel) | `WorkforcePreceptorship:Read` |
| 7 | Template Onboarding | Tidak ada | Informasi Template (lapis, unit, formulir) · Butir Checklist (tabel, tombol Tambah Butir) | `WorkforceOnboardingTemplate:Read` |
| 8 | Perjanjian Kerja | Tidak ada | Data Kontrak (sampai 10 data) · Batas PKWT · Keputusan Terakhir (tombol tetap di judul bagian) | `WorkforceEmploymentContract:Read` |
| 9 | Masa Percobaan | Tidak ada | Data Masa Percobaan · Riwayat Penilaian (tabel) | `WorkforceProbation:Read` |
| 10 | Batch Data Awal Kontrak | Tidak ada | Ringkasan Batch (6 data) · Baris Kontrak (tabel) | `WorkforceInitialContractBatch:Read` |

Di Perjanjian Kerja, kotak "Dasar Hukum" dihapus karena nama undang-undangnya sudah tertulis pada keterangan bagian Batas PKWT. Itu satu-satunya data yang dihapus.

### 5.2 Kelompok B

Panel samping, jalur tahap, tab, dan urutan kerjanya tetap.

| No | Halaman | Yang diseragamkan | Izin baca |
| ---: | --- | --- | --- |
| 11 | Pelamar | Bingkai halaman; kartu Biodata, Daftar Lamaran, dan Dokumen; data di dalam tiap tahap lamaran | `Candidate:Read` |
| 12 | Seleksi Administrasi | Bingkai halaman; Checklist Dokumen, Kesesuaian Kualifikasi & Catatan, dan Audit Keputusan menjadi tiga bagian | `CandidateScreening:Read` |
| 13–14 | Wawancara HR dan Asesmen Klinis | Bingkai halaman; kartu identitas, Sesi, dan Indikator Penilaian; label tahap (T7) | `CandidateEvaluation:Read` |

### 5.3 Kelompok C

| Halaman | Yang diubah |
| --- | --- |
| Surat Keputusan | Hanya T4: label "Tanggal Dibuat" menjadi "Tanggal Dicatat" supaya kotaknya tampil |
| Onboarding Pegawai | Tidak diubah. Desainnya disetujui 15 Desember 2026, lihat [PLANNING_TAMPILAN_RINGKAS_ONBOARDING_PEGAWAI.md](PLANNING_TAMPILAN_RINGKAS_ONBOARDING_PEGAWAI.md) |

### 5.4 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Akun tanpa izin baca | Pesan akses terbatas saja. Tulisan "Data tidak ditemukan" tidak ikut muncul |
| Data sedang dimuat | Satu kartu bertulisan "Memuat rincian…" |
| Gagal memuat | Pesan galat di bawah judul, tombol Kembali tetap ada |
| Nilai kosong | Tampil "-" |
| Data yang memang bersyarat, misalnya Catatan Asesmen | Tetap hanya muncul bila ada, seperti sekarang |
| MCU dibuka akun tanpa hak medis | Catatan dokter dan sertifikat tetap dirahasiakan seperti sekarang |

---

## 6. File yang dibuat dan diubah

Path relatif terhadap QuilvianSystemFrontendDev.

### 6.1 File baru

| File | Isi |
| --- | --- |
| `src/components/features/hr/shared/hr-detail.jsx` | `HrDetailPage` (pembungkus `BaseDetailView`: judul, izin, pemuatan, kartu angka, strip tanggal), `HrDetailSection` (pembungkus `BaseDetailSection`: jumlah item, lencana, tombol), `HrDetailGrid` (kotak label-nilai). Bentuk `items` sama dengan `HrInfoGrid` sehingga pemindahan tiap halaman kecil |
| `src/utils/hr/hr-detail-utils.js` | Aturan item yang tampil, lebar kotak, dan strip tanggal |
| `src/style/hr/shared/hr-detail.module.css` | Strip satu atau dua kolom, jarak kartu angka, dan kotak terakhir penuh. Warna dan bentuk kotak memakai `base-detail.module.css` |
| `tests/unit/hr-detail-components.test.mjs` | Data kosong tampil "-", label "Valid" dan "Tanggal Dibuat" tidak hilang, jumlah item benar, dan 14 halaman tidak lagi memakai `HrPanel`/`HrInfoGrid` sebagai kartu halaman |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `src/components/features/base-features/base-detail-section.jsx` | Tambah properti opsional `actions` di judul. Tanpa properti itu, hasilnya sama persis dengan sekarang |
| `src/style/components/features/base-features/base-detail-section.module.css` | Gaya wadah `actions`, termasuk turun baris di ponsel |
| 10 berkas kelompok A pada bagian 1.1 | Kerangka halaman, kartu, dan grid memakai komponen baru |
| `src/components/view/hr/recruitment/candidate-detail-screening-view.jsx`, `candidate-workspace-tabs.jsx`, `candidate-journey-stage-details.jsx` | Halaman Pelamar |
| `src/components/view/hr/recruitment/screening-detail-view.jsx` | Seleksi Administrasi |
| `src/components/features/hr/recruitment/CandidateEvaluationWorkspace.jsx`, `view/hr/recruitment/candidate-hr-evaluation-view.jsx`, `candidate-clinical-exam-view.jsx` | Wawancara HR dan Asesmen Klinis |
| `src/lib/constants/hr/recruitment/recruitment-constants.js` | Label Indonesia untuk 19 kode status tahap |
| `src/components/view/hr/workforce-core/personnel-action-order-detail-view.jsx` | Satu baris untuk T4 |

`HrPanel`, `HrInfoGrid`, `BaseDetailCard`, dan `BaseDetailView` tidak diubah. Jendela modal di dalam halaman-halaman ini tetap memakai `HrInfoGrid`.

---

## 7. Urutan pengerjaan

Gambar di bagian 3 menjadi contoh yang disetujui, jadi pengerjaan tidak berhenti di antara fase.

### Fase 1 — Pondasi dan halaman contoh

1. Tambah `actions` pada `BaseDetailSection`.
2. Buat `hr-detail.jsx`, gayanya, dan unit test-nya.
3. Pindahkan Permintaan Rekrutmen, lalu bandingkan dengan gambar usulan di browser.

### Fase 2 — Rekrutmen

Lowongan, Surat Penawaran, MCU, dan Talent Pool. Daftar pilihan pada formulir MCU memakai `menuPortal` (T6).

### Fase 3 — Onboarding dan kontrak

Pendampingan Klinis, Template Onboarding, Perjanjian Kerja, Masa Percobaan, dan Batch Data Awal Kontrak.

### Fase 4 — Halaman kerja dan perbaikan kecil

Pelamar, Seleksi Administrasi, Wawancara HR, Asesmen Klinis, label tahap (T7), dan Surat Keputusan (T4). Daftar pilihan Lamaran dan Penilaian Klinis STR memakai `menuPortal`.

### Fase 5 — Testing

Sesuai bagian 8. Masalah yang ditemukan masuk ke Plan & Repair, lalu hasilnya ditulis di bagian 10.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint dan pemeriksa CSS pada berkas yang berubah | Tanpa galat baru dibanding HEAD |
| 2 | Unit test penuh dibanding HEAD | Tidak ada test baru yang gagal. `lifecycle-approval-wiring` (membaca isi Perjanjian Kerja, Masa Percobaan, Batch) dan `workforce-core-target-state` (membaca isi Surat Keputusan) tetap lulus |
| 3 | `npm run build` | Berhasil |
| 4 | Kesamaan isi | Teks tiap halaman dibandingkan sebelum dan sesudah. Yang berbeda hanya butir di bagian 5 |
| 5 | Tombol dan jendela | Setiap tombol di 14 halaman membuka jendela yang sama. Perintah tulis dicegat sehingga database tidak berubah |
| 6 | Daftar pilihan dan kalender di dalam kartu | Terbuka utuh di formulir MCU, pilihan Lamaran, dan Penilaian Klinis STR |
| 7 | Izin | Kepala Bagian SDM, Staf SDM, dan Kepala Unit melihat tombol yang sama dengan sebelumnya. Akun tanpa izin mendapat satu pesan saja |
| 8 | Ponsel 390 px | Tidak ada geser ke samping pada halaman, tombol tidak terpotong |
| 9 | Regresi komponen bersama | Detail Departemen, Surat Keputusan, Employee 360, serta satu contoh masing-masing dari layanan kesehatan dan aset tampil sama. `BaseDetailSection` dipakai 71 berkas |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Nama pembuat dan pengubah data | Perlu perubahan backend (keputusan 3) |
| Halaman daftar, formulir tambah/ubah, dan rincian yang berbentuk jendela | Bukan halaman detail |
| Exit Clearance Karyawan (`/hr/exit-clearance/[id]`) | Milik menu Hubungan Industrial |
| Label Inggris di Detail Departemen | Milik Master Data; gayanya ditiru, labelnya tidak |
| Perilaku `BaseDetailCard` pada T3 | Dipakai banyak modul. Halaman SDM menghindarinya lewat pembungkus sendiri |

---

## 10. Hasil implementasi (15 Desember 2026)

Keempat belas halaman selesai. Perubahan di QuilvianSystemFrontendDev: 22 berkas diubah dan 4 berkas baru, belum di-commit. Backend dan database tidak disentuh.

### 10.1 Hasil tampilan

| Halaman | Gambar |
| --- | --- |
| Permintaan Rekrutmen | [lihat](mockup/detail-siklus-kepegawaian/hasil-permintaan.png) |
| Surat Penawaran | [lihat](mockup/detail-siklus-kepegawaian/hasil-penawaran.png) |
| Perjanjian Kerja | [lihat](mockup/detail-siklus-kepegawaian/hasil-kontrak.png) |
| Pelamar | [lihat](mockup/detail-siklus-kepegawaian/hasil-pelamar.png) |
| Wawancara HR | [lihat](mockup/detail-siklus-kepegawaian/hasil-wawancara.png) |

### 10.2 Penyesuaian dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Berkas pembantu | Tiga berkas baru | Empat, ditambah `src/utils/hr/hr-detail-utils.js` | Aturan kotak dan strip tanggal bisa diuji tanpa menggambar halaman |
| Kartu angka Surat Penawaran | Tidak diubah | Judul diletakkan di atas nilainya | Judulnya terjepit menjadi beberapa baris |
| Panel samping halaman kerja | Tetap | Isi tetap, kartunya ikut gaya baru | Kartu lama terlihat berbeda sendiri |
| Tab halaman Pelamar | Tetap | Menjadi kartu tersendiri di atas isinya | Sebelumnya kartu bertumpuk di dalam kartu |
| Tabel Butir Checklist | Tidak diubah | Lebar minimum kolom Butir 220 menjadi 170 piksel | Kolom Aksi terpotong 47 piksel di layar 1362 piksel |
| Ponsel | Tidak disebut | Jumlah item disembunyikan bila berebut tempat dengan lencana, dan celah kosong 80 piksel di bawah tabel dihilangkan | Judul bagian lebih ringkas |

### 10.3 Hasil pengujian

Uji browser memakai data uji di database dev. Semua perintah tulis dicegat, sehingga tidak ada data yang berubah. Status yang tidak ada contohnya, misalnya draf atau dikembalikan, dibuat dengan mengubah jawaban server di browser.

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | ESLint | 0 galat, tidak ada peringatan jenis baru |
| 2 | Pemeriksa CSS proyek | 0 temuan |
| 3 | Unit test penuh | 6.404 test, 6.240 lulus. 164 gagal, sama persis dengan sebelum perubahan. Test baru lulus semua |
| 4 | `npm run build` | Berhasil |
| 5 | Kesamaan isi, 46 skenario × 4 peran | Yang berbeda hanya butir di bagian 5 |
| 6 | Tombol | 254 tombol diklik sebelum perubahan, lalu diulang sesudahnya. Jendela dan halaman tujuannya sama |
| 7 | Interaksi halaman kerja | Enam tahap, lima tab (klik dan tombol panah), Tampilkan NIK, simpan hasil MCU, simpan pemeriksaan, dan finalisasi wawancara berfungsi |
| 8 | Daftar pilihan dan kalender di dalam kartu | Empat daftar dan satu kalender terbuka utuh |
| 9 | Izin | Akun tanpa izin mendapat satu pesan yang sama seperti sebelumnya |
| 10 | Ponsel 390 piksel, 19 tampilan | Tidak ada halaman yang meluap. Tabel lebar digeser di dalam kartunya |
| 11 | Regresi komponen bersama | `BaseDetailSection` lama dan baru dirender pada 256 kombinasi properti, 0 perbedaan. Detail Departemen, Surat Keputusan, dan Employee 360 dilihat langsung. Halaman layanan kesehatan dan aset tidak dibuka satu per satu |

### 10.4 Temuan yang sudah ada sebelumnya

| Temuan | Keterangan |
| --- | --- |
| Halaman Pelamar sempat menampilkan kotak merah "Data Journey Tidak Tersedia" selama data masih dimuat | Diperbaiki di [PLAN-REPAIR-046](plan-repair/plan-repair-046-pesan-memuat-perjalanan-lamaran.md) |
| Panel samping tidak menempel saat halaman digulir | Tidak dikerjakan. Pengaturan gulir pada `body` dan `html` aplikasi, berlaku di semua modul |
| Beberapa pesan akses memuat kode izin, contohnya "TalentPool:Read" | Tidak dikerjakan. Teks lama, dipertahankan |
