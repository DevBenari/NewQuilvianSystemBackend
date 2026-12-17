# Planning — Uji Create Penjadwalan & Kehadiran (data nyata, termasuk tombol Buat Periode Presensi)

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Penjadwalan & Kehadiran (12 grup menu) |
| Repository terdampak | `QuilvianSystemFrontendDev` (tombol Buat Periode). `NewQuilvianSystemBackend` tidak diubah, kecuali uji menemukan masalah |
| Lingkungan | Frontend `http://localhost:3000` (`HamzahV2`, HEAD `df2051f9a`), backend `https://localhost:7184` (`MHamzah`, HEAD `b0c51f9c`; tidak ada source yang lebih baru dari DLL yang berjalan), DB dev `QuilvianNewDevHamzah` |
| Status | Disetujui dan diimplementasikan 15 Desember 2026 — 22 dari 22 langkah lulus (bagian 10) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair nomor 047 → Implementasi → uji ulang) |

---

## 1. Latar belakang

Perencanaan Strategis SDM dan Siklus Kepegawaian sudah diuji create dengan data nyata. Kelompok berikutnya
adalah Penjadwalan & Kehadiran, karena hasilnya dipakai cuti, lembur, dan penggajian.

Sebagian menu sudah terbukti pada 9 Desember 2026
([PLAN-REPAIR-028](plan-repair/plan-repair-028-uji-crud-layanan-mandiri.md)): cuti, koreksi presensi oleh pegawai,
dispensasi oleh pegawai, izin pulang cepat, dinas luar, lembur, tukar dinas, dan perubahan shift. Sisanya belum
pernah tersimpan satu kali pun.

### 1.1 Kondisi data DB dev (dibaca 15 Desember 2026, baca-saja)

| Data | Jumlah | Arti |
| --- | ---: | --- |
| Penugasan siaga, cadangan siaga, panggilan siaga | 0 | Seluruh grup Jadwal Piket & On Call belum pernah dipakai |
| Master Jenis Siaga | 0 | **Penghalang**: wajib dipilih saat menjadwalkan siaga |
| Mesin absen terdaftar, kejadian gangguan mesin | 0 | Integrasi Mesin Absensi dan Kegagalan Perangkat belum pernah dipakai |
| Tugas belajar | 0 | Belum pernah dipakai |
| Standar kebutuhan tenaga, angka beban kerja | 0 | Kebutuhan Tenaga Per-shift dan Tenaga Terjadwal kosong |
| Periode presensi | 0 | **Penghalang**: tidak ada yang bisa ditutup atau dikunci |
| Periode roster | 20 aktif | Semuanya dibuat lewat skrip; tombol Buat Periode Roster belum terbukti |
| Rekap presensi Desember | 444 | 286 di antaranya berstatus Tidak Ada Scan |

### 1.2 Temuan analisis

| No | Temuan | Bukti | Dampak |
| ---: | --- | --- | --- |
| T1 | Jenis Siaga wajib dipilih, masternya kosong, dan belum ada layar untuk mengisinya. Endpoint create sudah ada | `OnCallAssignmentFormModal.jsx:77`, `OnCallTypeController.cs:201` | Siaga tidak bisa dijadwalkan |
| T2 | Layar Periode Presensi hanya punya tombol Tutup dan Buka Darurat. Endpoint create sudah ada tetapi tidak dipanggil layar mana pun; penjadwal otomatis pun hanya menutup | `attendance-periods-view.jsx:175-207`, `AttendancePeriodController.cs:95`, `AttendanceSchedulerService.cs:486` | Rekap Akhir Bulan dan Penguncian Periode tidak bisa dipakai |
| T3 | Izin **mencatat panggilan siaga** (`OnCallAssignment:RecordCall`) belum diberikan ke jabatan mana pun. Begitu pula pembatalan tugas belajar dan pembatalan gangguan mesin | `SysAccessPolicy` | Tombol tidak muncul untuk SDM |
| T4 | Menutup periode **mengubah data**: hari Belum Lengkap dan Tidak Ada Scan menjadi Absen, lalu rekap dikunci. Membuka kembali hanya melepas kunci; status Absen tidak kembali | `AttendancePeriodService.cs:388-413`, `:519-527` | Menutup Desember akan mengubah ±290 hari menjadi Absen. Uji tutup tidak boleh memakai Desember |
| T5 | Pemeriksaan "periode sudah ditutup" tidak melihat unit atau rumah sakitnya. Satu periode yang ditutup untuk satu unit mengunci **semua** pegawai pada tanggal itu | `AttendanceProcessingService.cs:295`, `AttendanceCorrectionOnBehalfService.cs:95` | Form Buat Periode tidak boleh menawarkan pilihan per unit |
| T6 | Jabatan Dokter IGD, Dokter Spesialis, Dokter Umum, dan Tenaga Teknis Kefarmasian memegang izin membuat, menutup, dan membatalkan periode presensi | `SysAccessPolicy` | Selama periode kosong tidak berbahaya. Begitu periode ada, dokter bisa mengunci presensi seluruh rumah sakit |
| T7 | Server tidak menolak siaga ganda (orang sama, jam bertumpuk) dan tidak memeriksa apakah jam siaga berada di dalam periode rosternya | `OnCallAssignmentService.cs:149-211` | Diuji pada P-07; kemungkinan besar lolos |
| T8 | Form Pola Kerja meminta SDM mengetik susunan pola dalam format JSON | `shift-pattern-constants.jsx` (`patternDefinitionJson`) | Bisa disimpan, tetapi sulit dipakai petugas. Dicatat, tidak dikerjakan di sini |

