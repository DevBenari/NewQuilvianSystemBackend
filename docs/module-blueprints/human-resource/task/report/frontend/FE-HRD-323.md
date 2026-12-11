# Laporan Verifikasi Frontend — `FE-HRD-323`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-323` |
| Judul | Verifikasi browser `POST-MVP` `A52` |
| Slice | `A52` / `POST-MVP` |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 25, kartu `FE-HRD-323` |
| Trace | `FR-PK-019` s.d. `FR-PK-031`; `AT-HRD-PK-15` s.d. `-17`, `-32` s.d. `-35`, `-40`, `-41`; `HRD-DEC-195` butir 5 |
| Contract version | `v26` |
| Dependency | `FE-HRD-317` s.d. `FE-HRD-322` ✅ |
| Klasifikasi | `MEDIUM` — verifikasi lintas enam layar dengan data asli ditambah satu spec E2E baru; tanpa perubahan source aplikasi |
| Task mode | `FRONTEND` verifikasi (instruksi pengguna 3 Desember 2026: "kerjakan task berikutnya ini") |
| Keputusan pengguna (3 Desember 2026) | (1) uji data asli **baca saja** untuk keenam layar, ditambah spec E2E API tiruan untuk layar yang belum punya spec; alur tulis `317`–`320` tidak diulang karena sudah diuji dengan data asli pada 2 Desember; (2) kasus non-superadmin memakai akun gilang dengan izin `AttendanceDashboard : Read` **sementara**, dipulihkan identik |
| Lingkungan | Backend lokal `https://localhost:7184` dari build 2 Desember 2026 13.38 (sudah memuat merge `9fc072be`; commit sesudahnya hanya dokumen), devYoga, Development, `Seeders__ContinueOnFailure=true`. Frontend dev `http://localhost:3000` (branch `YogaV2` `a589ef4ad`, working tree bersih sebelum task). Login sungguhan lewat halaman login (geolokasi geofence), Playwright Chromium. Spec API tiruan dijalankan terhadap dev server yang sama (`UAT_BASE_URL=http://localhost:3000`) |
| Model | Claude Opus 5.5 |
| Tanggal | 3 Desember 2026 |
| Status | ✅ Selesai — seluruh skenario lulus: data asli 22/22 langkah, spec E2E baru 6/6 (5/5 mutasi tertangkap), regresi E2E 16/16 |

---

## 1. Cakupan verifikasi

| Layar | Task | Uji data asli (task ini) | Spec E2E API tiruan |
| --- | --- | --- | --- |
| Siaga: cadangan dan Pemanggilan On Call | `FE-HRD-317` | Baca: modal Cadangan, riwayat panggilan `UJI-A52-317` | **Baru**: `hr-a52-post-mvp-screens.spec.mjs` |
| Dispensasi HR | `FE-HRD-318` | Baca: daftar cakupan | **Baru** |
| Tugas Belajar | `FE-HRD-319` | Baca: daftar Aktif, dialog Catat dibuka lalu dibatalkan | **Baru** |
| Kegagalan Perangkat | `FE-HRD-320` | Baca: daftar (kosong — kejadian uji `320` sudah dihapus lunak saat pembersihan) | **Baru** |
| Dashboard Kehadiran | `FE-HRD-321` | **Penuh** (pertama kali dengan data asli): kartu, rincian, Muat Ulang, unit, rute per kartu, 403, tanpa hak | Sudah ada (`hr-attendance-dashboard.spec.mjs`), dijalankan ulang |
| Realisasi Jadwal / Verifikasi Jadwal Aktual | `FE-HRD-322` | Baca: `ROST-202611-0002` semua tanggal dan hanya yang berubah | **Baru** |

Alur tulis `317`–`320` (catat panggilan, ajukan/putuskan dispensasi, catat/ubah/batal tugas belajar, catat gangguan dan koreksi ESS) sudah lulus dengan data asli pada 2 Desember 2026 (laporan masing-masing task) dan kini dikunci oleh spec E2E baru.

---

## 2. Hasil uji data asli devYoga

Superadmin berperan sebagai Admin HRD (`AttendanceReport : ReadAllUnits`). Tidak ada permintaan tulis ke API selama uji (dicatat skrip: `tulis: []` di setiap langkah), selain pemberian dan pemulihan izin gilang lewat Role Access.

### 2.1 Pemeriksaan API sebelum layar

Untuk tanggal yang punya data (17, 24, 27 November dan 1 Desember 2026), setiap metrik kartu yang bukan nol dibandingkan dengan `totalData` rinciannya: **30 dari 30 cocok**.

