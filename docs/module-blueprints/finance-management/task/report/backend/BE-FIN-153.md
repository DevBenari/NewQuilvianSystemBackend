# Laporan Perubahan Backend — `BE-FIN-153`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-153` |
| Judul | Potongan pajak yang diketik petugas selalu ber-DPP dan bertarif |
| Slice | `MVP-J4` (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-293`; `FIN-DEC-296`; `FIN-DES-148`; `FIN-VAL-321`, `FIN-VAL-322`; `JM-UAT-07`, `08`; `X.T9`, `X.T12` |
| Contract version | `FIN-API-1.14` Payment (`POST /payments`, `PUT /payments/{id}`); validasi X — Blueprint Revisi 24 |
| Dependency | `BE-FIN-148` 🟡 (kolom pajak pada `FinPaymentDeduction`, belum di-build) |
| Klasifikasi | `MEDIUM` — mengubah validasi transaksi uang keluar yang sudah berjalan (`TOUCHED LEGACY`); tanpa endpoint atau skema baru |
| Task mode | `BACKEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`..`152` dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–3 terpenuhi menurut review dan penelusuran angka. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). **Belum:** UAT `JM-UAT-07`/`08` dan `X.T9`/`X.T12` pada data uji (butuh `BE-FIN-149` diterapkan) |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` |
| Keberlakuan | `TOUCHED LEGACY` — `FinancePaymentService`, `FinancePaymentsController`, `FinancePaymentDtos` |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-API-001` |
| Hak akses | Tidak berubah (`FinancePayment:Create`/`Update`/`MarkPaid` yang sudah ada) |
| Wewenang | Source: dipakai. Migration, database, deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

Saat membayar supplier jasa (misalnya kebersihan) atau sewa, Finance memotong PPh 23 atau PPh 4(2). Sebelumnya
petugas hanya mengetik nominal, sehingga DPP dan tarifnya tidak tercatat dan salah ketik tidak terdeteksi. Kini setiap
baris pajak yang diketik **wajib** membawa DPP dan tarif, dan nominalnya harus sama dengan DPP × tarif.

| Contoh | DPP | Tarif | Nilai dikirim | Hasil |
| --- | --- | --- | --- | --- |
| `JM-UAT-07` PPh 23 jasa kebersihan | 50.000.000 | 2% | (kosong / 0) | Tersimpan **Rp 1.000.000** (diisi server) |
| `JM-UAT-08` salah ketik | 50.000.000 | 2% | 900.000 | **400** "Nilai potongan pajak harus sama dengan DPP × tarif." |
| Nilai benar dikirim | 50.000.000 | 2% | 1.000.000 | Tersimpan Rp 1.000.000 |
| Pembulatan rupiah | 12.345.678 | 2% | (kosong) | Rp 246.914 (246.913,56 dibulatkan) |
| PPh 4(2) sewa | 10.000.000 | 10% | (kosong) | Rp 1.000.000 |
| `X.T9` klien mengirim `isSystemCalculated: true` | — | — | — | **400** |

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` | Diperbarui (+133/−60) | `BuildDeduction` — satu jalur validasi untuk susun dan ubah draft (dua salinan loop lama diganti); `PPH23`/`PPH4_2` diterima; `IsTaxDeductionType`; masa pajak diisi saat `PAID`; `PaymentDeductionRequest` mendapat empat parameter opsional di akhir |
| `Areas/Corporate/FinanceManagement/Payable/Dtos/FinancePaymentDtos.cs` | Diperbarui (+42 pada task ini) | Request: `taxableGrossAmount`, `taxBaseAmount`, `taxRatePercent`, `isSystemCalculated`. Response: kolom pajak, penanda sistem, pembalik, masa pajak, alasan koreksi (tanpa `TaxCalculationJson`) |
| `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` | Diperbarui (+14/−2 pada task ini) | Pemetaan request dan response potongan |

## 3. Aturan yang diterapkan (`BuildDeduction`)

| Urutan | Aturan | Kode |
| ---: | --- | --- |
| 1 | `isSystemCalculated = true` dari klien ditolak (`FIN-VAL-321`); baris sistem hanya dibuat server (`BE-FIN-154`) | 400 |
| 2 | Jenis: `PPH21`, `PPH23`, `PPH4_2`, `KASBON`, `PATIENT_DEBT`, `SITTING_FEE`, `KSO`, `IURAN`, `OTHER` | 400 |
| 3 | Arah, alasan `OTHER`, nomor referensi — aturan lama, tidak berubah | 400 |
| 4 | Baris pajak (`PPH21`/`PPH23`/`PPH4_2`): DPP wajib > 0 dan ≤ 2 desimal; tarif wajib 0–100 dan ≤ 4 desimal; bruto opsional, > 0 dan ≤ 2 desimal | 400 |
| 5 | Baris pajak: nilai = `ROUND(DPP × tarif / 100, 0)` (pembulatan menjauhi nol). Nilai 0/kosong → diisi hasil hitung; nilai lain yang berbeda → ditolak (`FIN-VAL-322`) | 400 "Nilai potongan pajak harus sama dengan DPP × tarif." |
| 6 | Baris bukan pajak yang membawa DPP/tarif/bruto ditolak | 400 |
| 7 | Nilai akhir harus > 0 (tarif 0% menghasilkan 0 → ditolak) | 400 |
| 8 | Saat `mark-paid`: masa pajak (`TaxPeriodYear`, `TaxPeriodMonth`) setiap baris jenis pajak yang belum bermasa diisi dari tanggal bayar WIB (`FIN-DES-148`) | — |

Batas desimal pada langkah 4 mengikuti presisi kolom (`numeric(18,2)` dan `numeric(9,4)`). Tanpa batas ini, database
membulatkan nilai diam-diam sesudah pemeriksaan "nilai = DPP × tarif" lolos.

## 4. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `PPH23`, `PPH4_2` diterima | Terpenuhi | `ValidateDeductionType`; check database diperluas di `BE-FIN-148`/`149` |
| (2) Baris pajak ketik wajib DPP dan tarif; nilai = DPP × tarif dibulatkan; selisih → 400 | Terpenuhi menurut review dan penelusuran | Bagian 3 langkah 4–5; bagian 1 |
| (3) Klien mengirim baris `isSystemCalculated` → 400 | Terpenuhi menurut review | Bagian 3 langkah 1 |

## 5. Delta dan perubahan perilaku (dicatat, bukan mengubah kontrak)

| Hal | Penjelasan |
| --- | --- |
| **Perubahan perilaku untuk layar lama** | Baris `PPH21` yang diketik **tanpa** DPP dan tarif — yang sebelumnya diterima pada pembayaran supplier — kini ditolak 400. Ini maksud `FIN-DEC-296`, tetapi layar pembayaran harus mengirim `taxBaseAmount` dan `taxRatePercent` (`FE-FIN-109`). Draft lama yang memuat baris seperti itu tetap aman sampai diubah; saat diubah, DPP dan tarifnya wajib diisi |
| Nilai kosong diisi server | Kontrak menulis "Nilai Rp 1.000.000 terisi otomatis" (`JM-UAT-07`). Server ikut mengisinya bila nilai 0, sehingga hasilnya sama walau layar tidak menghitung |
| Batas desimal DPP/tarif/bruto | Lihat bagian 3 |
| DPP/tarif pada baris bukan pajak ditolak | Mencegah data pajak palsu pada kasbon/iuran |
| Masa pajak diisi saat `mark-paid` untuk semua jenis pembayaran | `FIN-DES-148` berlaku untuk setiap baris pajak. Ditaruh di jalur `PAID` yang dipakai bersama; `BE-FIN-154` tinggal memakainya untuk jasa medis |
| Validasi dua jalur disatukan | Dua salinan loop yang identik di `CreateDraftAsync` dan `UpdateDraftAsync` diganti satu `BuildDeduction`, supaya aturan pajak tidak mungkin berbeda antara susun dan ubah |
| Respons potongan memuat kolom pembalik dan koreksi | Disiapkan untuk `BE-FIN-155`; nilainya kosong sampai koreksi ada |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| Review diff dan scope | 3 berkas; tidak menyentuh alokasi, persetujuan, atau penolakan jenis `MEDICAL_SERVICE` (milik `BE-FIN-154`) |
| Pemakai lain jenis potongan pembayaran | Hanya `FinancePaymentService` dan `FinanceMedicalServiceTaxService`. Kejadian `PEMBAYARAN-HUTANG-SUPPLIER` mengirim total utang tanpa memecah potongan, jadi jenis baru tidak mengubah bentuk kejadian |
| Penelusuran angka | `PASS` — bagian 1 |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| UAT `JM-UAT-07`/`08`, `X.T9`/`X.T12` | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji pemilik:**

1. `POST /payments` supplier dengan potongan `{ "deductionType": "PPH23", "direction": "DEDUCTION", "amount": 0, "taxBaseAmount": 50000000, "taxRatePercent": 2 }` → baris tersimpan Rp 1.000.000, `netTransferAmount` berkurang Rp 1.000.000.
2. Ulangi dengan `"amount": 900000` → 400.
3. Kirim `"isSystemCalculated": true` → 400.
4. Setujui dan tandai lunas → `taxPeriodYear`/`taxPeriodMonth` terisi bulan bayar.

## 7. Risiko

| Risiko | Penjelasan | Pemilik |
| --- | --- | --- |
| Layar pembayaran yang belum diperbarui | Potongan `PPH21` tanpa DPP/tarif ditolak sampai `FE-FIN-109` selesai | Frontend / pemilik rilis |
| Pemotongan PPh tanpa NPWP pada baris ketik | Tarif yang diketik petugas dipakai apa adanya; tambahan tarif tanpa NPWP tidak dihitung otomatis untuk baris ketik | PIC Pajak |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Migration / database | Tidak ada |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik (garis diratakan), tabel gelombang, tabel task, register, traceability `FR-FIN-293` |
| Langkah berikutnya | Pemilik: build dan langkah uji bagian 6. Task berikutnya: `BE-FIN-154` (bayar utang jasa medis dengan PPh 21 sistem), yang kini punya semua prasyarat source (`150`, `152`, `153`) |
