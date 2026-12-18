# Laporan Perubahan Frontend — `FE-PBJ-014`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-014` |
| Judul | Isian Jumlah dan Harga Perkiraan tampil apa adanya |
| Slice | Isian Jumlah dan Harga Perkiraan di enam tempat: editor draf dan revisi rencana kebutuhan, Review Keuangan, baris PR, isian cek stok PR, detail rencana paket, dan "Jumlah dialokasikan" di Konsolidasi |
| Roadmap | `../../../roadmap/frontend-roadmap.md` — kartu `FE-PBJ-014`, tabel task, grafik blok 5, dan tabel gelombang (revisi 6) |
| Trace | `PBJ-DEC-154` (a), (e)–(g); `PBJ-DEC-155` (b)–(d); `PBJ-AC-051`; `testing/readiness-report.md` bagian 12: G-C2, syarat K-C2; commit frontend pengguna `f4402a80b` |
| Contract version | `03-frontend-architecture.md` "Amendment 17 Desember 2026"; `PBJ-PP-API` 1.9 (`isDecimalAllowed`, bentuk 422 `errors.code`/`errors.lineNo`, batas angka layar); `PBJ-PP-VAL` 1.5 bagian 1.1 (bunyi pesan); `PBJ-PP-TEST` 1.8 `AT-PP-97`, `AT-PP-98`. Semuanya approved 2026-12-17 (`PBJ-DEC-155`) |
| Wewenang UI | Perilaku isian ditetapkan amandemen 17 Desember. Letak dan nama fungsi baca-periksa bersama serta rupa penanda salah adalah `DEV_DISCRETION`. Tidak ada route, menu, layar, atau gaya baru |
| Dependency | `FE-PBJ-005` ✅, `FE-PBJ-008` ✅, `FE-PBJ-011` ✅, `BE-PBJ-020` ✅ (18 Desember 2026; kini ter-commit di `c4941229`) |
| Klasifikasi | `MEDIUM` — 10 berkas frontend (+658/−146 baris) di lima layar dan satu util bersama, tanpa route, endpoint, state Redux, atau komponen baru; satu unit test baru |
| Task mode | `CROSS-REPO` — frontend sebagai target tulis; laporan dan tanda status di repository backend |
| Target tulis | `V2QuilvianSystemFrontendDev`: berkas cakupan kartu ditambah hook penyimpan (`use-purchase-request-detail.jsx`, `purchase-request-detail-view.jsx`) dan `use-procurement-options.jsx` (bagian 3.5). Repository backend: laporan ini, baris status dan bukti di roadmap serta `requirement-traceability.md` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `7d165f877` (branch `sukmagpV2`; perubahan di working tree, belum di-commit) |
| Commit backend yang dijadikan rujukan | `bf738ffb` + perubahan `BE-PBJ-020` saat dikerjakan; kini `c4941229` (branch `sukmagp`, memuat `BE-PBJ-020`) |
| Tanggal | 18 Desember 2026 |
| Status | ✅ Selesai. Kriteria (1)–(5) terbukti: uji layar 40/40 `PASS` dengan aktor non-SuperAdmin, unit test baru 10/10 `PASS`, ESLint tanpa error, grep kriteria (3) bersih; build pengguna berhasil 18 Desember 2026. Data uji dihapus lunak 18 Desember 2026 sesudah konfirmasi pengguna: data buatan uji layar (cakupan `fe014`) dan fixture `BE-PBJ-020` run `20261217153040` (cakupan `all`) |

---

## 1. Keadaan yang ditemukan di awal

Pada `7d165f877`, keenam isian berperilaku tidak seragam, dan tidak satu pun memakai aturan server `BE-PBJ-020`:

| Tempat | Perilaku lama | Akibat bagi pengguna |
| --- | --- | --- |
| Editor draf dan revisi rencana kebutuhan | Teks dinormalkan `normalizeQuantityInput`/`normalizeRupiahPriceInput` dengan batas `NEED_PLAN_LINE_INPUT_LIMITS` (6 digit bulat, 2 desimal, harga 10 digit) dari `f4402a80b` | Digit berlebih hilang tanpa pesan. Contoh: menempel "1.234.567,5" menjadi angka lain tanpa pemberitahuan |
| Review Keuangan | `type="number" min={0} step="any"` | Peramban menolak koma desimal dan bisa mengosongkan isian tanpa pesan |
| Baris PR dan isian cek stok | `type="number"` pada Jumlah, Harga, Stok Tersedia, Dipenuhi Stok | Sama seperti di atas |
| Detail rencana paket | `type="number"` pada Jumlah | Sama seperti di atas |
| Konsolidasi | `type="number" max={sisa}`; centang baris = teks tidak kosong | Menghapus isian membuat baris tidak terpilih lagi |

