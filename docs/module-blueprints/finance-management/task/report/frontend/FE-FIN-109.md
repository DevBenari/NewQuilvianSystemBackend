# Laporan Perubahan Frontend — `FE-FIN-109`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-FIN-109` |
| Judul | Potongan pajak supplier diisi dengan DPP dan tarif, nilainya otomatis |
| Slice | `MVP-J4` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/02-frontend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-293`; `FIN-DEC-296`; `FIN-DES-148`; `03-frontend-architecture.md` §28.2 "Form potongan pajak pada pembayaran supplier" |
| Contract version | `FIN-API-1.14` Payment (`POST /payments`, `PUT /payments/{id}`), sebagaimana dibangun `BE-FIN-153` |
| Wewenang UI | Isi layar, sumber data, dan penjaga mengikuti §28.2; rupa `DEV_DISCRETION`. Cakupan penempatan bagian ini diputuskan pemilik pada 7 Desember 2026 (bagian 1.2) |
| Dependency | `BE-FIN-153` 🟡 [BE] — source ada; build dan migration `BE-FIN-149` menunggu pemilik |
| Klasifikasi | `MEDIUM` — 1 view diubah, 1 section, 1 hook, 1 util, 1 CSS Module, 1 konstanta diperluas, 1 berkas test; mengubah jalur uang keluar yang sudah berjalan |
| Task mode | `FRONTEND` (perintah pemilik: "lanjutkan FE-FIN-109 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, branch `yasmina`; laporan dan penandaan roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `9c4e693df` (working tree bersih sebelum task) |
| Commit backend yang dijadikan rujukan | `c61afe3e` (branch `Yasmina`) |
| Tanggal | 7 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; kriteria 1–3 terpetakan ke source; lint 0 error; test baru 11/11; seluruh 15 berkas test Finance 174/174; pemeriksa CSS 0 temuan pada section baru. `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026). **Belum:** uji manual di layar (`VISUAL CHECK: NOT FEASIBLE`, butuh `BE-FIN-153` ter-build dan `BE-FIN-149` diterapkan) |

---

## 1. Keadaan yang ditemukan di awal

### 1.1 Premis roadmap tidak cocok dengan source

Roadmap menulis "Reuse: Form potongan di `/finance/payment-ap`" dan "Form potongan … **Diperbarui**". Di source frontend tidak
ada form potongan sama sekali:

| Hal | Keadaan |
| --- | --- |
| Modal "Catat Pembayaran Utang Supplier" | Mengirim `deductions: null`; tidak ada isian potongan |
| Jalur pembayaran langsung (`POST /finance/payable/payment`) | Tidak menerima potongan sama sekali; hanya draf kanonik `POST /payments` yang membawa `deductions` |
| Draf kanonik di layar ini | Hanya dibuat saat petugas menerapkan Deposit Retur, lalu diajukan lewat `/submit` |
| Layar daftar/detail pembayaran, setujui, tolak, tandai dibayar | Tidak ada di frontend |
| Efek `BE-FIN-153` pada layar | Perubahan perilaku "PPh 21 tanpa DPP dan tarif ditolak" tidak berdampak, karena tidak ada layar yang mengirim potongan |

Karena itu task ini bukan memperbarui form, melainkan **menambahkan** bagian Potongan Pajak ke modal yang ada.

### 1.2 Keputusan pemilik (7 Desember 2026)

Pilihan yang disetujui: **tambah bagian Potongan Pajak di modal pembayaran**. Bila ada baris pajak, pembayaran disimpan sebagai draf
kanonik lalu diajukan (jalur yang sama dengan Deposit Retur). Tanpa potongan dan tanpa deposit, pembayaran tetap lewat jalur langsung.
Dua pilihan lain (membangun dulu layar Pembayaran A/P kanonik, atau menahan `FE-FIN-109`..`111`) tidak diambil.

## 2. Proses bisnis dari sisi pengguna

**Contoh (`JM-UAT-07`):** petugas AP membayar utang supplier jasa kebersihan Rp 50.000.000 pada 7 Desember 2026.

