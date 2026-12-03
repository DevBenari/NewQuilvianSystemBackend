# PLAN-REPAIR-021 — Perencanaan Strategis SDM siap go-live (uji 3 Desember 2026)

| Field | Nilai |
| --- | --- |
| Tanggal | Kamis, 3 Desember 2026 |
| Modul | Sumber Daya Manusia › **Perencanaan Strategis SDM** (9 layar `/hr/workforce-planning/*`) |
| Ditemukan saat | Permintaan pengguna "lakukan testing pada menu Perencanaan Strategis SDM untuk kesiapan go live dan digunakan untuk client" — uji ulang 99 titik lama + 16 titik go-live + uji tulis nyata ke DB dev |
| Planning asal | — (lanjutan [PLAN-REPAIR-011](plan-repair-011-perencanaan-strategis-sdm-siap-klien.md); test case [TEST_CASE_PERENCANAAN_STRATEGIS_SDM.md](../../testing/TEST_CASE_PERENCANAAN_STRATEGIS_SDM.md)) |
| Repository terdampak | Putaran 1: `NewQuilvianSystemBackend` (2 service + 3 test) dan konfigurasi DB dev (1 langkah workflow). Putaran 2: backend `WorkflowService.cs`; frontend form Login + 1 berkas unit test |
| Keputusan pengguna (dialog 3 Des) | (1) restart backend `:7184` dan uji tulis nyata bertanda `[UJI-PSS-1203]`, lalu dibersihkan; (2) penyetuju T13 = **Kepala Bagian SDM**, diisi agen di DB dev; (3) hapus REQ--000003 |
| Status | Selesai, lulus uji ulang 3 Desember 2026 — putaran 1 (bagian 3) dan putaran 2 (bagian 4) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Tombol **Batalkan** kursi di Pengajuan Kebutuhan Tenaga selalu gagal: alur T13 (Pembatalan Kursi Formasi) tidak punya langkah penyetuju sama sekali | P1 | Langkah `T13_SDM` "Kepala Bagian SDM" (jabatan yang sama dengan T11/T12, dijabat Hartini) ditambahkan lewat API master Langkah Workflow | ✅ DB dev |
| M2 | Pesan mesin alur tampil mentah ke pengguna: "…Workflow definition belum memiliki step aktif." dan "…Akun login belum terhubung dengan workforce profile." | P2 | `HrdWorkforcePlanningWorkflowIntegrationService.TranslateWorkflowStartFailure` mengganti dua pesan itu dengan kalimat yang bisa ditindaklanjuti; teks bersama di `WorkflowService` tidak diubah (dicocokkan modul Pengadaan) | ✅ |
| M3 | Catatan pemulihan batch tertulis "[2026-11-27 02:59:12 UTC][Pemulihan ke Draft oleh …]" — jam UTC dan istilah Inggris di layar klien | P4 | Jam WIB `dd-MM-yyyy HH.mm WIB` dan "Draf" (juga alasan pembatalan alur yang ikut dibuat) | ✅ |

**Ringkasan: 3 dari 3 perbaikan selesai.** Catatan lama IFB-000001 tetap memuat teks lama karena itu data yang sudah tersimpan.

### Temuan di luar menu (O1–O4 dikerjakan di putaran 2 atas permintaan pengguna — bagian 4)

| No | Temuan | Prioritas | Rekomendasi |
| --- | --- | :---: | --- |
| O1 | **Halaman Login (semua modul):** `<Form>` di `QuilvianSystemFrontendDev/src/components/view/auth/base-login-view.jsx:236` tidak punya `method`. Bila tombol *Masuk* diklik sebelum React selesai dimuat (jaringan lambat), browser mengirim form GET bawaan dan **email + sandi tampil di alamat URL** (terlihat saat uji: `/login?email=…&password=…`) | P1 keamanan | Tambah `method="post"` pada `<Form>` (pengiriman tetap lewat `onSubmit`); tunggu persetujuan karena di luar menu ini |
| O2 | Kolom "No. Persetujuan" Batch Formasi Awal menampilkan `WF-20261127025915-C044A0FDF6C348C79F0EA1F04BC3327D` — dibuat `WorkflowService.BuildRequestNumber` (mesin alur bersama), bukan nomor urut | P4 | Putuskan terpisah: samakan dengan format `WF-{TIPE}-{yyyyMMdd}-{urut}` milik `WorkflowInstanceCreationService`, berdampak ke semua modul SDM |
| O3 | 6 unit test struktur sidebar SDM (`hr-master-data-sidebar-grouping.test.mjs` HR-07/08/09/13/14/16) gagal sejak label kelompok baru di commit `c80215f2a`/`3ab455bd4` | P3 | Perbarui test ke struktur baru (bukan kode menu ini) |
| O4 | [PLAN-REPAIR-015](plan-repair-015-simpan-draf-rencana-headcount-batch-409.md) masih bertuliskan "0 dari 3 selesai", padahal kodenya sudah memakai `AddRange` (`bbe157da`) | — | Uji nyata hari ini membuktikan simpan ulang draf **200** di Pengajuan, Rencana Tahunan, Standar, dan Batch; register 015 bisa ditutup |
| O5 | Seluruh data Perencanaan SDM di DB dev adalah data uji/UAT (REQ--000001 "test", REQ--000002, IFB-000001 "UAT/SK-FORMASI", formasi 2 + 10 FTE, STD-000001/2, PLN-000001, angka beban "Simulasi UAT") | — | Bila go-live memakai DB ini: bersihkan dulu. Bila DB produksi baru: isi langkah workflow T9–T13 dan Pengaturan Perencanaan tiap rumah sakit (RS kedua `fea6f44a…` masih "belum diatur") |
| O6 | Superadmin (akun TI tanpa data pegawai) tidak bisa mengajukan dokumen ke persetujuan | — | Sesuai desain mesin alur; pengajuan dilakukan akun pegawai SDM (terbukti dengan akun Staf Adm. Kepegawaian) |

