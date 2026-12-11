# PLAN-REPAIR-014 — Pengembangan & Kinerja siap go-live

| Field | Nilai |
| --- | --- |
| Tanggal | 1 Desember 2026 |
| Modul | Sumber Daya Manusia › Pengembangan & Kinerja — Penilaian Kerja (8 layar `/corporate/hrd/performance/*`) dan Pendidikan & Pelatihan RS / Diklat (8 layar `/corporate/hrd/learning/*`) |
| Ditemukan saat | Uji kesiapan go-live atas permintaan pengguna ("lakukan testing pada menu Pengembangan & Kinerja, untuk kesiapan go live di gunakan client") |
| Test case | [TEST_CASE_PENGEMBANGAN_KINERJA.md](../../testing/TEST_CASE_PENGEMBANGAN_KINERJA.md) |
| Repository terdampak | QuilvianSystemFrontendDev (branch `HamzahV2`), NewQuilvianSystemBackend (branch `MHamzah`) |
| Persetujuan | Dialog 1 Des 2026: pengguna memilih seluruh rekomendasi — ubah backend untuk M1–M4, tambah penerbitan e-sertifikat (M13), build ulang dan nyalakan ulang backend :7184, uji tanpa menulis DB |
| Status | Selesai, lulus uji ulang 1 Desember 2026 (rincian bagian 4) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Siklus kinerja baru selamanya **Draf**: tidak ada aksi pindah tahap, sehingga pegawai selalu melihat "Belum ada siklus penilaian yang sedang berjalan" | P0 | Endpoint `POST cycles/{id}/transition` memakai `TransitionCycleStatusAsync` yang sudah ada; tombol per tahap di daftar siklus | ✅ |
| M2 | Sesi kalibrasi hilang setelah halaman dimuat ulang (hanya disimpan di layar), jadi tidak bisa difinalisasi | P0 | Endpoint `GET calibration/sessions?cycleId=`; layar memuat sesi dari server | ✅ |
| M3 | Finalisasi merilis **semua** lembar siklus; lembar draf atau yang belum dinilai ikut dirilis dengan skor 0 dan otomatis mendapat PIP. Kalibrasi skor bisa dipakai pada lembar apa saja; finalisasi tanpa rilis menjadi jalan buntu | P0 | Hanya lembar siap (disetujui atasan berikutnya, terkalibrasi, atau dinilai atasan tanpa atasan kedua) yang dikalibrasi dan dirilis; finalisasi ganda ditolak; sesi final bisa "Rilis Hasil" | ✅ |
| M4 | Layar Sidang Kalibrasi hanya menampilkan bawahan langsung pengguna, bukan seluruh pegawai pada siklus | P1 | Endpoint `GET calibration/appraisals?cycleId=` (izin ViewCalibration) | ✅ |
| M5 | Isian angka pecahan rusak: nilai post-test 62,5 → **100** (lulus), skor sanggahan 72,5 → **100**, skor kalibrasi 87,5 → **100**, faktor penalti 1,5 → **5**, SKP 0,5 → **5**, target/capaian 92,5 → **925** | P0 | Isian desimal `hrDecimalField` (koma/titik, 2 angka di belakang koma) di 17 isian; batas diperiksa pesan validasi, tidak dijepit diam-diam | ✅ |
| M6 | Tetapkan Sasaran: 1 sasaran berbobot 100% lolos layar, padahal backend mewajibkan 3–10 butir; siklus yang dibuka tidak terisi otomatis | P2 | Tiga baris bawaan, batas 3–10, total bobot dibulatkan 2 desimal, siklus terbuka terisi otomatis | ✅ |
| M7 | Justifikasi kalibrasi 20 karakter lolos layar, backend menolak (minimal 50) | P2 | Validasi 50 karakter dengan hitungan karakter | ✅ |
| M8 | Lembar yang dikembalikan atasan berikutnya (REVISION_REQUESTED) tampil sebagai kode mentah dan pegawai tidak punya tombol untuk mengisi ulang | P1 | Label "Perlu Revisi", catatan revisi, tombol Isi Penilaian Diri untuk status ini | ✅ |
| M9 | Teks teknis di layar: "(VR-PRF-22)", "dihitung server", "dibuat server"; tombol "Umpan Balik Sejawat" membuka "Belum tersedia di server"; pesan backend "(VR-PRF-04, PRF-B2)" tetap tampil | P4 | Teks diganti bahasa pengguna; tombol & modal yang belum berfungsi dihapus; penyaring kode `InstanceAxios` mengenali `PRF-B2`, `BEN-B3`, `LEV-W4`, `HRD-ASM-22` | ✅ |
| M10 | Semua modal form tampil 430 px, label rata tengah, dan teks pengantar modal tidak tampil (prop `message` hilang bila modal berisi form); tabel presensi terpotong | P4 | Kelas `formModal` (640 px) / `formModalWide` (880 px) di `hr-shared.module.css`, label rata kiri, teks pengantar `modalIntro` di isi modal — 28 modal | ✅ |
| M11 | Jenjang Karier, Sanggahan, dan Portofolio SKP yang dibuka tanpa izin tampil sebagai layar kosong tanpa penjelasan (SKP: daftar pegawai gagal 403) | P2 | Pesan "Anda belum punya hak …" dan panel berizin disembunyikan | ✅ |
| M12 | Tombol hero dasbor (Penilaian/Kalibrasi, Radar Sertifikat/Sesi Pelatihan) tampil walau pengguna tidak berizin | P5 | Tombol mengikuti izin | ✅ |
| M13 | e-Sertifikat Diklat tidak bisa diterbitkan dari layar mana pun (POST `certificates/issue` butuh ID peserta yang tidak pernah dikirim ke layar); terbit ganda juga tidak dicegah | P0 | Endpoint `GET training/certificates/sessions/{id}/candidates`; tab **Sertifikat** di layar Asesmen dengan tombol Terbitkan Sertifikat untuk peserta lulus; penjaga satu sertifikat per peserta dan masa berlaku 1–10 tahun | ✅ |

