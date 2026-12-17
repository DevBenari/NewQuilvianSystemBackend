# Perencanaan & Permintaan — Arsitektur Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, sub-modul `perencanaan-permintaan` (`PBJ-PP`) |
| Status | `approved` — pengguna sesi, 12 November 2026 (`PBJ-DEC-034`) |
| Masukan | `PBJ-DEC-001`..`030`; capability map revisi 1; penilaian kelengkapan revisi 2 (`READY_FOR_DOMAIN_DESIGN`) |
| Arsitektur domain | `DOMAIN_ARCHITECTURE_NOT_RUN`: modul administratif, tanpa data klinis maupun tagihan pasien |
| SHA | BE `100c011d`, FE `763d665b` |
| Prasyarat implementasi | Registry prefix `Prc` + Area `Corporate / ProcurementManagement` — **terpenuhi** 12 November 2026 (`PBJ-DEC-035`) |

> Nama `Prc*`, `Mst*Procurement*`, dan folder `Areas/Corporate/ProcurementManagement/` adalah **usulan** yang
> menunggu registry. Butir berlabel **[DIKONFIRMASI `PBJ-DEC-033`]** semula gap `PROPOSED` dan sudah dikonfirmasi pemilik.
> Butir **[NILAI AWAL]** adalah nilai bawaan yang dapat dikonfigurasi.

---

## 1. Batas konteks, aggregate, dan invariant

| Konteks | Aggregate root | Isi | Invariant utama |
| --- | --- | --- | --- |
| Katalog Pengadaan | `MstProcurementItem` | Barang/jasa, kategori, jenis, sumber dana | Kode katalog unik dan dibuat server. Barang yang pernah dipakai tidak dihapus, hanya dinonaktifkan |
| Rencana Kebutuhan | `PrcNeedPlan` (per unit × tahun × versi) | Baris kebutuhan | Hanya satu versi berlaku per unit dan tahun. Versi yang disetujui tidak bisa diubah; perubahan dibuat sebagai versi baru |
| Rencana Paket | `PrcPackagePlan` | Alokasi baris rencana ke paket | Jumlah alokasi per baris rencana ≤ kuantitas baris rencana |
| Pagu | `PrcBudget` (per tahun × unit × kategori × sumber dana × versi) | Nilai pagu, komitmen | Sisa pagu = pagu berlaku − komitmen aktif, dihitung server |
| Permintaan Pengadaan | `PrcPurchaseRequest` | Baris PR, hasil cek stok | Nominal approval = nilai kebutuhan beli (`PBJ-DEC-027`). Pengusul tidak menyetujui PR sendiri. Kuantitas dalam rencana per baris ≤ sisa rencana saat diajukan (`PBJ-DEC-029`) |
| Dokumen bersama | `PrcAttachment`, `PrcDocumentHistory` | Lampiran dan riwayat semua dokumen Pengadaan | Berkas tidak pernah ditimpa. Riwayat hanya ditambah, tidak diubah |

**Batas transaksi.** Setiap aksi yang mengubah status (ajukan, selesaikan verifikasi, batal, sinkron hasil
approval) berjalan dalam **satu transaksi database**: perubahan status, baris riwayat, alokasi nomor, dan
pembuatan instance approval di `Wfl`. Bila salah satu gagal, semuanya dibatalkan.

**Catatan nomor:** `NumberSeriesAllocator` membuka koneksinya sendiri lewat `IDbContextFactory`, sehingga
nomor yang sudah dialokasikan **hangus** bila transaksi PR gagal. Ini sesuai `DEC-PLT-008` (nomor hangus,
tidak dipakai ulang).

**Kesamaan waktu.**
- PR, rencana, rencana paket, dan pagu memakai kolom `RowVersion` (`Guid`, pola sama dengan
  `FinPurchaseOrder.RowVersion`). Klien mengirim `ExpectedRowVersion` saat mengubah data; nilai yang tidak
  cocok ditolak dengan kode 409.
- Aksi "Ajukan" PR mengunci baris rencana yang dirujuk lewat *advisory lock* PostgreSQL per
  `NeedPlanLineKey`. Tanpa kunci ini, dua PR yang diajukan bersamaan bisa sama-sama memakai sisa rencana
  yang sama.

## 2. Kepemilikan data sub-modul ini

Tabel kepemilikan seluruh modul ada di [`../02-module-map.md`](../02-module-map.md) bagian 2. Kelompok data
milik sub-modul ini: katalog dan master Pengadaan, lampiran, riwayat dokumen, rencana kebutuhan, rencana paket,
pagu dan komitmen, serta PR dan cek stok.

Data yang **dipakai tanpa dibuat ulang**: `MstDepartment` (unit), `ApplicationUserOrganization`
(`AspNetUserOrganization`, penempatan pengguna), `MstMeasurement` (satuan), `MstDrug` (obat), mesin `Wfl`,
dan `NumberSeriesAllocator`.

## 3. Class diagram

### 3.1 Katalog dan master

```mermaid
classDiagram
    class MstProcurementType {
        +Guid Id
        +string TypeCode
        +string TypeName
        +bool IsGoods
        +bool IsActive
    }
    class MstProcurementItemCategory {
        +Guid Id
        +string CategoryCode
        +string CategoryName
        +bool IsActive
    }
    class MstProcurementFundSource {
        +Guid Id
        +string FundSourceCode
        +string FundSourceName
        +bool IsActive
    }
    class MstProcurementItem {
        +Guid Id
        +string ItemCode
        +string ItemName
        +Guid ProcurementTypeId
        +Guid ItemCategoryId
        +Guid MeasurementId
        +Guid? DrugId
        +bool IsActive
    }
    class MstMeasurement { <<Sudah ada>> }
    class MstDrug { <<Sudah ada>> }
    MstProcurementType "1" --> "0..*" MstProcurementItem : jenis
    MstProcurementItemCategory "1" --> "0..*" MstProcurementItem : kategori
    MstMeasurement "1" --> "0..*" MstProcurementItem : satuan
    MstDrug "0..1" --> "0..*" MstProcurementItem : rujukan obat
```

### 3.2 Rencana kebutuhan, rencana paket, dan pagu

```mermaid
classDiagram
    class PrcNeedPlan {
        +Guid Id
        +string? PlanNumber
        +int FiscalYear
        +Guid DepartmentId
        +int VersionNo
        +Guid? PreviousVersionId
        +bool IsCurrentVersion
        +string Status
        +Guid? WorkflowInstanceId
        +Guid RowVersion
    }
    class PrcNeedPlanLine {
        +Guid Id
        +Guid NeedPlanId
        +Guid LineKey
        +Guid ItemId
        +decimal Quantity
        +decimal EstimatedUnitPrice
        +decimal EstimatedTotal
    }
    class PrcPackagePlan {
        +Guid Id
        +string? PackagePlanNumber
        +int FiscalYear
        +string Title
        +Guid ProcurementTypeId
        +decimal EstimatedValue
        +string Status
        +Guid RowVersion
    }
    class PrcPackagePlanLine {
        +Guid Id
        +Guid PackagePlanId
        +Guid NeedPlanLineKey
        +Guid DepartmentId
        +Guid ItemId
        +decimal AllocatedQuantity
    }
    class PrcBudget {
        +Guid Id
        +int FiscalYear
        +Guid DepartmentId
        +Guid ItemCategoryId
        +Guid FundSourceId
        +decimal Amount
        +Guid LineageKey
        +int VersionNo
        +bool IsCurrentVersion
        +string Status
    }
    class PrcBudgetCommitment {
        +Guid Id
        +Guid BudgetLineageKey
        +string SourceDocumentType
        +Guid SourceDocumentId
        +decimal Amount
        +bool IsActive
    }
    PrcNeedPlan "1" --> "1..*" PrcNeedPlanLine : berisi
    PrcNeedPlan "0..1" --> "0..1" PrcNeedPlan : versi sebelumnya
    PrcPackagePlan "1" --> "1..*" PrcPackagePlanLine : berisi
    PrcNeedPlanLine "1" ..> "0..*" PrcPackagePlanLine : dialokasikan lewat LineKey
    PrcBudget "1" ..> "0..*" PrcBudgetCommitment : terikat lewat LineageKey
```

### 3.3 Permintaan pengadaan dan dokumen bersama

```mermaid
classDiagram
    class PrcPurchaseRequest {
        +Guid Id
        +string? RequestNumber
        +Guid DepartmentId
        +Guid RequesterUserId
        +int FiscalYear
        +Guid FundSourceId
        +string UrgencyLevel
        +string Status
        +bool IsOutOfPlan
        +bool IsOverBudget
        +decimal PurchaseTotal
        +Guid? WorkflowInstanceId
        +Guid RowVersion
    }
    class PrcPurchaseRequestLine {
        +Guid Id
        +Guid PurchaseRequestId
        +Guid ItemId
        +decimal RequestedQuantity
        +decimal EstimatedUnitPrice
        +Guid? NeedPlanLineKey
        +decimal InPlanQuantity
        +decimal OutOfPlanQuantity
        +decimal? StockFulfilledQuantity
        +decimal PurchaseQuantity
    }
    class PrcAttachment {
        +Guid Id
        +string DocumentType
        +Guid DocumentId
        +string StoredFileName
        +int VersionNo
        +bool IsCurrent
    }
    class PrcDocumentHistory {
        +Guid Id
        +string DocumentType
        +Guid DocumentId
        +string ActionCode
        +string? FromStatus
        +string? ToStatus
        +Guid ActorUserId
    }
    class TrxWorkflowInstance { <<Sudah ada, Wfl>> }
    class MstDepartment { <<Sudah ada, HR>> }
    PrcPurchaseRequest "1" --> "1..*" PrcPurchaseRequestLine : berisi
    PrcPurchaseRequest "0..1" ..> "0..1" TrxWorkflowInstance : approval
    MstDepartment "1" --> "0..*" PrcPurchaseRequest : unit peminta
    PrcPurchaseRequest "1" ..> "0..*" PrcAttachment : DocumentType + DocumentId
    PrcPurchaseRequest "1" ..> "0..*" PrcDocumentHistory : DocumentType + DocumentId
```

