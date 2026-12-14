# Planning — Kesiapan Data Pegawai (daftar kekurangan data wajib per pegawai dan pengaturan sekali isi)

| Field | Nilai |
| --- | --- |
| Tanggal | 10 Desember 2026 |
| Modul | Sumber Daya Manusia — Pengelolaan Tenaga Kerja (Workforce Core) |
| Repository terdampak | `NewQuilvianSystemBackend` (endpoint baca-saja baru + satu endpoint Buat Akun Login) dan `QuilvianSystemFrontendDev` (layar baru + satu butir menu) |
| Status | Disetujui dan diimplementasikan 10 Desember 2026 (seluruh rekomendasi bagian 4; lihat bagian 10) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |

---

## 1. Latar belakang

Bagian SDM sering mendapat laporan seperti "Jadwal Saya kosong", "cuti saya ditolak", atau "tukar shift
gagal". Penyebabnya hampir selalu data pegawai yang belum lengkap, bukan program yang rusak. Saat ini
tidak ada satu layar pun yang menunjukkan **siapa kurang data apa**. SDM harus membuka data pegawai satu
per satu, atau menunggu pegawai mengeluh.

Analisis 10 Desember 2026 menelusuri setiap layanan sampai ke kode backend dan menghitung isi DB dev
(baca-saja). Hasilnya untuk **54 pegawai aktif** (`MstEmployee` aktif):

| Data wajib | Terisi | Kalau kosong, yang terjadi (bukti) |
| --- | ---: | --- |
| Akun login terhubung ke profil pegawai | 46 | Semua layanan mandiri gagal: "Akun ini belum terhubung ke profil pegawai" (`Areas/SelfServices/HumanResource/Services/MyScheduleSelfService.cs:341`, `Shared/HumanResource/Services/HumanResourceContextService.cs:91`) |
| Penempatan utama berlaku | 49 (yang sudah berisi RS **dan** unit: 1) | Konteks pegawai tidak lengkap. Roster tidak bisa dibuat per ruangan (saat ini terpaksa per departemen). Titik absensi ditebak lewat departemen (`AttendanceSelfServiceCaptureService.cs:588-620`) |
| Atasan langsung yang berwenang menyetujui | 13 | Cuti, pembatalan cuti, koreksi presensi, tukar shift, perubahan jadwal, SPPD, dan resign ditolak: "Approver untuk step … tidak dapat ditentukan" (`WorkflowService.cs:655-662`). Atasan wajib punya relasi `CanApproveRequests` dan akun aktif (`WorkflowService.cs:2156-2200`, `2242-2262`) |
| TMT (tanggal mulai bekerja) | 54 terisi, **43 di antaranya masa kerja < 12 bulan** (42 tercatat tahun 2026) | Bila TMT salah, pegawai dianggap belum berhak cuti tahunan dan dilewati saat buka periode (`LeaveEntitlementOpeningService.cs:287-303`) |
| Kontrak / SK berlaku | 9 | Tidak ada pengingat kontrak habis, dan jadwal sesudah kontrak berakhir tidak dibatalkan |
| Jadwal terbit (roster) atau jadwal tetap | 46 (roster uji berhenti **31 Jan 2027**) | Layar "Tidak ada jadwal terbit" (`MyScheduleSelfService.cs:162`, `572`). Cuti hari kerja ditolak: "Jadwal tanggal … belum dapat diselesaikan" (`LeaveRequestCalculationService.cs:534`) |
| Saldo cuti tahun berjalan | 11 | "Saldo cuti aktif tidak tersedia" (`LeaveRequestCalculationService.cs:618`) |
| STR/SIP tenaga klinis | 0 | Pemantau masa berlaku izin praktik tidak jalan. Aturan STR/SIP per jabatan (`MstCredentialingRequirement`) juga masih 0 |
| Gaji: penetapan gaji disetujui | 9 | "Belum ada penetapan gaji utama…" (`PayrollManagement/Services/PayrollReadinessEvaluator.cs:91`) |

Pengaturan sekali isi di DB dev:

| Pengaturan | Isi | Kalau kosong |
| --- | --- | --- |
| Kalender kerja + libur nasional | 2026 dan 2027 ✅ | Hari libur dianggap hari kerja |
| Lokasi absensi | 1 titik ✅ | Absen mandiri ditolak (`AttendanceSelfServiceCaptureService.cs:108`) |
| Jenis, kebijakan, dan kebijakan hak cuti | 9 / 8 / 1 ✅ | Buka periode hak cuti ditolak (`LeaveEntitlementOpeningService.cs:110`) |
| Periode hak cuti | 2026 ✅, **2027 belum** | Mulai 1 Jan 2027 seluruh pegawai tidak punya saldo |
| **Kebijakan lembur** | **0** ❌ | "Tidak ada overtime policy aktif…" (`OvertimePolicyResolverService.cs:60`) |
| Workflow pengajuan pegawai | 17 jenis aktif ✅ | Pengajuan tidak bisa dibuat |
| Aturan STR/SIP per jabatan | **0** ❌ | Sistem tidak tahu siapa yang wajib punya STR/SIP |
| Kebijakan tarif PPh berlaku | **0** ❌ | "Belum ada kebijakan tarif PPh berversi…" (`PayrollTaxInsuranceRules.cs:307`) |
| Periode payroll | **0** ❌ | "Periode payroll tidak ditemukan" (`PayrollRunService.cs:1032`) |

