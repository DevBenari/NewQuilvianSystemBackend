# Laporan Kesiapan — Modul Laboratorium, slice `S21-1`

| Field | Nilai |
| --- | --- |
| Slice | `S21-1` — jalan pintas **Daftarkan Pasien Baru** dari layar Penerimaan Sampling/Specimen ke halaman Tambah Pasien milik Manajemen Pasien, lalu kembali dengan pasien baru terpilih (gelombang `MVP-18`) |
| Tanggal audit | 2026-12-08 |
| Sifat | **Audit read-only** lewat `verify-module-readiness`. Nol berkas ditulis dan nol akses database saat audit. Laporan ini disampaikan di sesi pada hari yang sama, lalu disimpan ke berkas atas permintaan pemilik modul |
| Blueprint | `LAB-BP-001` — manifest rev 135 (`approved-with-pending-reconciliation`), keputusan rev 149 (`LAB-DEC-299`..`309`), roadmap frontend rev 98, roadmap backend rev 138, traceability rev 185 |
| Kontrak berlaku | `LAB-INT-v1` r7 (`INT-11`) dan `LAB-PERM-v1` rev 20 — keduanya `approved` 2026-12-08. `LAB-API-v1` r51, `LAB-VAL-v1` r23, `LAB-STATE-v1` r13 tidak berubah |
| Backend SHA | `1a112875` (HEAD saat audit; `FE-LAB-63`/`64` tidak mengubah backend) |
| Frontend SHA | `583d7e3a1` + working tree 9 berkas (+1.065/−16), identik dengan akhir `FE-LAB-64`; belum di-commit |
| Bukti basi (`STALE`) | **Tidak ada.** Hash kesembilan dokumen terkunci dihitung ulang dan seluruhnya sama dengan bagian *Hash masukan* traceability rev 185 |
| Masukan task | Laporan `task/report/frontend/FE-LAB-63.md` dan `FE-LAB-64.md` |

## VERDICT: `NOT_READY`

**Bagian Laboratorium sudah selesai dan terbukti dengan API tiruan, tetapi jalan pintas ini
belum boleh dirilis.**

Ada tiga prasyarat rilis yang diputuskan sendiri lewat `LAB-DEC-307` dan `LAB-DEC-309`, dan
pada saat audit ketiganya belum terpenuhi:

- Tambah Pasien masih menyimpan lewat jalur kiosk (`FE-EXT-01` belum dikerjakan).
- Belum ada bukti penolakan 403 dengan akun nyata (`T-S21-08`).
- Permintaan persetujuan ke pemegang Manajemen Pasien (`LAB-COORD-024`) belum tercatat
  diajukan.

Contoh dampaknya bila dirilis sekarang: seorang Analis yang memegang izin `Patient : Create`
menekan **Daftarkan Pasien Baru**, mengisi data pasien di halaman Tambah Pasien, lalu menekan
Simpan. Halaman itu masih memanggil `POST /patients` yang hanya terbuka bagi kiosk dan
superadmin, sehingga Simpan ditolak 403. Isian Penerimaan yang ditinggalkannya juga sudah
hilang.

---

## Pembaruan sesudah audit (2026-12-08, hari yang sama)

Verdict di atas tetap berlaku. Pembaruan ini hanya mencatat langkah yang sudah diambil sejak
audit. **Terakhir diperiksa ulang 2026-12-08**, sesudah decision log rev 152 (closure pass putaran 39,
tidak menyentuh `S21-1`), traceability rev 192, dan manifest rev 147.

