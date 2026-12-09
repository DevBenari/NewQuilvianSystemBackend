# Matriks Hak Akses dan Audit — Finance Management

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.10` |
| `last_changed_in` (1.10) | `FIN-PERM-1.10` — AMENDMENT REVISI 18, 6 Oktober 2026 (bagian P: hak akses sinkronisasi payroll HR dan migrasi batch NIP). Status **`draft`** |
| `last_changed_in` | `FIN-PERM-1.9` — AMENDMENT REVISI 17, 5 Oktober 2026 (bagian O: hak akses perjanjian angsuran dan pelunasan internal). Status `approved` (Yasmin, 5 Oktober 2026) |
| Status | `approved` — Revisi 1.10 disetujui pemilik (Yasmin) 6 Oktober 2026 |
| Owner | Security Owner bersama Yasmin (Product/Domain Owner Finance) |
| `approved_by` / `approved_at` | Yasmin / 2026-10-06 (untuk `1.10`) |
| Input revision | `00-interview-decisions.md` — `FIN-DEC-183`..`202`, `02-backend-architecture.md` bagian P |
| Dampak kompatibilitas | **Aditif.** Menambahkan dua konfigurasi AccessController baru (`CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_PAYROLL_SYNC` dan `CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_MIGRATION`) |

String `[AccessPermission(...)]` ditulis apa adanya agar implementer menyalin, bukan
menerjemahkan. Kolom "Dicatat logger" mengikuti konvensi project: `GET` tidak dicatat.

---

## 1. Daftar Resource baru

| Resource | Cakupan |
|---|---|
| `FinanceBillingIntake` | Pemantauan dan pengolahan fakta dari Billing |
| `FinanceReceivable` | Piutang, dokumen klaim, koreksi, penghapusan |
| `FinanceReceipt` | Penerimaan dan alokasinya |
| `FinanceSupplierPayable` | Utang supplier |
| `FinanceDoctorPayable` | Utang jasa medis dokter |
| `FinancePayment` | Pembayaran keluar |
| `FinanceBankDeposit` | Setoran bank |
| `FinanceDailyCash` | Posisi kas harian |
| `FinanceBank`, `FinanceBankAccount`, `FinanceCurrency` | Data induk Finance |
| `FinanceAccountingEvent` | Pemantauan kejadian ke Accounting |

Dua Resource yang **sudah ada** dan tidak diubah: `PettyCashBudget` dan `PettyCashCategory`.

---

## 2. Billing Intake

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /billing-intake` | `FinanceBillingIntake` | `Read` | `[AccessPermission("FinanceBillingIntake", "Read")]` | Tidak |
| `GET /billing-intake/{id}` | `FinanceBillingIntake` | `Read` | `[AccessPermission("FinanceBillingIntake", "Read")]` | Tidak |
| `GET /billing-intake/summary` | `FinanceBillingIntake` | `Read` | `[AccessPermission("FinanceBillingIntake", "Read")]` | Tidak |
| `POST /billing-intake/consume` | `FinanceBillingIntake` | `Consume` | `[AccessPermission("FinanceBillingIntake", "Consume")]` | Ya |
| `POST /billing-intake/{id}/retry` | `FinanceBillingIntake` | `Consume` | `[AccessPermission("FinanceBillingIntake", "Consume")]` | Ya |

## 3. Piutang

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /receivables` | `FinanceReceivable` | `Read` | `[AccessPermission("FinanceReceivable", "Read")]` | Tidak |
| `GET /receivables/{id}` | `FinanceReceivable` | `Read` | `[AccessPermission("FinanceReceivable", "Read")]` | Tidak |
| `GET /receivables/summary` | `FinanceReceivable` | `Read` | `[AccessPermission("FinanceReceivable", "Read")]` | Tidak |
| `GET /receivables/aging` | `FinanceReceivable` | `Read` | `[AccessPermission("FinanceReceivable", "Read")]` | Tidak |
| `GET /receivables/filters/metadata` | `FinanceReceivable` | `Read` | `[AccessPermission("FinanceReceivable", "Read")]` | Tidak |
| `PATCH /receivables/{id}/claim-status` | `FinanceReceivable` | `Update` | `[AccessPermission("FinanceReceivable", "Update")]` | Ya |
| `POST /receivables/{id}/documents` | `FinanceReceivable` | `Update` | `[AccessPermission("FinanceReceivable", "Update")]` | Ya |
| `PATCH /receivables/{id}/documents/{documentId}` | `FinanceReceivable` | `Update` | `[AccessPermission("FinanceReceivable", "Update")]` | Ya |
| `POST /receivables/{id}/adjustments` | `FinanceReceivable` | `RequestAdjustment` | `[AccessPermission("FinanceReceivable", "RequestAdjustment")]` | Ya |
| `POST /receivables/adjustments/{id}/approve` | `FinanceReceivable` | `ApproveAdjustment` | `[AccessPermission("FinanceReceivable", "ApproveAdjustment")]` | Ya |
| `POST /receivables/adjustments/{id}/reject` | `FinanceReceivable` | `ApproveAdjustment` | `[AccessPermission("FinanceReceivable", "ApproveAdjustment")]` | Ya |
| `POST /receivables/{id}/write-offs` | `FinanceReceivable` | `RequestWriteOff` | `[AccessPermission("FinanceReceivable", "RequestWriteOff")]` | Ya |
| `POST /receivables/write-offs/{id}/approve` | `FinanceReceivable` | `ApproveWriteOff` | `[AccessPermission("FinanceReceivable", "ApproveWriteOff")]` | Ya |
| `POST /receivables/write-offs/{id}/reject` | `FinanceReceivable` | `ApproveWriteOff` | `[AccessPermission("FinanceReceivable", "ApproveWriteOff")]` | Ya |

**Pemisahan `Request*` dan `Approve*` bukan hiasan.** Inilah wujud teknis `FIN-DEC-012`: hak
mengajukan dan hak menyetujui adalah dua butir berbeda, sehingga peran yang hanya boleh
mengajukan tidak dapat sekaligus menyetujui. Pemisahan ini bekerja bersama pemeriksaan
"pengaju ≠ penyetuju" di service dan check constraint di database — tiga lapis untuk satu
aturan.

## 4. Penerimaan

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /receipts` | `FinanceReceipt` | `Read` | `[AccessPermission("FinanceReceipt", "Read")]` | Tidak |
| `GET /receipts/{id}` | `FinanceReceipt` | `Read` | `[AccessPermission("FinanceReceipt", "Read")]` | Tidak |
| `GET /receipts/register` | `FinanceReceipt` | `Read` | `[AccessPermission("FinanceReceipt", "Read")]` | Tidak |
| `GET /receipts/shift-reconciliation` | `FinanceReceipt` | `Read` | `[AccessPermission("FinanceReceipt", "Read")]` | Tidak |
| `POST /receipts` | `FinanceReceipt` | `Create` | `[AccessPermission("FinanceReceipt", "Create")]` | Ya |
| `POST /receipts/{id}/allocations` | `FinanceReceipt` | `Allocate` | `[AccessPermission("FinanceReceipt", "Allocate")]` | Ya |
| `POST /receipts/{id}/allocations/{allocationId}/reverse` | `FinanceReceipt` | `Allocate` | `[AccessPermission("FinanceReceipt", "Allocate")]` | Ya |
| `POST /receipts/{id}/reverse` | `FinanceReceipt` | `Reverse` | `[AccessPermission("FinanceReceipt", "Reverse")]` | Ya |

## 5. Utang

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /supplier-payables` | `FinanceSupplierPayable` | `Read` | `[AccessPermission("FinanceSupplierPayable", "Read")]` | Tidak |
| `GET /supplier-payables/{id}` | `FinanceSupplierPayable` | `Read` | `[AccessPermission("FinanceSupplierPayable", "Read")]` | Tidak |
| `GET /supplier-payables/aging` | `FinanceSupplierPayable` | `Read` | `[AccessPermission("FinanceSupplierPayable", "Read")]` | Tidak |
| `POST /supplier-payables` | `FinanceSupplierPayable` | `Create` | `[AccessPermission("FinanceSupplierPayable", "Create")]` | Ya |
| `PUT /supplier-payables/{id}` | `FinanceSupplierPayable` | `Update` | `[AccessPermission("FinanceSupplierPayable", "Update")]` | Ya |
| `POST /supplier-payables/{id}/adjustments` | `FinanceSupplierPayable` | `RequestAdjustment` | `[AccessPermission("FinanceSupplierPayable", "RequestAdjustment")]` | Ya |
| `POST /supplier-payables/adjustments/{id}/approve` | `FinanceSupplierPayable` | `ApproveAdjustment` | `[AccessPermission("FinanceSupplierPayable", "ApproveAdjustment")]` | Ya |
| `GET /doctor-payables` | `FinanceDoctorPayable` | `Read` | `[AccessPermission("FinanceDoctorPayable", "Read")]` | Tidak |
| `GET /doctor-payables/{id}` | `FinanceDoctorPayable` | `Read` | `[AccessPermission("FinanceDoctorPayable", "Read")]` | Tidak |
| `GET /doctor-payables/unpaid-summary` | `FinanceDoctorPayable` | `Read` | `[AccessPermission("FinanceDoctorPayable", "Read")]` | Tidak |
| `POST /doctor-payables/recognize` | `FinanceDoctorPayable` | `Create` | `[AccessPermission("FinanceDoctorPayable", "Create")]` | Ya |
| `POST /doctor-payables/{id}/adjustments` | `FinanceDoctorPayable` | `RequestAdjustment` | `[AccessPermission("FinanceDoctorPayable", "RequestAdjustment")]` | Ya |
| `POST /doctor-payables/adjustments/{id}/approve` | `FinanceDoctorPayable` | `ApproveAdjustment` | `[AccessPermission("FinanceDoctorPayable", "ApproveAdjustment")]` | Ya |

## 6. Pembayaran keluar

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /payments` | `FinancePayment` | `Read` | `[AccessPermission("FinancePayment", "Read")]` | Tidak |
| `GET /payments/{id}` | `FinancePayment` | `Read` | `[AccessPermission("FinancePayment", "Read")]` | Tidak |
| `POST /payments` | `FinancePayment` | `Create` | `[AccessPermission("FinancePayment", "Create")]` | Ya |
| `PUT /payments/{id}` | `FinancePayment` | `Update` | `[AccessPermission("FinancePayment", "Update")]` | Ya |
| `POST /payments/{id}/submit` | `FinancePayment` | `Submit` | `[AccessPermission("FinancePayment", "Submit")]` | Ya |
| `POST /payments/{id}/approve` | `FinancePayment` | `Approve` | `[AccessPermission("FinancePayment", "Approve")]` | Ya |
| `POST /payments/{id}/reject` | `FinancePayment` | `Approve` | `[AccessPermission("FinancePayment", "Approve")]` | Ya |
| `POST /payments/{id}/mark-paid` | `FinancePayment` | `MarkPaid` | `[AccessPermission("FinancePayment", "MarkPaid")]` | Ya |
| `POST /payments/{id}/cancel` | `FinancePayment` | `Cancel` | `[AccessPermission("FinancePayment", "Cancel")]` | Ya |

`MarkPaid` sengaja dipisah dari `Approve`. Menyetujui pembayaran dan menyatakan uangnya sudah
benar-benar keluar adalah dua tanggung jawab berbeda: yang pertama milik penyetuju keuangan,
yang kedua milik Treasury yang memegang bukti transfer.

## 7. Kas

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /bank-deposits` | `FinanceBankDeposit` | `Read` | `[AccessPermission("FinanceBankDeposit", "Read")]` | Tidak |
| `GET /bank-deposits/{id}` | `FinanceBankDeposit` | `Read` | `[AccessPermission("FinanceBankDeposit", "Read")]` | Tidak |
| `GET /bank-deposits/available-balance` | `FinanceBankDeposit` | `Read` | `[AccessPermission("FinanceBankDeposit", "Read")]` | Tidak |
| `POST /bank-deposits` | `FinanceBankDeposit` | `Create` | `[AccessPermission("FinanceBankDeposit", "Create")]` | Ya |
| `POST /bank-deposits/{id}/post` | `FinanceBankDeposit` | `Post` | `[AccessPermission("FinanceBankDeposit", "Post")]` | Ya |
| `POST /bank-deposits/{id}/verify` | `FinanceBankDeposit` | `Verify` | `[AccessPermission("FinanceBankDeposit", "Verify")]` | Ya |
| `POST /bank-deposits/{id}/cancel` | `FinanceBankDeposit` | `Cancel` | `[AccessPermission("FinanceBankDeposit", "Cancel")]` | Ya |
| `GET /daily-cash/current` | `FinanceDailyCash` | `Read` | `[AccessPermission("FinanceDailyCash", "Read")]` | Tidak |
| `GET /daily-cash` | `FinanceDailyCash` | `Read` | `[AccessPermission("FinanceDailyCash", "Read")]` | Tidak |
| `GET /daily-cash/{cashDate}/breakdown` | `FinanceDailyCash` | `Read` | `[AccessPermission("FinanceDailyCash", "Read")]` | Tidak |
| `POST /daily-cash/{cashDate}/close` | `FinanceDailyCash` | `Close` | `[AccessPermission("FinanceDailyCash", "Close")]` | Ya |

## 8. Data induk

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /master-data/banks` dan `/options` dan `/{id}` | `FinanceBank` | `Read` | `[AccessPermission("FinanceBank", "Read")]` | Tidak |
| `POST /master-data/banks` | `FinanceBank` | `Create` | `[AccessPermission("FinanceBank", "Create")]` | Ya |
| `PUT /master-data/banks/{id}` | `FinanceBank` | `Update` | `[AccessPermission("FinanceBank", "Update")]` | Ya |
| `PATCH /master-data/banks/{id}/status` | `FinanceBank` | `Update` | `[AccessPermission("FinanceBank", "Update")]` | Ya |
| `DELETE /master-data/banks/{id}` | `FinanceBank` | `Delete` | `[AccessPermission("FinanceBank", "Delete")]` | Ya |
| `GET /master-data/bank-accounts` dan `/options` dan `/{id}` | `FinanceBankAccount` | `Read` | `[AccessPermission("FinanceBankAccount", "Read")]` | Tidak |
| `POST /master-data/bank-accounts` | `FinanceBankAccount` | `Create` | `[AccessPermission("FinanceBankAccount", "Create")]` | Ya |
| `PUT /master-data/bank-accounts/{id}` | `FinanceBankAccount` | `Update` | `[AccessPermission("FinanceBankAccount", "Update")]` | Ya |
| `PATCH /master-data/bank-accounts/{id}/status` | `FinanceBankAccount` | `Update` | `[AccessPermission("FinanceBankAccount", "Update")]` | Ya |
| `GET /master-data/currencies` dan turunannya | `FinanceCurrency` | `Read` | `[AccessPermission("FinanceCurrency", "Read")]` | Tidak |
| `POST /master-data/currencies` dan `/{id}/exchange-rates` | `FinanceCurrency` | `Create` | `[AccessPermission("FinanceCurrency", "Create")]` | Ya |
| `PUT /master-data/currencies/{id}` | `FinanceCurrency` | `Update` | `[AccessPermission("FinanceCurrency", "Update")]` | Ya |
| `PATCH /master-data/currencies/{id}/status` | `FinanceCurrency` | `Update` | `[AccessPermission("FinanceCurrency", "Update")]` | Ya |

