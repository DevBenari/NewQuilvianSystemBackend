# Laporan Perubahan Backend — `BE-PBJ-KP-007`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-007` |
| Judul | Monitoring dan termin |
| Slice | `MVP-KP2` — monitoring pelaksanaan (`KP-03`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-007`, gelombang 6 |
| Trace | `PBJ-DEC-114`, `118`, `119`, `136`; FR-KP-020, 021, 022; `NFR-KP-002` |
| Contract version | `PBJ-KP-API` 1.0 (`GET stages`, `schedule-changes`, `issues`, `terms`; `POST stages/{stageId}/reschedule`; `PUT stages/{stageId}/progress`; `POST`/`PUT issues`); `PBJ-KP-STATE` 1.0 (termin, kendala); `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `160`, `164`, `167`, `177` — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-006` ✅ |
| Klasifikasi | `MEDIUM` — 2 berkas baru, 6 berkas diubah (2 konstanta milik `Common`); 8 endpoint baru; 1 aksi akses baru (`Monitor`); tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Services/ProcurementContractStageTracker.cs` (baru), `Contract/Services/ProcurementContractMonitoringService.cs` (baru), `Contract/Services/ProcurementContractService.cs`, `Contract/Controllers/ProcurementContractsController.cs`, `Contract/DTOs/ContractDtos.cs`, `Common/Constants/ProcurementPermissions.cs`, `Common/Constants/ProcurementDocumentHistoryActions.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `7f38b430` (belum di-commit, bersama perubahan `BE-PBJ-KP-005` dan `006`) |
| Tanggal | 4 Desember 2026 (kode, QBE, build pengguna, uji runtime, pembersihan) |
| Status | ✅ **SELESAI** 4 Desember 2026. QBE Strict `PASS` 8 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime **18/18 `PASS`** (`AT-KP-10`, `11` API, `13`, tanda jatuh tempo ≤ 3 hari, kendala tanpa mengubah status kontrak); data uji dibersihkan; definisi `Wfl` kembali nonaktif |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru; `PrcContractStage`, `PrcContractScheduleChange`, `PrcContractIssue`, `PrcContractTerm` sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk penghitung tahap, service monitoring, DTO, dan endpoint; `TOUCHED LEGACY` untuk konstanta `Common` (`ProcurementPermissions`, `ProcurementDocumentHistoryActions`), hanya penambahan konstanta |
| Arketipe endpoint | **Sub-aksi transaksi ber-lifecycle** pada kontrak `ACTIVE` (`POST /{id}/stages/{stageId}/reschedule`, `PUT /{id}/stages/{stageId}/progress`, `POST /{id}/issues`, `PUT /{id}/issues/{issueId}`) dan **worklist baca-saja** lintas kontrak (`GET stages`, `schedule-changes`, `issues`, `terms`). Tanpa `PATCH /{id}/status` dan tanpa `DELETE` |
| Akses | `[AccessAction]` + `[AccessPermission]` `ProcurementContract : Read` (empat daftar) dan `ProcurementContract : Monitor` (`AccessType` Update, empat aksi). Cakupan unit lewat `PrcContractUnit` (404 di luar cakupan); nilai tertutup tanpa `ReadPrice`. Tanpa nama peran, unit, atau jabatan di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001`, `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (satu `SaveChanges` per aksi), `QBE-PAGE-001` (empat daftar berhalaman), `QBE-CODE-001`..`003` |
| Hasil checker | QBE Strict `PASS` (8 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026. Uji runtime 18/18 `PASS` |

## 1. Masalah yang diselesaikan

Kontrak sudah bisa `ACTIVE` sejak `BE-PBJ-KP-006`, tetapi Tim Pengadaan belum punya cara melihat pelaksanaannya. Mereka tidak
tahu tahap mana yang terlambat atau akan jatuh tempo. Mereka juga belum bisa menggeser tanggal janji, mencatat progres pekerjaan
jasa, atau mencatat kendala di lapangan. Termin pun belum bisa dilihat lintas kontrak. Task ini menambah empat daftar pantauan dan
empat aksi monitoring. Status kirim dan keterlambatan dihitung saat dibaca, tidak disimpan, sehingga selalu cocok dengan BAST
terbaru.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Status kirim tahap (dihitung) | `NOT_DELIVERED` "Belum", `PARTIAL` "Sebagian", `DELIVERED` "Diserahterimakan". Barang: kuantitas diterima dari BAST berlaku (BAST dan pemeriksaannya `RECORDED`) dialokasikan ke tahap berurutan nomor tahap (FIFO). Jasa: tahap diserahterimakan bila ada BAST dari pemeriksaan tahap itu | Kursi roda 10 unit, tahap 1 = 6, tahap 2 = 4; BAST 8 unit → tahap 1 Diserahterimakan, tahap 2 Sebagian |
| Terlambat | Tanggal serah terima > tanggal janji, **atau** hari ini (WIB) > tanggal janji dan tahap belum diserahterimakan. Hanya kontrak yang sedang/pernah berjalan (`ACTIVE`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `COMPLETED`, `TERMINATED`). Kontrak `TERMINATED` dihitung sampai tanggal pemutusan | Janji 25 November 2026, hari ini 4 Desember 2026, belum ada BAST → "terlambat 9 hari" |
| Jatuh tempo | Kontrak berjalan, tahap belum diserahterimakan, tanggal janji 0–3 hari lagi (WIB) | Janji 6 Desember 2026 → `isDueSoon: true`, `daysUntilDue: 2` |
| Kontrak draf tidak dipantau | Daftar lintas kontrak hanya memuat kontrak berjalan; tahap kontrak draf tidak pernah bertanda terlambat | Kontrak `DRAFT` dengan janji lewat → `isLate: false`, tidak muncul di `GET stages` |
| Geser jadwal (`PBJ-DEC-119`) | Urutan: cakupan (404) → tahap (404) → kontrak `ACTIVE` (409 `160`) → versi data (409 `090`) → tahap belum diserahterimakan (409 `160`) → tanggal sama (400) → alasan wajib (422 `177`) → tidak melewati akhir kontrak (422 `167`) → tidak sebelum mulai kontrak (422 `164`). Berhasil: tanggal janji diganti, jejak `MANUAL` dibuat, riwayat `RESCHEDULE` | Tahap 10 → 20 Mei 2027 (akhir 31 Mei 2027) tersimpan; ke 5 Juni 2027 → 422 "Tanggal baru melewati akhir kontrak 31 Mei 2027. Ajukan addendum waktu." |
| Progres jasa (`PBJ-DEC-136`) | Hanya tahap kontrak jasa; 0–100 persen, dibulatkan 2 desimal; waktu catat disimpan; catatan masuk alasan riwayat `PROGRESS` | Kalibrasi tahap 1 → 60%, catatan "12 dari 20 alat"; tahap barang → 400 "Progres dicatat hanya untuk tahap pekerjaan jasa." |
| Kendala (`PBJ-DEC-136`) | Dicatat pada kontrak `ACTIVE`; tanggal kosong = hari ini WIB, tidak boleh di masa depan; status `OPEN` "Terbuka". Diubah atau diselesaikan selama `OPEN`; selesai wajib tindak lanjut → `RESOLVED` "Selesai". **Status dan versi data kontrak tidak berubah** | "Teknisi vendor sakit" → 201 Terbuka; kontrak tetap `ACTIVE` dengan `rowVersion` sama |
| Termin (`PBJ-DEC-118`) | Daftar lintas kontrak berjalan; label syarat "BAST ke-n" atau "Tanggal d MMMM yyyy"; status termin Direncanakan/Syarat terpenuhi/Tidak berlaku; status bayar selalu `NOT_AVAILABLE` "Belum tersedia" (data bayar milik Finance) | SPK-000004 termin 2 → "Tanggal 30 Mei 2027", Direncanakan, "Belum tersedia" |
| Nilai tertutup (`PBJ-DEC-131`) | Tanpa `ReadPrice`: `stageValue` dan `amount` termin bernilai `null` | Pemeriksa tanpa izin harga melihat tahap dan termin tanpa angka |
| Saringan tanggal | `ProcurementPeriodFilter` (batas UTC) dikonversi kembali ke tanggal WIB untuk kolom bertipe tanggal: tahap → tanggal janji; jejak → waktu ubah; kendala → tanggal kendala; termin → tanggal rencana | Periode "Bulan ini" Desember 2026 memuat janji 6 Desember 2026 |
| Riwayat dan log | `RESCHEDULE` (cuplikan: nomor tahap, tanggal lama, tanggal baru), `PROGRESS`, `ISSUE` pada `PBJ_CONTRACT`; log audit tanpa nilai uang (`PBJ-KP-PERM` bagian 6) | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementContractService.cs` (cakupan, harga, respons detail), `ProcurementContractApprovalService.cs` (pola sub-aksi),
`ProcurementDocumentHistoryWriter.cs`, `ProcurementPeriodFilter`, `AppDateTimeHelper.OperationalDate`, model `PrcContract`,
`PrcContractStage`, `PrcContractStageItem`, `PrcContractScheduleChange`, `PrcContractIssue`, `PrcContractTerm`, `PrcInspection`,
`PrcInspectionItem`, `PrcBast`; kontrak `PBJ-KP-API` bagian monitoring, `PBJ-KP-STATE` termin dan kendala, `PBJ-KP-VAL`
(`167`, `177`), `PBJ-KP-PERM` bagian 2 dan 6, kamus data bagian 3; `PBJ-DEC-114`, `118`, `119`, `136`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Services/ProcurementContractStageTracker.cs` | Baru | Penghitung status kirim, keterlambatan, dan jatuh tempo per tahap untuk sekumpulan kontrak sekaligus (alokasi FIFO barang, BAST per tahap jasa); dipakai daftar dan detail |
| `Contract/Services/ProcurementContractMonitoringService.cs` | Baru | Empat daftar (`stages`, `schedule-changes`, `issues`, `terms`) dan empat aksi (geser jadwal, progres, catat kendala, ubah/selesaikan kendala); label monitoring |
| `Contract/Services/ProcurementContractService.cs` | Diubah | Detail kontrak memuat status kirim tahap, kuantitas diterima per barang, progres terakhir, label termin, dan daftar kendala; metadata saringan monitoring; `ScopedAsync` dibuka untuk service monitoring |
| `Contract/Controllers/ProcurementContractsController.cs` | Diubah | Delapan endpoint monitoring; aksi akses `Monitor` |
| `Contract/DTOs/ContractDtos.cs` | Diubah | Empat request aksi, empat query daftar, empat item daftar; field tambahan pada respons tahap, barang, termin, dan kontrak |
| `Common/Constants/ProcurementPermissions.cs` | Diubah | `MonitorAction = "Monitor"` |
| `Common/Constants/ProcurementDocumentHistoryActions.cs` | Diubah | `RESCHEDULE`, `PROGRESS`, `ISSUE` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi penghitung tahap dan service monitoring |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** delapan endpoint baru sesuai `PBJ-KP-API` 1.0; respons detail kontrak bertambah field (tidak ada yang dihapus atau
  diganti nama). Selisihnya ada di bagian 7.
- **`Common`:** hanya konstanta baru; perilaku dokumen lain tidak berubah.
- **Database:** tanpa migration. Status kirim dan keterlambatan dihitung saat dibaca.
- **Keamanan:** aksi `Monitor` baru muncul di layar Akses Role dan harus dicentang admin. Cakupan unit diperiksa di setiap
  daftar dan aksi; nilai uang tertutup tanpa `ReadPrice`; nilai tidak masuk riwayat maupun log audit.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `api/v1/corporate/procurement-management/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/stages` | Jadwal kirim, progres jasa, keterlambatan lintas kontrak berjalan | `ProcurementContract : Read` | Query `ContractStageQuery`: `search`, `inspectionType` (`GOODS`/`SERVICE`), `lateOnly`, `dueSoonOnly`, `deliveryStatus`, `contractId`, `startDate`, `endDate`, `customPeriod`, `sortBy` (`promisedDate`/`contractNumber`), `sortDirection`, `pageNumber`, `pageSize` ≤ 100 | `ApiResponse<PagedResult<ContractStageItem>>` | 200 |
| `GET` | `/schedule-changes` | Jejak perubahan tanggal janji | `ProcurementContract : Read` | Query `ScheduleChangeQuery`: `search`, `source` (`MANUAL`/`ADDENDUM`), `contractId`, periode, halaman | `ApiResponse<PagedResult<ScheduleChangeItem>>` | 200 |
| `GET` | `/issues` | Kendala lintas kontrak | `ProcurementContract : Read` | Query `ContractIssueQuery`: `search`, `status` (`OPEN`/`RESOLVED`), `contractId`, periode, halaman | `ApiResponse<PagedResult<ContractIssueItem>>` | 200 |
| `GET` | `/terms` | Termin lintas kontrak, status bayar "Belum tersedia" | `ProcurementContract : Read` | Query `ContractTermQuery`: `search`, `status`, `contractType` (`SPK`/`CONTRACT`), `contractId`, periode, halaman | `ApiResponse<PagedResult<ContractTermItem>>` | 200 |
| `POST` | `/{id}/stages/{stageId}/reschedule` | Geser tanggal janji tahap di dalam masa kontrak | `ProcurementContract : Monitor` | Body `RescheduleStageRequest` (`expectedRowVersion`, `newPromisedDate`, `reason` maks. 500) | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `160`), 422 (`164`, `167`, `177`) |
| `PUT` | `/{id}/stages/{stageId}/progress` | Catat persen progres tahap jasa | `ProcurementContract : Monitor` | Body `UpdateStageProgressRequest` (`expectedRowVersion`, `progressPercent` 0–100, `note` maks. 500) | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (`090`, `160`) |
| `POST` | `/{id}/issues` | Catat kendala pelaksanaan | `ProcurementContract : Monitor` | Body `CreateIssueRequest` (`issueDate` opsional, `description` maks. 1000) | `ApiResponse<ContractIssueItem>` | 201, 400, 403, 404, 409 (`160`) |
| `PUT` | `/{id}/issues/{issueId}` | Ubah atau selesaikan kendala Terbuka | `ProcurementContract : Monitor` | Body `UpdateIssueRequest` (`issueDate`, `description`, `followUp` maks. 1000, `resolve`) | `ApiResponse<ContractIssueItem>` | 200, 400, 403, 404, 409 (`160`) |

Contoh geser jadwal:

```http
POST /api/v1/corporate/procurement-management/procurement-contracts/{id}/stages/{stageId}/reschedule
Content-Type: application/json

{
  "expectedRowVersion": "5d6c0e7a-1b2f-4c3d-8e9f-a0b1c2d3e4f5",
  "newPromisedDate": "2027-05-20",
  "reason": "Gudang vendor banjir"
}
```

Jawaban 200: detail kontrak dengan tahap 3 `promisedDate: "2027-05-20"`. `GET /schedule-changes` lalu memuat satu baris
`oldPromisedDate: "2027-05-10"`, `newPromisedDate: "2027-05-20"`, `shiftDays: 10`, `sourceLabel: "Manual"`.
Tanggal 5 Juni 2027 pada kontrak yang berakhir 31 Mei 2027 → 422, `errors.code: "PBJ-VAL-167"`.

Contoh baris `GET /stages?lateOnly=true`:

```json
{
  "contractNumber": "SPK-000004",
  "stageNo": 1,
  "promisedDate": "2026-11-25",
  "deliveryStatus": "NOT_DELIVERED",
  "deliveryStatusLabel": "Belum",
  "isLate": true,
  "lateDays": 9,
  "isDueSoon": false,
  "stageValue": 5700000
}
```

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (8 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat dilaporkan. Peringatan Sonar S3776 (kompleksitas `GetStagesAsync`) diselesaikan dengan memecah ke method bantu |
| Build | `dotnet build` dijalankan **pengguna** 4 Desember 2026 pukul 15.29 (DLL lebih baru dari suntingan terakhir 15.08 dan memuat tipe baru). Agent tidak menjalankan build |
| Uji API | **18/18 `PASS`** — `kp007_rt.py` terhadap `https://localhost:7184`, `QuilvianNewDevSukma`, run `20261204154004`; rincian bagian 5.2. Backend dijalankan agent dengan `dotnet run --no-build` dari build pengguna, lalu dihentikan. Log backend: 0 baris `ERR`/`FTL` |
| Run gagal sebelumnya | Run `20261204153857` berhenti di fixture: paket jasa ditolak saat diajukan (422 `PBJ-VAL-127`, dokumen wajib "Kerangka Acuan Kerja / TOR" belum ada). Skrip uji diperbaiki (unggah kategori `KAK_TOR` untuk paket jasa); bukan cacat kode task ini. Data run itu ikut dibersihkan |
| Pembersihan | Hapus lunak `cleanup_kp007.py` (dry run lalu apply) untuk kedua run. Run `20261204154004`: 2 kontrak beserta 2 unit, 3 barang, 5 tahap, 4 barang tahap, 3 termin, 1 jejak jadwal, 1 kendala; 3 lampiran; 2 paket beserta turunannya (2 penetapan, 2 komitmen pagu, 2 RFQ, 4 penawaran, 6 baris penawaran); PR beserta 3 baris; 1 pagu; 3 barang katalog; 2 supplier beserta profil; 64 policy; 7 pegawai/jabatan; 3 unit; 7 akun dinonaktifkan dan dikunci. Run `20261204153857`: paket, PR, pagu, supplier, 64 policy, 7 akun dengan pola sama (tanpa kontrak). Sesudahnya 0 kontrak, 0 kendala, 0 paket uji hidup dan 0 akun uji aktif |
| Konfigurasi `Wfl` | Matriks uji (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR`) dihapus lewat API; seluruh definisi `PBJ-*` kembali `Draft`/nonaktif; 0 matriks uji `UJI-KP007` hidup |

### 5.1 Rencana uji runtime

Fixture lewat API SuperAdmin (pola `BE-PBJ-KP-006`): unit IGD, Pengadaan, Lain; tujuh akun berjabatan dengan policy Akses Role.
Hari uji 4 Desember 2026 (WIB).

| Aktor | Akses | Peran dalam uji |
| --- | --- | --- |
| `proc` (Pengadaan) | `ProcurementContract` Read/Create/Update/Submit/Monitor/ReadAllUnits/ReadPrice; `ApprovalInbox` Read/Approve | Petugas pemantau dan pengaju kontrak |
| `appr` (Pengadaan) | `ApprovalInbox` Read/Approve/Reject/RequestRevision; `ProcurementContract` Read/ReadAllUnits | Penyetuju `PBJ-KTR` (matriks `SpecificUser`) |
| `pem` (IGD) | `ProcurementContract : Read` | Tanpa `Monitor` dan tanpa `ReadPrice` |
| `lain` (unit lain) | `ProcurementContract` Read/Monitor | Di luar cakupan |

Paket barang `P_BRG` (Rp 28.975.000; tahap janji 25 November 2026, 6 Desember 2026, 10 Mei 2027; kontrak 4 November 2026 – 31 Mei
2027) dan paket jasa `P_JASA` (Rp 11.400.000; tahap janji 20 November 2026, 15 Januari 2027; kontrak 4 November 2026 – 28 Februari
2027) dibawa sampai `ORDERED`, lalu
kontraknya disetujui lewat `PBJ-KTR`. Tanggal janji yang sudah lewat sengaja dipilih agar keterlambatan terbaca tanpa BAST.

### 5.2 Hasil uji runtime (4 Desember 2026, run `20261204154004`)

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00` | `PASS` | Aksi `ProcurementContract`: Create, Monitor, Read, ReadAllUnits, ReadPrice, Submit, Update; semuanya di modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` |
| `F-01` | `PASS` | PKT-000046 barang `ORDERED` Rp 28.975.000; PKT-000047 jasa `ORDERED` Rp 11.400.000 |
| `K7-01` | `PASS` | Kontrak `DRAFT`: `GET /stages` → `totalData` 0; detail tahap 1 janji 25 November 2026 → `NOT_DELIVERED`, `isLate: false`, `lateDays` 0 |
| `K7-02` | `PASS` | Kontrak `DRAFT`: geser jadwal → 409 `PBJ-VAL-160` "Tindakan ini tidak dapat dilakukan pada status Draf."; catat kendala → 409 `PBJ-VAL-160` |
| `F-02` | `PASS` | SPK-000004 (barang) dan SPK-000005 (jasa) `ACTIVE` lewat `PBJ-KTR` |
| `AT-KP-11a` | `PASS` | Detail SPK-000004, hari ini 2026-12-04: tahap 1 janji 2026-11-25 → "Belum", `isLate: true`, `lateDays` 9; tahap 2 janji 2026-12-06 → `isDueSoon: true`, `daysUntilDue` 2; tahap 3 janji 2027-05-10 → normal (`daysUntilDue` 157) |
| `AT-KP-11b` | `PASS` | `GET /stages?lateOnly=true` → 2 baris: SPK-000005 tahap 1 (2026-11-20, 14 hari), SPK-000004 tahap 1 (2026-11-25, 9 hari) |
| `K7-03` | `PASS` | `GET /stages?dueSoonOnly=true` → 1 baris: SPK-000004 tahap 2 (2026-12-06, 2 hari) |
| `K7-04` | `PASS` | `inspectionType=SERVICE` → 2 tahap jasa; `GOODS` → 3 tahap barang; tanpa saringan → 5 tahap urut tanggal janji (2026-11-20, 2026-11-25, 2026-12-06, 2027-01-15, 2027-05-10) |
| `K7-05` | `PASS` | `pem` tanpa `ReadPrice` → `stageValue` `null` (respons mentah); `proc` → 5.700.000; `lain` tanpa `ReadAllUnits` → 0 tahap |
| `K7-06` | `PASS` | Geser jadwal: `pem` → 403; `lain` → 404; versi basi → 409 `PBJ-VAL-090`; tanggal sama → 400 "Tanggal baru sama dengan tanggal janji sekarang."; alasan kosong → 422 `PBJ-VAL-177` "Tuliskan alasannya."; sebelum mulai → 422 `PBJ-VAL-164` "Tanggal kontrak tidak sah: tanggal janji baru sebelum tanggal mulai kontrak 4 November 2026." |
| `AT-KP-10` | `PASS` | Tahap 3 2027-05-10 → 2027-05-20 → 200, DB `2027-05-20`; jejak 1 baris `MANUAL`, lama 2027-05-10, baru 2027-05-20, alasan "Gudang vendor banjir", pengubah `proc`; ke 2027-06-05 → 422 `PBJ-VAL-167` "Tanggal baru melewati akhir kontrak 31 Mei 2027. Ajukan addendum waktu." |
| `K7-07` | `PASS` | `GET /schedule-changes` → 1 baris: SPK-000004 tahap 3, +10 hari, "Manual", "Gudang vendor banjir", `changedByName` "TEST-PBJ KP007 proc" |
| `K7-08` | `PASS` | Progres tahap jasa 60% → 200; riwayat `PROGRESS` alasan "12 dari 20 alat"; tahap barang → 400 "Progres dicatat hanya untuk tahap pekerjaan jasa."; 120% → 400; `pem` → 403 |
| `K7-09` | `PASS` | Kendala tanggal 2026-12-03 → 201 `OPEN`; status kontrak `ACTIVE` sebelum dan sesudah, `rowVersion` sama; tanggal masa depan → 400 "Tanggal kendala tidak boleh melewati hari ini." |
| `K7-10` | `PASS` | Selesaikan tanpa tindak lanjut → 400 "Tuliskan tindak lanjut sebelum menyelesaikan kendala.", tetap `OPEN`; dengan tindak lanjut → 200 `RESOLVED`; ubah lagi → 409 `PBJ-VAL-160` "Tindakan ini tidak dapat dilakukan pada status Selesai."; kontrak tetap `ACTIVE`; `GET /issues` → SPK-000004 "Selesai" |
| `AT-KP-13` | `PASS` | `GET /terms` → 3 baris, seluruhnya "Direncanakan" dan status bayar "Belum tersedia": SPK-000004 termin 1 (2026-12-09, "BAST ke-1", Rp 17.385.000), SPK-000005 termin 1 (2027-01-20, "BAST ke-2", Rp 11.400.000), SPK-000004 termin 2 (2027-05-30, "Tanggal 30 Mei 2027", Rp 11.590.000); `pem` → ketiga `amount` `null` |
| `K7-11` | `PASS` | Metadata: `deliveryStatusOptions` (Belum, Sebagian, Diserahterimakan), `inspectionTypeOptions` (Barang, Jasa), `termStatusOptions` (Direncanakan, Syarat terpenuhi, Tidak berlaku), `issueStatusOptions` (Terbuka, Selesai), `scheduleChangeSourceOptions` (Manual, Addendum); regresi daftar kontrak (2) dan detail tanpa harga (`pem` nilai `null`) |

### 5.3 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Tahap diserahterimakan melewati janji → tetap terlambat (cabang kedua `AT-KP-11`) dan status "Sebagian" | Butuh BAST; endpoint pemeriksaan/BAST baru dibuat `BE-PBJ-KP-008` | Review kode `ProcurementContractStageTracker` (alokasi FIFO, `deliveredAt` = tanggal BAST yang menuntaskan tahap). Diuji ulang di `BE-PBJ-KP-008` |
| Geser jadwal atau progres pada tahap yang sudah diserahterimakan → 409 `PBJ-VAL-160` | Butuh BAST (`BE-PBJ-KP-008`) | Review kode `LoadStageForChangeAsync` |
| Kontrak `TERMINATED`: keterlambatan dibekukan di tanggal pemutusan | Pemutusan baru dibuat `BE-PBJ-KP-011` | Review kode `TrackAsync` (tanggal acuan = `TerminatedAt` WIB) |
| Jejak jadwal sumber `ADDENDUM` | Dibuat addendum `BE-PBJ-KP-010` | Saringan `source` dan label "Addendum" sudah ada di metadata (`K7-11`) |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-KP-10`: geser 10 → 20 Mei tersimpan dengan jejak `MANUAL`; ke 5 Juni → 422 `PBJ-VAL-167` | `PASS` | Bagian 5.2 `AT-KP-10`, `K7-07` |
| `AT-KP-11` (API): tanggal janji lewat tanpa BAST → "terlambat n hari" | `PASS` | Bagian 5.2 `AT-KP-11a`, `11b`. Cabang "diserahterimakan melewati janji" di bagian 5.3. Bagian layar milik `FE-PBJ-KP-004` |
| `AT-KP-13`: status bayar "Belum tersedia" | `PASS` | Bagian 5.2 `AT-KP-13` |
| Tahap jatuh tempo ≤ 3 hari bertanda | `PASS` | `AT-KP-11a` (`isDueSoon`, `daysUntilDue` 2), `K7-03` |
| Kendala Terbuka tidak mengubah status kontrak | `PASS` | `K7-09`, `K7-10` (status dan `rowVersion` tetap) |
| Batas hari memakai tanggal WIB (`NFR-KP-002`) | `PASS` | Hari ini = `AppDateTimeHelper.OperationalDate` (WIB); `lateDays`/`daysUntilDue` cocok dengan kalender WIB 4 Desember 2026 |
| Verifikasi: uji API dan DB | Terpenuhi | Bagian 5.2; jejak dan tanggal janji dicek di DB (`AT-KP-10`) |
| DoD: build | Terpenuhi | Build pengguna 4 Desember 2026 |
| DoD: data uji dibersihkan | Terpenuhi | Bagian 5 baris Pembersihan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | Geser jadwal dan catat progres pada tahap yang sudah diserahterimakan ditolak 409 `PBJ-VAL-160` | Tanggal janji tahap yang sudah selesai tidak lagi bermakna; menggesernya akan menghapus keterlambatan yang sudah terjadi. `PBJ-KP-VAL` 1.0 belum menyebut kasus ini |
| D-2 | Tanggal janji baru sebelum tanggal mulai kontrak → 422 `PBJ-VAL-164` | `PBJ-VAL-167` hanya mengatur batas akhir; `164` (tanggal kontrak tidak sah) sudah dipakai untuk aturan tanggal tahap saat buat/ubah draf |
| D-3 | Catatan progres disimpan sebagai alasan riwayat `PROGRESS`, bukan kolom | Kamus data `PrcContractStage` hanya punya `ProgressPercent` dan `ProgressUpdatedAt`; tanpa migration |
| D-4 | `PUT /{id}/issues/{issueId}` tanpa `expectedRowVersion`; catat/ubah kendala tidak menyentuh versi data kontrak | `PrcContractIssue` tidak punya kolom `RowVersion`; kendala tidak boleh mengubah status kontrak (`PBJ-DEC-136`), dan menaikkan versi kontrak akan menggagalkan suntingan lain tanpa alasan |
| D-5 | Tanggal kendala di masa depan → 400 | Kendala adalah kejadian yang sudah terjadi |
| D-6 | Daftar lintas kontrak hanya memuat kontrak berjalan (`ACTIVE`, menunggu selesai/putus, `COMPLETED`, `TERMINATED`); termin kontrak draf tidak tampil | Draf belum mengikat vendor; kontrak `REJECTED` tidak pernah berjalan |
| D-7 | Termin bersyarat tanggal tidak diubah otomatis menjadi "Syarat terpenuhi" saat tanggalnya lewat | Perpindahan status termin dihitung ulang bersama BAST di `BE-PBJ-KP-008` (`PBJ-DEC-135`); task itu juga menangani syarat tanggal |
| D-8 | Permukaan tambahan: saringan `dueSoonOnly`, `deliveryStatus`, `contractId`; opsi metadata monitoring; `acceptedQuantity` per barang; daftar kendala di detail; label syarat, status, dan status bayar termin | Dibutuhkan layar `FE-PBJ-KP-004` (Keterlambatan, Jatuh Tempo, tab Jadwal dan Kendala). Tanpa aturan bisnis baru |
| D-9 | Tanggal janji baru sama dengan yang lama → 400 tanpa `errors.code` | Bukan perubahan; tidak layak meninggalkan jejak |
| D-10 | Menyelesaikan kendala tanpa tindak lanjut → 400 tanpa `errors.code` | `PBJ-DEC-136` mensyaratkan tindak lanjut tercatat saat kendala diselesaikan; `PBJ-KP-VAL` 1.0 belum memberi kode |
| D-11 | Barang: kuantitas diterima dialokasikan ke tahap berurutan nomor tahap (FIFO); kontrak `TERMINATED` dihitung sampai tanggal pemutusan | BAST tidak selalu menyebut tahap barang; alokasi berurutan sesuai cara vendor mengirim. Sesudah diputus tidak ada janji yang bisa dipenuhi lagi |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Aksi `Monitor` baru harus dicentang admin di Akses Role untuk Tim Pengadaan (`PBJ-DEC-139`); sampai itu keempat aksi monitoring dijawab 403. Daftar `stages` dengan saringan hitungan (`lateOnly`, `dueSoonOnly`, `deliveryStatus`) memfilter di memori sesudah saringan kasar di DB; untuk volume besar diukur di `verify-module-readiness` (`NFR-KP-005`) |
| Bukti untuk task lain | `FE-PBJ-KP-004` kini tidak lagi menunggu backend. `BE-PBJ-KP-008` wajib menguji ulang cabang "diserahterimakan" (bagian 5.3) dan menangani D-7 |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-008` (pemeriksaan, BAST, NCR awal; termin bersyarat); `FE-PBJ-KP-004` (monitoring pelaksanaan dan termin) sesudah `FE-PBJ-KP-003` |
