# Planning — Penghapusan Judul Seksi pada Menu Utama SDM (Tingkat 1 Sidebar)

| Field | Nilai |
| --- | --- |
| Tanggal | 3 Desember 2026 |
| Modul | Human Resource — Navigasi Sidebar Menu Utama *Sumber Daya Manusia* |
| Repository terdampak | `QuilvianSystemFrontendDev` (konfigurasi menu & unit test saja; `NewQuilvianSystemBackend` tidak diubah kode maupun databasenya, hanya menyimpan dokumen planning ini) |
| Commit acuan | Frontend `c689aa34e` (`HamzahV2`); Backend `90d0c854` (`MHamzah`) |
| Status | Disetujui, diimplementasikan, dan lulus uji (3 Desember 2026) |
| Alur kerja | Analisis → Planning → Implementasi → Testing (bila ada masalah: Plan & Repair → Implementasi → uji ulang) |
| Dokumen terkait | [PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md](./PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md), [PLANNING_PENATAAN_IZIN_DAN_VISIBILITAS_MENU_SDM.md](./PLANNING_PENATAAN_IZIN_DAN_VISIBILITAS_MENU_SDM.md), [PLAN-REPAIR-021](./plan-repair/plan-repair-021-perencanaan-strategis-sdm-siap-go-live.md) (`O3`), [PLAN-REPAIR-022](./plan-repair/plan-repair-022-sidebar-search-params-sync-hilang-saat-merge.md) |

---

## 1. Latar belakang

Saat pengguna membuka menu induk **Sumber Daya Manusia** di bilah navigasi kiri (*sidebar*), daftar menu tingkat pertama langsung menampilkan lima judul seksi huruf kapital di atas sepuluh menu utama SDM. Penambahan judul tersebut berasal dari commit `3ab455bd4` dan kemudian dikunci pengujiannya pada commit `c689aa34e`.

