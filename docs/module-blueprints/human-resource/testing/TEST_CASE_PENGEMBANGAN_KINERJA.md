# Test Case — Menu Pengembangan & Kinerja

| Field | Nilai |
| --- | --- |
| Tanggal disusun | Selasa, 1 Desember 2026 |
| Menu | Sumber Daya Manusia › **Pengembangan & Kinerja** — Penilaian Kerja (8 layar) dan Pendidikan & Pelatihan RS / Diklat (8 layar) |
| Tujuan | Menilai kesiapan go-live: 16 layar bisa dibuka, alur bisnis berjalan dari awal sampai akhir, angka tersimpan benar, form menolak isian salah seperti backend, izin per peran benar, dan bahasa layar jelas untuk petugas rumah sakit |
| Dipakai untuk | (1) uji otomatis oleh agen di Chrome headed dan (2) lembar UAT — kolom "Langkah" dan "Hasil yang diharapkan" bisa diikuti penguji manusia |
| Lingkungan | Frontend `http://localhost:3000` (build produksi, branch `HamzahV2`, HEAD `9c9fa3b0a` + perbaikan), backend `https://localhost:7184` (build scratch, branch `MHamzah`, HEAD `46cd71a0` + perbaikan), DB dev `QuilvianNewDevHamzah` |
| Perbaikan terkait | [PLAN-REPAIR-014](../docs/plan-repair/plan-repair-014-pengembangan-kinerja-siap-go-live.md) (M1–M13) |
| Status | **Lulus** sesudah PLAN-REPAIR-014 per 1 Desember 2026, 0 FAIL; data & keputusan yang masih harus disiapkan RS ada di bagian 4.3–4.4 |

## 1. Cakupan

| Grup | Layar (label menu → alamat) |
| --- | --- |
| Penilaian Kerja (8) | Sasaran Kinerja `performance/cycles`, Indikator Individu `performance/kpi-catalogs`, Evaluasi Atasan `performance/appraisals`, Hasil Penilaian `performance/dashboard`, Tindak Lanjut (PIP) `performance/pip`, Sidang Kalibrasi Manajemen RS `performance/calibration`, Jenjang Karier Klinis PK I-V `performance/clinical-ladder`, Sanggah Banding Nilai Kinerja `performance/disputes` |
| Diklat (8) | Dasbor Pelatihan & Radar `learning/dashboard`, Master Aturan Wajib STARKES `learning/mandatory-rules`, Manajemen Sesi & Kelas Diklat `learning/sessions`, Meja Asesmen Teori & OSCE `learning/assessments`, Registri Portofolio e-Sertifikat `learning/certificates`, Rencana Tahunan TNA & Anggaran `learning/annual-plans`, Tata Kelola Ikatan Dinas Retensi `learning/bonds`, Portofolio 50 SKP Plataran Sehat `learning/skp-tracker` |

Semua alamat berawalan `/corporate/hrd/`. Di luar cakupan: tab pegawai di Ruang Kerja Saya (Evaluasi Kinerja,
Sanggah Nilai, Dasbor Pelatihan, Portofolio SKP), OPPE/FPPE, dan alur ujung-ke-ujung yang menulis DB.

## 2. Akun, data, dan aturan uji

| Hal | Keterangan |
| --- | --- |
| Akun admin | `superadmin` — semua izin, tanpa data pegawai |
| Akun pegawai berizin penuh | `hrB_penyetuju` (Mira Safitri) — punya data pegawai dan semua izin; dipakai untuk uji alur |
| Akun tanpa izin modul | `bukanAtasan_nonAdmin`, `atasan` (UAT PKB) |
| Data DB dev saat uji | Hanya 12 indikator KPI dan 5 aturan pelatihan wajib. **Siklus, penilaian, sesi kalibrasi, PIP, jenjang klinis, sanggahan, rencana pelatihan, sesi, peserta, sertifikat, ikatan dinas, dan SKP masih 0 baris** — alur diuji dengan data GET tiruan berbentuk DTO backend |
| Tombol simpan/kirim | **Tidak menulis DB.** Setiap POST/PUT/PATCH/DELETE dari browser dicegat; isi kiriman dicocokkan dengan DTO backend lalu dijawab tiruan. Uji API langsung memakai ID acak sehingga ditolak sebelum penyimpanan |
| Gagal otomatis | Galat server 5xx, galat JavaScript halaman, atau teks "Request failed with status code" |
| Skrip | `QuilvianSystemFrontendDev/test-with-agy/scripts/pk-1201-*.mjs`; screenshot `test-with-agy/screenshots/pk-1201/` |

