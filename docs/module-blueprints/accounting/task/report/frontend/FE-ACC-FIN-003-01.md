# Laporan Perubahan Frontend — `FE-ACC-FIN-003-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-003-01` |
| Judul | Menu Alokasi Biaya, pengaturan, dan layar aturan |
| Slice | `FIN-11` — pusat biaya/pusat laba dan alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 8, kartu `FE-ACC-FIN-003-01` |
| Trace | `ACC-DEC-238`..`244`, `249`, `251`..`253`, `255` butir 3–4, 12, 17, 25, 26; `FR-FIN-101`..`104`, `116`, `117`; desain `03-frontend-architecture.md` bagian 22.1–22.5, 22.8–22.10 |
| Contract version | `ACC-API-0.24` — `approved` Rizki 3 Desember 2026 (`GATE-DESAIN-1203B`); diuji runtime di `BE-ACC-FIN-003-01` |
| Wewenang UI | Hierarki 22.1; `DEV_DISCRETION`: pembagian wilayah FE-A1 (dipilih: empat tab), bentuk isian per baris, letak tombol, ikon menu |
| Dependency | `BE-ACC-FIN-003-01` ✅ (BE `471471f7`), `FE-ACC-FIN-008-06` ✅ |
| Klasifikasi | `HEAVY` — 4 layar baru, slice + store, menu bersama |
| Task mode | `FRONTEND`; laporan + baris status di repository backend |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `40272c45c` (`RizkiV2`, sama dengan `origin/RizkiV2`); perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `3c690c61` (`rizkiG`) |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — seluruh cakupan terpasang; ESLint 0 galat; rute baru terkompilasi `200` di `next dev` Rizki; uji layar Playwright 10/10 `PASS` (4 Desember 2026, 08.45–08.50 WIB) + putaran ulang L2/L7/L8 3/3 `PASS` sesudah perbaikan bilah filter kosong; data DB dev dan hak penyetuju kembali seperti sebelum uji. `npm run build` dijalankan Rizki |

---

## 1. Keadaan yang ditemukan di awal

Backend `003-01` sudah menyediakan 12 endpoint pengaturan dan data contoh di DB dev (CC-MMC-00001 Unit Penunjang,
00002/00003 Pusat Laba, peta 4-1000 dan 4-1002, aturan "kg cucian", akun alokasi 5-2004/5-2005). Frontend belum punya
menu, rute, slice, maupun layar Alokasi Biaya.

## 2. Proses bisnis dari sisi pengguna

1. Menu **Akuntansi → Alokasi Biaya** (sesudah Rekap Akun Pajak) membuka halaman dengan kartu **Pengaturan Alokasi**
   berisi empat tab.
2. **Klasifikasi Unit** — tiap unit punya isian peran (Pusat Laba / Unit Penunjang / Belum diklasifikasi). Memilih
   langsung menyimpan; berhasil → toast berisi pesan backend; ditolak `409` → pesan tampil di baris itu dan nilainya tetap.
   Kolom Dipakai menjelaskan mengapa unit tertahan (mis. "Sumber aturan aktif").
3. **Peta Akun Pendapatan** — pohon akun Pendapatan; kolom Peta Langsung berisi isian pusat laba (hanya Pusat Laba
   aktif), kolom Pusat Laba Berlaku menunjukkan hasil pewarisan ("CC-MMC-00002 … dari 4-1000").
4. **Aturan Alokasi** — daftar aturan dengan status, keabsahan, dan tombol Nonaktifkan/Aktifkan (dengan konfirmasi).
   **+ Tambah Aturan** membuka FE-A2; klik dua kali baris membuka FE-A3.
5. **Akun Alokasi** — dua isian akun Beban (Keluar/Masuk), **Simpan Akun Alokasi**, keterangan akun khusus, tombol
   **Buka Bagan Akun**; hanya-baca bila `isLocked`.
6. **FE-A2/FE-A4** — kepala (unit penunjang, satuan, keterangan, aktif) dan tabel Tujuan (pusat laba, angka dasar, porsi
   pratinjau, Hapus) dengan jumlah di bawahnya. Contoh: 1.200 dan 800 → 60,00% dan 40,00%, Jumlah 2.000. Angka ditulis
   format Indonesia (titik ribuan, koma desimal, maks 4 desimal).