Catatan koreksi atas analisis: kebijakan iuran BPJS **tidak** dimasukkan. Layar kebijakan BPJS sudah
dipensiunkan (`payroll-policy-list-view.jsx:51`, PAY-FE-FIX-007), dan iuran BPJS bukan syarat kelengkapan
payroll (`PayrollDataReadinessService.cs:185`).

### 1.1 Yang sudah ada dan dipakai ulang

| Kebutuhan | Yang sudah ada | Lokasi |
| --- | --- | --- |
| Pola layar daftar kelengkapan | Kelengkapan Data Payroll (Hero, SummaryCards, DataFilter, DataTable, Pagination) | `QuilvianSystemFrontendDev/src/components/view/payroll/data-readiness/payroll-data-readiness-view.jsx` |
| Penilai data gaji dan rekening | `PayrollHrdSourceReader` + `PayrollReadinessEvaluator.AssessHrd` (pesan yang sama dengan layar Payroll) | `NewQuilvianSystemBackend/Areas/Corporate/PayrollManagement/Services/` |
| Penilai kebijakan PPh berlaku | `PayrollStatutoryPolicyResolver.GetAvailabilityAsync` | dipakai `PayrollDataReadinessService.cs:87` |
| Tahap habis kontrak (H-60) | `ContractRenewalBuckets` (dipakai Dashboard SDM) | `HrdWorkforceDashboardService.cs:129-142` |
| Tautan "Lengkapi" per pegawai | Editor data pegawai per sub-data: `buildEmployeeWorkforceResourceUrl/CreateUrl(employeeId, resourceKey)` dengan `managerAssignments`, `organizationAssignments`, `contractHistories`, `credentialLicenses`, `salaryAssignments`, `bankAccounts`, `taxes` | `QuilvianSystemFrontendDev/src/utils/hr/master-data/employee/employee-route-utils.jsx:60-120` |
| Buka periode hak cuti | `POST leave/entitlement-periods/open` (ada mode pratinjau `isDryRun`, idempoten). **Belum ada layar frontend** | `LeaveEntitlementPeriodController.cs:47` |
| Buat akun login | Hanya saat **membuat** pegawai baru (`CreateLoginAccount`). **Tidak ada endpoint untuk pegawai lama** | `EmployeeController.cs:986`, helper `CreateLoginAccountForEmployeeAsync` `:3616` |

### 1.2 Contoh di rumah sakit

**Hari ini:** Rina, perawat Rawat Inap, menekan *Ajukan Tukar Shift*, lalu ditolak "Approver … tidak dapat
ditentukan". Rina menelepon SDM. Staf SDM membuka data Rina satu per satu dan baru menemukan relasi
atasannya belum diisi. Pegawai lain dengan masalah yang sama baru ketahuan setelah mereka mengeluh juga.

**Sesudah:** setiap Senin pagi, Staf Adm. Kepegawaian membuka **Kesiapan Data Pegawai**, lalu menyaring
"Butir: Atasan langsung". Muncul 41 nama, dikelompokkan per departemen. Dengan tombol *Lengkapi*, ia
langsung masuk ke form Relasi Atasan masing-masing pegawai. Panel atas juga mengingatkan "Periode hak cuti
2027 belum dibuka", dan ia membukanya dengan satu tombol pada 2 Januari.

---

## 2. Tujuan

Satu layar untuk Bagian SDM yang menunjukkan, per pegawai, data wajib mana yang masih kosong atau
bermasalah, dan pengaturan sekali isi mana yang belum dibuat. Setiap kekurangan punya tautan langsung ke
layar perbaikannya, supaya jadwal, cuti, presensi, persetujuan, dan gaji bisa berjalan.

---

## 3. Gambaran layar

Data di bawah adalah data samaran.

