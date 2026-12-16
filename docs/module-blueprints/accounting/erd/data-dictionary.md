# Kamus Data — Modul Accounting

| Field | Value |
|---|---|
| Blueprint ID | `ACC-BP-001` · Revision `3` · Status `draft` |
| Cakupan | MVP tulang punggung akuntansi (`ACC-DEC-009`) |
| Backend SHA | `aa837d784ff51cb2b889cf975ada3a204018f1f5` |

Seluruh tabel mewarisi `IdentityModel`, sehingga memiliki kolom audit `CreateDateTime`,
`CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`, `CancelDateTime`,
`CancelBy`, `IsCancel`, dan `IsDelete`. Kolom-kolom itu **tidak diulang** pada tabel di bawah.

Penghapusan bersifat penandaan melalui `IsDelete`, bukan penghapusan baris. Untuk jurnal
berstatus `Posted`, penandaan itu tetap dilarang oleh `ACC-DEC-006`.

Seluruh nama tabel berawalan `Acc` masih **sementara** sampai `ACC-DEP-002` selesai.

## Catatan tentang kolom sensitif

Modul Accounting MVP **tidak menyimpan satu pun data pribadi** — tidak ada kolom pasien maupun
pegawai. Yang perlu dijaga adalah **rahasia bisnis**: nilai uang dan keterangan jurnal.

Kolom bertanda **Ya** pada kolom Sensitif tidak boleh masuk ke custom logger, dan tidak boleh
dipakai sebagai contoh berisi angka asli di dokumentasi.

---

## 1. `AccChartOfAccount` — status `Baru`

Menyimpan satu akun pada daftar akun.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `AccountCode` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Badan hukum pemilik buku (`ACC-DEC-037`) |
| `AccountCode` | `string(20)` | Ya | — | Unique bersama `LegalEntityId` | — | — | Tidak | Kode akun, contoh `1-1001`. Tidak boleh diubah setelah dipakai (`ACC-DEC-023`) |
| `AccountName` | `string(200)` | Ya | — | Index | — | — | Tidak | Nama akun, contoh `Kas Besar` |
| `ParentAccountId` | `Guid?` | Tidak | — | Index | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Akun induk. Kosong bila akun tingkat pertama |
| `AccountLevel` | `int` | Ya | `1` | — | — | — | Tidak | Kedalaman susunan, 1 sampai 5 |
| `AccountType` | `int` | Ya | — | Index | — | — | Tidak | Enum `AccountType`, `HasConversion<int>` |
| `NormalBalance` | `int` | Ya | — | — | — | — | Tidak | Enum `NormalBalance`. Disimpan tersendiri agar akun kontra dapat ditangani |
| `IsPostable` | `bool` | Ya | `false` | — | — | — | Tidak | Menerima transaksi atau tidak. Wajib `false` bila punya anak (`ACC-DEC-022`) |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Tidak boleh dimatikan bila saldo belum nol (`ACC-DEC-024`) |
| `IsControlAccount` | `bool` | Ya | `false` | Index | — | — | Tidak | **Baru `ACC-DEC-064`.** Akun bertanda ini **menolak baris jurnal manual**; pencatatannya hanya sah lewat kejadian akuntansi atau subledger. Berlaku untuk Kas Kasir, Kas Kecil, Piutang, dan Hutang |
| `EffectiveStartDate` | `DateTime?` | Tidak | — | — | — | — | Tidak | Mulai berlaku |
| `Description` | `string(500)?` | Tidak | — | — | — | — | Tidak | Keterangan bebas |

## 2. `AccJournalType` — status `Baru`

Menyimpan jenis jurnal beserta aturan alurnya.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `JournalTypeCode` | `string(10)` | Ya | — | Unique | — | — | Tidak | Contoh `JU`, `JP`, `JB`, `SA` |
| `JournalTypeName` | `string(100)` | Ya | — | — | — | — | Tidak | Contoh `Jurnal Umum` |
| `NumberPrefix` | `string(10)` | Ya | — | — | — | — | Tidak | Awalan nomor jurnal. **Wajib dari master**, tidak boleh ditulis di kode |
| `RequiresApproval` | `bool` | Ya | `true` | — | — | — | Tidak | Mewujudkan `ACC-DEC-010` |
| `IsSystemType` | `bool` | Ya | `false` | — | — | — | Tidak | Jenis sistem tidak dapat dihapus pengguna |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Penanda aktif |

Tidak ada `LegalEntityId`: jenis jurnal berlaku sama untuk semua badan hukum.

## 3. `AccAccountingPeriod` — status `Baru`

Menyimpan satu periode akuntansi beserta statusnya.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `PeriodCode` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Setiap badan hukum menutup bukunya sendiri |
| `PeriodCode` | `string(7)` | Ya | — | Unique bersama `LegalEntityId` | — | — | Tidak | Bentuk `2026-09` (`ACC-DEC-013`) |
| `FiscalYear` | `int` | Ya | — | Index | — | — | Tidak | Sama dengan tahun kalender |
| `PeriodMonth` | `int` | Ya | — | — | — | — | Tidak | 1 sampai 12 |
| `StartDate` | `DateTime` | Ya | — | — | — | — | Tidak | Tanggal 1 bulan itu |
| `EndDate` | `DateTime` | Ya | — | — | — | — | Tidak | Tanggal terakhir bulan itu |
| `PeriodStatus` | `int` | Ya | `1` (`Open`) | Index | — | — | Tidak | Enum `AccountingPeriodStatus`, `HasConversion<int>` |
| `ClosedBy` | `Guid?` | Tidak | — | — | — | — | Tidak | Pengguna yang menutup |
| `ClosedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu penutupan |
| `ReopenedBy` | `Guid?` | Tidak | — | — | — | — | Tidak | Pengguna yang membuka kembali |
| `ReopenedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pembukaan kembali |
| `LastReasonNote` | `string(500)?` | Tidak | — | — | — | — | Tidak | Alasan terakhir. Wajib diisi saat membuka kembali (`ACC-DEC-027`) |

## 4. `AccJournal` — status `Baru`

Kepala satu catatan transaksi akuntansi. Aggregate root.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `JournalNumber` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Satu jurnal tidak boleh mencampur dua badan hukum |
| `JournalNumber` | `string(30)` | Ya | — | Unique bersama `LegalEntityId` | — | — | Tidak | Contoh `JU/2026/09/00001`. Boleh ada nomor terlewat (`ACC-DEC-014`) |
| `JournalTypeId` | `Guid` | Ya | — | Index | FK ke `AccJournalType` | `Restrict` | Tidak | Menentukan awalan nomor dan aturan alur |
| `AccountingPeriodId` | `Guid` | Ya | — | Index | FK ke `AccAccountingPeriod` | `Restrict` | Tidak | Ditentukan sistem dari `AccountingDate` |
| `DocumentNumber` | `string(50)?` | Tidak | — | — | — | — | Tidak | Nomor dokumen sumber, misalnya nomor faktur pemasok |
| `DocumentDate` | `DateTime?` | Tidak | — | — | — | Tidak | Tanggal dokumen sumber |
| `AccountingDate` | `DateTime` | Ya | — | Index | — | — | Tidak | Menentukan periode. Inilah tanggal yang dipakai laporan |
| `Description` | `string(500)` | Ya | — | — | — | — | **Ya** | Keterangan jurnal. Rahasia bisnis, tidak boleh masuk logger |
| `JournalStatus` | `int` | Ya | `1` (`Draft`) | Index | — | — | Tidak | Enum `JournalStatus`, `HasConversion<int>` |
| `TotalDebit` | `decimal(18,2)` | Ya | `0` | — | — | — | **Ya** | **Salinan** dari jumlah baris. Bukan sumber kebenaran |
| `TotalCredit` | `decimal(18,2)` | Ya | `0` | — | — | — | **Ya** | **Salinan** dari jumlah baris. Bukan sumber kebenaran |
| `SubmittedBy` | `Guid?` | Tidak | — | — | — | — | Tidak | Pengaju |
| `SubmittedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pengajuan |
| `ApprovedBy` | `Guid?` | Tidak | — | — | — | — | Tidak | Penyetuju. Tidak boleh sama dengan `CreateBy` (`ACC-DEC-016`) |
| `ApprovedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu persetujuan |
| `PostedBy` | `Guid?` | Tidak | — | — | — | — | Tidak | Pengesah |
| `PostedAt` | `DateTime?` | Tidak | — | — | — | — | Tidak | Waktu pengesahan |
| `RejectionReason` | `string(500)?` | Tidak | — | — | — | — | Tidak | Wajib diisi saat menolak |
| `ReversalOfJournalId` | `Guid?` | Tidak | — | Index | FK ke `AccJournal` | `Restrict` | Tidak | Jurnal yang dikoreksi. Kosong bila jurnal biasa |
| `CorrectionType` | `int?` | Tidak | — | — | — | — | Tidak | Enum `JournalCorrectionType`. Kosong bila bukan koreksi |

## 5. `AccJournalLine` — status `Baru`

Satu baris jurnal. Sumber tunggal buku besar.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `JournalId` | `Guid` | Ya | — | Unique bersama `LineNumber` | FK ke `AccJournal` | `Cascade` | Tidak | Induk jurnal |
| `LineNumber` | `int` | Ya | — | Unique bersama `JournalId` | — | — | Tidak | Urutan baris, mulai dari 1 |
| `AccountId` | `Guid` | Ya | — | Index | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Wajib akun yang menerima transaksi dan aktif |
| `CostCenterId` | `Guid?` | Tidak | — | Index | FK ke `MstCostCenter` | `Restrict` | Tidak | **Wajib bila akun berjenis `Expense`** (`ACC-DEC-019`) |
| `Description` | `string(500)?` | Tidak | — | — | — | — | **Ya** | Keterangan baris |
| `DebitAmount` | `decimal(18,2)` | Ya | `0` | — | — | — | **Ya** | Nol bila baris ini kredit |
| `CreditAmount` | `decimal(18,2)` | Ya | `0` | — | — | — | **Ya** | Nol bila baris ini debit |

`JournalId` memakai `Cascade`, berbeda dari relasi lain yang memakai `Restrict`. Ini disengaja:
baris jurnal tidak punya makna tanpa jurnalnya, dan penghapusan jurnal hanya mungkin saat masih
`Draft`. Untuk jurnal `Posted`, penghapusan sudah dilarang di lapis service sehingga cascade tidak
pernah tercapai.

## 6. `AccJournalApproval` — status `Baru`

Riwayat tindakan pada sebuah jurnal. Tidak pernah diubah maupun dihapus.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `JournalId` | `Guid` | Ya | — | Index | FK ke `AccJournal` | `Restrict` | Tidak | Jurnal yang ditindaklanjuti |
| `ApprovalAction` | `int` | Ya | — | — | — | — | Tidak | Enum `JournalApprovalAction`, `HasConversion<int>` |
| `ActionBy` | `Guid` | Ya | — | Index | — | — | Tidak | Pelaku tindakan |
| `ActionAt` | `DateTime` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | Waktu tindakan |
| `Reason` | `string(500)?` | Tidak | — | — | — | — | Tidak | Wajib untuk `Rejected` dan `Reversed` |

`JournalId` memakai `Restrict`, bukan `Cascade`. Riwayat persetujuan adalah bukti audit dan tidak
boleh ikut terhapus.

## 7. `AccNumberSeries` — status `Baru`

Alokator nomor jurnal milik Accounting. Bentuknya meniru `BilNumberSeries` di
`Areas/HealthServices/BillingManagement/Billing/Models/BilNumberSeries.cs@aa837d7`, karena
`ACC-DEC-004` melarang Accounting menulis tabel Billing dan `QBE-CODE-006` menuntut alokator yang
atomik dan ber-scope.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `SequenceKey` | `string(50)` | Ya | — | Unique bersama `ScopeKey` | — | — | Tidak | Identitas deret, misalnya jenis jurnal per badan hukum |
| `ScopeKey` | `string(50)` | Ya | — | Unique bersama `SequenceKey` | — | — | Tidak | Cakupan reset. Untuk nomor jurnal berbentuk `yyyyMM` |
| `ResetPolicy` | `string(20)` | Ya | — | — | — | — | Tidak | `NEVER`, `YEARLY`, `MONTHLY`, atau `DAILY`. Nomor jurnal memakai `MONTHLY` |
| `CurrentValue` | `long` | Ya | `0` | — | — | — | Tidak | Nilai terakhir yang dialokasikan |
| `LastAllocatedAt` | `DateTimeOffset` | Ya | — | — | — | — | Tidak | Waktu alokasi terakhir |

Tabel ini **tidak** menyimpan nomor jurnal itu sendiri — nomornya tersimpan di
`AccJournal.JournalNumber`. Ia hanya menyimpan penghitungnya.

Alokasi wajib berada di dalam transaction dan didahului `pg_advisory_xact_lock`, sesuai pola
repository. Nomor terlewat tetap diizinkan (`ACC-DEC-014`); nomor kembar tidak. Rinciannya di
`roadmap/backend-roadmap.md` bagian `BE-ACC-010`.

## 8. `MstCostCenter` — status `Sudah ada`

Dimiliki Corporate / Human Resource / Master Data / Organization. **Tidak diubah** modul ini.
Sumber lengkap: `Areas/Corporate/HumanResource/MasterData/Organization/Models/MstCostCenter.cs@aa837d7`.

Kolom kunci yang dipakai Accounting:

| Kolom | Tipe | Keterangan bagi Accounting |
|---|---|---|
| `Id` | `Guid` | Tujuan FK dari `AccJournalLine.CostCenterId` |
| `LegalEntityId` | `Guid` | Wajib sama dengan badan hukum jurnalnya |
| `CostCenterCode` | `string(50)` | Ditampilkan pada daftar pilihan |
| `CostCenterName` | `string(200)` | Ditampilkan pada daftar pilihan |
| `IsActive` | `bool` | Hanya yang aktif boleh dipilih |
| `AccountingCode` | `string(100)?` | **Tidak dibaca Accounting.** Maknanya perlu diperjelas pemilik Human Resource setelah Accounting menjadi pemilik COA |

## 9. `MstLegalEntity` — status `Sudah ada`

Dimiliki Corporate / Master Data. **Tidak diubah** modul ini.
Sumber lengkap: `Repositories/ApplicationDbContext.cs#MstLegalEntities@aa837d7`.

| Kolom | Tipe | Keterangan bagi Accounting |
|---|---|---|
| `Id` | `Guid` | Tujuan FK dari `AccChartOfAccount`, `AccAccountingPeriod`, dan `AccJournal` |

---

## Bentuk DDL

> **Peringatan.** Basis data project ini dibentuk EF Core Migrations, **bukan** skrip SQL manual.
> DDL di bawah adalah **dokumentasi bentuk tabel**, bukan skrip yang dijalankan. Menjalankannya
> akan berbenturan dengan migration. Sumber kebenarannya adalah berkas configuration di
> `Repositories/Configurations/Corporate/AccountingManagement/`.

