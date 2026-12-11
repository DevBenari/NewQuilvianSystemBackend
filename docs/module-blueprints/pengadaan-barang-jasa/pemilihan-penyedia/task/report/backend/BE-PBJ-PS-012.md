# Laporan Perubahan Backend — `BE-PBJ-PS-012`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-012` |
| Judul | Negosiasi dan perbandingan |
| Slice | `MVP-PS1` — negosiasi dan perbandingan harga (`04-prd-to-mvp.md` FR-PS-040, 041) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-012`, gelombang 11 |
| Trace | `PBJ-DEC-073`, `076`, `079`, `084`, `085`; `PBJ-ASM-005`; FR-PS-040, 041; `PBJ-PS-API` `negotiations`, `comparison`; `PBJ-PS-STATE` 1.1 bagian 3 (definisi *Sah* dan *Lulus*); `PBJ-PS-VAL` `PBJ-VAL-090`, `128`, `137`, `138`; `AT-PS-34` |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-011` ✅ |
| Klasifikasi | `HEAVY` — skor 8: berkas diperiksa > 20 (2), berkas diubah 3 (1), logika tinggi: keabsahan, simpulan evaluasi lintas evaluator, peringkat (2), kontrak API baru (1), data sensitif harga (1), integrasi baca `manajemen-vendor` (1) |
| Task mode | `BACKEND` (pemilik menjawab "lanjutkan" atas tawaran `BE-PBJ-PS-012`, 27 November 2026) |
| Wewenang database | Tanpa migration (tabel `PrcNegotiation`, `PrcNegotiationLine` sudah ada sejak `BE-PBJ-PS-004`). Uji runtime, SQL konfigurasi `Wfl` uji, dan pembersihan atas konfirmasi terpisah pemilik, 27 November 2026: "Ya, jalankan dan bersihkan". Basis data uji `QuilvianNewDevSukma` di host `100.90.85.125` |
| Target tulis | `Sourcing/Controllers/ProcurementQuotationsController.cs`, `Sourcing/Services/ProcurementQuotationService.cs`, `Sourcing/DTOs/QuotationDtos.cs` (semuanya diperbarui) |
| Model | Claude Opus 5.5 |
| Branch / commit | Backend `sukmagp` @ `72f1cb17`; perubahan `BE-PBJ-PS-009`..`011` masih belum di-commit di working tree. Frontend `sukmagpV2` @ `3e5386679` |
| Tanggal | 27 November 2026 |
| Status | ✅ **SELESAI.** Negosiasi dicatat per putaran hanya untuk penawaran yang sah dan *Lulus*, harga tidak boleh naik, harga akhir dihitung ulang; perbandingan menampilkan keabsahan, simpulan evaluator, kelayakan vendor terkini, total akhir, dan peringkat di antara penawaran sah, *Lulus*, dan layak. Build Release 0 error; QBE Strict `PASS` 3 berkas; uji runtime 15/15 `PASS`; fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`). Membaca `ProcurementVendorEligibilityService` (`ProcurementManagement / Vendor`) lewat kontrak `PBJ-VD-INT` 1.0 §2 |
| Keberlakuan | `TOUCHED LEGACY` (berkas `BE-PBJ-PS-010` yang belum di-commit) untuk controller, service, dan DTO penawaran |
| Arketipe endpoint | Transaksi — sub-proses ter-scope penawaran `POST /{id}/negotiations`; baca turunan `GET /comparison?packageId=` |
| Akses | `ProcurementQuotation : Negotiate` (negosiasi; juga menuntut `ProcurementPackage : ReadPrice` sebagai kewenangan data, 403), `ProcurementQuotation : Read` (perbandingan). Cakupan unit mengikuti paket. Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-003` (nomor putaran dilindungi index unik dan token konkurensi), `QBE-CODE-004` |
| Hasil checker | QBE Strict `PASS` (3 berkas, 0 temuan) |

## 1. Masalah yang diselesaikan