## 9. Kejadian ke Accounting

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /accounting-events` dan `/{id}` dan `/summary` | `FinanceAccountingEvent` | `Read` | `[AccessPermission("FinanceAccountingEvent", "Read")]` | Tidak |
| `POST /accounting-events/{id}/retry` | `FinanceAccountingEvent` | `Retry` | `[AccessPermission("FinanceAccountingEvent", "Retry")]` | Ya |
| `GET /accounting-events/subledger-balances` | `FinanceAccountingEvent` | `Read` | `[AccessPermission("FinanceAccountingEvent", "Read")]` | Tidak |
| `POST /accounting-events/subledger-balances` | `FinanceAccountingEvent` | `Submit` | `[AccessPermission("FinanceAccountingEvent", "Submit")]` | Ya |

---

## 10. Usulan pemetaan peran

Ini **usulan**, bukan keputusan. Penetapan peran adalah wewenang Security Owner bersama owner
Finance, dan dilakukan lewat konfigurasi permission — bukan nama jabatan yang ditanam di kode
(`FIN-DEC-012`).

| Peran | Butir hak akses yang diusulkan |
|---|---|
| Finance AR Staff | `FinanceReceivable : Read/Update/RequestAdjustment/RequestWriteOff`, `FinanceReceipt : Read/Create/Allocate`, `FinanceBillingIntake : Read` |
| Finance AP Staff | `FinanceSupplierPayable : Read/Create/Update/RequestAdjustment`, `FinanceDoctorPayable : Read/Create/RequestAdjustment`, `FinancePayment : Read/Create/Update/Submit` |
| Finance Supervisor | Seluruh `Approve*`, `FinancePayment : Approve/Cancel`, `FinanceReceipt : Reverse` |
| Cashier/Treasury | `FinanceBankDeposit : Read/Create/Post/Verify`, `FinanceDailyCash : Read/Close`, `FinancePayment : MarkPaid` |
| Finance Admin | Seluruh `FinanceBank`, `FinanceBankAccount`, `FinanceCurrency` |
| Auditor/Manager | Seluruh `Read` saja, tanpa satu pun butir pengubah |
| Accounting Staff | `FinanceAccountingEvent : Read` — **tanpa** hak apa pun atas subledger Finance |

**Aturan yang MUST dipatuhi saat menyusun peran:** satu pengguna **MUST NOT** memegang
`RequestAdjustment` dan `ApproveAdjustment` sekaligus untuk Resource yang sama. Kalau itu
terjadi, aturan "pengaju ≠ penyetuju" masih tertahan lapis service dan database, tetapi
pemisahan tugasnya secara organisasi sudah hilang.

---

## 11. Aturan pencatatan audit

| Hal | Ketentuan |
|---|---|
| Yang dicatat | Seluruh `POST`, `PUT`, `PATCH`, `DELETE`. `GET` tidak dicatat |
| Isi catatan | `EntityId`, controller, action, status hasil, dan pengguna pelaku |
| Yang **MUST NOT** masuk catatan | `PatientId`, `EncounterId`, `BenefitOwnerId`, `BenefitRelationship`, `DoctorId`, `AccountNumber` — seluruhnya bertanda **Sensitif** pada kamus data |
| Jejak persetujuan | `RequestedBy`, `RequestedAt`, `ApprovedBy`, `ApprovedAt` tersimpan di barisnya sendiri, bukan hanya di log |
| Jejak nilai | Perubahan saldo tersimpan sebagai baris baru, bukan sebagai catatan log. Log bukan sumber kebenaran angka |

Ketentuan terakhir yang paling penting: **log bukan sumber kebenaran angka**. Setiap perubahan
nilai uang ditelusuri lewat baris alokasi, koreksi, atau pembalikan — bukan dengan membaca log.
Log dipakai untuk menjawab "siapa yang menekan tombol", bukan "berapa saldonya".

---

# AMENDMENT REVISI 2

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-0.2` — status `locked` 20 September 2026 |
| Tanggal | 20 September 2026 |
| Keputusan | `FIN-DES-025`, `FIN-DES-026` |

## A.1 Resource yang diganti namanya

Resource `FinanceDoctorPayable` pada revisi 1 **digantikan** `FinanceMedicalServicePayable`.
Belum ada satu pun butir hak akses yang terpasang di sistem, jadi tidak ada yang perlu
dimigrasikan.

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /medical-service-payables` | `FinanceMedicalServicePayable` | `Read` | `[AccessPermission("FinanceMedicalServicePayable", "Read")]` | Tidak |
| `GET /medical-service-payables/{id}` | `FinanceMedicalServicePayable` | `Read` | `[AccessPermission("FinanceMedicalServicePayable", "Read")]` | Tidak |
| `GET /medical-service-payables/unpaid-summary` | `FinanceMedicalServicePayable` | `Read` | `[AccessPermission("FinanceMedicalServicePayable", "Read")]` | Tidak |
| `POST /medical-service-payables/recognize` | `FinanceMedicalServicePayable` | `Create` | `[AccessPermission("FinanceMedicalServicePayable", "Create")]` | Ya |
| `POST /medical-service-payables/{id}/adjustments` | `FinanceMedicalServicePayable` | `RequestAdjustment` | `[AccessPermission("FinanceMedicalServicePayable", "RequestAdjustment")]` | Ya |
| `POST /medical-service-payables/adjustments/{id}/approve` | `FinanceMedicalServicePayable` | `ApproveAdjustment` | `[AccessPermission("FinanceMedicalServicePayable", "ApproveAdjustment")]` | Ya |

## A.2 Potongan pembayaran

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /payments/{id}/deductions` | `FinancePayment` | `Read` | `[AccessPermission("FinancePayment", "Read")]` | Tidak |
| `POST /payments/{id}/deductions` | `FinancePayment` | `Update` | `[AccessPermission("FinancePayment", "Update")]` | Ya |
| `DELETE /payments/{id}/deductions/{deductionId}` | `FinancePayment` | `Update` | `[AccessPermission("FinancePayment", "Update")]` | Ya |

Potongan sengaja memakai Resource `FinancePayment`, bukan Resource tersendiri. Alasannya:
menyusun potongan adalah bagian dari menyusun pembayaran, dan memisahkannya akan membuat satu
orang bisa mengubah nilai transfer tanpa punya hak atas pembayarannya.

## A.3 Pembaruan usulan pemetaan peran

| Peran | Perubahan |
|---|---|
| Finance AP Staff | `FinanceDoctorPayable : *` → `FinanceMedicalServicePayable : Read/Create/RequestAdjustment`. Tetap memegang `FinancePayment : Update` sehingga dapat menyusun potongan |
| Finance Supervisor | `FinanceMedicalServicePayable : ApproveAdjustment` menggantikan padanan lamanya |
| Auditor/Manager | `FinanceMedicalServicePayable : Read` saja |

## A.4 Catatan privasi yang bertambah

| Data | Ketentuan |
|---|---|
| `PayeeReferenceId` dan `PayeeType` | **Sensitif.** Bersama-sama keduanya mengungkap identitas tenaga medis beserta penghasilannya. MUST NOT masuk custom logger dan MUST NOT menyeberang ke Accounting |
| `FinPaymentDeduction.Reason` | **Sensitif.** Dapat memuat keterangan pribadi seperti alasan kasbon. MUST NOT masuk custom logger |
| `FinPaymentDeduction.Amount` per pos | Nilai potongan pajak dan kasbon adalah informasi pribadi penerima. Hanya peran yang berhak atas pembayaran yang boleh melihatnya; Auditor melihat totalnya, bukan rinciannya |

Butir terakhir adalah ketentuan baru yang tidak ada pada revisi 1, karena revisi 1 memang belum
menyimpan data sepribadi ini.


---

# AMENDMENT REVISI 4

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.1` — status `locked` 25 September 2026 (disetujui Yasmin bersama `FIN-DES-037`..`044`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-045`..`055` |

## B.1 Resource baru

| Resource | Cakupan |
|---|---|
| `FinancePurchaseOrder` | Purchase Order dan baris itemnya |
| `FinanceGoodsReceipt` | Tanda Terima Barang |
| `FinanceInvoiceExchange` | Tukar Faktur |
| `FinancePurchasingInvoice` | Purchasing Invoice |
| `FinanceSupplierReturn` | Retur Pembelian dan Deposit Retur |
| `FinancePurchasingReport` | Aging AP, Rekap, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi |
| `FinanceReceivableInvoiceBatch` | AR Invoice Agregat |

Tidak ada Resource baru untuk potongan penerimaan AR — mengikuti pola `FIN-DES-026`/A.2,
endpoint potongannya memakai Resource `FinanceReceipt` yang sudah ada, karena menyusun potongan
adalah bagian dari menyusun alokasi penerimaan, bukan permohonan terpisah.

## B.2 Purchasing / Purchase Order

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /purchasing/purchase-orders` | `FinancePurchaseOrder` | `Read` | `[AccessPermission("FinancePurchaseOrder", "Read")]` | Tidak |
| `GET /purchasing/purchase-orders/{id}` | `FinancePurchaseOrder` | `Read` | `[AccessPermission("FinancePurchaseOrder", "Read")]` | Tidak |
| `POST /purchasing/purchase-orders` | `FinancePurchaseOrder` | `Create` | `[AccessPermission("FinancePurchaseOrder", "Create")]` | Ya |
| `PUT /purchasing/purchase-orders/{id}` | `FinancePurchaseOrder` | `Update` | `[AccessPermission("FinancePurchaseOrder", "Update")]` | Ya |
| `POST /purchasing/purchase-orders/{id}/submit` | `FinancePurchaseOrder` | `Submit` | `[AccessPermission("FinancePurchaseOrder", "Submit")]` | Ya |
| `POST /purchasing/purchase-orders/{id}/approve` | `FinancePurchaseOrder` | `Approve` | `[AccessPermission("FinancePurchaseOrder", "Approve")]` | Ya |
| `POST /purchasing/purchase-orders/{id}/reject` | `FinancePurchaseOrder` | `Approve` | `[AccessPermission("FinancePurchaseOrder", "Approve")]` | Ya |
| `POST /purchasing/purchase-orders/{id}/cancel` | `FinancePurchaseOrder` | `Cancel` | `[AccessPermission("FinancePurchaseOrder", "Cancel")]` | Ya |

## B.3 Purchasing / Goods Receipt dan Invoice Exchange

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /purchasing/goods-receipts` | `FinanceGoodsReceipt` | `Read` | `[AccessPermission("FinanceGoodsReceipt", "Read")]` | Tidak |
| `GET /purchasing/goods-receipts/{id}` | `FinanceGoodsReceipt` | `Read` | `[AccessPermission("FinanceGoodsReceipt", "Read")]` | Tidak |
| `POST /purchasing/goods-receipts` | `FinanceGoodsReceipt` | `Create` | `[AccessPermission("FinanceGoodsReceipt", "Create")]` | Ya |
| `POST /purchasing/goods-receipts/{id}/cancel` | `FinanceGoodsReceipt` | `Cancel` | `[AccessPermission("FinanceGoodsReceipt", "Cancel")]` | Ya |
| `GET /purchasing/invoice-exchanges` | `FinanceInvoiceExchange` | `Read` | `[AccessPermission("FinanceInvoiceExchange", "Read")]` | Tidak |
| `GET /purchasing/invoice-exchanges/{id}` | `FinanceInvoiceExchange` | `Read` | `[AccessPermission("FinanceInvoiceExchange", "Read")]` | Tidak |
| `POST /purchasing/invoice-exchanges` | `FinanceInvoiceExchange` | `Create` | `[AccessPermission("FinanceInvoiceExchange", "Create")]` | Ya |
| `POST /purchasing/invoice-exchanges/{id}/cancel` | `FinanceInvoiceExchange` | `Cancel` | `[AccessPermission("FinanceInvoiceExchange", "Cancel")]` | Ya |

## B.4 Purchasing / Purchasing Invoice dan Retur

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /purchasing/purchasing-invoices` | `FinancePurchasingInvoice` | `Read` | `[AccessPermission("FinancePurchasingInvoice", "Read")]` | Tidak |
| `GET /purchasing/purchasing-invoices/{id}` | `FinancePurchasingInvoice` | `Read` | `[AccessPermission("FinancePurchasingInvoice", "Read")]` | Tidak |
| `POST /purchasing/purchasing-invoices` | `FinancePurchasingInvoice` | `Create` | `[AccessPermission("FinancePurchasingInvoice", "Create")]` | Ya |
| `PUT /purchasing/purchasing-invoices/{id}` | `FinancePurchasingInvoice` | `Update` | `[AccessPermission("FinancePurchasingInvoice", "Update")]` | Ya |
| `POST /purchasing/purchasing-invoices/{id}/submit` | `FinancePurchasingInvoice` | `Submit` | `[AccessPermission("FinancePurchasingInvoice", "Submit")]` | Ya |
| `POST /purchasing/purchasing-invoices/{id}/approve` | `FinancePurchasingInvoice` | `Approve` | `[AccessPermission("FinancePurchasingInvoice", "Approve")]` | Ya |
| `POST /purchasing/purchasing-invoices/{id}/reject` | `FinancePurchasingInvoice` | `Approve` | `[AccessPermission("FinancePurchasingInvoice", "Approve")]` | Ya |
| `GET /purchasing/supplier-returns` | `FinanceSupplierReturn` | `Read` | `[AccessPermission("FinanceSupplierReturn", "Read")]` | Tidak |
| `GET /purchasing/supplier-returns/{id}` | `FinanceSupplierReturn` | `Read` | `[AccessPermission("FinanceSupplierReturn", "Read")]` | Tidak |
| `POST /purchasing/supplier-returns` | `FinanceSupplierReturn` | `Create` | `[AccessPermission("FinanceSupplierReturn", "Create")]` | Ya |
| `GET /purchasing/supplier-returns/deposits` | `FinanceSupplierReturn` | `Read` | `[AccessPermission("FinanceSupplierReturn", "Read")]` | Tidak |
| ~~`POST /purchasing/supplier-returns/deposits/{id}/apply`~~ | — | — | **DICABUT `FIN-PERM-1.2`** — Action `ApplyDeposit` tidak dibuat; lihat C.1 | — |

## B.5 Purchasing / Reports dan Receivable Invoice Batch

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /purchasing/reports/*` (**empat** endpoint — `/aging` dicabut `FIN-DEC-059`) | `FinancePurchasingReport` | `Read` | `[AccessPermission("FinancePurchasingReport", "Read")]` | Tidak |
| `GET /receivable-invoice-batches` | `FinanceReceivableInvoiceBatch` | `Read` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Read")]` | Tidak |
| `GET /receivable-invoice-batches/{id}` | `FinanceReceivableInvoiceBatch` | `Read` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Read")]` | Tidak |
| `GET /receivable-invoice-batches/eligible-receivables` | `FinanceReceivableInvoiceBatch` | `Read` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Read")]` | Tidak |
| `POST /receivable-invoice-batches` | `FinanceReceivableInvoiceBatch` | `Create` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Create")]` | Ya |
| `POST /receivable-invoice-batches/{id}/issue` | `FinanceReceivableInvoiceBatch` | `Issue` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Issue")]` | Ya |
| `GET /receivable-invoice-batches/{id}/document` | `FinanceReceivableInvoiceBatch` | `Read` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Read")]` | Tidak |
| `POST /receivable-invoice-batches/{id}/cancel` | `FinanceReceivableInvoiceBatch` | `Update` | `[AccessPermission("FinanceReceivableInvoiceBatch", "Update")]` | Ya |

## B.6 Potongan penerimaan (tambahan grup Receipt)

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /receipts/{id}/deductions` | `FinanceReceipt` | `Read` | `[AccessPermission("FinanceReceipt", "Read")]` | Tidak |
| ~~`POST /receipts/{id}/deductions`~~ | — | — | **DICABUT `FIN-PERM-1.2`** — potongan dicatat lewat `POST /receipts/{id}/allocations` yang sudah memakai `FinanceReceipt : Allocate` | — |

## B.7 Pembaruan usulan pemetaan peran

| Peran | Butir hak akses yang diusulkan |
|---|---|
| Finance AP Staff (diperluas) | Tambah `FinancePurchaseOrder : Read/Create/Update/Submit/Cancel`, `FinanceGoodsReceipt : Read/Create/Cancel`, `FinanceInvoiceExchange : Read/Create/Cancel`, `FinancePurchasingInvoice : Read/Create/Update/Submit`, `FinanceSupplierReturn : Read/Create` |
| Supervisor Finance (baru) | `FinancePurchaseOrder : Approve`, `FinancePurchasingInvoice : Approve` — **hanya** di bawah ambang Rp 50.000.000 (`FIN-DEC-052`); pemisahan berdasarkan nominal ditegakkan service dan database, bukan hanya permission |
| Manajer Finance (baru) | `FinancePurchaseOrder : Approve`, `FinancePurchasingInvoice : Approve` — seluruh nominal, termasuk di atas ambang |
| Finance AR Staff (diperluas) | Tambah `FinanceReceivableInvoiceBatch : Read/Create/Issue` |
| Auditor/Manager | Tambah `FinancePurchaseOrder`, `FinanceGoodsReceipt`, `FinanceInvoiceExchange`, `FinancePurchasingInvoice`, `FinanceSupplierReturn`, `FinancePurchasingReport`, `FinanceReceivableInvoiceBatch : Read` saja |

**Supervisor Finance dan Manajer Finance adalah peran baru**, terpisah dari "Finance
Supervisor" yang sudah ada pada bagian 10 dasar (penyetuju koreksi/penghapusan/pembayaran).
Checkpoint approval PO/Purchasing Invoice (`FIN-DES-039`) adalah permohonan yang berbeda dari
approval pembayaran — walau ambang nominalnya sama, string permission-nya sengaja berbeda
Resource (`FinancePurchaseOrder`/`FinancePurchasingInvoice` vs `FinancePayment`), sehingga
pemegang satu tidak otomatis memegang yang lain.

## B.8 Catatan privasi

| Data | Ketentuan |
|---|---|
| `MstSupplier` data bank dan NPWP | Sudah diatur `cash-and-master-data.md`/kamus data existing — tidak berubah oleh amendment ini |
| `FinPurchasingInvoiceItem.UnitPrice`, `FinPurchaseOrderItem.UnitPrice` | Tidak ditandai Sensitif (bukan data pribadi), namun **SHOULD** dibatasi ke peran Purchasing/AP dan Auditor — harga beli adalah informasi komersial, bukan privasi individu, sehingga di luar cakupan aturan Sensitif kamus data |
| `FinReceiptDeduction.Reason` | **Sensitif** bila memuat keterangan yang bisa mengidentifikasi pihak ketiga (mis. nama bank pemotong PPh 23 atas nama tertentu) — mengikuti pola `FinPaymentDeduction.Reason` (`A.4`) |

---

# AMENDMENT REVISI 5

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.2` — status `locked` 26 September 2026 (disetujui Yasmin bersama `FIN-DES-045`..`050`) |
| Tanggal | 25 September 2026 |
| Keputusan | `FIN-DEC-057`, `058`, `059`; `FIN-DES-045`, `048` |

