# Laporan Perubahan Frontend — `FE-AST-022`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-AST-022` |
| Judul | Harga perolehan, nilai buku, laporan nilai |
| Gelombang | 2 — sub-modul `nilai` |
| Roadmap | `nilai/roadmap/frontend-roadmap.md` — kartu `FE-AST-022` |
| Trace | `CAP-09.1`, `09.2`, `11.6`; `AST-DEC-025`; `SCR-AST-NLI-01`, `02`, `07` (`nilai/03-frontend-architecture.md`); tautan dari `SCR-AST-REG-17` |
| Contract version | `AST-NLI-1.0.0` API 2.5 dan 2.10; layar mengikuti **source** `BE-AST-031` termasuk deltanya — lihat bagian 3.4 |
| Wewenang UI | `DEV_DISCRETION` di dalam skema `SCR-AST-NLI-01`, `02`, `07`; letak menu dan isi Harga Perolehan diputuskan Rizki 17 Des (3.5) |
| Dependency | `FE-AST-011` ✅, `BE-AST-031` ✅ (diuji bersama task ini) |
| Klasifikasi | `STANDARD` — 4 rute, 4 view, 4 hook, 7 panggilan API, 3 butir menu, tautan dari 2 layar lama |
| Task mode | `FRONTEND` — perintah Rizki 2026-12-17 |
| Target tulis | `QuilvianSystemFrontendDev/src` (aset `valuation/*`, `reports/valuation`, Detail Aset, layanan aset, `menu-items.jsx`); laporan ini dan baris status roadmap/traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `b60d6bb75` (branch `RizkiV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `daa15ac7` (branch `rizkiG`) + source `BE-AST-031` yang belum di-commit |
| Tanggal | 17 Desember 2026 |
| Status | ✅ SELESAI 17 Desember 2026 — ketiga kriteria terpetakan ke source dan teruji di layar: Playwright **32/32** (server `next dev` Rizki), ekspor dari layar sama sel per sel dengan tampilan, ESLint 20 berkas 0/0. Build Rizki `BUILD_ID` 09:48:51 memuat kode akhir (suntingan terakhir 09:32:02); manifest memuat keempat rute |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Backend | `BE-AST-031` dikode di sesi yang sama. DB dev: November 2026 sudah diproses (35 aset), Desember belum; `AST-NLI-000001..5` dari `FE-AST-021` sudah mengubah tiga buku (PB `MBL-037`, KH `ALKMED-010`, PN `MBL-038`) |
| Frontend | Grup "Nilai Aset & Rekonsiliasi" berisi Riwayat Perubahan Nilai, Data Penyusutan, Parameter Nilai. Entri buku nilai hanya tampil di rincian pengajuan (`FE-AST-021` delta 3); Detail Aset belum menautkan ke nilai buku |
| Working tree | Enam berkas `journal-approval-rule` (Akuntansi) berubah, bukan oleh agent; tidak disentuh dan tidak termasuk task ini |

---

## 2. Proses bisnis dari sisi pengguna

Pengguna: pemegang `AssetBook : Read`, biasanya staf dan Kepala Akuntansi. Tanpa hak itu, ketiga menu tersembunyi dan
rutenya menampilkan "Ups! Akses Ditolak".

1. **Manajemen Aset → Nilai Aset & Rekonsiliasi** kini diawali **Harga Perolehan** dan **Nilai Buku**, sebelum "Riwayat Perubahan Nilai". **Laporan Manajemen Aset** mendapat butir **Nilai Aset** sesudah "Kondisi Aset".
2. **Nilai Buku** (`SCR-AST-NLI-02`):
   - **Kartu:** Aset Dikapitalisasi, Biaya Tercatat, Penyusutan {periode}, Akumulasi Penyusutan, Akumulasi Penurunan Nilai, Nilai Buku.
   - **Saringan** ("Daftar Nilai Buku s.d. Desember 2026"): periode (bulan berjalan sampai entri pertama), kelompok, unit, Semua aset / Dikapitalisasi / Tidak dikapitalisasi, cari nomor inventaris atau nama, jumlah baris, atur ulang.
   - **Kolom:** Aset, Kelompok, Unit Akhir Periode, Biaya Tercatat, Penyusutan {periode}, Akumulasi Penyusutan, Akumulasi Penurunan Nilai, Nilai Buku, Status Buku.
3. Bila periode terpilih belum diproses, peringatan kuning muncul: "Penyusutan Desember 2026 belum diproses, sehingga nilai buku belum termasuk penyusutan Desember 2026. Periode terakhir yang sudah diproses: November 2026."
4. Klik dua kali pada baris, atau menu baris "Lihat rincian nilai buku", membuka **Nilai Buku AST-ALKMED-000010**. Halaman ini berisi:
   - data aset (kelompok, kategori, unit dan lokasi sekarang, cara perolehan, tanggal, dikapitalisasi, disusutkan, pengajuan terbuka) dan status buku;
   - **Nilai Buku Terkini** (14 baris): harga perolehan awal, koreksi harga, perbaikan besar, biaya tercatat, residu, kedua akumulasi, nilai buku, umur ("estimasi diubah" bila berestimasi sendiri), sudah disusutkan, sisa umur, mulai dan terakhir disusutkan, jumlah entri;
   - **Entri Buku Nilai** bersaringan jenis.

   Tombolnya Kembali, Lihat Aset, dan Lihat Pengajuan Terbuka (bila ada dan pengguna berhak).
5. **Harga Perolehan** (`SCR-AST-NLI-01`) memakai saringan yang sama.
   - **Kartu:** Jumlah Aset, Harga Perolehan Awal, Koreksi Harga, Perbaikan Besar, Biaya Tercatat.
   - **Kolom:** Cara Perolehan · tanggal, Dikapitalisasi, Harga Perolehan Awal, Koreksi Harga, Perbaikan Besar, Biaya Tercatat, ditampilkan berdampingan (keputusan Rizki).
   - **Catatan biru:** aset tidak dikapitalisasi tetap tampil dengan harga awalnya, tetapi biaya tercatatnya Rp 0.
6. **Laporan Nilai Aset** (`SCR-AST-NLI-07`) memuat kartu seperti Nilai Buku dan tabel 12 kolom yang sama persis dengan Excel, diurutkan per kelompok lalu unit. **Ekspor Excel** mengunduh periode dan saringan yang sedang dipakai, lalu menampilkan toast "Ekspor Berhasil — Laporan Nilai Aset tersimpan sebagai laporan-nilai-aset-2026-11-20261217-0936.xlsx."
7. Dari **rincian perubahan nilai** (`FE-AST-021`) dan dari **Detail Aset** (`SCR-AST-REG-17`), tombol **Lihat Nilai Buku** membuka rincian nilai buku aset itu. Di Detail Aset, tombol ini hanya tampil bila bagian Nilai tampil (hak `ViewAmount`, aset berbuku) dan pengguna memegang `AssetBook : Read`.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Periode belum diproses | Peringatan kuning; kolom penyusutan periode Rp 0 |
| Saringan tanpa hasil | "Belum ada aset berbuku nilai pada periode dan saringan ini." + "Coba pilih periode lain atau atur ulang saringan." |
| Gagal memuat daftar | Pesan backend merah dengan tombol Coba lagi; gagal memuat metadata → peringatan kuning |
| Ekspor gagal | Toast gagal dengan pesan backend (termasuk batas 10.000 baris) |
| Tanpa `AssetBook : Read` | Menu tersembunyi; rute → "Ups! Akses Ditolak — Anda tidak memiliki akses ke buku nilai aset."; tombol Lihat Nilai Buku tidak tampil |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`nilai/03-frontend-architecture.md`, `02-module-map.md` (letak menu dan hak laporan), `register/03-frontend-architecture.md`
(`SCR-AST-REG-17`), `nilai/roadmap/frontend-roadmap.md`, source `BE-AST-031` (controller, DTO, kode galat), layar
`FE-AST-020`/`021` (`valuation/*`), layanan ekspor laporan aset `FE-AST-018` (`asset-report-service.js`), dan base
component di `src/components/features/base-features/`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/asset-management/valuation/acquisition-costs/page.jsx` | Baru — rute Harga Perolehan |
| `src/app/corporate/asset-management/valuation/book-values/page.jsx` | Baru — rute Nilai Buku |
| `src/app/corporate/asset-management/valuation/book-values/[slug]/page.jsx` | Baru — rincian; token privat `asset-book`, fallback UUID |
| `src/app/corporate/asset-management/reports/valuation/page.jsx` | Baru — rute Laporan Nilai Aset |
| `src/components/view/corporate/asset-management/valuation/asset-book-list-view.jsx` | Baru — satu view untuk ketiga layar daftar (varian) |
| `src/components/view/corporate/asset-management/valuation/asset-book-table-columns.jsx` | Baru — kolom harga perolehan, nilai buku, laporan (12 kolom = ekspor) |
| `src/components/view/corporate/asset-management/valuation/asset-book-detail-view.jsx` | Baru — rincian nilai buku |
| `src/components/view/corporate/asset-management/valuation/asset-value-entry-section.jsx` | Baru — tabel entri buku nilai, **dipindah apa adanya** dari rincian perubahan nilai `FE-AST-021` agar dipakai dua layar |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-book-{list,detail,route}.jsx` | Baru — daftar per varian (metadata, ringkasan, saringan, ekspor), rincian, navigasi token |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-value-entries.jsx` | Baru — logika entri buku nilai, dipindah dari `use-asset-value-change-detail.jsx` |
| `src/lib/constants/corporate/asset-management/valuation/asset-book-constants.jsx` | Baru — rute, saringan bawaan, tiga varian (judul, kartu, kolom, catatan) |
| `src/lib/services/corporate/asset-management/asset-valuation-service.js` | + 7 panggilan (metadata, ringkasan, nilai buku, harga perolehan, rincian, laporan, ekspor) |
| `src/lib/services/corporate/asset-management/asset-report-service.js` | `fileNameFrom` diekspor untuk dipakai ekspor laporan nilai |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-value-change-detail.jsx` | Entri buku nilai memakai `useAssetValueEntries`; + `openBook` |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-detail-view.jsx` | Tabel entri diganti `AssetValueEntrySection`; + tombol "Lihat Nilai Buku" |
| `src/lib/hooks/corporate/asset-management/register/use-asset-detail.jsx` | + `canOpenBook` (`ViewAmount`, buku ada, `AssetBook : Read`), `openBook` |
| `src/components/view/corporate/asset-management/register/asset-detail-view.jsx` | + tombol "Lihat Nilai Buku" |
| `src/utils/menu-sidebar/menu-items.jsx` | + "Harga Perolehan", "Nilai Buku" di awal grup nilai; + "Nilai Aset" di grup laporan sebelum riwayat. Berkas ber-CRLF dipertahankan (0 LF tanpa CR) |

Tanpa CSS baru, tanpa `globals.css`, nol baris komentar. ESLint 20 berkas (`--max-warnings=0`) 0 error, 0 warning.

### 3.3 Keputusan komponen (UI GATE)

| No | Elemen | Base component | Status |
| ---: | --- | --- | --- |
| 1 | Kepala halaman ketiga layar | `Hero` | `REUSE` |
| 2 | Kartu jumlah | `SummaryGrid` `layout="stacked"` `minWidth={200}` | `REUSE` |
| 3 | Saringan periode, kelompok, unit, kapitalisasi, cari, jumlah baris, atur ulang | `DataFilter` + `FilterSelect` (`searchable` untuk kelompok dan unit) | `REUSE` |
| 4 | Tombol Ekspor Excel + unduhan | `BaseButton` di aksi `DataFilter` + `saveAssetFile` | `REUSE` |
| 5 | Peringatan periode belum diproses, catatan harga perolehan, galat + Coba lagi | `InformationAlert` | `REUSE` |
| 6 | Tabel + paginasi | `DataTable` + `Pagination` | `REUSE` |
| 7 | Status buku | `StatusBadge` | `REUSE` |
| 8 | Aksi baris | `RowActionMenu` | `REUSE` |
| 9 | Rincian nilai buku | `BaseDetailView` + `BaseDetailSection` + `BaseDetailCard` | `REUSE` |
| 10 | Entri buku nilai di rincian nilai buku dan rincian pengajuan | `AssetValueEntrySection` = `DataFilter` + `FilterSelect` + `DataTable` sebagai children `BaseDetailView` | `COMPOSE` — pola K2 `FE-AST-020` yang sudah diputuskan Rizki, dipindah ke satu komponen tanpa perubahan |
| 11 | Tombol Lihat Nilai Buku di rincian pengajuan dan Detail Aset | `BaseButton` di aksi `BaseDetailView` | `REUSE` |
| 12 | Toast ekspor | `ToastStack` | `REUSE` |
| 13 | Akses ditolak | `AccessDeniedGate` | `REUSE` |
| 14 | Butir menu | `menu-items.jsx` + `requiredPermission` | `REUSE` |

`UI GATE: 14 elemen — REUSE 13, EXTEND 0, COMPOSE 1 (pola lama), WRAP 0, NEW 0`

Tidak ada keputusan komponen baru yang perlu ditanyakan. Dua temuan pemeriksaan PNG diperbaiki tanpa mengubah base
component (3.6).

### 3.4 Delta terhadap kontrak dan skema

| No | Delta | Alasan |
| ---: | --- | --- |
| 1 | Hak menu ketiga butir `AssetBook : Read`, bukan `AssetReport : Read` + resource sumber (`02-module-map.md`) | Backend `BE-AST-031` hanya menegakkan `AssetBook : Read`; menu mengikuti hak yang benar-benar diperiksa |
| 2 | Satu view berparameter varian untuk `NLI-01`, `02`, `07` | Ketiganya berbagi saringan, ringkasan, dan sumber data; beda di kolom, kartu, dan ekspor |
| 3 | Rincian `NLI-02` = keadaan buku terkini, bukan s.d. periode | Mengikuti `GET books/{assetId}` (delta `BE-AST-031`); keterangan di halaman menyebutnya |
| 4 | Ekspor hanya di Laporan Nilai Aset | Kriteria 2 dan menu 11.6; layar 9.1/9.2 tidak meminta ekspor |
| 5 | Nama berkas ekspor dari layar memakai pola cadangan `laporan-nilai-aset-{periode}-{yyyyMMdd-HHmm}` WIB | CORS platform tidak mengekspos `Content-Disposition` (temuan di `BE-AST-031.md` bagian 5); polanya disamakan dengan nama dari server. Isi berkas sama |
| 6 | Pilihan urutan di metadata belum diberi pemilih di layar | Urutan bawaan sudah sesuai kebutuhan (nomor inventaris; laporan per kelompok lalu unit) |
| 7 | Tautan dari `SCR-AST-REG-17` berupa tombol aksi kepala halaman, tampil bersama bagian Nilai | Pola tombol aksi Detail Aset; tidak menambah komposisi di dalam bagian Nilai |
| 8 | Saringan jenis entri mengirim nama enum (`entryType=KoreksiHargaPerolehan`) | Bawaan `FE-AST-021` (`getAssetEnumOptions`); backend menerima, tidak diubah |

### 3.5 Keputusan Rizki 17 Des 2026

| Pertanyaan | Pilihan |
| --- | --- |
| Koreksi harga vs harga perolehan | "Tampilkan berdampingan" — harga perolehan awal, koreksi harga, perbaikan besar, biaya tercatat sebagai kolom dan kartu terpisah |
| Letak menu laporan | "Ikuti peta modul" — Harga Perolehan dan Nilai Buku di "Nilai Aset & Rekonsiliasi", Nilai Aset di "Laporan Manajemen Aset" |

### 3.6 Perbaikan sesudah pemeriksaan PNG

| Temuan | Perbaikan | Bukti |
| --- | --- | --- |
| Saringan unit menampilkan kode "ORG-RSMMC-00005 · …" di tombolnya (PNG `03`, `09`) | Pilihan unit memakai nama saja; kode tetap ikut pencarian | `NLI-02 LABEL-PEMICU-SARINGAN` PASS: "Instalasi Gawat Darurat", tanpa "ORG-" |
| Label periode terpotong "Desember 2026 · bel…" (PNG `01`, `06`, `08`) | Akhiran "· belum diproses" dibuang; peringatan kuning sudah menjelaskan periode yang belum diproses | Asersi yang sama: "November 2026" tidak terpotong; PNG `01`, `08` |

Nama unit yang panjang tetap dipotong titik-tiga pada lebar 1600 px dengan enam saringan sebaris. Itu perilaku bawaan
`FilterSelect`, dan daftar pilihannya menampilkan nama lengkap. Tidak diubah.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks muat per varian di tabel; "Mengambil entri buku nilai..." di rincian |
| Kosong | "Belum ada aset berbuku nilai pada periode dan saringan ini." / "Belum ada entri buku nilai pada saringan ini." |
| Gagal | Pesan backend pada `InformationAlert` (Coba lagi) atau toast ekspor |
| Periode belum diproses | Peringatan kuning beserta periode terakhir yang diproses |
| Tanpa hak akses | "Ups! Akses Ditolak — Anda tidak memiliki akses ke buku nilai aset." |
| Sedang mengekspor | Tombol Ekspor Excel memuat dan nonaktif |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Asset Management / Valuation / Asset Book

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/books/filters/metadata` | Pilihan periode, kelompok, unit | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/books/summary` | Kartu jumlah dan peringatan periode | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/books` | Daftar Nilai Buku | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/books/acquisition-costs` | Daftar Harga Perolehan | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/books/{assetId}` | Rincian nilai buku | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/books/{assetId}/entries` | Entri buku nilai (sudah ada sejak `FE-AST-021`) | `AssetBook : Read` |

#### Corporate / Asset Management / Valuation / Report

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/reports/valuation` | Tabel Laporan Nilai Aset | `AssetBook : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/reports/valuation/export` | Ekspor Excel | `AssetBook : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| ESLint 20 berkas task (sesudah perbaikan 3.6) | 0 error, 0 warning | `PASS` | Keluaran perintah |
| Playwright `uji-fe-022.mjs` putaran akhir 09:35:02–09:37:01 WIB (server `next dev` Rizki, backend DLL 09:13:41) | 32/32 | `PASS` | `test-with-agy/asset-management/fe-ast-022-20261217/hasil-uji.jsonl`, `jaringan-api.json`, PNG `01`–`17` + `12a`, `ekspor-layar-*.xlsx` |
| `npm run build` (Rizki) | Berhasil `BUILD_ID` 2026-12-17 09:48:51; `app-path-routes-manifest.json` memuat `/valuation/acquisition-costs`, `/valuation/book-values`, `/valuation/book-values/[slug]`, `/reports/valuation`; chunk `0ij8h5wvc5rfk.js` (09:48:41) memuat perbaikan 3.6 (pilihan unit tanpa kode, tanpa akhiran "· belum diproses"). Sumber terakhir berubah 09:32:02 | `PASS` | `.next/BUILD_ID`, manifest, chunk |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kebijakan tanpa unit test | `NOT RUN` | — |

Semua PNG dan JSON diperiksa sendiri. `jaringan-api.json` putaran akhir:

- **SuperAdmin desktop:** 64 panggilan, semuanya GET 200.
- **SuperAdmin tablet:** 11 panggilan GET 200.
- **Akun penyetuju:** 3 GET 200 di Detail Aset (aset, `amounts`, `history`) dan 6 GET 403 (daftar buku, metadata dan ringkasan di kedua rute, laporan).
- 0 galat halaman dan 0 panggilan tulis.

### 6.1 Rincian Playwright

Akun SuperAdmin dan "Uji Penyetuju Aset" (Logistik × Staff Logistik, hanya hak `AssetRegister`). Hak akun tidak
diubah. Angka pembanding diambil dari API pada saat uji, bukan ditulis tangan.

| Langkah | Hasil |
| --- | --- |
| Persiapan: ringkasan Desember dan November, id `ALKMED-010` dan unit IGD dari API | Lulus |
| `AC3` menu: grup nilai berurutan acquisition-costs, book-values, value-changes, depreciation, parameters; grup laporan memuat `reports/valuation` sesudah kondisi dan sebelum riwayat | Lulus |
| `NLI-02` Desember: nilai buku Rp 275.249.989, peringatan periode belum diproses | Lulus |
| `AC1` saringan periode November: kepala "Penyusutan November 2026", judul "s.d. November 2026", nilai buku Rp 273.549.989, tanpa peringatan | Lulus |
| `ALKMED-010` November (IGD, Rp 60 jt, penyusutan Rp 1 jt, nilai buku Rp 35 jt) dan Desember (Rawat Inap, Rp 61,2 jt, Rp 36,2 jt); `MBL-038` penurunan Rp 500.000, nilai buku Rp 433.333 | Lulus |
| Atur ulang → 81 aset | Lulus |
| `AC1` saringan unit akhir periode IGD November: 5 = API, memuat `ALKMED-010` | Lulus |
| Label tombol saringan: periode utuh, unit bernama (3.6) | Lulus |
| Saringan gabungan unit + tidak dikapitalisasi = API (0) | Lulus |
| Rincian `ALKMED-010` (3 entri) dan `MBL-037` (108 bulan, estimasi diubah) | Lulus |
| `NLI-01` muat, kolom berdampingan, `ALKMED-010` Desember Rp 60 jt + Rp 1,2 jt = Rp 61,2 jt; November tanpa koreksi | Lulus |
| `NLI-07` kepala 12 kolom = ekspor; urutan layar = API | Lulus |
| `AC2` ekspor Desember dari layar: 81 baris sama dengan tampilan, baris info benar | Lulus |
| `AC2` ekspor November + IGD + dikapitalisasi: 5 baris, info periode dan saringan benar, selisih [] | Lulus |
| Delta `021`: entri tetap tampil di rincian pengajuan (3) dan saringan jenis jalan (1); tombol Lihat Nilai Buku membuka rincian `ALKMED-010` | Lulus |
| `SCR-AST-REG-17`: tombol Lihat Nilai Buku membuka rincian yang sama | Lulus |
| Akun penyetuju: menu tersembunyi (kendali menu register tampil), Detail Aset tanpa tombol, kedua rute Akses Ditolak sesudah 403 | Lulus |
| Tablet 768×1024: ketiga daftar dan rincian tanpa galat halaman, lebar dokumen 753 | Lulus |
| Tanpa galat halaman SuperAdmin; tanpa panggilan tulis | Lulus |

### 6.2 Riwayat putaran uji

| Putaran | Hasil | Tindak lanjut |
| --- | --- | --- |
| Awal | Beberapa FAIL skrip: tautan grup laporan tidak ada di DOM saat grup terlipat; saringan jenis entri menunggu `entryType=6` padahal layar mengirim nama enum; tangkapan Akses Ditolak diambil sebelum 403 tiba | Skrip diperbaiki (urutan halaman, predikat `entryType=`, menunggu 403). Bukan cacat kode |
| Awal | Nama berkas ekspor memakai cadangan lama | Pola cadangan disamakan dengan pola server (delta 5) |
| Sebelum perbaikan 3.6 | 31/31 | Pemeriksaan PNG menemukan dua masalah label (3.6) |
| Sesudah perbaikan, asersi label baru | 31/32 — asersi awal juga mewajibkan nama unit tidak terpotong | Asersi disesuaikan: pemotongan nama panjang adalah perilaku bawaan `FilterSelect` (3.6) |
| Akhir | 32/32 | — |

### 6.3 Pengamatan PNG (tidak diubah)

| PNG | Pengamatan | Penilaian |
| --- | --- | --- |
| Halaman panjang (`01`, `08`, `14`–`17`) | Kaki halaman (Privacy Policy, versi) melayang di tengah gambar | Artefak tangkapan `fullPage` dengan kaki halaman `fixed`, sama seperti `FE-AST-021` |
| `14`–`16` tablet | Tabel menampilkan 4–5 kolom pertama, sisanya digeser horizontal | Perilaku `DataTable` bawaan; lebar dokumen tetap 753 px |
| `03`, `09` | Nama unit panjang dipotong titik-tiga di tombol saringan | Bawaan `FilterSelect` (3.6) |

**Tidak dijalankan:** ekspor di atas 10.000 baris (DB dev 81 aset), unit test.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
| --- | --- | --- | --- |
| 1. `SCR-AST-NLI-01`, `02`, `07` dengan saringan periode | `ASSET_BOOK_VARIANTS`, `use-asset-book-list.jsx`, `asset-book-list-view.jsx`, `asset-book-detail-view.jsx` | Saringan periode di ketiga layar, angka = API | Terpenuhi |
| 2. Ekspor | `exportAssetValuationReport`, tombol Ekspor Excel | Dua ekspor dari layar sama sel per sel dengan tampilan | Terpenuhi |
| 3. Tiga butir menu terdaftar | `menu-items.jsx` | `AC3` urutan dan hak; tersembunyi tanpa hak | Terpenuhi |

| DoD | Status |
| --- | --- |
| `V-FE` lint | Terpenuhi (ESLint 0/0) |
| `V-FE` uji layar | Terpenuhi (32/32) |
| `V-FE` build produksi memuat kode akhir | Terpenuhi (`BUILD_ID` 09:48:51) |
| Laporan, roadmap, traceability | Ditulis |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | Nama berkas ekspor di browser memakai pola cadangan karena CORS platform (delta 5) |
| Dependency backend | `BE-AST-031` ✅ |
| Perubahan sampingan | `asset-value-entry-section.jsx` dan `use-asset-value-entries.jsx` dipindah dari kode `FE-AST-021` tanpa mengubah perilaku (teruji: delta `021`); `fileNameFrom` diekspor |
| Interupsi | Tidak ada; server `next dev` Rizki mengenali keempat rute sejak awal |
| Status Git | FE: 7 berkas diubah + 13 berkas baru, belum di-commit (6 berkas `journal-approval-rule` bukan milik task); BE: laporan ini dan dokumen nilai, belum di-commit |
| Langkah berikutnya | Commit FE dan dokumen bila Rizki meminta (tanpa 6 berkas `journal-approval-rule`) |
