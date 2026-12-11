# Laporan Live Testing — Jadwal & Tukar Shift

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/self-services/human-resource/schedule`  
> Keputusan menu: **LULUS TERBATAS**

## Ringkasan

Jadwal dan daftar tukar shift termuat tanpa 4xx/5xx. Pertukaran nyata tidak dibuat pada sesi non-destruktif ini.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M07-Schedule.png` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | PASS/TERBATAS | Tidak ada submit kosong yang relevan pada dataset akun. |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Jadwal & Tukar Shift")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| GET | `/v1/self-services/human-resource/shift-swap-requests` | Membaca data Jadwal & Tukar Shift milik pengguna | Cookie/JWT akun pegawai | HTTP 200 |
| GET | `/v1/self-services/human-resource/my-schedule` | Membaca data Jadwal & Tukar Shift milik pengguna | Cookie/JWT akun pegawai | HTTP 200 |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M07-Schedule.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **LULUS TERBATAS** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 8 Desember 2026 — putaran 4

Sebelumnya tidak ada satu pun roster terbit (DB dev 0 periode roster) karena fitur **Terapkan Pola** selalu gagal HTTP 500 (jam dinas ditulis tanpa zona waktu UTC). Bug diperbaiki dan 7 roster "Jadwal Kantor · 14 Des 2026–31 Jan 2027" untuk 27 pegawai non-shift diterbitkan. Akun Yudha: Jadwal Saya 14–20 Des menampilkan Senin–Jumat "Jam Kantor 08.00–17.00" dan Sabtu–Minggu libur (PASS). Tukar shift nyata belum diuji. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 12.
