# Laporan Perubahan Backend — `BE-PBJ-KP-011`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-011` |
| Judul | Penyelesaian dan pemutusan |
| Slice | `MVP-KP2` — penutupan kontrak (`KP-04`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-011`, gelombang 8 |
| Trace | `PBJ-DEC-120`, `121`, `126`, `127`, `132`; FR-KP-050, 051; `PBJ-AC-041`, `044` |
| Contract version | `PBJ-KP-API` 1.0 §Procurement Contract (`complete`, `terminate`, `approval`); `PBJ-KP-STATE` 1.0 §1 (`COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `COMPLETED`, `TERMINATED`) dan termin `NOT_APPLICABLE`; `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `091`, `160`, `168`, `176`, `177`; `PBJ-KP-PERM` 1.0 (`ProcurementContract : Complete, Terminate`); arsitektur §8 `PBJ-KTR-SELESAI`, `PBJ-KTR-PUTUS` — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-009` ✅, `BE-PBJ-KP-010` ✅ |
| Klasifikasi | `HIGH` — 0 berkas baru, 9 berkas diubah (3 milik `Common`); 2 endpoint baru, 2 endpoint diperluas; dua penerap `Wfl` baru, salah satunya merealokasi komitmen pagu dalam satu transaksi; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Services/ProcurementContractApprovalService.cs`, `Contract/Controllers/ProcurementContractsController.cs`, `Contract/DTOs/ContractDtos.cs`, `Contract/Services/ProcurementContractService.cs`, `Contract/Services/ProcurementContractAddendumService.cs`, `Common/Constants/ProcurementPermissions.cs`, `Common/Constants/ProcurementDocumentHistoryActions.cs`, `Common/Services/ProcurementApprovalTimelineService.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `02e8deff`. Perubahan `BE-PBJ-KP-009`, `BE-PBJ-KP-010`, dan seluruh perubahan task ini belum di-commit |
| Tanggal | 9 Desember 2026 (kode, QBE, build pengguna, uji runtime run 1, perbaikan termin efektif, build ulang, run 2, pembersihan) |
| Status | ✅ **SELESAI** 9 Desember 2026. QBE Strict `PASS` 9 berkas; build pengguna berhasil (run 1: DLL 11:08; sesudah perbaikan: DLL 11:44); uji runtime run 2 **18/18 `PASS`** (`AT-KP-40`..`44`, `AT-KP-43b` termin efektif, `K11-08` kontrak final menolak NCR dan batal pemeriksaan). Run 1 16/16 `PASS`; sesudahnya cacat termin bersyarat tanggal saat diputus (D-10 `BE-PBJ-KP-008`) ditemukan lewat review janji laporan lama, diperbaiki, dan terbukti di run 2 (bagian 5.2–5.3). Dikecualikan dengan alasan (bagian 5.4): `APPLY_FAILED` pemutusan karena garis pagu belum ada tidak dapat terjadi lewat API; penyelesaian dan pemutusan kontrak jasa hanya review kode. Data uji kedua run dibersihkan; definisi `Wfl` kembali nonaktif |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru. Kolom `CompletionWorkflowInstanceId`, `CompletionReason`, `CompletedAt`, `TerminationWorkflowInstanceId`, `TerminationReason`, `TerminatedAt` pada `PrcContract` dan status termin `NOT_APPLICABLE` sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `TOUCHED LEGACY` untuk seluruh berkas. Tambahan terbesar ada di `ProcurementContractApprovalService` (aksi selesaikan, putuskan, penerap, dan dua kelas penerap). `ProcurementContractAddendumService.RunningConflict` dibuka dari `private` ke `internal static` agar pesan `PBJ-VAL-168` sama persis |
| Arketipe endpoint | **Transaksi ber-lifecycle**: `POST /{id}/complete` dan `POST /{id}/terminate` sebagai aksi perpindahan status. Tanpa `PATCH /{id}/status` dan tanpa `DELETE` |
| Akses | Resource `ProcurementContract` mendapat aksi baru `Complete` dan `Terminate` (`AccessType` Update). Argumen `[AccessPermission]` = `ControllerName` dan nama aksi. Cakupan unit lewat `ProcurementContractService.ScopedAsync` (404 di luar cakupan). Penarikan hanya oleh pemohon instance `Wfl` (kepemilikan data, bukan nama peran). Larangan menyetujui pengajuan sendiri tetap ditegakkan `ProcurementWorkflowLifecycleHandler` |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001` (tanpa nilai uang di log dan cuplikan riwayat), `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (satu `SaveChanges` per aksi; pemutusan + realokasi komitmen + termin satu transaksi), `QBE-CODE-001`..`003` |
| Hasil checker | QBE Strict `PASS` (9 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 9 Desember 2026 |

## 1. Masalah yang diselesaikan

Sampai `BE-PBJ-KP-010`, kontrak yang sudah `ACTIVE` tidak punya jalan keluar. Petugas tidak bisa menyatakan kontrak selesai sesudah
semua barang diterima, dan tidak bisa menghentikan kontrak dengan vendor yang wanprestasi. Akibatnya komitmen pagu penetapan tetap
menahan anggaran sebesar nilai kontrak penuh, walaupun sebagian barang tidak akan pernah datang.

Contoh: kontrak 15 kursi roda Rp 41.250.000 untuk IGD (10) dan Rawat Inap (5). Vendor baru mengirim 5 unit lalu berhenti. Rumah sakit
memutus kontrak. Sesudah pemutusan disetujui, komitmen pagu turun menjadi Rp 13.750.000 (nilai 5 unit yang diterima, dibagi ke IGD dan
Rawat Inap sesuai porsi), termin kedua tidak lagi berlaku, dan sisa anggaran kembali bisa dipakai.

Task ini menambah dua aksi pada kontrak `ACTIVE`:

- **Selesaikan** — langsung `COMPLETED` bila semua barang/tahap sudah ber-BAST dan tidak ada NCR kritis terbuka. Bila masih ada NCR
  kritis terbuka, penyelesaian diajukan sebagai pengecualian lewat `PBJ-KTR-SELESAI`.
- **Putuskan** — selalu lewat persetujuan `PBJ-KTR-PUTUS`, alasan wajib.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Urutan pemeriksaan | Cakupan (404) → status `ACTIVE` (409 `PBJ-VAL-160`) → versi data (409 `PBJ-VAL-090`) → alasan (422 `PBJ-VAL-177`) → addendum berjalan (409 `PBJ-VAL-168`) → khusus selesaikan: semua ber-BAST (422 `PBJ-VAL-176`) → NCR kritis terbuka → `Wfl` (definisi belum aktif → 409 `PBJ-VAL-091`, kontrak tetap `ACTIVE`). Isian DTO salah (alasan > 500 karakter) dijawab 400 oleh validasi model sebelum aksi berjalan | — |
| Alasan wajib (`PBJ-VAL-177`) | Alasan kosong atau hanya spasi ditolak pada selesaikan dan putuskan | "Tuliskan alasannya." |
| Addendum berjalan (`PBJ-VAL-168`) | Addendum `DRAFT`, `PENDING_APPROVAL`, atau `RETURNED` menahan penyelesaian dan pemutusan. Pesan memakai `ProcurementContractAddendumService.RunningConflict`, sama dengan addendum | "Masih ada addendum ADD-000009 yang berjalan." / "Masih ada addendum draf (belum bernomor) yang berjalan." |
| Semua ber-BAST (`PBJ-VAL-176`, `PBJ-DEC-121`) | Barang: kuantitas diterima lewat BAST berlaku ≥ kuantitas kontrak, per barang (`ProcurementContractStageTracker.AcceptedByContractItem`). Jasa: semua tahap `DELIVERED`. Pesan merinci yang kurang | "Belum dapat diselesaikan: Kursi roda sisa 5 belum diserahterimakan." / "…: tahap 3 belum diserahterimakan." |
| Selesai langsung (`PBJ-DEC-121`) | Tanpa NCR kritis terbuka (NCR minor terbuka tidak menahan) → `COMPLETED`, `completionReason` dan `completedAt` terisi, riwayat `COMPLETE`. Komitmen pagu tidak berubah | — |
| Pengecualian NCR kritis (`PBJ-DEC-120`) | Ada NCR `CRITICAL` berstatus `OPEN` → `COMPLETION_PENDING_APPROVAL`, instance `PBJ-KTR-SELESAI` tersimpan di `completionWorkflowInstanceId`. Disetujui → `COMPLETED`; NCR tetap terbuka (ditutup lewat menu NCR) | Retur 2 unit masih menunggu vendor, tetapi kontrak tetap ingin ditutup |
| Pemutusan (`PBJ-DEC-126`) | Selalu lewat `PBJ-KTR-PUTUS` → `TERMINATION_PENDING_APPROVAL`, instance di `terminationWorkflowInstanceId` | — |
| Pemutusan disetujui | Satu transaksi: komitmen penetapan per unit = nilai ber-BAST (`ProcurementAwardService.ReallocateCommitmentAsync`) → termin `PLANNED` dinilai dengan status efektif (`ContractMonitoringLabels.EffectiveTermStatus`, D-10 `BE-PBJ-KP-008`): syarat tanggal yang sudah lewat disimpan `CONDITION_MET`, sisanya `NOT_APPLICABLE` → kontrak `TERMINATED`, `terminatedAt` terisi → riwayat `WF_APPROVED` | 5 dari 15 kursi roda (Rp 2.750.000/unit) ber-BAST → komitmen Rp 13.750.000 |
| Nilai ber-BAST per barang | Barang: diterima ≥ kuantitas kontrak → nilai barang tersimpan; selain itu round(diterima × harga satuan, 2). Jasa: Σ nilai tahap `DELIVERED`, dibagi ke barang kontrak sebanding nilai barang, sisa pembulatan ke barang terakhir. Pembagian per unit dikerjakan `ReallocateCommitmentAsync` dengan aturan pembulatan yang sama dengan penetapan | IGD 10 + Rawat Inap 5 → Rp 9.166.666,67 + Rp 4.583.333,33 |
| Baris PR tidak kembali (`PBJ-DEC-127`) | Pemutusan tidak melepas sumber paket dan tidak mengubah status paket (`ORDERED`). Kebutuhan sisa diajukan lewat PR baru | — |
| Gagal diterapkan (`APPLY_FAILED`) | Bila realokasi komitmen gagal (mis. garis pagu belum ada), tidak ada data kontrak, termin, atau komitmen yang berubah; kontrak tetap `TERMINATION_PENDING_APPROVAL`; galat dicatat sekali di riwayat (dedupe terhadap baris terakhir) dan dikembalikan sebagai peringatan sinkronisasi. `POST /{id}/workflow/synchronize` menerapkan ulang (pola `PBJ-DEC-094`) | — |
| Ditolak / dikembalikan / ditarik | Kontrak kembali `ACTIVE`; alasan penyelesaian/pemutusan yang menunggu dikosongkan (tetap terbaca di riwayat); riwayat `WF_REJECTED`, `WF_RETURNED`, atau `WITHDRAW`. Komitmen dan termin tidak berubah | — |
| Pengajuan ulang | Instance yang dikembalikan penyetuju (penyelesaian maupun pemutusan) ditutup lebih dulu (`CloseReturnedAsync`), lalu instance baru dibuat. Urutan pengajuan untuk kunci idempoten `Wfl` dihitung dari riwayat `COMPLETE`/`TERMINATE` yang berujung status menunggu | — |
| Tarik | `POST /{id}/withdraw` kini juga berlaku untuk `COMPLETION_PENDING_APPROVAL` dan `TERMINATION_PENDING_APPROVAL` → kembali `ACTIVE`. Hanya pemohon instance `Wfl` (selain itu 403) | "Hanya pengaju yang dapat menarik pengajuan pemutusan kontrak ini." |
| Status akhir | `COMPLETED` dan `TERMINATED` menolak selesaikan, putuskan, tarik, ajukan, geser jadwal, pemeriksaan, dan addendum dengan 409 `PBJ-VAL-160`. Sinkron ulang pada status akhir → 200 tanpa perubahan | — |
| Linimasa | `GET /{id}/approval?process=CONTRACT|COMPLETION|TERMINATION` (tanpa `process` = `CONTRACT`; huruf besar/kecil bebas; nilai lain 400). Cabang `ContractCompletion` dan `ContractTermination` di `ProcurementApprovalTimelineService` (`Common`) | — |
| Harga tertutup (`PBJ-DEC-131`) | Respons tetap memakai `ContractResponse`; tanpa `ReadPrice` nilai uang `null`. Alasan dan status tetap terbaca. Nilai uang tidak masuk log maupun cuplikan riwayat | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementContractApprovalService.cs` (pola gateway `Wfl`, penerap status kontrak, tarik, sinkron ulang),
`ProcurementContractAddendumService.cs` (`ProcurementAddendumReadModel.RunningStatuses`, `RunningConflict`, pola `APPLY_FAILED`
`BE-PBJ-KP-010`), `ProcurementContractStageTracker` (kuantitas ber-BAST, status tahap), `ProcurementInspectionService` dan
`ProcurementNonConformanceService` (status NCR, tingkat `CRITICAL`), `ProcurementContractService` (cakupan, proyeksi detail, label
status), `ProcurementAwardService.ReallocateCommitmentAsync` (`BE-PBJ-PS-017`), `ProcurementApprovalGateway`,
`ProcurementWorkflowLifecycleHandler`, `IProcurementWorkflowStatusApplier`, `ProcurementApprovalTimelineService`,
`ProcurementDocumentHistoryWriter`; konstanta `ProcurementDocumentTypes.ContractCompletion`/`ContractTermination`,
`ProcurementWorkflowCodes.ContractCompletionDefinition`/`ContractTerminationDefinition`, `ProcurementStatuses.Contract.*`,
`ProcurementStatuses.ContractTerm.NotApplicable` (sudah ada); model `PrcContract`, `PrcContractTerm`, `PrcNonConformance`; kontrak
`PBJ-KP-API`, `PBJ-KP-STATE`, `PBJ-KP-VAL`, `PBJ-KP-PERM`, `PBJ-KP-INT`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Services/ProcurementContractApprovalService.cs` | Diubah | `CompleteAsync`, `TerminateAsync`, `ApplyClosingWorkflowStatusAsync` (penerap selesai/putus), `ApprovalDocumentTypeOf` (pemilih linimasa), `ToClosingHistoryAction`; `WithdrawAsync` dan `SynchronizeWorkflowAsync` mengenal tiga proses; helper nilai ber-BAST, cek BAST lengkap, cek addendum berjalan, penutupan instance dikembalikan; kelas `ContractCompletionWorkflowStatusApplier` dan `ContractTerminationWorkflowStatusApplier` |
| `Contract/Controllers/ProcurementContractsController.cs` | Diubah | `POST /{id}/complete` (aksi `Complete`), `POST /{id}/terminate` (aksi `Terminate`); `GET /{id}/approval` menerima `process` |
| `Contract/DTOs/ContractDtos.cs` | Diubah | `CompleteContractRequest`, `TerminateContractRequest`; `ContractResponse.CompletionWorkflowInstanceId`, `TerminationWorkflowInstanceId` |
| `Contract/Services/ProcurementContractService.cs` | Diubah | Proyeksi detail mengisi dua id instance baru |
| `Contract/Services/ProcurementContractAddendumService.cs` | Diubah | `RunningConflict` dibuka `internal static` |
| `Common/Constants/ProcurementPermissions.cs` | Diubah | `CompleteAction`, `TerminateAction` |
| `Common/Constants/ProcurementDocumentHistoryActions.cs` | Diubah | `Complete` ("COMPLETE"), `Terminate` ("TERMINATE") |
| `Common/Services/ProcurementApprovalTimelineService.cs` | Diubah | Cabang `ContractCompletion` dan `ContractTermination` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi dua penerap status |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** 2 endpoint baru; `withdraw` dan `approval` diperluas; detail kontrak mendapat dua properti. Selisih ada di bagian 7.
- **`Common`:** dua konstanta aksi izin, dua konstanta riwayat, dua cabang linimasa. Cabang jenis dokumen lain tidak berubah; regresi
  linimasa kontrak diuji di skrip (`AT-KP-42a`).
- **Database:** tanpa migration. Kolom penyelesaian/pemutusan dan status termin `NOT_APPLICABLE` sudah ada.
- **Keamanan:** aksi `Complete` dan `Terminate` pada resource `ProcurementContract` akan muncul di layar Akses Role sesudah backend
  dijalankan ulang. Admin perlu mencentangnya untuk Tim Pengadaan sesuai `PBJ-KP-PERM`. Definisi `Wfl` `PBJ-KTR-SELESAI` dan
  `PBJ-KTR-PUTUS` (masing-masing satu langkah, saat ini `Draft`/nonaktif) perlu diaktifkan admin sebelum pengecualian dan pemutusan
  dapat diajukan. Penyelesaian langsung tidak membutuhkan `Wfl`.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `/api/v1/corporate/procurement-management/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/complete` | Selesaikan; langsung `COMPLETED` atau lewat `PBJ-KTR-SELESAI` bila ada NCR kritis terbuka | `ProcurementContract : Complete` | `CompleteContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `091`, `160`, `168`), 422 (`176`, `177`) |
| `POST` | `/{id}/terminate` | Ajukan pemutusan ke `PBJ-KTR-PUTUS` | `ProcurementContract : Terminate` | `TerminateContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `091`, `160`, `168`), 422 (`177`) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan kontrak, penyelesaian, atau pemutusan (pemohon) | `ProcurementContract : Submit` | `WithdrawContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `160`) |
| `GET` | `/{id}/approval` | Linimasa persetujuan; `process` = `CONTRACT` (bawaan), `COMPLETION`, `TERMINATION` | `ProcurementContract : Read` | query `process` | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 400, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` instance yang sesuai status | `ProcurementContract : Submit` | — | `ApiResponse<ContractResponse>` | 200, 404, 409 |

