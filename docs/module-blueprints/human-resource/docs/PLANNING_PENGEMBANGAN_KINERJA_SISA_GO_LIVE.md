# Planning — Sisa Pekerjaan Pengembangan & Kinerja (S1–S7)

| Field | Nilai |
| --- | --- |
| Tanggal | 1 Desember 2026 |
| Modul | Sumber Daya Manusia › Pengembangan & Kinerja (Penilaian Kerja, Diklat) + Ruang Kerja Saya › Kinerja & Diklat |
| Asal | Bagian 4.4 [TEST_CASE_PENGEMBANGAN_KINERJA.md](../testing/TEST_CASE_PENGEMBANGAN_KINERJA.md) sesudah [PLAN-REPAIR-014](plan-repair/plan-repair-014-pengembangan-kinerja-siap-go-live.md) |
| Persetujuan | Pengguna, 1 Des 2026: "ikuti rekomendasi Anda untuk sisa pekerjaan" — keputusan bagian 3 dijalankan tanpa menunggu |
| Repository | QuilvianSystemFrontendDev (`HamzahV2`), NewQuilvianSystemBackend (`MHamzah`); tanpa migration |
| Status | Disetujui dan diimplementasikan 1 Desember 2026 — lihat bagian 9 |

## 1. Tujuan

Menutup tujuh sisa pekerjaan agar alur pelatihan dan kinerja bisa dipakai pegawai sendiri tanpa bantuan admin:
pegawai mendaftar kelas, memantau pengajuan jenjang klinis dan sanggahannya, mengunduh e-sertifikat; atasan
menyetujui sasaran dan pendaftaran bawahan; mentor melihat riwayat logbook PIP.

## 2. Temuan analisis (yang menentukan rencana)

| No | Temuan | Bukti |
| --- | --- | --- |
| T1 | Backend pendaftaran pelatihan lengkap (ajukan → atasan → Diklat) tetapi tidak ada layar sama sekali; `ess-submit` menerima `WorkforceProfileId` dari body sehingga pegawai bisa mendaftarkan orang lain | `TrainingEnrollmentsController.cs`, `TrainingEnrollmentService.cs:68-135` |
| T2 | Tahap atasan tidak memeriksa bahwa penyetuju memang atasan pegawai | `TrainingEnrollmentService.cs:176-195` |
| T3 | Dasbor Pelatihan & Sertifikat di Ruang Kerja Saya memakai layar admin (radar seluruh pegawai) | `app/portal/learning/dashboard/page.jsx`, `.../certificates/page.jsx` |
| T4 | e-Sertifikat hanya catatan data; path PDF ditulis tetapi berkas tidak pernah dibuat; alamat verifikasi dan penerbit ditulis tetap "hospital.quilvian.id" / "RS Quilvian…" | `TrainingCertificationService.cs:85,131,162`; QuestPDF sudah dipakai (`PayrollPayslipDocuments.cs`); nama RS ada di `MstHospitalSite` (situs utama "Metropolitan Medical Centre Hospital") |
| T5 | Daftar jenjang klinis & sanggahan hanya untuk pengelola; pegawai hanya melihat kiriman "pada sesi ini" | `PerformanceListQueryService.cs` |
| T6 | `ApproveGoalsAsync` sudah ada tetapi tidak punya endpoint; `GET goals/staff/{id}` mewajibkan `cycleId`, sedangkan layar tidak mengirimnya → panel sasaran pegawai **selalu kosong** | `PerformanceGoalService.cs:109`, `PerformanceCyclesController.cs:170-182`, `performance-service.js getStaffGoals` |
| T7 | Riwayat logbook PIP tersimpan (`HrdPerformancePipActionLog`) tetapi tidak ada GET; backend membatasi minggu 1–12 dan pengamatan mentor ≥ 20 karakter, layar 1–13 dan tanpa minimal | `PerformanceImprovementPlanService.cs:95-102`, `PipWeeklyLogbookModal.jsx` |
| T8 | Buka/tutup pendaftaran dan selesaikan sesi tidak dijaga urutannya di backend; ubah aturan wajib mengabaikan Kategori, Sasaran Peserta, Nilai Lulus OSCE; aturan tidak bisa dinonaktifkan | `TrainingSessionService.cs:208-262`, `MandatoryTrainingRuleService.cs` |
| T9 | Label menu Diklat berasal dari capture sidebar klien ("jangan diubah") dan 5 label Penilaian Kerja dari analisis bisnis (dikunci test HR-08) | `PLANNING_PENYESUAIAN_MENU_SDM_BERDASARKAN_ANALISIS_BISNIS.md` baris 354, 503; `hr-master-data-sidebar-grouping.test.mjs:457` |

