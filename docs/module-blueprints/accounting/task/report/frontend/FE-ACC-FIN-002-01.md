# Laporan Perubahan Frontend — `FE-ACC-FIN-002-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-002-01` |
| Judul | Halaman Kunci Grup Akun dan butir Tindakan periode |
| Slice | `FIN-10` — kunci/buka grup COA per periode (ACC-FIN-002) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 7, kartu `FE-ACC-FIN-002-01` |
| Trace | `ACC-DEC-229` butir 4, `231` butir 4, `233`, `234`, `235` butir 10, 13; `FR-FIN-095`, `097`..`099`; `03-frontend-architecture.md` bagian 21 (skema `FE-K1`) |
| Contract version | `ACC-API-0.23` — `approved` Rizki 3 Desember 2026 (`GATE-DESAIN-1203`) |
| Wewenang UI | Brief `ACC-DEC-234` (butir Tindakan di baris periode, rute `/corporate/accounting/periods/[slug]/account-group-locks`, isi halaman, tanpa menu baru, tanpa kunci multi-bulan); `DEV_DISCRETION` bagian 21.1 (bentuk pohon, letak kolom, ikon butir, bunyi keadaan kosong, letak riwayat) |
| Dependency | `BE-ACC-FIN-002-01` ✅; `BE-ACC-FIN-002-02` ✅ |
| Klasifikasi | `MEDIUM` — satu layar anak baru, satu butir menu baris, satu slice baru, satu perluasan aditif komponen bersama `ConfirmModal` |
| Task mode | `FRONTEND` (perintah Rizki "lanjut build-module-frontend FE-ACC-FIN-002-01"); laporan ini di backend lewat wewenang sempit laporan task |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` (`src/**`); skrip uji `test-with-agy/accounting/fin-002-01-20261203/` (tidak dilacak) |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `de1874450` (`RizkiV2`, sama dengan origin) |
| Commit backend yang dijadikan rujukan | `19e6bec3` (`rizkiG`) + `BE-ACC-FIN-002-01` ✅ dan `002-02` ✅ (belum di-commit; migration `20261203022621_AddAccountGroupLock` diterapkan; DLL 09:59:08) |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji layar 11/11 skenario `PASS` (tiga putaran; kegagalan putaran pertama seluruhnya cacat skrip, bagian 6), `eslint` 8 berkas 0 galat 0 peringatan, kedua rute terkompilasi `200` di `next dev` Rizki; `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

---

## 1. Keadaan yang ditemukan di awal

Backend kunci grup (`002-01`, `002-02`) sudah berdiri, tetapi tidak ada layar untuk memakainya: Accounting Manager
hanya dapat mengunci lewat API. Layar Periode Akuntansi punya menu Tindakan per baris (Tutup Periode, Tutup
Sementara, Tutup Permanen, Buka Kembali) dan layar anak Daftar Periksa Penutupan sebagai pola. `ConfirmModal` hanya
punya isian alasan **wajib**, padahal dialog Kunci butuh catatan **opsional**.

## 2. Proses bisnis dari sisi pengguna

1. Accounting Manager membuka **Periode Akuntansi**, menekan **Tindakan** pada baris bulan yang dikehendaki, lalu
   **Kunci Grup Akun**.
2. Halaman menampilkan ringkasan periode, pohon grup akun beserta statusnya, dan riwayat kunci periode itu.
3. **Kunci**: dialog memberi tahu jumlah jurnal dalam proses yang akan tertahan beserta contoh nomornya; catatan boleh
   dikosongkan. Sesudah dikonfirmasi, toast memuat pesan backend dan tabel serta riwayat dimuat ulang.
4. **Buka**: dialog meminta alasan (tombol mati selama kosong) dan memberi tahu bila grup leluhur masih mengunci.
5. Penolakan backend tampil di dalam dialog; dialog tetap terbuka.
6. Pada periode Tutup Permanen halaman hanya-baca dengan catatan; tanpa hak `Close`/`Reopen` tombolnya mati beserta
   keterangan (konvensi layar periode); tanpa hak `Read` muncul akses ditolak.

**Contoh nyata dari uji.** Dialog Kunci untuk 1-1000 Kas dan Setara Kas Januari 2031 menulis "5 jurnal dalam proses
menyentuh grup ini (1 Draft, 3 Menunggu Persetujuan, 1 Ditolak) dan akan tertahan saat diajukan atau disahkan:
JU/2031/01/00001, JU/2031/01/00008, …". Sesudah 1-5000 dikunci, baris 9901 di bawahnya berstatus "Terkunci oleh 1-5000".

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`accounting-period-view.jsx` (menu Tindakan), `use-accounting-period.jsx` (`usePermission`), `period-closing-view.jsx`
+ `use-period-closing.jsx` + `accounting-period-closing-slice.jsx` + `period-closing-constants.jsx` +
`periods/[slug]/closing/page.jsx` (pola layar anak periode), `accounting-period-constants.jsx` (`PERIOD_STATUS_LABELS`,
`ACCOUNTING_PERIOD_PERMISSION(_COPY)`), `chart-of-account-utils.jsx` (`formatDateTime`, `formatDateOnly`, `safeString`,
`createToast`), base component `confirm-modal`, `data-table`, `status-badge`, `summary-grid`, `information-alert`,
`base-text-field`, `access-denied-gate`, `toast-stack`, `hero`, `base-button`; `store.jsx`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/app/corporate/accounting/periods/[slug]/account-group-locks/page.jsx` | Baru | Rute, pola `[slug]/closing/page.jsx` |
| `src/components/view/corporate/accounting/accounting-period/account-group-lock/account-group-lock-view.jsx` | Baru | Skema `FE-K1`: Hero + Kembali, `SummaryGrid` (stacked), catatan Tutup Permanen, tabel grup berindentasi, riwayat berhalaman, dua dialog, toast |
| `src/lib/hooks/corporate/accounting/accounting-period/use-account-group-lock.jsx` | Baru | Muat overview + riwayat, hak `Close`/`Reopen`, dialog, peringatan jurnal dalam proses (batal permintaan lama), kirim kunci/buka, galat ke dialog |
| `src/lib/constants/corporate/accounting/accounting-period/account-group-lock-constants.jsx` | Baru | Config layar, lencana tindakan, `resolveGroupLockTone`, `describePendingJournals`, `buildAccountGroupLockHref` |
| `src/lib/state/slice/corporate/accounting/accounting-account-group-lock-slice.jsx` | Baru | Lima thunk, normalisasi dua ejaan, `requestId` untuk peringatan |
| `src/style/corporate/accounting/account-group-lock-view.module.css` | Baru | Kartu bagian, indentasi `--group-depth`, dialog — hanya token |
| `src/lib/state/store.jsx` | Diperbarui | +1 impor, +1 reducer `accountingAccountGroupLock` |
| `src/components/view/corporate/accounting/accounting-period/accounting-period-view.jsx` | Diperbarui | +1 butir Tindakan "Kunci Grup Akun" (semua status), +1 impor |
| `src/components/features/base-features/confirm-modal.jsx` | Diperbarui (EXTEND aditif) | + prop `showReason` (bawaan `false`): isian tampil tanpa tanda wajib dan tanpa menahan tombol; `aria-required` mengikuti `requireReason` |

Nol baris komentar baru; `globals.css` tidak disentuh.

### 3.3 Kepatuhan arsitektur frontend

**Tabel keputusan komponen.** `UI GATE: 12 elemen — REUSE 11, EXTEND 1, COMPOSE 0, WRAP 0, NEW 0`

| Kebutuhan UI | Kandidat base | Bukti | Status | Rekomendasi yang dijalankan |
|---|---|---|---|---|
| Header + Kembali | `Hero`, `BaseButton` | pola `period-closing-view.jsx` | REUSE | — |
| Akses ditolak | `AccessDeniedGate` | sama | REUSE | — |
| Ringkasan periode | `SummaryGrid` | prop `layout="stacked"` dipakai `control-account-reconciliation-view.jsx` | REUSE | `stacked` (lihat bagian 6, perbaikan tampilan) |
| Catatan Tutup Permanen | `InformationAlert` | prop `variant`, `closable` | REUSE | — |
| Tabel grup berindentasi | `DataTable` | `pagination={false}`, kolom `render` | REUSE | Indentasi lewat variabel CSS dinamis `--group-depth` |
| Status kunci | `StatusBadge` | status `danger`/`warning`/`active` | REUSE | — |
| Tombol Kunci/Buka | `BaseButton` | `size="sm"`, `disabled`, `title` | REUSE | — |
| Dialog Kunci + catatan opsional | `ConfirmModal` | isian hanya saat `requireReason` (wajib); 466 berkas memakai `ConfirmModal`, 254 dengan `requireReason` | **EXTEND** | Opsi A (prop aditif `showReason`) |
| Dialog Buka beralasan | `ConfirmModal` | `requireReason`, `maxReasonLength`, `children` | REUSE | — |
| Riwayat berhalaman | `DataTable` + `Pagination` | pola riwayat penutupan | REUSE | — |
| Toast | `ToastStack` | — | REUSE | — |
| Butir Tindakan | `BaseButton as={Link}` di menu yang ada | pola butir "Tutup Periode" | REUSE | — |

Pilihan yang disajikan untuk EXTEND (sebelum kode ditulis): **A** prop aditif `showReason` — direkomendasikan dan
dijalankan, perilaku bawaan tidak berubah; **B** `textarea` react-bootstrap mentah di `children` — gaya terduplikasi;
**C** dialog tanpa catatan — menyimpang dari §21.4.

**Grep anti-regresi checklist konsistensi UI** (CSS dan JSX baru): warna literal 0; `<button`/`btn-*` mentah 0;
`<table` 0; util `fw-`/`fs-` 0; `!important` 0; komentar baru 0. Tipografi CSS baru seluruhnya token `--font-size-*`
(weight 600 seperti layar Penutupan) dan hanya mengatur elemen milik layar ini. Inline style hanya untuk nilai
dinamis `--group-depth`.

**Selisih dari desain (dicatat, tidak sepihak).** Desain §21.4 menulis "tanpa hak: tombol tidak tampil"; konvensi layar
periode yang ada (`ACCOUNTING_PERIOD_PERMISSION_COPY`: "Tombolnya tetap tampil — menyembunyikannya membuat petugas
mengira fitur itu tidak ada") menampilkannya **mati beserta keterangan**. Konvensi proyek yang diikuti, sesuai
hierarki wewenang §21.1.

## 4. State yang ditangani di layar

| Keadaan | Penanganan |
| --- | --- |
| Memuat | `SummaryGrid loading`, `DataTable loadingText` ("Mengambil kunci grup akun...", "Mengambil riwayat kunci grup...") |
| Kosong | "Badan hukum ini belum memiliki akun grup di Bagan Akun."; "Belum ada riwayat kunci grup pada periode ini." |
| Gagal | Overview gagal → galat halaman / `AccessDeniedGate` (`403`); riwayat gagal → `InformationAlert` tanpa menghilangkan tabel grup; peringatan gagal → dialog tetap dapat dikonfirmasi |
| Tanpa hak | `Read` → akses ditolak; `Close`/`Reopen` → tombol mati + `title` |
| Basi | Membuka dialog Kunci selalu meminta ulang peringatan; permintaan lama dibatalkan dan respons basi dibuang (`requestId`) |
| Kirim ganda | Tombol dialog mati selama aksi berjalan; backend tetap menolak kunci ganda `409` |
| Aksesibilitas | Status berupa teks (bukan warna saja), penanda nonaktif teks "(nonaktif)", dialog lewat modal bawaan (fokus, Esc) |

## 5. Endpoint yang dikonsumsi

#### Corporate / Accounting / Accounting Period

Base URL: `api/v1/corporate/accounting/periods`

| Method | Path | Kegunaan di layar | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/{id}/account-group-locks` | Ringkasan dan tabel grup | `AccountingPeriod : Read` |
| `GET` | `/{id}/account-group-locks/history` | Riwayat | `AccountingPeriod : Read` |
| `GET` | `/{id}/account-group-locks/{accountId}/pending-journals` | Peringatan di dialog Kunci | `AccountingPeriod : Read` |
| `POST` | `/{id}/account-group-locks` | Kunci | `AccountingPeriod : Close` |
| `POST` | `/{id}/account-group-locks/{accountId}/unlock` | Buka | `AccountingPeriod : Reopen` |

Delta kontrak: nol. Layar memakai bentuk `ACC-API-0.23` apa adanya; `lockedByAncestor` dibaca sebagai leluhur
terdekat **tidak termasuk dirinya**.

## 6. Verifikasi

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 8 berkas | 0 galat, 0 peringatan (dijalankan ulang sesudah perbaikan tampilan) | `PASS` | Keluaran perintah |
| Kompilasi rute di `next dev` Rizki | `/corporate/accounting/periods` `200`; `/corporate/accounting/periods/{id}/account-group-locks` `200` | `PASS` | `curl` |
| Uji layar putaran 1 (`04-uji-layar.mjs`) | 5/10: `L1`, `L3`, `L3b`, `L5`, `L7` `PASS`. Gagal karena skrip: `L2`, `L6` (predikat respons mencocokkan navigasi halaman Next, bukan `/api/v1/`), `L8a` (label tombol "Ajukan Jurnal", bukan "Ajukan"), `L8b` (1-6000 nonaktif sehingga bukan pilihan induk), `L4` (syarat tidak tercatat terpisah) | — | `04-uji-layar-putaran1.json` |
| Uji layar putaran 2 (perbaikan skrip, `ONLY=L2,L3,L4,L7,L8a,L8b,L6`) | 6/7: `L2`, `L3`, `L4` (8/8 sub-syarat), `L7`, `L8b`, `L6` `PASS`; `L8a` gagal label tombol | — | `04-uji-layar-putaran2.json` |
| Uji layar putaran 3 (`ONLY=L8a`) | 1/1 `PASS` | `PASS` | `04-uji-layar.json`, `L08a-tolak-ajukan-jurnal.png` |
| `L1b` menu pada periode Tutup Sementara 2019 (`06-menu-tahun-2019.mjs`, baca saja) | 3/3 baris memuat butir dan tautan benar | `PASS` | `06-menu-tahun-2019.json`, `V04-menu-tahun-2019.png` |
| Pemeriksaan tampilan (tangkapan layar) | Ditemukan cacat: kartu "Rentang Tanggal" di `SummaryGrid` tata letak `inline` menurunkan judul satu huruf per baris dan memotong nilai → diperbaiki `layout="stacked"`; tangkapan ulang benar | `PASS` sesudah perbaikan | `L03b-sesudah-kunci-1-5000.png` (sebelum), `V01-halaman.png`, `V02-dialog-kunci.png`, `V03-menu-tindakan.png` (sesudah) |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — repository tanpa Jest; kesepakatan kerja Rizki | — | — |
| `npm run build` | `NOT RUN` — milik Rizki | — | — |

**Uji manual kontrol interaktif** (skenario Playwright terhadap server Rizki): menu Tindakan buka/tutup per baris,
dialog Kunci (peringatan dimuat, catatan opsional, Batal tanpa efek), dialog Buka (tombol mati saat alasan kosong,
hidup sesudah diisi), penolakan di dialog, pemuatan ulang tabel/riwayat sesudah aksi, halaman riwayat.

**Data yang tertinggal (izin Rizki 3 Desember 2026):** riwayat kunci di 2031-01 bertambah (uji layar mengunci/membuka
1-5000, 9901, dan 1-1000 lewat layar dan API); **nol kunci berlaku** di akhir setiap putaran; Draft uji JU/2031/01/00009,
00010, 00011 dibuat lalu dihapus (nomor terpakai).

## 7. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Butir Tindakan untuk semua status, tautan benar | `RUNTIME VERIFIED` untuk Terbuka (10 baris 2026) dan Tutup Sementara (3 baris 2019); Tutup Permanen dan Menunggu Persetujuan tidak ada di DB dev — butir dirender tanpa syarat status | `L1`, `L1b`; `accounting-period-view.jsx` (butir di luar blok bersyarat) |
| AC-2 | Tabel grup = API: urutan, status, penanda nonaktif, tanpa hitung ulang | `RUNTIME VERIFIED` | `L2` (19 grup, urutan identik), `L3` (status leluhur dari `lockedByAncestor`) |
| AC-3 | Dialog Kunci: peringatan, catatan opsional, gagal peringatan tetap dapat dikonfirmasi, toast + muat ulang | `RUNTIME VERIFIED` (+ simulasi `route.fulfill` untuk peringatan gagal) | `L3`, `L3b` |
| AC-4 | Dialog Buka: alasan wajib, keterangan leluhur, toast leluhur, penolakan di dialog | `RUNTIME VERIFIED` (+ simulasi `409`) | `L4` |
| AC-5 | Periode Tutup Permanen hanya-baca | Simulasi `route.fulfill` (diizinkan DoD; DB dev tanpa periode `Closed`) | `L5` |
| AC-6 | Tanpa `Close`/`Reopen` tombol mati; tanpa `Read` akses ditolak | `RUNTIME VERIFIED` untuk tanpa `Read` (LOKET, `403`); tombol mati + keterangan terbukti lewat jalur `Closed` (`L5`) — pengguna dengan `Read` tanpa `Close`/`Reopen` tidak ada di DB dev, logikanya `lockBlockedReason`/`unlockBlockedReason` | `L6`, `L5`; `use-account-group-lock.jsx` |
| AC-7 | Riwayat terbaru di atas | `RUNTIME VERIFIED` | `L7` |
| AC-8 | Penolakan terbaca di layar lama tanpa perubahan kode | `RUNTIME VERIFIED` | `L8a` (rincian jurnal, Ajukan `422`, status tetap Draft), `L8b` (form Bagan Akun, `409`, induk tetap) |
| AC-9 | Lint 0 galat; rute terkompilasi | `PASS` | Bagian 6 |

**Definition of Done:** terpenuhi. AC-5 lewat simulasi (diizinkan DoD kartu). Dicatat terbuka: AC-1 untuk status Tutup
Permanen/Menunggu Persetujuan dan AC-6 untuk pengguna `Read` tanpa `Close`/`Reopen` dibuktikan dari source, karena data
semacam itu tidak ada di DB dev.

**Regresi.** Butir menu Tindakan lain (Tutup Periode, Tutup Sementara, Tutup Permanen) tetap tampil (`V03`). `ConfirmModal`:
prop baru bawaan `false`; jalur `requireReason` tetap memberi tanda wajib dan menahan tombol (terbukti `L4` "Alasan
Membuka Kunci *", tombol mati saat kosong). Form Bagan Akun dan rincian jurnal tidak disunting (`L8a`, `L8b`).

## 8. Catatan penutup

| Butir | Isi |
| --- | --- |
| Risiko | `ConfirmModal` dipakai 466 berkas — perubahan aditif, label wajib kini merender spasi di dalam `span` tanda bintang (teks gabungan identik) |
| Temuan | Pola lama: predikat `waitForResponse` wajib memuat `/api/v1/` karena navigasi halaman Next berpola sama — terulang dari temuan `FE-ACC-FIN-013-01` |
| Status Git | Frontend: 3 berkas diubah, 6 berkas baru; belum di-commit. Skrip uji di `test-with-agy` tidak dilacak |
| Langkah Rizki | `npm run build`; commit/push bila diminta |
| Sesudah task ini | ACC-FIN-002 selesai (development): `BE-ACC-FIN-002-01` ✅, `002-02` ✅, `FE-ACC-FIN-002-01` ✅ |