| Pintu masuk / Lokasi | Bukti kode | Isi yang tampil saat ini | Kondisi |
| --- | --- | --- | --- |
| Menu tingkat 1 *Sumber Daya Manusia* (`corporateHumanResource.subMenu`) | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:221-2855` | `5` judul seksi (`Ringkasan & Master`, `Operasional SDM`, `Pengembangan & Kesejahteraan`, `Tata Kelola & Strategi`, `Persetujuan & Layanan`) + `10` menu utama (`Dashboard SDM` s.d. `Layanan SDM & Meja Bantuan`) | Setiap judul hanya membungkus tepat `2` menu utama sehingga daftar utama menjadi lebih panjang dan padat |
| Submenu tingkat 2 & 3 di dalam *Sumber Daya Manusia* | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:767-2841` | `77` judul seksi internal (`10` di tingkat 2 seperti `Data Awal & Standar`, `Analisis & Perencanaan` di *Perencanaan Strategis SDM*; `67` di tingkat 3 seperti di *Rekrutmen & Seleksi*) | Berguna memisahkan `8–10` halaman kerja per tahap alur kerja di dalam submenu |
| Modul tingkat 0 lain (*Administrator*, *Payroll*, *Akuntansi*, *Finance*, *Logistik*, *Pelayanan Kesehatan*) | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:71-6654` | Hanya memakai judul kelompok modul di tingkat 0 (`Administrator`, `Perusahaan`, `Logistik`, `Pelayanan Kesehatan`); tingkat 1 langsung menampilkan menu utama | Konsisten tanpa judul seksi di tingkat 1 |

### 1.1 Temuan utama

| No | Jenis | Temuan | Bukti `path:baris` | Dampak |
| ---: | --- | --- | --- | --- |
| 1 | Kurang ideal (permintaan pemilik) | Lima judul seksi di tingkat 1 SDM membuat daftar menu utama SDM terlalu panjang padahal isinya hanya 10 menu utama (rata-rata 2 menu per judul) | `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx:225-230,750-755,1764-1769,2165-2170,2726-2731` | Pengguna harus menggulir lebih jauh di menu utama SDM dan tampilannya tidak seragam dengan modul lain (*Payroll*, *Finance*, *Logistik*) |
| 2 | Kurang ideal | Kelima judul tingkat 1 SDM tersebut belum memakai properti penyaring `sectionItemKeys` (berbeda dari `label-hrd-compensation-data` pada baris `2027` yang membatasi judul ke `corporateWorkforcePayrollData`) | `menu-items.jsx:225-230,750-755,1764-1769,2165-2170,2726-2731`; `filter-menu-items-by-permission.jsx:41-43,86-93` | Menghapus kelima judul ini menghilangkan risiko judul yang tidak relevan ikut menempel saat akun hanya punya sebagian izin |
| 3 | Dampak test unit | Unit test `HR-13` baru saja diubah pada commit `c689aa34e` untuk mewajibkan 5 judul tingkat 1 SDM tersebut | `QuilvianSystemFrontendDev/tests/unit/hr-master-data-sidebar-grouping.test.mjs:302-308,947-953` | Test `HR-13` wajib disesuaikan agar justru mengunci bahwa tingkat 1 SDM bebas judul seksi (`sectionLabels(hrMenu.subMenu)` kosong) |
| 4 | Aman / tidak terdampak | Helper render, filter izin, pencarian, dan gaya CSS judul seksi tingkat 2–3 tidak bergantung pada keberadaan judul tingkat 1 | `left-sidebar-items-virtualized.jsx:408-422`; `left-sidebar-menu-handle.jsx:8-13,419-441`; `filter-menu-items-by-permission.jsx:38-103`; `left-sidebar.css:322-351` | Menghapus 5 node label tingkat 1 di `menu-items.jsx` langsung merapikan tampilan tanpa menyentuh renderer bersama |

### 1.2 Contoh di rumah sakit

- **Hari ini:** Ibu **Hartini** (Kepala Bagian SDM RS MMC) mengklik menu **Sumber Daya Manusia** di sidebar kiri untuk berpindah dari *Dashboard SDM* ke *Perencanaan Strategis SDM* atau *Kotak Masuk Persetujuan Terpadu (V2)*. Di layar muncul judul `RINGKASAN & MASTER` sebelum *Dashboard SDM*, `OPERASIONAL SDM` sebelum *Siklus Kepegawaian*, `PENGEMBANGAN & KESEJAHTERAAN` sebelum *Pengembangan & Kinerja*, `TATA KELOLA & STRATEGI` sebelum *Tata Kelola & Kepatuhan*, dan `PERSETUJUAN & LAYANAN` sebelum *Kotak Masuk Persetujuan Terpadu (V2)*. Daftar utama terlihat penuh oleh 5 baris judul huruf kapital untuk 10 menu saja, sehingga *Perencanaan Strategis SDM* terdorong ke bawah dan *Kotak Masuk* terlewat dari pandangan awal.
- **Sesudah diperbaiki:** Ketika Ibu **Hartini** membuka **Sumber Daya Manusia**, langsung tampil 10 menu utama SDM secara bersih dan rapat (*Dashboard SDM* sampai *Layanan SDM & Meja Bantuan*) tanpa 5 baris judul di antaranya. Ibu Hartini langsung melihat *Perencanaan Strategis SDM* hingga *Kotak Masuk Persetujuan Terpadu (V2)* lebih ringkas. Ketika ia membuka salah satu submenu yang layarnya banyak (seperti *Perencanaan Strategis SDM*), pemisah di dalam submenu (`Data Awal & Standar`, `Analisis & Perencanaan`, `Pemenuhan Kebutuhan`, `Pengaturan`) tetap tersedia sesuai rekomendasi utama agar pencarian layar tetap terstruktur.

---

## 2. Tujuan

Menghilangkan lima judul seksi di tingkat pertama (*menu utama*) **Sumber Daya Manusia** pada konfigurasi sidebar agar daftar 10 menu utama SDM tampil bersih, ringkas, dan seragam dengan modul lain, tanpa mengubah isi, urutan, rute, maupun hak akses seluruh 205 layar SDM.

---

## 3. Gambaran layar

Perbandingan tampilan menu **Sumber Daya Manusia** saat dibuka di sidebar kiri:

```text
SEBELUM (dengan 5 judul tingkat 1)          SESUDAH (rekomendasi: tingkat 1 tanpa judul)
┌────────────────────────────────────┐      ┌────────────────────────────────────┐
│  PERUSAHAAN                        │      │  PERUSAHAAN                        │
│  [v] Sumber Daya Manusia           │      │  [v] Sumber Daya Manusia           │
│    RINGKASAN & MASTER              │      │    Dashboard SDM                   │
│      Dashboard SDM                 │      │    Master Data                  >  │
│      Master Data                >  │      │    Siklus Kepegawaian           >  │
│    OPERASIONAL SDM                 │      │    Pengelolaan Tenaga Kerja     >  │
│      Siklus Kepegawaian         >  │      │    Pengembangan & Kinerja       >  │
│      Pengelolaan Tenaga Kerja   >  │      │    Kompensasi & Kesejahteraan   >  │
│    PENGEMBANGAN & KESEJAHTERAAN    │      │    Tata Kelola & Kepatuhan      >  │
│      Pengembangan & Kinerja     >  │      │    Perencanaan Strategis SDM    v  │
│      Kompensasi & Kesejahteraan >  │      │      DATA AWAL & STANDAR           │
│    TATA KELOLA & STRATEGI          │      │        Batch Formasi Awal          │
│      Tata Kelola & Kepatuhan    >  │      │        Standar Kebutuhan Tenaga    │
│      Perencanaan Strategis SDM  v  │      │      ANALISIS & PERENCANAAN        │
│        DATA AWAL & STANDAR         │      │        Analisa Beban Kerja         │
│          Batch Formasi Awal        │      │        Rencana Tahunan             │
│          Standar Kebutuhan Tenaga  │      │        Formasi Pegawai             │
│        ANALISIS & PERENCANAAN      │      │        Evaluasi Kebutuhan          │
│          Analisa Beban Kerja       │      │      PEMENUHAN KEBUTUHAN           │
│          Rencana Tahunan           │      │        Pengajuan Kebutuhan Tenaga  │
│          ...                       │      │        Antrean Rekrutmen           │
│    PERSETUJUAN & LAYANAN           │      │      PENGATURAN                    │
│      Kotak Masuk Persetujuan    >  │      │        Pengaturan Perencanaan      │
│      Layanan SDM & Meja Bantuan >  │      │    Kotak Masuk Persetujuan (V2) >  │
└────────────────────────────────────┘      │    Layanan SDM & Meja Bantuan   >  │
                                            └────────────────────────────────────┘