| Langkah | Petugas | Sistem |
| ---: | --- | --- |
| 1 | Menekan **Bayar** pada utang, mengisi nominal Rp 50.000.000 dan memilih rekening bank | — |
| 2 | Menekan **Tambah Potongan Pajak**, memilih **PPh 23**, mengisi DPP `50000000` dan Tarif `2` | Kolom **Nilai Potongan** terisi otomatis **Rp 1.000.000**, tidak dapat diketik; "Perkiraan total potongan pajak" Rp 1.000.000 |
| 3 | Menekan **Ajukan Pembayaran AP** | Draf pembayaran dibuat dengan potongan; backend mengisi nilai resmi Rp 1.000.000; draf diajukan ke persetujuan; toast "Pembayaran PAY-… berhasil diajukan dengan potongan pajak Rp 1.000.000." |

| Keadaan | Hasil di layar |
| --- | --- |
| Tanpa baris pajak dan tanpa deposit | Tidak berubah: tombol **Konfirmasi Pembayaran Langsung**, wajib unggah bukti, konfirmasi ambang |
| Ada baris pajak | Tombol berganti **Ajukan Pembayaran AP**; unggah bukti tidak ditampilkan (jalur kanonik); sumber dana harus Rekening Bank |
| DPP kosong, tarif di luar 0–100, atau jenis belum dipilih | Galat tampil di isian yang bersangkutan; tidak ada permintaan ke backend |
| Petugas memilih tarif 2 untuk DPP Rp 24,99 | Nilai membulat ke 0; layar menolak lebih dulu ("Nilai potongan harus lebih besar dari 0.") |
| Backend menolak (mis. `400` "Nilai potongan pajak harus sama dengan DPP × tarif.", `422` saldo deposit, `409` versi berubah) | Pesan backend tampil apa adanya di bagian atas modal |
| Draf sudah ada (Deposit Retur diterapkan lebih dulu) lalu baris pajak ditambah atau diubah | Saat diajukan, draf diperbarui (`PUT`) dengan potongan terbaru, lalu diajukan |
| Pengguna tidak punya hak `FinancePayment : Create` dan `Submit` | Bagian Potongan Pajak tidak tampil |

Layar **tidak** menjadi sumber angka uang: baris dikirim dengan nilai `0`, sehingga nilai resmi selalu diisi dan ditetapkan backend
(`BE-FIN-153` langkah 5). Angka di layar hanyalah perkiraan DPP × Tarif yang meniru pembulatan backend
(`ROUND(DPP × tarif / 100, 0)`, menjauhi nol) dan diberi keterangan "perkiraan".

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `roadmap/02-frontend-roadmap.md` REV-25, `03-frontend-architecture.md` §28 | Kriteria dan skema layar |
| Laporan `BE-FIN-153`, `FinancePaymentDtos.cs`, `FinancePaymentsController.cs`, `FinancePaymentService.cs` (`UpdateDraftAsync`, `BuildDeduction`), `FinPaymentDeduction.cs` | Bentuk request, aturan validasi, perilaku `PUT` (mengganti seluruh alokasi dan potongan), konstanta jenis dan arah |
| `finance-payment-ap-view.jsx`, `payment-return-deposit-section.jsx`, `use-payment-return-deposit.jsx`, `payment-constants.jsx` | Modal pembayaran dan alur draf kanonik yang ada |
| `base-form-control.jsx`, `base-button.jsx`, `information-alert`, katalog base component | Komponen yang dipakai ulang |
| Seluruh `src` untuk `deductions`, `PPH23`, `FinancePayment` | Memastikan tidak ada layar lain yang mengirim atau mengelola potongan pembayaran supplier |

