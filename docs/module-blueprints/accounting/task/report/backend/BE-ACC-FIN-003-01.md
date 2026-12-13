# Laporan Perubahan Backend — `BE-ACC-FIN-003-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-003-01` |
| Judul | Tabel alokasi, pengaturan, dan jenis jurnal JA |
| Slice | `FIN-11` — pusat biaya/pusat laba dan alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 8, kartu `BE-ACC-FIN-003-01` |
| Trace | `ACC-DEC-236`..`244`, `249`, `252`, `255` butir 1–4, 12, 15, 17–19, 25, 26, `256`; `FR-FIN-101`..`104`, `109` (seed), `116` (`Read`/`Update`); `ACC-VALIDATION-0.19` (`VAL-ALC-01`..`15`); `ACC-PERMISSION-0.15`; kamus data bagian 27; desain `02-backend-architecture.md` bagian 32.1–32.8, 32.16–32.21 |
| Contract version | `ACC-API-0.24` — `approved` Rizki 3 Desember 2026 (`GATE-DESAIN-1203B`) |
| Dependency | `BE-ACC-FIN-002-01` ✅ (migration terakhir `AddAccountGroupLock`) |
| Klasifikasi | `HIGH` — tujuh tabel baru + migration, satu controller dan modul akses baru, satu layanan baru dengan satu baris `Program.cs` |
| Task mode | `BACKEND` (perintah Rizki "lanjut build-module-backend BE-ACC-FIN-003-01"; lanjutan sesudah build dan `database update` Rizki) |
| Target tulis | `NewQuilvianSystemBackend` branch `rizkiG`: `Areas/Corporate/AccountingManagement/CostAllocation/**`, `Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/**`, satu baris `Program.cs`, satu definisi di `AccountingMasterDataSeeder.cs`, laporan ini, dan baris status roadmap/traceability. Migration dibuat dan diterapkan Rizki sendiri |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `cf0882ac` (`rizkiG`, belum di-push); source task ini, migration, dan dokumen ACC-FIN-003 belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai** — migration `20261203075314_AddCostAllocation` diperiksa bersih dan diterapkan; uji API putaran pertama 12/13 `PASS` (13/13 sesudah penilaian ulang log); dua pesan yang menyimpang dari kontrak (`VAL-ALC-09`, `VAL-ALC-13`) diperbaiki, build ulang Rizki (DLL 15:22 WIB), uji ulang 5/5 `PASS`, asap jalur sukses `PASS` |

---

## 1. Masalah yang diperbaiki

Accounting sudah mencatat unit biaya di setiap baris jurnal beban, tetapi tidak tahu unit mana yang menghasilkan
pendapatan (pusat laba) dan unit mana yang hanya menimbulkan biaya (unit penunjang), tidak tahu akun pendapatan mana
milik unit mana, dan tidak punya tempat menyimpan cara membagi biaya unit penunjang. Task ini membuat seluruh tempat
penyimpanan ACC-FIN-003 (tujuh tabel) beserta API pengaturannya: klasifikasi unit, peta akun pendapatan, aturan
alokasi dengan angka dasar, dan dua akun alokasi khusus, ditambah jenis jurnal `JA` di seeder. Proses alokasi (simulasi,
jurnal `JA`, Alokasi Ulang) dan laporan per unit dikerjakan task berikutnya; **sampai `003-02`/`003-03` selesai, belum
ada jurnal yang terpengaruh pengaturan ini.**

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Pengelola alokasi menyiapkan dasar pembagian biaya unit penunjang ke pusat laba dan dasar atribusi pendapatan per unit |
| Pelaku | Staf akuntansi pengelola alokasi (`CostAllocation : Update`); pembaca pengaturan (`CostAllocation : Read`) |
| Pemicu | Persiapan sebelum alokasi bulanan pertama, atau perubahan struktur unit / angka dasar |
| Prasyarat | Unit biaya ada di Master Data HR; dua akun Beban baru khusus alokasi sudah dibuat di Bagan Akun |
| Langkah | (1) Tetapkan akun alokasi Keluar dan Masuk → (2) klasifikasikan unit sebagai Pusat Laba atau Unit Penunjang → (3) petakan akun pendapatan ke pusat laba → (4) buat satu aturan per unit penunjang dengan satuan dan angka per tujuan |
| Aturan | Unit yang dipakai aturan/peta tertahan pada perannya; peta hanya akun Pendapatan → Pusat Laba aktif dan diwarisi turunan; satu aturan per Unit Penunjang (termasuk nonaktif); tujuan hanya Pusat Laba aktif; angka ≥ 0, jumlah > 0; akun alokasi wajib akun Beban khusus yang belum pernah dipakai |
| Status | Aturan: Aktif ↔ Nonaktif; dihapus = tandai hapus. Klasifikasi/peta: ada atau kosong |
| Jalur tidak normal | Bagian 4 — `400`/`404`/`409` per `VAL-ALC-01`..`15` |
| Hasil akhir | Baris pengaturan tersimpan; log berisi nilai lama → baru di teks pesan |