### 3.4 Service, controller, dan perluasan `Wfl`

```mermaid
classDiagram
    class PurchaseRequestsController
    class PurchaseRequestVerificationsController
    class ProcurementPurchaseRequestService
    class ProcurementPurchaseRequestVerificationService
    class ProcurementPlanQuotaService
    class ProcurementBudgetService
    class ProcurementApprovalGateway
    class ProcurementWorkflowLifecycleHandler
    class IWorkflowReferenceLifecycleHandler { <<interface, Wfl, Baru>> }
    class WorkflowReferenceLifecycleService { <<Wfl, Diperbarui>> }
    class WorkflowService { <<Wfl, Diperbarui>> }
    class NumberSeriesAllocator { <<Platform, Sudah ada>> }
    PurchaseRequestsController --> ProcurementPurchaseRequestService
    PurchaseRequestVerificationsController --> ProcurementPurchaseRequestVerificationService
    ProcurementPurchaseRequestService --> ProcurementPlanQuotaService
    ProcurementPurchaseRequestService --> NumberSeriesAllocator
    ProcurementPurchaseRequestVerificationService --> ProcurementBudgetService
    ProcurementPurchaseRequestVerificationService --> ProcurementApprovalGateway
    ProcurementApprovalGateway --> WorkflowService : CreateAndSubmitOnBehalfAsync
    ProcurementWorkflowLifecycleHandler ..|> IWorkflowReferenceLifecycleHandler
    WorkflowReferenceLifecycleService --> IWorkflowReferenceLifecycleHandler : memanggil bila ReferenceType dikenal
```

## 4. Penjelasan class

### 4.1 Model

| Class | Status | Lokasi file | Tanggung jawab | Catatan desain |
| --- | --- | --- | --- | --- |
| `MstProcurementType` | Baru | `Areas/Corporate/ProcurementManagement/MasterData/Models/MstProcurementType.cs` | Empat jenis pengadaan (`PBJ-DEC-024`). `IsGoods` menentukan jalur serah terima | Disimpan sebagai data agar bisa ditambah. Kode jenis yang sudah dipakai tidak bisa diubah |
| `MstProcurementItemCategory` | Baru | `.../MasterData/Models/MstProcurementItemCategory.cs` | Kategori katalog, juga kunci pagu | Daftar dikonfigurasi **[DIKONFIRMASI `PBJ-DEC-033`, `G-07`]** |
| `MstProcurementFundSource` | Baru | `.../MasterData/Models/MstProcurementFundSource.cs` | Sumber dana pagu dan PR | Nilai awal dapat dikonfigurasi (`G-10`) |
| `MstProcurementItem` | Baru | `.../MasterData/Models/MstProcurementItem.cs` | Katalog barang/jasa (`PBJ-DEC-022`) | `ItemCode` `KTL-…` dari NumberSeries. `DrugId` opsional untuk obat. Tidak menyimpan harga; harga ada di estimasi baris |
| `PrcNeedPlan` | Baru | `Areas/Corporate/ProcurementManagement/Planning/Models/PrcNeedPlan.cs` | Rencana kebutuhan tahunan satu unit, berversi (`G-05`) | Revisi = baris baru dengan `PreviousVersionId`; `IsCurrentVersion` dipindah saat versi baru disetujui |
| `PrcNeedPlanLine` | Baru | `.../Planning/Models/PrcNeedPlanLine.cs` | Satu barang dalam rencana | `LineKey` stabil antar versi, sehingga PR dan rencana paket tetap tertaut walau rencana direvisi |
| `PrcPackagePlan` | Baru | `.../Planning/Models/PrcPackagePlan.cs` | Rencana paket (`PBJ-DEC-028`) | Bukan paket eksekusi; paket eksekusi milik `pemilihan-penyedia` |
| `PrcPackagePlanLine` | Baru | `.../Planning/Models/PrcPackagePlanLine.cs` | Alokasi baris rencana ke rencana paket, dengan unit asal tersimpan | Hasil konsolidasi (2.2) tersimpan di sini |
| `PrcBudget` | Baru | `.../Planning/Models/PrcBudget.cs` | Pagu per tahun × unit × kategori × sumber dana, berversi | — |
| `PrcBudgetCommitment` | Baru | `.../Planning/Models/PrcBudgetCommitment.cs` | Komitmen pagu dari dokumen sub-modul lain (`PBJ-DEC-009`) | Menunjuk `PrcBudget.LineageKey` (garis keturunan versi), bukan `Id` versi, agar komitmen tetap menempel saat pagu direvisi. Kosong selama MVP sub-modul ini; ditulis `pemilihan-penyedia` lewat service pemilik |
| `PrcPurchaseRequest` | Baru | `Areas/Corporate/ProcurementManagement/Request/Models/PrcPurchaseRequest.cs` | Kepala PR | `RequestNumber` kosong saat draft, terisi saat diajukan (`PBJ-DEC-025`) |
| `PrcPurchaseRequestLine` | Baru | `.../Request/Models/PrcPurchaseRequestLine.cs` | Baris PR beserta pembagian dalam/luar rencana dan hasil cek stok | `PurchaseQuantity` dihitung server, tidak pernah dikirim klien |
| `PrcAttachment` | Baru | `Areas/Corporate/ProcurementManagement/Common/Models/PrcAttachment.cs` | Lampiran semua dokumen Pengadaan (`PBJ-DEC-023`) | Berkas baru membuat versi baru; versi lama `IsCurrent = false` |
| `PrcDocumentHistory` | Baru | `.../Common/Models/PrcDocumentHistory.cs` | Riwayat aksi dan status semua dokumen Pengadaan | Hanya ditambah. Menjadi sumber "Riwayat Pengajuan" dan laporan audit |
| `MstWorkflowStep` | **Diperbarui** | `Areas/Corporate/HumanResource/MasterData/Workflow/Models/MstWorkflowStep.cs` | Tambah satu kolom: `ActivationConditionCode` (`string?`, maks. 50) | Langkah dengan kode ini hanya dibuat bila konteks permohonan memuat kode yang sama. Langkah HR yang ada bernilai `null`, sehingga perilakunya tidak berubah |
| `TrxWorkflowInstance`, `MstWorkflowDefinition`, `MstApprovalMatrix` | Sudah ada | `Areas/Corporate/HumanResource/WorkflowManagement/Models/`, `.../MasterData/Workflow/Models/` | Dipakai apa adanya | `WorkflowCategory = "Procurement"` untuk definisi Pengadaan |
| `MstDepartment`, `ApplicationUserOrganization`, `MstMeasurement`, `MstDrug` | Sudah ada | file masing-masing | Dirujuk | Tidak disalin |

### 4.2 Service

Semua service didaftarkan `AddScoped<T>()` di `ProcurementManagementServiceCollectionExtensions.AddProcurementManagement()`
(baru, `Areas/Corporate/ProcurementManagement/ProcurementManagementServiceCollectionExtensions.cs`), lalu dipanggil
dari `Program.cs`.

| Service | Status | Fungsi utama | Dipanggil oleh | Membuka transaksi |
| --- | --- | --- | --- | --- |
| `ProcurementCatalogService` | Baru | CRUD katalog, kategori, jenis, sumber dana; alokasi kode `KTL` | `ProcurementItemsController`, `ProcurementMasterDataController` | Ya, saat membuat barang |
| `ProcurementNeedPlanService` | Baru | Draft, ajukan, batal, buat revisi, banding versi | `NeedPlansController`, penangan approval | Ya |
| `ProcurementPlanConsolidationService` | Baru | Menggabungkan baris rencana berlaku per barang | `PlanConsolidationsController` | Tidak (hanya baca) |
| `ProcurementPackagePlanService` | Baru | Rencana paket, validasi alokasi | `PackagePlansController`, penangan approval | Ya |
| `ProcurementBudgetService` | Baru | Pagu, revisi, sisa pagu, uji melebihi pagu | `BudgetsController`, verifikasi PR | Ya |
| `ProcurementBudgetCommitmentService` | Baru | Menulis/melepas komitmen (dipakai sub-modul lain) | `pemilihan-penyedia` (kelak) | Ya, ikut transaksi pemanggil |
| `ProcurementPlanQuotaService` | Baru | Menghitung sisa rencana per `LineKey` dan membagi kuantitas dalam/luar rencana; memasang advisory lock | Service PR | Ikut transaksi pemanggil |
| `ProcurementPurchaseRequestService` | Baru | Draft, ubah, ajukan, batal oleh pengusul, riwayat; pembatasan per unit | `PurchaseRequestsController`, penangan approval | Ya |
| `ProcurementPurchaseRequestVerificationService` | Baru | Catat cek stok, selesaikan verifikasi, kembalikan, tolak, batal setelah disetujui | `PurchaseRequestVerificationsController` | Ya |
| `ProcurementApprovalGateway` | Baru | Satu-satunya pintu Pengadaan ke `Wfl`: memilih kode definisi, menyusun konteks (`amount`, `conditionCodes`), memanggil `WorkflowService.CreateAndSubmitOnBehalfAsync` atas nama pemohon asli dengan `IdempotencyKey` (`PBJ-DEC-038`) | Service PR, rencana, paket, pagu | Tidak ikut transaksi pemanggil: `Wfl` dulu, status dokumen sesudahnya |
| `ProcurementWorkflowLifecycleHandler` | Baru | Implementasi `IWorkflowReferenceLifecycleHandler` untuk `ReferenceType` berawalan `PBJ_`. Menurunkan status dokumen dari status workflow | `WorkflowReferenceLifecycleService` | Ya |
| `ProcurementAttachmentService` | Baru | Unggah dengan validasi tipe, isi, dan ukuran; unduh dengan cek hak atas dokumen induk | `ProcurementAttachmentsController` | Ya |
| `ProcurementDocumentHistoryWriter` | Baru | Menulis riwayat; tidak pernah mengubah baris lama | Semua service di atas | Ikut transaksi pemanggil |
| `ProcurementDataScopeService` | Baru | Menentukan departemen yang boleh dilihat pengguna dari `AspNetUserOrganization` aktif, atau semua bila punya `<resource dokumen> : ReadAllUnits` (`PBJ-DEC-036`; semula `ProcurementCrossUnit : Read`) | Semua service baca/tulis | Tidak |
| `WorkflowReferenceLifecycleService` | **Diperbarui** | Sebelum mengembalikan `IsHandled = false`, memanggil `IEnumerable<IWorkflowReferenceLifecycleHandler>` yang `CanHandle(referenceType)` | `WorkflowService` (sudah ada) | Tidak berubah |
| `WorkflowService` | **Diperbarui** | Saat membuat langkah, melewati `MstWorkflowStep` yang `ActivationConditionCode`-nya tidak ada pada `RequestContext.conditionCodes` | Sudah ada | Tidak berubah |