### 3.2 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/lib/constants/finance/payable/payment-constants.jsx` | Diperbarui (+34) | `PAYMENT_TAX_DEDUCTION_TYPES`, opsi `PPh 23`/`PPh 4(2)`, `PAYMENT_DEDUCTION_DIRECTION`, `PAYMENT_TAX_DEDUCTION_LIMITS` (DPP 2 desimal, tarif 4 desimal, 0–100, maksimal 10 baris), pesan |
| `src/utils/finance/payable/payment-tax-deduction-utils.jsx` | **Baru** | Fungsi murni: `sanitizeDecimalInput`, `parseScaledDecimal`, `calculateTaxDeductionAmount` (aritmetika bilangan bulat, tanpa pecahan desimal JS), validasi baris, `buildTaxDeductionPayload`, `sumTaxDeductionAmounts`, `buildPaymentSubmittedMessage` |
| `src/lib/hooks/finance/payable/use-payment-tax-deductions.jsx` | **Baru** | State baris isian, tambah/ubah/hapus/reset, validasi, penyusun `deductions` |
| `src/components/view/finance/payable/payment/payment-tax-deduction-section.jsx` | **Baru** | Bagian Potongan Pajak: jenis, DPP, tarif, nilai otomatis (baca-saja), hapus baris, ringkasan, dua keterangan |
| `src/style/finance/payable/payment-tax-deduction.module.css` | **Baru** | Tata letak berbasis token (`var(--…)`), responsif (3 tata letak) |
| `src/components/view/finance/payable/payment/finance-payment-ap-view.jsx` | Diperbarui | Bagian baru dipasang sebelum Deposit Retur dan dijaga `FinancePayment : Create` dan `Submit`; `createInitialPaymentDraft` membawa potongan; blok kanonik `handleSubmitPayment` dipindah ke `submitCanonicalPayment` (draf dibuat bila belum ada, `PUT` bila potongan ada, lalu `submit`) dengan penjaga klik ganda; `updateDraftDeductions`; tombol, unggah bukti, dan peringatan Giro mengikuti `isCanonicalPayment`; kalimat toast dari respons; teks "Terkunci selama draf pembayaran aktif" |
| `tests/unit/finance-payment-tax-deduction.test.mjs` | **Baru** | 11 test (bagian 6) |

Akhir baris dipertahankan: berkas source lama pada CRLF/LF seperti semula (`finance-payment-ap-view.jsx` CRLF, `payment-constants.jsx` LF); berkas source baru CRLF; berkas test baru LF.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → section → hook → utils → constants` mengikuti pola `payment-return-deposit-section` dan `use-payment-return-deposit`. Request
memakai `InstanceAxios` dan `PAYMENT_ENDPOINT_BASE` yang sudah ada; tidak ada service atau slice baru. Alamat `PAYMENT_ENDPOINT_BASE`
dicocokkan dengan `[Route]` `FinancePaymentsController` oleh test, bukan disalin dari service frontend. Jalur pembayaran langsung (FIN-API-1.6 F.8)
tidak disentuh dan test memastikan blok `performDirectSubmit` tidak menyebut potongan.

### 3.4 Gerbang tampilan

**Modul referensi visual:** section Deposit Retur di modal yang sama (`payment-return-deposit-section.jsx`) untuk letak dan isi; token dan
komponen mengikuti katalog base component, bukan gaya Bootstrap/inline section lama.

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Isian Jenis Pajak | `BaseNativeSelectField` | `REUSE` | Sudah dipakai di modal yang sama |
| Isian DPP, Tarif, Nilai Potongan | `BaseTextField` (`normalizeValue` per field, `disabled` + `readOnly` untuk nilai otomatis) | `REUSE` | Tanpa perubahan perilaku base |
| Tombol Tambah dan Hapus baris | `BaseButton` `secondary` / `danger` | `REUSE` | — |
| Keterangan perkiraan dan jalur persetujuan | `InformationAlert` `info` | `REUSE` | — |
| Kartu section dan grid baris | CSS Module domain `payment-tax-deduction.module.css` (sumber gaya (c)) | `COMPOSE` | Belum ada base untuk kartu baris isian berulang; seluruh nilai `var(--…)`, tanpa class Tailwind |
| Ringkasan perkiraan total | CSS Module domain yang sama | `COMPOSE` | Satu baris label dan nilai |

`UI GATE: PASS — 6 elemen: REUSE 4, COMPOSE 2, EXTEND 0, WRAP 0, NEW 0`

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs payment-tax-deduction-section.jsx finance-payment-ap-view.jsx
section baru: 0 temuan
finance-payment-ap-view.jsx:  "bg-" dan "finance-payment-ap-page" tidak didefinisikan di CSS global mana pun (2 temuan)
$ (versi HEAD finance-payment-ap-view.jsx)
2 temuan yang sama ("bg-" dan "finance-payment-ap-page"), pada baris yang tidak diubah task ini
$ grep pola Tailwind, warna/px literal, !important, style inline, elemen mentah, console/localStorage, UUID pada 461 baris tambahan
0 temuan untuk setiap pola
$ grep literal pada payment-tax-deduction.module.css
hanya border 1px dan dua batas media query (preseden: exit-clearance.module.css, payroll-run.module.css); tanpa hex, rgb, !important, dark mode
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/finance/payment-ap`, modal Catat Pembayaran Utang Supplier | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik menjalankan build dan uji tampilan sendiri; dev server dan peramban tidak dinyalakan agent. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Belum ada baris pajak | Kotak putus-putus "Belum ada potongan pajak. Pembayaran dicatat tanpa pemotongan pajak." |
| Isian belum lengkap saat diajukan | Galat per isian + pesan umum "Lengkapi atau hapus baris potongan pajak sebelum melanjutkan." |
| Menyimpan | Seluruh isian bagian ini nonaktif; tombol berstatus memuat; klik ganda ditahan |
| Sumber dana Kas dengan baris pajak | Pesan "Potongan pajak hanya dapat dicatat untuk pembayaran dari rekening bank…" (draf kanonik membutuhkan rekening) |
| Batas 10 baris tercapai | Tombol Tambah nonaktif |
| Gagal dari backend | Pesan backend apa adanya di bagian atas modal; draf yang sudah terbentuk tetap ada dan dibatalkan saat modal ditutup (perilaku lama) |
| Tanpa hak Create dan Submit | Bagian tidak tampil |