### 2.2 Desktop 1440 px (superadmin)

| Langkah | Hasil | Klasifikasi |
| --- | --- | --- |
| `321` `AT-HRD-PK-40` | Hari ini (3 Des): lima panel tampil, "Dihitung pukul 03 Des 2026 09.47 WIB…"; 10 detik + 51 detik tanpa permintaan baru (1 permintaan); **Muat Ulang** → permintaan ke-2, jam hitung 09.48 | `PASS` |
| `321` `AT-HRD-PK-41` | Tanggal 17 Nov: setiap angka bukan nol diklik — jumlah baris rincian = angka kartu untuk semua metrik; Keterlambatan → Gilang Mahendra, Pagi (UJI-A52), jadwal 07.00, masuk 07.12, 12 menit | `PASS` |
| `321` Tutup Rincian | Rincian tertutup; query rincian = query kartu + `metric` + `pageNumber=1&pageSize=25` | `PASS` |
| `321` unit (Admin HRD) | 24 Nov + IGD: `organizationUnitId` ikut ke kartu dan rincian; Bertugas 1 = Raka Firmansyah, IGD. ICU: Terjadwal 1, Tidak Ada Scan 1 (Gilang, "Uji Singkat"), Roster Belum Terbit 1 — semua cocok dengan rincian | `PASS` |
| `321` rute per kartu | `/on-duty` membuka "Rincian: Pegawai Bertugas — Bertugas" (`metric=total`); `/lateness` "Rincian: Keterlambatan — Terlambat" dengan "Tidak ada pegawai untuk angka ini."; `/payroll` → halaman tidak ditemukan aplikasi | `PASS` |
| `317` layar siaga | Tombol **Cadangan** dan tautan **Log Panggilan** di setiap baris (4); modal menampilkan urutan "Cadangan 1: dr. Bima Prasetya, Sp.PK", "Cadangan 2: Gilang Mahendra" dan pilihan dari petugas periode roster; ditutup tanpa simpan | `PASS` |
| `317` Pemanggilan On Call | `UJI-A52-317` (Selesai): 4 panggilan dengan label status server (Kedaluwarsa, Ditolak ×2, Selesai), urutan cadangan; "Penugasan ini tidak berstatus Siaga Aktif…"; tanpa tombol Catat Panggilan | `PASS` |
| `318` Dispensasi | 3 baris uji `318` (terlambat, pulang awal, dicatat atas nama oleh SuperAdmin); tombol Catat Atas Nama tersedia | `PASS` |
| `319` Tugas Belajar | Bawaan Aktif: 2 baris (Putri Handayani Agu–Des 2027 153 hari; Raka 17 Nov 2026 1 hari) dengan Ubah/Batalkan; dialog Catat dari SK berisi Pegawai, Nomor SK, Institusi, Program Studi, Tanggal Mulai/Selesai; dibatalkan | `PASS` |
| `320` Kegagalan Perangkat | "Belum ada kejadian gangguan mesin." (sesuai pembersihan `FE-HRD-320`); tombol Catat Gangguan tersedia | `PASS` |
| `322` Realisasi | `ROST-202611-0002`: 13 tanggal ber-shift; `?changed=true` → judul "Verifikasi Jadwal Aktual", 8 tanggal berubah, 12 perubahan; 14 Feb "Bagas Saputra → Arif Maulana, Ganti Petugas ×2"; 20/21 Feb "Kembali sama dengan rencana" | `PASS` |

### 2.3 Ponsel 390 px (superadmin)

Delapan alamat — `/hr/attendance/dashboard`, `/dashboard/attendance-today`, `/hr/scheduling/on-call`, `/on-call/calls?assignmentId=…`, `/hr/attendance/dispensations`, `/study-assignments`, `/device-incidents`, `/hr/scheduling/realization?periodId=…` — terbuka tanpa galat API dan tanpa melebar (lebar gulir ≤ lebar layar): **8/8 `PASS`**.

### 2.4 Non-superadmin (gilang, Penunjang Medis / Analis Laboratorium)

