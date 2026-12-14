# PLAN-REPAIR-042 — Wajib ganti sandi awal tidak ditegakkan

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Login dan sesi (seluruh aplikasi) |
| Ditemukan saat | [PLAN-REPAIR-041](plan-repair-041-sandi-awal-pegawai-hasil-rekrutmen.md) §5 (T12) |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev. Tanpa migration, tanpa izin baru |
| Persetujuan | Pengguna, 14 Desember 2026: wajib ganti sandi dikerjakan dan berlaku untuk semua akun yang bertanda |
| Status | Selesai, lulus uji live 14 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Masalah

Layar menyebut sandi awal "wajib diganti saat login pertama". Server menyimpan tandanya (`MustChangePassword`), tetapi tidak ada yang memeriksanya. Pegawai bisa terus memakai tanggal lahir sebagai sandi, sehingga siapa pun yang tahu tanggal lahirnya bisa masuk ke akunnya.

## 2. Aturan yang berlaku sekarang

| Hal | Aturan |
| --- | --- |
| Sesudah login | Akun bertanda langsung dibawa ke halaman **Ganti Sandi Awal** (`/change-password`). Menu dan halaman lain tertutup |
| Memanggil server langsung | Ditolak 403 dengan kode `PASSWORD_CHANGE_REQUIRED`. Yang tetap terbuka hanya layanan login, sesi, logout, dan ganti sandi awal |
| Sesudah sandi diganti | Sesi diperbarui otomatis, lalu pengguna kembali ke halaman yang semula dituju. Tidak perlu login ulang |
| Syarat sandi baru | Minimal 8 karakter tanpa spasi; huruf besar, huruf kecil, angka, dan simbol; tidak sama dengan sandi saat ini. Aturannya kini satu sumber dengan Profil |
| Izin | Tidak meminta izin jabatan. Ganti Password di Profil butuh `Profile : Update`, yang tidak otomatis dimiliki dokter dan pengguna eksternal; memakainya akan mengunci mereka |
| Akun perangkat | **Dikecualikan.** Kiosk, layar antrean, layar perawat, dan tablet bed masuk tanpa orang yang bisa mengganti sandinya. Di DB dev delapan akun perangkat bertanda wajib ganti sandi, jadi tanpa pengecualian ini kiosk dan layar antrean akan berhenti |

## 3. Dampak saat dipasang

- **Backend dan frontend harus dipasang bersamaan.** Bila hanya backend, pengguna bertanda ditolak di semua halaman tanpa halaman ganti sandi. Bila hanya frontend, tombol simpannya gagal.
- Di DB dev, 43 akun aktif milik orang masih bertanda dan akan diminta mengganti sandi pada login berikutnya: 31 pegawai, 11 dokter, dan 1 superadmin.
- Dua di antaranya akun uji bersama, `mira.safitri` (`hrB_penyetuju`) dan `dewi.anggraeni` (`bukanAtasan_nonAdmin`). Skrip uji yang memakainya akan tertahan sampai sandinya diganti dan berkas data uji lokal diperbarui.

## 4. Perubahan kode

| Berkas | Isi |
| --- | --- |
| Backend `Services/Security/InitialPasswordPolicy.cs` (baru) | Siapa yang wajib ganti sandi, nama klaim, dan kode galat |
| `Middlewares/InitialPasswordMiddleware.cs`, `Attributes/AllowInitialPasswordAttribute.cs` (baru), `Program.cs` | Penolakan di server. Basis data hanya dibaca untuk sesi yang bertanda |
| `Controllers/AuthController.cs`, `DTOs/Auth/ChangeInitialPasswordRequest.cs` | `POST /api/v1/auth/initial-password`; klaim pada token; `mustChangePassword` di respons login kini memperhitungkan akun perangkat |
| Frontend `app/change-password/page.jsx`, `view/auth/initial-password-view.jsx`, `style/auth/initial-password.module.css` (baru) | Halaman Ganti Sandi Awal |
| `auth-wrapper.jsx`, `login-slice.jsx`, `InstanceAxios.jsx`, `root-layout-shell.jsx` | Penjaga halaman dan pengalihan bila server menolak |
| `password-rule-utils.js` (baru), `self-service-profile-page.jsx` | Satu aturan sandi untuk Profil dan halaman baru; pesan di Profil tidak berubah |
| Tes `InitialPasswordTests.cs`, `initial-password.test.mjs` (baru) | 12 tes backend, 4 tes frontend |

## 5. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend dan frontend | Berhasil |
| Tes backend terkait dan registri izin | 147/147 lulus, termasuk 12 tes baru |
| Unit test frontend | 164 gagal dari 6.382, sama dengan sebelum perubahan; 4 tes baru lulus |
| ESLint dan pemeriksa CSS | 0 error, 0 temuan; 5 peringatan lama |

Uji live memakai pegawai uji Bima (bertanda) dan Yudha (tidak bertanda):

| Kasus | Hasil |
| --- | --- |
| W01 Sesudah login langsung ke halaman ganti sandi; tidak ada data lain yang dimuat | PASS |
| W02 Permintaan langsung ke server ditolak | PASS |
| W03 Membuka beranda atau halaman lain dikembalikan ke halaman ganti sandi | PASS |
| W04 Enam isian salah ditolak dengan pesan yang tepat | PASS |
| W05–W06 Tampilkan sandi; ponsel 390 px | PASS |
| W07–W08 Sandi diganti, masuk ke halaman yang dituju, halaman ganti sandi tertutup | PASS |
| W09 Sandi awal tidak berlaku lagi; login berikutnya tidak diminta ganti | PASS |
| W10–W11 Akun tanpa tanda masuk seperti biasa dan tidak bisa memakai jalur ini | PASS |
| W12 Aturan sandi di Profil tetap bekerja | PASS |
| W13 Tanpa galat halaman atau 5xx | PASS |

**Tidak diuji live:** login kiosk, layar antrean, dan dokter, karena sandinya tidak tersedia. Pengecualian perangkat tercakup tes otomatis, dan kedelapan akun perangkat bertanda di DB dev memang tidak punya jenis pengguna.

## 6. Temuan baru (belum diperbaiki)

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| **T14** | Tidak ada cara mereset sandi pegawai atau dokter. Fitur reset hanya ada untuk perangkat | Sejak sandi awal wajib diganti, pegawai yang lupa sandi barunya tidak bisa masuk lagi dan SDM tidak punya jalan menolong. **Sebaiknya selesai sebelum go-live** | Tombol *Reset Sandi* di Data Pegawai dan Data Dokter untuk petugas berizin: sandi kembali ke tanggal lahir dan wajib diganti saat login berikutnya |
