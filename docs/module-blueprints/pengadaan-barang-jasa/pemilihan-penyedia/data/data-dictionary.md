# Pemilihan Penyedia — Kamus Data

| Field | Nilai |
| --- | --- |
| Sub-modul | `pemilihan-penyedia` (`PBJ-PS`), status `approved` (`PBJ-DEC-095`, 2026-11-26) |
| Masukan | `02-backend-architecture.md` (approved); `PBJ-DEC-066`..`085`; `PBJ-ASM-005`..`009` |
| Schema | `public`; nama tabel tunggal PascalCase sama dengan nama class |
| Amandemen | 3 Desember 2026 — penyelarasan dengan skema as-built (laporan kesiapan `G-13`). Status `approved` (`PBJ-DEC-108`, Pengguna sesi, 2026-12-03). Tanpa tabel, kolom, migration, atau perilaku baru: yang berubah hanya dokumentasi agar sama dengan migration `20261126043027_AddProcurementSourcingMasterData`, `20261126080005_AddProcurementPurchaseRequestLinePackage`, `20261126091428_AddProcurementSourcing` (backend `b6e8a7af`). Ringkasan selisih di bagian 9.4 |

Seluruh tabel mewarisi `IdentityModel` (`CreateDateTime`, `CreateBy`, `UpdateDateTime`, `UpdateBy`, `DeleteDateTime`,
`DeleteBy`, `CancelDateTime`, `CancelBy`, `IsCancel`, `IsDelete`). Kolom itu tidak diulang di bawah. Hapus = penandaan
`IsDelete`; index unik di bawah selalu berlaku untuk baris `IsDelete = false`. Semua relasi `DeleteBehavior.Restrict`
kecuali ditulis lain. Semua angka uang `numeric(18,2)` **termasuk PPN** kecuali nama kolomnya `...BeforeTax` (`PBJ-DEC-084`).
Kolom **Bawaan** adalah nilai yang diisi aplikasi (model atau service), **bukan** default basis data. Index unik, CHECK, dan
kolom kunci tanpa FK fisik dirinci di bagian 9.

Penanda **Sensitif**: `S` = harga/HPS (tertutup bagi evaluator, `PBJ-DEC-079`, tidak masuk payload log); `—` = tidak sensitif.

## 1. Status dan kepemilikan tabel

| Tabel | Status | Pemilik |
| --- | --- | --- |
| `MstProcurementMethod` | Baru | `pemilihan-penyedia` |
| `MstProcurementPackageDocumentType` | Baru | `pemilihan-penyedia` |
| `MstProcurementPackageDocumentRequirement` | Baru | `pemilihan-penyedia` |
| `PrcPackage`, `PrcPackageItem`, `PrcPackageItemSource`, `PrcPackageChecklistItem`, `PrcPackageEvaluator` | Baru | `pemilihan-penyedia` |
| `PrcRfq`, `PrcRfqInvitation`, `PrcQuotation`, `PrcQuotationLine` | Baru | `pemilihan-penyedia` |
| `PrcTechnicalCriterion`, `PrcTechnicalEvaluationResult`, `PrcNegotiation`, `PrcNegotiationLine` | Baru | `pemilihan-penyedia` |
| `PrcPackageAward` | Baru | `pemilihan-penyedia` |
| `PrcPurchaseRequestLine` | **Diperbarui** | `perencanaan-permintaan` (ditulis hanya lewat service pemilik) |
| `PrcPurchaseRequest`, `PrcPackagePlan`, `PrcBudgetCommitment`, `MstProcurementItem`, `MstProcurementType`, `MstSupplier`, `PrcAttachment`, `PrcDocumentHistory` | Sudah ada | Lihat bagian 6 |

## 2. Master

### `MstProcurementMethod`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `MethodCode` | `varchar(30)` | Ya | — | Unik | huruf besar, angka, `_`; contoh seeder `PENUNJUKAN_LANGSUNG_CONTOH` | — |
| `MethodName` | `varchar(150)` | Ya | — | — | — | — |
| `MinHpsAmount` | `numeric(18,2)` | Tidak | — | — | ≥ 0; < `MaxHpsAmount` bila keduanya terisi; batas **bawah eksklusif** (`Min < HPS`) | — |
| `MaxHpsAmount` | `numeric(18,2)` | Tidak | — | — | > 0; batas **atas inklusif** (`HPS ≤ Max`); dibulatkan 2 desimal | — |
| `MinimumQuotationCount` | `int` | Ya | `1` | — | 1–10 | — |
| `RequiresTechnicalEvaluation` | `bool` | Ya | `false` | — | — | — |
| `IsSample` | `bool` | Ya | `false` | — | `true` hanya dari seeder contoh (`PBJ-DEC-069`) | — |
| `Description` | `varchar(500)` | Tidak | — | — | — | — |
| `IsActive` | `bool` | Ya | `true` | — | Rentang metode aktif tidak tumpang tindih (`PBJ-DEC-095`) | — |

