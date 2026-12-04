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

### 10.1 Penyimpangan dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Ubah aturan wajib (S7) | Backend menyimpan Kategori, Sasaran Peserta, Nilai Lulus OSCE | Ketiganya **tidak** punya kolom di `MstMandatoryTrainingRule` (Kategori diturunkan dari katalog, Sasaran dari cakupan aturan, OSCE = nilai lulus). Tanpa migration: Kategori dikunci saat Ubah, isian Sasaran Peserta & Nilai Lulus OSCE dihapus dari form (selama ini diabaikan diam-diam), nilai lulus diberi keterangan "untuk teori dan OSCE"; hanya `IsActive` yang ditambahkan ke backend | Migration di luar wewenang; form tidak boleh menampilkan isian yang tidak tersimpan |
| Batas form aturan wajib | — | Masa tenggang 0–60 hari dan nilai lulus 50–100 (sebelumnya form 0–365 dan 0–100) | Disalin dari `[Range]` DTO backend |
| PIP (S6) | Riwayat logbook | + pilihan kemajuan jadi 2 (backend menyimpan ya/tidak), + opsi "Perpanjang 30 Hari" disembunyikan bila sudah pernah diperpanjang (VR-PRF-10), + modal logbook lebar | Ditemukan saat analisis |
| Pesan simpan sasaran | — | "…ditetapkan dan dikunci 100%" diganti "Sasaran kerja pegawai tersimpan. Atasan dapat menyetujui dan menguncinya." | Pesan lama menyesatkan (sasaran belum terkunci) |
| Konfigurasi verifikasi (S2) | Kunci konfigurasi | `HumanResource:Learning:CertificateVerificationBaseUrl` dibaca backend; `appsettings` tidak diubah (kosong = alamat tidak dicetak) | Alamat publik RS belum diketahui |
| Judul layar (S4) | Judul = label menu | View dipakai juga oleh rute `/hr/...` dan `/portal/...` (Ruang Kerja Saya), jadi view diberi prop `title` dan hanya 16 rute admin yang mengirim label menu; layar pegawai tetap ("Penilaian Kinerja Berjenjang") | Pegawai tidak melihat judul "Evaluasi Atasan" |
| Commit di tengah sesi | — | Commit pengguna `bbe157da` (22:14) sudah memuat backend S3, S5, S6, S7 dan dokumen ini; backend S1, S2 dan seluruh frontend putaran ini belum di-commit | — |

### 10.2 Hasil pengujian (1 Desember 2026)

Lingkungan: backend build scratch `%TEMP%\qbe-pk-1201b` di `:7184`, frontend build produksi standalone di `:3000`, Chrome headed CDP 9344, akun `hrB_penyetuju`. Semua POST browser dicegat; uji API memakai ID acak sehingga ditolak sebelum simpan.

| Pemeriksaan | Skrip | Hasil |
| --- | --- | --- |
| Browser S1–S7 (R01–R09) | `pk-1201-07-sisa.mjs` | **9/9 PASS** — R03/R04 memakai respons izin asli tanpa izin kelola (`unrestrictedAccess=false`) |
| API S1–S7 tanpa tulis DB | `pk-1201-08-api2.mjs` | **14/14 PASS** (mine/team/my-applications/disputes-mine 200 untuk pegawai, 403 untuk akun tanpa data pegawai; minggu ke-13 ditolak 400; PDF acak 404) |
| PDF e-sertifikat | program konsol memanggil `TrainingCertificateDocument.BuildPdf` | PDF 36,8 KB valid; dilihat di Chrome: kop "Metropolitan Medical Centre Hospital", nama, NIP, pelatihan, tanggal WIB, berlaku sampai, SKP, penerbit, kode keaslian (`test-with-agy/screenshots/pk-1201/sisa-pdf/`) |
| Regresi putaran 1 | `pk-1201-03-kinerja.mjs`, `pk-1201-04-diklat.mjs` | 24/24 dan 12/12 PASS (K03 sekali gagal karena waktu tunggu kalender, lulus saat diulang) |
| Sapuan 16 layar | `pk-1201-01-sweep.mjs hrB_penyetuju` | 26 PASS, 2 PERIKSA (belum ada siklus di DB dev), 0 FAIL |
| Lebar 390 px | `pk-1201-05-mobile.mjs` | 16/16 + layar Daftar Pelatihan 1/1 |
| DB dev | `pk-1201-db.py pk-1201-db-counts.sql` | 18 tabel, jumlah baris sama sebelum & sesudah |
| ESLint / pemeriksa CSS | berkas berubah | 0 masalah / 0 temuan (37 berkas JSX) |
| Unit test | dibanding HEAD `441edabb4` | 158 gagal sekarang vs 195 di HEAD; 0 regresi (2 test billing/BPJS hanya SKIP di salinan HEAD); test `self-service-side-menu` disesuaikan 29 → 30 butir |
| Build | `npm run build`, `dotnet build` scratch | Berhasil (rute baru `/portal/learning/enrollments`), backend 0 error |
