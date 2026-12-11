# Laporan Perubahan Backend — `BE-PBJ-PS-013`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-013` |
| Judul | Penetapan dan komitmen pagu |
| Slice | `MVP-PS1` — penetapan disetujui menjadi komitmen pagu per unit (`04-prd-to-mvp.md` FR-PS-042..044) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-013`, gelombang 12 |
| Trace | `PBJ-DEC-070`, `073`, `076`, `078`, `080`, `085`, `092`, `093`, `094`, `097`; FR-PS-042, 043, 044; `PBJ-PS-API` §Package Award; `PBJ-PS-STATE` 1.1 bagian 1 dan 4; `PBJ-PS-VAL` `PBJ-VAL-090`, `091`, `128`, `131`, `139`..`143`, `146`, `148`; `PBJ-PS-INT` 1.1 §1; `PBJ-PS-PERM` bagian 3; `AT-PS-40`..`46`, `55` |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-012` ✅ |
| Klasifikasi | `HEAVY` — skor 12: berkas diperiksa > 20 (2), berkas diubah > 8 (2), logika tinggi: aturan pengajuan, pembagian komitmen, penerapan bersyarat (2), integrasi `Wfl` (2), integrasi lintas sub-modul `perencanaan-permintaan` (komitmen pagu) dan `manajemen-vendor` (2), kontrak API baru (1), data sensitif harga (1) |
| Task mode | `BACKEND` (pemilik menjawab "lanjutkan" atas tawaran `BE-PBJ-PS-013`, 30 November 2026) |
| Wewenang database | Tanpa migration (tabel `PrcPackageAward`, `PrcBudgetCommitment` sudah ada). Uji runtime, SQL konfigurasi `Wfl` uji, dan pembersihan atas konfirmasi terpisah pemilik, 30 November 2026: "Ya, jalankan dan bersihkan"; matriks kelima `PBJ-VND-BLOKIR` atas konfirmasi tambahan pemilik pada hari yang sama. Basis data uji `QuilvianNewDevSukma` di host `100.90.85.125` |
| Target tulis | `Sourcing/Controllers/ProcurementPackageAwardsController.cs`, `Sourcing/Services/ProcurementAwardService.cs`, `Sourcing/DTOs/AwardDtos.cs` (baru); `ProcurementQuotationService.cs`, `ProcurementPackageService.cs`, `PackageDtos.cs`, `ProcurementDocumentHistoryActions.cs`, DI |
| Model | Claude Opus 5.5 |
| Branch / commit | Backend `sukmagp` @ `72f1cb17`; perubahan `BE-PBJ-PS-009`..`012` masih belum di-commit di working tree. Frontend `sukmagpV2` @ `3e5386679` |
| Tanggal | 30 November 2026 |
| Status | ✅ **SELESAI.** Penetapan dapat diajukan, diajukan ulang, ditarik, dan dicabut; persetujuan `Wfl` menerapkannya menjadi komitmen pagu per garis pagu, atau berakhir `NOT_APPLIED` bila vendor sudah tidak layak, atau menunggu sinkron ulang bila garis pagu belum ada. Build Release 0 error; QBE Strict `PASS` 8 berkas; uji runtime putaran 3: 16/16 `PASS`; fixture dan lima konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing`; menulis komitmen lewat `ProcurementManagement / Planning` (`ProcurementBudgetCommitmentService`, pemilik `perencanaan-permintaan`) |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`); `Planning` dan `Vendor` dipakai lewat metode pemiliknya sesuai `PBJ-PS-INT` §1 |
| Keberlakuan | `NEW CODE` untuk controller, service, dan DTO penetapan; `TOUCHED LEGACY` untuk `ProcurementQuotationService.cs` (perbandingan dipisah), `ProcurementPackageService.cs`, `PackageDtos.cs`, `ProcurementDocumentHistoryActions.cs`, DI |
| Arketipe endpoint | Transaksi — aggregate ber-lifecycle: `POST /` (ajukan), `POST /{id}/resubmit`, `/withdraw`, `/revoke`, `/workflow/synchronize`; baca `GET /`, `GET /{id}`, `GET /{id}/history`, `GET /filters/metadata`; tanpa `GET /options`, `PATCH /{id}/status`, `DELETE /{id}` |
| Akses | `ProcurementPackageAward : Read`, `Submit` (ajukan, ajukan ulang, tarik, sinkron ulang), `Revoke`. Tarik hanya oleh pemohon instance `Wfl` (kepemilikan data). Nilai penetapan dan komitmen terbaca pemegang `Read`; HPS dan harga per vendor butuh `ProcurementPackage : ReadPrice` (`PBJ-PS-PERM` bagian 3). Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-004`, `QBE-TXN-001` |
| Hasil checker | QBE Strict `PASS` (8 berkas, 0 temuan) |

## 1. Masalah yang diselesaikan

Perbandingan dan negosiasi sudah tersedia (`BE-PBJ-PS-012`), tetapi pemenang belum dapat ditetapkan dan nilainya belum mengikat
pagu. Contoh `AT-PS-44`: PKT-000012 (kursi roda IGD 10 + Rawat Inap 5, HPS Rp 42.750.000). Andi menetapkan PT Sehat Medika
Rp 41.250.000 (terendah). Setelah Direktur menyetujui, sistem memeriksa ulang kelayakan vendor, lalu mencatat komitmen pagu IGD
Rp 27.500.000 dan Rawat Inap Rp 13.750.000 — jumlahnya sama dengan nilai penetapan. Bila pagu Rawat Inap belum ada, penetapan
belum diterapkan, layar menampilkan pagu yang kurang, dan sinkron ulang menyelesaikannya setelah Keuangan menyusun pagu
(`PBJ-DEC-094`). Bila vendor kemudian dicabut sebelum PO, komitmennya dilepas (`PBJ-DEC-093`).

## 2. Aturan yang dibangun

| Langkah | Syarat | Bila dilanggar |
| --- | --- | --- |
| Ajukan | Paket dalam cakupan dan `EVALUATION`; tidak ada penetapan hidup (`PENDING_APPROVAL`/`RETURNED`/`APPROVED`); penawaran milik paket, tercatat, tepat waktu, lengkap, dan *Lulus*; jumlah penawaran sah ≥ minimum metode; vendor layak saat diajukan; vendor Dibatasi beralasan; melebihi HPS beralasan; bukan terendah beralasan; definisi `PBJ-PKT-PENETAPAN` aktif | 404; 409 `PBJ-VAL-128`; 422 `PBJ-VAL-139`, `140`, `143`, `131`, `141`, `142`; 409 `PBJ-VAL-091` |
| Hitungan saat diajukan | Nilai penetapan = total akhir penawaran (termasuk PPN); HPS = HPS disetujui; terendah = peringkat 1 pada perbandingan yang sama dengan layar (`BuildComparisonAsync`); seluruh peringkat dibekukan di `RankingSnapshotJson`; melebihi HPS → kondisi `PBJ_OVER_HPS` (langkah persetujuan tambahan) | — |
| Urutan | `Wfl` lebih dulu (kunci `PBJ_PACKAGE_AWARD:{id}:{pengajuan}`), baru penetapan dan status paket `AWARD_PENDING_APPROVAL` disimpan | — |
| Ajukan ulang | Penetapan `RETURNED`, paket `EVALUATION`, versi data cocok; pilihan penawaran dan alasan boleh diubah; semua aturan ajukan diperiksa ulang; instance lama ditutup | 409 `PBJ-VAL-128`/`090`; 422 seperti ajukan |
| Tarik | `PENDING_APPROVAL`; hanya pemohon instance; paket kembali `EVALUATION` | 409; 403 |
| Hasil `Wfl` | Disetujui → kelayakan diperiksa ulang: tidak layak → `NOT_APPLIED` beralasan, paket `EVALUATION`, tanpa komitmen; layak → komitmen per garis pagu, penetapan `APPROVED`, paket `AWARDED`. Garis pagu belum ada → tetap `PENDING_APPROVAL`, galat `APPLY_FAILED` di riwayat (sekali per isi galat), `applyError` di detail. Dikembalikan → `RETURNED`; ditolak → `REJECTED`; ditarik → `WITHDRAWN`; paket kembali `EVALUATION` | — |
| Pembagian komitmen | Per barang: jumlah baris penawaran dibagi ke sumber baris PR menurut kuantitas, sisa pembulatan ke sumber terakhir; dijumlah per (tahun, unit, kategori, sumber dana); `CommitAsync` per garis pagu (idempoten); penjaga akhir: jumlah = nilai penetapan | — |
| Cabut | `APPROVED`; nomor PO belum dicatat; versi data cocok; alasan wajib; paket `AWARDED` → `EVALUATION`; komitmen dilepas (`ReleaseAsync`) | 409 `PBJ-VAL-128`; 409 `PBJ-VAL-146`; 409 `PBJ-VAL-090`; 422 `PBJ-VAL-148` |
| Penetapan baru | Penetapan berakhir (`WITHDRAWN`, `REJECTED`, `NOT_APPLIED`, `REVOKED`) disimpan; penetapan baru dibuat sebagai baris baru | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu task; `api-contract.md` §Package Award; `state-transition-matrix.md` bagian 1 dan 4; `validation-matrix.md` (`PBJ-VAL-131`,
`139`..`146`, `148`); `integration-contract.md` §1 (komitmen pagu, kelayakan, `Wfl`); `permission-audit-matrix.md` bagian 2–3
(catatan Keuangan); `acceptance-test-matrix.md` (`AT-PS-40`..`46`, `55`); `data/data-dictionary.md` (`PrcPackageAward`);
`02-backend-architecture.md` (`SubmitAwardRequest`, `PackageResponse` "penetapan aktif", penerap `PBJ_PACKAGE_AWARD`);
`00-interview-decisions.md` (`PBJ-DEC-060`, `070`, `073`, `076`, `078`, `080`, `085`, `092`..`094`). Source: model dan konfigurasi EF
`PrcPackageAward` (index unik penetapan hidup, CHECK alasan); `ProcurementBudgetCommitmentService`, `PrcBudget`,
`PrcBudgetCommitment`; `ProcurementApprovalGateway`; `ProcurementWorkflowLifecycleHandler`; `WorkflowReferenceLifecycleService`
(`HandleAsync` dipanggil setelah transaksi `Wfl` commit, galat hanya di-log); `ProcurementApprovalTimelineService`;
`ProcurementWorkflowCodes` dan langkah `PBJ-PKT-PENETAPAN-01`/`02` (`PBJ_OVER_HPS`) di DB uji; `SupplierController`
(`PBJ-DEC-060`: blokir tidak diubah dari Master Data); `ProcurementVendorStatusService`; `BudgetsController`,
`ProcurementBudgetService`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Sourcing/Controllers/ProcurementPackageAwardsController.cs` | Baru | Sembilan endpoint (bagian 4) |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementAwardService.cs` | Baru | Ajukan, ajukan ulang, tarik, cabut, sinkron ulang, penerap hasil `Wfl`, pembagian komitmen; kelas `ProcurementAwardStatusApplier` (`PBJ_PACKAGE_AWARD`) |
| `Areas/Corporate/ProcurementManagement/Sourcing/DTOs/AwardDtos.cs` | Baru | `AwardQuery`, `SubmitAwardRequest`, `ResubmitAwardRequest`, `WithdrawAwardRequest`, `RevokeAwardRequest`, `AwardRankingEntry`, `AwardCommitmentResponse`, `AwardListItem`, `AwardResponse`, `PackageAwardSummaryResponse`, `AwardFilterMetadataResponse` |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementQuotationService.cs` | Diperbarui | `BuildComparisonAsync` (perbandingan tanpa penutup harga, dipakai penetapan); `GetVendorEligibilityAsync` publik |
| `Areas/Corporate/ProcurementManagement/Sourcing/Services/ProcurementPackageService.cs`, `Sourcing/DTOs/PackageDtos.cs` | Diperbarui | Detail paket memuat ringkasan penetapan terakhir (`award`) |
| `Areas/Corporate/ProcurementManagement/Common/Constants/ProcurementDocumentHistoryActions.cs` | Diperbarui | `APPLY_FAILED` |
| `Areas/Corporate/ProcurementManagement/ProcurementManagementServiceCollectionExtensions.cs` | Diperbarui | `ProcurementAwardService`, `IProcurementWorkflowStatusApplier` → `ProcurementAwardStatusApplier` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tujuh endpoint kontrak + `GET /filters/metadata` dan `GET /{id}/history` (delta D-1); detail paket mendapat field aditif `award` |
| Database | Tanpa migration. Menulis `PrcPackageAward`, `PrcPackage` (status), `PrcBudgetCommitment` (lewat pemiliknya), `PrcDocumentHistory` (`PBJ_PACKAGE_AWARD` dan `PBJ_PACKAGE`) |
| Integrasi `Wfl` | Definisi `PBJ-PKT-PENETAPAN`, nominal = nilai penetapan, kondisi `PBJ_OVER_HPS`; penerap idempoten: hanya penetapan `PENDING_APPROVAL` yang tertaut instance itu yang dipindahkan |
| Integrasi pagu | `FindCurrentLineageAsync` per garis pagu, `CommitAsync` dan `ReleaseAsync` ikut transaksi penerap/pencabutan |
| Keamanan/Auth | HPS dan harga per vendor ditutup tanpa `ReadPrice`; cuplikan riwayat dan log tanpa harga (dibuktikan `T-13`) |

