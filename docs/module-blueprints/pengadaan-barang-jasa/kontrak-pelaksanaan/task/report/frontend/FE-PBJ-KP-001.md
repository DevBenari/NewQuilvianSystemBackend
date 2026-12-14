# Laporan Perubahan Frontend — `FE-PBJ-KP-001`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-001` |
| Judul | Pengaturan Aturan SPK/Kontrak |
| Slice | Gelombang 1, blok 1 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 1, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-16`; butir menu "Aturan SPK/Kontrak" di Pengaturan Pengadaan (`03-frontend-architecture.md` bagian 3); `PBJ-DEC-112` (aturan SPK/Kontrak), `PBJ-OQ-042` (aturan contoh wajib diganti SOP); `UAT-KP-01`; `NFR-KP-003` |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract Type Rule, `PBJ-KP-PERM` bagian 2, `PBJ-KP-VAL` bagian 2 |
| Wewenang UI | `PBJ-FE-004` standar layar daftar; `PBJ-FE-003` invariant (tombol tersembunyi bukan pengganti cek server); nama butir menu dari peta menu bagian 3; rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `BE-PBJ-KP-002` ✅ |
| Klasifikasi | `MEDIUM` — 1 layar daftar dengan editor, 1 hook, 1 service, konstanta, 1 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 9 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `2419b256c` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `02e8deff` (branch `sukmagp`; perubahan `BE-PBJ-KP-009`..`011` belum di-commit pengguna, tidak menyentuh master aturan) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(5) terbukti di layar (uji Playwright 15/15 `PASS`), ESLint berkas task dan `lint:errors` seluruh repository exit 0; `npm run build` pengguna `PASS` 9 Desember 2026 (`.next/BUILD_ID` 14.28, lebih baru dari seluruh berkas task; rute `settings/contract-type-rules` ada di keluaran build) |

---

## 1. Keadaan yang ditemukan di awal

Backend master aturan SPK/Kontrak sudah lengkap (`BE-PBJ-KP-002` ✅): sembilan endpoint baku di
`ProcurementContractTypeRulesController`, izin `ProcurementContractTypeRule : Read, Create, Update, Delete` sudah terdaftar
(4 aksi aktif di `SysActionAccess`). Frontend belum punya satu pun berkasnya: `grep -rn "contract-type-rule\|ContractTypeRule"`
pada `src/` tidak menemukan apa-apa.

Akibatnya dua aturan contoh dari seeder hanya bisa diganti lewat API langsung:

| Kode | Nama | Berlaku untuk | Jenis | Status awal |
| --- | --- | --- | --- | --- |
| `SPK_CONTOH` | SPK (contoh) | Semua metode, nilai sampai Rp 50.000.000 | SPK | Aktif |
| `KONTRAK_CONTOH` | Kontrak (contoh) | Semua metode, nilai di atas Rp 50.000.000 | Kontrak | Aktif |

---

## 2. Proses bisnis dari sisi pengguna

Layar ini dipakai Manajer Pengadaan (atau admin yang diberi izin) sebelum kontrak pertama dibuat. Aturan menentukan dokumen
pengikat untuk paket "Sudah dipesan": **SPK** atau **Kontrak**, menurut metode pengadaan dan nilai kontrak termasuk PPN.

Aturan berlaku bila `batas bawah < nilai ≤ batas atas`; batas yang kosong berarti tanpa batas di sisi itu. Saat kontrak dibuat,
aturan aktif khusus metode paket dipakai lebih dulu; bila tidak ada, aturan umum (semua metode).

Langkah mengganti aturan contoh dengan aturan SOP (`UAT-KP-01`):

1. Buka **Pengadaan Barang & Jasa → Pengaturan Pengadaan → Aturan SPK/Kontrak**. Aturan contoh bertanda **Contoh**, dan kartu
   ringkasan "Contoh Aktif (ganti SOP)" menunjukkan berapa yang masih aktif.
2. Klik **+ Tambah Aturan**, isi kode, nama, jenis dokumen, metode (kosongkan untuk semua metode), dan rentang nilai.
   Kosongkan kotak **Langsung aktifkan** supaya aturan tersimpan nonaktif lebih dulu. Contoh: "SPK SOP", semua metode, sampai
   Rp 100.000.000; lalu "Kontrak SOP", semua metode, di atas Rp 100.000.000.
3. Klik **Nonaktifkan** pada kedua aturan contoh.
4. Klik **Aktifkan** pada kedua aturan SOP.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Rentang aturan aktif bermetode sama tumpang tindih | Server menolak (409) dan pesannya menyebut aturan yang bentrok, misalnya "Rentang nilai sampai Rp 100.000.000 tumpang tindih dengan aturan aktif SPK (contoh) (sampai Rp 50.000.000) untuk semua metode. Nonaktifkan salah satunya atau ubah rentangnya." |
| Batas bawah ≥ batas atas, batas negatif, kode berisi spasi | Ditolak di form sebelum dikirim, dengan kalimat yang sama dengan pesan server |
| Aturan sudah dipakai kontrak lalu dihapus | Server menolak (400 `PBJ-VAL-071`); toast "Data tidak dapat dihapus" berisi "Aturan ini tidak dapat dihapus karena sudah dipakai kontrak. Nonaktifkan saja bila tidak dipakai lagi." |
| Pengguna hanya punya izin baca | Daftar tampil tanpa tombol tambah, ubah, ubah status, dan hapus |
| Pengguna tanpa izin baca | Butir menu tidak tampil; membuka URL langsung menampilkan "Akses Ditolak" |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Frontend: `procurement-method-view.jsx` dan `package-document-requirement-view.jsx` (rujukan visual `FE-PBJ-PS-001`),
  `use-sourcing-master-data.jsx`, `sourcing-master-data-service.js`, `use-procurement-document-list.jsx`,
  `use-procurement-action.jsx`, `procurement-list-filter.jsx`, `procurement-constants.jsx`, `procurement-utils.jsx`,
  `menu-items.jsx`, `filter-menu-items-by-permission.jsx`, base component `base-form-control.jsx` (`BaseSelectField`,
  `BaseInputField`), `status-badge.jsx`, `summary-grid.jsx`.
- Backend (baca saja): `ProcurementContractTypeRulesController.cs`, `ContractTypeRuleDtos.cs`,
  `ProcurementContractTypeRuleService.cs`, `ProcurementPermissions.cs`, `ProcurementStatuses.cs`, `ProcurementDocumentTypes.cs`,
  `ProcurementContractService.LabelOf`.
- Blueprint: `03-frontend-architecture.md` bagian 1–5, `04-prd-to-mvp.md` (`UAT-KP-01`, `NFR-KP-003`), kartu task di
  `roadmap/frontend-roadmap.md`, laporan `pemilihan-penyedia/task/report/frontend/FE-PBJ-PS-001.md`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah (+37 baris) | Endpoint `contractTypeRules`, route `contractTypeRules`, izin lima resource kontrak & pelaksanaan (`ProcurementContract`, `ProcurementContractAddendum`, `ProcurementInspection`, `ProcurementNonConformance`, `ProcurementContractTypeRule`), `CONTRACT_TYPE_LABELS`, `CONTRACT_STATUS`, `CONTRACT_DOCUMENT_TYPES` — nilai disalin dari konstanta backend |
| `src/lib/services/corporate/procurement/contract-type-rule-service.js` | Baru | Tujuh fungsi lewat `InstanceAxios`: metadata, ringkasan, daftar, buat, ubah, ubah status, hapus |
| `src/lib/hooks/corporate/procurement/use-contract-type-rules.jsx` | Baru | Controller layar: daftar bersaringan, ringkasan, pilihan dari metadata (cadangan jenis dokumen dari konstanta), editor, validasi ringan, simpan/ubah status/hapus |
| `src/components/view/corporate/procurement/settings/contract-type-rule-view.jsx` | Baru | Layar `-16`: hero, lima kartu ringkasan, kartu editor, baris filter, tabel, konfirmasi hapus, toast |
| `src/app/corporate/procurement/settings/contract-type-rules/page.jsx` | Baru | Route tipis + metadata judul |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah (+8 baris) | Butir "Aturan SPK/Kontrak" di grup Pengaturan Pengadaan, `requiredPermission: { resource: "ProcurementContractTypeRule", action: "Read" }`, ikon `RiFileShieldLine` yang sudah diimpor |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar Pengaturan Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`.
  Endpoint, route, dan izin berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, atau Axios instance baru. Style memakai `base-data-components.module.css` dan
  `procurement.module.css` yang sudah ada.
