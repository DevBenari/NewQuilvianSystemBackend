# Laporan Perubahan Backend — `FIN-WFP-UAT-BE-002`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-BE-002` |
| Judul | Penguatan Validasi `StaffingStandard` & Ketahanan Pengajuan Workflow `T9` (`WFP-011`, `WFP-016`) |
| Slice | `S-D1` — Perencanaan Tenaga Kerja (*Perencanaan Strategis SDM*) |
| Roadmap | [`docs/module-blueprints/human-resource/roadmap/backend-roadmap.md`](../../roadmap/backend-roadmap.md) §38 (pelengkap [`BE-HRD-035`](BE-HRD-035.md)) |
| Trace | `HRD-DEC-064` (`T9`), `HRD-DEC-072`, `WFP-011`, `WFP-016`, `VR-WFP-01..07`, [`api-contract.md` §13 & §39](../../contracts/api-contract.md) |
| Contract version | `v7` (§13 `approved` 2026-11-03) + amandemen aditif `§39` (`NO MIGRATION`) |
| Dependency | `BE-HRD-029` ✅, `BE-HRD-030` ✅, `BE-HRD-035` ✅, `FIN-WFP-UAT-BE-001` ✅ |
| Klasifikasi | `MEDIUM` (penguatan validasi draf, pengajuan workflow `T9`, dan applier keputusan `T9`; tanpa migrasi) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/Services` & laporan `docs/module-blueprints/human-resource/` |
| Model | Claude Opus / Antigravity Agent |
| Commit backend saat dikerjakan | `dcff39fc996ee6158127152607e6036a3bd83308` (`MHamzah`, uncommitted working tree) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **IMPLEMENTED (`dotnet build` 0 Error & `QBE Strict` 0 Violation; menunggu restart server `7184` & retest UAT)** |

---

## 1. Masalah yang diperbaiki

Penelusuran kode backend pada `HrdStaffingStandardService` dan `HrdStaffingStandardDecisionApplier` menemukan celah serius pada validasi penyimpanan draf dan siklus pengajuan persetujuan `T9`:

1. **Kode workflow `T9` tidak cocok dengan seeder resmi**: `HrdStaffingStandardService.SubmitAsync` sebelumnya mengirim `WorkflowDefinitionCode = "HRD_T9_STAFFING_STANDARD"`, sedangkan `WorkforcePlanningValueConstants.WorkflowDefinitionCodes.StaffingStandard` dan `Seeders/WorkforcePlanningRuntimeDevSeeder.cs` mendaftarkan kode `"T9"`. Akibatnya pengajuan standar ke workflow `T9` berisiko gagal menemukan definisi workflow.
2. **Pengajuan ganda, *resubmit*, dan *approver* kosong belum dijaga ketat**: `SubmitAsync` belum memeriksa workflow `Submitted`/`InProgress` aktif sebelumnya (`409 Conflict`), belum mendukung *resubmit* atas instans `Returned`/`RevisionRequested` milik dokumen yang sama via `ResubmitWorkflowAsync`, belum menyertakan `RequestContext`, `RequestCorrelationId`, dan `IdempotencyKey`, dan belum menarik kembali workflow secara *fail-closed* bila tahap aktif `T9` tidak memiliki penugasan approver (`hasActiveAssignment == false`).
3. **Penerap keputusan `T9` melewatkan variasi status workflow**: `HrdStaffingStandardDecisionApplier` hanya mengenali `"Approved"`/`"FinalApproved"` dan `"Returned"`, sehingga status `"Completed"`, `"ReturnedForRevision"`, atau `"RevisionRequested"` tidak diterapkan ke dokumen standar, dan status in-flight (`"Draft"`, `"Submitted"`, `"InProgress"`) tercatat sebagai unhandled warning.
4. **Payload tidak valid di `UpdateDraftAsync` bisa menembus ke PostgreSQL error `500`**: Enum bernilai `0` atau di luar range, angka rasio/beban/shift/jam layanan/minimum tenaga `<= 0`, aturan *skill mix* duplikat untuk `(ShiftId, CompetencyId, ProfessionId)` yang melanggar indeks unik `IX_HrdStaffingSkillMixRule_Standard_Shift_Comp_Prof`, serta FK master (`PositionId`, `ProfessionId`, `CompetencyId`, `ShiftId`) yang tidak ditemukan atau nonaktif tidak ditolak terstruktur sebagai HTTP `400`/`409`/`422`.

---

## 2. Proses bisnis

1. **Penyimpanan Draf (`PUT /staffing-standards/{id}`)**:
   - Sistem memverifikasi status dokumen (`Draft` atau `Returned`), cakupan unit (`VR-WFP-38`), dan `RowVersion` (`409`).
   - Memvalidasi setiap baris jabatan: menolak `WorkloadAnalysis` (`422`), menolak `CalculationMethod` invalid (`400`), menolak `RoundingMethod == 0` atau invalid (`422` sesuai `VR-WFP-04`), menolak nilai non-positif pada `MinimumHeadcount`, `RatioStaffQuantity`, `RatioWorkloadQuantity`, `StaffPerShift`, `ServiceHoursPerDay` (`1..24`), `ShiftsPerDay` (`1..10`), serta `ReliefFactor < 1,00` (`400`, `VR-WFP-05`).
   - Memvalidasi duplikasi `PositionId` (`409`, `VR-WFP-07`), duplikasi rule *skill mix* (`409`), dan eksistensi aktif seluruh FK master terhadap database (`400`).
2. **Pengajuan ke Workflow `T9` (`POST /staffing-standards/{id}/submit`)**:
   - Memvalidasi minimal 1 baris aktif, tanggal berlaku tidak di masa lalu (`VR-WFP-06`), kelengkapan parameter per metode (`VR-WFP-03`, `VR-WFP-04`), dan keabsahan *skill mix*.
   - Menolak `409 Conflict` bila sudah terdapat instans workflow aktif (`Submitted`/`InProgress`) untuk dokumen tersebut.
   - Membentuk `RequestContext` JSON (`summary` untuk kotak masuk persetujuan Direktur/penyetuju) lalu melanjutkan instans `Returned`/`RevisionRequested` via `ResubmitWorkflowAsync` atau membuat instans baru dengan kode definisi **`"T9"`** (`WorkflowDefinitionCodes.StaffingStandard`).
   - Jika workflow gagal dimulai atau tidak memiliki `hasActiveAssignment` pada tahap aktif, sistem menarik kembali instans workflow secara otomatis (*fail-closed*) sehingga status standar tetap `Draft`/`Returned` dan mengembalikan `400 BadRequest`.
3. **Sinkronisasi Keputusan `T9` (`HrdStaffingStandardDecisionApplier`)**:
   - Status in-flight (`Draft`, `Submitted`, `InProgress`) ditangani idempoten (`statusChanged = false`).
   - Status final disetujui (`Approved`, `FinalApproved`, `Completed`) mengaktifkan standar jika `EffectiveStartDate <= today` (dan menutup versi `Active` sebelumnya pada unit yang sama dengan `EffectiveEndDate = EffectiveStartDate - 1 hari`) atau menandai `Scheduled` bila tanggal mulai masih di masa depan.
   - Status dikembalikan (`Returned`, `ReturnedForRevision`, `RevisionRequested`) mengembalikan status standar menjadi `Returned` agar Kepala Unit dapat memperbaiki dan mengajukan ulang.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardDecisionApplier.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdWorkforcePlanningWorkflowIntegrationService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Constants/WorkforcePlanningValueConstants.cs`