Tidak ada kolom `SortOrder`: urutan tampil = `MinHpsAmount`, lalu `MethodName` (bagian 9.4 no. 1). **Contoh:** "Penunjukan Langsung (contoh)" `Max` Rp 50.000.000 mencakup HPS tepat Rp 50.000.000; "Pembandingan Penawaran (contoh)" `Min` Rp 50.000.000 baru berlaku untuk HPS di atasnya, sehingga kedua rentang tidak tumpang tindih.

### `MstProcurementPackageDocumentType`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `DocumentTypeCode` | `varchar(30)` | Ya | — | Unik | dipakai sebagai `PrcAttachment.AttachmentCategory` | — |
| `DocumentTypeName` | `varchar(150)` | Ya | — | — | — | — |
| `Stage` | `varchar(20)` | Ya | `PREPARATION` | — | `PREPARATION`/`QUOTATION`/`NEGOTIATION` | — |
| `IsPriceSensitive` | `bool` | Ya | `false` | — | — | — |
| `IsActive` | `bool` | Ya | `true` | — | — | — |

### `MstProcurementPackageDocumentRequirement`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `DocumentTypeId` | `uuid` | Ya | — | FK `MstProcurementPackageDocumentType`; unik bersama `MethodId` atau `ProcurementTypeId` (dua index parsial, bagian 9.1) | aktif | — |
| `MethodId` | `uuid` | Tidak | — | FK `MstProcurementMethod` | tepat satu dari `MethodId`/`ProcurementTypeId` terisi (CHECK) | — |
| `ProcurementTypeId` | `uuid` | Tidak | — | FK `MstProcurementType` | idem | — |
| `IsActive` | `bool` | Ya | `true` | — | — | — |

## 3. Paket

### `PrcPackage`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageNumber` | `varchar(20)` | Tidak | — | Unik bila terisi | dialokasikan saat persiapan pertama diajukan | — |
| `Title` | `varchar(200)` | Ya | — | — | — | — |
| `ProcurementTypeId` | `uuid` | Ya | — | FK `MstProcurementType`, index | sama untuk semua item (`PBJ-DEC-090`) | — |
| `FiscalYear` | `int` | Ya | — | index | sama untuk semua sumber (`PBJ-DEC-091`) | — |
| `PackagePlanId` | `uuid` | Tidak | — | FK `PrcPackagePlan` | rujukan saja (`PBJ-DEC-082`) | — |
| `SplitFromPackageId` | `uuid` | Tidak | — | FK `PrcPackage` | terisi pada paket hasil pecah | — |
| `Status` | `varchar(40)` | Ya | `DRAFT` | index | `state-transition-matrix.md` bagian 1 | — |
| `MethodId` | `uuid` | Tidak | — | FK `MstProcurementMethod` | wajib saat persiapan diajukan | — |
| `MethodCode`, `MethodName` | `varchar(30)`, `varchar(150)` | Tidak | — | — | salinan saat dipilih | — |
| `MethodMinHpsAmount`, `MethodMaxHpsAmount` | `numeric(18,2)` | Tidak | — | — | salinan | — |
| `MethodMinimumQuotationCount` | `int` | Tidak | — | — | salinan | — |
| `MethodRequiresTechnicalEvaluation` | `bool` | Ya | `false` | — | salinan | — |
| `IsMethodOutOfRange` | `bool` | Ya | `false` | — | dihitung server | — |
| `MethodDeviationReason` | `varchar(500)` | Tidak | — | — | wajib bila `IsMethodOutOfRange` | — |
| `HpsTotal` | `numeric(18,2)` | Ya | `0` | — | = Σ `PrcPackageItem.HpsAmount` | S |
| `ApprovedHpsTotal` | `numeric(18,2)` | Tidak | — | — | terkunci saat persiapan disetujui | S |
| `PreparationWorkflowInstanceId` | `uuid` | Tidak | — | index | — | — |
| `PreparationSubmissionCount` | `int` | Ya | `0` | — | — | — |
| `PreparationSubmittedAt`, `PreparationApprovedAt` | `timestamptz` | Tidak | — | — | — | — |
| `PicUserId` | `uuid` | Ya | pembuat | index | penanggung jawab paket | — |
| `PurchaseOrderNumber` | `varchar(50)` | Tidak | — | **Unik bila terisi** (`PBJ-DEC-011`) | hanya saat `AWARDED` | — |
| `PurchaseOrderRecordedAt` | `timestamptz` | Tidak | — | — | — | — |
| `PurchaseOrderRecordedByUserId` | `uuid` | Tidak | — | — | — | — |
| `CancelReason` | `varchar(500)` | Tidak | — | — | wajib saat batal/pecah tercatat di riwayat | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcPackageItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`, Unik (`PackageId`, `ItemId`) | satu baris per kode katalog | — |
| `LineNo` | `int` | Ya | — | — | — | — |
| `ItemId` | `uuid` | Ya | — | FK `MstProcurementItem` | — | — |
| `ItemCategoryId` | `uuid` | Ya | — | index | salinan kategori barang saat dibuat | — |
| `Specification` | `varchar(2000)` | Tidak | dari PR/katalog | — | — | — |
| `Quantity` | `numeric(18,3)` | Ya | — | — | = Σ sumber aktif | — |
| `HpsUnitPrice` | `numeric(18,2)` | Ya | rata-rata tertimbang kuantitas harga perkiraan baris PR | — | ≥ 0 (CHECK); > 0 saat diajukan | S |
| `HpsAmount` | `numeric(18,2)` | Ya | — | — | = round(`Quantity` × `HpsUnitPrice`, 2) | S |

### `PrcPackageItemSource`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageItemId` | `uuid` | Ya | — | FK `PrcPackageItem` | — | — |
| `PurchaseRequestLineId` | `uuid` | Ya | — | FK `PrcPurchaseRequestLine`; **Unik bila `IsReleased = false`** | satu baris PR di satu paket hidup (`PBJ-AC-026`) | — |
| `PurchaseRequestId` | `uuid` | Ya | — | FK `PrcPurchaseRequest`, index | — | — |
| `DepartmentId` | `uuid` | Ya | — | index | salinan PR, kunci garis pagu dan cakupan unit | — |
| `FundSourceId` | `uuid` | Ya | — | — | salinan PR | — |
| `Quantity` | `numeric(18,3)` | Ya | — | — | = `PurchaseQuantity` baris PR | — |
| `IsReleased` | `bool` | Ya | `false` | — | `true` saat paket batal/ditolak atau baris dilepas | — |
| `ReleasedAt` | `timestamptz` | Tidak | — | — | — | — |