**Selisih terhadap desain (delta), dicatat apa adanya.**

| # | Desain | Yang dibangun | Alasan |
| ---: | --- | --- | --- |
| D-1 | Kontrak: `GET /`, `GET /{id}`, `POST /`, `/resubmit`, `/withdraw`, `/revoke`, `/workflow/synchronize` | Ditambah `GET /filters/metadata` dan `GET /{id}/history` | Standar layar daftar `PBJ-FE-004`; riwayat dibutuhkan untuk membaca galat penerapan dan jejak cabut |
| D-2 | `PBJ-DEC-094`: "galat dicatat untuk sinkron ulang"; kamus data tidak punya kolom galat | Galat penerapan dicatat sebagai riwayat `APPLY_FAILED` beralasan (sekali per isi galat) dan dibaca sebagai `applyError` di detail; penerap mengembalikan `WarningMessage` | Penerap dipanggil setelah transaksi `Wfl` commit dan galatnya hanya di-log oleh `Wfl`; riwayat membuat galat terlihat di layar tanpa migration |
| D-3 | Kontrak: ajukan ulang memakai `SubmitAwardRequest` | `ResubmitAwardRequest` = `quotationId`, tiga alasan, `expectedRowVersion` (paket diambil dari penetapan) | Penetapan sudah terikat ke paket; konvensi versi data |
| D-4 | STATE: "Ajukan ulang: Pengaju" | Ajukan ulang oleh pemegang `ProcurementPackageAward : Submit` dalam cakupan; tarik tetap hanya pemohon instance | `Wfl` hanya membatasi penarikan; pola ajukan ulang persiapan `BE-PBJ-PS-008` |
| D-5 | — | Kelayakan saat diajukan dan saat diterapkan memakai pemeriksa yang sama dengan perbandingan (`GetVendorEligibilityAsync`, semua kategori paket) | `PBJ-DEC-076`, `092`; satu sumber aturan |
| D-6 | — | Pengajuan kedua saat paket `AWARD_PENDING_APPROVAL` dijawab 409 `PBJ-VAL-128` dari pemeriksaan status paket; penjaga penetapan hidup dan index unik menahan kasus paket `EVALUATION` dengan penetapan `RETURNED` serta balapan | `AT-PS-45` ("409, index unik penetapan hidup") |
| D-7 | — | `IsOverHps` tampil tanpa `ReadPrice`; HPS dan harga per vendor ditutup | Penanda kondisi persetujuan, bukan nilai harga; catatan Keuangan `PBJ-PS-PERM` bagian 3 |
| D-8 | — | Tanpa `GET /{id}/approval` untuk penetapan | Tidak ada di kontrak; linimasa butuh penyedia akses dokumen `PBJ_PACKAGE_AWARD` tersendiri |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Package Award