- `Seeders/WorkforcePlanningRuntimeDevSeeder.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdInitialFormationBatchService.cs` (referensi pola `ResubmitWorkflowAsync` & `hasActiveAssignment`)

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardService.cs` | Menambahkan helper `ValidateDraftLines`, `ValidateDraftSkillMixRules`, `ValidateDraftMasterReferencesAsync`, dan `BuildSubmitRequestContextJson`; mengganti kode definisi `"HRD_T9_STAFFING_STANDARD"` menjadi `WorkforcePlanningValueConstants.WorkflowDefinitionCodes.StaffingStandard` (`"T9"`); menambahkan guard workflow ganda `409`, dukungan *resubmit*, `RequestContext` & `IdempotencyKey`, verifikasi `hasActiveAssignment` *fail-closed*, serta `.AsSplitQuery()` + reload bersih setelah transaksi workflow. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardDecisionApplier.cs` | Menambahkan penanganan idempoten status in-flight (`Draft`, `Submitted`, `InProgress`), penerimaan `"Completed"` untuk persetujuan, dan `"ReturnedForRevision"`/`"RevisionRequested"` untuk pengembalian revisi. |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Perilaku validasi menjadi deterministik (`400`/`409`/`422` terstruktur, tidak pernah bocor `500 DbUpdateException`); pengajuan `T9` kini menunjuk kode definisi `"T9"` yang resmi terdaftar. |
| Database | `NO MIGRATION` — tidak ada perubahan tabel maupun migrasi baru. |
| Keamanan/Auth | Menjaga `VR-WFP-38` (`404` lintas unit) dan *fail-closed* workflow `T9` jika matriks approver kosong, serta idempotensi anti-pengajuan ganda. |

