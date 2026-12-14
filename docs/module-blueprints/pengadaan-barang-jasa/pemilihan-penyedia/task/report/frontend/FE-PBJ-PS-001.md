# Laporan Perubahan Frontend — `FE-PBJ-PS-001`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-001` |
| Judul | Menu dan Pengaturan pemilihan |
| Slice | Gelombang 1 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Layar `FE-PBJ-PS-12`, `-13`, `-14`; menu "Pengaturan Pengadaan"; `PBJ-FE-001`, `PBJ-FE-003`, `PBJ-FE-004`; `PBJ-DEC-069` (metode contoh), `PBJ-DEC-079` (dokumen tertutup harga); `UAT-PS-01`, `UAT-PS-02` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Master Data, `-PERM` bagian 2, `-STATE`, `-VAL`); `03-frontend-architecture.md` bagian 3 |
| Wewenang UI | `PBJ-FE-001` nama menu SOURCE (label submenu usulan sampai `PBJ-OQ-038`), `PBJ-FE-004` standar layar daftar, `PBJ-FE-003` invariant; rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `BE-PBJ-PS-002` ✅ |
| Klasifikasi | `MEDIUM` — 3 layar, 1 hook, 1 service, konstanta, badge, menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan sesuai saran anda", 30 November 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `d8e6d370e` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `66be13b6` (branch `sukmagp`) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — seluruh acceptance criteria terbukti di layar; `npm run build` pengguna `PASS` 2 Desember 2026 |

---

## 1. Keadaan yang ditemukan di awal

Backend master pemilihan penyedia sudah lengkap (`BE-PBJ-PS-002` ✅). Ada tiga master dengan sembilan endpoint masing-masing: metode pengadaan, jenis dokumen paket, dan dokumen wajib paket. Frontend belum punya satu pun berkasnya, sehingga:

- metode contoh dari seeder (`PENUNJUKAN_LANGSUNG_CONTOH`, `PEMBANDINGAN_PENAWARAN_CONTOH`) hanya bisa diganti nilai SOP lewat API langsung;
- jenis dokumen paket dan aturan dokumen wajibnya tidak bisa diatur dari layar.

---

## 2. Proses bisnis dari sisi pengguna

Tiga layar ini adalah pengaturan yang harus beres sebelum paket pengadaan disusun.

1. **Metode Pengadaan (`-12`).** Admin pengadaan mengganti metode contoh dengan metode SOP. Rentang HPS berlaku `batas bawah < HPS ≤ batas atas`, dan batas yang kosong berarti tanpa batas. Rentang metode aktif tidak boleh tumpang tindih. Urutannya mengikuti `UAT-PS-01`:
   1. Buat metode SOP dengan kotak "Langsung aktifkan" dikosongkan.
   2. Nonaktifkan metode contoh.
   3. Aktifkan metode SOP.

   Contoh: metode baru "sampai Rp 1.000" yang langsung diaktifkan ditolak server dengan pesan "Rentang HPS sampai Rp 1.000 tumpang tindih dengan metode aktif Penunjukan Langsung (contoh) (sampai Rp 50.000.000). Nonaktifkan salah satunya atau ubah rentangnya."
