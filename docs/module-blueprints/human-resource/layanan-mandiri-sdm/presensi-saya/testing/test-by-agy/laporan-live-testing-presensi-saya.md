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

## Pembaruan 7 Desember 2026 — akar penyebab dan perbaikan

**Lokasi absensi (ESS-P1-002).** Lokasi resmi sebenarnya sudah ada (`ATT-MMC-001`, RS `SITE-MMC-001`, radius 100 m). Yang kosong adalah penempatan utama Novi: tanpa rumah sakit, unit, dan lokasi kerja — pola yang sama pada 69 dari 79 penempatan aktif karena Master Data Pegawai membuat penempatan hanya dengan departemen + jabatan. Backend kini menurunkan rumah sakit dari unit penempatan atau dari unit-unit departemen bila semuanya di satu rumah sakit (`AttendanceSelfServiceCaptureService.ResolveEffectiveHospitalSiteIdAsync`). Untuk Novi: Departemen Keperawatan → unit Departemen Keperawatan / Instalasi Rawat Inap / ICU, semuanya di `SITE-MMC-001` → lokasi `ATT-MMC-001` tersedia. Menurut query baca-saja yang meniru logika baru, pegawai yang dapat absen mandiri naik dari 10 menjadi 39 dari 63 pegawai berpenempatan aktif. Sisa 24 pegawai yang tidak dapat diturunkan (departemen belum dipetakan ke unit) kini mendapat pesan "Penempatan organisasi Anda belum mencantumkan rumah sakit atau unit kerja … Hubungi Bagian SDM".

**Attendance Scheduler (ESS-P0-000).** Worker tidak lagi membuat dan mengambil job otomatis selama `SystemActorUserId` kosong/tidak menunjuk akun aktif; satu log kritis dicatat dan job manual tetap berjalan. Nilai akun service per lingkungan tetap keputusan `K-01`.

Bukti dan hasil uji ulang: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 10. Status menu tetap **TIDAK SIAP OPERASIONAL** sampai backend yang memuat perbaikan dijalankan dan check-in di dalam radius dibuktikan pada UAT.

## Pembaruan 7 Desember 2026 — putaran 3 (runtime)

Backend dengan perbaikan dijalankan ulang. Akun Novi: `capture-status` berisi lokasi "Area Absensi Metropolitan Medical Centre Hospital", tombol absen aktif, tanpa peringatan; layar Presensi Saya menampilkan lokasi (PASS). 7 unit organisasi dibuat untuk departemen yang belum punya unit sehingga 63/63 pegawai berpenempatan aktif mendapat lokasi. Scheduler presensi memakai akun sistem `sistem.penjadwal`; job harian 6 Des yang dulu gagal kini selesai diproses. Status menu: **LULUS TERBATAS** — check-in nyata di dalam radius belum dilakukan, dan status harian masih menunggu roster/jadwal pegawai. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 11.
