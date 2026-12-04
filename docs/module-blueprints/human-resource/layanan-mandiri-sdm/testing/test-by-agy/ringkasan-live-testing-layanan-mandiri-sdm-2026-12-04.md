# Ringkasan Live Testing Go-Live — Layanan Mandiri SDM

## Keputusan eksekutif

**BELUM SIAP GO-LIVE PENUH untuk digunakan client.**

UI dan hak akses dasar stabil, tetapi masih ada satu defect P1 pada navigasi Cuti Saya dan dua prasyarat data operasional yang membuat fungsi utama Presensi serta Cuti tidak dapat dipakai. Setelah perbaikan/konfigurasi, wajib dilakukan regression test dan uji persistensi nyata pada UAT.

## Lingkungan dan identitas

| Item | Nilai |
|---|---|
| Tanggal | 4 Desember 2026 (WIB) |
| Frontend | `QuilvianDevV2` — `f96b101df257380831ec5a5dc2b06dfbe5761ad1` |
| Backend | `MHamzah` — `85c21f5bb3cd212d3622efc03bfcf4a1cdb65d2d` |
| Database developer | `QuilvianNewDevHamzah` |
| Akun | Novi Ariyanti, A.Md.Kep. — non–Super Admin, non-unrestricted |
| Izin server | 123 izin |
| Browser | Chromium/Chrome headed, `slowMo=450 ms` |

## Cakupan dan hasil

- 25 dari 31 menu definisi tampil sesuai izin akun; 6 menu tersembunyi secara benar.
- 30 skenario panel/navigasi awal: 30 PASS, tetapi hasil Cuti Saya kemudian dibatalkan oleh regresi yang lebih spesifik.
- 16 skenario form kosong/negative test: 16 PASS.
- 3 skenario kontrak payload dengan POST dimock: 3 PASS.
- 1 regresi Cuti Saya: 1 FAIL P1.
- 1 diagnosis responsif Beranda 375 px: PASS tanpa overflow horizontal.
- Hasil efektif: **49 PASS, 1 FAIL P1**, ditambah temuan kesiapan data/visual di bawah.
- Tidak ada DML/DDL langsung. Tidak ada data transaksi nyata yang disimpan.

## Temuan wajib sebelum go-live

| ID | Prioritas | Temuan | Dampak | Tindakan |
|---|---|---|---|---|
| ESS-P1-001 | P1 | Dari `?form=baru`, klik Cuti Saya tetap mempertahankan query dan layar Ajukan Cuti | Pengguna terjebak di form baru | Perbaiki navigasi agar query dihapus; regression ulang |
| ESS-P1-002 | P1 | Presensi Saya menyatakan Attendance Location belum tersedia | Pegawai tidak dapat check-in/check-out | Aktifkan dan petakan lokasi absensi ke penempatan pegawai |
| ESS-P1-003 | P1 | Endpoint saldo/jenis cuti nyata mengembalikan 0 pilihan | Ajukan Cuti Baru tidak dapat diselesaikan | Siapkan saldo dan jenis cuti untuk populasi client |
| ESS-P2-004 | P2 | Appraisal akun mengembalikan 404 dan UI menampilkan belum ada siklus | Evaluasi/Sanggah belum dapat dipakai end-to-end | Buka siklus dan siapkan lembar penilaian UAT |
| ESS-P2-005 | P2 | Tidak ada kelas pelatihan terbuka | Pendaftaran pelatihan belum dapat dibuktikan | Siapkan sesi UAT terbuka |
| ESS-P4-006 | P4 | Footer mobile menutupi sebagian konten bawah meski tidak ada overflow | Tombol/konten bawah kurang nyaman | Tambahkan ruang bawah atau ubah perilaku footer pada layar sempit |

## Menu tersembunyi sesuai izin

Klaim COB, Dasbor Pelatihan, Kredensialing, Rapor OPPE, Peer Review, dan Portofolio SKP tidak tampil untuk akun Novi. Ini dinilai PASS karena konsisten dengan izin server, bukan kekurangan navigasi.

## Bukti

- Screenshot dan hasil JSON: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive`
- Regresi Cuti: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\04-regresi-cuti-novi\\CUTI-REG-01.png`
- Responsif: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\diag-mobile\\diag.png`

## Syarat sign-off ulang

1. Tutup ESS-P1-001 sampai ESS-P1-003.
2. Siapkan data UAT untuk appraisal dan pelatihan.
3. Jalankan ulang seluruh 25 menu memakai akun pegawai non-admin.
4. Izinkan transaksi UAT yang dapat dibatalkan untuk membuktikan create → persist → tampil di riwayat → cancel/resolve.
5. Pastikan tidak ada 5xx/403/404 tak tertangani dan verifikasi ulang mobile.

