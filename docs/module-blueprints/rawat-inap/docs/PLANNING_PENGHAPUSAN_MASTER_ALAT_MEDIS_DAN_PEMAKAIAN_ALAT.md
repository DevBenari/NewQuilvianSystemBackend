# Planning — Penghapusan Master Alat Medis & Menu Pemakaian Alat di Workspace Perawat (Penggantian ke Master Obat / Alkes)

| Field | Nilai |
| --- | --- |
| Tanggal | 10 Desember 2026 |
| Modul | Lintas Modul — Master Data (`HealthServices`), Rawat Inap (`Keperawatan` & `Discharge`), IGD (`Pengkajian`), Billing, Rekam Medis |
| Repository terdampak | `QuilvianSystemFrontendDev` dan `NewQuilvianSystemBackend` (termasuk 1 migration EF Core baru untuk penghapusan tabel & kolom) |
| Status | Disetujui dan diimplementasikan 10 Desember 2026 |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |
| Menggantikan keputusan lama | Menggantikan sebagian `RWI-DEC-179`, `RWI-DEC-180` (penghapusan `MstMedicalEquipment` & `CliEquipmentUsage`), serta memperbarui kontrak grup sidebar `Tarif, Alat & Satuan` dan struktur 7 menu Ruang Kerja Keperawatan (`FE-RWI-081` / `FE-RWI-187` / `FE-RWI-188`). |

---

## 1. Latar belakang

Sebelumnya sistem Quilvian memiliki dua jalur terpisah untuk pencatatan alat kesehatan pasien:

1. **Master Alat Medis (`MstMedicalEquipment`) + Pemakaian Alat (`CliEquipmentUsage`)**: katalog jenis alat elektromedis besar tersendiri (seperti Ventilator, Infus Pump, Syringe Pump) lengkap dengan menu terpisah di Master Data dan di ruang kerja perawat Rawat Inap serta IGD.
2. **Master Persediaan — Obat / Alkes (`MstDrug` / Farmasi & Persediaan)** + **Pemakaian Obat & Alkes (`PhmDrugUsage`)**: katalog obat, alat kesehatan, dan BMHP yang sudah dipakai oleh Farmasi, Modul Kamar Operasi (`OPS-DEC-035`), dan tab `Asuhan Keperawatan → Obat & Alkes` di Rawat Inap (`OrderAlatKesehatanPanel` & `SummaryAlatKesehatanPanel`).

Dari hasil audit kode pada sesi analisis, ditemukan bahwa jalur **Master Alat Medis** tersebut:
- **Memecah sumber kebenaran katalog Alkes** menjadi dua tempat (Master Alat Medis vs Master Persediaan Obat/Alkes), berbeda dengan Modul Operasi yang sudah menyatukan pencatatan alat/bahan lewat Master Obat/Alkes (`MstDrug`).
- **Mengandung bug kritis yang membuat alurnya macet**: ketidaksinkronan format enum string vs integer pada `MedicalEquipmentView` (Tambah/Ubah gagal `400 Bad Request`), opsi `"None"` yang tidak ada di backend, dropdown `Jenis Alat Medis` di editor Master Tarif yang hardcoded kosong, serta tab `Pemakaian Alat` di IGD yang masih memakai data fallback fiktif dan mengirim `encounterId` ke endpoint khusus Rawat Inap (`InpEpisode`).

Oleh karena itu, pemilik proses memutuskan untuk **menghapus Master Alat Medis (`MstMedicalEquipment`), mengganti seluruh kebutuhannya dengan Master Obat / Alkes yang sudah ada, menghilangkan menu UI/UX Pemakaian Alat di seluruh workspace perawat, dan menghapus tabel-tabel backend terkait**.

### 1.1 Peta Kondisi Sekarang (Berbasis Bukti Kode)

