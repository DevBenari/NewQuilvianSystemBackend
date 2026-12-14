# Kontrak & Pelaksanaan — Kontrak Integrasi

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-INT` · `last_changed_in: 1.0` · status **`approved`** |
| Pemilik | Pengguna sesi · `approved_by` pengguna sesi · `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `PBJ-DEC-009`, `044`, `111`, `113`, `117`, `118`, `124`..`127`; capability map revisi 3 bagian 8 (`PBJ-CAP-034`..`042`) |
| Kompatibilitas | Menambah empat metode di `pemilihan-penyedia` (amandemen `PBJ-PS-INT` 1.1 → 1.2, approved `PBJ-DEC-140`); tidak mengubah `perencanaan-permintaan`, Finance, AssetManagement |

## 1. Yang dipakai sub-modul ini

| Pemilik | Kemampuan | Cara | Status |
| --- | --- | --- | --- |
| `pemilihan-penyedia` | Paket `ORDERED` beserta penetapan, barang, harga akhir, unit sumber, nomor PO | `ProcurementPackageService.GetOrderedAsync`, `ListOrderedAsync` (bagian 2) | **Rencana (belum tersedia)** |
| `pemilihan-penyedia` | Pratinjau dan realokasi komitmen penetapan | `ProcurementAwardService.PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync` (bagian 2) | **Rencana (belum tersedia)** |
| `perencanaan-permintaan` (`Common`) | `ProcurementApprovalGateway`, `ProcurementWorkflowLifecycleHandler`, `ProcurementAttachmentService`, `ProcurementDocumentHistoryWriter`, `ProcurementDataScopeService`, `ProcurementApprovalTimelineService` | Jenis dokumen, penerap status, penyedia akses, aturan kategori baru | Ada (`PBJ-CAP-001`, `004`, `005`, `007`) |
| Platform `Num` | `NumberSeriesAllocator` | Enam deret (`02-backend-architecture.md` bagian 9) | Ada (`PBJ-CAP-003`) |
| Administrator Master Data | `MstSupplier` | FK baca | Ada |
| Finance | Status PO dan bayar menurut nomor PO | Belum ada pencarian menurut nomor (`PBJ-CAP-014`, `016`) | MVP menampilkan "Belum tersedia" (`PBJ-DEC-118`) |
| Finance | GR menurut nomor GR | Belum ada (`PBJ-CAP-039`) | Nomor GR disimpan sebagai teks (`PBJ-DEC-113`); pencocokan `POST-MVP` |

## 2. Amandemen `pemilihan-penyedia` (`PBJ-PS-INT` 1.2, approved `PBJ-DEC-140`)

Keempatnya milik `pemilihan-penyedia` karena menyentuh data paket dan penetapannya. Dikerjakan sebagai task di roadmap
`pemilihan-penyedia` (aturan task lintas sub-modul).

| Metode | Kegunaan | Masukan | Keluaran | Aturan |
| --- | --- | --- | --- | --- |
| `ProcurementPackageService.GetOrderedAsync(packageId)` | Data salinan untuk kontrak | `Guid packageId` | `OrderedPackageSnapshot` atau `null` bila bukan `ORDERED`: `PackageId`, `PackageNumber`, `Title`, `FiscalYear`, `MethodId`, `ProcurementTypeCode`, `PurchaseOrderNumber`, `AwardId`, `AwardTotal`, `SupplierId`, `Items[]` (`PackageItemId`, `ItemId`, `ItemName`, `MeasurementName`, `Specification`, `Quantity`, `FinalUnitPrice`, `LineAmount` dari penawaran terpilih), `DepartmentIds[]` | Tanpa cakupan pengguna (dipanggil server); harga selalu ada, penutupan dilakukan sub-modul ini |
| `ProcurementPackageService.ListOrderedAsync(departmentIds, search, page, size)` | Daftar "paket siap kontrak" | Unit (kosong = semua), cari nomor/judul, halaman | Ringkasan paket `ORDERED` tanpa harga | Sub-modul ini menyaring paket yang sudah punya kontrak hidup |
| `ProcurementAwardService.PreviewCommitmentReallocationAsync(awardId, amountByPackageItemId)` | Menghitung kondisi "melewati pagu" sebelum addendum diajukan | Nilai baru per barang paket | Per garis pagu (tahun, unit, kategori, sumber dana): nilai komitmen sekarang, nilai baru, sisa pagu (`ProcurementBudgetService.GetRemainingByCategoryAsync`), `Exceeds`; ditambah `ExceedsAny` | Pembagian sama dengan penerap penetapan (`AllocateAsync`: per sumber menurut kuantitas, sisa pembulatan ke sumber terakhir). Melewati = kenaikan pada satu garis > sisa garis itu (`G-K10`) |
| `ProcurementAwardService.ReallocateCommitmentAsync(awardId, amountByPackageItemId, actorUserId)` | Menulis komitmen penetapan baru | Sama + aktor | `null` bila berhasil; pesan galat bila garis pagu tidak ada | Memanggil `ProcurementBudgetCommitmentService.CommitAsync` per garis (`PBJ_PACKAGE_AWARD`, `AwardId`); ikut transaksi pemanggil; tanpa `SaveChanges` sendiri |

**Contoh realokasi saat pemutusan (`PBJ-DEC-126`):** penetapan Rp 41.250.000 untuk 15 kursi roda (IGD 10, Rawat Inap 5).
Diterima 5 unit × Rp 2.750.000 = Rp 13.750.000 → nilai baru per barang Rp 13.750.000 → IGD Rp 9.166.666,67, Rawat Inap
Rp 4.583.333,33 (sisa pembulatan ke sumber terakhir).

## 3. Yang disediakan sub-modul ini

| Konsumen | Data | Cara | Status |
| --- | --- | --- | --- |
| `manajemen-vendor` (`S-V7`, `PBJ-DEC-044`) | Per kontrak selesai/diputus: vendor, jumlah tahap terlambat dan hari terlambat, jumlah NCR per tingkat | `ProcurementContractMonitoringService.GetVendorPerformanceSourceAsync(supplierId, periode)` | **Rencana (belum tersedia)**; dipakai saat `S-V7` dirancang |
| Layar paket (`pemilihan-penyedia`) | Status pelaksanaan paket (kontrak hidup: nomor, status) | `GET /procurement-contracts?packageId=` | **Rencana (belum tersedia)** |

## 4. Kegagalan dan pemulihan

| Keadaan | Perilaku |
| --- | --- |
| Garis pagu tidak ada saat addendum/pemutusan disetujui | Penerapan ditunda; riwayat `APPLY_FAILED`; `POST /{id}/workflow/synchronize` mencoba lagi setelah pagu disusun (pola `PBJ-DEC-094`) |
| Definisi `Wfl` tidak aktif | 409 `PBJ-VAL-091`; tidak ada data yang berubah |
| Finance belum punya data PO | Status bayar termin "Belum tersedia"; tidak menghalangi alur |
| Paket berubah sesudah kontrak dibuat | Tidak mungkin: paket `ORDERED` final di `pemilihan-penyedia` (`PBJ-DEC-077`, `083`) |
