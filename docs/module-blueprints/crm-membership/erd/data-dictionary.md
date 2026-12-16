# Kamus Data — CRM Membership

| Field | Nilai |
|---|---|
| Revision | `1`, status `draft` |
| Backend SHA | `1aecf642` |

Seluruh tabel mewarisi `IdentityModel`, sehingga memiliki kolom audit `CreateDateTime`,
`CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`, `CancelDateTime`,
`CancelBy`, `IsCancel`, dan `IsDelete`. Kolom-kolom itu tidak diulang pada tabel di bawah.
Penghapusan bersifat penandaan melalui `IsDelete`. Pada membership, pembatalan bisnis juga
mengisi `IsCancel`, `CancelDateTime`, dan `CancelBy`.

Semua tanggal bertipe `date` adalah **tanggal kalender WIB** (`CRM-GAP-008`). Kolom
`timestamptz` menyimpan waktu absolut.

## `MstPatientMembership` — Diperbarui

Sumber model: `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatientMembership.cs`.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `PatientId` | `Guid` | Ya | — | Index + 3 unik bersyarat | FK `MstPatient` | `Restrict` | Tidak | Pemilik membership |
| `MembershipTierId` | `Guid` | Ya | — | Index | FK `MstMembershipTier` | `Restrict` | Tidak | Tingkat |
| `MemberNumber` | `string(50)` | Ya | — | Unik | — | — | Tidak | Dibuat `NumberSeriesAllocator`, tidak diketik petugas (`CRM-DEC-023`) |
| `MembershipStatus` | `MembershipStatus` (int) | Ya | **`PendingPayment` (7)** | Index gabungan | — | — | Tidak | Lihat `contracts/state-transition-matrix.md` |
| `RegistrationType` | `MembershipRegistrationType` (int) | Ya | `New` (1) | — | — | — | Tidak | **Baru.** Baru, Perpanjangan, Upgrade, Impor lama |
| `JoinDate` | `date` | Ya | tanggal WIB saat simpan | — | — | — | Tidak | Makna dipertegas: tanggal pendaftaran disimpan |
| `PeriodStartDate` | `date?` | Tidak | — | Index `(MembershipStatus, PeriodStartDate)` | — | — | Tidak | **Baru.** Tanggal mulai periode. Terisi saat lunas atau saat verifikasi data lama |
| `ExpiredDate` | `date?` | Tidak | — | Index `(MembershipStatus, ExpiredDate)` | — | — | Tidak | Makna dipertegas: tanggal akhir periode, inklusif. Contoh: mulai 13 Okt 2026, 12 bulan, berakhir 12 Okt 2027 |
| `PaymentDueAt` | `DateTimeOffset?` | Tidak | — | Index `(MembershipStatus, PaymentDueAt)` | — | — | Tidak | **Baru.** Waktu simpan + `PaymentDueDays` (7). Contoh: 13 Okt 2026 09.00 WIB menjadi 20 Okt 2026 09.00 WIB |
| `ActivatedAt` | `DateTimeOffset?` | Tidak | — | — | — | — | Tidak | **Baru.** Waktu status pertama kali Aktif |
| `FeeAmountSnapshot` | `decimal(18,2)` | Ya | `0` | — | — | — | Tidak | **Baru.** Salinan `AnnualFeeAmount` saat simpan |
| `PreviousPatientMembershipId` | `Guid?` | Tidak | — | Index | FK `MstPatientMembership` (self) | `Restrict` | Tidak | **Baru.** Membership yang diperpanjang atau di-upgrade |
| `CancellationCategory` | `MembershipCancellationCategory?` (int) | Tidak | — | — | — | — | Tidak | **Baru.** Terisi saat Cancelled |
| `CancellationReason` | `string(500)?` | Tidak | — | — | — | — | **Ya** | **Baru.** Teks bebas petugas, bisa memuat cerita pasien |
| `FeeChargeReferenceId` | `Guid?` | Tidak | — | Unik bersyarat (bukan null) | Belum ada FK | — | Tidak | **Baru.** Rujukan tagihan iuran di billing. Bentuk FK menunggu `DEC-CRM-001` |
| `IsPrimary` | `bool` | Ya | `true` | — | — | — | Tidak | Proyeksi kompatibilitas: `true` hanya bila Aktif |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Proyeksi kompatibilitas: `true` hanya bila Aktif |
| `IsAutoCreated`, `IsCreatedFromKiosk`, `IsCreatedFromAdmission` | `bool` | Ya | `false` | — | — | — | Tidak | Warisan. Selalu `false` untuk data baru |
| `IsCreatedByMarketing` | `bool` | Ya | `false` | — | — | — | Tidak | Warisan. Diisi `true` oleh service untuk pendaftaran CRM |
| `PointBalance` | `int` | Ya | `0` | — | — | — | Tidak | Warisan, tidak dipakai aturan |
| `TotalSpendAmount` | `decimal(18,2)` | Ya | `0` | — | — | — | Tidak | Warisan, tidak dipakai aturan |
| `LastUpgradeDate`, `LastDowngradeDate` | `DateTimeOffset?` | Tidak | — | — | — | — | Tidak | Warisan, tidak dipakai (riwayat ada di `PatMembershipStatusHistory`) |
| `UpgradeDowngradeReason` | `string(250)?` | Tidak | — | — | — | — | Tidak | Warisan, tidak dipakai |
| `Notes` | `string(250)?` | Tidak | — | — | — | — | **Ya** | Catatan petugas. Satu-satunya kolom yang boleh diubah setelah Aktif |
| `RowVersion` | `Guid` | Ya | `Guid.NewGuid()` | — | — | — | Tidak | **Baru.** Pencegah tabrakan dua petugas. Diganti setiap perubahan |

## `PatMembershipStatusHistory` — Baru

Sumber model (rencana): `Areas/HealthServices/PatientManagement/Membership/Models/PatMembershipStatusHistory.cs`.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `PatientMembershipId` | `Guid` | Ya | — | Index `(PatientMembershipId, OccurredAt)` | FK `MstPatientMembership` | `Restrict` | Tidak | Membership yang berubah |
| `FromStatus` | `MembershipStatus?` (int) | Tidak | — | — | — | — | Tidak | Kosong pada baris pertama |
| `ToStatus` | `MembershipStatus` (int) | Ya | — | — | — | — | Tidak | Sama dengan `FromStatus` untuk perubahan catatan |
| `ActionCode` | `string(50)` | Ya | — | — | — | — | Tidak | Contoh: `REGISTERED`, `FEE_PAID`, `EXPIRED`, `SCHEDULE_STARTED`, `UNPAID_CANCELLED`, `CANCELLED`, `UPGRADED`, `LEGACY_FLAGGED`, `LEGACY_ACCEPTED`, `LEGACY_REJECTED`, `NOTES_UPDATED` |
| `Source` | `MembershipChangeSource` (int) | Ya | — | — | — | — | Tidak | `Staff`, `System`, `Billing` |
| `ActorUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Kosong bila sumbernya sistem |
| `OccurredAt` | `DateTimeOffset` | Ya | waktu server | (lihat atas) | — | — | Tidak | Waktu kejadian |
| `Reason` | `string(500)?` | Tidak | — | — | — | — | **Ya** | Alasan petugas |
| `ReferenceId` | `Guid?` | Tidak | — | — | — | — | Tidak | Rujukan tagihan atau refund |
| `OldNotes` | `string(250)?` | Tidak | — | — | — | — | **Ya** | Untuk `NOTES_UPDATED` |
| `NewNotes` | `string(250)?` | Tidak | — | — | — | — | **Ya** | Untuk `NOTES_UPDATED` |

## `MstMembershipTier` — Diperbarui

Sumber model: `Areas/Administrator/MasterData/Models/MstMembershipTier.cs`.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `TierCode` | `string` | Ya | — | Unik | — | — | Tidak | Kode tingkat |
| `TierName` | `string` | Ya | — | — | — | — | Tidak | Nama tampil |
| `TierType` | `MembershipTierType` (int) | Ya | `Regular` | — | — | — | Tidak | Hanya Silver(2)/Gold(3)/Platinum(4)/Executive(5) yang boleh didaftarkan |
| `CardTitle`, `CardColor`, `CardImagePath` | `string?` | Tidak | — | — | — | — | Tidak | Kartu, ditunda (`CRM-OQ-004`) |
| `PriorityLevel` | `int` | Ya | `0` | — | — | — | Tidak | Urutan untuk upgrade (`AG-04`) |
| `IsDefault`, `IsSelectableInKiosk`, `IsSelectableInAdmission`, `IsManagedByMarketingOnly` | `bool` | Ya | — | — | — | — | Tidak | Warisan, tidak dipakai aturan baru |
| `RegistrationDiscountPercent` … `PharmacyDiscountPercent` (6 kolom) | `decimal` | Ya | `0` | — | — | — | Tidak | Persen diskon per kelompok (`CRM-DEC-027`). Contoh: konsultasi 10 berarti 10% |
| `PriorityQueue` | `bool` | Ya | `false` | — | — | — | Tidak | Diisi `true` untuk empat tingkat (`CRM-DEC-015`) |
| `QueueAudience`, `PublicDisplayMode` | int enum | Ya | `Member`, `Default` | — | — | — | Tidak | Milik keputusan rawat jalan `RJ-DOC-DEC-055`/`057` |
| `FreeAnnualCheckup`, `FreeParking` | `bool` | Ya | `false` | — | — | — | Tidak | Warisan, tidak dipakai |
| `ValidityMonths` | `int` | Ya | `12` | — | — | — | Tidak | Panjang periode |
| `MinimumSpendAmount` | `decimal` | Ya | `0` | — | — | — | Tidak | Warisan, tidak dipakai |
| `AnnualFeeAmount` | `decimal(18,2)` | Ya | `0` | — | — | — | Tidak | **Baru.** Nominal iuran per periode. Harus > 0 agar tingkat bisa didaftarkan |
| `SortOrder`, `BenefitDescription`, `Description`, `IsActive` | — | — | — | — | — | — | Tidak | Warisan |

## Tabel Sudah Ada (kolom kunci saja)

| Tabel | Kolom yang dipakai modul ini | Sumber |
|---|---|---|
| `MstPatient` | `Id` (PK), `MedicalRecordNumber`, `IdentityNumber` (**Sensitif**), `PhoneNumber` (**Sensitif**), `IsMember`, `DefaultMembershipTierId`, `ActivePatientMembershipId`, `IsActive` | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatient.cs` |
| `RegQueue` | `PatientMembershipIdSnapshot`, `MembershipTierIdSnapshot`, `MembershipTierCodeSnapshot` | `Areas/HealthServices/RegistrationManagement/Models/RegQueue.cs:114-119` |
| `RegPatientEncounter` | `Id` (PK). Usulan `AG-01`: `PatientMembershipIdSnapshot uuid null`, `MembershipTierIdSnapshot uuid null` | `Areas/HealthServices/RegistrationManagement/Models/RegPatientEncounter.cs` |

