# Laporan Perubahan Backend — `BE-PBJ-PS-015`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-015` |
| Judul | Pecah dan batal paket |
| Slice | `MVP-PS3` — paket dapat dipecah dan dibatalkan (`04-prd-to-mvp.md` FR-PS-015, 016) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-PS-015`, gelombang 14 |
| Trace | `PBJ-DEC-077` (batal melepas baris PR dan komitmen), `PBJ-DEC-083` (pecah menyalin penawaran dan hasil evaluasi, metode tetap); FR-PS-015, 016; `PBJ-PS-API` §Procurement Package (`split`, `cancel`); `PBJ-PS-STATE` bagian 1; `PBJ-PS-VAL` `PBJ-VAL-090`, `128`, `144`, `147`, `148`; `AT-PS-52`, `53`, `54`; `UAT-PS-13`, `14` |
| Contract version | `PBJ-PS-API`, `-VAL`, `-PERM`, `-MVP` 1.0; `PBJ-PS-STATE`, `-INT`, `-TEST` 1.1 |
| Dependency | `BE-PBJ-PS-014` ✅ |
| Klasifikasi | `STANDARD` — berkas diperiksa > 10, berkas diubah 5, logika tinggi (salin penawaran/hasil evaluasi lintas paket, pembagian HPS, pelepasan komitmen), kontrak API baru, transaksi lintas sub-modul (baris PR milik `Request`) |
| Task mode | `BACKEND` (pemilik "lanjutkan sesuai saran anda", 30 November 2026) |
| Wewenang database | Tanpa migration: kolom `SplitFromPackageId`, `CancelReason`, `InheritedFromRfqId`, `SourceQuotationId`, `SourceQuotationLineId`, `SourceResultId` sudah ada sejak `BE-PBJ-PS-004`. Uji runtime di `QuilvianNewDevSukma` (host `100.90.85.125`); konfigurasi `Wfl` uji lewat API; pembersihan data uji lewat SQL atas izin pemilik 30 November 2026 |
| Target tulis | `Sourcing/Services/ProcurementPackageSplitService.cs` (baru); `Sourcing/Services/ProcurementPackageService.cs`, `Sourcing/Controllers/ProcurementPackagesController.cs`, `Sourcing/DTOs/PackageDtos.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `66be13b6` (perubahan task ini belum di-commit) |
| Tanggal | Kode 30 November 2026; build pengguna dan uji runtime 2 Desember 2026 |
| Status | ✅ **SELESAI.** Paket dapat dipecah sebelum penetapan diajukan; paket baru membawa barang, sumber PR, RFQ warisan, penawaran, dan hasil evaluasinya dengan metode yang sama. Paket dapat dibatalkan sampai `AWARDED`; komitmen pagu dan baris PR dilepas; paket `ORDERED` ditolak. Build pengguna `PASS` (`QuilvianSystemBackend.dll` 2 Desember 2026 09.42); QBE Strict `PASS` 5 berkas; uji runtime 6/6 `PASS`; fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing`; mengubah baris PR milik `ProcurementManagement / Request` hanya lewat `ProcurementPurchaseRequestService.ReleaseLinesAsync`/`MarkLinesPackagedAsync` (pola `PBJ-PP-INT`); komitmen pagu lewat `ProcurementBudgetCommitmentService.ReleaseAsync` milik `Planning` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`) |
| Keberlakuan | `NEW CODE` untuk `ProcurementPackageSplitService.cs` dan dua endpoint; `TOUCHED LEGACY` untuk service paket, controller, DTO, DI |
| Arketipe endpoint | Transaksi — aggregate ber-lifecycle: `POST /{id}/split` (paket baru) dan `POST /{id}/cancel` (→ `CANCELLED`); pembatalan lewat aksi `cancel`, bukan `DELETE` |
| Akses | Pecah = `ProcurementPackage : Update`; batal = aksi baru `ProcurementPackage : Cancel` (`[AccessAction]` + `[AccessPermission]`, muncul di Akses Role). Cakupan paket sama dengan endpoint paket lain (404 di luar cakupan). Tanpa role hardcode |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`, `QBE-SVC-001`, `QBE-CODE-004`, `QBE-TXN-001` |
| Hasil checker | QBE Strict `PASS` (5 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), dijalankan ulang 2 Desember 2026 |

## 1. Masalah yang diselesaikan

Sebelum task ini, paket yang sudah berjalan tidak dapat dipisah maupun dihentikan.

Contoh pecah (`AT-PS-53`): PKT-000016 berisi kursi roda dan tongkat. Penawaran tongkat terbaik ternyata datang dari vendor lain, jadi tongkat perlu ditetapkan terpisah tanpa mengulang RFQ.

Contoh batal (`AT-PS-52`): vendor yang sudah ditetapkan mengundurkan diri sebelum PO dibuat. Paket harus dibatalkan, komitmen pagunya dilepas, dan baris PR-nya bisa dipaketkan ulang.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh penolakan |
| --- | --- | --- |
| Pecah hanya sebelum penetapan diajukan | Status `DRAFT`, `PREPARATION_RETURNED`, `READY_FOR_RFQ`, `RFQ_OPEN`, `EVALUATION`, dan belum pernah ada penetapan yang diajukan | 409 `PBJ-VAL-144` "Paket ini tidak dapat dipecah sekarang: status Menunggu Persetujuan Penetapan." |
| Pecah tidak boleh memindahkan semua barang | Sekurangnya satu barang tetap di paket asal | 409 `PBJ-VAL-144` "… semua barang dipilih. Ubah judul paket ini atau batalkan paket bila tidak jadi diproses." |
| Alasan wajib (pecah dan batal) | Alasan kosong atau spasi ditolak | 422 `PBJ-VAL-148` "Tuliskan alasannya." |
| Data basi | `expectedRowVersion` berbeda | 409 `PBJ-VAL-090` |
| Paket baru dari pecah | Metode dan aturannya disalin (tidak dihitung ulang); nomor `PKT-…` baru bila sumber sudah bernomor; barang pindah dengan sumber PR dan kriteria; evaluator dan checklist disalin; RFQ disalin sebagai RFQ warisan berstatus sama tanpa nomor; penawaran yang memuat barang terpilih disalin hanya dengan baris itu beserta hasil evaluasinya; baris dan hasil asal dihapus lunak; total penawaran dihitung ulang; HPS dan HPS disetujui dibagi; riwayat `SPLIT` di kedua paket | — |
| Batal sampai `AWARDED` | `DRAFT`..`EVALUATION` dan `AWARDED`; RFQ `DRAFT`/`SENT` → `CANCELLED`; komitmen penetapan `APPROVED` dilepas; baris PR dilepas (PR kembali `APPROVED` bila tadinya `CONVERTED_TO_PACKAGE`); riwayat `CANCEL` | Status menunggu persetujuan → 409 `PBJ-VAL-128` |
| Paket yang sudah dipesan | Pembatalan sesudah PO ada di kontrak/BLM | 409 `PBJ-VAL-147` "Paket yang sudah dipesan tidak dapat dibatalkan di Pengadaan." |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementPackageService.cs`, `ProcurementPackagePreparationService.cs`, `ProcurementPackageOrderService.cs`, `ProcurementPackageAwardService.cs`, `ProcurementRfqService.cs`, `ProcurementQuotationService.cs` (rumus `ApplyTotals`), `ProcurementTechnicalEvaluationService.cs`, `ProcurementBudgetCommitmentService.cs`, `ProcurementPurchaseRequestService.cs` (`ReleaseLinesAsync`, `MarkLinesPackagedAsync`), `NumberSeriesAllocator`, model `PrcPackage*`, `PrcRfq*`, `PrcQuotation*`, `PrcTechnicalEvaluationResult`, kontrak `PBJ-PS-API`/`-STATE`/`-VAL`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Sourcing/Services/ProcurementPackageSplitService.cs` | Baru | `SplitAsync`: validasi, alokasi nomor, pemindahan barang/sumber/kriteria, salinan evaluator/checklist/RFQ/undangan/penawaran/hasil evaluasi, pembagian HPS, riwayat; satu transaksi |
| `Sourcing/Services/ProcurementPackageService.cs` | Diubah | `CancelAsync` beserta `CancellableStatuses`; menyuntik `ProcurementBudgetCommitmentService` |
| `Sourcing/Controllers/ProcurementPackagesController.cs` | Diubah | `POST /{id}/split` (`Update`), `POST /{id}/cancel` (aksi baru `Cancel`) |
| `Sourcing/DTOs/PackageDtos.cs` | Diubah | `SplitPackageRequest`, `SplitPackageResponse`, `CancelPackageRequest` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | `AddScoped<ProcurementPackageSplitService>()` |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** dua endpoint baru sesuai `PBJ-PS-API` 1.0. Respons pecah memuat paket asal dan paket baru, sehingga layar bisa langsung menampilkan keduanya.
- **Database:** tanpa migration; kolom penanda salinan dan pembatalan sudah ada.
- **Keamanan:** pembatalan memakai aksi tersendiri `ProcurementPackage : Cancel`, sehingga admin dapat memisahkannya dari `Update`. Aksi baru ini **harus dicentang** di Pengaturan → Manajemen Role → Akses Role untuk peran yang boleh membatalkan paket.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement Package

Base `api/v1/corporate/procurement-management/procurement-packages`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/split` | Pecah paket: barang terpilih pindah ke paket baru | `ProcurementPackage : Update` | `SplitPackageRequest` | `ApiResponse<SplitPackageResponse>` | 200, 404, 409 (`090`, `144`), 422 (`148`) |
| `POST` | `/{id}/cancel` | Batalkan paket sebelum nomor PO dicatat | `ProcurementPackage : Cancel` | `CancelPackageRequest` | `ApiResponse<PackageResponse>` | 200, 404, 409 (`090`, `128`, `147`), 422 (`148`) |

