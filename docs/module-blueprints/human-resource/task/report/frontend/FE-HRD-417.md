# Laporan Verifikasi Frontend — `FE-HRD-417`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-417` |
| Judul | Verifikasi browser `A52-B` |
| Slice | `A52-B` / Verifikasi |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 32, kartu `FE-HRD-417` |
| Trace | `04-prd-to-mvp.md` 44.10 (`UAT-PK-16` s.d. `-23`), 44.11 (Definition of Done), 40.18 (`UAT-PK-03`, `-09`); `testing/acceptance-test-matrix.md` (`AT-HRD-PK-53` s.d. `-56`) |
| Contract version | `v31` — Acceptance 40, Permission 35 |
| Dependency | `FE-HRD-100`, `FE-HRD-324`, `FE-HRD-410` s.d. `FE-HRD-416`, `BE-HRD-468` ✅ |
| Klasifikasi | `MEDIUM` — verifikasi lintas layar dengan data asli, ditambah satu spec E2E baru; tanpa perubahan source aplikasi |
| Task mode | `FRONTEND` verifikasi (instruksi pengguna 1 Desember 2026: "kerjakan FE-HRD-417") |
| Keputusan pengguna (1 Desember 2026) | (1) data uji `UJI-A52-417` di devYoga lewat layar/API, sisip DB bila tidak ada jalur API (pola `FE-HRD-316`); (2) izin jabatan dan penempatan akun uji diberikan sementara lalu dipulihkan identik; (3) akun non-superadmin = gilang (pegawai, lalu Kepala Unit ICU) dan dr. Bima (penyetuju). Sandi diberikan pengguna dan hanya dipakai lewat variabel lingkungan |
| Lingkungan | Backend lokal `https://localhost:7184` (devYoga, Development, `Seeders__ContinueOnFailure=true` karena migration Pengadaan tertunda; build 1 Desember 2026 11.04, branch `yoga` `5eb38bcb`; origin CORS 3710/3711 ditambahkan lewat variabel lingkungan). Frontend dev `http://localhost:3710` milik sesi lain pada folder yang sama (`YogaV2` `d4c865ed4` + working tree `FE-HRD-100`, `-324`, `-416`); dev kedua ditolak Next. Login sungguhan lewat halaman login (geofence), Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 1 Desember 2026 |
| Status | ✅ Selesai (2 Desember 2026) — 10/10 UAT dan 4/4 uji penerimaan lulus. Putaran 1 Desember: 9/10 dan 3/4 (`UAT-PK-19` dan sebagian `AT-HRD-PK-55` gagal karena T1 dan T2, bagian 3); keduanya ditutup `BE-HRD-471` dan `FE-HRD-423` lalu diulang 2 Desember (bagian 8) |

---

## 1. Data uji yang dipakai dan dibuat

Pemetaan nama UAT ke profil devYoga (data `UJI-A52` sejak 13 November 2026): Budi = Bagas Saputra, Tono = Raka Firmansyah,
Indra = Indra Setiawan, petugas ketiga = Arif Maulana, Rina/Sari (pegawai berakun) = Gilang Mahendra, Kepala Ruang = dr. Bima
Prasetya, Kepala Unit ICU = gilang dengan penempatan berjabatan sementara, HCU = IGD (pemetaan `FE-HRD-316`).