- Deviasi dari standar master data (`<FEATURE>_CONFIG`, sembilan thunk Redux, halaman detail) sama dengan `FE-PBJ-PS-001`,
  dan dipertahankan dengan sengaja. Kartu task mewajibkan pola master `settings/*` Pengadaan, yaitu editor sebaris di atas
  daftar.
- Hook baru menyalin struktur `use-sourcing-master-data.jsx` untuk satu master, sesuai lokasi `03-frontend-architecture.md`
  bagian 1. Hook itu tidak menjadi abstraksi generik.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: `settings/procurement-methods` (`FE-PBJ-PS-001`). Bentuk halaman: daftar dengan editor sebaris.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul halaman | `Hero` | `base-features/hero.jsx`, dipakai 8 layar `settings/*` | `REUSE` | Tanpa tombol (`PBJ-FE-004`) |
| Kartu ringkasan | `SummaryGrid` | `summary-grid.jsx` | `REUSE` | Lima kartu dari `GET /summary` |
| Saringan, cari, atur ulang, jumlah baris | `DataFilter`, `FilterSelect`, `FilterDatePicker` | `periodFilterControls`, `pageSizeControl` di `procurement-list-filter.jsx` | `REUSE` | Periode, jenis dokumen, asal, status, cari, jumlah baris |
| Tombol tambah dan aksi baris | `BaseButton` | `base-button.jsx` | `REUSE` | Tambah di `actions` `DataFilter`; Ubah, Aktifkan/Nonaktifkan, Hapus per baris |
| Tabel dan paginasi | `DataTable`, `Pagination` | `data-table.jsx` | `REUSE` | — |
| Label status | `StatusBadge` | `status-badge.jsx` | `REUSE` | `isActive` |
| Penanda "Contoh" | `StatusBadge` | `status="warning"` dipakai `asset-management/register/asset-detail-rows.jsx` | `REUSE` | `label="Contoh"` |
| Konfirmasi hapus, notifikasi, galat, akses ditolak | `ConfirmModal`, `ToastStack`, `InformationAlert`, `AccessDeniedGate` | `useProcurementAction` | `REUSE` | — |
| Isian form | `BaseTextField`, `BaseSelectField`, `BaseInputField`, `BaseCheckboxField`, `BaseTextAreaField` | `base-form-control.jsx`; `BaseSelectField` opsional punya opsi kosong dari `placeholder` | `REUSE` | Metode opsional berplaceholder "Semua metode" |
| Editor sebaris di atas daftar | `section.card` + `cardTitle` + `formGrid` + `actionRow` | `procurement-method-view.jsx` | `COMPOSE` | Keputusan yang sama dengan `FE-PBJ-PS-001` |
| Sel gabungan (kode + Contoh + nama + keterangan; metode + rentang) | `codeBadge` + `StatusBadge` + `styles.muted` | `procurement-method-view.jsx` | `COMPOSE` | Keputusan yang sama dengan `FE-PBJ-PS-001` |

