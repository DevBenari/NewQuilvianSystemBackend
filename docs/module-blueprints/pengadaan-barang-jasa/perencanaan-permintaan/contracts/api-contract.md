# Perencanaan & Permintaan — Kontrak API

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-PP-API` · `last_changed_in: 1.9` (`draft`; isian Jumlah dan Harga Perkiraan, `PBJ-DEC-154`, 2026-12-17; 1.8 penyelarasan as-is sesudah `BE-PBJ-019`, 2026-12-17) · status: isi sampai 1.6 `approved` (`PBJ-DEC-034`; amendment 1.5 dari keputusan `PBJ-DEC-098`..`102`; amendment 1.6 `approved` oleh Pengguna sesi 2026-12-07); amendment 1.7 `approved` oleh Pengguna sesi 2026-12-15 (jawaban "lanjutkan" atas pertanyaan approval 2026-12-15); amendment 1.8 `approved` oleh Pengguna sesi 2026-12-17 (`PBJ-DEC-153`); amendment 1.9 **`draft`**, menunggu approval Pengguna sesi |
| Pemilik | Pengguna sesi · `approved_by: Pengguna sesi` · `approved_at: 2026-11-12` |
| Masukan | `02-backend-architecture.md` revisi 2; `PBJ-PP-STATE` 1.0; `PBJ-PP-VAL` 1.0. **1.7:** `PBJ-DEC-152`, `PBJ-ASM-010` (approved 2026-12-15); `02-backend-architecture.md` amendment 14 Desember 2026; `PBJ-PP-VAL` 1.4; laporan `BE-PBJ-017`; source backend `c07d3052a`. **1.8:** laporan `BE-PBJ-018` dan `BE-PBJ-019` (bagian 5.2 dan 7; delta notifikasi diterima pengguna 17 Desember 2026); source backend `14a8e3177` ditambah perubahan `BE-PBJ-019` yang belum di-commit; source frontend `51ec9ca78` (`InstanceAxios.jsx`, `app-notification-provider.jsx`); set kontrak `kontrak-pelaksanaan` 1.3. **1.9:** `PBJ-DEC-154`, `PBJ-AC-051` (approved 2026-12-17); `PBJ-PP-VAL` 1.5 bagian 1.1 (`draft`); controller, DTO, dan service `Planning`/`Request` di backend `14a8e3177`; isian layar di frontend `51ec9ca78` |
| Kompatibilitas | Seluruh endpoint baru. **Tidak ada endpoint existing yang diubah.** Perubahan `Wfl` bersifat internal (tanpa endpoint baru). **1.7:** tanpa endpoint, DTO, atau izin baru; unggah dan tarik lampiran mendapat jawaban 403 `PBJ-VAL-084` baru, dan bunyi pesan 409 `PBJ-VAL-083` berbeda per sebab. **1.8:** tanpa perubahan perilaku; hanya status ketersediaan dan kalimat akibat 403 di frontend yang diselaraskan dengan as-is. **1.9 (`draft`):** tanpa endpoint, izin, model, atau migration baru; request yang dulu diterima dapat ditolak 422 (`PBJ-VAL-003` diperluas, `013`..`015` baru); Ajukan rencana kebutuhan memeriksa ulang baris; satu field baca-saja baru `isDecimalAllowed` di response baris (aditif) |

**Semua endpoint di dokumen ini berstatus `Rencana (belum tersedia)`.**

Konvensi bersama:
- Respons dibungkus `ApiResponse<T>`; daftar memakai `PagedResult<T>`.
- Aksi pengubah status menerima header `Idempotency-Key` (UUID). Request ulang dengan kunci sama mengembalikan hasil pertama.
- Ubah data mewajibkan `expectedRowVersion` di body.
- Kode umum: 400 isian tidak terbaca; 401 belum masuk; 403 tidak punya izin; 404 tidak ada atau di luar cakupan unit; 409 bentrok status atau data basi; 422 aturan bisnis (`PBJ-VAL-*`).
- **Saringan tanggal daftar (1.4, `PBJ-DEC-055`).** `GET /` pada `purchase-requests`, `purchase-request-verifications`, `purchase-request-verifications/stock-checks`, `need-plans`, `budgets`, `package-plans`, `master-data/items`, `master-data/item-categories`, `master-data/fund-sources`, dan `master-data/procurement-types` menerima `startDate` dan `endDate` (`yyyy-MM-dd`, tanggal akhir inklusif) serta `customPeriod` (`custom`, `today`, `last7days`, `last30days`, `thismonth`, `lastmonth`). Basis tanggal = tanggal data dibuat. `customPeriod` selain `custom` mengabaikan `startDate`/`endDate`. Rentang terbalik atau periode tak dikenal → 422 `PBJ-VAL-094`. `GET /filters/metadata` pada endpoint yang sama mengirim `customPeriods: [{ value, label, usesStartDate, usesEndDate }]`. **Contoh:** `GET /purchase-requests?customPeriod=thismonth` pada 17-11-2026 → PR yang dibuat 01-11-2026 s.d. 30-11-2026.

Kolom **Hak akses** di sini adalah satu-satunya pemetaan endpoint ke izin di blueprint ini.

---

### Corporate / Procurement Management / Request / Purchase Request

Base URL: `api/v1/corporate/procurement-management/purchase-requests`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar PR dalam cakupan unit pengguna. Saring status, unit, tahun, urgensi, tanggal, kata kunci nomor | `ProcurementRequest : Read` | `PurchaseRequestQuery` | `PagedResult<PurchaseRequestListItem>` |
| `GET` | `/summary` | Jumlah PR per status (untuk 1.2 dan penanda menu) | `ProcurementRequest : Read` | `PurchaseRequestQuery` | `PurchaseRequestSummaryResponse` |
| `GET` | `/{id}` | Detail PR: kepala, baris, cek stok, pembagian rencana, tanda lewat pagu, nomor instance approval | `ProcurementRequest : Read` | — | `PurchaseRequestResponse` |
| `POST` | `/` | Buat PR draft | `ProcurementRequest : Create` | `CreatePurchaseRequestRequest` | `PurchaseRequestResponse` (201) |
| `PUT` | `/{id}` | Ubah PR `DRAFT`/`RETURNED` | `ProcurementRequest : Update` | `UpdatePurchaseRequestRequest` | `PurchaseRequestResponse` |
| `POST` | `/{id}/submit` | Ajukan; alokasi nomor; bagi dalam/luar rencana | `ProcurementRequest : Submit` | header `Idempotency-Key` | `PurchaseRequestResponse` |
| `POST` | `/{id}/cancel` | Batal oleh pengusul (`DRAFT`, `SUBMITTED`, `RETURNED`, `PENDING_APPROVAL`) | `ProcurementRequest : Cancel` | `CancelPurchaseRequestRequest` | `PurchaseRequestResponse` |
| `GET` | `/{id}/history` | Riwayat aksi dan status (3.5) | `ProcurementRequest : Read` | — | `List<DocumentHistoryResponse>` |
| `GET` | `/plan-line-options` | Baris rencana berlaku beserta sisa, untuk barang × unit × tahun | `ProcurementRequest : Create` | `departmentId`, `fiscalYear`, `itemId` | `List<PlanLineQuotaResponse>` |
| `GET` | `/budget-remaining` | Sisa pagu per kategori × sumber dana untuk unit dan tahun PR; dipakai ringkasan "Sisa pagu" layar PR (1.3, `PBJ-DEC-042`). Unit di luar cakupan → 404 | `ProcurementRequest : Read` | `BudgetRemainingQuery` (`fiscalYear`, `departmentId`, `itemCategoryId?`, `fundSourceId?`) | `List<BudgetRemainingResponse>` |
| `GET` | `/{id}/approval` | Langkah dan keputusan `Wfl` PR dalam cakupan; `data: null` bila belum diajukan (1.2, `PBJ-DEC-040`) | `ProcurementRequest : Read` | — | `ProcurementApprovalTimelineResponse` |

> **1.2 (`PBJ-DEC-040`, 16 November 2026).** `PurchaseRequestListItem` bertambah `urgencyDeadline`, `lastActionCode`,
> `lastActionAt`, `lastActorName` (dari riwayat dokumen). `sortBy` menerima `urgency` (mendesak lebih dulu, lalu
> terlama diajukan); antrean verifikasi memakai `urgency` bila klien tidak memilih urutan lain. Endpoint
> `GET /{id}/approval` yang sama tersedia pada need-plans, budgets, dan package-plans dengan izin `Read` masing-masing.

> **Delta implementasi `BE-PBJ-006` (12 November 2026) — menunggu pengesahan ke versi kontrak berikutnya.**
> Tidak ada endpoint yang dihapus; perilaku bisnis tidak berubah.
> - Riwayat tersedia di `GET /{id}/status-history`, bukan `GET /{id}/history`, seragam dengan sub-resource
>   riwayat dokumen lain di repository.
> - Tambahan `GET /filters/metadata` (`ProcurementRequest : Read`) → `PurchaseRequestFilterMetadataResponse`:
>   pilihan status, urgensi, urutan, ukuran halaman.
> - `PurchaseRequestQuery` mendapat `mineOnly` ("PR saya"); `GET /summary` tidak menerima saringan.
> - `POST /` menjawab 200 (pola `ApiResponse` repository), bukan 201.
> - Sudah ada di source: `GET /`, `/summary`, `/filters/metadata`, `/{id}`, `/{id}/status-history`, `POST /`,
>   `PUT /{id}`. Aksi `submit`/`cancel` dan `plan-line-options` menyusul `BE-PBJ-007`.

**Contoh `POST /`:**
```json
{
  "departmentId": "<id Departemen IGD>",
  "fiscalYear": 2027,
  "fundSourceId": "<id Operasional>",
  "neededByDate": "2027-02-15",
  "urgencyLevel": "NORMAL",
  "justification": "Penggantian kursi roda yang rusak di ruang tunggu",
  "lines": [
    { "itemId": "<id KTL-000045 Kursi Roda Standar>", "requestedQuantity": 20,
      "estimatedUnitPrice": 3000000, "needPlanLineKey": "<kunci baris rencana>", "specification": "Rangka baja, roda 24 inci" }
  ]
}
```

**Arti kode bagi pengguna:**
- 404 pada `GET /{id}`: PR tidak ada **atau** milik unit di luar cakupan Anda.
- 409 pada `PUT`: data sudah diubah orang lain (`PBJ-VAL-090`) atau status tidak bisa diubah (`PBJ-VAL-093`).
- 422 pada `submit`: isian belum lengkap, dengan kode `PBJ-VAL-001`..`012`.

### Corporate / Procurement Management / Request / Verification

Base URL: `api/v1/corporate/procurement-management/purchase-request-verifications`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Antrean verifikasi: PR `SUBMITTED` (3.2, 11.2). Saring urgensi untuk 3.4 | `ProcurementRequestVerification : Read` | `PurchaseRequestQuery` | `PagedResult<PurchaseRequestListItem>` |
| `GET` | `/stock-checks` | Daftar hasil cek stok per baris (3.3) | `ProcurementRequestVerification : Read` | `StockCheckQuery` | `PagedResult<StockCheckListItem>` |
| `PUT` | `/{id}/stock-checks` | Catat atau ubah cek stok per baris saat `SUBMITTED` | `ProcurementRequestVerification : Verify` | `RecordStockCheckRequest` | `PurchaseRequestResponse` |
| `POST` | `/{id}/complete` | Selesaikan verifikasi → `FULFILLED_FROM_STOCK` atau `PENDING_APPROVAL` (instance `Wfl` dibuat dan diajukan) | `ProcurementRequestVerification : Verify` | `CompleteVerificationRequest` + `Idempotency-Key` | `PurchaseRequestResponse` |
| `POST` | `/{id}/return` | Kembalikan ke pengusul | `ProcurementRequestVerification : Verify` | `ReturnPurchaseRequestRequest` | `PurchaseRequestResponse` |
| `POST` | `/{id}/reject` | Tolak **[DIKONFIRMASI `PBJ-DEC-033`, `G-04`]** | `ProcurementRequestVerification : Verify` | `RejectPurchaseRequestRequest` | `PurchaseRequestResponse` |
| `POST` | `/{id}/cancel-approved` | Batalkan PR `APPROVED` yang belum masuk paket **[DIKONFIRMASI `PBJ-DEC-033`, `G-04`]** | `ProcurementRequestVerification : CancelApproved` | `CancelPurchaseRequestRequest` | `PurchaseRequestResponse` |

**Contoh `PUT /{id}/stock-checks`:**
```json
{ "expectedRowVersion": "<versi>",
  "lines": [ { "lineId": "<baris 1>", "stockAvailableQuantity": 5, "stockFulfilledQuantity": 5,
               "stockSourceNote": "Gudang Umum lantai 1" } ] }
