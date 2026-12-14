# Kontrak & Pelaksanaan — Arsitektur Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2, sub-modul `kontrak-pelaksanaan` (`PBJ-KP`) |
| Status | **`approved`** — pengguna sesi, 3 Desember 2026 (`PBJ-DEC-140`); usulan bagian 13 dikonfirmasi `PBJ-DEC-132`..`139` |
| Masukan | `PBJ-DEC-109`..`131`; keputusan modul yang berlaku (`PBJ-DEC-001`, `007`, `009`, `011`, `012`, `013`, `024`, `044`, `054`, `070`, `074`, `077`, `079`, `084`, `090`); `PBJ-AC-038`..`045`; penilaian kelengkapan revisi 8 bagian 13; capability map revisi 3 bagian 8 |
| Arsitektur domain | `DOMAIN_ARCHITECTURE_NOT_RUN`: kemampuan administratif tanpa data klinis maupun tagihan pasien; batas lintas konteks sudah diputuskan eksplisit (`PBJ-DEC-001`, `044`, `109`, `117`, `124`) |
| SHA | BE `b6e8a7af` (branch `sukmagp`), FE `9e5b174e2` (branch `sukmagpV2`) |
| Prasyarat implementasi | (1) Baris registry `ProcurementManagement / Contract` (`Prc`) `ACTIVE` sejak 3 Desember 2026 (`PBJ-DEC-141`). (2) Empat metode baca/tulis di `pemilihan-penyedia` (`contracts/integration-contract.md` bagian 2) |

> Nama folder `Contract`, entity `PrcContract*`, `PrcInspection*`, `PrcBast`, `PrcNonConformance`, dan master
> `MstProcurementContractTypeRule` sah sejak registry memuat submodule `Contract` (`PBJ-DEC-141`). Butir yang semula bertanda
> usulan sudah disetujui; bagian 13 memetakan setiap usulan ke keputusannya.

## 1. Batas konteks, aggregate, dan invariant

| Aggregate | Root + anak | Isi | Invariant utama |
| --- | --- | --- | --- |
| Kontrak | `PrcContract` + `PrcContractUnit` + `PrcContractItem` + `PrcContractStage` + `PrcContractStageItem` + `PrcContractTerm` | SPK atau Kontrak satu paket `ORDERED`: barang dan nilai, jadwal bertahap, termin | Paket `ORDERED` (`PBJ-DEC-111`); satu kontrak hidup per paket (`PBJ-DEC-122`, `130`); nilai awal = nilai penetapan (`PBJ-DEC-115`); nilai kontrak = Σ nilai barang; Σ kuantitas tahap per barang = kuantitas barang (barang) atau Σ nilai tahap = nilai kontrak (jasa) (`PBJ-DEC-129`); Σ termin berlaku = nilai kontrak (`PBJ-DEC-012`) |
| Perubahan jadwal | `PrcContractScheduleChange` | Jejak tanggal janji tahap | Perubahan manual tidak melewati tanggal akhir kontrak; lewat itu wajib addendum waktu (`PBJ-DEC-119`) |
| Addendum | `PrcContractAddendum` + `PrcContractAddendumItem` | Usulan perubahan nilai, waktu, lingkup beserta jadwal dan termin baru | Satu addendum berjalan per kontrak (disetujui `PBJ-DEC-137`); kuantitas baru ≥ kuantitas yang sudah ber-BAST; termin usulan Σ = nilai usulan; diterapkan hanya saat disetujui (`PBJ-DEC-116`) |
| Kendala | `PrcContractIssue` | Catatan kendala pelaksanaan | Tidak mengubah status kontrak (disetujui `PBJ-DEC-136`) |
| Pemeriksaan | `PrcInspection` + `PrcInspectionItem` + `PrcBast` | Pemeriksaan satu kiriman/tahap, hasilnya, dan BAST bila ada yang diterima | Kontrak `ACTIVE`; pemeriksa ≠ pencatat kontrak (`PBJ-DEC-122`); barang wajib nomor GR, unik per paket (`PBJ-DEC-113`); diterima + ditolak = diterima kirim; Σ diterima ≤ kuantitas kontrak |
| NCR | `PrcNonConformance` | Ketidaksesuaian Kritis/Minor dan tindak lanjutnya | Ditutup pemeriksa dengan catatan (`PBJ-DEC-120`) |
| Konfigurasi | `MstProcurementContractTypeRule` | Aturan SPK vs Kontrak per metode dan batas nilai | Rentang aturan aktif dengan metode sama tidak tumpang tindih (`PBJ-DEC-112`) |