Base URL: `api/v1/corporate/procurement-management/procurement-package-awards` — **tersedia**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan status, tahun, periode (delta D-1) | `ProcurementPackageAward : Read` | — | `ApiResponse<AwardFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar penetapan; saringan status, tahun, periode, cari | `ProcurementPackageAward : Read` | `AwardQuery` | `ApiResponse<PagedResult<AwardListItem>>` | 200, 422 |
| `GET` | `/{id}` | Detail, peringkat tersimpan, komitmen, galat penerapan | `ProcurementPackageAward : Read` | — | `ApiResponse<AwardResponse>` | 200, 404 |
| `GET` | `/{id}/history` | Riwayat penetapan (delta D-1) | `ProcurementPackageAward : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `POST` | `/` | Ajukan penetapan ke `Wfl` | `ProcurementPackageAward : Submit` | `SubmitAwardRequest` | `ApiResponse<AwardResponse>` | 201, 400, 404, 409 (`090`, `091`, `128`), 422 (`131`, `139`..`143`) |
| `POST` | `/{id}/resubmit` | Ajukan ulang penetapan `RETURNED` | `ProcurementPackageAward : Submit` | `ResubmitAwardRequest` | `ApiResponse<AwardResponse>` | 200, 400, 404, 409, 422 |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `ProcurementPackageAward : Submit` (pemohon) | `WithdrawAwardRequest` | `ApiResponse<AwardResponse>` | 200, 403, 404, 409 |
| `POST` | `/{id}/revoke` | Cabut sebelum PO | `ProcurementPackageAward : Revoke` | `RevokeAwardRequest` | `ApiResponse<AwardResponse>` | 200, 404, 409 (`090`, `128`, `146`), 422 (`148`) |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` | `ProcurementPackageAward : Submit` | — | `ApiResponse<AwardResponse>` | 200, 404, 409 |

Contoh ajukan bukan terendah: `POST /procurement-package-awards` body `{ "packageId": "…", "quotationId": "…", "nonLowestReason":
"Garansi 3 tahun, pesaing 1 tahun." }` → 201, `status: "PENDING_APPROVAL"`, `isLowest: false`, `ranking[]` dengan penawaran
terpilih `isSelected: true`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -c Release --no-incremental` | 0 error, 620 warning (= baseline); 0 warning dari berkas yang diubah | `PASS` | `build-ps013.log` scratchpad sesi |
| QBE Strict, 8 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps013.json` scratchpad sesi |
| Uji runtime putaran 1 | Berhenti di fixture: V5 dibatalkan sebelum RFQ ditutup, sehingga RFQ tidak dapat ditutup sebelum batas (perilaku benar, urutan skrip salah) | Kesalahan skrip | Dibersihkan |
| Uji runtime putaran 2 | `T-04` gagal: skrip memblokir vendor lewat `PUT` Master Data, yang sengaja tidak mengubah blokir (`PBJ-DEC-060`); `T-05` ikut gagal karena penetapan `T-04` masih hidup | Kesalahan skrip | Dibersihkan; pemilik menyetujui blokir lewat `Wfl` `PBJ-VND-BLOKIR` |
| Uji runtime putaran 3 (`https://localhost:7185` → `QuilvianNewDevSukma` @ `100.90.85.125`) | **16/16 `PASS`** | `PASS` | `ps013.results.json` scratchpad sesi |
| Pembersihan (tiap putaran) | Hapus lunak; lima definisi `Wfl` kembali tidak aktif/`Draft`, 0 matriks uji hidup, 0 komitmen/penetapan/pagu uji hidup | `PASS` | Bagian 5.2 |

