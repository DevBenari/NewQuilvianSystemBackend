# PLAN-REPAIR-026 — Banner "Rekap presensi belum lengkap" palsu & jadwal semua pegawai untuk trial

| Field | Nilai |
| --- | --- |
| Tanggal | 8 Desember 2026 |
| Modul | Human Resource — Presensi (Absensi Karyawan / Presensi Saya) & Penjadwalan (Roster) |
| Ditemukan saat | Laporan pengguna: layar Absensi Karyawan akun Novi Ariyanti (perawat) |
| Planning asal | — (lanjutan [PLAN-REPAIR-024](plan-repair-024-layanan-mandiri-sdm-go-live.md) putaran 4: roster non-shift mulai 14 Des) |
| Repository terdampak | NewQuilvianSystemBackend (kode + data DB dev lewat API & SQL yang disetujui) |
| Status | Selesai, lulus uji ulang 9 Desember 2026 — putaran 1 (M1–M4), 2 (M6 = T1), 3 (M7 = T2, M8 = keputusan T3), 4 (M9 = T4), 5 (M10 = T5), 6 (M11 = T6); kode putaran 1–5 di-commit pengguna (backend `c6367087`, `6bdb66a5`, `7e3b6c92`; frontend `25b407385`); putaran 6 belum di-commit |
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
| M9 | (Putaran 4, temuan T4 uji 9 Des) Lupa absen pulang mengunci Absen Masuk keesokan harinya (Absen Masuk aktif 48 jam) | P0 | Absen Masuk tanpa pasangan hanya aktif selama jendela absen pulang hari kerjanya terbuka; tanpa jadwal 24 jam | ✅ |
| M10 | (Putaran 5, temuan T5) Hari libur roster tampil "Dinas · Hari Libur / Lepas Jaga 00.00–00.00" di Jadwal Saya dan ikut dihitung "Shift Terbit"; "Hari Istirahat" berlencana merah di Monitoring Presensi | P3 | Backend menandai shift libur (`IsDayOff`) → status hari "Libur"; Roster Unit tidak mengirim shift libur; frontend tanpa jam untuk shift libur, tidak dihitung shift terbit, lencana netral | ✅ |
| M11 | (Putaran 6, temuan T6) Tab Roster Unit kosong untuk semua roster trial (periode per departemen tanpa unit) | P2 | Periode tanpa unit dibaca per departemen sendiri: departemen penempatan utama + departemen yang roster tanpa unitnya memuat shift pegawai | ✅ |

**Ringkasan: 10 dari 10 butir yang dijalankan selesai (M1–M4 putaran 1, M6 putaran 2 di bagian 5, M7–M8 putaran 3 di bagian 6, M9 putaran 4 di bagian 8, M10 putaran 5 di bagian 9, M11 putaran 6 di bagian 10); M5 sengaja tidak dijalankan dan tidak lagi diperlukan (job 02.15 WIB memproses 8 Des dengan kode baru).**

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

**Status putaran 3: Selesai, lulus uji ulang 8 Desember 2026.** Perubahan kode putaran 2–3 di-commit pengguna sebagai
`6bdb66a5` (9 Des 2026).

---

## 7. Uji 9 Desember 2026 (sesudah commit `6bdb66a5`)

Permintaan pengguna: "jika sudah di implementasi code lakukan pengujian". Backend :7184 (`%TEMP%\qbe-att-1208f`, isi sama
dengan `6bdb66a5`) dan frontend :3000 (`next dev`) mati sejak sesi sebelumnya berakhir, lalu dinyalakan agen atas izin
pengguna. Job harian 02.15 WIB tidak berjalan malam itu, jadi penjadwal langsung mengejar `ATT-AUTO-DAILY-20261208`
begitu backend hidup. Chrome headed (CDP 9360, profil `ssp-1208`); semua tulis API dari browser diblokir pustaka uji.

