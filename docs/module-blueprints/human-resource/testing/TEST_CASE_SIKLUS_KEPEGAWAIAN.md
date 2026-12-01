# Test Case — Menu Siklus Kepegawaian

| Field | Nilai |
| --- | --- |
| Tanggal disusun | Selasa, 1 Desember 2026 |
| Menu | Sumber Daya Manusia › **Siklus Kepegawaian** (6 grup, 40 layar; 39 sejak putaran 2 — menu ganda "Batch Data Awal" dihapus) |
| Tujuan | Memastikan 40 layar siap dipakai bagian SDM rumah sakit: bisa dibuka, data tampil benar, form menolak isian kosong, izin per peran benar, pesan jelas, dan tidak ada istilah teknis |
| Dipakai untuk | (1) uji otomatis oleh agen di Chrome (headed) dan (2) lembar UAT — kolom "Langkah" dan "Hasil yang diharapkan" bisa diikuti penguji manusia |
| Lingkungan | Frontend `http://localhost:3000` (build produksi, branch `HamzahV2`), backend `https://localhost:7184` (build scratch, branch `MHamzah`), DB dev `QuilvianNewDevHamzah` |
| Perbaikan terkait | [PLAN-REPAIR-012](../docs/plan-repair/plan-repair-012-siklus-kepegawaian-siap-digunakan.md) (putaran 1: M1–M14; putaran 2: M15–M21) |
| Status | **Lulus** — putaran 1 (M1–M14) dan putaran 2 (keputusan pengguna M15–M21) per 1 Desember 2026, 0 FAIL; rincian bagian 4 |

## 1. Cakupan

| Grup | Layar (alamat `/hr/...`) |
| --- | --- |
| Rekrutmen & Seleksi (8) | Permintaan Requisition `recruitment/requisitions`, Lowongan `recruitment/vacancies`, Pelamar `recruitment/candidates`, Seleksi Administrasi `recruitment/screenings`, Tes/Wawancara `recruitment/evaluations`, Surat Penawaran `recruitment/offers`, Pemantauan MCU Pra-Kerja `recruitment/mcu-clearance`, Talent Pool Cadangan `recruitment/talent-pool` |
| Penerimaan & Onboarding (7) | Perlu Tindakan `lifecycle/worklist`, Onboarding `recruitment/handoffs`, Kasus Onboarding `lifecycle/onboarding-cases`, Template Onboarding `lifecycle/onboarding-templates`, Pendampingan Klinis `lifecycle/clinical-preceptorships`, Permintaan Akses IT `lifecycle/onboarding-access-requests`, Pengaturan Lifecycle `lifecycle/settings` |
| Kontrak & Masa Kerja (5) | Perjanjian Kerja `lifecycle/employment-contracts`, Perpanjangan Kontrak `lifecycle/contract-renewals`, Masa Percobaan `lifecycle/probations`, Perubahan Status Kerja `lifecycle/employment-status-changes`, Batch Data Awal Kontrak `lifecycle/initial-contract-batches` |
| Penempatan, Mutasi & Promosi (5) | Penempatan Awal `workforce-core/initial-placements`, Perpindahan Unit `workforce-core/unit-transfers`, Rotasi Promosi `workforce-core/rotation-promotions`, Uraian Tugas `workforce-core/employee-job-descriptions`, Atasan Langsung `workforce-core/employee-managers` |
| Administrasi Kepegawaian (9) | Surat Keputusan `workforce-core/personnel-actions`, Surat Tugas `workforce-core/official-duties`, Surat Keterangan `workforce-core/employee-documents`, Dokumen Administrasi `workforce-core/administrative-documents`, Pengajuan Perubahan Data `workforce-core/employee-profile-changes`, Penempatan Organisasi `workforce-core/organization-assignments`, Penempatan Jabatan `workforce-core/position-assignments`, Riwayat Kepegawaian `workforce-core/employment-histories`, Batch Data Awal `workforce-core/initial-batches` |
| Pemberhentian & Pensiun (6) | Pengunduran Diri `separation/resignations`, Pensiun `separation/retirements`, Akhir Kontrak `separation/contract-expiry`, Pemberhentian `separation/terminations`, Serah Terima `separation/handovers`, Clearance `separation/exit-clearance` |

