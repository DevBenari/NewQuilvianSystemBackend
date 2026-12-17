# Planning — Uji Create Pengembangan & Kinerja (data nyata, termasuk perbaikan yang menghalangi)

| Field | Nilai |
| --- | --- |
| Tanggal | 16 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengembangan & Kinerja (16 menu: 8 Penilaian Kerja, 8 Diklat) |
| Repository terdampak | `NewQuilvianSystemBackend` dan `QuilvianSystemFrontendDev`. Tanpa migration |
| Lingkungan | Frontend `http://localhost:3000` (`HamzahV2`, HEAD `b6aa5a930`), backend uji `https://localhost:7185` (`MHamzah`, HEAD `072982db`), DB dev `QuilvianNewDevHamzah` |
| Status | Disetujui dan selesai diuji 16 Desember 2026: 23 langkah dan 5 uji putaran 2 lulus. Backend `:7184` sudah memakai versi ini sejak pukul 20.50. Hasil di bagian 10; perbaikan di [PLAN-REPAIR-050](plan-repair/plan-repair-050-uji-create-pengembangan-kinerja.md) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (masalah dicatat di Plan & Repair nomor 050 → perbaikan → uji ulang) |

---

## 1. Latar belakang

Tiga kelompok sebelumnya sudah lulus uji create:
[Penjadwalan & Kehadiran](PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md),
[Pengelolaan Tenaga Kerja](PLANNING_UJI_CREATE_PENGELOLAAN_TENAGA_KERJA.md), dan
[Kompensasi & Kesejahteraan](PLANNING_UJI_CREATE_KOMPENSASI_KESEJAHTERAAN.md). Kelompok keempat adalah Pengembangan &
Kinerja: penilaian kerja tahunan pegawai, pembinaan, jenjang karier perawat, dan diklat.

Menu ini pernah diuji 1 Desember 2026
([PLAN-REPAIR-014](plan-repair/plan-repair-014-pengembangan-kinerja-siap-go-live.md)), tetapi saat itu semua kiriman
dicegat dan akunnya memegang semua izin. Penyimpanan ke basis data belum pernah dibuktikan. Pemeriksaan kali ini
menemukan bahwa **layarnya terbuka, tetapi banyak tombol simpannya akan ditolak basis data, dan nilai kinerjanya salah
hitung**.

Temuan di bawah berasal dari membaca kode dan isi DB dev. Yang sudah terbukti dari data nyata hanya T1 dan T2, dari
lembar penilaian Novi. Sisanya dipastikan saat uji.

### 1.1 Kondisi data DB dev (dibaca 16 Desember 2026, baca-saja)

| Data | Jumlah | Arti |
| --- | ---: | --- |
| Siklus penilaian | 1 | `PK-2026-UAT`, tahunan 2026, tahap Penilaian Berjalan |
| Indikator | 12 | 7 perilaku AKHLAK dan 5 KPI |
| Lembar penilaian | 1 | Novi, dinilai Endang. Nilainya **36,4 (Sangat Kurang)**, padahal semua butir diberi 4 dari 5 |
| Sasaran, sesi kalibrasi, sanggahan, PIP, jenjang klinis | 0 | Belum pernah tersimpan |
| Rencana diklat dan sesi | 1 dan 1 | `TNA-2026-0001` masih draf, tetapi sesinya (BHD, 21 Desember) sudah membuka pendaftaran |
| Pendaftaran diklat | 1 | Novi, sudah disetujui |
| Aturan wajib STARKES | 5 | BHD, K3RS, PPI, SBAR, Sasaran Keselamatan Pasien |
| Presensi, ujian, sertifikat, SKP, ikatan dinas | 0 | Belum pernah tersimpan |

### 1.2 Temuan: Penilaian Kerja