Penawaran sudah dicatat dan dinilai (`BE-PBJ-PS-010`, `011`), tetapi belum dapat dinegosiasikan maupun dibandingkan. Contoh
`PBJ-DEC-073`: HPS PKT-000012 Rp 42.750.000; penawaran PT Sehat Medika Rp 44.000.000 (melebihi HPS). Andi bernegosiasi; vendor
turun, lalu tabel perbandingan menunjukkan PT Sehat Medika peringkat 1 dan terendah di antara penawaran yang sah, lulus evaluasi,
dan vendornya layak. Vendor yang lebih murah tetapi izinnya kedaluwarsa tetap tampil, dengan sebab tidak layaknya, tanpa
peringkat (`PBJ-DEC-076`).

## 2. Aturan yang dibangun

| Langkah | Syarat | Bila dilanggar |
| --- | --- | --- |
| Catat negosiasi | Penawaran dalam cakupan; pengguna memegang `ProcurementPackage : ReadPrice`; paket `EVALUATION`; penawaran sah (tercatat, tepat waktu, lengkap, RFQ berlaku) **dan** *Lulus*; versi data cocok; peserta, ringkasan, waktu (tidak di masa depan) terisi; ≥ 1 baris milik penawaran, tanpa ganda, harga baru > 0; harga baru ≤ harga terkini | 404; 403; 409 `PBJ-VAL-128`; 422 `PBJ-VAL-138`; 409 `PBJ-VAL-090`; 400; 422 `PBJ-VAL-137` |
| Akibat negosiasi | Putaran berikutnya (1, 2, …); baris negosiasi menyimpan harga lama dan baru; harga terkini, harga akhir (PPN tetap), jumlah baris, dan total penawaran dihitung ulang; tawaran awal tetap tersimpan; catatan penawaran terkunci (`BE-PBJ-PS-010`) | — |
| *Lulus* | Metode tanpa evaluasi teknis → `NOT_REQUIRED` (dianggap lulus). Selain itu evaluator yang dihitung = evaluator aktif paket **kecuali pencatat penawaran itu**: satu `FAIL` → `FAIL`; semua evaluator menilai semua butir `PASS` → `PASS`; selain itu `INCOMPLETE` | — |
| Perbandingan | Penawaran `RECORDED` pada RFQ yang masih berlaku; per baris: sah, terlambat, lengkap, status evaluasi dan simpulan tiap evaluator, kelayakan vendor terkini untuk semua kategori paket, putaran negosiasi, total, melebihi HPS; peringkat padat menurut total akhir hanya di antara sah + *Lulus* + layak; terendah = peringkat 1; ringkasan jumlah sah vs minimum metode | 400; 404 |
| Harga tertutup | Tanpa `ReadPrice`: HPS disetujui, total, PPN, peringkat, terendah, melebihi HPS, serta harga baris negosiasi `null` | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu task; `api-contract.md` §Procurement Quotation; `state-transition-matrix.md` bagian 3–4; `validation-matrix.md`
(`PBJ-VAL-137`, `138`, `140`..`143`); `acceptance-test-matrix.md` (`AT-PS-34`, `41`); `data/data-dictionary.md`
(`PrcNegotiation`, `PrcNegotiationLine`); `02-backend-architecture.md` (`RecordNegotiationRequest`,
`QuotationComparisonResponse`); `00-interview-decisions.md` (`PBJ-DEC-073`, `075`, `076`, `084`, `085`, `PBJ-ASM-005`);
`BACKEND_ENGINEERING_CONTRACT.md` (`QBE-CODE-003`). Source: model dan konfigurasi EF `PrcNegotiation` (unik `QuotationId` +
`RoundNo`, CHECK putaran ≥ 1), `PrcNegotiationLine` (CHECK harga baru > 0 dan ≤ harga lama); `MstProcurementMethod` contoh di DB
uji; `ProcurementVendorEligibilityService`; `ProcurementTechnicalEvaluationService` (`BE-PBJ-PS-011`).

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Sourcing/Controllers/ProcurementQuotationsController.cs` | Diperbarui | `GET /comparison`, `POST /{id}/negotiations` |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementQuotationService.cs` | Diperbarui | `NegotiateAsync`, `GetComparisonAsync`, `GetEvaluationStatusesAsync` (publik, dipakai ulang penetapan `BE-PBJ-PS-013`), simpulan per evaluator, kelayakan per vendor; detail penawaran memuat baris negosiasi |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/QuotationDtos.cs` | Diperbarui | `NegotiationLineRequest`, `RecordNegotiationRequest`, `QuotationNegotiationLineResponse`, `EvaluatorConclusionResponse`, `ComparisonEligibilityResponse`, `QuotationComparisonRow`, `QuotationComparisonResponse`; `QuotationNegotiationResponse` + pencatat dan baris |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint sesuai kontrak; detail penawaran mendapat field aditif pada negosiasi (pencatat, baris) |
| Database | Tanpa migration. Menulis `PrcNegotiation`, `PrcNegotiationLine`, memperbarui `PrcQuotationLine` (harga terkini, akhir, jumlah) dan `PrcQuotation` (total, `RowVersion`), `PrcDocumentHistory` (`NEGOTIATE`, tanpa harga) dalam satu simpan |
| Integrasi | Membaca kelayakan vendor per kategori paket (`CheckAsync`) |
| Keamanan/Auth | Negosiasi butuh `ReadPrice`; perbandingan menutup semua angka dan turunan harga tanpa `ReadPrice`; riwayat dan log tanpa harga (dibuktikan `T-13`) |

**Selisih terhadap desain (delta), dicatat apa adanya.**

| # | Desain | Yang dibangun | Alasan |
| ---: | --- | --- | --- |
| D-1 | Kontrak: `RecordNegotiationRequest` = `negotiatedAt`, `participants`, `summary`, `lines[]` | Ditambah `expectedRowVersion` | Negosiasi mengubah harga penawaran; dua pencatat bersamaan ditolak 409 `PBJ-VAL-090` |
| D-2 | — | Negosiasi menuntut `ProcurementPackage : ReadPrice` (403 tanpa izin) | Pesan `PBJ-VAL-137` dan respons akan membocorkan harga terkini kepada pemegang `Negotiate` tanpa izin harga; pola HPS `BE-PBJ-PS-007` |
| D-3 | STATE bagian 3: *Lulus* = "setiap baris lulus setiap kriteria dari setiap evaluator aktif" | Evaluator yang juga pencatat penawaran itu **tidak** dihitung untuk penawaran tersebut | Ia dilarang menilai penawaran yang ia catat (`PBJ-VAL-135`); tanpa pengecualian ini penawarannya tidak akan pernah *Lulus*. Dibuktikan `T-08` (V1) |
| D-4 | — | Metode wajib evaluasi tetapi tidak ada evaluator aktif selain pencatat → `INCOMPLETE` (tidak *Lulus*) | Fail-closed: penawaran yang tidak dapat dinilai tidak dianggap lulus |
| D-5 | — | Negosiasi hanya saat paket `EVALUATION` | Alur: tutup RFQ → evaluasi → negosiasi → penetapan; berhenti saat penetapan diajukan |
| D-6 | — | Baris yang tidak disebut tetap pada harga terkininya; harga sama dengan sebelumnya diterima | `PBJ-ASM-005` hanya melarang naik |
| D-7 | Kontrak: perbandingan "per vendor" | Satu baris per penawaran `RECORDED` pada RFQ yang masih berlaku (satu vendor satu penawaran per RFQ); peringkat padat (total sama → peringkat sama; urutan tampil menurut waktu terima) | Penawaran RFQ gagal/dibatalkan adalah riwayat (`BE-PBJ-PS-009` D-11) |
| D-8 | — | Ringkasan `validCount`/`meetsMinimum` (sah vs minimum metode) dan `rankableCount` | Bahan keputusan RFQ gagal (`PBJ-DEC-075`) dan syarat penetapan `PBJ-VAL-140` |
| D-9 | Contoh `PBJ-DEC-085` di kontrak: "terendah atau alasan" | Penandaan terendah saja; alasan memilih bukan terendah dan `RankingSnapshotJson` dibangun saat penetapan (`AT-PS-41`, `BE-PBJ-PS-013`) | Lingkup kartu task |
| D-10 | — | Nomor putaran = putaran terbesar + 1, dilindungi index unik (`QuotationId`, `RoundNo`) dan token konkurensi penawaran yang berubah pada simpan yang sama | `QBE-CODE-003`: bukan nomor bisnis dan tidak tanpa proteksi |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement Quotation

Base URL: `api/v1/corporate/procurement-management/procurement-quotations` — **tersedia** (tambahan task ini).

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/negotiations` | Catat putaran negosiasi | `ProcurementQuotation : Negotiate` (+ `ProcurementPackage : ReadPrice`) | `RecordNegotiationRequest` | `ApiResponse<QuotationResponse>` | 200, 400, 403, 404, 409 (`090`, `128`), 422 (`137`, `138`) |
| `GET` | `/comparison` | Perbandingan harga dan peringkat | `ProcurementQuotation : Read` | `packageId` | `ApiResponse<QuotationComparisonResponse>` | 200, 400, 404 |