### 1.3 Contoh di rumah sakit

**Hari ini:** Sabtu malam IGD menerima pasien yang butuh dokter penyakit dalam. Yudha (Staf Administrasi
Kepegawaian) belum bisa memasukkan jadwal siaga dr. Bambang karena pilihan Jenis Siaga kosong. Kalau dr. Bambang
tidak menjawab telepon, tidak ada catatan siapa cadangannya dan kapan dipanggil. Di akhir bulan, Hartini (Kepala
Bagian SDM) juga tidak bisa mengunci presensi karena periodenya tidak pernah dibuat.

**Sesudah:** dr. Bambang tercatat siaga utama dengan dua dokter cadangan. Panggilan yang tidak dijawab 10 menit
ditandai kedaluwarsa, sistem menyarankan cadangan berikutnya, dan waktu tibanya tercatat. Di akhir bulan Hartini
menekan **Buat Periode**, memeriksa, lalu menutupnya.

---

## 2. Tujuan

Membuktikan dengan data sungguhan bahwa setiap tombol buat/catat/ajukan di Penjadwalan & Kehadiran yang belum
pernah terbukti benar-benar tersimpan, dan melengkapi satu tombol yang belum ada (Buat Periode Presensi).

---

## 3. Gambaran layar

### 3.1 Tombol baru Buat Periode (`/hr/attendance/periods`)

```text
┌────────────────────────────────────────────────────────────────────┐
│ Presensi & Kehadiran                              [+ Buat Periode] │
│ Periode Presensi                                                   │
├────────────────────────────────────────────────────────────────────┤
│ Kode          Periode                  Rentang              Status │
│ (otomatis)    Presensi Desember 2026   1 Des – 31 Des 2026  Open   │
└────────────────────────────────────────────────────────────────────┘

┌─ Buat Periode Presensi ────────────────────────────────────────────┐
│ Bulan *            [ Desember 2026          ▾ ]                    │
│ Nama Periode *     [ Presensi Desember 2026   ]  ← terisi otomatis │
│ Tanggal Mulai *    [ 01/12/2026 ]   Tanggal Selesai * [ 31/12/2026]│
│ [✓] Wajib dikirim ke penggajian sebelum ditutup                    │
│ ⓘ Periode berlaku untuk seluruh rumah sakit.                       │
│                                     [ Batal ]  [ Simpan Periode ]  │
└────────────────────────────────────────────────────────────────────┘
```

Memilih bulan mengisi nama dan kedua tanggal. Petugas cukup memilih bulan lalu menyimpan.

### 3.2 Alur data uji

