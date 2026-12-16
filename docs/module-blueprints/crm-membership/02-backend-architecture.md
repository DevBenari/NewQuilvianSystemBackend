# CRM Membership — Arsitektur Backend

| Field | Nilai |
|---|---|
| Blueprint ID | `crm-membership` |
| Revision | `1` |
| Status | `approved` (Yoga Aji Pratama, 2026-10-13, `CRM-DEC-030`) |
| Owner | Yoga Aji Pratama (product/domain) |
| Masukan | `00-interview-decisions.md` (`CRM-DEC-001` s.d. `CRM-DEC-028`), `01-existing-capability-map.md` revision 1 + impact scan, `02-requirement-completeness-assessment.md` revisi 1a, `03-domain-architecture.md` revision 1 (`DOMAIN_ARCHITECTURE_PARTIAL`) |
| Backend SHA desain | `1aecf642` |
| Applicability | `TOUCHED LEGACY` untuk `MstPatientMembership`, `MstMembershipTier`, `PatientMembershipController`, `MstPatient`. `NEW CODE` untuk service, history, dan hosted service baru |
| Slice | S1a, S1b, S3, S4 (kontrak manfaat), S5. S2 (iuran) hanya titik sambung, menunggu `DEC-CRM-001` |
| Revisi 1b | 2026-12-03, **`approved`** oleh Yoga Aji Pratama, 2026-12-03 (`CRM-DEC-053`), termasuk `CRM-ASM-003`, `CRM-ASM-004`, `CRM-DEC-051`, `052`. Menambah bagian 11–20 di akhir dokumen: Rekap Iuran Membership (`S6`), serta sisi CRM dari `S2a`/`S2b`/`S2c`. Masukan: `CRM-DEC-034` s.d. `050`, `CRM-ASM-001`/`002`, capability map pass 5 (`CRM-CAP-017` s.d. `033`), gerbang revisi 1b, arsitektur domain revisi 1b. Backend SHA `06e5707c`. Bagian 1–10 di atas tetap revision 1 `approved` |

## 1. Bounded Context dan Ownership

| Context | Aggregate root | Batas transaksi | Rollback |
|---|---|---|---|
| `BC-MBR` Patient Membership | `MstPatientMembership` (diperluas) | Satu perintah bisnis = satu transaksi database, di bawah kunci per pasien (`pg_advisory_xact_lock` atas `PatientId`, mengikuti pola `OutpatientQueueNumberAllocator`). Dalam satu transaksi: ubah status satu atau dua membership, tulis riwayat, perbarui proyeksi di `MstPatient` | Bila salah satu langkah gagal, seluruhnya batal. Nomor member yang sudah dialokasikan boleh hangus (perilaku `NumberSeriesAllocator`, `DEC-PLT-008`) |

Invariant yang dijaga service: `INV-01` s.d. `INV-11` (`03-domain-architecture.md` bagian E).
Tiga invariant per pasien (`INV-01` s.d. `INV-03`) juga dijaga index unik bersyarat di database,
sehingga dua petugas yang menyimpan bersamaan tidak akan lolos keduanya.

## 2. Tabel Kepemilikan Data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Pasien dan No. RM | Patient Management (`MstPatient`) | Ya | Tidak |
| Tingkat membership, persen diskon, nominal iuran | Administrator / Master Data (`MstMembershipTier`) | Ya | Tidak, diperluas satu kolom iuran |
| Membership per pasien | Patient Management (`MstPatientMembership`) | Ya, **pemilik** | Tidak, diperluas (`CRM-DEC-017`) |
| Riwayat status membership | Patient Management | Ya, **pemilik** | Ya, baru (`PatMembershipStatusHistory`) karena belum ada jejak status sama sekali |
| Proyeksi status member di pasien (`IsMember`, `DefaultMembershipTierId`, `ActivePatientMembershipId`) | Patient Management | Ya, ditulis modul ini | Tidak |
| Kunjungan dan snapshot tingkat | Registration (`RegPatientEncounter`, `RegQueue`) | Ya, dibaca dan diusulkan diperluas (`AG-01`) | Tidak |
| Klasifikasi antrean RJ | Registration (`OutpatientQueueClassificationService`) | Ya, diselaraskan sebagai konsumen (`AG-03`) | Tidak |
| Tagihan, diskon terapan, pelunasan, refund | Billing (`BilInvoice`, `BilDiscountApplication`) | Ya, lewat kontrak | Tidak. Penerapan diskon dan tagihan iuran adalah amendment billing |
| Nomor seri | Platform Number Series (`NumNumberSeries`) | Ya | Tidak |
| Izin akses | Platform Authorization (`SysAccessPolicies`) | Ya | Tidak |

## 3. Class Diagram

### 3.1 Data membership

```mermaid
classDiagram
    class MstPatient {
        +Guid Id
        +string MedicalRecordNumber
        +bool IsMember
        +Guid? DefaultMembershipTierId
        +Guid? ActivePatientMembershipId
    }
    class MstMembershipTier {
        +Guid Id
        +MembershipTierType TierType
        +int PriorityLevel
        +int ValidityMonths
        +decimal AnnualFeeAmount
        +decimal ConsultationDiscountPercent
    }
    class MstPatientMembership {
        +Guid Id
        +Guid PatientId
        +Guid MembershipTierId
        +string MemberNumber
        +MembershipStatus MembershipStatus
        +MembershipRegistrationType RegistrationType
        +DateTime? PeriodStartDate
        +DateTime? ExpiredDate
        +DateTimeOffset? PaymentDueAt
        +Guid? PreviousPatientMembershipId
        +Guid RowVersion
    }
    class PatMembershipStatusHistory {
        +Guid Id
        +Guid PatientMembershipId
        +MembershipStatus? FromStatus
        +MembershipStatus ToStatus
        +string ActionCode
        +MembershipChangeSource Source
        +DateTimeOffset OccurredAt
    }
    MstPatient "1" --> "0..*" MstPatientMembership : memiliki
    MstMembershipTier "1" --> "0..*" MstPatientMembership : menentukan tingkat
    MstPatientMembership "1" --> "1..*" PatMembershipStatusHistory : jejak status
    MstPatientMembership "0..1" --> "0..1" MstPatientMembership : menggantikan
```

### 3.2 Service, controller, dan konsumen

```mermaid
classDiagram
    class PatientMembershipController {
        +RegisterAsync()
        +RenewAsync()
        +UpgradeAsync()
        +CancelAsync()
        +VerifyAsync()
        +UpdateNotesAsync()
        +LookupPatientsAsync()
    }
    class PatientMembershipService {
        +RegisterAsync()
        +CancelAsync()
        +VerifyLegacyAsync()
        +ConfirmFeePaidAsync()
    }
    class PatientMembershipStatusResolver {
        +GetActiveAsync(patientId, dateWib)
        +SyncPatientProjectionAsync(patientId)
    }
    class PatientMembershipLifecycleHostedService {
        +ExpireDue()
        +StartScheduled()
        +CancelUnpaid()
    }
    class OutpatientQueueClassificationService
    class NumberSeriesAllocator
    PatientMembershipController --> PatientMembershipService
    PatientMembershipController --> PatientMembershipStatusResolver
    PatientMembershipService --> NumberSeriesAllocator : nomor member
    PatientMembershipService --> PatientMembershipStatusResolver : proyeksi
    PatientMembershipLifecycleHostedService --> PatientMembershipService
    OutpatientQueueClassificationService --> PatientMembershipStatusResolver : konsumen (AG-03)
```

## 4. Penjelasan Setiap Class

### 4.1 `MstPatientMembership`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatientMembership.cs` |
| Kategori | Transaksi berbentuk master (nama `Mst*` adalah warisan, lihat bagian 5 utang teknis) |
| Tanggung jawab utama | Menyimpan satu periode membership berbayar milik satu pasien, dari pendaftaran sampai berakhir. Upgrade dan perpanjangan membuat baris baru, tidak menimpa baris lama |
| Field penting | `PatientId`, `MembershipTierId`, `MemberNumber`, `MembershipStatus`, `RegistrationType`, `JoinDate` (tanggal daftar), `PeriodStartDate`, `ExpiredDate` (tanggal akhir periode, inklusif), `PaymentDueAt`, `FeeAmountSnapshot`, `PreviousPatientMembershipId`, `CancellationCategory`, `CancellationReason`, `FeeChargeReferenceId`, `RowVersion` |
| Relasi | Milik `MstPatient`. Menunjuk `MstMembershipTier`. Menunjuk membership yang digantikan. Punya banyak `PatMembershipStatusHistory` |
| Pemakaian dalam alur | Dibuat petugas CRM saat mendaftarkan, memperpanjang, atau upgrade. Statusnya diubah oleh pelunasan iuran, proses terjadwal, dan pembatalan |
| Catatan desain | Kolom `IsActive` dan `IsPrimary` dipertahankan sebagai **proyeksi kompatibilitas** (diisi `true` hanya saat status Aktif), karena dibaca kode lama seperti `KioskPatientLookupService`. Kolom `PointBalance`, `TotalSpendAmount`, `IsAutoCreated`, `IsCreatedFrom*`, `LastUpgradeDate`, `LastDowngradeDate`, dan `UpgradeDowngradeReason` dibiarkan tanpa aturan baru dan tidak tampil di formulir. Pasien, tingkat, dan periode tidak boleh diubah setelah Aktif/Terjadwal (`INV-04`) |
| Ekuivalen model lama | Model yang sama |

### 4.2 `MstMembershipTier`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Administrator/MasterData/Models/MstMembershipTier.cs` |
| Kategori | Master |
| Tanggung jawab utama | Definisi tingkat: persen diskon per kelompok, masa berlaku, pengaturan antrean, dan **nominal iuran** (baru) |
| Field penting | `TierType`, `PriorityLevel` (urutan untuk upgrade, `AG-04`), `ValidityMonths`, `AnnualFeeAmount` (baru), enam `*DiscountPercent`, `PriorityQueue`, `QueueAudience` |
| Pemakaian dalam alur | Dipilih saat pendaftaran. Nominal iurannya disalin ke `FeeAmountSnapshot` agar perubahan harga tidak mengubah pendaftaran yang sudah ada |
| Catatan desain | Hanya `TierType` Silver/Gold/Platinum/Executive yang boleh dipilih untuk pendaftaran (`CRM-DEC-006`). Tingkat dengan `AnnualFeeAmount = 0` ditolak saat pendaftaran |
| Ekuivalen model lama | — |

### 4.3 `PatMembershipStatusHistory`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Models/PatMembershipStatusHistory.cs` |
| Kategori | Transaksi (jejak audit bisnis) |
| Tanggung jawab utama | Mencatat setiap perpindahan status dan setiap perubahan catatan: dari status apa ke apa, oleh siapa (petugas, sistem, atau billing), kapan, karena apa, dan rujukan tagihan/refund bila ada |
| Field penting | `PatientMembershipId`, `FromStatus`, `ToStatus`, `ActionCode`, `Source`, `ActorUserId`, `OccurredAt`, `Reason`, `ReferenceId`, `OldNotes`, `NewNotes` |
| Pemakaian dalam alur | Ditulis otomatis oleh `PatientMembershipService` dalam transaksi yang sama dengan perubahan status. Tidak pernah diubah atau dihapus |
| Catatan desain | Prasyarat: folder `Areas/HealthServices/PatientManagement/Membership/` belum terdaftar. Baris registry wajib ditambahkan sebelum file model dibuat (`QBE-MOD-003`). Tanpa nomor urut tersimpan: urutan memakai `OccurredAt` lalu `Id` (`QBE-CODE-003`) |
| Ekuivalen model lama | — |

