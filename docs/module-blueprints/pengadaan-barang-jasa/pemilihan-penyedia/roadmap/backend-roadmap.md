# Pemilihan Penyedia — Roadmap Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `pemilihan-penyedia` (`approved`, `PBJ-DEC-095`) |
| Revisi roadmap | `3` · status `draft` (rencana; tiap task tetap butuh perintah eksekusi tersendiri). Revisi 2 (3 Desember 2026) menambah `BE-PBJ-PS-016` untuk `PBJ-DEC-107`; revisi 3 (3 Desember 2026) menambah `BE-PBJ-PS-017` untuk `PBJ-PS-INT` 1.2 (`PBJ-DEC-140`). Task sebelumnya tidak berubah |
| Tanggal | 26 November 2026 (revisi 1); 3 Desember 2026 (revisi 2 dan 3) |
| Kontrak | set `1.0`: `PBJ-PS-API`, `-STATE`, `-VAL`, `-INT`, `-PERM`, `-TEST`, `-MVP` (semua `approved`); `PBJ-PP-INT` 1.2. Revisi 2: `PBJ-PS-API` 1.2, `PBJ-PS-VAL` 1.1, `PBJ-PS-PERM` 1.1, `PBJ-PS-TEST` 1.2 (`approved`, `PBJ-DEC-107`) dan `02-backend-architecture.md` bagian 13. Revisi 3: `PBJ-PS-INT` 1.2 (`approved`, `PBJ-DEC-140`) dengan bentuk masukan/keluaran di `../../kontrak-pelaksanaan/contracts/integration-contract.md` bagian 2 |
| Keputusan | `PBJ-DEC-066`..`096`; `PBJ-ASM-005`..`009`; `PBJ-AC-022`..`036`; `PBJ-FE-004` (`decision_revision 19`). Revisi 2: `PBJ-DEC-107`, `PBJ-AC-037` (`decision_revision 21`). Revisi 3: `PBJ-DEC-111`, `116`, `117`, `126`, `137`, `140` (`decision_revision 26`) |
| SHA | BE `45b22777` (branch `sukmagp`; catatan approval 26 November 2026 masih di working tree), FE `3e5386679` (branch `sukmagpV2`). Revisi 2: BE `c2e29200`, FE `df22c4e92`. Revisi 3: BE `b6e8a7af`, FE `9e5b174e2` |
| Hash masukan | Lihat `../blueprint-manifest.md` (`input_hashes`, `artifact_hashes`) |
| Repository target | `NewQuilvianSystemBackend` |
| Registry | Submodule `ProcurementManagement / Sourcing` (`Prc`) `ACTIVE` (`PBJ-DEC-096`); master di `MasterData` (`Mst`) |

**Untuk setiap task:** QBE preflight, kesesuaian engineering, penetapan branch, dan wewenang migration diselesaikan
**pada waktu eksekusi** dari `AGENTS.md` backend dan dokumen engineering canonical. Roadmap ini tidak memberi wewenang itu.

**Migration:** tiga task mengubah skema (`BE-PBJ-PS-001`, `003`, `004`), sesuai urutan 8–10 di `../../02-module-map.md`
bagian 3.2. Task menyertakan berkas migration, Designer, dan snapshot. Pembuatan dan penerapan migration ke basis data
masing-masing butuh konfirmasi pemilik pada saat eksekusi (`CLAUDE.md` backend); basis data uji hanya `QuilvianNewDevSukma`.

**Kebijakan uji backend:** tanpa proyek test. Bukti setiap task: QBE, review diff, build Release, uji API manual, dan bukti
basis data sesuai `testing/acceptance-test-matrix.md`, memakai aktor non-SuperAdmin yang dibuat lewat API. Uji persetujuan
memakai matriks `Wfl` **uji** yang dipasang lalu dicabut sesudahnya (pola `BE-PBJ-008`, `BE-PBJ-VD-007`); definisi
`PBJ-PKT-*` tetap tidak aktif sampai SOP (`PBJ-OQ-019`).

**Menyentuh `perencanaan-permintaan`:** `BE-PBJ-PS-003` (kolom baris PR), `BE-PBJ-PS-005` (tiga metode `PBJ-PP-INT` 1.2 di
`ProcurementPurchaseRequestService`), dan `BE-PBJ-PS-006` (saringan lampiran harga di `Common`). Perubahan itu dirancang dan
disetujui sebagai bagian sub-modul ini (`PBJ-DEC-095`; urutan migration 9 milik `pemilihan-penyedia`), sehingga task-nya ada
di roadmap ini, bukan di roadmap `perencanaan-permintaan`. Ketiganya wajib membuktikan regresi `perencanaan-permintaan`
(DoD `04-prd-to-mvp.md` bagian 19).

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Selesai; acceptance criteria dan DoD terbukti di laporan task |
| 🟡 | Sebagian; belum terbukti penuh |
| ⛔ | Terblokir; nama blocker disebut |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

Grafik dipotong menjadi lima blok supaya lebar baris tetap di bawah 100 karakter. `BE-PBJ-PS-006`, `BE-PBJ-PS-007`,
`BE-PBJ-PS-010`, `BE-PBJ-PS-013`, dan `BE-PBJ-PS-014` pada blok berikutnya adalah node yang sama (sambungan), bukan task baru.

Blok 1 — fondasi, paket draf, lampiran:

```text
BE-PBJ-PS-001 ✅ ─┬─> BE-PBJ-PS-002 ✅
                  │
                  └─> BE-PBJ-PS-003 ✅ ─> BE-PBJ-PS-004 ✅ ─> BE-PBJ-PS-005 ✅ ─> BE-PBJ-PS-006 ✅
```

Blok 2 — persiapan, persetujuan, RFQ, penawaran:

```text
BE-PBJ-PS-006 ✅ ─> BE-PBJ-PS-007 ✅ ─> BE-PBJ-PS-008 ✅ ─> BE-PBJ-PS-009 ✅ ─> BE-PBJ-PS-010 ✅
```

Blok 3 — evaluasi, negosiasi, penetapan, nomor PO, pecah dan batal:

```text
BE-PBJ-PS-010 ✅ ─> BE-PBJ-PS-011 ✅ ─> BE-PBJ-PS-012 ✅ ─> BE-PBJ-PS-013 ✅ ─> BE-PBJ-PS-014 ✅ ─> BE-PBJ-PS-015 ✅
```

Blok 4 — revisi 2, penegakan calon evaluator (`PBJ-DEC-107`):

```text
BE-PBJ-PS-007 ✅ ─> BE-PBJ-PS-016 ✅
```

Blok 5 — revisi 3, empat metode untuk `kontrak-pelaksanaan` (`PBJ-PS-INT` 1.2):

```text
BE-PBJ-PS-013 ✅ ─┐
                  │
BE-PBJ-PS-014 ✅ ─┴─> BE-PBJ-PS-017 ✅
```

`BE-PBJ-PS-017` ditunggu `BE-PBJ-KP-004` dan `BE-PBJ-KP-010` di `../../kontrak-pelaksanaan/roadmap/backend-roadmap.md`;
roadmap itu menggambarnya sebagai cermin `[PS]`.