Di luar cakupan: keputusan berjenjang di menu Persetujuan, perhitungan pesangon di backend, dan alur
ujung-ke-ujung yang menulis DB (semua simpan/kirim di uji ini dicegat — lihat bagian 2).

## 2. Akun, data, dan aturan uji

| Hal | Keterangan |
| --- | --- |
| Akun admin | `superadmin` — semua izin, tanpa data pegawai (sandi tidak ditulis; dibaca skrip dari berkas data uji lokal) |
| Akun peran SDM | `yudha` (Staf Administrasi Kepegawaian), `hartini` (Kepala Bagian SDM) |
| Akun pegawai biasa | `bukanAtasan_nonAdmin` — tanpa izin Siklus Kepegawaian |
| Data DB dev saat uji | 9 pelamar, 1 requisition, 1 lowongan, 1 penawaran, 1 rujukan MCU, 15 kontrak, 4 usulan perpanjangan, 2 masa percobaan, 5 SK, 1 surat tugas, 1 surat keterangan, 13 relasi atasan, 2 batch penempatan; onboarding, talent pool, pengunduran diri, pensiun, PHK, serah terima, clearance masih kosong |
| Tombol simpan/kirim/hapus | **Tidak menulis DB.** Setiap POST/PUT/PATCH/DELETE dari browser dicegat; isi kiriman dicocokkan dengan DTO backend lalu dijawab tiruan. Uji validasi backend lewat API dirancang selalu ditolak sebelum penyimpanan, lalu jumlah baris DB dicek ulang |
| Gagal otomatis | Galat server 5xx, galat JavaScript halaman, atau teks "Request failed with status code" |
| Skrip | `QuilvianSystemFrontendDev/test-with-agy/scripts/skp-1201-*.mjs`; screenshot `test-with-agy/screenshots/skp-1201/` |

Prioritas: **P0** layar terbuka tanpa galat · **P1** aturan bisnis, izin, isi kiriman · **P2** validasi
"data ngasal" · **P4** tampilan dan bahasa · **P5** kenyamanan.

## 3. Test case

### 3.1 Umum (semua layar)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 | P0 | Login superadmin; buka satu layar di tiap grup Siklus Kepegawaian | Sidebar menampilkan 40 menu sesuai bagian 1 |
| UM-02 | P0 | Buka 40 layar satu per satu | Semua terbuka tanpa galat server/halaman/teks teknis Axios |
| UM-03 | P0 | Klik setiap tab di layar bertab (Rotasi Promosi, Surat Tugas, Pensiun, Clearance) | Tab berganti, data termuat tanpa galat |
| UM-04 | P0 | Klik **Rincian** baris pertama di setiap daftar yang berdata | Halaman/modal rincian terbuka tanpa galat |
| UM-05 | P0 | Klik tombol **Buat/Tambah/Ajukan** di hero setiap layar | Halaman form atau modal terbuka |
| UM-06 | P1 | Login `yudha` dan `hartini`; lihat sidebar | 40/40 menu tampil (kedua jabatan memegang izin SDM penuh) |
| UM-07 | P1 | Login `bukanAtasan_nonAdmin`; lihat sidebar lalu ketik langsung 40 alamat | Grup tidak tampil; setiap layar menolak ("Akses terbatas"/"Akses Ditolak"), tanpa data dan tanpa galat |
| UM-08 | P4 | Baca teks di semua layar daftar, rincian, dan form | Tanpa kode keputusan "(HRD-DEC-…)", "(VR-…)", kata "backend/server/read-only/as-of date/(Menu 05)", label status Inggris, tanggal "01 Jan 1", tombol "+ +" |
| UM-09 | P4 | Buka layar pada lebar 390 px | Tidak ada elemen yang membuat halaman bergeser ke samping |