## 3. Keputusan

| # | Hal | Rekomendasi (dijalankan) | Alternatif |
| --- | --- | --- | --- |
| K1 | Tempat pendaftaran mandiri | Layar pegawai baru **Daftar Pelatihan** di Ruang Kerja Saya › Kinerja & Diklat: kelas yang dibuka, pendaftaran saya, dan (bagi atasan) persetujuan tim | Menumpang di Dasbor Pelatihan (layar admin bersama) — ditolak |
| K2 | Tahap atasan | Hanya atasan langsung aktif pegawai yang bisa menyetujui tahap atasan (dicek backend); tahap Diklat di layar Sesi › **Pendaftar** | Diklat menyetujui dua tahap sekaligus |
| K3 | PDF sertifikat | Dibuat saat diunduh (`GET certificates/{id}/pdf`), tanpa menyimpan berkas; kop = nama situs utama RS; alamat verifikasi dari konfigurasi `HumanResource:Learning:CertificateVerificationBaseUrl` (kosong = tidak dicetak) | Simpan PDF ke storage saat terbit |
| K4 | Label menu vs judul layar | **Label menu tetap** (keputusan klien/BA); judul layar dan judul tab browser disamakan dengan label menu | Ganti label menu — bertentangan dengan planning menu lama |
| K5 | Persetujuan sasaran | Tombol **Setujui & Kunci Sasaran** (izin ManageGoal) di panel Sasaran Kerja Pegawai; panel memakai pemilih siklus | Persetujuan oleh pegawai sendiri |

## 4. Gambaran layar

```text
Ruang Kerja Saya › Daftar Pelatihan
┌ Kelas yang Dibuka ──────────────────────────────────────────────┐
│ SES-2026-0001  BHD Angkatan 1   10 Des 08.00  Aula Lt. 5  12/30  [Daftar] │
└────────────────────────────────────────────────────────────────┘
┌ Pendaftaran Saya ───────────────────────────────────────────────┐
│ ENR-TRN-2026-00001  BHD Angkatan 1   Menunggu Atasan   [Batalkan] │
└────────────────────────────────────────────────────────────────┘
┌ Persetujuan Tim (hanya bila ada bawahan) ───────────────────────┐
│ Siti Rahma  BHD Angkatan 1  "Belum pernah BHD"  [Setujui] [Tolak] │
└────────────────────────────────────────────────────────────────┘

Sesi Pelatihan › baris sesi › [Pendaftar]   (modal)
│ ENR-…01 Siti Rahma  Menunggu Validasi Diklat  [Validasi] [Tolak] │
```

Contoh di rumah sakit: perawat IGD membuka Daftar Pelatihan, mendaftar "BHD Angkatan 1"; kepala ruangan IGD
menyetujui di bagian Persetujuan Tim; staf Diklat memvalidasi kuota di Sesi › Pendaftar; sesudah post-test lulus,
staf Diklat menerbitkan e-sertifikat dan perawat bisa mengunduh PDF-nya.

## 5. Isi dan endpoint

### Corporate - HRD Training Enrollment (baru/ubah)

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/api/v1/corporate/hrd/learning/enrollments/mine` | Pendaftaran milik pegawai login | TrainingEnrollment:Submit |
| GET | `/api/v1/corporate/hrd/learning/enrollments/team` | Pendaftaran bawahan langsung yang menunggu atasan | TrainingEnrollment:Approve |
| POST | `/api/v1/corporate/hrd/learning/enrollments/ess-submit` (ubah) | `WorkforceProfileId` diisi dari akun login, bukan body | TrainingEnrollment:Submit |
| POST | `/api/v1/corporate/hrd/learning/enrollments/{id}/approval-workflow` (ubah) | Tahap Supervisor hanya oleh atasan langsung aktif | TrainingEnrollment:Approve |

Aturan backend yang disalin ke form: kebutuhan pengembangan dan alasan wajib diisi (maks 2000), sesi harus
"Pendaftaran Dibuka", kuota belum penuh, tidak boleh daftar ganda.

### Corporate - HRD Training Certificates

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/api/v1/corporate/hrd/training/certificates/{id}/pdf` (baru) | Unduh PDF e-sertifikat | TrainingCertificate:Read |

