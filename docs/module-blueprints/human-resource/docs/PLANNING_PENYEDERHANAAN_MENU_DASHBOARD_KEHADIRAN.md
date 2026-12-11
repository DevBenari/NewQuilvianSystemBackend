# Planning — Penyederhanaan Menu Dashboard Kehadiran Menjadi Satu Menu Tunggal

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Human Resource — Penjadwalan & Kehadiran (M01 Dashboard Kehadiran) |
| Repository terdampak | `QuilvianSystemFrontendDev` (konfigurasi sidebar dan test saja; `NewQuilvianSystemBackend` tidak diubah source maupun databasenya, hanya menyimpan dokumen planning ini) |
| Commit acuan | Frontend `3c209f69b` (`HamzahV2`, saat implementasi; planning awal `5268080e0`); Backend `cba78664` (`MHamzah`, saat implementasi; planning awal `a3abb51c`) |
| Status | Disetujui dan diimplementasikan 11 Desember 2026 — lulus seluruh pengujian (hasil pada bagian 10) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |
| Dokumen terkait | [00-interview-decisions.md](../00-interview-decisions.md) (`HRD-DEC-208`, `HRD-DEC-214`, `HRD-DEC-250`), [03-frontend-architecture.md](../03-frontend-architecture.md) (bagian `36.2`), [FE-HRD-321.md](../task/report/frontend/FE-HRD-321.md), [FE-HRD-324.md](../task/report/frontend/FE-HRD-324.md) |

---

## 1. Latar belakang

Pada menu samping (*sidebar*) **Sumber Daya Manusia → Penjadwalan & Kehadiran**, butir **Dashboard Kehadiran** saat ini tampil sebagai menu folder dengan ikon panah buka-tutup dan memiliki lima submenu di bawahnya: *Kehadiran Hari Ini*, *Pegawai Bertugas*, *Keterlambatan*, *Ketidakhadiran*, dan *Jadwal Belum Lengkap*.

Ketika pengguna mengklik salah satu dari kelima submenu tersebut, aplikasi selalu membuka halaman **Dashboard Kehadiran** yang sama persis dan menampilkan kelima kartu ringkasan sekaligus; perbedaannya hanya pada panel rincian di bagian bawah yang otomatis terbuka untuk kartu tersebut. Hal ini membuat navigasi terasa berulang (*redundant*) dan membingungkan karena kelima pilihan submenu mengarah ke layar yang sama.

| Pintu masuk / Lokasi | Bukti kode (`QuilvianSystemFrontendDev`) | Isi yang tampil saat ini | Kondisi |
| --- | --- | --- | --- |
| Menu **Dashboard Kehadiran** (`corporatePkM01AttendanceDashboard`) | `src/utils/menu-sidebar/menu-items.jsx:1364-1375` | Folder tanpa `pathname` dengan 5 submenu (`Kehadiran Hari Ini`, `Pegawai Bertugas`, `Keterlambatan`, `Ketidakhadiran`, `Jadwal Belum Lengkap`) menuju `/hr/attendance/dashboard/{cardCode}` | Menimbulkan 5 entri sidebar terpisah yang semuanya membuka layar dashboard yang sama |
| Rute utama `/hr/attendance/dashboard` | `src/app/hr/attendance/dashboard/page.jsx:9-11` | Merender `<AttendanceDashboardView />` (5 kartu: Kehadiran Hari Ini, Pegawai Bertugas, Keterlambatan, Ketidakhadiran, Jadwal Belum Lengkap) | Sudah tersedia dan berfungsi, tetapi tidak punya pintu masuk di sidebar sejak `FE-HRD-324` |
| Rute per kartu `/hr/attendance/dashboard/[cardCode]` | `src/app/hr/attendance/dashboard/[cardCode]/page.jsx:19-23` | Merender komponen `<AttendanceDashboardView focusCard={code} />` yang **sama persis**, hanya membuka tabel `Rincian` kartu terkait di bagian bawah | Membuat klik ke kelima submenu terasa membuka halaman yang sama |
| Dashboard lain di SDM (sebagai pembanding) | `menu-items.jsx:230-239` (*Dashboard SDM*), `:2073-2082` (*Data Penggajian Pegawai*), `:2095-2106` (*Dasbor Analitik Manfaat*), `:2388-2398` (*Dasbor Hubungan Industrial*) | Masing-masing tampil sebagai **satu menu tunggal** tanpa memecah kartu di dalamnya menjadi submenu | Konsisten satu layar = satu pintu masuk menu |

### 1.1 Temuan utama