**Status akhir paket.** Keputusan `PBJ-DEC-121` dan `126` menyebut paket "Selesai" dan "Selesai sebagian". Desain ini menyimpannya
pada **kontrak** (`COMPLETED`, `TERMINATED`), bukan menambah status ke `PrcPackage` milik `pemilihan-penyedia`; status paket tetap
`ORDERED`, status akhir `pemilihan-penyedia` (`BE-PBJ-PS-014` D-4). Layar paket menampilkan "Status pelaksanaan" dari kontrak hidupnya.
Disetujui `PBJ-DEC-132`.

**Transaksi.** Setiap aksi tulis satu `SaveChanges`. Penerap status `Wfl` berjalan di transaksi `Wfl` (pola `ProcurementWorkflowLifecycleHandler`);
penyesuaian komitmen pagu ikut transaksi yang sama lewat service pemilik (`ProcurementAwardService.ReallocateCommitmentAsync`,
yang memanggil `ProcurementBudgetCommitmentService.CommitAsync`). Bila garis pagu tidak ada, penerapan ditunda dengan galat sinkron
(pola `PBJ-DEC-094`).

## 2. Kepemilikan data sub-modul ini

Tabel kepemilikan seluruh modul ada di `../02-module-map.md` bagian 2. Ringkas untuk sub-modul ini:

| Kelompok data | Pemilik | Cara dipakai di sini |
| --- | --- | --- |
| Kontrak, jadwal, termin, addendum, kendala, pemeriksaan, BAST, NCR, aturan SPK/Kontrak | `kontrak-pelaksanaan` | Dibuat di sini (15 tabel baru) |
| Paket, penetapan, barang paket, sumber baris PR | `pemilihan-penyedia` | Dibaca lewat `GetOrderedAsync`/`ListOrderedAsync`; komitmen penetapan diubah lewat `ReallocateCommitmentAsync` (bagian 2 integrasi). **Tidak** menulis tabel `PrcPackage*` |
| Pagu dan komitmen | `perencanaan-permintaan` | Lewat service `pemilihan-penyedia` di atas; tidak dipanggil langsung |
| Lampiran, riwayat, cakupan unit, gateway `Wfl`, linimasa | `perencanaan-permintaan` (`Common`) | Jenis dokumen baru, penyedia akses, aturan kategori |
| Vendor (`MstSupplier`) | Administrator Master Data | FK baca; status blokir tidak menghentikan kontrak berjalan (`PBJ-DEC-054`) |
| PO, GR, faktur, pembayaran | BLM / Finance | Nomor PO disalin dari paket; nomor GR dicatat manual (`PBJ-DEC-113`); status bayar dibaca bila tersedia (`PBJ-DEC-118`) |
| Register aset | AssetManagement | Tidak disentuh (`PBJ-DEC-124`) |

## 3. Class diagram

### 3.1 Konfigurasi

```mermaid
classDiagram
    class MstProcurementContractTypeRule {
        +Guid Id
        +string RuleCode
        +string ContractType
        +Guid? MethodId
        +decimal? MinContractValue
        +decimal? MaxContractValue
        +bool IsSample
        +string? Description
        +bool IsActive
    }
    class MstProcurementMethod {
        <<Sudah ada, pemilihan-penyedia>>
    }
    MstProcurementContractTypeRule --> MstProcurementMethod : MethodId (opsional)
```

### 3.2 Kontrak, termin, addendum

