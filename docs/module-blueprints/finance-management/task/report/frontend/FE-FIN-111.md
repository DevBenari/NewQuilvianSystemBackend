# Laporan Perubahan Frontend — `FE-FIN-111`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-FIN-111` |
| Judul | Supervisor dapat mengoreksi potongan pajak setelah dibayar |
| Slice | `MVP-J4` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/02-frontend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-294`; `FIN-DEC-297`; `FIN-DES-149`; `FIN-VAL-323`..`326`; `03-frontend-architecture.md` §28.2 "Modal Koreksi Potongan Pajak" dan §28.3 nomor 2–4; `JM-UAT-09`, `JM-UAT-10` |
| Contract version | `FIN-API-1.14` Payment `correction` sebagaimana dibangun `BE-FIN-155` |
| Wewenang UI | Isi layar, sumber data, dan penjaga mengikuti §28.2; rupa dan penempatan `DEV_DISCRETION`. Penempatan tombol diputuskan pemilik pada 7 Desember 2026 (bagian 1.2) |
| Dependency | `FE-FIN-110` 🟡 (build dilaporkan lulus); `BE-FIN-155` 🟡 [BE] (source ada; build dan migration `BE-FIN-149` menunggu pemilik) |
| Klasifikasi | `HIGH` — mengubah catatan pajak pembayaran yang sudah lunas; 1 modal, 1 hook, 1 util, 1 kolom, perluasan service, konstanta, tabel dan halaman detail utang jasa medis |
| Task mode | `FRONTEND` (perintah pemilik: "udah saya build, lanjutkan FE-FIN-111 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, branch `yasmina`; laporan dan penandaan roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `9c4e693df` + working tree `FE-FIN-109` dan `FE-FIN-110` yang belum di-commit |
| Commit backend yang dijadikan rujukan | `c61afe3e` (branch `Yasmina`) |
| Tanggal | 7 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; kriteria 1–6 terpetakan ke source; lint 0 error dan 0 warning pada berkas baru; test baru 10/10; 18 berkas test Finance dan ambang bayar langsung 216/216; pemeriksa CSS 0 temuan pada berkas baru. **Belum:** uji manual di layar `JM-UAT-09` dan `10` (`VISUAL CHECK: NOT FEASIBLE`; butuh `BE-FIN-155` ter-build dan `BE-FIN-149` diterapkan). `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026); backend sudah ter-build dan migration `BE-FIN-149` sudah diterapkan. Jalur koreksi **MANUAL** (baris ketik) sudah dibuat tetapi belum terjangkau dari layar mana pun (bagian 8) |

---

## 1. Keadaan yang ditemukan di awal

### 1.1 Premis roadmap tidak cocok dengan source

Roadmap menulis "Detail pembayaran yang ada; modal dasar" dan blueprint §28.1 menyebut "Route detail yang sudah ada". Di frontend **tidak ada**
halaman daftar maupun detail pembayaran (`FinPayment`). Satu-satunya layar yang menampilkan pembayaran sebuah utang jasa medis adalah tabel
**Pembayaran** pada Detail Utang Jasa Medis (`FE-FIN-108`), yang memuat nomor, status, tanggal bayar, dan nominal alokasi, tanpa potongan.

### 1.2 Keputusan pemilik (7 Desember 2026)

Pilihan yang disetujui: **tombol Koreksi Pajak ditempatkan di tabel Pembayaran pada Detail Utang Jasa Medis**, membuka modal yang memuat potongan
pajak pembayaran itu. Tanpa halaman baru dan tanpa butir menu baru. Dua pilihan lain (membangun halaman Pembayaran A/P penuh, atau menahan
`FE-FIN-111`) tidak diambil.

## 2. Proses bisnis dari sisi pengguna

**Contoh `JM-UAT-09`:** pembayaran jasa dr. Budi (bruto Rp 15.000.000) sudah lunas dengan PPh 21 Rp 450.000 karena saat itu ia tercatat tanpa NPWP. HR
memperbaiki status NPWP-nya.

