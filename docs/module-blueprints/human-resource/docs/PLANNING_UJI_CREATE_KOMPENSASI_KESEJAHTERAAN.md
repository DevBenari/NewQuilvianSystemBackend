# Planning — Uji Create Kompensasi & Kesejahteraan (data nyata, termasuk perbaikan yang menghalangi)

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Kompensasi & Kesejahteraan (8 menu yang tampil) |
| Repository terdampak | `NewQuilvianSystemBackend` dan `QuilvianSystemFrontendDev`. Tanpa migration |
| Lingkungan | Frontend `http://localhost:3000` (`HamzahV2`, HEAD `8bc85d6d6`), backend `https://localhost:7184` (`MHamzah`, HEAD `d719b8b6`), DB dev `QuilvianNewDevHamzah` |
| Status | Disetujui dan selesai diuji 16 Desember 2026: K-01 s.d. K-16 lulus di backend uji `:7185`. Hasil di bagian 10; perbaikan di [PLAN-REPAIR-049](plan-repair/plan-repair-049-uji-create-kompensasi-kesejahteraan.md) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (masalah dicatat di Plan & Repair nomor 049 → perbaikan → uji ulang) |

---

## 1. Latar belakang

Dua kelompok sebelumnya sudah lulus uji create:
[Penjadwalan & Kehadiran](PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md) dan
[Pengelolaan Tenaga Kerja](PLANNING_UJI_CREATE_PENGELOLAAN_TENAGA_KERJA.md). Kelompok ketiga adalah Kompensasi &
Kesejahteraan: data gaji dan rekening, paket manfaat, kepesertaan, tanggungan keluarga, dan hak berobat di RS.

Menu ini pernah diuji 2 Desember 2026 ([PLAN-REPAIR-016](plan-repair/plan-repair-016-kompensasi-kesejahteraan-siap-go-live.md)).
Saat itu datanya dibuat lewat API memakai akun yang memegang semua izin. Kali ini yang dipakai akun jabatan sebenarnya,
dan hasilnya berbeda: **petugas SDM ternyata tidak bisa mendaftarkan satu pegawai pun**.

### 1.1 Kondisi data DB dev (dibaca 15 Desember 2026, baca-saja)

| Data | Jumlah | Arti |
| --- | ---: | --- |
| Pegawai dan dokter di Data Penggajian | 79 | 13 punya gaji disetujui, 10 punya rekening terverifikasi, **10 lengkap** |
| Paket manfaat | 4 | Keempatnya bermaksimal tanggungan **0**, termasuk tiga paket berjenis Keluarga |
| Kepesertaan | 6 | 5 aktif (data contoh 2 Desember), 1 menunggu persetujuan (Novi, dari Layanan Saya) |
| Tanggungan keluarga | 1 | Anak Novi. Sudah diverifikasi, tetapi tidak terhubung ke data keluarganya |
| Aturan golongan paket | 5 | Plafon khusus Rp10 juta s.d. Rp50 juta, **belum pernah dipakai** |
| Piutang benefit dan perjanjian angsuran | 0 | Baru terbentuk bila pegawai berobat dan tagihannya melewati Billing dan Finance |

### 1.2 Temuan analisis