7. **FE-A3** — rincian, tabel tujuan dengan porsi dari backend, aksi Kembali / Perbarui / Hapus (konfirmasi "Aturan yang
   dihapus tidak mengubah jurnal alokasi yang sudah dibuat.").

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`account-group-lock-view.jsx` + hook/slice/konstanta/CSS (rujukan terdekat), `budget-view.jsx`, `budget-detail-view.jsx`,
`budget-form-view.jsx`, `budget-lines-editor-view.jsx`, `use-budget*.jsx`, `posting-rule-form-view.jsx`,
`event-type-view.jsx` (saklar status), `asset-stock-take-form-view.jsx` (`afterForm`), `data-table.jsx`,
`data-filter.jsx` (`tabs`), `base-form-control.jsx` (`BaseSelectField` opsi kosong, `BaseTextField`),
`base-editor-view.jsx`, `base-editor-field.jsx`, `base-detail-section.jsx`, `field-normalizer-config.jsx`,
`input-normalizer-utils.jsx`, `use-accounting-legal-entity.jsx`, `use-permission.jsx`, `access-denied-utils.jsx`,
`filter-menu-items-by-permission.jsx`, `menu-items.jsx`, `store.jsx`, `accounting-chart-of-account-slice.jsx`; backend
`CostAllocationController`, DTO, `ChartOfAccountController.GetOptions`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/accounting/cost-allocation/page.jsx`, `cost-allocation-client.jsx` | Baru — rute FE-A1 |
| `src/app/corporate/accounting/cost-allocation/rules/create/page.jsx`, `rules/[slug]/page.jsx`, `rules/[slug]/update/page.jsx` | Baru — rute FE-A2/A3/A4 pola Anggaran (token rute privat) |
| `src/components/view/corporate/accounting/cost-allocation/cost-allocation-view.jsx` | Baru — FE-A1 wilayah Pengaturan (empat tab) |
| `src/components/view/corporate/accounting/cost-allocation/rule/cost-allocation-rule-form-view.jsx` | Baru — FE-A2/FE-A4 |
| `src/components/view/corporate/accounting/cost-allocation/rule/cost-allocation-rule-detail-view.jsx` | Baru — FE-A3 |
| `src/lib/hooks/corporate/accounting/cost-allocation/use-cost-allocation.jsx` | Baru — muat 4 wilayah + pilihan akun, simpan per baris, saklar, akun alokasi |
| `src/lib/hooks/corporate/accounting/cost-allocation/use-cost-allocation-rule-editor.jsx`, `use-cost-allocation-rule-detail.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-cost-allocation-slice.jsx` | Baru — 12 thunk, `requestId` per daftar |
| `src/lib/state/store.jsx` | +2 baris (CRLF dipertahankan) |
| `src/lib/constants/corporate/accounting/cost-allocation/cost-allocation-constants.jsx` | Baru — config, tab, salinan teks, field editor |
| `src/utils/corporate/accounting/cost-allocation/cost-allocation-utils.jsx` | Baru — parse/format angka dasar, pilihan unit/akun, urutan pohon, pratinjau |
| `src/style/corporate/accounting/cost-allocation-view.module.css` | Baru — token desain saja |
| `src/utils/menu-sidebar/menu-items.jsx` | +6 baris butir Alokasi Biaya (ikon `RiFlowChart` yang sudah diimpor; CRLF dipertahankan) |

### 3.3 Kepatuhan arsitektur frontend

Rute tipis; view tanpa Axios; request lewat `InstanceAxios` di slice dengan `signal`; slice terdaftar; konstanta dan
util terpisah; tidak ada baris komentar baru; `globals.css` tidak disentuh. Menu tanpa `requiredPermission`, sama dengan
butir Akuntansi lain.

**UI GATE: 11 elemen — REUSE 6, EXTEND 0, COMPOSE 5, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Butir menu | pola `menu-items.jsx` | REUSE | Sesudah Rekap Akun Pajak |
| Kepala layar | `Hero` + `AccountingHeroLegalEntity`, `AccessDeniedGate`, `ToastStack` | REUSE | — |
| Pembagian Pengaturan | `DataFilter` `tabs` + `DataTable` | COMPOSE | Opsi A (tab) dipilih; B bertumpuk dan C kartu CSS sendiri ditolak |
| Klasifikasi per baris | `DataTable` + `BaseSelectField` (`error`) | COMPOSE | `409` di baris |
| Pohon peta | `DataTable` + `BaseSelectField` + indentasi CSS module | COMPOSE | Pola sel grup Kunci Grup Akun |
| Daftar aturan + saklar | `DataTable` + `StatusBadge` + `BaseButton` + `ConfirmModal` | REUSE | Pola Jenis Kejadian |
| Akun Alokasi | `DataTable` + `BaseSelectField` + `InformationAlert` | COMPOSE | Simpan di aksi `DataFilter` |
| Editor aturan | `BaseEditorView` + `afterForm` (`DataFilter` + `DataTable`) | COMPOSE | Pola form Inventarisasi Aset |
| Angka dasar | `BaseTextField` tanpa normalizer + util parse | REUSE | Lihat temuan di bagian 8 |
| Rincian aturan | `BaseDetailView` + `BaseDetailSection` + `DataTable` | REUSE | Pola Rincian Anggaran |
| Konfirmasi | `ConfirmModal` | REUSE | — |

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks muat per tab ("Mengambil unit biaya...", dst.) di `DataTable`; "Menyimpan..." di baris yang sedang disimpan |
| Kosong | Kalimat bagian 22.4 per tab; editor: "Tidak ada Unit Penunjang tanpa aturan…", "Tambahkan sekurang-kurangnya satu tujuan." |
| Gagal | `InformationAlert` merah + tombol Coba lagi; penolakan simpan tampil di baris, di isian, atau di dialog |
| Tanpa hak akses | `AccessDeniedGate` bila `GET` 403; tanpa `Update`: keterangan "Anda hanya dapat melihat pengaturan alokasi.", isian dan tombol ubah tidak tampil |
| Basi | Ganti badan hukum membuang hasil lama (`requestId`) |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Cost Allocation`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/cost-allocation/cost-centers` | Tab Klasifikasi, pilihan unit editor | `CostAllocation : Read` |
| `PUT` | `/v1/corporate/accounting/cost-allocation/cost-centers/{id}/classification` | Isian per baris | `CostAllocation : Update` |
| `GET`/`PUT` | `/v1/corporate/accounting/cost-allocation/revenue-account-mappings[/{accountId}]` | Tab Peta | `Read` / `Update` |
| `GET`/`POST` | `/v1/corporate/accounting/cost-allocation/rules` | Tab Aturan, FE-A2 | `Read` / `Update` |
| `GET`/`PUT`/`DELETE` | `/v1/corporate/accounting/cost-allocation/rules/{id}` | FE-A3/FE-A4 | `Read` / `Update` |
| `PATCH` | `/v1/corporate/accounting/cost-allocation/rules/{id}/status` | Saklar | `Update` |
| `GET`/`PUT` | `/v1/corporate/accounting/cost-allocation/settings` | Tab Akun Alokasi | `Read` / `Update` |

#### `Corporate / Accounting / Master Data / Chart of Account`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/master-data/chart-of-accounts/options` | Pilihan akun Beban (disaring jenis Beban, bukan control account) | `ChartOfAccount : Read` |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 13 berkas/folder tersentuh | 0 galat, 0 peringatan, kode keluar 0 | `PASS` | Keluaran perintah, 4 Desember 2026 |
| Nol baris komentar baru | `grep` `//`, `/*`, `*` pada berkas baru: nihil | `PASS` | `grep` |
| CRLF `store.jsx`, `menu-items.jsx` | 619/619 dan 6297/6297 baris CRLF | `PASS` | Hitung `\r\n` |
| Kompilasi rute di `next dev` Rizki (AC-9) | `/cost-allocation`, `/rules/create`, `/rules/abc`, `/rules/abc/update` → `200` (4,1 dtk kompilasi pertama); pembanding `/budgets` `200` | `PASS` | `curl`, 4 Desember 2026 |
| Uji layar `06-uji-layar.mjs` L1..L10 | 10/10 `PASS`: L1 menu (urutan Rekap Akun Pajak < Alokasi Biaya < Rekonsiliasi, klik membuka FE-A1); L2 tabel = API; L3 ubah/kosongkan klasifikasi CC-MMC-00004 + `409` CC-MMC-00001 di baris; L4 peta 4-1004 → CC-MMC-00003 lalu Tanpa peta (kembali "dari 4-1000"), pilihan hanya CC-MMC-00002/00003; L5 saklar + klik dua kali; L6 rincian (porsi 65,22%/34,78%), konfirmasi hapus, FE-A4 sumber hanya-baca, 1.500 → 1.600 pratinjau 66,67%, simpan, dipulihkan lewat API; L7 FE-A2 (sumber hanya CC-MMC-00005, galat isian, pratinjau 60,00%/40,00% Jumlah 2.000, `409` di isian lewat `route.fulfill`, simpan `201` → rincian → hapus `200`); L8 akun alokasi (Simpan mati tanpa perubahan, 5-1001 `409` tampil, `isLocked` lewat `route.fulfill` hanya-baca, Buka Bagan Akun); L9 LOKET akses ditolak; L10 penyetuju dengan `Read` saja tanpa isian/tombol ubah | `PASS` | `06-uji-layar.json`, 17 PNG di `test-with-agy/accounting/fin-003-01-20261203/` |
| Putaran ulang L2, L7, L8 sesudah perbaikan bilah filter kosong | 3/3 `PASS`; PNG `L08a` diperiksa — bilah kosong hilang | `PASS` | `06-uji-layar-L2-L7-L8.json` |
| Hak sementara penyetuju (izin Rizki 4 Desember 2026) | `07-hak-penyetuju.mjs`: beri 9 → 10 izin, lama utuh; pulihkan 9 = cadangan, `GET` kembali `403` | `PASS` | `07-hasil-pulihkan.json` |
| Keadaan data sesudah uji | Sama dengan sebelum uji (klasifikasi, peta, aturan 1.500/800, akun 5-2004/5-2005) | `PASS` | `03-regresi-dan-keadaan-akhir.json` |
| `npm run build` | Dijalankan Rizki | `NOT RUN` | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja: tanpa unit test | — | — |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Menu sesudah Rekap Akun Pajak; tanpa `Read` → akses ditolak | `PASS` | L1, L9 |
| AC-2 Klasifikasi = API; toast; `409` di baris | `PASS` | L2, L3; `L03-tolak-409-di-baris.png` |
| AC-3 Peta langsung/efektif; pilihan hanya Pusat Laba aktif | `PASS` | L4 |
| AC-4 Aturan: saklar, keabsahan, Tambah, klik dua kali | `PASS` | L5, L7 |
| AC-5 Editor: sumber tanpa aturan, tujuan Pusat Laba, pratinjau, galat, A4 sumber hanya-baca | `PASS` — galat `409` lewat simulasi `route.fulfill` | L6, L7 |
| AC-6 Rincian Kembali/Perbarui/Hapus + keterangan jurnal lama | `PASS` | L6, L7 |
| AC-7 Akun Alokasi, Buka Bagan Akun, hanya-baca bila `isLocked` | `PASS` — `isLocked` lewat simulasi `route.fulfill` (belum ada `JA` sampai `003-03`) | L8 |
| AC-8 Tanpa `Update`: isian/tombol tidak tampil | `PASS` | L10 |
| AC-9 Lint nol galat; rute `next dev` `200` | `PASS` | Bagian 6 |

**Definition of Done:** terpenuhi — AC-1..AC-9 `PASS`; AC-5 (`409`) dan AC-7 (`isLocked`) memakai simulasi dengan alasan tertulis sesuai kartu. Belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

**Temuan (tidak diperbaiki, di luar cakupan):** normalizer bersama `FIELD_NORMALIZER_TYPES.decimal` membaca titik sebagai
pemisah desimal, padahal tampilannya memakai pemisah ribuan `id-ID`. Angka ≥ 1.000 yang diketik lanjut berubah (mis.
tampil "1.200", ketik "5" → tersimpan 1,2005). Layar ini memakai `BaseTextField` tanpa normalizer dan parser sendiri
(`parseBasisValue`) agar tidak terkena.

**Risiko:** pilihan akun Beban memakai `GET /chart-of-accounts/options` yang menuntut `ChartOfAccount : Read`; pengguna
pengelola alokasi tanpa hak itu melihat peringatan dan tidak dapat memilih akun. Uji layar menulis data DB dev
(klasifikasi CC-MMC-00004 bolak-balik, peta 4-1004 bolak-balik, saklar aturan, ubah 1.500 → 1.600 lalu dipulihkan,
aturan CC-MMC-00005 dibuat lalu dihapus) — dalam izin data uji `BE-ACC-FIN-003-01`; keadaan akhir sama dengan sebelum uji.

**Temuan kedua:** `DataFilter` selalu merender bilah kontrol walau tanpa isian, sehingga muncul bilah kosong membulat (terjadi juga di pemakai lain tanpa isian). Layar ini menyembunyikannya lewat prop `controlsClassName` milik base dengan kelas lokal `emptyFilterBar`; `DataFilter` tidak diubah.

**Langkah berikutnya (lama, sudah dijalankan):** Rizki menyalakan backend dan `next dev`; agent menjalankan uji rute lalu
`NODE_TLS_REJECT_UNAUTHORIZED=0 node test-with-agy/accounting/fin-003-01-20261203/06-uji-layar.mjs` (L10 sesudah
`07-hak-penyetuju.mjs beri`, lalu `pulihkan`).

**Task berikutnya:** `BE-ACC-FIN-003-02` (syarat 11, larangan jurnal manual `JA`, periode `SoftClosed`). Sebelum itu: `npm run build` dan commit bila diminta Rizki.