| Permukaan / Lapisan | Lokasi Source | Isi Saat Ini | Kondisi & Rencana |
| --- | --- | --- | --- |
| **Sidebar Master Data** | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:5055-5128` | Menu `Alat Medis` (`/health-services/master-data/medical-equipments`, izin `MedicalEquipment:Read`) di bawah grup `Tarif, Alat & Satuan` | **Dihapus**; digantikan **Master Persediaan** (`/health-services/master-data/drug`) di grup `Farmasi & Persediaan`. Grup diubah labelnya menjadi `Tarif & Satuan`. |
| **Layar & Service Master Alat Medis** | `src/app/health-services/master-data/medical-equipments/page.jsx`, `src/components/view/health-services/master-data/medical-equipment/medical-equipment-view.jsx`, `src/lib/services/health-services/master-data/medical-equipment.service.js` | Halaman CRUD Master Alat Medis & service Axios | **Dihapus**; rute lama dialihkan (`redirect`) ke `/health-services/master-data/drug` di `next.config.js`. |
| **Editor Master Tarif** | `src/lib/constants/health-services/master-data/tariff-constants.jsx:63,140-144`, `src/utils/health-services/master-data/tariff-utils.jsx:666,728`, `src/lib/hooks/health-services/master-data/tarif-editor/use-master-data-tariff-editor.jsx:293-295` | Field `medicalEquipmentId` ("Jenis Alat Medis") yang opsinya kosong | **Dihapus**; tarif Alkes memakai field `drugId` (Obat / Alkes) yang sudah ada. |
| **Workspace Perawat Rawat Inap** | `src/lib/constants/health-services/inpatient-management/inpatient-nursing-constants.js:114-122`, `nursing-workspace-view.jsx:53`, `nursing-workspace-sections.jsx:15,81-87`, `sections/equipment/nursing-equipment-section.jsx`, `src/lib/services/health-services/clinical-management/equipment-usage.service.js` | Menu kiri `Pemakaian Alat` (tab `Order Alat Kesehatan` & `History Alat Kesehatan`) | **Dihapus** dari navigasi & komponen; rute lama `?section=equipment` diarahkan ke `Asuhan Keperawatan → Obat & Alkes`. Tab `Asuhan Keperawatan → Obat & Alkes` (`OrderAlatKesehatanPanel` berbasis Farmasi) **tetap dipertahankan**. |
| **Workspace Perawat IGD** | `src/lib/constants/health-services/emergency-installation-management/emergency-assessment-constant.jsx:64-69`, `emergency-assessment-detail-view.jsx:53,66,395-416`, `components/emergency-assessment-device-usage-tab.jsx` | Menu kiri `Pemakaian Alat` (`device-usage`) | **Dihapus** dari navigasi & komponen. |
| **Surveilans Nosokomial IGD** | `src/components/view/health-services/emergency-installation-management/emergency-assessment-view/components/emergency-assessment-nosocomial-tab.jsx:30,240-263` | Dropdown nama alat memanggil `getMedicalEquipmentOptions()` | **Diganti** memanggil pilihan dari Master Obat / Alkes (`/v1/health-services/master-data/drugs/options`, dengan fallback klinis bila kosong). |
| **Workspace Perawat Rawat Jalan & Hemodialisa** | `src/components/view/health-services/outpatient-management/`, `src/components/view/health-services/hemodialysis-management/` | Rawat Jalan tidak punya menu Alat Medis; Hemodialisa memakai Master Mesin HD sendiri (`machines`) | **Tidak terdampak** (tidak ada perubahan). |
| **Backend API & Tabel DB** | `MedicalEquipmentController.cs`, `MedicalEquipmentService.cs`, `EquipmentUsageController.cs`, `CliEquipmentUsageService.cs`, `CliEquipmentUsageWorker.cs`, `MstMedicalEquipment`, `CliEquipmentUsage`, `CliEquipmentUsageRevision`, `MstTariff.MedicalEquipmentId` | 2 controller (14 endpoint), 2 service, 1 background worker, 3 tabel DB + 1 kolom FK di `MstTariff` | **Dihapus** beserta 1 migration EF Core baru. Enum `MstEquipmentRoundingRule` **tetap dipertahankan** karena dipakai `MstTariff.ChargeRounding` untuk sewa kamar operasi. |
| **Ketergantungan Lintas Modul Backend** | `InpDischargeService.BedManagement.cs:43`, `InpDischargeService.Departure.cs:36`, `BillingSourceTariffResolver.cs:47,57-70`, `BillingClinicalChargeBridgeService.cs:50`, `PeriodicObservationSummaryService.cs:204-216` | Auto-close alat saat pasien pulang, resolusi tarif Billing `EQUIPMENT_USAGE`, ringkasan observasi periodik Rekam Medis | **Dibebaskan dari query tabel yang dihapus** tanpa mematahkan invoice historis maupun proses pulang pasien. |

### 1.2 Contoh di Rumah Sakit

- **Hari ini:** Perawat Rawat Inap bingung karena ada **dua tempat berbeda** untuk alat kesehatan: di bawah `Asuhan Keperawatan → Obat & Alkes → Alat Kesehatan` (terhubung ke stok Farmasi/Master Persediaan) dan di menu terpisah `Pemakaian Alat` (terhubung ke Master Alat Medis yang form masternya rusak dan dropdown tarifnya kosong). Di IGD pun ada menu `Pemakaian Alat` yang saat diklik justru menyimpan ke memori sementara browser dan hilang saat halaman disegarkan.
- **Sesudah:** Admin cukup mengelola seluruh obat dan alat kesehatan di satu tempat, yaitu **Master Persediaan (Obat / Alkes)** (`/health-services/master-data/drug`), serta menetapkan tarifnya melalui **Master Tarif** menggunakan kolom **Obat / Alkes (`drugId`)**. Di Ruang Kerja Keperawatan Rawat Inap dan IGD, menu `Pemakaian Alat` yang ganda/bermasalah tidak lagi muncul; perawat Rawat Inap mencatat pemakaian alkes secara terpadu lewat **Asuhan Keperawatan → Obat & Alkes**, sementara dropdown alat pada **Surveilans Nosokomial IGD** mengambil data langsung dari Master Obat / Alkes. Di backend, ketiga tabel lama (`MstMedicalEquipment`, `CliEquipmentUsage`, `CliEquipmentUsageRevision`) dan kolom `MstTariff.MedicalEquipmentId` bersih tanpa meninggalkan worker atau endpoint yatim.

---

## 2. Tujuan

Menghapus fitur **Master Alat Medis** beserta seluruh menu **Pemakaian Alat** di semua workspace perawat (Rawat Inap dan IGD), mengalihkan seluruh kebutuhan katalog & penarifan alat kesehatan ke **Master Obat / Alkes (Master Persediaan)** yang sudah berjalan, serta menghapus tabel dan kode backend terkait secara aman tanpa mengganggu modul Operasi, Farmasi, Discharge, maupun data tagihan historis.

---

## 3. Gambaran layar

### 3.1 Sidebar Master Data (Sebelum → Sesudah)

```text
SEBELUM                                   SESUDAH
┌──────────────────────────────────┐      ┌──────────────────────────────────┐
│ Master Data                      │      │ Master Data                      │
│ ├─ Tarif, Alat & Satuan          │      │ ├─ Tarif & Satuan                │
│ │  ├─ Kategori Tarif             │      │ │  ├─ Kategori Tarif             │
│ │  ├─ Tarif                      │      │ │  ├─ Tarif  (tanpa field alat)  │
│ │  ├─ Master Unit Cost           │      │ │  ├─ Master Unit Cost           │
│ │  ├─ Tarif Ambulans             │      │ │  ├─ Tarif Ambulans             │
│ │  ├─ Peran Jasa Medis           │      │ │  ├─ Peran Jasa Medis           │
│ │  ├─ Kesepakatan Tarif Jasa     │      │ │  ├─ Kesepakatan Tarif Jasa     │
│ │  ├─ [X] Alat Medis  (DIHAPUS)  │      │ │  ├─ Satuan                     │
│ │  ├─ Satuan                     │      │ │  └─ Konversi Satuan            │
│ │  └─ Konversi Satuan            │      │ └─ Farmasi & Persediaan          │
│ └─ Farmasi & Persediaan          │      │    ├─ Tipe Kategori              │
│    └─ Master Persediaan (Obat/   │      │    ├─ Kategori Obat              │
│       Barang Medis/Barang Umum)  │      │    ├─ Kategori Barang Medis      │
│                                  │      │    ├─ Kategori Barang Umum       │
│                                  │      │    └─ Master Persediaan (Obat /  │
│                                  │      │       Alkes & Barang Medis)      │
└──────────────────────────────────┘      └──────────────────────────────────┘
```

### 3.2 Workspace Perawat Rawat Inap (Sebelum → Sesudah)

```text
SEBELUM (7 menu kiri)                     SESUDAH (6 menu kiri)
┌────────────────────────────┐            ┌────────────────────────────┐
│ DOKUMENTASI ASUHAN         │            │ DOKUMENTASI ASUHAN         │
│  [1] Pengkajian Pasien     │            │  [1] Pengkajian Pasien     │
│  [2] Asuhan Keperawatan    │            │  [2] Asuhan Keperawatan    │
│      └─ Obat & Alkes (*)   │            │      └─ Obat & Alkes (*)   │
│  [3] Catatan Keperawatan   │            │  [3] Catatan Keperawatan   │
│  [4] Tindakan              │            │  [4] Tindakan              │
│  [5] Penunjang Medis       │            │  [5] Penunjang Medis       │
│  [X] Pemakaian Alat        │            │  [6] Pelayanan Bedah (IBS) │
│  [7] Pelayanan Bedah (IBS) │            │                            │
└────────────────────────────┘            └────────────────────────────┘
(*) Tab Obat & Alkes tetap ada (Resep, Resep Harian, Alat Kesehatan, Summary)
    karena memakai Master Obat / Alkes Farmasi (PhmDrugUsage).