Path relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/PerformanceManagement/`.

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Nilai KPI tidak diubah ke skala 100 | `Services/PerformanceAppraisalService.cs`, `SubmitManagerAppraisalAsync` | Nilai 4 dari 5 dihitung 4, bukan 80. Begitu dirilis, pegawai yang bernilai baik otomatis masuk program pembinaan |
| T2 | Nama dan jenis butir tidak ikut tersimpan | `Models/HrdPerformanceAppraisalDetail.cs` (`MetricCatalogId` tanpa kolom; kolom `MetricOrCode` dan `ItemTitle` kosong) | Atasan melihat butir tanpa nama. Semua perilaku terhitung sebagai KPI, dan nilai perilakunya selalu 85 |
| T3 | Sasaran pegawai tidak dipakai saat menilai | `GetMyAppraisalAsync`: semua indikator aktif, bobot 10 | Perawat dinilai dengan KPI jam visite dokter dan waktu tunggu obat racikan |
| T4 | Pelaku dikirim kosong ke kolom yang wajib menunjuk pegawai | `Controllers/PerformanceCyclesController.cs:197`, `PerformancePipAndCareerController.cs`, `PerformanceCalibrationController.cs` | **Tidak bisa disimpan:** sasaran, catatan mingguan PIP, putusan sanggahan, pengajuan dan putusan jenjang klinis |
| T5 | Nomor dokumen tidak diisi, padahal harus unik | `PipNumber`, `DisputeNumber`, `ReviewNumber` | Dokumen pertama tersimpan, dokumen **kedua** ditolak. Bila dua pegawai bernilai rendah dirilis bersama, seluruh rilis gagal |
| T6 | Atasan kedua tidak punya hak meninjau | Hak `SecondLineReview` hanya di dua jabatan SDM | Server hanya menerima atasan kedua yang sebenarnya: Kepala Keperawatan, Direktur Utama, atau Manajer HR. Penilaian perawat berhenti di sini |
| T7 | Pengajuan jenjang klinis tidak mencatat penilaian kinerjanya, dan portofolionya hilang | `Services/ClinicalCareerLadderService.cs` | Selalu ditolak basis data. Haknya juga tidak dipegang jabatan mana pun |
| T8 | Pilihan pegawai pada Terbitkan PIP hanya bawahan langsung pembuka layar | `performance-pip-view.jsx` (`getSubordinateAppraisals`) | Bagian SDM tidak bisa memilih perawat |
| T9 | Batas perpanjangan PIP dan batas 7 hari sanggahan tidak berlaku | `ExtensionCount` dan `PublishedDate` tanpa kolom | PIP bisa diperpanjang terus. Nilai bisa disanggah sebelum dirilis atau berbulan-bulan sesudahnya |
| T10 | Beberapa catatan hilang sesudah disimpan | `SelfNotes`, `SecondLineReviewNotes`, `EmployeeAcknowledgmentNotes` tanpa kolom | Atasan tidak tahu mengapa lembarnya dikembalikan |
| T11 | Siklus yang dibatalkan tetap menghalangi siklus baru | `Services/PerformanceCycleService.cs`, `CreateCycleAsync` | Salah buat siklus 2027, lalu dibatalkan, tidak bisa dibuat ulang |
| T12 | Indikator tidak bisa diubah atau dinonaktifkan; batas panjang isian layar melebihi kolomnya | Hanya ada `POST kpi-catalogs` | Indikator respons IGD yang berlaku untuk "semua" ikut menilai petugas pendaftaran dan tidak bisa diperbaiki |

### 1.3 Temuan: Diklat

Path relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/LearningAndDevelopment/`.

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T13 | Hak menilai ujian teori dan OSCE tidak dipegang jabatan mana pun | Izin `TheoryPostTestAssessment:Grade`, `ClinicalOsceAssessment:Grade` | Tidak ada hasil ujian, sehingga **tidak ada sertifikat yang bisa terbit** |
| T14 | Penilai OSCE dikirim sebagai ID dokter, sedangkan kolomnya menunjuk akun | `Services/ClinicalOsceAssessmentService.cs` | OSCE selalu ditolak. Percobaan kedua juga ditolak karena nomornya selalu 1 |
| T15 | Urutan sesi selalu 1 | `training-sessions-view.jsx` (tidak ada isiannya) | Rencana yang sudah punya sesi tidak bisa diberi sesi kedua |
| T16 | Mendaftar ulang sesudah ditolak gagal di basis data | `Services/TrainingEnrollmentService.cs` | Pegawai yang ditolak karena jadwal tidak bisa ikut lagi di kelas yang sama |
| T17 | Presensi menerima siapa saja, dan lamanya selalu 480 menit | `Services/TrainingAttendanceService.cs`, `TrainingAttendanceQrModal.jsx` | Pegawai yang tidak terdaftar bisa ikut ujian. Kelas 4 jam dihitung baru hadir 50%, sehingga perawat (wajib 100%) tidak bisa ujian |
| T18 | Staf pembuat rencana diklat bisa mengesahkannya sendiri; pengaju dan pengesah tidak dicatat | Izin `AnnualTrainingPlan:Approve` di Staf, `Services/AnnualTrainingPlanService.cs` | Anggaran disahkan tanpa diperiksa orang lain |
| T19 | Rencana draf tidak bisa diubah atau dihapus dari layar | Endpoint ada, tombolnya tidak ada | Salah ketik anggaran tidak bisa dibetulkan |
| T20 | Menambah aturan wajib dengan kode yang sudah ada menimpa aturan lama | `Services/MandatoryTrainingRuleService.cs` | Aturan BHD bisa berubah tanpa disadari |
| T21 | Batas isian ikatan dinas dan SKP berbeda dari server | Layar 1–120 bulan, server 12–36; nama kegiatan SKP 200 huruf, kolom 100 | Ditolak sesudah ditekan Simpan |
| T22 | SKP langsung dianggap terverifikasi bila nomor sertifikatnya diisi | `Services/PlataranSehatSkpService.cs` | Angka 50 SKP bisa terpenuhi tanpa diperiksa |
| T23 | Tautan pada pengingat sertifikat kedaluwarsa menuju halaman yang tidak ada | `Services/TrainingExpiryRadarService.cs:152` | Pegawai yang menekan pengingat mendapat 404 |

### 1.4 Yang sudah benar

Urutan status penilaian dijaga server: mandiri → atasan langsung → atasan kedua → kalibrasi → rilis. Kepala unit yang
langsung di bawah Direktur tidak menunggu atasan kedua. Nilai 5 wajib berbukti. Sertifikat hanya terbit untuk peserta
yang lulus, ujian teori dibatasi tiga kali, dan bentrok ruang diperiksa.

---

## 2. Tujuan dan contoh di rumah sakit

Memastikan satu putaran penilaian kinerja dan satu kelas diklat bisa dijalankan sampai selesai oleh jabatan yang
sebenarnya, dengan nilai yang benar.

**Contoh 1 — nilai Novi, perawat rawat inap.** Endang memberi 4 dari 5 di semua butir.

| | Hari ini | Sesudah diperbaiki |
| --- | --- | --- |
| Butir yang dinilai | 12, termasuk KPI dokter dan farmasi | 8: satu KPI keperawatan dan tujuh perilaku |
| Nilai akhir | 36,4 — Sangat Kurang | **80,0 — Baik** |
| Sesudah dirilis | Otomatis masuk PIP 60 hari | Boleh mengajukan PK I → PK II |

**Contoh 2 — pelatihan Bantuan Hidup Dasar.** Novi hadir penuh, lulus ujian teori dan OSCE.

| | Hari ini | Sesudah diperbaiki |
| --- | --- | --- |
| Nilai ujian | Tidak ada jabatan yang boleh mengisinya | Yudha mengisi, dokter penilai tercatat |
| Sertifikat | Tidak pernah terbit | Terbit, dan bisa diunduh Novi dari Layanan Saya |

---

## 3. Gambaran

### 3.1 Lembar Evaluasi Atasan

```text
┌─ Evaluasi Atasan — Novi Ariyanti ──────────────────────────────────┐
│ KPI (60%)                                  Bobot  Mandiri  Atasan  │
│ Angka Kejadian Pasien Jatuh Rawat Inap      100%     4      [ 4 ]  │
│ Perilaku (40%)                                                     │
│ Berorientasi Pelayanan                        –      4      [ 4 ]  │
│ Akuntabel                                     –      4      [ 4 ]  │
│ … lima butir lain                                                  │
│ ⓘ KPI 80,0 × 60% + Perilaku 80,0 × 40% = 80,0 (Baik)               │
└────────────────────────────────────────────────────────────────────┘
```

