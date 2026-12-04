# Laporan Perubahan Backend — `FIN-WFP-UAT-BE-004`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-BE-004` |
| Judul | Audit & Penambahan Kontrak Baca `PositionFormation` untuk Detail dan Provenance Batch (`WFP-005`, `WFP-012`) |
| Slice | `S-D1` — Perencanaan Tenaga Kerja (*Perencanaan Strategis SDM*) |
| Roadmap | [`docs/module-blueprints/human-resource/roadmap/backend-roadmap.md`](../../roadmap/backend-roadmap.md) §38 (pelengkap [`BE-HRD-032`](BE-HRD-032.md)) |
| Trace | `HRD-DEC-062`, `WFP-005`, `WFP-012`, `FR-HRD-098..100`, `VR-WFP-10`, `VR-WFP-38`, [`api-contract.md` §13 & §39](../../contracts/api-contract.md) |
| Contract version | `v7` (§13 `approved` 2026-11-03) + amandemen aditif `§39` (`NO MIGRATION`) |
| Dependency | `BE-HRD-017` ✅, `BE-HRD-032` ✅, `BE-HRD-033` ✅ |
| Klasifikasi | `LIGHT` (penambahan endpoint baca detail `GET /{id}` & filter opsional baca-saja dengan tetap mempertahankan perilaku default) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/{Controllers,DTOs,Services}` & laporan `docs/module-blueprints/human-resource/` |
| Model | Claude Opus / Antigravity Agent |
| Commit backend saat dikerjakan | `dcff39fc996ee6158127152607e6036a3bd83308` (`MHamzah`, uncommitted working tree) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **IMPLEMENTED (`dotnet build` 0 Error & `QBE Strict` 0 Violation; menunggu restart server `7184` & retest UAT)** |

---

## 1. Masalah yang diperbaiki

Saat batch formasi awal (seperti `IFB-000001`) atau rencana tahunan disetujui dengan tanggal mulai berlaku di masa depan (misalnya bulan berikutnya), sistem sudah berhasil membentuk baris di `HrdPositionFormation`. Namun endpoint `GET /api/v1/corporate/human-resource/workforce-planning/position-formations` secara default hanya menampilkan baris yang `EffectiveStartDate <= hari ini`. Akibatnya:

1. Dari halaman detail batch atau riwayat, pengguna tidak memiliki tautan/filter mudah untuk melihat **semua formasi yang lahir dari batch/dokumen sumber tertentu** maupun melihat **formasi terjadwal** (*effective di masa depan*), sehingga muncul kesan seolah batch `Applied` belum membuat formasi (`WFP-005`).
2. `HrdPositionFormationController` belum menyediakan endpoint `GET /{id:guid}` untuk meninjau detail satu versi formasi langsung dari `CreatedFormationId` pada baris batch.

**Contoh konkret rumah sakit (RS MMC):**
Batch `IFB-000001` disahkan hari ini (`2026-11-30`) dengan `EffectiveStartDate = 2026-12-01` sehingga melahirkan `CreatedFormationId`. Tab default **Buku Formasi** pada tanggal hari ini (`2026-11-30`) tetap sah hanya menampilkan formasi yang berlaku hari ini (`Active`). Ketika HRD membuka tab/filter **Formasi Terjadwal** (`scheduledOnly=true` / `includeScheduled=true`), menelusuri asal batch (`sourceDocumentId=<IFB-000001>`), atau mengklik langsung baris formasi (`GET .../position-formations/{id}`), sistem menampilkan data tersebut lengkap dengan status jujur `EffectiveStatus = "Scheduled"` dan `ReferenceDate = 2026-11-30`, sembari tetap menjaga pembatasan unit `VR-WFP-38` serta larangan ubah langsung `405 Method Not Allowed` (`VR-WFP-10`).

---

## 2. Proses bisnis

1. **Pembacaan Default Buku Formasi (`GET /position-formations`)**: Ketika tidak memakai filter jadwal/dokumen khusus, perilaku `FORMATION_CARRIES_FORWARD` (`EffectiveStartDate <= targetDate && (EffectiveEndDate == null || EffectiveEndDate >= targetDate)`) tidak berubah sama sekali.
2. **Pembacaan Formasi Terjadwal atau Berdasarkan Dokumen Sumber**:
   - Filter opsional `ScheduledOnly=true` mengambil formasi masa depan (`EffectiveStartDate > targetDate`).
   - Filter opsional `IncludeScheduled=true` mengambil formasi aktif maupun masa depan.
   - Filter `SourceDocumentId` (+ opsional `SourceType`) tanpa parameter `Date` mengembalikan seluruh formasi hasil dokumen sumber tersebut, lengkap dengan label `EffectiveStatus` (`"Active"`, `"Scheduled"`, atau `"Superseded"`).
3. **Pembacaan Detail per ID (`GET /position-formations/{id}`)**: Mengembalikan detail satu versi formasi dari `CreatedFormationId`, tetap mengembalikan `404` bila berada di luar unit scope Kepala Unit (`VR-WFP-38`).
4. **Larangan Tulis Langsung**: Rute catch-all `POST/PUT/PATCH/DELETE` tetap aktif dan mengembalikan `405 Method Not Allowed` (`NO_DIRECT_FORMATION_EDIT`).

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdPositionFormationController.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/IHrdPositionFormationService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdPositionFormationService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/PositionFormationDtos.cs`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/PositionFormationDtos.cs` | Menambahkan field respons read-only `EffectiveStatus` dan `ReferenceDate` pada `PositionFormationResponse`; menambahkan filter query opsional `SourceDocumentId`, `SourceType`, `IncludeScheduled`, dan `ScheduledOnly` pada `PositionFormationPagedQuery`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/IHrdPositionFormationService.cs` | Menambahkan deklarasi `GetFormationByIdAsync(Guid id, Guid currentUserId, CancellationToken)`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdPositionFormationService.cs` | Menerapkan filter `SourceDocumentId`, `SourceType`, `ScheduledOnly`, `IncludeScheduled` (mempertahankan perilaku default), menghitung `EffectiveStatus` di `MapToResponse`, dan mengimplementasikan `GetFormationByIdAsync` dengan guard `VR-WFP-38`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdPositionFormationController.cs` | Menambahkan action `[HttpGet("{id:guid}")]` dengan `[AccessAction("Read", ..., SortOrder = 3)]` dan `[AccessPermission("WorkforcePositionFormation", "Read")]` sebelum catch-all `DirectWriteNotAllowed()`. |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Penambahan field read-only dan parameter query opsional pada `GET /position-formations`, plus endpoint baru `GET /position-formations/{id}`. Kompatibel ke belakang 100%. |
| Database | `NO MIGRATION` — pembacaan murni tabel `HrdPositionFormation` yang ada. |
| Keamanan/Auth | Tetap memakai `WorkforcePositionFormation : Read`, menerapkan pembatasan unit `VR-WFP-38` (`404` untuk ID/unit di luar cakupan), dan mempertahankan `405 Method Not Allowed` untuk operasi tulis. |