### `PrcPackageChecklistItem`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`, Unik (`PackageId`, `DocumentTypeId`) | — | — |
| `DocumentTypeId` | `uuid` | Ya | — | FK `MstProcurementPackageDocumentType` | — | — |
| `DocumentTypeCode`, `DocumentTypeName` | `varchar(30)`, `varchar(150)` | Ya | — | — | salinan | — |
| `IsRequired` | `bool` | Ya | `true` | — | — | — |

### `PrcPackageEvaluator`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`, Unik (`PackageId`, `EvaluatorUserId`) bila aktif | — | — |
| `EvaluatorUserId` | `uuid` | Ya | — | index | pengguna aktif | — |
| `AssignedByUserId` | `uuid` | Ya | — | — | — | — |
| `IsActive` | `bool` | Ya | `true` | — | — | — |

## 4. RFQ, penawaran, evaluasi, negosiasi

### `PrcRfq`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`; **Unik bila `Status` `DRAFT`/`SENT`** | satu RFQ terbuka per paket | — |
| `RfqNumber` | `varchar(20)` | Tidak | — | Unik bila terisi | saat dikirim | — |
| `Status` | `varchar(20)` | Ya | `DRAFT` | index | — | — |
| `SentAt` | `timestamptz` | Tidak | — | — | — | — |
| `Deadline` | `timestamptz` | Ya | — | — | > waktu kirim | — |
| `ExtensionCount` | `int` | Ya | `0` | — | perpanjangan di riwayat | — |
| `ClosedAt` | `timestamptz` | Tidak | — | — | — | — |
| `FailureReason` | `varchar(500)` | Tidak | — | — | wajib saat `FAILED` | — |
| `InheritedFromRfqId` | `uuid` | Tidak | — | FK `PrcRfq` | paket hasil pecah | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcRfqInvitation`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `RfqId` | `uuid` | Ya | — | FK `PrcRfq`, Unik (`RfqId`, `SupplierId`) | — | — |
| `SupplierId` | `uuid` | Ya | — | FK `MstSupplier` | layak semua kategori paket saat diundang | — |
| `WasRestricted` | `bool` | Ya | `false` | — | — | — |
| `RestrictedReason` | `varchar(500)` | Tidak | — | — | wajib bila `WasRestricted` | — |

### `PrcQuotation`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `RfqId` | `uuid` | Ya | — | FK `PrcRfq` | RFQ `SENT` atau `CLOSED` | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`, index | — | — |
| `SupplierId` | `uuid` | Ya | — | FK `MstSupplier`; Unik (`RfqId`, `SupplierId`) untuk `RECORDED` | vendor diundang | — |
| `ReceivedAt` | `timestamptz` | Ya | — | — | ≤ sekarang + toleransi 2 menit; tanpa zona = WIB | — |
| `RecordedByUserId` | `uuid` | Ya | pencatat | index | `PBJ-DEC-074` | — |
| `IsLate` | `bool` | Ya | — | — | `ReceivedAt > Deadline` saat dicatat | — |
| `IsComplete` | `bool` | Ya | — | — | menawar semua item paket (`G-P02`, `PBJ-DEC-095`) | — |
| `TaxPercent` | `numeric(5,2)` | Ya | isian pencatat; kosong = dari `MstSupplier` bila kena pajak, selain itu `0` | — | 0–100 (CHECK) | — |
| `TotalBeforeTax`, `TaxAmount`, `TotalAmount` | `numeric(18,2)` | Ya | — | — | dihitung server | S |
| `Status` | `varchar(20)` | Ya | `RECORDED` | — | `RECORDED`/`VOID` | — |
| `VoidReason` | `varchar(500)` | Tidak | — | — | wajib saat `VOID` | — |
| `SourceQuotationId` | `uuid` | Tidak | — | FK `PrcQuotation` | salinan pada paket hasil pecah | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

