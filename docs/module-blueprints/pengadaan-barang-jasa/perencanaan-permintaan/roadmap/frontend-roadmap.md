# Perencanaan & Permintaan — Roadmap Frontend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · sub-modul `perencanaan-permintaan` (`approved`, `PBJ-DEC-034`) |
| Revisi roadmap | `6` · status `draft`. Rev 2 menambah `FE-PBJ-009` (`PBJ-FE-004`); rev 3 menambah `FE-PBJ-012` (`PBJ-DEC-145`..`147`); rev 4 (11 Desember 2026, `PBJ-DEC-144`) **tanpa task frontend baru**: perbaikan kode status lampiran `BE-PBJ-017` tidak mengubah bentuk yang dibaca `procurement-attachment-service.js` (`readData` menerima semua 2xx; galat dibaca dari pesan server), dan regresi panel lampiran dibuktikan di task itu. Kebutuhan frontend `BE-PBJ-018` ditetapkan sesudah gerbang kontrak `{PBJ-DEC-144 F-2}` dibuka. Rev 5 (15 Desember 2026) menambah `FE-PBJ-013` (validasi `PBJ-DEC-151`). Untuk `BE-PBJ-018`/`019` (`PBJ-DEC-152`) **tanpa task frontend**: `InstanceAxios` menampilkan notifikasi Akses Ditolak lalu tetap menolak promise pada 403, dan `use-procurement-attachments.jsx` menampilkan pesan server untuk setiap galat unggah/tarik; layar `kontrak-pelaksanaan` hanya memuat ulang dokumen induk pada 409 `PBJ-VAL-083` (`isAttachmentWindowClosed`). Regresi panel (`AT-PP-92`) dibuktikan di `BE-PBJ-019`. Rev 6 (17 Desember 2026) menambah `FE-PBJ-014` (isian Jumlah dan Harga Perkiraan, `PBJ-DEC-154`, `PBJ-DEC-155`; menggantikan batas isian commit pengguna `f4402a80b`) |
| Tanggal | 12 November 2026; rev 2 17 November 2026; rev 3 7 Desember 2026 (FE `9e5b174e2`, BE `6f50daea`); rev 5 15 Desember 2026 (FE `6448366a2`, BE `c07d3052a`); rev 6 17 Desember 2026 (FE `34ce1d9f6`, BE `c6ae135fd`, keduanya bersih dan sudah di-push) |
| Kontrak | set `1.0` (`PBJ-PP-API`, `-PERM`, `-STATE`, `-VAL`); `03-frontend-architecture.md`; rev 3: `PBJ-PP-API` 1.6 dan bagian "Amendment 7 Desember 2026" `03-frontend-architecture.md` (approved 2026-12-07); rev 5: bagian "Amendment 14 Desember 2026" `03-frontend-architecture.md`, `PBJ-PP-TEST` 1.6 `AT-PP-86`, `87`, `PBJ-PP-API` 1.7 (approved 2026-12-15); rev 6: bagian "Amendment 17 Desember 2026" `03-frontend-architecture.md`, `PBJ-PP-API` 1.9, `PBJ-PP-VAL` 1.5 bagian 1.1, `PBJ-PP-TEST` 1.8 `AT-PP-97`, `98` (approved 2026-12-17, `PBJ-DEC-155`). rev 6 (dikunci 17 Desember 2026, sha256 16 karakter): `00-interview-decisions.md` `47425ef82f10423f`, `contracts/validation-matrix.md` `16d3fb2531b1a578`, `contracts/api-contract.md` `64cd6747d8e5f23a`, `testing/acceptance-test-matrix.md` `603f5f8e6f0108ae`, `03-frontend-architecture.md` `a15260566345d6a1` |
| Kewenangan UI | `PBJ-FE-001` (nama menu SOURCE, `approved`), `PBJ-DEC-032` (grup Pengaturan, `approved`), `PBJ-FE-002` (rupa: `DEV_DISCRETION`), `PBJ-FE-003` (invariant), `PBJ-FE-004` (standar layar daftar, `approved` 17 November 2026), `PBJ-DEC-145` (isi layar Rencana Kebutuhan Tahunan, `approved` 7 Desember 2026), `PBJ-DEC-151` (layar anak Rincian Kebutuhan Bagian dan letak tab, menggantikan sebagian `PBJ-DEC-145`, `approved` 14 Desember 2026), `PBJ-DEC-154` butir (e)–(g) dan `PBJ-DEC-155` butir (d) (perilaku isian Jumlah dan Harga, batas 15 digit layar, `approved` 17 Desember 2026) |
| SHA | FE `763d665b` (branch `sukmagpV2`), BE `100c011d` |
| Repository target | `V2QuilvianSystemFrontendDev` |

**Kebijakan uji frontend** (`rules/frontend/test-policy.md`): bukti utama adalah verifikasi manual kontrol
interaktif, lint, dan build. Test unit `node:test` direkomendasikan untuk logika murni (mis. pemetaan label
status), tetapi tidak wajib. Uji browser memakai Playwright dari scratchpad dengan backend di
`https://localhost:7184`. Tidak ada task yang gagal hanya karena tidak menambah test.

**Kontrak dikunci:** frontend boleh mulai paralel dengan backend hanya untuk endpoint kontrak set `1.0`. Bila
respons nyata berbeda dari kontrak, kontrak yang direvisi, bukan frontend yang menyesuaikan diam-diam.

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Selesai; terbukti di laporan task |
| 🟡 | Sebagian |
| ⛔ | Terblokir; nama blocker disebut |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

Empat blok karena jumlah node (24 > 15). `FE-PBJ-001` dan `FE-PBJ-002` pada blok 2, `FE-PBJ-005`, `007`, `008`
pada blok 3, serta `FE-PBJ-006` pada blok 4 (revisi Rencana Kebutuhan Tahunan, `PBJ-DEC-098`..`102`) adalah node
yang sama dengan blok sebelumnya (sambungan). `FE-PBJ-012` (dua tab dan rincian per bagian, `PBJ-DEC-145`..`147`)
ada di blok 4; rev 5 menambah `FE-PBJ-013` (validasi `PBJ-DEC-151`) di blok yang sama. Rev 6 menambah blok 5:
`FE-PBJ-014` (isian Jumlah dan Harga Perkiraan). `FE-PBJ-005`, `FE-PBJ-008`, dan `FE-PBJ-011` di blok 5 adalah node yang
sama dengan blok 1, 2, dan 4 (sambungan).

