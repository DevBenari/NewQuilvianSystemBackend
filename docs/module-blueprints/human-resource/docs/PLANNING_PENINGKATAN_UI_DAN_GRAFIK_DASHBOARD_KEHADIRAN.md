# Planning — Peningkatan Tampilan UI, Grafik Analitik, dan Kemudahan Pakai Dashboard Kehadiran

- **Tanggal Planning:** 11 Desember 2026
- **Modul & Sub-modul:** Human Resource (`AttendanceManagement` — Dashboard Kehadiran)
- **Keputusan Terkait:** `HRD-DEC-208` (Dashboard Kehadiran per peran dengan cakupan unit, dihitung saat dibuka, dan setiap angka dapat ditelusuri sampai nama pegawai), `HRD-DEC-112` (Privasi label "Sakit"), `HRD-DEC-206` (Cakupan unit kerja)
- **Status:** Menunggu Persetujuan Pengguna (`Proposed` — Belum ada perubahan kode aplikasi)
- **Planning Sebelumnya (Selesai):** [PLANNING_PENYEDERHANAAN_MENU_DASHBOARD_KEHADIRAN.md](./PLANNING_PENYEDERHANAAN_MENU_DASHBOARD_KEHADIRAN.md)

---

## 1. Tujuan & Masalah yang Diselesaikan

Saat ini halaman **Dashboard Kehadiran** (`/hr/attendance/dashboard`) sudah berfungsi penuh dari sisi data dan hak akses, namun tampilannya masih berbentuk **lima panel putih polos yang ditumpuk memanjang ke bawah** (*stack vertical*) tanpa pembeda visual, tanpa grafik/chart, dan kurang nyaman dipindai cepat oleh pimpinan rumah sakit maupun Kepala Unit.

Keluhan dan kesenjangan UX yang ingin diselesaikan:

1. **Sulit membaca situasi dalam 5 detik pertama:** Semua angka tampil sebagai kotak metrik putih seragam. Kartu *Kehadiran Hari Ini* memuat 10 kotak sekaligus, sementara kartu *Keterlambatan* menjadi panel lebar yang hanya berisi 1 kotak kecil sehingga banyak ruang kosong.
2. **Belum ada visualisasi grafik (chart):** Pengguna belum dapat melihat proporsi pegawai yang *Hadir vs Terlambat vs Belum Hadir* atau perbandingan *Cuti, Sakit, Tidak Ada Scan, dan Izin* secara visual dalam bentuk grafik donut atau grafik batang. Padahal pustaka grafik standar Quilvian (`recharts`) sudah tersedia dan dipakai di modul HR/layanan lain.
3. **Alur lihat daftar pegawai terasa jauh:** Ketika pengguna mengklik salah satu angka di panel paling atas (misalnya *Terlambat 3*), tabel **Rincian** baru muncul di bagian paling bawah layar di bawah empat panel lainnya sehingga pengguna harus menggulir jauh ke bawah.
4. **Filter tanggal kurang praktis untuk pemantauan harian:** Pimpinan yang rutin membandingkan kehadiran *Hari Ini* dan rekap *Kemarin* harus membuka pemilih kalender berulang kali karena belum ada tombol pintas tanggal.
5. **Tetap aman secara bisnis & kontrak:** Perubahan ini **tidak** mengubah aturan bisnis `HRD-DEC-208` (tidak ada auto-refresh berkala, tidak ada data kesehatan sensitif, tetap patuh pada cakupan unit dan hak akses), serta menjaga kecocokan penuh dengan seluruh pengujian otomatis yang sudah ada.

---

## 2. Contoh Alur di Rumah Sakit (Skenario Nyata RS MMC)

**Konteks:** Senin pagi pukul **08.15 WIB** pada musim libur panjang. **Bu Dewi** (Kepala Bidang Keperawatan RS MMC, membawahi ICU, IGD, dan Rawat Inap Lantai 3) dan **Pak Rizal** (Admin HRD) membuka menu **Dashboard Kehadiran** dari sidebar.

1. **Sekilas di baris atas (5 Kartu KPI Eksekutif):**
   Bu Dewi langsung melihat 5 kartu berwarna kontras dengan ikon yang jelas:
   - **Kehadiran Hari Ini:** `84 Terjadwal` dengan badge **`89,3% Hadir`** (`70 Hadir · 5 Terlambat · 9 Lainnya`).
   - **Pegawai Bertugas:** `38 Bertugas` pada rujukan pukul `08.15 WIB` (`34 Shift Berjalan · 4 Siaga Utama`).
   - **Keterlambatan:** `5 Terlambat` (`6,7% dari yang sudah hadir`).
   - **Ketidakhadiran:** `4 Tidak Hadir` (`2 Sakit · 1 Cuti · 1 Tidak Ada Scan`).
   - **Jadwal Belum Lengkap:** `1 Peringatan` (`Peringatan Kuota (W6)`).