### `PrcQuotationLine`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `QuotationId` | `uuid` | Ya | — | FK `PrcQuotation`, Unik (`QuotationId`, `PackageItemId`) | — | — |
| `PackageItemId` | `uuid` | Ya | — | FK `PrcPackageItem` | item paket yang sama | — |
| `OfferedUnitPriceBeforeTax` | `numeric(18,2)` | Ya | — | — | > 0 | S |
| `CurrentUnitPriceBeforeTax` | `numeric(18,2)` | Ya | = penawaran | — | ≤ nilai sebelumnya (`PBJ-ASM-005`) | S |
| `FinalUnitPrice` | `numeric(18,2)` | Ya | — | — | = round(terkini × (1 + PPN%), 2) | S |
| `LineAmount` | `numeric(18,2)` | Ya | — | — | = round(`FinalUnitPrice` × jumlah, 2) | S |
| `SourceQuotationLineId` | `uuid` | Tidak | — | FK `PrcQuotationLine` | jejak harga pada paket hasil pecah | — |

### `PrcTechnicalCriterion`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageItemId` | `uuid` | Ya | — | FK `PrcPackageItem`, index | — | — |
| `CriterionNo` | `int` | Ya | nomor berikutnya | Unik (`PackageItemId`, `CriterionNo`) | ≥ 1 (CHECK); nomor butir 1, 2, 3, …; maksimal 50 per barang | — |
| `CriterionText` | `varchar(500)` | Ya | — | — | — | — |

### `PrcTechnicalEvaluationResult`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `QuotationLineId` | `uuid` | Ya | — | FK `PrcQuotationLine`; Unik (`QuotationLineId`, `CriterionId`, `EvaluatorUserId`) | — | — |
| `CriterionId` | `uuid` | Ya | — | FK `PrcTechnicalCriterion` | kriteria item yang sama | — |
| `EvaluatorUserId` | `uuid` | Ya | — | index | evaluator aktif, ≠ `RecordedByUserId` penawaran | — |
| `Result` | `varchar(10)` | Ya | — | — | `PASS`/`FAIL` | — |
| `Reason` | `varchar(500)` | Tidak | — | — | wajib bila `FAIL` | — |
| `EvaluatedAt` | `timestamptz` | Ya | — | — | — | — |
| `SourceResultId` | `uuid` | Tidak | — | FK `PrcTechnicalEvaluationResult` | salinan pada paket hasil pecah | — |

Mengubah penilaian menyimpan baris baru dan menghapus lunak baris lama, sehingga siapa, kapan, dan alasannya tetap terbaca.

### `PrcNegotiation`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `QuotationId` | `uuid` | Ya | — | FK `PrcQuotation`, Unik (`QuotationId`, `RoundNo`) | penawaran sah dan *Lulus* | — |
| `RoundNo` | `int` | Ya | berikutnya | — | — | — |
| `NegotiatedAt` | `timestamptz` | Ya | — | — | — | — |
| `Participants` | `varchar(500)` | Ya | — | — | — | — |
| `Summary` | `varchar(2000)` | Ya | — | — | — | S |

### `PrcNegotiationLine`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `NegotiationId` | `uuid` | Ya | — | FK `PrcNegotiation`; Unik (`NegotiationId`, `QuotationLineId`) | — | — |
| `QuotationLineId` | `uuid` | Ya | — | FK `PrcQuotationLine` | — | — |
| `PreviousUnitPriceBeforeTax`, `NewUnitPriceBeforeTax` | `numeric(18,2)` | Ya | — | — | baru ≤ sebelumnya, > 0 | S |

## 5. Penetapan

### `PrcPackageAward`

| Kolom | Tipe | Wajib | Bawaan | Index/relasi | Validasi | Sensitif |
| --- | --- | --- | --- | --- | --- | --- |
| `Id` | `uuid` | Ya | baru | PK | — | — |
| `PackageId` | `uuid` | Ya | — | FK `PrcPackage`; **Unik bila status `PENDING_APPROVAL`/`RETURNED`/`APPROVED`** | satu penetapan hidup per paket | — |
| `QuotationId` | `uuid` | Ya | — | FK `PrcQuotation` | sah, lengkap, *Lulus* | — |
| `SupplierId` | `uuid` | Ya | — | FK `MstSupplier` | layak saat diajukan dan diterapkan | — |
| `Status` | `varchar(20)` | Ya | `PENDING_APPROVAL` | index | `state-transition-matrix.md` bagian 4 | — |
| `AwardTotal` | `numeric(18,2)` | Ya | — | — | = `PrcQuotation.TotalAmount` saat diajukan | S |
| `HpsTotalSnapshot` | `numeric(18,2)` | Ya | — | — | = `ApprovedHpsTotal` | S |
| `IsOverHps` | `bool` | Ya | — | — | `AwardTotal > HpsTotalSnapshot` | — |
| `OverHpsReason` | `varchar(500)` | Tidak | — | — | wajib bila `IsOverHps` | — |
| `IsLowest` | `bool` | Ya | — | — | dihitung server | — |
| `NonLowestReason` | `varchar(500)` | Tidak | — | — | wajib bila tidak terendah (`PBJ-DEC-085`) | — |
| `IsRestrictedVendor` | `bool` | Ya | — | — | — | — |
| `RestrictedReason` | `varchar(500)` | Tidak | — | — | wajib bila vendor Dibatasi | — |
| `RankingSnapshotJson` | `jsonb` | Ya | — | — | peringkat saat diajukan | S |
| `WorkflowInstanceId` | `uuid` | Tidak | — | index | — | — |
| `SubmissionCount` | `int` | Ya | `1` | — | — | — |
| `SubmittedAt`, `ApprovedAt`, `RevokedAt` | `timestamptz` | Tidak | — | — | — | — |
| `RevokeReason`, `NotAppliedReason` | `varchar(500)` | Tidak | — | — | — | — |
| `RowVersion` | `uuid` | Ya | baru | concurrency token | — | — |