| Langkah | Supervisor | Sistem |
| ---: | --- | --- |
| 1 | Membuka **Utang Jasa Medis** → detail utang dr. Budi | Tabel Pembayaran; baris berstatus **Lunas** memiliki tombol **Koreksi Pajak** (hanya bagi pemegang `FinancePayment : Read` dan `CorrectTax`) |
| 2 | Menekan **Koreksi Pajak** | Modal memuat potongan pajak pembayaran itu: jenis, DPP, tarif, nilai, versi kebijakan, masa pajak, status |
| 3 | Menekan **Koreksi** pada baris PPh 21 (dihitung sistem) | Tampil Nilai Lama; Nilai Baru berupa keterangan "dihitung ulang sistem dari data penerima dan Kebijakan PPh terkini saat koreksi disimpan"; isian **Alasan Koreksi** |
| 4 | Mengisi alasan "Status NPWP dr. Budi diperbaiki HR", menekan **Hitung Ulang dan Koreksi** | Backend membuat baris pembalik dan pengganti bermasa pajak asal; daftar kembali dengan baris asli **Dikoreksi**, baris **Pembalik** (− Rp 450.000), dan baris **Pengganti** (Rp 375.000); alert "Kelebihan potong Rp 75.000 — selesaikan lewat koreksi utang. Transfer bersih dan sisa utang pembayaran ini tidak berubah oleh koreksi." |

| Keadaan | Hasil di layar |
| --- | --- |
| Pembayaran belum `PAID`, baris bukan pajak, baris pembalik, atau baris sudah dikoreksi | Tidak ada tombol **Koreksi** pada baris itu |
| Alasan kurang dari 10 atau lebih dari 500 karakter | Galat di isian; tidak ada permintaan ke backend |
| Koreksi kedua atas baris yang sama atau data sudah berubah (`409`, `JM-UAT-10`) | Pesan backend ditambah keterangan muat ulang; kembali ke daftar; rincian dimuat ulang |
| Data NPWP penerima belum ada saat dihitung ulang (`422`) | Pesan backend tampil di formulir; baris tidak berubah |
| Akun tanpa `CorrectTax` | Tombol tidak tampil di tabel Pembayaran; di modal (bila dibuka) baris tidak punya tombol Koreksi dan ada keterangan |
| Selisih nol | "Tidak ada selisih potongan." |

Layar **tidak** menghitung pajak: nilai pengganti baris sistem dihitung backend, dan selisih datang dari `differenceAmount` respons. Total pembayaran,
transfer bersih, dan sisa utang tidak diubah oleh koreksi.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `roadmap/02-frontend-roadmap.md` REV-25, `03-frontend-architecture.md` §28 | Kriteria dan skema layar |
| Laporan `BE-FIN-155`, `FinancePaymentTaxCorrectionService.cs`, `FinancePaymentDtos.cs`, `FinancePaymentsController.cs` | Kontrak koreksi: mode, aturan 1–14, respons, tanda selisih, hak akses `CorrectTax` |
| `medical-service-payable-detail-view.jsx`, `medical-service-payable-table-columns.jsx`, `use-medical-service-payable-detail.jsx` | Layar tempat tombol ditempatkan |
| `finance-payment-service.js`, `medical-service-payment-utils.jsx`, `payment-tax-deduction-utils.jsx` (`FE-FIN-109`/`110`) | Service, galat berkode, dan pembersih angka desimal yang dipakai ulang |
| `status-badge.jsx`, `confirm-modal.jsx`, `data-table.jsx` | Kontrak komponen |

