# Kontrak API — Finance Management

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-1.9` |
| `last_changed_in` (1.9) | `FIN-API-1.9` — AMENDMENT REVISI 18, 6 Oktober 2026 (bagian P: endpoint sinkronisasi payroll HR dan migrasi batch NIP). Status **`draft`** |
| `last_changed_in` | `FIN-API-1.8` — AMENDMENT REVISI 17, 5 Oktober 2026 (bagian O: 15 endpoint piutang karyawan sisi Finance). Status `approved` (Yasmin, 5 Oktober 2026) |
| Status | `approved` — Revisi 1.9 disetujui pemilik (Yasmin) 6 Oktober 2026 |
| Owner | Yasmin (Product/Domain Owner Finance) |
| `approved_by` / `approved_at` | Yasmin / 2026-10-06 (untuk `1.9`) |
| Input revision | `00-interview-decisions.md` — `FIN-DEC-183`..`202`, `02-backend-architecture.md` bagian P |
| Dampak kompatibilitas | **Nol.** Seluruh endpoint baru bersifat aditif tanpa memutus kontrak endpoint yang sudah berjalan |

Seluruh endpoint pada dokumen ini berlabel **Rencana (belum tersedia)** kecuali dinyatakan
lain. Belum ada satu baris pun yang ditulis di source.

## Aturan yang berlaku untuk semua grup

| Hal | Ketentuan |
|---|---|
| Pembungkus respons | `ApiResponse<T>` — `Ok(data, pesan)` untuk berhasil, `Fail(kode, pesan)` untuk gagal |
| Bentuk daftar | `ApiResponse<PagedResult<T>>` dengan `PageNumber`, `PageSize`, `TotalData`, `TotalPage`, `Items` |
| Paging bawaan | `PageNumber = 1`, `PageSize = 25`, batas `PageSize` 1–100 |
| Route | Satu route kanonik `api/v1/corporate/finance-management/...`. Alias `health-services/...` **MUST NOT** dipakai controller baru |
| Autentikasi | `[Authorize]` di seluruh controller |
| Perintah yang memindahkan uang | Wajib header `Idempotency-Key` bertipe `Guid` (`FIN-DES-006`) |
| Perintah yang mengubah data | Wajib `ExpectedRowVersion` di body (`FIN-DES-005`) |

### Arti kode status bagi pengguna

| Kode | Arti bagi pengguna |
|---|---|
| `200` | Permintaan berhasil |
| `400` | Isian yang dikirim tidak lengkap atau formatnya salah |
| `401` | Pengguna belum masuk atau sesinya sudah berakhir |
| `403` | Pengguna tidak punya hak akses untuk tindakan ini |
| `404` | Data yang dicari tidak ditemukan |
| `409` | Data sudah diubah orang lain, atau data yang sama sudah pernah dibuat. Muat ulang sebelum melanjutkan |
| `422` | Permintaannya benar bentuknya, tetapi melanggar aturan bisnis — misalnya saldo tidak cukup atau pengaju menyetujui permohonannya sendiri |

---

## Corporate / Finance Management / Billing Intake

Base URL: `api/v1/corporate/finance-management/billing-intake`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Melihat daftar fakta dari Billing beserta apakah sudah berhasil diolah | `FinanceBillingIntake : Read` | `BillingIntakeQuery` | `ApiResponse<PagedResult<BillingIntakeResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Melihat rincian satu fakta, termasuk pesan galat bila gagal | `FinanceBillingIntake : Read` | — | `ApiResponse<BillingIntakeDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Ringkasan jumlah fakta per status untuk kartu pemantauan | `FinanceBillingIntake : Read` | — | `ApiResponse<BillingIntakeSummaryResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/consume` | Menarik dan mengolah fakta baru dari Billing secara manual | `FinanceBillingIntake : Consume` | `Idempotency-Key`, `ConsumeIntakeRequest` | `ApiResponse<BillingIntakeConsumeResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/retry` | Mengulang pengolahan satu fakta yang sebelumnya gagal | `FinanceBillingIntake : Consume` | `Idempotency-Key`, `RetryIntakeRequest` | `ApiResponse<BillingIntakeResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Receivable

Base URL: `api/v1/corporate/finance-management/receivables`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar piutang dengan penyaringan penjamin, status, dan jatuh tempo | `FinanceReceivable : Read` | `ReceivableQuery` | `ApiResponse<PagedResult<ReceivableResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu piutang beserta item, dokumen, dan riwayat pelunasan | `FinanceReceivable : Read` | — | `ApiResponse<ReceivableDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Ringkasan total piutang, sudah tertagih, dan sisa | `FinanceReceivable : Read` | `ReceivableSummaryQuery` | `ApiResponse<ReceivableSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/aging` | Umur piutang dalam empat kelompok 0-30, 31-60, 61-90, di atas 90 hari | `FinanceReceivable : Read` | `ReceivableAgingQuery` | `ApiResponse<ReceivableAgingResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/filters/metadata` | Daftar pilihan penyaring untuk layar daftar | `FinanceReceivable : Read` | — | `ApiResponse<ReceivableFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id:guid}/claim-status` | Memperbarui status kelengkapan berkas klaim | `FinanceReceivable : Update` | `UpdateClaimStatusRequest` | `ApiResponse<ReceivableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/documents` | Menambah berkas klaim ke daftar periksa | `FinanceReceivable : Update` | `AddReceivableDocumentRequest` | `ApiResponse<ReceivableDocumentResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id:guid}/documents/{documentId:guid}` | Menandai satu berkas sudah diterima | `FinanceReceivable : Update` | `UpdateReceivableDocumentRequest` | `ApiResponse<ReceivableDocumentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/adjustments` | Mengajukan koreksi nilai piutang | `FinanceReceivable : RequestAdjustment` | `Idempotency-Key`, `CreateReceivableAdjustmentRequest` | `ApiResponse<ReceivableAdjustmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/adjustments/{adjustmentId:guid}/approve` | Menyetujui koreksi yang diajukan orang lain | `FinanceReceivable : ApproveAdjustment` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<ReceivableAdjustmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/adjustments/{adjustmentId:guid}/reject` | Menolak koreksi beserta alasannya | `FinanceReceivable : ApproveAdjustment` | `RejectRequest` | `ApiResponse<ReceivableAdjustmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/write-offs` | Mengajukan penghapusan piutang tak tertagih | `FinanceReceivable : RequestWriteOff` | `Idempotency-Key`, `CreateWriteOffRequest` | `ApiResponse<ReceivableWriteOffResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/write-offs/{writeOffId:guid}/approve` | Menyetujui penghapusan yang diajukan orang lain | `FinanceReceivable : ApproveWriteOff` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<ReceivableWriteOffResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/write-offs/{writeOffId:guid}/reject` | Menolak penghapusan beserta alasannya | `FinanceReceivable : ApproveWriteOff` | `RejectRequest` | `ApiResponse<ReceivableWriteOffResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Receipt

Base URL: `api/v1/corporate/finance-management/receipts`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar penerimaan dengan penyaringan metode, shift, dan tanggal | `FinanceReceipt : Read` | `ReceiptQuery` | `ApiResponse<PagedResult<ReceiptResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu penerimaan beserta seluruh alokasinya | `FinanceReceipt : Read` | — | `ApiResponse<ReceiptDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/register` | Buku penerimaan kasir: penerimaan per tanggal dengan telusur ke tender dan kwitansi | `FinanceReceipt : Read` | `ReceiptRegisterQuery` | `ApiResponse<PagedResult<ReceiptRegisterResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/shift-reconciliation` | Membandingkan total penerimaan tunai Finance dengan `SystemCash` milik Billing per shift | `FinanceReceipt : Read` | `ShiftReconciliationQuery` | `ApiResponse<ShiftReconciliationResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mencatat penerimaan yang tidak berasal dari kasir, misalnya transfer penjamin | `FinanceReceipt : Create` | `Idempotency-Key`, `CreateReceiptRequest` | `ApiResponse<ReceiptResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/allocations` | Mengalokasikan uang penerimaan ke satu atau beberapa piutang | `FinanceReceipt : Allocate` | `Idempotency-Key`, `AllocateReceiptRequest` | `ApiResponse<ReceiptDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/allocations/{allocationId:guid}/reverse` | Membatalkan satu alokasi dengan membuat baris pembalik | `FinanceReceipt : Allocate` | `Idempotency-Key`, `ReverseAllocationRequest` | `ApiResponse<ReceiptDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reverse` | Membalik seluruh penerimaan karena tender aslinya dibatalkan Billing | `FinanceReceipt : Reverse` | `Idempotency-Key`, `ReverseReceiptRequest` | `ApiResponse<ReceiptResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Supplier Payable

Base URL: `api/v1/corporate/finance-management/supplier-payables`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar utang supplier beserta sisa yang belum dibayar | `FinanceSupplierPayable : Read` | `SupplierPayableQuery` | `ApiResponse<PagedResult<SupplierPayableResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu utang beserta item dan riwayat pembayaran | `FinanceSupplierPayable : Read` | — | `ApiResponse<SupplierPayableDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/aging` | Umur utang supplier per kelompok jatuh tempo | `FinanceSupplierPayable : Read` | `PayableAgingQuery` | `ApiResponse<PayableAgingResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menginput faktur supplier menjadi utang | `FinanceSupplierPayable : Create` | `Idempotency-Key`, `CreateSupplierPayableRequest` | `ApiResponse<SupplierPayableResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbaiki data utang yang belum pernah dibayar | `FinanceSupplierPayable : Update` | `UpdateSupplierPayableRequest` | `ApiResponse<SupplierPayableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/adjustments` | Mengajukan koreksi atau retur atas utang | `FinanceSupplierPayable : RequestAdjustment` | `Idempotency-Key`, `CreatePayableAdjustmentRequest` | `ApiResponse<PayableAdjustmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/adjustments/{adjustmentId:guid}/approve` | Menyetujui koreksi utang | `FinanceSupplierPayable : ApproveAdjustment` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<PayableAdjustmentResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Doctor Payable

Base URL: `api/v1/corporate/finance-management/doctor-payables`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar utang jasa medis dokter | `FinanceDoctorPayable : Read` | `DoctorPayableQuery` | `ApiResponse<PagedResult<DoctorPayableResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu utang dokter beserta layanan penyusunnya | `FinanceDoctorPayable : Read` | — | `ApiResponse<DoctorPayableDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/unpaid-summary` | Ringkasan per dokter: berapa fee yang belum dibayar dan sejak periode kapan | `FinanceDoctorPayable : Read` | `DoctorUnpaidSummaryQuery` | `ApiResponse<PagedResult<DoctorUnpaidSummaryResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/recognize` | Membentuk utang dari fee dokter yang sudah disetujui Medical Fee | `FinanceDoctorPayable : Create` | `Idempotency-Key`, `RecognizeDoctorPayableRequest` | `ApiResponse<DoctorPayableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/adjustments` | Mengajukan koreksi atas utang dokter | `FinanceDoctorPayable : RequestAdjustment` | `Idempotency-Key`, `CreatePayableAdjustmentRequest` | `ApiResponse<PayableAdjustmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/adjustments/{adjustmentId:guid}/approve` | Menyetujui koreksi utang dokter | `FinanceDoctorPayable : ApproveAdjustment` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<PayableAdjustmentResponse>` | **Rencana (belum tersedia)** |

`GET /unpaid-summary` adalah jawaban langsung atas keluhan yang disebut owner pada
`FIN-DEC-019`: dokter yang terlewat dibayar sebelumnya hanya ketahuan lewat Excel terpisah.

---

## Corporate / Finance Management / Payment

Base URL: `api/v1/corporate/finance-management/payments`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar pembayaran keluar beserta statusnya | `FinancePayment : Read` | `PaymentQuery` | `ApiResponse<PagedResult<PaymentResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu pembayaran beserta seluruh utang yang dilunasinya | `FinancePayment : Read` | — | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menyusun pembayaran baru, boleh mencakup banyak utang sekaligus | `FinancePayment : Create` | `Idempotency-Key`, `CreatePaymentRequest` | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Mengubah rincian pembayaran yang masih berstatus draf | `FinancePayment : Update` | `UpdatePaymentRequest` | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/submit` | Mengajukan pembayaran untuk disetujui | `FinancePayment : Submit` | `SubmitPaymentRequest` | `ApiResponse<PaymentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | Menyetujui pembayaran yang diajukan orang lain | `FinancePayment : Approve` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<PaymentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | Menolak pembayaran beserta alasannya | `FinancePayment : Approve` | `RejectRequest` | `ApiResponse<PaymentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/mark-paid` | Menandai uang sudah benar-benar keluar, beserta nomor bukti transfer | `FinancePayment : MarkPaid` | `Idempotency-Key`, `MarkPaymentPaidRequest` | `ApiResponse<PaymentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan pembayaran yang belum dibayar | `FinancePayment : Cancel` | `CancelPaymentRequest` | `ApiResponse<PaymentResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Bank Deposit

Base URL: `api/v1/corporate/finance-management/bank-deposits`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar setoran bank | `FinanceBankDeposit : Read` | `BankDepositQuery` | `ApiResponse<PagedResult<BankDepositResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu setoran | `FinanceBankDeposit : Read` | — | `ApiResponse<BankDepositResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/available-balance` | Melihat berapa kas yang masih boleh disetor hari ini | `FinanceBankDeposit : Read` | `AvailableBalanceQuery` | `ApiResponse<AvailableCashBalanceResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Membuat draf setoran | `FinanceBankDeposit : Create` | `CreateBankDepositRequest` | `ApiResponse<BankDepositResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/post` | Memposting setoran; saldo tersedia dihitung ulang saat ini juga | `FinanceBankDeposit : Post` | `Idempotency-Key`, `PostBankDepositRequest` | `ApiResponse<BankDepositResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/verify` | Menandai setoran sudah cocok dengan rekening koran bank | `FinanceBankDeposit : Verify` | `VerifyBankDepositRequest` | `ApiResponse<BankDepositResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan setoran yang belum diposting | `FinanceBankDeposit : Cancel` | `CancelBankDepositRequest` | `ApiResponse<BankDepositResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Daily Cash

Base URL: `api/v1/corporate/finance-management/daily-cash`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/current` | Posisi kas hari berjalan | `FinanceDailyCash : Read` | — | `ApiResponse<DailyCashResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Riwayat posisi kas per tanggal | `FinanceDailyCash : Read` | `DailyCashQuery` | `ApiResponse<PagedResult<DailyCashResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{cashDate}/breakdown` | Rincian penyusun angka satu tanggal, dapat ditelusuri ke penerimaan dan setoran | `FinanceDailyCash : Read` | — | `ApiResponse<DailyCashBreakdownResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{cashDate}/close` | Menutup kas satu tanggal; angkanya dibekukan setelah ini | `FinanceDailyCash : Close` | `Idempotency-Key`, `CloseDailyCashRequest` | `ApiResponse<DailyCashResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Master Data / Bank

Base URL: `api/v1/corporate/finance-management/master-data/banks`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar bank | `FinanceBank : Read` | `BankQuery` | `ApiResponse<PagedResult<BankResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Daftar pilihan bank untuk isian formulir | `FinanceBank : Read` | `onlyActive`, `search` | `ApiResponse<List<BankOptionResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu bank | `FinanceBank : Read` | — | `ApiResponse<BankResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah bank | `FinanceBank : Create` | `CreateBankRequest` | `ApiResponse<BankResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbarui bank | `FinanceBank : Update` | `UpdateBankRequest` | `ApiResponse<BankResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id:guid}/status` | Mengaktifkan atau menonaktifkan bank | `FinanceBank : Update` | `UpdateStatusRequest` | `ApiResponse<BankResponse>` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id:guid}` | Menghapus bank yang belum pernah dipakai | `FinanceBank : Delete` | — | `ApiResponse<BankDeleteResponse>` | **Rencana (belum tersedia)** |

## Corporate / Finance Management / Master Data / Bank Account

Base URL: `api/v1/corporate/finance-management/master-data/bank-accounts`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar rekening rumah sakit | `FinanceBankAccount : Read` | `BankAccountQuery` | `ApiResponse<PagedResult<BankAccountResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Pilihan rekening untuk formulir setoran dan pembayaran | `FinanceBankAccount : Read` | `accountType`, `onlyActive` | `ApiResponse<List<BankAccountOptionResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu rekening | `FinanceBankAccount : Read` | — | `ApiResponse<BankAccountResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah rekening | `FinanceBankAccount : Create` | `CreateBankAccountRequest` | `ApiResponse<BankAccountResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbarui rekening | `FinanceBankAccount : Update` | `UpdateBankAccountRequest` | `ApiResponse<BankAccountResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id:guid}/status` | Mengaktifkan atau menonaktifkan rekening | `FinanceBankAccount : Update` | `UpdateStatusRequest` | `ApiResponse<BankAccountResponse>` | **Rencana (belum tersedia)** |

## Corporate / Finance Management / Master Data / Currency

Base URL: `api/v1/corporate/finance-management/master-data/currencies`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar mata uang | `FinanceCurrency : Read` | `CurrencyQuery` | `ApiResponse<PagedResult<CurrencyResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/options` | Pilihan mata uang untuk formulir | `FinanceCurrency : Read` | `onlyActive` | `ApiResponse<List<CurrencyOptionResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Menambah mata uang | `FinanceCurrency : Create` | `CreateCurrencyRequest` | `ApiResponse<CurrencyResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbarui mata uang | `FinanceCurrency : Update` | `UpdateCurrencyRequest` | `ApiResponse<CurrencyResponse>` | **Rencana (belum tersedia)** |
| `PATCH` | `/{id:guid}/status` | Mengaktifkan atau menonaktifkan mata uang | `FinanceCurrency : Update` | `UpdateStatusRequest` | `ApiResponse<CurrencyResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/exchange-rates` | Riwayat kurs satu mata uang | `FinanceCurrency : Read` | `ExchangeRateQuery` | `ApiResponse<PagedResult<ExchangeRateResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/exchange-rates` | Menambah kurs satu tanggal | `FinanceCurrency : Update` | `CreateExchangeRateRequest` | `ApiResponse<ExchangeRateResponse>` | **Rencana (belum tersedia)** |

---

## Corporate / Finance Management / Accounting Event Monitor

Base URL: `api/v1/corporate/finance-management/accounting-events`
Contract version: `FIN-API-1.0` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar kejadian yang akan dikirim ke Accounting beserta statusnya | `FinanceAccountingEvent : Read` | `AccountingEventQuery` | `ApiResponse<PagedResult<AccountingEventResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu kejadian beserta riwayat percobaan kirim | `FinanceAccountingEvent : Read` | — | `ApiResponse<AccountingEventDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Ringkasan jumlah kejadian per status untuk kartu pemantauan | `FinanceAccountingEvent : Read` | — | `ApiResponse<AccountingEventSummaryResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/retry` | Mengirim ulang satu kejadian yang gagal | `FinanceAccountingEvent : Retry` | `Idempotency-Key`, `RetryEventRequest` | `ApiResponse<AccountingEventResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/subledger-balances` | Daftar saldo subledger per periode | `FinanceAccountingEvent : Read` | `SubledgerBalanceQuery` | `ApiResponse<PagedResult<SubledgerBalanceResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/subledger-balances` | Menyusun saldo subledger satu periode untuk dikirim ke Accounting | `FinanceAccountingEvent : Submit` | `Idempotency-Key`, `CreateSubledgerBalanceRequest` | `ApiResponse<SubledgerBalanceResponse>` | **Rencana (belum tersedia)** |

`POST /{id}/retry` **tidak** membuat kejadian baru. Ia hanya mengirim ulang baris yang sama,
karena nomor kejadian dan identitas sumbernya sudah terkunci dua unique index.

---

## Endpoint yang sudah tersedia dan tidak diubah

Kedua grup berikut sudah berjalan dan **tidak** disentuh desain ini. Dicantumkan agar pembaca
tahu keseluruhan permukaan API modul.

| Grup | Base URL | Status |
|---|---|---|
| `Corporate / Finance Management / Petty Cash / Budget` | `api/v1/corporate/finance-management/petty-cash/budget` | **Tersedia** — 9 endpoint |
| `Corporate / Finance Management / Master Data / Petty Cash Category` | `api/v1/corporate/finance-management/master-data/petty-cash-categories` | **Tersedia** — 9 endpoint |

Keduanya juga memiliki route alias `api/v1/health-services/billing-management/...` yang masih
berlaku untuk kompatibilitas. Alias itu **MUST NOT** ditiru controller baru.

---