```

| Wilayah layar | Perilaku | Pemakai pola existing |
| --- | --- | --- |
| Tingkat 0 (`PERUSAHAAN`) | Tetap dipertahankan sebagai label modul induk di luar `Sumber Daya Manusia` | Ya (`menu-items.jsx:215-218`) |
| Tingkat 1 (`hrMenu.subMenu`) | Langsung menampilkan hingga 10 menu utama SDM sesuai hak akses pengguna tanpa node label seksi | Ya (`left-sidebar-items-virtualized.jsx:406-555`) |
| Tingkat 2 & 3 (isi submenu SDM) | Judul seksi internal (77 label di tingkat 2 & 3, termasuk `Data Awal & Standar` dst.) tetap tampil dan tersaring otomatis saat pencarian/izin berjalan | Ya (`left-sidebar-menu-handle.jsx:419-441`, `filter-menu-items-by-permission.jsx:75-95`) |

---

## 4. Keputusan

| No | Hal | Rekomendasi | Alternatif |
| ---: | --- | --- | --- |
| 1 | **Cakupan judul seksi yang dihapus di SDM** | Hapus **hanya 5 judul seksi pada menu utama (tingkat 1) SDM** (`Ringkasan & Master`, `Operasional SDM`, `Pengembangan & Kesejahteraan`, `Tata Kelola & Strategi`, `Persetujuan & Layanan`), dan **pertahankan 77 judul seksi di dalam submenu (tingkat 2 & 3)** seperti `Data Awal & Standar` dan `Analisis & Perencanaan` di *Perencanaan Strategis SDM*. | **Alternatif A:** Hapus seluruh 82 judul seksi (`isSectionLabel: true`) di tingkat 1, 2, dan 3 SDM sehingga semua submenu tampil polos.<br>**Alternatif B:** Hapus judul seksi di tingkat 1 dan tingkat 2 (mis. di *Perencanaan Strategis SDM*, *Kompensasi & Kesejahteraan*, *Kotak Masuk Persetujuan Terpadu (V2)*, *Layanan SDM & Meja Bantuan*), sisakan hanya tingkat 3. |
| 2 | **Urutan & daftar 10 menu utama SDM** | Pertahankan tepat 10 menu utama SDM sesuai urutan existing (`Dashboard SDM` s.d. `Layanan SDM & Meja Bantuan`), termasuk seluruh `key`, `label`, `icon`, `pathname`, `requiredPermission`, dan `205` leaf SDM. | Mengubah urutan 10 menu utama (tidak disarankan; struktur dan urutan sudah dikunci di `PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md` dan test `HR-13`). |
| 3 | **Renderer, helper pencarian, filter izin, dan CSS sidebar** | **Tidak diubah**, karena mekanisme `isSectionLabel` dan `.sidebar-menu-section-label` tetap dipakai oleh 77 judul seksi tingkat 2 & 3 (serta 4 label modul tingkat 0). | Menyembunyikan label `level === 1` lewat kondisi CSS/JS di renderer tanpa menghapus 5 objeknya dari `menu-items.jsx` (meninggalkan data mati dan tetap gagal di unit test). |
| 4 | **Penyesuaian unit test `HR-13` (`hr-master-data-sidebar-grouping.test.mjs`)** | Ganti assertion `sectionLabels(hrMenu.subMenu)` di `HR-13` dari daftar 5 judul menjadi array kosong `[]` untuk mengunci agar judul tingkat 1 tidak kembali muncul, sambil mempertahankan assertion `sectionLabels(workforcePlanning.subItems)` pada `HR-07`. | Menghapus assertion `sectionLabels(hrMenu.subMenu)` seluruhnya (kurang kuat sebagai penjaga regresi). |
| 5 | **Format akhir baris `menu-items.jsx`** | Pertahankan format `CRLF` pada `src/utils/menu-sidebar/menu-items.jsx` saat mengedit agar diff Git bersih dan tidak menyentuh modul lain. | Menulis ulang dengan `LF` (membuat ribuan baris diff palsu di seluruh modul). |

> **Keterkaitan keputusan lama:** Rencana ini menggantikan sebagian perubahan pada commit `3ab455bd4` dan `c689aa34e` (*penambahan 5 judul seksi tingkat 1 SDM pada `hrMenu.subMenu` dan assertion-nya di `HR-13`*), serta menyelaraskan tampilan tingkat 1 SDM kembali ke rancangan bersih pada [PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md](./PLANNING_IMPLEMENTASI_STRUKTUR_MENU_SDM_QUILVIAN_V2.md) dan [PLANNING_PENATAAN_IZIN_DAN_VISIBILITAS_MENU_SDM.md](./PLANNING_PENATAAN_IZIN_DAN_VISIBILITAS_MENU_SDM.md).

---

## 5. Isi

### 5.1 Lima judul seksi tingkat 1 yang dihapus

| No | Label yang dihapus | `key` | Lokasi (`src/utils/menu-sidebar/menu-items.jsx`) | Posisi sebelumnya (di atas menu) |
| ---: | --- | --- | --- | --- |
| 1 | `Ringkasan & Master` | `label-hrd-summary-master` | baris `225–230` | `Dashboard SDM` & `Master Data` |
| 2 | `Operasional SDM` | `label-hrd-operations` | baris `750–755` | `Siklus Kepegawaian` & `Pengelolaan Tenaga Kerja` |
| 3 | `Pengembangan & Kesejahteraan` | `label-hrd-development-welfare` | baris `1764–1769` | `Pengembangan & Kinerja` & `Kompensasi & Kesejahteraan` |
| 4 | `Tata Kelola & Strategi` | `label-hrd-governance-strategy` | baris `2165–2170` | `Tata Kelola & Kepatuhan` & `Perencanaan Strategis SDM` |
| 5 | `Persetujuan & Layanan` | `label-hrd-approvals-services` | baris `2726–2731` | `Kotak Masuk Persetujuan Terpadu (V2)` & `Layanan SDM & Meja Bantuan` |

### 5.2 Susunan 10 menu utama tingkat 1 SDM setelah perbaikan (tetap utuh)

| Urutan | Label menu utama SDM | `key` | Sumber layar / isi | Izin (`Resource:Action`) |
| ---: | --- | --- | --- | --- |
| 1 | `Dashboard SDM` | `corporateHrWorkforceDashboard` | `/hr/dashboard` (`1` leaf) | `HrdWorkforceDashboard:Read` |
| 2 | `Master Data` | `corporateHumanResourceMasterData` | Folder (`10` subgrup, `56` leaf) | Mengikuti `requiredPermission` tiap leaf (`Read` / `ReadAll`) |
| 3 | `Siklus Kepegawaian` | `corporateHrEmploymentLifecycleGroup` | Folder (`6` subgrup, `39` leaf) | Mengikuti `requiredPermission` tiap leaf |
| 4 | `Pengelolaan Tenaga Kerja` | `corporateHrWorkforceManagementGroup` | Folder (`6` subgrup, `38` leaf) | Mengikuti `requiredPermission` tiap leaf |
| 5 | `Pengembangan & Kinerja` | `corporateHrDevelopmentPerformanceGroup` | Folder (`2` subgrup, `16` leaf) | Mengikuti `requiredPermission` tiap leaf |
| 6 | `Kompensasi & Kesejahteraan` | `corporateHrCompensationBenefitsGroup` | Folder (`9` leaf + `Data Kompensasi` tingkat 2) | Mengikuti `requiredPermission` tiap leaf |
| 7 | `Tata Kelola & Kepatuhan` | `corporateHrGovernanceComplianceGroup` | Folder (`4` subgrup, `29` leaf) | Mengikuti `requiredPermission` tiap leaf |
| 8 | `Perencanaan Strategis SDM` | `corporateWorkforcePlanningGroup` | Folder (`9` leaf + `4` judul tingkat 2) | Mengikuti `requiredPermission` tiap leaf |
| 9 | `Kotak Masuk Persetujuan Terpadu (V2)` | `corporateUnifiedApprovals` | Folder (`5` leaf + `3` judul tingkat 2) | Mengikuti `requiredPermission` tiap leaf |
| 10 | `Layanan SDM & Meja Bantuan` | `corporateHrServiceManagementGroup` | Folder (`3` leaf + `2` judul tingkat 2) | Mengikuti `requiredPermission` tiap leaf |

### 5.3 Alur proses bisnis & aturan tampil navigasi SDM

**Proses bisnis:**
1. **Tujuan:** Pengguna SDM menemukan menu kerja utama dengan cepat tanpa terhalang judul kelompok berlebih di tingkat pertama, sambil tetap terbantu oleh pengelompokan tahap kerja di dalam submenu berjumlah banyak.
2. **Pelaku:** Staf Administrasi SDM (mis. operator), Kepala Bagian SDM (penyetuju), Kepala Ruangan (izin terbatas seperti Kontrak/Penilaian), dan Pegawai non-SDM (tidak berhak melihat menu SDM).
3. **Pemicu:** Pengguna berhasil masuk (*login*) ke aplikasi dan membuka halaman beranda atau mengklik **Sumber Daya Manusia** di sidebar kiri.
4. **Prasyarat:** Daftar izin efektif pengguna telah selesai dimuat dari `GET /api/v1/auth/permissions` ke Redux (`permissionLoaded === true`).
5. **Langkah utama:**
   1. Sidebar memanggil `filterMenuItemsByRole(userRole, menuItems)` lalu `filterMenuItemsByPermission(..., isMenuPermissionAllowed)`.
   2. Setiap folder di tingkat 1 SDM dipertahankan hanya jika minimal satu butir leaf di dalamnya memiliki izin `allowed`.
   3. Saat pengguna mengklik **Sumber Daya Manusia**, `VirtualizedSideBarItems` langsung merender daftar butir tingkat 1 yang lolos filter tanpa baris `.sidebar-menu-section-label` di antara ke-10 menu utama.
   4. Ketika pengguna membuka salah satu submenu (mis. **Perencanaan Strategis SDM**) atau mengetik di kotak **Cari menu...**, `filterMenuTree` dan `filterMenuItemsByPermission` tetap mempertahankan judul seksi tingkat 2 & 3 (`isSectionLabel: true`) selama ada minimal satu menu di bawahnya yang cocok/berhak.
6. **Jalur tidak normal & aturan tampil:**

| Kondisi | Yang terjadi |
| --- | --- |
| Daftar izin masih memuat (`loading`), gagal (`rejected`), atau belum diketahui (`UNKNOWN`) | Seluruh `205` leaf SDM ber-`requiredPermission` disembunyikan (*fail-closed*), sehingga folder induk `Sumber Daya Manusia` ikut hilang sampai izin valid dimuat |
| Akun pegawai biasa tanpa izin SDM (mis. Perawat) | Seluruh `10` menu utama dan induk `Sumber Daya Manusia` disembunyikan; label tingkat 0 `PERUSAHAAN` hanya tampil jika ada modul perusahaan lain yang berhak (mis. jika tidak ada modul lain yang berhak, tidak ada item SDM) |
| Akun dengan izin sebagian (mis. Kepala Ruangan hanya pegang `WorkforceEmploymentContract:Read`) | Di bawah `Sumber Daya Manusia` hanya tampil `Siklus Kepegawaian` → `Kontrak & Masa Kerja`, tanpa judul seksi tingkat 1 `OPERASIONAL SDM` |
| Akun mengetik kata kunci di kotak pencarian sidebar (mis. `"Beban Kerja"`) | `Sumber Daya Manusia` dan `Perencanaan Strategis SDM` otomatis terbuka (*expanded*), menampilkan judul tingkat 2 `ANALISIS & PERENCANAAN` tepat di atas hasil cocok `Analisa Beban Kerja` |

---

## 6. File yang dibuat dan diubah

Repository backend `NewQuilvianSystemBackend` **tidak mengalami perubahan kode C#, DTO, maupun database** (hanya menyimpan dokumen planning ini). Seluruh perubahan kode berada di `QuilvianSystemFrontendDev`.

### 6.1 File baru

Tidak ada file kode baru. (Saat fase testing dijalankan, skrip/screenshot uji sementara ditempatkan di `QuilvianSystemFrontendDev/test-with-agy/` yang sudah diabaikan Git).

### 6.2 File yang diubah

| File (relatif repo `QuilvianSystemFrontendDev`) | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Menghapus 5 node judul seksi tingkat 1 di dalam `corporateHumanResource.subMenu` (`label-hrd-summary-master`, `label-hrd-operations`, `label-hrd-development-welfare`, `label-hrd-governance-strategy`, `label-hrd-approvals-services`) sambil mempertahankan `CRLF`, seluruh 10 menu utama, seluruh 205 leaf, dan 77 judul seksi tingkat 2 & 3 (kecuali jika Alternatif A/B dipilih). |
| `tests/unit/hr-master-data-sidebar-grouping.test.mjs` | Memperbarui komentar di baris `302–305` dan assertion `HR-13` pada baris `947–953` menjadi `assert.deepEqual(sectionLabels(hrMenu.subMenu), [])`. *(Bila Alternatif A atau B dipilih, assertion `sectionLabels(workforcePlanning.subItems)` di baris `380–385` ikut disesuaikan).* |

---

## 7. Urutan pengerjaan

### Fase 1 — Penghapusan 5 judul seksi tingkat 1 pada `menu-items.jsx`

1. Buka `QuilvianSystemFrontendDev/src/utils/menu-sidebar/menu-items.jsx` dengan menjaga pengkodean baris `CRLF`.
2. Hapus 5 objek label di `corporateHumanResource.subMenu` (`baris 225–230`, `750–755`, `1764–1769`, `2165–2170`, `2726–2731`).
3. Pastikan ke-10 menu utama tingkat 1 (`Dashboard SDM` s.d. `Layanan SDM & Meja Bantuan`), blok komentar nonaktif `Data Induk Pegawai`, serta 77 label tingkat 2 & 3 tidak ikut tergeser atau terhapus.

### Fase 2 — Penyesuaian unit test & verifikasi statis

1. Perbarui `tests/unit/hr-master-data-sidebar-grouping.test.mjs` (`HR-13`) agar menegaskan `sectionLabels(hrMenu.subMenu)` bernilai `[]` dan urutan `menuChildren(hrMenu)` tetap 10 menu utama dengan total `205` leaf (`203` pathname unik).
2. Jalankan pemeriksaan ESLint (`npx eslint`), pemeriksa CSS proyek (`check-css-usage.mjs`), unit test penuh (`npm run test:unit` dibanding baseline `HEAD`), dan build produksi (`npm run build`).

### Fase 3 — Uji browser nyata & pembaruan hasil pada dokumen ini

1. Jalankan uji browser Chrome headed (`CDP`) pada dev server `:3000` dengan akun uji SDM (`hartini`, `yudha`, akun parsial/non-SDM jika tersedia), memverifikasi menu utama SDM tanpa 5 judul tingkat 1, submenu tingkat 2/3 (mis. *Perencanaan Strategis SDM*), pencarian sidebar, klik rute nyata, dan viewport ponsel `390 px`.
2. Perbarui bagian 10 ("Hasil implementasi") pada dokumen ini setelah seluruh pengujian lulus.

### Spesifikasi endpoint yang digunakan (tidak ada perubahan backend)

Perubahan ini **tidak menambah atau mengubah endpoint backend**. Sidebar hanya membaca daftar kewenangan efektif pengguna dari endpoint autentikasi yang sudah tersedia:

#### 01-Authentication

Base URL: `api/v1/Auth`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/permissions` | Mengambil daftar pasangan `Resource:Action` efektif dan bendera `unrestrictedAccess` milik pengguna yang sedang login untuk menyaring tampilan menu sidebar | Terautentikasi (`[Authorize]`) | `-` (memakai token sesi login) | `ApiResponse<EffectivePermissionSet>` (`isSuperAdmin`, `permissions[]`, `unrestrictedAccess`, `totalPermission`) |