Jumlah pasangan prasyarat → task: **17** (blok 1: 5, blok 2: 4, blok 3: 5, blok 4: 1, blok 5: 2), sama dengan isi kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-PBJ-PS-001` ✅ — 26 November 2026 |
| 2 | `BE-PBJ-PS-001` | `BE-PBJ-PS-002` ✅, `BE-PBJ-PS-003` ✅ — 26 November 2026 |
| 3 | `BE-PBJ-PS-003` | `BE-PBJ-PS-004` ✅ — 26 November 2026 |
| 4 | `BE-PBJ-PS-004` | `BE-PBJ-PS-005` ✅ — 27 November 2026 |
| 5 | `BE-PBJ-PS-005` | `BE-PBJ-PS-006` ✅ — 27 November 2026 |
| 6 | `BE-PBJ-PS-006` | `BE-PBJ-PS-007` ✅ — 27 November 2026 |
| 7 | `BE-PBJ-PS-007` | `BE-PBJ-PS-008` ✅ — 27 November 2026 |
| 8 | `BE-PBJ-PS-008` | `BE-PBJ-PS-009` ✅ — 27 November 2026 |
| 9 | `BE-PBJ-PS-009` | `BE-PBJ-PS-010` ✅ — 27 November 2026 |
| 10 | `BE-PBJ-PS-010` | `BE-PBJ-PS-011` ✅ — 27 November 2026 |
| 11 | `BE-PBJ-PS-011` | `BE-PBJ-PS-012` ✅ — 27 November 2026 |
| 12 | `BE-PBJ-PS-012` | `BE-PBJ-PS-013` ✅ — 30 November 2026 |
| 13 | `BE-PBJ-PS-013` | `BE-PBJ-PS-014` ✅ — 30 November 2026 |
| 14 | `BE-PBJ-PS-014` | `BE-PBJ-PS-015` ✅ |
| 15 | `BE-PBJ-PS-007` | `BE-PBJ-PS-016` ✅ — 3 Desember 2026; revisi 2. Prasyaratnya sudah ✅, jadi boleh langsung dikerjakan; nomor gelombang mengikuti urutan penambahan, bukan kedalaman dependency |
| 16 | `BE-PBJ-PS-013`, `BE-PBJ-PS-014` | `BE-PBJ-PS-017` ✅ — revisi 3. Prasyaratnya sudah ✅, jadi boleh langsung dikerjakan, paralel dengan gelombang 1–2 roadmap `kontrak-pelaksanaan` |

Rantainya sengaja lurus. Setiap tahap membutuhkan data tahap sebelumnya agar kriterianya dapat diuji lewat API: penawaran
butuh RFQ terkirim, evaluasi butuh penawaran, penetapan butuh hasil evaluasi. Frontend berjalan sejajar sejak master siap
(`frontend-roadmap.md`).

**Pemetaan ke gelombang MVP** (`04-prd-to-mvp.md` bagian 20):

- `MVP-PS0` = 001–004 (registry sudah `ACTIVE`; `PS-01`; kolom baris PR; skema).
- `MVP-PS1` = 005–008 (`PS-02` kecuali pecah dan batal; tiga metode baris PR; lampiran harga tertutup).
- `MVP-PS2` = 009–011 (`PS-03`, `PS-04`).
- `MVP-PS3` = 012–015 (`PS-05`, `PS-06`, ditambah pecah dan batal paket).
- Revisi 2: `BE-PBJ-PS-016` memperkuat `PS-04` (evaluasi teknis) sebelum pemakaian nyata; syarat kesiapan K-4 (`G-05`).
- Revisi 3: `BE-PBJ-PS-017` masuk gelombang `MVP-KP0` sub-modul `kontrak-pelaksanaan` (`../../kontrak-pelaksanaan/04-prd-to-mvp.md`
  bagian 20), bukan gelombang MVP `pemilihan-penyedia`. Task ini ada di roadmap ini karena perubahannya milik
  `pemilihan-penyedia` (data paket dan penetapan).

**Penyimpangan urutan yang disengaja.** Kriteria tetap sama, hanya waktu pembuktiannya yang bergeser:

| Butir PRD | Gelombang PRD | Dibangun di | Sebab |
| --- | --- | --- | --- |
| Tiga metode baris PR dan saringan lampiran | `MVP-PS0` | `BE-PBJ-PS-005`, `006` (`MVP-PS1`) | Metode baris PR dan lampiran `PBJ_PACKAGE` baru dapat dibuktikan setelah paket dapat dibuat lewat API |
| `FR-PS-015` pecah, `FR-PS-016` batal | `MVP-PS1` | `BE-PBJ-PS-015` (`MVP-PS3`) | Pecah menyalin penawaran dan hasil evaluasi (`PBJ-DEC-083`); batal melepas komitmen penetapan dan menolak paket `ORDERED` (`PBJ-AC-033`). `AT-PS-52`..`54` butuh data itu |

## Tabel task

| Task ID | Outcome | Requirement / decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko / pemilik | DoD | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-PBJ-PS-001` | Fondasi Sourcing: konstanta, tiga master, data awal, dua definisi `Wfl` | `PBJ-DEC-068`, `069`, `072`, `086`, `096`; `PBJ-ASM-007`, `008`; FR-PS-003 | Kamus data §master; arsitektur §5, §8–§10 | `IdentityModel`, seeder Pengadaan, `ProcurementWorkflowDefinitionSeeder` | 3 model master + konfigurasi, migration `AddProcurementSourcingMasterData`, konstanta `Common`, seeder master, 2 definisi tidak aktif | — | `AT-PS-60`, `61`, `62` (master), `64` | QBE, build, skema DB, seeder 2× | Konstanta `Common` dipakai bersama; pemilik: builder backend | Kriteria + laporan | ✅ 26 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-001.md)) |
| `BE-PBJ-PS-002` | Tiga master pemilihan dapat dikelola | `PBJ-DEC-068`, `095`; `PBJ-ASM-007`; FR-PS-001, 002 | API §Master Data (3 grup); VAL-071 | Pola master `ProcurementVendorDocumentTypes*` | 3 controller × 9 endpoint, 3 service | `BE-PBJ-PS-001` | `UAT-PS-01`, `02`; rentang metode aktif tidak tumpang tindih; dokumen wajib tepat satu dari metode/jenis | API manual | — | Kriteria + laporan | ✅ 26 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-002.md)) |
| `BE-PBJ-PS-003` | Baris PR siap membawa rujukan paket | `PBJ-DEC-071`, `095` | Kamus data `PrcPurchaseRequestLine`; API §Perubahan sub-modul lain | `PrcPurchaseRequestLine`, `ProcurementPurchaseRequestService` (detail) | 2 kolom + index, migration `AddProcurementPurchaseRequestLinePackage`, `packageId` di detail PR | `BE-PBJ-PS-001` | Skema cocok; `packageId` kosong di PR lama; regresi PR | Build, skema DB, API PR | **Menyentuh `perencanaan-permintaan`**; pemilik PR = pengguna sesi (`PBJ-DEC-095`) | Kriteria + regresi + laporan | ✅ 26 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-003.md)) |
| `BE-PBJ-PS-004` | Skema 14 tabel Sourcing berdiri | `PBJ-DEC-070`, `071`, `074`, `078`, `083`, `090`, `091`, `096` | Kamus data §Sourcing; arsitektur §3, §6 | `IdentityModel`, `RowVersion` pola Pengadaan | 14 model + konfigurasi, index unik parsial, migration `AddProcurementSourcing`, penanda izin eksplisit, pendaftaran DI | `BE-PBJ-PS-003` | `AT-PS-60`, `61`, `62` | QBE, build, skema DB, uji batasan (rollback) | Migration besar; jalankan sebelum data produksi ada | Kriteria + laporan | ✅ 26 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-004.md)) |
| `BE-PBJ-PS-005` | Paket draf dibuat dari baris PR | `PBJ-DEC-020`, `022`, `071`, `077`, `079`, `082`, `090`, `091`; FR-PS-010, 011 | API §Procurement Package (daftar, buat, baris, detail, riwayat); `PBJ-PP-INT` 1.2 §2; VAL-120..123 | `ProcurementDataScopeService`, `PrcDocumentHistory`, `ProcurementPurchaseRequestService` | `ProcurementPackagesController` dan `ProcurementPackageService` bagian draf; tiga metode baris PR | `BE-PBJ-PS-004` | `AT-PS-01`..`06`; regresi PR | API manual, DB | **Menyentuh `perencanaan-permintaan`**; harga tertutup di DTO, bukan di layar | Kriteria + regresi + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-005.md)) |
| `BE-PBJ-PS-006` | Lampiran paket aman dan lampiran harga tertutup | `PBJ-DEC-074`, `079`, `080`; `PBJ-CAP-004`, `026` | API §Perubahan sub-modul lain (`/attachments`); PERM §4 | `ProcurementAttachmentService`, `IProcurementDocumentAccessProvider` | Saringan `IsPriceSensitive`, `ProcurementSourcingAccessProvider` (`PBJ_PACKAGE`, `PBJ_RFQ`) | `BE-PBJ-PS-005` | Unggah/daftar oleh Tim Pengadaan; tanpa `ReadPrice` tidak melihat lampiran harga; regresi lampiran | API manual | **Menyentuh `Common` milik `perencanaan-permintaan`** | Kriteria + regresi + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-006.md)) |
| `BE-PBJ-PS-007` | Persiapan paket lengkap | `PBJ-DEC-068`, `073`, `074`, `086`; `PBJ-ASM-007`; FR-PS-012, 013 | API `PUT /{id}`, `method-suggestion`, `criteria`, `evaluators`; VAL-125, 126, 149 | `PrcAttachment` (checklist) | Ubah persiapan, saran dan salinan metode, salinan checklist, kriteria, evaluator | `BE-PBJ-PS-006` | `AT-PS-11`, `12` (validasi), `17` | API manual, DB | — | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-007.md)) |
| `BE-PBJ-PS-008` | Persiapan disetujui lewat `Wfl` | `PBJ-DEC-007`, `038`, `072`, `073`; FR-PS-014 | API `preparation/*`, `approval`, `workflow/synchronize`; STATE §1; VAL-091, 124, 127, 128 | `ProcurementApprovalGateway`, `ProcurementWorkflowLifecycleHandler`, `NumberSeriesAllocator` | Ajukan/tarik/buka ulang, penerap `PBJ_PACKAGE`, kondisi `PBJ_METHOD_OUT_OF_RANGE`, nomor `PKT` | `BE-PBJ-PS-007` | `AT-PS-10`, `12` (kondisi), `13`, `14`, `15`, `16`, `18` | API, DB; matriks uji `Wfl` | Matriks uji wajib dicabut sesudah uji | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-008.md)) |
| `BE-PBJ-PS-009` | RFQ ke vendor layak | `PBJ-DEC-045`, `054`, `075`, `081`, `087`; `PBJ-ASM-006`; FR-PS-020, 021, 023 | API §Procurement RFQ; STATE §2; VAL-129..132, 148 | `ProcurementVendorEligibilityService.GetEligibleAsync`, QuestPDF (pola `AssetMovementDocumentService`) | `ProcurementRfqsController`, `ProcurementRfqService`, dokumen RFQ PDF, nomor `RFQ` | `BE-PBJ-PS-008` | `AT-PS-20`, `21`, `22`, `24`, `35` | API, DB | Zona waktu batas waktu (`NFR-005`) | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-009.md)) |
| `BE-PBJ-PS-010` | Penawaran tercatat dengan PPN dan waktu terima | `PBJ-DEC-067`, `081`, `084`; FR-PS-022 | API §Procurement Quotation (catat, ubah, void, daftar, detail); VAL-133, 134, 148 | `MstSupplier` (penanda pajak) | `ProcurementQuotationsController` dan `ProcurementQuotationService` bagian catat | `BE-PBJ-PS-009` | `AT-PS-23`, `25`, `26` | API, DB | Harga tidak masuk log (`NFR-006`) | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-010.md)) |
| `BE-PBJ-PS-011` | Evaluasi teknis tanpa harga oleh evaluator yang ditunjuk | `PBJ-DEC-074`, `079`, `080`; FR-PS-030..032 | API §Technical Evaluation; VAL-135, 136 | `ProcurementSourcingAccessProvider` (`BE-PBJ-PS-006`) | `TechnicalEvaluationsController`, `ProcurementTechnicalEvaluationService` | `BE-PBJ-PS-010` | `AT-PS-30` (API), `31`, `32`, `33` | API, DB; aktor evaluator tanpa `ProcurementPackage : Read` | Kebocoran harga lewat DTO; uji respons mentah | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-011.md)) |
| `BE-PBJ-PS-012` | Negosiasi dan perbandingan harga | `PBJ-DEC-073`, `085`; `PBJ-ASM-005`; FR-PS-040, 041 | API `negotiations`, `comparison`; VAL-137, 138 | — | Negosiasi per putaran, perbandingan dan peringkat | `BE-PBJ-PS-011` | `AT-PS-34`; terendah ditandai; penawaran terlambat/tidak lengkap tidak berperingkat | API, DB | — | Kriteria + laporan | ✅ 27 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-012.md)) |
| `BE-PBJ-PS-013` | Penetapan disetujui menjadi komitmen pagu per unit | `PBJ-DEC-070`, `073`, `076`, `078`, `085`, `092`, `093`, `094`; FR-PS-042..044 | API §Package Award; STATE §3; VAL-139..143, 146, 148; INT §1 | `ProcurementBudgetCommitmentService`, `ProcurementVendorEligibilityService.CheckAsync`, `ProcurementApprovalGateway` | `ProcurementPackageAwardsController`, `ProcurementAwardService`, penerap `PBJ_PACKAGE_AWARD`, kondisi `PBJ_OVER_HPS` | `BE-PBJ-PS-012` | `AT-PS-40`..`46`, `55` | API, DB; matriks uji `Wfl` | Jumlah komitmen = nilai penetapan; pembulatan ke sumber terakhir | Kriteria + laporan | ✅ 30 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-013.md)) |
| `BE-PBJ-PS-014` | Nomor PO tercatat; unit peminta melihat paketnya | `PBJ-DEC-011`, `079`, `080`; `PBJ-ASM-009`; FR-PS-050, 051 | API `purchase-order`, `request-summary`; VAL-145, 146 | — | Catat nomor PO (`ORDERED`), ringkasan paket per PR tanpa harga | `BE-PBJ-PS-013` | `AT-PS-50`, `51`; `request-summary` tanpa field harga | API, DB; aktor Unit Peminta | — | Kriteria + laporan | ✅ 30 November 2026 ([laporan](../task/report/backend/BE-PBJ-PS-014.md)) |
| `BE-PBJ-PS-015` ✅ | Paket dapat dipecah dan dibatalkan | `PBJ-DEC-077`, `083`; FR-PS-015, 016 | API `split`, `cancel`; STATE §1; VAL-144, 147, 148 | `ProcurementBudgetCommitmentService.ReleaseAsync`, `ReleaseLinesAsync` (`BE-PBJ-PS-005`) | `ProcurementPackageSplitService`, aksi batal | `BE-PBJ-PS-014` | `AT-PS-52`, `53`, `54` | API, DB | Salinan penawaran/evaluasi saat pecah | Kriteria + laporan | ✅ ([laporan](../task/report/backend/BE-PBJ-PS-015.md)) |
| `BE-PBJ-PS-016` | Server hanya menerima calon evaluator baru | `PBJ-DEC-107`; `PBJ-AC-037`; FR-PS-030; kesiapan `G-05` | API 1.2 `PUT /{id}/evaluators`; VAL 1.1 `PBJ-VAL-150`; PERM 1.1 §4; arsitektur §13 | Kueri calon `GetEvaluatorOptionsAsync` | Satu metode pemegang izin `Evaluate` untuk daftar calon dan penolakan; `UpdateEvaluatorsAsync` menolak akun baru bukan calon (422) | `BE-PBJ-PS-007` | `AT-PS-19`; regresi `AT-PS-30`, `E1`..`E4` | QBE, build, API + DB; aktor non-SuperAdmin, izin jabatan lewat API Akses Role lalu dikembalikan | Daftar calon dan penolakan wajib satu sumber; tanpa migration | Kriteria + regresi + laporan | ✅ 3 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-PS-016.md)) |
| `BE-PBJ-PS-017` ✅ | `kontrak-pelaksanaan` membaca paket `ORDERED` dan mengubah komitmen penetapan lewat service pemilik | `PBJ-DEC-111`, `116`, `117`, `126`, `137`, `140`; `PBJ-CAP-034`, `035` | `PBJ-PS-INT` 1.2 bagian akhir; `PBJ-KP-INT` 1.0 §2 | Pembagian per sumber `AllocateAsync` di `ProcurementAwardService`, `ProcurementBudgetCommitmentService`, `ProcurementBudgetService.GetRemainingByCategoryAsync` | 4 metode publik di `ProcurementPackageService` dan `ProcurementAwardService`; pembagian komitmen satu sumber dengan penerap penetapan; tanpa endpoint dan migration | `BE-PBJ-PS-013`, `BE-PBJ-PS-014` | Kriteria kartu (1)–(4); regresi `AT-PS-40`, `45`, `52`..`54` | QBE, build, review kode, uji runtime regresi | Mengubah alur penetapan yang sudah ✅; dipakai `kontrak-pelaksanaan` | Kriteria + regresi + laporan | **SELESAI 3 Desember 2026.** Empat metode `PBJ-PS-INT` 1.2 dan pembagian bersama `AllocateAmountsAsync`; tanpa endpoint dan migration. QBE Strict `PASS` 4 berkas; build pengguna `PASS` (DLL 3 Desember 2026 22.57); review kode terhadap kontrak selesai; uji runtime regresi 15/15 `PASS` (`AT-PS-40`, `41`, `44`, `45`, `46`, `52`..`55`; komitmen IGD 27.500.000 + Rawat Inap 13.750.000 identik). Fixture dan `Wfl` uji dibersihkan. Delta kontrak D-1..D-4 dicatat di laporan. ([laporan](../task/report/backend/BE-PBJ-PS-017.md)) |

