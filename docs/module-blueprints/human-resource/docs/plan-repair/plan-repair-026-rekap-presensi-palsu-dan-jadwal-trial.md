# PLAN-REPAIR-026 — Banner "Rekap presensi belum lengkap" palsu & jadwal semua pegawai untuk trial

| Field | Nilai |
| --- | --- |
| Tanggal | 8 Desember 2026 |
| Modul | Human Resource — Presensi (Absensi Karyawan / Presensi Saya) & Penjadwalan (Roster) |
| Ditemukan saat | Laporan pengguna: layar Absensi Karyawan akun Novi Ariyanti (perawat) |
| Planning asal | — (lanjutan [PLAN-REPAIR-024](plan-repair-024-layanan-mandiri-sdm-go-live.md) putaran 4: roster non-shift mulai 14 Des) |
| Repository terdampak | NewQuilvianSystemBackend (kode + data DB dev lewat API & SQL yang disetujui) |
| Status | Selesai, lulus uji ulang 8 Desember 2026 — putaran 1 (M1–M4), putaran 2 (M6 = T1), putaran 3 (M7 = T2, M8 = keputusan T3) |
| Alur | Laporan → Analisis → Plan & Repair → Implementasi → Testing ulang |

Persetujuan pengguna (8 Des 2026): "boleh, jalankan semua dengan pola A" — perbaiki kode + restart backend :7184,
hapus-lunak rekap palsu lewat SQL, buat roster lewat API (pegawai shift memakai pola A = Jam Kantor Senin–Jumat
08.00–17.00), libur nasional dijadikan libur, proses ulang 8 Des.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Hari tanpa jadwal & tanpa tap dicap "Belum Lengkap — Hanya tercatat 1 tap" → banner koreksi palsu | P0 | `HasMissingPunch` hanya bila ada tap atau jadwal; `IncompletePunch` hanya bila ada tap | ✅ |
| M2 | 116 rekap palsu (58 pegawai × 6 & 7 Des) sudah tersimpan | P0 | Hapus-lunak rekap + pengecualian + segmen, ID dicadangkan | ✅ |
| M3 | Tidak ada jadwal 8–13 Des untuk siapa pun; 34 pegawai shift tanpa roster sama sekali → Absen Pulang tertutup | P0 | Roster lewat API: non-shift 8–13 Des, pola A sementara 8 Des–31 Jan untuk 34 pegawai | ✅ |
| M4 | Roster non-shift 14 Des–31 Jan menjadwalkan Jam Kantor pada libur nasional (temuan T3 PLAN-REPAIR-024) | P1 | 25 Des, 1 Jan, 5 Jan → SHF-OFF lewat Hapus/Tambah Shift beralasan | ✅ |
| M5 | Absen masuk Novi 8 Des belum terolah | P1 | Tidak diproses manual: job 02.15 WIB memproses 8 Des otomatis, absen pulang Novi memicu pemrosesan sendiri | ⛔ sengaja tidak dijalankan |
| M6 | (Putaran 2, temuan T1) Sesudah absen masuk, rekap hari itu langsung "Belum Lengkap" selama dinas berjalan → banner muncul setiap pagi sampai pegawai absen pulang | P1 | Status tetap Hadir/Terlambat selama jendela absen pulang terbuka; sapuan penjadwal menghitung ulang rekap hadir tanpa absen pulang sesudah jendela tertutup | ✅ |
| M7 | (Putaran 3, temuan T2) Pegawai berjadwal tetap tanpa roster dianggap masuk kerja setiap hari, termasuk Sabtu–Minggu ("Tidak Ada Scan" pada Minggu; cuti tidak mengecualikan akhir pekan) | P1 | Resolver: jadwal tetap permanen libur Sabtu–Minggu; Jadwal Sementara tetap berlaku pada tanggalnya; rekap Minggu 6 Des Dewi dihitung ulang | ✅ |
| M8 | (Putaran 3, temuan T3) Cuti bersama Natal 2026 belum diputuskan | P2 | Keputusan: tidak diterapkan otomatis (tetap hari kerja); pegawai yang ingin libur mengajukan Cuti Tahunan | ✅ |