**Ringkasan: 13 dari 13 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Siklus tidak bisa dijalankan

- **Gejala:** K01 — siklus `PK-2027` berstatus Draf tanpa satu pun aksi; `GET appraisals/my-appraisal` menjawab 404 "Belum ada siklus penilaian kinerja yang sedang berjalan".
- **Bukti:** `test-with-agy/screenshots/pk-1201/kinerja-hrB_penyetuju/K01.png`; sapuan `sweep-hrB_penyetuju` (404 my-appraisal).
- **Penyebab:** `PerformanceCycleService.CreateCycleAsync` menyimpan `Status = "DRAFT"`, sedangkan `PerformanceAppraisalService.OpenCycleStatusPriority` hanya `ACTIVE_ASSESSMENT, CALIBRATION, GOAL_SETTING`. `TransitionCycleStatusAsync` (aturan VR-PRF-02) sudah ada tetapi tidak dipanggil endpoint mana pun. Sudah ada di HEAD.
- **Contoh di rumah sakit:** Bagian SDM membuat "Penilaian Kinerja 2027"; perawat membuka Evaluasi Kinerja dan selalu melihat "belum ada siklus", sehingga penilaian setahun tidak bisa dimulai.
- **Perbaikan:** `POST api/v1/corporate/hrd/performance/cycles/{id}/transition` body `{ newStatus }` (izin `PerformanceCycleGoal:ManageCycle`), 404 bila siklus tidak ada, 409 bila tahap tidak boleh, 400 bila tahap tidak dikenal; pesan memakai nama tahap ("Draf", "Penilaian Berjalan"). Siklus yang dibatalkan juga menjadi tidak aktif. Layar menampilkan tombol Buka Penetapan Sasaran → Buka Penilaian → Mulai Kalibrasi → Tutup Siklus dengan konfirmasi.
- **Berkas:** BE `PerformanceCyclesController.cs`, `PerformanceCycleService.cs`, `PerformanceManagementDtos.cs` (`TransitionPerformanceCycleRequestDto`); FE `performance-cycles-view.jsx`, `performance-constants.js` (`CYCLE_TRANSITIONS`, `CANCELLED`), `performance-service.js`.

