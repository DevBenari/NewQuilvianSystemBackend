# PLAN-REPAIR-040 — Akun mantan pegawai tetap aktif sesudah tanggal keluar

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Pemberhentian & Pensiun; Tata Kelola & Kepatuhan › Terminasi |
| Ditemukan saat | [PLAN-REPAIR-039](plan-repair-039-fast-track-mcu-kode-aturan-dan-pesan-dialog.md) §5 (T5) |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev. Tanpa migration, tanpa izin baru |
| Persetujuan | Pengguna, 14 Desember 2026: penonaktifan akun otomatis dikerjakan |
| Status | Selesai, lulus uji live 14 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Masalah dan akibatnya

Resign, pensiun, PHK, kontrak tidak diperpanjang, dan tidak lulus masa percobaan semuanya menghasilkan data pemisahan dengan tanggal keluar. Sebelum perbaikan ini tidak ada proses yang bertindak saat tanggal itu lewat.

Contoh: Bima, Apoteker, resign dengan hari terakhir 20 Januari 2027. Pada 21 Januari Bima masih bisa login dan membuka data pasien, masih terhitung pegawai aktif, kursinya masih tercatat terisi, dan kontraknya masih muncul di daftar perpanjangan. Keadaan itu bertahan sampai SDM menonaktifkannya satu per satu di Data Pegawai.

## 2. Register

| No | Masalah | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Tidak ada proses penutupan saat tanggal keluar lewat | P0 | Langkah baru pada proses harian siklus kepegawaian | ✅ |
| M2 | Skorsing yang berakhir menghidupkan kembali akun, walau pegawainya sudah keluar | P0 | Akun hanya dipulihkan bila profil pegawai masih aktif | ✅ |
| M3 | Mantan pegawai yang diterima kembali tidak mendapat penempatan baru, dan tanggal keluar lamanya membuat gaji dihitung nol hari | P1 | Penempatan lama yang sudah berakhir dinonaktifkan dan penempatan baru dibuat; tanggal keluar dikosongkan saat hadir hari pertama | ✅ |
| M4 | Kontrak perpanjangan yang sudah ditandatangani tetapi belum mulai tetap akan diaktifkan untuk orang yang sudah keluar | P1 | Perpanjangan itu dibatalkan saat penutupan | ✅ |
| M5 | SDM tidak bisa melihat apakah akun sudah ditutup | P2 | Keterangan di bawah Tanggal Efektif pada dua layar pemisahan | ✅ |
| M6 | Master status kepegawaian tidak punya "Pensiun" | P2 | Status `RETIRED` ditambahkan ke pengisi data awal aplikasi | ✅ |

## 3. Aturan yang berlaku sekarang

| Hal | Aturan |
| --- | --- |
| Waktu | Pukul 09.00 WIB sehari sesudah tanggal keluar. Bukan tengah malam: shift malam selesai pukul 07.00 dan absen pulang memakai akun yang sama, sedangkan presensi hari terakhir diproses pukul 02.15 |
| Pemeriksaan | Saat aplikasi menyala, lalu setiap jam. Bila server sempat mati, penutupan yang terlewat dikerjakan saat menyala lagi |
| Syarat | Pemisahan sudah disetujui. Exit clearance yang belum selesai **tidak** menunda penutupan akun |
| Belum disetujui | Tidak ditutup. Layar menampilkan "Lewat tanggal, belum disetujui. Akun masih aktif.", dan petugas SDM diingatkan satu kali |
| Batal atau draf | Diabaikan |
| Diterima kembali | Pemisahan lama tidak menutup pegawai yang tanggal masuknya sesudah tanggal keluar |

Yang ditutup, semuanya dalam satu penyimpanan:

| Data | Perubahan |
| --- | --- |
| Akun login | Nonaktif. Sesi yang masih terbuka ikut ditolak |
| Pegawai, dokter, dan profil | Nonaktif, tanggal dan alasan keluar terisi. Payroll memakai tanggal ini untuk menghitung gaji terakhir |
| Status kepegawaian | Pilihan SDM bila ada; selain itu Mengundurkan Diri, Pensiun, atau Pemberhentian Hubungan Kerja menurut jenisnya |
| Penempatan dan jabatan | Berakhir pada hari terakhir, sehingga kursinya tercatat kosong. Tetap terbaca payroll untuk periode terakhir |
| Kontrak | Kontrak berjalan diakhiri; perpanjangan yang belum mulai dibatalkan |
| Riwayat | Satu baris *Separation* pada riwayat kepegawaian |
| Pemisahan | Waktu penutupan tercatat. Sesudah itu Data Pegawai menolak pengaktifan kembali |

Pemberitahuan ke SDM juga menyebut jumlah pegawai yang masih mencatat orang itu sebagai atasan, supaya atasannya segera diganti.

## 4. Perubahan kode

