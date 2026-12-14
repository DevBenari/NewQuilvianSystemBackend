# Ringkasan Live Testing Go-Live — Layanan Mandiri SDM

## Keputusan eksekutif

**BELUM SIAP GO-LIVE PENUH untuk digunakan client.**

UI dan hak akses dasar stabil, tetapi runtime backend memiliki kegagalan job Attendance Scheduler, masih ada satu defect P1 pada navigasi Cuti Saya, dan dua prasyarat data operasional membuat fungsi utama Presensi serta Cuti tidak dapat dipakai. Setelah perbaikan/konfigurasi, wajib dilakukan regression test dan uji persistensi nyata pada UAT.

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
| ESS-P0-000 | P0 | Job Attendance Scheduler berulang kali gagal: `HumanResource:AttendanceScheduler:SystemActorUserId belum dikonfigurasi` | Otomasi presensi tidak dapat dijalankan secara andal | Konfigurasi aktor sistem, jalankan ulang job, dan buktikan status sukses di UAT |
| ESS-P1-001 | P1 | Dari `?form=baru`, klik Cuti Saya tetap mempertahankan query dan layar Ajukan Cuti | Pengguna terjebak di form baru | Perbaiki navigasi agar query dihapus; regression ulang |
| ESS-P1-002 | P1 | Presensi Saya menyatakan Attendance Location belum tersedia | Pegawai tidak dapat check-in/check-out | Aktifkan dan petakan lokasi absensi ke penempatan pegawai |
| ESS-P1-003 | P1 | Endpoint saldo/jenis cuti nyata mengembalikan 0 pilihan | Ajukan Cuti Baru tidak dapat diselesaikan | Siapkan saldo dan jenis cuti untuk populasi client |
| ESS-P2-004 | P2 | Appraisal akun mengembalikan 404 dan UI menampilkan belum ada siklus | Evaluasi/Sanggah belum dapat dipakai end-to-end | Buka siklus dan siapkan lembar penilaian UAT |
| ESS-P2-005 | P2 | Tidak ada kelas pelatihan terbuka | Pendaftaran pelatihan belum dapat dibuktikan | Siapkan sesi UAT terbuka |
| ESS-P4-006 | P4 | Footer mobile menutupi sebagian konten bawah meski tidak ada overflow | Tombol/konten bawah kurang nyaman | Tambahkan ruang bawah atau ubah perilaku footer pada layar sempit |

## Menu di luar cakupan akun Novi

Klaim COB, Dasbor Pelatihan, Kredensialing, Rapor OPPE, Peer Review, dan Portofolio SKP tidak tampil untuk akun Novi. Penyembunyian menu konsisten dengan izin/feature flag, tetapi **bukan bukti bahwa alur menu tersebut siap go-live**.

Audit lanjutan 7 Desember 2026 menemukan:

- akun Dewi Anggraeni valid sebagai non–Super Admin (`isSuperAdmin=false`, `unrestrictedAccess=false`), tetapi tidak memiliki lima menu Pelatihan/Praktik Klinis;
- fixture berprofil Mira Safitri dapat melihat lima menu tersebut, tetapi respons izin server menandainya `isSuperAdmin=true` dan `unrestrictedAccess=true`; seluruh hasil dari fixture itu dibatalkan dan tidak dipakai sebagai bukti sesuai instruksi pemilik;
- Klaim COB tidak diekspos panel karena feature flag BPJS/COB tidak aktif.

Dengan demikian, sign-off laporan ini mencakup **25 menu yang benar-benar terlihat pada akun pegawai Novi**. Lima menu Pelatihan/Praktik Klinis dan satu menu COB tetap **BELUM TERVERIFIKASI dengan akun non–Super Admin yang berhak**. Tidak dilakukan perubahan role, akun, atau permission database untuk memaksakan cakupan.

## Bukti