### 3.2 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/lib/constants/finance/payable/payment-constants.jsx` | Diperbarui (+54) | `PAYMENT_TAX_CORRECTION`, label jenis pajak, status baris, kunci `StatusBadge` yang sah, pesan |
| `src/lib/services/finance/finance-payment-service.js` | Diperbarui | `correctTaxDeduction` |
| `src/utils/finance/payable/payment-tax-correction-utils.jsx` | **Baru** | Fungsi murni: status baris, baris yang boleh dikoreksi, normalisasi rincian dan respons, mode, validasi, isi request, kalimat selisih |
| `src/lib/hooks/finance/payable/use-payment-tax-correction.jsx` | **Baru** | Pemuatan rincian tanpa `setState` sinkron di efek, pilih baris, isian, kirim, 409 muat ulang, penjaga klik ganda |
| `src/components/view/finance/payable/payment/payment-tax-correction-modal.jsx` | **Baru** | Modal `ConfirmModal` `xl` dengan dua tampilan: daftar dan formulir koreksi |
| `src/components/view/finance/payable/payment/payment-tax-correction-columns.jsx` | **Baru** | Kolom tabel potongan pajak (`column.render`) |
| `src/components/view/finance/payable/medical-service/medical-service-payable-table-columns.jsx` | Diperbarui | `buildMedicalServicePayablePaymentColumns` menambah kolom **Aksi** → **Koreksi Pajak** untuk pembayaran `PAID` yang bukan alokasi pembalik |
| `src/components/view/finance/payable/medical-service/medical-service-payable-detail-view.jsx` | Diperbarui | Hak `Read` + `CorrectTax`, modal dipasang hanya saat dibuka |
| `tests/unit/finance-payment-tax-correction.test.mjs` | **Baru** | 10 test (bagian 6) |

Tidak ada CSS Module baru: modal memakai kelas `medical-service-payment.module.css` yang dibuat `FE-FIN-110`. Akhir baris: berkas source baru CRLF; berkas
yang sudah ada dipertahankan (`payment-constants.jsx` LF, lainnya CRLF); berkas test baru LF.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → service` dan `utils` murni sama dengan `FE-FIN-109`/`110`. Alamat koreksi dan hak akses dicocokkan dengan controller backend oleh test.
Modal hanya dipasang saat dibuka sehingga setiap pembukaan mulai dari state bersih. Layar Detail Utang tetap baca-saja kecuali tombol baru itu.

### 3.4 Gerbang tampilan

**Modul referensi visual:** modal Bayar Jasa Tenaga Medis (`FE-FIN-110`) dan modal Alihkan Jasa Pegawai (`FE-MDF-008`).

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Tombol Koreksi Pajak (tabel Pembayaran) dan Koreksi (tabel potongan) | `BaseButton` lewat `column.render` | `REUSE` | — |
| Modal | `ConfirmModal` `size="xl"`, `hideFooter` pada tampilan daftar | `REUSE` | — |
| Tabel potongan pajak | `DataTable` + `StatusBadge` (`status` + `label`, `showIcon={false}`) | `REUSE` | Kunci status yang sah: `active`, `inactive`, `warning`, `info` |
| Isian DPP, Tarif, Nilai otomatis, Alasan | `BaseTextField`, `BaseTextAreaField` | `REUSE` | — |
| Nilai Lama dan wadah bagian | Kelas CSS Module `medical-service-payment.module.css` | `COMPOSE` | Memakai modul domain yang sudah ada, tanpa CSS baru |
| Hasil dan galat | `InformationAlert` | `REUSE` | — |

`UI GATE: PASS — 6 elemen: REUSE 5, COMPOSE 1, EXTEND 0, WRAP 0, NEW 0`

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <modal> <columns> <hook> <utils>
OK — 4 berkas diperiksa, 0 temuan.
$ ... medical-service-payable-detail-view.jsx medical-service-payable-table-columns.jsx
3 temuan PROP-TIDAK-SAH: StatusBadge `variant` pada baris lama (detail view baris 53; table-columns baris 75 dan 103)
$ (versi HEAD kedua berkas)
3 temuan yang sama, pada baris yang tidak diubah task ini (berasal dari FE-FIN-108)
$ grep pola Tailwind, warna/px literal, !important, style inline, elemen mentah, console/localStorage, UUID pada 607 baris tambahan
0 temuan untuk setiap pola
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/finance/medical-service-payables/{id}`, modal Koreksi Potongan Pajak | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik menjalankan build dan uji tampilan sendiri; dev server dan peramban tidak dinyalakan agent. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat rincian | "Memuat potongan pajak pembayaran..." |
| Gagal memuat (termasuk `403` tanpa `Read`) | `InformationAlert` merah dengan pesan backend + **Coba Lagi** |
| Pembayaran tanpa potongan pajak | "Pembayaran ini tidak memiliki potongan pajak." |
| Menyimpan | Isian dan tombol nonaktif; klik ganda ditahan |
| Gagal menyimpan (`400`, `422`) | Pesan backend di bagian atas formulir; baris tidak berubah |
| `409` | Pesan backend + keterangan muat ulang; kembali ke daftar; rincian dimuat ulang |
| Berhasil | Alert hasil dengan selisih; daftar menampilkan baris asli, pembalik, dan pengganti |
| Tanpa hak `CorrectTax` | Tombol tidak tampil |

