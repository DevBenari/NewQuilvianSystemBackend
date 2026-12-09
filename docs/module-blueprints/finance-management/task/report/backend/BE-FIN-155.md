# Laporan Perubahan Backend — `BE-FIN-155`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-155` |
| Judul | Potongan pajak yang keliru setelah dibayar dapat dikoreksi tanpa mengubah catatan lama |
| Slice | `MVP-J4` (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-294`; `FIN-DEC-297`; `FIN-DES-149`; `FIN-VAL-323`..`326`; permission `FinancePayment:CorrectTax`; `JM-UAT-09`, `10`; `X.T13`, `X.T14` |
| Contract version | `FIN-API-1.14` `POST /payments/{id}/tax-deductions/{deductionId}/correction`; integrasi X — Blueprint Revisi 24 |
| Dependency | `BE-FIN-154` 🟡 (baris PPh 21 sistem, masa pajak) — source, belum di-build |
| Klasifikasi | `MEDIUM` — satu service baru dan satu endpoint; menulis baris potongan dan outbox pada pembayaran yang sudah lunas, tanpa menggerakkan uang |
| Task mode | `BACKEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`..`154` dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–6 terpenuhi menurut review dan penelusuran angka. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). **Belum:** UAT `JM-UAT-09`/`10` dan `X.T13`/`X.T14` pada data uji (butuh `BE-FIN-149` diterapkan). Pengiriman kejadian koreksi ditahan sampai `FIN-OQ-151` |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` |
| Keberlakuan | `NEW CODE` (`FinancePaymentTaxCorrectionService`, DTO koreksi); `TOUCHED LEGACY` (`FinancePaymentsController`, `FinancePaymentService` — dua method dibuka `internal`, registrasi DI) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-API-001` |
| Arketipe endpoint | Transaksi — aksi pada sub-baris: `POST /payments/{id}/tax-deductions/{deductionId}/correction`. Tidak ada `PUT`/`DELETE` atas baris potongan (catatan lama tidak diubah) |
| Hak akses | Action baru `[AccessAction("CorrectTax", "Correct Payment Tax", AccessType = AccessTypes.Update)]` + `[AccessPermission("FinancePayment", "CorrectTax")]` — terdaftar lewat atribut, muncul di layar Akses Role. Tanpa hardcode peran |
| Wewenang | Source: dipakai. Migration, database, deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

Pembayaran jasa dr. Budi sudah lunas dengan potongan PPh 21 Rp 450.000, karena saat itu dr. Budi tercatat tanpa NPWP. HR
lalu memperbaiki status NPWP-nya. Petugas Finance mengoreksi baris PPh 21 itu dengan mode `RECALCULATE`:

| Baris | Nilai | Masa pajak | Tanda |
| --- | --- | --- | --- |
| Asli (tidak diubah) | 450.000 | Agustus 2027 | `isCorrected: true` |
| Pembalik | 450.000 | Agustus 2027 (disalin) | `isReversal`, menunjuk baris asli, beralasan |
| Pengganti | **375.000** (DPP 7.500.000 × 5%, ber-NPWP) | Agustus 2027 (disalin) | `isSystemCalculated`, beralasan |
| Selisih (`differenceAmount`) | **+75.000** (kelebihan potong) | | |

Transfer bersih dan sisa utang **tidak** berubah. Uang Rp 75.000 yang terlanjur dipotong diselesaikan petugas lewat
koreksi utang yang sudah ada, bukan otomatis. Koreksi kedua atas baris yang sama ditolak **409** (`JM-UAT-10`).

Untuk baris yang diketik petugas (misalnya PPh 23 supplier Rp 4.000.000 yang seharusnya Rp 400.000, contoh `AC-PJK-04`), dipakai
mode `MANUAL`: petugas mengirim DPP dan tarif yang benar, dan nilainya wajib sama dengan DPP × tarif (aturan `BE-FIN-153`).

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentTaxCorrectionService.cs` | Baru | Validasi, pembalik, pengganti (`RECALCULATE`/`MANUAL`), kejadian koreksi `HELD`, audit |
| `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` | Diperbarui | Endpoint koreksi; `isCorrected` pada respons potongan; konstruktor menerima service koreksi |
| `Areas/Corporate/FinanceManagement/Payable/Dtos/FinancePaymentDtos.cs` | Diperbarui | `PaymentTaxCorrectionRequest`, `PaymentTaxCorrectionResponse`, `PaymentDeductionResponse.IsCorrected` |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` | Diperbarui (2 baris akses) | `BuildDeduction` dan `IsTaxDeductionType` menjadi `internal` supaya koreksi `MANUAL` memakai aturan `FIN-VAL-322` yang persis sama |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui (+2) | `AddScoped<FinancePaymentTaxCorrectionService>()` |

## 3. Aturan yang diterapkan

| Urutan | Aturan | Kode |
| ---: | --- | --- |
| 1 | `mode` = `RECALCULATE` atau `MANUAL`; alasan 10–500 karakter (`FIN-VAL-325`); `expectedRowVersion` terisi | 400 |
| 2 | Transaksi `Serializable` + kunci `FIN_PAYMENT_<id>` (kunci yang sama dengan `mark-paid`/tolak) | — |
| 3 | Pembayaran ada; `RowVersion` sama dengan yang dikirim | 404 / 409 |
| 4 | Baris potongan ada di pembayaran itu | 404 |
| 5 | Pembayaran `PAID`; baris jenis pajak (`PPH21`/`PPH23`/`PPH4_2`); bukan baris pembalik (`FIN-VAL-323`) | 422 |
| 6 | Belum pernah dibalik (`FIN-VAL-324`, lapis service); bila koreksi bersamaan lolos, unique parsial `IX_FinPaymentDeduction_ReversalOfDeductionId` menolak dan diterjemahkan ke 409 | 409 |
| 7 | Baris sistem → hanya `RECALCULATE`; baris ketik → hanya `MANUAL` | 400 |
| 8 | Pembalik: salinan baris asli + `IsReversal`, `ReversalOfDeductionId`, masa pajak asal, alasan. Pembalik baris sistem tetap bertanda sistem supaya data tahun berjalan cara kumulatif ikut berkurang (`FIN-VAL-326` dijamin check DB) | — |
| 9 | Pengganti `RECALCULATE`: `FinanceMedicalServiceTaxService.CalculateAsync` atas bruto baris asli, tanggal = tanggal bayar (masa asal), pembayaran ini dikecualikan dari data tahun berjalan. Data pajak/kebijakan tidak ada → 422 berkode | 422 |
| 10 | Pengganti `MANUAL`: `BuildDeduction` dengan DPP/tarif/nilai dari permintaan (`FIN-VAL-322`) | 400 |
| 11 | Pengganti bernilai nol → tanpa baris pengganti | — |
| 12 | Total potongan, transfer bersih, dan sisa utang **tidak** diubah; `RowVersion` pembayaran diperbarui | — |
| 13 | Selisih ≠ 0 → satu baris outbox kode sementara `KOREKSI-POTONGAN-PAJAK`, nilai = \|selisih\|, komponen `PEMBALIK-<jenis>` dan `PENGGANTI-<jenis>`, status **`HELD`** dengan alasan `FIN-OQ-151` (worker hanya mengirim `PENDING`) | — |
| 14 | Audit `FinancePayment.TaxCorrected`: id pembayaran, id baris asli/pembalik/pengganti, selisih, alasan, pelaku — tanpa nama penerima | — |

## 4. Endpoint

| Method | Path | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/finance-management/payments/{id}/tax-deductions/{deductionId}/correction` | `[AccessPermission("FinancePayment", "CorrectTax")]` | `mode`, `taxBaseAmount`, `taxRatePercent`, `amount` (hanya `MANUAL`), `reason`, `expectedRowVersion` | `payment` (detail: baris asli `isCorrected`, pembalik, pengganti), `originalDeductionId`, `reversalDeductionId`, `replacementDeductionId`, `differenceAmount` | 200, 400, 403, 404, 409, 422 |

**Contoh permintaan (`JM-UAT-09`):**

```json
{ "mode": "RECALCULATE", "reason": "Status NPWP dr. Budi diperbaiki HR", "expectedRowVersion": "…" }
```

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Hanya `PAID` dan baris pajak | Terpenuhi menurut review | Bagian 3 langkah 5 |
| (2) Pembalik + pengganti bermasa asal dan beralasan | Terpenuhi menurut review | Langkah 8–10 |
| (3) Transfer bersih dan sisa utang tidak berubah; `differenceAmount` dikembalikan | Terpenuhi menurut review | Langkah 12; respons |
| (4) Koreksi kedua → 409 | Terpenuhi menurut review | Langkah 6 (service dan database) |
| (5) Baris outbox koreksi ditulis, pengiriman ditahan (`FIN-OQ-151`) | Terpenuhi menurut review | Langkah 13 |
| (6) Audit tanpa nama penerima | Terpenuhi | Langkah 14 |

## 6. Delta (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| **Kode kejadian sementara `KOREKSI-POTONGAN-PAJAK`** | `FIN-OQ-151` belum memutuskan apakah koreksi butuh kode sendiri atau memakai kejadian penyesuaian yang ada. Baris harus punya kode agar dapat ditulis; kode ini tidak masuk katalog yang diratifikasi dan barisnya selalu `HELD`. Setelah keputusan, baris `HELD` dapat diterbitkan ulang dengan kode final |
| Isi kejadian: nilai = \|selisih\| + komponen pembalik/pengganti | Belum ada aturan posting; komponen menyimpan kedua nilai agar arah selisih tidak hilang |
| Tanggal kejadian = tanggal koreksi (WIB); masa pajak baris = masa asal | Koreksi terjadi sekarang. Bila periode akuntansinya tertutup, berlaku prosedur Accounting (keputusan pemilik 4 Desember 2026) |
| Selisih nol → tanpa baris outbox | Tidak ada yang perlu dijurnal; kejadian bernilai nol ditolak outbox |
| Respons dibungkus `{ payment, …, differenceAmount }` | Kontrak menyebut "detail pembayaran … ditambah `differenceAmount`"; pembungkus memakai ulang `PaymentDetailResponse` apa adanya |
| `RECALCULATE` memakai kebijakan yang berlaku pada tanggal bayar | "Dihitung ulang dari data terkini" untuk masa pajak asal: data penerima terkini, aturan masa itu |

## 7. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| Review diff dan scope | Tidak menyentuh total pembayaran, alokasi, utang, mutasi, atau kas |
| Konsistensi dengan cara kumulatif (`BE-FIN-152`) | Pembalik baris sistem bertanda sistem dan bermasa asal, sehingga dikurangkan; pengganti ikut dijumlahkan |
| Penelusuran angka contoh kontrak | `PASS` — bruto 15.000.000, DPP 7.500.000, tanpa NPWP 450.000, ber-NPWP 375.000, selisih 75.000 |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| UAT `JM-UAT-09`/`10`, `X.T13`/`X.T14` | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji pemilik:**

1. Pembayaran jasa medis `PAID` dengan dokter yang `PrlTax`-nya tanpa NPWP.
2. Ubah status NPWP di Data Penggajian.
3. Panggil koreksi `RECALCULATE` → periksa pembalik, pengganti, `differenceAmount`, transfer bersih tetap, sisa utang tetap.
4. Periksa outbox: satu baris `KOREKSI-POTONGAN-PAJAK` berstatus `HELD`.
5. Ulangi koreksi pada baris yang sama → 409.
6. Koreksi pada pembayaran `APPROVED` → 422.

## 8. Risiko

| Risiko | Penjelasan | Pemilik |
| --- | --- | --- |
| **Kode kejadian koreksi** | Sampai `FIN-OQ-151` diputuskan, Accounting tidak menerima jurnal koreksi; posisi utang pajak di buku besar tertinggal dari Finance sebesar selisih | Accounting |
| Selisih uang tidak otomatis | Kelebihan/kekurangan potong harus diselesaikan petugas lewat koreksi utang | Prosedur Finance |
| Laporan pajak masa asal | Pembalik dan pengganti bermasa asal; laporan masa itu yang sudah dilaporkan perlu pembetulan sesuai aturan pajak | PIC Pajak |

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Migration / database | Tidak ada |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik, tabel gelombang, tabel task, register, traceability `FR-FIN-294` |
| Langkah berikutnya | Pemilik: build, terapkan `BE-FIN-149`, langkah uji bagian 7. Seluruh task backend REV-25 (`BE-FIN-148`..`155`) kini ada di source. Berikutnya frontend `FE-FIN-108`..`111` |
