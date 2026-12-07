# Planning — Data dummy sementara menu Kompensasi & Kesejahteraan

| Field | Nilai |
| --- | --- |
| Tanggal | 2 Desember 2026 |
| Modul | Sumber Daya Manusia › Kompensasi & Kesejahteraan (Data Penggajian Pegawai, Manajemen Manfaat) |
| Diminta | "tolong anda bisa buatkan data ini sementara untuk kebutuhan dummy saja terlebih dahulu, beberapa pegawai, berikan planning ya" |
| Lingkungan | DB dev bersama `QuilvianNewDevHamzah` lewat backend `https://localhost:7184` (build 2 Des 13.54) |
| Terkait | [PLAN-REPAIR-016](plan-repair/plan-repair-016-kompensasi-kesejahteraan-siap-go-live.md), [PLAN-REPAIR-017](plan-repair/plan-repair-017-reset-plafon-benefit-akhir-tahun.md) |
| Status | **Disetujui dan diimplementasikan 2 Desember 2026** (pengguna: "lanjut", seluruh rekomendasi bagian 4) |

## 1. Tujuan

Mengisi data contoh yang **realistis tetapi jelas bertanda demo** supaya 9 layar menu ini bisa diperagakan ke klien. Data diisi lewat API aplikasi (aturan validasi dan jejak audit sama seperti petugas SDM), bisa diulang tanpa dobel, dan bisa dibersihkan sebelum go-live.

## 2. Latar belakang & temuan analisis

Isi DB dev saat ini: 66 pegawai/dokter aktif, **0** penetapan gaji, **0** rekening terverifikasi (8 rekening lama, semua belum terverifikasi), **0** paket manfaat, **0** kepesertaan. Master yang sudah ada: 5 Grade Gaji, 4 Bank, 5 Golongan Pegawai, 6 Jenis Benefit.

| Data | Rantai yang dibutuhkan (dibuktikan dari kode) | Aturan backend yang mengikat |
| --- | --- | --- |
| Penetapan gaji disetujui | Grade Gaji (ada) → **Struktur Gaji (0 baris, harus dibuat)** → Penetapan Gaji → Persetujuan | Gaji Dasar **ditentukan server** dari `DefaultBaseSalary` Struktur Gaji (`WfpSalaryAssignmentController.cs:656-678`, nominal dari klien ditolak bila beda); harus di dalam rentang grade; penetapan utama tidak boleh beririsan tanggal; persetujuan lewat `PATCH …/{id}/approval` |
| Rekening terverifikasi | Bank (ada) → Rekening → Verifikasi | Rekening baru selalu belum terverifikasi; **verifikasi wajib oleh akun lain selain pembuat** (`WfpBankAccountController.cs:347-355`, `:747-751`, HRD-DEC-052) lewat `PATCH …/{id}/verify` |
| Katalog paket | Jenis Benefit → Paket → Aturan Kelayakan Golongan | Hanya kategori `BPJS_Mandatory` yang diblokir saat BPJS nonaktif (`BenefitPlanService.cs:34-40`); diskon 0–100 (pecahan boleh), plafon 0–Rp1 miliar |
| Kepesertaan (opsional) | Paket → Kepesertaan → Persetujuan → Aktif | Kepesertaan baru dikenali registrasi/kasir hanya bila Jenis Benefit paketnya **Medis & bukan berbasis klaim**; dari 6 jenis yang ada, satu-satunya yang Medis ("Vaksinasi & Pemeriksaan Rutin") **tidak mengizinkan tanggungan**. Pengaju boleh menyetujui sendiri (FIN-DEC-233). Aktivasi memicu sinkron kartu penjamin pasien di Registrasi (`EmployeeBenefitCardSyncService`, implementasi nyata) |

## 3. Contoh di rumah sakit