**Pengecualian pola "service tanpa interface":** `IWorkflowReferenceLifecycleHandler` adalah titik
perluasan, bukan abstraksi service biasa. Interface dibutuhkan agar `Wfl` bisa memanggil penangan modul lain
tanpa merujuk modul itu. Ini jawaban langsung atas temuan `PBJ-CAP-001`.

### 4.3 Controller

Semua controller memakai `[ApiController]`, `[Authorize]`, `[AccessController(...)]`, dan `[Tags(...)]`.
Setiap endpoint memakai `[AccessAction]` dan `[AccessPermission]`. Controller tidak mengakses
`ApplicationDbContext` langsung (`QBE-SVC-001`). Lokasi: `Areas/Corporate/ProcurementManagement/<Folder>/Controllers/`.

| Controller | Folder | Service yang dipakai | Grup Swagger |
| --- | --- | --- | --- |
| `ProcurementItemsController` | `MasterData` | `ProcurementCatalogService` | `Corporate / Procurement Management / Master Data / Item` |
| `ProcurementMasterDataController` | `MasterData` | `ProcurementCatalogService` | `Corporate / Procurement Management / Master Data / Reference` |
| `NeedPlansController` | `Planning` | `ProcurementNeedPlanService` | `Corporate / Procurement Management / Planning / Need Plan` |
| `PlanConsolidationsController` | `Planning` | `ProcurementPlanConsolidationService` | `Corporate / Procurement Management / Planning / Consolidation` |
| `PackagePlansController` | `Planning` | `ProcurementPackagePlanService` | `Corporate / Procurement Management / Planning / Package Plan` |
| `BudgetsController` | `Planning` | `ProcurementBudgetService` | `Corporate / Procurement Management / Planning / Budget` |
| `PurchaseRequestsController` | `Request` | `ProcurementPurchaseRequestService` | `Corporate / Procurement Management / Request / Purchase Request` |
| `PurchaseRequestVerificationsController` | `Request` | `ProcurementPurchaseRequestVerificationService` | `Corporate / Procurement Management / Request / Verification` |
| `ProcurementAttachmentsController` | `Common` | `ProcurementAttachmentService` | `Corporate / Procurement Management / Common / Attachment` |

Endpoint lengkap ada di [`contracts/api-contract.md`](contracts/api-contract.md).

### 4.4 DTO dan enum

| File | Isi |
| --- | --- |
| `MasterData/DTOs/ProcurementCatalogDtos.cs` | `CreateProcurementItemRequest`, `UpdateProcurementItemRequest`, `ProcurementItemResponse`, `ProcurementItemQuery`, `ProcurementItemOption`, DTO kategori, jenis, sumber dana |
| `Planning/DTOs/NeedPlanDtos.cs` | `CreateNeedPlanRequest`, `UpdateNeedPlanRequest` (`ExpectedRowVersion`), `NeedPlanLineRequest`, `NeedPlanResponse`, `NeedPlanQuery`, `NeedPlanVersionCompareResponse`, `PlanLineQuotaResponse` |
| `Planning/DTOs/PackagePlanDtos.cs` | `CreatePackagePlanRequest`, `PackagePlanLineRequest`, `PackagePlanResponse`, `PlanConsolidationRow` |
| `Planning/DTOs/BudgetDtos.cs` | `CreateBudgetRequest`, `UpdateBudgetRequest`, `BudgetResponse` (dengan `CommittedAmount`, `RemainingAmount`), `BudgetQuery`, `BudgetRemainingQuery` |
| `Request/DTOs/PurchaseRequestDtos.cs` | `CreatePurchaseRequestRequest`, `UpdatePurchaseRequestRequest`, `PurchaseRequestLineRequest`, `PurchaseRequestResponse`, `PurchaseRequestListItem`, `PurchaseRequestQuery`, `CancelPurchaseRequestRequest` |
| `Request/DTOs/PurchaseRequestVerificationDtos.cs` | `RecordStockCheckRequest` (per baris), `CompleteVerificationRequest`, `ReturnPurchaseRequestRequest`, `RejectPurchaseRequestRequest`, `StockCheckListItem` |
| `Common/DTOs/ProcurementAttachmentDtos.cs` | `UploadAttachmentRequest` (multipart), `AttachmentResponse` |
| `Common/DTOs/DocumentHistoryDtos.cs` | `DocumentHistoryResponse` |
| `Common/Constants/ProcurementDocumentTypes.cs` | `PBJ_PR`, `PBJ_NEED_PLAN`, `PBJ_PACKAGE_PLAN`, `PBJ_BUDGET`, `PBJ_ITEM` (nilai `DocumentType` dan `ReferenceType`) |
| `Common/Constants/ProcurementStatuses.cs` | Status PR, rencana, rencana paket, pagu (lihat `contracts/state-transition-matrix.md`) |
| `Common/Constants/ProcurementNumberSeries.cs` | Kunci, awalan, dan kebijakan deret nomor (bagian 9) |
| `Common/Constants/ProcurementWorkflowCodes.cs` | Kode definisi dan kode kondisi `Wfl` (bagian 8) |

Status disimpan sebagai `string` (pola `FinPurchaseOrder.Status`), bukan enum integer, agar terbaca di basis
data dan konsisten dengan Finance Purchasing.

## 5. Arsitektur folder

```text
Areas/Corporate/ProcurementManagement/                      [Baru — registry `Prc` ACTIVE, PBJ-DEC-035]
├── ProcurementManagementServiceCollectionExtensions.cs     [Baru]
├── MasterData/
│   ├── Models/      MstProcurementType.cs, MstProcurementItemCategory.cs,
│   │                MstProcurementFundSource.cs, MstProcurementItem.cs          [Baru]
│   ├── DTOs/        ProcurementCatalogDtos.cs                                   [Baru]
│   ├── Services/    ProcurementCatalogService.cs                                [Baru]
│   └── Controllers/ ProcurementItemsController.cs, ProcurementMasterDataController.cs [Baru]
├── Planning/
│   ├── Models/      PrcNeedPlan.cs, PrcNeedPlanLine.cs, PrcPackagePlan.cs,
│   │                PrcPackagePlanLine.cs, PrcBudget.cs, PrcBudgetCommitment.cs [Baru]
│   ├── DTOs/        NeedPlanDtos.cs, PackagePlanDtos.cs, BudgetDtos.cs          [Baru]
│   ├── Services/    ProcurementNeedPlanService.cs, ProcurementPlanConsolidationService.cs,
│   │                ProcurementPackagePlanService.cs, ProcurementBudgetService.cs,
│   │                ProcurementBudgetCommitmentService.cs, ProcurementPlanQuotaService.cs [Baru]
│   └── Controllers/ NeedPlansController.cs, PlanConsolidationsController.cs,
│                    PackagePlansController.cs, BudgetsController.cs             [Baru]
├── Request/
│   ├── Models/      PrcPurchaseRequest.cs, PrcPurchaseRequestLine.cs            [Baru]
│   ├── DTOs/        PurchaseRequestDtos.cs, PurchaseRequestVerificationDtos.cs  [Baru]
│   ├── Services/    ProcurementPurchaseRequestService.cs,
│   │                ProcurementPurchaseRequestVerificationService.cs            [Baru]
│   └── Controllers/ PurchaseRequestsController.cs, PurchaseRequestVerificationsController.cs [Baru]
└── Common/
    ├── Constants/   ProcurementDocumentTypes.cs, ProcurementStatuses.cs,
    │                ProcurementNumberSeries.cs, ProcurementWorkflowCodes.cs     [Baru]
    ├── Models/      PrcAttachment.cs, PrcDocumentHistory.cs                      [Baru]
    ├── DTOs/        ProcurementAttachmentDtos.cs, DocumentHistoryDtos.cs        [Baru]
    ├── Services/    ProcurementApprovalGateway.cs, ProcurementWorkflowLifecycleHandler.cs,
    │                ProcurementAttachmentService.cs, ProcurementDocumentHistoryWriter.cs,
    │                ProcurementDataScopeService.cs                              [Baru]
    └── Controllers/ ProcurementAttachmentsController.cs                         [Baru]

Repositories/Configurations/Corporate/ProcurementManagement/
├── MasterData/  satu Configuration per model Mst*                               [Baru]
├── Planning/    satu Configuration per model Prc* Planning                      [Baru]
├── Request/     PrcPurchaseRequestConfiguration.cs, PrcPurchaseRequestLineConfiguration.cs [Baru]
└── Common/      PrcAttachmentConfiguration.cs, PrcDocumentHistoryConfiguration.cs [Baru]

Repositories/ApplicationDbContext.cs                       [Diperbarui — 14 DbSet baru]
Program.cs                                                 [Diperbarui — builder.Services.AddProcurementManagement()]

Areas/Corporate/HumanResource/WorkflowManagement/                               [Wfl, milik pengguna sesi PBJ-DEC-026]
├── Services/IWorkflowReferenceLifecycleHandler.cs         [Baru]
├── Services/WorkflowReferenceLifecycleService.cs          [Diperbarui — panggil penangan terdaftar]
└── Services/WorkflowService.cs                            [Diperbarui — saring langkah berdasarkan kode kondisi]
Areas/Corporate/HumanResource/MasterData/Workflow/Models/MstWorkflowStep.cs     [Diperbarui — 1 kolom]
```

