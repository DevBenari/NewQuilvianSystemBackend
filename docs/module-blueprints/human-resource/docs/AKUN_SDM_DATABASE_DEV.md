# Akun Bagian SDM — Database Dev

| Butir | Keterangan |
|---|---|
| Dibuat | 25 November 2026 *(diperbarui 2 Desember 2026 — penambahan 3 peran siklus SDM penuh)* |
| Lingkungan | **Database dev** `QuilvianNewDevHamzah` (7 akun lengkap) dan `QuilvianNewDevMaster` (3 akun tambahan: Direktur Utama, Manajer Finance, Petugas Rekrutmen) |
| Kegunaan | Akun kerja Bagian SDM & persetujuan lintas peran selama pengembangan, sekaligus akun pengujian siklus SDM *end-to-end* |
| Cara dibuat | Lewat API resmi aplikasi pada `QuilvianNewDevHamzah` (dan replikasi teraudit pada `QuilvianNewDevMaster`), bukan SQL sembarang |

> ⚠️ **Hanya untuk database dev.** Jangan buat akun dan sandi yang sama di staging atau produksi. Ketujuh
> akun memakai satu sandi bersama. Kalau sandi diganti, perbarui dokumen ini.

## 1. Daftar akun

| # | Nama | Login (email) | Sandi | No. Pegawai | Departemen / Jabatan | Unit | Atasan langsung | Peran |
|---|---|---|---|---|---|---|---|---|
| 1 | Hartini Sulistyowati, S.Psi., M.M. | `hartini.sulistyowati@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20150302001 | Human Resource / **Kepala Bagian SDM** (`POS-RSMMC-00006`) | — | — | Penyetuju (Kepala SDM) |
| 2 | Yudha Hermawan, S.E. | `yudha.hermawan@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20210701001 | Human Resource / **Staf Administrasi Kepegawaian** (`POS-RSMMC-00007`) | — | Hartini Sulistyowati | Pembuat (petugas personalia) |
| 3 | Ns. Endang Purwanti, S.Kep. | `endang.purwanti@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20120903001 | Keperawatan / Kepala Ruangan (`POS-KEP-002`) | Instalasi Rawat Inap (**pimpinan unit**) | — | Atasan langsung perawat Rawat Inap |
| 4 | Novi Ariyanti, A.Md.Kep. | `novi.ariyanti@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20250106001 | Keperawatan / Perawat Rawat Inap (`POS-KEP-004`) | Instalasi Rawat Inap | Ns. Endang Purwanti | Pegawai biasa (tanpa akses SDM) |
| 5 | dr. Hendra Kusuma, MARS | `direktur.utama@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20180101001 | Direksi / **Direktur Utama** (`POS-RSMMC-00008`) | — | — | Direktur Rumah Sakit (pengesah `T9`, `T10`, `T12`, & Offer) |
| 6 | Bambang Wijaya, S.E., M.Ak. | `finance.manager@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20200201001 | Finance / **Manajer Finance** (`POS000004`) | — | — | Manager Keuangan (penelaah anggaran `T10` & `T12`) |
| 7 | Raka Pratama, S.Psi. | `petugas.rekrutmen@rsmmc.local` | `Rsmmc#Sdm2026` | RSMMC-20220401001 | Human Resource / **Petugas Rekrutmen** (`POS-RSMMC-00009`) | — | — | Pelaksana Rekrutmen & Seleksi hingga *handoff* Onboarding |

Data kepegawaian tambahan:

| Akun | Jenis pegawai | Jenis kontrak (isian master pegawai) | Mulai bekerja |
|---|---|---|---|
| Hartini | Pegawai Tetap | PKWTT | 2 Mar 2015 |
| Yudha | Pegawai Tetap | PKWTT | 1 Jul 2021 |
| Endang | Pegawai Tetap | PKWTT | 3 Sep 2012 |
| Novi | Pegawai Kontrak (PKWT) | PKWT, 6 Jan 2025 – 31 Des 2026 | 6 Jan 2025 |
| dr. Hendra Kusuma | Pegawai Tetap | PKWTT | 1 Jan 2018 |
| Bambang Wijaya | Pegawai Tetap | PKWTT | 1 Feb 2020 |
| Raka Pratama | Pegawai Tetap | PKWTT | 1 Apr 2022 |

