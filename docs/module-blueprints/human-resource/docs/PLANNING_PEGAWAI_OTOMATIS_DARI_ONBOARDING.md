# Planning — Pegawai Otomatis dari Onboarding (data master + STR & dokumen tersinkron, tanpa daftar ulang)

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Penerimaan & Onboarding (berdampak ke seluruh menu yang memilih pegawai) |
| Repository terdampak | NewQuilvianSystemBackend dan QuilvianSystemFrontendDev. Tanpa migration |
| Ditemukan saat | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md), sesudah S-14: pegawai baru tidak muncul di form SK, Resign, Pensiun, dan PHK |
| Status | Disetujui dan diimplementasikan 11 Desember 2026 (belum di-commit) — lihat bagian 10 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Satu orang di Quilvian punya dua "kartu":

| Kartu | Dibuat oleh | Dipakai oleh |
| --- | --- | --- |
| Profil tenaga kerja `MstWorkforceProfile` | Serah Terima Onboarding (`RecruitmentManagement/Services/HiringHandoffService.cs:399`) | Onboarding, kontrak, masa percobaan, akun login, penempatan |
| Data master pegawai `MstEmployee` | **Hanya** Master Data › Tambah Pegawai (`MasterData/Workforce/Controllers/EmployeeController.cs:1121`) | Semua daftar pilih pegawai (`master-data/employees/options`): SK/mutasi/rotasi/promosi, atasan, Surat Tugas, Surat Keterangan, Perubahan Data, Pengunduran Diri, Pensiun, Pemberhentian |

### 1.1 Temuan

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Rekrutmen sampai Siap Kerja tidak pernah membuat `MstEmployee` | Pencarian `new MstEmployee` di seluruh area HR hanya di `EmployeeController.cs:1121`; uji 11 Des: Rani/Wulan/Hadi sudah Siap Kerja, `MstEmployee` = 0 | Pegawai baru tidak bisa dipilih di 9+ layar Siklus Kepegawaian |
| T2 | Layar onboarding meminta SDM melengkapi master pegawai "terpisah" | `LifecycleManagement/Services/OnboardingCasePolicy.cs:574` ("Master data pegawai resmi dilengkapi terpisah"), `onboarding-wizard-stages-early.jsx:102` ("Pemisahan Master Data & Onboarding") | SDM harus mengetik ulang nama, NIK, tanggal lahir, jabatan yang sudah ada di rekrutmen |
| T3 | "Tambah Pegawai" tidak mengenali NIK pelamar yang sudah diterima | `MasterData/Workforce/Services/WorkforceIdentityResolverService.cs` `FindByIdentityAsync` (HEAD) hanya mencari di Pegawai/Dokter/Pengguna Eksternal | Profil **ganda**: master pegawai baru terlepas dari kontrak, onboarding, dan akun login hasil rekrutmen |
| T4 | Profil dari lowongan klinis ditandai "dokter tetap" | `HiringHandoffService.cs:398` `vacancy.IsClinical ? UserType.PermanentDoctor : UserType.Employee` | Perawat/apoteker tercatat sebagai dokter |
| T6 | STR, dokumen, ijazah, hasil MCU, dan alamat pelamar tidak pernah disalin ke data pegawai | Query 11 Des, profil Rani `WFP-20261211-0002`: `WfpCredentialLicense` 0, `WfpDocument` 0, `WfpEducation` 0, `WfpCertification` 0, `WfpHealthRecord` 0, `WfpAddress` 0 — padahal pelamar punya KTP, CV, Ijazah, STR terverifikasi (`HrdCandidateDocument`) dan MCU Laik (`HrdPreEmploymentMedicalCheck`) | SDM mengunggah ulang berkas yang sama; peringatan onboarding "Kewenangan klinis (SPK/RKK) belum tercatat" (`HrdOnboardingCaseService.cs:1990`, membaca `WfpCredentialLicense`) tidak pernah hilang |
| T5 | Profil baru diaktifkan baru saat Siap Kerja, padahal akun login sudah aktif sejak hadir hari pertama | `HrdOnboardingCaseService.cs:1428` (Siap Kerja) vs `:764` (aktivasi akun saat hadir) | Selama orientasi (2–4 minggu), pegawai yang sudah bekerja dianggap tidak aktif |

Sementara uji berjalan, tambalan sementara sudah dipasang di `WorkforceIdentityResolverService.cs` (NIK pelamar → profil hasil rekrutmen, belum di-commit). Planning ini **menggantinya** (keputusan 7).

### 1.2 Contoh di rumah sakit

Hari ini: Rani, perawat IGD, hadir 11 Des. Akun SIMRS-nya aktif, kontraknya sah, dan ia lulus masa percobaan. Tetapi saat Kepala SDM ingin membuat SK mutasi Rani ke Rawat Inap, namanya tidak ada di daftar. SDM harus membuka Master Data › Tambah Pegawai dan mengetik ulang seluruh datanya. Kalau NIK-nya diketik di sana, sistem malah membuat Rani kedua.