| Langkah | Hasil | Klasifikasi |
| --- | --- | --- |
| Izin sementara | `AttendanceDashboard : Read` ditambahkan (35 → 36 butir; backup set lengkap sebelumnya) | — |
| Tanpa `ReadAllUnits` | Tanpa pemilih unit, tanpa permintaan daftar unit; query hanya `date` | `PASS` |
| Di luar cakupan | gilang tidak memegang cakupan unit (bukan Kepala Unit): server `403` "Anda tidak berwenang melihat data unit ini"; layar menampilkan **Gagal Memuat Dashboard** dengan pesan server, tanpa kartu; **Coba Lagi** mengirim ulang; ganti ke 17 Nov tetap `403` tanpa unit di query. Lewat API, memaksa `organizationUnitId` IGD juga `403` | `PASS` |
| Pemulihan | Role Access dikirim ulang dari backup → **identik** (35 butir) | — |
| Tanpa hak | Sesudah pemulihan: "Anda tidak berwenang membuka dashboard kehadiran.", nol permintaan dashboard, butir menu Dashboard Kehadiran tidak tampil | `PASS` |

Kasus Kepala Unit dengan cakupan (jalur positif non-superadmin) tidak dijalankan dengan data asli: devYoga tidak punya penempatan berjabatan Kepala Unit untuk akun uji, dan membuatnya memerlukan sisip DB yang tidak diminta di task ini. Jalur itu tercakup spec `hr-attendance-dashboard.spec.mjs` (skenario Kepala Unit) dan harness `AttendanceDashboardTests` (`BE-HRD-357`).

---

## 3. Spec E2E baru

`tests/e2e/hr-a52-post-mvp-screens.spec.mjs` — API tiruan lewat `page.route`, nol bergantung pada backend dan nol menulis data:

| Skenario | Yang dibuktikan |
| --- | --- |
| `FE-HRD-317` | Kedaluwarsa nonaktif sebelum batas jawab dengan petunjuk "Dapat ditandai kedaluwarsa mulai hh.mm WIB (batas jawab 15 menit)"; aktif sesudah lewat; peringatan "Jangan menuliskan nama atau No. RM pasien." di Catat Panggilan dan Tidak Bisa; simpan nonaktif tanpa alasan; Kedaluwarsa → body `{ rowVersion }` → "Panggil cadangan 1: dr. Bima Prasetya — telepon dinas …" + tombol Catat Panggilan ke Cadangan (`AT-HRD-PK-16`) |
| `FE-HRD-318` | Batas "3 hari ke belakang (paling awal …)" tampil sebelum kirim; "Penyetuju tidak dipilih di sini…", tanpa isian penyetuju; Tolak nonaktif tanpa alasan; body tolak `{ rowVersion, rejectionReason }`, setujui `{ rowVersion }` |
| `FE-HRD-319` | Bawaan status Aktif; Ubah tanpa alasan → "Alasan perubahan wajib diisi." tanpa permintaan; dengan alasan → `PUT` berisi `changeReason`; `422` tumpang tindih tampil di dialog; Batalkan nonaktif tanpa alasan, lalu body `{ cancelReason }` |
| `FE-HRD-320` | Rentang tampil WIB dari instan UTC ("01 Des 2026 06.30 – 09.00"); jam selesai 08.00 < mulai 09.00 → "Jam selesai gangguan harus sesudah jam mulai." tanpa permintaan (`VR-PK-20`); batal nonaktif tanpa alasan, lalu body `{ cancelReason }` |
| `FE-HRD-322` (2) | 14 Feb rencana Budi → akhir Andi (ditebalkan), petugas antara Tono tidak tampil, "Ganti Petugas ×2"; 15 Feb "Sesuai rencana"; `?changed=true` → "Verifikasi Jadwal Aktual" satu baris; nol permintaan tulis. Galat `403` Riwayat Revisi → pesan server + Coba Lagi, bukan "Tidak ada tanggal yang berubah" |

**Kontrol negatif** (`mut323.cjs`, dijalankan terhadap dev server; setiap berkas dipulihkan byte-identik):

| Mutasi | Hasil |
| --- | --- |
| M1 `on-call-call-utils.js`: Kedaluwarsa selalu aktif | Tertangkap |
| M2 `dispensation-utils.js`: tolak tanpa `rowVersion` | Tertangkap |
| M3 `study-assignment-utils.js`: alasan ubah tidak wajib | Tertangkap |
| M4 `device-incident-utils.js`: `VR-PK-20` dilepas | Tertangkap |
| M5 `schedule-realization-utils.js`: rencana = kondisi akhir | Tertangkap |

---

## 4. Validasi

| Skenario atau perintah | Hasil | Klasifikasi |
| --- | --- | --- |
| Spec baru `hr-a52-post-mvp-screens.spec.mjs` | 6/6 | `PASS` |
| Regresi E2E: spec baru + `hr-attendance-dashboard` + `hr-scheduling-attendance-menu` + `-menu-reach` (58 entri diklik dari sidebar, ponsel) | 16/16 (4,1 menit) | `PASS` |
| Uji unit utilitas `317`–`322` (`hr-on-call-call-utils`, `hr-dispensation-utils`, `hr-study-assignment-utils`, `hr-device-incident-utils`, `hr-schedule-realization-utils`, `hr-attendance-dashboard-utils`) | 47/47 | `PASS` |
| `npx eslint` atas spec baru | Tanpa error maupun peringatan | `PASS` |
| Uji data asli (`uat323.mjs`) | Desktop 11/11, ponsel 8/8, gilang 3/3 | `PASS` |

