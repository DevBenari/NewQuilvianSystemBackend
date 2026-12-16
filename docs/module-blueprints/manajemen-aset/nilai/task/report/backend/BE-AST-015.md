# Laporan Perubahan Backend — `BE-AST-015`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-015` |
| Judul | Parameter, kebijakan, buku nilai, penulis kotak keluar |
| Slice | `NLI-S1` Tabel dasar, parameter, buku nilai, kotak keluar (gelombang `MVP-0`) |
| Roadmap | `docs/module-blueprints/manajemen-aset/nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-015` |
| Trace | `CAP-EXT-02`, `CAP-EXT-04`; `AST-DEC-027`, `040`; `AST-DES-032`, `033`; `contracts/api-contract.md` 2.1–2.2; `testing/acceptance-test-matrix.md` `AT-NLI-07`, `08`, `13`, `33`, `34` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`). Kepala berkas `contracts/api-contract.md` masih menulis `draft`; selisih ini dicatat, tidak diubah |
| Dependency | `BE-AST-014` ✅ 2026-11-16; `BE-AST-005` ✅ 2026-11-16 (`AssetEntityResolver`, `AssetManagementException`, `AddAssetManagement()`) |
| Klasifikasi | `MEDIUM` — satu repository, 9 berkas `.cs`, 6 endpoint baru, kolom rupiah sensitif, tanpa migration |
| Task mode | `BACKEND` — perintah Rizki (pemilik modul) "lanjutkan BE-AST-015", 2026-11-16 |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{DTOs,Services,Controllers}/`; `Areas/Corporate/AssetManagement/AssetManagementServiceCollectionExtensions.cs`; laporan ini; baris status roadmap `nilai` (backend, frontend) dan `register` (backend), `requirement-traceability.md` sub-modul `nilai` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Kode: `9f8c73dfee78589a0586f43c4283dcee11b3df72` (branch `rizkiG`, commit Rizki, **belum di-push**; `rizkiG` 3 commit di depan `origin/rizkiG`). Laporan dan tanda status ini belum di-commit |
| Mesin | PC kantor |
| Tanggal | 2026-11-16 |
| Status | ✅ Selesai 16 Desember 2026 — kelima acceptance criteria terpetakan ke source dan teruji runtime. Kriteria 1 (35/35, 16 Nov); kriteria 3 dan 4 lewat `BE-AST-007` (16 Nov). Sisanya diuji bersama `BE-AST-027` pada 16 Des: kriteria 2 (`AT-NLI-07`), kriteria 3 bagian saldo awal (`AT-NLI-08`), kriteria 5 (`AT-NLI-33`), dan 403. Pengecualian: cabang `Pending` kriteria 4 tidak diuji runtime, karena penyalaan kode kejadian ditahan `GATE-AST-ACC` dan dibuktikan di `BE-AST-032`. Uji itu menemukan cacat pada kode task ini (estimasi saldo awal), yang diperbaiki di `BE-AST-027` (bagian 8) |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area | `Corporate` |
| Module | `AssetManagement` (Manajemen Aset & Inventaris) |
| Submodule | `Valuation` (Nilai Aset) |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset` / `Ast` / `ACTIVE` (baris registry `BE-AST-001`) |
| Keberlakuan | `NEW CODE` (8 berkas baru); `TOUCHED LEGACY` hanya `AssetManagementServiceCollectionExtensions.cs` (+7 baris aditif, milik modul ini sendiri sejak `BE-AST-005`) |
| QBE ID yang berlaku | `QBE-SVC-001..003`, `QBE-API-001..003`, `QBE-PERM-001..003`, `QBE-DTO-001..003`, `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001..003`. Tidak berlaku: `QBE-ENT-*`/`QBE-CFG-001` (tanpa entity/configuration baru), `QBE-CODE-001..003` (tanpa alokator nomor), `QBE-NAM-003`/`QBE-DB-001/002` (bukan legacy migration) |
| Governance terbaca | `AGENTS.md` backend, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, `tooling/qbe/README.md`; tidak berubah sejak `BE-AST-014` |

### Pemeriksaan snapshot

Task dilanjutkan dari kondisi terverifikasi: `9f8c73df` memuat seluruh kode, dan working tree bersih sebelum laporan
ini ditulis. Rizki menjalankan build pada 2026-11-16, menghasilkan DLL 14:45:33 WIB (sesudah commit 14:39:30 WIB).
Rizki juga menjalankan aplikasi; prosesnya mulai 14:48:16 WIB dan mendengar di 7184/5107. Jadi runtime yang diuji
memakai kode `9f8c73df`. Tidak ada penyuntingan source pada sesi lanjutan ini.

---

## 1. Masalah yang diperbaiki

Sesudah `BE-AST-014` dan migration `BE-AST-004`, kelima tabel dasar nilai sudah ada di database dev. Tetapi belum
ada jalan untuk mengisinya. Kepala Akuntansi belum bisa menetapkan batas kapitalisasi dan batas persetujuan Direktur.
Umur ekonomis per kelompok juga belum bisa ditetapkan. Service register `BE-AST-007` belum punya tempat untuk
membuat buku nilai saat aset disetujui, dan kejadian hibah belum bisa diantrekan ke Akuntansi.

Contoh: monitor pasien Rp45.000.000 milik RS yang disetujui hari ini harus dicek terhadap batas kapitalisasi
badan hukum yang berlaku bulan ini. Bila lolos, monitor mendapat buku dengan umur dan residu dari kebijakan
kelompok Alat Kedokteran. Penyusutannya mulai bulan sesudah monitor siap dipakai. Bila monitor itu hibah, satu
kejadian `AST-PEROLEHAN-HIBAH` ditulis ke kotak keluar dan tertahan (`Held`) sampai kodenya dinyalakan.

---

## 2. Proses bisnis

| Unsur | Isi |
|---|---|
| Tujuan | Parameter nilai dan kebijakan penyusutan dapat ditetapkan. Buku nilai, saldo awal, dan kejadian akuntansi siap dipanggil register |
| Pelaku | Kepala Akuntansi lewat API 2.1–2.2. Service register (`BE-AST-007`, `BE-AST-012`) dan penyusutan (`BE-AST-027`) memanggil `AssetBookService` dan `AssetAccountingEventService` |
| Pemicu | Penetapan parameter/kebijakan dari layar `FE-AST-011`; persetujuan aset atau penerapan impor |
| Hasil akhir | 6 endpoint, 4 service, 1 class aturan, dan DTO terdaftar lewat `AddAssetManagement()` |

Aturan yang dijaga service:

1. **Parameter dan kebijakan pertama boleh berlaku bulan berjalan. Baris berikutnya hanya bulan depan**
   (`AST-DES-032`). Contoh: badan hukum RS belum punya parameter pada November 2026. Penetapan pertama berlaku
   1 Nov 2026. Penetapan kedua untuk November ditolak `AST-VAL-NLI-002` "Parameter baru berlaku mulai Desember
   2026". Penetapan untuk Desember diterima.
2. **Satu baris per bulan berlaku.** Penetapan Desember kedua ditolak `409 AST-VAL-NLI-003`. Penolakan ini datang
   dari pemeriksaan awal, dan dari pelanggaran index unik bila dua permintaan berbarengan.
3. **Batas rupiah ≥ 0, paling banyak dua desimal** (`AST-VAL-NLI-001`). **Umur 1–600 bulan, residu 0–100%**
   (`AST-VAL-NLI-004`). **Kelompok yang kategorinya tidak disusutkan** (mis. Tanah `TNH`) tidak boleh diberi
   kebijakan (`AST-VAL-NLI-005`).
4. **Kebijakan berlaku ke depan bagi aset tanpa estimasi sendiri** (`AST-DES-033`). `ResolveEstimateAsync`
   memakai kebijakan kelompok yang berlaku pada periode yang dihitung, kecuali buku punya `HasEstimateOverride`.
   Contoh `AT-NLI-07`: laptop 48 bulan, kebijakan menjadi 60 bulan mulai Juli. Juni tetap 48, dan Juli dihitung
   dari sisa.
5. **Buku nilai** (`AST-RULE-001`). Aset dikapitalisasi bila harga ≥ batas kapitalisasi yang berlaku saat disetujui
   **dan** jenis kepemilikannya dapat dikapitalisasi. Aset disusutkan bila dikapitalisasi dan kategorinya
   disusutkan. Penyusutan mulai bulan sesudah tanggal siap pakai. Satu entri `Perolehan` ditulis ke riwayat nilai.
6. **Saldo awal impor.** Bulan yang sudah disusutkan dihitung dari awal penyusutan sampai bulan cutover. Akumulasi
   ditolak bila negatif atau melebihi biaya dikurangi residu (`AST-VAL-REG-064`). Umur yang sudah habis tetapi nilai
   buku masih di atas residu juga ditolak (`AST-VAL-NLI-040`). Satu entri `SaldoAwal` ditulis, **tanpa** kotak keluar.
7. **Kejadian akuntansi** ditulis `Pending` bila kodenya ada di `AssetManagement:AccountingDispatch:EnabledEventCodes`,
   selain itu `Held`. Kode di luar enam kode modul ditolak `AST-NLI-EVENT-CODE`. Pasangan sumber dan versi yang sama
   tidak ditulis dua kali (idempoten).
8. **Persetujuan aset tanpa parameter yang berlaku** ditolak `409 AST-VAL-NLI-008` "Parameter nilai belum ditetapkan
   Akuntansi; aset belum dapat disetujui."

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu dan tabel task roadmap `nilai` dan `register` (`BE-AST-007`, `BE-AST-012`); `contracts/api-contract.md`
2.1–2.2; `testing/acceptance-test-matrix.md`; laporan `BE-AST-005`, `BE-AST-006`, `BE-AST-014`;
`AssetMasterControllerBase`, `AssetEntityResolver`, `AssetManagementException`; `FinanceBusinessDate`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AssetManagement/Valuation/DTOs/AssetValuationDtos.cs` | Baru — `ValuationPagedQuery`, `ValuationParameterSetRequest`/`Response`/`CurrentResponse`, `DepreciationPolicySetRequest`/`Response`/`GroupResponse` |
| `.../Valuation/Services/AssetValuationRules.cs` | Baru — kode galat, pesan, `AssetValuationPeriod` (bulan bisnis WIB lewat `FinanceBusinessDate`), `AssetValuationMoney` |
| `.../Valuation/Services/AssetValuationParameterQueryService.cs` | Baru — parameter/kebijakan yang berlaku pada tanggal tertentu; `GetRequiredParameterAtAsync` → `AST-VAL-NLI-008` |
| `.../Valuation/Services/AssetValuationParameterService.cs` | Baru — riwayat, `current`, penetapan parameter; daftar kebijakan per kelompok, riwayat, penetapan kebijakan; audit `LoggerService.AuditAsync` tanpa nilai rupiah parameter |
| `.../Valuation/Services/AssetBookService.cs` | Baru — `CreateForRegisteredAssetAsync`, `CreateOpeningBalanceAsync`, `ResolveEstimateAsync`, `GetNetBookValue`, `GetDepreciationStartPeriod` |
| `.../Valuation/Services/AssetAccountingEventService.cs` | Baru — enam kode kejadian, opsi `AssetAccountingDispatchOptions`, `ResolveInitialStatus`, `QueueAsync` |
| `.../Valuation/Controllers/AssetValuationParametersController.cs` | Baru — 2.1, resource izin `AssetValuationParameter` |
| `.../Valuation/Controllers/AssetDepreciationPoliciesController.cs` | Baru — 2.2, resource izin `AssetDepreciationPolicy` |
| `Areas/Corporate/AssetManagement/AssetManagementServiceCollectionExtensions.cs` | +1 `using`, +1 `Configure<AssetAccountingDispatchOptions>`, +4 `AddScoped`; `Program.cs` tidak disentuh |
| `docs/.../nilai/task/report/backend/BE-AST-015.md` | Laporan ini |
| `docs/.../nilai/roadmap/backend-roadmap.md`, `frontend-roadmap.md`, `requirement-traceability.md`; `docs/.../register/roadmap/backend-roadmap.md` | Tanda status `BE-AST-015` |

