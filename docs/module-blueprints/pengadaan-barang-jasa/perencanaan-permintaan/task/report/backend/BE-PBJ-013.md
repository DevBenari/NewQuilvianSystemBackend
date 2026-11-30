# Laporan Perubahan Backend — `BE-PBJ-013`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-013` |
| Judul | Rencana kebutuhan tiga tahap: langkah `PBJ-RKB` baru, tahap per dokumen, visibilitas bertahap dan angka tertutup, `view` daftar, batal `RETURNED`, penolakan unit berbeda |
| Slice | Revisi Rencana Kebutuhan Tahunan (screenshot task, 30 November 2026) |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task dan kartu `BE-PBJ-013` |
| Trace | `PBJ-DEC-098`, `100`, `101`, `102`; `PBJ-PP-STATE` 1.1 §2; `PBJ-PP-VAL` 1.3 (`PBJ-VAL-045`); `PBJ-PP-PERM` 1.4 |
| Contract version | `PBJ-PP-API` 1.5 (`approved` lewat `PBJ-DEC-098`..`102`) |
| Dependency | `BE-PBJ-009` ✅ |
| Klasifikasi | `HEAVY` — authorization dan visibilitas data lintas unit, workflow, kontrak respons |
| Task mode | `CROSS-REPO` — backend sebagai target tulis |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/ProcurementManagement/**` dan `docs/module-blueprints/pengadaan-barang-jasa/**` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `e6d5676a` (branch `sukmagp`, belum di-commit) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — build pengguna berhasil; uji runtime HTTP R1–R10, R13–R15 lulus (bagian 9); QBE Strict `PASS` |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement / Procurement`; Submodule
`Planning` dan `Common`; prefix `Prc` `ACTIVE` di registry; keberlakuan `NEW CODE`; tanpa entity baru. QBE yang
berlaku: `QBE-API-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-SVC-001`, `QBE-LOG-001`,
`QBE-DEL-001`, `QBE-PAGE-001`, `QBE-AUD-001`. `QBE-ENT-*`, `QBE-NAM-*`, `QBE-CFG-*`, `QBE-CODE-*`, `QBE-DB-*` tidak
berlaku (tidak ada entity, kode bisnis, atau migration baru).

## 1. Masalah yang diperbaiki

Sebelum task ini, semua pembaca rencana kebutuhan menerima kuantitas, harga, dan nominal. Pembaca lintas unit
melihat draf unit lain. Tahap "sudah disetujui Kepala Departemen" tidak terlihat. Alur `PBJ-RKB` memakai atasan
langsung lalu Manajer Pengadaan, dan rencana yang dikembalikan tidak dapat dibatalkan.

## 2. Proses bisnis

1. Penyusun unit membuat dan menyimpan draf. Saat mengajukan, server menolak bila unit rencana berbeda dari unit
   HR utama penyusun (`PBJ-VAL-045`). **Contoh:** Rina berunit utama IGD mengajukan rencana Rawat Inap → 422.
2. Wfl menjalankan tiga langkah: `PBJ-RKB-01` Kepala Departemen, `PBJ-RKB-02` Review Keuangan, `PBJ-RKB-03` pihak
   terkait. Respons memuat `headApprovalStatus`, `financeReviewStatus`, `finalApprovalStatus`, `currentStepCode`.
3. Pembaca lintas unit hanya melihat rencana yang sudah lewat Kepala Departemen. Pemegang `Update` melihat juga
   draf, dikembalikan, dan dibatalkan. Pembuat dokumen selalu melihat dokumennya.
4. Angka unit lain dikosongkan (`null`, `valuesVisible = false`) sampai `APPROVED`, kecuali pemegang `ReadAmount`.
   **Contoh:** petugas Pengadaan tanpa `ReadAmount` membuka RKB IGD di tahap Keuangan → barang tampil, angka kosong.
5. "Hapus" = Batalkan (soft) pada `DRAFT` dan `RETURNED`. Untuk `RETURNED`, instance Wfl yang dikembalikan ditutup
   lebih dulu.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`NeedPlansController.cs`, `ProcurementNeedPlanService.cs`, `NeedPlanDtos.cs`, `ProcurementDataScopeService.cs`,
`ProcurementApprovalGateway.cs`, `ProcurementApprovalTimelineService.cs`, `ProcurementWorkflowLifecycleHandler.cs`,
`ProcurementPlanQuotaService.cs`, `ProcurementWorkflowDefinitionSeeder.cs`, `WorkflowService.cs` (resolusi
`DepartmentHead`/`FinanceOfficer`, filter langkah aktif), `ApprovalInboxService.cs`, `HumanResourceContextService.cs`,
model `TrxWorkflowStepInstance`, `TrxWorkflowApproverAssignment`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Common/Constants/ProcurementWorkflowCodes.cs` | Kode langkah `NeedPlanHeadStep`, `NeedPlanFinanceStep`, `NeedPlanFinalStep` |
| `Common/Constants/ProcurementPermissions.cs` | `ReadAmountAction`, `FinanceCorrectAction` |
| `Planning/ProcurementPlanningExplicitPermissions.cs` | Penanda `ProcurementNeedPlan : ReadAmount` |
| `Common/Seeders/ProcurementWorkflowDefinitionSeeder.cs` | Langkah `PBJ-RKB` baru (DepartmentHead, FinanceOfficer, Position); langkah yang ditambahkan ke definisi existing dibuat tidak aktif; instruksi role |
| `Planning/DTOs/NeedPlanDtos.cs` | `NeedPlanQuery.View`; angka respons nullable; field tahap dan `ValuesVisible`; `NeedPlanStageStatuses`, `NeedPlanListViews` |
| `Planning/Services/ProcurementPlanningExceptions.cs` | Kode opsional pada `ProcurementPlanningForbiddenException` |
| `Planning/Services/ProcurementNeedPlanService.cs` | `NeedPlanReader`, `Visible`, `ApplyView`, `Sort`, `DecorateAsync`, `ApplyStages`, `MaskValues`, `EnsureRequesterDepartmentAsync`, `CompareLine`; ringkasan per `view`; batal `RETURNED`; cuplikan versi pada riwayat hasil approval |
| `Planning/Controllers/NeedPlansController.cs` | `GET /summary` menerima `view` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tambahan `view`, field tahap, `valuesVisible`. **Breaking ringan:** angka menjadi `null` bila tertutup; batal sah pada `RETURNED`; 422 `PBJ-VAL-045` saat ajukan |
| Database | Tidak ada perubahan schema dan tidak ada migration. Seeder menambah `PBJ-RKB-03` tidak aktif pada definisi existing saat aplikasi start |
| Keamanan/Auth | Visibilitas dan penyamaran angka di server pada daftar, ringkasan, detail, versi, banding versi, riwayat, persetujuan, dan lampiran. Tanpa hardcode role |

## 4. Dokumentasi endpoint

#### Corporate / Procurement Management / Planning / Need Plan

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/need-plans?view=submission\|history\|plan` | Daftar per tampilan | `ProcurementNeedPlan : Read` |
| `POST` | `/{id}/submit` | Ajukan; + 422 `PBJ-VAL-045` | `ProcurementNeedPlan : Submit` |
| `POST` | `/{id}/cancel` | Batalkan `DRAFT`/`RETURNED` | `ProcurementNeedPlan : Update` |

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` | Dijalankan pengguna, berhasil; backend hasil build itu memuat route baru (`finance-corrections` 401, route asing 404) | `PASS` (dilaporkan pengguna) | Bagian 9 |
| `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` (WorkingTree) | 9 berkas dievaluasi; VIOLATION 0, REVIEW 0, INFO 0 | `PASS` | Keluaran pemeriksa 30 November 2026 |
| Review statis diff | Diff sesuai cakupan; tidak ada secret; tipe dan presedensi pola diperiksa manual | `PASS` | `git diff` berkas pada 3.2 |
| Diagnostik IDE (Problems) | 0 error; hanya peringatan SonarQube. Server bahasa C# tidak melaporkan diagnostik kompiler, jadi ini **bukan** bukti kompilasi | `NOT RUN` (kompilasi) | `getDiagnostics` 30 November 2026 |
| `AT-PP-67`..`71`, `75`, `76` | Tidak dijalankan | `NOT RUN` | Butuh runtime dan konfigurasi Wfl |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-67` penolakan unit berbeda | Terpenuhi (uji runtime bagian 9) | `EnsureRequesterDepartmentAsync` |
| `AT-PP-68` tiga tahap | Terpenuhi (uji runtime bagian 9) | `ApplyStages`, seeder |
| `AT-PP-69`..`71` visibilitas dan angka | Terpenuhi (uji runtime bagian 9) | `Visible`, `NeedPlanReader.CanSeeValues`, `MaskValues`, `Sort` |
| `AT-PP-75`, `76` Edit/Hapus dan batal `RETURNED` | Terpenuhi (uji runtime bagian 9) | `CancelAsync`, `Visible` |
| Laporan task | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Peringatan Sonar kompleksitas pada method lama tetap ada |
| Masalah yang diketahui | Konfigurasi `PBJ-RKB-01`/`02` di basis data existing tidak diubah seeder; admin wajib mengganti sumber penyetuju ke `DepartmentHead`/`FinanceOfficer`, mengisi jabatan `PBJ-RKB-03`, lalu mengaktifkannya. Instance lama dengan `PBJ-RKB-02` = Manajer Pengadaan tetap dibaca sebagai tahap Keuangan |
| Risiko tersisa | Lampiran rencana yang berisi harga tidak disaring per jenis. (Diperbaiki pada lanjutan 30 November 2026: `GET /summary?view=` mengikuti tampilan daftar; banding versi memberi `changeType = HIDDEN` bila angka salah satu versi tertutup.) |
| Perubahan sampingan | `NONE` |
| Interupsi | Batas sesi; dilanjutkan dari working tree terverifikasi tanpa penyuntingan ganda |
| Status Git | Lihat laporan akhir sesi |
| Langkah berikutnya | Build dan uji runtime `AT-PP-67`..`71`, `75`, `76`; konfigurasi Wfl dan Akses Role oleh admin |

## 9. Uji runtime 30 November 2026 (lanjutan)

Lingkungan: backend dari hasil build Debug pengguna (`dotnet build` berhasil dijalankan pengguna, 14.50 WIB), dijalankan
`dotnet run --no-build` di `https://localhost:7184`, basis data `QuilvianNewDevSukma`. Fixture `TEST-PBJ RKB <stempel>`
dibuat lewat API SuperAdmin: unit A, Keuangan, Pengadaan, Direksi; aktor non-SuperAdmin `reqA`, `headA`, `fin`, `fin2`,
`dir`, `procE` (Update + ReadAllUnits), `procR` (tanpa Update dan ReadAmount). Konfigurasi approval **uji** (bukan nilai
SOP) lewat API: satu baris matriks `SpecificUser` per langkah `PBJ-RKB-01/02/03` (Kepala Departemen uji, Keuangan uji,
Direktur uji), aktivasi langkah 03 dan definisi. Sesudah uji: definisi kembali `Draft`/tidak aktif, langkah 03 tidak
aktif, matriks uji dinonaktifkan (tidak dapat dihapus karena sudah dipakai transaksi Wfl). SQL hanya `SELECT`.
Skrip dan bukti: `rkb_rt.py`, `rkb.results.json`, `rkb.fixture.json` di scratchpad sesi.

| ID | Skenario | Hasil |
| --- | --- | --- |
| F-00 | `ReadAmount` dan `FinanceCorrect` muncul di registry Akses Role | `PASS` |
| R1 | Penyusun membuat draf unit sendiri (Rp 35.000.000) | `PASS` |
| R2, R2b | `view=submission` memuat draf, `view=plan` tidak; `summary?view=` mengikuti; `view=xyz` → 422 `PBJ-VAL-094` | `PASS` |
| R3 | Draf unit lain: `procE` 200 dengan angka; `procR` dan `fin` 404 | `PASS` |
| R4 | `procE` mengubah draf unit lain (total Rp 41.000.000) | `PASS` |
| R5 | `procE` mengajukan rencana unit A → 422 `PBJ-VAL-045` (AT-PP-67) | `PASS` |
| R6 | Penyusun mengajukan → `PENDING_APPROVAL`, `PBJ-RKB-01`, `RKB-000009` (AT-PP-68) | `PASS` |
| R7 | Menunggu Kepala Departemen: `procE`/`fin` GET, PUT, cancel, koreksi → 404 (AT-PP-70) | `PASS` |
| R9 | Kepala Departemen menyetujui → `PBJ-RKB-02`, `headApprovalStatus = APPROVED` | `PASS` |
| R10 | Tahap Keuangan: `procR` melihat barang, semua angka `null`, urutan nominal 200; `fin` melihat Rp 41.000.000, `canFinanceCorrect` true; `fin2` false (AT-PP-69) | `PASS` |
| R13 | Keuangan menyetujui → `PBJ-RKB-03` | `PASS` |
| R14 | Pihak terkait menyetujui → `APPROVED`; `procR` melihat jumlah 8 dan Rp 28.200.000 (AT-PP-71) | `PASS` |
| R15 | Rencana 2028 dikembalikan → `procE` membatalkan → `CANCELLED`, instance Wfl `Cancelled` (AT-PP-75, 76) | `PASS` |
