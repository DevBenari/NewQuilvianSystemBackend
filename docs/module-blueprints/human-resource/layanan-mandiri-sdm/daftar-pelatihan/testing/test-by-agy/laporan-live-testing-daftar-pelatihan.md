# Laporan Live Testing — Daftar Pelatihan

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/portal/learning/enrollments`  
> Keputusan menu: **BERSYARAT (P2 data)**

## Ringkasan

Halaman termuat, tetapi tidak ada kelas terbuka pada dataset; alur daftar/persetujuan belum dapat dibuktikan terhadap data nyata.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario                                                                         | Hasil         | Bukti                                                                          |
| --------- | -------------------------------------------------------------------------------- | ------------- | ------------------------------------------------------------------------------ |
| P0        | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500               | PASS          | `M22-TrainingEnrollment.png`                                                   |
| P1        | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS          | PANEL-01/PANEL-02                                                              |
| P2–P3     | Validasi atau keadaan dataset                                                    | PASS/TERBATAS | F16 tidak berlaku — tidak ada kelas terbuka.                                   |
| P4        | Tampilan desktop dan keterbacaan                                                 | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5        | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar                        | PASS          | PANEL-03                                                                       |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Daftar Pelatihan")]`

| Method | Path                                                   | Deskripsi                                    | Auth                    | Respons aktual |
| ------ | ------------------------------------------------------ | -------------------------------------------- | ----------------------- | -------------- |
| GET    | `/v1/corporate/hrd/learning/enrollments/open-sessions` | Membaca data Daftar Pelatihan milik pengguna | Cookie/JWT akun pegawai | HTTP 200       |
| GET    | `/v1/corporate/hrd/learning/enrollments/mine`          | Membaca data Daftar Pelatihan milik pengguna | Cookie/JWT akun pegawai | HTTP 200       |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M22-TrainingEnrollment.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **BERSYARAT (P2 data)** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 7 Desember 2026 — putaran 3

Rencana "Pelatihan Bantuan Hidup Dasar (BHD) 2026" dan sesi "Kelas BHD Desember 2026 (UAT)" (21 Des 08.00–16.00 WIB, kapasitas 30) dibuat lewat API dengan status Pendaftaran Dibuka. Akun Novi: `open-sessions` berisi 1 kelas dan layar Daftar Pelatihan menampilkannya (PASS). Status menu: **LULUS TERBATAS** — pendaftaran nyata belum dikirim. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 11.
