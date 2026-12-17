# Laporan Perubahan Frontend — `FE-ACC-FIN-015-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-015-02` |
| Judul | Verifikasi layar Anggaran dan Pengaturan Akun Alokasi terhadap penjagaan akun alokasi |
| Slice | Gelombang pengiriman `FIN-15` (ACC-FIN-015 realisasi anggaran beban) |
| Roadmap | `roadmap/frontend-roadmap-finishing.md` revisi 13, kartu `FE-ACC-FIN-015-02` beserta catatan bersama ACC-FIN-015 |
| Trace | `FR-FIN-163`, `164`; `ACC-DEC-317` butir 4, `324` butir 7; pemilih akun tidak disaring (`ACC-DEC-314` butir g); desain `03-frontend-architecture.md` bagian 26.3, 26.8, 26.9 |
| Contract version | `ACC-API-0.28` (aturan tolak grup Budget `PUT /{id}/lines`, `POST /{id}/lines/import`, `POST /{id}/submit`; Cost Allocation `PUT /settings`), `ACC-VALIDATION-0.23` bagian 17 (`VAL-BGT-18a`..`c`, `VAL-ALC-14` diperluas), `ACC-PERMISSION-0.19` — `approved` Rizki 14 Desember 2026 (`GATE-DESAIN-1214`) |
| Dependency | `BE-ACC-FIN-015-02` ✅ 15 Desember 2026 (kode `rizkiG` `5f318184`, dokumen `28fafa25`, keduanya ter-push), `FE-ACC-FIN-028-02` ✅, `FE-ACC-FIN-003-01` ✅ |
| Klasifikasi | `SMALL` — verifikasi layar; fallback terbatas satu berkas view |
| Task mode | `FRONTEND` — perintah Rizki 15 Desember 2026 (`build-module-frontend FE-ACC-FIN-015-02`); laporan ini di backend lewat wewenang sempit laporan task |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` (hanya berkas fallback butir 3 kartu); skrip uji `test-with-agy/accounting/fe-015-02-20261215/` (tidak dilacak) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `2531f48ab` (`RizkiV2`, redesign Rincian Anggaran oleh Rizki 14 Desember 2026); perubahan task ini di-commit `cd1014763` dan di-push atas perintah Rizki 15 Desember 2026 |
| Commit backend yang dijadikan rujukan | `5f318184` (`rizkiG`) |
| Tanggal | 15 Desember 2026 |
| Status | ✅ **SELESAI (development)** — AC-1..AC-8 terbukti 15 Desember 2026. Kode tidak nol: satu fallback terbatas di `budget-detail-view.jsx` (pilihan Rizki lewat pilihan interaktif), karena pesan Ajukan `422` hilang dari kotak galat Rincian Anggaran sesudah redesign `2531f48ab`. Uji layar Playwright putaran 3 (penuh, sesudah perbaikan): 23/23 `PASS`; hapus `F213` lewat layar `PASS`. `npx eslint` berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh 0 galat (1284 peringatan lama, nol dari berkas tersentuh); rute `200`. `npm run build` dijalankan Rizki 15 Desember 2026 (berhasil menurut Rizki); di-commit FE `cd1014763` dan di-push. UAT milik tim UAT |

## 1. Masalah yang diperbaiki

`BE-ACC-FIN-015-02` menolak baris anggaran berakun alokasi biaya (5-2004, 5-2005) saat simpan, unggah CSV, dan Ajukan, serta
memperluas `VAL-ALC-14`. Desain bagian 26.8 menyatakan layar yang ada sudah menampilkan pesan-pesan itu tanpa perubahan kode. Task
ini membuktikan klaim itu dari layar.

Hasilnya terbukti untuk semua jalur kecuali satu. Sesudah Ajukan ditolak `422`, pesan lengkapnya hanya tampil di toast "Tindakan
Ditolak" yang hilang sendiri setelah 3,5 detik. Kotak merah yang menetap di Rincian Anggaran hanya berisi tombol "Kembali ke Daftar
Anggaran" tanpa teks. Penyebabnya, `InformationAlert` merender `children || message`: begitu kotak diberi tombol anak, pesannya
terbuang. Pola ini masuk lewat redesign `2531f48ab` (14 Desember 2026). Sebelum redesign, `BaseDetailView errorMessage` menampilkan
pesan ini. Cacat yang sama juga menyembunyikan galat muat rincian, karena keduanya lewat `errorMessage` yang sama.

## 2. Proses bisnis dari sisi pengguna

Contoh: staf anggaran PT Metropolitan Medical Centre menyusun anggaran dan tidak sengaja memasukkan akun alokasi biaya.

| Langkah | Pelaku | Di layar |
|---|---|---|
| 1 | Staf | Ubah Baris → menambah baris 5-2005 × Pusat Biaya Unit Perawatan Intensif → Simpan. Pemilih akun tetap menawarkan 5-2004 dan 5-2005 |
| 2 | Sistem | Kotak merah "Baris anggaran tidak disimpan: Baris 3: … Ada 7 galat lain." + toast; di bawah setiap baris akun alokasi: "Baris {n}: akun … adalah akun alokasi biaya dan tidak boleh dianggarkan." Tidak ada yang tersimpan |
| 3 | Staf | Unggah CSV yang memuat akun alokasi → tabel "Galat per baris" berisi "Baris {n} kolom Kode Akun: …" per baris berkas |
| 4 | Staf | Ajukan Draft yang masih memuat akun alokasi → kotak merah menetap: "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: 5-2004 · …, dan 2 baris lain. Hapus baris itu, …"; di bawahnya tombol **Kembali ke Daftar Anggaran**; status tetap Draft |
| 5 | Staf | Revisi dari versi Disetujui yang membawa baris warisan → simpan tanpa perubahan ditolak dengan menyebut bulan Terbuka pertama yang bernilai (Januari); sesudah seluruh bulan Terbuka dinolkan → tersimpan |
| 6 | Staf | Pengaturan Alokasi → Akun Alokasi pada badan hukum yang sudah dipakai jurnal alokasi → catatan "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti.", tanpa pemilih dan tanpa tombol Simpan |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Diperbarui (+4/−3, LF terjaga) | Kotak galat `budget.errorMessage` tidak lagi menerima anak. Pesan dikirim lewat `message`, dan tombol **Kembali ke Daftar Anggaran** (`BaseButton`, kini `type="button"`) ditaruh di bawahnya dalam pembungkus `styles.staleNotice` yang sudah ada di berkas yang sama (pola kotak versi usang) |

Nol baris komentar. Nol CSS baru. `InformationAlert` (base component), `use-budget-lines-editor.jsx`, `use-budget-detail.jsx`,
`use-cost-allocation.jsx`, view Alokasi Biaya, dan `globals.css` tidak disunting. Nol perubahan backend.

### 3.2 Delta terhadap desain

| Hal | Isi |
|---|---|
| Klaim "nol kode" bagian 26.8 | Terbukti untuk simpan, CSV, revisi, pemilih akun, dan Pengaturan Akun Alokasi. Tidak terbukti untuk Ajukan `422` di Rincian Anggaran, karena redesign `2531f48ab` (sesudah desain disetujui) mengganti `BaseDetailView errorMessage` dengan `InformationAlert` bertombol anak. Diperbaiki lewat fallback butir 3 kartu sesudah Rizki memilih (bagian 4) |
| Perilaku `InformationAlert` | Base component merender `children` **atau** `message`, tidak keduanya. Perbaikan tidak menyentuh base component, karena berkas itu di luar daftar fallback kartu |

Tidak ada delta kontrak. Kode status dan teks pesan dibaca apa adanya dari backend.

## 4. Gerbang keputusan base component

Rujukan visual: Rincian Anggaran hasil redesign `2531f48ab` (kotak versi usang `staleNotice` di berkas yang sama).

`UI GATE: 8 elemen — REUSE 7, EXTEND 0, COMPOSE 1, WRAP 0, NEW 0`

| Kebutuhan UI | Base component | Bukti | Status |
|---|---|---|---|
| Galat per baris di Ubah Baris | `<p>` galat baris penyunting yang ada | `budget-lines-editor-view.jsx` (`applyBackendErrors`) | `REUSE` |
| Ringkasan galat simpan + daftar galat CSV | `InformationAlert` + `DataTable` "Galat per baris" | `budget-lines-editor-view.jsx` | `REUSE` |
| Toast tindakan | `ToastStack` | `use-budget-detail.jsx`, `use-budget-lines-editor.jsx` | `REUSE` |
| Pemilih akun dan unit | `BaseSelectField` / `FilterSelect` | `budget-lines-editor-view.jsx` | `REUSE` |
| Sel bulan terkunci + catatan bulan terkunci | sel `disabled` + `InformationAlert` penyunting | `budget-lines-editor-view.jsx` | `REUSE` |
| Kotak galat Rincian Anggaran + tombol Kembali ke Daftar Anggaran | `InformationAlert` (`message`) + `BaseButton` dalam `styles.staleNotice` | kotak versi usang di `budget-detail-view.jsx` baris 252–266 | `COMPOSE` (nol CSS baru) |
| Catatan terkunci, galat simpan Pengaturan Akun Alokasi | `InformationAlert` | `cost-allocation-settings-tab.jsx` | `REUSE` |
| Pemilih akun Pengaturan Akun Alokasi | `FilterSelect` | `cost-allocation-settings-tab.jsx` | `REUSE` |

**Keputusan — kotak galat Rincian Anggaran tanpa pesan (AC-4).** Disajikan ke Rizki lewat pilihan interaktif 15 Desember 2026:
- **A. Perbaiki view: pesan lewat `message`, tombol pindah ke bawah dalam `styles.staleNotice` — dipilih Rizki (rekomendasi).** Cukup
  satu berkas tanpa CSS baru, dan tombol hasil redesign tetap ada. Rupanya sama dengan kotak versi usang di layar yang sama. Risiko
  regresi kecil: galat muat rincian ikut tampil kembali seperti sebelum redesign.
- B. Buang tombol anak dari kotak galat: sama kecilnya, tetapi mengubah desain redesign. Jalan kembali tinggal breadcrumb dan tombol
  Kembali di header.
- C. Biarkan: nol kode, tetapi pesan hanya terbaca 3,5 detik dan AC-4 menjadi 🟡.

## 5. Checklist konsistensi UI

| Pemeriksaan | Hasil |
|---|---|
| Grep warna literal (`#hex`, `rgb(a)`), `font-*`, `!important`, `<button` pada baris tambahan diff | 0 temuan |
| Komentar (`//`, `/* */`) pada baris tambahan diff | 0 temuan |
| CSS baru | Tidak ada; memakai `.staleNotice` (`flex` kolom, `gap: var(--space-2)`) yang sudah ada |
| Salinan teks | Tidak berubah; pesan backend tampil apa adanya |
| Tangkapan diperiksa sendiri | `L02b-pesan-422-menetap` (pesan utuh tiga baris di kotak merah, tombol di bawahnya), `L04-simpan-400-18a-per-baris`, `L06-unggah-csv-400-daftar-galat`, `L21-simulasi-buka-kunci-put-nyata-409` |

