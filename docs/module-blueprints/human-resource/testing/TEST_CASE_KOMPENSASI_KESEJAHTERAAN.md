# Test Case — Menu Kompensasi & Kesejahteraan

| Field | Nilai |
| --- | --- |
| Tanggal disusun | Rabu, 2 Desember 2026 |
| Menu | Sumber Daya Manusia › **Kompensasi & Kesejahteraan** — Data Penggajian Pegawai + Manajemen Manfaat (Benefits): 9 layar + 3 halaman rincian |
| Tujuan | Menilai kesiapan go-live: semua layar terbuka, alur bisnis berjalan, isi kiriman sesuai DTO backend, form menolak isian salah seperti backend, izin per peran benar, teks jelas untuk petugas SDM |
| Dipakai untuk | (1) uji otomatis agen di Chrome headed (CDP 9345) dan (2) lembar UAT — kolom "Langkah" dan "Hasil yang diharapkan" bisa diikuti penguji manusia |
| Lingkungan | Frontend `http://localhost:3000` (`next dev` milik pengguna, branch `HamzahV2`, HEAD `4e033d7c5` + perbaikan), backend `https://localhost:7184` (`dotnet run --no-build` milik pengguna, branch `MHamzah`, HEAD `bbe157da`), DB dev `QuilvianNewDevHamzah` |
| Perbaikan terkait | [PLAN-REPAIR-016](../docs/plan-repair/plan-repair-016-kompensasi-kesejahteraan-siap-go-live.md) (M1–M10) |
| Status | **Lulus** per 2 Desember 2026 sesudah PLAN-REPAIR-016 (2 putaran) & 017; syarat go-live: backend dibangun & dijalankan ulang, data dasar RS diisi (bagian 4.3) |

## 1. Cakupan

| Grup | Layar (label menu → alamat) | Sumber data backend |
| --- | --- | --- |
| Kompensasi | Data Penggajian Pegawai `/hr/workforce-core/payroll-data` | `v1/.../workforce-core/payroll-data` (baca-saja) |
| Manfaat | Dasbor Analitik Manfaat `/corporate/hrd/benefits/dashboard` | ringkasan enrollment v1 + `hr-benefits` |
| Manfaat | Katalog Paket Manfaat `/corporate/hrd/benefits/plans` | `hr-benefits/plans`, `grade-eligibilities` |
| Manfaat | Kepesertaan Asuransi Pegawai `/corporate/hrd/benefits/enrollments` | `hr-benefits/enrollments` (tabel `TrxEmployeeInsuranceEnrollment`, **tidak pernah terisi** — keputusan K1) |
| Manfaat | Enrollment Benefit Pegawai `/hr/benefit/enrollments` (+ rincian `/[id]`) | `v1/.../employee-benefit-enrollments` |
| Manfaat | Persetujuan Perjanjian Angsuran `/hr/benefit/installment-approvals` (+ `/[id]`) | `v1/.../installment-plan-approvals` (diajukan Finance) |
| Manfaat | Piutang Benefit Pegawai `/hr/benefit/receivables` (+ `/[id]`) | `v1/.../employee-benefit-receivables` (baca-saja) |
| Manfaat | Verifikasi Tanggungan Keluarga `/corporate/hrd/benefits/dependents` | `hr-benefits/dependents/pending-verification` |
| Manfaat | Buku Besar & Hak Berobat RS `/corporate/hrd/benefits/inhouse-ledger` | `hr-benefits/inhouse/*` |
| Manfaat | Meja Kerja Klaim COB `/corporate/hrd/benefits/cob-claims` | `hr-benefits/claims` — **tersembunyi saat fitur BPJS nonaktif** (sesuai desain) |

Di luar cakupan: layar pegawai di Ruang Kerja Saya (Tanggungan Saya, Klaim COB Saya), Payroll, pemotongan saldo oleh kasir.

## 2. Akun, data, dan aturan uji