Hari ini kolom nama butirnya kosong.

### 3.2 Alur data uji

```text
Novi      ─▶ Endang nilai ─▶ atasan kedua setujui ─┐
                                                   ├▶ kalibrasi ─▶ rilis ─▶ Novi menyanggah ─▶ PK II
Wulan     ─▶ Direktur nilai (rendah) ──────────────┤               ├▶ Wulan masuk PIP ─▶ lulus
Rahmat    ─▶ Direktur nilai (rendah) ──────────────┘               └▶ Rahmat masuk PIP

Rencana diklat ─▶ disahkan ─▶ sesi ─▶ daftar ─▶ hadir ─▶ ujian teori ─▶ OSCE ─▶ sertifikat ─▶ SKP
```

### 3.3 Rumus nilai

- **KPI** = jumlah (nilai × bobot) ÷ (5 × total bobot) × 100.
- **Perilaku** = rata-rata nilai ÷ 5 × 100.
- **Nilai akhir** = 60% KPI + 40% Perilaku. Bila pegawai tidak punya butir KPI, nilai akhir diambil dari perilaku saja,
  bukan dari angka bawaan 85 seperti sekarang.

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Urutan kerja | **Perbaiki dulu 17 masalah pada bagian 5.1**, dicatat di PLAN-REPAIR-050, baru uji 23 langkah | Uji dulu; penilaian berhenti di atasan kedua dan diklat berhenti di ujian |
| 2 | Penulisan data | **Data sungguhan ke DB dev lewat layar**, sama seperti kelompok sebelumnya | Mencegat kiriman; itu yang membuat masalah ini lolos 1 Desember |
| 3 | Butir yang dinilai (T3) | **Sasaran yang sudah dikunci**, ditambah tujuh perilaku. Bila belum punya sasaran, KPI sesuai kelompok profesinya | Semua pegawai wajib punya sasaran dulu; penilaian 2026 tidak bisa berjalan |
| 4 | Nilai Novi yang salah | **Dikembalikan atasan kedua, lalu diisi ulang.** Sekaligus menguji jalur pengembalian | Dihitung ulang lewat SQL; nama butirnya tetap tidak bisa dipulihkan |
| 5 | Atasan kedua (T6) | **Hak tinjauan diberikan ke Kepala Keperawatan, Direktur Utama, dan Manajer HR**, dicabut dari Staf Administrasi Kepegawaian | Bagian SDM yang meninjau; bertentangan dengan aturan server |
| 6 | Rencana diklat (T18) | **Yudha mengajukan, Hartini mengesahkan** | Direktur Utama yang mengesahkan; menunya perlu dibuka untuk Direktur |
| 7 | Pengisi nilai ujian (T13) | **Yudha mengisi** nilai teori dan OSCE. Dokter penilai dipilih di form dan tercatat. Sertifikat diterbitkan Hartini | Dokter penilai mengisi sendiri; semua dokter perlu menu Diklat |
| 8 | Pengaju jenjang klinis (T7) | **Perawat dan Kepala Ruangan saja** (empat jabatan) | Semua pegawai; staf keuangan ikut melihat menu PK I–V |
| 9 | Catatan yang tidak punya kolom (T10) | Alasan pengembalian dan portofolio **disimpan di kolom catatan yang ada**. Catatan mandiri, catatan konfirmasi pegawai, dan rekomendasi pengembangan **disembunyikan** supaya orang tidak mengetik sesuatu yang hilang | Menambah kolom lewat migration; perlu izin terpisah |
| 10 | Akun Cahyo Pamungkas, Kepala Keperawatan | **Sandinya direset Hartini** lewat tombol Reset Sandi yang sudah ada, karena sandinya tidak diketahui. Sandi barunya hanya disimpan di berkas uji lokal | Uji jalur atasan kedua dilewati; persetujuan penilaian perawat tidak terbukti |
| 11 | Siklus `PK-2026-UAT` | **Tidak ditutup.** Pindah tahap tidak bisa dibatalkan, dan pegawai lain belum mengisi | Dipindah sampai Ditutup; penilaian 2026 pegawai lain berakhir |
| 12 | Bila ada masalah baru | Tidak bisa simpan atau 5xx langsung diperbaiki; masalah kecil dicatat. Menyalakan ulang `:7184` ditanyakan dulu | Berhenti di setiap kegagalan |

Tujuh izin pada bagian 5.2 dipasang lewat **SQL tulis ke DB dev**, karena Akses Role menimpa seluruh izin jabatan dan bisa
menghapus izin tersembunyinya. Menyetujui rencana ini berarti menyetujui SQL itu dan reset sandi pada keputusan 10.

---

## 5. Isi

### 5.1 Perbaikan sebelum uji (PLAN-REPAIR-050)

P0 = tidak bisa disimpan atau hasilnya salah; P1 = aturan tidak berjalan; P2 = kenyamanan dan batas isian.

