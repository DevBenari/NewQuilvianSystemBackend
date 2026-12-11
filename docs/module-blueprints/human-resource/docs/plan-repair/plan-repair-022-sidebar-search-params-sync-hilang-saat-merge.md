# PLAN-REPAIR-022 — Pemulihan `SidebarSearchParamsSync` dan Pencocokan Parameter Sidebar Pasca-Merge

| Field | Nilai |
| --- | --- |
| Tanggal | 3 Desember 2026 |
| Modul | Sumber Daya Manusia & Infrastruktur Sidebar Navigasi |
| Ditemukan saat | Testing browser Chrome headed untuk `PLANNING_PENGHAPUSAN_JUDUL_SEKSI_MENU_UTAMA_SDM.md` (`sdmmenu-1203-01-menu-utama.mjs`) |
| Planning asal | [PLANNING_PENGHAPUSAN_JUDUL_SEKSI_MENU_UTAMA_SDM.md](../PLANNING_PENGHAPUSAN_JUDUL_SEKSI_MENU_UTAMA_SDM.md) |
| Repository terdampak | QuilvianSystemFrontendDev |
| Status | Selesai, lulus uji ulang 3 Desember 2026 |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Sidebar navigasi gagal me-render di seluruh halaman karena galat runtime `ReferenceError: SidebarSearchParamsSync is not defined` setelah auto-merge commit `4b1d7df4d`. | P0 | Pulihkan definisi fungsi `SidebarSearchParamsSync` di `left-sidebar-items-virtualized.jsx`, hapus import util yang tidak terpakai langsung, dan tambah uji penjaga `PLAN-REPAIR-022`. | ✅ |
| M2 | Tautan menu berparameter kueri (mis. `/hr/attendance/periods?status=Open`) kehilangan parameter saat diklik dan penanda aktif mengabaikan `currentSearch` karena helper di `left-sidebar-menu-handle.jsx` masih memakai versi sebelum merge. | P1 | Arahkan `getItemHref` ke `getMenuLinkHref` dan mutakhirkan `findBestActivePath` serta `buildActivePathKeys` agar menerima `search` serta menilai skor lewat `scoreMenuHref`. | ✅ |

**Ringkasan: 2 dari 2 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — `ReferenceError: SidebarSearchParamsSync is not defined` di `left-sidebar-items-virtualized.jsx`

- **Gejala:** Saat pengujian browser Chrome headed (`M01`–`M07` di `sdmmenu-1203-01-menu-utama.mjs`), kontainer `<nav aria-label="Sidebar navigation">` tidak muncul di `/hr/dashboard`, `/hr/attendance/periods?status=Open`, maupun akun pegawai, dan konsol halaman mencatat galat `SidebarSearchParamsSync is not defined` (`M01`, `M05`, `M06`, `M07` gagal).
- **Bukti:** Keluaran skrip browser `sdmmenu-1203-01-menu-utama.mjs` (`0 PASS, 7 FAIL`, `SidebarSearchParamsSync is not defined`), screenshot di `QuilvianSystemFrontendDev/test-with-agy/screenshots/sdmmenu-1203/01-menu-utama/M01.png`, serta `npx eslint` (`572:10 error 'SidebarSearchParamsSync' is not defined react/jsx-no-undef`).
- **Penyebab:** Pada commit `4b1d7df4d` (`Merge remote-tracking branch 'origin/QuilvianIntegrationFrontend' into HamzahV2`), cabang `HamzahV2` sebelumnya sudah memindahkan helper sidebar ke `left-sidebar-menu-handle.jsx`, sedangkan `origin/QuilvianIntegrationFrontend` (`e03a31523`) menambahkan `SidebarSearchParamsSync` di dalam blok helper lama di `src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx`. Auto-merge mempertahankan pemanggilan `<SidebarSearchParamsSync onChange={setCurrentSearch} />` (`left-sidebar-items-virtualized.jsx:572`), `currentSearch` (`:122`), `useSearchParams` (`:4`), dan `Suspense` (`:7`), tetapi menghapus definisi fungsi `SidebarSearchParamsSync`; baru muncul dari proses merge pada sesi ini.
- **Contoh di rumah sakit:** Begitu petugas SDM atau pegawai membuka dasbor setelah login, seluruh menu navigasi di sisi kiri hilang sehingga tidak ada modul rumah sakit (SDM, pelayanan, maupun layanan mandiri) yang bisa diakses.
- **Perbaikan:** Menambahkan kembali definisi fungsi `SidebarSearchParamsSync({ onChange })` tepat sebelum `VirtualizedSideBarItems` dan menghapus import `getMenuLinkHref, scoreMenuHref` yang tidak dipakai langsung di berkas tersebut (`left-sidebar-items-virtualized.jsx:24`), karena pemakaiannya dipusatkan ke `left-sidebar-menu-handle.jsx`. Alternatif: mengembalikan seluruh helper ke `left-sidebar-items-virtualized.jsx` — ditolak karena akan merusak pemisahan uji unit yang sudah mengimpor `./left-sidebar-menu-handle`.
- **Berkas:** `QuilvianSystemFrontendDev/src/components/features/left-sidebar/left-sidebar-items-virtualized.jsx` — pulihkan fungsi `SidebarSearchParamsSync` dan rapikan import.

### M2 — Parameter alamat (`?status=Open`, dll.) terbuang di `left-sidebar-menu-handle.jsx`

