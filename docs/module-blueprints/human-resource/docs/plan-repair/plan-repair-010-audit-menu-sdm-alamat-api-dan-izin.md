# PLAN-REPAIR-010 — Audit Menu SDM: Alamat API Salah dan Izin Menu yang Tidak Cocok

| Field | Nilai |
| --- | --- |
| Tanggal | 30 November 2026 |
| Modul | Human Resource — seluruh menu sidebar "Sumber Daya Manusia" (207 butir) |
| Ditemukan saat | Audit statis menu SDM atas permintaan pengguna ("Lakukan audit pada modul HRD, pastikan semua menu berjalan lancar") |
| Planning asal | — (amandemen kecil atas [PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md](../PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md) baris 457, lihat M4) |
| Repository terdampak | `QuilvianSystemFrontendDev` (kode + unit test), `NewQuilvianSystemBackend` (dokumen kontrak + manifest saja) |
| Status | Selesai, lulus uji ulang 30 November 2026 (API tiruan 12/12 dan uji live 205 menu dengan backend nyata, lihat bagian 5) |
| Alur | Analisis (audit) → Plan & Repair → Implementasi → Testing ulang |
| Persetujuan | Pengguna, 30 November 2026: "Oke Perbaiki semua ya ikuti rekomendasi kerjakan"; M4 dipilih eksplisit "Hapus 2 alias" |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Master Data › **Jenis Tindakan Disiplin** tidak memuat data; tambah/ubah/hapus gagal 404 | P1 | Ganti `endpoint` frontend ke nama canonical backend `master-data/action-types` | ✅ |
| M2 | Master Data › **Jenis Kasus Hubungan Karyawan** idem | P1 | Ganti `endpoint` ke `master-data/case-types` | ✅ |
| M3 | Master Data › **Uraian Tugas**: *Simpan Draft* gagal, *Lihat Riwayat Versi* selalu kosong | P1 | Samakan 4 alamat di `job-description-service.js` dengan `JobDescriptionController`; modal riwayat menampilkan pesan galat, bukan daftar kosong | ✅ |
| M4 | Menu alias **Sertifikasi Kompetensi** dan **Persyaratan Jabatan** tidak pernah tampil untuk siapa pun | P3 | Hapus kedua butir alias; halaman tetap dibuka dari menu aslinya | ✅ |
| M5 | Menu **Exit Clearance Karyawan** tampil untuk pemegang `MultiDeptExitClearance`, tetapi datanya ditolak 403 | P2 | Izin menu = `ExitClearance : Read`, sama dengan API yang dipanggil layar | ✅ |
| M6 | Fungsi frontend ber-alamat salah yang belum dipanggil layar (bom waktu bila kelak dipakai) | P4 | Hapus fungsi tanpa endpoint backend; betulkan alamat fungsi yang endpoint-nya ada | ✅ |
| M7 | `api-contract.md` bagian 1.1 masih menulis 8 alias kebab-case "Rencana (belum tersedia)" | P5 | Ubah status menjadi "Tersedia", segarkan hash di `blueprint-manifest.md` (revision 73) | ✅ |
| M8 | Uraian Tugas: *Simpan Draft* tanpa Tanggal Mulai Berlaku akan ditolak backend 400 dengan pesan teknis (ditemukan saat implementasi M3) | P2 | Form menyalin aturan backend: Tanggal Mulai wajib, Tanggal Selesai ≥ Tanggal Mulai, Tujuan ≤ 2000 karakter | ✅ |

**Ringkasan: 8 dari 8 perbaikan selesai.**

---

## 2. Rincian masalah

Metode audit: rute `[Route]` + `[Http*]` + `[AccessPermission]` seluruh controller backend diekstrak,
impor setiap `page.jsx` menu SDM ditelusuri sampai service (905 berkas), lalu 1.267 panggilan
`InstanceAxios` dicocokkan ke rute backend dan 247 pasangan izin menu dicocokkan ke katalog izin.
Katalog `SysControllerAccess` di DB dev diperiksa baca-saja. Semua masalah di bawah sudah ada di HEAD
(frontend `b71d8f095`, backend `fc474a1b`), bukan dari pekerjaan baru.

### M1 — Jenis Tindakan Disiplin memanggil alamat yang tidak ada

