# Kontrak & Pelaksanaan — Kontrak API

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-API` · `last_changed_in: 1.0` · status **`approved`** |
| Pemilik | Pengguna sesi · `approved_by` pengguna sesi · `approved_at` 2026-12-03 (`PBJ-DEC-140`) |
| Masukan | `02-backend-architecture.md` (approved); `PBJ-KP-STATE` 1.0; `PBJ-KP-VAL` 1.0; konvensi `PBJ-PS-API` 1.2 |
| Kompatibilitas | Seluruh endpoint baru |

**Status endpoint:** seluruh endpoint di dokumen ini **Rencana (belum tersedia)**.

Konvensi bersama (sama dengan `PBJ-PS-API` 1.2 bagian 2): `ApiResponse<T>`; daftar `ApiResponse<PagedResult<T>>`; riwayat
`ApiResponse<List<DocumentHistoryResponse>>`; `expectedRowVersion` di body setiap perubahan; `Idempotency-Key` opsional pada
ajukan; waktu tanpa zona = WIB; saringan daftar `startDate`/`endDate`/`customPeriod` + 1–2 saringan + status + `search` +
halaman (`PBJ-FE-004`). Base URL: `api/v1/corporate/procurement-management`. Galat aturan bisnis membawa `errors.code`.

**Harga tertutup** (`PBJ-DEC-131`): tanpa `ProcurementContract : ReadPrice`, field nilai (`originalValue`, `currentValue`,
`unitPrice`, `currentAmount`, `stageValue`, `amount` termin, `proposedValue`, harga addendum) bernilai `null` dan respons memuat
`canViewPrice: false`. Mengubah nilai atau harga tanpa izin itu → 403.

**Cakupan unit:** kontrak terlihat bila unit penempatan pengguna ada di unit kontrak, atau pengguna memegang
`ProcurementContract : ReadAllUnits`; di luar cakupan → 404.

---

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `/procurement-contracts` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Status, jenis (SPK/Kontrak), tahun, periode | `ProcurementContract : Read` | — | `ApiResponse<ContractFilterMetadata>` | 200 |
| `GET` | `/summary` | Jumlah per status dalam cakupan | `ProcurementContract : Read` | — | `ApiResponse<ContractSummary>` | 200 |
| `GET` | `/` | Daftar kontrak (menu SPK, Kontrak, Arsip, Penyelesaian, Monitoring Pesanan); saringan `contractType`, `packageId`, tahun | `ProcurementContract : Read` | `ContractQuery` | `ApiResponse<PagedResult<ContractListItem>>` | 200 |
| `GET` | `/orderable-packages` | Paket `ORDERED` tanpa kontrak hidup, beserta jenis dokumen hasil aturan | `ProcurementContract : Create` | `search`, halaman | `ApiResponse<PagedResult<OrderablePackageItem>>` | 200 |
| `POST` | `/` | Buat kontrak draf dari paket (barang dan nilai disalin) | `ProcurementContract : Create` | `CreateContractRequest` | `ApiResponse<ContractResponse>` | 201, 400, 404, 409 (161, 162), 422 (163..166) |
| `GET` | `/{id}` | Detail: barang, tahap (status dan keterlambatan dihitung), termin, addendum, pemeriksaan, BAST, NCR, kendala | `ProcurementContract : Read` | — | `ApiResponse<ContractResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf: data minimum, tahap, termin | `ProcurementContract : Update` | `UpdateContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (164..166) |
| `POST` | `/{id}/submit` | Ajukan ke `PBJ-KTR`; nomor `KTR`/`SPK` saat pertama | `ProcurementContract : Submit` | `expectedRowVersion` + `Idempotency-Key` | `ApiResponse<ContractResponse>` | 200, 404, 409 (090, 091, 160), 422 (164..166) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `ProcurementContract : Submit` (pemohon) | `expectedRowVersion`, `reason` opsional | `ApiResponse<ContractResponse>` | 200, 403, 404, 409 |
| `POST` | `/{id}/complete` | Selesaikan; lewat `PBJ-KTR-SELESAI` bila ada NCR kritis terbuka | `ProcurementContract : Complete` | `CompleteContractRequest` | `ApiResponse<ContractResponse>` | 200, 404, 409 (090, 091, 160, 168), 422 (176, 177) |
| `POST` | `/{id}/terminate` | Ajukan pemutusan ke `PBJ-KTR-PUTUS` | `ProcurementContract : Terminate` | `TerminateContractRequest` | `ApiResponse<ContractResponse>` | 200, 404, 409 (090, 091, 160, 168), 422 (177) |
| `GET` | `/{id}/approval` | Linimasa persetujuan kontrak, penyelesaian, pemutusan | `ProcurementContract : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` | `ProcurementContract : Submit` | — | `ApiResponse<ContractResponse>` | 200, 404, 409 |
| `GET` | `/{id}/history` | Riwayat kontrak | `ProcurementContract : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `POST` | `/{id}/stages/{stageId}/reschedule` | Geser tanggal janji dalam masa kontrak | `ProcurementContract : Monitor` | `RescheduleStageRequest` | `ApiResponse<ContractResponse>` | 200, 404, 409 (090, 160), 422 (167, 177) |
| `PUT` | `/{id}/stages/{stageId}/progress` | Catat persen progres jasa (disetujui `PBJ-DEC-136`) | `ProcurementContract : Monitor` | `UpdateStageProgressRequest` | `ApiResponse<ContractResponse>` | 200, 400, 404, 409 |
| `POST` | `/{id}/issues` | Catat kendala | `ProcurementContract : Monitor` | `CreateIssueRequest` | `ApiResponse<ContractIssueItem>` | 201, 400, 404, 409 |
| `PUT` | `/{id}/issues/{issueId}` | Ubah atau selesaikan kendala | `ProcurementContract : Monitor` | `UpdateIssueRequest` | `ApiResponse<ContractIssueItem>` | 200, 400, 404, 409 |
| `GET` | `/stages` | Jadwal Kirim, Progres Jasa, Keterlambatan (lintas kontrak); saringan `lateOnly`, `inspectionType`, rentang tanggal janji | `ProcurementContract : Read` | `ContractStageQuery` | `ApiResponse<PagedResult<ContractStageItem>>` | 200 |
| `GET` | `/schedule-changes` | Perubahan Jadwal (lintas kontrak) | `ProcurementContract : Read` | `ScheduleChangeQuery` | `ApiResponse<PagedResult<ScheduleChangeItem>>` | 200 |
| `GET` | `/issues` | Kendala (lintas kontrak) | `ProcurementContract : Read` | `ContractIssueQuery` | `ApiResponse<PagedResult<ContractIssueItem>>` | 200 |
| `GET` | `/terms` | Termin Pembayaran (lintas kontrak); status bayar "Belum tersedia" sampai Finance siap | `ProcurementContract : Read` | `ContractTermQuery` | `ApiResponse<PagedResult<ContractTermItem>>` | 200 |
| `GET` | `/purchasing-references` | Tampilan baca PO (menu 7) dan Serah Terima Barang (menu 9): nomor PO paket dan nomor GR pemeriksaan (`PBJ-DEC-125`) | `ProcurementContract : Read` | `kind` (`PO`/`GR`), `search`, halaman | `ApiResponse<PagedResult<PurchasingReferenceItem>>` | 200 |

