# PLAN-REPAIR-035 — Pembentukan berkas Serah Terima Pekerjaan (checklist bawaan + Master Template Offboarding)

```yaml
plan_id: PLAN-REPAIR-HRD-035
issue: ../issue/issue-035-serah-terima-pekerjaan-tidak-terbentuk-template-kosong.md
status_rencana: SELESAI
tanggal_rencana: "2026-12-11"
diputuskan_oleh: "Pengguna"
tanggal_keputusan: "2026-12-11"
basis_source_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
basis_source_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
```

---

## 1. Register status pengerjaan

| ID perbaikan | Menutup | Ringkasan | Area | Prioritas | Task ID | Status | Bukti |
| --- | --- | --- | --- | :---: | --- | --- | --- |
| `FIX-HRD-035-01` | `ISS-HRD-035-01` | Fallback 3 tugas serah terima standar RS saat `MstOffboardingTemplate` kosong + endpoint & modal buat berkas serah terima manual dari pemisahan aktif | BE + FE | 1 | `PLAN-REPAIR-035` | ✅ SELESAI | `OffboardingHandoverService.cs`, `OffboardingHandoverController.cs`, `ResignationLifecycleHandoffService.cs`, `handover-list-view.jsx`, `separation-service.js`; xUnit `PlanRepair035` PASS, CSS 0 temuan, ESLint/Build PASS |
| `FIX-HRD-035-02` | `ISS-HRD-035-02` | Buat API CRUD Master Template Offboarding & butir tugasnya (`MstOffboardingTemplate` / `MstOffboardingTemplateTask`) | BE | 2 | `PLAN-REPAIR-035` | ✅ SELESAI | `OffboardingTemplateDtos.cs`, `IOffboardingTemplateService.cs`, `OffboardingTemplateService.cs`, `OffboardingTemplateController.cs`, `Program.cs`; `dotnet build` 0 error, xUnit PASS, QBE PASS |
| `FIX-HRD-035-03` | `ISS-HRD-035-02` | Buat layar Master Template Offboarding di frontend (`/hr/separation/offboarding-templates`) | FE | 2 | `PLAN-REPAIR-035` | ✅ SELESAI | `src/app/hr/separation/offboarding-templates/page.jsx`, `offboarding-templates-view.jsx`, `separation-service.js`; CSS 0 temuan, ESLint 0 error, `npm run build` PASS |
| `FIX-HRD-035-04` | `ISS-HRD-035-T1` | Integrasikan pembentukan berkas serah terima otomatis pada handoff Pensiun + opsi buka manual untuk PHK | BE | 3 | `PLAN-REPAIR-035` | ✅ SELESAI | `RetirementService.cs` (`HandoffAsync`), `OffboardingHandoverService.cs` (`CreateFromSeparationAsync`), `dotnet build` 0 error, QBE PASS |

**Ringkasan: 4 dari 4 perbaikan selesai (`K-035-01` = Opsi A, `K-035-02` = Opsi 1). Catatan: `VISUAL CHECK: NOT FEASIBLE` (server lokal tidak aktif saat validasi); admin perlu memberi hak akses `OffboardingTemplate` (`Read`/`Create`/`Update`) pada Akses Role saat go-live.**

---

## 2. Solusi terpilih per temuan

