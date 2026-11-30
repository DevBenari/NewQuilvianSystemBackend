# Laporan Perubahan Backend — `BE-PBJ-PS-010`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-010` |
| Judul | Pencatatan penawaran |
| Slice | `MVP-PS1` — penawaran tercatat dengan PPN dan waktu terima (`04-prd-to-mvp.md` FR-PS-022) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-010`, gelombang 9 |
| Trace | `PBJ-DEC-067`, `074`, `079`, `081`, `084`; FR-PS-021, 022; `PBJ-PS-API` §Procurement Quotation; `PBJ-PS-STATE` 1.1 bagian 3; `PBJ-PS-VAL` `PBJ-VAL-090`, `128`, `133`, `134`, `148`; `AT-PS-23`, `25`, `26` |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-009` ✅ |
| Klasifikasi | `HEAVY` — skor 8: berkas diperiksa > 20 (2), berkas diubah 4 (1), logika tinggi: harga, PPN, pembulatan, kunci (2), kontrak API baru (1), data sensitif harga (1), menyentuh `MstSupplier` lintas modul baca (1) |
| Task mode | `BACKEND` (pemilik menjawab "lanjutkan" atas tawaran `BE-PBJ-PS-010`, 27 November 2026) |
| Wewenang database | Tanpa migration (tabel `PrcQuotation`, `PrcQuotationLine` sudah ada sejak `BE-PBJ-PS-004`). Uji runtime, SQL konfigurasi `Wfl` uji, satu baris `PrcNegotiation` uji, dan pembersihan atas konfirmasi terpisah pemilik, 27 November 2026: "Ya, jalankan dan bersihkan". Basis data uji `QuilvianNewDevSukma` di host `100.90.85.125` |
| Target tulis | `Sourcing/Controllers/ProcurementQuotationsController.cs`, `Sourcing/Services/ProcurementQuotationService.cs`, `Sourcing/DTOs/QuotationDtos.cs` (baru); DI |
| Model | Claude Opus 5.5 |
| Branch / commit | Backend `sukmagp` @ `72f1cb17`; perubahan `BE-PBJ-PS-009` masih belum di-commit di working tree. Frontend `sukmagpV2` @ `3e5386679` |
| Tanggal | 27 November 2026 |
| Status | ✅ **SELESAI.** Penawaran vendor dapat dicatat, diubah pencatatnya, dibatalkan, dan dibaca per RFQ atau paket; `IsLate`, PPN bawaan vendor, harga akhir termasuk PPN, dan kelengkapan dihitung server; harga tertutup tanpa `ReadPrice`. Build Release 0 error; QBE Strict `PASS` 4 berkas; uji runtime 16/16 `PASS`; fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`). Membaca `MstSupplier` (`IsTaxable`, `TaxPercent`) milik Master Data Administrator; tidak menulis |
| Keberlakuan | `NEW CODE` untuk controller, service, dan DTO penawaran; `TOUCHED LEGACY` untuk DI |
| Arketipe endpoint | Transaksi — sub-proses ter-scope RFQ/paket: catat `POST /`, ubah atribut `PUT /{id}`, perpindahan status `POST /{id}/void`; tanpa `GET /options`, `PATCH /{id}/status`, `DELETE /{id}` |
| Akses | `ProcurementQuotation : Read` (daftar, detail), `Create` (catat), `Update` (ubah; hanya pencatatnya — kepemilikan data), `Cancel` (batalkan). Harga dibuka oleh `ProcurementPackage : ReadPrice`. Cakupan unit mengikuti paket induk. Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-004` |
| Hasil checker | QBE Strict `PASS` (4 berkas, 0 temuan) |

## 1. Masalah yang diselesaikan

