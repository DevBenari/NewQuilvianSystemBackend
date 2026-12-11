# Kontrak & Pelaksanaan — Kamus Data

| Field | Nilai |
| --- | --- |
| Sub-modul | `kontrak-pelaksanaan` (`PBJ-KP`), status **`approved`** (`PBJ-DEC-140`, 3 Desember 2026) |
| Masukan | `02-backend-architecture.md` (approved); `PBJ-DEC-109`..`131` |
| Schema | `public`; nama tabel tunggal PascalCase sama dengan nama class |

Seluruh tabel mewarisi `IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`,
`DeleteBy`, `CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`). Kolom itu tidak diulang di bawah. Hapus = penandaan
`IsDelete`; index unik selalu terfilter `"IsDelete" = false`. Semua relasi `DeleteBehavior.Restrict`. Semua angka uang
`numeric(18,2)` **termasuk PPN** (`PBJ-DEC-084`). Kolom **Bawaan** diisi aplikasi, bukan default basis data. Nama index dan
CHECK eksplisit, ≤ 63 karakter.

Penanda **Sensitif**: `S` = nilai/harga (tertutup tanpa `ProcurementContract : ReadPrice`, `PBJ-DEC-131`; tidak masuk payload
log); `—` = tidak sensitif.

## 1. Status dan kepemilikan tabel

| Tabel | Status | Pemilik |
| --- | --- | --- |
| `MstProcurementContractTypeRule` | Baru | `kontrak-pelaksanaan` |
| `PrcContract`, `PrcContractUnit`, `PrcContractItem`, `PrcContractStage`, `PrcContractStageItem`, `PrcContractScheduleChange`, `PrcContractTerm`, `PrcContractAddendum`, `PrcContractAddendumItem`, `PrcContractIssue` | Baru | `kontrak-pelaksanaan` |
| `PrcInspection`, `PrcInspectionItem`, `PrcBast`, `PrcNonConformance` | Baru | `kontrak-pelaksanaan` |
| `PrcPackage`, `PrcPackageItem`, `PrcPackageAward` | Sudah ada | `pemilihan-penyedia` |
| `MstProcurementMethod` | Sudah ada | `pemilihan-penyedia` |
| `MstSupplier` | Sudah ada | Administrator Master Data |
| `MstProcurementItem`, `MstDepartment` | Sudah ada | `perencanaan-permintaan` / HR Organisasi |
| `PrcAttachment`, `PrcDocumentHistory`, `PrcBudgetCommitment` | Sudah ada | `perencanaan-permintaan` |

## 2. Master

### `MstProcurementContractTypeRule`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `RuleCode` | `varchar(30)` | Ya | — | Unik | huruf besar, angka, `_` | — |
| `RuleName` | `varchar(150)` | Ya | — | — | — | — |
| `ContractType` | `varchar(20)` | Ya | — | index | `SPK`/`CONTRACT` (CHECK) | — |
| `MethodId` | `uuid` | Tidak | — | FK `MstProcurementMethod` | kosong = berlaku untuk semua metode | — |
| `MinContractValue` | `numeric(18,2)` | Tidak | — | — | ≥ 0; batas bawah **eksklusif** | — |
| `MaxContractValue` | `numeric(18,2)` | Tidak | — | — | > 0; batas atas **inklusif**; `Min < Max` bila keduanya terisi (CHECK) | — |
| `IsSample` | `bool` | Ya | `false` | — | `true` hanya dari seeder contoh | — |
| `Description` | `varchar(500)` | Tidak | — | — | — | — |
| `IsActive` | `bool` | Ya | `true` | — | Aturan aktif dengan `MethodId` sama tidak tumpang tindih (409) | — |

**Resolusi aturan.** Untuk paket bernilai *v* dengan metode *m*: aturan aktif ber-`MethodId = m` yang rentangnya mencakup *v*
dipakai lebih dulu; bila tidak ada, aturan aktif tanpa metode. Tidak ada yang cocok → 422 `PBJ-VAL-163`. **Contoh:** nilai
Rp 41.250.000, tanpa aturan khusus metode → `SPK_CONTOH` (≤ Rp 50 juta) → SPK.