### ISS-HRD-035-01 & ISS-HRD-035-02 — Berkas serah terima tidak terbentuk karena `MstOffboardingTemplate` kosong & tanpa layar master

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | **Keduanya secara bertahap:** (1) saat `ResolveTemplateAsync` mengembalikan `null`, buat `WfpOffboardingChecklist` dengan `OffboardingTemplateId = null` dan 3 butir tugas serah terima bawaan standar RS (Serah Terima Pekerjaan Unit, Serah Terima Dokumen Kerja, Pengembalian Kunci/Sarana Unit) + tombol "Buka Berkas Serah Terima" bagi pemisahan aktif yang belum punya checklist; (2) sediakan API & layar **Master Template Offboarding** sehingga begitu RS mengisi template aktif, sistem otomatis memakai template RS. | Alur S-37 langsung bekerja tanpa blokir hari ini (tanpa migration); rumah sakit tetap mendapat kendali penuh untuk menyesuaikan butir serah terima per unit/jenis pemberhentian sebelum go-live; memanfaatkan tabel `MstOffboardingTemplate` yang sudah ada. | Membutuhkan 2 tahap pengerjaan (Tahap 1 cepat untuk fallback, Tahap 2 untuk master UI). |
| B | **Hanya layar Master Template Offboarding** (tanpa fallback bawaan; bila template kosong, handoff tetap tidak membuat checklist atau menolak handoff). | Memaksa rumah sakit mengisi master dulu sebelum operasional. | Jika satu unit baru belum dipetakan template default, handoff bisa gagal atau kembali kosong seperti sekarang. |
| C | **Hanya checklist serah terima bawaan** (tanpa layar Master Template Offboarding). | Paling cepat dikerjakan (1 task backend saja). | Daftar tugas bawaan bersifat statis di kode; rumah sakit tidak bisa menyesuaikan daftar tugas untuk tenaga klinis vs non-klinis tanpa ubah kode, dan tabel `MstOffboardingTemplate` tetap tidak terpakai. |

**Solusi terpilih (rekomendasi): Opsi A** — menunggu pengesahan pemilik pada keputusan **`K-035-01`**.

1. Kolom `WfpOffboardingChecklist.OffboardingTemplateId` (`WfpOffboardingChecklist.cs:14`) dan `WfpOffboardingTask.OffboardingTemplateTaskId` (`WfpOffboardingTask.cs:13`) **sudah bertipe nullable `Guid?`**, sehingga Opsi A tahap 1 maupun tahap 2 **tidak memerlukan migration database**.
2. Mengikuti pola konsisten yang sudah sukses di **Template Onboarding** (`HrdOnboardingTemplateController` + layar Template Onboarding).

**Kenapa bukan opsi lain.** Opsi B rentan memblokir operasional jika template default lupa dibuat/nonaktif; Opsi C meninggalkan dua tabel master (`MstOffboardingTemplate` dan `MstOffboardingTemplateTask`) yatim tanpa antarmuka pengelolaan.

### ISS-HRD-035-T1 — Pembentukan berkas serah terima untuk Pensiun dan PHK

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Otomatis buat berkas serah terima saat handoff **Resign** dan **Pensiun** (memakai template jenis `Resignation`/`Retirement`/`General` atau fallback bawaan), sedangkan untuk **PHK** disediakan tombol opsional **"Buka Berkas Serah Terima"** dari layar Serah Terima Pekerjaan. | Sesuai praktik umum RS: pegawai resign dan pensiun menjalani masa transisi terencana, sedangkan PHK tertentu (mis. pelanggaran berat) tidak selalu melalui serah terima oleh pegawai bersangkutan. | Menambah 1 helper terpusat yang dipanggil oleh `ResignationLifecycleHandoffService` dan `RetirementService`. |
| B | Otomatis untuk ketiganya (Resign, Pensiun, PHK). | Seragam di semua jalur pemberhentian. | PHK mendadak yang pegawai tidak hadir lagi akan menimbulkan berkas serah terima menggantung yang harus dibatalkan manual. |

**Solusi terpilih (rekomendasi): Opsi A** — menunggu keputusan pemilik pada **`K-035-02`**.

---

## 3. Skema tampilan sebelum → sesudah

### Layar 1 — Serah Terima Pekerjaan (`handover-list-view.jsx`)

```text
SEBELUM:
+-----------------------------------------------------------------------+
| Pemberhentian & Pensiun · Serah Terima Pekerjaan                      |
| (tidak ada tombol buat berkas dari pemisahan aktif)                   |
| [ Total: 0 ] [ Aktif: 0 ] [ Dalam Proses: 0 ] [ Selesai: 0 ]          |
| Daftar kosong: "Belum ada berkas serah terima pekerjaan."             |
+-----------------------------------------------------------------------+

SESUDAH:
+-----------------------------------------------------------------------+
| Pemberhentian & Pensiun · Serah Terima Pekerjaan                      |
|                       [ Kelola Template* ] [ + Buka Berkas Serah Terima]|
| [ Total: 2 ] [ Aktif: 1 ] [ Dalam Proses: 1 ] [ Selesai: 0 ]          |
|-----------------------------------------------------------------------|
| Filter: [ Cari nomor / nama pegawai ] [ Semua Status ▾ ] [ Reset ]    |
|-----------------------------------------------------------------------|
| No. Berkas | Pegawai | Unit | Jenis | Progres | Status | Aksi         |
| OFB-...    | Citra L.| IGD  | Resign| 0 / 3   | Aktif  | [ Rincian ]  |
+-----------------------------------------------------------------------+
* Tampil jika Opsi A/B (Master Template Offboarding) disetujui dan user berizin.
```