```

### 3.3 Workspace Perawat IGD (Sebelum → Sesudah)

```text
SEBELUM (6 menu kiri)                     SESUDAH (5 menu kiri)
┌────────────────────────────┐            ┌────────────────────────────┐
│ PENGKAJIAN PASIEN IGD      │            │ PENGKAJIAN PASIEN IGD      │
│  [1] Asuhan Keperawatan    │            │  [1] Asuhan Keperawatan    │
│      └─ Nosokomial (**)    │            │      └─ Nosokomial (**)    │
│  [2] Tindakan              │            │  [2] Tindakan              │
│  [3] Penunjang Medis       │            │  [3] Penunjang Medis       │
│  [X] Pemakaian Alat        │            │  [4] Transfer Pasien       │
│  [5] Transfer Pasien       │            │  [5] Tagihan Pasien        │
│  [6] Tagihan Pasien        │            │                            │
└────────────────────────────┘            └────────────────────────────┘
(**) Dropdown nama alat pada tab Nosokomial diganti ke Master Obat / Alkes
     (/api/v1/health-services/master-data/drugs/options).
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | **Pengganti Master Alat Medis** | Pakai **Master Persediaan** (`/health-services/master-data/drug` — tabel `MstDrug` yang sudah mengelola obat & alkes/BMHP serta sudah dipakai Farmasi & Operasi), tanpa membuat menu master baru. Rute lama `/health-services/master-data/medical-equipments` di-redirect ke `/health-services/master-data/drug` di `next.config.js`. | Tambah label/alias menu menjadi `"Master Obat & Alkes"`, atau arahkan khusus ke `MstMedicalItem` (belum dipakai oleh Operasi & Billing saat ini). |
| 2 | **Cakupan tabel backend yang dihapus** | Hapus **ketiga tabel terkait sekaligus** beserta kolom FK-nya lewat 1 migration EF Core baru: (1) kolom `MstTariff.MedicalEquipmentId`, (2) `CliEquipmentUsageRevision`, (3) `CliEquipmentUsage`, (4) `MstMedicalEquipment`. Karena `CliEquipmentUsage` memiliki FK `Restrict` wajib ke `MstMedicalEquipment` dan menunya dihapus di semua workspace, tabel tersebut tidak lagi memiliki pemilik maupun penginput. | Hanya menghapus `MstMedicalEquipment` tidak bisa dilakukan tanpa melepas FK di `CliEquipmentUsage` dan `MstTariff` terlebih dahulu. Alternatif lain: biarkan tabel transaksi lama sebagai arsip read-only tanpa `MstMedicalEquipment` (lebih rumit dan meninggalkan tabel mati). |
| 3 | **Nasib tab `Asuhan Keperawatan → Obat & Alkes` di Rawat Inap** | **Tetap dipertahankan** (`OrderAlatKesehatanPanel` & `SummaryAlatKesehatanPanel`), karena tab tersebut memakai **Master Obat / Alkes Farmasi (`MstDrug` / `PhmDrugUsage`)**, bukan `MstMedicalEquipment`. Yang dihapus adalah menu kiri tersendiri **`Pemakaian Alat`** (`section: "equipment"`). | Ikut menghapus sub-tab `Alat Kesehatan` di bawah `Obat & Alkes` (tidak direkomendasikan karena itu jalur resmi pencatatan alkes Farmasi). |
| 4 | **Sumber dropdown alat di tab `Nosokomial` IGD** | Alihkan dari `getMedicalEquipmentOptions()` ke endpoint **Master Obat / Alkes** (`/api/v1/health-services/master-data/drugs/options`, mis. lewat helper `getDrugOptions`), dengan tetap mempertahankan daftar fallback alat klinis (`FALLBACK_DEVICE_OPTIONS`) jika kosong/403. | Ubah menjadi input teks bebas tanpa master. |
| 5 | **Label grup sidebar Master Data** | Ubah label grup `Tarif, Alat & Satuan` menjadi **`Tarif & Satuan`** (mempertahankan `key: "healthServicesMasterGroupTariffEquipment"` agar tidak merusak state sidebar tersimpan, dan memperbarui unit test `master-data-sidebar-grouping.test.mjs`). | Pertahankan label lama `"Tarif, Alat & Satuan"` meski item Alat Medis sudah hilang. |
| 6 | **Penanganan data historis Billing & Rekam Medis** | Di `BillingSourceTariffResolver`, ganti branch `EquipmentUsage` agar mengembalikan `NotBillable` (tanpa query tabel `CliEquipmentUsage`), dan di `PeriodicObservationSummaryService` kembalikan daftar kosong `[]` untuk `PeriodicObservationKind.EquipmentUsage` (tanpa menggeser angka enum). Dengan begitu invoice atau rekam medis lama tidak pernah crash. | Menghapus total konstanta `EQUIPMENT_USAGE` dan nilai enum `PeriodicObservationKind.EquipmentUsage` (berisiko error saat membaca baris fakta/invoice lama di DB). |
| 7 | **Enum `MstEquipmentRoundingRule`** | **Tetap dipertahankan** (jangan dihapus), karena dipakai kolom `MstTariff.ChargeRounding` untuk perhitungan tarif **sewa kamar operasi per jam** (`BillingSourceTariffResolver.cs:567`). Hanya `MstEquipmentChargeUnit` dan `CliEquipmentUsageStatus` yang dihapus. | Ganti nama enum menjadi `MstTariffRoundingRule` (butuh refactor lintas banyak file tarif & operasi, di luar kebutuhan utama). |
| 8 | **Eksekusi Migration Database (`DROP TABLE`)** | Pada fase implementasi, agent hanya **membuat file migration EF Core** dan memverifikasi `dotnet build`. **Eksekusi `dotnet ef database update` ke PostgreSQL (`QuilvianNewDevHamzah` / `QuilvianNewDevMaster`) menunggu persetujuan eksplisit terpisah** sesudah pemeriksaan jumlah baris data eksisting & backup bila diperlukan. | Langsung menjalankan `dotnet ef database update` ke database developer `QuilvianNewDevHamzah` setelah mendapat izin tertulis dari pemilik. |

