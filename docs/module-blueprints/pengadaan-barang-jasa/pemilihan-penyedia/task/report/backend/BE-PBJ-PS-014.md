# Laporan Perubahan Backend — `BE-PBJ-PS-014`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-014` |
| Judul | Nomor PO dan ringkasan untuk PR |
| Slice | `MVP-PS3` — paket berakhir "Sudah dipesan" dan unit peminta melihat paketnya (`04-prd-to-mvp.md` FR-PS-050, 051) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-014`, gelombang 13 |
| Trace | `PBJ-DEC-011`, `079`, `080`; `PBJ-ASM-009`; FR-PS-050, 051; `PBJ-PS-API` §Procurement Package (`purchase-order`, `request-summary`); `PBJ-PS-STATE` 1.1 bagian 1; `PBJ-PS-VAL` `PBJ-VAL-090`, `128`, `145`, `146`; `PBJ-PS-INT` 1.1 §2 (layar PR); `PBJ-PS-PERM` bagian 2–3; `AT-PS-50`, `51`; `UAT-PS-11`, `12`; sisa `BE-PBJ-PS-013` (cabut sesudah PO) |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-013` ✅ |
| Klasifikasi | `STANDARD` — skor 6: berkas diperiksa > 10 (1), berkas diubah 4 (1), logika menengah: status, nomor unik antar paket, cakupan PR (1), kontrak API baru (1), data sensitif harga harus tertutup pada ringkasan (1), integrasi layar `perencanaan-permintaan` (1) |
| Task mode | `BACKEND` (pemilik menjawab "lanjutkan" atas tawaran `BE-PBJ-PS-014`, 30 November 2026) |
| Wewenang database | Tanpa migration (kolom `PurchaseOrderNumber`, `PurchaseOrderRecordedAt`, `PurchaseOrderRecordedByUserId` dan index unik `IX_PrcPackage_PurchaseOrderNumber` sudah ada sejak `BE-PBJ-PS-004`). Uji runtime, SQL konfigurasi `Wfl` uji, dan pembersihan atas konfirmasi terpisah pemilik, 30 November 2026: "Ya, jalankan dan bersihkan". Basis data uji `QuilvianNewDevSukma` di host `100.90.85.125` |
| Target tulis | `Sourcing/Services/ProcurementPackageOrderService.cs` (baru); `Sourcing/Controllers/ProcurementPackagesController.cs`, `Sourcing/DTOs/PackageDtos.cs`, DI |
| Model | Claude Opus 5.5 |
| Branch / commit | Backend `sukmagp` @ `fdbff1de` (`BE-PBJ-PS-009`..`013` sudah di-commit pemilik). Frontend `sukmagpV2` @ `3e5386679` |
| Tanggal | 30 November 2026 |
| Status | ✅ **SELESAI.** Nomor PO BLM dapat dicatat pada paket yang penetapannya sudah disetujui; paket menjadi `ORDERED`; nomor yang sudah dipakai paket lain ditolak dengan nomor paket pemakainya; penetapan tidak dapat dicabut setelah nomor PO dicatat. Unit peminta membaca ringkasan paket per baris PR tanpa harga. Build Release 0 error; QBE Strict `PASS` 4 berkas; uji runtime putaran 2: 13/14 skenario utama `PASS` + uji susulan `T-11b` `PASS` (satu butir `T-11` gagal karena hak akses fixture skrip, perilaku aplikasi benar — bagian 5); fixture dan empat konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing`; membaca `PrcPurchaseRequest` dan `PrcPurchaseRequestLine` milik `ProcurementManagement / Request` (read-only, `PBJ-PS-INT` §2) |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`) |
| Keberlakuan | `NEW CODE` untuk `ProcurementPackageOrderService.cs` dan dua endpoint; `TOUCHED LEGACY` untuk `ProcurementPackagesController.cs`, `PackageDtos.cs`, DI |
| Arketipe endpoint | Transaksi — aggregate ber-lifecycle: perpindahan status lewat `POST /{id}/purchase-order` (`AWARDED` → `ORDERED`); `GET /request-summary` adalah sub-surface baca untuk audiens lain (layar PR); tanpa `GET /options`, `PATCH /{id}/status`, `DELETE /{id}` |
| Akses | `ProcurementPackage : RecordOrder` (catat PO), `ProcurementPackage : ReadSummary` (ringkasan). Cakupan ringkasan: PR dalam unit penempatan pengguna, PR yang dibuat pengguna itu sendiri, atau semua unit bila memegang `ProcurementPackage : ReadAllUnits`. Catat PO memakai cakupan paket yang sama dengan endpoint paket lain (404 di luar cakupan). Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-004`, `QBE-TXN-001` |
| Hasil checker | QBE Strict `PASS` (4 berkas, 0 temuan) |

## 1. Masalah yang diselesaikan

Setelah `BE-PBJ-PS-013`, paket berhenti di `AWARDED`. PO dibuat di BLM di luar sistem (`PBJ-ASM-009`), sehingga sistem perlu
mencatat nomornya agar paket dianggap "Sudah dipesan" dan menjadi titik serah ke `kontrak-pelaksanaan`. Satu nomor PO hanya boleh
dipakai satu paket (`PBJ-DEC-011`). Contoh `AT-PS-50`: Andi mencatat PO-2026-0412 pada PKT-000012. Bila ia salah ketik dan mencatat
nomor yang sama pada PKT-000013, sistem menolak dengan pesan "Nomor PO PO-2026-0412 sudah tercatat pada paket PKT-000012."

Unit peminta juga perlu tahu nasib permintaannya tanpa melihat harga (`PBJ-DEC-079`, `080`). Contoh: Rina (IGD) membuka PR
PR-000050 dan melihat baris kursi roda sudah masuk PKT-000014, vendor terpilih PT Sehat Medika, status "Sudah Dipesan" dengan
nomor PO-nya. Ia tidak melihat HPS, harga penawaran, atau nilai penetapan.

## 2. Aturan yang dibangun

| Langkah | Syarat | Bila dilanggar |
| --- | --- | --- |
| Catat PO — cakupan | Paket dalam cakupan pengguna pada resource `ProcurementPackage` | 404 |
| Catat PO — isi | Nomor wajib, spasi di awal dan akhir dibuang, paling banyak 50 karakter | 400 "Nomor PO wajib diisi." / 400 validasi model |
| Catat PO — status | Paket `AWARDED` (penetapan disetujui); paket `ORDERED` sudah final | 409 `PBJ-VAL-146` untuk status sebelum `AWARDED`; 409 `PBJ-VAL-128` "Nomor PO paket ini sudah tercatat (…)." |
| Catat PO — versi data | `expectedRowVersion` sama dengan versi paket | 409 `PBJ-VAL-090` |
| Catat PO — nomor unik | Nomor belum dipakai paket lain yang tidak dihapus; pembanding tidak peka huruf besar/kecil; index unik `IX_PrcPackage_PurchaseOrderNumber` menahan balapan dua pencatat | 409 `PBJ-VAL-145` "Nomor PO {nomor} sudah tercatat pada paket {paket}." |
| Catat PO — hasil | Nomor, waktu (UTC), dan pencatat disimpan; paket `ORDERED`; versi data baru; riwayat `RECORD_ORDER` `AWARDED` → `ORDERED` dengan cuplikan nomor PO; log audit tanpa nomor PO dan tanpa harga | — |
| Cabut sesudah PO | Jalur `BE-PBJ-PS-013`: penetapan tidak dapat dicabut bila nomor PO tercatat atau paket `ORDERED` | 409 `PBJ-VAL-146` |
| Ringkasan — cakupan | PR ada dan tidak dihapus; PR milik unit penempatan pengguna, atau dibuat pengguna itu, atau pengguna memegang `ReadAllUnits` | 404 "Permintaan pembelian tidak ditemukan atau di luar cakupan Anda."; 400 bila `purchaseRequestId` kosong |
| Ringkasan — isi | Satu baris per baris PR yang sudah berpaket, urut nomor baris: nama barang, nomor dan judul paket, status dan labelnya, vendor dari penetapan `APPROVED`, nomor PO dan waktu catat. Tidak ada field harga | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu task; `api-contract.md` §Procurement Package (`purchase-order`, `request-summary`, contoh respons Rina); `state-transition-matrix.md`
bagian 1; `validation-matrix.md` (`PBJ-VAL-145`, `146`); `integration-contract.md` §2 (layar PR); `permission-audit-matrix.md`
bagian 2–3 (Unit Peminta hanya `ReadSummary`); `acceptance-test-matrix.md` (`AT-PS-50`, `51`); `04-prd-to-mvp.md` (`UAT-PS-11`,
`12`); `02-backend-architecture.md` (`ProcurementPackageService`, `RecordPurchaseOrderRequest`). Source: `PrcPackage` dan
konfigurasi EF (index unik nomor PO terfilter tidak dihapus); `ProcurementPackageService` (`IsInScopeAsync`, `GetByIdAsync`,
`LabelOf`); `ProcurementDataScopeService`; `ProcurementDocumentHistoryWriter`; `ProcurementPermissions` (`RecordOrderAction`,
`ReadSummaryAction`); `ProcurementDocumentHistoryActions.RecordOrder`; `ProcurementAwardService.RevokeAsync`; `PrcPurchaseRequest`,
`PrcPurchaseRequestLine`, `PrcPackageAward`, `MstSupplier`, `MstProcurementItem`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementPackageOrderService.cs` | Baru | `RecordPurchaseOrderAsync` (catat nomor PO) dan `GetRequestSummaryAsync` (ringkasan untuk layar PR) |
| `Areas/Corporate/ProcurementManagement/Sourcing/Controllers/ProcurementPackagesController.cs` | Diperbarui | Dua endpoint (bagian 4); service baru di konstruktor |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/PackageDtos.cs` | Diperbarui | `RecordPurchaseOrderRequest`, `PackageRequestSummary` |
| `Areas/Corporate/ProcurementManagement/ProcurementManagementServiceCollectionExtensions.cs` | Diperbarui | `ProcurementPackageOrderService` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint kontrak; detail paket sudah memuat `purchaseOrderNumber` dan `purchaseOrderRecordedAt` sejak `BE-PBJ-PS-005` |
| Database | Tanpa migration. Menulis `PrcPackage` (nomor PO, waktu, pencatat, status, versi) dan `PrcDocumentHistory` (`PBJ_PACKAGE`, `RECORD_ORDER`). Ringkasan hanya membaca |
| Akses Role | Aksi baru tampil di layar Akses Role: `ProcurementPackage : RecordOrder` ("Record Purchase Order") dan `ReadSummary` ("Read Procurement Package Summary") |
| Keamanan/Auth | Ringkasan tidak membawa field harga (dibuktikan `T-01`, `T-10`); Unit Peminta tanpa `ProcurementPackage : Read` tetap 403 pada detail paket; log server tanpa angka harga (`T-12`) |

**Selisih terhadap desain (delta), dicatat apa adanya.**

| # | Desain | Yang dibangun | Alasan |
| ---: | --- | --- | --- |
| D-1 | Arsitektur: "catat nomor PO" bagian dari `ProcurementPackageService` | Service tersendiri `ProcurementPackageOrderService` di folder yang sama | `ProcurementPackageService` sudah memuat draf, baris PR, riwayat, dan saringan; pola pemecahan per kelompok aksi sama dengan `ProcurementPackagePreparationService` dan `ProcurementPackageApprovalService` |
| D-2 | Kontrak: respons `List<PackageRequestSummary>` (nomor paket, status, vendor terpilih) | Nama DTO sama; field ditambah `itemName`, `packageTitle`, `statusLabel`, `awardedSupplierId`, `purchaseOrderNumber`, `purchaseOrderRecordedAt` | `UAT-PS-11`: unit peminta melihat paket "Sudah dipesan"; layar PR butuh label dan nama barang per baris. Tidak ada field harga |
| D-3 | Kontrak: ringkasan "untuk baris PR milik unit pengguna" | PR dalam unit penempatan pengguna, PR buatan pengguna itu sendiri, atau semua unit bila memegang `ProcurementPackage : ReadAllUnits` | Pola cakupan `PBJ-DEC-020` yang dipakai dokumen PBJ lain; pembuat PR yang pindah unit tetap dapat melihat PR-nya |
| D-4 | VAL: nomor PO ganda → 409 `PBJ-VAL-145` | Ditambah: catat ulang pada paket `ORDERED` → 409 `PBJ-VAL-128` (status final) | STATE bagian 1: `ORDERED` status akhir pemilihan-penyedia; pencatatan ulang adalah transisi tidak sah, bukan nomor ganda |
| D-5 | — | Nomor lebih dari 50 karakter ditolak oleh validasi model ASP.NET (`[MaxLength(50)]`) dengan pesan bawaan berbahasa Inggris | Konvensi DTO Sourcing (26 atribut `[MaxLength]` tanpa `ErrorMessage`); service tetap memeriksa batas yang sama sebagai penjaga kedua |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement Package

Base URL: `api/v1/corporate/procurement-management/procurement-packages` — **tersedia**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/purchase-order` | Catat nomor PO BLM; paket `AWARDED` → `ORDERED` | `ProcurementPackage : RecordOrder` | `RecordPurchaseOrderRequest` | `ApiResponse<PackageResponse>` | 200, 400, 403, 404, 409 (`090`, `128`, `145`, `146`) |
| `GET` | `/request-summary` | Ringkasan paket per baris PR untuk layar PR; tanpa harga | `ProcurementPackage : ReadSummary` | `purchaseRequestId` (query, wajib) | `ApiResponse<List<PackageRequestSummary>>` | 200, 400, 403, 404 |

