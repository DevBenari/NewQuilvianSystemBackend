# Laporan Perubahan Backend — `BE-PBJ-PS-009`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-009` |
| Judul | RFQ ke vendor layak |
| Slice | `MVP-PS1` — RFQ dan batas waktu (`04-prd-to-mvp.md` FR-PS-020, 021, 023) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-009`, gelombang 8 |
| Trace | `PBJ-DEC-045`, `054`, `075`, `081`, `087`; `PBJ-ASM-006`; FR-PS-020, 021, 023; `PBJ-PS-API` §Procurement RFQ; `PBJ-PS-STATE` 1.1 bagian 1–2; `PBJ-PS-VAL` `PBJ-VAL-090`, `128`..`132`, `148`; `AT-PS-20`, `21`, `22`, `24`, `35` |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-008` ✅ |
| Klasifikasi | `HEAVY` — skor 9: berkas diperiksa > 20 (2), berkas diubah 4–8 (1), logika tinggi (2), integrasi lintas sub-modul `manajemen-vendor` (1), kontrak API baru (1), dokumen PDF (1), deret nomor (1) |
| Task mode | `BACKEND` (pemilik menjawab "lanjutkan" atas tawaran `BE-PBJ-PS-009`, 27 November 2026) |
| Wewenang database | Tanpa migration (tabel `PrcRfq`, `PrcRfqInvitation` sudah ada sejak `BE-PBJ-PS-004`). Uji runtime, SQL konfigurasi `Wfl` uji, dan pembersihan atas konfirmasi terpisah pemilik, 27 November 2026: "Ya, cek lalu jalankan dan bersihkan". Basis data uji `QuilvianNewDevSukma` di host baru `100.90.85.125` (dipindah atas permintaan pemilik; bagian 5.3) |
| Target tulis | `Sourcing/Controllers/ProcurementRfqsController.cs`, `Sourcing/Services/ProcurementRfqService.cs`, `Sourcing/Services/ProcurementRfqDocumentService.cs`, `Sourcing/DTOs/RfqDtos.cs` (baru); `ProcurementPackageService.cs`, `PackageDtos.cs`, DI |
| Model | Claude Opus 5.5 |
| Branch / commit | Backend `sukmagp` @ `72f1cb17` (perubahan `BE-PBJ-PS-005`..`008` sudah di-commit pemilik di `da07c5bb`, lalu merge `QuilvianIntegrationBackend`). Frontend `sukmagpV2` @ `3e5386679` |
| Tanggal | 27 November 2026 |
| Status | ✅ **SELESAI.** RFQ dapat dibuat untuk vendor yang layak di semua kategori paket, dikirim dengan nomor `RFQ`, diperpanjang sebelum batas lewat, ditutup, dan dinyatakan gagal lalu diulang dengan nomor baru; dokumen RFQ PDF tanpa HPS. Build Release 0 error; QBE Strict `PASS` 7 berkas; uji runtime putaran 2: 25/25 `PASS` (putaran 1: 24/25, satu cacat urutan pemeriksaan diperbaiki); fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`). Membaca `ProcurementManagement / Vendor` (`ProcurementVendorEligibilityService`) lewat kontrak `PBJ-VD-INT` 1.0 §2 |
| Keberlakuan | `NEW CODE` untuk controller, dua service, dan DTO RFQ; `TOUCHED LEGACY` untuk `ProcurementPackageService.cs`, `PackageDtos.cs`, DI |
| Arketipe endpoint | Transaksi — aggregate ber-lifecycle: perpindahan status lewat `POST /{id}/<aksi>` (`send`, `extend-deadline`, `close`, `fail`); draf diubah lewat `PUT /{id}`; tanpa `GET /options`, `PATCH /{id}/status`, `DELETE /{id}` |
| Akses | `ProcurementRfq : Read` (metadata, daftar, detail, riwayat, dokumen), `Create` (vendor layak, buat), `Update` (ubah draf, perpanjang), `Send` (kirim), `Close` (tutup, gagal). Cakupan unit mengikuti paket induk (`ProcurementPackage : ReadAllUnits`). Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-002`, `QBE-CODE-003` (nomor lewat `NumberSeriesAllocator`), `QBE-CODE-004` |
| Hasil checker | QBE Strict `PASS` (7 berkas, 0 temuan) |

## 1. Masalah yang diselesaikan

