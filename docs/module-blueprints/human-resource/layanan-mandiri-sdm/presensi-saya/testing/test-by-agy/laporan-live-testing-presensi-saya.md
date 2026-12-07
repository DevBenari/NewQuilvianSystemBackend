# Laporan Live Testing — Presensi Saya

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/self-services/human-resource/attendance`  
> Keputusan menu: **TIDAK SIAP OPERASIONAL (P1 konfigurasi)**

## Ringkasan

Halaman termuat, tetapi layar menyatakan lokasi absensi belum tersedia dan aksi absensi belum dapat dilakukan. Attendance Location aktif harus dipetakan ke penempatan pegawai sebelum go-live. Pada observasi runtime 7 Desember 2026, job Attendance Scheduler juga gagal berulang karena `HumanResource:AttendanceScheduler:SystemActorUserId` belum dikonfigurasi; ini merupakan blocker P0 terpisah dari validasi UI.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M02-Attendance.png` |
| P0 | Job otomatis Attendance Scheduler dapat berjalan | FAIL | `ssp-1207-nonadmin-audit/backend-attendance-scheduler-error.txt` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | PASS/TERBATAS | Tidak dilakukan check-in agar tidak membuat presensi nyata. |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Presensi Saya")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| GET | `/v1/self-services/human-resource/attendance/capture-status` | Membaca data Presensi Saya milik pengguna | Cookie/JWT akun pegawai | HTTP 200 |
| GET | `/v1/self-services/human-resource/attendance` | Membaca data Presensi Saya milik pengguna | Cookie/JWT akun pegawai | HTTP 200 |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M02-Attendance.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **TIDAK SIAP OPERASIONAL (P1 konfigurasi)** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