2. **Membaca grafik interaktif dalam sekali lirik:**
   Di bawah strip KPI, **Grafik Donut Komposisi Kehadiran** langsung memperlihatkan porsi hijau (*Hadir*), kuning (*Terlambat*), biru (*Belum Hadir*), dan merah (*Tidak Ada Scan*), lengkap dengan angka persen di tengah lingkaran. Di sebelahnya, **Grafik Batang Distribusi Ketidakhadiran** langsung menyorot bahwa kategori *Sakit* paling tinggi (2 orang).
3. **Klik langsung pada grafik atau kartu untuk menelusuri pegawai:**
   Bu Dewi mengklik irisan kuning **Terlambat (5)** pada Grafik Donut (atau mengklik kartu KPI *Keterlambatan*). Seketika di bawah seksi grafik muncul panel **Rincian: Keterlambatan — Terlambat** yang menampilkan 5 nama perawat terlambat terurut dari menit paling besar (mis. *Ns. Tono — Shift Pagi — 18 menit*), **tanpa harus menggulir melewati 5 panel panjang**.
4. **Bandingkan cepat dengan kemarin:**
   Bu Dewi mengklik tombol pintas **`Kemarin`** di bilah filter untuk memeriksa apakah ketidakhadiran kemarin sudah lengkap tercatat sebelum menekan **`Muat Ulang`** kembali ke hari ini.
5. **Kepala Unit tetap terisolasi unitnya:**
   Sementara itu, **Ns. Sari** (Kepala Unit ICU) saat membuka layar yang sama **tidak melihat dropdown pemilihan unit lain** (karena tidak memiliki izin `AttendanceReport:ReadAllUnits`), seluruh angka dan grafiknya otomatis hanya menghitung unit ICU, dan **Rina** (perawat pelaksana) tetap ditolak oleh sistem dengan pesan akses ditolak yang ramah.

---

## 3. Gambaran Layar Target (ASCII Layout)

### 3A. Tampilan Desktop (>= 1200 px)

```text
+----------------------------------------------------------------------------------+
| HERO (Presensi & Kehadiran)                                                      |
| Dashboard Kehadiran                               [Dihitung pukul 08.15 WIB]     |
| Ringkasan kehadiran per unit dalam cakupan Anda.  [Rujukan tugas: 08.15 WIB]     |
+----------------------------------------------------------------------------------+
| INFO STATUS HITUNG (InformationAlert)                                            |
| (i) Dihitung pukul 08.15 WIB. Angka tidak diperbarui otomatis; tekan Muat Ulang. |
+----------------------------------------------------------------------------------+
| FILTER DASHBOARD (DataFilter)                                                    |
| [Tanggal: 11/12/2026]  [Unit: Semua unit v]*  [ Hari Ini ] [ Kemarin ] [Muat Ulang] |
| *Dropdown Unit hanya muncul jika memiliki izin AttendanceReport:ReadAllUnits     |
+----------------------------------------------------------------------------------+
| RINGKASAN EKSEKUTIF (5 Kartu KPI Interaktif — Klik untuk lihat rincian)          |
| +---------------+ +---------------+ +---------------+ +-----------+ +----------+ |
| | [Icon]        | | [Icon]        | | [Icon]        | | [Icon]    | | [Icon]   | |
| | KEHADIRAN     | | PEGAWAI       | | KETERLAMBATAN | | TIDAK     | | JADWAL   | |
| | HARI INI      | | BERTUGAS      | |               | | HADIR     | | WARNING  | |
| |     84        | |     38        | |      5        | |     4     | |    1     | |
| | [89,3% Hadir] | | 34 Shift ·    | | 6,7% dr hadir | | 2 Sakit · | | W6 / W7 /| |
| | 70 H · 5 T    | | 4 Siaga       | | Lihat terlama | | 1 Cuti    | | Roster   | |
| +---------------+ +---------------+ +---------------+ +-----------+ +----------+ |
+----------------------------------------------------------------------------------+
| ANALITIK VISUAL (2 Kolom Sejajar — Klik segmen/batang untuk buka Rincian)        |
| +--------------------------------------+ +-------------------------------------+ |
| | Komposisi Kehadiran Hari Ini         | | Distribusi & Kesiapan Operasional   | |
| | (Donut Chart + Legenda Interaktif)   | | [Ketidakhadiran] [Bertugas & Jadwal]| |
| |                                      | |                                     | |
| |     .---.      (*) Hadir     70 (83%)| | Sakit        [==========] 2        | |
| |    /     \     (*) Terlambat  5 (6%) | | Cuti         [=====]      1        | |
| |   | 89,3% |    (*) Blm Hadir  5 (6%) | | Tdk Ada Scan [=====]      1        | |
| |    \     /     (*) Tdk Scan   1 (1%) | | Blm Lengkap  [ ]          0        | |
| |     '---'      (*) Izin/Cuti  3 (4%) | | Izin         [ ]          0        | |
| |   84 Terjadwal                       | | Dinas Luar   [ ]          0        | |
| +--------------------------------------+ +-------------------------------------+ |
+----------------------------------------------------------------------------------+
| RINCIAN PEGAWAI (Muncul langsung saat KPI / Chart / Metrik diklik!)              |
| +------------------------------------------------------------------------------+ |
| | Rincian: Keterlambatan — Terlambat          [Aktif: 5 Pegawai] [Tutup Rincian]| |
| | DataTable: Nama | Unit | Shift | Jadwal | Scan Masuk | Terlambat (Menit)     | |
| | Pagination (pageSize = 25)                                                   | |
| +------------------------------------------------------------------------------+ |
+----------------------------------------------------------------------------------+
| EKSPLORASI SELURUH METRIK 5 KARTU (Grid Terstruktur & Seimbang)                  |
| +------------------------------------------------------------------------------+ |
| | Kehadiran Hari Ini (10 Metrik: Terjadwal, Hadir, Terlambat, Belum Hadir,     | |
| | Tidak Ada Scan, Cuti, Sakit, Izin, Dinas Luar, Tugas Belajar)                | |
| +------------------------------------------------------------------------------+ |
| | +------------------------+ +----------------------+ +----------------------+ | |
| | | Pegawai Bertugas       | | Keterlambatan        | | Jadwal Belum Lengkap | | |
| | | Bertugas, Shift, Siaga | | Terlambat (utama)    | | Belum Lengkap, W6, W7| | |
| | +------------------------+ +----------------------+ +----------------------+ | |
| +------------------------------------------------------------------------------+ |
| | Ketidakhadiran (9 Metrik: Tidak Hadir, Tidak Ada Scan, Belum Lengkap,        | |
| | Cuti, Sakit, Izin, Dinas Luar, Tugas Belajar, Alpa)                          | |
| +------------------------------------------------------------------------------+ |
+----------------------------------------------------------------------------------+
```