Sesudah: saat SDM menekan **Catat Hadir Hari Pertama**, data master pegawai Rani langsung terbentuk dari data rekrutmen. Ia pun muncul di SK, jadwal, dan menu lain hari itu juga.

---

## 2. Tujuan

Pegawai hasil rekrutmen otomatis menjadi data master pegawai pada hari pertama hadir, tertaut ke profil, kontrak, dan akun yang sama — dan seluruh data inti yang sudah dikumpulkan saat rekrutmen (STR/SIP, dokumen identitas, ijazah, sertifikat, hasil MCU, alamat, bukti orientasi) langsung tersalin ke data pegawai tanpa pengetikan ulang dan tanpa kemungkinan data ganda.

---

## 3. Gambaran layar

### 3.1 Dialog Catat Hadir Hari Pertama (Onboarding Pegawai › tahap 1)

```text
┌─ Catat Hadir Hari Pertama ──────────────────────────────────────┐
│ Tanggal Hadir Hari Pertama *   [ 11 Des 2026        ▾ ]          │
│                                                                  │
│ ⓘ Data pegawai yang akan dibuat otomatis                         │
│   Nama            Rani Uji Siklus                                │
│   NIK             999901••••••0001                               │
│   Jabatan / Unit  Perawat IGD · Instalasi Gawat Darurat          │
│   Kepegawaian     Pegawai Tetap (PKWTT) · Masa Percobaan         │
│   Tanggal masuk   11 Des 2026 (mengikuti tanggal hadir)          │
│   Akun login      wfp-20261211-0002@quilvian.local (diaktifkan)  │
│   Ikut disalin    STR (seumur hidup) · KTP · CV · Ijazah ·        │
│                   MCU Pra-Kerja (Laik) · Alamat domisili          │
│   Nomor STR *     [ ______________ ]  ← hanya bila masih kosong   │
│                                                                  │
│                                   [ Batal ]  [ Simpan ]          │
└──────────────────────────────────────────────────────────────────┘
```

Bila data master pegawai sudah ada (pegawai lama yang kembali bekerja/rehire), ringkasan berbunyi
"Data pegawai EMP-RSMMC-00052 akan diaktifkan kembali".

### 3.2 Tahap 2 "Kelengkapan Data Pegawai"

```text
┌─ Tahap 2: Kelengkapan Data Pegawai ─────────────────────────────┐
│ Data master pegawai   EMP-RSMMC-00058 · NIP RSMMC-20261211001 ✓   │
│                       dibuat otomatis 11 Des 2026 saat hadir      │
│ Data tambahan (tidak wajib): agama, status nikah, rekening,       │
│ kontak darurat → [ Lengkapi di Employee 360 ]                     │
└──────────────────────────────────────────────────────────────────┘

Kasus lama (sudah hadir, belum punya data master pegawai):
│ Data master pegawai   Belum ada                                   │
│ [ Jadikan Pegawai ]  ← membuat data dari data rekrutmen           │
```

