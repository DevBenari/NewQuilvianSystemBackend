# Laporan Perubahan Frontend — `FE-HRD-324`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-324` |
| Judul | Grup menu "Penjadwalan & Kehadiran" (dibuka kembali) |
| Slice | `A52-B` / `MVP-79` · `EPIC HRD-120` |
| Roadmap | `roadmap/frontend-roadmap.md`, kartu `FE-HRD-324` bagian 32 (kartu lama bagian 25 menunjuk ke sini) |
| Trace | `FR-PK-032`; `HRD-DEC-214`, `HRD-DEC-250`; desain `03` 36.2 aturan menu 1–4 |
| Contract version | `v31` — approved 24 November 2026 (tanpa endpoint baru) |
| Wewenang UI | Susunan dan label mengikuti 36.2 apa adanya. Penempatan grup di sidebar SDM, ikon, dan key `DEV_DISCRETION` |
| Dependency | `FE-HRD-416` ✅; rute baru gelombang 3 (`FE-HRD-413`, `414`, `415`, `100`) ✅ |
| Klasifikasi | `MEDIUM` — sidebar bersama (`menu-items.jsx`, penanda menu aktif) dipakai semua modul; tanpa service, slice, atau endpoint baru |
| Task mode | `FRONTEND` (instruksi pengguna 1 Desember 2026: "lanjutkan proses ... yang belum selesai") |
| Keputusan pengguna dalam task | 1 Desember 2026: submenu M06 Check-In/Check-Out memakai `MySchedule : Read` (endpoint presensi mandiri tanpa `AccessPermission`) |
| Target tulis | `QuilvianSystemFrontendDev` (`src/utils/menu-sidebar`, `src/components/features/left-sidebar`, `tests/unit`, `tests/e2e`); laporan ini dan tautannya di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`) + perubahan `FE-HRD-100`, `FE-HRD-416`, dan task ini yang belum di-commit |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`) — atribut izin controller presensi/koreksi ESS dibaca, tidak diubah |
| Tanggal | 1 Desember 2026 |
| Status | ✅ Selesai — 4/4 acceptance criteria terpenuhi |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti | Dampak |
| --- | --- | --- |
| Layar Penjadwalan & Kehadiran tersebar | `menu-items.jsx`: shift/pola/kalender/hari libur di Master Data → Jadwal Kerja & Shift; roster/revisi/siaga, presensi, laporan kehadiran, dan lembur di Pengelolaan Tenaga Kerja; kebutuhan shift di Perencanaan Strategis; kotak masuk di Kotak Masuk V2 | 25 entri harus dipindah ke grup baru (aturan 2) |
| Layar baru gelombang 3 tanpa entri sidebar | Perubahan Shift, Tukar Dinas, Penugasan Tambahan, dan dashboard per kartu (`FE-HRD-321`) | Hanya terjangkau lewat alamat langsung |
| Tautan sidebar membuang parameter | `getItemHref` memakai `normalizeRoutePath` (query dan hash dibuang, huruf kecil) | Entri berparameter akan membuka layar tanpa keadaan submenunya |
| Penanda aktif hanya membandingkan path | `findBestActivePath`: skor = panjang path + bonus sama persis | Entri yang berbagi layar akan aktif bersamaan, melanggar aturan 3 |
| Tujuh layar belum ada | `src/app`: tidak ada `/hr/scheduling/realization`, `/hr/scheduling/on-call/calls`, `/hr/attendance/device-incidents`, `/dispensations`, `/study-assignments`; bagian cadangan siaga belum ada | Tujuh entri tidak ditampilkan (kartu AC1) |
| Endpoint presensi mandiri tanpa izin | `AttendanceSelfServiceController`: hanya `[Authorize]` ("Tidak membutuhkan AccessPermission manual") | Aturan 1 tidak bisa dipenuhi apa adanya → keputusan pengguna (`MySchedule : Read`) |
| Rute lembur mandiri | `/self-services/human-resource/overtime` hanya `redirect` ke `/hr/self-service/overtime` (MSL-30) | Entri memakai rute utama agar penanda aktif menyala di halaman tujuan |
| Uji struktur sidebar SDM | `hr-master-data-sidebar-grouping.test.mjs` mengunci susunan lama (207 leaf, manifest 142) | Angka diperbarui mengikuti susunan yang disetujui `HRD-DEC-214`/`250` |

