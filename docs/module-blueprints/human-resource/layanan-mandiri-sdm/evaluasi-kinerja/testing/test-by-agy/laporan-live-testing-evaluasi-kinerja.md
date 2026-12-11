# Laporan Live Testing — Evaluasi Kinerja

> Tanggal uji: 4 Desember 2026 (WIB)  
> Lingkungan: `http://localhost:3000` + `https://localhost:7184` + PostgreSQL `QuilvianNewDevHamzah`  
> Akun: Novi Ariyanti, A.Md.Kep. (`novi.ariyanti@rsmmc.local`), pegawai non–Super Admin  
> Rute: `/portal/performance/appraisals`  
> Keputusan menu: **BERSYARAT (P2 data)**

## Ringkasan

UI menangani 404 sebagai informasi bahwa belum ada siklus berjalan, tanpa crash. Siklus dan lembar penilaian nyata wajib disiapkan sebelum layanan ini diumumkan aktif.

Pengujian menavigasi menu dari panel kanan **Layanan Saya**, menunggu pemuatan selesai, memeriksa konten, toast, galat JavaScript, serta respons 4xx/5xx. Request baca memakai API nyata. Request POST/PUT/PATCH/DELETE non-autentikasi diblokir atau dimock agar database developer tidak dipenuhi data uji; karena itu keberhasilan persistensi nyata belum menjadi bukti pada laporan ini.

## Hasil uji

| Prioritas | Skenario | Hasil | Bukti |
|---|---|---|---|
| P0 | Menu tampil sesuai izin dan rute dapat dibuka tanpa crash/HTTP 500 | PASS | `M20-Appraisals.png` |
| P1 | Akun bukan Super Admin dan tidak menerima 401/403 saat menu yang terlihat dibuka | PASS | PANEL-01/PANEL-02 |
| P2–P3 | Validasi atau keadaan dataset | PASS/TERBATAS | Tidak berlaku karena belum ada siklus. |
| P4 | Tampilan desktop dan keterbacaan | PASS/TERBATAS | Screenshot desktop tidak menunjukkan pecah layout atau elemen keluar viewport. |
| P5 | Panel kanan, pencarian, dan navigasi keyboard/mouse dasar | PASS | PANEL-03 |

## Endpoint bergaya Swagger

`[Tags("Corporate / Human Resource / Employee Self Service / Evaluasi Kinerja")]`

| Method | Path | Deskripsi | Auth | Respons aktual |
|---|---|---|---|---|
| GET | `/v1/corporate/hrd/performance/appraisals/my-appraisal` | Membaca data Evaluasi Kinerja milik pengguna | Cookie/JWT akun pegawai | HTTP 404 |

## Bukti visual

- Folder utama: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\01-sapuan-novi`
- Screenshot menu: `M20-Appraisals.png`
- Bukti validasi: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\02-form-kosong-novi`
- Bukti payload aman: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\03-payload-novi`

## Kesimpulan

Status **BERSYARAT (P2 data)** berlaku untuk source dan dataset yang diuji pada 4 Desember 2026. Sebelum sign-off produksi, selesaikan catatan P1/data pada ringkasan induk dan ulangi alur submit nyata pada environment UAT yang memang disiapkan untuk transaksi uji.

## Pembaruan 7 Desember 2026 — putaran 3

Penyebab "belum ada siklus" ternyata juga **bug**: membuat siklus kinerja selalu gagal HTTP 500 karena keterangan teks ditulis ke kolom JSON (`HrdPerformanceCycle.Description`). Setelah diperbaiki, siklus `PK-2026-UAT` "Penilaian Kinerja 2026 (UAT)" dibuat dan dipindah ke Penilaian Berjalan. Akun Novi: `my-appraisal` HTTP 200 dengan 12 indikator dan layar menampilkan lembar penilaian (PASS). Status menu: **LULUS TERBATAS** — kirim evaluasi mandiri belum diuji nyata. Rincian: `docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md` bagian 11.