### Hasil

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Pemrosesan otomatis 8 Des (data nyata, kode baru) | Semua pegawai berjadwal terproses; tanpa "Belum Lengkap" 0 tap | 59 rekap `Processed`: 57 `NoScan`, 2 `IncompletePunch` (Mira Safitri masuk 15.01, Novi masuk 16.03, keduanya tanpa absen pulang dan jendela sudah tertutup); "Belum Lengkap" 0 tap Desember = 0 |
| 2 | Browser C01 — Absensi Karyawan Novi | Tanpa pesan "jadwal … belum dapat diselesaikan" | PASS |
| 3 | Browser C02 — banner | Hanya 08 Des (tap nyata) | PASS — "Ada 1 hari … 08 Des 2026" |
| 4 | Browser C03 — Absen Masuk hari ini (Rabu 9 Des) | Tombol Absen Masuk tersedia | **FAIL — masalah lama, lihat T4** |
| 5 | Browser C04 — Jadwal Saya Novi Desember | 8–31 Des terjadwal; Sabtu & 25 Des libur | PASS (1–7 Des "Tidak Ada Jadwal Terbit", sebelum roster trial) |
| 6 | Browser C05 — Monitoring Presensi, Dewi | 6/12 libur, 7/12 Tidak Ada Scan | PASS — 6/12 "Hari Istirahat" |
| 7 | Browser C06–C07 — Monitoring Presensi, filter "Belum Lengkap" | Hanya pegawai yang benar-benar tap | PASS — 2 baris (Novi 16.03, Mira 15.01) |
| 8 | API resolver Novi 9–14 & 25 Des (`att-1209-02-cek-resolver-novi.mjs`) | Sabtu/Minggu/25 Des `isRestDay` | 7/7 PASS (SHF-OFF `IsDayOff = true`, 1.160 shift) |
| 9 | API resolver Dewi (`att-1208-51-cek-resolver-dewi.mjs`) | Sabtu–Minggu libur | 8/8 PASS |
| 10 | Log backend sejak dinyalakan | 0 Error/Fatal | 0 |

Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/att-1209-01-uji-presensi.mjs`; screenshot
`test-with-agy/screenshots/att-1209/01-uji-presensi/`. Percobaan awal C04–C07 sempat FAIL karena skrip (pola tanggal
`6/12/2026`, "Tidak Ada Jadwal Terbit" tertangkap pola "tidak ada jadwal", filter status belum terpilih) dan sudah
diperbaiki di skrip.

### Temuan baru

| No | Temuan | Bukti | Dampak | Usulan |
| --- | --- | --- | --- | --- |
| T4 | Absen masuk yang tidak dipasangkan dengan absen pulang dianggap "masih aktif" selama 48 jam, sehingga keesokan harinya pegawai tidak bisa Absen Masuk | `AttendanceSelfServiceCaptureService.cs`: `OpenPunchLookbackHours = 48`; `GetOpenPunchStateAsync` hanya membandingkan tap masuk terakhir dengan tap pulang terakhir; `CaptureAsync` menolak CheckIn 409 "masih memiliki check-in aktif"; `ResolveCheckOutEligibilityAsync` membuka Absen Pulang tanpa batas atas. Layar Novi 9 Des 10.00: "Sedang Bekerja, Jam Masuk 16.03", hanya tombol Absen Pulang. Masalah lama (sejak `f5ab2e4e`), bukan akibat PLAN-REPAIR-026 | **P0 untuk trial:** pegawai yang sekali lupa absen pulang terkunci dari Absen Masuk sampai 48 jam. Satu-satunya tombol, Absen Pulang, akan tercatat pada hari berikutnya sebagai rekap baru yang salah | Tap masuk dianggap aktif hanya selama jendela absen pulang hari kerjanya masih terbuka (jam selesai + `ScanWindowAfterMinutes`, aturan yang sama dengan T1/HRD-DEC-211). Sesudah itu tap masuk dianggap selesai (rekapnya "Belum Lengkap", diperbaiki lewat Koreksi Presensi), Absen Masuk dibuka lagi, dan Absen Pulang untuk tap lama ditutup. Tanpa jadwal: tetap batas 24 jam |
| T5 | Tampilan: hari libur roster di Jadwal Saya berstatus "Dinas" dengan "Hari Libur / Lepas Jaga · 00.00–00.00"; di Monitoring Presensi "Hari Istirahat" memakai lencana merah | Screenshot C04, C05 | Kosmetik; rekap dan perhitungan benar (resolver `isRestDay = true`) | Status "Libur" untuk shift `IsDayOff` dan lencana netral untuk `RestDay` (frontend), terpisah |

### Uji pembanding commit sebelum perubahan

`git archive c6367087` ke `%TEMP%\qbe-base-1209\src`, proyek uji scratch yang sama, hanya 3 kelas uji yang gagal di HEAD
(20 kasus):

| Kelas uji | HEAD `6bdb66a5` | Pembanding `c6367087` | Kesimpulan |
| --- | --- | --- | --- |
| `OfficialDutySelfServiceTests` (5 kasus) | FAIL | FAIL (5 kasus yang sama) | Masalah lama |
| `WorkflowGenericEndpointGuardTests` (2 kasus) | FAIL | FAIL (2 kasus yang sama) | Masalah lama |
| `WorkflowEscalationAndBulkFlagSchemaTests.Migration_…` | FAIL "Root repository tidak ditemukan" | PASS bila keluaran build berada di dalam pohon sumber | Lingkungan uji (folder keluaran di `%TEMP%`); folder `Migrations` identik di kedua commit (0 berkas berbeda) |

**Kesimpulan: tidak ada regresi unit test akibat PLAN-REPAIR-026.** Satu-satunya kegagalan aplikasi yang ditemukan
adalah T4 (masalah lama), yang kemudian diperbaiki di putaran 4 (bagian 8).

---

## 8. Putaran 4 — M9 (temuan T4): lupa absen pulang mengunci Absen Masuk keesokan harinya

Persetujuan pengguna (9 Des 2026): "boleh, perbaiki T4 sampai tuntas".

**Gejala.** Novi absen masuk 8 Des pukul 16.03 dan tidak absen pulang. Pagi 9 Des layar Absensi Karyawan masih
menampilkan "Sedang Bekerja · Jam Masuk 16.03" dan hanya tombol Absen Pulang. Absen Masuk ditolak 409 ("masih memiliki
check-in aktif") sampai 10 Des 16.03. Bila ia menekan Absen Pulang, tap itu jatuh ke hari kerja 9 Des sebagai rekap
baru tanpa absen masuk.

**Penyebab** (masalah lama sejak `f5ab2e4e`, bukan akibat putaran 1–3). `AttendanceSelfServiceCaptureService`:

- `GetOpenPunchStateAsync` menganggap Absen Masuk terakhir "aktif" selama belum ada Absen Pulang sesudahnya, dalam
  jendela pencarian `OpenPunchLookbackHours = 48`.
- `ResolveCheckOutEligibilityAsync` membuka Absen Pulang sejak jam pulang tanpa batas atas.

**Perbaikan.**

1. `GetOpenPunchStateAsync`: bila Absen Masuk terakhir belum berpasangan, hari kerjanya ditentukan lewat
   `ResolveWorkDateAsync` (cara yang sama dengan pemrosesan Absen Masuk). Tap dianggap aktif hanya selama
   `now <= LatestCheckOutAt`, yaitu jam selesai + `ScanWindowAfterMinutes` (HRD-DEC-211), jendela yang sama dengan
   `BuildCaptureWindow` dan T1. Tanpa jadwal yang dapat diselesaikan, batasnya 24 jam (`UnscheduledOpenPunchHours`).
2. Sesudah jendela tertutup: `IsCheckedIn = false` (Absen Masuk terbuka, Absen Pulang tertutup) dan
   `HasExpiredCheckIn = true`. Rekap hari itu tetap "Belum Lengkap" dan diperbaiki lewat Koreksi Presensi.
3. Absen Pulang yang ditekan sesudah jendela tertutup ditolak 409 dengan pesan "Batas Absen Pulang untuk Absen Masuk
   dd/MM/yyyy HH:mm sudah lewat. Rekap hari itu tercatat Belum Lengkap; ajukan Koreksi Presensi bila jam pulang perlu
   dicatat." Penolakan terjadi sebelum raw log dibuat.
4. Hasil penentuan hari kerja Absen Masuk dipakai ulang oleh eligibility Absen Pulang, sehingga resolver tidak dipanggil
   dua kali.
5. Frontend tidak diubah. `buildAttendanceDaySummary` sudah menyembunyikan jam masuk hari sebelumnya bila
   `isCheckedIn`/`canCheckOut` false, dan menampilkan "Belum Masuk" serta tombol Absen Masuk.

**Uji unit baru** (`AttendanceSelfServiceOpenPunchTests`):

| Kasus | Harapan |
| --- | --- |
| Lupa absen pulang kemarin (shift 07–14, jendela tutup 22.00) | Status: tidak aktif, Absen Masuk terbuka, Absen Pulang tertutup; Absen Pulang ditolak 409 tanpa raw log baru; Absen Masuk berhasil dan menjadi tap aktif |
| Shift sedang berjalan | Tetap aktif; Absen Masuk kedua ditolak 409 seperti sebelumnya |
| Sesudah jam selesai, masih dalam jendela | Absen Pulang masih terbuka |
| Tanpa jadwal | Tap 30 jam lalu tidak aktif; tap 10 jam lalu aktif |

**Contoh di rumah sakit.** Perawat dinas Jam Kantor 08.00–17.00 lupa absen pulang pada Senin:

| Waktu | Sebelum | Sesudah |
| --- | --- | --- |
| Senin 17.00–01.00 | Absen Pulang terbuka | Sama (pulang terlambat tetap tercatat untuk Senin) |
| Selasa 07.50 | Hanya tombol Absen Pulang; Absen Masuk ditolak sampai Rabu sore | Tombol Absen Masuk; rekap Senin "Belum Lengkap" dengan banner untuk diajukan Koreksi Presensi |
| Selasa 07.50 menekan Absen Pulang lewat API | Tercatat sebagai pulang hari Selasa (rekap salah) | Ditolak dengan pesan batas Absen Pulang sudah lewat |

Batasan yang diterima: pada dua shift berurutan yang jaraknya kurang dari jendela 8 jam (misalnya Pagi 07–14 lalu Malam
21–07), Absen Masuk Pagi yang lupa ditutup masih aktif saat Malam dimulai. Pegawai menekan Absen Pulang lalu Absen Masuk
(atau mengajukan koreksi), sama seperti sebelum perbaikan.

### Uji ulang putaran 4 (9 Desember 2026)

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1209b` | 0 error | 0 error, 20,5 menit |
| 2 | QBE conformance `-Mode Strict` (`AttendanceSelfServiceCaptureService.cs`, berkas uji baru) | 0 temuan | PASS — VIOLATION 0, REVIEW 0 |
| 3 | Seluruh proyek uji HR (scratch) | Tanpa kegagalan baru | 586/595 PASS. 9 FAIL: 8 masalah lama yang sama dengan bagian 7 (sudah gagal di `c6367087`), dan 1 kasus baru `Tanpa_jadwal_…` yang gagal karena kode uji (kode akun dari 8 huruf pertama nama → bentrok unik `AspNetUsers.UserCode`); kode uji diperbaiki |
| 4 | Ulang `AttendanceSelfServiceOpenPunchTests` + `AttendanceStatusTests` | PASS | 14/14 PASS |
| 5 | Backend :7184 di-restart dari `qbe-att-1209b`; API `capture-status` Novi | Absen Masuk terbuka, Absen Pulang tertutup | `canCheckIn = true`, `canCheckOut = false`, `warnings = []`; rekap 8 Des tetap `IncompletePunch` |
| 6 | Browser `att-1209-01-uji-presensi.mjs` (8 kasus, tulis API diblokir) | Semua PASS | **8/8 PASS**: C03 tombol Absen Masuk tampil & aktif; C03b status "Belum Masuk", Jam Masuk "-" (bukan 16.03 kemarin), tanpa tombol Absen Pulang; C01–C02, C04–C07 tetap PASS |
| 7 | Log backend sejak restart | 0 Error/Fatal | 0 |