| Data | Cara | Keadaan akhir |
| --- | --- | --- |
| Empat shift ICU Februari 2027 di `ROST-202611-0002` (Bagas Malam 22, Indra Pagi 24 dan 26, Bagas Malam 27) | Sisip DB (klon baris shift yang ada) | Tetap; 22 dan 24 Feb sudah diganti lewat layar, 26/27 Feb sudah ditukar |
| Roster `UJI-A52-417` ICU 25–30 Nov 2026 (gilang, dr. Bima; Published), shift Pagi berunit ICU | Sisip DB | Tetap |
| Scan mesin `UJI-A52-417-*` (gilang 25–30 Nov, dr. Bima 27 Nov) lalu `POST attendance/processing/process` | Sisip DB + API | Tetap |
| Pengecualian `ScheduleConflict` terbuka pada rekap gilang 26 Nov | Sisip DB | **Open** (pemblokir `UAT-PK-18`) |
| Periode `ATP-202611-0002` (25 Nov), `-0004` (28 Nov), `-0005` (29 Nov), `-0006` (30 Nov), ICU | API, ditutup lewat layar | Closed; rekap gilang `Absent` terkunci; pengecualian `MissingCheckOut` Closed oleh penutupan |
| Periode `ATP-202611-0003` (26 Nov, ICU) | API | **Open** (tutup ditolak, `UAT-PK-18`) |
| Tukar dinas `UJI-A52-417-SS-ICU` (Indra 26 Feb ↔ Bagas 27 Feb) dan `UJI-A52-417-SS-IGD` (Raka IGD 24 Nov ↔ Bagas IGD 23 Nov), status Disetujui | Sisip DB (tidak ada jalur ESS tanpa dua akun berjadwal) | ICU **Applied** lewat layar; IGD tetap Approved |
| Penempatan utama ICU Raka `UJI-A52-417-ICU-Tono-Primary` | Sisip DB | Tetap (lihat T5) |
| Izin pulang cepat ESS gilang 27 Nov 12.00 (disetujui) dan 26 Nov 13.00 (dibatalkan); dr. Bima 27 Nov 12.00 (Diajukan) | Layar ESS | Tetap |
| Surat tugas ESS gilang `UJI-A52-417/ST/001` 1 Des 08.00–12.30 + lampiran PDF | Layar ESS | Disahkan lewat layar Surat Tugas |
| Izin jabatan gilang (Penunjang Medis / Analis Laboratorium) dan dr. Bima | Role Access, sementara | Dipulihkan identik (35 dan 46 butir) |
| Penempatan berjabatan `UJI-A52-417-KU-ICU` (gilang Kepala Unit ICU) | Sisip DB, sementara | Dihapus lunak |

---

## 2. Hasil per UAT dan uji penerimaan