### Layar 2 (bila Master Template Offboarding disetujui) — Master Template Offboarding

```text
SESUDAH (mengikuti pola layar Template Onboarding):
+-----------------------------------------------------------------------+
| Pemberhentian & Pensiun · Master Template Offboarding                 |
|                                              [ + Tambah Template ]    |
|-----------------------------------------------------------------------|
| Filter: [ Cari kode / nama ] [ Jenis Pemberhentian ▾ ] [ Status ▾ ]   |
|-----------------------------------------------------------------------|
| Kode | Nama Template | Jenis | Cakupan | Jumlah Tugas | Default | Aksi|
| TPL-OFF-STD | Standar Serah Terima RS | General | Semua | 3 | Ya |... |
+-----------------------------------------------------------------------+
Modal / Halaman Rincian Template:
- Info header: Kode*, Nama*, Jenis Pemberhentian* (General/Resignation/Retirement/Termination),
  Unit/Departemen (opsional), Target Hari Penyelesaian, [✓] Jadikan Default, Status Aktif
- Tabel Daftar Tugas Template: [ + Tambah Tugas ]
  Kode Tugas | Nama Tugas | Kategori | Wajib | Wajib Dokumen | Batas Hari (H-n) | Aksi
```

**Tabel Wilayah, Tombol, dan Keadaan (Layar Serah Terima):**

| Wilayah / Tombol | Isi / Perilaku |
| --- | --- |
| Tombol `+ Buka Berkas Serah Terima` | Aktif bagi petugas berizin `OffboardingHandoverAdministration:ManageTasks`. Membuka modal pilih pemisahan aktif yang belum punya berkas serah terima, opsional pilih template offboarding (kosong = pakai template cocok/bawaan), lalu memanggil `POST .../handovers`. |
| Tombol `Kelola Template` | Navigasi ke `/hr/separation/offboarding-templates` (atau master data terkait) bagi petugas berizin `OffboardingTemplate:Read`. |
| Keadaan kosong | Tetap menampilkan panduan *"Belum ada berkas serah terima. Berkas otomatis terbentuk saat handoff pengunduran diri/pensiun, atau klik Buka Berkas Serah Terima."* |

**Alur Proses Bisnis (contoh konkret):**
1. **Tujuan:** Memastikan seluruh tanggung jawab kerja, dokumen unit, dan inventaris operasional pegawai yang keluar diserahkan dan diverifikasi atasan sebelum hari terakhir kerja.
2. **Pelaku:** Staf SDM (melakukan handoff / mengelola template), Pegawai yang keluar (menyerahkan tugas), Atasan Langsung / Kepala Unit (menambah tugas spesifik unit & memverifikasi penyelesaian).
3. **Contoh konkret:** Ns. Citra Lestari mengundurkan diri dengan hari kerja terakhir `11 Januari 2027`. Saat SDM menekan **Handoff** pada pengunduran diri Citra:
   - Sistem mencari `MstOffboardingTemplate` aktif yang paling cocok (urutan: unit/departemen/jabatan → default jenis `Resignation` → default `General`).
   - Bila ditemukan (mis. `TPL-OFF-KLINIS` dengan 4 tugas), sistem menyalin 4 tugas tersebut ke `WfpOffboardingChecklist`.
   - Bila belum ada template aktif di database, sistem tetap membuat `WfpOffboardingChecklist` dengan 3 butir bawaan standar RS:
     1. `HO-UNIT-01` — *Serah terima tanggung jawab pekerjaan & jadwal dinas unit* (`WorkUnitHandover`, wajib, batas H-3 sebelum hari terakhir kerja = `8 Januari 2027`)
     2. `HO-DOC-02` — *Serah terima dokumen kerja, berkas fisik/digital, dan logbook* (`DocumentHandover`, wajib, batas H-2 = `9 Januari 2027`)
     3. `HO-ASSET-03` — *Pengembalian kunci ruangan, kartu akses unit, dan inventaris kerja* (`PhysicalAssetHandover`, wajib, batas H-1 = `10 Januari 2027`)
   - Citra menyerahkan masing-masing tugas di layar Serah Terima Pekerjaan (`Pending` → `Submitted`), lalu atasan memverifikasi (`Submitted` → `Approved`), hingga progres 100% dan checklist diselesaikan (`Completed`).