**`CompleteContractRequest`** / **`TerminateContractRequest`** (bentuk sama):

```json
{
  "expectedRowVersion": "5d1c…",
  "reason": "Vendor tidak sanggup mengirim sisa 10 kursi roda; surat peringatan ke-2 tidak dijawab"
}
```

`expectedRowVersion` wajib; `reason` wajib secara bisnis (kosong → 422 `PBJ-VAL-177`), maks. 500 karakter (lebih → 400).

Respons ringkas sesudah pemutusan diajukan: `status` "TERMINATION_PENDING_APPROVAL", `statusLabel` "Menunggu Persetujuan Pemutusan",
`terminationWorkflowInstanceId` "9a0e…", `terminationReason` "Vendor tidak sanggup…", `rowVersion` baru. Sesudah disetujui:
`status` "TERMINATED", `terminatedAt` terisi, `terms[1].status` "NOT_APPLICABLE".

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (9 berkas) | `PASS`, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` (9 Desember 2026). Sesudah perbaikan bagian 5.2: `ProcurementContractApprovalService.cs` `PASS` ulang |
| Diagnostik IDE | 0 galat pada berkas yang diubah, juga sesudah perbaikan bagian 5.2 (9 Desember 2026). Bukan pengganti build |
| Review kode mandiri | Urutan pemeriksaan sesuai `PBJ-KP-VAL`; `Wfl` dipanggil sebelum entity dilacak (pola kontrak/addendum); versi data dan status diperiksa ulang sesudah `Wfl`; penerap memeriksa id instance dan status menunggu yang cocok sebelum menulis |
| Build | `dotnet build` dijalankan **pengguna** dua kali, 9 Desember 2026: DLL 11:08 (run 1) dan DLL 11:44 sesudah perbaikan bagian 5.2 (run 2). Agent tidak menjalankan build |
| Uji API run 2 (`20261209135140`) | **18/18 `PASS`**, rincian bagian 5.3. Backend dijalankan agent dengan `dotnet run --no-build` dari build pengguna di `https://localhost:7184`, lalu dihentikan |
| Uji API run 1 (`20261209111855`) | **16/16 `PASS`**, rincian bagian 5.1. Backend yang dipakai adalah proses milik pengguna di `https://localhost:7184` yang dijalankan dari build baru (mulai 11:10, sesudah DLL 11:08), sehingga agent tidak menjalankan backend kedua |
| Log backend | Run 1: tidak dibaca (konsol proses milik pengguna); tidak ada respons 500. Run 2: 0 galat selama uji (13:51 dst.). Ada 33 galat koneksi `QuilvianNewDevSukma` sementara (`InvalidOperationException: … likely due to a transient failure`) pada 12:17 dan 12:20 dari penjadwal modul lain (sisa cuti, dosis MAR, kirim ulang fakta klinis) sebelum uji dimulai; gangguan jaringan basis data, tidak terkait task ini |
| Pembersihan | Hapus lunak `cleanup_kp011.py` (uji kering lalu apply) untuk kedua run. Run 1: 3 kontrak, 1 addendum, 5 pemeriksaan, 5 BAST, 2 NCR, 3 paket beserta turunannya, 4 PR, 2 pagu, 4 komitmen. Run 2: 4 kontrak (7 termin, 6 tahap, 5 unit), 1 addendum, 5 pemeriksaan, 5 BAST, 2 NCR, 4 paket beserta turunannya (4 penetapan, 4 RFQ, 8 penawaran), 5 PR, 2 pagu, 5 komitmen. Per run juga 1 barang katalog, 2 supplier, 86 policy, 8 pegawai/jabatan, 4 unit (kode `-DEL-<run>`), 8 akun dinonaktifkan dan dikunci. Sesudahnya 0 kontrak, 0 unit, 0 akun aktif, 0 komitmen aktif pada pagu uji, 0 matriks `UJI-KP011` hidup, 0 alasan tolak uji aktif, 0 definisi `Wfl` `PBJ-*` aktif |