### M2 — Sesi kalibrasi hilang setelah muat ulang

- **Gejala:** K14 — sesi `KAL-2027-01` tampil 1 baris, sesudah muat ulang 0 baris, tombol Finalisasi hilang.
- **Penyebab:** komentar `performance-calibration-view.jsx:6` "Daftar sesi kalibrasi belum ada di backend"; sesi disimpan di `useState`. Sudah ada di HEAD.
- **Perbaikan:** `GET calibration/sessions?cycleId=` (izin `ViewCalibration`) di `PerformanceCalibrationController`/`PerformanceCalibrationService.GetSessionsAsync`; layar memuat dan memuat ulang daftar dari server.

### M3 — Aturan rilis kalibrasi

- **Gejala:** K17 — tombol Kalibrasi Skor tampil pada lembar Draf dan "Penilaian Diri Terkirim". Di backend, `FinalizeSessionAsync` merilis semua lembar siklus (`Where(x => x.PerformanceCycleId == ...)`) lalu membuat PIP untuk setiap `FinalScore < 65` — lembar yang belum dinilai bernilai 0.
- **Penyebab:** `PerformanceCalibrationService.cs` (Finalize & OverrideScore) tanpa pemeriksaan status; finalisasi tanpa rilis tidak punya jalan rilis berikutnya. Sudah ada di HEAD.
- **Contoh di rumah sakit:** Komite memfinalisasi sesi saat 40 lembar belum dinilai kepala ruangan; ke-40 perawat itu langsung menerima nilai 0 "Sangat Kurang" dan masuk PIP 60 hari.
- **Perbaikan:** lembar "siap" = `SECOND_LINE_APPROVED`, `CALIBRATED`, atau `MANAGER_REVIEWED` bila atasan langsung tidak punya atasan aktif (mis. kepala bidang di bawah direktur). Kalibrasi skor menolak lembar belum siap dan skor di luar 0–100. Finalisasi hanya merilis lembar siap dan mengembalikan jumlahnya; sesi yang sudah final ditolak bila difinalisasi lagi tanpa rilis, dan boleh dipanggil lagi untuk merilis hasil yang tertunda (tombol **Rilis Hasil**). Sakelar rilis bawaan aktif. DTO `PerformanceAppraisalDto.IsReadyForCalibration` (tambahan) mengisi tombol layar.
- **Berkas:** BE `PerformanceCalibrationService.cs`, `IPerformanceCalibrationService.cs`, `PerformanceCalibrationController.cs`, `PerformanceManagementDtos.cs`; FE `performance-calibration-view.jsx`.

### M4 — Komite hanya melihat bawahan langsung

- **Penyebab:** layar kalibrasi memakai `GET appraisals/subordinates` (lembar dengan `FirstLineManagerId`/`SecondLineManagerId` = pengguna). Sudah ada di HEAD.
- **Perbaikan:** `GET calibration/appraisals?cycleId=` — seluruh lembar siklus dengan nama pegawai dan unit (satu kueri per tabel, tanpa N+1), diurutkan per unit; izin `ViewCalibration`.

### M5 — Isian desimal

- **Gejala:** D06 payload `score: 100` untuk ketikan 62,5 (batas lulus 75 → tercatat lulus); K22 `newFinalScore: 100` untuk 72,5; D10 `multiplierFactor: 5` untuk 1,5; D11 `skpPoints: 5` untuk 0,5; K05/K07 92,5 → 925; K16 87,5 → 100.
- **Penyebab:** `BaseInputField` `type: "number"` memakai `normalizeNumberInputValue` (`base-form-control.jsx:120-139`) yang membuang semua non-digit lalu menjepit min/max. Jebakan yang sama pernah diperbaiki di PLAN-REPAIR-011 untuk FTE. Sudah ada di HEAD.
- **Perbaikan:** `normalizeHrDecimalInput`, `hrDecimalField`, `parseHrDecimal` di `utils/hr/hr-display-utils.js` (titik di akhir dipertahankan agar "62," lalu "5" bisa diketik). Dipakai pada: target bawaan KPI, bobot & target sasaran, capaian penilaian diri, skor kalibrasi, skor sanggahan baru, nilai & batas lulus post-test, nilai lulus OSCE + skor maks/diperoleh rubrik, nilai lulus aturan wajib (2), nilai lulus sesi, nilai SKP, faktor pengali penalti, SKP sertifikat. Base component tidak diubah.