Pilihan untuk elemen bukan `REUSE` — keputusan yang sama sudah diambil di `FE-PBJ-PS-001` untuk modul ini, sehingga dirujuk:

1. **Editor sebaris.**
   1. `COMPOSE` kartu editor di atas daftar **(rekomendasi)** — sama dengan sembilan layar Pengaturan Pengadaan; tanpa CSS baru.
   2. Halaman editor terpisah — layar ini jadi berbeda pola dari tetangganya; biaya sedang.
2. **Sel gabungan.**
   1. `COMPOSE` beberapa informasi dalam satu sel **(rekomendasi)** — enam kolom, kolom Aksi muat satu baris pada 1600 px.
   2. Satu kolom per informasi (8 kolom) — menurut temuan `FE-PBJ-PS-001`, tabel bergulir menyamping karena kode panjang.

```text
UI GATE: 11 elemen — REUSE 9, EXTEND 0, COMPOSE 2, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `DataTable` "Mengambil aturan SPK/Kontrak..."; `SummaryGrid` memuat sebelum ringkasan pertama |
| Kosong | "Belum ada aturan pada saringan ini." dengan saran "Atur ulang saringan atau tambahkan aturan sesuai SOP." |
| Gagal | `InformationAlert` merah berisi pesan server + "Coba muat ulang halaman." |
| Tanpa hak akses | `AccessDeniedGate` "Akses Ditolak" (403 dari daftar); butir menu tersembunyi tanpa `ProcurementContractTypeRule : Read` |
| Isian wajib kosong | "Lengkapi isian bertanda bintang." tanpa request |
| Isian salah | Tanpa request, kalimat sama dengan `ProcurementContractTypeRuleService`: "Kode hanya boleh berisi huruf, angka, dan garis bawah. Contoh: SPK_SAMPAI_100JT.", "Batas bawah nilai kontrak tidak boleh negatif.", "Batas atas nilai kontrak harus lebih dari 0.", "Batas bawah nilai kontrak harus lebih kecil dari batas atas." |
| Tolakan server (409/400/422) | Pesan server apa adanya: di kartu editor saat simpan (editor tetap terbuka), di toast "Status gagal diubah" atau "Data tidak dapat dihapus" |
| Pengiriman ganda | Tombol Simpan ber-`loading`; tombol ubah status nonaktif selama aksi berjalan; `useProcurementAction` mengabaikan klik ganda |
| Hanya baca | Tanpa izin `Create`/`Update`/`Delete`, tombol tambah, Ubah, ubah status, dan Hapus tidak tampil; server tetap menjaga (`PBJ-FE-003`) |
| Metode nonaktif di form | Pilihan hanya metode aktif, ditambah metode yang sedang terpilih (bertanda "(nonaktif)") |

---

## 5. Endpoint yang dikonsumsi

Base `api/v1/corporate/procurement-management/master-data/procurement-contract-type-rules`. Semua lewat `InstanceAxios`, dengan
`AbortController` pada setiap muat.

#### Corporate / Procurement Management / Master Data / Procurement Contract Type Rule

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan jenis dokumen (`contractTypeOptions`) dan metode (`methodOptions`) untuk form dan saringan | `ProcurementContractTypeRule : Read` |
| `GET` | `/summary` | Kartu Total Aturan, Aktif, Contoh Aktif, SPK Aktif, Kontrak Aktif | `… : Read` |
| `GET` | `/` (`search`, `isActive`, `isSample`, `contractType`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize`) | Daftar `-16` | `… : Read` |
| `POST` | `/` (`code`, `name`, `contractType`, `methodId`, `minContractValue`, `maxContractValue`, `description`, `isActive`) | Tambah aturan | `… : Create` |
| `PUT` | `/{id}` (isi sama dengan `POST`) | Ubah aturan | `… : Update` |
| `PATCH` | `/{id}/status` (`isActive`) | Aktifkan / Nonaktifkan | `… : Update` |
| `DELETE` | `/{id}` | Hapus lunak | `… : Delete` |

