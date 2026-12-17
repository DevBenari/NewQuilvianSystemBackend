# Buku Panduan Pengguna (User Guide) — Alur End-to-End Modul SDM Quilvian SIMRS

**Dari Perencanaan Strategis SDM hingga Karyawan Baru Terdaftar, Login, dan Melakukan Absensi Harian**

| Field | Keterangan |
| --- | --- |
| **Versi Dokumen** | 1.0 — Edisi Demo & UAT Klien |
| **Tanggal** | 17 Desember 2026 |
| **Cakupan Alur** | Perencanaan Strategis SDM → Rekrutmen & Seleksi → Penerimaan & Onboarding → Penjadwalan Dinas (Roster) → Login & Absensi Karyawan Baru → Monitoring HR |
| **Sasaran Pembaca** | Manajemen Rumah Sakit, Kepala Bagian SDM, Staf Personalia, Kepala Ruangan / Pimpinan Unit, dan Karyawan Baru |
| **Lingkungan Uji** | Frontend `http://localhost:3000` · Backend `https://localhost:7184` · Database Dev `QuilvianNewDevHamzah` |

> **Catatan Lingkungan Demo / UAT:** Daftar akun dan kata sandi pada dokumen ini **khusus digunakan untuk lingkungan demo / pengujian (Database Dev)** dan tidak boleh digunakan di lingkungan produksi.

---

## 1. Ringkasan Pencapaian Modul SDM Saat Ini

Modul Sumber Daya Manusia (SDM) Quilvian SIMRS telah dibangun untuk mendukung siklus hidup pegawai rumah sakit secara terintegrasi (*hire-to-retire*), sehingga data pegawai tidak perlu diketik berulang kali antar-bagian.

### 1.1 Tujuh Kebutuhan SDM Rumah Sakit yang Sudah Tersedia

| No | Area Kebutuhan SDM | Kemampuan yang Sudah Berjalan | Manfaat Utama bagi Rumah Sakit |
| :---: | --- | --- | --- |
| **1** | **Perencanaan Strategis SDM** | Batch Formasi Awal, Rencana Tahunan, Formasi Pegawai, Pengajuan Kebutuhan Tenaga (dalam & luar formasi), serta Antrean Rekrutmen berjenjang | Mengendalikan jumlah kursi pegawai per unit/jabatan agar rekrutmen sesuai kebutuhan dan anggaran |
| **2** | **Rekrutmen & Seleksi Terstruktur** | Permintaan Rekrutmen, Lowongan Kerja, Pelamar, Seleksi Administrasi, Tes/Wawancara, Surat Penawaran (Offer) berjenjang, MCU Pra-Kerja, dan Serah Terima Onboarding | Seluruh tahapan seleksi, nomor STR, hingga status kelayakan medis (MCU) terdokumentasi rapi untuk akreditasi |
| **3** | **Onboarding & Aktivasi Pegawai Otomatis** | Serah Terima Onboarding, **Catat Hadir Hari Pertama** (otomatis membentuk Data Master Pegawai/NIP, menyalin KTP/STR/Ijazah/MCU, dan mengaktifkan Akun Login SIMRS), Pendampingan Klinis, hingga status **Siap Kerja** | Menghilangkan input ulang di Master Data Pegawai dan mencegah data pegawai ganda |
| **4** | **Administrasi Kepegawaian & Struktur Organisasi** | Master Struktur Organisasi, Unit, Departemen, Jabatan, Data Pegawai & Dokter, Atasan Langsung, SK Mutasi/Rotasi/Promosi, Employee 360, serta Kesiapan Data Pegawai | Satu sumber kebenaran (*single source of truth*) profil pegawai dan riwayat penempatan |
| **5** | **Penjadwalan Dinas (Roster) & Presensi Harian** | Master Shift/Pola Kerja/Hari Libur, penyusunan & publikasi Roster bulanan/per-unit, jadwal On-Call, Presensi Mandiri (Check-In/Check-Out GPS), koreksi presensi, dan Dashboard Kehadiran | Kepala Ruangan menyusun jadwal dinas 24/7 secara tertib; kehadiran langsung terpantau oleh HR |
| **6** | **Layanan Mandiri (ESS) & Persetujuan Terpadu** | Karyawan login mandiri (ganti sandi awal, lihat jadwal, absen, ajukan cuti/lembur/tukar shift/koreksi absen); Atasan & Kepala SDM memutus seluruh pengajuan di **Kotak Masuk Persetujuan Terpadu** | Mengurangi formulir kertas dan mempercepat alur persetujuan lintas ruangan |
| **7** | **Modul Pendukung Lanjutan** | Kontrak & Masa Kerja, Cuti & Lembur, Pelatihan/Diklat, Penilaian Kinerja & KPI, Benefit & Restitusi, Kredensial/K3RS, Hubungan Kerja/Disiplin, serta Pemberhentian & Exit Clearance | Fondasi siklus kepegawaian penuh sudah tersedia dalam satu sistem terpadu |