```

Hasil: kebutuhan beli baris 1 = 15 dan `purchaseTotal` = Rp 45.000.000.

**Persetujuan PR tidak punya endpoint di Pengadaan.** Penyetuju bertindak lewat kotak masuk `Wfl`
(`api/v1/corporate/human-resource/approval-inbox`, sudah tersedia; izin `ApprovalInbox : Approve/Reject/Return`).
Hasilnya disinkronkan ke PR oleh `ProcurementWorkflowLifecycleHandler`.

### Corporate / Procurement Management / Planning / Need Plan

Base URL: `api/v1/corporate/procurement-management/need-plans`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar rencana (versi berlaku bawaan; `includeHistory` untuk semua versi) | `ProcurementNeedPlan : Read` | `NeedPlanQuery` | `PagedResult<NeedPlanResponse>` |
| `GET` | `/{id}` | Detail satu versi beserta pemakaian per baris (dipakai PR, dialokasikan paket) | `ProcurementNeedPlan : Read` | — | `NeedPlanResponse` |
| `POST` | `/` | Buat rencana versi 1 | `ProcurementNeedPlan : Create` | `CreateNeedPlanRequest` | `NeedPlanResponse` (201) |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED` | `ProcurementNeedPlan : Update` | `UpdateNeedPlanRequest` | `NeedPlanResponse` |
| `POST` | `/{id}/submit` | Ajukan ke approval | `ProcurementNeedPlan : Submit` | `Idempotency-Key` | `NeedPlanResponse` |
| `POST` | `/{id}/cancel` | Batalkan draft | `ProcurementNeedPlan : Update` | `{ reason }` | `NeedPlanResponse` |
| `POST` | `/{id}/revisions` | Buat versi baru dari versi `APPROVED` berlaku (2.5) | `ProcurementNeedPlan : Revise` | `{ reason }` | `NeedPlanResponse` (201) |
| `GET` | `/{id}/versions` | Daftar seluruh versi rencana unit-tahun yang sama | `ProcurementNeedPlan : Read` | — | `List<NeedPlanResponse>` |
| `GET` | `/{id}/compare/{otherId}` | Perbandingan sebelum–sesudah per baris | `ProcurementNeedPlan : Read` | — | `NeedPlanVersionCompareResponse` |
| `GET` | `/{id}/history` | Riwayat | `ProcurementNeedPlan : Read` | — | `List<DocumentHistoryResponse>` |