2. **Jenis Dokumen Paket (`-13`).** Admin mencatat jenis dokumen per tahap: Persiapan, Penawaran, atau Negosiasi. Jenis yang memuat harga ditandai **tertutup harga**, misalnya Dasar HPS atau Surat Penawaran Harga, sehingga berkasnya hanya terbuka bagi pengguna berizin harga (`PBJ-DEC-079`). Kode jenis menjadi kategori lampiran paket, sehingga server menolak penggantian kode setelah ada lampiran berkategori itu.
3. **Dokumen Wajib Paket (`-14`).** Admin menetapkan dokumen yang wajib dilampirkan, untuk satu metode **atau** satu jenis pengadaan, tidak keduanya. Contohnya KAK/TOR untuk jenis Jasa, atau Dasar HPS untuk metode Penunjukan Langsung. Paket yang belum melengkapi dokumen wajib tidak dapat diajukan persiapannya.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`vendor-document-type-view.jsx` dan `category-document-requirement-view.jsx` (rujukan visual Pengaturan Pengadaan); `use-vendor-master-data.jsx`, `use-procurement-document-list.jsx`, `use-procurement-action.jsx`; `procurement-list-filter.jsx`; `procurement-constants.jsx`; `procurement-utils.jsx`; `procurement-status-badge.jsx`; `menu-items.jsx`; base component `base-form-control.jsx`, `base-checkbox-card.jsx`, `filter-select.jsx`; backend `ProcurementSourcingMasterDtos.cs`, `ProcurementMethodService.cs`, `ProcurementPackageDocumentTypeService.cs`, `ProcurementPackageDocumentRequirementService.cs`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Tiga butir di "Pengaturan Pengadaan": Metode Pengadaan, Jenis Dokumen Paket, Dokumen Wajib Paket; masing-masing ber-`requiredPermission` `Read` pada resource-nya; ikon memakai impor yang sudah ada |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint (3), route (3), izin pemilihan penyedia (8 resource, termasuk lima resource transaksi untuk task berikutnya), `PACKAGE_STATUS`, `RFQ_STATUS`, `AWARD_STATUS`, `SOURCING_DOCUMENT_TYPES`, `PACKAGE_DOCUMENT_STAGE_LABELS` |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | Diubah | `kind` `package`, `rfq`, `award` |
| `src/lib/services/corporate/procurement/sourcing-master-data-service.js` | Baru | `filters/metadata`, `summary`, daftar, `POST`, `PUT`, `PATCH status`, `DELETE` untuk tiga master lewat `InstanceAxios` |
| `src/lib/hooks/corporate/procurement/use-sourcing-master-data.jsx` | Baru | Controller layar: daftar bersaringan, ringkasan, pilihan dari metadata, editor, validasi ringan metode, aturan "metode **atau** jenis pengadaan", simpan/ubah status/hapus |
| `src/components/view/corporate/procurement/settings/procurement-method-view.jsx` | Baru | Layar `-12` |
| `src/components/view/corporate/procurement/settings/package-document-type-view.jsx` | Baru | Layar `-13` |
| `src/components/view/corporate/procurement/settings/package-document-requirement-view.jsx` | Baru | Layar `-14` |
| `src/app/corporate/procurement/settings/procurement-methods/page.jsx` | Baru | Entry point dan `metadata` |
| `src/app/corporate/procurement/settings/package-document-types/page.jsx` | Baru | Entry point dan `metadata` |
| `src/app/corporate/procurement/settings/package-document-requirements/page.jsx` | Baru | Entry point dan `metadata` |