> Kontrak keempat akun juga sudah tercatat di menu **Kontrak & Masa Kerja → Perjanjian Kerja**
> (lihat bagian 5).

## 2. Cara login

1. Buka aplikasi, lalu masukkan email dan sandi dari tabel di atas.
2. Bila browser meminta **izin lokasi**, pilih *Allow*. Tanpa izin lokasi, login tertahan.
3. Sandi sudah diganti dari sandi awal, jadi tidak ada permintaan ganti sandi saat login.

## 3. Izin per jabatan

Izin di Quilvian melekat pada pasangan **Departemen × Jabatan** (layar Administrator → Akses Role). Siapa pun
yang memegang jabatan yang sama akan mendapat izin yang sama.

| Jabatan | Izin dasar | Total izin (`Hamzah` / `Master`) |
|---|---|---|
| Kepala Bagian SDM *(baru)* | Paket izin bersih modul SDM (penyetuju/pengawas), ESS & referensi gaji *(ditata 26 Nov 2026)* | 814 / — |
| Staf Administrasi Kepegawaian *(baru)* | Paket izin bersih modul SDM (operator/pembuat), ESS & referensi gaji *(ditata 26 Nov 2026)* | 667 / — |
| Kepala Ruangan *(sudah ada)* | Izin lama dipertahankan + 3 izin tambahan di bawah | 13 / — |
| Perawat Rawat Inap *(sudah ada)* | Tidak diubah | 34 / — |
| Direktur Utama *(Direksi)* | Persetujuan terpadu, dokumen `T9`/`T10`/`T12`, `JobOfferApproval`, `Organization:Read`, & profil *(diperbarui 2 Des 2026)* | 49 / 49 |
| Manajer Finance *(Finance)* | Paket Finance eksisting + Persetujuan terpadu, `T10`/`T12`/`T9` baca, & profil *(diperbarui 2 Des 2026)* | 108 / 208 |
| Petugas Rekrutmen *(baru, Human Resource)* | Paket bersih Rekrutmen & Seleksi (antrean s.d. *handoff* Onboarding) + master referensi baca & profil *(2 Des 2026)* | 46 / 46 |

Izin khusus menu **Kontrak & Masa Kerja**:

| Izin | Kepala Bagian SDM | Staf Adm. Kepegawaian | Kepala Ruangan | Perawat Rawat Inap |
|---|:-:|:-:|:-:|:-:|
| `WorkforceEmploymentContract : Read` (lihat kontrak) | ✓ | ✓ | ✓ *(hanya unit yang dipimpin)* | – |
| `WorkforceEmploymentContract : ReadAllUnits` (semua unit) | ✓ | ✓ | – | – |
| `WorkforceEmploymentContract : ViewAmount` (lihat nominal gaji) | ✓ | – | – | – |
| `WorkforceEmploymentContract : MarkSigned` | – | ✓ | – | – |
| `WorkforceEmploymentContract : SubmitDecision` | – | ✓ | – | – |
| `WorkforceEmploymentContract : RecordNotification` | – | ✓ | – | – |
| `WorkforceEmploymentContract : RequestCorrection` | – | ✓ | – | – |
| `WorkforceEmploymentContract : UploadDocument` | – | ✓ | – | – |
| `WorkforceProbation : Read` | ✓ | ✓ | ✓ | – |
| `WorkforceProbation : Submit` (ajukan penilaian) | – | – | ✓ | – |
| `ApprovalInbox : Read / Approve / Reject` | ✓ | – | – | – |

Pembuat dan penyetuju sengaja dipisah, karena backend menolak orang yang menyetujui pengajuannya sendiri:

- Keputusan kontrak: **Yudha** mengajukan, **Hartini** menyetujui.
- Penilaian masa percobaan: **Endang** mengajukan, **Hartini** menyetujui.

> Tambahan izin pada jabatan **Kepala Ruangan** juga berlaku untuk akun lain yang memegang jabatan itu, yaitu
> Ns. Rina Marlina (`spv.keperawatan@rsmmc.local`).

### Hasil verifikasi (25 Nov 2026)

