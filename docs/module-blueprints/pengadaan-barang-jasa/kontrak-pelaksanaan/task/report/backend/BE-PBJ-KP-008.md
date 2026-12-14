# Laporan Perubahan Backend — `BE-PBJ-KP-008`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-008` |
| Judul | Pemeriksaan dan BAST |
| Slice | `MVP-KP2` — pemeriksaan, BAST, NCR awal (`KP-04`); tampilan baca PO/GR (`KP-07`, digeser dari `MVP-KP1`, lihat roadmap "Penyimpangan urutan") |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-008`, gelombang 6 |
| Trace | `PBJ-DEC-013`, `113`, `118`, `120`, `122`, `125`, `129`, `134`, `135`, `138`; FR-KP-030, 031, 032, 061; `PBJ-AC-042`, `043` |
| Contract version | `PBJ-KP-API` 1.0 (§Procurement Inspection, §Procurement BAST, `GET /procurement-contracts/purchasing-references`); `PBJ-KP-STATE` 1.0 (pemeriksaan/BAST, termin); `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `160`, `171`..`175`, `177`, `178` — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-006` ✅ |
| Klasifikasi | `HIGH` — 5 berkas baru, 7 berkas diubah (1 konstanta milik `Common`); 10 endpoint baru (6 pemeriksaan, 3 BAST, 1 kontrak); satu simpan lintas 4 tabel; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Controllers/ProcurementInspectionsController.cs` (baru), `Contract/Controllers/ProcurementBastsController.cs` (baru), `Contract/DTOs/InspectionDtos.cs` (baru), `Contract/Services/ProcurementInspectionService.cs` (baru), `Contract/Services/ProcurementBastDocumentService.cs` (baru), `Contract/Controllers/ProcurementContractsController.cs`, `Contract/DTOs/ContractDtos.cs`, `Contract/Services/ProcurementContractService.cs`, `Contract/Services/ProcurementContractMonitoringService.cs`, `Contract/Services/ProcurementContractExceptions.cs`, `Common/Constants/ProcurementDocumentHistoryActions.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `7f38b430` (belum di-commit, bersama perubahan `BE-PBJ-KP-005`, `006`, dan `007`) |
| Tanggal | 7 Desember 2026 (kode, QBE, build pengguna, uji runtime, pembersihan) |
| Status | ✅ **SELESAI** 7 Desember 2026. QBE Strict `PASS` 12 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime **27/27 `PASS`** (run kedua tercatat 26/27; satu asersi skrip salah lalu dibuktikan ulang, lihat bagian 5.3); `AT-KP-12`, `20`..`24`, `26`, `27`, `52` API dan uji ulang cabang "diserahterimakan" `BE-PBJ-KP-007` `PASS`; data uji dibersihkan; definisi `Wfl` kembali nonaktif |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru; `PrcInspection`, `PrcInspectionItem`, `PrcBast`, `PrcNonConformance`, `PrcContractTerm` sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk kedua controller, service pemeriksaan, service dokumen BAST, DTO, dan endpoint `purchasing-references`; `TOUCHED LEGACY` untuk konstanta `Common` (`ProcurementDocumentHistoryActions`), hanya penambahan konstanta |
| Arketipe endpoint | **Transaksi ber-lifecycle** pemeriksaan (`POST /` catat, `POST /{id}/cancel` batal; tanpa `PUT`, `PATCH /{id}/status`, `DELETE`, dan `GET /options`). **Baca-saja** untuk BAST (lahir dan batal bersama pemeriksaannya) dan `purchasing-references` |
| Akses | Resource `ProcurementInspection` dipakai dua controller (pola `PackagePlansController`/`PlanConsolidationsController`): `Read`, `Create`, `Cancel` (`AccessType` Update). `purchasing-references` memakai `ProcurementContract : Read`. Cakupan unit lewat `PrcContractUnit` (404 di luar cakupan). Pemeriksa ≠ pencatat kontrak diperiksa dari data (`CreateBy` kontrak), bukan dari nama peran. Tanpa nama peran, unit, atau jabatan di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001`, `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (satu `SaveChanges` per aksi; nomor lewat `NumberSeriesAllocator`, bukan Count/Max + 1), `QBE-PAGE-001` (tiga daftar berhalaman), `QBE-CODE-001`..`003` |
| Hasil checker | QBE Strict `PASS` (12 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 7 Desember 2026. Uji runtime 27/27 `PASS` |

## 1. Masalah yang diselesaikan

Kontrak sudah berjalan dan terpantau sejak `BE-PBJ-KP-007`, tetapi barang yang datang belum bisa diperiksa di sistem. Tim
Pengadaan tidak bisa mencatat berapa yang diterima dan ditolak. BAST juga belum bisa dibuat, sehingga status kirim tahap tidak
pernah berubah dari "Belum". Termin bersyarat "BAST ke-n" pun tidak pernah terpenuhi.

Task ini menambah pemeriksaan barang dan jasa. Satu kali simpan menghasilkan pemeriksaan, BAST untuk bagian yang diterima, dan
NCR untuk bagian yang ditolak. Termin dihitung ulang setiap kali pemeriksaan dicatat atau dibatalkan. Dokumen BAST bisa diunduh
sebagai PDF untuk ditandatangani. Petugas juga bisa melihat nomor PO dan GR tanpa izin Finance.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Satu simpan (`PBJ-DEC-134`) | Pemeriksaan + BAST (bila ada yang diterima) + NCR awal tersimpan bersama, atau tidak sama sekali. Nomor `PMR`, `BAST`, `NCR` dialokasikan sesudah seluruh validasi lolos | 10 dikirim, 8 diterima, 2 ditolak + NCR kritis → `PMR-000001`, `BAST-000001` (8 unit), `NCR-000001` |
| Jenis pemeriksaan | Ditentukan jenis kontrak (barang → `GOODS`, jasa → `SERVICE`). Bila dikirim dan berbeda → 400 | Kontrak barang dengan `inspectionType: SERVICE` → 400 "Kontrak ini pengadaan barang; jenis pemeriksaan harus GOODS." |
| Pemeriksa ≠ pencatat (`PBJ-DEC-122`) | Pencatat kontrak tidak boleh memeriksa kontraknya sendiri → 403 `PBJ-VAL-171`, walaupun punya izin `Create` | "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya." |
| Barang: nomor GR (`PBJ-DEC-113`) | Wajib (422 `PBJ-VAL-172`); unik per paket di antara pemeriksaan `RECORDED` (409 `PBJ-VAL-173` menyebut nomor pemeriksaan pemakainya). GR dari pemeriksaan yang dibatalkan boleh dipakai lagi | "Nomor GR GR-1 sudah dipakai pemeriksaan PMR-000001." |
| Barang: kuantitas (`PBJ-DEC-129`) | Dikirim > 0; diterima + ditolak = dikirim (400); diterima ≤ sisa kontrak (422 `PBJ-VAL-174`). Sisa = kuantitas kontrak − diterima pada BAST berlaku | Kontrak 10, sudah diterima 8, diterima 3 → 422 "Kursi roda: sisa yang belum diterima 2." |
| Jasa: tahap | Wajib memilih tahap kontrak itu (tahap kontrak lain → 404); tanpa nomor GR dan tanpa daftar barang (400); hasil `ACCEPTED` "Diterima", `ACCEPTED_WITH_NOTES` "Diterima dengan catatan", `REJECTED` "Ditolak". Tahap yang sudah ber-BAST → 422 `PBJ-VAL-174` menyebut BAST-nya | "Tahap 1 sudah diserahterimakan lewat BAST-000004." |
| Seluruhnya ditolak (`PBJ-DEC-120`) | Barang dengan diterima 0, atau jasa `REJECTED`, wajib punya minimal satu NCR kritis → 422 `PBJ-VAL-175`. NCR minor saja tidak cukup. Pemeriksaan seperti itu tidak membuat BAST | Jasa tahap 2 ditolak + NCR kritis "Hasil kalibrasi menyimpang" → 201, `bast: null` |
| Data BAST | Wajib bila ada yang diterima (400). Tanggal BAST antara tanggal pemeriksaan dan hari ini (WIB); unit penerima harus salah satu unit kontrak; nama penerima dan petugas pengadaan wajib | Unit "Lain" sebagai penerima → 400 "Unit penerima harus salah satu unit kontrak." |
| Urutan BAST | Nomor urut per kontrak = urutan tertinggi BAST kontrak itu (termasuk yang batal) + 1. Urutan milik BAST batal tidak dipakai ulang | Urutan [1 berlaku, 2 batal, 3 berlaku] |
| NCR awal | Tingkat `CRITICAL` "Kritis" / `MINOR` "Minor"; tindak lanjut `RETURN_REPLACE` "Retur dan ganti", `REPAIR` "Perbaikan", `ACCEPT_WITH_NOTE` "Diterima dengan catatan"; status `OPEN` "Terbuka". NCR barang boleh menunjuk barang, dan barang itu harus salah satu barang yang diperiksa | NCR menunjuk barang yang tidak diperiksa → 400 |
| Termin (`PBJ-DEC-135`, `118`) | Dihitung ulang dalam simpan yang sama setiap catat dan batal. `BAST_COUNT` n: terpenuhi bila jumlah BAST berlaku ≥ n. `DATE`: terpenuhi bila tanggal rencana ≤ hari ini (WIB). Tidak terpenuhi lagi → kembali `PLANNED`, waktu terpenuhi dikosongkan. Termin `NOT_APPLICABLE` tidak disentuh | BAST pertama → termin "BAST ke-1" `CONDITION_MET`; pemeriksaannya dibatalkan → `PLANNED` |
| Status termin efektif (menutup D-7 `BE-PBJ-KP-007`) | Termin `DATE` yang tersimpan `PLANNED` dengan tanggal sudah lewat, pada kontrak berjalan, dibaca `CONDITION_MET` di detail kontrak dan `GET /terms` (termasuk saringan status). Nilai tersimpan menyusul saat pemeriksaan berikutnya dicatat atau dibatalkan | Termin tanggal kemarin: DB `PLANNED`, detail "Syarat terpenuhi", saringan `CONDITION_MET` memuatnya |
| Batal (`PBJ-DEC-134`) | Urutan: cakupan (404) → pemeriksaan `RECORDED` (409 `160`) → kontrak `ACTIVE` (409 `160`) → versi data pemeriksaan (409 `090`) → alasan wajib (422 `177`) → NCR pemeriksaan itu sudah ditutup (409 `PBJ-VAL-178`). Berhasil: pemeriksaan dan BAST-nya `CANCELLED`, termin dihitung ulang, riwayat `CANCEL` | "Tutup NCR NCR-000001 lebih dulu." |
| Kontrak `ACTIVE` | Catat pemeriksaan pada kontrak bukan `ACTIVE` → 409 `PBJ-VAL-160` | — |
| Versi data | Catat dan batal menyentuh `RowVersion` kontrak. Dua simpan serentak pada kontrak yang sama → yang kalah 409 `PBJ-VAL-090`; GR ganda serentak tertangkap index unik → 409 `PBJ-VAL-173` | — |
| Riwayat dan log | `INSPECT` pada `PBJ_INSPECTION` (cuplikan: nomor GR, kuantitas, nomor BAST, nomor NCR), `NCR_OPEN` pada `PBJ_NCR`, `CANCEL` dengan alasan; log audit tanpa nilai uang | — |
| Dokumen BAST | PDF A4 (QuestPDF): judul "BERITA ACARA SERAH TERIMA", nomor dan urutan, data kontrak/vendor/penerima, tabel barang (barang) atau tahap dan hasil (jasa), pernyataan, tiga kolom tanda tangan (Penerima, Petugas Pengadaan, Vendor). Tanpa nilai uang. BAST batal tetap terunduh dengan tanda merah "DIBATALKAN — bukan dokumen yang berlaku" | `bast-BAST-000001.pdf` |
| `purchasing-references` (`PBJ-DEC-125`) | `kind=PO`: nomor PO paket dari kontrak dalam cakupan. `kind=GR`: nomor GR dari pemeriksaan barang berlaku beserta nomor pemeriksaan, nomor BAST, dan kuantitas diterima. Cukup `ProcurementContract : Read`; tanpa izin Finance. `kind` lain → 400 | GR-1 → PMR-000001, BAST-000001, 8 unit |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementContractService.cs` (cakupan, respons detail), `ProcurementContractMonitoringService.cs` dan
`ProcurementContractStageTracker.cs` (status kirim dan termin dari `BE-PBJ-KP-007`), `ProcurementContractApprovalService.cs`
(pola sub-aksi), `ProcurementContractAccessProvider.cs` (jendela lampiran pemeriksaan, `BE-PBJ-KP-005` D-2),
`NumberSeriesAllocator`, `ProcurementNumberSeries`, `ProcurementDocumentHistoryWriter.cs`, `ProcurementPeriodFilter`, dokumen RFQ
QuestPDF `BE-PBJ-PS-009`; model `PrcContract`, `PrcContractItem`, `PrcContractStage`, `PrcContractUnit`, `PrcContractTerm`,
`PrcInspection`, `PrcInspectionItem`, `PrcBast`, `PrcNonConformance` beserta index `IX_PrcInspection_GoodsReceiptPerPackage` dan
`IX_PrcBast_ContractSequence`; kontrak `PBJ-KP-API` bagian pemeriksaan, BAST, dan `purchasing-references`, `PBJ-KP-STATE`
pemeriksaan/BAST dan termin, `PBJ-KP-VAL` (`171`..`175`, `177`, `178`), `PBJ-KP-PERM` bagian 2 dan 6, kamus data bagian 3.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Services/ProcurementInspectionService.cs` | Baru | Catat (satu simpan, validasi, nomor, termin, riwayat), batal, tiga daftar dan detail, riwayat, dokumen BAST, `purchasing-references`; label pemeriksaan/BAST/NCR |
| `Contract/Services/ProcurementBastDocumentService.cs` | Baru | Penyusun PDF BAST (QuestPDF) |
| `Contract/Controllers/ProcurementInspectionsController.cs` | Baru | Enam endpoint pemeriksaan; aksi akses `Read`, `Create`, `Cancel` |
| `Contract/Controllers/ProcurementBastsController.cs` | Baru | Tiga endpoint BAST baca-saja (daftar, detail, dokumen) |
| `Contract/DTOs/InspectionDtos.cs` | Baru | Request catat/batal, query daftar, respons pemeriksaan, BAST, NCR ringkas, referensi PO/GR, metadata saringan |
| `Contract/Controllers/ProcurementContractsController.cs` | Diubah | `GET purchasing-references`; badan 403 membawa `errors.code` bila ada |
| `Contract/DTOs/ContractDtos.cs` | Diubah | Detail kontrak memuat `inspections`, `basts`, `nonConformances` |
| `Contract/Services/ProcurementContractService.cs` | Diubah | Detail kontrak: status termin efektif dan tiga daftar baru |
| `Contract/Services/ProcurementContractMonitoringService.cs` | Diubah | `GET /terms` memakai status termin efektif (saringan dan nilai); label jenis pemeriksaan |
| `Contract/Services/ProcurementContractExceptions.cs` | Diubah | `ProcurementContractForbiddenException` dapat membawa kode (`PBJ-VAL-171`) |
| `Common/Constants/ProcurementDocumentHistoryActions.cs` | Diubah | `INSPECT`, `NCR_OPEN` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi service pemeriksaan dan dokumen BAST |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** sepuluh endpoint baru sesuai `PBJ-KP-API` 1.0; respons detail kontrak bertambah field (tidak ada yang dihapus atau
  diganti nama). Selisihnya ada di bagian 7.
- **`Common`:** hanya dua konstanta riwayat baru; perilaku dokumen lain tidak berubah.
- **Database:** tanpa migration. Termin `DATE` kini ikut tersimpan saat peristiwa pemeriksaan.
- **Keamanan:** resource `ProcurementInspection` dengan aksi `Read`, `Create`, `Cancel` muncul di layar Akses Role dan harus
  dicentang admin untuk pemeriksa (`PBJ-DEC-138`). Cakupan unit diperiksa di setiap daftar, detail, dokumen, dan aksi; BAST dan
  pemeriksaan tidak memuat nilai uang; nilai tidak masuk riwayat maupun log audit.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Inspection

Base URL: `api/v1/corporate/procurement-management/procurement-inspections`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi saringan dan isian (jenis, status, hasil jasa, tingkat dan tindak lanjut NCR) | `ProcurementInspection : Read` | — | `ApiResponse<InspectionFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar pemeriksaan dalam cakupan; periode = tanggal pemeriksaan | `ProcurementInspection : Read` | Query `InspectionQuery`: `search`, `inspectionType`, `status`, `contractId`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize` ≤ 100 | `ApiResponse<PagedResult<InspectionListItem>>` | 200, 422 (periode) |
| `GET` | `/{id}` | Detail: barang/tahap, BAST, NCR | `ProcurementInspection : Read` | — | `ApiResponse<InspectionResponse>` | 200, 404 |
| `GET` | `/{id}/history` | Riwayat pemeriksaan | `ProcurementInspection : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `POST` | `/` | Catat pemeriksaan + BAST + NCR awal | `ProcurementInspection : Create` | Body `RecordInspectionRequest`: `contractId`, `stageId` (jasa), `inspectionType` (opsional), `goodsReceiptNumber` (barang, maks. 50), `serviceResult` (jasa), `inspectedAt`, `notes` maks. 1000, `items[]` (`contractItemId`, `receivedQuantity`, `acceptedQuantity`, `rejectedQuantity`), `bast` (`bastDate`, `receiverName`, `receiverDepartmentId`, `procurementOfficerName`), `nonConformances[]` (`contractItemId`, `severity`, `description` maks. 1000, `quantity`, `followUpType`) | `ApiResponse<InspectionResponse>` | 201, 400, 403 (`171`), 404, 409 (`090`, `160`, `173`), 422 (`172`, `174`, `175`) |
| `POST` | `/{id}/cancel` | Batalkan pemeriksaan beserta BAST-nya | `ProcurementInspection : Cancel` | Body `CancelInspectionRequest`: `expectedRowVersion`, `reason` maks. 500 | `ApiResponse<InspectionResponse>` | 200, 403, 404, 409 (`090`, `160`, `178`), 422 (`177`) |