Tidak ada stylesheet baru; seluruh kelas berasal dari `procurement.module.css` dan `base-data-components.module.css`.

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan modul Pengadaan lain: `page.jsx` → view → hook → service `InstanceAxios`. Konstanta ada di `procurement-constants.jsx`.
- Tidak ada Redux slice baru.
- Deviasi dari standar master data (`<FEATURE>_CONFIG`, sembilan thunk Redux, halaman detail) sama dengan `FE-PBJ-001` dan `FE-PBJ-VD-001`, dan dipertahankan dengan sengaja. Kartu task mewajibkan pola master `settings/*` Pengadaan, yaitu editor sebaris di atas daftar.
- Hook `useSourcingMasterData(kind)` melayani tiga master, mengikuti `useVendorMasterData(kind)`; bukan factory generik lintas modul.

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Judul halaman | `REUSE` | `Hero` tanpa tombol (`PBJ-FE-004`) |
| Kartu ringkasan | `REUSE` | `SummaryGrid` |
| Saringan, cari, atur ulang, jumlah baris | `REUSE` | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl` |
| Tombol tambah | `REUSE` | `BaseButton variant="primary"` di `actions` `DataFilter` |
| Tabel dan paginasi | `REUSE` | `DataTable` + `Pagination` |
| Label status | `REUSE` | `StatusBadge` |
| Konfirmasi hapus, notifikasi, galat, akses ditolak | `REUSE` | `ConfirmModal`, `ToastStack` lewat `useProcurementAction`, `InformationAlert`, `AccessDeniedGate` |
| Isian form | `REUSE` | `BaseTextField`, `BaseInputField type="number"`, `BaseTextAreaField`, `BaseSelectField`, `BaseCheckboxField` |
| Editor sebaris di atas daftar | `COMPOSE` | `section.card` + `cardTitle` + `formGrid` + `actionRow`, sama dengan `vendor-document-type-view.jsx` |
| Sel gabungan (kode + nama + keterangan; target + cakupan; jumlah penawaran + evaluasi teknis) | `COMPOSE` | `codeBadge` + teks + `styles.muted` |

Pilihan untuk elemen bukan `REUSE`:

1. **Editor sebaris.**
   1. `COMPOSE` kartu editor di atas daftar **(rekomendasi)** — konsisten dengan enam layar Pengaturan Pengadaan yang sudah ada; tanpa CSS baru.
   2. Halaman editor terpisah — tiga layar ini jadi berbeda pola dari tetangganya; biaya sedang.
2. **Sel gabungan.**
   1. `COMPOSE` beberapa informasi dalam satu sel **(rekomendasi)** — kolom Aksi muat satu baris pada lebar 1600 px.
   2. Satu kolom per informasi — dicoba lebih dulu. Hasilnya: `-12` (8 kolom) membuat tabel bergulir menyamping karena kode `PENUNJUKAN_LANGSUNG_CONTOH`, dan tombol Aksi `-14` terbungkus dua baris.

`UI GATE: PASS` — tidak ada elemen `NEW`; tidak ada `EXTEND` yang mengubah perilaku bawaan base component.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | `DataTable loading` "Mengambil …"; `SummaryGrid loading` sebelum ringkasan pertama |
| Kosong | "Belum ada metode pada saringan ini." / "Belum ada jenis dokumen paket pada saringan ini." / "Belum ada dokumen wajib pada saringan ini." beserta saran tindakannya |
| Gagal muat | `InformationAlert` danger berisi pesan server + "Coba muat ulang halaman." |
| Akses ditolak | `AccessDeniedGate` "Akses Ditolak" (403 dari daftar) |
| Isian wajib kosong | "Lengkapi isian bertanda bintang." tanpa request |
| Rentang HPS salah | Di layar, tanpa request, teks sama dengan pesan `ProcurementMethodService`: "Batas bawah HPS tidak boleh negatif.", "Batas atas HPS harus lebih dari 0.", "Batas bawah HPS harus lebih kecil dari batas atas HPS.", "Jumlah minimum penawaran harus 1 sampai 10." |
| Metode dan jenis pengadaan sama-sama diisi atau kosong | Memilih salah satu mengosongkan yang lain; simpan tanpa keduanya → "Pilih salah satu: metode pengadaan atau jenis pengadaan." tanpa request |
| Tolakan server (409/400/422) | Pesan server tampil apa adanya: di kartu editor saat simpan, dan di toast ("Status gagal diubah", "Data tidak dapat dihapus") saat ubah status atau hapus |
| Pengiriman ganda | Tombol Simpan ber-`loading`; tombol ubah status nonaktif selama aksi berjalan |
| Hanya baca | Tanpa izin `Create`/`Update`/`Delete`, tombol tambah, Ubah, ubah status, dan Hapus tidak tampil; server tetap menjaga (`PBJ-FE-003`) |
| Pilihan nonaktif di form | Pilihan form hanya yang aktif, ditambah nilai yang sedang terpilih |

---

## 5. Endpoint yang dikonsumsi

Base `api/v1/corporate/procurement-management/master-data`. Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat.

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Metode pengadaan | `GET /procurement-methods` (`search`, `isActive`, `isSample`, `requiresTechnicalEvaluation`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize`) | daftar `-12` | `ProcurementMethod : Read` |
| | `GET /procurement-methods/summary` (`total`, `active`, `activeSample`, `requiresTechnicalEvaluation`) | ringkasan `-12` | `… : Read` |
| | `POST`, `PUT /{id}` (`code`, `name`, `minHpsAmount`, `maxHpsAmount`, `minimumQuotationCount`, `requiresTechnicalEvaluation`, `description`, `isActive`) | editor `-12` | `… : Create` / `Update` |
| | `PATCH /{id}/status`, `DELETE /{id}` | aksi baris `-12` | `… : Update` / `Delete` |
| Jenis dokumen paket | `GET /package-document-types/filters/metadata` (`stageOptions`) | pilihan tahap `-13` | `ProcurementPackageDocumentType : Read` |
| | `GET /package-document-types` (`stage`, `isPriceSensitive`, saringan baku), `GET /summary` | daftar dan ringkasan `-13` | `… : Read` |
| | `POST`, `PUT /{id}` (`code`, `name`, `stage`, `isPriceSensitive`, `isActive`), `PATCH /{id}/status`, `DELETE /{id}` | editor dan aksi baris `-13` | `… : Create` / `Update` / `Delete` |
| Dokumen wajib paket | `GET /package-document-requirements/filters/metadata` (`scopeOptions`, `documentTypeOptions`, `methodOptions`, `procurementTypeOptions`) | pilihan form dan saringan `-14` | `ProcurementPackageDocumentRequirement : Read` |
| | `GET /package-document-requirements` (`documentTypeId`, `scope`, saringan baku), `GET /summary` | daftar dan ringkasan `-14` | `… : Read` |
| | `POST`, `PUT /{id}` (`documentTypeId`, `methodId`, `procurementTypeId`, `isActive`), `PATCH /{id}/status`, `DELETE /{id}` | editor dan aksi baris `-14` | `… : Create` / `Update` / `Delete` |