### M6–M12 — Validasi, status, teks, tampilan, izin

- M6 `KpiGoalFormModal.jsx`: `MIN_GOALS=3`, `MAX_GOALS=10`, tiga baris bawaan, tombol Hapus/Tambah mengikuti batas; siklus efektif `form.performanceCycleId || defaultCycleId`; layar siklus memilih siklus `GOAL_SETTING/ACTIVE_ASSESSMENT` sebagai bawaan.
- M7 `CalibrationJustificationModal.jsx`: minimal 50 karakter, pesan menyebut jumlah karakter saat ini.
- M8 `performance-appraisals-view.jsx` + `APPRAISAL_STATUS.REVISION_REQUESTED`.
- M9 teks di `performance-appraisals-view.jsx`, `performance-calibration-view.jsx`, `TrainingBondContractModal.jsx`; `PeerReviewFeedbackModal.jsx` dihapus (tidak dipakai di tempat lain); `utils/hr/internal-rule-code-utils.js` pola `[A-Z]{3}-[BW]\d+` dan `HRD-ASM-\d+`.
- M10 `hr-shared.module.css` (`formModal`, `formModalWide`, `modalIntro`, rata kiri hanya di dalam kelas modal tersebut) — dipasang di 28 modal pada 16 layar. Aturan bawaan `.region-confirm-modal p` (330 px, rata tengah) ditimpa hanya di modal form lewat kelas ganda. Kartu sebaran nilai di Sidang Kalibrasi dan Hasil Penilaian memakai `minWidth={200}` agar label "Sangat Baik/Kurang" tidak terpotong per suku kata (sudah ada di HEAD).
- M11 `clinical-ladder-view.jsx`, `performance-disputes-view.jsx`, `skp-tracker-view.jsx`, `performance-calibration-view.jsx`.
- M12 `performance-dashboard-view.jsx`, `learning-dashboard-view.jsx`.

### M13 — Penerbitan e-sertifikat

- **Gejala:** D07 — tidak ada tombol terbit di layar Sesi, Asesmen, maupun Registri; `POST training/certificates/issue` tidak dipanggil frontend mana pun. Menyelesaikan sesi juga tidak menerbitkan sertifikat.
- **Penyebab:** `IssueCertificateRequestDto.TrainingParticipantId` wajib, sedangkan DTO presensi/post-test/OSCE tidak membawa ID peserta. `IssueCertificateAsync` tidak mencegah terbit ganda. Sudah ada di HEAD.
- **Contoh di rumah sakit:** 30 perawat lulus post-test BHD, tetapi tidak satu pun sertifikat terbit; radar kedaluwarsa dan syarat kredensial tetap kosong.
- **Perbaikan:** `GET training/certificates/sessions/{sessionId}/candidates` (izin `TrainingCertificate:Read`) → `TrainingCertificateCandidateDto` (ID peserta, status lulus dengan aturan yang sama dengan penerbitan, nilai terbaik, sertifikat yang sudah ada). Tab **Sertifikat** di layar Asesmen: tombol Terbitkan Sertifikat hanya untuk peserta lulus yang belum bersertifikat (izin `TrainingCertificate:Issue`), isian masa berlaku (bawaan 2 tahun), SKP (bawaan 2), penerbit. Backend menolak sertifikat kedua untuk peserta yang sama dan masa berlaku di luar 1–10 tahun.
- **Berkas:** BE `TrainingCertificatesController.cs`, `TrainingCertificationService.cs`, `ITrainingCertificationService.cs`, `TrainingCertificationDtos.cs`; FE `training-assessments-view.jsx`, `learning-service.js`, `learning-constants.js` (`issueCertificate`).