`GET /options` dan `GET /{id}` tidak dipanggil: pilihan metode datang dari `filters/metadata`, dan editor diisi dari baris daftar.

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Saringan `methodId` (dan `includeGeneral`) tidak ditampilkan, walau diumumkan `DefaultFilter` | `PBJ-FE-004` membatasi 1–2 saringan. Dengan periode, jenis dokumen, asal, status, cari, dan jumlah baris, baris filter sudah 9 kontrol dan labelnya terpotong sama seperti layar Metode Pengadaan. Metode tampil di kolom "Berlaku Untuk" setiap baris |
| F-2 | Kotak status ada di form tambah ("Langsung aktifkan", bawaan tercentang) **dan** form ubah ("Aktif") | Kartu task meminta "status" di form buat/ubah. Tanpa kotak nonaktif di form tambah, langkah `UAT-KP-01` tidak dapat dijalankan karena aturan SOP baru pasti bentrok dengan aturan contoh yang masih aktif. Ubah status cepat tetap lewat tombol baris |
| F-3 | Rentang ditulis "Sampai Rp X", "Di atas Rp X", "Di atas Rp A sampai Rp B", atau "Semua nilai" | Mengikuti makna `batas bawah < nilai ≤ batas atas` dan gaya pesan server, sama dengan `-12` |
| F-4 | Konstanta "kode kontrak-pelaksanaan": `CONTRACT_STATUS` (9 status, label sama `ProcurementContractService.LabelOf`), `CONTRACT_TYPE_LABELS`, `CONTRACT_DOCUMENT_TYPES` (7 jenis), izin lima resource | Untuk task `FE-PBJ-KP-002`..`008`. Warna `tone` status adalah `DEV_DISCRETION`, mengikuti padanan status paket. Status addendum, pemeriksaan, dan NCR ditambahkan oleh task yang membuat layarnya |
| F-5 | Baris aturan contoh menampilkan tanda "Contoh", kalimat "Aturan contoh dari sistem — ganti dengan aturan SOP.", dan keterangan seeder yang isinya mirip | Sama dengan baris metode contoh di `-12`; tanda "Contoh" adalah penanda yang diminta kriteria (5) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna (memuat source terkini) dan backend
`https://localhost:7184` yang dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026 11.44),
database `QuilvianNewDevSukma`, lebar 1600 px. Semua aktor non-SuperAdmin, dibuat lewat API (`fekp001_fx.py`, run
`20261209140833`):