```text
┌─ Kesiapan Data Pegawai ───────────────────────────────────────────────────────┐
│ Data wajib agar jadwal, cuti, presensi, persetujuan, dan gaji berjalan.        │
│ Diperbarui 10-12-2026 09.15                                     [Muat ulang]   │
└────────────────────────────────────────────────────────────────────────────────┘
┌ Pegawai aktif ┐ ┌ Lengkap ┐ ┌ Belum lengkap ┐ ┌ Masa kerja < 12 bulan ┐
│      54       │ │    6    │ │      48       │ │  43 · periksa TMT     │
└───────────────┘ └─────────┘ └───────────────┘ └───────────────────────┘

┌ Pengaturan sekali isi ────────────────────────────────────────────────────────┐
│ ✓ Kalender & hari libur 2026, 2027          ✓ Lokasi absensi (1 titik)         │
│ ✓ Jenis & kebijakan cuti                    ✓ Workflow pengajuan pegawai 7/7   │
│ ✓ Periode hak cuti 2026                     ✗ Periode hak cuti 2027   [Buka]   │
│ ✗ Kebijakan lembur              [Atur]      ✗ Aturan STR/SIP per jabatan [Atur]│
│ (bila "Tampilkan data gaji" aktif)                                             │
│ ✗ Kebijakan tarif PPh berlaku   [Atur]      ✗ Periode payroll Des 2026  [Atur] │
└────────────────────────────────────────────────────────────────────────────────┘

[Cari nama / NIP     ] [Departemen ▾] [Unit ▾] [Status: Belum lengkap ▾]
[Butir: Semua ▾]  [☐ Tampilkan data gaji]

┌─────────────────────────┬──────────────────────┬─────────┬─────────────────────────────┬───────┐
│ Pegawai                 │ Penempatan           │ Lengkap │ Perlu dilengkapi            │       │
├─────────────────────────┼──────────────────────┼─────────┼─────────────────────────────┼───────┤
│ Rina Lestari            │ Keperawatan          │  4 / 6  │ ✗ Atasan  ✗ Kontrak         │ Lihat │
│ WFP-RSMMC-00099         │ Perawat Pelaksana    │         │ ! Unit belum diisi          │       │
├─────────────────────────┼──────────────────────┼─────────┼─────────────────────────────┼───────┤
│ Budi Santoso            │ Keuangan             │  5 / 7  │ ✗ Saldo cuti 2026           │ Lihat │
│ WFP-RSMMC-00102         │ Staf Kasir           │         │ ! Jadwal habis 31-01-2027   │       │
└─────────────────────────┴──────────────────────┴─────────┴─────────────────────────────┴───────┘
                                                              ‹ 1 2 3 ›   10 / halaman

Klik "Lihat" → jendela detail:
┌ Kesiapan Data — Rina Lestari (WFP-RSMMC-00099) ─────────────────────────── ✕ ┐
│ Butir              Status            Keterangan                      Aksi    │
│ Akun login         ✓ Aktif           rina.lestari@rs.local                   │
│ Penempatan         ! Sebagian        Unit/ruangan belum diisi        Lengkapi│
│ Atasan langsung    ✗ Belum ada       Cuti & tukar shift akan ditolak Lengkapi│
│ TMT                ✓ 04-04-2026      Masa kerja 8 bulan              Ubah    │
│ Kontrak / SK       ✗ Belum ada       —                               Lengkapi│
│ Jadwal             ✓ Roster          Terbit s.d. 31-01-2027          Buka    │
│ Saldo cuti 2026    – Belum berhak    Berhak mulai 04-04-2027                 │
│ STR/SIP            – Tidak wajib     Jabatan tanpa aturan STR/SIP            │
│ Data gaji          ✗ Belum siap      Gaji, rekening, profil pajak    Lengkapi│
└──────────────────────────────────────────────────────────────────────────────┘
```

Tanda: `✓` hijau = lengkap, `!` kuning = sebagian atau segera habis, `✗` merah = kosong (memblokir layanan),
`–` abu-abu = tidak berlaku untuk pegawai ini (tidak dihitung dalam pecahan "Lengkap").

| Wilayah layar | Komponen yang dipakai ulang |
| --- | --- |
| Judul | `Hero` |
| Empat kartu angka | `SummaryCards` (`summary-grid`) |
| Panel pengaturan sekali isi | `InformationAlert` + daftar sederhana (CSS module baru kecil) |
| Penyaring | `DataFilter` + `FilterSelect` |
| Tabel | `DataTable` + `Pagination`, dengan sel dua baris mengikuti pola tabel SDM yang ada |
| Jendela detail | Pola modal `workforce-payroll-data-detail-modal.jsx` |
| Tanpa hak akses | `AccessDeniedGate` |
| Pesan | `ToastStack` |

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Letak menu | Butir tingkat 1 di **Sumber Daya Manusia**, tepat di bawah *Dashboard SDM*: **Kesiapan Data Pegawai**, alamat `/hr/workforce-core/data-readiness` | A: tab baru di dalam Dashboard SDM (tanpa butir menu). B: di dalam folder *Pengelolaan Tenaga Kerja* |
| 2 | Siapa yang didaftar | Pegawai aktif (`MstEmployee` aktif, saat ini 54) | Ditambah dokter dan pengguna eksternal (81 profil). Jadwal praktik dan hak cuti dokter diatur berbeda, sehingga banyak butir tidak berlaku |
| 3 | Butir wajib yang menentukan "Lengkap" | 8 butir: Akun, Penempatan, Atasan, TMT, Kontrak/SK, Jadwal, Saldo cuti, STR/SIP. "Lengkap" = tidak ada tanda merah | Data gaji ikut menentukan "Lengkap" |
| 4 | Penempatan tanpa RS/unit | **Kuning**, karena layanan masih berjalan lewat departemen | Merah. Akibatnya 48 dari 49 pegawai langsung merah |
| 5 | Pegawai tanpa atasan di sistem (mis. Direktur Utama) | Tetap merah, tanpa pengecualian. Cukup 1–2 baris dan bisa dimaklumi | Tanda pengecualian manual per pegawai. Butuh kolom baru di database |
| 6 | Saldo cuti untuk masa kerja < 12 bulan | **Abu-abu "Belum berhak, mulai dd-MM-yyyy"**, sama dengan aturan buka periode. Kartu "Masa kerja < 12 bulan" membantu SDM menemukan TMT yang salah | Merah |
| 7 | Siapa yang wajib STR/SIP | Hanya pegawai yang jabatan atau profesinya punya **Persyaratan Kredensial** aktif berjenis izin. Bila aturan belum ada, panel atas menandai "Aturan STR/SIP per jabatan belum diatur" dan kolomnya abu-abu | Tebakan per departemen (semua pegawai Keperawatan/Medis dianggap wajib) |
| 8 | Data gaji | Butir terpisah, **disembunyikan secara bawaan** (centang "Tampilkan data gaji"), tidak ikut menentukan "Lengkap". Hanya status, tanpa nominal. Pesannya sama dengan Kelengkapan Data Payroll | Tidak ditampilkan sama sekali; cukup tautan ke `/payroll/data-readiness` |
| 9 | Tombol perbaikan | Setiap butir merah/kuning punya tautan *Lengkapi* ke layar yang sudah ada. Ditambah **dua tombol cepat** untuk hal yang belum punya layar: **Buat Akun Login** (perlu backend baru kecil) dan **Buka Periode Hak Cuti** (endpoint sudah ada) | Tautan saja; Fase 3 dilewati |
| 10 | Hak akses layar | Resource baru `HrdWorkforceDataReadiness : Read`, diberikan admin lewat **Akses Role** ke Kepala Bagian SDM dan Staf Adm. Kepegawaian | Memakai `HrdWorkforceDashboard : Read` (tanpa resource baru; siapa pun yang bisa melihat Dashboard SDM ikut melihat layar ini) |
| 11 | Ambang "jadwal segera habis" | Kuning bila jadwal terbit terakhir kurang dari **14 hari** lagi | 7 hari atau 30 hari |
| 12 | Bentuk tabel | Satu kolom "Perlu dilengkapi" berisi lencana butir yang kurang, dengan detail di jendela. Cocok untuk layar sempit dan ponsel | 8 kolom ✓/✗ terpisah (tabel melebar dan perlu digulir mendatar) |