## 6. Tabel sudah ada yang dirujuk (kolom kunci)

| Tabel | Kolom kunci yang dipakai | Model |
| --- | --- | --- |
| `PrcPurchaseRequestLine` **(Diperbarui)** | `Id`, `PurchaseRequestId`, `ItemId`, `PurchaseQuantity`, `EstimatedUnitPrice` (dibaca sebagai termasuk PPN, `PBJ-DEC-084`), `NeedPlanLineKey`; **baru:** `PackageId` `uuid NULL` (index, tanpa FK fisik), `PackagedAt` `timestamptz NULL` | `Areas/Corporate/ProcurementManagement/Request/Models/PrcPurchaseRequestLine.cs` |
| `PrcPurchaseRequest` | `Id`, `RequestNumber`, `DepartmentId`, `FiscalYear`, `FundSourceId`, `Status` (`APPROVED` → `CONVERTED_TO_PACKAGE`) | `.../Request/Models/PrcPurchaseRequest.cs` |
| `PrcPackagePlan`, `PrcPackagePlanLine` | `Id`, `NeedPlanLineKey`, `AllocatedQuantity` (rujukan "direncanakan vs dipaketkan") | `.../Planning/Models/` |
| `PrcBudgetCommitment` | `BudgetLineageKey`, `SourceDocumentType` (`PBJ_PACKAGE_AWARD`), `SourceDocumentId`, `IsActive` | `.../Planning/Models/PrcBudgetCommitment.cs` |
| `MstProcurementItem` | `Id`, `ItemCode`, `ItemName`, `ItemCategoryId`, `ProcurementTypeId` | `.../MasterData/Models/MstProcurementItem.cs` |
| `MstSupplier` | `Id`, `SupplierCode`, `IsActive`, penanda kena pajak dan `taxPercent` | `Areas/Administrator/MasterData/Models/MstSupplier.cs` |
| `PrcAttachment` | `DocumentType` (`PBJ_PACKAGE`, `PBJ_RFQ`), `DocumentId`, `AttachmentCategory` (= `DocumentTypeCode`) | `.../Common/Models/PrcAttachment.cs` |
| `PrcDocumentHistory` | `DocumentType`, `DocumentId`, aksi, alasan | `.../Common/Models/PrcDocumentHistory.cs` |

## 7. Jenis dokumen pada tabel bersama

| `DocumentType` / `ReferenceType` | Dipakai di | Keterangan |
| --- | --- | --- |
| `PBJ_PACKAGE` | `PrcAttachment`, `PrcDocumentHistory`, `Wfl` (persiapan) | Paket |
| `PBJ_RFQ` | `PrcAttachment`, `PrcDocumentHistory` | RFQ dan penawarannya |
| `PBJ_PACKAGE_AWARD` | `Wfl` (penetapan), `PrcBudgetCommitment.SourceDocumentType`, `PrcDocumentHistory` | Penetapan |

## 8. Skema DDL (dokumentasi bentuk)

> Bagian ini dokumentasi bentuk tabel, **bukan** skrip yang dijalankan. Skema sebenarnya dibuat migration EF Core dari file
> Configuration. Kolom `IdentityModel` tidak ditulis.