Kolom audit `IdentityModel` tidak ditulis ulang pada DDL di bawah.

```sql
-- Bentuk tabel sebagaimana dihasilkan EF Core. Bukan skrip untuk dijalankan.

CREATE TABLE public."AccChartOfAccount" (
    "Id"                  uuid          NOT NULL,
    "LegalEntityId"       uuid          NOT NULL,
    "AccountCode"         varchar(20)   NOT NULL,
    "AccountName"         varchar(200)  NOT NULL,
    "ParentAccountId"     uuid,
    "AccountLevel"        integer       NOT NULL DEFAULT 1,
    "AccountType"         integer       NOT NULL,  -- enum, HasConversion<int>
    "NormalBalance"       integer       NOT NULL,  -- enum, HasConversion<int>
    "IsPostable"          boolean       NOT NULL DEFAULT false,
    "IsActive"            boolean       NOT NULL DEFAULT true,
    "EffectiveStartDate"  date,
    "Description"         varchar(500),

    CONSTRAINT "PK_AccChartOfAccount" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccChartOfAccount_MstLegalEntity_LegalEntityId"
        FOREIGN KEY ("LegalEntityId") REFERENCES public."MstLegalEntity" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_AccChartOfAccount_AccChartOfAccount_ParentAccountId"
        FOREIGN KEY ("ParentAccountId") REFERENCES public."AccChartOfAccount" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_AccChartOfAccount_LegalEntityId_AccountCode"
    ON public."AccChartOfAccount" ("LegalEntityId", "AccountCode");
CREATE INDEX "IX_AccChartOfAccount_ParentAccountId"
    ON public."AccChartOfAccount" ("ParentAccountId");


CREATE TABLE public."AccJournalType" (
    "Id"                uuid          NOT NULL,
    "JournalTypeCode"   varchar(10)   NOT NULL,
    "JournalTypeName"   varchar(100)  NOT NULL,
    "NumberPrefix"      varchar(10)   NOT NULL,
    "RequiresApproval"  boolean       NOT NULL DEFAULT true,
    "IsSystemType"      boolean       NOT NULL DEFAULT false,
    "IsActive"          boolean       NOT NULL DEFAULT true,

    CONSTRAINT "PK_AccJournalType" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_AccJournalType_JournalTypeCode"
    ON public."AccJournalType" ("JournalTypeCode");


CREATE TABLE public."AccAccountingPeriod" (
    "Id"              uuid         NOT NULL,
    "LegalEntityId"   uuid         NOT NULL,
    "PeriodCode"      varchar(7)   NOT NULL,
    "FiscalYear"      integer      NOT NULL,
    "PeriodMonth"     integer      NOT NULL,
    "StartDate"       date         NOT NULL,
    "EndDate"         date         NOT NULL,
    "PeriodStatus"    integer      NOT NULL DEFAULT 1,  -- enum, HasConversion<int>
    "ClosedBy"        uuid,
    "ClosedAt"        timestamptz,
    "ReopenedBy"      uuid,
    "ReopenedAt"      timestamptz,
    "LastReasonNote"  varchar(500),

    CONSTRAINT "PK_AccAccountingPeriod" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccAccountingPeriod_MstLegalEntity_LegalEntityId"
        FOREIGN KEY ("LegalEntityId") REFERENCES public."MstLegalEntity" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_AccAccountingPeriod_LegalEntityId_PeriodCode"
    ON public."AccAccountingPeriod" ("LegalEntityId", "PeriodCode");


CREATE TABLE public."AccJournal" (
    "Id"                    uuid            NOT NULL,
    "LegalEntityId"         uuid            NOT NULL,
    "JournalNumber"         varchar(30)     NOT NULL,
    "JournalTypeId"         uuid            NOT NULL,
    "AccountingPeriodId"    uuid            NOT NULL,
    "DocumentNumber"        varchar(50),
    "DocumentDate"          date,
    "AccountingDate"        date            NOT NULL,
    "Description"           varchar(500)    NOT NULL,  -- SENSITIF
    "JournalStatus"         integer         NOT NULL DEFAULT 1,  -- enum, HasConversion<int>
    "TotalDebit"            numeric(18,2)   NOT NULL DEFAULT 0,  -- SENSITIF
    "TotalCredit"           numeric(18,2)   NOT NULL DEFAULT 0,  -- SENSITIF
    "SubmittedBy"           uuid,
    "SubmittedAt"           timestamptz,
    "ApprovedBy"            uuid,
    "ApprovedAt"            timestamptz,
    "PostedBy"              uuid,
    "PostedAt"              timestamptz,
    "RejectionReason"       varchar(500),
    "ReversalOfJournalId"   uuid,
    "CorrectionType"        integer,  -- enum, HasConversion<int>

    CONSTRAINT "PK_AccJournal" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccJournal_MstLegalEntity_LegalEntityId"
        FOREIGN KEY ("LegalEntityId") REFERENCES public."MstLegalEntity" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_AccJournal_AccJournalType_JournalTypeId"
        FOREIGN KEY ("JournalTypeId") REFERENCES public."AccJournalType" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_AccJournal_AccAccountingPeriod_AccountingPeriodId"
        FOREIGN KEY ("AccountingPeriodId") REFERENCES public."AccAccountingPeriod" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_AccJournal_AccJournal_ReversalOfJournalId"
        FOREIGN KEY ("ReversalOfJournalId") REFERENCES public."AccJournal" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_AccJournal_LegalEntityId_JournalNumber"
    ON public."AccJournal" ("LegalEntityId", "JournalNumber");
CREATE INDEX "IX_AccJournal_AccountingPeriodId"      ON public."AccJournal" ("AccountingPeriodId");
CREATE INDEX "IX_AccJournal_AccountingDate"          ON public."AccJournal" ("AccountingDate");
CREATE INDEX "IX_AccJournal_JournalStatus"           ON public."AccJournal" ("JournalStatus");


CREATE TABLE public."AccJournalLine" (
    "Id"            uuid            NOT NULL,
    "JournalId"     uuid            NOT NULL,
    "LineNumber"    integer         NOT NULL,
    "AccountId"     uuid            NOT NULL,
    "CostCenterId"  uuid,
    "Description"   varchar(500),                        -- SENSITIF
    "DebitAmount"   numeric(18,2)   NOT NULL DEFAULT 0,  -- SENSITIF
    "CreditAmount"  numeric(18,2)   NOT NULL DEFAULT 0,  -- SENSITIF

    CONSTRAINT "PK_AccJournalLine" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccJournalLine_AccJournal_JournalId"
        FOREIGN KEY ("JournalId") REFERENCES public."AccJournal" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AccJournalLine_AccChartOfAccount_AccountId"
        FOREIGN KEY ("AccountId") REFERENCES public."AccChartOfAccount" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_AccJournalLine_MstCostCenter_CostCenterId"
        FOREIGN KEY ("CostCenterId") REFERENCES public."MstCostCenter" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX "IX_AccJournalLine_JournalId_LineNumber"
    ON public."AccJournalLine" ("JournalId", "LineNumber");
CREATE INDEX "IX_AccJournalLine_AccountId"     ON public."AccJournalLine" ("AccountId");
CREATE INDEX "IX_AccJournalLine_CostCenterId"  ON public."AccJournalLine" ("CostCenterId");


CREATE TABLE public."AccJournalApproval" (
    "Id"              uuid          NOT NULL,
    "JournalId"       uuid          NOT NULL,
    "ApprovalAction"  integer       NOT NULL,  -- enum, HasConversion<int>
    "ActionBy"        uuid          NOT NULL,
    "ActionAt"        timestamptz   NOT NULL,
    "Reason"          varchar(500),

    CONSTRAINT "PK_AccJournalApproval" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_AccJournalApproval_AccJournal_JournalId"
        FOREIGN KEY ("JournalId") REFERENCES public."AccJournal" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_AccJournalApproval_JournalId"  ON public."AccJournalApproval" ("JournalId");

CREATE TABLE public."AccNumberSeries" (
    "Id"               uuid          NOT NULL,
    "SequenceKey"      varchar(50)   NOT NULL,
    "ScopeKey"         varchar(50)   NOT NULL,
    "ResetPolicy"      varchar(20)   NOT NULL,
    "CurrentValue"     bigint        NOT NULL,
    "LastAllocatedAt"  timestamptz   NOT NULL,

    CONSTRAINT "PK_AccNumberSeries" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_AccNumberSeries_SequenceKey_ScopeKey"
    ON public."AccNumberSeries" ("SequenceKey", "ScopeKey");
```

## Aturan yang tidak dapat dijaga database

Tiga invariant berikut **tidak** dapat ditegakkan lewat constraint tabel, sehingga wajib
ditegakkan di `AccJournalService`. Ini dicatat di sini agar implementer tidak menyangka database
sudah menjaganya.

| Invariant | Kenapa tidak bisa lewat constraint |
|---|---|
| Total debit sama dengan total kredit | Melibatkan seluruh baris satu jurnal, bukan satu baris |
| Seluruh baris menunjuk akun milik badan hukum yang sama dengan jurnalnya | Melibatkan tabel lain lewat dua tingkat relasi |
| Penyetuju tidak boleh sama dengan pembuat | Membandingkan dua kolom yang diisi pada waktu berbeda |

Satu invariant lagi, yaitu "tepat satu dari debit atau kredit lebih besar dari nol", **dapat**
ditegakkan lewat check constraint dan sebaiknya memang dipasang sebagai lapis kedua di samping
pemeriksaan service.


---

# PHASE 2 (`ACC-PH-006`) — Tabel Baru dan Diperbarui

| Field | Nilai |
|---|---|
| Cakupan | `ACC-P2-S1` sampai `ACC-P2-S4` |
| Status | `draft` — 8 September 2026 |
| Backend SHA | `02c3219` |
| Traceability | `ACC-DEC-044` sampai `ACC-DEC-057` |

Sepuluh kolom warisan `IdentityModel` tetap tidak diulang, sama seperti bagian MVP di atas.

## Catatan sensitif Phase 2 — bertambah satu hal penting

MVP tidak menyimpan data pribadi sama sekali. Phase 2 adalah fase pertama yang menerima data
**berasal** dari tagihan pasien, sehingga satu batas baru berlaku:

> `ACC-DEC-056` melarang seluruh tabel Accounting menyimpan nama pasien, nomor rekam medis, dan
> nomor kunjungan. Yang boleh disimpan hanya **modul asal** dan **nomor transaksi asal**.

Karena itu kolom `SourceTransactionId` ditandai **Sensitif = Ya**: ia bukan data pribadi, tetapi
ia adalah **penunjuk** ke kunjungan pasien. Ia tidak boleh masuk custom logger dan tidak boleh
dipakai sebagai contoh berisi nomor asli.

---

## 9. `AccAccountingEvent` — status `Baru`

Satu baris untuk setiap kejadian keuangan yang pernah diterima, berhasil maupun tidak.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Index bersama `EventStatus` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Badan hukum yang bukunya disentuh |
| `EventNumber` | `string(50)` | Ya | — | **Unique** | — | — | Tidak | Nomor kejadian dari penerbit, contoh `EVT-100`. Kunci anti-ganda **pertama** (`ACC-DEC-035`) |
| `EventTypeId` | `Guid?` | **Tidak** | — | Index | FK ke `AccEventType` | `Restrict` | Tidak | Jenis kejadian yang dikenal. **Kosong** bila kode jenis pada pesan belum terdaftar — kejadian itu berstatus Tertahan (`ACC-DEC-075`) |
| `EventTypeCode` | `string(50)` | Ya | — | Unique bersama tiga kolom sumber | — | — | Tidak | Kode jenis **asli dari pesan**, disimpan apa adanya walaupun belum terdaftar. Inilah yang menjadi bagian kunci anti-ganda kedua, bukan `EventTypeId` (`ACC-DEC-075`) |
| `SourceModule` | `string(50)` | Ya | — | Unique bersama tiga kolom lain | — | — | Tidak | Modul penerbit, contoh `Finance` |
| `SourceTransactionId` | `string(100)` | Ya | — | Unique bersama tiga kolom lain | — | — | **Ya** | Nomor dokumen di modul asal. **Penunjuk ke kunjungan pasien** — lihat catatan sensitif |
| `SourceVersion` | `string(20)` | Ya | `"1"` | Unique bersama tiga kolom lain | — | — | Tidak | Versi kejadian. Kunci anti-ganda **kedua** bersama tiga kolom di atas |
| `EventOccurredAt` | `timestamptz` | Ya | — | — | — | — | Tidak | Waktu kejadian di modul asal (`ACC-DEC-040`) |
| `AccountingDate` | `date` | Ya | — | Index | — | — | Tidak | Tanggal akuntansi yang menentukan periode |
| `DocumentDate` | `date` | Ya | — | — | — | — | Tidak | Tanggal dokumen asli. **Berbeda dari `AccountingDate` bila kejadian datang terlambat** (`ACC-DEC-047`) |
| `Amount` | `numeric(18,2)` | Ya | — | — | — | — | **Ya** | Nilai kejadian. Wajib lebih besar dari nol, **kecuali** pesan saldo subledger yang boleh nol atau negatif (`ACC-DEC-087`) |
| `CurrencyCode` | `string(3)` | Ya | `"IDR"` | — | — | — | Tidak | Hanya `IDR` diterima (`ACC-DEC-020`) |
| `EventStatus` | `int` | Ya | `1` | Index bersama `LegalEntityId` | — | — | Tidak | Enum `AccountingEventStatus`, `HasConversion<int>`. Bertambah `Tercatat = 6` untuk pesan saldo (`ACC-DEC-087`, approved 24 September 2026) |
| `HoldReasonCode` | `string(50)?` | Tidak | — | — | — | — | Tidak | **Baru, approved 24 September 2026** (`ACC-DEC-085`). Terisi hanya saat `Tertahan`: `EVENT_TYPE_NOT_REGISTERED`, `POSTING_RULE_MISSING`, `COMPONENT_UNMAPPED`, `COMPONENT_MISSING`. Disimpan supaya kiriman ulang menjawab alasan yang sama |
| `JournalId` | `Guid?` | Tidak | — | Index | FK ke `AccJournal` | `Restrict` | Tidak | Jurnal yang dihasilkan. **Kosong** untuk kejadian Tertahan, Gagal, dan Diabaikan |
| `RawPayload` | `text` | Ya | — | — | — | — | **Ya** | Isi pesan asli apa adanya. Disimpan untuk menyelesaikan selisih angka di kemudian hari |
| `AttemptCount` | `int` | Ya | `0` | — | — | — | Tidak | Jumlah percobaan otomatis. Berhenti di 3 (`ACC-DEC-049`) |
| `CorrelationId` | `Guid` | Ya | — | Index | — | — | Tidak | Penelusuran ke kejadian asal di Billing (`ACC-DEC-060`). Diteruskan ke jurnal |
| `CausationId` | `Guid` | Ya | — | — | — | — | Tidak | Penelusuran ke tindakan penyebabnya (`ACC-DEC-060`) |
| `IgnoreReason` | `string(500)?` | Tidak | — | — | — | — | Tidak | Alasan diabaikan. **Wajib** bila status `Diabaikan` |