Info "Pemisahan Master Data & Onboarding" dihapus.

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Kapan data master pegawai dibuat | **Saat Catat Hadir Hari Pertama**: hari pertama = TMT, pegawai butuh jadwal/presensi/SK sejak hari itu | Saat Siap Kerja (terlambat 2–4 minggu); saat Serah Terima (berisiko "pegawai hantu" bila batal datang) |
| 2 | Cara | **Otomatis** dalam aksi Catat Hadir yang sudah ada, dengan ringkasan di dialog | Tombol manual "Jadikan Pegawai" di setiap kasus (langkah tambahan, bisa terlupa) |
| 3 | Kasus lama | Tombol **Jadikan Pegawai** di tahap 2, hanya tampil bila kasus sudah hadir dan belum punya data master pegawai (dipakai juga untuk Rani/Wulan/Hadi) | Diisi lewat SQL (tidak disarankan) |
| 4 | Status kepegawaian | PKWTT yang masih masa percobaan → **Masa Percobaan (PROBATION)**; selain itu **Aktif Bekerja (ACTIVE)**. Saat penilaian masa percobaan Disetujui Lulus → ACTIVE | Selalu ACTIVE |
| 5 | Jenis tenaga kerja & kategori pegawai | Ikuti nilai yang paling banyak dipakai pegawai lain dengan **jabatan yang sama**; bila belum ada, pakai kode `LEGACY_EMPLOYEE` (satu-satunya nilai pegawai di master saat ini) | Ditanyakan di dialog Catat Hadir |
| 6 | Kapan profil dianggap aktif | **Sejak hadir hari pertama** (selaras dengan akun login). Siap Kerja tetap berarti orientasi selesai | Tetap saat Siap Kerja |
| 7 | NIK pelamar di Master Data › Tambah Pegawai | **Tolak dengan pesan jelas**: "NIK ini milik pegawai baru dari rekrutmen (ONB-2026-000001). Data pegawai dibuat otomatis saat Catat Hadir Hari Pertama — buka kasus onboarding." Menggantikan tambalan sementara yang menautkan | Tetap menautkan (tambalan sekarang); dua jalur masuk membingungkan |
| 8 | Jenis pengguna profil hasil rekrutmen | **Pegawai** untuk semua; peran dokter tetap diurus lewat modul Kredensial/Master Dokter | Tetap "dokter tetap" bila lowongan klinis |
| 9 | Kehadiran dibatalkan (hanya boleh sebelum kontrak disahkan) | Data pegawai yang dibuat oleh langkah ini **dihapus-lunak** dan tautan akun dilepas; pegawai rehire hanya dinonaktifkan kembali | Dibiarkan aktif |
| 10 | Batal Bergabung sesudah hadir | Data pegawai **dinonaktifkan** dengan status Mengundurkan Diri (jejak tetap ada) | Dihapus |
| 11 | Kode & NIP pegawai | Format sama dengan Tambah Pegawai (`EMP-{RS}-00001`, `{RS}-{yyyyMMdd}{nnn}`). Generatornya disalin ke layanan baru supaya `EmployeeController.cs` tidak disentuh (sedang diubah sesi Pelengkapan Data), lalu disatukan kemudian | Ubah controller sekarang (risiko bentrok) |
| 12 | Kapan STR & dokumen disalin | **Bersamaan dengan data master pegawai** (satu momen "menjadi pegawai") | Saat serah terima (lebih awal, tetapi ikut tersalin walau calon batal datang) |
| 13 | Berkas | **Disalin** ke folder pegawai | Dipakai bersama (berkas bisa hilang saat data pelamar dibersihkan) |
| 14 | STR tanpa nomor | Nomor STR **wajib** di form pelamar klinis; data lama dilengkapi di dialog Catat Hadir/Jadikan Pegawai | STR dilewati dan dicatat sebagai kekurangan |
| 15 | Ijazah | Disalin sebagai **dokumen**; riwayat pendidikan terstruktur tetap diisi SDM | Membuat riwayat pendidikan berisi "belum diisi" (data semu) |

---

## 5. Isi

| No | Bagian | Isi | Sumber layar / endpoint | Izin |
| ---: | --- | --- | --- | --- |
| 1 | Pembuatan otomatis | Catat Hadir membuat/mengaktifkan `MstEmployee`, menautkan `AspNetUsers.EmployeeId`, mengaktifkan profil | `POST onboarding-cases/{id}/first-day-attendance` (tetap) | `WorkforceOnboardingCase:CompleteItem` + petugas HRD |
| 2 | Ringkasan di dialog | Data yang akan dibuat, dari rincian kasus (field baru `employeeMasterPreview`) | `GET onboarding-cases/{id}` | `WorkforceOnboardingCase:Read` |
| 3 | Jadikan Pegawai (kasus lama) | Tombol di tahap 2 | `POST onboarding-cases/{id}/employee-master` (**baru**) | `WorkforceOnboardingCase:CompleteItem` + petugas HRD |
| 4 | Penolakan NIK ganda | Pesan di form Tambah Pegawai | `POST master-data/employees` (perilaku resolver) | `Employee:Create` |
| 5 | Status sesudah masa percobaan | PROBATION → ACTIVE saat penilaian T15 Disetujui Lulus | Penangan workflow T15 yang sudah ada | — |

### 5.1 Pemetaan isian `MstEmployee`

| Isian | Sumber |
| --- | --- |
| Nama, NIK (tipe KTP), jenis kelamin, tempat & tanggal lahir, email, HP/WA, alamat | `HrdCandidate` |
| Departemen & jabatan utama | `MstWorkforceProfile.PrimaryDepartmentId/PositionId` → `MstPosition.DepartmentId` (sama dengan akun login, PLAN-REPAIR-030) |
| Jenis kepegawaian | `MstContractType.EmploymentTypeId` dari jenis kontrak penawaran (PKWT → Pegawai Kontrak, PKWTT → Pegawai Tetap) |
| Jenis kontrak, tgl mulai/akhir kontrak, akhir masa percobaan | Kontrak pertama hasil onboarding (`WfpContractHistory`) |
| Status kepegawaian | Keputusan 4 |
| Jenis tenaga kerja, kategori | Keputusan 5 |
| Tanggal bergabung (TMT) | Tanggal hadir hari pertama |
| Kode, NIP | Keputusan 11 |
| Agama, status nikah, golongan darah | `Unknown` (dilengkapi kemudian, sama dengan Tambah Pegawai bila tidak diisi) |
| Penempatan organisasi | **Tidak dibuat ulang** — sudah dibuat saat kontrak disahkan |

