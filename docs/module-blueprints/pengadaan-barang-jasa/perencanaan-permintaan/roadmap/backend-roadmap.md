# Perencanaan & Permintaan — Roadmap Backend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `perencanaan-permintaan` (`approved`, `PBJ-DEC-034`) |
| Revisi roadmap | `6` · status `draft` (rencana; tiap task tetap butuh perintah eksekusi tersendiri). Rev 2 menambah `BE-PBJ-012` (`PBJ-DEC-055`); rev 3 menambah `BE-PBJ-016` (`PBJ-DEC-145`..`147`); rev 4 menambah `BE-PBJ-017` dan `BE-PBJ-018` ⛔ (`PBJ-DEC-144`); rev 5 membuka `BE-PBJ-018` dan menambah `BE-PBJ-019` (`PBJ-DEC-152`, `PBJ-ASM-010`). Penyelarasan 17 Desember 2026 (`PBJ-DEC-153`): baris risiko kartu `BE-PBJ-018` saja; tanpa task baru, tanpa perubahan grafik, dependency, acceptance criteria, atau status; rev 6 (17 Desember 2026) menambah `BE-PBJ-020` (`PBJ-DEC-154`, `PBJ-DEC-155`) |
| Tanggal | 12 November 2026; rev 2 17 November 2026 (BE `c6b86a6e`, FE `059b6c612`); rev 3 7 Desember 2026 (BE `6f50daea`, FE `9e5b174e2`); rev 4 11 Desember 2026 (BE `1175a580`, kode sama dengan `a0aa1f32`; FE `f1916a786`); rev 5 15 Desember 2026 (BE `c07d3052a` + dokumen blueprint belum di-commit; FE `6448366a2`); rev 6 17 Desember 2026 (BE `c6ae135fd`, FE `34ce1d9f6`, keduanya bersih dan sudah di-push) |
| Kontrak | set `1.0`: `PBJ-PP-API`, `-STATE`, `-VAL`, `-INT`, `-PERM`, `-TEST`, `-MVP` (semua `approved`) |
| Keputusan | `PBJ-DEC-001`..`034` (`decision_revision 5`); rev 2: `PBJ-DEC-055`, `PBJ-FE-004` (`decision_revision 13`); kontrak `PBJ-PP-API` 1.4, `-VAL` 1.2, `-TEST` 1.2; rev 3: `PBJ-DEC-145`..`147` (approved 2026-12-07), kontrak `PBJ-PP-API` 1.6, `-TEST` 1.5 (approved 2026-12-07); rev 4: `PBJ-DEC-144` (approved 2026-12-04), kontrak `PBJ-PP-API` 1.6 §Attachment dan `PBJ-PP-VAL` 1.3 (`PBJ-VAL-080`..`083`) tanpa amandemen; rev 5: `PBJ-DEC-152` (approved 2026-12-14), `PBJ-ASM-010` (approved 2026-12-15), kontrak `PBJ-PP-API` 1.7, `PBJ-PP-VAL` 1.4, `PBJ-PP-TEST` 1.6 dan amandemen 14 Desember `02-backend-architecture.md` (approved 2026-12-15); rev 6: `PBJ-DEC-154` dan `PBJ-DEC-155` (approved 2026-12-17), kontrak `PBJ-PP-VAL` 1.5, `PBJ-PP-API` 1.9, `PBJ-PP-TEST` 1.8, amandemen 17 Desember `02-backend-architecture.md` dan `data/data-dictionary.md` (approved 2026-12-17, `PBJ-DEC-155`) |
| SHA | BE `100c011d` (branch `sukmagp`), FE `763d665b` (branch `sukmagpV2`) |
| Hash masukan | Lihat `../blueprint-manifest.md` (`input_hashes`, `artifact_hashes`); rev 6 (dikunci 17 Desember 2026, sha256 16 karakter): `00-interview-decisions.md` `47425ef82f10423f`, `contracts/validation-matrix.md` `16d3fb2531b1a578`, `contracts/api-contract.md` `64cd6747d8e5f23a`, `testing/acceptance-test-matrix.md` `603f5f8e6f0108ae`, `02-backend-architecture.md` `26c679bc9ed8954a`, `03-frontend-architecture.md` `a15260566345d6a1`, `data/data-dictionary.md` `0902e82a51434260` |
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
Rev 5 menambah `BE-PBJ-019` di blok 5 dan menandai gerbang `{PBJ-DEC-144 F-2}` sudah dibuka. Rev 6 menambah blok 6:
`BE-PBJ-020` (isian Jumlah dan Harga Perkiraan, `PBJ-DEC-154`). `BE-PBJ-008`, `BE-PBJ-011`, dan `BE-PBJ-014` di blok 6
adalah node yang sama dengan blok 2, 3, dan 4 (sambungan).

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
BE-PBJ-004 ✅ ─> BE-PBJ-017 ✅ ─┬─> BE-PBJ-018 ✅ ─> BE-PBJ-019 ✅
                                │
{PBJ-DEC-144 F-2 ✅} ───────────┘
```

```text
BE-PBJ-008 ✅ ──────────┐
                        │