**Dua unique index, bukan satu.** `EventNumber` sendirian tidak cukup: bila penerbit keliru
membuat nomor baru untuk kejadian yang sama, index pertama tidak menangkapnya. Gabungan
`SourceModule` + `SourceTransactionId` + `EventTypeCode` + `SourceVersion` adalah jaring keduanya.

**Kenapa kunci kedua memakai `EventTypeCode`, bukan `EventTypeId`** (`ACC-DEC-075`, 14 September
2026). Kejadian berjenis belum terdaftar disimpan dengan `EventTypeId` kosong. PostgreSQL
menganggap dua nilai kosong **tidak sama**, sehingga unique index yang memuat `EventTypeId` tidak
akan pernah menangkap kiriman ulang kejadian semacam itu. **Contoh:** Finance mengirim kejadian
`AR-2026-09-00871` berkode `PENGHAPUSAN-PIUTANG` dua kali sebelum kode itu didaftarkan. Dengan
`EventTypeId` di dalam kunci, keduanya tersimpan sebagai dua kejadian; dengan `EventTypeCode`,
kiriman kedua dikenali sebagai kiriman ulang.

## 10. `AccAccountingEventAttempt` — status `Baru`

Riwayat setiap percobaan pemrosesan sebuah kejadian.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `AccountingEventId` | `Guid` | Ya | — | Unique bersama `AttemptNumber` | FK ke `AccAccountingEvent` | `Cascade` | Tidak | Kejadian induknya |
| `AttemptNumber` | `int` | Ya | — | Unique bersama `AccountingEventId` | — | — | Tidak | Nomor urut percobaan, 1 sampai 3 untuk otomatis; lebih dari 3 untuk coba ulang manual |
| `AttemptedAt` | `timestamptz` | Ya | — | — | — | — | Tidak | Waktu percobaan |
| `IsSuccess` | `bool` | Ya | `false` | — | — | — | Tidak | Berhasil atau tidak |
| `FailureMessage` | `string(1000)?` | Tidak | — | — | — | — | Tidak | Pesan kegagalan teknis. **Bukan** pesan bagi pengguna |

`Cascade` dipakai di sini — satu-satunya di Phase 2 — karena percobaan tidak punya arti tanpa
kejadian induknya, persis seperti baris jurnal terhadap jurnalnya.

## 11. `AccEventType` — status `Baru`

Daftar jenis kejadian keuangan yang dikenal Accounting.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `EventTypeCode` | `string(50)` | Ya | — | **Unique** | — | — | Tidak | Kode jenis, contoh `PENGAKUAN-PIUTANG` |
| `EventTypeName` | `string(200)` | Ya | — | Index | — | — | Tidak | Nama yang dibaca petugas |
| `SourceModule` | `string(50)` | Ya | — | — | — | — | Tidak | Modul yang diharapkan menerbitkannya |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | Tidak boleh dimatikan bila masih ada aturan posting aktif |
| `EventKind` | `int` | Ya | `1` | — | — | — | Tidak | **Diperbarui, approved 24 September 2026** (`ACC-DEC-087`). Enum `EventTypeKind`: `Transaksi = 1`, `SaldoSubledger = 2`, `HasConversion<int>`. Menentukan apakah kejadian dijurnal atau dicatat sebagai saldo. **Tidak boleh diubah** setelah jenis itu punya kejadian (`409`). Tabel sudah berdiri (`BE-ACC-P2-017`), sehingga kolom ini butuh migration tersendiri `AddEventKindToAccEventType` |

~~Isinya belum dapat ditetapkan — `DEC-ACC-P2-002` masih `OPEN`.~~ **Isinya ditetapkan
24 September 2026** (`ACC-DEC-083`): 17 kode Finance berjenis `Transaksi`, ditambah kode saldo
(usulan `SALDO-SUBLEDGER`) berjenis `SaldoSubledger` begitu Finance menyetujuinya. Diisi lewat
layar master jenis kejadian, bukan skrip. Daftar lengkapnya di `cross-module-contract.md`
bagian 3a.

## 12. `AccPostingRule` — status `Baru`

Kepala aturan posting: jenis kejadian, badan hukum, dan perlakuannya. Akunnya ada di `AccPostingRuleLine` (`ACC-DEC-058`).

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `EventTypeId`, **berfilter `IsActive = true`** | FK ke `MstLegalEntity` | `Restrict` | Tidak | Aturan berbeda per badan hukum (`ACC-DEC-037`) |
| `EventTypeId` | `Guid` | Ya | — | Unique bersama `LegalEntityId` | FK ke `AccEventType` | `Restrict` | Tidak | Jenis kejadian yang dipetakan |
| `JournalTypeId` | `Guid` | Ya | — | Index | FK ke `AccJournalType` | `Restrict` | Tidak | **Jenis jurnal yang dihasilkan aturan ini** (`ACC-DEC-074`). Menentukan awalan nomor jurnal otomatisnya, sama seperti `AccRecurringJournalTemplate.JournalTypeId` |
| `Treatment` | `int` | Ya | `2` | — | — | — | Tidak | Enum `AccountingEventTreatment`. Bawaan `BuatDraft` — **sengaja yang lebih aman** |
| `IsActive` | `bool` | Ya | `true` | Bagian dari unique berfilter | — | — | Tidak | Aturan lama disimpan nonaktif, tidak dihapus |

**Kenapa unique index-nya berfilter.** Satu jenis kejadian hanya boleh punya **satu aturan aktif**
per badan hukum, tetapi aturan lama tetap disimpan sebagai riwayat. Tanpa filter `IsActive = true`,
menyimpan riwayat menjadi mustahil.

**Kenapa `Treatment` berbawaan `BuatDraft`.** Bila petugas lupa menetapkannya, akibat terburuknya
adalah jurnal menumpuk menunggu pemeriksaan — bukan angka salah yang langsung masuk buku besar.

**Kenapa jenis jurnal ditaruh di aturan, bukan di jenis kejadian** (`ACC-DEC-074`, 14 September
2026). `AccJournal.JournalTypeId` wajib diisi, dan tanpa kolom ini mesin posting tidak tahu jenis
jurnal apa yang harus dibuat. Ditaruh per aturan — bukan per jenis kejadian — karena aturan sudah
berbeda per badan hukum, sama seperti template jurnal berulang yang juga menyebut jenis jurnalnya
sendiri. **Pelaku** jurnal otomatis tidak disimpan di tabel ini; ia diambil dari konfigurasi
`SystemActorUserId`, mengikuti penjadwal jurnal berulang.

**Kenapa akun debit dan kredit TIDAK ada di tabel ini** (`ACC-DEC-058`). Akun berpindah ke
`AccPostingRuleLine`, karena satu aturan dapat menghasilkan lebih dari dua baris. Bentuk lama
— sepasang `DebitAccountId` dan `CreditAccountId` — tidak dapat mengungkapkan pendapatan yang
disertai jasa medis dokter maupun potongan penjualan.

## 12b. `AccPostingRuleLine` — status `Baru`

Satu baris aturan posting. Meniru bentuk `AccJournalLine` yang sudah terbukti.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `PostingRuleId` | `Guid` | Ya | — | Unique bersama `LineNumber` | FK ke `AccPostingRule` | `Cascade` | Tidak | Aturan induknya |
| `LineNumber` | `int` | Ya | — | Unique bersama `PostingRuleId` | — | — | Tidak | Nomor urut baris |
| `ComponentCode` | `string(50)` | Ya | `"TOTAL"` | Index | — | — | Tidak | Komponen nilai yang dipakai baris ini. `TOTAL` berarti memakai nilai total kejadian |
| `AccountId` | `Guid` | Ya | — | Index | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Akun yang dicatat. Wajib menerima transaksi dan sebadan hukum |
| `CostCenterId` | `Guid?` | Tidak | — | Index | FK ke `MstCostCenter` | `Restrict` | Tidak | **Wajib** bila akunnya berjenis `Expense` (`ACC-DEC-019`) |
| `Side` | `int` | Ya | — | — | — | — | Tidak | Enum `PostingSide`: `Debit = 1`, `Kredit = 2` |
| `Description` | `string(500)?` | Tidak | — | — | — | — | Tidak | Keterangan yang disalin ke baris jurnal |

### Contoh isi — pengakuan piutang rawat jalan, lalu jasa medis dokter

Diganti 24 September 2026 (`ACC-DEC-086`). Sampai tanggal itu contoh ini menaruh `JASA_MEDIS` di
dalam aturan `PENGAKUAN-PIUTANG`, padahal Finance memisahkan jasa medis ke kejadian tersendiri
(`FIN-DEC-003`). Aturan piutang yang memuat baris `JASA_MEDIS` akan menahan **setiap** kejadian
piutang, karena komponen itu tidak pernah dikirim.

Aturan untuk jenis kejadian `PENGAKUAN-PIUTANG`, badan hukum `LE-MMC-001`:

| Baris | Komponen | Akun | Sisi |
|---:|---|---|---|
| 1 | `TOTAL` | `1-1201 Piutang Penjamin` | Debit |
| 2 | `TOTAL` | `4-1001 Pendapatan Rawat Jalan` | Kredit |

Aturan untuk jenis kejadian `PENGAKUAN-HUTANG-DOKTER`, badan hukum yang sama:

| Baris | Komponen | Akun | Sisi |
|---:|---|---|---|
| 1 | `TOTAL` | `5-3001 Beban Jasa Medis` | Debit |
| 2 | `TOTAL` | `2-1301 Utang Jasa Medis Dokter` | Kredit |

Tagihan rawat jalan Rp 10.000.000 menghasilkan jurnal dua baris Rp 10.000.000. Ketika fee dokter
Rp 3.000.000 disetujui di Finance, kejadian kedua menghasilkan jurnal dua baris Rp 3.000.000.
Akun di atas adalah **data pengembangan** (`ACC-TD-022`), bukan bagan akun rumah sakit yang sah.

### Contoh isi — pendapatan dengan potongan

| Baris | Komponen | Akun | Sisi |
|---:|---|---|---|
| 1 | `NETTO` | `1-1201 Piutang Penjamin` | Debit |
| 2 | `POTONGAN` | `4-9001 Potongan Penjualan` | Debit |
| 3 | `TOTAL` | `4-1001 Pendapatan Rawat Jalan` | Kredit |

Kejadian bernilai total Rp 10.000.000 dengan komponen `NETTO` Rp 9.000.000 dan `POTONGAN`
Rp 1.000.000 menghasilkan debit Rp 10.000.000 lawan kredit Rp 10.000.000. **Inilah bentuk yang
tidak dapat diungkapkan rancangan lama sama sekali**, karena memecahnya menjadi dua kejadian
seimbang menuntut akun perantara yang dilarang `ACC-DEC-046`.

### Aturan yang mengikat bentuk ini

1. Minimal **dua** baris per aturan.
2. Setelah nilai komponen dimasukkan, **total debit wajib sama dengan total kredit**. Aturan yang
   tidak dapat seimbang untuk komponen mana pun ditolak saat disimpan.
3. Setiap `ComponentCode` yang dipakai baris aturan wajib ada pada kejadian, kecuali `TOTAL` yang
   selalu tersedia.
4. Kejadian yang membawa komponen **tanpa** baris aturan yang memakainya diperlakukan
   **Tertahan**, sama seperti kejadian tanpa pemetaan (`ACC-DEC-046`). Mengabaikan komponen yang
   tidak dikenal berarti membuang angka diam-diam.

## 12c. `AccAccountingEventComponent` — status `Baru`

Rincian nilai yang dibawa sebuah kejadian, di samping nilai totalnya.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `AccountingEventId` | `Guid` | Ya | — | Unique bersama `ComponentCode` | FK ke `AccAccountingEvent` | `Cascade` | Tidak | Kejadian induknya |
| `ComponentCode` | `string(50)` | Ya | — | Unique bersama `AccountingEventId` | — | — | Tidak | Kode komponen, contoh `JASA_MEDIS`, `POTONGAN`, `NETTO` |
| `Amount` | `numeric(18,2)` | Ya | — | — | — | — | **Ya** | Nilai komponen |

**Kenapa disimpan sebagai tabel, padahal `RawPayload` sudah memuat pesan aslinya.** `RawPayload`
berbentuk teks dan tidak dapat ditanya. Ketika enam bulan kemudian muncul pertanyaan "berapa total
jasa medis yang dibukukan September lalu", pertanyaan itu hanya terjawab bila komponennya berupa
kolom, bukan teks. Ini juga bahan bagi `DEC-ACC-P2-008`, deteksi aturan posting yang salah.

## 12d. `AccSubledgerBalance` — status `Baru`, approved 24 September 2026

Saldo subledger terakhir yang **dinyatakan Finance** untuk satu akun kontrol pada satu periode.
Diisi hanya oleh pesan saldo (`ACC-DEC-087`); dibaca penghalang rekonsiliasi `ACC-DEC-076`
(Wave D, `BE-ACC-P2-014`). Pemilik angkanya Finance; tabel ini salinan pesan, bukan hasil
perhitungan Accounting. Model: `Areas/Corporate/AccountingManagement/Reconciliation/Models/AccSubledgerBalance.cs`.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `AccountingPeriodId`, `ChartOfAccountId` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Badan hukum |
| `AccountingPeriodId` | `Guid` | Ya | — | Unique bersama dua kolom lain | FK ke `AccAccountingPeriod` | `Restrict` | Tidak | Dari `SubledgerBalance.AccountingPeriodCode` pesan |
| `ChartOfAccountId` | `Guid` | Ya | — | Unique bersama dua kolom lain | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Dari `SubledgerBalance.ControlAccountCode`; wajib akun ber-`IsControlAccount = true` |
| `Balance` | `numeric(18,2)` | Ya | — | — | — | — | **Ya** | Dari `Amount` pesan. **Boleh nol atau negatif** |
| `AsOfDate` | `date` | Ya | — | — | — | — | Tidak | Dari `AccountingDate` pesan — tanggal cut-off |
| `SourceVersionNumber` | `int` | Ya | — | — | — | — | Tidak | `SourceVersion` pesan sebagai bilangan bulat. Pesan berversi lebih rendah atau sama **tidak** mengganti baris |
| `AccountingEventId` | `Guid` | Ya | — | Index | FK ke `AccAccountingEvent` | `Restrict` | Tidak | Kejadian yang terakhir mengisi baris ini. Kejadian lama tetap tersimpan sebagai jejak |

**Satu baris per (badan hukum, periode, akun kontrol).** Koreksi dari Finance **mengganti** baris
yang sama, bukan menambah baris, supaya rekonsiliasi selalu membaca satu angka yang berlaku.
Riwayatnya tidak hilang: setiap pesan tetap tersimpan di `AccAccountingEvent`.

