# Perencanaan & Permintaan — Roadmap Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `perencanaan-permintaan` (`approved`, `PBJ-DEC-034`) |
| Revisi roadmap | `4` · status `draft` (rencana; tiap task tetap butuh perintah eksekusi tersendiri). Rev 2 menambah `BE-PBJ-012` (`PBJ-DEC-055`); rev 3 menambah `BE-PBJ-016` (`PBJ-DEC-145`..`147`); rev 4 menambah `BE-PBJ-017` dan `BE-PBJ-018` ⛔ (`PBJ-DEC-144`) |
| Tanggal | 12 November 2026; rev 2 17 November 2026 (BE `c6b86a6e`, FE `059b6c612`); rev 3 7 Desember 2026 (BE `6f50daea`, FE `9e5b174e2`); rev 4 11 Desember 2026 (BE `1175a580`, kode sama dengan `a0aa1f32`; FE `f1916a786`) |
| Kontrak | set `1.0`: `PBJ-PP-API`, `-STATE`, `-VAL`, `-INT`, `-PERM`, `-TEST`, `-MVP` (semua `approved`) |
| Keputusan | `PBJ-DEC-001`..`034` (`decision_revision 5`); rev 2: `PBJ-DEC-055`, `PBJ-FE-004` (`decision_revision 13`); kontrak `PBJ-PP-API` 1.4, `-VAL` 1.2, `-TEST` 1.2; rev 3: `PBJ-DEC-145`..`147` (approved 2026-12-07), kontrak `PBJ-PP-API` 1.6, `-TEST` 1.5 (approved 2026-12-07); rev 4: `PBJ-DEC-144` (approved 2026-12-04), kontrak `PBJ-PP-API` 1.6 §Attachment dan `PBJ-PP-VAL` 1.3 (`PBJ-VAL-080`..`083`) tanpa amandemen |
| SHA | BE `100c011d` (branch `sukmagp`), FE `763d665b` (branch `sukmagpV2`) |
| Hash masukan | Lihat `../blueprint-manifest.md` (`input_hashes`, `artifact_hashes`) |
| Repository target | `NewQuilvianSystemBackend` |

**Untuk setiap task:** QBE preflight, kesesuaian engineering, penetapan branch, dan wewenang migration
diselesaikan **pada waktu eksekusi** dari `AGENTS.md` backend dan dokumen engineering canonical. Roadmap ini
tidak memberi wewenang itu.

**Migration:** mengikuti preferensi pemilik 2026-10-05 di `AGENTS.md`. Task yang mengubah skema menyertakan
berkas migration, Designer, dan snapshot, tetapi **tidak menerapkannya** ke basis data. Pemilik menjalankan
`database update` sendiri, dengan urutan database dulu, lalu aplikasi.

**Kebijakan uji backend:** tidak ada task penulisan unit/integration test atau proyek test. Bukti setiap task:
QBE preflight/conformance, review diff dan cakupan, `dotnet restore` + `dotnet build` project aplikasi
(dijalankan di latar belakang karena lama), verifikasi kontrak API manual, serta bukti basis data sesuai
`testing/acceptance-test-matrix.md`.

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Selesai; acceptance criteria dan DoD terbukti di laporan task |
| 🟡 | Sebagian; belum terbukti penuh |
| ⛔ | Terblokir; nama blocker disebut |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

Grafik dipotong menjadi empat blok karena lebar baris. `BE-PBJ-005` dan `BE-PBJ-006` pada blok 2, `BE-PBJ-008`
dan `BE-PBJ-011` pada blok 3, serta `BE-PBJ-009` pada blok 4 (revisi Rencana Kebutuhan Tahunan, `PBJ-DEC-098`..`102`)
adalah node yang sama dengan blok sebelumnya (sambungan), bukan task baru. `BE-PBJ-016` (ringkasan per bagian dan
rincian per baris, `PBJ-DEC-145`..`147`) ada di blok 4; ia menunggu `BE-PBJ-013` dan `BE-PBJ-014`. Blok 5 (rev 4,
`PBJ-DEC-144`) memuat perbaikan kode status lampiran `Common`: `BE-PBJ-004` di blok 5 adalah node yang sama dengan blok 1.

```text
{PBJ-OQ-002 ✅} ─> BE-PBJ-002 ✅ ─┬─> BE-PBJ-004 ✅
                                  │
                                  └─> BE-PBJ-003 ✅ ─┬─> BE-PBJ-006 ✅
                                                     │
BE-PBJ-001 ✅ ───────────────────────────────────────┴─> BE-PBJ-005 ✅
```

```text
BE-PBJ-005 ✅ ─┬─> BE-PBJ-009 ✅ ─┬─> BE-PBJ-011 ✅
               │                  │
               │                  └─────┬─> BE-PBJ-007 ✅ ─┬─> BE-PBJ-008 ✅
               │                        │                  │
               │   BE-PBJ-006 ✅ ───────┘                  │
               │                                           │
               └─> BE-PBJ-010 ✅ ──────────────────────────┘
```

```text
BE-PBJ-008 ✅ ─┬─> BE-PBJ-012 ✅
               │
BE-PBJ-011 ✅ ─┘
```

```text
BE-PBJ-009 ✅ ─> BE-PBJ-013 ✅ ─┬─> BE-PBJ-014 ✅ ─┬─> BE-PBJ-016 ✅
                                │                  │
                                ├──────────────────┘
                                │
                                └─> BE-PBJ-015 ✅
```

```text
BE-PBJ-004 ✅ ─> BE-PBJ-017 ✅ ─┬─> BE-PBJ-018 ⛔
                                │
{PBJ-DEC-144 F-2} ──────────────┘
```

`{PBJ-OQ-002}` = gerbang registry prefix `Prc` dan Area `Corporate / ProcurementManagement`
(`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`), di luar wewenang blueprint.

`{PBJ-DEC-144 F-2}` = gerbang kontrak: perilaku target temuan F-2 (kode dan pesan bagi pengguna tanpa hak ubah atas
dokumen yang belum final, dan bagi dokumen belum final yang jendela unggahnya tertutup) belum tertulis di `PBJ-PP-API`/
`PBJ-PP-VAL` yang approved. Dibuka oleh `design-business-module` `perencanaan-permintaan` beserta approval pemilik.