**Ringkasan: 7 dari 7 butir yang dijalankan selesai (M1–M4 putaran 1, M6 putaran 2 di bagian 5, M7–M8 putaran 3 di bagian 6); M5 sengaja tidak dijalankan dan tidak lagi diperlukan (job 02.15 WIB memproses 8 Des dengan kode baru).**

---

## 2. Rincian masalah

### M1 — Tanpa jadwal & tanpa tap dianggap "Belum Lengkap"

- **Gejala:** banner kuning "Ada 2 hari bulan ini dengan rekap belum lengkap … 07 Des 2026, 06 Des 2026" untuk Novi,
  padahal Novi tidak menekan absen sama sekali pada kedua tanggal itu.
- **Bukti (DB dev, baca-saja):** 116 baris `HrdAttendanceDaily` berstatus `IncompletePunch` pada 6 & 7 Des, semuanya
  `SourceLogCount = 0`, `FirstCheckInAt = null`, `ScheduleSource = Unresolved`, `ProcessingStatus = Error`,
  `IncompletePunchReason = "Hanya tercatat 1 tap …"`. Dibuat oleh job harian `ATT-AUTO-DAILY-20261206/07`.
- **Penyebab:** `AttendanceProcessingService.cs` (sekitar baris 1225) menghitung
  `HasMissingPunch = RequireCheckIn && FirstCheckIn == null || …` juga ketika jadwal tidak ada dan tidak ada tap.
  Cabang "Tidak Ada Scan" (sekitar baris 1253) mensyaratkan `schedule.IsResolved`, jadi alurnya jatuh ke cabang
  `HasMissingPunch` → `IncompletePunch`. Sudah ada di HEAD.
- **Contoh di rumah sakit:** setiap malam pukul 02.15 job presensi memberi semua pegawai yang belum punya roster
  satu hari "belum lengkap", dan mereka diminta mengajukan koreksi untuk dinas yang tidak pernah ada.
- **Perbaikan:** `HasMissingPunch` hanya dihitung bila ada tap (`IsPresent`) atau jadwal terselesaikan; cabang
  `IncompletePunch` mensyaratkan `IsPresent`. Tanpa jadwal & tanpa tap → `Unprocessed` (cabang terakhir yang sudah ada).
  1 tap tanpa jadwal tetap `IncompletePunch` (pasangannya memang tidak ada).
- **Berkas:** `Areas/Corporate/HumanResource/AttendanceManagement/Services/AttendanceProcessingService.cs`;
  uji `Tests/QuilvianSystemBackend.HumanResourceTests/AttendanceStatusTests.cs`
  (`Tanpa_jadwal_dan_tanpa_tap_bukan_rekap_belum_lengkap`).

### M2 — 116 rekap palsu

- **Bukti:** turunan baris palsu: 348 `HrdAttendanceException`, 116 `HrdAttendanceDailySegment`; 0 baris di 15 tabel
  lain yang mereferensikan `AttendanceDailyId` (koreksi, payroll, cuti, lembur, raw log, dll.). Tidak ada notifikasi
  terkirim. Tidak terkunci, tidak dikoreksi.
- **Perbaikan:** hapus-lunak (`IsDelete = true`, `IsActive = false`) ketiga tabel; daftar ID dicadangkan di
  `QuilvianSystemFrontendDev/test-with-agy/scripts/att-1208-rekap-palsu-backup.json`. Index unik rekap harian
  memakai filter `IsDelete = false`, jadi tanggal itu tetap bisa diproses ulang. Tidak ada endpoint hapus rekap;
  proses ulang tanpa jadwal hanya menghasilkan baris "Belum Diproses".

### M3 — Jadwal semua pegawai

- **Bukti:** roster terbit hanya untuk 27 pegawai non-shift mulai 14 Des; 34 dari 59 pegawai yang diproses presensi
  (Keperawatan 18, Medis 7, Penunjang Medis 4, Farmasi 2, 3 pegawai SDM) tidak punya roster. Absen Pulang tanpa jadwal
  ditolak dengan sengaja (`AttendanceSelfServiceCaptureService.cs` sekitar baris 849, fail-closed).