**Utang teknis yang terlihat dan sengaja tidak ditiru:**
- `Wfl` tinggal di bawah folder `HumanResource` walaupun kategorinya shared platform.
- `FinancePurchaseOrderService` didaftarkan di `BillingManagementServiceCollectionExtensions`.
- Jalur V2 `WorkflowInstanceCreationService` memakai pegawai sembarang bila pengaju tidak ditemukan
  (`FirstOrDefaultAsync()`), dan `WorkflowRoutingMatrixService` menulis jenjang langsung di kode.

Pengadaan **tidak memakai** jalur V2 itu. Perapiannya bukan bagian sub-modul ini: dicatat sebagai temuan
untuk pemilik `Wfl` (lihat bagian 12).

## 6. Status model dan dampak migration

| Tabel | Status | Kolom berubah | Dampak migration |
| --- | --- | --- | --- |
| `MstWorkflowStep` | Diperbarui | `ActivationConditionCode varchar(50) NULL` | Tambah kolom nullable; tanpa downtime; data lama `NULL` |
| `MstProcurementType`, `MstProcurementItemCategory`, `MstProcurementFundSource`, `MstProcurementItem` | Baru | Seluruh kolom | Tabel baru + data awal |
| `PrcAttachment`, `PrcDocumentHistory` | Baru | Seluruh kolom | Tabel baru |
| `PrcPurchaseRequest`, `PrcPurchaseRequestLine` | Baru | Seluruh kolom | Tabel baru |
| `PrcNeedPlan`, `PrcNeedPlanLine` | Baru | Seluruh kolom | Tabel baru |
| `PrcBudget`, `PrcBudgetCommitment` | Baru | Seluruh kolom | Tabel baru |
| `PrcPackagePlan`, `PrcPackagePlanLine` | Baru | Seluruh kolom | Tabel baru |

Rincian kolom ada di [`data/data-dictionary.md`](data/data-dictionary.md).

## 7. Rencana migration (di dalam sub-modul)

| Urutan | Nama | Tanpa downtime | Data lama | Langkah mundur |
| ---: | --- | --- | --- | --- |
| 1 | `AddWorkflowStepActivationCondition` | Ya, kolom nullable | Tidak ada | `Down()` menghapus kolom; aman selama belum ada langkah ber-kode |
| 2 | `AddProcurementFoundation` | Ya, tabel baru | Data awal master (bagian 10) lewat seeder idempoten, bukan di migration | `Down()` menghapus tabel; aman sebelum ada transaksi |
| 3 | `AddProcurementPurchaseRequest` | Ya | — | `Down()` |
| 4 | `AddProcurementNeedPlan` | Ya | — | `Down()` |
| 5 | `AddProcurementBudget` | Ya | — | `Down()` |
| 6 | `AddProcurementPackagePlan` | Ya | — | `Down()` |

Urutan rilis: **database dulu, lalu aplikasi**. Model `MstWorkflowStep` yang baru tidak boleh aktif di server
sebelum kolomnya ada, karena semua query langkah workflow (termasuk HR) akan gagal. Pembuatan dan penerapan
migration mengikuti wewenang task di `AGENTS.md`; blueprint ini tidak memberi wewenang itu.

## 8. Approval lewat `Wfl` (`PBJ-DEC-005`, `007`, `016`, `019`, `027`, `030`)

| Dokumen | `ReferenceType` | Kode definisi | Nominal (`amount`) | Kode kondisi yang mungkin |
| --- | --- | --- | --- | --- |
| PR normal | `PBJ_PR` | `PBJ-PR` | Nilai kebutuhan beli (`PurchaseTotal`) | `PBJ_OUT_OF_PLAN`, `PBJ_OVER_BUDGET` |
| PR mendesak | `PBJ_PR` | `PBJ-PR-MENDESAK` | Idem | Idem |
| Rencana kebutuhan / revisi | `PBJ_NEED_PLAN` | `PBJ-RKB` | Total estimasi | — |
| Rencana paket | `PBJ_PACKAGE_PLAN` | `PBJ-RPK` | Estimasi nilai | — |
| Pagu / revisi pagu | `PBJ_BUDGET` | `PBJ-PAGU` | Nilai pagu | — |

**Cara kerja kode kondisi.** `MstWorkflowStep.ActivationConditionCode` menandai langkah yang hanya muncul
pada kondisi tertentu.

**Contoh:** definisi `PBJ-PR` punya tiga langkah:
1. Kepala Unit (`ActivationConditionCode = null`);
2. Manajer Pengadaan (`null`);
3. Direktur Keuangan (`PBJ_OVER_BUDGET`).

PR Rp 45 juta yang melebihi pagu dikirim dengan `conditionCodes = ["PBJ_OVER_BUDGET"]`, sehingga ketiga langkah
dibuat. PR yang sama tanpa kelebihan pagu hanya mendapat langkah 1 dan 2. Ambang nominal per langkah tetap
diatur `MstApprovalMatrix` (`MinimumAmount`/`MaximumAmount`).

**Anti-setujui-sendiri:** seluruh langkah definisi `PBJ-*` di-seed dengan `AllowSelfApproval = false`. Penjaga
yang ada di `WorkflowService` (membandingkan `actorContext.UserId` dengan `instance.RequestedByUserId`) menolak
pengusul. Selain itu, `ProcurementWorkflowLifecycleHandler` memeriksa ulang sebelum menerapkan `Approved`.

**Idempotensi:** `IdempotencyKey = "<ReferenceType>:<DocumentId>:<VersiAjuan>"`. Mengajukan ulang karena
koneksi putus tidak membuat dua instance.

**Atas nama pemohon (`PBJ-DEC-038`, `BE-PBJ-005`).** PR masuk approval saat verifikator menyelesaikan
verifikasi, jadi gerbang memanggil `WorkflowService.CreateAndSubmitOnBehalfAsync(request, requesterUserId)`.
Pengaju dan konteks organisasinya diambil dari pemohon asli, sehingga langkah "atasan pemohon" menunjuk
atasan pengusul, bukan atasan verifikator. Urutannya "`Wfl` dulu, baru status dokumen": bila `Wfl` gagal,
dokumen belum berubah dan pengulangan dengan kunci yang sama memakai instance yang sudah ada.

**Data awal definisi.** Kelima definisi `PBJ-*` di-seed `WorkflowStatus = "Draft"`, `IsActive = false`,
**tanpa** baris matriks. Admin mengisi matriks dari SOP (`PBJ-OQ-019`) lalu mengaktifkan definisinya.
Sebelum itu setiap pengajuan dijawab `PBJ-VAL-091` (fail-closed); tidak ada penyetuju yang dikarang.

**Kegagalan sinkron:** bila penangan gagal setelah keputusan approval sah, perilaku `Wfl` dipertahankan.
Keputusan tetap sah, galat dicatat, dan sinkron dapat diulang lewat endpoint `synchronize` yang sudah ada.
PR tetap `PENDING_APPROVAL` sampai sinkron berhasil.

## 9. Penomoran (`PBJ-DEC-025`)

| Dokumen | `SequenceKey` | Awalan | Contoh |
| --- | --- | --- | --- |
| PR | `PBJ_PR` | `PR` | `PR-000031` |
| Rencana kebutuhan | `PBJ_NEED_PLAN` | `RKB` | `RKB-000004` |
| Rencana paket | `PBJ_PACKAGE_PLAN` | `RPK` | `RPK-000002` |
| Katalog | `PBJ_ITEM` | `KTL` | `KTL-000045` |

> **Diputuskan `PBJ-DEC-031`** (menutup `PBJ-OQ-031`, menggantikan bagian format `PBJ-DEC-025`): mengikuti
> invariant Platform `INV-PLT-004`. Deret **tidak pernah direset** (`ResetPolicy = NEVER`), 6 digit, tanpa
> tahun di nomor. Contoh `PR-000031`, `RKB-000004`, `RPK-000002`, `KTL-000045`. Tahun tetap terbaca dari
> tanggal dan kolom tahun anggaran.

Nomor dialokasikan saat **diajukan**, bukan saat draft. Draft yang dibatalkan tidak pernah memakan nomor.

## 10. Data master awal