---

## 5. Isi

| No | Bagian / Fitur | Isi | Sumber layar / endpoint | Izin |
| ---: | --- | --- | --- | --- |
| 1 | Menu | *Kesiapan Data Pegawai* di bawah *Dashboard SDM* | `menu-items.jsx` | `HrdWorkforceDataReadiness : Read` |
| 2 | Kartu angka | Pegawai aktif, Lengkap, Belum lengkap, Masa kerja < 12 bulan | `GET workforce-data-readiness/summary` | sama |
| 3 | Pengaturan sekali isi | 10 butir (12 bila data gaji ditampilkan), masing-masing ✓/✗ + keterangan + tautan *Atur* | `GET workforce-data-readiness/summary?includePayroll=` | sama |
| 4 | Daftar pegawai | Nama + NIP, departemen + jabatan, pecahan lengkap, lencana kekurangan, tombol *Lihat* | `GET workforce-data-readiness` | sama |
| 5 | Penyaring | Cari nama/NIP, departemen, unit, status (Semua/Belum lengkap/Lengkap), butir yang kurang, centang data gaji | parameter query daftar | sama |
| 6 | Detail pegawai | 8 butir (9 dengan data gaji): status, keterangan, tautan *Lengkapi* | `GET workforce-data-readiness/{employeeId}` | sama |
| 7 | Tombol cepat Buat Akun Login | Di detail, bila butir Akun merah. Jendela konfirmasi menampilkan email pegawai | `POST master-data/employees/{id}/user-account` (**baru**) | `Employee : Update` |
| 8 | Tombol cepat Buka Periode Hak Cuti | Di panel atas, bila periode tahun berjalan/tahun depan belum dibuka. Pratinjau dulu (jumlah dapat hak / dilewati), lalu konfirmasi | `POST leave/entitlement-periods/open` (sudah ada) | `LeaveEntitlementPeriod : Create` |

### 5.1 Aturan tampil

| Kondisi | Yang terjadi |
| --- | --- |
| Tidak punya `HrdWorkforceDataReadiness : Read` | Menu tidak tampil; membuka alamat langsung → `AccessDeniedGate` |
| Tidak punya izin layar tujuan *Lengkapi* (mis. `WfpManagerAssignment`) | Tautan tetap tampil; layar tujuan yang menolak (perilaku yang sudah ada) |
| Tidak punya `Employee : Update` | Tombol *Buat Akun Login* tidak tampil |
| Tidak punya `LeaveEntitlementPeriod : Create` | Tombol *Buka* tidak tampil; butir tetap ✗ dengan keterangan |
| Butir periode hak cuti tahun depan | Hanya tampil pada bulan Desember |
| Centang "Tampilkan data gaji" mati | Butir gaji di panel atas dan di detail disembunyikan; penyaring "Butir: Data gaji" tidak tersedia |
| Lebar ponsel 390 px | Kartu menjadi 2 kolom, panel atas 1 kolom, tabel memakai pola tabel yang ada tanpa gulir mendatar halaman |

### 5.2 Aturan penilaian per butir (dihitung backend)

Tanggal acuan memakai tanggal operasional WIB (`AppDateTimeHelper.OperationalDate()`).