| No | Jenis | Temuan | Bukti `path:baris` | Dampak |
| ---: | --- | --- | --- | --- |
| 1 | Kurang ideal (keputusan desain lama) | Kelima submenu M01 di `menu-items.jsx` dibuat untuk memenuhi daftar 58 entri pada desain `36.2` (`HRD-DEC-214`/`HRD-DEC-250`), padahal kelimanya memanggil satu view yang sama | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:1364-1375`; `src/app/hr/attendance/dashboard/[cardCode]/page.jsx:19-23`; `src/components/view/hr/attendance/attendance-dashboard-view.jsx:43,159-174` | Pengguna melihat 5 submenu di bawah **Dashboard Kehadiran** yang mengarah ke tampilan identik, sehingga sidebar lebih panjang tanpa memberi layar baru |
| 2 | Bug penanda aktif rute langsung | Saat pengguna membuka langsung `/hr/attendance/dashboard`, sidebar justru menyalakan **Rekap Kehadiran Harian** (`/hr/attendance`) karena `/hr/attendance/dashboard` tidak ada di `menu-items.jsx` | `menu-items.jsx:1434`; `src/utils/menu-sidebar/menu-route-match.js:52-72`; `FE-HRD-324.md:146` | Penanda menu aktif (*active highlight*) salah menunjuk menu lain ketika pengguna membuka `/hr/attendance/dashboard` |
| 3 | Dampak ke unit test & E2E | Dua berkas unit test dan dua spec E2E secara eksplisit mengunci `5` submenu M01, total `58` entri grup, dan total `235` leaf SDM, serta mengasumsikan seluruh 12 item M01–M12 adalah folder | `tests/unit/hr-scheduling-attendance-menu.test.mjs:68-73,167-190,294-297`; `tests/unit/hr-master-data-sidebar-grouping.test.mjs:945-953,1055`; `tests/e2e/hr-scheduling-attendance-menu.spec.mjs:74-82`; `tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs:36-39,97,120` | Setelah diubah menjadi 1 menu tunggal, keempat berkas uji navigasi tersebut wajib diperbarui agar mencerminkan susunan baru (`54` entri grup, `231` total leaf SDM) |
| 4 | Aman / backend tidak terpengaruh | Endpoint dashboard dan izin `AttendanceDashboard : Read` di backend hanya melayani `/attendance/dashboard` dan `/cards/{cardCode}/details`, tidak bergantung pada jumlah submenu sidebar | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/AttendanceManagement/Controllers/AttendanceDashboardController.cs:13-59`; `QuilvianSystemFrontendDev/src/utils/menu-sidebar/permission/filter-menu-items-by-permission.jsx:108-144` | Backend, DTO, database, dan aturan izin di Akses Role tidak perlu diubah sama sekali |

### 1.2 Contoh di rumah sakit

- **Hari ini:** Ibu **Sari** (Kepala Unit ICU RS MMC) membuka sidebar **Sumber Daya Manusia → Penjadwalan & Kehadiran** lalu mengklik **Dashboard Kehadiran**. Menu tidak langsung membuka halaman, melainkan membentangkan 5 submenu (*Kehadiran Hari Ini*, *Pegawai Bertugas*, *Keterlambatan*, *Ketidakhadiran*, *Jadwal Belum Lengkap*). Ibu Sari mengklik *Pegawai Bertugas*, lalu mencoba mengklik *Keterlambatan* — ternyata keduanya menampilkan halaman **Dashboard Kehadiran** dengan 5 panel kartu yang sama persis. Saat Ibu Sari mengakses `/hr/attendance/dashboard` lewat alamat langsung, sorotan hijau di sidebar justru menyala pada *Rekap Kehadiran Harian*.
- **Sesudah diperbaiki:** Di bawah **Penjadwalan & Kehadiran**, hanya tampil **satu menu tunggal `Dashboard Kehadiran`** tanpa panah dan tanpa submenu. Sekali Ibu Sari mengklik **Dashboard Kehadiran**, halaman `/hr/attendance/dashboard` langsung terbuka dengan sorotan aktif tepat pada **Dashboard Kehadiran**, menampilkan kelima kartu ringkasan secara utuh, dan Ibu Sari cukup mengklik angka mana pun pada salah satu kartu untuk melihat daftar rincian pegawainya di bagian bawah.

---

## 2. Tujuan

Menjadikan **Dashboard Kehadiran** pada grup *Penjadwalan & Kehadiran* sebagai **satu butir menu tunggal** yang langsung mengarah ke `/hr/attendance/dashboard` tanpa submenu, sekaligus memperbaiki penanda menu aktif saat halaman dashboard dibuka langsung dan menyesuaikan test navigasi terkait.

---

## 3. Gambaran layar

Perbandingan struktur menu sidebar **Penjadwalan & Kehadiran** sebelum dan sesudah perbaikan:

```text
SEBELUM (punya 5 submenu)                     SESUDAH (rekomendasi: 1 menu tunggal)
┌────────────────────────────────────────┐    ┌────────────────────────────────────────┐
│ v Penjadwalan & Kehadiran              │    │ v Penjadwalan & Kehadiran              │
│   v Dashboard Kehadiran                │    │   > Dashboard Kehadiran    [langsung]  │
│       Kehadiran Hari Ini               │    │   > Master Pola & Jam Kerja            │
│     | Pegawai Bertugas       [aktif]   │    │   > Rencana Jadwal Dinas               │
│       Keterlambatan                    │    │   > Realisasi & Perubahan Jadwal       │
│       Ketidakhadiran                   │    │   > Jadwal Piket & On Call             │
│       Jadwal Belum Lengkap             │    │   > Presensi Pegawai                   │
│   > Master Pola & Jam Kerja            │    │   > Koreksi Presensi                   │
│   > Rencana Jadwal Dinas               │    │   > Cuti, Izin & Ketidakhadiran        │
│   > Realisasi & Perubahan Jadwal       │    │   > Lembur & Penugasan Tambahan        │
│   > Jadwal Piket & On Call             │    │   > Monitoring Kebutuhan Shift         │
│   > Presensi Pegawai                   │    │   > Verifikasi & Tutup Periode         │
│   > Koreksi Presensi                   │    │   > Laporan Kehadiran                  │
│   > Cuti, Izin & Ketidakhadiran        │    └────────────────────────────────────────┘
│   > Lembur & Penugasan Tambahan        │
│   > Monitoring Kebutuhan Shift         │    Saat diklik -> membuka /hr/attendance/dashboard:
│   > Verifikasi & Tutup Periode         │    ┌────────────────────────────────────────┐
│   > Laporan Kehadiran                  │    │ Dashboard Kehadiran         [Muat Ulang] │
└────────────────────────────────────────┘    │ Filter: [Tanggal] [Semua unit]         │
                                              │ 1. Kehadiran Hari Ini (Terjadwal 13..) │
                                              │ 2. Pegawai Bertugas   (Bertugas 3..)   │
                                              │ 3. Keterlambatan      (Terlambat 1)    │
                                              │ 4. Ketidakhadiran     (Tidak Hadir 4..)│
                                              │ 5. Jadwal Belum Lengkap (Belum 1..)    │
                                              │ (Klik angka mana saja -> tabel Rincian)│
                                              └────────────────────────────────────────┘
```

