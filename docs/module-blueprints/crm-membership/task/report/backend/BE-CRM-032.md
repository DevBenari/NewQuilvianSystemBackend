# Laporan Perubahan Backend — `BE-CRM-032`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-032` |
| Judul | Unduh Excel Rekap Iuran Membership dengan audit |
| Slice | `MVP-3`, `EPIC CRM-10` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-032` |
| Trace | `FR-CRM-107`, `FR-CRM-108`; `CRM-DEC-044`; `VAL-25`; `S6-G-03`; `NFR-009`, `NFR-010`, `NFR-011`; `02-backend-architecture.md` bagian 15.4, 18; izin dan audit `v2` ("Audit unduhan rekap") |
| Contract version | API `v3` (`GET /admin/fee-recap/export`), izin dan audit `v2`, validasi `v2`, `approved` oleh Yoga Aji Pratama 2026-12-03 |
| Dependency | `BE-CRM-031` (filter, kueri, urutan, dan total rekap dipakai ulang) |
| Klasifikasi | `MEDIUM`: satu endpoint unduhan baru, pembangun berkas ClosedXML, audit, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | Service rekap, workbook baru, controller, `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Kode selesai. `AT-54`, `AT-55`, `AT-65`, `AT-66` (sisi unduhan) terbukti di harness. Uji endpoint lokal dan pengukuran unduhan 12 bulan data dev belum dijalankan (lihat bagian 6) |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`) |
| Keberlakuan | `NEW CODE` (workbook, `ExportAsync`, action); `TOUCHED LEGACY`: tidak ada di luar berkas `BE-CRM-031` |
| Entity / tabel baru | Tidak ada |
| QBE | `QBE-SVC-001` (kueri dan audit di service, controller hanya memetakan hasil). Pemeriksa `Invoke-QbeConformanceCheck.ps1 -Mode ReportOnly` atas workbook, service, controller: 0 VIOLATION, 0 REVIEW, `PASS` (kontrol negatif pemeriksa sudah dibuktikan di `BE-CRM-031`, sesi yang sama) |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database |
| Pengaturan | `PatientMembership:FeeRecapExportMaxDays`, bawaan `366` di kode (`DefaultExportMaxDays`). Tidak ditambahkan ke `appsettings`, sama seperti pengaturan `PatientMembership:*` lain yang bawaannya di kode |
| Swagger | Tanpa `<summary>` XML pada action |

## 1. Masalah yang diselesaikan

Layar rekap sudah punya tombol "Unduh Excel" (`FE-CRM-010`/`012`), tetapi backend belum menyediakan
berkasnya. Finance butuh salinan Excel untuk dicocokkan dengan Kasir dan laporan keuangan, dan setiap
unduhan data pasien perlu tercatat.

## 2. Proses bisnis

- Dewi (Finance) memfilter rekap Tanggal Lunas 1–31 Des, jenis Semua, lalu mengunduh. Berkas
  `rekap-iuran-membership_lunas_20261201-20261231.xlsx` berisi baris yang sama dengan layar, dengan urutan
  yang sama, plus satu baris total.
- Baris 2 berkas menegaskan "Rekap operasional CRM, bukan laporan keuangan resmi". Baris 3 mencatat
  filter dan waktu unduh WIB.
- Nominal ditulis sebagai angka, jadi bisa dijumlah dan disaring di Excel. Tanggal lunas ditulis dalam
  jam WIB (lunas 5 Des 23.30 tetap 5 Des).
- Unduhan 1 Des 2025–31 Des 2026 (396 hari) ditolak: "Rentang unduhan paling lama 12 bulan. Persempit
  tanggal lalu unduh lagi." Rekap di layar tidak dibatasi rentang ini.
- Log audit mencatat "Unduh rekap iuran membership: lunas 2026-12-01..2026-12-31, jenis Semua, …,
  3 baris, pukul … WIB, oleh Dewi (user …)". Nama pasien, No. RM, nomor membership, dan nominal tidak
  ditulis. Kata kunci pencarian ditulis tersamar, misalnya `Wul***`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/AssetManagement/Register/Services/AssetReportWorkbook.cs` dan controller laporannya | Pola ClosedXML, `ContentType`, atribut `ProducesResponseType` untuk berkas |