Prioritas: **P0** layar terbuka / data tersimpan benar / alur tidak buntu · **P1** aturan bisnis, izin, isi kiriman ·
**P2** validasi "data ngasal" · **P4** tampilan dan bahasa · **P5** kenyamanan.

## 3. Test case

### 3.1 Umum (semua layar)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 | P0 | Login `superadmin`, buka 16 layar, klik tab dan tombol Buat/Tambah di hero | Semua terbuka tanpa galat; modal Buat terbuka |
| UM-02 | P0 | Ulangi dengan `hrB_penyetuju` | Sama; layar pegawai menampilkan "Belum ada siklus penilaian yang sedang berjalan" bila belum ada siklus |
| UM-03 | P1 | Login `bukanAtasan_nonAdmin` dan `atasan`; lihat sidebar; ketik langsung 16 alamat | Grup tidak tampil; setiap layar menolak dengan pesan "belum punya hak", tanpa data dan tanpa galat |
| UM-04 | P4 | Baca teks di layar dan modal | Tanpa kode aturan "(VR-…)", "(PRF-B…)", kata "server/backend", atau fitur yang "belum tersedia" |
| UM-05 | P4 | Buka modal form | Dialog ≥ 600 px, label rata kiri, teks pengantar tampil |
| UM-06 | P4 | Buka 16 layar pada lebar 390 px | Tidak ada elemen yang membuat halaman bergeser ke samping |

### 3.2 Penilaian Kerja

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| K01 | P0 | Sasaran Kinerja | Siklus berstatus Draf → klik **Buka Penetapan Sasaran** → konfirmasi | Tombol pindah tahap ada; POST `cycles/{id}/transition` `{newStatus:"GOAL_SETTING"}` |
| K02 | P2 | Sasaran Kinerja | Buat Siklus kosong; lalu akhir siklus sebelum mulai | Simpan nonaktif; "Akhir siklus tidak boleh sebelum mulai siklus." |
| K03 | P1 | Sasaran Kinerja | Buat Siklus lengkap (6 tanggal) | POST `cycles` sesuai `CreatePerformanceCycleRequestDto` |
| K04 | P2 | Sasaran Kinerja | Tetapkan Sasaran: lihat baris bawaan, isi 3 indikator bobot 40 / 30,5 / 29,5, target 92,5 | 3 baris; siklus terbuka terisi otomatis; petunjuk 3–10 butir; POST 3 butir dengan angka pecahan |
| K05 | P1 | Sasaran Kinerja | Ketik/tempel target 92,5 | Tersimpan 92,5, bukan 925 |
| K06 | P1 | Evaluasi Atasan | Penilaian Saya Draf → Isi Penilaian Diri → nilai 5 tanpa bukti | Kirim nonaktif; "Wajib diunggah untuk nilai 5." tanpa kode aturan |
| K07 | P1 | Evaluasi Atasan | Capaian 92,5 | Tersimpan 92,5 |
| K08 | P1 | Evaluasi Atasan | Penilaian diri lengkap | POST `self-submit` 3 butir `{metricCatalogId, actualValue, ratingScore}` |
| K09 | P1 | Evaluasi Atasan | Lembar dikembalikan atasan berikutnya | Status "Perlu Revisi", catatan revisi, tombol Isi Penilaian Diri |
| K10 | P1 | Evaluasi Atasan | Lembar Dirilis → Tanggapi Hasil | Tombol Tanggapi & Ajukan Sanggahan; POST `acknowledge` |
| K11 | P1 | Evaluasi Atasan | Tab Penilaian Bawahan → Nilai | Nilai hanya untuk "Penilaian Diri Terkirim", Tinjau untuk "Dinilai Atasan"; POST `manager-assess` |
| K12 | P2 | Evaluasi Atasan | Tinjau → Minta Revisi tanpa catatan | Simpan nonaktif sampai catatan diisi |
| K13 | P4 | Evaluasi Atasan | Cari tombol Umpan Balik Sejawat | Tidak tampil (belum ada di server) |
| K14 | P0 | Sidang Kalibrasi | Buat sesi → muat ulang → Finalisasi | Sesi tetap ada; finalisasi mengirim rilis = ya; sesudahnya tombol **Rilis Hasil** |
| K15 | P2 | Sidang Kalibrasi | Kalibrasi Skor dengan justifikasi 20 karakter, lalu 90 karakter | Nonaktif + pesan 50 karakter; lalu aktif dan terkirim |
| K16 | P1 | Sidang Kalibrasi | Skor kalibrasi 87,5 | Tersimpan 87,5, bukan 100 |
| K17 | P1 | Sidang Kalibrasi | Lihat tombol Kalibrasi Skor per baris | Seluruh lembar siklus tampil; tombol hanya pada lembar siap (bukan Draf / Penilaian Diri Terkirim) |
| K18 | P1 | Tindak Lanjut | Ringkasan, Terbitkan PIP dari penilaian Kurang, Logbook | POST `issue-contract` & `weekly-logs` sesuai DTO |
| K19 | P2 | Jenjang Karier | Ajukan PK I → PK III, lalu PK II | Pesan "satu tingkat di atas"; POST `apply` |
| K20 | P1 | Jenjang Karier | Daftar komite → Putusan Komite | Nonaktif tanpa catatan; POST `verdict` |
| K21 | P1 | Sanggahan | Ajukan sanggahan atas nilai Dirilis | Nonaktif kosong; POST `disputes/submit` |
| K22 | P1 | Sanggahan | Putusan Nilai Direvisi, skor 72,5 | POST `adjudicate` `{newFinalScore:72.5}` |
| K23 | P1 | Hasil Penilaian | Dasbor dengan data | Pegawai dinilai, PIP berjalan, siklus aktif, sebaran |
| K24 | P4 | Sasaran Kinerja | Buka modal Tetapkan Sasaran | Lebar ≥ 600 px, label rata kiri, teks pengantar tampil |