#### Amendment 1.5 — alur tiga tahap, koreksi Keuangan, visibilitas bertahap (`PBJ-DEC-098`..`102`, 2026-11-30)

Status: `Rencana (belum tersedia)` sampai `BE-PBJ-013`/`014` selesai. Kompatibilitas: field angka respons menjadi
**nullable** (bernilai `null` bila tertutup bagi pembaca); field dan parameter baru bersifat tambahan; batal kini
juga sah pada `RETURNED`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Tambahan parameter `view`: `submission` (unit penempatan sendiri; `DRAFT`, `RETURNED`, dan menunggu Kepala Departemen), `history` (unit penempatan sendiri, semua status dan versi), `plan` (halaman utama: sudah lewat Kepala Departemen, ditambah `DRAFT`/`RETURNED` bagi pemegang `Update` + `ReadAllUnits`). Kosong = semua yang terlihat. Urutan `estimatedTotal` diabaikan bagi pembaca lintas unit tanpa `ReadAmount` | `ProcurementNeedPlan : Read` | `NeedPlanQuery.View` | `PagedResult<NeedPlanResponse>` | 200, 422 (`view` tak dikenal → `PBJ-VAL-094`) |
| `POST` | `/{id}/finance-corrections` | Koreksi Keuangan: ubah kuantitas dan/atau harga satuan per baris pada tahap Review Keuangan | `ProcurementNeedPlan : FinanceCorrect` | `NeedPlanFinanceCorrectionRequest` | `NeedPlanResponse` | 200, 403 (`PBJ-VAL-046` bukan penyetuju ditugaskan, `PBJ-VAL-049` pengusul sendiri), 404, 409 (`PBJ-VAL-046` bukan tahap Keuangan, `PBJ-VAL-090`), 422 (`PBJ-VAL-002`, `004`, `042`, `044`, `047`, `048`) |
| `GET` | `/{id}/finance-corrections` | Riwayat koreksi Keuangan dengan nilai sebelum–sesudah per baris | `ProcurementNeedPlan : Read` | — | `List<NeedPlanFinanceCorrectionResponse>` | 200, 404 |
| `POST` | `/{id}/submit` | Tambahan penolakan bila unit rencana ≠ unit HR utama pemohon | (tetap) | (tetap) | (tetap) | + 422 `PBJ-VAL-045` |
| `POST` | `/{id}/cancel` | Batal kini sah pada `DRAFT` dan `RETURNED`; instance `Wfl` yang dikembalikan ditutup lebih dulu | (tetap `Update`) | (tetap) | (tetap) | (tetap) |
| `GET` | `/summary` | Tambahan parameter `view` (nilai sama dengan daftar) agar ringkasan sesuai tab | `ProcurementNeedPlan : Read` | `view` | `NeedPlanSummaryResponse` | 200, 422 `PBJ-VAL-094` |
| `GET` | `attachments?documentType=PBJ_NEED_PLAN&documentId=…` dan unduhannya | 1.5 (`PBJ-DEC-104`): daftar kosong dan unduhan 404 bagi pembaca yang angkanya tertutup | `ProcurementAttachment : Read` | — | `List<ProcurementAttachmentResponse>` | 200, 404 |
| `GET` | `/{id}/compare/{otherId}` | `changeType` baru `HIDDEN` bila baris ada di kedua versi tetapi angka salah satu versi tertutup | `ProcurementNeedPlan : Read` | — | `NeedPlanVersionCompareResponse` | 200, 404, 422 |

**`NeedPlanFinanceCorrectionRequest`:** `expectedRowVersion` (Guid, wajib), `lines` (wajib, minimal 1) berisi
`lineKey` (Guid, wajib), `quantity` (> 0), `estimatedUnitPrice` (≥ 0), `reason` (wajib, maks. 1000).

**Tambahan `NeedPlanResponse`:** `valuesVisible` (bool), `headApprovalStatus`, `financeReviewStatus`,
`finalApprovalStatus` (`NOT_STARTED`, `IN_PROGRESS`, `APPROVED`, `RETURNED`, `REJECTED`, `CANCELLED`, `SKIPPED`),
`currentStepCode` (`PBJ-RKB-01`/`02`/`03` atau null), `isHeadApproved` (bool), `canFinanceCorrect` (bool).
`estimatedTotal` menjadi `decimal?`.

**Tambahan `NeedPlanLineResponse`:** `quantity`, `estimatedUnitPrice`, `estimatedTotal`, `usedByPurchaseRequest`,
`allocatedToPackage`, `remainingForPurchaseRequest` menjadi `decimal?`; baru `isFinanceCorrected` (bool),
`originalQuantity`, `originalUnitPrice`, `originalTotal` (`decimal?`, nilai sebelum koreksi pertama).

**`NeedPlanFinanceCorrectionResponse`:** `id`, `occurredAt`, `actorUserId`, `actorName`, `beforeTotal?`,
`afterTotal?`, `lines[]` berisi `lineKey`, `itemCode`, `itemName`, `measurementName`, `beforeQuantity?`,
`afterQuantity?`, `beforeUnitPrice?`, `afterUnitPrice?`, `beforeTotal?`, `afterTotal?`, `reason`.

**Contoh:** `POST /need-plans/3f…/finance-corrections` dengan `{ "expectedRowVersion": "9a…", "lines": [{ "lineKey":
"c1…", "quantity": 8, "estimatedUnitPrice": 2900000, "reason": "Harga kontrak 2026" }] }` oleh petugas Keuangan yang
memegang tugas `PBJ-RKB-02` → 200, baris menjadi 8 × Rp 2.900.000 = Rp 23.200.000, `isFinanceCorrected = true`,
`originalTotal = 30000000`.

#### Amendment 1.6 — rincian per bagian dan per baris (`PBJ-DEC-145`..`147`, 2026-12-07) · `approved` (Pengguna sesi, 2026-12-07)

Status: `Rencana (belum tersedia)` sampai task backend amandemen ini selesai. Kompatibilitas: tiga endpoint baca
**baru**; endpoint dan DTO yang sudah ada tidak berubah. Ketiganya memakai cakupan yang sama dengan
`GET /?view=plan`: rencana yang boleh dibaca (`PBJ-DEC-101`) dan sudah lewat Kepala Departemen, ditambah
draf/dikembalikan bagi pemegang `Update` + `ReadAllUnits` (`PBJ-DEC-102`). Versi `CANCELLED` tidak dipakai.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/units` | Ringkasan per bagian × tahun anggaran (tab Ringkasan Per Bagian) | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` | `PagedResult<NeedPlanUnitSummaryItem>` | 200, 400 (saringan tak dikenal) |
| `GET` | `/lines` | Rincian per barang/jasa, satu baris per kunci baris lintas versi (tab Seluruh Rincian Kebutuhan dan halaman rincian bagian) | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` | `PagedResult<NeedPlanBreakdownLineItem>` | 200, 400 |
| `GET` | `/lines/summary` | Hitungan status dan total disetujui seluruh baris yang lolos saringan (keterangan "a disetujui · b menunggu · c histori" dan baris total) | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` (tanpa halaman) | `NeedPlanBreakdownSummaryResponse` | 200, 400 |