**Contoh.** Finance menyatakan saldo piutang penjamin November Rp 425.000.000 (`SourceVersion`
`1`), lalu mengoreksinya menjadi Rp 424.500.000 (`SourceVersion` `2`). Baris ini berisi
Rp 424.500.000 dan menunjuk kejadian versi 2. Bila pesan versi 1 terkirim ulang sesudahnya, baris
tidak berubah.

**Periode `Closed`.** Pesan saldo untuk periode yang sudah ditutup disimpan sebagai kejadian
`Tercatat`, tetapi baris ini **tidak** diubah.

## 13. `AccRecurringJournalTemplate` — status `Baru`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | Unique bersama `TemplateCode` | FK ke `MstLegalEntity` | `Restrict` | Tidak | Badan hukum pemilik |
| `TemplateCode` | `string(50)` | Ya | — | Unique bersama `LegalEntityId` | — | — | Tidak | Kode template, contoh `SUSUT-ALKES` |
| `TemplateName` | `string(200)` | Ya | — | Index | — | — | Tidak | Nama yang dibaca petugas |
| `JournalTypeId` | `Guid` | Ya | — | — | FK ke `AccJournalType` | `Restrict` | Tidak | Jenis jurnal yang dihasilkan |
| `Frequency` | `int` | Ya | `1` | — | — | — | Tidak | Enum `RecurringFrequency`. Rilis pertama hanya `Bulanan` |
| `DayOfMonth` | `int` | Ya | `1` | — | — | — | Tidak | Tanggal terbit tiap bulan, 1 sampai 28. **Dibatasi 28** supaya Februari tidak pernah terlewat |
| `StartDate` | `date` | Ya | — | — | — | — | Tidak | Mulai berlaku |
| `EndDate` | `date?` | Tidak | — | — | — | — | Tidak | Berhenti berlaku. Kosong berarti tanpa batas |
| `IsActive` | `bool` | Ya | `false` | Index | — | — | Tidak | **Bawaan tidak aktif** — template baru wajib diperiksa dulu sebelum diaktifkan |

## 14. `AccRecurringJournalTemplateLine` — status `Baru`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `TemplateId` | `Guid` | Ya | — | Unique bersama `LineNumber` | FK ke `AccRecurringJournalTemplate` | `Cascade` | Tidak | Template induknya |
| `LineNumber` | `int` | Ya | — | Unique bersama `TemplateId` | — | — | Tidak | Nomor urut baris |
| `AccountId` | `Guid` | Ya | — | Index | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Akun yang dicatat |
| `CostCenterId` | `Guid?` | Tidak | — | Index | FK ke `MstCostCenter` | `Restrict` | Tidak | **Wajib** bila akunnya berjenis `Expense` (`ACC-DEC-019`) |
| `DebitAmount` | `numeric(18,2)` | Ya | `0` | — | — | — | **Ya** | Nilai debit |
| `CreditAmount` | `numeric(18,2)` | Ya | `0` | — | — | — | **Ya** | Nilai kredit. **Tepat satu sisi terisi**, sama seperti `AccJournalLine` |
| `Description` | `string(500)?` | Tidak | — | — | — | — | **Ya** | Keterangan baris |

## 15. `AccRecurringJournalRun` — status `Baru`

Bukti bahwa satu template sudah terbit untuk satu periode. **Tabel terpenting bagi jurnal berulang.**

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `TemplateId` | `Guid` | Ya | — | **Unique bersama `AccountingPeriodId`** | FK ke `AccRecurringJournalTemplate` | `Restrict` | Tidak | Template yang terbit |
| `AccountingPeriodId` | `Guid` | Ya | — | **Unique bersama `TemplateId`** | FK ke `AccAccountingPeriod` | `Restrict` | Tidak | Periode tujuan |
| `JournalId` | `Guid` | Ya | — | Index | FK ke `AccJournal` | `Restrict` | Tidak | Jurnal draft yang dihasilkan |
| `GeneratedAt` | `timestamptz` | Ya | — | — | — | — | Tidak | Waktu penerbitan |

Unique `(TemplateId, AccountingPeriodId)` adalah **satu-satunya** hal yang mencegah penyusutan
September tercatat dua kali ketika penjadwal berjalan dua kali. Pemeriksaan di kode C# tidak
cukup: dua proses bersamaan dapat sama-sama lolos di kode, tetapi tidak dapat sama-sama lolos
dari database.

## 16. `AccPeriodClosingApproval` — status `Baru`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `AccountingPeriodId` | `Guid` | Ya | — | Unique bersama `ActionSequence` | FK ke `AccAccountingPeriod` | `Restrict` | Tidak | Periode yang ditutup |
| `ActionSequence` | `int` | Ya | — | Unique bersama `AccountingPeriodId` | — | — | Tidak | Nomor urut tindakan |
| `Action` | `int` | Ya | — | — | — | — | Tidak | Enum `PeriodClosingAction`: Diajukan, Disetujui, Ditolak |
| `ActionBy` | `Guid` | Ya | — | Index | FK ke pengguna | `Restrict` | Tidak | Pelaku tindakan |
| `ActionAt` | `timestamptz` | Ya | — | — | — | — | Tidak | Waktu tindakan |
| `ActionNote` | `string(500)?` | Tidak | — | — | — | — | Tidak | **Wajib** bila tindakannya Ditolak |

Meniru bentuk `AccJournalApproval` yang sudah ada, dan alasannya sama: ini **data bisnis** yang
ditampilkan ke pengguna, bukan log teknis.

**Koreksi 10 September 2026 — `Cascade` menjadi `Restrict` (`ACC-DEC-069`).** Sampai revisi ini
tabel di atas menulis `Cascade`, sementara `BE-ACC-P2-001` sudah mengimplementasikan `Restrict`
mengikuti `AccJournalApproval`. Yang disesuaikan adalah **kamus datanya**, bukan kodenya. Alasannya
sama dengan bagian 5: riwayat persetujuan adalah **bukti audit**. `Cascade` akan menghapus jejak
siapa mengajukan dan siapa menyetujui penutupan sebuah periode begitu periodenya terhapus — tanpa
satu pun peringatan, dan justru pada data yang paling dibutuhkan saat ada yang mempertanyakan
penutupan itu.

## 17. `AccAccountingConfiguration` — status `Baru`

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `Guid` | Ya | `Guid.NewGuid()` | PK | — | — | Tidak | Kunci utama |
| `LegalEntityId` | `Guid` | Ya | — | **Unique** | FK ke `MstLegalEntity` | `Restrict` | Tidak | Satu pengaturan per badan hukum |
| `RetainedEarningsAccountId` | `Guid` | Ya | — | Index | FK ke `AccChartOfAccount` | `Restrict` | Tidak | Akun laba ditahan (`ACC-DEC-054`). Wajib berjenis `Equity` dan menerima transaksi |
| `IsActive` | `bool` | Ya | `true` | — | — | — | Tidak | — |

**Kenapa tabel tersendiri, bukan kolom penanda pada `AccChartOfAccount`.** Akun laba ditahan tidak
dapat diturunkan dari data lain — `AccountType == Equity` saja tidak cukup karena akun ekuitas bisa
lebih dari satu. Menaruhnya sebagai penanda pada daftar akun akan menuntut penjagaan "hanya boleh
satu yang bertanda per badan hukum", yang justru lebih rumit daripada satu baris pengaturan.

## 18. `AccAccountingPeriod` — status `Diperbarui`

Hanya kolom yang **berubah** yang ditulis. Kolom lainnya tetap seperti bagian MVP di atas.

| Kolom | Tipe | Wajib | Bawaan | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `PeriodStatus` | `int` | Ya | `1` | Index | — | — | Tidak | **Diperbarui.** Enum bertambah `PendingClosingApproval = 4`, ditambahkan **di belakang**. Kolomnya tidak berubah tipe |
| `ClosingSubmittedBy` | `Guid?` | Tidak | — | — | FK ke pengguna | `Restrict` | Tidak | **Baru.** Pengaju penutupan. Dipakai menegakkan "penyetuju bukan pengaju" |
| `ClosingSubmittedAt` | `timestamptz?` | Tidak | — | — | — | — | Tidak | **Baru.** Waktu pengajuan |

Kedua kolom baru **boleh kosong**, sehingga migration-nya dapat dijalankan tanpa mematikan
layanan dan tanpa mengisi data lama.

## 19. `AccJournalType` — status `Sudah ada`, hanya bertambah data

**Nol kolom berubah.** Yang bertambah adalah **satu baris data**:

| `JournalTypeCode` | `JournalTypeName` | `NumberPrefix` | `RequiresApproval` | `IsSystemType` |
|---|---|---|:---:|:---:|
| `JT` | Jurnal Tutup Tahun | `JT` | `true` | `true` |

Ditambahkan lewat seeder yang sudah ada, bukan lewat migration data.


## 20. Finishing ACC-FIN-005 + 008 — nol tabel dan kolom berubah *(24 November 2026, **`approved`**, `GATE-DESAIN-1124`)*

Slice buku besar, laba rugi, dan neraca **hanya membaca**. Tidak ada tabel `Baru` maupun
`Diperbarui`. Kolom `Sudah ada` di bawah ini menjadi tumpuan aturan laporan, sehingga mengubah arti
atau nilainya kelak wajib memeriksa ulang laporan (`02-backend-architecture.md` bagian 25).

| Tabel | Kolom yang dipakai | Dipakai untuk |
|---|---|---|
| `AccJournalLine` | `JournalId`, `AccountId`, `CostCenterId`, `DebitAmount`, `CreditAmount`, `LineNumber`, `Description` (sensitif) | Seluruh angka; saringan unit biaya |
| `AccJournal` | `LegalEntityId`, `JournalStatus`, `AccountingDate`, `AccountingPeriodId`, `JournalTypeId`, `JournalNumber`, `DocumentNumber`, `ReversalOfJournalId` | Hanya `Posted`; rentang tanggal; tahun buku belum ditutup; pengecualian `JT`; asal Koreksi |
| `AccJournalType` | `JournalTypeCode` | Mengenali `JT` |
| `AccChartOfAccount` | `AccountType`, `ParentAccountId`, `AccountCode`, `AccountName`, `IsActive` | Kelompok laporan, hierarki, urutan |
| `AccAccountingPeriod` | `FiscalYear`, `PeriodMonth`, `PeriodCode`, `StartDate`, `EndDate` | Kolom berjalan, YTD, pembanding |
| `AccAccountingEvent` | `JournalId`, `SourceModule`, `SourceTransactionId`, `IsDelete` | Asal Kejadian |
| `AccRecurringJournalRun` → `AccRecurringJournalTemplate` | `JournalId`, `TemplateId` → `TemplateName` | Asal Jurnal Berulang |
| `MstCostCenter` (HR) | `Id`, `LegalEntityId`, `CostCenterCode`, `CostCenterName`, `IsDelete` | Saringan dan label unit |

`NormalBalance` sengaja **tidak** dipakai (`ACC-DEC-145`).

## 21. Amendment ACC-FIN-001 Master COA — `AccChartOfAccount` status `Diperbarui` *(25 November 2026, **`approved`**, `GATE-DESAIN-1125`)*

Dasar: `ACC-DEC-163`..`170`, `172`, `173`; `02-backend-architecture.md` bagian 26. Pemilik: Accounting —
`MasterData/ChartOfAccount`. Model: `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Models/AccChartOfAccount.cs`.
Migration: `AddChartOfAccountReportClassification` (dibuat Rizki sendiri; izin `OQ-167-1` diberikan 25 November 2026).

### 21.1 Kolom baru

| Kolom | Tipe | Wajib | Bawaan | Batas | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|---|:---:|---|
| `ReportClassification` | `int?` (`integer NULL`) | Tidak | `NULL` — **tanpa** `HasDefaultValue` | Enum `AccountReportClassification`: `1` Lancar, `2` Tidak Lancar | Tidak | — | — | Tidak | Klasifikasi milik akun ini. `NULL` = ikut leluhur terdekat. Hanya boleh terisi pada akun Aset dan Liabilitas (`VAL-COA-08`). Tidak diisi otomatis saat migration maupun saat rilis (`ACC-DEC-168`) |
| `CurrentAssetCategory` | `int?` (`integer NULL`) | Tidak | `NULL` — tanpa `HasDefaultValue` | Enum `CurrentAssetCategory`: `1` Kas dan Setara Kas, `2` Investasi Jangka Pendek, `3` Piutang, `4` Persediaan, `5` Aset Lancar Lainnya | Tidak | — | — | Tidak | Sub-klasifikasi aset lancar milik akun ini. `NULL` = ikut leluhur. Hanya pada akun Aset yang klasifikasi efektifnya Lancar (`VAL-COA-09`, `10`) |

Tidak ada index baru: kedua kolom hanya dibaca bersama seluruh akun satu badan hukum, tidak pernah
dipakai sebagai saringan query database.

**Audit dan concurrency.** Perubahan memakai kolom warisan `UpdateBy`/`UpdateDateTime` dan log
`ChartOfAccount.Classification` (nilai lama → baru). Tidak ada kolom versi; perubahan bersamaan
dijaga kunci `ACC_COA_KLASIFIKASI_{LegalEntityId}` (bagian 26.8 arsitektur backend).

### 21.2 Kolom lama yang aturannya berubah

| Kolom | Aturan lama | Aturan baru |
|---|---|---|
| `AccountCode` | Wajib diisi petugas; unik per badan hukum; ≤ 20 | Pada tambah lewat layar **disusun backend** (`ACC-DEC-163`, `164`); jalur impor boleh mengisi sendiri (`ACC-DEC-170`). Unik per badan hukum dan ≤ 20 tetap. Bentuk dan tipe kolom tidak berubah |
| `AccountType` | Dipilih petugas, bebas terhadap induk | Akun berinduk **wajib** sama dengan induknya dan diwarisi (`ACC-DEC-166`). Bentuk kolom tidak berubah |
| `ParentAccountId` | FK ke akun sebadan hukum, tanpa lingkaran | + induk baru saat Ubah Akun harus berjenis sama (`VAL-COA-05`); + tidak boleh mematahkan sub-klasifikasi turunan (`VAL-COA-11`) |

### 21.3 Nilai yang dihitung, tidak disimpan

| Nilai | Dihitung oleh | Dipakai |
|---|---|---|
| Klasifikasi efektif, sub-klasifikasi efektif, akun sumbernya | `AccChartOfAccountClassification.Hitung` | Respons Bagan Akun, peringatan neraca, rasio 008-04 kelak |
| Jenis celah (`ClassificationGapKind`) | `AccChartOfAccountClassification.Celah` | Saringan `UnclassifiedOnly`, `BalanceSheetResponse.ClassificationGaps` |

Contoh isi baris sesudah klasifikasi DB dev diisi (data samaran untuk nama, struktur nyata):

| `AccountCode` | `AccountType` | `ReportClassification` | `CurrentAssetCategory` | Efektif |
|---|---:|---|---|---|
| 1-1000 | 1 | `1` | `1` | Lancar · Kas dan Setara Kas |
| 1-1004 | 1 | `NULL` | `NULL` | Lancar · Kas dan Setara Kas (dari 1-1000) |
| 1-4002 | 1 | `NULL` | `NULL` | Tidak Lancar (dari 1-4000) |
| 3-3001 | 3 | `NULL` | `NULL` | Tidak berlaku — Ekuitas |