### 3B. Tampilan Ponsel / Mobile (Lebar `390 px`)

- Seluruh elemen tersusun **1 kolom penuh (`width: 100%`)** tanpa overflow horizontal (`scrollWidth <= innerWidth`):
  - Kartu KPI tersusun 1 kolom (atau 2 kolom kompak bila lebar >= 480 px) dengan padding ringkas dan tinggi fleksibel.
  - Grafik Donut dan Grafik Batang tersusun vertikal (atas-bawah), ukuran kontainer `ResponsiveContainer` menyesuaikan lebar layar, legenda diletakkan di bawah donut pada layar kecil.
  - Tabel **Rincian** tetap berada dalam pembungkus horizontal scroll aman (`DataTable`) agar tidak memecah layout mobile.

---

## 4. Keputusan Desain & Bisnis

| # | Hal | Pilihan | Rekomendasi | Alternatif |
| :-: | :--- | :--- | :--- | :--- |
| 1 | Pustaka Grafik (Chart Library) | A. `recharts` (`^2.15.1` sudah terpasang)<br>B. `apexcharts` / `chart.js` / `echarts` | **Pilih A (`recharts`)** — Sudah dipakai standar di seluruh dashboard modern Quilvian (HR ESS `ess-dashboard-sections.jsx`, Kasir, Farmasi, Dokter/Poliklinik), ringan, responsif di React 18, dan mudah diberi token warna CSS `var(--color-*)` serta event `onClick` per segmen/bar. | **B.** Memakai `apexcharts` atau `echarts` — kurang konsisten dengan komponen HR modern yang sudah menggunakan `recharts` dan membutuhkan wrapper DOM tambahan. |
| 2 | Cakupan Data Grafik & Perubahan Backend | A. **Frontend-only** memanfaatkan endpoint v26 existing (`GET /attendance/dashboard`)<br>B. Tambah endpoint backend baru (mis. Tren 7 Hari & Perbandingan Antar-Unit) | **Pilih A (Frontend-only)** — Endpoint existing sudah mengirim **27 angka metrik terverifikasi** di 5 kartu pada tanggal terpilih (`attendance-today`, `on-duty`, `lateness`, `absence`, `incomplete-schedule`). Seluruh angka grafik Donut (komposisi kehadiran) & Bar Chart (ketidakhadiran + kesiapan operasional) dijamin **100% sinkron** dengan `HRD-DEC-208` dan tabel rincian pegawai tanpa risiko regresi backend. | **B.** Menambah endpoint baru backend (`GET /attendance/dashboard/trends` & `/by-unit`) untuk menampilkan grafik garis 7 hari dan perbandingan antar-unit. Dicatat sebagai kandidat fase berikutnya (*Di Luar Cakupan* kecuali diminta khusus). |
| 3 | Penempatan Panel `Rincian` & Visibilitas 5 Kartu Metrik | A. Sembunyikan 5 kartu metrik ke dalam tab tertutup (`BaseTabNavigation`)<br>B. Strip 5 KPI atas + 2 Grafik + Panel `Rincian` tepat di bawah grafik + Grid 5 Kartu Metrik tetap ter-render | **Pilih B** — Pengguna mendapat alur cepat di atas (KPI + Grafik langsung klik -> muncul Rincian tepat di bawah grafik tanpa scroll panjang melewati semua kartu), **sekaligus** seluruh 5 kartu detail dan tombol metriknya tetap hadir rapi (kartu 2-3-5 berjajar 3 kolom agar seimbang) dan 100% kompatibel dengan deep-link `[cardCode]` serta tes E2E existing (`ariaLabel` `"<CardName>: <MetricLabel> <count>.*Lihat daftar pegawai"`). | **A.** Memindahkan 5 kartu ke dalam tab `BaseTabNavigation` — membuat layar sedikit lebih pendek, namun menyembunyikan metrik antar-kartu sehingga pengguna perlu 2x klik untuk berpindah metrik lintas kartu dan berpotensi mematahkan ekspektasi DOM tes E2E. |
| 4 | Sistem Warna, Token CSS & Kepatuhan Gaya | A. CSS Module lokal + 100% token `globals.css` (`var(--color-*)`, `color-mix`, `--space-*`)<br>B. Inline hex/RGB atau Tailwind classes | **Pilih A (100% Token CSS + CSS Module)** — Wajib sesuai aturan `design-tokens.md`, pola `workforce-dashboard-modern.module.css` & `ess-dashboard.module.css`, serta lolos audit ketat CSS (`ZERO` hardcoded hex `#...`, `ZERO` `rgba(...)`, `ZERO` Tailwind). | **B.** Warna hex statis di JSX (seperti beberapa komponen lama finance) — ditolak karena melanggar standar design token frontend HR terbaru. |
| 5 | Privasi, Keamanan, & Mekanisme Hitung Ulang (`HRD-DEC-208`) | A. Pertahankan manual refresh (`Muat Ulang`), jam hitung WIB, dan privasi label `Sakit`<br>B. Auto-refresh polling periodik | **Pilih A** — Mematuhi penuh `HRD-DEC-208` (`HRD-ASM-92`): dashboard dihitung saat dibuka atau saat `Muat Ulang` ditekan, tidak memicu beban kueri terus-menerus, dan tidak pernah menampilkan diagnosis medis. Preset `Hari Ini` / `Kemarin` hanya membantu mengganti filter `date`. | **B.** Polling otomatis per menit — bertentangan dengan keputusan `HRD-DEC-208` yang disetujui pengguna. |