Selain itu, layar tidak membaca `isDecimalAllowed`, tidak mengenal batas Rupiah penuh, kapasitas nilai baris, dan batas
layar 15 digit. Jawaban 422 server hanya tampil sebagai pesan halaman, tanpa diarahkan ke baris yang salah.

---

## 2. Proses bisnis dari sisi pengguna

Pola yang sama berlaku di keenam tempat:

1. **Pengguna mengetik atau menempel angka** dalam format Indonesia. Koma adalah pemisah desimal, titik pemisah ribuan
   (kelompok tiga angka). Pada Harga, "Rp" dan spasi boleh ikut. Teks tampil persis seperti diketik, tanpa dipotong
   dan tanpa diformat selama mengetik.
2. **Isian salah langsung ditandai** dengan pesan di bawah isiannya. Urutan pemeriksaan: wajib diisi, bentuk angka,
   lebih dari 0, harga tidak negatif, satuan tidak boleh pecahan, paling banyak 4 desimal, Rupiah penuh, batas layar
   15 digit, lalu kapasitas penyimpanan. Contoh:
   - "1234567,5" pada satuan UNIT → "Baris 1: satuan UNIT tidak boleh pecahan."
   - "2.5" → "Gunakan koma untuk desimal, misalnya 2,5."
   - "Rp 12.500,50" → "Baris 1: harga perkiraan harus dalam Rupiah penuh, tanpa sen."
   - "1234567890123456" → "Angka terlalu panjang untuk diproses layar (paling banyak 15 digit)."
3. **Tombol simpan ditahan** selama ada isian salah. Di dekat tombol tampil daftar baris yang perlu diperbaiki,
   misalnya "3 baris perlu diperbaiki: baris 1, baris 2, baris 3. Simpan draf dan Ajukan ditahan sampai isian yang
   ditandai diperbaiki." Tidak ada request yang terkirim.
4. **Saat pindah fokus**, isian yang sah boleh dirapikan, misalnya "12500" menjadi "Rp 12.500". Isian salah dibiarkan
   apa adanya supaya pengguna melihat apa yang diketiknya.
5. **Saat disimpan**, teks diubah ke angka lewat bentuk kanonik bertitik ("1.234.567" → 1234567, "0,125" → 0.125),
   sehingga payload sama persis dengan nilai yang diketik.
6. **Bila server tetap menolak** dengan 422, pesannya ditempelkan ke isian baris yang disebut `errors.lineNo`, atau ke
   dekat total bila tanpa `lineNo`. Isian lain tidak dikosongkan dan dokumen tidak dimuat ulang.

Jalur khusus:

- **Data lama di dokumen yang masih bisa disunting** (misalnya revisi dari rencana berisi 1,5 UNIT) langsung ditandai
  saat editor dibuka, dan Simpan/Ajukan ditahan sampai diperbaiki.
- **Dokumen baca-saja** (sudah diajukan atau disetujui) tidak menandai apa pun.
- **Review Keuangan** hanya memeriksa baris yang disentuh Keuangan, karena hanya baris itu yang dikirim. Baris yang tidak
  disentuh ikut dihitung ke total dengan nilai server.
- **Konsolidasi** menomori baris menurut urutan pemilihan, sama dengan nomor baris rencana paket yang akan dibuat.
  Daftar baris salah memakai label "kode barang · unit".
- **Cek stok**: angka negatif memakai pesan server `PBJ-VAL-020`. Aturan "Dipenuhi tidak melebihi Stok Tersedia dan
  Jumlah diminta" tetap diperiksa server saja.

---

## 3. Perubahan yang dikerjakan

### 3.1 Keputusan base component

Referensi visual: modul yang sama, editor baris rencana kebutuhan (`FE-PBJ-013`).

