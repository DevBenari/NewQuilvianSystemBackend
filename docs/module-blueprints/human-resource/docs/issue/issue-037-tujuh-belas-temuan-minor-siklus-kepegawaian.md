# ISSUE-037 — 17 temuan minor dan ketidakselarasan kontrak lintas fase uji Siklus Kepegawaian

```yaml
issue_id: ISSUE-HRD-037
module_id: human-resource
submodule: null
layar: "Lintas Siklus Kepegawaian (Fase 1 Rekrutmen s.d. Fase 6 Pemberhentian & Clearance)"
sumber_laporan: "PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md bagian 10.4 butir 1–17 (11 Desember 2026)"
tanggal_issue: "2026-12-11"
status: SELESAI
keparahan_tertinggi: High
source_sha_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
source_sha_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
rencana_perbaikan: ../plan-repair/plan-repair-037-tujuh-belas-temuan-minor-siklus-kepegawaian.md
```

---

## 1. Ringkasan

Selama uji *create* berurutan Siklus Kepegawaian (40 langkah, Fase 1–6), tercatat **17 temuan minor** pada bagian 10.4 `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` yang tidak menghentikan uji alur utama, tetapi menurunkan keakuratan data, kepatuhan aturan, dan keterbacaan antarmuka bagi petugas rumah sakit. Hasil penelusuran source menunjukkan beberapa di antaranya sebenarnya berdampak tinggi (*High*) jika dibiarkan sampai go-live — terutama **banner Gembok Payroll yang tampil "TERBUKA" sebelum clearance selesai** akibat ketidakcocokan nama field DTO (`isLocked` vs `isFinalPayrollUnlocked`), **tanggal akhir PKWT meleset +1 hari**, **tanggal pensiun normal tergeser -1 hari karena konversi UTC**, **daftar PHK tanpa nama pegawai**, dan **Dokumen Administrasi menampilkan "Draf SK (belum bernomor)"** karena membaca nama field lama. Dua sub-butir sudah ditangani lintas-rencana (`PLAN-REPAIR-033` dan `PLAN-REPAIR-036`), sementara beberapa sub-butir menyangkut kebijakan bisnis/ketenagakerjaan yang membutuhkan keputusan pemilik terlebih dahulu.

---

## 2. Laporan asli