## Skema DDL

> **Peringatan:** basis data project ini dibentuk EF Core Migrations. DDL di bawah adalah
> **dokumentasi bentuk tabel**, bukan skrip untuk dijalankan. Menjalankannya akan berbenturan
> dengan migration. Kolom audit `IdentityModel` tidak ditulis ulang.

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
-- MstPatientMembership: hanya kolom baru dan index yang berubah ditampilkan lengkap.
ALTER TABLE public."MstPatientMembership"
    ADD "RegistrationType"            integer       NOT NULL DEFAULT 1,  -- enum, HasConversion<int>
    ADD "PeriodStartDate"             date,
    ADD "PaymentDueAt"                timestamp with time zone,
    ADD "ActivatedAt"                 timestamp with time zone,
    ADD "FeeAmountSnapshot"           numeric(18,2) NOT NULL DEFAULT 0,
    ADD "PreviousPatientMembershipId" uuid,
    ADD "CancellationCategory"        integer,                           -- enum
    ADD "CancellationReason"          varchar(500),                      -- SENSITIF
    ADD "FeeChargeReferenceId"        uuid,
    ADD "RowVersion"                  uuid          NOT NULL;
ALTER TABLE public."MstPatientMembership"
    ALTER COLUMN "MembershipStatus" SET DEFAULT 7;                       -- PendingPayment
ALTER TABLE public."MstPatientMembership"
    ADD CONSTRAINT "FK_MstPatientMembership_MstPatientMembership_PreviousPatientMembershipId"
        FOREIGN KEY ("PreviousPatientMembershipId")
        REFERENCES public."MstPatientMembership" ("Id") ON DELETE RESTRICT;

DROP INDEX "IX_MstPatientMembership_PatientId_IsPrimary";
CREATE UNIQUE INDEX "UX_MstPatientMembership_Patient_Active"
    ON public."MstPatientMembership" ("PatientId") WHERE "MembershipStatus" = 1 AND "IsDelete" = false;
CREATE UNIQUE INDEX "UX_MstPatientMembership_Patient_Pending"
    ON public."MstPatientMembership" ("PatientId") WHERE "MembershipStatus" = 7 AND "IsDelete" = false;
CREATE UNIQUE INDEX "UX_MstPatientMembership_Patient_Scheduled"
    ON public."MstPatientMembership" ("PatientId") WHERE "MembershipStatus" = 8 AND "IsDelete" = false;
CREATE UNIQUE INDEX "UX_MstPatientMembership_FeeChargeReferenceId"
    ON public."MstPatientMembership" ("FeeChargeReferenceId") WHERE "FeeChargeReferenceId" IS NOT NULL;
CREATE INDEX "IX_MstPatientMembership_Status_ExpiredDate"
    ON public."MstPatientMembership" ("MembershipStatus", "ExpiredDate");
CREATE INDEX "IX_MstPatientMembership_Status_PeriodStartDate"
    ON public."MstPatientMembership" ("MembershipStatus", "PeriodStartDate");
CREATE INDEX "IX_MstPatientMembership_Status_PaymentDueAt"
    ON public."MstPatientMembership" ("MembershipStatus", "PaymentDueAt");
CREATE INDEX "IX_MstPatientMembership_PreviousPatientMembershipId"
    ON public."MstPatientMembership" ("PreviousPatientMembershipId");

CREATE TABLE public."PatMembershipStatusHistory" (
    "Id"                   uuid         NOT NULL,
    "PatientMembershipId"  uuid         NOT NULL,
    "FromStatus"           integer,                       -- enum
    "ToStatus"             integer      NOT NULL,         -- enum
    "ActionCode"           varchar(50)  NOT NULL,
    "Source"               integer      NOT NULL,         -- enum
    "ActorUserId"          uuid,
    "OccurredAt"           timestamp with time zone NOT NULL,
    "Reason"               varchar(500),                  -- SENSITIF
    "ReferenceId"          uuid,
    "OldNotes"             varchar(250),                  -- SENSITIF
    "NewNotes"             varchar(250),                  -- SENSITIF
    -- kolom audit IdentityModel tidak ditulis ulang di sini
    CONSTRAINT "PK_PatMembershipStatusHistory" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_PatMembershipStatusHistory_MstPatientMembership_PatientMembershipId"
        FOREIGN KEY ("PatientMembershipId")
        REFERENCES public."MstPatientMembership" ("Id") ON DELETE RESTRICT
);
CREATE INDEX "IX_PatMembershipStatusHistory_PatientMembershipId_OccurredAt"
    ON public."PatMembershipStatusHistory" ("PatientMembershipId", "OccurredAt");

ALTER TABLE public."MstMembershipTier"
    ADD "AnnualFeeAmount" numeric(18,2) NOT NULL DEFAULT 0;
```

---

## Revisi 1b (2026-12-03, `approved`, `CRM-DEC-053`)

Tidak ada tabel `Baru` atau `Diperbarui`, sehingga tidak ada bagian DDL baru. Satu nilai enum
bertambah pada kolom yang sudah ada: `MstPatientMembership.CancellationCategory` = `5`
(`SupersededByReversal`, "Induk dibalik", `CRM-DEC-051`). Kolom `integer` tanpa CHECK, sehingga
tidak butuh migration. Kolom yang
dipakai rekap dari tabel Billing didokumentasikan sebagai **Sudah ada** (kolom kunci saja).

### `BilMembershipFeeCharge` — Sudah ada (milik Billing-Kasir)

Sumber model: `Areas/HealthServices/BillingManagement/Billing/Models/BilMembershipFeeCharge.cs`.

| Kolom | Tipe | Null | Dipakai untuk | Sensitif |
|---|---|:---:|---|:---:|
| `Id` | `uuid` PK | Tidak | Kunci tagihan | Tidak |
| `ChargeNumber` | `varchar(50)` | Tidak | Nomor tagihan di rekap dan pencarian | Tidak |
| `MembershipId` | `uuid` FK unik ke `MstPatientMembership` (`Restrict`) | Tidak | Kunci gabung ke membership | Tidak |
| `FeeAmount` | `numeric` | Tidak | Nominal | Tidak |
| `PaidAmount` | `numeric` | Tidak | Dana bersih setelah pembalikan. Tetap terisi walau Dibatalkan | Tidak |
| `Status` | `varchar(30)` | Tidak | Status Bayar | Tidak |
| `PaymentDueAt` | `timestamptz` | Tidak | Batas bayar | Tidak |
| `SettledAt` | `timestamptz` | Ya | Dasar tanggal lunas. Kosong bila tidak Lunas | Tidak |
| `CancelledAt` | `timestamptz` | Ya | Ditampilkan di rincian | Tidak |
| `MembershipConfirmedAt` | `timestamptz` | Ya | Tidak dipakai rekap. Wajib dikosongkan pengirim kabar pembalikan (`DEC-CRM-007`) | Tidak |
| `CancellationReason` | `varchar(500)` | Ya | **Tidak** dipakai rekap | Ya |

### `BilMembershipFeeAllocation` — Sudah ada (milik Billing-Kasir)

| Kolom | Tipe | Null | Dipakai untuk | Sensitif |
|---|---|:---:|---|:---:|
| `Id` | `uuid` PK | Tidak | — | Tidak |
| `MembershipFeeChargeId` | `uuid` FK | Tidak | Kelompok per tagihan | Tidak |
| `SettlementId` | `uuid` | Tidak | `ReversedAt` per settlement di rincian | Tidak |
| `AllocatedAt` | `timestamptz` | Tidak | `ReversedAt` | Tidak |
| `ReversesAllocationId` | `uuid` | Ya | Terisi = baris pembalik. Dasar `HasReversal` | Tidak |

### `BilTender` — Sudah ada (milik Billing-Kasir)

Sumber model: `Areas/HealthServices/BillingManagement/Billing/Models/BilTender.cs`.

| Kolom | Dipakai rincian? | Sensitif |
|---|:---:|:---:|
| `Id`, `SettlementId`, `PaymentMethodId`, `Amount`, `Status`, `KwitansiNumber`, `AttemptedAt`, `SettledAt` | Ya | Tidak |
| `CreateBy` (pembuat tender = kasir), `CashierShiftId`, `CashierReferenceNote` | **Tidak** (`CRM-DEC-048`) | Ya untuk catatan |
| `ProviderReference`, `ProviderStatusCode`, `LastProviderEventId`, `LastProviderPayloadHash` | **Tidak** | Ya |

### Kolom pasien di rekap

Rekap hanya membaca `MstPatient.FullName` dan `MstPatient.MedicalRecordNumber` (`S6-G-04`).
NIK, No. Telp, alamat, dan tanggal lahir tidak dibaca. Nama pasien tergolong data pribadi:
tidak boleh masuk teks audit unduhan.

---

# Revisi 2 — Modul Customer Relationship Management (2026-12-15, `approved` `CRM-DEC-080`)

Seluruh tabel di bawah mewarisi `IdentityModel`, sehingga memiliki kolom audit `CreateDateTime`,
`CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`, `CancelDateTime`, `CancelBy`,
`IsCancel`, dan `IsDelete`. Kolom-kolom itu tidak diulang. Penghapusan bersifat penandaan lewat
`IsDelete`. Semua waktu disimpan UTC (`timestamp with time zone`). Tanggal bisnis seperti jatuh tempo
pengingat disimpan sebagai `date` menurut kalender WIB. Enum disimpan sebagai `integer`
(`HasConversion<int>`). Semua tabel `Baru`, schema `public`, prefix `Crm` menunggu `CRM-OQ-016`.

Konkurensi optimistis memakai pola modul ini: kolom `RowVersion` bertipe `uuid`, ditandai
`IsConcurrencyToken()`, dan diganti setiap perintah ubah. Klien mengirim `expectedRowVersion`, dan
nilai yang berbeda ditolak 409 (`VAL-17`, berlaku juga untuk revisi 2).

Penanda **Sensitif = Ya** berarti kolom itu **MUST NOT** masuk custom logger, pemberitahuan staf, maupun
contoh dokumentasi berisi data asli.

## `MstCrmComplaintCategory` — Baru

Lokasi model: `Areas/Corporate/CustomerRelationshipManagement/MasterData/Models/MstCrmComplaintCategory.cs`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `CategoryCode` | `string(20)` | Ya | — | UK tersaring `IsDelete = false` | — | — | Tidak | Huruf besar, contoh `PLY` |
| `CategoryName` | `string(100)` | Ya | — | — | — | — | Tidak | Contoh "Pelayanan petugas" |
| `Description` | `string(300)` | Tidak | — | — | — | — | Tidak | Contoh isi kategori |
| `SortOrder` | `int` | Ya | `0` | — | — | — | Tidak | Urutan pilihan |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Nonaktif = tidak bisa dipilih |

## `MstCrmComplaintLevelTarget` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `Level` | `CrmComplaintLevel` | Ya | — | UK | — | — | Tidak | `1` Hijau, `2` Kuning, `3` Merah |
| `DisplayName` | `string(30)` | Ya | — | — | — | — | Tidak | "Hijau (ringan)" |
| `ColorHex` | `string(7)` | Ya | — | — | — | — | Tidak | `#RRGGBB` |
| `ResolutionTargetValue` | `int` | Ya | — | — | — | — | Tidak | CHECK `> 0` |
| `ResolutionTargetUnit` | `CrmTargetUnit` | Ya | — | — | — | — | Tidak | `1` Jam, `2` Hari kerja |
| `EscalateToManagement` | `bool` | Ya | `false` | — | — | — | Tidak | Merah = `true` |
| `RowVersion` | `Guid` | Ya | `Guid.NewGuid()` | — | — | — | Tidak | Konkurensi |

