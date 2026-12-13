# Laporan Perubahan Backend — `BE-ACC-FIN-004-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-004-01` |
| Judul | Skema persetujuan bertingkat dan master ambang |
| Slice | `FIN-13` — persetujuan bertingkat jurnal (ACC-FIN-004) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 10, kartu `BE-ACC-FIN-004-01` |
| Trace | `ACC-DEC-276`, `278`, `281`, `288`, `294`, `295`, `296` butir 3, 5, 6, 7; `FR-FIN-130`, `131`, skema `133`; `ACC-VALIDATION-0.21` (`VAL-APR-01`..`09`); `ACC-PERMISSION-0.17`; kamus data bagian 29; desain `02-backend-architecture.md` bagian 34.1, 34.2, 34.4–34.6, 34.10–34.15 |
| Contract version | `ACC-API-0.26` — `approved` Rizki 7 Desember 2026 (`GATE-DESAIN-1207B`) |
| Dependency | `BE-ACC-FIN-003-01` ✅ (migration terakhir `AddCostAllocation`) |
| Klasifikasi | `HIGH` — dua tabel baru, empat kolom baru di tabel jurnal, migration, Resource akses baru, satu layanan baru dengan satu baris `Program.cs` |
| Task mode | `BACKEND` — dikerjakan 7 Desember 2026; uji ulang dan penutupan 8 Desember 2026 sesudah build ulang Rizki |
| Target tulis | `NewQuilvianSystemBackend` branch `rizkiG`: berkas ambang di `Areas/Corporate/AccountingManagement/JournalManagement/{Models,DTOs,Services,Controllers}`, konfigurasi di `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/`, satu baris `Program.cs`, laporan ini, dan baris status roadmap/traceability. Migration dibuat dan diterapkan Rizki sendiri |
| Model | Claude Opus 5.5 |
| Commit backend | `c737b805` (kode, migration, `evidence/23`) dan `72edc12d` (desain + roadmap revisi 10) di `rizkiG`, sudah di-push atas perintah Rizki 7 Desember 2026. Laporan ini dan penandaan roadmap/traceability **belum di-commit** |
| Tanggal | 7–8 Desember 2026 |
| Status | ✅ **Selesai.** Migration `20261207080958_AddJournalApprovalLevels` diterapkan; model ↔ snapshot bersih (`has-pending-model-changes`). Uji API 8/8 `PASS` dan log 10/10 syarat `PASS`, dua kali: putaran 1 sebelum berkas pindah folder (7 Desember), putaran 2 pada DLL sesudah pindah (8 Desember) |

---

## 1. Masalah yang diperbaiki

Saat ini setiap jurnal cukup disetujui satu orang yang memegang `Journal : Approve`, berapa pun nominalnya. ACC-FIN-004
menambah persetujuan bertingkat: jurnal bernilai besar harus melewati dua atau tiga penyetuju yang berbeda.

Task ini menyiapkan dua hal:

1. Tempat menyimpan aturan "jenis jurnal X di badan hukum Y, mulai nominal Z, butuh N tingkat", beserta sembilan
   endpoint untuk mengelolanya.
2. Seluruh skema yang dibutuhkan `BE-ACC-FIN-004-02` dalam satu migration: tabel putaran persetujuan, kolom putaran dan
   tingkat di jurnal, serta kolom yang sama di riwayat persetujuan.

**Sampai `BE-ACC-FIN-004-02` selesai, ambang belum dibaca oleh Ajukan maupun Setujui.** Semua jurnal tetap disetujui
satu tingkat seperti sebelumnya.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Pengelola kebijakan otorisasi menetapkan berapa tingkat persetujuan yang dibutuhkan per jenis jurnal dan rentang nominal |
| Pelaku | Pengelola aturan (`JournalApprovalRule : Create`/`Update`/`Delete`); pembaca aturan (`JournalApprovalRule : Read`) |
| Pemicu | Persiapan sebelum persetujuan bertingkat dipakai, atau perubahan kebijakan otorisasi |
| Prasyarat | Badan hukum aktif; jenis jurnal aktif |
| Langkah | (1) Pilih badan hukum → (2) tambah ambang per jenis jurnal: nominal mulai dan jumlah tingkat → (3) ubah, aktifkan/nonaktifkan, atau hapus bila kebijakan berubah |
| Aturan | Satu ambang per badan hukum × jenis × nominal mulai, aktif maupun nonaktif; jumlah tingkat 1–3; nominal ≥ 0 dengan paling banyak dua desimal; di antara ambang aktif, ambang yang lebih tinggi tidak boleh meminta tingkat lebih sedikit (`ACC-DEC-295`); menonaktifkan dan menghapus tidak diperiksa urutannya; jenis nonaktif tidak dapat diberi ambang baru; badan hukum dan jenis tidak dapat diubah sesudah dibuat |
| Status | Aktif ↔ Nonaktif; dihapus = tandai hapus |
| Jalur tidak normal | Bagian 4 — `400`/`404`/`409` per `VAL-APR-02`..`09` |
| Hasil akhir | Ambang tersimpan. Rentang tiap ambang terbaca sebagai [nominal mulai, `nextStartAmount`). Log memuat nilai lama → baru di teks pesan |