Seluruh berkas `.cs` **tanpa satu pun baris komentar**. Hasil pemeriksaan: 0 baris `//`, `/*`, `*` yang ditambahkan
pada `git show 9f8c73df`.

Keputusan teknis di dalam cakupan:

| Keputusan | Alasan |
|---|---|
| Service buku dan kotak keluar **tidak** memanggil `SaveChanges` | Pemanggil (persetujuan aset, penerapan impor, proses penyusutan) wajib menyimpan aset, buku, entri, dan kotak keluar dalam satu transaksi. `FindExistingAsync` dan `QueueAsync` juga memeriksa `Local`, jadi panggilan ulang dalam unit kerja yang sama tidak menulis dua kali |
| Kejadian hibah diantrekan **di dalam** `CreateForRegisteredAssetAsync` | Persetujuan hibah selalu menghasilkan buku dan kejadian bersamaan. Kartu `BE-AST-007` menyebut `AssetAccountingEventService.StageDonationAcquisition`, yang tidak dibuat. `BE-AST-007` cukup memanggil `CreateForRegisteredAssetAsync` (lihat delta) |
| Sumber kejadian hibah `GRANT:<AssetId>` versi `1` | Satu aset hanya punya satu perolehan hibah. Pasangan ini mengikat index unik `(SourceTransactionId, SourceVersion)` |
| Batas kapitalisasi diambil dari parameter yang berlaku pada **tanggal persetujuan** (aset baru) atau **tanggal cutover** (impor) | `AST-DEC-027`: parameter berlaku per bulan; aset dinilai terhadap aturan saat ia dicatat |
| Periode memakai `FinanceBusinessDate` (WIB) | Bulan bisnis sama dengan modul Akuntansi; pada 31 Okt pukul 23.30 WIB periodenya Oktober, bukan November menurut UTC |
| Audit penetapan parameter **tidak** memuat nilai batas | Kolom rupiah sensitif menurut kamus; jejak audit memuat Id, badan hukum, periode, pelaku |