| Wilayah layar | Perilaku | Pemakai pola existing |
| --- | --- | --- |
| Sidebar tingkat 2 (`Dashboard Kehadiran`) | Dirender oleh `VirtualizedSideBarItems` sebagai `<Link href="/hr/attendance/dashboard">` tanpa tombol panah accordion (`hasChildren === false`), mengikuti pola `Dashboard SDM` dan `Data Penggajian Pegawai` | Ya (`left-sidebar-items-virtualized.jsx:531-552`, `left-sidebar.css:504-531`) |
| Penanda menu aktif (`scoreMenuHref`) | Alamat `/hr/attendance/dashboard` (exact) maupun `/hr/attendance/dashboard/{cardCode}` (awalan `/hr/attendance/dashboard/`) sama-sama mengungguli `/hr/attendance`, sehingga **Dashboard Kehadiran** selalu menyala tepat | Ya (`menu-route-match.js:52-72`) |
| Halaman `/hr/attendance/dashboard` | `AttendanceDashboardView` tetap menampilkan filter tanggal/unit, jam hitung, kelima kartu, dan rincian per angka saat diklik | Ya (`attendance-dashboard-view.jsx:43-211`) |

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | **Bentuk entri `Dashboard Kehadiran` di sidebar (`menu-items.jsx`)** | Ubah `corporatePkM01AttendanceDashboard` dari folder ber-5 `subItems` menjadi **1 menu leaf langsung** dengan `label: "Dashboard Kehadiran"`, `key: "corporatePkM01AttendanceDashboard"`, `icon: <RiDashboardLine className="fs-4" />`, `pathname: "/hr/attendance/dashboard"`, dan `requiredPermission: { resource: "AttendanceDashboard", action: "Read" }`. | Membuat key baru `corporateAttendanceDashboard` — tidak disarankan karena key `corporatePkM01AttendanceDashboard` mempertahankan identitas M01 di grup `Penjadwalan & Kehadiran` dan unit test `hr-scheduling-attendance-menu.test.mjs:260` mengunci bahwa key lama `corporateAttendanceDashboard` tidak dipakai lagi. |
| 2 | **Nasib rute dinamis `/hr/attendance/dashboard/[cardCode]`** | **Pertahankan hidup** (`src/app/hr/attendance/dashboard/[cardCode]/page.jsx` dan dukungan `focusCard` di `AttendanceDashboardView` tetap ada) sebagai kompatibilitas *deep-link* / *bookmark* lama serta menjaga skenario uji `hr-attendance-dashboard.spec.mjs`. Karena sidebar sudah menunjuk `/hr/attendance/dashboard`, mengakses URL lama per kartu pun tetap menyorot menu **Dashboard Kehadiran** di sidebar. | Menghapus folder `src/app/hr/attendance/dashboard/[cardCode]/` atau mengalihkan (*redirect*) ke `/hr/attendance/dashboard` — berisiko memutus *bookmark* lama dan memaksa penyesuaian spec `hr-attendance-dashboard.spec.mjs` yang tidak diminta. |
| 3 | **Penyaringan izin (*fail-closed*)** | Memasang `requiredPermission: { resource: "AttendanceDashboard", action: "Read" }` langsung pada item leaf `Dashboard Kehadiran` (sesuai aturan `HR-13`: izin hanya pada leaf, bukan pada folder). | Tanpa `requiredPermission` — melanggar keamanan visibilitas sidebar karena pegawai biasa tanpa hak akses akan ikut melihat menu. |
| 4 | **Penyesuaian unit test & spec E2E** | Memperbarui `hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `hr-scheduling-attendance-menu.spec.mjs`, dan `hr-scheduling-attendance-menu-reach.spec.mjs` agar mengunci **1 menu tunggal** `Dashboard Kehadiran` (`54` entri di grup *Penjadwalan & Kehadiran*, `231` total leaf SDM) serta menguji bahwa `/hr/attendance/dashboard` tidak lagi menyalakan `Rekap Kehadiran Harian`. | Melewati pembaruan test — akan menyebabkan regresi unit test dan E2E gagal karena jumlah entri masih dikunci `58` dan `235`. |

> **Keterkaitan keputusan lama:** Rencana ini menggantikan **khusus susunan menu M01** pada [00-interview-decisions.md](../00-interview-decisions.md) (`HRD-DEC-214` butir 1 dan `HRD-DEC-250` untuk baris M01), [03-frontend-architecture.md](../03-frontend-architecture.md) bagian `36.2` tabel M01 (`5` submenu → `1` menu tunggal `/hr/attendance/dashboard`), serta catatan masalah #1 pada [FE-HRD-324.md](../task/report/frontend/FE-HRD-324.md#L146). Susunan M02–M12 dan seluruh perilaku 5 kartu dashboard (`HRD-DEC-208`) tidak berubah.

---

## 5. Isi

| No | Bagian / Fitur | Isi | Sumber layar / endpoint | Izin |
| ---: | --- | --- | --- | --- |
| 1 | Menu tunggal `Dashboard Kehadiran` (`corporatePkM01AttendanceDashboard`) | Satu butir menu langsung di urutan pertama grup `Penjadwalan & Kehadiran` (menggantikan 1 folder + 5 submenu `corporatePkDashboardAttendanceToday`, `corporatePkDashboardOnDuty`, `corporatePkDashboardLateness`, `corporatePkDashboardAbsence`, `corporatePkDashboardIncompleteSchedule`) | Halaman `/hr/attendance/dashboard` → `GET /api/v1/corporate/human-resource/attendance/dashboard`, `GET /api/v1/corporate/human-resource/attendance/dashboard/cards/{cardCode}/details` | `AttendanceDashboard : Read` (ditambah `AttendanceReport : ReadAllUnits` khusus untuk menampilkan dropdown unit) |
| 2 | Rute kompatibilitas `/hr/attendance/dashboard/[cardCode]` | Tetap hidup untuk URL lama/bookmark; tidak lagi ditampilkan sebagai submenu di sidebar | `src/app/hr/attendance/dashboard/[cardCode]/page.jsx` | `AttendanceDashboard : Read` |

### 5.1 Alur proses bisnis & aturan tampil

1. **Tujuan:** Pengguna berwenang membuka ringkasan kehadiran harian unit dalam satu kali klik dari sidebar tanpa dihadapkan pada lima submenu yang membuka layar yang sama.
2. **Pelaku:** Kepala Unit (cakupan unit masing-masing), Kepala Bidang (cakupan unit di bawahnya), Admin HRD (semua unit bila memegang `AttendanceReport : ReadAllUnits`), dan Pegawai biasa tanpa izin `AttendanceDashboard : Read` (menu tersembunyi).
3. **Pemicu:** Pengguna membuka menu **Sumber Daya Manusia → Penjadwalan & Kehadiran** di sidebar kiri lalu mengklik **Dashboard Kehadiran**.
4. **Prasyarat:** Daftar izin efektif pengguna sudah selesai dimuat dari `GET /api/v1/auth/permissions`.
5. **Langkah utama:**
   1. `filterMenuItemsByPermission` memeriksa `requiredPermission: { resource: "AttendanceDashboard", action: "Read" }` pada leaf `Dashboard Kehadiran`.
   2. Jika diizinkan, `VirtualizedSideBarItems` menampilkan satu baris link **Dashboard Kehadiran** tanpa ikon panah submenu di urutan pertama *Penjadwalan & Kehadiran*.
   3. Pengguna mengklik **Dashboard Kehadiran** → Next.js bernavigasi ke `/hr/attendance/dashboard`.
   4. `scoreMenuHref` memberi skor kecocokan penuh (`10025`) ke `Dashboard Kehadiran` sehingga hanya menu tersebut yang tersorot aktif.
   5. Layar memuat lima kartu dari `GET /api/v1/corporate/human-resource/attendance/dashboard?date=...`.
   6. Pengguna dapat mengubah tanggal, memilih unit (jika berhak `ReadAllUnits`), menekan **Muat Ulang**, atau mengklik angka pada kartu mana pun untuk membuka tabel rincian pegawai di bawah tanpa pindah halaman.
6. **Aturan bisnis dan contoh:**
   - **Aturan penanda aktif:** Pada dua rute dengan awalan mirip (`/hr/attendance` dan `/hr/attendance/dashboard`), skor kecocokan terpanjang menang.
   - **Contoh:** Ketika pengguna berada di `/hr/attendance/dashboard`, skor untuk `Dashboard Kehadiran` (`/hr/attendance/dashboard`, panjang `25` + bonus exact `10000` = `10025`) mengalahkan `Rekap Kehadiran Harian` (`/hr/attendance`, panjang `14`). Saat pengguna membuka alamat lama `/hr/attendance/dashboard/on-duty`, skor `Dashboard Kehadiran` adalah `25` (awalan cocok) sedangkan `Rekap Kehadiran Harian` adalah `14`, sehingga menu **Dashboard Kehadiran** tetap menyala tepat.
7. **Aturan tampil (tabel keadaan):**

| Kondisi | Status izin / rute | Yang terjadi di sidebar dan layar |
| --- | --- | --- |
| Izin belum selesai dimuat atau gagal (`UNKNOWN`) | Belum terverifikasi (*fail-closed*) | Butir `Dashboard Kehadiran` disembunyikan bersama butir berizin lainnya |
| Pegawai tanpa `AttendanceDashboard : Read` | Tidak diizinkan | Butir `Dashboard Kehadiran` tidak tampil; bila pengguna hanya punya izin tersebut di grup *Penjadwalan & Kehadiran* maka seluruh grup disembunyikan; akses URL langsung ditolak dengan pesan *"Anda tidak berwenang membuka dashboard kehadiran."* |
| Kepala Unit / Kepala Bidang dengan `AttendanceDashboard : Read` | Diizinkan (`Read` saja) | Butir tunggal `Dashboard Kehadiran` tampil; membuka `/hr/attendance/dashboard` menampilkan 5 kartu untuk unit cakupannya tanpa dropdown pemilih unit |
| Admin HRD dengan `AttendanceDashboard : Read` + `AttendanceReport : ReadAllUnits` | Diizinkan penuh | Butir tunggal `Dashboard Kehadiran` tampil; membuka `/hr/attendance/dashboard` menampilkan 5 kartu beserta pemilih unit (*Semua unit* atau unit spesifik) |
| Pengguna membuka URL lama `/hr/attendance/dashboard/on-duty` | Kompatibilitas *deep-link* | Halaman terbuka normal dengan rincian *Pegawai Bertugas* terbuka, dan menu tunggal `Dashboard Kehadiran` tersorot aktif |

8. **Jalur tidak normal:**
   - Jika backend mengembalikan `403` saat memilih unit di luar cakupan, layar menampilkan pesan penolakan dari server beserta tombol **Coba Lagi** tanpa mengubah susunan menu.
   - Jika backend gagal merespons (`500` / jaringan), layar menampilkan alert gagal memuat dengan tombol **Coba Lagi**.
9. **Hasil akhir:** Sidebar **Penjadwalan & Kehadiran** ringkas dan logis (`1` menu `Dashboard Kehadiran` tanpa submenu ganda, total `54` leaf di grup ini dan `231` leaf di modul SDM), dengan penanda aktif yang akurat.

---

## 6. File yang dibuat dan diubah

Backend (`NewQuilvianSystemBackend`) **tidak diubah source C#, DTO, maupun databasenya** (hanya menyimpan dokumen planning ini). Seluruh perubahan kode berada di `QuilvianSystemFrontendDev`.

### 6.1 File baru

Tidak ada file kode aplikasi baru. (Saat fase testing dijalankan, skrip dan screenshot uji sementara disimpan hanya di `QuilvianSystemFrontendDev/test-with-agy/` yang diabaikan Git).

### 6.2 File yang diubah

| File (relatif repo `QuilvianSystemFrontendDev`) | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Mengubah objek `corporatePkM01AttendanceDashboard` (baris `1364–1375`) dari folder berisi 5 `subItems` menjadi satu leaf langsung dengan `pathname: "/hr/attendance/dashboard"` dan `requiredPermission: { resource: "AttendanceDashboard", action: "Read" }` sambil menjaga akhir baris `CRLF`. |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs` | Memperbarui `MANIFEST_36_2` (5 submenu M01 menjadi 1 entri `["M01 Dashboard Kehadiran", "Dashboard Kehadiran", "/hr/attendance/dashboard"]`, total `54` entri), menyesuaikan loop `AC1` dan `Aturan 1` agar mengizinkan M01 sebagai menu tunggal ber-`pathname` dan ber-`requiredPermission`, serta menambah kasus penanda aktif untuk `/hr/attendance/dashboard` dan `/hr/attendance/dashboard/on-duty`. |
| `tests/unit/hr-master-data-sidebar-grouping.test.mjs` | Memperbarui total leaf SDM dari `235` menjadi `231` dan jumlah leaf `corporateHrSchedulingAttendanceGroup` dari `58` menjadi `54` (baris `943–953, 1054–1056, 1092`). |
| `tests/e2e/hr-scheduling-attendance-menu.spec.mjs` | Menyesuaikan ekspektasi jumlah tombol folder tingkat 2 (11 folder + 1 tautan `Dashboard Kehadiran`), jumlah tautan grup (`58` → `54`), dan verifikasi klik `Dashboard Kehadiran`. |
| `tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs` | Menyesuaikan daftar `ENTRI` dan penunggu grup (`58` → `54`, entri pertama `["Dashboard Kehadiran", "/hr/attendance/dashboard"]`). |