**Endpoint API (gaya Swagger):**

### Corporate / Human Resource / Lifecycle Management / Offboarding Handover
Base URL: `api/v1/corporate/human-resource/lifecycle-management/handovers`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/` *(Rencana — baru)* | Membuka berkas serah terima untuk pemisahan pegawai aktif yang belum memiliki berkas | `OffboardingHandoverAdministration : ManageTasks` | `CreateHandoverChecklistRequest` (`employeeSeparationId`, `offboardingTemplateId?`) | `ApiResponse<HandoverChecklistDetailResponse>` |
| `GET` | `/` | Melihat daftar berkas serah terima (sudah tersedia) | `OffboardingHandoverAdministration : Read` | Query `status`, `search`, `pageNumber`, `pageSize` | `ApiResponse<PagedResult<HandoverChecklistListResponse>>` |
| `POST` | `/{id}/tasks` | Menambah butir tugas serah terima manual (sudah tersedia) | `OffboardingHandoverAdministration : ManageTasks` | `AddHandoverTaskRequest` | `ApiResponse<HandoverTaskResponse>` |
| `PUT` | `/{id}/tasks/{taskId}/submit` | Menyerahkan tugas serah terima (sudah tersedia) | `OffboardingHandoverAdministration : SubmitTask` | `SubmitHandoverTaskRequest` | `ApiResponse<HandoverTaskResponse>` |
| `PUT` | `/{id}/tasks/{taskId}/verify` | Memverifikasi tugas serah terima oleh atasan (sudah tersedia) | `OffboardingHandoverAdministration : VerifyTask` | `VerifyHandoverTaskRequest` | `ApiResponse<HandoverTaskResponse>` |
| `POST` | `/{id}/complete` | Menyelesaikan berkas serah terima saat 100% tugas wajib disetujui (sudah tersedia) | `OffboardingHandoverAdministration : VerifyTask` | `-` | `ApiResponse<HandoverChecklistDetailResponse>` |

### Corporate / Human Resource / Lifecycle Management / Offboarding Template *(Rencana — bila Opsi A atau B disetujui)*
Base URL: `api/v1/corporate/human-resource/lifecycle-management/offboarding-templates`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Melihat daftar master template offboarding | `OffboardingTemplate : Read` | Query `separationType`, `isActive`, `search`, `pageNumber`, `pageSize` | `ApiResponse<PagedResult<OffboardingTemplateListResponse>>` |
| `GET` | `/{id}` | Melihat rincian template beserta daftar tugasnya | `OffboardingTemplate : Read` | `-` | `ApiResponse<OffboardingTemplateDetailResponse>` |
| `POST` | `/` | Membuat template offboarding baru | `OffboardingTemplate : Create` | `CreateOffboardingTemplateRequest` | `ApiResponse<OffboardingTemplateDetailResponse>` |
| `PUT` | `/{id}` | Mengubah header template offboarding | `OffboardingTemplate : Update` | `UpdateOffboardingTemplateRequest` | `ApiResponse<OffboardingTemplateDetailResponse>` |
| `PATCH` | `/{id}/status` | Mengaktifkan / menonaktifkan template offboarding | `OffboardingTemplate : Update` | `ToggleStatusRequest` | `ApiResponse<OffboardingTemplateDetailResponse>` |
| `POST` | `/{id}/tasks` | Menambahkan butir tugas ke template | `OffboardingTemplate : Update` | `OffboardingTemplateTaskRequest` | `ApiResponse<OffboardingTemplateTaskResponse>` |
| `PUT` | `/{id}/tasks/{taskId}` | Mengubah butir tugas template | `OffboardingTemplate : Update` | `OffboardingTemplateTaskRequest` | `ApiResponse<OffboardingTemplateTaskResponse>` |
| `DELETE` | `/{id}/tasks/{taskId}` | Menghapus (soft-delete) butir tugas template | `OffboardingTemplate : Update` | `-` | `ApiResponse<object>` |

---

## 4. Rincian perbaikan

### FIX-HRD-035-01 — Fallback checklist serah terima bawaan & inisiasi manual dari pemisahan aktif

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-035-01` |
| **Area** | Backend + Frontend |
| **Jenis perubahan** | Source backend + tombol/modal buka berkas di `handover-list-view.jsx` (tanpa migration) |
| **Berkas yang diubah** | BE: `LifecycleManagement/Services/ResignationLifecycleHandoffService.cs` (baris 96–174), `LifecycleManagement/Services/OffboardingHandoverService.cs`, `LifecycleManagement/Controllers/OffboardingHandoverController.cs`; FE: `src/lib/services/hr/separation-service.js`, `src/components/view/hr/separation/handover-list-view.jsx` |
| **Radius dampak** | Alur handoff pengunduran diri dan layar Serah Terima Pekerjaan. Tidak memengaruhi Exit Clearance yang sudah berjalan. |
| **Bergantung pada** | `K-035-01` |