## 2. Rincian masalah

### M1 — Alur T13 tanpa langkah

- **Bukti (baca DB, 3 Des 11.4x):** `MstWorkflowDefinition` T13 "Pembatalan Kursi Formasi Terencana" berstatus Active, tetapi `MstWorkflowStep` untuk definisi itu 0 baris. T9 (Direktur Utama), T10 (HR Manager → Finance → Direktur Utama), T11 dan T12 (Kepala Bagian SDM) lengkap, dan setiap jabatan penyetuju dijabat akun aktif (Kepala Bagian SDM: hartini.sulistyowati; Manajer Finance: 3 akun; Direktur Utama: direktur.utama).
- **Penyebab:** `HrdHeadcountRequestService.RequestSeatCancellationAsync` (± baris 1044) memulai alur `"T13"`; `WorkflowService.cs:514-519` menolak definisi tanpa langkah aktif dengan 400.
- **Contoh di rumah sakit:** HRD ingin membatalkan 1 kursi perawat yang tidak jadi direkrut. Setelah lowongan ditutup dan HRD menekan *Batalkan*, layar menampilkan "Gagal mendaftarkan alur persetujuan pembatalan: Workflow definition belum memiliki step aktif." Kursi tidak bisa dibatalkan sama sekali.
- **Perbaikan:** skrip `QuilvianSystemFrontendDev/test-with-agy/scripts/pss-1203-10-t13-step.mjs` → `POST master-data/workflow-steps` (200, Id `9564812e-f275-46a5-a91f-02cf3bb9f1e9`): StepCode `T13_SDM`, Approval, mode Any, sumber Position = Kepala Bagian SDM (`adda66fa…`), boleh delegasi, tanpa self-approval — sama dengan `T12_SDM`.
- **Syarat go-live:** lingkungan produksi wajib punya langkah yang sama (lewat menu Master Data › Langkah Workflow).

### M2 — Pesan teknis mesin alur

- **Bukti:** uji nyata N-PKT, superadmin menekan *Ajukan* → 400 "Gagal mendaftarkan alur persetujuan: Akun login belum terhubung dengan workforce profile." Pesan "Workflow definition belum memiliki step aktif." muncul pada kasus M1.
- **Penyebab:** `WorkflowService.cs:422` dan `:518` mengembalikan teks teknis; layanan Perencanaan SDM meneruskannya apa adanya (`HrdHeadcountRequestService.cs:724, 1058`, `HrdManpowerPlanService.cs:640`, `HrdInitialFormationBatchService.cs:1494-1496`, `HrdStaffingStandardService.cs:903-906`).
- **Perbaikan:** semua alur Perencanaan SDM lewat `HrdWorkforcePlanningWorkflowIntegrationService.StartWorkflowAsync`; hasil gagal `CreateAsync` diterjemahkan:
  - langkah kosong → "Langkah penyetuju untuk alur persetujuan ini belum diatur. Minta admin SDM melengkapinya di menu Master Data › Langkah Workflow."
  - akun tanpa data pegawai → "Akun Anda belum terhubung dengan data pegawai sehingga tidak dapat mengajukan persetujuan. Ajukan dengan akun pegawai SDM atau minta admin menautkan akun Anda ke data pegawai."
  Galat lain dan hasil sukses tidak diubah. Unit test `Tests/QuilvianSystemBackend.HumanResourceTests/WorkforcePlanningWorkflowMessageRepair021Tests.cs`.