## 3. Kontrak

### `PrcContract`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractNumber` | `varchar(20)` | Tidak | — | Unik bila terisi | `KTR-…`/`SPK-…`, saat pengajuan pertama | — |
| `ContractType` | `varchar(20)` | Ya | dari aturan | — | `SPK`/`CONTRACT` (CHECK); salinan saat dibuat | — |
| `ContractTypeRuleId` | `uuid` | Tidak | — | FK `MstProcurementContractTypeRule` | aturan yang dipakai | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`; **Unik bila `Status <> 'REJECTED'`** (`IX_PrcContract_LivePerPackage`) | paket `ORDERED` (`PBJ-DEC-111`) | — |
| `AwardId` | `uuid` | Ya | — | FK `PrcPackageAward` | penetapan `APPROVED` paket itu | — |
| `SupplierId` | `uuid` | Ya | — | FK `MstSupplier` | = vendor penetapan | — |
| `PurchaseOrderNumber` | `varchar(50)` | Ya | dari paket | — | salinan nomor PO BLM | — |
| `ProcurementTypeCode` | `varchar(30)` | Ya | dari paket | — | `SERVICE` = jalur jasa; lainnya jalur barang (`PBJ-DEC-024`) | — |
| `FiscalYear` | `int` | Ya | dari paket | index | — | — |
| `DocumentNumber` | `varchar(100)` | Tidak | — | — | nomor dokumen fisik; wajib saat diajukan | — |
| `SignedDate` | `date` | Tidak | — | — | wajib saat diajukan | — |
| `StartDate`, `EndDate` | `date` | Ya | — | — | `StartDate ≤ EndDate` (CHECK) | — |
| `OriginalValue` | `numeric(18,2)` | Ya | = nilai penetapan | — | = `PrcPackageAward.AwardTotal` (`PBJ-DEC-115`) | S |
| `CurrentValue` | `numeric(18,2)` | Ya | = `OriginalValue` | — | = Σ `PrcContractItem.CurrentAmount` | S |
| `HospitalSignatoryName`, `HospitalSignatoryPosition` | `varchar(150)` | Tidak | — | — | wajib saat diajukan | — |
| `VendorSignatoryName`, `VendorSignatoryPosition` | `varchar(150)` | Tidak | — | — | wajib saat diajukan | — |
| `TermsSummary` | `varchar(2000)` | Tidak | — | — | ringkasan ketentuan (`PBJ-DEC-128`) | — |
| `Status` | `varchar(40)` | Ya | `DRAFT` | index | `state-transition-matrix.md` bagian 1 (CHECK) | — |
| `WorkflowInstanceId` | `uuid` | Tidak | — | index | persetujuan kontrak | — |
| `SubmissionCount` | `int` | Ya | `0` | — | ≥ 0 | — |
| `SubmittedAt`, `ApprovedAt` | `timestamptz` | Tidak | — | — | — | — |
| `CompletionWorkflowInstanceId` | `uuid` | Tidak | — | — | pengecualian NCR kritis | — |
| `CompletionReason` | `varchar(500)` | Tidak | — | — | wajib saat penyelesaian | — |
| `CompletedAt` | `timestamptz` | Tidak | — | — | — | — |
| `TerminationWorkflowInstanceId` | `uuid` | Tidak | — | — | — | — |
| `TerminationReason` | `varchar(500)` | Tidak | — | — | teks terisi bila `TERMINATION_PENDING_APPROVAL`/`TERMINATED` (CHECK) | — |
| `TerminatedAt` | `timestamptz` | Tidak | — | — | — | — |
| `RecordedByUserId` | `uuid` | Ya | pembuat | index | pencatat kontrak; pemeriksa harus berbeda (`PBJ-DEC-122`) | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcContractUnit`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; Unik (`ContractId`, `DepartmentId`) | — | — |
| `DepartmentId` | `uuid` | Ya | — | index, tanpa FK fisik | salinan unit sumber baris PR paket | — |