**Aturan status baris (`PBJ-DEC-146`).** Kelompok = bagian × tahun anggaran. Setiap `lineKey` yang pernah muncul di
versi kelompok itu menjadi satu baris:

| `lineStatus` | Label | `statusGroup` | Syarat | Qty/Total Disetujui |
| --- | --- | --- | --- | --- |
| `APPROVED_FULL` | Disetujui penuh | `APPROVED` | Ada di versi berlaku `APPROVED`, tidak dikoreksi Keuangan | Angka versi berlaku |
| `APPROVED_ADJUSTED` | Disetujui dengan penyesuaian | `APPROVED` | Ada di versi berlaku `APPROVED`, dikoreksi Keuangan pada versi itu | Angka versi berlaku |
| `PENDING` | Menunggu persetujuan | `PENDING` | Tidak ada di versi berlaku; ada di versi `PENDING_APPROVAL` yang sudah lewat Kepala Departemen | `null` |
| `NOT_APPROVED` | Tidak disetujui | `HISTORY` | Selain di atas; versi terakhir yang memuatnya `REJECTED` | `null` |
| `REMOVED_IN_REVISION` | Dihapus pada revisi | `HISTORY` | Selain di atas; versi terakhir yang memuatnya `SUPERSEDED` (revisi yang disetujui tidak lagi memuatnya) | `null` |

Baris yang hanya ada di `DRAFT`, `RETURNED`, atau `PENDING_APPROVAL` yang belum lewat Kepala Departemen tidak
dihitung. Kelompok yang hanya punya versi seperti itu tetap muncul di `/units` (bagi pemegang `Update` +
`ReadAllUnits`) dengan hitungan 0 dan `latestStatus` dokumennya.

**`NeedPlanBreakdownQuery`:** `fiscalYear` (int?, 2000–2100), `neededMonth` (int?, 1–12), `departmentId` (Guid?),
`needType` (`GOODS`/`SERVICE`; kosong = semua; jenis dari `MstProcurementType.IsGoods`), `status` (`APPROVED`/`PENDING`/
`HISTORY`; kosong = semua), `search` (maks. 100; `/lines` = nama atau kode barang, `/units` = nama bagian),
`pageNumber` (≥ 1, bawaan 1), `pageSize` (1–100, bawaan 25). Nilai `needType` atau `status` lain → 400.
Pada `/units`, `needType` diabaikan, `neededMonth` dan `search` menyaring baris yang dihitung, dan `status` memilih
kelompok yang punya ≥ 1 baris berkelompok status itu. Urutan: `/units` tahun turun lalu nama bagian; `/lines` tahun
turun, nama bagian, bulan kebutuhan, nomor urut baris.

**`NeedPlanUnitSummaryItem`:** `departmentId`, `departmentName`, `fiscalYear`, `firstCreatedAt` (dibuat versi
pertama), `goodsItemCount`, `serviceItemCount`, `totalItemCount`, `approvedCount`, `pendingCount`, `historyCount`,
`approvedTotal` (`decimal?`, Σ total baris `APPROVED`; `null` bila angka tertutup), `latestPlanId`,
`latestPlanNumber`, `latestVersionNo`, `latestStatus`, `latestStatusLabel` (versi terbaru yang boleh dibaca; tujuan
tombol Buka Dokumen), `valuesVisible`.

**`NeedPlanBreakdownLineItem`:** `lineKey`, `needPlanId` dan `planNumber` (versi sumber angka dan nama), `lineNo`
(urutan baris di versi itu, urut kode barang, mulai 1), `departmentId`, `departmentName`, `fiscalYear`, `itemId`,
`itemCode`, `itemName`, `needType` (`GOODS`/`SERVICE`), `needTypeLabel` (Barang/Jasa), `measurementName`,
`approvedQuantity?`, `approvedTotal?`, `lineStatus`, `lineStatusLabel`, `statusGroup`, `progressStatus?`
(`NOT_STARTED` "Belum diproses" = belum dipakai PR dan belum dialokasikan paket; `PARTIAL` "Sebagian diproses";
`COMPLETED` "Seluruhnya diproses" = dipakai PR + dialokasikan paket ≥ kuantitas disetujui; `null` bila bukan
`APPROVED`), `progressStatusLabel?`, `neededMonth?`, `fundSourceName?`, `discussionNote?` (alasan koreksi Keuangan
terakhir untuk baris itu pada versi sumber), `firstCreatedAt` (dibuat versi pertama yang memuat baris itu),
`valuesVisible`.

**`NeedPlanBreakdownSummaryResponse`:** `totalCount`, `approvedCount`, `pendingCount`, `historyCount`,
`approvedTotal?`, `valuesVisible` (`false` bila salah satu baris disetujui tertutup bagi pembaca; `approvedTotal`
lalu `null`).

Angka mengikuti `PBJ-DEC-101`: hanya baris `APPROVED` yang membawa angka, dan baris itu berasal dari versi final
sehingga terbuka bagi semua pembaca rencana itu. Tidak ada angka versi yang belum final di ketiga respons.

**Contoh:** `GET /need-plans/lines?fiscalYear=2027&departmentId=8f…&needType=SERVICE` →

```json
{
  "items": [
    { "itemName": "Pemeliharaan server", "planNumber": "RKT-2027-001", "lineNo": 4, "needTypeLabel": "Jasa",
      "approvedQuantity": 1, "measurementName": "Paket", "approvedTotal": 12000000,
      "lineStatus": "APPROVED_FULL", "lineStatusLabel": "Disetujui penuh", "statusGroup": "APPROVED",
      "progressStatus": "NOT_STARTED", "progressStatusLabel": "Belum diproses",
      "neededMonth": 7, "fundSourceName": "Operasional" },
    { "itemName": "Audit keamanan eksternal", "planNumber": "RKT-2027-001", "lineNo": 6,
      "approvedQuantity": null, "approvedTotal": null,
      "lineStatus": "NOT_APPROVED", "lineStatusLabel": "Tidak disetujui", "statusGroup": "HISTORY",
      "progressStatus": null, "neededMonth": 7, "fundSourceName": "Operasional" }
  ],
  "totalData": 2, "pageNumber": 1, "pageSize": 25, "totalPage": 1
}
```

`GET /need-plans/units?fiscalYear=2027` → baris IGD: `goodsItemCount` 5, `serviceItemCount` 2, `approvedCount` 4,
`pendingCount` 1, `historyCount` 2, `approvedTotal` 157000000 → layar menulis "4/7 disetujui · 1 menunggu
persetujuan · 2 histori".

### Corporate / Procurement Management / Planning / Consolidation

Base URL: `api/v1/corporate/procurement-management/plan-consolidations`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Gabungan baris rencana berlaku per barang, beserta rincian unit asal dan sisa belum dialokasikan (2.2) | `ProcurementPackagePlan : Read` | `fiscalYear`, `itemCategoryId?`, `procurementTypeId?` | `List<PlanConsolidationRow>` |

**Contoh baris:** `KTL-000045 Kursi Roda Standar` → total 30 (IGD 3, Rawat Inap 5, Poli 22), sudah
dialokasikan 0, sisa 30.

### Corporate / Procurement Management / Planning / Package Plan