# AMENDMENT REVISI 2

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-0.2` — status `locked` 20 September 2026 |
| Tanggal | 20 September 2026 |
| Keputusan | `FIN-DES-025`..`028` |
| Dampak kompatibilitas | **Nol konsumen rusak.** Seluruh endpoint yang berubah berlabel `Rencana (belum tersedia)` dan belum pernah ada kodenya |

## A.1 Grup yang diganti namanya

Grup **Corporate / Finance Management / Doctor Payable** pada revisi 1 **digantikan** grup di
bawah. Base URL, nama DTO, dan hak aksesnya ikut berubah.

## Corporate / Finance Management / Medical Service Payable

Base URL: `api/v1/corporate/finance-management/medical-service-payables`
Contract version: `FIN-API-0.2` — status `locked` 20 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar utang jasa tenaga medis, dapat disaring per jenis penerima dan periode | `FinanceMedicalServicePayable : Read` | `MedicalServicePayableQuery` | `ApiResponse<PagedResult<MedicalServicePayableResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu utang beserta layanan penyusunnya | `FinanceMedicalServicePayable : Read` | — | `ApiResponse<MedicalServicePayableDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/unpaid-summary` | Ringkasan per penerima: berapa jasa yang belum dibayar dan sejak periode kapan | `FinanceMedicalServicePayable : Read` | `UnpaidSummaryQuery` | `ApiResponse<PagedResult<UnpaidSummaryResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/recognize` | Membentuk utang dari hasil jasa yang sudah disetujui Medical Fee | `FinanceMedicalServicePayable : Create` | `Idempotency-Key`, `RecognizeMedicalServicePayableRequest` | `ApiResponse<MedicalServicePayableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/adjustments` | Mengajukan koreksi atas utang jasa | `FinanceMedicalServicePayable : RequestAdjustment` | `Idempotency-Key`, `CreatePayableAdjustmentRequest` | `ApiResponse<PayableAdjustmentResponse>` | **Tidak dibangun (keputusan 18 Des 2026, K1):** permohonan lahir otomatis dari koreksi Medical Fee yang disetujui; tidak ada pembuatan manual |
| `GET` | `/adjustments` | Antrean penyesuaian utang jasa medis; `status`, `payableId`, `exceptionsOnly` (butuh penyelesaian kelebihan bayar); tiap baris memuat `exceptionCode` (`OVERPAYMENT_REVIEW`) dan tautan ke koreksi Medical Fee | `FinanceMedicalServicePayable : Read` | `MedicalServicePayableAdjustmentQuery` | `ApiResponse<PagedResult<MedicalServicePayableAdjustmentResponse>>` | Dibangun di source 18 Des 2026 (belum dibuild) |
| `POST` | `/adjustments/{adjustmentId:guid}/approve` | Menyetujui koreksi utang jasa. Maker-checker independen: penyetuju ≠ pengaju permohonan, ≠ pembuat dan ≠ penyetuju koreksi Medical Fee. 409 + `errors.code = OVERPAYMENT_REVIEW` bila pengurangan melebihi sisa utang | `FinanceMedicalServicePayable : ApproveAdjustment` | `DecidePayableAdjustmentRequest` (`expectedRowVersion`) | `ApiResponse<object>` (id, nomor, status, arah, nominal, rowVersion) | Dibangun di source 18 Des 2026 (belum dibuild) |
| `POST` | `/adjustments/{adjustmentId:guid}/reject` | Menolak penyesuaian dengan alasan (jalan keluar dari pengecualian kelebihan bayar) | `FinanceMedicalServicePayable : ApproveAdjustment` | `DecidePayableAdjustmentRequest` (`expectedRowVersion`, `rejectionReason`) | `ApiResponse<object>` | Dibangun di source 18 Des 2026 (belum dibuild) |

## A.2 Endpoint baru pada grup Payment

Base URL: `api/v1/corporate/finance-management/payments`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/{id:guid}/deductions` | Daftar potongan dan tambahan pada satu pembayaran | `FinancePayment : Read` | — | `ApiResponse<List<PaymentDeductionResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/deductions` | Menambah satu pos potongan atau tambahan | `FinancePayment : Update` | `CreatePaymentDeductionRequest` | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id:guid}/deductions/{deductionId:guid}` | Menghapus pos yang salah, selama pembayaran masih draf | `FinancePayment : Update` | — | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |

Ketiganya hanya tersedia selama pembayaran berstatus `DRAFT`. Setelah diajukan, potongan tidak
dapat diubah — koreksi memakai pembayaran baru.

## A.3 Perubahan bentuk response `PaymentDetailResponse`

Tiga field ditambahkan. Tidak ada field yang dihapus atau berganti arti.

| Field | Tipe | Keterangan |
|---|---|---|
| `deductionAmount` | `decimal` | Jumlah seluruh potongan |
| `additionAmount` | `decimal` | Jumlah seluruh tambahan |
| `netTransferAmount` | `decimal` | Uang yang benar-benar ditransfer |

Layar **MUST** menampilkan `netTransferAmount` sebagai angka yang ditransfer, dan
`totalAmount` sebagai jumlah utang yang dilunasi. Menampilkan salah satunya saja akan
menyesatkan: yang pertama tidak menjelaskan utang mana yang lunas, yang kedua tidak sama dengan
uang yang keluar.

---

# AMENDMENT REVISI 4

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-1.1` — status `locked` 25 September 2026 (disetujui Yasmin bersama `FIN-DES-037`..`044`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-045`..`055`, `FIN-DES-037`..`044` |
| Dampak kompatibilitas | **Nol konsumen rusak.** Seluruh endpoint di bawah baru; tidak ada endpoint `FIN-API-1.0` yang berubah bentuk atau dihapus |

## B.1 Corporate / Finance Management / Purchasing / Purchase Order

Base URL: `api/v1/corporate/finance-management/purchasing/purchase-orders`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar PO dengan penyaringan supplier, status, tanggal | `FinancePurchaseOrder : Read` | `PurchaseOrderQuery` | `ApiResponse<PagedResult<PurchaseOrderResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian PO beserta baris item dan riwayat approval | `FinancePurchaseOrder : Read` | — | `ApiResponse<PurchaseOrderDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Membuat PO baru berstatus `DRAFT` | `FinancePurchaseOrder : Create` | `Idempotency-Key`, `CreatePurchaseOrderRequest` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbaiki PO selama masih `DRAFT` | `FinancePurchaseOrder : Update` | `UpdatePurchaseOrderRequest` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/submit` | Mengajukan PO untuk approval; `ApprovalTier` dihitung backend | `FinancePurchaseOrder : Submit` | `Idempotency-Key` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | Menyetujui PO — ditolak `422` bila pengaju = penyetuju | `FinancePurchaseOrder : Approve` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | Menolak PO beserta alasan | `FinancePurchaseOrder : Approve` | `RejectRequest` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan PO yang belum ada GR | `FinancePurchaseOrder : Update` | `Idempotency-Key`, `CancelRequest` | `ApiResponse<PurchaseOrderResponse>` | **Rencana (belum tersedia)** |

## B.2 Corporate / Finance Management / Purchasing / Goods Receipt

Base URL: `api/v1/corporate/finance-management/purchasing/goods-receipts`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar Tanda Terima Barang, disaring per PO/supplier | `FinanceGoodsReceipt : Read` | `GoodsReceiptQuery` | `ApiResponse<PagedResult<GoodsReceiptResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu GR beserta baris item | `FinanceGoodsReceipt : Read` | — | `ApiResponse<GoodsReceiptDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mencatat penerimaan barang terhadap satu PO | `FinanceGoodsReceipt : Create` | `Idempotency-Key`, `CreateGoodsReceiptRequest` | `ApiResponse<GoodsReceiptResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan GR yang belum menjadi Tukar Faktur | `FinanceGoodsReceipt : Update` | `Idempotency-Key`, `CancelRequest` | `ApiResponse<GoodsReceiptResponse>` | **Rencana (belum tersedia)** |

## B.3 Corporate / Finance Management / Purchasing / Invoice Exchange