**Fixture putaran 3 (`TEST-PBJ PS013`, lewat API).** Unit IGD, Rawat Inap, Pengadaan; tujuh akun `Employee` tanpa role: dua
pemohon (IGD, Rawat Inap), verifikator, penyetuju (kotak masuk + baca paket/penetapan/pagu), Tim Pengadaan (paket lengkap + `ReadPrice`,
RFQ, penawaran, `ProcurementPackageAward : Read, Submit, Revoke`, vendor, usulan status vendor, pagu), rekan Tim Pengadaan
(`ProcurementPackageAward : Read, Submit`, tanpa `Revoke`), Keuangan (`ProcurementPackageAward : Read`, `ProcurementPackage : Read,
ReadAllUnits`, tanpa `ReadPrice`). Pagu IGD 2027 · Operasional · Umum Rp 100.000.000 dibuat dan disetujui lewat `Wfl` uji `PBJ-PAGU`.
`PR-000047` (IGD 10) dan `PR-000048` (Rawat Inap 5) kursi roda `APPROVED`; paket `PKT-000011` metode Penunjukan Langsung contoh
(minimum 1, tanpa evaluasi teknis), HPS Rp 42.750.000. `RFQ-000010` ke lima vendor tidak kena PPN; penawaran: V1 Rp 41.250.000
(peringkat 1), V3 Rp 42.000.000 (2), V2 Rp 44.250.000 (3, melebihi HPS), V6 Rp 45.000.000 (4), V5 dicatat lalu dibatalkan.