Path berikut relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/BenefitManagement/Services/`, kecuali
yang diawali `FE:` atau `Izin:`.

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Hak mencari pegawai (`EmployeeBenefitLookup:Read`) tidak dipegang jabatan mana pun | Dicoba langsung sebagai Yudha dan Hartini: 403 | Tombol **Tambah Kepesertaan** terbuka, tetapi pegawainya tidak bisa dipilih. Daftar keluarga juga ditolak, dan layar malah menulis "belum memiliki anggota keluarga" |
| T2 | Batas tanggungan paket tidak bisa diisi dari layar, sehingga selalu 0 | `BenefitPlanService.cs` (pembuatan paket), `EmployeeBenefitDependentService.cs:80` | Paket Keluarga tetap menolak: "Jumlah tanggungan melebihi batas 0" |
| T3 | Tanggungan yang didaftarkan pegawai dari Layanan Saya tidak terhubung ke data keluarga. Registrasi dan kasir mencarinya lewat data keluarga | `BenefitEnrollmentService.cs` (pendaftaran), `EmployeeBenefitEligibilityService.cs:130,545` | Anak Novi sudah diverifikasi SDM, tetapi di pendaftaran pasien **tetap dianggap belum terdaftar** |
| T4 | Tanggungan punya dua kolom status, dan jalur lewat menu Kepesertaan hanya mengisi satu | `EmployeeBenefitDependentService.cs` (verifikasi), `BenefitInHouseService.cs:124` | Tanggungan yang sudah diverifikasi terbaca "menunggu verifikasi HR" di cek hak berobat. Hubungannya tampil sebagai kode `CHILD`, dan peringatan usia anak tidak muncul |
| T5 | Plafon khusus golongan tidak dipakai saat kepesertaan aktif | `EmployeeBenefitEnrollmentService.cs:720` | Kepala unit yang aturannya Rp20 juta hanya mendapat Rp15 juta |
| T6 | Masa kerja minimal tidak diperiksa | `EmployeeBenefitEnrollmentService.cs:955` | Pegawai yang baru masuk minggu lalu bisa langsung punya plafon, bertentangan dengan `HRD-DEC-138` |
| T7 | Verifikasi tanggungan bisa diulang dan mengisi ulang plafonnya | `BenefitEnrollmentService.cs:629-637` | Plafon yang sudah terpakai kembali penuh |
| T8 | Paket yang dibuat dari Data Master (menu Paket Benefit) selalu berlapisan BPJS | Nilai bawaan `MstBenefitPlan.BenefitCategory` | Paket hilang dari Katalog karena BPJS nonaktif, tetapi tetap bisa dipilih di Kepesertaan. Contohnya "Bonus Kartap" |
| T9 | Tombol di rincian Kepesertaan hanya mengikuti status, tidak mengikuti izin | `FE: employee-benefit-enrollment-detail-view.jsx:156-171` | Yudha melihat Batalkan dan Sinkronkan Kartu, lalu ditolak setelah menekannya |
| T10 | Kode paket ganda dengan huruf kecil lolos pemeriksaan | `BenefitPlanService.cs:95` | Basis data menolaknya, dan pesannya tidak menjelaskan sebabnya |
| T11 | Yudha memegang izin membuat **dan** menyetujui kepesertaan, tanggungan, dan angsuran | `Izin: SysAccessPolicy` | Satu orang bisa memberi plafon tanpa diperiksa orang lain |
| T12 | Empat jabatan klinis (Dokter IGD, Dokter Spesialis, Dokter Umum, Tenaga Teknis Kefarmasian) memegang 112 izin mengubah gaji, rekening, struktur gaji, dan master benefit | `Izin: SysAccessPolicy` | Dokter bisa mengubah gaji atau nomor rekening pegawai lain |

### 1.3 Yang sudah benar

Semua layar terbuka tanpa galat untuk Yudha dan Hartini. Rekening tidak bisa diverifikasi pembuatnya sendiri. Gaji dasar
ditentukan server dari Struktur Gaji, bukan diketik. Satu pegawai tidak bisa punya dua benefit berobat aktif pada periode
yang sama.

Menu **Meja Kerja Klaim COB** sengaja disembunyikan karena fitur BPJS nonaktif, jadi tidak diuji.

---

## 2. Tujuan dan contoh di rumah sakit

Memastikan Bagian SDM bisa memberi fasilitas berobat kepada pegawai dan keluarganya dari awal sampai dikenali petugas
pendaftaran.

**Contoh.** apt. Wulan, Kepala Instalasi Farmasi, didaftarkan ke Fasilitas Berobat Staf.

| | Hari ini | Sesudah diperbaiki |
| --- | --- | --- |
| Yudha mendaftarkan Wulan | Nama Wulan tidak bisa dicari | Nama ditemukan, lalu diajukan |
| Hartini menyetujui | Plafon Rp15 juta | Plafon **Rp20 juta**, sesuai golongan Supervisory |
| Suaminya didaftarkan | Ditolak, "batas 0" | Diterima, lalu diverifikasi |
| Suaminya berobat | Dianggap belum terdaftar | Dikenali di pendaftaran pasien |

---

## 3. Gambaran

### 3.1 Form paket: batas tanggungan (field baru)

```text
┌─ Ubah Paket Manfaat ───────────────────────────────────────────────┐
│ PKT-RS-STAF — Fasilitas Berobat Staf RS                            │
│ Plafon Tahunan (Rp)  [ 15.000.000 ]   Diskon Tarif Staf (%) [ 30 ] │
│ Masa Kerja Minimal   [ 3 ] bulan      Maksimal Tanggungan   [ 4 ]  │
│ ⓘ Isi 0 bila paket hanya untuk pegawai sendiri.                    │
│                                          [ Batal ]  [ Simpan ]     │
└────────────────────────────────────────────────────────────────────┘
```

### 3.2 Setujui kepesertaan: plafon yang berlaku terlihat dulu

```text
┌─ Setujui Kepesertaan ──────────────────────────────────────────────┐
│ apt. Wulan Sari Dewi — Fasilitas Berobat Staf RS                   │
│ Golongan            Supervisory (dari penetapan gaji)              │
│ Plafon yang berlaku Rp 20.000.000   (paket: Rp 15.000.000)         │
│ Kelas kamar         Kelas 1                                        │
│ ⓘ Benefit langsung aktif karena tanggal mulainya sudah tiba.       │
│                                          [ Batal ]  [ Setujui ]    │
└────────────────────────────────────────────────────────────────────┘
```

Pegawai yang golongannya belum dicatat tetap bisa didaftarkan dan memakai plafon paket.

### 3.3 Alur data uji

```text
Gaji + golongan Wulan ─▶ Hartini setujui ─▶ Yudha daftarkan ─▶ Hartini setujui ─▶ aktif Rp20 juta ─▶ Hak Berobat