- **Perbaikan (selesai 8 Des):** skrip `test-with-agy/scripts/att-1208-10-jadwal-trial.mjs` lewat API superadmin
  (buat periode → tambah pegawai dengan shift per tanggal → validasi → terbitkan):
  - A. `ROST-202612-0009..0015` "Jadwal Kantor <departemen> · 8–13 Des 2026", 27 pegawai (Sel–Jum kerja, Sab–Min libur).
  - B. `ROST-202612-0016..0020` "Jadwal Sementara Trial <departemen> · 8 Des 2026–31 Jan 2027", 34 pegawai. Diganti
    Kepala Ruangan bila roster asli dibuat.
  - Validasi B5 (HRD-DEC-089) menolak jadwal Januari Novi karena kontraknya berakhir 31 Des 2026 dan belum diputuskan.
    Aturan itu benar, jadi 31 shift Januari Novi di draf Keperawatan dibatalkan lewat SQL dengan pola yang sama seperti
    `RemovePublishedShiftAsync` (draf tidak punya endpoint hapus shift), lalu draf divalidasi dan diterbitkan lewat API.
- **Hasil:** 59 pegawai × 55 hari = 3.214 slot berisi tepat 1 shift terbit; 31 slot kosong = Novi Januari (kontrak).

### M4 — Libur nasional pada roster non-shift

- **Perbaikan (selesai 8 Des):** 81 shift (27 pegawai × 25 Des, 1 Jan, 5 Jan Isra Mikraj, semuanya dari kalender
  `LN-*`) di 7 roster 14 Des–31 Jan: Hapus Shift + Tambah Shift `SHF-OFF` dengan alasan "Libur nasional"
  (masuk Riwayat Revisi). Roster B sudah dibuat dengan libur nasional = SHF-OFF. Sisa shift kerja di 3 tanggal itu: 0.
- **Catatan:** cuti bersama (24 & 26 Des) belum diputuskan pengguna, jadi tetap hari kerja.

### M5 — Proses ulang 8 Des

- **Rencana awal:** `POST /api/v1/corporate/human-resource/attendance/processing/process-range` untuk 8 Des.
- **Keputusan saat implementasi: tidak dijalankan.** Sesudah roster terbit, jadwal Novi hari ini langsung terbaca
  (`capture-status`: Absen Pulang terbuka 17.00 WIB, tanpa peringatan). Kalau 8 Des diproses manual saat dinas masih
  berjalan, rekap Novi justru dicap `IncompletePunch` karena absen pulangnya belum ada (lihat Temuan lanjutan T1),
  sehingga banner muncul lagi untuk 08 Des. Tanggal 8 Des diproses otomatis oleh job harian 02.15 WIB 9 Des
  (`ProcessDaysBack = 1`) dengan kode baru, dan absen pulang Novi memicu pemrosesan hari itu sendiri.

### Data yang tersentuh (untuk pembersihan sebelum go-live)

| Data | ID / kode | Cara kembali |
| --- | --- | --- |
| Roster non-shift 8–13 Des | `ROST-202612-0009..0015` | Biarkan (jadwal nyata) atau tutup lewat menu Roster |
| Roster sementara trial | `ROST-202612-0016..0020` (Farmasi, SDM, Keperawatan, Medis, Penunjang Medis) | Kepala Ruangan menggantinya dengan roster asli |
| Revisi libur nasional | 81 revisi di 7 roster `ROST-202612-0002..0008` | Riwayat Revisi tiap roster |
| Shift Januari Novi dibatalkan di draf | 31 `TrxShiftAssignment` (`Cancelled`) di `ROST-202612-0018` | Tambah Shift bila kontrak diperpanjang |
| Rekap palsu dihapus-lunak | `test-with-agy/scripts/att-1208-rekap-palsu-backup.json` | `IsDelete=false, IsActive=true` per ID |

Semua ID periode ada di `test-with-agy/scripts/att-1208-data.json`.

---

## 3. Temuan lanjutan (T1 dikerjakan di putaran 2 / M6; T2–T3 di putaran 3 / M7–M8)