### `PrcContractItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; Unik (`ContractId`, `PackageItemId`) | — | — |
| `PackageItemId` | `uuid` | Ya | — | FK `PrcPackageItem` | barang paket yang sama | — |
| `ItemId` | `uuid` | Ya | — | FK `MstProcurementItem` | — | — |
| `Specification` | `varchar(2000)` | Tidak | dari paket | — | salinan | — |
| `OriginalQuantity` | `numeric(18,3)` | Ya | dari paket | — | > 0 (CHECK) | — |
| `CurrentQuantity` | `numeric(18,3)` | Ya | = awal | — | ≥ 0 (CHECK); ≥ kuantitas sudah ber-BAST | — |
| `UnitPrice` | `numeric(18,2)` | Ya | harga akhir penawaran terpilih | — | > 0 (CHECK) | S |
| `CurrentAmount` | `numeric(18,2)` | Ya | — | — | awal = `LineAmount` penawaran; sesudah addendum = round(kuantitas × harga, 2) | S |

### `PrcContractStage`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; Unik (`ContractId`, `StageNo`) | — | — |
| `StageNo` | `int` | Ya | berikutnya | — | ≥ 1 (CHECK) | — |
| `PromisedDate` | `date` | Ya | — | — | antara `StartDate` dan `EndDate` | — |
| `Description` | `varchar(1000)` | Tidak | — | — | wajib untuk jasa | — |
| `StageValue` | `numeric(18,2)` | Tidak | — | — | wajib untuk jasa; Σ = `CurrentValue` | S |
| `ProgressPercent` | `numeric(5,2)` | Tidak | — | — | 0–100 (CHECK); jasa saja (disetujui `PBJ-DEC-136`) | — |
| `ProgressUpdatedAt` | `timestamptz` | Tidak | — | — | — | — |

Status tahap (Belum, Sebagian, Diserahterimakan) dan keterlambatan **dihitung**, tidak disimpan: terlambat bila tanggal BAST
yang menyelesaikan tahap > `PromisedDate`, atau hari ini > `PromisedDate` dan tahap belum diserahterimakan (`PBJ-DEC-119`).

### `PrcContractStageItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `StageId` | `uuid` | Ya | — | FK `PrcContractStage`; Unik (`StageId`, `ContractItemId`) | — | — |
| `ContractItemId` | `uuid` | Ya | — | FK `PrcContractItem` | — | — |
| `Quantity` | `numeric(18,3)` | Ya | — | — | > 0 (CHECK); Σ per barang = `CurrentQuantity` | — |

### `PrcContractScheduleChange`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `StageId` | `uuid` | Ya | — | FK `PrcContractStage`, index | — | — |
| `OldPromisedDate`, `NewPromisedDate` | `date` | Ya | — | — | berbeda | — |
| `Source` | `varchar(20)` | Ya | — | — | `MANUAL`/`ADDENDUM` (CHECK) | — |
| `AddendumId` | `uuid` | Tidak | — | FK `PrcContractAddendum` | terisi bila `ADDENDUM` | — |
| `Reason` | `varchar(500)` | Ya | — | — | teks terisi (CHECK); `MANUAL` tidak melewati `EndDate` | — |
| `ChangedByUserId` | `uuid` | Ya | — | — | — | — |

### `PrcContractTerm`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; Unik (`ContractId`, `TermNo`) | — | — |
| `TermNo` | `int` | Ya | berikutnya | — | ≥ 1 (CHECK) | — |
| `PlannedDate` | `date` | Ya | — | — | — | — |
| `Amount` | `numeric(18,2)` | Ya | — | — | > 0 (CHECK); Σ termin bukan `NOT_APPLICABLE` = `CurrentValue` (`PBJ-DEC-012`) | S |
| `ConditionType` | `varchar(20)` | Ya | — | — | `BAST_COUNT`/`DATE` (CHECK) | — |
| `ConditionBastCount` | `int` | Tidak | — | — | wajib bila `BAST_COUNT`, ≥ 1 (CHECK) | — |
| `Status` | `varchar(20)` | Ya | `PLANNED` | — | `PLANNED`/`CONDITION_MET`/`NOT_APPLICABLE` (CHECK) | — |
| `ConditionMetAt` | `timestamptz` | Tidak | — | — | — | — |