Base URL: `api/v1/corporate/procurement-management/package-plans`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar rencana paket | `ProcurementPackagePlan : Read` | `PackagePlanQuery` | `PagedResult<PackagePlanResponse>` |
| `GET` | `/{id}` | Detail beserta baris dan unit asal | `ProcurementPackagePlan : Read` | — | `PackagePlanResponse` |
| `POST` | `/` | Buat dari baris konsolidasi | `ProcurementPackagePlan : Create` | `CreatePackagePlanRequest` | `PackagePlanResponse` (201) |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED` | `ProcurementPackagePlan : Update` | `UpdatePackagePlanRequest` | `PackagePlanResponse` |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementPackagePlan : Submit` | `Idempotency-Key` | `PackagePlanResponse` |
| `POST` | `/{id}/cancel` | Batalkan | `ProcurementPackagePlan : Cancel` | `{ reason }` | `PackagePlanResponse` |
| `GET` | `/{id}/history` | Riwayat | `ProcurementPackagePlan : Read` | — | `List<DocumentHistoryResponse>` |

### Corporate / Procurement Management / Planning / Budget

Base URL: `api/v1/corporate/procurement-management/budgets`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar pagu berlaku dengan komitmen dan sisa | `ProcurementBudget : Read` | `BudgetQuery` | `PagedResult<BudgetResponse>` |
| `GET` | `/{id}` | Detail satu versi | `ProcurementBudget : Read` | — | `BudgetResponse` |
| `GET` | `/remaining` | Sisa pagu untuk tahun × unit × kategori × sumber dana bagi pemegang izin pagu. Layar PR memakai `purchase-requests/budget-remaining` (1.3, `PBJ-DEC-042`) | `ProcurementBudget : Read` | `BudgetRemainingQuery` | `List<BudgetRemainingResponse>` |
| `POST` | `/` | Buat pagu | `ProcurementBudget : Create` | `CreateBudgetRequest` | `BudgetResponse` (201) |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED` | `ProcurementBudget : Update` | `UpdateBudgetRequest` | `BudgetResponse` |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementBudget : Submit` | `Idempotency-Key` | `BudgetResponse` |
| `POST` | `/{id}/revisions` | Buat versi revisi | `ProcurementBudget : Revise` | `{ reason }` | `BudgetResponse` (201) |
| `GET` | `/{id}/history` | Riwayat | `ProcurementBudget : Read` | — | `List<DocumentHistoryResponse>` |

### Corporate / Procurement Management / Master Data / Item

Base URL: `api/v1/corporate/procurement-management/master-data/items` — **1.1**: sembilan endpoint baku master data (`PBJ-DEC-037`). Sudah ada di source (`BE-PBJ-003`), belum diuji runtime.

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Konfigurasi saringan + pilihan jenis | `ProcurementItem : Read` | — | `ProcurementItemFilterMetadataResponse` |
| `GET` | `/summary` | Total, aktif, nonaktif, barang, jasa, terkait obat | `ProcurementItem : Read` | — | `ProcurementItemSummaryResponse` |
| `GET` | `/` | Daftar katalog | `ProcurementItem : Read` | `ProcurementItemQuery` | `PagedResult<ProcurementItemResponse>` |
| `GET` | `/options` | Pilihan barang aktif untuk form PR/rencana (ber-pagination) | `ProcurementItem : Read` | `ProcurementItemOptionsQuery` | `PagedResult<ProcurementItemOptionResponse>` |
| `GET` | `/{id}` | Detail | `ProcurementItem : Read` | — | `ProcurementItemResponse` |
| `POST` | `/` | Tambah; kode `KTL-…` dibuat server | `ProcurementItem : Create` | `UpsertProcurementItemRequest` | `ProcurementItemResponse` |
| `PUT` | `/{id}` | Ubah penuh | `ProcurementItem : Update` | `UpsertProcurementItemRequest` | `ProcurementItemResponse` |
| `PATCH` | `/{id}/status` | Aktif/nonaktif (menggantikan `activate`/`deactivate` versi 1.0) | `ProcurementItem : Update` | `UpdateProcurementMasterStatusRequest` | `ProcurementItemResponse` |
| `DELETE` | `/{id}` | Hapus lunak; ditolak 400 dengan `errors.code` `PBJ-VAL-071` bila dipakai dokumen (1.3, `PBJ-DEC-041`) | `ProcurementItem : Delete` | — | `ProcurementMasterDeleteResponse` |

### Corporate / Procurement Management / Master Data / Item Category

Base URL: `api/v1/corporate/procurement-management/master-data/item-categories` — **1.1**, menggantikan rute `item-categories` di bawah controller "Reference" 1.0. Sembilan endpoint yang sama bentuknya dengan Item; resource `ProcurementItemCategory : Read/Create/Update/Delete`; request `UpsertProcurementReferenceRequest` (`code`, `name`, `description`, `isActive`), response `ProcurementReferenceResponse`.

### Corporate / Procurement Management / Master Data / Fund Source

Base URL: `api/v1/corporate/procurement-management/master-data/fund-sources` — **1.1**, sama seperti Item Category; resource `ProcurementFundSource`.

### Corporate / Procurement Management / Master Data / Procurement Type

Base URL: `api/v1/corporate/procurement-management/master-data/procurement-types` — **1.1**, hanya baca: `GET /`, `GET /options`, `GET /{id}`; resource `ProcurementType : Read`. Jenis diisi lewat data awal (`PBJ-DEC-024`).

Kode status master: 404 tidak ada/terhapus; 409 kode atau barang serupa sudah ada (`PBJ-VAL-070`); 422 isian tidak sah (`PBJ-VAL-072`); 400 masih dipakai data lain, dengan `errors.code` `PBJ-VAL-071` (1.3, `PBJ-DEC-041`; standar endpoint master data).

### Corporate / Procurement Management / Common / Attachment

Base URL: `api/v1/corporate/procurement-management/attachments`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Lampiran sebuah dokumen (versi berlaku; `includeHistory` untuk semua versi) | `ProcurementAttachment : Read` **dan** hak baca dokumen induk | `documentType`, `documentId` | `List<AttachmentResponse>` |
| `POST` | `/` | Unggah (multipart); isi `replacesAttachmentId` untuk membuat versi baru | `ProcurementAttachment : Upload` **dan** hak ubah dokumen induk | `UploadAttachmentRequest` | `AttachmentResponse` (201) |
| `GET` | `/{id}/download` | Unduh | `ProcurementAttachment : Read` **dan** hak baca dokumen induk | — | berkas (`application/octet-stream`, `Content-Disposition: attachment`) |
| `POST` | `/{id}/deactivate` | Tarik lampiran dari dokumen yang masih draft | `ProcurementAttachment : Upload` | — | `AttachmentResponse` |

Kode 422 `PBJ-VAL-080`..`082` untuk berkas ditolak; 409 `PBJ-VAL-083` bila dokumen sudah final.

#### Amendment 1.7 — sebab penolakan ubah lampiran (`PBJ-DEC-152`; `PBJ-DEC-144` F-2, 2026-12-14) · `approved` (Pengguna sesi, 2026-12-15)

Status: `approved` (Pengguna sesi, 2026-12-15; jawaban "lanjutkan" atas pertanyaan approval 2026-12-15). Perilaku target ini `Rencana (belum tersedia)` sampai
`BE-PBJ-018` selesai. Kalimat 1.6 di atas ("409 `PBJ-VAL-083` bila dokumen sudah final") digantikan tabel berikut
saat amendment ini disetujui; kalimat lama tidak dihapus supaya riwayat terbaca.

**Kompatibilitas.** Tidak ada endpoint, DTO, atau izin baru. Yang berubah bagi klien:

- Unggah, ganti versi, dan tarik lampiran dapat menjawab **403** dengan `errors.code` `PBJ-VAL-084`. Sebelumnya keadaan
  itu dijawab 409 `PBJ-VAL-083`.