- **Gejala:** layar `/hr/master-data/disciplinary-action-type` memanggil
  `…/master-data/disciplinary-action-types` → 404 untuk daftar, ringkasan, metadata filter, opsi,
  detail, tambah, ubah, status, hapus.
- **Penyebab:** [disciplinary-action-type-constants.jsx:84](../../../../../../QuilvianSystemFrontendDev/src/lib/constants/hr/master-data/disciplinary-action-type/disciplinary-action-type-constants.jsx)
  memakai nama karangan. Backend
  `Repositories/Configurations/Corporate/HumanResource/MasterData/EmployeeRelation/Controllers/DisciplinaryActionTypeController.cs:19-20`
  melayani `master-data/action-types` (canonical, `HRD-DEC-016`) dan alias `actiontypes`.
- **Contoh di rumah sakit:** Bagian SDM tidak bisa mendaftarkan "Surat Peringatan 1" sebagai jenis
  tindakan, sehingga formulir Tindak Disiplin tidak punya pilihan jenis tindakan.
- **Perbaikan:** `endpoint: "/v1/corporate/human-resource/master-data/action-types"`. Field form dan
  kolom tabel sudah sama dengan `CreateDisciplinaryActionTypeRequest`/`DisciplinaryActionTypeResponse`.
- **Berkas:** konstanta di atas — satu baris.

### M2 — Jenis Kasus Hubungan Karyawan memanggil alamat yang tidak ada

- **Gejala/penyebab:** sama dengan M1;
  [employee-relation-case-type-constants.jsx:86](../../../../../../QuilvianSystemFrontendDev/src/lib/constants/hr/master-data/employee-relation-case-type/employee-relation-case-type-constants.jsx)
  memakai `employee-relation-case-types`, backend `EmployeeRelationCaseTypeController.cs:19-20` melayani
  `master-data/case-types` dan `casetypes`.
- **Perbaikan:** `endpoint: "/v1/corporate/human-resource/master-data/case-types"`. Field sudah cocok
  dengan `CreateEmployeeRelationCaseTypeRequest`.

### M3 — Uraian Tugas: simpan draf dan riwayat versi salah alamat

- **Gejala:** daftar, ringkasan, aktivasi berjalan; *Simpan Draft* (baru maupun ubah) gagal; modal
  *Riwayat Versi* selalu "Belum ada riwayat versi" karena galat ditelan
  (`master-data-job-description-view.jsx:367-373`).
- **Penyebab:** `QuilvianSystemFrontendDev/src/lib/services/hr/job-description-service.js:40-66`
  berbeda dengan `Areas/Corporate/HumanResource/MasterData/Organization/Controllers/JobDescriptionController.cs:104-153`:

  | Fungsi | Frontend (salah) | Backend |
  | --- | --- | --- |
  | `createDraft` | `POST /job-descriptions` | `POST /job-descriptions/draft` |
  | `updateDraft` | `PUT /job-descriptions/{id}` | `PUT /job-descriptions/{id}/draft` |
  | `getHistoryByPosition` | `GET /job-descriptions/history/{positionId}` | `GET /job-descriptions/position/{positionId}/history` |
  | `getEffectiveByPosition` (belum dipakai) | `GET /job-descriptions/effective/{positionId}` | `GET /job-descriptions/position/{positionId}/effective` |

  Payload view sudah sama dengan `CreateJobDescriptionDraftRequest`/`UpdateJobDescriptionDraftRequest`.
- **Contoh di rumah sakit:** Kepala Bagian SDM merevisi uraian tugas "Perawat Pelaksana Rawat Inap";
  draf tidak tersimpan dan riwayat versi tampak kosong seolah belum pernah ada versi.
- **Perbaikan:** betulkan keempat alamat; tambah state `historyError` sehingga modal menampilkan
  `InformationAlert` berisi pesan server bila riwayat gagal dimuat.
- **Berkas:** `job-description-service.js`, `master-data-job-description-view.jsx`.

### M4 — Dua menu alias dengan izin yang tidak ada

- **Gejala:** "Sertifikasi Kompetensi" (`corporateCompetencyCertifications`, izin
  `LearningAndDevelopment : Read`) dan "Persyaratan Jabatan" (`corporateJobRequirements`, izin
  `CompetencyMaster : Read`) di Tata Kelola & Kepatuhan › Kompetensi & Kredensial tidak pernah tampil.