`RecordPurchaseOrderRequest`:

| Field | Tipe | Wajib | Batas | Keterangan |
| --- | --- | --- | --- | --- |
| `purchaseOrderNumber` | string | Ya | ≤ 50 karakter setelah spasi dibuang | Nomor PO dari BLM; unik antar paket, tidak peka huruf besar/kecil |
| `expectedRowVersion` | Guid | Ya | — | Versi paket yang terakhir dibaca |

Contoh catat PO: `POST /procurement-packages/{id}/purchase-order` body `{ "purchaseOrderNumber": "PO-2026-0412",
"expectedRowVersion": "…" }` → 200, `status: "ORDERED"`, `statusLabel: "Sudah Dipesan"`, `purchaseOrderNumber: "PO-2026-0412"`.
Nomor yang sama pada paket lain → 409 `{ "message": "Nomor PO PO-2026-0412 sudah tercatat pada paket PKT-000012.", "data": { "code":
"PBJ-VAL-145" } }`.

Contoh ringkasan untuk Rina (IGD): `GET /procurement-packages/request-summary?purchaseRequestId=…` → 200
`[{ "purchaseRequestLineNo": 1, "itemName": "Kursi roda", "packageNumber": "PKT-000014", "status": "ORDERED", "statusLabel":
"Sudah Dipesan", "awardedSupplierName": "PT Sehat Medika", "purchaseOrderNumber": "PO-2026-0412", … }]`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -c Release` | Build succeeded, 0 error; tidak ada warning dari empat berkas yang diubah | `PASS` | Keluaran task build scratchpad sesi |
| QBE Strict, 4 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps014.json` scratchpad sesi |
| Uji runtime putaran 1 | Berhenti setelah `F-01` (`PASS`): skrip mencetak karakter "→" ke stdout ber-encoding cp1252 (`UnicodeEncodeError`) | Kesalahan skrip | Dibersihkan; diulang dengan `PYTHONIOENCODING=utf-8` |
| Uji runtime putaran 2 (`https://localhost:7185` → `QuilvianNewDevSukma` @ `100.90.85.125`) | **13/14 `PASS`**; `T-11` `FAIL` pada satu butir (lihat catatan di bawah tabel 5.1) | `PASS` dengan catatan | `ps014.results.json` scratchpad sesi |
| Uji susulan `T-11b` (fixture putaran 2 yang masih hidup) | `PASS` | `PASS` | `ps014.results.json` |
| Pembersihan (tiap putaran) | Hapus lunak; empat definisi `Wfl` kembali tidak aktif/`Draft`, 0 matriks uji hidup, 0 paket/komitmen uji hidup | `PASS` | Bagian 5.2 |