### 5.3 Sinkronisasi data rekrutmen → data pegawai

Dijalankan **bersamaan dengan pembuatan data master pegawai** (Catat Hadir Hari Pertama, atau tombol Jadikan Pegawai untuk kasus lama), idempoten: setiap baris yang disalin diberi penanda sumber `[REC:<id dokumen pelamar>]` di kolom keterangan sehingga tidak tergandakan bila dijalankan ulang (tanpa kolom baru). **Berkas disalin** dari penyimpanan lamaran (`recruitment-candidate-document/…`) ke folder pegawai (`/uploads/human-resource/workforce/{profil}/…`), karena keduanya terpisah dan berkas lamaran bisa dihapus mengikuti masa retensi pelamar.

#### A. Sudah tersinkron otomatis hari ini (tidak berubah)

| Data pegawai | Sumber | Terbentuk saat | Bukti (profil Rani) |
| --- | --- | --- | --- |
| Penempatan organisasi (RS, unit) | Permintaan rekrutmen | Kontrak disahkan | `WfpOrganizationAssignment` 1 |
| Penempatan jabatan | Permintaan rekrutmen | Kontrak disahkan | `WfpPositionAssignment` 1 |
| Golongan & gaji pokok | Penawaran kerja | Kontrak disahkan | `WfpSalaryAssignment` 1 |
| Kontrak & masa percobaan | Penawaran kerja | Serah terima / disahkan | `WfpContractHistory` 1, `HrdProbation` 1 |
| Atasan langsung | Butir onboarding "Penetapan Atasan Langsung" | Butir diselesaikan | `WfpManagerAssignment` 1 |
| Preceptor | Butir onboarding preceptor | Butir diselesaikan | `HrdClinicalPreceptorship` 1 |
| Akun login | Profil tenaga kerja | Serah terima (PLAN-REPAIR-030) | `AspNetUsers` 1 |

#### B. Akan tersinkron otomatis oleh rencana ini

| No | Data pegawai (tujuan) | Sumber rekrutmen | Aturan pemetaan |
| ---: | --- | --- | --- |
| B1 | **Data master pegawai** `MstEmployee` | `HrdCandidate` + jabatan + kontrak | Bagian 5.1 |
| B2 | **STR** → Lisensi & Kredensial `WfpCredentialLicense` | Dokumen pelamar jenis STR (+ `HrdCandidateScreening.StrNumber/StrExpiryDate` bila dokumen kosong) | Jenis lisensi dari jabatan (Perawat → "STR Keperawatan", Apoteker → "STR Apoteker"; tidak ketemu → teks "STR" tanpa master); nomor; tanggal terbit = berlaku sejak; berlaku sampai kosong = **STR seumur hidup** (UU 17/2023, tersimpan 31-12-2099 seperti layanan kredensial yang ada); status **Terverifikasi administrasi** (diperiksa saat seleksi) sedangkan verifikasi sumber primer (PSV) tetap di modul Kredensial; berkas disalin. Disimpan lewat `CredentialVerificationService.RegisterLicenseAsync` (aturan duplikasi & STR seumur hidup ikut berlaku) |
| B3 | **SIP** → `WfpCredentialLicense` | Dokumen pelamar jenis SIP | Sama dengan STR; jenis lisensi SIP sesuai profesi bila ada di master, selain itu teks "SIP" |
| B4 | **KTP** → Dokumen pegawai `WfpDocument` | Dokumen jenis KTP | Nomor dokumen = NIK, rahasia (`IsConfidential`), status verifikasi ikut |
| B5 | **CV, Transkrip, Lainnya** → `WfpDocument` | Dokumen jenis CV/Transkrip/Lainnya | Jenis & judul dipertahankan |
| B6 | **Ijazah** → `WfpDocument` jenis "Ijazah" | Dokumen jenis Ijazah | Berkas & nomor ijazah tersalin. Riwayat pendidikan terstruktur (`WfpEducation`: jenjang, institusi, jurusan, tahun lulus) **tidak** dibuat karena rekrutmen tidak menanyakannya (lihat C) |
| B7 | **Sertifikat kompetensi** → Sertifikasi `WfpCertification` | Dokumen jenis Sertifikat Kompetensi | Hanya bila tanggal terbit (berlaku sejak) terisi; bila tidak, disimpan sebagai dokumen pegawai |
| B8 | **Hasil MCU pra-kerja** → Rekam kesehatan kerja `WfpHealthRecord` | `HrdPreEmploymentMedicalCheck` | Jenis "MCU Pra-Kerja", tanggal & klinik pemeriksa, Laik/Laik dengan batasan, catatan dokter sebagai ringkasan klinis terbatas, ditandai sensitif, sertifikat disalin |
| B9 | **Surat keterangan sehat** → `WfpDocument` | Dokumen jenis Surat Sehat | Disalin sebagai dokumen |
| B10 | **Alamat domisili** → `WfpAddress` | `HrdCandidate.Address` | Jenis Domisili, alamat utama; kode wilayah (provinsi/kota) diisi kemudian |
| B11 | **Bukti butir orientasi** (BHD/BLS, PPI, K3RS, 6 SKP, verifikasi STR/SIP) → `WfpDocument` kategori "Bukti Orientasi" | `HrdOnboardingCaseItem.EvidenceStoragePath` | Nama dokumen = nama butir; disalin juga saat butir diselesaikan sesudah hari pertama |

