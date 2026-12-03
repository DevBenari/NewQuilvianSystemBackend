# Laporan Perubahan Frontend — `FE-ACC-FIN-008-06`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-008-06` |
| Judul | Jenis Pajak di form Bagan Akun dan layar Rekap Akun Pajak |
| Slice | `FIN-9` — laporan pajak Cakupan A (ACC-FIN-008) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 6, kartu `FE-ACC-FIN-008-06` |
| Trace | `ACC-DEC-212`..`217`, `224`; `FR-FIN-084`, `085`, `087`, `089`, `090`; `03-frontend-architecture.md` bagian 20 (isian `FE-C2`/`FE-C3`, baris `FE-C4`, skema `FE-P1`) |
| Contract version | `ACC-API-0.22` — `approved` Rizki 2 Desember 2026 (`GATE-DESAIN-1202B`) |
| Wewenang UI | Brief `ACC-DEC-217` (menu "Rekap Akun Pajak" sesudah Target Pendapatan, rute `/corporate/accounting/tax-account-summary`, CSV, cetak); `DEV_DISCRETION` bagian 20.1 (letak isian, bunyi keterangan, bentuk judul kelompok/subtotal, ikon menu, bunyi keadaan kosong) |
| Dependency | `BE-ACC-FIN-008-06` ✅; `FE-ACC-FIN-001-02` ✅; `FE-ACC-FIN-008-05` ✅ |
| Klasifikasi | `MEDIUM` — satu layar baru (pola Target Pendapatan), satu isian baru di form master yang ada, satu perluasan aditif komponen tabel bersama |
| Task mode | `FRONTEND` (perintah Rizki "lanjut build-module-frontend FE-ACC-FIN-008-06"); laporan ini di backend lewat wewenang sempit laporan task |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2` (`src/**`); skrip uji `test-with-agy/accounting/fin-008-06-20261202/` (tidak dilacak) |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `f9d02ae54` (`RizkiV2`) |
| Commit backend yang dijadikan rujukan | `1d99e57e` (`rizkiG`) + `BE-ACC-FIN-008-06` ✅ (belum di-commit; migration `20261202072107_AddChartOfAccountTaxType` diterapkan) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji layar 12/12 `PASS` (putaran kedua), `eslint` 0 galat; `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT |

---

## 1. Keadaan yang ditemukan di awal

Form Bagan Akun belum punya isian untuk menandai akun pajak, dan belum ada layar yang merangkum saldo akun
pajak. Backend sudah menyediakan kelompok `tax` dan endpoint rekap (`BE-ACC-FIN-008-06`). Komponen tabel
laporan `FinancialStatementTable` hanya membuat **angka** bisa diklik ke Buku Besar, sedangkan AC-7 kartu
meminta **kode akun** yang bisa diklik.

---

## 2. Proses bisnis dari sisi pengguna

| Langkah | Pelaku | Yang terlihat |
| ---: | --- | --- |
| 1 | PIC Pajak | Membuka Tambah/Perbarui Akun. Untuk akun Aset atau Liabilitas, isian **Jenis Pajak** muncul; nonaktif selama "Menerima Transaksi" belum dicentang (keterangan "Jenis pajak hanya untuk akun yang menerima transaksi."); tersembunyi untuk Ekuitas, Pendapatan, Beban |
| 2 | PIC Pajak | Memilih salah satu dari sembilan jenis, atau "Bukan akun pajak", lalu menyimpan. Rincian Akun menulis jenisnya |
| 3 | Staf akuntansi | Membuka menu Akuntansi → **Rekap Akun Pajak**, memilih bulan |
| 4 | Sistem | Menampilkan baris periode, tabel per kelompok "Jenis Pajak — Aset/Liabilitas" (judul, baris akun, subtotal), keterangan kaki "Bukan SPT dan bukan bukti setor" |
| 5 | Staf akuntansi | Mengklik kode akun untuk membuka Buku Besar bulan itu; mengunduh CSV; mencetak |

**Jalur tidak normal.** Belum ada akun bertanda → catatan kuning + tombol **Buka Bagan Akun**, tabel kosong
"Belum ada akun yang ditandai jenis pajak.". Penolakan backend yang menyebut jenis pajak → pesan di bawah isian
Jenis Pajak + toast "Gagal Menyimpan". Tanpa `GeneralLedger : Read` → "Akses Ditolak".

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md` frontend; `rules/frontend/frontend-architecture.md`, `base-component-decision-gate.md`,
`ui-consistency-checklist.md`, `REPORT_TEMPLATE.md`; `chart-of-account-constants.jsx`,
`use-chart-of-account-editor.jsx`, `use-chart-of-account-detail.jsx`, `chart-of-account-utils.jsx`,
`base-editor-field.jsx`, `base-form-control.jsx`; rute dan berkas Target Pendapatan (`revenue-targets/*`,
`revenue-target-view.jsx`, `use-revenue-target.jsx`, `revenue-target-constants.jsx`, `revenue-target-utils.js`,
`revenue-target-view.module.css`); `financial-statement-table.jsx`, `financial-statement-constants.jsx`,
`financial-statement-utils.js`; `accounting-general-ledger-slice.jsx`; `menu-items.jsx`; DTO dan controller
backend `ACC-API-0.22`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/accounting/chart-of-account/chart-of-account-constants.jsx` | + `TAX_TYPE_OPTIONS` (9), `TAX_TYPE_LABELS`, `TAX_TYPE_TEXT`; + isian form `taxType` (select, placeholder "Bukan akun pajak"); + baris rincian `taxType` |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-editor.jsx` | Aturan tampil/nonaktif diturunkan saat render (`taxApplicable` = Aset/Liabilitas **dan** menerima transaksi); nilai dikosongkan lewat `effectiveForm` bila tidak berlaku; nilai awal dari `taxType`; pilihan `taxTypes`; galat backend yang menyebut "jenis pajak" ke `fieldErrors.taxType` |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-detail.jsx` | Format `taxType`: nama jenis, "Bukan akun pajak", atau "Tidak berlaku" untuk Ekuitas/Pendapatan/Beban |
| `src/utils/corporate/accounting/chart-of-account/chart-of-account-utils.jsx` | `buildPayload` selalu mengirim `tax: { taxType }` (kosong = `null`) pada tambah dan ubah |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | + thunk `getTaxAccountSummary`, potongan state `taxAccountSummary*` (pola `requestId`), `clearTaxAccountSummary`, tiga selector |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | **EXTEND aditif**: prop opsional `onOpenAccountCode` dan `accountCodeRangeLabel`; bila diberikan, kode akun baris akun dirender sebagai `BaseButton` ghost ber-`aria-label`. Tanpa prop, tampilan sama seperti sebelumnya |
| `src/utils/menu-sidebar/menu-items.jsx` | + impor `RiPercentLine`; + butir "Rekap Akun Pajak" sesudah Target Pendapatan (CRLF dipertahankan, 0 baris LF-saja) |
| `src/app/corporate/accounting/tax-account-summary/page.jsx`, `tax-account-summary-client.jsx` | **Baru** — rute (pola `revenue-targets`) |
| `src/components/view/corporate/accounting/general-ledger/tax-account-summary-view.jsx` | **Baru** — skema `FE-P1` |
| `src/lib/hooks/corporate/accounting/general-ledger/use-tax-account-summary.jsx` | **Baru** — periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak, buka Buku Besar, buka Bagan Akun |
| `src/lib/constants/corporate/accounting/general-ledger/tax-account-summary-constants.jsx` | **Baru** — config layar, keadaan kosong, salinan teks |
| `src/utils/corporate/accounting/general-ledger/tax-account-summary-utils.js` | **Baru** — normalisasi angka, penyusun baris SECTION/LINE/TOTAL, penanda "(nonaktif)" berupa teks |
| `src/style/corporate/accounting/tax-account-summary-view.module.css` | **Baru** — `screenOnly`, `alertBody`, aturan cetak (konvensi satu modul CSS per layar laporan), hanya token |

### 3.3 Kepatuhan arsitektur frontend

Alur `app/page` → client → view → hook → slice/`InstanceAxios` → utils/constants dipertahankan; tidak ada
request dari `page.jsx` atau komponen UI. Tidak ada Axios instance, provider, abstraksi generik, atau base
component baru. Nol baris komentar pada kode baru.

**Gerbang base component.** `UI GATE: 7 elemen — REUSE 6, EXTEND 1, COMPOSE 0, WRAP 0, NEW 0`.

| Kebutuhan UI | Kandidat base | Bukti | Status | Rekomendasi |
|---|---|---|---|---|
| Header + badan hukum | `Hero`, `AccountingHeroLegalEntity` | `revenue-target-view.jsx` | REUSE | Sama persis |
| Filter periode + Unduh/Cetak/Muat Ulang | `DataFilter`, `FilterSelect`, `BaseButton` | sama | REUSE | Sama |
| Baris periode, keterangan kaki, galat, catatan tanpa akun bertanda + Buka Bagan Akun | `InformationAlert` + `BaseButton` | pola catatan "Buka Anggaran" | REUSE | Sama |
| Tabel kelompok → akun → subtotal | `FinancialStatementTable` | baris SECTION/LINE/TOTAL | REUSE | Judul kelompok = SECTION, subtotal = TOTAL |
| Kode akun bertaut ke Buku Besar | `FinancialStatementTable` | hanya angka yang bisa diklik | EXTEND | Prop opsional `onOpenAccountCode` |
| Penanda nonaktif | label akun | `AccountLabel` | REUSE | Teks "(nonaktif)" disisipkan lewat utility |
| Isian Jenis Pajak, baris rincian | konfigurasi field `BaseEditorView`/rincian | pola isian klasifikasi | REUSE | — |

**Keputusan EXTEND (disajikan sebelum JSX ditulis).** A. Extend `FinancialStatementTable` dengan prop opsional —
**dipilih (rekomendasi)**: memenuhi AC-7 apa adanya, empat laporan lain tidak berubah (dibuktikan regresi `R1`).
B. Reuse tanpa perubahan dengan angka yang diklik — menyimpang dari AC-7. Opsi A tidak mengubah perilaku bawaan,
sehingga tidak menunggu keputusan.

**Checklist konsistensi UI** (`ui-consistency-checklist.md`): modul referensi visual = Target Pendapatan
(`revenue-target-view.jsx`); grep anti-regresi pada berkas baru — warna literal 0, `font-size/weight/line-height`
0, `!important` 0, `prefers-color-scheme` 0, `<button>`/`<table>` mentah 0; dua `style={{ "--statement-depth" }}`
di tabel adalah kode lama bernilai dinamis.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tombol Muat Ulang berputar; tabel menulis "Menyusun rekap akun pajak..." |
| Belum pilih periode | "Pilih periode untuk menampilkan rekap akun pajak."; Unduh dan Cetak mati |
| Kosong — belum ada akun bertanda | Catatan "Belum ada akun yang ditandai jenis pajak. Tandai akun utang pajak, pajak dibayar dimuka, dan PPN di Bagan Akun." + **Buka Bagan Akun**; tabel "Belum ada akun yang ditandai jenis pajak." |
| Kosong — semua akun bertanda nonaktif dan nol | "Seluruh akun bertanda nonaktif dan tidak bersaldo pada periode ini." |
| Gagal | `InformationAlert` "Rekap akun pajak gagal dimuat." + pesan + **Coba lagi** |
| Unduhan gagal | `InformationAlert` dengan pesan backend |
| Tanpa hak akses | `AccessDeniedGate` "Akses Ditolak" |
| Form — isian tidak berlaku | Tersembunyi (Ekuitas/Pendapatan/Beban) atau nonaktif dengan keterangan (belum menerima transaksi) |
| Form — ditolak backend | Pesan di bawah isian Jenis Pajak + toast "Gagal Menyimpan" |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Accounting / Master Data / Chart of Account

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/master-data/chart-of-accounts/{id}` | Nilai awal form ubah dan baris rincian (`taxType`) | `ChartOfAccount : Read` |
| `POST` | `/v1/corporate/accounting/master-data/chart-of-accounts` | Tambah akun + `tax` | `ChartOfAccount : Create` |
| `PUT` | `/v1/corporate/accounting/master-data/chart-of-accounts/{id}` | Ubah akun + `tax` | `ChartOfAccount : Update` |

#### Corporate / Accounting / General Ledger

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/general-ledger/tax-account-summary` | Tabel rekap | `GeneralLedger : Read` |
| `GET` | `/v1/corporate/accounting/general-ledger/tax-account-summary/export` | Unduh CSV | `GeneralLedger : Read` |
| `GET` | `/v1/corporate/accounting/periods` (lama) | Pilihan periode | Layar |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 13 berkas tersentuh | 0 galat, 4 peringatan `react-hooks/set-state-in-effect` di baris lama (`setRouteError`/`setForm` di effect yang sudah ada) | `PASS` (peringatan = `EXISTING WARNING`) | Keluaran perintah |
| Kompilasi rute di `next dev` Rizki | Putaran pertama: **`NEW ERROR`** — jalur impor `base-data-components.module.css` salah ketik di view baru (ESLint tidak menangkapnya), membuat rute 500. Diperbaiki; `tax-account-summary`, `revenue-targets`, `chart-of-accounts` `200` | `PASS` sesudah perbaikan | `curl` status |
| Uji layar Playwright (`05-uji-layar.mjs`) terhadap `next dev` dan backend Rizki | **12/12 `PASS`** putaran kedua (2 Desember 2026 14:43–14:46 WIB). Putaran pertama 5/7 + ERROR karena dua cacat skrip (selektor `openRekap`; rincian dibaca sebelum selesai dirender — dibuktikan `06-jajak-rincian.mjs`) | `PASS` | `05-uji-layar.json`, `P01`..`P10` PNG, `P09-rekap-akun-pajak.csv` |
| `npm run build` | Tidak dijalankan — milik Rizki | `NOT RUN` | — |
| Test otomatis | `AUTOMATED TEST: SKIPPED (opsional) — kesepakatan kerja Rizki: unit test tidak ditulis/dijalankan` | — | — |

**Hasil per skenario.**

| Skenario | Hasil | Inti bukti |
| --- | --- | --- |
| `P1` | `PASS` | Urutan menu: Anggaran → Target Pendapatan → **Rekap Akun Pajak** → Rekonsiliasi Control Account; belum pilih periode → keadaan kosong; Unduh/Cetak mati |
| `P2` | `PASS` | 2026-11 tanpa akun bertanda (`taggedAccountCount 0`): catatan + tabel kosong; Buka Bagan Akun → `/corporate/accounting/chart-of-accounts` |
| `P3` | `PASS` | Tambah Akun tanpa simpan: Pendapatan → isian tersembunyi; Aset belum menerima transaksi → nonaktif + keterangan; dicentang → aktif; pilihan = "Bukan akun pajak" + sembilan jenis |
| `P4` | `PASS` | Perbarui 4-1002 → isian tersembunyi; grup 2-1000 → tampil, nonaktif |
| `P5` | `PASS` | Simpan dari form: 2-2001 PPh 21 dan 1-6001 PPh 23 → `PUT 200` dengan `tax {taxType: 1/3}`; rincian 2-2001 "PPh 21", 4-1002 "Tidak berlaku", 2-1001 "Bukan akun pajak" |
| `P6` | `PASS` (simulasi `route.fulfill`) | `PUT` dipalsukan 400 "Jenis pajak hanya untuk akun Aset dan Liabilitas." → pesan di bawah isian Jenis Pajak + toast "Gagal Menyimpan"; tetap di form |
| `P7` | `PASS` | Rekap 2026-11: "PPh 21 — Liabilitas" lalu "PPh 23 — Aset"; kepala Akun/Saldo Awal/Debit/Kredit/Saldo Akhir; 2-2001 "(nonaktif)" Rp 0 / Rp 1.000.000 / Rp 1.000.000 / Rp 0 = API; subtotal; baris periode "November 2026 · 1 Nov 2026 – 30 Nov 2026"; keterangan "Bukan SPT dan bukan bukti setor" |
| `P11` | `PASS` | Halaman tidak melebar (1585 ≤ 1600) |
| `P8` | `PASS` | Klik kode 2-2001 (`aria-label` "Buka buku besar 2-2001 UJI Utang PPh 21 (nonaktif) untuk November 2026") → Buku Besar `from=2026-11-01&to=2026-11-30` |
| `P9` | `PASS` | Unduh `rekap-akun-pajak_2026-11.csv` (memuat "Bukan SPT", "Subtotal PPh 21 — Liabilitas"); cetak: filter dan tombol tersembunyi, baris periode/tabel/keterangan kaki tercetak |
| `R1` | `PASS` | Regresi `FinancialStatementTable`: Target Pendapatan 4001 tetap dua angka bertaut, kode akun bukan tombol |
| `P10` | `PASS` | LOKET → "Akses Ditolak" |

**Data uji** (izin Rizki 2 Desember 2026, lewat layar): akun uji nonaktif 2-2001 dan 1-6001 dari `BE-ACC-FIN-008-06`
ditandai PPh 21/PPh 23 lewat form Perbarui Akun, lalu **dikosongkan lagi lewat layar yang sama** ("Bukan akun
pajak", `PUT 200 tax {taxType: null}`). Pada putaran pertama yang berhenti karena galat skrip, pengaman di skrip
mengosongkan lewat API. Keadaan akhir: nol akun bertanda. Tidak ada akun atau jurnal baru.

Uji manual: `PASS` — seluruh kontrol interaktif yang berubah (select Jenis Pajak, centang Menerima Transaksi,
pilih periode, unduh, cetak, tautan kode akun, tombol Buka Bagan Akun) diuji di peramban.

**Tidak dijalankan:** `npm run build` (milik Rizki), `test:unit`/`test:e2e` (kesepakatan kerja Rizki), uji di
perangkat tablet (tidak diminta kartu).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Form: tersembunyi untuk Pendapatan, nonaktif tanpa menerima transaksi, aktif dengan sembilan pilihan + "Bukan akun pajak" | Terpenuhi | `P3`, `P4` |
| AC-2 Simpan mengirim `tax { taxType }`; mengosongkan mengirim `null`; Rincian menampilkan nilainya | Terpenuhi | `P5`; pembersihan akhir `PUT tax {taxType:null}` |
| AC-3 Penolakan backend tampil sebagai galat isian atau galat form tanpa memuat ulang | Terpenuhi — simulasi | `P6` (diizinkan DoD kartu) |
| AC-4 Menu sesudah Target Pendapatan; belum pilih periode → kosong, Unduh/Cetak mati | Terpenuhi | `P1` |
| AC-5 Tanpa akun bertanda: catatan + Buka Bagan Akun | Terpenuhi | `P2` |
| AC-6 Kelompok, baris, subtotal, angka = API; penanda nonaktif berupa teks | Terpenuhi — data nyata | `P7` |
| AC-7 Klik kode akun → Buku Besar rentang periode | Terpenuhi | `P8` |
| AC-8 CSV `rekap-akun-pajak_{periode}.csv`; cetak tanpa filter/tombol/catatan; tidak menyebut SPT sebagai judul | Terpenuhi | `P9`, `P7` |
| AC-9 Tanpa `GeneralLedger : Read` → akses ditolak | Terpenuhi | `P10` |
| AC-10 `npm run lint` nol galat; rute `next dev` `200` | Terpenuhi | `eslint` 0 galat; `curl` `200` |
| DoD: laporan; roadmap dan traceability | Terpenuhi | Berkas ini; roadmap revisi 6 ✅ |

Tidak ada butir DoD yang dikecualikan. AC-3 memakai simulasi, sebagaimana diizinkan kartu.

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | ESLint tidak menangkap jalur impor CSS yang salah — rute baru sempat 500 di server Rizki sampai diperbaiki (pelajaran: selalu buka rute di `next dev` sesudah menulis view) |
| Masalah yang diketahui | Pada tangkapan halaman penuh, footer tetap menutupi bagian bawah tabel — efek tangkapan layar yang sama di layar lain, bukan cacat layar ini |
| Dependency backend | `BE-ACC-FIN-008-06` ✅ — belum di-commit; lingkungan lain butuh migration `AddChartOfAccountTaxType` lebih dulu |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Frontend: 7 berkas `M` (`financial-statement-table.jsx`, `chart-of-account-constants.jsx`, `use-chart-of-account-detail.jsx`, `use-chart-of-account-editor.jsx`, `accounting-general-ledger-slice.jsx`, `chart-of-account-utils.jsx`, `menu-items.jsx`), 6 jalur `??` (rute, view, konstanta, hook, utils, CSS) — belum di-commit |
| Langkah berikutnya | `npm run build` oleh Rizki, lalu commit BE + FE 008-06 bila diminta. ACC-FIN-008 kemudian "selesai kecuali 008-07"; 008-07 menunggu `evidence/20` (belum ditulis) |