| Akun | Daftar kontrak | Daftar masa percobaan | Kotak Masuk Persetujuan |
|---|---|---|---|
| Hartini | 200 | 200 | 200 |
| Yudha | 200 | 200 | 403 (tidak berhak) |
| Endang | 200 | 200 | 403 (tidak berhak) |
| Novi | 403 (tidak berhak) | 403 (tidak berhak) | 403 (tidak berhak) |

## 4. Pemakaian untuk pengujian menu Kontrak & Masa Kerja

| Akun | Dipakai untuk |
|---|---|
| Yudha | Melihat daftar dan rincian kontrak, mencatat tanda tangan, mengajukan keputusan kontrak (perpanjang / angkat tetap / tidak diperpanjang), koreksi, catat pemberitahuan, unggah berkas lama. Untuk menguji tombol *Unggah Berkas Lama* tanpa izin, cabut sementara `UploadDocument` dari jabatan Staf Administrasi Kepegawaian di Akses Role |
| Endang | Mengajukan dan menarik penilaian masa percobaan. Memastikan ia hanya melihat kontrak pegawai Instalasi Rawat Inap |
| Hartini | Data Cetak kontrak dengan gaji tampil, dan Kotak Masuk Persetujuan |
| Novi | Pesan "Akses terbatas" saat alamat menu kontrak dibuka langsung |

## 5. Data kontrak uji

Diisi 25 November 2026. Tujuh pegawai contoh di bawah **tidak punya akun login**. Semuanya perawat Instalasi
Rawat Inap dengan atasan langsung Ns. Endang Purwanti.

| Pegawai | No. Pegawai | Kontrak | Kondisi per 25 Nov 2026 | Dipakai untuk |
|---|---|---|---|---|
| Hartini, Yudha, Endang | (lihat bagian 1) | `KTR/RSMMC/2015/0007`, `2021/0041`, `2012/0019` — PKWTT aktif | Pegawai tetap lama | Data dasar. Endang tidak boleh melihat kontrak Hartini dan Yudha |
| Novi Ariyanti | RSMMC-20250106001 | `KTR/RSMMC/2025/0003` — PKWT 6 Jan 2025 – 31 Des 2026 | Berakhir dalam 36 hari (H-60), belum ada usulan | Pengingat H-60 |
| Rizky Maulana, A.Md.Kep. | RSMMC-20251206001 | `KTR/RSMMC/2025/0118` — PKWT s.d. 5 Des 2026 | H-14, belum ada usulan | Mengajukan **Perpanjang** |
| Desi Susanti, A.Md.Kep. | RSMMC-20251201001 | `KTR/RSMMC/2025/0112` — PKWT s.d. 30 Nov 2026 | H-7, belum ada usulan | **Tidak diperpanjang** + catat pemberitahuan |
| Taufan Permana, A.Md.Kep. | RSMMC-20240301001 | `KTR/RSMMC/2024/0027` → `-R1` → `-R2` (aktif s.d. 28 Feb 2027) | Sudah diperpanjang 2 kali; batas PKWT habis | Perpanjang ditolak; **Angkat pegawai tetap** |
| Siska Amalia, A.Md.Kep. | RSMMC-20251121001 | `KTR/RSMMC/2025/0109` — PKWT s.d. 20 Nov 2026 | Sudah lewat tanpa keputusan | Proses harian mengubahnya menjadi **Lewat Tanpa Keputusan** (paling lambat 1 jam setelah data diisi, selama backend menyala) |
| Galih Pratomo, A.Md.Kep. | RSMMC-20251211001 | `KTR/RSMMC/2025/0121` s.d. 10 Des 2026 + `KTR/RSMMC/2025/0121-R1` (**Draft**, 11 Des 2026 – 10 Des 2027) | Usulan **CDA-2026-000001** Perpanjang 12 bulan, **Disetujui** (diajukan Yudha 10 Nov, disetujui Hartini 12 Nov) | **Catat Tanda Tangan** kontrak lanjutan; daftar Perpanjangan Kontrak |
| Ns. Rosa Damayanti, S.Kep. | RSMMC-20260901001 | `KTR/RSMMC/2026/0088` — PKWTT mulai 1 Sep 2026 | Masa percobaan s.d. **30 Nov 2026** (jatuh tempo) | Endang mengajukan penilaian |
| Ns. Bagas Wicaksono, S.Kep. | RSMMC-20261102001 | `KTR/RSMMC/2026/0103` — PKWTT mulai 2 Nov 2026 | Masa percobaan s.d. 1 Feb 2027 (berjalan) | Daftar masa percobaan |