## 5. Endpoint yang dikonsumsi

#### Corporate / Finance Management / Payment

Base URL: `/api/v1/corporate/finance-management/payments` (`FinancePaymentsController`)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/` | Membuat draf pembayaran supplier, kini membawa `deductions` (jenis, arah `DEDUCTION`, nilai `0`, `taxBaseAmount`, `taxRatePercent`) | `FinancePayment : Create` |
| `GET` | `/{id}` | Memuat rincian resmi draf (alokasi, potongan, angka) | `FinancePayment : Read` |
| `PUT` | `/{id}` | Memperbarui potongan pada draf yang sudah ada (alokasi dikirim ulang) | `FinancePayment : Update` |
| `POST` | `/{id}/submit` | Mengajukan draf (tidak berubah) | `FinancePayment : Submit` |
| `POST` | `/{id}/cancel` | Membatalkan draf saat modal ditutup (tidak berubah) | `FinancePayment : Cancel` |

Tidak ada endpoint baru.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada view, section, hook, util, konstanta, dan test baru | `0 errors`, 2 warning lama di view (`set-state-in-effect` pada efek pemuatan; `useMemo` kolom tanpa dependensi `handleOpenPayment`), keduanya pada baris yang tidak diubah | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/finance-payment-tax-deduction.test.mjs` | 11/11: contoh angka `BE-FIN-153` (Rp 1.000.000, 246.914, pembulatan 0,5, 0,4998), batas desimal, validasi baris, payload tanpa `isSystemCalculated`, kalimat toast, jenis/arah/field cocok dengan DTO dan konstanta Backend, alamat cocok dengan `[Route]` controller, view memakai draf kanonik dan jalur langsung tanpa potongan | `PASS` | Keluaran perintah |
| `tests/unit/finance-*.test.mjs` (15 berkas) | 174/174 | `PASS` | Keluaran perintah |
| `tests/unit/direct-payment-threshold-workflow.test.mjs` | 17/17 | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | Section baru 0 temuan; view 2 temuan lama sama dengan HEAD | `PASS` | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| Suite penuh `npm run test:unit` | Tidak dijalankan | `NOT RUN` | Hanya berkas terkait yang dijalankan |
| `npm run build` | Dijalankan pemilik dan dilaporkan lulus ("udah saya build", 7 Desember 2026); keluaran perintah tidak saya lihat | `PASS` (dilaporkan pemilik) | Pernyataan pemilik |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/finance-payment-tax-deduction.test.mjs — PASS (11/11)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent; backend `BE-FIN-153` belum di-build dan migration `BE-FIN-149` belum diterapkan. Panduan uji manual:

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka `/finance/payment-ap`, **Bayar** pada utang Rp 50.000.000, tambah baris PPh 23, DPP `50000000`, Tarif `2` | Nilai Potongan terisi Rp 1.000.000 dan tidak dapat diketik; perkiraan total Rp 1.000.000 (`JM-UAT-07`) |
| M2 | Lanjutkan M1 dengan rekening bank dan **Ajukan Pembayaran AP** | Toast sukses menyebut potongan pajak Rp 1.000.000; pembayaran berstatus `SUBMITTED`, `deductionAmount` 1.000.000, baris pajak tersimpan DPP 50.000.000, tarif 2 |
| M3 | Tambah baris PPh 4(2), DPP `10000000`, Tarif `10` | Nilai Rp 1.000.000 |
| M4 | Ketik DPP `12345678`, Tarif `2` | Nilai Rp 246.914 |
| M5 | Kosongkan DPP atau isi tarif `101` lalu ajukan | Galat di isian; tidak ada permintaan jaringan |
| M6 | Tanpa baris pajak dan tanpa deposit, catat pembayaran | Jalur langsung berjalan seperti sebelumnya (unggah bukti, konfirmasi ambang) |
| M7 | Terapkan Deposit Retur dulu, lalu tambah baris pajak, ajukan | Draf diperbarui, angka resmi (potongan, deposit, transfer bersih) sesuai backend; bila transfer bersih < 0 pesan backend tampil |
| M8 | Pilih sumber dana Kas dengan baris pajak | Pesan harus rekening bank |
| M9 | Akun tanpa `FinancePayment : Create` atau `Submit` | Bagian Potongan Pajak tidak tampil |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Pilihan PPh 23 dan PPh 4(2) | Terpenuhi di source | `PAYMENT_TAX_DEDUCTION_TYPE_OPTIONS`; test jenis cocok dengan `FinPaymentDeductionTypes` |
| (2) Jenis pajak menampilkan DPP dan Tarif; nilai terisi otomatis dan tidak dapat diketik | Terpenuhi di source | Section: DPP, Tarif, Nilai Potongan `disabled` + `readOnly` dari `calculateTaxDeductionAmount`; test angka |
| (3) Pesan 400 backend tampil apa adanya | Terpenuhi di source | `getApiErrorMessage` → `formError` di `submitCanonicalPayment` dan `createInitialPaymentDraft` |
| DoD: kriteria terbukti | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M9 |