```sql
CREATE TABLE public."PrcPackage" (
  "Id" uuid PRIMARY KEY, "PackageNumber" varchar(20) NULL, "Title" varchar(200) NOT NULL,
  "ProcurementTypeId" uuid NOT NULL, "FiscalYear" int NOT NULL, "PackagePlanId" uuid NULL, "SplitFromPackageId" uuid NULL,
  "Status" varchar(40) NOT NULL, "MethodId" uuid NULL, "MethodCode" varchar(30) NULL, "MethodName" varchar(150) NULL,
  "MethodMinHpsAmount" numeric(18,2) NULL, "MethodMaxHpsAmount" numeric(18,2) NULL, "MethodMinimumQuotationCount" int NULL,
  "MethodRequiresTechnicalEvaluation" boolean NOT NULL, "IsMethodOutOfRange" boolean NOT NULL,
  "MethodDeviationReason" varchar(500) NULL, "HpsTotal" numeric(18,2) NOT NULL, "ApprovedHpsTotal" numeric(18,2) NULL,
  "PreparationWorkflowInstanceId" uuid NULL, "PreparationSubmissionCount" int NOT NULL,
  "PreparationSubmittedAt" timestamptz NULL, "PreparationApprovedAt" timestamptz NULL, "PicUserId" uuid NOT NULL,
  "PurchaseOrderNumber" varchar(50) NULL, "PurchaseOrderRecordedAt" timestamptz NULL,
  "PurchaseOrderRecordedByUserId" uuid NULL, "CancelReason" varchar(500) NULL, "RowVersion" uuid NOT NULL);
CREATE UNIQUE INDEX "IX_PrcPackage_PackageNumber" ON public."PrcPackage" ("PackageNumber")
  WHERE "PackageNumber" IS NOT NULL AND "IsDelete" = false;
CREATE UNIQUE INDEX "IX_PrcPackage_PurchaseOrderNumber" ON public."PrcPackage" ("PurchaseOrderNumber")
  WHERE "PurchaseOrderNumber" IS NOT NULL AND "IsDelete" = false;

CREATE TABLE public."PrcPackageItemSource" (
  "Id" uuid PRIMARY KEY, "PackageItemId" uuid NOT NULL REFERENCES public."PrcPackageItem" ("Id"),
  "PurchaseRequestLineId" uuid NOT NULL REFERENCES public."PrcPurchaseRequestLine" ("Id"),
  "PurchaseRequestId" uuid NOT NULL, "DepartmentId" uuid NOT NULL, "FundSourceId" uuid NOT NULL,
  "Quantity" numeric(18,3) NOT NULL, "IsReleased" boolean NOT NULL, "ReleasedAt" timestamptz NULL);
CREATE UNIQUE INDEX "IX_PrcPackageItemSource_LiveRequestLine" ON public."PrcPackageItemSource"
  ("PurchaseRequestLineId") WHERE "IsReleased" = false AND "IsDelete" = false;

CREATE UNIQUE INDEX "IX_PrcPackageAward_LivePerPackage" ON public."PrcPackageAward" ("PackageId")
  WHERE "Status" IN ('PENDING_APPROVAL','RETURNED','APPROVED') AND "IsDelete" = false;

ALTER TABLE public."PrcPurchaseRequestLine" ADD COLUMN "PackageId" uuid NULL, ADD COLUMN "PackagedAt" timestamptz NULL;
CREATE INDEX "IX_PrcPurchaseRequestLine_PackageId" ON public."PrcPurchaseRequestLine" ("PackageId");
```

Tabel lain mengikuti kolom pada bagian 2–5 dengan pola yang sama: PK `uuid`, FK `Restrict`, index unik terfilter
`"IsDelete" = false`. Nama index dan CHECK yang sebenarnya ada di bagian 9.

## 9. Batasan basis data as-built (amandemen 3 Desember 2026)

Sumber: migration `20261126043027_AddProcurementSourcingMasterData`, `20261126080005_AddProcurementPurchaseRequestLinePackage`, `20261126091428_AddProcurementSourcing` di backend `b6e8a7af`; tidak ada migration
sesudahnya yang menyentuh tabel ini. Semua index unik di bawah juga terfilter `"IsDelete" = false`. Nama index dibuat eksplisit
dan ≤ 63 karakter, karena PostgreSQL memotong nama yang lebih panjang tanpa peringatan (`BE-PBJ-PS-001` D-10, `BE-PBJ-PS-004` D-7).

### 9.1 Index unik

| Tabel | Nama index | Kolom | Syarat tambahan |
| --- | --- | --- | --- |
| `MstProcurementMethod` | `IX_MstProcurementMethod_MethodCode` | `MethodCode` | — |
| `MstProcurementPackageDocumentType` | `IX_MstProcurementPackageDocumentType_DocumentTypeCode` | `DocumentTypeCode` | — |
| `MstProcurementPackageDocumentRequirement` | `IX_MstProcurementPackageDocumentRequirement_DocumentTypeId_Meth` | `DocumentTypeId`, `MethodId` | `MethodId IS NOT NULL` |
| `MstProcurementPackageDocumentRequirement` | `IX_MstProcurementPackageDocumentRequirement_DocumentTypeId_Proc` | `DocumentTypeId`, `ProcurementTypeId` | `ProcurementTypeId IS NOT NULL` |
| `PrcPackage` | `IX_PrcPackage_PackageNumber` | `PackageNumber` | `PackageNumber IS NOT NULL` |
| `PrcPackage` | `IX_PrcPackage_PurchaseOrderNumber` | `PurchaseOrderNumber` | `PurchaseOrderNumber IS NOT NULL` |
| `PrcPackageItem` | `IX_PrcPackageItem_PackageId_ItemId` | `PackageId`, `ItemId` | — |
| `PrcPackageItemSource` | `IX_PrcPackageItemSource_LiveRequestLine` | `PurchaseRequestLineId` | `IsReleased = false` |
| `PrcPackageChecklistItem` | `IX_PrcPackageChecklistItem_PackageId_DocumentTypeId` | `PackageId`, `DocumentTypeId` | — |
| `PrcPackageEvaluator` | `IX_PrcPackageEvaluator_ActivePackageEvaluator` | `PackageId`, `EvaluatorUserId` | `IsActive = true` |
| `PrcRfq` | `IX_PrcRfq_RfqNumber` | `RfqNumber` | `RfqNumber IS NOT NULL` |
| `PrcRfq` | `IX_PrcRfq_OpenPerPackage` | `PackageId` | `Status IN ('DRAFT','SENT')` |
| `PrcRfqInvitation` | `IX_PrcRfqInvitation_RfqId_SupplierId` | `RfqId`, `SupplierId` | — |
| `PrcQuotation` | `IX_PrcQuotation_RecordedPerRfqSupplier` | `RfqId`, `SupplierId` | `Status = 'RECORDED'` |
| `PrcQuotationLine` | `IX_PrcQuotationLine_QuotationId_PackageItemId` | `QuotationId`, `PackageItemId` | — |
| `PrcTechnicalCriterion` | `IX_PrcTechnicalCriterion_PackageItemId_CriterionNo` | `PackageItemId`, `CriterionNo` | — |
| `PrcTechnicalEvaluationResult` | `IX_PrcTechnicalEvaluationResult_LineCriterionEvaluator` | `QuotationLineId`, `CriterionId`, `EvaluatorUserId` | — |
| `PrcNegotiation` | `IX_PrcNegotiation_QuotationId_RoundNo` | `QuotationId`, `RoundNo` | — |
| `PrcNegotiationLine` | `IX_PrcNegotiationLine_NegotiationId_QuotationLineId` | `NegotiationId`, `QuotationLineId` | — |
| `PrcPackageAward` | `IX_PrcPackageAward_LivePerPackage` | `PackageId` | `Status IN ('PENDING_APPROVAL','RETURNED','APPROVED')` |