Hasil pembacaan lewat aplikasi segera setelah data diisi:

| Layar | Angka |
|---|---|
| Perjanjian Kerja | Kontrak Aktif 11 (menjadi 10 setelah kontrak Siska ditutup), Menunggu TTD 1, Akan Berakhir 4, Perlu Pemeriksaan 1 |
| Perpanjangan Kontrak | H-60 = 2, H-14 = 1, H-7 = 1, Lewat Tenggat 1 (menjadi 0 setelah kontrak Siska ditutup) |
| Masa Percobaan | Berjalan 2, Jatuh Tempo 1 |
| Daftar kontrak Endang | 12 baris (staf Rawat Inap + kontraknya sendiri), tanpa kontrak Hartini dan Yudha |

> Usulan Galih berstatus *Disetujui* dimasukkan langsung ke database, karena alur persetujuan belum
> tersambung ke Kotak Masuk (lihat bagian 6). Semua kontrak uji diberi penanda `[SEED-SDM-1125]` pada kolom
> deskripsi (tidak tampil di layar).

## 6. Keterbatasan yang diketahui

1. **Kolom unit di profil keempat akun tampil kosong.** Penempatan utama pegawai baru tidak berunit, dan unit
   utama hanya bisa diubah lewat SK Mutasi atau Batch Data Awal. Endang, Novi, dan pegawai contoh dipasang
   di Instalasi Rawat Inap lewat **penempatan tambahan** (mulai 1 Nov 2026; Endang sebagai pimpinan).
   Pembatasan data per unit dan relasi atasan tetap berjalan.
2. **Data Cetak kontrak** yang bukan berasal dari rekrutmen menampilkan "-" pada rumah sakit, jabatan, unit,
   dan gaji, karena datanya hanya dibaca dari offer rekrutmen.
3. **Persetujuan keputusan kontrak, penilaian masa percobaan, koreksi kontrak, dan batch data awal belum
   tersambung ke Kotak Masuk Persetujuan.** Pengajuan berhenti di status *Diajukan*, jadi peran penyetuju
   Hartini belum bisa diuji sampai bagian itu diperbaiki.
4. **Bug backend:** menambah penempatan tambahan dengan departemen, jabatan, dan tanggal mulai yang sama
   dengan penempatan utama menghasilkan galat 500. Data penempatannya tetap tersimpan, tetapi penyalinan
   ke tabel izin akun gagal. Hindari dengan memakai tanggal mulai yang berbeda.

## 7. Menonaktifkan akun dan membersihkan data uji

- **Akun dan pegawai contoh** tidak dihapus. Bila tidak dipakai lagi, nonaktifkan lewat menu data pegawai
  atau manajemen pengguna. Jabatan baru (*Kepala Bagian SDM*, *Staf Administrasi Kepegawaian*) tetap ada dan
  bisa dipakai pegawai lain.
- **Data kontrak uji** bisa dihapus dengan SQL pembersih yang disimpan bersama skrip pengisinya. Pembersih
  ikut menghapus turunannya: kontrak lanjutan, usulan, koreksi, serta masa percobaan beserta penilaiannya,
  termasuk yang dibuat penguji. Skrip itu ada di folder lokal `QuilvianSystemFrontendDev/test-with-agy/scripts/`
  (`sdm-1125-cleanup.sql`) milik pembuat data, tidak ikut repositori.

## 8. Akun Eksekutif, Keuangan, & Rekrutmen (Pembaruan 2 Desember 2026)