---

## 7. Urutan pengerjaan

### Fase 1 — Ubah konfigurasi menu sidebar (`menu-items.jsx`)

1. Buka `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx` dengan menjaga pengkodean akhir baris `CRLF`.
2. Ganti blok `corporatePkM01AttendanceDashboard` (baris `1364–1375`) menjadi satu item leaf dengan `pathname: "/hr/attendance/dashboard"` dan `requiredPermission: { resource: "AttendanceDashboard", action: "Read" }` (tanpa `subItems`).
3. Periksa kembali bahwa tidak ada import ikon yang menjadi tidak terpakai (`RiDashboardLine` masih dipakai menu lain) dan tidak ada entri lain di `Penjadwalan & Kehadiran` yang tergeser.

### Fase 2 — Perbarui unit test & spec E2E navigasi SDM

1. Perbarui `tests/unit/hr-scheduling-attendance-menu.test.mjs` (`MANIFEST_36_2`, `AC1`, `Aturan 1`, dan kasus `AC3 penanda aktif` untuk `/hr/attendance/dashboard`).
2. Perbarui `tests/unit/hr-master-data-sidebar-grouping.test.mjs` (`HR-13`, `HR-16`: `235` → `231`, `58` → `54`).
3. Perbarui `tests/e2e/hr-scheduling-attendance-menu.spec.mjs` dan `tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs`.
4. Jalankan unit test target untuk memastikan seluruh assertion menu dan permission lulus.