| ID | Langkah di devYoga | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- | --- |
| `UAT-PK-03` (ulang) | Superadmin: Ganti Petugas Bagas → Raka, Malam 22 Feb 2027, "Petugas sakit mendadak" | Pesan "Petugas shift diganti dan langsung berlaku."; sel pindah ke baris Raka bertanda "⇄ · Pengganti", title "… · Pengganti — menggantikan Bagas Saputra", `data-replacement="true"`; sel Bagas 22 Feb kosong; roster tetap Published; Riwayat Revisi +1 | `PASS` | `03-ganti-budi-tono-malam22.png` |
| `UAT-PK-16` | Indra → Raka (Pagi 24 Feb), lalu dari sel pengganti Raka → Arif | Modal kedua memuat "Menggantikan Indra Setiawan"; sel akhir di baris Arif "menggantikan Indra Setiawan"; baris Arif bertanda "Pengganti Saja"; kedua penggantian diterima; Riwayat Revisi +2 (layar 12 baris = DB) | `PASS` | `16a`, `16b`, `16c-riwayat-revisi.png` |
| `UAT-PK-09` (ulang) / `UAT-PK-17` | Periode `ATP-202611-0002`: gilang "Belum Lengkap" 25 Nov + `MissingCheckOut`; pratinjau lalu Tutup lewat layar | Pratinjau memuat gilang dan "1 pengecualian scan akan diselesaikan oleh penutupan."; tombol "Tutup & Konversi 1 Hari". Sesudah: periode Closed, rekap `Absent` terkunci (monitoring "Tidak Hadir"), pengecualian Closed dengan catatan "Diselesaikan oleh penutupan periode ATP-202611-0002 (HRD-DEC-249)…" | `PASS` | `09-17a-pratinjau-tutup.png`, `09-17c-monitoring-sesudah.png` |
| `UAT-PK-18` | Periode `ATP-202611-0003` dengan `ScheduleConflict` terbuka; buka Tutup (desktop dan ponsel), lalu `POST close` | Dialog "Periode belum dapat ditutup…" + "Masih terdapat attendance exception yang memblokir payroll. (1)"; tombol Tutup nonaktif; API `409` pesan sama; periode, rekap, dan pengecualian tidak berubah | `PASS` | `18-desktop-…`, `18-ponsel-tutup-ditolak.png` |
| `UAT-PK-19` | gilang mengajukan izin 27 Nov 12.00 lewat ESS; dr. Bima membuka layar HR Izin | Pengajuan tercatat atas profil sesi, tampil di layar HR Izin. **Layar HR Izin tidak punya aksi Setujui/Tolak** (temuan T2); persetujuan dijalankan lewat API dari sesi dr. Bima → `200` Approved; layar HR dan ESS menampilkan Disetujui; rekap 27 Nov memakai izin (`EarlyLeavePermissionId` terisi, pengecualian `EarlyLeave` → `Waived`) | `FAIL` (T2: tidak dapat diputuskan "di layar Izin") | `19a-ess-izin-diajukan.png`, `19b`, `19c-hr-izin-disetujui.png` |
| `UAT-PK-20` | gilang membatalkan izin yang sudah disetujui; dr. Bima mengajukan izin sendiri lalu menyetujuinya | Baris Disetujui tanpa tombol Batalkan; batal lewat API `409` "Pengajuan sudah diputuskan dan tidak dapat dibatalkan."; setujui sendiri `403` "Anda tidak dapat memutuskan pengajuan Anda sendiri."; kedua status tidak berubah | `PASS` | `20-ess-izin-disetujui-tanpa-batal.png` |
| `UAT-PK-21` | gilang (Kepala Unit ICU) membuka Penugasan Tambahan; filter unit IGD (padanan HCU) | Dua penempatan Raka tampil (asal ICU → tujuan IGD, "Akan Datang"); tanpa pemilih "Semua unit" dan tanpa tombol ubah; filter unit luar cakupan `403` "Anda tidak berwenang melihat data unit ini" | `PASS` (sesudah data T5) | `21-penugasan-tambahan-ku-icu.png`, `21-ponsel-…` |
| `UAT-PK-22` | gilang (Kepala Unit ICU) di Tukar Dinas: Terapkan pengajuan ICU; Terapkan pengajuan IGD lewat API | ICU tampil "Disetujui — Belum Diterapkan"; modal "Terapkan Tukar Dinas ke Roster?" memuat kedua pegawai dan shift; pesan "Tukar dinas UJI-A52-417-SS-ICU diterapkan ke roster."; DB Applied, shift 26/27 Feb tertukar. IGD tidak tampil; API `403` "Anda tidak berwenang mengubah roster unit ini."; IGD tetap Approved | `PASS` | `22a`, `22b`, `22-ponsel-tukar-dinas.png` |
| `UAT-PK-23` / `AT-HRD-PK-56` | Superadmin membuka setiap entri grup "Penjadwalan & Kehadiran" dari sidebar (desktop), lalu setiap alamat di ponsel | 12 menu, 51 entri, 51 alamat unik, urutan dan alamat sesuai 36.2. Desktop: setiap klik membuka alamatnya dengan tepat satu penanda aktif berlabel entri itu, tanpa halaman rusak. Ponsel: 51/51 tanpa halaman rusak, lebar 375 px. Tujuh entri tanpa layar tidak tampil (sisa, bagian 5) | `PASS` (51/58) | `bukti/56/d01`–`d51`, `m01`–`m51` |
| `AT-HRD-PK-53` | Kisi dan tutup periode (di atas), ditambah pesan berhasil tutup di desktop dan ponsel (`ATP-202611-0005`, `-0006`) | Pesan "Periode ATP-202611-0005 ditutup. 1 hari dikonversi menjadi Tidak hadir. 1 pengecualian scan diselesaikan oleh penutupan." sesuai `closedConversionExceptionCount = 1` dari server; ponsel sama untuk `-0006` | `PASS` | `53-desktop-toast-tutup.png`, `53-ponsel-toast-tutup.png` |
| `AT-HRD-PK-54` | Penugasan Tambahan, Perubahan Shift, Tukar Dinas sebagai Kepala Unit ICU | Filter cakupan dan `403` (UAT-PK-21); Perubahan Shift kosong "Belum ada pengajuan perubahan shift."; Terapkan dengan konfirmasi (UAT-PK-22) | `PASS` | `54a-perubahan-shift-kosong.png` |
| `AT-HRD-PK-55` | ESS izin: ajukan, lihat, batal. ESS dinas luar: ajukan + unggah, lihat, unduh, batal. HR melihat dan memutuskan | Izin: ajukan (petunjuk privasi tampil, tanpa pilihan pegawai), lihat (Bulan lalu), batal dengan alasan → Dibatalkan. Dinas luar: unggah "Terunggah: surat-tugas-uji.pdf" dan ajukan berhasil; **daftar ESS `500`** (temuan T1) sehingga lihat, unduh, dan batal tidak dapat dijalankan. HR melihat keduanya; dinas luar disahkan lewat layar Surat Tugas (`/hr/workforce-core/official-duties`, "Disahkan (Resmi)"); izin tidak dapat diputuskan di layar (T2) | `FAIL` sebagian (T1, T2) | `55a-ess-izin-batal.png`, `55b-ess-dinas-luar.png`, `55c-hr-surat-tugas-disahkan.png` |