### 9.2 CHECK constraint (34: 6 master, 28 Sourcing)

Aturan "wajib bila …" dan rentang nilai di bagian 2–5 juga dijaga basis data, sehingga data salah tidak tersimpan walau
lolos dari service. "Teks terisi" berarti `length(btrim(coalesce(kolom, ''))) > 0`.

| Tabel | CHECK | Aturan |
| --- | --- | --- |
| `MstProcurementMethod` | `CK_MstProcurementMethod_HpsRange` | `MinHpsAmount` kosong, `MaxHpsAmount` kosong, atau `MinHpsAmount < MaxHpsAmount` |
| `MstProcurementMethod` | `CK_MstProcurementMethod_MinHpsAmount` | kosong atau ≥ 0 |
| `MstProcurementMethod` | `CK_MstProcurementMethod_MaxHpsAmount` | kosong atau > 0 |
| `MstProcurementMethod` | `CK_MstProcurementMethod_MinimumQuotationCount` | 1–10 |
| `MstProcurementPackageDocumentType` | `CK_MstProcurementPackageDocumentType_Stage` | `PREPARATION`/`QUOTATION`/`NEGOTIATION` |
| `MstProcurementPackageDocumentRequirement` | `CK_MstProcurementPackageDocumentRequirement_ExactlyOneScope` | tepat satu dari `MethodId`/`ProcurementTypeId` terisi |
| `PrcPackage` | `CK_PrcPackage_Status` | 11 status `state-transition-matrix.md` bagian 1 |
| `PrcPackage` | `CK_PrcPackage_HpsTotal` | ≥ 0 |
| `PrcPackage` | `CK_PrcPackage_PreparationSubmissionCount` | ≥ 0 |
| `PrcPackage` | `CK_PrcPackage_MethodDeviationReason` | teks terisi bila `IsMethodOutOfRange` |
| `PrcPackageItem` | `CK_PrcPackageItem_Quantity` | > 0 |
| `PrcPackageItem` | `CK_PrcPackageItem_HpsUnitPrice` | ≥ 0 (nilai > 0 ditegakkan service saat persiapan diajukan) |
| `PrcPackageItemSource` | `CK_PrcPackageItemSource_Quantity` | > 0 |
| `PrcRfq` | `CK_PrcRfq_Status` | `DRAFT`/`SENT`/`CLOSED`/`FAILED`/`CANCELLED` |
| `PrcRfq` | `CK_PrcRfq_ExtensionCount` | ≥ 0 |
| `PrcRfq` | `CK_PrcRfq_FailureReason` | teks terisi bila `FAILED` |
| `PrcRfqInvitation` | `CK_PrcRfqInvitation_RestrictedReason` | teks terisi bila `WasRestricted` |
| `PrcQuotation` | `CK_PrcQuotation_Status` | `RECORDED`/`VOID` |
| `PrcQuotation` | `CK_PrcQuotation_TaxPercent` | 0–100 |
| `PrcQuotation` | `CK_PrcQuotation_VoidReason` | teks terisi bila `VOID` |
| `PrcQuotationLine` | `CK_PrcQuotationLine_OfferedPrice` | > 0 |
| `PrcQuotationLine` | `CK_PrcQuotationLine_CurrentPrice` | > 0 dan ≤ `OfferedUnitPriceBeforeTax` |
| `PrcTechnicalCriterion` | `CK_PrcTechnicalCriterion_CriterionNo` | ≥ 1 |
| `PrcTechnicalEvaluationResult` | `CK_PrcTechnicalEvaluationResult_Result` | `PASS`/`FAIL` |
| `PrcTechnicalEvaluationResult` | `CK_PrcTechnicalEvaluationResult_FailReason` | teks terisi bila `FAIL` |
| `PrcNegotiation` | `CK_PrcNegotiation_RoundNo` | ≥ 1 |
| `PrcNegotiationLine` | `CK_PrcNegotiationLine_NewPrice` | > 0 dan ≤ `PreviousUnitPriceBeforeTax` |
| `PrcPackageAward` | `CK_PrcPackageAward_Status` | 7 status `state-transition-matrix.md` bagian 4 |
| `PrcPackageAward` | `CK_PrcPackageAward_SubmissionCount` | ≥ 1 |
| `PrcPackageAward` | `CK_PrcPackageAward_OverHpsReason` | teks terisi bila `IsOverHps` |
| `PrcPackageAward` | `CK_PrcPackageAward_NonLowestReason` | teks terisi bila tidak `IsLowest` |
| `PrcPackageAward` | `CK_PrcPackageAward_RestrictedReason` | teks terisi bila `IsRestrictedVendor` |
| `PrcPackageAward` | `CK_PrcPackageAward_RevokeReason` | teks terisi bila `REVOKED` |
| `PrcPackageAward` | `CK_PrcPackageAward_NotAppliedReason` | teks terisi bila `NOT_APPLIED` |

