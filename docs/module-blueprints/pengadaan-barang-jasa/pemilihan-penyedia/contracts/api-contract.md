# Pemilihan Penyedia — Kontrak API

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-PS-API` · `last_changed_in: 1.2` · status `approved` (`PBJ-DEC-107`, Pengguna sesi, 2026-12-03). Seluruh isi 1.2 tersedia di server sejak `BE-PBJ-PS-016` ✅ (3 Desember 2026, uji runtime 11/11) |
| Pemilik | Pengguna sesi (Product Owner Pengadaan). Versi 1.0: `approved_by: Pengguna sesi`, `approved_at: 2026-11-26`. Versi 1.1: `approved_by: Pengguna sesi`, `approved_at: 2026-12-03` (`PBJ-DEC-106`). Versi 1.2: `approved_by: Pengguna sesi`, `approved_at: 2026-12-03` (`PBJ-DEC-107`) |
| Masukan | **1.2:** `PBJ-DEC-107`, `PBJ-AC-037`, source `ProcurementPackagePreparationService` (`UpdateEvaluatorsAsync`, `GetEvaluatorOptionsAsync`) di `c2e29200`. **1.1:** versi 1.0; laporan task `BE-PBJ-PS-001`..`015` (tabel delta `D-*` dan bagian "Dokumentasi endpoint"); keputusan pemilik 2 Desember 2026 untuk calon evaluator (`BE-PBJ-PS-007` bagian 8) dan linimasa penetapan (`BE-PBJ-PS-013` bagian 8); `PBJ-DEC-097` (`PBJ-VAL-091` = 409); laporan kesiapan 3 Desember 2026 (`G-06`) |
| Source yang dicocokkan | Backend `c2e29200` (branch `sukmagp`): 5 controller Sourcing dan 3 controller master pemilihan, 82 endpoint. Frontend `df22c4e92` (branch `sukmagpV2`): `package-service.js`, `rfq-service.js`, `quotation-service.js`, `technical-evaluation-service.js`, `award-service.js`, `sourcing-master-data-service.js`, `procurement-approval-service.js` |
| Kompatibilitas | Tidak ada endpoint yang dihapus, dan tidak ada perilaku baru. Versi 1.1 menyamakan teks kontrak dengan perilaku yang sudah berjalan dan sudah dipakai frontend. Bagi klien yang ditulis dari teks 1.0, tiga hal berbeda: (a) daftar dibungkus `ApiResponse<PagedResult<T>>`, bukan `PagedResult<T>` polos; (b) riwayat berbentuk `ApiResponse<List<DocumentHistoryResponse>>`, bukan halaman; (c) nama DTO aksi status menjadi spesifik per aksi (isinya tetap `expectedRowVersion`, ditambah `reason` bila perlu). Frontend `sukmagpV2` sudah memakai bentuk 1.1, sehingga tidak ada layar yang perlu diubah. **Versi 1.2** menambah satu penolakan (422 `PBJ-VAL-150`) pada `PUT /procurement-packages/{id}/evaluators`; bentuk request dan respons tidak berubah. Klien yang hanya mengirim calon dari `evaluator-options`, seperti layar Detail Paket, tidak terdampak |

## Riwayat versi

| Versi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| 1.0 | 26 November 2026 | `approved` (`PBJ-DEC-095`) | Kontrak awal. Seluruh endpoint berlabel "Rencana (belum tersedia)" |
| 1.1 | 3 Desember 2026 | `approved` (`PBJ-DEC-106`) | Seluruh 82 endpoint tersedia; 2 endpoint amandemen (calon evaluator, linimasa penetapan); 5 endpoint tambahan yang dibangun sebagai permukaan teknis (`GET /procurement-packages/summary`, `GET /procurement-rfqs/{id}/history`, `GET /procurement-package-awards/filters/metadata`, `GET /procurement-package-awards/{id}/history`, ditambah kode status per endpoint); bentuk request dan respons yang sebenarnya. Rinciannya di bagian 9 |
| 1.2 | 3 Desember 2026 | `approved` (`PBJ-DEC-107`) | Penegakan calon evaluator pada `PUT /procurement-packages/{id}/evaluators` (`PBJ-DEC-107`): akun yang baru ditambahkan wajib calon, 422 `PBJ-VAL-150`. Tersedia sejak `BE-PBJ-PS-016` ✅ (3 Desember 2026). Rinciannya di bagian 10 |

---

## 1. Status endpoint

Seluruh endpoint di dokumen ini **tersedia** di backend `c2e29200`: 55 endpoint Sourcing dan 27 endpoint master
pemilihan. Setiap endpoint memakai `[AccessAction]` dan `[AccessPermission]`; tidak ada yang `AllowAnonymous`.
Tanda **(baru 1.1)** menandai endpoint yang tidak tercantum di versi 1.0. Saat ini tidak ada aturan berlabel **Rencana (belum tersedia)**: penegakan calon evaluator versi 1.2 tersedia sejak `BE-PBJ-PS-016` ✅ (3 Desember 2026, uji runtime 11/11); kodenya berada di working tree di atas `c2e29200` dan belum di-commit.

Base URL: `api/v1/corporate/procurement-management`.

## 2. Konvensi bersama

| Hal | Aturan |
| --- | --- |
| Bungkus respons | Satu data: `ApiResponse<T>`. Daftar berhalaman: `ApiResponse<PagedResult<T>>`. Riwayat: `ApiResponse<List<DocumentHistoryResponse>>` (bentuk yang sama dengan PR dan Vendor, satu komponen riwayat di layar) |
| Versi data | Setiap perubahan mengirim `expectedRowVersion` (GUID) di body. Satu-satunya `DELETE` (`/procurement-packages/{id}/sources/{sourceId}`) mengirimnya sebagai query `?expectedRowVersion=…`. Versi yang sudah berubah → 409 `PBJ-VAL-090` |
| Tekan ganda | Header `Idempotency-Key` **opsional** pada empat aksi: ajukan persiapan, kirim RFQ, tutup RFQ, nyatakan RFQ gagal. Kunci yang sama mengembalikan hasil pertama tanpa membuat instance atau nomor kedua. Aksi lain dilindungi `expectedRowVersion` |
| Waktu | Field waktu bertipe `DateTime`. Tanpa zona waktu dianggap WIB; dengan zona dikonversi ke UTC. Respons memakai UTC. Contoh: `"2027-04-12T16:00:00"` tersimpan dan dikembalikan sebagai `"2027-04-12T09:00:00+00:00"` |
| Saringan daftar | `startDate`/`endDate`/`customPeriod`, 1–2 saringan relevan, status, `search`, `pageNumber`, `pageSize` (`PBJ-DEC-055`, `PBJ-FE-004`). Pilihan periode, urutan, dan jumlah baris dibaca dari `GET /filters/metadata` |
| Label status | `GET /filters/metadata` mengembalikan label berbahasa Indonesia untuk setiap kode status (mis. `READY_FOR_RFQ` = "Siap RFQ", `ORDERED` = "Sudah Dipesan"). Detail paket dan ringkasan PR juga memuat `statusLabel`. Layar boleh memakai label sendiri |
| Panjang isian | Batas panjang ditegakkan validasi model (`[MaxLength]`). Pelanggarannya dijawab 400 dengan pesan bawaan ASP.NET berbahasa Inggris; service memeriksa batas yang sama sebagai penjaga kedua |

### 2.1 Harga terbatas (`PBJ-DEC-079`)

| Aturan | Akibat bagi pengguna tanpa `ProcurementPackage : ReadPrice` |
| --- | --- |
| Field harga (HPS, harga satuan, total, PPN rupiah, selisih HPS, nilai pada peringkat) | Bernilai `null`. Respons paket dan penawaran memuat `canViewPrice` agar layar tahu sebabnya |
| Persentase PPN (`taxPercent`) dan penanda `isOverHps` | Tetap tampil: persentase adalah status pajak vendor, `isOverHps` adalah penanda kondisi persetujuan, keduanya bukan nilai harga |
| Urutan daftar paket menurut `hpsTotal` | Diabaikan; daftar kembali diurut menurut tanggal dibuat, karena urutan nilai membocorkan peringkat harga |
| Mengubah HPS satuan di `PUT /procurement-packages/{id}` | 403. Judul, spesifikasi, dan metode tetap boleh diubah tanpa mengirim HPS |
| Mencatat negosiasi | 403, walaupun memegang `ProcurementQuotation : Negotiate` |
| Checklist dokumen berkategori harga | `isFulfilled` bernilai `null`, sehingga keberadaan lampiran harga tidak terbaca |
| Endpoint `technical-evaluations` | Tidak memuat field harga sama sekali, untuk siapa pun |

**Contoh:** Keuangan memegang `ProcurementPackageAward : Read` tanpa `ReadPrice`. Di daftar penetapan ia melihat nilai
penetapan dan tanda "Di atas HPS", tetapi tidak melihat HPS maupun harga per vendor.

### 2.2 Cakupan unit (`PBJ-DEC-020`)

Tanpa `ProcurementPackage : ReadAllUnits`, pengguna hanya melihat paket yang memuat baris PR (belum dilepas) dari unit
penempatannya, atau paket yang penanggung jawabnya (`picUserId`) adalah dirinya. Data di luar cakupan dijawab **404**,
sama dengan data yang tidak ada, sehingga keberadaannya tidak bocor. Aturan ini juga berlaku bagi baris PR yang dikirim
saat membuat atau menambah paket.

### 2.3 Kode status

| Kode | Arti bagi pengguna |
| --- | --- |
| 200 / 201 | Berhasil |
| 400 | Isian tidak lengkap atau formatnya salah. Juga: hapus master yang sudah dipakai (`errors.code` `PBJ-VAL-071`, `PBJ-DEC-041`); dokumen wajib tanpa atau dengan dua cakupan sekaligus |
| 401 | Belum masuk |
| 403 | Tidak berizin; aturan pemisahan tugas (`PBJ-VAL-135`); bukan pemohon instance saat menarik pengajuan; perubahan harga tanpa `ReadPrice` |
| 404 | Data tidak ada atau di luar cakupan Anda |
| 409 | Status tidak mengizinkan (`PBJ-VAL-128`), data basi (`PBJ-VAL-090`), bentrok keunikan, atau alur persetujuan belum dikonfigurasi (`PBJ-VAL-091`, selalu 409 sejak `PBJ-DEC-097`). Rentang HPS metode yang tumpang tindih dijawab 409 tanpa `errors.code`, dengan pesan yang menyebut metode yang bentrok |
| 422 | Aturan bisnis menolak; `errors.code` menyebut aturannya (`PBJ-VAL-120`..`149`, lihat `validation-matrix.md`) |

Di tabel endpoint di bawah, angka dalam kurung adalah tiga digit terakhir `errors.code`; misalnya `409 (090, 128)` berarti
409 dengan `PBJ-VAL-090` atau `PBJ-VAL-128`.

---

## 3. Endpoint Sourcing

### Corporate / Procurement Management / Sourcing / Procurement Package

Base URL: `/procurement-packages` — **tersedia**. Controller `ProcurementPackagesController`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Status (11) beserta label, jenis pengadaan aktif, tahun, periode, urutan | `ProcurementPackage : Read` | — | `ApiResponse<PackageFilterMetadataResponse>` | 200 |
| `GET` | `/summary` **(baru 1.1)** | Total dan jumlah per status, dalam cakupan | `ProcurementPackage : Read` | — | `ApiResponse<PackageSummaryResponse>` | 200 |
| `GET` | `/` | Daftar paket | `ProcurementPackage : Read` | `PackageQuery` | `ApiResponse<PagedResult<PackageListItem>>` | 200, 422 (094) |
| `GET` | `/request-summary` | Ringkasan paket per baris PR untuk layar PR, tanpa harga (`PBJ-DEC-079`, `080`) | `ProcurementPackage : ReadSummary` | `purchaseRequestId` (query, wajib) | `ApiResponse<List<PackageRequestSummary>>` | 200, 400, 403, 404 |
| `GET` | `/packageable-request-lines` | Baris PR `APPROVED` yang belum berpaket | `ProcurementPackage : Create` | `PackageableRequestLineQuery` | `ApiResponse<PagedResult<PackageableRequestLineResponse>>` | 200 |
| `POST` | `/` | Buat paket draf dari baris PR (`PBJ-DEC-071`) | `ProcurementPackage : Create` | `CreatePackageRequest` | `ApiResponse<PackageResponse>` | 201, 400, 404, 409 (120, 121), 422 (122, 123) |
| `GET` | `/{id}` | Detail paket: barang, sumber baris PR, checklist, kriteria, evaluator, RFQ | `ProcurementPackage : Read` | — | `ApiResponse<PackageResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah judul, spesifikasi, HPS satuan, metode, alasan di luar rentang | `ProcurementPackage : Update` (+ `ReadPrice` bila mengubah HPS) | `UpdatePackagePreparationRequest` | `ApiResponse<PackageResponse>` | 200, 400, 403, 404, 409 (090, 128, 149), 422 (125, 126) |
| `POST` | `/{id}/lines` | Tambah baris PR | `ProcurementPackage : Update` | `AddPackageLinesRequest` | `ApiResponse<PackageResponse>` | 200, 400, 404, 409 (090, 120, 121, 128), 422 (122, 123) |
| `DELETE` | `/{id}/sources/{sourceId}` | Lepas satu baris PR (hanya `DRAFT`/`PREPARATION_RETURNED`; baris terakhir tidak dapat dilepas) | `ProcurementPackage : Update` | query `expectedRowVersion` | `ApiResponse<PackageResponse>` | 200, 400, 404, 409 (090, 128) |
| `GET` | `/{id}/method-suggestion` | Semua metode aktif yang rentangnya mencakup HPS paket | `ProcurementPackage : Read` | — | `ApiResponse<MethodSuggestionResponse>` | 200, 404 |
| `PUT` | `/{id}/items/{itemId}/criteria` | Ganti kriteria teknis satu barang | `ProcurementPackage : Update` | `UpdateTechnicalCriteriaRequest` | `ApiResponse<PackageResponse>` | 200, 400, 404, 409 (090, 128) |
| `GET` | `/{id}/evaluator-options` **(baru 1.1)** | Calon evaluator teknis paket (keputusan pemilik 2 Desember 2026) | `ProcurementPackage : Update` | `search` (query, opsional) | `ApiResponse<List<PackageEvaluatorOptionResponse>>` | 200, 403, 404 |
| `PUT` | `/{id}/evaluators` | Ganti daftar evaluator aktif. Akun yang baru ditambahkan wajib calon (1.2, tersedia sejak `BE-PBJ-PS-016`) | `ProcurementPackage : Update` | `UpdateEvaluatorsRequest` | `ApiResponse<PackageResponse>` | 200, 400, 404, 409 (090, 128); 422 (150) mulai 1.2 |
| `POST` | `/{id}/preparation/submit` | Ajukan persiapan ke `Wfl`; nomor `PKT` dialokasikan pada pengajuan pertama | `ProcurementPackage : Submit` | `SubmitPackagePreparationRequest` + header `Idempotency-Key` (opsional) | `ApiResponse<PackageResponse>` | 200, 404, 409 (090, 091, 128), 422 (124..127) |
| `POST` | `/{id}/preparation/withdraw` | Tarik pengajuan yang belum diputus | `ProcurementPackage : Submit` (hanya pemohon instance) | `WithdrawPackagePreparationRequest` | `ApiResponse<PackageResponse>` | 200, 403, 404, 409 (090, 128) |
| `POST` | `/{id}/preparation/reopen` | Buka ulang persiapan yang sudah disetujui; RFQ `DRAFT`/`SENT` dibatalkan | `ProcurementPackage : Revise` | `ReopenPackagePreparationRequest` | `ApiResponse<PackageResponse>` | 200, 404, 409 (090, 128), 422 (148) |
| `GET` | `/{id}/approval` | Linimasa persetujuan persiapan (pola `PBJ-DEC-040`) | `ProcurementPackage : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` yang gagal diterapkan | `ProcurementPackage : Submit` | — | `ApiResponse<PackageResponse>` | 200, 404, 409 (128) |
| `GET` | `/{id}/history` | Riwayat paket | `ProcurementPackage : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `POST` | `/{id}/split` | Pecah paket: barang terpilih pindah ke paket baru (`PBJ-DEC-083`) | `ProcurementPackage : Update` | `SplitPackageRequest` | `ApiResponse<SplitPackageResponse>` | 200, 404, 409 (090, 144), 422 (148) |
| `POST` | `/{id}/cancel` | Batalkan paket sebelum nomor PO dicatat (`PBJ-DEC-077`) | `ProcurementPackage : Cancel` | `CancelPackageRequest` | `ApiResponse<PackageResponse>` | 200, 404, 409 (090, 128, 147), 422 (148) |
| `POST` | `/{id}/purchase-order` | Catat nomor PO BLM; `AWARDED` → `ORDERED` (`PBJ-ASM-009`) | `ProcurementPackage : RecordOrder` | `RecordPurchaseOrderRequest` | `ApiResponse<PackageResponse>` | 200, 400, 403, 404, 409 (090, 128, 145, 146) |

**Calon evaluator** (`GET /{id}/evaluator-options`): akun aktif yang penempatannya (unit × jabatan; aktif, tidak batal,
masih berlaku) diberi `ProcurementTechnicalEvaluation : Evaluate` di Akses Role. Penyaringnya sama dengan pemeriksaan izin
saat request masuk, tanpa daftar peran, unit, atau jabatan di kode. Izin endpoint sama dengan `PUT /{id}/evaluators`.

Contoh respons:

```json
[{ "userId": "…", "displayName": "Dedi Kurniawan", "departmentName": "IPSRS",
   "positionName": "Teknisi Elektromedis", "isAssigned": false, "hasEvaluatePermission": true }]