---

## 4. Dokumentasi endpoint

#### Corporate / Human Resource / Workforce Planning / Position Formation

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations` | Daftar formasi efektif default (`Date`), atau filter opsional `SourceDocumentId`, `SourceType`, `IncludeScheduled`, `ScheduledOnly` | `WorkforcePositionFormation : Read` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations/history` | Seluruh riwayat versi satu unit × jabatan beserta `EffectiveStatus` | `WorkforcePositionFormation : Read` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations/{id}` | Detail satu versi formasi (termasuk status `Scheduled`) dengan batas unit scope `VR-WFP-38` | `WorkforcePositionFormation : Read` |
| `POST/PUT/PATCH/DELETE` | `/api/v1/corporate/human-resource/workforce-planning/position-formations/*` | Ditolak `405 Method Not Allowed` (`VR-WFP-10` / `NO_DIRECT_FORMATION_EDIT`) | `WorkforcePositionFormation : Read` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build NewQuilvianSystemBackend\QuilvianSystemBackend.csproj --no-restore -o "...\scratch\be-build-check"` | Berhasil (`Exit 0`, `0 Error(s)`, `0` warning di `WorkforcePlanning`) | `PASS` | Hasil kompilasi terbaru |
| `powershell -ExecutionPolicy Bypass -File "tooling\qbe\Invoke-QbeConformanceCheck.ps1" -Mode Strict` | Berhasil (`Exit 0`, `14 files evaluated`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS`) | `PASS` | `QBE Conformance Report` WorkingTree |
| Pemeriksaan pairing izin `[AccessAction]` & `[AccessPermission]` | Terkonfirmasi `GetById` memakai `("Read", ...)` + `("WorkforcePositionFormation", "Read")` identik dengan `Get` dan `GetHistory` | `PASS` | `HrdPositionFormationController.cs` & `AccessPermissionService.cs` |
| `AUTOMATED TEST` | Tidak dijalankan sesuai kebijakan repository backend | `NOT APPLICABLE` | `AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)` |

Uji manual: `NOT RUN` (host backend `localhost:7184` PID `19452` belum di-restart untuk memuat rute `GET /{id}` dan parameter query baru).

**Tidak dijalankan:** Pengujian HTTP langsung ke `GET .../position-formations/{id}` pada server yang sedang berjalan karena PID `19452` belum di-restart.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Perilaku default `GET /position-formations` (`effective on date`) tidak rusak | Terpenuhi | Cabang `else` default pada `HrdPositionFormationService.GetEffectiveFormationsAsync` tetap identik |
| Filter `includeScheduled` / `scheduledOnly` / `sourceDocumentId` dan endpoint `GET /{id}` menghormati `VR-WFP-38` | Terpenuhi di source & build; menunggu retest live | `HrdPositionFormationService.cs`, `HrdPositionFormationController.cs` |
| `405` penulisan langsung tetap aman dan ter-route benar terhadap `{id:guid}` | Terpenuhi | `[HttpGet("{id:guid}")]` terdaftar untuk `GET`, `DirectWriteNotAllowed()` mencakup `POST/PUT/PATCH/DELETE` |
| `dotnet build` (`0 Error`) & `QBE Strict` (`0 VIOLATION`) | Terpenuhi | Hasil run pasca edit terakhir |
| Retest browser `RT-WFP-006`, `RT-WFP-007`, `RT-WFP-015` | Belum dijalankan | Menunggu restart host `7184` & penyelesaian cabang frontend |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Endpoint `GET /position-formations/{id}` baru aktif setelah backend `7184` di-rebuild/restart. |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Bagian dari 14 berkas `WorkforcePlanning` termodifikasi di `MHamzah`; belum di-commit. |
| Langkah berikutnya | Setelah cabang FE diselaraskan dan host `7184` di-restart, integrasikan tab/filter *Terjadwal* dan tautan provenance `IFB` di frontend (`FE-002`, `FE-003`). |