![Dashboard SDM](./assets/end-to-end-sdm/02-dashboard-sdm.png)
*Gambar 1 — Tampilan Dashboard SDM (diakses oleh Kepala Bagian SDM).*

### 1.2 Peta Alur Besar (Perencanaan SDM sampai Absensi Karyawan Baru)

```mermaid
flowchart LR
    A[1. Perencanaan Strategis SDM<br/>Formasi & Pengajuan Tenaga] --> B[2. Rekrutmen & Seleksi<br/>Lowongan, Seleksi, Offer, MCU]
    B --> C[3. Onboarding & Aktivasi<br/>Serah Terima & Hadir Hari Pertama]
    C --> D[4. Penjadwalan Dinas<br/>Buat & Publikasikan Roster]
    D --> E[5. Login & Absensi<br/>Ganti Sandi & Check-In/Out]
    E --> F[6. Monitoring HR<br/>Rekap Kehadiran Harian]
```

---

## 2. Daftar Akun SDM & Pembagian Peran

Pengujian dan demo alur utama menggunakan **4 akun SDM terdaftar** berikut ini:

| # | Nama | Email Login | Sandi (Dev) | No. Pegawai | Departemen / Jabatan | Unit | Atasan Langsung | Peran dalam Alur Ini |
| :---: | --- | --- | --- | --- | --- | --- | --- | --- |
| **1** | **Hartini Sulistyowati, S.Psi., M.M.** | `hartini.sulistyowati@rsmmc.local` | `Rsmmc#Sdm2026` | `RSMMC-20150302001` | Human Resource / **Kepala Bagian SDM** | — | — | **Penyetuju (Kepala SDM)** — menyetujui pengajuan kebutuhan dalam formasi (`T11`), menyetujui Surat Penawaran (`T13`), memantau Dashboard & Rekap Kehadiran |
| **2** | **Yudha Hermawan, S.E.** | `yudha.hermawan@rsmmc.local` | `Rsmmc#Sdm2026` | `RSMMC-20210701001` | Human Resource / **Staf Administrasi Kepegawaian** | — | Hartini Sulistyowati | **Pembuat / Operator SDM** — membuat pengajuan kebutuhan, menjalankan rekrutmen, serah terima onboarding, mencatat hadir hari pertama |
| **3** | **Ns. Endang Purwanti, S.Kep.** | `endang.purwanti@rsmmc.local` | `Rsmmc#Sdm2026` | `RSMMC-20120903001` | Keperawatan / **Kepala Ruangan** | **Instalasi Rawat Inap** *(pimpinan unit)* | — | **Atasan Langsung / Pimpinan Unit** — menyetujui Offer tahap unit (`T13`), menyelesaikan Pendampingan Klinis, menyusun/mempublikasikan Roster Rawat Inap |
| **4** | **Novi Ariyanti, A.Md.Kep.** | `novi.ariyanti@rsmmc.local` | `Rsmmc#Sdm2026` | `RSMMC-20250106001` | Keperawatan / **Perawat Rawat Inap** | Instalasi Rawat Inap | Ns. Endang Purwanti | **Pegawai Biasa (Representasi Karyawan Baru)** — tanpa akses menu SDM; mengakses Layanan Mandiri, jadwal dinas, dan presensi harian |

