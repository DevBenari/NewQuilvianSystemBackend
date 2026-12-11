# Laporan Perubahan Frontend — `FE-HRD-322`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-322` |
| Judul | Realisasi Jadwal (rencana saat terbit vs kondisi akhir) (`POST-MVP`) |
| Slice | `A52` / `POST-MVP` · `EPIC HRD-110` (tampilan tambahan) |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 31 (A52), kartu `FE-HRD-322` |
| Trace | `HRD-DEC-195` butir 5 (PRD FR-04.04); desain `03` 31.1 dan 36.2 (M04 Realisasi Jadwal, M11 Verifikasi Jadwal Aktual) |
| Contract version | `v26` §32 — `GET roster-periods` (penyaring `status`), `GET roster-periods/{id}`, `GET roster-periods/{id}/revisions` (paginasi, maksimal 100 per halaman); tanpa perubahan kontrak |
| Dependency | `FE-HRD-306` ✅, `BE-HRD-340` ✅ |
| Klasifikasi | `SMALL` — satu layar baca, dua entri menu, utilitas murni + uji |
| Task mode | `FRONTEND` (instruksi pengguna 2 Desember 2026: "lanjutkan" sesudah `FE-HRD-320`) |
| Lingkungan uji | Backend lokal `https://localhost:7184` (devYoga; proses milik sesi lain, origin `http://localhost:3000`); frontend dev `http://localhost:3000`; login sungguhan superadmin (peran Admin HRD); Playwright Chromium |
| Model | Claude Opus 5.5 |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — acceptance criteria kartu terpenuhi di browser dengan data asli; tidak ada data yang ditulis |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Layar `/hr/scheduling/realization` | Belum ada; entri M04 "Realisasi Jadwal" dan M11 "Verifikasi Jadwal Aktual" disembunyikan (56 dari 58 entri tampil) |
| Data yang tersedia | Detail periode memuat shift **aktif** saja (shift yang dihapus `IsActive = false`); Riwayat Revisi mengisi sisi "sebelum" dan "sesudah" untuk Ganti Petugas, Koreksi Mundur, dan Hapus Shift; Tambah Shift hanya sisi "sesudah". Ganti Petugas mencatat petugas tepat sebelum perubahan itu (Budi → Tono → Andi = dua baris) |
| Data devYoga | `ROST-202611-0002` (ICU Feb–Agt 2027, terbit v1) punya 12 revisi: Ganti Petugas berantai, Tambah lalu Hapus Shift; `UJI-A52-417` tanpa revisi |
| Celah kontrak | Tidak ada. Rencana saat terbit disusun dari data yang sudah ada, tanpa endpoint baru |

## 2. Cara rencana awal dan kondisi akhir disusun

| Shift | Rencana saat terbit | Kondisi akhir |
| --- | --- | --- |
| Punya Riwayat Revisi | Sisi "sebelum" pada revisi **pertama** shift itu; bila revisi pertama Tambah Shift → bukan bagian rencana | Sisi "sesudah" pada revisi **terakhir**; bila Hapus Shift → tidak ada |
| Tanpa revisi | Shift aktif sekarang | Sama dengan rencana |

Satu baris per tanggal. Tanggal yang punya revisi berlabel **Berubah** (termasuk tambah lalu hapus, yang ditandai "Kembali sama dengan rencana"); entri shift yang berbeda ditebalkan di kedua kolom. Tukar dinas dan ubah jadwal yang diajukan pegawai sendiri tidak menulis Riwayat Revisi (`HRD-DEC-195` butir 4), sehingga tidak tampil sebagai perubahan.

## 3. Proses bisnis dari sisi pengguna

| Langkah | Yang terjadi di layar |
| --- | --- |
| Penjadwalan & Kehadiran → Realisasi & Perubahan Jadwal → **Realisasi Jadwal** | Pilihan roster hanya yang Terbit atau Ditutup; sebelum dipilih: "Pilih roster yang sudah terbit untuk menampilkan realisasinya." |
| Pilih roster | Ringkasan (roster, status · versi, waktu terbit, tanggal ber-shift, tanggal berubah, jumlah perubahan) dan tabel Tanggal · Rencana Saat Terbit · Kondisi Akhir · Perubahan (contoh "Ganti Petugas ×2") |
| Tampilan "Hanya tanggal yang berubah" | Alamat menjadi `?periodId=…&changed=true`; judul "Verifikasi Jadwal Aktual" dengan petunjuk memeriksa perubahan sebelum periode presensi ditutup |
| Verifikasi & Tutup Periode → **Verifikasi Jadwal Aktual** | Membuka layar yang sama dengan `?changed=true`; satu penanda menu aktif |
| Tombol Riwayat Revisi / Buka Kisi Roster | Menuju Riwayat Revisi periode itu / kisi roster (perubahan dilakukan dari kisi; layar ini hanya membaca) |

