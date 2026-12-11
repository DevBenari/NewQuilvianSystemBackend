# PAY-BE-FIX-049 — Bruto PPh 21 dokter dari komponen jasa dokter (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 10.1, 13 (K-18, K-19), dan 14; `MF-DEC-013`.

`dotnet build`: **NOT RUN**. `MIGRATION`: **diperlukan, belum dibuat** (daftar di bawah). `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area HealthServices (MasterData, BillingManagement, MedicalFeeManagement) dan Corporate/FinanceManagement; tabel `Mst`, `Bil`, `Mdf`, `Fin` yang sudah ada; `TOUCHED LEGACY`.

## Ringkas

Dasar PPh 21 dokter bukan lagi nominal yang dibayar, melainkan:

**komponen jasa dokter − diskon yang ditanggung dokter, sebelum bagi hasil**, sebanding dengan bagian utang yang dibayar.

Bila angkanya tidak dapat ditentukan tanpa menebak, pajaknya tidak dihitung dan pembayarannya **tertahan** sampai diisi. Seluruh tarif tidak pernah dianggap jasa dokter.

## Prasyarat — migration (dibuat dan diterapkan pemilik)

Semua kolom boleh kosong, tanpa check constraint, tanpa pengisian data lama. **Terapkan sebelum backend dijalankan**: tanpa kolom ini, kueri master tarif, tagihan, dan jasa medis yang sudah ada akan gagal.

| Tabel | Kolom | Tipe |
| --- | --- | --- |
| `MstTariff` | `DoctorServiceAmount` | `numeric(18,2)` |
| `BilInvoiceItem` | `DoctorServiceAmount` | `numeric(18,2)` |
| `BilDiscountApplication` | `DiscountBearer` | `varchar(20)` |
| `BilDiscountApplication` | `DoctorServicePortionAmount` | `numeric(18,2)` |
| `MdfServiceFeeDetail` | `DoctorServiceGrossAmount` | `numeric(18,2)` |
| `MdfServiceFeeDetail` | `DoctorDiscountAmount` | `numeric(18,2)` |
| `MdfServiceFeeDetail` | `DoctorServiceNote` | `varchar(500)` |
| `MdfServiceFeeAdjustment` | `TaxGrossAmount` (bertanda; koreksi potong = negatif) | `numeric(18,2)` |
| `MdfServiceFeeAdjustment` | `TaxGrossNote` | `varchar(500)` |

Dua tabel lain milik Tahap 2 (`PrlBpjsProgramRate`, `PrlBpjsMembership`) dijelaskan pada PAY-BE-FIX-043 dan 044.

## Dampak operasional — baca sebelum deploy

1. **Pembayaran jasa medis dokter akan tertahan** (422 `FIN_TAX_GROSS_MISSING`) untuk semua utang yang hasil jasanya belum punya bruto pajak, termasuk **semua utang lama** dan draf yang belum disetujui. Isi lewat `PUT .../tax-gross` sebelum dibayar.
2. Hak akses baru `MedicalFeeServiceFees : SetTaxGross` harus diberikan lewat **Akses Role**.
3. Isi `DoctorServiceAmount` pada master tarif lebih dulu. Hanya tagihan yang dibuat atau diubah sesudahnya yang membawa komponen.
4. **Nilai jasa dokter pada periode yang dihitung atau dihitung ulang setelah deploy berubah** bila ada diskon yang ditanggung dokter: diskon itu sekarang mengurangi hak jasa, sesuai `MF-DEC-013` (sebelumnya diabaikan). Periode yang sudah disetujui tidak disentuh.
5. Frontend belum punya layar untuk komponen tarif, porsi diskon dokter, maupun isian bruto pajak (PAY-FE-FIX-046).

## Perubahan kontrak

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| GET/POST/PUT | master tarif | Isian `doctorServiceAmount` (opsional). Saat ubah: kosong = tetap, `0` = hapus | tetap |
| POST | `billing/invoices/{id}/discounts/{discountId}/doctor-portion` | **Baru**: dokter menyatakan porsi diskon item yang ia tanggung | `BillingDoctorDiscount : Approve` (sudah ada) |
| GET | diskon tagihan | Memuat `discountBearer`, `doctorServicePortionAmount` | tetap |
| PUT | `medical-fee/service-fees/{id}/tax-gross` | **Baru**: isi manual komponen dan diskon dokter per rincian atau koreksi | `MedicalFeeServiceFees : SetTaxGross` (**baru**) |
| GET | rincian dan koreksi hasil jasa | Memuat `doctorServiceGrossAmount`, `doctorDiscountAmount`, `doctorServiceNote`, `taxGrossAmount`, `taxGrossNote` | tetap |
| POST | `finance/payments/medical-service-tax-preview` | `grossAmount` kini **bruto pajak**; **tambahan** `allocatedAmount` | tetap |
| POST/PUT/submit/approve | pembayaran jasa medis dokter | Dapat menolak 422 `FIN_TAX_GROSS_MISSING` | tetap |

```json
// POST .../doctor-portion
{ "expectedRowVersion": "…", "doctorPortionAmount": 40000, "reason": "Porsi promo ditanggung dokter" }