Saat demo, HR membuka **Data Penggajian Pegawai** dan melihat 10 pegawai berstatus *Lengkap* (gaji disetujui + rekening terverifikasi), misalnya perawat rawat inap dengan gaji Rp12.000.000 dan rekening BNI. Di **Buku Besar & Hak Berobat**, kepala ruangan tampil *Berhak berobat* dengan plafon Rp20.000.000; di **Dasbor Analitik Manfaat** tampil 5 kepesertaan aktif.

## 4. Keputusan

| # | Hal | Rekomendasi | Alternatif |
| --- | --- | --- | --- |
| 1 | Cara mengisi | **Lewat API aplikasi** dengan skrip yang aman diulang (`--dry` untuk pratinjau) | SQL langsung ke DB (cepat, tetapi melewati validasi, nomor otomatis, dan audit) |
| 2 | Jumlah pegawai | **10 orang lintas 5 grade gaji** (9 karyawan + 1 dokter spesialis), tanpa akun uji (Mira/UAT) agar uji izin tidak berubah | 20–30 orang, atau seluruh 66 |
| 3 | Kepesertaan benefit | **Ikut dibuat untuk 5 pegawai (status Aktif)** agar Dasbor, Kepesertaan, dan Hak Berobat tidak kosong saat demo | Hanya tiga data yang diminta (paket, gaji, rekening) |
| 4 | Jenis Benefit untuk paket berobat RS | **Tambah 1 jenis baru "Fasilitas Berobat Staf RS"** (Medis, bukan klaim, tanggungan ≤4) | Pakai "Vaksinasi & Pemeriksaan Rutin" (maknanya salah dan tanggungan tidak diizinkan) |
| 5 | Pembuat vs pengesah | Data dibuat akun **superadmin**; gaji disetujui & rekening diverifikasi akun **hrB_penyetuju** (memenuhi pemisahan kewenangan) | Semua oleh superadmin (rekening tidak bisa terverifikasi — ditolak server) |
| 6 | Penanda & pembersihan | Setiap data diberi keterangan **"Contoh data demo (kk-1202) — hapus sebelum go-live"**; ID disimpan di berkas; disediakan skrip pembersih | Tanpa skrip pembersih (dihapus manual lewat layar) |

## 5. Isi data

### 5.1 Jenis Benefit (1) — bila keputusan 4 disetujui

| Nama | Kategori | Pendanaan | Klaim | Tanggungan |
| --- | --- | --- | --- | --- |
| Fasilitas Berobat Staf RS | Medical | Employer | Tidak | Ya, maks. 4 |

### 5.2 Struktur Gaji (5) — satu per Grade Gaji, berlaku 1 Januari 2026, bulanan, IDR

| Grade Gaji (sudah ada) | Rentang grade | Nama Struktur Gaji | Gaji dasar bawaan | Min–maks struktur |
| --- | --- | --- | --- | --- |
| SGR-RSMMC-00002 Operasional dan Pendukung Dasar | 5,5–7,5 jt | Struktur Operasional 2026 | Rp6.000.000 | 5,5–7,5 jt |
| SGR-RSMMC-00001 Administrasi dan Penunjang Medis | 7,5–10 jt | Struktur Administrasi & Penunjang 2026 | Rp8.250.000 | 7,5–10 jt |
| SGR-RSMMC-00003 Tenaga Klinis Profesional | 10–16 jt | Struktur Klinis Profesional 2026 | Rp12.000.000 | 10–16 jt |
| SGR-RSMMC-00004 Supervisor dan Koordinator Klinis | 15–25 jt | Struktur Supervisor Klinis 2026 | Rp18.000.000 | 15–25 jt |
| SGR-RSMMC-00005 Manajerial Senior dan Tenaga Medis Ahli | 25–50 jt | Struktur Manajerial & Medis Ahli 2026 | Rp35.000.000 | 25–50 jt |

### 5.3 Paket Manfaat (3)