Paket yang persiapannya disetujui (`READY_FOR_RFQ`) belum dapat dimintakan penawaran. Task ini membuat RFQ. Contoh: paket
PKT-000012 berisi kursi roda (kategori Alat Kesehatan). Andi (Tim Pengadaan) membuka daftar vendor layak, mengundang PT Sehat
Medika dan dua vendor lain, menetapkan batas 10-04-2027 pukul 16.00, lalu mengirim. RFQ mendapat nomor RFQ-000007, paket
menjadi *RFQ Berjalan*, dan Andi mengunduh dokumen RFQ (PDF tanpa HPS) untuk dikirim lewat email. Pada 09-04-2027 batas
diperpanjang ke 12-04-2027 dengan alasan "libur nasional" untuk ketiga vendor. Bila penawaran sah kurang dari minimum, RFQ
dinyatakan gagal, paket kembali *Siap RFQ*, dan RFQ ulang mendapat nomor baru.

## 2. Aturan yang dibangun

| Langkah | Syarat | Bila dilanggar |
| --- | --- | --- |
| Buat draf | Paket dalam cakupan; paket `READY_FOR_RFQ`; tidak ada RFQ `DRAFT`/`SENT` lain di paket itu; batas waktu terisi; setiap vendor layak untuk **semua** kategori barang paket; vendor Dibatasi wajib beralasan | 404; 409 `PBJ-VAL-129`; 409 `PBJ-VAL-128`; 400; 422 `PBJ-VAL-130`; 422 `PBJ-VAL-131` |
| Ubah draf | RFQ `DRAFT`; paket `READY_FOR_RFQ`; versi data cocok; aturan undangan sama dengan buat | 409 `PBJ-VAL-128`/`129`/`090`; 422 `PBJ-VAL-130`/`131` |
| Kirim (`DRAFT` → `SENT`) | RFQ `DRAFT` (diperiksa lebih dulu); paket `READY_FOR_RFQ`; versi data cocok; ≥ 1 undangan; batas waktu di masa depan; kelayakan vendor diperiksa ulang. Nomor `RFQ-…` dialokasikan; paket → `RFQ_OPEN` | 409 `PBJ-VAL-128`; 409 `PBJ-VAL-129`; 409 `PBJ-VAL-090`; 400; 422 `PBJ-VAL-132`; 422 `PBJ-VAL-130`/`131` |
| Perpanjang batas waktu | RFQ `SENT`; batas waktu **belum** lewat; alasan wajib; batas baru lebih lambat dari batas sekarang. Satu batas untuk semua undangan; `ExtensionCount` + 1; riwayat menyimpan lama → baru | 409 `PBJ-VAL-128`; 422 `PBJ-VAL-132`; 422 `PBJ-VAL-148` |
| Tutup (`SENT` → `CLOSED`) | Batas waktu lewat, atau setiap vendor yang diundang sudah punya catatan penawaran `RECORDED`; paket `RFQ_OPEN` → `EVALUATION` | 409 `PBJ-VAL-128` |
| Gagal (`SENT`/`CLOSED` → `FAILED`) | Alasan wajib; paket `RFQ_OPEN`/`EVALUATION` → `READY_FOR_RFQ`; RFQ dan penawarannya tetap tersimpan | 422 `PBJ-VAL-148`; 409 `PBJ-VAL-128` |
| Dibatalkan sistem | Buka ulang persiapan (dari `BE-PBJ-PS-008`) membatalkan RFQ `DRAFT`/`SENT` | — |
| Dokumen RFQ | PDF berisi nomor RFQ, paket, jenis pengadaan, tanggal kirim, batas waktu (WIB), barang, spesifikasi, kriteria teknis, jumlah, satuan, ketentuan penawaran. **Tanpa HPS, tanpa harga, tanpa nama vendor lain.** RFQ yang belum dikirim atau sudah tidak berlaku diberi tanda status | 404 |

