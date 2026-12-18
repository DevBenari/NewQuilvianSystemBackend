# PLAN-REPAIR-043 — Pegawai dan dokter yang lupa sandi tidak bisa ditolong

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Sumber Daya Manusia — Master Data › Karyawan dan Dokter |
| Ditemukan saat | [PLAN-REPAIR-042](plan-repair-042-wajib-ganti-sandi-awal.md) §6 (T14) |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev. Tanpa migration, tanpa izin baru |
| Persetujuan | Pengguna, 14 Desember 2026: tombol Reset Sandi di Data Pegawai dan Data Dokter |
| Status | Selesai, lulus uji live 14 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Masalah

Fitur reset sandi hanya ada untuk perangkat (kiosk, layar antrean, tablet). Sejak sandi awal wajib diganti, pegawai yang lupa sandi barunya tidak punya jalan masuk, dan SDM tidak bisa menolongnya. Lima kali salah juga mengunci akunnya selama 60 menit.

## 2. Aturan yang berlaku sekarang

| Hal | Aturan |
| --- | --- |
| Tombol | **Reset Sandi** di halaman detail pegawai dan dokter. Tampil bila orang itu punya akun login aktif dan petugasnya berhak mengubah datanya (`Employee : Update` atau `Doctor : Update`) |
| Hasil | Sandi menjadi tanggal lahir (contoh 04Apr1995), kunci karena salah sandi dibuka, dan sandi wajib diganti saat login berikutnya. Ketiganya tersimpan sekaligus |
| Sesudah berhasil | Dialog menampilkan nama akun dan aturan sandinya untuk disampaikan ke pegawai. Sandinya sendiri tidak ditampilkan |
| Akun SuperAdmin | Hanya dapat direset oleh SuperAdmin lain. Petugas yang mereset tahu tanggal lahirnya, jadi tanpa batas ini petugas SDM bisa masuk dengan hak penuh |
| Akun sendiri | Ditolak; memakai Ganti Password di Profil |
| Akun nonaktif | Ditolak. Mantan pegawai dan pegawai yang diskors tidak dihidupkan lewat jalur ini |
| Tanggal lahir kosong atau tidak wajar (di bawah 17 tahun) | Ditolak, dengan pesan untuk memperbaikinya dulu |
| Jejak | Setiap reset dan penolakan tercatat di log beserta petugasnya |

Sesi yang sudah terbuka tidak langsung terputus. Sesi itu diminta mengganti sandi saat diperbarui, paling lama 60 menit.

## 3. Perubahan kode

| Berkas | Isi |
| --- | --- |
| Backend `Services/Security/AccountPasswordResetService.cs` (baru) | Seluruh aturan di bagian 2 |
| `EmployeeController.cs`, `DoctorController.cs` | `POST {id}/user-account/reset-password` |
| `InitialPasswordPolicy.cs`, `EmployeeUserAccountService.cs` | Rumus sandi awal kini satu tempat, dipakai semua jalur pembuatan akun dan reset |
| `AccessPermissionService.cs`, `Program.cs` | Pemeriksaan akun SuperAdmin dan registrasi layanan |
| Frontend `reset-password-action.jsx`, `account-password-service.js` (baru); halaman detail pegawai dan dokter | Tombol dan dialog |
| `AccountPasswordResetTests.cs` (baru) | 8 tes |

## 4. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend dan frontend | Berhasil |
| Tes backend terkait dan registri izin | 155/155 lulus, termasuk 8 tes baru |
| Unit test frontend | 164 gagal dari 6.382, sama dengan sebelum perubahan |
| ESLint dan pemeriksa CSS | 0 temuan |

| Kasus live | Hasil |
| --- | --- |
| R01 Bima salah sandi berkali-kali sampai terkunci | PASS |
| R02–R04 Tombol tampil, dialog menjelaskan akibatnya, Batal tidak mengubah apa pun | PASS |
| R05–R07 Reset berhasil, kunci terbuka, tampilan ponsel rapi | PASS |
| R08–R09 Bima masuk dengan tanggal lahir, langsung diminta membuat sandi baru, lalu tanggal lahir tidak berlaku lagi | PASS |
| R10 SDM tidak bisa mereset akun SuperAdmin (tombol tidak tampil, server 403) | PASS |
| R11–R12 Akun sendiri dan mantan pegawai ditolak | PASS |
| R13 Perawat tanpa izin ditolak | PASS |
| R14 Dokter dengan tanggal lahir 2026 ditolak dengan alasan yang jelas | PASS |
| R15 Tampilan berhasil di detail dokter (balasan server tiruan) | PASS |
| R16 Tanpa galat halaman atau 5xx | PASS |

**Tidak diuji live:** reset sandi dokter sungguhan. Satu-satunya dokter bertanggal lahir wajar di DB dev adalah akun uji Komite Medik yang dipakai sesi lain, jadi tidak saya ubah. Aturannya memakai layanan yang sama dengan pegawai dan tercakup tes otomatis.

## 5. Temuan baru (belum diperbaiki)

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| **T15** | Di DB dev, 11 dari 12 dokter aktif berperan SuperAdmin dan bertanggal lahir tahun 2026 (data isian) | Bila data ini ikut ke produksi, dokter punya hak penuh atas seluruh aplikasi, dan sandi awalnya mudah ditebak | **Keputusan pemilik 15 Des 2026: peran SuperAdmin tidak dicabut dan akunnya tidak dihapus.** Tanggal lahir sebenarnya tetap perlu diisi. Rujukan izin jabatan dokter: [HAK_AKSES_DOKTER.md](../HAK_AKSES_DOKTER.md) |