#### C. Tidak dikumpulkan saat rekrutmen — tetap dilengkapi (tidak menghalangi)

| Data | Diisi oleh / di mana |
| --- | --- |
| Agama, status nikah, golongan darah | SDM/pegawai — Employee 360 atau Pengajuan Perubahan Data |
| Kontak darurat, anggota keluarga & tanggungan BPJS | Pegawai lewat Layanan Mandiri / SDM |
| Rekening bank, NPWP, nomor BPJS | Payroll/SDM |
| Riwayat pendidikan terstruktur (jenjang, institusi, tahun lulus) | SDM — berkas ijazah sudah tersedia dari B6. Penambahan isian pendidikan di form pelamar = perubahan skema (di luar cakupan) |
| Kode wilayah alamat | SDM/pegawai |
| Kewenangan klinis (SPK/RKK) | Komite Medik/Keperawatan lewat modul Kredensial (bukan data rekrutmen) |
| Jadwal dinas | Penjadwalan |

#### D. Penguatan di sisi rekrutmen agar sinkronisasi bermakna

| Aturan | Alasan |
| --- | --- |
| Untuk lowongan klinis, baris STR wajib **nomor STR** dan **berlaku sejak**; berlaku sampai boleh kosong (= seumur hidup) | `WfpCredentialLicense.LicenseNumber/IssueDate` wajib; uji 11 Des menemukan STR pelamar tersimpan tanpa nomor |
| Dialog Catat Hadir / Jadikan Pegawai menampilkan baris STR; bila nomor masih kosong (data lama), isian **Nomor STR** muncul dan wajib diisi untuk jabatan klinis | Data lama tetap bisa disinkronkan tanpa membuka ulang data pelamar |

