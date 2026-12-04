# Laporan Perubahan Backend — `FIN-WFP-UAT-BE-005`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-BE-005` |
| Judul | Audit & Gap-Closure Satuan Angka Beban `StaffingWorkload` (`WFP-008`) dengan Gate Persetujuan Migration |
| Slice | `S-D1` — Perencanaan Tenaga Kerja (*Perencanaan Strategis SDM*) |
| Roadmap | [`docs/module-blueprints/human-resource/roadmap/backend-roadmap.md`](../../roadmap/backend-roadmap.md) §38 (pelengkap [`BE-HRD-034`](BE-HRD-034.md)) |
| Trace | `HRD-DEC-060`, `WFP-008`, `FR-HRD-096`, `VR-WFP-08..09`, `VR-WFP-38`, [`api-contract.md` §13 & §39](../../contracts/api-contract.md) |
| Contract version | `v7` (§13 `approved` 2026-11-03) + amandemen aditif `§39` (`§39.2` tertahan gate migration) |
| Dependency | `BE-HRD-017` ✅, `BE-HRD-034` ✅, `FIN-WFP-UAT-BE-001` ✅ |
| Klasifikasi | `LIGHT` (perbaikan validasi nonaktif di `UpdateAsync`, field status jujur non-schema `IsWorkloadUnitVerified = false`, serta rancangan migrasi yang terblokir gate) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/{DTOs,Services}` & laporan `docs/module-blueprints/human-resource/` |
| Model | Claude Opus / Antigravity Agent |
| Commit backend saat dikerjakan | `dcff39fc996ee6158127152607e6036a3bd83308` (`MHamzah`, uncommitted working tree) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **PARTIAL — Validasi `UpdateAsync` & kontrak jujur `Unverified` selesai; Persistensi kolom DB `WorkloadUnit` berstatus `⛔ BLOCKED — MENUNGGU PERSETUJUAN MIGRATION`** |

---

## 1. Masalah yang diperbaiki

Pada temuan `WFP-008`, formulir **Angka Beban Kerja** (`StaffingWorkload`) hanya memiliki kolom nilai numerik (`WorkloadValue`) dan catatan sumber teks bebas (`SourceNote`), tanpa menyimpan satuan beban secara terstruktur (misalnya *"kunjungan/hari"*, *"tindakan/bulan"*). Akibatnya, saat angka beban (`1500`) dipakai pada perhitungan **Standar Kebutuhan Tenaga** metode *Rasio Beban Kerja*, sistem tidak bisa memastikan kesesuaian satuan input dengan satuan rasio standar.

Selain itu, pemeriksaan kode `HrdStaffingWorkloadService` menemukan dua celah tambahan:
1. `UpdateAsync` tidak memvalidasi eksistensi aktif `MstOrganizationUnits` dan `MstPositions` sebelum menyimpan (berbeda dengan `CreateAsync`), sehingga pembaruan ke FK tidak ditemukan berpotensi melempar error DB `500`.
2. DTO `StaffingWorkloadResponse` tidak memberi tahu UI atau konsumen API secara jujur bahwa satuan beban terstruktur belum tersimpan di skema database saat ini (sesuai aturan instruksi: dilarang mengarang penyimpanan palsu atau mem-parsing teks bebas `SourceNote`).

---

## 2. Proses bisnis & Rencana Desain Schema/Migration (Gate Persetujuan)

### 2.1 Perilaku saat ini (Non-Schema, aktif sekarang)

1. `POST` & `PUT /staffing-workloads` mevalidasi cakupan unit (`VR-WFP-38`), `SourceNote` tidak kosong (`VR-WFP-08`), rentang tanggal (`PeriodEndDate >= PeriodStartDate`), `WorkloadValue >= 0`, anti-duplikasi `(OrganizationUnitId, PositionId, PeriodStartDate)` (`VR-WFP-09`), dan eksistensi aktif master Unit & Jabatan (`IsActive && !IsDelete`).
2. `StaffingWorkloadResponse` dan `StaffingLineRecommendationResponse` secara jujur mengembalikan:
   - `WorkloadUnit = null` (pada `StaffingWorkloadResponse`)
   - `IsWorkloadUnitVerified = false`
   - `WorkloadUnitStatus = "Unverified"`
   sehingga frontend dapat menampilkan informasi transparan bahwa satuan beban berasal dari standar yang dipilih / catatan sumber dan verifikasi satuan DB masih tertunda.

### 2.2 Rancangan Perubahan Database untuk Tahap Persetujuan Migration (`⛔ BLOCKED`)

> Sesuai gerbang persetujuan pada `AGENTS.md`, `rules/backend/DATABASE_RULES.md`, dan §2.6–§5 instruksi, seluruh perubahan entitas/konfigurasi EF Core, `dotnet ef migrations add`, serta `dotnet ef database update` **TIDAK BOLEH dijalankan sebelum persetujuan eksplisit user**.

Rancangan teknis yang siap diterapkan apabila migration disetujui user:

1. **Entitas & Konfigurasi EF Core (`HrdStaffingWorkloadInput` & `HrdStaffingWorkloadInputConfiguration`)**:
   - Tambah properti nullable opsional agar kompatibel dengan baris existing (`1500`): `public string? WorkloadUnit { get; set; }` dengan panjang `[MaxLength(50)]` (`character varying(50)`).
2. **DTO Request (`UpsertStaffingWorkloadRequest`) & Respons**:
   - Tambah `[MaxLength(50)] public string? WorkloadUnit { get; set; }` pada request.
   - Untuk input baru pasca-migration, UI dan API dapat mewajibkan pemilihan/pengisian `WorkloadUnit` (dengan opsi mencocokkan satuan standar di unit tersebut bila sudah ada).
   - Di `HrdStaffingWorkloadService`, `IsWorkloadUnitVerified = !string.IsNullOrWhiteSpace(workload.WorkloadUnit)` dan `WorkloadUnitStatus = IsWorkloadUnitVerified ? "Verified" : "Unverified"`.
3. **Kompatibilitas Data Lama (`Legacy Data`, misalnya angka `1500` existing di DB dev)**:
   - Data lama memiliki `WorkloadUnit = NULL` sehingga tetap aman dan tidak rusak saat migration `ADD COLUMN "WorkloadUnit" character varying(50) NULL` berjalan (`0` kehilangan data).
   - Pada `HrdStaffingRecommendationService`, baris lama yang masih `WorkloadUnit == null` otomatis memakai `IsWorkloadUnitVerified = false` disertai peringatan kontekstual di UI, sedangkan input baru bersatuan cocok menghasilkan `IsWorkloadUnitVerified = true` dan memblokir/memperingatkan mismatch jika `WorkloadUnit` input berbeda dengan `WorkloadUnit` standar!
4. **Dampak `StaffingStandard`**: Menyelaraskan daftar satuan standar (`Kunjungan`, `Pasien`, `Tindakan`, `Shift`, `Resep`, dll.) antara modul standar dan input beban tanpa merusak satuan kustom yang sudah ada.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/HumanResource/WorkforcePlanning/Models/HrdStaffingWorkloadInput.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/StaffingWorkloadDtos.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingWorkloadService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdStaffingWorkloadController.cs`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/StaffingWorkloadDtos.cs` | Menambahkan properti read-only `WorkloadUnit` (`null`), `IsWorkloadUnitVerified` (`false`), dan `WorkloadUnitStatus` (`"Unverified"`) pada `StaffingWorkloadResponse` tanpa menyentuh entitas DB. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingWorkloadService.cs` | Menambahkan validasi master aktif `MstOrganizationUnits` dan `MstPositions` pada `UpdateAsync` (setara `CreateAsync`), serta mengisi status jujur `IsWorkloadUnitVerified = false` dan `WorkloadUnitStatus = "Unverified"` pada proyeksi list & `MapToResponse`. |

