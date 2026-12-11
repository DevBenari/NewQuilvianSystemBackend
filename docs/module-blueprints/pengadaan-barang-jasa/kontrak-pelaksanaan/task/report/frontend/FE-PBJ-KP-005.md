# Laporan Perubahan Frontend — `FE-PBJ-KP-005`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-005` |
| Judul | Pemeriksaan, BAST, dan tampilan baca PO/GR |
| Slice | Gelombang 4, blok 3 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 3, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-07` (Purchase Order), `-11` (Serah Terima Barang), `-12` (Pemeriksaan Barang/Jasa, Serah Terima Pengerjaan), `-13` (Catat Pemeriksaan), `-14` (BAST), tab Pemeriksaan & BAST `-03`; `AT-KP-20`, `21`, `22`, `52`; `UAT-KP-06`, `07`; `FR-KP-061` (tampilan baca PO/GR) |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Inspection (`filters/metadata`, daftar, detail, catat, `cancel`), §Procurement BAST (daftar, detail, `document`), §Procurement Contract `purchasing-references`; `PBJ-KP-PERM` (`ProcurementInspection : Read, Create, Cancel`); `PBJ-KP-VAL` (`PBJ-VAL-090`, `171`..`175`, `178`) |
| Wewenang UI | `PBJ-FE-001` (label menu), `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server), `PBJ-FE-004` (hero tanpa tombol, baris saringan satu baris); route, susunan kolom, dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-008` ✅ |
| Klasifikasi | `MEDIUM` — 4 layar daftar baru (satu dipakai dua butir menu, satu dipakai dua menu PO/GR), 1 form, 1 layar detail, 1 tab dan 1 dialog di `-03`, 3 hook baru, 1 service baru, 7 route, 6 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 10 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `8c20708f0` (branch `sukmagpV2`; perubahan `FE-PBJ-KP-004` dan task ini belum di-commit) |
| Commit backend yang dijadikan rujukan | `96491759` (branch `sukmagp`; laporan dan roadmap `FE-PBJ-KP-004` belum di-commit) |
| Tanggal | 10 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(6) terbukti di layar (16 pemeriksaan Playwright `PASS` dalam satu jalan, lihat bagian 6); ESLint 23 berkas exit 0; grep anti-regresi bersih; `npm run build` pengguna `PASS` 10 Desember 2026 10.27.56 atas versi akhir (lebih baru dari seluruh berkas task, terakhir `contract-inspection-form-view.jsx` 10.18.54; tujuh route baru ada di keluaran build) |

---

## 1. Keadaan yang ditemukan di awal

Backend pemeriksaan dan BAST sudah lengkap (`BE-PBJ-KP-008` ✅). Pemeriksaan dicatat sekali simpan: kepala pemeriksaan, baris
barang (dikirim, diterima, ditolak) atau hasil jasa per tahap, BAST untuk yang diterima, dan NCR awal untuk yang ditolak. Server
menolak pencatat kontrak yang mencoba memeriksa (403 `PBJ-VAL-171`), nomor GR ganda dalam satu paket (409 `PBJ-VAL-173`), dan
pembatalan pemeriksaan yang NCR-nya masih terbuka (409 `PBJ-VAL-178`). BAST dapat diunduh sebagai PDF. Daftar nomor PO dan GR
tersedia lewat `GET procurement-contracts/purchasing-references` dengan izin `ProcurementContract : Read`, tanpa izin Finance.

Frontend sesudah `FE-PBJ-KP-004` belum punya menu 9 "Serah Terima Hasil", butir Purchase Order (PO) di menu 7, form Catat
Pemeriksaan, layar BAST, maupun tab Pemeriksaan & BAST di Detail Kontrak. Akibatnya pemeriksa belum dapat mencatat hasil
pemeriksaan dari layar, dan petugas Pengadaan tidak dapat melihat nomor PO/GR tanpa membuka modul Finance.

---

## 2. Proses bisnis dari sisi pengguna

Contoh: SPK kursi roda `SPK-000025` berstatus Aktif dengan 10 kursi roda dan 5 tongkat untuk unit IGD. Vendor mengirim 10 kursi
roda pada 10 Desember 2026.

1. Pemeriksa IGD membuka Detail Kontrak, tab **Pemeriksaan & BAST**, lalu menekan **Catat Pemeriksaan**. Form terbuka dengan
   kontrak terkunci (`?contractId=`). Pemeriksa juga dapat masuk dari **Serah Terima Hasil → Pemeriksaan Barang/Jasa** dan memilih
   kontrak sendiri.
2. Pemeriksa mengisi nomor GR, lalu kuantitas kursi roda: dikirim 10, diterima 8, ditolak 2.
3. Bila pemeriksa menekan **Simpan Pemeriksaan** tanpa NCR, form menahan simpan dan meminta "Catat NCR untuk barang atau
   pekerjaan yang ditolak." Tidak ada request yang terkirim.
4. Pemeriksa menekan **+ NCR**. Barang dan kuantitas 2 terisi otomatis. Pemeriksa memilih tingkat Kritis, tindak lanjut Retur dan
   ganti, dan menulis uraian "Rangka bengkok 2 unit". Data BAST (tanggal, unit penerima, nama penerima, petugas) juga diisi.
5. Sesudah disimpan, kartu **Pemeriksaan tercatat** menyebut `PMR-000028`, `BAST-000027`, dan `NCR-000012 (Kritis)`. Kartu itu
   punya tombol Buka kontrak, Lihat BAST, dan Catat pemeriksaan lain.
6. Tab Pemeriksaan & BAST di Detail Kontrak kini memuat pemeriksaan "dikirim 10 · diterima 8 · ditolak 2", BAST ke-1, dan NCR
   Kritis Terbuka.
7. **Lihat BAST** membuka detail BAST dengan barang diterima "Kursi roda 8". **Unduh BAST** menghasilkan PDF untuk ditandatangani.
8. Bila pemeriksa lain memakai nomor GR yang sama untuk paket ini, server menolak dengan pesan "Nomor GR … sudah dipakai
   pemeriksaan PMR-000028."
9. Pemeriksaan yang salah catat dibatalkan dari tab lewat **Batalkan**. Dialog meminta alasan. BAST-nya ikut batal. Pemeriksaan
   dengan NCR yang masih terbuka tidak dapat dibatalkan; dialog menampilkan "Tutup NCR NCR-000012 lebih dulu."
10. Petugas Pengadaan yang mencatat kontrak tidak boleh memeriksa kontrak itu. Bila ia mencoba, form menampilkan "Anda mencatat
    kontrak ini, sehingga tidak dapat memeriksanya."
11. Petugas Pengadaan membuka **Pesanan & Kontrak → Purchase Order (PO)** dan **Serah Terima Hasil → Serah Terima Barang** untuk
    melihat nomor PO dan GR beserta kontraknya. Tombol **Buka di Finance** hanya tampil bagi pemegang `FinancePurchaseOrder : Read`
    atau `FinanceGoodsReceipt : Read`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Controllers/ProcurementInspectionsController.cs`, `ProcurementBastsController.cs`, `ProcurementContractsController.cs` (backend) | Route, izin, bentuk request/response, dan kode galat |