Absen Masuk sungguhan tidak ditekan karena akan menulis data presensi Novi. Jalur Absen Masuk sesudah tap lama kedaluwarsa
dibuktikan oleh uji unit, yang membuat raw log baru dan menjadikannya tap aktif.

**Status putaran 4: Selesai, lulus uji ulang 9 Desember 2026.** Perubahan belum di-commit:
`AttendanceSelfServiceCaptureService.cs`, `AttendanceSelfServiceOpenPunchTests.cs` (baru), dan dokumen ini.

---

## 9. Putaran 5 — M10 (temuan T5): tampilan hari libur roster

Persetujuan pengguna (9 Des 2026): "Kerjakan semua ya sampai tuntas dan selesai".

**Gejala** (screenshot uji 9 Des C04 dan C05):

- Jadwal Saya Novi, Sabtu 12 Des: status "Dinas", jadwal "Hari Libur / Lepas Jaga · 00.00–00.00".
- Kartu "Shift Terbit" Desember menghitung 24, termasuk 8 hari libur.
- Monitoring Presensi, Dewi 6/12: "Hari Istirahat" memakai lencana merah, warna yang sama dengan masalah.

Perhitungan presensi tidak terdampak, karena resolver sudah membaca `IsDayOff` sebagai `isRestDay`.