### 3.2 Form dikirim kosong

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| FK-01–FK-12 | P2 | Requisition, Lowongan, Pelamar, Penawaran, MCU, Talent Pool, Serah Terima Onboarding, SK (umum/Mutasi/Rotasi/Promosi), Perubahan Data atas nama pegawai | Buka halaman form, tekan tombol simpan tanpa mengisi | Tombol nonaktif atau pesan wajib isi tampil; tidak ada kiriman |
| MF-01–MF-08 | P2 | Surat Tugas, Surat Keterangan, Pengunduran Diri, Pemberhentian, Pensiun, Template Onboarding, Batch Data Awal Kontrak, Batch Data Awal Penempatan | Buka modal dari tombol hero, tekan tombol kirim tanpa mengisi | Pesan wajib isi (di modal atau toast merah) / tombol nonaktif; tidak ada kiriman |

### 3.3 Aturan bisnis dan perbaikan (PLAN-REPAIR-012)

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| UL-01 | P1 | Pengaturan Lifecycle | Pilih rumah sakit | 5 kotak isian tampil: 4 parameter pengingat + Usia Pensiun Normal |
| UL-02 | P2 | Pengaturan Lifecycle | Isi Usia Pensiun Normal 40 | Pesan "Usia pensiun normal harus 45–70 tahun.", Simpan nonaktif |
| UL-03 | P1 | Pengaturan Lifecycle | Isi 56 lalu Simpan | Kiriman memuat `normalRetirementAge: 56` dan 4 angka lain; toast sukses |
| UL-04 | P1 | Pensiun | Buka tab Calon Pensiun saat usia pensiun belum diatur | Peringatan kuning menyebut menu Pengaturan Lifecycle; tidak ada batas usia 55 di permintaan |
| UL-05 | P1 | Pensiun | Tab Calon Pensiun dengan 2 calon (data disuntik) | 2 baris tampil, tanpa peringatan |
| UL-06 | P1 | Surat Penawaran | Lihat kolom Tawar / Masuk | "26 Nov 2026 / 05 Des 2026", tidak ada "01 Jan 1" |
| UL-07 | P1 | Akhir Kontrak | Buka layar | Nama dan kode pegawai tampil; Kontrak Aktif = angka di Perjanjian Kerja; status berbahasa Indonesia |
| UL-08 | P1 | Akhir Kontrak | Keputusan Kontrak → Perpanjang PKWT → Simpan | Kiriman: `decisionType 1`, `extensionMonths 12`, mulai = sehari sesudah akhir kontrak, akhir = +12 bulan −1 hari, `reasonText` |
| UL-09 | P2 | Akhir Kontrak | Tidak Diperpanjang tanpa alasan → Simpan | Toast merah "Alasan … wajib diisi", tidak ada kiriman |
| UL-19 | P1 | Akhir Kontrak | Lihat tombol tiap baris | Keputusan Kontrak hanya pada PKWT berstatus Ditandatangani/Aktif; Rincian di semua baris |
| UL-10/11 | P4 | Penempatan Awal / Batch Data Awal | Buka pada 1440 px, klik **+ Buat Batch Baru** | Halaman tidak melebar; tombol terlihat; modal terbuka |
| UL-12 | P4 | Seleksi Administrasi | Antrean kosong | Pesan "Tidak ada lamaran yang menunggu pemeriksaan saat ini." + tombol "Lihat semua" ukuran wajar |
| UL-13 | P4 | Pengunduran Diri | Kirim form kosong | Toast merah (bukan biru) |
| UL-14 | P1 | Surat Tugas | Buka form pengajuan | Nomor surat kosong dengan contoh format; tombol tanpa "+ +" |
| UL-15 | P1 | Surat Keterangan | Lihat surat berstatus siap diotorisasi | Label "Siap Diotorisasi" dan tombol **Otorisasi** tersedia |
| UL-16 | P4 | Dokumen Administrasi | Baca tabel | Tidak ada "SK Mutation", "Cancelled", "Rejected", "DRAF-SK-…" |
| UL-17 | P2 | MCU Pra-Kerja (form) | Buka kalender Rencana Tanggal Pemeriksaan | Tanggal sebelum hari ini tidak bisa dipilih |
| UL-18 | P4 | Clearance, Pelamar, Atasan Langsung | Baca judul/tombol | "Exit Clearance Pegawai"; tombol "Rincian"/"Lanjutkan Pendaftaran"; tanpa kode keputusan |
| UL-19 | P1 | Akhir Kontrak | Lihat tombol tiap baris | Keputusan Kontrak hanya pada PKWT berstatus Ditandatangani/Aktif; Rincian di semua baris |
| UL-20 | P1 | Sidebar | Buka `/hr/workforce-core/initial-batches` | Dialihkan ke Penempatan Awal; menu "Batch Data Awal" tidak ada lagi |
| UL-21 | P1 | Atasan Langsung | Klik **Ajukan Perubahan Atasan**, kirim kosong, lalu isi pegawai + atasan baru + alasan | Form SK kategori Perubahan Atasan; hanya isian Atasan Langsung Baru (wajib); kiriman `actionCategory: ManagerChange`, unit/departemen/jabatan `null` |
| UL-22 | P1 | Surat Tugas | Buka form pengajuan, isi, kirim | Kotak nomor nonaktif "Dibuat otomatis saat diajukan"; kiriman `assignmentOrderNumber` kosong (nomor SPT-000001 dibuat backend) |
| UL-23 | P4 | Rincian pelamar | Buka rincian lamaran yang tertahan MCU | Tidak ada kode "VR-…"/"HRD-DEC-…" di layar |
| UL-24 | P1 | Pengaturan Lifecycle, Pensiun, Template Onboarding | Lihat data contoh | Usia pensiun 56; tab Calon Pensiun tanpa peringatan; template umum 8 butir, klinis 6 butir |
| API-07 | P1 | Backend Surat Tugas | Kirim nomor kosong dengan pegawai fiktif | Nomor kosong lolos validasi (dibuat sistem) → 404 pegawai, tidak tersimpan |
| API-01 | P2 | Backend MCU | Kirim rujukan dengan rencana tanggal kemarin | 422 "Rencana tanggal pemeriksaan tidak boleh sebelum hari ini." |
| API-02 | P2 | Backend MCU (kontrol) | Kirim rujukan tanggal besok untuk penawaran yang sudah dirujuk | 409 "sudah pernah diterbitkan" (tidak tersimpan) |
| API-03 | P1 | Backend Surat Tugas | Kirim nomor surat yang sudah dipakai | 409 "Nomor surat tugas … sudah dipakai" |
| API-04 | P1 | Backend Surat Tugas (kontrol) | Nomor unik, pegawai fiktif | 404 profil tidak ditemukan (tidak tersimpan) |
| API-05 | P1 | Backend Penawaran | Daftar penawaran | `proposedJoinDate` terisi, bukan 0001-01-01 |
| API-06 | P1 | Backend Pensiun | Calon pensiun saat usia pensiun belum diatur | 409 menyebut menu Pengaturan Lifecycle |

