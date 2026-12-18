# PLAN-REPAIR-050 — Uji create Pengembangan & Kinerja: nilai kinerja, PIP, jenjang klinis, dan diklat

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengembangan & Kinerja |
| Ditemukan saat | Analisis dan uji create dengan data nyata ([PLANNING_UJI_CREATE_PENGEMBANGAN_KINERJA.md](../PLANNING_UJI_CREATE_PENGEMBANGAN_KINERJA.md)) |
| Repository terdampak | NewQuilvianSystemBackend dan QuilvianSystemFrontendDev. Tanpa migration |
| Status | Selesai dua putaran, lulus uji ulang live 16 Desember 2026. Backend `:7184` memakai perbaikan ini sejak 16 Desember 2026 pukul 20.50 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

M1–M17 sudah direncanakan di dokumen planning. M18–M22 ditemukan saat pengerjaan dan pengujian. M23–M27 adalah putaran 2:
sisa yang semula hanya dicatat, lalu dikerjakan atas permintaan pengguna.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | **Pegawai bernilai 4 dari 5 mendapat skor 36,4 (Sangat Kurang)** dan akan masuk program pembinaan | P0 | KPI dihitung pada skala 100; nilai yang sama kini 80 (Baik) | ✅ |
| M2 | Atasan menilai butir tanpa nama; perilaku terhitung sebagai KPI | P0 | Kode, nama, dan jenis butir disimpan | ✅ |
| M3 | Perawat dinilai dengan KPI dokter dan farmasi; sasaran pegawai tidak dipakai | P1 | Butir dari sasaran yang terkunci, atau KPI sesuai kelompok profesi | ✅ |
| M4 | Sasaran, catatan PIP, putusan sanggahan, dan jenjang klinis tidak bisa disimpan | P0 | Pelaku diambil dari akun yang login | ✅ |
| M5 | PIP, sanggahan, dan jenjang klinis yang **kedua** ditolak | P0 | Nomor dibuat otomatis: `PIP-`, `SGH-`, `JKK-2026-0001` | ✅ |
| M6 | Pengajuan jenjang klinis selalu ditolak, portofolionya hilang | P0 | Menunjuk penilaian yang sudah dirilis; portofolio terbaca komite | ✅ |
| M7 | Bagian SDM tidak bisa memilih perawat untuk PIP; perpanjangan tanpa batas | P1 | Pilihan dari seluruh RS yang nilainya di bawah 65; perpanjangan sekali; PIP yang selesai bisa ditampilkan | ✅ |
| M8 | Nilai bisa disanggah sebelum dirilis, berulang, dan tanpa batas waktu | P1 | Hanya sesudah rilis, sekali, paling lambat 7 hari; batasnya tampil di layar | ✅ |
| M9 | Alasan pengembalian hilang; tiga isian lain tidak pernah tersimpan | P1 | Alasan disimpan dan terbaca pegawai; tiga isian itu dihapus dari layar | ✅ |
| M10 | Siklus yang dibatalkan menghalangi siklus baru; indikator tidak bisa diubah | P2 | Tombol Batalkan Siklus; tombol Ubah indikator; tenggat harus berurutan | ✅ |
| M11 | Nilai OSCE selalu ditolak | P0 | Akun dokter penilai yang disimpan; nomor percobaan dihitung | ✅ |
| M12 | Rencana diklat hanya bisa punya satu sesi | P0 | Urutan sesi dihitung server; sesi hanya dari rencana yang disahkan | ✅ |
| M13 | Pegawai yang ditolak tidak bisa mendaftar lagi | P1 | Pendaftarannya dibuka kembali; alasan lama tetap tercatat | ✅ |
| M14 | Siapa saja bisa dicatat hadir; kelas 4 jam dihitung 8 jam | P1 | Hanya peserta yang disetujui; lama kelas dari jadwal | ✅ |
| M15 | Rencana draf tidak bisa dibetulkan; pengesah tidak tercatat | P1 | Tombol Ubah, Hapus, dan Kembalikan; pengaju dan pengesah dicatat | ✅ |
| M16 | Menambah aturan wajib dengan kode lama menimpa aturan itu | P1 | Ditolak saat Tambah; perubahan lewat Ubah | ✅ |
| M17 | Batas isian ikatan dinas dan SKP berbeda dari server; SKP terverifikasi sendiri | P2 | Batas disamakan; hanya SKP yang diverifikasi petugas yang dihitung dan dikirim ke OPPE | ✅ |
| M18 | **Kuota kelas tidak pernah diperiksa, dan jumlah peserta selalu 0** | P0 | Pendaftar dibaca lewat kolom sesi yang benar | ✅ |
| M19 | **Pegawai tidak punya tempat melihat sertifikatnya sendiri** | P1 | Panel Sertifikat Saya dan unduhan PDF di Daftar Pelatihan dan `/portal/learning/certificates` | ✅ |
| M20 | Penolakan yang sah di Diklat dijawab sebagai kerusakan server (kode 500) | P1 | 26 titik di tujuh kontroler dijawab 400 dengan alasannya | ✅ |
| M21 | Petugas tidak bisa memilih dokter penilai OSCE | P0 | Daftar nama dokter khusus form OSCE, tanpa membuka data master dokter | ✅ |
| M22 | Nilai ujian masih bisa ditambah sesudah sertifikat terbit; sertifikat bisa terbit walau OSCE gagal | P1 | Keduanya ditolak | ✅ |
| M23 | Presensi kelas bisa dicatat berhari-hari sebelum kelas dimulai | P1 | Dibuka satu jam sebelum kelas; tanggal presensi memakai waktu WIB | ✅ |
| M24 | Nilai direvisi menjadi 65 ke atas, tetapi PIP-nya tetap berjalan | P1 | PIP dibatalkan bersama putusan itu, dan alasannya menyebut nomor sanggahan | ✅ |
| M25 | Analis laboratorium dinilai dengan KPI resep obat; Administrasi dan Penunjang belum punya KPI | P1 | Kelompok Farmasi dipisah; empat KPI awal diisi lewat layar | ✅ |
| M26 | Pegawai tidak bisa melihat SKP miliknya | P2 | Panel SKP Saya di Daftar Pelatihan dan `/portal/learning/skp-portfolio` | ✅ |
| M27 | Kelas yang pendaftarannya sudah tutup masih ditawarkan | P2 | Tidak ditampilkan lagi di Daftar Pelatihan | ✅ |