### 5.2 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Kasus belum hadir | Dialog Catat Hadir menampilkan ringkasan "akan dibuat" |
| Sudah hadir & sudah punya data pegawai | Tahap 2 menampilkan kode/NIP + tautan Employee 360 |
| Sudah hadir & belum punya data pegawai | Tahap 2 menampilkan tombol Jadikan Pegawai (hanya untuk petugas HRD) |
| NIK sudah punya data pegawai aktif (rehire aktif) | Catat Hadir ditolak dengan pesan "NIK ini masih tercatat sebagai pegawai aktif (EMP-…)" |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/LifecycleManagement/Services/OnboardingEmployeeMasterService.cs` (+ `IOnboardingEmployeeMasterService.cs`) | `EnsureEmployeeForCaseAsync` (buat/aktifkan, idempoten), `RevertForCancelledAttendanceAsync`, `DeactivateForCancelledJoinAsync`, `BuildPreviewAsync`, generator kode/NIP |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/LifecycleManagement/Services/RecruitmentDataSyncService.cs` (+ interface) | Sinkronisasi bagian 5.3 B2–B11: salin berkas, pemetaan jenis, penanda `[REC:…]`, idempoten |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/OnboardingEmployeeMasterTests.cs` | Uji layanan: buat baru, idempoten, rehire, pemetaan kontrak/status, pembatalan, sinkronisasi STR (bernomor, seumur hidup, tanpa nomor), dokumen, MCU |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `…/LifecycleManagement/Services/HrdOnboardingCaseService.cs` | Panggil layanan di Catat Hadir (satu transaksi), pembatalan hadir, Batal Bergabung; aktifkan profil saat hadir; isi `employeeMasterPreview`; metode endpoint Jadikan Pegawai |
| `…/LifecycleManagement/Controllers/HrdOnboardingCaseController.cs` | `POST {id}/employee-master` |
| `…/LifecycleManagement/DTOs/OnboardingCaseDtos.cs` | `EmployeeMasterPreviewDto`, `CanCreateEmployeeMaster` |
| `…/LifecycleManagement/Services/OnboardingCasePolicy.cs` | Teks tahap 2 tidak lagi "dilengkapi terpisah" |
| `…/LifecycleManagement/Services/HrdEmploymentLifecycleWorkflowLifecycleHandler.cs` (penangan T15) | Status pegawai PROBATION → ACTIVE saat Lulus |
| `…/RecruitmentManagement/Services/HiringHandoffService.cs` | Jenis pengguna profil = Pegawai (keputusan 8) |
| `…/MasterData/Workforce/Services/WorkforceIdentityResolverService.cs` | Ganti tambalan penautan dengan penolakan berpesan (keputusan 7) |
| `…/RecruitmentManagement/Services/CandidateService.cs` + `DTOs/CandidateDtos.cs` | Validasi: dokumen STR/SIP pelamar wajib nomor & berlaku sejak (5.3 D) |
| `…/LifecycleManagement/Services/HrdOnboardingCaseService.cs` (butir) | Bukti butir yang diselesaikan sesudah hari pertama ikut disalin (B11) |
| `NewQuilvianSystemBackend/Program.cs` | Registrasi DI layanan baru (1 baris; berkas ini juga sedang diubah sesi lain — disisipkan tanpa menyentuh baris mereka) |
| `QuilvianSystemFrontendDev/src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-dialogs.jsx` | Ringkasan "Data pegawai yang akan dibuat" di dialog Catat Hadir |
| `…/onboarding-wizard/onboarding-wizard-stages-early.jsx` | Tahap 2: status data master pegawai + daftar data yang tersinkron (STR, dokumen, MCU, alamat) + tombol Jadikan Pegawai; hapus info "Pemisahan Master Data" |
| `src/components/view/hr/recruitment/wizard/candidate-wizard-step-panels.jsx` + `src/utils/hr/recruitment/candidate-registration-wizard-utils.js` | Baris STR/SIP: nomor & berlaku sejak wajib untuk lowongan klinis (meniru validasi backend) |
| `src/lib/hooks/hr/lifecycle/use-onboarding-case-wizard.js` | Aksi `createEmployeeMaster` |
| `src/lib/services/hr/lifecycle-service.js` | Fungsi `createEmployeeMaster(caseId)` |
| `tests/unit/onboarding-wizard-utils.test.mjs` | Disesuaikan bila memeriksa teks tahap 2 |

---

## 7. Urutan pengerjaan

### Fase 1 — Backend inti

1. `OnboardingEmployeeMasterService` + pemetaan bagian 5.1 + generator kode/NIP.
1b. `RecruitmentDataSyncService` (bagian 5.3 B2–B11) dipanggil dari layanan di atas; validasi STR/SIP pelamar (5.3 D).
2. Sambungkan ke Catat Hadir, pembatalan hadir, Batal Bergabung; aktifkan profil saat hadir.
3. Endpoint Jadikan Pegawai + `employeeMasterPreview` di rincian kasus.
4. Resolver menolak NIK pelamar onboarding; jenis pengguna Pegawai di serah terima; status PROBATION → ACTIVE di penangan T15.
5. Uji layanan + build cepat ke folder scratch, lalu ganti backend :7184 milik sesi ini.

### Fase 2 — Frontend

1. Ringkasan di dialog Catat Hadir.
2. Tahap 2: status data master pegawai, tombol Jadikan Pegawai, hapus info lama.

### Fase 3 — Uji dan lanjut uji siklus

1. Jadikan Pegawai untuk Rani, Wulan, Hadi (kasus lama).
2. Lanjutkan Fase 4–6 PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.

### Endpoint

#### HRD Onboarding Cases

Base URL: `api/v1/corporate/human-resource/onboarding-cases`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/{id}/first-day-attendance` | (tetap) Catat hadir — kini juga membuat/mengaktifkan data master pegawai; respons memuat kode/NIP | `WorkforceOnboardingCase:CompleteItem` |
| DELETE | `/{id}/first-day-attendance` | (tetap) Batal hadir — kini juga mengembalikan data pegawai (keputusan 9) | `WorkforceOnboardingCase:CompleteItem` |
| POST | `/{id}/employee-master` | **Baru**: Jadikan Pegawai untuk kasus yang sudah hadir tanpa data master pegawai; idempoten | `WorkforceOnboardingCase:CompleteItem` + petugas HRD |
| GET | `/{id}` | (tetap) Rincian kasus — tambahan `employeeMasterPreview`, `canCreateEmployeeMaster` | `WorkforceOnboardingCase:Read` |