| No | Masalah | Prioritas | Perbaikan | Sisi |
| --- | --- | :---: | --- | :---: |
| M1 | Rumus nilai salah (T1) | P0 | Memakai rumus bagian 3.3 untuk penilaian mandiri dan atasan | BE |
| M2 | Butir tanpa nama dan jenis (T2) | P0 | Kode, nama, dan jenis butir disimpan di kolom yang sudah ada, lalu dibaca kembali | BE |
| M3 | Sasaran tidak dipakai (T3) | P1 | Butir dan bobot dari sasaran terkunci; capaiannya disimpan di sasaran. Tanpa sasaran, KPI disaring menurut kelompok profesi. Form sasaran hanya menawarkan KPI | BE, FE |
| M4 | Pelaku kosong (T4) | P0 | Pelaku diambil dari akun yang login, bukan dari isian layar | BE |
| M5 | Nomor dokumen kosong (T5) | P0 | Nomor PIP, sanggahan, dan jenjang klinis dibuat otomatis dengan pembuat nomor yang sudah ada | BE |
| M6 | Jenjang klinis (T7) | P0 | Menunjuk penilaian terakhir yang sudah dirilis; nilainya minimal 75. Portofolio dan logbook disimpan dan tampil di form putusan. Status Perlu Revisi diberi label | BE, FE |
| M7 | PIP (T8, T9) | P1 | Pilihan pegawai dari seluruh lembar yang nilainya di bawah 65. Skor awal dari lembar penilaian. Perpanjangan hanya sekali. Satu pegawai tidak bisa punya dua PIP berjalan. Nama pegawai tampil | BE, FE |
| M8 | Sanggahan (T9) | P1 | Hanya sesudah rilis dan paling lambat 7 hari. Satu lembar, satu sanggahan berjalan | BE, FE |
| M9 | Catatan hilang (T10) | P1 | Sesuai keputusan 9 | BE, FE |
| M10 | Siklus dan indikator (T11, T12) | P2 | Siklus yang dibatalkan tidak menghalangi. Indikator bisa diubah dan dinonaktifkan (satu endpoint baru). Batas isian disamakan | BE, FE |
| M11 | OSCE (T14) | P0 | Akun dokter penilai yang disimpan; dokter tanpa akun ditolak dengan pesan jelas. Nomor percobaan dihitung. Nama penilai yang tampil adalah yang sebenarnya | BE |
| M12 | Sesi kedua ditolak (T15) | P0 | Urutan dihitung server. Sesi hanya dari rencana yang sudah disahkan | BE |
| M13 | Daftar ulang (T16) | P1 | Pendaftaran yang ditolak dibuka kembali. Batas waktu pendaftaran diperiksa, penyetuju dicatat | BE |
| M14 | Presensi (T17) | P1 | Hanya peserta yang disetujui. Lama kelas diisi otomatis dari jadwal sesi | BE, FE |
| M15 | Rencana diklat (T18, T19) | P1 | Pengaju dan pengesah dicatat. Tombol Ubah dan Hapus untuk draf. Tombol Sahkan mengikuti izin | BE, FE |
| M16 | Aturan wajib (T20) | P1 | Kode yang sudah ada ditolak saat Tambah; perubahan lewat tombol Ubah | BE, FE |
| M17 | Ikatan dinas, SKP, dan pengingat (T21–T23) | P2 | Batas isian disamakan. Biaya yang ditanggung RS tidak boleh melebihi biaya total. SKP terverifikasi hanya lewat tombol Verifikasi. Tautan pengingat dibetulkan | BE, FE |

### 5.2 Izin yang diubah

| Jabatan | Ditambah | Dicabut | Cara |
| --- | --- | --- | --- |
| Kepala Keperawatan, Direktur Utama, Manajer HR | `PerformanceAppraisal:SecondLineReview` | – | SQL (3) |
| Perawat IGD, Perawat Rawat Inap, Perawat Rawat Jalan, Kepala Ruangan | `PerformancePipAndCareer:ApplyClinicalCareer` | – | SQL (4) |
| Staf Administrasi Kepegawaian | `TheoryPostTestAssessment:Grade`, `ClinicalOsceAssessment:Grade` | `AnnualTrainingPlan:Approve`, `PerformanceAppraisal:SecondLineReview`, `PerformanceCalibration:ManageDispute`, `PlataranSehatSkp:Verify` | Akses Role |

Izin Kepala Bagian SDM tidak berubah. Izin lama dicadangkan dulu sehingga bisa dipulihkan, dan seluruh perubahan ini perlu
diulang saat go-live. Peran SuperAdmin, termasuk milik dokter, tidak disentuh.

### 5.3 Langkah uji

Sebuah langkah **berhasil** bila pesan sukses tampil, tidak ada 5xx atau galat halaman, data tetap ada sesudah halaman
dimuat ulang, dan angkanya cocok di DB.

Pelaku: H = Hartini (Kepala Bagian SDM), Y = Yudha (Staf Administrasi Kepegawaian), E = Endang (Kepala Ruangan),
C = Cahyo (Kepala Keperawatan), D = dr. Hendra (Direktur Utama), N = Novi (perawat), W = Wulan (Kepala Instalasi
Farmasi), R = Rahmat (Kepala Unit Pendaftaran).

**A. Penilaian Kerja**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| KJ-01 | Sasaran Kinerja | Buat siklus Tahunan 2027 → Penetapan Sasaran. Buat Semester I 2027 → batalkan → buat lagi | Rentang yang sama; tanggal terbalik | H | Siklus 2027 siap diisi. Siklus yang dibatalkan tidak menghalangi |
| KJ-02 | Indikator Individu | Tambah dua KPI farmasi: Ketepatan Stok Obat dan Telaah Resep. Ubah KPI respons IGD dari Semua menjadi Medis | Kode yang sama dengan huruf kecil | H | 14 indikator; petugas pendaftaran tidak lagi dinilai dengan KPI IGD |
| KJ-03 | Sasaran Kinerja | Tetapkan sasaran Wulan untuk 2026: tiga KPI, bobot 40/30/30 → setujui dan kunci | Total 90%; indikator yang sama dua kali; diubah sesudah dikunci | H | Terkunci. Pencatatnya Hartini |
| KJ-04 | Layanan Saya › Penilaian | C mengembalikan lembar Novi dengan alasan → N mengisi ulang. W dan R mengisi | Nilai 5 tanpa bukti; alasan kosong | C, N, W, R | Novi 8 butir, Wulan 10 (3 sasaran + 7 perilaku), Rahmat 7. Alasan pengembalian terbaca |
| KJ-05 | Evaluasi Atasan | E menilai Novi 4 di semua butir. D menilai Wulan KPI 2/3/2 dan perilaku 3, serta Rahmat 3 di semua butir | E membuka lembar Wulan | E, D | Nama semua butir tampil. Nilai **80,0 / 51,6 / 60,0** |
| KJ-06 | Evaluasi Atasan | C menyetujui lembar Novi | Y tidak melihat tombolnya | C | Siap dikalibrasi |
| KJ-07 | Sidang Kalibrasi | Buat sesi → sesuaikan Novi menjadi 86 → sahkan dan rilis | Alasan di bawah 50 huruf; skor 101 | H | Tiga lembar dirilis. **Dua PIP terbentuk dengan nomor berbeda**, dan Novi tidak masuk PIP |
| KJ-08 | Sanggah Banding | N dan W menyanggah → H merevisi nilai Novi menjadi 88 dan mempertahankan nilai Wulan. R menerima hasilnya | Menyanggah dua kali; R menyanggah sesudah menerima | N, W, R, H | Dua nomor sanggahan. Novi 88, Wulan tetap 51,6 |
| KJ-09 | Tindak Lanjut (PIP) | Catatan minggu 1 dan 2 untuk Wulan → perpanjang → nyatakan lulus | Catatan di bawah 20 huruf; perpanjangan kedua; PIP baru untuk Rahmat yang masih berjalan | H | Wulan Lulus, Rahmat Berjalan |
| KJ-10 | Jenjang Karier Klinis | N mengajukan PK I → PK II → H meminta revisi → N mengajukan lagi → H merekomendasikan dengan nomor SK | Loncat ke PK III; tanpa portofolio; W tidak melihat menunya | N, H | Disetujui. Portofolio terbaca di form putusan |
| KJ-11 | Hasil Penilaian | Cocokkan sebaran nilai dengan DB | – | H | Baik 1, Kurang 2 |