---

## 22. Amendment ACC-FIN-008-04 Rasio keuangan — nol tabel dan kolom berubah *(26 November 2026, **`approved`**, `GATE-DESAIN-1126`)*

Dasar: `ACC-DEC-174`..`184`; `02-backend-architecture.md` bagian 27. **Tidak ada tabel atau kolom
yang ditambah maupun diubah, dan tidak ada migration.** Rasio dihitung setiap permintaan dan tidak
disimpan.

### 22.1 Kolom yang dibaca

| Tabel | Status | Kolom yang dipakai aturan rasio | Model |
|---|---|---|---|
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `ParentAccountId`, `AccountCode`, `AccountName`, `AccountType`, `IsPostable`, `ReportClassification`, `CurrentAssetCategory`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccJournal` | Sudah ada | `Id`, `LegalEntityId`, `Status` (`Posted`), `AccountingDate`, `AccountingPeriodId`, `JournalTypeId`, `ReversalOfJournalId` | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `AccountId`, `DebitAmount`, `CreditAmount` | `JournalManagement/Models/AccJournalLine.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `AccJournalType` | Sudah ada | `Id`, kode `JT` | `MasterData/JournalType/Models/AccJournalType.cs` |

### 22.2 Nilai yang dihitung, tidak disimpan

| Nilai | Sumber | Sensitif |
|---|---|:---:|
| Total Aset, Liabilitas, Ekuitas per tanggal | Baris jurnal `Posted` sampai tanggal itu + laba belum dipindah | Tidak — angka laporan keuangan, tetapi **tidak** masuk log |
| Aset Lancar, Kas dan Setara Kas, Investasi Jangka Pendek, Piutang, Liabilitas Lancar | Sama, disaring klasifikasi efektif (`AccChartOfAccountClassification`) | Tidak — tidak masuk log |
| Laba Bersih YTD, Total Pendapatan YTD | Baris jurnal `Posted` tanpa `JT` dan pembaliknya | Tidak — tidak masuk log |
| Hasil dan status delapan rasio | Rumus `02-backend-architecture.md` bagian 27.5 | Tidak — hanya jumlah status yang masuk log |


---

## 23. Amendment ACC-FIN-013 Anggaran — tiga tabel `Baru` *(26 November 2026, **`approved`**, `GATE-DESAIN-1201`)*

Dasar: `ACC-DEC-185`..`199`; `02-backend-architecture.md` bagian 28. Pemilik: Accounting — `Budget`.
Migration: `AddAccountingBudget` (dibuat Rizki sendiri; izin terpisah). Kolom warisan `IdentityModel`
(`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`, `CancelDateTime`,
`CancelBy`, `IsCancel`, `IsDelete`) berlaku pada ketiganya dan tidak diulang. Tidak ada kolom sensitif
(data pasien/pegawai); nominal tetap **tidak** masuk log (`ACC-DEC-155`).

### 23.1 `AccBudget` — satu versi anggaran

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Penjaga badan hukum | FK `MstLegalEntity` | `Restrict` | Tidak | — |
| `FiscalYear` | `integer` | Ya | — | Tahun buku dengan 12 periode | Bagian dari tiga unique | — | Tidak | Contoh `2027` |
| `VersionNo` | `integer` | Ya | — | ≥ 1; v1 dari Buat, N+1 dari Revisi | Unique `(LegalEntityId, FiscalYear, VersionNo)` bersaring `IsDelete = false` | — | Tidak | — |
| `BudgetStatus` | `integer` | Ya | `1` | Enum `BudgetStatus` | Index; unique `(LegalEntityId, FiscalYear)` bersaring status `3` (satu Disetujui) dan bersaring status `1,2,4` (satu dalam proses), keduanya `IsDelete = false` | — | Tidak | `HasConversion<int>()` |
| `Description` | `varchar(500)` | Tidak | `NULL` | ≤ 500 | — | — | Tidak | Keterangan bebas |
| `SourceBudgetId` | `uuid` | Tidak | `NULL` | Versi Disetujui asal revisi | FK `AccBudget` | `Restrict` | Tidak | Kosong pada v1 |
| `SubmittedBy`, `SubmittedAt` | `uuid`, `timestamp` | Tidak | `NULL` | — | — | — | Tidak | Pengajuan terakhir |
| `ApprovedBy`, `ApprovedAt` | `uuid`, `timestamp` | Tidak | `NULL` | ≠ `SubmittedBy` | — | — | Tidak | — |
| `RejectedBy`, `RejectedAt` | `uuid`, `timestamp` | Tidak | `NULL` | ≠ `SubmittedBy` | — | — | Tidak | Penolakan terakhir |
| `RejectionReason` | `varchar(500)` | Tidak | `NULL` | 1–500 saat Tolak | — | — | Tidak | — |
| `SupersededAt` | `timestamp` | Tidak | `NULL` | — | — | — | Tidak | Saat versi berikutnya disetujui |

### 23.2 `AccBudgetLine` — akun × unit biaya × dua belas bulan

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `BudgetId` | `uuid` | Ya | — | — | FK `AccBudget`; unique `(BudgetId, AccountId, CostCenterId)` bersaring `IsDelete = false` | `Cascade` | Tidak | Baris milik aggregate |
| `AccountId` | `uuid` | Ya | — | `VAL-BGT-05` | FK `AccChartOfAccount`; index | `Restrict` | Tidak | — |
| `CostCenterId` | `uuid` | Untuk Beban | `NULL` | `VAL-BGT-06` | FK `MstCostCenter`; index | `Restrict` | Tidak | Kosong hanya pada Pendapatan |
| `Amount01` .. `Amount12` | `numeric(18,2)` | Ya | `0` | ≥ 0, `VAL-BGT-07` | — | — | Tidak | Januari..Desember, arah saldo normal akun |

Tanpa kolom total: dihitung saat dibaca. Baris diganti utuh (hapus fisik + tulis ulang) selama versi
Draft/Ditolak (`ACC-DEC-199` butir 3).

### 23.3 `AccBudgetApproval` — riwayat aksi

| Kolom | Tipe | Wajib | Bawaan | Batas | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `BudgetId` | `uuid` | Ya | — | — | FK `AccBudget`; index | `Cascade` | Tidak | — |
| `ApprovalAction` | `integer` | Ya | — | Enum `BudgetApprovalAction` | — | — | Tidak | — |
| `ActionBy` | `uuid` | Ya | — | Pengguna login | — | — | Tidak | — |
| `ActionAt` | `timestamp` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | — |
| `Reason` | `varchar(500)` | Tidak | `NULL` | Wajib pada Tolak | — | — | Tidak | — |

### 23.4 Tabel yang dibaca

| Tabel | Status | Kolom yang dipakai | Model |
|---|---|---|---|
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `AccountCode`, `AccountName`, `AccountType`, `IsPostable`, `IsActive`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `FiscalYear`, `PeriodMonth`, `PeriodStatus`, `IsDelete` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `MstCostCenter` | Sudah ada (HR) | `Id`, `LegalEntityId`, `CostCenterCode`, `CostCenterName`, `IsActive`, `IsDelete` | `HumanResource/MasterData/Organization/Models/MstCostCenter.cs` |

---

## 24. Amendment ACC-FIN-008-05 Target pendapatan — nol tabel dan kolom berubah *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1202`)*

Dasar: `ACC-DEC-200`..`210`; `02-backend-architecture.md` bagian 29. **Tidak ada tabel atau kolom yang ditambah
maupun diubah, dan tidak ada migration.** Target lawan realisasi dihitung setiap permintaan dan tidak disimpan.

### 24.1 Kolom yang dibaca

| Tabel | Status | Kolom yang dipakai aturan target pendapatan | Model |
|---|---|---|---|
| `AccBudget` | Sudah ada | `Id`, `LegalEntityId`, `FiscalYear`, `VersionNo`, `BudgetStatus` (hanya `Approved`), `ApprovedAt`, `IsDelete` | `Budget/Models/AccBudget.cs` |
| `AccBudgetLine` | Sudah ada | `BudgetId`, `AccountId`, `Amount01`..`Amount12`, `IsDelete` (`CostCenterId` tidak dipakai — dijumlah per akun) | `Budget/Models/AccBudgetLine.cs` |
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `ParentAccountId`, `AccountCode`, `AccountName`, `AccountType` (hanya `Revenue`), `NormalBalance`, `IsActive`, `IsPostable`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccJournal` | Sudah ada | `Id`, `LegalEntityId`, `Status` (`Posted`), `AccountingDate`, `JournalTypeId`, `ReversalOfJournalId` | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `AccountId`, `DebitAmount`, `CreditAmount` | `JournalManagement/Models/AccJournalLine.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `AccJournalType` | Sudah ada | `Id`, kode `JT` | `MasterData/JournalType/Models/AccJournalType.cs` |
| `MstLegalEntity` | Sudah ada (HR) | `Id`, `LegalEntityName` (teks log) | `HumanResource/MasterData/Organization/Models/MstLegalEntity.cs` |

### 24.2 Nilai yang dihitung, tidak disimpan

| Nilai | Sumber | Sensitif |
|---|---|:---:|
| Target bulan, kumulatif, setahun per akun | Baris versi anggaran Disetujui, bertanda `NilaiBertanda` | Tidak — angka anggaran internal, tetapi **tidak** masuk log |
| Realisasi bulan dan kumulatif per akun | Baris jurnal `Posted` tanpa `JT` dan pembaliknya | Tidak — tidak masuk log |
| Selisih, capaian, sisa target | Rumus `02-backend-architecture.md` bagian 29.5 | Tidak — tidak masuk log |
| Versi target berlaku | `AccBudget` Disetujui | Tidak — masuk teks log (nomor versi saja) |


---

## 25. Amendment ACC-FIN-008-06 Cakupan A — `AccChartOfAccount` `Diperbarui` (satu kolom) *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1202B`)*

Dasar: `ACC-DEC-212`..`215`, `224`; `02-backend-architecture.md` bagian 30. Pemilik: Accounting —
`MasterData/ChartOfAccount`. Model: `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Models/AccChartOfAccount.cs`.
Migration: `AddChartOfAccountTaxType` (dibuat Rizki sendiri; izin diberikan 2 Desember 2026).
Rekap akun pajak tidak disimpan.

### 25.1 Kolom baru

| Kolom | Tipe | Wajib | Bawaan | Batas | Index | Relasi | Perilaku hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|---|:---:|---|
| `TaxType` | `int?` (`integer NULL`) | Tidak | `NULL` — **tanpa** `HasDefaultValue` | Enum `AccountTaxType`: `1` PPh 21, `2` PPh 22, `3` PPh 23, `4` PPh 4(2), `5` PPh 26, `6` PPh 25/29 (Badan), `7` PPN Masukan, `8` PPN Keluaran, `9` Pajak Lainnya | Tidak | — | — | Tidak | Jenis pajak milik akun ini. `NULL` = bukan akun pajak. Hanya pada akun Aset/Liabilitas yang menerima transaksi (`VAL-TAX-02`, `03`). Tidak diwariskan. Tidak diisi otomatis saat migration maupun rilis (`ACC-DEC-212`) |

Tidak ada index baru: kolom hanya dibaca bersama akun satu badan hukum (puluhan sampai ratusan baris), tidak
dipakai sebagai saringan berhalaman.

**Audit dan concurrency.** Perubahan memakai kolom warisan `UpdateBy`/`UpdateDateTime` dan log
`ChartOfAccount.TaxType` (nilai lama → baru). Tidak ada kolom versi dan tidak ada kunci baru (bagian 30.6 arsitektur
backend, "Balapan").

### 25.2 Kolom lama yang aturannya berubah

| Kolom | Aturan lama | Aturan baru |
|---|---|---|
| `ParentAccountId` | FK ke akun sebadan hukum, tanpa lingkaran, berjenis sama, tidak mematahkan sub-klasifikasi turunan | + induk tidak boleh bertanda Jenis Pajak (`VAL-TAX-04`) |
| `IsPostable` | Induk tidak boleh menerima transaksi | + tidak boleh dimatikan selama Jenis Pajak terisi (`VAL-TAX-03`) |

### 25.3 Kolom yang dibaca rekap

| Tabel | Status | Kolom yang dipakai | Model |
|---|---|---|---|
| `AccChartOfAccount` | Diperbarui | `Id`, `LegalEntityId`, `AccountCode`, `AccountName`, `AccountType`, `IsActive`, `TaxType`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccJournal` | Sudah ada | `Id`, `LegalEntityId`, `JournalStatus` (`Posted`), `AccountingDate`, `IsDelete` | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `AccountId`, `DebitAmount`, `CreditAmount`, `IsDelete` | `JournalManagement/Models/AccJournalLine.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `PeriodCode`, `StartDate`, `EndDate` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `MstLegalEntity` | Sudah ada (HR) | `Id`, `LegalEntityName` (teks log) | `HumanResource/MasterData/Organization/Models/MstLegalEntity.cs` |

### 25.4 Nilai yang dihitung, tidak disimpan

| Nilai | Sumber | Sensitif |
|---|---|:---:|
| Saldo awal, debit, kredit, saldo akhir per akun bertanda | Baris jurnal `Posted`; tanda menurut jenis akun (bagian 30.7) | Tidak — angka internal, tetapi **tidak** masuk log |
| Subtotal per Jenis Pajak × jenis akun | Jumlah baris kelompok | Tidak — tidak masuk log |
| Jumlah akun bertanda dan jumlah kelompok | `AccChartOfAccount.TaxType` | Tidak — masuk teks log |

Contoh isi baris sesudah PIC Pajak menandai (data samaran untuk nama, struktur nyata):

| `AccountCode` | `AccountType` | `IsPostable` | `TaxType` | Masuk rekap |
|---|---:|:---:|---|---|
| 2-2000 | 2 | Tidak | `NULL` | Tidak — grup |
| 2-2001 | 2 | Ya | `1` | Kelompok PPh 21 — Liabilitas |
| 1-1201 | 1 | Ya | `3` | Kelompok PPh 23 — Aset |
| 5-2004 | 5 | Ya | `NULL` | Tidak — Beban tidak boleh ditandai |


## 26. Amendment ACC-FIN-002 Kunci grup COA per periode — dua tabel `Baru` *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1203`)*

Dasar: `ACC-DEC-225`..`235`; `02-backend-architecture.md` bagian 31. Pemilik: Accounting — `AccountingPeriod`.
Migration: `AddAccountGroupLock` (dibuat Rizki sendiri; izin diberikan 3 Desember 2026). Kolom warisan
`IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`,
`CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`) berlaku pada keduanya dan tidak diulang. Tidak ada kolom
sensitif: tidak ada data pasien atau pegawai, tidak ada nominal.