## C.1 Pemakaian Deposit Retur di dalam pembayaran

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
|---|---|---|---|:---:|
| `GET /payments/{id}/return-deposits` | `FinancePayment` | `Read` | `[AccessPermission("FinancePayment", "Read")]` | Tidak |
| `POST /payments/{id}/return-deposits` | `FinancePayment` | `Update` | `[AccessPermission("FinancePayment", "Update")]` | Ya |
| `DELETE /payments/{id}/return-deposits/{usageId}` | `FinancePayment` | `Update` | `[AccessPermission("FinancePayment", "Update")]` | Ya |

Memakai Resource `FinancePayment`, bukan `FinanceSupplierReturn`, dengan alasan yang sama seperti
potongan pembayaran (A.2): memilih sumber dana adalah bagian dari menyusun pembayaran. Bila
dipisah, satu orang dapat mengubah nilai transfer tanpa punya hak atas pembayarannya.
Konsekuensinya Action `FinanceSupplierReturn : ApplyDeposit` (B.1, B.4) **tidak dibuat**.

## C.2 Potongan AR

Tidak ada butir hak akses baru. Potongan dicatat lewat `POST /receipts/{id}/allocations` yang
sudah memakai `[AccessPermission("FinanceReceipt", "Allocate")]`; pembalikannya ikut
`POST /receipts/{id}/allocations/{allocationId}/reverse` dengan hak akses yang sama.

## C.3 Pembaruan usulan pemetaan peran

| Peran | Perubahan |
|---|---|
| Finance AP Staff | **Tidak** lagi diusulkan `FinanceSupplierReturn : ApplyDeposit` (B.7) — pemakaian deposit mengikuti `FinancePayment : Update` yang sudah dipegangnya |
| Seluruh peran | Nol perubahan lain |

---

# AMENDMENT REVISI 7 — Koreksi Nama Resource Payung dan Titik Tulis Ekspansi (`FIN-DEC-082`, `FIN-DEC-083`)

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.4` |
| Status | `draft` — menurunkan `FIN-DES-066`..`069` yang masih `draft`; menunggu Security Owner lewat `FIN-OQ-039` |
| Tanggal | 29 September 2026 |
| Keputusan | `FIN-DEC-082` (nama payung bukan `Finance.AP`/`Finance.AR` melainkan `Finance.AP.Umbrella`/`Finance.AR.Umbrella`), `FIN-DEC-083` (ekspansi materialized saat admin memberi grant, bukan saat request) |
| Masalah yang diselesaikan | Bentrok nama `Finance.AP`/`Finance.AR` antara resource payung baru dan `FinanceApController`/`FinanceArController` V2 yang sudah berjalan (ditemukan saat implementasi `BE-FIN-042`). Premis seeder `FIN-DEC-079` terbukti keliru — seeder tidak pernah menulis `SysAccessPolicy` |
| Gerbang terbuka | `FIN-OQ-039` — menahan implementasi mekanisme ekspansi; **tidak** menahan D.5 rename controller maupun pekerjaan frontend |
| Sinkronisasi | `02-backend-architecture.md` AMENDMENT REVISI 11 (`FIN-DES-066`..`069`), `00-interview-decisions.md` Amendment pass 29 September 2026 |

Amendment ini **mengoreksi** bagian D.2 (nama payung) dan D.6.2 (titik tulis ekspansi) dari REVISI 6 di bawah, dan menambahkan sub-seksi D.3a–D.3b (tabel peta aksi granular terstruktur).

---

# AMENDMENT REVISI 6 — Pemetaan Resource Payung (Umbrella) ke Granular dan Penyelarasan Nama Controller Legacy

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.3` |
| Status | `approved` (Disetujui Yasmin 28 September 2026 lewat `FIN-DEC-078` & `FIN-DEC-079`) |
| Tanggal | 28 September 2026 |
| Keputusan | `FIN-DEC-078`, `FIN-DEC-079`; diturunkan ke `FIN-DES-061`, `FIN-DES-062`, `FIN-DES-063` |
| Masalah yang diselesaikan | `FIN-CQ-08` (Penyelarasan 6 controller legacy), `FIN-CAP-043` (Audit kapabilitas controller), `FIN-OQ-036` (Granularitas filter menu frontend vs endpoint backend) |

Dokumen amendment ini menetapkan secara definitif pemetaan hak akses **Payung ke Granular** (Umbrella-to-Granular) untuk modul Finance Management serta rencana teknis penyelarasan nama Resource pada 6 controller legacy. Seluruh ketentuan di bagian ini mengikat arsitektur backend, seeder otorisasi peran, dan antarmuka frontend.

---

## D.1 Latar Belakang & Masalah Bisnis-Teknis (FIN-CQ-08 / FIN-CAP-043 / FIN-OQ-036)

Dalam operasional rumah sakit sehari-hari, tata kelola keuangan menuntut pemisahan wewenang (*segregation of duties*) yang ketat antara:
1. **Bagian Hutang & Pengadaan (Account Payable - AP):** Mengurus pesanan obat/alkes farmasi, tanda terima gudang medis, verifikasi faktur tagihan supplier/PBF, pemotongan retur barang, hingga pengajuan dan eksekusi pembayaran kas/bank keluar serta pelunasan jasa medis dokter.
2. **Bagian Piutang & Penerimaan Kas (Account Receivable - AR):** Mengurus penagihan klaim BPJS Kesehatan, asuransi komersial, jaminan perusahaan mitra, penerimaan kasir pelayanan, rekonsiliasi uang muka pasien, serta permohonan koreksi atau penghapusan piutang tak tertagih.

Audit menyeluruh `/trace-existing-capabilities` (§ 16.3) menemukan dua persoalan teknis otorisasi yang berdampak langsung pada operasional sistem:
- **Konflik Nama Resource Controller Legacy (`FIN-CQ-08` / `FIN-CAP-043`):** Enam controller awal Finance (`FinancePaymentsController`, `FinanceReceiptsController`, `FinanceReceivablesController`, `FinanceSupplierPayablesController`, `FinanceBillingIntakeController`, dan `FinanceAccountingEventsController`) menggunakan nama resource pendek pada atribut `[AccessPermission]` (misalnya `"Payment"`, `"Receipt"`). Hal ini bertentangan dengan kontrak resmi `permission-audit-matrix.md` dan 7 controller Purchasing baru yang sudah memakai awalan kanonikal (`"FinancePayment"`, `"FinanceReceipt"`, `"FinancePurchaseOrder"`). Melalui `FIN-DEC-078`, pemilik produk menetapkan bahwa **kode mengikuti kontrak**; keenam controller lama diselaraskan ke nama kanonikal lengkap beserta migrasi data peran.
- **Ketidakcocokan Filter Menu Frontend (`FIN-OQ-036`):** Menu sidebar navigasi frontend (`src/utils/menu-sidebar/corporateFinance.js`) membatasi tampilan menu menggunakan resource payung tingkat tinggi, yaitu `Finance.AP` dan `Finance.AR`. Namun, resource payung ini belum tercantum di kontrak backend, dan endpoint Purchasing menuntut resource granular seperti `FinancePurchaseOrder`. Akibatnya, ada risiko staf rumah sakit yang berhak melihat menu di frontend ditolak oleh API backend (`403 Forbidden`). Melalui `FIN-DEC-079`, pemilik produk menetapkan bahwa `Finance.AP` dan `Finance.AR` **didaftarkan sebagai Resource Resmi Tingkat Kelompok (Umbrella)**, di mana pemegang hak payung otomatis mewarisi seluruh hak akses granular di bawah kelompoknya melalui seeder peran dan runtime expansion.

---

## D.2 Definisi Resource Payung (Group-Level Umbrella Resources)

> **DIKOREKSI — `FIN-PERM-1.4`, 29 September 2026 (`FIN-DEC-082`, `FIN-DEC-083`).** Nama kedua
> resource payung dan mekanisme kerjanya di bawah ini sudah dikoreksi. Nama lama `Finance.AP`/
> `Finance.AR` **tidak dipakai sebagai payung** karena sudah menjadi milik dua controller V2 yang
> berjalan.

Resource payung adalah entitas hak akses tingkat kelompok yang mewakili ranah kerja fungsional staf rumah sakit:
1. **`Finance.AP.Umbrella`**: Payung kewenangan operasional Hutang, Pengadaan, dan Pembayaran Kas Keluar Rumah Sakit.
2. **`Finance.AR.Umbrella`**: Payung kewenangan operasional Piutang, Penagihan Penjamin, dan Penerimaan Kasir Rumah Sakit.

Keduanya memiliki tiga aksi: `View` (`AccessType` `Read`), `Operate` (`Create`), dan `Approve`
(`Update`) — pemetaan aksinya ada di D.4.

Mekanisme kerja resource payung:
- **Di Frontend:** Payung **tidak pernah** diperiksa penyaring menu. Butir menu dijaga resource
  **granular** yang sama persis dengan yang dituntut endpointnya (mis. `FinancePurchaseOrder : Read`
  untuk butir Purchase Order). Sesudah ekspansi, pemegang payung benar-benar memiliki pasangan
  granular itu pada `SysAccessPolicy`, sehingga penyaring menu granular menampilkannya tanpa
  perlakuan khusus. Butir menu V2 yang sudah ada tetap dijaga `Finance.AP`/`Finance.AR` milik
  controller V2 dan **tidak disentuh**. Lihat `FIN-DES-069`.
- **Di Backend:** Saat admin memberi izin payung kepada satu pasangan **Departemen x Posisi** lewat
  layar Akses Role, mekanisme ekspansi menuliskan baris `SysAccessPolicy` granular yang bersesuaian
  **pada saat itu juga** (*materialized*), di dalam transaksi yang sama. Pemeriksaan hak akses saat
  request tidak berubah sama sekali — ia tetap membaca `SysAccessPolicy` apa adanya. Lihat D.6.2 dan
  `FIN-DES-067`.

---

## D.3 Tabel Pemetaan Resource Payung ke Resource Granular

Berikut adalah pemetaan resmi satu per satu dari resource payung ke seluruh resource granular di lingkungan sistem Quilvian:

### 1. Kelompok Payung `Finance.AP` (Hutang & Pengadaan Rumah Sakit)

Mencakup 9 (sembilan) resource granular berikut:

| # | Resource Granular | Cakupan Fungsi Bisnis Rumah Sakit | Aksi Granular yang Didukung |
|---|---|---|---|
| 1 | `FinancePayment` | Pembayaran kas/bank keluar, pelunasan utang supplier, pencairan honor dokter, dan pencatatan bukti transfer bank | `Read`, `Create`, `Update`, `Submit`, `Approve`, `MarkPaid`, `Cancel` |
| 2 | `FinanceSupplierPayable` | Pengelolaan utang faktur supplier/distributor farmasi & alat kesehatan | `Read`, `Create`, `Update`, `RequestAdjustment`, `ApproveAdjustment` |
| 3 | `FinanceMedicalServicePayable` | Pengelolaan kewajiban utang jasa medis dokter spesialis dan tenaga kesehatan | `Read`, `Create`, `RequestAdjustment`, `ApproveAdjustment` |
| 4 | `FinancePurchaseOrder` | Penerbitan dan persetujuan Surat Pesanan Pembelian (PO) obat, BHP, dan perlengkapan medis | `Read`, `Create`, `Update`, `Submit`, `Approve`, `Cancel` |
| 5 | `FinanceGoodsReceipt` | Penerimaan fisik barang di gudang farmasi/logistik medis berdasarkan PO | `Read`, `Create`, `Cancel` |
| 6 | `FinanceInvoiceExchange` | Pencatatan dokumen Tukar Faktur tagihan dari distributor/vendor rekanan RS | `Read`, `Create`, `Cancel` |
| 7 | `FinancePurchasingInvoice` | Verifikasi tagihan faktur pembelian vendor terhadap penerimaan barang fisik | `Read`, `Create`, `Update`, `Submit`, `Approve` |
| 8 | `FinanceSupplierReturn` | Pengajuan dan konfirmasi nota retur barang rusak/kedaluwarsa ke pihak pemasok | `Read`, `Create`, `Confirm`, `Cancel` |
| 9 | `FinancePurchasingReport` | Laporan rekapitulasi pembelian logistik, analisa pengadaan, dan evaluasi vendor | `Read` |

### 2. Kelompok Payung `Finance.AR` (Piutang & Penerimaan Rumah Sakit)

Mencakup 4 (empat) resource granular berikut:

| # | Resource Granular | Cakupan Fungsi Bisnis Rumah Sakit | Aksi Granular yang Didukung |
|---|---|---|---|
| 1 | `FinanceReceivable` | Pengelolaan saldo piutang pasien umum, klaim BPJS Kesehatan, dan asuransi/perusahaan rekanan | `Read`, `Update`, `RequestAdjustment`, `ApproveAdjustment`, `RequestWriteOff`, `ApproveWriteOff` |
| 2 | `FinanceReceipt` | Pencatatan tanda terima kas/bank, alokasi pelunasan ke nomor tagihan/piutang, serta pembatalan/pembalikan alokasi | `Read`, `Create`, `Allocate`, `Reverse` |
| 3 | `FinanceReceivableInvoiceBatch` | Pembuatan dan penerbitan berkas invoice tagihan gabungan (*batch billing*) ke perusahaan penjamin/BPJS | `Read`, `Create`, `Issue`, `Update` |
| 4 | `FinanceBillingIntake` | Pemantauan dan penerimaan serah terima (*handoff*) transaksi piutang dan pembayaran dari modul Kasir/Billing | `Read`, `Consume` |

### 3. Resource Mandiri (Standalone — Di Luar Payung AP/AR)

Resource berikut **tidak** dimasukkan ke dalam payung `Finance.AP` maupun `Finance.AR` karena memiliki ranah tata kelola terpisah (manajemen kas umum, integrasi buku besar akuntansi, dan master data bersama):

| Resource | Alasan Berdiri Sendiri | Aksi yang Didukung |
|---|---|---|
| `FinanceBankDeposit` | Merupakan fungsi rekonsiliasi penyetoran uang fisik kasir ke bank, ditangani petugas kasir utama / treasury | `Read`, `Create`, `Post`, `Cancel` |
| `FinanceDailyCash` | Pemantauan posisi saldo brankas kas harian RS lintas unit penerimaan dan pengeluaran | `Read`, `Close`, `Breakdown` |
| `FinanceBank`, `FinanceBankAccount`, `FinanceCurrency` | Data induk perbankan dan rekening operasional RS, dikelola Administrator Keuangan | `Read`, `Create`, `Update`, `Delete` |
| `FinanceAccountingEvent` | Jembatan audit kejadian keuangan ke jurnal akuntansi umum, hanya diakses Auditor dan staf Akuntansi | `Read` |
| `PettyCashBudget`, `PettyCashCategory` | Anggaran kas kecil operasional unit kerja RS, tunduk pada tata kelola kasir/petty cash yang sudah baku | `Read`, `Create`, `Update`, `Allocate` |

---

## D.3a Tabel Ekspansi Lengkap — `Finance.AP.Umbrella` ke Pasangan Granular

> **Sumber kebenaran peta ini.** Berkas kode (setelah platform mendukung resource tanpa endpoint —
> lihat `FIN-OQ-039`) harus dapat di-*diff* langsung terhadap tabel ini. Setiap baris yang ada di
> sini MUST ada di kode, dan setiap baris di kode MUST ada di sini.