| Master | Isi minimum | Sumber nilai |
| --- | --- | --- |
| `MstProcurementType` | `STOCK` Barang stok (`IsGoods = true`); `ASSET` Aset (`true`); `NON_STOCK` Barang nonstok (`true`); `SERVICE` Jasa (`false`) | `PBJ-DEC-024` |
| `MstProcurementItemCategory` | Minimal satu: `UMUM` Umum. Daftar lengkap diisi Tim Pengadaan | **[DIKONFIRMASI `PBJ-DEC-033`, `G-07`]** |
| `MstProcurementFundSource` | `OPERASIONAL` Operasional, `INVESTASI` Investasi | **[NILAI AWAL `G-10`]**, dapat diubah |
| `MstWorkflowDefinition` + `MstWorkflowStep` | Lima definisi `PBJ-PR`, `PBJ-PR-MENDESAK`, `PBJ-RKB`, `PBJ-RPK`, `PBJ-PAGU` dengan `WorkflowCategory = "Procurement"`, `AllowSelfApproval = false` | Struktur dari `PBJ-DEC-007`; peran dan ambang **menunggu SOP** (`PBJ-OQ-019`, `G-13`) |
| `MstApprovalMatrix` | **Tidak di-seed.** Admin mengisi baris penyetuju per langkah dari SOP (`PBJ-OQ-019`), lalu mengaktifkan definisinya. Sebelum itu setiap pengajuan dijawab `PBJ-VAL-091` (fail-closed, lihat bagian 8) | `PBJ-DEC-038` |
| Izin peran | Butir `[AccessPermission]` Pengadaan untuk peran awal (lihat `contracts/permission-audit-matrix.md`) | Diturunkan seeder izin otomatis |

Konfigurasi lampiran di `appsettings` (pola `HumanResource:WorkflowAttachment:*`):
`Procurement:Attachment:RelativeRootPath = uploads/corporate/procurement`,
`AllowedExtensions = .pdf,.jpg,.jpeg,.png,.docx,.xlsx`, `MaxFileSizeBytes = 10485760` **[NILAI AWAL `G-09`]**.

## 11. Keamanan, privasi, dan pencatatan

- **Pembatasan unit (`PBJ-DEC-020`):** setiap query PR, rencana, dan pagu disaring
  `DepartmentId ∈ ProcurementDataScopeService.GetVisibleDepartments(user)`. Akses ke dokumen di luar cakupan
  menghasilkan **404**, bukan 403, agar keberadaan dokumen unit lain tidak bocor (UAT-03 BRD).
- **Lampiran:** ekstensi harus ada di daftar izin **dan** tanda tangan berkas (*magic number*) harus cocok:
  PDF `%PDF`, PNG `89 50 4E 47`, JPEG `FF D8 FF`, DOCX/XLSX `PK 03 04` + entri `[Content_Types].xml`. Nama yang
  disimpan diacak (`Guid` + ekstensi). Unduhan lewat endpoint yang memeriksa hak atas dokumen induknya, dengan
  `Content-Disposition: attachment`. Berkas HTML/SVG/EXE selalu ditolak.
- **Pencatatan:** mengikuti konvensi project. `GET` tidak dicatat; aksi lain dicatat dengan `EntityId`,
  controller, action, dan status saja. Isi justifikasi, alasan, dan nama berkas tidak masuk logger.

## 12. Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
| --- | --- |
| Tabel approval milik Pengadaan | `PBJ-DEC-019`: memakai `Wfl` |
| Memakai `WorkflowInstanceCreationService` / `WorkflowRoutingMatrixService` (jalur V2) | Jenjang tertulis di kode dan ada fallback pegawai sembarang. Bertentangan dengan `PBJ-DEC-007` |
| Delapan definisi workflow (kombinasi mendesak × luar rencana × lewat pagu) | Konfigurasi berlipat dan mudah tidak sinkron. Kode kondisi pada langkah lebih sederhana |
| Master barang umum lintas modul | Di luar wewenang; `PBJ-DEC-022` menetapkan katalog milik Pengadaan |
| Tabel reservasi stok | `PBJ-DEC-008`: cek stok hanya dicatat, tanpa reservasi |
| FK fisik dari baris PR ke `PrcNeedPlanLine.Id` | Baris rencana berganti `Id` pada setiap revisi. Tautan memakai `NeedPlanLineKey` yang stabil |
| Tabel paket eksekusi | Milik `pemilihan-penyedia` (`PBJ-DEC-028`) |
| Enum integer untuk status | Mengikuti pola Finance Purchasing (status `string`) |
| Kolom harga di katalog | Harga berubah per waktu dan per vendor; estimasi disimpan per baris dokumen |

**Temuan untuk pemilik `Wfl` (di luar scope, tidak dikerjakan di sini):** fallback `FirstOrDefaultAsync()` pada
`WorkflowInstanceCreationService.CreateInstanceAsync` dan jenjang tertulis di kode pada
`WorkflowRoutingMatrixService.ResolveApprovalStepsAsync` berstatus `Repair`. Keduanya tidak dipakai Pengadaan.

## Amendment 30 November 2026 — tiga tahap persetujuan, visibilitas bertahap, koreksi Keuangan (`PBJ-DEC-098`..`102`)

**Tabel kepemilikan data:** tidak ada tabel baru. Tahap dibaca dari `TrxWorkflowStepInstance.StepCodeSnapshot`
(milik `Wfl`, hanya dibaca). Koreksi Keuangan disimpan sebagai `PrcDocumentHistory` aksi `FINANCE_CORRECT`.

| Class | Status | Lokasi file | Peran |
| --- | --- | --- | --- |
| `ProcurementNeedPlanService` | Diperbarui | `Areas/Corporate/ProcurementManagement/Planning/Services/` | `NeedPlanReader`, `Visible`, `ApplyView`, `DecorateAsync`, `FinanceCorrectAsync`, `GetFinanceCorrectionsAsync`, `EnsureRequesterDepartmentAsync`; membuka transaksi pada koreksi, ubah, dan hasil approval |
| `NeedPlansController` | Diperbarui | `.../Planning/Controllers/` | `GET`/`POST /{id}/finance-corrections`; `summary?view=` |
| `NeedPlanDtos` | Diperbarui | `.../Planning/DTOs/` | Angka nullable, field tahap, DTO koreksi |
| `ProcurementWorkflowDefinitionSeeder` | Diperbarui | `.../Common/Seeders/` | Langkah `PBJ-RKB-01..03`; langkah baru pada definisi existing tidak aktif |

**Status model dan migration:** tidak ada model yang berubah; tidak ada migration. **Data master awal:** definisi
`PBJ-RKB` tetap tidak aktif sampai admin mengisi role/jabatan; pada basis data existing, admin mengganti sumber
`PBJ-RKB-01` ke `DepartmentHead`, `PBJ-RKB-02` ke `FinanceOfficer`, mengisi jabatan `PBJ-RKB-03`, lalu mengaktifkan.

**Yang sengaja tidak dibuat:**

| Yang ditolak | Alasan |
| --- | --- |
| Status dokumen baru per tahap (mis. `FINANCE_REVIEW`) | Tahap sudah ada di langkah `Wfl`; status baru menambah transisi dan kontrak tanpa manfaat |
| Kolom nilai awal pada `PrcNeedPlanLine` | Butuh migration; nilai awal terbaca dari riwayat `FINANCE_CORRECT` |
| Mengubah `Wfl` agar memakai departemen dokumen untuk `DepartmentHead` | Di luar ownership; diganti penolakan `PBJ-VAL-045` |
| Physical delete rencana | `PBJ-DEC-100`: Hapus = Batalkan (soft) |

## Amendment 7 Desember 2026 — rincian per bagian dan per baris (`PBJ-DEC-145`..`147`) · `approved` (Pengguna sesi, 2026-12-07)

**Tabel kepemilikan data:** tidak ada tabel baru dan tidak ada kolom baru. Data dibaca dari `PrcNeedPlan`,
`PrcNeedPlanLine`, `MstProcurementItem` → `MstProcurementType.IsGoods`, `MstProcurementFundSource`, riwayat
`FINANCE_CORRECT` di `PrcDocumentHistory`, langkah `TrxWorkflowStepInstance` (milik `Wfl`, hanya dibaca), dan
pemakaian baris dari `ProcurementPlanQuotaService` (PR dan rencana paket). Semua milik `perencanaan-permintaan`
kecuali langkah `Wfl`.

| Class | Status | Lokasi file | Peran |
| --- | --- | --- | --- |
| `ProcurementNeedPlanBreakdownService` | Baru | `Areas/Corporate/ProcurementManagement/Planning/Services/` | `GetUnitsAsync`, `GetLinesAsync`, `GetLinesSummaryAsync`. Mengambil versi yang boleh dibaca lewat `ProcurementNeedPlanService`, mengelompokkan per bagian × tahun, menurunkan status setiap `LineKey` (`PBJ-DEC-146`), menghitung progres dari `ProcurementPlanQuotaService.GetUsageAsync`, dan mengambil catatan pembahasan dari riwayat koreksi. Baca saja; tidak membuka transaksi |
| `ProcurementNeedPlanService` | Diperbarui | `.../Planning/Services/` | Method internal baru `ResolvePlanViewAsync(user)` yang mengembalikan pembaca dan kueri `Visible` + `ApplyView(plan)` tanpa mengubah aturannya, serta `ReadCorrectionNotesAsync(planIds)` (alasan koreksi terakhir per `LineKey`). Perilaku endpoint lama tidak berubah |
| `NeedPlansController` | Diperbarui | `.../Planning/Controllers/` | `GET units`, `GET lines`, `GET lines/summary`; `[AccessPermission("ProcurementNeedPlan", "Read")]` dengan `[AccessAction]` Read yang sudah ada |
| `NeedPlanBreakdownDtos` | Baru | `.../Planning/DTOs/` | `NeedPlanBreakdownQuery` (PagedQuery), `NeedPlanUnitSummaryItem`, `NeedPlanBreakdownLineItem`, `NeedPlanBreakdownSummaryResponse` (Response) |
| `NeedPlanBreakdownStatuses` | Baru | Konstanta di `NeedPlanBreakdownDtos` atau `Common/Constants/` | `APPROVED_FULL`, `APPROVED_ADJUSTED`, `PENDING`, `NOT_APPROVED`, `REMOVED_IN_REVISION`; kelompok `APPROVED`, `PENDING`, `HISTORY`; progres `NOT_STARTED`, `PARTIAL`, `COMPLETED`; label Bahasa Indonesia |
| `ProcurementManagementServiceCollectionExtensions` | Diperbarui | `Areas/Corporate/ProcurementManagement/` | Registrasi `ProcurementNeedPlanBreakdownService` |