### 5.1 Hasil uji runtime run 1 (9 Desember 2026, `20261209111855`) — 16/16 `PASS`

Skrip `kp011_rt.py` (fixture lewat API SuperAdmin, pola `BE-PBJ-KP-010`; SQL hanya `SELECT`). Unit IGD, Rawat Inap, Pengadaan, Lain;
delapan akun berjabatan dengan policy Akses Role. Kursi roda HPS Rp 2.900.000, penawaran V1 Rp 2.750.000. Tiga paket `ORDERED`:
P_PUTUS (IGD 10 + Rawat Inap 5), P_SELESAI (IGD 15), P_PENGECUALIAN (IGD 10). Tiga kontrak disetujui lewat `PBJ-KTR`: K1 15 unit dua
tahap (5, 10) dua termin (Rp 13.750.000 BAST ke-1, Rp 27.500.000 BAST ke-2); K2 15 unit dua tahap (10, 5); K3 10 unit satu tahap.
Matriks `Wfl` uji `PBJ-KTR-SELESAI` dan `PBJ-KTR-PUTUS` (`SpecificUser` fallback, bukan nilai SOP) dicabut di blok `finally`.

| Aktor | Akses | Peran dalam uji |
| --- | --- | --- |
| `proc` (Pengadaan) | `ProcurementContract` Read/Create/Update/Submit/Monitor/Complete/Terminate/ReadAllUnits/ReadPrice; addendum Read/Create/Update/Submit | Penyelesai, pemutus, pemohon |
| `staf` (Pengadaan) | `ProcurementContract` Read/Submit/ReadAllUnits tanpa `ReadPrice`, tanpa Complete/Terminate | 403; tarik oleh bukan pemohon; detail tanpa nilai |
| `lain` (unit lain) | `ProcurementContract` Read/Complete/Terminate | Di luar cakupan (404) |
| `pem` (IGD) | `ProcurementInspection` Read/Create/Cancel; `ProcurementNonConformance` Read/Create/Close | Pemeriksa (BAST, NCR) |
| `appr` (Pengadaan) | `ApprovalInbox` | Penyetuju `Wfl` |