Batas waktu disimpan sebagai saat UTC. Masukan tanpa zona waktu dibaca jam dinding WIB (`NFR-005`): `2027-04-10T16:00:00` dan
`2027-04-10T16:00:00+07:00` sama-sama menjadi `2027-04-10T09:00:00Z`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu task; `api-contract.md` §Procurement RFQ; `state-transition-matrix.md` bagian 1–3; `validation-matrix.md`
(`PBJ-VAL-129`..`132`, `148`); `permission-audit-matrix.md` (resource `ProcurementRfq`, riwayat `PBJ_RFQ`);
`acceptance-test-matrix.md` (`AT-PS-20`..`24`, `35`); `integration-contract.md` (`NumberSeriesAllocator`, RFQ di luar
sistem); `data/data-dictionary.md` (`PrcRfq`, `PrcRfqInvitation`); `02-backend-architecture.md` (DTO RFQ,
`PackageResponse`); `00-interview-decisions.md` (`PBJ-DEC-045`, `054`, `075`, `081`, `087`, `PBJ-ASM-006`). Source:
`ProcurementVendorEligibilityService`, `VendorEligibilityResponse`, model `PrcRfq`/`PrcRfqInvitation`/`PrcQuotation`,
konfigurasi EF `PrcRfqConfiguration` (index unik `IX_PrcRfq_OpenPerPackage`, `IX_PrcRfq_RfqNumber`) dan
`PrcRfqInvitationConfiguration`, `ProcurementPackageService`, `ProcurementPackageApprovalService` (buka ulang),
`ProcurementSourcingAccessProvider`, `ProcurementDocumentHistoryWriter`, `ProcurementNumberSeries`, `AppDateTimeHelper`,
`AssetMovementDocumentService` dan `AssetTransfersController` (pola QuestPDF dan `File(...)`), `AssetEntityResolver`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Sourcing/Controllers/ProcurementRfqsController.cs` | Baru | 12 endpoint RFQ (bagian 4) |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementRfqService.cs` | Baru | Daftar, vendor layak (irisan kategori), detail, riwayat, buat, ubah, kirim, perpanjang, tutup, gagal, data dokumen |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementRfqDocumentService.cs` | Baru | PDF dokumen RFQ dengan QuestPDF, waktu WIB |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/RfqDtos.cs` | Baru | `RfqQuery`, `RfqFilterMetadataResponse`, `RfqListItem`, `EligibleVendorResponse`, `RfqInvitationRequest`, `CreateRfqRequest`, `UpdateRfqRequest`, `RfqStatusActionRequest`, `ExtendRfqDeadlineRequest`, `FailRfqRequest`, `RfqInvitationResponse`, `RfqQuotationSummaryResponse`, `RfqResponse` |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementPackageService.cs` | Diperbarui | `GetScopedQueryAsync` (cakupan paket untuk RFQ); detail paket memuat ringkasan RFQ |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/PackageDtos.cs` | Diperbarui | `PackageResponse.Rfqs`, `PackageRfqSummaryResponse` |
| `Areas/Corporate/ProcurementManagement/ProcurementManagementServiceCollectionExtensions.cs` | Diperbarui | `ProcurementRfqDocumentService`, `ProcurementRfqService` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | 11 endpoint kontrak + `GET /{id}/history` (delta D-1). Detail paket mendapat field aditif `rfqs` |
| Database | Tanpa migration. Menulis `PrcRfq`, `PrcRfqInvitation`, `PrcPackage` (status, `RowVersion`), `PrcDocumentHistory` (`PBJ_RFQ` dan `PBJ_PACKAGE`); deret nomor `PBJ_RFQ` |
| Integrasi | Membaca `ProcurementVendorEligibilityService.CheckAsync`/`GetEligibleAsync` per kategori; tidak menulis data vendor. RFQ dikirim ke vendor di luar sistem (`PBJ-DEC-087`) |
| Keamanan/Auth | RFQ, daftar, riwayat, dan PDF tidak memuat harga; ringkasan penawaran di detail RFQ tanpa harga. Audit logger tanpa harga. RFQ paket di luar cakupan unit → 404 |

**Selisih terhadap desain (delta), dicatat apa adanya.**

