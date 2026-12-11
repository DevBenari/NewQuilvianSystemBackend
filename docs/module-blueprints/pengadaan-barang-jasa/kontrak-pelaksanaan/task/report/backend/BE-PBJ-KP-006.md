# Laporan Perubahan Backend — `BE-PBJ-KP-006`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-006` |
| Judul | Persetujuan kontrak |
| Slice | `MVP-KP1` — persetujuan SPK/kontrak (`KP-02`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-006`, gelombang 5 |
| Trace | `PBJ-DEC-007`, `038`, `097`, `130`; FR-KP-013; `NFR-KP-004` |
| Contract version | `PBJ-KP-API` 1.0 (`submit`, `withdraw`, `approval`, `workflow/synchronize`); `PBJ-KP-STATE` 1.0 bagian 1; `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `091`, `160`, `164`..`166`; arsitektur bagian 8 (`PBJ-KTR`), 9 (penomoran) — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-005` ✅ |
| Klasifikasi | `MEDIUM` — 1 berkas baru, 5 berkas diubah (1 milik `Common`); 4 endpoint baru; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Services/ProcurementContractApprovalService.cs` (baru), `Contract/Services/ProcurementContractService.cs`, `Contract/Controllers/ProcurementContractsController.cs`, `Contract/DTOs/ContractDtos.cs`, `Common/Services/ProcurementApprovalTimelineService.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `7f38b430` (belum di-commit, bersama perubahan `BE-PBJ-KP-005`) |
| Tanggal | 4 Desember 2026 (kode, QBE, build pengguna, uji runtime, pembersihan) |
| Status | ✅ **SELESAI** 4 Desember 2026. QBE Strict `PASS` 6 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime **15/15 `PASS`** (`AT-KP-06`, `07` API, `08`, `Idempotency-Key`, tarik, sinkron ulang, regresi linimasa `Common`); data uji dibersihkan; matriks `Wfl` uji dicabut |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru; kolom persetujuan `PrcContract` sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk service persetujuan, penerap status, DTO, dan endpoint; `TOUCHED LEGACY` untuk `ProcurementApprovalTimelineService` (milik `perencanaan-permintaan`/`Common`, satu cabang `switch`) |
| Arketipe endpoint | **Transaksi ber-lifecycle**: perpindahan status lewat `POST /{id}/submit`, `POST /{id}/withdraw`, `POST /{id}/workflow/synchronize`; baca `GET /{id}/approval`. Tanpa `PATCH /{id}/status` |
| Akses | `[AccessAction]` + `[AccessPermission]` `ProcurementContract : Submit` (ajukan, tarik, sinkron) dan `ProcurementContract : Read` (linimasa). Tarik hanya oleh pemohon instance `Wfl` (kewenangan yang melekat pada data). Penyetuju dari matriks `Wfl`. Tanpa nama peran, unit, atau jabatan di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001`, `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (penerap status dalam transaksi), `QBE-CODE-001`..`003`, `QBE-CODE-005` (nomor `SPK`/`KTR` dialokasikan service lewat `NumberSeriesAllocator`, deret dan prefix milik sub-modul) |
| Hasil checker | QBE Strict `PASS` (6 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026. Uji runtime 15/15 `PASS` |

## 1. Masalah yang diselesaikan

Kontrak draf dari `BE-PBJ-KP-004` belum bisa diajukan, belum bernomor, dan tidak pernah menjadi `ACTIVE`. Akibatnya pemeriksaan,
BAST, monitoring, dan addendum (`BE-PBJ-KP-007`..`011`) tidak punya kontrak berjalan. Task ini menyambungkan kontrak ke mesin
persetujuan bersama (`Wfl`, definisi `PBJ-KTR`). Kontrak diberi nomor `SPK-…`/`KTR-…`, lalu disetujui, dikembalikan, atau ditolak.
Kontrak yang ditolak melepas paketnya agar kontrak baru bisa dicatat (`PBJ-DEC-130`).

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Urutan pemeriksaan ajukan | Cakupan unit (404) → status `DRAFT`/`RETURNED` (409 `PBJ-VAL-160`) → versi data (409 `PBJ-VAL-090`) → data minimum (400) → tanggal tanda tangan (422 `164`) → tahap (422 `165`) → aturan tanggal, jadwal, dan termin yang sama dengan buat/ubah (422 `164`..`166`) | SPK draf tanpa termin → 422 "Jumlah termin Rp 0 harus sama dengan nilai Rp 28.975.000." |
| Data minimum (`PBJ-DEC-128`) | Nomor dokumen fisik, nama dan jabatan penanda tangan kedua pihak, ringkasan ketentuan wajib saat diajukan; yang kosong disebut sekaligus | "Lengkapi data kontrak sebelum mengajukan: nomor dokumen fisik, nama penanda tangan rumah sakit, …, ringkasan ketentuan." |
| Jadwal dan termin wajib saat diajukan | Minimal satu tahap; Σ termin = nilai kontrak (`PBJ-DEC-012`), sehingga tanpa termin jumlahnya Rp 0 | Kursi roda 15 unit tanpa tahap → 422 "Jadwal tidak cocok dengan barang kontrak: belum ada tahap pengiriman." |
| Nomor | Dialokasikan saat pengajuan pertama, sebelum `Wfl` (nomor rujukan kotak masuk). SPK → deret `PBJ_SPK`/`SPK`; kontrak → `PBJ_CONTRACT`/`KTR`; 6 digit, tanpa reset. Pengajuan ulang memakai nomor yang sama | Kontrak Rp 66.500.000 (`KONTRAK_CONTOH`) → `KTR-000001` |
| `Wfl` lebih dulu | Instance dibuat atas nama pengaju; nominal penentu jenjang = nilai kontrak saat ini; tanpa kode kondisi. Definisi tidak aktif → 409 `PBJ-VAL-091`, kontrak tetap `DRAFT` tanpa nomor | `AT-KP-06` |
| Idempoten | Header `Idempotency-Key` yang sama mengembalikan kontrak apa adanya tanpa instance kedua; kunci idempoten `Wfl` `PBJ_CONTRACT:<id>:<ke-n>` menahan pengulangan sesudah kegagalan simpan | Tekan "Ajukan" dua kali → satu instance |
| Diajukan ulang sesudah dikembalikan | Instance `RevisionRequested` lama ditutup (`Cancelled`) lebih dulu, lalu instance baru dibuat | Pengajuan ke-3: instance lama `Cancelled`, nomor tetap `SPK-000002` |
| Tarik | Hanya pemohon instance; rekan unit lain → 403; kontrak kembali `DRAFT`, nomor tetap; riwayat `WITHDRAW` satu kali | "Hanya pengaju yang dapat menarik pengajuan kontrak ini." |
| Hasil `Wfl` (penerap `PBJ_CONTRACT`) | Disetujui → `ACTIVE` + `ApprovedAt`, komitmen pagu tidak berubah (`PBJ-DEC-115`); dikembalikan → `RETURNED` (boleh diubah lagi); ditolak → `REJECTED` final, paket tetap `ORDERED` dan kembali di daftar paket siap kontrak; ditarik → `DRAFT`. Hanya kontrak `PENDING_APPROVAL` yang tertaut ke instance itu yang dipindahkan; pemanggilan ulang tanpa efek | SPK-000002 ditolak → kontrak baru untuk PKT-000043 diterima (201) |
| Pengaju ≠ penyetuju (`PBJ-DEC-007`) | `Wfl` tidak memberi tugas kepada pemohon; pemeriksaan ulang di `ProcurementWorkflowLifecycleHandler` | Pengaju memegang `ApprovalInbox : Approve` tetap tidak punya tugas; menyetujui tugas penyetuju → 404 |
| Sinkron ulang | Membaca ulang status instance `PBJ-KTR` lalu memanggil penerap; kontrak yang belum pernah diajukan → 409 `PBJ-VAL-160` | Kontrak `ACTIVE` disinkronkan → tetap `ACTIVE`, riwayat tidak bertambah |
| Linimasa | `GET /{id}/approval` memakai `ProcurementApprovalTimelineService` dan penyedia akses `PBJ_CONTRACT` (`BE-PBJ-KP-005`): unit lain 404; belum diajukan → `data` kosong | Langkah "Penyetuju SPK/kontrak" |
| Riwayat dan log | `SUBMIT`, `WITHDRAW`, `WF_RETURNED`, `WF_REJECTED`, `WF_APPROVED` dengan id instance; cuplikan dan audit tanpa nilai uang (`PBJ-KP-PERM` bagian 6) | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementPackageApprovalService.cs` (pola persetujuan persiapan paket), `ProcurementAwardService`/`ProcurementPackageAwardsController`
(pola penetapan), `ProcurementApprovalGateway.cs`, `ProcurementWorkflowLifecycleHandler.cs`, `ProcurementApprovalTimelineService.cs`,
`ProcurementDocumentHistoryWriter.cs` (`HasIdempotencyKeyAsync`), `ProcurementWorkflowCodes`, `ProcurementWorkflowDefinitionSeeder`
(`PBJ-KTR` 1 langkah), `ProcurementNumberSeries`, `ProcurementStatuses.Contract`, `BudgetsController` (pola header
`Idempotency-Key`), model `PrcContract`; kontrak `PBJ-KP-API`, `STATE` bagian 1, `VAL`, `PERM`, kamus data bagian 3, arsitektur
bagian 4, 8, 9; `PBJ-DEC-007`, `012`, `038`, `097`, `128`..`130`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Services/ProcurementContractApprovalService.cs` | Baru | `ProcurementContractApprovalService` (ajukan, tarik, sinkron ulang, penerap status, pemetaan status `Wfl` → kontrak, alokasi nomor); `ContractWorkflowStatusApplier` (`IProcurementWorkflowStatusApplier` untuk `PBJ_CONTRACT`) |
| `Contract/Services/ProcurementContractService.cs` | Diubah | `ValidateForSubmissionAsync` (validasi ulang draf saat diajukan); `IsInScopeAsync` dan `CanViewPriceAsync` dibuka untuk service persetujuan; `ValidateDraft` mendapat parameter `requireTerms` |
| `Contract/Controllers/ProcurementContractsController.cs` | Diubah | Endpoint `submit`, `withdraw`, `approval`, `workflow/synchronize`; injeksi service persetujuan dan linimasa |
| `Contract/DTOs/ContractDtos.cs` | Diubah | `SubmitContractRequest`, `WithdrawContractRequest` |
| `Common/Services/ProcurementApprovalTimelineService.cs` | Diubah | Cabang `PBJ_CONTRACT` → `PrcContract.WorkflowInstanceId` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi service persetujuan dan penerap status |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** empat endpoint baru sesuai `PBJ-KP-API` 1.0. Selisihnya ada di bagian 7.
- **`Common`:** satu cabang baru di `switch` linimasa; cabang lain tidak berubah (regresi `K6-08`).
- **Database:** tanpa migration. Deret nomor `PBJ_SPK` dan `PBJ_CONTRACT` dibuat `NumberSeriesAllocator` saat pertama dipakai
  (tanpa seeder, pola `BE-PBJ-PS-001` D-6).
- **Keamanan:** pengajuan dan tarik memeriksa cakupan unit kontrak; tarik memeriksa pemohon instance; nilai uang tidak masuk riwayat
  maupun log audit; rincian nilai pada pesan `PBJ-VAL-165`/`166` hanya untuk pemegang `ReadPrice`.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `api/v1/corporate/procurement-management/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/submit` | Ajukan kontrak `DRAFT`/`RETURNED` ke `PBJ-KTR`; nomor `SPK`/`KTR` saat pertama | `ProcurementContract : Submit` | Body `SubmitContractRequest` (`expectedRowVersion`); header `Idempotency-Key` opsional | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `091`, `160`), 422 (`164`..`166`) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan yang belum diputus (hanya pengaju) | `ProcurementContract : Submit` | Body `WithdrawContractRequest` (`expectedRowVersion`, `reason` opsional maks. 500) | `ApiResponse<ContractResponse>` | 200, 403, 404, 409 (`090`, `160`) |
| `GET` | `/{id}/approval` | Linimasa persetujuan `Wfl` kontrak; `data` kosong bila belum diajukan | `ProcurementContract : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` yang belum diterapkan | `ProcurementContract : Submit` | — | `ApiResponse<ContractResponse>` | 200, 404, 409 (`160`) |

Contoh ajukan:

```http
POST /api/v1/corporate/procurement-management/procurement-contracts/{id}/submit
Idempotency-Key: 2f0c1d6e-7a3b-4c11-9e55-0b8a4d2c9f10
Content-Type: application/json

{ "expectedRowVersion": "5d6c0e7a-1b2f-4c3d-8e9f-a0b1c2d3e4f5" }
```

Jawaban 200: `status: "PENDING_APPROVAL"`, `contractNumber: "SPK-000002"`, `submissionCount: 1`, `workflowInstanceId: "…"`.
Saat `PBJ-KTR` tidak aktif: 409, `errors.code: "PBJ-VAL-091"`, "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.".

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (6 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat dilaporkan (analisis IDE tidak menjamin berkas sudah diperiksa penuh) |
| Build | `dotnet build` dijalankan **pengguna** 4 Desember 2026, dilaporkan berhasil. Agent tidak menjalankan build |
| Uji API | **15/15 `PASS`** — `kp006_rt.py` terhadap `https://localhost:7184`, `QuilvianNewDevSukma`, run `20261204144247`; rincian bagian 5.2. Backend yang melayani adalah instance yang sudah berjalan di port 7184 dari build pengguna; `dotnet run --no-build` yang dicoba agent berhenti karena port sudah dipakai (`address already in use`). Aksi `Submit` terdaftar dan keempat endpoint baru menjawab, jadi instance itu memuat kode task ini |
| Pembersihan | Hapus lunak `cleanup_kp006.py` (dry run lalu apply): 3 kontrak beserta 3 unit, 6 barang, 6 tahap, 9 barang tahap, 6 termin; 3 lampiran; 2 paket beserta turunannya (2 penetapan, 2 komitmen pagu, 2 RFQ, 4 penawaran, 8 baris penawaran); PR beserta 4 baris; 1 pagu; 4 barang katalog; 2 supplier beserta profil; 63 policy; 7 pegawai/jabatan; 3 unit; 7 akun dinonaktifkan dan dikunci. Sesudahnya 0 kontrak uji hidup dan 0 akun uji aktif |
| Konfigurasi `Wfl` | Matriks uji (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`) dihapus lewat API; kelima definisi kembali `Draft`/nonaktif; 0 matriks uji hidup. Alasan tolak uji `PBJ_CONTRACT` dihapus (0 hidup). Aturan `SPK_CONTOH`/`KONTRAK_CONTOH` tidak disentuh (tetap aktif) |

### 5.1 Rencana uji runtime

Fixture lewat API SuperAdmin (pola `BE-PBJ-KP-005`): unit IGD, Pengadaan, Lain; tujuh akun berjabatan dengan policy Akses Role.

| Aktor | Akses | Peran dalam uji |
| --- | --- | --- |
| `proc` (Pengadaan) | `ProcurementContract` Read/Create/Update/Submit/ReadAllUnits/ReadPrice; `ApprovalInbox` Read/Approve | Pengaju |
| `appr` (Pengadaan) | `ApprovalInbox` Read/Approve/Reject/RequestRevision; `ProcurementContract` Read/ReadAllUnits | Penyetuju (matriks `SpecificUser`) |
| `staf` (IGD) | `ProcurementContract` Read/Submit | Rekan dalam cakupan, bukan pengaju |
| `pem` (IGD) | `ProcurementContract : Read` | Tanpa izin ajukan |
| `lain` (unit lain) | `ProcurementContract` Read/Submit | Di luar cakupan |

Paket `P_SPK` (kursi roda 10 + tongkat 5, metode Penunjukan Langsung) dan `P_KTR` (troli 20 + kasur 20, Penunjukan Langsung di
luar rentang dengan alasan) dibawa sampai `ORDERED`.

### 5.2 Hasil uji runtime (4 Desember 2026, run `20261204144247`)

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00` | `PASS` | Aksi `ProcurementContract`: Create, Read, ReadAllUnits, ReadPrice, Submit, Update; semuanya di modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` |
| `F-01` | `PASS` | PKT-000043 `ORDERED`, penetapan Rp 28.975.000; PKT-000044 `ORDERED`, penetapan Rp 66.500.000 |
| `K6-01` | `PASS` | Kontrak K1 (draf hanya tanggal mulai/akhir): `pem` → 403; `lain` → 404; versi basi → 409 `PBJ-VAL-090`; → 400 "Lengkapi data kontrak sebelum mengajukan: nomor dokumen fisik, nama penanda tangan rumah sakit, jabatan penanda tangan rumah sakit, nama penanda tangan penyedia, jabatan penanda tangan penyedia, ringkasan ketentuan."; sesudah data minimum → 422 `PBJ-VAL-164` "Tanggal kontrak tidak sah: tanggal tanda tangan belum diisi."; sesudah tanggal → 422 `PBJ-VAL-165` "… belum ada tahap pengiriman."; sesudah tahap → 422 `PBJ-VAL-166` "Jumlah termin Rp 0 harus sama dengan nilai Rp 28.975.000."; K1 tetap `DRAFT`, tanpa nomor, `submissionCount` 0 |
| `AT-KP-06` | `PASS` | `PBJ-KTR` tidak aktif → 409 `PBJ-VAL-091` "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator."; K1 `DRAFT`, tanpa nomor, 0 instance `Wfl`. Deret `PBJ_SPK` naik 0 → 1 (`SPK-000001` terpakai; bagian 7 D-4) |
| `K6-02` | `PASS` | Ajukan → 200 `PENDING_APPROVAL`, `SPK-000002`, `submissionCount` 1; `Idempotency-Key` sama (versi lama) → 200, instance sama; 1 instance di DB; kunci lain → 409 `PBJ-VAL-160`; ubah saat menunggu → 409 `PBJ-VAL-160`; riwayat `SUBMIT` 1 |
| `AT-KP-08` | `PASS` | Instance K1 hanya punya tugas untuk `appr` (`Available`); 0 tugas untuk `proc`; `proc` menyetujui tugas `appr` → 404 "Approval assignment tidak ditemukan pada inbox user login."; K1 tetap `PENDING_APPROVAL` |
| `K6-03` | `PASS` | `GET /{id}/approval`: `proc` 200, instance K1 `InProgress`, langkah "Penyetuju SPK/kontrak"; `pem` 200; `lain` 404 |
| `K6-04` | `PASS` | Tarik oleh `staf` → 403 "Hanya pengaju yang dapat menarik pengajuan kontrak ini."; versi basi → 409 `PBJ-VAL-090`; `proc` → 200 `DRAFT`, nomor tetap `SPK-000002`; instance `Withdrawn`; riwayat `WITHDRAW` tepat 1 |
| `AT-KP-07a` (dikembalikan) | `PASS` | Ajukan ke-2 → `submissionCount` 2, nomor sama; `appr` minta revisi → K1 `RETURNED`, riwayat `WF_RETURNED`; ubah K1 `RETURNED` → 200; ajukan ke-3 → `PENDING_APPROVAL`, `submissionCount` 3, nomor `SPK-000002`; instance: `Withdrawn`, `Cancelled` (ditutup sebelum ajukan ulang), `InProgress` |
| `AT-KP-07b` (ditolak) | `PASS` | `appr` tolak → K1 `REJECTED`, riwayat `WF_REJECTED`; PKT-000043 tetap `ORDERED` dan muncul lagi di `orderable-packages`; ubah dan ajukan K1 → 409 `PBJ-VAL-160`; kontrak baru K2 untuk paket yang sama → 201 |
| `K6-05` | `PASS` | K2 belum diajukan: sinkron ulang → 409 `PBJ-VAL-160` "Kontrak belum pernah diajukan ke persetujuan."; linimasa → 200 `data` kosong |
| `AT-KP-07c` (disetujui, SPK) | `PASS` | K2 diajukan → `SPK-000003`; disetujui → `ACTIVE`, `approvedAt` terisi, riwayat `CREATE`, `SUBMIT`, `WF_APPROVED`; komitmen pagu penetapan Rp 28.975.000 aktif sebelum dan sesudah (tidak berubah) |
| `K6-06` | `PASS` | K3 untuk PKT-000044 → jenis `CONTRACT`; diajukan → `KTR-000001`; disetujui → `ACTIVE`; sinkron ulang → 200 `ACTIVE`, riwayat tidak bertambah |
| `K6-07` | `PASS` | Arsip (`PBJ-DEC-142`): unggah `JAMINAN` ke K3 `ACTIVE` → 200; unggah ke K1 `REJECTED` → 409 "Dokumen sudah final; lampiran tidak dapat diubah."; buat kontrak lagi untuk PKT-000043 yang punya K2 `ACTIVE` → 409 `PBJ-VAL-162` "Paket ini sudah punya kontrak SPK-000003." |
| `K6-08` | `PASS` | Regresi linimasa `Common`: penetapan, persiapan paket, dan pagu → 200 dengan instance (`Completed`) |

### 5.3 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Kegagalan simpan sesudah `Wfl` berhasil (pengulangan memakai instance yang sama lewat kunci idempoten `Wfl`) | Butuh kegagalan basis data buatan | Review kode: urutan "`Wfl` dulu, baru status" dan kunci `PBJ_CONTRACT:<id>:<ke-n>` sama dengan `ProcurementApprovalGateway` yang sudah teruji di `BE-PBJ-PS-008` |
| Kegagalan alokasi nomor (409 `PBJ-VAL-160` "Nomor kontrak gagal dibuat") | Butuh kegagalan deret buatan | Review kode `AllocateNumberAsync` |
| Jasa: tahap tanpa uraian/nilai saat diajukan | Fixture hanya barang; aturan jasa sama dengan buat/ubah dan sudah teruji di `BE-PBJ-KP-004` | `ValidateForSubmissionAsync` memanggil `ValidateDraft` yang sama |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-KP-06`: definisi tidak aktif → 409 `PBJ-VAL-091`, status tetap `DRAFT` | `PASS` | Bagian 5.2 `AT-KP-06` |
| `AT-KP-07` (API): disetujui, dikembalikan, ditolak; sesudah ditolak kontrak baru untuk paket yang sama diterima | `PASS` | `AT-KP-07a`, `07b`, `07c`, `K6-06`. Bagian layar milik `FE-PBJ-KP-003` |
| `AT-KP-08`: pengaju tidak mendapat tugas | `PASS` | Bagian 5.2 `AT-KP-08` |
| Ajukan ulang dengan `Idempotency-Key` sama tidak membuat instance kedua (`NFR-KP-004`) | `PASS` | Bagian 5.2 `K6-02` |
| Verifikasi: uji API dan DB; matriks `Wfl` uji `PBJ-KTR` dipasang lalu dicabut | Terpenuhi | Bagian 5 baris Konfigurasi `Wfl` |
| Regresi linimasa paket dan penetapan (risiko kartu) | `PASS` | `K6-08` |
| DoD: build | Terpenuhi | Build pengguna 4 Desember 2026 |
| DoD: data uji dibersihkan | Terpenuhi | Bagian 5 baris Pembersihan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | Data minimum yang kosong saat diajukan dijawab **400 tanpa `errors.code`**, semua isian yang kosong disebut sekaligus. Daftar kode `submit` di `PBJ-KP-API` 1.0 belum memuat 400 | `PBJ-KP-VAL` 1.0 hanya memberi kode untuk tanggal tanda tangan kosong (`164`); urutan pemeriksaan `PBJ-KP-VAL` menaruh "isian (400)" sebelum aturan bisnis. Bila pemilik ingin kode tersendiri, perlu amandemen `PBJ-KP-VAL` |
| D-2 | **Ringkasan ketentuan wajib saat diajukan** | `PBJ-DEC-128` menyebutnya bagian data minimum; kamus data bagian 3 tidak menandainya "wajib saat diajukan" seperti kolom lain. Mengikuti keputusan |
| D-3 | Minimal satu tahap dan Σ termin = nilai kontrak **wajib saat diajukan** (tanpa tahap → `165`; tanpa termin → `166` "Rp 0") | `PBJ-KP-STATE` bagian 1 "jadwal dan termin cocok"; `PBJ-DEC-012` (Σ termin = nilai), `129` (jadwal bertahap); `BE-PBJ-KP-004` D-2 menunda pemeriksaan kelengkapan ke task ini |
| D-4 | Pengajuan yang gagal di `Wfl` tetap memakai satu nomor deret | Pola `BE-PBJ-PS-008` D-4: nomor dibutuhkan sebagai nomor rujukan kotak masuk sebelum `Wfl`. Pada uji, `SPK-000001` terpakai oleh `AT-KP-06` |
| D-5 | Pemohon instance `Wfl` = pengguna yang menekan Ajukan, bukan pencatat kontrak (`RecordedByUserId`) | Pola persiapan paket dan penetapan. Bila pencatat dan pengaju orang berbeda, pencatat tidak otomatis terhalang menyetujui; matriks `PBJ-KTR` dari SOP (`PBJ-OQ-019`) yang menentukan penyetuju |
| D-6 | Kegagalan `Wfl` saat menutup instance dikembalikan/menarik, dan kegagalan alokasi nomor, dijawab 409 `PBJ-VAL-160` | Pola `PBJ-VAL-128` pada persiapan paket (kode "status tidak mengizinkan" sub-modul masing-masing) |
| D-7 | Sinkron ulang dan linimasa hanya untuk instance `PBJ-KTR` | Penyelesaian (`PBJ-KTR-SELESAI`) dan pemutusan (`PBJ-KTR-PUTUS`) ditambahkan `BE-PBJ-KP-011`, termasuk pemilihan instance yang sedang berjalan |
| D-8 | Nominal penentu jenjang = nilai kontrak saat ini (`CurrentValue`); tanpa kode kondisi | Arsitektur bagian 8: `PBJ-KTR` satu langkah tanpa kondisi; sebelum addendum, nilai saat ini = nilai penetapan |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | `PBJ-KTR` di lingkungan nyata tetap nonaktif sampai admin mengisi matriks dari SOP (`PBJ-OQ-019`); sampai itu pengajuan dijawab 409 `PBJ-VAL-091` |
| Bukti untuk task lain | `PBJ-VAL-160` (ubah kontrak bukan draf) kini terbukti runtime (`K6-02`, `AT-KP-07b`), yang di `BE-PBJ-KP-004` baru review kode. Jendela arsip `BE-PBJ-KP-005` D-1: `ACTIVE` terbuka dan `REJECTED` terkunci terbukti runtime (`K6-07`); kunci saat `PENDING_APPROVAL` tetap review kode |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-007` (monitoring dan termin) dan `BE-PBJ-KP-008` (pemeriksaan, BAST, NCR awal) — boleh paralel; `FE-PBJ-KP-003` kini tidak lagi menunggu backend |