1. **Penyiapan pada kedua database (`QuilvianNewDevHamzah` dan `QuilvianNewDevMaster`):**
   - Ketiga akun tambahan (`direktur.utama@rsmmc.local`, `finance.manager@rsmmc.local`, `petugas.rekrutmen@rsmmc.local`) aktif di **kedua database** dengan sandi sama (`Rsmmc#Sdm2026`), `IsGeolocationBypassEnabled = true`, penempatan utama di `SITE-MMC-001` (`LE-MMC-001`), dan role masing-masing (`HospitalDirector`, `FinanceManager`, `Recruiter`, plus `User`).
   - Pada `QuilvianNewDevMaster`, kode departemen **Direksi** adalah `DPT-RSMMC-00014` (karena `DPT-RSMMC-00011` sudah terpakai *Bank Darah*), sedangkan jabatan **Direktur Utama** (`POS-RSMMC-00008`) dan **Petugas Rekrutmen** (`POS-RSMMC-00009`) memakai kode baru di atas `POS-RSMMC-00007` milik modul lain.
   - Akun lama `hr.recruiter@rsmmc.local` (`Staff HR`) dan `uat.pkb.recruiter@rsmmc.local` (`UAT Paket B - Recruiter`) dipertahankan utuh agar tidak mengubah hak 4 akun `Staff HR` lain maupun skrip regresi UAT Paket B.
2. **Catatan keterbatasan yang diketahui:**
   - **Visibilitas estimasi biaya (`WorkforcePlanningCost`):** pada `HrdWorkforcePlanningCostService.cs`, kolom estimasi biaya mengecek role `SuperAdmin`/`Admin`/`FinanceAdmin`/`HRManager` atau claim `WorkforcePlanningCost:Read` (yang belum terdaftar di `SysControllerAccess`). Akibatnya akun ber-role `HospitalDirector` dan `FinanceManager` belum otomatis melihat angka biaya tersembunyi tanpa penyesuaian kode service tersebut.
   - **Cakupan `QuilvianNewDevMaster`:** keempat akun dasar SDM (`hartini`, `yudha`, `endang`, `novi`) serta langkah workflow `T9`–`T13` baru tersedia di `QuilvianNewDevHamzah` dan belum diisi pada `QuilvianNewDevMaster`.

---

## Pembaruan 10 Desember 2026 — kepala unit baru dan atasan langsung (`QuilvianNewDevHamzah`)

Dibuat lewat API resmi atas persetujuan pemilik (layar Kesiapan Data Pegawai menunjukkan 41 pegawai tanpa atasan).
Skrip `QuilvianSystemFrontendDev/test-with-agy/scripts/kdp-1210-10-atasan.mjs`. ID, cadangan izin lama (untuk pembatalan),
dan sandi akun baru ada di `kdp-1210-atasan-data.json` di folder yang sama (di-ignore Git); sandi sengaja tidak ditulis di sini.

### Lima akun kepala unit baru

| Nama | Login (email) | No. Pegawai | Departemen / Jabatan (baru) | Atasan langsung |
|---|---|---|---|---|
| apt. Wulan Sari Dewi, S.Farm. | `wulan.saridewi@rsmmc.local` | RSMMC-20160201001 | Farmasi / **Kepala Instalasi Farmasi** | dr. Hendra Kusuma |
| Rahmat Hidayat, S.E. | `rahmat.hidayat@rsmmc.local` | RSMMC-20170502001 | Pendaftaran / **Kepala Unit Pendaftaran** | dr. Hendra Kusuma |
| Teguh Santoso, S.ST. | `teguh.santoso@rsmmc.local` | RSMMC-20140801001 | Penunjang Medis / **Kepala Penunjang Medis** | dr. Hendra Kusuma |
| Ratih Puspitasari, A.Md.RMIK | `ratih.puspitasari@rsmmc.local` | RSMMC-20151001001 | Rekam Medis / **Kepala Instalasi Rekam Medis** | dr. Hendra Kusuma |
| Andi Firmansyah, S.Kom. | `andi.firmansyah@rsmmc.local` | RSMMC-20180108001 | Teknologi Informasi / **Kepala Unit Teknologi Informasi** | dr. Hendra Kusuma |

Semua pegawai tetap (PKWTT), sandi awal sudah diganti. Kontrak (`WfpContractHistory`) dan saldo cuti belum dibuat.

### Izin penyetuju