**Cara hitung.** (1) Ambil versi kelompok yang boleh dibaca (cakupan `view=plan`), tanpa `CANCELLED`. (2) Ambil
baris versi `APPROVED`, `SUPERSEDED`, `REJECTED`, dan `PENDING_APPROVAL` yang sudah lewat Kepala Departemen. (3) Per
`LineKey` pilih sumber: versi berlaku `APPROVED` → `APPROVED_*`; selain itu versi `PENDING_APPROVAL` → `PENDING`;
selain itu versi terakhir yang memuatnya → `NOT_APPROVED` (`REJECTED`) atau `REMOVED_IN_REVISION` (`SUPERSEDED`).
(4) Saring, hitung, urutkan, lalu potong halaman di memori. Volume per tahun = jumlah baris rencana seluruh unit
(ratusan sampai ribuan), sehingga satu kueri baris dan satu kueri pemakaian per permintaan cukup; diukur ulang di
`verify-module-readiness` bila volume naik.

**Status model dan migration:** tidak ada model yang berubah; tidak ada migration; tidak ada izin baru.
**Data master awal:** tidak ada.

**Yang sengaja tidak dibuat:**

| Yang ditolak | Alasan |
| --- | --- |
| Kolom keputusan per baris (Ditunda/Tidak disetujui) di `PrcNeedPlanLine` | `PBJ-DEC-146`: status diturunkan dari data; Keuangan tetap mengoreksi, bukan menolak baris |
| Menambah field ringkasan ke `GET /need-plans` | Satu baris ringkasan = bagian × tahun, bukan dokumen; daftar dokumen dan konsumennya tetap |
| Tabel atau view ringkasan tersimpan | Status bergantung pada langkah `Wfl` dan pemakaian PR saat itu; disimpan akan basi |
| Merangkai rincian di frontend dari `GET /{id}` per rencana | `PBJ-DEC-147`: satu request per rencana dan paginasi tidak akurat |

## Amendment 14 Desember 2026 — sebab penolakan ubah lampiran (`PBJ-DEC-152`; `PBJ-DEC-144` F-2) · `approved` (Pengguna sesi, 2026-12-15)

Status: `approved` (Pengguna sesi, 2026-12-15; jawaban "lanjutkan" atas pertanyaan approval 2026-12-15). Dasar: `PBJ-DEC-152` (approved 2026-12-14) dan
`PBJ-ASM-010` (approved 2026-12-15). Kontrak yang ikut berubah: `PBJ-PP-API` amendment 1.7, `PBJ-PP-VAL` 1.4,
`PBJ-PP-TEST` 1.6 (ketiganya approved 2026-12-15). Source acuan: backend `c07d3052a`.

**Masalah as-is.** `IProcurementDocumentAccessProvider.GetAccessAsync` hanya menjawab `None`, `Read`, atau `Edit`.
`ProcurementAttachmentService.RequireAccessAsync` mengubah setiap `Read` (saat butuh `Edit`) menjadi 409
`PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah.". Padahal `Read` punya tiga sebab: dokumen sudah
diputuskan, dokumen sedang diproses (di luar jendela unggah), atau pengguna tidak berhak mengubah dokumen yang masih
dapat diubah. **Contoh:** pemeriksa membuka SPK draf lalu mengunggah; jawabannya "sudah final", padahal SPK masih draf.

**Tabel kepemilikan data:** tidak ada tabel atau kolom baru. Tidak ada model yang berubah, tidak ada migration,
tidak ada izin baru, dan tidak ada bundel peran yang berubah.

### Rancangan

Penyedia akses tetap satu-satunya pihak yang mengenal aturan dokumennya. Layanan lampiran tetap tidak mengenal status
dokumen mana pun. Yang ditambahkan adalah satu pertanyaan lanjutan kepada penyedia, hanya pada jalur penolakan:
"mengapa pengguna ini tidak boleh mengubah?".

```mermaid
classDiagram
    class IProcurementDocumentAccessProvider {
        <<interface>>
        +string DocumentType
        +GetAccessAsync(user, documentId, ct) ProcurementDocumentAccessLevel
        +CanReadAttachmentsAsync(user, documentId, ct) bool
        +GetEditDenialAsync(user, documentId, ct) ProcurementAttachmentEditDenial
    }
    class ProcurementAttachmentEditDenial {
        <<record>>
        +ProcurementAttachmentEditDenialReason Reason
        +string Message
        +ProcurementAttachmentEditDenial Final$
    }
    class ProcurementAttachmentEditDenialReason {
        <<enum>>
        DocumentFinal
        OutsideUploadWindow
        NotPermitted
    }
    class ProcurementAttachmentService {
        -RequireAccessAsync(user, type, id, required, ct)
    }
    class ProcurementAttachmentForbiddenException
    class ProcurementAttachmentConflictException
    IProcurementDocumentAccessProvider ..> ProcurementAttachmentEditDenial
    ProcurementAttachmentEditDenial --> ProcurementAttachmentEditDenialReason
    ProcurementAttachmentService --> IProcurementDocumentAccessProvider
    ProcurementAttachmentService ..> ProcurementAttachmentForbiddenException : NotPermitted
    ProcurementAttachmentService ..> ProcurementAttachmentConflictException : DocumentFinal / OutsideUploadWindow