**Contoh nyata dari uji 8 Desember 2026.** Untuk jenis SA di PT Metropolitan Medical Centre ditambahkan tiga ambang:
Rp 0 → 1 tingkat, Rp 10.000.000 → 2 tingkat, dan Rp 100.000.000 → 3 tingkat. Daftar menampilkan rentangnya sebagai
`nextStartAmount` 10.000.000, 100.000.000, dan `null`. Penambahan ambang Rp 200.000.000 → 2 tingkat ditolak `409`:
"Ambang mulai Rp 200.000.000 meminta 2 tingkat, lebih sedikit dari ambang mulai Rp 100.000.000 (3 tingkat). Ambang yang
lebih tinggi tidak boleh meminta tingkat lebih sedikit." Setelah ambang Rp 100.000.000 dinonaktifkan, ambang Rp 200.000.000
boleh diaktifkan. Mengaktifkan kembali ambang Rp 100.000.000 sesudah itu ditolak dengan pesan yang sama.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

Pola acuan dari kartu:

- `JournalTypeController` dan `AccJournalTypeService`: modul akses `ACCOUNTING_MASTER_DATA` dan `CatatAsync`.
- `PettyCashCategoriesController` dan `PettyCashCategoryDtos`: bentuk sembilan endpoint master data, yaitu metadata,
  ringkasan, pilihan, status, dan hapus.
- `BudgetController` dan `AccBudgetService`: layanan baru dengan satu baris `Program.cs`.
- Aturan `CostAllocationController`: `PATCH status`, hapus tanda, `(Hasil, Berubah)`, dan log lama → baru.
- `AccountingLegalEntityGuard`.
- Pola kunci advisory `AccJournalService#AlokasikanNomorJurnalAsync`.

Untuk letak folder dipakai aturan `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` dan checker
`tooling/qbe/Invoke-QbeConformanceCheck.ps1` (bagian 4, delta folder).

### 3.2 Berkas yang berubah

Semua jalur `Areas/…` di bawah relatif terhadap `Areas/Corporate/AccountingManagement/JournalManagement/`.