| ID | Skenario | Bukti |
| --- | --- | --- |
| `F-00` | Registry akses | `ProcurementContract` satu `SysControllerAccess` di `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`; aksi `Complete` (Update) dan `Terminate` (Update) di samping tujuh aksi lama |
| `F-01`, `F-02` | Fixture | PKT-000056..058 `ORDERED`, sumber paket putus 10 + 5; SPK-000013 dan SPK-000014 Rp 41.250.000, SPK-000015 Rp 27.500.000, semua `ACTIVE`; komitmen = nilai kontrak (K1 IGD Rp 27.500.000 + Rawat Inap Rp 13.750.000); K1 BAST 5; K2 BAST 10 + NCR minor |
| `K11-01` | Putuskan sebelum `PBJ-KTR-PUTUS` aktif | 409 `PBJ-VAL-091` "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator."; tetap `ACTIVE`, versi data dan alasan sama, 0 instance |
| `AT-KP-40` | Selesaikan K2 saat 5 unit belum ber-BAST | 422 `PBJ-VAL-176` "Belum dapat diselesaikan: … Kursi roda uji … sisa 5 belum diserahterimakan."; alasan spasi 422 `177` "Tuliskan alasannya."; versi lama 409 `090`; `staf` 403; `lain` 404; id acak 404; alasan 501 karakter 400 |
| `K11-02` | Addendum draf lalu menunggu pada K2 | Draf: selesaikan 409 `168` "Masih ada addendum draf (belum bernomor) yang berjalan.", putuskan 409 `168`; menunggu: 409 `168` "Masih ada addendum ADD-000009 yang berjalan."; BAST kedua (5) tetap tercatat selama addendum berjalan |
| `AT-KP-41` | K2 semua ber-BAST, NCR minor terbuka | 200 "Selesai", alasan dan waktu selesai tersimpan, tanpa instance `Wfl` penyelesaian; riwayat berakhir `COMPLETE`; komitmen tetap Rp 41.250.000; selesaikan, putuskan, tarik, ajukan, geser jadwal, pemeriksaan, addendum → semuanya 409 `PBJ-VAL-160` |
| `AT-KP-42a` | K3: pemeriksaan 10/8/2 dengan NCR-000009 kritis (retur 2), lalu 2/2/0; selesaikan | "Menunggu Persetujuan Penyelesaian"; langkah `PBJ-KTR-SELESAI-01`; selesaikan, putuskan, pemeriksaan, addendum 409 `160`; linimasa `?process=COMPLETION` = instance penyelesaian, bawaan = instance kontrak, `?process=SALAH` 400 |
| `K11-03` | Pengecualian ditolak | "Workflow berhasil ditolak."; `ACTIVE`; alasan dan waktu selesai kosong; riwayat `COMPLETE`, `WF_REJECTED`; komitmen tetap |
| `AT-KP-44` | Pemutusan K3 diajukan lalu ditolak | "Menunggu Persetujuan Pemutusan", langkah `PBJ-KTR-PUTUS-01`; ditolak → `ACTIVE`, alasan dan waktu putus kosong; komitmen tetap Rp 27.500.000; termin tetap `[1 CONDITION_MET]` |
| `AT-KP-42` | Pengecualian diajukan ulang dan disetujui | `COMPLETED` "Selesai" dengan instance penyelesaian baru; instance `PBJ_CONTRACT` 1, `PBJ_CONTRACT_COMPLETION` 2, `PBJ_CONTRACT_TERMINATION` 1; NCR kritis tetap terbuka (1); komitmen tetap; putuskan 409 `160`; riwayat K3 `CREATE`, `SUBMIT`, `WF_APPROVED`, `COMPLETE`, `WF_REJECTED`, `TERMINATE`, `WF_REJECTED`, `COMPLETE`, `WF_APPROVED` |
| `K11-04` | Validasi putuskan dan tarik pada K1 | Alasan kosong 422 `177`; versi lama 409 `090`; `staf` 403; `lain` 404; diajukan → "Menunggu Persetujuan Pemutusan"; tarik oleh `staf` 403 "Hanya pengaju yang dapat menarik pengajuan pemutusan kontrak ini."; tarik oleh `proc` → "Aktif", alasan kosong, instance `Withdrawn` |
| `K11-05` | Dikembalikan lalu diajukan lagi | "Workflow berhasil dikembalikan kepada pemohon untuk direvisi." → `ACTIVE`; diajukan lagi → menunggu; instance `Withdrawn`, `Cancelled` (ditutup otomatis), `InProgress`; linimasa `?process=termination` 200 = instance baru |
| `AT-KP-43` | Pemutusan K1 disetujui (5 dari 15 ber-BAST) | `TERMINATED` "Diputus"; komitmen aktif IGD Rp 9.166.666,67 + Rawat Inap Rp 4.583.333,33 = **Rp 13.750.000**; termin `[1 CONDITION_MET, 2 PLANNED]` → `[1 CONDITION_MET, 2 NOT_APPLICABLE]`; paket tetap `ORDERED`, 0 sumber paket dilepas, baris PR tidak ada di `packageable-request-lines`; riwayat akhir `TERMINATE`, `WITHDRAW`, `TERMINATE`, `WF_RETURNED`, `TERMINATE`, `WF_APPROVED` |
| `K11-06` | K1 `TERMINATED` | Selesaikan, putuskan, tarik 409 `160`; sinkron ulang 200 tanpa riwayat atau komitmen baru |
| `K11-07` | Daftar dan detail | Saringan `status=COMPLETED` memuat K2 dan K3; `status=TERMINATED` memuat K1; `staf` (tanpa `ReadPrice`) melihat status dan alasan pemutusan, `currentValue` `null` |