---

## 2. Proses bisnis dari sisi pengguna

1. **Admin HRD** membuka sidebar **Sumber Daya Manusia** dan menemukan grup **Penjadwalan & Kehadiran** di antara Siklus Kepegawaian dan Pengelolaan Tenaga Kerja. Isinya 12 menu M01–M12 sesuai 36.2.
2. **Kepala Unit** memilih **Rencana Jadwal Dinas → Publikasi Jadwal**. Layar roster terbuka tersaring `Draft` dengan petunjuk "Buka roster lalu tekan Terbitkan". Hanya "Publikasi Jadwal" yang menyala. Dari **Monitoring Kebutuhan Shift → Pemeriksaan kompetensi**, layar yang sama terbuka dengan petunjuk pemeriksaan; yang menyala pindah ke "Pemeriksaan kompetensi". Tombol kembali peramban mengembalikan keduanya.
3. **Pegawai** yang punya `MySchedule : Read` melihat **Presensi Pegawai → Check-In/Check-Out** dan **Koreksi Presensi → Lupa Absen/Koreksi Jam/Bukti Pendukung** (bila punya `MyAttendanceCorrection : Read`). Presensi Saya, Koreksi Presensi, Lembur, dan Jadwal Saya tetap ada di Side Profil.
4. Pengguna yang hanya punya `AttendanceReport : Read` hanya melihat **Laporan Kehadiran** (7 laporan) di grup ini.
5. Alamat lama (`/hr/attendance/dashboard`, `/hr/attendance/corrections`, `/hr/scheduling/settings`, `/self-services/human-resource/overtime`) tetap dapat dibuka.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `FE-HRD-324` (bagian 25 dan 32); desain `03` 31.1, 36.2; `HRD-DEC-214`, `HRD-DEC-250`; matriks izin 35.3; `menu-items.jsx`; `left-sidebar-items-virtualized.jsx`, `left-sidebar-menu-handle.jsx`; `filter-menu-items-by-permission.jsx`; `self-service-profile-menu.js`, `self-service-request-constants.js`; view layar tujuan (izin `can([...])`); backend `AttendanceSelfServiceController`, `AttendanceCorrectionSelfServiceController`; uji `hr-master-data-sidebar-grouping`, `payroll-overtime`, `self-service-menu-dedup`, `bpjs-feature-deactivation`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Grup baru `corporateHrSchedulingAttendanceGroup` (12 menu, 51 entri) sebelum Pengelolaan Tenaga Kerja. 25 entri lama beralamat sama dipindah dengan key lamanya (label mengikuti 36.2); "Dashboard Kehadiran" dan "Pengaturan Presensi" lama dihapus (layar sama dengan entri M01/M02); folder "Laporan Kehadiran" lama pindah utuh menjadi M12. Tujuh entri tertunda dicatat sebagai komentar di posisinya |
| `src/utils/menu-sidebar/menu-route-match.js` (baru) | `getMenuLinkHref` (path ternormalisasi seperti sebelumnya + parameter apa adanya), `scoreMenuHref` (path + parameter; cocok-lemah untuk path sama tanpa parameter cocok), `menuAddressKey` (kunci keunikan alamat), `normalizeMenuPath` |
| `src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx` | Tautan memakai `getMenuLinkHref`; `findBestActivePath` memakai `scoreMenuHref` dengan query alamat; `SidebarSearchParamsSync` (dibungkus `Suspense`, merender `null`) membaca `useSearchParams` agar sidebar tetap dirender di server; `normalizeRoute`/`isHrefActive` yang tidak terpakai dihapus |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs` (baru) | 9 uji: manifest 58 baris 36.2, 7 tertunda, keunikan alamat seluruh sidebar, pemindahan, Side Profil, izin, penyaringan izin, penanda aktif, tautan/skor |
| `tests/e2e/hr-scheduling-attendance-menu.spec.mjs` (baru) | 4 uji Playwright (desktop 1440 px) dengan API tiruan |
| `tests/unit/hr-master-data-sidebar-grouping.test.mjs` | Angka susunan disesuaikan: Master Data 56 → 52; Jadwal Kerja & Shift 6 → 2; Perencanaan Strategis 9 → 6; Pengelolaan Tenaga Kerja 38 → 19; Kotak Masuk V2 5 → 4; total leaf SDM 207 → 231; manifest HR-14 142 → 120; tingkat 1 ditambah "Penjadwalan & Kehadiran" |
| `tests/unit/payroll-overtime.test.mjs` | Posisi grup Lembur Payroll dicari lewat key `corporatePayrollOvertime`, bukan teks `label: "Lembur",` yang kini juga dipakai butir M12 (perubahan sampingan, maksud uji tetap) |
| `tests/e2e/hr-menu-route-params.spec.mjs` (`FE-HRD-416`) | Teks "Bukti Pendukung" dicari di `#content-page`, karena kini juga ada sebagai entri sidebar |