> **Penting — Batas 4 Akun vs Persetujuan Lintas-Direktorat:**
> - **Cukup dengan 4 akun di atas (Jalur Cepat):** Pengajuan Kebutuhan Tenaga **di dalam formasi yang sudah disahkan (`T11`)**, seluruh proses **Rekrutmen & Seleksi**, **Surat Penawaran Standar (`T13`)**, **Onboarding & Aktivasi Pegawai**, **Penjadwalan Roster**, serta **Login & Absensi** dapat diselesaikan penuh.
> - **Kapan butuh akun tambahan (Jalur Penuh 7 Akun):** Jika rumah sakit membuat **Standar Kebutuhan (`T9`)**, **Batch Formasi Awal / Rencana Tahunan (`T10`)**, **Pengajuan di Luar Formasi (`T12`)**, atau **Surat Penawaran Eskalasi di atas batas golongan (`T14`)**, sistem mensyaratkan persetujuan **Manajer Finance** (`finance.manager@rsmmc.local`) dan **Direktur Utama** (`direktur.utama@rsmmc.local`) yang juga sudah tersedia di database dev.

### Cara Login ke Aplikasi

1. Buka browser (Chrome / Edge) dan akses `http://localhost:3000/login`.
2. Masukkan **Email** dan **Kata Sandi** sesuai peran yang sedang dijalankan.
3. Apabila browser meminta **izin lokasi (GPS)**, pilih **Izinkan (*Allow*)**. Tanpa izin lokasi, proses login dan presensi mandiri akan tertahan.

![Halaman Login](./assets/end-to-end-sdm/01-login.png)
*Gambar 2 — Halaman Login Quilvian SIMRS (`/login`).*

---

## 3. Skenario Contoh Rumah Sakit yang Digunakan

Untuk memudahkan pemahaman, seluruh bab berikut memakai satu skenario nyata:
> **Instalasi Rawat Inap** (dipimpin **Ns. Endang Purwanti**) membutuhkan tambahan **1 orang Perawat Rawat Inap**. **Yudha** (Staf SDM) mengajukan kebutuhan dan memproses rekrutmen hingga onboarding, **Hartini** (Kepala SDM) dan **Endang** memberikan persetujuan sesuai kewenangan, hingga perawat baru tersebut resmi terdaftar sebagai pegawai rumah sakit, mendapat jadwal dinas, login dengan akun barunya, dan melakukan absensi masuk & pulang.

---

## 4. Tahap 1 — Perencanaan Strategis SDM

**Tujuan:** Memastikan perekrutan karyawan baru didasarkan pada kursi formasi resmi rumah sakit dan disetujui sebelum dibuka menjadi lowongan.

**Lokasi Menu Sidebar:** `Sumber Daya Manusia` → `Perencanaan Strategis SDM`

### Langkah 1.1: Memeriksa Formasi Pegawai (Yudha)
1. Login sebagai **Yudha** (`yudha.hermawan@rsmmc.local`).
2. Buka menu **Perencanaan Strategis SDM → Formasi Pegawai** (`/hr/workforce-planning/position-formations`).
3. Pastikan unit **Instalasi Rawat Inap** dan jabatan **Perawat Rawat Inap** memiliki kursi formasi aktif. *(Formasi bersifat hanya-baca dan hanya bertambah melalui Batch Formasi Awal / Rencana Tahunan yang sudah disetujui.)*

![Formasi Pegawai](./assets/end-to-end-sdm/03-formasi-pegawai.png)
*Gambar 3 — Layar Formasi Pegawai (`/hr/workforce-planning/position-formations`).*

### Langkah 1.2: Membuat & Mengajukan Pengajuan Kebutuhan Tenaga (Yudha)
1. Buka menu **Perencanaan Strategis SDM → Pengajuan Kebutuhan Tenaga** (`/hr/workforce-planning/headcount-requests`).
2. Klik tombol **+ Buat Permintaan**, lalu isi:
   - **Rumah Sakit, Unit (`Instalasi Rawat Inap`), Jabatan (`Perawat Rawat Inap`)**, Golongan Gaji, dan **Tanggal Dibutuhkan**.
   - **Jenis Pengajuan:** pilih **Tambahan dalam Formasi (`T11`)** agar persetujuan cukup sampai Kepala Bagian SDM. *(Jika memilih **Tambahan di Luar Formasi (`T12`)**, wajib mengisi alasan dan memerlukan persetujuan Manajer Finance & Direktur Utama.)*
   - Jumlah kursi yang dibutuhkan (misal `1` kursi, FTE `1,0`, sumber **Rekrutmen Eksternal**).
3. Klik **Simpan Draf**, buka rincian pengajuan, lalu klik **Ajukan** beserta catatan pengajuan.