---

## 5. Isi Layar & Aturan Tampil

### 5A. Bilah Hero, Status Hitung, & Filter (`AttendanceDashboardView`)

| Elemen | Sumber Data / Token | Aturan Tampil & Interaksi |
| :--- | :--- | :--- |
| **Hero Header** | `Hero` (`base-features/hero.jsx`) | `eyebrow`: `"Presensi & Kehadiran"`, `title`: `"Dashboard Kehadiran"`, deskripsi menjelaskan perhitungan saat buka/`Muat Ulang` dan klik angka/grafik. Sisi kanan `actions` menampilkan pill jam hitung (`Dihitung pukul HH.MM WIB`) dan jam rujukan bertugas (`Rujukan tugas: HH.MM WIB`). |
| **Alert Jam Hitung** | `InformationAlert` (`variant="info"`) | Tetap menampilkan teks lengkap `"Dihitung pukul <jamHitung>. Angka tidak diperbarui otomatis; tekan Muat Ulang untuk menghitung ulang."` saat data berhasil dimuat (menjaga kontrak UI & E2E). |
| **Filter Tanggal + Pintasan** | `FilterDatePicker` + `BaseButton` | Pemilih tanggal baku dengan bawaan tanggal hari ini WIB (`todayWib()`). Ditambah tombol cepat **`Hari Ini`** dan **`Kemarin`** (`todayWib()` vs `yesterdayWib()`). Tombol yang cocok dengan `filters.date` diberi status visual aktif. |
| **Filter Unit Kerja** | `ResourceFilterSelect` | Hanya muncul bila pengguna memiliki izin `AttendanceReport:ReadAllUnits`. Kosong berarti `"Semua unit"` dalam cakupan. |
| **Tombol Muat Ulang** | `BaseButton variant="primary"` | Memicu hitung ulang server (`reloadKey + 1`). Saat `loading`, menampilkan `"Menghitung..."` dan tombol dinonaktifkan sementara agar tidak terjadi kueri ganda. |

### 5B. Strip 5 Kartu KPI Eksekutif (Baris Atas)