### 5.2 Temuan sesudah run 1 dan perbaikan

Sesudah run 1, janji laporan sebelumnya dicocokkan dengan cakupan skrip:

| Janji | Asal | Hasil pemeriksaan |
| --- | --- | --- |
| Pemutusan memakai status termin efektif | `BE-PBJ-KP-008` D-10 | **Cacat.** `ApplyTerminationAsync` mengubah semua termin tersimpan `PLANNED` menjadi `NOT_APPLICABLE`. Termin bersyarat tanggal yang tanggalnya sudah lewat tetapi belum disimpan (tidak ada pemeriksaan sesudah tanggal itu) terbaca "Syarat terpenuhi" sebelum diputus, lalu berubah menjadi "Tidak berlaku" sesudah diputus. Contoh: termin 2 "Tanggal 1 Desember 2026" Rp 2.750.000, kontrak diputus 9 Desember → vendor kehilangan hak termin yang sudah jatuh. Run 1 tidak menangkapnya karena semua termin fixture bersyarat BAST |
| Kontrak final menolak NCR susulan dan penutupan NCR | `BE-PBJ-KP-009` D-1 | Kode sudah benar (`EnsureContractNotFinal`), belum diuji runtime di run 1 |
| Batal pemeriksaan pada kontrak bukan `ACTIVE` | `BE-PBJ-KP-008` bagian 5.4 | Kode sudah benar (`CancelAsync`), belum diuji runtime di run 1 |