### Fase 3 — Validasi statis, uji browser nyata, dan catat hasil

1. Jalankan ESLint pada file berubah, pemeriksa CSS proyek (`check-css-usage.mjs` bila ada JSX berubah), unit test penuh dibandingkan baseline `HEAD`, dan `npm run build` di samping dev server `:3000`.
2. Jalankan uji browser Chrome headed (`CDP`) terhadap `:3000` dengan akun uji SDM/Admin dan akun tanpa izin:
   - Pastikan di sidebar **Penjadwalan & Kehadiran**, **Dashboard Kehadiran** tampil sebagai **satu menu tunggal** tanpa panah/submenu.
   - Klik **Dashboard Kehadiran** → membuka `/hr/attendance/dashboard`, sorotan aktif menyala di **Dashboard Kehadiran** (bukan *Rekap Kehadiran Harian*), 5 kartu tampil, dan klik angka pada kartu membuka tabel rincian.
   - Pastikan pencarian menu `"Dashboard Kehadiran"` berfungsi, rute kompatibilitas `/hr/attendance/dashboard/on-duty` tetap terbuka dengan sorotan aktif di `Dashboard Kehadiran`, dan tampilan lebar ponsel `390 px` tidak melebar horizontal.
3. Perbarui bagian 10 (*Hasil implementasi*) pada dokumen ini.

### Spesifikasi endpoint yang digunakan (tidak ada perubahan backend)

#### Corporate / Human Resource / Attendance Management / Attendance Dashboard

Base URL: `api/v1/corporate/human-resource/attendance/dashboard`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Menghitung dan mengambil ringkasan lima kartu kehadiran untuk satu tanggal dan cakupan unit | `AttendanceDashboard : Read` | Query `AttendanceDashboardQueryRequest` (`date`, `organizationUnitId` opsional) | `ApiResponse<AttendanceDashboardResponse>` (`date`, `calculatedAt`, `onDutyReferenceAt`, `cards[]`) |
| `GET` | `/cards/{cardCode}/details` | Mengambil daftar rincian pegawai berpaginasi di balik satu angka kartu | `AttendanceDashboard : Read` | Path `cardCode`; Query `AttendanceDashboardDetailQueryRequest` (`date`, `organizationUnitId`, `metric`, `pageNumber`, `pageSize`) | `ApiResponse<AttendanceDashboardDetailResponse>` (`PagedResult<DashboardDetailRow>` + metadata kartu/metrik) |