| Berkas | Status | Isi |
| --- | --- | --- |
| `Models/AccJournalApprovalRule.cs` | Baru | Satu ambang: badan hukum × jenis jurnal × nominal mulai → jumlah tingkat, keterangan, aktif, kolom `IdentityModel` |
| `Models/AccJournalApprovalRound.cs` | Baru | Potret satu putaran persetujuan per jurnal (diisi `004-02`) |
| `Models/AccJournal.cs` | Diperbarui — dua properti | `ApprovalRound` (`int`), `CurrentApprovalLevel` (`int?`) |
| `Models/AccJournalApproval.cs` | Diperbarui — dua properti | `ApprovalRound` (`int`), `ApprovalLevel` (`int?`) |
| `DTOs/JournalApprovalRuleDtos.cs` | Baru | 17 class: query daftar, badan hukum, dan pilihan; tiga request; respons ambang, pilihan, ringkasan, hapus; metadata saringan beserta bagian-bagiannya |
| `Services/AccJournalApprovalRuleService.cs` | Baru | Sembilan layanan; `public static TentukanJenjangAsync` (dipakai `004-02`, **belum dipanggil**); `PeriksaUrutanAsync`; `KunciAmbangAsync` (`pg_advisory_xact_lock`, kunci per badan hukum × jenis); tangkap `23505` → `409`; susunan teks log lama → baru |
| `Controllers/JournalApprovalRuleController.cs` | Baru | Sembilan action, `[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", …, ControllerName = "JournalApprovalRule")]`, log `JournalApprovalRule.Create`/`Update`/`UpdateStatus`/`Delete` |
| `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRuleConfiguration.cs` | Baru | `HasPrecision(18, 2)`, FK `Restrict`, unique `(LegalEntityId, JournalTypeId, StartAmount)` bersaring `"IsDelete" = false`, index `JournalTypeId` |
| `…/JournalManagement/AccJournalApprovalRoundConfiguration.cs` | Baru | Unique `(JournalId, RoundNumber)`, index `JournalTypeId`, FK `Restrict` |
| `…/JournalManagement/AccJournalConfiguration.cs` | Diperbarui | `ApprovalRound` `HasDefaultValue(0)` |
| `…/JournalManagement/AccJournalApprovalConfiguration.cs` | Diperbarui | `ApprovalRound` `HasDefaultValue(0)`; dua unique bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0` pada `(JournalId, ApprovalRound, ApprovalLevel)` dan `(JournalId, ApprovalRound, ActionBy)` |
| `Program.cs` | Diperbarui — **satu baris** | `AddScoped<…JournalManagement.Services.AccJournalApprovalRuleService>()` di blok CORPORATE - ACCOUNTING |
| `Migrations/20261207080958_AddJournalApprovalLevels.cs` + `.Designer.cs` + `ApplicationDbContextModelSnapshot.cs` | Baru / diperbarui — **dibuat Rizki** | Lihat bagian 5. Operasi HR dipangkas dari `Up`/`Down` atas keputusan Rizki. Namespace entitas di snapshot dan designer disesuaikan sesudah berkas pindah folder |
| `docs/module-blueprints/accounting/evidence/23-migration-addjournalapprovallevels-farmasi-ikut-hr-dipangkas.md` | Baru | Catatan pemilik untuk BenariDev02 (farmasi) dan Hamzah (HR) |

Ada 12 berkas source milik agent dan 3 berkas migration milik Rizki. Berkas berikut **tidak** disunting (diperiksa dengan
`git diff c737b805~1 c737b805`): `AccJournalService`, `JournalController`, `JournalDtos`, `AccCostAllocationService`,
`AccAccountingEventService`, dan `ApplicationDbContext.cs`. Tidak ada `DbSet` baru.

### 3.3 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Sembilan endpoint baru di `api/v1/corporate/accounting/master-data/journal-approval-rules`. Nol endpoint lama berubah bentuk atau perilaku |
| Database | Migration `20261207080958_AddJournalApprovalLevels` diterapkan Rizki ke DB dev 7 Desember 2026. Isinya: bagian Accounting (dua tabel, empat kolom, enam index); farmasi ikut (`MstCategoryType` + sembilan kolom nullable); operasi HR dipangkas (`evidence/23`) |
| Keamanan | Resource baru `JournalApprovalRule` dengan aksi `Read`, `Create`, `Update`, dan `Delete` di modul akses `ACCOUNTING_MASTER_DATA`. Hak ini **belum dipegang peran mana pun**. Tidak ada hardcode peran |
| Log | Isi wajib ditulis di teks pesan (nilai lama → baru). Nilai sama dan `GET` tidak dicatat. Penolakan dicatat `Warning` |
| Data DB dev | Nol ambang berlaku. Delapan baris bertanda hapus tersisa dari dua putaran uji (bagian 5) |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Master Data / Journal Approval Rule")]`

Base URL `api/v1/corporate/accounting/master-data/journal-approval-rules`. Semua endpoint **Baru** dan sudah diuji
runtime 7 dan 8 Desember 2026.