## 4. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/scheduling/schedule-realization-utils.js` (baru) | `buildRealizationRows`, `flattenCurrentShifts` (shift baris pengganti-saja tidak ganda), `filterRealizationRows`, `summarizeRealization`, `formatRealizationEntry`, `formatRealizationChanges`, `fetchAllRevisions` (seluruh halaman, batas aman 50 halaman), `isRealizationPeriod`, `readRealizationParams`/`buildRealizationPath` (`periodId`, `changed=true`) |
| `src/components/view/hr/scheduling/schedule-realization-view.jsx` (baru) + `src/app/hr/scheduling/realization/page.jsx` (baru) | Layar Realisasi Jadwal / Verifikasi Jadwal Aktual; gerbang `RosterPeriod : Read`; galat (mis. 403 di luar cakupan unit) tidak ditampilkan sebagai "tidak ada perubahan" |
| `src/lib/constants/hr/scheduling/scheduling-constants.js` | `SCHEDULING_ROUTES.realization` |
| `src/utils/menu-sidebar/menu-items.jsx` | Entri M04 "Realisasi Jadwal" dan M11 "Verifikasi Jadwal Aktual" (`RosterPeriod : Read`) — seluruh 58 entri 36.2 kini tampil |
| `tests/unit/hr-schedule-realization-utils.test.mjs` (baru) | 7 uji |
| `tests/unit/hr-scheduling-attendance-menu.test.mjs`, `hr-master-data-sidebar-grouping.test.mjs`, `tests/e2e/hr-scheduling-attendance-menu*.spec.mjs` | 58 entri tampil, tidak ada entri tertunda (uji "entri tertunda" diganti "tidak ada yang tertunda dan semua rute ada"); total entri SDM 238, pathname unik 236 |

Base component: `Hero`, `DataFilter`, `FilterSelect`, `DataTable`, `StatusBadge`, `InformationAlert`, `HrInfoGrid`, `BaseButton`; hook `useHrRemoteData`, `useHrMenuParamChange`, `useStrictPermissions`.

## 5. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Uji unit `hr-schedule-realization-utils` | 7/7 | `PASS` |
| Kontrol negatif (4 mutasi: rencana dari revisi terakhir, Tambah Shift masuk rencana, tampilan berubah diabaikan, hanya halaman revisi pertama) | 4/4 tertangkap; berkas dipulihkan, 7/7 | `PASS` |
| Uji menu terkait | `hr-scheduling-attendance-menu` + `hr-master-data-sidebar-grouping` + util: 32/32 | `PASS` |
| Suite unit penuh | 159 gagal dari 6.090 — daftar identik dengan run `FE-HRD-320` (nol kegagalan baru) | `PASS` |
| ESLint berkas yang disentuh | 0 galat, 0 peringatan | `PASS` |
| `npm run build` | Lulus (dev FE sendiri dimatikan lebih dulu); rute `/hr/scheduling/realization` terbentuk | `PASS` |
| E2E menu | `hr-scheduling-attendance-menu.spec.mjs` 4/4; `hr-scheduling-attendance-menu-reach.spec.mjs` 2/2 (58 entri diklik dari sidebar; ponsel setiap alamat) | `PASS` |
| Browser — pilihan roster | 7 roster Terbit (tanpa Draf) | `PASS` |
| Browser — `ROST-202611-0002` semua tanggal | 13 tanggal ber-shift, 8 berubah, 12 perubahan. 14 Feb: rencana Bagas → akhir Arif ("Ganti Petugas ×2"; Raka sebagai petugas antara tidak tampil); 16, 17, 22, 24 Feb dan 15 Mar sesuai DB; 20 dan 21 Feb "Tidak ada shift" di kedua kolom, "Tambah Shift, Hapus Shift — Kembali sama dengan rencana"; 26–27 Feb, 5 Mar, 10 Apr (2 shift), 3 Agu "Sesuai rencana" | `PASS` (AC kartu) |
| Browser — entri tebal | Tepat 12 entri tebal (6 shift berubah × rencana + akhir) | `PASS` |
| Browser — hanya tanggal berubah | 8 baris; alamat `changed=true`; judul dan petunjuk Verifikasi Jadwal Aktual | `PASS` |
| Browser — menu M11 dari sidebar | `/hr/scheduling/realization?changed=true`, satu penanda aktif "Verifikasi Jadwal Aktual" | `PASS` |
| Browser — roster tanpa revisi (`UJI-A52-417`) | Tampilan berubah: "Tidak ada tanggal yang berubah sejak roster terbit."; semua tanggal: 6 tanggal "Sesuai rencana" | `PASS` |
| Browser — alamat langsung `?periodId=…&changed=true` | Keadaan terbaca dari alamat | `PASS` |
| Permintaan tulis selama uji | 0 | `PASS` |
| Ponsel 390 × 844 | Lebar 375 px, 13 baris | `PASS` |

## 6. Data uji

Tidak ada data yang dibuat atau diubah; uji hanya membaca roster yang sudah ada.

## 7. Temuan

| ID | Temuan | Tindak lanjut |
| --- | --- | --- |
| F1 | Tukar dinas/ubah jadwal yang disetujui lewat pengajuan pegawai tidak menulis Riwayat Revisi, sehingga tidak tampil sebagai perubahan di Realisasi Jadwal | Sesuai `HRD-DEC-195` butir 4; bila pemilik proses ingin realisasi memuatnya, perlu keputusan dan penulisan revisi di backend (pass blueprint) |
| F2 | Pada pengujian pertama pilihan roster kosong karena pemuat mengembalikan nilai jadi sementara hook membaca `body.data`; diperbaiki dengan `select` identitas sebelum laporan ini | Tertutup |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Git | Tidak ada stage, commit, push, pull, merge, rebase, atau deploy. Berkas seperti bagian 4 |
| Lingkungan | Server backend 7184 milik sesi lain tidak dihentikan; frontend dev di port 3000 |
| Lanjutan | `FE-HRD-323` (verifikasi gabungan layar `FE-HRD-317` s.d. `FE-HRD-322`) |