**Langkah.**

1. Ekstrak method bersama (mis. `BuildChecklistForSeparationAsync`) yang mencoba `ResolveTemplateAsync` dulu; bila `template == null` dan `requestedTemplateId == null`, buat `WfpOffboardingChecklist` dengan `OffboardingTemplateId = null` dan 3 butir `WfpOffboardingTask` bawaan standar RS (`WorkUnitHandover`, `DocumentHandover`, `PhysicalAssetHandover`).
2. Gunakan `NumberSeriesAllocator` untuk nomor `OFB-yyyyMM-NNNN` (selaras dengan perbaikan nomor seri pada `PLAN-REPAIR-037`).
3. Tambahkan endpoint `POST api/v1/corporate/human-resource/lifecycle-management/handovers` untuk membuat berkas serah terima bagi `TrxEmployeeSeparation` aktif yang belum memiliki `WfpOffboardingChecklist` (idempoten: tolak `409` jika sudah punya), sekaligus tautkan `TrxExitClearance.OffboardingChecklistId` jika berkas clearance-nya sudah ada.
4. Di `handover-list-view.jsx`, tambahkan tombol **+ Buka Berkas Serah Terima** di Hero agar berkas pemisahan lama (seperti milik Rani/Hadi/Wulan saat uji) juga dapat dibuatkan serah terima langsung dari UI.

**Acceptance criteria.**

1. Dengan tabel `MstOffboardingTemplate` kosong, jalankan handoff pengunduran diri baru → respons handoff mengembalikan `offboardingChecklistId != null` dan `createdTaskCount = 3`.
2. Di layar **Serah Terima Pekerjaan**, berkas muncul, petugas dapat menambah tugas tambahan, pegawai menyerahkan tugas (`Submitted`), atasan memverifikasi (`Approved`), dan berkas selesai 100% (`Completed`).
3. Untuk berkas pemisahan aktif yang sebelumnya belum punya checklist, klik **+ Buka Berkas Serah Terima** berhasil membuat berkas; percobaan kedua untuk pemisahan yang sama ditolak `409 Conflict`.

**Verifikasi.** `dotnet build`, unit test handoff tanpa template & dengan template, `npm run lint:errors`, `npm run build`, dan uji live langkah S-37.

**Risiko.** Jika pengguna secara eksplisit memilih `offboardingTemplateId` yang tidak ada/nonaktif, endpoint tetap wajib menolak `400 Bad Request` (bukan diam-diam jatuh ke bawaan).

---