```text
BE-PBJ-003 [BE] ✅ ─> FE-PBJ-001 ✅ ─────┐
                                         │
BE-PBJ-004 [BE] ✅ ─> FE-PBJ-002 ✅ ─┐   │
                                     │   │
BE-PBJ-006 [BE] ✅ ──────────────────┴───┴─> FE-PBJ-003 ✅ ─┬─> FE-PBJ-004 ✅ ─┬─> FE-PBJ-005 ✅
                                                            │                  │
                                       BE-PBJ-007 [BE] ✅ ──┘                  │
                                                                               │
                                       BE-PBJ-008 [BE] ✅ ─────────────────────┘
```

```text
FE-PBJ-001 ✅ ─────────────────┐                 BE-PBJ-010 [BE] ✅ ─┐
                               │                                     │
FE-PBJ-002 ✅ ─────────────┐   │                                     │
                           │   │                                     │
BE-PBJ-009 [BE] ✅ ────────┴───┴─> FE-PBJ-006 ✅ ─┬──────────────────┴─> FE-PBJ-007 ✅
                                                  │
                                                  └──────────────────┬─> FE-PBJ-008 ✅
                                                                     │
                                                 BE-PBJ-011 [BE] ✅ ─┘
```

```text
FE-PBJ-005 ✅ ──────────────┐
                            │
FE-PBJ-007 ✅ ──────────┐   │
                        │   │
FE-PBJ-008 ✅ ──────┐   │   │
                    │   │   │
BE-PBJ-012 [BE] ✅ ─┴───┴───┴─> FE-PBJ-009 ✅
```

```text
FE-PBJ-006 ✅ ──────────────┐                 BE-PBJ-014 [BE] ✅ ─┐
                            │                                     │
BE-PBJ-013 [BE] ✅ ─────────┴─> FE-PBJ-010 ✅ ─┬──────────────────┴─> FE-PBJ-011 ✅
                                               │
                                               └──────────────────┬─> FE-PBJ-012 ✅ ─> FE-PBJ-013 ✅
                                                                  │
                                              BE-PBJ-016 [BE] ✅ ─┘
```

```text
FE-PBJ-005 ✅ ──────────────┐
                            │
FE-PBJ-008 ✅ ──────────┐   │
                        │   │
FE-PBJ-011 ✅ ──────┐   │   │
                    │   │   │
BE-PBJ-020 [BE] ✅ ─┴───┴───┴─> FE-PBJ-014 ✅
```

`[BE]` = task backend pada `backend-roadmap.md`, cermin baca-saja. Status backend per 17 November 2026: `BE-PBJ-001`..`012`
✅; `BE-PBJ-013`, `014` ✅ per 30 November 2026; `BE-PBJ-016` ✅ per 7 Desember 2026; `BE-PBJ-020` ✅ per 18 Desember 2026. Gerbang registry `PBJ-OQ-002` sudah ditutup (`PBJ-DEC-035`).

Jumlah pasangan prasyarat → task: **31**, sama dengan isi kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | `BE-PBJ-003` | `FE-PBJ-001` ✅ — 16 November 2026 |
| 1 | `BE-PBJ-004` | `FE-PBJ-002` ✅ — 16 November 2026 |
| 2 | `FE-PBJ-001`, `FE-PBJ-002`, `BE-PBJ-006` | `FE-PBJ-003` ✅ — 16 November 2026 |
| 2 | `FE-PBJ-001`, `FE-PBJ-002`, `BE-PBJ-009` | `FE-PBJ-006` ✅ — 16 November 2026 |
| 3 | `FE-PBJ-003`, `BE-PBJ-007` | `FE-PBJ-004` ✅ — 16 November 2026 |
| 3 | `FE-PBJ-006`, `BE-PBJ-010` | `FE-PBJ-007` ✅ — 16 November 2026 |
| 3 | `FE-PBJ-006`, `BE-PBJ-011` | `FE-PBJ-008` ✅ — 16 November 2026 |
| 4 | `FE-PBJ-004`, `BE-PBJ-008` | `FE-PBJ-005` ✅ — 16 November 2026 |
| 5 | `FE-PBJ-005`, `FE-PBJ-007`, `FE-PBJ-008`, `BE-PBJ-012` | `FE-PBJ-009` ✅ — 17 November 2026 |
| 3 | `FE-PBJ-006`, `BE-PBJ-013` | `FE-PBJ-010` ✅ — 30 November 2026 |
| 4 | `FE-PBJ-010`, `BE-PBJ-014` | `FE-PBJ-011` ✅ — 30 November 2026 |
| 4 | `FE-PBJ-010`, `BE-PBJ-016` | `FE-PBJ-012` ✅ — 7 Desember 2026 |
| 5 | `FE-PBJ-012` | `FE-PBJ-013` ✅ — 16 Desember 2026 |
| 5 | `FE-PBJ-005`, `FE-PBJ-008`, `FE-PBJ-011` (ketiganya ✅), `BE-PBJ-020` | `FE-PBJ-014` ✅ — 18 Desember 2026 |

Gelombang dihitung dari prasyarat frontend. Prasyarat `[BE]` menahan mulai hingga task backend-nya ✅. Per
16 November 2026 seluruh prasyarat `[BE]` frontend sudah ✅.

## Tabel task