---

## 2. Penyebab dan perbaikan

Path backend relatif terhadap `Areas/Corporate/HumanResource/`, path frontend relatif terhadap `src/`.

### Akar yang sama: nilai yang tampak tersimpan

Banyak properti model bertanda `[NotMapped]`, jadi nilainya hilang begitu disimpan: nama butir, tanggal rilis, jumlah
perpanjangan, portofolio. Uji 1 Desember tidak melihatnya karena semua kiriman dicegat. Ke-22 properti seperti ini sudah
dihapus dari empat model, supaya kode baru tidak terjebak lagi.

### M1 — Rumus nilai

`PerformanceManagement/Services/PerformanceScoreCalculator.cs` menjadi satu-satunya tempat rumus dan predikat.

- KPI = jumlah (nilai × bobot) ÷ (5 × total bobot) × 100.
- Perilaku = rata-rata nilai ÷ 5 × 100.
- Nilai akhir = 60% KPI + 40% perilaku. Bila salah satunya tidak ada, dipakai yang ada; dulu diisi angka bawaan 85.

### M2, M3 — Butir penilaian

Butir disusun `PerformanceAppraisalService.GetExpectedItemsAsync`. Sasaran terkunci didahulukan beserta bobot dan
targetnya. Tanpa sasaran, KPI disaring menurut kelompok profesi (`PerformanceProfessionGroup.cs`), yang ditentukan dari
jenis pegawai dan nama jabatan. Tujuh butir perilaku selalu ikut. Capaian disimpan di sasaran.

Nilai atasan dan skor akhir kini baru terlihat pegawai sesudah dirilis.

### M4, M5 — Pelaku dan nomor dokumen

Kontroler dulu mengirim ID kosong ke kolom yang wajib menunjuk pegawai. Nomor dokumen memakai `NumberSeriesAllocator`,
pembuat nomor yang dipakai modul lain.

### M6, M9 — Catatan tanpa kolom

`PerformanceNotes.cs` menyimpan dua isian dalam satu kolom catatan yang sudah ada, lalu memisahkannya lagi saat dibaca.
Alasan atasan kedua berada di catatan atasan; portofolio dan logbook berada di catatan komite.

### M10 — Siklus yang didahulukan

Begitu siklus 2027 dibuat, dasbor, kalibrasi, dan lembar pegawai berpindah ke 2027 padahal penilaian 2026 belum selesai.
Kini siklus terlama yang belum ditutup didahulukan, dan siklus yang masih menetapkan sasaran paling akhir.

### M18 — Kuota kelas

Relasi sesi ke pendaftaran di EF memakai kolom bayangan `TrxTrainingSessionId` yang selalu kosong. Pemetaannya tidak diubah
karena memerlukan migration. Pendaftar dibaca langsung lewat `TrainingSessionId`.

### M19, M21 — Hak akses yang tidak perlu diperluas

Dua kebutuhan ini bisa dipenuhi dengan membuka izin baru, tetapi itu ikut membuka data orang lain. Yang dipilih adalah
endpoint sempit: pegawai hanya mendapat sertifikatnya sendiri, dan form OSCE hanya mendapat nama dokter yang punya akun.

### M23–M27 — Putaran 2

- **Presensi.** Batas satu jam dipilih supaya petugas sempat mencatat peserta yang datang lebih awal. Pencatatan sesudah
  kelas tetap boleh, karena daftar hadir kertas sering dimasukkan belakangan.
- **PIP batal.** Statusnya `CANCELLED` dengan label Dibatalkan. Nilai yang direvisi tetapi masih di bawah 65 tidak mengubah
  PIP-nya.