## `MstCrmCampaignActivityType` — Baru (`MVP-7`)

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `ActivityTypeCode` | `string(20)` | Ya | — | UK tersaring | — | — | Tidak | Contoh `SKRINING` |
| `ActivityTypeName` | `string(100)` | Ya | — | — | — | — | Tidak | — |
| `SortOrder` | `int` | Ya | `0` | — | — | — | Tidak | — |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | — |

## `MstCrmSetting` — Baru

Satu baris `SettingCode = DEFAULT`.

| Kolom | Tipe | Wajib | Bawaan | Validasi | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `SettingCode` | `string(20)` | Ya | `DEFAULT` | UK | Tidak | — |
| `InitialResponseHours` | `int` | Ya | `24` | 1–168 | Tidak | `CRM-DEC-059` |
| `ComplaintDueSoonHours` | `int` | Ya | `4` | 1–72 | Tidak | `DSN-CRM-14` |
| `SurveyLinkValidityDays` | `int` | Ya | `7` | 1–30 | Tidak | `G-05` |
| `SurveySendDelayMinutes` | `int` | Ya | `60` | 0–1440 | Tidak | `G-05` |
| `SurveySendWindowStart` | `TimeOnly` | Ya | `08:00` | < akhir | Tidak | WIB |
| `SurveySendWindowEnd` | `TimeOnly` | Ya | `20:00` | > mulai | Tidak | WIB |
| `LowNpsMax` | `int` | Ya | `6` | 0–10 | Tidak | `CRM-ASM-007` |
| `LowIkmItemMax` | `int` | Ya | `2` | 1–4 | Tidak | `CRM-ASM-007` |
| `MembershipExpiryReminderDays` | `int` | Ya | `30` | 1–90 | Tidak | `CRM-DEC-063` |
| `LeadUncontactedDays` | `int` | Ya | `3` | 1–30 | Tidak | `CRM-DEC-063` |
| `PostDischargeCallDay` | `int` | Ya | `3` | 1–30 | Tidak | `CRM-DEC-063` |
| `CampaignEmailBatchSize` | `int` | Ya | `50` | 1–500 | Tidak | Batas kirim per putaran |
| `WorkCalendarId` | `Guid?` | Tidak | — | Kalender aktif | Tidak | FK `MstWorkCalendar`, `Restrict`. Kosong = kalender `IsDefault` (`DSN-CRM-17`) |
| `ClinicalKeywordBlocklist` | `string(1000)` | Tidak | — | — | Tidak | Kata yang ditolak di label dan kriteria segmen (`VAL-58`), dipisah koma |
| `RowVersion` | `Guid` | Ya | `Guid.NewGuid()` | — | Tidak | Konkurensi |

## `CrmStatusHistory` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `AggregateType` | `CrmStatusHistoryAggregate` | Ya | — | Index bersama `AggregateId` | — | — | Tidak | `1` Calon pasien, `2` Pengingat, `3` Kampanye, `4` Permintaan hapus, `5` Kuesioner |
| `AggregateId` | `Guid` | Ya | — | Index | Tanpa FK (polimorfik) | — | Tidak | — |
| `FromStatus` | `int?` | Tidak | — | — | — | — | Tidak | Kosong saat dibuat |
| `ToStatus` | `int` | Ya | — | — | — | — | Tidak | — |
| `Reason` | `string(1000)` | Tidak | — | — | — | — | **Ya** | Alasan Tidak Berminat, batal, tolak |
| `ActorUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | Kosong = sistem |
| `OccurredAt` | `DateTime` | Ya | — | — | — | — | Tidak | — |

## `CrmEmailAttempt` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `SourceType` | `CrmEmailSourceType` | Ya | — | Index bersama `SourceId` | — | — | Tidak | `1` Undangan survei, `2` Penerima kampanye |
| `SourceId` | `Guid` | Ya | — | Index | Tanpa FK | — | Tidak | — |
| `AttemptedAt` | `DateTime` | Ya | — | — | — | — | Tidak | — |
| `Outcome` | `CrmEmailAttemptOutcome` | Ya | — | — | — | — | Tidak | `1` Terkirim, `2` Gagal, `3` Email dimatikan |
| `FailureCategory` | `string(50)` | Tidak | — | — | — | — | Tidak | Kategori singkat, **tanpa** alamat |

## `CrmJobCheckpoint` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | Tidak | — |
| `JobName` | `string(60)` | Ya | — | UK | Tidak | `SurveyArrivals`, `PostDischarge`, `MembershipExpiry`, dan lainnya |
| `LastProcessedAt` | `DateTime?` | Tidak | — | — | Tidak | Batas data sumber terakhir |
| `LastRunAt` | `DateTime?` | Tidak | — | — | Tidak | — |
| `LastRunSummary` | `string(500)` | Tidak | — | — | Tidak | Angka saja, contoh "dibuat 12, dilewati 3" |

## `CrmServiceComplaint` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `ComplaintNumber` | `string(20)` | Ya | Deret `PGD-` | UK | — | — | Tidak | Dari sistem |
| `ReceivedAt` | `DateTime` | Ya | Sekarang | Index | — | — | Tidak | Tidak berubah (`INV-CRM-07`) |
| `IntakeChannel` | `CrmComplaintIntakeChannel` | Ya | — | — | — | — | Tidak | `1` Langsung, `2` Telepon, `3` WA, `4` Email, `5` Kotak saran, `6` Media sosial, `7` Website |
| `ReporterType` | `CrmComplaintReporterType` | Ya | — | — | — | — | Tidak | `1` Pasien, `2` Keluarga/pengunjung, `3` Anonim |
| `PatientId` | `Guid?` | Bersyarat | — | Index | FK `MstPatient` | `Restrict` | Tidak | Wajib bila pelapor Pasien |
| `ReporterName` | `string(200)` | Bersyarat | — | — | — | — | **Ya** | Wajib bila Keluarga/pengunjung |
| `ReporterRelationship` | `string(100)` | Tidak | — | — | — | — | **Ya** | Hubungan dengan pasien |
| `ReporterContact` | `string(100)` | Bersyarat | — | — | — | — | **Ya** | Wajib bila Keluarga/pengunjung. Pasien memakai kontak master |
| `IncidentAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu kejadian menurut pelapor |
| `IncidentLocation` | `string(200)` | Tidak | — | — | — | — | Tidak | — |
| `Description` | `string(4000)` | Ya | — | — | — | — | **Ya** | Kata-kata pelapor (`CRM-DEC-056`) |
| `SocialMediaUrl` | `string(500)` | Tidak | — | — | — | — | **Ya** | Wajib bila saluran Media sosial |
| `CategoryId` | `Guid` | Ya | — | Index | FK `MstCrmComplaintCategory` | `Restrict` | Tidak | — |
| `Level` | `CrmComplaintLevel` | Ya | — | Index | — | — | Tidak | Merah bila Diduga IKP (`INV-CRM-08`, CHECK) |
| `Status` | `CrmComplaintStatus` | Ya | `1` | Index bersama `ResponsibleDepartmentId` | — | — | Tidak | `1` Diterima, `2` Diteruskan, `3` Dijawab, `4` Selesai |
| `ClosureType` | `CrmComplaintClosureType?` | Bersyarat | — | — | — | — | Tidak | `1` Diselesaikan, `2` Duplikat. Wajib saat Selesai |
| `ResponsibleDepartmentId` | `Guid?` | Bersyarat | — | Index | FK `MstDepartment` | `Restrict` | Tidak | Wajib sejak Diteruskan |
| `InitialResponseDueAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Kosong untuk anonim (`DSN-CRM-09`) |
| `InitialResponseAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `InitialResponseNote` | `string(500)` | Tidak | — | — | — | — | **Ya** | Cara dan isi tanggapan awal |
| `ResolutionDueAt` | `DateTime` | Ya | Dihitung | Index | — | — | Tidak | Bagian 25.1 |
| `IsSuspectedIncident` | `bool` | Ya | `false` | Index | — | — | Tidak | Diduga IKP |
| `IncidentRecipientMissing` | `bool` | Ya | `false` | — | — | — | Tidak | Peringatan "belum ada penerima IKP" |
| `IncidentReportReference` | `string(100)` | Tidak | — | — | — | — | Tidak | Nomor laporan IKP dari Tim Mutu |
| `ParentComplaintId` | `Guid?` | Tidak | — | Index | FK diri sendiri | `Restrict` | Tidak | Lanjutan; induk wajib Selesai (`INV-CRM-11`) |
| `DuplicateOfComplaintId` | `Guid?` | Tidak | — | — | FK diri sendiri | `Restrict` | Tidak | `G-04` |
| `ResultConveyedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | `INV-CRM-09` |
| `ResultConveyedMethod` | `CrmResultConveyMethod?` | Tidak | — | — | — | — | Tidak | `1` Telepon, `2` WA, `3` Email, `4` Surat, `5` Tatap muka |
| `ResultConveyedNote` | `string(1000)` | Tidak | — | — | — | — | **Ya** | — |
| `AnonymousClosureNote` | `string(500)` | Bersyarat | — | — | — | — | Tidak | Wajib saat menutup pengaduan anonim |
| `ClosedAt` | `DateTime?` | Tidak | — | Index | — | — | Tidak | — |
| `ClosedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | `Guid.NewGuid()` | — | — | — | Tidak | Konkurensi |

