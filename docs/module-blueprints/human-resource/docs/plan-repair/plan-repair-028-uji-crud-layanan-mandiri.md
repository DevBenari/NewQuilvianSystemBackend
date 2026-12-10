# PLAN-REPAIR-028 — Uji CRUD nyata seluruh menu Layanan Mandiri + data persetujuan

| Field | Nilai |
| --- | --- |
| Tanggal | 9 Desember 2026 |
| Modul | Human Resource — panel "Layanan Saya" (Layanan Mandiri Pegawai) beserta layar persetujuan atasan/SDM |
| Ditemukan saat | Permintaan pengguna: "lakukan testing semua menu yang ada di layanan mandiri dan lakukan crud, persiapkan data (relasi atasan, untuk approval dan lain-lain)" |
| Planning asal | — (lanjutan [PLAN-REPAIR-025](plan-repair-025-uji-ulang-panel-layanan-saya.md) yang hanya menguji tampilan, dan [PLAN-REPAIR-027](plan-repair-027-koreksi-presensi-lengkapi-dan-unggah-bukti.md)) |
| Repository terdampak | NewQuilvianSystemBackend |
| Status | Selesai — M1–M14 diperbaiki dan lulus uji ulang live (3 putaran). Putaran 1–2 + M9/M12/M13 di-commit pengguna (`0f19a81c`, FE `5d4497820`); M14 belum di-commit. M9 opsi B, M12 opsi B, M13 opsi A disetujui pengguna 9 Des 2026 ("saya ikuti rekomendasi") |
| Alur | Testing (CRUD nyata di DB dev) → Masalah → Plan & Repair → Implementasi → Testing ulang |

Berbeda dengan uji sebelumnya (POST dicegat/tiruan), uji ini **menulis data nyata ke DB dev** lewat API aplikasi dan
layar, atas izin pengguna. Persona: **Novi** (Perawat Rawat Inap, pemohon), **Endang** (Kepala Ruangan, atasan langsung
Novi), **Hartini** (Kepala Bagian SDM, atasan Yudha & tahap SDM), **Yudha** (Staf Adm. Kepegawaian), **Dewi** (perawat
tanpa atasan — kasus negatif dan rekan tukar shift). Superadmin hanya dipakai untuk menyiapkan data master.

---