Contoh negosiasi: `POST /procurement-quotations/{id}/negotiations` body `{ "negotiatedAt": "2027-04-12T10:00:00+07:00",
"participants": "Andi (Pengadaan), Budi (PT Sehat Medika)", "summary": "Turun karena volume 15 unit.", "lines": [{
"quotationLineId": "…", "newUnitPriceBeforeTax": 2300000 }], "expectedRowVersion": "…" }` → baris kursi roda
`currentUnitPriceBeforeTax: 2300000`, `finalUnitPrice: 2553000.00`, putaran 1.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -c Release --no-incremental` | 0 error, 620 warning (= baseline); 0 warning dari berkas yang diubah | `PASS` | `build-ps012.log` scratchpad sesi |
| QBE Strict, 3 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps012.json` scratchpad sesi |
| Uji runtime (`https://localhost:7185` → `QuilvianNewDevSukma` @ `100.90.85.125`) | 15/15 `PASS` | `PASS` | `ps012.results.json` scratchpad sesi |
| Pembersihan | Hapus lunak satu transaksi; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali tidak aktif/`Draft`, 0 matriks uji hidup, 0 negosiasi/supplier uji hidup | `PASS` | Bagian 5.2 |

**Fixture (`TEST-PBJ PS012`, lewat API SuperAdmin).** Unit IGD, Pengadaan, IPSRS; delapan akun `Employee` tanpa role: pemohon,
verifikator, penyetuju, Tim Pengadaan (paket lengkap + `ReadPrice`, RFQ, `ProcurementQuotation : … Negotiate`, evaluasi), rekan
pencatat (`ProcurementQuotation : Read, Create, Negotiate`, **tanpa** `ReadPrice`), pengelola vendor, dua evaluator IPSRS.
Paket `PKT-000008` (kursi roda 15, troli 2; satu kriteria per barang; HPS Rp 45.550.000) memakai metode contoh **Pembandingan
Penawaran** (wajib evaluasi teknis, minimum 3; HPS di luar rentang dengan alasan → dua jenjang `Wfl` uji). Evaluator: ev1, ev2,
dan Tim Pengadaan. RFQ-000007 ke enam vendor (PPN 11%):