## 5. Endpoint yang dikonsumsi

#### Corporate / Finance Management / Payment

Base URL: `/api/v1/corporate/finance-management/payments` (`FinancePaymentsController`)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/{id}` | Rincian pembayaran beserta potongan (termasuk pembalik, pengganti, `isCorrected`) | `FinancePayment : Read` |
| `POST` | `/{id}/tax-deductions/{deductionId}/correction` | Koreksi satu baris pajak: `mode`, `taxBaseAmount`/`taxRatePercent` (MANUAL), `reason`, `expectedRowVersion` | `FinancePayment : CorrectTax` |

Tidak ada endpoint baru; `Detail Utang Jasa Medis` (`FE-FIN-108`) tidak berubah kontraknya.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada berkas baru dan yang diubah | `0 errors`, `0 warning` | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/finance-payment-tax-correction.test.mjs` | 10/10: status baris, baris yang boleh dikoreksi, mode, validasi, isi request, selisih (`JM-UAT-09`), normalisasi respons, kecocokan endpoint/hak akses/mode/field dengan Backend, penjagaan sumber | `PASS` | Keluaran perintah |
| `tests/unit/finance-*.test.mjs` dan `direct-payment-threshold-workflow.test.mjs` (18 berkas) | 216/216 | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | Berkas baru 0 temuan; 3 temuan lama `FE-FIN-108` sama dengan HEAD | `PASS` | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| Suite penuh `npm run test:unit` | Tidak dijalankan | `NOT RUN` | Hanya berkas terkait yang dijalankan |
| `npm run build` | Dijalankan pemilik dan dilaporkan lulus (7 Desember 2026): keluaran yang ditempel memuat tahap `prepare-standalone` ("Standalone runtime siap dijalankan") dan `npm start` Next.js 16.2.12 "Ready" di `localhost:3000`; keluaran `next build` penuh tidak saya lihat | `PASS` (dilaporkan pemilik) | Pernyataan pemilik |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/finance-payment-tax-correction.test.mjs — PASS (10/10)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent; `BE-FIN-155` belum di-build dan migration `BE-FIN-149` belum diterapkan. Panduan uji manual (prasyarat: pembayaran jasa medis `PAID` dengan baris PPh 21 sistem, dr. Budi tanpa NPWP lalu NPWP diperbaiki di Data Penggajian, tab Pajak):

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka detail utang dr. Budi, lihat tabel Pembayaran | Baris **Lunas** (bukan pembalik) punya tombol **Koreksi Pajak**; baris lain tidak |
| M2 | Tekan **Koreksi Pajak** | Modal memuat potongan pajak; baris PPh 21 berlabel "Dihitung sistem", status Berlaku, masa pajak terisi |
| M3 | Tekan **Koreksi** pada baris PPh 21, isi alasan kurang dari 10 karakter, tekan **Hitung Ulang dan Koreksi** | Galat di alasan; tidak ada permintaan jaringan |
| M4 | Isi alasan sah dan kirim (`JM-UAT-09`) | Baris asli **Dikoreksi**, ada **Pembalik** (bertanda minus) dan **Pengganti**, masa pajak sama dengan baris asli; alert selisih (contoh kelebihan Rp 75.000) |
| M5 | Periksa total pembayaran dan sisa utang di Detail Utang | Tidak berubah |
| M6 | Pada baris yang sudah **Dikoreksi** | Tidak ada tombol **Koreksi**; pada baris **Pengganti** tombol masih ada (dapat dikoreksi lagi) |
| M7 | Dari sesi lain koreksi baris yang sama lebih dulu, lalu kirim dari sesi ini (`JM-UAT-10`) | Pesan backend 409 + keterangan muat ulang; rincian dimuat ulang |
| M8 | Penerima tanpa data NPWP di Data Penggajian | Pesan backend 422 di formulir; tidak ada baris baru |
| M9 | Akun tanpa `CorrectTax` | Tombol **Koreksi Pajak** tidak tampil |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Tombol hanya pada pembayaran `PAID`, baris pajak, dijaga `FinancePayment : CorrectTax` | Terpenuhi di source | `isCorrectableTaxRow`; kolom Aksi (`PAID` dan bukan pembalik); `canReadPayment && canCorrectTax`; test |
| (2) Hitung Ulang untuk baris sistem; DPP dan tarif untuk baris ketik | Terpenuhi di source | `getCorrectionMode`; formulir `isManual`; request RECALCULATE tanpa DPP/tarif |
| (3) Alasan 10–500 karakter | Terpenuhi di source | `validateCorrectionForm`; test batas |
| (4) Selisih sebagai kelebihan atau kekurangan potong dengan arahan koreksi utang | Terpenuhi di source | `describeCorrectionDifference` dari `differenceAmount`; test |
| (5) `409` → pesan + muat ulang | Terpenuhi di source | Hook: `info.status === 409` → pesan backend + `reload()` |
| (6) Baris lama tetap tampil bertanda dikoreksi | Terpenuhi di source | Daftar memuat baris asli, pembalik, pengganti dengan `StatusBadge` |
| DoD: `JM-UAT-09`, `10` lulus di layar | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M9 |