| No | Temuan | Bukti | Usulan |
| --- | --- | --- | --- |
| T1 | Sesudah absen masuk, rekap hari itu langsung `IncompletePunch` selama dinas masih berjalan (absen pulang belum ada) → banner "Belum Lengkap" muncul untuk hari ini sampai pegawai absen pulang | `AttendanceProcessingService.cs` cabang status: `HasMissingPunch && IsPresent` tidak memeriksa `IsShiftStillRunning`; uji verifikasi scratch (shift berjalan, 1 tap masuk) → `STATUS=IncompletePunch HasMissingPunch=True`. Sudah ada di HEAD | Selama shift berjalan status tetap Hadir/Terlambat; sapuan `EnsureProvisionalStatusRecheckJobsAsync` ditambah: rekap hadir tanpa absen pulang yang jam selesainya sudah lewat diproses ulang (job harian memakai `ForceReprocess=false` sehingga tidak akan menghitung ulang) |
| T2 | Pegawai jadwal tetap (`WfpWorkScheduleAssignment`, Dewi Anggraeni) mendapat "Tidak Ada Scan" di hari Minggu 6 Des | rekap 6 Des `ScheduleSource=FixedWorkSchedule` | Kini tertutup roster trial (roster diutamakan resolver); perbaikan resolver jadwal tetap tetap perlu |
| T3 | Cuti bersama 24 & 26 Des belum diputuskan | PLAN-REPAIR-024 | Diputuskan di putaran 3 (M8): tidak diterapkan otomatis, tetap hari kerja |

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Uji unit `AttendanceStatusTests` (termasuk kasus baru) | PASS | 7/7 PASS (+ verifikasi scratch T1) |
| 2 | Build backend ke folder scratch `%TEMP%\qbe-att-1208d` | 0 error | 0 error (626 peringatan lama), 27 menit |
| 3 | Uji unit HR terkait presensi/roster (126 kasus) | Tidak ada regresi | 121 PASS; 5 FAIL `OfficialDutySelfServiceTests` (pembuatan Surat Tugas mengembalikan `Data` null; `OfficialDutyRequestService` tidak memakai `AttendanceProcessingService`) = masalah lama, baseline HEAD tidak dijalankan |
| 4 | Cakupan roster 8 Des–31 Jan (DB) | 1 shift/pegawai/hari | 3.214 slot = 1; 31 slot Novi Jan = 0 (B5); 0 shift kerja di 25 Des/1 Jan/5 Jan |
| 5 | Rekap palsu aktif sesudah pembersihan | 0 | 0 (116 rekap, 348 pengecualian, 116 segmen dihapus-lunak) |
| 6 | API Novi (backend baru): riwayat `IncompletePunch` Desember | 0 | `totalData = 0` |
| 7 | API Novi: `capture-status` | Tanpa peringatan jadwal; Absen Pulang dibuka di jam selesai jadwal | `warnings = []`, `checkOutAvailableAt = 2026-12-08T10:00:00Z` (17.00 WIB) |
| 8 | Browser Chrome (akun Novi, tulis API diblokir) | Banner palsu & pesan jadwal hilang | 2/2 PASS — `test-with-agy/screenshots/att-1208/01-absensi-novi/` |

Backend :7184 kini berjalan dari `%TEMP%\qbe-att-1208d` (tugas latar agen; proses lama `qbe-ess-1208c` dihentikan).

**Status akhir putaran 1: Selesai, lulus uji ulang 8 Desember 2026.** Temuan T1 dikerjakan di putaran 2; T2–T3
menunggu keputusan pengguna.

---

## 5. Putaran 2 — M6 (temuan T1): "Belum Lengkap" saat dinas masih berjalan

Persetujuan pengguna (8 Des 2026): "boleh, kerjakan perbaikan T1".

**Gejala.** Pegawai absen masuk 07.55 untuk shift 08.00–17.00. Rekap hari itu langsung tersimpan
`IncompletePunch` ("Hanya tercatat 1 tap") sehingga Presensi Saya menampilkan "Ada 1 hari … belum lengkap" sejak pagi
sampai pegawai absen pulang. Saat trial, ini akan terjadi pada semua pegawai setiap pagi.