RFQ sudah dapat dikirim (`BE-PBJ-PS-009`), tetapi balasan vendor belum dapat dicatat. Vendor tidak punya akun; penawarannya
datang lewat email dan dicatat Tim Pengadaan (`PBJ-DEC-067`). Contoh `AT-PS-25`: PT Sehat Medika (kena PPN 11%) menawar kursi
roda Rp 2.500.000 per unit. Andi mencatatnya tanpa mengisi PPN; sistem mengambil 11% dari Master Data vendor dan menghitung harga
akhir Rp 2.775.000,00 per unit, Rp 41.625.000,00 untuk 15 unit. Contoh `AT-PS-23`: batas RFQ pukul 16.00, penawaran diterima
pukul 17.10 → tercatat *Terlambat* dan tidak dihitung sah, walaupun harganya paling murah.

## 2. Aturan yang dibangun

| Langkah | Syarat | Bila dilanggar |
| --- | --- | --- |
| Catat (`RECORDED`) | RFQ dalam cakupan; RFQ `SENT`/`CLOSED` dan paket `RFQ_OPEN`/`EVALUATION`; vendor diundang; belum ada catatan `RECORDED` vendor itu di RFQ ini; waktu terima terisi dan tidak di masa depan; ≥ 1 baris, barang milik paket, tanpa ganda, harga > 0; PPN 0–100 | 404; 409 `PBJ-VAL-128`; 422 `PBJ-VAL-133`; 409 `PBJ-VAL-134`; 400 |
| Hitungan server | `IsLate` = waktu terima > batas waktu RFQ; `IsComplete` = semua barang paket ditawar; PPN bawaan `MstSupplier` (kena pajak → tarifnya, selain itu 0) bila tidak diisi; harga akhir baris = round(harga × (1 + PPN%), 2); jumlah baris = round(harga akhir × kuantitas, 2); total sebelum pajak = Σ round(harga × kuantitas, 2); PPN = total − total sebelum pajak | — |
| Ubah | `RECORDED`; RFQ/paket masih menerima catatan; **hanya pencatatnya**; versi data cocok; belum ada hasil evaluasi teknis maupun negosiasi. Baris yang tidak disebut dilepas; `IsLate`/`IsComplete`/total dihitung ulang | 409 `PBJ-VAL-128`; 403; 409 `PBJ-VAL-090`; 409 `PBJ-VAL-128` |
| Batalkan (`RECORDED` → `VOID`) | RFQ/paket masih menerima catatan; versi data cocok; alasan wajib; tidak dipakai penetapan yang masih hidup (`PENDING_APPROVAL`, `RETURNED`, `APPROVED`). Sesudahnya vendor itu dapat dicatat ulang | 409 `PBJ-VAL-128`/`090`; 422 `PBJ-VAL-148` |
| Sah | `RECORDED`, tidak terlambat, lengkap, dan RFQ-nya tidak `FAILED`/`CANCELLED` (`BE-PBJ-PS-009` D-11) | — |
| Harga tertutup | Total, PPN rupiah, harga baris, dan ringkasan negosiasi `null` tanpa `ProcurementPackage : ReadPrice`; tidak pernah masuk logger maupun cuplikan riwayat | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu task; `api-contract.md` §Procurement Quotation; `state-transition-matrix.md` bagian 2–3; `validation-matrix.md`
(`PBJ-VAL-133`..`135`, `148`); `acceptance-test-matrix.md` (`AT-PS-23`..`26`); `data/data-dictionary.md` (`PrcQuotation`,
`PrcQuotationLine`); `00-interview-decisions.md` (`PBJ-DEC-067`, `074`, `079`, `084`, `085`). Source: model dan konfigurasi EF
`PrcQuotation` (index unik `IX_PrcQuotation_RecordedPerRfqSupplier`, CHECK status/PPN/alasan), `PrcQuotationLine` (CHECK harga,
unik per barang), `PrcNegotiation`, `PrcTechnicalEvaluationResult`, `PrcPackageAward`; `MstSupplier` dan `SupplierDtos`;
`ProcurementRfqService`, `ProcurementPackageService`, `ProcurementDocumentHistoryWriter`, `AppDateTimeHelper`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Sourcing/Controllers/ProcurementQuotationsController.cs` | Baru | Lima endpoint (bagian 4) |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementQuotationService.cs` | Baru | Daftar, detail, catat, ubah, batalkan; hitungan harga (`Price`), keabsahan (`IsValid`), penutup harga |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/QuotationDtos.cs` | Baru | `QuotationLineRequest`, `RecordQuotationRequest`, `UpdateQuotationRequest`, `VoidQuotationRequest`, `QuotationQuery`, `QuotationListItem`, `QuotationLineResponse`, `QuotationNegotiationResponse`, `QuotationResponse` |
| `Areas/Corporate/ProcurementManagement/ProcurementManagementServiceCollectionExtensions.cs` | Diperbarui | `ProcurementQuotationService` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Lima endpoint sesuai kontrak (catat, ubah, batalkan, daftar, detail); negosiasi dan perbandingan tetap milik `BE-PBJ-PS-012` |
| Database | Tanpa migration. Menulis `PrcQuotation`, `PrcQuotationLine`, `PrcDocumentHistory` (`PBJ_RFQ`: `QUOTATION_RECORD`, `QUOTATION_UPDATE`, `QUOTATION_VOID`) |
| Integrasi | Membaca `MstSupplier.IsTaxable`/`TaxPercent` untuk PPN bawaan |
| Keamanan/Auth | Harga tertutup tanpa `ReadPrice`; ubah hanya oleh pencatat; cuplikan riwayat dan audit logger tanpa harga (`NFR-006`, dibuktikan `T-14`) |

**Selisih terhadap desain (delta), dicatat apa adanya.**

| # | Desain | Yang dibangun | Alasan |
| ---: | --- | --- | --- |
| D-1 | Kontrak: batalkan memakai `ReasonRequest` | `VoidQuotationRequest` = `reason` + `expectedRowVersion` | Konvensi `expectedRowVersion` pada perubahan |
| D-2 | Kamus data: PPN "dari `MstSupplier` bila kena pajak, selain itu 0" | `taxPercent` opsional pada catat/ubah; kosong = bawaan vendor; diisi = dipakai apa adanya (0–100) | Contoh kontrak mengirim `taxPercent: 11`; pencatat dapat mengikuti tarif yang tertulis di surat penawaran |
| D-3 | STATE bagian 2: RFQ `CLOSED`/`FAILED`/`CANCELLED` menolak "apa pun selain catat koreksi penawaran" | Catat, ubah, dan batalkan hanya pada RFQ `SENT`/`CLOSED` dengan paket `RFQ_OPEN`/`EVALUATION`; RFQ `FAILED`/`CANCELLED` → 409 `PBJ-VAL-128` | Penawaran RFQ gagal adalah riwayat yang dibekukan. Bila koreksi atas RFQ gagal tetap dibutuhkan, itu keputusan pemilik |
| D-4 | Kontrak: `GET /` per `rfqId` atau `packageId` | Tepat satu wajib (400 bila keduanya/tidak ada); catatan `VOID` hanya dengan `includeVoid=true`; setiap baris membawa `isValid` dan `rfqStatus` | Daftar dipakai layar penawaran dan perbandingan; keabsahan menimbang RFQ induk (`BE-PBJ-PS-009` D-11) |
| D-5 | — | Detail memuat `isLocked` dan `canViewPrice`; ringkasan negosiasi ikut ditutup tanpa `ReadPrice` | Layar perlu tahu kapan tombol ubah dimatikan; ringkasan negosiasi bisa memuat angka harga |
| D-6 | Kamus data: waktu terima "≤ sekarang" | Toleransi jam perangkat 2 menit; kosong atau di masa depan → 400; tanpa zona = WIB | `NFR-005`; mencegah penolakan karena jam perangkat pencatat sedikit lebih cepat |
| D-7 | Kamus data: rumus harga akhir dan jumlah baris | Pembulatan dua desimal menjauhi nol; PPN rupiah = total akhir − total sebelum pajak | Total selalu sama dengan jumlah baris; contoh `PBJ-DEC-084` (Rp 41.250.000 → PPN Rp 4.537.500) tetap tepat |
| D-8 | — | Persentase PPN tetap tampil tanpa `ReadPrice`; PPN rupiah ditutup | Persentase adalah status pajak vendor, bukan harga |
| D-9 | `PBJ-DEC-076`: daftar penawaran menampilkan peringatan kelayakan terkini | Belum di daftar ini | Kelayakan dan peringkat dibangun di perbandingan (`BE-PBJ-PS-012`) |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement Quotation

Base URL: `api/v1/corporate/procurement-management/procurement-quotations` — **tersedia**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Penawaran per RFQ atau paket | `ProcurementQuotation : Read` | `QuotationQuery` (`rfqId` / `packageId`, `includeVoid`) | `ApiResponse<List<QuotationListItem>>` | 200, 400, 404 |
| `GET` | `/{id}` | Detail, baris, negosiasi | `ProcurementQuotation : Read` | — | `ApiResponse<QuotationResponse>` | 200, 404 |
| `POST` | `/` | Catat penawaran | `ProcurementQuotation : Create` | `RecordQuotationRequest` | `ApiResponse<QuotationResponse>` | 201, 400, 404, 409 (`128`, `134`), 422 (`133`) |
| `PUT` | `/{id}` | Ubah catatan (pencatat, sebelum evaluasi/negosiasi) | `ProcurementQuotation : Update` | `UpdateQuotationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 403, 404, 409 (`090`, `128`) |
| `POST` | `/{id}/void` | Batalkan catatan salah | `ProcurementQuotation : Cancel` | `VoidQuotationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 404, 409 (`090`, `128`), 422 (`148`) |

Contoh catat: `POST /procurement-quotations` body `{ "rfqId": "…", "supplierId": "…", "receivedAt": "2027-04-10T15:20:00+07:00",
"lines": [{ "packageItemId": "…", "unitPriceBeforeTax": 2500000 }] }` → 201, `taxPercent: 11.00` (bawaan vendor), baris
`finalUnitPrice: 2775000.00`, `lineAmount: 41625000.00`, `isLate: false`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -c Release --no-incremental` | 0 error, 620 warning (= baseline); 0 warning dari berkas yang diubah | `PASS` | `build-ps010.log` scratchpad sesi |
| QBE Strict, 4 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps010.json` scratchpad sesi |
| Uji runtime (`https://localhost:7185` → `QuilvianNewDevSukma` @ `100.90.85.125`) | 16/16 `PASS` | `PASS` | `ps010.results.json` scratchpad sesi |
| Pembersihan | Hapus lunak satu transaksi; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali tidak aktif/`Draft`, 0 matriks uji hidup, 0 penawaran uji hidup | `PASS` | Bagian 5.2 |