### FIX-HRD-035-02 — API CRUD Master Template Offboarding

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-035-02` |
| **Area** | Backend |
| **Jenis perubahan** | Controller, service, dan DTO baru di `LifecycleManagement` (tanpa migration — model `MstOffboardingTemplate` & `MstOffboardingTemplateTask` sudah ada) |
| **Berkas yang diubah** | Baru: `OffboardingTemplateController.cs`, `OffboardingTemplateService.cs`, `IOffboardingTemplateService.cs`, `OffboardingTemplateDtos.cs`; Registrasi DI di `Program.cs` |
| **Radius dampak** | Menambah entri `[AccessController]` `OffboardingTemplate` pada menu Akses Role; perlu pemberian izin role bagi admin SDM. |
| **Bergantung pada** | `K-035-01` (bila Opsi A atau B dipilih) |

**Langkah.**

1. Periksa `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` sebelum membuat file baru (tidak menambah model tabel baru karena `MstOffboardingTemplate` sudah eksis).
2. Implementasikan endpoint CRUD `OffboardingTemplate` dan sub-resource `/{id}/tasks` dengan validasi kode unik, `SeparationType` valid (`General`, `Resignation`, `Retirement`, `Termination`), dan aturan hanya satu `IsDefault` per kombinasi `(SeparationType, OrganizationUnitId, DepartmentId)` yang aktif.
3. Registrasikan service pada `Program.cs` dan tambahkan unit test layanan.

**Acceptance criteria.**

1. Admin SDM dapat membuat template `TPL-OFF-KLINIS` (`SeparationType = "Resignation"`, `IsDefault = true`) beserta 4 tugas, mengubahnya, menonaktifkannya, dan menghapus butir tugasnya.
2. Ketika template aktif tersebut ada, handoff resign otomatis memakai 4 tugas dari `TPL-OFF-KLINIS` (bukan 3 butir bawaan).

**Verifikasi.** `dotnet build`, `Invoke-QbeConformanceCheck.ps1`, dan unit test layanan.

**Risiko.** Perlu mendaftarkan izin `OffboardingTemplate` pada role Admin/Manajer SDM melalui Akses Role setelah deploy.

---

### FIX-HRD-035-03 — Layar Master Template Offboarding di frontend

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-035-02` |
| **Area** | Frontend |
| **Jenis perubahan** | Route, view, service, dan entri menu/navigasi HRD |
| **Berkas yang diubah** | Baru: `src/app/hr/separation/offboarding-templates/page.jsx`, `src/components/view/hr/separation/offboarding-templates-view.jsx`; Ubah: `src/lib/services/hr/separation-service.js`, `src/components/view/hr/separation/handover-list-view.jsx` (tombol pintas *Kelola Template*) |
| **Radius dampak** | Menu Pemberhentian & Pensiun. Memakai base component standar Quilvian (`Hero`, `DataFilter`, `DataTable`, `ConfirmModal`, `BaseInputField`, `BaseSelectField`, `BaseButton`, `StatusBadge`, `ToastStack`). |
| **Bergantung pada** | `FIX-HRD-035-02` |

**Langkah.**

1. Tambahkan method CRUD `offboardingTemplates` di `separation-service.js`.
2. Bangun halaman daftar + modal/panel detail kelola tugas template mengikuti pola layar **Template Onboarding** (`onboarding-templates-list-view.jsx`) dengan base component Quilvian tanpa CSS hardcoded.
3. Tambahkan tombol pintas `Kelola Template` di `handover-list-view.jsx` yang hanya muncul bila user punya `OffboardingTemplate:Read`.

**Acceptance criteria.**

1. Petugas SDM berizin dapat membuat, mengedit, menambah/hapus butir tugas, dan mengaktifkan/menonaktifkan template offboarding dari browser.
2. Pengguna tanpa izin `OffboardingTemplate:Read` melihat alert akses terbatas dan tidak melihat tombol mutasi.

**Verifikasi.** `npm run lint:errors`, `npm run build`, dan uji live browser CRUD template + handoff resign.

**Risiko.** Rendah; terisolasi pada route baru dan tautan opsional di `handover-list-view.jsx`.

---