### 4.4 `MstPatient`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Sudah ada` (perilaku diperbarui, kolom tidak berubah) |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatient.cs` |
| Catatan desain | `IsMember`, `DefaultMembershipTierId`, dan `ActivePatientMembershipId` menjadi proyeksi yang **hanya** ditulis `PatientMembershipStatusResolver`. `PatientController` berhenti menerima `IsMember` dari request create/update (`PatientController.cs:546,848`), dan nilai kiriman frontend diabaikan. Default model `IsMember = true` diubah menjadi `false` tanpa migration kolom (hanya nilai bawaan C#) |

### 4.5 `PatientMembershipService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Seluruh perintah yang mengubah membership: daftar baru, perpanjangan, upgrade, batal, verifikasi data lama, ubah catatan, terima kabar iuran lunas, serta tiga pekerjaan terjadwal |
| Dipanggil oleh | `PatientMembershipController`, `PatientMembershipLifecycleHostedService`, dan nanti billing (S2) |
| Membuka transaksi database | **Ya**, satu per perintah, dengan kunci per pasien |
| Catatan desain | Mengalokasikan nomor member lewat `NumberSeriesAllocator` (`QBE-CODE-001`/`002`). Menulis log aplikasi dengan aktor (`QBE-LOG-001`), tanpa data sensitif. Didaftarkan `AddScoped` |

### 4.6 `PatientMembershipStatusResolver`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipStatusResolver.cs` |
| Tanggung jawab utama | Satu-satunya aturan "member aktif pada tanggal WIB X" (J1). Juga menulis proyeksi di `MstPatient` |
| Dipanggil oleh | `PatientMembershipService`, `PatientMembershipController` (lookup), `OutpatientQueueClassificationService` (setelah amendment `AG-03`), pendaftaran kunjungan IGD/rawat inap (`AG-01`), billing (S4) |
| Membuka transaksi database | Tidak untuk baca. Penulisan proyeksi ikut transaksi pemanggil |

### 4.7 `PatientMembershipLifecycleHostedService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipLifecycleHostedService.cs` |
| Tanggung jawab utama | Berjalan saat aplikasi mulai dan setiap hari setelah 00.00 WIB. Tugasnya: (1) Aktif yang lewat tanggal akhir menjadi Kedaluwarsa; (2) Terjadwal yang tanggal mulainya tiba menjadi Aktif; (3) Menunggu Pembayaran yang lewat `PaymentDueAt` menjadi Cancelled (tidak dibayar). Aman dijalankan ulang dan mengejar hari yang terlewat |
| Dipanggil oleh | Host aplikasi (`AddHostedService`, didaftarkan di blok yang sama dengan `KioskEncounterClosureHostedService`, `Program.cs:1110`) |
| Membuka transaksi database | Lewat `PatientMembershipService`, satu transaksi per membership agar satu kegagalan tidak menahan yang lain |

### 4.8 `PatientMembershipController`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/MasterData/Controllers/PatientMembershipController.cs` |
| Service yang dipakai | `PatientMembershipService` (semua perintah baru), `PatientMembershipStatusResolver` (lookup). Endpoint baca lama tetap memakai `ApplicationDbContext` langsung (legacy ratchet: tidak ditulis ulang) |
| Atribut akses | `[AccessController]` tetap. Aksi baru: `PatientMembership : Create`, `Update`, `Cancel`, `Verify`, `Read` |
| Endpoint yang diurus | Lihat `contracts/api-contract.md`. Ringkasnya: `POST /` dan `POST /kiosk` dihapus (`CRM-DEC-018`). `PUT`, `PATCH status`, dan `DELETE` lama dipensiunkan dan diganti perintah bisnis |

### 4.9 DTO dan enum

| Nama | Jenis | Status | Lokasi | Isi |
|---|---|---|---|---|
| `RegisterPatientMembershipRequest` | Create | Baru | `.../PatientManagement/MasterData/DTOs/PatientMembershipDtos.cs` | `PatientId`, `MembershipTierId`, `Notes?` |
| `RenewPatientMembershipRequest` | Create | Baru | sama | `Notes?` (tingkat sama dengan yang Aktif) |
| `UpgradePatientMembershipRequest` | Create | Baru | sama | `MembershipTierId`, `Notes?` |
| `CancelPatientMembershipRequest` | Status | Baru | sama | `Category` (`PatientRequest`/`InputError`), `Reason` (wajib, 10–500 karakter), `ExpectedRowVersion` |
| `VerifyLegacyPatientMembershipRequest` | Status | Baru | sama | `Decision` (`Accept`/`Reject`), `PeriodStartDate?`, `PeriodEndDate?`, `Reason`, `ExpectedRowVersion` |
| `UpdatePatientMembershipNotesRequest` | Update | Baru | sama | `Notes`, `ExpectedRowVersion` |
| `PatientMembershipLookupQuery` / `PatientMembershipLookupResponse` | PagedQuery / Response | Baru | sama | `Keyword` (No. RM/NIK/No. Telp), hasil berisi pasien + status member |
| `PatientMembershipStatusHistoryResponse` | Response | Baru | sama | Kolom riwayat dengan nama pelaku |
| `PatientMembershipResponse`, `PatientMembershipDetailResponse` | Response | Diperbarui | sama | Tambah `RegistrationType`, `PeriodStartDate`, `PaymentDueAt`, `FeeAmountSnapshot`, `CancellationCategory`, `RowVersion` |
| `CreatePatientMembershipRequest`, `UpdatePatientMembershipRequest`, `UpdatePatientMembershipStatusRequest`, `DeletePatientMembershipRequest` | — | Dipensiunkan | sama | Dihapus bersama endpoint lamanya |
| `MembershipStatus` | Enum | Diperbarui | `Areas/Administrator/MasterData/Enums/MembershipStatus.cs` | Tambah `PendingPayment = 7`, `Scheduled = 8`, `NeedsVerification = 9`. Nilai lama tidak diubah. Bawaan konfigurasi berubah dari `Active` menjadi `PendingPayment` |
| `MembershipRegistrationType` | Enum | Baru | `Areas/HealthServices/PatientManagement/Membership/Enums/` | `New = 1`, `Renewal = 2`, `Upgrade = 3`, `LegacyImport = 4` |
| `MembershipCancellationCategory` | Enum | Baru | sama | `PatientRequest = 1`, `InputError = 2`, `Unpaid = 3`, `SupersededByUpgrade = 4` |
| `MembershipChangeSource` | Enum | Baru | sama | `Staff = 1`, `System = 2`, `Billing = 3` |

## 5. Arsitektur Folder

```text
Areas/
├── Administrator/MasterData/
│   ├── Models/MstMembershipTier.cs                         # Diperbarui (+AnnualFeeAmount)
│   ├── Enums/MembershipStatus.cs                           # Diperbarui (+3 nilai)
│   ├── DTOs/MembershipTierDtos.cs                          # Diperbarui (+AnnualFeeAmount)
│   └── Controllers/MembershipTierController.cs             # Diperbarui (validasi iuran ≥ 0)
└── HealthServices/
    ├── PatientManagement/
    │   ├── MasterData/
    │   │   ├── Models/MstPatientMembership.cs              # Diperbarui
    │   │   ├── Models/MstPatient.cs                        # Sudah ada (default IsMember=false)
    │   │   ├── DTOs/PatientMembershipDtos.cs               # Diperbarui
    │   │   ├── Controllers/PatientMembershipController.cs  # Diperbarui
    │   │   └── Controllers/PatientController.cs            # Diperbarui (IsMember tidak lagi diterima)
    │   └── Membership/                                     # BARU — wajib didaftarkan di registry dulu
    │       ├── Models/PatMembershipStatusHistory.cs        # Baru
    │       ├── Enums/MembershipRegistrationType.cs         # Baru
    │       ├── Enums/MembershipCancellationCategory.cs     # Baru
    │       ├── Enums/MembershipChangeSource.cs             # Baru
    │       └── Services/
    │           ├── PatientMembershipService.cs             # Baru
    │           ├── PatientMembershipStatusResolver.cs      # Baru
    │           └── PatientMembershipLifecycleHostedService.cs  # Baru
    └── RegistrationManagement/
        ├── Services/OutpatientQueueClassificationService.cs  # Diperbarui (AG-03, amendment rawat-jalan)
        └── Models/RegPatientEncounter.cs                    # Diperbarui (AG-01, perlu persetujuan owner Registration)
Repositories/Configurations/
├── HealthServices/MstPatientMembershipConfiguration.cs     # Diperbarui
├── Global/MstMembershipTierConfiguration.cs                # Diperbarui
└── HealthServices/PatientManagement/Membership/PatMembershipStatusHistoryConfiguration.cs  # Baru
Migrations/<timestamp>_ExtendPatientMembershipLifecycle.cs  # Baru
```

Utang teknis yang **tidak** dirapikan di modul ini:

| Penyimpangan | Keadaan | Penanganan |
|---|---|---|
| `MstPatientMembership` memakai prefix master padahal berisi data transaksi | Nama warisan | Tetap. Rename = `LEGACY MIGRATION` tersendiri (`QBE-NAM-003`) dengan approval arsitek backend |
| `MstMembershipTierConfiguration` di `Repositories/Configurations/Global/`, sedangkan konfigurasi membership pasien di `HealthServices/` | Tidak seragam | Tetap, jangan dipindah diam-diam |
| Endpoint baca lama memakai `ApplicationDbContext` langsung di controller | Legacy | Tidak ditulis ulang. Endpoint baru wajib lewat service (`QBE-SVC-001`) |

## 6. Status Model dan Dampak Migration

| Model | Status | Kolom berubah | Dampak migration |
|---|---|---|---|
| `MstPatientMembership` | Diperbarui | **Tambah:** `RegistrationType` int not null default 1; `PeriodStartDate` date null; `PaymentDueAt` timestamptz null; `ActivatedAt` timestamptz null; `FeeAmountSnapshot` numeric(18,2) not null default 0; `PreviousPatientMembershipId` uuid null FK self Restrict; `CancellationCategory` int null; `CancellationReason` varchar(500) null; `FeeChargeReferenceId` uuid null (tanpa FK sampai `DEC-CRM-001`); `RowVersion` uuid not null. **Ubah makna:** `ExpiredDate` = tanggal akhir periode (inklusif, WIB); `JoinDate` = tanggal daftar. **Ubah bawaan:** `MembershipStatus` default `Active` → `PendingPayment`. **Index:** hapus `IX_..._PatientId_IsPrimary` (unik bersyarat lama); tambah tiga unik bersyarat per status (Aktif, Terjadwal, Menunggu Pembayaran) per `PatientId`; tambah unik bersyarat `FeeChargeReferenceId` (bila terisi); tambah index `(MembershipStatus, ExpiredDate)`, `(MembershipStatus, PeriodStartDate)`, `(MembershipStatus, PaymentDueAt)` untuk proses terjadwal | Tambah kolom nullable/berbawaan: tanpa downtime. Index unik baru bisa gagal bila data lama melanggar, sehingga langkah verifikasi data lama dijalankan dulu (bagian 7) |
| `MstMembershipTier` | Diperbarui | Tambah `AnnualFeeAmount` numeric(18,2) not null default 0 | Tanpa downtime |
| `PatMembershipStatusHistory` | Baru | Seluruh kolom (lihat kamus data) | Tabel baru, tanpa downtime |
| `RegPatientEncounter` | Diperbarui (usulan `AG-01`) | Tambah `PatientMembershipIdSnapshot` uuid null, `MembershipTierIdSnapshot` uuid null | Tanpa downtime. Menunggu persetujuan owner Registration. Migration terpisah |
| `MstPatient` | Sudah ada | Tidak ada perubahan kolom | — |

## 7. Rencana Migration

| Urutan | Nama | Tanpa downtime? | Isi | Langkah mundur |
|---|---|---|---|---|
| 0 | (bukan migration) Registrasi folder `PatientManagement/Membership` | — | Tambah baris registry. Approval pemilik registry | Hapus baris |
| 1 | `ExtendPatientMembershipLifecycle` | Ya | Tambah kolom `MstPatientMembership` dan `MstMembershipTier`, buat `PatMembershipStatusHistory`, ubah default status. **Belum** membuat index unik baru | `Down`: hapus kolom dan tabel baru |
| 2 | Pengisian data lama (dalam migration yang sama, SQL idempoten) | Ya | Setiap membership lama yang tidak dihapus: `RegistrationType = LegacyImport`, `MembershipStatus = NeedsVerification` (`CRM-DEC-021`), `IsActive = false`, `IsPrimary = false`, `RowVersion` baru, satu baris riwayat `LEGACY_FLAGGED` sumber `System`. Proyeksi `MstPatient` dikosongkan untuk pasien terdampak | Kembalikan status dari salinan sementara yang dibuat di langkah ini |
| 3 | `AddPatientMembershipStatusUniqueIndexes` | Ya (index kecil) | Hapus unik `IsPrimary` lama, buat tiga unik bersyarat per status. Aman karena setelah langkah 2 tidak ada baris Aktif, Terjadwal, atau Menunggu Pembayaran | Hapus index baru, pulihkan index lama |
| 4 | `AddEncounterMembershipSnapshot` (`AG-01`) | Ya | Kolom snapshot di `RegPatientEncounter` | Hapus kolom |

Eksekusi database di luar lokal butuh otorisasi terpisah. Jumlah baris lama belum diketahui
(`CRM-CAP-015`).

## 8. Rencana Data Master Awal

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `MstMembershipTier` | Empat baris aktif: Silver, Gold, Platinum, Executive. `PriorityLevel` naik berurutan (usulan `AG-04`), `ValidityMonths = 12`, `PriorityQueue = true`, `QueueAudience = Member`, `AnnualFeeAmount` dan enam persen diskon **diisi owner** | Owner (`CRM-OQ-001`). Tanpa nominal iuran, pendaftaran ditolak |
| `NumNumberSeries` | Satu deret untuk nomor member (contoh ilustrasi `MBR-2610-000123`) | Format final dari owner (`CRM-GAP-012`) |
| Pengaturan aplikasi | `PatientMembership:RenewalWindowDays = 30`, `PatientMembership:PaymentDueDays = 7`, `PatientMembership:TimeZone = Asia/Jakarta` | `CRM-DEC-014`, `024`. Dapat diubah tanpa ubah kode (perlu restart aplikasi) |
| Role Access | Izin `PatientMembership : Read/Create/Update/Cancel/Verify` untuk departemen-posisi CRM/Marketing | Owner rumah sakit (`CRM-GAP-011`). POST Role Access menimpa seluruh set, jadi baca dulu lalu kirim ulang utuh |

Nilai iuran, diskon, dan jendela waktu **MUST NOT** di-hardcode di controller atau frontend.

## 9. Yang Sengaja Tidak Dibuat

| Yang ditolak | Alasan |
|---|---|
| Modul/tabel `Crm*` terpisah | `CRM-DEC-017`: data tetap di Patient Management |
| Tabel membership kedua untuk "pendaftaran CRM" | Duplikasi `MstPatientMembership` |
| Tabel periode terpisah dari membership | Satu membership = satu periode. Perpanjangan adalah baris membership baru (`03-domain-architecture.md` B) |
| Tabel pemetaan kelompok diskon ke kategori tagihan | `CRM-DEC-027`: pemetaan tetap berdasarkan asal item |
| Wallet / saldo prepaid | `CRM-DEC-009`: ditunda |
| Endpoint aktivasi manual oleh petugas | `CRM-DEC-004`, `019`: aktivasi hanya dari kabar lunas billing |
| Endpoint pembuatan membership dari kiosk | `CRM-DEC-018` |
| Kolom nomor urut riwayat | `QBE-CODE-003`: urutan memakai `OccurredAt` + `Id` |
| Interface `IPatientMembershipService` | Konvensi project: service tanpa interface |

## 10. Titik Sambung S2 (menunggu `DEC-CRM-001`)

| Arah | Bentuk di sisi membership | Status |
|---|---|---|
| Membership → Billing: buat tagihan iuran | `PatientMembershipService` menerbitkan permintaan setelah pendaftaran tersimpan. Wadahnya ditetapkan setelah billing memutuskan | **OPEN DECISION** |
| Billing → Membership: iuran lunas | `PatientMembershipService.ConfirmFeePaidAsync(membershipId, chargeReferenceId, paidAt)`, idempoten berdasarkan `chargeReferenceId` | Method dirancang, pemanggilnya menunggu billing |
| Membership → Billing: batalkan tagihan / minta refund | Permintaan diterbitkan saat batal otomatis, salah input, atau Terjadwal dibatalkan | **OPEN DECISION** |
| Billing → Membership: manfaat sudah terpakai? (`AG-02`) | Dibutuhkan untuk syarat refund salah input | **OPEN DECISION** |

---

# Revisi 1b — Rekap Iuran Membership dan Sisi CRM dari Tagihan Iuran (2026-12-03, `draft`)

Bagian 11–20 **menambah** revision 1. Bila ada perbedaan, bagian ini yang berlaku untuk slice
di bawah. Disetujui Yoga Aji Pratama pada 2026-12-03 (`CRM-DEC-053`).

| Field | Nilai |
|---|---|
| Slice | `S6` Rekap Iuran Membership. `S2a` sisi CRM (port dan kabar lunas). `S2b` sisi CRM (batal berdana). `S2c` sisi CRM (penerima kabar pembalikan), termasuk kasus tepi yang ditutup pass 5b (`CRM-ASM-003`, `004`, `CRM-DEC-051`, `052`) |
| Kesiapan masukan | Gerbang revisi 1b: `S6` dan `S2a` `READY_FOR_DOMAIN_DESIGN`, sisi CRM `S2b`/`S2c` siap. Arsitektur domain revisi 1b: `DOMAIN_ARCHITECTURE_PARTIAL`, slice di atas dinyatakan independen (`03-domain-architecture.md` `1b-N`) |
| Tidak dirancang | Pembatalan tagihan berdana dan refund (`DEC-CRM-006`), pengirim kabar pembalikan (`DEC-CRM-007`), penerimaan resmi dan akuntansi di Finance (`DEC-CRM-009`, `010`). Semuanya hanya dicatat sebagai titik sambung (bagian 20) |
| Applicability | `NEW CODE` untuk service rekap, workbook, DTO rekap, dan penerima pembalikan. `TOUCHED LEGACY` untuk `PatientMembershipController`, `PatientMembershipService`, `PatientMembershipFeeLinkService`, `IMembershipFeeChargePort`, dan implementasinya di Billing |
| Migration | **Tidak ada.** Revisi ini tidak menambah atau mengubah tabel maupun kolom (bagian 16) |

Contoh yang dipakai di seluruh bagian ini memakai data samaran: Ibu Sari, Gold, iuran
Rp 2.400.000.

## 11. Ringkasan Desain untuk Pembaca Umum

1. **Rekap tidak punya tabel sendiri.** Setiap baris rekap dirangkai saat dibuka dari dua sumber:
   data pendaftaran milik CRM dan data tagihan milik Billing. Karena tidak ada salinan, angka di
   rekap selalu sama dengan halaman tagihan iuran kasir (AC 25).
2. **CRM tetap tidak membaca tabel Billing secara langsung.** Billing menyediakan "kueri baca
   tagihan" lewat port `IMembershipFeeChargePort`. CRM menggabungkannya dengan data
   membership dalam satu kueri basis data, sehingga saringan, urutan, dan halaman tetap benar
   (keputusan `AG-05`, bagian 12).
3. **Batal walau sudah ada dana sebagian.** Membership tetap dibatalkan pada hari ke-7 atau oleh
   petugas. Dananya tidak disentuh dan tetap tercatat di tagihan Billing. Rekap menampilkannya
   sebagai "Perlu Refund".
4. **Penerima kabar pembalikan disiapkan sekarang.** Saat pembayaran yang membuat lunas dibalik,
   CRM mengembalikan membership ke Menunggu Pembayaran dengan batas bayar baru 7 hari. Untuk
   upgrade, membership lama dipulihkan. Pengirim kabarnya di Billing menunggu `DEC-CRM-007`,
   sehingga sampai saat itu penerima hanya diuji dengan pengirim tiruan.
5. **Izin baru:** `PatientMembership : ReadFeeRecap`, terpisah dari izin Daftar Membership.

## 12. Keputusan Desain `AG-05` — Cara Rekap Membaca Dua Context

| Kandidat | Cara kerja | Masalah | Keputusan |
|---|---|---|---|
| (1) Billing menyediakan pencarian rekap lengkap | Billing menyaring membership dan tagihan sekaligus | Billing harus membaca kolom membership lebih banyak lagi, sehingga `AG-06` (Billing membaca tabel membership langsung) melebar. Aturan tanda rekap ikut pindah ke Billing, padahal pemiliknya `BC-MBR` | Ditolak |
| (2) CRM menyaring datanya sendiri, lalu meminta ringkasan per halaman | `GetSummariesAsync` untuk ID di halaman itu | Saringan Status Bayar, tanggal lunas, dan tanda tidak bisa dihitung sebelum halaman dipotong. Halaman 1 bisa berisi 3 baris walaupun total cocok 40. Jumlah total juga salah | Ditolak |
| **(3) Port memberi kueri baca tagihan yang dapat digabung** | Billing mengembalikan `IQueryable<MembershipFeeChargeRecapRow>` atas **tabel Billing saja**. CRM menggabungkannya (left join pada `MembershipId`) dengan kueri membership miliknya. Keduanya memakai `ApplicationDbContext` yang sama dalam satu request, sehingga EF Core menerjemahkannya menjadi satu SQL | Port membocorkan `IQueryable`. Diterima karena kedua context berada di satu aplikasi dan satu basis data, dan bentuk baris tetap milik port | **Dipilih** |

Akibat yang diterima: implementasi di Billing hanya boleh memakai tabel Billing
(`BilMembershipFeeCharges`, `BilMembershipFeeAllocations`). Join ke membership dilakukan di
CRM. Implementasi port **MUST NOT** memakai `QueryRows()` yang sudah ada, karena kueri itu
membaca tabel membership.

Contoh: filter "tanggal lunas 1–31 Des 2026, jenis Semua, Status Bayar Lunas" menghasilkan
satu SQL: membership (jenis Baru/Perpanjangan/Upgrade) left join proyeksi tagihan, disaring
`SettledAt` antara 30 Nov 17.00 UTC dan 31 Des 17.00 UTC, lalu dihitung, dijumlah, dan dipotong
per halaman.

## 13. Tabel Kepemilikan Data — Tambahan

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Tagihan iuran, dana bersih, alokasi, pembalikan (`BilMembershipFeeCharge`, `BilMembershipFeeAllocation`) | Billing-Kasir | Ya, dibaca lewat port | Tidak. Tidak ada salinan jumlah uang di CRM (`INV-12`) |
| Tender, kwitansi, cara bayar (`BilTender`, `MstPaymentMethod`) | Billing-Kasir | Ya, rincian pembayaran lewat port | Tidak. Nama kasir tidak dibaca (`CRM-DEC-048`) |
| Rekap Iuran Membership | Patient Management (`BC-MBR`) | Ya, **pemilik** | Tidak ada tabel. Model baca saja (`DC-13`) |
| Aturan tanda rekap | Patient Management (`BC-MBR`) | Ya, **pemilik** | Ya, sebagai aturan baca di service rekap (`DC-16`) |
| Penerimaan resmi, jurnal, refund pasien (`FinReceipt`, `FinPatientRefundRequest`) | Finance / Accounting | Tidak | Tidak. Titik sambung saja (`DEC-CRM-006`, `009`, `010`) |
| Audit unduhan | Platform (`LoggerService`) | Ya | Tidak |

## 14. Class Diagram — Tambahan

### 14.1 Port dan baris baca

```mermaid
classDiagram
    class IMembershipFeeChargePort {
        <<interface>>
        +EnsureChargeAsync()
        +CancelChargeAsync()
        +GetSummariesAsync()
        +RetryUnconfirmedAsync()
        +QueryChargeRecapRows() IQueryable~MembershipFeeChargeRecapRow~
        +GetPaymentLinesAsync(chargeId)
    }
    class MembershipFeeChargeRecapRow {
        +Guid ChargeId
        +Guid MembershipId
        +string ChargeNumber
        +decimal FeeAmount
        +decimal PaidAmount
        +string Status
        +DateTimeOffset PaymentDueAt
        +DateTimeOffset? SettledAt
        +DateTimeOffset? CancelledAt
        +bool HasReversal
    }
    class MembershipFeePaymentLine {
        +DateTimeOffset OccurredAt
        +string PaymentMethodName
        +decimal Amount
        +string? KwitansiNumber
        +string Status
        +DateTimeOffset? ReversedAt
    }
    class MembershipFeeChargeSummary {
        +bool HasReversal
    }
    class BillingMembershipFeeService
    IMembershipFeeChargePort <|.. BillingMembershipFeeService : implementasi Billing
    IMembershipFeeChargePort --> MembershipFeeChargeRecapRow
    IMembershipFeeChargePort --> MembershipFeePaymentLine
    IMembershipFeeChargePort --> MembershipFeeChargeSummary
```

### 14.2 Service, controller, dan penerima kabar

```mermaid
classDiagram
    class PatientMembershipController {
        +GetFeeRecapFilterMetadata()
        +GetFeeRecap()
        +GetFeeRecapPayments(membershipId)
        +ExportFeeRecap()
    }
    class PatientMembershipFeeRecapService {
        +GetMetadataAsync()
        +GetPagedAsync(query)
        +GetPaymentsAsync(membershipId)
        +ExportAsync(query, actor)
    }
    class PatientMembershipFeeRecapWorkbook {
        +Build(rows, totals, filterText) byte[]
    }
    class PatientMembershipService {
        +CancelAsync() diperbarui
        -CancelUnpaidAsync() diperbarui
    }
    class PatientMembershipFeeLinkService {
        +ConfirmFeePaidAsync()
        +ApplyFeePaymentReversedAsync(notice) baru
    }
    class IMembershipFeeChargePort {
        <<interface>>
    }
    PatientMembershipController --> PatientMembershipFeeRecapService
    PatientMembershipFeeRecapService --> IMembershipFeeChargePort : baca tagihan
    PatientMembershipFeeRecapService --> PatientMembershipFeeRecapWorkbook
    PatientMembershipService --> IMembershipFeeChargePort : status tagihan saat batal
    PatientMembershipFeeLinkService --> IMembershipFeeChargePort : periksa ulang Status Bayar
```

Pengirim yang akan memanggil `ApplyFeePaymentReversedAsync` (Billing) sengaja tidak
digambar karena menunggu `DEC-CRM-007`.

## 15. Penjelasan Setiap Class — Tambahan dan Perubahan

### 15.1 `IMembershipFeeChargePort` (beserta record di berkas yang sama)

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/IMembershipFeeChargePort.cs` |
| Kategori | Port (lapisan penerjemah `BC-MBR` → `BC-BIL`) |
| Tambahan method | `IQueryable<MembershipFeeChargeRecapRow> QueryChargeRecapRows()`: kueri baca **tanpa eksekusi**, satu baris per tagihan yang tidak dihapus. `Task<IReadOnlyList<MembershipFeePaymentLine>> GetPaymentLinesAsync(Guid chargeId, CancellationToken)`: rincian pembayaran satu tagihan |
| Tambahan record | `MembershipFeeChargeRecapRow` (kelas dengan properti `get; init;` agar dapat diproyeksikan EF Core), `MembershipFeePaymentLine`. `MembershipFeeChargeSummary` menambah `bool HasReversal` di akhir parameter (`AG-08`) |
| Tambahan konstanta | `MembershipFeeChargeStatusCodes`: `UNPAID`, `PARTIALLY_PAID`, `PAID`, `CANCELLED`. Nilainya **wajib** sama dengan `BillingMembershipFeeChargeStatuses`. Konstanta Billing boleh merujuk konstanta ini, tetapi tidak sebaliknya |
| Catatan desain | Method yang ada tidak berubah perilaku. `GetPaymentLinesAsync` **MUST NOT** mengembalikan nama atau ID kasir, catatan kasir, maupun referensi penyedia pembayaran (`CRM-DEC-048`, data minimum) |

`MembershipFeeChargeRecapRow`:

| Properti | Tipe | Isi |
|---|---|---|
| `ChargeId` | `Guid` | ID tagihan |
| `MembershipId` | `Guid` | Kunci gabung ke membership |
| `ChargeNumber` | `string` | Nomor tagihan iuran |
| `FeeAmount` | `decimal` | Nominal tagihan |
| `PaidAmount` | `decimal` | Dana bersih setelah pembalikan. Tetap terisi walau tagihan Dibatalkan |
| `Status` | `string` | Salah satu `MembershipFeeChargeStatusCodes` |
| `PaymentDueAt` | `DateTimeOffset` | Batas bayar menurut tagihan |
| `SettledAt` | `DateTimeOffset?` | Waktu lunas. Kosong bila tidak Lunas, termasuk sesudah pembalikan |
| `CancelledAt` | `DateTimeOffset?` | Waktu tagihan dibatalkan |
| `HasReversal` | `bool` | Ada minimal satu alokasi pembalik (`ReversesAllocationId` terisi) |

`MembershipFeePaymentLine`:

| Properti | Tipe | Isi |
|---|---|---|
| `TenderId` | `Guid` | Untuk kunci baris tampilan saja |
| `OccurredAt` | `DateTimeOffset` | `SettledAt` tender, atau `AttemptedAt` bila belum selesai |
| `PaymentMethodName` | `string` | Cara bayar |
| `Amount` | `decimal` | Nominal tender |
| `KwitansiNumber` | `string?` | Nomor kwitansi |
| `Status` | `string` | `SUCCEEDED`, `PENDING`, atau `REVERSED`. Tender `CREATED`, `FAILED`, `EXPIRED`, dan `CANCELLED` tidak dikembalikan karena bukan pembayaran |
| `ReversedAt` | `DateTimeOffset?` | Waktu alokasi pembalik untuk settlement itu. Kosong bila tidak dibalik |

### 15.2 `BillingMembershipFeeService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` (implementasi port saja, **milik Billing-Kasir**) |
| **Lokasi file** | `Areas/HealthServices/BillingManagement/Billing/Services/BillingMembershipFeeService.cs` |
| Perubahan | (1) `QueryChargeRecapRows()` atas `BilMembershipFeeCharges` `AsNoTracking`, `!IsDelete`, dengan `HasReversal` sebagai sub-kueri `Any` pada alokasi. (2) `GetPaymentLinesAsync` memakai ulang kueri `GetPaymentsAsync`, ditambah penyaring status dan `ReversedAt`. (3) `GetSummariesAsync` mengisi `HasReversal` |
| Membuka transaksi database | Tidak. Ketiganya baca saja |
| Catatan desain | Perubahan **tambahan dan baca saja**. Tidak mengubah aturan uang, status, atau izin Billing. Tetap diberitahukan ke owner `billing-kasir` (tambahan butir F di `CRM-DECREQ-002`). `QueryRows()` dan `AG-06` tidak diperluas |

### 15.3 `PatientMembershipFeeRecapService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapService.cs` |
| Kategori | Service baca (model baca `DC-13` dan aturan tanda `DC-16`) |
| Tanggung jawab utama | Menyusun kueri rekap, menerapkan saringan, menghitung tanda dan total, memotong halaman, membaca rincian pembayaran, dan menyiapkan unduhan |
| Dipanggil oleh | `PatientMembershipController` |
| Membuka transaksi database | **Tidak.** Baca saja (`INV-15`). Unduhan hanya menulis audit lewat `LoggerService` |
| Catatan desain | Kueri: `MstPatientMembership` (`!IsDelete`, `RegistrationType` ∈ Baru/Perpanjangan/Upgrade) left join `QueryChargeRecapRows()` pada `MembershipId`, join `MstPatient` dan `MstMembershipTier` untuk nama, No. RM, dan nama tingkat. Seluruh tanda dihitung sebagai ekspresi di dalam kueri supaya bisa disaring dan dihitung totalnya. Batas tanggal memakai `PatientMembershipStatusResolver` (WIB). Didaftarkan `AddScoped` di blok pendaftaran service membership yang sudah ada |

Aturan tanda (penajaman `03-domain-architecture.md` `1b-F`, lihat catatan di bawah tabel):

| Tanda | Ekspresi | Contoh |
|---|---|---|
| `IsMismatch` (a) | `Status = PAID` dan (membership `PendingPayment`, atau `Cancelled` dengan kategori `Unpaid`) | Lunas 2 Des 10.00, kabar lunas gagal, membership masih Menunggu |
| `IsMismatch` (b) | Membership `Active` atau `Scheduled`, dan (tidak ada tagihan, atau `Status ≠ PAID`) | Transfer Gold dibalik 4 Des, kabar pembalikan belum ada (`CRM-CONF-010`) |
| `IsRefundPending` | Membership `Cancelled`, `PaidAmount > 0`, dan (`ActivatedAt` kosong, atau kategori `InputError`) | Gold dibayar Rp 1.000.000, batal 20 Okt |
| `HasReversal` | Dari baris tagihan | Tender transfer pernah dibalik |

`MismatchReason` berisi "Lunas tetapi membership belum aktif" untuk (a) dan "Membership berjalan
tetapi iuran tidak lunas" untuk (b). `RefundPendingAmount` = `PaidAmount` saat `IsRefundPending`.

> **Penajaman `1b-F` (umpan balik ke arsitektur domain).** `1b-F` menulis "Perlu Refund =
> membership Batal dan dana bersih > 0". Bila dipakai apa adanya, membership **Aktif** yang
> dibatalkan atas permintaan pasien ikut tampil "Perlu Refund", padahal `CRM-DEC-013` menetapkan
> pembatalan itu tanpa refund. Desain ini memakai syarat tambahan "belum pernah aktif, atau
> kategori salah input". Syarat itu menurunkan dari keputusan yang sudah disetujui
> (`CRM-DEC-013`, `025`, `040`, `046`), bukan kebijakan baru. Arsitektur domain perlu
> menyelaraskan `1b-F` pada pass berikutnya (`DSN-CRM-02`). **Disetujui** owner (`CRM-DEC-053`)
> dan sudah diselaraskan ke `1b-F`.

Contoh: Gold Aktif sejak 2 Des dibatalkan permintaan pasien 10 Des. Dana Rp 2.400.000, tetapi
tidak tampil "Perlu Refund". Gold Terjadwal yang dibatalkan upgrade tampil "Perlu Refund"
Rp 2.400.000 karena belum pernah aktif.

### 15.4 `PatientMembershipFeeRecapWorkbook`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapWorkbook.cs` |
| Tanggung jawab utama | Membangun berkas Excel memakai ClosedXML (pola `AssetReportWorkbook`). Baris 1 judul "Rekap Iuran Membership". Baris 2 keterangan **"Rekap operasional CRM, bukan laporan keuangan resmi"**. Baris 3 filter yang dipakai dan waktu unduh (WIB). Lalu tabel kolom yang sama dengan layar, dan satu baris total |
| Dipanggil oleh | `PatientMembershipFeeRecapService.ExportAsync` |
| Membuka transaksi database | Tidak |
| Catatan desain | Konstanta `ContentType` = `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`. Nama berkas `rekap-iuran-membership_<daftar|lunas>_<yyyyMMdd>-<yyyyMMdd>.xlsx`. Nominal ditulis sebagai angka, bukan teks, supaya bisa dijumlah di Excel |

### 15.5 `PatientMembershipService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipService.cs` |
| Perubahan `CancelAsync` (status `PendingPayment`) | Bila `CancelChargeAsync` menjawab `PaymentReceived`, service membaca ringkasan tagihan lewat `GetSummariesAsync`. Status `PARTIALLY_PAID`: pembatalan **diteruskan**. Status `PAID`: tetap 409, karena itu aktivasi tertunda, bukan dana yang perlu dikembalikan. `PaymentInProgress` tetap 409 |
| Perubahan `CancelUnpaidAsync` | Sama: `PARTIALLY_PAID` dibatalkan dengan kategori `Unpaid`. `PAID` dan `PaymentInProgress` tetap dilewati dan dicoba lagi pada putaran berikutnya |
| Riwayat batal berdana | `CANCELLED` (atau `UNPAID_CANCELLED`) seperti biasa, ditambah `REFUND_REQUESTED` (sudah ada) dengan `ReferenceId` = tagihan dan alasan "Dana iuran yang sudah diterima perlu dikembalikan lewat Kasir (CRM-DEC-046)." **Tanpa nominal** (`INV-12`) |
| Membuka transaksi database | Ya, seperti sebelumnya, di bawah kunci pasien |
| Catatan desain | Tagihan dibiarkan `PARTIALLY_PAID`. Tagihan itu tidak bisa dibayar lagi karena membership bukan Menunggu Pembayaran (`ValidatePayableAsync`). Konstanta catatan lama `PendingBillingNote` yang menyebut `DEC-CRM-001` diganti rujukan `DEC-CRM-006` |

### 15.6 `PatientMembershipFeeLinkService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeLinkService.cs` |
| Method baru | `Task<MembershipFeeReversalResult> ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice notice, Guid actorUserId, CancellationToken)` |
| Record baru | `MembershipFeeReversalNotice(Guid MembershipId, Guid ChargeId, Guid ReversedTenderId, Guid SettlementId, string? KwitansiNumber, DateTimeOffset ReversedAt)` dan `MembershipFeeReversalResult(MembershipFeeReversalOutcome Outcome, string Message, DateTimeOffset? NewPaymentDueAt)` |
| Enum baru | `MembershipFeeReversalOutcome` (bagian 15.8) |
| Dipanggil oleh | **Belum ada pemanggil di produksi.** Pengirimnya di Billing menunggu `DEC-CRM-007`. Sampai saat itu dipanggil uji unit dengan pengirim tiruan |
| Membuka transaksi database | Ya, satu transaksi di bawah kunci pasien, pola sama dengan `ConfirmFeePaidAsync` |
| Catatan desain | Langkah kerja di bagian 17 |

### 15.7 `PatientMembershipController`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/HealthServices/PatientManagement/MasterData/Controllers/PatientMembershipController.cs` |
| Service yang dipakai | `PatientMembershipFeeRecapService` (baru di konstruktor) |
| Atribut akses | Empat endpoint baru memakai `[AccessAction("ReadFeeRecap", "Read Membership Fee Recap", Description = "Melihat dan mengunduh rekap iuran membership", AccessType = AccessTypes.Read, SortOrder = 7)]` dan `[AccessPermission("PatientMembership", "ReadFeeRecap")]` |
| Penempatan | `GET admin/fee-recap/filters/metadata` dideklarasikan tepat sesudah konstruktor, bersama metadata yang sudah ada. Tanpa `<summary>` XML pada action |
| Endpoint | Lihat `contracts/api-contract.md` revisi `v3` |

### 15.8 DTO dan enum

| Nama | Jenis | Status | Lokasi | Isi |
|---|---|---|---|---|
| `PatientMembershipFeeRecapQuery` | PagedQuery | Baru | `Areas/HealthServices/PatientManagement/MasterData/DTOs/PatientMembershipFeeRecapDtos.cs` | `RegistrationType?` (bawaan `New`; `null` = semua), `DateBasis` (bawaan `Registration`), `StartDate?`, `EndDate?` (tanggal WIB, bawaan bulan berjalan), `PaymentStatus?`, `MembershipStatus?`, `MembershipTierId?`, `Flag?`, `Search?`, `SortBy?`, `SortDirection?`, `PageNumber`, `PageSize` (≤ 100) |
| `PatientMembershipFeeRecapItem` | Response | Baru | sama | Lihat `contracts/api-contract.md` |
| `PatientMembershipFeeRecapTotals` | Response | Baru | sama | `RowCount`, `TotalFeeAmount`, `TotalPaidAmount`, `TotalOutstandingAmount`, `RefundPendingCount`, `TotalRefundPendingAmount` |
| `PatientMembershipFeeRecapPageResponse` | Response | Baru | sama | `PagedResult<PatientMembershipFeeRecapItem>` + `Totals` |
| `PatientMembershipFeePaymentResponse` | Response | Baru | sama | `OccurredAt`, `PaymentMethodName`, `Amount`, `KwitansiNumber`, `Status`, `StatusName`, `ReversedAt` |
| `PatientMembershipFeeRecapMetadataResponse` | Response | Baru | sama | Pilihan jenis, dasar tanggal, Status Bayar, status membership, tanda, tingkat, bawaan filter, dan batas rentang unduhan |
| `MembershipFeeRecapDateBasis` | Enum | Baru | `Areas/HealthServices/PatientManagement/Membership/Enums/MembershipFeeRecapDateBasis.cs` | `Registration = 1` (bawaan), `Paid = 2` |
| `MembershipFeeRecapFlag` | Enum | Baru | `.../Membership/Enums/MembershipFeeRecapFlag.cs` | `Mismatch = 1`, `RefundPending = 2`, `Reversed = 3`. Tanpa bawaan |
| `MembershipCancellationCategory` | Enum | Diperbarui | `Areas/HealthServices/PatientManagement/Membership/Enums/MembershipCancellationCategory.cs` | Tambah `SupersededByReversal = 5` (pendaftaran turunan dibatalkan karena pembayaran induknya dibalik, `CRM-DEC-051`). Nilai lama tidak berubah. Kolom tetap `int`, tanpa migration. Label: "Induk dibalik" |
| `MembershipFeeReversalOutcome` | Enum | Baru | `.../Membership/Services/PatientMembershipFeeLinkService.cs` (berdampingan dengan `MembershipFeeConfirmationOutcome`) | `Reverted = 1`, `RevertedAndRestored = 2`, `AlreadyApplied = 3`, `ChargeStillPaid = 4`, `NotApplicable = 5`, `NeedsReview = 6`, `ChargeMismatch = 7`, `NotFound = 8` |

`PaymentStatus` pada query memakai kode Billing ditambah `NO_CHARGE` untuk pendaftaran yang
belum punya tagihan (misalnya pendaftaran sebelum 19 Okt 2026 yang belum di-backfill).

## 16. Arsitektur Folder dan Status Model — Tambahan

```text
Areas/HealthServices/
├── PatientManagement/
│   ├── MasterData/
│   │   ├── Controllers/PatientMembershipController.cs           # Diperbarui (+4 endpoint rekap)
│   │   └── DTOs/PatientMembershipFeeRecapDtos.cs                # Baru
│   └── Membership/
│       ├── Enums/MembershipFeeRecapDateBasis.cs                 # Baru
│       ├── Enums/MembershipFeeRecapFlag.cs                      # Baru
│       └── Services/
│           ├── IMembershipFeeChargePort.cs                      # Diperbarui (+2 method, +2 record, HasReversal)
│           ├── PatientMembershipFeeRecapService.cs              # Baru
│           ├── PatientMembershipFeeRecapWorkbook.cs             # Baru
│           ├── PatientMembershipService.cs                      # Diperbarui (batal berdana)
│           └── PatientMembershipFeeLinkService.cs               # Diperbarui (penerima pembalikan)
└── BillingManagement/Billing/Services/
    └── BillingMembershipFeeService.cs                           # Diperbarui, milik Billing (implementasi port, baca saja)
Tests/QuilvianSystemBackend.PatientManagementTests/Infrastructure/
    └── TiruanPortTagihanIuran.cs                                # Diperbarui (method port baru)
```

| Model | Status | Kolom berubah | Dampak migration |
|---|---|---|---|
| `MstPatientMembership` | Sudah ada | Tidak ada. Kolom yang dipakai: `RegistrationType`, `JoinDate`, `MembershipStatus`, `CancellationCategory`, `ActivatedAt`, `PaymentDueAt`, `PeriodStartDate`, `ExpiredDate`, `PreviousPatientMembershipId`, `FeeChargeReferenceId` | Tidak ada |
| `PatMembershipStatusHistory` | Sudah ada | Tidak ada. Kode aksi baru `FEE_PAYMENT_REVERSED` dan `UPGRADE_REVERTED` (teks, panjang ≤ 50) | Tidak ada |
| `BilMembershipFeeCharge`, `BilMembershipFeeAllocation` | Sudah ada (milik Billing) | Tidak ada | Tidak ada |

Index yang dibutuhkan kueri rekap sudah ada atau cukup kecil: unik `MembershipId` pada tagihan,
dan `JoinDate` belum ber-index. Bila volume membuat kueri tanggal daftar lambat (> 2 detik untuk
satu bulan), tambahkan index `(RegistrationType, JoinDate)` lewat migration tersendiri dengan
persetujuan terpisah (`DSN-CRM-03`). Revisi ini tidak memerlukannya.

## 17. Penerima Kabar Pembalikan — Langkah Kerja

Semua langkah di bawah kunci pasien (`pg_advisory_xact_lock`) dalam satu transaksi.

1. Muat membership `notice.MembershipId`. Tidak ada → `NotFound`.
2. `FeeChargeReferenceId ≠ notice.ChargeId` → `ChargeMismatch`.
3. Sudah ada riwayat `FEE_PAYMENT_REVERSED` dengan `ReferenceId = notice.ReversedTenderId` →
   `AlreadyApplied`. Tidak ada perubahan (`INV-13`).
4. Periksa ulang lewat `GetSummariesAsync`. Tagihan masih `PAID` → `ChargeStillPaid`. Contoh:
   tender kedua sudah menutup kekurangan sebelum kabar diproses.
5. Status membership sekarang:
   - `Active` jenis `New` → lanjut ke langkah 6.
   - `Active` jenis `Upgrade` → lanjut ke langkah 6, lalu langkah 7.
   - `Active` jenis `Renewal` (perpanjangan yang sudah berjalan) → lanjut ke langkah 6
     (`CRM-DEC-052`). Periode lama sudah berakhir, jadi tidak ada yang dipulihkan.
   - `Scheduled` jenis `Renewal` → lanjut ke langkah 6 (`CRM-DEC-050`).
   - `PendingPayment`, `Cancelled`, `Expired`, `Upgraded`, `NeedsVerification` →
     `NotApplicable`. Contoh: membership sudah Kedaluwarsa, sehingga manfaatnya sudah selesai.
6. **Pendaftaran turunan** (`CRM-DEC-051`), hanya bila membership yang dibalik berstatus
   `Active`: setiap membership lain milik pasien yang `PendingPayment` atau `Scheduled` dibatalkan
   lebih dulu. Untuk masing-masing: `CancelChargeAsync` lewat port (hasil apa pun diterima;
   dana tidak disentuh), status `Cancelled`, kategori `SupersededByReversal`, alasan "Dibatalkan
   karena pembayaran <nomor membership> dibalik.", riwayat `CANCELLED` sumber `Billing`
   ber-`ReferenceId` membership yang dibalik. Bila hasil port `PaymentReceived`, tambah riwayat
   `REFUND_REQUESTED` (dana tercatat Perlu Refund). Membership yang dibalik berstatus `Scheduled`
   tidak punya turunan. Bila saat itu pasien punya `PendingPayment` lain (misalnya upgrade yang
   didaftarkan dari Aktif yang masih berjalan) → `NeedsReview` tanpa perubahan (`DSN-CRM-05`).
   Perpanjangan Terjadwal yang **dulu** sudah dibatalkan oleh upgrade ini tidak disentuh dan
   tetap di jalur refund (`CRM-ASM-003`).
   Lalu membership → `PendingPayment`. `PaymentDueAt` = `ReversedAt` + `PaymentDueDays`
   (7). `PeriodStartDate`, `ExpiredDate`, dan `ActivatedAt` dikosongkan. `IsActive` dan
   `IsPrimary` = `false`. `RowVersion` baru. Riwayat `FEE_PAYMENT_REVERSED` (dari status lama ke
   `PendingPayment`), sumber `Billing`, `ReferenceId` = `ReversedTenderId`, alasan "Pembayaran
   iuran dibalik pada <tanggal jam WIB>, kwitansi <nomor>." Simpan dulu, supaya index "satu
   Aktif per pasien" tidak bentrok di langkah 7.
7. Khusus upgrade: muat membership `PreviousPatientMembershipId`. Dipulihkan hanya bila statusnya
   `Upgraded` **dan** riwayat terbarunya `UPGRADED` ber-`ReferenceId` membership ini (`INV-14`).
   `ExpiredDate` ≥ hari ini WIB → `Active` (`IsActive`/`IsPrimary` = `true`). Sudah lewat →
   `Expired`. Riwayat `UPGRADE_REVERTED` pada membership lama, sumber `Billing`, `ReferenceId` =
   membership baru. Hasil `RevertedAndRestored`.
8. `SyncPatientProjectionAsync`, simpan, commit. Kembalikan `NewPaymentDueAt` supaya pengirim
   dapat menyamakan batas bayar tagihan (kewajiban pengirim, `DEC-CRM-007`).
9. Log aplikasi: `Audit` untuk `Reverted`/`RevertedAndRestored`, `Warning` untuk `NeedsReview`.
   Teks pesan memuat ID membership, ID tagihan, dan hasil. Tidak memuat nama pasien.

Keadaan `NeedsReview` hanya tersisa untuk `DSN-CRM-05` dan data yang tidak konsisten (misalnya
dua Aktif lama). Hasil itu tidak memperbaiki apa pun dan tidak diulang otomatis. Kasusnya tetap
tampak di rekap lewat tanda ketidaksesuaian (b) dan "Pembayaran Dibalik".

Saat pendaftaran yang dibalik dilunasi ulang, `ConfirmFeePaidAsync` yang sudah ada menghitung
periodenya: perpanjangan tanpa Aktif berjalan dimulai pada tanggal lunas (`CRM-ASM-004`,
`CRM-DEC-052`). Tidak ada perubahan di jalur pelunasan.

Contoh turunan (`CRM-DEC-051`): Gold hasil upgrade Aktif s.d. 1 Des 2027. Pada 10 Nov 2027 pasien
mendaftar perpanjangan Gold (Menunggu, belum dibayar). Pada 12 Nov pembayaran upgrade Gold dibalik.
Dalam satu transaksi: perpanjangan → `Cancelled` (`SupersededByReversal`), Gold →
`PendingPayment` batas 19 Nov, Silver lama yang berakhir 30 Apr 2027 → `Expired`.

Contoh lengkap (`CRM-DEC-049`): Silver Ibu Sari Aktif s.d. 30 Apr 2027. Upgrade Gold lunas lewat
transfer 2 Des 2026. Pada 4 Des 14.00 WIB transfer dibalik. Kabar diterima: Gold →
`PendingPayment` dengan batas 11 Des 14.00 WIB, Silver → `Active` s.d. 30 Apr 2027, proyeksi
pasien kembali Silver. Hasil `RevertedAndRestored`, `NewPaymentDueAt` = 11 Des 2026 14.00 WIB.
Pelunasan ulang 6 Des berjalan lewat `ConfirmFeePaidAsync` biasa, sehingga Silver `Upgraded`
lagi dan Gold Aktif 6 Des 2026 s.d. 5 Des 2027.

## 18. Rencana Migration dan Data Master Awal — Revisi 1b

**Migration:** tidak ada. Seluruh perubahan berada di kode dan konfigurasi.

| Master / pengaturan | Isi minimum | Sumber nilai |
|---|---|---|
| Role Access | Aksi `PatientMembership : ReadFeeRecap` dipasang ke jabatan petugas CRM dan supervisor, serta staf Finance bila owner menghendaki. POST Role Access menimpa seluruh set, jadi baca dulu lalu kirim ulang utuh | Owner rumah sakit (`CRM-DEC-041`) |
| `PatientMembership:FeeRecapExportMaxDays` | `366` | `S6-G-03` (`CONFIGURABLE_DEFAULT`). Dapat diubah tanpa ubah kode (perlu restart) |
| `PatientMembership:PaymentDueDays` | `7` (sudah ada) | Dipakai juga untuk batas bayar baru setelah pembalikan (`CRM-DEC-042`) |

Tanpa izin `ReadFeeRecap` di Role Access, menu Rekap tidak muncul bagi siapa pun kecuali
superadmin.

## 19. Yang Sengaja Tidak Dibuat — Tambahan

| Yang ditolak | Alasan |
|---|---|
| Tabel `PatMembershipFeeRecap` atau view basis data | Isinya sudah ada di dua context. Salinan menjadi basi saat pembalikan (`03-domain-architecture.md` `1b-D`). View basis data juga melanggar batas kepemilikan karena menggabungkan tabel dua modul di luar kode |
| Status membership "Perlu Refund" atau kolom penanda refund | Uang milik Billing (`INV-12`) |
| Kolom jumlah dana di `MstPatientMembership` | Sama dengan di atas |
| Endpoint rekap di controller Billing | Izinnya harus milik CRM (`CRM-DEC-041`) |
| Endpoint "sinkronkan pembalikan" untuk petugas | `CRM-DEC-047`: hanya kabar aktif dari Billing |
| Kategori batal baru untuk batal berdana | `1b-D`: memakai kategori yang ada. (Kategori `SupersededByReversal` dibuat untuk keadaan lain, yaitu pendaftaran turunan saat pembayaran induk dibalik, `CRM-DEC-051`) |
| Baris rekap per pembayaran | `CRM-DEC-037`: satu baris per pendaftaran |
| Nama kasir di rincian | `CRM-DEC-048` |
| Unduhan PDF | `CRM-DEC-044` |
| Pencarian rekap lengkap di Billing (kandidat 1 `AG-05`) | Bagian 12 |

## 20. Titik Sambung yang Menunggu Owner Lain dan Catatan Desain

| Arah | Kebutuhan dari sisi CRM | Status |
|---|---|---|
| Billing → CRM: kabar pembalikan (`J6`) | Memanggil `ApplyFeePaymentReversedAsync` setelah transaksi pembalikan tersimpan. Mengulang otomatis bila gagal (misalnya penanda "kabar pembalikan belum terkirim" di tagihan). Menyamakan `PaymentDueAt` tagihan dengan `NewPaymentDueAt`. **Mengosongkan `MembershipConfirmedAt`** pada pembalikan, karena `ConfirmChargeAsync` melewati tagihan yang sudah bertanda konfirmasi, sehingga pelunasan ulang tidak akan pernah mengaktifkan membership | **OPEN DECISION** `DEC-CRM-007` |
| Billing: tagihan berdana dibatalkan dan diterbitkan kredit dapat-dikembalikan | Status "Sudah Dikembalikan" di rekap (`S6-G-05`) menyusul | **OPEN DECISION** `DEC-CRM-006` |
| Billing: tanda tinjau untuk Dibayar Sebagian dengan membership Batal (`AG-09`) | Tidak dibutuhkan CRM. Rekap sudah menampakkannya | Ikut `DEC-CRM-006` |
| Billing → Finance: surat penerimaan iuran | Identitas yang perlu dibawa sudah tersedia di membership (nomor membership tidak berubah, `CRM-DEC-023`) | **OPEN DECISION** `DEC-CRM-009` |
| Accounting | — | **OPEN DECISION** `DEC-CRM-010` |

| ID | Catatan desain | Memblokir |
|---|---|---|
| `DSN-CRM-01` | ~~Pembalikan saat pasien sudah punya pendaftaran Menunggu Pembayaran atau Terjadwal lain~~ **Ditutup** oleh `CRM-DEC-051` (pass 5b): pendaftaran turunan ikut dibatalkan sistem (bagian 17 langkah 6) | Ditutup |
| `DSN-CRM-02` | Penajaman aturan "Perlu Refund" (bagian 15.3) **disetujui** owner (`CRM-DEC-053`) dan diselaraskan ke `03-domain-architecture.md` `1b-F` | Ditutup |
| `DSN-CRM-05` | Perpanjangan Terjadwal dibalik saat pasien sudah punya pendaftaran Menunggu Pembayaran lain (misalnya upgrade yang didaftarkan dari Aktif yang masih berjalan). Pendaftaran itu bukan turunan dari perpanjangan, jadi `CRM-DEC-051` tidak berlaku. Desain memilih fail-closed (`NeedsReview`). Contoh: Gold Aktif s.d. 12 Okt 2027, perpanjangan Terjadwal lunas 1 Okt, upgrade Platinum didaftarkan 2 Okt (Menunggu), lalu transfer perpanjangan dibalik 3 Okt | Tidak. Sangat jarang, tetap tampak di rekap |
| `DSN-CRM-03` | Index `(RegistrationType, JoinDate)` hanya bila uji beban menunjukkan perlu | Tidak |
| `DSN-CRM-04` | Pembalikan lintas bulan menggeser total rekap bulan lama (rekap selalu menampilkan keadaan terkini), sedangkan Finance mencatat pembalikan di bulan pembalikan. Pencocokan AC 32 dilakukan atas keadaan terkini dan perlu dijelaskan ke Finance saat `DEC-CRM-009`. Contoh: lunas 30 Nov, dibalik 2 Des, tidak dibayar ulang. Rekap November kini Rp 0, sedangkan Finance mencatat +Rp 2.400.000 November dan −Rp 2.400.000 Desember | Tidak bagi CRM |
| `RSK-CRM-01` | Pembatalan berdana tidak tahu ada tender kedua yang sedang berjalan, karena Billing memeriksa dana lebih dulu daripada tender berjalan (`CancelChargeAsync`). Bila tender itu berhasil sesudah membership batal, dana masuk ke tagihan, Billing menandainya untuk ditinjau, dan rekap menampilkan "Perlu Refund" sebesar dana penuh. Uang tidak hilang. Billing dapat menukar urutan pemeriksaan sebagai bagian `DEC-CRM-006` | Tidak |

---

# Revisi 2 — Perluasan Modul CRM (2026-12-15, `approved` `CRM-DEC-080`)

> Bagian ini menambah, tidak mengganti, revisi 1 dan 1b. Seluruh rancangan membership (bagian 1–20)
> tetap berlaku dan tidak dipindah (`CRM-DEC-055`). Revisi 2 merancang modul baru **Customer
> Relationship Management** di area Corporate untuk slice `S7`–`S14`. Status seluruh isi bagian ini
> `approved` oleh Yoga Aji Pratama, 2026-12-15 (`CRM-DEC-080`).

| Field | Nilai |
|---|---|
| Revisi desain | `2`, **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`) |
| Masukan keputusan | `CRM-DEC-054` s.d. `077`, `CRM-ASM-005` s.d. `007`, `AC-P6-01` s.d. `21`, `CRM-FE-007`, `CRM-FE-008` (`00-interview-decisions.md`, pass 6–6d) |
| Masukan kemampuan | `CRM-CAP-034` s.d. `061` (`01-existing-capability-map.md`, audit 2026-12-15) |
| Masukan arsitektur domain | `03-domain-architecture.md` revisi 2: `BC-CRM`, `DC-17` s.d. `38`, `AGG-CRM-01` s.d. `08`, `INV-CRM-01` s.d. `27`, `J9` s.d. `J17`, kesiapan **`DOMAIN_ARCHITECTURE_READY`** |
| Usulan yang dibawa (`PROPOSED`) | `G-03` s.d. `G-10`, `DSN-CRM-06` s.d. `13`, ditambah usulan desain baru `DSN-CRM-14` s.d. `20` (bagian 30). Tidak satu pun diperlakukan sebagai keputusan |
| Source SHA | BE `120cceed` (branch `yoga`), FE `e822eaef3` (branch `YogaV2`). Tidak berubah sejak audit pass 6 |
| Prasyarat implementasi | `CRM-OQ-016` (registry prefix `Crm`) sebelum model pertama; `CRM-OQ-019`, `021` (jabatan pemegang izin) saat pengisian Role Access |

## 21. Bounded Context dan Ownership — Revisi 2

| Context | Modul fisik | Aggregate root | Batas transaksi | Rollback |
|---|---|---|---|---|
| `BC-CRM` | `Areas/Corporate/CustomerRelationshipManagement/` (prefix `Crm`, usulan, `CRM-OQ-016`) | `CrmLead`, `CrmContactProfile`, `CrmInteraction`, `CrmServiceComplaint`, `CrmSurveyInvitation`, `CrmSurveyQuestionnaire`, `CrmFollowUpTask`, `CrmCampaign`, `CrmDataErasureRequest` | Satu perintah = satu transaksi pada satu aggregate, ditambah riwayatnya (`CrmStatusHistory`, `CrmServiceComplaintEvent`, `CrmContactProfileEvent`). Pemberitahuan staf dan email dikirim **sesudah commit** | Transaksi gagal dibatalkan utuh. Nomor dokumen yang sudah terbit tetap hangus (pola `NumberSeriesAllocator`, `DEC-PLT-008`) |
| `BC-MBR` | Tetap `Areas/HealthServices/PatientManagement/Membership/` | Seperti revisi 1/1b | Tidak berubah | Tidak berubah |

Batas antar-aggregate di dalam `BC-CRM` dijaga dengan aturan berikut:

1. Satu perintah tidak menulis dua aggregate dalam satu transaksi, **kecuali** tiga pengecualian yang
   tercatat:
   - tautan calon pasien yang ikut membuat profil kontak kosong pasien bila belum ada;
   - penyelesaian tugas "Periksa cara pulang" yang memasang Jangan dihubungi;
   - pemrosesan permintaan hapus.

   Ketiganya menyentuh data milik CRM saja dan wajib atomik agar tidak setengah jadi.
2. Akibat lintas aggregate yang boleh tertunda dikerjakan pekerjaan terjadwal yang idempoten. Contohnya:
   - skor survei rendah membuat pengingat;
   - Jangan dihubungi membatalkan pengingat terbuka.

   Contoh lain: jawaban survei NPS 3 tersimpan pukul 10.00, lalu pengingat "Skor survei rendah"
   terbentuk paling lambat pada putaran berikutnya. Bila pekerjaan itu berjalan dua kali, pengingat
   tetap satu karena kunci kejadiannya unik (`INV-CRM-16`).

Invariant `INV-CRM-01` s.d. `27` dijaga di service aggregate pemiliknya (bagian 23). Invariant yang
bisa dijaga basis data juga dipasang sebagai index unik atau CHECK (bagian 29 dan `erd/data-dictionary.md`).

## 22. Tabel Kepemilikan Data — Revisi 2

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
| --- | --- | :---: | --- |
| Pasien: identitas, kontak, `IsDeceased` | Patient Management (`MstPatient`) | Ya, baca saja (`J15`) | **Tidak**. CRM tidak menyimpan nomor atau email pasien (`CRM-DEC-065`) |
| Kunjungan: tanggal, jenis, unit, dokter, penjamin, status | Registration (`RegPatientEncounter`) | Ya, lewat proyeksi administratif (`DC-35`) | **Tidak**. Proyeksi tidak pernah memilih `ChiefComplaint` maupun `Notes` |
| Episode rawat inap: waktu keluar, cara pulang | Inpatient (`InpEpisode`) | Ya, baca saja (`J9`) | Tidak |
| Membership, iuran, rekap | Patient Membership (`MstPatientMembership` dan revisi 1b) | Ya, baca saja (`J10`, Dashboard) | Tidak (`CRM-DEC-055`) |
| Departemen, unit organisasi, penempatan pengguna | HR master (`MstDepartment`, `MstOrganizationUnit`, `AspNetUserOrganization`) | Ya, baca saja (`J16`) | Tidak |
| Unit layanan (poli, IGD, bangsal) | Health Services master (`MstServiceUnit`) | Ya, baca saja | Tidak |
| Kalender kerja dan hari libur | HR master (`MstWorkCalendar`, `MstHoliday`) | Ya, baca saja (`DC-26`) | Tidak |
| Notifikasi staf dalam aplikasi | HR (`HrdNotification`, `HrdNotificationService`) | Ya, lewat adapter (`J11`) | Tidak |
| Pengirim email | Platform (`SmtpEmailSender`) | Ya (`J12`) | Tidak. CRM hanya mencatat percobaan kirim miliknya (`CrmEmailAttempt`) |
| Deret nomor dokumen | Platform (`NumberSeriesAllocator`) | Ya | Tidak |
| Kebijakan izin | Platform (`SysAccessPolicies`, `[AccessPermission]`) | Ya | Tidak |
| Pengaduan dan keluhan **staf** | HR (`EmployeeGrievance`, `WhistleblowerCase`) | **Tidak** | Tidak; aktor dan kerahasiaan berbeda (`CRM-CAP-041`) |
| Instrumen klinis | Clinical (`ClinicalInstrumentDefinitionEngine`) | **Tidak** | Tidak; berisi data klinis (`CRM-CAP-042`, `CRM-DEC-056`) |
| Laporan dan investigasi IKP | Mutu/PMKP (belum ada) | Tidak | Tidak. CRM menyimpan nomor rujukan teks saja (`CRM-DEC-061`) |
| Calon pasien, interaksi, profil kontak, persetujuan promosi, tanda kontak | **CRM** | Ya | **Ya, baru** (`DC-17` s.d. `22`) |
| Pengaduan pasien beserta riwayat dan jawaban unit | **CRM** | Ya | **Ya, baru** (`DC-23` s.d. `25`) |
| Kuesioner, undangan, jawaban survei | **CRM** | Ya | **Ya, baru** (`DC-27`, `29`, `30`) |
| Pengingat | **CRM** | Ya | **Ya, baru** (`DC-31`) |
| Kampanye, penerima, peserta | **CRM** | Ya | **Ya, baru** (`DC-32`, `33`) |
| Permintaan hapus data | **CRM** | Ya | **Ya, baru** (`DC-34`) |
| Pengaturan CRM, kategori pengaduan, target tingkat, jenis kegiatan kampanye | **CRM** (master) | Ya | **Ya, baru** (`DC-25`, `G-06`, `DSN-CRM-15`) |

## 23. Class Diagram — Revisi 2

Diagram dipecah per kelompok proses agar setiap diagram muat dalam satu layar. Field yang tampil hanya
kunci, status, dan field yang dipakai aturan bisnis. Field lengkap ada di `erd/data-dictionary.md`.

### 23.1 Pengaduan

```mermaid
classDiagram
    class CrmServiceComplaint {
        +Guid Id
        +string ComplaintNumber
        +CrmComplaintReporterType ReporterType
        +Guid? PatientId
        +Guid CategoryId
        +CrmComplaintLevel Level
        +CrmComplaintStatus Status
        +Guid? ResponsibleDepartmentId
        +DateTime ReceivedAt
        +DateTime? InitialResponseDueAt
        +DateTime ResolutionDueAt
        +bool IsSuspectedIncident
        +Guid? ParentComplaintId
        +Guid? DuplicateOfComplaintId
        +Guid RowVersion
    }
    class CrmServiceComplaintEvent {
        +Guid Id
        +Guid ComplaintId
        +CrmComplaintEventType EventType
        +string FromValue
        +string ToValue
        +Guid? ActorUserId
    }
    class CrmServiceComplaintResponse {
        +Guid Id
        +Guid ComplaintId
        +Guid DepartmentId
        +CrmComplaintResponseReview ReviewOutcome
    }
    class MstCrmComplaintCategory {
        +Guid Id
        +string CategoryCode
    }
    class MstCrmComplaintLevelTarget {
        +CrmComplaintLevel Level
        +int ResolutionTargetValue
        +CrmTargetUnit ResolutionTargetUnit
    }
    class CrmServiceComplaintService
    class CrmServiceComplaintUnitService
    class CrmWorkingDayCalculator
    class CrmStaffNotifier
    CrmServiceComplaint "1" --> "1..*" CrmServiceComplaintEvent : riwayat
    CrmServiceComplaint "1" --> "0..*" CrmServiceComplaintResponse : jawaban unit
    CrmServiceComplaint "0..*" --> "0..1" CrmServiceComplaint : lanjutan dari / duplikat dari
    MstCrmComplaintCategory "1" --> "0..*" CrmServiceComplaint : kategori
    CrmServiceComplaintService ..> CrmWorkingDayCalculator : hitung target
    CrmServiceComplaintService ..> CrmStaffNotifier : IKP, eskalasi, Terlambat
    CrmServiceComplaintUnitService ..> CrmServiceComplaint : jawab
```

### 23.2 Survei

```mermaid
classDiagram
    class CrmSurveyQuestionnaire {
        +Guid Id
        +string QuestionnaireCode
        +int VersionNumber
        +CrmArrivalType ArrivalType
        +CrmQuestionnaireStatus Status
    }
    class CrmSurveyQuestion {
        +Guid Id
        +Guid QuestionnaireId
        +string QuestionCode
        +CrmSurveyAnswerType AnswerType
        +int? IkmElementNumber
    }
    class CrmSurveyInvitation {
        +Guid Id
        +CrmArrivalType ArrivalType
        +Guid? EncounterId
        +Guid? InpatientEpisodeId
        +Guid? PatientId
        +Guid QuestionnaireId
        +string TokenHash
        +CrmSurveyInvitationStatus Status
        +DateTime ScheduledSendAt
        +DateTime ExpiresAt
    }
    class CrmSurveyResponse {
        +Guid Id
        +Guid InvitationId
        +CrmSurveyFillChannel FillChannel
        +int? NpsScore
        +decimal? IkmScore
        +bool IsLowScore
    }
    class CrmSurveyAnswer {
        +Guid ResponseId
        +Guid QuestionId
    }
    class CrmArrivalReader
    class CrmSurveyInvitationService
    class CrmSurveyResponseService
    CrmSurveyQuestionnaire "1" --> "1..*" CrmSurveyQuestion : berisi
    CrmSurveyQuestionnaire "1" --> "0..*" CrmSurveyInvitation : dipakai
    CrmSurveyInvitation "1" --> "0..1" CrmSurveyResponse : dijawab sekali
    CrmSurveyResponse "1" --> "1..*" CrmSurveyAnswer : jawaban per pertanyaan
    CrmSurveyInvitationService ..> CrmArrivalReader : kedatangan selesai
    CrmSurveyResponseService ..> CrmSurveyInvitation : kunci sekali isi
```

### 23.3 Calon pasien, profil, interaksi, dan permintaan hapus

```mermaid
classDiagram
    class CrmLead {
        +Guid Id
        +string LeadNumber
        +CrmLeadSource Source
        +CrmLeadStatus Status
        +Guid? LinkedPatientId
        +Guid? SourceCampaignId
        +bool IsAnonymized
    }
    class CrmContactProfile {
        +Guid Id
        +CrmSubjectType SubjectType
        +Guid? PatientId
        +Guid? LeadId
        +CrmContactChannel? PreferredChannel
        +bool IsDoNotContact
        +bool IsDoNotContactPermanent
        +bool NeedsContactUpdate
        +bool IsAnonymized
    }
    class CrmPromotionConsent {
        +Guid ProfileId
        +CrmContactChannel Channel
        +bool IsGranted
        +DateTime RecordedAt
    }
    class CrmContactProfileEvent {
        +Guid ProfileId
        +CrmContactProfileEventType EventType
    }
    class CrmContactProfileLabel {
        +Guid ProfileId
        +string Label
    }
    class CrmInteraction {
        +Guid Id
        +CrmSubjectType SubjectType
        +Guid? PatientId
        +Guid? LeadId
        +CrmInteractionChannel Channel
        +Guid? CorrectsInteractionId
    }
    class CrmDataErasureRequest {
        +Guid Id
        +string RequestNumber
        +CrmSubjectType SubjectType
        +CrmErasureStatus Status
    }
    class CrmContactEligibilityService
    CrmContactProfile "1" --> "0..*" CrmPromotionConsent : riwayat persetujuan
    CrmContactProfile "1" --> "0..*" CrmContactProfileEvent : riwayat tanda
    CrmContactProfile "1" --> "0..*" CrmContactProfileLabel : label segmen
    CrmLead "1" --> "0..1" CrmContactProfile : profil
    CrmLead "1" --> "0..*" CrmInteraction : interaksi
    CrmInteraction "0..*" --> "0..1" CrmInteraction : koreksi atas
    CrmDataErasureRequest ..> CrmContactProfile : anonimkan
    CrmContactEligibilityService ..> CrmContactProfile : boleh dihubungi
```

### 23.4 Pengingat dan kampanye

```mermaid
classDiagram
    class CrmFollowUpTask {
        +Guid Id
        +CrmFollowUpTaskType TaskType
        +CrmSubjectType? SubjectType
        +Guid? PatientId
        +Guid? LeadId
        +string TriggerKey
        +DateOnly DueDate
        +CrmFollowUpTaskStatus Status
        +Guid? ClaimedByUserId
        +bool IsAgainstMedicalAdvice
    }
    class CrmCampaign {
        +Guid Id
        +string CampaignNumber
        +Guid ActivityTypeId
        +CrmCampaignStatus Status
        +string SegmentCriteriaJson
        +Guid? ApprovedByUserId
    }
    class CrmCampaignRecipient {
        +Guid CampaignId
        +CrmSubjectType SubjectType
        +CrmCampaignChannel Channel
        +CrmCampaignRecipientStatus Status
    }
    class CrmCampaignParticipant {
        +Guid CampaignId
        +Guid? PatientId
        +Guid? LeadId
    }
    class MstCrmCampaignActivityType
    class CrmCampaignSegmentService
    class CrmCampaignDeliveryService
    class CrmSchedulerHostedService
    CrmCampaign "1" --> "0..*" CrmCampaignRecipient : penerima per saluran
    CrmCampaign "1" --> "0..*" CrmCampaignParticipant : peserta
    MstCrmCampaignActivityType "1" --> "0..*" CrmCampaign : jenis kegiatan
    CrmCampaignDeliveryService ..> CrmContactEligibilityService : nilai ulang saat kirim
    CrmSchedulerHostedService ..> CrmFollowUpTask : buat atau batalkan otomatis
```

### 23.5 Bersama dan master

```mermaid
classDiagram
    class MstCrmSetting {
        +string SettingCode
        +int InitialResponseHours
        +int SurveyLinkValidityDays
        +int SurveySendDelayMinutes
        +int LowNpsMax
        +int LowIkmItemMax
    }
    class CrmStatusHistory {
        +CrmStatusHistoryAggregate AggregateType
        +Guid AggregateId
        +int? FromStatus
        +int ToStatus
    }
    class CrmEmailAttempt {
        +CrmEmailSourceType SourceType
        +Guid SourceId
        +CrmEmailAttemptOutcome Outcome
    }
    class CrmJobCheckpoint {
        +string JobName
        +DateTime? LastProcessedAt
    }
    class CrmPatientReadService
    class CrmRecipientResolver
    class CrmEmailDispatcher
    CrmEmailDispatcher ..> CrmEmailAttempt : catat percobaan
    CrmStaffNotifier ..> CrmRecipientResolver : pemegang izin
```

## 24. Penjelasan Setiap Class — Revisi 2

Seluruh path di bawah relatif terhadap root `NewQuilvianSystemBackend`. `CRM/` adalah singkatan untuk
`Areas/Corporate/CustomerRelationshipManagement/`, dan `CFG/` untuk
`Repositories/Configurations/Corporate/CustomerRelationshipManagement/`. Setiap model memiliki satu
berkas configuration bernama `<Model>Configuration.cs` di `CFG/<Submodul>/`.

### 24.1 Model master

| Aspek | `MstCrmComplaintCategory` | `MstCrmComplaintLevelTarget` | `MstCrmCampaignActivityType` | `MstCrmSetting` |
|---|---|---|---|---|
| **Status** | `Baru` | `Baru` | `Baru` | `Baru` |
| **Lokasi file** | `CRM/MasterData/Models/MstCrmComplaintCategory.cs` | `CRM/MasterData/Models/MstCrmComplaintLevelTarget.cs` | `CRM/MasterData/Models/MstCrmCampaignActivityType.cs` | `CRM/MasterData/Models/MstCrmSetting.cs` |
| Kategori | Master | Master | Master | Master (satu baris) |
| Tanggung jawab utama | Daftar kategori pengaduan yang dapat diubah (`G-06`) | Warna dan target selesai per tingkat (`CRM-DEC-059`). Tiga baris tetap: Hijau, Kuning, Merah | Daftar jenis kegiatan kampanye (`DSN-CRM-15`) | Seluruh angka yang dapat diatur: tanggapan awal, jeda dan jendela kirim survei, masa berlaku tautan, batas skor rendah, hari pemicu pengingat, kalender kerja |
| Field penting | `CategoryCode`, `CategoryName`, `SortOrder`, `IsActive` | `Level` (unik), `DisplayName`, `ColorHex`, `ResolutionTargetValue`, `ResolutionTargetUnit`, `EscalateToManagement` | `ActivityTypeCode`, `ActivityTypeName`, `IsActive` | `SettingCode` (unik, `DEFAULT`), lihat kamus data |
| Relasi | Dirujuk `CrmServiceComplaint.CategoryId` | Dibaca saat pengaduan diterima dan tingkatnya diubah | Dirujuk `CrmCampaign.ActivityTypeId` | Dibaca hampir semua service CRM |
| Pemakaian dalam alur | Petugas CRM memilih kategori saat mencatat pengaduan | Sistem menghitung `ResolutionDueAt` | Penyusun kampanye memilih jenis | Admin CRM mengubah angka di layar pengaturan |
| Catatan desain | Kategori nonaktif tidak bisa dipilih, tetapi tetap tampil di pengaduan lama | Nilai **MUST NOT** di-hardcode di controller atau frontend. Perubahan target hanya berlaku untuk pengaduan yang diterima sesudahnya | — | Satu baris. Perubahan tercatat di audit logger |
| Ekuivalen model lama | — | — | — | — |

Controller master `CRM/MasterData/Controllers/CrmMasterDataController.cs` (**Baru**) memakai
`CrmMasterDataService` (**Baru**, `CRM/MasterData/Services/`). Service ini membuka transaksi per
perintah ubah dan dipanggil controller master. Benih awal ditulis `CrmMasterDataSeeder` (**Baru**,
`CRM/MasterData/Seeders/`, hosted service seperti `AssetMasterDataSeeder`, hanya menyisipkan baris yang
belum ada).

> **Catatan lokasi master.** `backend-structure-rules.md` menulis master di `Areas/<Domain>/MasterData/Models/`.
> Area Corporate tidak punya folder `MasterData` tingkat area. Modul Corporate terbaru (Asset Management)
> menaruh master di folder modulnya: `Areas/Corporate/AssetManagement/MasterData/Models/MstAsset*.cs`.
> CRM mengikuti pola nyata Corporate ini. Penyimpangan ini tidak dianggap utang teknis baru.

### 24.2 Model transaksi — Pengaduan

| Aspek | `CrmServiceComplaint` | `CrmServiceComplaintEvent` | `CrmServiceComplaintResponse` |
|---|---|---|---|
| **Status** | `Baru` | `Baru` | `Baru` |
| **Lokasi file** | `CRM/ServiceComplaint/Models/CrmServiceComplaint.cs` | `CRM/ServiceComplaint/Models/CrmServiceComplaintEvent.cs` | `CRM/ServiceComplaint/Models/CrmServiceComplaintResponse.cs` |
| Kategori | Transaksi (aggregate root `AGG-CRM-03`) | Transaksi, hanya bertambah | Transaksi |
| Tanggung jawab utama | Satu pengaduan dari diterima sampai Selesai: pelapor, saluran, kategori, tingkat, unit, target waktu, Diduga IKP, penyampaian hasil | Riwayat setiap perubahan: tingkat, unit, IKP, tanggapan awal, koreksi isi, penutupan, dan pemberitahuan terkirim | Satu jawaban unit. Bila dikembalikan CRM, unit menulis jawaban baru dan jawaban lama tetap tersimpan |
| Field penting | Lihat diagram 23.1 dan kamus data | `EventType`, `FromValue`, `ToValue`, `Reason`, `ActorUserId`, `OccurredAt`, `PreviousContent` (hanya koreksi isi) | `DepartmentId`, `Cause`, `ActionTaken`, `Resolution`, `RespondedByUserId`, `ReviewOutcome`, `ReturnReason` |
| Relasi | `PatientId` → `MstPatient` (opsional); `CategoryId` → `MstCrmComplaintCategory`; `ResponsibleDepartmentId` → `MstDepartment`; `ParentComplaintId`, `DuplicateOfComplaintId` → diri sendiri | `ComplaintId` → `CrmServiceComplaint` | `ComplaintId` → `CrmServiceComplaint`; `DepartmentId` → `MstDepartment` |
| Pemakaian dalam alur | Dibuat petugas CRM saat pengaduan masuk; diubah sepanjang alur `CRM-DEC-060` | Ditulis otomatis oleh service setiap perintah | Ditulis unit dari kotak masuk unitnya |
| Catatan desain | **Nama tidak memakai `Complaint` polos** (`CRM-CAP-041`): di source, kata itu berarti keluhan klinis. `ReceivedAt` tidak pernah berubah (`INV-CRM-07`). `InitialResponseDueAt` kosong untuk pelapor anonim (`DSN-CRM-09`). Tanda Terlambat **tidak disimpan**; dihitung dari waktu (bagian 25.2) | Tidak boleh diubah atau dihapus | Unit hanya dapat menulis jawaban untuk pengaduan berstatus Diteruskan di departemennya |
| Ekuivalen model lama | — | — | — |

### 24.3 Model transaksi — Survei

| Aspek | `CrmSurveyQuestionnaire` | `CrmSurveyQuestion` | `CrmSurveyInvitation` | `CrmSurveyResponse` | `CrmSurveyAnswer` |
|---|---|---|---|---|---|
| **Status** | `Baru` | `Baru` | `Baru` | `Baru` | `Baru` |
| **Lokasi file** | `CRM/Survey/Models/CrmSurveyQuestionnaire.cs` | `CRM/Survey/Models/CrmSurveyQuestion.cs` | `CRM/Survey/Models/CrmSurveyInvitation.cs` | `CRM/Survey/Models/CrmSurveyResponse.cs` | `CRM/Survey/Models/CrmSurveyAnswer.cs` |
| Kategori | Transaksi berversi (`AGG-CRM-08`) | Bagian kuesioner | Transaksi (`AGG-CRM-04`) | Bagian undangan | Bagian jawaban |
| Tanggung jawab utama | Satu versi kuesioner untuk satu jenis kedatangan | Satu pertanyaan: 9 unsur IKM (skala 1–4), NPS 0–10, atau isian bebas | Hak satu kedatangan untuk disurvei sekali | Satu-satunya jawaban untuk satu undangan, beserta skor hasil hitung | Nilai per pertanyaan |
| Field penting | `QuestionnaireCode`, `VersionNumber`, `ArrivalType`, `Status` | `QuestionCode`, `QuestionText`, `AnswerType`, `IkmElementNumber`, `IsRequired`, `SortOrder` | `ArrivalType`, `EncounterId`/`InpatientEpisodeId`, `PatientId`, `ServiceUnitId`, `ArrivalCompletedAt`, `TokenHash`, `Status`, `ScheduledSendAt`, `ExpiresAt` | `FillChannel`, `SubmittedAt`, `OpenedByUserId`, `NpsScore`, `IkmScore`, `IsLowScore`, salinan `ArrivalType`/`ServiceUnitId`/`ArrivalDate` | `LikertValue`, `NpsValue`, `TextValue` |
| Relasi | Punya banyak pertanyaan | Milik satu kuesioner | → `RegPatientEncounter` atau `InpEpisode`; → `MstPatient`; → kuesioner | → undangan (unik) | → jawaban, → pertanyaan |
| Pemakaian dalam alur | Admin CRM menyusun versi baru lalu mengaktifkannya | — | Dibuat pekerjaan terjadwal setelah kedatangan selesai (`J9`) | Ditulis saat pasien mengirim survei lewat email atau tablet | — |
| Catatan desain | Versi yang sudah punya jawaban tidak dapat diubah (`INV-CRM-26`). Satu versi Aktif per jenis kedatangan (`INV-CRM-27`, index unik tersaring) | Kode `U1`–`U9` untuk unsur IKM, `NPS`, `KOMENTAR` | Token **tidak disimpan**, hanya hash SHA-256-nya (`DSN-CRM-19`). Index unik tersaring per `EncounterId` dan per `InpatientEpisodeId` (`INV-CRM-13`). Anonimisasi mengosongkan `PatientId`, `EncounterId`, `InpatientEpisodeId` (`DSN-CRM-11`) | Index unik `InvitationId` (`INV-CRM-14`). Salinan unit, jenis, dan tanggal menjaga statistik tetap utuh setelah anonimisasi | Index unik `(ResponseId, QuestionId)` |
| Ekuivalen model lama | — | — | — | — | — |

### 24.4 Model transaksi — Pengingat, calon pasien, profil, kampanye, hapus

| Model | **Status** | **Lokasi file** | Tanggung jawab utama | Catatan desain |
|---|---|---|---|---|
| `CrmFollowUpTask` | `Baru` | `CRM/FollowUp/Models/CrmFollowUpTask.cs` | Satu tugas tindak lanjut (`AGG-CRM-05`) | `TriggerKey` unik tersaring untuk tugas otomatis (`INV-CRM-16`). Subjek wajib, **kecuali** jenis `ComplaintDue` untuk pengaduan anonim (pengaduan menjadi sumbernya). `IsAgainstMedicalAdvice` menandai naskah APS (`CRM-DEC-073`) |
| `CrmLead` | `Baru` | `CRM/Lead/Models/CrmLead.cs` | Calon pasien (`AGG-CRM-01`) | Nama, telepon, nomor WA, email **milik CRM** karena orang ini belum punya No. RM. `LinkedPatientId` diisi sekali (`INV-CRM-01`). Setelah dianonimkan, kolom pengenal ditimpa teks tetap |
| `CrmContactProfile` | `Baru` | `CRM/ContactProfile/Models/CrmContactProfile.cs` | Profil kontak satu subjek (`AGG-CRM-02`) | Tepat satu dari `PatientId`/`LeadId` (CHECK). Unik per subjek. Tidak menyimpan nomor pasien. `ContactFingerprint` = hash nomor telepon, nomor WA, dan email master pasien saat tanda Perlu Pembaruan dipasang. Tanda hilang otomatis bila hash berubah (`INV-CRM-06`) |
| `CrmContactProfileLabel` | `Baru` | `CRM/ContactProfile/Models/CrmContactProfileLabel.cs` | Label segmen administratif | Unik `(ProfileId, Label)`. Teks bebas pendek, contoh "Peserta senam jantung". Validasi menolak kata kunci klinis yang terdaftar di pengaturan (`VAL-58`) |
| `CrmContactProfileEvent` | `Baru` | `CRM/ContactProfile/Models/CrmContactProfileEvent.cs` | Riwayat tanda dan preferensi | Hanya bertambah |
| `CrmPromotionConsent` | `Baru` | `CRM/ContactProfile/Models/CrmPromotionConsent.cs` | Riwayat beri/cabut persetujuan promosi per saluran | Hanya bertambah (`INV-CRM-04`). Keadaan terkini = catatan terakhir per saluran. Tidak ikut dianonimkan |
| `CrmInteraction` | `Baru` | `CRM/ContactProfile/Models/CrmInteraction.cs` | Satu catatan kontak (`DC-22`) | Tepat satu dari `PatientId`/`LeadId`. Koreksi = baris baru dengan `CorrectsInteractionId` |
| `CrmDataErasureRequest` | `Baru` | `CRM/ContactProfile/Models/CrmDataErasureRequest.cs` | Permintaan hapus data (`AGG-CRM-07`) | Diproses sekali. Tidak menyalin data yang dihapus |
| `CrmCampaign` | `Baru` | `CRM/Campaign/Models/CrmCampaign.cs` | Kampanye (`AGG-CRM-06`) | Isi pesan dan `SegmentCriteriaJson` terkunci sejak Disetujui (`INV-CRM-20`). `ApprovedByUserId` ≠ `CreateBy` (`INV-CRM-19`, diperiksa service dan CHECK) |
| `CrmCampaignRecipient` | `Baru` | `CRM/Campaign/Models/CrmCampaignRecipient.cs` | Satu penerima per saluran | Unik `(CampaignId, SubjectType, SubjectId, Channel)`. Dibentuk saat kampanye dimulai, lalu dinilai ulang saat dikirim (`INV-CRM-21`) |
| `CrmCampaignParticipant` | `Baru` | `CRM/Campaign/Models/CrmCampaignParticipant.cs` | Peserta yang hadir | Peserta tanpa No. RM dibuatkan `CrmLead` bersumber Kampanye (`CRM-DEC-064`) |

### 24.5 Model bersama

| Model | **Status** | **Lokasi file** | Tanggung jawab utama | Catatan desain |
|---|---|---|---|---|
| `CrmStatusHistory` | `Baru` | `CRM/Common/Models/CrmStatusHistory.cs` | Riwayat status calon pasien, pengingat, kampanye, permintaan hapus, dan kuesioner | Satu tabel bersama, dibedakan `AggregateType`. Pengaduan dan profil punya tabel riwayat sendiri karena isinya lebih kaya |
| `CrmEmailAttempt` | `Baru` | `CRM/Common/Models/CrmEmailAttempt.cs` | Satu percobaan kirim email (undangan survei atau penerima kampanye) | Tidak menyimpan alamat email maupun isi pesan |
| `CrmJobCheckpoint` | `Baru` | `CRM/Common/Models/CrmJobCheckpoint.cs` | Penanda waktu terakhir yang sudah diproses tiap pekerjaan terjadwal | Unik `JobName`. Membaca ulang dengan tumpang-tindih 10 menit, dan aman karena kunci kejadian unik |

### 24.6 Service

| Service | **Status** | **Lokasi file** | Fungsi utama | Dipanggil oleh | Membuka transaksi |
|---|---|---|---|---|---|
| `CrmContactEligibilityService` | Baru | `CRM/Common/Services/CrmContactEligibilityService.cs` | `DC-21`: menilai subjek × jenis pesan × saluran × waktu. Menolak bila `IsDeceased`, Jangan dihubungi, anonim, alamat kosong, atau promosi tanpa persetujuan saluran itu. Mengembalikan alasan (`CrmContactBlockReason`) | Survei, pengingat, kampanye, daftar kerja WA | Tidak (baca) |
| `CrmWorkingDayCalculator` | Baru | `CRM/Common/Services/CrmWorkingDayCalculator.cs` | `DC-26`: tambah N hari kerja dari suatu waktu WIB memakai kalender kerja bawaan (`DSN-CRM-10`) | Pengaduan | Tidak |
| `CrmRecipientResolver` | Baru | `CRM/Common/Services/CrmRecipientResolver.cs` | `DC-37`: daftar pengguna aktif pemegang `Resource : Action`, dari `SysAccessPolicies` × `AspNetUserOrganization` aktif dan berlaku. Penempatan sekunder ikut dihitung, sama seperti pemeriksaan izin | `CrmStaffNotifier` | Tidak |
| `CrmStaffNotifier` | Baru | `CRM/Common/Services/CrmStaffNotifier.cs` | `J11`: memanggil `HrdNotificationService.NotifyUsersAsync` dengan `DedupKey` per kejadian, lalu mengembalikan jumlah penerima. Bila jumlahnya nol, pemanggil memasang peringatan dan mengirim ke `Supervise` (`CRM-DEC-074`) | Pengaduan, kampanye | Tidak (HR menulis sendiri) |
| `CrmPatientReadService` | Baru | `CRM/Common/Services/CrmPatientReadService.cs` | `J15` dan `DC-35`: identitas dan kontak pasien baca-saja, pencarian No. RM/NIK/telepon/**nomor WA**, dan riwayat kunjungan administratif tanpa `ChiefComplaint`/`Notes` | Profil, calon pasien, pengaduan | Tidak |
| `CrmArrivalReader` | Baru | `CRM/Common/Services/CrmArrivalReader.cs` | `DC-28` dan `J9`: kedatangan selesai sesuai `CRM-DEC-071` (aturan bagian 26.1) | Undangan survei, pengingat pasca pulang | Tidak |
| `CrmEmailDispatcher` | Baru | `CRM/Common/Services/CrmEmailDispatcher.cs` | `J12`: kirim lewat `SmtpEmailSender` lalu catat `CrmEmailAttempt` | Survei, kampanye | Ya (catat percobaan) |
| `CrmDepartmentScopeService` | Baru | `CRM/Common/Services/CrmDepartmentScopeService.cs` | Daftar departemen pengguna yang pasangan departemen-jabatannya memegang suatu izin. Dipakai kotak masuk unit (`DSN-CRM-07`) dan tablet survei (`DSN-CRM-13`) | Unit pengaduan, tablet | Tidak |
| `CrmNumberingService` | Baru | `CRM/Common/Services/CrmNumberingService.cs` | Nomor `PGD-`, `CPS-`, `KMP-`, `PHD-` lewat `NumberSeriesAllocator` | Service pembuat | Tidak (di dalam transaksi pemanggil) |
| `CrmStatusHistoryWriter` | Baru | `CRM/Common/Services/CrmStatusHistoryWriter.cs` | Menambah baris `CrmStatusHistory` | Service aggregate | Tidak |
| `CrmServiceComplaintService` | Baru | `CRM/ServiceComplaint/Services/CrmServiceComplaintService.cs` | Seluruh perintah petugas CRM atas pengaduan (bagian 25) | `CrmServiceComplaintsController` | Ya |
| `CrmServiceComplaintUnitService` | Baru | `CRM/ServiceComplaint/Services/CrmServiceComplaintUnitService.cs` | Kotak masuk dan jawaban unit, dibatasi departemen | `CrmServiceComplaintUnitController` | Ya |
| `CrmServiceComplaintQueryService` | Baru | `CRM/ServiceComplaint/Services/CrmServiceComplaintQueryService.cs` | Daftar, detail, ringkasan, daftar Diduga IKP, daftar eskalasi; menghitung tanda Terlambat | Controller pengaduan | Tidak |
| `CrmSurveyQuestionnaireService` | Baru | `CRM/Survey/Services/CrmSurveyQuestionnaireService.cs` | Susun, ubah draf, aktifkan, gantikan | `CrmSurveyQuestionnairesController` | Ya |
| `CrmSurveyInvitationService` | Baru | `CRM/Survey/Services/CrmSurveyInvitationService.cs` | Bentuk undangan dari kedatangan, jadwalkan, kirim email, kedaluwarsakan, batalkan | Scheduler | Ya |
| `CrmSurveyResponseService` | Baru | `CRM/Survey/Services/CrmSurveyResponseService.cs` | Terima jawaban dari tautan publik dan tablet; hitung NPS, IKM (`G-09`), skor rendah (`CRM-ASM-007`) | Controller publik dan tablet | Ya |
| `CrmSurveyResultQueryService` | Baru | `CRM/Survey/Services/CrmSurveyResultQueryService.cs` | Hasil gabungan dan daftar bernama | `CrmSurveyResultsController` | Tidak |
| `CrmFollowUpTaskService` | Baru | `CRM/FollowUp/Services/CrmFollowUpTaskService.cs` | Buat manual, ambil, pindahkan, selesaikan, batalkan; `EnsureAutomaticAsync(triggerKey, …)` untuk pemicu | Controller, scheduler | Ya |
| `CrmFollowUpTriggerService` | Baru | `CRM/FollowUp/Services/CrmFollowUpTriggerService.cs` | Lima pemicu `CRM-DEC-063`, tugas Periksa cara pulang (`CRM-DEC-072`), pembatalan otomatis (`DSN-CRM-08`) | Scheduler | Ya, per tugas |
| `CrmLeadService` | Baru | `CRM/Lead/Services/CrmLeadService.cs` | Catat, ubah, ubah status, saran pasien, tautkan, Tidak Berminat | `CrmLeadsController` | Ya |
| `CrmInteractionService` | Baru | `CRM/ContactProfile/Services/CrmInteractionService.cs` | Catat dan koreksi interaksi; status calon pasien Baru → Dihubungi saat interaksi pertama | Controller calon pasien dan profil | Ya |
| `CrmContactProfileService` | Baru | `CRM/ContactProfile/Services/CrmContactProfileService.cs` | Preferensi, label, persetujuan, Jangan dihubungi, Perlu Pembaruan, dan penyusunan profil pasien | `CrmContactProfilesController` | Ya |
| `CrmDataErasureService` | Baru | `CRM/ContactProfile/Services/CrmDataErasureService.cs` | Catat, proses (anonimisasi `CRM-DEC-077`), tolak | `CrmDataErasureRequestsController` | Ya, satu transaksi untuk seluruh anonimisasi |
| `CrmCampaignService` | Baru | `CRM/Campaign/Services/CrmCampaignService.cs` | Siklus hidup kampanye dan empat mata | `CrmCampaignsController` | Ya |
| `CrmCampaignSegmentService` | Baru | `CRM/Campaign/Services/CrmCampaignSegmentService.cs` | Menerjemahkan kriteria administratif menjadi daftar subjek; pratinjau jumlah | Kampanye | Tidak |
| `CrmCampaignDeliveryService` | Baru | `CRM/Campaign/Services/CrmCampaignDeliveryService.cs` | Bentuk penerima saat Mulai, kirim email per batch, daftar kerja WA, catat terkirim manual, coba ulang | Controller, scheduler | Ya, per batch atau per penerima |
| `CrmDashboardService` | Baru | `CRM/Analytics/Services/CrmDashboardService.cs` | Angka gabungan (`DC-36`) | `CrmDashboardController` | Tidak |
| `CrmReportService` | Baru | `CRM/Analytics/Services/CrmReportService.cs` | Laporan `G-10` | `CrmReportsController` | Tidak |
| `CrmReportWorkbook` | Baru | `CRM/Analytics/Services/CrmReportWorkbook.cs` | Excel dengan baris keterangan filter (pola `PatientMembershipFeeRecapWorkbook`) | `CrmReportService` | Tidak |
| `CrmSchedulerHostedService` | Baru | `CRM/Common/Workers/CrmSchedulerHostedService.cs` | Satu putaran tiap `IntervalMinutes` (bawaan 5): undangan survei, kirim email, kedaluwarsa, pemicu pengingat, tanda Terlambat dan pemberitahuan, pembatalan otomatis, email kampanye, hapus tanda Perlu Pembaruan | `Program.cs` dalam blok `runBackgroundJobs` | Ya, per langkah |
| `CustomerRelationshipManagementServiceCollectionExtensions` | Baru | `CRM/CustomerRelationshipManagementServiceCollectionExtensions.cs` | `AddCustomerRelationshipManagement(configuration)`: mendaftarkan service `AddScoped`, options, seeder | `Program.cs` | — |
| `HrdNotificationService` | Sudah ada | `Areas/Corporate/HumanResource/HrServiceManagement/Services/HrdNotificationService.cs` | Dipakai `NotifyUsersAsync` dengan `DedupKey` | `CrmStaffNotifier` | — |
| `SmtpEmailSender` | Sudah ada | `Services/Notification/SmtpEmailSender.cs` | Dipakai apa adanya | `CrmEmailDispatcher` | — |
| `NumberSeriesAllocator` | Sudah ada | `Areas/Platform/NumberSeriesManagement/Services/NumberSeriesAllocator.cs` | Dipakai apa adanya | `CrmNumberingService` | — |

`HrdNotificationService.NotifyPermissionHoldersAsync` **tidak** dipakai. Fungsi itu hanya membaca
penempatan utama pengguna (`PrimaryDepartmentId`/`PrimaryPositionId`), sehingga pemegang izin lewat
penempatan sekunder tidak menerima pemberitahuan. Pemeriksaan izin di backend justru menghitung
penempatan sekunder. `CrmRecipientResolver` memakai cara hitung yang sama dengan pemeriksaan izin,
mengikuti `LabCriticalNotificationDispatcher`.

### 24.7 Controller

Semua controller berada di `CRM/<Submodul>/Controllers/`, memakai `[ApiController]`, `[Authorize]`,
`[AccessController(...)]`, `[Tags(...)]`, serta `[AccessAction]` dan `[AccessPermission]` di setiap
endpoint. Pengecualiannya controller survei publik.

| Controller | **Status** | Lokasi | Service yang dipakai | `[Tags(...)]` | Resource izin |
|---|---|---|---|---|---|
| `CrmMasterDataController` | Baru | `CRM/MasterData/Controllers/` | `CrmMasterDataService` | `Corporate / Customer Relationship Management / Master Data` | `CrmMasterData` |
| `CrmServiceComplaintsController` | Baru | `CRM/ServiceComplaint/Controllers/` | `CrmServiceComplaintService`, `CrmServiceComplaintQueryService` | `Corporate / Customer Relationship Management / Service Complaint` | `CrmServiceComplaint` |
| `CrmServiceComplaintUnitController` | Baru | `CRM/ServiceComplaint/Controllers/` | `CrmServiceComplaintUnitService` | `Corporate / Customer Relationship Management / Service Complaint Unit Inbox` | `CrmServiceComplaintUnit` |
| `CrmSurveyQuestionnairesController` | Baru | `CRM/Survey/Controllers/` | `CrmSurveyQuestionnaireService` | `Corporate / Customer Relationship Management / Survey Questionnaire` | `CrmSurvey` |
| `CrmSurveyResultsController` | Baru | `CRM/Survey/Controllers/` | `CrmSurveyResultQueryService` | `Corporate / Customer Relationship Management / Survey Result` | `CrmSurvey` |
| `CrmSurveyTabletController` | Baru | `CRM/Survey/Controllers/` | `CrmSurveyInvitationService`, `CrmSurveyResponseService` | `Corporate / Customer Relationship Management / Survey Tablet` | `CrmSurvey` |
| `CrmSurveyPublicController` | Baru | `CRM/Survey/Controllers/` | `CrmSurveyResponseService` | `Corporate / Customer Relationship Management / Survey Public` | Tanpa izin. `[AllowAnonymous]`, `[EnableRateLimiting("CrmSurveyPublic")]`, path token disamarkan di log (pola `PriorityReservationArrivalController`) |
| `CrmFollowUpTasksController` | Baru | `CRM/FollowUp/Controllers/` | `CrmFollowUpTaskService` | `Corporate / Customer Relationship Management / Follow Up Task` | `CrmFollowUpTask` |
| `CrmLeadsController` | Baru | `CRM/Lead/Controllers/` | `CrmLeadService`, `CrmInteractionService` | `Corporate / Customer Relationship Management / Lead` | `CrmLead` |
| `CrmContactProfilesController` | Baru | `CRM/ContactProfile/Controllers/` | `CrmContactProfileService`, `CrmInteractionService`, `CrmPatientReadService` | `Corporate / Customer Relationship Management / Contact Profile` | `CrmContactProfile` |
| `CrmDataErasureRequestsController` | Baru | `CRM/ContactProfile/Controllers/` | `CrmDataErasureService` | `Corporate / Customer Relationship Management / Data Erasure Request` | `CrmDataErasure` |
| `CrmCampaignsController` | Baru | `CRM/Campaign/Controllers/` | `CrmCampaignService`, `CrmCampaignSegmentService`, `CrmCampaignDeliveryService` | `Corporate / Customer Relationship Management / Campaign` | `CrmCampaign` |
| `CrmDashboardController` | Baru | `CRM/Analytics/Controllers/` | `CrmDashboardService` | `Corporate / Customer Relationship Management / Dashboard` | `CrmDashboard` |
| `CrmReportsController` | Baru | `CRM/Analytics/Controllers/` | `CrmReportService` | `Corporate / Customer Relationship Management / Report` | `CrmReport` |

Seluruh endpoint, request, response, dan kode status ada di `contracts/api-contract.md` revisi `v4`.

## 25. Aturan Kerja Pengaduan

### 25.1 Menghitung target waktu

1. `ReceivedAt` diisi petugas (bawaan: sekarang) dan tidak boleh lebih dari 7 hari ke belakang
   (`VAL-37`). Contohnya pengaduan dari kotak saran yang baru dibuka.
2. `InitialResponseDueAt = ReceivedAt + InitialResponseHours` (bawaan 24 jam), kecuali pelapor anonim,
   yang nilainya kosong (`DSN-CRM-09`).
3. `ResolutionDueAt` dihitung dari baris `MstCrmComplaintLevelTarget` untuk tingkat saat ini:
   - satuan `Hours`: `ReceivedAt + nilai` jam;
   - satuan `WorkingDays`: `CrmWorkingDayCalculator.AddWorkingDays(ReceivedAt, nilai)`. Hari pertama adalah
     hari kerja **sesudah** tanggal diterima, sesuai contoh `CRM-DEC-059`. Hasilnya adalah akhir hari kerja
     ke-N, pukul 23.59.59 WIB.
4. Saat tingkat berubah, `ResolutionDueAt` dihitung ulang **dari `ReceivedAt`** (`INV-CRM-07`).
   Pengalihan unit, pengembalian jawaban, dan koreksi isi tidak mengubah target.

Contoh: pengaduan Kuning diterima Senin 14 Des 2026 pukul 10.00 WIB. Tanggapan awal paling lambat Selasa
15 Des pukul 10.00, dan selesai paling lambat Kamis 17 Des pukul 23.59. Bila Selasa dinaikkan ke Merah,
target selesai menjadi akhir hari kerja ke-7 sesudah Senin 14 Des, yaitu Rabu 23 Des pukul 23.59 (tanpa
hari libur di rentang itu).

### 25.2 Tanda Terlambat dan pemberitahuan

Tanda Terlambat **dihitung, tidak disimpan**:

- *Tanggapan awal terlambat*: `InitialResponseDueAt` ada, dan tanggapan awal belum tercatat sebelum
  waktu itu.
- *Penyelesaian terlambat*: belum Selesai dan sekarang > `ResolutionDueAt`, atau sudah Selesai dengan
  `ClosedAt` > `ResolutionDueAt`.

Pekerjaan terjadwal mengirim pemberitahuan **sekali per pelanggaran**. Satu pengaduan dapat menerima
paling banyak tiga pemberitahuan: mendekati target, tanggapan awal terlambat, dan penyelesaian
terlambat. Setiap pemberitahuan memakai `DedupKey` `crm-complaint:{id}:{jenis}`, dan setiap pengiriman
tercatat sebagai `CrmServiceComplaintEvent`.

| Kejadian | Penerima | Isi |
|---|---|---|
| Mendekati target selesai (`ComplaintDueSoonHours`, bawaan 4 jam, `DSN-CRM-14`) | Pengingat `ComplaintDue` untuk petugas CRM | Nomor, tingkat, unit, sisa waktu |
| Tanggapan awal atau penyelesaian terlambat | Pemegang `CrmServiceComplaint : Supervise` (`G-03`) | Nomor, tingkat, unit, target yang dilanggar |
| Pengaduan menjadi Merah | Pemegang `CrmServiceComplaint : ReceiveEscalation` (`G-03`) | Nomor, kategori, unit, target |
| Diduga IKP dipasang | Pemegang `CrmServiceComplaint : ReceiveSuspectedIncident` (`CRM-DEC-074`) | Nomor, unit, waktu kejadian menurut pelapor, uraian pelapor. **Tanpa identitas pelapor** |
| Diduga IKP tanpa penerima aktif | Pemegang `Supervise` | "Belum ada penerima IKP" beserta nomor pengaduan |

Pemberitahuan tidak memuat nama pasien maupun kontak pelapor. Isi pemberitahuan IKP sesuai
`CRM-DEC-061`.

### 25.3 Wewenang unit

Unit adalah **Departemen** (`DSN-CRM-07`). Kotak masuk unit menampilkan pengaduan dengan
`ResponsibleDepartmentId` ∈ departemen pengguna yang pasangan departemen-jabatannya memegang
`CrmServiceComplaintUnit : Read`, dan berstatus Diteruskan, Dijawab, atau Selesai. Pengaduan lain
mengembalikan **404**, bukan 403, agar keberadaannya tidak terbuka (`AC-P6-07`). Superadmin melihat
semuanya.

Contoh: Nabila memegang izin unit di departemen Poli Anak. Ia membuka `PGD-000012` milik departemen
Kebersihan dan mendapat 404. Ia tetap dapat menjawab `PGD-000010` milik Poli Anak.

## 26. Aturan Kerja Survei, Pengingat, Kampanye, dan Hapus Data

### 26.1 Kedatangan yang memenuhi syarat (`CrmArrivalReader`, `CRM-DEC-071`)

| Jenis | Sumber | Syarat ikut | Dikecualikan |
|---|---|---|---|
| Rawat jalan | `RegPatientEncounter`, `EncounterType = Outpatient` | `EncounterStatus = Completed`, `CompletedAt` terisi | — |
| IGD | `EncounterType = Emergency` | Sama, dan diperiksa **setelah jeda kirim** | Ada `RegPatientEncounter` lain dengan `SourceEncounterId` = kunjungan ini (lanjut rawat inap) |
| Rawat inap | `InpEpisode` | `PhysicallyLeftAt` terisi dan `DischargeType` ∈ {`DoctorApproved`, `AgainstMedicalAdvice`, `Referred`} | `DischargeType = Unknown`: undangan tidak dibuat, diganti tugas `CheckDischargeType` (`CRM-DEC-072`) |
| MCU | `EncounterType = MedicalCheckup` | `Completed` | — |
| Telemedicine, Batal, Tidak Hadir | — | — | Selalu |

Setiap kedatangan juga melewati `CrmContactEligibilityService` (pesan layanan, saluran email). Undangan
tetap dibuat untuk pasien tanpa email, karena undangan itu masih bisa diisi lewat tablet. Undangan
**tidak** dibuat untuk pasien `IsDeceased` atau bertanda Jangan dihubungi.

Penjadwalan kirim: `ScheduledSendAt` = waktu selesai + `SurveySendDelayMinutes` (bawaan 60). Bila hasilnya
di luar 08.00–20.00 WIB, kirim dimundurkan ke 08.00 hari berikutnya (`G-05`). `ExpiresAt` = waktu selesai
+ `SurveyLinkValidityDays` (bawaan 7 hari).

### 26.2 Isi survei dan skor

- Template bawaan setiap jenis kedatangan: `U1`–`U9` (skala 1–4), `NPS` (0–10), dan `KOMENTAR`
  (opsional).
- IKM unit = rata-rata nilai seluruh unsur dari seluruh jawaban dalam periode, dikali 25 (`G-09`).
  Kategori mutu mengikuti Permenpan RB 14/2017: A 88,31–100; B 76,61–88,30; C 65,00–76,60; D 25,00–64,99.
  `IkmScore` per jawaban = rata-rata unsur jawaban itu × 25, dan dipakai untuk rincian saja.
- `IsLowScore` = NPS ≤ `LowNpsMax` (bawaan 6), atau sedikitnya satu unsur ≤ `LowIkmItemMax` (bawaan 2)
  (`CRM-ASM-007`).

### 26.3 Pemicu pengingat (`CrmFollowUpTriggerService`)

| Jenis | Pemicu | `TriggerKey` | Jatuh tempo | Batal otomatis bila (`DSN-CRM-08`) |
|---|---|---|---|---|
| `MembershipExpiry` | Membership Aktif berakhir ≤ `MembershipExpiryReminderDays` (30) hari lagi, tanpa Menunggu Pembayaran atau Terjadwal berikutnya | `mbr:{membershipId}:{ExpiredDate}` | Hari ini | Perpanjangan dibuat |
| `LowSurveyScore` | `CrmSurveyResponse.IsLowScore` | `srv:{responseId}` | Hari ini | — |
| `ComplaintDue` | Mendekati target selesai | `cmp:{complaintId}:due` | Tanggal target | Pengaduan Selesai |
| `LeadUncontacted` | Calon pasien Baru tanpa interaksi selama `LeadUncontactedDays` (3) hari. Aktif sejak `MVP-6`, saat data calon pasien tersedia (`CRM-DEC-078`) | `lead:{leadId}:uncontacted` | Hari ini | Status calon pasien bukan Baru |
| `PostDischargeCall` | Rawat inap `DoctorApproved` atau `AgainstMedicalAdvice` (tanda APS) | `inp:{episodeId}:call` | `PhysicallyLeftAt` + `PostDischargeCallDay` (3) hari | — |
| `CheckDischargeType` | Rawat inap `Unknown` | `inp:{episodeId}:check` | Hari ini | Cara pulang di `InpEpisode` diisi lalu diproses ulang |
| `Manual` | Dibuat petugas | Kosong | Diisi petugas | — |

Semua tugas otomatis melewati `CrmContactEligibilityService`, kecuali `ComplaintDue` dan
`CheckDischargeType`, yang ditujukan ke petugas dan tidak menghubungi pasien. Bila subjek bertanda
Jangan dihubungi atau `IsDeceased`, seluruh tugas terbukanya dibatalkan sistem dengan alasan
"Subjek tidak boleh dihubungi".

Penyelesaian `CheckDischargeType` memilih salah satu dari dua:

- **Lanjutkan**: sistem membuat undangan survei dan, bila cara pulang memenuhi syarat, pengingat pasca
  pulang. Petugas wajib memilih cara pulang yang ia konfirmasi.
- **Jangan dihubungi**: tanda Jangan dihubungi dipasang dengan alasan wajib.

Kedua pilihan berjalan dalam satu transaksi.

### 26.4 Pengiriman kampanye

1. **Mulai** (Disetujui → Berjalan): `CrmCampaignSegmentService` membentuk daftar subjek, lalu satu
   `CrmCampaignRecipient` per subjek per saluran yang dipilih profilnya. Subjek tanpa preferensi saluran
   diberi saluran email bila punya email dan WA bila punya nomor WA. Subjek yang tidak lolos `DC-21`
   langsung dicatat `Excluded` beserta alasannya.
2. **Email**: pekerjaan terjadwal mengirim per batch (`CampaignEmailBatchSize`, bawaan 50 per putaran).
   Setiap penerima dinilai ulang dengan `DC-21` sebelum dikirim.
3. **WA**: daftar kerja menampilkan penerima `Pending` bersaluran WA. Saat petugas menekan "Buka WA",
   `POST .../whatsapp-opened` menilai ulang `DC-21`:
   - bila lolos, status menjadi `SentManually` dan backend mengembalikan tautan
     `https://wa.me/{nomor}?text={teks disetujui}`;
   - bila tidak lolos, status menjadi `Excluded` dan tautan tidak diberikan (`INV-CRM-21`, `INV-CRM-22`).
4. **Batal**: semua penerima `Pending` menjadi `Excluded` dengan alasan "Kampanye dibatalkan".

### 26.5 Anonimisasi (`CrmDataErasureService.ProcessAsync`)

Satu transaksi menjalankan langkah sesuai jenis subjek. Kedua jenis memakai konfirmasi ulang di request
(`confirmationText` = nomor permintaan).

**Calon pasien:**
- `FullName` menjadi "Data dihapus atas permintaan";
- telepon, WA, email, catatan, dan minat dikosongkan;
- ringkasan interaksinya diganti teks yang sama;
- profilnya dianonimkan;
- `IsAnonymized = true`;
- statistik (`Source`, `Status`, tanggal) tetap.

**Pasien:**
- profil dipasang Jangan dihubungi **permanen**;
- preferensi saluran, jam, dan label dihapus;
- ringkasan interaksi diganti teks tetap;
- undangan survei dan jawaban yang tertaut dilepas: `PatientId`, `EncounterId`, dan
  `InpatientEpisodeId` dikosongkan (`DSN-CRM-11`);
- pengingat terbuka dibatalkan;
- penerima kampanye `Pending` dikeluarkan.

Untuk kedua jenis, **tidak disentuh**: pengaduan, riwayat persetujuan promosi, `MstPatient`, dan data
modul lain.

### 26.6 Jangan dihubungi di gelombang 1 (`CRM-DEC-078`, `079`)

Di `MVP-5` menu Profil & Hubungan Pasien belum tampil. Tanda Jangan dihubungi dipasang dan dilepas
lewat endpoint grup Contact Profile yang sama, tetapi dipanggil dari tiga layar gelombang 1:

| Layar asal | Kapan tombolnya tersedia | Sumber `patientId` |
|---|---|---|
| Detail pengingat | Subjek tugas adalah pasien, semua jenis tugas | `CrmFollowUpTask.SubjectPatientId` |
| Rincian jawaban survei | Jawaban masih tertaut pasien (belum dianonimkan) | `CrmSurveyResponse.PatientId` |
| Detail pengaduan | Jenis pelapor Pasien | `CrmServiceComplaint.ReporterPatientId` |

Aturan backend:

1. Izin tetap `[AccessPermission("CrmContactProfile", "Update")]`. Izin baca layar asal tidak
   menggantikannya, dan tanpa izin itu respons 403.
2. `CrmContactProfileService.SetDoNotContactAsync` membuat `CrmContactProfile` pasien bila belum ada.
   Perintah ini hanya menulis aggregate profil kontak (profil dan `CrmContactProfileEvent`), sehingga
   bukan pengecualian transaksi di bagian 21. Dua pemasangan serentak untuk pasien tanpa profil
   bertabrakan di index unik `PatientId`: satu berhasil, yang lain 409 "Muat ulang lalu coba lagi".
3. Untuk profil yang sudah ada, `expectedRowVersion` wajib dikirim (`NFR-013`).
4. Respons berupa `CrmContactFlagsResponse` (kontrak API `v4`), **bukan** profil lengkap.
   Pemegang `Update` di gelombang 1 belum tentu memegang `CrmContactProfile : Read`, sehingga
   respons tidak membawa identitas, kontak, ringkasan membership, atau riwayat.
5. Detail pengingat, rincian jawaban survei, dan detail pengaduan membawa `patientContactFlags`
   (`CrmContactFlagSummary`) agar layar dapat menampilkan tanda dan tombol yang benar. Alasan tidak
   ikut di ringkasan ini.
6. Dampak ke data lain dijalankan putaran scheduler berikutnya (`CrmFollowUpTriggerService`), bukan
   dalam transaksi pemasangan:
   - tugas otomatis yang menghubungi pasien (`MembershipExpiry`, `LowSurveyScore`, `PostDischargeCall`)
     dibatalkan sistem (bagian 26.3);
   - undangan survei Menunggu atau Terkirim dibatalkan (`state-transition-matrix.md`).

   Sebelum putaran itu, tidak ada kontak yang lolos: `CrmContactEligibilityService` dinilai ulang saat
   email dikirim, saat tugas diambil, dan saat tablet membuka kedatangan.
7. Pengingat **manual** dan tugas yang ditujukan ke petugas (`ComplaintDue`, `CheckDischargeType`)
   **tidak** dibatalkan sistem. Tugasnya tetap diselesaikan petugas, seperti contoh di `CRM-DEC-079`:
   petugas membuat pengingat manual, memasang tanda, lalu menyelesaikan pengingat itu.
8. Audit lewat `LoggerService`: "Jangan dihubungi dipasang/dilepas untuk pasien {No. RM} dari {layar
   asal}". Alasan tidak ditulis ke log karena bertanda sensitif.

