# Laporan Perubahan Frontend — `FE-AST-020`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-AST-020` |
| Judul | Data penyusutan |
| Gelombang | 3 — sub-modul `nilai` |
| Roadmap | `nilai/roadmap/frontend-roadmap.md` — kartu `FE-AST-020` |
| Trace | `CAP-09.4`; `AST-DEC-013`, `014`, `039`; `AST-DES-009`, `010`; `SCR-AST-NLI-04` (`03-frontend-architecture.md` §3.1) dan `SCR-AST-NLI-08` |
| Contract version | `AST-NLI-1.0.0` API 2.6; layar mengikuti **source** `BE-AST-027` (commit `5e3ab746`) termasuk deltanya — lihat bagian 3.4 |
| Wewenang UI | `DEV_DISCRETION` di dalam skema §3.1; dua elemen `COMPOSE` diputuskan Rizki (opsi A) |
| Dependency | `FE-AST-019` ✅, `BE-AST-027` 🟡 (kriteria 1, 3, 4, 5 terbukti; layar ini hanya memakai bagian yang sudah terbukti) |
| Klasifikasi | `STANDARD` — 2 rute, 3 view, 4 hook, 5 panggilan API, 1 butir menu |
| Task mode | `FRONTEND` — perintah Rizki 2026-12-16 |
| Target tulis | `QuilvianSystemFrontendDev/src` (aset `valuation/*`, `menu-items.jsx`); laporan ini dan baris status roadmap/traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `093c1014b` (branch `RizkiV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `5e3ab746` (branch `rizkiG`) |
| Tanggal | 16 Desember 2026 |
| Status | ✅ SELESAI 16 Desember 2026 — kelima kriteria terpetakan ke source dan teruji di layar: Playwright **29/29** + cek kartu ringkasan **3/3** (server `next dev` Rizki); build Rizki `BUILD_ID` 11:06:13 memuat kode akhir. Alur proses dan 409 diuji dengan respons tiruan atas pilihan Rizki; `UAT-NLI-03` tidak dijalankan karena menulis permanen. **Riwayat:** 🟡 pada hari yang sama (19/24) karena server dev lama tidak mengenali rute rincian — pulih sesudah Rizki me-restart `next dev` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Backend | `BE-AST-027` sudah memproses November 2026 di DB dev: 35 aset, Rp3.450.011, kotak keluar 3 kiriman `Held`. Pratinjau Desember 2026 tertahan galat `AST-VAL-NLI-014` (3 aset belum ditempatkan) dan membawa peringatan `016` (dua kelompok tanpa akun kontrol) serta `019` (6 aset habis umur tetapi nilai bukunya di atas residu) |
| Frontend | Grup menu "Nilai Aset & Rekonsiliasi" baru berisi "Parameter Nilai" (`FE-AST-011`/`019`); belum ada layar penyusutan |
| Kotak keluar | Resource `AssetAccountingOutbox` baru dibuat di `BE-AST-029`; ringkasan status kirim hanya tersedia di respons proses (`outbox`) |

---

## 2. Proses bisnis dari sisi pengguna

Pengguna: staf Akuntansi atau Kepala Akuntansi yang memegang `AssetDepreciationRun : Read`; tombol Proses hanya aktif bagi pemegang `Process`.

1. Pengguna membuka **Manajemen Aset → Nilai Aset & Rekonsiliasi → Data Penyusutan**. Butir menu ini berada sebelum "Parameter Nilai" dan tersembunyi tanpa hak `Read`.
2. Layar langsung memuat **pratinjau periode berikut** (contoh: "Pratinjau Desember 2026", "Periode berikut: Desember 2026"). Enam kartu: periode, aset disusutkan, total penyusutan, penyesuaian, jumlah galat, jumlah peringatan.
3. Di bawahnya tampil **galat dan peringatan per butir**. Contoh galat: "Galat AST-VAL-NLI-014 · 3 aset — 3 aset belum ditempatkan pada akhir Desember 2026 … AST-ALKMED-000001, …" dengan tombol **Buka Penyerahan Aset**. Contoh peringatan: "Peringatan AST-VAL-NLI-016 · 33 aset — Saldo kelompok MBL tidak akan dikirim untuk rekonsiliasi" dengan tombol **Tetapkan Akun Kontrol** (menuju tab Akun Kontrol di Parameter Nilai). Tombol tautan hanya muncul bila pengguna berhak membaca layar tujuannya.
4. Tabel **Kelompok × Pusat Biaya** merinci jumlah aset, penyusutan, dan penyesuaian per pasangan.
5. Tombol **Proses Desember 2026** nonaktif selama ada galat. Bila tanpa galat, tombol membuka konfirmasi: "Proses Penyusutan Desember 2026? Desember 2026: 35 aset, total penyusutan Rp 3.450.011. Penyusutan dicatat ke buku nilai setiap aset dan tidak dapat dibatalkan. Masih ada 3 peringatan; peringatan tidak menahan proses." **Batal** menutup tanpa mengirim apa pun.
6. Sesudah proses berhasil: toast "Penyusutan Diproses — Desember 2026: 35 aset, Rp 3.450.011. Kiriman ke Akuntansi: Ditahan.", lalu pratinjau periode berikutnya dan riwayat dimuat ulang.
7. Untuk melihat periode lain, pengguna memilih periode di saringan lalu menekan **Buka Pratinjau**; sebelum ditekan, layar memberi tahu bahwa pratinjau di bawah masih periode lama. Periode yang sudah diproses tampil sebagai "Tidak dapat diproses · AST-VAL-NLI-011 — Penyusutan November 2026 sudah diproses pada 16 Desember 2026 10.01 oleh SuperAdmin." dengan tombol **Lihat Rincian Proses**.
8. **Riwayat Proses Penyusutan** (saringan tahun, paginasi): periode, jumlah aset, total, penyesuaian, "SuperAdmin · 16 Des 2026, 10.01 WIB", status kirim ("Ditahan · 3 dari 3 kiriman"). Klik dua kali baris atau menu **Lihat rincian proses** membuka rincian.
9. **Rincian proses** (`SCR-AST-NLI-08`): judul "Penyusutan November 2026 · 35 aset · Rp 3.450.011 · diproses 16 Des 2026, 10.01 WIB oleh SuperAdmin"; ringkasan proses termasuk "Kotak Keluar Akuntansi: 3 kiriman: 3 ditahan, 0 menunggu, 0 diterima, 0 gagal" dan status kirim; total per kelompok × pusat biaya; baris per aset dengan saringan kelompok, pusat biaya, cakupan (semua / penyesuaian saja), dan pencarian nomor inventaris atau nama aset. Contoh: rincian November menempatkan ALKMED di pusat biaya IGD karena `AST-ALKMED-000010` baru dimutasi ke Rawat Inap sesudah November.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Proses ditolak 409 (urutan atau sudah diproses orang lain) | Toast "Gagal Memproses Penyusutan" dengan pesan backend, modal ditutup, pratinjau dimuat ulang |
| Tanpa hak `Read` | Halaman: "Akses Ditolak — Anda tidak memiliki akses ke data penyusutan aset."; rincian dibuka langsung: "Akses Ditolak — Anda tidak memiliki akses ke menu atau fitur ini." (penjaga rute aplikasi). Tidak ada angka yang tampil |
| Periode tanpa aset | "Tidak ada aset yang disusutkan pada periode ini." |
| Riwayat kosong | "Belum ada penyusutan yang diproses." (+ "Coba pilih tahun lain." bila saringan tahun aktif) |
| Saringan rincian tanpa hasil | "Tidak ada baris pada saringan ini. Coba gunakan saringan lain atau atur ulang saringan." |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`nilai/03-frontend-architecture.md` §3.1, `nilai/roadmap/frontend-roadmap.md`, source `BE-AST-027` (`AssetDepreciationRunsController.cs`, DTO, kode galat `AssetValuationRules`), layar `FE-AST-011`/`019` (`asset-valuation-settings-view.jsx`, hook dan service nilai), pola rincian aset lain (`asset-transfer-detail-view.jsx`), base component di `src/components/features/base-features/` beserta pemakaian `SummaryGrid layout="stacked"` di modul Akuntansi dan payroll.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/asset-management/valuation/depreciation/page.jsx` | Baru — rute Data Penyusutan |
| `src/app/corporate/asset-management/valuation/depreciation/[slug]/page.jsx` | Baru — rute rincian; token privat `asset-depreciation-run`, fallback UUID |
| `src/components/view/corporate/asset-management/valuation/asset-depreciation-run-view.jsx` | Baru — pratinjau, galat/peringatan, tabel kelompok, konfirmasi, riwayat |
| `src/components/view/corporate/asset-management/valuation/asset-depreciation-run-detail-view.jsx` | Baru — rincian proses |
| `src/components/view/corporate/asset-management/valuation/asset-depreciation-run-table-columns.jsx` | Baru — kolom kelompok, riwayat, baris aset |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-depreciation-{runs,preview,history,run-detail}.jsx` | Baru — hak akses, pratinjau + proses, riwayat bersaringan tahun, rincian + baris |
| `src/lib/services/corporate/asset-management/asset-valuation-service.js` | + 5 panggilan (`preview`, proses, riwayat, rincian, baris) |
| `src/lib/constants/corporate/asset-management/valuation/asset-valuation-constants.jsx` | + rute, token, saringan, nada status kirim, tautan galat |
| `src/utils/corporate/asset-management/valuation/asset-valuation-utils.js` | + `formatValuationDateTime` (Asia/Jakarta), `describeDepreciationOutbox`, pemetaan galat/peringatan → tautan |
| `src/utils/menu-sidebar/menu-items.jsx` | + butir "Data Penyusutan" sebelum "Parameter Nilai" (`AssetDepreciationRun : Read`) |

Tanpa CSS baru, tanpa `globals.css`, nol baris komentar. ESLint 13 berkas 0/0. Akhir baris tiap berkas konsisten (tidak bercampur).

### 3.3 Keputusan komponen (UI GATE)

| No | Elemen | Base component | Status |
| ---: | --- | --- | --- |
| 1 | Kepala halaman | `Hero` | `REUSE` |
| 2 | Kartu ringkasan pratinjau | `SummaryGrid` `layout="stacked"`, `minWidth={200}` | `REUSE` |
| 3 | Pemilih periode + Buka Pratinjau + muat ulang | `DataFilter` + `FilterSelect` + `BaseButton` | `REUSE` |
| 4 | Tombol Proses | `BaseButton` (nonaktif bila galat) | `REUSE` |
| 5 | Galat/peringatan per butir dengan tautan perbaikan | `InformationAlert` + `BaseButton as={Link}` | `COMPOSE` (K1, opsi A) |
| 6 | Tabel kelompok × pusat biaya | `DataTable` | `REUSE` |
| 7 | Konfirmasi proses | `ConfirmModal` | `REUSE` |
| 8 | Riwayat + saringan tahun + paginasi | `DataFilter` + `FilterSelect` + `DataTable` + `Pagination` | `REUSE` |
| 9 | Status kirim | `StatusBadge` | `REUSE` |
| 10 | Aksi baris "Lihat rincian proses" | `RowActionMenu` | `REUSE` |
| 11 | Toast | `ToastStack` | `REUSE` |
| 12 | Akses ditolak | `AccessDeniedGate` | `REUSE` |
| 13 | Rincian proses `SCR-AST-NLI-08` | `BaseDetailView` + `BaseDetailSection` dengan `DataFilter`/`FilterSelect`/`DataTable` sebagai children | `COMPOSE` (K2, opsi A) |

`UI GATE: 13 elemen — REUSE 11, COMPOSE 2, NEW 0`

K1 dan K2 diputuskan Rizki 16 Desember 2026 (opsi A, rekomendasi). Tidak ada `EXTEND` atau komponen baru.

### 3.4 Delta terhadap kontrak dan skema

| No | Delta | Alasan |
| ---: | --- | --- |
| 1 | Status kirim dibaca dari `outbox` di respons proses dengan hak `AssetDepreciationRun : Read`, bukan `AssetAccountingOutbox : Read` | Resource `AssetAccountingOutbox` baru ada di `BE-AST-029`. Urutan label: Gagal > Ditahan > Menunggu Kirim > Diterima Akuntansi |
| 2 | Peringatan `AST-VAL-NLI-019` tampil seperti `016` (butir peringatan, tidak menahan proses) | Kode `019` ditambahkan di `BE-AST-027`, belum ada di validation-matrix |
| 3 | Penghalang `008`, `010`, `011`, `012` tampil terpisah dari galat; `011` membawa tombol "Lihat Rincian Proses" | Penghalang bukan galat per aset; `011` langsung menunjuk proses yang sudah ada |
| 4 | Pratinjau periode berikut dimuat otomatis; periode lain lewat pilihan + "Buka Pratinjau" | Skema hanya menggambar "Buka pratinjau"; muat otomatis menghemat satu klik pada kasus utama |
| 5 | Riwayat bersaringan tahun | Riwayat bulanan bertambah 12 baris per tahun |
| 6 | Waktu proses ditampilkan dalam WIB lewat `formatValuationDateTime` (Asia/Jakarta) | Backend mengirim UTC |

### 3.5 Kepatuhan arsitektur frontend

Alur `route → view → hook → service (Axios)` mengikuti layar nilai `FE-AST-011`/`019`; tanpa Redux baru. Rute rincian memakai token privat aset (`registerPrivateRouteToken`) seperti rincian mutasi/pinjaman. Gaya hanya dari modul CSS yang sudah dipakai layar aset lain.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Kerangka kartu ringkasan dan tabel |
| Kosong | "Tidak ada aset yang disusutkan pada periode ini." / "Belum ada penyusutan yang diproses." / rincian: "Tidak ada baris pada saringan ini." |
| Gagal | Pesan backend pada `InformationAlert`/toast; tombol muat ulang pada saringan |
| Tanpa hak akses | "Akses Ditolak — Anda tidak memiliki akses ke data penyusutan aset." |
| Pratinjau basi | "Pratinjau di bawah masih Desember 2026" saat periode lain dipilih tetapi belum dibuka; tombol Proses nonaktif |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Asset Management / Valuation / Depreciation Run

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/depreciation-runs/preview?period=` | Pratinjau (tanpa `period` = periode berikut) | `AssetDepreciationRun : Read` |
| `POST` | `/v1/corporate/asset-management/valuation/depreciation-runs` | Proses periode | `AssetDepreciationRun : Process` |
| `GET` | `/v1/corporate/asset-management/valuation/depreciation-runs` | Riwayat (saringan tahun, paginasi) | `AssetDepreciationRun : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/depreciation-runs/{id}` | Ringkasan rincian | `AssetDepreciationRun : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/depreciation-runs/{id}/lines` | Baris per aset (kelompok, pusat biaya, penyesuaian saja, cari) | `AssetDepreciationRun : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| ESLint 13 berkas task | 0 error, 0 warning | `PASS` | Keluaran perintah |
| Kompilasi rute di `next dev` | `/valuation/depreciation`, `/[slug]`, `/valuation/parameters` 200 | `PASS` | curl |
| Playwright `uji-fe-020.mjs` (server `next dev` Rizki, sesudah restart 11:08) | 29/29 | `PASS` | `test-with-agy/asset-management/fe-ast-020-20261216/hasil-uji.jsonl`, `jaringan-api.json`, PNG `01`–`11` |
| `cek-kartu-ringkasan.mjs` | 3/3 | `PASS` | `hasil-uji.jsonl`, PNG `12-kartu-ringkasan-{1600,1366,768}` |
| `npm run build` (Rizki) | Berhasil `BUILD_ID` 2026-12-16 11:06:13; `app-path-routes-manifest.json` memuat `/valuation/depreciation` dan `/valuation/depreciation/[slug]`; bundel memuat `minWidth:200,layout:"stacked"` (perbaikan 6.3). Sumber terakhir berubah 10:52:16 | `PASS` | `.next/BUILD_ID`, chunk `0aoymj_9tjusb.js` |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kebijakan tanpa unit test | `NOT RUN` | — |

Uji manual: `PASS`. Semua PNG dan JSON diperiksa sendiri.

### 6.1 Rincian Playwright

Penulisan permanen tidak dilakukan: AC3 dan alur proses diuji dengan respons tiruan (`page.route` mengubah pratinjau menjadi tanpa galat; `POST` dijawab tiruan 409 lalu 200). Jumlah riwayat di DB sebelum dan sesudah uji tetap 1.

| Langkah | Hasil |
| --- | --- |
| Data awal lewat API: pratinjau Desember 2026 `canProcess=false`, galat `014`, peringatan `016` ×2 + `019`; riwayat November 35 aset Rp3.450.011, kotak keluar 3 `Held` | Lulus |
| Akun penyetuju aset tidak memegang `AssetDepreciationRun : Read` | Lulus |
| `AC5` menu "Data Penyusutan" tampil sebelum "Parameter Nilai" untuk SuperAdmin | Lulus |
| `AC1` pratinjau dimuat tanpa `period`, judul "Pratinjau Desember 2026", total Rp 3.450.011, 3 baris kelompok sesuai API | Lulus |
| `AC1` galat `014` + peringatan `016`, `019`; tautan "Buka Penyerahan Aset" → `/placement/handovers`, "Tetapkan Akun Kontrol" → `/valuation/parameters?tab=akun-kontrol` | Lulus |
| `AC2` tombol "Proses Desember 2026" nonaktif karena galat | Lulus |
| `AC1` riwayat November: 35, Rp 3.450.011, "SuperAdmin · 16 Des 2026, 10.01 WIB", Ditahan 3 dari 3 kiriman | Lulus |
| Rute rincian dikenal server (UUID → 200) | Lulus |
| `AC4` rincian dari menu baris riwayat: "Penyusutan November 2026", 3 baris kelompok sesuai API, Ditahan, jam WIB, "dari 35 data" | Lulus |
| `AC4` saring kelompok TI → 1 baris `AST-TI-000002` Rp 250.000 | Lulus |
| `AC4` saring pusat biaya `CC-MMC-00003` → "dari 33 data" | Lulus |
| `AC4` cari `AT-NLI-08` → 1 baris `AST-ALKMED-000010` Rp 1.000.000 | Lulus |
| `AC4` cakupan "Penyesuaian saja" → "Tidak ada baris pada saringan ini" | Lulus |
| Kembali dari rincian → daftar | Lulus |
| Pilih November tanpa Buka Pratinjau → pemberitahuan pratinjau lama, Proses tetap nonaktif | Lulus |
| Buka Pratinjau November → penghalang `011` "sudah diproses pada 16 Desember 2026 10.01 oleh SuperAdmin", tombol Lihat Rincian Proses, Proses nonaktif | Lulus |
| `AC4` Lihat Rincian Proses dari penghalang `011` → rincian November | Lulus |
| `UAT-NLI-04` lewat API: `POST` November → 409 `AST-VAL-NLI-011`, jumlah riwayat 1 → 1 | Lulus |
| Simulasi pratinjau tanpa galat → tombol Proses aktif | Lulus |
| `AC3` konfirmasi menyebut "Desember 2026: 35 aset, total penyusutan Rp 3.450.011" dan "tidak dapat dibatalkan" | Lulus |
| `AC3` Batal → modal tertutup, 0 `POST` | Lulus |
| Simulasi 409 → toast "Gagal Memproses Penyusutan", modal tertutup, pratinjau dimuat ulang | Lulus |
| Simulasi berhasil → toast "Penyusutan Diproses … Ditahan", pratinjau periode berikut dan riwayat dimuat ulang | Lulus |
| DB tidak berubah sesudah simulasi | Lulus |
| Tablet 768×1024 halaman utama dan rincian, tanpa luapan horizontal halaman | Lulus |
| `AC5` penyetuju: menu tersembunyi, halaman "Akses Ditolak" | Lulus |
| Penyetuju membuka rincian langsung → Akses Ditolak, nominal tidak tampil | Lulus |
| Tanpa galat halaman dan respons 5xx | Lulus |

### 6.2 Gangguan server dev pada putaran pertama

Putaran pertama (10:47–10:51) berakhir 19/24: server `next dev` yang dinyalakan 10:36 memetakan **setiap** rute dinamis sedalam 5 segmen ke `/_not-found`, termasuk rute yang sudah lama lulus uji (`movement/transfers/[slug]`, `administrator/master-data/region/[type]/[slug]`, `corporate/accounting/cost-allocation/rules/[slug]`), sedangkan rute dinamis 4 segmen tetap 200. Payload RSC tidak memuat segmen `[slug]` dan `app-paths-manifest.json` server dev tidak pernah mendaftarkan halamannya. Rizki me-restart `next dev` (11:08); semua rute itu kembali 200 dan putaran kedua lulus 29/29. Penyebabnya di proses server dev, bukan di kode.

### 6.3 Perbaikan sesudah uji

| Temuan | Perbaikan | Bukti |
| --- | --- | --- |
| PNG `01`/`05` putaran pertama: di layar lebar label kartu "Periode Pratinjau" dan "Total Penyusutan" pecah satu huruf per baris, nilai "Desember …" terpotong, kartu setinggi ±270 px | `SummaryGrid` memakai prop bawaan `layout="stacked"` dan `minWidth={200}` (pola Akuntansi dan payroll) | `cek-kartu-ringkasan.mjs` 3/3: tinggi 96 px, nilai tidak terpotong di 1600, 1366, 768 px; PNG `01` putaran kedua |

**Tidak dijalankan:** `UAT-NLI-03` (proses dua bulan berurutan) karena menulis permanen dan tidak dapat dibatalkan; alur proses diuji dengan respons tiruan. Unit test tidak ditulis.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
| --- | --- | --- | --- |
| 1. Skema `03-frontend-architecture.md` §3.1 | `asset-depreciation-run-view.jsx`, hook pratinjau/riwayat | Langkah `AC1` ×4, penghalang `011` | Terpenuhi |
| 2. Tombol Proses nonaktif bila ada galat | `use-asset-depreciation-preview.jsx` (`processReady`) | `AC2`, simulasi tanpa galat → aktif | Terpenuhi |
| 3. Konfirmasi menyebut periode dan total | `ConfirmModal` + `confirmMessage` | `AC3` ×2 (pratinjau sungguhan, galat dihapus lewat respons tiruan) | Terpenuhi |
| 4. Detail proses `SCR-AST-NLI-08` dari riwayat | `asset-depreciation-run-detail-view.jsx`, `use-asset-depreciation-run-detail.jsx` | `AC4` ×7, tablet rincian | Terpenuhi |
| 5. Butir menu "Data Penyusutan" | `menu-items.jsx` | `AC5` ×2 | Terpenuhi |

| DoD | Status |
| --- | --- |
| `V-FE` lint | Terpenuhi (ESLint 0/0) |
| `V-FE` uji layar | Terpenuhi (29/29 + 3/3) |
| `V-FE` build produksi memuat kode akhir | Terpenuhi (`BUILD_ID` 11:06:13) |
| `UAT-NLI-03` | Tidak dijalankan — menulis permanen; milik tim UAT. Alur proses dibuktikan dengan respons tiruan |
| `UAT-NLI-04` | Lulus lewat API (409 `011`, DB tidak berubah) |
| Laporan, roadmap, traceability | Ditulis |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Server `next dev` bisa kehilangan rute dinamis 5 segmen (6.2); restart memulihkannya |
| Masalah yang diketahui | (1) Di 1366 px kartu ringkasan menjadi 5 + 1 baris (grid otomatis, `minWidth` 200 mengikuti pola modul lain). (2) Di 768 px ada ruang kosong ±75 px di bawah tabel kelompok; tidak menutupi isi. (3) Pada muat langsung oleh akun tanpa hak, layar sempat meminta 4 endpoint penyusutan sebelum daftar hak termuat; backend menjawab 403 dan layar menampilkan Akses Ditolak. Ini perilaku `usePermission` platform (hak yang belum diketahui dianggap boleh) dan sama dengan layar Parameter Nilai |
| Dependency backend | `BE-AST-029` untuk status kirim dari kotak keluar; sampai itu status kirim dibaca dari `outbox` respons proses |
| Perubahan sampingan | `NONE` |
| Interupsi | Putaran pertama terhenti pada rute rincian (6.2); skrip dipecah per bagian, lalu diulang penuh sesudah restart |
| Status Git | FE: 4 berkas diubah + 9 berkas baru, belum di-commit; BE: laporan ini + `frontend-roadmap.md` + `requirement-traceability.md`, belum di-commit |
| Langkah berikutnya | Commit FE dan dokumen bila Rizki meminta; task nilai berikutnya `FE-AST-021`/`FE-AST-023` menunggu `BE-AST-028`/`029`/`030` |