### 3.3 Kepatuhan arsitektur frontend

- Literal menu tetap objek biasa yang dapat dievaluasi tanpa JSX (pola uji sidebar yang ada), tanpa impor konstanta di dalam literal.
- Visibilitas memakai mekanisme `requiredPermission` yang ada (termasuk daftar-OR); folder tanpa `requiredPermission` sehingga pemangkasan folder kosong tetap berlaku.
- Entri tanpa parameter berperilaku sama seperti sebelumnya (path dinormalkan); jumlah rute statis/dinamis build tidak berubah (946/539).

### 3.4 Delta terhadap kartu, desain, dan keputusan

| Hal | Sumber | Pelaksanaan | Alasan |
| --- | --- | --- | --- |
| Submenu tanpa layar | `HRD-DEC-214` butir 5: tampil "Segera hadir" | Tidak ditampilkan; dicatat (komentar di `menu-items.jsx`, manifest uji, laporan ini) | Kartu `v31` AC1 dan catatan roadmap bagian 32 (lebih baru) menyatakan tidak ditampilkan. Uji gagal begitu salah satu rute dibuat, sebagai pengingat menampilkan entrinya |
| Izin Check-In/Check-Out | Aturan 1: izin endpoint utama | `MySchedule : Read` | Endpoint tanpa izin; keputusan pengguna 1 Desember 2026 |
| Perintah Lembur | 36.2: `/self-services/human-resource/overtime` | `/hr/self-service/overtime` | Alamat 36.2 hanya mengalihkan ke rute utama (MSL-30); tanpa ini penanda aktif tidak menyala di halaman tujuan |
| Entri lama ke layar yang sama tetapi beralamat lain | Aturan 2 menyebut alamat identik; `HRD-DEC-214` butir 2: satu pintu per layar | "Dashboard Kehadiran" (`/hr/attendance/dashboard`) dan "Pengaturan Presensi" (`/hr/attendance/settings`) dihapus | Layarnya sama dengan entri M01 (view yang sama, `focusCard`) dan M02 (`section`) |
| Entri lama yang tidak ada di 36.2 | — | Tetap di tempatnya: Pengaturan Penjadwalan, Koreksi Presensi HR, cuti HR, sisa lembur, SPPD, sisa perencanaan, sisa kotak masuk V2, Jadwal Kerja, Kelompok Shift | Di luar 12 menu; tidak dipindah tanpa keputusan |
| Penanda aktif saat layar dibuka tanpa parameter menu | — | Cocok-lemah: path sama tanpa parameter cocok mengalahkan entri awalan yang lebih pendek; skor sama → entri pertama | Mis. `/hr/attendance/settings` menyalakan "Toleransi Keterlambatan", bukan "Rekap Kehadiran Harian" (`/hr/attendance`). Aturan 3 tetap terpenuhi (tidak pernah dua entri aktif) |
| Cuti Tahunan/Sakit ke `/hr/leave/request` | Keputusan dedup ESS (`ESS-DEDUP-01`): menu SDM tidak memuat `/hr/leave/request` | Entri berparameter `?type=annual|sick` sesuai 36.2 | 36.2 (`v31`) lebih baru dan eksplisit; uji dedup tetap lulus karena membandingkan path persis. Dicatat agar pemilik menimbang ulang bila dedup ESS tetap dikehendaki |