| `Services/Logging/LoggerService.cs` | `AuditAsync` hanya menulis teks pesan; pelaku dari klaim `username`/`user_id` |
| `contracts/permission-audit-matrix.md` § Audit unduhan rekap | Isi teks audit, larangan, cara menyamarkan kata kunci |
| Frontend `patient-membership-fee-recap.service.js`, `-constants.jsx` | Nama berkas cadangan dan pembacaan pesan galat `Blob` (cocok dengan `ApiResponse` 400) |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapWorkbook.cs` | Baru | `ContentType`, `BuildFileName`, `Build`, `DescribeFlags`, record `PatientMembershipFeeRecapExportFile` |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapService.cs` | Diperbarui | Konstruktor + `LoggerService` dan `TimeProvider?`. `ExportAsync`, `MaskSearch`, `DescribeFilterForAudit`, `DescribeFilterForFile`, konstanta pesan dan audit, hasil `ServerError` |
| `Areas/HealthServices/PatientManagement/MasterData/Controllers/PatientMembershipController.cs` | Diperbarui | Action `ExportFeeRecap` (`GET admin/fee-recap/export`), atribut izin sama dengan rekap |
| `Tests/.../PatientMembershipFeeRecapServiceTests.cs` | Diperbarui | Logger perekam, pengaturan per uji, 10 kasus unduhan (bagian 5) |
| `Tests/.../MembershipPermissionRegistryTests.cs` | Diperbarui | `ExportFeeRecap` ikut validator registri dan uji atribut `ReadFeeRecap` |
| `Tests/.../Infrastructure/MembershipHarness.cs`, `MembershipReadAndTierControllerTests.cs`, `MembershipRegisterTests.cs` | Diperbarui | Konstruktor service rekap menerima logger dan jam |

### 3.3 Isi berkas

| Bagian | Isi |
| --- | --- |
| Baris 1 | "Rekap Iuran Membership" (tebal) |
| Baris 2 | "Rekap operasional CRM, bukan laporan keuangan resmi" |
| Baris 3 | "Filter: Tanggal Lunas 01/12/2026–31/12/2026; Jenis: Semua; Status Bayar: …; Status Membership: …; Tingkat: …; Tanda: …; Pencarian: …. Diunduh dd/MM/yyyy HH:mm WIB." Kata kunci ditulis utuh di berkas, karena isi berkas memang memuat nama pasien |
| Baris 5 (judul kolom) | No, No. Membership, No. Tagihan, Nama Pasien, No. RM, Tingkat, Jenis, Tanggal Daftar, Nominal, Sudah Dibayar, Sisa, Batas Bayar, Tanggal Lunas, Status Bayar, Status Membership, Kategori Batal, Tanda, Nominal Perlu Refund |
| Baris data | Satu baris per pendaftaran, urutan sama dengan rekap. Nominal angka (`#,##0.00`), tanggal sebagai tanggal (`dd/mm/yyyy`), batas bayar dan tanggal lunas dalam jam WIB. Tanda dalam satu sel ("Tidak Sesuai: <alasan>; Batal – Perlu Refund; Pembayaran Dibalik") |
| Baris total | "Total", "<n> pendaftaran", jumlah Nominal, Sudah Dibayar, Sisa, Nominal Perlu Refund. Ada juga saat tidak ada baris |
| Lain-lain | Baris judul kolom dibekukan; *autofilter* bila ada data |

Tidak ada NIK, No. Telp, maupun alamat (`S6-G-04`).

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | Satu endpoint baru. 200 berkas `.xlsx`; 400 `ApiResponse` (filter tidak sah dengan pesan yang sama seperti rekap, atau `VAL-25`); 500 `ApiResponse` bila berkas gagal dibangun (galat ditulis `ErrorAsync` dengan filter dan jumlah baris) |
| Izin | `PatientMembership : ReadFeeRecap`, sama dengan rekap |
| Database | Baca saja (`INV-15`) |
| Audit | Satu baris `AUD` `PatientMembership.FeeRecapExported` per unduhan berhasil; tidak ada audit untuk unduhan yang ditolak |

## 4. Dokumentasi endpoint

#### Health Services / Patient Management / Master Data / Patient Membership