CHECK yang dipasang:

- `Level = 3` bila `IsSuspectedIncident = true`;
- `PatientId` tidak kosong bila `ReporterType = 1`;
- `ClosureType` dan `ClosedAt` terisi bila dan hanya bila `Status = 4`.

## `CrmServiceComplaintEvent` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ComplaintId` | `Guid` | Ya | Index bersama `OccurredAt` | FK `CrmServiceComplaint` | `Restrict` | Tidak | — |
| `EventType` | `CrmComplaintEventType` | Ya | — | — | — | Tidak | `1` Diterima, `2` Tingkat diubah, `3` Diteruskan, `4` Unit dialihkan, `5` Dijawab, `6` Dikembalikan, `7` IKP dipasang, `8` IKP dilepas, `9` Rujukan IKP dicatat, `10` Tanggapan awal, `11` Hasil disampaikan, `12` Selesai, `13` Selesai duplikat, `14` Isi dikoreksi, `15` Pemberitahuan Terlambat, `16` Pemberitahuan eskalasi, `17` Pemberitahuan IKP, `18` Peringatan tanpa penerima IKP |
| `FromValue` | `string(200)` | Tidak | — | — | — | Tidak | Contoh "Kuning" |
| `ToValue` | `string(200)` | Tidak | — | — | — | Tidak | Contoh "Merah" |
| `Reason` | `string(1000)` | Bersyarat | — | — | — | **Ya** | Wajib untuk tingkat, alih unit, kembalikan, IKP |
| `PreviousContent` | `string(4000)` | Tidak | — | — | — | **Ya** | Isi lama saat koreksi (`G-04`) |
| `RecipientCount` | `int?` | Tidak | — | — | — | Tidak | Untuk kejadian pemberitahuan |
| `ActorUserId` | `Guid?` | Tidak | — | — | — | Tidak | Kosong = sistem |
| `OccurredAt` | `DateTime` | Ya | — | — | — | Tidak | — |

## `CrmServiceComplaintResponse` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ComplaintId` | `Guid` | Ya | Index | FK `CrmServiceComplaint` | `Restrict` | Tidak | — |
| `DepartmentId` | `Guid` | Ya | — | FK `MstDepartment` | `Restrict` | Tidak | Departemen penjawab |
| `Cause` | `string(2000)` | Ya | — | — | — | **Ya** | Penyebab |
| `ActionTaken` | `string(2000)` | Ya | — | — | — | **Ya** | Tindakan |
| `Resolution` | `string(2000)` | Ya | — | — | — | **Ya** | Penyelesaian |
| `RespondedByUserId` | `Guid` | Ya | — | — | — | Tidak | — |
| `RespondedAt` | `DateTime` | Ya | — | — | — | Tidak | — |
| `ReviewOutcome` | `CrmComplaintResponseReview` | Ya | — | — | — | Tidak | `1` Menunggu, `2` Diterima, `3` Dikembalikan |
| `ReturnReason` | `string(1000)` | Bersyarat | — | — | — | **Ya** | Wajib bila dikembalikan |
| `ReviewedByUserId` | `Guid?` | Tidak | — | — | — | Tidak | — |
| `ReviewedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |

## `CrmSurveyQuestionnaire` — Baru

| Kolom | Tipe | Wajib | Index | Sensitif | Keterangan |
| --- | --- | :---: | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | Tidak | — |
| `QuestionnaireCode` | `string(30)` | Ya | UK bersama `VersionNumber` | Tidak | Contoh `IKM-RJ` |
| `VersionNumber` | `int` | Ya | — | Tidak | Dimulai dari 1 |
| `QuestionnaireName` | `string(150)` | Ya | — | Tidak | — |
| `ArrivalType` | `CrmArrivalType` | Ya | UK tersaring `Status = 2` | Tidak | `1` RJ, `2` IGD, `3` Rawat inap, `4` MCU. Satu Aktif per jenis (`INV-CRM-27`) |
| `Status` | `CrmQuestionnaireStatus` | Ya | — | Tidak | `1` Draf, `2` Aktif, `3` Digantikan |
| `ActivatedAt` | `DateTime?` | Tidak | — | Tidak | — |
| `ActivatedByUserId` | `Guid?` | Tidak | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | Tidak | — |

## `CrmSurveyQuestion` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `QuestionnaireId` | `Guid` | Ya | UK bersama `QuestionCode` | FK `CrmSurveyQuestionnaire` | `Restrict` | Tidak | — |
| `QuestionCode` | `string(20)` | Ya | — | — | — | Tidak | `U1`–`U9`, `NPS`, `KOMENTAR`, atau kode bebas |
| `QuestionText` | `string(500)` | Ya | — | — | — | Tidak | — |
| `AnswerType` | `CrmSurveyAnswerType` | Ya | — | — | — | Tidak | `1` Skala 1–4, `2` NPS 0–10, `3` Isian bebas |
| `IkmElementNumber` | `int?` | Tidak | — | — | — | Tidak | 1–9; hanya untuk skala 1–4 |
| `IsRequired` | `bool` | Ya | — | — | — | Tidak | — |
| `SortOrder` | `int` | Ya | — | — | — | Tidak | — |

## `CrmSurveyInvitation` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `ArrivalType` | `CrmArrivalType` | Ya | — | — | — | — | Tidak | — |
| `EncounterId` | `Guid?` | Bersyarat | — | UK tersaring `EncounterId IS NOT NULL` | FK `RegPatientEncounter` | `Restrict` | Tidak | RJ, IGD, MCU. Dikosongkan saat anonimisasi |
| `InpatientEpisodeId` | `Guid?` | Bersyarat | — | UK tersaring | FK `InpEpisode` | `Restrict` | Tidak | Rawat inap. Dikosongkan saat anonimisasi |
| `PatientId` | `Guid?` | Tidak | — | Index | FK `MstPatient` | `Restrict` | Tidak | Dikosongkan saat anonimisasi |
| `ServiceUnitId` | `Guid` | Ya | — | Index | FK `MstServiceUnit` | `Restrict` | Tidak | Tetap setelah anonimisasi |
| `DoctorId` | `Guid?` | Tidak | — | — | — | — | Tidak | Salinan untuk laporan per dokter. Bukan FK; dikosongkan saat anonimisasi |
| `ArrivalCompletedAt` | `DateTime` | Ya | — | — | — | — | Tidak | `CompletedAt` atau `PhysicallyLeftAt` |
| `DischargeType` | `int?` | Tidak | — | — | — | — | Tidak | Salinan `InpDischargeType` |
| `QuestionnaireId` | `Guid` | Ya | — | — | FK `CrmSurveyQuestionnaire` | `Restrict` | Tidak | Versi Aktif saat dibuat |
| `TokenHash` | `string(64)` | Ya | — | UK | — | — | **Ya** | SHA-256 heksadesimal (`DSN-CRM-19`) |
| `Status` | `CrmSurveyInvitationStatus` | Ya | `1` | Index bersama `ScheduledSendAt` | — | — | Tidak | `1` Menunggu, `2` Terkirim, `3` Diisi, `4` Kedaluwarsa, `5` Dibatalkan |
| `ScheduledSendAt` | `DateTime` | Ya | — | — | — | — | Tidak | `G-05` |
| `SentAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `ExpiresAt` | `DateTime` | Ya | — | — | — | — | Tidak | — |
| `CompletedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `CancelReason` | `CrmContactBlockReason?` | Tidak | — | — | — | — | Tidak | Alasan batal |
| `RowVersion` | `Guid` | Ya | — | — | — | — | Tidak | — |

CHECK: tepat satu dari `EncounterId`/`InpatientEpisodeId` terisi, **atau** keduanya kosong bila
`PatientId` kosong (setelah anonimisasi).

## `CrmSurveyResponse` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `InvitationId` | `Guid` | Ya | **UK** | FK `CrmSurveyInvitation` | `Restrict` | Tidak | Satu jawaban (`INV-CRM-14`) |
| `QuestionnaireId` | `Guid` | Ya | — | FK `CrmSurveyQuestionnaire` | `Restrict` | Tidak | Versi yang dipakai |
| `FillChannel` | `CrmSurveyFillChannel` | Ya | — | — | — | Tidak | `1` Tautan email, `2` Tablet, `3` QR |
| `SubmittedAt` | `DateTime` | Ya | Index | — | — | Tidak | — |
| `OpenedByUserId` | `Guid?` | Tidak | — | — | — | Tidak | Petugas tablet |
| `ArrivalType` | `CrmArrivalType` | Ya | — | — | — | Tidak | Salinan untuk statistik |
| `ServiceUnitId` | `Guid` | Ya | Index | — | — | Tidak | Salinan |
| `ArrivalDate` | `DateOnly` | Ya | — | — | — | Tidak | Tanggal WIB kedatangan |
| `NpsScore` | `int?` | Tidak | — | — | — | Tidak | 0–10 |
| `IkmScore` | `decimal(5,2)?` | Tidak | — | — | — | Tidak | Rata-rata unsur × 25 |
| `IsLowScore` | `bool` | Ya | Index | — | — | Tidak | `CRM-ASM-007` |

## `CrmSurveyAnswer` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ResponseId` | `Guid` | Ya | UK bersama `QuestionId` | FK `CrmSurveyResponse` | `Restrict` | Tidak | — |
| `QuestionId` | `Guid` | Ya | — | FK `CrmSurveyQuestion` | `Restrict` | Tidak | — |
| `LikertValue` | `int?` | Tidak | — | — | — | Tidak | 1–4 |
| `NpsValue` | `int?` | Tidak | — | — | — | Tidak | 0–10 |
| `TextValue` | `string(2000)` | Tidak | — | — | — | **Ya** | Komentar pasien; dikosongkan saat anonimisasi |