- Pesan 409 `PBJ-VAL-083` kini menyebut sebab sebenarnya. Kodenya tetap.
- Klien yang membedakan sebab lewat `errors.code` (misalnya `isAttachmentWindowClosed` di frontend) tetap bekerja.
  Klien yang menganggap setiap 403 sebagai "tidak memegang izin" akan menampilkan notifikasi Akses Ditolak global;
  konsekuensi ini diterima `PBJ-DEC-152`.

**Kode status yang berlaku untuk `POST /` dan `POST /{id}/deactivate`:**

| Keadaan | HTTP | `errors.code` | Pesan | Contoh |
| --- | --- | --- | --- | --- |
| Berhasil | 201 (unggah, ganti versi) / 200 (tarik) | — | "Lampiran berhasil diunggah." | Pengusul mengunggah penawaran ke PR draf miliknya |
| Tidak memegang `ProcurementAttachment : Upload` | 403 | — | Pesan gerbang izin bawaan | Staf tanpa butir Upload di Akses Role (tidak berubah) |
| Dokumen tidak ada, terhapus, atau di luar cakupan baca | 404 | — | "Dokumen tidak ditemukan atau bukan milik unit Anda." | Pengguna unit lain mengunggah ke PR IGD (tidak berubah) |
| Dapat membaca dokumen yang masih dalam jendela unggah, tetapi tidak berhak mengubahnya | **403** | **`PBJ-VAL-084`** | "Anda tidak berhak mengubah lampiran dokumen ini." | Rekan satu unit mengunggah ke PR draf milik orang lain; pemeriksa mengunggah ke SPK draf |
| Dokumen sudah diputuskan | 409 | `PBJ-VAL-083` | "Dokumen sudah final; lampiran tidak dapat diubah." | Unggah ke PR yang sudah disetujui |
| Dokumen sedang diproses atau jenisnya tidak menerima lampiran | 409 | `PBJ-VAL-083` | Pesan per jenis dokumen, `PBJ-PP-VAL` 1.4 bagian 3.1 | Kontrak menunggu persetujuan: "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." |
| Ganti versi atas lampiran yang bukan versi berlaku | 409 | `PBJ-VAL-083` | "Lampiran yang akan diganti bukan versi yang berlaku." | Tidak berubah |
| Tarik lampiran yang sudah tidak berlaku | 409 | `PBJ-VAL-083` | "Lampiran ini sudah tidak berlaku." | Tidak berubah |
| Berkas ditolak (jenis, isi, ukuran, kategori) | 422 | `PBJ-VAL-080`..`082` | Sesuai `PBJ-PP-VAL` | Tidak berubah (as-built `BE-PBJ-017`) |

**Dua sebab sekaligus (`PBJ-ASM-010`, approved 2026-12-15).** Bila dokumen sudah diputuskan atau sedang diproses **dan** pengguna juga
tidak berhak mengubah, jawabannya 409 `PBJ-VAL-083`. Sebab keadaan dokumen didahulukan karena tidak seorang pun dapat
mengubah dokumen itu. **Contoh:** pemeriksa (tanpa `ProcurementContract : Update`) mengunggah ke SPK yang menunggu
persetujuan → 409 dengan pesan jendela arsip kontrak, bukan 403.

**`GET /` dan `GET /{id}/download` tidak berubah:** 200, atau 404 tanpa kode.

**Contoh respons 403:**

```json
{
  "success": false,
  "statusCode": 403,
  "message": "Anda tidak berhak mengubah lampiran dokumen ini.",
  "data": null,
  "errors": { "code": "PBJ-VAL-084" }
}
```

**Dampak ke sub-modul lain** (dicatat, tidak diubah di amendment ini):

| Dokumen | Kalimat yang terdampak | Tindak lanjut |
| --- | --- | --- |
| `kontrak-pelaksanaan` `PBJ-KP-PERM` 1.2 bagian 4.1 | "Bunyi pesannya bagi pengguna tanpa hak ubah pada dokumen draf masih 'sudah final' (temuan F-2 …)" | Amandemen kecil sesudah `BE-PBJ-018`: tanpa hak ubah di dalam jendela → 403 `PBJ-VAL-084` |
| `kontrak-pelaksanaan` `03-frontend-architecture.md` bagian 4.4.1 butir 2 | Belum menyebut 403 `PBJ-VAL-084`; kalimat "Selama `BE-PBJ-018` ⛔ …" | Tambah butir 403: pesan server tampil di panel, dokumen induk tidak dimuat ulang |
| `kontrak-pelaksanaan` `PBJ-KP-API` 1.2 baris "Pesan 409 `PBJ-VAL-083` … (`PBJ-DEC-144` F-2)" | Menunjuk gerbang ini | Ditutup saat `BE-PBJ-018` selesai |
| `pemilihan-penyedia`, `manajemen-vendor` | Kontrak tidak menyebut `PBJ-VAL-083`; hanya laporan task (`BE-PBJ-PS-006`, `BE-PBJ-VD-004`) yang mencatat perilaku lama | Tidak perlu amandemen kontrak; laporan lama tetap sebagai bukti historis |

#### Amendment 1.8 — penyelarasan dengan perilaku sesudah `BE-PBJ-018` dan `BE-PBJ-019` (2026-12-17) · `approved` (`PBJ-DEC-153`, 2026-12-17)

Status: `approved` (`PBJ-DEC-153`, Pengguna sesi, 2026-12-17). Amendment ini **tidak** mengubah tabel kode status 1.7, `PBJ-DEC-152`,
`PBJ-ASM-010`, atau jendela unggah dokumen mana pun. Yang berubah hanya tiga kalimat di Amendment 1.7 yang ditulis
sebelum perilakunya dibangun dan kini tidak lagi sesuai kenyataan. Kalimat 1.7 tidak dihapus supaya riwayat terbaca;
sejak amendment ini disetujui, bunyi di kolom "Bunyi 1.8" yang berlaku.

**Kompatibilitas.** Tidak ada perubahan server, klien, endpoint, DTO, izin, kode status, atau bunyi pesan.

| No | Kalimat 1.7 | Bunyi 1.8 | Bukti |
| --- | --- | --- | --- |
| (a) | "Perilaku target ini `Rencana (belum tersedia)` sampai `BE-PBJ-018` selesai." | Perilaku 1.7 sudah tersedia. `BE-PBJ-018` ✅ (16 Desember 2026) memasang mekanisme sebab di `Common` dan sebab untuk PR, rencana kebutuhan, rencana paket, dan pagu. `BE-PBJ-019` ✅ (17 Desember 2026) memasang sebab untuk 13 jenis dokumen sub-modul lain: `kontrak-pelaksanaan` 7, `pemilihan-penyedia` 3, `manajemen-vendor` 3 | Laporan `task/report/backend/BE-PBJ-018.md` (uji API 18/18 `PASS`); laporan `task/report/backend/BE-PBJ-019.md` bagian 5 (uji API 26/26 `PASS`) |
| (b) | "Klien yang menganggap setiap 403 sebagai 'tidak memegang izin' akan menampilkan notifikasi Akses Ditolak global; konsekuensi ini diterima `PBJ-DEC-152`." | Pada 403 `PBJ-VAL-084`, frontend menampilkan pesan server di panel lampiran, berkas tidak tersimpan, dan dokumen induk **tidak** dimuat ulang. `InstanceAxios` juga mengirim event `quilvian:access-denied` untuk setiap 403, tetapi di frontend `51ec9ca78` penerima event itu (`AccessDeniedListener`) belum dipasang di layout mana pun. Akibatnya tidak ada notifikasi Akses Ditolak global yang terlihat; yang terlihat pengguna hanya pesan di panel. Pengguna menerima perilaku ini pada 17 Desember 2026 | Laporan `BE-PBJ-019` bagian 5.2 (`AT-PP-92-403`) dan bagian 7; `InstanceAxios.jsx` (`notifyAccessDenied`); `app-notification-provider.jsx` (`AccessDeniedListener` tanpa pemakai) |
| (c) | Tabel "Dampak ke sub-modul lain", tiga baris `kontrak-pelaksanaan` | Ketiga baris ditangani set kontrak `kontrak-pelaksanaan` 1.3 (`approved`, `PBJ-DEC-153`, 17 Desember 2026): `PBJ-KP-PERM` 1.3 bagian 4.1, `03-frontend-architecture.md` amandemen A-2 bagian 4.4.1 butir 2, dan `PBJ-KP-API` 1.3 bagian 6, 7 (baris F-2), dan 11. Baris `pemilihan-penyedia` dan `manajemen-vendor` tetap | Berkas kontrak `kontrak-pelaksanaan` yang disebut |