## 27. Arsitektur Folder — Revisi 2

Semua berkas di bawah berstatus **Baru**, kecuali yang ditandai lain.

```text
Areas/Corporate/CustomerRelationshipManagement/
├── CustomerRelationshipManagementServiceCollectionExtensions.cs
├── MasterData/
│   ├── Controllers/CrmMasterDataController.cs
│   ├── DTOs/CrmMasterDataDtos.cs
│   ├── Enums/CrmMasterDataEnums.cs                 # CrmTargetUnit
│   ├── Models/MstCrmComplaintCategory.cs
│   ├── Models/MstCrmComplaintLevelTarget.cs
│   ├── Models/MstCrmCampaignActivityType.cs
│   ├── Models/MstCrmSetting.cs
│   ├── Seeders/CrmMasterDataSeeder.cs
│   └── Services/CrmMasterDataService.cs
├── Common/
│   ├── DTOs/CrmCommonDtos.cs                        # CrmSubjectRef, CrmPatientSummary, CrmVisitAdministrativeRow
│   ├── Enums/CrmCommonEnums.cs                      # CrmSubjectType, CrmContactChannel, CrmMessageKind, CrmContactBlockReason, ...
│   ├── Models/CrmStatusHistory.cs
│   ├── Models/CrmEmailAttempt.cs
│   ├── Models/CrmJobCheckpoint.cs
│   ├── Options/CrmSchedulerOptions.cs
│   ├── Services/CrmContactEligibilityService.cs
│   ├── Services/CrmWorkingDayCalculator.cs
│   ├── Services/CrmRecipientResolver.cs
│   ├── Services/CrmStaffNotifier.cs
│   ├── Services/CrmPatientReadService.cs
│   ├── Services/CrmArrivalReader.cs
│   ├── Services/CrmEmailDispatcher.cs
│   ├── Services/CrmDepartmentScopeService.cs
│   ├── Services/CrmNumberingService.cs
│   ├── Services/CrmStatusHistoryWriter.cs
│   ├── Services/CrmException.cs
│   └── Workers/CrmSchedulerHostedService.cs
├── ServiceComplaint/
│   ├── Controllers/CrmServiceComplaintsController.cs
│   ├── Controllers/CrmServiceComplaintUnitController.cs
│   ├── DTOs/CrmServiceComplaintDtos.cs
│   ├── Enums/CrmServiceComplaintEnums.cs
│   ├── Models/CrmServiceComplaint.cs
│   ├── Models/CrmServiceComplaintEvent.cs
│   ├── Models/CrmServiceComplaintResponse.cs
│   └── Services/CrmServiceComplaintService.cs, CrmServiceComplaintUnitService.cs, CrmServiceComplaintQueryService.cs
├── Survey/
│   ├── Controllers/CrmSurveyQuestionnairesController.cs, CrmSurveyResultsController.cs,
│   │               CrmSurveyTabletController.cs, CrmSurveyPublicController.cs
│   ├── DTOs/CrmSurveyDtos.cs
│   ├── Enums/CrmSurveyEnums.cs
│   ├── Models/CrmSurveyQuestionnaire.cs, CrmSurveyQuestion.cs, CrmSurveyInvitation.cs,
│   │          CrmSurveyResponse.cs, CrmSurveyAnswer.cs
│   └── Services/CrmSurveyQuestionnaireService.cs, CrmSurveyInvitationService.cs,
│                CrmSurveyResponseService.cs, CrmSurveyResultQueryService.cs
├── FollowUp/
│   ├── Controllers/CrmFollowUpTasksController.cs
│   ├── DTOs/CrmFollowUpDtos.cs
│   ├── Enums/CrmFollowUpEnums.cs
│   ├── Models/CrmFollowUpTask.cs
│   └── Services/CrmFollowUpTaskService.cs, CrmFollowUpTriggerService.cs
├── Lead/
│   ├── Controllers/CrmLeadsController.cs
│   ├── DTOs/CrmLeadDtos.cs
│   ├── Enums/CrmLeadEnums.cs
│   ├── Models/CrmLead.cs
│   └── Services/CrmLeadService.cs
├── ContactProfile/
│   ├── Controllers/CrmContactProfilesController.cs, CrmDataErasureRequestsController.cs
│   ├── DTOs/CrmContactProfileDtos.cs, CrmDataErasureDtos.cs
│   ├── Enums/CrmContactProfileEnums.cs
│   ├── Models/CrmContactProfile.cs, CrmContactProfileLabel.cs, CrmContactProfileEvent.cs,
│   │          CrmPromotionConsent.cs, CrmInteraction.cs, CrmDataErasureRequest.cs
│   └── Services/CrmContactProfileService.cs, CrmInteractionService.cs, CrmDataErasureService.cs
├── Campaign/
│   ├── Controllers/CrmCampaignsController.cs
│   ├── DTOs/CrmCampaignDtos.cs
│   ├── Enums/CrmCampaignEnums.cs
│   ├── Models/CrmCampaign.cs, CrmCampaignRecipient.cs, CrmCampaignParticipant.cs
│   └── Services/CrmCampaignService.cs, CrmCampaignSegmentService.cs, CrmCampaignDeliveryService.cs
└── Analytics/
    ├── Controllers/CrmDashboardController.cs, CrmReportsController.cs
    ├── DTOs/CrmAnalyticsDtos.cs
    └── Services/CrmDashboardService.cs, CrmReportService.cs, CrmReportWorkbook.cs

Repositories/Configurations/Corporate/CustomerRelationshipManagement/
├── MasterData/<Mst...>Configuration.cs              # 4 berkas
├── Common/<Crm...>Configuration.cs                  # 3 berkas
├── ServiceComplaint/<Crm...>Configuration.cs        # 3 berkas
├── Survey/<Crm...>Configuration.cs                  # 5 berkas
├── FollowUp/CrmFollowUpTaskConfiguration.cs
├── Lead/CrmLeadConfiguration.cs
├── ContactProfile/<Crm...>Configuration.cs          # 6 berkas
└── Campaign/<Crm...>Configuration.cs                # 3 berkas

Repositories/ApplicationDbContext.cs                 # Diperbarui: 26 DbSet baru
Program.cs                                           # Diperbarui: AddCustomerRelationshipManagement(...),
                                                     #   AddHostedService<CrmSchedulerHostedService>() di blok runBackgroundJobs,
                                                     #   rate limiter "CrmSurveyPublic"
appsettings.json                                     # Diperbarui: bagian CustomerRelationshipManagement:Scheduler
docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md # Diperbarui oleh pemilik registry (CRM-OQ-016), bukan oleh task
Migrations/<timestamp>_AddCrm...cs                   # Baru, lihat bagian 28
```