Contoh `POST /procurement-contracts`:

```json
{ "packageId": "<PKT-000014>", "documentNumber": "045/RSMMC/SPK/IV/2027", "signedDate": "2027-04-18",
  "startDate": "2027-04-20", "endDate": "2027-05-31",
  "hospitalSignatoryName": "dr. Rina", "hospitalSignatoryPosition": "Direktur",
  "vendorSignatoryName": "Budi", "vendorSignatoryPosition": "Direktur PT Sehat Medika",
  "stages": [ { "stageNo": 1, "promisedDate": "2027-05-10", "items": [ { "packageItemId": "<kursi roda>", "quantity": 10 } ] },
              { "stageNo": 2, "promisedDate": "2027-05-24", "items": [ { "packageItemId": "<kursi roda>", "quantity": 5 } ] } ],
  "terms": [ { "termNo": 1, "plannedDate": "2027-05-15", "amount": 27500000, "conditionType": "BAST_COUNT", "conditionBastCount": 1 },
             { "termNo": 2, "plannedDate": "2027-05-30", "amount": 13750000, "conditionType": "BAST_COUNT", "conditionBastCount": 2 } ] }
```

→ 201, `contractType: "SPK"` (aturan `SPK_CONTOH`, nilai Rp 41.250.000), `status: "DRAFT"`, `contractNumber: null`,
`originalValue: 41250000.00`.