**Fixture putaran 2 (`TEST-PBJ PS014`, lewat API).** Unit IGD, Rawat Inap, Pengadaan; lima akun `Employee` tanpa role: pemohon IGD
dan pemohon Rawat Inap (Unit Peminta: `ProcurementRequest` + `ProcurementPackage : ReadSummary` saja), verifikator, penyetuju (kotak
masuk + baca paket/penetapan/pagu), Tim Pengadaan (paket lengkap termasuk `RecordOrder`, `ReadAllUnits`, `ReadPrice`; RFQ; penawaran;
`ProcurementPackageAward : Read, Submit, Revoke`; vendor; pagu). Pagu IGD 2027 · Operasional · Umum Rp 100.000.000 disetujui lewat
`Wfl` uji `PBJ-PAGU`. `PR-000050` IGD dua baris (kursi roda 4, troli obat 2) `APPROVED`. `PKT-000014` (kursi roda, HPS Rp 11.400.000)
dan `PKT-000015` (troli, HPS Rp 3.000.000), metode Penunjukan Langsung contoh; `RFQ-000013`, `RFQ-000014` ke dua vendor; V1 terendah
ditetapkan dan disetujui lewat `Wfl` uji `PBJ-PKT-PENETAPAN`.

### 5.1 Skenario runtime (putaran 2)

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementPackage : RecordOrder` dan `ReadSummary` terdaftar di registry Akses Role | `PASS` | — |
| `F-01` | PR IGD dua baris `APPROVED`; `PKT-000014` penetapan V1 disetujui → `AWARDED`, satu komitmen pagu IGD; `PKT-000015` di `EVALUATION` | `PASS` | — |
| `T-01` | Unit Peminta (hanya `ReadSummary`) membaca ringkasan PR-nya → 200, dua baris urut nomor baris: `PKT-000014` "Penyedia Ditetapkan" vendor V1, `PKT-000015` "Evaluasi" tanpa vendor; nomor PO kosong; tidak ada field harga; detail paket tetap 403 | `PASS` | 200 / 403 |
| `T-02` | `AT-PS-51`: catat PO pada paket `EVALUATION` dan `AWARD_PENDING_APPROVAL` → 409 `PBJ-VAL-146` "Nomor PO hanya dicatat setelah penetapan disetujui, dan penetapan tidak dapat dicabut setelah PO dicatat." | `PASS` | 409 / 409 |
| `T-03` | Catat PO tanpa `RecordOrder` (penyetuju dengan `Read`/`ReadAllUnits`/`ReadPrice`; Unit Peminta) → 403; paket tetap `AWARDED` | `PASS` | 403 / 403 |
| `T-04` | Nomor kosong → 400 "Nomor PO wajib diisi."; 51 karakter → 400 (validasi model); versi basi → 409 `PBJ-VAL-090`; paket tetap tanpa nomor PO | `PASS` | 400 / 400 / 409 |
| `T-05` | Catat nomor berspasi → 200; paket `ORDERED` "Sudah Dipesan"; nomor tanpa spasi, waktu UTC, dan pencatat (akun Tim Pengadaan) tersimpan di DB; riwayat `RECORD_ORDER` `AWARDED` → `ORDERED`, cuplikan hanya nomor PO | `PASS` | 200 + DB |
| `T-06` | Catat PO lagi pada paket `ORDERED` → 409 `PBJ-VAL-128` "Nomor PO paket ini sudah tercatat (…)."; nomor tetap yang pertama | `PASS` | 409 |
| `T-07` | Sisa `BE-PBJ-PS-013`: cabut penetapan sesudah nomor PO → 409 `PBJ-VAL-146`; penetapan tetap `APPROVED`, komitmen tetap aktif, paket `ORDERED` | `PASS` | 409 + DB |
| `T-08` | `AT-PS-50`: `PKT-000015` disetujui → `AWARDED`; nomor PO `PKT-000014` dicatat di `PKT-000015` dalam huruf kecil dan persis → 409 `PBJ-VAL-145` "Nomor PO po-ps014-… sudah tercatat pada paket PKT-000014."; `PKT-000015` tetap `AWARDED` | `PASS` | 409 / 409 |
| `T-09` | Nomor lain pada `PKT-000015` → 200 `ORDERED` | `PASS` | 200 |
| `T-10` | Ringkasan Unit Peminta sesudah PO: kedua baris `ORDERED` "Sudah Dipesan", nomor PO dan waktu catat tampil, vendor V1; tidak ada field harga | `PASS` | 200 |
| `T-11` | Cakupan: Unit Peminta unit lain → 404; tanpa `ReadSummary` (verifikator) → 403; PR tidak ada → 404; tanpa `purchaseRequestId` → 400 — semua sesuai. Butir Tim Pengadaan → 403, bukan 200 | `FAIL` (skrip) | 404 / 403 / 404 / 400; Tim Pengadaan 403 |
| `T-11b` | Uji susulan: Tim Pengadaan (unit Pengadaan) diberi `ReadSummary` + `ReadAllUnits` lewat Akses Role → ringkasan PR IGD 200, dua baris `ORDERED` | `PASS` | 200 |
| `T-12` | Log server tanpa angka harga paket | `PASS` | — |

**Catatan `T-11`.** Fixture skrip tidak memberi Tim Pengadaan aksi `ProcurementPackage : ReadSummary`, padahal skrip mengharapkan
200. Jawaban 403 adalah perilaku yang benar: `ReadSummary` aksi tersendiri di layar Akses Role, dan `PBJ-PS-PERM` bagian 3 tidak
mencantumkannya untuk Tim Pengadaan. Jalur yang ingin dibuktikan butir itu (cakupan semua unit lewat `ReadAllUnits`) dibuktikan
`T-11b` dengan fixture yang sama sebelum dibersihkan. Empat butir lain `T-11` lulus.

### 5.2 Pembersihan (putaran 2)

| Tabel | Baris |
| --- | --- |
| `PrcBudgetCommitment` / `PrcPackageAward` / `PrcBudget` | 2 / 2 / 1 dihapus lunak |
| `PrcQuotationLine` / `PrcQuotation` / `PrcRfqInvitation` / `PrcRfq` | 4 / 4 / 4 / 2 dihapus lunak |
| `PrcAttachment`, `PrcPackageChecklistItem` | 2, 2 dihapus lunak |
| `PrcPackageItemSource` / `PrcPackageItem` / `PrcPackage` | 2 / 2 / 2 dihapus lunak |
| `PrcPurchaseRequestLine` / `PrcPurchaseRequest` | 2 dilepas lalu dihapus lunak / 1 dihapus lunak |
| `PrcVendorCategory` / `PrcVendorProfile` / `MstSupplier` | 2 / 2 / 2 dihapus lunak |
| `MstProcurementItem` | 2 dihapus lunak |
| `SysAccessPolicy`, `MstEmployee`, `MstPosition`, `MstDepartment` | 58, 5, 5, 3 dihapus lunak; kode unit diberi akhiran `-DEL-<run>` |
| `AspNetUsers` | 5 nonaktif + lockout |
| `MstApprovalMatrix`, `MstRejectionReason` uji | Dihapus lunak; `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` kembali `IsActive = false`, `Draft`; 0 matriks uji hidup |

Putaran 1 dibersihkan dengan skrip yang sama sebelum putaran 2 (jumlah baris serupa, 57 kebijakan akses). Yang sengaja tidak
dihapus: `PrcDocumentHistory`, instance `Wfl` uji, nomor `PR-000049`..`000050`, `PKT-000012`..`000015`, `RFQ-000011`..`000014`, nomor
PO uji pada paket yang sudah dihapus lunak (index unik terfilter `IsDelete = false`, jadi tidak menghalangi nomor itu dipakai lagi),
berkas fisik lampiran uji di `App_Data`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-50` nomor PO yang sama di paket kedua → 409 `PBJ-VAL-145` menyebut paket pemakainya | Terpenuhi | `T-08` |
| `AT-PS-51` catat PO sebelum penetapan disetujui → 409 `PBJ-VAL-146` | Terpenuhi | `T-02` |
| `request-summary` bagi Unit Peminta tanpa field harga | Terpenuhi | `T-01`, `T-10`; cakupan `T-11`, `T-11b` |
| Verifikasi API dan DB; aktor Unit Peminta | Terpenuhi | `T-05` (DB), `T-01`, `T-10` (Unit Peminta) |
| Sisa `BE-PBJ-PS-013`: cabut penetapan setelah PO → 409 `PBJ-VAL-146` | Terpenuhi | `T-07` |
| `UAT-PS-11`, `UAT-PS-12` | Terpenuhi untuk API | `T-05`, `T-10`, `T-08`. Layar milik `FE-PBJ-PS-007` |
| Laporan | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Unit Peminta hanya melihat ringkasan bila admin memberi `ProcurementPackage : ReadSummary` di layar Akses Role; tanpa aksi itu layar PR tidak dapat menampilkan paket (403). Tim Pengadaan yang perlu membuka ringkasan dari layar PR juga butuh aksi itu |
| Masalah yang diketahui | Pesan batas 50 karakter berbahasa Inggris dari validasi model (delta D-5), sama dengan DTO Sourcing lain |
| Risiko tersisa | Pembatalan pesanan setelah nomor PO milik BLM dan `kontrak-pelaksanaan` (`PBJ-DEC-077`); pemilihan-penyedia tidak menyediakan koreksi nomor PO. Pencocokan nomor PO ke PO Finance menunggu `PBJ-CAP-014` dan `FIN-OQ-141` (di luar roadmap ini) |
| Perubahan sampingan | Tidak ada di source. Di basis data uji: fixture dua putaran dihapus lunak; empat definisi `Wfl` dikembalikan |
| Status Git | Belum di-commit. Baru: `ProcurementPackageOrderService.cs`, laporan ini. Diubah: `ProcurementPackagesController.cs`, `PackageDtos.cs`, DI, roadmap backend (tanda status), traceability, `MODULE-STATUS.md` |
| Langkah berikutnya | `BE-PBJ-PS-015` (pecah dan batal paket) — gelombang 14; `FE-PBJ-PS-001` boleh paralel |