| Hal | Keterangan |
| --- | --- |
| Akun admin | `superadmin` — semua izin, tanpa data pegawai |
| Akun HR berdata pegawai | `hrB_penyetuju` (Mira Safitri) — semua izin |
| Akun tanpa izin modul | `bukanAtasan_nonAdmin` (Dewi Anggraeni), `atasan` (UAT PKB) |
| Data DB dev saat uji | 65 pegawai/dokter aktif; **penetapan gaji 0, rekening terverifikasi 0**; 7 jenis benefit; **paket manfaat 0, enrollment 0, tanggungan 0, mutasi plafon 0, klaim 0, piutang 0, perjanjian angsuran 0**. Alur diuji dengan GET tiruan berbentuk DTO backend |
| Tombol simpan/kirim | **Tidak menulis DB.** POST/PUT/DELETE dari browser dicegat dan dicocokkan dengan DTO; tulis yang tidak ditiru diblokir (418). Uji API langsung memakai ID acak / isian kosong sehingga ditolak sebelum simpan |
| Gagal otomatis | 5xx, galat JavaScript halaman, teks "Request failed with status code" |
| Skrip | `QuilvianSystemFrontendDev/test-with-agy/scripts/kk-1202-*.mjs`; screenshot `test-with-agy/screenshots/kk-1202/` |

Prioritas: **P0** layar terbuka / data benar / alur tidak buntu · **P1** aturan bisnis, izin, isi kiriman · **P2** validasi "data ngasal" · **P4** tampilan & bahasa · **P5** kenyamanan.

## 3. Test case

### 3.1 Umum

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 | P0 | Login `superadmin`, buka 10 alamat, klik Lihat Detail / + Tambah di hero | Semua terbuka tanpa galat; modal terbuka |
| UM-02 | P0 | Ulangi dengan `hrB_penyetuju` | Sama |
| UM-03 | P1 | Login `bukanAtasan_nonAdmin` / `atasan`; lihat sidebar; ketik langsung 10 alamat | Grup tidak tampil; tiap layar menolak ("Akses Ditolak"/"Akses terbatas"); COB menampilkan "Fitur BPJS dinonaktifkan" |
| UM-04 | P4 | Baca teks 10 layar | Tanpa kata server/backend, tanpa kode aturan; eyebrow "Sumber Daya Manusia › Kompensasi & Kesejahteraan"; judul = label menu |
| UM-05 | P4 | Lebar 390 px | Tidak ada elemen yang membuat halaman bergeser ke samping |

### 3.2 Alur layar