**Contoh (b).** Petugas pengadaan membuka detail kontrak `SPK-000044` yang berstatus Aktif. Selagi layar terbuka, admin
mencabut butir `ProcurementContract : Update` dari perannya di Akses Role. Petugas lalu mengunggah sebuah berkas.
Server menjawab 403 `PBJ-VAL-084`. Panel lampiran menampilkan "Anda tidak berhak mengubah lampiran dokumen ini.",
daftar lampiran tetap dua baris, dan kontrak tidak dimuat ulang. Tidak ada notifikasi atau dialog lain yang muncul.

**Bila penerima event kelak dipasang.** Bila `AccessDeniedListener` dipasang di layout frontend, notifikasi Akses
Ditolak global akan ikut muncul pada 403 ini tanpa perubahan server. Itu perubahan frontend di luar amendment ini.
Hasil yang diharapkan `AT-PP-92` perlu ditinjau ulang saat perubahan itu direncanakan.

**Catatan keputusan.** Kalimat yang sama dengan (b) juga ada di bagian "Konsekuensi yang diterima" `PBJ-DEC-152`
(`00-interview-decisions.md`). Decision log tidak diubah oleh amandemen kontrak. Kalimat itu dikoreksi oleh
`PBJ-DEC-153` butir c, keputusan yang menyetujui amendment ini.

### Amendment 1.9 — isian Jumlah dan Harga Perkiraan (`PBJ-DEC-154`, 2026-12-17) · `draft`

Status: `draft`, menunggu approval Pengguna sesi (Product Owner Pengadaan). Selama masih `draft`, endpoint di bawah
berperilaku seperti 1.8, dan builder belum boleh mengerjakan amendment ini.

Dasar: `PBJ-DEC-154` (approved 2026-12-17) dan kriteria penerimaan `PBJ-AC-051`. Bunyi aturan, kapasitas kolom, dan
pesan ada di `PBJ-PP-VAL` 1.5 bagian 1.1. Amendment ini hanya mencatat tiga hal: endpoint mana yang memeriksa aturan
itu, bentuk jawaban galatnya, dan satu field baca-saja baru di response. Source acuan: backend `14a8e3177`, frontend
`51ec9ca78`.

**Kompatibilitas.**

- Tidak ada endpoint, izin, model, kolom, atau migration baru. Nama dan tipe field request tidak berubah, dan angka
  tetap dikirim sebagai JSON number.
- Request yang dulu diterima dapat ditolak 422 setelah amendment ini dibangun:
  - Jumlah dengan lebih dari 4 desimal. Dulu database membulatkannya diam-diam, misalnya 0,12345 tersimpan 0,1235.
  - Jumlah pecahan untuk satuan yang tidak boleh pecahan, pada rencana kebutuhan, koreksi Keuangan, rencana paket, dan
    cek stok. Dulu hanya Simpan PR yang memeriksanya.
  - Harga Perkiraan dengan sen. Dulu tersimpan apa adanya.
  - Nilai yang tidak muat di kolom. Dulu dugaan kuat berakhir galat 500 dari database; dugaan ini belum diuji runtime.
- Ajukan rencana kebutuhan memeriksa ulang baris yang tersimpan. Dulu Ajukan hanya memeriksa ada tidaknya baris
  (`PBJ-VAL-001`).
- Bunyi pesan `PBJ-VAL-003` berubah dari "Satuan {satuan} tidak boleh pecahan." menjadi "Baris {n}: satuan {satuan}
  tidak boleh pecahan.". Klien yang membedakan galat lewat `errors.code` tidak terdampak.
- Galat `PBJ-VAL-002` dan `003` saat Simpan PR kini mengisi `errors.lineNo`. Dulu field itu kosong untuk kedua kode
  tersebut.
- Response baris mendapat field baru `isDecimalAllowed`. Perubahan ini aditif, sehingga klien yang mengabaikan field
  tak dikenal tidak terdampak.

**Bentuk jawaban 422.** Bentuknya as-is dan tidak berubah: `message` berisi pesan bagi pengguna, `errors.code` berisi
kode `PBJ-VAL`, dan `errors.lineNo` berisi nomor baris yang ditolak. Untuk galat total dokumen, `errors.lineNo` bernilai
`null`. Server berhenti pada pelanggaran pertama, sehingga satu jawaban hanya menyebut satu baris. Layar memeriksa semua
baris lebih dulu, sehingga pengguna biasanya sudah melihat semua baris yang salah sebelum menekan Simpan.

```json
{
  "success": false,
  "statusCode": 422,
  "message": "Baris 3: jumlah paling banyak 4 angka di belakang koma.",
  "data": null,
  "errors": { "code": "PBJ-VAL-013", "lineNo": 3 },
  "timestamp": "2027-01-12T09:14:03"
}
```

Nama field pembungkus mengikuti `ApiResponse<object>.Fail` (`Responses/ApiResponse.cs`) yang sudah dipakai controller
`Planning` dan `Request`.

#### Endpoint yang memeriksa aturan

Hak akses, request, dan response setiap endpoint tidak berubah. Kolom "Aturan" merujuk kode di `PBJ-PP-VAL` 1.5.

**Corporate / Procurement Management / Planning / Need Plan** · Base URL
`api/v1/corporate/procurement-management/need-plans`

| Method | Path | Kegunaan | Hak akses | Field yang diperiksa | Aturan | Kode status tambahan |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/` | Buat rencana versi 1 | `ProcurementNeedPlan : Create` | `lines[].quantity`, `lines[].estimatedUnitPrice`, total rencana | `003`, `013`, `014`, `015` (baru); `002`, `004` (tetap) | 422 |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED`, termasuk versi revisi | `ProcurementNeedPlan : Update` | Sama dengan `POST /` | Sama dengan `POST /` | 422 |
| `POST` | `/{id}/submit` | Ajukan ke approval | `ProcurementNeedPlan : Submit` | Baris tersimpan dan total rencana | `002`, `003`, `004`, `013`, `014`, `015` (**baru**: dulu hanya `001`) | 422 |
| `POST` | `/{id}/finance-corrections` | Koreksi Keuangan | `ProcurementNeedPlan : FinanceCorrect` | `lines[].quantity`, `lines[].estimatedUnitPrice`, total rencana sesudah koreksi | `003`, `013`, `014`, `015` (baru); `002`, `004`, `044`, `047`, `048` (tetap) | 422 |
| `POST` | `/{id}/revisions` | Buat versi baru | `ProcurementNeedPlan : Revise` | Tidak ada; request tidak membawa baris | Tidak berubah. Baris lama disalin apa adanya | — |