*(Catatan: `FIN-WFP-UAT-BE-001` juga telah melengkapi `HrdStaffingRecommendationService` dan `StaffingLineRecommendationResponse` dengan `IsWorkloadUnitVerified = false` dan `WorkloadUnitWarning` untuk `WorkloadRatio`.)*

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Penambahan field read-only `workloadUnit`, `isWorkloadUnitVerified`, dan `workloadUnitStatus` yang aman bagi klien lama. |
| Database | `⛔ BLOCKED — PENDING USER APPROVAL` — tidak ada perubahan skema/entity `HrdStaffingWorkloadInput`, tidak ada migration dibuat maupun dijalankan, dan data existing (`workload = 1500`) utuh 100%. |
| Keamanan/Auth | Menjaga `VR-WFP-38` (`404` pada `CreateAsync`/`UpdateAsync`/`GetByIdAsync` lintas unit) serta menolak FK master nonaktif/invalid di `UpdateAsync` sebelum menyentuh DB. |

---

## 4. Dokumentasi endpoint

#### Corporate / Human Resource / Workforce Planning / Staffing Workload

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads` | Daftar angka beban kerja dengan penanda jujur `workloadUnit = null`, `isWorkloadUnitVerified = false`, `workloadUnitStatus = "Unverified"` | `WorkforceStaffingWorkload : Read` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads/{id}` | Detail angka beban kerja | `WorkforceStaffingWorkload : Read` |
| `POST` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads` | Mencatat angka beban kerja baru (validasi aktif unit/jabatan & cakupan unit `VR-WFP-38`) | `WorkforceStaffingWorkload : Create` |
| `PUT` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads/{id}` | Memperbarui angka beban kerja (kini memvalidasi eksistensi aktif unit & jabatan sebelum menyimpan) | `WorkforceStaffingWorkload : Update` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build NewQuilvianSystemBackend\QuilvianSystemBackend.csproj --no-restore -o "...\scratch\be-build-check"` | Berhasil (`Exit 0`, `0 Error(s)`, `0` warning di `WorkforcePlanning`) | `PASS` | Output kompilasi terbaru |
| `powershell -ExecutionPolicy Bypass -File "tooling\qbe\Invoke-QbeConformanceCheck.ps1" -Mode Strict` | Berhasil (`Exit 0`, `14 files evaluated`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS`) | `PASS` | `QBE Conformance Report` WorkingTree |
| Audit skema `HrdStaffingWorkloadInput.cs` | Terkonfirmasi tidak ada kolom `WorkloadUnit`; properti yang ada hanya `WorkloadValue`, `SourceNote`, serta relasi unit/jabatan/periode | `PASS` | `HrdStaffingWorkloadInput.cs` |
| Persistensi kolom `WorkloadUnit` & migrasi EF Core | Tidak dikerjakan karena terblokir gerbang persetujuan migration | `NOT RUN` (`BLOCKED`) | Aturan §2.6 & §5 instruksi (`BLOCKED — menunggu persetujuan migration`) |
| `AUTOMATED TEST` | Tidak dijalankan sesuai kebijakan repository backend | `NOT APPLICABLE` | `AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)` |