Contoh catat pemeriksaan barang:

```http
POST /api/v1/corporate/procurement-management/procurement-inspections
Content-Type: application/json

{
  "contractId": "6f0c2a31-...",
  "goodsReceiptNumber": "GR-2026-0141",
  "inspectedAt": "2026-12-07",
  "items": [
    { "contractItemId": "b1e4...", "receivedQuantity": 10, "acceptedQuantity": 8, "rejectedQuantity": 2 }
  ],
  "bast": {
    "bastDate": "2026-12-07",
    "receiverName": "Ns. Sari",
    "receiverDepartmentId": "4ccb47c5-...",
    "procurementOfficerName": "Andi"
  },
  "nonConformances": [
    { "contractItemId": "b1e4...", "severity": "CRITICAL", "quantity": 2, "followUpType": "RETURN_REPLACE",
      "description": "Roda patah" }
  ]
}
```

Jawaban 201: `inspectionNumber: "PMR-000001"`, `status: "RECORDED"`, `bast.bastNumber: "BAST-000001"`, `bast.bastSequence: 1`,
`nonConformances[0].ncrNumber: "NCR-000001"`, `severityLabel: "Kritis"`, `statusLabel: "Terbuka"`. Termin "BAST ke-1" kontrak
itu menjadi `CONDITION_MET`.