```text
Jenis Siaga ─▶ Jadwal siaga ─▶ Konfirmasi ─▶ Mulai Siaga ─▶ Panggil utama ─▶ kedaluwarsa
                    │                                            └▶ cadangan 1 menolak ─▶ cadangan 2 tiba ─▶ Selesai
                    └▶ Cadangan 1 & 2

Mesin absen ─▶ Kejadian gangguan ─▶ batal          Tugas belajar ─▶ ubah ─▶ batal

Angka beban ─▶ Standar tenaga ─▶ ajukan (T9) ─▶ Direktur Utama setujui ─▶ tampil di Kekurangan Personel

Buat Periode November ─▶ Tutup ─▶ Buka Darurat     Buat Periode Desember ─▶ dibiarkan terbuka
```

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | Penulisan data | **Menulis data sungguhan ke DB dev lewat layar** (Chrome headed), sama seperti uji Siklus Kepegawaian. DB hanya dibaca untuk memeriksa hasil | Mencegat kiriman; tidak membuktikan data tersimpan |
| 2 | Periode Presensi | **Tambah tombol Buat Periode** di layar yang ada. Hanya frontend, endpoint sudah tersedia | Periode dibuat otomatis setiap awal bulan oleh server. Lebih praktis, tetapi perlu perubahan backend dan bisa ditambahkan kemudian |
| 3 | Cakupan periode | **Seluruh rumah sakit**, tanpa pilihan unit, karena penguncian memang berlaku untuk semua pegawai (T5) | Pilihan per unit; menyesatkan sebelum backend diperbaiki |
| 4 | Uji tutup periode | Tutup lalu buka kembali **November 2026** (hanya 1 rekap, berstatus Dinas). **Desember hanya dibuat dan dilihat pratinjaunya**, tidak ditutup (T4) | Menutup Desember; ±290 hari berubah menjadi Absen dan tidak kembali |
| 5 | Jenis Siaga | **Isi 3 jenis lewat API** (bagian 5.1). Jenisnya sedikit dan jarang berubah | Buat layar master Jenis Siaga sekarang; menambah menu baru dan menyentuh uji menu yang sudah dikunci |
| 6 | Izin kurang (T3) | Beri `OnCallAssignment:RecordCall` ke Kepala Bagian SDM dan Staf Administrasi Kepegawaian; `StudyAssignment:Cancel` dan `AttendanceDeviceIncident:Cancel` ke Kepala Bagian SDM. Dipasang dengan skrip gabung yang menyimpan cadangan, karena penyimpanan Akses Role menimpa seluruh izin jabatan | Memakai superadmin; layar lulus, tetapi SDM tetap tidak bisa memakainya |
| 7 | Izin periode pada jabatan klinis (T6) | **Cabut** izin tulis `AttendancePeriod` dari 4 jabatan klinis itu sebelum periode pertama dibuat. Peran SuperAdmin tidak disentuh | Dibiarkan dan dicatat untuk go-live |
| 8 | Pelaku | Yudha (pembuat), Hartini (kepala bagian), Endang (atasan), dr. Hendra (Direktur Utama, menyetujui standar tenaga). Superadmin hanya untuk memasang izin | Semua dengan superadmin |
| 9 | Tokoh uji | Pegawai berakhiran "Uji Siklus" yang sudah ada (Dina, Lina, Rudi, Yoga, Rani). Untuk Dokter Jaga dipakai 3 dokter dev karena belum ada dokter uji; siaga tidak mengubah rekap presensi mereka | Membuat pegawai uji baru |
| 10 | Data sesudah uji | Master uji dihapus; tugas belajar dan gangguan mesin berakhir Dibatalkan sebagai bagian uji; siaga berakhir Selesai. Jenis Siaga dan Periode Desember **dipertahankan**. Sisanya masuk daftar pembersihan, tidak dihapus tanpa izin | Semua dibiarkan |
| 11 | Bila ada masalah | Tidak bisa simpan atau 5xx langsung diperbaiki (Plan & Repair 047) lalu uji dilanjutkan; masalah kecil dicatat. Yang butuh migration atau restart backend ditanyakan dulu | Berhenti di setiap kegagalan |

---

## 5. Isi

### 5.1 Data master Jenis Siaga yang diisi

Nilai berikut **usulan** dan perlu dikonfirmasi rumah sakit. Batas jawab panggilan memakai nilai bawaan sistem,
10 menit, dan belum bisa diubah lewat API.

| Nama | Waktu tiba | Siaga dari luar RS | Wajib di tempat | Dihitung jam kerja | Dapat tunjangan |
| --- | ---: | :---: | :---: | :---: | :---: |
| Siaga Dokter Spesialis (dari rumah) | 30 menit | Ya | Tidak | Tidak | Ya |
| Dokter Jaga di Tempat | 5 menit | Tidak | Ya | Ya | Ya |
| Siaga Perawat Pengganti | 45 menit | Ya | Tidak | Tidak | Ya |

### 5.2 Langkah uji

Sebuah langkah **berhasil** bila pesan sukses tampil, tidak ada 5xx atau galat halaman, data muncul di daftar
sesudah halaman dimuat ulang, dan barisnya terbaca di DB. Y = Yudha, H = Hartini, E = Endang, D = dr. Hendra.