Keluarga Endang ─▶ Yudha daftarkan ─▶ ajukan ─▶ Hartini verifikasi ─▶ dikenali di pendaftaran pasien

Novi (Layanan Saya) ─▶ ajukan pasangan ─▶ Hartini tolak ─▶ Novi ajukan lagi ─▶ Hartini setujui ─▶ dikenali juga
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Urutan kerja | **Perbaiki dulu 10 masalah pada bagian 5.1**, dicatat di PLAN-REPAIR-049, baru uji 16 langkah | Uji dulu; kepesertaan berhenti di langkah mencari pegawai |
| 2 | Penulisan data | **Data sungguhan ke DB dev lewat layar**, sama seperti dua kelompok sebelumnya | Mencegat kiriman; tidak membuktikan data tersimpan |
| 3 | Plafon khusus golongan (T5) | **Dipakai**, dengan golongan dari kolom Grade Karyawan pada penetapan gaji yang sudah disetujui. Tanpa golongan, plafon paket yang berlaku | Aturan golongan disembunyikan sampai golongan semua pegawai dicatat |
| 4 | Kepesertaan yang sudah aktif | **Plafonnya tidak diubah.** Aturan golongan hanya berlaku untuk persetujuan baru | Dihitung ulang; mengubah hak yang sudah berjalan |
| 5 | Masa kerja minimal (T6) | **Ditolak bila belum cukup**, dengan pesan yang menyebut masa kerjanya (`HRD-DEC-138`) | Hanya peringatan |
| 6 | Pembuat dan penyetuju (T11) | **Yudha mengajukan, Hartini menyetujui**, diatur lewat izin jabatan. Aturan kode tidak diubah, karena `FIN-DEC-233` membolehkan pengaju menyetujui sendiri | Dibiarkan; satu orang cukup, misalnya saat Hartini cuti |
| 7 | Izin gaji di jabatan klinis (T12) | **Dicabut dari empat jabatan itu**, 112 izin, lewat SQL dengan cadangan yang bisa dipulihkan. Akses Role tidak dipakai karena ikut menghapus izin tersembunyi jabatan klinis. Peran SuperAdmin tidak disentuh | Dibiarkan sampai go-live |
| 8 | Paket dari Data Master (T8) | **Lapisan ditentukan otomatis dari jenis benefitnya**: medis nonklaim menjadi Berobat di RS, selain itu Asuransi Swasta | Menu Paket Benefit di Data Master disembunyikan; itu wilayah kelompok Data Master |
| 9 | Piutang dan angsuran | **Diuji dengan data tiruan di layar**, dan kirimannya dicegat. Data aslinya baru ada bila pegawai berobat dan tagihannya selesai di Billing dan Finance | Membuat data lewat registrasi, kasir, dan Finance; itu pekerjaan modul lain |
| 10 | Data contoh 2 Desember | **Tidak dihapus sekarang.** Skrip pembersihnya sudah ada dan dijalankan menjelang go-live | Dihapus dulu; layar menjadi kosong saat diperagakan |
| 11 | Bila ada masalah baru | Tidak bisa simpan atau 5xx langsung diperbaiki; masalah kecil dicatat. Menyalakan ulang `:7184` ditanyakan dulu | Berhenti di setiap kegagalan |

Pencabutan izin pada keputusan 7 memakai SQL tulis ke DB dev. Menyetujui rencana ini berarti menyetujui SQL itu.

---

## 5. Isi

### 5.1 Perbaikan sebelum uji (PLAN-REPAIR-049)