Status bayar **tidak disimpan**; dibaca dari Finance bila nomor PO tercocokkan, selain itu "Belum tersedia" (`PBJ-DEC-118`).

### `PrcContractAddendum`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; **Unik bila `Status` `DRAFT`/`PENDING_APPROVAL`/`RETURNED`** (`IX_PrcContractAddendum_OpenPerContract`) | kontrak `ACTIVE` | — |
| `AddendumNumber` | `varchar(20)` | Tidak | — | Unik bila terisi | `ADD-…` saat pengajuan pertama | — |
| `ChangesValue`, `ChangesTime`, `ChangesScope` | `bool` | Ya | `false` | — | sekurang-kurangnya satu `true` (CHECK) | — |
| `Reason` | `varchar(1000)` | Ya | — | — | teks terisi (CHECK) | — |
| `NewEndDate` | `date` | Tidak | — | — | wajib bila `ChangesTime` | — |
| `ProposedValue` | `numeric(18,2)` | Ya | — | — | = Σ kuantitas baru × harga baru | S |
| `ProposedStagesJson` | `jsonb` | Ya | — | — | tahap usulan (bentuk sama dengan `PrcContractStage` + barang) | S (nilai tahap) |
| `ProposedTermsJson` | `jsonb` | Ya | — | — | termin usulan; Σ = `ProposedValue` | S |
| `IsOverBudget` | `bool` | Ya | `false` | — | dihitung saat diajukan (`PBJ-DEC-116`) | — |
| `Status` | `varchar(20)` | Ya | `DRAFT` | index | bagian 2 `state-transition-matrix.md` (CHECK) | — |
| `WorkflowInstanceId` | `uuid` | Tidak | — | index | — | — |
| `SubmissionCount` | `int` | Ya | `0` | — | ≥ 0 | — |
| `SubmittedAt`, `ApprovedAt` | `timestamptz` | Tidak | — | — | — | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcContractAddendumItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `AddendumId` | `uuid` | Ya | — | FK `PrcContractAddendum`; Unik (`AddendumId`, `ContractItemId`) | — | — |
| `ContractItemId` | `uuid` | Ya | — | FK `PrcContractItem` | barang kontrak yang ada (`D-KP-02`) | — |
| `NewQuantity` | `numeric(18,3)` | Ya | — | — | ≥ 0 (CHECK); ≥ kuantitas sudah ber-BAST (`PBJ-VAL-170`) | — |
| `NewUnitPrice` | `numeric(18,2)` | Ya | — | — | > 0 (CHECK) | S |

### `PrcContractIssue`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`, index | — | — |
| `IssueDate` | `date` | Ya | — | — | — | — |
| `Description` | `varchar(1000)` | Ya | — | — | — | — |
| `FollowUp` | `varchar(1000)` | Tidak | — | — | wajib saat `RESOLVED` | — |
| `Status` | `varchar(20)` | Ya | `OPEN` | — | `OPEN`/`RESOLVED` (CHECK) | — |
| `ResolvedAt` | `timestamptz` | Tidak | — | — | — | — |
| `RecordedByUserId` | `uuid` | Ya | pencatat | — | — | — |

## 4. Pemeriksaan, BAST, NCR