### Corporate / Procurement Management / Contract / Procurement BAST

Base URL: `api/v1/corporate/procurement-management/procurement-basts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar BAST dalam cakupan; periode = tanggal BAST | `ProcurementInspection : Read` | Query `BastQuery`: `search`, `status`, `contractId`, periode, halaman | `ApiResponse<PagedResult<BastListItem>>` | 200, 422 (periode) |
| `GET` | `/{id}` | Detail BAST: kontrak, vendor, penerima, barang/tahap, penanda tangan | `ProcurementInspection : Read` | — | `ApiResponse<BastResponse>` | 200, 404 |
| `GET` | `/{id}/document` | Dokumen BAST PDF | `ProcurementInspection : Read` | — | `application/pdf`, nama berkas `bast-{nomor}.pdf` | 200, 404 |

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `api/v1/corporate/procurement-management/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/purchasing-references` | Nomor PO paket (menu 7) atau nomor GR pemeriksaan (menu 9) tanpa izin Finance | `ProcurementContract : Read` | Query `PurchasingReferenceQuery`: `kind` (`PO`/`GR`, bawaan `PO`), `search`, periode, halaman | `ApiResponse<PagedResult<PurchasingReferenceItem>>` | 200, 400, 422 (periode) |

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (12 berkas) | `PASS`, 0 temuan |
| Build | `dotnet build` dijalankan **pengguna** 7 Desember 2026 sebelum uji runtime. Agent tidak menjalankan build |
| Uji API | **27/27 `PASS`** — `kp008_rt.py` terhadap `https://localhost:7184`, `QuilvianNewDevSukma`, run `20261207094250`; rincian bagian 5.2. Run ini tercatat 26/27; satu kegagalan adalah asersi skrip yang salah (bagian 5.3). Backend dijalankan agent dengan `dotnet run --no-build` dari build pengguna, lalu dihentikan |
| Log backend | 0 baris galat dari Pengadaan. Ada 3 galat `InvalidOperationException: HumanResource:AttendanceScheduler:SystemActorUserId belum dikonfigurasi.` dari penjadwal absensi modul HR; konfigurasi lingkungan, tidak terkait task ini |
| Run gagal sebelumnya | Run `20261207093957` berhenti di fixture: paket jasa ditolak saat diajukan (422 `PBJ-VAL-127`, dokumen wajib "Kerangka Acuan Kerja / TOR" belum ada). Templat skrip kehilangan unggah `KAK_TOR` untuk paket jasa; diperbaiki. Bukan cacat kode task ini. Data run itu ikut dibersihkan |
| Pembersihan | Hapus lunak `cleanup_kp008.py` (dry run lalu apply) untuk kedua run. Run `20261207094250`: 7 pemeriksaan beserta 4 baris barang, 6 BAST, 2 NCR; 2 kontrak beserta 2 unit, 3 barang, 5 tahap, 4 barang tahap, 4 termin; 4 lampiran; 2 paket beserta turunannya (2 penetapan, 2 komitmen pagu, 2 RFQ, 4 penawaran, 6 baris penawaran); PR beserta 3 baris; 1 pagu; 3 barang katalog; 2 supplier beserta profil; 73 policy; 7 pegawai/jabatan; 3 unit; 7 akun dinonaktifkan dan dikunci. Run `20261207093957`: paket, penetapan, RFQ, pagu, 2 lampiran, supplier, 73 policy, 7 akun dengan pola sama (tanpa kontrak). Sesudahnya 0 pemeriksaan, 0 BAST, 0 kontrak, 0 unit uji hidup, dan 0 akun uji aktif |
| Konfigurasi `Wfl` | Matriks uji (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`) dicabut lewat API pada akhir setiap run; kelima definisi kembali `Draft`/nonaktif seperti semula; 0 matriks `UJI-KP008` hidup |

### 5.1 Rencana uji runtime

Fixture lewat API SuperAdmin (pola `BE-PBJ-KP-007`): unit IGD, Pengadaan, Lain; tujuh akun berjabatan dengan policy Akses Role.
Hari uji 7 Desember 2026 (WIB).

| Aktor | Akses | Peran dalam uji |
| --- | --- | --- |
| `proc` (Pengadaan) | `ProcurementContract` Read/Create/Update/Submit/Monitor/ReadAllUnits/ReadPrice; `ProcurementInspection` Read/Create; `ApprovalInbox` Read/Approve | Pencatat kedua kontrak. Izin `ProcurementInspection : Create` sengaja diberikan agar `AT-KP-20` membuktikan penolakan berasal dari data, bukan dari izin |
| `appr` (Pengadaan) | `ApprovalInbox` Read/Approve/Reject/RequestRevision; `ProcurementContract` Read/ReadAllUnits | Penyetuju `PBJ-KTR` (matriks `SpecificUser`) |
| `pem` (IGD) | `ProcurementContract : Read`; `ProcurementInspection` Read/Create/Cancel; lampiran Read/Upload | Pemeriksa, bukan pencatat kontrak |
| `staf` (IGD) | `ProcurementContract : Read`; `ProcurementInspection : Read` | Tanpa `Create`/`Cancel` |
| `lain` (unit lain) | `ProcurementContract : Read`; `ProcurementInspection` Read/Create/Cancel | Di luar cakupan |

Paket barang `P_BRG` (kursi roda 10 unit dan tongkat 5 unit; tiga tahap janji 28 November 2026, 9 Desember 2026, 10 Mei 2027;
termin "BAST ke-1" dan "Tanggal kemarin") dan paket jasa `P_JASA` (dua tahap kalibrasi; termin "BAST ke-1" dan "BAST ke-2") dibawa
sampai `ORDERED`, lalu kontraknya disetujui lewat `PBJ-KTR` dengan `proc` sebagai pencatat.

### 5.2 Hasil uji runtime (7 Desember 2026, run `20261207094250`)

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00` | `PASS` | Resource `ProcurementInspection`: aksi Cancel, Create, Read; satu baris akses controller untuk dua controller; modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` |
| `F-01` | `PASS` | PKT-000049 barang `ORDERED` Rp 28.975.000; PKT-000050 jasa `ORDERED` Rp 11.400.000 |
| `F-02` | `PASS` | SPK-000006 (barang) dan SPK-000007 (jasa) `ACTIVE` lewat `PBJ-KTR`; pencatat `proc` |
| `K8-01` | `PASS` | Termin `DATE` tanggal kemarin: DB `PLANNED`; detail `CONDITION_MET` "Syarat terpenuhi"; `GET /terms?status=CONDITION_MET` → 1 baris (SPK-000006 termin 2); `status=PLANNED` → 3 baris |
| `AT-KP-20` | `PASS` | `proc` (pencatat, berizin `Create`) → 403 `PBJ-VAL-171` "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya."; `staf` tanpa `Create` → 403; `lain` → 404 "Kontrak tidak ditemukan atau di luar cakupan Anda." |
| `K8-02` | `PASS` | 11 isian salah → 400 masing-masing: tanpa barang, dikirim ≠ diterima + ditolak, hasil jasa pada barang, tanggal besok, BAST tidak diisi, unit penerima bukan unit kontrak, jenis `SERVICE` pada kontrak barang, tingkat NCR tidak dikenal, barang ganda, tanggal BAST sebelum pemeriksaan, NCR menunjuk barang yang tidak diperiksa. 0 baris tersimpan |
| `AT-KP-21a` | `PASS` | Barang tanpa nomor GR → 422 `PBJ-VAL-172` "Isi nomor GR BLM untuk pemeriksaan barang." |
| `AT-KP-23` | `PASS` | Seluruh kiriman ditolak tanpa NCR → 422 `PBJ-VAL-175` "Pemeriksaan yang seluruhnya ditolak wajib disertai NCR kritis."; dengan NCR minor saja → 422 `PBJ-VAL-175` |
| `AT-KP-22` | `PASS` | 10 dikirim, 8 diterima, 2 ditolak + NCR kritis → 201: `PMR-000001` `RECORDED` GR-1; `BAST-000001` urutan 1, unit penerima IGD; `NCR-000001` "Kritis" "Terbuka"; pemeriksa `pem` |
| `AT-KP-12a` | `PASS` | Sesudah BAST pertama: DB termin 1 `CONDITION_MET` dengan waktu terpenuhi; termin 2 (`DATE` kemarin) ikut tersimpan `CONDITION_MET`; `rowVersion` kontrak berubah |
| `K8-03` | `PASS` | Riwayat pemeriksaan `INSPECT`; riwayat NCR `NCR_OPEN`, status `OPEN` |
| `AT-KP-21b` | `PASS` | GR sama di paket yang sama → 409 `PBJ-VAL-173` "Nomor GR GR-KP008-1-… sudah dipakai pemeriksaan PMR-000001." |
| `AT-KP-24` | `PASS` | Diterima 3 dengan sisa 2 → 422 `PBJ-VAL-174` "Kursi roda uji …: sisa yang belum diterima 2." |
| `AT-KP-26` | `PASS` | Batalkan `PMR-000001` yang NCR-nya terbuka → 409 `PBJ-VAL-178` "Tutup NCR NCR-000001 lebih dulu."; DB tetap `RECORDED` |
| `K7R-01` | `PASS` | Uji ulang `BE-PBJ-KP-007` bagian 5.3: BAST ke-2 (kursi 2 + tongkat 5) → kursi 10, tongkat 5 diterima; ketiga tahap barang "Diserahterimakan" 2026-12-07; tahap 1 (janji 2026-11-28) tetap terlambat 9 hari; tahap 2 dan 3 tidak terlambat; `GET /stages?deliveryStatus=DELIVERED` → 3; tahap 1 muncul di `lateOnly` |
| `K7R-02` | `PASS` | Uji ulang `BE-PBJ-KP-007`: geser jadwal tahap 2 yang sudah diserahterimakan → 409 `PBJ-VAL-160` "Tahap 2 sudah diserahterimakan; jadwal dan progresnya tidak dapat diubah lagi." |
| `K8-04` | `PASS` (dibuktikan ulang, bagian 5.3) | Batal `PMR-000002`: versi basi → 409 `PBJ-VAL-090`; alasan kosong → 422 `PBJ-VAL-177`; `staf` → 403; `lain` → 404; berhasil → 200, pemeriksaan dan BAST `CANCELLED`, DB alasan "Salah hitung, tongkat belum diperiksa"; tahap [1 "Sebagian", 2 "Diserahterimakan", 3 "Sebagian"]; termin 1 tetap `CONDITION_MET` (BAST-000001 masih berlaku); batal lagi → 409 `PBJ-VAL-160`; riwayat `INSPECT`, `ATTACH`, `CANCEL` |
| `K8-05` | `PASS` | Lampiran pemeriksaan: `pem` unggah FOTO selama `RECORDED` → 200; `staf` → 403; sesudah dibatalkan → 409 "Dokumen sudah final; lampiran tidak dapat diubah." |
| `K8-06` | `PASS` | GR-2 dari pemeriksaan batal dipakai lagi → 201 `BAST-000003`; urutan BAST kontrak [(1, `RECORDED`), (2, `CANCELLED`), (3, `RECORDED`)] |
| `K8-07` | `PASS` | Jasa: tanpa tahap, nomor GR pada jasa, daftar barang pada jasa, hasil tidak dikenal, hasil kosong → 400 masing-masing; tahap kontrak lain → 404; `REJECTED` tanpa NCR kritis → 422 `PBJ-VAL-175` |
| `AT-KP-27` | `PASS` | Jasa tahap 1 "Diterima dengan catatan" → 201 `PMR-000004`, `BAST-000004` urutan 1; tahap 1 "Diserahterimakan" 2026-12-07, terlambat 14 hari |
| `K8-08` | `PASS` | Uji ulang `BE-PBJ-KP-007`: tahap jasa 1 diperiksa lagi → 422 `PBJ-VAL-174` "Tahap 1 sudah diserahterimakan lewat BAST-000004."; catat progres tahap itu → 409 `PBJ-VAL-160` |
| `AT-KP-12` | `PASS` | Kontrak jasa: sesudah BAST-000004 → termin 1 `CONDITION_MET` + waktu, termin 2 `PLANNED`; pemeriksaannya dibatalkan → 200; termin 1 kembali `PLANNED`, waktu terpenuhi dikosongkan; tahap 1 kembali "Belum" |
| `K8-09` | `PASS` | Jasa tahap 2 `REJECTED` + NCR kritis → 201 tanpa BAST, `NCR-000002`; tahap 2 diterima → `BAST-000005` urutan 2; tahap 1 diperiksa ulang → urutan 3; urutan [(1 `CANCELLED`), (2 `RECORDED`), (3 `RECORDED`)]; termin 1 dan 2 `CONDITION_MET` |
| `K8-10` | `PASS` | Daftar pemeriksaan 7 (jasa 4, batal 2); daftar BAST 6; baris `PMR-000001` diterima 8, ditolak 2, NCR terbuka 1, `BAST-000001`; `lain` → 0 baris, detail pemeriksaan 404, detail BAST 404; detail kontrak barang memuat 3 pemeriksaan, BAST urutan [1, 2, 3], 1 NCR |
| `K8-11` | `PASS` | Detail `BAST-000001` urutan 1, unit IGD, penanda tangan vendor "Budi" dari kontrak; PDF → 200 `application/pdf`, `attachment; filename=bast-BAST-000001.pdf`, 29.955 bita; BAST batal → 200, 31.424 bita; `lain` → 404 |
| `AT-KP-52` | `PASS` | Tanpa izin Finance (`proc`, `ProcurementContract : Read`): `kind=PO` → 2 nomor PO (SPK-000007, SPK-000006); `kind=GR` → hanya GR berlaku: GR-2 (`PMR-000003`, `BAST-000003`, 5) dan GR-1 (`PMR-000001`, `BAST-000001`, 8); `kind` lain → 400 "Jenis tampilan harus PO atau GR."; `lain` → 0 baris |

### 5.3 Kegagalan `K8-04` pada run dan pembuktian ulang

Run `20261207094250` mencatat `K8-04` `FAIL`. Seluruh sub-kondisi terpenuhi kecuali asersi riwayat. Skrip mengharapkan riwayat
tepat `CANCEL` dan `INSPECT`, padahal langkah sebelumnya (`K8-05`) sengaja mengunggah satu lampiran FOTO ke pemeriksaan yang sama
selagi `RECORDED`. Unggahan itu benar menulis riwayat `ATTACH` lewat layanan lampiran `Common`. Jadi ini kesalahan asersi skrip,
bukan cacat kode.

Pembuktian ulang pada 7 Desember 2026, sebelum pembersihan:

- `GET /procurement-inspections/{id}` untuk `PMR-000002` → 200, `status` `CANCELLED`, `statusLabel` "Dibatalkan",
  `cancelReason` "Salah hitung, tongkat belum diperiksa", `bast.status` `CANCELLED`.
- `GET /{id}/history` → `INSPECT`, `ATTACH`, `CANCEL`.
- `PrcAttachment` hidup untuk pemeriksaan itu: 1 baris, `PBJ_INSPECTION` kategori `FOTO`.

Asersi skrip dibetulkan menjadi `ATTACH`, `CANCEL`, `INSPECT`. Kode tidak berubah dan tidak perlu build ulang.

### 5.4 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Dua simpan serentak (409 `PBJ-VAL-090` dari `RowVersion` kontrak; GR ganda serentak → 409 `PBJ-VAL-173` dari index unik) | Balapan sulit dipicu andal lewat skrip | Review kode `SaveAsync` (pemetaan pelanggaran unik `IX_PrcInspection_GoodsReceiptPerPackage` → `173`, `IX_PrcBast_ContractSequence` → `090`) dan `Touch` kontrak |
| Batal berhasil sesudah NCR ditutup; NCR susulan | Penutupan NCR dibuat `BE-PBJ-KP-009` | `AT-KP-26` membuktikan penolakan; pembatalan tanpa NCR terbuka terbukti di `K8-04` dan `AT-KP-12` |
| Catat atau batal pada kontrak bukan `ACTIVE` → 409 `PBJ-VAL-160` | Fixture memakai kontrak `ACTIVE`; penyelesaian dan pemutusan dibuat `BE-PBJ-KP-011` | Review kode `RecordAsync`/`CancelAsync` (`StatusConflict`, pola yang sama dengan `K7-02` `BE-PBJ-KP-007`) |
| Data BAST dikirim pada pemeriksaan tanpa bagian diterima diabaikan | Skrip tidak mengirim BAST pada pemeriksaan seluruhnya ditolak | Review kode `NormalizeBastAsync`; `K8-09` membuktikan `bast: null` |
| Isi teks PDF BAST | Hanya jenis, nama berkas, dan ukuran yang dicek mesin | Review kode `ProcurementBastDocumentService`; berkas contoh `kp008-BAST-000001.pdf` tersimpan di scratchpad sesi |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-KP-12`: BAST pertama → termin `CONDITION_MET`; pemeriksaannya dibatalkan → `PLANNED` | `PASS` | Bagian 5.2 `AT-KP-12a`, `AT-KP-12`, `K8-09` |
| `AT-KP-20` (API): pencatat kontrak → 403 `PBJ-VAL-171` | `PASS` | Bagian 5.2 `AT-KP-20`. Bagian layar milik `FE-PBJ-KP-005` |
| `AT-KP-21`: tanpa nomor GR → 422 `172`; GR ganda → 409 `173` | `PASS` | `AT-KP-21a`, `AT-KP-21b` |
| `AT-KP-22`: 8 diterima, 2 ditolak + NCR kritis | `PASS` | `AT-KP-22`, `K8-03` |
| `AT-KP-23`: seluruhnya ditolak tanpa NCR kritis → 422 `175` | `PASS` | `AT-KP-23`, `K8-07` (jasa) |
| `AT-KP-24`: kuantitas melebihi sisa → 422 `174` | `PASS` | `AT-KP-24`, `K8-08` (tahap jasa) |
| `AT-KP-26`: batal dengan NCR terbuka → 409 `178` | `PASS` | `AT-KP-26` |
| `AT-KP-27`: jasa dua tahap | `PASS` | `AT-KP-27`, `K8-09` |
| `AT-KP-52` (API): `purchasing-references` dengan izin Pengadaan saja | `PASS` | `AT-KP-52`. Bagian layar milik `FE-PBJ-KP-005` |
| Uji ulang cabang "diserahterimakan" `BE-PBJ-KP-007` bagian 5.3 | `PASS` | `K7R-01`, `K7R-02`, `K8-04` (tahap "Sebagian"), `K8-08`, `AT-KP-27` (terlambat sesudah BAST) |
| Syarat tanggal (D-7 `BE-PBJ-KP-007`) | `PASS` | `K8-01`, `AT-KP-12a` |
| Risiko kartu: pembatalan mengembalikan syarat termin dan sisa kuantitas | `PASS` | `AT-KP-12` (termin), `K8-04` (tahap kembali "Sebagian"), `K8-06` (GR dipakai lagi) |
| Verifikasi: uji API dan DB; pemeriksa terpisah dari pencatat | Terpenuhi | Bagian 5.2; `pem` ≠ `proc` |
| DoD: build | Terpenuhi | Build pengguna 7 Desember 2026 |
| DoD: data uji dibersihkan | Terpenuhi | Bagian 5 baris Pembersihan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | `inspectionType` boleh kosong; jenis diambil dari jenis kontrak. Bila dikirim dan berbeda → 400 | Satu kontrak hanya punya satu jenis; isian ganda hanya membuka peluang salah |
| D-2 | Tahap jasa yang sudah ber-BAST diperiksa lagi → 422 `PBJ-VAL-174` menyebut nomor BAST | Padanan "kuantitas melebihi sisa" untuk jasa; tanpa ini satu tahap bisa punya dua BAST |
| D-3 | Data BAST pada pemeriksaan tanpa bagian diterima diabaikan, bukan ditolak | Tidak ada yang diserahterimakan; formulir layar boleh mengirim isian bawaan |
| D-4 | Tanggal BAST antara tanggal pemeriksaan dan hari ini; unit penerima harus unit kontrak; tanggal pemeriksaan ≤ hari ini → 400 tanpa `errors.code` | BAST mencatat serah terima yang sudah terjadi kepada unit pemakai; `PBJ-KP-VAL` 1.0 belum memberi kode |
| D-5 | NCR barang hanya boleh menunjuk barang yang ikut diperiksa (400); NCR jasa tanpa barang | Menjaga NCR melekat pada temuan pemeriksaan itu |
| D-6 | 403 `PBJ-VAL-171` membawa `errors.code`; 403 lain tetap tanpa kode | Layar perlu membedakan "Anda pencatat kontrak ini" dari "tidak berizin" |
| D-7 | Batal memeriksa versi data **pemeriksaan** (bukan kontrak) dan mensyaratkan kontrak `ACTIVE` (409 `PBJ-VAL-160`) | Layar batal membuka detail pemeriksaan; kontrak yang selesai/putus tidak boleh berubah riwayat BAST-nya |
| D-8 | Urutan BAST melanjutkan sesudah BAST batal; urutan batal tidak dipakai ulang | Nomor urut tercetak di dokumen yang mungkin sudah ditandatangani |
| D-9 | Nomor GR pemeriksaan batal boleh dipakai lagi (index unik hanya untuk `RECORDED`) | Koreksi lewat pembatalan (`PBJ-DEC-134`) harus bisa mencatat ulang GR yang sama |
| D-10 | Termin `DATE` disimpan `CONDITION_MET` saat peristiwa pemeriksaan, dan dibaca sebagai status efektif di detail dan `GET /terms` | Menutup D-7 `BE-PBJ-KP-007` tanpa penjadwal latar. **`BE-PBJ-KP-011` wajib memakai status efektif** saat menilai termin |
| D-11 | Detail kontrak memuat `inspections`, `basts`, `nonConformances` | Tab Pemeriksaan & BAST layar `-03` (`FE-PBJ-KP-005`) tanpa panggilan tambahan |
| D-12 | `purchasing-references`: PO = nomor PO paket dari kontrak dalam cakupan; GR = nomor GR pemeriksaan barang berlaku beserta nomor pemeriksaan, BAST, dan kuantitas | `PBJ-DEC-125` menyebut "baca menurut nomor"; data PO/GR Finance tidak disentuh |
| D-13 | Label yang dipilih: status "Tercatat"/"Dibatalkan"; hasil jasa; tingkat dan tindak lanjut NCR; status NCR "Terbuka"/"Ditutup" | `PBJ-KP-STATE` 1.0 belum memuat label Bahasa Indonesia untuk nilai ini |
| D-14 | Nomor `PMR`, `BAST`, `NCR` dialokasikan sesudah seluruh validasi lolos | Penolakan tidak menghabiskan nomor |
| D-15 | Unggah lampiran ke pemeriksaan batal → 409 tanpa `errors.code` | Perilaku controller lampiran `Common` (temuan F-1, `PBJ-DEC-144`); diperbaiki lewat task tersendiri di `perencanaan-permintaan`. Jendela unggah sendiri sesuai `PBJ-DEC-143` |
| D-16 | Akses uji: `proc` diberi `ProcurementInspection` Read/Create hanya di fixture | Agar `AT-KP-20` membuktikan aturan data, bukan sekadar izin. Bukan rekomendasi konfigurasi Tim Pengadaan |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Resource `ProcurementInspection` harus dicentang admin di Akses Role untuk pemeriksa (`PBJ-DEC-138`); sampai itu seluruh endpoint pemeriksaan dan BAST dijawab 403. Termin `DATE` yang lewat tanpa peristiwa pemeriksaan hanya benar di pembacaan efektif; laporan atau integrasi yang membaca tabel langsung harus memakai aturan yang sama (D-10). Balapan simpan serentak baru review kode |
| Bukti untuk task lain | `FE-PBJ-KP-005` kini tidak lagi menunggu backend. `BE-PBJ-KP-009` menguji batal sesudah NCR ditutup. `BE-PBJ-KP-010` dapat membandingkan kuantitas addendum dengan kuantitas ber-BAST (`PBJ-VAL-170`). `BE-PBJ-KP-011` memakai status termin efektif dan nilai ber-BAST |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-009` (NCR susulan dan penutupan) dan `BE-PBJ-KP-010` (addendum) — boleh paralel; `FE-PBJ-KP-005` sesudah `FE-PBJ-KP-003` |