### 5.1 Skenario runtime (putaran 3)

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementPackageAward : Read, Submit, Revoke` terdaftar di registry Akses Role | `PASS` | — |
| `F-01` | Pagu IGD disetujui, pagu Rawat Inap belum ada; paket dan peringkat sesuai rancangan | `PASS` | `PKT-000011` |
| `T-01` | Definisi `PBJ-PKT-PENETAPAN` belum aktif → 409 `PBJ-VAL-091` "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator."; paket tetap `EVALUATION`, tanpa penetapan | `PASS` | 409 |
| `T-02` | `AT-PS-40`/`41`: V2 melebihi HPS tanpa alasan → 422 `PBJ-VAL-141`; beralasan HPS tetapi bukan terendah tanpa alasan → 422 `PBJ-VAL-142` | `PASS` | 422 / 422 |
| `T-03` | Penawaran dibatalkan → 422 `PBJ-VAL-139` "… penawaran sudah dibatalkan atau RFQ-nya tidak berlaku lagi." | `PASS` | 422 |
| `T-04` | `AT-PS-42`: V6 diblokir lewat usulan blokir yang disetujui `Wfl` `PBJ-VND-BLOKIR`; ajukan V6 → 422 `PBJ-VAL-143` "… tidak dapat ditetapkan: Umum: Vendor diblokir." | `PASS` | 422 |
| `T-05` | `AT-PS-40`/`41` (beralasan): V2 → 201 `PENDING_APPROVAL`, `isOverHps`, bukan terendah; kondisi `PBJ_OVER_HPS` → instance dua langkah (`-01`, `-02`); peringkat tersimpan 4 baris, V2 terpilih, V1 peringkat 1; paket `AWARD_PENDING_APPROVAL` | `PASS` | 201 |
| `T-06` | `AT-PS-45`: penetapan kedua → 409 `PBJ-VAL-128`; tarik oleh rekan → 403; oleh pengaju → `WITHDRAWN`, paket `EVALUATION` | `PASS` | 409 / 403 / 200 |
| `T-07` | `AT-PS-43`: V3 (beralasan bukan terendah) → satu langkah; vendor dinonaktifkan; disetujui → `NOT_APPLIED` "Persetujuan tidak dapat diterapkan: vendor tidak layak — Umum: Vendor nonaktif di Master Data."; tanpa komitmen; paket `EVALUATION` | `PASS` | 201 / 200 |
| `T-08` | V1 terendah tanpa alasan → 201 (terendah, tidak melebihi HPS, Rp 41.250.000); penyetuju minta revisi → `RETURNED`, paket `EVALUATION` | `PASS` | 201 / 200 |
| `T-09` | Ajukan ulang → `PENDING_APPROVAL`, pengajuan ke-2, instance baru; disetujui tetapi pagu Rawat Inap belum ada (`AT-PS-46`) → tetap `PENDING_APPROVAL`, `workflowStatus` `Completed`, `applyError` "Penetapan disetujui tetapi belum dapat diterapkan: Pagu … Rawat Inap … 2027 · Operasional · Umum belum ada. …"; tanpa komitmen | `PASS` | 200 |
| `T-10` | `AT-PS-46` + `AT-PS-44`: pagu Rawat Inap dibuat dan disetujui; sinkron ulang → `APPROVED`; dua komitmen aktif `PBJ_PACKAGE_AWARD` Rp 27.500.000 (IGD) dan Rp 13.750.000 (Rawat Inap), jumlah Rp 41.250.000; paket `AWARDED`; ringkasan penetapan di detail paket | `PASS` | 200 + DB |
| `T-11` | Keuangan: nilai penetapan Rp 41.250.000 dan dua komitmen tampil; HPS dan harga per vendor di peringkat `null`; daftar penetapan terbaca | `PASS` | 200 |
| `T-12` | `AT-PS-55`: cabut tanpa `Revoke` → 403; tanpa alasan → 422 `PBJ-VAL-148`; beralasan → `REVOKED`, kedua komitmen tidak aktif, paket `EVALUATION` | `PASS` | 403 / 422 / 200 + DB |
| `T-13` | Riwayat penetapan: `SUBMIT`, `WF_RETURNED`, `SUBMIT`, `APPLY_FAILED`, `WF_APPROVED`, `REVOKE`; cuplikan riwayat dan log server tanpa angka harga | `PASS` | — |
| `T-14` | Sesudah dicabut, penetapan baru untuk paket yang sama → 201 (baris baru) | `PASS` | 201 |

### 5.2 Pembersihan (putaran 3)

| Tabel | Baris |
| --- | --- |
| `PrcBudgetCommitment` / `PrcPackageAward` / `PrcBudget` | 2 / 4 / 2 dihapus lunak |
| `PrcQuotationLine` / `PrcQuotation` / `PrcRfqInvitation` / `PrcRfq` | 5 / 5 / 5 / 1 dihapus lunak |
| `PrcAttachment`, `PrcPackageChecklistItem` | 1, 1 dihapus lunak |
| `PrcPackageItemSource` / `PrcPackageItem` / `PrcPackage` | 2 / 1 / 1 dihapus lunak |
| `PrcPurchaseRequestLine` / `PrcPurchaseRequest` | 2 dilepas lalu dihapus lunak / 2 dihapus lunak |
| `PrcVendorStatusRequest`, `PrcVendorCategory` / `PrcVendorProfile` / `MstSupplier` | 1, 5 / 5 / 5 dihapus lunak |
| `MstProcurementItem` | 1 dihapus lunak |
| `SysAccessPolicy`, `MstEmployee`, `MstPosition`, `MstDepartment` | 68, 7, 7, 3 dihapus lunak; kode unit diberi akhiran `-DEL-<run>` |
| `AspNetUsers` | 7 nonaktif + lockout |
| `MstApprovalMatrix`, `MstRejectionReason` uji | Dihapus lunak; `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-PAGU`, `PBJ-VND-BLOKIR` kembali `IsActive = false`, `Draft`; 0 matriks uji hidup |

Putaran 1 dan 2 dibersihkan dengan skrip yang sama sebelum putaran berikutnya. Yang sengaja tidak dihapus: `PrcDocumentHistory`,
instance `Wfl` uji (termasuk satu instance penetapan putaran 2 yang masih menunggu atas nama akun uji yang sudah dikunci), nomor
`PR-000043`..`000048`, `PKT-000009`..`000011`, `RFQ-000008`..`000010`, berkas fisik lampiran uji di `App_Data`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-40` melebihi HPS tanpa alasan → 422 `PBJ-VAL-141`; dengan alasan kondisi `PBJ_OVER_HPS` aktif | Terpenuhi | `T-02`, `T-05` |
| `AT-PS-41` bukan terendah tanpa alasan → 422 `PBJ-VAL-142`; dengan alasan peringkat tersimpan | Terpenuhi untuk API | `T-02`, `T-05`. Tampil di layar `-10` milik `FE-PBJ-PS-006` |
| `AT-PS-42` vendor diblokir → 422 `PBJ-VAL-143` | Terpenuhi | `T-04` |
| `AT-PS-43` vendor tidak layak setelah diajukan, lalu disetujui → `NOT_APPLIED`, tanpa komitmen, paket `EVALUATION` | Terpenuhi | `T-07` (tidak layak karena nonaktif) |
| `AT-PS-44` Rp 41.250.000 → komitmen Rp 27.500.000 + Rp 13.750.000 | Terpenuhi | `T-10` (API + DB) |
| `AT-PS-45` penetapan kedua → 409 | Terpenuhi | `T-06` |
| `AT-PS-46` garis pagu tidak ada → tidak diterapkan, galat tercatat, sinkron ulang berhasil setelah pagu dibuat | Terpenuhi | `T-09`, `T-10` |
| `AT-PS-55` cabut sebelum PO → `REVOKED`, komitmen dilepas, paket `EVALUATION` | Terpenuhi | `T-12` (API + DB) |
| Verifikasi: jumlah komitmen = nilai penetapan; matriks `Wfl` uji dipasang lalu dicabut | Terpenuhi | `T-10`; bagian 5.2 |
| Laporan | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `PBJ-PKT-PENETAPAN` tetap tidak aktif di lingkungan mana pun sampai admin mengisi matriks penyetuju dari SOP; sebelum itu setiap pengajuan penetapan dijawab 409 `PBJ-VAL-091` (fail-closed). Penetapan yang disetujui tanpa garis pagu menahan paket di `AWARD_PENDING_APPROVAL` sampai pagu disusun dan sinkron ulang ditekan |
| Masalah yang diketahui | Cabut setelah nomor PO (409 `PBJ-VAL-146`) belum diuji runtime karena pencatatan nomor PO milik `BE-PBJ-PS-014`; jalurnya ada di source dan akan terbukti di task itu |
| Risiko tersisa | `Wfl` diajukan sebelum penetapan disimpan; bila penyimpanan gagal setelah `Wfl` berhasil (mis. balapan dua pengaju), instance `Wfl` tertinggal tanpa dokumen. Pemeriksaan penetapan hidup sebelum `Wfl` memperkecil peluangnya |
| Perubahan sampingan | `ProcurementQuotationService` dipecah (`BuildComparisonAsync`) tanpa mengubah perilaku perbandingan. Di basis data uji: fixture tiga putaran dihapus lunak; lima definisi `Wfl` dikembalikan |
| Status Git | Belum di-commit. Baru: `ProcurementPackageAwardsController.cs`, `ProcurementAwardService.cs`, `AwardDtos.cs`, laporan ini. Diubah: `ProcurementQuotationService.cs`, `ProcurementPackageService.cs`, `PackageDtos.cs`, `ProcurementDocumentHistoryActions.cs`, DI, roadmap backend dan frontend (tanda status, grafik FE blok 3 diratakan ulang), traceability, `MODULE-STATUS.md`. Ditambah perubahan `BE-PBJ-PS-009`..`012` yang juga belum di-commit |
| Langkah berikutnya | `BE-PBJ-PS-014` (catat nomor PO BLM, ringkasan paket untuk layar PR) — gelombang 13; membuktikan juga 409 `PBJ-VAL-146` pada cabut |