| `task/report/backend/BE-PBJ-KP-008.md` | Aturan catat sekali simpan, pesan galat, dan unduh PDF |
| `03-frontend-architecture.md` (sub-modul) | Peta menu 7 dan 9, layar `-07`, `-11`..`-14`, tab `-03`, aturan form §4.2 |
| `contract-monitoring-list-shell.jsx`, `use-procurement-document-list.jsx`, `procurement-list-filter.jsx`, `data-filter.jsx` | Kerangka daftar dan baris saringan (`FE-PBJ-KP-004`) |
| `contract-detail-view.jsx`, `contract-detail-tabs.jsx`, `use-contract-detail.jsx` | Pola tab, aksi, dan kartu data basi `-03` |
| `contract-form-view.jsx`, `contract-schedule-editor.jsx` | Pola form berbaris dan galat baris (`styles.lineError` + `InformationAlert`) |
| `confirm-modal.jsx` | `requireReason`, state alasan internal, `onConfirm(event, reason)` |
| `use-permission.jsx`, `purchasing-monitoring-constants.jsx` (Finance) | Cek izin Finance dan route layar Finance |

### 3.2 Berkas yang berubah

Daftar ini hanya memuat perubahan task ini. Perubahan `FE-PBJ-KP-004` yang belum di-commit pada berkas yang sama tidak dihitung.

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint `inspections`, `basts`; 6 route; nada status pemeriksaan, hasil jasa, tingkat dan status NCR; `PURCHASING_REFERENCE_KINDS`; `FINANCE_PURCHASING_PERMISSIONS` |
| `src/lib/services/corporate/procurement/inspection-service.js` | Baru | `fetchInspectionFilterMetadata`, `fetchInspections`, `fetchInspection`, `recordInspection`, `cancelInspection`, `fetchBasts`, `fetchBast`, `downloadBastDocument`, `fetchPurchasingReferences` |
| `src/lib/hooks/corporate/procurement/use-contract-handover-list.jsx` | Baru | Controller daftar PO, GR, pemeriksaan, BAST; varian `ALL`/`SERVICE`; opsi saringan dari `filters/metadata` |
| `src/lib/hooks/corporate/procurement/use-contract-inspection-form.jsx` | Baru | State form `-13`, pemilih kontrak `ACTIVE`, validasi sisi klien, susun body, petakan galat server ke isian/bagian |
| `src/lib/hooks/corporate/procurement/use-contract-bast-detail.jsx` | Baru | Muat detail BAST dan unduh PDF |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Diubah | `loadInspection`, `cancelInspectionRecord` |
| `src/components/view/corporate/procurement/contract/contract-monitoring-list-shell.jsx` | Diubah | Prop `actions` diteruskan ke `DataFilter` (aditif) |
| `src/components/view/corporate/procurement/contract/contract-purchasing-reference-list-view.jsx` | Baru | `-07` Purchase Order dan `-11` Serah Terima Barang (`kind` PO/GR), tombol Buka di Finance |
| `src/components/view/corporate/procurement/contract/contract-inspection-list-view.jsx` | Baru | `-12` Pemeriksaan Barang/Jasa dan Serah Terima Pengerjaan; tombol Catat Pemeriksaan di baris saringan |
| `src/components/view/corporate/procurement/contract/contract-bast-list-view.jsx` | Baru | `-14` daftar BAST |
| `src/components/view/corporate/procurement/contract/contract-bast-detail-view.jsx` | Baru | `-14` detail BAST dan Unduh BAST |
| `src/components/view/corporate/procurement/contract/contract-inspection-form-view.jsx` | Baru | `-13` Catat Pemeriksaan dan kartu Pemeriksaan tercatat |
| `src/components/view/corporate/procurement/contract/contract-inspection-tab.jsx` | Baru | Tab Pemeriksaan & BAST `-03` dan dialog Batalkan pemeriksaan |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Diubah | Tab Pemeriksaan & BAST, izin `ProcurementInspection : Create, Cancel`, dialog Batalkan |
| `src/app/corporate/procurement/contracts/purchase-orders/page.jsx` | Baru | Route `-07` |
| `src/app/corporate/procurement/handovers/{goods-receipts,inspections,inspections/services,inspections/new,basts,basts/[slug]}/page.jsx` | Baru | Enam route menu 9, masing-masing dengan judul metadata; `new` memeriksa GUID `contractId`, `basts/[slug]` memeriksa GUID |
| `src/app/corporate/procurement/contracts/[slug]/page.jsx` | Diubah | Komentar segmen statis ditambah `purchase-orders` |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir Purchase Order (PO) pertama di Pesanan & Kontrak; grup baru Serah Terima Hasil (Serah Terima Barang, Pemeriksaan Barang/Jasa, Serah Terima Pengerjaan, BAST) di antara Monitoring Pelaksanaan dan Evaluasi Penyedia |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan daftar Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Route, endpoint, dan
  nada status berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Style memakai `procurement.module.css` dan
  `base-data-components.module.css` yang sudah ada. Tidak ada berkas CSS yang berubah.