Folder `Controllers/` jamak dan nama domain `Corporate` mengikuti pola standar. Tidak ada utang teknis
yang ditiru.

## 28. Status Model, Rencana Migration, dan Data Master Awal — Revisi 2

### 28.1 Status model

| Model | Status | Gelombang | Dampak migration |
|---|---|---|---|
| `MstCrmComplaintCategory`, `MstCrmComplaintLevelTarget`, `MstCrmSetting` | Baru | `MVP-5` | Tabel baru |
| `CrmStatusHistory`, `CrmEmailAttempt`, `CrmJobCheckpoint` | Baru | `MVP-5` | Tabel baru |
| `CrmServiceComplaint`, `CrmServiceComplaintEvent`, `CrmServiceComplaintResponse` | Baru | `MVP-5` | Tabel baru |
| `CrmSurveyQuestionnaire`, `CrmSurveyQuestion`, `CrmSurveyInvitation`, `CrmSurveyResponse`, `CrmSurveyAnswer` | Baru | `MVP-5` | Tabel baru |
| `CrmFollowUpTask` | Baru | `MVP-5` (`CRM-DEC-078`) | Tabel baru |
| `CrmContactProfile`, `CrmContactProfileEvent` | Baru | `MVP-5` (`CRM-DEC-078`, `079`: hanya tanda Jangan dihubungi dipakai; menu Profil baru tampil di `MVP-6`) | Tabel baru |
| `CrmLead`, `CrmInteraction`, `CrmContactProfileLabel`, `CrmPromotionConsent`, `CrmDataErasureRequest` | Baru | `MVP-6` | Tabel baru |
| `MstCrmCampaignActivityType`, `CrmCampaign`, `CrmCampaignRecipient`, `CrmCampaignParticipant` | Baru | `MVP-7` | Tabel baru |
| — (Dashboard, Laporan) | — | `MVP-8` | Tanpa tabel |
| `MstPatient`, `RegPatientEncounter`, `InpEpisode`, `MstPatientMembership`, `MstDepartment`, `MstOrganizationUnit`, `MstServiceUnit`, `MstWorkCalendar`, `MstHoliday`, `HrdNotification`, `AspNetUserOrganization`, `SysAccessPolicies` | **Sudah ada**, tidak diubah | — | Tidak ada |