`SplitPackageRequest`:

| Field | Tipe | Wajib | Batas | Keterangan |
| --- | --- | --- | --- | --- |
| `expectedRowVersion` | GUID | Ya | — | Versi paket asal yang sedang dilihat |
| `packageItemIds` | GUID[] | Ya | ≥ 1, bukan semua barang | Barang yang dipindah |
| `newTitle` | string | Tidak | 200 | Judul paket baru; kosong = judul asal |
| `reason` | string | Ya | 500 | Alasan pecah; dicatat di riwayat kedua paket |

`CancelPackageRequest`: `expectedRowVersion` (GUID, wajib), `reason` (string ≤ 500, wajib).

`SplitPackageResponse`: `{ sourcePackage: PackageResponse, newPackage: PackageResponse }`.

## 5. Verifikasi

| Perintah atau skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (pengguna) | Berhasil; `QuilvianSystemBackend.dll` 2 Desember 2026 09.42, lebih baru dari seluruh berkas `.cs` task ini | `PASS` (dilaporkan pengguna, stempel waktu diperiksa) | — |
| QBE Strict, 5 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | `qbe-ps015.json` scratchpad sesi |
| Uji runtime `ps015_rt.py` (`https://localhost:7184` → `QuilvianNewDevSukma`) | 6/6 | `PASS` | `ps015.results.json` scratchpad sesi |