![Pengajuan Kebutuhan Tenaga](./assets/end-to-end-sdm/04-pengajuan-kebutuhan.png)
*Gambar 4 — Layar Pengajuan Kebutuhan Tenaga (`/hr/workforce-planning/headcount-requests`).*

### Langkah 1.3: Persetujuan Kebutuhan Tenaga (Hartini)
1. Login sebagai **Hartini** (`hartini.sulistyowati@rsmmc.local`).
2. Buka menu **Kotak Masuk Persetujuan Terpadu (V2) → Kotak Masuk Persetujuan** (`/hr/workflow/approval-inbox`).
3. Pilih pengajuan kebutuhan tenaga dari Yudha → periksa rincian → klik **Setujui** dan masukkan catatan persetujuan.
4. Setelah disetujui, status pengajuan berubah menjadi **Siap Direkrut** dan kursi otomatis masuk ke **Antrean Rekrutmen**.

![Kotak Masuk Persetujuan](./assets/end-to-end-sdm/12-kotak-masuk-persetujuan.png)
*Gambar 5 — Kotak Masuk Persetujuan Terpadu (`/hr/workflow/approval-inbox`).*

### Langkah 1.4: Memeriksa Antrean Rekrutmen (Yudha)
1. Kembali sebagai **Yudha**, buka **Perencanaan Strategis SDM → Antrean Rekrutmen** (`/hr/workforce-planning/recruitment-queue`).
2. Pastikan kursi **Perawat Rawat Inap** sudah tampil pada daftar antrean yang siap ditindaklanjuti ke proses Rekrutmen.

![Antrean Rekrutmen](./assets/end-to-end-sdm/05-antrean-rekrutmen.png)
*Gambar 6 — Layar Antrean Rekrutmen (`/hr/workforce-planning/recruitment-queue`).*

---

## 5. Tahap 2 — Rekrutmen & Seleksi

**Tujuan:** Menjaring pelamar, menilai kelayakan administratif & klinis, menerbitkan Surat Penawaran (Offer), memverifikasi kesehatan (MCU), dan menyerahkan kandidat terpilih ke tahap Onboarding.

**Lokasi Menu Sidebar:** `Sumber Daya Manusia` → `Siklus Kepegawaian` → `Rekrutmen & Seleksi`

### Langkah 2.1: Permintaan Rekrutmen & Lowongan Kerja (Yudha)
1. Buka **Permintaan Rekrutmen** (`/hr/recruitment/requisitions`) untuk menautkan kursi dari Antrean Rekrutmen menjadi permintaan lowongan.
2. Buka **Lowongan Kerja** (`/hr/recruitment/vacancies`), klik **Tambah Lowongan**, lengkapi judul, deskripsi, kualifikasi, tanggal buka–tutup, lalu **Publikasikan**.

![Lowongan Kerja](./assets/end-to-end-sdm/06-lowongan-kerja.png)
*Gambar 7 — Layar Lowongan Kerja (`/hr/recruitment/vacancies`).*

### Langkah 2.2: Input Pelamar, Seleksi Administrasi & Tes/Wawancara (Yudha)
1. Buka **Pelamar** (`/hr/recruitment/candidates`) dan daftarkan kandidat pada lowongan **Perawat Rawat Inap**.
   > **Wajib Diperhatikan:** Pastikan **Tanggal Lahir** pelamar terisi benar (karena otomatis menjadi **sandi awal akun login** pegawai baru) serta **NIK** dan **Nomor STR** (untuk tenaga klinis) terisi lengkap agar otomatis tersalin ke data pegawai saat Onboarding.
2. Lakukan verifikasi berkas (KTP, CV, Ijazah, STR) pada menu **Seleksi Administrasi** (`/hr/recruitment/screenings`) hingga berstatus **Lolos**.
3. Catat hasil tes tulis/praktik dan wawancara pada menu **Tes/Wawancara** (`/hr/recruitment/evaluations`) hingga direkomendasikan lulus.

![Daftar Pelamar](./assets/end-to-end-sdm/07-daftar-pelamar.png)
*Gambar 8 — Layar Daftar Pelamar (`/hr/recruitment/candidates`).*