| Method | Path | Kegunaan | Hak akses | Respons |
| --- | --- | --- | --- | --- |
| `GET` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/fee-recap/export` | Unduh Excel sesuai filter aktif, tanpa paging | `PatientMembership : ReadFeeRecap` | `FileContentResult` (`application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`, nama `rekap-iuran-membership_<daftar\|lunas>_<yyyyMMdd>-<yyyyMMdd>.xlsx`); 400/500 `ApiResponse<object>` |

Query sama dengan `PatientMembershipFeeRecapQuery`; `pageNumber`/`pageSize` diabaikan.

## 5. Verifikasi

Uji dijalankan di salinan proyek uji `C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt`
(alasan sama dengan `BE-CRM-030`/`031`: `BayiUji.cs:77` milik modul lain).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | Build succeeded | `PASS` | Log build |
| `dotnet test --filter PatientMembershipFeeRecap\|MembershipFeeChargePortBillingTests\|MembershipPermissionRegistryTests\|MembershipReadAndTierControllerTests\|MembershipRegisterTests` | 74 dari 74 lulus | `PASS` | Keluaran test |
| Uji mutasi (tiga cacat sekaligus): batas rentang longgar satu hari, kata kunci tidak disamarkan, nominal ditulis sebagai teks | 4 uji gagal: `AT55` (367 hari), uji pengaturan batas, uji penyamaran, `AT54`. Setelah dipulihkan (mtime diperbarui) 41 dari 41 lulus | `PASS` | Keluaran test |
| Uji registri izin + uji controller setelah `ExportFeeRecap` ditambahkan | 7 dari 7 lulus | `PASS` | Keluaran test |
| `dotnet test` seluruh salinan (keadaan `BE-CRM-031`) | 497 uji: 480 lulus, 16 dilewati, 1 gagal artefak lingkungan (governance butuh akar Git) | `EXISTING / ENVIRONMENT ISSUE` | Keluaran test |

Uji unduhan (`PatientMembershipFeeRecapServiceTests`, berkas dibuka ulang dengan ClosedXML):

| Uji | Yang dibuktikan |
| --- | --- |
| `AT54` | Dasar Tanggal Lunas, jenis Semua: nama berkas, baris 1–3, 18 judul kolom; setiap baris sama dengan item rekap (nomor, pasien, tingkat, jenis, tanggal daftar, nominal bertipe angka, status) dengan urutan sama; jam lunas WIB; sel tanda dan kategori batal; baris total sama dengan `totals` rekap. Tepat satu baris audit `[AUD]` dengan teks filter, jumlah baris, waktu WIB, dan pelaku, tanpa nama pasien, No. RM, nomor membership, maupun nominal. Kontrol: pendaftaran belum lunas tidak ikut |
| Penyamaran | Audit `pencarian Wul***` dan tidak memuat "Wulandari"; teks filter lengkap (status bayar, status membership, tingkat, tanda); berkas memuat kata kunci utuh; berkas kosong tetap punya baris total "0 pendaftaran" |
| `AT55` (4 kasus) | 365 dan 366 hari (tahun kabisat) diterima; 367 dan 396 hari → 400 `VAL-25` tanpa audit. Kontrol: rekap layar dengan rentang sama tetap diterima |
| Pengaturan | `FeeRecapExportMaxDays = 31`: 31 hari diterima, 32 ditolak; metadata ikut 31 |
| Filter tidak sah | `LegacyImport` → 400 pesan `VAL-23`, tanpa audit |
| `AT65`/`AT66` | `ChangeTracker` kosong dan jejak membership, tagihan, riwayat status tidak berubah. Tidak ada sel yang memuat NIK, No. Telp, alamat. Sel tanda "Tidak Sesuai: …; Pembayaran Dibalik" |
| Endpoint | `ExportFeeRecap` mengembalikan `FileContentResult` dengan `ContentType` dan nama berkas; pelaku audit dari klaim `username`; rentang 396 hari → `ObjectResult` 400 `ApiResponse` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-54` | Terpenuhi di harness | Uji `AT54` |
| `AT-55` | Terpenuhi di harness (service + controller) | Uji `AT55`, uji endpoint |
| `AT-65`, `AT-66` (sisi unduhan) | Terpenuhi di harness | Uji `AT65_AT66` |
| Isi berkas sama dengan baris rekap untuk filter yang sama | Terpenuhi | Uji `AT54` |
| Kelengkapan audit dibuktikan dari teks pesan | Terpenuhi | Logger perekam di `AT54` dan uji penyamaran |
| Verifikasi: uji endpoint lokal 366 dan 367 hari | Sebagian: dibuktikan pada action controller dengan basis data harness. **Belum**: panggilan HTTP ke backend lokal (aksi `ReadFeeRecap` belum terpasang di jabatan mana pun sampai `BE-CRM-035`) | Uji endpoint |
| Verifikasi: unduhan 12 bulan data dev ≤ 15 detik | **Belum diukur.** Butuh backend lokal pada devYoga | — |
| DoD: laporan task | Terpenuhi | Laporan ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Keputusan implementasi | (1) Rentang dihitung inklusif: `endDate − startDate + 1 ≤ FeeRecapExportMaxDays`, sesuai contoh `VAL-25` (365 hari diterima, 396 ditolak). (2) Tidak ada audit untuk unduhan yang ditolak, karena tidak ada data yang keluar. (3) Total di berkas dijumlah dari baris yang sama dengan isi berkas, sehingga selalu cocok dengan tabelnya |
| Peringatan rilis | Selama `BE-CRM-035` belum dijalankan, hanya superadmin yang dapat mengunduh. `FE-CRM-013` tetap tidak boleh dirilis sebelum `BE-CRM-033` (catatan dari `FE-CRM-013`) |
| Masalah yang diketahui | Proyek uji repository gagal kompilasi (`BayiUji.cs:77`) dan `EnsureCreated` SQLite gagal `btrim`; milik modul lain, tercatat tanpa kartu task baru |
| Penyegaran blueprint | `api-contract.md` masih menandai `/admin/fee-recap/export` "Rencana (belum tersedia)"; disegarkan pada pass blueprint (kontrak terkunci hash) |
| Dependency berikutnya | `BE-CRM-035` (pasang `ReadFeeRecap`), lalu uji endpoint `AT-52`/`AT-53`/`AT-55` dengan akun asli dan pengukuran `NFR-011` untuk `BE-CRM-031` dan `032` |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Perubahan sampingan | `NONE`. Mutasi dipulihkan, mtime diperbarui, diuji ulang |
| Status Git | Tidak di-commit |