| Kode | Nama | Lapisan | Jenis Benefit | Plafon/tahun | Diskon staf | Masa kerja min. | Cakupan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| PKT-RS-STAF | Fasilitas Berobat Staf RS | Berobat di RS | Fasilitas Berobat Staf RS | Rp15.000.000 | 30% | 3 bulan | Keluarga |
| PKT-RS-DOKTER | Fasilitas Berobat Dokter & Manajemen | Berobat di RS | Fasilitas Berobat Staf RS | Rp30.000.000 | 50% | 0 | Keluarga |
| PKT-ASR-SWASTA | Asuransi Rawat Inap Swasta (contoh) | Asuransi Swasta | Asuransi Kesehatan Khusus | Rp25.000.000 | 0% | 3 bulan | Keluarga |

Aturan kelayakan golongan untuk PKT-RS-STAF (karyawan tetap): Pelaksana Dasar → Kelas 2, plafon khusus Rp10 jt · Profesional → Kelas 1 (ikut paket) · Supervisory → Kelas 1, Rp20 jt · Management → VIP, Rp30 jt · Executive → VIP, Rp50 jt. Penyelenggara asuransi swasta ditulis "PT Asuransi Contoh Sehat (fiktif)".

### 5.4 Pegawai (10): penetapan gaji mulai 1 Desember 2026 + rekening payroll utama

| # | Nama | Unit / Jabatan | Grade Gaji | Gaji dasar | Rekening (nomor fiktif berawalan 99) | Kepesertaan (keputusan 3) |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Citra Amelia | Pendaftaran / Customer Service | Operasional | 6.000.000 | BRI | — |
| 2 | Rendy Saputra | Pendaftaran / Petugas Pendaftaran | Operasional | 6.000.000 | Mandiri | — |
| 3 | Andini Larasati | Rekam Medis / Perekam Medis | Administrasi & Penunjang | 8.250.000 | BNI | — |
| 4 | Vina Aprilianti | Penunjang Medis / Analis Laboratorium | Administrasi & Penunjang | 8.250.000 | BCA | — |
| 5 | Amanda Fitriani | Keperawatan / Perawat Rawat Jalan | Klinis Profesional | 12.000.000 | BCA | — (tetap contoh "belum terdaftar" di Hak Berobat) |
| 6 | Desi Susanti, A.Md.Kep. | Keperawatan / Perawat Rawat Inap | Klinis Profesional | 12.000.000 | BNI | PKT-RS-STAF |
| 7 | Inez Fatiha | Farmasi / Apoteker | Klinis Profesional | 12.000.000 | Mandiri | PKT-RS-STAF |
| 8 | Ns. Endang Purwanti, S.Kep. | Keperawatan / Kepala Ruangan | Supervisor Klinis | 18.000.000 | BRI | PKT-RS-STAF |
| 9 | Cahyo Pamungkas | Keperawatan / Kepala Keperawatan | Supervisor Klinis | 18.000.000 | BCA | PKT-RS-STAF |
| 10 | dr. Bambang Sudiro, Sp.PD | Medis / Dokter Spesialis | Manajerial & Medis Ahli | 35.000.000 | Mandiri | PKT-RS-DOKTER |

Semua penetapan: utama, aktif, bulanan, IDR. Semua rekening: rekening payroll utama, tabungan, IDR, atas nama pegawai. Kepesertaan: mulai 1 Desember 2026 s.d. 30 November 2027 → langsung **Aktif** setelah disetujui.

## 6. Endpoint yang dipakai (tanpa perubahan backend)