- Aksi memakai `useProcurementAction` (cegah klik ganda, toast). Galat 409 `PBJ-VAL-090` saat membatalkan menutup dialog dan
  memunculkan kartu data basi `FE-PBJ-KP-003`. Galat lain tetap tampil di dalam dialog.
- Tidak ada perubahan perilaku base component. Satu-satunya perubahan pada komponen bersama adalah prop `actions` opsional pada
  kerangka daftar monitoring `FE-PBJ-KP-004`. Tanpa prop itu, rupa keempat daftar monitoring tetap sama.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: daftar monitoring `FE-PBJ-KP-004` untuk `-07`, `-11`, `-12`, `-14`; form kontrak `FE-PBJ-KP-002` untuk form
berbaris `-13`; Detail Kontrak `FE-PBJ-KP-003`/`004` untuk tab, ringkasan, dan dialog.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul daftar | `Hero` | `hero.jsx`, daftar monitoring | `REUSE` | Tanpa tombol (`PBJ-FE-004`) |
| Baris saringan | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl` | `procurement-list-filter.jsx` | `REUSE` | — |
| Tombol Catat Pemeriksaan di baris saringan | `MonitoringListPage` + `DataFilter` `actions` | `data-filter.jsx` sudah menerima `actions` | `EXTEND` | Opsi 1 (prop aditif pada kerangka modul) |
| Tabel berhalaman | `DataTable` + `Pagination` | `data-table.jsx` | `REUSE` | — |
| Sel Kontrak dan Paket · Vendor, tombol Buka | Sel kerangka monitoring | `FE-PBJ-KP-004` | `REUSE` | — |
| Sel hasil pemeriksaan (kuantitas atau hasil jasa) | `StatusBadge` + teks | `status-badge.jsx` | `COMPOSE` | Opsi 2 |
| Sel BAST · NCR dan sel pemeriksaan di daftar BAST | `codeBadge` + teks | daftar monitoring | `COMPOSE` | Opsi 3 |
| Badge status (pemeriksaan, BAST, NCR, kontrak) | `StatusBadge`, `ProcurementStatusBadge` | nada dari konstanta | `REUSE` | — |
| Tombol Buka di Finance | `BaseButton` + `usePermission` | `use-permission.jsx` | `REUSE` | Tampil hanya bila izin sudah termuat dan diizinkan |
| Galat muat dan Coba lagi | `InformationAlert` + `BaseButton` | daftar monitoring | `REUSE` | — |
| Akses ditolak | `AccessDeniedGate` | daftar monitoring | `REUSE` | — |
| Pemilih kontrak `-13` | `BaseSelectField` dengan cari | form kontrak `-02` | `REUSE` | Hanya kontrak `ACTIVE` |
| Form Catat Pemeriksaan | Kartu `section` + `BaseInputField`, `BaseSelectField`, `BaseDateField`, `BaseTextAreaField` | form kontrak `-02` | `COMPOSE` | Opsi 4 |
| Tabel barang diperiksa | `lineTable` isian per baris | `contract-schedule-editor.jsx` | `COMPOSE` | Opsi 5 |
| Bagian NCR awal | `lineTable` + isian base | sama | `COMPOSE` | Opsi 5 |
| Galat per baris | `styles.lineError` + baris `InformationAlert` | form kontrak | `REUSE` | — |
| Kartu Pemeriksaan tercatat | Kartu `section` + `SummaryList` + `BaseButton` | Detail Kontrak tab Ringkasan | `COMPOSE` | Opsi 6 |
| Detail BAST | `Hero` + `SummaryList` + tabel `data-flat-table` | Detail Kontrak | `COMPOSE` | Opsi 7 |
| Unduh BAST | `BaseButton` + unduhan blob | pola unduh lampiran | `REUSE` | — |
| Tab Pemeriksaan & BAST | Tiga kartu `section` + tabel `data-flat-table` | tab Termin dan Kendala | `COMPOSE` | Opsi 8 |
| Dialog Batalkan pemeriksaan | `ConfirmModal` `requireReason` + `InformationAlert` | dialog Selesaikan kendala | `COMPOSE` | Opsi 9 |
| Toast aksi | `ToastStack` lewat `useProcurementAction` | Detail Kontrak | `REUSE` | — |
| Butir menu | `menu-items.jsx` | grup Monitoring Pelaksanaan | `REUSE` | Data menu saja |

Pilihan untuk elemen yang bukan `REUSE`:

1. **Tombol Catat Pemeriksaan di baris saringan.**
   1. `EXTEND` kerangka daftar modul dengan prop `actions` yang diteruskan ke `DataFilter` **(rekomendasi)** — `DataFilter` sudah
      mendukung `actions`; tanpa prop, keempat daftar `FE-PBJ-KP-004` tidak berubah; hero tetap tanpa tombol (`PBJ-FE-004`).
   2. Tombol di hero — melanggar `PBJ-FE-004`.
   3. Hanya dari tab `-03` — pemeriksa harus membuka kontrak lebih dulu; layar Serah Terima Pengerjaan tidak punya jalan masuk.
2. **Sel hasil pemeriksaan.**
   1. Kolom terpisah dikirim/diterima/ditolak — tabel terlalu lebar dan kosong untuk pemeriksaan jasa.
   2. `COMPOSE` satu sel: kuantitas untuk barang, badge hasil dan tahap untuk jasa **(rekomendasi)** — satu kolom untuk dua jenis
      pemeriksaan; dipakai juga di tab `-03`.
3. **Sel BAST · NCR.**
   1. `COMPOSE` `codeBadge` nomor BAST dan ringkasan "1 NCR · 1 terbuka" **(rekomendasi)** — rupa sama dengan sel kode lain.
   2. Dua kolom — menambah lebar tanpa menambah keputusan pengguna.
4. **Form Catat Pemeriksaan.**
   1. `COMPOSE` kartu bertajuk seperti form kontrak `-02` **(rekomendasi)** — pola isian, label wajib, dan galat seragam.
   2. Wizard bertahap — satu simpan menjadi beberapa layar, padahal server mencatat semuanya sekaligus.
5. **Tabel barang diperiksa dan NCR awal.**
   1. `COMPOSE` `lineTable` isian per baris seperti editor tahap kontrak **(rekomendasi)** — galat baris memakai pola yang ada.
   2. `DataTable` — dirancang untuk daftar berhalaman baca saja.
6. **Kartu Pemeriksaan tercatat.**
   1. `COMPOSE` kartu ringkasan dengan tiga tombol lanjut **(rekomendasi)** — pemeriksa langsung tahu nomor BAST dan NCR yang
      terbit.
   2. Langsung pindah ke Detail Kontrak — nomor yang terbit tidak terbaca di tempat pengguna menyimpan.
7. **Detail BAST.**
   1. `COMPOSE` hero, `SummaryList`, dan tabel barang seperti Detail Kontrak **(rekomendasi)** — tanpa komponen baru.
   2. Modal di daftar — tidak dapat ditautkan dari kartu hasil dan tab `-03`.
8. **Tab Pemeriksaan & BAST.**
   1. `COMPOSE` tiga kartu (pemeriksaan, BAST, NCR) seperti tab Termin dan Kendala **(rekomendasi)** — rupa tab `-03` seragam.
   2. Satu tabel gabungan — NCR dan BAST bercampur dengan baris pemeriksaan.
9. **Dialog Batalkan pemeriksaan.**
   1. `COMPOSE` `ConfirmModal` alasan wajib, peringatan NCR terbuka, dan galat server di dalam dialog **(rekomendasi)** — perilaku
      bawaan alasan wajib dipakai apa adanya.
   2. Halaman terpisah — berat untuk satu isian alasan.

Tidak ada status `NEW`. `EXTEND` di butir 1 menambah prop opsional pada komponen modul, bukan mengubah perilaku default base
component, sehingga tidak menunggu keputusan pengguna.

```text
UI GATE: 23 elemen — REUSE 13, EXTEND 1, COMPOSE 9, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks memuat di tabel; detail BAST dan form menampilkan memuat sebelum data kontrak tiba; tombol simpan, batal, dan unduh ber-`loading` |
| Kosong | Daftar: pesan kosong pada saringan beserta saran atur ulang; tab `-03` "Belum ada pemeriksaan.", "Belum ada BAST.", "Tidak ada ketidaksesuaian." |
| Gagal muat | `InformationAlert` dengan pesan server dan tombol **Coba lagi** |
| Tanpa hak akses | `AccessDeniedGate` untuk layar tanpa `Read`. Form `-13` tertutup tanpa `ProcurementInspection : Create`. Tombol Catat Pemeriksaan dan Batalkan hanya tampil bagi pemegang `Create`/`Cancel`; server tetap menjaga (`PBJ-FE-003`) |
| Tolakan server saat catat | Alert "Pemeriksaan belum tercatat" dengan pesan server. Galat dipetakan ke isian: `PBJ-VAL-172`/`173` ke nomor GR, `174` ke bagian barang, `175` ke bagian NCR; selain itu ke alert umum |
| Pemeriksa = pencatat kontrak | 403 `PBJ-VAL-171` → "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya." |
| Validasi isian | Simpan ditahan bila: GR kosong (barang), diterima + ditolak ≠ dikirim, diterima melebihi sisa, data BAST kosong padahal ada yang diterima, ada yang ditolak tetapi NCR belum dicatat, atau tingkat/tindak lanjut/uraian NCR kosong |
| Kontrak tidak berjalan | Pemilih hanya memuat kontrak `ACTIVE`; Simpan Pemeriksaan nonaktif sampai kontrak `ACTIVE` terpilih |
| Pembatalan | Alasan wajib (tombol nonaktif sebelum diisi, maksimal 500 karakter); NCR terbuka diperingatkan di dialog; 409 `PBJ-VAL-178` tampil di dialog |
| Data basi | 409 `PBJ-VAL-090` saat membatalkan → dialog ditutup, kartu "sudah diubah orang lain" dengan **Muat ulang** |
| Pengiriman ganda | `useProcurementAction` mengabaikan klik kedua; dialog tidak dapat ditutup saat menyimpan |
| Izin Finance | Tombol Buka di Finance tersembunyi selama izin belum termuat dan bagi aktor tanpa `FinancePurchaseOrder`/`FinanceGoodsReceipt : Read` |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat daftar.

