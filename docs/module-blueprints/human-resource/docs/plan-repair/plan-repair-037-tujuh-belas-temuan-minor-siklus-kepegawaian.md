# PLAN-REPAIR-037 — Rencana perbaikan 17 temuan minor & ketidakselarasan kontrak Siklus Kepegawaian

```yaml
plan_id: PLAN-REPAIR-HRD-037
issue: ../issue/issue-037-tujuh-belas-temuan-minor-siklus-kepegawaian.md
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
| `FIX-HRD-037-17` | `ISS-HRD-037-17` | Perbaiki pembacaan `isFinalPayrollUnlocked` pada banner Gembok Payroll + keterangan jalur tab (`K-037-05` = Opsi 1) | FE | 1 | `PLAN-REPAIR-037` | ✅ SELESAI | `exit-clearance-matrix-view.jsx`, `check-css-usage.mjs` 0 temuan, ESLint/Build PASS |
| `FIX-HRD-037-05` | `ISS-HRD-037-05` | Samakan rumus akhir PKWT & probation kontrak memakai `.AddMonths(n).AddDays(-1)` | BE | 1 | `PLAN-REPAIR-037` | ✅ SELESAI | `HrdEmploymentContractService.cs` (`101`, `110`), `dotnet build` 0 error, QBE PASS |
| `FIX-HRD-037-14` | `ISS-HRD-037-14` | Ganti konversi `toISOString().slice(0, 10)` di form Pensiun dengan helper tanggal lokal | FE | 1 | `PLAN-REPAIR-037` | ✅ SELESAI | `retirement-list-view.jsx`, CSS 0 temuan, ESLint/Build PASS |
| `FIX-HRD-037-16` | `ISS-HRD-037-16` | Kirim nama/NIP pegawai di daftar PHK, perbarui `ApprovalStatus` PHK saat otorisasi/clearance selesai, dan baca `?separationId=` di layar Clearance | BE + FE | 1 | `PLAN-REPAIR-037` | ✅ SELESAI | `EmployeeRelationDtos.cs`, `EmployeeSeparationService.cs`, `SeveranceCalculationEngine.cs`, `ExitClearanceService.cs`, `termination-list-view.jsx`, `exit-clearance-matrix-view.jsx`, `exit-clearance/page.jsx`; xUnit `PlanRepair037_15_Dan_16` PASS, ESLint/Build PASS |
| `FIX-HRD-037-09` | `ISS-HRD-037-09` | Cocokkan pembacaan field DTO SK (`actionOrderNumber`, `profileCode`, `targetPositionName`) di Dokumen Administrasi | FE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `administrative-documents-view.jsx`, CSS 0 temuan, ESLint/Build PASS |
| `FIX-HRD-037-08` | `ISS-HRD-037-08` | Wajibkan minimal 1 target penempatan pada SK Penugasan Sementara (Plt)/Mutasi/Rotasi/Promosi | BE + FE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `HrdPersonnelActionOrderService.cs`, `personnel-action-order-create-view.jsx`; xUnit `PlanRepair037_08_SkPltTanpaTargetPenempatan_Ditolak` PASS, ESLint/Build PASS |
| `FIX-HRD-037-10` | `ISS-HRD-037-10` | Tambahkan kolom Unit Kerja (`organizationUnitName`) di daftar Penempatan Organisasi | BE + FE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `WfpOrganizationAssignmentDtos.cs`, `WfpPositionAssignmentDtos.cs`, `WorkforceCoreCrossEmployeeQueryService.cs`, `organization-assignments-view.jsx`; build & lint PASS |
| `FIX-HRD-037-12` | `ISS-HRD-037-12` | Bungkus alokasi nomor & simpan Surat Keterangan dalam transaksi atomik dan jalankan seluruh validasi PHK sebelum alokasi nomor | BE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `DocumentAutoNumberingService.cs`, `EmployeeDocumentIssuanceService.cs`, `EmployeeSeparationService.cs`; `dotnet build` 0 error, QBE PASS |
| `FIX-HRD-037-13` | `ISS-HRD-037-13` | Seragamkan penomoran jalur Resign (`RES`/`SEP`/`OFB`/`EXC`) menggunakan `NumberSeriesAllocator` | BE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `ResignationRequestService.cs`, `ResignationLifecycleHandoffService.cs`, `OffboardingHandoverService.cs`; `dotnet build` 0 error, QBE PASS |
| `FIX-HRD-037-03` | `ISS-HRD-037-03` | Sembunyikan tombol Setujui offer untuk pembuat/penyetuju tahap sebelumnya, simpan nama lengkap penyetuju, dan tegakkan 2 penyetuju berbeda (`K-037-01` = Opsi 1) | BE + FE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `JobOfferDtos.cs`, `JobOfferService.cs`, `JobOfferController.cs`, `JobOfferApprovalService.cs`, `job-offer-detail-view.jsx`; xUnit `PlanRepair037_03` PASS, ESLint/Build PASS |
| `FIX-HRD-037-07` | `ISS-HRD-037-07` | Kecualikan kursi sudah terisi/dibatalkan pada hitung kuota requisition + perjelas pesan 2 langkah Batal Bergabung (`K-037-03` = Opsi 1) | BE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `JobRequisitionService.cs`, `HrdOnboardingCaseService.cs`; `dotnet build` 0 error, QBE PASS |
| `FIX-HRD-037-15` | `ISS-HRD-037-15` | Guard izin & alert galat 403 di dalam modal inisiasi PHK + soft-warning SP 3 (`K-037-04` = Opsi 2) | FE + BE | 2 | `PLAN-REPAIR-037` | ✅ SELESAI | `EmployeeSeparationService.cs`, `EmployeeRelationDtos.cs`, `termination-list-view.jsx`; xUnit `PlanRepair037_15_Dan_16` PASS, ESLint/Build PASS |
| `FIX-HRD-037-01` | `ISS-HRD-037-01` | Tampilkan nomor `JRQ` + jabatan + unit pada opsi pilihan Permintaan Rekrutmen di form lowongan | FE | 3 | `PLAN-REPAIR-037` | ✅ SELESAI | `recruitment-constants.js` (`REQUISITION_SELECT_RESOURCE.getLabel`), ESLint/Build PASS |
| `FIX-HRD-037-02` | `ISS-HRD-037-02` | Bersihkan teks teknis internal (`BLOCKED_SCHEMA_AND_POLICY_GATE`, `VR-REC-16`, `"skema rubrik backend tertunda"`, `"EF Core"`) ke bahasa pengguna RS | FE + BE | 3 | `PLAN-REPAIR-037` | ✅ SELESAI | `evaluation-rubrics-view.jsx`, `mcu-detail-view.jsx`, `vacancy-requirements-view.jsx`, `CandidateEvaluationWorkspace.jsx`, `JobOfferApprovalService.cs`; grep rekrutmen = 0 temuan, CSS/ESLint/Build PASS |
| `FIX-HRD-037-04` | `ISS-HRD-037-04` | Petakan enum `FitDenganCatatan` dan `NotAssigned` ke label Bahasa Indonesia | FE + BE | 3 | `PLAN-REPAIR-037` | ✅ SELESAI | `OnboardingCasePolicy.cs` (`FormatPreceptorshipStatusLabel`), `lifecycle-constants.js`, `recruitment-constants.js`; build & lint PASS |
| `FIX-HRD-037-06` | `ISS-HRD-037-06` | Perbaiki label dialog preceptor template + tombol & soft-delete template onboarding belum terpakai (`K-037-02` = Opsi 1) | FE + BE | 3 | `PLAN-REPAIR-037` | ✅ SELESAI | `HrdOnboardingTemplateService.cs`, `onboarding-wizard-dialogs.jsx`, `lifecycle-constants.js`, `lifecycle-service.js`, `onboarding-templates-list-view.jsx`; CSS 0 temuan, ESLint/Build PASS |
| `FIX-HRD-037-11` | `ISS-HRD-037-11` | Lengkapi label Indonesia `TemporaryAssignment`/`ManagerChange`, ganti `"Tidak tercatat"` pada kolom status kosong menjadi `"-"`, dan petakan `Cancelled` di Surat Tugas | FE | 3 | `PLAN-REPAIR-037` | ✅ SELESAI | `employment-histories-view.jsx`, `official-duties-view.jsx`; CSS 0 temuan, ESLint/Build PASS |

**Ringkasan: 17 dari 17 perbaikan selesai (`K-037-01` s.d. `K-037-05` seluruhnya mengikuti rekomendasi yang disetujui pemilik). Catatan: `VISUAL CHECK: NOT FEASIBLE` (server lokal tidak aktif saat validasi).**

---

## 2. Solusi terpilih per kelompok temuan

### Prioritas 1 — Dampak Tinggi (`FIX-17`, `FIX-05`, `FIX-14`, `FIX-16`)

- **`ISS-HRD-037-17` (Banner Gembok Payroll & 2 sistem clearance):**
  - *Opsi A (Terpilih):* Perbaiki langsung `exit-clearance-matrix-view.jsx:511-516` agar menentukan status terkunci dari `lockStatus.isFinalPayrollUnlocked === false` dan menampilkan `lockStatus.message` dari server; untuk dua sistem clearance, pertahankan pemisahan jalur di MVP dengan keterangan jelas di tab/header sambil menjadwalkan konsolidasi penuh sesuai `K-037-05`.
  - *Opsi B:* Tunda perbaikan banner sampai konsolidasi 2 sistem clearance selesai. Ditolak karena banner menyesatkan berisiko tinggi pada pembayaran pesangon.
- **`ISS-HRD-037-05` (Tanggal akhir PKWT +1 hari):**
  - *Solusi tunggal:* Gunakan `.AddMonths(n).AddDays(-1)` pada `HrdEmploymentContractService.cs:101` dan `110` agar 100% seragam dengan `JobOfferDtos.cs:98` dan `HrdFixedTermPolicyService.cs:234`.
- **`ISS-HRD-037-14` (Tanggal pensiun mundur -1 hari):**
  - *Solusi tunggal:* Ambil langsung substring `YYYY-MM-DD` / komponen tanggal lokal tanpa `toISOString()` di `retirement-list-view.jsx:238`.
- **`ISS-HRD-037-16` (Daftar PHK tanpa nama/NIP, status Menunggu, tombol Clearance salah berkas):**
  - *Solusi tunggal:* Lengkapi `SeparationResponseDto` & `GetSeparationsAsync` dengan `EmployeeName`/`EmployeeNumber`, perbarui `ApprovalStatus` saat otorisasi pesangon/finalisasi clearance, dan baca `useSearchParams().get("separationId")` di `exit-clearance-matrix-view.jsx`.

### Prioritas 2 — Integritas Data & Alur (`FIX-09`, `FIX-08`, `FIX-10`, `FIX-12`, `FIX-13`, `FIX-03`, `FIX-07`, `FIX-15`)

- **`ISS-HRD-037-09`:** Cocokkan pemetaan field `actionOrderNumber`, `profileCode`, `targetPositionName` di `administrative-documents-view.jsx:124-128`.
- **`ISS-HRD-037-08`:** Tambahkan validasi target minimal 1 field pada `HrdPersonnelActionOrderService.cs` untuk `TemporaryAssignment`/Mutasi/Rotasi/Promosi/Demosi dan tandai wajib di form frontend.
- **`ISS-HRD-037-10`:** Tambahkan kolom **Unit Kerja** (`organizationUnitName`) di `organization-assignments-view.jsx`.
- **`ISS-HRD-037-12`:** Jalankan alokasi nomor di dalam `BeginTransactionAsync` tepat sebelum `SaveChangesAsync` pada penerbitan Surat Keterangan dan inisiasi PHK.
- **`ISS-HRD-037-13`:** Ganti `GenerateNumber` acak di `ResignationService` dan `ResignationLifecycleHandoffService` dengan `NumberSeriesAllocator` (`QBE-CODE-003`).
- **`ISS-HRD-037-03`:** Ambil nama lengkap penyetuju dari `MstWorkforceProfile`/`ApplicationUser`; sembunyikan tombol Setujui bagi pembuat di `job-offer-detail-view.jsx`; aktifkan validasi 2 penyetuju berbeda sesuai `K-037-01`.
- **`ISS-HRD-037-07`:** Kecualikan kursi yang sudah terisi (`Filled`/dibatalkan) di `JobRequisitionService.cs:173`; terapkan keputusan `K-037-03` untuk Batal Bergabung pasca-hadir.
- **`ISS-HRD-037-15`:** Pasang guard izin tombol + `<InformationAlert>` error di dalam modal PHK; terapkan validasi SP 3 sesuai `K-037-04`.

### Prioritas 3 — Kerapian UI & Bahasa (`FIX-01`, `FIX-02`, `FIX-04`, `FIX-06`, `FIX-11`)

- **`ISS-HRD-037-01`:** Format label `REQUISITION_SELECT_RESOURCE` menampilkan `requisitionNumber — positionName`.
- **`ISS-HRD-037-02`:** Ganti seluruh teks `BLOCKED_SCHEMA_AND_POLICY_GATE`, "skema rubrik backend tertunda", dan `(VR-REC-16 ...)` menjadi Bahasa Indonesia non-teknis.
- **`ISS-HRD-037-04`:** Petakan enum string/angka `FitDenganCatatan` dan `NotAssigned` ke label Bahasa Indonesia.
- **`ISS-HRD-037-06`:** Perbaiki pengecekan label dialog preceptor template; tambahkan soft-delete template belum terpakai sesuai `K-037-02`.
- **`ISS-HRD-037-11`:** Tambahkan label `TemporaryAssignment`, `ManagerChange`, `Cancelled` dan rapikan sel status kosong di Riwayat Kepegawaian.

---

## 3. Skema tampilan sebelum → sesudah (layar utama terdampak)

### A. Banner Gembok Payroll di Exit Clearance (`exit-clearance-matrix-view.jsx`)

```text
SEBELUM (0 dari 5 bagian menandatangani, isFinalPayrollUnlocked = false):
+-----------------------------------------------------------------------+
| ✓ Status Gembok Payroll: TERBUKA — Berkas clearance selesai 100%,     |
|   hak akhir dapat diproses.                              ⚠ SALAH!     |
+-----------------------------------------------------------------------+