**Penyebab.**

- `MyScheduleSelfService` memberi status "Scheduled" (label "Dinas") untuk setiap hari yang berisi shift roster, dan
  `MyScheduleShiftResponse` tidak membawa `IsDayOff`, sehingga frontend tidak bisa membedakan shift libur.
- Roster Unit mengirim shift libur sebagai hari dinas, padahal kontraknya "hanya hari dinas; tanggal yang tidak ada =
  Libur".
- Frontend `attendance-daily-status-utils.js` memetakan `RestDay` ke nada `inactive`, yang dirender merah.

**Perbaikan.**

| Sisi | Berkas | Perubahan |
| --- | --- | --- |
| Backend | `MyScheduleSelfServiceDtos.cs` | `MyScheduleShiftResponse.IsDayOff` |
| Backend | `MyScheduleSelfService.cs` | Hari yang hanya berisi shift libur → status `RestDay` ("Libur"), atau `Holiday` bila tanggal libur nasional; Roster Unit tidak mengirim shift libur |
| Frontend | `schedule-employee-view.jsx` | Shift libur ditampilkan tanpa jam |
| Frontend | `my-schedule-utils.js` | "Shift Terbit" tidak menghitung shift libur |
| Frontend | `ess-dashboard-utils.js` | Beranda: jam kerja "-" bila jadwal hari ini shift libur |
| Frontend | `attendance-daily-status-utils.js` | `RestDay` → nada `info`, sama dengan `Holiday` |