---

## 8. Amandemen 2 Desember 2026 — linimasa persetujuan penetapan

| Field | Nilai |
| --- | --- |
| Dasar | Keputusan pemilik 2 Desember 2026 atas delta `FE-PBJ-PS-006`: pilihan "Amandemen BE-PBJ-PS-013 (Recommended)". Kartu `FE-PBJ-PS-006` meminta linimasa persetujuan di Detail Penetapan (langkah tambahan bila di atas HPS, `AT-PS-40`), dan `03-frontend-architecture.md` bagian 4.3 menyebut linimasa penetapan; kontrak `PBJ-PS-API` 1.0 tidak memuat endpoint linimasa penetapan |
| Status amandemen | ✅ Selesai, 2 Desember 2026. QBE Strict `PASS` (4 berkas, 0 temuan); `dotnet build` pengguna berhasil (`QuilvianSystemBackend.dll` 15.31); uji runtime `A1`..`A5` dan layar `FE-PBJ-PS-006` `T5` `PASS` |
| Wewenang | Menambah permukaan teknis baca (sub-resource `GET /{id}/approval`) untuk kemampuan yang sudah disetujui; memakai `ProcurementApprovalTimelineService` yang sama dengan PR, rencana, pagu, dan persiapan paket. Tanpa migration, tanpa aturan bisnis baru |
| Preflight | `Corporate` / `ProcurementManagement` / `Sourcing` (+ `Common` untuk service linimasa); registry `Sourcing · Prc · ACTIVE`; `TOUCHED LEGACY` (empat berkas yang sudah ada); QBE `QBE-NAM-001`, `QBE-NAM-002`, `QBE-SVC-001`, `QBE-CODE-004` |