| No | Masalah | Prioritas | Perbaikan | Sisi |
| --- | --- | :---: | --- | :---: |
| M1 | Pegawai dan keluarga tidak bisa dicari (T1) | P0 | Izin dipasang ke dua jabatan SDM. Bila daftar keluarga gagal dimuat, layar menulis sebabnya | Izin, FE |
| M2 | Batas tanggungan selalu 0 (T2) | P0 | Field Maksimal Tanggungan di form paket, 0–10. Pemeriksaan memakai batas paket terkini, sehingga 5 kepesertaan lama ikut benar | BE, FE |
| M3 | Tanggungan dari Layanan Saya tidak dikenali pendaftaran (T3) | P0 | Saat diverifikasi, dihubungkan ke data keluarga dengan NIK yang sama, atau data keluarganya dibuat. Tautan juga dibuat saat kepesertaannya disetujui, sehingga anak Novi ikut dikenali (K-08) | BE |
| M4 | Dua status dan dua kode hubungan (T4) | P1 | Kedua status selalu disamakan. Layar membaca kedua bentuk kode hubungan | BE, FE |
| M5 | Plafon khusus golongan tidak dipakai (T5) | P1 | Dipakai saat aktivasi dan ditampilkan di dialog Setujui. Kelas kamar di Hak Berobat ikut golongan | BE, FE |
| M6 | Masa kerja minimal tidak diperiksa (T6) | P1 | Ditolak saat pendaftaran | BE |
| M7 | Verifikasi tanggungan bisa diulang (T7) | P1 | Hanya dari status menunggu. Tanggungan baru tidak menempel pada kepesertaan yang sudah dibatalkan | BE |
| M8 | Paket dari Data Master hilang dari Katalog (T8) | P2 | Lapisan mengikuti jenis benefit | BE |
| M9 | Tombol tanpa hak tetap tampil (T9) | P2 | Disembunyikan sesuai izin | FE |
| M10 | Kode paket ganda beda huruf (T10) | P3 | Pemeriksaan mengabaikan huruf besar dan kecil | BE |

### 5.2 Izin yang diubah

| Jabatan | Ditambah | Dicabut |
| --- | --- | --- |
| Kepala Bagian SDM | `EmployeeBenefitLookup:Read`; `EmployeeBenefitDependent:Request`; `HrdInstallmentPlanApproval:SyncPayroll` | – |
| Staf Administrasi Kepegawaian | `EmployeeBenefitLookup:Read` | `EmployeeBenefitEnrollment:Approve, Activate`; `EmployeeBenefitDependent:Verify`; `BenefitEnrollment:VerifyDependent`; `HrdInstallmentPlanApproval:Approve, SelfApprove, VerifyDeductionProof` |
| Dokter IGD, Dokter Spesialis, Dokter Umum, Tenaga Teknis Kefarmasian | – | `Create, Read, Update, Delete` pada `WfpSalaryAssignment`, `WorkforceBankAccount`, `SalaryStructure`, `SalaryGrade`, `BenefitType`, `BenefitPlan`, `BenefitEligibilityRule` (7 × 4 × 4 jabatan = 112) |

Sesudah ini Yudha tidak lagi melihat menu Verifikasi Tanggungan Keluarga, karena menu itu hanya berisi keputusan.

Akun dokter yang berperan SuperAdmin tetap bisa membuka semua menu. Itu keputusan sebelumnya dan tidak diubah di sini.

### 5.3 Langkah uji

Sebuah langkah **berhasil** bila pesan sukses tampil, tidak ada 5xx atau galat halaman, data tetap ada sesudah halaman
dimuat ulang, dan angkanya cocok di DB. Y = Yudha (Staf Administrasi Kepegawaian), H = Hartini (Kepala Bagian SDM),
N = Novi (perawat).

**A. Katalog Paket Manfaat**

| No | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| K-01 | Tambah paket "Fasilitas Berobat Staf Kontrak": plafon Rp10 juta, diskon 20%, masa kerja 3 bulan, maksimal 2 tanggungan | Kode yang sama dengan huruf kecil; diskon 101%; plafon di atas Rp1 miliar | H | Paket tampil. Yudha tidak melihat tombol Tambah |
| K-02 | Ubah dua paket Berobat di RS: maksimal tanggungan 0 → 4 | 11 tanggungan | H | Nilai bertahan. Kepesertaan Endang menampilkan 4 |
| K-03 | Aturan golongan paket baru: tambah Profesional/Kontrak Rp8 juta → ubah Rp9 juta → nonaktifkan | Golongan yang sama dua kali | H | Tiga aksi tersimpan |

**B. Data Penggajian Pegawai**

| No | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| K-04 | Dari rincian Novi dan Wulan, buka Master HRD lalu buat penetapan gaji: Novi Rp8.500.000 (Perawat Pelaksana, golongan Profesional), Wulan Rp17.500.000 (Kepala Unit, golongan Supervisory) → disetujui | Penetapan kedua pada tanggal yang sama | Y, H | Gaji disetujui bertambah dari 13 menjadi **15** |
| K-05 | Rekening payroll Novi dan Wulan → diverifikasi | Y memverifikasi rekening buatannya sendiri | Y, H | Data lengkap bertambah dari 10 menjadi **12** |

**C. Kepesertaan Benefit Pegawai**

