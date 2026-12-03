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