### 8.1 Perubahan

| Berkas | Isi |
| --- | --- |
| `Sourcing/Controllers/ProcurementPackageAwardsController.cs` | `GET /{id}/approval` — `[AccessAction(Read)]` + `[AccessPermission("ProcurementPackageAward", "Read")]`, sama dengan detail penetapan; meneruskan ke `ProcurementApprovalTimelineService` |
| `Common/Services/ProcurementApprovalTimelineService.cs` | Pemetaan instance `Wfl` untuk `PBJ_PACKAGE_AWARD` = `PrcPackageAward.WorkflowInstanceId` (pengajuan ulang memakai instance terakhir) |
| `Sourcing/Services/ProcurementSourcingAccessProvider.cs` | `GetAwardAccessAsync`: `Read` bila pengguna memegang `ProcurementPackageAward : Read` dan paket penetapan dalam cakupan unitnya (cakupan yang sama dengan `GET /{id}`); tidak pernah `Edit`. Kelas baru `AwardApprovalAccessProvider` (`IProcurementDocumentAccessProvider`, `PBJ_PACKAGE_AWARD`); `CanReadAttachmentsAsync` = `false`, sehingga lampiran penetapan tetap tertutup (daftar kosong, unduhan 404, unggah ditolak) |
| `ProcurementManagementServiceCollectionExtensions.cs` | Registrasi `AwardApprovalAccessProvider` |