| Vendor | Pencatat | Penawaran sebelum pajak (kursi / troli) | Keadaan yang diuji |
| --- | --- | --- | --- |
| V1 | Tim Pengadaan | 2.500.000 / 1.300.000 | Sah, lulus (ev1, ev2; Tim Pengadaan tidak dihitung), dinegosiasikan dua putaran |
| V2 | Rekan | 2.800.000 / 1.250.000 | Sah, lulus (ev1, ev2, Tim Pengadaan), melebihi HPS |
| V3 | Tim Pengadaan | 2.000.000 / 1.000.000 | Sah, lulus, termurah — lalu dibuat tidak layak (kategori UMUM dilepas) |
| V4 | Tim Pengadaan | 1.900.000 / 900.000 | Terlambat 60 detik |
| V5 | Rekan | 2.000.000 / — | Tidak lengkap |
| V6 | Tim Pengadaan | 2.100.000 / 1.000.000 | Tidak lulus (ev1 `FAIL` beralasan) |

### 5.1 Skenario runtime

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementQuotation : Negotiate` terdaftar di registry Akses Role | `PASS` | — |
| `F-01` | Paket wajib evaluasi (minimum 3), RFQ ke enam vendor, lima penawaran tepat waktu | `PASS` | `PR-000042`, `PKT-000008`, `RFQ-000007` |
| `T-01` | Negosiasi saat paket `RFQ_OPEN` → 409 `PBJ-VAL-128` | `PASS` | 409 |
| `T-02` | `AT-PS-34` (tidak sah): V4 terlambat, V5 tidak lengkap, V6 tidak lulus, V2 yang belum dinilai evaluator ketiga → semuanya 422 `PBJ-VAL-138` "Negosiasi hanya dengan penawaran yang sah dan lulus evaluasi." | `PASS` | 4 × 422 |
| `T-03` | `AT-PS-34` (naik): V1 kursi roda 2.500.000 → 2.600.000 → 422 `PBJ-VAL-137` "Harga hasil negosiasi tidak boleh lebih tinggi dari harga sebelumnya." | `PASS` | 422 |
| `T-04` | Pemegang `Negotiate` tanpa `ReadPrice` → 403 "Mencatat negosiasi membutuhkan izin melihat harga penawaran." | `PASS` | 403 |
| `T-05` | Tanpa peserta, tanpa ringkasan, tanpa baris, baris penawaran lain, harga 0, waktu di masa depan → 400; versi basi → 409 `PBJ-VAL-090` | `PASS` | 6 × 400 / 409 |
| `T-06` | Putaran 1 V1: kursi roda 2.500.000 → 2.300.000 → harga terkini 2.300.000, tawaran awal 2.500.000 tetap, harga akhir 2.553.000,00; total 37.100.000 / PPN 4.081.000 / akhir 41.181.000; putaran 1 menyimpan harga lama dan baru; catatan terkunci | `PASS` | 200 |
| `T-07` | Putaran 2 V1: troli 1.300.000 → 1.200.000, kursi roda tetap (sama boleh) → putaran 2, total akhir 40.959.000 | `PASS` | 200 |
| `T-08` | Perbandingan: 6 baris; sah = V1, V2, V3, V6; evaluasi V1/V2/V3 `PASS`, V6 `FAIL`, V4/V5 `INCOMPLETE`; V1 dinilai dua evaluator (Tim Pengadaan, pencatatnya, tidak dihitung); V3 tidak layak "Umum: Vendor tidak melayani kategori ini." | `PASS` | 200 |
| `T-09` | `PBJ-DEC-085`: V1 peringkat 1 dan terendah (40.959.000); V2 peringkat 2, melebihi HPS (49.395.000 > 45.550.000); V3 lebih murah (35.520.000) tetapi tidak layak → tanpa peringkat, bukan terendah; V4/V5/V6 tanpa peringkat; `rankableCount` 2; V1 dua putaran negosiasi | `PASS` | 200 |
| `T-10` | Ringkasan: `validCount` 4, minimum 3, `meetsMinimum` true | `PASS` | 200 |
| `T-11` | Tanpa `ReadPrice` (rekan pencatat): HPS, total, peringkat, terendah, melebihi HPS `null`; keabsahan dan status evaluasi tetap tampil; harga baris negosiasi di detail penawaran `null` | `PASS` | 200 |
| `T-12` | Perbandingan paket tak dikenal → 404; evaluator tanpa `ProcurementQuotation : Read` → 403 | `PASS` | 404 / 403 |
| `T-13` | Riwayat RFQ mencatat `NEGOTIATE` dua kali; cuplikan riwayat dan log server tanpa angka harga | `PASS` | — |

### 5.2 Pembersihan

| Tabel | Baris |
| --- | --- |
| `PrcNegotiationLine` / `PrcNegotiation` | 3 / 2 dihapus lunak |
| `PrcTechnicalEvaluationResult` | 18 dihapus lunak |
| `PrcQuotationLine` / `PrcQuotation` | 11 / 6 dihapus lunak |
| `PrcRfqInvitation` / `PrcRfq` | 6 / 1 dihapus lunak |
| `PrcAttachment`, `PrcTechnicalCriterion`, `PrcPackageEvaluator`, `PrcPackageChecklistItem` | 1, 2, 3, 1 dihapus lunak |
| `PrcPackageItemSource` / `PrcPackageItem` / `PrcPackage` | 2 / 2 / 1 dihapus lunak |
| `PrcPurchaseRequestLine` / `PrcPurchaseRequest` | 2 dilepas lalu dihapus lunak / 1 dihapus lunak |
| `PrcVendorCategory` / `PrcVendorProfile` / `MstSupplier` | 6 / 6 / 6 dihapus lunak |
| `MstProcurementItem`, `MstProcurementItemCategory` | 2, 1 dihapus lunak |
| `SysAccessPolicy`, `MstEmployee`, `MstPosition`, `MstDepartment` | 50, 8, 8, 3 dihapus lunak; kode unit diberi akhiran `-DEL-<run>` |
| `AspNetUsers` | 8 nonaktif + lockout |
| `MstApprovalMatrix` uji | Dihapus lunak; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` kembali `IsActive = false`, `Draft`; 0 matriks uji hidup |