- Screenshot dan hasil JSON: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive`
- Regresi Cuti: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\04-regresi-cuti-novi\\CUTI-REG-01.png`
- Responsif: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1204-golive\\diag-mobile\\diag.png`
- Log Attendance Scheduler: `C:\\Users\\Admin\\Documents\\Quilvian\\Qulvian\\QuilvianSystemFrontendDev\\test-with-agy\\screenshots\\ssp-1207-nonadmin-audit\\backend-attendance-scheduler-error.txt`

## Syarat sign-off ulang

1. Tutup ESS-P0-000 dan ESS-P1-001 sampai ESS-P1-003.
2. Siapkan data UAT untuk appraisal dan pelatihan.
3. Jalankan ulang seluruh 25 menu memakai akun pegawai non-admin.
4. Sediakan akun klinis non–Super Admin yang sah untuk menguji Dasbor Pelatihan, Kredensialing, Rapor OPPE, Peer Review, dan Portofolio SKP; aktifkan COB hanya bila memang masuk scope rilis.
5. Izinkan transaksi UAT yang dapat dibatalkan untuk membuktikan create → persist → tampil di riwayat → cancel/resolve.
6. Pastikan tidak ada 5xx/403/404 tak tertangani dan verifikasi ulang mobile.

## Pembaruan 7 Desember 2026 — status perbaikan

Rincian, bukti, dan angka uji ulang: [`PLAN-REPAIR-024`](../../../docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md) bagian 10. Tidak ada commit, migration, atau penulisan database.

| ID | Status 7 Des | Keterangan |
|---|---|---|
| ESS-P0-000 | Source diperbaiki; nilai lingkungan menunggu | Worker tidak lagi membuat/mengambil job otomatis tanpa aktor sistem valid (satu log kritis, job manual tetap jalan). Akun service per lingkungan = keputusan `K-01`; 129 job `Failed` lama dapat di-Retry setelah aktor diisi. |
| ESS-P1-001 | **Selesai** | Diperbaiki commit frontend `c774051c1`; regresi CUTI-REG-01 dan uji klik cepat lulus 9/9. |
| ESS-P1-002 | Source diperbaiki; sebagian data menunggu | Akar sebenarnya: penempatan pegawai tanpa rumah sakit (69 dari 79 penempatan aktif), bukan lokasi absensi yang belum ada. Backend kini menurunkan rumah sakit dari unit/departemen: pegawai yang dapat absen mandiri naik dari 10 menjadi 39 dari 63 (termasuk Novi); 24 pegawai yang departemennya belum dipetakan ke unit perlu dilengkapi Bagian SDM. |
| ESS-P1-003 | Data — menunggu `K-03` | DB dev: 0 kebijakan cuti, 0 saldo untuk seluruh pegawai, jenis cuti hanya `LEG_DEFAULT`. |
| ESS-P2-004 | Data — menunggu `K-04` | Siklus appraisal UAT. |
| ESS-P2-005 | Data — menunggu `K-05` | Sesi pelatihan UAT. |
| ESS-P4-006 | **Selesai (frontend)** | ≤767,98 px footer ikut alur halaman, tidak melayang; desktop tidak berubah. |

Koreksi dokumen pada putaran ini: endpoint di laporan Cuti Saya (sebelumnya tercantum `attendance/capture-status`) dan prioritas laporan Daftar Pelatihan, Evaluasi Kinerja, Sanggah Nilai diselaraskan ke **P2 data** sesuai tabel temuan di atas.

Keputusan eksekutif tetap **BELUM SIAP GO-LIVE PENUH** sampai data cuti/appraisal/pelatihan disiapkan, akun service scheduler diisi, dan backend yang memuat perbaikan dijalankan ulang untuk uji UAT.

## Pembaruan 7 Desember 2026 — putaran 3 (data operasional & perbaikan sistem)

Atas izin pengguna, data diisi **lewat API aplikasi** (superadmin) dan backend `:7184` dijalankan ulang dari build terbaru. Rincian: [`PLAN-REPAIR-024`](../../../docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md) bagian 11.

| ID | Status putaran 3 | Keterangan |
|---|---|---|
| ESS-P0-000 | **Selesai** | Akun sistem `sistem.penjadwal` dibuat otomatis saat startup dan dipakai scheduler presensi; job harian 6 Des yang dulu gagal kini selesai diproses. |
| ESS-P1-002 | **Selesai** | 7 unit organisasi dibuat di RS utama; lokasi absensi tersedia untuk 63/63 pegawai berpenempatan aktif. |
| ESS-P1-003 | **Selesai, dengan prasyarat jadwal** | Fitur baru *Buka Periode Hak Cuti* + 8 jenis cuti standar UU; periode 2026 dibuka (11 pegawai × 12 hari; 43 lainnya belum 12 bulan kerja). Pilihan cuti & saldo tampil; **hitung hari cuti masih menunggu roster dinas/jadwal tetap pegawai** (belum ada roster Desember untuk siapa pun). |
| ESS-P2-004 | **Selesai** | Bug: siklus kinerja tidak pernah bisa disimpan (keterangan teks ditulis ke kolom JSON). Diperbaiki; siklus `PK-2026-UAT` berjalan, lembar penilaian tampil. |
| ESS-P2-005 | **Selesai** | Kelas "Kelas BHD Desember 2026 (UAT)" membuka pendaftaran. |
| ESS-P4-006 | Ditutup | Perubahan footer ponsel sudah di-commit pengguna (`fe07422a9`); pengembangan ponsel lanjutan dihentikan atas arahan pengguna. |

Uji ulang akun Novi: API 6/7 PASS (gagal hanya kalkulasi hari cuti karena roster), browser 5/5 PASS. Keputusan eksekutif: **siap UAT lanjutan**; go-live penuh menunggu roster dinas/jadwal pegawai, hak akses `LeaveEntitlementPeriod : Create` untuk Bagian SDM, akun klinis non-admin (K-06), dan keputusan COB (K-07).

## Pembaruan 8 Desember 2026 — putaran 4 (jadwal default non-shift)

Atas persetujuan pengguna, jadwal default **Senin–Jumat 08.00–17.00, Sabtu–Minggu libur** diterbitkan lewat alur roster resmi untuk 27 pegawai non-shift (Human Resource, Pendaftaran, Finance, Rekam Medis, Teknologi Informasi, Logistik dan Gudang, Direksi), berlaku 14 Des 2026–31 Jan 2027. Bug "Terapkan Pola" roster (HTTP 500) ikut diperbaiki. Uji akun Yudha (HR): jadwal tampil, Cuti Tahunan Senin–Jumat = 5 hari dan Jumat–Senin = 2 hari (akhir pekan tidak dihitung), presensi siap — 5/5 PASS. Sisa: roster pegawai shift oleh Kepala Ruangan, dan **hari libur nasional belum diisi** di Kalender Kerja (25 Des & 1 Jan masih hari kerja). Rincian: [`PLAN-REPAIR-024`](../../../docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md) bagian 12.

## Pembaruan 8 Desember 2026 — putaran 5 (libur nasional)

Libur nasional 2026 (17 hari) dan 2027 (18 hari) sesuai SKB 3 Menteri diisi di Kalender Kerja (kalender 2027 dibuat). Bug resolver yang membuat jadwal roster tidak membaca kalender RS diperbaiki. Uji akun Yudha: cuti 24–28 Des = 2 hari dan 31 Des–4 Jan = 2 hari (libur nasional + akhir pekan dikecualikan), 25 Des tertandai Natal — API 8/8 dan browser 2/2 PASS; regresi Novi 5/5 PASS. Cuti bersama belum diisi (menunggu keputusan). Rincian: [`PLAN-REPAIR-024`](../../../docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md) bagian 13.

## Pembaruan 8 Desember 2026 — putaran 6 (jam dinas Perubahan Jadwal)

Jam dinas hasil pengajuan Perubahan Shift yang diterapkan tidak lagi meleset 7 jam (dulu shift 08.00 tersimpan sebagai 15.00 WIB). Jalur roster sudah benar sejak awal; hanya penerapan Perubahan Jadwal yang keliru, dan belum ada data DB dev yang terdampak. Uji unit baru + 44/44 uji penjadwalan PASS, QBE PASS, regresi API Yudha 8/8 PASS. Uji ujung-ke-ujung di DB dev (atas izin pengguna): Yudha mengajukan masuk Sabtu 9 Jan 2027, Hartini menyetujui, roster otomatis berubah menjadi Jam Kantor 08.00–17.00 WIB — API 10/10 dan browser 2/2 PASS. Definisi workflow Perubahan Jadwal ternyata belum ada dan dibuat (satu tahap: atasan langsung). Temuan baru menunggu keputusan: workflow Tukar Shift belum ada, baru 13/63 pegawai punya atasan langsung, pegawai kantor terjadwal masuk pada libur nasional, label "Dinas" pada hari libur, nomor pengajuan tidak terbaca. Rincian: [`PLAN-REPAIR-024`](../../../docs/plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md) bagian 14.