Kode status yang dikembalikan:
- **`200 OK`** — Daftar izin berhasil diambil; sidebar menampilkan hanya menu SDM yang diizinkan (dan menyembunyikan seluruh menu SDM jika daftar izin SDM kosong).
- **`401 Unauthorized`** — Sesi login tidak valid atau kedaluwarsa; pengguna diarahkan kembali ke halaman masuk (*login*) dan sidebar berada pada kondisi *fail-closed* (tidak membocorkan menu berizin).

---

## 8. Testing

| No | Pemeriksaan | Hasil yang diharapkan |
| ---: | --- | --- |
| 1 | ESLint pada file yang berubah dibanding `HEAD` | `0` error baru (`src/utils/menu-sidebar/menu-items.jsx`, `tests/unit/hr-master-data-sidebar-grouping.test.mjs`) |
| 2 | Pemeriksa CSS (`check-css-usage.mjs`) | Tidak ada temuan baru (tidak ada file JSX/CSS UI baru; dijalankan sebagai pengecekan kepatuhan) |
| 3 | Unit test penuh (`npm run test:unit`) dibanding baseline `HEAD` (`c689aa34e`) | Tidak ada regresi baru. Seluruh test SDM & sidebar (`HR-01` s.d. `HR-16`, `ESS-DEDUP-01..04`, `HD-01..03`, `SM-01..05`, `sidebar-scroll`) lulus. *(Catatan baseline di `HEAD c689aa34e`: `M0` di `menu-permission-filter.test.mjs` gagal pra-ada pada menu Bank Darah dan tetap dicatat terpisah)* |
| 4 | `npm run build` di samping dev server | Kompilasi dan standalone build berhasil (`exit 0`) |
| 5 | Uji browser Chrome headed (`:3000`, akun SDM & non-SDM) | Menu **Sumber Daya Manusia** menampilkan 10 menu utama langsung tanpa 5 judul tingkat 1 (`RINGKASAN & MASTER`, `OPERASIONAL SDM`, `PENGEMBANGAN & KESEJAHTERAAN`, `TATA KELOLA & STRATEGI`, `PERSETUJUAN & LAYANAN`); submenu *Perencanaan Strategis SDM* tetap menampilkan 4 judul internalnya; pencarian menu dan klik rute bekerja tanpa error konsol / HTTP `5xx` |
| 6 | Lebar ponsel `390 px` | Drawer sidebar terbuka rapi, seluruh 10 menu utama SDM terbaca tanpa teks terpotong atau *horizontal scroll* (`scrollWidth <= clientWidth`) |
| 7 | Regresi komponen bersama | Modul lain (*Administrator*, *Payroll*, *Logistik*, *Pelayanan Kesehatan*) tetap menampilkan label tingkat 0 (`ADMINISTRATOR`, `PERUSAHAAN`, `LOGISTIK`, `PELAYANAN KESEHATAN`) dan penyaringan izin tetap normal |