```mermaid
classDiagram
    class PrcContract {
        +Guid Id
        +string? ContractNumber
        +string ContractType
        +Guid PackageId
        +Guid AwardId
        +Guid SupplierId
        +string Status
        +decimal OriginalValue
        +decimal CurrentValue
        +DateOnly StartDate
        +DateOnly EndDate
        +Guid RecordedByUserId
        +Guid RowVersion
    }
    class PrcContractUnit { +Guid ContractId +Guid DepartmentId }
    class PrcContractItem { +Guid PackageItemId +decimal CurrentQuantity +decimal UnitPrice +decimal CurrentAmount }
    class PrcContractStage { +int StageNo +DateOnly PromisedDate +string? Description +decimal? StageValue +decimal? ProgressPercent }
    class PrcContractStageItem { +Guid ContractItemId +decimal Quantity }
    class PrcContractScheduleChange { +DateOnly OldPromisedDate +DateOnly NewPromisedDate +string Source }
    class PrcContractTerm { +int TermNo +decimal Amount +string ConditionType +int? ConditionBastCount +string Status }
    class PrcContractAddendum { +string? AddendumNumber +decimal ProposedValue +DateOnly? NewEndDate +bool IsOverBudget +string Status }
    class PrcContractAddendumItem { +Guid ContractItemId +decimal NewQuantity +decimal NewUnitPrice }
    class PrcContractIssue { +DateOnly IssueDate +string Description +string Status }
    class PrcPackage { <<Sudah ada, pemilihan-penyedia>> }
    class PrcPackageAward { <<Sudah ada, pemilihan-penyedia>> }
    PrcContract --> PrcPackage
    PrcContract --> PrcPackageAward
    PrcContract "1" *-- "1..*" PrcContractUnit
    PrcContract "1" *-- "1..*" PrcContractItem
    PrcContract "1" *-- "1..*" PrcContractStage
    PrcContractStage "1" *-- "0..*" PrcContractStageItem
    PrcContractStage "1" *-- "0..*" PrcContractScheduleChange
    PrcContract "1" *-- "1..*" PrcContractTerm
    PrcContract "1" *-- "0..*" PrcContractAddendum
    PrcContractAddendum "1" *-- "0..*" PrcContractAddendumItem
    PrcContract "1" *-- "0..*" PrcContractIssue
```

### 3.3 Pemeriksaan, BAST, NCR

```mermaid
classDiagram
    class PrcInspection {
        +Guid Id
        +string InspectionNumber
        +Guid ContractId
        +Guid PackageId
        +Guid? StageId
        +string InspectionType
        +string? GoodsReceiptNumber
        +string? ServiceResult
        +Guid InspectorUserId
        +string Status
    }
    class PrcInspectionItem { +Guid ContractItemId +decimal ReceivedQuantity +decimal AcceptedQuantity +decimal RejectedQuantity }
    class PrcBast { +string BastNumber +int BastSequence +DateOnly BastDate +string ReceiverName +string ProcurementOfficerName +string Status }
    class PrcNonConformance { +string NcrNumber +string Severity +string FollowUpType +string Status }
    PrcInspection "1" *-- "0..*" PrcInspectionItem
    PrcInspection "1" -- "0..1" PrcBast
    PrcInspection "1" -- "0..*" PrcNonConformance
```

### 3.4 Service dan controller

```mermaid
classDiagram
    class ProcurementContractsController
    class ProcurementContractAddendaController
    class ProcurementInspectionsController
    class ProcurementBastsController
    class ProcurementNonConformancesController
    class ProcurementContractTypeRulesController
    class ProcurementContractService
    class ProcurementContractApprovalService
    class ProcurementContractMonitoringService
    class ProcurementContractAddendumService
    class ProcurementInspectionService
    class ProcurementNonConformanceService
    class ProcurementContractTypeRuleService
    class ProcurementContractAccessProvider
    class ProcurementPackageService { <<pemilihan-penyedia>> }
    class ProcurementAwardService { <<pemilihan-penyedia>> }
    ProcurementContractsController --> ProcurementContractService
    ProcurementContractsController --> ProcurementContractApprovalService
    ProcurementContractsController --> ProcurementContractMonitoringService
    ProcurementContractAddendaController --> ProcurementContractAddendumService
    ProcurementInspectionsController --> ProcurementInspectionService
    ProcurementBastsController --> ProcurementInspectionService
    ProcurementNonConformancesController --> ProcurementNonConformanceService
    ProcurementContractTypeRulesController --> ProcurementContractTypeRuleService
    ProcurementContractService --> ProcurementPackageService : GetOrderedAsync / ListOrderedAsync
    ProcurementContractAddendumService --> ProcurementAwardService : Preview/ReallocateCommitmentAsync
    ProcurementContractApprovalService --> ProcurementAwardService : ReallocateCommitmentAsync (pemutusan)
```

## 4. Penjelasan class

Semua model mewarisi `IdentityModel`. Lokasi relatif `Areas/Corporate/ProcurementManagement/`.

### 4.1 Model