Aturan validasi yang ditiru frontend: tanggal hadir tidak boleh sebelum rencana masuk (VR-ONB-10) dan tidak boleh di masa depan. Jadikan Pegawai hanya untuk kasus yang sudah hadir dan belum berstatus Batal Bergabung.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | Uji layanan backend (salinan csproj uji di scratch, karena proyek uji HR di HEAD tidak terkompilasi) | Buat baru, idempoten, rehire, PKWT/PKWTT, pembatalan: lulus |
| 2 | Build backend cepat | 0 error |
| 3 | ESLint berkas frontend yang berubah + pemeriksa CSS | Tanpa temuan baru |
| 4 | Unit test frontend dibanding HEAD | Tidak ada regresi |
| 5 | `npm run build` | Berhasil |
| 6 | Browser: Jadikan Pegawai untuk Rani/Wulan/Hadi | `MstEmployee` terbentuk, `WorkforceProfileId` = profil hasil serah terima, profil tetap 3 (tanpa ganda), akun tertaut, status Rani ACTIVE (masa percobaan sudah lulus), Wulan/Hadi ACTIVE |
| 6b | Sinkronisasi pada Rani/Wulan/Hadi (dialog meminta Nomor STR karena data uji lama tanpa nomor) | Per orang: STR di `WfpCredentialLicense` (jenis STR Keperawatan/Apoteker, seumur hidup, berkas ada), KTP/CV/Ijazah di `WfpDocument`, MCU di `WfpHealthRecord` (Laik), alamat di `WfpAddress`, bukti orientasi sebagai dokumen; menjalankan ulang tidak menambah baris; peringatan "Kewenangan klinis (SPK/RKK) belum tercatat" hilang di kasus onboarding |
| 6c | Form pelamar klinis: STR tanpa nomor | Ditolak dengan pesan wajib nomor (frontend & backend) |
| 7 | Browser: form SK dan Pengunduran Diri | "Rani Uji Siklus" muncul di daftar pegawai |
| 8 | Browser: Tambah Pegawai dengan NIK Rani | Ditolak dengan pesan keputusan 7, tidak ada profil baru |
| 9 | Browser: dialog Catat Hadir (dibuka pada kasus yang sudah hadir lewat data tiruan GET) | Ringkasan tampil sesuai bagian 3.1 |
| 10 | Lebar ponsel 390 px untuk dialog & tahap 2 | Tidak ada scroll horizontal |

Catatan: pembuatan otomatis saat Catat Hadir tidak bisa diuji ulang secara live pada pegawai uji yang sudah hadir, dan kursi formasi untuk pelamar baru sudah habis. Jalur itu dibuktikan lewat uji layanan (no. 1); jalur Jadikan Pegawai memakai metode layanan yang sama.

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Menyatukan generator kode/NIP dengan `EmployeeController` | Berkas sedang diubah sesi Pelengkapan Data; dilakukan sesudah keduanya di-commit |
| Isi otomatis agama, status nikah, rekening, kontak darurat | Tidak dikumpulkan saat rekrutmen; dilengkapi lewat Employee 360 |
| Jadwal dinas/roster dan hak cuti otomatis untuk pegawai baru | Modul Penjadwalan & Cuti |
| Pembaruan status pegawai saat resign/pensiun/PHK | Diperiksa saat uji Fase 6; bila tidak terjadi, ditangani lewat Plan & Repair |
| Data pegawai uji yang sudah ada | Mengikuti keputusan pembersihan PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN |

---

## 10. Hasil implementasi

### 10.1 Penyimpangan dari rencana

| Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- |
| Interface di berkas terpisah (`IOnboardingEmployeeMasterService.cs`, interface sinkronisasi) | Interface ditulis di berkas yang sama dengan kelasnya (`OnboardingEmployeeMasterService.cs`, `RecruitmentDataSyncService.cs`) | Lebih ringkas; hanya dipakai di lifecycle |
| Keputusan 10 — Batal Bergabung sesudah hadir menonaktifkan pegawai (`DeactivateForCancelledJoinAsync`) | Tidak dibuat | Batal Bergabung hanya diizinkan **sebelum** hadir hari pertama (aturan kasus yang ada), jadi kasus ini tidak pernah terjadi |
| Status PROBATION → ACTIVE di penangan workflow T15 (`HrdEmploymentLifecycleWorkflowLifecycleHandler.cs`) | Dipasang di `HrdProbationService.cs` (keputusan Lulus) dan `HrdEmploymentLifecycleSchedulerService.cs` (lulus otomatis) lewat `OnboardingEmployeeMasterService.ApplyProbationPassedAsync` | Dua jalur itulah yang benar-benar mengubah status masa percobaan menjadi Lulus |
| SIP disalin sebagai Lisensi & Kredensial | SIP disalin sebagai **dokumen arsip** (`WfpDocument` jenis License, "SIP (arsip dari lamaran)") | BE-HRD-427: SIP pegawai diterbitkan RS lewat modul Kredensial; SIP lamaran hanya arsip |
| STR lewat `RegisterLicenseAsync` | STR ditulis langsung ke `WfpCredentialLicense` (jenis STR menurut kata kunci jabatan, seumur hidup → 31 Des 2099, status Menunggu Verifikasi) di dalam transaksi Catat Hadir | `RegisterLicenseAsync` menyimpan sendiri (SaveChanges) sehingga tidak bisa ikut digulung balik bila Catat Hadir gagal |
| `EmployeeController.cs` tidak disentuh (keputusan 11) | Ditambah satu blok `catch` (9 baris) agar penolakan `IDENTITY_IN_ONBOARDING` dikembalikan 409 berpesan, bukan 500 | Tanpa itu pesan keputusan 7 tidak sampai ke layar; generator kode/NIP tetap tidak disentuh |
| `CandidateDtos.cs` diubah | Tidak diubah; validasi STR/SIP hanya di `CandidateService.cs` | DTO sudah punya `DocumentNumber` dan `ValidFrom` |
| `tests/unit/onboarding-wizard-utils.test.mjs` disesuaikan | Tidak perlu; yang disesuaikan `tests/unit/candidate-registration-wizard-utils.test.mjs` (baris STR tanpa nomor kini tidak sah) | Test lama memeriksa desain lama (STR tanpa nomor dianggap sah) — diubah sengaja |
| — | Tambahan: `HrdOnboardingCaseService` menerima layanan baru sebagai parameter konstruktor opsional; stub `CreateEmployeeMasterAsync` di `RecruitmentJourneyWorkflowTests.cs` | Kompatibel dengan pemanggil/test yang sudah ada |