| Butir audit | Keadaan sekarang |
| --- | --- |
| `B1` — `LAB-COORD-024` belum diajukan | **Berkas permintaan sudah disusun dan dibukukan**: `LAB-REQ-026` (`approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md`), decision log rev 150, manifest rev 136 (`approval_requests_open`). **Pengiriman ke pemegang Manajemen Pasien lewat Rivenjxv belum tercatat, dan jawabannya belum ada.** `B1` belum tertutup sampai ada jawaban. Per pemeriksaan ulang: **jawaban belum ada**. Status penahannya tercatat sejak decision log rev 151, tetap di rev 152 (baris `LAB-COORD-024` dan catatan Fact *Status pelaksanaan `MVP-18`*) dan di manifest `active_blockers` |
| Pembukuan status `T-S21` di matriks uji | **Ditutup.** `testing/acceptance-test-matrix.md` rev 24: delapan Lulus (`T-S21-01`, `02`, `04`, `06`, `07`, `09`, `10`; `T-S21-05` dengan alamat kembali tiruan), `T-S21-03` Lulus sebagian, `T-S21-08` Belum. Hash baru dibukukan di traceability rev 186 dan dicatat di manifest rev 136 |
| `B2` — `FE-EXT-01` | **Belum berubah: `BLOCKED`, belum dikerjakan, belum berlaporan.** Kini dihitung di ringkasan task `roadmap/frontend-roadmap.md` (rev 103: 66 task, 2 `BLOCKED` — `FE-EXT-01`, `FE-EXT-02`). `roadmap/backend-roadmap.md` rev 140 menegaskan bahwa bila `LAB-REQ-026` disetujui, `FE-EXT-01` dan `FE-EXT-02` **tidak membutuhkan perubahan backend** — satu-satunya penahannya persetujuan |
| `B3` — pemegang `Patient : Create` | **Tidak berubah.** Jabatan pemegangnya di devYoga dan produksi belum diketahui; langkah rilis `MVP-18c` no. 2 (Role Access) belum dimulai |
| `B4` — `T-S21-08` | **Tidak berubah.** 0 dari 3 peran; menunggu `B2` dan `B3` |
| Pemeriksaan ulang bukti | **Tidak ada bukti basi.** Kesembilan hash masukan *Traceability `MVP-18`* sama dengan berkasnya (traceability rev 190–192). Hash decision log berganti ke `8554ea1b…` karena rev 152 (closure pass putaran 39, penahan go-live `MVP-9d`/`MVP-10c`, `LAB-DEC-310`..`317`; tidak menyentuh `S21-1`), dan sudah dibukukan di traceability rev 192; sebelumnya `af539205…` (rev 151, nol keputusan baru); kedua kontrak tidak berubah sejak dikunci. Source tidak bergeser: BE `1a112875`, FE `583d7e3a1` + working tree 9 berkas yang sama, belum di-commit |
| Dokumen status | Saling cocok: decision log rev 152, manifest rev 147, `frontend-roadmap.md` rev 103, `backend-roadmap.md` rev 141, `traceability.md` rev 192 (tabel *Status gelombang*: `MVP-18a` `BLOCKED`, `MVP-18b` selesai pada kode, `MVP-18c` belum dimulai) |

---

## 1. Skor per dimensi

| Dimensi | Bobot | Skor | Bukti | Gap |
| --- | ---: | ---: | --- | --- |
| Fondasi | 15 | 90 | 9/9 hash sama; `F21-1`..`F21-7` dan dua kontrak `approved` 2026-12-08 | `LAB-COORD-024` belum disetujui, dan saat audit belum ada berkas permintaannya di `approval-requests/` |
| Backend | 15 | 100 | `PatientController.cs#CreatePatientForAdmin@1a112875` memakai `[AccessPermission("Patient","Create")]`; backend Lab tidak menulis `Patient` sama sekali; pencarian pasien Lab menyaring `IsActive && !IsDelete` | Tidak ada; backend memang tidak berubah |
| Frontend | 25 | 78 | 7 dari 9 FR "Terpenuhi pada kode" (`FR-23.1`–`23.6`, `FR-23.9`) | `FR-23.7` (`FE-EXT-01`) dan `FR-23.8` (`FE-EXT-02`) belum dikerjakan; keduanya milik Manajemen Pasien |
| Integrasi/runtime | 20 | 35 | Arah pergi `INT-11` terbukti: token prefill cocok dengan pola halaman Tambah Pasien, dan isian dibaca `use-master-data-patient-editor.jsx` baris 101–105 | Tambah Pasien masih `POST /patients` (kebijakan `KioskRead`), sehingga non-admin ditolak 403 saat Simpan; `returnTo` dibuka tanpa ID pasien (baris 127–128, 156); arah kembali baru terbukti dengan alamat tiruan; nol uji dengan backend asli |
| Verifikasi | 25 | 70 | Uji `T-S21`: 9 dari 10 lulus (`01`–`07`, `09`, `10`). E2E 22/22 dan unit 48/48 (diulang saat audit). Kontrol mutasi tertangkap; build lulus | `T-S21-08` (akun nyata, syarat rilis `LAB-DEC-309`) belum dijalankan: 0 dari 3 peran |
| **Total** | **100** | **72** | | |

Skor 72 mencerminkan **kemajuan kode**, bukan kesiapan rilis. Verdict tetap `NOT_READY` karena
syarat rilis yang diputuskan sendiri belum terpenuhi.

## 2. Blocker, diurutkan menurut dampak