## 8. Delta, risiko, dan catatan penutup

| Hal | Isi |
| --- | --- |
| **Delta terhadap roadmap** | "Detail pembayaran yang sudah ada" tidak ada; tombol ditempatkan di tabel Pembayaran pada Detail Utang Jasa Medis sesuai keputusan pemilik 7 Desember 2026 |
| **Jalur MANUAL belum terjangkau** | Pembayaran jasa medis tidak memuat baris pajak ketik (PPh 21 sistem; potongan lain bukan pajak). Baris ketik (mis. PPh 23 supplier, contoh `AC-PJK-04`) hanya ada pada pembayaran supplier, yang tidak punya layar detail. Formulir MANUAL (DPP dan tarif, nilai otomatis) sudah dibuat dan diuji lewat test, tetapi baru dapat dipakai bila ada layar yang membuka modal ini untuk pembayaran supplier |
| "Hitung Ulang" | Baris sistem tidak menampilkan nilai pengganti sebelum disimpan: nilainya dihitung backend saat koreksi disimpan dan tampil sesudahnya sebagai baris Pengganti. Blueprint menyebut tombol **Hitung Ulang**; di sini tombol konfirmasi berlabel **Hitung Ulang dan Koreksi** |
| Rincian hitung pajak (§28.3 nomor 3) | Dasar tampil mengikuti hak `FinancePayment : Read` (respons potongan memuat DPP, tarif, versi, tanpa rincian hitung mesin). Kontrak belum menyebut hak khusus "lihat nominal" untuk rincian pajak |
| Selisih uang | Tidak diselesaikan otomatis; petugas memakai koreksi utang yang sudah ada. Kejadian koreksi tertahan (`HELD`) sampai `FIN-OQ-151` |
| Temuan lama `FE-FIN-108` | Tiga pemakaian `StatusBadge variant=…` (detail view baris 53; table-columns baris 75 dan 103) ditandai pemeriksa CSS: warna ditentukan `status`, bukan `variant`. Tidak diperbaiki di task ini; perlu dilihat saat uji tampilan `FE-FIN-108` |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` detail view, table-columns, `payment-constants.jsx`, `finance-payment-ap-view.jsx` (`FE-FIN-109`/`110`); `??` berkas baru. `FE-FIN-109` dan `110` masih belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik: terapkan `BE-FIN-149`, build backend, uji manual M1–M9 (dan uji `FE-FIN-109`, `110`). (2) Seluruh task frontend REV-25 (`FE-FIN-108`..`111`) kini ada di source. (3) Layar setujui, tandai dibayar, dan detail pembayaran supplier adalah pekerjaan terpisah bila diinginkan |