**Contoh:** penawaran dibatalkan lewat SQL tanpa alasan (`Status = 'VOID'`, `VoidReason` kosong) ditolak basis data oleh
`CK_PrcQuotation_VoidReason`, walaupun service tidak dilewati.

### 9.3 Kolom kunci tanpa FK fisik

Kolom berikut menyimpan kunci atau salinan tanpa FK fisik; integritasnya dijaga service pemilik (`BE-PBJ-PS-004` D-9,
`BE-PBJ-PS-003` D-1): `PrcPackage.PicUserId`, `PrcPackage.PreparationWorkflowInstanceId`,
`PrcPackage.PurchaseOrderRecordedByUserId`, `PrcPackageItem.ItemCategoryId`, `PrcPackageItemSource.DepartmentId`,
`PrcPackageItemSource.FundSourceId`, `PrcPackageEvaluator.EvaluatorUserId`, `PrcPackageEvaluator.AssignedByUserId`,
`PrcQuotation.RecordedByUserId`, `PrcTechnicalEvaluationResult.EvaluatorUserId`, `PrcPackageAward.WorkflowInstanceId`, dan
`PrcPurchaseRequestLine.PackageId` (milik `perencanaan-permintaan`, ditulis lewat `MarkLinesPackagedAsync`/`ReleaseLinesAsync`).
Kolom lain yang bertulisan FK di bagian 2–5 memakai FK fisik `ON DELETE RESTRICT`.

### 9.4 Selisih dari versi desain 26 November 2026

| No | Versi desain | As-built | Sumber |
| ---: | --- | --- | --- |
| 1 | `MstProcurementMethod.SortOrder int` | Tidak dibuat; urutan tampil = `MinHpsAmount`, lalu `MethodName` | `BE-PBJ-PS-001` D-1 (QBE: tanpa `SortOrder` presentasi tersimpan) |
| 2 | Rentang HPS tanpa sisi inklusif | `MinHpsAmount < HPS ≤ MaxHpsAmount`; batas kosong = tanpa batas | `BE-PBJ-PS-001` D-2 |
| 3 | Unik (`DocumentTypeId`, `MethodId`, `ProcurementTypeId`) | Dua index unik parsial (bagian 9.1) | `BE-PBJ-PS-001` D-3: dua NULL tidak dianggap sama oleh PostgreSQL |
| 4 | `PrcTechnicalCriterion.SortOrder int` | `CriterionNo int` ≥ 1, unik per barang paket | `BE-PBJ-PS-004` D-1 |
| 5 | `PrcQuotation.SupplierId` hanya di index unik | Ditambah FK `MstSupplier` (`RESTRICT`) | `BE-PBJ-PS-004` D-5 |
| 6 | — | Index unik `PrcNegotiationLine` (`NegotiationId`, `QuotationLineId`) dan `PrcRfq` satu RFQ `DRAFT`/`SENT` per paket | `BE-PBJ-PS-004` D-6; `BE-PBJ-PS-009` D-12 |
| 7 | Nilai bawaan tidak dirinci asalnya | Kolom **Bawaan** diisi aplikasi (model/service), bukan default basis data | `BE-PBJ-PS-001` D-7, `BE-PBJ-PS-004` D-8 |
| 8 | `TaxPercent` = bawaan vendor | Isian pencatat bila diisi (0–100); kosong = bawaan vendor | `BE-PBJ-PS-010` D-2 |
| 9 | `ReceivedAt` ≤ sekarang | ≤ sekarang + toleransi 2 menit; tanpa zona waktu = WIB | `BE-PBJ-PS-010` D-6 |
| 10 | Hasil evaluasi tersimpan permanen | Mengubah penilaian menyimpan baris baru dan menghapus lunak baris lama | `BE-PBJ-PS-011` D-2 |
| 11 | Nama index di DDL contoh | Nama as-built di bagian 9.1 | `BE-PBJ-PS-001` D-10, `BE-PBJ-PS-004` D-7 |