**Perbaikan** (`ProcurementContractApprovalService.ApplyTerminationAsync`): setiap termin `PLANNED` dinilai dengan
`ContractMonitoringLabels.EffectiveTermStatus` memakai status kontrak saat diterapkan dan tanggal hari ini (WIB). Yang efektif terpenuhi
disimpan `CONDITION_MET` dengan `ConditionMetAt` = waktu penerapan; sisanya `NOT_APPLICABLE`. Cuplikan riwayat `WF_APPROVED` kini memuat
`NotApplicableTermCount` dan `ConditionMetTermCount`. Komentar dokumentasi kelas dan method disesuaikan.

**Tambahan skrip untuk run 2** (`kp011_rt.py`, salinan run 1 disimpan sebagai `kp011_rt.run1.py`):

| ID | Skenario | Yang diuji |
| --- | --- | --- |
| `K11-08` | K3 `COMPLETED` (NCR kritis masih terbuka) dan K1 `TERMINATED`: NCR susulan, tutup NCR, batal pemeriksaan | Semua 409 `PBJ-VAL-160`; NCR tetap terbuka; pemeriksaan tetap `RECORDED` |
| `AT-KP-43b` | K4 (paket keempat, 10 unit) tanpa pemeriksaan; termin 1 bersyarat tanggal kemarin Rp 2.750.000, termin 2 BAST ke-1; diputus dan disetujui | Sebelum: tersimpan `[PLANNED, PLANNED]`, terbaca `[CONDITION_MET, PLANNED]`. Sesudah: `[CONDITION_MET, NOT_APPLICABLE]`; komitmen aktif Σ 0 |