---

## 5. Isi

| No | Bagian / Fitur | Perubahan | Sumber Layar / Endpoint | Izin |
| ---: | --- | --- | --- | --- |
| 1 | **Sidebar Master Data** | Hapus item `Alat Medis`; ubah label grup menjadi `Tarif & Satuan`; arahkan URL lama ke Master Persediaan | `/health-services/master-data/drug` (`GET /api/v1/health-services/master-data/drugs`) | `Drug:Read` (bawaan Master Persediaan) |
| 2 | **Editor Master Tarif** | Hapus isian `Jenis Alat Medis` (`medicalEquipmentId`); tarif Alkes tetap memakai isian `Obat` (`drugId`) | `/health-services/master-data/tariff` (`POST/PUT /api/v1/health-services/master-data/tariffs`) | `Tariff:Create`, `Tariff:Update` |
| 3 | **Workspace Perawat Rawat Inap** | Hapus menu `Pemakaian Alat` (`equipment`) dan `NursingEquipmentSection`; arahkan `?section=equipment` ke `nursing-care` tab `medication` | `/health-services/inpatient-management/episodes/[id]/nursing` | Tetap mengikuti izin ruang kerja keperawatan |
| 4 | **Workspace Perawat IGD** | Hapus menu `Pemakaian Alat` (`device-usage`) dan `EmergencyAssessmentDeviceUsageTab`; alihkan dropdown `Nosokomial` ke Master Obat / Alkes | `/health-services/emergency-installation-management/emergency-assessment/[token]` (`GET /api/v1/health-services/master-data/drugs/options`) | `Drug:Read` (fallback ke `FALLBACK_DEVICE_OPTIONS` bila 403) |
| 5 | **Backend Master Data & Clinical** | Hapus 2 controller, 2 service, 1 background worker, 3 model tabel, konfigurasi EF, `DbSet`, dan buat 1 migration EF Core baru | Endpoint dihapus (lihat rincian Swagger di Bagian 7) | Resource `MedicalEquipment` & `EquipmentUsage` otomatis tidak lagi terdaftar saat startup |
| 6 | **Backend Discharge, Billing & Rekam Medis** | Lepas ketergantungan ke `CliEquipmentUsage` & `MstMedicalEquipment` secara aman | `InpDischargeService`, `BillingSourceTariffResolver`, `BillingClinicalChargeBridgeService`, `PeriodicObservationSummaryService` | Tidak berubah |

### 5.1 Aturan Tampil & Redirect

| Kondisi | Yang Terjadi |
| --- | --- |
| Pengguna membuka bookmark lama `/health-services/master-data/medical-equipments` | Redirect `next.config.js` ke `/health-services/master-data/drug` (Master Persediaan — Obat / Alkes). |
| Pengguna membuka tautan lama Rawat Inap `?section=equipment` | `normalizeNursingWorkspaceRouteParams` mengarahkan ke `{ section: "nursing-care", tab: "medication" }` (tab Obat & Alkes). |
| Pengguna membuka workspace IGD dengan state/tab lama `device-usage` | Jatuh ke default `nursing-care` (Asuhan Keperawatan). |
| Perawat membuka tab `Nosokomial` IGD tanpa izin `Drug:Read` atau API kosong | Tetap menampilkan `FALLBACK_DEVICE_OPTIONS` tanpa error layar. |

---

## 6. File yang dibuat, diubah, dan dihapus

### 6.1 File baru

| Repository | File | Isi |
| --- | --- | --- |
| `NewQuilvianSystemBackend` | `Migrations/20261210060000_RemoveMedicalEquipmentAndUsageTables.cs` (+ `.Designer.cs`) | Migration EF Core baru untuk drop FK/index/kolom `MstTariff.MedicalEquipmentId` serta drop tabel `CliEquipmentUsageRevision`, `CliEquipmentUsage`, dan `MstMedicalEquipment` (beserta pembaruan `ApplicationDbContextModelSnapshot.cs`). |

### 6.2 File yang dihapus

#### Frontend (`QuilvianSystemFrontendDev`)
| File | Keterangan |
| --- | --- |
| `src/app/health-services/master-data/medical-equipments/page.jsx` | Halaman rute Master Alat Medis |
| `src/components/view/health-services/master-data/medical-equipment/medical-equipment-view.jsx` | Tampilan CRUD Master Alat Medis |
| `src/lib/services/health-services/master-data/medical-equipment.service.js` | Service API Master Alat Medis |
| `src/lib/services/health-services/clinical-management/equipment-usage.service.js` | Service API Pemakaian Alat (`equipment-usages`) |
| `src/components/view/health-services/inpatient-management/nursing-workspace/sections/equipment/nursing-equipment-section.jsx` | Layar Pemakaian Alat di workspace perawat Rawat Inap |
| `src/components/view/health-services/emergency-installation-management/emergency-assessment-view/components/emergency-assessment-device-usage-tab.jsx` | Layar Pemakaian Alat di workspace perawat IGD |

#### Backend (`NewQuilvianSystemBackend`)
| File | Keterangan |
| --- | --- |
| `Areas/HealthServices/MasterData/Controllers/MedicalEquipmentController.cs` | Controller 9 endpoint Master Alat Medis |
| `Areas/HealthServices/MasterData/Services/MedicalEquipmentService.cs` | Service Master Alat Medis |
| `Areas/HealthServices/MasterData/DTOs/MedicalEquipmentDtos.cs` | DTO Master Alat Medis |
| `Areas/HealthServices/MasterData/Models/MstMedicalEquipment.cs` | Model tabel `MstMedicalEquipment` |
| `Areas/HealthServices/MasterData/Enums/MstEquipmentChargeUnit.cs` | Enum satuan tagih alat (tidak dipakai modul lain) |
| `Repositories/Configurations/HealthServices/MasterData/MstMedicalEquipmentConfiguration.cs` | Konfigurasi EF `MstMedicalEquipment` |
| `Areas/HealthServices/ClinicalManagement/Controllers/EquipmentUsageController.cs` | Controller 5 endpoint Pemakaian Alat |
| `Areas/HealthServices/ClinicalManagement/Services/CliEquipmentUsageService.cs` | Service Pemakaian Alat |
| `Areas/HealthServices/ClinicalManagement/Services/CliEquipmentUsageWorker.cs` | Background worker repair departure/billing pemakaian alat |
| `Areas/HealthServices/ClinicalManagement/DTOs/EquipmentUsageDtos.cs` | DTO Pemakaian Alat |
| `Areas/HealthServices/ClinicalManagement/Models/CliEquipmentUsage.cs` | Model tabel `CliEquipmentUsage` |
| `Areas/HealthServices/ClinicalManagement/Models/CliEquipmentUsageRevision.cs` | Model tabel `CliEquipmentUsageRevision` |
| `Areas/HealthServices/ClinicalManagement/Enums/CliEquipmentUsageStatus.cs` | Enum status Pemakaian Alat |
| `Repositories/Configurations/HealthServices/ClinicalManagement/CliEquipmentUsageConfigurations.cs` | Konfigurasi EF `CliEquipmentUsage` & `CliEquipmentUsageRevision` |

