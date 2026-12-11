# Laporan Perubahan Backend — `BE-PBJ-KP-010`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-010` |
| Judul | Addendum |
| Slice | `MVP-KP2` — perubahan kontrak (`KP-03`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-010`, gelombang 7 |
| Trace | `PBJ-DEC-116`, `117`, `133`, `137`; FR-KP-040, 041, 042; `PBJ-AC-039`, `040` |
| Contract version | `PBJ-KP-API` 1.0 §Procurement Contract Addendum; `PBJ-KP-STATE` 1.0 (addendum); `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `091`, `160`, `164`..`166`, `168`..`170`; `PBJ-KP-INT` 1.0 bagian 2; `PBJ-KP-PERM` 1.0 (`ProcurementContractAddendum : Read, Create, Update, Submit`); arsitektur §8 `PBJ-KTR-ADD` — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-008` ✅, `BE-PBJ-PS-017` ✅ [PS] |
| Klasifikasi | `HIGH` — 3 berkas baru, 4 berkas diubah (1 milik `Common`); 10 endpoint baru; penerap `Wfl` yang mengubah kontrak dan merealokasi komitmen pagu dalam satu transaksi; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Controllers/ProcurementContractAddendaController.cs` (baru), `Contract/Services/ProcurementContractAddendumService.cs` (baru), `Contract/DTOs/AddendumDtos.cs` (baru), `Contract/Services/ProcurementContractService.cs`, `Contract/DTOs/ContractDtos.cs`, `Common/Services/ProcurementApprovalTimelineService.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `02e8deff`. Perubahan `BE-PBJ-KP-009` (perbaikan run 3) dan seluruh perubahan task ini belum di-commit |
| Tanggal | 9 Desember 2026 (kode, QBE, build pengguna, uji runtime run 1–2, pembersihan) |
| Status | ✅ **SELESAI** 9 Desember 2026. QBE Strict `PASS` 7 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime run 2 **26/26 `PASS`** (`AT-KP-30`..`35`, `AT-KP-50` addendum). Run 1 tercatat 25/26 karena satu asersi skrip salah (bagian 5.2). `AT-KP-35` dibuktikan dengan pemicu pengganti, karena "garis pagu belum ada" tidak dapat terjadi sesudah penetapan diterapkan (bagian 5.4). Data uji kedua run dibersihkan; definisi `Wfl` kembali nonaktif |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru. `PrcContractAddendum`, `PrcContractAddendumItem`, index unik parsial `IX_PrcContractAddendum_OpenPerContract`, dan `PrcContractScheduleChange.AddendumId` sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk controller, service, dan DTO addendum. `TOUCHED LEGACY` untuk `ProcurementContractService` (tujuh helper dan empat record dibuka dari `private` ke `internal`; detail kontrak memuat daftar addendum), `ContractDtos` (satu properti), dan `Common` `ProcurementApprovalTimelineService` (satu cabang) |
| Arketipe endpoint | **Transaksi ber-lifecycle**: `POST /` buat draf, `PUT /{id}` ubah draf, `POST /{id}/submit`, `POST /{id}/withdraw`, `POST /{id}/workflow/synchronize`. Tanpa `PATCH /{id}/status`, `DELETE`, dan `GET /options` |
| Akses | Resource `ProcurementContractAddendum` dengan aksi `Read` (`AccessType` Read), `Create` (Create), `Update` (Update), `Submit` (Update). Argumen `[AccessPermission]` = `ControllerName` dan nama aksi. Cakupan unit lewat kontrak (`ProcurementContractService.ScopedAsync`; 404 di luar cakupan). Penarikan hanya oleh pemohon instance `Wfl` (kepemilikan data, bukan nama peran). Harga tertutup tanpa `ProcurementContract : ReadPrice` |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001` (tanpa nilai uang di log), `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (satu `SaveChanges` per aksi; penerapan + realokasi satu transaksi; nomor lewat `NumberSeriesAllocator`), `QBE-PAGE-001`, `QBE-CODE-001`..`003` |
| Hasil checker | QBE Strict `PASS` (7 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 9 Desember 2026 |

## 1. Masalah yang diselesaikan

Sampai `BE-PBJ-KP-009`, kontrak yang sudah berjalan tidak bisa diubah. Padahal di lapangan perubahan sering terjadi:

- **Nilai:** RS butuh satu kunjungan pemeliharaan AC tambahan, sehingga kontrak Rp 120 juta naik menjadi Rp 130 juta.
- **Waktu:** vendor minta perpanjangan dua minggu karena barang impor tertahan di pelabuhan.
- **Lingkup:** jumlah kursi roda dikurangi dari 10 menjadi 8 karena ruangan belum siap.

Task ini menambah menu 7 **Perubahan Kontrak**. Petugas menyusun addendum dari kontrak `ACTIVE`, lalu mengajukannya ke persetujuan
`PBJ-KTR-ADD`. Bila kenaikan nilai melewati sisa pagu salah satu unit, persetujuan otomatis mendapat langkah tambahan. Setelah
disetujui, kontrak (barang, tahap, termin, nilai, tanggal akhir) dan komitmen pagu penetapan ikut berubah dalam satu transaksi.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Cakupan | Addendum terlihat dan dapat diproses hanya bila kontraknya dalam cakupan unit pengguna. Di luar cakupan → 404 | "Addendum tidak ditemukan atau di luar cakupan Anda." |
| Kontrak berjalan (`PBJ-DEC-137`) | Buat, ubah, dan ajukan hanya untuk kontrak `ACTIVE` → selain itu 409 `PBJ-VAL-160` | "Addendum hanya dapat dibuat untuk kontrak berjalan; kontrak ini berstatus Selesai." |
| Satu addendum berjalan (`PBJ-VAL-168`) | Addendum `DRAFT`, `PENDING_APPROVAL`, atau `RETURNED` menahan kontraknya. Pembuatan bersamaan ditahan index unik parsial dan dijawab 168 juga | "Masih ada addendum ADD-000003 yang berjalan." / "…addendum draf (belum bernomor)…" |
| Isian (400) | Alasan wajib (maks. 1000). `changesTime` wajib `newEndDate`; `newEndDate` tanpa `changesTime` ditolak. Barang harus barang kontrak ini (`PBJ-DEC-133`), tidak ganda, kuantitas ≥ 0, harga > 0 | "Addendum hanya dapat mengubah barang yang sudah ada di kontrak ini. Barang baru diadakan lewat PR baru." |
| Izin harga (403, `PBJ-DEC-131`) | Tanpa `ReadPrice`, mengisi harga satuan, termin, atau nilai tahap ditolak. Mengubah kuantitas, tanggal, dan tahap barang tetap boleh | — |
| Sekurang-kurangnya satu perubahan (`PBJ-VAL-169`) | Tanpa jenis perubahan (nilai/waktu/lingkup) → 422 saat buat, ubah, dan ajukan. Saat diajukan, isi yang sama persis dengan kontrak juga ditolak | "Addendum tidak mengubah apa pun." |
| Kuantitas ≥ ber-BAST (`PBJ-VAL-170`) | Kuantitas baru tiap barang tidak boleh di bawah kuantitas yang sudah diterima lewat BAST berlaku | "Kursi Roda: sudah diterima 10; kuantitas baru tidak boleh lebih kecil." |
| Jadwal dan termin (`164`..`166`) | Aturan yang sama dengan form kontrak (`ProcurementContractService.ValidateDraft`): tahap wajib ada dan cocok dengan kuantitas baru; tanggal janji di dalam masa kontrak baru; Σ termin = nilai usulan; syarat "BAST ke-n" ≤ jumlah tahap. Tahap jasa yang sudah ber-BAST tidak boleh dihapus (`165`) | Addendum nilai tanpa menyesuaikan termin → 422 `PBJ-VAL-166` |
| Nilai usulan | Barang yang tidak berubah memakai nilai tersimpan; yang berubah = round(kuantitas × harga, 2); nilai usulan = Σ nilai barang | Kunjungan 12 → 13 × Rp 10 juta → Rp 130 juta |
| Melewati pagu (`PBJ-DEC-116`, `137`) | Saat diajukan, `ProcurementAwardService.PreviewCommitmentReallocationAsync` menghitung komitmen per unit. Satu garis saja terlewati → `IsOverBudget = true` dan kondisi `PBJ_OVER_BUDGET` dikirim ke `Wfl`. Pengajuan **tidak** ditolak | Sisa pagu unit Rp 5 juta, kenaikan Rp 10 juta → langkah bersyarat aktif |
| Nomor `ADD` | Dialokasikan pada pengajuan pertama, sebelum `Wfl`, dari deret `PBJ_CONTRACT_ADDENDUM`. Pengajuan ulang memakai nomor yang sama | `ADD-000001` |
| Ajukan | Urutan: cakupan (404) → status `DRAFT`/`RETURNED` (409 `160`) → versi data (409 `090`) → kontrak `ACTIVE` (409 `160`) → aturan usulan (422) → pratinjau komitmen → `Wfl` (definisi belum aktif → 409 `PBJ-VAL-091`, addendum tetap draf). `Idempotency-Key` yang sama tidak membuat instance kedua | — |
| Tarik | Hanya addendum `PENDING_APPROVAL` dan hanya pemohon instance `Wfl` (selain itu 403). Addendum kembali `DRAFT` | "Hanya pengaju yang dapat menarik pengajuan addendum ini." |
| Disetujui (`PBJ-DEC-117`) | Satu transaksi: realokasi komitmen penetapan per unit (`ReallocateCommitmentAsync`) → barang → tahap (perubahan tanggal janji dicatat sumber `ADDENDUM`) → termin diganti himpunan usulan dan syaratnya dihitung ulang → nilai dan tanggal akhir kontrak → addendum `APPROVED` | Kontrak Rp 120 juta → Rp 130 juta; komitmen unit IGD dan Rawat Inap naik proporsional |
| Gagal diterapkan (`APPLY_FAILED`) | Garis pagu belum ada, kontrak tidak lagi `ACTIVE`, atau usulan tidak lagi sah (mis. BAST baru membuat 170 terlanggar) → tidak ada data kontrak/komitmen yang berubah; addendum tetap `PENDING_APPROVAL`; galat dicatat sekali di riwayat dan tampil di `applyError`. Setelah penyebabnya dibereskan, `POST /{id}/workflow/synchronize` menerapkan ulang (pola `PBJ-DEC-094`) | "Addendum disetujui tetapi belum dapat diterapkan. …" |
| Dikembalikan / ditolak | Dikembalikan → `RETURNED` (bisa diubah dan diajukan ulang). Ditolak → `REJECTED` final, kontrak tidak berubah | — |
| Harga tertutup | Tanpa `ReadPrice`, semua nilai uang (nilai sekarang/usulan, selisih, harga, nilai barang, nilai tahap, termin) dan pratinjau komitmen bernilai `null`. Nilai uang tidak masuk log maupun cuplikan riwayat | — |
| Detail kontrak | `GET /procurement-contracts/{id}` memuat daftar addendum kontrak itu bila pengguna punya `ProcurementContractAddendum : Read` | — |
| Linimasa | `GET /{id}/approval` memakai cabang `ContractAddendum` baru di `ProcurementApprovalTimelineService` (`Common`) | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementContractService.cs` (validasi draf, normalisasi tahap/termin, penerapan tahap/termin, cakupan, label),
`ProcurementContractApprovalService.cs` (pola gateway `Wfl`, penerap status, `APPLY_FAILED`), `ProcurementContractsController.cs`
(pemetaan galat), `ProcurementInspectionService.cs` (hitung ulang syarat termin `PBJ-DEC-135`), `ProcurementContractStageTracker`
(kuantitas ber-BAST, status tahap), `ProcurementAwardService.PreviewCommitmentReallocationAsync`/`ReallocateCommitmentAsync`
(`BE-PBJ-PS-017`), `ProcurementApprovalGateway`, `ProcurementWorkflowLifecycleHandler`, `IProcurementWorkflowStatusApplier`,
`ProcurementApprovalTimelineService`, `NumberSeriesAllocator`, `ProcurementDocumentHistoryWriter`, `ProcurementPeriodFilter`;
konstanta `ProcurementPermissions.ContractAddendumResource`, `ProcurementWorkflowCodes.ContractAddendumDefinition`/
`OverBudgetCondition`, `ProcurementNumberSeries.ContractAddendumSequenceKey` (sudah ada); model dan konfigurasi
`PrcContractAddendum`, `PrcContractAddendumItem`, `PrcContractScheduleChange`; kontrak `PBJ-KP-API` §Procurement Contract
Addendum, `PBJ-KP-STATE` addendum, `PBJ-KP-VAL`, `PBJ-KP-INT` bagian 2, `PBJ-KP-PERM`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Controllers/ProcurementContractAddendaController.cs` | Baru | 10 endpoint; aksi akses `Read`, `Create`, `Update`, `Submit` |
| `Contract/Services/ProcurementContractAddendumService.cs` | Baru | `ProcurementContractAddendumService` (daftar, detail, riwayat, buat, ubah, ajukan, tarik, sinkron ulang, penerap); `ProcurementAddendumReadModel` (label, opsi, proyeksi daftar; dipakai detail kontrak); `ContractAddendumWorkflowStatusApplier` |
| `Contract/DTOs/AddendumDtos.cs` | Baru | `AddendumQuery`, `CreateAddendumRequest`, `UpdateAddendumRequest`, `AddendumItemRequest`, `SubmitAddendumRequest`, `WithdrawAddendumRequest`, `AddendumFilterMetadataResponse`, `AddendumListItem`, `AddendumResponse` beserta DTO barang, tahap, termin, dan pratinjau komitmen |
| `Contract/Services/ProcurementContractService.cs` | Diubah | Helper validasi dan penerapan tahap/termin dibuka `internal` agar addendum memakai aturan yang sama; `GetByIdAsync` mengisi `Addenda`. Perilaku kontrak tidak berubah |
| `Contract/DTOs/ContractDtos.cs` | Diubah | `ContractResponse.Addenda` |
| `Common/Services/ProcurementApprovalTimelineService.cs` | Diubah | Cabang `ProcurementDocumentTypes.ContractAddendum` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi service dan penerap status addendum |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** 10 endpoint baru sesuai `PBJ-KP-API` 1.0; detail kontrak mendapat properti `addenda`. Selisih ada di bagian 7.
- **`Common`:** satu cabang linimasa. Cabang jenis dokumen lain tidak berubah; regresi linimasa diuji di bagian 5.1.
- **Database:** tanpa migration. Penerapan memakai tabel yang sudah ada (kontrak, barang, tahap, termin, jejak jadwal, komitmen).
- **Keamanan:** resource `ProcurementContractAddendum` dengan aksi `Read`, `Create`, `Update`, `Submit` akan muncul di layar
  Akses Role sesudah backend dijalankan ulang. Admin perlu mencentangnya untuk Tim Pengadaan sesuai `PBJ-KP-PERM` bagian 4.
  Definisi `Wfl` `PBJ-KTR-ADD` beserta langkah bersyarat `PBJ_OVER_BUDGET` perlu diaktifkan admin sebelum addendum dapat diajukan.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Contract Addendum

Base URL: `/api/v1/corporate/procurement-management/procurement-contract-addenda`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi periode, status, jenis perubahan, ukuran halaman | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumFilterMetadataResponse>` | 200 |
| `GET` | `/` | Perubahan Kontrak (menu 7) | `ProcurementContractAddendum : Read` | `AddendumQuery` | `ApiResponse<PagedResult<AddendumListItem>>` | 200, 422 (`PBJ-VAL-094`) |
| `POST` | `/` | Buat addendum draf dari kontrak `ACTIVE` | `ProcurementContractAddendum : Create` | `CreateAddendumRequest` | `ApiResponse<AddendumResponse>` | 201, 400, 403, 404, 409 (`160`, `168`), 422 (`164`..`166`, `169`, `170`) |
| `GET` | `/{id}` | Detail: sekarang vs usulan, pratinjau komitmen, galat penerapan | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf (`DRAFT`/`RETURNED`) | `ProcurementContractAddendum : Update` | `UpdateAddendumRequest` | `ApiResponse<AddendumResponse>` | 200, 400, 403, 404, 409 (`090`, `160`), 422 |
| `POST` | `/{id}/submit` | Ajukan ke `PBJ-KTR-ADD`; `isOverBudget`; nomor `ADD` | `ProcurementContractAddendum : Submit` | `SubmitAddendumRequest` + header `Idempotency-Key` | `ApiResponse<AddendumResponse>` | 200, 404, 409 (`090`, `091`, `160`), 422 (`164`..`166`, `169`, `170`) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan (pemohon) | `ProcurementContractAddendum : Submit` | `WithdrawAddendumRequest` | `ApiResponse<AddendumResponse>` | 200, 400, 403, 404, 409 (`090`, `160`) |
| `GET` | `/{id}/approval` | Linimasa persetujuan | `ProcurementContractAddendum : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` yang belum diterapkan | `ProcurementContractAddendum : Submit` | — | `ApiResponse<AddendumResponse>` | 200, 404, 409 (`160`) |
| `GET` | `/{id}/history` | Riwayat addendum | `ProcurementContractAddendum : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

**`AddendumQuery`** (query string): `search` (nomor addendum, alasan, nomor kontrak, PO, paket, vendor), `status`, `changeType`
(`VALUE`/`TIME`/`SCOPE`), `contractId`, `startDate`, `endDate`, `customPeriod`, `pageNumber` (bawaan 1), `pageSize` (1–100, bawaan 25).
Periode = tanggal addendum dibuat; urutan terbaru dulu.

**`CreateAddendumRequest`** — contoh addendum nilai (kunjungan 12 → 13, termin ditambah):

```json
{
  "contractId": "6f0c…",
  "changesValue": true,
  "changesTime": false,
  "changesScope": false,
  "reason": "Tambahan satu kunjungan pemeliharaan untuk ruang ICU baru",
  "items": [{ "contractItemId": "a12e…", "newQuantity": 13 }],
  "stages": null,
  "terms": [
    { "termNo": 1, "plannedDate": "2027-03-31", "amount": 60000000, "conditionType": "BAST_COUNT", "conditionBastCount": 6 },
    { "termNo": 2, "plannedDate": "2027-12-31", "amount": 70000000, "conditionType": "BAST_COUNT", "conditionBastCount": 13 }
  ]
}
```

Bagian yang tidak diisi (`stages: null` di contoh) disalin dari kontrak, sehingga addendum waktu cukup mengisi `newEndDate` dan tahap
yang digeser. Contoh di atas hanya lolos untuk kontrak barang. Pada kontrak jasa, Σ nilai tahap wajib sama dengan nilai usulan, dan
syarat "BAST ke-13" butuh 13 tahap. Karena itu `stages` harus dikirim dengan tahap ke-13 senilai Rp 10 juta; bila tidak, ditolak
422 `PBJ-VAL-165` atau `166`.

**`UpdateAddendumRequest`**: field yang sama tanpa `contractId`, ditambah `expectedRowVersion`. Barang yang tidak disebut tetap memakai
usulan tersimpan; `stages`/`terms` yang `null` tetap memakai usulan tersimpan.

**`SubmitAddendumRequest`**: `{ "expectedRowVersion": "…" }` dengan header `Idempotency-Key`.
**`WithdrawAddendumRequest`**: `{ "expectedRowVersion": "…", "reason": "…" }` (alasan opsional, maks. 500).

Respons `AddendumResponse` (ringkas): `addendumNumber` "ADD-000001", `status` "PENDING_APPROVAL", `statusLabel` "Menunggu
Persetujuan", `changeTypeLabel` "Nilai", `currentValue` 120000000, `proposedValue` 130000000, `valueDifference` 10000000,
`isOverBudget` true, `items[]` (kuantitas sekarang/diterima/baru, harga, nilai, `isChanged`), `currentStages`/`proposedStages`,
`currentTerms`/`proposedTerms`, `commitmentPreview` (per tahun anggaran × unit × kategori × sumber dana: nilai sekarang, nilai baru,
sisa pagu, `exceeds`, `hasBudgetLine`), `applyError` (bila disetujui tetapi belum dapat diterapkan), `canViewPrice`, `rowVersion`.
Tanpa `ReadPrice`, semua nilai uang dan `commitmentPreview` bernilai `null`.

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (7 berkas) | `PASS`, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` (9 Desember 2026) |
| Review kode mandiri | Tiga cacat ditemukan dan diperbaiki sebelum build: `catch (DbUpdateException)` umum yang akan menyamarkan pelanggaran CHECK sebagai 090; `ChangeTracker.Clear()` pada jalur unique violation yang akan membuang perubahan `Wfl`; daftar status berjalan diubah ke array agar dapat diterjemahkan EF ke SQL |
| Build | `dotnet build` dijalankan **pengguna** 9 Desember 2026 (DLL 10:05). Agent tidak menjalankan build |
| Uji API run 1 (`20261209101958`) | **25/26 `PASS`**. Satu `FAIL` karena asersi skrip salah (bagian 5.2). Backend dijalankan agent dengan `dotnet run --no-build` dari build pengguna di `https://localhost:7184` |
| Uji API run 2 (`20261209102532`) | **26/26 `PASS`** sesudah asersi diperbaiki dan buktinya dirinci, rincian bagian 5.3. Backend lalu dihentikan |
| Log backend | 0 galat dari Pengadaan. Ada 2 galat `InvalidOperationException: HumanResource:AttendanceScheduler:SystemActorUserId belum dikonfigurasi.` dari penjadwal absensi modul HR; konfigurasi lingkungan, tidak terkait task ini |
| Pembersihan | Hapus lunak `cleanup_kp010.py` (uji kering lalu apply) untuk run 1 dan 2. Per run: 4 addendum (8 barang addendum), 1 kontrak beserta tahap, termin, unit, dan 1 jejak jadwal, 2 pemeriksaan, 2 BAST, 1 paket beserta turunannya, 2 PR, 2 pagu, 2 komitmen, 2 barang katalog, 2 supplier, 83 policy, 8 pegawai/jabatan, 4 unit (kode `-DEL-<run>`), 8 akun dinonaktifkan dan dikunci. Sesudahnya 0 addendum, 0 kontrak, 0 unit, 0 akun aktif, 0 komitmen aktif pada pagu uji, 0 matriks `UJI-KP010` hidup, 0 alasan tolak uji aktif; enam definisi `Wfl` (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`, `PBJ-KTR-ADD`) kembali `Draft`/nonaktif |

### 5.1 Skenario uji runtime

Skrip `kp010_rt.py` (fixture lewat API SuperAdmin, pola `BE-PBJ-KP-008`/`009`; SQL hanya `SELECT`). Unit IGD, Rawat Inap, Pengadaan,
Lain; delapan akun berjabatan dengan policy Akses Role. Paket barang: kursi roda 15 (IGD 10 + Rawat Inap 5) dan tongkat 5 (IGD),
penawaran V1 Rp 2.707.500 dan Rp 380.000 per unit, nilai Rp 42.512.500. Pagu IGD Rp 200 juta; pagu Rawat Inap sengaja ketat
(Rp 14,3 juta) supaya kenaikan 10% melewati sisanya. Kontrak dua tahap (tongkat, lalu kursi roda) dan dua termin (BAST ke-1, BAST ke-2)
disetujui lewat `PBJ-KTR`. Pemeriksaan I1: tongkat 5 diterima. Matriks `Wfl` uji `PBJ-KTR-ADD`: langkah 01 dan langkah bersyarat 02
`PBJ_OVER_BUDGET`, `SpecificUser` fallback (bukan nilai SOP).

| Aktor | Akses | Peran dalam uji |
| --- | --- | --- |
| `proc` (Pengadaan) | `ProcurementContractAddendum` Read/Create/Update/Submit; `ProcurementContract` + `ReadAllUnits`, `ReadPrice` | Penyusun addendum nilai, lingkup, ditolak |
| `staf` (IGD) | `ProcurementContractAddendum` Read/Create/Update/Submit; `ProcurementContract : Read` tanpa `ReadPrice` | Penyusun addendum waktu; uji `AT-KP-50` |
| `lain` (unit lain) | `ProcurementContractAddendum` Read/Create | Di luar cakupan |
| `pem` (IGD) | `ProcurementInspection` Read/Create/Cancel | Pemeriksa (BAST) |
| `appr` (Pengadaan) | `ApprovalInbox` | Penyetuju `Wfl` |

### 5.2 Run 1 (9 Desember 2026, `20261209101958`) — 25/26

Seluruh skenario sama dengan run 2 dan 25 di antaranya `PASS`. `AT-KP-35a` tercatat `FAIL` karena skrip mengharapkan status instance
`Wfl` "Approved", padahal engine menulis "Completed" sesudah langkah terakhir disetujui. Penerap memetakan keduanya ke `APPROVED`
(`ToAddendumStatus`), dan butir lain pada cek itu sesuai harapan: tetap Menunggu Persetujuan, `applyError` terisi, riwayat
`APPLY_FAILED` 1 → 1 sesudah sinkron ulang. Galat skrip, bukan kode task. Karena cek gabungan itu juga memuat "kontrak dan komitmen tidak
berubah" yang tidak tercetak, asersi diperbaiki dan buktinya dirinci, lalu skrip dijalankan ulang (run 2).

### 5.3 Hasil uji runtime run 2 (9 Desember 2026, `20261209102532`) — 26/26 `PASS`

| ID | Skenario | Bukti |
| --- | --- | --- |
| `F-00` | Registry akses | `ProcurementContractAddendum` satu `SysControllerAccess` di `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`; aksi `Read` (Read), `Create` (Create), `Update` (Update), `Submit` (Update) |
| `F-01`, `F-02` | Fixture | PKT-000055 `ORDERED` Rp 42.512.500, kursi roda dari dua sumber (10 + 5); SPK-000012 `ACTIVE`; komitmen penetapan IGD Rp 28.975.000 + Rawat Inap Rp 13.537.500 = nilai kontrak; PMR-000016 tongkat 5 |
| `K10-01` | Metadata | Lima status (Draf … Ditolak); jenis Nilai/Waktu/Lingkup; periode; ukuran halaman |
| `K10-02a` | Kontrak masih Draf | 409 `PBJ-VAL-160` "Addendum hanya dapat dibuat untuk kontrak berjalan; kontrak ini berstatus Draf." |
| `K10-02` | Buat: isian salah, izin, cakupan | Delapan isian salah 400 (alasan, tanggal akhir, barang di luar kontrak, ganda, negatif, harga 0, tanpa kontrak); `staf` mengisi harga 403 dan termin 403; `lain` 404; kontrak acak 404; 0 addendum tersimpan |
| `K10-03` | Tanpa jenis perubahan | 422 `PBJ-VAL-169` "Addendum tidak mengubah apa pun." |
| `AT-KP-30` | Harga +10% tanpa menyesuaikan termin | 422 `PBJ-VAL-166` "Jumlah termin Rp 42.512.500 harus sama dengan nilai Rp 46.763.750." |
| `AT-KP-33` | Tongkat 3 padahal 5 sudah ber-BAST | 422 `PBJ-VAL-170` "…Tongkat…: sudah diterima 5; kuantitas baru tidak boleh lebih kecil." |
| `AT-KP-34a` | Addendum kedua saat A1 draf | 409 `PBJ-VAL-168` "Masih ada addendum draf (belum bernomor) yang berjalan." |
| `K10-04` | Ajukan isi yang sama dengan kontrak | 422 `PBJ-VAL-169`; tetap Draf tanpa nomor |
| `K10-05a` | Ubah draf | Versi lama 409 `090`; harga tanpa `ReadPrice` 403; jadi addendum Waktu: akhir 30-06-2027, tahap 2 dari 29-12-2026 ke 18-01-2027 → 200 |
| `AT-KP-50a` | `staf` membuka A1 | `canViewPrice: false`; nilai, harga, termin, pratinjau `null`; tidak ada angka ≥ 1.000 di respons mentah |
| `K10-06` | Ajukan A1 | ADD-000005 Menunggu Persetujuan, `isOverBudget: false`, `Wfl` hanya langkah `PBJ-KTR-ADD-01`; `Idempotency-Key` sama → 200, 1 instance |
| `AT-KP-34b` | Saat A1 menunggu | Addendum kedua 409 `168` "Masih ada addendum ADD-000005 yang berjalan."; ubah 409 `160`; tarik oleh `proc` 403 "Hanya pengaju yang dapat menarik pengajuan addendum ini."; tarik oleh `staf` → Draf, nomor tetap |
| `K10-07` | Dikembalikan | Ajukan ke-2 → dikembalikan penyetuju → Dikembalikan; diubah; ajukan ke-3 → Menunggu Persetujuan, ADD-000005 |
| `K10-08` | A1 disetujui | Disetujui; akhir kontrak 31-05-2027 → 30-06-2027; jejak jadwal tahap 2 sumber `ADDENDUM` beralasan "Addendum ADD-000005: …"; nilai dan komitmen tetap; riwayat `CREATE`, `UPDATE`, `SUBMIT`, `WITHDRAW`, `SUBMIT`, `WF_RETURNED`, `UPDATE`, `SUBMIT`, `WF_APPROVED`; riwayat kontrak `UPDATE` "Addendum ADD-000005 disetujui dan diterapkan." |
| `K10-09` | Addendum nilai V1 (+10% harga, termin disesuaikan) | Nilai usulan Rp 46.763.750, selisih Rp 4.251.250; pratinjau: IGD Rp 28.975.000 → Rp 31.872.500, sisa Rp 171.025.000, tidak melewati; Rawat Inap Rp 13.537.500 → Rp 14.891.250, sisa Rp 762.500, **melewati** |
| `AT-KP-50` | `staf` membuka V1, daftar, dan detail kontrak | `canViewPrice: false`; 0 nilai uang yang dikenal di respons mentah; detail kontrak memuat 2 addendum tanpa nilai |
| `AT-KP-31` | Ajukan V1 | ADD-000006 `isOverBudget: true`; instance `Wfl` memuat `PBJ-KTR-ADD-01` dan `PBJ-KTR-ADD-02` (bersyarat) |
| `AT-KP-32` | V1 disetujui (dua langkah) | Kontrak Rp 42.512.500 → Rp 46.763.750; komitmen IGD Rp 28.975.000 → Rp 31.872.500 dan Rawat Inap Rp 13.537.500 → Rp 14.891.250 (tepat ×1,1); Σ komitmen aktif = nilai kontrak; termin diganti: Rp 2.090.000 "Syarat terpenuhi" (BAST ke-1 sudah ada), Rp 44.673.750 Direncanakan |
| `K10-10` | R1 ditolak | ADD-000007 Ditolak; kontrak sama persis (nilai, akhir, versi data); ubah sesudahnya 409 `160` |
| `AT-KP-35a` | S1 (kursi 15 → 12) diajukan, lalu BAST kursi 15 dicatat (PMR-000017), lalu disetujui | Instance `Wfl` Completed; addendum **tetap Menunggu Persetujuan**; `applyError` "Addendum disetujui tetapi belum dapat diterapkan: …Kursi roda…: sudah diterima 15; kuantitas baru tidak boleh lebih kecil."; riwayat `APPLY_FAILED` 1; kontrak, barang, dan komitmen tidak berubah; sinkron ulang → tetap menunggu, `APPLY_FAILED` tetap 1 |
| `AT-KP-35b` | Pemeriksaan PMR-000017 dibatalkan, lalu sinkron ulang | ADD-000008 Disetujui; kursi 12, tahap 2 = 12; nilai Rp 37.829.000; komitmen IGD Rp 25.916.000 + Rawat Inap Rp 11.913.000 = nilai kontrak; termin Rp 2.090.000 terpenuhi, Rp 35.739.000 Direncanakan |
| `K10-11` | Daftar menu 7 | 4 addendum terbaru dulu; Disetujui 3; Ditolak 1; Waktu 2; Nilai 1; Lingkup 1; per kontrak + `today` 4; cari nomor 1; halaman 2 dari 4; periode salah 422 `PBJ-VAL-094`; `lain` 0 baris, detail/riwayat/linimasa 404, sinkron 403; id acak 404 |
| `K10-12` | Linimasa dan detail kontrak | Linimasa V1 Completed dengan 2 langkah; regresi linimasa kontrak dan pagu 200; detail kontrak memuat 4 addendum |

### 5.4 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| `AT-KP-35` dengan pemicu "garis pagu unit belum ada" | Tidak dapat terjadi lewat API. Kontrak hanya dibuat dari penetapan yang sudah diterapkan, dan penetapan baru diterapkan bila **semua** garis pagu unitnya ada. Addendum memakai garis yang sama (barang baru dilarang), dan garis keturunan pagu tetap ada walau pagu direvisi. Membuang garis pagu lewat SQL tidak diizinkan | Mekanisme yang sama (`APPLY_FAILED` → tetap menunggu → sinkron ulang → Disetujui) dibuktikan dengan pemicu BAST (`AT-KP-35a`, `35b`). Pesan galat `ReallocateCommitmentAsync` saat garis belum ada sudah diuji di `BE-PBJ-PS-017` (`AT-PS-46`). Ditawarkan ke pemilik sebagai catatan matriks uji (bagian 8) |
| Kontrak tidak lagi `ACTIVE` saat disetujui | Kontrak baru bisa selesai/diputus lewat `BE-PBJ-KP-011` | Review kode `ApplyApprovalAsync`; diuji ulang di `BE-PBJ-KP-011` |
| Tahap jasa ber-BAST tidak boleh dihapus (`165`) | Fixture berupa kontrak barang | Review kode `ValidateProposal` |
| Dua pembuatan addendum serentak | Sulit diatur waktunya lewat API | Index unik parsial `IX_PrcContractAddendum_OpenPerContract` dan pemetaannya ke 409 `168` di `SaveAsync` (review kode) |


## 6. Acceptance criteria dan Definition of Done

| Kriteria | Sumber | Status |
| --- | --- | --- |
| `AT-KP-30` termin belum disesuaikan → 422 `166` | `ValidateProposal` → `ProcurementContractService.ValidateDraft` | `PASS` run 1 dan 2 |
| `AT-KP-31` melewati pagu → langkah bersyarat | `SubmitAsync` (pratinjau → `PBJ_OVER_BUDGET`) | `PASS` run 1 dan 2 |
| `AT-KP-32` disetujui → komitmen proporsional, Σ = nilai baru; termin dan tahap diganti | `ApplyApprovalAsync` + `ReallocateCommitmentAsync` | `PASS` run 1 dan 2 |
| `AT-KP-33` kuantitas < ber-BAST → 422 `170` | `ValidateProposal` | `PASS` run 1 dan 2 |
| `AT-KP-34` addendum kedua → 409 `168` | `EnsureNoRunningAddendumAsync` | `PASS` run 1 dan 2 (draf dan menunggu) |
| `AT-KP-35` tetap menunggu + `APPLY_FAILED`, sinkron ulang → Disetujui | `ApplyApprovalAsync`, `SynchronizeWorkflowAsync` | `PASS` run 2 dengan pemicu BAST (run 1: asersi skrip salah); pemicu "garis pagu belum ada" tidak dapat terjadi lewat API (bagian 5.4) |
| `AT-KP-50` addendum tanpa `ReadPrice` | `BuildResponseAsync`, `ProcurementAddendumReadModel.Finish`, `EnsurePriceInputAllowed` | `PASS` run 1 dan 2 (`AT-KP-50a`, `AT-KP-50`) |
| QBE Strict | 7 berkas | `PASS` |
| Build pengguna | — | Berhasil 9 Desember 2026 |
| Laporan | Berkas ini | Ada |

## 7. Delta terhadap kontrak

| ID | Kontrak | Implementasi | Alasan |
| --- | --- | --- | --- |
| D-1 | `CreateAddendumRequest` tidak menjelaskan bagian yang tidak diisi | Usulan selalu lengkap: barang, tahap, atau termin yang tidak diisi disalin dari kontrak saat dibuat, dan dari usulan tersimpan saat diubah | Validasi `164`..`166` butuh himpunan tahap dan termin utuh; addendum waktu tidak perlu mengirim ulang semua termin |
| D-2 | Kode 400 tidak dirinci | `newEndDate` wajib bila `changesTime`, ditolak bila tidak; barang di luar kontrak 400 (`PBJ-DEC-133`, `D-KP-02` tanpa kode VAL) | Isian tidak konsisten ditolak sebelum aturan bisnis |
| D-3 | `PBJ-VAL-165` tidak menyebut tahap ber-BAST | Tahap jasa yang sudah ber-BAST tidak boleh hilang dari usulan → 422 `165` | BAST jasa menunjuk tahapnya; menghapusnya memutus jejak serah terima |
| D-4 | `PBJ-KP-STATE` hanya menyebut garis pagu sebagai sebab `APPLY_FAILED` | Kontrak tidak lagi `ACTIVE` dan usulan tidak lagi sah (mis. BAST baru melanggar `170`) juga menghasilkan `APPLY_FAILED` | Persetujuan bisa datang berhari-hari sesudah diajukan; terbukti di `AT-KP-35a`. Risiko sisa: pemeriksaan yang dicatat selama addendum pengurangan menunggu persetujuan menahan addendum itu. Jalan keluarnya: batalkan pemeriksaan yang salah lalu sinkron ulang, atau minta addendum dikembalikan lalu disesuaikan. Penarikan tidak tersedia sesudah `Wfl` selesai |
| D-5 | Detail menampilkan "sekarang vs usulan" | Untuk addendum `APPROVED`, "sekarang" adalah kontrak sesudah penerapan, jadi sama dengan usulan | Nilai sebelum penerapan tidak disimpan terpisah, dan cuplikan riwayat tidak boleh memuat nilai uang. Tanggal akhir lama tercatat di riwayat kontrak |
| D-6 | Detail kontrak memuat addendum | `addenda` hanya diisi bila pengguna punya `ProcurementContractAddendum : Read` | Resource berbeda; tanpa izin baca addendum daftar dibiarkan kosong |
| D-7 | `169` "sekurang-kurangnya satu perubahan" | Buat/ubah hanya memeriksa jenis perubahan; isi yang sama persis dengan kontrak baru ditolak saat diajukan | Draf boleh disimpan bertahap sebelum isinya selesai |
| D-8 | Nama DTO `AddendumFilterMetadata` | `AddendumFilterMetadataResponse` | Akhiran `Response` mengikuti pola `ContractFilterMetadataResponse` |
| D-9 | `AddendumQuery` tidak dirinci | Saringan `status`, `changeType`, `contractId` | `contractId` dipakai tab addendum di detail kontrak |
| D-10 | INT bagian 2: addendum disetujui menyesuaikan komitmen | Pratinjau dan realokasi hanya dijalankan bila nilai salah satu barang berubah | Addendum waktu saja tidak mengubah komitmen; `isOverBudget` tetap `false` |
| D-11 | Riwayat kontrak saat addendum diterapkan tidak dirinci | Aksi `UPDATE` dengan alasan "Addendum {nomor} disetujui dan diterapkan." | Tanpa konstanta riwayat baru di `Common` |
| D-12 | — | Status syarat termin dihitung ulang sesudah termin diganti (`PBJ-DEC-135`) | Termin baru dengan syarat "BAST ke-n" yang sudah tercapai langsung "Syarat terpenuhi" |
| D-13 | `withdraw` 200, 403, 404, 409 | Juga 400 (alasan > 500 karakter) | Validasi panjang kolom |

## 8. Catatan penutup

- Seluruh perubahan task ini dan perbaikan `BE-PBJ-KP-009` belum di-commit; commit dilakukan pengguna.
- **Catatan untuk pemilik matriks uji:** premis `AT-KP-35` ("garis pagu unit belum ada" saat addendum disetujui) tidak dapat terjadi
  pada desain sekarang, karena kontrak selalu lahir dari penetapan yang semua garis pagunya ada. Penanganannya tetap dipasang sebagai
  pengaman (pola `PBJ-DEC-094`). Bila pemilik ingin baris `AT-KP-35` di `testing/acceptance-test-matrix.md` diganti pemicu yang dapat
  terjadi (mis. BAST baru melanggar `170`), itu perubahan kontrak uji lewat jalur blueprint, bukan task ini.
- Admin perlu mencentang `ProcurementContractAddendum` di Akses Role dan mengaktifkan definisi `PBJ-KTR-ADD` (jabatan penyetuju
  langkah 01 dan langkah bersyarat 02) sebelum menu Perubahan Kontrak dipakai.
- Task berikut: `BE-PBJ-KP-011` (penyelesaian dan pemutusan) memakai `ProcurementAddendumReadModel.RunningStatuses` untuk aturan
  `PBJ-VAL-168` "tidak ada addendum berjalan", dan menguji ulang penerapan addendum pada kontrak yang tidak lagi `ACTIVE`.
- Tidak ada stage, commit, push, build, atau migration yang dijalankan agent.