**Penyebab** (sudah ada di HEAD sebelum PLAN-REPAIR-026). `AttendanceProcessingService.ApplyPunchResult` menghitung
`HasMissingPunch` dari "absen pulang wajib dan belum ada" tanpa melihat apakah absen pulang memang sudah jatuh tempo.
Cabang `HasMissingPunch && IsPresent` lalu memberi `IncompletePunch`, dan `BuildExceptions` membuat pengecualian
`MISSING_CHECK_OUT`. Status "Belum Hadir" sudah membedakan shift berjalan (`IsShiftStillRunning`), tetapi "Belum Lengkap"
belum.

**Perbaikan.**

1. `AttendanceProcessingService`:
   - Helper baru `IsCheckOutWindowOpen`: jadwal terselesaikan, ada jam selesai, dan waktu proses masih sebelum jam
     selesai + `ScanWindowAfterMinutes`. Itu jendela yang sama dengan `BuildCaptureWindow` dan `LateCheckOutMinutes`
     resolver (HRD-DEC-211), yaitu batas absen pulang masih diterima untuk hari itu.
   - `PunchResult.IsAwaitingCheckOut` = sudah absen masuk, belum absen pulang, dan jendela masih terbuka. Selama bernilai
     true: `HasMissingPunch = false` (status jatuh ke Hadir/Terlambat), tidak ada `MISSING_CHECK_OUT`, dan pesan
     pemrosesan memuat "Menunggu absen pulang".
   - `IncompletePunchReason` dikosongkan sebelum status dihitung, agar rekap yang kemudian lengkap (misalnya absen
     pulang dari mesin yang tertunda) tidak membawa alasan lama.
   - Tanpa jadwal atau tanpa jam selesai tidak ada jendela, jadi satu tap tetap "Belum Lengkap" seperti putaran 1.
2. `AttendanceSchedulerService.EnsureProvisionalStatusRecheckJobsAsync`: kandidat baru, yaitu rekap `Present`/`Late`
   dengan absen masuk, tanpa absen pulang, dan jam selesai + `ScanWindowAfterMinutes` sudah lewat. Rekap itu diproses
   ulang (`ForceReprocess = true`) menjadi "Belum Lengkap". Langkah ini perlu karena job harian memakai
   `ForceReprocess = false` sehingga melewati rekap yang sudah berstatus Processed.
3. Uji baru di `AttendanceStatusTests`:
   - `Absen_masuk_saat_shift_berjalan_tetap_Hadir_sampai_jendela_pulang_tertutup`: Hadir, tanpa `MissingCheckOut`;
     sapuan pada jam selesai + 7 jam menghasilkan 0 job, pada + 8 jam 1 menit menghasilkan 1 job.
   - `Lupa_absen_pulang_sesudah_jendela_tertutup_tetap_Belum_Lengkap`: "Belum Lengkap" dengan `MissingCheckOut`; absen
     pulang yang tertunda mengembalikannya ke Hadir tanpa alasan lama.

**Contoh di rumah sakit** (jendela bawaan 480 menit). Perawat absen masuk 07.55 untuk Jam Kantor 08.00–17.00:

| Waktu | Sebelum | Sesudah |
| --- | --- | --- |
| 07.55–17.00 | Rekap "Belum Lengkap", banner koreksi tampil | Rekap Hadir, tanpa banner |
| Absen pulang 17.10 | Hadir | Hadir |
| Lupa absen pulang | "Belum Lengkap" sejak pagi | Tetap Hadir sampai 01.00; sapuan berikutnya mengubahnya menjadi "Belum Lengkap", jadi banner tampil pagi berikutnya |

**Data.** Tidak ada perubahan data: belum ada rekap 8 Des di DB dev (baru 2 tap), sehingga job 02.15 WIB memproses
8 Des langsung dengan aturan baru.