| Kartu | Angka Utama (`card.count`) | Sub-metrik / Kalkulasi Persentase (Pure Frontend) | Warna Aksen (Token CSS) | Klik Utama |
| :--- | :--- | :--- | :--- | :--- |
| **Kehadiran Hari Ini** | `scheduled` (*Terjadwal*) | Badge `% Hadir`: `(present + late) / scheduled * 100` (tampil `0%` jika `scheduled == 0`), plus ringkasan `Hadir · Terlambat · Belum Hadir` | Gradien Primary Medis (`--color-primary-active` ke `--color-primary` & `--color-info`) | Membuka rincian `attendance-today` / `scheduled` |
| **Pegawai Bertugas** | `total` (*Bertugas*) | Rincian inline: `Shift Berjalan` + `Siaga Utama` pada jam rujukan `onDutyReferenceAt` | Aksen Hijau Sukses (`--color-success`) | Membuka rincian `on-duty` / `total` |
| **Keterlambatan** | `late` (*Terlambat*) | `% dari yang sudah hadir`: `late / (present + late) * 100` dan ajakan *"Klik untuk urutan terlama"* | Aksen Kuning/Amber (`--color-warning` bila `> 0`, netral lembut bila `0`) | Membuka rincian `lateness` / `late` |
| **Ketidakhadiran** | `total` (*Tidak Hadir*) | Ringkasan kategori tertinggi (mis. `Sakit`, `Cuti`, `Tidak Ada Scan`, `Alpa`) | Aksen Merah (`--color-danger` bila `> 0`, netral lembut bila `0`) | Membuka rincian `absence` / `total` |
| **Jadwal Belum Lengkap** | `total` (*Belum Lengkap*) | Status `Aman (0 Peringatan)` bila `0`, atau pecahan `Roster · W6 · W7` | Aksen Info/Ungu (`--color-info` / `--color-purple` bila `> 0`, `--color-success` bila `0`) | Membuka rincian `incomplete-schedule` / `total` |

> **Catatan Aksesibilitas:** Setiap kartu KPI maupun kotak metrik tetap membawa `aria-pressed` (saat aktif dipilih) dan label aksesibel yang jelas agar pembaca layar maupun selector pengujian dapat mengenali target kartu dan metriknya.

### 5C. Seksi Grafik Analitik (`AttendanceDashboardCharts`)

1. **Grafik Kiri — Donut Chart: "Komposisi Kehadiran Hari Ini"**
   - **Data sumber:** Metrik `attendance-today` kecuali `scheduled` (*Hadir*, *Terlambat*, *Belum Hadir*, *Tidak Ada Scan*, serta kelompok *Cuti*, *Sakit*, *Izin*, *Dinas Luar*, *Tugas Belajar*).
   - **Tampilan visual:** Donut (`innerRadius`/`outerRadius`) menggunakan `<PieChart>` + `<Pie>` + `<Cell>` dengan palet token Quilvian (`--color-success`, `--color-warning`, `--color-info`, `--color-danger`, `--color-primary`, `--color-purple`, `--color-primary-hover`, dll.). Di tengah donut tampil **persentase kehadiran hari ini** (`XX,X%`) dan keterangan `N Terjadwal`.
   - **Interaktivitas & Empty State:**
     - Hover menampilkan `<Tooltip>` bertoken CSS (nama status, jumlah pegawai, persentase terhadap `Terjadwal`, serta petunjuk *"Klik untuk lihat daftar pegawai"*).
     - Klik irisan donut **atau** klik item di daftar legenda di samping/bawahnya langsung memanggil handler pilih rincian untuk metrik terkait. Item yang sedang aktif memiliki cincin/latar sorot (`isActive`).
     - Jika `scheduled === 0` atau seluruh metrik bernilai `0`, chart tidak merender lingkaran kosong rusak melainkan tampil **Empty State** terstruktur (*"Belum ada jadwal pegawai tercatat pada tanggal dan cakupan unit ini"*).

2. **Grafik Kanan — Bar Chart Interaktif: "Ketidakhadiran & Kesiapan Operasional"**
   - **Switch Mode 2 Tampilan (Pill Toggle di Header Kartu Chart):**
     - **Mode Default — `Distribusi Ketidakhadiran`:** Menampilkan `BarChart` horizontal untuk kategori ketidakhadiran (`Tidak Ada Scan`, `Belum Lengkap`, `Cuti`, `Sakit`, `Izin`, `Dinas Luar`, `Tugas Belajar`, `Alpa`). Jika seluruh kategori `0`, menampilkan status positif rapi (*"Nihil ketidakhadiran — seluruh pegawai terjadwal hadir atau belum masuk jam shift"*).
     - **Mode Alternatif — `Bertugas & Peringatan Jadwal`:** Menampilkan `BarChart` perbandingan *Shift Berjalan*, *Siaga Utama*, *Roster Belum Terbit*, *Peringatan Kuota (W6)*, dan *Peringatan Kualifikasi (W7)*.
   - **Interaktivitas:** Setiap batang bar memiliki radius sudut halus (`radius`), tooltip bertoken CSS, label nilai di ujung batang, dan `onClick` yang langsung membuka tabel **Rincian** pegawai sesuai kategori batang yang diklik.