### 3.3 Delta terhadap kontrak `AST-NLI-1.0.0`

Penambahan permukaan teknis saja, tanpa aturan bisnis baru:

| No | Kontrak | Source | Alasan |
|---|---|---|---|
| 1 | Kartu: 1 controller `AssetValuationParametersController` untuk 2.1–2.2 | 2 controller: `AssetValuationParametersController` (2.1) dan `AssetDepreciationPoliciesController` (2.2) | Kedua bagian memakai resource izin berbeda (`AssetValuationParameter`, `AssetDepreciationPolicy`). Argumen ke-1 `[AccessPermission]` wajib sama dengan `ControllerName` satu controller |
| 2 | `GET /parameters/current` → `ValuationParameterResponse` | `ValuationParameterCurrentResponse` { `LegalEntityId`, `LegalEntityName`, `CurrentPeriod`, `NextAllowedPeriod`, `Current?`, `Upcoming?` } | Kegunaan di kontrak meminta "yang berlaku hari ini **dan** yang akan berlaku"; satu objek tidak bisa memuat keduanya. `NextAllowedPeriod` memberi tahu layar bulan yang boleh dipilih |
| 3 | `GET /depreciation-policies` → `PagedResult<DepreciationPolicyResponse>`, filter `assetGroupId` | `PagedResult<DepreciationPolicyGroupResponse>` — satu baris per kelompok yang kategorinya disusutkan, berisi `Current?` dan `Upcoming?`; filter `assetGroupId` dan `search` | Kegunaan "kebijakan berlaku per kelompok". Kelompok yang belum punya kebijakan tetap tampil, sehingga Kepala Akuntansi melihat yang belum ditetapkan |
| 4 | Paging `page`, `pageSize` | `pageNumber`, `pageSize` (bawaan 25, maks 100) | Sama dengan endpoint master `BE-AST-006` dan `PagedResult` proyek |
| 5 | `POST /parameters` "berlaku bulan berikutnya" | `EffectiveFromPeriod` opsional; bila kosong: baris pertama = bulan berjalan, selain itu bulan depan | Acceptance criteria 1 dan `AST-DES-032` |
| 6 | Kode galat 2.1–2.2 | Tambahan `AST-NLI-FIELD` (400, kelompok kosong/catatan > 500), `AST-NLI-NOT-FOUND` (404, kelompok tidak ada), `AST-NLI-EVENT-CODE` (400, kode kejadian tak dikenal, internal) | Pola `AST-MST-FIELD`/`AST-MST-NOT-FOUND` dari `BE-AST-006`. Belum tercatat di matriks galat |
| 7 | — | Opsi konfigurasi `AssetManagement:AccountingDispatch:EnabledEventCodes` (bawaan kosong → semua `Held`) | Acceptance criteria 4 menyebut "sesuai konfigurasi kode". Belum ditulis di `appsettings`, jadi bawaannya kosong |
| 8 | Kartu `BE-AST-007`: `AssetAccountingEventService.StageDonationAcquisition` | Tidak ada; hibah diantrekan oleh `AssetBookService.CreateForRegisteredAssetAsync` | Lihat keputusan teknis. `BE-AST-007` perlu tahu agar tidak mengantrekan dua kali |

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | 6 endpoint baru (bagian 4), delta di 3.3 |
| Database | Tanpa migration dan tanpa perubahan skema. Uji runtime **menulis data** ke `QuilvianNewDevRizki` atas izin Rizki 2026-11-16 (bagian 5.2) |
| Keamanan/Auth | Seluruh action ber-`[Authorize]`, `[AccessAction]`, dan `[AccessPermission]`. Arg ke-1 sama dengan `ControllerName`, arg ke-2 sama dengan nama `AccessAction`; `AccessType` hanya `Read`/`Update`. Tidak ada `IsInRole`, nama peran, atau `UserType`. Respons memuat rupiah, sehingga hanya resource ber-hak nilai yang bisa membacanya (kontrak bagian 1). Log audit tidak memuat nilai batas |