## 1. Data yang disiapkan (lewat API aplikasi, superadmin)

Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/lms-1209-01-siapkan-data.mjs` (idempoten); ID tercatat di
`lms-1209-data.json` → `created`.

| Data | Sebelum | Sesudah | Alasan |
| --- | --- | --- | --- |
| Relasi atasan langsung | Novi→Endang, Yudha→Hartini sudah ada; Dewi tanpa atasan | Dibiarkan (Dewi dipakai untuk kasus "belum punya atasan") | Persetujuan tingkat atasan |
| Hak atasan jabatan **Keperawatan / Kepala Ruangan** | 13 izin (hanya hak pegawai) | 42 izin: Kotak Persetujuan (lihat, setujui, tolak, kembalikan), dispensasi, izin pulang cepat, dinas luar, lembur (persetujuan + SPKL), pendaftaran pelatihan, penilaian bawahan, restitusi tahap atasan, lihat cuti, panggilan kembali cuti (buat/lihat) | Hak dasar ESS sengaja tidak memuat aksi atasan (`EmployeeSelfServiceBaseline`); tanpa ini Endang tidak bisa menyetujui apa pun |
| Hak **Human Resource / Kepala Bagian SDM** | 814 izin | 820: nilai atasan + seluruh tahap restitusi (atasan, review SDM, final, tolak) | Hartini = atasan Yudha dan pemutus SDM |
| Definisi workflow | Hanya `SCHEDULE_CHANGE_REQUEST` | + `LEAVE_REQUEST`, `LEAVE_CANCELLATION`, `ATTENDANCE_CORRECTION`, `SHIFT_SWAP_REQUEST` (1 tahap atasan langsung), `RESIGNATION_REQUEST` (atasan → Kepala Bagian SDM), `PROFILE_CHANGE` (Kepala Bagian SDM, **tipe Verification**) | Kode modul mencari definisi ini; tanpa definisi, Kirim selalu 404 |
| Alasan penolakan | 0 untuk jenis ESS | 15 (2–3 per jenis: cuti, pembatalan cuti, koreksi, tukar shift, perubahan jadwal, pengunduran diri, perubahan data) | Tombol Tolak di Kotak Persetujuan wajib memilih alasan (VR-WF-26); tanpa master, atasan tidak bisa menolak |
| Katalog Surat & Layanan HR | 0 kategori, 0 jenis | 2 kategori, 4 jenis (SK Aktif, SK Masa Kerja, SK Penghasilan, Salinan SK/Kontrak) terhubung jenis surat yang sudah ada | Pegawai tidak bisa memilih layanan |

## 2. Hasil uji putaran awal

| Kelompok (skrip) | Kasus | PASS | Masalah aplikasi | Catatan |
| --- | ---: | ---: | --- | --- |
| Kehadiran (`lms-1209-10`) | 25 | 21 | M9, M10 | Koreksi presensi C/R/U/D/kirim/setujui; dispensasi; izin pulang cepat; dinas luar + lampiran. 2 FAIL karena skrip (nama kolom catatan revisi), 1 sesuai desain (izin pulang cepat hanya untuk tanggal yang sudah punya rekap, VR-PK-32) |
| Jadwal (`lms-1209-11`) | 16 | 16 | — | Perubahan jadwal termasuk kembalikan-untuk-revisi lalu ajukan ulang; tukar shift sampai jadwal benar-benar tertukar (Novi libur, Dewi masuk 19 Des) |
| Cuti (`lms-1209-12`) | 13 | 12 | **M1** | Diajukan → saldo ditahan 3 → disetujui (terpakai 3); ditarik; ditolak dengan alasan. Pembatalan cuti disetujui tetapi tidak diterapkan |
| Gaji & data (`lms-1209-13`, `-14`) | 26 | 18 | **M2, M3, M4, M5, M11** | Slip gaji kosong (belum ada payroll run rilis — data); pengunduran diri: Endang setuju → Hartini tolak (sengaja tidak disetujui penuh) |
| Kinerja, diklat, K3 (`lms-1209-15`) | 14 | 11 | **M6** | Daftar pelatihan atasan → diklat disetujui; pengaduan dimediasi selesai; lapor pajanan CITO masuk antrean K3 |
| Lembur (`lms-1209-16`) | 6 | 2 | **M7, M12** | SPKL dibuat & dibatalkan atasan; pegawai tidak melihat SPKL; realisasi lembur darurat gagal |
| Panggilan kembali cuti (`lms-1209-17`) | 3 | 0 | **M8** | Panggilan tidak bisa dibuat |
| Browser Presensi Saya (`lms-1209-21`) | 3 | 1 | **M9** | Absen pulang nyata 17.00 berhasil, rekap tidak ikut berubah |

## 3. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Pembatalan cuti yang sudah disetujui atasan tidak berpengaruh: saldo tidak kembali, tanggal cuti tetap | P1 | Terapkan pembatalan langsung bila cuti belum dijalankan | ✅ |
| M2 | Restitusi: "Setujui (atasan)" selalu gagal 409 "merujuk data lain yang tidak ada" | P1 | Simpan ID pegawai pemutus, bukan ID akun | ✅ |
| M3 | Restitusi: review SDM/persetujuan final pada status yang salah → 500 | P3 | 409 dengan pesan layanan | ✅ |
| M4 | Tambah anggota keluarga gagal: 500 bila tanggal tanpa zona; 409 bagi pegawai yang belum punya kepesertaan benefit (58/63) | P1 | Tanggal ke UTC; kepesertaan induk memakai paket bawaan | ✅ |
| M5 | Bagian SDM tidak bisa membuka antrean tiket Surat & Layanan HR maupun mengelola katalognya (403) | P1 | Hapus `[Authorize(Roles=…)]`; hak lewat izin jabatan | ✅ |
| M6 | Evaluasi Kinerja: "Kirim penilaian mandiri" pertama kali selalu gagal 409 | P1 | Jangan ubah status entitas baru menjadi Modified | ✅ |
| M7 | Lembur Saya: SPKL dari atasan tidak pernah tampil bagi pegawai | P1 | Saring dengan ID profil pegawai, bukan ID akun | ✅ |
| M8 | Panggilan Kembali Cuti tidak bisa dibuat (409) | P1 | Simpan ID profil pegawai pemanggil | ✅ |
| M9 | Koreksi presensi disetujui saat shift berjalan → absen pulang sesudahnya tidak pernah masuk rekap; hari itu terkunci "Belum Lengkap", kartu menampilkan jam mentah | P1 | Opsi B: prosesor menghitung rekap ber-koreksi jam dengan jam koreksi dipertahankan; koreksi memicu hitung ulang; kartu memakai jam rekap | ✅ |
| M10 | Izin Pulang Cepat & Dinas Luar mencatat penyetuju dari isian klien (VR-PK-36 dilanggar) | P2 | Penyetuju = profil akun login | ✅ |
| M11 | Perubahan data yang disetujui lewat tahap bertipe "Approval" macet di "Disetujui", tidak diterapkan, dan memblokir pengajuan berikutnya | P2 | Konfigurasi diperbaiki (tahap Verification); data uji Novi `EPC-RSMMC-20261209-0002` dibatalkan via SQL atas izin pengguna | ✅ data |
| M12 | Realisasi lembur (darurat CITO maupun dari SPKL) selalu gagal 409 | P1 | Opsi B tanpa migrasi: realisasi ditautkan ke permohonan lembur hasil SPKL (dibuat bila belum ada) atau permohonan darurat baru; realisasi ganda ditolak | ✅ |
| M13 | Panggilan kembali yang dibuat di layar SDM tidak pernah muncul di menu pegawai "Panggilan Kembali Cuti" | P1 | Opsi A tanpa migrasi: tiket SDM yang disetujui diturunkan ke catatan menu pegawai (saat disetujui & saat menu dibuka) | ✅ |
| M14 | Absen masuk dijawab 500 bila pemrosesan rekap gagal (mis. bentrok transaksi dengan worker), walau log absen sudah tersimpan | P2 | Saat rollback, entri segmen/pengecualian dilepas sebelum rekap | ✅ |

## 4. Rincian

### M1 — Pembatalan cuti disetujui tetapi tidak diterapkan

- **Gejala:** Novi membatalkan 24 Des dari cuti 22–24 Des; Endang menyetujui di Kotak Persetujuan. Pembatalan
  `LCN-20261209093449-C0F24FA7` berstatus `Approved`, `appliedAt = null`, cuti tetap 22–24 Des (3 hari), saldo tetap
  terpakai 3.
- **Penyebab:** sesudah workflow selesai, `LeaveCancellationWorkflowLifecycleService` memanggil
  `LeaveExecutionProcessorService.ApplyApprovedCancellationAsync` → `ReverseAsync`, yang mensyaratkan
  `TrxLeaveExecution`. Catatan eksekusi baru dibuat pada hari cuti dimulai (`StartDate <= asOfDate`), jadi untuk cuti
  yang belum berjalan — kasus paling umum — penerapan gagal "Leave execution tidak ditemukan" dan hanya disimpan sebagai
  peringatan (tidak tampil ke pengguna).
- **Perbaikan:** `ApplyApprovedCancellationAsync` memeriksa keberadaan eksekusi; bila belum ada →
  `ApplyCancellationBeforeExecutionAsync` (baru): saldo dikembalikan lewat `LeaveExecutionBalanceService.RestoreAsync`
  (jalur yang sama dengan reversal), pembatalan seluruh rentang → cuti `Cancelled`, sebagian → tanggal selesai
  dipendekkan dan hari dikurangi; shift roster bertanda cuti pada tanggal yang dibatalkan kembali `Scheduled`.

### M2, M3 — Restitusi tahap atasan/SDM

- **Bukti:** `approve-supervisor` → 409; log: `FK_TrxEmployeeRestitutionClaim_MstEmployee_SupervisorId`. Lalu
  `review-hr`/`approve-final` → 500 `InvalidOperationException: … berstatus Submitted (harus 'SupervisorApproved')`.
- **Penyebab:** `RestitutionClaimService` mengisi `SupervisorId`/`HrReviewerId`/`FinalApproverId` (FK ke
  `MstEmployee`) dengan ID akun; anti-self-approval membandingkan `claim.EmployeeId` dengan ID akun (selalu beda).
  Controller tidak menangkap `InvalidOperationException`.
- **Perbaikan:** `ResolveActorEmployeeIdAsync` (ID pegawai akun pemutus; null bila akun tanpa data pegawai), dipakai
  untuk ketiga kolom dan anti-self-approval. Controller `DecideAsync`: `InvalidOperationException` → 409,
  `KeyNotFoundException` → 404.

### M4 — Tanggal lahir tanggungan

- **Bukti:** `POST …/dependents/my-family` dengan `birthDate: "2020-07-05T00:00:00"` → 500 `Cannot write DateTime with
  Kind=Unspecified`. Layar mengirim `toISOString()` (UTC) sehingga dari layar tidak gagal; klien lain (mobile/integrasi)
  akan gagal.
- **Perbaikan:** `BenefitEnrollmentService` — `BirthDate` dan `StudentVerificationExpiryDate` lewat `AppDateTimeHelper.ToUtc`.

### M5 — Antrean tiket Surat & Layanan HR 403

- **Bukti:** Hartini (`HrServiceTicket: Read/Assign/Process`) → `GET …/services/tickets/queue` 403 tanpa isi.
- **Penyebab:** `HrServiceTicketController` berkelas `[Authorize(Roles = "SuperAdmin,HRAdmin,HRManager,HRStaff")]` dan
  tujuh aksi `HrServiceCatalogController` ber-`[Authorize(Roles=…)]`. Petugas SDM diatur per Departemen × Jabatan; di DB dev
  peran Identity HR hanya dipegang 2 akun lama. Tiket pegawai (TKT-202612-00001) tidak pernah bisa diproses.
- **Perbaikan:** atribut peran dihapus; `AccessPermission` tiap aksi tetap berlaku.

### M6 — Evaluasi Kinerja: kirim penilaian mandiri pertama

- **Bukti:** `POST …/appraisals/self-submit` → 409; log `FK_HrdPerformanceAppraisalDetail_HrdPerformanceAppraisal`.
- **Penyebab:** `PerformanceAppraisalService.SubmitSelfAppraisalAsync` membuat lembar baru (`AddAsync` → Added) lalu di
  akhir memanggil `_uow.Update(appraisal)` → EF mengubahnya menjadi Modified, induk tidak di-INSERT, detail gagal FK.
  Uji sebelumnya hanya membuka lembar (GET), tidak pernah mengirim.
- **Perbaikan:** `Update()` hanya untuk lembar yang sudah ada.

### M7, M12 — Lembur Saya

- **M7 bukti:** SPKL `SPKL/2026/12/0001` dibuat Endang untuk Novi; `GET overtime/plans/my` (Novi) → 0.
  **Penyebab:** `OvertimePlanEssController.GetMyPlans` mengirim ID akun ke `GetMyPlansAsync(workforceProfileId, …)`.
  **Perbaikan:** pakai `User.GetWorkforceProfileId()`.
- **M12 bukti:** `POST overtime/realizations` (kategori `EmergencyCito`, tanpa SPKL) → 409
  `FK_TrxOvertimeRealization_WfpOvertimeRequest_OvertimeRequestId`. **Penyebab:** `OvertimeRealizationService` mengisi
  `OvertimeRequestId = command.OvertimePlanId ?? Guid.Empty`, padahal kolom itu FK wajib ke `WfpOvertimeRequest`
  (bukan ke SPKL `TrxOvertimePlan`). Realisasi darurat tidak punya permohonan; realisasi dari SPKL memakai ID rencana di
  kolom permohonan. **Tidak diubah:** perlu keputusan — (A) kolom dijadikan nullable + kolom `OvertimePlanId` (migrasi),
  atau (B) realisasi membuat/menautkan `WfpOvertimeRequest` per pegawai dari SPKL (generate-requests) dan permohonan
  darurat. Rekomendasi: **B** tanpa migrasi bila `generate-requests` sudah dipakai alur SPKL.

### M8 — Panggilan Kembali Cuti

- **Bukti:** `POST …/leave/recalls` → 409; log `FK_TrxLeaveRecallRequest_MstWorkforceProfile_RequestedByHeadUn…`.
- **Penyebab:** `LeaveRecallWorkflowService` mengisi `RequestedByHeadUnitId` dan `ApprovedByHrManagerId` (FK ke
  `MstWorkforceProfile`) dengan ID akun.
- **Perbaikan:** `ResolveActorWorkforceProfileIdAsync`; pemanggil tanpa data pegawai → 422 dengan pesan jelas.
- **Penyebab kedua (ditemukan saat menyiapkan uji ulang):** `LeaveRecallWorkflowController.Approve/Reject` hanya
  meneruskan `isHrManager = true` bila akun memegang peran Identity `HRManager` atau klaim `permission`, padahal hak
  sudah dijaga `[AccessPermission("LeaveRecall","Approve")]`. Kepala Bagian SDM tidak punya peran itu → persetujuan
  selalu ditolak layanan. **Perbaikan:** `isHrManager = true` (izin jabatan sudah diperiksa filter).

### M13 — Dua model panggilan kembali cuti

- **Penyebab:** layar SDM (`leave-service.js` → `POST/approve …/leave/recalls`) memakai `LeaveRecallWorkflowService`
  dan tabel `TrxLeaveRecallRequest`; menu pegawai (`LeaveReturnToWorkController`) memakai `LeaveRecallService` dan tabel
  `TrxLeaveRecall` (dibuat lewat `…/leave/recalls/lifecycle` + workflow `LEAVE_RECALL`, yang tidak dipakai layar mana pun
  dan definisinya tidak ada di DB dev). Panggilan dari SDM tidak pernah sampai ke pegawai untuk dikonfirmasi.
- **Pilihan:** (A) menu pegawai membaca `TrxLeaveRecallRequest` yang sudah disetujui SDM dan konfirmasi menulis ke sana
  **(direkomendasikan — satu sumber, sesuai layar SDM yang ada)**; (B) layar SDM dipindah ke jalur lifecycle + workflow
  `LEAVE_RECALL`.

### M9 — Kartu hari ini sesudah koreksi presensi

- **Bukti:** `att`/screenshot `test-with-agy/screenshots/lms-1209/21-presensi/PR-01.png` — koreksi jam masuk 07.55
  diterapkan (`firstCheckInAt = 00:55Z`), tetapi kartu menampilkan "Jam Masuk 13.59" dan "Status Kehadiran: Data belum
  lengkap" sementara pita atas "Sedang Bekerja".
- **Penyebab:** (1) kartu memakai `capture-status.lastCheckInAt` (log mentah), bukan jam rekap yang sudah dikoreksi;
  (2) `AttendanceCorrectionWorkflowLifecycleService.ResolveAttendanceStatus` menghitung ulang status tanpa logika
  "masih dalam shift" (`IsAwaitingCheckOut`, PLAN-REPAIR-026 T1), sehingga `HasMissingPunch` → `Incomplete`.
- **Absen pulang nyata sesudahnya** (17.00.44 WIB, `PR-02` PASS): log absen tercatat, tetapi rekap 9 Des tetap
  `firstCheckInAt 07.55`, `lastCheckOutAt null`, `Incomplete`, `isEarlyLeave true` (`PR-03` FAIL). Kartu menampilkan
  "Selesai · Masuk 13.59 · Pulang 17.00 · Data belum lengkap", dan banner "Lengkapi" tidak memuat 9 Des karena hanya
  menyaring `IncompletePunch`.
- **Penyebab tambahan:** `AttendanceProcessingService.cs:655` melewati rekap ber-`IsCorrected` ("agar hasil koreksi tidak
  tertimpa"), sehingga absen sesudah koreksi tidak pernah masuk rekap. Rekap hari itu terkunci Belum Lengkap sampai
  pegawai mengajukan koreksi kedua.
- **Prioritas dinaikkan ke P1. Belum diubah — perlu keputusan:**
  - **A.** Koreksi untuk hari berjalan baru boleh diajukan/diterapkan sesudah jam pulang jadwal (sederhana; pegawai yang
    lupa absen masuk menunggu sampai shift selesai).
  - **B. (direkomendasikan)** Prosesor tetap menghitung rekap ber-koreksi tetapi hanya menimpa ruas yang **tidak**
    dikoreksi (mis. jam pulang dari absen nyata), dan kartu hari ini memakai jam rekap bila rekap sudah dikoreksi.
    Perilaku ini sama dengan harapan pegawai: koreksi jam masuk tidak menghapus absen pulang.

### M10 — Penyetuju izin pulang cepat & dinas luar

- **Penyebab:** `EarlyLeavePermissionService.ApproveAsync/RejectAsync` menulis `ApprovedByWorkforceId =
  request.ApproverWorkforceProfileId`; `OfficialDutyRequestService` mendahulukan nilai klien. Komentar VR-PK-36 di file yang
  sama mewajibkan identitas dari akun login. (Kewenangan "Kepala Unit/HR" sesuai HRD-DEC-256 tidak diubah.)
- **Perbaikan:** penyetuju = `Users.WorkforceProfileId` akun login; isian klien diabaikan.

### M11 — Perubahan data macet

- **Penyebab:** `WorkflowReferenceLifecycleService` hanya membuka status `UnderVerification` bila tahap berjalan bertipe
  `Verification`. Definisi awal saya bertipe `Approval` → persetujuan langsung `Approved`, detail wajib-verifikasi tetap
  `Pending`, penerapan otomatis gagal "Detail … belum berstatus Verified", dan aturan "satu permohonan aktif" memblokir
  pengajuan baru (409).
- **Tindakan:** tahap `PROFILE_CHANGE` diubah ke `Verification`; uji ulang dengan Yudha 3/3 PASS (verifikasi SDM →
  setujui → otomatis diterapkan, WhatsApp berubah). Data uji Novi `EPC-RSMMC-20261209-0002` tetap `Approved` tanpa jalur
  keluar di aplikasi — **perlu dibersihkan** (menunggu izin pengguna).

## 5. Uji ulang

Atas izin pengguna, backend :7184 dihentikan (build sesi sebelumnya `%TEMP%\qbe-att-1209e`) lalu dijalankan dari
build perbaikan (`dotnet build -p:OutDir=…`, 0 error). QBE strict pada 12 berkas yang berubah: PASS (0 temuan).
Skrip: `lms-1209-30-uji-ulang.mjs`, `lms-1209-31-uji-m10.mjs`, `lms-1209-32-lembur-browser.mjs`.

### Putaran 1 (build `%TEMP%\qbe-lms-1209b`)

| Kasus | Hasil | Keterangan |
| --- | :---: | --- |
| RT-M3 review SDM sebelum atasan | PASS | 409 dengan pesan layanan (dulu 500) |
| RT-M5 antrean tiket Surat HR | PASS | Hartini membuka antrean, menugaskan Yudha; Yudha memproses → selesai; Novi melihat "Resolved" |
| RT-M6 penilaian kinerja | PASS | Kirim mandiri → `SELF_SUBMITTED`; Endang menilai → `MANAGER_REVIEWED`. Tanggapan pegawai ditolak "baru setelah kalibrasi" — aturan bisnis, bukan bug |
| RT-M7 SPKL di Lembur Saya | PASS | API "rencana saya" memuat SPKL Endang; browser tab Riwayat SPKL memuat `SPKL/2026/12/0002` |
| RT-M8 panggilan kembali | PASS | Endang membuat, Hartini menyetujui (saldo dipulihkan). Pegawai belum melihatnya — M13 |
| RT-M10 penyetuju dinas luar | PASS | Isian penyetuju = Hartini, tercatat Endang (akun login) |
| RT-M1a/b pembatalan cuti | FAIL | `RestoreAsync` 409: `SourceType` = "LeaveRequestRestore" + akhiran saya (`CANCELLATION-<guid>`) > 50 karakter |
| RT-M2 restitusi | FAIL sebagian | Tahap atasan lulus (tercatat Endang). Tahap SDM 409 FK `…AspNetUsers_HrReviewerId`: ternyata hanya `SupervisorId` yang ber-FK ke `MstEmployee`; `HrReviewerId`/`FinalApproverId` ber-FK ke akun |
| RT-M4 tanggungan | FAIL | Tanggal sudah benar, lalu 409 FK `…MstBenefitPlan_BenefitPlanId`: layanan membuat kepesertaan induk tanpa paket. Hanya 5/63 pegawai punya kepesertaan → dari layar pun tambah tanggungan gagal bagi hampir semua pegawai |

### Putaran 2 (build `%TEMP%\qbe-lms-1209c`)

Perbaikan: akhiran sumber `CANCEL-yyyyMMdd` (M1); `HrReviewerId`/`FinalApproverId` kembali ID akun, anti-self-approval
tetap membandingkan ID pegawai (M2); kepesertaan induk memakai paket benefit bawaan aktif, atau 400 dengan pesan
"hubungi Bagian SDM" bila belum ditetapkan (M4) + data: paket "Fasilitas Berobat Staf RS" (PKT-RS-STAF) ditetapkan
sebagai bawaan.

| Kasus | Hasil | Keterangan |
| --- | :---: | --- |
| RT-M1a2 pembatalan penuh 30–31 Des (macet sejak putaran 1) diterapkan SDM | PASS | Cuti `Cancelled`, pembatalan `Applied`, saldo 7 → 9 |
| RT-M1b2 cuti 28–29 Des, batal mulai 29 Des disetujui atasan | PASS | Otomatis diterapkan saat disetujui: cuti 28–28 Des (1 hari), saldo 7 → 8; layar Pembatalan Cuti "Saldo Dikembalikan" |
| RT-M2 restitusi SDM → final | PASS | Review SDM & final 200, status `QueuedForPayroll`, kuota kacamata 1.000.000 → 550.000 |
| RT-M4 tambah anak + verifikasi | PASS | 201 dengan tanggal tanpa zona; kepesertaan induk memakai paket bawaan; Hartini memverifikasi |
| Browser (Novi): Cuti Saya, Pembatalan Cuti, Klaim Restitusi, Keluarga & Tanggungan, Surat & Layanan HR, Lembur Saya, Evaluasi Kinerja | PASS | Tanpa 4xx/5xx/galat konsol; data uji tampil |

Catatan data uji: cuti 22–24 Des berstatus `Recalled` karena uji M8 memanggil kembali Novi mulai 23 Des, sehingga
pembatalan 24 Des (`LCN-20261209093449-C0F24FA7`) tetap `Approved` dan kini ditolak dengan pesan jelas (cuti bukan lagi
`Approved`). Uji M1 memakai dua cuti baru.

**Status:** M1–M8 dan M10 selesai di source dan lulus uji ulang live (belum di-commit). M9, M12, M13 menunggu
keputusan pengguna. Backend :7184 berjalan dari `%TEMP%\qbe-lms-1209c`.

### Putaran 3 — M9, M12, M13, M14 (10 Des 2026)

Keputusan pengguna 9 Des 2026 malam: "perbaiki semua masalah tersebut … saya ikuti rekomendasi yang anda berikan".

**Perubahan**

| Masalah | Berkas | Isi |
| --- | --- | --- |
| M9 | `AttendanceProcessingService.cs` | Rekap `IsCorrected` tidak lagi dilewati bila koreksinya hanya `FirstCheckInAt`/`LastCheckOutAt`: `LoadCorrectionTimeOverlayAsync` membaca jam yang sudah diterapkan, `ApplyCorrectionTimeOverlay` mengganti jam pasangan log mesin (objek pengganti tidak dilacak EF; log asli tidak diubah), lalu aturan biasa menghitung terlambat/pulang cepat/"menunggu absen pulang". Koreksi ruas lain tetap dilindungi (dilewati seperti dulu). Segmen tidak ditautkan ke log bila jam berasal dari koreksi tanpa log |
| M9 | `AttendanceCorrectionWorkflowLifecycleService.cs` | Sesudah koreksi jam diterapkan → `ProcessSingleAsync(ForceReprocess)` (gagal hitung ulang hanya dicatat; koreksi sudah tersimpan) |
| M9 | `AttendanceSelfServiceCaptureService.cs`, DTO, FE `use-attendance-capture.jsx` | capture-status menambah `isAttendanceCorrected`, `attendanceFirstCheckInAt`, `attendanceLastCheckOutAt`; kartu hari ini memakai jam rekap bila rekap hari ini dikoreksi |
| M12 | `OvertimeRealizationService.cs` | `ResolveBackingRequestAsync` dalam transaksi + kunci nomor `OTR-yyyyMMdd-NNNNN` (sama dengan generate SPKL): SPKL → permohonan dari detail SPKL pegawai (dibuat bila belum ada); darurat → permohonan bersumber `Emergency`. Realisasi aktif ganda untuk satu permohonan ditolak 409; versi naik bila realisasi lama ditolak/dibatalkan |
| M13 | `LeaveRecallEmployeeProjection.cs` (baru), `LeaveRecallWorkflowService.cs`, `LeaveRecallService.cs` | Tiket `TrxLeaveRecallRequest` berstatus `ApprovedByHrManager` diturunkan menjadi `TrxLeaveRecall` bernomor sama, status `Applied` (saldo & shift sudah diproses saat persetujuan SDM), saat persetujuan dan saat pegawai membuka menu (mencakup tiket lama). Idempoten per nomor |
| M14 | `AttendanceProcessingService.DetachChangedEntries` | Rekap dilepas paling akhir |

**Hasil** (skrip `lms-1209-34-uji-m9-m12-m13.mjs`; backend dari build pengguna `bin\Debug` 11.03 disalin ke `%TEMP%\qbe-lms-1210a`)

| Kasus | Hasil | Keterangan |
| --- | :---: | --- |
| RT-M13a panggilan 23 Des (disetujui kemarin) tampil di menu pegawai | PASS | `RCL-20261209-17C5DEF2` Applied, aksi Konfirmasi tersedia |
| RT-M13b Novi konfirmasi masuk 23 Des | PASS | Tanggal masuk tersimpan, aksi Konfirmasi hilang |
| RT-M13c panggilan baru cuti 28 Des: Endang → Hartini → menu pegawai → konfirmasi | PASS | `RCL-20261210-97570D96` langsung tampil sesudah disetujui |
| RT-M12a klaim lembur darurat CITO 9 Des | PASS | `OTR/2026/12/0001` WaitingVerification, tampil di riwayat |
| RT-M12b SPKL disetujui 2 tahap lalu direalisasi | PASS | WaitingApproval → WaitingHrVerification → ApprovedForWork; realisasi `OTR/2026/12/0002` |
| RT-M12c realisasi ganda SPKL yang sama | PASS | 409 "Realisasi lembur untuk SPKL ini sudah diajukan…" |
| RT-M9a hitung ulang rekap 9 Des Novi | PASS | Dulu 07.55–(kosong) Incomplete → kini 07.55–17.00 **Present**, 0 pengecualian, "Jam hasil koreksi dipertahankan" |
| RT-M9b hari ini: absen 11.08 (terlambat) → koreksi 07.58 disetujui | PASS | Rekap 07.58 Present, terlambat 0 menit, bukan "Belum Lengkap" selama shift; capture-status jam rekap 07.58, jam log 11.08 |

Percobaan pertama RT-M9a/M9b gagal sesaat sesudah backend menyala: konflik serializable `40001` dengan worker latar
yang memproses rekap yang sama. Absen masuk saat itu dijawab 500 karena `DetachChangedEntries` menutupi galat asli —
itulah M14. Diulang sesudah worker tenang: lulus.


M14 dijalankan dari build cepat `%TEMP%\qbe-lms-1210b` (`--no-restore -p:SkipMigrationMetadata=true -p:RunAnalyzers=false`, 89 detik, 0 error); regresi baca rekap 9–10 Des & daftar panggilan kembali Novi normal.

Uji browser M9 (`lms-1209-36-kartu-presensi.mjs`, Novi, Chrome headed, 1366 px): kartu hari ini **Jam Masuk 07.58 · Jam Pulang - · Status Kehadiran Hadir**, pita "Sedang Bekerja", tanpa 4xx/galat halaman — PASS. Log mesin tetap 11.08. Banner "Rekap presensi belum lengkap" kini hanya memuat 8 Des (draf Novi sendiri); 9 Des tidak lagi muncul karena rekapnya sudah lengkap.