| Tier Payung | Resource Granular | Aksi | Kode Aksi di `[AccessPermission]` |
|---|---|---|---|
| **`View`** | `FinancePayment` | Read | `"FinancePayment", "Read"` |
| **`View`** | `FinanceSupplierPayable` | Read | `"FinanceSupplierPayable", "Read"` |
| **`View`** | `FinanceMedicalServicePayable` | Read | `"FinanceMedicalServicePayable", "Read"` |
| **`View`** | `FinancePurchaseOrder` | Read | `"FinancePurchaseOrder", "Read"` |
| **`View`** | `FinanceGoodsReceipt` | Read | `"FinanceGoodsReceipt", "Read"` |
| **`View`** | `FinanceInvoiceExchange` | Read | `"FinanceInvoiceExchange", "Read"` |
| **`View`** | `FinancePurchasingInvoice` | Read | `"FinancePurchasingInvoice", "Read"` |
| **`View`** | `FinanceSupplierReturn` | Read | `"FinanceSupplierReturn", "Read"` |
| **`View`** | `FinancePurchasingReport` | Read | `"FinancePurchasingReport", "Read"` |
| **`Operate`** | `FinancePayment` | Create | `"FinancePayment", "Create"` |
| **`Operate`** | `FinancePayment` | Update | `"FinancePayment", "Update"` |
| **`Operate`** | `FinancePayment` | Submit | `"FinancePayment", "Submit"` |
| **`Operate`** | `FinanceSupplierPayable` | Create | `"FinanceSupplierPayable", "Create"` |
| **`Operate`** | `FinanceSupplierPayable` | Update | `"FinanceSupplierPayable", "Update"` |
| **`Operate`** | `FinanceSupplierPayable` | RequestAdjustment | `"FinanceSupplierPayable", "RequestAdjustment"` |
| **`Operate`** | `FinanceMedicalServicePayable` | Create | `"FinanceMedicalServicePayable", "Create"` |
| **`Operate`** | `FinanceMedicalServicePayable` | RequestAdjustment | `"FinanceMedicalServicePayable", "RequestAdjustment"` |
| **`Operate`** | `FinancePurchaseOrder` | Create | `"FinancePurchaseOrder", "Create"` |
| **`Operate`** | `FinancePurchaseOrder` | Update | `"FinancePurchaseOrder", "Update"` |
| **`Operate`** | `FinancePurchaseOrder` | Submit | `"FinancePurchaseOrder", "Submit"` |
| **`Operate`** | `FinanceGoodsReceipt` | Create | `"FinanceGoodsReceipt", "Create"` |
| **`Operate`** | `FinanceInvoiceExchange` | Create | `"FinanceInvoiceExchange", "Create"` |
| **`Operate`** | `FinancePurchasingInvoice` | Create | `"FinancePurchasingInvoice", "Create"` |
| **`Operate`** | `FinancePurchasingInvoice` | Update | `"FinancePurchasingInvoice", "Update"` |
| **`Operate`** | `FinancePurchasingInvoice` | Submit | `"FinancePurchasingInvoice", "Submit"` |
| **`Operate`** | `FinanceSupplierReturn` | Create | `"FinanceSupplierReturn", "Create"` |
| **`Approve`** | `FinancePayment` | Approve | `"FinancePayment", "Approve"` |
| **`Approve`** | `FinancePayment` | MarkPaid | `"FinancePayment", "MarkPaid"` |
| **`Approve`** | `FinancePayment` | Cancel | `"FinancePayment", "Cancel"` |
| **`Approve`** | `FinanceSupplierPayable` | ApproveAdjustment | `"FinanceSupplierPayable", "ApproveAdjustment"` |
| **`Approve`** | `FinanceMedicalServicePayable` | ApproveAdjustment | `"FinanceMedicalServicePayable", "ApproveAdjustment"` |
| **`Approve`** | `FinancePurchaseOrder` | Approve | `"FinancePurchaseOrder", "Approve"` |
| **`Approve`** | `FinancePurchaseOrder` | Cancel | `"FinancePurchaseOrder", "Cancel"` |
| **`Approve`** | `FinanceGoodsReceipt` | Cancel | `"FinanceGoodsReceipt", "Cancel"` |
| **`Approve`** | `FinanceInvoiceExchange` | Cancel | `"FinanceInvoiceExchange", "Cancel"` |
| **`Approve`** | `FinancePurchasingInvoice` | Approve | `"FinancePurchasingInvoice", "Approve"` |
| **`Approve`** | `FinanceSupplierReturn` | Confirm | `"FinanceSupplierReturn", "Confirm"` |
| **`Approve`** | `FinanceSupplierReturn` | Cancel | `"FinanceSupplierReturn", "Cancel"` |

**Total pasangan granular yang ditulis saat admin memberi ketiga tier sekaligus:** 38 baris
(`View` = 9, `Operate` = 18, `Approve` = 11) ditambah 3 baris payung itu sendiri = **41 baris
`SysAccessPolicy`**.

---

## D.3b Tabel Ekspansi Lengkap — `Finance.AR.Umbrella` ke Pasangan Granular

| Tier Payung | Resource Granular | Aksi | Kode Aksi di `[AccessPermission]` |
|---|---|---|---|
| **`View`** | `FinanceReceivable` | Read | `"FinanceReceivable", "Read"` |
| **`View`** | `FinanceReceipt` | Read | `"FinanceReceipt", "Read"` |
| **`View`** | `FinanceReceivableInvoiceBatch` | Read | `"FinanceReceivableInvoiceBatch", "Read"` |
| **`View`** | `FinanceBillingIntake` | Read | `"FinanceBillingIntake", "Read"` |
| **`Operate`** | `FinanceReceivable` | Update | `"FinanceReceivable", "Update"` |
| **`Operate`** | `FinanceReceivable` | RequestAdjustment | `"FinanceReceivable", "RequestAdjustment"` |
| **`Operate`** | `FinanceReceivable` | RequestWriteOff | `"FinanceReceivable", "RequestWriteOff"` |
| **`Operate`** | `FinanceReceipt` | Create | `"FinanceReceipt", "Create"` |
| **`Operate`** | `FinanceReceipt` | Allocate | `"FinanceReceipt", "Allocate"` |
| **`Operate`** | `FinanceReceivableInvoiceBatch` | Create | `"FinanceReceivableInvoiceBatch", "Create"` |
| **`Operate`** | `FinanceReceivableInvoiceBatch` | Update | `"FinanceReceivableInvoiceBatch", "Update"` |
| **`Operate`** | `FinanceReceivableInvoiceBatch` | Issue | `"FinanceReceivableInvoiceBatch", "Issue"` |
| **`Operate`** | `FinanceBillingIntake` | Consume | `"FinanceBillingIntake", "Consume"` |
| **`Approve`** | `FinanceReceivable` | ApproveAdjustment | `"FinanceReceivable", "ApproveAdjustment"` |
| **`Approve`** | `FinanceReceivable` | ApproveWriteOff | `"FinanceReceivable", "ApproveWriteOff"` |
| **`Approve`** | `FinanceReceipt` | Reverse | `"FinanceReceipt", "Reverse"` |

**Total pasangan granular yang ditulis saat admin memberi ketiga tier sekaligus:** 16 baris
(`View` = 4, `Operate` = 9, `Approve` = 3) ditambah 3 baris payung itu sendiri = **19 baris
`SysAccessPolicy`**.

> **Catatan sinkronisasi (FIN-DES-068).** Setiap resource granular baru di rumpun AP/AR MUST
> ditambahkan ke D.3, D.3a, atau D.3b (sesuai rumpunnya) **dan** ke berkas kode peta pada
> perubahan yang sama. Menambah ke salah satu saja adalah cacat yang MUST ditolak saat review.

---

## D.4 Matriks Pewarisan Aksi Payung ke Aksi Granular (Action Propagation Rule)

Pewarisan aksi dari tingkat payung ke tingkat granular mengikuti prinsip hirarki peran operasional rumah sakit:

| Aksi pada Payung | Peran & Tanggung Jawab Rumah Sakit | Aksi Granular yang Diwariskan (Hasil Ekspansi) |
|---|---|---|
| `View` | **Auditor / Pengamat:** Staf yang bertugas memantau daftar transaksi, membaca umur piutang/utang (aging), dan mencetak laporan tanpa wewenang mengubah angka | Otomatis memberikan `Read` pada **seluruh** resource granular di bawah kelompok payung terkait. |
| `Operate` | **Staf Pelaksana (Maker):** Staf operasional AP atau AR yang bertugas menginput transaksi harian, membuat draf PO, mencatat penerimaan barang, mengajukan faktur tagihan, serta mengajukan draf pembayaran atau koreksi piutang | Memberikan seluruh aksi **Maker / Operasional**: <br>• Pada `Finance.AP`: `Create`, `Update`, `Submit` (pada Payment, PO, Invoice, Return, Goods Receipt, Tukar Faktur), serta `RequestAdjustment` (pada Utang Supplier/Medis). <br>• Pada `Finance.AR`: `Create`, `Update`, `Allocate` (pada Receipt), `RequestAdjustment`, `RequestWriteOff` (pada Receivable), `Create`, `Issue` (pada Invoice Batch), dan `Consume` (pada Billing Intake). |
| `Approve` | **Pejabat Otorisasi (Checker):** Supervisor Keuangan, Manajer Keuangan, atau Direktur yang berwenang menyetujui transaksi, mengotorisasi pengeluaran uang RS, dan mengesahkan nota penyesuaian | Memberikan seluruh aksi **Checker / Otorisasi**: <br>• Pada `Finance.AP`: `Approve` (pada PO dan Purchasing Invoice < 50jt untuk Supervisor, seluruh nominal untuk Manajer), `Approve` (pada Pembayaran Kas/Bank), `MarkPaid` (validasi transfer bank), `Confirm` (retur supplier), serta `ApproveAdjustment` (koreksi utang). <br>• Pada `Finance.AR`: `ApproveAdjustment` (koreksi piutang), `ApproveWriteOff` (penghapusan piutang), dan `Reverse` (pembatalan alokasi penerimaan). |

### Contoh Pemetaan Peran Nyata di Rumah Sakit:

> **Nama payung yang dipakai di bawah adalah nama kanonikal pasca `FIN-DEC-082`:**
> `Finance.AP.Umbrella` dan `Finance.AR.Umbrella`. Nama lama `Finance.AP`/`Finance.AR` tetap
> dimiliki `FinanceApController`/`FinanceArController` V2 dan tidak disentuh.

1. **Staf AP Farmasi & Logistik (Maker):**
   - Diberi hak payung: `Finance.AP.Umbrella : View, Operate`.
   - Hasil ekspansi sistem: 9 baris `Read` + 18 baris aksi Maker (lihat D.3a). Berhak membuat draf PO, menerima barang gudang, menukar faktur, dan mengajukan pembayaran utang; **tidak** dapat menyetujui PO sendiri atau mengesahkan pencairan kas bank.
2. **Supervisor Akun Hutang / AP (Checker Batas Nominal):**
   - Diberi hak payung: `Finance.AP.Umbrella : View, Operate, Approve`.
   - Hasil ekspansi sistem: 38 baris granular + 3 baris payung = 41 baris `SysAccessPolicy`. Ditegakkan aturan nominal service: Berhak menyetujui PO dan faktur pembelian hingga Rp 50.000.000 (`FIN-DEC-052`).
3. **Manajer Keuangan / Direktur RS (Final Approver):**
   - Diberi hak payung: `Finance.AP.Umbrella : View, Operate, Approve` dan `Finance.AR.Umbrella : View, Operate, Approve`.
   - Hasil ekspansi sistem: 41 + 19 = 60 baris `SysAccessPolicy`. Berhak menyetujui seluruh nominal pembayaran keluar, menyetujui penghapusan piutang asuransi (*bad debt write-off*), dan mengotorisasi jurnal pembalik.
4. **Staf Piutang & Penagihan / AR (Maker):**
   - Diberi hak payung: `Finance.AR.Umbrella : View, Operate`.
   - Hasil ekspansi sistem: 4 baris `Read` + 9 baris aksi Maker (lihat D.3b). Berhak membuat batch invoice penjamin, mengalokasikan pembayaran kasir ke tagihan pasien, dan mengajukan draf koreksi klaim.
5. **Auditor Eksternal / Tim SPI Rumah Sakit:**
   - Diberi hak payung: `Finance.AP.Umbrella : View` dan `Finance.AR.Umbrella : View` serta hak mandiri `FinanceDailyCash : Read`, `FinanceBankDeposit : Read`.
   - Hasil ekspansi sistem: 9 + 4 = 13 baris `Read` granular. Dapat membaca seluruh laporan dan jejak audit transaksi keuangan tanpa memiliki tombol aksi tulis/ubah sedikit pun.

---

## D.5 Penyelarasan Nama 6 Controller Legacy (FIN-DEC-078)

Sesuai ketetapan `FIN-DEC-078`, keenam controller lama diselaraskan agar menggunakan nama Resource kanonikal yang diawali dengan `"Finance"`. Implementer backend wajib mengubah string parameter pada atribut `[AccessPermission]` di masing-masing controller sebagai berikut:

| # | Controller & Berkas C# | Resource Lama | Resource Baru (Kanonikal) | Daftar String `[AccessPermission]` yang Diselaraskan |
|---|---|---|---|---|
| 1 | `FinancePaymentsController`<br>`Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` | `Payment` | `FinancePayment` | • `[AccessPermission("FinancePayment", "Read")]`<br>• `[AccessPermission("FinancePayment", "Create")]`<br>• `[AccessPermission("FinancePayment", "Update")]`<br>• `[AccessPermission("FinancePayment", "Submit")]`<br>• `[AccessPermission("FinancePayment", "Approve")]`<br>• `[AccessPermission("FinancePayment", "MarkPaid")]`<br>• `[AccessPermission("FinancePayment", "Cancel")]` |
| 2 | `FinanceReceiptsController`<br>`Areas/Corporate/FinanceManagement/Collection/Controllers/FinanceReceiptsController.cs` | `Receipt` | `FinanceReceipt` | • `[AccessPermission("FinanceReceipt", "Read")]`<br>• `[AccessPermission("FinanceReceipt", "Create")]`<br>• `[AccessPermission("FinanceReceipt", "Allocate")]`<br>• `[AccessPermission("FinanceReceipt", "Reverse")]` |
| 3 | `FinanceReceivablesController`<br>`Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivablesController.cs` | `Receivable` | `FinanceReceivable` | • `[AccessPermission("FinanceReceivable", "Read")]`<br>• `[AccessPermission("FinanceReceivable", "Update")]`<br>• `[AccessPermission("FinanceReceivable", "RequestAdjustment")]`<br>• `[AccessPermission("FinanceReceivable", "ApproveAdjustment")]`<br>• `[AccessPermission("FinanceReceivable", "RequestWriteOff")]`<br>• `[AccessPermission("FinanceReceivable", "ApproveWriteOff")]` |
| 4 | `FinanceSupplierPayablesController`<br>`Areas/Corporate/FinanceManagement/Payable/Controllers/FinanceSupplierPayablesController.cs` | `SupplierPayable` | `FinanceSupplierPayable` | • `[AccessPermission("FinanceSupplierPayable", "Read")]`<br>• `[AccessPermission("FinanceSupplierPayable", "Create")]`<br>• `[AccessPermission("FinanceSupplierPayable", "Update")]`<br>• `[AccessPermission("FinanceSupplierPayable", "RequestAdjustment")]`<br>• `[AccessPermission("FinanceSupplierPayable", "ApproveAdjustment")]` |
| 5 | `FinanceBillingIntakeController`<br>`Areas/Corporate/FinanceManagement/BillingIntake/Controllers/FinanceBillingIntakeController.cs` | `BillingIntake` | `FinanceBillingIntake` | • `[AccessPermission("FinanceBillingIntake", "Read")]`<br>• `[AccessPermission("FinanceBillingIntake", "Consume")]` |
| 6 | `FinanceAccountingEventsController`<br>`Areas/Corporate/FinanceManagement/AccountingIntegration/Controllers/FinanceAccountingEventsController.cs` | `AccountingEvents` (jamak) | `FinanceAccountingEvent` (tunggal) | • `[AccessPermission("FinanceAccountingEvent", "Read")]` |

---

## D.6 Strategi Migrasi Data Peran & Mekanisme Seeder

### 1. Skrip Migrasi SQL Idempotent Database (`SysRolePermissions`)

Perubahan nama resource pada atribut kode C# wajib diiringi dengan pembaruan data pada tabel izin peran sistem yang sudah terlanjur tersimpan di basis data lingkungan berjalan (Development, UAT, Staging, maupun Produksi). Jika tidak dimigrasikan, pengguna yang sudah memegang peran akan mendapati pesan kesalahan `403 Forbidden` saat mengakses API karena string resource di database masih merujuk ke nama lama.