| Elemen | Status | Bukti |
| --- | --- | --- |
| Isian Jumlah dan Harga (teks, `inputMode`, pesan salah, `onBlur`) | `REUSE` | `BaseInputField` di `base-form-control.jsx`: prop `error`, `inputMode`, dan `onBlur` lewat restProps; pesan tampil di `#<id>-error` dengan `aria-invalid`/`aria-describedby` |
| Pesan penahanan simpan | `REUSE` | `InformationAlert` varian `warning` (role `status`) |
| Pesan total dokumen | `REUSE` | `InformationAlert` varian `danger` (role `alert`) |
| Tombol simpan ditahan | `REUSE` | `BaseButton` prop `disabled` |
| Penanda baris salah | `REUSE` | Kelas yang sudah ada `lineError` (tabel) dan `lineEditorError` (editor kartu) di `procurement.module.css` |
| Checkbox baris Konsolidasi | `REUSE` | `BaseCheckboxField` tanpa perubahan; hanya sumber nilai `checked` yang dibetulkan |

`UI GATE: 6 elemen — REUSE 6, EXTEND 0, COMPOSE 0, WRAP 0, NEW 0`

Tidak ada keputusan pengguna yang diperlukan. Tidak ada berkas CSS yang berubah.

### 3.2 Berkas yang diperiksa

- Kontrak: `03-frontend-architecture.md` Amendment 17 Desember 2026, `contracts/api-contract.md` 1.9,
  `contracts/validation-matrix.md` 1.5 bagian 1.1, `testing/acceptance-test-matrix.md` `AT-PP-97`/`98`.
- Server sebagai bukti perilaku: `Common/Services/ProcurementLineValueRules.cs` (urutan cek, kapasitas, pembulatan
  nilai baris), keempat service pemanggilnya, dan DTO `isDecimalAllowed`.
- Frontend: kelima view cakupan, `use-purchase-request-detail.jsx`, `purchase-request-detail-view.jsx`,
  `use-procurement-options.jsx`, `procurement-utils.jsx`, `procurement-constants.jsx`, `base-form-control.jsx`,
  `information-alert.jsx`, layanan `need-plan-service.js`, `purchase-request-service.js`, `package-plan-service.js`.

### 3.3 Berkas yang berubah (repository frontend)

| Berkas | Perubahan |
| --- | --- |
| `src/utils/corporate/procurement/procurement-utils.jsx` | Fungsi bersama baru: `parseInputNumber`, `inputToNumber`, `checkQuantityInput`, `checkPriceInput`, `checkPricedLine`, `checkAllocationLine`, `checkStockLine`, `toAmountUnits`, `checkDocumentTotal`, `summarizeLineChecks`, `heldActionMessage`, `lineValueErrorTarget`, `serverFieldError`, `rowLevelError`. Perhitungan kapasitas memakai `BigInt` dalam satuan 10⁻⁴ dan sen, dengan pembulatan menjauhi nol seperti server. `formatQuantityInput`/`formatRupiahPriceInput` ditulis ulang tanpa pembulatan. Impor normalisasi `f4402a80b` dihapus. `estimateLineTotal` tidak diubah |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | `NEED_PLAN_LINE_INPUT_LIMITS` dihapus; JSDoc `NEED_TYPE_OPTIONS` kembali tepat di atas konstanta. `git diff f4402a80b^` untuk berkas ini kosong |
| `planning/need-plan-detail-view.jsx` | Isian teks dengan `inputMode`; pemeriksaan per baris; penahanan Simpan draf dan Ajukan (termasuk dialog konfirmasi); pemetaan 422 ke isian atau total; `isDecimalAllowed` dari response baris dan dari opsi barang untuk baris baru; pesan lama "Jumlah harus lebih dari 0." dihapus |
| `planning/need-plan-finance-review-view.jsx` | `type="number"` dicabut; pemeriksaan hanya untuk baris yang disentuh; payload dari hasil pemeriksaan; penahanan Simpan koreksi; pesan total dan pemetaan 422 |
| `requests/purchase-request-lines.jsx` | `type="number"` dicabut dari Jumlah, Harga, Stok Tersedia, Dipenuhi Stok; pesan per isian; pesan total; isian cek stok hanya ditandai saat bisa disunting |
| `requests/purchase-request-detail-view.jsx` | Penahanan Simpan draf/Ajukan (baris PR) dan Simpan cek stok, beserta daftar barisnya |
| `lib/hooks/corporate/procurement/use-purchase-request-detail.jsx` | Teks berformat untuk nilai awal; payload lewat `inputToNumber`; `lineChecks`, `stockChecks`, dan ringkasannya; `save`, `submit`, `saveStockChecks` dijaga ringkasan pemeriksaan |
| `planning/package-plan-detail-view.jsx` | `type="number"` dicabut; pemeriksaan alokasi (`PBJ-VAL-050`, 003, 013, 015 dengan harga baris rencana); penahanan simpan; pemetaan 422 |
| `planning/plan-consolidation-view.jsx` | `type="number" max` dicabut; pemeriksaan urut pilihan; tombol buat paket ditahan; URL membawa jumlah kanonik bertitik; `checked` kini dari keberadaan baris di pilihan |
| `lib/hooks/corporate/procurement/use-procurement-options.jsx` | Opsi barang membawa `isDecimalAllowed` (dari `ProcurementItemOptionResponse`) untuk baris baru |
| `tests/unit/procurement-line-value-input.test.mjs` (baru) | 10 kasus `node:test` untuk fungsi bersama |