| No | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| K-06 | Daftarkan Wulan ke Fasilitas Berobat Staf mulai hari uji → H menyetujui | Endang (sudah punya); Hadi (baru masuk 11 Desember); tanggal akhir sebelum tanggal mulai; Y menyetujui | Y, H | Aktif dengan plafon **Rp20.000.000**, kelas kamar Kelas 1 |
| K-07 | Daftarkan Yudha mulai 1 Januari 2027 → H menyetujui → H membatalkan | Aktifkan sebelum tanggalnya; batal tanpa alasan | Y, H | Disetujui dan menunggu tanggal, lalu Dibatalkan. Tidak ada yang aktif sendiri pada 1 Januari |
| K-08 | H menyetujui kepesertaan Novi yang lahir dari Layanan Saya | – | H | Aktif Rp15.000.000 (pegawai kontrak, jadi memakai plafon paket). Anaknya dikenali di pendaftaran pasien |

**D. Tanggungan keluarga**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| K-09 | Kepesertaan › Tanggungan | Catat suami Endang di Master Karyawan → daftarkan → ajukan → H verifikasi plafon Rp5 juta | Orang yang sama dua kali; plafon 0; Y memverifikasi | Y, H | Terverifikasi, dan terbaca "terverifikasi" di cek hak berobat |
| K-10 | Verifikasi Tanggungan Keluarga | N mengajukan pasangan dari Layanan Saya → H menolak → N mengajukan lagi → H menyetujui Rp5 juta | Alasan tolak 10 karakter; pasangan kedua; verifikasi ulang | N, H | Novi melihat alasan penolakannya. Data keluarga terbentuk otomatis |
| K-11 | Kepesertaan › Tanggungan | H mengakhiri tanggungan suami Endang | Tanpa alasan | H | Berakhir, jumlah tanggungan aktif berkurang |

**E. Hak berobat dan dasbor**

| No | Menu | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| K-12 | Buku Besar & Hak Berobat RS | Periksa Wulan, Novi, dan Amanda (belum terdaftar) | H | Wulan Rp20 juta Kelas 1 diskon 30%; Novi Rp15 juta; Amanda "belum terdaftar" |
| K-13 | Dasbor Analitik Manfaat | Cocokkan angkanya dengan DB | H | Total 8, aktif 7, dibatalkan 1 |

**F. Piutang dan angsuran (data tiruan, tidak menulis DB)**

| No | Menu | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | :---: | --- |
| K-14 | Piutang Benefit Pegawai | Layar kosong, lalu daftar dan rincian berisi data tiruan | H | Tampil tanpa galat; nilai rupiah benar |
| K-15 | Persetujuan Perjanjian Angsuran | Setujui dan Tolak dengan kiriman dicegat | H | Isi kiriman sesuai kontrak server; tolak tanpa alasan tertahan; Yudha tidak melihat tombolnya |

**G. Sapuan**

| No | Aksi | Pelaku | Berhasil bila |
| --- | --- | --- | --- |
| K-16 | Buka 8 menu dan periksa tombol per jabatan | Y, H, N, satu akun jabatan klinis tanpa peran SuperAdmin | Tidak ada 5xx. N dan jabatan klinis tidak melihat menu ini, dan jabatan klinis tidak lagi bisa membuka gaji dan rekening. Bila semua akunnya SuperAdmin, izinnya dicek lewat DB |

---

## 6. File dan endpoint

### 6.1 File yang dibuat

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/BenefitManagement/Services/BenefitPlanCoverageResolver.cs` | Plafon dan kelas kamar yang berlaku menurut golongan dan jenis kepegawaian (M5) |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/BenefitMembershipRulesTests.cs` | Uji M2 s.d. M8 dan M10 |
| `QuilvianSystemFrontendDev/tests/unit/hr-benefit-membership.test.mjs` | Uji isi kiriman paket, kode hubungan, dan penjagaan tombol |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/kpk-1216-*` | Skrip uji, cadangan izin, dan ID data yang terbentuk (di-gitignore) |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-049-uji-create-kompensasi-kesejahteraan.md` | Register M1–M10 dan temuan baru dari uji |

### 6.2 File yang diubah

Path backend relatif terhadap `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/`, path frontend relatif terhadap
`QuilvianSystemFrontendDev/src/`.

| File | Perbaikan |
| --- | :---: |
| `BenefitManagement/Services/BenefitPlanService.cs`, `DTOs/BenefitPlanDtos.cs` | M2, M10 |
| `BenefitManagement/Services/EmployeeBenefitEnrollmentService.cs`, `DTOs/EmployeeBenefitEnrollmentDtos.cs` | M2, M5, M6 |
| `BenefitManagement/Services/EmployeeBenefitDependentService.cs` | M2, M4 |
| `BenefitManagement/Services/BenefitEnrollmentService.cs` | M3, M4, M7 |
| `BenefitManagement/Services/BenefitInHouseService.cs` | M4, M5 |
| `MasterData/PayrollAndBenefit/Controllers/BenefitPlanController.cs` | M8 |
| `components/features/hr/benefits/BenefitPlanFormModal.jsx` | M2 |
| `components/view/hr/benefit/employee-benefit-enrollment-detail-view.jsx`, `lib/hooks/hr/benefit/use-employee-benefit-enrollment-detail.js` | M1, M5, M9 |
| `lib/constants/hr/benefits/benefits-constants.js`, `components/view/hr/benefits/benefit-dependents-view.jsx`, `components/features/hr/benefits/DependentVerificationModal.jsx` | M4 |