**Corporate / Procurement Management / Request / Purchase Request** · Base URL
`api/v1/corporate/procurement-management/purchase-requests`

| Method | Path | Kegunaan | Hak akses | Field yang diperiksa | Aturan | Kode status tambahan |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/` | Buat PR draft | `ProcurementRequest : Create` | `lines[].requestedQuantity`, `lines[].estimatedUnitPrice`, nilai diminta baris, total PR | `013`, `014`, `015` (baru); `002`, `003`, `004` (tetap, kini dengan `lineNo`) | 422 |
| `PUT` | `/{id}` | Ubah PR `DRAFT`/`RETURNED` | `ProcurementRequest : Update` | Sama dengan `POST /` | Sama dengan `POST /` | 422 |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementRequest : Submit` | Baris tersimpan dan total PR | `003`, `013`, `014`, `015` (baru); `002` (tetap) | 422 |

**Corporate / Procurement Management / Request / Verification** · Base URL
`api/v1/corporate/procurement-management/purchase-request-verifications`

| Method | Path | Kegunaan | Hak akses | Field yang diperiksa | Aturan | Kode status tambahan |
| --- | --- | --- | --- | --- | --- | --- |
| `PUT` | `/{id}/stock-checks` | Catat cek stok per baris | `ProcurementRequestVerification : Verify` | `lines[].stockAvailableQuantity`, `lines[].stockFulfilledQuantity` | `003`, `013`, `015` (baru; hanya kapasitas Jumlah); `020` (tetap) | 422 |

Baris cek stok ditandai **konfirmasi saat approval**. `PBJ-DEC-154` butir (a) menyebut "baris PR" tanpa merinci isian
cek stok. Desain ini menghitung isian cek stok sebagai bagian baris PR, karena Jumlah dipenuhi dari stok menentukan
Jumlah beli baris PR. Bila pemilik menolak, baris ini dihapus dari amendment tanpa mengubah baris lain.

**Corporate / Procurement Management / Planning / Package Plan** · Base URL
`api/v1/corporate/procurement-management/package-plans`

| Method | Path | Kegunaan | Hak akses | Field yang diperiksa | Aturan | Kode status tambahan |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/` | Buat dari baris konsolidasi | `ProcurementPackagePlan : Create` | `lines[].allocatedQuantity`, nilai alokasi baris, nilai rencana paket | `003`, `013`, `015` (baru); `050`, `051` (tetap) | 422 |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED` | `ProcurementPackagePlan : Update` | Sama dengan `POST /` | Sama dengan `POST /` | 422 |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementPackagePlan : Submit` | Baris tersimpan dan nilai rencana paket | `003`, `013`, `015` (baru); `050`, `051` (tetap) | 422 |

Rencana paket tidak punya isian harga. Harganya diambil dari baris rencana kebutuhan, sehingga `PBJ-VAL-014` tidak
berlaku di sini.

Endpoint lain tidak berubah. Pagu (`budgets`) berada di luar `PBJ-DEC-154`. Konsolidasi (`plan-consolidations`) hanya
membaca data. Isian "Jumlah dialokasikan" di layar Konsolidasi dikirim lewat `POST package-plans/`.

#### Field baru `isDecimalAllowed` di response baris

Layar butuh tahu apakah satuan baris boleh pecahan untuk menerapkan `PBJ-VAL-003` sebelum menyimpan. Saat ini
penanda itu hanya ada di `ProcurementItemResponse` dan `ProcurementItemOptionResponse` (master barang). Baris yang
sudah tersimpan belum membawanya.

| DTO response | Field baru | Tipe | Sumber | Dipakai layar |
| --- | --- | --- | --- | --- |
| `NeedPlanLineResponse` | `isDecimalAllowed` | `bool` | `MstMeasurement.IsDecimalAllowed` dari satuan barang baris | Editor baris draf dan revisi; Review Keuangan |
| `PurchaseRequestLineResponse` | `isDecimalAllowed` | `bool` | Sama | Baris PR dan isian cek stok; keduanya di komponen baris detail PR |
| `PackagePlanLineResponse` | `isDecimalAllowed` | `bool` | Sama | Detail rencana paket |
| `PlanConsolidationRow` | `isDecimalAllowed` | `bool` | Sama, per barang | Isian "Jumlah dialokasikan" di Konsolidasi |

`StockCheckListItem` (Daftar Hasil Cek Stok) tidak mendapat field ini karena layarnya hanya menampilkan angka, tanpa isian.

Field ini wajib ada (tidak `null`) dan hanya dibaca. Server tetap menjadi penjaga: nilai field ini tidak pernah
dikirim balik dan tidak dipakai server untuk memutuskan. Baris baru yang belum tersimpan memakai
`ProcurementItemOptionResponse.isDecimalAllowed` dari pilihan barang.

**Contoh response baris rencana kebutuhan** (dipotong):

```json
{
  "lineKey": "7c1e…",
  "itemCode": "BRG-00412",
  "itemName": "Kapas",
  "measurementName": "kg",
  "isDecimalAllowed": true,
  "quantity": 0.125,
  "estimatedUnitPrice": 85000,
  "estimatedTotal": 10625
}
```

#### Batas angka di layar (konfirmasi saat approval)

Angka JavaScript hanya tepat sampai 15 digit bermakna. Kapasitas Jumlah (18 digit bermakna) dan Harga (16 digit)
melampaui batas itu. Angka yang lebih panjang dari 15 digit dapat berubah diam-diam saat layar mengubahnya menjadi
angka untuk dikirim. Hal itu melanggar `PBJ-DEC-154` butir (f).

Desain ini mengusulkan batas teknis **khusus layar**: isian dengan lebih dari 15 digit bermakna ditandai salah dengan
pesan "Angka terlalu panjang untuk diproses layar (paling banyak 15 digit)." Simpan ditahan. Server tetap menerima
sampai kapasitas kolom bagi klien API lain. Batas layar ini setara dengan Harga Rp 999.999.999.999.999 (999 triliun)
atau Jumlah 99.999.999.999,9999. Keduanya jauh di atas nilai pengadaan rumah sakit yang wajar.

Batas ini bukan batas bisnis, tetapi tetap menambah satu batas di luar `PBJ-DEC-154` butir (b). Karena itu batas ini
ditandai **konfirmasi saat approval**. Pilihan lain adalah mengirim dan menerima angka sebagai teks. Pilihan itu
mengubah tipe response untuk semua konsumen, sehingga menjadi perubahan yang tidak kompatibel.

---

## Perubahan internal `Wfl` (tanpa endpoint baru)

| Perubahan | Dampak bagi konsumen API existing |
| --- | --- |
| `RequestContext` menerima `conditionCodes: string[]` | Tidak ada. Konteks lama tanpa field ini bekerja seperti sekarang |
| `MstWorkflowStep.ActivationConditionCode` | Endpoint pengaturan langkah workflow existing ikut menampilkan dan menerima field ini. **Perlu dicek** pada DTO langkah saat implementasi; bila DTO tidak memuatnya, langkah ber-kode diatur lewat data awal |
| Penangan `PBJ_*` terdaftar | Kotak masuk menampilkan instance Pengadaan bersama HR. Saringan `WorkflowCategory = "Procurement"` tersedia lewat definisi |