### 3.4 Keputusan desain yang dicatat

| Butir | Keputusan | Alasan |
| --- | --- | --- |
| Bunyi pesan wajib | "{Label} wajib diisi.", misalnya "Jumlah wajib diisi." dan "Jumlah dialokasikan wajib diisi." | Kontrak tidak memuat pesan wajib untuk isian ini; pola label mengikuti layar Pengadaan lain |
| Pesan di samping isian | Bunyi server lengkap, termasuk awalan "Baris {n}:" | Kriteria (5): bunyi sama dengan `PBJ-PP-VAL` 1.5 |
| Pesan 422 dari server | Tetap tampil sampai simpan berikutnya; tidak ikut menahan tombol | Bila pengguna menyimpan ulang, server menilai lagi |
| Perapian saat pindah fokus | Hanya isian sah; nol di belakang koma tidak wajib dibuang ("0,1250" tetap) | Amandemen butir 6 memakai kata "boleh"; teks tidak diformat selama mengetik |
| Review Keuangan | Baris yang tidak disentuh tidak diperiksa | Hanya baris berubah yang dikirim; menahan simpan karena data lama di baris lain akan memblokir koreksi yang sah |

### 3.5 Selisih terhadap kartu roadmap

- Kolom Reuse kartu menyebut `normalizeValue` dan `formatDisplayValue` milik `BaseInputField`. Keduanya tidak dipakai,
  karena memformat teks selama mengetik bertentangan dengan amandemen butir 6. Perapian dilakukan di `onBlur`.
- Hook `use-procurement-options.jsx` dan `use-purchase-request-detail.jsx` serta `purchase-request-detail-view.jsx` tidak
  disebut di kolom Cakupan. Ketiganya disentuh karena kolom Cakupan juga meminta pemetaan 422 "di hook atau view yang
  menyimpan", dan baris baru butuh `isDecimalAllowed` dari opsi barang.
- Konsolidasi hanya menawarkan tahun berjalan + 1 sampai tahun berjalan − 2 (`FISCAL_YEAR_OPTIONS`). Data lama
  RKB-000041 (2028) tidak terjangkau di layar ini, sehingga uji Konsolidasi memakai 2027 (bagian 6.1). Ini perilaku
  as-is di luar cakupan.

### 3.6 Kepatuhan arsitektur frontend

Alur tetap view → hook → service → `InstanceAxios`; aturan murni di `src/utils/corporate/procurement/`. Tidak ada
Redux slice, service, route, atau komponen baru. Base component dipakai tanpa perubahan. Akhir baris setiap berkas
dipertahankan seperti semula (campuran LF/CRLF per berkas).

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tidak berubah dari perilaku layar sebelumnya |
| Kosong | Tidak berubah |
| Gagal memuat | Tidak berubah |
| Tanpa hak akses | Tidak berubah (`InstanceAxios` dan penjaga izin layar) |
| Isian salah | Pesan di bawah isian, baris ditandai, tombol simpan nonaktif, daftar baris yang perlu diperbaiki |
| Total melebihi kapasitas | Pesan total di dekat ringkasan nilai; tombol simpan nonaktif |
| Server menolak (422) | Pesan di isian baris yang disebut, atau di dekat total; isian lain tetap |
| Baca-saja | Tidak ada tanda |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru. Endpoint yang payload-nya kini dibentuk dari teks dan yang jawaban 422-nya dipetakan:

#### Corporate / Procurement Management / Planning / Need Plan

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/need-plans/{id}` | Baris beserta `isDecimalAllowed` | `ProcurementNeedPlan : Read` |
| `POST` | `/api/v1/corporate/procurement-management/need-plans` | Simpan draf baru | `ProcurementNeedPlan : Create` |
| `PUT` | `/api/v1/corporate/procurement-management/need-plans/{id}` | Simpan draf atau revisi | `ProcurementNeedPlan : Update` |
| `POST` | `/api/v1/corporate/procurement-management/need-plans/{id}/revisions` | Buat revisi (uji data lama) | `ProcurementNeedPlan : Revise` |
| `POST` | `/api/v1/corporate/procurement-management/need-plans/{id}/finance-corrections` | Simpan koreksi Keuangan | `ProcurementNeedPlan : FinanceCorrect` |

#### Corporate / Procurement Management / Request / Purchase Request

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/procurement-management/purchase-requests` | Simpan PR baru | `ProcurementRequest : Create` |
| `PUT` | `/api/v1/corporate/procurement-management/purchase-requests/{id}` | Simpan draf PR | `ProcurementRequest : Update` |

#### Corporate / Procurement Management / Request / Verification

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/api/v1/corporate/procurement-management/purchase-request-verifications/{id}/stock-checks` | Simpan cek stok | `ProcurementRequestVerification : Verify` |

#### Corporate / Procurement Management / Planning / Package Plan

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/procurement-management/package-plans` | Simpan draf rencana paket baru | `ProcurementPackagePlan : Create` |
| `PUT` | `/api/v1/corporate/procurement-management/package-plans/{id}` | Simpan draf rencana paket | `ProcurementPackagePlan : Update` |

#### Corporate / Procurement Management / Planning / Consolidation

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/plan-consolidations` | Baris konsolidasi beserta `isDecimalAllowed` | `ProcurementPackagePlan : Read` |

#### Corporate / Procurement Management / Master Data / Item

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/master-data/items/options` | `isDecimalAllowed` untuk baris baru | `ProcurementItem : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 10 berkas yang berubah | Exit 0, 0 error, 3 warning `react-hooks/set-state-in-effect` | `PASS` | Ketiga warning sudah ada di `7d165f877`: dua di `use-purchase-request-detail.jsx` (dibuktikan lewat lint versi HEAD) dan satu di `plan-consolidation-view.jsx` (HEAD baris 42, kini baris 54, kode sama) |
| `npx eslint` atas unit test baru | Exit 0 | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/procurement-line-value-input.test.mjs` | 10/10 lulus | `PASS` | Keluaran perintah |
| Seluruh unit test (`node --import ./tests/helpers/register.mjs --test tests/unit/*.test.mjs`) | 6560 test: 6391 lulus, 169 gagal | `EXISTING / ENVIRONMENT ISSUE` | Kegagalan ada di modul payroll, workforce, navigasi logistik, menu inspeksi logistik, hemodialisa, rawat inap, dan sejenisnya. Tidak satu pun berkas test yang gagal mengimpor berkas yang berubah. `npm run test:unit` sendiri tidak berjalan di Windows karena Node 20 tidak memperluas glob |
| Grep kriteria (3) | 0 `type="number"`, `step="any"`, `normalizeValue`, `formatDisplayValue` di kelima view; 0 `NEED_PLAN_LINE_INPUT_LIMITS`, `normalizeQuantityInput`, `normalizeRupiahPriceInput` di `src/`. "Jumlah harus lebih dari 0." hanya tersisa di modul optik (tidak terkait) | `PASS` | Keluaran grep |
| Grep anti-regresi `ui-consistency-checklist.md` atas diff | 0 tombol mentah, 0 kelas tipografi Bootstrap, 0 inline style, 0 berkas CSS berubah | `PASS` | Keluaran grep |
| Uji layar Playwright, hasil akhir | 40/40 `PASS` | `PASS` | Rincian bagian 6.1; `fe014/results.final.json`; 20 tangkapan layar `shots/fe014-*.png` |
| Run uji yang gagal sebelum hasil akhir | Run 1: `P1-11` gagal karena harapan skrip ("0,1250" harus jadi "0,125") melebihi kontrak; `P4-04` gagal karena tiruan 422 belum tercabut. Run 2: `P4-04`, `P5-03` gagal karena `page.unroute` dengan fungsi baru tidak mencabut tiruan; `P6` berhenti karena tahun 2028 tidak ada di pilihan. Run P6 debug: nama input checkbox dinormalkan base component | Kesalahan skrip uji, diperbaiki | `fe014/results.run1.json`, `fe014.pw.results.run2.json`. Harapan `P1-11` disesuaikan ke bunyi amandemen butir 6; tiruan dicabut dengan `unrouteAll`; Konsolidasi memakai 2027 |
| Pemasangan dan pencabutan Wfl uji PBJ-RKB | Keadaan sesudah sama persis dengan sebelum: definisi Draft dan nonaktif, langkah 03 nonaktif, 0 matriks | `PASS` | `fe014.fixture.json` (`wfl.before` = `wfl.after`, SELECT) |
| Pemeriksaan DB sesudah simpan | Nilai tersimpan sama dengan payload (bagian 9) | `PASS` | `fe014/results.final.json` bagian `db` |
| `npm run build` | Berhasil, dijalankan pengguna (agent dilarang menjalankan build) | `PASS` | Konfirmasi pengguna 18 Desember 2026 |