```

**Alur `RequireAccessAsync` sesudah amandemen:**

1. Tanya `GetAccessAsync` seperti sekarang. `None` → 404 tanpa kode (tidak berubah).
2. Tingkat cukup → lanjut (tidak berubah).
3. Butuh `Edit` tetapi hanya `Read` → tanya `GetEditDenialAsync` pada penyedia yang sama:
   - `NotPermitted` → `ProcurementAttachmentForbiddenException("PBJ-VAL-084", "Anda tidak berhak mengubah lampiran dokumen ini.")`
     → 403 dengan `errors.code`.
   - `DocumentFinal` atau `OutsideUploadWindow` → `ProcurementAttachmentConflictException("PBJ-VAL-083", denial.Message)`
     → 409 dengan `errors.code`.
4. Penolakan "ganti versi atas lampiran yang bukan versi berlaku" dan "tarik lampiran yang sudah tidak berlaku" tidak
   melewati langkah 3 dan tetap 409 `PBJ-VAL-083` dengan pesan sekarang (`PBJ-DEC-152` butir d).

**Urutan sebab (`PBJ-ASM-010`, approved 2026-12-15).** Penyedia memeriksa keadaan dokumen lebih dulu, baru hak pengguna. Dokumen yang
sudah diputuskan atau sedang diproses selalu menjawab sebab keadaan, walaupun pengguna juga tidak berhak mengubah.
`NotPermitted` hanya muncul bila dokumen berada **di dalam** jendela unggah.

**Kompatibilitas bertahap.** `GetEditDenialAsync` punya implementasi bawaan di interface yang mengembalikan
`ProcurementAttachmentEditDenial.Final` (`DocumentFinal`, pesan "Dokumen sudah final; lampiran tidak dapat diubah.").
Penyedia yang belum diperbarui tetap menjawab persis seperti sekarang. Pola ini sama dengan `CanReadAttachmentsAsync`
(bawaan `true`, `BE-PBJ-015`). Akibatnya, 17 penyedia di empat sub-modul tidak harus berubah dalam satu task.

### Penjelasan class

| Class | Status | Lokasi file | Peran |
| --- | --- | --- | --- |
| `IProcurementDocumentAccessProvider` | Diperbarui | `Areas/Corporate/ProcurementManagement/Common/Services/IProcurementDocumentAccessProvider.cs` | Method baru `Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken)` dengan implementasi bawaan `Final`. Hanya dipanggil layanan lampiran sesudah `GetAccessAsync` menjawab `Read` untuk aksi ubah. `GetAccessAsync` dan `CanReadAttachmentsAsync` tidak berubah |
| `ProcurementAttachmentEditDenialReason` | Baru (enum) | File yang sama | `DocumentFinal` = 1, `OutsideUploadWindow` = 2, `NotPermitted` = 3. Tanpa nilai bawaan; selalu diisi penyedia |
| `ProcurementAttachmentEditDenial` | Baru (record) | File yang sama | `Reason`, `Message` (Bahasa Indonesia, untuk pengguna). Pabrik statis `Final`, `OutsideWindow(string message)`, `NotPermitted`. `Message` dipakai hanya untuk sebab 409; sebab 403 memakai pesan tetap `PBJ-VAL-084` |
| `ProcurementAttachmentForbiddenException` | Baru | `Common/Services/ProcurementAttachmentService.cs`, bersebelahan dengan dua exception lampiran yang sudah ada | `(string code, string message)`; dilempar hanya untuk `PBJ-VAL-084` |
| `ProcurementAttachmentService` | Diperbarui | `Common/Services/ProcurementAttachmentService.cs` | `RequireAccessAsync` mengikuti alur di atas. Unggah, ganti versi, dan tarik memakai jalur yang sama. Baca daftar dan unduh tidak berubah. Tidak membuka transaksi baru; penolakan terjadi sebelum berkas disimpan |
| `ProcurementAttachmentsController` | Diperbarui | `Common/Controllers/ProcurementAttachmentsController.cs` | `ExecuteAsync` menangkap `ProcurementAttachmentForbiddenException` → `403` dengan `ApiResponse<object>.Fail(403, message, new { code })`. `[ProducesResponseType]` unggah dan tarik ditambah 403. Atribut `[AccessPermission("ProcurementAttachment", "Upload")]` dan `[AccessAction]` tidak berubah |
| Penyedia akses per jenis dokumen (17) | Diperbarui bertahap | Lokasi masing-masing (`Request/`, `Planning/`, `Sourcing/`, `Vendor/`, `Contract/` `Services/`) | Menimpa `GetEditDenialAsync` sesuai tabel sebab di bawah. Aturan siapa yang mendapat `Edit` **tidak** berubah |

### Tabel sebab per jenis dokumen

Sumber: penyedia akses di `c07d3052a`. "Diputuskan" = isi dokumen sudah dikunci keputusan (disetujui, ditolak,
dibatalkan, selesai, digantikan). "Sedang diproses" = dokumen menunggu langkah berikutnya dan tidak dapat diubah saat
itu. Bunyi pesan 409 ada di `PBJ-PP-VAL` 1.4 bagian 3.1.

| Jenis dokumen | Sub-modul pemilik | Jendela unggah (tidak berubah) | `DocumentFinal` | `OutsideUploadWindow` | `NotPermitted` (di dalam jendela) |
| --- | --- | --- | --- | --- | --- |
| `PBJ_PR` | `perencanaan-permintaan` | `DRAFT`, `RETURNED`; pengusul | `APPROVED`, `FULFILLED_FROM_STOCK`, `CONVERTED_TO_PACKAGE`, `REJECTED`, `CANCELLED` | `SUBMITTED`, `PENDING_APPROVAL` | Bukan pengusul |
| `PBJ_NEED_PLAN`, `PBJ_PACKAGE_PLAN`, `PBJ_BUDGET` | `perencanaan-permintaan` | `DRAFT`, `RETURNED`; siapa pun yang dapat membaca dokumen | `APPROVED`, `SUPERSEDED`, `REJECTED`, `CANCELLED` | `PENDING_APPROVAL` | Tidak terjadi (lihat catatan 1) |
| `PBJ_PACKAGE` | `pemilihan-penyedia` | `DRAFT`, `PREPARATION_RETURNED`; `ProcurementPackage : Update` | `AWARDED`, `ORDERED`, `REJECTED`, `CANCELLED` | `PREPARATION_PENDING_APPROVAL`, `READY_FOR_RFQ`, `RFQ_OPEN`, `EVALUATION`, `AWARD_PENDING_APPROVAL` | Tanpa `Update`, termasuk evaluator yang ditugaskan |
| `PBJ_RFQ` | `pemilihan-penyedia` | RFQ `DRAFT`/`SENT`/`CLOSED` dan paket `READY_FOR_RFQ`/`RFQ_OPEN`/`EVALUATION`; hak ubah RFQ/penawaran | RFQ `FAILED`/`CANCELLED`, atau paket `AWARDED`/`ORDERED`/`REJECTED`/`CANCELLED` | Paket di luar tiga status jendela dan belum diputuskan | Tanpa hak ubah RFQ/penawaran, termasuk evaluator |
| `PBJ_PACKAGE_AWARD` | `pemilihan-penyedia` | Tidak pernah | — | Selalu (jenis ini tidak menerima lampiran) | — |
| `PBJ_VENDOR_DOCUMENT` | `manajemen-vendor` | `PENDING`; pengunggah | `VERIFIED`, `REJECTED`, `CANCELLED` | — | Bukan pengunggah |
| `PBJ_VENDOR_EVALUATION` | `manajemen-vendor` | `DRAFT`; `ProcurementVendorEvaluation : Update` | `FINAL`, `SUPERSEDED`, `CANCELLED` | — | Tanpa `Update` |
| `PBJ_VENDOR_STATUS` | `manajemen-vendor` | `DRAFT`, `RETURNED`; pengusul | `APPROVED`, `REJECTED`, `CANCELLED` | `PENDING_APPROVAL` | Bukan pengusul |
| `PBJ_CONTRACT` | `kontrak-pelaksanaan` | `DRAFT`, `RETURNED`, `ACTIVE`; `ProcurementContract : Update` (`PBJ-DEC-142`) | `COMPLETED`, `TERMINATED`, `REJECTED` | `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL` | Tanpa `Update` |
| `PBJ_CONTRACT_ADDENDUM` | `kontrak-pelaksanaan` | Addendum `DRAFT`/`RETURNED` dan kontrak `ACTIVE`; `ProcurementContractAddendum : Update` | Addendum `APPROVED`/`REJECTED`, atau kontrak `COMPLETED`/`TERMINATED`/`REJECTED` | Addendum `PENDING_APPROVAL`, atau kontrak menunggu persetujuan penyelesaian/pemutusan | Tanpa `Update` |
| `PBJ_INSPECTION` | `kontrak-pelaksanaan` | Pemeriksaan `RECORDED` dan kontrak belum final; `ProcurementInspection : Create` (`PBJ-DEC-143`) | Pemeriksaan `CANCELLED`, atau kontrak `COMPLETED`/`TERMINATED`/`REJECTED` | — | Tanpa `Create` |
| `PBJ_NCR` | `kontrak-pelaksanaan` | NCR `OPEN` dan kontrak belum final; `ProcurementNonConformance : Create` (`PBJ-DEC-143`) | NCR `CLOSED`, atau kontrak `COMPLETED`/`TERMINATED`/`REJECTED` | — | Tanpa `Create` |
| `PBJ_BAST`, `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION` | `kontrak-pelaksanaan` | Tidak pernah | — | Selalu (jenis ini tidak menerima lampiran) | — |

**Catatan 1 — rencana, rencana paket, pagu.** Penyedia ketiganya memberi `Edit` kepada siapa pun yang dapat membaca
dokumen `DRAFT`/`RETURNED` (pengguna unit sendiri, dan pemegang `Update` + `ReadAllUnits` sesuai `PBJ-DEC-100`). Jadi
sebab `NotPermitted` tidak pernah muncul untuk ketiganya. Menambah syarat izin ubah di sana berarti mengubah siapa
yang boleh melampirkan; itu di luar `PBJ-DEC-152` dan tidak dilakukan di amandemen ini.

**Catatan 2 — "Diputuskan" untuk lampiran tidak sama dengan `ProcurementStatuses.PurchaseRequest.Final`.** Himpunan
`Final` PR di kode (`REJECTED`, `CANCELLED`, `FULFILLED_FROM_STOCK`) dipakai untuk siklus hidup: PR `APPROVED` atau
`CONVERTED_TO_PACKAGE` masih dapat berpindah status. Untuk lampiran, PR yang sudah disetujui sudah terkunci isinya,
sehingga dijawab "Dokumen sudah final" (`PBJ-DEC-152`, contoh PR disetujui). Penyedia PR **tidak** boleh memakai
himpunan `Final` siklus hidup untuk sebab ini.

**Catatan 3 — pemeriksaan yang dibatalkan.** Pemeriksaan `CANCELLED` termasuk `DocumentFinal`, sehingga pesannya tetap
"Dokumen sudah final; lampiran tidak dapat diubah." sesuai `PBJ-DEC-152` butir b. Temuan `kontrak-pelaksanaan`
G-09 (`FE-PBJ-KP-010` P7, P8) menilai sebab itu "kurang tepat". Bila pemilik menginginkan pesan "Pemeriksaan sudah
dibatalkan", keadaan itu harus dipindah ke `OutsideUploadWindow` saat approval amandemen ini. **Diputuskan 2026-12-15:** pemilik
menyetujui amandemen seperti tertulis, sehingga pemeriksaan `CANCELLED` tetap `DocumentFinal`.

### Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
| --- | --- |
| Mengganti tipe kembalian `GetAccessAsync` menjadi objek berisi tingkat dan sebab | Memaksa 17 penyedia dan `ProcurementApprovalTimelineService` berubah dalam satu task; tingkat hak juga dipakai linimasa persetujuan yang tidak butuh sebab |
| Penyedia melempar exception sendiri | Peta galat ke HTTP harus tetap di satu tempat (layanan dan controller lampiran `Common`) |
| Tingkat hak keempat (`ReadOnlyWindowClosed` dan sejenisnya) di enum `ProcurementDocumentAccessLevel` | Mencampur "boleh apa" dengan "mengapa tidak"; pembanding `access < required` di layanan menjadi rapuh |
| Kode validasi berbeda per jenis dokumen | `PBJ-DEC-152` menetapkan satu kode per sebab (`083`, `084`); pembeda per jenis cukup di pesan |
| Mengubah siapa yang mendapat `Edit` | Di luar `PBJ-DEC-152`; perubahan hak dicatat sebagai keputusan terpisah bila dibutuhkan |

**Pengiriman.** Perubahan `Common` dan empat penyedia `perencanaan-permintaan` adalah inti `BE-PBJ-018`. Penyedia
milik sub-modul lain dapat menyusul di task sub-modul pemiliknya tanpa merusak perilaku sekarang, berkat implementasi
bawaan. Penempatan task diputuskan `plan-module-delivery`.

## Amendment 17 Desember 2026 — pemeriksaan isian Jumlah dan Harga Perkiraan (`PBJ-DEC-154`) · `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`)

Status: `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`). Dikerjakan task `BE-PBJ-020` (roadmap backend revisi 6).

Dasar: `PBJ-DEC-154` (approved 2026-12-17) dan kriteria penerimaan `PBJ-AC-051`. Kontrak yang ikut berubah:
`PBJ-PP-VAL` 1.5 bagian 1.1, `PBJ-PP-API` 1.9, dan `PBJ-PP-TEST` 1.8. Ketiganya `approved` (`PBJ-DEC-155`). Source acuan:
backend `14a8e3177`.

**Masalah as-is.**

- Pemeriksaan isian Jumlah dan Harga tersebar di empat service, dan cakupannya berbeda-beda.
  `ProcurementPurchaseRequestService` memeriksa `PBJ-VAL-002`, `003`, dan `004` saat Simpan.
  `ProcurementNeedPlanService` hanya memeriksa `002` dan `004`, di Simpan dan di koreksi Keuangan.
  `ProcurementPackagePlanService` hanya memeriksa `050`. `ProcurementPurchaseRequestVerificationService` hanya
  memeriksa `020`.
- Tidak ada yang memeriksa banyaknya desimal, sen, atau kapasitas kolom.
- `SubmitAsync` rencana kebutuhan tidak memeriksa ulang baris.

**Tabel kepemilikan data.** Tidak ada tabel atau kolom baru. Tidak ada model yang berubah, tidak ada migration, tidak
ada izin baru, dan tidak ada bundel peran yang berubah. Kapasitas kolom diambil dari model yang ada (`numeric(18,4)`
dan `numeric(18,2)`, kamus data bagian 3 dan 4).

### Rancangan

Satu kelas statis baru memegang aturan isian dan angka kapasitas. Empat service memanggilnya. Kelas itu tidak
melempar exception. Ia mengembalikan kode, pesan, dan nomor baris, lalu setiap service melempar exception area-nya
sendiri: `ProcurementPlanningValidationException` atau `ProcurementRequestValidationException`. Dengan begitu,
peta galat ke HTTP tetap di controller masing-masing, sama seperti sekarang.

```mermaid
classDiagram
    class ProcurementLineValueRules {
        <<static>>
        +decimal MaxQuantity
        +decimal MaxUnitPrice
        +decimal MaxAmount
        +CheckQuantity(no, quantity, isDecimalAllowed, measurementName) LineValueViolation?
        +CheckUnitPrice(no, unitPrice) LineValueViolation?
        +CheckLineAmount(no, quantity, unitPrice, out amount) LineValueViolation?
        +CheckDocumentTotal(total) LineValueViolation?
    }
    class LineValueViolation {
        <<record>>
        +string Code
        +string Message
        +int? LineNo
    }
    ProcurementNeedPlanService ..> ProcurementLineValueRules
    ProcurementPurchaseRequestService ..> ProcurementLineValueRules
    ProcurementPurchaseRequestVerificationService ..> ProcurementLineValueRules
    ProcurementPackagePlanService ..> ProcurementLineValueRules
    ProcurementLineValueRules ..> LineValueViolation