### Corporate / Procurement Management / Contract / Procurement Contract Addendum

Base URL: `/procurement-contract-addenda` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Status, jenis perubahan, periode | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumFilterMetadata>` | 200 |
| `GET` | `/` | Perubahan Kontrak (menu 7) | `ProcurementContractAddendum : Read` | `AddendumQuery` | `ApiResponse<PagedResult<AddendumListItem>>` | 200 |
| `POST` | `/` | Buat addendum draf dari kontrak `ACTIVE` | `ProcurementContractAddendum : Create` | `CreateAddendumRequest` | `ApiResponse<AddendumResponse>` | 201, 400, 403, 404, 409 (160, 168), 422 (164..166, 169, 170) |
| `GET` | `/{id}` | Detail: perbandingan sekarang vs usulan, pratinjau komitmen | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf | `ProcurementContractAddendum : Update` | `UpdateAddendumRequest` | `ApiResponse<AddendumResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 |
| `POST` | `/{id}/submit` | Ajukan ke `PBJ-KTR-ADD`; `IsOverBudget` dihitung; nomor `ADD` saat pertama | `ProcurementContractAddendum : Submit` | `expectedRowVersion` + `Idempotency-Key` | `ApiResponse<AddendumResponse>` | 200, 404, 409 (090, 091, 160), 422 (164..166, 169, 170) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `ProcurementContractAddendum : Submit` (pemohon) | `expectedRowVersion` | `ApiResponse<AddendumResponse>` | 200, 403, 404, 409 |
| `GET` | `/{id}/approval` | Linimasa persetujuan | `ProcurementContractAddendum : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang (mis. garis pagu baru disusun) | `ProcurementContractAddendum : Submit` | — | `ApiResponse<AddendumResponse>` | 200, 404, 409 |
| `GET` | `/{id}/history` | Riwayat addendum | `ProcurementContractAddendum : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Contoh: kontrak pemeliharaan AC Rp 120 juta; addendum `changesValue` dengan kuantitas kunjungan 12 → 13 dan termin baru
Σ Rp 130 juta; sisa pagu unit Rp 5 juta → `isOverBudget: true`, langkah bersyarat `PBJ_OVER_BUDGET` aktif (`PBJ-DEC-116`).

### Corporate / Procurement Management / Contract / Procurement Inspection