BE-PBJ-011 ✅ ──────┐   │
                    │   │
BE-PBJ-014 ✅ ──────┴───┴─> BE-PBJ-020 ✅
```

`{PBJ-OQ-002}` = gerbang registry prefix `Prc` dan Area `Corporate / ProcurementManagement`
(`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`), di luar wewenang blueprint.

`{PBJ-DEC-144 F-2}` = gerbang kontrak: perilaku target temuan F-2 (kode dan pesan bagi pengguna tanpa hak ubah atas
dokumen yang belum final, dan bagi dokumen belum final yang jendela unggahnya tertutup) belum tertulis di `PBJ-PP-API`/
`PBJ-PP-VAL` yang approved. **Dibuka 15 Desember 2026:** `PBJ-PP-API` 1.7, `PBJ-PP-VAL` 1.4, `PBJ-PP-TEST` 1.6, dan amandemen
14 Desember `02-backend-architecture.md` disetujui pemilik (Pengguna sesi).

Jumlah pasangan prasyarat → task: **27**, sama dengan isi kolom `Dependency`.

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
| 4 | `{PBJ-DEC-144 F-2}` ✅ dibuka 2026-12-15, `BE-PBJ-017` | `BE-PBJ-018` ✅ — 16 Desember 2026 |
| 5 | `BE-PBJ-018` | `BE-PBJ-019` ✅ — 17 Desember 2026 |
| 7 | `BE-PBJ-008`, `BE-PBJ-011`, `BE-PBJ-014` (ketiganya ✅) | `BE-PBJ-020` ✅ — 18 Desember 2026 |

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
| `BE-PBJ-018` | Penolakan ubah lampiran menyebut sebab: 403 `PBJ-VAL-084` bagi pengguna tanpa hak ubah, 409 `PBJ-VAL-083` dengan pesan per sebab, untuk PR, rencana kebutuhan, rencana paket, dan pagu; mekanisme sebab di `Common` | `PBJ-DEC-144` (F-2), `PBJ-DEC-152`, `PBJ-ASM-010`; `PBJ-AC-050` (bagian PR); FR-PBJ-020..021 | API 1.7 §Attachment; VAL 1.4 `084`, bagian 3.1; TEST 1.6 `AT-PP-88`..`91`; amandemen 14 Desember `02-backend` | Pola anggota bawaan `CanReadAttachmentsAsync` (`BE-PBJ-015`); `ProcurementAttachmentConflictException.Code`; peta galat `BE-PBJ-017` | 1 interface + 1 enum + 1 record, 1 service, 1 controller `Common`; 4 penyedia; tanpa migration, model, izin | `{PBJ-DEC-144 F-2}`, `BE-PBJ-017` | ✅ 16 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-018.md); uji API 18/18 dan rencana 6/6 `PASS`; data uji dibersihkan 16 Desember 2026) |
| `BE-PBJ-019` | Penolakan ubah lampiran pada 13 jenis dokumen `kontrak-pelaksanaan`, `pemilihan-penyedia`, dan `manajemen-vendor` menyebut sebab sesuai `PBJ-PP-VAL` 1.4 bagian 3.1 | `PBJ-DEC-152`, `PBJ-ASM-010`; `PBJ-AC-050` (bagian kontrak); temuan `kontrak-pelaksanaan` G-09 | API 1.7; VAL 1.4 bagian 3.1; TEST 1.6 `AT-PP-89`..`92`; tabel sebab dan catatan 3 amandemen 14 Desember `02-backend` | `GetEditDenialAsync` (`BE-PBJ-018`); himpunan jendela yang sudah ada di tiap penyedia | 13 penyedia di 5 berkas service; tanpa perubahan `Common`, migration, model, izin | `BE-PBJ-018` | ✅ 17 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-019.md); uji API 26/26 dan Playwright `AT-PP-92` 2/2 `PASS`; delta notifikasi Akses Ditolak diterima pengguna; data uji dibersihkan 17 Desember 2026) |
| `BE-PBJ-020` | Server menolak isian Jumlah dan Harga Perkiraan yang melanggar satuan, desimal, sen, atau kapasitas kolom dengan 422 berkode dan bernomor baris, tanpa 500 dan tanpa pembulatan diam-diam; response baris membawa `isDecimalAllowed` | `PBJ-DEC-154`, `PBJ-DEC-155`; `PBJ-AC-051`; readiness bagian 12 G-C2, K-C2 | VAL 1.5 bagian 1.1 (`002`, `003`, `004` diperluas; `013`, `014`, `015` baru); API 1.9; TEST 1.8 `AT-PP-93`..`96`; amandemen 17 Desember `02-backend` dan kamus data | `ProcurementPlanningValidationException`/`ProcurementRequestValidationException` (`code`, `lineNo`), `ApiResponse.Fail` di controller, `ValidateLinesAsync` yang ada, proyeksi `Measurement.IsDecimalAllowed` | 1 kelas statis baru di `Common`, 5 service, 3 berkas DTO; tanpa model, migration, izin, atau controller baru | `BE-PBJ-008`, `BE-PBJ-011`, `BE-PBJ-014` | ✅ 18 Desember 2026 ([laporan](../task/report/backend/BE-PBJ-020.md); uji API 22/22 `PASS`; data uji run 18 Desember dibersihkan 18 Desember 2026, fixture dipertahankan untuk `FE-PBJ-014`) |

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
| Di luar cakupan | Temuan F-2 (`BE-PBJ-018`; ⛔ sampai gerbang dibuka 15 Desember 2026); perubahan source frontend (tidak diperlukan, lihat Risiko) |
| Acceptance criteria | (1) Unggah berkas sah → 201, isi `ApiResponse<ProcurementAttachmentResponse>` sama dengan sebelumnya. (2) `AT-PP-53` dan `AT-PP-54` diulang: berkas ditolak → 422 dengan `errors.code` `PBJ-VAL-080`, `081`, atau `082`, tanpa berkas tersimpan. (3) Unggah ke dokumen final, ganti versi yang bukan versi berlaku, dan tarik lampiran yang sudah tidak berlaku → 409 dengan `errors.code` `PBJ-VAL-083`. (4) Dokumen tidak ada atau di luar cakupan → tetap 404 tanpa kode. (5) Regresi: `AT-PP-55`, `AT-PP-56`, `AT-PP-79`, `AT-PP-80` `PASS`; jendela unggah kontrak (`BE-PBJ-KP-005` D-1..D-4) tetap. (6) Regresi konsumen: panel lampiran frontend (`procurement-attachment-service.js`, `use-procurement-attachments.jsx`) tetap menampilkan unggah berhasil dan pesan galat server di satu layar per sub-modul yang memakai lampiran (PR, paket, kontrak) |
| Verifikasi | QBE preflight dan Strict; build oleh pengguna; uji runtime HTTP di `QuilvianNewDevSukma` dengan aktor non-SuperAdmin dan fixture lewat API, dibersihkan dengan soft-delete; uji layar Playwright untuk kriteria 6 tanpa mengubah source frontend |
| Risiko / pemilik | Klien yang memeriksa status 200 secara persis akan menganggap 201 gagal. Frontend `f1916a786` tidak melakukannya (`readData` menerima semua 2xx; galat dibaca dari pesan); konsumen lain tidak ditemukan. Kalimat `PBJ-KP-API` 1.1 bagian 6 "409 tanpa `errors.code`" untuk pemeriksaan batal menjadi catatan riwayat sesudah task ini; dicatat di laporan task. Pemilik: builder backend |
| DoD | Kriteria terbukti; laporan `task/report/backend/BE-PBJ-017.md`; tanda status roadmap dan `requirement-traceability.md` |
| **Status** | ✅ **SELESAI 11 Desember 2026.** Build pengguna berhasil (DLL 10.57); uji API 16/16 `PASS` (kriteria 1–5, `AT-PP-53`..`56`, jendela unggah `D-1`..`D-4`), regresi `AT-PP-79`, `80` 2/2 `PASS`, uji layar Playwright 3/3 `PASS` (panel lampiran PR, paket, kontrak; source frontend tidak diubah). Aktor non-SuperAdmin; data uji dihapus lunak 11 Desember 2026, konfigurasi Wfl uji dikembalikan. Tanpa butir DoD yang dikecualikan. Laporan: [laporan](../task/report/backend/BE-PBJ-017.md) |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ✅ `BE-PBJ-018` — Sebab penolakan unggah yang tepat (`Common` dan dokumen perencanaan-permintaan)

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 Desember 2026.** Build pengguna berhasil (DLL 13.10); uji API `be018_rt.py` 18/18 `PASS` (kriteria 1–5: `AT-PP-88`..`91` bagian PR dan pagu, `CONVERTED_TO_PACKAGE`, implementasi bawaan pada kontrak; regresi `AT-PP-55`, `56`, jendela unggah `D-1`..`D-4`), uji rencana `be018_rkb.py` 6/6 `PASS` (`AT-PP-90` rencana kebutuhan dan rencana paket; regresi `AT-PP-79`, `80`). Run pertama kedua skrip diulang karena galat skrip (asersi dan cetak konsol), bukan backend. Aktor non-SuperAdmin, fixture lewat API, matriks Wfl uji dicabut. Data uji dihapus lunak 16 Desember 2026. Tanpa butir DoD yang dikecualikan. Riwayat: ⛔ 11–14 Desember 2026 karena kontrak target belum ada; gerbang `{PBJ-DEC-144 F-2}` dibuka 15 Desember 2026. Laporan: [laporan](../task/report/backend/BE-PBJ-018.md) |
| Outcome | Pengguna yang ditolak mengubah lampiran membaca sebab yang sebenarnya, dan klien dapat membedakannya dari `errors.code`. **Contoh:** Budi, rekan satu unit Rina, mencoba mengunggah ke PR draf milik Rina → 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen ini."; Rina mengunggah sesudah PR diajukan → 409 `PBJ-VAL-083` "Pengajuan sedang diproses; …"; sesudah PR disetujui → 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah." Jenis dokumen sub-modul lain tetap menjawab seperti sekarang sampai `BE-PBJ-019` |
| Jejak | `PBJ-DEC-144` (temuan F-2), `PBJ-DEC-152` a–d, `PBJ-ASM-010`; `PBJ-AC-050` (bagian PR); FR-PBJ-020..021 |
| Kontrak | `PBJ-PP-API` 1.7 §Common / Attachment (Amendment 1.7: tabel kode status unggah dan tarik); `PBJ-PP-VAL` 1.4 baris `PBJ-VAL-084` dan bagian 3.1 (sebab, urutan sebab, pesan `PBJ_PR`, `PBJ_NEED_PLAN`, `PBJ_PACKAGE_PLAN`, `PBJ_BUDGET`); `PBJ-PP-TEST` 1.6 `AT-PP-88`..`91`; `02-backend-architecture.md` amandemen 14 Desember 2026 (rancangan, alur `RequireAccessAsync`, tabel sebab baris perencanaan-permintaan, catatan 1 dan 2). Semua `approved` 2026-12-15 |
| Reuse | Pola anggota bawaan interface `CanReadAttachmentsAsync` (`BE-PBJ-015`); `ProcurementAttachmentConflictException(code, message)`; peta galat `ApiResponse<object>.Fail(status, message, new { code })` di `ProcurementAttachmentsController` (`BE-PBJ-017`); `ProcurementStatuses.Plan.IsEditable` dan `ProcurementPurchaseRequestService.IsEditableStatus` untuk jendela yang sudah ada |
| Cakupan | **Diperbarui:** `Areas/Corporate/ProcurementManagement/Common/Services/IProcurementDocumentAccessProvider.cs` — method `GetEditDenialAsync` dengan implementasi bawaan `ProcurementAttachmentEditDenial.Final`, enum `ProcurementAttachmentEditDenialReason`, record `ProcurementAttachmentEditDenial`. `Common/Services/ProcurementAttachmentService.cs` — `ProcurementAttachmentForbiddenException` baru; `RequireAccessAsync` bertanya sebab hanya saat butuh `Edit` tetapi mendapat `Read`. `Common/Controllers/ProcurementAttachmentsController.cs` — 403 dengan `errors.code`; `[ProducesResponseType]` 403 pada unggah dan tarik. Penyedia `PurchaseRequestAttachmentAccessProvider` (`Request/Services/ProcurementPurchaseRequestService.cs`), `NeedPlanAttachmentAccessProvider`, `PackagePlanAttachmentAccessProvider`, `BudgetAttachmentAccessProvider` (`Planning/Services/`) menimpa `GetEditDenialAsync` sesuai tabel sebab. **Tidak berubah:** siapa yang mendapat `Edit`; `GetAccessAsync`; `CanReadAttachmentsAsync`; `ProcurementApprovalTimelineService`; `GET` dan unduh; 13 penyedia sub-modul lain; model, migration, izin, `[AccessPermission]`/`[AccessAction]` |
| Di luar cakupan | 13 penyedia `kontrak-pelaksanaan`, `pemilihan-penyedia`, `manajemen-vendor` (`BE-PBJ-019`); source frontend (tidak diperlukan: panel menampilkan pesan server untuk setiap galat); kalimat kontrak `kontrak-pelaksanaan` (ditinjau sesudah `BE-PBJ-019`) |
| Acceptance criteria | (1) `AT-PP-89` bagian PR: rekan satu unit pengusul yang memegang `ProcurementAttachment : Upload` mengunggah dan menarik lampiran PR draf milik pengusul → 403, `errors.code` `PBJ-VAL-084`, pesan tetap; `SELECT` `PrcAttachment` tidak bertambah dan lampiran yang ditarik tetap berlaku; daftar dan unduh tetap 200. (2) `AT-PP-90` bagian perencanaan-permintaan: PR `SUBMITTED` → 409 `PBJ-VAL-083` pesan PR sedang diproses; PR `APPROVED` → 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah."; rencana kebutuhan, rencana paket, dan pagu `PENDING_APPROVAL` → 409 `PBJ-VAL-083` dengan pesan masing-masing; ketiganya `APPROVED` → pesan final. (3) `AT-PP-91` bagian PR: rekan satu unit mengunggah ke PR `APPROVED` milik orang lain → 409 `PBJ-VAL-083`, bukan 403; pengguna unit lain → 404 tanpa kode. (4) `AT-PP-88` diulang: 201, 422 `PBJ-VAL-080`..`082`, 409 ganti versi bukan berlaku dan tarik tidak berlaku dengan pesan lama, 404 tanpa kode. (5) Implementasi bawaan terbukti: unggah oleh pemegang `ProcurementContract : Update` ke kontrak `PENDING_APPROVAL` tetap 409 `PBJ-VAL-083` "Dokumen sudah final; …" sebelum `BE-PBJ-019`. (6) Regresi `AT-PP-55`, `56`, `79`, `80` |
| Verifikasi | QBE preflight dan Strict; build oleh pengguna; uji runtime HTTP di `QuilvianNewDevSukma` dengan aktor non-SuperAdmin, fixture lewat API, matriks `Wfl` uji dipasang lalu dicabut, data uji dihapus lunak; `SELECT` `PrcAttachment` sebelum dan sesudah setiap penolakan |
| Risiko / pemilik | 403 baru menampilkan pesan server di panel lampiran; berkas tidak tersimpan dan dokumen induk tidak dimuat ulang. `InstanceAxios` juga mengirim event `quilvian:access-denied`, tetapi di frontend `51ec9ca78` penerima event (`AccessDeniedListener`) belum dipasang, sehingga tidak ada notifikasi Akses Ditolak global yang terlihat (`PBJ-PP-API` 1.8 butir b, `PBJ-DEC-153` butir c, 17 Desember 2026; bukti `AT-PP-92-403` laporan `BE-PBJ-019`). Sampai 17 Desember 2026 baris ini menulis bahwa 403 memunculkan notifikasi Akses Ditolak global dan konsekuensi itu diterima `PBJ-DEC-152`. Panel tetap menampilkan pesan server karena `use-procurement-attachments.jsx` membaca galat lewat `readApiError` untuk semua status. Rencana, rencana paket, dan pagu tidak pernah menjawab 403 (catatan 1); itu bukan cacat task ini. Pemilik: builder backend |
| DoD | Kriteria terbukti; laporan `task/report/backend/BE-PBJ-018.md`; tanda status roadmap dan `requirement-traceability.md` |
| Dependency | `{PBJ-DEC-144 F-2}` ✅, `BE-PBJ-017` ✅ |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ✅ `BE-PBJ-019` — Sebab penolakan unggah untuk dokumen sub-modul lain

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 17 Desember 2026.** Build pengguna berhasil (DLL 09.58); uji API `be019_rt.py` 26/26 `PASS` (kriteria 1–4: `AT-PP-89`..`91` bagian kontrak dan satu skenario per baris tabel sebab di tiga sub-modul; kriteria 5: regresi jendela unggah `D-1`..`D-4`, paket, RFQ, vendor); uji layar Playwright `AT-PP-92` 2/2 `PASS` tanpa mengubah source frontend (kriteria 6). Run pertama uji API gagal tersambung sebelum backend menyala; tanpa data tercipta. Aktor non-SuperAdmin, fixture lewat API, matriks Wfl uji dicabut, policy aktor dipulihkan. Delta: notifikasi Akses Ditolak global tidak terlihat karena `AccessDeniedListener` tidak dipasang (event tetap dikirim, pesan tampil di panel); diterima pengguna 17 Desember 2026, koreksi kalimat kontrak lewat `design-business-module`. Data uji dihapus lunak 17 Desember 2026 sesudah konfirmasi pengguna. Tanpa butir DoD yang dikecualikan. Laporan: [laporan](../task/report/backend/BE-PBJ-019.md) |
| Outcome | Pesan penolakan lampiran pada kontrak, addendum, pemeriksaan, NCR, BAST, penyelesaian, pemutusan, paket, RFQ, penetapan pemenang, dokumen vendor, penilaian vendor, dan pengajuan status vendor menyebut sebab yang sebenarnya. **Contoh:** pemeriksa tanpa `ProcurementContract : Update` membuka SPK draf lalu mengunggah → 403 `PBJ-VAL-084`; Tim Pengadaan pemegang `Update` mengunggah saat kontrak menunggu persetujuan → 409 `PBJ-VAL-083` "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." |
| Jejak | `PBJ-DEC-152`, `PBJ-ASM-010`; `PBJ-AC-050` (bagian kontrak); temuan `kontrak-pelaksanaan` G-09 (`FE-PBJ-KP-010` P7, P8); jendela unggah `PBJ-DEC-142`, `143` (tidak berubah) |
| Kontrak | Sama dengan `BE-PBJ-018`, ditambah `PBJ-PP-VAL` 1.4 bagian 3.1 baris `pemilihan-penyedia`, `manajemen-vendor`, `kontrak-pelaksanaan`, dan tabel sebab amandemen 14 Desember `02-backend` baris yang sama beserta catatan 3 (pemeriksaan `CANCELLED` = `DocumentFinal`, diputuskan 2026-12-15) |
| Penempatan | Kode berada di folder sub-modul lain, tetapi perubahannya dimiliki kontrak `perencanaan-permintaan` (`PBJ-PP-VAL` 1.4 bagian 3.1, layanan lampiran `Common`). Sesuai aturan task lintas sub-modul, task ditempatkan di sini; roadmap `kontrak-pelaksanaan`, `pemilihan-penyedia`, dan `manajemen-vendor` tidak menerima salinan task, dan tidak ada task di sana yang menunggu task ini |
| Reuse | `GetEditDenialAsync` dan pabrik `ProcurementAttachmentEditDenial` dari `BE-PBJ-018`; himpunan jendela yang sudah ada: `ArchiveEditableStatuses`, `AddendumEditableStatuses`, `FinalStatuses` (`ProcurementContractAccessProvider`), `RfqEditableStatuses`, `RfqEditablePackageStatuses`, `ProcurementStatuses.Package.IsPreparationEditable` (`ProcurementSourcingAccessProvider`), aturan pengunggah/pengusul di penyedia vendor |
| Cakupan | **Diperbarui:** `Areas/Corporate/ProcurementManagement/Contract/Services/ProcurementContractAccessProvider.cs` (7 penyedia: arsip kontrak, addendum, penyelesaian, pemutusan, pemeriksaan, BAST, NCR); `Sourcing/Services/ProcurementSourcingAccessProvider.cs` (paket, RFQ, penetapan pemenang); `Vendor/Services/ProcurementVendorDocumentService.cs`, `ProcurementVendorEvaluationService.cs`, `ProcurementVendorStatusService.cs` (satu penyedia per berkas). Setiap penyedia menimpa `GetEditDenialAsync` sesuai tabel sebab. **Tidak berubah:** siapa yang mendapat `Edit`; `Common`; aturan kategori lampiran (`ProcurementContractAttachmentCategoryPolicy`); model, migration, izin |
| Di luar cakupan | Source frontend; amandemen kalimat `PBJ-KP-PERM` 1.2 bagian 4.1, `03-frontend-architecture.md` `kontrak-pelaksanaan` bagian 4.4.1 butir 2, dan baris F-2 `PBJ-KP-API` 1.2 (dicatat di laporan sebagai tindak lanjut `design-business-module` `kontrak-pelaksanaan`) |
| Acceptance criteria | (1) `AT-PP-89` bagian SPK: pemeriksa (`ProcurementContract : Read` tanpa `Update`) mengunggah ke SPK `DRAFT` → 403 `PBJ-VAL-084`, tanpa berkas tersimpan. (2) `AT-PP-90` bagian kontrak: pemegang `ProcurementContract : Update` mengunggah ke kontrak `PENDING_APPROVAL` → 409 `PBJ-VAL-083` dengan pesan arsip kontrak. (3) `AT-PP-91` bagian kontrak: pemeriksa yang sama mengunggah ke kontrak `PENDING_APPROVAL` → 409 `PBJ-VAL-083`, bukan 403. (4) Setiap baris tabel sebab yang belum dicakup (1)–(3) punya sekurang-kurangnya satu skenario runtime: addendum `PENDING_APPROVAL`; pemeriksaan `CANCELLED` (pesan final); NCR `OPEN` tanpa `ProcurementNonConformance : Create` (403); BAST, penyelesaian, pemutusan, dan penetapan pemenang (pesan "tidak menerima lampiran"); paket `READY_FOR_RFQ` (pesan paket) dan paket draf tanpa `ProcurementPackage : Update` (403); RFQ dengan paket di luar tahap RFQ/evaluasi; dokumen vendor `PENDING` oleh bukan pengunggah (403) dan `VERIFIED` (final); penilaian vendor `DRAFT` tanpa `Update` (403); pengajuan status vendor `PENDING_APPROVAL`. Skenario yang fixture-nya tidak dapat dibuat lewat API dicatat beserta alasannya dan dihitung sebagai kriteria yang belum terbukti. (5) Regresi: jendela unggah sah tetap 201 (`BE-PBJ-KP-005` D-1..D-4, satu unggahan sah per sub-modul). (6) `AT-PP-92` lewat Playwright tanpa mengubah source frontend: 403 menampilkan pesan server di panel dan notifikasi Akses Ditolak, dokumen induk tidak dimuat ulang; 409 di layar `kontrak-pelaksanaan` tetap memuat ulang dokumen induk |
| Verifikasi | Seperti `BE-PBJ-018`, ditambah uji layar Playwright untuk kriteria 6. 403 lewat layar dipicu dengan mencabut butir ubah dokumen dari peran aktor lewat API Akses Role sementara layar masih terbuka, lalu dipulihkan |
| Risiko / pemilik | Permukaan regresi terbesar di rantai ini: 13 penyedia di tiga sub-modul. Diredam oleh implementasi bawaan (penyedia yang belum disentuh tetap seperti sekarang) dan skenario per jenis dokumen. Sesudah task ini, kalimat F-2 di kontrak `kontrak-pelaksanaan` menjadi riwayat. Pemilik: builder backend |
| DoD | Kriteria terbukti; laporan `task/report/backend/BE-PBJ-019.md`; tanda status roadmap dan `requirement-traceability.md` |
| Dependency | `BE-PBJ-018` |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

### ✅ `BE-PBJ-020` — Pemeriksaan isian Jumlah dan Harga Perkiraan di server

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ Selesai 18 Desember 2026 — build oleh pengguna (DLL 18 Desember 2026 10.03, sesudah perubahan source terakhir); uji API runtime 22/22 `PASS` dengan aktor non-SuperAdmin (`be020_rt.py` 18/18, tambahan 4/4), mencakup kriteria (1)–(6); fixture data lama `AT-PP-96` dibuat lewat API pada build lama; Wfl uji dan satuan barang uji dikembalikan. Tanpa butir DoD yang dikecualikan. Delta as-is: `POST` menjawab 200, bukan 201. Data uji run 18 Desember dihapus lunak 18 Desember 2026; fixture run `20261217153040` dipertahankan untuk `FE-PBJ-014`. [Laporan](../task/report/backend/BE-PBJ-020.md) |
| Titik mulai | BE `sukmagp` `bf738ffb`: commit `3a52cb73` (approval dan roadmap revisi 6) ditambah merge `QuilvianIntegrationBackend` (`14a8e3177..bf738ffb`, sekitar 50 commit modul lain). Di area Pengadaan merge itu hanya membawa `072982db`, yang mengubah `Common/Seeders/ProcurementWorkflowDefinitionSeeder.cs` (kode `PBJ_*` lama dikenali sama dengan `PBJ-*`); berkas cakupan task ini tidak tersentuh. Tiga perubahan di luar Pengadaan menyentuh uji runtime task ini: (a) `InitialPasswordMiddleware` menolak 403 `PASSWORD_CHANGE_REQUIRED` setiap sesi bersandi awal, jadi akun aktor uji baru mengganti sandi lebih dulu; (b) `Wfl` mendapat master kategori `MstWorkflowCategory` tanpa migration dan tabelnya belum ada di DB dev, sehingga buat/ubah definisi alur kemungkinan gagal, sedangkan jalur uji Pengadaan (matriks `SpecificUser`, `PATCH` status langkah dan definisi) tidak melewatinya; (c) `WorkflowReferenceLifecycleService` dan `WorkflowService` berubah, jadi satu alur persetujuan Pengadaan ikut diuji regresi. Sebelum uji runtime, builder memeriksa migration tertunda dan selisih snapshot EF secara baca saja; migration tetap wewenang pengguna. Rincian di `../blueprint-manifest.md` blok `impact_2026_12_17b` |
| Outcome | Server tidak lagi menerima angka yang tidak sesuai satuan, berdesimal lebih dari 4, bersen, atau tidak muat di kolom. Server juga tidak lagi berakhir galat 500 atau membulatkan diam-diam. Setiap penolakan berupa 422 dengan `errors.code` dan `errors.lineNo`. Response baris membawa `isDecimalAllowed` supaya layar dapat memeriksa lebih dulu. **Contoh:** `PUT need-plans/{id}` dengan baris 3 berisi 0,12345 kg menjawab 422 `PBJ-VAL-013` "Baris 3: jumlah paling banyak 4 angka di belakang koma." dengan `lineNo` 3. MRI Rp 25.000.000.000 × 1 unit tetap tersimpan persis |
| Jejak | `PBJ-DEC-154` (a)–(g), `PBJ-DEC-155` (a)–(c); `PBJ-AC-051`; laporan kesiapan `testing/readiness-report.md` bagian 12: G-C2, syarat K-C2 |
| Kontrak | `PBJ-PP-VAL` 1.5 bagian 1.1; `PBJ-PP-API` 1.9 (tabel endpoint, bentuk 422, field `isDecimalAllowed`); `PBJ-PP-TEST` 1.8 `AT-PP-93`..`96`; `02-backend-architecture.md` dan `data/data-dictionary.md` amandemen 17 Desember 2026. Semuanya approved 2026-12-17 (`PBJ-DEC-155`); hash dikunci di kepala roadmap |
| Reuse | Exception validasi area (`ProcurementPlanningValidationException`, `ProcurementRequestValidationException`) beserta pemetaannya ke 422 di controller; `ValidateLinesAsync` dan `SubmitAsync` yang sudah ada; proyeksi barang yang sudah membaca `Measurement.IsDecimalAllowed` di `ProcurementPurchaseRequestService`; `ProcurementPeriodFilter.cs` sebagai contoh kelas statis di `Common/Services` |
| Cakupan | **Baru:** `Areas/Corporate/ProcurementManagement/Common/Services/ProcurementLineValueRules.cs` (aturan `PBJ-VAL-003`, `013`, `014`, `015`, angka kapasitas, hitung nilai baris tanpa luapan). **Diperbarui:** `Planning/Services/ProcurementNeedPlanService.cs` (Simpan, koreksi Keuangan, Ajukan memeriksa ulang baris); `Common/Services/ProcurementPurchaseRequestService.cs` (Simpan dengan `lineNo` untuk `002`/`003`, Ajukan); `Common/Services/ProcurementPurchaseRequestVerificationService.cs` (catat cek stok); `Planning/Services/ProcurementPackagePlanService.cs` (Simpan, Ajukan); `Planning/Services/ProcurementPlanConsolidationService.cs` (isi `IsDecimalAllowed`); DTO `NeedPlanLineResponse`, `PurchaseRequestLineResponse`, `PackagePlanLineResponse`, `PlanConsolidationRow` (field `bool IsDecimalAllowed`) beserta pemetaannya |
| Di luar cakupan | Source frontend (`FE-PBJ-014`); pagu (`budgets`); HPS dan harga penawaran `pemilihan-penyedia`, termasuk `[Range]` di `Sourcing/DTOs/PackageDtos.cs`; perbaikan data lama lewat SQL; model, migration, izin, dan bundel peran |
| Acceptance criteria | (1) `AT-PP-93` seluruhnya: nilai tersimpan persis, tanpa pembulatan. (2) `AT-PP-94` (a)–(g): kode dan `lineNo` sesuai, tidak ada jawaban 500, dan baris serta `RowVersion` di DB tidak berubah. (3) `AT-PP-95`: aturan yang sama pada Simpan/Ajukan PR, koreksi Keuangan, Simpan/Ajukan rencana paket, dan cek stok; `PBJ-VAL-014` tidak pernah muncul di rencana paket; galat `002`/`003` saat Simpan PR mengisi `lineNo`. (4) `AT-PP-96`: data lama tampil apa adanya; revisi dibuat tanpa pemeriksaan; Simpan atau Ajukan tanpa perbaikan ditolak. Bila fixture data lama tidak dapat dibuat lewat API sebelum kode baru dibangun, tulis `NOT FEASIBLE` beserta alasannya. (5) `GET` keempat response membawa `isDecimalAllowed` yang sama dengan `MstMeasurement.IsDecimalAllowed` satuan barangnya. (6) Regresi: satu skenario berhasil per endpoint di tabel `PBJ-PP-API` 1.9, dan aturan lama (`005`, `020`, `044`, `047`, `048`, `050`, `051`) tetap menjawab seperti sebelumnya |
| Verifikasi | QBE preflight dan conformance; review diff dan cakupan; build oleh pengguna (agent tidak menjalankan `dotnet build`); uji API runtime dengan aktor non-SuperAdmin; body JSON mentah untuk angka di atas 15 digit; bukti `SELECT` sebelum dan sesudah tiap penolakan. Fixture dibuat lewat API; matriks `Wfl` uji dipasang lalu dicabut untuk jalur Ajukan, koreksi Keuangan, dan rencana `APPROVED`; data uji dihapus lunak dengan konfirmasi terpisah |
| Risiko / pemilik | Fixture data lama (`AT-PP-96`) harus dibuat lewat API **sebelum** pengguna membangun kode baru, karena dev tidak punya baris lama yang melanggar (pindai 17 Desember 2026: 0 baris aktif). Draf yang tersimpan sebelum perubahan dapat tertahan saat Ajukan; ini perilaku yang disahkan `PBJ-DEC-154` butir (g). Logika luapan dan pembulatan di ambang batas perlu skenario tepat-batas. Pemilik: builder backend |
| DoD | Kriteria (1)–(6) terbukti; laporan `task/report/backend/BE-PBJ-020.md`; tanda status roadmap dan `requirement-traceability.md` |
| Dependency | `BE-PBJ-008` ✅, `BE-PBJ-011` ✅, `BE-PBJ-014` ✅ |

**Untuk task ini:** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan dokumen
engineering canonical.

## Tidak masuk roadmap ini

| Pekerjaan | Pemilik / alasan |
| --- | --- |
| `MarkConvertedAsync`, `GetApprovedForPackagingAsync`, `GetApprovedAsync` rencana paket | Dibangun bersama `pemilihan-penyedia` (`PBJ-PP-INT` §2) |
| Integrasi stok, dashboard, laporan | `POST-MVP` (`04-prd-to-mvp.md` §8) |
| Perbaikan jalur V2 `Wfl` | Temuan untuk pemilik `Wfl`; bukan bagian modul ini |