### `PrcInspection`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `InspectionNumber` | `varchar(20)` | Ya | `PMR-…` | Unik | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`, index | kontrak `ACTIVE` | — |
| `PackageId` | `uuid` | Ya | dari kontrak | FK `PrcPackage` | salinan untuk keunikan GR | — |
| `StageId` | `uuid` | Tidak | — | FK `PrcContractStage` | wajib untuk jasa | — |
| `InspectionType` | `varchar(20)` | Ya | dari kontrak | — | `GOODS`/`SERVICE` (CHECK) | — |
| `GoodsReceiptNumber` | `varchar(50)` | Tidak | — | **Unik (`PackageId`, `GoodsReceiptNumber`) bila `RECORDED`** (`IX_PrcInspection_GoodsReceiptPerPackage`) | wajib untuk `GOODS` (`PBJ-DEC-113`); tanpa FK ke Finance | — |
| `ServiceResult` | `varchar(30)` | Tidak | — | — | wajib untuk `SERVICE`: `ACCEPTED`/`ACCEPTED_WITH_NOTES`/`REJECTED` (CHECK) | — |
| `InspectedAt` | `date` | Ya | — | — | ≤ hari ini | — |
| `InspectorUserId` | `uuid` | Ya | pengguna login | index | ≠ `PrcContract.RecordedByUserId` (`PBJ-DEC-122`) | — |
| `Notes` | `varchar(1000)` | Tidak | — | — | — | — |
| `Status` | `varchar(20)` | Ya | `RECORDED` | — | `RECORDED`/`CANCELLED` (CHECK) | — |
| `CancelReason` | `varchar(500)` | Tidak | — | — | teks terisi bila `CANCELLED` (CHECK) | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcInspectionItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `InspectionId` | `uuid` | Ya | — | FK `PrcInspection`; Unik (`InspectionId`, `ContractItemId`) | — | — |
| `ContractItemId` | `uuid` | Ya | — | FK `PrcContractItem` | — | — |
| `ReceivedQuantity` | `numeric(18,3)` | Ya | — | — | > 0 (CHECK) | — |
| `AcceptedQuantity`, `RejectedQuantity` | `numeric(18,3)` | Ya | — | — | ≥ 0; diterima + ditolak = dikirim (CHECK); Σ diterima berlaku ≤ `CurrentQuantity` | — |

### `PrcBast`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `InspectionId` | `uuid` | Ya | — | FK `PrcInspection`; Unik | ada barang/pekerjaan diterima (`D-KP-03`) | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`; Unik (`ContractId`, `BastSequence`) | — | — |
| `BastNumber` | `varchar(20)` | Ya | `BAST-…` | Unik | — | — |
| `BastSequence` | `int` | Ya | urutan berikutnya per kontrak | — | ≥ 1 (CHECK); tidak dipakai ulang | — |
| `BastDate` | `date` | Ya | — | — | ≥ tanggal pemeriksaan | — |
| `ReceiverName` | `varchar(150)` | Ya | — | — | penerima dari unit pemakai (`PBJ-DEC-122`) | — |
| `ReceiverDepartmentId` | `uuid` | Ya | — | tanpa FK fisik | salah satu `PrcContractUnit` | — |
| `ProcurementOfficerName` | `varchar(150)` | Ya | — | — | petugas Pengadaan | — |
| `Status` | `varchar(20)` | Ya | `RECORDED` | — | ikut status pemeriksaan (CHECK) | — |

### `PrcNonConformance`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `NcrNumber` | `varchar(20)` | Ya | `NCR-…` | Unik | — | — |
| `ContractId` | `uuid` | Ya | — | FK `PrcContract`, index | — | — |
| `InspectionId` | `uuid` | Ya | — | FK `PrcInspection` | pemeriksaan `RECORDED` | — |
| `ContractItemId` | `uuid` | Tidak | — | FK `PrcContractItem` | barang yang bermasalah (barang) | — |
| `Severity` | `varchar(20)` | Ya | — | index | `CRITICAL`/`MINOR` (CHECK) | — |
| `Description` | `varchar(1000)` | Ya | — | — | — | — |
| `Quantity` | `numeric(18,3)` | Tidak | — | — | > 0 bila terisi | — |
| `FollowUpType` | `varchar(30)` | Ya | — | — | `RETURN_REPLACE`/`REPAIR`/`ACCEPT_WITH_NOTE` (CHECK) | — |
| `Status` | `varchar(20)` | Ya | `OPEN` | index | `OPEN`/`CLOSED` (CHECK) | — |
| `ClosingNote` | `varchar(1000)` | Tidak | — | — | teks terisi bila `CLOSED` (CHECK) | — |
| `ClosedAt` | `timestamptz` | Tidak | — | — | — | — |
| `ClosedByUserId` | `uuid` | Tidak | — | — | pemegang `ProcurementNonConformance : Close` | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