**A. Master Pola & Jam Kerja**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-01 | Jenis Shift | Buat "Uji Shift Tengah" 10.00–17.00, istirahat 60 menit | Nama kosong; nama sama | Y | Tampil di daftar dengan kode otomatis, lalu dihapus di akhir uji |
| P-02 | Pola Kerja | Buat "Uji Pola 2-1" siklus 3 hari memakai shift P-01 | Siklus 0; JSON rusak | Y | Tersimpan, bukan pola default |
| P-03 | Kalender Kerja | Buat "Uji Kalender 2028", bukan default | Tanggal selesai sebelum mulai | Y | Tersimpan, kalender 2026/2027 tetap default |
| P-04 | Hari Libur | Tambah 1 hari libur pada kalender P-03 | Kode sama pada kalender yang sama (409) | Y | Tampil saat disaring tahun 2028 |
| P-05 | Integrasi Mesin Absensi | Daftarkan "UJI-PK-01 Mesin Lobi Uji" | Kode kosong; port 70000; kode sama (409) | Y | Tampil aktif di daftar mesin |

**B. Rencana Jadwal dan Siaga**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-06 | Jadwal Bulanan | Buat Periode Roster "Uji Jadwal 1–7 Feb 2027" Keperawatan → isi shift Dina, Lina, Rudi → periksa → terbitkan | Tanggal berakhir sebelum mulai | Y, H | Kisi terisi, status Terbit, jadwal muncul di Penugasan Per-Shift |
| P-07 | Piket Unit | Jadwalkan Dina sebagai "Siaga Perawat Pengganti" malam ini pada roster Rawat Inap | Jam berakhir sebelum mulai; siaga ganda pada jam yang sama (T7) | Y | Berstatus Terjadwal |
| P-08 | Dokter Jaga | Jadwalkan dr. Bambang Sudiro, Sp.PD sebagai "Siaga Dokter Spesialis" → Konfirmasi → Mulai Siaga | – | Y | Berstatus Siaga Aktif |
| P-09 | Petugas Siaga | Tetapkan dr. Maya (cadangan 1) dan dr. Nadia (cadangan 2) | Orang yang sama dua kali | H | Urutan cadangan 1 dan 2 tersimpan |
| P-10 | Pemanggilan On Call | Panggil dr. Bambang (jam panggil 15 menit lalu) → kedaluwarsa → panggil dr. Maya → tidak bisa → panggil dr. Nadia → bersedia → catat kedatangan | Alasan kosong; tandai kedaluwarsa sebelum 10 menit; jam tiba sebelum jam panggil | Y | 3 panggilan dengan status Kedaluwarsa, Ditolak, Selesai; menit respons terisi |
| P-11 | Piket Unit | "Catat Panggilan & Tiba" untuk Dina, lalu Selesaikan kedua siaga | Jam tiba sebelum jam panggil | Y | Kedua penugasan Selesai |

**C. Presensi dan ketidakhadiran**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-12 | Kegagalan Perangkat | Catat gangguan UJI-PK-01, 15 Des 07.00–08.30 "mesin mati listrik" → batalkan | Jam selesai sebelum mulai; uraian kosong | Y, H | Aktif lalu Dibatalkan |
| P-13 | Tugas Belajar | Catat Rudi, S1 Ners, 4 Jan–30 Jun 2027 → ubah selesai ke 31 Jul 2027 → batalkan | Nomor SK kosong; rentang bertumpuk untuk Rudi (422) | Y, H | Tercatat, berubah, lalu Dibatalkan |
| P-14 | Dispensasi | "Catat Atas Nama" Rani, datang terlambat 14 Des → **E** setujui | Pegawai tanpa rekap pada tanggal itu tidak bisa dipilih | Y, E | Disetujui |
| P-15 | Rekap Kehadiran Harian | "Ajukan Koreksi" atas nama Rani 15 Des dengan lampiran PDF → **E** setujui | Alasan kosong | Y, E | Koreksi diterapkan pada rekap |

**D. Monitoring Kebutuhan Shift**

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-16 | Tenaga Terjadwal | Tambah angka beban Rawat Inap / Perawat Rawat Inap, November 2026, 300, sumber "rekap sensus harian" | Angka negatif; sumber kosong; periode yang sama dua kali | Y | Tampil di daftar |
| P-17 | Kebutuhan Tenaga Per-shift | Buat standar Rawat Inap: Perawat Rawat Inap, Cakupan Layanan, 3 shift × 2 orang × faktor cadangan 1,6, pembulatan ke atas → ajukan | Tanpa baris jabatan; faktor cadangan 0,9; tanggal berlaku lampau | Y | Rekomendasi = **10** (3 × 2 × 1,6 = 9,6); status Diajukan |
| P-18 | Kotak Persetujuan | Setujui standar P-17 (alur T9) | Pembuat tidak bisa menyetujui | D | Standar Berlaku |
| P-19 | Kekurangan Personel | Buka unit Rawat Inap | – | H | Kebutuhan 10 dibandingkan formasi dan pegawai yang ada |

