# Laporan Perubahan Backend — `BE-PBJ-020`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-020` |
| Judul | Pemeriksaan isian Jumlah dan Harga Perkiraan di server |
| Slice | Aturan isian Jumlah dan Harga Perkiraan pada rencana kebutuhan, koreksi Review Keuangan, PR, cek stok, dan rencana paket, roadmap backend revisi 6 |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task, grafik blok 6, gelombang 7, kartu `BE-PBJ-020` |
| Trace | `PBJ-DEC-154` (a)–(g) dan `PBJ-DEC-155` (a)–(c), keduanya approved 2026-12-17; `PBJ-AC-051`; laporan kesiapan `testing/readiness-report.md` bagian 12: gap G-C2, syarat K-C2 |
| Contract version | `PBJ-PP-VAL` 1.5 bagian 1.1; `PBJ-PP-API` 1.9 (tabel endpoint, bentuk 422, field `isDecimalAllowed`); `PBJ-PP-TEST` 1.8 `AT-PP-93`..`96`; `02-backend-architecture.md` dan `data/data-dictionary.md` amandemen 17 Desember 2026. Semuanya approved 2026-12-17 (`PBJ-DEC-155`). Task ini mewujudkan kontrak itu; kontrak tidak diubah. Delta as-is dicatat di bagian 7 |
| Dependency | `BE-PBJ-008` ✅, `BE-PBJ-011` ✅, `BE-PBJ-014` ✅ |
| Klasifikasi | `HEAVY` — skor 9: satu repository (0), berkas diperiksa lebih dari 20 (2), berkas kode diubah 10 (2), logika kompleks karena batas kapasitas dan pembulatan di ambang (2), memakai kontrak yang sudah disetujui (1), hanya query yang sudah ada ditambah satu kolom proyeksi (1), tanpa dampak otorisasi (0), workflow terbatas karena Ajukan kini memeriksa ulang baris (1) |
| Task mode | `CROSS-REPO` dengan backend sebagai target tulis. Frontend tidak dibaca ulang dan tidak disentuh; layar dikerjakan `FE-PBJ-014` |
| Target tulis | Sepuluh berkas kode di `Areas/Corporate/ProcurementManagement/` (bagian 3.2); laporan ini, roadmap, dan traceability `perencanaan-permintaan` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `bf738ffb` (branch `sukmagp`; perubahan belum di-commit, ditambah 10 dokumen blueprint dari `manage-module-blueprint` 17 Desember 2026 yang juga belum di-commit). Frontend `7d165f877` (branch `sukmagpV2`, bersih, tidak diubah) |
| Tanggal | 17–18 Desember 2026 |
| Status | ✅ Selesai — build oleh pengguna; uji API runtime 22/22 `PASS` dengan aktor non-SuperAdmin; fixture data lama `AT-PP-96` dibuat lewat API sebelum build baru; konfigurasi Wfl uji dan satuan barang uji dikembalikan. Data uji run 18 Desember 2026 dihapus lunak 18 Desember 2026 sesudah konfirmasi pengguna; fixture run `20261217153040` sengaja dipertahankan untuk `FE-PBJ-014` |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement`; Submodule `Planning` (rencana
kebutuhan, konsolidasi, rencana paket), `Request` (PR dan verifikasi), dan `Common` (aturan bersama); prefix `Prc` `ACTIVE`
di `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`; keberlakuan `NEW CODE` (seluruh berkas yang disentuh adalah kode
Pengadaan sendiri); tanpa entity dan tanpa migration, sehingga `QBE-MOD-002` tidak terpicu. QBE yang berlaku: `QBE-SVC-001`
(aturan dijalankan di service, bukan di controller), `QBE-API-001` (bentuk 422 tetap dari pemetaan exception yang sudah ada
di controller), `QBE-PERM-001` (`[AccessController]`, `[AccessAction]`, `[AccessPermission]` tidak berubah), `QBE-VAL-001`
(kode `PBJ-VAL` dan nomor baris dibawa exception area masing-masing), `QBE-DTO-001` (field baca-saja baru di DTO response),
`QBE-MOD-001` (aturan bersama di `Common`, pemakaiannya tetap di sub-modul pemilik). Aturan operasional dibaca dari suite
`quilvian-engineering-skills` 1.18.0 `rules/backend/`; repository backend tidak menyimpan `agents/rules/`.

---

## 1. Masalah yang diperbaiki

Sebelum task ini, server menerima hampir semua angka Jumlah dan Harga Perkiraan selama Jumlah lebih dari 0 dan Harga tidak
negatif. Akibatnya bagi pengguna:

- **Angka dibulatkan diam-diam.** Kolom Jumlah menyimpan 4 angka di belakang koma. Jumlah 0,12345 kg tersimpan 0,1235 kg tanpa
  pemberitahuan, sehingga angka di dokumen berbeda dengan yang diketik.
- **Pecahan untuk satuan utuh.** Hanya Simpan PR yang menolak 1,5 unit. Rencana kebutuhan, koreksi Keuangan, rencana paket,
  dan cek stok menerimanya, sehingga dokumen bisa berisi "1,5 unit MRI".
- **Harga bersen.** Harga Perkiraan Rp 12.500,50 diterima, padahal perkiraan harga ditulis dalam Rupiah penuh.
- **Galat 500 untuk angka raksasa.** Angka yang tidak muat di kolom database tidak ditolak dengan pesan yang dapat dibaca.
- **Ajukan tidak memeriksa ulang.** Ajukan rencana kebutuhan hanya memeriksa ada tidaknya baris, sehingga draf lama yang
  melanggar aturan bisa lolos ke approval.

**Contoh:** Bu Rina dari Instalasi Gizi mengetik kapas 0,12345 kg × Rp 85.000. Dulu tersimpan 0,1235 kg tanpa pesan. Sekarang
ia menerima 422 "Baris 3: jumlah paling banyak 4 angka di belakang koma." dan barisnya tidak tersimpan sampai ia
memperbaikinya. MRI 1 unit × Rp 25.000.000.000 tetap tersimpan persis, karena aturan ini hanya menjaga kapasitas kolom, bukan
batas bisnis per barang.

---

## 2. Proses bisnis

Siapa yang boleh menyimpan, mengajukan, mengoreksi, dan mencatat cek stok tidak berubah. Alur approval juga tidak berubah.
Yang berubah hanya pemeriksaan angka sebelum dokumen tersimpan atau diajukan.

1. Pengguna menyimpan atau mengajukan dokumen: rencana kebutuhan (termasuk revisi), koreksi Review Keuangan, PR, cek stok,
   atau rencana paket.
2. Server memeriksa baris satu per satu, dari baris 1. Aturan lama berjalan lebih dulu (barang aktif `005`, baris dikenal
   `044`), lalu aturan isian dengan urutan tetap:

   | Urutan | Kode | Yang diperiksa | Contoh ditolak | Pesan |
   | ---: | --- | --- | --- | --- |
   | 1 | `PBJ-VAL-002` | Jumlah lebih dari 0 | 0 unit | "Jumlah pada baris 2 harus lebih dari 0." |
   | 2 | `PBJ-VAL-003` | Satuan yang tidak boleh pecahan berisi pecahan | 1,5 UNIT | "Baris 1: satuan UNIT tidak boleh pecahan." |
   | 3 | `PBJ-VAL-013` | Jumlah paling banyak 4 angka di belakang koma | 0,12345 kg | "Baris 3: jumlah paling banyak 4 angka di belakang koma." |
   | 4 | `PBJ-VAL-004` | Harga tidak negatif | −1 | Pesan lama, tidak berubah |
   | 5 | `PBJ-VAL-014` | Harga dalam Rupiah penuh | Rp 12.500,50 | "Baris 2: harga perkiraan harus dalam Rupiah penuh, tanpa sen." |
   | 6 | `PBJ-VAL-015` | Jumlah muat kolom | 100.000.000.000.000 | "Baris 1: jumlah melebihi batas yang dapat disimpan (paling besar 99.999.999.999.999,9999)." |
   | 7 | `PBJ-VAL-015` | Harga muat kolom | Rp 10.000.000.000.000.000 | "Baris 1: harga perkiraan melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999)." |
   | 8 | `PBJ-VAL-015` | Nilai baris (Jumlah × Harga) muat kolom | 99.999.999.999.999 × Rp 9.999.999.999.999.999 | "Baris 1: nilai baris (jumlah × harga) melebihi batas yang dapat disimpan. Pecah menjadi beberapa baris atau dokumen." |

3. Sesudah semua baris lolos, server memeriksa total dokumen. Bila total tidak muat kolom, jawabannya 422 `PBJ-VAL-015` "Total
   dokumen melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999,99). Pecah menjadi beberapa dokumen."
   dengan `lineNo` `null`. **Contoh:** dua baris masing-masing Rp 6.000.000.000.000.000 berjumlah Rp 12.000.000.000.000.000,
   di atas kapasitas.
4. Server berhenti pada pelanggaran pertama. Dokumen, baris, dan `RowVersion` tidak berubah. Jawabannya 422 berisi `message`,
   `errors.code`, dan `errors.lineNo`.
5. Bila semua lolos, dokumen tersimpan dengan angka **persis** seperti dikirim. Nilai baris dihitung
   `Math.Round(Jumlah × Harga, 2, AwayFromZero)`; **contoh** 0,125 kg × Rp 85.000 = Rp 10.625,00.

**Cara menghitung nilai baris tanpa luapan.** Sebelum mengalikan, server memeriksa apakah Harga lebih besar dari batas nilai
dibagi Jumlah. Bila ya, baris langsung ditolak tanpa perkalian, sehingga perhitungan tidak pernah meluap menjadi galat 500.
Bila Jumlah atau Harga 0, nilai baris 0 tanpa pemeriksaan lanjutan. Banyaknya angka di belakang koma dihitung dengan sisa bagi
(`nilai % 0,0001 == 0`), tanpa pembulatan.

**Perbedaan per dokumen.**

| Dokumen | Aturan isian yang berlaku | Catatan |
| --- | --- | --- |
| Rencana kebutuhan: Simpan, revisi, Ajukan | `002`, `003`, `013`, `004`, `014`, `015` dan total | Ajukan kini memeriksa ulang baris tersimpan |
| Koreksi Review Keuangan | Sama | Total yang diperiksa adalah total rencana sesudah koreksi. `lineNo` = urutan baris pada rencana |
| PR: Simpan, Ajukan | Sama | `002` dan `003` saat Simpan kini mengisi `lineNo`. `004` dan `005` tetap tanpa `lineNo` (as-is) |
| Cek stok | `003`, `013`, kapasitas Jumlah `015` untuk Tersedia dan Dipenuhi | Aturan `020` (tidak negatif, Dipenuhi ≤ Tersedia dan ≤ Diminta) tetap |
| Rencana paket: Simpan, Ajukan | `003`, `013`, nilai baris dan total `015` | Tidak ada isian harga, jadi `014` tidak pernah muncul. Harga diambil dari baris rencana kebutuhan. `lineNo` saat Ajukan mengikuti urutan baris di layar detail |

**Jalur tidak normal.**

- **Data lama.** Baris yang tersimpan sebelum perubahan tetap tampil apa adanya. Revisi dari rencana `APPROVED` disalin apa
  adanya tanpa pemeriksaan. Baru saat disimpan atau diajukan lagi, baris lama yang melanggar ditolak, dan pengguna memperbaikinya
  (`PBJ-DEC-154` butir g).
- **Satuan barang diubah sesudah draf disimpan.** Bila Tim Pengadaan mengubah satuan barang dari KG ke UNIT, draf yang berisi
  0,5 barang itu ditolak `003` saat Ajukan. Draf tidak berubah dan tetap `DRAFT`.
- **Layar.** Response baris kini membawa `isDecimalAllowed` supaya layar dapat memeriksa satuan sebelum menyimpan. Pemakaiannya
  di layar adalah pekerjaan `FE-PBJ-014`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak: `PBJ-PP-VAL` 1.5 bagian 1.1, `PBJ-PP-API` 1.9, `PBJ-PP-TEST` 1.8 `AT-PP-93`..`98`, `02-backend-architecture.md` dan
  `data/data-dictionary.md` amandemen 17 Desember 2026, `00-interview-decisions.md` (`PBJ-DEC-154`, `155`), kartu roadmap.
- Controller (dibaca, tidak diubah): `Planning/Controllers/NeedPlansController.cs`, `PackagePlansController.cs`,
  `PlanConsolidationsController.cs`; `Request/Controllers/PurchaseRequestsController.cs`,
  `PurchaseRequestVerificationsController.cs` — pemetaan `ProcurementPlanningValidationException` dan
  `ProcurementRequestValidationException` ke `ApiResponse<object>.Fail(422, message, new { code, lineNo })` sudah ada.
- Exception area: `ProcurementPlanningValidationException`, `ProcurementRequestValidationException` (properti `Code`,
  `LineNo`).
- `Common/Services/ProcurementPeriodFilter.cs` (contoh kelas statis di `Common/Services`).
- Model `PrcNeedPlanLine`, `PrcPurchaseRequestLine`, `PrcPackagePlanLine`, `PrcPackagePlan` (presisi kolom),
  `HealthServices/MasterData/Models/MstMeasurement.cs` (`IsDecimalAllowed`), `MasterData/Services/ProcurementItemService.cs`
  (ubah satuan barang, untuk skenario uji Ajukan).
- Sepuluh berkas pada bagian 3.2.

### 3.2 Berkas yang berubah

Semua jalur relatif terhadap `Areas/Corporate/ProcurementManagement/`.

| Berkas | Perubahan |
| --- | --- |
| `Common/Services/ProcurementLineValueRules.cs` (**baru**, 139 baris) | Kelas statis berisi angka kapasitas (`MaxQuantity` 99.999.999.999.999,9999; `MaxUnitPrice` 9.999.999.999.999.999; `MaxAmount` 9.999.999.999.999.999,99), konstanta kode `003`, `013`, `014`, `015`, record `LineValueViolation(Code, Message, LineNo)`, dan method `CheckQuantity`, `CheckUnitPrice`, `CheckQuantityCapacity`, `CheckLineAmount` (keluaran nilai baris), `CheckDocumentTotal`. Kelas ini tidak melempar exception; tiap service mengubah pelanggaran menjadi exception areanya sendiri |
| `Planning/Services/ProcurementNeedPlanService.cs` | Simpan (`ValidateLinesAsync`): `CheckQuantity` sesudah `002`, `CheckUnitPrice` dan `CheckLineAmount` sesudah `004`, total dokumen di akhir; nilai baris memakai hasil `CheckLineAmount`. Koreksi Keuangan (`ValidateCorrections`): aturan yang sama per baris yang dikoreksi dan total rencana sesudah koreksi. Ajukan: `RecheckSavedLines` memeriksa ulang baris tersimpan sesudah `001`. Proyeksi baris mengisi `IsDecimalAllowed`. +50/−8 |
| `Planning/DTOs/NeedPlanDtos.cs` | `NeedPlanLineResponse.IsDecimalAllowed`. +3 |
| `Request/Services/ProcurementPurchaseRequestService.cs` | Simpan: `002` mengisi `lineNo`; pemeriksaan pecahan lama diganti `CheckQuantity` (pesan baru dan `lineNo`); `CheckUnitPrice`, `CheckLineAmount`, total dokumen. Ajukan (`ValidateSubmissionAsync`): aturan yang sama atas baris tersimpan memakai `LineNo` baris. Proyeksi detail mengisi `IsDecimalAllowed`. +24/−4 |
| `Request/DTOs/PurchaseRequestDtos.cs` | `PurchaseRequestLineResponse.IsDecimalAllowed`. +4 |
| `Request/Services/ProcurementPurchaseRequestVerificationService.cs` | Catat cek stok: membaca satuan barang tiap baris, lalu untuk Tersedia dan Dipenuhi menjalankan `CheckQuantity` dan `CheckQuantityCapacity`; aturan `020` tetap dengan pesan yang sama. +25/−7 |
| `Planning/Services/ProcurementPackagePlanService.cs` | Simpan dan Ajukan (`ValidateLinesAsync`): sesudah `050` alokasi ≤ 0, `CheckQuantity` dan `CheckLineAmount` (alokasi × harga baris rencana), lalu `050` kelebihan alokasi, lalu total dokumen. Ajukan mengurutkan baris seperti layar detail (kode barang, lalu nama unit) supaya `lineNo` sama dengan yang dilihat pengguna. Proyeksi detail mengisi `IsDecimalAllowed`. +22/−5 |
| `Planning/Services/ProcurementPlanQuotaService.cs` | Record `CurrentPlanLine` membawa `IsDecimalAllowed` dari satuan barang. +2 |
| `Planning/Services/ProcurementPlanConsolidationService.cs` | `PlanConsolidationRow.IsDecimalAllowed` diisi dari baris rencana. +1 |
| `Planning/DTOs/PackagePlanDtos.cs` | `PlanConsolidationRow.IsDecimalAllowed`, `PackagePlanLineResponse.IsDecimalAllowed`. +8 |

Jumlah: 1 berkas baru (139 baris) dan 9 berkas diubah, +139/−24. Tidak ada controller, model, configuration, migration,
seeder, atau registrasi DI yang berubah. Akhir baris tiap berkas dipertahankan seperti semula.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Sesuai `PBJ-PP-API` 1.9: endpoint simpan/ajukan rencana kebutuhan (termasuk revisi), koreksi Keuangan, PR, cek stok, dan rencana paket dapat menjawab 422 `PBJ-VAL-003`, `013`, `014`, `015` dengan `errors.lineNo`. Bunyi `003` berubah menjadi "Baris {n}: satuan {satuan} tidak boleh pecahan.". Field baca-saja baru `isDecimalAllowed` di `NeedPlanLineResponse`, `PurchaseRequestLineResponse`, `PackagePlanLineResponse`, `PlanConsolidationRow` (aditif). `StockCheckListItem` tidak berubah. Tanpa endpoint baru |
| Database | Tanpa entity, kolom, atau migration. Satu kolom proyeksi tambahan (`MstMeasurement.IsDecimalAllowed`) pada query yang sudah ada. Status migration dev dicatat di bagian 5 |
| Keamanan/Auth | `NOT APPLICABLE`. Izin, atribut akses, dan cakupan data tidak berubah. Pemeriksaan baru berjalan sesudah pemeriksaan hak yang sudah ada |

---

## 4. Dokumentasi endpoint

Hak akses setiap endpoint tidak berubah. Kolom "Aturan baru" merujuk kode di `PBJ-PP-VAL` 1.5.

#### Corporate / Procurement Management / Planning / Need Plan

Base URL: `api/v1/corporate/procurement-management/need-plans`

| Method | Path | Kegunaan | Hak akses | Aturan baru | Kode status sesudah task ini |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id}` | Detail rencana | `ProcurementNeedPlan : Read` | Baris membawa `isDecimalAllowed` | 200 |
| `POST` | `/` | Buat rencana versi 1 | `ProcurementNeedPlan : Create` | `003`, `013`, `014`, `015` | 200 (as-is); 422 |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED`, termasuk revisi | `ProcurementNeedPlan : Update` | Sama | 200; 422 |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementNeedPlan : Submit` | Pemeriksaan ulang baris tersimpan: `002`, `003`, `013`, `004`, `014`, `015` | 200; 422 |
| `POST` | `/{id}/finance-corrections` | Koreksi Keuangan | `ProcurementNeedPlan : FinanceCorrect` | `003`, `013`, `014`, `015`; total sesudah koreksi | 200; 422 |
| `POST` | `/{id}/revisions` | Buat versi baru | `ProcurementNeedPlan : Revise` | Tidak ada; baris disalin apa adanya | 200 (as-is) |