## 4. Hasil uji

### 4.1 Uji awal (sebelum perbaikan, HEAD frontend `9e1788336`, backend `bd913b8a`)

| Kelompok | Titik | Hasil | Catatan |
| --- | ---: | --- | --- |
| UM-01–05 sapuan 40 layar + tab + rincian + form | 79 | 78 PASS, 1 PERIKSA | Lulus teknis (tanpa 5xx); tinjauan screenshot menemukan M1–M4, M7, M10–M13 |
| UM-06 sidebar `superadmin`/`yudha`/`hartini` | 3 | 3 PASS | 40/40 menu untuk ketiganya |
| UM-07 `bukanAtasan_nonAdmin` | 41 | 38 PASS, 3 FAIL | Uraian Tugas, Dokumen Administrasi, Clearance tampil penuh lalu kosong (M6) |
| FK-01–12 | 12 | 12 PASS | |
| MF-01–08 | 8 | 4 PASS, 4 FAIL | MF-08 tombol di luar layar (M4); MF-03–05 pesan hanya lewat toast yang berwarna biru (M5) |
| UM-08 teks tampil | 60 halaman | 44 halaman bertanda | Termasuk positif palsu (nomor dokumen "0001", istilah menu "Onboarding"); temuan nyata → M12 |
| UM-09 ponsel 390 px | 8 layar | 7 LULUS, 1 GAGAL | Penempatan Awal melebar (M4) |
| Tinjauan kode/isi kiriman | — | — | Payload keputusan Akhir Kontrak salah (M3), status Surat Keterangan (M11), nomor Surat Tugas acak (M9), MCU tanggal lampau (M8) |

### 4.2 Uji akhir (sesudah PLAN-REPAIR-012, working tree belum di-commit)