### 10.2 Hasil pengujian

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | Uji layanan backend (salinan csproj uji di scratch) | **17/17 PASS** — 8 test baru `OnboardingEmployeeMasterTests` (buat + salin STR/dokumen/MCU/alamat, idempoten, STR wajib nomor, NIK dipakai profil lain 409, batal hadir mengembalikan data, lulus masa percobaan → ACTIVE, Tambah Pegawai dengan NIK onboarding ditolak, boleh lagi bila onboarding dibatalkan) + 9 `RecruitmentJourneyWorkflowTests` |
| 2 | Build backend cepat | 0 error (qbe-skc-1211d, lalu qbe-skc-1211e) |
| 3 | ESLint berkas frontend yang berubah + pemeriksa CSS | 0 error; peringatan tidak bertambah dibanding HEAD; CSS 0 temuan di 5 berkas JSX |
| 4 | Unit test frontend dibanding HEAD | Sekarang 163 gagal vs HEAD 242. 3 calon regresi: 1 test desain lama (`candidate-registration-wizard-utils`, diubah sengaja → 6/6 PASS); 2 test membaca berkas backend modul lain (Billing, BPJS appsettings) yang di-skip di salinan HEAD — bukan dari perubahan ini |
| 5 | `npm run build` | ✓ Compiled successfully, exit 0; rute `/hr/lifecycle/onboarding-cases/[id]` dan `/hr/recruitment/candidates/[id]/documents/create` ada |
| 6 | Jadikan Pegawai Rani/Wulan/Hadi | PASS — EMP-RSMMC-00061/00062/00063, NIP RSMMC-20261211001..003, tertaut ke profil hasil serah terima (profil tidak ganda), akun tertaut, jenis pengguna Pegawai, status ACTIVE (Rani sudah lulus masa percobaan) |
| 6b | Sinkronisasi | PASS — per orang 1 STR (seumur hidup, berkas ada), 9 dokumen (KTP rahasia, CV, Ijazah, 6 bukti orientasi), 1 rekam kesehatan MCU, 1 alamat domisili; dijalankan ulang tidak menambah baris |
| 6c | Pelamar: STR/SIP tanpa nomor/tanggal terbit | PASS 2/2 — tombol Simpan nonaktif + pesan "Nomor STR wajib diisi."; API 400 untuk STR tanpa nomor, STR tanpa tanggal terbit, SIP tanpa nomor; dokumen pelamar tetap 4 |
| 7 | Form SK dan Pengunduran Diri | PASS — Rani/Wulan/Hadi muncul (dan dipakai nyata di S-22–S-27) |
| 8 | Tambah Pegawai dengan NIK Rani | PASS — API 400 "Nomor identitas sudah digunakan." (Rani kini sudah pegawai), pegawai & profil tetap 1; jalur sebelum hadir (`IDENTITY_IN_ONBOARDING`) dibuktikan lewat uji layanan no. 1 |
| 9 | Dialog Catat Hadir (data tiruan) | PASS — ringkasan tampil, Nomor STR wajib, format salah ditolak |
| 10 | Lebar ponsel 390 px | PASS — tanpa scroll horizontal |

Masalah yang ditemukan sesudahnya saat melanjutkan uji siklus: [PLAN-REPAIR-032](plan-repair/plan-repair-032-pemilih-pegawai-25-pertama-dan-uraian-tugas-500.md) (bukan dari rencana ini).