Base URL: `/procurement-inspections` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Jenis (barang/jasa), status, periode | `ProcurementInspection : Read` | — | `ApiResponse<InspectionFilterMetadata>` | 200 |
| `GET` | `/` | Pemeriksaan Barang/Jasa dan Serah Terima Pengerjaan (saringan `inspectionType`) | `ProcurementInspection : Read` | `InspectionQuery` | `ApiResponse<PagedResult<InspectionListItem>>` | 200 |
| `POST` | `/` | Catat pemeriksaan + BAST (bila ada yang diterima) + NCR awal dalam satu simpan | `ProcurementInspection : Create` | `RecordInspectionRequest` | `ApiResponse<InspectionResponse>` | 201, 400, 403 (171), 404, 409 (160, 173), 422 (172, 174, 175) |
| `GET` | `/{id}` | Detail pemeriksaan, BAST, NCR | `ProcurementInspection : Read` | — | `ApiResponse<InspectionResponse>` | 200, 404 |
| `POST` | `/{id}/cancel` | Batalkan pemeriksaan beserta BAST-nya | `ProcurementInspection : Cancel` | `reason`, `expectedRowVersion` | `ApiResponse<InspectionResponse>` | 200, 404, 409 (090, 160, 178), 422 (177) |
| `GET` | `/{id}/history` | Riwayat | `ProcurementInspection : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Contoh `POST /procurement-inspections` (barang): `{ "contractId": "…", "stageId": "<tahap 1>", "inspectionType": "GOODS",
"goodsReceiptNumber": "GR-2027-0877", "inspectedAt": "2027-05-10", "items": [ { "contractItemId": "<kursi roda>",
"receivedQuantity": 10, "acceptedQuantity": 8, "rejectedQuantity": 2 } ], "bast": { "bastDate": "2027-05-10",
"receiverName": "Ns. Sari", "receiverDepartmentId": "<IGD>", "procurementOfficerName": "Andi" }, "nonConformances": [
{ "contractItemId": "<kursi roda>", "severity": "CRITICAL", "quantity": 2, "followUpType": "RETURN_REPLACE",
"description": "Rangka bengkok" } ] }` → 201, `PMR-000007`, `BAST-000004` (urutan 1), `NCR-000003`; termin 1
`CONDITION_MET`.

### Corporate / Procurement Management / Contract / Procurement BAST

Base URL: `/procurement-basts` — **Rencana (belum tersedia)**. BAST lahir dan batal bersama pemeriksaannya.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar BAST (menu 9) | `ProcurementInspection : Read` | `BastQuery` | `ApiResponse<PagedResult<BastListItem>>` | 200 |
| `GET` | `/{id}` | Detail BAST: barang dan kuantitas diterima, penanda tangan | `ProcurementInspection : Read` | — | `ApiResponse<BastResponse>` | 200, 404 |
| `GET` | `/{id}/document` | Dokumen BAST PDF untuk ditandatangani | `ProcurementInspection : Read` | — | Berkas `application/pdf` | 200, 404 |

### Corporate / Procurement Management / Contract / Procurement Non Conformance

Base URL: `/procurement-nonconformances` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Tingkat, status, tindak lanjut | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrFilterMetadata>` | 200 |
| `GET` | `/` | Ketidaksesuaian (menu 9) | `ProcurementNonConformance : Read` | `NonConformanceQuery` | `ApiResponse<PagedResult<NcrListItem>>` | 200 |
| `POST` | `/` | NCR susulan dari pemeriksaan berlaku | `ProcurementNonConformance : Create` | `CreateNonConformanceRequest` | `ApiResponse<NcrResponse>` | 201, 400, 404, 409 (160) |
| `GET` | `/{id}` | Detail | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrResponse>` | 200, 404 |
| `POST` | `/{id}/close` | Tutup setelah tindak lanjut terverifikasi | `ProcurementNonConformance : Close` | `closingNote`, `expectedRowVersion` | `ApiResponse<NcrResponse>` | 200, 404, 409 (090, 160), 422 (179) |
| `GET` | `/{id}/history` | Riwayat | `ProcurementNonConformance : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

### Corporate / Procurement Management / Master Data / Procurement Contract Type Rule

Base URL: `/master-data/procurement-contract-type-rules` — **Rencana (belum tersedia)**. Sembilan endpoint baku master data
(`GET /filters/metadata`, `GET /summary`, `GET /`, `GET /options`, `GET /{id}`, `POST /`, `PUT /{id}`, `PATCH /{id}/status`,
`DELETE /{id}`). Resource `ProcurementContractTypeRule : Read/Create/Update/Delete`. Aturan aktif dengan metode sama yang
rentangnya tumpang tindih → 409 tanpa `errors.code`; hapus aturan yang dipakai kontrak → 400 `PBJ-VAL-071`.

---

## Perubahan pada sub-modul lain

| Endpoint/metode | Pemilik | Perubahan |
| --- | --- | --- |
| `ProcurementPackageService.GetOrderedAsync`, `ListOrderedAsync`; `ProcurementAwardService.PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync` | `pemilihan-penyedia` | Metode server baru (`PBJ-PS-INT` 1.2, approved `PBJ-DEC-140`); tanpa endpoint publik baru |
| `GET /attachments` (Common) | `perencanaan-permintaan` | Jenis dokumen `PBJ_CONTRACT`, `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_NCR` dengan kategori tetap; kategori `KONTRAK`, `ADDENDUM`, `JAMINAN` tertutup tanpa `ProcurementContract : ReadPrice` |
| `GET /{dokumen}/{id}/approval`, kotak masuk | `perencanaan-permintaan` (`Common`) | Mengenal empat jenis dokumen kontrak |