#### Corporate / Procurement Management / Procurement Inspection

Base `api/v1/corporate/procurement-management/procurement-inspections`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi jenis, status, hasil jasa, tingkat NCR, tindak lanjut | `ProcurementInspection : Read` |
| `GET` | `/` | `-12`; varian `inspectionType=SERVICE`; saringan `inspectionType`, `status` | `… : Read` |
| `GET` | `/{id}` | `rowVersion` dan NCR terbuka saat dialog Batalkan dibuka | `… : Read` |
| `POST` | `/` | Catat pemeriksaan (`contractId`, `inspectionType`, `inspectedAt`, `goodsReceiptNumber` atau `stageId` + `serviceResult`, `notes`, `items[]`, `bast`, `nonConformances[]`) | `… : Create` |
| `POST` | `/{id}/cancel` | Batalkan pemeriksaan (`expectedRowVersion`, `reason`) | `… : Cancel` |

#### Corporate / Procurement Management / Procurement BAST

Base `api/v1/corporate/procurement-management/procurement-basts`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | `-14` daftar; saringan `status` | `ProcurementInspection : Read` |
| `GET` | `/{id}` | `-14` detail | `… : Read` |
| `GET` | `/{id}/document` | Unduh BAST (PDF, nama dari `content-disposition`) | `… : Read` |