---

## 4. Dokumentasi endpoint

Base: `api/v1/corporate/asset-management/valuation`. Semua respons dibungkus `ApiResponse<T>`. Galat
`AssetManagementException` dipetakan oleh `AssetMasterControllerBase` ke status dan `errors.code`.

| Method | Path | Izin | Request | Response | Galat |
|---|---|---|---|---|---|
| `GET` | `/parameters` | `AssetValuationParameter : Read` | `pageNumber`, `pageSize` | `PagedResult<ValuationParameterResponse>`, urut periode menurun | — |
| `GET` | `/parameters/current` | `AssetValuationParameter : Read` | — | `ValuationParameterCurrentResponse` | 503 bila badan hukum belum dikonfigurasi |
| `POST` | `/parameters` | `AssetValuationParameter : Update` | `{ effectiveFromPeriod?, capitalizationThreshold, disposalDirectorThreshold, utilizationDirectorThreshold, note? }` | `ValuationParameterResponse` | 400 `001`, `002`, `AST-NLI-FIELD`; 409 `003` |
| `GET` | `/depreciation-policies` | `AssetDepreciationPolicy : Read` | `assetGroupId?`, `search?`, `pageNumber`, `pageSize` | `PagedResult<DepreciationPolicyGroupResponse>` | — |
| `GET` | `/depreciation-policies/{assetGroupId}/history` | `AssetDepreciationPolicy : Read` | — | `List<DepreciationPolicyResponse>`, urut menurun | 404 `AST-NLI-NOT-FOUND` |
| `POST` | `/depreciation-policies` | `AssetDepreciationPolicy : Update` | `{ assetGroupId, effectiveFromPeriod?, usefulLifeMonths, residualValuePercent }` | `DepreciationPolicyResponse` | 400 `004`, `005`, `002`, `AST-NLI-FIELD`; 404 `AST-NLI-NOT-FOUND`; 409 `003` |