| No. laporan | Keluhan pelapor (bagian 10.4 `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md`) | Lampiran / rujukan |
| ---: | --- | --- |
| 1 | Opsi Permintaan Rekrutmen di form lowongan tidak menampilkan nomor JRQ. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:470` |
| 2 | Teks "skema rubrik backend tertunda" dan kode "(VR-REC-16 …)" tampil ke pengguna. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:471` |
| 3 | Tombol Setujui offer tampil untuk pembuatnya (server menolak 403); nama penyetuju tersimpan sebagai email; dua tahap persetujuan offer bisa oleh orang yang sama. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:472` |
| 4 | Toast "FitDenganCatatan" dan "Pendampingan klinis: NotAssigned" (nilai enum mentah). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:473` |
| 5 | Tanggal akhir PKWT kontrak +1 hari dibanding offer (`2027-12-11` vs `2027-12-10`). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:474` |
| 6 | Label butir preceptor template "Pegawai / Atasan Langsung"; template onboarding tidak bisa dihapus; "Nyatakan Mandiri" tampil untuk SDM padahal ditolak server. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:475` |
| 7 | `JobRequisitionService.cs:173` menghitung kursi terisi; Batal Bergabung hanya sebelum hadir (keputusan 10 planning pegawai otomatis tidak berlaku). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:476` |
| 8 | SK Penugasan Sementara (Plt) tanpa unit/jabatan tujuan tetap diterima dan "Diterapkan" tanpa perubahan apa pun. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:477` |
| 9 | Dokumen Administrasi: SK bernomor tampil "Draf SK (belum bernomor)", NIK "-", judul "Penempatan" — `administrative-documents-view.jsx:124` membaca `orderNumber`/`employeeCode`/`targetPositionTitle`, DTO mengirim `actionOrderNumber`/`profileCode`/`targetPositionName`. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:478` |
| 10 | Penempatan Organisasi tanpa kolom unit; penempatan yang diganti di hari yang sama tampil "11 Des 2026 – 10 Des 2026". | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:479` |
| 11 | Riwayat Kepegawaian menampilkan "TemporaryAssignment"/"ManagerChange" dan "Perubahan Status: Tidak tercatat"; Surat Tugas menampilkan status "Cancelled". | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:480` |
| 12 | Nomor Surat Keterangan …/00001 dan `SEP-202612-0004` terpakai oleh percobaan yang gagal sebelum perbaikan (nomor dinaikkan di luar transaksi). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:481` |
| 13 | Nomor resign/pemberhentian/clearance jalur resign berbentuk `RES-/SEP-/EXC-yyyyMMddHHmmss-<guid>`, berbeda dengan jalur pensiun/PHK (`SEP-202612-0003`). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:482` |
| 14 | Tanggal pensiun normal di form terisi `11 Mar 2026` padahal daftar calon `12 Mar 2026` (konversi `toISOString` UTC). | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:483` |
| 15 | Inisiasi PHK oleh akun tanpa izin (yudha) ditolak 403 tanpa pesan apa pun di modal; alasan "PHK Setelah SP 3" tidak memeriksa adanya SP 3. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:484` |
| 16 | Daftar PHK: kolom Pegawai/NIP "-" (API daftar pemisahan tidak mengirim nama); status persetujuan PHK tetap "Menunggu" walau pesangon disahkan dan clearance selesai; tombol Clearance di daftar PHK tidak memilih berkas yang diklik. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:485` |
| 17 | Banner "Gembok Payroll: TERBUKA – clearance selesai 100%" tampil sebelum clearance selesai; ada dua sistem clearance (matriks PHK dan Exit Clearance Karyawan) dengan aturan berbeda. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md:486` |

---

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | ---: | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-037-01` | 1 | Dropdown Permintaan Rekrutmen di form lowongan tidak menampilkan nomor JRQ | `BUG` | Frontend | Low | `SUDAH-VERIFIKASI` | `FIX-HRD-037-01` |
| `ISS-HRD-037-02` | 2 | Teks teknis internal (`BLOCKED_SCHEMA_AND_POLICY_GATE`, `VR-REC-16`, "skema rubrik backend tertunda") tampil ke pengguna | `RULE_VIOLATION` | Frontend + Backend | Low | `SUDAH-VERIFIKASI` | `FIX-HRD-037-02` |
| `ISS-HRD-037-03` | 3 | Offer: tombol Setujui tampil untuk pembuat, nama penyetuju tersimpan email, dua tahap bisa oleh orang sama | `BUG` + `PERLU_KONFIRMASI` | Backend + Frontend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-03` |
| `ISS-HRD-037-04` | 4 | Nilai enum mentah `FitDenganCatatan` dan `NotAssigned` tampil ke pengguna | `RULE_VIOLATION` | Frontend | Low | `SUDAH-VERIFIKASI` | `FIX-HRD-037-04` |
| `ISS-HRD-037-05` | 5 | Tanggal akhir PKWT otomatis di kontrak kelebihan +1 hari dibanding offer | `BUG` | Backend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-037-05` |
| `ISS-HRD-037-06` | 6 | Label dialog preceptor template salah & template onboarding tidak bisa dihapus *(sub-butir Nyatakan Mandiri ditutup `PLAN-REPAIR-036`)* | `BUG` + `PERLU_KONFIRMASI` | Frontend + Backend | Low | `SUDAH-VERIFIKASI` | `FIX-HRD-037-06` |
| `ISS-HRD-037-07` | 7 | Hitung kursi eksternal requisition ikut menghitung kursi sudah terisi; aturan Batal Bergabung pasca-hadir | `BUG` + `PERLU_KONFIRMASI` | Backend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-07` |
| `ISS-HRD-037-08` | 8 | SK Penugasan Sementara (Plt) tanpa target unit/departemen/jabatan tetap bisa disahkan tanpa efek apa pun | `BUG` | Backend + Frontend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-08` |
| `ISS-HRD-037-09` | 9 | Dokumen Administrasi salah baca field DTO SK sehingga tampil "Draf SK (belum bernomor)", NIK "-", judul "Penempatan" | `CONTRACT_MISMATCH` | Frontend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-09` |
| `ISS-HRD-037-10` | 10 | Daftar Penempatan Organisasi tidak menampilkan kolom Unit Kerja *(sub-butir rentang tanggal terbalik ditutup `PLAN-REPAIR-033`)* | `BUG` | Frontend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-10` |
| `ISS-HRD-037-11` | 11 | Label enum mentah `TemporaryAssignment`/`ManagerChange` & teks "Perubahan Status: Tidak tercatat" di Riwayat Kepegawaian; `Cancelled` di Surat Tugas | `RULE_VIOLATION` | Frontend | Low | `SUDAH-VERIFIKASI` | `FIX-HRD-037-11` |
| `ISS-HRD-037-12` | 12 | Alokasi nomor Surat Keterangan dan PHK naik di luar transaksi sehingga percobaan gagal memakan nomor urut | `BUG` | Backend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-12` |
| `ISS-HRD-037-13` | 13 | Format nomor jalur Resign (`RES-/SEP-/EXC-yyyyMMddHHmmss-<guid>`) tidak seragam dengan jalur Pensiun/PHK (`SEP-yyyyMM-NNNN`) | `RULE_VIOLATION` (`QBE-CODE-003`) | Backend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-13` |
| `ISS-HRD-037-14` | 14 | Tanggal pensiun normal di form mundur -1 hari karena `toISOString().slice(0, 10)` di zona WIB (UTC+7) | `BUG` | Frontend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-037-14` |
| `ISS-HRD-037-15` | 15 | Galat 403 inisiasi PHK tidak terlihat di dalam modal; alasan "PHK Setelah SP 3" belum memvalidasi riwayat SP 3 | `BUG` + `PERLU_KONFIRMASI` | Frontend + Backend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-037-15` |
| `ISS-HRD-037-16` | 16 | Daftar PHK tanpa nama/NIP pegawai, status persetujuan tetap "Menunggu", dan tombol Clearance tidak membaca `?separationId=` | `CONTRACT_MISMATCH` + `BUG` | Backend + Frontend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-037-16` |
| `ISS-HRD-037-17` | 17 | Banner Gembok Payroll tampil "TERBUKA" sebelum clearance selesai (`isLocked` vs `isFinalPayrollUnlocked`); dua sistem clearance berbeda | `CONTRACT_MISMATCH` + `DESIGN_CHANGE` | Frontend + Backend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-037-17` |

---

## 4. Rincian per temuan

### Kelompok 1 — Rekrutmen & Seleksi (Butir 1–4)

#### ISS-HRD-037-01 — Dropdown Permintaan Rekrutmen di form lowongan tidak menampilkan nomor JRQ

| | |
| --- | --- |
| **No. laporan** | 1 |
| **Jenis / Area / Keparahan** | `BUG` · Frontend · Low |
| **Status bukti** | `SUDAH-VERIFIKASI` (`src/lib/constants/hr/recruitment/recruitment-constants.js:285-292`, `src/components/view/hr/recruitment/vacancy-form-view.jsx:194-200`) |
| **Perbaikan** | `FIX-HRD-037-01` |

**Apa yang terjadi.** Saat petugas HR memilih Permintaan Rekrutmen di form buat lowongan, pilihan hanya menampilkan nama jabatan (mis. "Perawat IGD") tanpa nomor `JRQ-000002`, sehingga sulit membedakan dua permintaan jabatan yang sama.

**Kenapa terjadi.** `REQUISITION_SELECT_RESOURCE` (`recruitment-constants.js:288-289`) memisahkan `labelKeys: ["positionName"]` dan `codeKeys: ["requisitionNumber"]`, sedangkan komponen `HrResourceField` / mapper opsi hanya memformat `labelKeys` (atau tidak menggabungkan `codeKeys` ke label pilihan yang ditampilkan).

**Dampak nyata.** Jika ada dua permintaan rekrutmen untuk jabatan "Perawat IGD" dari dua gelombang berbeda, petugas bisa salah menautkan lowongan ke permintaan lama.

**Rekomendasi.** Format label opsi pada `REQUISITION_SELECT_RESOURCE` agar selalu menampilkan `JRQ-000002 — Perawat IGD (IGD)`.