| Class | Status | Lokasi file | Kegunaan |
| --- | --- | --- | --- |
| `MstProcurementContractTypeRule` | Baru | `MasterData/Models/MstProcurementContractTypeRule.cs` | Aturan SPK vs Kontrak per metode (opsional) dan rentang nilai `Min < nilai ≤ Max` (`PBJ-DEC-112`) |
| `PrcContract` | Baru | `Contract/Models/PrcContract.cs` | Kepala SPK/Kontrak: paket, penetapan, vendor, jenis, data minimum (`PBJ-DEC-128`), nilai awal dan berlaku, status, tiga instance `Wfl` (persetujuan, penyelesaian dengan pengecualian, pemutusan) |
| `PrcContractUnit` | Baru | `Contract/Models/PrcContractUnit.cs` | Salinan unit sumber paket saat kontrak dibuat; dasar cakupan unit tanpa membaca tabel `pemilihan-penyedia` |
| `PrcContractItem` | Baru | `Contract/Models/PrcContractItem.cs` | Barang/jasa kontrak dari barang paket: kuantitas awal dan berlaku, harga satuan akhir (termasuk PPN, `PBJ-DEC-084`), nilai |
| `PrcContractStage` | Baru | `Contract/Models/PrcContractStage.cs` | Tahap jadwal: tanggal janji; uraian, nilai tahap, dan persen progres untuk jasa |
| `PrcContractStageItem` | Baru | `Contract/Models/PrcContractStageItem.cs` | Barang dan kuantitas yang dijanjikan pada satu tahap (barang) |
| `PrcContractScheduleChange` | Baru | `Contract/Models/PrcContractScheduleChange.cs` | Jejak perubahan tanggal janji: manual (beralasan) atau dari addendum |
| `PrcContractTerm` | Baru | `Contract/Models/PrcContractTerm.cs` | Termin: tanggal rencana, nilai, syarat (jumlah BAST atau tanggal), status syarat |
| `PrcContractAddendum` | Baru | `Contract/Models/PrcContractAddendum.cs` | Usulan addendum: jenis perubahan, alasan, tanggal akhir baru, nilai usulan, jadwal dan termin usulan (`jsonb`), penanda melewati pagu, status, instance `Wfl` |
| `PrcContractAddendumItem` | Baru | `Contract/Models/PrcContractAddendumItem.cs` | Kuantitas dan harga satuan baru per barang kontrak |
| `PrcContractIssue` | Baru | `Contract/Models/PrcContractIssue.cs` | Kendala pelaksanaan |
| `PrcInspection` | Baru | `Contract/Models/PrcInspection.cs` | Pemeriksaan satu kiriman (barang, nomor GR) atau satu tahap pekerjaan (jasa) |
| `PrcInspectionItem` | Baru | `Contract/Models/PrcInspectionItem.cs` | Kuantitas dikirim, diterima, ditolak per barang |
| `PrcBast` | Baru | `Contract/Models/PrcBast.cs` | BAST dari pemeriksaan yang ada barang/pekerjaan diterima; urutan ke-n per kontrak; penerima unit dan petugas Pengadaan |
| `PrcNonConformance` | Baru | `Contract/Models/PrcNonConformance.cs` | NCR Kritis/Minor dari pemeriksaan, tindak lanjut, penutupan |
| `PrcPackage`, `PrcPackageItem`, `PrcPackageAward` | Sudah ada | `Sourcing/Models/` | Dibaca lewat service `pemilihan-penyedia`; FK fisik dari tabel kontrak (`RESTRICT`) |

### 4.2 Service

