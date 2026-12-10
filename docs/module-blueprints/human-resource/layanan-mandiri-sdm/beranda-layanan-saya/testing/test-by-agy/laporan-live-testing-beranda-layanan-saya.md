# Laporan Live Testing — Beranda Layanan Saya

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/hrd/self-service`  
> Keputusan menu: **LULUS TERBATAS**

## Ringkasan

Beranda termuat dan pintasan sesuai izin. Data nyata menunjukkan saldo cuti 0 hari; kesiapan transaksi cuti mengikuti laporan Ajukan Cuti Baru.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M01-Home.png` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | PASS/TERBATAS | Tidak berlaku (beranda baca-saja). |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Desktop rapi; uji ponsel 375 px tidak menemukan overflow horizontal. Footer tetap menutupi sebagian konten bawah (P4) dan perlu dirapikan. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Beranda Layanan Saya")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| — | Tidak ada endpoint baca khusus yang tertangkap | Interaksi UI/kontrak payload | Cookie/JWT akun pegawai | — |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M01-Home.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **LULUS TERBATAS** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 7 Desember 2026 — footer ponsel (ESS-P4-006)

Pengukuran 375×812 sebelum perbaikan: footer `position: fixed` setinggi 118 px (±15 % layar). Pada posisi gulir paling bawah konten terakhir sudah tidak tertutup (ruang aman 136 px), tetapi selama digulir footer menimpa kartu dan tombol. Perbaikan frontend: pada lebar ≤767,98 px footer ikut alur halaman di bawah konten dan ruang aman turun ke 16 px; desktop/tablet tetap memakai footer melayang. Hasil uji ulang ada di `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 10.