| Butir | Hijau | Kuning | Merah | Abu-abu | Tautan *Lengkapi* |
| --- | --- | --- | --- | --- | --- |
| Akun login | Akun aktif dengan `WorkforceProfileId` = profil pegawai atau `EmployeeId` = pegawai | — | Belum ada akun / akun nonaktif | — | Tombol *Buat Akun Login* (Fase 3) |
| Penempatan | Penempatan utama berlaku (`WfpOrganizationAssignment` `IsPrimary`, tanggal efektif) berisi departemen, jabatan, RS, unit | Ada departemen + jabatan, tetapi RS atau unit kosong | Tidak ada penempatan utama berlaku | — | `organizationAssignments` |
| Atasan langsung | Relasi berlaku (`WfpManagerAssignment`) dengan `CanApproveRequests`; atasan aktif dan punya akun aktif | — | Belum ada / tidak diberi wewenang menyetujui / atasan tanpa akun aktif (tiga keterangan berbeda) | — | `managerAssignments` |
| TMT | `JoinDate` terisi; tampil tanggal + masa kerja | — | `JoinDate` kosong | — | Edit pegawai |
| Kontrak / SK | `WfpContractHistory` `IsCurrent`, aktif, sudah mulai, belum berakhir | Berakhir ≤ 60 hari (`ContractRenewalBuckets`) | Tidak ada kontrak berlaku | — | `contractHistories` |
| Jadwal | Jadwal tetap aktif berlaku, **atau** shift terbit terakhir ≥ hari ini + 14 hari (roster `Published`/`Closed`, status shift `Published`/`Confirmed`/`Completed`, sama dengan Jadwal Saya) | Shift terbit terakhir < hari ini + 14 hari | Tidak ada jadwal tetap dan tidak ada shift terbit mulai hari ini | — | `/hr/scheduling/roster` |
| Saldo cuti tahun berjalan | Ada `WfpLeaveBalance` tahun berjalan untuk jenis cuti dengan kebijakan hak tahunan (`AnnualGrant`); tampil sisa hari | — | Tidak ada saldo padahal masa kerja ≥ syarat minimal | Masa kerja < syarat minimal (dari kebijakan hak cuti; bawaan 12 bulan): "Belum berhak, mulai dd-MM-yyyy" | Tombol *Buka* di panel atas |
| STR/SIP | Setiap jenis izin yang diwajibkan punya `WfpCredentialLicense` aktif, tidak dicabut, belum kedaluwarsa | Kedaluwarsa ≤ 30 hari | Belum ada / kedaluwarsa / dicabut | Jabatan/profesi tanpa Persyaratan Kredensial berjenis izin | `credentialLicenses` |
| Data gaji (opsional) | Penetapan gaji disetujui + rekening payroll terverifikasi (`PayrollReadinessEvaluator.AssessHrd`) + profil pajak (`PrlTax`) aktif | — | Daftar kekurangan dengan pesan yang sama seperti layar Payroll, ditambah "Profil pajak belum diisi" | Centang data gaji mati | `salaryAssignments` / `bankAccounts` / `taxes` |

Pengaturan sekali isi:

| Kode | Butir | Hijau bila | Tautan *Atur* |
| --- | --- | --- | --- |
| `CALENDAR` | Kalender kerja & hari libur | Kalender aktif tahun berjalan berisi ≥ 1 hari libur; pada Desember juga tahun depan | `/hr/master-data/work-calendar` |
| `ATTENDANCE_LOCATION` | Lokasi absensi | ≥ 1 `MstAttendanceLocation` aktif yang mengizinkan absen ponsel | — (belum ada layar kelola; lihat bagian 9) |
| `ATTENDANCE_SETTING` | Pengaturan presensi | `HrdAttendanceSetting` aktif | `/hr/attendance/settings` |
| `SHIFT` | Jenis shift | ≥ 1 `MstShift` aktif | `/hr/master-data/shift` |
| `LEAVE_POLICY` | Jenis, kebijakan, dan kebijakan hak cuti tahunan | Ketiganya aktif; ada kebijakan hak `AnnualGrant` | `/hr/master-data/leave-entitlement-policy` |
| `LEAVE_PERIOD_CURRENT` | Periode hak cuti tahun berjalan | `TrxLeaveEntitlementPeriod` tahun berjalan ada | Tombol *Buka* |
| `LEAVE_PERIOD_NEXT` | Periode hak cuti tahun depan (hanya Desember) | Periode tahun depan ada | Tombol *Buka* (tanggal penilaian 1 Jan tahun depan) |
| `OVERTIME_POLICY` | Kebijakan lembur | ≥ 1 `MstOvertimePolicy` aktif | `/hr/master-data/overtime-policy` |
| `WORKFLOWS` | Workflow pengajuan pegawai | `MstWorkflowDefinition` aktif dengan ≥ 1 langkah aktif untuk 7 jenis: `LeaveRequest`, `LeaveCancellation`, `AttendanceCorrection`, `ShiftSwap`, `SCHEDULE_CHANGE_REQUEST`, `HRD_TRV_REQUEST`, `Resignation`. Keterangan menyebut yang belum ada | `/hr/master-data/workflow-definition` |
| `LICENSE_RULES` | Aturan STR/SIP per jabatan | ≥ 1 `MstCredentialingRequirement` aktif dengan jenis izin | `/hr/master-data/credentialing-requirement` |
| `TAX_POLICY` (data gaji) | Kebijakan tarif PPh berlaku | `PayrollStatutoryPolicyResolver` → `TaxApproved` | `/payroll/policies/tax` |
| `PAYROLL_PERIOD` (data gaji) | Periode payroll bulan ini | `MstPayrollPeriod` aktif mencakup hari ini | `/payroll/master-data/payroll-period` |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/DTOs/HrdWorkforceDataReadinessDtos.cs` | Query daftar, respons ringkasan, butir pengaturan, baris pegawai, detail butir, konstanta kode butir dan status |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/Services/HrdWorkforceDataReadinessService.cs` | Memuat data dalam beberapa kueri massal (tanpa kueri per pegawai), menilai 8–9 butir di memori, lalu menyaring dan memecah halaman. Baca-saja |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforceCore/Controllers/HrdWorkforceDataReadinessController.cs` | 3 endpoint GET (bagian 7) |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/WorkforceDataReadinessTests.cs` | Uji aturan per butir: hijau/kuning/merah/abu, "Lengkap", dan penyaring |
| `QuilvianSystemFrontendDev/src/app/hr/workforce-core/data-readiness/page.jsx` | Route tipis |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-view.jsx` | Komposisi layar |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-table-columns.jsx` | Kolom tabel |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-setup-panel.jsx` | Panel pengaturan sekali isi |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-detail-modal.jsx` | Jendela detail per pegawai |
| `QuilvianSystemFrontendDev/src/components/view/hr/workforce-core/workforce-data-readiness-quick-actions.jsx` | Jendela Buat Akun Login dan Buka Periode Hak Cuti (Fase 3) |
| `QuilvianSystemFrontendDev/src/lib/hooks/hr/workforce-core/use-workforce-data-readiness.js` | Pengendali data (pola `use-payroll-data-readiness.js`: pembatalan request lama, toast) |
| `QuilvianSystemFrontendDev/src/lib/services/hr/workforce-data-readiness-service.js` | Panggilan Axios ke 3 endpoint + 2 tombol cepat |
| `QuilvianSystemFrontendDev/src/lib/constants/hr/workforce-core/workforce-data-readiness-constants.js` | Teks, opsi penyaring, peta butir → `resourceKey`/alamat tautan |
| `QuilvianSystemFrontendDev/src/utils/hr/workforce-data-readiness-utils.js` | Normalisasi respons, pembentuk tautan *Lengkapi* |
| `QuilvianSystemFrontendDev/src/style/hr/workforce-core/workforce-data-readiness.module.css` | Gaya panel dan lencana status (memakai token yang ada) |
| `QuilvianSystemFrontendDev/tests/unit/workforce-data-readiness.test.mjs` | Menu, route, peta tautan, normalisasi, aturan tampil tombol |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `NewQuilvianSystemBackend/Program.cs` | Daftarkan `HrdWorkforceDataReadinessService` (dekat baris 1240, Dashboard SDM) |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/MasterData/Workforce/Controllers/EmployeeController.cs` | Fase 3: endpoint `POST {id:guid}/user-account` yang memakai ulang `CreateLoginAccountForEmployeeAsync` |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/MasterData/Workforce/DTOs/EmployeeDtos.cs` | Fase 3: request opsional (izin daftar sidik jari + alasan, mengikuti `CreateEmployeeRequest`) |
| `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx` | Butir tingkat 1 baru setelah `corporateHrWorkforceDashboard` (berkas CRLF; jaga akhir baris) |
| `QuilvianSystemFrontendDev/tests/unit/hr-master-data-sidebar-grouping.test.mjs` | `HR-13`: daftar tingkat 1 ditambah "Kesiapan Data Pegawai"; total leaf SDM 234 → 235 (baris ±943 dan ±1054). Test disesuaikan, bukan dibiarkan gagal |