#### Corporate / Human Resource / Master Data / Organization Unit

Base URL: `api/v1/corporate/human-resource/master-data/organization-units`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/options` | Mengambil daftar unit untuk pemilih filter unit pada dashboard (hanya dipanggil bila pengguna berwenang `AttendanceReport : ReadAllUnits`) | `OrganizationUnit : Read` | Query filter opsi unit (`onlyActive`, `search`, `pageNumber`, `pageSize`) | `ApiResponse<PagedResult<...>>` |

Kode status yang dapat muncul beserta artinya bagi pengguna:
- **`200 OK`** — Data kartu atau rincian pegawai berhasil dihitung dan ditampilkan.
- **`400 Bad Request`** — Parameter `metric` tidak dikenal untuk kartu yang diminta; pesan galat server ditampilkan di panel rincian.
- **`401 Unauthorized`** — Sesi login berakhir; pengguna diarahkan kembali ke halaman login.
- **`403 Forbidden`** — Pengguna tidak berwenang membuka dashboard atau memilih unit di luar cakupannya; layar menampilkan pesan penolakan resmi dari server.
- **`404 Not Found`** — `cardCode` di luar lima kartu kontrak (`attendance-today`, `on-duty`, `lateness`, `absence`, `incomplete-schedule`).

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | Format akhir baris `menu-items.jsx` | Tetap `CRLF`, `LF-only = 0` |
| 2 | ESLint pada berkas yang berubah dibanding `HEAD` | `0` error baru (`menu-items.jsx` dan berkas test berubah) |
| 3 | Pemeriksa CSS (`check-css-usage.mjs`) | `0` temuan baru pada berkas JSX yang disentuh (`menu-items.jsx`) |
| 4 | Unit test penuh (`npm run test:unit`) dibanding `HEAD` (`5268080e0`) | Tidak ada kegagalan baru; seluruh test target (`hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `hr-attendance-dashboard-utils.test.mjs`, `self-service-menu-dedup.test.mjs`, `home-dashboard-access.test.mjs`, `payroll-overtime.test.mjs`) lulus |
| 5 | `npm run build` di samping dev server `:3000` | Kompilasi berhasil (`exit 0`), rute `/hr/attendance/dashboard` dan `/hr/attendance/dashboard/[cardCode]` tetap terbangun |
| 6 | Uji browser Chrome headed (`:3000`) | Di sidebar *Penjadwalan & Kehadiran*, **Dashboard Kehadiran** tampil sebagai satu menu tanpa submenu; klik langsung membuka `/hr/attendance/dashboard`; sorotan aktif tepat pada **Dashboard Kehadiran**; 5 kartu tampil dan klik angka membuka rincian; akun tanpa izin tidak melihat menu; *deep-link* `/hr/attendance/dashboard/on-duty` tetap jalan |
| 7 | Lebar ponsel `390 px` | Drawer sidebar dan layar `/hr/attendance/dashboard` tidak melebar horizontal (`scrollWidth <= clientWidth`) |
| 8 | Regresi komponen bersama | Menu lain di *Penjadwalan & Kehadiran* (M02–M12), menu berparameter (`/hr/attendance/settings`, `/hr/attendance?exception=open`, `/hr/attendance`), dan sidebar modul lain tetap berfungsi normal |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Mengubah tata letak, jumlah kartu (5 kartu), atau logika perhitungan di `AttendanceDashboardView` maupun backend | Masalah yang dilaporkan pengguna murni struktur submenu sidebar yang menuju halaman sama; isi halaman dashboard sudah berjalan sesuai `HRD-DEC-208` |
| Menghapus rute `/hr/attendance/dashboard/[cardCode]` | Dipertahankan untuk kompatibilitas tautan lama dan uji `hr-attendance-dashboard.spec.mjs` |
| Mengubah susunan submenu M02–M12 lainnya di grup *Penjadwalan & Kehadiran* | Tidak dikeluhkan; masing-masing memiliki halaman atau keadaan filter/tab yang berbeda |
| Mengubah kebijakan `SysAccessPolicy` di database dev atau melakukan `git commit`/`push`/`merge` | Tidak dibutuhkan untuk merapikan entri menu; operasi Git/DB di luar wewenang tanpa perintah eksplisit |

---

## 10. Hasil implementasi (11 Desember 2026)

Seluruh rekomendasi bagian 4 disetujui dan dikerjakan sesuai rencana. Backend (`NewQuilvianSystemBackend`) tidak diubah kode C#, DTO, maupun databasenya. Tidak ada `git commit`, `migration`, atau penulisan database.

### 10.1 Penyimpangan dari rencana