### 5D. Panel Rincian Pegawai & Eksplorasi Metrik Lengkap

1. **Panel Rincian (`Rincian: <Nama Kartu> — <Nama Metrik>`):**
   - Ditempatkan **tepat di bawah Seksi Grafik Analitik** sehingga begitu angka KPI, irisan grafik, atau kotak metrik diklik, tabel daftar pegawai langsung tampil dalam jangkauan pandang (ditambah banner indikator konteks aktif & tombol **`Tutup Rincian`**).
   - Tetap memakai `DataTable` dan `RegionPagination` (`pageSize = 25`) dengan kolom adaptif dari `DASHBOARD_DETAIL_COLUMNS[selected.cardCode]` dan format sel (`formatDashboardCell`).
   - Privasi tetap terjaga (`HRD-DEC-112`): status cuti sakit hanya bertuliskan `"Sakit"`.
2. **Grid Eksplorasi 5 Kartu Metrik Detail:**
   - Tetap merender ke-5 kartu dengan `HrPanel` + `SummaryCards` di bawah panel rincian (atau saat belum ada rincian dipilih), ditata dengan grid responsif yang seimbang:
     - **Baris A (Full Width):** *Kehadiran Hari Ini* (10 metrik tersusun grid rapi, tidak berdesakan).
     - **Baris B (Grid 3 Kolom Seimbang di Desktop):** *Pegawai Bertugas* (3 metrik), *Keterlambatan* (1 metrik), *Jadwal Belum Lengkap* (4 metrik) berjajar rapi agar tidak menyisakan ruang kosong berlebih.
     - **Baris C (Full Width):** *Ketidakhadiran* (9 metrik tersusun grid rapi).
   - Kartu yang cocok dengan parameter rute `/hr/attendance/dashboard/[cardCode]` (`focusCard`) tetap mendapat sorotan bingkai fokus visual (`focusCard` / scroll-into-view) dan membuka metrik primernya secara otomatis seperti perilaku eksisting.

---

## 6. Perubahan File (Dibuat & Diubah)

Semua perubahan berada di repository **Frontend (`QuilvianSystemFrontendDev`)**. Tidak ada perubahan kode aplikasi di Backend (`NewQuilvianSystemBackend`).

| Status | Path File | Ringkasan Peran & Perubahan |
| :--- | :--- | :--- |
| **Baru** | `QuilvianSystemFrontendDev/src/style/hr/attendance/attendance-dashboard.module.css` | CSS Module khusus Dashboard Kehadiran berisi tata letak strip 5 KPI eksekutif berikon, badge status, grid analitik 2 kolom, styling legenda interaktif + tooltip chart, toggle pill mode chart, highlight kartu aktif/fokus, banner rincian aktif, grid 3 kolom seimbang, dan media query responsif hingga 390 px — **100% menggunakan variabel token `globals.css`**. |
| **Baru** | `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-dashboard-charts.jsx` | Komponen chart client berbasis `recharts` (`PieChart` Donut Komposisi Kehadiran + `BarChart` Distribusi Ketidakhadiran & Kesiapan Operasional dengan switch mode, custom tooltip bertoken, legenda aksesibel, empty state, dan handler klik dua arah menuju panel Rincian). |
| **Diubah** | `QuilvianSystemFrontendDev/src/utils/hr/attendance/attendance-dashboard-utils.js` | Tambah fungsi murni: `shiftWibDate`, `yesterdayWib`, `formatWibDateLabel`, `computeDashboardKpis`, `buildAttendanceCompositionData`, `buildAbsenceDistributionData`, dan `buildOperationalReadinessData`. Fungsi eksisting (`todayWib`, `orderCards`, `primaryMetric`, `DASHBOARD_CARD_META`, `DASHBOARD_DETAIL_COLUMNS`, `formatDashboardCell`, dll.) tetap dipertahankan utuh. |
| **Diubah** | `QuilvianSystemFrontendDev/src/components/view/hr/attendance/attendance-dashboard-view.jsx` | Integrasikan Hero pill status, pintasan filter `Hari Ini` / `Kemarin`, Strip 5 KPI Eksekutif, `AttendanceDashboardCharts`, penempatan strategis Panel `Rincian` tepat di bawah grafik, serta grid terstruktur 5 kartu metrik detail dengan pelestarian `ariaLabel`, heading, `focusCard`, dan guard 403. |
| **Diubah** | `QuilvianSystemFrontendDev/tests/unit/hr-attendance-dashboard-utils.test.mjs` | Tambah unit test untuk seluruh fungsi baru di `attendance-dashboard-utils.js` (perhitungan persentase KPI dengan pembagi nol, pembentukan data Donut & Bar chart, dan kalkulasi tanggal WIB `yesterdayWib`). |
| **Diubah** | `QuilvianSystemFrontendDev/tests/e2e/hr-attendance-dashboard.spec.mjs` | Verifikasi tambahan untuk komponen UI & grafik baru (render SVG `recharts`, klik kartu KPI/bar/legenda membuka `Rincian`, tombol pintas `Kemarin`/`Hari Ini`) sambil menjaga seluruh skenario otorisasi & drilldown eksisting tetap hijau. |