---

#### ISS-HRD-037-02 — Teks teknis internal (`BLOCKED_SCHEMA_AND_POLICY_GATE`, `VR-REC-16`, "skema rubrik backend tertunda") tampil ke pengguna

| | |
| --- | --- |
| **No. laporan** | 2 |
| **Jenis / Area / Keparahan** | `RULE_VIOLATION` · Frontend + Backend · Low |
| **Status bukti** | `SUDAH-VERIFIKASI` (`evaluation-rubrics-view.jsx:67-68`, `mcu-detail-view.jsx:158`, `vacancy-requirements-view.jsx:85`, `JobOfferApprovalService.cs:108, 203`) |
| **Perbaikan** | `FIX-HRD-037-02` |

**Apa yang terjadi.** Pengguna rumah sakit melihat jargon developer seperti `BLOCKED_SCHEMA_AND_POLICY_GATE`, *"skema tabel rubrik EF Core"*, dan kode aturan internal `(VR-REC-16: Self-Approval Forbidden)` langsung di layar dan pesan error.

**Kenapa terjadi.** Banner pratinjau di 3 view rekrutmen dan pesan error validasi di service rekrutmen ditulis menggunakan catatan internal rekayasa alih-alih bahasa operasional rumah sakit.

**Dampak nyata.** Staf SDM bingung dan mengira sistem rusak/belum jadi saat melihat pesan `BLOCKED_SCHEMA_AND_POLICY_GATE`.

**Rekomendasi.** Ganti seluruh teks teknis di banner UI dan pesan error menjadi kalimat Bahasa Indonesia yang jelas bagi staf RS (mis. *"Pembuat draf surat penawaran kerja tidak dapat menyetujui penawarannya sendiri. Silakan minta pejabat penyetuju lain."*) sambil menyimpan kode aturan di komentar kode atau log server saja.

---

#### ISS-HRD-037-03 — Offer: tombol Setujui tampil untuk pembuat, nama penyetuju tersimpan email, dan 2 tahap bisa oleh orang sama

| | |
| --- | --- |
| **No. laporan** | 3 |
| **Jenis / Area / Keparahan** | `BUG` + `PERLU_KONFIRMASI` · Backend + Frontend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`job-offer-detail-view.jsx:132-135`, `JobOfferApprovalService.cs:79, 105-135, 174, 224`) |
| **Perbaikan** | `FIX-HRD-037-03` |

**Apa yang terjadi.** (a) Staf SDM yang membuat draf penawaran kerja masih melihat tombol **Setujui** lalu ditolak `403` saat diklik; (b) di tabel riwayat persetujuan, kolom *Penyetuju* menampilkan alamat email (`hartini@...`) bukan nama lengkap; (c) satu orang penyetuju dapat menekan **Setujui** dua kali berturut-turut untuk menyelesaikan Tahap 1 dan Tahap 2 sekaligus.

**Kenapa terjadi.**
- `job-offer-detail-view.jsx:132` hanya mengecek `canApprove && hasPendingStep` tanpa memeriksa apakah pengguna login sama dengan `detail.createBy` (atau flag `canCurrentUserApprove` dari backend).
- `JobOfferApprovalService.cs:79, 130` mengisi `currentStep.ApproverName = user.Identity?.Name ?? "Approver"`, padahal `User.Identity.Name` berisi `UserName`/email login, bukan `FullName` / `MstWorkforceProfile.DisplayName`.
- `JobOfferApprovalService.cs:105` hanya memeriksa `offer.CreateBy == userId`, tidak memeriksa apakah `userId` sudah menyetujui tahap sebelumnya (`offer.Approvals.Any(a => a.Decision == Approved && a.ApproverUserId == userId)`).

**Rekomendasi.** (a) Kembalikan nama lengkap penyetuju dari `MstWorkforceProfile.DisplayName` / `ApplicationUser.FullName`; (b) sembunyikan tombol Setujui/Tolak bagi pembuat draf dan tampilkan info *pembuat tidak dapat menyetujui penawarannya sendiri*; (c) konfirmasi keputusan **`K-037-01`** apakah Tahap 1 & Tahap 2 penawaran kerja wajib disetujui 2 orang berbeda (rekomendasi: Ya, wajib 2 orang berbeda).

---

#### ISS-HRD-037-04 — Nilai enum mentah `FitDenganCatatan` dan `NotAssigned` tampil di layar

| | |
| --- | --- |
| **No. laporan** | 4 |
| **Jenis / Area / Keparahan** | `RULE_VIOLATION` · Frontend · Low |
| **Status bukti** | `SUDAH-VERIFIKASI` (`mcu-detail-view.jsx:158` dan `clinical-preceptorship` / `onboarding-case-detail-view` status label fallback) |
| **Perbaikan** | `FIX-HRD-037-04` |

**Apa yang terjadi.** Di layar MCU dan Onboarding/Preceptorship, muncul nilai mentah `FitDenganCatatan` dan `Pendampingan klinis: NotAssigned` alih-alih label Bahasa Indonesia *"Laik dengan Catatan"* dan *"Belum Ditentukan"*.

**Kenapa terjadi.** Teks statis di `mcu-detail-view.jsx:158` menulis literal `FitDenganCatatan`, dan pemetaan enum `PRECEPTORSHIP_STATUS` belum mencakup kunci string `"NotAssigned"` (hanya angka `0` atau sebaliknya) saat respons API mengirim nama enum string.

**Rekomendasi.** Lengkapi peta label Indonesia yang menerima baik kode angka maupun string enum (`0` / `"NotAssigned"` → `"Belum Ditentukan"`, `"FitWithRestrictions"` / `"FitDenganCatatan"` → `"Laik dengan Catatan"`), dan rapikan teks di `mcu-detail-view.jsx:158`.

---

### Kelompok 2 — Onboarding & Kontrak (Butir 5–7)

#### ISS-HRD-037-05 — Tanggal akhir PKWT di kontrak meleset +1 hari dibanding penawaran kerja