### 26.1 `AccAccountGroupLock` — kunci yang sedang berlaku

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Sama dengan badan hukum periode dan akun (`VAL-LCK-04`) | FK `MstLegalEntity`; index | `Restrict` | Tidak | — |
| `AccountingPeriodId` | `uuid` | Ya | — | Periode bukan `Closed` saat dikunci (`VAL-LCK-06`) | FK `AccAccountingPeriod`; unique `(AccountingPeriodId, AccountId)` bersaring `"IsDelete" = false` | `Restrict` | Tidak | Kolom pertama unique dipakai penjaga jurnal |
| `AccountId` | `uuid` | Ya | — | Akun grup (`VAL-LCK-05`) | FK `AccChartOfAccount`; index `AccountId` | `Restrict` | Tidak | Index dipakai pemeriksaan pindah induk |
| `LockedBy` | `uuid` | Ya | — | Pengguna login | — | — | Tidak | — |
| `LockedAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | — |
| `Note` | `varchar(500)` | Tidak | `NULL` | ≤ 500, dipangkas | — | — | Tidak | Catatan saat mengunci |

**Membuka kunci** menandai baris `IsDelete = true` dengan `DeleteBy` = pembuka dan `DeleteDateTime` = waktu buka;
baris tidak dihapus. Mengunci lagi membuat baris baru. **Contoh:** 1-1000 November dikunci 11 Desember (baris A),
dibuka 12 Desember (A ditandai), dikunci lagi 12 Desember sore (baris B) → riwayat memuat tiga baris.

### 26.2 `AccAccountGroupLockHistory` — riwayat kunci dan buka

| Kolom | Tipe | Wajib | Bawaan | Batas | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `AccountGroupLockId` | `uuid` | Ya | — | Kunci yang dipasang atau dibuka | FK `AccAccountGroupLock`; index | `Restrict` | Tidak | Satu kunci = satu baris "Dikunci" dan paling banyak satu "Dibuka" |
| `LegalEntityId` | `uuid` | Ya | — | — | FK `MstLegalEntity` | `Restrict` | Tidak | Disalin dari kunci |
| `AccountingPeriodId` | `uuid` | Ya | — | — | FK `AccAccountingPeriod`; index `(AccountingPeriodId, ActionAt)` | `Restrict` | Tidak | Untuk daftar riwayat per periode |
| `AccountId` | `uuid` | Ya | — | — | FK `AccChartOfAccount` | `Restrict` | Tidak | — |
| `Action` | `integer` | Ya | — | Enum `AccountGroupLockAction` (`1` Dikunci, `2` Dibuka) | — | — | Tidak | `HasConversion<int>()` |
| `ActionBy` | `uuid` | Ya | — | Pengguna login | Index | — | Tidak | — |
| `ActionAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` | — | Bagian index di atas | — | Tidak | — |
| `Note` | `varchar(500)` | Tidak saat Dikunci; **Ya** saat Dibuka | `NULL` | ≤ 500; wajib 1–500 saat Dibuka (`VAL-LCK-09`) | — | — | Tidak | Catatan atau alasan |

Baris riwayat tidak pernah diubah maupun dihapus (`ACC-DEC-233` butir 6). Tidak ada endpoint yang menyuntingnya.

### 26.3 Tabel yang dibaca

| Tabel | Status | Kolom yang dipakai | Model |
|---|---|---|---|
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `ParentAccountId`, `AccountCode`, `AccountName`, `AccountType`, `AccountLevel`, `IsActive`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccAccountingPeriod` | Sudah ada | `Id`, `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate`, `PeriodStatus`, `IsDelete` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `AccJournal` | Sudah ada | `Id`, `JournalNumber`, `AccountingPeriodId`, `AccountingDate`, `JournalStatus`, `JournalTypeId`, `IsDelete` | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `LineNumber`, `AccountId`, `IsDelete` | `JournalManagement/Models/AccJournalLine.cs` |
| `AspNetUsers` (Identity) | Sudah ada | `Id`, `DisplayName`, `UserName`, `Email`, `UserCode` — nama pelaku untuk tampilan saja, tidak disimpan | Platform |

---

## 27. Amendment ACC-FIN-003 Pusat biaya/pusat laba dan alokasi biaya — tujuh tabel `Baru` *(3 Desember 2026, **`approved`**, `GATE-DESAIN-1203B`)*

Dasar: `ACC-DEC-236`..`256`; `02-backend-architecture.md` bagian 32. Pemilik: Accounting — `CostAllocation`.
Migration: `AddCostAllocation` (dibuat Rizki sendiri; izin diberikan 3 Desember 2026). Kolom warisan
`IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`,
`CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`) berlaku pada ketujuhnya dan tidak diulang. **Tidak ada kolom
sensitif**: tidak ada data pasien atau pegawai. Nominal rupiah ada di dua tabel jejak; nominal itu data akuntansi
internal, tidak masuk log (bagian 32.17).

### 27.1 `AccCostCenterClassification` — klasifikasi unit biaya

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Sama dengan badan hukum unit (`VAL-ALC-02`) | FK `MstLegalEntity`; index | `Restrict` | Tidak | — |
| `CostCenterId` | `uuid` | Ya | — | Unit belum dihapus | FK `MstCostCenter`; unique bersaring `"IsDelete" = false` | `Restrict` | Tidak | Satu klasifikasi hidup per unit |
| `Classification` | `integer` | Ya | — | Enum `CostCenterClassification`: `1` Pusat Laba, `2` Unit Penunjang (`VAL-ALC-03`, `04`) | — | — | Tidak | `HasConversion<int>()` |

Mengosongkan klasifikasi = `IsDelete = true`; mengklasifikasi lagi membuat baris baru. Mengubah nilai = ubah baris
yang sama (`UpdateBy`, `UpdateDateTime`). Riwayat perubahan dibaca dari log `CostAllocation.Classification`.
**Contoh:** LDR-01 Laundry → `Classification = 2`.

### 27.2 `AccRevenueAccountMapping` — peta akun pendapatan ke pusat laba

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Sama dengan badan hukum akun dan unit | FK `MstLegalEntity`; index | `Restrict` | Tidak | — |
| `AccountId` | `uuid` | Ya | — | Akun Pendapatan, grup atau penerima transaksi (`VAL-ALC-05`) | FK `AccChartOfAccount`; unique bersaring `"IsDelete" = false` | `Restrict` | Tidak | Peta diwarisi turunan; peta terdekat menang |
| `CostCenterId` | `uuid` | Ya | — | Pusat Laba aktif (`VAL-ALC-06`) | FK `MstCostCenter`; index | `Restrict` | Tidak | — |

**Contoh:** `AccountId` 4-1200 Pendapatan Radiologi, `CostCenterId` RAD-01.

### 27.3 `AccCostAllocationRule` — aturan alokasi per unit penunjang

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | — | FK `MstLegalEntity`; index | `Restrict` | Tidak | — |
| `SourceCostCenterId` | `uuid` | Ya | — | Unit Penunjang aktif (`VAL-ALC-07`); tidak dapat diganti | FK `MstCostCenter`; unique bersaring `"IsDelete" = false` (`VAL-ALC-08`) | `Restrict` | Tidak | Satu aturan per unit penunjang |
| `BasisUnitName` | `varchar(50)` | Ya | — | 1–50 sesudah dipangkas (`VAL-ALC-09`) | — | — | Tidak | "kg cucian", "m²", "orang", "persen" |
| `Description` | `varchar(500)` | Tidak | `NULL` | ≤ 500 | — | — | Tidak | — |
| `IsActive` | `boolean` | Ya | `true` | — | — | — | Tidak | Hanya aturan aktif ikut simulasi dan `JA` |

### 27.4 `AccCostAllocationRuleTarget` — tujuan aturan dan angka dasarnya

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `RuleId` | `uuid` | Ya | — | — | FK `AccCostAllocationRule`; unique `(RuleId, TargetCostCenterId)` bersaring `"IsDelete" = false` | `Restrict` | Tidak | — |
| `TargetCostCenterId` | `uuid` | Ya | — | Pusat Laba aktif (`VAL-ALC-10`) | FK `MstCostCenter`; index | `Restrict` | Tidak | — |
| `BasisValue` | `numeric(18,4)` | Ya | — | ≥ 0; jumlah per aturan > 0 (`VAL-ALC-11`) | — | — | Tidak | Porsi = angka ÷ jumlah angka aturan |

Menyimpan aturan mengganti seluruh tujuan: baris lama ditandai `IsDelete`, baris baru ditambah. **Contoh:** aturan
LDR-01: RI-01 `1200.0000`, IGD-01 `500.0000`, OK-01 `300.0000`.

### 27.5 `AccCostAllocationSetting` — dua akun alokasi per badan hukum

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | — | FK `MstLegalEntity`; unique bersaring `"IsDelete" = false` | `Restrict` | Tidak | Satu pengaturan per badan hukum |
| `AllocationOutAccountId` | `uuid` | Ya | — | Akun Beban penerima transaksi aktif, belum pernah dipakai, bukan control account (`VAL-ALC-13`, `14`) | FK `AccChartOfAccount`; index | `Restrict` | Tidak | "Alokasi Biaya Keluar"; dikredit di unit penunjang |
| `AllocationInAccountId` | `uuid` | Ya | — | Sama; berbeda dari akun Keluar | FK `AccChartOfAccount`; index | `Restrict` | Tidak | "Beban Alokasi Masuk"; didebit di pusat laba |

Kedua kolom tidak dapat diubah sesudah salah satu akun dipakai jurnal `JA` (`VAL-ALC-15`).

### 27.6 `AccCostAllocationRun` — satu baris per jurnal alokasi

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | — | FK `MstLegalEntity`; index `(LegalEntityId, AccountingPeriodId)` | `Restrict` | Tidak | — |
| `AccountingPeriodId` | `uuid` | Ya | — | Periode `Open`/`SoftClosed` saat dibuat | FK `AccAccountingPeriod` | `Restrict` | Tidak | — |
| `JournalId` | `uuid` | Ya | — | Jurnal `JA` yang dibentuk | FK `AccJournal`; unique | `Restrict` | Tidak | Status alokasi diturunkan dari jurnal ini dan pembaliknya |
| `RuleCount` | `integer` | Ya | — | ≥ 1 | — | — | Tidak | Aturan yang benar-benar dijurnal (tanpa yang dilewati) |
| `TotalAmount` | `numeric(18,2)` | Ya | — | > 0 | — | — | Tidak | Jumlah kolam = total debit = total kredit `JA` |

Tidak ada kolom status (bagian 32.11). Baris tidak pernah diubah maupun dihapus; `CreateBy`/`CreateDateTime` =
pembuat dan waktu Buat Jurnal Alokasi.

### 27.7 `AccCostAllocationRunLine` — jejak angka per aturan × tujuan

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `RunId` | `uuid` | Ya | — | — | FK `AccCostAllocationRun`; index | `Restrict` | Tidak | — |
| `RuleId` | `uuid` | Ya | — | Aturan saat `JA` dibuat | FK `AccCostAllocationRule`; index | `Restrict` | Tidak | Aturan boleh dihapus kemudian (tandai hapus); jejak tetap |
| `SourceCostCenterId` | `uuid` | Ya | — | — | FK `MstCostCenter` | `Restrict` | Tidak | — |
| `BasisUnitName` | `varchar(50)` | Ya | — | Salinan satuan saat itu | — | — | Tidak | — |
| `PoolAmount` | `numeric(18,2)` | Ya | — | > 0 | — | — | Tidak | Kolam sumber saat itu; dipakai peringatan "usang" |
| `TotalBasisValue` | `numeric(22,4)` | Ya | — | > 0 | — | — | Tidak | Jumlah angka seluruh tujuan saat itu |
| `TargetCostCenterId` | `uuid` | Ya | — | — | FK `MstCostCenter` | `Restrict` | Tidak | — |
| `BasisValue` | `numeric(18,4)` | Ya | — | ≥ 0 | — | — | Tidak | Salinan angka saat itu |
| `Proportion` | `numeric(18,10)` | Ya | — | 0–1 | — | — | Tidak | Angka ÷ jumlah angka, presisi penuh dibulatkan 10 desimal untuk disimpan |
| `Amount` | `numeric(18,2)` | Ya | — | ≥ 0 | — | — | Tidak | Nominal debit tujuan sesudah pembulatan (`ACC-DEC-255` butir 6) |
| `LineOrder` | `integer` | Ya | — | ≥ 1 | — | — | Tidak | Urutan sama dengan baris debit `JA` |

`PoolAmount`, `BasisUnitName`, dan `TotalBasisValue` berulang untuk setiap tujuan aturan yang sama; satu tabel
dipilih supaya jejak terbaca tanpa gabungan tambahan. **Contoh:** JA/2026/11/00001, aturan LDR-01 → tiga baris
(RI-01 `1200`/`0.6`/`12.000.000,00`, IGD-01 `500`/`0.25`/`5.000.000,00`, OK-01 `300`/`0.15`/`3.000.000,00`), semuanya
`PoolAmount = 20.000.000,00`, `TotalBasisValue = 2000`.

### 27.8 Tabel dan baris data yang dibaca atau bertambah

| Tabel | Status | Kolom yang dipakai | Catatan |
|---|---|---|---|
| `MstCostCenter` (HR) | Sudah ada | `Id`, `LegalEntityId`, `CostCenterCode`, `CostCenterName`, `IsActive`, `IsDelete` | Dibaca saja. `HR/MasterData/Organization/Models/MstCostCenter.cs` |
| `AccJournal`, `AccJournalLine` | Sudah ada | `JournalTypeId`, `JournalStatus`, `AccountingDate`, `ReversalOfJournalId`, `CorrectionType`; baris `AccountId`, `CostCenterId`, `DebitAmount`, `CreditAmount` | Kolam biaya, laporan, syarat 11 |
| `AccJournalType` | Sudah ada | `JournalTypeCode` | **+1 baris** `JA` lewat seeder; tidak ada kolom berubah |
| `AccChartOfAccount` | Sudah ada | `AccountType`, `ParentAccountId`, `IsPostable`, `IsActive`, `IsControlAccount` | Peta efektif, akun alokasi, laporan |
| `AccAccountingPeriod` | Sudah ada | `PeriodCode`, `PeriodStatus`, `StartDate`, `EndDate` | — |
| `AccPostingRuleLine`, `AccRecurringJournalTemplateLine` | Sudah ada | `AccountId` | Pemeriksaan "akun belum pernah dipakai" (`VAL-ALC-14`) |


## 28. Amendment ACC-FIN-008-07 Cakupan B Transaksi dan Rekonsiliasi Pajak — nol tabel baru *(7 Desember 2026, **`approved`**, `GATE-DESAIN-1207`)*

Dasar: `ACC-DEC-218`..`221`, `258`, `262`, `265`, `269`..`273`; `02-backend-architecture.md` bagian 33. **Tidak ada tabel
baru, tidak ada kolom baru, tidak ada migration.** Data transaksi pajak dan setoran tetap milik modul sumber dan tidak
disalin ke Accounting (`ACC-DEC-218` butir 2). Bentuk data yang dikirim modul sumber adalah kontrak, bukan tabel; ruasnya
tercatat di `contracts/cross-module-contract.md` bagian 14.