**B. Diklat**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| DK-01 | Master Aturan Wajib | Tambah aturan Triase IGD, masa berlaku 12 bulan → ubah menjadi 24 | Kode BHD yang sudah ada; 36 bulan | H | Enam aturan. Aturan BHD tidak berubah |
| DK-02 | Rencana Tahunan TNA | Y membuat rencana PPI 2027 → ubah anggaran → ajukan → H mengembalikan → Y membetulkan → H mengesahkan. `TNA-2026-0001` diajukan dan disahkan | Anggaran 0; tanggal terbalik; Y mengesahkan | Y, H | Dua rencana disahkan, pengaju dan pengesahnya tercatat |
| DK-03 | Sesi & Kelas | Dua sesi BHD pada hari uji: Gelombang 2, dan Gelombang 3 berkapasitas 1 | Ruang bentrok; jam terbalik; kapasitas 0 | Y, H | Sesi ke-2 dan ke-3 dari rencana yang sama tersimpan |
| DK-04 | Pendaftaran (Layanan Saya) | N mendaftar Gelombang 2 → E menolak → N mendaftar lagi → E lalu Y menyetujui. R mengisi Gelombang 3 | W mendaftar Gelombang 3 yang penuh | N, E, R, D, Y | Novi terdaftar, dan alasan penolakannya pernah terbaca |
| DK-05 | Sesi › Presensi | Novi dan Rahmat masuk dan keluar | Endang yang tidak terdaftar | Y | Lama kelas terisi dari jadwal. Novi hadir 100% |
| DK-06 | Meja Asesmen › Teori | Nilai Novi 60, lalu remedial 85 | Ujian lagi sesudah lulus | Y | Percobaan 1 gagal, percobaan 2 lulus |
| DK-07 | Meja Asesmen › OSCE | Novi dinilai dr. Bambang Sudiro, Sp.PD: gagal, lalu lulus | Tanpa tanda tangan penilai | Y | Dua percobaan tersimpan dengan nama penilai yang benar |
| DK-08 | Registri e-Sertifikat | Terbitkan sertifikat Novi → buka PDF → N melihatnya di Layanan Saya | Terbit dua kali; Rahmat yang belum ujian | H, N | Satu sertifikat dan PDF-nya terbuka |
| DK-09 | Portofolio 50 SKP | Y mencatat dua kegiatan Novi → H memverifikasi satu → sinkronkan | Nama kegiatan 101 huruf | Y, H | Hanya satu yang terhitung terverifikasi |
| DK-10 | Ikatan Dinas | Novi 24 bulan, biaya Rp25 juta. Rahmat 12 bulan Rp12 juta → wanprestasi | 6 bulan; biaya RS melebihi total | H | Satu aktif. Penalti Rahmat cocok dengan hitungan manual |
| DK-11 | Dasbor & Radar | Cocokkan angka dengan DB. Kirim Pengingat dan Pendamping Shift **dicegat** | – | H | Angka cocok. Tautan pengingat menuju halaman yang ada |

**C. Sapuan**

| No | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | --- |
| S-01 | Buka 16 menu dan 7 halaman Layanan Saya, periksa tombol per jabatan, dan lebar ponsel 390 px | H, Y, E, C, D, N | Tidak ada 5xx. Tombol sesuai izin |

---

## 6. File dan endpoint

### 6.1 File yang dibuat

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/PerformanceManagement/Services/PerformanceScoreCalculator.cs` | Rumus nilai dan predikat, dipakai penilaian mandiri, atasan, kalibrasi, dan sanggahan |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/PerformanceAppraisalRulesTests.cs` | Uji M1 s.d. M10 |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/TrainingDeliveryRulesTests.cs` | Uji M11 s.d. M17 |
| `QuilvianSystemFrontendDev/tests/unit/hr-performance-learning-create.test.mjs` | Uji isi kiriman dan penjagaan tombol |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/pkn-1216-*` | Skrip uji, cadangan izin, dan ID data yang terbentuk (di-gitignore) |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-050-uji-create-pengembangan-kinerja.md` | Register M1–M17 dan temuan baru dari uji |

### 6.2 File yang diubah

Path backend relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/`, path frontend relatif terhadap
`QuilvianSystemFrontendDev/src/components/view/hr/`.