**Contoh nyata dari uji 3 Desember 2026.** CC-MMC-00001 Pusat Biaya Pelayanan Medis ditandai Unit Penunjang (log
"Klasifikasi CC-MMC-00001 Pusat Biaya Pelayanan Medis: Belum diklasifikasi → Unit Penunjang."), aturan "kg cucian"
dibuat dengan tujuan CC-MMC-00002 = 1.200 dan CC-MMC-00003 = 800 (porsi 0,6 / 0,4), lalu CC-MMC-00001 dicoba diubah
menjadi Pusat Laba → `409` "Unit CC-MMC-00001 Pusat Biaya Pelayanan Medis masih menjadi sumber aturan aktif dan harus
tetap Unit Penunjang. Nonaktifkan aturannya lebih dahulu."

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`BudgetController.cs`, `AccBudgetService.cs`, `AccBudgetLine*`, `AccAccountGroupLock*`, `BudgetDtos.cs`,
`AccountGroupLockDtos.cs`, `AccountingServiceResult.cs`, `AccountingLegalEntityGuard.cs`, `IdentityModel.cs`,
`AccChartOfAccount.cs`, `MstCostCenter.cs`, `MstLegalEntity.cs`, `AccJournalLine.cs`, `AccPostingRuleLine.cs`,
`AccRecurringJournalTemplateLine.cs`, `AccountingMasterDataSeeder.cs`, `AccJournalTypeService.cs`,
`JournalTypeController.cs`, `AccessPermissionService.cs`, `Program.cs` blok Accounting, `NewQuilvianSystemBackend.csproj`
(`<Nullable>enable</Nullable>`), `Migrations/20261203075314_AddCostAllocation.cs` + snapshot; aturan `rules/backend`
(`TASK_RULES`, `DATABASE_RULES`, `API_RULES`), `BACKEND_ENGINEERING_CONTRACT`, dan `contracts/validation-matrix.md`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/AccountingManagement/CostAllocation/Enums/CostCenterClassification.cs` | Baru | `ProfitCenter = 1`, `SupportUnit = 2` |
| `…/CostAllocation/Enums/CostAllocationRunStatus.cs` | Baru | Tujuh status turunan (dipakai `003-03`) |
| `…/CostAllocation/Enums/CostAllocationPeriodState.cs` | Baru | Lima keadaan periode (dipakai `003-03`) |
| `…/CostAllocation/Models/` (7 model) | Baru | Persis kamus data bagian 27, semua `IdentityModel` |
| `Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/*Configuration.cs` (7) | Baru | FK `Restrict`, unique bersaring `"IsDelete" = false`, presisi `numeric`, index |
| `…/CostAllocation/DTOs/CostAllocationDtos.cs` | Baru; **disunting 3 Des sesudah uji** | Request/response pengaturan `ACC-API-0.24`. Perbaikan: `BasisUnitName`, `Description`, `Targets`, `BasisValue`, `IsActive` tanpa `[Required]`/`[MaxLength]` dan bertipe nullable, supaya layanan — bukan validasi model ASP.NET — yang menjawab dengan pesan kontrak |
| `…/CostAllocation/Services/AccCostAllocationService.cs` | Baru (`partial`); **disunting 3 Des sesudah uji** | Pengaturan + static `IdAkunAlokasiAsync`, `KlasifikasiAsync`, `PetaEfektifAsync`, `AkunAlokasiTerkunciAsync`, `LabelKlasifikasi`. Perbaikan: pesan `VAL-ALC-13` diganti teks kontrak |
| `…/CostAllocation/Controllers/CostAllocationController.cs` | Baru | 12 endpoint, modul akses `ACCOUNTING_COST_ALLOCATION`, log `CostAllocation.*` |
| `Program.cs` | Diperbarui — **satu baris** | `AddScoped<…CostAllocation.Services.AccCostAllocationService>()` sesudah `AccBudgetService` (`ACC-DEC-256`) |
| `Areas/Corporate/AccountingManagement/MasterData/Seeders/AccountingMasterDataSeeder.cs` | Diperbarui — **satu definisi** | `new JournalTypeDefinition("JA", "Jurnal Alokasi", "JA", true, true)` |
| `Migrations/20261203075314_AddCostAllocation.cs` + `.Designer.cs` + `ApplicationDbContextModelSnapshot.cs` | Baru / diperbarui — **dibuat Rizki** | Lihat bagian 5 |

22 berkas source milik agent + 3 berkas migration milik Rizki. Tidak ada `DbSet` baru; `ApplicationDbContext.cs`,
`MstCostCenter`, `AccJournalService`, `AccAccountingEventService`, dan `AccPeriodClosingService` tidak disunting.

### 3.3 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | 12 endpoint baru di `api/v1/corporate/accounting/cost-allocation`; nol endpoint lama berubah bentuk. Perilaku baru endpoint lama: `POST /master-data/journal-types/seed` kini juga mengisi `JA` |
| Database | Tujuh tabel baru lewat migration `20261203075314_AddCostAllocation`, sudah diterapkan Rizki ke DB dev 3 Desember 2026 |
| Keamanan | Resource baru `CostAllocation`; aksi `Read` dan `Update` terdaftar di Akses Role (modul `ACCOUNTING_COST_ALLOCATION`); **belum dipegang peran mana pun**. Tidak ada hardcode peran |
| Log | Isi wajib di teks pesan (nilai lama → baru); tanpa rupiah; nilai sama tidak dicatat |
| Data DB dev | Jenis jurnal `JA` kini ada — sampai `003-02` memasang `VAL-ALC-28`, jenis ini masih **dapat dipilih untuk jurnal manual**. Lihat bagian 7 |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Cost Allocation")]`

Base URL `api/v1/corporate/accounting/cost-allocation`. Semua endpoint **Baru** dan sudah diuji runtime 3 Desember 2026.

| Method | Path | Hak | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/cost-centers?legalEntityId=` | `CostAllocation : Read` | — | `CostCenterClassificationListResponse` | `200`, `400`, `403`, `409` (penjaga) |
| `PUT` | `/cost-centers/{costCenterId}/classification` | `CostAllocation : Update` | `SetCostCenterClassificationRequest` | `CostCenterClassificationRowResponse` | `200`, `400`, `403`, `404`, `409` |
| `GET` | `/revenue-account-mappings?legalEntityId=` | `CostAllocation : Read` | — | `RevenueAccountMappingListResponse` | `200`, `400`, `403` |
| `PUT` | `/revenue-account-mappings/{accountId}` | `CostAllocation : Update` | `SetRevenueAccountMappingRequest` | `RevenueAccountMappingRowResponse` | `200`, `400`, `403`, `404`, `409` |
| `GET` | `/rules?legalEntityId=` | `CostAllocation : Read` | — | `List<CostAllocationRuleListItemResponse>` | `200`, `400`, `403` |
| `GET` | `/rules/{id}` | `CostAllocation : Read` | — | `CostAllocationRuleDetailResponse` | `200`, `403`, `404` |
| `POST` | `/rules` | `CostAllocation : Update` | `CreateCostAllocationRuleRequest` | `CostAllocationRuleDetailResponse` | `201`, `400`, `403`, `404`, `409` |
| `PUT` | `/rules/{id}` | `CostAllocation : Update` | `UpdateCostAllocationRuleRequest` | `CostAllocationRuleDetailResponse` | `200`, `400`, `403`, `404`, `409` |
| `PATCH` | `/rules/{id}/status` | `CostAllocation : Update` | `SetCostAllocationRuleStatusRequest` | `CostAllocationRuleDetailResponse` | `200`, `400`, `403`, `404`, `409` |
| `DELETE` | `/rules/{id}` | `CostAllocation : Update` | — | `bool` | `200`, `403`, `404` |
| `GET` | `/settings?legalEntityId=` | `CostAllocation : Read` | — | `CostAllocationSettingResponse` | `200`, `400`, `403` |
| `PUT` | `/settings` | `CostAllocation : Update` | `SaveCostAllocationSettingRequest` | `CostAllocationSettingResponse` | `200`, `400`, `403`, `404`, `409` |

**Contoh permintaan dan respons nyata** `POST /cost-allocation/rules`:

```json
{
  "legalEntityId": "3bf63974-a754-4b20-81ee-70894f6fb058",
  "sourceCostCenterId": "{CC-MMC-00001}",
  "basisUnitName": "kg cucian",
  "description": "Uji BE-ACC-FIN-003-01 atas izin Rizki 3 Desember 2026",
  "isActive": true,
  "targets": [
    { "targetCostCenterId": "{CC-MMC-00002}", "basisValue": 1200 },
    { "targetCostCenterId": "{CC-MMC-00003}", "basisValue": 800 }
  ]
}
```

→ `201`, pesan "Aturan alokasi CC-MMC-00001 Pusat Biaya Pelayanan Medis (kg cucian) dibuat. Tujuan: CC-MMC-00002
1.200; CC-MMC-00003 800.", `data.targets[].proportion` 0,6 dan 0,4, `totalBasisValue` 2000.

**Keputusan teknis di dalam batas desain:**

| Standar | Keadaan | Dasar |
| --- | --- | --- |
| Arketipe endpoint | Master data pengaturan (bukan transaksi); tidak memakai sembilan endpoint baseline master data karena kontraknya ditetapkan `ACC-API-0.24` (klasifikasi dan peta adalah atribut per unit/akun, bukan koleksi sendiri) | `ACC-API-0.24`; `ACC-DEC-249` |
| Tulis tanpa perubahan | Nilai sama → `200` tanpa menulis dan tanpa log | Backend bagian 32.7 butir 3; terbukti di log (bagian 5) |
| `isLocked` pengaturan | Sudah membaca keberadaan `AccCostAllocationRun`; `false` sampai `JA` pertama | Delta kecil terhadap kartu `003-03` butir 3 — `003-03` tidak perlu menyuntingnya lagi |
| Aksi di Akses Role | Task ini memunculkan `Read` dan `Update`; `Generate` baru dapat muncul di `003-03` karena `[AccessAction]` hanya menempel pada endpoint (`POST /runs`) | Delta terhadap AC-8 kartu yang menyebut tiga aksi |
| Validasi isian wajib | Isian teks, daftar tujuan, angka dasar, dan status aktif tidak memakai `[Required]`/`[MaxLength]`; layanan yang memeriksa dan memberi pesan kontrak. Dengan `<Nullable>enable</Nullable>`, properti non-nullable diwajibkan diam-diam oleh MVC, sehingga tipenya dibuat nullable | `VAL-ALC-09`..`11`; temuan uji bagian 5 |
| Komentar "lima jenis jurnal" di seeder dan `AccJournalTypeService` | Kini enam; komentar lama tidak disunting (kesepakatan kerja) | Dicatat sebagai teks basi |

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-003-01-20261203/`.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE` di registry), Submodule baru `CostAllocation`; berkas baru `NEW CODE`, seeder dan `Program.cs` `TOUCHED LEGACY`; entity berprefix `Acc`. QBE berlaku: MOD-001..003, NAM-002/004, ENT-001..003, CFG-001, SVC-001, API-001, PERM-001, LOG-001, VAL-001, TXN-001, DTO-001, ENUM-001, DEL-001, AUD-001 | `PASS` | Bagian ini |
| QBE Strict 22 berkas (pengodean awal) | `VIOLATION: 0`, `REVIEW: 0` | `PASS` | Keluaran perintah, 3 Desember 2026 |
| QBE Strict 2 berkas sesudah perbaikan pesan | `CostAllocationDtos.cs`, `AccCostAllocationService.cs`: `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` | Keluaran perintah, 3 Desember 2026 |
| Nol baris komentar baru | Folder baru dan dua berkas lama hanya bertambah baris kode | `PASS` | `grep` |
| Build Rizki (pengodean awal) | Sukses; DLL 14:57 WIB | `PASS` | Pernyataan Rizki + cap waktu DLL |
| Migration `20261203075314_AddCostAllocation` (baca-saja) | `Up`: 7 `CreateTable` (`AccCostAllocationRule`, `AccCostAllocationRun`, `AccCostAllocationSetting`, `AccCostCenterClassification`, `AccRevenueAccountMapping`, `AccCostAllocationRuleTarget`, `AccCostAllocationRunLine`) + 19 `CreateIndex` (5 unique bersaring `"IsDelete" = false`, 1 unique `JournalId`); 19 FK seluruhnya `ReferentialAction.Restrict` ke `MstLegalEntity` (5), `MstCostCenter` (6), `AccChartOfAccount` (3), `AccCostAllocationRule` (2), `AccCostAllocationRun`, `AccAccountingPeriod`, `AccJournal`; nol `AddColumn`/`AlterColumn`/`Drop` di `Up`. `Down`: 7 `DropTable` saja | `PASS` | Berkas migration |
| Snapshot | `+674 / −0` baris; entitas yang bertambah tepat tujuh entitas `CostAllocation.Models.*`; nol baris lama hilang | `PASS` | `git diff --numstat` + daftar `modelBuilder.Entity` |
| `database update` | Diterapkan Rizki; kelima `GET` membaca tabel baru `200` (sebelum migration akan `42P01`) | `PASS` | `00-baca-awal.mjs` |
| Uji API putaran 1 (`01-uji-api.mjs`, 15:09 WIB) | 12/13 `PASS`; butir `LOG` `FAIL` karena pola skrip `/tidak berubah/` ikut menangkap pesan sukses hapus aturan "… Jurnal alokasi yang sudah dibuat tidak berubah." — **cacat skrip, bukan backend** | Lihat baris berikut | `01-uji-api.json`, `01-kutipan-log.txt` |
| Penilaian ulang log (`02-nilai-ulang-log.mjs`) | Pola diganti pesan nilai-sama yang persis; 11/11 syarat log `PASS` atas entri rentang waktu yang sama | `PASS` | `02-nilai-ulang-log.json` |
| Pencocokan pesan dengan `validation-matrix.md` | `VAL-ALC-02`..`08`, `10`..`12`, `14` sama persis. **Menyimpang:** `VAL-ALC-09` — satuan `""` dan 51 karakter → `400` ProblemDetails Inggris "The BasisUnitName field is required." (skrip putaran 1 hanya memeriksa kode `400`); `VAL-ALC-13` — layanan mengeluarkan "Akun 4-1002 Pendapatan Rawat Inap harus akun Beban yang aktif, menerima transaksi, dan bukan control account." alih-alih teks kontrak. Hal serupa untuk `PATCH …/status` tanpa `isActive` | `FAIL` → diperbaiki di source | `01-uji-api.json` (`F114.satuanKosong`, `F115.tanpaStatus`, `F116.pendapatan`) |
| Build ulang Rizki sesudah perbaikan | Sukses; DLL 15:22 WIB, backend menyala kembali (tanpa migration) | `PASS` | Pernyataan Rizki + cap waktu DLL |
| Uji ulang pesan (`04-uji-ulang-pesan.mjs`, 15:23 WIB) | 5/5 `PASS`: `VAL-ALC-09` — satuan `""`, spasi, 51 karakter, tidak dikirim (POST dan PUT) → `400` "Satuan dasar wajib diisi, paling banyak 50 karakter."; keterangan 501 → "Keterangan paling banyak 500 karakter."; tujuan `null`/tidak dikirim → "Aturan wajib memiliki sekurang-kurangnya satu tujuan."; angka dasar `null`/tidak dikirim → "Angka dasar wajib diisi."; `isActive` kosong → "Status aktif wajib diisi."; `VAL-ALC-13` akun Pendapatan dan grup → `409` "Akun alokasi harus akun Beban yang aktif dan menerima transaksi."; aturan dan pengaturan akun identik sebelum/sesudah (nol tulis) | `PASS` | `04-uji-ulang-pesan.json` |
| Asap jalur sukses DTO baru (`05-asap-jalur-sukses.mjs`) | `PATCH …/status` `isActive: true` → `200` "… sudah aktif."; klasifikasi sama → `200` "tidak berubah" (nol tulis) | `PASS` | `05-asap-jalur-sukses.json` |
| Regresi baca (`03-regresi-dan-keadaan-akhir.mjs`) | Daftar jurnal, periode 2031, neraca saldo 2026-11, laba rugi 2026-11, jenis jurnal, bagan akun: 6/6 `200` | `PASS` | `03-regresi-dan-keadaan-akhir.json` |

**Hasil per skenario (putaran 1, 3 Desember 2026):**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F111` | Daftar 5 unit urut kode, hitungan 0/0/5; CC-MMC-00001 → Unit Penunjang, 00002..00004 → Pusat Laba dengan pesan lama → baru; nilai sama `200` "tidak berubah" tanpa log; `classification: 3` → `400` pesan kontrak | `PASS` |
| `F113` | Peta 4-1000 → 00002, 4-1002 → 00003; anak 4-1003, 4001, 4-1004 efektif 00002 `inheritedFromAccountCode = "4-1000"`; 4-0000 tanpa peta; 5-1001 `409`; ke Unit Penunjang `409`; badan hukum lain `409`; akun/unit tak ada `404`; hapus peta 4-1004 `200` dan kembali mewarisi 4-1000 | `PASS` |
| `F114` | Aturan `201` porsi 0,6/0,4; aturan kedua `409`; sumber Pusat Laba / belum diklasifikasi / badan hukum lain `409`; tujuan Unit Penunjang / belum diklasifikasi `409`; tujuan ganda, semua nol, negatif, lima desimal, tanpa tujuan `400` pesan kontrak; satuan kosong/spasi/51 `400` (**pesan menyimpang**, lihat atas); nol aturan tersimpan dari penolakan | `PASS` (kode) |
| `F112` | Badan hukum lain `409`; sumber aturan aktif → Pusat Laba / kosong `409`; tujuan + peta → Unit Penunjang / kosong `409` "tujuan 1 aturan aktif atau 1 peta akun"; unit tak ada `404`; hitungan pemakaian di daftar benar | `PASS` |
| `F115` | Ubah 1.200 → 1.500 + tujuan baru CC-MMC-00004 500 (porsi 0,5357/0,2857/0,1786); 00004 tertahan `409`; ubah kedua "Keterangan diubah … CC-MMC-00004 500 → dihapus"; 00004 dikosongkan `200`; tujuan tak sah `409`; nonaktif → "sudah nonaktif" tanpa log → aktif; saat nonaktif unit tujuan tetap tertahan peta (`0 aturan aktif atau 1 peta`); rincian porsi 0,6522/0,3478; 4× `404` aturan tak ada | `PASS` |
| `F112b` | CC-MMC-00005 → Unit Penunjang, aturan sementara "jam layanan", kosongkan `409`, hapus `200` "… dihapus. Jurnal alokasi yang sudah dibuat tidak berubah.", `GET` `404`, kosongkan `200` | `PASS` |
| `F116` | Akun 5-2004 UJI Alokasi Biaya Keluar dan 5-2005 UJI Alokasi Biaya Masuk dibuat di bawah 5-2000; akun Pendapatan dan grup `409` (**pesan menyimpang**); sama `400`; Guid kosong `400`; badan hukum lain `409`; tak ada `404`; 5-1001 `409` "sudah dipakai jurnal atau aturan lain"; sebelum simpan `isConfigured = false`; simpan `200` "Keluar belum diatur → 5-2004 …; Masuk belum diatur → 5-2005 …"; ulang "tidak berubah"; `isConfigured = true`, `isLocked = false` | `PASS` (kode) |
| `F125` (seed) | Sebelum: `JB`, `JP`, `JT`, `JU`, `SA`; seed pertama `inserted = 1`, `skipped = 5`, "1 jenis jurnal berhasil diisi."; `JA` Jurnal Alokasi, prefix `JA`, `RequiresApproval`, `IsSystemType`, aktif; lima lama identik; seed kedua `inserted = 0`, `skipped = 6` | `PASS` |
| `F130a` | LOKET → `403` di 12 endpoint | `PASS` |
| `F130b` | Akses Role: modul `ACCOUNTING_COST_ALLOCATION`, controller `CostAllocation`, aksi `Read` dan `Update` | `PASS` |
| `F130c` | Peran penyetuju aset diberi sementara `CostAllocation : Read` (9 izin lama digabung → 10): 5 `GET` `200`, 7 endpoint `Update` `403` | `PASS` |
| `F130d` | Policy penyetuju dipulihkan persis cadangan (9 = 9); `GET` kembali `403` | `PASS` |
| `LOG` | Penilaian ulang: klasifikasi 00001 tercatat sekali walau dipanggil dua kali; nol entri nilai-sama; nol "Rp"; `RuleCreate`, `RuleUpdate` (1.200 → 1.500, baru 500, 500 → dihapus), `RuleStatus`, `RuleDelete`, `RevenueMapping` (3× "tanpa peta →", 1× "→ tanpa peta"), `Setting` (8 entri: 7 penolakan `Warning` + 1 simpan); penolakan seluruhnya `Warning` | `PASS` |

**Keadaan data DB dev sesudah uji (atas izin Rizki — dibiarkan sebagai contoh):** CC-MMC-00001 Unit Penunjang (sumber
aturan aktif); CC-MMC-00002 dan 00003 Pusat Laba; CC-MMC-00004 dan 00005 Belum diklasifikasi; peta 4-1000 → 00002
(diwarisi 4001, 4-1003, 4-1004) dan 4-1002 → 00003; satu aturan aktif CC-MMC-00001 "kg cucian" → 00002 1.500 / 00003
800; aturan CC-MMC-00005 terhapus (tandai hapus). **Permanen:** akun 5-2004 dan 5-2005, pengaturan akun alokasi PT
Metropolitan Medical Centre (5-2004 Keluar / 5-2005 Masuk, `isLocked = false`), jenis jurnal `JA`. Hak penyetuju
kembali seperti sebelum uji.

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Migration hanya tujuh `CreateTable`; snapshot tidak kehilangan maupun menambah entitas lain | `PASS` | Bagian 5 baris migration + snapshot |
| AC-2 | `GET /cost-centers`; ubah klasifikasi tercatat lama → baru; nilai sama tidak menulis | `PASS` | `F111`, `LOG` |
| AC-3 | `VAL-ALC-02`..`04` → kode dan pesan kontrak | `PASS` | `F111`, `F112`, `F113` |
| AC-4 | Peta langsung/efektif; `VAL-ALC-05`, `06` | `PASS` | `F113` |
| AC-5 | Aturan buat/ubah/status/hapus; porsi dan keabsahan; `VAL-ALC-07`..`12` | `PASS` — perilaku dan kode di putaran 1; pesan `VAL-ALC-09`..`11` dan status aktif kosong sesudah perbaikan | `F114`, `F115`, `F112b`; `04-uji-ulang-pesan.json` |
| AC-6 | Pengaturan akun `VAL-ALC-13`, `14`; `isLocked` `false` | `PASS` — `VAL-ALC-14`, jalur sukses, `isLocked` di putaran 1; pesan `VAL-ALC-13` sesudah perbaikan (`VAL-ALC-15` diuji di `003-03`) | `F116`; `04-uji-ulang-pesan.json` |
| AC-7 | Seed menambah tepat satu `JA`; `JU`..`JT` tidak berubah | `PASS` | `F125` |
| AC-8 | `403` tanpa hak; modul akses muncul di Akses Role | `PASS` untuk `Read`/`Update`; `Generate` muncul di `003-03` bersama `POST /runs` (delta bagian 4) | `F130a`..`d` |
| AC-9 | Satu baris `Program.cs`; nol `DbSet`; `MstCostCenter` tidak disunting | `PASS` | `git diff` (`Program.cs` +1; seeder +2/−1; `ApplicationDbContext.cs` dan `MstCostCenter.cs` tak berubah) |

**Definition of Done:** **terpenuhi** — AC-1..AC-9 `PASS` dengan bukti runtime; satu-satunya delta adalah aksi
`Generate` di AC-8 yang lahir bersama `POST /runs` di `003-03` (bagian 4). Status task ✅ (3 Desember 2026). Belum
di-commit; status UAT tidak diklaim (diuji tim terpisah).

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Jenis `JA` sudah ada di master, tetapi larangan jurnal manual/template berjenis `JA` (`VAL-ALC-28`) baru datang di `003-02` | Selama jeda, pengguna dengan hak jurnal dapat membuat jurnal manual berjenis `JA` | Rizki — kerjakan `003-02` sebelum layar dibuka untuk pengguna |
| Hak `CostAllocation` belum dipegang peran mana pun | Layar `FE-ACC-FIN-003-01` hanya terbuka untuk SuperAdmin sampai admin mencentang di Akses Role | Admin sistem (operasional) |
| Pembulatan porsi di rincian memakai 10 desimal | Tampilan saja; nominal `JA` dihitung di `003-03` | — |
| Komentar lama "lima jenis jurnal" basi | Kosmetik | — |

**Task berikutnya:** `FE-ACC-FIN-003-01` (urutan berpasangan; data contoh di bagian 5 siap dipakai uji layar).