| Class | Status | Lokasi | Fungsi | Dipanggil | Transaksi |
| --- | --- | --- | --- | --- | --- |
| `ProcurementContractTypeRuleService` | Baru | `MasterData/Services/` | Sembilan operasi master; resolusi aturan untuk paket (metode khusus menang atas umum) | Controller master, `ProcurementContractService` | Satu `SaveChanges` |
| `ProcurementContractService` | Baru | `Contract/Services/` | Paket siap kontrak, buat/ubah draf (salin barang dari paket, validasi jadwal dan termin), detail, daftar, cakupan unit, harga tertutup | `ProcurementContractsController` | Satu `SaveChanges` |
| `ProcurementContractApprovalService` | Baru | `Contract/Services/` | Ajukan/tarik/sinkron ulang kontrak; ajukan penyelesaian dan pemutusan; empat penerap status `Wfl` (`PBJ_CONTRACT`, `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION`; addendum di service addendum) | Controller, `ProcurementWorkflowLifecycleHandler` | Transaksi `Wfl` saat penerapan; nomor dialokasikan sebelum `Wfl` (pola `BE-PBJ-PS-008` D-4) |
| `ProcurementContractMonitoringService` | Baru | `Contract/Services/` | Daftar pesanan, tahap, keterlambatan (dihitung), perubahan jadwal, progres jasa, kendala; ubah jadwal manual | Controller | Satu `SaveChanges` |
| `ProcurementContractAddendumService` | Baru | `Contract/Services/` | Draf, ajukan (pratinjau komitmen → kondisi `PBJ_OVER_BUDGET`), tarik, sinkron ulang, penerap `PBJ_CONTRACT_ADDENDUM` (terapkan barang, jadwal, termin, nilai; realokasi komitmen) | Controller, lifecycle handler | Transaksi `Wfl` saat penerapan |
| `ProcurementInspectionService` | Baru | `Contract/Services/` | Catat pemeriksaan + BAST + NCR awal dalam satu simpan; batalkan pemeriksaan/BAST; hitung ulang status syarat termin | `ProcurementInspectionsController`, `ProcurementBastsController` | Satu `SaveChanges` |
| `ProcurementNonConformanceService` | Baru | `Contract/Services/` | Catat NCR susulan, tutup NCR, daftar | Controller | Satu `SaveChanges` |
| `ProcurementContractAccessProvider` | Baru | `Contract/Services/` | `IProcurementDocumentAccessProvider` untuk 7 jenis dokumen; `IProcurementAttachmentCategoryPolicy` untuk kategori arsip | `ProcurementAttachmentService`, `ProcurementApprovalTimelineService` | — |
| `ProcurementApprovalTimelineService` | Diperbarui | `Common/Services/` | Cabang `switch` untuk 4 jenis dokumen kontrak | — | — |
| `ProcurementPackageService`, `ProcurementAwardService` | Diperbarui (`pemilihan-penyedia`) | `Sourcing/Services/` | Empat metode integrasi baru (`contracts/integration-contract.md` bagian 2) | Service kontrak | Ikut transaksi pemanggil |

### 4.3 Controller

Semua controller memakai `[AccessController(ProcurementPermissions.ContractModuleCode, …)]` (`CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`),
`[AccessAction]` dan `[AccessPermission]` pada setiap aksi. Rincian endpoint di `contracts/api-contract.md`.

| Controller | Status | Lokasi | Resource |
| --- | --- | --- | --- |
| `ProcurementContractsController` | Baru | `Contract/Controllers/` | `ProcurementContract` |
| `ProcurementContractAddendaController` | Baru | `Contract/Controllers/` | `ProcurementContractAddendum` |
| `ProcurementInspectionsController` | Baru | `Contract/Controllers/` | `ProcurementInspection` |
| `ProcurementBastsController` | Baru | `Contract/Controllers/` | `ProcurementInspection` |
| `ProcurementNonConformancesController` | Baru | `Contract/Controllers/` | `ProcurementNonConformance` |
| `ProcurementContractTypeRulesController` | Baru | `MasterData/Controllers/` | `ProcurementContractTypeRule` |

### 4.4 DTO dan enum

| DTO | Jenis | Isi utama |
| --- | --- | --- |
| `ContractQuery`, `ContractStageQuery`, `ContractTermQuery`, `ContractIssueQuery`, `ScheduleChangeQuery`, `AddendumQuery`, `InspectionQuery`, `BastQuery`, `NonConformanceQuery` | PagedQuery | `search`, status, `startDate`/`endDate`/`customPeriod`, 1–2 saringan relevan, halaman (`PBJ-FE-004`) |
| `CreateContractRequest` / `UpdateContractRequest` | Create / Update | `packageId` (buat), `documentNumber`, `signedDate`, `startDate`, `endDate`, penanda tangan, `termsSummary`, `stages[]`, `terms[]`, `expectedRowVersion` (ubah) |
| `ContractResponse` | Response | Kepala, barang, tahap (status dan keterlambatan dihitung), termin, addendum, BAST, NCR, kendala, `canViewPrice`; nilai `null` tanpa `ReadPrice` (`PBJ-DEC-131`) |
| `RescheduleStageRequest`, `UpdateStageProgressRequest`, `CreateIssueRequest`, `UpdateIssueRequest` | Update | Tanggal baru + alasan; persen progres + catatan; kendala |
| `CompleteContractRequest`, `TerminateContractRequest` | Status | `reason`, `expectedRowVersion` |
| `CreateAddendumRequest` / `UpdateAddendumRequest` | Create / Update | `contractId`, `changesValue`/`changesTime`/`changesScope`, `reason`, `newEndDate`, `items[]`, `stages[]`, `terms[]` |
| `RecordInspectionRequest` | Create | `contractId`, `stageId`, `inspectionType`, `goodsReceiptNumber`, `inspectedAt`, `items[]`, `serviceResult`, `notes`, `bast{}`, `nonConformances[]` |
| `CancelInspectionRequest`, `CloseNonConformanceRequest`, `CreateNonConformanceRequest` | Status / Create | Alasan; catatan penutupan; NCR susulan |
| `PurchasingReferenceItem` | Response | Nomor PO (paket) dan nomor GR (pemeriksaan) untuk tampilan baca (`PBJ-DEC-125`) |