| | |
| --- | --- |
| **No. laporan** | 5 |
| **Jenis / Area / Keparahan** | `BUG` · Backend · High |
| **Status bukti** | `SUDAH-VERIFIKASI` (`HrdEmploymentContractService.cs:101, 110` vs `JobOfferDtos.cs:98` & `HrdFixedTermPolicyService.cs:230-234`) |
| **Perbaikan** | `FIX-HRD-037-05` |

**Apa yang terjadi.** Penawaran kerja (offer) PKWT 12 bulan mulai `11 Desember 2026` berakhir pada `10 Desember 2027` (tepat 12 bulan), tetapi saat kontrak otomatis terbentuk dari handoff, tanggal berakhirnya tercatat `11 Desember 2027` (+1 hari).

**Kenapa terjadi.** `HrdEmploymentContractService.cs:101` menulis `endDate = startDate.AddMonths(offer.ContractDurationMonths.Value);` (dan baris 110 `probationEndDate = startDate.AddMonths(...)`) **tanpa `.AddDays(-1)`**, padahal `JobOfferDtos.cs:98`, `HrdProbationService.cs:85`, dan `HrdFixedTermPolicyService.cs:230-234` (`AUD-08-05`) semuanya memakai konvensi inklusif `.AddMonths(m).AddDays(-1)`.

**Dampak nyata.** Menurut komentar `HrdFixedTermPolicyService.cs:232`, kelebihan +1 hari membuat kontrak 12 bulan dihitung bergulir ke **13 bulan** saat pengecekan batas akumulasi PKWT 5 tahun (60 bulan) berdasarkan PP 35/2021!

**Rekomendasi.** Tambahkan `.AddDays(-1)` pada `HrdEmploymentContractService.cs:101` dan `110` agar selaras dengan `JobOfferDtos.cs:98` dan `HrdFixedTermPolicyService.cs:234`.

---

#### ISS-HRD-037-06 — Label butir preceptor template salah & template onboarding tidak bisa dihapus

| | |
| --- | --- |
| **No. laporan** | 6 *(bagian "Nyatakan Mandiri tampil untuk SDM" sudah ditutup oleh `ISSUE-HRD-036` / `FIX-HRD-036-02`)* |
| **Jenis / Area / Keparahan** | `BUG` + `PERLU_KONFIRMASI` · Frontend + Backend · Low |
| **Status bukti** | `SUDAH-VERIFIKASI` (`onboarding-wizard-dialogs.jsx:184`; tidak ada `[HttpDelete]` pada `HrdOnboardingTemplateController`) |
| **Perbaikan** | `FIX-HRD-037-06` |

**Apa yang terjadi.** (a) Saat menyelesaikan butir template "Penunjukan preceptor", dialog memilih pegawai menampilkan label `"Pegawai / Atasan Langsung"` (bukan `"Tenaga Kesehatan Preceptor"`); (b) di Master Template Onboarding, template yang salah buat/uji hanya bisa dinonaktifkan, tidak bisa dihapus (*soft-delete*).

**Kenapa terjadi.** (a) `onboarding-wizard-dialogs.jsx:184` hanya memeriksa `item.systemItemCode === "PRECEPTOR_ASSIGNED"`, padahal butir buatan template tidak punya `systemItemCode`; (b) controller template onboarding memang belum menyediakan endpoint `DELETE /{id}` bagi template yang belum pernah dipakai kasus onboarding.

**Rekomendasi.** (a) Cek juga `item.itemCode`/`item.title` (atau enum `PickerRole`) untuk menampilkan label `"Tenaga Kesehatan Preceptor"`; (b) konfirmasi **`K-037-02`** apakah template onboarding yang **belum pernah dipakai satu pun kasus onboarding** boleh di-*soft-delete* lewat `DELETE /{id}` (rekomendasi: Ya, boleh hapus lunak hanya jika belum pernah dipakai kasus, sedangkan yang sudah dipakai cukup dinonaktifkan).

---

#### ISS-HRD-037-07 — Hitung kursi eksternal requisition ikut menghitung kursi terisi & aturan Batal Bergabung pasca-hadir

| | |
| --- | --- |
| **No. laporan** | 7 |
| **Jenis / Area / Keparahan** | `BUG` + `PERLU_KONFIRMASI` · Backend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`JobRequisitionService.cs:173-185`, `HrdOnboardingCaseService.cs:1604-1660`) |
| **Perbaikan** | `FIX-HRD-037-07` |

**Apa yang terjadi.** (a) Saat membuat `JobRequisition`, perhitungan kuota kursi eksternal pada `JobRequisitionService.cs:173` menghitung seluruh kursi eksternal tanpa mengecualikan kursi yang sudah terisi (`Filled`/terpenuhi secara langsung di luar requisition sebelumnya); (b) aksi **Batal Bergabung** (`CancelJoinAsync`) hanya diizinkan sebelum pegawai dicatat hadir hari pertama, sehingga jika kandidat sudah hadir hari pertama tetapi batal sebelum kontrak ditandatangani (selaras Keputusan 10 `PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING.md`), petugas harus membatalkan kehadiran lebih dulu (`RevertFirstDayAttendance`) baru bisa membatalkan bergabung.

**Kenapa terjadi.** (a) `JobRequisitionService.cs:173` hanya memfilter `!s.IsDelete && s.FulfilmentSource == HeadcountFulfilmentSource.External` tanpa menyaring status kursi yang masih terbuka; (b) `CancelJoinAsync` dirancang dengan guard ketat sebelum `FirstDayAttended`.

**Rekomendasi.** (a) Saring kursi terbuka pada `JobRequisitionService.cs:173` agar kursi yang sudah terisi/dibatalkan tidak ikut dihitung sebagai kuota baru; (b) konfirmasi **`K-037-03`**: apakah Batal Bergabung tetap mensyaratkan "Batalkan Hadir Hari Pertama" dulu (2 langkah eksplisit agar aman dari salah klik), atau boleh langsung dari status `Arrived` selama kontrak belum sah.

---

### Kelompok 3 — Penempatan, Mutasi & Administrasi Kepegawaian (Butir 8–12)

#### ISS-HRD-037-08 — SK Penugasan Sementara (Plt) tanpa unit/jabatan tujuan tetap diterima dan "Diterapkan" tanpa efek

| | |
| --- | --- |
| **No. laporan** | 8 |
| **Jenis / Area / Keparahan** | `BUG` · Backend + Frontend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`HrdPersonnelActionOrderService.cs:31-52, 219-233, 973-1020`) |
| **Perbaikan** | `FIX-HRD-037-08` |