| Method | Path | Hak | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | `JournalApprovalRule : Read` | — | `JournalApprovalRuleFilterMetadataResponse` | `200`, `403` |
| `GET` | `/summary?legalEntityId=` | `JournalApprovalRule : Read` | `JournalApprovalRuleLegalEntityQuery` | `JournalApprovalRuleSummaryResponse` | `200`, `400`, `403` |
| `GET` | `/` | `JournalApprovalRule : Read` | `JournalApprovalRuleQuery` | `PagedResult<JournalApprovalRuleResponse>` | `200`, `400`, `403` |
| `GET` | `/options?legalEntityId=&journalTypeId=&onlyActive=&search=` | `JournalApprovalRule : Read` | `JournalApprovalRuleOptionQuery` | `List<JournalApprovalRuleOptionResponse>` | `200`, `400`, `403` |
| `GET` | `/{id}` | `JournalApprovalRule : Read` | — | `JournalApprovalRuleResponse` | `200`, `403`, `404` |
| `POST` | `/` | `JournalApprovalRule : Create` | `CreateJournalApprovalRuleRequest` | `JournalApprovalRuleResponse` | `201`, `400`, `403`, `409` |
| `PUT` | `/{id}` | `JournalApprovalRule : Update` | `UpdateJournalApprovalRuleRequest` | `JournalApprovalRuleResponse` | `200`, `400`, `403`, `404`, `409` |
| `PATCH` | `/{id}/status` | `JournalApprovalRule : Update` | `UpdateJournalApprovalRuleStatusRequest` | `JournalApprovalRuleResponse` | `200`, `400`, `403`, `404`, `409` |
| `DELETE` | `/{id}` | `JournalApprovalRule : Delete` | — | `JournalApprovalRuleDeleteResponse` | `200`, `403`, `404` |

`JournalApprovalRuleQuery` menerima `legalEntityId` (wajib), `journalTypeId`, `isActive`, `requiredApprovalLevels`,
`search`, `startDate`/`endDate`/`customPeriod` (tanggal ubah atau buat), `sortBy`, `sortDirection`, `pageNumber`, dan
`pageSize`. Kolom yang dapat diurutkan: `journalTypeCode`, `startAmount`, `requiredApprovalLevels`, `updateDateTime`, dan
`createDateTime`.

**Contoh permintaan dan respons nyata** `POST /master-data/journal-approval-rules` (8 Desember 2026):

```json
{
  "legalEntityId": "3bf63974-a754-4b20-81ee-70894f6fb058",
  "journalTypeId": "9294460c-fe58-432e-a7ac-694b1be060ba",
  "startAmount": 10000000,
  "requiredApprovalLevels": 2,
  "description": "Uji BE-ACC-FIN-004-01 atas izin Rizki 7 Desember 2026"
}
```

Respons `201` dengan pesan "Ambang persetujuan SA PT Metropolitan Medical Centre mulai Rp 10.000.000 → 2 tingkat
ditambahkan (aktif)." Isi `data` dari `GET /{id}`:

```json
{
  "legalEntityName": "PT Metropolitan Medical Centre",
  "journalTypeCode": "SA", "journalTypeName": "Saldo Awal", "journalTypeIsActive": true,
  "startAmount": 10000000, "nextStartAmount": 100000000, "requiredApprovalLevels": 2,
  "isActive": true, "createByName": "SuperAdmin", "updateByName": null
}
```

**Keputusan teknis di dalam batas desain (delta terhadap kartu):**