## `CrmFollowUpTask` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `TaskType` | `CrmFollowUpTaskType` | Ya | — | Index | — | — | Tidak | `1` Manual, `2` Membership berakhir, `3` Skor survei rendah, `4` Target pengaduan, `5` Calon pasien belum dihubungi, `6` Telepon pasca pulang, `7` Periksa cara pulang |
| `SubjectType` | `CrmSubjectType?` | Bersyarat | — | — | — | — | Tidak | Kosong hanya untuk `4` atas pengaduan anonim |
| `PatientId` | `Guid?` | Bersyarat | — | Index | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | — | Index | FK `CrmLead` | `Restrict` | Tidak | FK dipasang di migration 2 |
| `SourceId` | `Guid?` | Tidak | — | — | Tanpa FK | — | Tidak | Membership, jawaban survei, pengaduan, calon pasien, episode |
| `TriggerKey` | `string(150)` | Tidak | — | UK tersaring `TriggerKey IS NOT NULL` | — | — | Tidak | `INV-CRM-16` |
| `IsAgainstMedicalAdvice` | `bool` | Ya | `false` | — | — | — | Tidak | Tanda APS |
| `Title` | `string(200)` | Ya | — | — | — | — | Tidak | Dibentuk sistem tanpa isi klinis |
| `Notes` | `string(1000)` | Tidak | — | — | — | — | **Ya** | — |
| `DueDate` | `DateOnly` | Ya | — | Index bersama `Status` | — | — | Tidak | Tanggal WIB |
| `Status` | `CrmFollowUpTaskStatus` | Ya | `1` | Index | — | — | Tidak | `1` Terbuka, `2` Diambil, `3` Selesai, `4` Dibatalkan |
| `ClaimedByUserId` | `Guid?` | Tidak | — | Index | — | — | Tidak | `G-07` |
| `ClaimedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `Outcome` | `string(1000)` | Bersyarat | — | — | — | — | **Ya** | Wajib saat Selesai (`INV-CRM-17`) |
| `CancelReason` | `string(500)` | Bersyarat | — | — | — | — | Tidak | Wajib saat Dibatalkan |
| `IsCancelledBySystem` | `bool` | Ya | `false` | — | — | — | Tidak | `DSN-CRM-08` |
| `CompletedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `CompletedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | — | — | — | Tidak | — |

## `CrmLead` — Baru (`MVP-6`)

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `LeadNumber` | `string(20)` | Ya | Deret `CPS-` | UK | — | — | Tidak | — |
| `FullName` | `string(200)` | Ya | — | — | — | — | **Ya** | Diganti teks tetap saat anonimisasi |
| `PhoneNumber` | `string(30)` | Bersyarat | — | Index | — | — | **Ya** | Satu kontak wajib (`G-08`). Disimpan dalam bentuk ternormalisasi `62…` |
| `WhatsAppNumber` | `string(30)` | Bersyarat | — | Index | — | — | **Ya** | — |
| `Email` | `string(200)` | Bersyarat | — | — | — | — | **Ya** | — |
| `Source` | `CrmLeadSource` | Ya | — | Index | — | — | Tidak | `1` Telepon, `2` WA, `3` Media sosial, `4` Website, `5` Pameran/acara, `6` Kampanye, `7` Rujukan perusahaan, `8` Lainnya |
| `SourceCampaignId` | `Guid?` | Tidak | — | Index | FK `CrmCampaign` | `Restrict` | Tidak | FK dipasang di migration 3 |
| `ServiceInterest` | `string(200)` | Tidak | — | — | — | — | Tidak | Contoh "Paket MCU" |
| `Notes` | `string(1000)` | Tidak | — | — | — | — | **Ya** | — |
| `Status` | `CrmLeadStatus` | Ya | `1` | Index | — | — | Tidak | `1` Baru, `2` Dihubungi, `3` Tertarik, `4` Menjadi Pasien, `5` Tidak Berminat |
| `LinkedPatientId` | `Guid?` | Tidak | — | Index | FK `MstPatient` | `Restrict` | Tidak | Sekali isi (`INV-CRM-01`) |
| `LinkedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Dasar laporan konversi |
| `LinkedByUserId` | `Guid?` | Tidak | — | — | — | — | Tidak | — |
| `NotInterestedReason` | `string(500)` | Bersyarat | — | — | — | — | **Ya** | Wajib bila Tidak Berminat |
| `IsAnonymized` | `bool` | Ya | `false` | — | — | — | Tidak | — |
| `AnonymizedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | — | — | — | Tidak | — |

CHECK: `LinkedPatientId` terisi bila dan hanya bila `Status = 4`.

## `CrmContactProfile` — Baru

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | — |
| `SubjectType` | `CrmSubjectType` | Ya | — | — | — | — | Tidak | `1` Pasien, `2` Calon pasien |
| `PatientId` | `Guid?` | Bersyarat | — | UK tersaring | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | — | UK tersaring | FK `CrmLead` | `Restrict` | Tidak | FK dipasang di migration 2 |
| `PreferredChannel` | `CrmContactChannel?` | Tidak | — | — | — | — | Tidak | `1` WA, `2` SMS, `3` Email, `4` Telepon |
| `PreferredContactTime` | `string(100)` | Tidak | — | — | — | — | Tidak | Contoh "sore setelah 16.00" |
| `IsDoNotContact` | `bool` | Ya | `false` | Index | — | — | Tidak | `CRM-DEC-072` |
| `IsDoNotContactPermanent` | `bool` | Ya | `false` | — | — | — | Tidak | `INV-CRM-05`; hanya dari permintaan hapus |
| `DoNotContactReason` | `string(500)` | Bersyarat | — | — | — | — | **Ya** | Contoh "pasien meninggal" |
| `DoNotContactAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | — |
| `NeedsContactUpdate` | `bool` | Ya | `false` | Index | — | — | Tidak | Hanya pasien |
| `NeedsContactUpdateNote` | `string(500)` | Bersyarat | — | — | — | — | **Ya** | Bisa memuat nomor baru yang disebut pasien |
| `ContactFingerprint` | `string(64)` | Bersyarat | — | — | — | — | Tidak | SHA-256 dari telepon + WA + email master saat tanda dipasang |
| `IsAnonymized` | `bool` | Ya | `false` | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | — | — | — | Tidak | — |

CHECK: tepat satu dari `PatientId`/`LeadId` terisi dan cocok dengan `SubjectType`;
`IsDoNotContactPermanent` hanya bila `IsDoNotContact`.