---

## 3. Sebelum → sesudah

```text
Sebelum (Sasaran Kinerja)                         Sesudah
PK-2027 | ... | Draf | Aktif                      PK-2027 | ... | Draf | Aktif | [Buka Penetapan Sasaran]
(tidak ada aksi; siklus tidak pernah berjalan)    → Penetapan Sasaran [Buka Penilaian] → Penilaian Berjalan
                                                  [Mulai Kalibrasi] → Kalibrasi [Tutup Siklus] → Ditutup

Sebelum (Sidang Kalibrasi)                        Sesudah
Sesi hanya tampil sampai halaman dimuat ulang     Sesi Kalibrasi (dari server): KAL-2027-01 | Terjadwal | [Finalisasi]
Daftar = bawahan langsung saya                    sesudah final: Difinalisasi | [Rilis Hasil]
[Kalibrasi Skor] di semua baris                   Penilaian pada Siklus Ini: seluruh pegawai, "2 lembar siap"
                                                  [Kalibrasi Skor] hanya pada lembar siap

Sebelum (Asesmen, nilai 62,5)                     Sesudah
Nilai: [100]  → tersimpan Lulus                   Nilai: [62.5] → tersimpan 62,5 (Belum Lulus, batas 75)
Tab: Post-Test | OSCE                             Tab: Post-Test | OSCE | Sertifikat → [Terbitkan Sertifikat]

Sebelum (modal form)                              Sesudah
|  430 px, label rata tengah, teks pengantar |    |  640/880 px, label rata kiri,                         |
|  tidak tampil                               |    |  teks pengantar dengan contoh rumah sakit             |
```

---

## 4. Uji ulang

Lingkungan: frontend build produksi (standalone) di `:3000`, backend build scratch `%TEMP%\qbe-pk-1201` di `:7184` (DB dev bersama), Chrome headed CDP 9344, akun `hrB_penyetuju`. Semua POST di browser dicegat (tidak menulis DB); uji API memakai ID acak sehingga ditolak sebelum penyimpanan.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Kasus yang tadi gagal (K01, K04–K07, K09, K13–K17, K22, D06, D07, D10, D11; IZ-L-7/8/16) | PASS | Semua PASS |
| 2 | Seluruh skrip alur `pk-1201-03-kinerja` (24 kasus, termasuk K24 lebar modal) dan `pk-1201-04-diklat` (12 kasus) | PASS | 24/24 dan 12/12 PASS |
| 3 | Uji API backend tanpa tulis DB `pk-1201-06-api` | PASS | 11/11 PASS (endpoint baru M1, M2, M4, M13 menjawab; validasi 50 karakter & 3–10 butir aktif) |
| 4 | Sapuan P0 16 layar (2 akun) + izin 3 akun + lebar 390 px | Tanpa galat | Sapuan 0 FAIL (superadmin 23 PASS/5 PERIKSA, pegawai 26 PASS/2 PERIKSA — PERIKSA = tanpa data pegawai / belum ada siklus); izin 17/17, 17/17, sidebar 16/16; ponsel 16/16 |
| 4a | DB dev tidak tertulis | Jumlah baris tetap | 18 tabel modul sama sebelum & sesudah uji |
| 5 | ESLint berkas berubah | 0 error/warning | 0 masalah (31 berkas) |
| 6 | Pemeriksa CSS berkas JSX berubah | 0 temuan | 0 temuan (24 berkas) |
| 7 | Unit test dibanding HEAD | Tidak ada regresi | Sekarang 158 gagal, HEAD 195 gagal, 39 kini lulus; 2 "calon regresi" adalah test yang di-SKIP di salinan HEAD karena folder backend tidak ada (`billing-single-payment-action.test.mjs:416`, kontrak `EnableBpjsInPayroll`) — di luar menu ini |
| 8 | `npm run build` | Berhasil | Compiled successfully, exit 0 |
| 9 | Build backend ke folder scratch | Berhasil | Build succeeded (13 m 29 d), 0 error |