**Corporate / Human Resource / Master Data / Benefit Type**

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/api/v1/corporate/human-resource/master-data/benefit-types` | Jenis benefit baru | `BenefitType:Create` |

**Corporate / Payroll Management / Master Data / Salary Structure**

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET/POST | `/api/v1/corporate/human-resource/master-data/salary-structures` | Cek & buat struktur gaji | `SalaryStructure:Read/Create` |

**HR Benefits - Plans & Eligibility**

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET/POST | `/api/hr-benefits/plans` | Cek & buat paket | `BenefitPlanEligibility:Read/Manage` |
| POST | `/api/hr-benefits/plans/{planId}/grade-eligibilities` | Aturan golongan | `BenefitPlanEligibility:Manage` |

**Corporate / Payroll Management / Salary Assignment**

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET/POST | `/api/v1/corporate/human-resource/workforce-profiles/{wfpId}/salary-assignments` | Cek & buat penetapan gaji | `WfpSalaryAssignment:Read/Create` |
| PATCH | `…/salary-assignments/{id}/approval` `{ isApproved: true }` | Setujui (akun hrB_penyetuju) | `WfpSalaryAssignment:Update` |

**Corporate / Human Resource / Workforce Core / Bank Account**

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET/POST | `/api/v1/corporate/human-resource/workforce-profiles/{wfpId}/bank-accounts` | Cek & buat rekening | `WorkforceBankAccount:Read/Create` |
| PATCH | `…/bank-accounts/{id}/verify` `{ isVerified: true }` | Verifikasi (akun hrB_penyetuju) | `WorkforceBankAccount:Update` |

**Corporate / Human Resource / Benefit Management / Employee Benefit Enrollment** (keputusan 3)

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments/submit` | Buat & ajukan | `EmployeeBenefitEnrollment:Create` |
| POST | `…/employee-benefit-enrollments/{id}/approve` `{ rowVersion }` | Setujui → Aktif | `EmployeeBenefitEnrollment:Approve` |

## 7. File dibuat dan diubah

Dibuat (semua di `QuilvianSystemFrontendDev/test-with-agy/scripts/`, tidak masuk kode aplikasi):

- `kk-1202-11-dummy.mjs` — pengisi data; `--dry` hanya menampilkan rencana; aman diulang (data dengan kode/nama/rekening yang sama dilewati).
- `kk-1202-12-hapus-dummy.mjs` — pembersih: hapus penetapan gaji, rekening, struktur gaji; batalkan kepesertaan; nonaktifkan paket & jenis benefit (endpoint hapus paket tidak ada); `--dry` untuk pratinjau.
- `kk-1202-dummy-data.json` — daftar ID yang dibuat (dipakai pembersih).

Diubah: dokumen ini (bagian Hasil implementasi). **Backend & frontend tidak diubah.**

## 8. Urutan pengerjaan

1. **Pratinjau** (`--dry`, GET saja): pastikan 10 pegawai belum punya penetapan/rekening aktif yang bentrok, master belum ada.
2. **Master**: jenis benefit → 5 struktur gaji → 3 paket + 5 aturan golongan.
3. **Penetapan gaji** 10 orang (superadmin) → setujui (hrB_penyetuju).
4. **Rekening** 10 orang (superadmin) → verifikasi (hrB_penyetuju).
5. **Kepesertaan** 5 orang → setujui → Aktif (bila keputusan 3 disetujui).
6. **Verifikasi** (bagian 9) dan tulis hasil ke dokumen ini.

## 9. Testing

| Pemeriksaan | Diharapkan |
| --- | --- |
| API ringkasan Data Penggajian | `withApprovedSalaryAssignment` ≥10, `withVerifiedBankAccount` ≥10, `complete` ≥10 |
| API Katalog / ringkasan kepesertaan | 3 paket aktif; `total` 5, Aktif 5 |
| API Hak Berobat Desi Susanti | Berhak, paket PKT-RS-STAF, plafon Rp15 jt, diskon 30% |
| Skrip diulang | 0 data baru (tidak dobel) |
| Browser (Chrome uji): Data Penggajian, Katalog, Kepesertaan, Dasbor, Buku Besar | Data tampil, tanpa galat; screenshot dilihat |
| Sapuan P0 & izin `kk-1202-01/03` | Tetap lulus |
| `kk-1202-12-hapus-dummy.mjs --dry` | Daftar yang akan dibersihkan sesuai berkas ID |

## 10. Di luar cakupan