> **Catatan keamanan:** `Areas/HealthServices/MasterData/Enums/MstEquipmentRoundingRule.cs` **TIDAK dihapus** karena dipakai oleh `MstTariff.ChargeRounding` untuk tarif sewa kamar operasi per jam.

### 6.3 File yang diubah

#### Frontend (`QuilvianSystemFrontendDev`)
| File | Perubahan |
| --- | --- |
| `next.config.js` | Tambah redirect `/health-services/master-data/medical-equipments` → `/health-services/master-data/drug`. |
| `src/utils/menu-sidebar/menu-items.jsx` | Hapus item `Alat Medis` (`healthServicesMedicalEquipment`); ubah label grup `Tarif, Alat & Satuan` → `Tarif & Satuan`. |
| `src/lib/constants/health-services/master-data/tariff-constants.jsx` | Hapus field `medicalEquipmentId` dari default state & daftar field form tarif. |
| `src/utils/health-services/master-data/tariff-utils.jsx` | Hapus pemetaan `medicalEquipmentId` pada `mapTariffToForm` dan `buildTariffPayload`. |
| `src/lib/hooks/health-services/master-data/tarif-editor/use-master-data-tariff-editor.jsx` | Hapus opsi stub `medicalEquipmentId`. |
| `src/lib/constants/health-services/inpatient-management/inpatient-nursing-constants.js` | Hapus section `equipment` (`Pemakaian Alat`); alihkan `?section=equipment` ke `{ section: "nursing-care", tab: "medication" }` pada `normalizeNursingWorkspaceRouteParams`. |
| `src/components/view/health-services/inpatient-management/nursing-workspace/nursing-workspace-view.jsx` | Hapus ikon `equipment` (`FaTools`) dari peta ikon navigasi. |
| `src/components/view/health-services/inpatient-management/nursing-workspace/components/nursing-workspace-sections.jsx` | Hapus import `NursingEquipmentSection` dan `case "equipment":`. |
| `src/components/view/health-services/inpatient-management/inpatient-episode-detail-view.jsx` | Rapikan teks ringkasan kepergian pasien agar tidak menyebut penutupan pemakaian alat jika tidak lagi digunakan (opsional, tetap aman bila `equipmentNote` kosong). |
| `src/utils/health-services/inpatient-management/inpatient-billing-status-utils.js` | Sesuaikan `formatDepartureSummary` (tetap aman untuk `runningEquipmentUsageClosedCount = 0`). |
| `src/lib/constants/health-services/emergency-installation-management/emergency-assessment-constant.jsx` | Hapus item `device-usage` (`Pemakaian Alat`) dari `EMERGENCY_ASSESSMENT_NAV_ITEMS`. |
| `src/components/view/health-services/emergency-installation-management/emergency-assessment-view/emergency-assessment-detail-view.jsx` | Hapus import `EmergencyAssessmentDeviceUsageTab`, ikon `"device-usage"`, dan `case "device-usage":`. |
| `src/components/view/health-services/emergency-installation-management/emergency-assessment-view/components/emergency-assessment-nosocomial-tab.jsx` | Ganti `getMedicalEquipmentOptions` ke endpoint Master Obat / Alkes (`/v1/health-services/master-data/drugs/options`), pertahankan `FALLBACK_DEVICE_OPTIONS`. |
| `tests/unit/master-data-sidebar-grouping.test.mjs` | Perbarui ekspektasi grup `Tarif & Satuan` (tanpa `/medical-equipments`), total leaf item, dan contoh tes `requiredPermission` (pakai item lain yang ber-`requiredPermission`, mis. `UnitCostTariff` atau `MedicalItemCategory`). |
| `tests/unit/inpatient-nursing-workspace-v2.test.mjs` | Perbarui jumlah menu navigasi keperawatan dari 7 → 6 (tanpa `equipment`). |
| `tests/unit/inpatient-transfer-billing-relocation.test.mjs` | Perbarui assertion jumlah menu aktif keperawatan dari 7 → 6. |
| `tests/unit/inpatient-nursing-finishing-roadmap.test.mjs` | Perbarui / hapus test `FE-RWI-187` & `FE-RWI-188` yang memeriksa `medical-equipment-view.jsx`, `nursing-equipment-section.jsx`, dan `medicalEquipmentId`, lalu tambahkan assertion bahwa menu `equipment` & `medical-equipments` telah dihilangkan. |
| `tests/unit/inpatient-nursing-transfer-and-unavailable.test.mjs` | Perbarui test `FE-RWI-090 AC-3` & `AC-4` agar tidak lagi mewajibkan `case "equipment":` di `nursing-workspace-sections.jsx`. |