Base URL: `api/v1/corporate/finance-management/purchasing/invoice-exchanges`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar Tukar Faktur, disaring supplier/status | `FinanceInvoiceExchange : Read` | `InvoiceExchangeQuery` | `ApiResponse<PagedResult<InvoiceExchangeResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian satu Tukar Faktur | `FinanceInvoiceExchange : Read` | — | `ApiResponse<InvoiceExchangeDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mencatat Tukar Faktur; `EstimatedDueDate` dihitung backend dari TOP supplier | `FinanceInvoiceExchange : Create` | `Idempotency-Key`, `CreateInvoiceExchangeRequest` | `ApiResponse<InvoiceExchangeResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan Tukar Faktur yang belum menjadi Purchasing Invoice | `FinanceInvoiceExchange : Update` | `Idempotency-Key`, `CancelRequest` | `ApiResponse<InvoiceExchangeResponse>` | **Rencana (belum tersedia)** |

## B.4 Corporate / Finance Management / Purchasing / Purchasing Invoice

Base URL: `api/v1/corporate/finance-management/purchasing/purchasing-invoices`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar Purchasing Invoice, disaring supplier/status/jatuh tempo | `FinancePurchasingInvoice : Read` | `PurchasingInvoiceQuery` | `ApiResponse<PagedResult<PurchasingInvoiceResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian invoice beserta PPN, DP, potongan | `FinancePurchasingInvoice : Read` | — | `ApiResponse<PurchasingInvoiceDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Membuat Purchasing Invoice dari satu Tukar Faktur yang belum terpakai | `FinancePurchasingInvoice : Create` | `Idempotency-Key`, `CreatePurchasingInvoiceRequest` | `ApiResponse<PurchasingInvoiceResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id:guid}` | Memperbaiki invoice selama masih `DRAFT` | `FinancePurchasingInvoice : Update` | `UpdatePurchasingInvoiceRequest` | `ApiResponse<PurchasingInvoiceResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/submit` | Mengajukan invoice untuk approval | `FinancePurchasingInvoice : Submit` | `Idempotency-Key` | `ApiResponse<PurchasingInvoiceResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | Menyetujui invoice; membuat `FinSupplierPayable` dan menyiapkan (bukan mengirim) kejadian PPN Masukan | `FinancePurchasingInvoice : Approve` | `Idempotency-Key`, `ApproveRequest` | `ApiResponse<PurchasingInvoiceResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | Menolak invoice beserta alasan | `FinancePurchasingInvoice : Approve` | `RejectRequest` | `ApiResponse<PurchasingInvoiceResponse>` | **Rencana (belum tersedia)** |

## B.5 Corporate / Finance Management / Purchasing / Supplier Return

Base URL: `api/v1/corporate/finance-management/purchasing/supplier-returns`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar retur pembelian | `FinanceSupplierReturn : Read` | `SupplierReturnQuery` | `ApiResponse<PagedResult<SupplierReturnResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian retur beserta status Deposit Retur turunannya | `FinanceSupplierReturn : Read` | — | `ApiResponse<SupplierReturnDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mencatat retur atas satu Purchasing Invoice; menerbitkan `FinSupplierReturnDeposit` | `FinanceSupplierReturn : Create` | `Idempotency-Key`, `CreateSupplierReturnRequest` | `ApiResponse<SupplierReturnResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/deposits` | Daftar Deposit Retur beserta saldo tersedia, disaring per supplier | `FinanceSupplierReturn : Read` | `SupplierReturnDepositQuery` | `ApiResponse<PagedResult<SupplierReturnDepositResponse>>` | **Rencana (belum tersedia)** |
| ~~`POST`~~ | ~~`/deposits/{depositId:guid}/apply`~~ | **DICABUT oleh `FIN-API-1.2`** (AMENDMENT REVISI 5, `FIN-DES-045`) — deposit kini dipakai di dalam pembayaran lewat `POST /payments/{id}/return-deposits`, lihat C.1 | — | — | — | — |

## B.6 Corporate / Finance Management / Purchasing / Reports

Base URL: `api/v1/corporate/finance-management/purchasing/reports`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

Seluruh endpoint pada grup ini **read-only**, tidak melahirkan tabel baru (`FIN-DES-044`).

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| ~~`GET`~~ | ~~`/aging`~~ | **DICABUT 25 September 2026** (`FIN-DEC-059`, `/grill-me`) — menduplikasi `GET api/finance/payable/aging` yang sudah berjalan atas `FinSupplierPayable`, yang sejak `FIN-DEC-045` juga memuat utang dari Purchasing Invoice. Layar Purchasing/AP memakai endpoint existing itu | — | — | — | — |
| `GET` | `/summary` | Rekap Purchasing AP periodik | `FinancePurchasingReport : Read` | `PurchasingSummaryQuery` | `ApiResponse<PurchasingSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/invoice-exchanges` | Laporan Tukar Faktur beserta status keterkaitan ke Purchasing Invoice | `FinancePurchasingReport : Read` | `InvoiceExchangeReportQuery` | `ApiResponse<PagedResult<InvoiceExchangeReportResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/due-dates` | Laporan Purchasing Invoice mendekati/lewat jatuh tempo | `FinancePurchasingReport : Read` | `DueDateReportQuery` | `ApiResponse<PagedResult<DueDateReportResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/reconciliation` | Rekonsiliasi Tukar Faktur yang belum menghasilkan Purchasing Invoice | `FinancePurchasingReport : Read` | `ReconciliationQuery` | `ApiResponse<PagedResult<ReconciliationResponse>>` | **Rencana (belum tersedia)** |

## B.7 Corporate / Finance Management / Receivable Invoice Batch

Base URL: `api/v1/corporate/finance-management/receivable-invoice-batches`
Contract version: `FIN-API-1.1` — status `locked` 25 September 2026

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar batch, disaring penjamin/status | `FinanceReceivableInvoiceBatch : Read` | `ReceivableInvoiceBatchQuery` | `ApiResponse<PagedResult<ReceivableInvoiceBatchResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian batch beserta daftar `FinReceivable` anggota | `FinanceReceivableInvoiceBatch : Read` | — | `ApiResponse<ReceivableInvoiceBatchDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/eligible-receivables` | Daftar `FinReceivable` yang memenuhi syarat digabung untuk satu penjamin/periode | `FinanceReceivableInvoiceBatch : Read` | `EligibleReceivableQuery` | `ApiResponse<PagedResult<EligibleReceivableResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Membuat batch `DRAFT` dari daftar `FinReceivable` terpilih | `FinanceReceivableInvoiceBatch : Create` | `Idempotency-Key`, `CreateReceivableInvoiceBatchRequest` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/issue` | Menerbitkan batch, mengunci daftar anggotanya | `FinanceReceivableInvoiceBatch : Issue` | `Idempotency-Key` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/document` | Dokumen tagihan gabungan, memuat rincian per invoice dari Billing | `FinanceReceivableInvoiceBatch : Read` | — | `ApiResponse<ReceivableInvoiceBatchDocumentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/cancel` | Membatalkan batch `DRAFT` yang belum diterbitkan | `FinanceReceivableInvoiceBatch : Update` | `Idempotency-Key`, `CancelRequest` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |

## B.8 Endpoint baru pada grup Receipt

Base URL: `api/v1/corporate/finance-management/receipts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/{id:guid}/deductions` | Daftar potongan sisi penerimaan (PPh 23, biaya admin bank) pada satu penerimaan | `FinanceReceipt : Read` | — | `ApiResponse<List<ReceiptDeductionResponse>>` | **Rencana (belum tersedia)** |
| ~~`POST`~~ | ~~`/{id:guid}/deductions`~~ | **DICABUT oleh `FIN-API-1.2`** (AMENDMENT REVISI 5, `FIN-DES-048`) — potongan kini dicatat di dalam `POST /receipts/{id}/allocations`, lihat C.2 | — | — | — | — |

~~Endpoint `POST .../deductions` memakai hak akses yang sama dengan alokasi.~~ Pencabutannya
dijelaskan di C.2: setelah uang penerimaan habis teralokasi, endpoint terpisah itu akan ditolak
`FIN-VAL-120`, sehingga tidak pernah dapat dipakai pada kasus PPh 23 biasa.

## B.9 Gerbang PPN Masukan Pembelian

Endpoint `POST /purchasing/purchasing-invoices/{id}/approve` **MUST** menulis baris outbox
`PPN-MASUKAN-PEMBELIAN` berstatus `PENDING`, tetapi worker pengiriman kejadian ini **MUST NOT**
diaktifkan sampai Accounting meratifikasi kode tersebut (`FIN-OQ-020`, `FIN-DEC-046`,
`evidence/06`). Ini bukan endpoint terpisah — gerbangnya ada di level worker, bukan di level API,
sama seperti pola kode lain yang pernah menunggu ratifikasi (`FIN-DES-029`).


---

# AMENDMENT REVISI 5

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-1.2` — status `locked` 26 September 2026 (disetujui Yasmin bersama `FIN-DES-045`..`050`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-057`, `058`, `059`, `061`, `062`; `FIN-DES-045`..`050` |
| Dampak kompatibilitas | **Nol konsumen rusak.** Dua endpoint `FIN-API-1.1` yang dicabut (`/supplier-returns/deposits/{id}/apply`, `POST /receipts/{id}/deductions`) dan satu dari revisi yang sama (`/purchasing/reports/aging`, `FIN-DEC-059`) belum pernah punya kode. Dua endpoint yang sudah **berjalan** berubah bentuk secara aditif: `PaymentDetailResponse` bertambah field, `AllocateReceiptRequest` bertambah field opsional |

## C.1 Endpoint baru pada grup Payment — Deposit Retur sebagai sumber dana

Base URL: `api/v1/corporate/finance-management/payments`
Contract version: `FIN-API-1.2` — status `locked` 26 September 2026 (disetujui Yasmin bersama `FIN-DES-045`..`050`)

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/{id:guid}/return-deposits` | Daftar Deposit Retur yang dipakai pembayaran ini, termasuk yang sudah dilepas | `FinancePayment : Read` | — | `ApiResponse<List<PaymentReturnDepositResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/return-deposits` | Mencadangkan sebagian/seluruh saldo satu Deposit Retur sebagai sumber dana pembayaran | `FinancePayment : Update` | `Idempotency-Key`, `AddPaymentReturnDepositRequest` | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |
| `DELETE` | `/{id:guid}/return-deposits/{usageId:guid}` | Melepas satu baris pemakaian; saldo deposit kembali. Baris tidak dihapus, statusnya `RELEASED` | `FinancePayment : Update` | `ExpectedRowVersion` (query) | `ApiResponse<PaymentDetailResponse>` | **Rencana (belum tersedia)** |

Ketiganya hanya tersedia selama pembayaran `DRAFT` — sama seperti endpoint potongan (A.2).

**Kode status yang perlu diketahui konsumen:**

| Kode | Kapan |
|---|---|
| `400` | `UsedAmount` ≤ 0 |
| `404` | Pembayaran atau deposit tidak ditemukan |
| `409` | `ExpectedRowVersion` basi, atau deposit yang sama sudah aktif di pembayaran ini |
| `422` | Pembayaran bukan `DRAFT`; pembayaran bukan `SUPPLIER`; deposit milik supplier lain; saldo deposit kurang; `NetTransferAmount` akan menjadi negatif |

**Contoh request `POST /payments/{id}/return-deposits`**

```json
{
  "supplierReturnDepositId": "3f1c9a2e-0000-4000-8000-000000000001",
  "usedAmount": 2500000.00,
  "expectedRowVersion": "9b2e7c10-0000-4000-8000-000000000002"
}
```

**Contoh response (dipotong)**

```json
{
  "success": true,
  "data": {
    "paymentNumber": "PAY-2026-09-00088",
    "totalAmount": 10000000.00,
    "deductionAmount": 0.00,
    "additionAmount": 0.00,
    "depositAppliedAmount": 2500000.00,
    "netTransferAmount": 7500000.00,
    "returnDeposits": [
      { "returnNumber": "RTR-2026-08-00012", "usedAmount": 2500000.00, "status": "RESERVED" }
    ]
  }
}
```

## C.2 Perubahan bentuk pada endpoint yang SUDAH BERJALAN

**`PaymentDetailResponse`** — dua field ditambahkan, tidak ada yang dihapus atau berganti arti:

| Field | Tipe | Keterangan |
|---|---|---|
| `depositAppliedAmount` | `decimal` | Bagian utang yang dilunasi dari Deposit Retur |
| `returnDeposits` | `PaymentReturnDepositResponse[]` | Baris pemakaian beserta statusnya |

`netTransferAmount` **tetap** "uang yang benar-benar ditransfer"; rumusnya bertambah satu
pengurang. Layar yang sudah menampilkannya tidak perlu berubah.

**`POST /receipts/{id}/allocations`** — setiap baris `AllocateReceiptRequest` boleh membawa
`deductions[]` (opsional; tanpa field ini perilakunya persis seperti hari ini):

| Field per potongan | Tipe | Wajib | Keterangan |
|---|---|:---:|---|
| `deductionType` | `string` | Ya | `PPH23`, `BANK_ADMIN_FEE`, `OTHER` |
| `amount` | `decimal` | Ya | > 0 |
| `reason` | `string?` | Bila `OTHER` | Maks 500 |
| `referenceNumber` | `string?` | Tidak | Nomor bukti potong / bukti bank |

Potongan hanya boleh pada baris ber-`targetType = RECEIVABLE`. Uang baris + jumlah potongannya
MUST ≤ sisa piutang.

**Contoh request**

```json
{
  "expectedRowVersion": "b0a1c2d3-0000-4000-8000-000000000003",
  "lines": [
    {
      "targetType": "RECEIVABLE",
      "receivableId": "c4d5e6f7-0000-4000-8000-000000000004",
      "amount": 9745000.00,
      "deductions": [
        { "deductionType": "PPH23", "amount": 230000.00, "referenceNumber": "BP-23-0091" },
        { "deductionType": "BANK_ADMIN_FEE", "amount": 25000.00 }
      ]
    }
  ]
}
```

Hasil: piutang Rp 10.000.000 menjadi `SETTLED`; `UnallocatedAmount` penerimaan Rp 0.

## C.3 Endpoint yang dicabut

| Endpoint | Dicabut oleh | Pengganti |
|---|---|---|
| `POST /purchasing/supplier-returns/deposits/{depositId}/apply` | `FIN-DES-045` | `POST /payments/{id}/return-deposits` |
| `POST /receipts/{id}/deductions` | `FIN-DES-048` | Field `deductions[]` pada `POST /receipts/{id}/allocations` |
| `GET /purchasing/reports/aging` | `FIN-DEC-059` | `GET api/finance/payable/aging` yang sudah berjalan |

`GET /purchasing/supplier-returns/deposits` dan `GET /receipts/{id}/deductions` **tetap** — keduanya
baca saja.

# AMENDMENT REVISI 13 — Pelacakan klaim penjamin dan dua permukaan baca baru

`last_changed_in`: `FIN-API-1.3` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-094`..`FIN-DEC-098`; dirancang `FIN-DES-070`..`FIN-DES-073`.
Dampak kompatibilitas: **aditif murni.** Nol endpoint berubah bentuk, nol endpoint dicabut.

## D.1 Corporate / Finance Management / Receivable Invoice Batch — tiga aksi klaim

Base URL: `api/v1/corporate/finance-management/receivable-invoice-batches`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id}/claim/verify` | Menandai berkas klaim sudah diterima dan dinyatakan lengkap oleh penjamin | `FinanceReceivableInvoiceBatch : Update` | `ClaimVerifyRequest` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/claim/approve` | Mencatat nominal yang disetujui penjamin | `FinanceReceivableInvoiceBatch : Update` | `ClaimApproveRequest` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/claim/close` | Menutup klaim; tidak ada tindak lanjut lagi | `FinanceReceivableInvoiceBatch : Update` | `ClaimCloseRequest` | `ApiResponse<ReceivableInvoiceBatchResponse>` | **Rencana (belum tersedia)** |

Ketiganya memakai bentuk `POST /{id}/<aksi>` sesuai `transaction-endpoint-standard`, bukan
`PATCH /{id}/status` generik. Daftar dan rincian klaim **tidak** mendapat endpoint sendiri —
layar Manajemen Klaim memakai `GET /receivable-invoice-batches` dan `GET /{id}` yang sudah ada,
yang responsnya bertambah field klaim (lihat `D.3`).

### Request

| DTO | Jenis | Field |
|---|---|---|
| `ClaimVerifyRequest` | Status | `ExpectedRowVersion` (`Guid`, wajib); `PayerClaimReference` (`string(100)`, opsional); `ClaimNote` (`string(500)`, opsional) |
| `ClaimApproveRequest` | Status | `ExpectedRowVersion` (`Guid`, wajib); `ApprovedAmount` (`decimal(18,2)`, **wajib**); `PayerClaimReference` (`string(100)`, opsional); `ClaimNote` (`string(500)`, **wajib bila** `ApprovedAmount` lebih kecil dari `TotalAmount`) |
| `ClaimCloseRequest` | Status | `ExpectedRowVersion` (`Guid`, wajib); `ClaimNote` (`string(500)`, opsional) |

`ExpectedRowVersion` mengikuti pola `ReceivableInvoiceBatchRowVersionRequest` yang sudah dipakai
`issue` dan `cancel` — bukan mekanisme baru.

### Kode status dan artinya bagi pengguna

| Kode | Arti |
|---|---|
| `200` | Perubahan status klaim tersimpan |
| `400` | Isian tidak lengkap atau tidak masuk akal, misalnya nominal disetujui bernilai minus |
| `403` | Pengguna tidak punya hak mengelola batch tagihan |
| `404` | Batch tidak ditemukan |
| `409` | Batch sudah diubah pengguna lain sejak layar dibuka; layar perlu dimuat ulang |
| `422` | Perpindahan status tidak sah menurut `state-transition-matrix.md` `D.1`, atau nominal disetujui melebihi total tagihan |

## D.2 Dua permukaan baca baru

| Grup `[Tags(...)]` | Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|---|
| `Corporate / Finance Management / Receivable` | `GET` | `/receivables/write-offs` | Daftar penghapusan piutang lintas piutang, untuk layar "Pemutihan Piutang" | `FinanceReceivable : Read` | `ReceivableWriteOffQuery` | `ApiResponse<PagedResult<ReceivableWriteOffRowResponse>>` | **Rencana (belum tersedia)** |
| `Corporate / Finance Management / Receipt` | `GET` | `/receipts/reversed-allocations` | Daftar baris alokasi penerimaan yang dibalik, untuk layar "Receiveable AR Canceled" | `FinanceReceipt : Read` | `ReversedAllocationQuery` | `ApiResponse<PagedResult<ReversedAllocationRowResponse>>` | **Rencana (belum tersedia)** |

Base URL keduanya mengikuti grup masing-masing:
`api/v1/corporate/finance-management/receivables` dan
`api/v1/corporate/finance-management/receipts`.

| DTO | Jenis | Field |
|---|---|---|
| `ReceivableWriteOffQuery` | PagedQuery | `StartDate`, `EndDate` (`DateOnly?`); `Status` (`string?` — mengikuti status write-off yang sudah ada); `DebtorReferenceId` (`Guid?`); `PageNumber`, `PageSize`, `SortBy`, `SortDirection` |
| `ReceivableWriteOffRowResponse` | Response | `Id`, `ReceivableId`, `ReceivableNumber`, `DebtorReferenceId`, `Amount`, `Reason`, `Status`, `RequestedAt`, `DecidedAt` |
| `ReversedAllocationQuery` | PagedQuery | `StartDate`, `EndDate` (`DateTimeOffset?` — disesuaikan `BE-FIN-054` mengikuti tipe `ReceiptRegisterQuery` yang sudah ada pada file DTO yang sama, bukan `DateOnly?`); `ReceiptId` (`Guid?`); `PageNumber`, `PageSize`. **Tanpa `SortBy`/`SortDirection`** — urutan tetap `AllocatedAt` menurun, mengikuti pola `ReceiptRegisterQuery` |
| `ReversedAllocationRowResponse` | Response | `AllocationId`, `ReceiptId`, `ReceiptNumber`, `ReceivableId`, `ReceivableNumber`, `Amount`, `ReversalOfAllocationId`, `ReversedAt`. **`ReversalReason` DICABUT** (`BE-FIN-054`) — `FinReceiptAllocation` tidak punya kolom alasan sama sekali, dan `ReverseAllocationAsync` tidak menerima parameter alasan. Bukan dikarang; dicatat sebagai delta kontrak-vs-source |

Keduanya **membaca saja**. Pembuatan write-off tetap lewat `POST /receivables/{id}/write-offs`
beserta maker-checker-nya, dan pembalikan alokasi tetap lewat
`POST /receipts/{id}/allocations/{allocationId}/reverse` — keduanya sudah berjalan dan **tidak**
berubah.

## D.3 Response yang bertambah field — `ReceivableInvoiceBatchResponse`

Aditif murni; konsumen lama yang mengabaikan field baru tetap berjalan.

| Field baru | Tipe | Arti |
|---|---|---|
| `ClaimStatus` | `string?` | Kosong, `SUBMITTED`, `PAYER_VERIFIED`, `APPROVED`, atau `CLOSED` |
| `ApprovedAmount` | `decimal?` | Nominal yang disetujui penjamin; kosong selama belum `APPROVED` |
| `ClaimVarianceAmount` | `decimal?` | **Dihitung, tidak disimpan**: `TotalAmount` dikurangi `ApprovedAmount`. Kosong selama belum `APPROVED` |
| `PayerClaimReference` | `string?` | Nomor rujukan klaim milik penjamin |
| `ClaimNote` | `string?` | Keterangan terakhir yang dicatat petugas |
| `PayerVerifiedAt`, `ClaimApprovedAt`, `ClaimClosedAt` | `DateTimeOffset?` | Tanda waktu tiap tahap |

`ClaimVarianceAmount` **MUST** dihitung di backend dan **MUST NOT** dihitung ulang di layar,
mengikuti aturan "nol perhitungan uang di klien" yang berlaku di seluruh blueprint ini.

## E.1 Corporate / Finance Management / Non Patient Receivable

`last_changed_in`: `FIN-API-1.4` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-099`..`FIN-DEC-104`; dirancang `FIN-DES-074`..`FIN-DES-077`.
Dampak kompatibilitas: **aditif murni** — grup endpoint baru, nol endpoint lama disentuh.

Base URL: `api/v1/corporate/finance-management/non-patient-receivables`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar tagihan sewa, bersaring kategori, status, periode, jatuh tempo | `FinanceNonPatientReceivable : Read` | `NonPatientReceivableQuery` | `ApiResponse<PagedResult<NonPatientReceivableResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Rincian satu tagihan beserta riwayat pelunasannya | `FinanceNonPatientReceivable : Read` | — | `ApiResponse<NonPatientReceivableDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/aging` | Umur piutang sewa per kelompok, bersaring kategori | `FinanceNonPatientReceivable : Read` | `NonPatientReceivableAgingQuery` | `ApiResponse<List<ReceivableAgingBucketResult>>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Ringkasan nominal per status | `FinanceNonPatientReceivable : Read` | `NonPatientReceivableSummaryQuery` | `ApiResponse<NonPatientReceivableSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/filters/metadata` | Isi pilihan saringan (kategori, status) | `FinanceNonPatientReceivable : Read` | — | `ApiResponse<NonPatientReceivableFilterMetadataResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/` | Mencatat tagihan sewa baru untuk satu periode | `FinanceNonPatientReceivable : Create` | `CreateNonPatientReceivableRequest` | `ApiResponse<NonPatientReceivableResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Mengoreksi tagihan yang belum menerima pembayaran sama sekali | `FinanceNonPatientReceivable : Update` | `UpdateNonPatientReceivableRequest` | `ApiResponse<NonPatientReceivableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/settlements` | Mencatat pembayaran yang diterima dari penyewa | `FinanceNonPatientReceivable : Update` | `CreateNonPatientReceivableSettlementRequest` | `ApiResponse<NonPatientReceivableDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/write-off` | Menghapus piutang sewa yang tidak tertagih | `FinanceNonPatientReceivable : Update` | `WriteOffNonPatientReceivableRequest` | `ApiResponse<NonPatientReceivableResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/cancel` | Membatalkan tagihan yang salah dicatat | `FinanceNonPatientReceivable : Update` | `CancelNonPatientReceivableRequest` | `ApiResponse<NonPatientReceivableResponse>` | **Rencana (belum tersedia)** |

Mengikuti `transaction-endpoint-standard`: **nol** `DELETE /{id}` (pembatalan memakai aksi `cancel`),
**nol** `PATCH /{id}/status` generik, dan **nol** `GET /options` (kapabilitas ini bukan master data
yang dirujuk entity lain).

### Request dan response

| DTO | Jenis | Field |
|---|---|---|
| `NonPatientReceivableQuery` | PagedQuery | `Category` (`string?` — `PARKING`/`TENANT`); `Status` (`string?`); `PeriodStart`, `PeriodEnd`, `DueDateFrom`, `DueDateTo` (`DateOnly?`); `Search` (`string?` — nama penyewa atau objek sewa); `PageNumber`, `PageSize`, `SortBy`, `SortDirection` |
| `NonPatientReceivableAgingQuery` | PagedQuery | `AsOfDate` (`DateOnly?`); `Category` (`string?`) |
| `CreateNonPatientReceivableRequest` | Create | `Category` (**wajib**); `CounterpartyName` (`string(200)`, **wajib**); `RentedObject` (`string(200)`, **wajib**); `PeriodStart`, `PeriodEnd` (**wajib**); `DueDate` (**wajib**); `BilledAmount` (`decimal`, **wajib**); `LateFeeAmount` (`decimal`, opsional, bawaan nol); `Note` (`string(500)`, opsional) |
| `UpdateNonPatientReceivableRequest` | Update | Sama dengan Create, ditambah `ExpectedRowVersion` (**wajib**) |
| `CreateNonPatientReceivableSettlementRequest` | Create | `ExpectedRowVersion` (**wajib**); `SettlementDate` (**wajib**); `Amount` (`decimal`, **wajib**, boleh negatif untuk membatalkan pelunasan sebelumnya); `PaymentMethod` (`string(50)`, **wajib**); `ReferenceNumber` (`string(100)`, opsional); `Note` (`string(500)`, opsional) |
| `WriteOffNonPatientReceivableRequest` | Status | `ExpectedRowVersion` (**wajib**); `Reason` (`string(500)`, **wajib**) |
| `CancelNonPatientReceivableRequest` | Status | `ExpectedRowVersion` (**wajib**); `Reason` (`string(500)`, **wajib**) |
| `NonPatientReceivableResponse` | Response | `Id`, `ReceivableNumber`, `Category`, `CounterpartyName`, `RentedObject`, `PeriodStart`, `PeriodEnd`, `DueDate`, `BilledAmount`, `LateFeeAmount`, `TotalBilledAmount`, `SettledAmount`, `OutstandingAmount`, `DaysPastDue`, `Status`, `Note`, `RowVersion` |
| `NonPatientReceivableDetailResponse` | Response | Seluruh field di atas, ditambah `Settlements` (daftar `SettlementRowResponse`) |
| `SettlementRowResponse` | Response | `Id`, `SettlementDate`, `Amount`, `PaymentMethod`, `ReferenceNumber`, `Note` |

`TotalBilledAmount`, `SettledAmount`, `OutstandingAmount`, dan `DaysPastDue` **MUST** dihitung
backend dan **MUST NOT** dihitung ulang di layar.

### Kode status dan artinya bagi pengguna

| Kode | Arti |
|---|---|
| `200` | Permintaan berhasil |
| `201` | Tagihan sewa baru tersimpan |
| `400` | Isian tidak lengkap atau tidak masuk akal, misalnya nominal tagihan bernilai minus |
| `403` | Pengguna tidak punya hak mengelola piutang sewa |
| `404` | Tagihan tidak ditemukan |
| `409` | Tagihan sudah diubah pengguna lain sejak layar dibuka; layar perlu dimuat ulang |
| `422` | Langkah tidak sah menurut `state-transition-matrix.md` bagian `E`, misalnya mengoreksi tagihan yang sudah menerima pembayaran |

### Yang **tidak** dilakukan endpoint ini

| Yang mungkin disangka | Kenyataannya |
|---|---|
| Pelunasan tercatat sebagai kas masuk di kas harian atau setoran bank | **Tidak.** Kedua layar itu membaca `FinReceipt`, yang tidak dilewati jalur ini. Ini **keputusan**: sewa dikelola terpisah dari kas — `FIN-DES-075`, `FIN-DEC-109` |
| Pencatatan tagihan menerbitkan kejadian akuntansi | **Tidak.** Nol kode kejadian terbit dari kapabilitas ini pada rilis pertama, menunggu ratifikasi Accounting — `FIN-OQ-044(b)`, `FIN-DEC-110` |
| Piutang sewa ikut terhitung pada umur piutang pasien | **Tidak.** `GET /receivables/aging` dan `GET /non-patient-receivables/aging` adalah dua laporan terpisah dengan definisi kelompok umur yang sama |

---

# Bagian F — Revisi 14: jalur pengiriman, buku mutasi, dan cutover

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-1.5` — status **`draft`** |
| Naik dari | `FIN-API-1.4` (`approved` 1 Oktober 2026) |
| `input_revision` | `00-interview-decisions.md` closure pass 1 Oktober 2026 (`FIN-DEC-111`..`137`) |
| Owner | Yasmin (Product/Domain Finance) |
| `approved_by`, `approved_at` | — belum |
| Traceability | `FIN-DES-078`..`FIN-DES-091` |
| Dampak kompatibilitas | **ADA PERUBAHAN MEMUTUS** pada dua endpoint yang sudah berjalan — bagian `F.8` |

Seluruh endpoint baru berlabel **`Rencana (belum tersedia)`**.

## F.1 Corporate / Finance Management / Subledger Setup

Base URL: `api/v1/corporate/finance-management/subledger-setup`
`[Tags("Corporate / Finance Management / Subledger Setup")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/control-accounts` | Daftar pemetaan kelompok dan segmen ke kode akun control | `FinanceSubledgerSetup : Read` | `ControlAccountMapPagedQuery` | `ApiResponse<PagedResult<ControlAccountMapResponse>>` | **Tersedia** (`BE-FIN-065`) |
| `GET` | `/control-accounts/coverage` | Memeriksa kelengkapan cakupan sebelum snapshot; mengembalikan kelompok dan segmen yang belum terpetakan | `FinanceSubledgerSetup : Read` | — | `ApiResponse<ControlAccountCoverageResponse>` | **Tersedia** (`BE-FIN-065`) |
| `POST` | `/control-accounts` | Menambah satu pemetaan | `FinanceSubledgerSetup : Create` | `CreateControlAccountMapRequest` | `ApiResponse<ControlAccountMapResponse>` | **Tersedia** (`BE-FIN-065`) |
| `PUT` | `/control-accounts/{id:guid}` | Mengoreksi pemetaan yang belum dipakai snapshot | `FinanceSubledgerSetup : Update` | `UpdateControlAccountMapRequest` | `ApiResponse<ControlAccountMapResponse>` | **Tersedia** (`BE-FIN-065`) |
| `POST` | `/control-accounts/{id:guid}/deactivate` | Menonaktifkan pemetaan; barisnya disimpan sebagai riwayat | `FinanceSubledgerSetup : Update` | `DeactivateControlAccountMapRequest` | `ApiResponse<ControlAccountMapResponse>` | **Tersedia** (`BE-FIN-065`) |
| `GET` | `/opening-balances` | Daftar saldo awal per kelompok | `FinanceSubledgerSetup : Read` | — | `ApiResponse<List<OpeningBalanceResponse>>` | **Tersedia** (`BE-FIN-066`) |
| `POST` | `/opening-balances` | Mencatat saldo awal satu kelompok, status `DRAFT` | `FinanceSubledgerSetup : Create` | `CreateOpeningBalanceRequest` | `ApiResponse<OpeningBalanceResponse>` | **Tersedia** (`BE-FIN-066`) |
| `PUT` | `/opening-balances/{id:guid}` | Mengoreksi saldo awal yang masih `DRAFT` | `FinanceSubledgerSetup : Update` | `UpdateOpeningBalanceRequest` | `ApiResponse<OpeningBalanceResponse>` | **Tersedia** (`BE-FIN-066`) |
| `POST` | `/opening-balances/{id:guid}/approve` | Menyetujui saldo awal | `FinanceSubledgerSetup : Approve` | `ApproveOpeningBalanceRequest` | `ApiResponse<OpeningBalanceResponse>` | **Tersedia** (`BE-FIN-066`) |
| `POST` | `/opening-balances/{id:guid}/lock` | Mengunci; sesudahnya nilainya tidak dapat diubah | `FinanceSubledgerSetup : Approve` | `LockOpeningBalanceRequest` | `ApiResponse<OpeningBalanceResponse>` | **Tersedia** (`BE-FIN-066`) |

Kode status beserta artinya bagi pengguna:

| Kode | Artinya bagi pengguna |
|---|---|
| `200` | Berhasil |
| `201` | Pemetaan atau saldo awal berhasil dicatat |
| `400` | Isian tidak lengkap atau tidak sah, misalnya segmen yang tidak dikenal untuk kelompok itu |
| `403` | Hak akses tidak mencukupi |
| `404` | Baris tidak ditemukan |
| `409` | Bertabrakan dengan keadaan sekarang, misalnya kelompok itu sudah punya baris aktif, atau saldo awal sudah `LOCKED` |
| `422` | Nilai melanggar aturan bisnis, misalnya saldo awal kelompok piutang diisi selain nol |

### Bentuk body saldo awal (`BE-FIN-066`, diperbarui 3 Oktober 2026)

| Body | Ruas |
|---|---|
| `CreateOpeningBalanceRequest` | `BalanceGroup` (`string(30)`, **wajib**); `Amount` (`decimal`); `CutoverDate` (`date`); `Reason` (`string(500)`, **wajib**); `AccountingReferenceDocument` (`string(200)`, **wajib**) |
| `UpdateOpeningBalanceRequest` | `Amount`; `CutoverDate`; `Reason` (**wajib**); `AccountingReferenceDocument` (**wajib**); `RowVersion` (`Guid`) |
| `ApproveOpeningBalanceRequest` | `RowVersion` (`Guid`) **saja** |
| `LockOpeningBalanceRequest` | `RowVersion` (`Guid`) **saja** |
| `OpeningBalanceResponse` | `Id`; `BalanceGroup`; `Amount`; `CutoverDate`; `Status`; `Reason`; `AccountingReferenceDocument`; `ApprovedBy` (`Guid?`); `ApprovedByName` (`string?` — nama tampilan penyetuju, `null` bila belum disetujui atau penggunanya tidak lagi ditemukan); `ApprovedAt`; `LockedAt`; `RowVersion`; `CreateDateTime`; `UpdateDateTime` |

Ruas `Notes` **dihapus** dari `ApproveOpeningBalanceRequest` dan `LockOpeningBalanceRequest`: ruas itu pernah diterima
tetapi tidak disimpan oleh entitas, sehingga menjanjikan sesuatu yang hilang. Klien lama yang masih mengirim `Notes`
tidak ditolak — ruas yang tidak dikenal diabaikan.

## F.2 Corporate / Finance Management / Opening Item Batch

Base URL: `api/v1/corporate/finance-management/opening-item-batches`
`[Tags("Corporate / Finance Management / Opening Item Batch")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar batch migrasi, bersaring jenis dan status | `FinanceOpeningItemBatch : Read` | `OpeningItemBatchPagedQuery` | `ApiResponse<PagedResult<OpeningItemBatchResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Rincian batch beserta hasil validasi per baris | `FinanceOpeningItemBatch : Read` | — | `ApiResponse<OpeningItemBatchDetailResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/template` | Mengunduh templat sesuai jenis item **dan format** | `FinanceOpeningItemBatch : Read` | `?itemKind=&format=` | Berkas | **Rencana (belum tersedia)** |
| `POST` | `/` | Mengunggah berkas **CSV atau XLSX**; membuat batch `DRAFT` | `FinanceOpeningItemBatch : Create` | `multipart/form-data` | `ApiResponse<OpeningItemBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/validate` | Menjalankan validasi per baris; batch menjadi `VALIDATED` bila nol galat | `FinanceOpeningItemBatch : Update` | — | `ApiResponse<OpeningItemBatchDetailResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/declare-accounting-opening` | Menyatakan total saldo awal Accounting beserta rujukan dokumennya | `FinanceOpeningItemBatch : Update` | `DeclareAccountingOpeningRequest` | `ApiResponse<OpeningItemBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/approve` | Membuat item piutang atau utang beserta mutasi pembukanya, lalu mengunci batch | `FinanceOpeningItemBatch : Approve` | `ApproveOpeningItemBatchRequest` | `ApiResponse<OpeningItemBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reject` | Menolak batch beserta alasannya | `FinanceOpeningItemBatch : Update` | `RejectOpeningItemBatchRequest` | `ApiResponse<OpeningItemBatchResponse>` | **Rencana (belum tersedia)** |

| Kode | Artinya bagi pengguna |
|---|---|
| `400` | Berkas tidak dapat dibaca, kolom templat tidak lengkap, atau `format`/`itemKind` di luar nilai yang sah |
| `409` | Batch sudah `APPROVED`, `LOCKED`, atau `REJECTED` sehingga tindakan itu tidak berlaku lagi |
| `422` | Total sisa item tidak sama dengan saldo awal Accounting yang dinyatakan, atau masih ada baris bergalat |

### Dua format pada satu endpoint (revisi 15, `FIN-DEC-140`, `FIN-DES-093`)

| Hal | Ketentuan |
|---|---|
| Nilai `format` pada `GET /template` | `CSV` atau `XLSX`. **Wajib**, sama wajibnya dengan `itemKind`. Nilai lain ditolak `400` |
| Jumlah berkas templat | **Empat**: dua jenis item kali dua format. Kolom pada pasangan CSV/XLSX jenis yang sama **MUST** identik |
| Penentuan format saat unggah | Dari **tipe media dan ekstensi berkas**, bukan dari ruas yang diisi pengguna |
| Format di luar CSV/XLSX saat unggah | Ditolak `400` beserta keterangan format yang diterima |
| Paritas hasil urai | Berkas CSV dan XLSX yang isinya sama **MUST** menghasilkan baris terurai yang identik — kriteria penerimaan tersendiri, bukan harapan |
| Format angka dan tanggal CSV | Dikunci templat. Baris yang tidak sesuai ditolak **beserta nomor barisnya**, **MUST NOT** ditebak |
| `SourceFormat` pada response | `OpeningItemBatchResponse` membawa `sourceFormat` (`CSV`/`XLSX`) supaya layar dapat menampilkan asal berkas tanpa menerka dari nama berkas |

## F.3 Corporate / Finance Management / Transaction Proof

Base URL: `api/v1/corporate/finance-management/transaction-proofs`
`[Tags("Corporate / Finance Management / Transaction Proof")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/` | Mengunggah bukti pembayaran; mengembalikan `ProofId` untuk dipakai pada pembayaran | `FinanceTransactionProof : Create` | `multipart/form-data` | `ApiResponse<TransactionProofResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}` | Mengunduh berkas bukti | `FinanceTransactionProof : Read` | — | Berkas | **Rencana (belum tersedia)** |
| `GET` | `/{id:guid}/metadata` | Keterangan berkas tanpa mengunduh isinya | `FinanceTransactionProof : Read` | — | `ApiResponse<TransactionProofResponse>` | **Rencana (belum tersedia)** |

| Kode | Artinya bagi pengguna |
|---|---|
| `400` | Berkas kosong, nama lebih dari 255 karakter, tanpa ekstensi, ekstensi tidak diterima, tipe media tidak cocok dengan ekstensinya, atau jalur simpan keluar akar penyimpanan |
| `403` | Hak akses tidak mencukupi |
| `404` | Bukti tidak ditemukan |
| `409` | Bukti sudah terpakai pada pembayaran lain |
| `413` | Ukuran berkas melewati batas konfigurasi |
| `503` | **Batas ukuran belum dikonfigurasi** — sistem belum siap menerima berkas apa pun. Pesannya **MUST** menyebut konfigurasi yang belum lengkap, bukan menyalahkan berkas pengguna (`FIN-OQ-082`) |

### Aturan berkas bukti (revisi 15, `FIN-DEC-139`, `FIN-DES-092`)

| Hal | Ketentuan |
|---|---|
| Jenis yang diterima | `.pdf`, `.jpg`, `.jpeg`, `.png` beserta tipe medianya `application/pdf`, `image/jpeg`, `image/png`. Daftarnya dari `FinanceManagement:TransactionProof:AllowedExtensions` |
| Tipe media | **Diperiksa**, bukan hanya ekstensinya. Ekstensi lolos tetapi tipe media tidak cocok → `400` |
| Batas ukuran | Dari `FinanceManagement:TransactionProof:MaxFileSizeBytes`. **Tanpa nilai itu, unggah ditolak `503`** — bukan dianggap tak terbatas |
| Lama simpan | Sistem **tidak pernah** menghapus bukti otomatis. Retensinya mengikuti kebijakan dokumen keuangan rumah sakit, di luar modul ini |
| Penggantian | **Tidak dapat diganti** sesudah baris mutasi tertulis. Karena itu grup ini **nol** endpoint `PUT` dan `DELETE` — bukan endpoint yang ada lalu menolak. Koreksi = **balik pembayarannya, lalu catat ulang** beserta bukti baru |
| Bukti menggantung | Bukti yang terunggah tetapi pembayarannya gagal **dibiarkan** dan tetap sah dipakai percobaan berikutnya. Yang dilarang hanya memakai bukti yang **sudah** terpakai satu mutasi (`409`) |
| Penghapusan | Hanya penandaan `IsDelete`. Berkas fisiknya **tidak** ikut dihapus |
| Akses | Siapa pun pemegang `FinanceTransactionProof : Read`, **tanpa** pembatasan per pemilik transaksi pada rilis pertama — batas yang diterima sadar, dicatat `permission-audit-matrix.md` `H.3` |
| Privasi | Isi berkas dapat memuat data pihak ketiga. Jalur unduh dijaga hak akses, dan isi berkas **MUST NOT** dicatat logger |

## F.4 Corporate / Finance Management / Master Data / Direct Payment Threshold

Base URL: `api/v1/corporate/finance-management/master-data/direct-payment-threshold`
`[Tags("Corporate / Finance Management / Master Data / Direct Payment Threshold")]`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Ambang aktif beserta alasan perubahan terakhir | `MstDirectPaymentThreshold : Read` | — | `ApiResponse<DirectPaymentThresholdResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/` | Mengubah ambang; alasan **wajib** | `MstDirectPaymentThreshold : Update` | `UpdateDirectPaymentThresholdRequest` | `ApiResponse<DirectPaymentThresholdResponse>` | **Rencana (belum tersedia)** |

| Kode | Artinya bagi pengguna |
|---|---|
| `404` | Ambang belum pernah ditetapkan — seluruh pembayaran langsung sedang ditolak |
| `422` | Alasan perubahan belum diisi, atau nilainya bukan angka positif |

## F.5 Permukaan baca buku mutasi

Ditambahkan pada grup yang sudah ada, bukan grup baru.

| Grup | Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|---|
| `Receivable` | `GET` | `/receivables/{id:guid}/movements` | Buku mutasi satu piutang, berurut tanggal | `FinanceReceivable : Read` | **Tersedia** (`BE-FIN-063`) |
| `Supplier Payable` | `GET` | `/supplier-payables/{id:guid}/movements` | Buku mutasi satu utang | `FinanceSupplierPayable : Read` | **Tersedia** (`BE-FIN-063`) |
| `Daily Cash` | `GET` | `/daily-cash/cash-movements` | Buku mutasi kas, bersaring tanggal, arah, dan jenis | `FinanceCashManagement : Read` | **Tersedia** (`BE-FIN-063`) |


## F.6 Permukaan baca posisi dan selisih

Ditambahkan pada grup `Accounting Events` yang sudah ada.
Base URL: `api/v1/corporate/finance-management/accounting-events`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/subledger-balances/position` | Posisi terhitung per kelompok dan segmen pada satu tanggal, dari saldo awal ditambah buku mutasi | `FinanceAccountingEvent : Read` | **Rencana (belum tersedia)** |
| `GET` | `/subledger-balances/{accountingPeriodCode}/variance` | Selisih rekap kas harian terhadap posisi kas terhitung, beserta mutasi yang menjelaskannya (`FIN-DEC-125`) | `FinanceAccountingEvent : Read` | **Rencana (belum tersedia)** |
| `POST` | `/subledger-balances/restate` | Memeriksa dan menerbitkan ulang saldo yang berubah untuk satu periode (`FIN-DEC-114`) | `FinanceAccountingEvent : Create` | **Rencana (belum tersedia)** |

## F.7 Endpoint yang berubah perilakunya tanpa berubah bentuk

| Endpoint | Yang berubah | Bentuk request/response |
|---|---|---|
| `POST /accounting-events/subledger-balances/generate` | Jumlah baris tidak lagi tetap empat, melainkan sebanyak pemetaan aktif; nilai negatif **tidak lagi** dipotong ke nol; gagal tertutup bila pemetaan tidak lengkap | **Tidak berubah** — `GenerateSubledgerSnapshotsRequest` tetap, tetapi keempat ruas override kode akun menjadi **tidak dipakai** dan ditandai usang |
| `GET /accounting-events/subledger-balances/{accountingPeriodCode}` | `IsComplete` tidak lagi dihitung dari `items.Count >= 4` | Bentuk response tetap; arti `IsComplete` berubah |
| `POST /billing-intake/cashier-shift-closure-markers/sync` | Mencakup status belum final dan menerbitkan `PEMBUKAAN-SHIFT-KASIR`; menulis mutasi kas untuk shift final | Response menambah dua penghitung baru |

## F.8 Perubahan memutus pada endpoint yang sudah berjalan

Dua endpoint di bawah **mengubah kontrak requestnya**. Keduanya dicatat terbuka karena konsumen
frontend-nya perlu disesuaikan bersamaan — lihat `03-frontend-architecture.md` bagian 20.

**Koreksi path (dicatat di sini agar tidak diulang).** Revisi sebelumnya menulis path gaya
REST ber-parameter (`/receivables/{id:guid}/payment`, `/supplier-payables/{id:guid}/direct-payment`)
yang **tidak** cocok dengan controller yang benar-benar berjalan. `FIN-DES-085` hanya menambah
ruas pada **body** endpoint yang sudah ada — ia tidak pernah menuntut path baru. Path di bawah
sudah dikoreksi memakai route literal yang dibaca langsung dari
`FinanceArController`/`FinanceApController` dan sudah dipakai frontend saat ini.

| Endpoint | Sebelum | Sesudah | Alasan |
|---|---|---|---|
| `POST api/finance/receivable/payment` (body `ReceivableId`, bukan path parameter) | `PaymentMethod` punya bawaan `"TRANSFER"` dan **diabaikan**; `ReferenceNumber` dan `Notes` diterima lalu dibuang | `PaymentMethod` **wajib**; ditambah `FundingSourceType`, `FundingSourceId`, `ReferenceNumber`, dan `ProofId` — seluruhnya **wajib** kecuali `FundingSourceId` saat metodenya tunai | `FIN-DEC-126`, `FIN-DEC-135` |
| `POST api/finance/payable/payment` (body `SupplierPayableId`, bukan path parameter) | `BankAccountId`, `PaymentMethod`, `Notes` diterima lalu **dibuang** | Ruas yang sama menjadi **wajib dan disimpan**; ditambah `FundingSourceType`, `ProofId` wajib | `FIN-DEC-130`, `FIN-DEC-135` |

Kode status baru pada keduanya:

| Kode | Artinya bagi pengguna |
|---|---|
| `404` | Ambang pembayaran langsung belum ditetapkan, sehingga jalur ini sedang ditutup |
| `422` | Nilai pembayaran melewati ambang — gunakan jalur pembayaran berjenjang |

Keduanya juga mulai menulis satu baris buku mutasi, dan — bila metodenya tunai — satu baris mutasi
kas. Itu **tidak** mengubah bentuk response, tetapi mengubah akibatnya, sehingga dicatat di sini.

## F.9 Yang sengaja tidak ditambahkan

| Yang ditolak | Alasan |
|---|---|
| `DELETE` pada tabel mutasi mana pun | Baris mutasi tidak pernah dihapus; koreksi menambah baris |
| `PUT` pada baris mutasi | Alasan yang sama |
| Endpoint saldo rekening bank | Ditolak `FIN-DEC-137` — milik Accounting |
| Endpoint menjalankan worker pengiriman secara manual | Pengiriman dijalankan penjadwal; pemicu manual akan menjadi jalan memutar gerbang `FIN-DES-078` |
| Endpoint membuka kembali rekap kas harian | Ditolak `FIN-DEC-125` lewat pilihan menghitung posisi langsung |


---

# Bagian G — Revisi 16: penyelarasan ambang, batch migrasi, dan selisih kas

```yaml
contract_version: FIN-API-1.7
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin (Product/Domain Finance)
approved_at: 2026-10-04
input_revision: 00-interview-decisions.md — dua Amendment pass 4 Oktober 2026 (FIN-DEC-141..FIN-DEC-160)
input_design: 02-backend-architecture.md AMENDMENT REVISI 16 (FIN-DES-094..FIN-DES-098)
naik_dari: FIN-API-1.6 (approved 2 Oktober 2026)
dampak_kompatibilitas: ADA SATU PERUBAHAN MEMUTUS — bagian G.4
```

**Yang dilakukan bagian ini.** Menyelaraskan empat grup endpoint terhadap keputusan 4 Oktober 2026.
Tiga di antaranya **sudah berjalan di source**; bagian ini menyusulkan kontraknya. Satu grup berubah
bentuk responsnya dan itu perubahan memutus.

**Label status yang dipakai di bawah:**

| Label | Artinya |
|---|---|
| **Tersedia** | Sudah berjalan di source pada backend `5d6bb8bf` |
| **Rencana (belum tersedia)** | Belum ada di source; jangan disangka sudah bisa dipakai |

## G.1 Corporate / Finance Management / Master Data / Direct Payment Threshold

`[Tags("Corporate / Finance Management / Master Data / Direct Payment Threshold")]`

Base URL: `api/v1/corporate/finance-management/master-data/direct-payment-threshold`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Ambang aktif beserta alasan, penanda versi, dan nama pengubah terakhir | `MstDirectPaymentThreshold : Read` | — | `ApiResponse<DirectPaymentThresholdResponse>` | **Tersedia**, bentuk response **berubah** |
| `PUT` | `/` | Mengubah ambang, atau menetapkannya pertama kali. Alasan **wajib** | `MstDirectPaymentThreshold : Update` | `UpdateDirectPaymentThresholdRequest` | `ApiResponse<DirectPaymentThresholdResponse>` | **Tersedia**, bentuk request **berubah** |

### Bentuk body sesudah revisi 16

| Body | Ruas |
|---|---|
| `UpdateDirectPaymentThresholdRequest` | `Amount` (`decimal(18,2)`, **wajib**, harus lebih besar dari nol); `ChangeReason` (`string(500)`, **wajib**); `ExpectedRowVersion` (`Guid`, **wajib kecuali penetapan pertama**) |
| `DirectPaymentThresholdResponse` | `Id`; `Amount`; `ChangeReason`; `RowVersion` (`Guid`); `LastChangedBy` (`Guid`); `LastChangedByName` (`string?`); `LastChangedAt` (`DateTime`, UTC) |

**Ruas yang DIBUANG dari keduanya:** `EffectiveFrom`. Ambang **selalu berlaku seketika** (`FIN-DEC-145`),
dan kolomnya ikut dibuang dari tabel (`FIN-DEC-153`). Permintaan yang masih mengirim `EffectiveFrom`
tidak ditolak — ruas yang tidak dikenal diabaikan — tetapi nilainya tidak disimpan ke mana pun.

**Ruas yang DITAMBAHKAN:** `ExpectedRowVersion` pada permintaan, serta `RowVersion` dan
`LastChangedByName` pada response.

### Aturan `ExpectedRowVersion` — dan satu pengecualian yang MUST ada

| Keadaan | Yang dikirim klien | Perilaku |
|---|---|---|
| Ambang **belum pernah** ditetapkan (`GET` menjawab `404`) | `ExpectedRowVersion` **tidak** dikirim, atau dikirim bernilai kosong | Diterima. Baris pertama dibuat |
| Ambang sudah ada | `ExpectedRowVersion` berisi `RowVersion` dari `GET` terakhir | Diterima bila cocok |
| Ambang sudah ada | `ExpectedRowVersion` basi atau tidak dikirim | **`409`** beserta pesan menyuruh memuat ulang |

**Kenapa pengecualiannya diperlukan.** Pada penetapan pertama belum ada baris, sehingga tidak ada versi
yang dapat dibaca klien. Tanpa pengecualian ini, ambang **tidak akan pernah** dapat ditetapkan — jalur
pembayaran langsung terkunci permanen. Ini bukan kelonggaran, melainkan satu-satunya jalan masuk.

### Kode status

| Kode | Artinya bagi pengguna |
|---|---|
| `200` | Berhasil |
| `400` | Nilai ambang bukan angka lebih besar dari nol (`FIN-VAL-206`) |
| `403` | Hak akses tidak mencukupi |
| `404` | Ambang belum pernah ditetapkan — **seluruh pembayaran langsung sedang ditolak** |
| `409` | Ambang sudah diubah orang lain. Muat ulang sebelum melanjutkan (`FIN-VAL-228`) |
| `422` | Alasan perubahan belum diisi (`FIN-VAL-205`) |

### Siapa yang boleh melihat angkanya

`FIN-DEC-147` menetapkan **angka ambang ditampilkan kepada staf AR/AP**. Akibatnya pada kontrak:

| Hal | Ketentuan |
|---|---|
| `GET` | Tetap `MstDirectPaymentThreshold : Read`. **Tidak** dipersempit menjadi `Update` |
| Peran yang perlu diberi `Read` | Peran staf AR/AP, agar layar pembayaran langsung dapat menyebut angkanya. **Pemberian haknya milik admin**, di luar kontrak ini |
| Risiko yang diterima sadar | Angka yang diketahui banyak orang mempermudah pembayaran dipecah di bawah ambang. Sudah diterima `FIN-DEC-134` dan diperlebar sadar oleh `FIN-DEC-147` |

## G.2 Corporate / Finance Management / Opening Item Batch

`[Tags("Corporate / Finance Management / Opening Item Batch")]`

Base URL: `api/v1/corporate/finance-management/opening-item-batches`

**Seluruh delapan endpoint `FIN-API-1.6` F.2 kini berlabel Tersedia** (`BE-FIN-080`..`082`), ditambah satu
endpoint baru dari `BE-FIN-085`:

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/{id:guid}/reupload` | Mengunggah ulang berkas pada batch yang masih `DRAFT`. Hasil validasi lama dibuang; saldo awal Accounting yang sudah dinyatakan dipertahankan | `FinanceOpeningItemBatch : Update` | `multipart/form-data`: `File`, `ExpectedRowVersion` | `ApiResponse<OpeningItemBatchResponse>` | **Tersedia** (`BE-FIN-085`) |

### Ruas yang ditambahkan pada response yang sudah ada

| Response | Ruas baru | Keterangan |
|---|---|---|
| `OpeningItemBatchResponse` dan `OpeningItemBatchDetailResponse` | `ApprovedByName` (`string?`) | Nama penyetuju; `null` bila belum disetujui atau penggunanya tidak lagi ditemukan (`FIN-DEC-151`) |

### Batas jumlah baris per berkas

| Hal | Ketentuan |
|---|---|
| Batas | **10.000 baris data** per berkas (`FIN-DEC-155`) |
| Berlaku pada | `POST /` (unggah) **dan** `POST /{id}/reupload` |
| Kapan diperiksa | Sesudah berkas berhasil diurai menjadi baris, **sebelum** berkas disimpan |
| Bila melewati batas | **`400`** beserta pesan yang menyebut batasnya dan menyarankan memecah berkas (`FIN-VAL-229`) |
| Tagihan yang lebih banyak | Diunggah sebagai beberapa batch. **Setiap batch** menyatakan saldo awal Accounting-nya sendiri, direkonsiliasi sendiri, dan disetujui sendiri |

### Format berkas pada rilis pertama

`FIN-DEC-149` menunda XLSX; `FIN-DEC-150` menetapkan pemilih unggah hanya menawarkan CSV.

| Hal | Ketentuan rilis pertama | Ketentuan sesudah pembaca XLSX ada |
|---|---|---|
| `GET /template?format=` | `CSV` diterima. `XLSX` dijawab **`503`** beserta pesan pembaca belum tersedia | Keduanya diterima |
| `POST /` dan `/{id}/reupload` | Berkas `.csv` diterima. Berkas `.xlsx` dijawab **`503`** | Keduanya diterima |
| Nilai `format` di luar `CSV`/`XLSX` | **`400`** (`FIN-VAL-224`) — tidak berubah | Sama |

**Yang TIDAK berubah, dan penting.** `FIN-DEC-140` tetap berlaku: dua format adalah tujuan, dan
`IOpeningItemFileReader` tetap memulangkan baris terurai sehingga aturan validasi tunggal untuk kedua
format. `503` dipakai — bukan `400` — karena nilai `XLSX` memang **sah** menurut kontrak; yang belum siap
adalah sistemnya. Pola ini sama dengan `FIN-VAL-220`.

### Kode status

| Kode | Artinya bagi pengguna |
|---|---|
| `400` | Berkas tidak dapat dibaca, kolom templat tidak lengkap, jenis item tidak sah, atau **berkas melewati 10.000 baris** |
| `404` | Batch tidak ditemukan |
| `409` | Batch sudah tidak berstatus yang memungkinkan tindakan itu, atau datanya sudah diubah orang lain |
| `422` | Pelanggaran aturan bisnis, misalnya selisih rekonsiliasi atau alasan penolakan kosong |
| `503` | Berkas atau format XLSX belum dapat diproses — pembaca XLSX belum tersedia |

## G.3 Corporate / Finance Management / Subledger Setup — label dan nama penyetuju

`[Tags("Corporate / Finance Management / Subledger Setup")]`

Base URL: `api/v1/corporate/finance-management/subledger-setup`

Kesepuluh endpoint pada `FIN-API-1.5` F.1 sudah berlabel **Tersedia** sejak `BE-FIN-065`/`066`, dan bentuk
body saldo awal sudah dicatat di sana. Revisi 16 **tidak** mengubah bentuknya lagi; yang dicatat di sini
hanya penegasan dua hal yang sudah berlaku di source:

| Hal | Ketentuan | Keputusan |
|---|---|---|
| `ApproveOpeningBalanceRequest` dan `LockOpeningBalanceRequest` | Memuat `RowVersion` **saja**. Ruas `Notes` **tidak ada** | `FIN-DEC-141` |
| `OpeningBalanceResponse` | Memuat `ApprovedByName` (`string?`) | `FIN-DEC-142` |

## G.4 Corporate / Finance Management / Accounting Events — selisih kas

`[Tags("Corporate / Finance Management / Accounting Events")]`

Base URL: `api/v1/corporate/finance-management/accounting-events`

| Method | Path | Kegunaan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `/subledger-balances/position` | Posisi terhitung per kelompok dan segmen pada satu tanggal | `FinanceAccountingEvent : Read` | **Tersedia** (`BE-FIN-067`) |
| `GET` | `/subledger-balances/{accountingPeriodCode}/variance` | Selisih rekap kas harian terhadap posisi kas terhitung | `FinanceAccountingEvent : Read` | **Tersedia**, bentuk response **BERUBAH MEMUTUS** |
| `POST` | `/subledger-balances/restate` | Memeriksa dan menerbitkan ulang saldo yang berubah | `FinanceAccountingEvent : Create` | **Tersedia** (`BE-FIN-072`) |

### PERUBAHAN MEMUTUS — `CashVarianceResponse`

`FIN-DEC-152`. Tiga ruas berubah:

| Ruas | Sebelum | Sesudah |
|---|---|---|
| `DailyCashClosingBalance` | `decimal`, selalu berisi. Bernilai `0` bila rekap tidak ada | **`decimal?`** — **kosong** bila periode itu belum punya rekap kas harian |
| `VarianceAmount` | `decimal`, selalu berisi. Bernilai `0 − posisi` bila rekap tidak ada | **`decimal?`** — **kosong** bila rekap tidak ada |
| `HasVariance` | `true` bila rekap tidak ada (karena selisihnya bukan nol) | **`false`** bila rekap tidak ada. Hanya `true` bila kedua angka ada **dan** berbeda |
| `HasDailyCashSnapshot` | — | **Ruas baru**, `bool`. `false` berarti periode itu belum punya rekap kas harian |

Ruas yang **tidak** berubah: `AccountingPeriodCode`, `PeriodStartDate`, `PeriodEndDate`, `CutoverDate`,
`CalculatedCashPosition`, `DailyCashSnapshotDate`, `DailyCashSnapshotStatus`, `ExplainingMovements`.

**Kenapa ini memutus, padahal hanya menambah satu ruas.** Karena dua ruas **berubah dari selalu berisi
menjadi boleh kosong**. Pembaca yang mengira keduanya selalu angka akan menampilkan kosong sebagai `0`,
atau gagal saat menghitung. Itu persis cacat yang keputusan ini perbaiki, jadi menyembunyikannya sebagai
"perubahan aditif" akan mengulangi kesalahannya.

**Kenapa `HasDailyCashSnapshot` ditambahkan padahal `DailyCashSnapshotDate` yang kosong sudah menjadi
petunjuk.** Tanggal kosong memaksa setiap pembaca **menyimpulkan** keadaan dari ketiadaan data, dan setiap
pembaca dapat menyimpulkan berbeda. Penanda eksplisit membuat satu-satunya tafsir yang benar tertulis di
kontrak.

### Siapa yang membacanya hari ini, dan urutan rilisnya

| Hal | Keadaan |
|---|---|
| Konsumen di dalam repository | **Satu:** layar Snapshot Saldo Subledger (`FE-FIN-029`) |
| Apakah konsumen itu akan rusak | **Tidak.** Ia sudah menyimpulkan keadaan "belum ada rekap" dari tanggal rekap yang kosong, dan tidak pernah memakai kedua ruas itu sebagai angka pada keadaan tersebut |
| Urutan rilis | Backend **boleh** dirilis lebih dulu. Penyesuaian layar berupa berhenti menyimpulkan dan mulai membaca `HasDailyCashSnapshot` |

Ini **berbeda** dari perubahan memutus revisi 14 (`FIN-API-1.5` F.8) yang menuntut layar dirilis lebih dulu.
Perbedaannya: di sana ruas menjadi **wajib** sehingga permintaan layar lama ditolak; di sini ruas menjadi
**boleh kosong** pada response, sehingga layar lama tetap berjalan.

## G.5 Ringkasan kode status yang ditambahkan revisi ini

| Kode | Grup | Sebab | Aturan |
|---|---|---|---|
| `409` | Direct Payment Threshold | `ExpectedRowVersion` basi | `FIN-VAL-228` |
| `400` | Opening Item Batch | Berkas melewati 10.000 baris | `FIN-VAL-229` |

## G.6 Yang sengaja TIDAK diubah pada kontrak ini

| Hal | Alasan |
|---|---|
| Hak akses `GET` ambang | Tetap `Read`, bukan dipersempit `Update` — `FIN-DEC-147` justru ingin staf melihat angkanya |
| Resource dan action hak akses | **Nol** yang baru. `FIN-PERM-1.8` tidak bergerak |
| Transisi status | **Nol** yang baru. Unggah ulang adalah `DRAFT` → `DRAFT` yang sudah tercatat `FIN-STATE-1.6` F.2 |
| Kontrak integrasi | Tidak bergerak. Nol payload ke Accounting berubah |
| Endpoint menghidupkan hosted service | Tetap tidak dibuat; pengaktifan lewat konfigurasi lingkungan |

---

# AMENDMENT REVISI 17 — Piutang Manfaat Karyawan, sisi Finance

| Field | Nilai |
|---|---|
| Contract version | `FIN-API-1.8` |
| `last_changed_in` | `FIN-API-1.8` — AMENDMENT REVISI 17, 5 Oktober 2026 (bagian O di bawah) |
| Status | **`approved`** — disetujui pemilik (Yasmin, 5 Oktober 2026) |
| Owner | Yasmin (Product/Domain Owner Finance) |
| `approved_by` / `approved_at` | Yasmin / 2026-10-05 |
| Input revision | `00-interview-decisions.md` `FIN-DEC-162`..`179`; `02-backend-architecture.md` bagian O (`FIN-DES-099`..`104`) |
| Masukan gerbang | `evidence/24`, kesiapan `PARTIALLY_READY` |
| Dampak kompatibilitas | **Nol perubahan memutus.** Seluruh endpoint di bawah **baru**; nol endpoint yang sudah ada berubah bentuk, berubah makna, atau dihapus. Dua endpoint menempel pada controller piutang yang sudah ada sebagai tambahan |
| Backend SHA | `46fa2a91` |

Seluruh endpoint pada bagian ini berlabel **`Rencana (belum tersedia)`**. Nol di antaranya ada di
source hari ini.

## O.1 Yang sengaja TIDAK dikontrakkan di sini

| Permukaan | Mengapa tidak ada di sini |
|---|---|
| Penerimaan hasil potongan gaji dari HR | Slice `S3`, tertahan `FIN-OQ-091`. Bentuk pesannya milik kesepakatan dengan HR, bukan keputusan Finance sendiri |
| Pembacaan status bebas tanggungan **oleh HR** untuk gerbang berhenti kerja | Slice `S4b`, tertahan `FIN-OQ-095`. Endpoint bacanya **sudah** ada di bawah; yang belum adalah kesepakatan HR memakainya sebagai gerbang |
| Kejadian dan jurnal pelunasan internal ke Accounting | Slice `S7b`, tertahan `FIN-OQ-103` |
| Pembuatan piutang porsi pegawai | Slice `S1`. Piutang lahir dari serah terima Billing, bukan dari endpoint Finance |

## O.2 `[Tags("Corporate / Finance Management / Receivable / Installment Plan")]`

Base URL: `api/v1/corporate/finance-management`

Hak akses: `ControllerName = "FinanceReceivableInstallmentPlan"`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `POST` | `/receivables/{receivableId:guid}/installment-plans` | Mengajukan perjanjian angsuran atas satu kartu piutang | `FinanceReceivableInstallmentPlan : Create` | `CreateInstallmentPlanRequest` | `ApiResponse<InstallmentPlanResponse>` | `201`, `400`, `403`, `404`, `409`, `422` |
| `GET` | `/receivables/{receivableId:guid}/installment-plans` | Riwayat perjanjian satu kartu piutang, termasuk yang ditolak | `FinanceReceivableInstallmentPlan : Read` | — | `ApiResponse<List<InstallmentPlanResponse>>` | `200`, `403`, `404` |
| `GET` | `/receivable-installment-plans` | Daftar kerja: perjanjian menunggu persetujuan dan yang sudah diputuskan | `FinanceReceivableInstallmentPlan : Read` | `InstallmentPlanQuery` | `ApiResponse<PagedResult<InstallmentPlanListResponse>>` | `200`, `400`, `403` |
| `GET` | `/receivable-installment-plans/{id:guid}` | Rincian satu perjanjian beserta seluruh jadwal angsurannya | `FinanceReceivableInstallmentPlan : Read` | — | `ApiResponse<InstallmentPlanDetailResponse>` | `200`, `403`, `404` |
| `POST` | `/receivable-installment-plans/{id:guid}/approve` | Menyetujui, lalu membangkitkan seluruh baris jadwal | `FinanceReceivableInstallmentPlan : Approve` | `ApproveInstallmentPlanRequest` | `ApiResponse<InstallmentPlanDetailResponse>` | `200`, `403`, `404`, `409`, `422` |
| `POST` | `/receivable-installment-plans/{id:guid}/reject` | Menolak beserta alasannya | `FinanceReceivableInstallmentPlan : Reject` | `RejectInstallmentPlanRequest` | `ApiResponse<InstallmentPlanResponse>` | `200`, `400`, `403`, `404`, `409` |
| `POST` | `/receivable-installment-plans/{id:guid}/cancel` | Membatalkan perjanjian yang sudah disetujui beserta alasannya | `FinanceReceivableInstallmentPlan : Cancel` | `CancelInstallmentPlanRequest` | `ApiResponse<InstallmentPlanResponse>` | `200`, `400`, `403`, `404`, `409` |

### O.2.1 DTO

| Nama class | Jenis | Field |
|---|---|---|
| `CreateInstallmentPlanRequest` | Create | `InstallmentCount` (int, wajib, 2–60), `InstallmentAmount` (decimal, wajib, > 0), `FirstDeductionPeriod` (string(7), wajib, `YYYY-MM`), `AgreementDocumentPath` (string(512), opsional), `Notes` (string(500), opsional) |
| `ApproveInstallmentPlanRequest` | Status | `Notes` (string(500), opsional) |
| `RejectInstallmentPlanRequest` | Status | `RejectionReason` (string(500), **wajib**) |
| `CancelInstallmentPlanRequest` | Status | `CancelReason` (string(500), **wajib**) |
| `InstallmentPlanQuery` | PagedQuery | `Status`, `BenefitOwnerId`, `DeductionPeriod`, `Search`, `SortBy`, `SortDirection`, `PageNumber`, `PageSize` (1–100) |
| `InstallmentPlanResponse` | Response | `Id`, `PlanNumber`, `ReceivableId`, `ReceivableNumber`, `InstallmentCount`, `InstallmentAmount`, `TotalAgreedAmount`, `FirstDeductionPeriod`, `Status`, `RequestedByName`, `RequestedAt`, `ApprovedByName`, `ApprovedAt`, `RejectionReason`, `CancelReason`, `Notes`, `RowVersion` |
| `InstallmentPlanListResponse` | Response | Ruas `InstallmentPlanResponse` ditambah `BenefitOwnerId`, `BenefitRelationship`, `OutstandingAmount` |
| `InstallmentPlanDetailResponse` | Response | `InstallmentPlanResponse` ditambah `Installments` berisi `List<InstallmentResponse>` |
| `InstallmentResponse` | Response | `Id`, `InstallmentNumber`, `DeductionPeriod`, `ScheduledAmount`, `CarriedOverAmount`, `PaidAmount`, `OutstandingAmount`, `Status`, `LastResultAt` |

**Catatan privasi.** `BenefitOwnerId` dan `BenefitRelationship` bertanda **Sensitif** pada kamus data.
Keduanya tetap dikembalikan kepada pengguna yang berhak (`FIN-DEC-172`), tetapi **MUST NOT** masuk
custom logger.

## O.3 `[Tags("Corporate / Finance Management / Receivable / Benefit Settlement")]`

Hak akses: `ControllerName = "FinanceBenefitSettlement"`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `POST` | `/benefit-settlements/preview` | Menghitung lebih dulu piutang porsi benefit yang akan ditutup. **Tidak mengubah data apa pun** | `FinanceBenefitSettlement : Read` | `PreviewBenefitSettlementRequest` | `ApiResponse<BenefitSettlementPreviewResponse>` | `200`, `400`, `403` |
| `GET` | `/benefit-settlements` | Daftar pelunasan internal per periode | `FinanceBenefitSettlement : Read` | `BenefitSettlementQuery` | `ApiResponse<PagedResult<BenefitSettlementListResponse>>` | `200`, `400`, `403` |
| `GET` | `/benefit-settlements/{id:guid}` | Rincian satu pelunasan beserta daftar piutang yang ditutupnya | `FinanceBenefitSettlement : Read` | — | `ApiResponse<BenefitSettlementDetailResponse>` | `200`, `403`, `404` |
| `POST` | `/benefit-settlements` | Membuat pelunasan berstatus draf dari periode dan penjamin yang dipilih | `FinanceBenefitSettlement : Create` | `CreateBenefitSettlementRequest` | `ApiResponse<BenefitSettlementDetailResponse>` | `201`, `400`, `403`, `409`, `422` |
| `POST` | `/benefit-settlements/{id:guid}/post` | Menerbitkan: menutup seluruh piutang pada daftar dalam satu transaksi | `FinanceBenefitSettlement : Post` | `PostBenefitSettlementRequest` | `ApiResponse<BenefitSettlementDetailResponse>` | `200`, `403`, `404`, `409`, `422` |
| `POST` | `/benefit-settlements/{id:guid}/cancel` | Membatalkan beserta alasannya; bila sudah diterbitkan, saldo piutangnya dibuka kembali | `FinanceBenefitSettlement : Cancel` | `CancelBenefitSettlementRequest` | `ApiResponse<BenefitSettlementResponse>` | `200`, `400`, `403`, `404`, `409` |

### O.3.1 DTO

| Nama class | Jenis | Field |
|---|---|---|
| `PreviewBenefitSettlementRequest` | Create | `AccountingPeriodCode` (string(7), wajib, `YYYY-MM`), `DebtorReferenceId` (Guid, wajib) |
| `CreateBenefitSettlementRequest` | Create | `AccountingPeriodCode` (wajib), `DebtorReferenceId` (wajib), `Notes` (opsional) |
| `PostBenefitSettlementRequest` | Status | `RowVersion` (Guid, wajib), `Notes` (opsional) |
| `CancelBenefitSettlementRequest` | Status | `RowVersion` (Guid, wajib), `CancelReason` (string(500), **wajib**) |
| `BenefitSettlementQuery` | PagedQuery | `AccountingPeriodCode`, `DebtorReferenceId`, `Status`, `SortBy`, `SortDirection`, `PageNumber`, `PageSize` |
| `BenefitSettlementPreviewResponse` | Response | `AccountingPeriodCode`, `DebtorReferenceId`, `DebtorName`, `TotalAmount`, `ItemCount`, `Items` berisi `List<BenefitSettlementItemResponse>` |
| `BenefitSettlementResponse` | Response | `Id`, `SettlementNumber`, `AccountingPeriodCode`, `DebtorReferenceId`, `DebtorName`, `TotalAmount`, `ItemCount`, `Status`, `PostedByName`, `PostedAt`, `CancelReason`, `AccountingEventId`, `Notes`, `RowVersion` |
| `BenefitSettlementListResponse` | Response | Sama dengan `BenefitSettlementResponse` tanpa `Items` |
| `BenefitSettlementDetailResponse` | Response | `BenefitSettlementResponse` ditambah `Items` |
| `BenefitSettlementItemResponse` | Response | `ReceivableId`, `ReceivableNumber`, `InvoiceNumber`, `PatientName`, `Amount` |

**Catatan `AccountingEventId`.** Ruas ini **selalu kosong** sampai `FIN-OQ-103` terjawab. Ia sudah ada
pada respons agar bentuk kontraknya tidak berubah lagi nanti, dan pembaca **MUST NOT** menyimpulkan
jurnalnya sudah terbit hanya karena ruasnya ada.

## O.4 `[Tags("Corporate / Finance Management / Receivable")]` — tambahan pada controller yang sudah ada

Hak akses memakai `ControllerName = "FinanceReceivable"` yang **sudah terdaftar**; nol resource baru.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `GET` | `/receivables/clearance/{benefitOwnerId:guid}` | Status bebas tanggungan satu pegawai, dihitung dari saldo piutang aktifnya | `FinanceReceivable : Read` | — | `ApiResponse<EmployeeClearanceResponse>` | `200`, `400`, `403` |
| `GET` | `/receivables/clearance` | Status bebas tanggungan beberapa pegawai sekaligus | `FinanceReceivable : Read` | `benefitOwnerIds` (daftar Guid, maksimum 100) | `ApiResponse<List<EmployeeClearanceResponse>>` | `200`, `400`, `403` |

| Nama class | Jenis | Field |
|---|---|---|
| `EmployeeClearanceResponse` | Response | `BenefitOwnerId`, `IsCleared` (bool), `OutstandingAmount`, `OpenReceivableCount`, `OldestDueDate`, `CalculatedAt` |

**Aturan yang mengikat respons ini:**

1. `IsCleared` bernilai benar **hanya** ketika `OutstandingAmount` sama dengan nol. Ia **MUST** dihitung,
   dan **MUST NOT** pernah dibaca dari kolom tersimpan (`FIN-DES-101`).
2. Yang dihitung **hanya** piutang berjenis debitur manfaat karyawan milik pemilik manfaat itu. Porsi
   benefit yang ditagihkan atas penjamin internal **MUST NOT** ikut dihitung — itu bukan tanggungan
   pegawai (`FIN-DEC-177`).
3. Tidak ada rincian layanan maupun diagnosis pada respons ini, sejalan dengan `FIN-DEC-172`.
4. Endpoint ini **sudah** menjadi bahan gerbang berhenti kerja di HR, dan kesepakatan pemakaiannya di HR (`TrxExitClearance.IsFinanceCleared`) resmi disahkan pada `FIN-DEC-193`.

---

# AMENDMENT REVISI 18 — Piutang Manfaat Karyawan: Endpoint Sinkronisasi Payroll & Impor Saldo Lama (`FIN-API-1.9`)

```yaml
contract_version: FIN-API-1.9
last_changed_in: Revisi 18 (6 Oktober 2026)
status: draft
input_revision: 00-interview-decisions.md (FIN-DEC-189..FIN-DEC-196)
```

## P.1 `[Tags("Corporate / Finance Management / Receivable / Payroll Sync")]`

Hak akses: `ControllerName = "FinanceReceivablesPayroll"`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `POST` | `/receivables/installments/payroll-results` | Menerima laporan hasil pemotongan gaji otomatis dari HR Payroll per baris angsuran | `FinanceReceivable : Update` / Service Token | `SyncPayrollResultRequest` | `ApiResponse<SyncPayrollResultResponse>` | `200`, `400`, `403`, `404`, `422` |
| `POST` | `/receivables/separation-notice` | Menerima notifikasi pemisahan pegawai (resign/PHK) dari HR untuk persiapan penyelesaian hak akhir | `FinanceReceivable : Update` / Service Token | `EmployeeSeparationNoticeRequest` | `ApiResponse<EmployeeSeparationNoticeResponse>` | `200`, `400`, `403` |

### P.1.1 DTO Payroll Sync

| Nama class | Jenis | Field |
|---|---|---|
| `SyncPayrollResultRequest` | Create | `InstallmentId` (Guid, wajib), `PayrollPeriodId` (Guid, wajib), `Status` (string, wajib: `"BERHASIL"`, `"SEBAGIAN"`, `"GAGAL"`), `DeductedAmount` (decimal, wajib, >= 0), `ExecutionTimestamp` (DateTime, wajib), `PayrollRunId` (Guid, wajib), `Notes` (string(500), opsional) |
| `SyncPayrollResultResponse` | Response | `InstallmentId`, `Status`, `PaidAmount`, `OutstandingAmount`, `CarriedOverToNextPeriod`, `IsIdempotentReplay` (bool), `ProcessedAt` |
| `EmployeeSeparationNoticeRequest` | Create | `EmployeeId` (Guid, wajib), `SeparationId` (Guid, wajib), `SeparationDate` (DateTime, wajib), `SeparationReason` (string(200), opsional) |
| `EmployeeSeparationNoticeResponse` | Response | `EmployeeId`, `FlaggedReceivableCount`, `TotalOutstandingAmount`, `Status` |

---

## P.2 `[Tags("Corporate / Finance Management / Receivable / Migration")]`

Hak akses: `ControllerName = "FinanceReceivableMigration"`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
|---|---|---|---|---|---|---|
| `POST` | `/receivables/migration-batches/employee` | Mengunggah dan memvalidasi berkas migrasi saldo lama piutang karyawan berbasis format NIP | `FinanceReceivableMigration : Create` | `UploadEmployeeMigrationBatchRequest` | `ApiResponse<EmployeeMigrationBatchResponse>` | `201`, `400`, `403`, `422` |

### P.2.1 DTO Employee Migration

| Nama class | Jenis | Field |
|---|---|---|
| `UploadEmployeeMigrationBatchRequest` | Create | `BatchName` (string(100), wajib), `AccountingPeriodCode` (string(7), wajib, `YYYY-MM`), `File` (IFormFile, wajib, format CSV/XLSX), `ControlTotalAmount` (decimal, wajib) |
| `EmployeeMigrationBatchResponse` | Response | `BatchId`, `BatchNumber`, `TotalRows`, `ValidRows`, `InvalidRows`, `TotalAmount`, `Status`, `Errors` berisi `List<MigrationRowErrorResponse>` |
| `MigrationRowErrorResponse` | Response | `RowNumber`, `ColumnName`, `ErrorMessage`, `RawValue` |

**Aturan Validasi Keras (`FIN-VAL-246`):**
1. Setiap baris **MUST** memiliki `EmployeeNumber` (NIP) yang aktif terdaftar di `MstEmployee` HR.
2. NIP otomatis dipetakan ke `BenefitOwnerId` (Guid).
3. Bila NIP tidak ditemukan di HR, baris ditolak dengan pesan: *"NIP {EmployeeNumber} tidak terdaftar atau nonaktif di data kepegawaian HR"*.

---

## Q.1 Settlement AR V2 (`[Tags("Corporate / Finance Management / Receivable")]`)

Didokumentasikan 2026-10-11 (`ISSUE-FIN-002`/`FIN-DEC-203`, lihat `02-backend-architecture.md`
bagian Q). Seluruh endpoint read-only, hak akses `FinanceReceivable : Read`.

| Method | Route | Deskripsi |
|---|---|---|
| `GET` | `/api/v1/corporate/finance-management/receivables/settlement` | Daftar Settlement AR terpaginasi (maks 10 baris/halaman) |
| `GET` | `/api/v1/corporate/finance-management/receivables/settlement/summary` | Ringkasan global (Grandtotal Piutang/Beginning/Ending Balance) atas seluruh hasil filter |
| `GET` | `/api/v1/corporate/finance-management/receivables/settlement/{id:guid}` | Detail satu Settlement AR by `ReceivableId` |
| `GET` | `/api/v1/corporate/finance-management/receivables/settlement/export/excel` | Ekspor seluruh hasil filter ke Excel |
| `GET` | `/api/v1/corporate/finance-management/receivables/settlement/export/pdf` | Ekspor seluruh hasil filter ke PDF |

**`FinanceSettlementQuery` (query param bersama, kecuali `/{id}`):**

| Field | Tipe | Keterangan |
|---|---|---|
| `Category` | string | `COMPANY` (default) \| `PATIENT` \| `EMPLOYEE` |
| `Search` | string? | Kata kunci bebas: No. Invoice, No. RM, nama pasien, nama penjamin, nomor piutang |
| `PayerId` | Guid? | Filter entitas penjamin/asuransi (kategori `COMPANY`) |
| `PatientId` | Guid? | Filter pasien (kategori `PATIENT`) |
| `EmployeeId` | Guid? | Filter karyawan penanggung benefit (kategori `EMPLOYEE`) |
| `InvoiceNumber` | string? | Filter nomor invoice Billing atau Invoice AR batch |
| `StartDate`, `EndDate` | DateOnly? | Periode analisis saldo, inklusif; tanpa keduanya = Posisi Terkini |
| `SortBy` | string | `patientName` (default) \| `invoiceNumber` \| `dueDate` \| `outstandingAmount` \| `totalPiutang` |
| `SortDirection` | string | `asc` (default) \| `desc` |
| `PageNumber` | int | Default `1` |
| `PageSize` | int | Maks `10`, default `10` |

**`FinanceSettlementRowResponse`:** `ReceivableId`, `ReceivableNumber`, `InvoiceId`,
`InvoiceNumber`, `PatientId`, `PatientName`, `MedicalRecordNumber`, `EncounterNumber`,
`DebtorType`, `DebtorReferenceId`, `DebtorName`, `BenefitOwnerId`, `BenefitOwnerName`,
`BenefitRelationship`, `TotalPiutang`, `BeginningBalance`, `EndingBalance`,
`OutstandingAmount`, `AllocatedAmount`, `AdjustedAmount`, `WrittenOffAmount`, `DueDate`,
`InvoiceDate`, `Status`, `LastMovementDate`.

**`FinanceSettlementSummaryResponse`:** `Category`, `TotalReceivables`, `GrandTotalPiutang`,
`GrandTotalBeginningBalance`, `GrandTotalEndingBalance`, `GrandTotalOutstanding`,
`PeriodStart`, `PeriodEnd`, `BalanceAsOfDate`, `PeriodLabel`.

**`FinanceSettlementPagedResponse`:** `PageNumber`, `PageSize`, `TotalData`, `TotalPage`,
`Items: List<FinanceSettlementRowResponse>`, `Summary: FinanceSettlementSummaryResponse`.


---

# AMENDMENT REVISI 19 — Piutang Manfaat Karyawan: Endpoint Benefit HR, Pencarian Registrasi, dan Pilihan Pegawai di Finalisasi (`FIN-API-1.10`)

```yaml
contract_version: FIN-API-1.10
last_changed_in: Revisi 19 (13 Oktober 2026)
status: approved
approved_by: Pemilik Finance dan HR (pengguna sesi); konfirmasi pemilik Billing dan Registrasi belum turun
approved_at: 2026-10-13
input_revision: 00-interview-decisions.md (FIN-DEC-204..FIN-DEC-210)
input_hash: 26341af71b53f253   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 19
input_contracts: FIN-INTEGRATION-1.9 (draft)
```

Seluruh endpoint pada bagian ini **belum ada di kode**. Setiap baris berstatus
**`Rencana (belum tersedia)`**, kecuali baris yang tertulis `Diperbarui` (endpoint sudah ada, bentuknya bertambah).
Path ditulis relatif terhadap *Base URL*. Nilai `[AccessPermission]` mengikuti kolom **Hak akses**, dan itu satu-satunya
tempat pemetaan endpoint ke hak akses (lihat `permission-audit-matrix.md` bagian `R`).

> Huruf bagian `R` dipakai seragam pada seluruh berkas kontrak Revisi 19. Bagian `Q` pada berkas ini sudah terpakai
> oleh Settlement AR V2.

## R.1 `[Tags("Corporate / Human Resource / Benefit Management / Employee Benefit Enrollment")]`

Base URL: `api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments`
Contract version: `FIN-API-1.10` — status `approved` (sisi pemilik Finance dan HR)

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `` | Daftar enrollment berpaging dengan saringan pegawai, plan, dan status | `EmployeeBenefitEnrollment : Read` | `EmployeeBenefitEnrollmentPagedQuery` | `ApiResponse<PagedResult<EmployeeBenefitEnrollmentListResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Rincian enrollment beserta tanggungan dan saldo | `EmployeeBenefitEnrollment : Read` | — | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/by-employee/{employeeId}` | Ringkasan benefit layanan RS satu pegawai (enrollment aktif, tanggungan, saldo per orang) | `EmployeeBenefitEnrollment : Read` | — | `ApiResponse<EmployeeBenefitSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/movements` | Buku mutasi plafon enrollment itu (pemakaian dan pengembalian) | `EmployeeBenefitEnrollment : Read` | `BenefitMovementPagedQuery` | `ApiResponse<PagedResult<BenefitMovementResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `` | Membuat enrollment berstatus `Draft` | `EmployeeBenefitEnrollment : Create` | `CreateEmployeeBenefitEnrollmentRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Mengubah enrollment selama masih `Draft` | `EmployeeBenefitEnrollment : Update` | `UpdateEmployeeBenefitEnrollmentRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/submit` | Mengajukan enrollment | `EmployeeBenefitEnrollment : Submit` | `EnrollmentTransitionRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/approve` | Menyetujui enrollment (pemegang hak berbeda dari pengaju) | `EmployeeBenefitEnrollment : Approve` | `EnrollmentTransitionRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/activate` | Mengaktifkan enrollment; saldo awal diambil dari batas plafon plan | `EmployeeBenefitEnrollment : Activate` | `EnrollmentTransitionRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/cancel` | Membatalkan enrollment; alasan wajib | `EmployeeBenefitEnrollment : Cancel` | `EnrollmentCancelRequest` | `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |

**Kode status.** `200` berhasil. `201` enrollment dibuat. `400` isian tidak lengkap atau formatnya salah.
`403` pengguna tidak punya hak akses untuk tindakan ini. `404` enrollment tidak ditemukan. `409` data berubah
oleh petugas lain (`RowVersion` tidak cocok) atau transisi status tidak sah. `422` aturan bisnis dilanggar
(lihat `validation-matrix.md` `FIN-VAL-249`..`FIN-VAL-253`).

### R.1.1 DTO Enrollment

| Nama class | Jenis | Field |
|---|---|---|
| `CreateEmployeeBenefitEnrollmentRequest` | Create | `EmployeeId` (Guid, wajib), `BenefitPlanId` (Guid, wajib), `EnrollmentDate` (date, wajib), `EffectiveStartDate` (date, wajib), `EffectiveEndDate` (date, opsional), `Notes` (string(500), opsional) |
| `UpdateEmployeeBenefitEnrollmentRequest` | Update | Field `Create` kecuali `EmployeeId` dan `BenefitPlanId`; `RowVersion` (Guid, wajib) |
| `EnrollmentTransitionRequest` | Status | `RowVersion` (Guid, wajib), `Notes` (string(500), opsional) |
| `EnrollmentCancelRequest` | Status | `RowVersion` (Guid, wajib), `CancellationReason` (string(500), **wajib**) |
| `EmployeeBenefitEnrollmentListResponse` | Response | `Id`, `EnrollmentNumber`, `EmployeeId`, `EmployeeNumber`, `EmployeeName`, `BenefitPlanCode`, `BenefitPlanName`, `EnrollmentStatus`, `EffectiveStartDate`, `EffectiveEndDate`, `RemainingAmount`, `ActiveDependentCount` |
| `EmployeeBenefitEnrollmentResponse` | Response | Seluruh field `ListResponse` ditambah `CoverageType`, `CoverageLimitAmount`, `UsedAmount`, `MaximumDependents`, `RowVersion`, jejak pengajuan/persetujuan/aktivasi, dan `Dependents: List<EmployeeBenefitDependentResponse>` |
| `EmployeeBenefitSummaryResponse` | Response | `EmployeeId`, `HasActiveMedicalEnrollment`, `EnrollmentId`, `PlanName`, `CoverageType`, `Persons: List<BenefitPersonBalanceResponse>` |
| `BenefitPersonBalanceResponse` | Response | `BenefitPersonKind`, `BenefitPersonId`, `PersonName`, `RelationshipCode`, `LimitAmount`, `UsedAmount`, `RemainingAmount`, `Status` |
| `BenefitMovementResponse` | Response | `Id`, `MovementType`, `Amount`, `BalanceBefore`, `BalanceAfter`, `InvoiceNumber`, `OccurredAt`, `ReversesMovementId` |
| `EmployeeBenefitEnrollmentPagedQuery` | PagedQuery | `Search`, `EmployeeId`, `BenefitPlanId`, `EnrollmentStatus`, `PageNumber` (default 1), `PageSize` (default 10, maksimum 50) |
| `BenefitMovementPagedQuery` | PagedQuery | `MovementType`, `From`, `To`, `PageNumber`, `PageSize` |

---

## R.2 `[Tags("Corporate / Human Resource / Benefit Management / Employee Benefit Dependent")]`

Base URL: `api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments/{enrollmentId}/dependents`
Contract version: `FIN-API-1.10` — status `approved` (sisi pemilik Finance dan HR)

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `` | Daftar tanggungan pada satu enrollment | `EmployeeBenefitDependent : Read` | — | `ApiResponse<List<EmployeeBenefitDependentResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `` | Mendaftarkan satu anggota keluarga sebagai tanggungan (`Draft`) | `EmployeeBenefitDependent : Create` | `CreateEmployeeBenefitDependentRequest` | `ApiResponse<EmployeeBenefitDependentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/request-verification` | Mengajukan tanggungan untuk diverifikasi | `EmployeeBenefitDependent : Request` | `DependentTransitionRequest` | `ApiResponse<EmployeeBenefitDependentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/verify` | Memverifikasi tanggungan; menetapkan masa berlaku dan batas plafon | `EmployeeBenefitDependent : Verify` | `VerifyEmployeeBenefitDependentRequest` | `ApiResponse<EmployeeBenefitDependentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/reject` | Menolak tanggungan; alasan wajib | `EmployeeBenefitDependent : Reject` | `RejectEmployeeBenefitDependentRequest` | `ApiResponse<EmployeeBenefitDependentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/end` | Mengakhiri tanggungan yang sudah terverifikasi | `EmployeeBenefitDependent : End` | `EndEmployeeBenefitDependentRequest` | `ApiResponse<EmployeeBenefitDependentResponse>` | **Rencana (belum tersedia)** |

**Kode status.** Sama dengan `R.1`. `422` mencakup: anggota keluarga bukan milik pegawai itu, hubungan tidak dibolehkan
`CoverageType`, melebihi `MaximumDependents` (`FIN-VAL-251`..`FIN-VAL-253`).

| Nama class | Jenis | Field |
|---|---|---|
| `CreateEmployeeBenefitDependentRequest` | Create | `FamilyMemberId` (Guid, wajib), `Description` (string(500), opsional). **Tidak** menerima kode hubungan: diturunkan dari data keluarga (`INT-REG-HR-001` `R.1.1`) |
| `DependentTransitionRequest` | Status | `RowVersion` (Guid, wajib) |
| `VerifyEmployeeBenefitDependentRequest` | Status | `RowVersion` (Guid, wajib), `EffectiveStartDate` (date, wajib), `EffectiveEndDate` (date, opsional), `CoverageLimitAmount` (decimal, wajib, > 0), `VerificationNotes` (string(500), opsional) |
| `RejectEmployeeBenefitDependentRequest` | Status | `RowVersion` (Guid, wajib), `EligibilityReason` (string(500), **wajib**) |
| `EndEmployeeBenefitDependentRequest` | Status | `RowVersion` (Guid, wajib), `EffectiveEndDate` (date, wajib), `Reason` (string(500), **wajib**) |
| `EmployeeBenefitDependentResponse` | Response | `Id`, `FamilyMemberId`, `FullName`, `RelationshipCode`, `DependentStatus`, `IsEligible`, `IsCovered`, `EffectiveStartDate`, `EffectiveEndDate`, `LimitAmount`, `UsedAmount`, `RemainingAmount`, `VerifiedAt`, `RowVersion` |

---

## R.3 `[Tags("Health Services / Registration Management / Employee Benefit Lookup")]`

Base URL: `api/v1/health-services/registration-management/employee-benefit-lookups`
Contract version: `FIN-API-1.10` — status `approved` (sisi pemilik Finance dan HR)
Hak akses: `ControllerName = "EmployeeBenefitLookup"`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/employees` | Mencari pegawai aktif dengan NIP, NIK, atau nama (minimal 3 karakter, maksimum 20 hasil) | `EmployeeBenefitLookup : Read` | `?search=` | `ApiResponse<List<EmployeeLookupResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/employees/{employeeId}/family-members` | Daftar anggota keluarga aktif beserta status verifikasi tanggungan | `EmployeeBenefitLookup : Read` | — | `ApiResponse<List<FamilyMemberLookupResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/eligibility` | Memeriksa apakah orang itu layak memakai penjamin internal pada tanggal layanan | `EmployeeBenefitLookup : Read` | `?employeeId=&familyMemberId=&serviceDate=` | `ApiResponse<BenefitEligibilityResponse>` | **Rencana (belum tersedia)** |

**Kode status.** `200` berhasil (termasuk hasil "tidak layak", yang dijelaskan oleh `reasonCode`, bukan galat). `400`
kata kunci kurang dari 3 karakter atau `serviceDate` tidak valid. `403` tanpa hak akses. `503` data HR belum dapat
dibaca (`HR_UNAVAILABLE`); petugas diarahkan mengulang atau mendaftarkan sebagai Pasien Umum.

| Nama class | Jenis | Field |
|---|---|---|
| `EmployeeLookupResponse` | Response | `EmployeeId`, `EmployeeNumber`, `NationalIdMasked`, `FullName`, `OrganizationUnitName`, `HasActiveMedicalEnrollment` |
| `FamilyMemberLookupResponse` | Response | `FamilyMemberId`, `FullName`, `RelationshipCode`, `AgeYears`, `IdentityMasked`, `DependentVerification`, `CoveredByPlan` |
| `BenefitEligibilityResponse` | Response | `IsEligible`, `ReasonCode`, `Message`, `RelationshipCode`, `BenefitPersonKind`, `BenefitPersonId`, `EnrollmentId`, `PlanCode`, `PlanName`, `CoverageType`, `EffectiveStartDate`, `EffectiveEndDate`. **Tanpa saldo** |

---

## R.4 `[Tags("Health Services / Patient Management / Master Data / Patient Company Guarantor")]` — `Diperbarui`

Base URL: `api/v1/health-services/patient-management/master-data/patient-company-guarantors` (sudah ada)

Endpoint pembuatan dan perubahan kartu **sudah ada**. Yang bertambah adalah isi DTO. Perubahan ini berstatus
**`Rencana (belum tersedia)`**.

| Perubahan | Rincian |
|---|---|
| Request `Create`/`Update` | + `EmployeeId` (Guid, opsional), + `FamilyMemberId` (Guid, opsional). **Tidak ada** field kode hubungan: sistem mengisinya dari `PeriksaKelayakan` |
| Aturan | Bila kartu dibuat untuk penjamin internal ("RS Benefit"), `EmployeeId` **wajib** dan kelayakan harus `OK` (`FIN-VAL-259`). Kartu penjamin perusahaan biasa tidak berubah |
| Response | + `EmployeeId`, `FamilyMemberId`, `BenefitRelationship` (hanya-baca) |
| Kode `422` | Pesan mengikuti kode alasan `INT-REG-HR-001` `R.2.3` |

---

## R.5 `[Tags("Health Services / Billing Management / Billing / Finalizations")]` — `Diperbarui`

Base URL: `api/v1/health-services/billing-management/billing/finalizations` (sudah ada)

| Method | Path | Perubahan | Hak akses | Status |
|---|---|---|---|---|
| `GET` | `invoices/{invoiceId}/preview` | Response `FinalizationPreviewResponse` bertambah blok `EmployeeBenefitSplit` (tidak ada bila bukan kunjungan berpenjamin internal) | `BillingFinalization : Read` (tetap) | **Rencana (belum tersedia)** |
| `POST` | `invoices/{invoiceId}` | Request `FinalizeInvoiceRequest` bertambah `EmployeeReceivableChoiceAmount`; response `FinalizationResponse` bertambah `EmployeeBenefitSplit` | `BillingFinalization : Create` (tetap) | **Rencana (belum tersedia)** |
| `GET` | `{id}/handoffs`, `invoices/{invoiceId}/handoffs` | Response menampilkan baris `EMPLOYEE_BENEFIT` dan `DeferredPatientAmount` | `BillingFinalization : Read` (tetap) | **Rencana (belum tersedia)** |

| Nama class | Jenis | Field |
|---|---|---|
| `FinalizeInvoiceRequest` (bertambah) | Create | `EmployeeReceivableChoiceAmount` (decimal, opsional, bawaan 0, `>= 0`) — nominal `D` pada `INT-BIL-HR-001` `R.4.3`. `0` = lunas di kasir |
| `EmployeeBenefitSplitResponse` | Response | `IsEmployeeBenefitVisit`, `BenefitOwnerName`, `RelationshipCode`, `CoveredByRuleAmount` (`C`), `RemainingAllowanceAmount` (`S`), `RsBenefitAmount` (`P`), `ExcessOverAllowanceAmount` (`E`), `PatientPortionAmount` (`K`), `ChoiceAmount` (`D`), `EmployeeReceivableAmount` (`E + D`), `CashAtCashierAmount` (`K − D`), `IsUsable`, `BlockingReasonCode`, `BlockingMessage` |

**Seluruh angka dihitung backend.** Layar tidak boleh menghitung `P`, `E`, atau `E + D` sendiri
(`FIN-DEC-185`, kebijakan nol perhitungan finansial di klien).

**Kode status tambahan pada `POST`.** `409` plafon berubah oleh finalisasi lain dan hasil hitung ulang masih tidak
cukup, atau kunci pemakaian bentrok. `422` finalisasi ditahan karena data benefit belum dapat dipastikan (`FIN-VAL-264`),
nominal pilihan melebihi sisa tagihan pasien (`FIN-VAL-262`), atau kombinasi penjamin kedua (`FIN-VAL-265`).

---

## R.6 Finance — tidak ada endpoint baru

`POST /receivables/separation-notice` sudah didefinisikan pada `FIN-API-1.9` bagian `P.1` dan **belum ada di kode**
(pencarian `separation` pada `Areas/Corporate/FinanceManagement` nol hasil). Pekerjaannya ada pada `BE-FIN-113`
dan **tidak** diubah oleh revisi ini.

---

# AMENDMENT REVISI 20 — Jembatan Manual Potong Gaji, Master Peralihan, dan Dua Koreksi (`FIN-API-1.11`)

```yaml
contract_version: FIN-API-1.11
last_changed_in: Revisi 20 (13 Oktober 2026)
status: approved
approved_by: Pemilik Finance, HR, dan Billing (pengguna sesi); konfirmasi pemilik Registrasi belum turun
approved_at: 2026-10-13
input_revision: 00-interview-decisions.md (FIN-DEC-214..FIN-DEC-222)
input_hash: f60a8e3eb8241649   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 20
input_contracts: FIN-INTEGRATION-1.10 (draft)
```

Seluruh endpoint baru berstatus **`Rencana (belum tersedia)`**. Kolom **Hak akses** adalah satu-satunya pemetaan endpoint ke hak akses.

## S.1 `[Tags("Corporate / Finance Management / Receivable / Payroll Deduction Bridge")]`

Base URL: `api/v1/corporate/finance-management/payroll-deduction`
Contract version: `FIN-API-1.11` — status `approved`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/schedule` | Jadwal potongan satu periode beserta total | `FinancePayrollDeductionBatch : Read` | `?period=YYYY-MM` | `ApiResponse<DeductionScheduleResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/schedule/export/excel` | Ekspor jadwal ke Excel; berkas yang sama menjadi templat unggah hasil | `FinancePayrollDeductionBatch : Read` | `?period=YYYY-MM` | Berkas `.xlsx` | **Rencana (belum tersedia)** |
| `GET` | `/schedule/export/pdf` | Ekspor jadwal ke PDF untuk serah terima | `FinancePayrollDeductionBatch : Read` | `?period=YYYY-MM` | Berkas `.pdf` | **Rencana (belum tersedia)** |
| `GET` | `/batches` | Daftar batch hasil potongan berpaging | `FinancePayrollDeductionBatch : Read` | `DeductionBatchPagedQuery` | `ApiResponse<PagedResult<DeductionBatchListResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/batches/{id}` | Rincian batch beserta baris dan hasil validasinya | `FinancePayrollDeductionBatch : Read` | — | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches` | Mengunggah berkas hasil; membuat batch `DRAFT` dan memvalidasi tiap baris | `FinancePayrollDeductionBatch : Create` | `UploadDeductionBatchRequest` (multipart) | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches/{id}/submit` | Mengajukan batch dengan nomor dan bukti laporan penggajian | `FinancePayrollDeductionBatch : Submit` | `SubmitDeductionBatchRequest` | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches/{id}/approve` | Mengesahkan batch `REGULER` dan menerapkan seluruh baris dalam satu transaksi | `FinancePayrollDeductionBatch : Approve` | `DeductionBatchTransitionRequest` | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches/{id}/approve-correction` | Mengesahkan batch `KOREKSI` | `FinancePayrollDeductionBatch : ApproveCorrection` | `DeductionBatchTransitionRequest` | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches/{id}/reject` | Menolak batch yang diajukan; alasan wajib | `FinancePayrollDeductionBatch : Reject` | `RejectDeductionBatchRequest` | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/batches/{id}/cancel` | Membatalkan batch `DRAFT` atau `DIAJUKAN`; alasan wajib | `FinancePayrollDeductionBatch : Cancel` | `CancelDeductionBatchRequest` | `ApiResponse<DeductionBatchResponse>` | **Rencana (belum tersedia)** |

**Kode status.** `200` berhasil. `201` batch dibuat (termasuk bila ada baris tidak valid; rinciannya per baris). `400` berkas
tidak terbaca, kolom wajib hilang, atau periode tidak berformat `YYYY-MM`. `403` tanpa hak akses, atau pengaju mencoba
mengesahkan sendiri. `404` batch tidak ditemukan. `409` data berubah oleh petugas lain (`RowVersion`), transisi status tidak sah,
atau sudah ada batch `REGULER` aktif untuk periode itu. `422` aturan bisnis dilanggar (`FIN-VAL-272`..`288`), termasuk periode
yang sudah ditangani mesin.

### S.1.1 DTO

| Nama class | Jenis | Field |
|---|---|---|
| `DeductionScheduleResponse` | Response | `Period`, `PayrollPeriodId` (bila master periode payroll untuk bulan itu ada), `TotalDueAmount`, `RowCount`, `Rows: List<DeductionScheduleRowResponse>` |
| `DeductionScheduleRowResponse` | Response | `InstallmentId`, `InstallmentCode`, `EmployeeNumber`, `EmployeeName`, `OrganizationUnitName`, `ReceivableNumber`, `InstallmentNumber`, `ScheduledAmount`, `CarriedOverAmount`, `DueAmount` |
| `UploadDeductionBatchRequest` | Create | `File` (`IFormFile`, wajib, `.xlsx`/`.csv`, maksimal 2.000 baris), `Period` (string(7), wajib), `PayrollPeriodId` (Guid, wajib), `BatchType` (`REGULER`/`KOREKSI`, wajib), `ControlTotalAmount` (decimal, wajib, ≥ 0), `CorrectionReason` (string(500), wajib bila `KOREKSI`) |
| `SubmitDeductionBatchRequest` | Status | `RowVersion` (Guid, wajib), `PayrollReportNumber` (string(100), wajib), `ProofId` (Guid, wajib; hasil unggah bukti jenis `LAPORAN-PENGGAJIAN` lewat endpoint bukti transaksi yang sudah ada) |
| `DeductionBatchTransitionRequest` | Status | `RowVersion` (Guid, wajib), `Notes` (string(500), opsional) |
| `RejectDeductionBatchRequest` / `CancelDeductionBatchRequest` | Status | `RowVersion` (Guid, wajib), `Reason` (string(500), **wajib**) |
| `DeductionBatchListResponse` | Response | `Id`, `BatchNumber`, `Period`, `BatchType`, `Status`, `ControlTotalAmount`, `TotalDeductedAmount`, `TotalRows`, `InvalidRows`, `SubmittedAt`, `ApprovedAt` |
| `DeductionBatchResponse` | Response | Seluruh field `ListResponse` ditambah `PayrollPeriodId`, `PayrollReportNumber`, `ProofId`, `CorrectionReason`, `RejectionReason`, pelaku tiap langkah, `RowVersion`, `Items: List<DeductionBatchItemResponse>`, `MissingScheduledInstallments: List<DeductionScheduleRowResponse>` |
| `DeductionBatchItemResponse` | Response | `RowNumber`, `InstallmentCode`, `EmployeeNumber`, `EmployeeName`, `ResultStatus`, `DeductedAmount`, `DueAmount`, `PreviousDeductedAmount`, `DeltaAmount`, `ValidationStatus`, `ValidationMessage`, `AppliedAt` |
| `DeductionBatchPagedQuery` | PagedQuery | `Period`, `BatchType`, `Status`, `PageNumber` (bawaan 1), `PageSize` (bawaan 10, maksimal 50) |

## S.2 `[Tags("Corporate / Finance Management / Master Data / Payroll Deduction Cutover")]`

Base URL: `api/v1/corporate/finance-management/master-data/payroll-deduction-cutovers`
Contract version: `FIN-API-1.11` — status `approved`. Pola mengikuti `DirectPaymentThresholdController` (satu nilai aktif berversi).

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/current` | Nilai peralihan yang aktif (kosong bila jembatan masih berlaku untuk semua periode) | `PayrollDeductionCutover : Read` | — | `ApiResponse<PayrollDeductionCutoverResponse?>` | **Rencana (belum tersedia)** |
| `GET` | `` | Riwayat nilai peralihan | `PayrollDeductionCutover : Read` | — | `ApiResponse<List<PayrollDeductionCutoverResponse>>` | **Rencana (belum tersedia)** |
| `POST` | `` | Menetapkan periode pertama yang ditangani mesin; versi lama dinonaktifkan | `PayrollDeductionCutover : Create` | `SetPayrollDeductionCutoverRequest` | `ApiResponse<PayrollDeductionCutoverResponse>` | **Rencana (belum tersedia)** |

`SetPayrollDeductionCutoverRequest`: `AutomaticFromPeriod` (string(7), wajib), `ChangeReason` (string(500), wajib), `ExpectedRowVersion` (Guid, opsional).
`PayrollDeductionCutoverResponse`: `Id`, `AutomaticFromPeriod`, `ChangeReason`, `IsActive`, `CreatedBy`, `CreatedAt`, `RowVersion`.
**Kode status:** `422` bila periode mundur ke periode yang sudah punya batch manual `DISAHKAN` (`FIN-VAL-286`).

## S.3 `[Tags("Corporate / Finance Management / Receivable / Payroll Sync")]` — koreksi `FIN-API-1.9` §`P.1.1`

| Field | Semula | Menjadi |
|---|---|---|
| `SyncPayrollResultRequest.PayrollRunId` | Guid, wajib | Guid, **opsional** — sesuai kode (`PayrollResultRequest.PayrollRunId` `Guid?`) |
| Perilaku tambahan | — | Panggilan HTTP langsung **tanpa** `PayrollRunId` ditolak `422` (`FIN-VAL-287`); hasil manual hanya masuk lewat pengesahan batch `S.1`. Panggilan **dengan** `PayrollRunId` untuk periode sebelum peralihan ditolak `422` (`FIN-VAL-288`). **Rencana (belum tersedia)** |

## S.4 `[Tags("Health Services / Billing Management / Billing / Finalizations")]` — tambahan pada `R.5`

| Nama class | Perubahan |
|---|---|
| `FinalizeInvoiceRequest` | + `EmployeeReceivableConsentGivenBy` (string(200), opsional; **wajib** bila `EmployeeReceivableChoiceAmount` > 0 dan hubungan bukan `SELF`) |
| `EmployeeBenefitSplitResponse` | + `RequiresConsent` (bool) |
| Respons serah terima | + `DeferredConsentGivenBy` pada baris `EMPLOYEE_BENEFIT` |

**Kode status tambahan:** `422` nama pemberi persetujuan kosong padahal wajib (`FIN-VAL-289`). Status: **Rencana (belum tersedia)**.

## V. Revisi 22 (3 November 2026) — Benefit RS: Pengajuan, Persetujuan, Sinkronisasi Penjamin Pasien

```yaml
last_changed_in: FIN-API-1.12
status: approved
owner: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_by: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_at: 2026-11-03
input_revision: 00-interview-decisions.md FIN-DEC-231..257; 02-backend-architecture.md bagian V
compatibility: >
  Aditif. Tidak ada endpoint yang dihapus atau diganti namanya. Dua endpoint berubah PERILAKU (approve, activate)
  dan satu jalur validasi kunjungan menolak lebih banyak kasus. Field baru pada respons hanya ditambahkan.
traceability: FIN-DEC-233..256; FIN-DES-109..126; FR-FIN-261..271
```

Semua respons memakai pembungkus `ApiResponse<T>` (`ApiResponse<T>.Ok(data, pesan)` / `ApiResponse<object>.Fail(kode, pesan)`).

### V.1 `[Tags("Corporate / Human Resource / Benefit Management / Employee Benefit Enrollment")]`

Base URL: `api/v1/corporate/human-resource/benefit-management/employee-benefit-enrollments`
Contract version: `FIN-API-1.12` — status `draft`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `POST` | `/submit` | **Ajukan Benefit**: membuat enrollment langsung `Submitted` dalam satu transaksi (`FIN-DES-109`) | `EmployeeBenefitEnrollment : Create` | `CreateEmployeeBenefitEnrollmentRequest` (sama dengan `POST /`) | `201` `ApiResponse<EmployeeBenefitEnrollmentResponse>` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/approve` | Setujui; **mengaktifkan** di transaksi yang sama bila tanggal mulai sudah tiba (`FIN-DES-110`) | `EmployeeBenefitEnrollment : Approve` | `EnrollmentTransitionRequest` (`rowVersion`, `notes`) | `200` `ApiResponse<EmployeeBenefitEnrollmentResponse>` dengan `enrollmentStatus` `Active` atau `Approved`, plus `patientCardSync` | Sudah ada — **perilaku berubah (Rencana)** |
| `POST` | `/{id}/activate` | Aktifkan manual (cadangan penjadwal); **menolak** tanggal mulai di masa depan | `EmployeeBenefitEnrollment : Activate` | `EnrollmentTransitionRequest` | `200` `ApiResponse<EmployeeBenefitEnrollmentResponse>` | Sudah ada — **perilaku berubah (Rencana)** |
| `POST` | `/{id}/patient-card-sync` | **Sinkronkan ulang** kartu penjamin pasien (`FIN-DES-121`) | `EmployeeBenefitEnrollment : SyncPatientCard` | tanpa body | `200` `ApiResponse<PatientCardSyncSummaryResponse>` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar enrollment; **query baru** `patientCardSyncStatus`; **field baru** per baris | `EmployeeBenefitEnrollment : Read` | `EmployeeBenefitEnrollmentPagedQuery` | `200` `ApiResponse<PagedResult<EmployeeBenefitEnrollmentListResponse>>` | Sudah ada — **aditif (Rencana)** |
| `GET` | `/{id}` | Detail; **field baru** `patientCardSync`; `availableActions` dapat memuat `SyncPatientCard` | `EmployeeBenefitEnrollment : Read` | — | `200` `ApiResponse<EmployeeBenefitEnrollmentResponse>` | Sudah ada — **aditif (Rencana)** |

`POST /`, `PUT /{id}`, `POST /{id}/submit`, `POST /{id}/cancel` **tidak berubah** dan tetap melayani Draft lama.

**DTO baru/diubah**

| DTO | Jenis | Field |
|---|---|---|
| `PatientCardSyncSummaryResponse` (baru) | Response | `status` (`SYNCED`/`WAITING_PATIENT`/`ON_HOLD`/`FAILED_RETRYABLE`/`REVOKED`/`NOT_STARTED`), `reasonCode`, `reasonLabel` (teks Indonesia), `attemptCount`, `lastAttemptAt`, `nextAttemptAt`, `syncedAt`. **Tidak** memuat ID, nama, atau RM pasien |
| `EmployeeBenefitEnrollmentListResponse` (diubah) | Response | + `patientCardSyncStatus` (`string?`; `null` bila enrollment belum `Active`) |
| `EmployeeBenefitEnrollmentResponse` (diubah) | Response | + `patientCardSync` (`PatientCardSyncSummaryResponse?`) |
| `EmployeeBenefitEnrollmentPagedQuery` (diubah) | PagedQuery | + `patientCardSyncStatus` (`string?`) |

`NOT_STARTED` adalah nilai tampilan untuk enrollment `Active` yang belum punya catatan (misalnya diaktifkan sebelum
`ActivationCutoffUtc`); ia bukan nilai yang disimpan.

**Kode status dan artinya**

| Kode | Arti bagi pengguna |
|---|---|
| `201` | Pengajuan tersimpan dan langsung berstatus Diajukan |
| `200` | Persetujuan atau aktivasi berhasil; baca `enrollmentStatus` (Aktif atau Disetujui) dan `patientCardSync` |
| `400` | Tindakan tidak sah untuk status sekarang (misalnya menyetujui yang sudah Aktif; sinkronkan ulang yang belum Aktif) |
| `403` | Tidak punya hak akses tindakan ini |
| `404` | Enrollment tidak ditemukan |
| `409` | Data diubah petugas lain (`rowVersion` lama) atau sudah ada pengajuan terbuka pada plan yang sama |
| `422` | Isian tidak lolos aturan: penerima, plan, tanggal, dokter tamu, syarat aktivasi, atau aktivasi sebelum tanggal mulai |

Contoh respons `POST /{id}/approve` ketika tanggal mulai sudah tiba:

```json
{
  "success": true,
  "message": "Enrollment benefit disetujui dan diaktifkan.",
  "data": {
    "id": "a1b2…",
    "enrollmentNumber": "BEN000123",
    "enrollmentStatus": "Active",
    "rowVersion": "9f3c…",
    "patientCardSync": { "status": "SYNCED", "reasonCode": null, "reasonLabel": "Kartu terpasang", "attemptCount": 1 }
  }
}
```

### V.2 `[Tags("Health Services / Patient Management / Master Data / Patient Company Guarantor")]`

Base URL: `api/v1/health-services/patient-management/master-data/patient-company-guarantors`
Contract version: `FIN-API-1.12` — status `draft`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/`, `/kiosk`, `/admin` | Daftar kartu pasien; **field baru** status benefit hidup untuk kartu internal (`FIN-DES-119`) | `KioskRead` / `PatientCompanyGuarantor : Read` (tidak berubah) | Query sama | `200` `ApiResponse<PagedResult<PatientCompanyGuarantorResponse>>` | Sudah ada — **aditif (Rencana)** |
| `GET` | `/{id}`, `/admin/{id}` | Detail kartu; field baru yang sama | `PatientCompanyGuarantor : Read` | — | `200` `ApiResponse<PatientCompanyGuarantorDetailResponse>` | Sudah ada — **aditif (Rencana)** |
| `POST` | `/`, `/kiosk`, `/admin` | Daftarkan kartu. Untuk penjamin internal, Frontend **wajib** mengirim `benefitOwnerWorkforceProfileId` (dan `familyMemberId` bila keluarga). Pesan 422 per keadaan (`FIN-DES-124`) | Tidak berubah | `CreatePatientCompanyGuarantorRequest` (tidak berubah) | Tidak berubah | Sudah ada — **pesan berubah** |
| `POST` | `/internal-benefit-card` | Gunakan Benefit Karyawan saat registrasi. Kontrak tidak berubah; isi dipindah ke `InternalBenefitCardService` | `PatientCompanyGuarantor : CreateInternalBenefitCard` | `EnsureInternalBenefitCardRequest` | Tidak berubah | Sudah ada |

**Field baru pada `PatientCompanyGuarantorResponse` dan `PatientCompanyGuarantorDetailResponse`**

| Field | Tipe | Keterangan |
|---|---|---|
| `isEmployeeBenefitGuarantor` | `bool` | Penjamin kartu bertanda internal |
| `employeeBenefitStatus` | objek atau `null` | Hanya untuk kartu internal. `state` (`ACTIVE`, `NOT_YET_EFFECTIVE`, `ENDED`, `NOT_ACTIVE`, `NOT_ELIGIBLE`, `HR_UNAVAILABLE`, `NOT_LINKED`), `label` (Indonesia), `enrollmentNumber`, `planName`, `effectiveStartDate`, `effectiveEndDate`, `message`. Tidak memuat saldo plafon |

Contoh: kartu Rendy pada 2 November setelah benefit berakhir 31 Oktober →
`"employeeBenefitStatus": { "state": "ENDED", "label": "Kedaluwarsa", "enrollmentNumber": "BEN000123", "effectiveEndDate": "2026-10-31" }`.

### V.3 `[Tags("Health Services / Patient Management / Master Data / Employee Benefit Card Sync")]`

Base URL: `api/v1/health-services/patient-management/master-data/employee-benefit-card-syncs`
Contract version: `FIN-API-1.12` — status `draft`

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar kerja Registrasi (`FIN-DES-120`) | `EmployeeBenefitCardSync : Read` | `EmployeeBenefitCardSyncPagedQuery`: `status` (boleh lebih dari satu; bawaan `WAITING_PATIENT,ON_HOLD`), `search` (nomor enrollment, nama atau nomor staf pemilik), `pageNumber`, `pageSize` | `200` `ApiResponse<PagedResult<EmployeeBenefitCardSyncListResponse>>` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Jumlah per status | `EmployeeBenefitCardSync : Read` | — | `200` `ApiResponse<EmployeeBenefitCardSyncSummaryResponse>` | **Rencana (belum tersedia)** |

`EmployeeBenefitCardSyncListResponse`: `syncId`, `enrollmentId`, `enrollmentNumber`, `ownerName`, `ownerStaffNumber`,
`ownerType` (`EMPLOYEE`/`DOCTOR`), `planName`, `status`, `reasonCode`, `reasonLabel`, `attemptCount`, `lastAttemptAt`.
**Tidak** memuat data pasien. Kode `400` bila `status` tidak dikenal (`FIN-VAL-299`).

### V.4 Endpoint yang perilaku validasinya berubah (tanpa perubahan bentuk) — `S9`

| Tag | Base URL | Method dan path | Hak akses | Perubahan |
|---|---|---|---|---|
| `Health Services / Registration Management / Patient Encounter` | `api/v1/health-services/registration-management/patient-encounters` | `POST /admin`, `POST /`, `POST /kiosk` | `PatientEncounter : Create` / `KioskRead` (tidak berubah) | Kartu hasil sinkronisasi yang identitas pasiennya tidak lagi cocok ditolak. Envelope: **400** dengan pesan (`FIN-DES-126`, usulan; pemilik memilih) |
| `Health Services / Billing Management / Billing / Invoices` | `api/v1/health-services/billing-management/billing/invoices` | `PUT /{id}/payment-source` | `BillingInvoice : Update` (tidak berubah) | Sama; **422** dengan kode `PATIENT_IDENTITY_MISMATCH` (envelope jalur ini sudah 422) |
| `Health Services / Registration Management / Employee Benefit Lookup` | `api/v1/health-services/registration-management/employee-benefit-lookups` | `GET /workforce-profiles` | `EmployeeBenefitLookup : Read` (tidak berubah) | Dokter tamu dan SDM batal tidak lagi muncul (`FIN-DES-123`) |

Transfer rawat inap memakai jalur yang sama dengan ganti penanggung (`InitializeAdmissionAsync` → `SwitchPaymentSourceAsync`) sehingga ikut berubah tanpa endpoint baru.

## W. Revisi 23 (9 November 2026) — Penampung Data PO/GR dari BLM

```yaml
last_changed_in: Revisi 23 putaran 2 (9 November 2026)
status: approved   # 2026-11-09, pemilik (pengguna sesi), termasuk FIN-DES-141
input_revision: 00-interview-decisions.md (FIN-DEC-258..278); 02-backend-architecture.md bagian W
```

**Tidak ada endpoint baru.** Endpoint yang sudah ada mendapat perubahan **tambahan** berikut. Klien lama tidak terdampak
karena semua field baru boleh `null` atau bernilai bawaan, dan dokumen BLM belum ada sebelum integrasi.

### W.1 `[Tags("Corporate / Finance Management / Purchasing / Goods Receipt")]` — base URL `api/v1/corporate/finance-management/purchasing/goods-receipts`

| Method | Path | Perubahan | Hak akses | Kode status |
|---|---|---|---|---|
| `POST` | `/` | Ditolak bila PO bertanda `BLM` (`FIN-VAL-315`) | Tetap (`[AccessPermission("FinanceGoodsReceipt", "Create")]`) | Tambahan **409** `PURCHASING_EXTERNAL_DOCUMENT` |
| `PUT` | `/{id}` | Ditolak bila GR bertanda `BLM` | Tetap (`"FinanceGoodsReceipt", "Update"`) | Tambahan **409** |
| `POST` | `/{id}/cancel` | Ditolak bila GR bertanda `BLM` | Tetap (`"FinanceGoodsReceipt", "Cancel"`) | Tambahan **409** |
| `GET` | `/`, `/{id}`, `/{id}/document-trail` | Respons: `sourceSystem`; item: `conditionCode`, `sourceQuantity`, `sourceUomCode`, `quantityPerBaseUnit`, `baseUomCode`, `baseQuantity`, `acceptedBaseQuantity` (semua `null` untuk GR lama) | Tetap | Tetap |

Path relatif terhadap base URL `FinanceGoodsReceiptsController` (`VERIFIED`).

**Contoh respons 409:**

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Penerimaan barang untuk PO dari BLM dicatat di BLM. Perubahan dan pembatalannya juga dilakukan dari BLM.",
  "data": null,
  "errors": { "code": "PURCHASING_EXTERNAL_DOCUMENT" },
  "timestamp": "2026-11-10T10:15:00"
}
```

Bentuk di atas adalah `ApiResponse<T>` standar yang dipakai semua endpoint: kode galat ada di `errors.code`, bukan di
tingkat atas. Klien membaca `message` untuk ditampilkan dan `errors.code` bila perlu bercabang. Contoh sebelumnya
(`code` di tingkat atas) **dikoreksi** pada 10 November 2026 atas keputusan pemilik (`FIN-DEC-292`); ini koreksi contoh,
bukan perubahan perilaku, sehingga versi `FIN-API-1.13` tidak dinaikkan.

### W.2 `[Tags("Corporate / Finance Management / Purchasing / Purchase Order")]` — base URL `api/v1/corporate/finance-management/purchasing/purchase-orders`

| Method | Path | Perubahan | Kode status |
|---|---|---|---|
| `GET` | `/`, `/{id}` | Respons: `sourceSystem` (bawaan `QUILVIAN`) | Tetap |

### W.3 Jejak dokumen (`ItemProgress`)

`PurchasingTrailItemProgress` mendapat `sourceSystem`, `baseUomCode`, `orderedBaseQuantity`, `physicalBaseQuantity`,
`acceptedBaseQuantity`, `pendingInspectionBaseQuantity`, `damagedBaseQuantity`, `remainingBaseQuantity`,
`isConversionResolved`. Untuk PO lama semuanya `null` kecuali `sourceSystem = "QUILVIAN"`; `orderedQuantity`,
`receivedQuantity`, `remainingQuantity` lama tetap ada dan tetap terisi.

Endpoint penerima kiriman BLM, endpoint pemetaan supplier, dan endpoint konflik dirancang di slice integrasi.


---

## X. Revisi 24 (3 Desember 2026) — Utang dan pembayaran jasa tenaga medis, potongan pajak ber-DPP

Status `draft`. Desain: `02-backend-architecture.md` bagian X (`FIN-DES-143`..`150`).

`last_changed_in`: `FIN-API-1.14` · status `draft`.

### Corporate / Finance Management / Medical Service Payable

Base URL `/api/v1/corporate/finance-management/medical-service-payables` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar utang jasa medis | `[AccessPermission("FinanceMedicalServicePayable", "Read")]` | `periodCode`, `payeeReferenceId`, `status`, `search`, `pageNumber`, `pageSize` | `PagedResult<MedicalServicePayableListItem>`: nomor, periode, nama penerima tersamar sesuai hak, nilai, dibayar, sisa, status | 200, 403 |
| `GET` | `/{id}` | Detail: item, mutasi, pembayaran | `FinanceMedicalServicePayable:Read` | — | `MedicalServicePayableDetail` | 200, 403, 404 |
| `GET` | `/intake-status` | Jumlah penyerahan Medical Fee yang menunggu diterima | `FinanceMedicalServicePayable:Read` | — | `pendingCount`, `pendingAmount`, `workerEnabled`, `lastRunAt` | 200 |
| `POST` | `/intake` | Ambil Penyerahan sekarang | `[AccessPermission("FinanceMedicalServicePayable", "Intake")]` | `maxCount` (1–500, bawaan 200) | `acceptedCount`, `failedCount`, `skippedCount`, `items[]` (nomor jasa, hasil, alasan) | 200, 403 |

### Corporate / Finance Management / Payment

| Method | Path | Perubahan | Hak akses | Keadaan |
|---|---|---|---|---|
| `POST` | `/api/v1/corporate/finance-management/payments` | `paymentType = MEDICAL_SERVICE` diterima; alokasi `payableType = MEDICAL_SERVICE`; baris potongan pajak sistem dibuat server; klien tidak boleh mengirim baris ber-`isSystemCalculated`; baris pajak ketik wajib `taxBaseAmount`, `taxRatePercent` | `FinancePayment:Create` | Diperbarui |
| `PUT` | `/payments/{id}` | Sama; PPh 21 sistem dihitung ulang | `FinancePayment:Update` | Diperbarui |
| `POST` | `/payments/{id}/submit`, `/approve` | Dihitung ulang saat diajukan; **dibekukan** saat disetujui | Tidak berubah | Diperbarui |
| `POST` | `/payments/{id}/mark-paid` | Untuk `MEDICAL_SERVICE`: utang + mutasi + kejadian `PEMBAYARAN-HUTANG-DOKTER`; masa pajak diisi | `FinancePayment:MarkPaid` | Diperbarui |
| `POST` | `/payments/medical-service-tax-preview` | Menghitung PPh 21 tanpa menyimpan, untuk layar | `[AccessPermission("FinancePayment", "Create")]` | **Rencana (belum tersedia)** |
| `POST` | `/payments/{id}/tax-deductions/{deductionId}/correction` | Koreksi Potongan Pajak | `[AccessPermission("FinancePayment", "CorrectTax")]` | **Rencana (belum tersedia)** |

**Request pratinjau:** `payeeType`, `payeeReferenceId`, `allocations[]` (`payableId`, `amount`), `calculationDate` (opsional).
**Response:** `grossAmount`, `taxBaseAmount`, `taxAmount`, `effectiveRatePercent`, `policyVersion`, `method`, `issues[]`.
Kode: 200; 422 bila data pajak penerima tidak ada (`FIN_PAYEE_TAX_PROFILE_MISSING`) atau kebijakan belum memuat formula bukan pegawai (`FIN_TAX_POLICY_INCOMPLETE`).

**Request koreksi:** `mode` (`RECALCULATE` untuk baris sistem, `MANUAL` untuk baris ketik), `taxBaseAmount`, `taxRatePercent`, `amount` (hanya `MANUAL`), `reason` (10–500), `expectedRowVersion`.
**Response:** detail pembayaran dengan baris asli (bertanda dikoreksi), pembalik, dan pengganti, ditambah `differenceAmount` (positif = kelebihan potong).
Kode: 200; 400 isian tidak sah; 403; 404; 409 sudah dikoreksi atau data berubah; 422 pembayaran belum `PAID` atau baris bukan pajak.

**Contoh koreksi:** baris PPh 21 sistem Rp 450.000 dihitung saat dr. Budi tercatat tanpa NPWP; HR memperbaiki status
NPWP; petugas mengoreksi dengan `RECALCULATE` → pembalik Rp 450.000, pengganti Rp 375.000, `differenceAmount` Rp 75.000.

## Y. Revisi 25 (9 Desember 2026) — Register setoran pajak

Status `approved` (Yasmin, 9 Desember 2026; `blueprint-manifest.md` Revisi 25). Desain: `02-backend-architecture.md` bagian Y (`FIN-DES-151`..`159`).

`last_changed_in`: `FIN-API-1.15` · status `approved` (Yasmin, 9 Desember 2026). Dampak kompatibilitas: **nol** — seluruhnya endpoint baru.

### Corporate / Finance Management / Tax Deposit

`[Tags("Corporate / Finance Management / Tax Deposit")]` · Base URL `/api/v1/corporate/finance-management/tax-deposits` —
**Rencana (belum tersedia)**. Arketipe: transaksi ber-lifecycle (catat → batal); tanpa `PUT`, `PATCH /status`, `DELETE`,
dan tanpa `GET /options` generik.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar setoran | `[AccessPermission("FinanceTaxDeposit", "Read")]` | Query: `periodCode` (`YYYY-MM`), `depositTaxType`, `status` (`ACTIVE`, `CANCELLED`, `ALL`; bawaan `ALL`), `search` (nomor setoran atau NTPN), `pageNumber`, `pageSize` | `PagedResult<TaxDepositListItem>` | 200, 400, 403 |
| `GET` | `/{id}` | Detail setoran | `[AccessPermission("FinanceTaxDeposit", "Read")]` | — | `TaxDepositDetail` | 200, 403, 404 |
| `POST` | `/` | Catat setoran | `[AccessPermission("FinanceTaxDeposit", "Create")]` | `CreateTaxDepositRequest` | `TaxDepositDetail` | 201, 400, 403, 409, 422 |
| `POST` | `/{id}/cancel` | Batalkan setoran | `[AccessPermission("FinanceTaxDeposit", "Cancel")]` | `CancelTaxDepositRequest` | `TaxDepositDetail` | 200, 400, 403, 404, 409 |
| `GET` | `/period-summary` | Ringkasan masa: total per jenis dari seluruh modul, status turunan, pembanding PPN | `[AccessPermission("FinanceTaxDeposit", "Read")]` | Query: `periodCode` (wajib) | `TaxPeriodSummaryResponse` | 200, 400, 403, 409 |
| `GET` | `/source-bank-account-options` | Pilihan rekening bank sumber (aktif) untuk form catat | `[AccessPermission("FinanceTaxDeposit", "Create")]` | Query: `search` | `List<TaxSourceBankAccountOption>` | 200, 403 |

**Atribut controller.** `[AccessController("CORPORATE_FINANCE_MANAGEMENT_TAX_DEPOSIT", "Corporate Finance Management Tax
Deposit", "Tax Deposit", AreaName = "Corporate", ControllerName = "FinanceTaxDeposit", Description = "Register setoran pajak
— catat, batalkan, ringkasan masa", SortOrder = <nomor bebas berikutnya, ditetapkan builder>)]`. Action:
`[AccessAction("Read", "Read Tax Deposit", AccessType = AccessTypes.Read)]`, `[AccessAction("Create", "Create Tax
Deposit", AccessType = AccessTypes.Create)]`, `[AccessAction("Cancel", "Cancel Tax Deposit", AccessType =
AccessTypes.Update)]` — argumen pertama `[AccessPermission]` selalu `FinanceTaxDeposit`.

**`CreateTaxDepositRequest`**

| Field | Tipe | Wajib | Aturan |
|---|---|:---:|---|
| `depositTaxType` | `string` | Ya | Salah satu delapan kode (`FIN-VAL-331`) |
| `periodCode` | `string` | Ya | `YYYY-MM` (`FIN-VAL-332`) |
| `depositDate` | `string` (`YYYY-MM-DD`) | Ya | ≥ hari pertama masa, ≤ hari ini WIB (`FIN-VAL-333`, `334`) |
| `ntpn` | `string` | Ya | 16 huruf/angka; spasi dibuang, huruf dibesarkan (`FIN-VAL-335`) |
| `amount` | `number` | Ya | > 0, tanpa sen (`FIN-VAL-336`) |
| `sourceBankAccountId` | `uuid` | Ya | Rekening aktif (`FIN-VAL-337`) |
| `notes` | `string` | Tidak | ≤ 500 (`FIN-VAL-343`) |

Badan hukum **tidak** dikirim klien; server mengisinya dari badan hukum utama.

**`CancelTaxDepositRequest`:** `reason` (10–500, `FIN-VAL-340`), `expectedRowVersion` (`uuid`, `FIN-VAL-342`).

**`TaxDepositListItem`:** `id`, `depositNumber`, `depositTaxType`, `depositTaxTypeLabel`, `periodCode`, `depositDate`,
`ntpn`, `amount`, `sourceBankAccountLabel` (nama bank + empat digit terakhir rekening), `status` (`ACTIVE`/`CANCELLED`),
`createdAt`, `createdByName`.

**`TaxDepositDetail`:** semua field daftar + `legalEntityName`, `notes`, `cancelReason`, `cancelledAt`, `cancelledByName`,
`rowVersion`.

**`TaxPeriodSummaryResponse`**

| Field | Isi |
|---|---|
| `periodCode`, `legalEntityName`, `generatedAt` | Kepala ringkasan |
| `readWindow` | `fromPeriodCode`, `toPeriodCode` — bulan pembukuan yang dibaca (`FIN-DES-156` butir 3) |
| `taxTypes[]` | Satu per jenis setoran selain PPN: `depositTaxType`, `label`, `interfaceTaxType`, `totalTaxAmount` (`null` bila tidak dapat dihitung), `totalEmptyReason`, `sources[]` (`sourceModule`, `sourceName`, `available`, `unavailableReason`, `taxAmount`), `activeDepositAmount`, `activeDepositCount`, `depositStatus` (`NOT_DEPOSITED`/`PARTIALLY_DEPOSITED`/`DEPOSITED`/`null`), `depositStatusEmptyReason`, `latestDepositDate`, `latestNtpn` |
| `vat` | `outputVatAmount` (PPN Keluaran), `inputVatAmount` (PPN Masukan), `netVatAmount` (Keluaran − Masukan; negatif = lebih bayar), `activeDepositAmount`, `sources[]`, `emptyReason` bila salah satu sumber tidak tersedia. **Tanpa** status setor (`FIN-DEC-306`) |

Pemetaan status ke Lampiran A: `NOT_DEPOSITED` = 1, `PARTIALLY_DEPOSITED` = 2, `DEPOSITED` = 3.

**Contoh respons (dipotong).**

```json
{
  "periodCode": "2027-08",
  "readWindow": { "fromPeriodCode": "2027-08", "toPeriodCode": "2027-10" },
  "taxTypes": [
    { "depositTaxType": "PPH21", "label": "PPh 21", "interfaceTaxType": 1, "totalTaxAmount": 15000000,
      "sources": [
        { "sourceModule": "Payroll", "available": true, "taxAmount": 13000000 },
        { "sourceModule": "Finance", "available": true, "taxAmount": 2000000 } ],
      "activeDepositAmount": 15000000, "depositStatus": "DEPOSITED",
      "latestDepositDate": "2027-09-10", "latestNtpn": "0A1B2C3D4E5F6G7H" }
  ],
  "vat": { "outputVatAmount": 40000000, "inputVatAmount": 25000000, "netVatAmount": 15000000,
           "activeDepositAmount": 15000000 }
}
```

**Kode galat.** 400 isian tidak sah (pesan per field dari `FIN-VAL-331`..`336`, `340`, `343`, `345`); 403 tanpa hak akses; 404
setoran tidak ada; 409 badan hukum utama tidak tepat satu (`FIN-VAL-338`), NTPN ganda (`FIN-VAL-339`), sudah dibatalkan
(`FIN-VAL-341`), data berubah (`FIN-VAL-342`); 422 rekening sumber tidak aktif (`FIN-VAL-337`).

### Antarmuka dalam proses (bukan HTTP)

| Interface | Implementasi | Kontrak |
|---|---|---|
| `IAccTaxDepositSource` | `FinanceTaxDepositSource` (**Baru**) | Lampiran A 14.4; `FIN-DES-157` |
| `IAccTaxTransactionSource` | `FinanceTaxTransactionSource` (**Diperbarui**, lahir di `BE-FIN-156`) | Lampiran A 14.3, 14.7; `FIN-DES-158` |
