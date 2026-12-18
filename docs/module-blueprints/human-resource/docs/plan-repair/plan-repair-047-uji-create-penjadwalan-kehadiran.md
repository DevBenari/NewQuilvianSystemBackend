# PLAN-REPAIR-047 — Uji create Penjadwalan & Kehadiran: roster draf, siaga dokter, dan koreksi atas nama

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Penjadwalan & Kehadiran |
| Ditemukan saat | Uji create dengan data nyata ([PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md](../PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md)) |
| Repository terdampak | NewQuilvianSystemBackend (M1, M2, M5), QuilvianSystemFrontendDev (M3, M4). Tanpa migration |
| Status | Selesai, lulus uji ulang live 15 Desember 2026. Backend `:7184` **belum** memakai perbaikan ini sampai dibangun ulang dan dinyalakan lagi |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Pada commit `e187f2f0` (backend) dan `83bc2d501` (frontend), komentar kode untuk M1–M3 masih tertulis "PLAN-REPAIR-046".
Nomor itu kemudian dipakai dokumen lain, sehingga komentarnya diganti menjadi 047 pada perubahan berikutnya.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Roster yang masih draf: menambah shift dari kisi selalu gagal "data yang sama sudah tercatat" | P0 | Shift ditambahkan ke baris pegawai yang sudah dimuat, bukan membuat baris kedua | ✅ |
| M2 | "Staf Terdaftar" tampil dua kali lipat (72 padahal 36) | P3 | Baris baru tidak lagi dihitung dua kali | ✅ |
| M3 | Tidak ada dokter yang bisa dipilih di Jadwalkan Siaga, sehingga menu Dokter Jaga tidak bisa dipakai | P0 | Pilihan petugas diambil dari periode roster terpilih, sama dengan dialog Cadangan | ✅ |
| M4 | Koreksi presensi atas nama pegawai tersimpan bergeser 7 jam (08.00 WIB menjadi 15.00 WIB) | P0 | Jam dikirim sebagai WIB; jam kosong tidak dikirim; jam pulang shift malam jatuh di hari berikutnya | ✅ |
| M5 | Koreksi atas nama berhenti di Draf: tidak pernah sampai ke penyetuju dan tidak bisa dilanjutkan | P0 | Langsung diajukan ke atasan langsung pegawai; bila gagal, draf dibatalkan | ✅ |

---

## 2. Penyebab dan perbaikan

### M1 — Tambah shift di roster draf

- **Bukti:** `POST roster-periods/{id}/assignments` → 409; log `23505 … IX_TrxRosterAssignment_RosterPeriodId_WorkforceProfileId`.
- **Penyebab:** kisi baru tampil sesudah "Muat Staf Unit", yang membuat satu baris per pegawai. `AddAssignmentAsync` lalu
  selalu membuat baris baru untuk pegawai yang sama, sedangkan basis data hanya mengizinkan satu baris per pegawai per
  periode. Jalur roster terbit sudah memakai baris yang ada, sehingga hanya roster draf yang rusak.
- **Perbaikan:** `RosterPeriodService.AddAssignmentAsync` mencari baris yang ada lebih dulu. "Terapkan Pola" dan "Salin
  Periode Lalu" tidak terdampak masalah ini.

### M2 — Jumlah staf dobel

Baris baru dimasukkan ke koleksi periode dua kali: sekali otomatis oleh EF, sekali oleh kode. Diperbaiki di "Muat Staf
Unit", "Salin Periode Lalu", dan "Terapkan Pola". Roster lama yang jumlahnya terlanjur dobel menjadi benar saat stafnya
dimuat ulang.

### M3 — Dokter tidak bisa dipilih

- **Penyebab:** pilihan petugas memakai daftar penempatan jabatan (`WfpPositionAssignment`). Seluruh 12 dokter di DB dev
  tidak punya catatan itu, karena data dokter dikelola terpisah dari pegawai.
- **Perbaikan:** petugas dipilih dari periode roster di atasnya. Petugas yang belum ada dimuat dulu lewat Jadwal Bulanan;
  petunjuknya tampil di form.

### M4, M5 — Koreksi presensi atas nama pegawai

- **Penyebab M4:** layar mengirim `…T08:00:00Z`. Huruf `Z` berarti UTC, padahal jam yang diisi WIB.
- **Penyebab M5:** `AttendanceCorrectionOnBehalfService` hanya menyimpan Draf, dan layar SDM tidak punya tombol untuk
  melanjutkan. Draf itu juga menolak pengajuan berikutnya pada hari yang sama.
- **Perbaikan M5:** sesudah disimpan, koreksi langsung diajukan dengan **pegawai sebagai pemohon**, sehingga penyetujunya
  atasan langsung pegawai, bukan atasan petugas SDM (`HRD-DEC-028`: tetap memakai alur persetujuan koreksi yang berlaku).
  Bila pengajuan gagal, misalnya pegawai tidak punya atasan, draf dihapus dan pesannya ditampilkan. Pegawai tanpa akun
  aktif ditolak sejak awal (422).

---

## 3. File yang diubah

| File | Masalah |
| --- | :---: |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/SchedulingManagement/Services/RosterPeriodService.cs` | M1, M2 |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/AttendanceManagement/Services/AttendanceCorrectionOnBehalfService.cs` | M5 |
| `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/AttendanceManagement/Services/AttendanceCorrectionService.cs` | M5 |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/PublishedRosterTests.cs` | M1, M2 (3 uji baru) |
| `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/AttendanceCorrectionOnBehalfTests.cs` | M5 (3 uji baru) |
| `QuilvianSystemFrontendDev/src/components/view/hr/scheduling/modals/OnCallAssignmentFormModal.jsx` | M3 |
| `QuilvianSystemFrontendDev/src/utils/hr/scheduling/on-call-call-utils.js`, `src/lib/constants/hr/scheduling/scheduling-constants.js` | M3 |
| `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-monitoring-view.jsx` | M4 |
| `QuilvianSystemFrontendDev/src/utils/hr/attendance/on-behalf-correction-utils.js` (baru) | M4 |
| `QuilvianSystemFrontendDev/tests/unit/hr-on-call-call-utils.test.mjs`, `tests/unit/hr-attendance-on-behalf-correction.test.mjs` (baru) | M3, M4 |

---

## 4. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Uji unit backend jadwal (roster, cakupan unit, perubahan jadwal, jadwal saya) | 69/69 lulus; 2 uji baru M1 dan M2 terbukti gagal pada kode lama |
| Uji unit backend koreksi atas nama dan gangguan mesin | 7/7 lulus |
| Roster draf Keperawatan: muat staf → 3 shift → audit → terbit | Lulus; staf 36 dari 36, 3 shift |
| Roster draf Farmasi dengan pegawai yang masih didampingi | Audit menolak terbit (aturan B7), sesuai aturan keselamatan |
| Jadwalkan Siaga untuk dr. Bambang dan dr. Rendy, lalu panggilan berantai | Lulus; Kedaluwarsa → Ditolak → Selesai |
| Koreksi atas nama Hadi 14 Des 08.00–17.00 WIB | Lulus; disetujui Kepala Instalasi Farmasi, rekap menjadi Hadir 08.00–17.00 WIB |