| # | Desain | Yang dibangun | Alasan |
| ---: | --- | --- | --- |
| D-1 | Kontrak tidak memuat riwayat RFQ | `GET /{id}/history` (`ProcurementRfq : Read`) | `AT-PS-24` menuntut perpanjangan "tercatat di riwayat" dan dapat dibaca; pola `GET /procurement-packages/{id}/history` |
| D-2 | STATE: kirim tanpa undangan → 422 `PBJ-VAL-132` | 400 "Undang sekurangnya satu vendor sebelum mengirim RFQ." | Pesan `PBJ-VAL-132` menyangkut batas waktu; isian yang kurang dijawab 400 sesuai konvensi kode |
| D-3 | Kontrak: `send`/`close` hanya `expectedRowVersion`; `fail` `ReasonRequest` | Body `expectedRowVersion` (+ `reason` untuk gagal) dan header `Idempotency-Key` opsional pada kirim, tutup, gagal | Konvensi "Idempotency-Key pada aksi status"; tekan-ganda dengan kunci sama mengembalikan hasil pertama tanpa nomor RFQ kedua |
| D-4 | STATE: kelayakan diperiksa saat undangan diubah | Juga diperiksa ulang saat dikirim (422 `PBJ-VAL-130`/`131`) | Undangan baru mengikat saat dikirim; vendor yang menjadi tidak layak setelah draf disimpan tidak boleh ikut (`PBJ-DEC-054`). RFQ yang sudah terkirim tidak disentuh |
| D-5 | Kontrak: detail RFQ "undangan, penawaran" | Undangan dengan tanda `hasQuotation`; ringkasan penawaran (vendor, waktu terima, terlambat, lengkap, status) **tanpa harga** | Harga penawaran dibaca lewat `/procurement-quotations` (`BE-PBJ-PS-010`) yang menerapkan `ReadPrice` |
| D-6 | Arsitektur: `PackageResponse` memuat "ringkasan RFQ" | `rfqs[]` (nomor, status, batas waktu, kirim, tutup, jumlah undangan), termasuk RFQ gagal/dibatalkan | Melengkapi DTO yang dirancang; belum ada di `BE-PBJ-PS-005`..`008` |
| D-7 | `PBJ-DEC-087`: "dokumen RFQ untuk diunduh" | Kepala dokumen "Pengadaan Barang dan Jasa" **tanpa nama rumah sakit** | Belum ada pengaturan nama rumah sakit bersama; `AssetEntityResolver` milik modul aset dan butuh konfigurasi sendiri. Kop surat menunggu keputusan pemilik |
| D-8 | Kontrak: batas waktu "tanggal dan jam" | Field `DateTime`; tanpa zona waktu = WIB, berzona = dikonversi ke UTC | `NFR-005`; tidak bergantung pada zona waktu mesin server |
| D-9 | STATE: perpanjang "sebelum batas lewat" | Juga: batas baru harus lebih lambat dari batas sekarang (422 `PBJ-VAL-132`, pesan khusus) | Perpanjangan yang memajukan batas waktu bukan perpanjangan |
| D-10 | STATE: tutup bila "semua undangan sudah membalas" | Membalas = vendor punya catatan penawaran `RECORDED` pada RFQ itu | Catatan penawaran dibuat di `BE-PBJ-PS-010`; sebelum itu hanya jalur batas waktu lewat yang dapat terjadi |
| D-11 | `PBJ-DEC-075`: penawaran RFQ gagal "tersimpan sebagai riwayat dengan status Gagal" | Status penawaran tidak diubah (tetap `RECORDED`); status *Gagal* dibaca dari RFQ induknya | CHECK `PrcQuotation.Status` hanya `RECORDED`/`VOID`. `BE-PBJ-PS-010`, `012`, `013` wajib menghitung hanya penawaran RFQ yang belum `FAILED`/`CANCELLED` |
| D-12 | STATE: buat RFQ saat masih ada RFQ terbuka → 409 `129`/`128` | 409 `PBJ-VAL-128` dengan nomor/status RFQ yang masih terbuka; bentrok bersamaan ditahan index unik → 409 `PBJ-VAL-128` | `PBJ-VAL-129` khusus paket belum disetujui |
| D-13 | — | `eligible-vendors` hanya memuat vendor layak; kategori barang yang terhapus → daftar kosong | `AT-PS-21`: vendor tidak layak "tidak muncul" |
| D-14 | STATE/VAL: kirim dari paket bukan `READY_FOR_RFQ` → 409 `PBJ-VAL-129` | Kirim memeriksa status RFQ lebih dulu: RFQ bukan `DRAFT` → 409 `PBJ-VAL-128` ("… RFQ berstatus Terkirim/Dibatalkan."); baru kemudian paket bukan `READY_FOR_RFQ` → 409 `PBJ-VAL-129` | Temuan uji putaran 1 (bagian 5.2): mengirim ulang RFQ terkirim dijawab "persiapan belum disetujui". Draf hanya ada pada paket `READY_FOR_RFQ` (buka ulang membatalkannya), sehingga `AT-PS-20` dijawab saat RFQ dibuat |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement RFQ