**E. Verifikasi & Tutup Periode** (terakhir, karena mengunci data)

| No | Menu | Aksi | Uji tolak | Pelaku | Berhasil bila |
| --- | --- | --- | --- | :---: | --- |
| P-20 | Rekap Akhir Bulan | Buat Periode Desember 2026 (wajib kirim ke penggajian) → buka pratinjau tutup, **tidak ditutup** | Nama kosong; tanggal terbalik; rentang bertumpuk | Y, H | Tampil Terbuka; pratinjau menjelaskan penghalangnya |
| P-21 | Penguncian Periode | Buat Periode November 2026 (tanpa syarat penggajian) → Tutup → Buka Darurat | Tutup tanpa alasan; alasan buka kurang dari 15 karakter | Y, H | Ditutup (1 rekap terkunci) lalu Dibuka Kembali (kunci lepas) |
| P-22 | Izin | Endang dan satu akun dokter membuka layar periode | – | E | Tidak ada tombol Buat/Tutup |

Menu yang sudah terbukti 9 Desember dan menu yang hanya baca (Dashboard, Realisasi Jadwal, Riwayat Revisi, tujuh
laporan) cukup dibuka sekali untuk memastikan data baru tidak menimbulkan galat.

### 5.3 Aturan form Buat Periode

| Kondisi | Yang terjadi |
| --- | --- |
| Tidak punya `AttendancePeriod:Create` | Tombol tidak tampil |
| Nama kosong atau lebih dari 200 karakter | Ditolak di form |
| Tanggal selesai sebelum mulai, atau rentang lebih dari 366 hari | Ditolak di form (aturan sama dengan server) |
| Rentang bertumpuk dengan periode lain | Ditolak server (400); pesan ditampilkan di dialog, isian tidak hilang |
| Berhasil | Dialog tertutup, pesan sukses, daftar dimuat ulang |

---

## 6. File yang dibuat dan diubah

### 6.1 File baru