## 5. Tabel sudah ada yang dirujuk (kolom kunci)

| Tabel | Kolom kunci yang dipakai | Model |
| --- | --- | --- |
| `PrcPackage` | `Id`, `PackageNumber`, `Status` (`ORDERED`), `PurchaseOrderNumber`, `ProcurementTypeId`, `FiscalYear`, `MethodId` | `Areas/Corporate/ProcurementManagement/Sourcing/Models/PrcPackage.cs` |
| `PrcPackageItem` | `Id`, `ItemId`, `Quantity`, `Specification` | `.../Sourcing/Models/PrcPackageItem.cs` |
| `PrcPackageAward` | `Id`, `Status` (`APPROVED`), `QuotationId`, `SupplierId`, `AwardTotal` | `.../Sourcing/Models/PrcPackageAward.cs` |
| `PrcBudgetCommitment` | `SourceDocumentType = PBJ_PACKAGE_AWARD`, `SourceDocumentId = AwardId`, `Amount` (diubah lewat service, `PBJ-DEC-117`, `126`) | `.../Planning/Models/PrcBudgetCommitment.cs` |
| `PrcAttachment` | `DocumentType` (bagian 6), `AttachmentCategory` | `.../Common/Models/PrcAttachment.cs` |

## 6. Jenis dokumen pada tabel bersama

| `DocumentType` | Dipakai di | Kategori lampiran |
| --- | --- | --- |
| `PBJ_CONTRACT` | `PrcAttachment`, `PrcDocumentHistory`, `Wfl` | `KONTRAK` (S), `JAMINAN` (S), `LAINNYA` |
| `PBJ_CONTRACT_ADDENDUM` | `PrcAttachment`, `PrcDocumentHistory`, `Wfl` | `ADDENDUM` (S), `LAINNYA` |
| `PBJ_CONTRACT_TERMINATION`, `PBJ_CONTRACT_COMPLETION` | `Wfl`, `PrcDocumentHistory` | — |
| `PBJ_INSPECTION` | `PrcAttachment`, `PrcDocumentHistory` | `BAST` (dokumen BAST bertanda tangan), `FOTO`, `LAINNYA` |
| `PBJ_NCR` | `PrcAttachment`, `PrcDocumentHistory` | `FOTO`, `LAINNYA` |

## 7. Index unik parsial dan CHECK utama

| Tabel | Nama | Aturan |
| --- | --- | --- |
| `PrcContract` | `IX_PrcContract_LivePerPackage` | `PackageId` unik bila `Status <> 'REJECTED'` |
| `PrcContract` | `IX_PrcContract_ContractNumber` | `ContractNumber` unik bila terisi |
| `PrcContractAddendum` | `IX_PrcContractAddendum_OpenPerContract` | `ContractId` unik bila `Status IN ('DRAFT','PENDING_APPROVAL','RETURNED')` |
| `PrcInspection` | `IX_PrcInspection_GoodsReceiptPerPackage` | (`PackageId`, `GoodsReceiptNumber`) unik bila `Status = 'RECORDED'` dan GR terisi |
| `PrcBast` | `IX_PrcBast_ContractSequence` | (`ContractId`, `BastSequence`) unik |
| `MstProcurementContractTypeRule` | `CK_MstProcurementContractTypeRule_ValueRange` | `Min` kosong, `Max` kosong, atau `Min < Max` |
| `PrcContract` | `CK_PrcContract_Status`, `CK_PrcContract_Dates`, `CK_PrcContract_TerminationReason` | Daftar status; `StartDate ≤ EndDate`; alasan pemutusan |
| `PrcContractTerm` | `CK_PrcContractTerm_Condition` | `DATE`, atau `BAST_COUNT` dengan `ConditionBastCount ≥ 1` |
| `PrcInspectionItem` | `CK_PrcInspectionItem_Quantities` | diterima + ditolak = dikirim; semuanya ≥ 0; dikirim > 0 |
| `PrcNonConformance` | `CK_PrcNonConformance_ClosingNote` | `Status <> 'CLOSED'` atau catatan terisi |