#### Backend (`NewQuilvianSystemBackend`)
| File | Perubahan |
| --- | --- |
| `Program.cs` | Hapus `AddScoped<MedicalEquipmentService>()`, `AddScoped<CliEquipmentUsageService>()`, dan `AddHostedService<CliEquipmentUsageWorker>()`. |
| `Repositories/ApplicationDbContext.cs` | Hapus `DbSet<CliEquipmentUsage>`, `DbSet<CliEquipmentUsageRevision>`, dan `DbSet<MstMedicalEquipment>`. |
| `Repositories/Configurations/HealthServices/MstTariffConfiguration.cs` | Hapus konfigurasi FK `HasOne(x => x.MedicalEquipment)` dan `HasIndex(x => x.MedicalEquipmentId)`. |
| `Areas/HealthServices/MasterData/Models/MstTariff.cs` | Hapus properti `MedicalEquipmentId` dan navigasi `MedicalEquipment`. |
| `Areas/HealthServices/MasterData/DTOs/TariffDtos.cs` | Hapus `MedicalEquipmentId`, `MedicalEquipmentCode`, `MedicalEquipmentName` dari request/response DTO. |
| `Areas/HealthServices/MasterData/Controllers/TariffController.cs` | Hapus `.Include(x => x.MedicalEquipment)`, validasi `MstMedicalEquipment`, pemetaan `MedicalEquipmentId/Code/Name`, dan metadata field `medicalEquipmentId`. |
| `Areas/HealthServices/InPatientManagement/Services/InpDischargeService.BedManagement.cs` | Hapus blok pemanggilan `CliEquipmentUsageService.CloseRunningForDepartureAsync`. |
| `Areas/HealthServices/InPatientManagement/Services/InpDischargeService.Departure.cs` | Hapus pengecekan `CliEquipmentUsage` Running terhadap `departedAt`. |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingSourceTariffResolver.cs` | Ganti `ResolveEquipmentUsageAsync` agar tidak meng-query `CliEquipmentUsage`/`MstMedicalEquipment` (kembalikan `BillingTariffResolution.NotBillable` untuk fakta historis `EQUIPMENT_USAGE`). |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingClinicalChargeBridgeService.cs` | Hapus method `GetEquipmentChargeStateAsync` (hanya dipakai `CliEquipmentUsageService`); jaga konstanta historis `EquipmentUsage` agar aman. |
| `Areas/HealthServices/MedicalRecordManagement/Services/PeriodicObservationSummaryService.cs` | Ganti `case PeriodicObservationKind.EquipmentUsage:` agar mengembalikan `[]` tanpa menyentuh `_dbContext.CliEquipmentUsages` / `MstMedicalEquipments`. |

---

## 7. Urutan pengerjaan

### Fase 1 — Backend: Lepas Ketergantungan & Hapus Modul + Tabel (Kode + File Migration)
1. Bersihkan ketergantungan di `InpDischargeService` (BedManagement & Departure), `BillingSourceTariffResolver`, `BillingClinicalChargeBridgeService`, `PeriodicObservationSummaryService`, dan `TariffController` / `TariffDtos` / `MstTariff` / `MstTariffConfiguration`.
2. Hapus controller, service, worker, DTO, model, enum (`MstEquipmentChargeUnit`, `CliEquipmentUsageStatus`), konfigurasi EF, `DbSet`, dan registrasi DI di `Program.cs` (dengan tetap menjaga `MstEquipmentRoundingRule`).
3. Buat migration EF Core baru (`dotnet ef migrations add RemoveMedicalEquipmentAndUsageTables`) dan pastikan hanya menyentuh 3 tabel + 1 kolom FK yang dimaksud.
4. Verifikasi `dotnet build QuilvianSystemBackend.csproj` lulus 0 error (tanpa menjalankan `database update` sebelum otorisasi DB).

#### Endpoint yang Dihapus (Bergaya Swagger)

##### Health Services / Master Data / Medical Equipment
Base URL: `api/v1/health-services/master-data/medical-equipments` *(seluruhnya dihapus — digantikan oleh grup `Health Services / Master Data / Drug` di `api/v1/health-services/master-data/drugs`)*

| Method | Path | Kegunaan Sebelumnya | Hak Akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Konfigurasi filter & enum alat medis | `MedicalEquipment:Read` |
| `GET` | `/summary` | Ringkasan jumlah alat medis | `MedicalEquipment:Read` |
| `GET` | `/options` | Pilihan alat aktif | `MedicalEquipment:Read` |
| `GET` | `/` | Daftar berhalaman alat medis | `MedicalEquipment:Read` |
| `GET` | `/{id}` | Detail alat medis | `MedicalEquipment:Read` |
| `POST` | `/` | Tambah alat medis | `MedicalEquipment:Create` |
| `PUT` | `/{id}` | Ubah alat medis | `MedicalEquipment:Update` |
| `PATCH` | `/{id}/status` | Aktif/nonaktif alat medis | `MedicalEquipment:Update` |
| `DELETE` | `/{id}` | Hapus lunak alat medis | `MedicalEquipment:Delete` |

##### Health Services / Clinical Management / Equipment Usage
Base URL: `api/v1/health-services/clinical-management/equipment-usages` *(seluruhnya dihapus — pencatatan alkes bangsal memakai grup Farmasi `DrugUsage`)*

| Method | Path | Kegunaan Sebelumnya | Hak Akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar pemakaian alat per episode | `EquipmentUsage:Read` |
| `POST` | `/` | Mulai pemakaian alat | `EquipmentUsage:Create` |
| `PATCH` / `POST` | `/{id}/finish` | Selesaikan pemakaian alat | `EquipmentUsage:Update` |
| `PATCH` / `POST` | `/{id}/cancel` | Batalkan pemakaian alat | `EquipmentUsage:Cancel` |
| `PUT` | `/{id}/time-correction` | Koreksi waktu pemakaian alat | `EquipmentUsage:Correct` |

#### Endpoint Pengganti yang Dipakai (Sudah Ada)

##### Health Services / Master Data / Drug
Base URL: `api/v1/health-services/master-data/drugs`

| Method | Path | Kegunaan | Hak Akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar Master Persediaan (Obat / Alkes & Barang Medis) | `Drug:Read` |
| `GET` | `/options` | Pilihan aktif Obat / Alkes (dipakai Master Tarif, Operasi, & dropdown Nosokomial IGD) | `Drug:Read` |

### Fase 2 — Frontend: Hapus Master Alat Medis & Perbarui Master Tarif
1. Hapus `page.jsx`, `medical-equipment-view.jsx`, `medical-equipment.service.js`, dan `equipment-usage.service.js`.
2. Hapus menu `Alat Medis` di `menu-items.jsx`, ubah label grup menjadi `Tarif & Satuan`, dan tambah redirect `/health-services/master-data/medical-equipments` → `/health-services/master-data/drug` di `next.config.js`.
3. Hapus field `medicalEquipmentId` di `tariff-constants.jsx`, `tariff-utils.jsx`, dan `use-master-data-tariff-editor.jsx`.

### Fase 3 — Frontend: Hilangkan Menu Pemakaian Alat di Semua Workspace Perawat
1. **Rawat Inap**: Hapus section `equipment` di `inpatient-nursing-constants.js` (alihkan `?section=equipment` → `nursing-care` tab `medication`), hapus referensi di `nursing-workspace-view.jsx` & `nursing-workspace-sections.jsx`, dan hapus `nursing-equipment-section.jsx`.
2. **IGD**: Hapus item `device-usage` di `emergency-assessment-constant.jsx`, hapus referensi di `emergency-assessment-detail-view.jsx`, hapus `emergency-assessment-device-usage-tab.jsx`, dan alihkan dropdown `emergency-assessment-nosocomial-tab.jsx` ke `/v1/health-services/master-data/drugs/options`.