Ponsel (390 × 844): kisi roster, dialog tutup (ditolak dan berhasil), Penugasan Tambahan, Tukar Dinas, ESS izin dan dinas
luar, dan 51 alamat menu tampil tanpa lebar berlebih (375 px). Ganti Petugas dijalankan di desktop saja; di ponsel kisi
diperiksa tampilannya (sel pengganti tetap bertanda teks).

---

## 3. Temuan

| ID | Temuan | Bukti | Dampak | Tindak lanjut |
| --- | --- | --- | --- | --- |
| T1 | **Daftar dinas luar `500` bila ada batas tanggal** (backend). `OfficialDutyRequestService.GetPagedAsync` membentuk batas dengan `StartDate.ToDateTime(TimeOnly.MinValue)` / `EndDate.ToDateTime(TimeOnly.MaxValue)` (`DateTimeKind.Unspecified`); Npgsql menolaknya untuk kolom `timestamptz` ("Cannot write DateTime with Kind=Unspecified…"). Layar ESS Dinas Luar selalu mengirim rentang bulan, jadi daftarnya selalu gagal; daftar HR gagal begitu filter tanggal diisi (tanpa tanggal `200`). Harness SQLite tidak menangkapnya | Log backend `GLOBAL_UNHANDLEDEXCEPTION` (`GetPagedForSelfAsync` → `GetPagedAsync`); `GET …/official-duties?startDate=2026-12-01&endDate=2026-12-31` `500` | ESS: pegawai tidak dapat melihat, mengunduh lampiran, atau membatalkan surat tugasnya (`FR-PK-036`); HR: filter tanggal Dinas Luar gagal | Usulan task backend: batas tanggal WIB dikonversi ke UTC (`DateTimeKind.Utc`) sebelum kueri, + uji provider PostgreSQL. Di luar wewenang task frontend ini |
| T2 | **Izin pulang cepat tidak dapat diputuskan dari layar** (frontend). `/hr/attendance/early-leave` hanya daftar dan detail; `approveEarlyLeavePermission`/`rejectEarlyLeavePermission` di service tidak dipakai layar mana pun, dan kotak masuk persetujuan tidak memuat izin pulang cepat. Desain 36.2 menandai entri Izin "Ada", padahal bagian persetujuan layar `FE-HRD-146` (kartu `FE-HRD-097` 🟡) belum dibuat | `19b-hr-izin-sebelum.png` (tanpa tombol Setujui); grep source | `FR-PK-035` "diputuskan di layar HR Izin" dan `UAT-PK-19` tidak terpenuhi lewat UI; backend sudah siap | Usulan task frontend: aksi Setujui/Tolak (alasan tolak wajib, penyetuju = profil sesi) pada layar HR Izin |
| T3 | Layar HR Izin menampilkan status mentah "Submitted", "Approved", "Cancelled" (bukan "Diajukan", "Disetujui", "Dibatalkan" seperti ESS) | `19c-hr-izin-disetujui.png` | Rendah, tidak konsisten | Bisa digabung dengan T2 |
| T4 | Layar Surat Tugas memanggil `master-data/employees/options` yang `403` untuk penyetuju non-superadmin (dr. Bima); daftar dan Sahkan tetap berfungsi | Galat API saat `55c` | Rendah (pilihan pegawai di formulir buat kosong bagi peran ini) | Catat untuk daftar periksa izin atau ganti ke opsi berizin |
| T5 | Unit asal penempatan sementara = penempatan **Primary** (sesuai desain); Raka di devYoga hanya punya penempatan Secondary ICU sehingga Kepala Unit ICU tidak melihatnya | `TemporaryAssignmentQueryService.cs:144` | Data uji, bukan cacat | Ditambahkan penempatan utama ICU Raka (bagian 1) |
| T6 | Rekap dari shift tanpa `OrganizationUnitId` jatuh ke unit profil (null bagi gilang) sehingga tidak masuk periode ICU | `AttendanceProcessingService.cs:739`, `AttendanceScheduleResolverService.cs:303` | Data uji (shift sisipan awal tanpa unit), bukan cacat | Shift uji November diberi unit ICU lalu diproses ulang |