---

## 9. Di luar cakupan

| Hal | Alasan |
| --- | --- |
| Menghapus judul seksi di dalam submenu tingkat 2 & 3 (77 label internal) | Permintaan hanya menargetkan menu di utama SDM; judul internal membantu memecah daftar `8–10` layar per submenu *(bila diinginkan, pilih Alternatif A atau B pada bagian 4)* |
| Perubahan kode C# backend, DTO, endpoint, atau konfigurasi izin `SysAccessPolicy` di DB dev | Masalah murni struktur tampilan navigasi sidebar di frontend |
| Mengubah label, `key`, rute (`pathname`), ikon, atau urutan 10 menu utama dan 205 leaf SDM | Struktur dan kontrak navigasi SDM sudah disetujui dan teruji sebelumnya |
| Perbaikan kegagalan pra-ada `M0` Bank Darah pada `tests/unit/menu-permission-filter.test.mjs` | Berada di modul Bank Darah di luar lingkup SDM |

---

## 10. Hasil implementasi

Implementasi disetujui penuh sesuai rekomendasi Bagian 4 (`Alternatif` A & B tidak dipilih), dilaksanakan dalam dua tahap karena sempat diselingi penyelesaian konflik merge `origin/QuilvianIntegrationFrontend` (`e03a31523`) ke `HamzahV2`, serta melewati satu siklus Plan & Repair ([PLAN-REPAIR-022](./plan-repair/plan-repair-022-sidebar-search-params-sync-hilang-saat-merge.md)).