## Pembaruan 2026-12-04 — uji endpoint dengan akun asli (sesudah `BE-CRM-035`)

Backend lokal `http://localhost:5107` pada devYoga, skrip `scratchpad\uji035.mjs`.

| Skenario | Akun | Hasil |
| --- | --- | --- |
| Unduh 1 Des 2025 – 30 Nov 2026 (365 hari), semua jenis | `citra.amelia` | `200`, berkas `.xlsx` sah (`PK`), 7.864 byte, 1.454 ms (pemanggilan pertama), nama `rekap-iuran-membership_daftar_20251201-20261130.xlsx` |
| Unduh 1 Des 2025 – 1 Des 2026 (366 hari) | `citra.amelia` | `200`, 90 ms |
| Unduh 30 Nov 2025 – 1 Des 2026 (367 hari) | `citra.amelia` | `400` "Rentang unduhan paling lama 12 bulan. Persempit tanggal lalu unduh lagi." (`VAL-25`) |
| Unduh jenis `LegacyImport` | `citra.amelia` | `400` pesan `VAL-23` |
| Unduh November 2026 | `gilang.mahendra` (`ReadFeeRecap` saja) | `200` |
| Unduh November 2026 | dr. Bima (tanpa `ReadFeeRecap`) | `403` |
| Audit | — | Tiga baris `[AUD] PatientMembership.FeeRecapExported` (dua unduhan Citra, satu Gilang) dengan filter dan jumlah baris; unduhan yang ditolak `400`/`403` tidak tercatat |

| Kriteria | Status baru |
| --- | --- |
| Uji endpoint lokal 366 dan 367 hari | **Terpenuhi** lewat HTTP |
| Unduhan 12 bulan data dev ≤ 15 detik | **Terpenuhi**: 1,5 detik. devYoga hanya punya 4 pendaftaran pada rentang itu, jadi angka ini bukan uji volume |