| Task ID | Outcome | Layar | Kontrak / izin | Reuse | Dependency | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `FE-PBJ-001` | Grup menu Pengadaan + Pengaturan; layanan API dasar; katalog, kategori, sumber dana | `FE-PBJ-PP-18`, `-19` | API §Master Data; `ProcurementItem`, `ProcurementMasterData` | `InstanceAxios`, pola daftar/form existing, design token | `BE-PBJ-003` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-001.md)) |
| `FE-PBJ-002` | Komponen lampiran (daftar, unggah, unduh, versi) yang dipakai ulang semua layar | komponen | API §Attachment; `ProcurementAttachment` | base component unggah existing bila ada | `BE-PBJ-004` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-002.md)) |
| `FE-PBJ-003` | Daftar PR dan form/detail draft | `-09`, `-10` (mode draft) | API §Purchase Request GET/POST/PUT/history | — | `FE-PBJ-001`, `FE-PBJ-002`, `BE-PBJ-006` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-003.md)) |
| `FE-PBJ-004` | Ajukan, batal, tarik; sisa rencana; layar Mendesak, Riwayat, Menunggu Persetujuan | `-10` (aksi), `-14`, `-15`, `-16` | API submit/cancel/plan-line-options; STATE §1 | — | `FE-PBJ-003`, `BE-PBJ-007` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-004.md)) |
| `FE-PBJ-005` | Antrean verifikasi, ruang kerja verifikasi, hasil cek stok, pintu kotak masuk `Wfl`, ringkasan pagu di detail PR | `-11`, `-12`, `-13`, `-17`; route 11.2 | API §Verification, `budgets/remaining`; kotak masuk `Wfl` existing | layar kotak masuk HR (`approval-inbox-view`) sebagai acuan | `FE-PBJ-004`, `BE-PBJ-008` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-005.md)) |
| `FE-PBJ-006` | Rencana kebutuhan, revisi, banding versi | `-01`, `-02`, `-08` (bagian rencana) | API §Need Plan | — | `FE-PBJ-001`, `FE-PBJ-002`, `BE-PBJ-009` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-006.md)) |
| `FE-PBJ-007` | Pagu dan revisinya | `-04`, `-05`, `-08` (bagian pagu) | API §Budget | — | `FE-PBJ-006`, `BE-PBJ-010` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-007.md)) |
| `FE-PBJ-008` | Konsolidasi dan rencana paket | `-03`, `-06`, `-07` | API §Consolidation, §Package Plan | — | `FE-PBJ-006`, `BE-PBJ-011` | ✅ 16 November 2026 ([laporan](../task/report/frontend/FE-PBJ-008.md)) |
| `FE-PBJ-009` | Baris filter standar satu baris dan hero tanpa tombol di semua layar daftar Pengadaan | `-02`, `-03`, `-05`, `-06`, `-09`, `-11`, `-13`..`-19` | API 1.4 "Saringan tanggal daftar"; `PBJ-FE-004`; FE §4.7 | `DataFilter`, `FilterDatePicker`, `FilterSelect`, `BaseButton`; rujukan `administrator/master-data/supplier` | `FE-PBJ-005`, `FE-PBJ-007`, `FE-PBJ-008`, `BE-PBJ-012` | ✅ 17 November 2026 ([laporan](../task/report/frontend/FE-PBJ-009.md)) |
| `FE-PBJ-010` | Submenu Pengajuan Rencana Kebutuhan Tahunan (tab Pengajuan dan Riwayat Pengajuan), halaman utama bertahap dengan Edit/Hapus Pengadaan, detail dengan tahap dan angka tertutup, perbaikan izin Batal | Pengajuan RKB, Rencana Kebutuhan Tahunan, detail rencana | API 1.5 §Need Plan; `ProcurementNeedPlan : Read/Create/Update` | `PlanDocumentListView`, `NeedPlanDetailView`, pola Riwayat PR | `FE-PBJ-006`, `BE-PBJ-013` | ✅ 30 November 2026 ([laporan](../task/report/frontend/FE-PBJ-010.md)) |
| `FE-PBJ-011` | Halaman Review Keuangan: nilai awal vs koreksi, isian per baris, riwayat koreksi | Review Keuangan (layar anak detail rencana) | API 1.5 `finance-corrections`; `ProcurementNeedPlan : FinanceCorrect` | `DataTable`, `BaseInputField`, `ConfirmModal`, `ToastStack` | `FE-PBJ-010`, `BE-PBJ-014` | ✅ 30 November 2026 ([laporan](../task/report/frontend/FE-PBJ-011.md)) |
| `FE-PBJ-012` | Rencana Kebutuhan Tahunan dua tab (Ringkasan Per Bagian, Seluruh Rincian Kebutuhan) dan layar anak Rincian Kebutuhan Bagian | Rencana Kebutuhan Tahunan (`-01`), Rincian Kebutuhan Bagian (layar anak) | API 1.6 `units`, `lines`, `lines/summary`; `ProcurementNeedPlan : Read` | base component daftar Pengadaan, `useScopedDepartmentFilter`, `FISCAL_YEAR_OPTIONS`, `MONTH_OPTIONS` | `FE-PBJ-010`, `BE-PBJ-016` | ✅ 7 Desember 2026 ([laporan](../task/report/frontend/FE-PBJ-012.md)) |
| `FE-PBJ-013` | Tampilan Rencana Kebutuhan Tahunan, layar anak Rincian Kebutuhan Bagian, dan submenu Pengajuan yang dibangun pengguna terbukti sesuai `PBJ-DEC-151`; bukti layar `FE-PBJ-012` yang basi diganti | Rencana Kebutuhan Tahunan (`-01`), Rincian Kebutuhan Bagian (layar anak), Pengajuan Rencana Kebutuhan Tahunan | 03-FE "Amendment 14 Desember 2026"; API 1.6 `units`, `lines`, `lines/summary` (tanpa perubahan); TEST 1.6 `AT-PP-86`, `87`; `ProcurementNeedPlan : Read` | Source yang sudah ada (`6584500f6`, `e96ca9209`); `DataFilter` (`tabs`, `activeTab`, `onTabChange`), `SummaryGrid` | `FE-PBJ-012` | ✅ 16 Desember 2026 ([laporan](../task/report/frontend/FE-PBJ-013.md); uji layar 14/14 `PASS`; build pengguna berhasil; data uji dibersihkan 16 Desember 2026) |
| `FE-PBJ-014` | Isian Jumlah dan Harga Perkiraan di enam tempat tampil persis seperti diketik, ditandai salah dengan pesan yang sama dengan server, dan menahan Simpan/Ajukan; batas `f4402a80b` dicabut | `-02` (draf dan revisi), Review Keuangan, `-10`, `-12` (cek stok), `-07`, `-03` | 03-FE "Amendment 17 Desember 2026"; API 1.9 (`isDecimalAllowed`, bentuk 422, batas layar); VAL 1.5 bagian 1.1; TEST 1.8 `AT-PP-97`, `98`; izin tidak berubah | `BaseInputField` (`normalizeValue`, `formatDisplayValue`, `inputMode`), `formatQuantityInput`, `formatRupiahPriceInput`, `formatAmount`, design token | `FE-PBJ-005`, `FE-PBJ-008`, `FE-PBJ-011`, `BE-PBJ-020` | ✅ 18 Desember 2026 ([laporan](../task/report/frontend/FE-PBJ-014.md); uji layar 40/40 `PASS`; build pengguna berhasil; data uji dibersihkan 18 Desember 2026) |