### 28.1 Kolom yang dibaca

| Tabel | Status | Kolom yang dipakai | Untuk | Model |
|---|---|---|---|---|
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `AccountCode`, `AccountName`, `AccountType`, `TaxType`, `IsDelete` | Akun bertanda per jenis dan sisi buku besar | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccJournal` | Sudah ada | `Id`, `LegalEntityId`, `JournalNumber`, `JournalStatus`, `AccountingDate`, `JournalTypeId`, `IsDelete` | Sisi buku besar, keadaan tautan | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `AccountId`, `DebitAmount`, `CreditAmount`, `Description`, `IsDelete` | Sisi buku besar, daftar (b) | `JournalManagement/Models/AccJournalLine.cs` |
| `AccAccountingEvent` | Sudah ada | `SourceModule`, `SourceTransactionId`, `EventTypeCode`, `SourceVersion` (index unik kunci anti-ganda kedua), `EventNumber`, `EventStatus`, `JournalId`, `LegalEntityId`, `IsDelete` | Tautan baris pajak → jurnal | `AccountingEvent/Models/AccAccountingEvent.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `PeriodCode`, `StartDate`, `EndDate`, `FiscalYear`, `PeriodMonth` | Rentang bulan | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `MstLegalEntity` | Sudah ada (HR) | `Id`, `LegalEntityName` | Kepala layar, CSV, teks log | `HumanResource/MasterData/Organization/Models/MstLegalEntity.cs` |

### 28.2 Nilai yang dihitung, tidak disimpan

| Nilai | Sumber | Sensitif |
|---|---|:---:|
| Nilai sumber per jenis × sisi | Baris `Active` + `Replacement` yang lolos `VAL-TXR-09` | Tidak — tidak masuk log |
| Nilai buku besar per jenis × sisi | Kredit akun Liabilitas / debit akun Aset bertanda, jurnal `Posted` | Tidak — tidak masuk log |
| Status pembanding, keadaan tautan, status setor | Bagian 33.6–33.7 arsitektur backend | Tidak |
| DPP, tarif, nilai pajak per baris | Modul sumber, apa adanya | **Ya** — DPP PPh 21 pegawai = penghasilan bruto per orang; hanya tampil bagi `ReadTaxTransaction`, tidak masuk log |
| Nama pihak, NPWP/NIK | Modul sumber, sudah tersamar (`ACC-DEC-258`) | **Ya** — tidak pernah masuk log, tidak dipakai sebagai contoh berisi data asli |
| Nomor bukti potong, NTPN | Modul sumber | **Ya** untuk nomor bukti potong (merujuk orang); keduanya tidak masuk log |

**Mengapa tidak ada index baru.** Tautan memakai index unik yang sudah ada (`SourceModule`, `SourceTransactionId`,
`EventTypeCode`, `SourceVersion`) di `AccAccountingEvent`; sisi buku besar memakai jalur `BarisDisahkan` yang sama dengan
Rekap Akun Pajak.

## 29. Amendment ACC-FIN-004 Persetujuan bertingkat jurnal — dua tabel `Baru`, dua tabel `Diperbarui` *(7 Desember 2026, **`approved`**, `GATE-DESAIN-1207B`)*

Dasar: `ACC-DEC-276`..`296`; `02-backend-architecture.md` bagian 34. Pemilik: Accounting — seluruhnya di folder `JournalManagement`
(ambang, putaran, kolom jurnal, kolom riwayat); ambang dikelola lewat rute Master Data. Migration: `AddJournalApprovalLevels` (dibuat
Rizki sendiri). Kolom warisan `IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`,
`DeleteDateTime`, `DeleteBy`, `CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`) berlaku pada tabel baru dan tidak
diulang. Tidak ada kolom sensitif: tidak ada data pasien atau pegawai.

### 29.1 `AccJournalApprovalRule` — ambang persetujuan (`Baru`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Badan hukum aktif (`VAL-APR-02`); tidak dapat diubah | FK `MstLegalEntity`; kolom pertama unique | `Restrict` | Tidak | — |
| `JournalTypeId` | `uuid` | Ya | — | Jenis aktif saat ditambah (`VAL-APR-03`); tidak dapat diubah | FK `AccJournalType`; index `JournalTypeId` | `Restrict` | Tidak | — |
| `StartAmount` | `numeric(18,2)` | Ya | — | ≥ 0, 2 desimal (`VAL-APR-04`) | Unique `(LegalEntityId, JournalTypeId, StartAmount)` bersaring `"IsDelete" = false` | — | Tidak | Nominal mulai, termasuk batas bawah (`ACC-DEC-281`) |
| `RequiredApprovalLevels` | `integer` | Ya | — | 1–3 (`VAL-APR-05`); tidak turun terhadap ambang aktif lebih rendah (`VAL-APR-08`) | — | — | Tidak | — |
| `Description` | `varchar(500)` | Tidak | `NULL` | ≤ 500, dipangkas | — | — | Tidak | Mis. dasar kebijakan tertulis |
| `IsActive` | `boolean` | Ya | `true` | — | — | — | Tidak | Nonaktif = diabaikan saat menilai pengajuan |

**Contoh isi (RS Quilvian):** `(JU, 0, 1)`, `(JU, 10.000.000, 2)`, `(JU, 100.000.000, 3)`, `(JP, 0, 2)`,
`(JP, 50.000.000, 3)`. Hapus = tanda `IsDelete`; baris tidak dihapus dan tidak dirujuk potret.

### 29.2 `AccJournalApprovalRound` — putaran pengajuan dan potret aturannya (`Baru`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `JournalId` | `uuid` | Ya | — | — | FK `AccJournal`; unique `(JournalId, RoundNumber)` | `Restrict` | Tidak | — |
| `RoundNumber` | `integer` | Ya | — | ≥ 1; = `AccJournal.ApprovalRound` sesudah naik | Bagian unique | — | Tidak | — |
| `JournalTypeId` | `uuid` | Ya | — | Jenis jurnal **saat diajukan** | FK `AccJournalType`; index | `Restrict` | Tidak | Jenis dapat berganti antar putaran (sunting sesudah ditolak) |
| `BasisAmount` | `numeric(18,2)` | Ya | — | = `AccJournal.TotalDebit` saat diajukan | — | — | Tidak (tidak ditulis ke log) | Dasar penilaian (`ACC-DEC-280`) |
| `RuleStartAmount` | `numeric(18,2)` | Tidak | `NULL` | — | — | — | Tidak | Salinan nominal mulai ambang yang dipakai; `NULL` = tanpa ambang yang cocok |
| `RequiredApprovalLevels` | `integer` | Ya | — | 1–3 | — | — | Tidak | N putaran ini, dibekukan (`ACC-DEC-287`) |
| `SubmittedBy` | `uuid` | Ya | — | Pengguna login | — | — | Tidak | — |
| `SubmittedAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | — |

Baris **tidak pernah** diubah maupun dihapus. Hasil putaran (berjalan/disetujui/ditolak) tidak disimpan — dihitung dari
riwayat.

### 29.3 `AccJournal` — `Diperbarui` (dua kolom)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ApprovalRound` | `integer` | Ya | `0` | ≥ 0; naik 1 setiap masuk `PendingApproval` | — | — | Tidak | `0` = belum pernah diajukan sejak fitur ini (termasuk jurnal lama) |
| `CurrentApprovalLevel` | `integer` | Tidak | `NULL` | 1–3; terisi hanya saat `PendingApproval` dengan putaran > 0 | — | — | Tidak | `NULL` pada `PendingApproval` = jurnal tanpa putaran, dianggap tingkat 1 dari 1 |

Kolom kunci lain yang dipakai aturan amendment ini (`Sudah ada`, rujukan `JournalManagement/Models/AccJournal.cs`):
`JournalStatus`, `TotalDebit`, `JournalTypeId`, `LegalEntityId`, `CreateBy` (larangan pembuat), `ApprovedBy`/`ApprovedAt`
(diisi penyetuju tingkat terakhir, `ACC-DEC-284` butir 2).

### 29.4 `AccJournalApproval` — `Diperbarui` (dua kolom, dua index)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ApprovalRound` | `integer` | Ya | `0` | = `AccJournal.ApprovalRound` saat tindakan | Bagian dua unique bersaring | — | Tidak | `0` = riwayat sebelum fitur atau jurnal tanpa putaran |
| `ApprovalLevel` | `integer` | Tidak | `NULL` | 1–3 | Bagian unique pertama | — | Tidak | Terisi pada `Approved` dan pada `Rejected` selama menunggu; `NULL` pada `Submitted`, `Posted`, `Reversed`, dan `Rejected` dari status `Approved` |

| Index baru | Saringan | Menjamin |
|---|---|---|
| Unique `(JournalId, ApprovalRound, ApprovalLevel)` | `"ApprovalAction" = 2 AND "ApprovalRound" > 0` | Satu persetujuan per tingkat per putaran |
| Unique `(JournalId, ApprovalRound, ActionBy)` | Sama | Satu orang satu tingkat per putaran (`ACC-DEC-279`) |

Kolom kunci lain (`Sudah ada`): `JournalId`, `ApprovalAction` (`2` = `Approved`), `ActionBy`, `ActionAt`, `Reason`;
rujukan `JournalManagement/Models/AccJournalApproval.cs`.

### 29.5 Skema DDL

> Bagian ini **dokumentasi bentuk**, diturunkan dari rencana konfigurasi EF Core, **bukan** skrip yang dijalankan.
> Migration dibuat Rizki dengan `dotnet ef migrations add AddJournalApprovalLevels`.

```sql
CREATE TABLE public."AccJournalApprovalRule" (
    "Id" uuid PRIMARY KEY,
    "LegalEntityId" uuid NOT NULL REFERENCES public."MstLegalEntity" ("Id") ON DELETE RESTRICT,
    "JournalTypeId" uuid NOT NULL REFERENCES public."AccJournalType" ("Id") ON DELETE RESTRICT,
    "StartAmount" numeric(18,2) NOT NULL,
    "RequiredApprovalLevels" integer NOT NULL,
    "Description" varchar(500) NULL,
    "IsActive" boolean NOT NULL DEFAULT true
);
CREATE UNIQUE INDEX ON public."AccJournalApprovalRule" ("LegalEntityId", "JournalTypeId", "StartAmount")
    WHERE "IsDelete" = false;
CREATE INDEX ON public."AccJournalApprovalRule" ("JournalTypeId");

CREATE TABLE public."AccJournalApprovalRound" (
    "Id" uuid PRIMARY KEY,
    "JournalId" uuid NOT NULL REFERENCES public."AccJournal" ("Id") ON DELETE RESTRICT,
    "RoundNumber" integer NOT NULL,
    "JournalTypeId" uuid NOT NULL REFERENCES public."AccJournalType" ("Id") ON DELETE RESTRICT,
    "BasisAmount" numeric(18,2) NOT NULL,
    "RuleStartAmount" numeric(18,2) NULL,
    "RequiredApprovalLevels" integer NOT NULL,
    "SubmittedBy" uuid NOT NULL,
    "SubmittedAt" timestamp with time zone NOT NULL
);
CREATE UNIQUE INDEX ON public."AccJournalApprovalRound" ("JournalId", "RoundNumber");
CREATE INDEX ON public."AccJournalApprovalRound" ("JournalTypeId");

ALTER TABLE public."AccJournal" ADD "ApprovalRound" integer NOT NULL DEFAULT 0;
ALTER TABLE public."AccJournal" ADD "CurrentApprovalLevel" integer NULL;

ALTER TABLE public."AccJournalApproval" ADD "ApprovalRound" integer NOT NULL DEFAULT 0;
ALTER TABLE public."AccJournalApproval" ADD "ApprovalLevel" integer NULL;
CREATE UNIQUE INDEX ON public."AccJournalApproval" ("JournalId", "ApprovalRound", "ApprovalLevel")
    WHERE "ApprovalAction" = 2 AND "ApprovalRound" > 0;
CREATE UNIQUE INDEX ON public."AccJournalApproval" ("JournalId", "ApprovalRound", "ActionBy")
    WHERE "ApprovalAction" = 2 AND "ApprovalRound" > 0;
```

Kolom `IdentityModel` pada kedua tabel baru tidak ditulis ulang di DDL di atas.

## 30. Amendment ACC-FIN-028 Persetujuan bertingkat anggaran dan tutup periode — tiga tabel `Baru`, empat tabel `Diperbarui` *(8 Desember 2026, **`approved`**, `GATE-DESAIN-1208`)*

Dasar: `ACC-DEC-297`..`306`; `02-backend-architecture.md` bagian 35. Pemilik: Accounting — pengaturan di folder
`JournalManagement` (dikelola lewat rute Master Data), putaran dan kolom anggaran di `Budget`, putaran dan kolom periode di
`AccountingPeriod`. Migration: `AddBudgetAndPeriodClosingApprovalLevels` (dibuat Rizki sendiri). Kolom warisan
`IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`, `DeleteBy`,
`CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`) berlaku pada tabel baru dan tidak diulang. Tidak ada kolom sensitif:
tidak ada data pasien atau pegawai.

### 30.1 `AccApprovalLevelSetting` — jumlah tingkat per badan hukum × proses (`Baru`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `LegalEntityId` | `uuid` | Ya | — | Badan hukum aktif (`VAL-APR-02`) | FK `MstLegalEntity`; kolom pertama unique | `Restrict` | Tidak | — |
| `ApprovalProcess` | `integer` | Ya | — | `1` Anggaran, `2` Penutupan Periode (`VAL-APR-19`) | Unique `(LegalEntityId, ApprovalProcess)` bersaring `"IsDelete" = false` | — | Tidak | Enum `ApprovalLevelProcess` |
| `RequiredApprovalLevels` | `integer` | Ya | — | 1–3 (`VAL-APR-20`) | — | — | Tidak | Berlaku untuk pengajuan berikutnya (`ACC-DEC-303` butir 4) |

**Contoh isi (RS Quilvian):** `(RS Quilvian, 1, 3)` dan `(RS Quilvian, 2, 2)`. Badan hukum tanpa baris = 1 tingkat untuk
kedua proses. Tidak ada endpoint hapus; kembali ke perilaku lama dengan mengisi 1.