#### Corporate / Procurement Management / Request / Purchase Request

Base URL: `api/v1/corporate/procurement-management/purchase-requests`

| Method | Path | Kegunaan | Hak akses | Aturan baru | Kode status sesudah task ini |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id}` | Detail PR | `ProcurementRequest : Read` | Baris membawa `isDecimalAllowed` | 200 |
| `POST` | `/` | Buat PR draf | `ProcurementRequest : Create` | `013`, `014`, `015`; `002` dan `003` kini dengan `lineNo` | 200 (as-is); 422 |
| `PUT` | `/{id}` | Ubah PR `DRAFT`/`RETURNED` | `ProcurementRequest : Update` | Sama | 200; 422 |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementRequest : Submit` | Pemeriksaan ulang baris tersimpan: `003`, `013`, `014`, `015` | 200; 422 |

#### Corporate / Procurement Management / Request / Verification

Base URL: `api/v1/corporate/procurement-management/purchase-request-verifications`

| Method | Path | Kegunaan | Hak akses | Aturan baru | Kode status sesudah task ini |
| --- | --- | --- | --- | --- | --- |
| `PUT` | `/{id}/stock-checks` | Catat cek stok per baris | `ProcurementRequestVerification : Verify` | `003`, `013`, kapasitas Jumlah `015` untuk Tersedia dan Dipenuhi; `020` tetap | 200; 422 |