## Kartu task

### ✅ `BE-PBJ-PS-001` — Fondasi Sourcing

| Aspek | Isi |
| --- | --- |
| Cakupan | Model `MstProcurementMethod`, `MstProcurementPackageDocumentType`, `MstProcurementPackageDocumentRequirement` (folder `MasterData`) beserta konfigurasi EF (CHECK tepat satu dari `MethodId`/`ProcurementTypeId`); migration `AddProcurementSourcingMasterData`; konstanta `Common` (`ProcurementDocumentTypes` `PBJ_PACKAGE`/`PBJ_PACKAGE_AWARD`/`PBJ_RFQ`, `ProcurementNumberSeries` `PKT`/`RFQ`, `ProcurementPermissions` `SourcingModuleCode` + resource dan action `PERM` §2, `ProcurementStatuses` Package/Rfq/Quotation/Award, `ProcurementWorkflowCodes` `PBJ-PKT-PERSIAPAN`/`PBJ-PKT-PENETAPAN`/`PBJ_OVER_HPS`/`PBJ_METHOD_OUT_OF_RANGE`, aksi riwayat); `ProcurementSourcingMasterSeeder` (dua metode contoh `IsSample`, enam jenis dokumen, tiga dokumen wajib — arsitektur §10); dua definisi `Wfl` di `ProcurementWorkflowDefinitionSeeder` (tidak aktif, tanpa matriks) |
| Di luar cakupan | Endpoint apa pun; 14 tabel `Prc*` (`BE-PBJ-PS-004`) |
| Acceptance criteria | `AT-PS-60` registry `Sourcing` `ACTIVE` dan QBE; `AT-PS-61` build; `AT-PS-62` tiga tabel master cocok kamus data; `AT-PS-64` seeder dua kali tanpa baris berlipat, metode contoh bertanda `IsSample` |
| Verifikasi | QBE Strict, build Release, pemeriksaan skema `QuilvianNewDevSukma`, seeder 2× |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-PS-001.md` |
| **Status** | ✅ **SELESAI 26 November 2026.** Tiga tabel master terpasang di `QuilvianNewDevSukma` dan cocok kamus data (tanpa `SortOrder`, D-1); build Release `--no-incremental` 0 error, 0 warning dari berkas baru/berubah; QBE Strict `PASS` 19 berkas; migration `AddProcurementSourcingMasterData` diterapkan atas izin pemilik, `has-pending-model-changes` bersih; uji batasan 16/16 `PASS` (rollback); seeder 2× tanpa baris berlipat (2 metode contoh `IsSample`, 6 jenis dokumen, 4 dokumen wajib, 2 definisi `PBJ-PKT-*` tidak aktif tanpa matriks). Delta D-1..D-11 di laporan, termasuk perbaikan snapshot model yang tertinggal sejak merge `c97642bb`. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-001.md) |

### ✅ `BE-PBJ-PS-002` — Master pemilihan

| Aspek | Isi |
| --- | --- |
| Cakupan | `ProcurementMethodsController`, `ProcurementPackageDocumentTypesController`, `ProcurementPackageDocumentRequirementsController`, masing-masing sembilan endpoint baku (`PBJ-DEC-037`) dengan saringan tanggal/periode (`PBJ-DEC-055`); tiga service master |
| Acceptance criteria | (1) Sembilan endpoint per master berjalan. (2) Rentang HPS dua metode aktif tidak boleh tumpang tindih. (3) Dokumen wajib menolak isian yang kosong atau mengisi metode **dan** jenis sekaligus (400). (4) Hapus master yang sudah dipakai → 400 `PBJ-VAL-071`, dibuktikan dengan jenis dokumen yang dipakai dokumen wajib; cabang "metode dipakai paket" (`UAT-PS-02`) diuji di `BE-PBJ-PS-007`. (5) Ganti metode contoh dengan metode SOP lalu nonaktifkan contoh (`UAT-PS-01`) |
| Verifikasi | Uji API manual dengan aktor admin non-SuperAdmin; 403 untuk aktor tanpa izin |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 26 November 2026.** 27 endpoint (3 master × 9) dengan kode modul Sourcing; build Release 0 error (0 warning dari berkas baru/berubah), QBE Strict `PASS` 9 berkas; uji runtime 61/61 `PASS` dengan aktor non-SuperAdmin (tumpang tindih rentang 409, batas Rp 50.000.000 tidak bentrok, `UAT-PS-01`, dua cakupan/tanpa cakupan 400, hapus terpakai 400 `PBJ-VAL-071`, 403/401); satu ekspektasi skrip (`DB-01`, huruf `true`) dikoreksi. Tanpa migration. Fixture uji dibersihkan. Cabang "metode dipakai paket" dan "kode terkunci oleh lampiran paket" baru dapat diuji di `BE-PBJ-PS-006`/`007` (D-5, D-7). Laporan: [laporan](../task/report/backend/BE-PBJ-PS-002.md) |

### ✅ `BE-PBJ-PS-003` — Kolom paket pada baris PR (menyentuh `perencanaan-permintaan`)

| Aspek | Isi |
| --- | --- |
| Cakupan | Kolom `PackageId` (`Guid?`, index) dan `PackagedAt` (`DateTimeOffset?`) pada `PrcPurchaseRequestLine` beserta konfigurasi; migration `AddProcurementPurchaseRequestLinePackage`; `GET /purchase-requests/{id}` membawa `packageId` per baris (aditif) |
| Di luar cakupan | Tiga metode `PBJ-PP-INT` 1.2 (`BE-PBJ-PS-005`, pemanggil pertamanya); mengisi `PrcPurchaseRequest.ConvertedPackageId` (sengaja tidak dibuat) |
| Acceptance criteria | (1) Dua kolom nullable dan index cocok kamus data; baris PR lama bernilai kosong. (2) Detail PR membawa `packageId: null`. (3) Regresi PR: buat, ajukan, verifikasi, batal tetap berjalan. (4) Migration dapat dijalankan tanpa henti layanan dan `Down` menghapus kolom |
| Verifikasi | QBE, build Release, skema DB, uji API PR yang sudah ada |
| Risiko / pemilik | Menyentuh tabel milik `perencanaan-permintaan`; disetujui `PBJ-DEC-095` |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ **SELESAI 26 November 2026.** `PackageId` (`uuid` NULL, index) dan `PackagedAt` (`timestamptz` NULL) terpasang di `QuilvianNewDevSukma` lewat migration `AddProcurementPurchaseRequestLinePackage` (tanpa drift, atas izin pemilik); `has-pending-model-changes` bersih; 53 baris PR lama kosong; detail PR membawa `packageId` (aditif). Build Release 0 error (0 warning dari berkas berubah), QBE Strict `PASS` 7 berkas; regresi PR 10/10 `PASS` dengan aktor non-SuperAdmin (buat, ubah, ajukan `PR-000018`, cek stok, selesai verifikasi ditolak 409 `PBJ-VAL-091` fail-closed, batal). Fixture dibersihkan. Temuan: `PBJ-VAL-091` 409 di `PBJ-PP-VAL` vs 422 di `PBJ-PS-VAL` — diputuskan sebelum `BE-PBJ-PS-008`. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-003.md) |

### ✅ `BE-PBJ-PS-004` — Skema Sourcing

| Aspek | Isi |
| --- | --- |
| Cakupan | 14 model di `Areas/Corporate/ProcurementManagement/Sourcing/Models/` dan konfigurasinya di `Repositories/Configurations/Corporate/ProcurementManagement/Sourcing/`; index unik parsial: `PrcPackageItemSource(PurchaseRequestLineId)` untuk baris yang belum dilepas, satu penetapan hidup per paket, nomor paket/RFQ/PO unik, satu RFQ `DRAFT`/`SENT` per paket; `RowVersion` pada paket, RFQ, penawaran, penetapan; migration `AddProcurementSourcing`; `ProcurementSourcingExplicitPermissions.cs` (`ReadAllUnits`, `ReadPrice`); pendaftaran DI di `ProcurementManagementServiceCollectionExtensions` |
| Di luar cakupan | Service dan endpoint |
| Acceptance criteria | `AT-PS-60` (QBE `QBE-MOD-002` lolos untuk folder `Sourcing`); `AT-PS-61`; `AT-PS-62` 14 tabel cocok kamus data dan `dotnet ef migrations has-pending-model-changes` bersih; uji batasan index unik dan CHECK dengan rollback |
| Verifikasi | QBE Strict, build Release, skema DB, uji batasan |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 26 November 2026.** 14 tabel Sourcing terpasang di `QuilvianNewDevSukma` lewat migration `AddProcurementSourcing` (14 `CreateTable`, 48 index, tanpa drift; atas izin pemilik) dan cocok kamus data: 16 index unik parsial, 28 CHECK, 33 FK `RESTRICT`, `RowVersion` pada paket/RFQ/penawaran/penetapan; `has-pending-model-changes` bersih. Build Release 0 error (0 warning dari berkas baru/berubah), QBE Strict `PASS` 32 berkas (`QBE-MOD-002` folder `Sourcing`); uji batasan 26/26 `PASS` (rollback). Delta: `SortOrder` kriteria → `CriterionNo` (D-1); penanda izin eksplisit `ReadAllUnits`/`ReadPrice` **dipindah ke `BE-PBJ-PS-005`** karena registry menolak penanda ke resource tanpa endpoint (D-2); DI belum berubah karena belum ada service (D-3). Laporan: [laporan](../task/report/backend/BE-PBJ-PS-004.md) |

### ✅ `BE-PBJ-PS-005` — Paket draf dan tiga metode baris PR (menyentuh `perencanaan-permintaan`)

| Aspek | Isi |
| --- | --- |
| Cakupan | Metode `GetPackageableLinesAsync`, `MarkLinesPackagedAsync(lineIds, packageId)`, `ReleaseLinesAsync(lineIds, packageId)` di `ProcurementPurchaseRequestService` (`PBJ-PP-INT` 1.2 §2): ikut transaksi pemanggil, idempoten untuk paket yang sama, PR menjadi `CONVERTED_TO_PACKAGE` bila semua baris beli berpaket dan kembali `APPROVED` bila ada yang dilepas. Endpoint `GET /procurement-packages/filters/metadata`, `/`, `/packageable-request-lines`, `/{id}`, `/{id}/history`; `POST /` (gabungan per barang katalog, satu `PrcPackageItemSource` per baris PR beserta kunci garis pagu); `POST /{id}/lines`; `DELETE /{id}/sources/{sourceId}`; cakupan unit (`ReadAllUnits`) dan harga `null` tanpa `ReadPrice`; rujukan `PackagePlanId` |
| Acceptance criteria | `AT-PS-01` (15 kursi roda dari IGD 10 + Rawat Inap 5), `AT-PS-02` (409 `PBJ-VAL-121`), `AT-PS-03` (PR dua baris: `APPROVED` lalu `CONVERTED_TO_PACKAGE`; lepas baris → kembali `APPROVED`), `AT-PS-04` (422 `PBJ-VAL-122`/`123`), `AT-PS-05`, `AT-PS-06` (404 di luar cakupan); regresi PR |
| Risiko / pemilik | Menyentuh service milik `perencanaan-permintaan` (`PBJ-DEC-095`) |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** Sembilan endpoint `ProcurementPackagesController` bagian draf (delapan sesuai kontrak + `GET /summary`, D-1) dan tiga metode `PBJ-PP-INT` 1.2 di `ProcurementPurchaseRequestService` (ikut transaksi pemanggil); penanda `ProcurementPackage : ReadAllUnits`/`ReadPrice` dan DI terdaftar. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 11 berkas. Uji runtime 7185/`QuilvianNewDevSukma` dengan aktor non-SuperAdmin dan PR yang `APPROVED` lewat `Wfl` uji (dicabut sesudah uji): putaran 1 menemukan cacat CHECK `Quantity > 0` saat melepas baris terakhir sebuah barang (diperbaiki); putaran 2 31/32 `PASS`, `T-23` (`AT-PS-05`) `FAIL` karena tabel rencana paket di DB uji kosong, dibuktikan ulang lewat uji susulan `T-23b` `PASS`. `AT-PS-01`..`06` dan regresi PR (alur sampai `APPROVED`, penjaga batal `PBJ-VAL-092` kini per baris) terbukti. Fixture dibersihkan. Delta D-1..D-17 di laporan (antara lain HPS satuan rata-rata tertimbang, `RowVersion` PR berganti saat baris dipaketkan, kecocokan rencana paket belum diputuskan). Laporan: [laporan](../task/report/backend/BE-PBJ-PS-005.md) |

### ✅ `BE-PBJ-PS-006` — Lampiran paket dan lampiran harga tertutup (menyentuh `Common`)

| Aspek | Isi |
| --- | --- |
| Cakupan | `ProcurementSourcingAccessProvider` untuk `PBJ_PACKAGE` dan `PBJ_RFQ`: Tim Pengadaan dan penyetuju `Read`/`Edit`; evaluator `Read` hanya pada paket dengan `PrcPackageEvaluator` aktif atas dirinya. `ProcurementAttachmentService`: lampiran berkategori jenis dokumen `IsPriceSensitive` tidak dikembalikan dan unduhannya 404 bagi pengguna tanpa `ProcurementPackage : ReadPrice`; kategori bebas ditolak untuk kedua jenis dokumen itu |
| Acceptance criteria | (1) Tim Pengadaan mengunggah dan melihat lampiran paket. (2) Aktor yang punya `ProcurementPackage : Read` tanpa `ReadPrice` (bundel Keuangan) tidak melihat Dasar HPS di daftar, dan unduhannya 404. (3) Kategori di luar daftar jenis dokumen ditolak. (4) Regresi lampiran PR, rencana, pagu, dan vendor tidak berubah. Cabang evaluator (`AT-PS-31` bagian lampiran) dibuktikan di `BE-PBJ-PS-011`, karena penugasan evaluator baru ada di `BE-PBJ-PS-007` |
| Risiko / pemilik | Menyentuh fondasi lampiran milik `perencanaan-permintaan` (`PBJ-DEC-095`) |
| DoD | Kriteria + regresi + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** Penyedia akses `PBJ_PACKAGE` dan `PBJ_RFQ` (`ProcurementSourcingAccessProvider` + dua adaptor) dan aturan kategori lewat titik perluasan baru `IProcurementAttachmentCategoryPolicy` di `Common` (D-1): kategori wajib = kode jenis dokumen paket aktif, lampiran `IsPriceSensitive` tidak didaftar dan unduh/ganti/tariknya 404 tanpa `ProcurementPackage : ReadPrice`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 6 berkas. Uji runtime 7185/`QuilvianNewDevSukma` 17/17 `PASS`: kriteria (1)–(3), regresi lampiran PR dan rencana paket, kunci kode jenis dokumen (`BE-PBJ-PS-002` D-5), fail-closed RFQ. Regresi pagu dan vendor lewat jalur kode yang sama (tanpa aturan kategori), tidak diuji tersendiri. Dikecualikan kartu: cabang evaluator (`BE-PBJ-PS-011`); cabang RFQ terbukti di `BE-PBJ-PS-009`/`010` (D-5). Fixture dibersihkan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-006.md) |

### ✅ `BE-PBJ-PS-007` — Persiapan paket

| Aspek | Isi |
| --- | --- |
| Cakupan | `PUT /{id}` (judul, spesifikasi, HPS satuan, metode, alasan di luar rentang); `GET /{id}/method-suggestion`; salinan metode dan aturannya saat dipilih; salinan checklist dari dokumen wajib metode dan jenis; status checklist dari lampiran `PBJ_PACKAGE` berkategori kode jenis; `PUT /{id}/items/{itemId}/criteria`; `PUT /{id}/evaluators`; HPS terkunci setelah disetujui (409 `PBJ-VAL-149`) |
| Acceptance criteria | `AT-PS-11` (HPS Rp 42.750.000 → saran Penunjukan Langsung contoh), `AT-PS-12` (422 `PBJ-VAL-126` tanpa alasan), `AT-PS-17` (ubah master tidak mengubah salinan di paket); hapus metode yang dipakai paket → 400 `PBJ-VAL-071` (`UAT-PS-02`) |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** Amandemen ✅ 2 Desember 2026: `GET /{id}/evaluator-options` (calon evaluator, keputusan pemilik atas delta F-1 `FE-PBJ-PS-003`) — QBE Strict `PASS` 3 berkas, build pengguna berhasil, uji runtime 4/4 `PASS` (`E1`..`E4`). Belum: amandemen `api-contract.md`; `PUT /{id}/evaluators` belum membatasi ke calon ([laporan bagian 8](../task/report/backend/BE-PBJ-PS-007.md)). Semula: `PUT /{id}`, `GET /{id}/method-suggestion`, `PUT /{id}/items/{itemId}/criteria`, `PUT /{id}/evaluators` di service baru `ProcurementPackagePreparationService` (D-1); salinan metode dan checklist saat dipilih; status checklist dari lampiran; HPS terkunci 409 `PBJ-VAL-149`; hapus metode yang dipakai paket 400 `PBJ-VAL-071`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 7 berkas. Uji runtime 7185/`QuilvianNewDevSukma` 20/20 `PASS`: `AT-PS-11`, `AT-PS-12` (bagian persiapan), `AT-PS-17`, `UAT-PS-02`, kriteria, evaluator, kunci status (diset lewat SQL uji), ditambah cabang evaluator lampiran `BE-PBJ-PS-006`. Bagian `AT-PS-12` "kondisi `PBJ_METHOD_OUT_OF_RANGE` di `Wfl`" milik `BE-PBJ-PS-008`. Fixture dibersihkan; master metode contoh dikembalikan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-007.md) |

### ✅ `BE-PBJ-PS-008` — Persetujuan persiapan

| Aspek | Isi |
| --- | --- |
| Cakupan | `POST /{id}/preparation/submit` (validasi HPS, metode, checklist; nomor `PKT` saat pertama diajukan; `Wfl` dulu baru status), `/withdraw`, `/reopen`; `GET /{id}/approval`; `POST /{id}/workflow/synchronize`; `ProcurementSourcingStatusApplier` untuk `PBJ_PACKAGE` (disetujui → `READY_FOR_RFQ` + `ApprovedHpsTotal`; dikembalikan → `PREPARATION_RETURNED`; ditolak → `REJECTED` + `ReleaseLinesAsync`; ditarik → `DRAFT`); kondisi `PBJ_METHOD_OUT_OF_RANGE` |
| Acceptance criteria | `AT-PS-10`, `12` (langkah tambahan aktif), `13`, `14` (422 `PBJ-VAL-091`, paket tetap `DRAFT`), `15`, `16`, `18` |
| Verifikasi | API dan DB; matriks `Wfl` uji dipasang lalu dicabut atas izin pemilik |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** `POST /{id}/preparation/submit`, `/withdraw`, `/reopen`, `GET /{id}/approval`, `POST /{id}/workflow/synchronize` di `ProcurementPackageApprovalService`; penerap `PBJ_PACKAGE` `ProcurementSourcingStatusApplier`; nomor `PKT` saat pertama diajukan; kondisi `PBJ_METHOD_OUT_OF_RANGE`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 6 berkas. Uji runtime 7185/`QuilvianNewDevSukma` 21/21 `PASS` dengan matriks `Wfl` uji `PBJ-PKT-PERSIAPAN` (dipasang sesudah `AT-PS-14`, dicabut sesudah uji): `AT-PS-10`, `12` (dua langkah), `13`, `14`, `15` (setuju, minta revisi, tolak + baris PR dilepas), `16`, `18`. `AT-PS-14` memakai **409** `PBJ-VAL-091` sesuai `PBJ-DEC-097` (kontrak `PBJ-PS-STATE`/`-INT`/`-TEST` 1.1), bukan 422 seperti tertulis di kartu. Bagian "Layar" `AT-PS-15` milik `FE-PBJ-PS-003`. Catatan: nomor `PKT` dialokasikan sebelum `Wfl`, sehingga pengajuan yang ditolak `Wfl` memakan nomor (D-4). Laporan: [laporan](../task/report/backend/BE-PBJ-PS-008.md) |

### ✅ `BE-PBJ-PS-009` — RFQ

| Aspek | Isi |
| --- | --- |
| Cakupan | `ProcurementRfqsController`: metadata, daftar, `eligible-vendors` (irisan kelayakan semua kategori paket), buat/ubah draf, kirim (nomor `RFQ`, paket `RFQ_OPEN`), perpanjang batas waktu sebelum lewat (berlaku untuk semua undangan, tercatat), tutup (paket `EVALUATION`), gagal (paket `READY_FOR_RFQ`, RFQ lama `FAILED` tersimpan), dokumen RFQ PDF tanpa HPS (`PBJ-DEC-087`) |
| Acceptance criteria | `AT-PS-20` (409 `PBJ-VAL-129`), `21` (422 `PBJ-VAL-130`), `22` (422 `PBJ-VAL-131`), `24`, `35` (RFQ ulang bernomor baru) |
| Risiko / pemilik | Batas waktu dibandingkan dalam zona waktu operasional (`AppDateTimeHelper`); PDF memakai QuestPDF yang sudah dipakai `AssetManagement` |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** `ProcurementRfqsController` (12 endpoint: metadata, daftar, `eligible-vendors`, buat, detail, riwayat, dokumen PDF, ubah draf, kirim, perpanjang, tutup, gagal), `ProcurementRfqService`, `ProcurementRfqDocumentService` (PDF tanpa HPS), nomor `RFQ` saat dikirim; ringkasan RFQ di detail paket. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 7 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) putaran 2: 25/25 `PASS` — `AT-PS-20`, `21`, `22`, `24`, `35`, plus pembatalan RFQ draf saat buka ulang (sisa `BE-PBJ-PS-008`). Putaran 1 menemukan urutan pemeriksaan kirim yang keliru (kirim ulang RFQ terkirim dijawab `PBJ-VAL-129`), diperbaiki lalu diuji ulang penuh. Isi teks PDF tidak diperiksa mesin (pembaca PDF tidak terpasang); "tanpa HPS" dijamin struktur data dokumen. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-009.md) |

### ✅ `BE-PBJ-PS-010` — Pencatatan penawaran

| Aspek | Isi |
| --- | --- |
| Cakupan | `POST /procurement-quotations` (waktu diterima, `IsLate` terhadap batas waktu, PPN bawaan dari `MstSupplier`, harga akhir termasuk PPN, `IsComplete`), `PUT /{id}` (sebelum evaluasi/negosiasi), `POST /{id}/void`, `GET /` per RFQ atau paket, `GET /{id}`; pencatat tersimpan untuk aturan `PBJ-DEC-074` |
| Acceptance criteria | `AT-PS-23` (17.10 vs 16.00 → `IsLate`), `25` (`FinalUnitPrice` 2.775.000,00), `26` (422 `PBJ-VAL-133`, 409 `PBJ-VAL-134`) |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** `ProcurementQuotationsController` (`GET /` per RFQ atau paket, `GET /{id}`, `POST /`, `PUT /{id}`, `POST /{id}/void`) dan `ProcurementQuotationService`: waktu terima (tanpa zona = WIB), `IsLate` terhadap batas RFQ, PPN bawaan `MstSupplier`, harga akhir termasuk PPN, `IsComplete`, pencatat tersimpan; ubah hanya pencatat dan sebelum evaluasi/negosiasi; harga tertutup tanpa `ReadPrice`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 4 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) 16/16 `PASS`: `AT-PS-23`, `25`, `26`, plus ubah, batalkan, catat ulang, kunci setelah negosiasi (baris negosiasi uji lewat SQL), RFQ gagal, dan jejak tanpa harga. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-010.md) |

### ✅ `BE-PBJ-PS-011` — Evaluasi teknis

| Aspek | Isi |
| --- | --- |
| Cakupan | `GET /technical-evaluations` (paket yang menugaskan saya), `GET /{packageId}` (tanpa satu pun field harga), `PUT /{packageId}/quotations/{quotationId}` (Lulus/Tidak lulus per baris × kriteria); pencatat penawaran ditolak 403 `PBJ-VAL-135`; paket tidak ditugaskan → 404 |
| Acceptance criteria | `AT-PS-30` (sisi API), `31` (respons tanpa field harga; lampiran Surat Penawaran Harga tidak terdaftar dan unduhannya 404), `32`, `33` (422 `PBJ-VAL-136`) |
| Verifikasi | Respons JSON mentah diperiksa untuk nama field harga apa pun |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** `TechnicalEvaluationsController` (`GET /`, `GET /{packageId}`, `PUT /{packageId}/quotations/{quotationId}`) dan `ProcurementTechnicalEvaluationService`: cakupan per penugasan evaluator (404 bila tidak ditugaskan), data teknis tanpa satu pun field harga, penilaian `PASS`/`FAIL` per baris × kriteria berversi, pencatat ditolak 403 `PBJ-VAL-135`, `FAIL` tanpa alasan 422 `PBJ-VAL-136`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 5 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) 14/14 `PASS` dengan evaluator tanpa `ProcurementPackage : Read`: `AT-PS-30` (API), `31` (JSON mentah tanpa field harga; Surat Penawaran Harga tidak terdaftar, unduh 404), `32`, `33`. Bagian layar `AT-PS-30` milik `FE-PBJ-PS-005`. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-011.md) |

### ✅ `BE-PBJ-PS-012` — Negosiasi dan perbandingan

| Aspek | Isi |
| --- | --- |
| Cakupan | `POST /procurement-quotations/{id}/negotiations` (putaran, peserta, ringkasan, harga baru per baris; tidak boleh naik; hanya penawaran sah dan Lulus); `GET /comparison?packageId=` (per vendor: total akhir, sah/terlambat/tidak lengkap, hasil evaluasi, kelayakan, peringkat, terendah) |
| Acceptance criteria | `AT-PS-34` (422 `PBJ-VAL-137`, `PBJ-VAL-138`); perbandingan menandai terendah di antara penawaran sah, Lulus, dan layak (`PBJ-DEC-085`) |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 27 November 2026.** `POST /procurement-quotations/{id}/negotiations` (putaran, peserta, ringkasan, harga baru per baris; tidak naik; hanya sah dan *Lulus*; butuh `ReadPrice`) dan `GET /procurement-quotations/comparison?packageId=` (keabsahan, simpulan per evaluator, kelayakan vendor terkini, total akhir, peringkat padat, terendah, melebihi HPS; harga tertutup tanpa `ReadPrice`). Status *Lulus* = semua evaluator aktif kecuali pencatat menilai semua butir `PASS`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 3 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) 15/15 `PASS` dengan metode wajib evaluasi: `AT-PS-34` (422 `PBJ-VAL-137`, `PBJ-VAL-138`), terendah hanya di antara sah + Lulus + layak, terlambat/tidak lengkap tanpa peringkat. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-012.md) |

### ✅ `BE-PBJ-PS-013` — Penetapan dan komitmen pagu

| Aspek | Isi |
| --- | --- |
| Cakupan | `ProcurementPackageAwardsController`: daftar, detail, ajukan (aturan HPS, terendah, minimum penawaran, kelayakan saat diajukan; `RankingSnapshotJson`), ajukan ulang, tarik, cabut sebelum PO (`PBJ-DEC-093`), sinkron ulang; penerap `PBJ_PACKAGE_AWARD`: cek ulang kelayakan (tidak layak → `NOT_APPLIED`, `PBJ-DEC-092`), `FindCurrentLineageAsync` per sumber (garis pagu tidak ada → tidak diterapkan + galat sinkron, `PBJ-DEC-094`), `CommitAsync` per garis pagu; kondisi `PBJ_OVER_HPS` |
| Acceptance criteria | `AT-PS-40`..`46`, `55` |
| Verifikasi | API dan DB (jumlah komitmen = nilai penetapan); matriks `Wfl` uji dipasang lalu dicabut |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 30 November 2026.** Amandemen ✅ 2 Desember 2026: `GET /{id}/approval` (linimasa persetujuan penetapan, keputusan pemilik atas delta F-1 `FE-PBJ-PS-006`) — QBE Strict `PASS` 4 berkas, build pengguna berhasil, uji runtime 5/5 `PASS` (`A1`..`A5`). Belum: amandemen `api-contract.md` ([laporan bagian 8](../task/report/backend/BE-PBJ-PS-013.md)). Semula: `ProcurementPackageAwardsController` (metadata, daftar, detail, riwayat, ajukan, ajukan ulang, tarik, cabut, sinkron ulang) dan `ProcurementAwardService`: aturan `PBJ-VAL-139`..`143`, `131` dengan peringkat yang sama dengan perbandingan, `RankingSnapshotJson`, kondisi `PBJ_OVER_HPS`; penerap `PBJ_PACKAGE_AWARD` `ProcurementAwardStatusApplier`: kelayakan diperiksa ulang (`NOT_APPLIED`), nilai dibagi ke sumber menurut kuantitas (sisa pembulatan ke sumber terakhir) lalu `CommitAsync` per garis pagu, garis pagu tidak ada → galat `APPLY_FAILED` di riwayat dan sinkron ulang. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 8 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) putaran 3: 16/16 `PASS` dengan matriks `Wfl` uji `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-PAGU`, `PBJ-VND-BLOKIR` (dicabut sesudah uji): `AT-PS-40`..`46`, `55`; komitmen 27.500.000 + 13.750.000 = 41.250.000. Putaran 1–2 berhenti karena kesalahan skrip uji (bukan aplikasi) dan dibersihkan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-013.md) |

### ✅ `BE-PBJ-PS-014` — Nomor PO dan ringkasan untuk PR

| Aspek | Isi |
| --- | --- |
| Cakupan | `POST /procurement-packages/{id}/purchase-order` (setelah penetapan disetujui, nomor unik antar paket, paket `ORDERED`); `GET /procurement-packages/request-summary?purchaseRequestId=` (`ReadSummary`; nomor, status, vendor terpilih; tanpa harga) |
| Acceptance criteria | `AT-PS-50` (409 `PBJ-VAL-145` menyebut paket pemakainya), `51` (409 `PBJ-VAL-146`); `request-summary` bagi Unit Peminta tanpa field harga |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 30 November 2026.** `POST /procurement-packages/{id}/purchase-order` (`ProcurementPackage : RecordOrder`; hanya paket `AWARDED`, nomor dibuang spasinya dan unik antar paket tanpa peka huruf besar/kecil, paket `ORDERED`, riwayat `RECORD_ORDER`) dan `GET /procurement-packages/request-summary?purchaseRequestId=` (`ProcurementPackage : ReadSummary`; per baris PR berpaket: nomor, judul, status, vendor penetapan disetujui, nomor PO; tanpa harga; cakupan unit PR, pembuat PR, atau `ReadAllUnits`) di `ProcurementPackageOrderService`. Tanpa migration. Build Release 0 error (0 warning dari berkas yang diubah), QBE Strict `PASS` 4 berkas. Uji runtime 7185/`QuilvianNewDevSukma` (host `100.90.85.125`) putaran 2: 13/14 `PASS` + susulan `T-11b` `PASS` (`T-11` gagal satu butir karena fixture skrip tidak memberi Tim Pengadaan `ReadSummary`; 403 perilaku benar, jalur `ReadAllUnits` dibuktikan `T-11b`): `AT-PS-50` (409 `PBJ-VAL-145` menyebut paket pemakainya), `AT-PS-51` (409 `PBJ-VAL-146`), ringkasan Unit Peminta tanpa field harga, cabut penetapan sesudah PO 409 `PBJ-VAL-146` (sisa `BE-PBJ-PS-013`). Matriks `Wfl` uji dicabut sesudah uji; putaran 1 berhenti karena kesalahan encoding skrip dan dibersihkan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-014.md) |

### ✅ `BE-PBJ-PS-015` — Pecah dan batal paket

| Aspek | Isi |
| --- | --- |
| Cakupan | `POST /{id}/split` sampai sebelum penetapan diajukan (paket baru membawa item, sumber, kriteria, evaluator, RFQ warisan, penawaran, hasil evaluasi, metode asal; nomor baru bila sumber sudah bernomor; baris PR pindah `PackageId`); `POST /{id}/cancel` untuk `DRAFT`..`AWARDED` tanpa persetujuan berjalan (lepas komitmen bila ada, `ReleaseLinesAsync`, PR kembali `APPROVED`); `ORDERED` ditolak |
| Acceptance criteria | `AT-PS-52` (409 `PBJ-VAL-147` untuk `ORDERED`), `53`, `54` (409 `PBJ-VAL-144`) |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 2 Desember 2026.** Kode 30 November 2026 (`ProcurementPackageSplitService`, `ProcurementPackageService.CancelAsync`, `POST /{id}/split`, `POST /{id}/cancel` dengan aksi baru `ProcurementPackage : Cancel`); build pengguna `PASS` 2 Desember 2026; QBE Strict `PASS` 5 berkas 0 temuan; uji runtime 6/6 `PASS` (`F-00`, `F-01`, `AT-PS-52`, `53`, `54a`, `54b`); fixture dan konfigurasi `Wfl` uji dibersihkan. Bukti: [BE-PBJ-PS-015](../task/report/backend/BE-PBJ-PS-015.md) |

### ✅ `BE-PBJ-PS-016` — Penegakan calon evaluator (revisi 2)

| Aspek | Isi |
| --- | --- |
| Outcome | Akun yang **baru** ditugaskan sebagai evaluator teknis wajib memegang `ProcurementTechnicalEvaluation : Evaluate` lewat penempatannya. Klien API mana pun tidak lagi dapat menugaskan akun yang tidak bisa menilai, sehingga paket tidak macet di evaluasi karena salah tugas |
| Requirement / decision | `PBJ-DEC-107` (`approved` 3 Desember 2026), `PBJ-AC-037`, FR-PS-030; menutup laporan kesiapan `G-05` |
| Kontrak | `PBJ-PS-API` 1.2 (`PUT /procurement-packages/{id}/evaluators`, 422 `PBJ-VAL-150`), `PBJ-PS-VAL` 1.1, `PBJ-PS-PERM` 1.1 bagian 4, `PBJ-PS-TEST` 1.2 (`AT-PS-19`), `02-backend-architecture.md` bagian 13 |
| Reuse | Kueri pemegang izin di `GetEvaluatorOptionsAsync` (amandemen `BE-PBJ-PS-007`); `ProcurementSourcingValidationException` → 422 (pola `PBJ-VAL-148`) |
| Cakupan | Di `ProcurementPackagePreparationService`: (1) kueri himpunan pemegang izin `Evaluate` menjadi satu metode privat yang dipakai `GetEvaluatorOptionsAsync` dan `UpdateEvaluatorsAsync`; (2) `UpdateEvaluatorsAsync` memeriksa hanya akun baru (belum menjadi evaluator aktif paket), sesudah pemeriksaan akun aktif dan sebelum perubahan apa pun; (3) pesan menyebut nama setiap akun yang ditolak; (4) aksi `Evaluate` tidak terdaftar → himpunan kosong → semua akun baru ditolak. Konstanta `PBJ-VAL-150` bila kode Sourcing disimpan sebagai konstanta |
| Di luar cakupan | Controller, DTO, dan layar (tidak berubah); evaluator lama yang izinnya dicabut (sengaja tidak diperiksa ulang); migration; pemberian izin ke jabatan nyata (admin Akses Role) |
| Dependency | `BE-PBJ-PS-007` ✅ (endpoint evaluator dan amandemen `evaluator-options`) |
| Acceptance criteria | `AT-PS-19`: (a) Dedi berizin + Sari tanpa izin → 422 `PBJ-VAL-150` menyebut Sari, evaluator aktif tetap kosong; (b) Dedi saja → 200; (c) izin jabatan Dedi dicabut, lalu Dedi + Budi → 200, Dedi tetap, Budi ditambah; (d) hasil (a)..(c) konsisten dengan `GET /{id}/evaluator-options`. Regresi: `AT-PS-30` (pencatat ≠ penilai), uji `E1`..`E4` amandemen `BE-PBJ-PS-007`, pemilih evaluator layar `FE-PBJ-PS-003` |
| Verifikasi | QBE Strict; build oleh pengguna; uji API dengan aktor non-SuperAdmin dan izin jabatan yang dipasang lewat API Akses Role lalu dikembalikan; pemeriksaan DB baca-saja `PrcPackageEvaluator` |
| Risiko / pemilik | Bila daftar calon dan penolakan memakai sumber berbeda, layar menawarkan akun yang server tolak; dijaga satu metode bersama. Pemilik: builder backend |
| DoD | Kriteria + regresi + laporan `task/report/backend/BE-PBJ-PS-016.md` |
| **Status** | ✅ **SELESAI 3 Desember 2026.** `UpdateEvaluatorsAsync` menolak akun baru yang bukan calon (422 `PBJ-VAL-150`, menyebut namanya); evaluator lama tidak diperiksa ulang; daftar calon dan penolakan memakai satu metode `GetEvaluateHolderIdsAsync`. Tanpa migration. Build pengguna `PASS` (DLL 3 Desember 2026 11.23), QBE Strict `PASS` 2 berkas. Uji runtime 7184/`QuilvianNewDevSukma` 11/11 `PASS`: `AT-PS-19` (a)–(d), urutan pemeriksaan (409 `PBJ-VAL-090` dan 400 lebih dulu), pencabutan izin lewat API Akses Role, evaluator yang dilepas lalu ditambah lagi, 403 tanpa `Update`; regresi `E1`..`E4` amandemen `BE-PBJ-PS-007` tercakup. Dikecualikan dengan alasan: regresi `AT-PS-30` (service evaluasi tidak disentuh) dan layar `FE-PBJ-PS-003` (frontend tidak berubah). Fixture dan matriks `Wfl` uji dibersihkan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-016.md) |

### ✅ `BE-PBJ-PS-017` — Empat metode untuk kontrak-pelaksanaan (revisi 3)

| Aspek | Isi |
| --- | --- |
| Outcome | Sub-modul `kontrak-pelaksanaan` dapat menyalin paket yang sudah dipesan dan mengubah komitmen pagu penetapan sesudah addendum atau pemutusan, tanpa menulis tabel `pemilihan-penyedia` secara langsung. Pembagian komitmen per unit tetap memakai aturan yang sama dengan penetapan |
| Requirement / decision | `PBJ-DEC-111` (kontrak dari paket `ORDERED`), `116`, `137` (pratinjau melewati sisa pagu), `117` (realokasi sesudah addendum), `126` (komitmen = nilai ber-BAST sesudah pemutusan), `140` (`PBJ-PS-INT` 1.2 disetujui); `PBJ-CAP-034`, `035` |
| Kontrak | `PBJ-PS-INT` 1.2 bagian akhir (`../contracts/integration-contract.md`); bentuk masukan dan keluaran di `../../kontrak-pelaksanaan/contracts/integration-contract.md` bagian 2 |
| Reuse | Pembagian per sumber (`AllocateAsync`, privat di `ProcurementAwardService`) yang dipakai penerap `PBJ_PACKAGE_AWARD`; `ProcurementBudgetCommitmentService`; `ProcurementBudgetService.GetRemainingByCategoryAsync`; pencarian garis pagu berlaku (pola `PBJ-DEC-094`) |
| Cakupan | (1) `ProcurementPackageService.GetOrderedAsync(packageId)`: salinan paket `ORDERED` (penetapan disetujui, barang, harga akhir penawaran terpilih, unit sumber, nomor PO), `null` bila bukan `ORDERED`, tanpa cakupan pengguna. (2) `ListOrderedAsync(departmentIds, search, page, size)`: ringkasan paket `ORDERED` tanpa harga. (3) `ProcurementAwardService.PreviewCommitmentReallocationAsync(awardId, amountByPackageItemId)`: komitmen baru per garis pagu dan tanda melewati sisa pagu (sisa = pagu berlaku − komitmen aktif lain di luar paket ini), tanpa menulis. (4) `ReallocateCommitmentAsync(awardId, amountByPackageItemId, actorUserId)`: menulis komitmen `PBJ_PACKAGE_AWARD` baru dalam transaksi pemanggil; mengembalikan pesan galat bila garis pagu tidak ada. Pembagian per sumber di (3), (4), dan penerap penetapan memakai **satu** metode bersama |
| Di luar cakupan | Endpoint, controller, DTO publik; migration; perubahan status paket atau penetapan; pemanggil di `kontrak-pelaksanaan` (`BE-PBJ-KP-004`, `010`, `011`) |
| Dependency | `BE-PBJ-PS-013` ✅ (penetapan dan pembagian komitmen), `BE-PBJ-PS-014` ✅ (paket `ORDERED` dan nomor PO) |
| Acceptance criteria | (1) QBE Strict `PASS` dan build berhasil. (2) Review kode terhadap `PBJ-PS-INT` 1.2: `GetOrderedAsync` mengembalikan `null` untuk paket bukan `ORDERED`; `ListOrderedAsync` tidak memuat field harga; `PreviewCommitmentReallocationAsync` tidak menulis apa pun; `ReallocateCommitmentAsync` tidak memanggil `SaveChanges` sendiri. (3) Regresi penetapan sesudah pembagian dipindah ke metode bersama: `AT-PS-40` dan `45` menghasilkan komitmen per unit yang sama (contoh 27.500.000 + 13.750.000 = 41.250.000). (4) Regresi batal paket `AT-PS-52`..`54` melepas komitmen seperti sebelumnya. Bukti fungsional keempat metode lewat pemanggilnya dicatat di `BE-PBJ-KP-004` (`AT-KP-02`), `BE-PBJ-KP-010` (`AT-KP-31`, `32`, `35`), dan `BE-PBJ-KP-011` (`AT-KP-43`); bukti itu tidak menahan ✅ task ini |
| Verifikasi | QBE Strict; build oleh pengguna; review kode; uji runtime regresi penetapan dan batal paket dengan matriks `Wfl` uji yang dicabut sesudahnya |
| Risiko / pemilik | Menyentuh alur penetapan yang sudah ✅; bila pembagian penetapan dan realokasi memakai dua sumber, komitmen sesudah addendum bisa berbeda dari penetapan. Pemilik: builder backend; pemilik `pemilihan-penyedia` = pengguna sesi |
| DoD | Kriteria + regresi + laporan `task/report/backend/BE-PBJ-PS-017.md` |
| **Status** | ✅ **SELESAI 3 Desember 2026.** Empat metode `PBJ-PS-INT` 1.2 dan pembagian bersama `AllocateAmountsAsync`; tanpa endpoint dan migration. QBE Strict `PASS` 4 berkas; build pengguna `PASS` (DLL 3 Desember 2026 22.57); review kode terhadap kontrak selesai; uji runtime regresi 15/15 `PASS` (`AT-PS-40`, `41`, `44`, `45`, `46`, `52`..`55`; komitmen IGD 27.500.000 + Rawat Inap 13.750.000 identik). Fixture dan `Wfl` uji dibersihkan. Delta kontrak D-1..D-4 dicatat di laporan. Laporan: [laporan](../task/report/backend/BE-PBJ-PS-017.md) |

## Tidak masuk roadmap ini

- Wajib evaluasi teknis per kategori (`PBJ-DEC-089`) — `POST-MVP`.
- Laporan "direncanakan vs dipaketkan" dan `GetPackagedQuantityByNeedPlanLineKeysAsync` — `POST-MVP`.
- Pemanggil empat metode `PBJ-PS-INT` 1.2 (kontrak, addendum, pemutusan) — roadmap `kontrak-pelaksanaan`.
- Pencocokan nomor PO ke PO Finance — menunggu `PBJ-CAP-014` dan `FIN-OQ-141`.
- Notifikasi aktif di luar `Wfl` — menunggu `PBJ-OQ-015`.
- Pengisian matriks persetujuan nyata dan aktivasi definisi `PBJ-PKT-*` — tindakan admin `Wfl` dari SOP (`PBJ-OQ-019`), bukan task kode.
- Penerapan bundel izin `PBJ-DEC-080` ke jabatan nyata — tindakan Admin Akses Role, bukan task kode.