### 3.3 Pendidikan & Pelatihan RS (Diklat)

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| D01 | P1 | Aturan Wajib | Tambah kosong lalu lengkap; Ubah | Nonaktif kosong; POST `mandatory-rules`; kode terkunci saat Ubah |
| D02 | P1 | Rencana Tahunan | Buat rencana; selesai sebelum mulai lalu benar | Pesan urutan tanggal; POST sesuai DTO |
| D03 | P1 | Rencana Tahunan | Ajukan, Setujui, Tolak tanpa alasan | POST submit/approve; Tolak nonaktif tanpa alasan |
| D04 | P1 | Sesi | Buat sesi tanpa jadwal | Simpan nonaktif |
| D05 | P1 | Sesi | Buka Pendaftaran; Presensi → Catat Masuk | POST `open-registration` & `check-in` |
| D06 | P0 | Asesmen | Nilai post-test 62,5 (batas 75) | Tersimpan 62,5 (Belum Lulus), bukan 100 |
| D07 | P0 | Asesmen | Tab **Sertifikat** → Terbitkan Sertifikat | Tombol hanya untuk peserta lulus yang belum bersertifikat; POST `certificates/issue` |
| D08 | P1 | Registri | Kirim Pengingat; Pendamping Jaga | POST `broadcast-alerts` & `shift-buddy-safeguard` |
| D09 | P1 | Ikatan Dinas | Buat kontrak, ditanggung RS > total | Pesan batas biaya; POST sesuai DTO |
| D10 | P0 | Ikatan Dinas | Wanprestasi faktor pengali 1,5 | Tersimpan 1,5, bukan 5 |
| D11 | P1 | Portofolio SKP | Catat kegiatan 0,5 SKP | Tersimpan 0,5, bukan 5 |
| D12 | P1 | Dasbor Pelatihan | Dasbor dengan data | Dipantau, kritis H-30, kedaluwarsa, sesi mendatang |

### 3.4 Backend lewat API (tanpa menulis DB)