Kode `00x` = `AST-VAL-NLI-00x`.

---

## 5. Verifikasi

### 5.1 Statis dan build

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -BaseRef 9f8c73df~1 -HeadRef 9f8c73df -Mode Strict` | `Scope: GitRange`; `Files evaluated: 9`; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`; `Findings: none`; `Final result: PASS` | `PASS` | Dijalankan ulang 2026-11-16 sore atas commit; sama dengan hasil sebelum commit |
| Baris komentar | 0 baris komentar ditambahkan pada 9 berkas `.cs` | `PASS` | `git show 9f8c73df -- '*.cs'` disaring pola komentar |
| `dotnet build` | Dijalankan Rizki. DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 2026-11-16 14:45:33 WIB, sesudah commit 14:39:30 WIB, memuat kelima class service baru | `PASS` | Build gagal tidak menerbitkan DLL baru. **Jumlah warning tidak dilaporkan** |
| Swagger `/swagger/corporate/swagger.json` (aplikasi dijalankan Rizki) | 6 operasi pada 4 path `/valuation/`, tag `Corporate / Asset Management / Valuation / Valuation Parameter` dan `... / Depreciation Policy`, persis bagian 4 | `PASS` | Skrip Node atas dokumen Swagger |
| Review diff dan cakupan | 8 berkas baru + 7 baris aditif di extension modul; `Program.cs`, `Migrations/`, `*.csproj`, `ApplicationDbContext.cs` tidak berubah | `PASS` | `git show --stat 9f8c73df` |

### 5.2 Runtime 2.1–2.2

Lewat HTTPS `https://localhost:7184`, akun superadmin uji (sandi dari `QUILVIAN_SUPERADMIN_*`), badan hukum PT
Metropolitan Medical Centre, periode berjalan November 2026. Skrip ada di scratchpad sesi; label di keluarannya
diselaraskan dengan matriks sesudah dijalankan. **Hasil: 35 dari 35 `PASS`.**