Superadmin tanpa profil pegawai mendapat `409 attendance/capture-status` (Check-In/Out) dan `400 leave/requests/balances/options`
(Cuti Tahunan, Sakit) saat menelusuri menu; layar tetap tampil. Ini perilaku akun tanpa profil, bukan cacat menu.

---

## 4. Spec E2E tambahan

| Berkas | Isi | Hasil |
| --- | --- | --- |
| `tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs` (baru) | `AT-HRD-PK-56` dengan API tiruan: daftar 51 entri dicocokkan persis dengan pemetaan 36.2 (label, alamat, urutan, unik), tujuh entri tanpa layar tidak tampil; setiap entri diklik dari sidebar (desktop 1440) → alamat tepat, satu penanda aktif berlabel entri itu, tanpa halaman rusak; setiap alamat dibuka di 390 px tanpa lebar berlebih | 2/2 lulus terhadap dev 3710 (desktop 2,8 menit, ponsel 1,3 menit, dijalankan terpisah). Percobaan pertama gagal karena spec mengklik sebelum sidebar tervirtualisasi selesai menyusun hasil pencarian; diperbaiki dengan menunggu entri pertama tampil + jeda 800 ms (pola skrip data asli) |

`npx eslint` atas spec baru tanpa galat dan peringatan. Tidak ada perubahan source aplikasi, jadi build dan suite unit tidak
dijalankan ulang (baseline `FE-HRD-324`: 158 gagal dari 5.836, modul lain). Keluaran Playwright diarahkan ke scratchpad.

---

## 5. Sisa dan Definition of Done

| Butir | Status |
| --- | --- |
| Tujuh entri menu tanpa layar: Realisasi Jadwal, Verifikasi Jadwal Aktual (`FE-HRD-322`), Petugas Siaga, Pemanggilan On Call (`FE-HRD-317`), Kegagalan Perangkat (`FE-HRD-320`), Dispensasi (`FE-HRD-318`), Tugas Belajar (`FE-HRD-319`) | Sisa — tampil begitu layarnya dibuat; uji `hr-scheduling-attendance-menu.test.mjs` dan spec bagian 4 akan gagal sebagai pengingat |
| `UAT-PK-19`, `AT-HRD-PK-55` | ✅ Lulus ulang 2 Desember 2026 sesudah `BE-HRD-471` (T1) dan `FE-HRD-423` (T2, T3) — bagian 8 |
| `UAT-PK-03`, `UAT-PK-09` (40.18, alasan `FE-HRD-316` 🟡) | Lulus ulang dengan data asli |
| DoD 44.11 "hak akses daftar periksa 35.3 diberikan Admin Sistem" | **Terbuka** (`HRD-DEC-254`, di luar kendali tim delivery). Daftar periksa dilampirkan di bawah |

### Lampiran — Daftar periksa hak akses 35.3 untuk Admin Sistem

Diberikan lewat layar Akses Role per (departemen, jabatan). Semua string sudah terdaftar di registri (`BE-HRD-468`,
`AT-HRD-PK-57`); string yang ditandai (*) dipakai dan terbukti pada uji ini.

| Peran | String |
| --- | --- |
| Kepala Unit | `RosterPeriod : Read`* / `Create` / `Update` / `RemoveShift`, `ShiftReplacement : Update`, `ScheduleChangeRequest : Read`* / `Update`*, `ShiftSwapRequest : Read`* / `Update`*, `EarlyLeavePermission : Read`* / `Approve`* / `Reject`, `OfficialDutyRequest : Read`* / `Approve`* / `Reject`, `TemporaryAssignment : Read`*, `AttendanceReport : Read` / `Export`, `AttendanceDashboard : Read`, `MySchedule : Read`* |
| Kepala Bidang | `RosterPeriod : Read`, `TemporaryAssignment : Read`, `AttendanceReport : Read` / `Export`, `AttendanceDashboard : Read`, `MySchedule : Read` |
| Admin HRD | `AttendanceSetting : Read` / `Update`, `AttendancePeriod : Read` / `Close` / `Reopen`, `Holiday : Read` / `Create` / `Update` / `Delete`, `AttendanceReport : Read` / `Export` / `ReadAllUnits`, `AttendanceDashboard : Read`, `ScheduleChangeRequest : Read` / `Update`, `ShiftSwapRequest : Read` / `Update`, `TemporaryAssignment : Read`, `MySchedule : Read` |
| Petugas HR Scheduling (bila ada) | `RosterPeriod : ManageAllUnits` beserta aksi roster |
| Petugas IT | `AttendanceDevice : Read` / `Create` / `Update` / `Delete` |
| Pegawai | `MySchedule : Read`*, `MyEarlyLeavePermission : Read`* / `Create`* / `Cancel`*, `MyOfficialDuty : Read`* / `Create`* / `Cancel` |