### FIX-HRD-035-04 — Integrasi berkas serah terima untuk jalur Pensiun (dan opsional PHK)

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-035-T1` |
| **Area** | Backend |
| **Jenis perubahan** | Source backend (`RetirementService.cs` + helper bersama) |
| **Berkas yang diubah** | `Areas/Corporate/HumanResource/LifecycleManagement/Services/RetirementService.cs` (baris 512–605) |
| **Radius dampak** | Handoff Pensiun. |
| **Bergantung pada** | `FIX-HRD-035-01`, `K-035-02` |

**Langkah.**

1. Pada `RetirementService.HandoffAsync`, panggil helper pembentukan `WfpOffboardingChecklist` yang sama (dengan `OffboardingType = "Retirement"`) dan tautkan `exitClearance.OffboardingChecklistId = checklist.Id`.

**Acceptance criteria.**

1. Handoff kasus Pensiun otomatis membentuk `TrxEmployeeSeparation`, `TrxExitClearance`, dan `WfpOffboardingChecklist` (`OffboardingType = "Retirement"`) yang langsung tampil di layar Serah Terima Pekerjaan.

**Verifikasi.** `dotnet build` dan uji handoff Pensiun.

**Risiko.** Rendah.

---

## 5. Urutan pengerjaan

```text
K-035-01 (pilih Opsi A / B / C)
├── FIX-HRD-035-01   ⛔ TERBLOKIR — menunggu K-035-01 (jika Opsi A atau C)
│   └── K-035-02 (cakupan Pensiun & PHK)
│       └── FIX-HRD-035-04   ⛔ TERBLOKIR — menunggu K-035-02
└── FIX-HRD-035-02   ⛔ TERBLOKIR — menunggu K-035-01 (jika Opsi A atau B)
    └── FIX-HRD-035-03   ⛔ TERBLOKIR — menunggu FIX-HRD-035-02
```

---

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-035-01 | Strategi Template Offboarding & fallback | (A) Checklist bawaan + Master Template / (B) Hanya Master Template / (C) Hanya checklist bawaan | **Opsi (A)** | `FIX-HRD-035-01`, `FIX-HRD-035-02`, `FIX-HRD-035-03` |
| K-035-02 | Pembentukan otomatis serah terima untuk Pensiun & PHK | (1) Otomatis Resign & Pensiun, manual opsional PHK / (2) Otomatis semua / (3) Hanya Resign | **Opsi (1)** | `FIX-HRD-035-04` |

---

## 7. Dokumen hulu yang ikut direvisi

| Dokumen | Bagian | Sekarang | Menjadi |
| --- | --- | --- | --- |
| `contracts/api-contract.md` | Bagian Lifecycle / Offboarding | Belum mencantumkan endpoint `POST .../handovers` dan CRUD `.../offboarding-templates` | Cantumkan spesifikasi endpoint baru setelah `K-035-01` disetujui |
| `contracts/permission-audit-matrix.md` | Matriks hak akses Lifecycle | Belum mencantumkan resource `OffboardingTemplate` | Tambahkan matriks izin `OffboardingTemplate` (Read/Create/Update) bila Opsi A atau B dipilih |

---

## 8. Verifikasi menyeluruh

1. (Tanpa template) Lakukan handoff resign → berkas serah terima otomatis terbentuk dengan 3 tugas bawaan → jalankan alur tambah tugas, serahkan, verifikasi atasan, dan selesaikan 100% (langkah S-37 lulus).
2. (Jika Opsi A/B dipilih) Buat template offboarding baru dari layar Master Template Offboarding → lakukan handoff resign/pensiun baru → pastikan tugas yang terbentuk persis mengikuti template tersebut.

---

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Rencana dibuat, 4 perbaikan, menunggu keputusan `K-035-01` dan `K-035-02` | `diagnose-module-issue` |
| 2026-12-11 | Disetujui pemilik (`K-035-01` = Opsi A, `K-035-02` = Opsi 1) dan seluruh 4 perbaikan (`FIX-HRD-035-01` s.d. `04`) diimplementasikan & diverifikasi (`dotnet build` 0 error, xUnit PASS, QBE PASS, CSS 0 temuan, ESLint 0 error, `npm run build` PASS) | `build-module-backend` & `build-module-frontend` |