| Kelompok | Skenario | Hasil |
|---|---|---|
| Baca awal | Login 200; `GET /parameters/current` 200, belum ada parameter, `NextAllowedPeriod` = 2026-11-01; `GET /parameters` 200 | 4/4 |
| Validasi parameter | Batas −1 → 400 `001`; 1,234 → 400 `001`; periode 15 Des → 400 `002`; periode Jan 2027 → 400 `002` | 4/4 |
| Validasi kebijakan | Daftar per kelompok 200, hanya 6 kelompok yang disusutkan (`ALKMED`, `ALNM`, `GDG`, `KEND`, `MBL`, `TI`); `TNH` → 400 `005`; umur 0 dan 601 → 400 `004`; residu 100,5 → 400 `004`; tanpa kelompok → 400 `AST-NLI-FIELD`; kelompok tidak ada → 404 `AST-NLI-NOT-FOUND` (`POST` dan `history`) | 9/9 |
| Parameter (menulis) | Baris pertama tanpa periode → 200, berlaku 2026-11-01; **`AT-NLI-34`** baris kedua bulan ini → 400 `002` "Parameter baru berlaku mulai Desember 2026"; Desember → 200; Desember diulang → 409 `003`; tanpa periode (bawaan Desember, sudah ada) → 409 `003`; `current` = Nov, `upcoming` = Des, `NextAllowedPeriod` = Des; riwayat 2 baris, Des di atas | 8/8 |
| Kebijakan (menulis) | `ALKMED` pertama → 200, berlaku 2026-11-01; kedua bulan ini → 400 `002`; Desember → 200; diulang → 409 `003`; riwayat 2 baris, Des di atas; daftar: `current` Nov, `upcoming` Des | 9/9 |
| Auth | Tanpa login → 401 | 1/1 |

**Data yang ditulis ke `QuilvianNewDevRizki`** (izin Rizki 2026-11-16, angka contoh, bukan `AST-OQ-001..004`):

| Tabel | Baris |
|---|---|
| `AstValuationParameter` | PT Metropolitan Medical Centre, berlaku 2026-11-01 dan 2026-12-01: kapitalisasi Rp1.000.000, penghapusan Rp50.000.000, pemanfaatan Rp50.000.000; catatan "Uji BE-AST-015" / "Uji BE-AST-015 bulan depan" |
| `AstDepreciationPolicy` | Kelompok `ALKMED`, berlaku 2026-11-01 dan 2026-12-01: 60 bulan, residu 0,00% |

Baris ini tidak bisa dihapus lewat API. Parameter November inilah yang berlaku saat `BE-AST-007` diuji.

### 5.3 Skenario yang menyusul lewat task lain

| Skenario | Status | Alasan |
|---|---|---|
| `AT-NLI-07` kebijakan 48 → 60 bulan berlaku ke depan | **`PASS` 2026-12-16** pada uji `BE-AST-027` | Kebijakan `TI` 60 bulan berlaku Januari 2027. Laptop saldo awal `AST-TI-000002`: November diproses Rp250.000 (48 bulan); pratinjau Desember tetap Rp250.000; pratinjau Januari 2027 Rp186.170 per bulan, yaitu 60 bulan dihitung dari sisa. UNIT dari DLL: Juni Rp250.000, Juli Rp195.455 |
| `AT-NLI-08` saldo awal Rp60 jt, akumulasi Rp24 jt, 24/60 bulan → Rp1.000.000/bulan | **`PASS` 2026-12-16** pada uji `BE-AST-027` | Impor `AST-IMP-000011` → `AST-ALKMED-000010`: buku 24 bulan tersusut, umur 60, entri `SaldoAwal`, tanpa kotak keluar; proses November Rp1.000.000. UNIT dari DLL juga Rp1.000.000 |
| `AT-NLI-13` hibah disetujui → satu kejadian `AST-PEROLEHAN-HIBAH` `Held` | **`PASS` 2026-11-16** pada uji `BE-AST-007` | DB baca-saja: tepat 1 baris di `AstAccountingOutbox`, `GRANT:<AssetId>` versi `1`, status `Held`, Rp3.000.000, komponen `ALKMED` ([`BE-AST-007.md`](../../../../register/task/report/backend/BE-AST-007.md) bagian 5.5) |
| Buku aset baru (kriteria 3, bagian `CreateForRegisteredAssetAsync`) | **`PASS` 2026-11-16** pada uji `BE-AST-007` | Monitor Rp45 jt milik RS → dikapitalisasi, disusutkan, umur 60 dari kebijakan `ALKMED`, mulai 2026-12-01 (siap pakai 2026-11-10); kursi Rp450.000 < batas Rp1 jt → tidak dikapitalisasi (`AT-REG-02`); monitor `KSO` → tidak dikapitalisasi; entri `Perolehan` bernomor aset |
| `AT-NLI-33` setujui aset sebelum parameter ada → 409 `008` | **`PASS` 2026-12-16** pada uji `BE-AST-027` | Tanggal Awal sementara 31 Okt 2026 (atas izin Rizki, lalu dikosongkan lagi), unggah impor 1 baris → 409 `AST-VAL-NLI-008` "Parameter nilai belum ditetapkan Akuntansi; aset belum dapat disetujui."; tidak ada batch baru. Penolakan datang dari `GetRequiredParameterAtAsync` di validasi impor `register`, fungsi yang sama dengan persetujuan aset |
| 403 untuk pengguna tanpa izin `AssetValuationParameter`/`AssetDepreciationPolicy` | **`PASS` 2026-12-16** pada uji `BE-AST-027` fase 1 | Akun penyetuju aset (hak hanya `AssetRegister`): keenam endpoint 2.1–2.2 → 403; kontrol `GET register/assets` → 200 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