Uji manual: `NOT RUN` (menunggu restart backend `7184` & keputusan user atas gate migration `WFP-008`).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Hasil audit kolom DB `HrdStaffingWorkloadInput` dan rencana desain schema + strategi kompatibilitas data lama (`1500`) terdokumentasi | Terpenuhi | Bagian 2.2 dokumen ini & `api-contract.md §39.2` |
| `UpdateAsync` memvalidasi master aktif Unit & Jabatan seperti `CreateAsync`; respons mengekspos status jujur `IsWorkloadUnitVerified = false` tanpa pemalsuan/parsing `SourceNote` | Terpenuhi di source & build | `HrdStaffingWorkloadService.cs`, `StaffingWorkloadDtos.cs` |
| Implementasi kolom DB persisten + migration EF Core untuk `WorkloadUnit` (`WFP-008`) | **Belum terpenuhi (`BLOCKED`)** | Menunggu persetujuan eksplisit pengguna sebelum menambah kolom & menjalankan `dotnet ef migrations add` / `database update` |
| `dotnet build` (`0 Error`) & `QBE Strict` (`0 VIOLATION`) | Terpenuhi | Hasil run pasca edit terakhir |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Masalah yang diketahui | `HrdStaffingWorkloadInput` belum menyimpan kolom satuan persisten `WorkloadUnit` di PostgreSQL; ditandai jelas sebagai `BLOCKED` agar tidak terjadi penyimpanan palsu. |
| Risiko tersisa | Selama migration belum disetujui, operator tetap harus mencocokkan sendiri satuan angka beban terhadap satuan pada baris standar (dibantu label peringatan di UI/API). |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Bagian dari 14 berkas `WorkforcePlanning` termodifikasi di `MHamzah`; belum di-commit. |
| Langkah berikutnya | Minta keputusan user: apakah menyetujui penambahan kolom `WorkloadUnit` nullable + EF migration (`WFP-008`), atau mempertahankan status `Unverified` terblokir gate migration untuk rilis ini. |