Base URL: `api/v1/corporate/procurement-management/procurement-rfqs` — **tersedia**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan status, periode, urutan | `ProcurementRfq : Read` | — | `ApiResponse<RfqFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar RFQ dalam cakupan; saringan status, paket, periode, cari | `ProcurementRfq : Read` | `RfqQuery` | `ApiResponse<PagedResult<RfqListItem>>` | 200, 422 |
| `GET` | `/eligible-vendors` | Vendor layak semua kategori paket | `ProcurementRfq : Create` | `packageId` | `ApiResponse<List<EligibleVendorResponse>>` | 200, 400, 404 |
| `POST` | `/` | Buat RFQ draf | `ProcurementRfq : Create` | `CreateRfqRequest` | `ApiResponse<RfqResponse>` | 201, 400, 404, 409 (`128`, `129`), 422 (`130`, `131`) |
| `GET` | `/{id}` | Detail, undangan, ringkasan penawaran | `ProcurementRfq : Read` | — | `ApiResponse<RfqResponse>` | 200, 404 |
| `GET` | `/{id}/history` | Riwayat RFQ (delta D-1) | `ProcurementRfq : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `GET` | `/{id}/document` | Dokumen RFQ PDF tanpa harga | `ProcurementRfq : Read` | — | Berkas `application/pdf` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf: batas waktu dan seluruh undangan | `ProcurementRfq : Update` | `UpdateRfqRequest` | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (`090`, `128`, `129`), 422 (`130`, `131`) |
| `POST` | `/{id}/send` | Kirim; nomor `RFQ-…`; paket `RFQ_OPEN` | `ProcurementRfq : Send` | `RfqStatusActionRequest` + header `Idempotency-Key` | `ApiResponse<RfqResponse>` | 200, 400, 403, 404, 409 (`090`, `128`, `129`), 422 (`130`..`132`) |
| `POST` | `/{id}/extend-deadline` | Perpanjang sebelum lewat | `ProcurementRfq : Update` | `ExtendRfqDeadlineRequest` | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (`090`, `128`), 422 (`132`, `148`) |
| `POST` | `/{id}/close` | Tutup; paket `EVALUATION` | `ProcurementRfq : Close` | `RfqStatusActionRequest` + header `Idempotency-Key` | `ApiResponse<RfqResponse>` | 200, 404, 409 (`090`, `128`) |
| `POST` | `/{id}/fail` | Nyatakan gagal; paket `READY_FOR_RFQ` | `ProcurementRfq : Close` | `FailRfqRequest` + header `Idempotency-Key` | `ApiResponse<RfqResponse>` | 200, 400, 404, 409 (`090`, `128`), 422 (`148`) |

Contoh buat: `POST /procurement-rfqs` body `{ "packageId": "…", "deadline": "2027-04-10T16:00:00+07:00", "invitations":
[{ "supplierId": "…" }, { "supplierId": "…", "restrictedReason": "Satu-satunya distributor resmi" }] }` → 201, `status:
"DRAFT"`, `rfqNumber: null`. Contoh perpanjang: `POST /{id}/extend-deadline` body `{ "newDeadline": "2027-04-12T16:00:00",
"reason": "Libur nasional", "expectedRowVersion": "…" }` → `deadline: "2027-04-12T09:00:00+00:00"`, `extensionCount: 1`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -c Release --no-incremental` (dua kali: sebelum dan sesudah perbaikan D-14) | 0 error, 620 warning (= baseline); 0 warning dari berkas yang diubah | `PASS` | `build-ps009.log`, `build-ps009b.log` scratchpad sesi |
| QBE Strict, 7 berkas (dua kali) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps009.json` scratchpad sesi |
| Uji runtime putaran 1 (`https://localhost:7185` → `QuilvianNewDevSukma` @ `100.90.85.125`) | 24/25 `PASS`; `T-10` `FAIL` | Temuan | Bagian 5.2 |
| Uji runtime putaran 2, setelah perbaikan | **25/25 `PASS`** | `PASS` | `ps009.results.json` scratchpad sesi |
| Pembersihan (dua putaran) | Hapus lunak satu transaksi per putaran; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali tidak aktif/`Draft`, 0 matriks uji hidup, 0 RFQ uji hidup | `PASS` | Bagian 5.4 |

**Fixture (`TEST-PBJ PS009`, lewat API SuperAdmin; dipasang ulang tiap putaran).** Unit IGD, Pengadaan, dan Lain; enam akun
`Employee` tanpa role: pemohon IGD, verifikator, penyetuju (kotak masuk), Tim Pengadaan (`ProcurementPackage` lengkap +
`ProcurementRfq : Read, Create, Update, Send, Close`), pengelola vendor (`ProcurementVendor : Read, Update, Restrict`), dan
pembaca RFQ di unit Lain (`ProcurementRfq : Read` saja). Kategori uji "Alat Kesehatan" (K2) di samping UMUM; dua barang STOCK
(kursi roda UMUM, troli K2). Empat supplier lewat Master Data: V1 dan V4 melayani UMUM + K2, V2 hanya UMUM, V3 UMUM + K2 dan
Dibatasi. Satu PR IGD dua baris `APPROVED` lewat `Wfl` uji `PBJ-PR`; paket P1 (dua barang, dua kategori) disetujui lewat `Wfl`
uji `PBJ-PKT-PERSIAPAN`; paket P2 tetap `DRAFT`. Konfigurasi `Wfl` uji (`SpecificUser` = penyetuju) bertanda `DATA UJI PBJ PS009`.