| # | Kelompok | Blocker | Dampak bila diabaikan | Pemilik | Diarahkan ke |
| --- | --- | --- | --- | --- | --- |
| `B1` | Integrasi | `LAB-COORD-024` butir 1 belum diajukan secara tercatat, dan pemegang Manajemen Pasien belum diketahui | `FE-EXT-01` tidak bisa dimulai, jadi seluruh rilis tertahan | Yoga Aji Pratama, lewat Rivenjxv | Susun berkas permintaan persetujuan (sesudah audit: `LAB-REQ-026`, lihat bagian pembaruan) |
| `B2` | Integrasi / Keamanan | `FE-EXT-01`: Tambah Pasien harus menyimpan lewat `POST /patients/admin` | Tanpa ini, setiap petugas non-admin yang lolos tombol ditolak 403 saat Simpan, dan isian Penerimaannya sudah hilang | Pemegang Manajemen Pasien | Satu task builder frontend (`FE-EXT-01`), sesudah `B1` disetujui |
| `B3` | Data/konfigurasi | Belum diketahui jabatan mana yang memegang `Patient : Create` di devYoga maupun produksi. Tidak ada seeder yang memberikannya. Administrator akan kehilangan Simpan sesudah `FE-EXT-01` (`F38-3`) | Jabatan tanpa izin ini selalu melihat tombol nonaktif (aman, tetapi tidak berguna); Administrator yang dulu bisa menyimpan tidak lagi bisa | Admin rumah sakit / Yoga Aji Pratama | Langkah rilis `MVP-18c` no. 2 (Role Access); butuh instruksi eksplisit |
| `B4` | Keamanan / Verifikasi | `T-S21-08` belum dijalankan: (a) Dokter Umum sebelum dan sesudah, (b) Analis ditolak 403 untuk `POST /patients/admin`, (c) SuperAdmin berhasil | `LAB-DEC-309` menjadikan bukti ini syarat rilis | Yoga Aji Pratama + akun uji | `MVP-18c` no. 1 dan 4, sesudah `B2` dan `B3` |

## 3. Kondisi yang tidak memblokir (dicatat)

| Hal | Status saat audit | Mitigasi |
| --- | --- | --- |
| `FE-EXT-02` (alamat kembali membawa ID pasien) | Belum dikerjakan; `LAB-DEC-305` mengizinkannya menyusul | Sebelum ada, layar menampilkan "Pasien belum dipilih — cari kembali" (terbukti di E2E). Verifikasi akhir `FE-LAB-64` dilakukan sesudah `FE-EXT-02` |
| Risiko penggabungan dini | Bila `FE-LAB-63` di-commit dan digabung sebelum `FE-EXT-01`, terjadi 403 seperti di `B2` | Tahan commit/merge `FE-LAB-63`/`64` sampai `FE-EXT-01` siap (`F21-4`) |
| Isi formulir Tambah Pasien | Isian awal di formulir Manajemen Pasien baru terbukti lewat kode dan isi `sessionStorage`, belum lewat tampilan | Tambahkan pengamatan ini ke UAT `T-S21-08` |
| Pembukuan matriks uji | Kolom status `T-S21` di `acceptance-test-matrix.md` masih "Belum"; berkas ini terkunci hash, sehingga tidak disunting saat delivery | **Ditutup sesudah audit** (matriks rev 24, traceability rev 186). Penyimpangan `FE-LAB-64` pada `use-lab-patient-registration-form.jsx` tercatat di laporan task `FE-LAB-64` |
| `06-readiness-assessment.md` | Rev 4 (September) tidak mencakup `S21-1` | Laporan ini disimpan sebagai berkas tersendiri |

## 4. Yang sudah benar-benar terbukti

- Pemeriksaan izin ketat: tombol hanya aktif bila izin `Patient : Create` benar-benar ada;
  saat izin masih dimuat atau gagal dimuat, tombol nonaktif.
- Data pribadi (nama, NIK, tanggal lahir) tidak muncul di alamat halaman; isian dibawa lewat
  `sessionStorage` dengan token acak.
- Konfirmasi muncul sebelum isian Penerimaan hilang.
- Pasien dipilih otomatis hanya bila ID-nya sama persis dengan hasil pencarian.
- ID pasien di alamat tidak langsung menjadi pasien pendaftaran (`ignoreUrlPatient`).
- Jalur kiosk tidak berubah.
- Laboratorium tidak menulis data pasien, baik di backend maupun frontend.

Semua butir di atas diuji dengan API tiruan dan kontrol mutasi, dan masih berlaku pada working
tree saat audit.

## 5. Langkah berikutnya

1. Ajukan permintaan persetujuan `LAB-COORD-024` (butir 1 dan 2) ke pemegang Manajemen Pasien
   lewat Rivenjxv. Berkasnya sudah ada (`LAB-REQ-026`); yang tersisa adalah pengiriman dan
   jawabannya. Langkah ini menutup `B1` dan membuka `B2`.
2. Kerjakan `FE-EXT-01`, lalu `FE-EXT-02`, dengan `build-module-frontend` sesudah disetujui.
3. Jalankan langkah rilis `MVP-18c`: Role Access dan bukti 403 / UAT `T-S21-08`. Langkah ini
   butuh instruksi eksplisit dan sandi akun uji.
4. Sesudah ketiganya, jalankan ulang `verify-module-readiness` untuk `S21-1`.