| ID | Endpoint | Hasil yang diharapkan |
| --- | --- | --- |
| API-01 | `GET performance/cycles` | 200 |
| API-02 | `POST performance/cycles/{acak}/transition` | 404 "tidak ditemukan" (endpoint baru ada) |
| API-03/04 | `GET performance/calibration/sessions[?cycleId]` | 200 array |
| API-05 | `GET performance/calibration/appraisals?cycleId` | 200 array |
| API-06 | `POST calibration/override-score` justifikasi 20 karakter | 400 "minimal 50 karakter" |
| API-07 | `POST calibration/override-score` skor 120 | 400 (tanpa simpan) |
| API-08 | `POST calibration/sessions/{acak}/finalize` | 400 "tidak ditemukan" |
| API-09 | `POST goals/cascading` 1 butir | 400 "3 sampai 10 butir" |
| API-10 | `GET training/certificates/sessions/{acak}/candidates` | 200 array |
| API-11 | `POST training/certificates/issue` peserta acak | 404 |

## 4. Hasil uji

### 4.1 Uji awal (sebelum perbaikan, HEAD frontend `9c9fa3b0a`, backend `46cd71a0`)

| Kelompok | Hasil | Catatan |
| --- | --- | --- |
| Sapuan P0 (UM-01/02) | 16/16 layar terbuka, 0 galat 5xx | PERIKSA wajar: superadmin tanpa data pegawai (403), belum ada siklus (404) |
| Izin (UM-03) | 14/17 PASS per akun (2 akun) | Jenjang Karier, Sanggahan, SKP tampil kosong tanpa pesan (M11) |
| Penilaian Kerja K01–K23 | 11 PASS, **12 FAIL** | K01, K04–K07, K09, K13–K17, K22 → M1–M10 |
| Diklat D01–D12 | 8 PASS, **4 FAIL** | D06 (62,5→100), D07 (tidak bisa terbit sertifikat), D10 (1,5→5), D11 (0,5→5) |
| Ponsel 390 px (UM-06) | 16/16 PASS | — |

### 4.2 Uji akhir (sesudah PLAN-REPAIR-014, working tree belum di-commit)

| Kelompok | Skrip | Hasil |
| --- | --- | --- |
| Sapuan P0 superadmin (UM-01) | `pk-1201-01-sweep.mjs superadmin` | 28 titik: 23 PASS, 5 PERIKSA, **0 FAIL** — PERIKSA = 403 "belum terhubung dengan data pegawai" (wajar untuk superadmin); layar Kalibrasi tidak lagi 403 |
| Sapuan P0 pegawai (UM-02) | `pk-1201-01-sweep.mjs hrB_penyetuju` | 28 titik: 26 PASS, 2 PERIKSA, **0 FAIL** — PERIKSA = 404 "Belum ada siklus penilaian yang sedang berjalan" (DB dev belum punya siklus) |
| Izin (UM-03) | `pk-1201-02-izin.mjs` | `bukanAtasan_nonAdmin` 17/17, `atasan` 17/17 (sidebar 0/16, 16 alamat menolak dengan pesan); `hrB_penyetuju` sidebar 16/16 |
| Penilaian Kerja K01–K24 (UM-04/05) | `pk-1201-03-kinerja.mjs` | **24/24 PASS** |
| Diklat D01–D12 | `pk-1201-04-diklat.mjs` | **12/12 PASS** |
| Ponsel 390 px (UM-06) | `pk-1201-05-mobile.mjs` | 16/16 PASS |
| Backend API tanpa tulis DB | `pk-1201-06-api.mjs` | 11/11 PASS |
| DB dev tidak tertulis | `pk-1201-db.py pk-1201-db-counts.sql` sebelum & sesudah | 18 tabel modul, jumlah baris sama (12 KPI, 5 aturan wajib, lainnya 0) |
| Pemeriksaan kode | ESLint, pemeriksa CSS, unit test, `npm run build`, build backend | 0 masalah; 0 temuan; 0 regresi dibanding HEAD (2 test lain hanya SKIP di salinan HEAD); build FE & BE berhasil — rincian di PLAN-REPAIR-014 bagian 4 |

### 4.3 Yang perlu disiapkan sebelum dipakai klien (data & konfigurasi, bukan kode)