| Enum (konstanta string) | Nilai |
| --- | --- |
| Jenis kontrak | `SPK`, `CONTRACT` |
| Status kontrak | `DRAFT`, `PENDING_APPROVAL`, `RETURNED`, `ACTIVE`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `COMPLETED`, `TERMINATED`, `REJECTED` |
| Status addendum | `DRAFT`, `PENDING_APPROVAL`, `RETURNED`, `APPROVED`, `REJECTED` |
| Syarat termin | `BAST_COUNT`, `DATE` |
| Status termin | `PLANNED`, `CONDITION_MET`, `NOT_APPLICABLE` |
| Sumber perubahan jadwal | `MANUAL`, `ADDENDUM` |
| Jenis pemeriksaan | `GOODS`, `SERVICE` |
| Hasil jasa | `ACCEPTED`, `ACCEPTED_WITH_NOTES`, `REJECTED` |
| Status pemeriksaan / BAST | `RECORDED`, `CANCELLED` |
| Tingkat NCR | `CRITICAL`, `MINOR` (`PBJ-DEC-120`) |
| Tindak lanjut NCR | `RETURN_REPLACE`, `REPAIR`, `ACCEPT_WITH_NOTE` |
| Status NCR / kendala | `OPEN`, `CLOSED` / `OPEN`, `RESOLVED` |

## 5. Arsitektur folder

```text
Areas/Corporate/ProcurementManagement/
├── Contract/                                   (baru; registry PBJ-DEC-123)
│   ├── Controllers/  ProcurementContractsController.cs, ProcurementContractAddendaController.cs,
│   │                 ProcurementInspectionsController.cs, ProcurementBastsController.cs,
│   │                 ProcurementNonConformancesController.cs                          (Baru)
│   ├── DTOs/         ContractDtos.cs, AddendumDtos.cs, InspectionDtos.cs, NonConformanceDtos.cs (Baru)
│   ├── Models/       14 model Prc* di atas                                            (Baru)
│   └── Services/     ProcurementContractService.cs, ProcurementContractApprovalService.cs,
│                     ProcurementContractMonitoringService.cs, ProcurementContractAddendumService.cs,
│                     ProcurementInspectionService.cs, ProcurementNonConformanceService.cs,
│                     ProcurementContractAccessProvider.cs, ProcurementContractExceptions.cs (Baru)
├── MasterData/
│   ├── Controllers/ProcurementContractTypeRulesController.cs                         (Baru)
│   ├── DTOs/ContractTypeRuleDtos.cs                                                  (Baru)
│   ├── Models/MstProcurementContractTypeRule.cs                                      (Baru)
│   └── Services/ProcurementContractTypeRuleService.cs                                (Baru)
├── Common/
│   ├── Constants/ ProcurementPermissions.cs, ProcurementStatuses.cs, ProcurementDocumentTypes.cs,
│   │              ProcurementNumberSeries.cs, ProcurementWorkflowCodes.cs, ProcurementDocumentHistoryActions.cs (Diperbarui)
│   ├── Seeders/ ProcurementWorkflowDefinitionSeeder + seeder master aturan              (Diperbarui)
│   └── Services/ProcurementApprovalTimelineService.cs                                (Diperbarui)
├── Sourcing/Services/ProcurementPackageService.cs, ProcurementAwardService.cs          (Diperbarui — metode integrasi)
└── ProcurementManagementServiceCollectionExtensions.cs                               (Diperbarui — DI)
Repositories/Configurations/Corporate/ProcurementManagement/Contract/*.cs               (Baru, 14 konfigurasi)
Repositories/Configurations/Corporate/ProcurementManagement/MasterData/MstProcurementContractTypeRuleConfiguration.cs (Baru)
```

Tidak ada penyimpangan dari pola sub-modul sebelumnya.