---

## 4. State yang ditangani

| State | Yang dilihat pengguna |
| --- | --- |
| Semua hak | 12 menu, 51 entri |
| Sebagian hak | Hanya entri berhak; menu dan grup tanpa entri berhak hilang |
| Tanpa hak SDM / izin belum termuat / gagal | Grup tidak tampil (gagal-tertutup) |
| Alamat berparameter | Satu entri menyala (parameter paling banyak cocok) |
| Layar dibuka tanpa parameter menu | Entri path-sama pertama menyala |
| Mode cari sidebar | Grup dan entri dicari lewat label atau alamat (termasuk parameter) |

---

## 5. Endpoint yang dikonsumsi

Tidak ada. Izin dibaca dari `GET /v1/auth/permissions` yang sudah dipakai sidebar.

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/hr-scheduling-attendance-menu.test.mjs tests/unit/hr-master-data-sidebar-grouping.test.mjs tests/unit/payroll-overtime.test.mjs` | 43/43 lulus (9 baru) | `PASS` | Keluaran perintah |
| Kontrol negatif unit: 16 mutasi (tautan buang parameter; skor abaikan parameter; tanpa bonus parameter; tanpa cocok-lemah; cocok-lemah menang atas path sama; kunci alamat tanpa urut / abaikan parameter; tautan eksternal diterima; entri tertunda ditampilkan; entri lama tidak dipindah; Check-In tanpa izin; Check-Out izin lain; parameter entri tertukar; urutan/label menu salah; folder berizin) | 16/16 tertangkap; source pulih | `PASS` | `mut324.cjs`, `mut324-hasil.log` |
| E2E API tiruan `hr-scheduling-attendance-menu.spec.mjs` + regresi `hr-menu-route-params`, `hr-ess-early-leave-official-duty`, `hr-temporary-assignments` (`next dev` 3711) | 26/26 lulus | `PASS` | `e2e324-akhir.log` |
| Kontrol negatif E2E sidebar: 3 mutasi (tautan tanpa parameter; penanda aktif abaikan query; query tidak dibaca ulang saat alamat berubah) | 3/3 tertangkap; sidebar pulih (hash sama) | `PASS` | `mut324e2e.cjs`, `mut324e2e-hasil.log` |
| Regresi sidebar SDM lain: `human-resource-package-b`, `human-resource-organization-menu` | 7 gagal, **sama persis** dengan run pembanding memakai `menu-items.jsx` dan sidebar versi HEAD (kedua berkas dikembalikan sementara lalu dipulihkan, hash dicek) | `EXISTING` | `e2e-baseline.log` |
| Pemeriksaan visual | Grup dan urutan menu; hanya "Pemeriksaan kompetensi" yang menyala; layar menampilkan petunjuk dan filter Draf | `PASS` | `FE-HRD-324-grup.png`, `FE-HRD-324-aktif-pemeriksaan.png` |
| `npx eslint` atas 8 berkas task | 0 galat, 0 peringatan | `PASS` | Keluaran perintah |
| `npm run lint:errors` (`eslint . --quiet`) | Tanpa galat (exit 0) | `PASS` | `lint324.log` |
| `npm run build` | "Compiled successfully in 110s"; rute statis/dinamis 946/539, sama dengan build `FE-HRD-416` | `PASS` | `build324.log` |
| Suite unit penuh | 5.678 lulus, 158 gagal dari 5.836. Daftar gagal identik dengan run `FE-HRD-416` (tidak ada kegagalan baru); semuanya modul lain | `EXISTING / ENVIRONMENT ISSUE` | `unit324.log`, `f324.txt` |

**Tidak dijalankan:** uji browser dengan akun asli per peran di devYoga. Penyaringan izin dibuktikan lewat uji unit dan E2E dengan izin tiruan; uji peran asli dan daftar periksa hak akses 35.3 dijadwalkan di `FE-HRD-417`.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. 58 entri bila semua layar ada; entri ke layar yang belum ada (Task `FE-HRD-317`–`320`, `322`) tidak ditampilkan dan dicatat | Terpenuhi — 51 tampil, 7 dicatat (bagian 8) | Uji unit AC1 (manifest 58 baris, rute tertunda belum ada); E2E 51 tautan; mutasi "entri tertunda ditampilkan" tertangkap |
| 2. Tidak ada dua entri sidebar beralamat identik (path + parameter) | Terpenuhi untuk seluruh entri grup; tidak ada alamat ganda baru. Enam alias lama di luar 36.2 (dua SDM, empat modul lain) tetap ada dan dikunci daftar di uji | Uji unit AC2; mutasi "entri lama tidak dipindah" tertangkap; E2E 51 `href` unik |
| 3. Entri tanpa hak tidak tampil; dua entri berparameter berbeda tidak aktif bersamaan | Terpenuhi | Uji unit penyaringan izin dan penanda aktif (setiap entri berparameter + 15 kasus); E2E satu `aria-current`, kembali peramban, akun `AttendanceReport : Read` saja |
| 4. Route lama tetap dapat dibuka | Terpenuhi | E2E AC4 (4 alamat lama); tidak ada rute yang diubah |
| DoD: AC terbukti, laporan `FE-HRD-324.md` | Terpenuhi | Laporan ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Entri yang belum ditampilkan (untuk `FE-HRD-417` dan task layarnya) | M04 Realisasi Jadwal, M11 Verifikasi Jadwal Aktual (`FE-HRD-322`); M05 Petugas Siaga, Pemanggilan On Call (`FE-HRD-317`); M07 Kegagalan Perangkat (`FE-HRD-320`); M08 Dispensasi (`FE-HRD-318`); M08 Tugas Belajar (`FE-HRD-319`) |
| Masalah yang diketahui | (1) `/hr/attendance/dashboard` (ringkasan tanpa kartu) tidak lagi punya entri sendiri; bila dibuka langsung, yang menyala adalah "Rekap Kehadiran Harian" (awalan `/hr/attendance`). (2) Subgrup lama "Penjadwalan & Roster" dan "Presensi & Kehadiran" kini masing-masing berisi satu entri (Pengaturan Penjadwalan, Koreksi Presensi HR). (3) Hak `MySchedule`/`MyAttendanceCorrection` belum tentu sudah diberikan ke jabatan pegawai (35.3, DoD G3) |
| Dependency backend | Tidak ada |
| Perubahan sampingan | `tests/unit/payroll-overtime.test.mjs` (locator berbasis key) dan `tests/unit/hr-master-data-sidebar-grouping.test.mjs` (angka susunan). `test-results/` tidak berubah (`--output` ke scratchpad) |
| Server | `next dev` 3711 dinyalakan untuk E2E dan dihentikan sebelum build. Backend tidak dinyalakan |
| Status Git | Berkas task ini: `M src/utils/menu-sidebar/menu-items.jsx`, `M src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx`, `M tests/unit/hr-master-data-sidebar-grouping.test.mjs`, `M tests/unit/payroll-overtime.test.mjs`, `?? src/utils/menu-sidebar/menu-route-match.js`, `?? tests/unit/hr-scheduling-attendance-menu.test.mjs`, `?? tests/e2e/hr-scheduling-attendance-menu.spec.mjs`; `tests/e2e/hr-menu-route-params.spec.mjs` (berkas `FE-HRD-416`) disunting satu locator. Tidak ada stage, commit, atau push |
| Langkah berikutnya | `FE-HRD-417` (verifikasi browser `A52-B` dengan data asli devYoga, desktop dan ponsel). Seluruh dependensinya kini ✅: `FE-HRD-100`, `FE-HRD-324`, `FE-HRD-411` s.d. `416`, `BE-HRD-468` |