Suite unit penuh dan build produksi tidak dijalankan: task ini tidak mengubah source aplikasi (hanya menambah satu spec), dan source pulih identik sesudah uji mutasi (`git status` hanya menampilkan spec baru).

Dua putaran skrip data asli diulang karena cacat skrip, bukan cacat layar: (1) penghitung baris membuang baris berisi "Tidak ada shift" sehingga Realisasi terbaca 11/6 — tangkapan layar menunjukkan 13/8, penghitung diganti "baris bersel lebih dari satu"; (2) fase "gilang tanpa hak" sempat login sebagai superadmin karena pemilihan akun hanya mencocokkan nama fase `gilang`. Keduanya lulus sesudah skrip dibetulkan. Pada spec baru, putaran awal gagal karena penangan rute membandingkan path tanpa awalan `/api` dan data tiruan kejadian memakai jam tanpa zona; keduanya dibetulkan di spec.

---

## 5. Temuan

| ID | Temuan | Dampak | Tindak lanjut |
| --- | --- | --- | --- |
| F1 | 17 Nov: kartu Kehadiran Hari Ini menghitung Gilang sebagai "Terjadwal" saja (status harian Alpa sesudah periode ditutup), sedangkan kartu Keterlambatan menghitungnya "Terlambat 1" (masuk 07.12). Kedua angka cocok dengan rinciannya masing-masing dan mengikuti definisi server (keterlambatan dari jam masuk; status harian sesudah konversi `HRD-DEC-216`) | Rendah; bisa membingungkan pembaca bila tidak tahu definisinya | Tidak ada perubahan; dicatat untuk pemilik produk bila ingin keterangan di kartu |
| F2 | Judul navbar global (`navbars.jsx`, `h1.modern-navbar-title`) berisi segmen rute berbahasa Inggris ("Realization", "Calls", "Study") dan tidak tampil di layar uji | Rendah; tidak terlihat, tetapi terbaca pembaca layar | Di luar cakupan `A52`; komponen navbar milik aplikasi |
| F3 | Izin `AttendanceDashboard : Read` dan izin layar `POST-MVP` lain belum diberikan ke jabatan mana pun di devYoga | Butir DoD hak akses tetap terbuka, sama dengan `FE-HRD-316` | Keputusan pengguna |

Tidak ada cacat layar yang ditemukan.

---

## 6. Data dan izin

| Data | Keadaan akhir |
| --- | --- |
| Role Access jabatan gilang (Penunjang Medis / Analis Laboratorium) | `AttendanceDashboard : Read` ditambah sementara lalu dikirim ulang dari backup — identik, 35 butir |
| Data devYoga lain | Tidak ada yang ditulis (data uji `317`–`322` yang ada hanya dibaca) |

---

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Outcome: bukti uji layar `FE-HRD-317` s.d. `FE-HRD-322` | Terpenuhi | Bagian 2 dan 3 |
| Semua lulus | Terpenuhi | Data asli 22/22, spec 6/6, regresi 16/16, unit 47/47 |
| Cakupan: spec E2E tambahan | Terpenuhi | `tests/e2e/hr-a52-post-mvp-screens.spec.mjs` |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Tidak ada perubahan UI |
| Dependency backend | `NONE` |
| Skrip dan bukti | `uat323.mjs`, `izin.mjs`, `rinci.mjs`, `mut323.cjs`, log `log323.jsonl`, tangkapan `bukti/*.png` di scratchpad sesi (tidak masuk repository karena memakai sandi dan akun devYoga) |
| Perubahan sampingan | `NONE` — keluaran Playwright diarahkan ke scratchpad |
| Server | Backend lokal dan frontend dev dinyalakan untuk task ini dan dihentikan sesudahnya |
| Status Git | Frontend: `?? tests/e2e/hr-a52-post-mvp-screens.spec.mjs`. Backend: laporan ini (baru), `roadmap/frontend-roadmap.md`, `roadmap/requirement-traceability.md`. Tidak ada commit |
| Langkah berikutnya | Slice `A52` `POST-MVP` frontend selesai; butir hak akses (F3) menunggu keputusan pengguna |