**Tidak dijalankan agent:** `dotnet build`, `dotnet run`, `dotnet ef`, migration, dan SQL. Build dan aplikasi
dijalankan Rizki.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. Baris pertama parameter boleh bulan berjalan, berikutnya bulan depan | Terpenuhi, teruji runtime | `AssetValuationParameterService.ResolveEffectivePeriod` (dipakai parameter dan kebijakan); runtime 5.2 termasuk `AT-NLI-34` |
| 2. Kebijakan kelompok berlaku ke depan bagi aset tanpa estimasi sendiri | Terpenuhi, teruji runtime 2026-12-16 | `ResolveEstimateAsync` (lewati bila `HasEstimateOverride`) + `GetEstimatePolicyAtAsync` (kebijakan terakhir dengan `EffectiveFromPeriod ≤ periode`, atau kebijakan pertama bila belum ada — bagian 8); periode kebijakan baru hanya bulan depan (kriteria 1). `AT-NLI-07` `PASS` (5.3). Cabang estimasi sendiri diuji bersama `BE-AST-028` |
| 3. Buku: dikapitalisasi bila harga ≥ batas **dan** kepemilikan dapat dikapitalisasi; mulai bulan sesudah siap pakai; saldo awal menghitung bulan yang sudah disusutkan | Terpenuhi, teruji runtime | Kapitalisasi dan awal penyusutan **teruji** 2026-11-16 lewat `BE-AST-007`. Saldo awal **teruji** 2026-12-16: `AT-NLI-08` `PASS`; baris yang umurnya habis ditolak `040` (`BE-AST-027` 3.4) |
| 4. Kejadian hibah ditulis `Held`/`Pending` sesuai konfigurasi kode | Terpenuhi, teruji runtime (`Held`) | `AT-NLI-13` lulus 2026-11-16 (1 baris `Held`). Cabang `Pending` (kode dinyalakan) baru teruji pada `BE-AST-032` |
| 5. Persetujuan aset tanpa parameter → `AST-VAL-NLI-008` | Terpenuhi, teruji runtime 2026-12-16 | `GetRequiredParameterAtAsync` → `AssetManagementException.Conflict(AST-VAL-NLI-008)`, dipanggil persetujuan aset, validasi dan penerapan impor, serta `BuildBookAsync`. `AT-NLI-33` `PASS` lewat impor bertanggal awal 31 Okt 2026 (5.3) |
| Cakupan kartu: 3 service + 1 controller | Terpenuhi dengan delta | 4 service (+ query service terpisah, seperti kartu `QueryService`) dan 2 controller (delta 3.3 no. 1) |
| `DoD-BE`: `V-BE` dijalankan dan dicatat apa adanya | Terpenuhi | QBE, build, Swagger, runtime 2.1–2.2 35/35; `AT-NLI-07`, `08`, `13`, `33`, `34` dan 403 `PASS` (5.3) |
| `DoD-BE`: laporan, roadmap, traceability, `git status --short` | Terpenuhi | Laporan ini; bagian 7 |