## 6. Verifikasi

| Butir | Hasil | Bukti |
| --- | --- | --- |
| `npx eslint` `budget-detail-view.jsx` | `PASS` — 0 galat, 0 peringatan | Keluaran terminal |
| `npm run lint` | `PASS` — 0 galat, 1284 peringatan lama; nol dari berkas tersentuh | Keluaran terminal |
| Kompilasi `next dev` (server Rizki) | `/corporate/accounting/budgets` dan `/corporate/accounting/cost-allocation` → `200` (`curl`); rute rincian dan Ubah Baris terbuka di uji layar | `curl`, L01, L04, L20 |
| `npm run build` | Dijalankan Rizki 15 Desember 2026 — berhasil menurut Rizki | Pernyataan Rizki |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik (tanpa unit test) | — |
| `git status` frontend | Hanya ` M src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | Keluaran terminal |

**MANUAL TEST** (Playwright msedge headless, `ignoreHTTPSErrors` + geolokasi kantor, viewport 1600×1000, akun SuperAdmin dari env
`QUILVIAN_*`, `next dev` dan backend Rizki). Putaran 3 berjalan 15 Desember 2026 pukul 08.59–09.02 WIB; skrip
`test-with-agy/accounting/fe-015-02-20261215/01-uji-layar.mjs`, hasil `01-uji-layar.json`. Setiap pesan dibandingkan persis dengan
body respons dan teks kontrak. Setiap "tidak berubah" dibuktikan dengan `GET 200` pembanding.

| ID | AC | Hasil | Tangkapan |
|---|---|---|---|
| L01 | prasyarat | Daftar Anggaran rute `200`, API `200`; Rincian 2026 Versi 3 Draft "Revisi dari V2", 9 baris, Ubah Baris + Ajukan | `L01-rincian-f213-draft` |
| L02 | AC-4 | Ajukan → `422`, pesan sama persis dengan kontrak `18c`: lima label "{kode} · {unit}" lalu ", dan 2 baris lain. Hapus baris itu, …"; toast "Tindakan Ditolak" memuat pesan utuh; kepala tetap "V3 (Draft)"; `GET 200` status 1, 9 baris sama | `L02-ajukan-422-18c` |
| L02b | AC-4 | Sesudah toast hilang (0 toast tampil): kotak merah memuat pesan `422` utuh (sama persis); tombol **Kembali ke Daftar Anggaran** tampil dan aktif di bawahnya | `L02b-pesan-422-menetap` |
| L03 | AC-6 | Pemilih akun baris Ubah Baris: 11 opsi = 11 akun Pendapatan + Beban dari `GET /chart-of-accounts/options`, termasuk "5-2004 — UJI Alokasi Biaya Keluar" dan "5-2005 — UJI Alokasi Biaya Masuk"; selisih 0 | `L03-pemilih-akun-menawarkan-akun-alokasi` |
| L04 | AC-1 | Tambah baris 10 (5-2005 × Pusat Biaya Unit Perawatan Intensif, Jan Rp 100.000) → Simpan `400` "Baris anggaran tidak disimpan: Baris 3: … Ada 7 galat lain."; galat `18a` menempel di bawah baris 3–10 masing-masing, sama dengan `errors` respons; kotak merah + toast "Baris Tidak Disimpan" | `L04-simpan-400-18a-per-baris`, `L04b-baris-10-dan-galatnya` |
| L05 | AC-1 | Muat ulang penyunting → 9 baris lama, akun dan nilai sama dengan `GET 200` | `L05-muat-ulang-baris-lama-tetap` |
| L06 | AC-2 | Unduh `anggaran_2026_v3.csv` (9 baris data) → unggah ulang → konfirmasi "Ganti Seluruh Baris?" → `400` "Impor dibatalkan: 7 galat ditemukan, tidak ada baris yang disimpan: …"; tabel "Galat per baris" baris 10–16 "Baris {n} kolom Kode Akun: akun … adalah akun alokasi biaya dan tidak boleh dianggarkan." sama dengan respons (nomor = baris berkas: enam baris pembuka + kepala di baris 7, data mulai baris 8, jadi baris anggaran 3–9 = baris berkas 10–16); penyunting tetap 9 baris; `GET 200` tidak berubah | `L06-unggah-csv-400-daftar-galat`, berkas `L06-anggaran_2026_v3.csv` |
| L07 | AC-7 | Rincian 2031 V6 Disetujui: tab Persetujuan & Riwayat "Putaran 1 Disetujui", jumlah tingkat, penyetuju | `L07-regresi-rincian-2031-v6-persetujuan` |
| L08 | AC-7 | Revisi dari layar → `201` "Anggaran 2031 versi 7 dibuat dari versi 6 (6 baris disalin)."; Rincian V7 Draft; baris warisan 5 (5-2004 × CC-MMC-00002) dan 6 (5-2005 × CC-MMC-00003) | — |
| L09 | AC-3 | Simpan revisi tanpa perubahan → `400`; baris 5 dan 6 "… nilai Januari yang masih Terbuka wajib 0." tampil di barisnya; semua sel bulan hidup (12 periode 2031 Terbuka) | `L09-revisi-simpan-400-18b-januari` |
| L10 | AC-3 | Unduh CSV revisi lalu unggah ulang → `400`; tabel galat "Baris 12/13 kolom Jan: …" sama dengan respons | `L10-revisi-unggah-csv-400-18b`, berkas `L10-anggaran_2031_v7.csv` |
| L11 | AC-3 | Januari–Juni dua baris warisan dinolkan → `400`; galat kini menyebut **Juli** | `L11-revisi-nolkan-jan-jun-400-juli` |
| L12 | AC-3 | Juli–Desember juga dinolkan → `200` "Baris anggaran 2031 versi 7 disimpan: 6 baris."; kembali ke Rincian; `GET 200` dua baris warisan bernilai 0, empat baris lain sama dengan V6 | `L12-revisi-nolkan-semua-tersimpan` |
| L13 | AC-3 | **Simulasi** `route.fulfill` hanya pada `GET` rincian (`lockedMonths` [1,2,3]), karena seluruh periode 2031 Terbuka di DB dev: sel Jan–Mar mati di setiap baris, Apr–Des hidup, catatan "Bulan Jan–Mar terkunci: nilainya harus sama dengan versi berlaku."; tidak disimpan | `L13-simulasi-bulan-tertutup-terkunci` |
| L14 | AC-7 | Dua baris warisan dihapus di penyunting → `200` "… disimpan: 4 baris."; `GET 200` sama dengan baris V6 tanpa akun alokasi | — |
| L15 | AC-7 | Unggah CSV tanpa akun alokasi → `200` "… disimpan: 4 baris (impor CSV)." di toast; grid 4 baris; `GET 200` sama | `L15-regresi-unggah-csv-200`, berkas `L15-anggaran_2031_v7-tanpa-alokasi.csv` |
| L16 | AC-7 | Ajukan → `200` "Anggaran 2031 versi 7 diajukan."; jejak "Putaran 1 Berjalan"; Tarik hidup, Setujui/Tolak mati bagi pengaju | `L16-regresi-ajukan-200-jejak` |
| L17 | AC-7 | Tarik → `200` "Anggaran 2031 versi 7 ditarik kembali ke Draft." | — |
| L18 | pembersihan | Hapus V7 dari layar → `200` "Anggaran 2031 versi 7 dihapus."; `GET 200` 2031 = V6 Disetujui + V1–V5 Digantikan, tanpa versi dalam proses | `L18-sesudah-hapus-v7-daftar` |
| L20 | AC-5, AC-7 | Alokasi Biaya PT MMC (nyata, terkunci `JA`): Proses Alokasi tampil; wilayah Akun Alokasi berisi catatan "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti.", 5-2004/5-2005 sebagai teks, 0 pemilih, 0 tombol Simpan — `PUT` tidak dapat dikirim dari layar nyata | `L19-regresi-proses-alokasi`, `L20-akun-alokasi-terkunci` |
| L21 | AC-5 | **Simulasi** hanya `GET /settings` (`isLocked=false`) agar pemilih tampil; `PUT` **nyata** dengan 5-1001 (sudah dianggarkan) → backend `409` "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti." (`VAL-ALC-15` mendahului `VAL-ALC-14`) tampil utuh di kotak galat; `GET 200` pengaturan tetap 5-2004/5-2005 | `L21-simulasi-buka-kunci-put-nyata-409` |
| L22 | AC-5 | **Simulasi** `PUT` `409` berteks `VAL-ALC-14` ("Akun 5-1001 Beban Obat dan Alat Kesehatan sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai.") → tampil utuh; 1 permintaan tertahan di peramban, tidak sampai backend | `L22-simulasi-409-val-alc-14`, `L23-regresi-klasifikasi-unit-simulasi-terbuka` |
| L24 | AC-7 | Simulasi dilepas, muat ulang → keadaan nyata kembali (terkunci, tanpa tombol Simpan) | `L24-akun-alokasi-sesudah-simulasi` |
| L25 | pembersihan | Hapus `F213` dari layar (`02-hapus-f213.mjs`, 09.02 WIB): modal "Hapus Anggaran? Anggaran 2026 · Versi 3 akan dihapus beserta seluruh barisnya. …" → `DELETE` `200` "Anggaran 2026 versi 3 dihapus."; `GET` rincian `404`; `GET 200` daftar 2026 = V2 Disetujui + V1 Digantikan | `L25-hapus-f213-daftar-sesudah`, `02-hapus-f213.json` |

Permintaan mutasi putaran 3: submit `422`, lines `400`, import `400` (F213); revise `201`, lines `400`/`400`/`200`/`200`, import
`400`/`200`, submit `200`, withdraw `200`, delete `200` (2031 V7); settings `409` (nyata, L21) dan `409` (simulasi, L22). Galat konsol
hanya status `4xx` yang diharapkan di atas dan 19 galat CSP foto profil (`api-dev`, bawaan lingkungan); nol `pageerror`.

**Putaran yang gagal (dicatat apa adanya).**
1. Putaran 1 (08.39–08.43 WIB, arsip `putaran1/`): 17 `PASS`, 3 `FAIL`.
   - `ERR-A`: skrip mencari pilihan unit lewat kode "CC-MMC-00004", padahal label pilihan unit di penyunting hanya nama. Blok A
     berhenti sesudah L03. Skrip dibetulkan agar memilih "Pusat Biaya Unit Perawatan Intensif".
   - L12: simpan `200` dan isi benar, tetapi asersi toast sukses gagal. Toast "Baris Tersimpan" ditambahkan di penyunting lalu halaman
     pindah ke Rincian, sehingga toast itu ikut hilang (perilaku sejak `bb485f929e`, 1 Desember 2026; bagian 8). Asersi toast dibuang
     dari syarat lulus; isi dibuktikan lewat `GET`.
   - L02: `422` dan pesannya benar, tetapi kotak merah tidak berisi pesan dan toast sudah hilang saat dibaca. Ini **temuan** AC-4
     (bagian 1).
2. Ulang blok A (08.45–08.46 WIB, arsip `putaran2-blokA/`): 6 `PASS`, 1 `FAIL`. L02 dipecah: toast dibaca segera (`PASS`), lalu L02b
   kotak menetap (`FAIL`, isi hanya "Kembali ke Daftar Anggaran"). Temuan dikonfirmasi, lalu ditanyakan ke Rizki (bagian 4).
3. Putaran 3 (penuh, sesudah perbaikan): 23/23 `PASS`.

## 7. Acceptance criteria

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Simpan baris baru akun alokasi → galat `18a` utuh di baris itu; Muat Ulang baris lama tetap (`F212` layar) | Terpenuhi — memakai Draft `F213` (baris 3–9 sudah berakun alokasi + baris baru 10) | L04, L05 |
| AC-2 CSV berakun alokasi → "Baris {n} kolom Kode Akun: …" utuh; tidak ada baris tersimpan (`F212` CSV) | Terpenuhi | L06 |
| AC-3 Revisi berbaris warisan → `18b` bulan Terbuka pertama; dinolkan → tersimpan; sel bulan tertutup terkunci (`F214`) | Terpenuhi — data nyata 2031 V6 → V7; sel tertutup lewat simulasi `GET` karena 12 periode 2031 Terbuka | L08–L13 |
| AC-4 Ajukan → `422` lima label lalu "dan {x} baris lain" utuh; status tetap Draft (`F213`) | Terpenuhi **sesudah fallback** (bagian 3.1, pilihan Rizki) | L02, L02b |
| AC-5 Pengaturan Akun Alokasi → `409` utuh, pengaturan tetap (`F215`) | Terpenuhi sesuai klausul kartu — badan hukum terkunci `JA`, sehingga layar nyata hanya menampilkan catatan terkunci; `VAL-ALC-15` dari backend nyata tampil utuh (L21); teks `VAL-ALC-14` lewat simulasi (L22); jalur `409` baris anggaran di backend `SOURCE VERIFIED` mengikuti `BE-ACC-FIN-015-02` | L20, L21, L22 |
| AC-6 Pemilih akun tetap menawarkan akun alokasi | Terpenuhi | L03 |
| AC-7 Regresi simpan, CSV, Ajukan, revisi tanpa akun alokasi; Rincian berputaran; Pengaturan Akun Alokasi tampil sama | Terpenuhi — Setujui tidak dijalankan (bagian 8) | L07, L08, L14–L18, L20, L24 |
| AC-8 Fallback hanya berkas butir 3; `npx eslint` dan `npm run lint` nol galat; rute `200` | Terpenuhi — satu berkas view penampil galat | Bagian 3.1, 6 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini; roadmap dan traceability 15 Desember 2026 |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Wewenang UI | Rupa kotak galat mengikuti kotak versi usang di layar yang sama (pilihan Rizki 15 Desember 2026); nol keputusan UI baru |
| Setujui tidak dijalankan | Menyetujui revisi uji akan meninggalkan 2031 V7 Disetujui permanen dan menggantikan V6 (`F214` permanen). Alasan yang sama dipakai `BE-ACC-FIN-015-02`. Jalur Setujui tidak disentuh task ini; tombol per tingkat diperiksa di L16 |
| Temuan di luar lingkup (tidak diubah) | (1) Kotak info "Anggaran Tidak Ditemukan" di `budget-detail-view.jsx` juga memberi `message` sekaligus tombol anak, sehingga kalimat "Data rincian anggaran tidak tersedia atau sudah dihapus." terbuang; judulnya tetap tampil. (2) Toast sukses "Baris Tersimpan" di penyunting hilang karena halaman langsung pindah ke Rincian (sejak `bb485f929e`). Keduanya bukan pesan penjagaan akun alokasi, sehingga hanya dicatat untuk Rizki |
| Akar perilaku | `InformationAlert` merender `children || message`. Layar lain yang memberi keduanya akan kehilangan pesan yang sama. Base component di luar wewenang kartu |
| Dependency backend | Tidak ada delta kontrak |
| Data uji | `F213` (Anggaran 2026 v3 Draft) **dihapus** lewat layar sesudah uji selesai (izin 14 Desember 2026). Revisi uji 2031 V7 dibuat dan dihapus lewat layar di putaran 1 dan putaran 3; 2031 tetap V6 Disetujui tanpa versi dalam proses. Pengaturan alokasi tidak berubah (5-2004/5-2005, terkunci). Nol SQL, nol perubahan role-access. Simulasi peramban: `lockedMonths` (L13), `isLocked=false` pada `GET` (L21), `PUT` `409` `VAL-ALC-14` (L22) |
| Status Git frontend | Satu berkas (bagian 3.1) di-commit `cd1014763` di `RizkiV2` dan di-push 15 Desember 2026. Tidak ada berkas lain di working tree |
| Langkah Rizki | Merge ke integration |
| Langkah berikutnya | ACC-FIN-015 tuntas di sisi task roadmap (BE-015-01, FE-015-01, BE-015-02, FE-015-02) |