> **DIKOREKSI — `FIN-PERM-1.4`, 29 September 2026 (AMENDMENT REVISI 7).** Skrip di bawah ini
> **DICABUT**: ia menyasar tabel `SysRolePermissions` berkolom `ResourceName`, dan **tabel maupun
> kolom itu tidak ada** pada skema backend ini. Dijalankan apa adanya, ia gagal
> `relation "SysRolePermissions" does not exist`. Koreksi ini ditemukan saat implementasi
> `BE-FIN-042`; penggantinya sudah ditulis dan berada di
> `Migrations/scripts/be-fin-042-role-permissions-migration.sql`.

**Mekanisme yang sebenarnya.** Hak akses disimpan pada `SysAccessPolicy` sebagai **kunci asing**
`(DepartmentId, PositionId, ControllerAccessId, ActionAccessId)` — berbasis **Departemen + Posisi**,
bukan "Role", dan menunjuk registry `SysControllerAccess`/`SysActionAccess` lewat Id, bukan lewat
string nama resource. Karena itu rename nama resource **tidak dapat** dikerjakan dengan `UPDATE`
kolom nama. Yang terjadi sesungguhnya:

1. `AccessMenuSeeder` (berjalan otomatis saat aplikasi start) **membuat baris registry BARU** untuk
   nama kanonikal, dan **menutup** baris lama (`IsActive=false`, `IsDelete=true`) — ia tidak pernah
   mengganti nilai `ControllerName` pada baris yang sudah ada.
2. Baris `SysAccessPolicy` yang sudah ada **masih menunjuk Id lama**. Tanpa migrasi, setiap
   Departemen x Posisi yang sudah diberi hak kehilangannya (`403`) begitu registry lama ditutup.

**Bentuk skrip pengganti** (sudah ditulis, mengikuti pola `be-sec-003b-policy-expansion.sql` milik
`platform-authorization`): peta rename enam pasang → resolusi identitas lama dan baru dari registry →
dry-run baca-saja → Tahap 1 melestarikan `SysAccessPolicy` ke Id baru (idempotent, digerbang
prasyarat) → verifikasi parity ditinjau manusia → Tahap 2 menonaktifkan policy lama → bagian
rollback. Dua tahap sengaja **dua transaksi terpisah**.

**Urutan eksekusi yang MUST dipatuhi, tidak boleh dibalik:** deploy source hasil rename → jalankan
aplikasi sekali dalam jendela pemeliharaan (supaya seeder membuat registry baru) → Tahap 1 →
verifikasi → Tahap 2.

### 2. Logika Ekspansi — DIKOREKSI `FIN-PERM-1.4` (`FIN-DEC-082`, `FIN-DEC-083`)

> **DIKOREKSI — 29 September 2026 (AMENDMENT REVISI 7).** Rancangan semula menempatkan ekspansi di
> `AccessMenuSeeder`. Itu **tidak dapat dilaksanakan**: seeder tersebut secara eksplisit **tidak
> pernah** menulis `SysAccessPolicy` — ia hanya mengelola tiga tabel registry
> (`SysApplicationModule`, `SysControllerAccess`, `SysActionAccess`), dan komentar kelasnya sendiri
> menyatakan "kemampuan yang baru terdaftar tetap ditolak untuk semua orang sampai admin
> memberikannya lewat layar Akses Role". Selain itu nama payungnya berubah (lihat butir 0 di bawah).
> Rancangan yang berlaku sekarang diturunkan `FIN-DES-066`..`069` (`02-backend-architecture.md`
> AMENDMENT REVISI 11).

**0. Nama resource payung berubah (`FIN-DEC-082`).** Payung **bukan** `Finance.AP`/`Finance.AR`,
melainkan **`Finance.AP.Umbrella`** dan **`Finance.AR.Umbrella`**. Alasannya: `Finance.AP` dan
`Finance.AR` ternyata **sudah dipakai** dua controller yang berjalan nyata — `FinanceApController`
(`api/finance/payable`) dan `FinanceArController` (`api/finance/receivable`), endpoint "V2" AP/AR —
dengan aksi mereka sendiri (`View`, `Payment`, `Create`). Memakai nama itu untuk payung akan menimpa
arti hak akses yang sudah dipegang kedua endpoint tersebut. Kedua controller V2 **tidak disentuh**.

**1. Titik tulis (`FIN-DEC-083`, `FIN-DES-067`).** Ekspansi terjadi **saat admin memberi hak lewat
layar Akses Role**, bukan saat seeding. Tempatnya `RoleAccessController.ApplyPoliciesAsync` — satu
satunya jalur penulisan `SysAccessPolicy` di aplikasi ini, dipakai bersama oleh
`POST /role-access/policies` dan `POST /role-access/policies/copy`.

**2. Algoritma.** Bila permintaan simpan memuat pasangan payung, sebelum gerbang validasi registry
yang sudah ada, tambahkan seluruh pasangan granular yang dicakup tier payung itu (D.3 + D.4).
Seluruhnya berjalan di dalam transaksi yang sudah dibuka method tersebut, sehingga payung dan
granularnya tersimpan atau batal bersama. Idempotent: upsert sudah berkunci alami
`(Departemen, Posisi, Controller, Action)`.

**3. Penolakan yang dapat ditindaklanjuti.** Bila satu identitas granular pada peta tidak
terselesaikan di registry (sudah pensiun, tersembunyi, atau system-only), permintaan **ditolak** dan
pesannya **MUST menyebut pasangan mana** yang hilang — bukan ditulis sebagian secara diam-diam.

**4. Pencabutan.** Melepas centang payung saja **tidak** mencabut granularnya: baris granular ikut
tampil tercentang di layar dan terkirim ulang pada penyimpanan berikutnya. Mencabut granular adalah
langkah eksplisit admin. Ini perilaku yang disengaja (`FIN-DEC-083`), bukan cacat.

**5. `HasAccessAsync` tidak disentuh.** Pemeriksaan hak akses saat request tetap pencarian langsung
atas `SysAccessPolicy`. Nol perubahan pada algoritma otorisasi yang dipakai seluruh modul aplikasi.

**6. Jaminan integritas masa depan.** Setiap resource granular baru di rumpun AP/AR **wajib**
ditambahkan ke D.3 dokumen ini **dan** ke peta di kode pada perubahan yang sama.

**7. Gerbang: pembawa resource payung.** Resource payung wajib punya pembawa yang terdaftar di
registry; platform hari ini **belum dapat** mendaftarkan resource yang tidak punya satu pun endpoint.

- `FIN-OQ-038` (pilihan pembawanya) — **CLOSED 29 September 2026** oleh **`FIN-DEC-084`**: dipilih
  **perluasan `platform-authorization`** supaya resource tanpa endpoint dapat dideklarasikan lewat
  opt-in eksplisit, dengan penjaga anti-typo yang ada sekarang **tetap dipertahankan**. Membuat
  controller pembawa di Finance ditolak; membatalkan payung juga tidak dipilih.
- `FIN-OQ-039` (persetujuan dan penjadwalan perluasan itu) — **TERBUKA**, ditujukan kepada Security
  Owner + pemilik `platform-authorization`. `FIN-DEC-084` adalah keputusan **sisi Finance**: ia
  meminta, bukan menyetujui atas nama modul lain.

Sampai `FIN-OQ-039` turun, mekanisme ekspansi **MUST NOT** diimplementasikan. Ini **tidak** menahan
penyelarasan nama enam controller (D.5) yang sudah selesai, maupun pekerjaan frontend mana pun.


# AMENDMENT REVISI 13 — Pelacakan klaim penjamin: nol resource dan nol action baru

`last_changed_in`: `FIN-PERM-1.5` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-098`; dirancang `FIN-DES-072`.

## E.1 Ringkasan dampak

| Hal | Nilai |
|---|---|
| Resource baru | **NOL** |
| Action baru | **NOL** |
| Baris registry baru | **NOL** |
| Ketergantungan pada `FIN-OQ-039` (perluasan registry resource tanpa endpoint) | **TIDAK ADA** — amendment ini dapat diimplementasikan penuh sementara gerbang itu masih tertutup |

Kelima endpoint baru memakai pasangan yang **sudah terdaftar** dari pemindaian atribut source:

| Endpoint baru | Pasangan hak akses | Sudah terdaftar lewat |
|---|---|---|
| `POST /receivable-invoice-batches/{id}/claim/verify` | `FinanceReceivableInvoiceBatch : Update` | `[AccessAction("Update", ...)]` pada `FinanceReceivableInvoiceBatchesController` (`BE-FIN-039`) |
| `POST /receivable-invoice-batches/{id}/claim/approve` | `FinanceReceivableInvoiceBatch : Update` | idem |
| `POST /receivable-invoice-batches/{id}/claim/close` | `FinanceReceivableInvoiceBatch : Update` | idem |
| `GET /receivables/write-offs` | `FinanceReceivable : Read` | `FinanceReceivablesController` (`BE-FIN-018`) |
| `GET /receipts/reversed-allocations` | `FinanceReceipt : Read` | `FinanceReceiptsController` (`BE-FIN-016`) |

## E.2 Kewenangan yang **tidak** dijaga mesin hak akses

Dicatat apa adanya, karena inilah bagian yang tidak terbaca dari daftar endpoint:

| Kewenangan | Dijaga oleh | Yang **tidak** dijaganya | Risiko yang diterima |
|---|---|---|---|
| Siapa yang boleh menyatakan nominal persetujuan penjamin | `FinanceReceivableInvoiceBatch : Update` saja | Mesin hak akses **tidak** membedakan petugas yang menerbitkan tagihan dari petugas yang mencatat jawaban penjamin — satu orang dapat melakukan keduanya | **Diterima sadar** lewat `FIN-DEC-098`: owner memilih tanpa jenjang approval. Risikonya nominal persetujuan dicatat keliru atau sepihak tanpa ada pemeriksa kedua |
| Besarnya selisih yang dihapus dari buku | **Maker-checker write-off yang sudah ada** (`BE-FIN-018`), bukan oleh aksi klaim | Aksi klaim sendiri tidak pernah mengurangi piutang | Rendah — penghapusan tetap melewati penyetuju, sesuai `FIN-DES-071` |

Penegasan yang **MUST** dipegang implementasi: longgarnya wewenang pada sumbu klaim **MUST NOT**
dipakai sebagai alasan melonggarkan jenjang write-off. Keduanya proses berbeda.

## E.3 Pencatatan audit

Mengikuti konvensi project tanpa pengecualian: ketiga `POST` aksi klaim **dicatat** logger
(`EntityId`, controller, action, status); kedua `GET` baru **tidak** dicatat.

Kolom sensitif: nol kolom baru ditandai sensitif. `ClaimNote` dan `PayerClaimReference` memuat
rujukan administratif penjamin, **bukan** data medis pasien — keduanya **MUST NOT** diisi
diagnosis atau keterangan klinis, dan antarmuka **MUST NOT** mengarahkan petugas ke sana.

# AMENDMENT REVISI 13 (lanjutan) — Resource hak akses baru: piutang sewa non-pasien

`last_changed_in`: `FIN-PERM-1.6` — status `draft`, 1 Oktober 2026.
Diturunkan dari `FIN-DEC-103`; dirancang `FIN-DES-077`.

## F.1 Resource dan action baru

| Resource | Action | `[AccessPermission(...)]` persis | Dipakai endpoint |
|---|---|---|---|
| `FinanceNonPatientReceivable` | `Read` | `[AccessPermission("FinanceNonPatientReceivable", "Read")]` | `GET /`, `GET /{id}`, `GET /aging`, `GET /summary`, `GET /filters/metadata` |
| `FinanceNonPatientReceivable` | `Create` | `[AccessPermission("FinanceNonPatientReceivable", "Create")]` | `POST /` |
| `FinanceNonPatientReceivable` | `Update` | `[AccessPermission("FinanceNonPatientReceivable", "Update")]` | `PUT /{id}`, `POST /{id}/settlements`, `POST /{id}/write-off`, `POST /{id}/cancel` |

Ketiganya terdaftar lewat **pemindaian atribut biasa** karena controllernya nyata dan punya
endpoint. Berbeda dari resource payung pada `FIN-OQ-039` yang tertahan justru karena tidak punya
endpoint — amendment ini **nol ketergantungan** pada gerbang itu.

Penghapusan piutang dan pembatalan sengaja **tidak** mendapat action sendiri. `FIN-DEC-103`
menyamakan wewenangnya dengan perubahan biasa; memberinya action terpisah akan menyiratkan adanya
jenjang yang sebenarnya tidak ada, dan membuat admin menyangka ia dapat memisahkan keduanya.

## F.2 Kewenangan yang **tidak** dijaga mesin hak akses

Bagian ini adalah yang paling penting pada kapabilitas ini, dan ditulis apa adanya.

| Kewenangan | Dijaga oleh | Yang **tidak** dijaganya | Risiko yang diterima |
|---|---|---|---|
| Menghapus piutang sewa yang tidak tertagih | `FinanceNonPatientReceivable : Update` saja | **Nol pemeriksa kedua.** Petugas yang mencatat tagihan dapat menghapusnya sendiri pada hari yang sama, tanpa sepengetahuan siapa pun | **Diterima sadar** lewat `FIN-DEC-103`, sesudah konsekuensinya disodorkan. Ini **berbeda** dari piutang pasien yang memakai maker-checker |
| Mencatat pelunasan yang tidak pernah benar-benar diterima | `FinanceNonPatientReceivable : Update` saja | Tidak ada pencocokan ke rekening koran maupun kas harian, karena jalur ini sengaja dikelola terpisah dari kas (`FIN-DES-075`, `FIN-DEC-109`) | Tinggi, risiko diterima sadar oleh pemilik (`FIN-DEC-109`, `FIN-DEC-110`). Penahannya: alasan wajib, jejak `IdentityModel`, dan banner di layar. Kejadian akuntansi menunggu `FIN-OQ-044(b)` |
| Besarnya denda keterlambatan | Tidak dijaga sama sekali | Denda adalah angka yang diketik petugas; tidak ada rumus, batas atas, maupun pembanding | Diterima lewat `FIN-DEC-102` |

**Mitigasi yang tersedia tanpa mengubah keputusan mana pun:** alasan wajib diisi pada penghapusan
dan pembatalan (`FIN-VAL-158`), seluruh aksi non-`GET` tercatat logger, dan kolom audit
`IdentityModel` menyimpan siapa yang melakukannya.

**Batas penularan yang MUST dijaga:** kelonggaran pada kapabilitas ini **MUST NOT** dijadikan dasar
melonggarkan maker-checker pada `FinReceivableWriteOff`, `FinReceivableAdjustment`, atau jalur
persetujuan pembayaran mana pun yang sudah berjalan.

## F.3 Peta peran

| Peran rumah sakit | Butir hak akses yang diberikan | Catatan |
|---|---|---|
| Staf AR Finance | `FinanceNonPatientReceivable : Read`, `Create`, `Update` | Seluruh kapabilitas — `FIN-DEC-103` |
| Supervisor/Manajer Finance | `FinanceNonPatientReceivable : Read` | Pemantauan. Tidak ada aksi yang khusus menuntut jenjang ini, karena memang tidak ada jenjang |
| Peran lain | — | Tidak diberikan secara bawaan |

Pemberian sesungguhnya tetap dilakukan admin lewat layar Akses Role; tabel ini usulan, bukan seeder.

## F.4 Pencatatan audit dan kolom sensitif

`GET` tidak dicatat; `POST` dan `PUT` dicatat (`EntityId`, controller, action, status), mengikuti
konvensi project tanpa pengecualian.

Kolom sensitif: **nol**. `CounterpartyName` adalah nama badan usaha atau penyewa komersial, bukan
data pasien. `RentedObject`, `ReferenceNumber`, dan `Note` **MUST NOT** diisi data pasien atau
keterangan klinis, dan antarmuka **MUST NOT** mengarahkan petugas ke sana.

---

# Bagian G — Revisi 14: hak akses cutover, bukti, dan ambang

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.7` — status **`draft`** |
| Naik dari | `FIN-PERM-1.6` (`approved` 1 Oktober 2026) |
| Traceability | `FIN-DEC-128`..`136`; `FIN-DES-078`, `086`..`089` |
| Dampak | **Empat resource baru**, satu action baru (`Approve`) pada resource baru |
| Ketergantungan pada `FIN-OQ-039` | **Nol.** Keempat resource punya controller nyata beserta endpoint |

## G.1 Resource dan action baru