### M3 — Catatan pemulihan batch

- **Bukti:** GL-01.10, detail IFB-000001 menampilkan "[2026-11-27 02:59:12 UTC][Pemulihan ke Draft oleh Yudha Hermawan, S.E.]: …".
- **Penyebab:** `HrdInitialFormationBatchService.cs:1823` (catatan) dan `:1805` (alasan pembatalan alur rusak) menulis jam UTC dan kata "Draft".
- **Perbaikan:** `[{now + 7 jam:dd-MM-yyyy HH.mm} WIB][Pemulihan ke Draf oleh …]` dan "ke Draf oleh". Test `InitialFormationBatchWorkflowTests` kini memeriksa " WIB][", tanpa "UTC" dan tanpa "Draft".

## 3. Uji ulang

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | M1 di DB dev | `MstWorkflowStep` T13_SDM aktif, 1 baris; jabatan penyetuju dijabat 1 akun aktif. Uji klik *Batalkan* kursi REQ--000002 #2 (akun Staf Adm. Kepegawaian) ditolak lebih dulu oleh aturan bisnis yang benar: "Pembatalan kursi tidak dapat dilakukan karena masih terdapat lowongan kerja aktif. Tutup lowongan terlebih dahulu." Tidak ada kursi lain yang memenuhi syarat, jadi siklus T13 sampai persetujuan **belum dijalankan** (perlu menutup lowongan di Rekrutmen — di luar izin uji) |
| 2 | Build backend HEAD `820b882a` (sebelum perbaikan) | 0 error, 623 peringatan (21 menit) — dipakai untuk `:7184` dan uji tulis nyata |
| 3 | Build backend + M2/M3 (`%TEMP%\qbe-pss-1203b`) | 0 error, 623 peringatan (sama dengan HEAD) |
| 4 | Unit test backend Perencanaan SDM (proyek uji scratch berisi 7 berkas: Headcount, Batch, 2× Rencana, Standar, Pengaturan, Repair021) | **42/42 lulus**. Putaran pertama 36/41: 5 test `ManpowerPlanSalaryGradeAndCostTests` gagal di fixture (`UNIQUE constraint failed: AspNetUsers.UserCode` — 4 akun tanpa `UserCode`), diperbaiki di berkas test |
| 5 | M2 runtime (backend `:7184` dijalankan dari build terbaru, 13.04) | Superadmin membuat draf uji REQ-000005 lalu Ajukan → 400 "Gagal mendaftarkan alur persetujuan: Akun Anda belum terhubung dengan data pegawai …" — **lulus**; draf dihapus (`pss-1203-14-bersih-m2.sql`) |
| 6 | Sapuan layar terhadap backend terbaru | UM-01/02/03/05 20/20; detail data nyata GL-01 10/11 — GL-01.10 tertandai karena catatan IFB-000001 yang sudah tersimpan (teks lama + ketikan pengguna "workflow T10"); catatan baru memakai format M3 |
| 7 | Uji tulis nyata (backend HEAD) | Angka Beban, Pengajuan (draf → ubah 2 kursi → Ajukan → Tarik Kembali oleh Staf Adm. Kepegawaian), Rencana Tahunan (baris + Tanggal Acuan Gap + Hitung Ulang), Standar (2× simpan), Batch (baru + tambah baris) — semua tulis 200/201; nomor baru `REQ-000004` satu strip (PKT-13 terbukti); data uji dihapus (`pss-1203-12-bersih.sql`, verifikasi 0 sisa) |

**Status akhir: selesai, lulus uji ulang 3 Desember 2026** (kecuali siklus T13 sampai persetujuan, lihat baris 1).
Berkas berubah (belum di-commit): `HrdWorkforcePlanningWorkflowIntegrationService.cs`, `HrdInitialFormationBatchService.cs`,
`Tests/…/InitialFormationBatchWorkflowTests.cs`, `Tests/…/ManpowerPlanSalaryGradeAndCostTests.cs`, `Tests/…/WorkforcePlanningWorkflowMessageRepair021Tests.cs` (baru).

---

## 4. Putaran 2 — 3 Desember 2026 (pengguna: "iya perbaiki semua ya")

Temuan O1–O4 di bagian 1 dikerjakan.