### Langkah 2.3: Surat Penawaran (Offer) & MCU Pra-Kerja (Yudha → Endang → Hartini)
1. Di menu **Surat Penawaran (Offer)** (`/hr/recruitment/offers`), **Yudha** membuat draf penawaran (jenis kontrak PKWT/PKWTT, nominal gaji dalam rentang golongan, tanggal mulai kerja) lalu mengajukannya untuk persetujuan:
   - **Jalur Standar (`T13`):** disetujui tahap 1 oleh **Kepala Unit Kerja (Endang)** dan tahap 2 oleh **Kepala Bagian SDM (Hartini)**.
   - **Jalur Eskalasi (`T14`, jika di luar standar golongan):** memerlukan persetujuan tambahan Manajer Finance dan Direktur Utama.
2. Setelah Offer disetujui dan diterima kandidat, **Yudha** mencatat hasil pemeriksaan kesehatan di **Pemantauan MCU Pra-Kerja** (`/hr/recruitment/mcu-clearance`) hingga berstatus **Laik Kerja (*Fit*)**.

![Surat Penawaran](./assets/end-to-end-sdm/08-surat-penawaran-offer.png)
*Gambar 9 — Layar Surat Penawaran / Offer (`/hr/recruitment/offers`).*

---

## 6. Tahap 3 — Penerimaan & Onboarding (Pegawai Resmi Terdaftar + Akun Login Aktif)

**Tujuan:** Mengubah kandidat terpilih menjadi pegawai resmi rumah sakit, membentuk Data Master Pegawai/NIP secara otomatis, mengaktifkan akun SIMRS, dan memastikan kesiapan kerja di ruangan.

**Lokasi Menu Sidebar:** `Sumber Daya Manusia` → `Siklus Kepegawaian` → `Penerimaan & Onboarding`

### Langkah 3.1: Serah Terima Onboarding (Yudha)
1. Buka **Serah Terima Onboarding** (`/hr/recruitment/handoffs`).
2. Pilih kandidat yang sudah lulus Offer & MCU, lalu jalankan aksi **Serah Terima ke Onboarding**.
3. **Yang terjadi otomatis di belakang layar:**
   - Sistem membentuk **Profil Tenaga Kerja** (`MstWorkforceProfile`, misal kode `WFP-20261217-0001`) dan **Kasus Onboarding**.
   - Sistem otomatis membuat **Akun Login SIMRS** berformat `wfp-yyyyMMdd-xxxx@quilvian.local` dengan sandi awal tanggal lahir format `ddMMMyyyy`, namun status akun **masih nonaktif (`IsActive = false`)** sampai pegawai hadir di hari pertama.

![Serah Terima Onboarding](./assets/end-to-end-sdm/09-serah-terima-onboarding.png)
*Gambar 10 — Layar Serah Terima Onboarding (`/hr/recruitment/handoffs`).*

### Langkah 3.2: Catat Hadir Hari Pertama — Momen Otomatis Menjadi Pegawai (Yudha)
1. Buka **Onboarding Pegawai** (`/hr/lifecycle/onboarding-cases`) dan buka rincian kasus pegawai baru.
2. Pada Tahap 1, klik **Catat Hadir Hari Pertama**, pilih tanggal kehadiran hari pertama, lalu periksa ringkasan otomatis pada dialog:
   - **Data Master Pegawai (`MstEmployee`) & NIP** langsung terbentuk otomatis dari data rekrutmen (tanpa mengetik ulang di Master Data Pegawai).
   - **Dokumen rekrutmen** (STR, KTP, CV, Ijazah, hasil MCU, dan alamat) otomatis tersalin ke profil pegawai.
   - **Akun Login SIMRS otomatis diaktifkan** (`IsActive = true`).
   - Dialog menampilkan langsung **Akun Login** (misal `wfp-20261217-0001@quilvian.local`) dan panduan **Sandi Awal** (*tanggal lahir pegawai, format `ddMMMyyyy`, contoh `04Apr1995` — bulan 3 huruf bahasa Inggris*).
3. Klik **Simpan** dan sampaikan **Akun Login + Sandi Awal** tersebut kepada karyawan baru.

![Onboarding Pegawai](./assets/end-to-end-sdm/10-onboarding-pegawai.png)
*Gambar 11 — Layar Onboarding Pegawai (`/hr/lifecycle/onboarding-cases`).*