## 6. Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
| --- | --- | --- | --- |
| `MstProcurementContractTypeRule` | Baru | — | Tabel baru |
| 14 model `Prc*` di `Contract` | Baru | — | Tabel baru |
| `PrcPackage`, `PrcPackageAward`, `PrcBudgetCommitment` | Sudah ada | — | Tidak berubah; komitmen diubah lewat service |
| `MstWorkflowDefinition`/`MstWorkflowStep` | Sudah ada | — | Data seed saja (empat definisi) |

## 7. Rencana migration (di dalam sub-modul)

| Urutan | Nama usulan | Isi | Tanpa henti layanan | Mundur |
| ---: | --- | --- | --- | --- |
| 1 | `AddProcurementContractMasterData` | `MstProcurementContractTypeRule` | Ya | `Down` menghapus tabel (belum ada data transaksi) |
| 2 | `AddProcurementContract` | 14 tabel `Prc*` Contract, index unik parsial, CHECK | Ya | `Down` menghapus 14 tabel; jalankan hanya sebelum data produksi ada |

Urutan lintas sub-modul (sesudah `AddProcurementSourcing`) dicatat di `../02-module-map.md` bagian 3.2. Nama index eksplisit ≤ 63
karakter (`BE-PBJ-PS-001` D-10).

## 8. Approval lewat `Wfl`

| Definisi | Jenis dokumen | Langkah | Penerap saat disetujui | Dikembalikan / ditolak / ditarik |
| --- | --- | --- | --- | --- |
| `PBJ-KTR` | `PBJ_CONTRACT` | 1 langkah | Kontrak `ACTIVE`; komitmen tidak berubah (sama dengan penetapan, `PBJ-DEC-115`) | `RETURNED` / `REJECTED` final, paket tetap tanpa kontrak hidup (`PBJ-DEC-130`) / `DRAFT` |
| `PBJ-KTR-ADD` | `PBJ_CONTRACT_ADDENDUM` | 1 langkah + 1 bersyarat `PBJ_OVER_BUDGET` (`PBJ-DEC-116`) | Terapkan barang, tahap, termin, nilai, tanggal akhir; realokasi komitmen penetapan per unit (`PBJ-DEC-117`); perubahan jadwal tercatat `ADDENDUM` | `RETURNED` / `REJECTED` (kontrak tidak berubah) / `DRAFT` |
| `PBJ-KTR-PUTUS` | `PBJ_CONTRACT_TERMINATION` | 1 langkah | Kontrak `TERMINATED`; komitmen = nilai ber-BAST; termin belum terpenuhi `NOT_APPLICABLE` (`PBJ-DEC-126`) | Kembali `ACTIVE` |
| `PBJ-KTR-SELESAI` | `PBJ_CONTRACT_COMPLETION` | 1 langkah | Kontrak `COMPLETED` walau NCR kritis terbuka (pengecualian, `PBJ-DEC-120`) | Kembali `ACTIVE` |

Keempat definisi di-seed **tidak aktif** tanpa matriks; pengajuan dijawab 409 `PBJ-VAL-091` sampai admin mengisi matriks dari SOP
(`PBJ-OQ-019`, pola `PBJ-DEC-038`). Penyelesaian tanpa NCR kritis terbuka tidak lewat `Wfl` (`PBJ-DEC-121`).

## 9. Penomoran

| Dokumen | Kunci deret | Prefix | Dialokasikan |
| --- | --- | --- | --- |
| Kontrak | `PBJ_CONTRACT` | `KTR` | Pengajuan pertama |
| SPK | `PBJ_SPK` | `SPK` | Pengajuan pertama |
| Addendum | `PBJ_CONTRACT_ADDENDUM` | `ADD` | Pengajuan pertama |
| Pemeriksaan | `PBJ_INSPECTION` | `PMR` | Saat dicatat |
| BAST | `PBJ_BAST` | `BAST` | Saat dicatat |
| NCR | `PBJ_NCR` | `NCR` | Saat dicatat |

`ResetPolicy = Never`, 6 digit, tanpa seeder deret (pola `BE-PBJ-PS-001` D-6). Contoh: `KTR-000001`, `BAST-000012`.

## 10. Data master awal