Revisi 2 **tidak mengubah satu kolom pun** pada tabel milik modul lain. Amendment ke `rawat-inap`,
`patient-management`, `billing-kasir`, dan `platform-notification` (`J17`) tetap milik modul itu.

### 28.2 Rencana migration

Pembuatan dan eksekusi migration tetap memerlukan instruksi dan konfirmasi terpisah dari user
(`CLAUDE.md`). Tabel di bawah hanya rencana.

| Urutan | Nama (usulan) | Isi | Tanpa downtime | Pengisian data lama | Cara mundur |
|---|---|---|---|---|---|
| 1 | `AddCrmFoundationComplaintSurvey` | 17 tabel `MVP-5`: master (3), bersama (3), pengaduan (3), survei (5), pengingat (1), serta `CrmContactProfile` dan `CrmContactProfileEvent` (2) | Ya: hanya `CREATE TABLE` dan index baru, tanpa menyentuh tabel lain | Tidak ada. Undangan survei hanya dibentuk untuk kedatangan yang selesai **sesudah** modul aktif (`CrmJobCheckpoint` diisi waktu aktif) | `Down()` menghapus tabel baru. Aman selama belum ada data operasional; bila sudah ada, mundur dengan mematikan menu dan scheduler, tanpa menghapus tabel |
| 2 | `AddCrmLeadAndProfile` | `CrmLead`, `CrmInteraction`, `CrmContactProfileLabel`, `CrmPromotionConsent`, `CrmDataErasureRequest`, ditambah FK `CrmContactProfile.LeadId` → `CrmLead` | Ya | Tidak ada | Sama |
| 3 | `AddCrmCampaign` | `MstCrmCampaignActivityType`, `CrmCampaign`, `CrmCampaignRecipient`, `CrmCampaignParticipant`, ditambah FK `CrmLead.SourceCampaignId` | Ya | Tidak ada | Sama |