## `CrmContactProfileLabel` — Baru (`MVP-6`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ProfileId` | `Guid` | Ya | UK bersama `Label` | FK `CrmContactProfile` | `Restrict` | Tidak | — |
| `Label` | `string(50)` | Ya | Index | — | — | Tidak | Administratif saja (`VAL-58`) |

## `CrmContactProfileEvent` — Baru

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ProfileId` | `Guid` | Ya | Index | FK `CrmContactProfile` | `Restrict` | Tidak | — |
| `EventType` | `CrmContactProfileEventType` | Ya | — | — | — | Tidak | `1` Preferensi diubah, `2` Label diubah, `3` Jangan dihubungi dipasang, `4` Jangan dihubungi dilepas, `5` Perlu Pembaruan dipasang, `6` Perlu Pembaruan hilang otomatis, `7` Perlu Pembaruan ditutup, `8` Dianonimkan |
| `Reason` | `string(500)` | Bersyarat | — | — | — | **Ya** | — |
| `ActorUserId` | `Guid?` | Tidak | — | — | — | Tidak | Kosong = sistem |
| `OccurredAt` | `DateTime` | Ya | — | — | — | Tidak | — |

## `CrmPromotionConsent` — Baru (`MVP-6`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `ProfileId` | `Guid` | Ya | Index `(ProfileId, Channel, RecordedAt DESC)` | FK `CrmContactProfile` | `Restrict` | Tidak | — |
| `Channel` | `CrmContactChannel` | Ya | — | — | — | Tidak | — |
| `IsGranted` | `bool` | Ya | — | — | — | Tidak | `true` beri, `false` cabut |
| `RecordedAt` | `DateTime` | Ya | — | — | — | Tidak | — |
| `RecordedByUserId` | `Guid` | Ya | — | — | — | Tidak | — |
| `EvidenceNote` | `string(200)` | Ya | — | — | — | Tidak | Contoh "telepon 1 Des, disetujui lisan" |

Tidak pernah diubah atau dihapus, termasuk saat anonimisasi.

## `CrmInteraction` — Baru (`MVP-6`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `SubjectType` | `CrmSubjectType` | Ya | — | — | — | Tidak | — |
| `PatientId` | `Guid?` | Bersyarat | Index | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | Index | FK `CrmLead` | `Restrict` | Tidak | — |
| `InteractionAt` | `DateTime` | Ya | Index | — | — | Tidak | — |
| `Channel` | `CrmInteractionChannel` | Ya | — | — | — | Tidak | `1` Telepon, `2` WA, `3` Tatap muka, `4` Email, `5` Lainnya |
| `Direction` | `CrmInteractionDirection` | Ya | — | — | — | Tidak | `1` Masuk, `2` Keluar |
| `Summary` | `string(2000)` | Ya | — | — | — | **Ya** | Diganti teks tetap saat anonimisasi |
| `Outcome` | `string(200)` | Tidak | — | — | — | Tidak | — |
| `FollowUpTaskId` | `Guid?` | Tidak | — | FK `CrmFollowUpTask` | `Restrict` | Tidak | Dicatat saat menyelesaikan pengingat |
| `CorrectsInteractionId` | `Guid?` | Tidak | — | FK diri sendiri | `Restrict` | Tidak | — |
| `ActorUserId` | `Guid` | Ya | — | — | — | Tidak | — |

## `CrmDataErasureRequest` — Baru (`MVP-6`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `RequestNumber` | `string(20)` | Ya | UK | — | — | Tidak | Deret `PHD-` |
| `SubjectType` | `CrmSubjectType` | Ya | — | — | — | Tidak | — |
| `PatientId` | `Guid?` | Bersyarat | Index | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | Index | FK `CrmLead` | `Restrict` | Tidak | — |
| `ReceivedAt` | `DateTime` | Ya | — | — | — | Tidak | — |
| `IntakeChannel` | `CrmErasureIntakeChannel` | Ya | — | — | — | Tidak | `1` Langsung, `2` Telepon, `3` Email, `4` Surat, `5` Lainnya |
| `Status` | `CrmErasureStatus` | Ya | Index | — | — | Tidak | `1` Dicatat, `2` Diproses, `3` Ditolak |
| `RejectReason` | `string(500)` | Bersyarat | — | — | — | Tidak | `DSN-CRM-12` |
| `ProcessedByUserId` | `Guid?` | Tidak | — | — | — | Tidak | — |
| `ProcessedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | — | — | Tidak | — |

Tidak ada kolom yang menyalin data yang dihapus.