### Langkah 3.3: Tanda Tangan Kontrak, Pendampingan Klinis & Status Siap Kerja (Yudha & Endang)
1. **Yudha** melengkapi daftar periksa orientasi umum dan mencatat tanda tangan kontrak kerja.
2. Khusus tenaga klinis (Perawat/Bidan/Nakes), **Endang** (Kepala Ruangan) menyelesaikan orientasi ruangan / **Pendampingan Klinis** (`/hr/lifecycle/clinical-preceptorships`).
3. Setelah seluruh syarat wajib selesai, **Yudha** menandai kasus onboarding sebagai **Siap Kerja**.
4. **Cek Hak Akses Otomatis:** Karena hak akses di Quilvian melekat pada pasangan **Departemen × Jabatan**, pegawai baru dengan jabatan **Perawat Rawat Inap** otomatis mewarisi paket izin yang sama dengan **Novi Ariyanti** (termasuk akses Layanan Mandiri, jadwal dinas, dan presensi).

---

## 7. Tahap 4 — Penjadwalan Dinas (Roster)

**Tujuan:** Memasukkan karyawan baru ke dalam jadwal shift ruangan agar jam masuk dan jam pulang resminya dikenali oleh sistem presensi.

**Lokasi Menu Sidebar:** `Sumber Daya Manusia` → `Penjadwalan & Kehadiran` → `Rencana Jadwal Dinas` → `Jadwal Bulanan` (`/hr/scheduling/roster`)

### Langkah 4.1: Membuat & Mempublikasikan Jadwal (Endang / Yudha)
1. Buka **Jadwal Bulanan** (`/hr/scheduling/roster`).
2. Buat periode roster untuk unit **Instalasi Rawat Inap** (atau buka periode bulan berjalan yang masih berstatus `DRAFT`), lalu masukkan pembagian shift (Pagi, Siang, Malam, Libur) untuk karyawan baru.
3. Klik **Publikasikan (*Publish*)** agar jadwal tampil di portal Layanan Mandiri karyawan.
4. Klik **Kunci Jadwal (*Lock*)** bila jadwal sudah final.

> **Mengapa Roster Wajib Dipublikasikan Sebelum Absensi?**
> Sistem presensi Quilvian menerapkan pengamanan *fail-closed* untuk **Absen Pulang (*Check-Out*)**: tombol Absen Pulang baru terbuka jika jadwal shift pegawai pada hari tersebut terbaca dan sudah memasuki jendela jam pulang yang diizinkan.

![Penjadwalan Roster](./assets/end-to-end-sdm/11-jadwal-roster.png)
*Gambar 12 — Layar Penjadwalan Dinas / Roster (`/hr/scheduling/roster`).*

---

## 8. Tahap 5 — Login Karyawan Baru & Melakukan Absensi

**Tujuan:** Karyawan baru masuk ke aplikasi menggunakan akun yang baru diaktifkan, mengganti sandi awal demi keamanan, lalu merekam kehadiran harian (Check-In & Check-Out).

*(Tangkapan layar berikut diambil memakai akun **Novi Ariyanti** — Perawat Rawat Inap — yang memiliki hak akses dan tampilan identik dengan karyawan baru jabatan yang sama.)*

### Langkah 5.1: Login Perdana & Wajib Ganti Sandi
1. Karyawan baru membuka `http://localhost:3000/login`.
2. Masukkan **Email Akun Login** dari tahap Onboarding (`wfp-yyyyMMdd-xxxx@quilvian.local`) dan **Sandi Awal** (`ddMMMyyyy`, contoh `04Apr1995`).
3. Pilih **Izinkan (*Allow*)** saat browser meminta akses lokasi GPS.
4. Karena sistem menandai akun baru dengan `MustChangePassword = true`, pada login pertama karyawan **wajib mengganti kata sandi** ke kata sandi pribadi sebelum masuk ke halaman utama.

### Langkah 5.2: Membuka Ruang Kerja Saya (Layanan Mandiri)
Setelah berhasil login, karyawan baru diarahkan ke lingkungan kerja pegawai biasa (tanpa menu administrasi SDM) dan dapat membuka **Ruang Kerja Saya** (`/self-services`) untuk melihat ringkasan jadwal, status presensi hari ini, cuti, dan pengajuan mandiri.

![Ruang Kerja Saya](./assets/end-to-end-sdm/13-ruang-kerja-saya.png)
*Gambar 13 — Ruang Kerja Saya / Layanan Mandiri Pegawai (`/self-services`).*