```

Nama method pada diagram adalah usulan. Builder boleh menyesuaikannya dengan pola source, asalkan aturan dan
urutannya tetap sama dengan `PBJ-PP-VAL` 1.5.

### Penjelasan class

| Class | Status | Lokasi file | Fungsi utama | Dipanggil oleh | Transaksi DB |
| --- | --- | --- | --- | --- | --- |
| `ProcurementLineValueRules` (+ record `LineValueViolation`) | Baru | `Areas/Corporate/ProcurementManagement/Common/Services/ProcurementLineValueRules.cs` (usulan; sejajar dengan `ProcurementPeriodFilter.cs` yang juga statis) | Aturan `PBJ-VAL-003`, `013`, `014`, `015`; angka kapasitas; hitung nilai baris tanpa luapan | Empat service di bawah | Tidak |
| `ProcurementNeedPlanService` | Diperbarui | `Planning/Services/ProcurementNeedPlanService.cs` | `ValidateLinesAsync` memanggil aturan baru dan memeriksa total rencana. Pemeriksaan koreksi Keuangan juga memanggil aturan baru dan memeriksa total sesudah koreksi. `SubmitAsync` memeriksa ulang baris tersimpan | Controller `NeedPlansController` | Seperti sekarang |
| `ProcurementPurchaseRequestService` | Diperbarui | `Common/Services/ProcurementPurchaseRequestService.cs` | `ValidateLinesAsync` memanggil aturan baru, mengisi `lineNo` di `002` dan `003`, dan memeriksa total PR. `ValidateSubmissionAsync` memeriksa ulang baris tersimpan | `PurchaseRequestsController` | Seperti sekarang |
| `ProcurementPurchaseRequestVerificationService` | Diperbarui | `Common/Services/ProcurementPurchaseRequestVerificationService.cs` | Catat cek stok memeriksa `003`, `013`, dan kapasitas Jumlah. Butir ini disetujui `PBJ-DEC-155` butir b | `PurchaseRequestVerificationsController` | Seperti sekarang |
| `ProcurementPackagePlanService` | Diperbarui | `Planning/Services/ProcurementPackagePlanService.cs` | `ValidateLinesAsync` memeriksa `003` dan `013` atas alokasi memakai satuan barang baris rencana, memeriksa nilai alokasi baris, dan memeriksa nilai rencana paket. Ajukan memeriksa ulang | `PackagePlansController` | Seperti sekarang |
| `ProcurementPlanConsolidationService` | Diperbarui | `Planning/Services/ProcurementPlanConsolidationService.cs` | Mengisi `PlanConsolidationRow.IsDecimalAllowed` | `PlanConsolidationsController` | Tidak |
| DTO response baris | Diperbarui | `Planning/DTOs/NeedPlanDtos.cs` (`NeedPlanLineResponse`), `Request/DTOs/PurchaseRequestDtos.cs` (`PurchaseRequestLineResponse`), `Planning/DTOs/PackagePlanDtos.cs` (`PackagePlanLineResponse`, `PlanConsolidationRow`) | Satu field `bool IsDecimalAllowed` dari `MstMeasurement.IsDecimalAllowed`, aditif | Pemetaan response di service pemilik | — |

Lokasi `ProcurementPurchaseRequestService.cs` dan `ProcurementPurchaseRequestVerificationService.cs` di
`Common/Services/` adalah keadaan source sekarang. Kedua kelas melayani controller `Request`. Penyimpangan ini dicatat
sebagai utang teknis yang sudah ada. Amandemen ini tidak memindahkannya.

### Urutan pemeriksaan per baris

1. Aturan yang sudah ada sebelum aturan nilai, misalnya `PBJ-VAL-005` dan `044`.
2. `PBJ-VAL-002` untuk Jumlah > 0, atau `050` untuk alokasi.
3. `PBJ-VAL-003`, lalu `013`.
4. `PBJ-VAL-004`, lalu `014`.
5. `PBJ-VAL-015` untuk Jumlah, lalu Harga, lalu nilai baris.
6. Aturan lain yang sudah ada sesudahnya, misalnya `PBJ-VAL-047`, `048`, dan sisa `050`.

Setelah semua baris lolos, total dokumen diperiksa (`PBJ-VAL-015` tanpa `lineNo`).

**Nilai baris tanpa luapan.** Langkahnya sebagai berikut:

1. Bila Jumlah = 0 atau Harga = 0, nilai baris = 0.
2. Bila Harga > `MaxAmount` ÷ Jumlah, tolak `PBJ-VAL-015`. Perkalian tidak dihitung.
3. Bila lolos, hitung `Math.Round(Jumlah × Harga, 2, MidpointRounding.AwayFromZero)` seperti as-is.
4. Bandingkan hasil langkah 3 dengan `MaxAmount`, karena pembulatan dapat menaikkan nilai tepat di ambang batas.

Rumus pembulatan nilai baris tidak berubah. Kelas aturan mengembalikan nilai baris yang sudah dihitung, supaya service
tidak menghitung dua kali dengan cara berbeda.

**Banyaknya desimal.** Dihitung dari `decimal` setelah nol di belakang dibuang. Contoh: 0,1250 dihitung 3 desimal.
Cara ini tidak membulatkan apa pun.

### Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
| --- | --- |
| `[Range]` atau `[RegularExpression]` di DTO request | Model binding akan menjawab 400 dengan bentuk galat berbeda, tanpa `errors.code` dan `lineNo`. Kontrak meminta 422 berkode |
| `CHECK` constraint baru di database | Butuh migration. Data lama yang melanggar akan menggagalkan migration, padahal `PBJ-DEC-154` butir (g) melarang perubahan data lama |
| Membulatkan atau memotong Jumlah ke 4 desimal di server | Melanggar `PBJ-DEC-154` butir (f) |
| Kode `PBJ-VAL` terpisah untuk setiap nilai kapasitas | Satu kode per sebab, pembeda di pesan, mengikuti pola `PBJ-DEC-152` |
| Memeriksa baris saat membuat versi revisi | Request tidak membawa baris. Menolak di sini menghalangi perbaikan data lama |
| Memeriksa pagu (`budgets`) | Di luar `PBJ-DEC-154` |

**Pengiriman.** Backend dikerjakan `BE-PBJ-020`, sedangkan layar dikerjakan `FE-PBJ-014` sesudahnya (roadmap revisi 6).