| File | Perbaikan |
| --- | :---: |
| `PerformanceManagement/Services/PerformanceAppraisalService.cs` | M1, M2, M3, M9 |
| `PerformanceManagement/Services/PerformanceGoalService.cs`, `PerformanceCycleService.cs`, `Controllers/PerformanceCyclesController.cs` | M3, M4, M10 |
| `PerformanceManagement/Services/PerformanceCalibrationService.cs`, `PerformanceDisputeService.cs`, `Controllers/PerformanceCalibrationController.cs` | M1, M4, M5, M8 |
| `PerformanceManagement/Services/PerformanceImprovementPlanService.cs`, `ClinicalCareerLadderService.cs`, `PerformanceListQueryService.cs`, `Controllers/PerformancePipAndCareerController.cs` | M4, M5, M6, M7 |
| `LearningAndDevelopment/Services/ClinicalOsceAssessmentService.cs`, `TrainingSessionService.cs`, `TrainingEnrollmentService.cs`, `TrainingAttendanceService.cs` | M11, M12, M13, M14 |
| `LearningAndDevelopment/Services/AnnualTrainingPlanService.cs`, `MandatoryTrainingRuleService.cs`, `TrainingBondingService.cs`, `PlataranSehatSkpService.cs`, `TrainingExpiryRadarService.cs` beserta controllernya | M15, M16, M17 |
| `performance/performance-appraisals-view.jsx`, `performance-pip-view.jsx`, `performance-disputes-view.jsx`, `clinical-ladder-view.jsx`, `kpi-catalogs-view.jsx`, `modal/*` | M3, M6 s.d. M10 |
| `learning/annual-plans-view.jsx`, `training-sessions-view.jsx`, `mandatory-rules-view.jsx`, `skp-tracker-view.jsx`, `modal/*` | M12, M14 s.d. M17 |
| `QuilvianSystemFrontendDev/src/lib/services/hr/performance-service.js`, `learning-service.js` | M7, M10, M15, M16 |

Label 16 menu **tidak berubah** (keputusan klien, dijaga unit test). Berkas `MasterData/Workflow/*`,
`WorkflowManagement/*`, dan `workflow-*` di frontend sedang dikerjakan sesi lain dan **tidak disentuh**.

### 6.3 Endpoint yang dipakai

#### Corporate - HRD Performance Cycles & Goal Cascading

Base URL: `api/v1/corporate/hrd/performance`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/cycles`, `/cycles/{id}/transition` | Buat siklus, pindah tahap | `PerformanceCycleGoal:ManageCycle` |
| POST | `/kpi-catalogs` | Tambah indikator | `PerformanceCycleGoal:ManageMetric` |
| PUT | `/kpi-catalogs/{id}` **(baru, M10)** | Ubah dan nonaktifkan indikator | `PerformanceCycleGoal:ManageMetric` |
| POST | `/goals/cascading`, `/goals/staff/{staffId}/approve` | Tetapkan, lalu setujui dan kunci sasaran | `PerformanceCycleGoal:ManageGoal` |

#### Corporate - HRD Performance Appraisals & Multi-Level Review

Base URL: `api/v1/corporate/hrd/performance/appraisals`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/self-submit` | Kirim evaluasi mandiri | `PerformanceAppraisal:SelfAssess` |
| POST | `/{id}/manager-assess` | Nilai atasan langsung | `PerformanceAppraisal:ManagerAssess` |
| POST | `/{id}/second-line-review` | Setujui atau kembalikan | `PerformanceAppraisal:SecondLineReview` |
| POST | `/{id}/acknowledge` | Pegawai menerima hasil | `PerformanceAppraisal:Acknowledge` |

#### Corporate - HRD Performance Calibration & Dispute Resolution

Base URL: `api/v1/corporate/hrd/performance`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/calibration/sessions`, `/calibration/override-score`, `/calibration/sessions/{id}/finalize` | Sesi, penyesuaian skor, pengesahan dan rilis | `PerformanceCalibration:ManageCalibration` |
| POST | `/disputes/submit` | Ajukan sanggahan | `PerformanceCalibration:SubmitDispute` |
| POST | `/disputes/{id}/adjudicate` | Putuskan sanggahan | `PerformanceCalibration:ManageDispute` |

#### Corporate - HRD Performance Improvement Plan & Clinical Ladder

Base URL: `api/v1/corporate/hrd/performance`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/pip/issue-contract`, `/pip/{id}/weekly-logs`, `/pip/{id}/final-verdict` | Terbitkan, catat mingguan, putuskan | `PerformancePipAndCareer:ManagePip` |
| POST | `/clinical-ladder/apply` | Ajukan kenaikan jenjang | `PerformancePipAndCareer:ApplyClinicalCareer` |
| POST | `/clinical-ladder/{id}/verdict` | Putusan komite | `PerformancePipAndCareer:ManageClinicalCareer` |

#### Corporate - HRD Training Enrollment & Budget Governance

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST, PUT, DELETE | `api/v1/corporate/hrd/learning/plans/annual`, `/{id}` | Buat, ubah, hapus rencana draf | `AnnualTrainingPlan:Create`, `:Update`, `:Delete` |
| POST | `…/plans/annual/{id}/submit`, `/approve`, `/reject` | Ajukan, sahkan, kembalikan | `AnnualTrainingPlan:Submit`, `:Approve`, `:Reject` |
| POST | `api/v1/corporate/hrd/learning/enrollments/ess-submit` | Pegawai mendaftar | `TrainingEnrollment:Submit` |
| POST | `…/enrollments/{id}/approval-workflow` | Putusan atasan dan Diklat | `TrainingEnrollment:Approve` |
| POST | `api/v1/corporate/hrd/training/bonding-contracts`, `/{contractId}/process-breach-penalty` | Kontrak ikatan dinas dan penalti | `TrainingBonding:Manage` |