## Kartu task

Ketentuan bersama untuk semua kartu:
- Setiap kartu yang memperkenalkan layar wajib **mendaftarkan butir menunya** (atau jalur masuk layar anak)
  sesuai `03-frontend-architecture.md` §3. Itu bagian dari acceptance criteria.
- Rupa tampilan `DEV_DISCRETION`.
- Tombol tanpa izin disembunyikan.
- Angka hasil hitungan hanya diambil dari respons server.
- Keempat keadaan (memuat, kosong, gagal, berisi) beserta data basi dan pengiriman ganda mengikuti §6.

### ✅ `FE-PBJ-001` — Menu Pengadaan dan katalog

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir tingkat 0 "Pengadaan Barang & Jasa" dengan grup sesuai `02-module-map.md` §3 (hanya butir yang layarnya sudah ada; butir lain ditambahkan oleh task layarnya); grup "Pengaturan Pengadaan"; `src/lib/services/corporate/procurement/procurement-master-data-service.js`; layar `-18` (daftar, tambah, ubah, nonaktif/aktif katalog) dan `-19` (kategori, sumber dana, jenis baca-saja) |
| Acceptance criteria | (1) Menu tampil hanya bagi pemegang `ProcurementItem : Read`. (2) Tambah barang menampilkan kode `KTL-…` dari server. (3) Pesan `PBJ-VAL-070`/`071` tampil terbaca. (4) Keadaan kosong/gagal sesuai skema |
| Verifikasi | Lint; build; uji browser manual dengan akun Tim Pengadaan dan akun tanpa izin; tangkapan layar (`AT-PP-63` sebagian) |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-001.md` |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: tambah barang `KTL-000013`, `PBJ-VAL-070`/`071`, menu tersembunyi tanpa `ProcurementItem : Read`. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-001.md) |

### ✅ `FE-PBJ-002` — Komponen lampiran

| Aspek | Isi |
| --- | --- |
| Cakupan | Komponen fitur `procurement-attachment-panel` (props `documentType`, `documentId`, `readOnly`); daftar versi berlaku, riwayat versi, unggah (validasi awal ekstensi dan ukuran di klien hanya sebagai bantuan), unduh lewat endpoint `download` |
| Acceptance criteria | (1) Penolakan server `PBJ-VAL-080`..`083` tampil terbaca. (2) Unggah pengganti menampilkan versi baru. (3) `readOnly` menyembunyikan unggah |
| Verifikasi | Lint; build; uji manual pada halaman uji sementara atau layar pertama yang memakainya (`FE-PBJ-003`) |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: unggah, ganti versi, `PBJ-VAL-081`, ekstensi terlarang dicegah, `readOnly`. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-002.md) |

### ✅ `FE-PBJ-003` — Daftar dan draft PR

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir menu 3 dan "Pengajuan Pembelian Barang & Jasa"; `purchase-request-service.js`; layar `-09`; layar `-10` mode buat/ubah draft (kepala, baris dengan pemilih katalog, satuan, harga perkiraan), tab lampiran (`FE-PBJ-002`), tab riwayat; penanganan 409 data basi dan 404 cakupan |
| Acceptance criteria | (1) Saringan unit hanya menampilkan unit dalam cakupan. (2) Simpan draft → muncul di daftar sebagai "Draf". (3) `AT-PP-08` dari sisi FE: tautan PR unit lain menampilkan pesan 404. (4) Data basi → pesan + tombol Muat ulang tanpa membuang isian |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: daftar dan saringan, simpan draf, 409 + Muat ulang, 404 cakupan. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-003.md) |

### ✅ `FE-PBJ-004` — Pengajuan, batal, tarik, dan daftar turunan

| Aspek | Isi |
| --- | --- |
| Cakupan | Aksi Ajukan (konfirmasi, `Idempotency-Key` per niat aksi), Batalkan, Tarik; pilihan baris rencana dengan sisa (`plan-line-options`) dan isian alasan luar rencana per baris; tanda Mendesak/Di luar rencana; layar `-14`, `-15`, `-16` beserta butir menunya (termasuk menu 1 "Pengajuan Menunggu Persetujuan") |
| Acceptance criteria | (1) Galat `PBJ-VAL-001`..`012` tampil di dekat isian. (2) Klik ganda Ajukan tidak membuat dua pengajuan. (3) Setelah diajukan, nomor `PR-…` dan pembagian dalam/luar rencana tampil dari respons |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: galat baris, klik ganda Ajukan = 1 pengajuan, Batalkan, Tarik, layar -14/-15/-16. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-004.md) |

### ✅ `FE-PBJ-005` — Verifikasi dan persetujuan

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir menu "Verifikasi Kebutuhan", "Pemeriksaan Stock", "Antrean persetujuan", "Validasi Pengajuan" (route kedua ke layar `-11`); layar `-11`, `-12` (cek stok per baris, Selesaikan, Kembalikan, Tolak, Batalkan PR disetujui), `-13`, `-17` (menautkan atau menyaring kotak masuk `Wfl` kategori Procurement, tanpa membuat kotak masuk kedua); tab Persetujuan di `-10`; ringkasan sisa pagu di `-10` |
| Acceptance criteria | (1) Tombol verifikasi tersembunyi bagi pembuat PR. (2) `PBJ-VAL-091` tampil sebagai "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator." (3) Tanda lewat pagu dan nilainya tampil setelah verifikasi. (4) Penyetuju dapat menyetujui dari kotak masuk, dan status PR berubah setelah dimuat ulang |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: cek stok, selesaikan, Kembalikan, Tolak, `PBJ-VAL-091`, 4 persetujuan dari antrean, Batalkan PR disetujui. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-005.md) |

### ✅ `FE-PBJ-006` — Rencana kebutuhan dan revisi

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir menu "Rencana Kebutuhan Tahunan" dan "Revisi Perencanaan"; layar `-01`, `-02` (kolom baca "Sudah dipakai PR", "Dialokasikan paket"; tombol Buat Revisi), `-08` bagian rencana dengan panel banding versi |
| Acceptance criteria | (1) Rencana kedua unit-tahun sama → pesan `PBJ-VAL-040` dengan tautan ke rencana yang ada. (2) Banding versi menampilkan sebelum → sesudah per baris. (3) `PBJ-VAL-042` tampil di baris yang bermasalah |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: `PBJ-VAL-040` + tautan, Buat Revisi + `PBJ-VAL-042`, banding versi. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-006.md) |

### ✅ `FE-PBJ-007` — Pagu

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir menu "Rencana Anggaran"; layar `-04` (pagu, komitmen, sisa), `-05`; bagian pagu di `-08` |
| Acceptance criteria | (1) Kolom sisa = respons server. (2) `PBJ-VAL-060`/`062` terbaca. (3) Nominal tidak tampil bagi pengguna tanpa `ProcurementBudget : Read` |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: sisa pagu, `PBJ-VAL-060` + tautan, Buat Revisi + `PBJ-VAL-062`, nominal tersembunyi tanpa izin. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-007.md) |

### ✅ `FE-PBJ-008` — Konsolidasi dan rencana paket

| Aspek | Isi |
| --- | --- |
| Cakupan | Butir menu "Konsolidasi Kebutuhan Unit" dan "Rencana Paket Pengadaan"; layar `-03` (gabungan per barang, rincian unit, pilih dan "Buat rencana paket dari pilihan"), `-06`, `-07` |
| Acceptance criteria | (1) Rincian unit asal tampil per barang. (2) `PBJ-VAL-050`/`051` terbaca. (3) Rencana paket yang dibuat dari konsolidasi memuat unit asal |
| DoD | Kriteria + laporan |
| **Status** | ✅ **SELESAI 16 November 2026.** Uji layar: konsolidasi → paket dengan unit asal, `PBJ-VAL-050`. `npm run lint:errors` PASS; `npm run build` PASS (24 rute); unit test 4749/4800 lulus, 51 gagal di modul lain (A/B identik dengan `HEAD`). Laporan: [laporan](../task/report/frontend/FE-PBJ-008.md) |

### ✅ `FE-PBJ-009` — Standar baris filter dan hero

| Aspek | Isi |
| --- | --- |
| Outcome | Semua layar daftar Pengadaan tampil seragam dengan modul lain: satu baris filter dan tombol aksi di filter, bukan di hero |
| Jejak | `PBJ-FE-004`, `PBJ-DEC-056`, `PBJ-DEC-057`; `03-frontend-architecture.md` §4.7; API 1.4 |
| Cakupan | Layar daftar PR, Mendesak, Riwayat, Menunggu Persetujuan, Antrean Verifikasi, Pemeriksaan Stock, Rencana Kebutuhan, Rencana Anggaran, Rencana Paket, Revisi Perencanaan, Katalog, Kategori & Sumber Dana, Antrean Persetujuan, Konsolidasi. Baris: Tanggal awal, Tanggal akhir, Periode, saringan relevan §4.7, Status, Pencarian, Jumlah baris, ↻. Tombol aksi di `actions` `DataFilter` varian `primary`. Halaman form/detail dokumen tidak diubah |
| Acceptance criteria | `AT-PP-66`; saringan tanggal/periode mengubah permintaan ke server dan hasilnya; ↻ mengembalikan semua saringan; Jumlah baris mengubah ukuran halaman; pengecualian `PBJ-DEC-057` sesuai |
| Verifikasi | Gerbang keputusan base component, lint, build, uji layar Playwright per layar pada lebar desktop |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-009.md` |
| **Status** | ✅ **SELESAI 17 November 2026.** Uji layar 81/81 `PASS` (15 layar × 1440/1920 px: satu baris, hero tanpa tombol, tombol primary; interaksi Periode, Jumlah baris, ↻, `period` `Wfl`). `npm run lint:errors` dan `npm run build` exit 0 (24 rute). Antrean Persetujuan ikut pola penuh (`PBJ-DEC-058`); Konsolidasi tetap pengecualian. Catatan: label terpotong di 1440 px. Laporan: [laporan](../task/report/frontend/FE-PBJ-009.md) |