---

## 4. Dokumentasi endpoint

#### Corporate / Human Resource / Workforce Planning / Staffing Standard

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | Memperbarui draf/revisi standar dengan validasi penuh enum, batas angka positif, anti-duplikasi skill mix, dan eksistensi FK master | `WorkforceStaffingStandard : Update` |
| `POST` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/submit` | Mengajukan atau mengajukan ulang standar ke workflow `T9` secara idempoten dan *fail-closed* terhadap approver kosong | `WorkforceStaffingStandard : Update` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build NewQuilvianSystemBackend\QuilvianSystemBackend.csproj --no-restore -o "...\scratch\be-build-check"` | Berhasil (`Exit 0`, `0 Error(s)`, `0` warning di `WorkforcePlanning`) | `PASS` | Output kompilasi setelah edit terakhir |
| `powershell -ExecutionPolicy Bypass -File "tooling\qbe\Invoke-QbeConformanceCheck.ps1" -Mode Strict` | Berhasil (`Exit 0`, `14 files evaluated`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS`) | `PASS` | `QBE Conformance Report` WorkingTree |
| Penelusuran kode definisi `T9` vs seeder | Terkonfirmasi `WorkforcePlanningRuntimeDevSeeder.cs:34` dan `WorkforcePlanningValueConstants.cs:20` memakai `"T9"`, sedangkan `HrdStaffingStandardService` sebelumnya memakai `"HRD_T9_STAFFING_STANDARD"` | `PASS` | `Select-String` & baca langsung seeder |
| `AUTOMATED TEST` | Tidak dijalankan sesuai kebijakan repository backend | `NOT APPLICABLE` | `AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)` |

Uji manual: `NOT RUN` (menunggu restart server `QuilvianSystemBackend.exe` di port `7184` & pengujian UAT bersama frontend).

**Tidak dijalankan:** Pengajuan live `T9` pada environment dev karena server port `7184` masih menjalankan biner lama dan pengubahan data transaksi UAT tanpa izin tulis eksplisit dihindari.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Payload dengan enum invalid (`0`/out-of-range), angka `<= 0`, duplikat skill mix, atau FK master invalid ditolak dengan HTTP `400`/`409`/`422` (bukan `500`) | Terpenuhi di source & build | `ValidateDraftLines`, `ValidateDraftSkillMixRules`, `ValidateDraftMasterReferencesAsync` |
| Submit `T9` menggunakan kode definisi `"T9"`, menolak ganda `409`, mendukung resubmit `Returned`, dan *fail-closed* bila tidak ada approver aktif | Terpenuhi di source & build; menunggu retest live | `HrdStaffingStandardService.SubmitAsync` |
| Applier `T9` mendukung `"Completed"`, `"ReturnedForRevision"`, `"RevisionRequested"` secara idempoten | Terpenuhi di source & build | `HrdStaffingStandardDecisionApplier.cs` |
| `dotnet build` (`0 Error`) dan QBE Strict (`0 VIOLATION`) | Terpenuhi | Hasil run pasca edit terakhir |
| Retest browser `RT-WFP-012`..`014` & `RT-WFP-019` | Belum dijalankan | Menunggu restart host `7184` & penyelesaian cabang frontend |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` pada folder `WorkforcePlanning`. |
| Masalah yang diketahui | Jika matriks konfigurasi approver `T9` di DB dev belum memiliki penugasan Direktur/penyetuju aktif, penolakan *fail-closed* (`400`) akan muncul dengan pesan yang jelas alih-alih meninggalkan instans workflow yatim. |
| Risiko tersisa | Host lokal `7184` PID `19452` perlu di-rebuild/restart sebelum uji API/browser live dapat menguji kode ini. |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Bagian dari 14 berkas `WorkforcePlanning` termodifikasi di `MHamzah`; belum di-commit. |
| Langkah berikutnya | Tunggu izin restart host `7184` & resolusi cabang frontend untuk melanjutkan fase FE dan retest UAT. |