### Corporate - HRD Performance (baru)

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| GET | `/api/v1/corporate/hrd/performance/clinical-ladder/my-applications` | Pengajuan jenjang klinis milik pegawai login | PerformancePipAndCareer:ApplyClinicalCareer |
| GET | `/api/v1/corporate/hrd/performance/disputes/mine` | Sanggahan milik pegawai login | PerformanceCalibration:SubmitDispute |
| POST | `/api/v1/corporate/hrd/performance/goals/staff/{staffId}/approve?cycleId=` | Setujui & kunci sasaran pegawai | PerformanceCycleGoal:ManageGoal |
| GET | `/api/v1/corporate/hrd/performance/pip/{id}/weekly-logs` | Riwayat logbook PIP | PerformancePipAndCareer:ViewPip |

### Perbaikan backend tanpa endpoint baru (S7)

Sesi: Buka Pendaftaran hanya dari Draf, Tutup dari Pendaftaran Dibuka, Selesaikan dari Pendaftaran Ditutup/Berjalan.
Aturan wajib: ubah menyimpan Kategori, Sasaran, Nilai Lulus OSCE; `IsActive` opsional (nonaktifkan/aktifkan).

## 6. File dibuat dan diubah

Dibuat:
- FE `src/app/portal/learning/enrollments/page.jsx`, `src/components/view/hr/learning/self-training-enrollment-view.jsx`, `src/components/view/hr/learning/modal/TrainingEnrollmentListModal.jsx`
- BE `Areas/Corporate/HumanResource/LearningAndDevelopment/Services/TrainingCertificateDocument.cs`

Diubah:
- BE `TrainingEnrollmentsController.cs`, `TrainingEnrollmentService.cs`, `ITrainingEnrollmentService.cs`, `TrainingCertificatesController.cs`, `TrainingCertificationService.cs`, `ITrainingCertificationService.cs`, `TrainingSessionService.cs`, `MandatoryTrainingRuleService.cs`, `MandatoryHospitalTrainingDtos.cs`, `PerformanceCyclesController.cs`, `PerformancePipAndCareerController.cs`, `PerformanceCalibrationController.cs`, `PerformanceListQueryService.cs` (+ interface), `PerformanceImprovementPlanService.cs` (+ interface), `PerformanceManagementDtos.cs`
- FE `learning-service.js`, `performance-service.js`, `learning-constants.js`, `self-service-request-constants.js`, `self-service-profile-menu.js`, `training-sessions-view.jsx`, `training-certificates-view.jsx`, `training-assessments-view.jsx`, `MandatoryTrainingRuleModal.jsx`, `performance-cycles-view.jsx`, `clinical-ladder-view.jsx`, `performance-disputes-view.jsx`, `PipWeeklyLogbookModal.jsx`, 16 `page.jsx` (judul tab), 16 view (judul Hero)
- Test `tests/unit/self-service-menu-dedup.test.mjs` bila jumlah butir menu Ruang Kerja Saya dikunci

## 7. Urutan pengerjaan

1. Backend semua item (satu build scratch) — S7, S5, S6, S3, S2, S1.
2. Frontend admin: S5 panel sasaran + siklus, S6 logbook, S3 daftar saya, S7 switch aktif, S2 tombol unduh, S1 modal Pendaftar.
3. Frontend pegawai: layar Daftar Pelatihan + butir menu Ruang Kerja Saya.
4. S4 judul layar dan tab browser.
5. Testing (bagian 8), restart backend :7184.

## 8. Testing

ESLint + pemeriksa CSS berkas berubah; unit test dibanding HEAD; `npm run build`; build backend scratch;
uji API tanpa tulis DB (endpoint baru menjawab, validasi menolak sebelum simpan); uji browser dengan GET
tiruan + POST dicegat untuk setiap item; sapuan ulang 16 layar + layar pegawai baru; lebar 390 px.

## 9. Di luar cakupan

- Halaman verifikasi publik sertifikat (butuh endpoint anonim) — alamat cukup dari konfigurasi.
- Dasbor Pelatihan & Sertifikat di Ruang Kerja Saya masih memakai layar admin (T3); perlu versi "milik saya".
- Routing persetujuan pendaftaran ke kotak masuk Persetujuan (Workflow V2).

## 10. Hasil implementasi

_Diisi sesudah testing._