| ID | Prio | Layar | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- | --- |
| K01 | P2 | Katalog | + Tambah Paket → Simpan tanpa isian | Simpan nonaktif |
| K02 | P4 | Katalog | Lihat modal Tambah Paket | ≥ 600 px, label rata kiri |
| K03 | P1 | Katalog | Isi jenis, kode PKT-RS-STAF, nama, plafon 15.000.000, diskon 30, masa kerja 3 → Simpan | POST `hr-benefits/plans` sesuai `CreateBenefitPlanRequestDto`; modal tertutup; toast |
| K04 | P2 | Katalog | Diskon 12,5; plafon 2.000.000.000 | Diskon tetap 12.5 (bukan 100); pesan batas plafon Rp1.000.000.000 |
| K05 | P1 | Katalog | Ubah paket | Kode & jenis terkunci; PUT dengan `isActive` |
| K06 | P1 | Katalog | Kelayakan Golongan → tambah golongan | Daftar tampil; POST `grade-eligibilities` |
| T01 | P1 | Tanggungan | Antrean pasangan + anak 22 th mahasiswa | NIK tersamar; badge usia + surat kuliah |
| T02 | P1 | Tanggungan | Setujui dengan plafon 5.000.000 | POST `{Verified, 5000000}` |
| T03 | P2 | Tanggungan | Tolak dengan alasan "Tidak sah" | Tolak nonaktif + pesan minimal 15 karakter; tanpa POST |
| T04 | P1 | Tanggungan | Tolak dengan alasan lengkap | POST `{Rejected, rejectionReason}` |
| B01 | P0 | Buku Besar | Pilih pegawai nyata belum terdaftar | "Tidak berhak" + alasan; **tanpa** plafon/kelas/diskon karangan |
| B01m | P1 | Buku Besar | Sama, dengan jawaban backend sesudah M4 (ditiru) | Peringatan "Belum ada paket berobat" + arah pendaftaran; Penyesuaian Saldo nonaktif |
| B02 | P1 | Buku Besar | Pegawai terdaftar + 2 mutasi | Plafon/terpakai/sisa, kelas kamar, mutasi +/- |
| B03 | P2 | Buku Besar | Penyesuaian kurangi 20 jt, alasan 5 karakter | Simpan nonaktif; pesan saldo negatif & alasan minimal |
| B04 | P1 | Buku Besar | Penyesuaian tambah 250.000 | POST `ledger/adjust` sesuai DTO |
| E01 | P4 | Kepesertaan (lama) | Detail, Nomor Polis, Aktifkan | Modal ≥ 600 px |
| D01 | P1 | Dasbor | 5 enrollment (3 aktif, 1 diajukan, 1 disetujui) | Kartu 5 / 3 / 1 / 1; tanpa kata "server" |
| V01 | P2 | Enrollment | + Tambah → Ajukan tanpa isian | Pesan wajib penerima & program; tanpa POST |
| V02 | P1 | Enrollment | Cari "Ama", pilih program, Ajukan | POST `submit` sesuai `CreateEmployeeBenefitEnrollmentRequest` |
| V03 | P1 | Enrollment | Rincian Diajukan | Tombol Setujui & Batalkan saja (ikut `availableActions`) |
| V04 | P1 | Enrollment | Setujui | Penjelasan tanggal mulai tampil; POST `approve {rowVersion}` |
| V05 | P2 | Enrollment | Batalkan tanpa / dengan alasan | Nonaktif tanpa alasan; POST `cancel` |
| V06 | P1 | Enrollment | Tab Tanggungan → Verifikasi | Modal ≥ 600 px + teks pengantar; POST `verify` |
| V07 | P0 | Enrollment | Tab Tanggungan → Daftarkan Tanggungan → pilih anggota keluarga | Tanpa galat JavaScript; POST `dependents {familyMemberId}` |
| V08 | P2 | Enrollment | Tolak tanggungan tanpa alasan | Nonaktif |
| A01 | P1 | Angsuran | Daftar → Periksa & Putuskan | Rincian terbuka |
| A02 | P2 | Angsuran | Tolak tanpa alasan; Terima | Tolak nonaktif; POST `approve {rowVersion}` |
| P01 | P1 | Piutang | Daftar → Ekspor CSV → Detail | CSV terunduh; rincian terbuka |
| G01 | P1 | Data Penggajian | Cari "Amanda" → Lihat Detail → Lihat di Master HRD | Mendarat di Master Karyawan orang yang sama |
| G02 | P1 | Data Penggajian | Saring Jenis Penerima & Kelengkapan | Query memakai saringan |
| C01 | P1 | COB | Fitur BPJS ditiru aktif → daftar → Detail | Layar tampil, judul jelas, rincian ≥ 600 px |

### 3.3 Backend lewat API (tanpa menulis DB) — `kk-1202-02-api.mjs`

API-01..14 GET daftar/ringkasan (200) · API-15..20 rincian ID acak (404 dengan pesan, atau 200 "tidak berhak") · API-21 buku besar acak (200 kosong) · API-22..29 tulis yang pasti ditolak (400/404/422 sebelum simpan) · API-30 catatan kode aturan internal di pesan.

### 3.4 Unit test backend baru — `Tests/QuilvianSystemBackend.HumanResourceTests/BenefitInHouseCoverageTests.cs`

SQLite di memori: pegawai tanpa paket (0/null), enrollment Aktif dipilih walau ada Dibatalkan yang lebih baru, kelas kamar seragam/beragam, tanggungan ikut paket induk, penyesuaian saldo mengenai enrollment Aktif, penyesuaian tanpa paket ditolak, antrean tanggungan membawa unit.

## 4. Hasil uji

### 4.1 Uji awal (sebelum perbaikan)