## `CrmCampaign` — Baru (`MVP-7`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `CampaignNumber` | `string(20)` | Ya | UK | — | — | Tidak | Deret `KMP-` |
| `Title` | `string(200)` | Ya | — | — | — | Tidak | — |
| `ActivityTypeId` | `Guid` | Ya | Index | FK `MstCrmCampaignActivityType` | `Restrict` | Tidak | — |
| `EventStartAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `EventEndAt` | `DateTime?` | Tidak | — | — | — | Tidak | ≥ mulai |
| `Location` | `string(200)` | Tidak | — | — | — | Tidak | — |
| `ServiceReferenceText` | `string(300)` | Tidak | — | — | — | Tidak | Rujukan paket/tarif sebagai teks (`2-K`) |
| `EmailSubject` | `string(200)` | Bersyarat | — | — | — | Tidak | Wajib bila email dipakai |
| `EmailBody` | `string(4000)` | Bersyarat | — | — | — | Tidak | Teks biasa |
| `WhatsAppText` | `string(1000)` | Bersyarat | — | — | — | Tidak | Wajib bila WA dipakai |
| `UseEmail` | `bool` | Ya | — | — | — | Tidak | — |
| `UseWhatsApp` | `bool` | Ya | — | — | — | Tidak | — |
| `SegmentCriteriaJson` | `jsonb` | Ya | — | — | — | Tidak | Bentuk di `contracts/api-contract.md` `CrmSegmentCriteria`. Hanya kriteria administratif (`INV-CRM-23`) |
| `SegmentPreviewCount` | `int?` | Tidak | — | — | — | Tidak | Jumlah saat diajukan |
| `Status` | `CrmCampaignStatus` | Ya | Index | — | — | Tidak | `1` Draf, `2` Diajukan, `3` Disetujui, `4` Berjalan, `5` Selesai, `6` Ditolak, `7` Dibatalkan |
| `SubmittedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `ApprovedByUserId` | `Guid?` | Tidak | — | — | — | Tidak | CHECK ≠ `CreateBy` (`INV-CRM-19`) |
| `ApprovedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `RejectReason` | `string(500)` | Bersyarat | — | — | — | Tidak | — |
| `CancelReason` | `string(500)` | Bersyarat | — | — | — | Tidak | — |
| `StartedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `CompletedAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `RowVersion` | `Guid` | Ya | — | — | — | Tidak | — |

Catatan: `CreateBy` dari `IdentityModel` adalah penyusun. CHECK empat mata dipasang pada basis data
bila tipe `CreateBy` memungkinkan; service tetap memeriksanya lebih dulu.

## `CrmCampaignRecipient` — Baru (`MVP-7`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `CampaignId` | `Guid` | Ya | Index bersama `Status`, `Channel` | FK `CrmCampaign` | `Restrict` | Tidak | — |
| `SubjectType` | `CrmSubjectType` | Ya | — | — | — | Tidak | — |
| `PatientId` | `Guid?` | Bersyarat | UK tersaring `(CampaignId, PatientId, Channel)` | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | UK tersaring `(CampaignId, LeadId, Channel)` | FK `CrmLead` | `Restrict` | Tidak | — |
| `Channel` | `CrmCampaignChannel` | Ya | — | — | — | Tidak | `1` Email, `2` WA |
| `Status` | `CrmCampaignRecipientStatus` | Ya | — | — | — | Tidak | `1` Menunggu, `2` Terkirim, `3` Terkirim manual, `4` Gagal, `5` Dikeluarkan |
| `ExcludedReason` | `CrmContactBlockReason?` | Tidak | — | — | — | Tidak | — |
| `SentAt` | `DateTime?` | Tidak | — | — | — | Tidak | — |
| `SentByUserId` | `Guid?` | Tidak | — | — | — | Tidak | Petugas WA manual |
| `AttemptCount` | `int` | Ya | — | — | — | Tidak | Bawaan 0 |

## `CrmCampaignParticipant` — Baru (`MVP-7`)

| Kolom | Tipe | Wajib | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
| --- | --- | :---: | --- | --- | --- | :---: | --- |
| `Id` | `Guid` | Ya | PK | — | — | Tidak | — |
| `CampaignId` | `Guid` | Ya | Index | FK `CrmCampaign` | `Restrict` | Tidak | — |
| `PatientId` | `Guid?` | Bersyarat | UK tersaring `(CampaignId, PatientId)` | FK `MstPatient` | `Restrict` | Tidak | — |
| `LeadId` | `Guid?` | Bersyarat | UK tersaring `(CampaignId, LeadId)` | FK `CrmLead` | `Restrict` | Tidak | Peserta tanpa No. RM |
| `AttendedAt` | `DateTime` | Ya | — | — | — | Tidak | — |
| `Notes` | `string(500)` | Tidak | — | — | — | **Ya** | — |

## Tabel Sudah Ada yang Dibaca Revisi 2 (kolom kunci saja)

| Tabel | Kolom yang dipakai | Sumber lengkap |
|---|---|---|
| `MstPatient` | `Id`, `MedicalRecordNumber`, `FullName`, `BirthDate`, `Gender`, `IdentityNumber`, `PhoneNumber`, `WhatsAppNumber`, `Email`, `ProvinceId`/`CityId`/`DistrictId`, `IsDeceased`, `DeceasedDate` | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatient.cs` |
| `RegPatientEncounter` | `Id`, `PatientId`, `EncounterType`, `EncounterStatus`, `EncounterDate`, `CompletedAt`, `ServiceUnitId`, `ClinicId`, `DoctorId`, `PaymentType`, `SourceEncounterId`. **Tidak pernah dibaca:** `ChiefComplaint`, `Notes` | `Areas/HealthServices/RegistrationManagement/Models/RegPatientEncounter.cs` |
| `InpEpisode` | `Id`, `EncounterId`, `PatientId`, `PhysicallyLeftAt`, `DischargeType`, `EpisodeStatus` | `Areas/HealthServices/InPatientManagement/Models/InpEpisode.cs` |
| `MstPatientMembership` | `Id`, `PatientId`, `MembershipStatus`, `ExpiredDate` (tanggal akhir), `MembershipTierId` | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatientMembership.cs` |
| `MstDepartment` | `Id`, `DepartmentCode`, `DepartmentName`, `IsActive` | `Areas/Corporate/HumanResource/MasterData/Organization/Models/MstDepartment.cs` |
| `MstOrganizationUnit` | `Id`, `DepartmentId` | `.../Organization/Models/MstOrganizationUnit.cs` |
| `MstServiceUnit` | `Id`, `ServiceUnitName`, `OrganizationUnitId` | `Areas/HealthServices/MasterData/Models/MstServiceUnit.cs` |
| `MstWorkCalendar`, `MstHoliday` | `IsDefault`, `CalendarYear`, `IsActive`; `StartDate`, `EndDate`, `IsActive` | `Areas/Corporate/HumanResource/MasterData/AttendanceAndSchedule/Models/` |
| `AspNetUserOrganization` | `UserId`, `DepartmentId`, `PositionId`, `IsActive`, `EffectiveStartDate`, `EffectiveEndDate` | `Models/ApplicationUserOrganization.cs` |

## Skema DDL — Revisi 2

> **Peringatan.** Basis data project ini dibentuk EF Core Migrations. DDL di bawah adalah
> **dokumentasi bentuk tabel**, bukan skrip yang dijalankan. Menjalankannya akan berbenturan dengan
> migration. Kolom audit `IdentityModel` tidak ditulis ulang. Bentuk akhir mengikuti berkas configuration
> di `Repositories/Configurations/Corporate/CustomerRelationshipManagement/`.

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.
CREATE TABLE public."MstCrmComplaintLevelTarget" (
    "Id" uuid NOT NULL, "Level" integer NOT NULL, "DisplayName" varchar(30) NOT NULL,
    "ColorHex" varchar(7) NOT NULL, "ResolutionTargetValue" integer NOT NULL,
    "ResolutionTargetUnit" integer NOT NULL, "EscalateToManagement" boolean NOT NULL,
    "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_MstCrmComplaintLevelTarget" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_MstCrmComplaintLevelTarget_Value" CHECK ("ResolutionTargetValue" > 0)
);
CREATE UNIQUE INDEX "IX_MstCrmComplaintLevelTarget_Level" ON public."MstCrmComplaintLevelTarget" ("Level");

CREATE TABLE public."MstCrmComplaintCategory" (
    "Id" uuid NOT NULL, "CategoryCode" varchar(20) NOT NULL, "CategoryName" varchar(100) NOT NULL,
    "Description" varchar(300), "SortOrder" integer NOT NULL DEFAULT 0, "IsActive" boolean NOT NULL DEFAULT true,
    CONSTRAINT "PK_MstCrmComplaintCategory" PRIMARY KEY ("Id")
);
CREATE UNIQUE INDEX "IX_MstCrmComplaintCategory_CategoryCode" ON public."MstCrmComplaintCategory" ("CategoryCode")
    WHERE "IsDelete" = false;

CREATE TABLE public."CrmServiceComplaint" (
    "Id" uuid NOT NULL, "ComplaintNumber" varchar(20) NOT NULL, "ReceivedAt" timestamptz NOT NULL,
    "IntakeChannel" integer NOT NULL, "ReporterType" integer NOT NULL, "PatientId" uuid,
    "ReporterName" varchar(200),            -- SENSITIF
    "ReporterRelationship" varchar(100),    -- SENSITIF
    "ReporterContact" varchar(100),         -- SENSITIF
    "IncidentAt" timestamptz, "IncidentLocation" varchar(200),
    "Description" varchar(4000) NOT NULL,   -- SENSITIF
    "SocialMediaUrl" varchar(500),          -- SENSITIF
    "CategoryId" uuid NOT NULL, "Level" integer NOT NULL, "Status" integer NOT NULL, "ClosureType" integer,
    "ResponsibleDepartmentId" uuid, "InitialResponseDueAt" timestamptz, "InitialResponseAt" timestamptz,
    "InitialResponseNote" varchar(500),     -- SENSITIF
    "ResolutionDueAt" timestamptz NOT NULL, "IsSuspectedIncident" boolean NOT NULL DEFAULT false,
    "IncidentRecipientMissing" boolean NOT NULL DEFAULT false, "IncidentReportReference" varchar(100),
    "ParentComplaintId" uuid, "DuplicateOfComplaintId" uuid, "ResultConveyedAt" timestamptz,
    "ResultConveyedMethod" integer,
    "ResultConveyedNote" varchar(1000),     -- SENSITIF
    "AnonymousClosureNote" varchar(500), "ClosedAt" timestamptz, "ClosedByUserId" uuid, "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmServiceComplaint" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmServiceComplaint_MstPatient_PatientId" FOREIGN KEY ("PatientId")
        REFERENCES public."MstPatient" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CrmServiceComplaint_MstCrmComplaintCategory_CategoryId" FOREIGN KEY ("CategoryId")
        REFERENCES public."MstCrmComplaintCategory" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CrmServiceComplaint_MstDepartment_ResponsibleDepartmentId" FOREIGN KEY ("ResponsibleDepartmentId")
        REFERENCES public."MstDepartment" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CrmServiceComplaint_CrmServiceComplaint_ParentComplaintId" FOREIGN KEY ("ParentComplaintId")
        REFERENCES public."CrmServiceComplaint" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CrmServiceComplaint_CrmServiceComplaint_DuplicateOfComplaintId" FOREIGN KEY ("DuplicateOfComplaintId")
        REFERENCES public."CrmServiceComplaint" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmServiceComplaint_IncidentIsRed" CHECK (NOT "IsSuspectedIncident" OR "Level" = 3),
    CONSTRAINT "CK_CrmServiceComplaint_PatientReporter" CHECK ("ReporterType" <> 1 OR "PatientId" IS NOT NULL),
    CONSTRAINT "CK_CrmServiceComplaint_Closed" CHECK (("Status" = 4) = ("ClosedAt" IS NOT NULL AND "ClosureType" IS NOT NULL))
);
CREATE UNIQUE INDEX "IX_CrmServiceComplaint_ComplaintNumber" ON public."CrmServiceComplaint" ("ComplaintNumber");
CREATE INDEX "IX_CrmServiceComplaint_Status_ResponsibleDepartmentId" ON public."CrmServiceComplaint" ("Status", "ResponsibleDepartmentId");
CREATE INDEX "IX_CrmServiceComplaint_ResolutionDueAt" ON public."CrmServiceComplaint" ("ResolutionDueAt");

CREATE TABLE public."CrmSurveyInvitation" (
    "Id" uuid NOT NULL, "ArrivalType" integer NOT NULL, "EncounterId" uuid, "InpatientEpisodeId" uuid,
    "PatientId" uuid, "ServiceUnitId" uuid NOT NULL, "DoctorId" uuid, "ArrivalCompletedAt" timestamptz NOT NULL,
    "DischargeType" integer, "QuestionnaireId" uuid NOT NULL,
    "TokenHash" varchar(64) NOT NULL,       -- SENSITIF
    "Status" integer NOT NULL, "ScheduledSendAt" timestamptz NOT NULL, "SentAt" timestamptz,
    "ExpiresAt" timestamptz NOT NULL, "CompletedAt" timestamptz, "CancelReason" integer, "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmSurveyInvitation" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmSurveyInvitation_RegPatientEncounter_EncounterId" FOREIGN KEY ("EncounterId")
        REFERENCES public."RegPatientEncounter" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_CrmSurveyInvitation_InpEpisode_InpatientEpisodeId" FOREIGN KEY ("InpatientEpisodeId")
        REFERENCES public."InpEpisode" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmSurveyInvitation_OneArrival" CHECK (
        ("EncounterId" IS NOT NULL AND "InpatientEpisodeId" IS NULL)
        OR ("EncounterId" IS NULL AND "InpatientEpisodeId" IS NOT NULL)
        OR ("EncounterId" IS NULL AND "InpatientEpisodeId" IS NULL AND "PatientId" IS NULL))
);
CREATE UNIQUE INDEX "IX_CrmSurveyInvitation_EncounterId" ON public."CrmSurveyInvitation" ("EncounterId") WHERE "EncounterId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmSurveyInvitation_InpatientEpisodeId" ON public."CrmSurveyInvitation" ("InpatientEpisodeId") WHERE "InpatientEpisodeId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmSurveyInvitation_TokenHash" ON public."CrmSurveyInvitation" ("TokenHash");
CREATE INDEX "IX_CrmSurveyInvitation_Status_ScheduledSendAt" ON public."CrmSurveyInvitation" ("Status", "ScheduledSendAt");

CREATE UNIQUE INDEX "IX_CrmSurveyResponse_InvitationId" ON public."CrmSurveyResponse" ("InvitationId");
CREATE UNIQUE INDEX "IX_CrmSurveyAnswer_ResponseId_QuestionId" ON public."CrmSurveyAnswer" ("ResponseId", "QuestionId");
CREATE UNIQUE INDEX "IX_CrmSurveyQuestionnaire_Code_Version" ON public."CrmSurveyQuestionnaire" ("QuestionnaireCode", "VersionNumber");
CREATE UNIQUE INDEX "IX_CrmSurveyQuestionnaire_ActivePerArrivalType" ON public."CrmSurveyQuestionnaire" ("ArrivalType") WHERE "Status" = 2;

CREATE TABLE public."CrmFollowUpTask" (
    "Id" uuid NOT NULL, "TaskType" integer NOT NULL, "SubjectType" integer, "PatientId" uuid, "LeadId" uuid,
    "SourceId" uuid, "TriggerKey" varchar(150), "IsAgainstMedicalAdvice" boolean NOT NULL DEFAULT false,
    "Title" varchar(200) NOT NULL,
    "Notes" varchar(1000),                  -- SENSITIF
    "DueDate" date NOT NULL, "Status" integer NOT NULL, "ClaimedByUserId" uuid, "ClaimedAt" timestamptz,
    "Outcome" varchar(1000),                -- SENSITIF
    "CancelReason" varchar(500), "IsCancelledBySystem" boolean NOT NULL DEFAULT false,
    "CompletedAt" timestamptz, "CompletedByUserId" uuid, "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmFollowUpTask" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmFollowUpTask_MstPatient_PatientId" FOREIGN KEY ("PatientId")
        REFERENCES public."MstPatient" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmFollowUpTask_DoneHasOutcome" CHECK ("Status" <> 3 OR "Outcome" IS NOT NULL),
    CONSTRAINT "CK_CrmFollowUpTask_CancelHasReason" CHECK ("Status" <> 4 OR "CancelReason" IS NOT NULL)
);
CREATE UNIQUE INDEX "IX_CrmFollowUpTask_TriggerKey" ON public."CrmFollowUpTask" ("TriggerKey") WHERE "TriggerKey" IS NOT NULL;
CREATE INDEX "IX_CrmFollowUpTask_Status_DueDate" ON public."CrmFollowUpTask" ("Status", "DueDate");

CREATE TABLE public."CrmContactProfile" (
    "Id" uuid NOT NULL, "SubjectType" integer NOT NULL, "PatientId" uuid, "LeadId" uuid,
    "PreferredChannel" integer, "PreferredContactTime" varchar(100),
    "IsDoNotContact" boolean NOT NULL DEFAULT false, "IsDoNotContactPermanent" boolean NOT NULL DEFAULT false,
    "DoNotContactReason" varchar(500),      -- SENSITIF
    "DoNotContactAt" timestamptz, "NeedsContactUpdate" boolean NOT NULL DEFAULT false,
    "NeedsContactUpdateNote" varchar(500),  -- SENSITIF
    "ContactFingerprint" varchar(64), "IsAnonymized" boolean NOT NULL DEFAULT false, "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmContactProfile" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmContactProfile_MstPatient_PatientId" FOREIGN KEY ("PatientId")
        REFERENCES public."MstPatient" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmContactProfile_OneSubject" CHECK (
        ("SubjectType" = 1 AND "PatientId" IS NOT NULL AND "LeadId" IS NULL)
        OR ("SubjectType" = 2 AND "LeadId" IS NOT NULL AND "PatientId" IS NULL)),
    CONSTRAINT "CK_CrmContactProfile_PermanentNeedsFlag" CHECK (NOT "IsDoNotContactPermanent" OR "IsDoNotContact")
);
CREATE UNIQUE INDEX "IX_CrmContactProfile_PatientId" ON public."CrmContactProfile" ("PatientId") WHERE "PatientId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmContactProfile_LeadId" ON public."CrmContactProfile" ("LeadId") WHERE "LeadId" IS NOT NULL;

CREATE TABLE public."CrmLead" (
    "Id" uuid NOT NULL, "LeadNumber" varchar(20) NOT NULL,
    "FullName" varchar(200) NOT NULL,       -- SENSITIF
    "PhoneNumber" varchar(30),              -- SENSITIF
    "WhatsAppNumber" varchar(30),           -- SENSITIF
    "Email" varchar(200),                   -- SENSITIF
    "Source" integer NOT NULL, "SourceCampaignId" uuid, "ServiceInterest" varchar(200),
    "Notes" varchar(1000),                  -- SENSITIF
    "Status" integer NOT NULL, "LinkedPatientId" uuid, "LinkedAt" timestamptz, "LinkedByUserId" uuid,
    "NotInterestedReason" varchar(500),     -- SENSITIF
    "IsAnonymized" boolean NOT NULL DEFAULT false, "AnonymizedAt" timestamptz, "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmLead" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmLead_MstPatient_LinkedPatientId" FOREIGN KEY ("LinkedPatientId")
        REFERENCES public."MstPatient" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmLead_LinkedOnlyWhenPatient" CHECK (("Status" = 4) = ("LinkedPatientId" IS NOT NULL))
);
CREATE UNIQUE INDEX "IX_CrmLead_LeadNumber" ON public."CrmLead" ("LeadNumber");
CREATE INDEX "IX_CrmLead_PhoneNumber" ON public."CrmLead" ("PhoneNumber");
CREATE INDEX "IX_CrmLead_WhatsAppNumber" ON public."CrmLead" ("WhatsAppNumber");

CREATE TABLE public."CrmCampaign" (
    "Id" uuid NOT NULL, "CampaignNumber" varchar(20) NOT NULL, "Title" varchar(200) NOT NULL,
    "ActivityTypeId" uuid NOT NULL, "EventStartAt" timestamptz, "EventEndAt" timestamptz,
    "Location" varchar(200), "ServiceReferenceText" varchar(300), "EmailSubject" varchar(200),
    "EmailBody" varchar(4000), "WhatsAppText" varchar(1000), "UseEmail" boolean NOT NULL,
    "UseWhatsApp" boolean NOT NULL, "SegmentCriteriaJson" jsonb NOT NULL, "SegmentPreviewCount" integer,
    "Status" integer NOT NULL, "SubmittedAt" timestamptz, "ApprovedByUserId" uuid, "ApprovedAt" timestamptz,
    "RejectReason" varchar(500), "CancelReason" varchar(500), "StartedAt" timestamptz, "CompletedAt" timestamptz,
    "RowVersion" uuid NOT NULL,
    CONSTRAINT "PK_CrmCampaign" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CrmCampaign_MstCrmCampaignActivityType_ActivityTypeId" FOREIGN KEY ("ActivityTypeId")
        REFERENCES public."MstCrmCampaignActivityType" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_CrmCampaign_HasChannel" CHECK ("UseEmail" OR "UseWhatsApp")
);
CREATE UNIQUE INDEX "IX_CrmCampaign_CampaignNumber" ON public."CrmCampaign" ("CampaignNumber");

CREATE UNIQUE INDEX "IX_CrmCampaignRecipient_Patient" ON public."CrmCampaignRecipient" ("CampaignId", "PatientId", "Channel") WHERE "PatientId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmCampaignRecipient_Lead" ON public."CrmCampaignRecipient" ("CampaignId", "LeadId", "Channel") WHERE "LeadId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmCampaignParticipant_Patient" ON public."CrmCampaignParticipant" ("CampaignId", "PatientId") WHERE "PatientId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmCampaignParticipant_Lead" ON public."CrmCampaignParticipant" ("CampaignId", "LeadId") WHERE "LeadId" IS NOT NULL;
CREATE UNIQUE INDEX "IX_CrmContactProfileLabel_ProfileId_Label" ON public."CrmContactProfileLabel" ("ProfileId", "Label");
CREATE UNIQUE INDEX "IX_CrmJobCheckpoint_JobName" ON public."CrmJobCheckpoint" ("JobName");
CREATE UNIQUE INDEX "IX_CrmDataErasureRequest_RequestNumber" ON public."CrmDataErasureRequest" ("RequestNumber");
CREATE INDEX "IX_CrmPromotionConsent_Profile_Channel_RecordedAt" ON public."CrmPromotionConsent" ("ProfileId", "Channel", "RecordedAt" DESC);
```