### 30.2 `AccBudgetApprovalRound` — putaran pengajuan anggaran (`Baru`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `BudgetId` | `uuid` | Ya | — | — | FK `AccBudget`; unique `(BudgetId, RoundNumber)` | `Restrict` | Tidak | — |
| `RoundNumber` | `integer` | Ya | — | ≥ 1; = `AccBudget.ApprovalRound` sesudah naik | Bagian unique | — | Tidak | — |
| `RequiredApprovalLevels` | `integer` | Ya | — | 1–3 | — | — | Tidak | N putaran ini, dibekukan saat diajukan (`ACC-DEC-305` butir 5) |
| `SubmittedBy` | `uuid` | Ya | — | Pengguna login | — | — | Tidak | — |
| `SubmittedAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | — |

Baris **tidak pernah** diubah maupun dihapus. Hasil putaran (berjalan, disetujui, ditolak, ditarik) dihitung dari riwayat.

### 30.3 `AccPeriodClosingApprovalRound` — putaran pengajuan penutupan (`Baru`)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `Id` | `uuid` | Ya | `Guid.NewGuid()` | — | PK | — | Tidak | — |
| `AccountingPeriodId` | `uuid` | Ya | — | — | FK `AccAccountingPeriod`; unique `(AccountingPeriodId, RoundNumber)` | `Restrict` | Tidak | — |
| `RoundNumber` | `integer` | Ya | — | ≥ 1; = `AccAccountingPeriod.ClosingApprovalRound` sesudah naik | Bagian unique | — | Tidak | — |
| `RequiredApprovalLevels` | `integer` | Ya | — | 1–3 | — | — | Tidak | N putaran ini, dibekukan |
| `SubmittedBy` | `uuid` | Ya | — | Pengguna login (pengaju penutupan) | — | — | Tidak | — |
| `SubmittedAt` | `timestamp with time zone` | Ya | `DateTime.UtcNow` | — | — | — | Tidak | — |

### 30.4 `AccBudget` — `Diperbarui` (dua kolom)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ApprovalRound` | `integer` | Ya | `0` | ≥ 0; naik 1 setiap Ajukan | — | — | Tidak | `0` = belum pernah diajukan sejak fitur ini (termasuk anggaran lama dan versi revisi baru) |
| `CurrentApprovalLevel` | `integer` | Tidak | `NULL` | 1–3; terisi hanya saat `Submitted` dengan putaran > 0 | — | — | Tidak | `NULL` pada `Submitted` = tanpa putaran, dianggap tingkat 1 dari 1 |

Kolom kunci lain (`Sudah ada`, rujukan `Budget/Models/AccBudget.cs`): `BudgetStatus`, `LegalEntityId`, `FiscalYear`,
`VersionNo`, `SubmittedBy` (larangan pengaju), `ApprovedBy`/`ApprovedAt` (diisi penyetuju tingkat terakhir).

### 30.5 `AccBudgetApproval` — `Diperbarui` (dua kolom, dua index)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ApprovalRound` | `integer` | Ya | `0` | = `AccBudget.ApprovalRound` saat tindakan | Bagian dua unique bersaring | — | Tidak | `0` = riwayat sebelum fitur atau anggaran tanpa putaran |
| `ApprovalLevel` | `integer` | Tidak | `NULL` | 1–3 | Bagian unique pertama | — | Tidak | Terisi pada `Approved` dan `Rejected`; `NULL` pada `Submitted` dan `Withdrawn` |

| Index baru | Saringan | Menjamin |
|---|---|---|
| Unique `(BudgetId, ApprovalRound, ApprovalLevel)` | `"ApprovalAction" = 3 AND "ApprovalRound" > 0` | Satu persetujuan per tingkat per putaran |
| Unique `(BudgetId, ApprovalRound, ActionBy)` | Sama | Satu orang satu tingkat per putaran |

Kolom kunci lain (`Sudah ada`): `BudgetId`, `ApprovalAction` (`3` = `Approved`), `ActionBy`, `ActionAt`, `Reason`.

### 30.6 `AccAccountingPeriod` — `Diperbarui` (dua kolom)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ClosingApprovalRound` | `integer` | Ya | `0` | ≥ 0; naik 1 setiap Ajukan Penutupan | — | — | Tidak | `0` = belum pernah diajukan sejak fitur ini |
| `CurrentClosingApprovalLevel` | `integer` | Tidak | `NULL` | 1–3; terisi hanya saat `PendingClosingApproval` dengan putaran > 0 | — | — | Tidak | `NULL` pada `PendingClosingApproval` = tanpa putaran, 1 tingkat |

Kolom kunci lain (`Sudah ada`, rujukan `AccountingPeriod/Models/AccAccountingPeriod.cs`): `PeriodStatus`,
`ClosingSubmittedBy`/`ClosingSubmittedAt` (larangan pengaju; dikosongkan saat ditolak), `ClosedBy`/`ClosedAt` (diisi
penyetuju tingkat terakhir), `LastReasonNote`.

### 30.7 `AccPeriodClosingApproval` — `Diperbarui` (dua kolom, dua index)

| Kolom | Tipe | Wajib | Bawaan | Batas / validasi | Index / relasi | Hapus | Sensitif | Keterangan |
|---|---|:---:|---|---|---|---|:---:|---|
| `ApprovalRound` | `integer` | Ya | `0` | = `AccAccountingPeriod.ClosingApprovalRound` saat tindakan | Bagian dua unique bersaring | — | Tidak | `0` = riwayat sebelum fitur |
| `ApprovalLevel` | `integer` | Tidak | `NULL` | 1–3 | Bagian unique pertama | — | Tidak | Terisi pada `Approved` dan `Rejected`; `NULL` pada `Submitted` |

| Index baru | Saringan | Menjamin |
|---|---|---|
| Unique `(AccountingPeriodId, ApprovalRound, ApprovalLevel)` | `"Action" = 2 AND "ApprovalRound" > 0` | Satu persetujuan per tingkat per putaran |
| Unique `(AccountingPeriodId, ApprovalRound, ActionBy)` | Sama | Satu orang satu tingkat per putaran |

Kolom kunci lain (`Sudah ada`): `AccountingPeriodId`, `ActionSequence` (unique lama per periode), `Action` (`2` =
`Approved`), `ActionBy`, `ActionAt`, `ActionNote`.

### 30.8 Skema DDL

> Dokumentasi bentuk, diturunkan dari rencana konfigurasi EF Core, **bukan** skrip yang dijalankan. Migration dibuat Rizki
> dengan `dotnet ef migrations add AddBudgetAndPeriodClosingApprovalLevels`. Kolom `IdentityModel` diringkas.

```sql
CREATE TABLE public."AccApprovalLevelSetting" (
    "Id" uuid PRIMARY KEY,
    "LegalEntityId" uuid NOT NULL REFERENCES public."MstLegalEntity" ("Id") ON DELETE RESTRICT,
    "ApprovalProcess" integer NOT NULL,
    "RequiredApprovalLevels" integer NOT NULL
    -- + kolom IdentityModel
);
CREATE UNIQUE INDEX ON public."AccApprovalLevelSetting" ("LegalEntityId", "ApprovalProcess") WHERE "IsDelete" = false;

CREATE TABLE public."AccBudgetApprovalRound" (
    "Id" uuid PRIMARY KEY,
    "BudgetId" uuid NOT NULL REFERENCES public."AccBudget" ("Id") ON DELETE RESTRICT,
    "RoundNumber" integer NOT NULL,
    "RequiredApprovalLevels" integer NOT NULL,
    "SubmittedBy" uuid NOT NULL,
    "SubmittedAt" timestamp with time zone NOT NULL
    -- + kolom IdentityModel
);
CREATE UNIQUE INDEX ON public."AccBudgetApprovalRound" ("BudgetId", "RoundNumber");

CREATE TABLE public."AccPeriodClosingApprovalRound" (
    "Id" uuid PRIMARY KEY,
    "AccountingPeriodId" uuid NOT NULL REFERENCES public."AccAccountingPeriod" ("Id") ON DELETE RESTRICT,
    "RoundNumber" integer NOT NULL,
    "RequiredApprovalLevels" integer NOT NULL,
    "SubmittedBy" uuid NOT NULL,
    "SubmittedAt" timestamp with time zone NOT NULL
    -- + kolom IdentityModel
);
CREATE UNIQUE INDEX ON public."AccPeriodClosingApprovalRound" ("AccountingPeriodId", "RoundNumber");

ALTER TABLE public."AccBudget" ADD "ApprovalRound" integer NOT NULL DEFAULT 0, ADD "CurrentApprovalLevel" integer NULL;
ALTER TABLE public."AccBudgetApproval" ADD "ApprovalRound" integer NOT NULL DEFAULT 0, ADD "ApprovalLevel" integer NULL;
CREATE UNIQUE INDEX ON public."AccBudgetApproval" ("BudgetId", "ApprovalRound", "ApprovalLevel")
    WHERE "ApprovalAction" = 3 AND "ApprovalRound" > 0;
CREATE UNIQUE INDEX ON public."AccBudgetApproval" ("BudgetId", "ApprovalRound", "ActionBy")
    WHERE "ApprovalAction" = 3 AND "ApprovalRound" > 0;

ALTER TABLE public."AccAccountingPeriod" ADD "ClosingApprovalRound" integer NOT NULL DEFAULT 0,
    ADD "CurrentClosingApprovalLevel" integer NULL;
ALTER TABLE public."AccPeriodClosingApproval" ADD "ApprovalRound" integer NOT NULL DEFAULT 0, ADD "ApprovalLevel" integer NULL;
CREATE UNIQUE INDEX ON public."AccPeriodClosingApproval" ("AccountingPeriodId", "ApprovalRound", "ApprovalLevel")
    WHERE "Action" = 2 AND "ApprovalRound" > 0;
CREATE UNIQUE INDEX ON public."AccPeriodClosingApproval" ("AccountingPeriodId", "ApprovalRound", "ActionBy")
    WHERE "Action" = 2 AND "ApprovalRound" > 0;
```


---

## 31. Amendment ACC-FIN-015 Realisasi Anggaran Beban — nol tabel dan kolom berubah *(14 Desember 2026, **`approved`**, `GATE-DESAIN-1214`)*

Dasar: `ACC-DEC-314`..`324`; `02-backend-architecture.md` bagian 36. **Tidak ada tabel atau kolom yang ditambah maupun
diubah, tidak ada index baru, dan tidak ada migration.** Anggaran lawan realisasi dihitung setiap permintaan dan tidak
disimpan. Dua aturan baru (`VAL-BGT-18`, `VAL-ALC-14` diperluas) hanya **membaca** kolom yang ada sebelum menolak.

### 31.1 Kolom yang dibaca laporan

| Tabel | Status | Kolom yang dipakai aturan realisasi anggaran beban | Model |
|---|---|---|---|
| `AccBudget` | Sudah ada | `Id`, `LegalEntityId`, `FiscalYear`, `VersionNo`, `BudgetStatus` (hanya `Approved`), `ApprovedAt`, `IsDelete` | `Budget/Models/AccBudget.cs` |
| `AccBudgetLine` | Sudah ada | `BudgetId`, `AccountId`, `CostCenterId` (saringan unit; baris Beban selalu berunit sejak `VAL-BGT-06`), `Amount01`..`Amount12`, `IsDelete` | `Budget/Models/AccBudgetLine.cs` |
| `AccChartOfAccount` | Sudah ada | `Id`, `LegalEntityId`, `ParentAccountId`, `AccountCode`, `AccountName`, `AccountType` (hanya `Expense`), `NormalBalance`, `IsActive`, `IsPostable`, `IsDelete` | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| `AccJournal` | Sudah ada | `Id`, `LegalEntityId`, `Status` (`Posted`), `AccountingDate`, `JournalTypeId`, `ReversalOfJournalId` | `JournalManagement/Models/AccJournal.cs` |
| `AccJournalLine` | Sudah ada | `JournalId`, `AccountId`, `CostCenterId` (saringan unit), `DebitAmount`, `CreditAmount` | `JournalManagement/Models/AccJournalLine.cs` |
| `AccAccountingPeriod` | Sudah ada | `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate` | `AccountingPeriod/Models/AccAccountingPeriod.cs` |
| `AccJournalType` | Sudah ada | `Id`, kode `JT` | `MasterData/JournalType/Models/AccJournalType.cs` |
| `AccCostAllocationSetting` | Sudah ada | `LegalEntityId`, `AllocationOutAccountId`, `AllocationInAccountId`, `IsDelete` — dibaca lewat `IdAkunAlokasiAsync` | `CostAllocation/Models/AccCostAllocationSetting.cs` |
| `MstCostCenter` | Sudah ada (HR) | `Id`, `LegalEntityId`, `CostCenterCode`, `CostCenterName`, `IsActive` (tidak menyaring; nonaktif diterima), `IsDelete` | `HumanResource/MasterData/Organization/Models/MstCostCenter.cs` |
| `MstLegalEntity` | Sudah ada (HR) | `Id`, `LegalEntityName` (teks log) | `HumanResource/MasterData/Organization/Models/MstLegalEntity.cs` |

### 31.2 Kolom yang dibaca aturan penjagaan

| Aturan | Tabel | Kolom | Keterangan |
|---|---|---|---|
| `VAL-BGT-18` | `AccCostAllocationSetting` | `LegalEntityId`, `AllocationOutAccountId`, `AllocationInAccountId`, `IsDelete` | Dua akun alokasi badan hukum anggaran itu |
| `VAL-BGT-18` | `AccBudget` | `Id`, `LegalEntityId`, `FiscalYear`, `BudgetStatus`, `SourceBudgetId`, `IsDelete` | Versi acuan, cara `VAL-BGT-10` |
| `VAL-BGT-18` | `AccBudgetLine` (versi acuan) | `BudgetId`, `AccountId`, `CostCenterId`, `IsDelete` | Penentu baris warisan (pasangan akun × unit) |
| `VAL-BGT-18` | `AccAccountingPeriod` | `LegalEntityId`, `FiscalYear`, `PeriodMonth`, `PeriodStatus` (selain `Open` = bulan sudah tidak Terbuka), `IsDelete` | `AmbilBulanTerkunciAsync` yang ada |
| `VAL-ALC-14` | `AccBudgetLine` | `AccountId`, `BudgetId`, `IsDelete` | Akun yang pernah dianggarkan |
| `VAL-ALC-14` | `AccBudget` | `Id`, `IsDelete` (status apa pun) | Anggaran yang dihapus tidak dihitung |

Pemeriksaan `VAL-ALC-14` atas `AccBudgetLine.AccountId` memakai index `AccountId` yang sudah ada (bagian 23); tidak
dibutuhkan index baru.

### 31.3 Nilai yang dihitung, tidak disimpan

| Nilai | Sumber | Sensitif |
|---|---|:---:|
| Anggaran bulan, kumulatif, setahun per akun | Baris versi anggaran Disetujui akun Beban selain akun alokasi, bertanda `NilaiBertanda`, disaring unit bila dipilih | Tidak — angka anggaran internal, tetapi **tidak** masuk log |
| Realisasi bulan dan kumulatif per akun | Baris jurnal `Posted` tanpa `JT` dan pembaliknya, akun Beban selain akun alokasi, disaring unit bila dipilih | Tidak — tidak masuk log |
| Selisih, persen terpakai, tanda, sisa anggaran | Rumus `02-backend-architecture.md` bagian 36.6 | Tidak — tidak masuk log |
| Versi anggaran berlaku | `AccBudget` Disetujui | Tidak — masuk teks log (nomor versi saja) |
| Unit terpilih | `MstCostCenter` | Tidak — kode unit masuk teks log |