## 8. Delta, risiko, dan catatan penutup

| Hal | Isi |
| --- | --- |
| **Delta terhadap roadmap** | Premis "form potongan yang sudah ada" tidak benar (bagian 1.1); task menambahkan bagian baru dengan keputusan pemilik 7 Desember 2026 |
| **Dampak pada `FE-FIN-110`** | Form jenis Jasa Tenaga Medis akan berada di modal yang sama; jalur kanonik dan `submitCanonicalPayment` sudah siap dipakai |
| **Dampak pada `FE-FIN-111`** | Roadmap menyebut "Detail pembayaran yang ada", tetapi frontend tidak punya layar detail pembayaran. Tombol **Koreksi Potongan Pajak** tidak punya tempat sebelum layar itu ada; perlu keputusan pemilik sebelum `FE-FIN-111` |
| **Persetujuan dan tandai dibayar** | Pembayaran berpajak (seperti pembayaran ber-deposit) berhenti di `SUBMITTED` dari sisi frontend; `approve`, `reject`, `mark-paid` belum punya layar |
| Angka resmi dan panel | Panel "angka resmi" (Deposit Retur) memuat potongan hanya setelah draf ada; bila baris diubah sesudah draf terbentuk, angkanya menyegar saat diajukan |
| Pembayaran dengan Kas | Draf kanonik membutuhkan rekening bank, jadi baris pajak tidak dapat dipakai untuk sumber dana Kas |
| Temuan lama yang tidak diperbaiki | Dua temuan pemeriksa CSS dan dua warning lint pada view (identik dengan HEAD); modal masih memakai Bootstrap/inline untuk bagian lama |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` view dan `payment-constants.jsx`; `??` section, hook, util, CSS Module, test. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik: terapkan migration `BE-FIN-149`, uji manual M1–M9 (build sudah dilaporkan lulus). (2) Keputusan layar detail pembayaran sebelum `FE-FIN-111`. (3) `FE-FIN-110` |
