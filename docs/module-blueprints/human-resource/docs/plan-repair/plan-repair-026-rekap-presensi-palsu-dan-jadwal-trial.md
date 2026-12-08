# PLAN-REPAIR-026 — Banner "Rekap presensi belum lengkap" palsu & jadwal semua pegawai untuk trial

| Field | Nilai |
| --- | --- |
| Tanggal | 8 Desember 2026 |
| Modul | Human Resource — Presensi (Absensi Karyawan / Presensi Saya) & Penjadwalan (Roster) |
| Ditemukan saat | Laporan pengguna: layar Absensi Karyawan akun Novi Ariyanti (perawat) |
| Planning asal | — (lanjutan [PLAN-REPAIR-024](plan-repair-024-layanan-mandiri-sdm-go-live.md) putaran 4: roster non-shift mulai 14 Des) |
| Repository terdampak | NewQuilvianSystemBackend (kode + data DB dev lewat API & SQL yang disetujui) |
| Status | Sedang dikerjakan |
| Alur | Laporan → Analisis → Plan & Repair → Implementasi → Testing ulang |

Persetujuan pengguna (8 Des 2026): "boleh, jalankan semua dengan pola A" — perbaiki kode + restart backend :7184,
hapus-lunak rekap palsu lewat SQL, buat roster lewat API (pegawai shift memakai pola A = Jam Kantor Senin–Jumat
08.00–17.00), libur nasional dijadikan libur, proses ulang 8 Des.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Hari tanpa jadwal & tanpa tap dicap "Belum Lengkap — Hanya tercatat 1 tap" → banner koreksi palsu | P0 | `HasMissingPunch` hanya bila ada tap atau jadwal; `IncompletePunch` hanya bila ada tap | ⏳ |
| M2 | 116 rekap palsu (58 pegawai × 6 & 7 Des) sudah tersimpan | P0 | Hapus-lunak rekap + pengecualian + segmen, ID dicadangkan | ⏳ |
| M3 | Tidak ada jadwal 8–13 Des untuk siapa pun; 34 pegawai shift tanpa roster sama sekali → Absen Pulang tertutup | P0 | Roster lewat API: non-shift 8–13 Des, pola A sementara 8 Des–31 Jan untuk 34 pegawai | ✅ |
| M4 | Roster non-shift 14 Des–31 Jan menjadwalkan Jam Kantor pada libur nasional (temuan T3 PLAN-REPAIR-024) | P1 | 25 Des, 1 Jan, 5 Jan → SHF-OFF lewat Hapus/Tambah Shift beralasan | ✅ |
| M5 | Absen masuk Novi 8 Des belum terolah | P1 | Proses ulang 8 Des sesudah jadwal ada | ⏳ |

**Ringkasan: 2 dari 5 perbaikan selesai.**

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

- **Perbaikan:** `POST …/attendance-management/processing/process-range` 8 Des sesudah backend baru berjalan.

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Uji unit `AttendanceStatusTests` (termasuk kasus baru) | PASS | |
| 2 | Build backend ke folder scratch | 0 error | |
| 3 | Cakupan roster 8 Des–31 Jan (DB) | 1 shift/pegawai/hari | 3.214 slot = 1; 31 slot Novi Jan = 0 (B5) |
| 4 | Rekap palsu aktif sesudah pembersihan | 0 | |
| 5 | API Novi: riwayat `IncompletePunch` Desember | Tidak ada rekap palsu | |
| 6 | API Novi: status absen | Absen Pulang tidak lagi diblokir "jadwal belum dapat diselesaikan" | |
| 7 | Browser: banner di Absensi Karyawan Novi | Banner palsu hilang | |