| Resource | Action | String yang dipakai |
|---|---|---|
| `FinanceSubledgerSetup` | `Read` | `[AccessPermission("FinanceSubledgerSetup", "Read")]` |
| `FinanceSubledgerSetup` | `Create` | `[AccessPermission("FinanceSubledgerSetup", "Create")]` |
| `FinanceSubledgerSetup` | `Update` | `[AccessPermission("FinanceSubledgerSetup", "Update")]` |
| `FinanceSubledgerSetup` | `Approve` | `[AccessPermission("FinanceSubledgerSetup", "Approve")]` |
| `FinanceOpeningItemBatch` | `Read` | `[AccessPermission("FinanceOpeningItemBatch", "Read")]` |
| `FinanceOpeningItemBatch` | `Create` | `[AccessPermission("FinanceOpeningItemBatch", "Create")]` |
| `FinanceOpeningItemBatch` | `Update` | `[AccessPermission("FinanceOpeningItemBatch", "Update")]` |
| `FinanceOpeningItemBatch` | `Approve` | `[AccessPermission("FinanceOpeningItemBatch", "Approve")]` |
| `FinanceTransactionProof` | `Read` | `[AccessPermission("FinanceTransactionProof", "Read")]` |
| `FinanceTransactionProof` | `Create` | `[AccessPermission("FinanceTransactionProof", "Create")]` |
| `MstDirectPaymentThreshold` | `Read` | `[AccessPermission("MstDirectPaymentThreshold", "Read")]` |
| `MstDirectPaymentThreshold` | `Update` | `[AccessPermission("MstDirectPaymentThreshold", "Update")]` |

## G.2 Atribut controller

Mengikuti pola `FinanceReceivablesController` apa adanya.

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_SUBLEDGER_SETUP",
    "Corporate Finance Management Subledger Setup", "Subledger Setup",
    AreaName = "Corporate", ControllerName = "FinanceSubledgerSetup",
    Description = "Pemetaan akun control dan saldo awal cutover", SortOrder = 70)]
[Tags("Corporate / Finance Management / Subledger Setup")]

[AccessController("CORPORATE_FINANCE_MANAGEMENT_OPENING_ITEM_BATCH",
    "Corporate Finance Management Opening Item Batch", "Opening Item Batch",
    AreaName = "Corporate", ControllerName = "FinanceOpeningItemBatch",
    Description = "Migrasi tagihan lama lewat batch spreadsheet", SortOrder = 71)]
[Tags("Corporate / Finance Management / Opening Item Batch")]

[AccessController("CORPORATE_FINANCE_MANAGEMENT_TRANSACTION_PROOF",
    "Corporate Finance Management Transaction Proof", "Transaction Proof",
    AreaName = "Corporate", ControllerName = "FinanceTransactionProof",
    Description = "Bukti pembayaran langsung piutang dan utang", SortOrder = 72)]
[Tags("Corporate / Finance Management / Transaction Proof")]

[AccessController("CORPORATE_FINANCE_MANAGEMENT_MASTER_DIRECT_PAYMENT_THRESHOLD",
    "Corporate Finance Management Direct Payment Threshold", "Master Data",
    AreaName = "Corporate", ControllerName = "MstDirectPaymentThreshold",
    Description = "Ambang nilai pembayaran langsung", SortOrder = 73)]
[Tags("Corporate / Finance Management / Master Data / Direct Payment Threshold")]
```

`SortOrder` di atas **usulan**, bukan nilai final — ia urutan tampil pada layar hak akses dan boleh
disesuaikan admin tanpa mengubah desain.

## G.3 Matriks endpoint dan pencatatan logger

Mengikuti konvensi project: `GET` **tidak** dicatat logger.

| Endpoint | Resource | Action | Dicatat logger |
|---|---|---|:---:|
| `GET /subledger-setup/control-accounts` | `FinanceSubledgerSetup` | `Read` | Tidak |
| `GET /subledger-setup/control-accounts/coverage` | `FinanceSubledgerSetup` | `Read` | Tidak |
| `POST /subledger-setup/control-accounts` | `FinanceSubledgerSetup` | `Create` | **Ya** |
| `PUT /subledger-setup/control-accounts/{id}` | `FinanceSubledgerSetup` | `Update` | **Ya** |
| `POST /subledger-setup/control-accounts/{id}/deactivate` | `FinanceSubledgerSetup` | `Update` | **Ya** |
| `GET /subledger-setup/opening-balances` | `FinanceSubledgerSetup` | `Read` | Tidak |
| `POST /subledger-setup/opening-balances` | `FinanceSubledgerSetup` | `Create` | **Ya** |
| `PUT /subledger-setup/opening-balances/{id}` | `FinanceSubledgerSetup` | `Update` | **Ya** |
| `POST /subledger-setup/opening-balances/{id}/approve` | `FinanceSubledgerSetup` | `Approve` | **Ya** |
| `POST /subledger-setup/opening-balances/{id}/lock` | `FinanceSubledgerSetup` | `Approve` | **Ya** |
| `GET /opening-item-batches` | `FinanceOpeningItemBatch` | `Read` | Tidak |
| `GET /opening-item-batches/{id}` | `FinanceOpeningItemBatch` | `Read` | Tidak |
| `GET /opening-item-batches/template` | `FinanceOpeningItemBatch` | `Read` | Tidak |
| `POST /opening-item-batches` | `FinanceOpeningItemBatch` | `Create` | **Ya** |
| `POST /opening-item-batches/{id}/validate` | `FinanceOpeningItemBatch` | `Update` | **Ya** |
| `POST /opening-item-batches/{id}/declare-accounting-opening` | `FinanceOpeningItemBatch` | `Update` | **Ya** |
| `POST /opening-item-batches/{id}/approve` | `FinanceOpeningItemBatch` | `Approve` | **Ya** |
| `POST /opening-item-batches/{id}/reject` | `FinanceOpeningItemBatch` | `Update` | **Ya** |
| `POST /transaction-proofs` | `FinanceTransactionProof` | `Create` | **Ya** — hanya `EntityId`, controller, action, status |
| `GET /transaction-proofs/{id}` | `FinanceTransactionProof` | `Read` | Tidak |
| `GET /transaction-proofs/{id}/metadata` | `FinanceTransactionProof` | `Read` | Tidak |
| `GET /master-data/direct-payment-threshold` | `MstDirectPaymentThreshold` | `Read` | Tidak |
| `PUT /master-data/direct-payment-threshold` | `MstDirectPaymentThreshold` | `Update` | **Ya** |
| `GET /receivables/{id}/movements` | `FinanceReceivable` | `Read` | Tidak |
| `GET /supplier-payables/{id}/movements` | `FinanceSupplierPayable` | `Read` | Tidak |
| `GET /daily-cash/cash-movements` | `FinanceCashManagement` | `Read` | Tidak |
| `GET /accounting-events/subledger-balances/position` | `FinanceAccountingEvent` | `Read` | Tidak |
| `GET /accounting-events/subledger-balances/{kode}/variance` | `FinanceAccountingEvent` | `Read` | Tidak |
| `POST /accounting-events/subledger-balances/restate` | `FinanceAccountingEvent` | `Create` | **Ya** |

**Payload logger MUST NOT memuat kolom bertanda sensitif** pada kamus data: `Notes` pada ketiga buku
mutasi, dan `ValidationSummaryJson` pada batch migrasi. Keduanya dapat memuat nama debitur,
supplier, atau pihak ketiga.

## G.4 Kenapa `Approve` adalah action baru, dan kenapa itu tidak bertentangan

Blueprint ini dua kali **menolak** jenjang approval: `FIN-DEC-098` (status klaim) dan `FIN-DEC-103`
(piutang sewa). Action `Approve` di sini **tidak** membalik keduanya.

| Hal | `FIN-DEC-098`/`103` | Revisi 14 |
|---|---|---|
| Yang diputuskan | Transaksi **harian** oleh staf AR | **Pembukaan buku**: saldo awal dan migrasi tagihan lama |
| Frekuensi | Berkali-kali sehari | **Satu kali** saat cutover |
| Akibat bila salah | Satu tagihan atau satu status | Seluruh rekonsiliasi Finance dan Accounting salah sejak periode pertama |
| Dapat dikoreksi | Ya, lewat jalur yang sudah ada | **Tidak** — baris `LOCKED` tidak dapat diubah |

Karena itu `Approve` dipisahkan dari `Update`: ia menandai tindakan yang tidak dapat ditarik.
Pemisahan ini **MUST NOT** dipakai sebagai dasar menambahkan jenjang approval pada transaksi harian.

## G.5 Hak akses yang TIDAK dijaga mesin, dicatat apa adanya

| Yang tidak dijaga | Akibatnya | Mitigasi yang ada |
|---|---|---|
| Satu orang dapat memegang `Create` **dan** `Approve` sekaligus | Maker-checker pada saldo awal dan batch migrasi dapat dilewati satu orang | Mesin hak akses tidak mengenal pemisahan tugas. Pencegahannya **pemberian hak** oleh admin, dan itu **MUST** disebutkan saat menyerahkan modul |
| Perubahan ambang tidak punya jenjang | Pejabat berwenang dapat menaikkannya lalu membayar di bawahnya | `ChangeReason` wajib dan tercatat logger (`FIN-DEC-134`) |
| Siapa boleh melihat berkas bukti | Hak akses hanya membedakan `Read` dan `Create`, bukan per pemilik transaksi | **Diputuskan revisi 15** — `FIN-DEC-139` menerima batas ini secara sadar. Rinciannya `H.3` |
| Pembayaran dipecah di bawah ambang | Tidak terdeteksi | Diterima sadar (`FIN-DEC-134`) |

## G.6 Nol resource untuk hosted service

Ketiga hosted service **tidak** mendapat resource hak akses: mereka tidak punya endpoint dan tidak
dipanggil pengguna. Kredensial yang mereka pakai untuk memanggil kotak masuk Accounting adalah
**akun layanan**, dan mekanismenya masih terbuka bersama Platform dan Accounting (G3) — **bukan**
bagian kontrak hak akses ini.

Pemicu manual untuk worker pengiriman **sengaja tidak dibuat** (`FIN-API-1.5` bagian `F.9`), sehingga
tidak ada permukaan hak akses yang dapat memutar gerbang `FIN-DES-078`.

---

# AMENDMENT REVISI 15 — Hak akses berkas bukti dan dua format migrasi

`last_changed_in`: `FIN-PERM-1.8` — status `draft`, 2 Oktober 2026.
Diturunkan dari `FIN-DEC-139`, `FIN-DEC-140`; dirancang `FIN-DES-092`, `FIN-DES-093`.
Dampak kompatibilitas: **nol resource baru, nol action baru**.

## H.1 Nol resource dan nol action baru

| Hal | Nilai |
|---|---|
| Resource baru | **Nol.** `FinanceTransactionProof` (`Read`, `Create`) dan `FinanceOpeningItemBatch` (`Read`, `Create`, `Update`, `Approve`) sudah didaftarkan revisi 14 bagian `G.1` |
| Action baru | **Nol.** Membuka bagian unggah bukti tidak menambah action — ia memakai `Create` yang sudah terdaftar |
| Atribut controller | **Nol perubahan** dari `G.2` |

**Kenapa tidak ada action `Delete` maupun `Update` pada bukti.** `FIN-DEC-139` melarang penggantian
bukti, dan `FIN-DES-092` menerjemahkannya menjadi **nol endpoint** `PUT`/`DELETE`. Action yang tidak
punya endpoint **MUST NOT** didaftarkan: ia akan muncul pada layar Akses Role sebagai kemampuan yang
dapat dicentang padahal tidak menjalankan apa pun.

## H.2 Pencatatan logger

| Jalur | Yang dicatat | Yang **MUST NOT** dicatat |
|---|---|---|
| `POST /transaction-proofs` | `ProofId`, `ProofType`, `SizeBytes`, `MediaType`, pengunggah, waktu | **Isi berkas**, dan **`OriginalFileName` apa adanya** bila memuat nama orang — dicatat sesudah dipotong, bukan utuh |
| `GET /transaction-proofs/{id}` | `ProofId`, pengunduh, waktu | Isi berkas |
| Percobaan jalur keluar akar penyimpanan (`FIN-VAL-221`) | Percobaannya, pengunggah, dan jalur yang diminta | — ini satu-satunya tempat jalur mentah **memang** dicatat, karena ia bukti percobaan |
| `POST /opening-item-batches` | `BatchId`, `SourceFormat`, `ItemKind`, jumlah baris, pengunggah | Isi baris — `ValidationSummaryJson` dapat memuat nama debitur/supplier dan sudah bertanda **Sensitif** pada kamus data |

## H.3 Kewenangan yang TIDAK dijaga mesin hak akses — batas yang diterima sadar

Satu baris pada `G.5` kini punya keputusannya, dan ia dicatat lengkap di sini karena **MUST**
disampaikan saat menyerahkan modul.

| Hal | Keadaan pada rilis pertama |
|---|---|
| Yang dijaga | Jalur unggah dijaga `FinanceTransactionProof : Create`; jalur unduh dijaga `FinanceTransactionProof : Read` |
| Yang **tidak** dijaga | **Pembatasan per pemilik transaksi.** Staf AR/AP mana pun yang memegang `Read` dapat mengunduh bukti pembayaran transaksi yang **bukan** miliknya — termasuk transaksi unit atau rekan kerja lain |
| Kenapa diterima | Pembatasan per pemilik menuntut mekanisme hak akses yang **belum dimiliki platform**. Menambahkannya lebih dulu berarti menahan `EPIC FIN-23` lagi, sedangkan jalur pembayaran langsung sudah berjalan tanpa bukti sama sekali hari ini — keadaan yang lebih buruk |
| Mitigasi yang ada | Jalur unduh tetap bergerbang hak akses (bukan terbuka); isi berkas **MUST NOT** masuk logger; setiap unduhan tercatat beserta pengunduhnya |
| Yang **MUST** dilakukan saat serah terima | Batas ini **MUST** disampaikan eksplisit kepada pemilik dan kepada admin yang memberi hak, bukan ditemukan sendiri belakangan. Pemberian `FinanceTransactionProof : Read` karena itu **SHOULD** dibatasi pada peran yang memang perlu melihat bukti |
| Kapan ditinjau ulang | Ketika platform punya mekanisme hak akses per pemilik data (`FIN-OQ-068` bersinggungan). Peninjauannya keputusan tersendiri, bukan efek samping task mana pun |

## H.4 Nol dampak hak akses dari dukungan dua format

| Yang mungkin disangka | Kenyataannya |
|---|---|
| Format XLSX butuh hak akses sendiri | **Tidak.** `FinanceOpeningItemBatch : Create` menjaga unggahan, apa pun formatnya |
| Unduh templat butuh action sendiri | **Tidak.** `Read` yang sudah terdaftar menjaga `GET /template`, dan ruas `format` tidak mengubah kewenangan |
| Paket pembaca XLSX membawa permukaan baru yang perlu digerbang | **Tidak.** Ia dipakai di dalam proses, tidak memperkenalkan endpoint, port, maupun jalur berkas baru selain yang sudah dijaga |

---

# AMENDMENT REVISI 16 — Nol resource baru, satu pemberian hak peran yang berubah

`last_changed_in`: `FIN-PERM-1.8` — **status tidak berubah**, 4 Oktober 2026.
Diturunkan dari `FIN-DEC-147`; dirancang `FIN-DES-094`..`098`.
Dampak kompatibilitas: **nol resource baru, nol action baru**.

## I.1 Kenapa versi kontrak ini TIDAK dinaikkan

Revisi 16 tidak menambah satu pun resource maupun action. `MstDirectPaymentThreshold` sudah punya
`Read` dan `Update` sejak `FIN-PERM-1.8` G.1, dan keduanya dipakai apa adanya. Menaikkan nomor versi
hanya untuk menandai pass ini akan membuat pembaca mencari perubahan yang tidak ada.

## I.2 Satu pemberian hak peran yang MUST dikerjakan admin

`FIN-DEC-147` menetapkan **angka ambang ditampilkan kepada staf AR/AP**. Mesin hak akses sudah mampu
melakukannya tanpa perubahan apa pun; yang dibutuhkan adalah **pemberian hak**:

| Peran | Hak yang perlu diberikan | Akibat bila tidak diberikan |
|---|---|---|
| Staf AR | `MstDirectPaymentThreshold : Read` | Layar pembayaran langsung jatuh ke peringatan **tanpa** menyebut angka ambang |
| Staf AP | `MstDirectPaymentThreshold : Read` | Sama |
| Pejabat berwenang ambang | `MstDirectPaymentThreshold : Read` **dan** `Update` | Tidak dapat menetapkan maupun mengubah ambang |

**Batas yang tetap berlaku.** Pemegang `Read` saja **tidak** melihat kendali ubah pada layar master ambang;
pembatasan itu dijaga layar, dan backend tetap menolak `PUT` tanpa `Update`.

## I.3 Risiko yang diperlebar dengan sadar

`FIN-PERM-1.7` G.5 sudah mencatat bahwa pembayaran yang dipecah di bawah ambang tidak terdeteksi, dan
mitigasinya hanya jejak mutasi. `FIN-DEC-147` **memperlebar** risiko itu: angka ambang kini diketahui
staf yang mencatat pembayaran, sehingga memecah pembayaran menjadi lebih mudah dilakukan dengan sengaja.

Pemilik memilih ini dengan sadar, dengan pertimbangan bahwa staf yang tahu batasnya lebih sedikit
mengirim pembayaran yang akan ditolak. **MUST** disampaikan saat menyerahkan modul, bersama batas G.5
yang sudah ada.

## I.4 Pencatatan logger — tidak berubah

Perubahan ambang tetap dicatat `LoggerService.AuditAsync` beserta nominal, alasan, dan pelakunya.
Nama pengubah yang kini dikirim pada respons **tidak** menambah apa pun ke logger — ia dibaca saat
menyusun respons dan bukan data baru.

---

# AMENDMENT REVISI 17 — Piutang Manfaat Karyawan, sisi Finance (bagian O)

| Field | Nilai |
|---|---|
| Contract version | `FIN-PERM-1.9` |
| `last_changed_in` | `FIN-PERM-1.9` — AMENDMENT REVISI 17, 5 Oktober 2026 (bagian O) |
| Status | **`approved`** — disetujui pemilik (Yasmin, 5 Oktober 2026) |
| Owner | Security Owner bersama Yasmin (Product/Domain Owner Finance) |
| `approved_by` / `approved_at` | Yasmin / 2026-10-05 |
| Input revision | `00-interview-decisions.md` `FIN-DEC-162`..`179`; `02-backend-architecture.md` bagian O |
| Dampak kompatibilitas | **Dua resource baru** beserta sembilan action. Nol resource yang sudah ada berubah nama, berubah makna, atau kehilangan action |

String `[AccessPermission(...)]` ditulis apa adanya agar implementer menyalin, bukan menerjemahkan.

## O.1 Dua resource baru

| `ModuleCode` | `ControllerName` | `DisplayName` | Controller |
|---|---|---|---|
| `CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_INSTALLMENT_PLAN` | `FinanceReceivableInstallmentPlan` | Perjanjian Angsuran Piutang | `FinanceReceivableInstallmentPlansController` |
| `CORPORATE_FINANCE_MANAGEMENT_BENEFIT_SETTLEMENT` | `FinanceBenefitSettlement` | Pelunasan Internal Manfaat Karyawan | `FinanceBenefitSettlementsController` |

Bentuk atribut kelasnya mengikuti yang berjalan pada `FinanceReceivablesController`:

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_INSTALLMENT_PLAN",
    "Corporate Finance Management Receivable Installment Plan", "Perjanjian Angsuran Piutang",
    AreaName = "Corporate", ControllerName = "FinanceReceivableInstallmentPlan",
    Description = "Perjanjian pembayaran bertahap piutang pegawai beserta jadwalnya", SortOrder = 31)]
```

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_BENEFIT_SETTLEMENT",
    "Corporate Finance Management Benefit Settlement", "Pelunasan Internal Manfaat Karyawan",
    AreaName = "Corporate", ControllerName = "FinanceBenefitSettlement",
    Description = "Penutupan berkala piutang porsi manfaat yang ditanggung rumah sakit", SortOrder = 32)]