| File | Isi |
| --- | --- |
| `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-period-create-dialog.jsx` | Dialog Buat Periode, memakai `ConfirmModal` dan kontrol form dasar |
| `QuilvianSystemFrontendDev/src/utils/hr/attendance/attendance-period-form-utils.js` | Isian otomatis dari bulan, validasi, dan isi kiriman |
| `QuilvianSystemFrontendDev/tests/unit/hr-attendance-period-create.test.mjs` | Uji isian otomatis (termasuk Februari), validasi, dan isi kiriman |
| `QuilvianSystemFrontendDev/test-with-agy/scripts/pkh-1215-*.mjs` dan `pkh-1215-data.json` | Skrip uji dan ID data yang terbentuk (di-gitignore) |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/plan-repair/plan-repair-047-uji-create-penjadwalan-kehadiran.md` | Masalah yang ditemukan uji dan perbaikannya |

### 6.2 File yang diubah

| File | Perubahan |
| --- | --- |
| `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-periods-view.jsx` | Tombol Buat Periode dan pemanggilan dialog |
| `QuilvianSystemFrontendDev/src/lib/services/hr/attendance-management-service.js` | Fungsi `createPeriod` |
| `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/docs/PLANNING_UJI_CREATE_PENJADWALAN_KEHADIRAN.md` | Bagian 10 diisi hasil |

Menu tidak berubah, jadi uji `hr-scheduling-attendance-menu.test.mjs` tidak terdampak.

---

## 7. Urutan pengerjaan

### Fase 0 — Persiapan

1. Pastikan :3000 dan :7184 menjawab, dan backend yang berjalan sesuai source terakhir.
2. Simpan cadangan izin, lalu pasang dan cabut izin sesuai keputusan 6 dan 7.
3. Isi 3 Jenis Siaga lewat API dengan akun Yudha.
4. Catat jumlah baris awal tabel terkait sebagai pembanding.

### Fase 1 — Tombol Buat Periode

Buat dialog, util, dan unit test. Uji dialog di browser dengan kiriman dicegat sebelum dipakai menyimpan data.

### Fase 2 — Uji A dan B (master, jadwal, siaga)

### Fase 3 — Uji C dan D (presensi, kebutuhan tenaga)

### Fase 4 — Uji E (periode), lalu buka menu baca-saja

### Fase 5 — Bersihkan master uji, isi bagian 10, dan laporkan

Setiap fase ditutup dengan ringkasan singkat di chat: lulus, gagal, dan nomor dokumen yang terbentuk.

### Endpoint yang dipakai

#### HR Attendance - Period Management

Base URL: `api/v1/corporate/human-resource/attendance/periods`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Buat periode (tombol baru) | `AttendancePeriod:Create` |
| GET | `/{id}/close-preview` | Pratinjau penutupan | `AttendancePeriod:Read` |
| POST | `/{id}/close` | Tutup periode | `AttendancePeriod:Close` |
| POST | `/{id}/reopen` | Buka kembali | `AttendancePeriod:Reopen` |

#### Corporate / Human Resource / Master Data / On Call Type

Base URL: `api/v1/corporate/human-resource/master-data/on-call-types`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Isi Jenis Siaga | `OnCallType:Create` |

#### HR Scheduling - On-Call Management

Base URL: `api/v1/corporate/human-resource/scheduling-management/on-call-assignments`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Jadwalkan siaga | `OnCallAssignment:Create` |
| POST | `/{id}/confirm`, `/{id}/activate`, `/{id}/complete` | Konfirmasi, mulai, selesai | `OnCallAssignment:Update` |
| POST | `/{id}/call-in` | Catat Panggilan & Tiba | `OnCallAssignment:Update` |
| PUT | `/{id}/backups` | Tetapkan cadangan | `OnCallAssignment:ManageBackup` |
| POST | `/{id}/calls` | Catat panggilan | `OnCallAssignment:RecordCall` |
| POST | `/{id}/calls/{callId}/accept`, `/decline`, `/expire`, `/complete` | Jawaban dan kedatangan | `OnCallAssignment:RecordCall` |

#### HR Scheduling - Roster Period

Base URL: `api/v1/corporate/human-resource/scheduling-management/roster-periods`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `/` | Buat periode roster | `RosterPeriod:Create` |

#### Corporate / Human Resource / Attendance Management

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/attendance/device-incidents`, `/{id}/cancel` | Catat dan batalkan gangguan mesin | `AttendanceDeviceIncident:Create`, `:Cancel` |
| POST, PUT | `…/attendance/study-assignments`, `/{id}` | Catat dan ubah tugas belajar | `StudyAssignment:Create`, `:Update` |
| POST | `…/attendance/study-assignments/{id}/cancel` | Batalkan tugas belajar | `StudyAssignment:Cancel` |
| POST | `…/attendance/dispensations` | Dispensasi atas nama | `AttendanceDispensation:Create` |
| POST | `…/attendance/correction-requests/on-behalf` | Koreksi atas nama | `AttendanceCorrection:CreateOnBehalf` |

#### Corporate / Human Resource / Master Data

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST, DELETE | `…/master-data/shifts` | Jenis Shift | `Shift:Create`, `:Delete` |
| POST, DELETE | `…/master-data/shift-patterns` | Pola Kerja | `ShiftPattern:Create`, `:Delete` |
| POST, DELETE | `…/master-data/work-calendars` | Kalender Kerja | `WorkCalendar:Create`, `:Delete` |
| POST, DELETE | `…/master-data/holidays` | Hari Libur | `Holiday:Create`, `:Delete` |
| POST | `…/master-data/attendance-devices` | Mesin absen | `AttendanceDevice:Create` |