Uji baru: backend `MyScheduleTests.Shift_libur_roster_tampil_Libur_dan_tidak_dikirim_di_roster_unit`; frontend satu kasus
T5 di masing-masing `hr-my-schedule-utils.test.mjs`, `ess-dashboard-utils.test.mjs`, dan
`hr-attendance-daily-status-utils.test.mjs`.

### Uji ulang putaran 5 (9 Desember 2026)

Kode putaran 4–5 di-commit pengguna di tengah uji: backend `7e3b6c92`, frontend `25b407385`. Sesudahnya pengguna
menggabungkan `origin/QuilvianIntegrationBackEnd` (`4445a669`); berkas presensi dan Jadwal Saya tidak tersentuh merge.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1209c` | 0 error | 0 error, 29,6 menit |
| 2 | QBE `-Mode Strict` (`MyScheduleSelfService.cs`, `MyScheduleSelfServiceDtos.cs`, `MyScheduleTests.cs`) | 0 temuan | PASS |
| 3 | Seluruh proyek uji HR (scratch) | Tanpa kegagalan baru | 588/596 PASS; 8 FAIL = masalah lama yang sama (bagian 7). `MyScheduleTests` dan `AttendanceSelfServiceOpenPunchTests` 10/10 |
| 4 | ESLint 4 berkas sumber + 3 berkas uji frontend | 0 error, peringatan tidak bertambah | 0 error, 0 peringatan |
| 5 | Pemeriksa CSS `schedule-employee-view.jsx` | 0 temuan di baris baru | 1 temuan di baris lama 178 (sudah ada di HEAD baris 177; positif palsu: `note.tone === "change"` adalah perbandingan teks, bukan class) |
| 6 | Uji unit frontend 3 berkas terkait | PASS | 25/25 |
| 7 | Seluruh uji unit frontend dibanding HEAD (`baseline-unit-test.ps1`) | Tidak ada yang gagal sekarang tetapi lulus di HEAD | Sekarang 181 gagal / HEAD 249 gagal. 5 "calon regresi" semuanya uji yang membaca source backend PO/tender/BPJS dan berstatus SKIP di salinan HEAD (folder backend tidak ikut) — bukan akibat perubahan ini |
| 8 | `npm run build` frontend | Compiled successfully | ✓ Compiled successfully (6,0 menit), exit 0, rute Jadwal Saya ada |
| 9 | Backend :7184 di-restart dari `qbe-att-1209c`; log | 0 Error/Fatal | 0 |
| 10 | Browser `att-1209-03-uji-t5.mjs` (akun Novi & superadmin, tulis diblokir) | Semua PASS | 5/5: Sabtu 12 Des "Libur · Hari Libur / Lepas Jaga" tanpa jam; 25 Des "Hari Libur" + "Kelahiran Yesus Kristus (Natal)"; Rabu 9 Des tetap "Dinas"; "Shift Terbit" = 17 (sebelumnya 24); tab Roster Unit termuat tanpa galat; lencana "Hari Istirahat" `region-status-info` (biru muda) |
| 11 | Browser `att-1209-04-lihat-libur.mjs` (screenshot baris 12 & 25 Des) | Terlihat sebagai libur | 2/2 PASS, sudah dilihat |
| 12 | Lebar ponsel 390 px Jadwal Saya (emulasi perangkat CDP) | Tanpa elemen yang melebarkan halaman | LULUS — offenders 0 (`vw` 390) |

Sel libur di tab Roster Unit tidak dapat diuji dengan data nyata karena tab itu kosong untuk roster trial (lihat T6), jadi
dibuktikan oleh uji unit backend saja.

**Status putaran 5: Selesai, lulus uji ulang 9 Desember 2026.**

### Temuan baru T6 (butuh keputusan)

| No | Temuan | Bukti | Dampak | Usulan |
| --- | --- | --- | --- | --- |
| T6 | Tab Roster Unit kosong untuk semua pegawai roster trial ("Belum ada roster terbit untuk unit Anda") | `MyScheduleSelfService.GetMyUnitRosterAsync` hanya membaca periode roster yang punya `OrganizationUnitId`; roster trial dibuat per departemen tanpa unit karena B3 (PLAN-REPAIR-024 J3) | Pegawai tidak melihat jadwal rekan di layar Jadwal Saya. Tukar shift **tidak** terdampak: daftar rekan diambil dari `ShiftSwapService` yang menerima unit **atau** departemen yang sama | Untuk periode tanpa unit, Roster Unit menampilkan rekan satu departemen dari periode itu (disetujui 9 Des, dikerjakan di putaran 6 / bagian 10) |

---

## 10. Putaran 6 — M11 (temuan T6): Roster Unit untuk roster per departemen

Persetujuan pengguna (9 Des 2026): "boleh, kerjakan T6 sampai tuntas". Keputusan ini memperluas HRD-DEC-209 butir 4–5
("roster unit sendiri; unit lain tidak dapat dilihat"): bila roster diterbitkan per departemen tanpa unit, "unit sendiri"
berarti departemen sendiri. Isi yang ditampilkan tetap hanya nama dan kode shift; hari rekan cuti, sakit, dinas luar,
atau tugas belajar tetap "Libur" tanpa alasan.

**Rencana.**

| Berkas | Perubahan |
| --- | --- |
| `MyScheduleSelfService.GetMyUnitRosterAsync` | Selain unit sendiri, baca periode roster terbit **tanpa unit** milik departemen sendiri: departemen penempatan utama, ditambah departemen yang roster tanpa unitnya memuat shift pegawai bulan itu. Satu kelompok per departemen, berjudul "Departemen {nama}". Departemen tanpa roster per departemen bulan itu tidak ditampilkan. Roster berunit tetap mengikuti unit |
| `MyScheduleSelfServiceDtos.MyUnitRosterUnitResponse` | `OrganizationUnitId` menjadi opsional (kosong untuk kelompok departemen); tambahan `DepartmentId` dan `ScopeType` (`Unit` / `Department`) |
| Frontend | Tidak diubah. Judul grid memakai `organizationUnitName` ("Roster Departemen Keperawatan"); key grid sudah jatuh ke nama bila ID kosong |
| `MyScheduleTests` | Kasus baru: rekan satu departemen tampil, departemen lain tidak, shift libur tetap tidak dikirim |

### Uji ulang putaran 6 (9 Desember 2026)

Build ini sudah memuat merge `origin/QuilvianIntegrationBackEnd` (`4445a669`) milik pengguna.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Build backend ke `%TEMP%\qbe-att-1209d` | 0 error | 0 error (51 menit; berbagi CPU) |
| 2 | QBE `-Mode Strict` (3 berkas) | 0 temuan | PASS |
| 3 | `MyScheduleTests` | PASS | 7/7, termasuk `Roster_per_departemen_tanpa_unit_tampil_untuk_rekan_satu_departemen`. Percobaan pertama gagal kompilasi karena kode uji (nama variabel `departemen` ganda), sudah diperbaiki |
| 4 | Seluruh proyek uji HR (scratch) | Tanpa kegagalan baru | 589/597 PASS; 8 FAIL = masalah lama yang sama (bagian 7) |
| 5 | Backend :7184 di-restart dari `qbe-att-1209d`; log startup & sesudahnya | 0 Error/Fatal | 0 |
| 6 | API Roster Unit Novi Desember (`att-1209-05-uji-t6.mjs`, hanya baca) | Kelompok departemen; anggota = perawat roster trial; tanpa departemen lain; tanpa hari libur | 6/6 PASS: satu kelompok `Department` "Departemen Keperawatan" (`organizationUnitId` kosong, `departmentId` Keperawatan); 18 anggota = 18 perawat roster trial; 0 pegawai departemen lain; Novi `isMe`; tidak ada Sabtu/Minggu/25 Des di daftar hari |
| 7 | Browser tab Roster Unit (tulis diblokir) | Grid departemen tampil | 2/2 PASS: judul "Roster Departemen Keperawatan", 18+ baris; baris Novi Sabtu 12 Des "Libur", Rabu 9 Des "JA", tanpa sel "HA". Screenshot sudah dilihat: 1–7 Des "Libur" (sebelum roster trial), Senin–Jumat "JA", baris Novi bertanda "Saya" |
| 8 | Lebar ponsel 390 px dengan tab Roster Unit terbuka (halaman baru + emulasi perangkat CDP) | Tanpa elemen yang melebarkan halaman | LULUS — `vw` 390, offenders 0; grid bergulir di dalam wadahnya. Ketukan Playwright sempat tertahan saat tata letak masih bergeser; sesudah halaman stabil, `elementFromPoint` di tengah tab mengenai tab itu sendiri (kartu filter berakhir di y=527, tab mulai y=543), jadi tidak ada tumpang-tindih |

**Status putaran 6: Selesai, lulus uji ulang 9 Desember 2026.** Perubahan belum di-commit: `MyScheduleSelfService.cs`,
`MyScheduleSelfServiceDtos.cs`, `MyScheduleTests.cs`, dan dokumen ini.