#### Corporate - HRD Clinical Competency & OSCE Assessment

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `api/v1/corporate/hrd/learning/sessions`, `/{id}/open-registration`, `/{id}/close-registration`, `/{id}/complete` | Buat dan kelola sesi | `TrainingSession:Create`, `:Manage` |
| POST | `api/v1/corporate/hrd/training/sessions/{sessionId}/attendances/check-in`, `/check-out` | Presensi | `TrainingAttendance:Record` |
| POST | `…/sessions/{sessionId}/assessments/theory-post-test` | Nilai ujian teori | `TheoryPostTestAssessment:Grade` |
| POST | `…/sessions/{sessionId}/assessments/clinical-osce` | Nilai OSCE | `ClinicalOsceAssessment:Grade` |
| POST | `api/v1/corporate/hrd/training/certificates/issue` | Terbitkan sertifikat | `TrainingCertificate:Issue` |

#### Endpoint lain

| Tag | Method | Path | Hak akses |
| --- | --- | --- | --- |
| Corporate - HRD Plataran Sehat SKP & OPPE Feed | POST | `api/v1/corporate/hrd/training/plataran-sehat-skp`, `/verify/{skpRecordId}`, `/sync-oppe/{workforceProfileId}` | `PlataranSehatSkp:Create`, `:Verify`, `:Sync` |
| Corporate - HRD Mandatory Hospital Training & Certification | POST | `api/v1/corporate/hrd/learning/mandatory-rules` | `MandatoryHospitalTraining:Manage` |
| Corporate - HRD Mandatory Hospital Training & Certification | POST | `…/certificates/expiring-radar/broadcast-alerts`, `…/certificates/overdue/{staffId}/shift-buddy-safeguard` (dicegat) | `MandatoryHospitalTraining:Manage` |

---

## 7. Urutan pengerjaan

| Fase | Isi | Selesai bila |
| ---: | --- | --- |
| 0 | Cek server, cadangkan izin, catat jumlah baris awal | Data pembanding tersimpan |
| 1 | Perbaikan nilai, pelaku, dan nomor: M1 s.d. M5 | Unit test lulus |
| 2 | Perbaikan PIP, sanggahan, jenjang, catatan, siklus: M6 s.d. M10 | Sama |
| 3 | Perbaikan diklat: M11 s.d. M17 | Sama |
| 4 | Pasang izin (5.2) dan reset sandi Cahyo, lalu uji A | KJ-01 s.d. KJ-11 lulus |
| 5 | Uji B | DK-01 s.d. DK-11 lulus |
| 6 | Sapuan, pemeriksaan kode, data sisa, dan hasil pada bagian 10 | S-01 lulus, laporan selesai |

Uji memakai backend kedua di `:7185` tanpa proses latar belakang, sehingga `:7184` tidak dihentikan. Penyalaan ulang
`:7184` ditanyakan di akhir.

---

## 8. Testing

| Pemeriksaan | Lulus bila |
| --- | --- |
| ESLint berkas yang berubah | 0 galat; peringatan tidak bertambah dibanding HEAD |
| Pemeriksa CSS proyek | 0 temuan pada baris baru |
| Unit test frontend | Tidak ada kegagalan baru dibanding 169 kegagalan lama |
| Unit test backend HR | Tidak ada kegagalan baru dibanding 11 kegagalan lama |
| `npm run build` | Selesai tanpa galat |
| Uji browser | 23 langkah beserta uji tolaknya; tangkapan layar diperiksa |
| Ponsel 390 px | Evaluasi mandiri, pendaftaran diklat, sertifikat, dan sanggahan tidak melebar |

**Data yang tertinggal di DB dev:** dua siklus 2027 berjalan dan satu dibatalkan, dua indikator, sasaran Wulan, tiga lembar
penilaian, satu sesi kalibrasi, dua sanggahan, dua PIP, dua pengajuan jenjang, satu aturan wajib, satu rencana, dua sesi,
tiga pendaftaran, presensi, ujian, satu sertifikat, dua SKP, dan dua ikatan dinas. Daftar ID disimpan bersama skrip uji,
supaya bisa dibersihkan menjelang go-live.

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| OPPE, FPPE, dan kredensial ulang | Kelompok menu lain |
| Alokasi anggaran diklat | Endpoint ada, tetapi belum ada layarnya |
| Pendamping Shift pada dokter sungguhan | Mencabut kewenangan klinis dokter itu |
| Pengiriman pengingat sertifikat | Notifikasinya sampai ke akun pegawai lain |
| Menambah kolom catatan yang hilang (T10) | Perlu migration, izinnya terpisah |
| Sambungan langsung ke Plataran Sehat Kemenkes | Integrasi luar; saat ini verifikasi dicatat petugas |
| Mengirim kenaikan jenjang ke rincian kewenangan klinis | Milik kelompok kredensial; saat ini SK hanya tercatat di menu jenjang |
| Pembuatan sasaran 2027 untuk seluruh pegawai | Pekerjaan operasional Bagian SDM |

---

## 10. Hasil implementasi

### 10.1 Hasil per langkah

Semua langkah dijalankan di browser dengan akun jabatan sebenarnya. Uji tolak di bagian 5.3 ikut lulus.