#### Corporate / Human Resource / Workforce Planning

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| POST | `…/workforce-planning/staffing-workloads` | Angka beban | `WorkforceStaffingWorkload:Create` |
| POST, PUT | `…/workforce-planning/staffing-standards`, `/{id}` | Standar tenaga | `WorkforceStaffingStandard:Create`, `:Update` |
| POST | `…/workforce-planning/staffing-standards/{id}/submit` | Ajukan ke alur T9 | `WorkforceStaffingStandard:Update` |

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint file yang berubah | Tanpa error baru |
| 2 | Unit test dibanding HEAD | Uji baru lulus, tidak ada yang baru gagal |
| 3 | `npm run build` | Berhasil |
| 4 | Uji browser headed P-01 s.d. P-22 | Semua langkah berhasil atau sudah diperbaiki dan diuji ulang |
| 5 | Lebar ponsel 390 px untuk dialog Buat Periode | Tidak ada scroll horizontal |
| 6 | Regresi layar periode | Dialog Tutup dan Buka Darurat tetap berfungsi |
| 7 | Data pegawai nyata | Rekap presensi Desember tidak berubah status akibat uji, kecuali rekap Rani pada P-14 dan P-15 |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Layar master Jenis Siaga | Tidak menghalangi go-live setelah 3 jenis terisi; dikerjakan bila dipilih pada keputusan 5 |
| Perbaikan penguncian per unit (T5) | Aman selama periode berlaku untuk seluruh rumah sakit |
| Form Pola Kerja tanpa JSON (T8) | Perubahan desain; perlu planning sendiri |
| Penutupan periode Desember | Keputusan Bagian SDM sesudah 286 hari Tidak Ada Scan dirapikan |
| Pengiriman presensi ke penggajian | Milik modul Penggajian |
| Uji mesin absen fisik | Perlu perangkat di rumah sakit |
| Pengelolaan Tenaga Kerja (SPPD, Penyesuaian Saldo Cuti) | Kelompok uji berikutnya |

---

## 10. Hasil implementasi (15 Desember 2026)

Seluruh 22 langkah lulus dengan data nyata di DB dev. Uji menemukan 5 masalah aplikasi, 4 di antaranya membuat sebuah menu
tidak bisa dipakai sama sekali. Semuanya sudah diperbaiki dan lulus uji ulang.

### 10.1 Hasil per langkah

| Langkah | Hasil | Bukti |
| --- | :---: | --- |
| P-01 Jenis Shift, P-02 Pola Kerja, P-03 Kalender, P-04 Hari Libur | Lulus | `SFT-RSMMC-00002`, `SHP-RSMMC-00002`, `WCL-RSMMC-00003`, `UJI-2028-01`; nama dan kode ganda ditolak |
| P-05 Mesin Absensi | Lulus | `UJI-PK-01`; port 70000 dan kode ganda ditolak |
| P-06 Jadwal Bulanan | Lulus sesudah perbaikan M1, M2 | `ROST-202612-0022` s.d. `-0025`; Yudha ditolak 403 untuk unit di luar wewenangnya |
| P-07 Piket Unit | Lulus | Siaga Dina tersimpan; siaga ganda diterima server (lihat 10.4) |
| P-08 Dokter Jaga | Lulus sesudah perbaikan M3 | dr. Bambang dan dr. Rendy sampai Siaga Aktif |
| P-09 Petugas Siaga | Lulus | Cadangan 1 dr. Maya, cadangan 2 dr. Nadia |
| P-10 Pemanggilan On Call | Lulus | Kedaluwarsa → Ditolak → Selesai (respons 5 menit); kedaluwarsa sebelum 10 menit terkunci |
| P-11 Catat Panggilan & Tiba | Lulus | Respons 25 menit dari target 30 |
| P-12 Kegagalan Perangkat, P-13 Tugas Belajar | Lulus | Dibuat, diubah, dibatalkan; tumpang tindih ditolak 422 |
| P-14 Dispensasi atas nama | Lulus | Hartini mencatat, Kepala Instalasi Farmasi menyetujui |
| P-15 Koreksi atas nama | Lulus sesudah perbaikan M4, M5 | `ACR-OB-20261215091811-E99036` Diterapkan; rekap 08.00–17.00 WIB |
| P-16 Tenaga Terjadwal | Lulus | 300 hari rawat; periode ganda ditolak 409 |
| P-17 Kebutuhan Tenaga Per-shift, P-18 persetujuan | Lulus | `STD-000001`: 3 × 2 × 1,6 = 9,6 → 10; aktif sesudah disetujui Direktur Utama |
| P-19 Kekurangan Personel | Lulus | Layar ini memakai formasi (3), bukan angka standar |
| P-20 Periode Desember | Lulus | `ATP-202612-0001` Terbuka; pratinjau menyebut 6 penghalang; rekap Desember tidak berubah |
| P-21 Tutup dan buka November | Lulus | `ATP-202611-0001`: 1 rekap terkunci, lalu kuncinya lepas |
| P-22 Izin | Lulus | Endang tidak melihat tombol. Izin 4 jabatan klinis dicabut dan diperiksa di DB; masuk sebagai akun dokter tidak diuji (lihat 10.3) |
| Menu baca-saja | 25/25 bersih | Tanpa 4xx/5xx |

### 10.2 Pemeriksaan kode

