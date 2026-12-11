# Laporan Perubahan Backend — `BE-PBJ-KP-002`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-002` |
| Judul | Master aturan SPK/Kontrak |
| Slice | `MVP-KP0` — `KP-01` konfigurasi |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-002`, gelombang 2 |
| Trace | `PBJ-DEC-112`; FR-KP-001, 002; `UAT-KP-01` |
| Contract version | `PBJ-KP-API` 1.0 §Procurement Contract Type Rule; `PBJ-KP-VAL` 1.0 bagian 2; `PBJ-VAL-071` (`approved`, `PBJ-DEC-140`) |
| Dependency | `BE-PBJ-KP-001` 🟡 — kodenya selesai, menunggu build dan `database update` pengguna. Task ini dikerjakan lebih dulu atas perintah pemilik "lanjutkan" (4 Desember 2026) dan divalidasi bersama `BE-PBJ-KP-001` |
| Klasifikasi | `MEDIUM` — 3 berkas baru, 1 berkas diubah; 9 endpoint master; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma`; fixture lewat API; aturan contoh dinonaktifkan sementara lalu dikembalikan; pembersihan fixture lewat SQL hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `MasterData/DTOs/ContractTypeRuleDtos.cs`, `MasterData/Services/ProcurementContractTypeRuleService.cs`, `MasterData/Controllers/ProcurementContractTypeRulesController.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `4e2aef95` (belum di-commit) |
| Tanggal | 4 Desember 2026 (kode, QBE, build pengguna, uji runtime) |
| Status | ✅ **SELESAI.** QBE Strict `PASS` 4 berkas; build pengguna `PASS` (DLL 4 Desember 2026 10.02); uji runtime 12/12 `PASS` bersama `BE-PBJ-KP-001` (`UAT-KP-01`, 409 tumpang tindih umum dan per metode, 422 validasi, 403 tanpa izin, hapus lunak). Dikecualikan dengan alasan: bukti runtime resolusi aturan (kriteria 3) — `ResolveAsync` tidak punya endpoint; diverifikasi lewat review kode, bukti runtime di `BE-PBJ-KP-004` |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `MasterData` (master milik sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`); master di `MasterData` (baris `Mst`). Tidak ada entity baru |
| Keberlakuan | `NEW CODE` untuk controller, service, DTO; `TOUCHED LEGACY` untuk registrasi DI |
| Arketipe endpoint | **Master data** — sembilan endpoint baku (`filters/metadata`, `summary`, daftar, `options`, detail, buat, ubah, `PATCH /{id}/status`, hapus lunak) |
| Akses | `[AccessController]` modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`, `ControllerName = ProcurementContractTypeRule`; setiap action `[AccessAction]` + `[AccessPermission(Resource, aksi)]` dengan nama aksi yang sama (`Read`, `Create`, `Update`, `Delete`); tanpa nama peran di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-VAL-001`, `QBE-PERM-001`, `QBE-PAGE-001`, `QBE-LOG-001` |
| Hasil checker | QBE Strict `PASS` (4 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026 |

## 1. Masalah yang diselesaikan

Aturan contoh SPK/Kontrak dari seeder tidak dapat diganti tanpa developer. Admin perlu layar untuk memasukkan aturan SOP, dan
service kontrak perlu satu tempat untuk menanyakan "paket bermetode X bernilai Y memakai SPK atau Kontrak?".

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Kode | Wajib, ≤ 30, huruf besar/angka/garis bawah (disimpan huruf besar), unik di antara data hidup → 409 bila ganda | `spk_sop` disimpan `SPK_SOP` |
| Jenis dokumen | `SPK` atau `CONTRACT` (huruf besar); selain itu 422 | `kontrak` → 422 |
| Rentang | Batas bawah ≥ 0, batas atas > 0, bawah < atas → 422; dibulatkan 2 desimal | Bawah 60 juta, atas 50 juta → 422 |
| Metode | Opsional; bila diisi harus metode yang belum dihapus → 422 | — |
| Tumpang tindih | Hanya di antara aturan **aktif** dengan metode sama (umum dengan umum) → 409 tanpa `errors.code`, pesan menyebut aturan yang bentrok; diperiksa saat buat/ubah aktif dan saat diaktifkan | Aturan umum 40–60 juta saat `SPK_CONTOH` aktif → 409 "… tumpang tindih dengan aturan aktif SPK (contoh) …" |
| Nilai contoh | `IsSample` hanya dari seeder; aturan baru selalu bukan contoh | — |
| Hapus | Hapus lunak; pemeriksaan "dipakai kontrak" (400 `PBJ-VAL-071`) ditambahkan bersama tabel kontrak di `BE-PBJ-KP-004` | — |
| Resolusi (`ResolveAsync`) | Aturan aktif khusus metode yang rentangnya mencakup nilai lebih dulu, lalu aturan umum aktif; tidak cocok → `null` (service kontrak menjawab 422 `PBJ-VAL-163`) | Rp 41.250.000 → `SPK_CONTOH`; Rp 60.000.000 → `KONTRAK_CONTOH`; Rp 50.000.000 → `SPK_CONTOH` (batas atas inklusif) |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementMethodsController.cs`, `ProcurementMethodService.cs`, `ProcurementSourcingMasterDtos.cs`, `ProcurementMasterDataDtos.cs`
(`UpdateProcurementMasterStatusRequest`, `ProcurementMasterDeleteResponse`, `ProcurementSortOptionResponse`),
`ProcurementMasterDataExceptions.cs`, `ProcurementManagementServiceCollectionExtensions.cs`, `ProcurementSourcingExplicitPermissions.cs`,
kontrak `PBJ-KP-API` dan `PBJ-KP-VAL`, kamus data bagian 2.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `MasterData/DTOs/ContractTypeRuleDtos.cs` | Baru | Query, upsert, respons, opsi, ringkasan, metadata (termasuk opsi jenis dan metode), hasil resolusi |
| `MasterData/Services/ProcurementContractTypeRuleService.cs` | Baru | CRUD, tumpang tindih per metode, `ResolveAsync`, audit |
| `MasterData/Controllers/ProcurementContractTypeRulesController.cs` | Baru | Sembilan endpoint baku; pemetaan galat sama dengan master metode |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | `AddScoped<ProcurementContractTypeRuleService>()` |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** sembilan endpoint baru di `api/v1/corporate/procurement-management/master-data/procurement-contract-type-rules`.
- **Database:** tanpa migration; memakai tabel dari `BE-PBJ-KP-001`.
- **Keamanan:** empat aksi `ProcurementContractTypeRule` muncul di Akses Role sesudah aplikasi start; pemegangnya ditentukan admin.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Master Data / Procurement Contract Type Rule

Base URL: `api/v1/corporate/procurement-management/master-data/procurement-contract-type-rules`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, filter bawaan, opsi jenis (SPK/Kontrak), opsi metode, urutan | `ProcurementContractTypeRule : Read` | — | `ApiResponse<ProcurementContractTypeRuleFilterMetadataResponse>` | 200 |
| `GET` | `/summary` | Jumlah total, aktif, nonaktif, contoh aktif, SPK aktif, Kontrak aktif | `… : Read` | — | `ApiResponse<ProcurementContractTypeRuleSummaryResponse>` | 200 |
| `GET` | `/` | Daftar; saringan periode, cari, aktif, contoh, jenis, metode (+ aturan umum) | `… : Read` | `ProcurementContractTypeRuleQuery` | `ApiResponse<PagedResult<ProcurementContractTypeRuleResponse>>` | 200, 422 (periode) |
| `GET` | `/options` | Pilihan aturan | `… : Read` | `onlyActive`, `search` | `ApiResponse<List<ProcurementContractTypeRuleOptionResponse>>` | 200 |
| `GET` | `/{id}` | Detail | `… : Read` | — | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 404 |
| `POST` | `/` | Buat | `… : Create` | `UpsertProcurementContractTypeRuleRequest` | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 400, 409, 422 |
| `PUT` | `/{id}` | Ubah | `… : Update` | `UpsertProcurementContractTypeRuleRequest` | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 400, 404, 409, 422 |
| `PATCH` | `/{id}/status` | Aktif/nonaktif | `… : Update` | `UpdateProcurementMasterStatusRequest` | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 404, 409 |
| `DELETE` | `/{id}` | Hapus lunak | `… : Delete` | — | `ApiResponse<ProcurementMasterDeleteResponse>` | 200, 400 (`PBJ-VAL-071`, mulai `BE-PBJ-KP-004`), 404 |

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (4 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat |
| Build | `PASS` — build pengguna 4 Desember 2026 |
| Uji API | 12/12 `PASS` — backend `dotnet run --no-build` di `https://localhost:7184` → `QuilvianNewDevSukma`; aktor non-SuperAdmin `admin` (izin `ProcurementContractTypeRule` Read/Create/Update/Delete lewat API Akses Role) dan `none` (tanpa izin); bagian 5.1 |

### 5.1 Skenario runtime

| ID | Skenario | Hasil |
| --- | --- | --- |
| `AT-KP-64a`, `64b`, `AT-KP-62` | Seeder dan skema (`BE-PBJ-KP-001`) | `PASS` |
| `F-00` | Empat aksi `ProcurementContractTypeRule` terdaftar di modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` | `PASS` |
| `B-01` | Daftar dua aturan contoh berlabel SPK/Kontrak; ringkasan `activeSample` 2, `activeSpk` 1, `activeContract` 1; metadata memuat opsi jenis dan metode | `PASS` |
| `B-02` | Aturan umum aktif 40–60 juta → 409 tanpa `errors.code`: "… tumpang tindih dengan aturan aktif SPK (contoh) (sampai Rp 50.000.000) untuk semua metode …" | `PASS` |
| `B-03` | Kode `spk-x`, jenis `LAIN`, bawah 60 juta ≥ atas 50 juta, metode acak → 422 ×4 dengan pesan masing-masing | `PASS` |
| `UAT-KP-01` | Aturan SOP dibuat nonaktif (`sop_spk_…` disimpan `SOP_SPK_…`, jenis `spk` → `SPK`, bukan contoh); dua aturan contoh dinonaktifkan; aturan SOP diaktifkan; `activeSample` 0; mengaktifkan lagi `SPK_CONTOH` → 409 karena bentrok dengan aturan SOP | `PASS` |
| `B-04` | Kode ganda → 409; aturan khusus Penunjukan Langsung ≤ 200 juta aktif diterima walau aturan umum aktif; aturan kedua metode sama > 150 juta → 409 "… untuk metode yang sama …" | `PASS` |
| `B-05` | Detail khusus metode memuat kode metode; opsi aktif memuat aturan SOP dan tidak memuat contoh nonaktif; saringan `methodId` + `includeGeneral` | `PASS` |
| `B-06` | Pengguna tanpa izin: baca, buat, ubah status, hapus → 403 ×4 | `PASS` |
| `B-07` | Hapus lunak → 200 `isDelete`; detail sesudahnya 404 | `PASS` |

Pemulihan di blok `finally`: aturan uji dihapus lunak lewat API, dua aturan contoh diaktifkan kembali (diperiksa: hanya
`SPK_CONTOH` dan `KONTRAK_CONTOH` yang hidup, keduanya aktif). Fixture unit, jabatan, pegawai, dan policy dihapus lunak; akun uji
dinonaktifkan dan dikunci (`cleanup_kp002.py`, uji kering lebih dulu).

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `UAT-KP-01` lewat API: aturan SOP aktif, aturan contoh dinonaktifkan | Terpenuhi | `UAT-KP-01` |
| (2) Tumpang tindih → 409 menyebut aturan yang bentrok | Terpenuhi | `B-02`, `B-04`, `UAT-KP-01` |
| (3) Resolusi: Rp 41.250.000 → SPK; Rp 60.000.000 → Kontrak; khusus metode menang atas umum | **Dikecualikan (runtime)** — terpenuhi lewat review | `ResolveAsync`: saring aktif + (umum atau metode sama), rentang `Min < v ≤ Max`, urut khusus metode lebih dulu. Dengan aturan contoh: 41.250.000 ≤ 50.000.000 → `SPK_CONTOH`; 60.000.000 > 50.000.000 → `KONTRAK_CONTOH`. Bukti runtime lewat `POST /procurement-contracts` di `BE-PBJ-KP-004` (`AT-KP-02`, `04`). **Sebagian terbukti runtime 4 Desember 2026** ([BE-PBJ-KP-004](BE-PBJ-KP-004.md) bagian 5.2): Rp 28.975.000 → `SPK_CONTOH`; semua aturan dinonaktifkan → 422 `PBJ-VAL-163`. Rp 60.000.000 → Kontrak dan khusus metode menang atas umum tetap review kode |
| (4) 403 tanpa izin `ProcurementContractTypeRule` | Terpenuhi | `B-06` |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | Metadata saringan memuat `MethodOptions` (metode yang belum dihapus) | Admin aturan tidak harus memegang izin baca master metode untuk memilih metode di form |
| D-2 | Saringan `IncludeGeneral` pada daftar | Menampilkan aturan khusus metode bersama aturan umum yang juga berlaku untuk metode itu |
| D-3 | Pemeriksaan hapus terpakai (`PBJ-VAL-071`) belum ada | Tabel kontrak belum ada; sesuai roadmap, dibuktikan di `BE-PBJ-KP-004` |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Resolusi aturan terbukti runtime sebagian di `BE-PBJ-KP-004` (4 Desember 2026: jalur SPK dan jalur tanpa aturan); jalur Kontrak dan prioritas aturan khusus metode tetap review kode |
| Perubahan sampingan | `NONE` di source. Di DB uji: aturan uji dihapus lunak; aturan contoh aktif kembali; fixture dihapus lunak |
| Status Git | Tidak ada stage/commit/push |
| Task berikutnya | `BE-PBJ-KP-003` (skema 14 tabel `Contract`, migration urutan 12) |