#### Corporate / Procurement Management / Procurement Contract

Base `api/v1/corporate/procurement-management/procurement-contracts`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/purchasing-references` | `-07` (`kind=PO`) dan `-11` (`kind=GR`) | `ProcurementContract : Read` |
| `GET` | `/` (`status=ACTIVE`, `search`) | Pemilih kontrak `-13` | `… : Read` |
| `GET` | `/{id}` | Kepala form `-13` dan tab Pemeriksaan & BAST `-03` | `… : Read` |

Izin Finance dibaca dari izin pengguna yang sudah dimuat (`usePermission`), tanpa endpoint tambahan.

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Route memakai segmen path (`/handovers/inspections/services`), bukan query `?type=SERVICE` | Sidebar membuang query string, sehingga butir menu dengan query tidak dapat ditandai aktif (sama dengan F-1 `FE-PBJ-KP-004`). `DEV_DISCRETION` `PBJ-FE-002` |
| F-2 | Buka di Finance membuka daftar Finance (`/finance/purchasing/purchase-orders`, `/goods-receipts`), bukan halaman per nomor PO/GR | Layar Finance tidak punya tautan langsung per nomor. Nomor PO/GR tetap terbaca di baris Pengadaan |
| F-3 | Aturan "ada yang ditolak wajib NCR" ditegakkan di form; aturan "seluruhnya ditolak wajib NCR kritis" diserahkan ke server | Arsitektur frontend §4.2 meminta NCR untuk yang ditolak. `PBJ-VAL-175` tetap diperiksa server, dan pesannya dipetakan ke bagian NCR |
| F-4 | Batalkan hanya tampil pada kontrak `ACTIVE` dan pemeriksaan berstatus Tercatat | Status lain pasti ditolak server. `rowVersion` diambil dari `GET /{id}` saat dialog dibuka, karena baris tab tidak memuatnya |
| F-5 | Catat Pemeriksaan ada di baris saringan `-12` dan di tab `-03`, bukan di hero | `PBJ-FE-004`: hero tanpa tombol. Dari tab, kontrak terkunci lewat `?contractId=` |
| F-6 | Riwayat per pemeriksaan (`GET /{id}/history`) belum ditampilkan, walaupun kolom Reuse roadmap menyebut `procurement-history-panel` | Task ini tidak membuat halaman detail pemeriksaan. Pemeriksaan terbaca di tab `-03`, daftar `-12`, dan detail BAST. Panel riwayat dapat ditambahkan bersama layar NCR `FE-PBJ-KP-006` |
| F-7 | Daftar Serah Terima Barang `-11` hanya memuat GR dari pemeriksaan yang masih berlaku | Perilaku server `purchasing-references kind=GR`. GR dari pemeriksaan yang dibatalkan tidak tampil (`S6b`) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna dan backend `https://localhost:7184`. Backend
dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026 11.44; tidak ada source backend yang lebih
baru). Database `QuilvianNewDevSukma`, lebar 1600 px, hari uji 10 Desember 2026 (WIB). Semua aktor non-SuperAdmin, dibuat lewat
API (`fekp005_fx.py`, run `20261210102054`):