Tabel yang tidak ditulis lengkap pada DDL di atas memiliki bentuk lurus dari tabel kamus datanya: kolom
dan tipe sama, setiap FK `ON DELETE RESTRICT`, dan index sesuai kolom Index. Tabel-tabel itu adalah
`MstCrmCampaignActivityType`, `MstCrmSetting`, `CrmStatusHistory`, `CrmEmailAttempt`, `CrmJobCheckpoint`,
`CrmServiceComplaintEvent`, `CrmServiceComplaintResponse`, `CrmSurveyQuestionnaire`, `CrmSurveyQuestion`,
`CrmSurveyResponse`, `CrmSurveyAnswer`, `CrmContactProfileLabel`, `CrmContactProfileEvent`,
`CrmPromotionConsent`, `CrmInteraction`, `CrmDataErasureRequest`, `CrmCampaignRecipient`, dan
`CrmCampaignParticipant`.

**Jebakan harness uji.** Harness SQLite melepas `IsUnique` pada index tersaring. Uji bentrok untuk
`TriggerKey`, `EncounterId`, `InpatientEpisodeId`, dan satu-kuesioner-aktif wajib menegakkan kunci unik
secara eksplisit, atau dibuktikan di PostgreSQL. Bila tidak, uji akan lulus atau gagal secara palsu.