// PUT .../service-fees/{id}/tax-gross
{ "expectedRowVersion": "…",
  "lines": [ { "detailId": "…", "grossAmount": 600000, "discountAmount": 50000, "reason": "Sesuai rincian tarif Januari" } ] }
```

## Aturan yang diterapkan

### Komponen jasa dokter

| Hal | Aturan |
| --- | --- |
| Master tarif | Opsional; tidak negatif, paling banyak dua desimal, tidak melebihi harga normal |
| Disalin ke baris tagihan | Hanya bila harga satuan baris **sama** dengan harga normal tarif dan komponen ≤ harga. Harga lain (mis. kontrak penjamin) → kosong |
| Perubahan tarif | Tidak mengubah baris tagihan lama; baris diperbarui hanya bila tarif atau harga satuannya diubah |
| Retur obat dan pemulihan baris | Membawa salinan komponen baris asal |

### Siapa menanggung diskon (K-19)

| Diskon | Penanggung tercatat | Mengurangi jasa dokter |
| --- | --- | --- |
| Diskon jasa dokter | `DOCTOR` | Seluruhnya |
| Promo atau diskon lain | `HOSPITAL` (bawaan) | Tidak |
| Promo item yang porsinya dinyatakan dokter | `SHARED` atau `DOCTOR` | Hanya porsi itu |
| Diskon seluruh tagihan | `HOSPITAL` | Tidak; tidak dapat dibebankan ke dokter |

Hanya dokter pemilik layanan yang dapat menyatakan porsinya (pelaksana baris bila tercatat, selain itu DPJP), pada tagihan yang masih terbuka.

### Jasa Medis

| Hal | Aturan |
| --- | --- |
| Hak jasa | Dikurangi diskon yang ditanggung dan disetujui dokter penerima, sekali per dokter per baris tagihan, sesudah persentase bagi hasil |
| Bruto pajak otomatis | Komponen × jumlah, hanya bila: satu rincian dokter pada baris itu, tidak ada diskon yang ditanggung dokter lain, komponen tersedia, diskon ≤ komponen |
| Selain itu | Dibiarkan kosong dengan alasannya; diisi manual |
| Isian manual | Penerima dokter; hasil jasa sudah disetujui atau diserahkan; diskon ≤ komponen ≤ nilai tagihan baris; koreksi harus sudah disetujui; alasan 10–450 karakter |
| Sesudah dibayar | Nilai yang sudah terisi tidak dapat diubah; baris yang masih kosong tetap boleh diisi agar sisa utang dapat dilunasi |

### Finance

| Hal | Aturan |
| --- | --- |
| Cara baca | Lewat `MedicalFeeTaxGrossReader` milik Jasa Medis; Finance tidak membaca tabelnya |
| Bruto satu hasil jasa | Σ (komponen − diskon) rincian + Σ koreksi yang disetujui sebelum penyerahan |
| Bruto satu pembayaran | Per utang: bruto hasil jasa × (alokasi ÷ nilai utang), dibulatkan dua desimal, lalu dijumlah |
| Perawat dan tenaga lain | Tetap nominal alokasi |
| Bruto nol | Sah (habis oleh diskon dokter); tanpa potongan PPh |
| Transfer bersih | Tetap: jumlah alokasi − potongan + tambahan |
| Pembayaran yang sudah disetujui atau dibayar | Tidak dihitung ulang |

## Penelusuran contoh (dibaca dari kode, belum dijalankan)

Tarif Rp1.000.000 dengan komponen jasa dokter Rp600.000, diskon dokter Rp50.000, satu dokter, bagi hasil 80%, kebijakan tenaga ahli DPP 50%.

| Angka | Nilai |
| --- | --- |
| Hak jasa (utang) | bagi hasil 80% menurut aturan yang ada, dikurangi Rp50.000 |
| Bruto pajak | 600.000 − 50.000 = **550.000** |
| DPP | 50% × 550.000 = **275.000** |
| Bila utang dibayar separuh | bruto pajak 275.000, DPP 137.500 |
| Promo rumah sakit Rp100.000, tanpa porsi dokter | bruto pajak tetap 600.000 |
| Promo ditanggung bersama, porsi dokter Rp40.000 | bruto pajak 560.000 |
| Komponen tarif kosong | bruto kosong → pembayaran ditolak 422 |

## Berkas

- Master data: `MstTariff.cs`, `MstTariffConfiguration.cs`, `TariffDtos.cs`, `TariffController.cs`.
- Billing: `BilInvoiceItem.cs`, `BilDiscountApplication.cs`, kedua configuration-nya, `BillingDiscountDtos.cs`, `BillingDiscountService.cs`, `BillingInvoiceService.cs`, `BillingDrugReturnService.cs`, `BillingSupersededItemReviewService.cs`, `BillingInvoicesController.cs`.
- Jasa Medis: `MedicalFeeDoctorServiceFigures.cs` (baru), `MedicalFeeTaxGrossReader.cs` (baru), `MedicalFeeCalculationService.cs`, `MedicalFeeAdjustmentService.cs`, `MedicalFeePeriodService.cs`, `MedicalFeeServiceFeesController.cs`, DTO dan model/configuration `MdfServiceFeeDetail`, `MdfServiceFeeAdjustment`.
- Finance: `FinanceMedicalServiceTaxService.cs`, `FinancePaymentService.cs`, `FinancePaymentDtos.cs`.
- `Program.cs` (registrasi `MedicalFeeTaxGrossReader`).

## Hasil pemeriksaan

HASIL_PEMERIKSAAN

## Risiko tersisa

- Belum di-build dan belum diuji jalan.
- Billing belum mengisi `PerformerType` dan `PerformerReferenceId` pada baris tagihan (tidak ditemukan penulisnya), sehingga pemilik porsi promo praktis adalah DPJP.
- Bila DPJP menyetujui diskon pada baris yang dikerjakan dokter lain, bruto baris itu ditahan untuk diisi manual dan hak jasa pelaksana tidak dikurangi.
- Mengubah isian bruto sesudah pembayaran disetujui (belum dibayar) tidak mengubah angka pembayaran yang sudah disetujui.
- Utang lama yang sudah dibayar sebagian: bagian terdahulu dipajaki atas nominal alokasi (cara lama), sisanya atas bruto baru. Data lama tidak diubah.
- Layar pembayaran masih menampilkan "Bruto dibayar" (jumlah alokasi) sementara DPP dihitung dari bruto pajak. Angka transfer bersih tetap benar; label bruto pajak ditambahkan pada PAY-FE-FIX-046.
- Karena bruto dihitung sebelum bagi hasil, potongan PPh dokter umumnya **lebih besar** daripada sebelumnya. Ini sesuai K-18.

## Keputusan yang masih terbuka

1. Pembagian komponen jasa dokter bila satu baris dikerjakan beberapa dokter (tim operasi). Sekarang diisi manual.
2. Komponen jasa dokter pada harga kontrak penjamin. Sekarang kosong dan diisi manual.
3. Bruto pajak koreksi. Sekarang selalu manual.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| Buat dan terapkan migration kolom di atas | `BELUM DIJALANKAN` |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime: simpan tarif dengan komponen, buat tagihan, pastikan baris membawa komponen | `BELUM DIJALANKAN` |
| Uji runtime: hitung periode jasa medis dengan dan tanpa diskon dokter | `BELUM DIJALANKAN` |
| Uji runtime: pratinjau pajak pembayaran dokter (lengkap, kosong, bayar sebagian) | `BELUM DIJALANKAN` |
| Uji runtime: isi bruto manual pada utang lama lalu bayar | `BELUM DIJALANKAN` |