Seluruh migration di atas bergantung pada `CRM-OQ-016` (registry) dan dijalankan sesudah seluruh migration
yang tertunda di lingkungan itu.

### 28.3 Data master awal

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `MstCrmComplaintLevelTarget` | Hijau: `#2E7D32`, 24 `Hours`, tanpa eskalasi. Kuning: `#F9A825`, 3 `WorkingDays`, tanpa eskalasi. Merah: `#C62828`, 7 `WorkingDays`, eskalasi ke manajemen | `CRM-DEC-059`. Warna adalah usulan tampilan (`DEV_DISCRETION`) |
| `MstCrmComplaintCategory` | `PLY` Pelayanan petugas; `WTG` Waktu tunggu; `FAS` Fasilitas dan kebersihan; `BYA` Biaya dan tagihan; `INF` Informasi; `KES` Keselamatan; `LLN` Lainnya | `G-06` (`PROPOSED`) |
| `MstCrmSetting` (`DEFAULT`) | Tanggapan awal 24 jam; mendekati target 4 jam; tautan survei 7 hari; jeda kirim 60 menit; jendela 08.00–20.00 WIB; NPS rendah ≤ 6; unsur IKM rendah ≤ 2; pengingat membership 30 hari; calon pasien belum dihubungi 3 hari; telepon pasca pulang hari ke-3; batch email kampanye 50; kalender kerja kosong (= kalender bawaan) | `CRM-DEC-059`, `063`, `CRM-ASM-007`, `G-05`, `DSN-CRM-14` |
| `CrmSurveyQuestionnaire` + `CrmSurveyQuestion` | Satu versi Aktif per jenis kedatangan (RJ, IGD, rawat inap, MCU): 9 unsur IKM Permenpan RB 14/2017 (persyaratan, prosedur, waktu, biaya/tarif, produk layanan, kompetensi petugas, perilaku petugas, sarana prasarana, penanganan pengaduan), NPS, dan komentar | `CRM-DEC-062`, `071`. Kuesioner MCU boleh diubah admin CRM sebelum dipakai |
| `MstCrmCampaignActivityType` (`MVP-7`) | Penyuluhan; Skrining kesehatan; Promosi layanan; Seminar/talkshow; Bakti sosial; Lainnya | `DSN-CRM-15` (`PROPOSED`) |
| Deret nomor (`NumberSeriesAllocator`) | `PGD-` 6 digit, `CPS-` 6 digit, `KMP-` 4 digit, `PHD-` 4 digit; tanpa reset | Usulan desain. Format bebas diubah sebelum `MVP-5` |
| Role Access | Aksi izin bagian 29 dipasang ke jabatan: petugas CRM, kepala CRM, kepala unit, penyetuju kampanye (`CRM-OQ-019`), penerima IKP (`CRM-OQ-021`), manajemen, pemroses hapus data | Data izin rumah sakit; dipasang lewat layar Role Access, bukan seeder |