### Langkah 5.3: Melakukan Absen Masuk (Check-In) & Absen Pulang (Check-Out)
1. Buka menu **Presensi Mandiri** (`/self-services/human-resource/attendance`) atau lewat menu **Penjadwalan & Kehadiran → Presensi Pegawai → Check-In / Check-Out**.
2. Pilih **Lokasi Absensi** rumah sakit yang aktif pada daftar.
3. Pastikan posisi GPS berada di dalam radius geofence rumah sakit *(untuk pengujian jarak jauh di lingkungan dev, Admin dapat mengaktifkan Geolocation Bypass pada akun uji)*.
4. Klik tombol **Absen Masuk (*Check-In*)** saat mulai dinas → sistem mencatat jam masuk, lokasi, dan status ketepatan waktu.
5. Saat jam pulang shift tiba, klik **Absen Pulang (*Check-Out*)** untuk menutup kehadiran hari tersebut.

![Presensi Mandiri](./assets/end-to-end-sdm/14-presensi-mandiri.png)
*Gambar 14 — Layar Presensi Mandiri Pegawai (`/self-services/human-resource/attendance`).*

---

## 9. Tahap 6 — Verifikasi Kehadiran oleh Tim SDM (Hartini / Yudha)

1. Login sebagai **Hartini** (`hartini.sulistyowati@rsmmc.local`) atau **Yudha** (`yudha.hermawan@rsmmc.local`).
2. Buka menu **Penjadwalan & Kehadiran → Presensi Pegawai → Rekap Kehadiran Harian** (`/hr/attendance`).
3. Cari nama karyawan baru pada kotak pencarian/filter unit **Instalasi Rawat Inap**.
4. Pastikan jam **Check-In**, jam **Check-Out**, dan status kehadiran (**Hadir / Tepat Waktu / Terlambat**) sudah tercatat otomatis.

![Rekap Kehadiran Harian HR](./assets/end-to-end-sdm/15-rekap-kehadiran-hr.png)
*Gambar 15 — Layar Rekap Kehadiran Harian HR (`/hr/attendance`).*

---

## 10. Tanya Jawab Cepat (FAQ) untuk Klien & Tim UAT

| Pertanyaan | Jawaban Singkat |
| --- | --- |
| **Mengapa karyawan baru gagal login memakai email pribadinya saat melamar?** | Akun login hasil onboarding otomatis dibuat dengan format `wfp-yyyyMMdd-xxxx@quilvian.local` (tampil di dialog **Catat Hadir Hari Pertama**) dan sandi awal tanggal lahir format `ddMMMyyyy` (contoh `04Apr1995`). |
| **Mengapa akun login baru ditolak padahal sudah Serah Terima Onboarding?** | Demi keamanan, akun baru sengaja **nonaktif** hingga SDM menekan **Catat Hadir Hari Pertama** di menu Onboarding Pegawai. |
| **Apakah SDM perlu menginput ulang pegawai baru di Master Data Pegawai?** | **Tidak perlu.** Sejak pembaruan 11 Desember 2026, data master pegawai (`MstEmployee`), NIP, serta berkas STR/KTP/Ijazah/MCU otomatis dibuat dan disalin saat **Catat Hadir Hari Pertama**. |
| **Mengapa tombol Check-In tidak aktif atau muncul peringatan lokasi?** | Pastikan (1) penempatan Rumah Sakit/Unit pegawai sudah terisi, (2) browser mengizinkan akses GPS, dan (3) posisi berada di dalam radius geofence Lokasi Absensi aktif (atau aktifkan *Geolocation Bypass* untuk akun uji jarak jauh). |
| **Mengapa tombol Check-Out belum bisa diklik tepat setelah Check-In?** | Sistem mengecek kesesuaian jadwal shift (Roster terpublikasi) agar pegawai tidak tidak sengaja melakukan Check-Out sebelum waktunya. |
| **Apa yang terjadi jika ingin menguji Rencana Tahunan (`T10`) atau Pengajuan Luar Formasi (`T12`)?** | Gunakan tambahan akun **Manajer Finance** (`finance.manager@rsmmc.local`) dan **Direktur Utama** (`direktur.utama@rsmmc.local`) dengan sandi dev yang sama (`Rsmmc#Sdm2026`) untuk menyetujui tahap anggaran & direksi. |