Izin penyetuju = 32 pasang izin yang membedakan Kepala Ruangan dari perawat pelaksana (Kotak Masuk & Aksi Persetujuan,
dispensasi presensi, izin pulang cepat, dinas luar, persetujuan & rencana lembur, pemanggilan cuti, penilaian bawahan,
restitusi tahap atasan, pendaftaran pelatihan, kontrak Read, masa percobaan Read/Submit) tanpa tanda tangan kepala perawat.

| Jabatan | Perubahan |
|---|---|
| 5 jabatan kepala baru | Salinan izin jabatan staf departemennya + izin penyetuju |
| Direktur Utama | +27 izin penyetuju (49 → 76) |
| Kepala Keperawatan | +32 (11 → 43) — sebelumnya belum bisa menyetujui sama sekali |
| Manajer HR | +29 (berlaku juga untuk akun uji Ranger Merah, Rangga Dua Lima) |
| Manajer Finance | +27 |
| Kepala Bagian SDM | +2 |

### Relasi atasan langsung (38 baru, mulai 1 Des 2026)

| Atasan | Bawahan |
|---|---|
| Direktur Utama | Kepala Keperawatan, Manajer HR (Budi Prakoso), Manajer Finance, 5 kepala unit baru |
| Kepala Keperawatan (Cahyo) | Kepala Ruangan Endang & Rina Marlina, Bidan Ratna, perawat IGD (Dimas K., Eka), perawat Rawat Jalan (Dewi, Mira) |
| Kepala Ruangan Endang | Perawat Rawat Inap Nadia, Rani, Siti Nurhaliza A.Md.Kep, Yulia (melengkapi 8 perawat yang sudah ada) |
| Manajer HR (Budi Prakoso) | Kepala Bagian SDM Hartini |
| Kepala Bagian SDM (Hartini) | Raka, Anisa, Dimas Setiawan, Fajar, Hendra Wijaya, Sri Wahyuni (melengkapi Yudha) |
| Manajer Finance | Hana Septiani |
| Kepala Instalasi Farmasi | Apoteker Inez, TTK Melati |
| Kepala Unit Pendaftaran | Citra, Rendy |
| Kepala Penunjang Medis | Gilang, Vina, Tania, Bayu |
| Kepala Instalasi Rekam Medis | Farah, Andini |
| Kepala Unit TI | Prasetyo |

Sengaja tidak diberi atasan: Direktur Utama (puncak) dan 7 akun uji (UAT PKB ×5, Ranger Merah, Rangga Dua Lima).

### Pembersihan data uji (10 Desember 2026, disetujui pemilik)

Semua dihapus **lunak** (ditandai terhapus; riwayat tetap utuh). Cadangan baris dan SQL pemulihan:
`QuilvianSystemFrontendDev/test-with-agy/scripts/kdp-1210-cleanup-backup.txt` dan `kdp-1210-cleanup-undo.sql` (di-ignore Git).

| Data | Cara | Jumlah |
|---|---|---|
| Pegawai uji UAT PKB (Budi Atasan, Dodi Recruiter, Maya Manajer SDM, Rina Relations, Sari Asesor, Tono Bawahan), Ranger Merah, Rangga Dua Lima | API hapus pegawai (akun nonaktif, penempatan dihapus) | 8 |
| Pengguna eksternal Ranger Hitam | API hapus pengguna eksternal | 1 |
| Profil tenaga kerja tanpa data pegawai (seed 30 Jun 2026) + 2 penempatannya | SQL hapus lunak | 14 |
| Shift roster milik data di atas | SQL, dibatalkan (pola aplikasi `Cancelled`) | 550 |
| Penugasan roster milik data di atas + draf roster `ROST-202612-0001` (49 shift draf) | SQL hapus lunak | 19 + 1 |
| Relasi atasan Tono → Budi Atasan | SQL hapus lunak | 1 |
| Jabatan "UAT Paket B" (izin dikosongkan dulu) | API | 5 |

Dipertahankan: **dr. Ranger Biru** — masih dipakai data klinis (19 kunjungan, 18 antrean, diagnosis, tanda vital, rawat inap,
3 jadwal praktik). Sesudah pembersihan: 51 pegawai aktif, hanya Direktur Utama yang tanpa atasan langsung.