Fixture `F-01`/`F-02` dan daftar `K11-07` ikut memuat K4.

### 5.3 Hasil uji runtime run 2 (9 Desember 2026, `20261209135140`) — 18/18 `PASS`

Skenario sama dengan run 1 ditambah K4 dan dua cek baru. Enam belas cek lama memberi hasil yang sama dengan run 1 (nomor dokumen
berbeda): PKT-000059..062 `ORDERED`; SPK-000016..019 `ACTIVE`; `AT-KP-40` "… sisa 5 belum diserahterimakan."; `K11-02` "Masih ada addendum
ADD-000010 yang berjalan."; `AT-KP-41` langsung "Selesai" dan tujuh aksi 409 `160`; `AT-KP-42a` NCR-000011 kritis, langkah
`PBJ-KTR-SELESAI-01`, linimasa 200/200/400; `K11-03` dan `AT-KP-44` kembali `ACTIVE`; `AT-KP-42` instance 1/2/1, NCR tetap terbuka;
`K11-04`, `K11-05` tarik dan dikembalikan sama; `AT-KP-43` komitmen IGD Rp 9.166.666,67 + Rawat Inap Rp 4.583.333,33, termin
`[CONDITION_MET, NOT_APPLICABLE]`, riwayat akhir sama; `K11-06` sinkron ulang tanpa perubahan.

| ID | Skenario | Bukti |
| --- | --- | --- |
| `K11-08` | Kontrak final menolak NCR dan batal pemeriksaan | K3 `COMPLETED`: NCR susulan, tutup NCR-000011 kritis, batal pemeriksaan → masing-masing 409 `PBJ-VAL-160`. K1 `TERMINATED`: NCR susulan dan batal pemeriksaan → 409 `PBJ-VAL-160`. NCR tetap `OPEN`; kedua pemeriksaan tetap `RECORDED` |
| `AT-KP-43b` | K4 (SPK-000019, 10 unit, tanpa pemeriksaan) diputus dan disetujui | Sebelum: tersimpan `[(1, PLANNED), (2, PLANNED)]`, terbaca `[(1, CONDITION_MET), (2, PLANNED)]`. Sesudah: `[(1, CONDITION_MET), (2, NOT_APPLICABLE)]`, detail sama dengan tersimpan; `TERMINATED`; komitmen aktif IGD Rp 0; cuplikan riwayat `{"process": "TERMINATION", "commitmentReallocated": true, "conditionMetTermCount": 1, "notApplicableTermCount": 1}` |
| `K11-07` | Daftar dan detail | `status=COMPLETED` memuat K2 dan K3; `status=TERMINATED` memuat K1 dan K4; `staf` melihat alasan pemutusan, `currentValue` `null` |

### 5.4 Yang tidak dapat diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| `APPLY_FAILED` pemutusan karena garis pagu belum ada | Tidak dapat terjadi lewat API, alasan sama dengan `AT-KP-35` di `BE-PBJ-KP-010`: kontrak lahir dari penetapan yang semua garis pagunya ada | Review kode `ApplyTerminationAsync` (pola `APPLY_FAILED` addendum yang sudah teruji di `AT-KP-35a`/`35b`) |
| Addendum diterapkan pada kontrak yang tidak lagi `ACTIVE` (catatan `BE-PBJ-KP-010` bagian 5.4) | Tidak dapat terjadi: selesaikan dan putuskan ditolak 409 `168` selama addendum berjalan, sehingga kontrak tidak dapat meninggalkan `ACTIVE` sebelum addendum final | `K11-02` membuktikan penahannya |
| Penyelesaian kontrak jasa (tahap `DELIVERED`) dan pemutusan kontrak jasa (nilai tahap dibagi sebanding) | Fixture berupa kontrak barang | Review kode `EnsureFullyDeliveredAsync`, `DeliveredAmountsByPackageItemAsync` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Sumber | Status |
| --- | --- | --- |
| `AT-KP-40` belum semua ber-BAST → 422 `176` | `CompleteAsync` → `EnsureFullyDeliveredAsync` | `PASS` run 1 dan 2 |
| `AT-KP-41` `COMPLETED` langsung; aksi apa pun 409 `160` | `CompleteAsync`; pemeriksaan status di kontrak, addendum, pemeriksaan, monitoring | `PASS` run 1 dan 2 (tujuh aksi); kontrak final menolak NCR dan batal pemeriksaan `PASS` run 2 (`K11-08`) |
| `AT-KP-42` pengecualian → `COMPLETED` | `CompleteAsync` (cabang `Wfl`), `ApplyClosingWorkflowStatusAsync` | `PASS` run 1 dan 2 (`AT-KP-42a`, `AT-KP-42`) |
| `AT-KP-43` `TERMINATED`, Σ komitmen Rp 13.750.000, termin `NOT_APPLICABLE`, baris PR tidak kembali | `TerminateAsync`, `ApplyTerminationAsync`, `DeliveredAmountsByPackageItemAsync`, `ReallocateCommitmentAsync` | `PASS` run 1 dan 2 (kontrak barang, termin BAST); termin bersyarat tanggal dan pemutusan tanpa barang diterima `PASS` run 2 (`AT-KP-43b`); kontrak jasa review kode (bagian 5.4) |
| `AT-KP-44` pemutusan ditolak → `ACTIVE`, komitmen tetap | `ApplyClosingWorkflowStatusAsync` | `PASS` run 1 dan 2 |
| QBE Strict | 9 berkas | `PASS` |
| Build pengguna | — | Berhasil 9 Desember 2026 (run 1 dan, sesudah perbaikan, run 2) |
| Laporan | Berkas ini | Ada |