- **Gejala:** Ketika `buildActivePathKeys(filteredMenuItems, pathname, currentSearch)` dipanggil di `left-sidebar-items-virtualized.jsx:186` dan `getItemHref(item)` membangun atribut `href` tautan sidebar (`:431`), parameter kueri menu SDM baru (seperti `/hr/attendance/periods?status=Open`) hilang sehingga klik menu tidak membawa filter kueri dan penanda menu aktif tidak membedakan entri berparameter berbeda.
- **Bukti:** Inspeksi sumber `src/components/features/left-sidebar/left-sidebar-menu-handle.jsx:313-406` menunjukkan `getItemHref` masih memanggil `normalizeRoutePath(href)` yang memotong query string (`split("?")[0]`), dan `findBestActivePath`/`buildActivePathKeys` belum menerima parameter `search` maupun memanggil `scoreMenuHref` dari `src/utils/menu-sidebar/menu-route-match.js:30-72`.
- **Penyebab:** Pekerjaan `FE-HRD-324` (`e03a31523`) memperbarui helper salinan lama di `left-sidebar-items-virtualized.jsx`, sedangkan `HamzahV2` menggunakan helper hasil ekstraksi di `src/components/features/left-sidebar/left-sidebar-menu-handle.jsx:313-406`; baru muncul dari penggabungan kedua cabang pada sesi ini.
- **Contoh di rumah sakit:** Admin presensi yang mengklik menu **Periode Belum Ditutup** (`/hr/attendance/periods?status=Open`) malah diarahkan ke daftar periode tanpa penyaring status terbuka dan sorotan sidebar tidak tepat.
- **Perbaikan:** Impor `getMenuLinkHref` dan `scoreMenuHref` dari `../../../utils/menu-sidebar/menu-route-match.js` ke `left-sidebar-menu-handle.jsx` (memakai jalur relatif berekstensi `.js` agar dapat dimuat langsung oleh Node ESM maupun bundler Next.js), delegasikan `getItemHref` ke `getMenuLinkHref`, dan perbarui `findBestActivePath(items, pathname, search = "", level = 0, parentPath = [])` serta `buildActivePathKeys(items, pathname, search = "")` untuk memakai `scoreMenuHref`, lalu tambahkan kasus uji regresi `PLAN-REPAIR-022` pada `hr-scheduling-attendance-menu.test.mjs`. Alternatif: menduplikasi `findBestActivePath` di `left-sidebar-items-virtualized.jsx` — ditolak karena akan menimbulkan dua implementasi logika pencocokan rute yang menyimpang.
- **Berkas:**
  - `QuilvianSystemFrontendDev/src/components/features/left-sidebar/left-sidebar-menu-handle.jsx` — delegasi `getItemHref` dan dukungan parameter `search` di `findBestActivePath`/`buildActivePathKeys`.
  - `QuilvianSystemFrontendDev/tests/unit/hr-scheduling-attendance-menu.test.mjs` — uji regresi `PLAN-REPAIR-022` untuk tautan berparameter dan definisi `SidebarSearchParamsSync`.

---

## 3. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Kasus browser Chrome headed yang tadi gagal (`M01`–`M07`) | Semua 7 kasus `PASS` tanpa galat halaman/konsol | **PASS (`7/7` kasus `PASS`, `0` FAIL)** — 0 galat konsol/halaman, 0 HTTP `5xx`/`4xx`, tanpa kebocoran `axios`; `M05` mengonfirmasi hanya tautan `Penguncian Periode` (`/hr/attendance/periods?status=Open`) yang aktif |
| 2 | Kasus mobile 390 px (`sdmmenu-1203-diag-mobile.mjs`) & tautan berparameter `/hr/attendance/periods?status=Open` | Drawer rapi tanpa scroll horizontal dan sorotan parameter aktif tepat | **PASS** — `M07` (`docScroll=375 <= docClient=375`, `asideScroll=259 === asideClient=259`), `/hr/dashboard` (`vw=375, rootScroll=330, rootClient=330, offenders=[]`), dan `/hr/attendance/periods?status=Open` dengan pemilih `body` (`vw=375, rootScroll=360, rootClient=360, offenders=[]`; halaman ini tidak memakai tag `<main>`) |
| 3 | ESLint + pemeriksa CSS untuk berkas berubah | 0 galat, tanpa peringatan/temuan CSS baru | **PASS** — `npx eslint` (`ESLINT_EXIT=0`: 0 galat/peringatan pada seluruh 7 berkas diperiksa) dan `check-css-usage.mjs` (`CSS_EXIT=0`: `0` temuan pada 4 berkas JSX) |
| 4 | Unit test penuh dibanding `HEAD` | Tidak ada regresi dibanding baseline | **PASS (tanpa regresi frontend/sidebar)** — `54/54` lulus pada 6 berkas target (`hr-master-data-sidebar-grouping`, `hr-scheduling-attendance-menu`, `self-service-side-menu`, `self-service-menu-dedup`, `home-dashboard-access`, `sidebar-scroll`). Uji penuh vs `HEAD b751833d5`: working tree `6135` (`5975` lulus, `160` gagal) vs `HEAD` `6134` (`5731` lulus, `223` gagal; `65` test lebih banyak yang lulus di working tree; 2 kegagalan backend sibling di `ut-now` terlewat `# SKIP` di salinan temp `HEAD` dan tidak terkait sidebar) |
| 5 | `npm run build` di samping dev server `:3000` | `exit 0` | **PASS** (`BUILD_EXIT=0`, `✓ Compiled successfully in 104s`, `1007/1007` halaman statis, `[prepare-standalone] Standalone runtime siap dijalankan.`) |