- **Kelompok profesi.** `PerformanceProfessionGroup` kini mengenal Medis, Keperawatan, Farmasi, Penunjang, dan Administrasi.
- **KPI awal.** Nama dan targetnya hanya titik awal yang umum dipakai rumah sakit. Bagian SDM perlu menyesuaikannya lewat
  tombol Ubah.

---

## 3. Berkas yang berubah

| Repository | Berkas |
| --- | --- |
| Backend, baru | `PerformanceManagement/Services/` PerformanceScoreCalculator, PerformanceProfessionGroup, PerformanceNotes; `Tests/…/PerformanceAppraisalRulesTests.cs`; `Tests/…/TrainingDeliveryRulesTests.cs` |
| Backend, diubah | `PerformanceManagement/`: konstanta nomor, 3 kontroler, 2 DTO, 4 model, 8 layanan beserta antarmukanya. `LearningAndDevelopment/`: 9 kontroler, 5 DTO, 11 layanan beserta antarmukanya. `Tests/…/TrainingExpiryRadarBroadcastTests.cs` (alamat tautan) |
| Frontend, baru | `components/view/hr/learning/` my-certificates-panel, my-certificates-view, my-skp-panel, my-skp-view; `tests/unit/hr-performance-learning-create.test.mjs` |
| Frontend, diubah | Delapan layar dan dua dialog Penilaian Kerja; lima layar dan empat dialog Diklat; halaman `/portal/learning/certificates` dan `/portal/learning/skp-portfolio`; konstanta dan service kinerja serta diklat |

Endpoint baru:

| Tag | Method | Path | Hak akses |
| --- | --- | --- | --- |
| Corporate - HRD Performance Cycles & Goal Cascading | PUT | `api/v1/corporate/hrd/performance/kpi-catalogs/{id}` | `PerformanceCycleGoal:ManageMetric` |
| Corporate - HRD Performance Improvement Plan & Clinical Ladder | GET | `api/v1/corporate/hrd/performance/pip/candidates` | `PerformancePipAndCareer:ManagePip` |
| Corporate - HRD Training Enrollment & Budget Governance | GET | `api/v1/corporate/hrd/learning/enrollments/mine/certificates`, `/{certificateId}/pdf`, dan `…/mine/skp-portfolio` | `TrainingEnrollment:Submit` |
| Corporate - HRD Clinical Competency & OSCE Assessment | GET | `api/v1/corporate/hrd/training/sessions/{sessionId}/assessments/clinical-osce/assessors` | `ClinicalOsceAssessment:Grade` |

---

## 4. Uji ulang

Hasil KJ-01 s.d. S-01 ada di bagian 10 dokumen planning. Uji yang khusus untuk perbaikan ini:

| Perbaikan | Bukti |
| --- | --- |
| M1, M2 | Novi 80,0; Wulan 51,6 (bobot 40/30/30); Rahmat 60,0 tanpa KPI. Semua nama butir tampil |
| M5 | Dua nilai rendah dirilis bersama: `PIP-2026-0001` dan `PIP-2026-0002` |
| M8 | Sanggahan kedua, sanggahan sesudah menerima hasil, dan sanggahan hari ke-9 ditolak |
| M18 | Gelombang 3 berkapasitas 1 menampilkan 1/1; pendaftar berikutnya ditolak 409 |
| M19 | Novi membuka dan melihat `CERT-SES-2026-000001` dari Layanan Saya |
| M20 | Menit hadir berlebih dan pegawai tak terdaftar: 500 → 400 |
| M21 | Yudha memilih dr. Bambang Sudiro, Sp.PD; tersimpan sebagai akun dokter itu |
| M22 | Nilai baru untuk Novi sesudah sertifikat terbit ditolak 400 |
| M23 | Kelas 21 Desember dicatat 16 Desember: ditolak, "mulai 21-12-2026 07:00 WIB"; tidak ada baris baru |
| M24 | Andi 60 → `PIP-2026-0003` → sanggahan → 72 (Cukup) → PIP Dibatalkan oleh `SGH-2026-0003` |
| M25 | Andi, Kepala Unit TI, dinilai dengan tiga KPI Administrasi tanpa KPI resep obat |
| M26 | Novi melihat 4 SKP terverifikasi dan 2,5 menunggu; panelnya tidak tampil untuk Rahmat |
| M27 | Pukul 20.50 hanya `SES-2026-B1` yang masih ditawarkan |

---

## 5. Dicatat, belum dikerjakan

| Hal | Dampak |
| --- | --- |
| Penalti ikatan dinas hanya mendapat nomor tagihan | Belum diteruskan ke Finance; itu pekerjaan modul Finance |
| Skor Awal pada PIP mengikuti nilai terakhir | PIP yang dibatalkan menampilkan nilai sesudah revisi. Alasan pembatalannya tetap tercatat |
| Kelompok profesi dibaca dari nama jabatan | Jabatan baru dengan nama yang tidak lazim masuk Administrasi, sampai pegawainya punya sasaran sendiri |