Tidak ada migration dan tidak ada tabel baru. Resource izin baru terdaftar otomatis dari atribut
`[AccessController]`/`[AccessAction]`, seperti controller lain. Pemberian izin ke jabatan SDM dilakukan admin
lewat layar Akses Role.

---

## 7. Urutan pengerjaan

### Fase 1 — Backend baca-saja

1. DTO + service + controller + pendaftaran DI.
2. Kueri massal: pegawai aktif, akun, penempatan utama, relasi atasan + akun atasan, kontrak berlaku, jadwal
   tetap, tanggal shift terbit terakhir per pegawai, saldo cuti tahun berjalan, persyaratan kredensial + izin
   pegawai, dan (bila `includePayroll`) `PayrollHrdSourceReader.LoadSalariesAsync/LoadBanksAsync` + `PrlTax`.
3. Penilaian per butir sesuai bagian 5.2. Pesan memakai bahasa pengguna, misalnya "Cuti & tukar shift akan
   ditolak sampai atasan diisi".
4. Uji unit `WorkforceDataReadinessTests` (DbContext in-memory, seperti `MyScheduleTests`).

#### Corporate / Human Resource / Workforce Core / Workforce Data Readiness

Base URL: `api/v1/corporate/human-resource/workforce-data-readiness`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/summary?includePayroll=false` | 4 angka + butir pengaturan sekali isi | `HrdWorkforceDataReadiness : Read` |
| GET | `/?search=&departmentId=&organizationUnitId=&status=Incomplete&item=MANAGER&includePayroll=false&pageNumber=1&pageSize=10` | Daftar pegawai + lencana kekurangan | `HrdWorkforceDataReadiness : Read` |
| GET | `/{employeeId:guid}?includePayroll=false` | Detail semua butir satu pegawai | `HrdWorkforceDataReadiness : Read` |

Nilai `status`: `All`, `Incomplete`, `Complete`. Nilai `item`: `ACCOUNT`, `PLACEMENT`, `MANAGER`, `JOIN_DATE`,
`CONTRACT`, `SCHEDULE`, `LEAVE_BALANCE`, `LICENSE`, `PAYROLL`. Galat: 400 bila `pageSize` > 100 atau nilai
`status`/`item` tidak dikenal; 404 bila pegawai tidak ada atau tidak aktif.

### Fase 2 — Frontend layar dan menu

1. Service, hook, constants, utils.
2. View: Hero, kartu, panel pengaturan, penyaring, tabel, jendela detail. Tautan *Lengkapi* dibentuk dengan
   `buildEmployeeWorkforceCreateUrl(employeeId, resourceKey)` bila datanya belum ada, dan
   `buildEmployeeWorkforceResourceUrl` bila datanya ada tetapi perlu diperbaiki.
3. Butir menu + penyesuaian `HR-13` + test unit baru.
4. Penyaring disimpan di query string URL, supaya tombol kembali dari layar *Lengkapi* mengembalikan
   saringan yang sama.

### Fase 3 — Tombol cepat

1. Backend: `POST api/v1/corporate/human-resource/master-data/employees/{id}/user-account`.
2. Frontend: dua jendela konfirmasi (lebar mengikuti aturan ConfirmModal yang ada), lalu muat ulang ringkasan
   dan baris sesudah sukses.

#### Corporate / Human Resource / Master Data / Employee

Base URL: `api/v1/corporate/human-resource/master-data/employees`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/{id:guid}/user-account` | **Baru.** Buat akun login untuk pegawai lama yang belum punya akun | `Employee : Update` |