| Kelompok | Titik | Hasil |
| --- | ---: | --- |
| UM-01–05 sapuan 40 layar + 5 tab + 16 rincian + 20 form/modal | 81 | 80 PASS, 1 PERIKSA (Pensiun: peringatan usia pensiun belum diisi — benar), **0 FAIL** |
| UM-06 sidebar 3 akun | 3 | 3 PASS |
| UM-07 `bukanAtasan_nonAdmin` | 41 | **41 PASS** |
| FK-01–12 | 12 | 12 PASS |
| MF-01–08 | 8 | **8 PASS** |
| UL-01–UL-19 | 19 | **19 PASS** |
| API-01–06 | 6 | **6 PASS** (tanpa baris tersimpan; dicek di DB) |
| UM-08 teks tampil | 61 halaman | Bersih kecuali L5 (kode dari pesan backend di rincian pelamar) dan serapan "offboarding/resign/handoff" |
| UM-09 ponsel 390 px | 6 layar | 6 LULUS |
| Unit test frontend | 5808 | 158 gagal = sama persis dengan HEAD (0 regresi) |
| ESLint / CSS / build | 47 berkas | 0 error, peringatan = HEAD; 0 temuan CSS baru; build FE & BE berhasil |

### 4.3 Yang perlu disiapkan sebelum dipakai klien (data & keputusan, bukan kode)

1. Isi **Usia Pensiun Normal** di Pengaturan Lifecycle untuk setiap rumah sakit (kini bisa diisi) agar tab Calon Pensiun terisi.
2. Lengkapi **butir checklist** pada Template Onboarding (2 template aktif saat ini 0 butir).
3. Putuskan: menu ganda Penempatan Awal / Batch Data Awal (L1), label menu vs judul (L2), kategori SK untuk ganti atasan (L3), format nomor requisition/lowongan (L4), dan penomoran Surat Tugas otomatis atau manual (M9).
4. Bersihkan data uji lama di DB dev bila akan dipakai demo (L7).


### 4.4 Putaran 2 — sesudah keputusan pengguna (FE `b3d40c8f0`, BE `b427460c`)

| Kelompok | Titik | Hasil |
| --- | ---: | --- |
| UM-01–05 sapuan 39 layar + tab + rincian + form | 79 | **79 PASS, 0 PERIKSA, 0 FAIL** (Pensiun kini normal karena usia pensiun 56 terisi) |
| UM-06 sidebar `yudha` | 1 | 39/39 menu |
| UM-07 `bukanAtasan_nonAdmin` (sidebar + 39 alamat) | 40 | **40 PASS** |
| FK-01–12 / MF-01–08 | 20 | **12/12** dan **8/8** (MF-08: form batch terisi bawaan → tombol membuka modal Konfirmasi, tanpa kiriman) |
| UL-01–UL-24 | 24 | **24 PASS** (UL-04 kini memakai 409 tiruan karena DB dev sudah 56; UL-14 mengikuti nomor otomatis) |
| API-01–07 | 7 | **7 PASS**; DB dicek: tidak ada surat tugas/rujukan/deret nomor baru dari uji |
| Data contoh (disetujui) | 5 tulis | Usia Pensiun Normal 56 × 3 RS; `TPL-ONB-GEN` 8 butir, `TPL-ONB-CLN` 6 butir — penyimpanan butir sekaligus membuktikan perbaikan M21 |
| UM-08 teks tampil | 61 halaman | Kode "VR-…/HRD-DEC-…" tidak tampil lagi; sisa: nama layar "Workspace Pelamar" dan serapan "offboarding/resign/handoff" (diterima) |
| UM-09 ponsel 390 px | 4 layar baru | 4 LULUS |
| Unit test frontend | 5814 | 158 gagal = sama dengan HEAD awal (0 regresi; 6 test baru lulus) |

Bagian 4.3 butir 1–3 sudah dikerjakan (usia pensiun dan checklist terisi sebagai **data contoh** yang harus
dikonfirmasi RS; keputusan L1/L3/L4/L5 diterapkan). Yang tersisa untuk RS: mengganti data contoh dengan
kebijakan resmi sebelum go-live, dan L2 (label menu vs judul) bila ingin diseragamkan.