```

## O.2 Action per endpoint

Argumen pertama `[AccessPermission]` **MUST** sama persis dengan `ControllerName`, dan argumen keduanya
**MUST** sama persis dengan argumen pertama `[AccessAction]` pada method yang sama. Menyimpang berarti
`403` permanen yang **tidak dapat** diperbaiki dari layar Akses Role.

### O.2.1 `FinanceReceivableInstallmentPlan`

| Endpoint | `[AccessAction]` | `[AccessPermission(...)]` | `AccessType` |
|---|---|---|---|
| `POST /receivables/{receivableId}/installment-plans` | `[AccessAction("Create", "Create Receivable Installment Plan", AccessType = AccessTypes.Create, SortOrder = 2)]` | `[AccessPermission("FinanceReceivableInstallmentPlan", "Create")]` | `Create` |
| `GET /receivables/{receivableId}/installment-plans` | `[AccessAction("Read", "Read Receivable Installment Plan", AccessType = AccessTypes.Read, SortOrder = 1)]` | `[AccessPermission("FinanceReceivableInstallmentPlan", "Read")]` | `Read` |
| `GET /receivable-installment-plans` | `Read` (sama) | `[AccessPermission("FinanceReceivableInstallmentPlan", "Read")]` | `Read` |
| `GET /receivable-installment-plans/{id}` | `Read` (sama) | `[AccessPermission("FinanceReceivableInstallmentPlan", "Read")]` | `Read` |
| `POST /receivable-installment-plans/{id}/approve` | `[AccessAction("Approve", "Approve Receivable Installment Plan", AccessType = AccessTypes.Update, SortOrder = 3)]` | `[AccessPermission("FinanceReceivableInstallmentPlan", "Approve")]` | `Update` |
| `POST /receivable-installment-plans/{id}/reject` | `[AccessAction("Reject", "Reject Receivable Installment Plan", AccessType = AccessTypes.Update, SortOrder = 4)]` | `[AccessPermission("FinanceReceivableInstallmentPlan", "Reject")]` | `Update` |
| `POST /receivable-installment-plans/{id}/cancel` | `[AccessAction("Cancel", "Cancel Receivable Installment Plan", AccessType = AccessTypes.Update, SortOrder = 5)]` | `[AccessPermission("FinanceReceivableInstallmentPlan", "Cancel")]` | `Update` |

### O.2.2 `FinanceBenefitSettlement`

| Endpoint | `[AccessAction]` | `[AccessPermission(...)]` | `AccessType` |
|---|---|---|---|
| `GET /benefit-settlements` dan `GET /benefit-settlements/{id}` | `[AccessAction("Read", "Read Benefit Settlement", AccessType = AccessTypes.Read, SortOrder = 1)]` | `[AccessPermission("FinanceBenefitSettlement", "Read")]` | `Read` |
| `POST /benefit-settlements/preview` | `Read` (sama) — hanya menghitung, nol perubahan data | `[AccessPermission("FinanceBenefitSettlement", "Read")]` | `Read` |
| `POST /benefit-settlements` | `[AccessAction("Create", "Create Benefit Settlement", AccessType = AccessTypes.Create, SortOrder = 2)]` | `[AccessPermission("FinanceBenefitSettlement", "Create")]` | `Create` |
| `POST /benefit-settlements/{id}/post` | `[AccessAction("Post", "Post Benefit Settlement", AccessType = AccessTypes.Update, SortOrder = 3)]` | `[AccessPermission("FinanceBenefitSettlement", "Post")]` | `Update` |
| `POST /benefit-settlements/{id}/cancel` | `[AccessAction("Cancel", "Cancel Benefit Settlement", AccessType = AccessTypes.Update, SortOrder = 4)]` | `[AccessPermission("FinanceBenefitSettlement", "Cancel")]` | `Update` |

**`preview` memakai `Read`, bukan `Create`, dengan sengaja.** Ia hanya menghitung dan tidak mengubah
apa pun, sehingga petugas yang hanya berhak membaca tetap dapat memeriksa angka sebelum ada yang
menerbitkannya.

### O.2.3 Status bebas tanggungan — nol resource baru

| Endpoint | `[AccessPermission(...)]` | Keterangan |
|---|---|---|
| `GET /receivables/clearance/{benefitOwnerId}` | `[AccessPermission("FinanceReceivable", "Read")]` | Menempel pada controller piutang yang sudah ada |
| `GET /receivables/clearance` | `[AccessPermission("FinanceReceivable", "Read")]` | Sama |

Keduanya memakai resource dan action yang **sudah terdaftar**. Pilihan ini sengaja: controller baru
dengan `ControllerName` yang sama akan mendaftarkan satu modul **dua kali** di layar Akses Role.

## O.3 Jejak audit

| Aksi | Dicatat | Payload log |
|---|---|---|
| Mengajukan perjanjian | **Ya** | `EntityId`, controller, action, status |
| Menyetujui, menolak, membatalkan perjanjian | **Ya** | Sama, ditambah status sebelum dan sesudah |
| Memposting hasil potongan gaji | **Ya** | Sama. **MUST NOT** memuat nama pegawai maupun nominal gaji |
| Membuat, menerbitkan, membatalkan pelunasan internal | **Ya** | Sama, ditambah periode dan jumlah baris yang ditutup |
| Membaca daftar, rincian, hasil hitung awal, dan status bebas tanggungan | **Tidak** | GET tidak dicatat, mengikuti konvensi modul |

Kolom bertanda **Sensitif** pada kamus data — `BenefitOwnerId`, `BenefitRelationship`,
`AgreementDocumentPath`, dan ruas alasan berisi teks bebas — **MUST NOT** masuk custom logger. Jejak
audit database lewat `IdentityModel` tetap terpisah dari logging aplikasi (`QBE-AUD-001`).

## O.4 Prasyarat pemberian hak akses

| Prasyarat | Pemilik | Mengapa |
|---|---|---|
| Kedua resource baru **MUST** muncul di layar Pengaturan → Manajemen Role → Akses Role sebelum ada peran yang dapat memakainya | Admin dan Platform | Hak akses ditentukan admin lewat layar itu, bukan oleh kode |
| Hak `Approve` **MUST** diberikan kepada peran yang **berbeda** dari pemegang `Create` | Admin, atas arahan pemilik Finance | Bila satu peran memegang keduanya, satu orang dapat mengajukan lalu menyetujui — menggugurkan maksud `FIN-DEC-166`. Check constraint tetap menolaknya di tingkat data, tetapi pemberian hak yang benar mencegahnya lebih awal |
| Hak `Post` pada pelunasan internal **MUST** dibatasi peran penutupan periode | Admin, atas arahan pemilik Finance | Penerbitan menutup banyak kartu piutang sekaligus dan memicu beban benefit |

---

# AMENDMENT REVISI 18 — Piutang Manfaat Karyawan: Hak Akses Sinkronisasi Payroll & Migrasi NIP (`FIN-PERM-1.10`)

```yaml
contract_version: FIN-PERM-1.10
last_changed_in: Revisi 18 (6 Oktober 2026)
status: draft
input_revision: 00-interview-decisions.md (FIN-DEC-189..FIN-DEC-202)
```

## P.1 Resource dan Action Tambahan

| Resource | Action | String yang Dipakai | Kegunaan |
|---|---|---|---|
| `FinanceReceivable` | `Update` | `[AccessPermission("FinanceReceivable", "Update")]` | Menerima kiriman hasil potongan penggajian HR (`POST /receivables/installments/payroll-results`) dan notifikasi pemisahan pegawai |
| `FinanceReceivableMigration` | `Create` | `[AccessPermission("FinanceReceivableMigration", "Create")]` | Mengunggah dan memvalidasi berkas impor/migrasi piutang karyawan berbasis NIP (`POST /receivables/migration-batches/employee`) |

## P.2 Atribut Controller Baru

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_PAYROLL_SYNC",
    "Corporate Finance Management Receivable Payroll Sync", "Sinkronisasi Payroll Piutang",
    AreaName = "Corporate", ControllerName = "FinanceReceivablesPayroll",
    Description = "Penerima laporan pemotongan penggajian HR dan notifikasi pemisahan pegawai", SortOrder = 33)]
```

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_MIGRATION",
    "Corporate Finance Management Receivable Migration", "Migrasi Piutang Karyawan",
    AreaName = "Corporate", ControllerName = "FinanceReceivableMigration",
    Description = "Unggah dan validasi batch migrasi saldo lama piutang karyawan berdasar NIP", SortOrder = 34)]
```

## P.3 Jejak Audit & Kolom Sensitif

1. **Kiriman Payroll**: Tercatat logger sistem (`EntityId = InstallmentId`, status, nominal potong). **NOL** data nominal gaji pokok pegawai yang masuk ke log.
2. **Unggahan Migrasi**: Tercatat nama batch, jumlah baris berhasil/gagal, dan total nominal kontrol.


---

# AMENDMENT REVISI 19 — Piutang Manfaat Karyawan: Hak Akses Benefit HR, Pencarian Registrasi, dan Pilihan Pegawai (`FIN-PERM-1.11`)

```yaml
contract_version: FIN-PERM-1.11
last_changed_in: Revisi 19 (13 Oktober 2026)
status: approved
approved_by: Pemilik Finance dan HR (pengguna sesi); konfirmasi pemilik Billing dan Registrasi belum turun
approved_at: 2026-10-13
input_revision: 00-interview-decisions.md (FIN-DEC-204..FIN-DEC-210)
input_hash: e2e7139b4944fd1d   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 19
```

Berkas ini tidak mendaftar ulang endpoint. Pemetaan endpoint ke hak akses ada pada kolom **Hak akses**
`contracts/api-contract.md` bagian `R`. Yang ditulis di sini adalah yang tidak dapat diturunkan dari daftar endpoint.

## R.1 Resource dan Action Tambahan

| Resource | Action | Kegunaan |
|---|---|---|
| `EmployeeBenefitEnrollment` | `Read`, `Create`, `Update`, `Submit`, `Approve`, `Activate`, `Cancel` | Mengelola enrollment benefit pegawai di HR |
| `EmployeeBenefitDependent` | `Read`, `Create`, `Request`, `Verify`, `Reject`, `End` | Mendaftarkan dan memverifikasi tanggungan benefit |
| `EmployeeBenefitLookup` | `Read` | Pencarian pegawai dan pemeriksaan kelayakan oleh Registrasi |
| `BillingFinalization` | `Create` (sudah ada) | Juga mencakup pencatatan pilihan pegawai pada finalisasi — **tidak** ada butir hak akses baru |
| `PatientCompanyGuarantor` | `Create`, `Update` (sudah ada) | Juga mencakup penautan kartu ke pegawai dan keluarga |

Penambahan baris `Resource`/`Action` ke seeder hak akses adalah bagian pekerjaan task backend yang membuat controller-nya.
Aturan "jangan menyelesaikan masalah visibilitas FE dengan melemahkan otorisasi backend" tetap berlaku.

## R.2 Atribut Controller Baru

Nilai `SortOrder` ditetapkan saat eksekusi mengikuti nomor urut kosong berikutnya pada seeder.

```csharp
[AccessController("CORPORATE_HUMAN_RESOURCE_BENEFIT_ENROLLMENT",
    "Corporate Human Resource Benefit Enrollment", "Enrollment Benefit Pegawai",
    AreaName = "Corporate", ControllerName = "EmployeeBenefitEnrollment",
    Description = "Enrollment benefit pegawai dan buku mutasi plafon", SortOrder = /* ditetapkan saat eksekusi */)]
```

```csharp
[AccessController("CORPORATE_HUMAN_RESOURCE_BENEFIT_DEPENDENT",
    "Corporate Human Resource Benefit Dependent", "Tanggungan Benefit Pegawai",
    AreaName = "Corporate", ControllerName = "EmployeeBenefitDependent",
    Description = "Pendaftaran dan verifikasi tanggungan benefit", SortOrder = /* ditetapkan saat eksekusi */)]
```

```csharp
[AccessController("HEALTH_SERVICE_REGISTRATION_EMPLOYEE_BENEFIT_LOOKUP",
    "Health Service Registration Employee Benefit Lookup", "Pencarian Pegawai Benefit",
    AreaName = "HealthServices", ControllerName = "EmployeeBenefitLookup",
    Description = "Pencarian pegawai dan pemeriksaan kelayakan penjamin internal", SortOrder = /* ditetapkan saat eksekusi */)]