### 5.1 Skenario runtime (putaran 2)

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementRfq : Read, Create, Update, Send, Close` terdaftar di registry Akses Role | `PASS` | — |
| `F-01` | PR dua baris `APPROVED`; P1 `READY_FOR_RFQ` lewat `Wfl` (dua kategori); P2 `DRAFT`; V3 Dibatasi | `PASS` | `PR-000037`, `PKT-000005` |
| `T-01` | `AT-PS-21` (daftar): `eligible-vendors` P1 = V1, V3 (`isRestricted`, peringatan "Dibatasi sampai dicabut: …"), V4; V2 tidak muncul | `PASS` | 200 |
| `T-02` | `AT-PS-20`: buat RFQ untuk paket `DRAFT` → 409 `PBJ-VAL-129` "RFQ baru dapat dikirim setelah persiapan disetujui." | `PASS` | 409 |
| `T-03` | `AT-PS-21` (dipaksa): undang V2 → 422 `PBJ-VAL-130` "… tidak layak untuk kategori … Alat Kesehatan …: Vendor tidak melayani kategori ini." | `PASS` | 422 |
| `T-04` | `AT-PS-22`: undang V3 tanpa alasan → 422 `PBJ-VAL-131` "… sedang dibatasi. Tuliskan alasan memilihnya." | `PASS` | 422 |
| `T-05` | Buat tanpa batas waktu → 400 | `PASS` | 400 |
| `T-06` | Buat draf P1 (V1, V3 beralasan; batas `2026-11-30T15:10:06` tanpa zona) → 201 `DRAFT` tanpa nomor; tersimpan `08:10:06Z` (WIB − 7 jam); V3 `wasRestricted` | `PASS` | 201 |
| `T-07` | RFQ kedua saat draf terbuka → 409 `PBJ-VAL-128` "Paket ini masih memiliki RFQ berstatus Draf. …" | `PASS` | 409 |
| `T-08` | Buka ulang P1 → `DRAFT`; RFQ draf → `CANCELLED` dengan riwayat `CANCEL` (sisa `BE-PBJ-PS-008` D-6); kirim RFQ itu → 409 `PBJ-VAL-128` "… RFQ berstatus Dibatalkan." | `PASS` | 200 / 409 |
| `F-02` | P1 diajukan ulang dan disetujui lagi → `READY_FOR_RFQ` | `PASS` | — |
| `T-09` | Ubah draf: batas berzona `+07:00`, V4 dilepas → 200, dua undangan; versi basi → 409 `PBJ-VAL-090` | `PASS` | 200 / 409 |
| `T-10` | Kirim tanpa `ProcurementRfq : Send` → 403; Tim Pengadaan → 200 `SENT`, `RFQ-000003`, paket `RFQ_OPEN`; kunci idempoten sama → 200 nomor sama; kunci lain → 409 `PBJ-VAL-128` | `PASS` | 403 / 200 / 200 / 409 |
| `T-11` | Pembaca RFQ unit Lain (tanpa cakupan paket): detail → 404; daftar → 0 baris | `PASS` | 404 / 200 |
| `T-12` | `AT-PS-24` (sebelum lewat): tanpa alasan → 422 `PBJ-VAL-148`; batas baru lebih awal → 422 `PBJ-VAL-132`; sah → 200, batas baru di RFQ (dua undangan), `extensionCount` 1, riwayat `DEADLINE_EXTEND` beralasan "Libur nasional (uji)" | `PASS` | 422 / 422 / 200 |
| `T-13` | Tutup sebelum batas lewat dan belum ada balasan → 409 `PBJ-VAL-128` | `PASS` | 409 |
| `T-14` | `AT-PS-24` (sesudah lewat; ditunggu ± 4 menit sungguhan): perpanjang → 422 `PBJ-VAL-132`; `isDeadlinePassed` true | `PASS` | 422 |
| `T-15` | Tutup setelah batas lewat → 200 `CLOSED`, `closedAt` terisi, paket `EVALUATION` | `PASS` | 200 |
| `T-16` | `AT-PS-35` (gagal): tanpa alasan → 422 `PBJ-VAL-148`; dengan alasan → `FAILED`, alasan tersimpan, paket `READY_FOR_RFQ` | `PASS` | 422 / 200 |
| `T-17` | `AT-PS-35` (ulang): RFQ baru ke V4 + V1 dikirim → `RFQ-000004` ≠ `RFQ-000003`; RFQ lama tetap `FAILED`; paket `RFQ_OPEN`; detail paket memuat tiga RFQ (`SENT`, `FAILED`, `CANCELLED`) | `PASS` | 200 |
| `T-18` | Daftar per paket = 3; saring `FAILED` + cari nomor → RFQ lama; metadata lima status | `PASS` | 200 |
| `T-19` | Dokumen RFQ → 200 `application/pdf`, berkas diawali `%PDF` (± 39 KB) | `PASS` | Lihat catatan |
| `T-20` | Respons detail RFQ tanpa field harga (`hps`, `price`, `amount`, `total`, `tax`) | `PASS` | Daftar field |
| `T-21` | Riwayat RFQ: `CREATE`, `UPDATE`, `SEND`, `DEADLINE_EXTEND`, `CLOSE`, `FAIL`; riwayat paket: `REOPEN`, `SEND`, `CLOSE`, `FAIL` | `PASS` | — |
| `T-22` | Gagal langsung dari `SENT` → `FAILED`; paket `RFQ_OPEN` → `READY_FOR_RFQ` | `PASS` | 200 |

**Catatan `T-19`.** Pembaca teks PDF (`pypdf`) tidak terpasang di mesin uji, sehingga isi teks PDF tidak diperiksa mesin. Bahwa
dokumen tanpa HPS, harga, dan nama vendor lain dijamin struktur: `ProcurementRfqDocumentData` dan
`ProcurementRfqDocumentItem` tidak punya field harga maupun undangan, dan query pengisinya hanya memilih nomor, paket, jenis,
waktu, barang, spesifikasi, jumlah, satuan, dan kriteria.

### 5.2 Temuan putaran 1 dan perbaikannya

Putaran 1 (nomor `RFQ-000001`/`000002`, `PKT-000004`): 24/25 `PASS`. `T-10` gagal: mengirim ulang RFQ yang sudah `SENT` dengan
kunci idempoten lain dijawab 409 **`PBJ-VAL-129`** "RFQ baru dapat dikirim setelah persiapan disetujui.", karena status paket
(`RFQ_OPEN`) diperiksa sebelum status RFQ. Pesan itu menyesatkan pengguna yang persiapannya sudah disetujui. Perbaikan: status
RFQ diperiksa lebih dulu (delta D-14). Build dan QBE diulang, fixture putaran 1 dibersihkan, lalu seluruh skenario diulang dari
awal pada putaran 2. Pesan `T-07` juga dirapikan ("RFQ draf berstatus Draf" → "RFQ berstatus Draf. Ubah atau kirim draf itu
lebih dulu.").

### 5.3 Basis data uji

Atas permintaan pemilik, `DefaultConnection` di `appsettings.Development.json` (tidak dilacak Git) dipindah ke host
`100.90.85.125`. Dua nama yang sempat disebut (`QuilvianNewDevSukma1`, `QuilvianNewDevSukma 1`) tidak ada di server
(`FATAL: database "…" does not exist`); dari tangkapan koneksi DBeaver pemilik, nama yang benar `QuilvianNewDevSukma`. Pemeriksaan
kesiapan (baca saja): migration Pengadaan sampai `AddProcurementSourcing` terpasang; data master Pengadaan, akun acuan, dan
definisi `Wfl` ada. **Tujuh migration modul lain tertunda** (Benefit ×3, layanan HR, kredensial, `AddLabOrderPlannedDateAndReschedule`,
`AddChartOfAccountReportClassification`) dan tidak dijalankan; uji Pengadaan tidak menyentuh tabel yang terdampak.

### 5.4 Pembersihan (per putaran)

| Tabel | Baris |
| --- | --- |
| `PrcRfqInvitation` / `PrcRfq` | 6 / 3 dihapus lunak |
| `PrcAttachment`, `PrcPackageChecklistItem` | 1, 1 dihapus lunak |
| `PrcPackageItemSource` / `PrcPackageItem` / `PrcPackage` | 3 / 3 / 2 dihapus lunak |
| `PrcPurchaseRequestLine` / `PrcPurchaseRequest` | 3 dilepas lalu dihapus lunak / 2 dihapus lunak |
| `PrcVendorCategory` / `PrcVendorProfile` / `MstSupplier` | 7 / 4 / 4 dihapus lunak |
| `MstProcurementItem`, `MstProcurementItemCategory` | 2, 1 dihapus lunak |
| `SysAccessPolicy`, `MstEmployee`, `MstPosition`, `MstDepartment` | 35, 6, 6, 3 dihapus lunak; kode unit diberi akhiran `-DEL-<run>` |
| `AspNetUsers` | 6 nonaktif + lockout |
| `MstApprovalMatrix` uji | Dihapus lunak; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali `IsActive = false`, `Draft`; 0 matriks uji hidup |

Yang sengaja tidak dihapus: `PrcDocumentHistory`, instance `Wfl` PR dan paket uji, nomor `PR-000035`..`000038`,
`PKT-000004`..`000005`, `RFQ-000001`..`000004`, dua berkas fisik lampiran uji di `App_Data`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-20` RFQ saat persiapan belum disetujui → 409 `PBJ-VAL-129` | Terpenuhi | `T-02` (jalur buat; draf tidak dapat ada pada paket yang belum disetujui, D-14) |
| `AT-PS-21` vendor tidak layak satu kategori tidak muncul; dipaksa → 422 `PBJ-VAL-130` | Terpenuhi | `T-01`, `T-03` |
| `AT-PS-22` vendor Dibatasi tanpa alasan → 422 `PBJ-VAL-131` | Terpenuhi | `T-04` |
| `AT-PS-24` perpanjang sebelum lewat → batas baru semua undangan + riwayat; sesudah → 422 `PBJ-VAL-132` | Terpenuhi | `T-12`, `T-14`, `T-21` |
| `AT-PS-35` RFQ gagal tersimpan, paket `READY_FOR_RFQ`, RFQ ulang bernomor baru | Terpenuhi | `T-16`, `T-17` |
| Cakupan kartu: metadata, daftar, vendor layak, buat/ubah draf, kirim, perpanjang, tutup, gagal, PDF tanpa HPS | Terpenuhi | `T-01`..`T-22` |
| Zona waktu batas waktu (`NFR-005`) | Terpenuhi | `T-06` (tanpa zona = WIB), `T-09` (berzona) |
| Sisa `BE-PBJ-PS-008` D-6: buka ulang membatalkan RFQ terbuka | Terpenuhi untuk RFQ `DRAFT` | `T-08`. RFQ `SENT` tidak dapat dibatalkan lewat buka ulang karena paket `RFQ_OPEN` tidak termasuk status yang boleh dibuka ulang |
| Laporan | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Basis data uji kini di host `100.90.85.125`. Server pengguna di 7184 memakai `appsettings.Development.json` yang sama, sehingga ikut pindah setelah dimulai ulang. Tujuh migration modul lain belum terpasang di sana (bagian 5.3); layar modul itu dapat menjawab 500 (`42703`) sampai migration dijalankan pemiliknya |
| Masalah yang diketahui | Kop dokumen RFQ tanpa nama rumah sakit (D-7) — menunggu keputusan pemilik. Penawaran RFQ gagal tetap `RECORDED` (D-11): `BE-PBJ-PS-010`, `012`, `013` wajib menghitung hanya penawaran RFQ yang belum `FAILED`/`CANCELLED`. Isi teks PDF belum diperiksa mesin (`T-19`) |
| Risiko tersisa | Nomor `RFQ` dialokasikan sebelum simpan; bila simpan gagal (mis. bentrok versi), nomor hangus (`DEC-PLT-008`). Batas waktu dibandingkan dengan jam server UTC; jam server yang melenceng menggeser keputusan "sudah lewat" |
| Perubahan sampingan | `appsettings.Development.json` (tidak dilacak Git) diganti atas permintaan pemilik; salinan lama di scratchpad sesi. Di basis data uji: fixture dua putaran dihapus lunak; dua definisi `Wfl` dikembalikan |
| Status Git | Belum di-commit. Baru: `ProcurementRfqsController.cs`, `ProcurementRfqService.cs`, `ProcurementRfqDocumentService.cs`, `RfqDtos.cs`, laporan ini. Diubah: `ProcurementPackageService.cs`, `PackageDtos.cs`, DI, roadmap backend, traceability, `MODULE-STATUS.md` |
| Langkah berikutnya | `BE-PBJ-PS-010` (pencatatan penawaran: waktu terima, `IsLate`, PPN, harga akhir) — gelombang 9. `FE-PBJ-PS-001`..`003` boleh mulai paralel |