`GET /options` dan `GET /{id}` tidak dipanggil: pilihan diambil dari `filters/metadata`, dan editor diisi dari baris daftar.

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | **Cakupan yang dipindah.** Kartu task memuat butir menu "4. Persiapan Pengadaan", "6. Penawaran & Pemilihan Penyedia", "Persetujuan Paket" (menu 11), dan lima service transaksi (`package-service.js`, `rfq-service.js`, `quotation-service.js`, `technical-evaluation-service.js`, `award-service.js`). Semuanya **tidak** dibuat di task ini; masing-masing dibuat oleh task yang pertama membuat layarnya (`FE-PBJ-PS-002`..`006`) | Rutenya belum ada, sehingga butir menu akan berujung 404, dan service tanpa pemakai tidak dapat diuji. Konstanta izin, status, dan jenis dokumen untuk kelima resource itu sudah tersedia. Acceptance criteria (1)–(5) tidak bergantung pada bagian yang dipindah. Pemilik roadmap perlu mencatat pemindahan ini |
| F-2 | Metode dan dokumen wajib baru punya kotak "Langsung aktifkan" (bawaan tercentang), hanya di mode tambah | Tanpa kotak ini, admin tidak dapat menyiapkan metode SOP dalam keadaan nonaktif ketika metode contoh masih aktif. Server menolak setiap metode aktif yang rentangnya tumpang tindih, sehingga langkah `UAT-PS-01` tidak dapat dijalankan. Ubah status setelahnya lewat tombol Aktifkan/Nonaktifkan |
| F-3 | Saringan metode dan jenis pengadaan di `-14` tidak ditampilkan, walau didukung server | Delapan kontrol membuat label terpotong ("Semua …"); kotak cari server sudah mencakup kode dan nama metode serta jenis pengadaan (`ProcurementPackageDocumentRequirementService` baris 109–116) |
| F-4 | Rentang HPS ditulis "Sampai Rp X", "Di atas Rp X", "Di atas Rp A sampai Rp B", atau "Tanpa batas" | Mengikuti makna `batas bawah < HPS ≤ batas atas` dan gaya pesan server; tulisan awal "Rp 0 – Rp X" menyesatkan untuk batas bawah kosong |
| F-5 | Label menu tiga butir Pengaturan adalah label usulan | Sesuai roadmap; pemetaan final submenu SOURCE adalah `FE-PBJ-PS-008` (`PBJ-OQ-038`) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dari repository frontend dan backend `https://localhost:7184` (build pengguna 16.21, sudah memuat `BE-PBJ-PS-002`), dengan database `QuilvianNewDevSukma`. Skrip ada di scratchpad sesi:

- `ps001_pw.cjs` — SuperAdmin, CRUD;
- `ps001_pw2.cjs` — aktor non-SuperAdmin;
- `ps001_fx.py` — fixture aktor;
- `ps001_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS001-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 11 berkas yang diubah | exit 0, 0 error, 0 warning | `PASS` | keluaran perintah |
| Grep anti-regresi (warna hex/`rgb(`, `style={{`, elemen mentah `button`/`table`/`select`/`input`, impor `axios` langsung) pada view, hook, service baru | 0 temuan | `PASS` | keluaran perintah |
| `npm run build` (pengguna, 2 Desember 2026) | Berhasil; `.next/BUILD_ID` 2 Desember 2026 09.31, lebih baru dari seluruh berkas task; rute `settings/procurement-methods`, `package-document-types`, `package-document-requirements` ada di keluaran build | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/server/app/corporate/procurement/settings/` |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy: test baru tidak wajib; tidak ada logika murni baru di luar hook layar` | `NOT RUN` | — |
| `S1` `-12` termuat: `GET /summary` 200 (`total` 2, `activeSample` 2), dua metode contoh bertanda "Contoh dari sistem", tiga butir menu tampil | Sesuai | `PASS` | `PS001-S1-metode.png` |
| `S2` Batas bawah 10, batas atas 5 → "Batas bawah HPS harus lebih kecil dari batas atas HPS." tanpa request | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S3` Metode aktif "sampai Rp 1.000" → server menolak; pesan tumpang tindih tampil di kartu editor, editor tetap terbuka | Sesuai | `PASS` | `PS001-S3-tumpang-tindih.png` |
| `S4` Kotak "Langsung aktifkan" dikosongkan → tersimpan, baris "Sampai Rp 1.000 · Minimal 1 penawaran · Nonaktif" | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S5` Ubah nama → "Perubahan tersimpan.", daftar dimuat ulang | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S6` Aktifkan metode tumpang tindih → toast "Status gagal diubah" + pesan server | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S7` Saringan "Nilai SOP" → request `isSample=false`; metode contoh hilang dari daftar | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S8` `-13` tambah jenis tahap Penawaran, tertutup harga → baris "Penawaran · Tertutup harga · Aktif" | Sesuai | `PASS` | `PS001-S8-jenis-dokumen.png` |
| `S9` `-14` simpan tanpa metode/jenis → "Pilih salah satu: metode pengadaan atau jenis pengadaan."; pilih metode lalu jenis pengadaan → metode kembali "Pilih metode" | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S10` Simpan aturan per jenis pengadaan → baris "… Penawaran · tertutup harga · ASSET Aset · Per jenis pengadaan · Aktif" | Sesuai | `PASS` | `PS001-S10-dokumen-wajib.png` |
| `S11` Hapus jenis dokumen yang masih diwajibkan → toast "Data tidak dapat dihapus" + "… masih tercatat sebagai dokumen wajib paket. Hapus dokumen wajibnya, atau nonaktifkan jenis ini saja."; baris tetap ada | Sesuai | `PASS` | `ps001.pw.results.json` |
| `S12` Hapus aturan, jenis dokumen, dan metode uji lewat `ConfirmModal` → baris hilang | Sesuai | `PASS` | `ps001.pw.results.json` |
| `U1` Aktor `ro` (`ProcurementMethod : Read` saja): dari empat tautan Pengaturan yang diperiksa hanya Metode Pengadaan tampil | Sesuai | `PASS` | `ps001.pw2.results.json` |
| `U2` `-12` oleh `ro`: 2 baris tampil, 0 tombol tambah/Ubah/ubah status/Hapus | Sesuai | `PASS` | `PS001-U2-readonly.png` |
| `U3` `-13` lewat URL langsung oleh `ro` → "Akses Ditolak" | Sesuai | `PASS` | `PS001-U3-denied.png` |
| `U4` Aktor `none` (`ProcurementItem : Read` saja): tiga butir baru tersembunyi, Katalog Barang/Jasa tampil | Sesuai | `PASS` | `ps001.pw2.results.json` |
| `U5` `-14` lewat URL langsung oleh `none` → "Akses Ditolak" | Sesuai | `PASS` | `ps001.pw2.results.json` |

Total hasil terakhir per skenario: **17/17 `PASS`** (`S1`..`S12` run `043765`, `U1`..`U5` run `20261130195247`).

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 | Berhenti di login | `next dev` basi: `GET /login 404`, `TypeError: adapterFn is not a function` | Dev server dihentikan, `.next/dev` dihapus, dev server dinyalakan ulang |
| 2 | Berhenti di `S1` | Skrip: selektor `main` tidak ada di layout | Diganti `body` |
| 3 | 10/12 | Skrip: judul `SummaryGrid` dibaca `innerText` (kapital oleh CSS); teks pemicu select ikut ikon "▾". **Temuan layar:** tabel `-12` bergulir menyamping pada 1600 px, rentang "Rp 0 – Rp 1.000" menyesatkan, baris filter `-14` terpotong, tombol Aksi `-14` terbungkus | Asersi diperbaiki; kolom `-12` dan `-14` digabung (F-3, F-4), teks rentang diperbaiki |
| 4, 5 | 12/12 | — | Kolom Aksi `-12` dilebarkan; uji ulang |
| 6 | 12/12 | Tangkapan `S1` jalan 5 menampilkan ringkasan 0 karena diambil sebelum `/summary` selesai | Asersi `S1` kini menunggu `/summary` 200 dan memeriksa angkanya |
| 7 (`ro`, `none`) | 5/5 | — | — |

Uji manual: `PASS`.

**Tidak dijalankan:**

- Tes unit baru (opsional menurut `test-policy.md`).
- Uji pada lebar layar selain 1600 px.
- `UAT-PS-02` versi "metode sudah dipakai paket": tidak ada paket uji yang memakai metode uji. Jalur layarnya sama dengan `S11`, yaitu toast "Data tidak dapat dihapus" berisi pesan server. Pesan server untuk kasus paket adalah "Metode ini tidak dapat dihapus karena sudah dipakai paket pengadaan. Nonaktifkan saja bila tidak dipakai lagi." (`ProcurementMethodService.DeleteAsync`).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Butir menu tampil hanya bagi pemegang izin baca masing-masing | Terpenuhi untuk tiga butir Pengaturan | `S1` (SuperAdmin 3/3), `U1` (`ro` 1/3), `U4` (`none` 0/3). Butir menu 4, 6, 11 dipindah (F-1) |
| (2) Tiga master CRUD dengan baris filter `PBJ-FE-004` | Terpenuhi | `S2`..`S12`; baris filter satu baris di ketiga layar (tangkapan `S1`, `S8`, `S10`) |
| (3) `-12` menolak rentang tumpang tindih dengan pesan dari server | Terpenuhi | `S3`, `S6` |
| (4) `-14` memaksa pilih metode **atau** jenis pengadaan | Terpenuhi | `S9`, `S10` |
| (5) Hapus master terpakai menampilkan "sudah dipakai, nonaktifkan saja" (`UAT-PS-02`) | Terpenuhi | `S11` (pesan server tampil apa adanya) |
| Verifikasi roadmap: lint, build, Playwright | Lint, build pengguna, dan Playwright `PASS` | Bagian 6 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Simpan yang ditolak server menampilkan pesan yang sama dua kali: di kartu editor dan di toast "Tindakan gagal". Perilaku ini sama dengan layar Pengaturan vendor (`useProcurementAction`), sehingga tidak diubah |
| Masalah yang diketahui | F-1: butir menu 6, 11 dan empat service transaksi belum ada sampai `FE-PBJ-PS-003`..`006`. Butir menu 4 dan `package-service.js` sudah dikerjakan di `FE-PBJ-PS-002` (2 Desember 2026) |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — `git status --short` frontend hanya memuat 11 entri milik task ini |
| Data uji | Master uji berkode `TPS001_*` (5 run): metode, jenis dokumen, dan aturan dihapus lunak lewat layar; SELECT memastikan 0 baris aktif di ketiga tabel. Fixture `TEST-PBJ PS001` run `20261130195247` dibersihkan dengan `ps001_cleanup.py apply` atas izin pembersihan data uji 30 November 2026: 2 policy, 2 pegawai, 2 jabatan, 1 unit dihapus lunak (kode diberi akhiran `-DEL-<run>`), 2 akun dinonaktifkan dan dikunci |
| Interupsi | Pemadatan konteks sesi; dilanjutkan dari hook dan service yang sudah ada tanpa menulis ulang |
| Langkah berikutnya | Selesai 2 Desember 2026 sesudah build pengguna. `FE-PBJ-PS-002` (daftar, buat, detail paket, butir menu 4, `package-service.js`) juga ✅ |
| Status Git | `git status --short` (frontend): `M` `procurement-status-badge.jsx`, `procurement-constants.jsx`, `menu-items.jsx`; `??` tiga folder rute `settings/`, tiga view `settings/`, `use-sourcing-master-data.jsx`, `sourcing-master-data-service.js`. Tidak ada stage/commit/push |