- **Bukti:** kedua resource tidak ada pada `[AccessPermission]` mana pun dan tidak ada di tabel
  `SysControllerAccess` DB dev (kueri baca-saja 30 November 2026), jadi tidak bisa dicentang di Akses
  Role. Halaman tujuannya sama dengan Diklat › Registri Portofolio e-Sertifikat
  (`TrainingCertificate : Read`) dan Master Data › Kompetensi (`Competency : Read`).
- **Penyebab:** [menu-items.jsx:1853-1873](../../../../../../QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx);
  adapter sementara `FE-HRD-384`/`FE-HRD-385` (`FIN-HRD-09`).
- **Keputusan:** planning V2 baris 457 meminta kedua alias dipertahankan. Pengguna memilih **hapus**
  (30 November 2026) karena tidak ada izin nyata yang bisa membukanya. Bila kelak layar khusus
  Sertifikasi Kompetensi/Persyaratan Jabatan dibangun, butir menu dibuat ulang dengan route dan izin
  nyata.
- **Perbaikan:** hapus dua butir; sesuaikan `tests/unit/hr-master-data-sidebar-grouping.test.mjs`
  (HR-09 daftar adapter kosong, HR-13 total 205 leaf/205 pathname unik, Tata Kelola 27, HR-14 manifest
  140, HR-15 alias diganti pemeriksaan bahwa kedua key sudah tiada, HR-16 total 205).

### M5 — Izin menu Exit Clearance Karyawan berbeda dengan izin API layar

- **Gejala:** menu `/hr/exit-clearance` meminta `MultiDeptExitClearance` (`Read`/`SignoffChecklist`),
  sedangkan layar hanya memanggil `…/lifecycle-management/exit-clearances` ber-izin `ExitClearance : Read`
  (`exit-clearance-service.js:25-49`, `ExitClearanceController.cs:36-84`). Pemegang izin MultiDept
  melihat menu lalu mendapat 403; pemegang `ExitClearance : Read` justru tidak melihat menunya.
- **Penyebab:** [menu-items.jsx:2070-2076](../../../../../../QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx).
- **Perbaikan:** `requiredPermission: { resource: "ExitClearance", action: "Read" }`.

### M6 — Fungsi ber-alamat salah yang belum dipakai

| Fungsi | Berkas | Tindakan |
| --- | --- | --- |
| `getCompetencyStatus` (GET `…/{id}/status`, backend hanya PATCH) | `master-data-competency-slice.jsx` | Hapus |
| `updateCompetencyPositionRequirementStatus` (PATCH, backend PUT/DELETE) | `master-data-competency-slice.jsx` | Hapus |
| `getPositionCompetencyCompliance` (`competency/…`) | `credentialing-service.js` | Betulkan ke `competencies/positions/{id}/compliance` |
| `getSeparationById` (GET `separations/{id}` tidak ada) | `separation-service.js` | Hapus |
| `getAllRequests` (GET daftar cuti korporat tidak ada) | `leave-admin-service.js` | Hapus |
| `batchApprove` (POST `approval-inbox/batch-approve` tidak ada) | `approval-inbox-service.js` | Hapus |
| `setDefaultWorkSchedule` + `handleSetDefault`/`canSetDefault` (PATCH `set-default` tidak ada; tombol tidak dirender) | slice, hook, view Jadwal Kerja | Hapus |

### M7 — Kontrak usang

- `contracts/api-contract.md` bagian 1.1: delapan alias (`action-types`, `case-types`,
  `sanction-types`, `violation-types`, `work-calendars`, `work-schedules`, `shift-groups`,
  `shift-patterns`) sudah dilayani backend beserta nama lamanya. Status diubah menjadi
  **Tersedia (diverifikasi 30 November 2026)**; hash artefak di `blueprint-manifest.md` disegarkan,
  revision 72 → 73.

### M8 — Form Uraian Tugas tidak menyalin aturan tanggal backend

- **Gejala:** form menandai Tanggal Mulai Berlaku sebagai opsional dan mengirim `effectiveStartDate: null`
  bila kosong; tanggal selesai lebih awal juga lolos ke server.