Aturan validasi (disalin ke form):
- Email pegawai wajib diisi: "Email employee wajib diisi untuk membuat akun login."
- Tanggal lahir wajib diisi, karena dipakai sebagai sandi awal: "BirthDate employee wajib diisi untuk generate password awal."
- Email belum dipakai akun lain.
- **Baru:** pegawai sudah punya akun → 409 "Pegawai ini sudah punya akun login."
- Sandi awal mengikuti aturan pembuatan pegawai baru dan wajib diganti saat login pertama.

#### Corporate / Human Resource / Leave Management / Entitlement Period

Base URL: `api/v1/corporate/human-resource/leave/entitlement-periods`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/open` | Sudah ada. Body `{ periodYear, asOfDate, isDryRun, notes }`. Dipanggil dua kali: `isDryRun: true` untuk pratinjau, lalu `false` untuk membuka | `LeaveEntitlementPeriod : Create` |

Aturan validasi yang ditampilkan: tahun harus valid; tanggal penilaian harus berada di dalam tahun periode;
kebijakan hak cuti tahunan (`AnnualGrant`) wajib ada. Proses ini idempoten: membuka ulang tidak menggandakan
hak.

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | Build backend cepat (OutDir scratch, `--no-restore -p:SkipMigrationMetadata=true -p:RunAnalyzers=false`) | 0 error |
| 2 | `WorkforceDataReadinessTests` + uji HR yang menyentuh `EmployeeController` | Lulus; tidak ada kegagalan baru dibanding baseline |
| 3 | Uji API ke DB dev (baca-saja) sebagai superadmin | Angka ringkasan sama dengan hitungan SQL bagian 1 (54 pegawai, atasan 13, saldo 11, dst.) |
| 4 | ESLint file yang berubah | Tanpa error baru |
| 5 | Unit test FE dibanding HEAD | `HR-13` dan test baru lulus; tidak ada test lain yang baru gagal |
| 6 | `npm run build` | Berhasil |
| 7 | Uji browser headed (Chrome CDP) | Superadmin: kartu, panel, penyaring "Butir: Atasan", detail, tautan *Lengkapi* membuka form Relasi Atasan pegawai yang benar. Akun tanpa izin: menu tidak tampil dan alamat langsung ditolak |
| 8 | Tombol cepat tanpa menulis DB | `page.route` mencegat kedua POST; pastikan body benar dan pesan galat 400/409 tampil. Penulisan sungguhan ke DB dev hanya dengan izin pemilik |
| 9 | Lebar ponsel 390 px | Tidak ada gulir mendatar halaman |
| 10 | Regresi | Sidebar SDM (11 → 12 butir tingkat 1), Dashboard SDM, dan layar editor data pegawai tetap normal |

Catatan menjalankan: backend `:7184` saat ini dijalankan dari build scratch agen sebelumnya. Uji API dan browser
butuh build baru dan penyalaan ulang backend — minta izin pemilik lebih dulu.

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Mengisi data yang kurang (atasan, TMT, kontrak, roster) | Pekerjaan data oleh SDM/Kepala Ruangan; layar ini hanya menunjukkan dan menautkan |
| Layar kelola lokasi absensi | Belum ada controller/layar `MstAttendanceLocation`; butir panel tampil tanpa tautan. Bisa direncanakan terpisah |
| Pengecualian manual per butir (mis. Direktur tanpa atasan) | Butuh kolom/tabel baru; dampaknya 1–2 baris |
| Dokter dan pengguna eksternal | Aturan jadwal dan cuti berbeda; data gaji dokter sudah tercakup di Kelengkapan Data Payroll |
| 14 profil tenaga kerja tanpa data pegawai (`MstWorkforceProfile` tanpa `MstEmployee`) | Bukan pegawai aktif; perlu keputusan bersih-bersih data terpisah |
| Ekspor Excel | Tidak diminta; bisa ditambah kemudian |
| Kartu ringkasan di Dashboard SDM | Menyentuh layar dan test Dashboard; cukup lewat menu dulu |
| Pemeriksaan "TMT asli" otomatis | Sistem tidak bisa membedakan TMT benar dan salah (0 pegawai dengan TMT = tanggal input). Kartu "Masa kerja < 12 bulan" dipakai sebagai petunjuk |
| Kebijakan iuran BPJS | Layar kebijakan BPJS sudah dipensiunkan (PAY-FE-FIX-007) dan bukan syarat kelengkapan payroll |
| Pengiriman pengingat otomatis ke pegawai/atasan | Fitur notifikasi terpisah |

---

## 10. Hasil implementasi (10 Desember 2026)

Seluruh keputusan bagian 4 dikerjakan sesuai rekomendasi (Fase 1–3). Tidak ada migration dan tidak ada penulisan database;
seluruh POST pada uji browser dicegat.

### 10.1 Penyimpangan dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Lokasi utils | `src/utils/hr/workforce-data-readiness-utils.js` | `src/utils/hr/workforce-core/workforce-data-readiness-utils.js` | Mengikuti folder saudara (`workforce-payroll-data-utils.js`) |
| Tautan Lengkapi | Halaman tambah (`/workforce/{key}/create`) bila data belum ada, UUID di alamat | Selalu tab sub-data `/workforce/{key}` di layar Kelola Profil, dengan token rute privat pegawai | [PLAN-REPAIR-029](plan-repair/plan-repair-029-kesiapan-data-pegawai-tautan-lengkapi.md) M1: UUID dialihkan ke ringkasan profil; rute `/create` adalah editor lama tanpa gaya yang tidak dipakai menu mana pun |
| "Tampilkan data gaji" | Kotak centang | Pilihan di bar penyaring ("Data gaji disembunyikan / Tampilkan data gaji") | Seragam dengan penyaring lain di `DataFilter` |
| Butir Kontrak | Hijau / kuning ≤ 60 hari / merah | Ditambah kuning "Belum mulai" (kontrak berlaku nanti) dan merah "Berakhir" dengan tanggal akhir | Membedakan "belum ada" dari "sudah habis" untuk SDM |
| Butir Jadwal | Hijau / kuning < 14 hari / merah | Ditambah kuning "Belum mulai" bila roster terbit baru dimulai sesudah hari ini | Hari ini tanpa jadwal tetapi roster sudah disiapkan |
| Respons Buat Akun Login | Tidak dirinci | `InitialPassword` tidak dikirim balik (null); pesan menjelaskan format sandi awal | Sandi tidak perlu lewat jaringan; aturan sandi awal sama dengan pembuatan pegawai baru |
| Uji unit backend | Di proyek uji HR | Berkas `Tests/QuilvianSystemBackend.HumanResourceTests/WorkforceDataReadinessTests.cs`, dijalankan lewat csproj scratch (harness + berkas ini) | Proyek uji HR penuh tidak terkompilasi utuh di mesin ini (jebakan lama) |
| Server uji | Backend :7184 dinyalakan ulang dengan izin | Backend :7184 dari `%TEMP%\qbe-kdp-1210a` (izin pemilik); frontend :3000 didapati mati lalu dinyalakan agen (`npm run dev`) | Uji browser butuh kedua server |

### 10.2 Hasil pengujian

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend cepat (OutDir scratch) | 0 error (1 mnt 18 dtk) |
| Uji unit backend `WorkforceDataReadinessTests` | **11/11 PASS** (per butir, daftar/penyaring/halaman, ringkasan + pengaturan sekali isi, data gaji, 404) |
| ESLint berkas baru/berubah | 0 error, 0 peringatan |
| Pemeriksa CSS (5 view) | 0 temuan |
| Unit test FE baru `workforce-data-readiness` + sidebar `HR-13/HR-16` | 10/10 + 16/16 PASS |
| Unit test FE penuh vs HEAD | 6.355 test: 162 gagal sekarang vs 248 di HEAD; 88 yang gagal di HEAD kini lulus. 2 "calon regresi" bukan dari pekerjaan ini: keduanya `# SKIP` di salinan HEAD (membaca berkas backend) — `billing-single-payment-action` memeriksa kode billing yang sedang diubah sesi lain, `bpjs-feature-deactivation` mencari `EnableBpjsInPayroll` di `appsettings.json` yang tidak disentuh |
| `npm run build` | Lulus dua kali (71 dtk sebelum, 85 dtk sesudah perbaikan); rute `/hr/workforce-core/data-readiness` terdaftar |
| Uji browser `kdp-1210-01` (superadmin + pegawai biasa) | **9/9 PASS** sesudah perbaikan: termuat tanpa 5xx; angka ringkasan = SQL DB dev (54 aktif, 43 masa kerja < 12 bln, 41 tanpa atasan berwenang, 8 tanpa akun, 5 tanpa penempatan, 46 tanpa kontrak, 0 saldo cuti belum dibuka); penyaring Atasan; Lengkapi → tab Relasi Atasan; data gaji; Buat Akun Login (payload benar, 409 tampil di jendela); Buka Periode 2027 (pratinjau `isDryRun:true` lalu `false`); pegawai biasa tanpa menu dan ditolak |
| Uji tambahan | C01 tab Relasi Atasan aktif PASS; D01 detail di 390 px PASS |
| Ponsel 390 px (`diag-mobile`) | Lulus, tanpa elemen melebar |