```

## R.3 Peta peran ke butir hak akses

| Peran rumah sakit | Butir hak akses |
|---|---|
| Petugas benefit HR | `EmployeeBenefitEnrollment : Read, Create, Update, Submit`; `EmployeeBenefitDependent : Read, Create, Request` |
| Pejabat benefit HR | `EmployeeBenefitEnrollment : Read, Approve, Activate, Cancel`; `EmployeeBenefitDependent : Read, Verify, Reject, End` |
| Petugas Registrasi | `EmployeeBenefitLookup : Read`; `PatientCompanyGuarantor : Create, Update` |
| Kasir Billing | `BillingFinalization : Read, Create` (sudah ada) |
| Petugas Finance | Tidak ada butir baru; tidak membaca saldo plafon |

## R.4 Kewenangan yang tidak dapat dijaga mesin hak akses

| Kewenangan | Penjaga | Yang **tidak** dijaga | Risiko |
|---|---|---|---|
| Pengaju ≠ penyetuju enrollment | Pemberian hak berbeda peran, ditegakkan juga di service | Satu orang memegang dua peran | Enrollment disetujui oleh pembuatnya. Hak `Submit` dan `Approve` **MUST** diberikan ke peran berbeda |
| Saldo plafon hanya terlihat Billing dan HR | Respons Registrasi tidak memuat saldo | Petugas Registrasi yang juga berperan Billing | Saldo terlihat dari layar Billing, bukan dari layar Registrasi — dapat diterima |
| Pilihan pegawai (jadikan utang) | `BillingFinalization : Create` saja | Siapa yang boleh mencatat pilihan; tidak ada butir hak akses terpisah | Kasir mana pun yang boleh finalisasi dapat mencatat pilihan atas nama pegawai. Penjagaan ada pada jejak audit; bila pemilik menginginkan hak terpisah, tambahkan butir baru pada revisi berikutnya (`FIN-OQ-108`) |
| Pengurangan plafon oleh Billing | Layanan HR hanya dapat dipanggil dari alur finalisasi | Pemanggilan lain di kode | Tinjauan kode: layanan tidak diekspos sebagai endpoint |

## R.5 Jejak audit

| Kejadian | Pencatatan |
|---|---|
| Buat, ubah, dan setiap perpindahan status enrollment dan tanggungan | Logger sistem (`EntityId`, jenis operasi, status baru) dan kolom jejak pada model |
| Pemakaian dan pengembalian plafon | **Buku mutasi** (`HrdBenefitBalanceMovement`) — tahan lama, hanya menambah, tidak dihapus. Memuat saldo sebelum dan sesudah |
| Pilihan pegawai pada finalisasi | `DeferredPatientAmount` pada baris serah terima beserta pelaku finalisasi |
| Pencarian pegawai | Logger **tanpa** kata kunci dan **tanpa** hasil; hanya jumlah hasil |

## R.6 Kolom sensitif dan masa simpan

| Kolom | Penanda | Aturan |
|---|---|---|
| `MstPatientCompanyGuarantor.EmployeeId`, `FamilyMemberId`, `BenefitRelationship` | Sensitif | Tidak masuk log; tidak dipakai sebagai contoh berisi data asli |
| `RegPatientEncounterGuarantor.EmployeeIdSnapshot`, `FamilyMemberIdSnapshot`, `BenefitRelationshipSnapshot` | Sensitif | Sama |
| NIK dan nama pada respons pencarian | Sensitif | NIK tersamar; tidak masuk log |
| Saldo dan mutasi plafon | Finansial | Hanya Billing dan HR; masa simpan mengikuti kebijakan data keuangan rumah sakit (belum ditetapkan; tidak dihapus oleh sistem) |

---

# AMENDMENT REVISI 20 — Hak Akses Jembatan Manual Potong Gaji (`FIN-PERM-1.12`)

```yaml
contract_version: FIN-PERM-1.12
last_changed_in: Revisi 20 (13 Oktober 2026)
status: approved
approved_by: Pemilik Finance, HR, dan Billing (pengguna sesi); konfirmasi pemilik Registrasi belum turun
approved_at: 2026-10-13
input_revision: 00-interview-decisions.md (FIN-DEC-218, 220..222)
input_hash: f2fec7d9698146aa   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 20
```

## S.1 Resource dan Action Tambahan

| Resource | Action | Kegunaan |
|---|---|---|
| `FinancePayrollDeductionBatch` | `Read`, `Create`, `Submit`, `Approve`, `ApproveCorrection`, `Reject`, `Cancel` | Jadwal potongan, unggah dan pengesahan hasil potongan manual |
| `PayrollDeductionCutover` | `Read`, `Create` | Menetapkan periode pertama yang ditangani mesin payroll |
| `BillingFinalization` | `Create` (sudah ada) | Mencakup isian nama pemberi persetujuan (`FIN-DEC-218`); tanpa butir baru |

## S.2 Atribut Controller Baru

Nilai `SortOrder` ditetapkan saat eksekusi mengikuti nomor urut kosong berikutnya pada seeder.

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_PAYROLL_DEDUCTION_BRIDGE",
    "Corporate Finance Management Receivable Payroll Deduction Bridge", "Potong Gaji Manual",
    AreaName = "Corporate", ControllerName = "FinancePayrollDeductionBatch",
    Description = "Jadwal potongan per periode dan batch hasil potongan manual", SortOrder = /* ditetapkan saat eksekusi */)]
```

```csharp
[AccessController("CORPORATE_FINANCE_MANAGEMENT_MASTER_DATA_PAYROLL_DEDUCTION_CUTOVER",
    "Corporate Finance Management Payroll Deduction Cutover", "Peralihan Potong Gaji ke Mesin Payroll",
    AreaName = "Corporate", ControllerName = "PayrollDeductionCutover",
    Description = "Periode pertama yang ditangani mesin payroll", SortOrder = /* ditetapkan saat eksekusi */)]
```

## S.3 Peta peran

| Peran | Butir hak akses |
|---|---|
| Staf piutang Finance | `FinancePayrollDeductionBatch : Read, Create, Submit, Cancel` |
| Penyelia piutang Finance | `FinancePayrollDeductionBatch : Read, Approve, Reject` |
| Pejabat Finance | `FinancePayrollDeductionBatch : Read, ApproveCorrection, Reject`; `PayrollDeductionCutover : Read, Create` |
| Petugas penggajian (HR) | Tidak ada butir pada sistem ini selama jembatan; menerima berkas jadwal dari Finance |

## S.4 Kewenangan yang tidak dapat dijaga mesin hak akses

| Kewenangan | Penjaga | Yang tidak dijaga | Risiko |
|---|---|---|---|
| Pengaju ≠ pengesah batch | Pemberian hak berbeda peran **dan** check constraint `SubmittedBy <> ApprovedBy` | — | Rendah |
| Hasil yang dicatat sama dengan potongan nyata | Bukti laporan penggajian, total kontrol, kelengkapan, dua orang | Laporan penggajian yang memang salah | Ditangani koreksi berotorisasi |
| Penetapan peralihan setelah mesin benar-benar siap | Alasan wajib; hak hanya pejabat | Penetapan terlalu dini | Batch manual periode itu tertolak; nilai dapat dimajukan, tidak dapat dimundurkan melewati batch disahkan |

## S.5 Jejak audit dan kolom sensitif

| Kejadian / kolom | Aturan |
|---|---|
| Unggah, ajukan, sahkan, tolak, batalkan batch; tetapkan peralihan | Logger sistem (`EntityId`, status) dan kolom pelaku pada model |
| Penerapan baris | Mutasi `POTONGAN-GAJI` / `PEMBALIKAN-POTONGAN-GAJI` (tahan lama) |
| Berkas dan bukti laporan penggajian | Disimpan lewat mekanisme bukti transaksi; **tidak** masuk log |
| NIP dan nama pada baris batch | Sensitif; tidak masuk log |
| `BilArHandoff.DeferredConsentGivenBy` | Sensitif (nama orang); tidak masuk log |

## V. Revisi 22 (3 November 2026) — Benefit RS

```yaml
last_changed_in: FIN-PERM-1.13
status: approved
owner: Pemilik HR dan Registrasi (pengguna sesi); pemilik Akses Role
approved_by: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_at: 2026-11-03
input_revision: FIN-DEC-233, 246, 255, 256; FIN-DES-109, 120, 121
compatibility: Dua butir izin baru. Tidak ada izin yang dihapus. FIN-VAL-271 (pemisahan pengaju/penyetuju) tidak lagi ditegakkan.
```

Pemetaan endpoint ke hak akses hidup di `api-contract.md` bagian V (kolom Hak akses), tidak diulang di sini.

### V.1 Cara kerja hak akses (tidak berubah)

| Unsur | Rujukan source |
|---|---|
| `[AccessPermission("Resource", "Action")]` satu per method (atribut tanpa `AllowMultiple`) | `Attributes/AccessPermissionAttribute.cs:30` |
| Identitas izin diturunkan dari atribut | `Services/Security/PermissionRegistryDescriptor.cs` |
| Baris izin didaftarkan otomatis saat aplikasi mulai | `Seeders/AccessMenuSeeder.cs:39` |
| Pemberian izin ke peran | Layar Akses Role (admin mencentang) |

### V.2 Butir izin baru

| Resource | Action | Untuk | Catatan |
|---|---|---|---|
| `EmployeeBenefitEnrollment` | `SyncPatientCard` | Sinkronkan ulang kartu penjamin pasien | `[AccessAction("SyncPatientCard", "Sync Patient Card", AccessType = AccessTypes.Update)]` |
| `EmployeeBenefitCardSync` | `Read` | Daftar kerja Registrasi | Resource baru pada `[AccessController]` controller baru |

Endpoint Ajukan Benefit memakai butir yang sudah ada `EmployeeBenefitEnrollment : Create` (`FIN-DES-109`).

### V.3 Peta peran

| Peran rumah sakit | Butir hak akses |
|---|---|
| Staf HR (pengaju) | `EmployeeBenefitEnrollment : Read`, `Create`; `EmployeeBenefitLookup : Read` |
| HRD (penyetuju) | `EmployeeBenefitEnrollment : Read`, `Approve`, `Activate`, `Cancel`, **`SyncPatientCard`** |
| Petugas Registrasi | `PatientCompanyGuarantor : Read`, `Create`, `Update`, `CreateInternalBenefitCard`; `EmployeeBenefitLookup : Read`; **`EmployeeBenefitCardSync : Read`**; `PatientEncounter : Create` |
| Kasir | `BillingInvoice : Update` (ganti penanggung; tidak berubah) |
| Akun layanan sistem | Tidak memakai izin HTTP; aktor pada audit penjadwal |

### V.4 Kewenangan yang tidak dapat dijaga mesin hak akses

| Penjaga aturan bisnis | Yang dijaganya | Yang **tidak** dijaganya | Risiko |
|---|---|---|---|
| Tidak ada pemisahan pengaju dan penyetuju (`FIN-DEC-233`) | — | Satu orang dapat mengajukan, menyetujui, dan mengaktifkan plafon | Diterima pemilik; diimbangi audit dua aktor |
| Pencocokan ketat otomatis (`FIN-DEC-237`, `250`) | Kartu hanya ke pasien yang terbukti sama | Data pasien yang salah sejak awal (NIK dan tanggal lahir sama-sama salah ke orang lain) | Diimbangi cek ulang kunjungan dan pencabutan |
| Cek ulang identitas saat kunjungan (`FIN-DEC-256`) | Perubahan identitas sesudah kartu terpasang | Kartu manual dan kartu lama; kunjungan yang mewarisi pembayaran (`FIN-OQ-129`) | Sengaja dibatasi pemilik |
| Gagal tertutup bila HR tidak terbaca | Kartu tidak dipasang, kunjungan tidak lolos validasi kartu | — | Pasien tetap bisa didaftarkan sebagai Pasien Umum |

### V.5 Audit dan jejak tahan lama

| Kejadian | Lapisan | Payload yang boleh |
|---|---|---|
| `Enrollment.SubmittedNew`, `Enrollment.Approved`, `Enrollment.Activated` (termasuk oleh sistem), `Enrollment.ActivationSkipped`, `Enrollment.Cancelled` | `LoggerService.AuditAsync` (pola yang sudah ada) | `EnrollmentId`, status, `ActorUserId` |
| `CardSync.Synced`, `CardSync.WaitingPatient`, `CardSync.OnHold`, `CardSync.Failed`, `CardSync.Revoked`, `CardSync.ManualResync`, `CardSync.CardDeactivatedOnCancel` | Audit + catatan `PatEmployeeBenefitCardSync` | `SyncId`, `EnrollmentId`, status, kode alasan, `ActorUserId` |
| `VisitCard.RejectedIdentityMismatch` | Audit | `PatientCompanyGuarantorId`, kode alasan, `ActorUserId` |

Pengecualian dari konvensi "GET tidak dicatat": tidak ada. Penjadwal (bukan HTTP) **wajib** mencatat ringkasan
putaran: jumlah diproses, berhasil, ditahan, gagal.

### V.6 Kolom sensitif dan masa simpan

| Kolom | Alasan sensitif | Aturan |
|---|---|---|
| `MstPatient.IdentityNumber`, `BirthDate`; `MstEmployee/MstDoctor.IdentityNumber`, `BirthDate` | Identitas pribadi | **Tidak** masuk log, audit, atau pesan galat |
| `PatEmployeeBenefitCardSync.PatientId`, `PatientCompanyGuarantorId` | Bersama pemilik benefit menyatakan seorang pegawai adalah pasien | Tidak dicatat bersama nama atau NIK pemilik; tidak tampil pada daftar kerja dan ringkasan HRD |

Masa simpan catatan hasil sinkronisasi mengikuti enrollment (tidak dihapus; penandaan `IsDelete` bila enrollment dihapus).

## W. Revisi 23 (9 November 2026) — Penampung Data PO/GR dari BLM

```yaml
last_changed_in: Revisi 23 putaran 2 (9 November 2026)
status: approved   # 2026-11-09, pemilik (pengguna sesi), termasuk FIN-DES-141
input_revision: 00-interview-decisions.md (FIN-DEC-258..278); 02-backend-architecture.md bagian W
```

**Tidak ada butir izin baru.** Penolakan `409` untuk dokumen BLM (`FIN-VAL-315`) adalah aturan kelayakan data, bukan
izin: pengguna yang berhak membuat GR lokal tetap berhak, tetapi tidak untuk dokumen BLM.

**Jejak audit.** Semua tabel baru mewarisi `IdentityModel`. Kotak masuk tidak dihapus. Pemetaan lama dinonaktifkan,
tidak ditimpa. Konflik mencatat siapa dan kapan menyelesaikan. Snapshot konversi per baris menjaga hitungan historis.

**Kolom sensitif.** `FinPurchasingInboundMessage.PayloadJson` dan `FinPurchasingExternalCancellation.CancelledBy` dapat
memuat identitas pegawai BLM; **MUST NOT** masuk custom logger. Tidak ada data pasien.


---

## X. Revisi 24 (3 Desember 2026) — Utang dan pembayaran jasa tenaga medis, potongan pajak ber-DPP

Status `draft`. Desain: `02-backend-architecture.md` bagian X (`FIN-DES-143`..`150`).

| Resource : Action | Status | Dipakai untuk | Peran yang lazim | Audit |
|---|---|---|---|---|
| `FinanceMedicalServicePayable : Read` | **Baru** | Daftar, detail, status intake | Staf AP, Supervisor/Manajer Finance | — |
| `FinanceMedicalServicePayable : Intake` | **Baru** | Ambil Penyerahan | Staf AP | `FinanceMedicalServicePayable.Intake`: jumlah diterima/gagal, pelaku |
| `FinancePayment : CorrectTax` | **Baru** | Koreksi Potongan Pajak | Supervisor/Manajer Finance | `FinancePayment.TaxCorrected`: id pembayaran, id baris asli, selisih, alasan, pelaku (tanpa nama penerima) |
| `FinancePayment : Create/Update/Submit/Approve/MarkPaid` | Sudah ada | Pembayaran `MEDICAL_SERVICE` | Tidak berubah | Tidak berubah |

Resource baru wajib didaftarkan di registry resource dan menu (pola `FIN-DEC-078`/`079`).
`TaxCalculationJson` dan nominal per penerima tidak ditulis ke custom logger.

## Y. Revisi 25 (9 Desember 2026) — Register setoran pajak

Status `approved` (Yasmin, 9 Desember 2026; `blueprint-manifest.md` Revisi 25). Desain: `02-backend-architecture.md` bagian Y (`FIN-DES-151`..`159`).

| Resource : Action | Status | Dipakai untuk | Peran yang lazim | Audit |
|---|---|---|---|---|
| `FinanceTaxDeposit : Read` | **Baru** | Daftar, detail, ringkasan masa | Staf pajak/akuntansi Finance, Supervisor/Manajer Finance | — |
| `FinanceTaxDeposit : Create` | **Baru** | Catat setoran, opsi rekening sumber | Staf pajak Finance | `FinanceTaxDeposit.Created`: nomor, jenis, masa, tanggal setor, NTPN, nominal, pelaku |
| `FinanceTaxDeposit : Cancel` | **Baru** | Batalkan setoran | Staf pajak Finance, Supervisor Finance | `FinanceTaxDeposit.Cancelled`: nomor, jenis, masa, nominal, alasan, pelaku |

Resource baru wajib didaftarkan di registry resource dan menu (pola `FIN-DEC-078`/`079`), tanpa nama peran di kode.
Nomor rekening bank tidak ditulis ke custom logger. Pemisahan pencatat dan pembatal **tidak** diwajibkan: keduanya
dapat diberikan ke peran yang sama lewat Akses Role.