### 8.2 Endpoint

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/procurement-package-awards/{id}/approval` | Langkah, penyetuju, dan keputusan `Wfl` penetapan; `data` kosong bila belum diajukan | `ProcurementPackageAward : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 403, 404 |

Contoh: penetapan Vendor C di atas HPS → dua langkah, "Penyetuju penetapan penyedia" dan "Persetujuan nilai melebihi HPS".

### 8.3 Verifikasi

| Perintah atau skenario | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE Strict, 4 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` |
| `dotnet build` | Dijalankan pengguna, dilaporkan berhasil 2 Desember 2026; tidak dijalankan agen | `PASS` (pengguna) |
| `A1` Penetapan di atas HPS (Vendor C) | 200; langkah "Penyetuju penetapan penyedia", "Persetujuan nilai melebihi HPS" | `PASS` |
| `A2` Penetapan diajukan ulang di bawah HPS | 200; satu langkah (instance pengajuan terakhir) | `PASS` |
| `A3` Pengguna tanpa `ProcurementPackageAward : Read` | 403 | `PASS` |
| `A4` Id penetapan tidak ada | 404 | `PASS` |
| `A5` Lampiran `PBJ_PACKAGE_AWARD` | 200, daftar kosong (lampiran penetapan tertutup) | `PASS` |
| Layar `FE-PBJ-PS-006` `T5` | Tab Persetujuan menampilkan dua langkah; jalan pertama dengan build lama 14.18 → 404, sesuai dugaan | `PASS` (jalan 3) |

Backend `https://localhost:7184`, `QuilvianNewDevSukma`, fixture run `20261202153519` lewat API, dibersihkan dengan hapus lunak (rincian di laporan `FE-PBJ-PS-006` bagian 6 dan 8).

### 8.4 Risiko dan catatan

| Hal | Isi |
| --- | --- |
| Kontrak | `contracts/api-contract.md` §Package Award belum memuat `GET /{id}/approval`; perlu amandemen kontrak oleh pemilik desain. Delta dicatat di sini dan di laporan `FE-PBJ-PS-006` |
| Saringan paket | `GET /procurement-package-awards` tetap tanpa saringan `packageId` (kontrak 1.0: status, tahun). Tab Penetapan Detail Paket mencari dengan nomor paket lalu menyaring di layar (delta `FE-PBJ-PS-006` F-2); tidak diubah di amandemen ini |