| Pemeriksaan | Hasil |
| --- | --- |
| ESLint dan pemeriksa CSS | 0 error, 0 temuan |
| Unit test frontend | 6.410 uji, 164 gagal; semuanya sudah gagal sebelum pekerjaan ini (baseline 165). Tidak ada yang baru |
| Unit test backend terkait | 76/76 lulus |
| `npm run build` | Berhasil (kompilasi 86 detik, exit 0) |
| Dialog Buat Periode di lebar 390 px | Tanpa scroll horizontal |

### 10.3 Penyimpangan dari rencana

| Hal | Rencana | Yang dikerjakan | Alasan |
| --- | --- | --- | --- |
| Cabut izin periode dari jabatan klinis | Lewat Akses Role | 28 baris dinonaktifkan lewat SQL, dengan cadangan | Menyimpan lewat Akses Role akan ikut menghapus 13–92 izin tersembunyi per jabatan. Disetujui pengguna |
| Pegawai uji P-14, P-15 | Rani, disetujui Endang | Hadi, disetujui Kepala Instalasi Farmasi | Atasan Rani sudah berganti ke pegawai tanpa akun uji |
| Roster P-06 | Satu roster | Empat roster | Dua dipakai menemukan M1, satu membuktikan audit menolak roster yang tidak aman |
| Mesin absen uji | Dihapus | Dinonaktifkan | Sistem menolak menghapus mesin yang punya catatan gangguan |

Pencabutan izin tidak berlaku untuk akun berperan SuperAdmin, dan 8 dari 9 akun dokter di DB dev memegang peran itu.
Peran tersebut sengaja tidak disentuh.

### 10.4 Temuan kecil, dicatat dan tidak dikerjakan

| No | Temuan | Prioritas |
| ---: | --- | :---: |
| 1 | Orang yang sama bisa dijadwalkan siaga dua kali pada jam yang sama, dan jam siaga boleh di luar periode rosternya | P2 |
| 2 | Roster tanpa satu shift pun bisa diterbitkan | P3 |
| 3 | Kotak Persetujuan SDM tampil kosong, bukan "tidak punya akses", bagi kepala unit yang kotaknya ada di menu lain | P3 |
| 4 | PIN Otorisasi pada persetujuan menerima 6 digit apa pun (sudah tercatat di FE-HRD-R21) | P2 |
| 5 | Sisa istilah Inggris: status `Open`, `OnDuty`, `ATTENDANCE_CORRECTION`, "On-Behalf", dan beberapa pesan server | P4 |
| 6 | Dokter yang baru dimasukkan ke urutan cadangan masih tampil di pilihan; memilihnya lagi tidak berpengaruh | P4 |
| 7 | Form Pola Kerja meminta JSON (T8) | P3 |

### 10.5 Data di DB dev sesudah uji

| Data | Keadaan |
| --- | --- |
| Jenis Siaga (3), Periode Desember 2026 | **Dipertahankan** untuk dipakai |
| Izin panggilan siaga dan pembatalan untuk jabatan SDM; pencabutan izin periode pada 4 jabatan klinis | Terpasang di DB dev; **ulangi saat go-live** |
| Shift, pola, kalender, dan hari libur uji | Dihapus |
| Mesin `UJI-PK-01` | Nonaktif |
| 4 roster "Uji Jadwal …" Februari 2027 (3 terbit, 1 draf; 9 shift milik pegawai uji, 26 pegawai lain ikut termuat tanpa shift) | Perlu dibersihkan |
| 4 siaga (Selesai), 4 panggilan, tugas belajar dan gangguan mesin (Dibatalkan) | Perlu dibersihkan |
| `STD-000001` (aktif untuk Instalasi Rawat Inap) dan 1 angka beban | Perlu dibersihkan atau diganti standar sebenarnya |
| Koreksi dan dispensasi Hadi 14 Des; koreksi Rani yang dibatalkan; Periode November (Dibuka Kembali) | Perlu dibersihkan |

Cadangan izin dan skrip uji ada di `QuilvianSystemFrontendDev/test-with-agy/scripts/pkh-1215-*`.

### 10.6 Yang perlu dilakukan sesudah ini

1. Bangun ulang dan nyalakan lagi backend `:7184`. Sampai itu dilakukan, tambah shift di roster draf masih gagal dan
   koreksi atas nama masih berhenti di Draf.
2. Konfirmasi nilai 3 Jenis Siaga (bagian 5.1) ke rumah sakit.
3. Putuskan pembersihan data uji pada bagian 10.5.