| Kelompok | Hasil | Catatan |
| --- | --- | --- |
| Sapuan P0 superadmin / hrB_penyetuju | 12/12 + 12/12 PASS | Data hampir semua kosong |
| Izin | bukanAtasan 10/11, atasan 1/1 | IZ-L-10 = layar COB "Fitur BPJS dinonaktifkan" (sesuai desain; ekspektasi skrip diperbaiki) |
| API | 30/30 | |
| Benefit lama K/T/B/E/D | 8 PASS, 8 FAIL | K02, K04, T03, B01, E01, D01 → M7, M2, M5, M4, M3 (K04/T01/B02 sebagian karena skrip, diperbaiki) |
| Enrollment V01–V08 | 6 PASS, 2 FAIL | V06 (modal sempit), V07 (galat `setDependentFormErrors`) → M7, M1 |
| Angsuran/Piutang/Penggajian/COB | 6/6 PASS sesudah perbaikan skrip | C01 rincian 430 px → M7 |
| Teks | 9/10 | TX02 "server" + eyebrow 5 versi → M3, M8 |
| Ponsel 390 px | (10/10 tidak sah) | diukur pada 750 px (zoom profil 90%); diukur ulang di 4.3 |
| Unit test FE terkait (127) | 120 PASS, 7 FAIL | 7 gagal lama di HEAD (uji teks sumber usang), bukan perilaku aplikasi |

### 4.2 Uji ulang sesudah PLAN-REPAIR-016

| Kelompok | Hasil | Catatan |
| --- | --- | --- |
| Benefit lama K/T/B/E/D + B01m, B05 | 18/19 PASS | B01 masih FAIL hanya karena backend `:7184` belum dijalankan ulang (B01m meniru jawaban baru: PASS) |
| Enrollment V01–V09 | 9/9 PASS | V07 tanpa galat; V09 = M12 |
| Angsuran/Piutang/Penggajian/COB | 6/6 PASS | |
| Sapuan P0 superadmin | 12/12 PASS | |
| Izin `bukanAtasan_nonAdmin` | 11/11 PASS | |
| Teks / ponsel 390 px | 10/10 · 10/10 | |
| Unit test FE penuh vs HEAD | 0 regresi | 5.656 lulus / 158 gagal (HEAD 5.653 / 161) |
| Unit test backend baru | 6/6 PASS | `BenefitInHouseCoverageTests.cs` |
| Build FE / BE | lulus / lulus | |
| **Belum siap** | M11 Penyesuaian Saldo (keputusan K4); K1 menu Kepesertaan Asuransi; K3 data dasar RS; K5 pekerja akhir tahun | Lihat register PLAN-REPAIR-016 |

### 4.3 Putaran 2 — keputusan pengguna K1, K2, K4, K5 (2 Desember 2026)

Menu kini **9 layar**: "Kepesertaan Asuransi Pegawai" dihapus (alamat lama = pengalih), "Enrollment Benefit Pegawai" menjadi **"Kepesertaan Benefit Pegawai"**, Penyesuaian Saldo dinonaktifkan, reset plafon 1 Januari diperbaiki ([PLAN-REPAIR-017](../docs/plan-repair/plan-repair-017-reset-plafon-benefit-akhir-tahun.md)).

| Kelompok | Hasil | Catatan |
| --- | --- | --- |
| E01 pengalih alamat lama · B03 tanpa Penyesuaian Saldo | PASS · PASS | kasus baru putaran 2 |
| Benefit lama (K/T/B/D) | 16/16 | B01 PASS sesudah backend dibangun & dijalankan ulang pengguna (2 Des 14.11); API 30/30, sapuan 11/11 |
| Kepesertaan V01–V09 | 9/9 | |
| Sapuan · izin · teks | 11/11 · 10/10 · 9/9 | |
| Ponsel 390 px CSS (superadmin) | 9/9 | lebar dikoreksi `devicePixelRatio` |
| Unit test FE penuh vs HEAD `a18ed0d9e` | 0 regresi | 5.656 / 158 identik |
| Unit test backend | 16/16 | Hak Berobat, Penyesuaian ditolak, unit tanggungan, reset akhir tahun |
| Build FE · BE | lulus · lulus | |
| **Syarat go-live tersisa** | — | Isi Katalog Paket, penetapan gaji & rekening 65 pegawai (data RS, bukan kode) |