| No | Hal | Kenapa penting | Siapa |
| ---: | --- | --- | --- |
| 1 | **Atasan langsung setiap pegawai** (menu Atasan Langsung) lengkap dan aktif | Penilaian diri ditolak "Atasan langsung Anda belum tercatat" bila relasi atasan kosong; atasan kedua menentukan siapa yang meninjau | Bagian SDM |
| 2 | **Katalog KPI** (12 indikator contoh saat ini) ditinjau dan dilengkapi per profesi | Sasaran pegawai hanya bisa memilih indikator aktif dari katalog; minimal 3 indikator per pegawai | Bagian SDM + Komite Mutu |
| 3 | **Aturan pelatihan wajib** (5 contoh saat ini) disesuaikan kebijakan Diklat RS (BHD, PPI, APAR, dst.) | Dipakai radar kedaluwarsa dan syarat kredensial | Diklat |
| 4 | **Hak akses per jabatan** (Departemen × Jabatan) untuk 4 kelompok izin Penilaian Kerja dan 10 kelompok izin Diklat | Akun pegawai biasa saat uji tidak punya izin satu pun; pegawai perlu `PerformanceAppraisal: ViewOwn/SelfAssess/Acknowledge` dan `PerformanceCalibration: SubmitDispute`, atasan perlu `ViewSubordinates/ManagerAssess/SecondLineReview`, komite perlu `PerformanceCalibration: ViewCalibration/ManageCalibration` | Admin sistem |
| 5 | **Alamat verifikasi sertifikat** diatur di konfigurasi backend `HumanResource:Learning:CertificateVerificationBaseUrl` (kosong = tidak dicetak); penerbit bawaan kini "Bagian Pendidikan dan Pelatihan {nama situs utama RS}" | Isi alamat halaman verifikasi RS bila ingin tercetak di PDF; pastikan nama situs utama di master Struktur Organisasi benar karena dipakai sebagai kop sertifikat | Tim TI + Diklat |
| 6 | Siklus pertama dibuat lewat **Sasaran Kinerja → + Buat Siklus**, lalu **Buka Penetapan Sasaran** dan **Buka Penilaian** | Pegawai baru bisa mengisi penilaian diri pada tahap Penetapan Sasaran/Penilaian Berjalan | Bagian SDM |

### 4.4 Sisa pekerjaan — dikerjakan 1 Desember 2026 (pengguna: "ikuti rekomendasi Anda")

Rincian, penyimpangan, dan angka uji ada di [PLANNING_PENGEMBANGAN_KINERJA_SISA_GO_LIVE.md](../docs/PLANNING_PENGEMBANGAN_KINERJA_SISA_GO_LIVE.md) bagian 10.

| No | Hal | Hasil |
| ---: | --- | --- |
| S1 | Pendaftaran peserta pelatihan belum punya layar | ✅ Layar pegawai **Daftar Pelatihan** (Ruang Kerja Saya › Kinerja & Diklat): kelas dibuka, pendaftaran saya, persetujuan tim (hanya atasan langsung aktif); Sesi Pelatihan › **Pendaftar** untuk validasi Diklat; `ess-submit` kini memakai profil akun login (dulu dari body) |
| S2 | e-Sertifikat tanpa berkas | ✅ PDF dibuat saat diunduh (`GET certificates/{id}/pdf`), tombol **Unduh PDF** di Registri dan tab Sertifikat Asesmen; kop & penerbit dari situs utama RS |
| S3 | Pegawai hanya melihat kiriman "pada sesi ini" | ✅ `GET clinical-ladder/my-applications` dan `GET disputes/mine` |
| S4 | Label menu ≠ judul layar | ✅ Label menu tetap (keputusan klien/BA); judul layar & tab browser 16 layar admin = label menu |
| S5 | Sasaran tidak pernah terkunci; panel sasaran pegawai selalu kosong (cycleId tidak dikirim) | ✅ `POST goals/staff/{id}/approve` + tombol **Setujui & Kunci Sasaran**; panel memakai pemilih siklus |
| S6 | Riwayat logbook PIP tidak terlihat | ✅ `GET pip/{id}/weekly-logs`, riwayat di modal Logbook, minggu berikutnya terisi; validasi minggu 1–12 & pengamatan ≥ 20 karakter |
| S7 | Status sesi tanpa penjaga; aturan wajib tidak bisa dinonaktifkan | ✅ Urutan Draf → Dibuka → Ditutup → Selesai dijaga backend (409); sakelar **Aturan aktif**; batas form 0–60 hari & 50–100 |

Masih di luar cakupan (perlu keputusan): halaman verifikasi publik sertifikat (endpoint anonim), Dasbor Pelatihan & Sertifikat di
Ruang Kerja Saya masih memakai layar admin (radar seluruh pegawai), routing persetujuan pendaftaran ke kotak masuk Persetujuan.