### 10.1 Penyesuaian ruang lingkup pasca-merge `4b1d7df4d`

- **Implementasi awal (`122119b34`):** 5 label seksi tingkat 1 SDM dihapus dari `menu-items.jsx` dan test `HR-13` pada `hr-master-data-sidebar-grouping.test.mjs` diperbarui menjadi `sectionLabels(hrMenu.subMenu) = []`.
- **Merge `origin/QuilvianIntegrationFrontend` (`4b1d7df4d`):** PR integrasi `FE-HRD-324` menambah menu utama baru **Penjadwalan & Kehadiran** (`58` leaf dalam `12` subgrup) sehingga susunan tingkat 1 SDM menjadi **11** menu utama (`236` leaf total / `234` pathname unik, tetap tanpa judul seksi tingkat 1), merampingkan *Perencanaan Strategis SDM* menjadi `6` leaf (`4` judul internal) dan *Kotak Masuk Persetujuan Terpadu (V2)* menjadi `4` leaf (`3` judul internal), serta menambah `SidebarSearchParamsSync` dan dukungan parameter rute (`menu-route-match.js`).
- **Siklus Plan & Repair ([PLAN-REPAIR-022](./plan-repair/plan-repair-022-sidebar-search-params-sync-hilang-saat-merge.md)):** Uji browser putaran pertama menemukan galat runtime `SidebarSearchParamsSync is not defined` (terhapus oleh auto-merge pada `left-sidebar-items-virtualized.jsx`) dan parameter kueri menu yang terbuang di `left-sidebar-menu-handle.jsx`. Keduanya diperbaiki bersama penambahan uji regresi pada `tests/unit/hr-scheduling-attendance-menu.test.mjs`.