Uji manual: `PASS`. Uji dijalankan di peramban sungguhan (Playwright Chromium, server dev pengguna di port 3000 dan
backend `BE-PBJ-020` di port 7184), memakai aktor non-SuperAdmin fixture `BE-PBJ-020`.

**Tidak dijalankan oleh agent:** `npm run build` (dijalankan pengguna, berhasil) dan `npm run dev` (server dev pengguna). Bukti uji ada di folder scratchpad sesi dan tidak
di-commit.

### 6.1 Rincian uji layar

| ID | Aktor | Skenario | Hasil |
| --- | --- | --- | --- |
| `P1-00`..`P1-09` | `reqA` | Draf 2026 Unit A: "1234567,5" UNIT → 003; "Rp 12.500,50" → 014; "2.5" → pesan koma; "abc" → "Isi dengan angka."; kosong → "Jumlah wajib diisi."; "-5" → 002; harga 16 digit → batas layar; "0,12345" KG → 013; "12500" → "Rp 12.500" saat pindah fokus; isian salah tidak berubah saat pindah fokus. Semua teks tetap persis seperti diketik | `PASS` |
| `P1-10` | `reqA` | Daftar "3 baris perlu diperbaiki: baris 1, baris 2, baris 3"; Simpan draf dan Ajukan nonaktif; klik paksa tidak mengirim `PUT` | `PASS` |
| `P1-11`, `P1-12` | `reqA` | Sesudah diperbaiki ("1.234.567", "Rp 25.000.000.000" × 1, "0,1250"): tanda hilang; payload `PUT` Jumlah [1234567, 1, 0.125], Harga [12500, 25000000000, 12500]; server 200 | `PASS` |
| `P1-13`, `P1-14` | `reqA` | 422 `PBJ-VAL-015` baris 2 (tiruan) tampil di Harga baris 2; tanpa `lineNo` tampil satu kali di dekat total; isian tetap; tanpa `GET` muat ulang | `PASS` |
| `P2-01` | `reqA` | RKB-000041 v1 baca-saja: tidak ada tanda | `PASS` |
| `P2-02` | `reqA` | Buat Revisi → v2 langsung menandai "1,5" UNIT baris 1 dan "Rp 12.500,5" baris 3; Simpan draf dan Ajukan nonaktif | `PASS` |
| `P3-01` | `reqA` | PR1 (diajukan) baca-saja: tanpa isian dan tanpa tanda | `PASS` |
| `P4-01`..`P4-04` | `reqA` | PR2 draf: "Rp 12.500,5" langsung ditandai 014, simpan ditahan, klik paksa tanpa `PUT`; "0,12345" KG → 013; 422 baris 2 (tiruan) di Jumlah baris 2; 422 tanpa `lineNo` di dekat total; simpan nyata payload [[2, 12500], [0.5, 10000]], server 200 | `PASS` |
| `P5-01`..`P5-03` | `ver` | Cek stok PR1: Stok Tersedia "1,5" UNIT → 003; Dipenuhi "-5" → pesan `PBJ-VAL-020` "(1.5) … (2)"; "0,12345" KG → 013; Simpan cek stok ditahan, klik paksa tanpa `PUT`; 422 baris 2 (tiruan) tampil di baris 2 tabel; simpan nyata payload [[5, 1], [1, 0.5]], server 200 | `PASS` |
| `P6-01`..`P6-04` | `pkg` | Konsolidasi 2027: sisa "2" UNIT sah; "1,5" → 003 dan tombol buat paket ditahan dengan label "KTL-000220 · TEST-PBJ BE020 Unit A …"; "2.5" → pesan koma; "0" → 050; kosong → "Jumlah dialokasikan wajib diisi." dan baris tetap terpilih; K1 "2,5" KG sah; URL membawa `…:1,…:2.5` | `PASS` |
| `P7-01`..`P7-02` | `pkg` | Rencana paket baru: "1,5" UNIT → 003, "0" → 050, simpan ditahan, klik paksa tanpa `POST`; 422 baris 2 dan tanpa `lineNo` (tiruan) ditandai dengan isian tetap; simpan nyata payload alokasi [1, 2.5], server 200 | `PASS` |
| `P8-01`..`P8-05` | `fin` | Review Keuangan RKB-000044 di langkah 02: baris belum disentuh tidak ditandai; "1,5" UNIT baris 1 dan "Rp 12.500,50" baris 3 ditandai, Simpan koreksi ditahan, klik paksa tanpa `POST`; 422 tanpa `lineNo` dan baris 2 (tiruan) ditandai dengan isian tetap dan tanpa muat ulang; simpan nyata hanya dua baris berubah [[1234566, 12500], [0.125, 12000]], server 200 | `PASS` |