Kondisi DB dev saat uji (bahan kerja SDM): 54 pegawai aktif, **2 lengkap / 52 belum lengkap**; pengaturan yang belum ada:
periode hak cuti 2027, kebijakan lembur, aturan STR/SIP per jabatan (dan, bila data gaji ditampilkan, kebijakan tarif PPh
serta periode payroll Desember 2026).

### 10.3 Masalah & perbaikan

| No | Masalah | Dokumen | Hasil uji ulang |
| --- | --- | --- | --- |
| M1 | Lengkapi mendarat di ringkasan profil, bukan bagian yang dimaksud | [PLAN-REPAIR-029](plan-repair/plan-repair-029-kesiapan-data-pegawai-tautan-lengkapi.md) | A04 (diperketat) + C01 PASS |
| M2 | Teks "Diperbarui" di Hero tidak terbaca | PLAN-REPAIR-029 | Terlihat di `A01.png` |
| M3 | Identitas di jendela detail terbungkus/terpusat sempit | PLAN-REPAIR-029 | Sebaris di `A04-detail.png`, D01 PASS |

Masalah lama (tidak diubah): editor data pegawai (`use-wfp-entity-editor.jsx:647-682`) mengalihkan alamat ber-UUID ke
`/{token}/workforce` sehingga sub-path apa pun hilang — dipakai bersama layar pegawai, dokter, dan pengguna eksternal.