#### Corporate / Procurement Management / Planning / Package Plan

Base URL: `api/v1/corporate/procurement-management/package-plans`

| Method | Path | Kegunaan | Hak akses | Aturan baru | Kode status sesudah task ini |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id}` | Detail rencana paket | `ProcurementPackagePlan : Read` | Baris membawa `isDecimalAllowed` | 200 |
| `POST` | `/` | Buat dari baris konsolidasi | `ProcurementPackagePlan : Create` | `003`, `013`, nilai baris dan total `015`; `050`, `051` tetap | 200; 422 |
| `PUT` | `/{id}` | Ubah `DRAFT`/`RETURNED` | `ProcurementPackagePlan : Update` | Sama | 200; 422 |
| `POST` | `/{id}/submit` | Ajukan | `ProcurementPackagePlan : Submit` | Sama, atas baris tersimpan, `lineNo` urutan layar detail | 200; 422 |

#### Corporate / Procurement Management / Planning / Consolidation

Base URL: `api/v1/corporate/procurement-management/plan-consolidations`

| Method | Path | Kegunaan | Hak akses | Aturan baru | Kode status sesudah task ini |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Baris konsolidasi per barang | `ProcurementPackagePlan : Read` | Baris membawa `isDecimalAllowed` | 200 |

Contoh jawaban penolakan (tertangkap pada uji `AT-PP-94` kasus b):

```json
{
  "success": false,
  "statusCode": 422,
  "message": "Baris 3: jumlah paling banyak 4 angka di belakang koma.",
  "data": null,
  "errors": { "code": "PBJ-VAL-013", "lineNo": 3 }
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Diagnostik editor VS Code atas sepuluh berkas | Tidak ada galat kompilasi C#; hanya petunjuk dan peringatan Sonar (lihat bagian 7). Bukan bukti kompilasi | Informasi | `getDiagnostics` sesi |
| Review diff dan cakupan | `git status` hanya memuat 9 berkas kode diubah, 1 berkas baru, dan 10 dokumen blueprint yang sudah ada sebelum task. Tanpa perubahan `Migrations/`, model, controller, atau seeder | `PASS` | `git status --short`, `git diff --stat` |
| `dotnet build` | Dijalankan pengguna 18 Desember 2026; keluaran perintah tidak dibagikan. DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` bercap 18 Desember 2026 10.03, sesudah perubahan source terakhir (17 Desember 2026 15.36). Server dijalankan pengguna dengan `dotnet run --no-build` di port 7184. Uji `T-00` membuktikan server memuat kode baru | `PASS` (oleh pengguna) | Laporan pengguna; cap waktu DLL; `T-00` |
| Fixture data lama `be020_fx.py`, run `20261217153040` | Dibuat lewat API pada build **lama**, sebelum kode baru dibangun. Penjaga skrip memastikan tidak ada perubahan source pada saat itu. 7/7 pemeriksaan fixture; dua di antaranya (`F-01`, `F-03`) dinilai ulang `PASS` karena `POST` menjawab 200, bukan 201 (as-is) | `PASS` | `be020.fixture.json` |
| Uji API `be020_rt.py`, run `20261218101020` | **18/18 `PASS`**, rincian 5.1 | `PASS` | `be020.results.json` |
| Uji API tambahan `be020_rt2.py`, run `20261218101549` | **2/2 `PASS`**: `PUT package-plans/{id}` dan `PBJ-VAL-051`, rincian 5.1 | `PASS` | `be020.results2.json` |
| Uji API tambahan `be020_rt3.py`, run `20261218101907` | **2/2 `PASS`**: Ajukan PR dan Ajukan rencana paket memeriksa ulang baris tersimpan, rincian 5.1 | `PASS` | `be020.results3.json` |
| Pengembalian Wfl | Sesudah run: definisi `PBJ-RKB` dan `PBJ-RPK` kembali `IsActive` false, status `Draft`; langkah `PBJ-RKB-03` kembali nonaktif seperti semula; 0 matriks aktif (matriks uji dihapus, atau dinonaktifkan bila sudah dipakai instance) | `PASS` | `SELECT` sesudah uji (`wflAfterRevert`) |
| Pengembalian satuan barang uji | Satuan `KTL-000222` (barang uji K1) diubah KG ke UNIT lewat API katalog untuk `be020_rt3.py`, lalu dikembalikan ke KG (200, diperiksa lewat `GET`) | `PASS` | `be020.results3.json` (`itemRestore`) |
| Pemeriksaan migration dan snapshot EF (baca saja) | Task ini tidak menambah migration. Di dev, `__EFMigrationsHistory` memuat 473 baris dan repository memuat 471 berkas migration. Lima migration HR `20261109*` (`AddBenefitGradeEligibility…`, `AddBenefitInsuranceEnrollment…`, `AddBenefitCobClaims…`, `AddHrServiceManagement…`, `AddCredentialingAndClinicalPrivilege…`) ada di repository tetapi belum tercatat di riwayat dev. Migration CRM `20261216031855_AddCrmFoundationComplaintSurvey` sudah diterapkan. Tabel `MstWorkflowCategory` belum ada (M-2) | `EXISTING / ENVIRONMENT ISSUE` (modul lain) | `SELECT` 18 Desember 2026 |
| Pembersihan data uji run 18 Desember | Dijalankan 18 Desember 2026 sesudah konfirmasi pengguna: `cleanup_be020_run18.py` dry run, apply, dry run ulang 0 baris. Hapus lunak: 3 rencana kebutuhan (A2025 draf, `RKB-000042`, `RKB-000043`) dan 7 barisnya; 3 PR (`PR-000116`, `PR-000117`, P5) dan 7 barisnya; 2 rencana paket (`RPK-000003`, satu draf) dan 4 barisnya; barang `KTL-000223`..`225`; unit C beserta jabatan, pegawai, 2 penempatan, dan 6 policy (kode unit diberi akhiran `-DEL-20261218101020`); akun `reqC` dinonaktifkan dan dikunci. Komitmen pagu dan lampiran: 0. Diperiksa lewat `SELECT`: 0 data run 18 yang hidup; fixture tetap hidup (3 rencana, PR1, PR2, 7 akun aktif). Instance Wfl, riwayat dokumen, dan matriks uji nonaktif dibiarkan sebagai jejak. Satu tugas approval `PBJ-RPK-01` milik `RPK-000003` tertinggal terbuka di inbox akun uji `dir`: pengembaliannya lewat inbox ditolak 403 karena jabatan `dir` hanya memegang `ApprovalInbox : Read, Approve` | `PASS`, dengan satu jejak tugas terbuka | `cleanup_be020_run18.dry.log`, `cleanup_be020_run18.apply.log`, `cleanup_be020_run18.dry2.log` (scratchpad sesi) |
| Pembersihan fixture run `20261217153040` | Belum dijalankan; dipakai `FE-PBJ-014` (`NP2028`, `PR2`, akun uji, barang `KTL-000220`..`222`) | `NOT RUN` | — |

Uji manual: `NOT APPLICABLE` (task backend tanpa layar; layar diuji `FE-PBJ-014` lewat `AT-PP-97`/`98`).

**Tidak dijalankan:** uji unit otomatis (repository backend tidak memakai proyek test, sesuai pola Bank Darah); `dotnet ef`
tidak relevan karena model tidak berubah, dan memang dilarang untuk agent.

**Lingkungan uji.** Basis data `QuilvianNewDevSukma`; SQL dari agent hanya `SELECT`. Semua aktor non-SuperAdmin, dibuat lewat
API di unit `TEST-PBJ BE020 Unit A/B/K/P/D` (fixture) dan `Unit C` (run): pengusul `reqA` dan `reqC`, kepala unit `headA`,
Keuangan `fin`, direktur `dir`, verifikator `ver`, Tim Pengadaan `pkg`, dan `noAcc`. Setiap akun mengganti sandi awal lebih
dulu lewat `POST /api/v1/auth/initial-password` karena `InitialPasswordMiddleware` (M-1). SuperAdmin hanya dipakai untuk
menyiapkan unit, barang uji, satuan barang uji, dan konfigurasi approval uji. Approval uji memakai matriks `SpecificUser`
fallback bertanda "bukan nilai SOP" yang dicabut di akhir run. Server dijalankan pengguna dengan
`Seeders__ContinueOnFailure=true` supaya `WorkflowCategorySeeder` yang gagal (M-2) tidak menghentikan startup.

### 5.1 Rincian uji API

| ID | Skenario | Hasil |
| --- | --- | --- |
| `T-00` | Server memuat build baru | Baris rencana dan PR memuat `isDecimalAllowed` (UNIT false, KG true) |
| `AT-PP-96a` | Data lama dibuka lewat `GET` (rencana `RKB-000040` `APPROVED` berisi 1,5 UNIT dan Rp 12.500,50 per KG; PR draf berisi Rp 12.500,50) | Tampil apa adanya: 1,5 dan Rp 12.500,50 |
| `AT-PP-96b` | Buat revisi dari rencana `APPROVED` berisi data lama | 200 (as-is, kontrak menulis 201); baris disalin persis: 2,5000/12.500,50/31.251,25; 2,0000/300.000,00/600.000,00; 1,5000/1.000.000,00/1.500.000,00 |
| `AT-PP-96c` | `PUT` revisi tanpa memperbaiki baris lama | 422 `PBJ-VAL-003` baris 1 "Baris 1: satuan UNIT tidak boleh pecahan."; sesudah baris 1 diperbaiki, 422 `PBJ-VAL-014` baris 3. DB dan `RowVersion` tidak berubah |
| `AT-PP-96c2` | Ajukan revisi tanpa menyimpan ulang | 422 `PBJ-VAL-003` baris 1; tetap `DRAFT` |
| `AT-PP-96d` | Ajukan PR draf lama tanpa menyimpan ulang | 422 `PBJ-VAL-014` baris 1; tetap `DRAFT`, baris tidak berubah |
| `AT-PP-96e` | Perbaiki baris lama lalu Simpan dan Ajukan | Rencana 200/200 lalu `APPROVED`; PR 200/200 `SUBMITTED`; baris lain tidak diubah server |
| `AT-PP-93` | Simpan MRI 1 unit × Rp 25.000.000.000, sarung tangan 100.000 pasang × Rp 2.000, kapas 0,125 kg × Rp 85.000, lalu Ajukan | 200/200. Tersimpan persis: 1,0000/25.000.000.000,00/25.000.000.000,00; 100000,0000/2.000,00/200.000.000,00; 0,1250/85.000,00/10.625,00. Total 25.200.010.625,00; `PENDING_APPROVAL` |
| `AT-PP-94` | `PUT need-plans/{id}` kasus (a)–(g) | (a) `003` baris 1; (b) `013` baris 3; (c) `014` baris 2; (d) `015` pesan Jumlah; (e) `015` pesan Harga; (f) `015` pesan nilai baris; (g) `015` pesan total, `lineNo` `null`. Semua pesan sama persis dengan kontrak. Tidak ada 500. DB dan `RowVersion` tidak berubah |
| `AT-PP-95-PR` | Simpan PR kasus (a)(b)(c)(f)(g) dan `002`; `POST` dengan pelanggaran | `002` kini `lineNo` 2; (a) `003` baris 1; (b) `013` baris 3; (c) `014` baris 2; (f), (g) `015`. `POST` 422 `003` baris 1 dan tidak membuat PR (jumlah PR 3 → 3). DB tidak berubah |
| `AT-PP-95-STOK` | Cek stok: Dipenuhi 1,5 unit; Tersedia 0,12345 kg; Tersedia di atas kapasitas; Dipenuhi > Tersedia; Dipenuhi negatif | `003` baris 1; `013` baris 2; `015` pesan Jumlah baris 1; `020` ×2 dengan pesan lama. DB tidak berubah; isian sah 200 |
| `API-1.9-STOK-LIST` | Daftar Hasil Cek Stok | `StockCheckListItem` tidak memuat `isDecimalAllowed` (4 baris) |
| `AT-PP-95-KEU` | Koreksi Keuangan kasus (a)(b)(c)(f)(g), `047`, `048` | Urutan baris rencana K1=1, MRI=2, sarung tangan=3. (a) `003` baris 2; (b) `013` baris 1; (c) `014` baris 3; (f) `015` baris 2; (g) `015` total; `047`, `048` tetap. DB tidak berubah; koreksi sah 200, total 25.200.021.250,00 |
| `REG-WFL-M3` | Alur persetujuan `PBJ-RKB` tiga langkah sesudah merge Wfl (M-3) | Rencana `APPROVED`, instance Wfl `Completed` |
| `API-1.9-KONS` | Baris konsolidasi | `isDecimalAllowed`: MRI false, kapas true |
| `AT-PP-95-PAKET` | Simpan rencana paket: alokasi 1,5 unit; 0,12345 kg; nilai baris dan total di atas kapasitas; alokasi 0; kelebihan alokasi | `003` baris 1; `013` baris 2; `015` nilai baris; `015` total; `050` ×2 dengan pesan lama; tidak pernah `014`; tidak ada rencana paket terbuat |
| `AT-PP-95-PAKET-OK` | Rencana paket sah (1 unit + 0,125 kg) | Simpan 200, baris membawa `isDecimalAllowed`, nilai Rp 25.000.010.625; Ajukan 200, `PENDING_APPROVAL` |
| `REG-LAMA` | Aturan lama pada PR dan rencana kebutuhan | `005` barang nonaktif 422 (tanpa `lineNo`, as-is); `044` baris tak dikenal 422 baris 1; PR sah Simpan 200 dan Ajukan 200 |
| `REG-PAKET-PUT` | `PUT` rencana paket `DRAFT` | Ubah sah 200 (20 pasang + 0,125 kg, nilai Rp 50.625); alokasi 1,5 pasang lewat `PUT` 422 `003` baris 1 "Baris 1: satuan PASANG tidak boleh pecahan."; DB tidak berubah |
| `REG-051` | Rencana paket berkepala jenis Aset dengan baris barang persediaan | 422 `PBJ-VAL-051` baris 1 "Semua baris paket harus berjenis Aset."; tidak ada rencana paket terbuat |
| `AT-PP-95-AJUKAN-PAKET` | Rencana paket `DRAFT` berisi kapas 0,125, lalu satuan barang kapas diubah ke UNIT, lalu Ajukan | 422 `003` baris 1 (urutan layar detail; `GET` sudah menunjukkan `isDecimalAllowed` false); tetap `DRAFT`, tanpa instance Wfl; DB tidak berubah |
| `AT-PP-95-AJUKAN-PR` | PR `DRAFT` berisi MRI 1 unit dan kapas 0,5, lalu satuan kapas diubah ke UNIT, lalu Ajukan | 422 `003` baris 2; tetap `DRAFT`, tanpa instance Wfl; DB tidak berubah |

Setiap penolakan diperiksa dengan `SELECT` sebelum dan sesudahnya atas kepala dokumen (`RowVersion`, total, status) dan
barisnya; seluruh penolakan menunjukkan data tidak berubah.

**Data uji yang masih ada:** fixture run `20261217153040` (lima unit, tujuh jabatan dan akun, barang `KTL-000220`..`222`,
rencana `RKB-000040` beserta revisinya, `RKB-000041` (`NP2028`), PR1, PR2, policy Akses Role jabatan uji), dipertahankan untuk
`FE-PBJ-014`; matriks uji yang sudah dinonaktifkan. Data run 18 Desember sudah dihapus lunak (bagian 5).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PP-93` seluruhnya: nilai tersimpan persis, tanpa pembulatan | Terpenuhi | `AT-PP-93`. Simpan menjawab 200, bukan 201 (as-is, bagian 7) |
| (2) `AT-PP-94` (a)–(g): kode dan `lineNo` sesuai, tidak ada jawaban 500, dan baris serta `RowVersion` di DB tidak berubah | Terpenuhi | `AT-PP-94` |
| (3) `AT-PP-95`: aturan yang sama pada Simpan/Ajukan PR, koreksi Keuangan, Simpan/Ajukan rencana paket, dan cek stok; `PBJ-VAL-014` tidak pernah muncul di rencana paket; galat `002`/`003` saat Simpan PR mengisi `lineNo` | Terpenuhi | Simpan PR: `AT-PP-95-PR`. Ajukan PR: `AT-PP-96d` (`014`), `AT-PP-95-AJUKAN-PR` (`003`). Koreksi Keuangan: `AT-PP-95-KEU`. Simpan rencana paket: `AT-PP-95-PAKET`, `REG-PAKET-PUT`. Ajukan rencana paket: `AT-PP-95-AJUKAN-PAKET`. Cek stok: `AT-PP-95-STOK`. Kasus `013` dan `015` pada **Ajukan** PR tidak dapat terjadi, karena nilai yang sudah tersimpan selalu muat kolom (Jumlah numeric(18,4), Harga dan nilai numeric(18,2)); pemeriksaannya tetap ada di source |
| (4) `AT-PP-96`: data lama tampil apa adanya; revisi dibuat tanpa pemeriksaan; Simpan atau Ajukan tanpa perbaikan ditolak | Terpenuhi | Fixture dibuat lewat API pada build lama (bukan `NOT FEASIBLE`). `AT-PP-96a`..`96e`, termasuk `96c2` untuk Ajukan rencana kebutuhan |
| (5) `GET` keempat response membawa `isDecimalAllowed` yang sama dengan `MstMeasurement.IsDecimalAllowed` satuan barangnya | Terpenuhi | `T-00` (rencana kebutuhan, PR), `AT-PP-95-PAKET-OK` dan `REG-PAKET-PUT` (rencana paket), `API-1.9-KONS` (konsolidasi): UNIT dan PASANG false, KG true. `API-1.9-STOK-LIST`: `StockCheckListItem` tidak membawanya |
| (6) Regresi: satu skenario berhasil per endpoint di tabel `PBJ-PP-API` 1.9, dan aturan lama (`005`, `020`, `044`, `047`, `048`, `050`, `051`) tetap menjawab seperti sebelumnya | Terpenuhi | Berhasil per endpoint: `POST need-plans` dan Ajukan (`AT-PP-93`); `PUT need-plans` (`AT-PP-96e`); koreksi Keuangan (`AT-PP-95-KEU`); revisi (`AT-PP-96b`); `POST`/`PUT`/Ajukan PR (`REG-LAMA`, `AT-PP-96e`); cek stok (`AT-PP-95-STOK`); `POST` dan Ajukan rencana paket (`AT-PP-95-PAKET-OK`); `PUT` rencana paket (`REG-PAKET-PUT`). Aturan lama: `005`, `044` (`REG-LAMA`); `020` (`AT-PP-95-STOK`); `047`, `048` (`AT-PP-95-KEU`); `050` (`AT-PP-95-PAKET`); `051` (`REG-051`). Satu alur Wfl ikut regresi (`REG-WFL-M3`) |
| DoD: laporan, tanda roadmap, traceability | Terpenuhi | Laporan ini; `backend-roadmap.md` (judul kartu, baris Status, grafik blok 6, tabel gelombang, tabel task) dan `requirement-traceability.md` ditandai ✅ |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Delta as-is terhadap kontrak | (a) `POST need-plans`, `POST purchase-requests`, dan `POST need-plans/{id}/revisions` menjawab **200**, bukan 201 seperti tertulis di `AT-PP-93` dan `AT-PP-96`. Ini perilaku lama controller, sudah tercatat sebagai as-is di `contracts/api-contract.md` baris 53, dan tidak diubah task ini. (b) `02-backend-architecture.md` amandemen 17 Desember dan kartu roadmap menyebut service PR di `Common/Services/`; source sebenarnya di `Request/Services/`, dan perubahan dibuat di sana. (c) Ajukan rencana paket kini mengurutkan baris seperti layar detail (kode barang, lalu nama unit) supaya `lineNo` cocok dengan yang dilihat pengguna; tambahan kecil di luar daftar kontrak, tanpa perubahan perilaku lain. (d) Galat `004` dan `005` pada PR tetap tanpa `lineNo`; kontrak hanya mensyaratkan `lineNo` untuk `002` dan `003` |
| Peringatan | Sonar S1192 di `ProcurementPurchaseRequestVerificationService.cs`: literal `"PBJ-VAL-020"` kini muncul empat kali. Tidak diperbaiki karena di luar aturan task dan tidak memengaruhi perilaku |
| Temuan sesudah merge integrasi | M-1: `InitialPasswordMiddleware` menolak 403 `PASSWORD_CHANGE_REQUIRED` sampai sandi awal diganti; semua aktor uji mengganti sandi lewat API. M-2: `MstWorkflowCategory` tanpa migration dan tabelnya belum ada di dev; `WorkflowCategorySeeder` menghentikan startup kecuali `Seeders__ContinueOnFailure=true` (tidak berlaku di Production). Tabel itu hanya dipakai `WorkflowDefinitionController` (`filters/metadata`, validasi `POST`/`PUT`); `PATCH` status dan jalur approval Pengadaan tidak memakainya. M-3: satu alur approval Pengadaan diuji ulang dan lulus (`REG-WFL-M3`). M-4: migration CRM `20261216031855` kini sudah diterapkan di dev, jadi catatan "tertunda" di manifest sudah usang. Lima migration HR `20261109*` belum tercatat di riwayat dev (modul lain) |
| Masalah yang diketahui | Draf yang tersimpan sebelum perubahan dapat tertahan saat Ajukan sampai barisnya diperbaiki. Ini perilaku yang disahkan `PBJ-DEC-154` butir (g). Perubahan satuan barang di katalog juga dapat menahan draf yang sudah tersimpan (terbukti `AT-PP-95-AJUKAN-*`) |
| Risiko tersisa | Layar belum memakai `isDecimalAllowed` dan belum memeriksa aturan sebelum Simpan, sehingga sampai `FE-PBJ-014` selesai pengguna baru melihat pelanggaran dari jawaban server, satu baris per percobaan. Batas lama di layar dari commit `f4402a80b` masih berlaku sampai `FE-PBJ-014` mencabutnya. Klien lain yang membandingkan bunyi pesan `003` lama akan melihat bunyi baru; klien yang memakai `errors.code` tidak terdampak |
| Perubahan sampingan | `NONE` |
| Interupsi | Server belum menyala saat fixture pertama; pengguna menyalakannya. `dotnet run --no-build` gagal karena M-2 dan berhasil dengan `Seeders__ContinueOnFailure=true`. Penjaga fixture salah mendeteksi perubahan source karena `strip()` memotong spasi awal baris `git status`; diperbaiki menjadi `rstrip()` sebelum ada data yang dibuat. Pemeriksaan fixture yang mengharapkan 201 dinilai ulang karena server menjawab 200 as-is |
| Status Git | Kode (9 berkas diubah, 1 berkas baru), laporan ini, roadmap, dan traceability belum di-commit, bersama 10 dokumen blueprint 17 Desember yang sudah ada sebelumnya. Commit dilakukan pengguna |
| Pembersihan data uji | Run 18 Desember selesai 18 Desember 2026 (bagian 5). Jejak yang tertinggal: tugas approval `PBJ-RPK-01` untuk `RPK-000003` (sudah dihapus lunak) masih terbuka di inbox akun uji `dir`, dan bisa terlihat saat `FE-PBJ-014` memakai akun itu. Tugas itu ikut hilang dari pemakaian ketika akun `dir` dinonaktifkan pada pembersihan fixture |
| Langkah berikutnya | (1) Pembersihan fixture run `20261217153040` sesudah `FE-PBJ-014`, dengan konfirmasi terpisah. (2) `FE-PBJ-014` (enam isian; cabut batas `f4402a80b`; `AT-PP-97`, `98`). (3) `verify-module-readiness` untuk menutup G-C2/K-C2 sesudah `FE-PBJ-014`. (4) Penyegaran manifest lewat `manage-module-blueprint` untuk M-4 |