### ✅ `FE-PBJ-010` — Pengajuan, Riwayat Pengajuan, dan halaman utama bertahap

| Aspek | Isi |
| --- | --- |
| Outcome | Penyusun unit bekerja di submenu Pengajuan; halaman utama menampilkan rencana yang sudah lewat Kepala Departemen beserta status tiga tahap; Pengadaan berizin mendapat Edit/Hapus pada draf; angka tertutup tampil "Tertutup" |
| Jejak | `PBJ-DEC-100`..`102`; API 1.5 |
| Cakupan | Butir menu dan route `planning/need-plan-submissions`; varian daftar `needPlanSubmissions`/`needPlanHistory`; kolom tahap; aksi Edit/Hapus (Batalkan beralasan); detail menampilkan tahap dan angka tertutup; tombol Batalkan memakai izin `Update` |
| Acceptance criteria | `AT-PP-77`, bagian FE `AT-PP-69`/`71` |
| Verifikasi | Inspeksi statis; lint/build/uji layar **tidak dijalankan** atas larangan task 2026-11-30 |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-010.md` |
| **Status** | ✅ **SELESAI 30 November 2026.** ESLint 0 error; `npm run build` pengguna berhasil; uji layar Playwright P1–P3 `PASS`. Laporan: [laporan](../task/report/frontend/FE-PBJ-010.md) |

### ✅ `FE-PBJ-011` — Review Keuangan

| Aspek | Isi |
| --- | --- |
| Outcome | Penyetuju Keuangan mengoreksi jumlah/harga per baris dengan alasan dan melihat nilai awal serta riwayat koreksi |
| Jejak | `PBJ-DEC-099`; API 1.5 |
| Cakupan | Route `planning/need-plans/[slug]/finance-review`; tabel nilai awal/sekarang/koreksi; kirim koreksi dengan `expectedRowVersion`; riwayat koreksi pada detail |
| Acceptance criteria | `AT-PP-78` |
| Verifikasi | Inspeksi statis; lint/build/uji layar tidak dijalankan |
| DoD | Kriteria + laporan `task/report/frontend/FE-PBJ-011.md` |
| **Status** | ✅ **SELESAI 30 November 2026.** ESLint 0 error; build pengguna berhasil; uji layar Playwright P4 `PASS`. Laporan: [laporan](../task/report/frontend/FE-PBJ-011.md) |

### ✅ `FE-PBJ-012` — Rencana Kebutuhan Tahunan per bagian dan per baris

| Aspek | Isi |
| --- | --- |
| Outcome | Rencana Kebutuhan Tahunan tampil dalam tab **Ringkasan Per Bagian** dan **Seluruh Rincian Kebutuhan**, dan "Lihat Rincian" membuka layar anak **Rincian Kebutuhan Bagian**, sesuai tangkapan layar pengguna 7 Desember 2026 |
| Jejak | `PBJ-DEC-145`..`147`; `PBJ-AC-046`; `PBJ-PP-API` 1.6; `03-frontend-architecture.md` bagian "Amendment 7 Desember 2026" |
| Layar dan route | `/corporate/procurement/planning/need-plans` (tab di `?tab=`), butir menu 2 yang sudah ada; layar anak `/corporate/procurement/planning/need-plans/units/{departmentId}?fiscalYear=`, hanya dari "Lihat Rincian". Bentuk route dan penyimpanan tab `DEV_DISCRETION` (`PBJ-FE-002`) |
| Cakupan | `need-plan-service.js` menambah pemanggil `units`, `lines`, `lines/summary` (endpoint di `PROCUREMENT_ENDPOINTS`). Halaman utama: dua tab dengan kolom `PBJ-DEC-145`; status ringkas "n/m disetujui · x menunggu persetujuan · y histori"; Aksi hanya "Lihat Rincian". Baris filter: Tahun Anggaran (bawaan kosong = semua tahun), Bulan kebutuhan, Bagian, Kebutuhan (tab rincian saja), Status (Disetujui/Menunggu/Histori), pencarian, jumlah baris, ↻; tanpa Tanggal awal/akhir/Periode (pengecualian `PBJ-FE-004` untuk layar ini). Layar anak: hero nama bagian dengan Buka Dokumen (`need-plans/{latestPlanId}`) dan Kembali, filter yang sama, keterangan hitungan, tabel, baris total sesuai saringan, panel catatan pembahasan. Keadaan memuat, kosong, gagal + Coba lagi; angka `null` tampil "—" atau "Tertutup", tidak pernah "Rp 0" |
| Di luar cakupan | Rincian rencana, Review Keuangan, submenu Pengajuan dan Riwayat Pengajuan (tidak berubah; Edit/Hapus/Buat Revisi tetap di Rincian rencana); butir menu baru |
| Reuse | Dikunci lewat gerbang keputusan base component saat eksekusi: `Hero`, `DataFilter`, `FilterSelect`, `DataTable`, `Pagination`, pola tab daftar Pengadaan yang sudah ada, `useScopedDepartmentFilter`, `FISCAL_YEAR_OPTIONS`, `MONTH_OPTIONS`, design token |
| Acceptance criteria | `AT-PP-86`: kolom dan saringan per tab (Kebutuhan hanya di tab rincian); status ringkas; hero bernama bagian dengan Kembali dan Buka Dokumen; panel catatan pembahasan; baris total sesuai saringan; Edit/Hapus tidak ada di baris daftar dan tetap ada di Rincian rencana; layar anak terjangkau dari "Lihat Rincian" |
| Verifikasi | Gerbang keputusan base component; ESLint; build oleh pengguna; uji layar Playwright dengan aktor non-SuperAdmin (kedua tab, saringan gabungan, paginasi, ↻, Lihat Rincian, panel, Buka Dokumen, Kembali) |
| Risiko / pemilik | `PlanDocumentListView` dipakai bersama varian Pengajuan dan Riwayat Pengajuan; perubahan dibatasi pada halaman ini agar varian lain tetap. Pemilik: builder frontend |
| DoD | Kriteria terbukti; laporan `task/report/frontend/FE-PBJ-012.md` (di repository backend); tanda status roadmap dan `requirement-traceability.md` |
| **Status** | ✅ **SELESAI 7 Desember 2026.** Putaran 1: ESLint 14 berkas 0/0, build pengguna berhasil (12:36), uji layar 9/9 `PASS` (`AT-PP-86`). Pengerjaan ulang tabel sesuai gambar pengguna (laporan bagian 10): ESLint 16 berkas 0/0, uji layar ulang 9/9 `PASS` dengan fixture run 3 (sudah dibersihkan), build pengguna berhasil (14:32), `UI GATE` 4 `EXTEND` opsional + 1 `COMPOSE`, tanpa `NEW`. Teks tebal di sel tabel mengikuti kontrak tabel global (pilihan 1 bagian 10.4). Unit test repository: 161 kegagalan lama di modul lain (`UNRELATED EXISTING ISSUE`). Laporan: [laporan](../task/report/frontend/FE-PBJ-012.md) |

### ✅ `FE-PBJ-013` — Validasi tampilan Rencana Kebutuhan Tahunan sesuai `PBJ-DEC-151`

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 16 Desember 2026.** Acceptance (1)–(5) terpenuhi: uji layar Playwright 14/14 `PASS` sesudah perbaikan (aktor non-SuperAdmin, fixture lewat API run `20261216142317`, matriks Wfl uji `PBJ-RKB` dipasang lalu dicabut); ESLint 8 berkas 0/0; `npm run lint:errors` exit 0; build pengguna berhasil sesudah perbaikan; `UI GATE: 10 elemen — REUSE 9, WRAP 1, NEW 0`. Perbaikan atas keputusan pengguna: kartu ringkasan layar anak menampilkan "—" saat `lines/summary` gagal (2 berkas). Data uji dihapus lunak 16 Desember 2026. `npm run test:unit` terhalang glob di Windows (tidak ada unit test untuk berkas cakupan; test baru opsional); tanpa butir DoD yang dikecualikan. Laporan: [laporan](../task/report/frontend/FE-PBJ-013.md) |
| Outcome | Tampilan yang dibangun pengguna di commit `6584500f6` dan `e96ca9209` terbukti sesuai kontrak yang sekarang berlaku: empat kartu ringkasan dan tab Semua/Barang/Jasa berjumlah di layar anak, tab halaman di dalam kartu saringan, pilihan Kebutuhan berjumlah di tab Seluruh Rincian, dan tab Pengajuan/Riwayat Pengajuan di dalam kartu saringan. **Contoh:** IGD 2027 dengan 3 barang dan 2 jasa menampilkan "Semua (5) · Barang (3) · Jasa (2)"; memilih Jasa mengubah kartu, tetapi angka tab tetap |
| Jejak | `PBJ-DEC-151`, `PBJ-AC-049`; `PBJ-AC-046` (`AT-PP-86` diulang); laporan kesiapan `testing/readiness-report.md` bagian 11: G-B1 (ditutup oleh `PBJ-DEC-151`), G-B2 (perubahan pengguna tanpa task dan tanpa uji layar), syarat K-B2 |
| Kontrak | `03-frontend-architecture.md` "Amendment 14 Desember 2026" (approved 2026-12-15); `PBJ-PP-API` 1.6 `need-plans/units`, `lines`, `lines/summary` tanpa perubahan; `PBJ-PP-TEST` 1.6 `AT-PP-86`, `AT-PP-87` |
| Layar dan route | Tidak ada route, butir menu, atau layar baru. `/corporate/procurement/planning/need-plans` (tab di `?tab=`), layar anak `/corporate/procurement/planning/need-plans/units/{departmentId}?fiscalYear=`, submenu Pengajuan yang sudah ada |
| Cakupan | Validasi lebih dulu: jalankan gerbang keputusan base component atas elemen yang sudah ada, ESLint atas berkas terkait, lalu uji layar `AT-PP-86` dan `AT-PP-87`. Perbaikan hanya bila ditemukan selisih dengan amandemen 14 Desember, terbatas pada `need-plan-breakdown-view.jsx`, `need-plan-unit-detail-view.jsx`, `need-plan-breakdown-filter.jsx`, `need-plan-breakdown-summary.jsx`, `use-need-plan-breakdown.jsx`, `need-plan-breakdown-utils.jsx`, `need-plan-submission-view.jsx`, `plan-document-list-view.jsx`, dan gaya terkait di `procurement.module.css`. Selisih yang menuntut keputusan produk dihentikan dan ditanyakan, bukan diputuskan builder |
| Di luar cakupan | Endpoint dan backend; Rincian rencana dan isian baris rencana draf (`need-plan-detail-view.jsx`, termasuk perubahan pengguna yang belum di-commit di working tree `6448366a2`: isian Jumlah dan Harga, `procurement-constants.jsx`, `procurement-utils.jsx`) — builder tidak menyertakan dan tidak membatalkan perubahan itu; Review Keuangan; panel lampiran |
| Reuse | `DataFilter` (props `tabs`, `activeTab`, `onTabChange`), `SummaryGrid`, `Hero`, `DataTable`, `FilterSelect`, `buildNeedTypeOptions`, `useNeedPlanBreakdownList` (`withNeedTypeCounts`), design token |
| Acceptance criteria | (1) `AT-PP-87` seluruhnya. (2) `AT-PP-86` diulang dengan langkah 1.6 (kolom, hero, Buka Dokumen, Kembali, panel catatan pembahasan, baris total tetap). (3) `PBJ-AC-049`: angka kartu sama dengan respons `lines/summary` untuk saringan dan tab aktif; jumlah tab sama dengan `totalCount` tiga panggilan dan tidak berubah saat tab diganti; berubah saat Status atau Bulan diganti. (4) Submenu Pengajuan: tab di dalam kartu saringan; isi tab dan cakupan data `PBJ-DEC-102` tetap (regresi bagian layar `AT-PP-77`). (5) Keadaan: memuat menampilkan rangka kartu; ringkasan gagal menampilkan pesan galat sementara tabel tetap tampil; angka `null` tidak pernah "Rp 0"; 403 memakai gerbang Akses Ditolak |
| Verifikasi | Gerbang keputusan base component dengan baris `UI GATE`; ESLint; build oleh pengguna; checklist konsistensi UI; uji layar Playwright dengan aktor non-SuperAdmin pada fixture lewat API (satu bagian dengan baris barang dan jasa serta status disetujui, menunggu, dan histori), matriks `Wfl` uji `PBJ-RKB` dipasang lalu dicabut, data uji dihapus lunak |
| Risiko / pemilik | Fixture butuh baris disetujui, padahal konfigurasi `Wfl` dev untuk `PBJ-RKB` belum aktif (syarat K-1/K-A1); matriks uji dipasang lewat API lalu dicabut. Tiga panggilan `lines/summary` per perubahan saringan diterima `PBJ-DEC-151` butir e. Pemilik: builder frontend |
| DoD | Kriteria terbukti; laporan `task/report/frontend/FE-PBJ-013.md` (di repository backend); tanda status roadmap dan `requirement-traceability.md` |
| Dependency | `FE-PBJ-012` ✅ |

### ✅ `FE-PBJ-014` — Isian Jumlah dan Harga Perkiraan tampil apa adanya

| Aspek | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI 18 Desember 2026.** Acceptance (1)–(5) terpenuhi: uji layar Playwright 40/40 `PASS` (aktor non-SuperAdmin fixture `BE-PBJ-020`; `AT-PP-97` `P1`, `AT-PP-98` `P2`..`P8` di enam tempat; 422 `PBJ-VAL-015` baris 2 dan tanpa `lineNo` disimulasikan; matriks Wfl uji `PBJ-RKB` dipasang lalu dicabut, keadaan sesudah sama dengan sebelum); unit test baru 10/10 `PASS`; ESLint 10 berkas exit 0, 0 error, 3 warning lama; grep kriteria (3) bersih; build pengguna berhasil 18 Desember 2026; `UI GATE: 6 elemen — REUSE 6, EXTEND 0, COMPOSE 0, WRAP 0, NEW 0`. Data uji dihapus lunak 18 Desember 2026 sesudah konfirmasi pengguna (data uji layar dan fixture `BE-PBJ-020` run `20261217153040`). Tanpa butir DoD yang dikecualikan. Laporan: [laporan](../task/report/frontend/FE-PBJ-014.md) |
| Titik mulai | FE `sukmagpV2` `7d165f877` (merge `QuilvianIntegrationFrontend` sesudah `34ce1d9f6`). Di area Pengadaan merge itu hanya menyentuh `vendors/vendor-status-request-detail-view.jsx`; berkas cakupan task ini tidak tersentuh. Komponen bersama yang ikut berubah: `base-form-control.jsx` (hanya `BaseDateField`; `BaseInputField` tetap), `confirm-modal.jsx`, dan `InstanceAxios.jsx`, yang kini mengalihkan sesi bersandi awal ke halaman ganti sandi. Akun aktor uji Playwright mengganti sandi awal lebih dulu |
| Outcome | Di enam tempat isian Jumlah dan Harga, angka yang diketik atau ditempel tampil persis apa adanya. Isian yang melanggar ditandai dengan pesan yang sama dengan server, dan Simpan/Ajukan tidak mengirim request sampai isian diperbaiki. Batas 6/2/10 digit dan pemotongan diam-diam dari commit pengguna `f4402a80b` dicabut. **Contoh:** menempel "1.234.567,5" ke Jumlah bersatuan unit tetap tampil "1.234.567,5" dengan pesan "satuan unit tidak boleh pecahan". Sebelumnya isian itu berubah menjadi 1,23 tanpa pesan |
| Jejak | `PBJ-DEC-154` (a), (e)–(g), `PBJ-DEC-155` (b)–(d); `PBJ-AC-051`; laporan kesiapan `testing/readiness-report.md` bagian 12: G-C2, syarat K-C2; commit frontend `f4402a80b` |
| Kontrak | `03-frontend-architecture.md` "Amendment 17 Desember 2026"; `PBJ-PP-API` 1.9 (field `isDecimalAllowed`, bentuk jawaban 422, batas angka di layar); `PBJ-PP-VAL` 1.5 bagian 1.1 (bunyi pesan); `PBJ-PP-TEST` 1.8 `AT-PP-97`, `98`. Semuanya approved 2026-12-17 (`PBJ-DEC-155`); hash dikunci di kepala roadmap |
| Layar dan route | Tidak ada route, butir menu, atau layar baru. `/corporate/procurement/planning/need-plans/new` dan `/need-plans/{id}` (editor draf dan revisi), `/need-plans/{id}/finance-review`, `/corporate/procurement/requests/new`, `/requests/{id}`, `/requests/verification/{id}` (isian cek stok), `/planning/package-plans/new` dan `/package-plans/{id}`, `/planning/consolidation` |
| Cakupan | Berkas di `src/components/view/corporate/procurement/`: `planning/need-plan-detail-view.jsx`, `planning/need-plan-finance-review-view.jsx`, `requests/purchase-request-lines.jsx`, `planning/package-plan-detail-view.jsx`, `planning/plan-consolidation-view.jsx`. Satu fungsi baca dan periksa bersama di `src/utils/corporate/procurement/procurement-utils.jsx`, dengan letak dan nama `DEV_DISCRETION`. `NEED_PLAN_LINE_INPUT_LIMITS` dihapus dari `src/lib/constants/corporate/procurement/procurement-constants.jsx`, dan JSDoc `NEED_TYPE_OPTIONS` dikembalikan ke tempatnya. Pemetaan 422 `errors.code`/`errors.lineNo` ke isian di hook atau view yang menyimpan |
| Di luar cakupan | Backend (`BE-PBJ-020`); Daftar Hasil Cek Stok (`verification/stock-check-list-view.jsx`, hanya tampilan); pagu; isian nilai di `pemilihan-penyedia` dan `kontrak-pelaksanaan`; label "Harga Satuan" di Review Keuangan; rupa penanda salah (`DEV_DISCRETION`) |
| Reuse | `BaseInputField` dengan `normalizeValue`, `formatDisplayValue`, dan `inputMode` (pola `f4402a80b`, tanpa pemotongan); `formatQuantityInput`, `formatRupiahPriceInput`, `formatAmount`, `estimateLineTotal` (perkiraan tampilan saja); `isDecimalAllowed` dari response baris dan dari `ProcurementItemOptionResponse` untuk baris baru; design token |
| Acceptance criteria | (1) `AT-PP-97` seluruhnya, termasuk teks 16 digit yang ditandai batas layar. (2) `AT-PP-98` seluruhnya: enam tempat berperilaku sama, baris lama ditandai saat editor dibuka, tampilan baca-saja tidak menandai, dan 422 tersimulasi menandai baris atau total tanpa mengosongkan isian lain. (3) Tidak ada lagi `type="number"` pada keenam isian, dan `NEED_PLAN_LINE_INPUT_LIMITS` sudah tidak ada (bukti grep). (4) Untuk isian sah, payload yang terkirim sama dengan nilai yang diketik; untuk isian salah, tidak ada request (bukti jaringan Playwright). (5) Bunyi pesan sama dengan `PBJ-PP-VAL` 1.5 |
| Verifikasi | Gerbang keputusan base component dengan baris `UI GATE`; ESLint pada berkas terkait; build oleh pengguna (agent tidak menjalankan `npm run build` atau `npm run dev`); checklist konsistensi UI beserta grep anti-regresi; uji layar Playwright dengan aktor non-SuperAdmin pada fixture lewat API. Matriks `Wfl` uji `PBJ-RKB` dipasang lalu dicabut untuk mencapai Review Keuangan; data uji dihapus lunak dengan konfirmasi terpisah |
| Risiko / pemilik | Review Keuangan butuh rencana di langkah Keuangan, padahal konfigurasi `Wfl` dev untuk `PBJ-RKB` belum aktif (syarat K-A1); matriks uji dipasang lewat API. Format Indonesia membaca "1.234" sebagai seribu dua ratus tiga puluh empat; perkiraan nilai baris yang tampil membantu pengguna melihatnya. Pemilik: builder frontend |
| DoD | Kriteria (1)–(5) terbukti; laporan `task/report/frontend/FE-PBJ-014.md` (di repository backend); tanda status roadmap dan `requirement-traceability.md` |
| Dependency | `FE-PBJ-005` ✅, `FE-PBJ-008` ✅, `FE-PBJ-011` ✅, `BE-PBJ-020` ✅ |