Kategori, target, pengaturan, dan kuesioner bawaan disisipkan seeder **hanya bila belum ada**, sehingga
perubahan admin tidak tertimpa saat aplikasi dinyalakan ulang.

## 29. Izin — Ringkas

String lengkap dan logger ada di `contracts/permission-audit-matrix.md` revisi `v3`.

| Resource | Action | Kegunaan |
|---|---|---|
| `CrmMasterData` | `Read`, `Update` | Kategori, target tingkat, jenis kegiatan, pengaturan CRM |
| `CrmServiceComplaint` | `Read`, `Create`, `Update`, `Close`, `FlagSuspectedIncident`, `Supervise`, `ReceiveEscalation`, `ReceiveSuspectedIncident` | Petugas CRM, kepala CRM, manajemen, dan penerima IKP |
| `CrmServiceComplaintUnit` | `Read`, `Respond` | Kotak masuk unit, dibatasi departemen |
| `CrmSurvey` | `Read`, `ManageQuestionnaire`, `OpenOnTablet` | Hasil bernama, kuesioner, dan mode tablet |
| `CrmFollowUpTask` | `Read`, `Create`, `Update`, `Reassign` | Pengingat |
| `CrmLead` | `Read`, `Create`, `Update` | Calon pasien dan interaksinya |
| `CrmContactProfile` | `Read`, `Update` | Profil, interaksi pasien, persetujuan, tanda |
| `CrmDataErasure` | `Read`, `Create`, `Process` | Permintaan hapus |
| `CrmCampaign` | `Read`, `Create`, `Update`, `Approve` | Kampanye |
| `CrmDashboard` | `Read` | Angka gabungan |
| `CrmReport` | `Read`, `Export` | Laporan dan unduhan |