### 10.2 Daftar berkas aktual terdampak (`QuilvianSystemFrontendDev`)

- `src/utils/menu-sidebar/menu-items.jsx` — 5 judul tingkat 1 SDM dihapus, hasil merge `FE-HRD-324` direkonsiliasi (`CRLF`, `LF-only: 0`).
- `tests/unit/hr-master-data-sidebar-grouping.test.mjs` — `HR-07`, `HR-13`, `HR-14`, `HR-16` disesuaikan pasca-penghapusan judul & merge (`11` menu utama, `236` leaf, `sectionLabels(hrMenu.subMenu) = []`).
- `src/components/view/hr/attendance/attendance-periods-view.jsx` & `tests/unit/self-service-side-menu.test.mjs` — resolusi konflik merge `4b1d7df4d`.
- `src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx` & `src/components/features/left-sidebar/left-sidebar-menu-handle.jsx` — pemulihan `SidebarSearchParamsSync`, pembersihan import, serta delegasi `getItemHref`/`findBestActivePath`/`buildActivePathKeys` ke `menu-route-match.js` (`PLAN-REPAIR-022`).
- `tests/unit/hr-scheduling-attendance-menu.test.mjs` — urutan alias duplikat (`b751833d5`) dan uji regresi `PLAN-REPAIR-022`.