**Apa yang terjadi.** Petugas membuat SK **Penugasan Sementara (Plt)** tanpa mengisi unit tujuan, departemen tujuan, maupun jabatan tujuan. Sistem meloloskan penyimpanan dan pengesahan hingga status **Diterapkan**, tetapi tidak ada satu pun perubahan penempatan yang terjadi (SK kosong).

**Kenapa terjadi.** `HrdPersonnelActionOrderService.cs` hanya memiliki validasi bentuk khusus untuk `ManagerChange` (`ValidateManagerChangeShape`, baris 35), dan tidak memvalidasi minimal satu target perubahan untuk kategori `Mutation`, `Rotation`, `Promotion`, `Demotion`, dan `TemporaryAssignment`.

**Dampak nyata.** Di rumah sakit, SK Plt yang sah tapi kosong menimbulkan catatan sejarah kepegawaian palsu tanpa mengubah jabatan/unit Plt.

**Rekomendasi.** Tambahkan validasi di backend (`HrdPersonnelActionOrderService.cs`) dan cerminkan di form SK frontend: kategori `Mutation`/`Rotation`/`Promotion`/`Demotion`/`TemporaryAssignment` wajib mengisi minimal satu target perubahan (`TargetOrganizationUnitId`, `TargetDepartmentId`, atau `TargetPositionId`) sesuai jenis SK-nya.

---

#### ISS-HRD-037-09 — Dokumen Administrasi salah baca field DTO SK

| | |
| --- | --- |
| **No. laporan** | 9 |
| **Jenis / Area / Keparahan** | `CONTRACT_MISMATCH` · Frontend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`src/components/view/hr/workforce-core/administrative-documents-view.jsx:124-128`) |
| **Perbaikan** | `FIX-HRD-037-09` |

**Apa yang terjadi.** Di layar **Dokumen Administrasi**, seluruh SK yang sudah sah dan bernomor resmi (`SK-RSMMC-20261211-0001`) justru tampil sebagai **"Draf SK (belum bernomor)"**, kolom NIK berisi `"-"`, dan judul selalu tertulis `"SK Mutasi: Penempatan"`.

**Kenapa terjadi.** `administrative-documents-view.jsx:124-128` membaca `sk.orderNumber`, `sk.employeeCode`, dan `sk.targetPositionTitle`, sedangkan DTO backend `PersonnelActionOrderListResponse` mengirim `actionOrderNumber`, `profileCode`, dan `targetPositionName` (plus `targetOrganizationUnitName`).

**Rekomendasi.** Cocokkan pemetaan di `administrative-documents-view.jsx:124-128` menjadi `sk.actionOrderNumber || sk.orderNumber`, `sk.profileCode || sk.employeeCode`, dan `sk.targetPositionName || sk.targetOrganizationUnitName || "Penempatan"`.

---

#### ISS-HRD-037-10 — Daftar Penempatan Organisasi tidak menampilkan kolom Unit Kerja

| | |
| --- | --- |
| **No. laporan** | 10 *(sub-butir rentang tanggal "11 Des 2026 – 10 Des 2026" sudah ditutup oleh `ISSUE-HRD-033-T1` / `FIX-HRD-033-02`)* |
| **Jenis / Area / Keparahan** | `BUG` · Frontend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`src/components/view/hr/workforce-core/organization-assignments-view.jsx:75-110`) |
| **Perbaikan** | `FIX-HRD-037-10` |

**Apa yang terjadi.** Di layar **Penempatan Organisasi**, tabel hanya menampilkan kolom *Departemen* dan *Jabatan*, tanpa kolom *Unit Kerja / Ruangan* (`organizationUnitName`). Akibatnya perpindahan pegawai dalam departemen yang sama (mis. IGD → Instalasi Rawat Inap di bawah Departemen Keperawatan) tampak identik di tabel.

**Kenapa terjadi.** Definisi `columns` pada `organization-assignments-view.jsx:75-110` tidak menyertakan kolom `organizationUnitName` (padahal DTO backend sudah mengirimkannya — verifikasi nama field saat implementasi).

**Rekomendasi.** Tambahkan kolom **Unit Kerja** (`row.organizationUnitName || "-"`) tepat setelah kolom Departemen pada `organization-assignments-view.jsx`.

---

#### ISS-HRD-037-11 — Label enum Inggris mentah di Riwayat Kepegawaian & Surat Tugas

| | |
| --- | --- |
| **No. laporan** | 11 |
| **Jenis / Area / Keparahan** | `RULE_VIOLATION` · Frontend · Low |
| **Status bukti** | `SUDAH-VERIFIKASI` (`employment-histories-view.jsx:10-28, 75-90`, `official-duties-view.jsx:78-90, 366, 848`) |
| **Perbaikan** | `FIX-HRD-037-11` |

**Apa yang terjadi.** (a) Riwayat Kepegawaian menampilkan `"TemporaryAssignment"` dan `"ManagerChange"` dalam bahasa Inggris serta kolom *Perubahan Status* berisi `"Tidak tercatat"` untuk peristiwa mutasi/rotasi/promosi (yang memang tidak mengubah status kepegawaian); (b) Surat Tugas menampilkan badge `"Cancelled"` dalam bahasa Inggris.

**Kenapa terjadi.** `HISTORY_TYPE_LABELS` dan `HISTORY_TYPE_OPTIONS` di `employment-histories-view.jsx:10-28` belum memasukkan `TemporaryAssignment` (*Penugasan Sementara (Plt)*) dan `ManagerChange` (*Perubahan Atasan Langsung*); baris 85 menulis `"Tidak tercatat"` alih-alih `"-"` bila tidak ada perubahan status; `STATUS_MAP` di `official-duties-view.jsx:78` belum memetakan `Cancelled` → `"Dibatalkan"`.

**Rekomendasi.** Lengkapi kedua peta label Bahasa Indonesia tersebut dan ganti teks `"Tidak tercatat"` pada kolom yang memang tidak relevan menjadi `"-"` (*Tidak ada perubahan*).

---

#### ISS-HRD-037-12 — Alokasi nomor Surat Keterangan dan PHK naik di luar transaksi saat simpan gagal