Tiruan 422 memakai bentuk `ApiResponse.Fail` yang sama dengan jawaban server `BE-PBJ-020`
(`{ success: false, message, errors: { code, lineNo } }`), karena layar sudah menahan isian salah sehingga server tidak
pernah menerimanya.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PP-97` seluruhnya, termasuk teks 16 digit yang ditandai batas layar | Terpenuhi | `P1-00`..`P1-14` |
| (2) `AT-PP-98` seluruhnya: enam tempat berperilaku sama, baris lama ditandai saat editor dibuka, tampilan baca-saja tidak menandai, 422 tersimulasi menandai baris atau total tanpa mengosongkan isian lain | Terpenuhi | `P2`..`P8`; 422 baris 2 dan tanpa `lineNo` di rencana kebutuhan, PR, rencana paket, dan Review Keuangan; 422 baris 2 di cek stok |
| (3) Tidak ada lagi `type="number"` pada keenam isian, dan `NEED_PLAN_LINE_INPUT_LIMITS` sudah tidak ada | Terpenuhi | Grep bagian 6; unit test kasus "batas dicabut" |
| (4) Payload sama dengan nilai yang diketik; isian salah tidak mengirim request | Terpenuhi | `P1-12`, `P4-04`, `P5-03`, `P7-02`, `P8-05` (payload); `P1-10`, `P4-01`, `P5-02`, `P7-01`, `P8-02` (0 request); nilai DB bagian 9 |
| (5) Bunyi pesan sama dengan `PBJ-PP-VAL` 1.5 | Terpenuhi | Skrip membandingkan teks layar dengan bunyi kontrak yang juga dipakai uji API `BE-PBJ-020` (003, 013, 014, 015, 002, 050, 020) |
| DoD: laporan `task/report/frontend/FE-PBJ-014.md` | Terpenuhi | Berkas ini |
| DoD: tanda status roadmap dan `requirement-traceability.md` | Terpenuhi | 🟡 18 Desember 2026, dinaikkan ke ✅ 18 Desember 2026 sesudah build pengguna berhasil |
| Verifikasi kartu: build oleh pengguna | Terpenuhi | `npm run build` berhasil, konfirmasi pengguna 18 Desember 2026 |
| Verifikasi kartu: data uji dihapus lunak dengan konfirmasi terpisah | Terpenuhi | 18 Desember 2026, dua konfirmasi terpisah: cakupan `fe014` lalu `all` (bagian 9) |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | 3 warning ESLint `react-hooks/set-state-in-effect` yang sudah ada sebelum task. Git memperingatkan LF→CRLF pada 4 berkas ber-LF; akhir baris tidak diubah task ini |
| Masalah yang diketahui | Konsolidasi tidak bisa memilih tahun di luar tahun berjalan + 1 sampai − 2, sehingga rencana 2028 tidak terjangkau (as-is, di luar cakupan). `BaseCheckboxField` menormalkan nama input ber-UUID diawali angka menjadi "field" (as-is; tidak berdampak pada perilaku) |
| Dependency backend | `BE-PBJ-020` ✅, ter-commit di `c4941229` |
| Perubahan sampingan | `NONE` |
| Interupsi | Kompaksi konteks sesi sebanyak satu kali di tengah persiapan uji layar; dilanjutkan dari keadaan Git dan scratchpad yang terverifikasi |
| Status Git | Frontend: 10 berkas `M` dan `?? tests/unit/procurement-line-value-input.test.mjs`. Backend: laporan ini, `roadmap/frontend-roadmap.md`, `roadmap/requirement-traceability.md` |
| Langkah berikutnya | `verify-module-readiness` untuk menutup G-C2/K-C2 |

---

## 9. Data uji

Aktor dan barang memakai fixture `BE-PBJ-020` run `20261217153040` (sandi sudah diganti; tidak dicetak). Data tambahan
run `20261218110049`:

| Data | Isi | Keadaan akhir |
| --- | --- | --- |
| Rencana Unit A 2026 (`68998e1f-1577-4698-908d-ba910d039ef7`) | Dibuat lewat API oleh `reqA`, disunting di layar, diajukan, disetujui langkah 01 oleh `headA`, dikoreksi Keuangan di layar | RKB-000044, `PENDING_APPROVAL` di langkah PBJ-RKB-02 (instance `5ccfc68b-ba35-4887-8486-bd0f6e8dbcc5`). Baris: KTL-000220 1234566 × 12500; KTL-000221 1 × 25000000000; KTL-000222 0,125 × 12000 |
| Revisi RKB-000041 v2 (`4e5fb7f4-5084-4d46-b3ad-9b32d7fdf911`) | Dibuat lewat tombol Buat Revisi | `DRAFT`, berisi data lama, tidak disimpan |
| PR2 (`838b26c8-571b-46da-b3a9-04ad8124bd9b`) | Harga baris 1 diperbaiki di layar | `DRAFT`; baris 1 2 × 12500, baris 2 0,5 × 10000 |
| PR1 (`da0a27e8-f07c-459f-9e4e-006cde400f1b`) | Cek stok disimpan di layar oleh `ver` | Stok Tersedia/Dipenuhi: baris 1 5/1, baris 2 1/0,5 |
| Rencana paket "TEST-PBJ FE014 Paket 20261218110049" (`e33390aa-8098-4b7f-b17c-e917e6806e83`) | Dibuat dari Konsolidasi 2027 oleh `pkg` | `DRAFT`, alokasi 1 dan 2,5 dari RKB-000040 v2 |
| Matriks Wfl uji `UJI-FE014-RKB01..03` | Dipasang lewat API master data HR untuk mencapai Review Keuangan | Dihapus lewat API yang sama sesudah uji; definisi PBJ-RKB kembali Draft dan nonaktif, langkah 03 nonaktif |
| Pembersihan cakupan `fe014` | `cleanup_fe014.py`, urut dry run → apply → dry run ulang, 18 Desember 2026 sesudah konfirmasi pengguna | `PASS`. Dihapus lunak: 2 rencana (RKB-000044, revisi RKB-000041 v2), 6 baris rencana, 1 rencana paket, 2 baris paket; 0 komitmen pagu dan 0 lampiran. Dry run ulang: 0 baris tersisa. Pemeriksaan SELECT: RKB-000040 v2 dan RKB-000041 v1 tetap hidup, 7 akun fixture tetap aktif, 0 matriks uji FE-014, PBJ-RKB tetap Draft dan nonaktif. Instance Wfl `5ccfc68b-…` dan tugas approval langkah 02 di akun `fin` dibiarkan sebagai jejak. Ubahan nilai PR1 (cek stok) dan PR2 (harga) tidak dikembalikan; keduanya bagian fixture |
| Pembersihan cakupan `all` | Fixture `BE-PBJ-020` run `20261217153040`, 18 Desember 2026 sesudah build pengguna berhasil dan konfirmasi pengguna; urut dry run → apply → dry run ulang | `PASS`. Dihapus lunak: 3 rencana (RKB-000040 v1/v2, RKB-000041 v1), 9 baris rencana, 2 PR (PR-000115, PR2), 4 baris PR, 3 barang KTL-000220..222, 53 policy, 7 penempatan organisasi, 7 relasi akun-organisasi, 7 pegawai, 7 jabatan, 5 unit (kode diberi akhiran `-DEL-20261217153040`); 0 komitmen pagu dan 0 lampiran. Akun: 7 dinonaktifkan dan dikunci. Dry run ulang: 0 baris tersisa. Pemeriksaan SELECT: 0 rencana, PR, paket, barang, dan unit fixture yang masih hidup; 0 akun aktif, 7 terkunci; PBJ-RKB tetap Draft dan nonaktif. Instance Wfl, riwayat dokumen, dan absensi harian akun uji dibiarkan sebagai jejak |