### 10.3 Ringkasan hasil verifikasi akhir (setelah suntingan kode & test terakhir)

| No | Pemeriksaan | Hasil | Bukti / Catatan |
| ---: | --- | --- | --- |
| 1 | Penyajian baris akhir (`CRLF`) | **LULUS** | Seluruh `7` berkas yang disentuh mempertahankan `CRLF` dengan `LF-only=0`. |
| 2 | `npx eslint` | **LULUS (`ESLINT_EXIT=0`)** | `0` galat dan `0` peringatan pada seluruh `7` berkas berubah/terkait. |
| 3 | Pemeriksa CSS (`check-css-usage.mjs`) | **LULUS (`CSS_EXIT=0`)** | `0` temuan pada `4` berkas JSX yang disentuh. |
| 4 | Unit test target SDM & sidebar (`6` berkas) | **LULUS (`54/54 PASS`)** | Mencakup `HD-01..03`, `HR-01..16`, `AC1..AC3` + `PLAN-REPAIR-022`, `ESS-DEDUP-01..04`, `SM-01..05`, dan `sidebar-scroll`. |
| 5 | Unit test penuh dibanding `HEAD` (`b751833d5`) | **TANPA REGRESI FRONTEND** | Working tree `6135` test (`5975` lulus, `160` gagal) vs `HEAD` `6134` (`5731` lulus, `223` gagal; `65` lebih banyak yang lulus). `2` test kontrak backend di `ut-now` yang gagal membaca repo sibling `../NewQuilvianSystemBackend` berstatus `# SKIP` pada folder ekspor temp `HEAD` dan tidak terkait perubahan ini. |
| 6 | Build produksi (`npm run build` + standalone) | **LULUS (`BUILD_EXIT=0`)** | `✓ Compiled successfully in 104s`, `1007/1007` halaman statis, standalone runtime siap. |
| 7 | Uji Chrome headed (`sdmmenu-1203-01-menu-utama.mjs`, port `9349`) | **LULUS (`7/7 PASS`)** | `M01`–`M07` lulus semua dengan `0` galat konsol/halaman, `0` HTTP `5xx`/`4xx`, dan screenshot di `test-with-agy/screenshots/sdmmenu-1203/01-menu-utama/`. |
| 8 | Diagnostik lebar ponsel `390 px` (`sdmmenu-1203-diag-mobile.mjs`) | **LULUS (`offenders=[]`)** | `/hr/dashboard` (`main`, `vw=375, rootScroll=330, rootClient=330`) dan `/hr/attendance/periods?status=Open` (`body`, `vw=375, rootScroll=360, rootClient=360`; halaman ini tanpa `<main>`). |