| | |
| --- | --- |
| **No. laporan** | 12 |
| **Jenis / Area / Keparahan** | `BUG` · Backend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`EmployeeDocumentIssuanceService.cs:360-430`, `EmployeeSeparationService.cs:67-121`) |
| **Perbaikan** | `FIX-HRD-037-12` |

**Apa yang terjadi.** Ketika penyimpanan database gagal (seperti galat 500 sebelum `PLAN-REPAIR-032`), nomor resmi surat (`SK-AKTIF/.../00001`) dan nomor pemisahan (`SEP-202612-0004`) telanjur naik dan terbuang sehingga deret nomor surat dinas rumah sakit melompat.

**Kenapa terjadi.** Pemanggilan alokasi nomor dijalankan *sebelum* validasi akhir / penyimpanan entitas dalam satu transaksi yang sama, dan `NumberSeriesAllocator` melakukan `SaveChanges` mandiri jika tidak ada transaksi aktif pada `DbContext`.

**Rekomendasi.** Bungkus validasi, alokasi nomor (sebagai langkah paling akhir sebelum simpan), dan `SaveChangesAsync` di dalam satu transaksi database (`BeginTransactionAsync`) pada `EmployeeDocumentIssuanceService.FinalAuthorizeAndIssueAsync` dan `EmployeeSeparationService.InitiateSeparationAsync` sehingga kegagalan penyimpanan otomatis melakukan rollback nomor urut.

---

### Kelompok 4 — Pemberhentian, Pensiun & Exit Clearance (Butir 13–17)

#### ISS-HRD-037-13 — Format nomor jalur Resign memakai timestamp + GUID, tidak seragam dengan Pensiun/PHK

| | |
| --- | --- |
| **No. laporan** | 13 |
| **Jenis / Area / Keparahan** | `RULE_VIOLATION` (`QBE-CODE-003`) · Backend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`ResignationLifecycleHandoffService.cs:66, 131, 187, 392, 423, 472-476` vs `RetirementService.cs:548` & `EmployeeSeparationService.cs:67`) |
| **Perbaikan** | `FIX-HRD-037-13` |

**Apa yang terjadi.** Nomor berkas pengunduran diri, pemisahan, dan clearance dari jalur resign tampil acak dan panjang seperti `SEP-20261211101119-a8f3...`, sedangkan jalur pensiun dan PHK memakai format rapi `SEP-202612-0003` dan `EXC-202612-0001`.

**Kenapa terjadi.** `ResignationLifecycleHandoffService.cs:472-476` (dan `ResignationService`) masih menggunakan helper lokal `$"{prefix}-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"` alih-alih `NumberSeriesAllocator` (`QBE-CODE-003`).

**Rekomendasi.** Ganti helper `GenerateNumber` di `ResignationService` dan `ResignationLifecycleHandoffService` agar menggunakan `NumberSeriesAllocator` dengan seri `RES-yyyyMM-NNNN`, `SEP-yyyyMM-NNNN` (berbagi seri `HRD_ER_SEPARATION` / `SEP`), `OFB-yyyyMM-NNNN`, dan `EXC-yyyyMM-NNNN` (berbagi seri `HRD_LC_EXIT_CLEARANCE` / `EXC`).

---

#### ISS-HRD-037-14 — Tanggal pensiun normal di form mundur -1 hari karena `toISOString()` UTC

| | |
| --- | --- |
| **No. laporan** | 14 |
| **Jenis / Area / Keparahan** | `BUG` · Frontend · High |
| **Status bukti** | `SUDAH-VERIFIKASI` (`src/components/view/hr/separation/retirement-list-view.jsx:237-244`) |
| **Perbaikan** | `FIX-HRD-037-14` |

**Apa yang terjadi.** Pada daftar calon pensiun tertulis tanggal pensiun normal `12 Maret 2026`, tetapi ketika petugas menekan tombol proses untuk membuka form, isian tanggal otomatis terisi `11 Maret 2026` (mundur 1 hari).

**Kenapa terjadi.** `retirement-list-view.jsx:238` menulis `new Date(emp.projectedRetirementDate).toISOString().slice(0, 10)`. Di browser zona WIB (`UTC+7`), tanggal tengah malam lokal atau string tanggal yang diparsing lokal saat dikonversi ke UTC lewat `.toISOString()` bergeser mundur 7 jam ke hari sebelumnya.

**Dampak nyata.** SK Pensiun dan tanggal akhir kerja pegawai bisa meleset 1 hari dari tanggal ulang tahun pensiun resmi di peraturan perusahaan.

**Rekomendasi.** Ambil langsung bagian `YYYY-MM-DD` jika input sudah berawalan ISO date (`String(val).slice(0, 10)` jika cocok `/^\d{4}-\d{2}-\d{2}/`), atau gunakan helper tanggal lokal (`toDateInputValue`) yang memakai `getFullYear()/getMonth()/getDate()`, bukan `toISOString()`.

---

#### ISS-HRD-037-15 — Galat 403 inisiasi PHK tak terlihat di modal & alasan "PHK Setelah SP 3" belum cek adanya SP 3