| Berkas | Isi |
| --- | --- |
| `LifecycleManagement/Services/SeparationClosureService.cs`, `ISeparationClosureService.cs` (baru) | Seluruh aturan di bagian 3. Setiap pemisahan diproses terpisah, jadi satu yang gagal tidak menahan yang lain |
| `LifecycleManagement/Services/HrdEmploymentLifecycleSchedulerService.cs` | Memanggil penutupan sebagai langkah pertama. Kunci antar-instance yang sudah ada ikut berlaku |
| `EmployeeRelationManagement/Workers/EmployeeRelationWorkers.cs` | M2 |
| `WorkforceCore/Services/WfpNewHireAssignmentService.cs`, `LifecycleManagement/Services/OnboardingEmployeeMasterService.cs` | M3 |
| `EmployeeRelationDtos.cs`, `EmployeeSeparationService.cs` | Field baru `accessClosedAt` pada daftar pemisahan |
| `Seeders/OnboardingRuntimeDevSeeder.cs`, `Program.cs` | M6 dan registrasi layanan |
| Frontend `separation-effective-date.jsx`, `separation-access-utils.js` (baru); `termination-list-view.jsx`, `relations-separations-view.jsx` | M5 |
| Tes `SeparationClosureTests.cs`, `separation-access-note.test.mjs` (baru) | 14 tes backend, 3 tes frontend |

## 5. Uji ulang

### 5.1 Pemeriksaan otomatis

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend | 0 error |
| Tes backend terkait siklus kepegawaian dan izin | 190/190 lulus; sesudah M4 ditambahkan, 45 tes terkait dijalankan ulang dan lulus, termasuk 14 tes penutupan |
| Unit test frontend | 164 gagal dari 6.378, sama dengan sebelum perubahan; 3 tes baru lulus |
| ESLint dan pemeriksa CSS | 0 temuan |
| Build frontend | Berhasil |

### 5.2 Uji live

Pegawai uji: Wulan, PHK `SEP-202612-0007` dengan tanggal efektif 12 Desember 2026. Backend dinyalakan ulang supaya proses harian langsung berjalan.

| Kasus | Hasil |
| --- | --- |
| K01 Sebelum keluar, Wulan bisa login | PASS |
| K02 SDM mengajukan PHK | PASS |
| K03 Belum disetujui: SDM diingatkan satu kali, pegawai dan akun tetap aktif | PASS |
| K04 Dua layar pemisahan menampilkan peringatan | PASS |
| K05 Pesangon disahkan, pemisahan menjadi disetujui | PASS |
| K06 Pegawai, profil, dan akun nonaktif; status dan tanggal keluar terisi | PASS |
| K07 Penempatan berakhir 12 Desember, kontrak diakhiri, perpanjangan dibatalkan | PASS |
| K08 Riwayat tercatat satu kali, hak akses organisasi tertutup, SDM diberi tahu | PASS |
| K09 Sesi Wulan yang masih terbuka ditolak | PASS |
| K10 Login baru ditolak: "Akun tidak aktif." | PASS |
| K11 Dua layar menampilkan "Akun ditutup 14 Des 2026" | PASS |
| K12 Pegawai lain tidak ikut dinonaktifkan | PASS |
| K13 Keterangan terbaca satu baris di desktop dan ponsel | PASS sesudah lebar kolom diperbaiki |
| K14 Exit clearance mantan pegawai tetap bisa dibuka | PASS |
| K15 Data Pegawai menolak mengaktifkan kembali (409) | PASS |

**Tidak diuji live:** gaji terakhir (DB dev belum punya periode payroll untuk pegawai uji; perhitungannya dibaca dari kode), penutupan dokter, skorsing yang berakhir, dan penerimaan kembali. Skorsing dan penerimaan kembali tercakup tes otomatis; dokter belum.

## 6. Temuan baru (belum diperbaiki)

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| **T8** | Akun pegawai hasil rekrutmen dibuat saat serah terima, sebelum data pegawainya ada. Sandi awalnya karena itu memakai tanggal lahir bawaan sistem, bukan tanggal lahir pegawai (`EmployeeUserAccountService.cs:50`) | Sandi awal semua pegawai baru sama dan mudah ditebak, sedangkan pegawai yang mencoba tanggal lahirnya sendiri gagal login | ✅ Selesai di [PLAN-REPAIR-041](plan-repair-041-sandi-awal-pegawai-hasil-rekrutmen.md) |
| T9 | Pemberitahuan SDM tersimpan di server tetapi belum ada layar yang menampilkannya | Peringatan dari proses harian (pemisahan, kontrak, skorsing, pelatihan) tidak pernah terbaca. Untuk pemisahan sudah tertolong keterangan di layar (M5) | Tampilkan di lonceng kanan atas |
| T10 | Kotak cari di layar Pemberhentian Kerja & Pesangon tidak menyaring apa pun | Kosmetik selama datanya sedikit | Kirim kata kunci ke server |
| T11 | Mantan pegawai yang diterima kembali tetap memakai penetapan gaji lamanya (`WfpNewHireAssignmentService.cs`) | Gaji baru dari penawaran tidak berlaku sampai SDM mengubahnya manual | Tutup gaji lama, buat gaji baru sesuai kontrak |