Aksi yang hanya berfungsi sebagai **daftar penerima** (`Supervise`, `ReceiveEscalation`,
`ReceiveSuspectedIncident`) tetap dideklarasikan di endpoint baca yang nyata, agar muncul di Role Access:

| Aksi | Endpoint | Isi yang dilihat |
|---|---|---|
| `ReceiveSuspectedIncident` | `GET /service-complaints/suspected-incidents` | Pengaduan Diduga IKP tanpa identitas pelapor |
| `ReceiveEscalation` | `GET /service-complaints/escalations` | Pengaduan Merah tanpa identitas pelapor |
| `Supervise` | `GET /service-complaints/supervision` | Pengaduan Terlambat dan peringatan tanpa penerima IKP |

## 30. Yang Sengaja Tidak Dibuat, Usulan Desain, dan Catatan — Revisi 2

### 30.1 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel `CrmComplaint` atau `TrxComplaint` | Kata `Complaint` di source berarti keluhan klinis (`CRM-CAP-041`). Nama dipilih `CrmServiceComplaint` |
| Salinan nomor telepon, WA, atau email pasien di CRM | `CRM-DEC-065`: CRM membaca master pasien. Calon pasien boleh menyimpan kontak karena belum punya No. RM |
| Kolom persetujuan promosi di `MstPatient` | Data milik CRM (`CRM-CAP-044`) |
| Memakai ulang `EmployeeGrievance` atau `WhistleblowerCase` HR | Aktor dan kerahasiaan berbeda (`CRM-CAP-041`) |
| Memakai ulang `ClinicalInstrumentDefinitionEngine` untuk kuesioner | Milik Clinical dan berisi data klinis (`CRM-CAP-042`, `CRM-DEC-056`) |
| Pengirim WA atau SMS otomatis | `CRM-DEC-054`, `070`. Daftar kerja `wa.me` dipakai sampai `platform-notification` menyediakan gerbang |
| Event "kunjungan selesai" di Registration atau Inpatient | Mengubah modul lain. CRM membaca dengan pekerjaan terjadwal dan penanda waktu (`J9`) |
| Tabel model baca untuk dashboard atau laporan | Angka dihitung langsung dari tabel CRM dengan `AsNoTracking`. Tabel ringkasan ditimbang ulang bila waktu muat melebihi `NFR-016` |
| Endpoint rincian khusus dashboard | Rincian bernama dibuka di menu sumbernya, yang dijaga izin bacanya sendiri (`DSN-CRM-18`). Pemeriksaan izin terjadi di backend menu sumber |
| `NotifyPermissionHoldersAsync` HR | Tidak menghitung penempatan sekunder (bagian 24.6) |
| Status Terlambat tersimpan | Diturunkan dari waktu, sehingga tidak pernah basi |
| Token survei tersimpan apa adanya | Hanya hash yang disimpan (`DSN-CRM-19`) |
| Tabel riwayat terpisah untuk calon pasien, pengingat, kampanye, hapus data, kuesioner | Digabung dalam `CrmStatusHistory` |
| Perubahan pada `MstPatient`, `RegPatientEncounter`, `InpEpisode`, cetakan kasir | Amendment ke modul pemiliknya (`J17`), tidak dikerjakan CRM |

### 30.2 Usulan desain baru (semula `PROPOSED`; seluruhnya disetujui `CRM-DEC-080`, 2026-12-15)

| ID | Isi | Dampak bila ditolak |
|---|---|---|
| `DSN-CRM-14` | "Mendekati target" pengaduan = 4 jam sebelum target selesai, dapat diubah di pengaturan | Angka lain, cukup ubah benih |
| `DSN-CRM-15` | Jenis kegiatan kampanye sebagai master yang dapat diubah, dengan isi awal di 28.3 | Daftar lain, cukup ubah benih |
| `DSN-CRM-16` | **Disetujui 2026-12-15 sebagai `CRM-DEC-078`. Tempat pemasangan manual Jangan dihubungi ditetapkan `CRM-DEC-079` (bagian 26.6).** Isi usulan semula: penyesuaian urutan `CRM-DEC-069`. Survei gelombang 1 membutuhkan pengingat, untuk skor rendah (`CRM-DEC-062`) dan Periksa cara pulang (`CRM-DEC-072`). Ia juga membutuhkan tanda Jangan dihubungi. Usulan: menu **Pengingat (Follow Up)** dan tindakan **Jangan dihubungi** ikut gelombang 1. Calon Pasien, Profil lengkap, dan persetujuan promosi tetap gelombang 2 | Bila ditolak, survei gelombang 1 tidak dapat memenuhi `AC-P6-09` dan `AC-P6-16`. Survei rawat inap dan pemicu skor rendah harus ditahan sampai gelombang 2 |
| `DSN-CRM-17` | Hari kerja untuk target pengaduan = Senin–Jumat, dikurangi hari libur aktif pada kalender kerja `IsDefault` tahun itu (melengkapi `DSN-CRM-10`). Tanpa kalender bawaan, hanya Sabtu-Minggu yang dikecualikan, dan halaman pengaturan menampilkan peringatan | Bila Sabtu dihitung hari kerja, cukup ubah aturan kalkulator |
| `DSN-CRM-18` | Angka dashboard dibuka ke daftar di menu sumber, tanpa endpoint rincian khusus | Perlu endpoint rincian yang memeriksa dua izin |
| `DSN-CRM-19` | Token survei disimpan sebagai hash. Kirim ulang email membuat token baru, dan tautan lama mati | Bila tautan lama harus tetap hidup, token perlu disimpan terenkripsi |
| `DSN-CRM-20` | Tablet keluar dari mode survei hanya lewat konfirmasi kata sandi petugas yang membukanya | Tanpa itu, pasien dapat kembali ke layar staf |

### 30.3 Titik sambung yang menunggu pihak lain

| Butir | Pemilik | Sifat |
|---|---|---|
| Baris registry `Corporate | CustomerRelationshipManagement / CRM | BUSINESS DOMAIN / MODULE | Crm | PLANNED` | Muhammad Hamzah (`CRM-OQ-016`) | Wajib sebelum model pertama |
| Jabatan penyetuju kampanye | Yoga Aji Pratama (`CRM-OQ-019`) | Data Role Access, sebelum `MVP-7` dipakai |
| Jabatan penerima Diduga IKP | Yoga Aji Pratama (`CRM-OQ-021`) | Data Role Access, sebelum `MVP-5` dipakai. Pengaman `CRM-DEC-074` menutup kekosongan |
| Pemetaan `MstServiceUnit.OrganizationUnitId` → `MstOrganizationUnit.DepartmentId` | Admin master | Tablet survei menampilkan kedatangan unit petugas lewat pemetaan ini (`DSN-CRM-13`). Unit layanan tanpa pemetaan tidak muncul di tablet mana pun (aman-tertutup) dan dilaporkan di halaman pengaturan |
| Amendment `J17` (QR cetak, cara pulang meninggal, `IsDeceased` otomatis, gerbang WA) | Pemilik modul masing-masing | Tidak memblokir |