### Fase 4 — Penyesuaian Unit Test & Verifikasi Menyeluruh
1. Sesuaikan 5 berkas unit test frontend yang terdampak (daftar di Bagian 6.3).
2. Jalankan `dotnet build` (backend), ESLint, pemeriksa CSS, unit test penuh, `npm run build`, dan uji browser headed (desktop & ponsel 390 px).

### Fase 5 — Eksekusi Database Migration *(Gerbang Otorisasi Terpisah)*
1. Inspeksi read-only jumlah baris pada `MstMedicalEquipment`, `CliEquipmentUsage`, `CliEquipmentUsageRevision`, dan `MstTariff` (`WHERE "MedicalEquipmentId" IS NOT NULL`) di database target.
2. Setelah pemilik memberikan persetujuan eksplisit, jalankan `dotnet ef database update` (dimulai dari `QuilvianNewDevHamzah`).

---

## 8. Testing

| No | Pemeriksaan | Hasil yang Diharapkan |
| ---: | --- | --- |
| 1 | `dotnet build QuilvianSystemBackend.csproj` | Sukses, 0 error, tidak ada referensi tertinggal ke `MstMedicalEquipment` / `CliEquipmentUsage`. |
| 2 | Audit grep seluruh repo (`git grep`) | Tidak ada import/referensi mati ke `medical-equipment.service`, `equipment-usage.service`, `NursingEquipmentSection`, atau `EmergencyAssessmentDeviceUsageTab`. |
| 3 | ESLint file berubah & pemeriksa CSS | 0 error baru. |
| 4 | Unit test penuh frontend (`tests/unit/*.test.mjs`) | Seluruh unit test lulus (termasuk 5 test yang diperbarui). |
| 5 | `npm run build` | Build produksi Next.js sukses tanpa error route/import. |
| 6 | Uji browser (headed) — Master Data & Tarif | Menu `Alat Medis` hilang dari sidebar; akses `/health-services/master-data/medical-equipments` redirect ke `/health-services/master-data/drug`; form Tambah/Ubah Master Tarif bersih dari `Jenis Alat Medis` dan tetap bisa menyimpan tarif Obat/Tindakan/Operasi. |
| 7 | Uji browser (headed) — Workspace Perawat Rawat Inap & IGD | Menu `Pemakaian Alat` tidak tampil di Rawat Inap (sisa 6 menu) dan IGD (sisa 5 menu); tab `Asuhan Keperawatan → Obat & Alkes` Rawat Inap tetap normal; dropdown alat di `Nosokomial` IGD memuat data dari Master Obat / Alkes; akses URL lama `?section=equipment` otomatis pindah ke tab `Obat & Alkes`. |
| 8 | Lebar ponsel 390 px | Tidak ada scroll horizontal pada navigasi Rawat Inap, IGD, dan Master Tarif. |
| 9 | Regresi komponen bersama | Tarif sewa kamar operasi per jam (`ChargeRounding`), pencatatan material Operasi (`OprMaterialUsage`), dan proses keluar pasien Rawat Inap (`Discharge`) tetap berjalan normal. |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| **Menghapus Manajemen Aset Medis (Corporate)** | Modul `/corporate/asset-management` mengelola inventaris aset fisik bernomor seri, kalibrasi, dan depresiasi (bukan `MstMedicalEquipment`). |
| **Menghapus Master Mesin HD (Hemodialisa)** | Mesin Hemodialisa (`/health-services/hemodialysis-management/master-data/machines`) adalah master jadwal & isolasi mesin dialisis terpisah. |
| **Menghapus tab `Asuhan Keperawatan → Obat & Alkes`** | Tab tersebut sudah memakai Master Obat / Alkes Farmasi (`MstDrug` / `PhmDrugUsage`), sesuai arah penggantian yang diminta. |
| **Migrasi Master Operasi dari `MstDrug` ke `MstMedicalItem`** | Modul Operasi dan Billing sudah stabil memakai `MstDrug`; perubahan sumber tabel Operasi dibahas terpisah bila dibutuhkan. |
| **Eksekusi `DROP TABLE` pada database produksi/tim tanpa izin terpisah** | Memerlukan verifikasi data eksisting dan persetujuan operasi database secara eksplisit sebelum dijalankan. |

---

## 10. Hasil implementasi (10 Desember 2026)

Seluruh lima fase (Fase 1 s.d. Fase 5) telah dikerjakan dan diverifikasi pada branch frontend `HamzahV2` serta branch backend `MHamzah`.

### 10.1 Ringkasan Perubahan Kode & Migrasi

| Area | Ringkasan |
| --- | --- |
| **Backend (`NewQuilvianSystemBackend`)** | 14 file dihapus (`MedicalEquipment*`, `CliEquipmentUsage*`, `MstEquipmentChargeUnit`), 12 file aplikasi diubah (`Program.cs`, `ApplicationDbContext.cs`, `MstTariff*`, `TariffController`, `TariffDtos`, `InpDischargeService`, `BillingSourceTariffResolver`, `BillingClinicalChargeBridgeService`, `PeriodicObservationSummaryService`, komentar XML `MstEquipmentRoundingRule`), 1 migrasi baru `Migrations/20261210060000_RemoveMedicalEquipmentAndUsageTables.cs` (+ `.Designer.cs`), dan `Migrations/ApplicationDbContextModelSnapshot.cs` diperbarui (344 baris dihapus). `MstEquipmentRoundingRule` tetap dipertahankan untuk tarif sewa kamar operasi. |
| **Frontend (`QuilvianSystemFrontendDev`)** | 6 file dihapus (`medical-equipments/page.jsx`, `medical-equipment-view.jsx`, `medical-equipment.service.js`, `equipment-usage.service.js`, `nursing-equipment-section.jsx`, `emergency-assessment-device-usage-tab.jsx`), 11 file aplikasi diubah (`next.config.js`, `menu-items.jsx`, `tariff-constants.jsx`, `tariff-utils.jsx`, `use-master-data-tariff-editor.jsx`, `inpatient-nursing-constants.js`, `nursing-workspace-view.jsx`, `nursing-workspace-sections.jsx`, `emergency-assessment-constant.jsx`, `emergency-assessment-detail-view.jsx`, `emergency-assessment-nosocomial-tab.jsx`), dan 5 file unit test diperbarui. |
| **Catatan Penyesuaian Minor** | `inpatient-episode-detail-view.jsx` dan `inpatient-billing-status-utils.js` (yang sebelumnya bertanda opsional pada Bagian 6.3) tidak diubah karena `describeDepartureResult` sudah otomatis mengosongkan `equipmentNote` saat `runningEquipmentUsageClosedCount = 0` sehingga kompatibilitas uji unit kepulangan pasien tetap terjaga. |