Seluruh kolom yang dipakai sudah ada di basis data, jadi tidak perlu migration. Menu tidak berubah. Berkas
`MasterData/Workflow/*` dan `WorkflowManagement/*` sedang dikerjakan sesi lain dan **tidak disentuh**.

### 6.3 Endpoint yang dipakai

#### HR Benefits - Plans & Eligibility

Base URL: `api/hr-benefits`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST, PUT | `/plans`, `/plans/{id}` | Simpan paket. Tambahan field `maximumDependents` (M2) | `BenefitPlanEligibility:Manage` |
| POST | `/plans/{planId}/grade-eligibilities` | Tambah aturan golongan | `BenefitPlanEligibility:Manage` |
| PUT, DELETE | `/grade-eligibilities/{id}` | Ubah dan nonaktifkan aturan | `BenefitPlanEligibility:Manage` |

#### Corporate / Human Resource / Benefit Management / Employee Benefit Enrollment

Base URL: `api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/submit` | Daftarkan dan ajukan | `EmployeeBenefitEnrollment:Create` |
| GET | `/{id}` | Rincian. Tambahan golongan dan plafon yang berlaku (M5) | `EmployeeBenefitEnrollment:Read` |
| POST | `/{id}/approve`, `/{id}/activate`, `/{id}/cancel` | Setujui, aktifkan, batalkan | `EmployeeBenefitEnrollment:Approve`, `:Activate`, `:Cancel` |

#### Corporate / Human Resource / Benefit Management / Employee Benefit Dependent