Catatan untuk Admin Sistem: cakupan unit Kepala Unit/Kepala Bidang berasal dari **penempatan berjabatan** (managerial) di unit
itu, bukan dari string izin. Penyetuju izin/dinas luar tidak boleh memutuskan pengajuannya sendiri (diuji: `403`).

---

## 6. Izin dan pemulihan

Superadmin dipakai untuk penyiapan data, kisi roster, tutup periode, dan penelusuran menu. gilang dan dr. Bima dipakai untuk
ESS, cakupan Kepala Unit, persetujuan, dan kasus `403`/`409`. Set Role Access kedua jabatan dibackup sebelum diubah dan
dikirim ulang identik sesudah uji (diperiksa ulang: gilang 35 butir, dr. Bima 46 butir); penempatan berjabatan sementara
dihapus lunak. Sandi tidak disimpan di berkas mana pun.

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Dependency | T1 → `BE-HRD-471` ✅; T2 dan T3 → `FE-HRD-423` ✅ (roadmap bagian 38, keputusan pengguna 2 Desember 2026) |
| Skrip uji | Di scratchpad sesi (`uat417`), tidak masuk repository karena menulis ke devYoga dan butuh sandi |
| Perubahan sampingan | `NONE` — keluaran Playwright ke scratchpad; `test-results/` tidak tersentuh |
| Status Git | Frontend: `?? tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs` (baru). Backend: laporan ini (baru), roadmap, traceability. Tidak ada commit |

---

## 8. Ulang uji sesudah perbaikan T1/T2 (2 Desember 2026)

Lingkungan: backend lokal build `BE-HRD-471` (devYoga, Development), frontend dev 3710 dengan `FE-HRD-423`, login sungguhan gilang dan dr. Bima; izin jabatan sementara dibackup lalu dipulihkan identik (gilang 35, dr. Bima 48 butir).

| ID | Langkah di devYoga | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- | --- |
| `UAT-PK-19` | Gilang mengajukan izin 26 Nov 13.00 lewat ESS; dr. Bima membuka HR Izin, menekan **Setujui** | Tombol Setujui/Tolak hanya di baris Diajukan; dialog memuat pegawai, tanggal, jam, alasan; body `approverWorkforceProfileId` = profil dr. Bima; "Izin pulang cepat Gilang Mahendra disetujui."; baris "Disetujui"; DB `Approved`, rekap 26 Nov `EarlyLeavePermissionId` terisi. Sebelumnya: pengajuan lain ditolak dari layar dengan alasan wajib | `PASS` | `FE-HRD-423` bagian 6; `423a`–`423e` |
| `AT-HRD-PK-55` | ESS dinas luar: ajukan `UJI-A52-471/ST/002` (3 Des) + lampiran, lihat di daftar bulan ini, unduh, batal dengan alasan; HR memutuskan izin di layar | Daftar ESS tampil tanpa galat API (sebelumnya `500`); unduh `lampiran-attendance-official-duty.pdf`; batal → "Dibatalkan" (DB `Cancelled`); HR Izin Setujui/Tolak di layar (baris di atas). Bagian izin ESS dan pengesahan Surat Tugas sudah lulus 1 Desember | `PASS` | `55-ess-dinas-luar-daftar.png`, `55-ess-dinas-luar-batal.png` |

Ringkasan akhir: `UAT-PK-03` (ulang), `-09` (ulang), `-16` s.d. `-23` lulus; `AT-HRD-PK-53` s.d. `-56` lulus. Sisa yang dicatat, bukan cacat: tujuh entri menu tanpa layar (bagian 5) dan butir DoD hak akses yang diberikan Admin Sistem (`HRD-DEC-254`). Temuan T4 (opsi pegawai `403` di layar Surat Tugas) tetap terbuka sebagai catatan rendah.