- **Penyebab:** `master-data-job-description-view.jsx` `handleSaveDraft` hanya memeriksa jabatan dan
  tujuan, sedangkan `CreateJobDescriptionDraftRequest`/`UpdateJobDescriptionDraftRequest` memberi
  `[Required] DateTime EffectiveStartDate` dan `[MaxLength(2000)] Purpose`, serta
  `JobDescriptionService.cs:266-267`/`355-356` menolak `EffectiveEndDate < EffectiveStartDate`. Sudah ada
  di HEAD; baru terlihat setelah M3 membuat permintaan sampai ke backend.
- **Contoh di rumah sakit:** staf SDM menyimpan draf tanpa tanggal dan mendapat pesan bahasa mesin dari
  server, bukan petunjuk mengisi tanggal.
- **Perbaikan:** validasi form dengan pesan "Tanggal Mulai Berlaku wajib diisi." dan "Tanggal Selesai
  Berlaku tidak boleh lebih awal dari Tanggal Mulai Berlaku."; label diberi `*`; `maxLength={2000}`
  pada Tujuan Jabatan.
- **Berkas:** `master-data-job-description-view.jsx`.

---

## 3. Sebelum → sesudah (sidebar)

```text
Sebelum (Tata Kelola & Kepatuhan › Kompetensi & Kredensial)   Sesudah
  Data STR/ SIP                                                 Data STR/ SIP
  Sertifikasi Kompetensi      (tak pernah tampil)               Status Kredensial
  Persyaratan Jabatan         (tak pernah tampil)               Masa Berlaku Kewenangan
  Status Kredensial                                             Kalkulator Rapor Komposit 3 Tahun
  Masa Berlaku Kewenangan                                       Konsol Sinkronisasi SIMRS EMR
  Kalkulator Rapor Komposit 3 Tahun
  Konsol Sinkronisasi SIMRS EMR
```

Layar Uraian Tugas: modal riwayat yang gagal dimuat kini menampilkan kotak merah berisi pesan server,
bukan "Belum ada riwayat versi".

---

## 4. Uji ulang

Dijalankan 30 November 2026, frontend branch `QuilvianDevV2` basis `b71d8f095` + perubahan ini (belum di-commit).

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Audit statis ulang: impor 205 `page.jsx` menu SDM, 1.261 panggilan `InstanceAxios` dicocokkan ke rute backend, 244 pasangan izin menu dicocokkan ke katalog izin | 0 alamat salah pada berkas yang diubah, 0 izin fiktif | **PASS** — 205 menu, 205 pathname unik, 0 izin fiktif; sisa ketidakcocokan hanya salah-baca skrip yang sudah diverifikasi manual (Perencanaan Tenaga, lookup benefit, factory master data) |
| 2 | Uji browser headed `test-with-agy/scripts/pr010-1130-ui.mjs` pada build produksi :3710, seluruh `/api/v1/**` ditiru (tanpa backend, tanpa tulis DB) | 12 kasus PASS | **12/12 PASS** — A01–A02 (action-types: daftar + POST), B01–B02 (case-types: daftar + POST), C01–C07 (Uraian Tugas: daftar, riwayat `position/{id}/history` sukses & gagal, validasi tanggal M8, POST `/draft`, PUT `/{id}/draft`), D01 (sidebar: `ExitClearance:Read` menampilkan Exit Clearance Karyawan; alias lama 0). Putaran pertama C02 gagal karena selektor skrip (teks "v2" ganda), diperbaiki di skrip. Screenshot: `QuilvianSystemFrontendDev/test-with-agy/screenshots/pr010-1130/` |
| 3 | ESLint 14 berkas berubah dibanding HEAD | Tanpa temuan baru | **PASS** — 0 error, 3 warning; ketiganya sama persis di HEAD (`set-state-in-effect` ×2, `exhaustive-deps` ×1) |
| 4 | Pemeriksa CSS (`check-css-usage.mjs`) untuk 2 view berubah | 0 temuan | **PASS** — 0 temuan |
| 5 | Unit test penuh dibanding baseline HEAD (`baseline-unit-test.ps1`) | Tidak ada regresi | **PASS** — 5.797 test: 158 gagal sekarang vs 195 di HEAD; 39 lulus kembali. 2 "calon regresi" (`billing-single-payment-action` dan `bpjs-feature-deactivation`) di-skip di HEAD karena salinan HEAD tidak punya folder backend, dan gagal karena isi kode billing/`appsettings` backend — di luar pekerjaan ini. `hr-master-data-sidebar-grouping` 16/16 |
| 6 | `npm run build` | Berhasil | **PASS** — dua kali (sebelum dan sesudah M8), `✓ Compiled successfully`, exit 0 |
| 7 | Lebar ponsel 390 px | — | Tidak dijalankan: perubahan tampilan hanya kotak galat di modal yang sudah ada dan tanda `*` pada label |
| 8 | Runtime dengan backend nyata dan DB dev | — | **PASS** — lihat bagian 5 (izin pengguna 30 November 2026: "oke nyalakan backend, uji live semua menu") |