## 7. Delta terhadap kontrak

| ID | Kontrak | Implementasi | Alasan |
| --- | --- | --- | --- |
| D-1 | `withdraw` hanya disebut untuk pengajuan kontrak | Juga berlaku untuk `COMPLETION_PENDING_APPROVAL` dan `TERMINATION_PENDING_APPROVAL` → `ACTIVE`; izin tetap `Submit` + pemohon | `PBJ-KP-STATE` §1 baris "tolak / kembalikan / tarik → `ACTIVE`" butuh jalan tarik; tanpa endpoint baru |
| D-2 | `GET /{id}/approval` "linimasa kontrak, penyelesaian, pemutusan" tanpa cara memilih | Query `process=CONTRACT|COMPLETION|TERMINATION`, bawaan `CONTRACT`, nilai lain 400 | Satu kontrak bisa punya tiga instance; respons linimasa satu instance |
| D-3 | `ContractResponse` tidak menyebut id instance penyelesaian/pemutusan | `completionWorkflowInstanceId`, `terminationWorkflowInstanceId` | Layar perlu tahu instance mana yang sedang menunggu |
| D-4 | Kode `complete`/`terminate` tanpa 400 dan 403 | 400 (alasan > 500 karakter, validasi model) dan 403 (tanpa izin aksi) | Validasi panjang kolom dan penegakan `[AccessPermission]` standar |
| D-5 | — | Alasan yang menunggu dikosongkan saat kembali `ACTIVE`; tetap terbaca di riwayat | Kolom alasan menggambarkan keputusan yang berlaku, bukan usulan yang gagal |
| D-6 | — | Urutan pengajuan `Wfl` dihitung dari riwayat `COMPLETE`/`TERMINATE` berujung status menunggu | Tidak ada kolom hitungan pengajuan terpisah untuk penyelesaian/pemutusan; tanpa migration |
| D-7 | — | Instance penyelesaian atau pemutusan yang dikembalikan ditutup sebelum pengajuan penutupan berikutnya, apa pun jenisnya | `Wfl` menolak instance baru selama instance lama kontrak yang sama masih terbuka |
| D-8 | INT: komitmen = nilai ber-BAST per unit | Kontrak jasa: Σ nilai tahap `DELIVERED` dibagi ke barang kontrak sebanding nilai barang, sisa pembulatan ke barang terakhir | `ReallocateCommitmentAsync` menerima nilai per barang paket; tahap jasa tidak menunjuk barang |
| D-9 | — | Sinkron ulang memilih instance menurut status kontrak (menunggu penyelesaian/pemutusan/kontrak) | Satu endpoint sinkron untuk tiga proses |
| D-10 | — | `complete`/`terminate` tanpa header `Idempotency-Key` | Kontrak API tidak mencantumkannya. Tekan ganda dijawab 409 `160` atau `090` karena versi data/status sudah berubah |

## 8. Catatan penutup

- Seluruh perubahan task ini, `BE-PBJ-KP-009`, dan `BE-PBJ-KP-010` belum di-commit; commit dilakukan pengguna.
- Run 1 memakai backend milik pengguna yang sudah berjalan dari build baru. Run 2 memakai backend yang dijalankan agent dengan `dotnet run --no-build` dari build pengguna, lalu dihentikan.
- Janji laporan lama yang ditutup task ini: kontrak final menolak NCR susulan/penutupan (`BE-PBJ-KP-009` D-1) dan batal pemeriksaan (`BE-PBJ-KP-008` bagian 5.4) terbukti runtime (`K11-08`); pemutusan memakai status termin efektif (`BE-PBJ-KP-008` D-10) terbukti runtime (`AT-KP-43b`); addendum pada kontrak bukan `ACTIVE` (`BE-PBJ-KP-010` bagian 5.4) tidak dapat terjadi karena penahan `PBJ-VAL-168` (`K11-02`).
- Admin perlu mencentang `ProcurementContract : Complete` dan `Terminate` di Akses Role serta mengaktifkan `PBJ-KTR-SELESAI` dan
  `PBJ-KTR-PUTUS` (jabatan penyetuju dari SOP, `PBJ-OQ-019`) sebelum menu Penyelesaian dipakai.
- Risiko sisa: instance yang dikembalikan penyetuju tetap terbuka sampai pengajuan penutupan berikutnya atau sampai ditutup lewat
  `Wfl`; kontrak sudah `ACTIVE` pada saat itu sehingga tidak menahan aksi lain.
- Task berikut pada roadmap backend sub-modul ini: tidak ada; `BE-PBJ-KP-011` adalah task backend terakhir (gelombang 8).
- Tidak ada stage, commit, push, build, atau migration yang dijalankan agent.