Jumlah pasangan prasyarat → task: **23**, sama dengan isi kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `BE-PBJ-001` ✅ — 16 November 2026 |
| 1 | `{PBJ-OQ-002}` ✅ diputuskan 2026-11-12 (`PBJ-DEC-035`) | `BE-PBJ-002` ✅ — 16 November 2026 |
| 2 | `BE-PBJ-002` | `BE-PBJ-003` ✅, `BE-PBJ-004` ✅ — 16 November 2026 |
| 3 | `BE-PBJ-003` (+ `BE-PBJ-001` untuk 005) | `BE-PBJ-005` ✅, `BE-PBJ-006` ✅ — 16 November 2026 |
| 4 | `BE-PBJ-005` | `BE-PBJ-009` ✅, `BE-PBJ-010` ✅ — 16 November 2026 |
| 5 | `BE-PBJ-009` (+ `BE-PBJ-006` untuk 007) | `BE-PBJ-007` ✅, `BE-PBJ-011` ✅ — 16 November 2026 |
| 6 | `BE-PBJ-007`, `BE-PBJ-010` | `BE-PBJ-008` ✅ — 16 November 2026 |
| 7 | `BE-PBJ-008`, `BE-PBJ-011` | `BE-PBJ-012` ✅ — 17 November 2026 |
| 5 | `BE-PBJ-009` | `BE-PBJ-013` ✅ — 30 November 2026 |
| 6 | `BE-PBJ-013` | `BE-PBJ-014` ✅ — 30 November 2026 |
| 6 | `BE-PBJ-013` | `BE-PBJ-015` ✅ — 30 November 2026 |
| 7 | `BE-PBJ-013`, `BE-PBJ-014` | `BE-PBJ-016` ✅ — 7 Desember 2026 |
| 3 | `BE-PBJ-004` | `BE-PBJ-017` ✅ — 11 Desember 2026 |
| — | `{PBJ-DEC-144 F-2}`, `BE-PBJ-017` | `BE-PBJ-018` ⛔ — tanpa gelombang sampai gerbang kontrak dibuka |

Gerbang `PBJ-OQ-002` ditutup 12 November 2026: registry `Prc` disetujui (`PBJ-DEC-035`), sehingga `BE-PBJ-002` dapat dimulai.

**Pemetaan ke gelombang MVP** (`04-prd-to-mvp.md` bagian 20):
- `MVP-0` = 001–005.
- `MVP-1` = 006–008.
- `MVP-2` = 009.
- `MVP-3` = 010.
- `MVP-4` = 011.

`BE-PBJ-009` (rencana) dan `BE-PBJ-010` (pagu) maju ke depan `BE-PBJ-007`/`008`, karena pengajuan PR membagi
dalam/luar rencana dan verifikasi menguji pagu. Dengan urutan ini, catatan "semua PR di luar rencana sebelum
MVP-2" pada PRD tidak terjadi.

## Tabel task