| Master | Isi minimum | Sumber nilai |
| --- | --- | --- |
| `MstProcurementContractTypeRule` | **[NILAI AWAL, `IsSample = true`]** `SPK_CONTOH`: semua metode, nilai ≤ Rp 50.000.000 → SPK; `KONTRAK_CONTOH`: semua metode, nilai > Rp 50.000.000 → Kontrak | SOP (`PBJ-OQ-042`); diganti admin sebelum produksi |
| Definisi `Wfl` | Empat definisi bagian 8, tidak aktif | `PBJ-OQ-019` |
| Deret nomor | Enam deret bagian 9, dibuat saat alokasi pertama | — |

## 11. Keamanan, privasi, dan pencatatan

- **Izin** dari Akses Role (`contracts/permission-audit-matrix.md`); tanpa nama peran di kode.
- **Cakupan unit**: kontrak terlihat bila salah satu `PrcContractUnit` ada di unit penempatan pengguna, atau pengguna memegang
  `ProcurementContract : ReadAllUnits`; di luar cakupan → 404.
- **Harga tertutup** (`PBJ-DEC-131`): nilai kontrak, harga satuan, nilai tahap, termin, dan addendum `null` tanpa
  `ProcurementContract : ReadPrice`; kategori lampiran `KONTRAK`, `ADDENDUM`, `JAMINAN` tertutup harga.
- **Pemisahan tugas**: pemeriksa ≠ `RecordedByUserId` kontrak (403 `PBJ-VAL-171`); pengaju ≠ penyetuju (`Wfl`
  `AllowSelfApproval = false`).
- **Riwayat** setiap aksi lewat `ProcurementDocumentHistoryWriter`; nilai uang tidak masuk payload log.
- **Data sensitif**: nilai dan harga (`S` di kamus data).

## 12. Yang sengaja tidak dibuat

| Dipertimbangkan | Alasan ditolak |
| --- | --- |
| Status `COMPLETED`/`PARTIALLY_COMPLETED` di `PrcPackage` | Menulis tabel `pemilihan-penyedia`; status akhir paket cukup dibaca dari kontrak (`D-KP-01`) |
| Tabel jaminan pelaksanaan, uang muka, retensi | `PBJ-DEC-128`: cukup arsip |
| Hitung denda | `PBJ-DEC-119`: tanpa denda di MVP |
| Utang/jurnal dari termin | `PBJ-DEC-012`: termin informatif |
| Penyimpanan status bayar termin | Dibaca dari Finance (`PBJ-DEC-118`); MVP menampilkan "Belum tersedia" sampai Finance bisa mencari PO menurut nomor (`PBJ-CAP-014`) |
| Tabel progres jasa terpisah | Persen progres di tahap + riwayat dokumen cukup (`G-K04`) |
| Master kategori lampiran | Kategori arsip kontrak tetap (konstanta); tidak ada kebutuhan konfigurasi |
| Menulis register aset | `PBJ-DEC-124` |
| Addendum yang menambah barang di luar paket | Barang baru tidak punya baris PR dan garis pagu; pengadaan baru lewat PR (`D-KP-02`) |

## 13. Usulan desain dan keputusan approval

| ID | Usulan | Asal | Keputusan |
| --- | --- | --- | --- |
| `D-KP-01` | Status akhir pelaksanaan disimpan di kontrak; paket tetap `ORDERED` | Kepemilikan `PrcPackage` (`02-module-map.md`) | `PBJ-DEC-132` |
| `D-KP-02` | Addendum lingkup hanya mengubah kuantitas/harga barang kontrak yang ada (termasuk mengurangi ke 0); tidak menambah barang baru | Komitmen per baris PR (`PBJ-DEC-117`) | `PBJ-DEC-133` |
| `D-KP-03` | Pemeriksaan dan BAST dicatat dalam satu simpan; BAST lahir hanya bila ada yang diterima; pemeriksaan yang seluruhnya ditolak wajib punya NCR kritis | `PBJ-DEC-013`, `120` | `PBJ-DEC-134` |
| `D-KP-04` | Syarat termin "BAST ke-n" berarti jumlah BAST berlaku ≥ n | `PBJ-DEC-118`, `G-K06` | `PBJ-DEC-135` |
| `D-KP-05` | Pemeriksaan hanya dapat dibatalkan bila NCR-nya sudah ditutup dan kontrak masih `ACTIVE` | `G-K06` | `PBJ-DEC-134` |
| `G-K04`, `G-K05`, `G-K06`, `G-K09`, `G-K10`, `G-K12`, `G-K13`, `G-K16` | Usulan penilaian kelengkapan revisi 8 | `02-requirement-completeness-assessment.md` bagian 12–13 | `PBJ-DEC-134`, `136`..`138` |