- Payroll run, slip gaji, dan BPJS (fitur BPJS nonaktif).
- Tanggungan, klaim COB, piutang, dan perjanjian angsuran (datanya lahir dari alur Registrasi/Billing/Finance, bukan diisi HR).
- Seluruh 66 pegawai (cukup sampel; bisa ditambah dengan mengubah daftar di skrip).
- Mengubah 8 rekening lama yang belum terverifikasi.

Catatan efek samping: aktivasi kepesertaan menjalankan sinkron kartu penjamin pasien di modul Registrasi; pegawai yang belum tercatat sebagai pasien akan berstatus "Menunggu Pasien" (tidak membuat pasien baru). Pembatalan kepesertaan oleh skrip pembersih mencabut kartu tersebut.

## 11. Hasil implementasi

Dijalankan 2 Desember 2026 lewat API aplikasi terhadap backend `:7184` (build 13.54) dan DB dev. Pembuat: `superadmin`; pengesah/pemverifikasi: `hrB_penyetuju`.

### 11.1 Data yang dibuat (39 data)

| Data | Jumlah | Nomor/ID penting |
| --- | ---: | --- |
| Jenis Benefit "Fasilitas Berobat Staf RS" | 1 | `BFT-RSMMC-00007` |
| Struktur Gaji 2026 | 5 | satu per Grade Gaji (Rp6 jt / 8,25 jt / 12 jt / 18 jt / 35 jt) |
| Paket Manfaat | 3 | PKT-RS-STAF, PKT-RS-DOKTER, PKT-ASR-SWASTA |
| Aturan golongan PKT-RS-STAF | 5 | GRD-MMC-00001..00005 |
| Penetapan gaji disetujui | 10 | mulai 1 Des 2026 |
| Rekening payroll terverifikasi | 10 | nomor fiktif `99…` |
| Kepesertaan Aktif | 5 | BEN-000001..000005; kartu pasien "Menunggu Pasien" (pegawai belum tercatat sebagai pasien) |

Semua ID tersimpan di `QuilvianSystemFrontendDev/test-with-agy/scripts/kk-1202-dummy-data.json`; log di `kk-1202-11-dummy.log`.

### 11.2 Penyimpangan dari rencana

| Hal | Rencana | Kenyataan | Alasan |
| --- | --- | --- | --- |
| Hak kelas kamar | — | Desi/Inez/Endang/Cahyo tampil "Mengikuti aturan golongan"; dr. Bambang juga | Sesuai perbaikan PLAN-REPAIR-016 M4: kelas hanya ditampilkan bila aturan golongan paket seragam (golongan pegawai belum tercatat di profil). Bukan galat |
| Skrip pembersih | DELETE lewat klien API bawaan | Pemanggil sendiri (cookie login yang sama) | Klien `pkb-1123-api.mjs` tidak punya metode DELETE |

### 11.3 Hasil pengujian

| Pemeriksaan | Hasil |
| --- | --- |
| Pratinjau `--dry` sebelum menulis | 39 rencana, 0 bentrok |
| Pengisian | 39/39 berhasil, 0 galat |
| Skrip diulang | 39 "sudah ada", **0 data dobel** |
| API ringkasan Data Penggajian | 66 orang; **10 gaji disetujui, 10 rekening terverifikasi, 10 lengkap** |
| API katalog / kepesertaan | 3 paket aktif; total 5, Aktif 5 |
| API Hak Berobat | Desi berhak (Rp15 jt, diskon 30%); dr. Bambang berhak (Rp30 jt, 50%); Amanda tetap "belum terdaftar" |
| Browser `kk-1202-14-tampil-dummy.mjs` (Data Penggajian, Katalog, Kepesertaan, Dasbor, Buku Besar) | **5/5 PASS**, screenshot dilihat |
| Regresi: sapuan P0 · izin · B01 | 11/11 · 10/10 · PASS |
| Pembersih `kk-1202-12-hapus-dummy.mjs --dry` | 39 langkah sesuai berkas ID (belum dijalankan; `--yes` untuk membersihkan) |

Backend & frontend tidak diubah.