---

## 5. Uji live seluruh menu SDM dengan backend nyata (30 November 2026)

- **Lingkungan:** backend `fc474a1b` di-build ke folder sementara dan dijalankan di `https://localhost:7184`
  (DB dev `QuilvianNewDevHamzah`); frontend build produksi kode ini di `http://localhost:3000`; Chrome headed.
- **Skrip:** `QuilvianSystemFrontendDev/test-with-agy/scripts/live-1130-01-sweep.mjs` membuka setiap
  menu (hanya GET). Setiap permintaan non-GET otomatis ke backend diblokir dan dicatat — **0 diblokir**,
  jadi uji ini tidak menulis DB. Hasil per menu: `test-with-agy/screenshots/live-1130/sweep-*/sweep.jsonl`.
- **Kriteria:** FAIL bila ada 5xx, galat halaman, teks galat Axios, halaman galat, atau terlempar ke login;
  PERIKSA bila ada 4xx.

| Akun | Menu | PASS | PERIKSA | FAIL |
| --- | ---: | ---: | ---: | ---: |
| `superadmin@admin.com` (semua izin, tanpa data pegawai) | 205 | 200 | 5 | 0 |
| `hrB_penyetuju` (data pegawai + izin penuh), hanya 5 menu PERIKSA + Dashboard | 5 | 3 | 2 | 0 |

Semua 205 halaman memuat data (minimal 2 panggilan API), tidak ada yang berpindah URL, median waktu muat 2,9 detik.

| Menu | Respons | Pesan server | Penilaian |
| --- | --- | --- | --- |
| Pensiun | `409 GET …/retirements/eligible-employees` | "Usia pensiun normal rumah sakit belum ditetapkan pada Pengaturan Siklus Kepegawaian…" | **Data/konfigurasi DB dev**, bukan bug: tab Kasus Pensiun tetap jalan; isi usia pensiun di Pengaturan Lifecycle |
| Evaluasi Atasan, Sanggah Banding (superadmin) | `403 …/appraisals/my-appraisal` | "Akun Anda belum terhubung dengan data pegawai…" | Sesuai rancangan (superadmin tanpa data pegawai) |
| Hasil Penilaian, Sidang Kalibrasi (superadmin) | `403 …/appraisals/subordinates` | idem | Sesuai rancangan; dengan `hrB_penyetuju` keduanya **PASS** |
| Evaluasi Atasan, Sanggah Banding (`hrB_penyetuju`) | `404 …/appraisals/my-appraisal` | "Belum ada siklus penilaian kinerja yang sedang berjalan…" | **Data DB dev**: belum ada siklus kinerja aktif |

Catatan lingkungan (bukan menu SDM):

- Konsol setiap halaman superadmin mencatat 404 foto profil `…/uploads/users/<id>/profile-photo/…` — berkas
  tidak ada di folder `uploads` backend lokal.
- Waktu muat pertama tiga layar Penilaian Kinerja 15–35 detik (pemanasan modul saat pertama dipanggil);
  saat diulang ±3 detik.
- **Log backend:** 3 job *attendance scheduler* gagal dengan
  `HumanResource:AttendanceScheduler:SystemActorUserId belum dikonfigurasi`
  (`AttendanceSchedulerService.cs:629`). Pemrosesan presensi harian otomatis tidak berjalan selama kunci ini
  kosong di `appsettings`. Di luar lingkup dokumen ini; perlu keputusan akun sistem yang dipakai.