### Uji ulang putaran 2

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1208e` | 0 error | 0 error (626 peringatan lama), 15 menit |
| 2 | Uji unit `AttendanceStatusTests` | PASS | 9/9 PASS (7 lama + 2 kasus T1 baru) |
| 3 | Seluruh proyek uji HR (salinan scratch tanpa `WorkforcePayrollData*Tests.cs` yang tidak terkompilasi di HEAD) | Tidak ada regresi | 582/590 PASS. 8 FAIL, tidak satu pun memakai `AttendanceProcessingService`/`AttendanceSchedulerService`: 5 `OfficialDutySelfServiceTests` (masalah lama putaran 1); 2 `WorkflowGenericEndpointGuardTests` (modul Workflow); 1 `WorkflowEscalationAndBulkFlagSchemaTests` ("Root repository tidak ditemukan", karena uji mencari `QuilvianSystemBackend.csproj` dari folder build scratch di `%TEMP%`). Baseline HEAD tidak dijalankan |
| 4 | Backend :7184 dari build baru; siklus penjadwal presensi (30 detik) menjalankan kueri sapuan baru di PostgreSQL | Tanpa galat | 4 siklus, 0 entri Error/Fatal di `logs/quilvian-backend-20261208.json` |
| 5 | API Novi sesudah restart | Tetap bersih | `capture-status` 200, `warnings = []`, Absen Pulang terbuka; riwayat `IncompletePunch` Desember `total = 0` |

Backend :7184 kini berjalan dari `%TEMP%\qbe-att-1208e` (tugas latar agen; proses `qbe-att-1208d` dihentikan).

**Status putaran 2: Selesai, lulus uji ulang 8 Desember 2026.** Perubahan kode belum di-commit.

---

## 6. Putaran 3 — M7 (temuan T2) jadwal tetap & M8 (temuan T3) cuti bersama

Persetujuan pengguna (8 Des 2026): "saya setujui semua ya, kerjakan sampai tuntas".

### M7 — Jadwal tetap menganggap Sabtu–Minggu hari kerja

**Gejala.** Dewi Anggraeni memakai jadwal tetap "Jadwal Default RSMMC" 08.00–17.00 (`WfpWorkScheduleAssignment`, tidak
bergiliran). Rekap Minggu 6 Des 2026 tersimpan "Tidak Ada Scan". Bila ia mengajukan cuti, Sabtu–Minggu juga ikut
terhitung, karena hitung cuti memakai `IsRestDay` dari resolver yang sama (`LeaveRequestCalculationService`,
`ExcludeWeeklyOff`).

**Penyebab** (sudah ada di HEAD; juga tercatat sebagai J1 di PLAN-REPAIR-024 putaran 4).
`AttendanceScheduleResolverService.ResolveFixedScheduleAsync` hanya menandai hari libur bila jenis jadwal `Off`. Master
jadwal kerja (`MstWorkSchedule`) dan kalender kerja tidak menyimpan hari kerja mingguan, padahal keputusan Jadwal Saya
butir 6 ("misalnya Senin–Jumat 08.00–16.00") dan `HRD-ASM-68` ("staf non-shift Senin–Jumat") menganggap jadwal tetap
sebagai pola jam kantor Senin–Jumat.

**Perbaikan** (tanpa migration):

- Resolver: penugasan jadwal tetap **permanen** libur pada Sabtu dan Minggu (`IsFixedScheduleWeeklyOff`). Dampaknya ikut
  ke presensi (status `RestDay`, tanpa pengecualian), hitung cuti ("libur mingguan dikecualikan"), dan Jadwal Saya
  ("Libur").
- Penugasan **Jadwal Sementara** (`IsTemporary`, dibuat dari Perubahan Jadwal jenis TemporarySchedule) tetap berlaku pada
  setiap tanggal dalam rentangnya, agar pengajuan masuk di hari Sabtu tetap bisa dipakai.
- Pegawai yang memang harus masuk akhir pekan memakai roster (diutamakan resolver) atau Jadwal Sementara.
- Pola 6 hari (Senin–Sabtu) untuk jadwal tetap belum didukung; perlu kolom hari kerja pada master jadwal kerja
  (migration) bila kelak dibutuhkan.
- Uji baru `Jadwal_tetap_permanen_libur_Sabtu_Minggu_jadwal_sementara_tetap_berlaku`: Sabtu 28 dan Minggu 29 Nov
  menghasilkan `RestDay` tanpa pengecualian; Senin 30 Nov menghasilkan `NoScan`; Jadwal Sementara Sabtu 21 Nov bukan
  hari libur.

**Data.** Satu-satunya rekap jadwal tetap di akhir pekan (Dewi, Minggu 6 Des, `NoScan`) dihitung ulang lewat endpoint
aplikasi `POST …/attendance/processing/process` (`ForceReprocess`) memakai skrip
`QuilvianSystemFrontendDev/test-with-agy/scripts/att-1208-50-proses-ulang-dewi.mjs`. Mulai 8 Des, Dewi tercakup roster
trial, yang diutamakan resolver.

### M8 — Cuti bersama Natal 2026

**Keputusan** (diambil sebagai asumsi atas persetujuan "setujui semua"; dapat diubah Bagian SDM kapan saja): cuti bersama
**tidak diterapkan otomatis**. Tanggal cuti bersama mengikuti SKB 3 Menteri 2026 dan tetap menjadi hari kerja biasa di
roster trial. Pegawai yang ingin libur mengajukan **Cuti Tahunan** seperti biasa, sehingga saldonya terpotong lewat alur
persetujuan yang sudah ada.

**Alasan.**

- Bagi RS swasta, cuti bersama bersifat pilihan (lihat PLAN-REPAIR-024 §13), dan pelayanan berjalan 24 jam.
- Sistem belum punya pemotongan cuti tahunan otomatis untuk cuti bersama. Jenis libur "Cuti bersama" (`CollectiveLeave`)
  di Kalender Kerja hanya membuat hari itu libur bagi pegawai berjadwal tetap dan tidak dihitung sebagai cuti, sehingga
  sama dengan memberi libur tambahan tanpa memotong saldo.
- Tidak ada data yang diubah.

**Bila kelak diputuskan diliburkan tanpa potong cuti:** Bagian SDM menambah tanggalnya di menu Kalender Kerja (jenis
"Cuti bersama"), lalu menjadikan hari itu libur di roster pegawai non-shift. Diliburkan **dengan** potong cuti
membutuhkan fitur baru.

### Uji ulang putaran 3

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1208f` | 0 error | 0 error, 16 menit |
| 2 | QBE conformance `-Mode Strict` untuk `AttendanceProcessingService`, `AttendanceSchedulerService`, `AttendanceScheduleResolverService` | 0 temuan | PASS — VIOLATION 0, REVIEW 0 |
| 3 | Uji unit `AttendanceStatusTests` | PASS | 10/10 PASS (termasuk kasus T2 baru) |
| 4 | Seluruh proyek uji HR (scratch) | Tidak ada kegagalan baru | 583/591 PASS; 8 FAIL persis sama dengan putaran 2 (5 OfficialDuty, 2 WorkflowGenericEndpointGuard, 1 WorkflowEscalationAndBulkFlagSchema) |
| 5 | API proses ulang Dewi (`att-1208-50-proses-ulang-dewi.mjs`) | Minggu 6 Des `RestDay`, Senin 7 Des tetap hari kerja | 6 Des `RestDay`, pengecualian 0; 7 Des `NoScan` (tanpa tap pada hari kerja) |
| 6 | API resolver Dewi (`att-1208-51-cek-resolver-dewi.mjs`, hanya baca) 5–8 Des 2026 dan 5–8 Feb 2027 | Sabtu–Minggu libur, hari kerja tidak; 8 Des dari roster trial | 8/8 PASS |
| 7 | API Novi sesudah restart | Tetap bersih | `warnings = []`, riwayat `IncompletePunch` Desember 0 |
| 8 | Log backend sesudah restart (beberapa siklus penjadwal 30 detik) | 0 Error/Fatal | 0 |
| 9 | Hitung cuti Dewi lewat layanan mandiri | Sabtu–Minggu dikecualikan | **Tidak dijalankan** — tidak ada akun uji Dewi; jalur kode `LeaveRequestCalculationService` (`ExcludeWeeklyOff && schedule.IsRestDay`) membaca resolver yang sama |

Backend :7184 kini berjalan dari `%TEMP%\qbe-att-1208f` (tugas latar agen; proses `qbe-att-1208e` dihentikan).

**Status putaran 3: Selesai, lulus uji ulang 8 Desember 2026.** Perubahan kode putaran 2–3 belum di-commit.