| Task ID | Outcome | Requirement / decision | Kontrak | Reuse | Cakupan | Dependency | Status |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-PBJ-001` | Mesin `Wfl` menerima penangan dokumen non-HR dan langkah bersyarat | `PBJ-DEC-019`, `026`, `030`; FR-PBJ-001..003 | `PBJ-PP-INT` 1.0 §1; arsitektur §8 | `WorkflowService`, `WorkflowReferenceLifecycleService` | `Wfl` + 1 kolom + migration | — | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-001.md)) |
| `BE-PBJ-002` | Kerangka Area Pengadaan, riwayat dokumen, cakupan unit | `PBJ-DEC-020`, `PBJ-OQ-002` | `PBJ-PP-PERM` §1, §4–5; kamus data §5 | `AspNetUserOrganization` | Area baru, 1 tabel | `{PBJ-OQ-002}` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-002.md)) |
| `BE-PBJ-003` | Katalog, kategori, jenis, sumber dana + data awal | `PBJ-DEC-022`, `024`, `033` (`G-07`) | API §Master Data; VAL-070..072 | `NumberSeriesAllocator`, `MstMeasurement`, `MstDrug` | 4 tabel Mst, 2 controller | `BE-PBJ-002` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-003.md)) |
| `BE-PBJ-004` | Lampiran berversi dengan cek isi berkas | `PBJ-DEC-023`; FR-PBJ-020..021 | API §Attachment; VAL-080..083 | pola `WorkflowFileStorageService` (acuan, tidak dipanggil) | 1 tabel, 1 controller | `BE-PBJ-002` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-004.md)) |
| `BE-PBJ-005` | Gerbang approval Pengadaan + definisi `PBJ-*` di-seed | `PBJ-DEC-007`, `016`, `019`, `027` | INT §1; arsitektur §8, §10 | `WorkflowService.CreateAsync/SubmitAsync` | 2 service, seeder | `BE-PBJ-001`, `BE-PBJ-003` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-005.md)) |
| `BE-PBJ-006` | PR draft: buat, ubah, daftar, ringkasan, detail, riwayat | `PBJ-DEC-020`, `022`; FR-PBJ-030, 033 | API §Purchase Request (GET, POST, PUT, history); VAL-002..005, 010, 090 | — | 2 tabel, 1 controller | `BE-PBJ-003` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-006.md)) |
| `BE-PBJ-007` | PR diajukan bernomor, dibagi dalam/luar rencana; batal dan tarik | `PBJ-DEC-014`, `016`, `025`/`031`, `029`, `033` (`G-04`); FR-PBJ-030..035 | API submit/cancel/plan-line-options; STATE §1; VAL-001..012, 093 | `NumberSeriesAllocator` | service kuota + aksi | `BE-PBJ-006`, `BE-PBJ-009` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-007.md)) |
| `BE-PBJ-008` | Verifikasi, cek stok, kirim ke approval, sinkron hasil | `PBJ-DEC-008`, `027`, `030`; FR-PBJ-040..044 | API §Verification; STATE §1, §5; VAL-020, 021, 030, 091, 092 | `Wfl` (via 005) | 1 service, 1 controller, penangan | `BE-PBJ-007`, `BE-PBJ-010` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-008.md)) |
| `BE-PBJ-009` | Rencana kebutuhan berversi, revisi, banding versi | `PBJ-DEC-014`, `033` (`G-05`); FR-PBJ-050..053 | API §Need Plan; STATE §2; VAL-040..044 | — | 2 tabel, 1 controller | `BE-PBJ-005` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-009.md)) |
| `BE-PBJ-010` | Pagu berversi, sisa pagu, layanan komitmen | `PBJ-DEC-009`, `030`, `033`; FR-PBJ-060..062 | API §Budget; STATE §4; VAL-060..062; INT §2 | — | 2 tabel, 1 controller | `BE-PBJ-005` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-010.md)) |
| `BE-PBJ-011` | Konsolidasi dan rencana paket | `PBJ-DEC-028`, `033`; FR-PBJ-070..072 | API §Consolidation, §Package Plan; STATE §3; VAL-050, 051 | — | 2 tabel, 2 controller | `BE-PBJ-009` | ✅ 16 November 2026 ([laporan](../task/report/backend/BE-PBJ-011.md)) |
| `BE-PBJ-012` | Saringan Tanggal awal/akhir dan Periode pada semua daftar Pengadaan | `PBJ-DEC-055`, `PBJ-FE-004` | API 1.4 konvensi "Saringan tanggal daftar"; VAL-094 | `AppDateTimeHelper.OperationalDate`; pola periode Master Data Supplier | 1 helper `Common`, 7 query DTO, 7 respons metadata, 9 service daftar | `BE-PBJ-008`, `BE-PBJ-011` | ✅ 17 November 2026 ([laporan](../task/report/backend/BE-PBJ-012.md)) |
| `BE-PBJ-013` | Rencana kebutuhan tiga tahap: langkah `PBJ-RKB` baru, tahap per dokumen, visibilitas bertahap dan angka tertutup, `view` daftar, batal `RETURNED`, penolakan unit berbeda | `PBJ-DEC-098`, `100`, `101`, `102` | API 1.5 §Need Plan; STATE 1.1 §2; VAL-045; PERM 1.4 | `ProcurementDataScopeService`, `Wfl` step instance, pola `ReadPrice` | service + DTO + seeder, tanpa migration | `BE-PBJ-009` | ✅ 30 November 2026 ([laporan](../task/report/backend/BE-PBJ-013.md)) |
| `BE-PBJ-014` | Koreksi Keuangan berjejak audit dan nilai awal per baris | `PBJ-DEC-099`, `101` | API 1.5 §Need Plan (`finance-corrections`); STATE 1.1 §2; VAL-046..049; PERM 1.4 | `PrcDocumentHistory`, `TrxWorkflowApproverAssignment` | service + DTO + controller, tanpa migration | `BE-PBJ-013` | ✅ 30 November 2026 ([laporan](../task/report/backend/BE-PBJ-014.md)) |
| `BE-PBJ-015` | Lampiran rencana tertutup bagi pembaca yang angkanya tertutup; seed sumber penyetuju `PBJ-RKB` berbasis matriks per unit dan jabatan | `PBJ-DEC-103`, `104` | PERM 1.5; API 1.5 (lampiran); TEST 1.4 (`AT-PP-79`, `80`) | `IProcurementDocumentAccessProvider`, `ProcurementAttachmentService`, `MstApprovalMatrix` | 1 interface (anggota bawaan), 2 service, seeder; tanpa migration | `BE-PBJ-013` | ✅ 30 November 2026 ([laporan](../task/report/backend/BE-PBJ-015.md)) |
| `BE-PBJ-016` | Ringkasan per bagian × tahun dan rincian satu baris per barang lintas versi, dengan status turunan, progres pengadaan, dan hitungan sesuai saringan | `PBJ-DEC-145`, `146`, `147`; `PBJ-AC-047`, `048` | API 1.6 §Need Plan (Amendment 1.6: `units`, `lines`, `lines/summary`); TEST 1.5 | `NeedPlanReader`/`Visible`/`ApplyView`, riwayat `FINANCE_CORRECT`, `ProcurementPlanQuotaService.GetUsageAsync` | 1 service baru, 1 berkas DTO, 1 service + 1 controller diperbarui, DI; tanpa migration | `BE-PBJ-013`, `BE-PBJ-014` | ✅ 7 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-016.md); data uji dibersihkan 7 Desember 2026) |
| `BE-PBJ-017` | Unggah lampiran menjawab 201 dan setiap penolakan 409/422 membawa `errors.code`, sesuai kontrak yang sudah approved | `PBJ-DEC-144` (F-1); FR-PBJ-020..021 | API 1.6 §Attachment (`AttachmentResponse (201)`; 422 `080`..`082`; 409 `083`); VAL 1.3 `080`..`083` | `ProcurementAttachmentValidationException.Code`, `ProcurementAttachmentConflictException.Code`; pola `ApiResponse<object>.Fail(..., new { code })` | 1 controller `Common`; tanpa migration, model, izin | `BE-PBJ-004` | ✅ 11 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-017.md); data uji dibersihkan 11 Desember 2026) |
| `BE-PBJ-018` | Penolakan unggah menyebut sebab sebenarnya (tanpa hak ubah vs. dokumen terkunci), bukan selalu "Dokumen sudah final" | `PBJ-DEC-144` (F-2) | Belum ada: menunggu amandemen `PBJ-PP-API`/`PBJ-PP-VAL` | Ditetapkan desain | Ditetapkan desain | `{PBJ-DEC-144 F-2}`, `BE-PBJ-017` | ⛔ Terblokir: kontrak target F-2 belum ditulis dan disetujui |

## Kartu task

### ✅ `BE-PBJ-001` — Perluasan mesin approval `Wfl`

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** Kriteria 1–5 terbukti di runtime; build `PASS`, QBE `PASS`. `AT-PP-35` dijalankan dengan dokumen HR pengganti (`WorkforceStaffingStandard`: buat, ajukan, setujui → `Completed`, langkah tanpa kode kondisi dibuat, penangan HR dipanggil lebih dulu) karena master cuti/lembur dev kosong; empat bug HR lama tercatat untuk pemilik HR. Laporan: [laporan](../task/report/backend/BE-PBJ-001.md) |
| Outcome | Modul non-HR dapat mendaftarkan penangan dokumen, dan langkah approval dapat dibuat bersyarat |
| Cakupan | Baru: `Areas/Corporate/HumanResource/WorkflowManagement/Services/IWorkflowReferenceLifecycleHandler.cs` (`bool CanHandle(string referenceType)`, `Task<WorkflowReferenceLifecycleSynchronizationResult> SynchronizeAsync(TrxWorkflowInstance, Guid actorUserId, bool allowAutoApply, CancellationToken)`). Diperbarui: `WorkflowReferenceLifecycleService.SynchronizeAsync` memanggil `IEnumerable<IWorkflowReferenceLifecycleHandler>` sebelum fallback `IsHandled = false`; `WorkflowService` melewati `MstWorkflowStep` yang `ActivationConditionCode`-nya tidak ada pada `RequestContext.conditionCodes`; `WorkflowRequestContext.Parse` membaca `conditionCodes`; `MstWorkflowStep` + konfigurasi EF + migration `AddWorkflowStepActivationCondition` (Designer + snapshot) |
| Di luar cakupan | Perbaikan jalur V2 (`WorkflowInstanceCreationService` fallback, `WorkflowRoutingMatrixService` hardcode): temuan terpisah untuk pemilik `Wfl` |
| Acceptance criteria | (1) Instance dengan `ReferenceType` HR tetap ditangani penangan HR yang sama. (2) Penangan terdaftar dipanggil untuk tipe yang ia klaim. (3) Langkah ber-kode dibuat hanya bila kode ada di konteks. (4) Langkah tanpa kode (`null`) selalu dibuat. (5) Migration hanya menambah satu kolom nullable |
| Verifikasi | QBE preflight; build; review diff (hanya berkas di atas); API manual: ajukan dan setujui cuti/lembur sebelum dan sesudah (`AT-PP-35`); DB: kolom ada, data lama `NULL` setelah pemilik menerapkan migration |
| Risiko / pemilik | Menyentuh mesin bersama; regresi HR. Pemilik: pengguna sesi (`PBJ-DEC-026`) |
| DoD | Kriteria 1–5 terbukti dan laporan `task/report/backend/BE-PBJ-001.md` ditulis |

### ✅ `BE-PBJ-002` — Kerangka Area Pengadaan

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** Kriteria 1–4 terbukti; QBE Strict `PASS` (53 berkas); skema `PrcDocumentHistory` ada (`AT-PP-62`); cakupan unit terbukti runtime (`AT-PP-08`, `B-02`). Laporan: [laporan](../task/report/backend/BE-PBJ-002.md) |
| Outcome | Fondasi bersama siap dipakai task berikutnya |
| Cakupan | `ProcurementManagementServiceCollectionExtensions` + panggilan di `Program.cs`; `Common/Constants/*` (jenis dokumen, status, deret nomor dengan `NEVER` dan 6 digit sesuai `PBJ-DEC-031`, kode workflow); `PrcDocumentHistory` + konfigurasi + `DbSet` + migration `AddProcurementFoundation` (bagian riwayat); `ProcurementDocumentHistoryWriter`; `ProcurementDataScopeService` (cakupan dari `AspNetUserOrganization` aktif atau semua bila `<resource dokumen> : ReadAllUnits`, `PBJ-DEC-036`) |
| Acceptance criteria | (1) QBE conformance lulus untuk Area baru. (2) Riwayat hanya bisa ditambah, tidak ada metode ubah/hapus. (3) Pengguna tanpa penempatan aktif mendapat cakupan kosong. (4) Izin `ProcurementCrossUnit : Read` terdaftar di registry izin — **delta `PBJ-DEC-036`:** diganti penanda `<resource dokumen> : ReadAllUnits` yang didaftarkan task controller dokumennya; di task ini cukup `ProcurementDataScopeService` menanyakan aksi itu dan menolak bila belum terdaftar |
| Verifikasi | QBE (`AT-PP-60`); build; DB skema `PrcDocumentHistory` |
| Risiko / pemilik | Penamaan bisa berubah bila registry menetapkan prefix lain; seluruh task berikut ikut menyesuaikan |
| DoD | Kriteria 1–4 + laporan |

### ✅ `BE-PBJ-003` — Katalog dan master

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-50`, `51`, `64` `PASS` runtime; `PBJ-VAL-071` mencakup PR, rencana, rencana paket, pagu. Laporan: [laporan](../task/report/backend/BE-PBJ-003.md) |
| Cakupan | Model `MstProcurementType`, `MstProcurementItemCategory`, `MstProcurementFundSource`, `MstProcurementItem` + konfigurasi + migration (bagian master `AddProcurementFoundation`); `ProcurementCatalogService`; `ProcurementItemsController`, `ProcurementMasterDataController` (endpoint §Master Data); seeder idempoten (4 jenis, kategori `UMUM`, sumber dana `OPERASIONAL`/`INVESTASI`); deret `PBJ_ITEM`/`KTL` |
| Acceptance criteria | (1) Kode `KTL-000001` dst. dibuat server. (2) `PBJ-VAL-070`, `071`, `072` berlaku. (3) Seeder dua kali tidak menggandakan data. (4) Barang terpakai hanya bisa dinonaktifkan |
| Verifikasi | API manual `AT-PP-50`, `51`; DB `AT-PP-64`; build; QBE |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-004` — Lampiran

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-53`..`56` `PASS` runtime (berkas berbahaya ditolak tanpa tersimpan, 11 MB ditolak, versi 2 berlaku, unit lain 404, `Content-Disposition: attachment`). Laporan: [laporan](../task/report/backend/BE-PBJ-004.md) |
| Cakupan | `PrcAttachment` + konfigurasi + migration; `ProcurementAttachmentService` (daftar ekstensi dan ukuran dari `Procurement:Attachment:*`, cek tanda tangan berkas, nama acak, versi via `AttachmentKey`, cek hak dokumen induk lewat registrasi penyedia akses per `DocumentType`); `ProcurementAttachmentsController`; entri `appsettings` |
| Acceptance criteria | (1) `AT-PP-53`: HTML, PDF berisi HTML, dan EXE berganti nama ditolak tanpa berkas tersimpan. (2) `AT-PP-54`: batas ukuran. (3) `AT-PP-55`: versi. (4) `AT-PP-56`: unduh oleh unit lain → 404. (5) Unduhan memakai `Content-Disposition: attachment` |
| Catatan | Penyedia akses per `DocumentType` didaftarkan oleh task pemilik dokumen (`BE-PBJ-006`, `009`, `010`, `011`). Sebelum terdaftar, tipe dokumen itu ditolak (*fail-closed*) |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-005` — Gerbang approval Pengadaan

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** Kriteria 1–4 `PASS` runtime; instance nyata `PBJ-RKB`/`PR`/`RPK`/`PAGU` atas nama pemohon disetujui end-to-end; seeder idempoten (`AT-PP-64`). Cacat `Wfl` yang menahan `CreateAndSubmitOnBehalfAsync` diperbaiki di `BE-PBJ-009`. Laporan: [laporan](../task/report/backend/BE-PBJ-005.md) |
| Cakupan | `ProcurementApprovalGateway` (pilih kode definisi, susun `RequestContext` dengan `amount` dan `conditionCodes`, `CreateAsync` + `SubmitAsync` dengan `IdempotencyKey = <ReferenceType>:<DocumentId>:<SubmissionCount>`); kerangka `ProcurementWorkflowLifecycleHandler` (klaim `PBJ_*`, delegasi ke penerap per jenis dokumen yang didaftarkan task pemiliknya; periksa ulang penyetuju ≠ pengusul); seeder 5 definisi `PBJ-PR`, `PBJ-PR-MENDESAK`, `PBJ-RKB`, `PBJ-RPK`, `PBJ-PAGU` (`WorkflowCategory = "Procurement"`, `AllowSelfApproval = false`, langkah `PBJ_OVER_BUDGET` dan `PBJ_OUT_OF_PLAN` ber-kode kondisi) dengan baris matriks fallback **[NILAI AWAL]** |
| Acceptance criteria | (1) Gateway membuat instance satu kali untuk kunci idempoten yang sama. (2) Definisi tidak aktif → galat yang dipetakan ke `PBJ-VAL-091`. (3) Penangan terdaftar di DI dan diklaim untuk `PBJ_*`. (4) Seeder idempoten |
| Verifikasi | Build; DB definisi/langkah/matriks; uji manual lewat dokumen uji di `BE-PBJ-009` (instance pertama nyata) |
| DoD | Kriteria + laporan. Nilai matriks dari SOP (`PBJ-OQ-019`) **bukan** syarat DoD |

### ✅ `BE-PBJ-006` — PR draft

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-08`, `09` `PASS` runtime; hanya pembuat yang dapat mengubah (403). Laporan: [laporan](../task/report/backend/BE-PBJ-006.md) |
| Cakupan | `PrcPurchaseRequest`, `PrcPurchaseRequestLine` + konfigurasi + migration `AddProcurementPurchaseRequest`; `ProcurementPurchaseRequestService` (buat, ubah dengan `ExpectedRowVersion`, daftar tersaring cakupan, ringkasan, detail, riwayat); `PurchaseRequestsController` (`GET /`, `/summary`, `/{id}`, `POST /`, `PUT /{id}`, `GET /{id}/history`); penyedia akses lampiran `PBJ_PR` |
| Acceptance criteria | (1) Draft tanpa nomor. (2) `AT-PP-08`: unit lain → 404. (3) `AT-PP-09`: data basi → 409. (4) Hanya pembuat yang dapat mengubah. (5) `PBJ-VAL-002`..`005` saat simpan |
| Delta `PBJ-DEC-036` | Daftarkan `[assembly: AccessExplicitPermission]` `ProcurementRequest : ReadAllUnits` bersama controller task ini, dan pakai `ProcurementDataScopeService` dengan resource `ProcurementRequest` |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-007` — Pengajuan, batal, tarik PR

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-01`..`07`, `10`, `36` `PASS` runtime (21 skenario; dua pengajuan bersamaan tetap 6 dalam rencana); build `PASS` (0 error, 601 warning baseline); QBE `PASS`. Laporan: [laporan](../task/report/backend/BE-PBJ-007.md) |
| Cakupan | `ProcurementPlanQuotaService` (sisa per `NeedPlanLineKey` dari rencana `APPROVED` berlaku dikurangi PR berstatus pemakan; advisory lock `pg_advisory_xact_lock` per kunci); aksi `submit` (validasi `PBJ-VAL-001`..`012`, alokasi nomor `PBJ_PR` saat pertama, pembagian dalam/luar rencana, `SubmissionCount++`, riwayat); `cancel` (termasuk tarik dari `PENDING_APPROVAL` lewat `Wfl` withdraw); `GET /plan-line-options`; header `Idempotency-Key` |
| Acceptance criteria | `AT-PP-01` s.d. `AT-PP-07`, `AT-PP-10`, `AT-PP-36` |
| Catatan | `AT-PP-36` (tarik) baru dapat dibuktikan penuh setelah `BE-PBJ-008` membuat instance; sampai itu task ini boleh 🟡 untuk kriteria tersebut saja |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-008` — Verifikasi dan approval PR

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-20`..`28`, `30`..`34` `PASS` runtime (29 skenario); delta: `POST /{id}/workflow/synchronize`. Approval memakai matriks **uji** dev (SOP `PBJ-OQ-019` belum). Laporan: [laporan](../task/report/backend/BE-PBJ-008.md) |
| Cakupan | `ProcurementPurchaseRequestVerificationService` + `PurchaseRequestVerificationsController` (antrean, daftar cek stok, catat cek stok, `complete`, `return`, `reject`, `cancel-approved`); hitung `PurchaseQuantity`/`PurchaseTotal`; uji lewat pagu per kategori lewat `ProcurementBudgetService`; tanda `IsOutOfPlan`/`IsOverBudget` → `conditionCodes`; pemilihan definisi normal/mendesak; penerap status `PBJ_PR` pada penangan (`state-transition-matrix` §5); verifikator ≠ pengusul |
| Acceptance criteria | `AT-PP-20` s.d. `AT-PP-28`, `AT-PP-30` s.d. `AT-PP-34` |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-009` — Rencana kebutuhan

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-40`, `41`, `42` + instance `PBJ-RKB` pertama end-to-end `PASS` (32 skenario); migration `AddProcurementNeedPlan` diterapkan ke dev. Termasuk pemulihan snapshot EF (rusak oleh merge `27fac19c`) dan perbaikan `Wfl` `AddStatusHistory`/`AddComment`. Laporan: [laporan](../task/report/backend/BE-PBJ-009.md) |
| Cakupan | `PrcNeedPlan`, `PrcNeedPlanLine` + migration `AddProcurementNeedPlan`; `ProcurementNeedPlanService`; `NeedPlansController` (semua endpoint §Need Plan); penerap status `PBJ_NEED_PLAN` (perpindahan `IsCurrentVersion` dan `SUPERSEDED` dalam satu transaksi); penyedia akses lampiran; `PBJ-VAL-042` terhadap pemakaian PR |
| Acceptance criteria | `AT-PP-40`, `41`, `42`; instance `Wfl` pertama nyata untuk `PBJ-RKB` disetujui end-to-end (sekaligus bukti `BE-PBJ-005`) |
| Delta `PBJ-DEC-036` | Daftarkan `[assembly: AccessExplicitPermission]` `ProcurementNeedPlan : ReadAllUnits` bersama controller task ini, dan pakai `ProcurementDataScopeService` dengan resource `ProcurementNeedPlan` |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-010` — Pagu

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-45`, `46` `PASS` runtime (12 skenario); migration `AddProcurementBudget` diterapkan ke dev; delta `GET /remaining` memakai `ProcurementBudget : Read`. Laporan: [laporan](../task/report/backend/BE-PBJ-010.md) |
| Cakupan | `PrcBudget` (dengan `LineageKey`), `PrcBudgetCommitment` + migration `AddProcurementBudget`; `ProcurementBudgetService` (CRUD, ajukan, revisi, `GET /remaining`); `ProcurementBudgetCommitmentService` (`CommitAsync`/`ReleaseAsync`, belum ada pemanggil); `BudgetsController`; penerap status `PBJ_BUDGET` |
| Acceptance criteria | `AT-PP-45`, `46`; sisa = pagu berlaku − komitmen aktif |
| Catatan | Komitmen untuk uji `AT-PP-45`/`46` diisi lewat data uji di basis data karena pemanggilnya ada di sub-modul `pemilihan-penyedia` |
| Delta `PBJ-DEC-036` | Daftarkan `[assembly: AccessExplicitPermission]` `ProcurementBudget : ReadAllUnits` bersama controller task ini, dan pakai `ProcurementDataScopeService` dengan resource `ProcurementBudget` |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-011` — Konsolidasi dan rencana paket

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 November 2026.** `AT-PP-43`, `44` + revisi di bawah alokasi paket ditolak `PASS` runtime (14 skenario); migration `AddProcurementPackagePlan` diterapkan ke dev. Laporan: [laporan](../task/report/backend/BE-PBJ-011.md) |
| Cakupan | `PrcPackagePlan`, `PrcPackagePlanLine` + migration `AddProcurementPackagePlan`; `ProcurementPlanConsolidationService`, `ProcurementPackagePlanService`; `PlanConsolidationsController`, `PackagePlansController`; penerap status `PBJ_PACKAGE_PLAN`; menambah pemeriksaan alokasi paket ke `PBJ-VAL-042` milik `BE-PBJ-009` |
| Acceptance criteria | `AT-PP-43`, `44`; revisi rencana di bawah alokasi paket ditolak |
| Delta `PBJ-DEC-036` | Daftarkan `[assembly: AccessExplicitPermission]` `ProcurementPackagePlan : ReadAllUnits` bersama controller task ini, dan pakai `ProcurementDataScopeService` dengan resource `ProcurementPackagePlan` |
| DoD | Kriteria + laporan |

### ✅ `BE-PBJ-012` — Saringan tanggal dan periode daftar

| Aspek | Isi |
| --- | --- |
| Outcome | Setiap daftar Pengadaan dapat disaring menurut tanggal data dibuat, lewat rentang tanggal atau periode cepat, sehingga baris filter standar `PBJ-FE-004` punya data yang benar dari server |
| Jejak | `PBJ-DEC-055`, `PBJ-FE-004`; `PBJ-PP-API` 1.4 (konvensi "Saringan tanggal daftar"); `PBJ-PP-VAL` 1.2 (`PBJ-VAL-094`) |
| Cakupan | Helper `Common` penentu rentang (`startDate`, `endDate`, `customPeriod` → batas UTC dari tanggal operasional) dan daftar pilihan periode; tambahan `StartDate`/`EndDate`/`CustomPeriod` pada `ProcurementReferenceQuery`, `ProcurementItemQuery`, `BudgetQuery`, `NeedPlanQuery`, `PackagePlanQuery`, `StockCheckQuery`, dan `CustomPeriod` pada `PurchaseRequestQuery`; penerapan di service daftar PR, antrean verifikasi, cek stok, rencana kebutuhan, pagu, rencana paket, katalog, kategori, sumber dana, jenis pengadaan; `customPeriods` pada respons `filters/metadata`; galat rentang PR berpindah dari `PBJ-VAL-007` ke `PBJ-VAL-094` |
| Di luar cakupan | Kotak masuk `Wfl` dan konsolidasi (`PBJ-DEC-057`); perubahan skema (tidak ada migration) |
| Acceptance criteria | `AT-PP-65`: setiap daftar hanya mengembalikan data yang dibuat dalam rentang; `customPeriod=thismonth` sama dengan rentang bulan berjalan; rentang terbalik dan periode tak dikenal → 422 `PBJ-VAL-094`; `filters/metadata` memuat `customPeriods` |
| Verifikasi | QBE preflight/Strict, build Release, uji API manual per endpoint di `QuilvianNewDevSukma` |
| Risiko / pemilik | Zona waktu "Hari ini" mengikuti tanggal operasional aplikasi, bukan UTC mentah — pemilik: builder backend |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-012.md` |
| **Status** | ✅ **SELESAI 17 November 2026.** Build 0 error (0 warning Pengadaan), QBE Strict `PASS` 27 berkas, runtime `AT-PP-65` 13/13 `PASS` (10 daftar × 6 periode, `PBJ-VAL-094`, metadata, isi saringan pada data master). Tanpa migration. Laporan: [laporan](../task/report/backend/BE-PBJ-012.md) |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ✅ `BE-PBJ-013` — Tiga tahap persetujuan dan visibilitas bertahap rencana kebutuhan

| Aspek | Isi |
| --- | --- |
| Outcome | Rencana kebutuhan melewati Kepala Departemen → Keuangan → pihak terkait dalam satu instance `Wfl`; daftar dan detail menampilkan tahap; pembaca lintas unit hanya melihat dokumen dan angka sesuai tahap |
| Jejak | `PBJ-DEC-098`, `100`, `101`, `102`; `PBJ-PP-API` 1.5; `PBJ-PP-STATE` 1.1; `PBJ-PP-VAL` 1.3 (`PBJ-VAL-045`); `PBJ-PP-PERM` 1.4 |
| Cakupan | Kode langkah `PBJ-RKB-01..03` dan seed langkah baru (langkah tambahan pada definisi yang sudah ada dibuat tidak aktif); penanda `ProcurementNeedPlan : ReadAmount`; predikat visibilitas di semua query rencana; angka `null` bila tertutup; field tahap; parameter `view`; urutan nominal dijaga; batal `RETURNED` menutup `Wfl` lebih dulu; `PBJ-VAL-045` saat ajukan; cuplikan versi dan nilai pada riwayat hasil approval |
| Di luar cakupan | Mengubah konfigurasi langkah di basis data (tugas admin); perubahan `Wfl`; migration |
| Acceptance criteria | `AT-PP-67`..`71`, `AT-PP-75`, `AT-PP-76` |
| Verifikasi | Inspeksi statis dan review source. Build, runtime, dan basis data **tidak dijalankan** atas larangan task 2026-11-30 |
| Risiko / pemilik | Konfigurasi `PBJ-RKB-01`/`02` di basis data existing tetap sumber lama sampai admin mengubahnya; langkah `PBJ-RKB-03` ditambahkan tidak aktif — pemilik: admin `Wfl` |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-013.md` |
| **Status** | ✅ **SELESAI 30 November 2026.** Build pengguna berhasil; QBE Strict `PASS` (9 berkas, 0 pelanggaran); uji runtime HTTP R1–R10, R13–R15 `PASS` di `QuilvianNewDevSukma` dengan konfigurasi approval uji (matriks `SpecificUser`, dikembalikan sesudah uji). Laporan: [laporan](../task/report/backend/BE-PBJ-013.md) |

### ✅ `BE-PBJ-014` — Koreksi Keuangan

| Aspek | Isi |
| --- | --- |
| Outcome | Penyetuju Keuangan yang ditugaskan mengoreksi jumlah dan/atau harga satuan per baris dengan alasan; total dihitung server; nilai awal dan riwayat koreksi terbaca |
| Jejak | `PBJ-DEC-099`, `101`; `PBJ-PP-API` 1.5; `PBJ-PP-VAL` 1.3 (`PBJ-VAL-046`..`049`); `PBJ-PP-PERM` 1.4 |
| Cakupan | `POST`/`GET /need-plans/{id}/finance-corrections`; izin `ProcurementNeedPlan : FinanceCorrect`; aksi riwayat `FINANCE_CORRECT`; `originalQuantity`/`originalUnitPrice`/`originalTotal`, `isFinanceCorrected`, `canFinanceCorrect` |
| Di luar cakupan | Tambah/hapus barang oleh Keuangan (lewat Kembalikan); migration |
| Acceptance criteria | `AT-PP-72`..`74` |
| Verifikasi | Inspeksi statis dan review source; build/runtime tidak dijalankan |
| Risiko / pemilik | Persetujuan langkah Keuangan yang terjadi bersamaan dengan koreksi tidak dikunci antar-modul — pemilik: builder backend |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-014.md` |
| **Status** | ✅ **SELESAI 30 November 2026.** Build pengguna berhasil; QBE Strict `PASS` (9 berkas, 0 pelanggaran); uji runtime HTTP R11–R13 `PASS` di `QuilvianNewDevSukma` dengan konfigurasi approval uji (matriks `SpecificUser`, dikembalikan sesudah uji). Laporan: [laporan](../task/report/backend/BE-PBJ-014.md) |

### ✅ `BE-PBJ-015` — Lampiran tertutup dan penyetuju berbasis jabatan

| Aspek | Isi |
| --- | --- |
| Outcome | Lampiran RKB unit lain tidak terbaca selama angkanya tertutup; seed `PBJ-RKB` mengarahkan penyetuju lewat matriks per unit (Kepala Departemen) dan jabatan (Keuangan, pihak terkait) |
| Jejak | `PBJ-DEC-103`, `104`; `PBJ-PP-PERM` 1.5; `PBJ-PP-TEST` 1.4 |
| Cakupan | Anggota bawaan `CanReadAttachmentsAsync` pada `IProcurementDocumentAccessProvider` (bawaan `true`, PR/paket/pagu tidak berubah); `ProcurementAttachmentService` mengosongkan daftar dan menjawab 404 unduhan bila `false`; `NeedPlanAttachmentAccessProvider` memakai aturan angka `PBJ-DEC-101`; seeder: `PBJ-RKB-01` sumber `ApprovalMatrix`, `02`/`03` sumber `Position`, instruksi admin |
| Di luar cakupan | Konfigurasi baris matriks dan jabatan produksi (admin Wfl); migration |
| Acceptance criteria | `AT-PP-79`, `AT-PP-80` |
| Verifikasi | ESLint tidak relevan; QBE Strict; build oleh pengguna; uji runtime HTTP |
| Risiko / pemilik | Unit tanpa baris matriks tidak dapat mengajukan RKB sampai admin menambahkannya — pemilik: admin Wfl |
| DoD | Kriteria + laporan `task/report/backend/BE-PBJ-015.md` |
| **Status** | ✅ **SELESAI 30 November 2026.** Build pengguna berhasil; QBE Strict `PASS`; `AT-PP-79`, `AT-PP-80` `PASS`; regresi `BE-PBJ-013/014` 17/17 `PASS`; cacat normalisasi kode langkah Wfl ditemukan dan diperbaiki dalam task ini. Laporan: [laporan](../task/report/backend/BE-PBJ-015.md) |

### ✅ `BE-PBJ-016` — Ringkasan per bagian dan rincian per baris rencana kebutuhan

| Aspek | Isi |
| --- | --- |
| Outcome | Server mengirim ringkasan per bagian × tahun anggaran dan rincian satu baris per barang/jasa lintas versi, lengkap dengan status turunan, progres pengadaan, catatan pembahasan, dan hitungan sesuai saringan. Layar Rencana Kebutuhan Tahunan tidak perlu merangkai data dari detail tiap rencana |
| Jejak | `PBJ-DEC-145`, `146`, `147`; `PBJ-AC-047`, `048`; `PBJ-PP-API` 1.6 (Amendment 1.6); `PBJ-PP-TEST` 1.5; `02-backend-architecture.md` bagian "Amendment 7 Desember 2026" |
| Cakupan | **Baru:** `ProcurementNeedPlanBreakdownService` (`GetUnitsAsync`, `GetLinesAsync`, `GetLinesSummaryAsync`; baca saja, tanpa transaksi); `NeedPlanBreakdownDtos` (`NeedPlanBreakdownQuery`, `NeedPlanUnitSummaryItem`, `NeedPlanBreakdownLineItem`, `NeedPlanBreakdownSummaryResponse`) beserta konstanta status baris, kelompok status, progres, dan labelnya. **Diperbarui:** `ProcurementNeedPlanService` (method internal `ResolvePlanViewAsync`, `ReadCorrectionNotesAsync`; perilaku endpoint lama tetap); `NeedPlansController` (`GET units`, `GET lines`, `GET lines/summary`, masing-masing `[AccessAction]` Read yang sudah ada dan `[AccessPermission("ProcurementNeedPlan", "Read")]`); registrasi DI |
| Reuse | Predikat cakupan dan visibilitas `BE-PBJ-013` (`NeedPlanReader`, `Visible`, `ApplyView` dengan `view=plan`); riwayat `FINANCE_CORRECT` `BE-PBJ-014`; `ProcurementPlanQuotaService.GetUsageAsync`; `MstProcurementType.IsGoods`; `MstProcurementFundSource` |
| Di luar cakupan | Model, kolom, migration, izin, atau langkah `Wfl` baru; perubahan `GET /need-plans` dan konsumennya; status "Ditunda" (`PBJ-DEC-146`) |
| Acceptance criteria | `AT-PP-81`..`85`: status lima jenis per `LineKey` dan tiap `LineKey` muncul sekali; hitungan `units` dan `lines/summary` sama dengan baris `lines` pada saringan yang sama; saringan menyempitkan hasil dan nilai `needType`/`status` tak dikenal → 400; angka tertutup dan cakupan unit sesuai `PBJ-DEC-101`/`102`; progres `NOT_STARTED`/`PARTIAL`/`COMPLETED` dan `null` untuk baris bukan disetujui |
| Verifikasi | QBE preflight dan Strict; build oleh pengguna; uji runtime HTTP dan `SELECT` di `QuilvianNewDevSukma`. Fixture lewat API: rencana v1 disetujui lalu direvisi menjadi v2 dengan koreksi Keuangan, revisi v3 berhenti di Review Keuangan, rencana lain ditolak; aktor non-SuperAdmin. Data uji dibersihkan dengan soft-delete sesudah uji |
| Risiko / pemilik | Saring, hitung, dan paginasi di memori per permintaan; volume per tahun ratusan sampai ribuan baris, diukur ulang bila naik (`verify-module-readiness`). Fixture butuh matriks approval uji `SpecificUser` yang dikembalikan sesudah uji. Pemilik: builder backend |
| DoD | Kriteria terbukti; laporan `task/report/backend/BE-PBJ-016.md`; tanda status roadmap dan `requirement-traceability.md` |
| **Status** | ✅ **SELESAI 7 Desember 2026.** QBE Strict `PASS` (5 berkas, 0 pelanggaran); build pengguna berhasil; uji runtime 7/7 `PASS` (`AT-PP-81`..`85`, `F-00` lewat `SELECT` ulang, regresi `REG-01`). Data uji run 1 dan run 2 dihapus lunak 7 Desember 2026 sesudah uji layar `FE-PBJ-012`. Laporan: [laporan](../task/report/backend/BE-PBJ-016.md) |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ✅ `BE-PBJ-017` — Kode status lampiran sesuai kontrak

| Aspek | Isi |
| --- | --- |
| Outcome | Unggah lampiran Pengadaan menjawab **201** seperti tertulis di `PBJ-PP-API` 1.6, dan setiap penolakan berkas (422) atau penolakan status (409) membawa `errors.code`. Layar dan klien lain dapat membedakan sebab penolakan tanpa membaca kalimat pesan. **Contoh:** unggah `penawaran.pdf` yang isinya HTML → 422 dengan `errors.code` `PBJ-VAL-081`; unggah ke rencana kebutuhan yang sudah `APPROVED` → 409 dengan `errors.code` `PBJ-VAL-083` |
| Jejak | `PBJ-DEC-144` (temuan F-1, approved 2026-12-04); asal temuan laporan `BE-PBJ-KP-005` bagian 8 dan `BE-PBJ-KP-008` D-15; FR-PBJ-020..021 |
| Kontrak | `PBJ-PP-API` 1.6 §Common / Attachment (`POST /` → `AttachmentResponse (201)`; "Kode 422 `PBJ-VAL-080`..`082` untuk berkas ditolak; 409 `PBJ-VAL-083` bila dokumen sudah final") dan konvensi "422 aturan bisnis (`PBJ-VAL-*`)"; `PBJ-PP-VAL` 1.3 `PBJ-VAL-080`..`083`. Tanpa amandemen kontrak: task ini menyamakan kode dengan kontrak yang berlaku |
| Reuse | Properti `Code` yang sudah ada pada `ProcurementAttachmentValidationException` dan `ProcurementAttachmentConflictException`; pola `ApiResponse<object>.Fail(status, message, new { code })` pada `ProcurementContractsController` dan `ProcurementContractTypeRulesController` |
| Cakupan | **Diperbarui:** `Areas/Corporate/ProcurementManagement/Common/Controllers/ProcurementAttachmentsController.cs` — `POST /` menjawab 201; peta galat 409 dan 422 membawa `errors.code`; `[ProducesResponseType]` unggah menjadi 201, 404, 409, 422. **Tidak berubah:** `ProcurementAttachmentService` dan aturannya, ke-17 penyedia akses dokumen, jendela unggah (`PBJ-DEC-142`, `143`), pesan `PBJ-VAL-083`, `GET` dan unduh, model, migration, izin |
| Di luar cakupan | Temuan F-2 (`BE-PBJ-018` ⛔); perubahan source frontend (tidak diperlukan, lihat Risiko) |
| Acceptance criteria | (1) Unggah berkas sah → 201, isi `ApiResponse<ProcurementAttachmentResponse>` sama dengan sebelumnya. (2) `AT-PP-53` dan `AT-PP-54` diulang: berkas ditolak → 422 dengan `errors.code` `PBJ-VAL-080`, `081`, atau `082`, tanpa berkas tersimpan. (3) Unggah ke dokumen final, ganti versi yang bukan versi berlaku, dan tarik lampiran yang sudah tidak berlaku → 409 dengan `errors.code` `PBJ-VAL-083`. (4) Dokumen tidak ada atau di luar cakupan → tetap 404 tanpa kode. (5) Regresi: `AT-PP-55`, `AT-PP-56`, `AT-PP-79`, `AT-PP-80` `PASS`; jendela unggah kontrak (`BE-PBJ-KP-005` D-1..D-4) tetap. (6) Regresi konsumen: panel lampiran frontend (`procurement-attachment-service.js`, `use-procurement-attachments.jsx`) tetap menampilkan unggah berhasil dan pesan galat server di satu layar per sub-modul yang memakai lampiran (PR, paket, kontrak) |
| Verifikasi | QBE preflight dan Strict; build oleh pengguna; uji runtime HTTP di `QuilvianNewDevSukma` dengan aktor non-SuperAdmin dan fixture lewat API, dibersihkan dengan soft-delete; uji layar Playwright untuk kriteria 6 tanpa mengubah source frontend |
| Risiko / pemilik | Klien yang memeriksa status 200 secara persis akan menganggap 201 gagal. Frontend `f1916a786` tidak melakukannya (`readData` menerima semua 2xx; galat dibaca dari pesan); konsumen lain tidak ditemukan. Kalimat `PBJ-KP-API` 1.1 bagian 6 "409 tanpa `errors.code`" untuk pemeriksaan batal menjadi catatan riwayat sesudah task ini; dicatat di laporan task. Pemilik: builder backend |
| DoD | Kriteria terbukti; laporan `task/report/backend/BE-PBJ-017.md`; tanda status roadmap dan `requirement-traceability.md` |
| **Status** | ✅ **SELESAI 11 Desember 2026.** Build pengguna berhasil (DLL 10.57); uji API 16/16 `PASS` (kriteria 1–5, `AT-PP-53`..`56`, jendela unggah `D-1`..`D-4`), regresi `AT-PP-79`, `80` 2/2 `PASS`, uji layar Playwright 3/3 `PASS` (panel lampiran PR, paket, kontrak; source frontend tidak diubah). Aktor non-SuperAdmin; data uji dihapus lunak 11 Desember 2026, konfigurasi Wfl uji dikembalikan. Tanpa butir DoD yang dikecualikan. Laporan: [laporan](../task/report/backend/BE-PBJ-017.md) |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ⛔ `BE-PBJ-018` — Sebab penolakan unggah yang tepat

| Aspek | Isi |
| --- | --- |
| **Status** | ⛔ **TERBLOKIR** oleh gerbang `{PBJ-DEC-144 F-2}`: perilaku target belum tertulis di kontrak yang approved |
| Outcome (target) | Pengguna yang ditolak mengunggah lampiran membaca sebab yang sebenarnya. **Contoh dari temuan:** pemeriksa membuka SPK yang masih draf lalu mencoba unggah; hari ini pesannya "Dokumen sudah final; lampiran tidak dapat diubah.", padahal SPK belum final dan sebabnya adalah pemeriksa tidak memegang hak ubah |
| Jejak | `PBJ-DEC-144` (temuan F-2, approved 2026-12-04) |
| Blocker | `PBJ-PP-API` 1.6 hanya menyebut "409 `PBJ-VAL-083` bila dokumen sudah final", dan `PBJ-PP-VAL` 1.3 hanya punya pesan "Dokumen sudah final". Kontrak belum menetapkan kode dan pesan untuk dua keadaan: (a) pengguna tanpa hak ubah atas dokumen yang belum final, (b) dokumen belum final yang jendela unggahnya tertutup, misalnya kontrak menunggu persetujuan (`PBJ-DEC-142`). Membedakan keduanya juga menuntut penyedia akses melaporkan sebab, bukan hanya tingkat akses `None`/`Read`/`Edit`. `IProcurementDocumentAccessProvider` dipakai 17 penyedia di empat sub-modul, sehingga ini keputusan arsitektur `Common` |
| Pembuka gerbang | `design-business-module` `perencanaan-permintaan`: amandemen `PBJ-PP-API`, `PBJ-PP-VAL`, `PBJ-PP-TEST`, dan arsitektur backend `Common`, lalu approval pemilik (Pengguna sesi). Sesudah itu `plan-module-delivery` melengkapi cakupan, kontrak, dan acceptance kartu ini |
| Slice terdampak | Unggah dan tarik lampiran semua jenis dokumen Pengadaan |
| Yang tetap bisa berjalan | `BE-PBJ-017` ✅ (selesai 11 Desember 2026) |
| Dependency | `{PBJ-DEC-144 F-2}`, `BE-PBJ-017` ✅ (controller yang sama; dikerjakan berurutan agar regresi konsumen tidak bertumpuk) |
| Cakupan, acceptance, DoD | Ditetapkan sesudah gerbang dibuka |

## Tidak masuk roadmap ini

| Pekerjaan | Pemilik / alasan |
| --- | --- |
| `MarkConvertedAsync`, `GetApprovedForPackagingAsync`, `GetApprovedAsync` rencana paket | Dibangun bersama `pemilihan-penyedia` (`PBJ-PP-INT` §2) |
| Integrasi stok, dashboard, laporan | `POST-MVP` (`04-prd-to-mvp.md` §8) |
| Perbaikan jalur V2 `Wfl` | Temuan untuk pemilik `Wfl`; bukan bagian modul ini |