| No | Masalah | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M4 (O1) | Form Login tanpa `method`: klik *Masuk* sebelum React siap → GET bawaan browser, email + sandi tampil di URL | P1 keamanan | `method="post"` pada `<Form>` di `QuilvianSystemFrontendDev/src/components/view/auth/base-login-view.jsx`. Pengiriman normal tetap lewat `onSubmitLogin` → `handleSubmit` (mencegah kiriman bawaan). Form sandi lain (PIN Dokumen Saya) hanya muncul di modal sesudah halaman siap, jadi tidak terdampak | ✅ |
| M5 (O2) | Nomor persetujuan `WF-20261127025915-C044A0FDF6C348C79F0EA1F04BC3327D` tidak terbaca | P4 | `WorkflowService` (mesin alur bersama) menerbitkan nomor dari deret harian bersama `WorkflowNumberSeries.InstanceKey` lewat `NumberSeriesAllocator`: `WF-{yyyyMMdd}-{urut 4 digit}`, mis. `WF-20261203-0007`. Deret sama dengan Workflow V2 (`WF-{TIPE}-{yyyyMMdd}-{urut}`), jadi tidak bentrok. Konstruktor baru 6 parameter dipilih DI; konstruktor 5 parameter dipertahankan untuk uji lama (memakai bentuk lama). Nomor yang sudah terbit tidak berubah | ✅ |
| M6 (O3) | 6 unit test struktur sidebar SDM gagal | P3 | `tests/unit/hr-master-data-sidebar-grouping.test.mjs`: helper `isSectionLabel`/`menuChildren`/`sectionLabels` — node label seksi tidak dihitung sebagai butir; urutan label seksi diperiksa tersendiri (tingkat 1: Ringkasan & Master … Persetujuan & Layanan; Perencanaan Strategis SDM: 4 kelompok); harapan urutan Perencanaan SDM, Penilaian Kerja, dan manifest HR-14 (140 butir, isi sama, 61 posisi bergeser) mengikuti menu sekarang; label yang diperjelas: Lowongan Kerja, Serah Terima Onboarding, Clearance Pegawai Keluar | ✅ |
| M7 (O4) | Register PLAN-REPAIR-015 masih "0 dari 3" | — | Register ditutup 3/3 dengan bukti uji regresi dan uji tulis nyata | ✅ |

### Uji ulang putaran 2

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | M4 browser (Chrome terpisah, JavaScript mati = keadaan sebelum hidrasi), kredensial palsu | Navigasi `GET /login` → **`POST /login`**; URL sesudah kirim `/login` tanpa query — **lulus** (sebelum perbaikan terlihat `/login?email=…&password=…`) |
| 2 | M4 login normal (JavaScript hidup) | Masuk ke `/` — **lulus** |
| 3 | ESLint `base-login-view.jsx` + berkas test sidebar | 0 masalah |
| 4 | M6 `hr-master-data-sidebar-grouping.test.mjs` | **16/16** (sebelumnya 10/16) |
| 5 | Unit test frontend penuh dibanding HEAD (`baseline-unit-test.ps1`) | Sekarang 5661 lulus / 158 gagal; HEAD 5450 / 201. Gagal sekarang tetapi tidak di HEAD: 2 — keduanya uji "kontrak Backend" yang membaca berkas backend di folder sebelah (kode settlement billing dan `appsettings.json`, tidak disentuh sesi ini); di salinan HEAD folder backend tidak ada sehingga keduanya tidak berjalan. **Bukan regresi** |
| 6 | Build backend + M5 (`%TEMP%\qbe-pss-1203`) | 0 error, 623 peringatan (sama dengan HEAD) |
| 7 | Unit test backend (proyek uji scratch, 14 berkas: 7 berkas Perencanaan SDM + 7 berkas lain yang membangun `WorkflowService` — Lifecycle, SPPD ×2, adapter aksi, delegasi, eskalasi, kotak masuk) | **147/147 lulus**; `InitialFormationBatchWorkflowTests` kini memastikan nomor alur `^WF-\d{8}-\d{4}$` |
| 8 | M5 runtime (backend `:7184` dijalankan dari build M5, 14.3x) | Staf Adm. Kepegawaian membuat draf uji REQ-000006 → Ajukan 200 → nomor alur **`WF-20261203-0001`** → Tarik Kembali 200; data uji dihapus (`pss-1203-17-bersih-m5.sql`, verifikasi 0 sisa) |
| 9 | `npm run build` frontend | Lulus (`Compiled successfully`, exit 0) |
| 10 | Sapuan layar terhadap backend M5 | UM-01/02/03/05 20/20; GL-01 + GL-05 12/13 — GL-01.10 tetap karena catatan IFB-000001 yang sudah tersimpan (data lama), bukan teks aplikasi |

**Status putaran 2: selesai, lulus uji ulang 3 Desember 2026.** Berkas tambahan (belum di-commit): backend
`WorkflowManagement/Services/WorkflowService.cs`; frontend `src/components/view/auth/base-login-view.jsx`,
`tests/unit/hr-master-data-sidebar-grouping.test.mjs`; dokumen `plan-repair-015-…md`.