**Fixture (`TEST-PBJ PS010`, lewat API SuperAdmin).** Unit IGD dan Pengadaan; tujuh akun `Employee` tanpa role: pemohon,
verifikator, penyetuju, Tim Pengadaan pencatat (`ProcurementQuotation : Read, Create, Update, Cancel` + paket + RFQ), Tim
Pengadaan rekan (`ProcurementQuotation : Read, Create, Update`, tanpa `Cancel`), pengelola vendor, dan pembaca penawaran di IGD
(`ProcurementQuotation : Read` saja, tanpa `ReadPrice`). Supplier: V1 kena PPN 11%, V2 tidak kena PPN, V3 tidak diundang, V4.
PR IGD dua baris (kursi roda 15, troli 2) `APPROVED` lewat `Wfl` uji; paket `PKT-000006` disetujui lewat `Wfl` uji; RFQ-000005
dikirim ke V1, V2, V4.

**Catatan skrip.** Skrip utama berhenti pada `T-14` karena kolom `SnapshotJson` bertipe `jsonb` terbaca sebagai `dict` di skrip
uji (bukan cacat aplikasi). `T-14` dijalankan ulang tersendiri atas fixture yang sama sebelum pembersihan.

### 5.1 Skenario runtime

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementQuotation : Read, Create, Update, Cancel` terdaftar di registry Akses Role | `PASS` | — |
| `F-01` | PR `APPROVED`, paket `READY_FOR_RFQ` lewat `Wfl`, RFQ `SENT` ke V1, V2, V4 | `PASS` | `PR-000039`, `PKT-000006`, `RFQ-000005` |
| `T-01` | `AT-PS-25`: V1 tanpa `taxPercent` → PPN 11% bawaan; kursi roda 2.500.000 → `finalUnitPrice` 2.775.000,00, `lineAmount` 41.625.000,00; total 40.100.000 / PPN 4.411.000 / akhir 44.511.000; tepat waktu, lengkap, sah; pencatat = Tim Pengadaan | `PASS` | 201 |
| `T-02` | `AT-PS-26`: V3 tidak diundang → 422 `PBJ-VAL-133` "Vendor ini tidak diundang pada RFQ RFQ-000005."; V1 dicatat lagi → 409 `PBJ-VAL-134` "Penawaran … sudah dicatat. Ubah catatan yang ada." | `PASS` | 422 / 409 |
| `T-03` | Tanpa baris, harga 0, barang bukan paket, waktu terima di masa depan, tanpa waktu, PPN 150% → 400 semuanya | `PASS` | 6 × 400 |
| `T-04` | V2 (tidak kena PPN) hanya kursi roda → PPN 0, harga akhir = 2.600.000; tidak lengkap → tidak sah | `PASS` | 201 |
| `T-05` | Pembaca tanpa `ReadPrice`: daftar dan detail tanpa total/harga baris (`null`, `canViewPrice` false); Tim Pengadaan melihat harga; daftar per paket = 2; tanpa `rfqId`/`packageId` → 400 | `PASS` | 200 / 400 |
| `T-06` | Ubah oleh rekan (bukan pencatat) → 403; versi basi → 409 `PBJ-VAL-090`; pencatat → 200, 2.450.000 → 2.719.500,00, dua baris, pencatat tetap | `PASS` | 403 / 409 / 200 |
| `T-07` | Tutup RFQ saat dua dari tiga vendor membalas dan batas belum lewat → 409 `PBJ-VAL-128` (jalur "semua membalas", `BE-PBJ-PS-009` D-10) | `PASS` | 409 |
| `T-08` | `AT-PS-23`: V4 diterima 70 detik sesudah batas (batas 08.40.00Z, diterima 08.41.10Z) → `isLate` true, tidak sah walaupun lengkap dan termurah; catat V4 lagi → 409 `PBJ-VAL-134` | `PASS` | 201 / 409 |
| `T-09` | Tutup RFQ sesudah batas lewat → `CLOSED`, paket `EVALUATION` | `PASS` | 200 |
| `T-10` | Batalkan tanpa `ProcurementQuotation : Cancel` → 403; tanpa alasan → 422 `PBJ-VAL-148`; dengan alasan → `VOID`; V2 dicatat ulang pada RFQ `CLOSED` → 201 lengkap; daftar bawaan 3, dengan `includeVoid` 4 | `PASS` | 403 / 422 / 200 / 201 |
| `T-11` | Ubah catatan `VOID` → 409 `PBJ-VAL-128` | `PASS` | 409 |
| `T-12` | Sesudah satu baris `PrcNegotiation` uji (SQL): `isLocked` true; ubah → 409 `PBJ-VAL-128`; ringkasan negosiasi `null` bagi pembaca tanpa `ReadPrice` | `PASS` | 409 |
| `T-13` | RFQ dinyatakan gagal: tiga penawaran tetap tersimpan, semuanya `isValid` false dengan `rfqStatus` `FAILED`; ubah → 409 `PBJ-VAL-128`; catat baru → 409 `PBJ-VAL-128` | `PASS` | 409 / 409 |
| `T-14` | Riwayat RFQ: `QUOTATION_RECORD` ×4, `QUOTATION_UPDATE`, `QUOTATION_VOID`; cuplikan riwayat (1.889 karakter) dan log server (57.001 karakter) tanpa satu pun angka harga uji (`NFR-006`) | `PASS` | — |

### 5.2 Pembersihan

| Tabel | Baris |
| --- | --- |
| `PrcNegotiation` / `PrcQuotationLine` / `PrcQuotation` | 1 / 7 / 4 dihapus lunak |
| `PrcRfqInvitation` / `PrcRfq` | 3 / 1 dihapus lunak |
| `PrcAttachment`, `PrcPackageChecklistItem` | 1, 1 dihapus lunak |
| `PrcPackageItemSource` / `PrcPackageItem` / `PrcPackage` | 2 / 2 / 1 dihapus lunak |
| `PrcPurchaseRequestLine` / `PrcPurchaseRequest` | 2 dilepas lalu dihapus lunak / 1 dihapus lunak |
| `PrcVendorCategory` / `PrcVendorProfile` / `MstSupplier` | 4 / 4 / 4 dihapus lunak |
| `MstProcurementItem` | 2 dihapus lunak |
| `SysAccessPolicy`, `MstEmployee`, `MstPosition`, `MstDepartment` | 49, 7, 7, 2 dihapus lunak; kode unit diberi akhiran `-DEL-<run>` |
| `AspNetUsers` | 7 nonaktif + lockout |
| `MstApprovalMatrix` uji | Dihapus lunak; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali `IsActive = false`, `Draft`; 0 matriks uji hidup |

Yang sengaja tidak dihapus: `PrcDocumentHistory`, instance `Wfl` PR dan paket uji, nomor `PR-000039`, `PKT-000006`,
`RFQ-000005`, satu berkas fisik lampiran uji di `App_Data`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-23` penawaran sesudah batas → `IsLate`, tidak dihitung sah | Terpenuhi | `T-08` (70 detik sesudah batas; contoh 17.10 vs 16.00 memakai aturan yang sama: waktu terima > batas) |
| `AT-PS-25` Rp 2.500.000 + PPN 11% → `FinalUnitPrice` 2.775.000,00 | Terpenuhi | `T-01` |
| `AT-PS-26` tidak diundang → 422 `PBJ-VAL-133`; ganda → 409 `PBJ-VAL-134` | Terpenuhi | `T-02`, `T-08` |
| Cakupan kartu: catat, ubah sebelum evaluasi/negosiasi, batalkan, daftar per RFQ/paket, detail, pencatat tersimpan | Terpenuhi | `T-01`..`T-13` |
| Harga tidak masuk log (`NFR-006`) | Terpenuhi | `T-14` |
| Laporan | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Pencatat tersimpan di `RecordedByUserId` untuk aturan pemisahan pencatat–evaluator (`PBJ-DEC-074`, 403 `PBJ-VAL-135`) yang ditegakkan di `BE-PBJ-PS-011` |
| Masalah yang diketahui | Koreksi atas penawaran RFQ gagal/dibatalkan ditolak (D-3) — keputusan pemilik bila perlu dibuka. Peringatan kelayakan vendor di daftar penawaran (`PBJ-DEC-076`) menyusul di perbandingan `BE-PBJ-PS-012` (D-9) |
| Risiko tersisa | Kebenaran angka bergantung pada pencatat (`PBJ-DEC-067`); lampiran surat penawaran tidak diwajibkan oleh kontrak. Dua pencatat yang mencatat vendor sama bersamaan ditahan index unik → 409 `PBJ-VAL-134` (tidak diuji bersamaan) |
| Perubahan sampingan | `NONE` di source. Di basis data uji: fixture dihapus lunak; dua definisi `Wfl` dikembalikan |
| Status Git | Belum di-commit. Baru: `ProcurementQuotationsController.cs`, `ProcurementQuotationService.cs`, `QuotationDtos.cs`, laporan ini. Diubah: DI, roadmap backend dan frontend (tanda status), traceability, `MODULE-STATUS.md`. Ditambah perubahan `BE-PBJ-PS-009` yang juga belum di-commit |
| Langkah berikutnya | `BE-PBJ-PS-011` (evaluasi teknis tanpa harga, pencatat ≠ evaluator) — gelombang 10. `FE-PBJ-PS-001`..`004` boleh mulai paralel (`FE-PBJ-PS-004` kini punya kedua dependency backend-nya) |