| Standar | Keadaan | Dasar |
| --- | --- | --- |
| Letak folder | Berkas ambang ada di `JournalManagement/{Models,DTOs,Services,Controllers}` dan konfigurasinya di `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/`, bukan `MasterData/JournalApprovalRule/` seperti rancangan awal di kartu dan bagian 34.4–34.5 (teks keduanya sudah diselaraskan 8 Desember 2026). Alasannya: registry memetakan folder `MasterData` ke prefix `Mst`, sehingga entitas `Acc*` di sana menjadi `QBE-MOD-002` VIOLATION. Rute, Tag, modul akses, dan nama Resource **tidak berubah** | Izin Rizki 7 Desember 2026; QBE Strict (bagian 5) |
| Urutan kerja | Semua kode (langkah 1–4 dan 6–9) ditulis lebih dulu, lalu berhenti untuk migration. Kartu menaruh titik berhenti sesudah langkah 4. Tujuannya satu build dan satu `migrations add` untuk seluruh model | Hasil migration diperiksa sama ketatnya (bagian 5) |
| Bentuk metadata | Mengikuti standar master data penuh (`dateFormat`, `defaultFilter`, `customPeriods`, `sortOptions`, `sortableFields`, `pageSizeOptions`, `levelOptions`, `requiredApprovalLevelOptions`, `maxApprovalLevels`, `queryParameters`, `createFields`, `updateFields`), sehingga DTO berisi 17 class, bukan "sepuluh class" seperti di kartu | Bentuk sembilan endpoint master data (baseline `petty-cash-categories`) |
| Saringan tambahan | Daftar dapat disaring menurut jumlah tingkat dan rentang tanggal (`customPeriod`). Nilai tidak sah ditolak `400` | Baseline master data |
| Nama aktor | Respons membawa `createByName` dan `updateByName` | Baseline master data |
| Jenis jurnal kosong | `journalTypeId` kosong dijawab "Jenis jurnal tidak ditemukan." (`400`), sama dengan jenis yang tidak ada. `VAL-APR-03` tidak punya bunyi terpisah untuk "wajib" | `validation-matrix.md` `VAL-APR-03` |
| Isian wajib | Request bertipe nullable tanpa `[Required]`, sehingga layanan yang menjawab dengan pesan kontrak, bukan ProblemDetails MVC | Pelajaran `BE-ACC-FIN-003-01` |

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-004-01-20261207/`. Bukti putaran 1 disimpan di
subfolder `putaran-1-sebelum-pindah-folder/`.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE` di registry), submodule `JournalManagement`. Berkas baru `NEW CODE`; `AccJournal`, `AccJournalApproval`, dua konfigurasinya, dan `Program.cs` `TOUCHED LEGACY`. Entitas berprefix `Acc` | `PASS` | Bagian ini |
| QBE Strict sesudah pindah folder, 12 berkas (7 Desember) | `VIOLATION: 0`. Sebelum pindah: `QBE-MOD-002` pada dua model di `MasterData/` | `PASS` | Keluaran perintah, 7 Desember 2026 |
| QBE Strict `GitRange` `c737b805~1..c737b805` (8 Desember), mode yang sama dengan gerbang CI | 15 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran perintah, 8 Desember 2026 |
| Nol baris komentar baru | Berkas baru dan berkas lama hanya bertambah baris kode | `PASS` | `git diff` |
| Migration `20261207080958_AddJournalApprovalLevels` (baca-saja) | **Accounting**: 2 `CreateTable` (`AccJournalApprovalRule`, `AccJournalApprovalRound`); 4 `AddColumn` (`AccJournal.ApprovalRound` bawaan `0`, `AccJournal.CurrentApprovalLevel`, `AccJournalApproval.ApprovalRound` bawaan `0`, `AccJournalApproval.ApprovalLevel`); 6 `CreateIndex` (unique bersaring `"IsDelete" = false` di ambang, unique `(JournalId, RoundNumber)`, dua unique bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0`, dua index `JournalTypeId`). **Farmasi** (keputusan Rizki): `MstCategoryType` + 2 index, 8 kolom nullable `MstDrug`, `MstDrugCategory.CategoryTypeId` + index + FK. **HR**: 7 operasi dipangkas. Seluruh FK `ReferentialAction.Restrict`; nol `migrationBuilder.Sql`; nol `Drop`/`Alter` di `Up`. `Down`: kebalikan persis | `PASS` | Berkas migration; `evidence/23` |
| Snapshot | `+322 / −23`. Entitas baru: `AccJournalApprovalRound`, `AccJournalApprovalRule`, `MstCategoryType`; `MstDrugCategory` mendapat blok relasi. Baris yang hilang hanya dua kolom bayangan HR dan bawaan `IsRequired`, yang memang sudah dicabut dari model HR. Nol entitas hilang (2436 → 2442 baris `modelBuilder.Entity`) | `PASS` | `git diff c737b805~1 c737b805` |
| `database update` | Percobaan pertama gagal `42704` (FK HR yang tidak ada) dan seluruhnya dibatalkan. Sesudah operasi HR dipangkas, diterapkan Rizki 7 Desember 2026 | `PASS` | `evidence/23` bagian 1 |
| Build ulang Rizki sesudah pindah folder | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 7 Desember 2026 15:50:34 WIB, lebih baru dari source terakhir (15:42:34). Backend berjalan sejak 8 Desember 2026 08:20 WIB dari DLL itu | `PASS` | Cap waktu berkas dan proses |
| `dotnet ef migrations has-pending-model-changes --no-build` (8 Desember, baca-saja) | "No changes have been made to the model since the last migration." Pindah namespace tidak meninggalkan selisih model | `PASS` | Keluaran perintah |
| Probe baca (`00-probe.mjs`) | Metadata `levelOptions = [1,2,3]`, `maxApprovalLevels = 3`; ringkasan kosong `activeJournalTypeWithoutRule = 6` (JA, JB, JP, JT, JU, SA aktif); daftar dan pilihan kosong; tanpa `legalEntityId` → `400` "Badan hukum wajib dipilih."; `customPeriod=kemarin` → `400`; `requiredApprovalLevels=4` → `400`; id acak → `404`; LOKET → `403` | `PASS` | `00-probe.json` |
| Uji API putaran 1 (7 Desember, 15:34:49–15:34:54 WIB, sebelum pindah folder) | 8/8 `PASS` | `PASS` | `putaran-1-sebelum-pindah-folder/01-uji-api.json` |
| Penilaian log putaran 1 | 31 entri `JournalApprovalRule.*`; 10/10 syarat | `PASS` | `putaran-1-sebelum-pindah-folder/02-nilai-log.json` |
| **Uji API putaran 2** (8 Desember, 08:36:40–08:36:49 WIB, DLL sesudah pindah) | 8/8 `PASS`; pembersihan awal 0 ambang dan akhir 0 sisa | `PASS` | `01-uji-api.json` |
| **Penilaian log putaran 2** (`Logs/quilvian-backend-20261208.json`) | 31 entri: `Create` 4 `Information` + 13 `Warning`; `Update` 1 + 3; `UpdateStatus` 2 + 3; `Delete` 4 + 1. Nilai sama dan `GET` tidak dicatat. 10/10 syarat | `PASS` | `02-nilai-log.json` |

Skrip `02-nilai-log.mjs` disunting 8 Desember 2026 hanya pada nama berkas log: tanggalnya kini diambil dari `startedAt`
putaran, bukan tertulis tetap `20261207`.

**Hasil per skenario (putaran 2, 8 Desember 2026; putaran 1 identik):**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F156` | Metadata, ringkasan, daftar, dan pilihan sebelum ada ambang (probe) | `PASS` |
| `F157` | Tambah SA Rp 0 → 1, Rp 10 jt → 2, Rp 100 jt → 3 (`201`, pesan persis); `nextStartAmount` 10 jt / 100 jt / `null`; tiga pilihan berlabel "SA mulai Rp 100.000.000 → 3 tingkat"; ringkasan 3/3 aktif, 1 jenis berambang, 5 jenis aktif tanpa ambang; rincian membawa keterangan dan `createByName` | `PASS` |
| `F158` | Tingkat 4, nominal −1, nominal 1,005, nominal kosong, tingkat kosong, keterangan 501, jenis kosong, jenis acak, badan hukum kosong, dan badan hukum acak → `400` dengan pesan kontrak persis; kembar Rp 10 jt → `409` "Ambang mulai Rp 10.000.000 untuk jenis SA sudah ada. Ubah atau aktifkan ambang itu."; jumlah ambang tetap 3 | `PASS` |
| `F159` | Tambah Rp 200 jt → 2 → `409`; tambah Rp 5 jt → 3 → `409` (menyebut ambang Rp 10 jt yang menjadi turun); tambah Rp 200 jt → 2 nonaktif → `201`; aktifkan → `409`; nonaktifkan Rp 100 jt → `200`; aktifkan Rp 200 jt → `200`; aktifkan Rp 100 jt → `409`; `nextStartAmount` Rp 10 jt melompat ke Rp 200 jt | `PASS` |
| `F160a` | Ubah Rp 200 jt → Rp 150 jt, 2 → 3 tingkat → `200` "…: mulai Rp 200.000.000 → Rp 150.000.000; 2 → 3 tingkat; keterangan diubah."; nilai sama → "tidak berubah"; kembar → `409`; tingkat 0 → `400`; status sama → "sudah aktif"; status kosong → `400` "Status aktif wajib diisi."; id acak → `404` | `PASS` |
| `F160b` | Hapus keempat ambang → `200` "… dihapus. Jurnal yang sedang menunggu persetujuan tidak terpengaruh."; `GET` sesudahnya `404`; hapus ulang `404`; daftar dan ringkasan kosong | `PASS` |
| `F161` | LOKET tanpa hak → `403` "Anda tidak memiliki akses ke menu atau fitur ini." di sembilan endpoint | `PASS` |
| `AC-7` | `GET role-access/resources/structured`: modul `ACCOUNTING_MASTER_DATA`, controller `JournalApprovalRule`, aksi `Create`, `Delete`, `Read`, `Update` | `PASS` |
| `AC-8` | Daftar jurnal `200`; rincian `JB/2031/02/00001` `200` dengan 3 riwayat persetujuan terbaca sesudah kolom baru ada di DB | `PASS` |
| `VAL-APR-03` jenis nonaktif | Keenam jenis jurnal aktif. Menonaktifkan jenis master hanya demi uji tidak diizinkan, sehingga cabang `409` "Jenis jurnal {kode} nonaktif dan tidak dapat diberi ambang baru." diperiksa di `AccJournalApprovalRuleService.CreateAsync` | `SOURCE VERIFIED` |

**Keadaan data DB dev sesudah uji:** nol ambang berlaku. Delapan baris `AccJournalApprovalRule` jenis SA bertanda hapus,
empat dari tiap putaran. Index unik bersaring `"IsDelete" = false`, jadi baris ini tidak menghalangi ambang baru. Tabel
`AccJournalApprovalRound` kosong. Jurnal lama memiliki `ApprovalRound = 0` dan kolom tingkat `null` (bawaan migration).
Tidak ada perubahan hak peran.

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Migration hanya berisi operasi bagian 34.14; snapshot bertambah dua entitas dan empat properti, nol entitas modul lain hilang | `PASS` dengan delta yang diputuskan Rizki: objek farmasi tanpa migration ikut, operasi HR dipangkas (`evidence/23`) | Bagian 5, baris migration dan snapshot |
| AC-2 | Metadata, ringkasan, dan daftar kosong: `levelOptions = [1,2,3]`, `activeJournalTypeWithoutRule` = jumlah jenis aktif | `PASS` | `F156` (`00-probe.json`) |
| AC-3 | Tiga ambang `201`; `nextStartAmount` benar; log `Create` bertekst | `PASS` | `F157`, log |
| AC-4 | `VAL-APR-02`..`07`, `09` → kode dan pesan kontrak; jumlah ambang tetap | `PASS`; cabang jenis nonaktif `VAL-APR-03` `SOURCE VERIFIED` | `F158`, `F160a`, `F160b` |
| AC-5 | `VAL-APR-08` pada tambah, ubah, dan aktifkan; menonaktifkan tidak diperiksa | `PASS` | `F159` |
| AC-6 | `PUT`, `PATCH`, `DELETE` `200`; `404` sesudah hapus; log lama → baru | `PASS` | `F160a`, `F160b`, log |
| AC-7 | `403` tanpa hak di sembilan endpoint; Resource muncul di Akses Role dengan empat aksi | `PASS` | `F161`, `AC-7` |
| AC-8 | Jalur jurnal berperilaku seperti sebelumnya; kolom baru belum dibaca | `PASS` untuk baca (runtime). Jalur tulis (Ajukan, Setujui, Tolak, Sahkan, Balik) `SOURCE VERIFIED`: `AccJournalService` dan `JournalController` tidak disunting, dan kolom baru berbawaan `0`/`null`. Regresi runtime lengkap adalah `F177` di `BE-ACC-FIN-004-02`, sesuai kartu ("bagian dari `F177`") | `AC-8`; `git diff` |

**Definition of Done: terpenuhi.** AC-1..AC-8 terbukti; laporan ini selesai; roadmap dan traceability ditandai ✅. Status
task ✅ (8 Desember 2026). Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Hak `JournalApprovalRule` belum dipegang peran mana pun | Layar `FE-ACC-FIN-004-01` hanya terbuka untuk SuperAdmin sampai admin mencentangnya di Akses Role | Admin sistem (operasional) |
| Ambang yang dibuat sesudah `004-02` berlaku untuk pengajuan semua orang | Ambang uji pada jenis yang dipakai harian (JU) akan menahan jurnal orang lain di tingkat 2/3 | Rizki — uji `004-02` memakai jenis SA, sama dengan task ini |
| `MstCategoryType` (farmasi) dibuat kosong; bawaan `IsRequired` HR masih ada di DB dev | Di luar Accounting | BenariDev02 dan Hamzah (`evidence/23`) |

**Task berikutnya:** `FE-ACC-FIN-004-01`, layar Aturan Persetujuan Jurnal (urutan berpasangan). Kontrak sembilan endpoint
sudah teruji, dan DB dev bersih dari ambang aktif.