```

**Penegakan calon di `PUT /{id}/evaluators` (versi 1.2, `PBJ-DEC-107`) — tersedia sejak `BE-PBJ-PS-016` ✅.** Server memeriksa
akun yang **baru ditambahkan** ke daftar (belum menjadi evaluator aktif paket) dengan aturan calon yang sama persis dengan
`evaluator-options`. Akun baru yang bukan calon → 422 `PBJ-VAL-150`, pesan menyebut nama akunnya, dan seluruh daftar tidak
disimpan. Evaluator lama tidak diperiksa ulang walaupun izinnya sudah dicabut, sehingga menambah evaluator baru tidak gagal
karena orang lain. Bila aksi `ProcurementTechnicalEvaluation : Evaluate` tidak terdaftar atau tidak aktif di Akses Role,
tidak ada calon, sehingga setiap akun baru ditolak (fail-closed). Bukti: `BE-PBJ-PS-016` (`AT-PS-19`, uji runtime 11/11,
3 Desember 2026).

Contoh: paket PKT-000012 belum punya evaluator. Body `{ "expectedRowVersion": "…", "evaluatorUserIds": ["<Dedi>", "<Sari>"] }`;
Dedi (IPSRS) calon, Sari (Gudang) bukan → 422 `{ "message": "Sari Wulandari bukan calon evaluator: jabatannya belum diberi
izin Evaluasi Teknis.", "errors": { "code": "PBJ-VAL-150" } }`, daftar tetap kosong. Bulan berikutnya izin jabatan Dedi dicabut;
Tim Pengadaan mengirim `["<Dedi>", "<Budi>"]` dengan Budi calon → 200, Dedi tetap (evaluator lama), Budi ditambah.

Contoh `POST /`:

```json
{ "title": "Kursi Roda 2027", "packagePlanId": null,
  "purchaseRequestLineIds": ["<baris PR IGD>", "<baris PR Rawat Inap>"] }
```

Respons ringkas bagi pemegang `ReadPrice`: `status: "DRAFT"`, `packageNumber: null`, `hpsTotal: 43500000.00`,
`items[0]: { quantity: 15, hpsUnitPrice: 2900000.00, sources: [IGD 10, Rawat Inap 5] }`. Tanpa `ReadPrice`: semua field harga
`null`, `canViewPrice: false`.

Contoh `/request-summary` untuk Rina (IGD):

```json
[{ "purchaseRequestLineNo": 1, "itemName": "Kursi roda", "packageNumber": "PKT-000014", "packageTitle": "Kursi Roda 2027",
   "status": "ORDERED", "statusLabel": "Sudah Dipesan", "awardedSupplierName": "PT Sehat Medika",
   "purchaseOrderNumber": "PO-2026-0412", "purchaseOrderRecordedAt": "2027-04-20T03:00:00+00:00" }]
```

Cakupan `/request-summary`: PR dalam unit penempatan pengguna, PR buatan pengguna itu sendiri, atau semua unit bila memegang
`ProcurementPackage : ReadAllUnits`.

### Corporate / Procurement Management / Sourcing / Procurement RFQ

Base URL: `/procurement-rfqs` — **tersedia**. Controller `ProcurementRfqsController`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan status, periode, urutan | `ProcurementRfq : Read` | — | `ApiResponse<RfqFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar RFQ dalam cakupan; saringan status, paket, periode, cari | `ProcurementRfq : Read` | `RfqQuery` | `ApiResponse<PagedResult<RfqListItem>>` | 200, 422 |
| `GET` | `/eligible-vendors` | Vendor yang layak untuk **semua** kategori paket (`PBJ-ASM-006`); vendor tidak layak tidak dikembalikan | `ProcurementRfq : Create` | `packageId` (query, wajib) | `ApiResponse<List<EligibleVendorResponse>>` | 200, 400, 404 |
| `POST` | `/` | Buat RFQ draf | `ProcurementRfq : Create` | `CreateRfqRequest` | `ApiResponse<RfqResponse>` | 201, 400, 404, 409 (128, 129), 422 (130, 131) |
| `GET` | `/{id}` | Detail: undangan (dengan `hasQuotation`), ringkasan penawaran tanpa harga | `ProcurementRfq : Read` | — | `ApiResponse<RfqResponse>` | 200, 404 |
| `GET` | `/{id}/history` **(baru 1.1)** | Riwayat RFQ, termasuk perpanjangan (`AT-PS-24`) | `ProcurementRfq : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `GET` | `/{id}/document` | Dokumen RFQ PDF tanpa harga, untuk dikirim ke vendor (`PBJ-DEC-087`) | `ProcurementRfq : Read` | — | Berkas `application/pdf` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf: batas waktu dan seluruh daftar undangan | `ProcurementRfq : Update` | `UpdateRfqRequest` | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (090, 128, 129), 422 (130, 131) |
| `POST` | `/{id}/send` | Kirim; nomor `RFQ` dialokasikan; paket `RFQ_OPEN`. Kelayakan undangan diperiksa ulang | `ProcurementRfq : Send` | `RfqStatusActionRequest` + header `Idempotency-Key` (opsional) | `ApiResponse<RfqResponse>` | 200, 400, 403, 404, 409 (090, 128, 129), 422 (130..132) |
| `POST` | `/{id}/extend-deadline` | Perpanjang sebelum batas lewat (`PBJ-DEC-081`) | `ProcurementRfq : Update` | `ExtendRfqDeadlineRequest` | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (090, 128), 422 (132, 148) |
| `POST` | `/{id}/close` | Tutup penerimaan; paket `EVALUATION` | `ProcurementRfq : Close` | `RfqStatusActionRequest` + header `Idempotency-Key` (opsional) | `ApiResponse<RfqResponse>` | 200, 404, 409 (090, 128) |
| `POST` | `/{id}/fail` | Nyatakan gagal; paket kembali `READY_FOR_RFQ` (`PBJ-DEC-075`) | `ProcurementRfq : Close` | `FailRfqRequest` + header `Idempotency-Key` (opsional) | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (090, 128), 422 (148) |

Aturan yang terlihat dari API:

- Kirim tanpa satu undangan pun → 400 "Undang sekurangnya satu vendor sebelum mengirim RFQ."
- Kirim memeriksa status RFQ lebih dulu: RFQ bukan `DRAFT` → 409 `PBJ-VAL-128`; baru sesudahnya status paket (`PBJ-VAL-129`).
- Membuat RFQ saat masih ada RFQ terbuka → 409 `PBJ-VAL-128` dengan nomor/status RFQ yang masih terbuka.
- Perpanjangan harus lebih lambat dari batas sekarang (422 `PBJ-VAL-132`).
- Detail paket memuat `rfqs[]` (nomor, status, batas waktu, kirim, tutup, jumlah undangan), termasuk RFQ gagal dan batal.
- Dokumen RFQ berkepala "Pengadaan Barang dan Jasa" tanpa nama rumah sakit, karena pengaturan nama rumah sakit bersama belum ada.

Contoh buat: `POST /procurement-rfqs` body `{ "packageId": "…", "deadline": "2027-04-10T16:00:00+07:00", "invitations":
[{ "supplierId": "…" }, { "supplierId": "…", "restrictedReason": "Satu-satunya distributor resmi" }] }` → 201,
`status: "DRAFT"`, `rfqNumber: null`.

### Corporate / Procurement Management / Sourcing / Procurement Quotation

Base URL: `/procurement-quotations` — **tersedia**. Controller `ProcurementQuotationsController`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Penawaran per RFQ **atau** paket; setiap baris membawa `isValid` dan `rfqStatus` | `ProcurementQuotation : Read` | `QuotationQuery` | `ApiResponse<List<QuotationListItem>>` | 200, 400, 404 |
| `GET` | `/comparison` | Perbandingan harga dan peringkat (`PBJ-DEC-085`) | `ProcurementQuotation : Read` | `packageId` (query, wajib) | `ApiResponse<QuotationComparisonResponse>` | 200, 400, 404 |
| `GET` | `/{id}` | Detail, baris, negosiasi; memuat `isLocked` dan `canViewPrice` | `ProcurementQuotation : Read` | — | `ApiResponse<QuotationResponse>` | 200, 404 |
| `POST` | `/` | Catat penawaran (`PBJ-DEC-067`, `084`) | `ProcurementQuotation : Create` | `RecordQuotationRequest` | `ApiResponse<QuotationResponse>` | 201, 400, 404, 409 (128, 134), 422 (133) |
| `PUT` | `/{id}` | Ubah catatan (pencatat, sebelum evaluasi/negosiasi) | `ProcurementQuotation : Update` | `UpdateQuotationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 403, 404, 409 (090, 128) |
| `POST` | `/{id}/void` | Batalkan catatan yang salah | `ProcurementQuotation : Cancel` | `VoidQuotationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 404, 409 (090, 128), 422 (148) |
| `POST` | `/{id}/negotiations` | Catat satu putaran negosiasi (`PBJ-ASM-005`); hanya saat paket `EVALUATION` | `ProcurementQuotation : Negotiate` + `ProcurementPackage : ReadPrice` | `RecordNegotiationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 403, 404, 409 (090, 128), 422 (137, 138) |

Aturan yang terlihat dari API:

- Catat, ubah, dan batalkan hanya pada RFQ `SENT`/`CLOSED` dengan paket `RFQ_OPEN`/`EVALUATION`. Penawaran pada RFQ
  `FAILED`/`CANCELLED` adalah riwayat beku (409 `PBJ-VAL-128`); statusnya tetap `RECORDED`, dan status *Gagal* dibaca dari RFQ.
- `receivedAt` wajib; kosong atau di masa depan → 400, dengan toleransi jam perangkat 2 menit.
- Harga akhir dibulatkan dua desimal menjauhi nol. PPN rupiah = total akhir − total sebelum pajak, sehingga total selalu sama
  dengan jumlah baris.
- Perbandingan: satu baris per penawaran `RECORDED` pada RFQ yang masih berlaku; peringkat padat (total sama → peringkat sama;
  urutan tampil menurut waktu terima); ringkasan `validCount`, `meetsMinimum`, `rankableCount`. Alasan memilih bukan
  terendah dan peringkat tersimpan dibuat saat penetapan, bukan di perbandingan.
- Negosiasi: baris yang tidak disebut tetap pada harga terkininya; harga sama dengan sebelumnya diterima; nomor putaran =
  putaran terbesar + 1.

Contoh catat: `POST /procurement-quotations` body `{ "rfqId": "…", "supplierId": "…", "receivedAt": "2027-04-10T15:20:00+07:00",
"lines": [{ "packageItemId": "…", "unitPriceBeforeTax": 2500000 }] }` → 201, `taxPercent: 11.00` (bawaan vendor), baris
`finalUnitPrice: 2775000.00` (2.500.000 × 1,11), `isLate: false` bila batas waktu RFQ 10-04-2027 pukul 16.00.

Contoh negosiasi: `POST /procurement-quotations/{id}/negotiations` body `{ "negotiatedAt": "2027-04-12T10:00:00+07:00",
"participants": "Andi (Pengadaan), Budi (PT Sehat Medika)", "summary": "Turun karena volume 15 unit.", "lines": [{
"quotationLineId": "…", "newUnitPriceBeforeTax": 2300000 }], "expectedRowVersion": "…" }` → putaran 1, baris kursi roda
`finalUnitPrice: 2553000.00`.

### Corporate / Procurement Management / Sourcing / Technical Evaluation

Base URL: `/technical-evaluations` — **tersedia**. Controller `TechnicalEvaluationsController`. Hanya paket yang menugaskan
pengguna login (`PBJ-DEC-074`).

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Paket yang menugaskan saya dan kemajuan penilaian saya | `ProcurementTechnicalEvaluation : Read` | `TechnicalEvaluationQuery` | `ApiResponse<PagedResult<EvaluationPackageListItem>>` | 200 |
| `GET` | `/{packageId}` | Barang, spesifikasi, kriteria, penawaran **tanpa harga**, beserta `rfqId` setiap penawaran | `ProcurementTechnicalEvaluation : Read` | — | `ApiResponse<EvaluationPackageResponse>` | 200, 404 |
| `PUT` | `/{packageId}/quotations/{quotationId}` | Isi atau ubah hasil per baris × kriteria; hanya saat paket `EVALUATION` | `ProcurementTechnicalEvaluation : Evaluate` | `SubmitEvaluationResultRequest` | `ApiResponse<EvaluationPackageResponse>` | 200, 400, 403 (135), 404, 409 (090, 128), 422 (136) |

Aturan yang terlihat dari API:

- Tidak ada endpoint "nyatakan selesai". Simpulan per penawaran (`myConclusion`: `PASS`/`FAIL`/`INCOMPLETE`) dihitung dari
  butir yang sudah dinilai. Penawaran tanpa butir kriteria sama sekali bersimpulan `PASS`.
- Setiap perubahan menyimpan versi baru dan menghapus lunak versi lama, sehingga siapa, kapan, dan alasannya tetap terbaca.
- Evaluator hanya melihat hasil penilaiannya sendiri. Ringkasan semua evaluator dibaca Tim Pengadaan di `/comparison`.
- Penawaran terlambat atau tidak lengkap tetap dapat dinilai (ditandai `isValid: false`); penawaran pada RFQ gagal/batal
  tidak tampil.
- Lampiran penawaran dibuka lewat `GET /attachments?documentType=PBJ_RFQ&documentId={rfqId}`; lampiran berkategori harga
  disaring (bagian 6).

Contoh: `PUT /technical-evaluations/{packageId}/quotations/{quotationId}` body `{ "results": [{ "quotationLineId": "…",
"criterionId": "…", "result": "FAIL", "reason": "Brosur menyebut beban maksimum 100 kg." }] }` → 200,
`myConclusion: "FAIL"`.

### Corporate / Procurement Management / Sourcing / Package Award

Base URL: `/procurement-package-awards` — **tersedia**. Controller `ProcurementPackageAwardsController`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` **(baru 1.1)** | Pilihan status, tahun, periode | `ProcurementPackageAward : Read` | — | `ApiResponse<AwardFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar penetapan; saringan status, tahun, periode, cari | `ProcurementPackageAward : Read` | `AwardQuery` | `ApiResponse<PagedResult<AwardListItem>>` | 200, 422 |
| `GET` | `/{id}` | Detail, peringkat tersimpan, komitmen, galat penerapan (`applyError`) | `ProcurementPackageAward : Read` | — | `ApiResponse<AwardResponse>` | 200, 404 |
| `GET` | `/{id}/history` **(baru 1.1)** | Riwayat penetapan, termasuk `APPLY_FAILED` dan cabut | `ProcurementPackageAward : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `GET` | `/{id}/approval` **(baru 1.1)** | Langkah, penyetuju, dan keputusan `Wfl` penetapan; `data` kosong bila belum diajukan (keputusan pemilik 2 Desember 2026) | `ProcurementPackageAward : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 403, 404 |
| `POST` | `/` | Ajukan penetapan ke `Wfl` | `ProcurementPackageAward : Submit` | `SubmitAwardRequest` | `ApiResponse<AwardResponse>` | 201, 400, 404, 409 (090, 091, 128), 422 (131, 139..143) |
| `POST` | `/{id}/resubmit` | Ajukan ulang penetapan `RETURNED`; boleh memilih penawaran lain | `ProcurementPackageAward : Submit` | `ResubmitAwardRequest` | `ApiResponse<AwardResponse>` | 200, 400, 404, 409, 422 |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `ProcurementPackageAward : Submit` (hanya pemohon instance) | `WithdrawAwardRequest` | `ApiResponse<AwardResponse>` | 200, 403, 404, 409 |
| `POST` | `/{id}/revoke` | Cabut penetapan yang disetujui sebelum PO (`PBJ-DEC-093`) | `ProcurementPackageAward : Revoke` | `RevokeAwardRequest` | `ApiResponse<AwardResponse>` | 200, 404, 409 (090, 128, 146), 422 (148) |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` | `ProcurementPackageAward : Submit` | — | `ApiResponse<AwardResponse>` | 200, 404, 409 |

Aturan yang terlihat dari API:

- Linimasa penetapan dibaca dengan cakupan yang sama dengan `GET /{id}`. Lampiran tidak tersedia lewat jenis dokumen
  penetapan; lampiran tetap dibuka dari paket dan RFQ.
- Pengajuan kedua saat paket `AWARD_PENDING_APPROVAL` → 409 `PBJ-VAL-128`; index unik penetapan hidup menahan balapan.
- Kelayakan vendor diperiksa saat diajukan dan saat diterapkan, dengan pemeriksa yang sama dengan perbandingan. Vendor yang
  menjadi tidak layak sesudah diajukan membuat penetapan `NOT_APPLIED` tanpa komitmen pagu.
- Galat penerapan (mis. garis pagu tidak ada, `PBJ-DEC-094`) dicatat sebagai riwayat `APPLY_FAILED` dan dibaca sebagai
  `applyError`; sinkron ulang mencoba lagi.
- Membatalkan paket `AWARDED` melepas komitmen dan baris PR, tetapi penetapan tetap `APPROVED` sebagai riwayat.
- Daftar penetapan belum punya saringan `packageId`; cari dengan nomor paket (`search`).

Contoh ajukan bukan terendah: `POST /procurement-package-awards` body `{ "packageId": "…", "quotationId": "…",
"nonLowestReason": "Garansi 3 tahun, pesaing 1 tahun." }` → 201, `status: "PENDING_APPROVAL"`, `isLowest: false`,
`ranking[]` dengan penawaran terpilih `isSelected: true`.

---

## 4. Endpoint master pemilihan

Ketiga controller terdaftar di bawah modul Sourcing di layar Akses Role (`CORPORATE_PROCUREMENT_MANAGEMENT_SOURCING`).
Masing-masing memakai sembilan endpoint baku master data (pola `PBJ-DEC-037`): `GET /filters/metadata`, `GET /summary`,
`GET /`, `GET /options`, `GET /{id}`, `POST /`, `PUT /{id}`, `PATCH /{id}/status`, `DELETE /{id}`. `DELETE` adalah hapus
lunak.

`GET /filters/metadata` mengikuti bentuk master Pengadaan yang sudah ada: `customPeriods`, `defaultFilter`, `sortOptions`,
`sortDirections`, `pageSizeOptions`, `resetButtonLabel`, ditambah pilihan enum per master.

### Corporate / Procurement Management / Master Data / Procurement Method

Base URL: `/master-data/procurement-methods` — **tersedia**. Resource `ProcurementMethod : Read/Create/Update/Delete`.

| Endpoint | Aturan khusus |
| --- | --- |
| `GET /summary` | Total, aktif, nonaktif, contoh aktif, wajib evaluasi teknis |
| `GET /` | Saringan periode, `search`, `isActive`, `isSample`, `requiresTechnicalEvaluation`. Urutan tampil = batas bawah HPS, lalu nama |
| `GET /options` | Metode aktif (bawaan `onlyActive=true`), `search` |
| `POST /`, `PUT /{id}`, `PATCH /{id}/status` | Rentang `MinHpsAmount < HPS ≤ MaxHpsAmount` (bawah eksklusif, atas inklusif), dibulatkan dua desimal. Metode aktif yang rentangnya tumpang tindih → 409 tanpa `errors.code` |
| `DELETE /{id}` | Metode yang dipakai dokumen wajib atau paket mana pun (termasuk paket batal/ditolak) → 400 `PBJ-VAL-071` |

### Corporate / Procurement Management / Master Data / Package Document Type

Base URL: `/master-data/package-document-types` — **tersedia**. Resource `ProcurementPackageDocumentType : Read/Create/Update/Delete`.

| Endpoint | Aturan khusus |
| --- | --- |
| `GET /summary` | Total, aktif, nonaktif, tertutup harga, jumlah per tahap |
| `GET /`, `GET /options` | Saringan `stage` (Persiapan/Penawaran/Negosiasi), `isPriceSensitive`, `search`, `isActive` |
| `PUT /{id}` | Kode tidak dapat diganti bila sudah dipakai lampiran `PBJ_PACKAGE`/`PBJ_RFQ` (kode = kategori lampiran) |
| `PATCH /{id}/status` | Menonaktifkan jenis yang masih diwajibkan dokumen wajib aktif → 409 |
| `DELETE /{id}` | Jenis yang dipakai dokumen wajib atau lampiran → 400 `PBJ-VAL-071` |

### Corporate / Procurement Management / Master Data / Package Document Requirement

Base URL: `/master-data/package-document-requirements` — **tersedia**. Resource `ProcurementPackageDocumentRequirement : Read/Create/Update/Delete`.

| Endpoint | Aturan khusus |
| --- | --- |
| `GET /summary` | Total, aktif, nonaktif, per metode, per jenis |
| `GET /`, `GET /options` | Saringan `documentTypeId`, `methodId`, `procurementTypeId`, `scope`, `search`, `isActive` |
| `POST /`, `PUT /{id}` | Tepat satu dari `methodId` atau `procurementTypeId`; keduanya atau tidak satu pun → 400 berbentuk `ApiResponse`. Validasi isian lain → 422 |

---

## 5. Isi request

Field bertanda **wajib** ditolak 400 bila kosong, kecuali disebut lain. Semua `expectedRowVersion` wajib.

| DTO | Field | Aturan |
| --- | --- | --- |
| `PackageQuery` | `search`, `status`, `procurementTypeId`, `fiscalYear`, `startDate`, `endDate`, `customPeriod`, `sortBy`, `sortDirection`, `pageNumber`, `pageSize` | Urut `hpsTotal` hanya bagi pemegang `ReadPrice` |
| `PackageableRequestLineQuery` | `fiscalYear`, `procurementTypeId`, `itemCategoryId`, `departmentId`, `search`, `pageNumber`, `pageSize` (1–100, bawaan 25) | — |
| `CreatePackageRequest` | `title` **wajib**; `packagePlanId` opsional; `purchaseRequestLineIds` **wajib**, ≥ 1 | `packagePlanId` hanya diperiksa ada dan tidak terhapus (400); status, tahun, dan jenis rencana paket tidak dicocokkan. HPS satuan awal = rata-rata tertimbang kuantitas harga perkiraan baris PR; spesifikasi = gabungan spesifikasi baris PR yang berbeda, dipisah "; ", maksimal 2000 karakter |
| `AddPackageLinesRequest` | `purchaseRequestLineIds` ≥ 1; `expectedRowVersion` | HPS satuan memadukan nilai saat ini dengan harga baris baru |
| `UpdatePackagePreparationRequest` | `expectedRowVersion`; `title`; `methodId` (kosong = metode dikosongkan); `methodDeviationReason`; `items[]` = `packageItemId`, `specification`, `hpsUnitPrice` | `items` hanya memuat barang yang diubah; `hpsUnitPrice` kosong = tidak diubah. Metode baru yang tidak aktif → 422 `PBJ-VAL-125`; rentang diperiksa setiap simpan (`PBJ-VAL-126`), alasan dikosongkan bila HPS kembali dalam rentang. Checklist dibangun ulang saat metode berganti |
| `UpdateTechnicalCriteriaRequest` | `expectedRowVersion`; `criteria[]` = `criterionText` (≤ 500) | Maksimal 50 butir; ditimpa per nomor butir, kelebihan dihapus lunak |
| `UpdateEvaluatorsRequest` | `expectedRowVersion`; `evaluatorUserIds[]` | Daftar pengganti, maksimal 20, akun wajib aktif (400). Evaluator yang dilepas dinonaktifkan, bukan dihapus. Mulai 1.2: akun yang baru ditambahkan wajib calon (422 `PBJ-VAL-150`); evaluator lama tidak diperiksa ulang |
| `SubmitPackagePreparationRequest` | `expectedRowVersion` | Metode master yang dirujuk harus masih aktif saat diajukan |
| `WithdrawPackagePreparationRequest` | `expectedRowVersion`; `reason` opsional | Bawaan "Pengajuan persiapan ditarik pengaju." |
| `ReopenPackagePreparationRequest` | `expectedRowVersion`; `reason` **wajib** (422 `PBJ-VAL-148`) | — |
| `SplitPackageRequest` | `expectedRowVersion`; `packageItemIds[]` ≥ 1 dan bukan semua barang; `newTitle` opsional (≤ 200, kosong = judul asal); `reason` **wajib** (≤ 500) | Respons `{ sourcePackage, newPackage }` |
| `CancelPackageRequest` | `expectedRowVersion`; `reason` **wajib** (≤ 500) | — |
| `RecordPurchaseOrderRequest` | `purchaseOrderNumber` **wajib** (≤ 50 sesudah spasi dibuang); `expectedRowVersion` | Unik antar paket, tidak peka huruf besar/kecil (409 `PBJ-VAL-145`). Paket sudah `ORDERED` → 409 `PBJ-VAL-128` |
| `RfqQuery` | `search`, `status`, `packageId`, `startDate`, `endDate`, `customPeriod`, `sortBy`, `sortDirection`, `pageNumber`, `pageSize` | — |
| `CreateRfqRequest` | `packageId`; `deadline`; `invitations[]` = `supplierId`, `restrictedReason` | `restrictedReason` wajib untuk vendor Dibatasi (422 `PBJ-VAL-131`) |
| `UpdateRfqRequest` | `deadline`; `invitations[]` (daftar lengkap); `expectedRowVersion` | Hanya RFQ `DRAFT` |
| `RfqStatusActionRequest` | `expectedRowVersion` | Dipakai kirim dan tutup |
| `ExtendRfqDeadlineRequest` | `newDeadline`; `reason` **wajib**; `expectedRowVersion` | — |
| `FailRfqRequest` | `reason` **wajib**; `expectedRowVersion` | — |
| `QuotationQuery` | `rfqId` atau `packageId` (tepat satu; keduanya atau tidak satu pun → 400); `includeVoid` (bawaan `false`) | Catatan `VOID` hanya tampil dengan `includeVoid=true` |
| `RecordQuotationRequest` | `rfqId`; `supplierId`; `receivedAt` **wajib**; `taxPercent` opsional (0–100); `lines[]` = `packageItemId`, `unitPriceBeforeTax` | `taxPercent` kosong = bawaan vendor (`MstSupplier`); diisi = dipakai apa adanya |
| `UpdateQuotationRequest` | `receivedAt`; `taxPercent`; `lines[]`; `expectedRowVersion` | Hanya pencatat (403), sebelum evaluasi/negosiasi |
| `VoidQuotationRequest` | `reason` **wajib**; `expectedRowVersion` | Menggantikan `ReasonRequest` versi 1.0 |
| `RecordNegotiationRequest` | `negotiatedAt`; `participants`; `summary`; `lines[]` = `quotationLineId`, `newUnitPriceBeforeTax`; `expectedRowVersion` | Harga baru tidak boleh naik (422 `PBJ-VAL-137`) |
| `TechnicalEvaluationQuery` | `search`, `status`, `pageNumber`, `pageSize` | — |
| `SubmitEvaluationResultRequest` | `results[]` = `quotationLineId`, `criterionId`, `result` (`PASS`/`FAIL`), `reason` (≤ 500) | `reason` wajib bila `FAIL` (422 `PBJ-VAL-136`) |
| `AwardQuery` | `search`, `status`, `fiscalYear`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize` | Tanpa `packageId` |
| `SubmitAwardRequest` | `packageId`; `quotationId`; `nonLowestReason`, `overHpsReason`, `restrictedReason` (wajib bila kondisinya terjadi) | 422 `PBJ-VAL-141`, `142`, `131` |
| `ResubmitAwardRequest` | `quotationId`; tiga alasan seperti di atas; `expectedRowVersion` | Paket diambil dari penetapan. Menggantikan `SubmitAwardRequest` versi 1.0 |
| `WithdrawAwardRequest` | `expectedRowVersion`; `reason` opsional | Menggantikan `expectedRowVersion` polos versi 1.0 |
| `RevokeAwardRequest` | `expectedRowVersion`; `reason` **wajib** (422 `PBJ-VAL-148`) | Menggantikan `ReasonRequest` versi 1.0 |

---

## 6. Perubahan pada sub-modul lain (sudah ada — perilaku berubah)

| Endpoint | Pemilik | Perubahan |
| --- | --- | --- |
| `GET /purchase-requests/{id}` | `perencanaan-permintaan` | Baris membawa `packageId` (aditif). Waktu dipaketkan (`PackagedAt`) tidak ditampilkan; dibaca dari riwayat paket. Nomor dan status paket dibaca layar PR lewat `/procurement-packages/request-summary` |
| Perubahan PR (`PUT`, batal, dsb.) | `perencanaan-permintaan` | Memaketkan atau melepas baris mengganti `RowVersion` PR. Layar PR yang terbuka saat barisnya dipaketkan mendapat 409 `PBJ-VAL-090`; muat ulang menyelesaikannya. Penjaga `PBJ-VAL-092` juga berlaku untuk PR `APPROVED` yang sebagian barisnya sudah berpaket |
| `GET /purchase-requests/budget-remaining`, `GET /budgets/*` | `perencanaan-permintaan` | Label nilai menjadi "termasuk PPN" (`PBJ-DEC-084`); bentuk data tidak berubah |
| `GET /attachments` dan unduhannya (Common) | `perencanaan-permintaan` | Untuk `PBJ_PACKAGE`/`PBJ_RFQ`: lampiran berkategori jenis dokumen `IsPriceSensitive` tidak dikembalikan, dan unduhannya 404, bagi pengguna tanpa `ProcurementPackage : ReadPrice`. Membaca lampiran paket butuh `ProcurementPackage : Read`; cakupan unit saja tidak cukup. Kategori dibakukan huruf besar; jenis tidak aktif ditolak (`PBJ-VAL-080`). Pengguna tanpa `ReadPrice` tetap boleh mengunggah berkas berkategori harga |
| `GET /{dokumen}/{id}/approval` (Common, linimasa) | `perencanaan-permintaan` | Mengenal `PBJ_PACKAGE` dan `PBJ_PACKAGE_AWARD` |

---

## 7. Yang sengaja tidak masuk 1.1

| Hal | Alasan | Diarahkan ke |
| --- | --- | --- |
| Saringan `packageId` di `GET /procurement-package-awards` | Tidak dibangun; layar memakai `search` nomor paket. Menambahkannya adalah perubahan kode | Backlog; satu task `build-module-backend` bila diminta |
| Delta kamus data (`CriterionNo` menggantikan `SortOrder`, tanpa `SortOrder` metode, index unik parsial, FK `MstSupplier` penawaran, nama index ≤ 63 karakter) | Menyangkut kolom, bukan permukaan API | Amandemen `data/data-dictionary.md` tersendiri |
| Penyesuaian teks `validation-matrix.md` dan `state-transition-matrix.md` (mis. `PBJ-VAL-128` untuk catat ulang PO, `PBJ-VAL-129` → `128` saat kirim RFQ bukan `DRAFT`, pesan `PBJ-VAL-121` untuk paket draf tanpa nomor) | Kode status per endpoint sudah tercatat di sini; matriks VAL/STATE tidak disunting dalam amandemen API ini | Amandemen VAL/STATE bila pemilik menghendaki |

---

## 8. Dampak ke repository

| Repository | Dampak |
| --- | --- |
| Backend `c2e29200` | Tidak ada perubahan kode. Versi 1.1 mencatat perilaku yang sudah ada |
| Frontend `df22c4e92` | Tidak ada perubahan kode. `package-service.js` sudah memanggil `/summary`, `/evaluator-options`, `/request-summary`; `award-service.js` memanggil `/filters/metadata` dan `/{id}/history`; `procurement-approval-service.js` memanggil `/{id}/approval` untuk paket dan penetapan |

---

## 9. Delta 1.0 → 1.1 dan sumbernya

| No | Area | 1.0 | 1.1 | Sumber |
| ---: | --- | --- | --- | --- |
| 1 | Status endpoint | "Rencana (belum tersedia)" | Tersedia, 82 endpoint | Laporan `BE-PBJ-PS-002`, `005`..`015` |
| 2 | Calon evaluator | Tidak ada | `GET /procurement-packages/{id}/evaluator-options` | Keputusan pemilik 2 Desember 2026; `BE-PBJ-PS-007` bagian 8 |
| 3 | Linimasa penetapan | Tidak ada | `GET /procurement-package-awards/{id}/approval` | Keputusan pemilik 2 Desember 2026; `BE-PBJ-PS-013` bagian 8 (menggantikan `BE-PBJ-PS-013` D-8) |
| 4 | Ringkasan paket | Tidak ada | `GET /procurement-packages/summary` | `BE-PBJ-PS-005` D-1 |
| 5 | Riwayat RFQ | Tidak ada | `GET /procurement-rfqs/{id}/history` | `BE-PBJ-PS-009` D-1 |
| 6 | Metadata dan riwayat penetapan | Tidak ada | `GET /procurement-package-awards/filters/metadata`, `/{id}/history` | `BE-PBJ-PS-013` D-1 |
| 7 | Bungkus daftar | `PagedResult<T>` | `ApiResponse<PagedResult<T>>` | Source controller |
| 8 | Bentuk riwayat | `PagedResult<DocumentHistoryItem>` | `ApiResponse<List<DocumentHistoryResponse>>` | `BE-PBJ-PS-005` D-2 |
| 9 | `expectedRowVersion` pada `DELETE` | Request body | Query string | `BE-PBJ-PS-005` D-9 |
| 10 | `Idempotency-Key` | "Wajib pada aksi status" | Opsional pada 4 aksi | `BE-PBJ-PS-008` D-3; `BE-PBJ-PS-009` D-3 |
| 11 | DTO aksi status | `expectedRowVersion`/`ReasonRequest`/`SubmitAwardRequest` | DTO per aksi (bagian 5) | `BE-PBJ-PS-008` D-3, `009` D-3, `010` D-1, `012` D-1, `013` D-3 |
| 12 | `PBJ-VAL-091` | Tidak disebut | 409 | `PBJ-DEC-097`; `BE-PBJ-PS-008` D-1 |
| 13 | Harga terbatas | Field `null` | Ditambah `canViewPrice`, PPN persen dan `isOverHps` tetap, urut HPS diabaikan, HPS dan negosiasi butuh `ReadPrice` (403), checklist harga `isFulfilled: null` | `BE-PBJ-PS-005` D-16, `007` D-3/D-7, `010` D-5/D-8, `012` D-2, `013` D-7 |
| 14 | Cakupan unit | Tidak dirinci | PIC paket termasuk; di luar cakupan 404 | `BE-PBJ-PS-005` D-5, D-6 |
| 15 | `UpdatePackagePreparationRequest` | Belum rinci | `items` parsial, HPS kosong = tetap, metode kosong = dikosongkan | `BE-PBJ-PS-007` D-2 |
| 16 | Kriteria dan evaluator | Belum rinci | Batas 50 butir/500 karakter, 20 evaluator, ganti daftar, 409 di luar persiapan | `BE-PBJ-PS-007` D-8..D-10 |
| 17 | `GET /procurement-quotations` | `rfqId` / `packageId` | Tepat satu, `includeVoid`, `isValid`, `rfqStatus` | `BE-PBJ-PS-010` D-4 |
| 18 | Catat penawaran | `taxPercent` dari vendor | `taxPercent` opsional; `receivedAt` toleransi 2 menit; aturan pembulatan | `BE-PBJ-PS-010` D-2, D-6, D-7 |
| 19 | RFQ | Detail "undangan, penawaran" | `hasQuotation`, ringkasan penawaran tanpa harga; `eligible-vendors` hanya yang layak; urutan pemeriksaan kirim | `BE-PBJ-PS-009` D-2, D-5, D-12..D-14 |
| 20 | Evaluasi teknis | Tiga endpoint | Tanpa "selesai"; versi penilaian; hanya hasil sendiri; `rfqId` | `BE-PBJ-PS-011` D-1..D-8 |
| 21 | Perbandingan | "Per vendor" | Per penawaran berlaku; peringkat padat; `validCount`, `meetsMinimum`, `rankableCount` | `BE-PBJ-PS-012` D-7, D-8 |
| 22 | Penetapan | Tujuh endpoint | `applyError`, `NOT_APPLIED`, pengajuan kedua 409 | `BE-PBJ-PS-013` D-2, D-5, D-6 |
| 23 | Ringkasan untuk PR | Nomor, status, vendor | Ditambah `itemName`, `packageTitle`, `statusLabel`, `awardedSupplierId`, `purchaseOrderNumber`, `purchaseOrderRecordedAt`; cakupan termasuk PR buatan sendiri | `BE-PBJ-PS-014` D-2, D-3 |
| 24 | Catat PO | 409 `PBJ-VAL-145` | Ditambah 409 `PBJ-VAL-128` untuk paket `ORDERED`; batas 50 karakter lewat validasi model | `BE-PBJ-PS-014` D-4, D-5 |
| 25 | Master pemilihan | Sembilan endpoint baku | Bentuk metadata, saringan tambahan, 400 cakupan dokumen wajib, 409 tumpang tindih, 409 nonaktifkan jenis yang diwajibkan, kode terkunci | `BE-PBJ-PS-002` D-2..D-8; `BE-PBJ-PS-007` D-13 |
| 26 | Sub-modul lain | Tiga baris | Ditambah `RowVersion` PR, penjaga `PBJ-VAL-092`, aturan lampiran, linimasa | `BE-PBJ-PS-003` D-2, `005` D-10/D-12, `006` D-4/D-6..D-8, `008` D-10 |

Delta lain di laporan task (struktur service, nama kelas, index, CHECK, data awal, snapshot model) tidak mengubah permukaan
API dan tidak dilipat ke dokumen ini.

---

## 10. Delta 1.1 → 1.2 dan sumbernya

| No | Area | 1.1 | 1.2 | Sumber |
| ---: | --- | --- | --- | --- |
| 1 | `PUT /procurement-packages/{id}/evaluators` | Menerima akun aktif mana pun; hanya layar yang membatasi ke calon | Akun yang baru ditambahkan wajib calon (422 `PBJ-VAL-150`); evaluator lama tidak diperiksa ulang; tanpa calon terdaftar → setiap akun baru ditolak | `PBJ-DEC-107`, `PBJ-AC-037`; laporan kesiapan `G-05`; `PBJ-PS-VAL` 1.1, `PBJ-PS-TEST` 1.2 (`AT-PS-19`); dibangun `BE-PBJ-PS-016` ✅ 3 Desember 2026 |