Rekap (16 Des 2026): **5 dari 5 kriteria terpetakan ke source dan teruji runtime** → `✅`. Pengecualian yang
dicatat: cabang `Pending` kriteria 4 baru dapat dibuktikan di `BE-AST-032` (`GATE-AST-ACC` ⛔), dan cabang estimasi
sendiri kriteria 2 bersama `BE-AST-028`.

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Tidak ada peringatan tool |
| Masalah yang diketahui | (1) Kepala berkas `contracts/api-contract.md` masih `draft` dan kolom status 2.1–2.2 masih "Rencana", padahal roadmap menyatakan `approved`. Kolom status kontrak tidak diubah, sesuai preseden `BE-AST-006`. (2) Kode galat `AST-NLI-FIELD`, `AST-NLI-NOT-FOUND`, `AST-NLI-EVENT-CODE` belum ada di matriks galat (bersama delta `BE-AST-005`) |
| Risiko tersisa | (1) Jumlah warning build tidak tercatat. (2) Parameter dan kebijakan uji kini aktif di DB dev. Batas Rp1.000.000 dan residu 0% `ALKMED` akan memengaruhi hasil uji `BE-AST-007` dan `BE-AST-027`; angka sebenarnya menunggu `AST-OQ-001..004`. (3) `AT-NLI-33` butuh jalur uji lain (5.3). (4) `EnabledEventCodes` belum ada di `appsettings`, sehingga semua kejadian `Held`. Itu memang bawaan yang benar sampai `GATE-AST-ACC` |
| Perubahan sampingan | `NONE`. Skrip uji berada di scratchpad sesi |
| Interupsi | Sesi sebelumnya berhenti sesudah commit `9f8c73df`. Dilanjutkan dari commit itu tanpa penyuntingan source |
| Langkah berikutnya | (1) Commit laporan dan tanda status ini. (2) `BE-AST-007`: wajib mendeklarasikan `[assembly: AccessExplicitPermission]` `AssetRegister : ReadAllUnits`, memanggil `AssetBookService.CreateForRegisteredAssetAsync` dalam transaksi persetujuan (tanpa `StageDonationAcquisition` terpisah), lalu menguji `AT-NLI-13` dan `AT-NLI-33` untuk menutup task ini |

`git status --short` di akhir task:

```text
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/backend-roadmap.md
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/frontend-roadmap.md
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/requirement-traceability.md
 M docs/module-blueprints/manajemen-aset/register/roadmap/backend-roadmap.md
?? docs/module-blueprints/manajemen-aset/nilai/task/report/backend/BE-AST-015.md
```

Tidak ada yang di-stage atau di-commit.

---

## 8. Pembaruan 16 Desember 2026 — uji bersama `BE-AST-027`

Sisa uji task ini dijalankan bersama uji `BE-AST-027` atas perintah Rizki. Rincian langkah, data yang ditulis ke DB
dev, dan bukti baca-saja ada di [`BE-AST-027.md`](BE-AST-027.md) bagian 3.

Uji itu menemukan dua cacat yang menyentuh kode task ini. Keduanya diperbaiki pada commit perbaikan `BE-AST-027`
16 Des sesuai pilihan Rizki:

| Cacat | Kode `BE-AST-015` yang berubah | Perilaku sekarang |
| --- | --- | --- |
| Kelompok yang kebijakan pertamanya berlaku sesudah periode yang dihitung tidak punya umur manfaat | `AssetValuationParameterQueryService` + `GetEstimatePolicyAtAsync`; `AssetBookService.ResolveEstimateAsync` memakainya | Bila belum ada kebijakan pada periode itu, dipakai kebijakan pertama kelompok |
| Buku saldo awal memakai kebijakan pada periode mulai susut (mis. 2019), sehingga umurnya 0 dan pemeriksaan `040` terlewati — temuan `BE-AST-012` | `AssetBookService.BuildBookAsync` menerima penanda saldo awal; `CreateOpeningBalanceAsync` memakai `GetEstimatePolicyAtAsync` pada **tanggal awal** | Aturan 6 di bagian 2 kini benar-benar berlaku: baris yang umurnya habis tetapi nilai bukunya masih di atas residu ditolak `AST-VAL-NLI-040` saat unggah |

Buku aset baru (`CreateForRegisteredAssetAsync`) tetap memakai kebijakan pada periode mulai susut. QBE Strict atas
berkas yang berubah: `PASS`. Build Rizki DLL 09:56:47 WIB.