### 10.2 Bukti Verifikasi Teknis

| No | Pemeriksaan | Hasil | Bukti |
| ---: | --- | --- | --- |
| 1 | **Build Backend + Migrasi & Snapshot** | **LULUS (0 Error)** | `dotnet build QuilvianSystemBackend.csproj` bersama `ApplicationDbContextModelSnapshot.cs` dan `20261210060000_RemoveMedicalEquipmentAndUsageTables.Designer.cs` lulus (`0 Error(s)`, `631 Warning(s)` bawaan). |
| 2 | **Sinkronisasi Model EF Core** | **LULUS (0 Drift)** | `dotnet ef migrations has-pending-model-changes --no-build` → `No changes have been made to the model since the last migration.` |
| 3 | **Kepatuhan QBE (`Invoke-QbeConformanceCheck.ps1 -Mode Strict`)** | **LULUS (PASS)** | 12 file backend diubah diperiksa: `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`. |
| 4 | **Audit Referensi Yatim (`git grep`)** | **LULUS (0 Temuan)** | 0 referensi tersisa ke `MstMedicalEquipment`, `CliEquipmentUsage`, `MedicalEquipmentId`, `MstEquipmentChargeUnit`, `medical-equipment.service`, `equipment-usage.service`, `NursingEquipmentSection`, `EmergencyAssessmentDeviceUsageTab`, `getMedicalEquipmentOptions` pada `src/`, `Areas/`, `Repositories/`, dan `Program.cs`. |
| 5 | **ESLint & Pemeriksa CSS Frontend** | **LULUS (0 Error Baru)** | ESLint 11 file berubah: `0 errors` (3 warning bawaan pada baris tidak disentuh). `check-css-usage.mjs` pada 4 file JSX berubah: `0 temuan baru` (1 temuan bawaan di `emergency-assessment-detail-view.jsx:458`). |
| 6 | **Unit Test Frontend Penuh vs Baseline `HEAD`** | **LULUS (0 Regresi)** | 5 berkas unit test terdampak diperbarui (`master-data-sidebar-grouping`: 5/5 PASS; `inpatient-nursing-workspace-v2`: 6/6 PASS; `inpatient-transfer-billing-relocation`: 8/8 PASS; `inpatient-nursing-transfer-and-unavailable`: 5/5 PASS; `inpatient-nursing-finishing-roadmap`: `FE-RWI-187` & `FE-RWI-188` PASS). Total suite: `6345 tests, 6180 pass, 165 fail` vs baseline `HEAD` (`5914 pass, 248 fail`) — 0 regresi nyata. |
| 7 | **Build Produksi Frontend (`npm run build`)** | **LULUS (Exit 0)** | `✓ Compiled successfully`, `1013/1013` halaman statis & artefak standalone terbentuk bersih. |
| 8 | **Uji Live Browser Chrome Headed (`mam-1210-01-verifikasi.mjs`)** | **7/7 PASS (0 FAIL)** | `T01` Sidebar Master Data tanpa `Alat Medis` & ada `Master Persediaan` (PASS); `T02` redirect `/medical-equipments` → `/drug` (PASS); `T03` form Master Tarif tanpa `Jenis Alat Medis` & memuat `Obat / Alkes` + 3 field operasi (PASS); `T04` Workspace Perawat Rawat Inap 6 menu tanpa `Pemakaian Alat` + tab `Obat & Alkes` normal (PASS); `T05` URL lama `?section=equipment&tab=order` menampilkan panel `Obat & Alkes` (PASS); `T06` Workspace Perawat IGD 5 menu tanpa `Pemakaian Alat` + tab `Nosokomial` memanggil `drugs/options` tanpa memanggil endpoint lama (PASS); `T07` responsif 390 px `scrollWidth=375, clientWidth=375` (PASS). 0 error 5xx, 0 `pageerror`, 0 kebocoran pesan Axios. |
| 9 | **Eksekusi Migrasi DB Developer (`QuilvianNewDevHamzah`)** | **LULUS (Applied)** | Audit sebelum: `MstMedicalEquipment` 10 baris, `CliEquipmentUsage` 0 baris, `CliEquipmentUsageRevision` 0 baris, `MstTariff.MedicalEquipmentId IS NOT NULL` 10 baris, `CliClinicalMilestoneFact` (`EQUIPMENT_USAGE`) 2 baris. Eksekusi `dotnet ef database update --no-build` pada `QuilvianNewDevHamzah` (bukan `QuilvianNewDevMaster`) sukses (`Done.`). Audit sesudah: 0 tabel sisa, 0 kolom `MedicalEquipmentId` sisa, migrasi `20261210060000_RemoveMedicalEquipmentAndUsageTables` tercatat di `__EFMigrationsHistory`, `MstTariff` 351.804 baris utuh, dan 2 fakta historis `EQUIPMENT_USAGE` utuh. |
| 10 | **Smoke-Test Runtime Binary Backend Baru pada DB Termigrasi** | **LULUS** | Binary baru dijalankan pada port sementara `5199`: startup bersih (`Permission registry valid. 2797 identitas kanonik dari 2797 kemampuan terdaftar`), `GET /api/v1/health-services/master-data/tariffs?pageSize=2` → `200 OK` tanpa properti `medicalEquipment*`, `GET /tariffs/filters/metadata` → `200 OK` tanpa `medicalEquipment*`, `GET /drugs/options?onlyActive=true&pageSize=5` → `200 OK` (5 item), `GET /medical-equipments` → `404`, `GET /equipment-usages` → `404`. |

### 10.3 Tindak Lanjut Operasional

- **Restart layanan lokal**: Server backend lokal yang sudah berjalan sebelum implementasi (`PID 12532` pada port `7184`/`5107`) masih menjalankan binary lama, sehingga perlu di-restart dari build terbaru agar cocok dengan skema `QuilvianNewDevHamzah` yang sudah termigrasi. Jalankan kembali `npm run dev` pada port `3000` bila ingin melanjutkan pengembangan frontend.
- **Database tim (`QuilvianNewDevMaster`)**: Belum disentuh; migrasi `20261210060000_RemoveMedicalEquipmentAndUsageTables` siap diterapkan ke `QuilvianNewDevMaster` hanya setelah review PR dan persetujuan tim.
- **Git**: Tidak ada `git commit`/`push`/`merge` otomatis; seluruh perubahan tetap berada di working tree masing-masing repository untuk ditinjau pemilik.