Yang sengaja tidak dihapus: `PrcDocumentHistory`, instance `Wfl` PR dan paket uji, nomor `PR-000042`, `PKT-000008`,
`RFQ-000007`, satu berkas fisik lampiran uji di `App_Data`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-34` negosiasi menaikkan harga → 422 `PBJ-VAL-137`; negosiasi penawaran terlambat → 422 `PBJ-VAL-138` | Terpenuhi | `T-02`, `T-03` |
| Perbandingan menandai terendah di antara penawaran sah, *Lulus*, dan layak (`PBJ-DEC-085`) | Terpenuhi | `T-08`, `T-09` |
| Penawaran terlambat/tidak lengkap tidak berperingkat | Terpenuhi | `T-09` |
| Laporan | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Kelayakan dibaca terkini setiap kali perbandingan dibuka; vendor yang izinnya kedaluwarsa hari ini langsung kehilangan peringkat walaupun penawarannya tetap tersimpan (`PBJ-DEC-076`). Pemeriksaan ulang saat penetapan diajukan dan disetujui milik `BE-PBJ-PS-013` |
| Masalah yang diketahui | Pengecualian pencatat dari daftar evaluator wajib (D-3) menafsirkan `PBJ-PS-STATE` bagian 3; bila pemilik ingin aturan lain, `GetEvaluationStatusesAsync` adalah satu-satunya titik ubah |
| Risiko tersisa | Perbandingan memanggil pemeriksa kelayakan per vendor × kategori; untuk paket dengan banyak vendor dan kategori, waktu respons naik linear (uji: 6 vendor × 1 kategori) |
| Perubahan sampingan | `NONE` di luar tiga berkas penawaran. Di basis data uji: fixture dihapus lunak; dua definisi `Wfl` dikembalikan |
| Status Git | Belum di-commit. Diubah: `ProcurementQuotationsController.cs`, `ProcurementQuotationService.cs`, `QuotationDtos.cs` (semuanya masih berkas baru `BE-PBJ-PS-010` di working tree), roadmap backend, traceability, `MODULE-STATUS.md`. Baru: laporan ini. Ditambah perubahan `BE-PBJ-PS-009`..`011` yang juga belum di-commit |
| Langkah berikutnya | `BE-PBJ-PS-013` (penetapan lewat `Wfl` `PBJ-PKT-PENETAPAN`, komitmen pagu per unit, cabut sebelum PO; memakai `GetEvaluationStatusesAsync` dan kelayakan yang sama) — gelombang 12 |