---

## 7. Urutan Pengerjaan (Fase) & Spesifikasi Endpoint Bergaya Swagger

### 7A. Urutan Pengerjaan (4 Fase)

1. **Fase 1 — Helper Analitik & Unit Test Fondasi (`attendance-dashboard-utils.js` + unit test):**
   - Menambahkan kalkulasi murni tanggal WIB (`yesterdayWib`, `shiftWibDate`, `formatWibDateLabel`), ringkasan KPI & rasio persentase (`computeDashboardKpis`), serta transformer data untuk Donut & Bar Chart.
   - Menjalankan `npm run test:unit` untuk memastikan baseline test utilitas dashboard hijau sebelum menyentuh komponen React.
2. **Fase 2 — Stylesheet Token & Komponen Grafik (`attendance-dashboard.module.css` + `attendance-dashboard-charts.jsx`):**
   - Membuat CSS Module berbasis token 100% (`var(--color-*)`, `color-mix`, `--space-*`, `--radius-*`, `--shadow-*`).
   - Membangun `AttendanceDashboardCharts` memakai `recharts`, lengkap dengan custom tooltip bertoken, legenda klik-langsung, switch mode chart kanan (*Ketidakhadiran* vs *Bertugas & Peringatan Jadwal*), dan empty state.
3. **Fase 3 — Integrasi Layar Utama (`attendance-dashboard-view.jsx`) & Pembaruan E2E Spec:**
   - Memperbarui `AttendanceDashboardView` dengan Hero pill, pintasan tanggal cepat, 5 KPI Eksekutif, seksi chart, panel Rincian strategis tepat di bawah chart, dan grid 5 kartu metrik seimbang.
   - Memperbarui/menambah skenario E2E di `hr-attendance-dashboard.spec.mjs` dan memastikan kecocokan rute `[cardCode]` serta guard role 403.
4. **Fase 4 — Audit Kualitas & Verifikasi Menyeluruh:**
   - Menjalankan ESLint, pemeriksa kepatuhan CSS token, seluruh unit test dibanding baseline `HEAD`, production build (`npm run build`), serta uji langsung pada Chrome headed (desktop 1440px dan mobile 390px) menggunakan akun uji tanpa menulis data ke database.

### 7B. Spesifikasi Endpoint Bergaya Swagger (Kontrak Existing — Read-Only)

Seluruh data berasal dari endpoint backend yang sudah berjalan tanpa perlu modifikasi backend pada fase ini:

#### `[Tags("AttendanceDashboard")]` — `AttendanceDashboardController`
*Lokasi Backend:* `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/AttendanceManagement/Controllers/AttendanceDashboardController.cs`

| Method | Path | Deskripsi | Otorisasi | Query / Request | Response Utama |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/corporate/human-resource/attendance/dashboard` | Menghitung dan mengambil ringkasan 5 kartu dashboard beserta seluruh angka metrik untuk tanggal dan unit terpilih. | `AttendanceDashboard:Read` (cakupan unit via `HrdUnitScopeService`; 403 bila di luar cakupan) | `date` (`YYYY-MM-DD`, opsional, default hari ini WIB), `organizationUnitId` (`Guid`, opsional, null = semua unit dalam cakupan) | `date`, `organizationUnitId`, `calculatedAt`, `onDutyReferenceAt`, `cards[]` (`cardCode`, `cardName`, `count`, `metrics[]`: `key`, `label`, `count`) |
| `GET` | `/api/v1/corporate/human-resource/attendance/dashboard/cards/{cardCode}/details` | Mengambil daftar rincian pegawai terpaginasi di balik satu metrik kartu. | `AttendanceDashboard:Read` | Path: `cardCode` (`attendance-today` \| `on-duty` \| `lateness` \| `absence` \| `incomplete-schedule`); Query: `date`, `organizationUnitId`, `metric`, `pageNumber`, `pageSize` (1..100) | `cardCode`, `cardName`, `metric`, `metricLabel`, `date`, `organizationUnitId`, `calculatedAt`, `pageNumber`, `pageSize`, `totalData`, `totalPage`, `items[]` |

#### `[Tags("Master Data - Organization Units")]` — `OrganizationUnitController`
*Lokasi Backend:* `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/MasterData/Organization/Controllers/OrganizationUnitController.cs`

| Method | Path | Deskripsi | Otorisasi | Query / Request | Response Utama |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/corporate/human-resource/organization-units/options` | Mengisi opsi dropdown unit kerja pada filter dashboard. | Filter ditampilkan di UI hanya jika pengguna memiliki `AttendanceReport:ReadAllUnits` | Query standar opsi / pencarian nama unit (`ResourceFilterSelect`) | Daftar opsi `{ value/id, label/name }` unit aktif |