| | |
| --- | --- |
| **No. laporan** | 15 |
| **Jenis / Area / Keparahan** | `BUG` + `PERLU_KONFIRMASI` · Frontend + Backend · Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` (`termination-list-view.jsx:149-181, 401-403, 477-545`, `EmployeeSeparationService.cs:56-64`) |
| **Perbaikan** | `FIX-HRD-037-15` |

**Apa yang terjadi.** (a) Akun tanpa izin inisiasi PHK (mis. `yudha`) masih melihat tombol `+ Ajukan Pemberhentian`; ketika menekan simpan, server menolak `403`, tetapi tidak ada pesan galat yang terlihat di dalam modal; (b) memilih alasan **"PHK Setelah SP 3"** tetap diterima meski pegawai tidak memiliki catatan SP 3 aktif di modul Disiplin.

**Kenapa terjadi.**
- `termination-list-view.jsx:401` tidak memeriksa izin `EmployeeSeparation:Initiate` (sehingga tombol selalu tampil), dan `handleCreateSubmit` (`line 176`) hanya memanggil `pushToast("error", msg)` sementara `ConfirmModal` terbuka menutupi layar tanpa `<InformationAlert>` di dalam modal (serta respons `403` dari middleware `[AccessPermission]` sering berupa body kosong sehingga pesan tidak informatif).
- `EmployeeSeparationService.cs:56-64` hanya memvalidasi 30 hari notice untuk `VoluntaryResign`, belum memeriksa keberadaan SP 3 aktif untuk alasan PHK pasca-SP 3.

**Rekomendasi.** (a) Periksa izin untuk tombol `+ Ajukan Pemberhentian`, tampilkan `<InformationAlert variant="danger">` di dalam modal saat gagal, dan terjemahkan HTTP `403` menjadi pesan *"Anda tidak memiliki hak akses untuk mengajukan PHK"*; (b) konfirmasi **`K-037-04`** apakah alasan "PHK Setelah SP 3" wajib memblokir jika tidak ada SP 3 aktif di sistem (hard-block) atau cukup peringatan (soft-warning, mis. untuk kasus migrasi data lama yang SP 3-nya masih kertas).

---

#### ISS-HRD-037-16 — Daftar PHK tanpa nama/NIP pegawai, status persetujuan tetap "Menunggu", dan tombol Clearance salah pilih berkas

| | |
| --- | --- |
| **No. laporan** | 16 |
| **Jenis / Area / Keparahan** | `CONTRACT_MISMATCH` + `BUG` · Backend + Frontend · High |
| **Status bukti** | `SUDAH-VERIFIKASI` (`EmployeeSeparationService.cs:143-185`, `termination-list-view.jsx:301, 331-336, 380`, `exit-clearance-matrix-view.jsx:57, 109-111`) |
| **Perbaikan** | `FIX-HRD-037-16` |

**Apa yang terjadi.** Di layar **Pemberhentian Kerja (PHK)**: (a) seluruh baris di kolom Pegawai / NIP tertulis `"-"`; (b) kolom Status Persetujuan tetap `"Menunggu"` meskipun pesangon sudah disahkan keuangan dan exit clearance sudah selesai 100%; (c) menekan tombol **Clearance** pada baris tertentu berpindah ke halaman Exit Clearance tetapi selalu memilih berkas pertama, bukan berkas yang diklik.

**Kenapa terjadi.**
- `EmployeeSeparationService.cs:143-185` (`GetSeparationsAsync` & `MapToDto`) tidak melakukan join ke `MstEmployee` / `MstWorkforceProfile` dan `SeparationResponseDto` tidak mengisi `EmployeeName` maupun `EmployeeNumber`.
- `EmployeeSeparationService.cs:86` mengeset `ApprovalStatus = "Pending"` saat inisiasi dan tidak ada handler pada pengesahan pesangon/finalisasi clearance yang memperbarui `ApprovalStatus` (mis. menjadi `"Approved"` / `"Completed"`).
- `termination-list-view.jsx:380` mengarahkan ke `/hr/separation/exit-clearance?separationId=${row.separationId}`, tetapi `exit-clearance-matrix-view.jsx:57, 109-111` tidak pernah memanggil `useSearchParams()` untuk membaca `separationId` dari URL.

**Rekomendasi.** (a) Lengkapi `SeparationResponseDto` dan `GetSeparationsAsync` dengan `EmployeeName` dan `EmployeeNumber` (dari `MstEmployee` / `MstWorkforceProfile`); (b) perbarui `ApprovalStatus` saat otorisasi pesangon/finalisasi clearance sesuai siklus hidup pemisahan; (c) baca `searchParams.get("separationId")` pada `exit-clearance-matrix-view.jsx` untuk langsung memilih berkas yang diklik.

---

#### ISS-HRD-037-17 — Banner Gembok Payroll tampil "TERBUKA" sebelum clearance selesai & dua sistem clearance berbeda

| | |
| --- | --- |
| **No. laporan** | 17 |
| **Jenis / Area / Keparahan** | `CONTRACT_MISMATCH` + `DESIGN_CHANGE` · Frontend + Backend · High |
| **Status bukti** | `SUDAH-VERIFIKASI` (`EmployeeRelationDtos.cs:493-501`, `exit-clearance-matrix-view.jsx:139-143, 508-517`, `ExitClearanceService` di `EmployeeRelationManagement` vs `LifecycleManagement`) |
| **Perbaikan** | `FIX-HRD-037-17` |

**Apa yang terjadi.** (a) Ketika berkas Exit Clearance PHK baru dibuka dan belum satu pun dari 5 bagian menandatangani, layar sudah menampilkan banner hijau: **"Status Gembok Payroll: TERBUKA — Berkas clearance selesai 100%, hak akhir dapat diproses"**; (b) terdapat dua mekanisme clearance terpisah — **Matriks 5 Unit Kerja (`HrdExitClearanceProcess`)** untuk jalur PHK dan **Exit Clearance Karyawan (`TrxExitClearance`)** untuk jalur Resign & Pensiun — dengan daftar bagian dan aturan penandatanganan yang berbeda.

**Kenapa terjadi.**
- **Sebab langsung bug banner (kritis!):** Backend `PayrollLockStatusResponseDto` (`EmployeeRelationDtos.cs:496`) mengirim properti **`isFinalPayrollUnlocked`** (`false` saat terkunci, `true` saat terbuka) beserta `message` resmi dari server. Namun frontend `exit-clearance-matrix-view.jsx:511-515` memeriksa **`lockStatus.isLocked`**! Karena properti `isLocked` tidak ada (`undefined` = falsy), ekspresi `lockStatus.isLocked ? "TERKUNCI..." : "TERBUKA..."` **selalu** menampilkan banner hijau **"TERBUKA"** walau backend sebenarnya mengunci payroll (`isFinalPayrollUnlocked: false`)!
- **Sebab dua sistem clearance:** `EmployeeRelationManagement` (PHK) membangun `HrdExitClearanceProcess` (5 checklist departemen + payroll lock), sedangkan `LifecycleManagement` (Resign & Pensiun) membangun `TrxExitClearance` (6 flag boolean + Finance clearance gate).

**Dampak nyata.** Petugas HR dan Payroll bisa keliru mengira gembok payroll sudah terbuka padahal tanggungan inventaris/koperasi pegawai belum diselesaikan!

**Rekomendasi.** (a) Segera perbaiki `exit-clearance-matrix-view.jsx:511-516` agar membaca `const isLocked = lockStatus.isFinalPayrollUnlocked === false || Boolean(lockStatus.isLocked);` dan menampilkan `lockStatus.message` dari backend (bisa dikerjakan segera tanpa menunggu keputusan arsitektur); (b) untuk penyatuan dua sistem clearance, catat keputusan pemilik **`K-037-05`** (pilihan: pertahankan dua tab dengan penjelasan jelas per jalur vs konsolidasi menjadi satu sistem clearance pasca-MVP).

---

## 5. Tanya-jawab pelapor

> **T:** Dari 17 temuan minor di bagian 10.4, mana yang paling mendesak diperbaiki sebelum go-live?
>
> **J:** Ada **5 temuan berdampak `High`** yang wajib diprioritaskan pada gelombang pertama:
> 1. **`ISS-HRD-037-17` (sub-butir banner Gembok Payroll):** salah baca field `isLocked` vs `isFinalPayrollUnlocked` membuat layar selalu mengklaim gembok payroll TERBUKA.
> 2. **`ISS-HRD-037-05` (PKWT +1 hari):** bisa membuat sistem salah menghitung durasi akumulasi PKWT 5 tahun (UU/PP 35/2021).
> 3. **`ISS-HRD-037-14` (Tanggal pensiun mundur -1 hari):** kesalahan konversi UTC menggeser tanggal pensiun resmi pegawai.
> 4. **`ISS-HRD-037-16` (Daftar PHK tanpa nama/NIP & tombol Clearance salah pilih):** layar operasional PHK tidak terbaca siapa pegawainya.
> 5. **`ISS-HRD-037-09` (Dokumen Administrasi salah field SK):** seluruh SK resmi terbaca sebagai draf tanpa nomor.

---

## 6. Temuan tambahan

Seluruh 17 butir telah ditelusuri; temuan tambahan yang langsung bersinggungan dengan butir #5 adalah `HrdEmploymentContractService.cs:110` (`probationEndDate = startDate.AddMonths(contractType.DefaultDurationMonths ?? 3)` juga belum memakai `.AddDays(-1)`), sehingga ikut dimasukkan dalam `FIX-HRD-037-05`.

---

## 7. Pertanyaan dan keputusan yang dibutuhkan

**Untuk pelapor:** Tidak ada.

**Untuk pemilik:**

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-037-01 | Apakah 2 tahap persetujuan Surat Penawaran Kerja (Offer) wajib disetujui oleh **2 orang yang berbeda**? | (1) Wajib 2 orang berbeda (server menolak 403 bila penyetuju Tahap 1 mencoba menyetujui Tahap 2) / (2) Boleh orang yang sama | **Opsi (1)** — sesuai prinsip pengawasan berjenjang (*four-eyes*) RS | Sub-bagian 2-tahap pada `FIX-HRD-037-03` |
| K-037-02 | Apakah Master Template Onboarding yang **belum pernah dipakai** boleh dihapus lunak (*soft-delete*)? | (1) Boleh *soft-delete* jika belum pernah dipakai kasus onboarding / (2) Tetap hanya Nonaktifkan | **Opsi (1)** — membersihkan template salah buat/uji tanpa merusak audit kasus lama | Sub-bagian hapus template pada `FIX-HRD-037-06` |
| K-037-03 | Alur Batal Bergabung setelah kandidat dicatat hadir hari pertama (tetapi kontrak belum sah) | (1) Tetap 2 langkah eksplisit (Batalkan Hadir dulu baru Batal Bergabung) / (2) Boleh langsung Batal Bergabung dan otomatis membatalkan kehadiran | **Opsi (1)** dengan teks panduan jelas di pesan penolakan (mengurangi risiko salah klik) | Sub-bagian Batal Bergabung pada `FIX-HRD-037-07` |
| K-037-04 | Validasi alasan **"PHK Setelah SP 3"** terhadap catatan SP 3 di modul Disiplin | (1) Hard-block wajib punya SP 3 aktif di sistem / (2) Soft-warning + konfirmasi (mengakomodasi SP 3 historis sebelum sistem go-live) | **Opsi (2)** untuk masa transisi go-live, atau **Opsi (1)** bila seluruh SP 3 aktif sudah masuk sistem | Sub-bagian SP 3 pada `FIX-HRD-037-15` |
| K-037-05 | Penyatuan dua sistem Exit Clearance (Matriks 5 Unit PHK vs Exit Clearance 6 Aspek Resign/Pensiun) | (1) Pertahankan dua jalur di MVP dengan kejelasan label & tab terpisah, konsolidasi pasca-MVP / (2) Konsolidasi penuh sekarang (ubah arsitektur & migration) | **Opsi (1)** untuk stabilitas go-live saat ini; bug banner gembok payroll tetap langsung diperbaiki di `FIX-HRD-037-17` | Sub-bagian konsolidasi arsitektur pada `FIX-HRD-037-17` |

---

## 8. Catatan pola

- **Pola #1 — Ketidakcocokan nama properti DTO (`CONTRACT_MISMATCH`):** terjadi berulang pada `administrative-documents-view.jsx` (`orderNumber` vs `actionOrderNumber`), `exit-clearance-matrix-view.jsx` (`isLocked` vs `isFinalPayrollUnlocked`), dan `termination-list-view.jsx` (`employeeName` tidak ada di DTO). Pencegahan: setiap perubahan/pembuatan view wajib mencocokkan nama properti JSON langsung dari kelas DTO C# backend.
- **Pola #2 — Tanggal zona WIB vs UTC:** `toISOString().slice(0, 10)` di browser WIB selalu berpotensi menggeser tanggal mundur 1 hari; wajib memakai helper tanggal lokal terpusat.
- **Pola #3 — Penomoran seri (`QBE-CODE-003`):** seluruh modul baru/tersentuh wajib memakai `NumberSeriesAllocator` di dalam transaksi simpan agar format seragam dan nomor tidak terbuang saat gagal simpan.

---

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Dokumen issue dibuat untuk seluruh 17 temuan minor (bagian 10.4) berdasarkan verifikasi source BE+FE | `diagnose-module-issue` |