SESUDAH (0 dari 5 bagian menandatangani, isFinalPayrollUnlocked = false):
+-----------------------------------------------------------------------+
| ⚠ Status Gembok Payroll: TERKUNCI — Payroll & pesangon akhir tertahan |
|   hingga 5 unit kerja menandatangani clearance tanpa sisa tanggungan. |
+-----------------------------------------------------------------------+
```

### B. Daftar PHK (`termination-list-view.jsx`) & Dokumen Administrasi (`administrative-documents-view.jsx`)

```text
SEBELUM (Daftar PHK):
| No. Pemisahan  | Pegawai / NIP | Alasan         | Status Persetujuan | Aksi        |
| SEP-202612-0005| -             | PHK Setelah SP3| [ Menunggu ]       | [Clearance] |
                                                                        (buka item #1)
SESUDAH (Daftar PHK):
| No. Pemisahan  | Pegawai / NIP              | Alasan          | Status    | Aksi       |
| SEP-202612-0005| Wulan Sari (EMP-RSMMC-00062)| PHK Setelah SP3| Disetujui | [Clearance]|
                                                                             (buka tepat SEP-0005)

SEBELUM (Dokumen Administrasi):
| Draf SK (belum bernomor) | Citra Lestari (-) | SK Mutasi: Penempatan |

SESUDAH (Dokumen Administrasi):
| SK-RSMMC-20261211-0001   | Citra Lestari (WFP-00061) | SK Mutasi: Instalasi Rawat Inap |
```

### C. Daftar Penempatan Organisasi (`organization-assignments-view.jsx`)

```text
SEBELUM:
| Pegawai | Departemen | Jabatan | Periode | Status |

SESUDAH:
| Pegawai | Departemen | Unit Kerja | Jabatan | Periode | Status |
```

**Endpoint API terdampak (gaya Swagger — tanpa breaking change):**

### Corporate / Human Resource / Employee Relation / Separation
Base URL: `api/v1/corporate/human-resource/employee-relations/separations`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar pemisahan/PHK (diperkaya `employeeName` & `employeeNumber`) | `EmployeeSeparation : Read` | Query `status`, `separationReason`, `page`, `pageSize` | `ApiResponse<PagedResult<SeparationResponseDto>>` |
| `POST` | `/` | Inisiasi pemisahan/PHK (alokasi nomor dalam transaksi + validasi SP 3 sesuai `K-037-04`) | `EmployeeSeparation : Initiate` | `InitiateSeparationRequestDto` | `ApiResponse<SeparationResponseDto>` |

### Corporate / Human Resource / Employee Relation / Multi-Dept Exit Clearance
Base URL: `api/v1/corporate/human-resource/employee-relations/exit-clearances`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/payroll-lock-status/{employeeId}` | Membaca status gembok payroll (`isFinalPayrollUnlocked`, `pendingDepartments`, `message`) | `MultiDeptExitClearance : ViewLockStatus` | `-` | `ApiResponse<PayrollLockStatusResponseDto>` |

---

## 4. Rincian perbaikan

### FIX-HRD-037-17 — Perbaiki pembacaan status Gembok Payroll di Exit Clearance

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-17` |
| **Area** | Frontend (+ arsitektur lanjutan sesuai `K-037-05`) |
| **Berkas yang diubah** | `src/components/view/hr/separation/exit-clearance-matrix-view.jsx` (baris 137–146, 508–517) |
| **Radius dampak** | Layar Exit Clearance (tab Matriks 5 Unit Kerja). |
| **Bergantung pada** | Tidak ada (bagian banner langsung bisa dikerjakan; konsolidasi 2 sistem clearance menunggu `K-037-05`) |

**Langkah.**
1. Hitung `const isLocked = typeof lockStatus?.isFinalPayrollUnlocked === "boolean" ? !lockStatus.isFinalPayrollUnlocked : Boolean(lockStatus?.isLocked ?? true);`.
2. Tampilkan `variant={isLocked ? "warning" : "success"}` dan gunakan `lockStatus?.message` sebagai keterangan rincian departemen pending / sisa tanggungan.
3. Tambahkan keterangan singkat di subtitle kedua tab bahwa tab *Matriks 5 Unit Kerja* melayani jalur PHK sedangkan tab *Exit Clearance Karyawan* melayani jalur Resign & Pensiun (sementara konsolidasi menunggu `K-037-05`).

**Acceptance criteria.**
1. Berkas PHK baru dengan 0/5 tanda tangan menampilkan banner kuning **TERKUNCI** beserta jumlah bagian yang belum menandatangani.
2. Setelah 5/5 bagian menandatangani dan tombol **Finalisasi & Buka Kunci** selesai, banner berubah hijau **TERBUKA**.

**Verifikasi.** `npm run lint:errors`, `npm run build`, dan uji browser sebelum & sesudah finalisasi clearance.

---

### FIX-HRD-037-05 — Perbaiki rumus tanggal akhir PKWT dan probation kontrak (-1 hari inklusif)

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-05` |
| **Area** | Backend |
| **Berkas yang diubah** | `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdEmploymentContractService.cs` (baris 101, 110) |
| **Radius dampak** | Pembentukan kontrak pertama otomatis dari handoff rekrutmen. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Ubah baris 101: `endDate = startDate.AddMonths(offer.ContractDurationMonths.Value).AddDays(-1);`.
2. Ubah baris 110: `probationEndDate = startDate.AddMonths(contractType.DefaultDurationMonths ?? 3).AddDays(-1);`.
3. Tambahkan unit test verifikasi durasi PKWT 12 bulan mulai `2026-12-11` menghasilkan `EndDate = 2027-12-10` dan terhitung tepat 12 bulan oleh `HrdFixedTermPolicyService`.

**Acceptance criteria.**
1. Offer PKWT 12 bulan mulai `11 Des 2026` menghasilkan kontrak dengan `EndDate = 10 Des 2027` (sama persis dengan offer) dan masa percobaan 3 bulan berakhir `10 Mar 2027`.

**Verifikasi.** `dotnet build` dan `dotnet test`.

---

### FIX-HRD-037-14 — Perbaiki pergeseran tanggal pensiun normal akibat `toISOString()`

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-14` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/components/view/hr/separation/retirement-list-view.jsx` (baris 237–244) |
| **Radius dampak** | Form inisiasi kasus Pensiun dari daftar calon pensiun. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Buat/pakai helper tanggal lokal: bila `emp.projectedRetirementDate` berbentuk string diawali `YYYY-MM-DD`, ambil 10 karakter pertamanya langsung; bila berupa `Date`, format memakai `getFullYear()`, `getMonth() + 1`, `getDate()` tanpa `.toISOString()`.

**Acceptance criteria.**
1. Calon pensiun bertanggal `12 Mar 2026` di tabel mengisi input form `normalRetirementDate` dan `actualRetirementDate` tepat `2026-03-12` di browser zona waktu `Asia/Jakarta` (UTC+7).

**Verifikasi.** `npm run lint:errors`, `npm run build`, dan uji klik proses calon pensiun.

---

### FIX-HRD-037-16 — Lengkapi nama/NIP di daftar PHK, sinkronkan `ApprovalStatus`, dan baca `?separationId=` di Clearance

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-16` |
| **Area** | Backend + Frontend |
| **Berkas yang diubah** | BE: `EmployeeRelationManagement/DTOs/EmployeeRelationDtos.cs`, `Services/EmployeeSeparationService.cs` (`GetSeparationsAsync`, `MapToDto`), `Services/SeveranceService.cs` & `Services/ExitClearanceService.cs` (update `ApprovalStatus`); FE: `src/components/view/hr/separation/exit-clearance-matrix-view.jsx` (baca `useSearchParams`), `termination-list-view.jsx` |
| **Radius dampak** | Daftar PHK dan navigasi PHK → Exit Clearance. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Tambahkan `EmployeeName` dan `EmployeeNumber` pada `SeparationResponseDto`; isi lewat `Include`/`Join` ke `MstEmployee` dan `MstWorkforceProfile` di `GetSeparationsAsync` dan `GetSeparationByIdAsync`.
2. Perbarui `TrxEmployeeSeparation.ApprovalStatus` menjadi `"Approved"` saat pesangon disahkan keuangan (atau saat clearance difinalisasi menjadi `"Completed"`).
3. Di `exit-clearance-matrix-view.jsx`, baca `useSearchParams().get("separationId")`; jika ada di URL, inisialisasi `selectedSeparationId` dengan nilai tersebut sebelum fallback ke `sepList[0]`.

**Acceptance criteria.**
1. Daftar PHK menampilkan nama lengkap & NIP pegawai (bukan `"-"`) untuk setiap baris.
2. Sesudah pesangon disahkan dan clearance selesai, status persetujuan tidak lagi tertahan di `"Menunggu"`.
3. Mengklik tombol **Clearance** pada baris `SEP-202612-0005` langsung memuat matriks kliring untuk `SEP-202612-0005` (bukan item #1).

**Verifikasi.** `dotnet build`, `npm run lint:errors`, `npm run build`, dan uji navigasi daftar PHK → Clearance.

---

### FIX-HRD-037-09 — Cocokkan pemetaan field DTO SK di Dokumen Administrasi

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-09` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/components/view/hr/workforce-core/administrative-documents-view.jsx` (baris 122–135) |
| **Radius dampak** | Layar Dokumen Administrasi. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Ubah baris 124–128 menjadi: `docNumber: sk.actionOrderNumber || sk.orderNumber || "Draf SK (belum bernomor)"`, `ownerNik: sk.profileCode || sk.employeeCode || "-"`, dan `title: \`SK \${sk.actionCategoryLabel || getPersonnelActionCategoryLabel(sk.actionCategory)}: \${sk.targetPositionName || sk.targetOrganizationUnitName || sk.targetPositionTitle || "Penempatan"}\``.

**Acceptance criteria.**
1. SK yang sudah sah tampil dengan nomor resmi `SK-RSMMC-...`, kode profil/NIK yang benar, dan nama jabatan atau unit tujuan yang sesuai.

**Verifikasi.** `npm run lint:errors`, `npm run build`, dan cek layar Dokumen Administrasi.

---

### FIX-HRD-037-08 — Validasi minimal 1 target penempatan pada SK Plt/Mutasi/Rotasi/Promosi

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-08` |
| **Area** | Backend + Frontend |
| **Berkas yang diubah** | BE: `WorkforceCore/Services/HrdPersonnelActionOrderService.cs` (`CreateDraftOrderAsync`, `UpdateDraftOrderAsync`, `ApproveOrderAsync`); FE: form editor SK Kepegawaian |
| **Radius dampak** | Pembuatan dan pengesahan SK Kepegawaian. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Di backend, untuk kategori non-`ManagerChange` (`Mutation`, `Rotation`, `Promotion`, `Demotion`, `TemporaryAssignment`), tolak dengan `ArgumentException` (`400`) apabila `TargetOrganizationUnitId`, `TargetDepartmentId`, dan `TargetPositionId` ketiganya kosong.
2. Di form SK frontend, tampilkan pesan validasi jelas bila ketiga field target kosong sebelum submit.

**Acceptance criteria.**
1. Pengajuan SK `TemporaryAssignment` (Plt) tanpa unit/departemen/jabatan tujuan ditolak baik di form frontend maupun server (`400 Bad Request`).

**Verifikasi.** `dotnet build`, unit test, `npm run lint:errors`.

---

### FIX-HRD-037-10 — Tambah kolom Unit Kerja di Penempatan Organisasi

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-10` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/components/view/hr/workforce-core/organization-assignments-view.jsx` (baris 75–110) |
| **Radius dampak** | Layar Penempatan Organisasi. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Pastikan DTO `GET workforce-core/organization-assignments` mengirim `organizationUnitName` (tambahkan bila belum ada di query projection backend), lalu tampilkan kolom **Unit Kerja** pada `organization-assignments-view.jsx`.

**Acceptance criteria.**
1. Riwayat mutasi IGD → Instalasi Rawat Inap terlihat jelas perbedaannya pada kolom **Unit Kerja**.

**Verifikasi.** `npm run lint:errors`, `npm run build`.

---

### FIX-HRD-037-12 — Bungkus alokasi nomor Surat Keterangan dan PHK dalam transaksi database

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-12` |
| **Area** | Backend |
| **Berkas yang diubah** | `HrServiceManagement/Services/EmployeeDocumentIssuanceService.cs` (`FinalAuthorizeAndIssueAsync`), `EmployeeRelationManagement/Services/EmployeeSeparationService.cs` (`InitiateSeparationAsync`) |
| **Radius dampak** | Penerbitan Surat Keterangan & inisiasi PHK. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Jalankan seluruh validasi dan persiapan data lebih dulu, lalu buka `BeginTransactionAsync`, lakukan alokasi nomor + `SaveChangesAsync`, dan `CommitAsync` hanya setelah penyimpanan berhasil.

**Acceptance criteria.**
1. Bila `SaveChangesAsync` gagal (mis. simulasi galat), nilai counter nomor urut ikut ter-rollback sehingga nomor resmi berikutnya tidak melompat.

**Verifikasi.** `dotnet build` dan unit/integration test transaksi.

---

### FIX-HRD-037-13 — Seragamkan penomoran jalur Resign memakai `NumberSeriesAllocator`

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-13` |
| **Area** | Backend |
| **Berkas yang diubah** | `LifecycleManagement/Services/ResignationService.cs`, `LifecycleManagement/Services/ResignationLifecycleHandoffService.cs` |
| **Radius dampak** | Pengajuan dan handoff Pengunduran Diri (Resign). Data lama tetap terbaca normal; data baru memakai format seragam. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Inject `NumberSeriesAllocator` ke `ResignationService` dan `ResignationLifecycleHandoffService`, lalu ganti `GenerateNumber("RES"|"SEP"|"OFB"|"EXC")` dengan seri `RES-yyyyMM-NNNN`, `SEP-yyyyMM-NNNN`, `OFB-yyyyMM-NNNN`, dan `EXC-yyyyMM-NNNN`.

**Acceptance criteria.**
1. Pengajuan resign baru bernomor `RES-202612-0001`, handoff menghasilkan `SEP-202612-NNNN` dan `EXC-202612-NNNN` seragam dengan Pensiun dan PHK.

**Verifikasi.** `dotnet build` dan uji handoff resign.

---

### FIX-HRD-037-03 — Perbaikan persetujuan Offer (guard pembuat, nama lengkap penyetuju, 2 tahap berbeda)

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-03` |
| **Area** | Backend + Frontend |
| **Berkas yang diubah** | BE: `RecruitmentManagement/Services/JobOfferApprovalService.cs` (baris 72–245), `DTOs/JobOfferDtos.cs`; FE: `src/components/view/hr/recruitment/job-offer-detail-view.jsx` (baris 132–145) |
| **Radius dampak** | Detail & persetujuan Surat Penawaran Kerja. |
| **Bergantung pada** | `K-037-01` (khusus aturan 2 penyetuju berbeda) |

**Langkah.**
1. Resolve nama lengkap penyetuju dari `MstWorkforceProfile.DisplayName` / `ApplicationUser.FullName` (fallback email hanya bila nama kosong).
2. Jika `K-037-01` memilih Opsi (1), tolak `403` apabila `offer.Approvals.Any(a => a.Decision == Approved && a.ApproverUserId == userId)`.
3. Sertakan flag `CanCurrentUserApprove` pada respons detail offer; di `job-offer-detail-view.jsx:132`, tampilkan tombol Setujui/Tolak hanya bila `canApprove && hasPendingStep && detail.canCurrentUserApprove !== false`.

**Acceptance criteria.**
1. Pembuat draf offer tidak melihat tombol Setujui/Tolak (tampil informasi anti-self-approval).
2. Kolom Penyetuju menampilkan nama lengkap (mis. `"Hartini, S.Psi"`), bukan alamat email.
3. (Jika `K-037-01` = Opsi 1) Penyetuju Tahap 1 tidak dapat menyetujui Tahap 2 pada offer yang sama.

**Verifikasi.** `dotnet build`, unit test `JobOfferApprovalService`, `npm run lint:errors`.

---

### FIX-HRD-037-07 — Hitung kursi eksternal terbuka di Requisition & kejelasan alur Batal Bergabung

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-07` |
| **Area** | Backend |
| **Berkas yang diubah** | `RecruitmentManagement/Services/JobRequisitionService.cs` (baris 173), `LifecycleManagement/Services/HrdOnboardingCaseService.cs` (`CancelJoinAsync`, baris 1604+) |
| **Radius dampak** | Pembuatan Permintaan Rekrutmen dan pembatalan bergabung onboarding. |
| **Bergantung pada** | `K-037-03` (khusus bagian Batal Bergabung) |

**Langkah.**
1. Di `JobRequisitionService.cs:173`, tambahkan filter agar hanya kursi eksternal yang masih terbuka (`Open` / belum `Filled` dan belum `Cancelled`) yang dihitung ke `externalSeatsCount`.
2. Sesuaikan `CancelJoinAsync` berdasarkan `K-037-03` (bila Opsi 1: pastikan pesan error menyebut jelas tombol *"Batalkan Hadir Hari Pertama"* terlebih dahulu).

**Acceptance criteria.**
1. Headcount dengan 2 kursi eksternal (1 sudah `Filled`, 1 masih `Open`) hanya mengizinkan `RequestedSeats <= 1` pada requisition baru.

**Verifikasi.** `dotnet build` dan unit test `JobRequisitionService`.

---

### FIX-HRD-037-15 — Guard izin & pesan galat modal PHK + validasi SP 3

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-15` |
| **Area** | Frontend + Backend |
| **Berkas yang diubah** | FE: `src/components/view/hr/separation/termination-list-view.jsx` (baris 149–181, 401–403, 477–545); BE: `EmployeeRelationManagement/Services/EmployeeSeparationService.cs` |
| **Radius dampak** | Modal Inisiasi PHK. |
| **Bergantung pada** | `K-037-04` (khusus bagian validasi SP 3) |

**Langkah.**
1. Di `termination-list-view.jsx`, sembunyikan tombol `+ Ajukan Pemberhentian` bila user tidak punya izin inisiasi PHK, tambahkan state `modalError` + `<InformationAlert variant="danger">` di dalam `ConfirmModal`, dan petakan HTTP `403` ke pesan Bahasa Indonesia yang jelas.
2. Terapkan pemeriksaan SP 3 aktif di `EmployeeSeparationService.InitiateSeparationAsync` sesuai keputusan `K-037-04`.

**Acceptance criteria.**
1. Akun tanpa izin tidak melihat tombol inisiasi PHK; bila terkena 403/400/409 di modal, pesan galat tampil langsung di dalam modal (tidak tertutup backdrop).

**Verifikasi.** `dotnet build`, `npm run lint:errors`, `npm run build`.

---

### FIX-HRD-037-01 — Tampilkan nomor JRQ di dropdown Permintaan Rekrutmen form lowongan

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-01` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/lib/constants/hr/recruitment/recruitment-constants.js` (baris 285–292) atau mapper `HrResourceField` |
| **Radius dampak** | Form buat/ubah Lowongan Kerja (`vacancy-form-view.jsx`). |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Gabungkan `requisitionNumber` dan `positionName` pada tampilan opsi `REQUISITION_SELECT_RESOURCE` (contoh: `JRQ-000002 — Perawat IGD`).

**Acceptance criteria.**
1. Dropdown Permintaan Rekrutmen di form lowongan menampilkan nomor `JRQ-...` beserta nama jabatan dan unitnya.

**Verifikasi.** `npm run lint:errors` dan inspeksi form lowongan.

---

### FIX-HRD-037-02 — Bersihkan teks teknis internal ke bahasa operasional RS

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-02` |
| **Area** | Frontend + Backend |
| **Berkas yang diubah** | FE: `evaluation-rubrics-view.jsx:67-68`, `mcu-detail-view.jsx:158`, `vacancy-requirements-view.jsx:85`; BE: `JobOfferApprovalService.cs:108, 203` (dan pesan `VR-REC-*` lain yang tampil ke UI) |
| **Radius dampak** | Banner informasi & pesan error modul Rekrutmen. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Ganti judul/pesan yang mengandung `BLOCKED_SCHEMA_AND_POLICY_GATE`, `"EF Core"`, `"skema rubrik backend tertunda"`, dan kode `"(VR-REC-16: Self-Approval Forbidden)"` menjadi kalimat Bahasa Indonesia operasional tanpa kode internal.

**Acceptance criteria.**
1. Tidak ada lagi string `BLOCKED_SCHEMA_AND_POLICY_GATE`, `VR-REC-`, atau `"EF Core"` yang tampil di antarmuka pengguna pada 4 layar rekrutmen tersebut.

**Verifikasi.** `dotnet build`, `npm run lint:errors`, pencarian teks `BLOCKED_SCHEMA_AND_POLICY_GATE` pada view rekrutmen = 0 hasil.

---

### FIX-HRD-037-04 — Petakan nilai enum mentah `FitDenganCatatan` & `NotAssigned`

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-04` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/components/view/hr/recruitment/mcu-detail-view.jsx`, `src/lib/constants/hr/lifecycle/lifecycle-constants.js` (`PRECEPTORSHIP_STATUS`), dan helper toast/tampilan onboarding terkait |
| **Radius dampak** | Layar MCU dan Onboarding/Pendampingan Klinis. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Pastikan peta `PRECEPTORSHIP_STATUS` mendukung kunci angka maupun string (`0` & `"NotAssigned"` → `"Belum Ditentukan"`, dst.) dan ganti seluruh kemunculan literal `"FitDenganCatatan"` menjadi `"Laik dengan Catatan"`.

**Acceptance criteria.**
1. Toast dan badge MCU serta Pendampingan Klinis seluruhnya tampil dalam Bahasa Indonesia baku tanpa enum mentah.

**Verifikasi.** `npm run lint:errors`, `npm run build`.

---

### FIX-HRD-037-06 — Label dialog preceptor template & hapus lunak template onboarding

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-06` |
| **Area** | Frontend + Backend |
| **Berkas yang diubah** | FE: `src/components/view/hr/lifecycle/onboarding-wizard/onboarding-wizard-dialogs.jsx:184`, `onboarding-templates-list-view.jsx`; BE (sesuai `K-037-02`): `HrdOnboardingTemplateController.cs`, `HrdOnboardingTemplateService.cs` |
| **Radius dampak** | Dialog butir onboarding & Master Template Onboarding. |
| **Bergantung pada** | `K-037-02` (khusus tombol & endpoint hapus template) |

**Langkah.**
1. Di `onboarding-wizard-dialogs.jsx:184`, perluas pengecekan label preceptor agar mencakup butir template bertema preceptor (bukan hanya `systemItemCode === "PRECEPTOR_ASSIGNED"`).
2. Jika `K-037-02` = Opsi (1), tambahkan `DELETE api/v1/corporate/human-resource/onboarding-templates/{id}` yang menolak `409` jika template sudah dipakai kasus onboarding dan melakukan soft-delete jika belum pernah dipakai, lalu pasang tombol Hapus di layar daftar template.

**Acceptance criteria.**
1. Dialog penyelesaian butir template "Penunjukan preceptor" menampilkan label `"Tenaga Kesehatan Preceptor"`.
2. (Jika `K-037-02` = Opsi 1) Template uji yang belum dipakai kasus dapat dihapus dari layar; template yang sudah dipakai menolak hapus dengan pesan *"Template sudah digunakan pada kasus onboarding. Gunakan Nonaktifkan."*

**Verifikasi.** `dotnet build`, `npm run lint:errors`, `npm run build`.

---

### FIX-HRD-037-11 — Lengkapi label Indonesia Riwayat Kepegawaian & Surat Tugas

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-037-11` |
| **Area** | Frontend |
| **Berkas yang diubah** | `src/components/view/hr/workforce-core/employment-histories-view.jsx` (baris 10–28, 81–90), `src/components/view/hr/workforce-core/official-duties-view.jsx` (baris 63–90, 848) |
| **Radius dampak** | Layar Riwayat Kepegawaian dan Surat Tugas. |
| **Bergantung pada** | Tidak ada |

**Langkah.**
1. Tambahkan `TemporaryAssignment: "Penugasan Sementara (Plt)"` dan `ManagerChange: "Perubahan Atasan Langsung"` pada `HISTORY_TYPE_LABELS` dan `HISTORY_TYPE_OPTIONS` di `employment-histories-view.jsx`.
2. Ubah sel kolom *Perubahan Status* saat `oldSt` dan `newSt` keduanya kosong menjadi `"-"` (bukan `"Tidak tercatat"`).
3. Tambahkan `Cancelled: { label: "Dibatalkan", variant: "danger" }` pada `STATUS_MAP` (dan `STATUS_OPTIONS`) di `official-duties-view.jsx`, serta pakai `STATUS_MAP` pada pratinjau cetak baris 848.

**Acceptance criteria.**
1. Riwayat Kepegawaian menampilkan *"Penugasan Sementara (Plt)"* dan *"Perubahan Atasan Langsung"* dalam Bahasa Indonesia; kolom status menampilkan `"-"` jika peristiwa tidak mengubah status.
2. Surat Tugas yang dibatalkan tampil berbadge *"Dibatalkan"*, bukan `"Cancelled"`.

**Verifikasi.** `npm run lint:errors`, `npm run build`.

---

## 5. Urutan pengerjaan

```text
Gelombang 1 — Prioritas 1 (Dampak Tinggi, tanpa blocker keputusan)
├── FIX-HRD-037-17 (bagian banner Gembok Payroll)   BELUM DIKERJAKAN
├── FIX-HRD-037-05 (PKWT & probation -1 hari)       BELUM DIKERJAKAN
├── FIX-HRD-037-14 (tanggal pensiun lokal)          BELUM DIKERJAKAN
└── FIX-HRD-037-16 (daftar PHK & ?separationId=)    BELUM DIKERJAKAN

Gelombang 2 — Prioritas 2 (Integritas Data & Alur)
├── FIX-HRD-037-09 (Dokumen Administrasi field SK)  BELUM DIKERJAKAN
├── FIX-HRD-037-08 (validasi target SK Plt)         BELUM DIKERJAKAN
├── FIX-HRD-037-10 (kolom unit Penempatan Org)      BELUM DIKERJAKAN
├── FIX-HRD-037-12 (nomor dalam transaksi)          BELUM DIKERJAKAN
├── FIX-HRD-037-13 (nomor seri jalur Resign)        BELUM DIKERJAKAN
├── K-037-01 ──► FIX-HRD-037-03 (offer approval)    BELUM DIKERJAKAN
├── K-037-03 ──► FIX-HRD-037-07 (requisition/batal) BELUM DIKERJAKAN
└── K-037-04 ──► FIX-HRD-037-15 (modal 403 & SP 3)  BELUM DIKERJAKAN

Gelombang 3 — Prioritas 3 (Kerapian UI & Bahasa)
├── FIX-HRD-037-01 (nomor JRQ dropdown lowongan)    BELUM DIKERJAKAN
├── FIX-HRD-037-02 (bersihkan teks teknis)          BELUM DIKERJAKAN
├── FIX-HRD-037-04 (enum FitDenganCatatan/NotAssgn) BELUM DIKERJAKAN
├── K-037-02 ──► FIX-HRD-037-06 (preceptor/hapus)   BELUM DIKERJAKAN
└── FIX-HRD-037-11 (label Riwayat & Surat Tugas)    BELUM DIKERJAKAN

Pasca-Keputusan Arsitektur
└── K-037-05 ──► Konsolidasi 2 sistem Exit Clearance (bila dipilih Opsi 2)
```

---

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-037-01 | 2 tahap persetujuan Offer wajib 2 orang berbeda | (1) Wajib berbeda / (2) Boleh sama | **Opsi (1)** | Sub-bagian `FIX-HRD-037-03` |
| K-037-02 | Hapus lunak (*soft-delete*) template onboarding belum terpakai | (1) Boleh hapus jika belum dipakai / (2) Hanya Nonaktifkan | **Opsi (1)** | Sub-bagian `FIX-HRD-037-06` |
| K-037-03 | Batal Bergabung pasca-hadir hari pertama | (1) Tetap 2 langkah eksplisit / (2) Langsung otomatis batal hadir | **Opsi (1)** | Sub-bagian `FIX-HRD-037-07` |
| K-037-04 | Validasi SP 3 pada alasan "PHK Setelah SP 3" | (1) Hard-block / (2) Soft-warning + konfirmasi | **Opsi (2)** | Sub-bagian `FIX-HRD-037-15` |
| K-037-05 | Dua sistem Exit Clearance (PHK vs Resign/Pensiun) | (1) Pertahankan terpisah di MVP, konsolidasi pasca-MVP / (2) Konsolidasi penuh sekarang | **Opsi (1)** | Sub-bagian arsitektur `FIX-HRD-037-17` |

---

## 7. Dokumen hulu yang ikut direvisi

- `contracts/api-contract.md`: catat penambahan field `employeeName` & `employeeNumber` pada `SeparationResponseDto` (`FIX-HRD-037-16`), `canCurrentUserApprove` pada detail offer (`FIX-HRD-037-03`), dan `DELETE onboarding-templates/{id}` bila `K-037-02` = Opsi (1).

---

## 8. Verifikasi menyeluruh

1. Jalankan ulang uji cepat lintas fase pada 5 area prioritas 1:
   - Offer → Handoff PKWT 12 bulan (`EndDate` sama persis dengan offer).
   - Dokumen Administrasi → nomor `SK-RSMMC-...`, NIP, dan judul jabatan/unit tampil benar.
   - Daftar calon pensiun → tanggal pensiun normal di form tidak bergeser -1 hari.
   - Daftar PHK → nama/NIP tampil, klik **Clearance** langsung membuka berkas yang diklik, dan banner Gembok Payroll tampil **TERKUNCI** (kuning) sebelum 5/5 tanda tangan lalu berubah **TERBUKA** (hijau) sesudah finalisasi.
2. Validasi build backend (`dotnet build` + `dotnet test`) dan frontend (`npm run lint:errors` + `npm run build`) 0 error.

---

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Rencana dibuat untuk seluruh 17 temuan minor bagian 10.4, menunggu persetujuan pemilik | `diagnose-module-issue` |
| 2026-12-11 | Disetujui pemilik (`K-037-01`=Opsi 1, `K-037-02`=Opsi 1, `K-037-03`=Opsi 1, `K-037-04`=Opsi 2, `K-037-05`=Opsi 1) dan seluruh 17 perbaikan (`FIX-HRD-037-01` s.d. `17`) diimplementasikan & diverifikasi (`dotnet build` 0 error, xUnit 132/132 PASS, QBE PASS, CSS 0 temuan, ESLint 0 error, `npm run build` PASS) | `build-module-backend` & `build-module-frontend` |