| Aktor | Unit | Izin kontrak dan pemeriksaan | Izin Finance |
| --- | --- | --- | --- |
| `proc` (Tim Pengadaan, pencatat kontrak) | Pengadaan | `ProcurementContract : Read, Create, Update, Submit, Monitor, ReadAllUnits, ReadPrice`; `ProcurementInspection : Read, Create, Cancel` (sengaja, untuk `AT-KP-20`) | Tidak ada |
| `insp` (pemeriksa) | IGD | `ProcurementContract : Read`; `ProcurementInspection : Read, Create, Cancel` | Tidak ada |
| `fin` (pembaca Finance) | Pengadaan | `ProcurementContract : Read, ReadAllUnits`; `ProcurementInspection : Read` | `FinancePurchaseOrder : Read`, `FinanceGoodsReceipt : Read` |
| `appr`, `reqI`, `ver` (pendukung fixture) | — | Penyetuju Wfl uji, peminta, dan verifikator PR | Tidak ada |

Data uji, keduanya `ACTIVE` lewat Wfl `PBJ-KTR` dengan matriks uji `SpecificUser` (dipasang lalu dicabut di akhir fixture):

| Kontrak | Isi | Tahap |
| --- | --- | --- |
| `SPK-000025` (barang, `PKT-000076`, `PO-FKP005-A-…`, Rp 28.975.000, 10 November 2026 – 29 Januari 2027, dicatat `proc`) | Kursi roda 10, tongkat 5; unit IGD | 1: 7 Desember 2026; 2: 20 Desember 2026 |
| `SPK-000026` (jasa, `PKT-000077`, `PO-FKP005-J-…`, Rp 11.400.000, 10 November 2026 – 19 Januari 2027) | Jasa kalibrasi alat; unit IGD | 1: kalibrasi ruang IGD; 2: kalibrasi ruang rawat |