Base URL: `…/employee-benefit-enrollments/{enrollmentId}/dependents`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/`, `/{id}/request-verification` | Daftarkan dan ajukan tanggungan | `EmployeeBenefitDependent:Create`, `:Request` |
| POST | `/{id}/verify`, `/{id}/reject`, `/{id}/end` | Verifikasi, tolak, akhiri | `EmployeeBenefitDependent:Verify`, `:Reject`, `:End` |

#### HR Benefits - Enrollments & Dependents

Base URL: `api/hr-benefits/dependents`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET, POST | `/my-family` | Pegawai melihat dan mengajukan tanggungan | `BenefitEnrollment:ViewOwn`, `:ManageFamily` |
| GET | `/pending-verification` | Antrean verifikasi | `BenefitEnrollment:VerifyDependent` |
| POST | `/{id}/verify` | Setujui atau tolak | `BenefitEnrollment:VerifyDependent` |

#### Endpoint lain

| Tag | Method | Path | Hak akses |
| --- | --- | --- | --- |
| Health Services / Registration Management / Employee Benefit Lookup | GET | `api/v1/health-services/registration-management/employee-benefit-lookups/workforce-profiles` dan `/{id}/family-members` | `EmployeeBenefitLookup:Read` |
| Corporate / Payroll Management / Salary Assignment | POST, PATCH | `api/v1/corporate/human-resource/workforce-profiles/{id}/salary-assignments`, `/{id}/approval` | `WfpSalaryAssignment:Create`, `:Update` |
| Corporate / Human Resource / Workforce Core / Bank Account | POST, PATCH | `…/workforce-profiles/{id}/bank-accounts`, `/{id}/verify` | `WorkforceBankAccount:Create`, `:Update` |
| Corporate / Human Resource / Workforce Core / Family Member | POST | `…/workforce-profiles/{id}/family-members` | `WfpFamilyMember:Create` |
| HR Benefits - In-House Healthcare & Balance | GET | `api/hr-benefits/inhouse/coverage-inquiry`, `/ledger/{id}` | `InHouseHealthcare:Inquiry`, `:Read` |
| Corporate / Human Resource / Benefit Management / Installment Plan Approval | POST | `…/installment-plan-approvals/{id}/approve`, `/reject` (dicegat) | `HrdInstallmentPlanApproval:Approve`, `:Reject` |

---

## 7. Urutan pengerjaan

| Fase | Isi | Selesai bila |
| ---: | --- | --- |
| 0 | Cek server, cadangkan izin, catat jumlah baris dan plafon awal | Data pembanding tersimpan |
| 1 | Perbaikan tanggungan dan paket: M2, M3, M4, M7, M10 | Unit test lulus |
| 2 | Perbaikan kepesertaan: M5, M6, M8, M9, dan bagian layar M1 | Sama |
| 3 | Pasang izin (5.2), lalu uji A dan B | K-01 s.d. K-05 lulus |
| 4 | Uji C dan D | K-06 s.d. K-11 lulus |
| 5 | Uji E, F, dan G | K-12 s.d. K-16 lulus |
| 6 | Pemeriksaan kode, data sisa, dan hasil pada bagian 10 | Laporan selesai |

Uji memakai backend kedua di `:7185` tanpa proses latar belakang, sehingga `:7184` tidak dihentikan. Penyalaan ulang
`:7184` ditanyakan di akhir. Build itu memuat pekerjaan sesi lain pada master alur kerja; bila kodenya sedang tidak bisa
dibangun, uji menunggu dan Anda diberi tahu.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint dan pemeriksa CSS pada file yang berubah | Tanpa temuan baru |
| 2 | Unit test frontend dibanding baseline | Tidak ada yang baru gagal |
| 3 | Unit test backend benefit dan seluruh suite SDM | Uji baru lulus; tidak ada regresi |
| 4 | `npm run build` | Berhasil |
| 5 | Uji browser K-01 s.d. K-16 | Semua lulus, atau sudah diperbaiki dan diuji ulang |
| 6 | Ponsel 390 px: form paket, dialog Setujui, dialog verifikasi tanggungan | Tanpa scroll horizontal halaman |
| 7 | Regresi pendaftaran pasien dan kasir | Endpoint kelayakan benefit menjawab sama untuk lima kepesertaan lama |
| 8 | Plafon lima kepesertaan lama | Tidak berubah |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Meja Kerja Klaim COB | Fitur BPJS nonaktif. Sebelum dinyalakan, klaim perlu dijaga: sekarang bisa dicatat lunas tanpa verifikasi, dan nominalnya tidak dibatasi server |
| Piutang dan angsuran dengan data asli | Datanya lahir di Billing dan Finance; diuji bersama modul itu |
| Wajib beda orang untuk persetujuan gaji | Satu saklar di Penggajian (`RequireDifferentApprover`) yang juga memengaruhi tunjangan. Disarankan dinyalakan saat go-live, diputuskan bersama modul Penggajian |
| Mengisi gaji, rekening, dan golongan 67 orang lainnya | Data rumah sakit, diisi Bagian SDM |
| Benefit berhenti otomatis saat pegawai keluar (`HRD-DEC-139`) | Pegawai nonaktif sudah ditolak saat berobat; yang tersisa hanya status di daftar kepesertaan |
| Anak mahasiswa di atas 21 tahun dari Layanan Saya | Form itu belum punya unggahan surat kuliah. Sementara dicatat SDM lewat menu Kepesertaan |
| Master alur kerja | Sedang dikerjakan sesi lain |
| Menghapus data contoh 2 Desember dan data uji | Didaftar di bagian 10 dan menunggu izin |

---

## 10. Hasil implementasi

### 10.1 Hasil per langkah

Semua langkah dijalankan di browser dengan akun jabatan sebenarnya. Uji tolak di bagian 5.3 ikut lulus.

| No | Hasil | Catatan |
| --- | :---: | --- |
| K-01 | Lulus | Paket `PKT-RS-KONTRAK` tersimpan. Sebelumnya kode kembar dijawab galat server (M12) |
| K-02 | Lulus | Dua paket menjadi 4 tanggungan; kepesertaan lama Endang langsung menampilkan 4 |
| K-03 | Lulus | Rp8 juta → Rp9 juta → nonaktif. Sebelumnya aturan yang dinonaktifkan hilang (M13) |
| K-04 | Lulus | Gaji Novi Rp8.500.000 dan Wulan Rp17.500.000. Sebelumnya form gaji tidak bisa disimpan (M14). Kartu 13 → **15** |
| K-05 | Lulus | Rekening diverifikasi Hartini; Yudha ditolak. Tombol verifikasinya baru dibuat (M15). Rekening 10 → **12**, lengkap 10 → **12** |
| K-06 | Lulus | Wulan aktif **Rp20.000.000**, Supervisory, Kelas 1. Endang ganda, Hadi yang baru masuk, dan tanggal terbalik ditolak |
| K-07 | Lulus | Yudha disetujui mulai 1 Januari 2027, tidak bisa diaktifkan lebih awal, lalu dibatalkan |
| K-08 | Lulus | Novi aktif **Rp15.000.000**; anaknya dikenali pendaftaran pasien |
| K-09 | Lulus | Suami Endang terverifikasi Rp5 juta. Sebelumnya selalu gagal (M11, M18) |
| K-10 | Lulus | Ditolak → Novi membaca alasannya → diajukan lagi → Rp5 juta. Data keluarga terbentuk otomatis |
| K-11 | Lulus | Tanggungan suami Endang diakhiri; tanggungan aktif 1 → 0 |
| K-12 | Lulus | Wulan Rp20 juta Kelas 1 diskon 30%; Novi Rp15 juta; Amanda "belum terdaftar" |
| K-13 | Lulus | Total 10, aktif 7, dibatalkan 3, sama dengan DB |
| K-14 | Lulus | Data tiruan; layar kosong, daftar, dan rincian tampil tanpa galat |
| K-15 | Lulus | Kiriman setujui dan tolak dicegat dan sesuai kontrak; Yudha tidak melihat tombolnya |
| K-16 | Lulus | 8 menu × 3 akun tanpa 5xx. Novi ditolak 403 pada data gaji dan rekening. Jabatan klinis diperiksa lewat DB |

### 10.2 Penyimpangan dari rencana

| Rencana | Kenyataan | Alasan |
| --- | --- | --- |
| Gaji dibuat Yudha lalu disetujui Hartini | Gaji langsung sah saat disimpan Yudha | Kebijakan Penggajian tidak mensyaratkan persetujuan (bawaan mati). Tombol Setujui sudah disiapkan dan diuji dengan data tiruan |
| Dasbor: total 8, dibatalkan 1 | Total 10, dibatalkan 3 | Skrip uji dua kali salah memilih paket; keduanya dibatalkan lewat layar lalu diulang |
| Tanggungan didaftarkan, lalu diajukan | Sekali tekan | Tombol Ajukan tidak pernah ada di layar (M11) |
| Satu akun klinis ikut disapu | Izinnya diperiksa lewat DB: 0 baris tersisa | Sandi dua akun klinis tanpa peran SuperAdmin tidak tersedia untuk uji |

### 10.3 Pemeriksaan kode

| Pemeriksaan | Hasil |
| --- | --- |
| ESLint | 0 galat. Peringatan pada berkas profil pegawai sudah ada sebelumnya |
| Pemeriksa CSS | Tidak ada kelas baru selain `mb-3` |
| Unit test frontend | 6.430 uji, 169 gagal. 164 kegagalan lama; 5 test jumlah menu gagal karena menu Kategori Alur Kerja milik sesi lain |
| Unit test backend SDM | 760 dari 771 lulus, termasuk 17 uji baru. 11 yang gagal sama persis dengan sebelum pekerjaan ini |
| `npm run build` | Berhasil |
| Ponsel | 8 layar dan dialog tanpa scroll horizontal |
| Lima kepesertaan lama | Plafon dan sisanya tidak berubah |

### 10.4 Data yang tertinggal di DB dev

| Data | Keadaan |
| --- | --- |
| Paket `PKT-RS-KONTRAK` dan aturan golongannya (nonaktif) | Data uji |
| Maksimal tanggungan 4 pada paket Staf dan Dokter | Dipakai seterusnya; angkanya perlu dikonfirmasi rumah sakit |
| Gaji dan rekening Novi dan Wulan | Data uji. Nomor rekeningnya fiktif |
| `BEN-000008` (Novi) dan `BEN-000013` (Wulan) | Aktif |
| `BEN-000009`, `BEN-000010`, `BEN-000011` | Dibatalkan |
| Suami Endang dan pasangan Novi | Orang dan NIK fiktif, ada di data keluarga dan tanggungan |
| Izin dua jabatan SDM dan 112 izin klinis yang dicabut | Dipakai seterusnya. Cadangan di `test-with-agy/scripts/kpk-1216-policy-before.json` dan `kpk-1216-izin-klinis-backup.json` |

### 10.5 Yang perlu dilakukan sebelum dipakai

1. **Pakai backend versi baru.** Di lingkungan dev sudah menyala sejak 16 Desember 2026 pukul 11.55. Di server lain, layar
   baru memakai field dan pesan yang belum ada di versi lama.
2. **Siapkan tabel Kategori Alur Kerja.** Kode backend terbaru berhenti saat startup bila tabel `MstWorkflowCategory` belum
   ada. Di dev, backend dinyalakan dengan `Seeders__ContinueOnFailure=true`. Pengaturan itu diabaikan di Production, jadi
   tabelnya wajib ada sebelum go-live. Ini milik sesi yang mengerjakan master alur kerja.
3. **Pasang izin bagian 5.2 di server go-live**, termasuk pencabutan dari jabatan klinis.
4. **Konfirmasi aturan paket:** maksimal tanggungan, plafon per golongan, dan aturan untuk pegawai kontrak. Saat ini pegawai
   kontrak memakai plafon paket, dan kelas kamarnya belum ditentukan.
5. **Hapus data contoh** 2 Desember dan data uji pada bagian 10.4.