| Aktor | Izin |
| --- | --- |
| `admin` | `ProcurementContractTypeRule : Read, Create, Update, Delete` |
| `ro` | `ProcurementContractTypeRule : Read` |
| `none` | `ProcurementMethod : Read` saja (tanpa izin aturan) |

Skrip dan hasil ada di scratchpad sesi: `fekp001_fx.py`, `fekp001_pw.cjs`, `fekp001_cleanup.py`, `fekp001.pw.results.json`
(jalan 2), `fekp001.pw.results.run1.json`, `be_fekp001.log`. Tangkapan layar: `shots/FEKP001-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 6 berkas task | exit 0, 0 error, 0 warning | `PASS` | Keluaran perintah |
| `npx eslint . --quiet` (`lint:errors`, seluruh repository) | exit 0 (352 detik) | `PASS` | Keluaran perintah |
| Grep anti-regresi pada 4 berkas baru: hex/`rgb(`, `style={{`, `<button`, `<table`, `<select`, `<input`, impor `axios`, `fetch(`; `btn-*`; `fw-*`/`fs-*` | 0 temuan | `PASS` | Keluaran perintah |
| `npm run build` (pengguna, 9 Desember 2026) | Berhasil; `.next/BUILD_ID` 14.28.33, lebih baru dari seluruh berkas task (terakhir 14.05.11); rute `contract-type-rules` (`.html`, `.rsc`, `.meta`, `.segments`) ada di keluaran build | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/server/app/corporate/procurement/settings/` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; logika baru hanya validasi form di hook layar | — | `NOT RUN` | — |
| `A1` `admin` membuka `-16`: butir menu tampil, `GET /summary` 200 (`total` 2, `activeSample` 2), kedua aturan contoh bertanda "Contoh", rentang "Sampai Rp 50.000.000" dan "Di atas Rp 50.000.000" | Sesuai | `PASS` | `FEKP001-A1-daftar.png` |
| `A2` Baris filter: 9 kontrol (tanggal awal, tanggal akhir, periode, jenis dokumen, asal, status, cari, jumlah baris, muat ulang) pada satu baris (`top` sama, 436 px) | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A3` Batas bawah 100, batas atas 50 → "Batas bawah nilai kontrak harus lebih kecil dari batas atas.", 0 request | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A4` Aturan SPK aktif "sampai Rp 100.000.000" → 409; kartu editor menampilkan "… tumpang tindih dengan aturan aktif SPK (contoh) (sampai Rp 50.000.000) untuk semua metode …"; editor tetap terbuka | Sesuai | `PASS` | `FEKP001-A4-tumpang-tindih.png` |
| `A5` "Langsung aktifkan" dikosongkan → 200; baris "Semua metode · Sampai Rp 100.000.000 · SPK · Nonaktif", tanpa tanda Contoh | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A6` Aturan Kontrak "di atas Rp 100.000.000" nonaktif → 200; baris "Di atas Rp 100.000.000 · Kontrak · Nonaktif" | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A7` Aturan khusus metode `PENUNJUKAN_LANGSUNG_CONTOH`, SPK sampai Rp 200.000.000, aktif → 200 (tidak bentrok dengan aturan umum); kolom "Berlaku Untuk" menampilkan metode | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A8` Ubah: form terisi dari baris (kode, batas atas 100000000, judul "Ubah TKP001_SPK_…"); nama diubah → "Perubahan tersimpan." | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A9` `UAT-KP-01`: Nonaktifkan `SPK_CONTOH` dan `KONTRAK_CONTOH`, Aktifkan kedua aturan SOP → sel Status contoh "Nonaktif", SOP "Aktif"; ringkasan `activeSample` 0, `active` 3 | Sesuai | `PASS` | `FEKP001-A9-uat-kp-01.png` |
| `A10` Aktifkan lagi `SPK_CONTOH` selagi SOP aktif → toast "Status gagal diubah" + "… tumpang tindih dengan aturan aktif SPK SOP uji … diubah (sampai Rp 100.000.000) …"; status tetap Nonaktif | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A11` Saringan "Contoh sistem" → request `isSample=true`, 2 baris contoh; "Atur ulang"; saringan "Kontrak" → `contractType=CONTRACT`, hanya baris Kontrak | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `A12` Pemulihan lewat layar: SOP dinonaktifkan, contoh diaktifkan, 3 aturan uji dihapus lewat `ConfirmModal` → baris hilang, ringkasan `activeSample` 2 | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `R1` `ro`: butir menu tampil; 2 baris dan tanda Contoh terbaca; 0 tombol tambah/Ubah/ubah status/Hapus | Sesuai | `PASS` | `FEKP001-R1-readonly.png` |
| `N1` `none`: butir "Aturan SPK/Kontrak" tersembunyi, butir "Metode Pengadaan" tampil | Sesuai | `PASS` | `fekp001.pw.results.json` |
| `N2` `none` membuka `-16` lewat URL langsung → server 403, layar "Akses Ditolak", 0 baris data | Sesuai | `PASS` | `FEKP001-N2-denied.png` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]`/exception | `PASS` | `be_fekp001.log` |

Total hasil terakhir: **15/15 `PASS`** (jalan 2, run `229613`).

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 (run `129124`) | 13/15 | Skrip: `A9` dan `A12` memeriksa teks baris tidak memuat "Nonaktif", padahal teks baris ikut memuat tombol "Nonaktifkan". Bukti jalan 1 sendiri menunjukkan layar benar (sel status contoh "Nonaktif", SOP "Aktif", ringkasan `activeSample` 0 lalu 2) | Asersi membaca sel Status saja |
| 2 (run `229613`) | 15/15 | — | — |

Uji manual: `PASS` — saringan, cari (lewat atur ulang), submit, ubah status, dan konfirmasi hapus dijalankan di layar.
Pembanding berdampingan dengan modul rujukan `-12` (`PS008-M6-procurement-methods.png`): hero, kartu, baris filter, dan tabel
sama bentuknya.

**Tidak dijalankan:**

- Hapus aturan yang sudah dipakai kontrak (400 `PBJ-VAL-071`): tidak ada kontrak aktif yang merujuk aturan (SELECT `PrcContract`
  belum dihapus = 0). Jalur layarnya sama dengan toast "Data tidak dapat dihapus" di `FE-PBJ-PS-001` `S11`; pesannya dari
  `ProcurementContractTypeRuleService.DeleteAsync`.
- Lebar layar selain 1600 px.
- Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Butir menu tampil hanya bagi pemegang `ProcurementContractTypeRule : Read` | Terpenuhi | `A1` (`admin`), `R1` (`ro`), `N1` (`none` tersembunyi), `N2` (URL langsung 403) |
| (2) CRUD lengkap dengan baris filter satu baris | Terpenuhi | Tambah `A5`–`A7`, ubah `A8`, ubah status `A9`, hapus `A12`; baris filter `A2`; saringan `A11` |
| (3) Rentang tumpang tindih → pesan dari server menyebut aturan yang bentrok | Terpenuhi | `A4` (simpan), `A10` (ubah status) |
| (4) `UAT-KP-01` di layar: aturan SOP baru aktif, aturan contoh dinonaktifkan | Terpenuhi | `A9` |
| (5) Aturan `IsSample` bertanda "Contoh" | Terpenuhi | `A1`, `R1`; aturan buatan layar tanpa tanda (`A5`) |
| Verifikasi roadmap: Playwright admin non-SuperAdmin dan aktor tanpa izin; ESLint; grep anti-regresi | Terpenuhi | Bagian 6 |
| Build pengguna (`npm run build`) | Terpenuhi | Bagian 6, 9 Desember 2026 14.28 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Simpan yang ditolak server menampilkan pesan dua kali: di kartu editor dan di toast "Tindakan gagal". Perilaku `useProcurementAction` ini sama dengan `-12` dan tidak diubah. Label saringan terpotong ("Semua perio…", "Semua jenis …") pada 1600 px, sama dengan `-12`. Tangkapan `fullPage` menampilkan header/sidebar tergeser — artefak tangkapan, bukan layar |
| Masalah yang diketahui | Form tambah enam isian dalam grid lima kolom, sehingga "Batas Atas Nilai" turun sendiri ke baris kedua; tidak mengganggu pemakaian |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — `git status --short` frontend hanya memuat 6 entri milik task ini |
| Data uji | Aturan uji `TKP001_*` (2 jalan × 3) dihapus lunak lewat layar; aturan contoh `SPK_CONTOH` dan `KONTRAK_CONTOH` kembali **aktif** (SELECT). Fixture run `20261209140833` dibersihkan dengan `fekp001_cleanup.py apply` atas izin pembersihan data uji soft-delete 30 November 2026: 6 policy, 3 pegawai, 3 jabatan, 1 unit dihapus lunak (kode unit diberi akhiran `-DEL-20261209140833`), 3 akun dinonaktifkan dan dikunci; SELECT ulang: 0 akun aktif, 0 unit aktif, 0 policy aktif. Backend yang dijalankan agen sudah dihentikan; port 7184 bebas |
| Interupsi | Pemadatan konteks sesi sebelum task dimulai; tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend): `M` `procurement-constants.jsx`, `menu-items.jsx`; `??` `src/app/corporate/procurement/settings/contract-type-rules/`, `contract-type-rule-view.jsx`, `use-contract-type-rules.jsx`, `contract-type-rule-service.js`. Tidak ada stage/commit/push |
| Langkah berikutnya | Selesai sesudah build pengguna 9 Desember 2026. Task berikutnya `FE-PBJ-KP-002` (daftar dan buat kontrak) |