| No | Hasil | Catatan |
| --- | :---: | --- |
| KJ-01 | Lulus | `PK-2027` di tahap Penetapan Sasaran. `PK-2027-S1` dibatalkan, `PK-2027-S1B` dibuat; kode yang dibatalkan tidak bisa dipakai lagi |
| KJ-02 | Lulus | 14 indikator; KPI respons IGD kini hanya untuk Medis |
| KJ-03 | Lulus | Sasaran Wulan 40/30/30 terkunci, penyetujunya Hartini |
| KJ-04 | Lulus | Novi 8 butir, Wulan 10, Rahmat 7. Novi membaca alasan pengembaliannya |
| KJ-05 | Lulus | **80,0 / 51,6 / 60,0** |
| KJ-06 | Lulus | Disetujui Cahyo; Yudha tidak melihat tombolnya |
| KJ-07 | Lulus | Novi menjadi 86, tiga lembar dirilis, `PIP-2026-0001` dan `0002` terbentuk |
| KJ-08 | Lulus | Novi 88, Wulan tetap 51,6, Rahmat menerima. `SGH-2026-0001` dan `0002` |
| KJ-09 | Lulus | Wulan diperpanjang sekali lalu Lulus; Rahmat Berjalan |
| KJ-10 | Lulus | `JKK-2026-0001` Perlu Revisi, `JKK-2026-0002` Disetujui dengan nomor SK |
| KJ-11 | Lulus | Baik 1, Kurang 2 |
| DK-01 | Lulus | Enam aturan; aturan BHD tidak berubah |
| DK-02 | Lulus | `TNA-2027-0001` disahkan Rp13 juta sesudah dikembalikan sekali; `TNA-2026-0001` disahkan |
| DK-03 | Lulus | `SES-2026-B2` dan `B3`; ruang bentrok ditolak |
| DK-04 | Lulus | Novi ditolak, mendaftar lagi, lalu disetujui. Gelombang 3 penuh 1/1, Wulan ditolak. Kuota sebelumnya tidak pernah diperiksa (M18) |
| DK-05 | Lulus | 240 menit dari jadwal, kehadiran 100%. Endang ditolak |
| DK-06 | Lulus | Percobaan 1 nilai 60, percobaan 2 nilai 85 |
| DK-07 | Lulus | 55 gagal, 88 lulus, penilai dr. Bambang Sudiro, Sp.PD. Sebelumnya dokternya tidak bisa dipilih (M21) |
| DK-08 | Lulus | `CERT-SES-2026-000001`; PDF terbuka; Novi melihatnya di panel Sertifikat Saya yang baru (M19) |
| DK-09 | Lulus | 4 SKP terverifikasi dan terkirim ke OPPE, 2,5 SKP menunggu |
| DK-10 | Lulus | Penalti Rahmat Rp6.016.438,36, sama dengan hitungan manual |
| DK-11 | Lulus | Angka dasbor cocok dengan DB; pengingat dicegat |
| S-01 | Lulus | Tidak ada 5xx. Menu yang tampil: Hartini 16, Yudha 14, Endang 3, Cahyo dan dr. Hendra 2, Novi 1 |

### 10.2 Penyimpangan dari rencana

| Rencana | Kenyataan | Alasan |
| --- | --- | --- |
| 17 perbaikan | 27 perbaikan | M18–M22 baru terlihat saat data sungguhan ditulis. M23–M27 adalah sisa catatan yang dikerjakan di putaran 2 |
| Satu endpoint baru | Enam endpoint baru | Calon PIP, sertifikat dan SKP milik sendiri, serta dokter penilai. Pilihan lainnya adalah membuka izin yang lebih luas |
| OSCE diuji dengan Novi | Diuji dengan Rahmat di Gelombang 3 | Sertifikat Novi sudah terbit lebih dulu, dan sesudah itu nilainya tidak boleh ditambah (M22) |
| Uji DK-05 sesudah kelas berjalan | Presensi dicatat sebelum kelas pukul 19.00 | Waktu itu server belum melarangnya. Sejak M23, presensi baru dibuka satu jam sebelum kelas |

### 10.3 Pemeriksaan kode

| Pemeriksaan | Hasil |
| --- | --- |
| ESLint | 0 galat, 2 peringatan lama |
| Pemeriksa CSS | 34 berkas, 0 temuan |
| Unit test frontend | 6.527 uji, 169 gagal. Daftarnya sama persis dengan sebelum pekerjaan ini; 7 uji baru lulus |
| Unit test backend SDM | 795 dari 806 lulus, termasuk 35 uji baru. 11 yang gagal sama persis dengan sebelum pekerjaan ini |
| `npm run build` | Berhasil |
| Ponsel 390 px | 11 layar dan dialog tanpa scroll horizontal |

### 10.4 Data yang tertinggal di DB dev

| Data | Keadaan |
| --- | --- |
| `PK-2027`, `PK-2027-S1B`, `PK-2027-S1` (dibatalkan) | `PK-2027` bisa dipakai seterusnya; siklus semester hanya data uji |
| KPI `KPI-PHR-02`, `KPI-PHR-03`, `KPI-ADM-01` s.d. `03`, dan `KPI-PNJ-01`; `KPI-EMG-01` menjadi Medis; KPI farmasi menjadi Farmasi | Bisa dipakai seterusnya sesudah target disesuaikan rumah sakit |
| Penilaian 2026 Novi, Wulan, Rahmat, dan Andi beserta kalibrasi, sanggahan, PIP, dan jenjang klinisnya | Data uji atas nama pegawai contoh |
| `TNA-2027-0001`, `TNA-2026-0001`, `SES-2026-B2`, `SES-2026-B3`, presensi, nilai, dan `CERT-SES-2026-000001` | Data uji |
| Dua SKP Novi, `BOND-HRD-2026-00001` (aktif), `BOND-HRD-2026-00002` (wanprestasi) | Data uji |
| Aturan `MTR-RS-TRIASE` | Data uji; hapus bila rumah sakit tidak memakainya |
| Tujuh izin tambahan dan izin Staf Administrasi Kepegawaian | Dipakai seterusnya. Cadangan di `test-with-agy/scripts/pkn-1216-izin-tambahan.json` dan `pkn-1216-policy-before.json` |
| Sandi akun Cahyo Pamungkas | Sudah diganti; tersimpan di `test-with-agy/scripts/pkn-1216-akun.json` (tidak ikut Git) |

Daftar ID lengkap ada di `test-with-agy/scripts/pkn-1216-data.json`.

### 10.5 Yang perlu dilakukan sebelum dipakai

1. **Pakai backend versi baru.** Di dev sudah menyala sejak 16 Desember 2026 pukul 20.50. Layar baru memakai field dan
   endpoint yang belum ada di versi lama.
2. **Pasang izin bagian 5.2 di server go-live.**
3. **Atur KPI di server go-live.** Data awalnya masih menaruh KPI respons IGD di Semua Profesi dan KPI resep obat di
   Penunjang. Ubah menjadi Medis dan Farmasi, lalu isi KPI Administrasi dan Penunjang.
4. **Sesuaikan nama dan target KPI** dengan kebijakan rumah sakit. Sasaran per pegawai memerlukan paling sedikit tiga KPI,
   sedangkan Keperawatan baru punya satu.
5. **Hapus data uji** pada bagian 10.4.