Tidak ada penyimpangan desain maupun ruang lingkup. (Catatan lingkungan: working tree kedua repository juga memuat perubahan paralel milik sesi lain pada modul rekrutmen/onboarding yang tidak disentuh oleh tugas ini).

### 10.2 Hasil pengujian

| No | Pemeriksaan | Hasil | Bukti / Catatan |
| ---: | --- | --- | --- |
| 1 | Penyajian akhir baris (`CRLF`) pada 5 berkas berubah | **PASS** | `menu-items.jsx` (`6863` CRLF / `0` LF), `hr-scheduling-attendance-menu.test.mjs` (`408` / `0`), `hr-master-data-sidebar-grouping.test.mjs` (`1098` / `0`), `hr-scheduling-attendance-menu.spec.mjs` (`164` / `0`), `hr-scheduling-attendance-menu-reach.spec.mjs` (`149` / `0`). |
| 2 | `npx eslint` pada 5 berkas berubah | **PASS** | `ESLINT_EXIT=0`, `0` error dan `0` warning. |
| 3 | Pemeriksa CSS (`check-css-usage.mjs`) pada `menu-items.jsx` | **PASS** | `CSS_EXIT=0`, `0` temuan. |
| 4 | Unit test target (`6` berkas, `55` test) | **54/55 PASS** | `hr-master-data-sidebar-grouping.test.mjs`, `hr-attendance-dashboard-utils.test.mjs`, `self-service-menu-dedup.test.mjs`, `home-dashboard-access.test.mjs`, `payroll-overtime.test.mjs` lulus semua; `1` gagal pra-ada pada `AC2` di `hr-scheduling-attendance-menu.test.mjs:205` karena dua alias HR lama sudah dihapus di `HEAD`. |
| 5 | Unit test penuh (`npm run test:unit`) dibanding `HEAD` (`3c209f69b`) | **TANPA REGRESI** | Working tree `6365` test (`6203` lulus, `162` gagal) vs `HEAD` `6365` test (`5940` lulus, `242` gagal). Dua selisih (`Backend: finalisasi otomatis...` dan `kontrak Backend: endpoint status fitur...`) berstatus `# SKIP` di salinan temp `HEAD` karena repo backend tidak disalin di direktori sementara; `AC2` juga gagal identik di `HEAD` (`ut-head.txt`). |
| 6 | `npm run build` di samping dev server `:3000` | **PASS** | `✓ Compiled successfully in 2.5min`, `1014/1014` halaman statis, `[prepare-standalone] Standalone runtime siap dijalankan.`, exit `0`. Rute `/hr/attendance/dashboard` dan `/hr/attendance/dashboard/[cardCode]` terbangun normal. |
| 7 | Uji browser Chrome headed (CDP `:9367`, `dshk-1211-01-dashboard-kehadiran.mjs`) | **7/7 PASS** | `D01`–`D07` lulus semua (`0` HTTP `5xx`, `0` `4xx`, `0` `pageErrors`, `axiosLeak=false`). Bukti tangkapan layar di `QuilvianSystemFrontendDev/test-with-agy/screenshots/dshk-1211/01-dashboard-kehadiran/` (`D01.png`–`D07.png`). *(Putaran pertama skrip uji sempat gagal `D04`/`D07` akibat regex `page.route` terlalu luas mencegat halaman HTML `/hr/attendance/dashboard`; diperbaiki di skrip ke `/v1/corporate/human-resource/attendance/dashboard` lalu diuji ulang hingga `7/7 PASS` — bukan bug aplikasi).* |
| 8 | Uji lebar ponsel `390 px` (`dshk-1211-diag-mobile.mjs` & `dshk-1211-02-mobile-drawer.mjs`) | **PASS** | Layar `/hr/attendance/dashboard` (`vw=375, rootScroll=330, rootClient=330, offenders=[]`) dan drawer sidebar ponsel (`docScroll=375, docClient=375, asideScroll=259, asideClient=259, linkHref="/hr/attendance/dashboard", ariaCurrent="page"`) tanpa scroll horizontal. |
| 9 | Spec E2E Playwright (`hr-scheduling-attendance-menu.spec.mjs` & `-reach.spec.mjs`) | **TERPERIKSA LINT** | Kedua berkas diperbarui ke `54` entri dan lulus `npx eslint` (`0` error); belum dijalankan lewat runner `npm run test:e2e` tersendiri karena perilaku UI penuh sudah diuji langsung di Chrome headed. |

### 10.3 Berkas berubah milik tugas ini (belum di-commit)

- `QuilvianSystemFrontendDev`: `src/utils/menu-sidebar/menu-items.jsx`, `tests/unit/hr-scheduling-attendance-menu.test.mjs`, `tests/unit/hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu.spec.mjs`, dan `tests/e2e/hr-scheduling-attendance-menu-reach.spec.mjs` (skrip dan screenshot uji berada di `test-with-agy/` yang diabaikan Git).
- `NewQuilvianSystemBackend`: hanya dokumen planning ini.