---

## 8. Rencana Pengujian & Kriteria Lulus

1. **Pemeriksaan Linter & Kepatuhan Token CSS:**
   - ESLint pada seluruh file yang diubah/ditambahkan: `0` error.
   - Audit kepatuhan CSS (zero hardcoded hex/rgba di CSS Module & komponen baru, 100% token `globals.css`): lulus tanpa temuan pelanggaran.
2. **Unit Test (`npm run test:unit`):**
   - Seluruh pengujian baru di `tests/unit/hr-attendance-dashboard-utils.test.mjs` lulus (`100%` pass untuk perhitungan KPI, persentase saat `scheduled = 0`, pembentukan seri chart, dan preset tanggal WIB).
   - Total unit test keseluruhan dibanding baseline `HEAD`: **0 regresi baru**.
3. **Build Produksi (`npm run build`):**
   - Kompilasi Next.js App Router selesai dengan exit code `0` tanpa error SSR/client boundary (khususnya penggunaan `recharts` pada `"use client"` dan pembungkus dinamis/responsif).
4. **Uji Browser Chrome Headed (Desktop 1440 px & Mobile 390 px, dengan intercept API aman tanpa tulis DB):**
   - Halaman `/hr/attendance/dashboard` memuat Hero, strip 5 KPI eksekutif dengan angka + persen, 2 grafik `recharts` ter-render (`svg` non-nol lebar/tingginya), dan info jam hitung `Dihitung pukul ... WIB`.
   - Klik irisan Donut Chart, klik batang Bar Chart, klik kartu KPI, dan klik kotak metrik semuanya memicu `GET .../details` dan menampilkan panel **`Rincian: ...`** lengkap dengan tabel pegawai dan tombol **`Tutup Rincian`**.
   - Klik tombol pintas **`Kemarin`** mengubah filter tanggal dan memuat ulang dashboard; klik **`Hari Ini`** mengembalikan ke tanggal WIB hari ini.
   - Toggle mode chart kanan (*Distribusi Ketidakhadiran* <-> *Bertugas & Peringatan Jadwal*) berganti data dengan mulus tanpa error konsol.
   - Uji kasus batas: data nol semua (`scheduled = 0`, `absence = 0`) menampilkan empty state bersih tanpa `NaN%` atau grafik rusak; rute `/hr/attendance/dashboard/lateness` tetap membuka fokus kartu terkait; akun non-berwenang (`403`) tetap menampilkan peringatan penolakan akses.
   - Uji responsif mobile **`390 px`**: seluruh kartu KPI, grafik Donut/Bar, filter, dan tabel Rincian tidak menyebabkan overflow horizontal (`documentElement.scrollWidth <= window.innerWidth`).

---

## 9. Di Luar Cakupan (Out of Scope)

Item berikut sengaja tidak dimasukkan dalam lingkup planning ini (dapat diajukan sebagai modul/task terpisah di masa depan):

1. **Grafik Tren Multi-Hari (7 / 14 / 30 Hari Terakhir) & Grafik Perbandingan Antar-Unit:** Memerlukan penambahan endpoint agregasi baru di backend `NewQuilvianSystemBackend` karena API dashboard saat ini hanya menghitung 1 tanggal tunggal (`date`) tanpa pemecahan agregat per unit.
2. **Pembaruan Real-Time / Auto-Polling Otomatis:** Dikecualikan secara sadar sesuai keputusan `HRD-DEC-208` dan `HRD-ASM-92` (angka dihitung hanya saat halaman dibuka atau tombol `Muat Ulang` ditekan).
3. **Ekspor PDF / Excel Langsung dari Dashboard:** Fitur ekspor laporan lengkap sudah tersedia khusus pada sub-modul *Laporan Kehadiran* (`HRD-DEC-206`).
4. **Pengubahan Izin Role, Cakupan Unit Server, atau Diagnosis Surat Sakit:** Tetap mengikuti aturan backend eksisting dan privasi medis `HRD-DEC-112`.
5. **Commit Git / Push / Migration Database:** Hanya implementasi frontend terverifikasi lokal setelah persetujuan.

---

## 10. Hasil Implementasi & Pengujian *(Diisi setelah Fase 1–4 disetujui dan dijalankan)*

*Status saat ini: Menunggu persetujuan pengguna untuk mulai pengerjaan.*