### 5.1 Skenario runtime (putaran 2)

Fixture `TEST-PBJ PS015` run `20261202094954` dibuat lewat API SuperAdmin:

- 2 unit (IGD, Pengadaan), 4 aktor non-SuperAdmin (pengusul, verifikator, penyetuju, Tim Pengadaan), 4 barang, 2 supplier/vendor kategori Umum.
- Pagu IGD 2027 Rp 200.000.000 disetujui.
- PR IGD 4 baris disetujui lewat alur sebenarnya.
- P1 (kursi roda + tongkat) dan P2 (troli + kasur) dibawa ke `EVALUATION`: persiapan disetujui, RFQ dikirim, dua penawaran, RFQ ditutup.

Approval uji `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` dipasang **lewat API** (matriks `SpecificUser`, definisi diaktifkan) dan dikembalikan di blok `finally`.

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementPackage : Cancel` terdaftar di registry Akses Role | `PASS` | `missing: []` |
| `F-01` | Fixture P1 dan P2 di `EVALUATION`, bernomor, dua penawaran masing-masing | `PASS` | P1 `PKT-000016` |
| `AT-PS-54a` | Pecah semua barang → 409 `PBJ-VAL-144`; tanpa alasan → 422 `PBJ-VAL-148`; versi basi → 409 `PBJ-VAL-090` | `PASS` | Pesan "Paket ini tidak dapat dipecah sekarang: semua barang dipilih…" |
| `AT-PS-53` | Pecah tongkat dari P1 → 200. Paket baru `PKT-000018`: `EVALUATION`, `splitFromPackageId` = P1, metode `PENUNJUKAN_LANGSUNG_CONTOH` sama, 1 barang, HPS Rp 800.000. Paket asal tinggal kursi roda, HPS Rp 5.700.000. Baris PR tongkat pindah ke paket baru. Dua penawaran tersalin, masing-masing 1 baris, lengkap, bertanda `SourceQuotationId`; total V1 Rp 760.000 = 400.000 × 0,95 × 2. Penawaran asal tinggal 1 baris. RFQ warisan `CLOSED` tanpa nomor. Riwayat `SPLIT` di kedua paket | `PASS` | `ps015.results.json` |
| `AT-PS-54b` | Penetapan P2 diajukan (`AWARD_PENDING_APPROVAL`), lalu pecah → 409 `PBJ-VAL-144` "…status Menunggu Persetujuan Penetapan." | `PASS` | — |
| `AT-PS-52` | P2 `AWARDED` (komitmen aktif 1): batal tanpa alasan → 422 `PBJ-VAL-148`; batal beralasan → 200 `CANCELLED`, komitmen aktif 0, 2 baris PR bebas, PR tetap `APPROVED`. P3 (tongkat) ditetapkan, nomor PO dicatat → `ORDERED`, lalu batal → 409 `PBJ-VAL-147` | `PASS` | — |

Riwayat putaran, ditulis apa adanya:

| Putaran | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 (run `20261202094921`) | Berhenti sesudah `F-00` | Skrip: kode matriks uji `UJI-PS015-0-<run>` dipakai dua definisi (`PBJ-PAGU` dan `PBJ-PR`) → 400 "Kode approval matrix tersebut sudah digunakan." | Konfigurasi dikembalikan oleh `finally`; kode matriks diberi singkatan definisi (`PG`, `PR`, `PP`, `PT`); fixture parsial disimpan untuk dibersihkan |
| 2 (run `20261202094954`) | 6/6 `PASS` | — | — |

### 5.2 Pembersihan

`cleanup_ps015.py apply` untuk kedua putaran, hapus lunak dalam satu transaksi, atas izin pembersihan data uji 30 November 2026:

- **Putaran 2:** 3 paket, 4 barang dan 4 sumber paket, 3 checklist, 3 RFQ dan 6 undangan, 6 penawaran dan 8 barisnya, 2 penetapan, 2 komitmen, 2 lampiran, 1 pagu, 1 PR dan 4 barisnya (dilepas dari paket), 4 barang katalog, 2 profil vendor dan kategorinya, 2 supplier, 49 policy, 4 pegawai, 4 jabatan, 2 unit (kode `-DEL-<run>`), 4 akun dinonaktifkan dan dikunci.
- **Putaran 1:** 1 pagu, 4 barang, 2 vendor/supplier, 49 policy, 4 pegawai, 4 jabatan, 2 unit, 4 akun.

SELECT sesudahnya: 0 paket, PR, supplier, dan matriks uji aktif. Keempat definisi `Wfl` kembali `Draft`/tidak aktif dengan 0 matriks hidup. Riwayat dokumen, instance `Wfl`, nomor `PKT-000016`..`000018`, dan nomor PO uji dibiarkan sebagai jejak audit.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-52` batal; 409 `PBJ-VAL-147` untuk `ORDERED` | Terpenuhi | `AT-PS-52` |
| `AT-PS-53` pecah menyalin penawaran dan hasil evaluasi, metode tetap | Terpenuhi | `AT-PS-53` |
| `AT-PS-54` 409 `PBJ-VAL-144` (semua barang; sesudah penetapan diajukan) | Terpenuhi | `AT-PS-54a`, `54b` |
| Build | Terpenuhi | Build pengguna 2 Desember 2026 |
| QBE Strict | Terpenuhi | 5 berkas, 0 temuan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Tindakan admin | Centang aksi baru **`ProcurementPackage : Cancel`** di Akses Role untuk peran yang boleh membatalkan paket. Tanpa itu endpoint batal menjawab 403 bagi peran yang belum diberi aksi tersebut |
| Risiko tersisa | Belum ada layar untuk pecah dan batal; sampai `FE-PBJ-PS-007` selesai, keduanya hanya dapat dipanggil lewat API |
| Dependency frontend | `FE-PBJ-PS-007` (aksi pecah dan batal di Detail Paket) kini tidak lagi tertahan backend |
| Perubahan sampingan | `NONE` di source. Di DB uji: fixture dua putaran dihapus lunak; konfigurasi `Wfl` uji dikembalikan |
| Status Git | Tidak ada stage/commit/push |