Skrip dan hasil ada di scratchpad sesi: `fekp005_common.py`, `fekp005_fx.py`, `fekp005_pw.cjs`, `cleanup_fekp005.py`,
`fekp005.pw.results.json`, `fekp005_cleanup.log`, `be_fekp005.log`, `fekp005-bast-BAST-000027.pdf`. Tangkapan layar:
`shots/FEKP005-*.png` (13 berkas).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --max-warnings 0` 23 berkas task (6 diubah, 17 baru) | exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi pada berkas baru: hex, `rgb(`/`rgba(`, `font-size`/`font-weight`/`font-family`, `<button`, `btn-*`, `fw-*`, `!important`, `style={{`, `fs-*` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `fs-*` di `menu-items.jsx` (baris baru task ini) | 6 temuan, semuanya ikon menu `className="fs-4"` mengikuti butir menu lain | `PASS` | `git diff` |
| Grep `<table` | 6 temuan: 4 tabel baca membawa `data-flat-table="true"`; 2 tabel isian form `-13` tanpa atribut itu, sama dengan `contract-schedule-editor.jsx` | `PASS` | Keluaran perintah |
| Berkas CSS berubah | 0 | `PASS` | `git status --short` |
| `npm run build` (pengguna, 10 Desember 2026) | Berhasil; `.next/BUILD_ID` 10.27.56; 0 berkas `src` lebih baru; tujuh route baru ada di `.next/server/app/corporate/procurement/` (`contracts/purchase-orders`, `handovers/goods-receipts`, `inspections`, `inspections/services`, `inspections/new`, `basts`, `basts/[slug]`) | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/BUILD_ID`, `.next/server/app/corporate/procurement/handovers/` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `S1` Menu Serah Terima Hasil 4 butir; Pemeriksaan Barang/Jasa aktif; `-12` 200; baris saringan satu baris (8 kontrol, `top` sama); tombol Catat Pemeriksaan di baris saringan | Sesuai | `PASS` | `FEKP005-S1-pemeriksaan.png` |
| `S2a` Dari tab `-03` (`insp`): form terbuka dengan kontrak terkunci; 10/8/2 tanpa NCR → form menahan simpan, tanpa `POST`, pesan "Catat NCR untuk barang atau pekerjaan yang ditolak." | Sesuai | `PASS` | Respons jaringan |
| `S2b` Kriteria (1) `AT-KP-22`, `UAT-KP-06`: + NCR mengisi barang dan kuantitas 2; NCR Kritis + BAST → `POST` 201; kartu "Pemeriksaan PMR-000028 tercatat dengan BAST-000027 dan 1 NCR", kuantitas "dikirim 10, diterima 8, ditolak 2", `NCR-000012 (Kritis)` | Sesuai | `PASS` | `FEKP005-S2-tercatat.png` |
| `S2c` Tab Pemeriksaan & BAST: pemeriksaan 10/8/2 dengan GR, `BAST-000027` ke-1, `NCR-000012` Kritis 2 Retur dan ganti, Terbuka | Sesuai | `PASS` | `FEKP005-S2-tab-pemeriksaan.png` |
| `S2d` Detail BAST: barang diterima "Kursi roda 8"; Unduh BAST → `bast-BAST-000027.pdf`, diawali `%PDF-`, 28.982 byte | Sesuai | `PASS` | `FEKP005-S2-bast-detail.png`, `fekp005-bast-BAST-000027.pdf` |
| `S3a` Kriteria (3) `AT-KP-21`: GR yang sama → 409 `PBJ-VAL-173`; pesan di isian GR "Nomor GR GR-FKP005-A-… sudah dipakai pemeriksaan PMR-000028." | Sesuai | `PASS` | `FEKP005-S3-gr-ganda.png` |
| `S3b` GR diganti → `PMR-000029` (tongkat 5/5/0, tanpa NCR) 201 dengan `BAST-000028` | Sesuai | `PASS` | Respons jaringan |
| `S4a` Kriteria (5): Batalkan `PMR-000029` → tombol nonaktif sebelum alasan diisi; `POST cancel` 200 dengan `expectedRowVersion` dan alasan; pemeriksaan dan `BAST-000028` Dibatalkan | Sesuai | `PASS` | `FEKP005-S4-batal.png` |
| `S4b` Batalkan `PMR-000028`: dialog memperingatkan "NCR masih terbuka: NCR-000012"; 409 → "Tutup NCR NCR-000012 lebih dulu." tampil di dialog | Sesuai | `PASS` | `FEKP005-S4-ncr-terbuka.png` |
| `S5` Serah Terima Pengerjaan: request `inspectionType=SERVICE`; satu baris saringan; menu aktif; Catat dari daftar → pemilih `status=ACTIVE` memuat dua kontrak; tahap 1 + hasil Diterima → 201 `PMR-000030`/`BAST-000029`; baris tampil di daftar jasa | Sesuai | `PASS` | `FEKP005-S5-jasa.png` |
| `S6a` Kriteria (4) dan (6) `-07`: `kind=PO`; baris `PO-FKP005-A-…` `SPK-000025`; 0 tombol Finance bagi `insp`; satu baris saringan; menu PO aktif | Sesuai | `PASS` | `FEKP005-S6-po.png` |
| `S6b` Kriteria (4) dan (6) `-11`: `kind=GR`; GR A (8 diterima) tampil, GR B yang batal tidak tampil; 0 tombol Finance; satu baris saringan | Sesuai | `PASS` | `FEKP005-S6-gr.png` |
| `S6c` Kriteria (6) `-14`: daftar 200, satu baris saringan; saringan Dibatalkan → `status=CANCELLED`, `BAST-000028` Dibatalkan | Sesuai | `PASS` | `FEKP005-S6-bast.png` |
| `S6d` Saringan jenis Barang di `-12` → `inspectionType=GOODS`; pemeriksaan jasa tidak tampil | Sesuai | `PASS` | Respons jaringan |
| `S7` Kriteria (2) `AT-KP-20`, `UAT-KP-07`: `proc` (pencatat `SPK-000025`) mencoba memeriksa → 403 `PBJ-VAL-171`; alert "Pemeriksaan belum tercatat — Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya."; 0 dialog bawaan browser | Sesuai | `PASS` | `FEKP005-S7-pencatat.png` |
| `S8` Kriteria (4): `fin` melihat Buka di Finance di `-07` dan `-11`; tujuan `/finance/purchasing/purchase-orders` dan `/finance/purchasing/goods-receipts` | Sesuai | `PASS` | `FEKP005-S8-gr-finance.png` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]`/`fail:`/`crit:` dari 1.014 baris | `PASS` | `be_fekp005.log` |

Total: **16/16 `PASS`** dalam satu jalan (`node fekp005_pw.cjs all`), tanpa pengulangan.

Uji manual: `PASS` — buka tiap butir menu baru, saringan jenis dan status, Catat Pemeriksaan dari tab dan dari daftar, simpan
tertahan (NCR belum dicatat), simpan berhasil, GR ganda, Batalkan (berhasil dan ditolak), detail dan unduh BAST, serta tombol
Finance dengan dan tanpa izin dijalankan di layar lewat Playwright. Rupa dibandingkan dengan daftar monitoring `FE-PBJ-KP-004` dari
`FEKP005-S1-pemeriksaan.png`, `-S6-po.png`, dan `-S6-bast.png`.

**Tidak dijalankan:**

- Data basi (409 `PBJ-VAL-090`) saat membatalkan: hanya review kode; jalurnya memakai kartu data basi `FE-PBJ-KP-003`.
- `PBJ-VAL-174` (diterima melebihi sisa) dan `PBJ-VAL-175` (seluruhnya ditolak tanpa NCR kritis) dari server: form menahan kasus
  umum lebih dulu; pemetaan galat ke bagian barang/NCR hanya review kode.
- Hasil jasa Ditolak dan Diterima dengan catatan: opsi terbaca di form (`S5`), tetapi hanya Diterima yang disimpan.
- Aktor tanpa `ProcurementInspection : Read` membuka menu 9: hanya review kode (butir Pemeriksaan, Serah Terima Pengerjaan, dan
  BAST dijaga izin itu; layar memakai `AccessDeniedGate`).
- Saringan periode di keempat daftar: komponen sama dengan daftar `FE-PBJ-KP-004`; tidak diuji ulang.
- Lebar layar selain 1600 px. Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-22`, `UAT-KP-06`: 10 kursi roda, 8 diterima, 2 ditolak dengan NCR kritis → BAST 8 unit dan NCR tampil | Terpenuhi | `S2a`..`S2d` |
| (2) `AT-KP-20`, `UAT-KP-07`: pencatat kontrak yang mencoba memeriksa mendapat pesan penolakan | Terpenuhi | `S7` |
| (3) `AT-KP-21`: nomor GR ganda di paket yang sama → pesan menyebut nomornya | Terpenuhi | `S3a`, `S3b` |
| (4) `AT-KP-52`: daftar PO dan GR tampil; tautan Finance tidak tampil tanpa izin Finance | Terpenuhi | `S6a`, `S6b` (tanpa izin), `S8` (dengan izin) |
| (5) Pembatalan pemeriksaan meminta alasan | Terpenuhi | `S4a`, `S4b` |
| (6) Baris saringan satu baris di `-07`, `-11`, `-12`, `-14` | Terpenuhi | `S6a` (`-07`), `S6b` (`-11`), `S1`/`S5` (`-12`), `S6c` (`-14`) |
| Verifikasi roadmap: Playwright pemeriksa, pencatat kontrak, aktor dengan dan tanpa izin Finance | Terpenuhi | Bagian 6: `insp`, `proc`, `fin` |
| Build pengguna (`npm run build`) | Terpenuhi | Bagian 6: build 10.27.56 atas versi akhir |
| DoD: kriteria + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Validasi kuantitas di form memakai toleransi 1e-9 untuk pecahan; server tetap menjadi penentu. Prop `actions` baru pada kerangka daftar monitoring dipakai bersama `FE-PBJ-KP-004`; keempat daftar itu tidak mengirim prop tersebut, sehingga rupanya tidak berubah |
| Peringatan | `InstanceAxios` mengirim event `quilvian:access-denied` pada 403, tetapi selama `S7` tidak ada dialog bawaan browser yang muncul. Galat aksi tampil di form atau dialog dan juga di toast (perilaku `useProcurementAction`) |
| Masalah yang diketahui | Riwayat per pemeriksaan belum tampil (F-6). Tombol Finance membuka daftar Finance, bukan dokumen per nomor (F-2). Admin perlu mencentang `ProcurementInspection : Read, Create, Cancel` untuk pemeriksa di Akses Role; tanpa itu butir Pemeriksaan Barang/Jasa, Serah Terima Pengerjaan, dan BAST tidak tampil dan server menjawab 403. Serah Terima Barang dijaga `ProcurementContract : Read`, sama dengan daftar Purchase Order |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — seluruh entri `git status --short` frontend milik `FE-PBJ-KP-004` atau task ini |
| Data uji | Fixture run `20261210102054` dibersihkan dengan `cleanup_fekp005.py` (dry run lalu apply) atas izin pembersihan data uji soft-delete 30 November 2026: 3 pemeriksaan beserta 2 barang pemeriksaan, 3 BAST, 1 NCR; 2 kontrak beserta 4 tahap, 2 barang tahap, 3 barang, 2 unit, 3 termin; 3 lampiran; 2 paket beserta penetapan, komitmen, RFQ, undangan, penawaran, checklist, dan sumber barang; 1 pagu; PR beserta 3 baris; 3 barang katalog; 2 supplier beserta profil dan kategori; 77 policy; 6 pegawai dan jabatan; 3 unit diberi akhiran `-DEL-<run>`; 6 akun dinonaktifkan dan dikunci. Dry run ulang: 0 baris hidup tersisa pada seluruh tabel hapus lunak. Matriks Wfl uji sudah dikembalikan di akhir fixture. Riwayat dokumen, instance Wfl, dan nomor `SPK-000025`/`000026`, `PMR-000028`..`030`, `BAST-000027`..`029`, `NCR-000012` dibiarkan sebagai jejak audit. Backend yang dijalankan agen sudah dihentikan |
| Interupsi | Satu kali pemadatan konteks sesi (sesudah fixture dibuat, sebelum uji layar); dilanjutkan dari keadaan terverifikasi, tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend), bagian task ini: `M` `procurement-constants.jsx`, `use-contract-detail.jsx`, `contract-detail-view.jsx`, `menu-items.jsx`, `contracts/[slug]/page.jsx`; `??` `contracts/purchase-orders/`, `handovers/`, `inspection-service.js`, `use-contract-handover-list.jsx`, `use-contract-inspection-form.jsx`, `use-contract-bast-detail.jsx`, `contract-purchasing-reference-list-view.jsx`, `contract-inspection-list-view.jsx`, `contract-bast-list-view.jsx`, `contract-bast-detail-view.jsx`, `contract-inspection-form-view.jsx`, `contract-inspection-tab.jsx`; `contract-monitoring-list-shell.jsx` masih `??` dari `FE-PBJ-KP-004`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-006` dapat dimulai (prasyarat `FE-PBJ-KP-005` ✅ dan `BE-PBJ-KP-009` ✅). `FE-PBJ-KP-007` tetap dapat dimulai. `FE-PBJ-KP-008` masih menunggu `FE-PBJ-KP-006` dan `007` |
