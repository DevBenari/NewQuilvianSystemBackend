# Finance Management — Arsitektur Backend

| Field | Nilai |
|---|---|
| Blueprint ID | `FIN-BP-001` |
| Revision | `1` |
| Status | `approved` untuk **`FIN-DES-001`..`036`** — `FIN-DES-029`..`036` (AMENDMENT REVISI 3) disetujui Yasmin 25 September 2026 lewat pernyataan "Saya approve semua", dicatat apa adanya. `FIN-DES-001`..`024` disetujui Yasmin pada 20 September 2026, `FIN-DES-025`..`028` pada hari yang sama. Approval ini **bukan** otorisasi migration, perubahan source, maupun pendaftaran registry |
| Masukan | `00-interview-decisions.md` — `FIN-DEC-001`..`044` (`030`..`044` ditambahkan 25 September 2026), `01-existing-capability-map.md` beserta impact scan bagian 9.3 |
| Backend SHA | `09101d05` untuk bagian 1-10 dan AMENDMENT REVISI 2; **`d6cdfaf9`** untuk AMENDMENT REVISI 3 (branch `Yasmina`) |
| Frontend SHA | `abed49b03` |
| Tanggal | 20 September 2026; AMENDMENT REVISI 2 pada tanggal yang sama; **AMENDMENT REVISI 3 pada 25 September 2026** |
| Amendment yang berlaku | REVISI 2 (rumpun Payable, `FIN-DES-025`..`028`) dan **REVISI 3 (uang muka/deposit/selisih kas, `FIN-DES-029`..`036`)**. Keduanya di akhir dokumen; bagian 1-10 tidak ditulis ulang |

Dokumen ini menetapkan bentuk backend modul Finance Management. Ia **menurunkan** dari 23
keputusan bisnis yang sudah disetujui; ia tidak membuat keputusan bisnis baru. Setiap kali
dokumen ini mengambil keputusan teknis, keputusan itu diberi nomor `FIN-DES-nnn` dan disertai
keputusan bisnis yang menjadi dasarnya.

---

## 1. Bounded context dan kepemilikan

Finance Management adalah **subledger operasional keuangan**. Ia duduk di tengah: menerima
fakta dari Billing dan Medical Fee, mengelola piutang/utang/kas, lalu menerbitkan kejadian ke
Accounting. Ia tidak pernah menulis balik ke modul sumber.

### 1.1 Tujuh konteks di dalam modul

| Konteks | Folder submodul | Aggregate root | Tanggung jawab |
|---|---|---|---|
| Billing Intake | `BillingIntake/` | `FinBillingHandoffIntake` | Satu pintu masuk seluruh fakta dari Billing, beserta jejak ACK dan penanganan gagal |
| Receivable (Piutang) | `Receivable/` | `FinReceivable` | Piutang, rincian, dokumen klaim, koreksi, dan penghapusan piutang |
| Collection (Penerimaan) | `Collection/` | `FinReceipt` | Uang yang benar-benar diterima, beserta alokasinya ke piutang atau langsung ke tagihan |
| Payable (Utang) | `Payable/` | `FinSupplierPayable`, `FinDoctorPayable`, `FinPayment` | Utang supplier, utang dokter, dan pembayaran keluar |
| Cash Management | `CashManagement/` | `FinBankDeposit`, `FinDailyCashSnapshot` | Setoran bank dan posisi kas harian |
| Master Data | `MasterData/` | `MstBank`, `MstBankAccount`, `MstCurrency`, `MstPettyCashCategory` | Data induk milik Finance |
| Accounting Integration | `AccountingIntegration/` | `FinAccountingEventOutbox`, `FinSubledgerPeriodBalance` | Kotak keluar kejadian ke Accounting dan saldo subledger periode |

`Petty Cash/` yang sudah ada **tidak** disentuh pass ini. Kepemilikan keputusannya ada di
blueprint `billing-kasir` (`PC-DEC-*`/`PC-DES-*`) sesuai `FIN-DEC-009`.

### 1.2 Tabel kepemilikan data

Ini pertahanan paling langsung terhadap duplikasi entity. Kolom terakhir adalah yang paling
penting dibaca.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Pasien, kunjungan, rekam medis | Registration / Clinical | Ya, sebagai rujukan Id saja | **Tidak.** Finance hanya menyimpan `PatientId`/`EncounterId` sebagai rujukan pada rincian piutang |
| Tagihan, perhitungan, finalisasi (`BilInvoice`) | Billing | Ya, rujukan Id | **Tidak.** Finance tidak pernah menghitung ulang nilai tagihan |
| Penyelesaian pembayaran kasir (`BilSettlement`, `BilTender`, `BilPaymentAllocation`) | Billing | Ya, sebagai sumber fakta penerimaan | **Tidak.** Finance menyalin nilainya ke `FinReceipt`, tidak menghitung ulang |
| Shift kasir (`BilCashierShift`) | Billing | Ya, rujukan `CashierShiftId` untuk rekonsiliasi | **Tidak.** Finance tidak pernah menulis `SystemCash`/`PhysicalCash` |
| Handoff AR/AP (`BilArHandoff`, `BilApHandoff`, `BilHandoffAdjustment`) | Billing | Ya, dikonsumsi lewat `FinBillingHandoffIntake` | **Tidak.** Finance membaca dan memberi ACK, tidak memiliki |
| Handoff penerimaan (`BilCollectionHandoff`) | Billing | Ya | **Tidak.** Tabelnya dibangun tim Billing; blueprint ini hanya mengunci bentuk kontraknya (`FIN-DES-023`) |
| Voucher kas kecil (`BilPettyCashVoucher`) | Billing / HealthServices | Ya, ditaut `VoucherId` dari movement | **Tidak** |
| Anggaran & mutasi kas kecil (`FinPettyCashBudget`, `FinPettyCashBudgetMovement`) | **Finance** (sudah ada) | Ya | **Tidak.** Sudah ada dan dipakai apa adanya |
| Kategori kas kecil (`MstPettyCashCategory`) | **Finance** (sudah ada) | Ya | **Tidak** |
| Supplier (`MstSupplier`) | Administrator / MasterData | Ya, lewat `SupplierId` | **Tidak** — `FIN-DEC-014` menutup ini secara eksplisit |
| Aturan fee dokter & hasil fee (`MstDoctorServiceRule`, `DoctorServiceFee`) | Medical Fee | Ya, rujukan `SourceDoctorServiceFeeId` | **Tidak.** Finance hanya menerima fee yang sudah disetujui |
| Dokter (identitas) | HR / Master Data | Ya, rujukan `DoctorId` | **Tidak** |
| Pegawai & eligibilitas manfaat | HR | Ya, rujukan `BenefitOwnerId` | **Tidak.** `FIN-DEC-016` menegaskan Finance tidak menentukan ulang identitas ini |
| COA, jenis kejadian, aturan posting, periode, jurnal | Accounting | Ya, rujukan kode saja | **Tidak.** Finance tidak pernah menyimpan nomor akun |
| Badan hukum, cost center | Corporate / HR | Ya, rujukan `LegalEntityId` | **Tidak** |
| **Piutang, rincian, dokumen klaim, koreksi, write-off** | **Finance** | Ya | **Ya — baru.** Tidak ada pemilik lain |
| **Penerimaan dan alokasinya** | **Finance** | Ya | **Ya — baru.** Tidak ada pemilik lain |
| **Utang supplier, utang dokter, pembayaran keluar** | **Finance** | Ya | **Ya — baru.** Tidak ada pemilik lain |
| **Setoran bank dan kas harian** | **Finance** | Ya | **Ya — baru.** Tidak ada pemilik lain |
| **Bank, rekening bank, mata uang, kurs** | **Finance** | Ya | **Ya — baru.** `FIN-DEC-018` |
| **Kotak keluar kejadian Accounting** | **Finance** | Ya | **Ya — baru.** Finance adalah satu-satunya penerbit (`FIN-DEC-001`) |

---

## 2. Keputusan arsitektur

Seluruhnya `approved` 20 September 2026 oleh Yasmin (Product/Domain Owner Finance).

`FIN-DES-003` mendapat penegasan terpisah dari owner pada hari yang sama dan karena itu berlaku
sebagai **ketentuan modul**, bukan sekadar keputusan satu pass:

> Bila sebuah entity di dalam `FinanceManagement` berperan sebagai data induk, prefiksnya `Mst`.
> Entity selain itu berprefiks `Fin`.

Aturan itu mengikat entity Finance berikutnya, bukan hanya yang dirancang pass ini.

### 2.1 Penempatan dan penamaan

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-001` | Seluruh model, DTO, service, dan controller Finance ditempatkan di `Areas/Corporate/FinanceManagement/<Submodul>/`, sedangkan EF configuration terpisah di `Repositories/Configurations/Corporate/FinanceManagement/<Submodul>/` | Pola nyata `MstPettyCashCategoryConfiguration.cs` dan `FinPettyCashBudgetConfiguration.cs` | Implementer MUST NOT menaruh configuration di dalam `Areas/` |
| `FIN-DES-002` | Enam folder submodul baru (`BillingIntake`, `Receivable`, `Collection`, `Payable`, `CashManagement`, `AccountingIntegration`) MUST didaftarkan pada `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` **sebelum** file model pertama ditulis | `QBE-MOD-003`, `QBE-NAM-004`; preseden `PC-OQ-003` pada billing-kasir | Tanpa pendaftaran, QBE menolak seluruh entity `Fin*` baru. Ini prasyarat implementasi, bukan blocker perencanaan |
| `FIN-DES-003` | **Ketentuan modul.** Entity yang berperan sebagai data induk di dalam `FinanceManagement` memakai prefix `Mst`; entity lainnya memakai prefix `Fin` | Preseden nyata `MstPettyCashCategory`; registry mencatat `Mst` = MasterData. **Ditegaskan langsung owner 20 September 2026** sebagai aturan modul, bukan sekadar usulan desain | Menggantikan penamaan `FinBank`/`FinBankAccount`/`FinCurrency` pada `FIN-PRD-V2-0.3` bagian 11 dengan `MstBank`/`MstBankAccount`/`MstCurrency`/`MstExchangeRate`. Mengikat entity Finance berikutnya, bukan hanya yang dirancang pass ini |

### 2.2 Pola teknis yang diwarisi dari Petty Cash

Keempat keputusan berikut tidak menciptakan pola baru. Semuanya menyalin pola yang sudah
berjalan, supaya modul ini tidak menjadi pulau tersendiri.

| ID | Keputusan | Bukti pola | Konsekuensi |
|---|---|---|---|
| `FIN-DES-004` | Status disimpan sebagai `string` dengan `[MaxLength(30)]`, daftar nilainya di `public static class ...Statuses`, dan ditegakkan `HasCheckConstraint` di configuration. **Bukan** enum C# yang dikonversi ke `int` | `FinPettyCashBudget.Status` + `PettyCashBudgetStatuses` + `CK_FinPettyCashBudgetMovement_MovementType` | Nilai status terbaca langsung di database tanpa kamus. Template ERD yang menyarankan `int` **tidak** dipakai di sini karena bertentangan dengan pola modul |
| `FIN-DES-005` | Optimistic concurrency memakai `Guid RowVersion` yang di-set ulang `Guid.NewGuid()` setiap perubahan, dicek manual terhadap `ExpectedRowVersion` dari request | `EnsureCurrentRowVersion` pada `PettyCashBudgetService` | Request pengubah state MUST membawa `ExpectedRowVersion`. Bila kosong → `400`; bila tidak cocok → `409` |
| `FIN-DES-006` | Setiap command yang memindahkan uang MUST membawa header `Idempotency-Key` bertipe `Guid`, dan hasilnya disimpan pada kolom `IdempotencyKey` dengan partial unique index | `PettyCashBudgetController.TopUp`, `IX_FinPettyCashBudgetMovement_IdempotencyKey` | Kiriman ulang mengembalikan hasil yang sama, tidak membuat baris kedua |
| `FIN-DES-007` | Command yang mengubah saldo atau `OutstandingAmount` dijalankan di dalam `BeginTransactionAsync(IsolationLevel.Serializable)` | `PettyCashBudgetService.TopUpAsync` baris 152 | Query baca murni tetap `AsNoTracking` tanpa transaksi |

### 2.3 Intake dari Billing

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-008` | Seluruh fakta dari Billing masuk lewat **satu tabel pintu masuk** `FinBillingHandoffIntake`, bukan lewat kolom unik yang ditempel di masing-masing subledger | Status model "Billing handoff intake `NEW → CONSUMED → ACKNOWLEDGED \| ERROR`" pada decision log; `FIN-BIL-005` mewajibkan ACK | Satu tempat untuk memantau dan mengulang intake yang gagal. Tanpa ini, kegagalan intake tersebar di empat subledger |
| `FIN-DES-009` | Kunci idempotensi piutang adalah `SourceHandoffKey`, disalin dari `BilArHandoff.HandoffKey` — **bukan** `BilArHandoff.Id` | `BilArHandoff.HandoffKey` adalah kunci idempotensi milik Billing (terbaca langsung di model, `09101d05`) | Bila Billing membuat ulang baris handoff dengan `HandoffKey` sama, Finance tetap tidak membuat piutang kedua |
| `FIN-DES-010` | Kunci idempotensi penerimaan adalah `SourceTenderId`, dengan partial unique index `WHERE "SourceTenderId" IS NOT NULL AND "IsDelete" = false` | `FIN-BIL-006`; pola partial index `IX_FinPettyCashBudgetMovement_Voucher_Disbursement` | Penerimaan manual (tanpa tender) tetap mungkin karena kolomnya nullable dan index-nya berfilter |
| `FIN-DES-011` | `FinReceipt` **tidak pernah** menciptakan `FinReceivable`. Keduanya fakta terpisah yang hanya dipertemukan oleh `FinReceiptAllocation` | `FIN-DEC` aturan bisnis #11 dan #14; `FIN-BIL-008` | Pasien yang bayar lunas menghasilkan receipt tanpa piutang sama sekali. Inilah pencegahan dobel-hitung yang diminta BRD |
| `FIN-DES-023` | Bentuk `BilCollectionHandoff` dikunci di `contracts/integration-contract.md` sebagai kontrak, tetapi **tabelnya milik Billing dan dibangun tim Billing**. Blueprint ini tidak merancang internalnya | `FIN-DEC-005`; `FIN-OOS-001` | Task pembuatan tabel itu masuk roadmap Billing, bukan roadmap Finance. Finance hanya membangun konsumennya |

### 2.4 Piutang, penerimaan, dan koreksi

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-012` | Setiap pembalikan — penerimaan maupun alokasi — dicatat sebagai **baris baru** yang menetralkan, tidak pernah dengan `UPDATE` atau `DELETE` baris lama | `FIN-DEC-021`; aturan bisnis #8 | Riwayat tetap utuh. Kolom `IsReversal` dan `ReversalOfAllocationId` yang membawa maknanya |
| `FIN-DES-013` | Alokasi penerimaan ke piutang **tidak** memiliki pencocokan otomatis apa pun di service. Staf mengirim daftar alokasi eksplisit | `FIN-DEC-011` memilih manual penuh | Service MUST NOT diam-diam menambahkan FIFO "supaya praktis". Bila kelak diinginkan, itu keputusan bisnis baru |
| `FIN-DES-014` | Maker-checker ditegakkan dua lapis: `HasCheckConstraint` pada database (`"RequestedBy" <> "ApprovedBy"`) dan pemeriksaan di service | `FIN-DEC-012` | Lapis database membuat aturan ini tidak bisa dilanggar walau ada jalur kode lain di kemudian hari |

### 2.5 Utang dan pembayaran

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-015` | Satu entity `FinPayment` melayani pembayaran supplier **dan** dokter, dibedakan kolom `PaymentType` | `FIN-DEC-019` membolehkan rekap; keduanya punya siklus approval yang sama bentuknya | Menghindari dua tabel kembar yang 90% kolomnya identik. Perbedaan perilaku ada di service, bukan di skema |
| `FIN-DES-016` | `FinPaymentAllocation` memakai dua FK nullable (`SupplierPayableId`, `DoctorPayableId`) dengan check constraint "tepat satu terisi dan cocok dengan `PayableType`" | Alternatifnya tabel alokasi terpisah per jenis, yang memecah query rekap | Rekap satu pembayaran ke banyak utang tetap satu query. Check constraint mencegah baris yatim |
| `FIN-DES-024` | Kolom `BenefitOwnerId` dan `BenefitRelationship` **disiapkan** pada `FinReceivable`, tetapi jalur intake-nya berstatus `OPEN DECISION` sampai konfirmasi Billing + HR turun | `FIN-DEC-006`, `FIN-DEC-016`; risiko yang dicatat manifest | Skema tidak perlu diubah lagi saat konfirmasi turun, tetapi rumpun employee benefit MUST NOT masuk gelombang pengiriman mana pun sebelum itu |

### 2.6 Kas

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-021` | Saldo kas yang tersedia untuk disetor **dihitung backend saat posting**, di dalam transaksi `Serializable`, bukan dikirim frontend | `FIN-DEC-017` menyebut eksplisit "validasi wajib dilakukan di backend saat posting agar tidak terjadi double allocation atau saldo minus" | Dua petugas yang menyetor bersamaan tidak bisa menghabiskan saldo yang sama dua kali |
| `FIN-DES-022` | Kas harian disimpan sebagai **baris nyata per tanggal** (`FinDailyCashSnapshot`), bukan view yang dihitung ulang setiap kali dibuka | Posisi kas yang sudah ditutup MUST tidak berubah walau ada transaksi terlambat; view akan diam-diam berubah | Transaksi yang datang setelah penutupan masuk ke tanggal berikutnya dan terlihat sebagai selisih, bukan menimpa angka kemarin |

### 2.7 Integrasi Accounting

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-017` | Baris outbox ditulis **di dalam transaksi bisnis yang sama** dengan fakta yang melahirkannya (transactional outbox) | `FIN-ACC-XMOD-V2-0.3` bagian 10 | Tidak mungkin ada piutang tanpa kejadian, atau kejadian tanpa piutang |
| `FIN-DES-018` | `DeliveryStatus` memiliki nilai khusus `HELD_FOR_FINALIZATION` sebagai status awal untuk kejadian penerimaan yang tagihannya belum `FINAL` | `FIN-DEC-004` | Worker pengirim MUST melewati baris berstatus ini. Pelepasannya dipicu peristiwa finalisasi tagihan, bukan oleh timer |
| `FIN-DES-019` | Dua lapis anti-dobel: unique `EventNumber`, dan unique gabungan (`SourceModule`, `SourceTransactionId`, `EventTypeCode`, `SourceVersion`) | Paket kontrak Accounting bagian 5 menyebut dua lapis itu persis | Koreksi atas transaksi yang sama MUST menaikkan `SourceVersion`, bukan memakai nomor yang sama |
| `FIN-DES-020` | Pengiriman dijalankan `IHostedService` terpisah yang **dimatikan lewat konfigurasi** sampai endpoint Accounting benar-benar ada | `FIN-CAP-018` masih `Missing`; `FIN-MVP-PRD-V2-0.3` menyebut "release blocker: jangan implementasi POST sebelum endpoint ada" | Outbox boleh dibangun dan diisi sekarang. Yang ditahan hanya pengirimannya |

---

## 3. Class diagram per konteks

### 3.1 Billing Intake

```mermaid
classDiagram
    class FinBillingHandoffIntake {
        +Guid Id
        +string HandoffType
        +Guid SourceHandoffId
        +Guid SourceHandoffKey
        +string Status
        +Guid? TargetEntityId
        +int RetryCount
        +string? ErrorMessage
        +Guid RowVersion
    }
    class BilArHandoff {
        +Guid Id
        +string DebtorType
        +Guid HandoffKey
        +string Status
    }
    class BilApHandoff {
        +Guid Id
        +Guid DoctorId
        +string ReadinessStatus
        +Guid HandoffKey
    }
    class BilCollectionHandoff {
        +Guid Id
        +Guid TenderId
        +Guid HandoffKey
    }
    BilArHandoff "1" --> "0..1" FinBillingHandoffIntake : dikonsumsi sebagai
    BilApHandoff "1" --> "0..1" FinBillingHandoffIntake : dikonsumsi sebagai
    BilCollectionHandoff "1" --> "0..1" FinBillingHandoffIntake : dikonsumsi sebagai
```

### 3.2 Receivable

```mermaid
classDiagram
    class FinReceivable {
        +Guid Id
        +string ReceivableNumber
        +Guid SourceHandoffKey
        +string DebtorType
        +Guid? DebtorReferenceId
        +Guid? BenefitOwnerId
        +decimal OriginalAmount
        +decimal OutstandingAmount
        +string Status
        +string ClaimStatus
        +Guid RowVersion
    }
    class FinReceivableItem {
        +Guid Id
        +Guid ReceivableId
        +Guid? PatientId
        +Guid? EncounterId
        +decimal Amount
    }
    class FinReceivableDocument {
        +Guid Id
        +Guid ReceivableId
        +string DocumentType
        +bool IsReceived
    }
    class FinReceivableAdjustment {
        +Guid Id
        +Guid ReceivableId
        +string Direction
        +decimal Amount
        +string Status
        +Guid RequestedBy
        +Guid? ApprovedBy
    }
    class FinReceivableWriteOff {
        +Guid Id
        +Guid ReceivableId
        +decimal Amount
        +string Status
        +Guid RequestedBy
        +Guid? ApprovedBy
    }
    FinReceivable "1" --> "1..*" FinReceivableItem : merinci
    FinReceivable "1" --> "0..*" FinReceivableDocument : dilengkapi
    FinReceivable "1" --> "0..*" FinReceivableAdjustment : dikoreksi
    FinReceivable "1" --> "0..*" FinReceivableWriteOff : dihapusbukukan
```

### 3.3 Collection

```mermaid
classDiagram
    class FinReceipt {
        +Guid Id
        +string ReceiptNumber
        +string SourceType
        +Guid? SourceTenderId
        +Guid? CashierShiftId
        +decimal Amount
        +decimal UnallocatedAmount
        +string Status
        +Guid? ReversalOfReceiptId
        +Guid RowVersion
    }
    class FinReceiptAllocation {
        +Guid Id
        +Guid ReceiptId
        +Guid? ReceivableId
        +string TargetType
        +decimal Amount
        +bool IsReversal
        +Guid? ReversalOfAllocationId
    }
    class FinReceivable {
        +Guid Id
        +decimal OutstandingAmount
        +string Status
    }
    FinReceipt "1" --> "0..*" FinReceiptAllocation : dialokasikan lewat
    FinReceivable "1" --> "0..*" FinReceiptAllocation : dilunasi sebagian oleh
    FinReceipt "1" --> "0..1" FinReceipt : dibalik oleh
```

### 3.4 Payable

```mermaid
classDiagram
    class FinSupplierPayable {
        +Guid Id
        +string PayableNumber
        +Guid SupplierId
        +string SupplierInvoiceNumber
        +decimal OutstandingAmount
        +string Status
        +Guid RowVersion
    }
    class FinDoctorPayable {
        +Guid Id
        +string PayableNumber
        +Guid DoctorId
        +Guid SourceDoctorServiceFeeId
        +decimal OutstandingAmount
        +string Status
        +Guid RowVersion
    }
    class FinPayment {
        +Guid Id
        +string PaymentNumber
        +string PaymentType
        +Guid BankAccountId
        +decimal TotalAmount
        +string Status
        +string ApprovalTier
        +Guid RequestedBy
        +Guid? ApprovedBy
        +Guid RowVersion
    }
    class FinPaymentAllocation {
        +Guid Id
        +Guid PaymentId
        +string PayableType
        +Guid? SupplierPayableId
        +Guid? DoctorPayableId
        +decimal Amount
    }
    class FinPayableAdjustment {
        +Guid Id
        +string PayableType
        +decimal Amount
        +string Status
    }
    FinPayment "1" --> "1..*" FinPaymentAllocation : melunasi lewat
    FinSupplierPayable "1" --> "0..*" FinPaymentAllocation : dilunasi oleh
    FinDoctorPayable "1" --> "0..*" FinPaymentAllocation : dilunasi oleh
    FinSupplierPayable "1" --> "0..*" FinPayableAdjustment : dikoreksi
    FinDoctorPayable "1" --> "0..*" FinPayableAdjustment : dikoreksi
```

### 3.5 Cash Management dan Master Data

```mermaid
classDiagram
    class FinBankDeposit {
        +Guid Id
        +string DepositNumber
        +DateOnly DepositDate
        +Guid BankAccountId
        +decimal Amount
        +Guid? CashierShiftId
        +string Status
        +Guid RowVersion
    }
    class FinDailyCashSnapshot {
        +Guid Id
        +DateOnly CashDate
        +decimal OpeningBalance
        +decimal CashReceiptAmount
        +decimal BankDepositAmount
        +decimal ClosingBalance
        +string Status
        +Guid RowVersion
    }
    class MstBank {
        +Guid Id
        +string BankCode
        +string BankName
        +bool IsActive
    }
    class MstBankAccount {
        +Guid Id
        +Guid BankId
        +string AccountNumber
        +string AccountType
        +bool IsActive
    }
    class MstCurrency {
        +Guid Id
        +string CurrencyCode
        +bool IsBaseCurrency
    }
    class MstExchangeRate {
        +Guid Id
        +Guid CurrencyId
        +DateOnly RateDate
        +decimal MiddleRate
    }
    MstBank "1" --> "0..*" MstBankAccount : memiliki
    MstBankAccount "1" --> "0..*" FinBankDeposit : tujuan setoran
    MstCurrency "1" --> "0..*" MstExchangeRate : dikurskan
```

### 3.6 Accounting Integration

```mermaid
classDiagram
    class FinAccountingEventOutbox {
        +Guid Id
        +string EventNumber
        +string EventTypeCode
        +string SourceTransactionId
        +string SourceVersion
        +decimal Amount
        +DateOnly AccountingDate
        +string DeliveryStatus
        +int AttemptCount
        +string? AccountingJournalNumber
        +Guid RowVersion
    }
    class FinAccountingEventAttempt {
        +Guid Id
        +Guid OutboxId
        +int AttemptNumber
        +int? ResponseCode
        +DateTimeOffset AttemptedAt
    }
    class FinSubledgerPeriodBalance {
        +Guid Id
        +Guid LegalEntityId
        +string AccountingPeriodCode
        +string ControlAccountCode
        +decimal SubledgerBalance
        +string Status
    }
    FinAccountingEventOutbox "1" --> "0..*" FinAccountingEventAttempt : dicoba kirim
```

---

## 4. Penjelasan setiap class

### 4.1 `FinBillingHandoffIntake`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/BillingIntake/Models/FinBillingHandoffIntake.cs` |
| Kategori | Transaksi — pintu masuk integrasi |
| Tanggung jawab utama | Mencatat satu baris untuk setiap fakta yang dikirim Billing, beserta apakah fakta itu sudah berhasil diolah Finance. Kalau pengolahan gagal, barisnya tetap ada dengan pesan galat, sehingga petugas tahu ada yang tertinggal — bukan hilang diam-diam |
| Field penting | `HandoffType`, `SourceHandoffId`, `SourceHandoffKey`, `Status`, `TargetEntityId`, `RetryCount`, `ErrorMessage`, `CorrelationId` |
| Navigation property dan relasi | Tidak punya navigation ke tabel Billing — hanya menyimpan Id-nya, agar tidak mengunci tabel milik modul lain |
| Pemakaian dalam alur bisnis | Aktif setiap kali Billing memfinalisasi tagihan atau menyelesaikan pembayaran |
| Catatan desain | `SourceHandoffKey` yang jadi kunci idempotensi, bukan `SourceHandoffId` (`FIN-DES-009`). Baris berstatus `ERROR` MUST dapat diulang tanpa membuat baris kedua |
| Ekuivalen model lama | — |

### 4.2 `FinReceivable`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivable.cs` |
| Kategori | Transaksi — aggregate root piutang |
| Tanggung jawab utama | Menyimpan satu piutang beserta sisa yang belum tertagih. Nilainya disalin dari handoff Billing dan tidak pernah dihitung ulang Finance |
| Field penting | `ReceivableNumber`, `SourceHandoffKey`, `DebtorType`, `DebtorReferenceId`, `BenefitOwnerId`, `OriginalAmount`, `OutstandingAmount`, `AllocatedAmount`, `AdjustedAmount`, `WrittenOffAmount`, `DueDate`, `Status`, `ClaimStatus` |
| Navigation property dan relasi | Punya banyak `FinReceivableItem`, `FinReceivableDocument`, `FinReceivableAdjustment`, `FinReceivableWriteOff`, dan `FinReceiptAllocation` |
| Pemakaian dalam alur bisnis | Dibuat otomatis saat handoff AR dikonsumsi; hidup sampai lunas, dihapusbukukan, atau dibatalkan |
| Catatan desain | Invariant: `OriginalAmount = OutstandingAmount + AllocatedAmount + AdjustedAmount + WrittenOffAmount`. `OutstandingAmount` MUST NOT negatif dan MUST NOT ditulis di luar `FinanceReceivableService`. Kolom benefit disiapkan tapi jalurnya `OPEN DECISION` (`FIN-DES-024`) |
| Ekuivalen model lama | `Fin_ARHeader` pada V1 QuilvianSta |

### 4.3 `FinReceivableItem`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableItem.cs` |
| Kategori | Transaksi — rincian |
| Tanggung jawab utama | Menyimpan rincian pasien dan kunjungan di balik satu piutang, supaya piutang penjamin yang berisi banyak pasien tetap bisa ditelusuri satu per satu |
| Field penting | `ReceivableId`, `PatientId` (**sensitif**), `EncounterId`, `InvoiceId`, `Description`, `Amount` |
| Navigation property dan relasi | Milik `FinReceivable` |
| Pemakaian dalam alur bisnis | Dibuat bersamaan dengan piutangnya |
| Catatan desain | `PatientId` MUST NOT ikut ke payload Accounting (`FIN-DEC` aturan #6). Ia hanya hidup di dalam domain Finance |
| Ekuivalen model lama | `Fin_ARDetail` pada V1 |

### 4.4 `FinReceivableDocument`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableDocument.cs` |
| Kategori | Transaksi — daftar periksa dokumen |
| Tanggung jawab utama | Melacak kelengkapan berkas klaim tanpa pernah mengubah nilai piutang |
| Field penting | `ReceivableId`, `DocumentType`, `DocumentNumber`, `IsReceived`, `ReceivedAt`, `Notes` |
| Navigation property dan relasi | Milik `FinReceivable` |
| Pemakaian dalam alur bisnis | Diisi petugas AR saat menyiapkan penagihan ke penjamin |
| Catatan desain | Kelengkapan dokumen MUST NOT menjadi syarat piutang diakui (`FIN-DEC-013`). Ia hanya memengaruhi `ClaimStatus` |
| Ekuivalen model lama | — |

### 4.5 `FinReceivableAdjustment`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableAdjustment.cs` |
| Kategori | Transaksi — koreksi berjenjang |
| Tanggung jawab utama | Mencatat penambahan atau pengurangan nilai piutang yang diajukan satu petugas dan disetujui petugas lain |
| Field penting | `AdjustmentNumber`, `ReceivableId`, `SourceHandoffAdjustmentId`, `Direction`, `Amount`, `Reason`, `Status`, `RequestedBy`, `RequestedAt`, `ApprovedBy`, `ApprovedAt`, `RejectionReason` |
| Navigation property dan relasi | Milik `FinReceivable`; boleh menunjuk `BilHandoffAdjustment` sebagai sumber |
| Pemakaian dalam alur bisnis | Dipakai saat penjamin menyetujui nilai berbeda dari tagihan awal |
| Catatan desain | `RequestedBy` MUST NOT sama dengan `ApprovedBy`, ditegakkan check constraint **dan** service (`FIN-DES-014`). `OutstandingAmount` piutang hanya berubah saat status menjadi `APPROVED` |
| Ekuivalen model lama | — |

### 4.6 `FinReceivableWriteOff`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableWriteOff.cs` |
| Kategori | Transaksi — penghapusan berjenjang |
| Tanggung jawab utama | Menutup piutang yang sudah dinyatakan tidak tertagih, dengan persetujuan orang kedua |
| Field penting | `WriteOffNumber`, `ReceivableId`, `Amount`, `Reason`, `Status`, `RequestedBy`, `ApprovedBy`, `RejectionReason` |
| Navigation property dan relasi | Milik `FinReceivable` |
| Pemakaian dalam alur bisnis | Akhir hidup piutang yang gagal ditagih |
| Catatan desain | Penghapusan buku MUST NOT menghapus baris piutang. Ia hanya memindahkan nilai dari `OutstandingAmount` ke `WrittenOffAmount` |
| Ekuivalen model lama | Pemutihan Piutang pada V1 |

### 4.7 `FinReceipt`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Collection/Models/FinReceipt.cs` |
| Kategori | Transaksi — aggregate root penerimaan |
| Tanggung jawab utama | Mencatat uang yang benar-benar sudah diterima rumah sakit, baik dari kasir maupun dari penagihan piutang |
| Field penting | `ReceiptNumber`, `SourceType`, `SourceTenderId`, `SettlementId`, `InvoiceId`, `PaymentMethodId`, `PaymentMethodAccountId`, `Amount`, `AllocatedAmount`, `UnallocatedAmount`, `KwitansiNumber`, `CashierShiftId`, `ProviderReference`, `OccurredAt`, `SourceInvoiceStatus`, `Status`, `ReversalOfReceiptId` |
| Navigation property dan relasi | Punya banyak `FinReceiptAllocation`; boleh menunjuk dirinya sendiri lewat `ReversalOfReceiptId` |
| Pemakaian dalam alur bisnis | Dibuat saat tender Billing berhasil, atau saat penjamin membayar piutang |
| Catatan desain | Nilai `Amount` MUST disalin apa adanya dari `BilTender.Amount` — **jangan** dihitung ulang. Satu `SourceTenderId` hanya boleh melahirkan satu receipt (`FIN-DES-010`). Receipt MUST NOT menciptakan piutang (`FIN-DES-011`) |
| Ekuivalen model lama | `ReceivedPayment` pada V1 |

### 4.8 `FinReceiptAllocation`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Collection/Models/FinReceiptAllocation.cs` |
| Kategori | Transaksi — baris alokasi |
| Tanggung jawab utama | Menjelaskan uang pada satu penerimaan dipakai untuk melunasi apa. Inilah yang mencegah satu rupiah dihitung dua kali |
| Field penting | `ReceiptId`, `ReceivableId`, `SourceAllocationId`, `TargetType`, `Amount`, `IsReversal`, `ReversalOfAllocationId`, `AllocatedBy`, `AllocatedAt` |
| Navigation property dan relasi | Milik `FinReceipt`; boleh menunjuk `FinReceivable` |
| Pemakaian dalam alur bisnis | Dibuat otomatis saat receipt berasal dari tender yang sudah punya alokasi Billing, atau dibuat manual oleh staf AR (`FIN-DES-013`) |
| Catatan desain | `ReceivableId` boleh kosong — itu keadaan sah untuk pasien yang bayar lunas tanpa pernah punya piutang. Pembalikan membuat baris baru `IsReversal = true` (`FIN-DES-012`) |
| Ekuivalen model lama | `DetailInvoiceReceived` pada V1 |

### 4.9 `FinSupplierPayable`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinSupplierPayable.cs` |
| Kategori | Transaksi — aggregate root utang supplier |
| Tanggung jawab utama | Mencatat kewajiban membayar supplier beserta sisa yang belum dibayar |
| Field penting | `PayableNumber`, `SupplierId`, `SupplierInvoiceNumber`, `SupplierInvoiceDate`, `OriginalAmount`, `OutstandingAmount`, `PaidAmount`, `AdjustedAmount`, `DueDate`, `PaymentTermDays`, `Status` |
| Navigation property dan relasi | Menunjuk `MstSupplier` milik Administrator; punya banyak `FinSupplierPayableItem` dan `FinPaymentAllocation` |
| Pemakaian dalam alur bisnis | Diinput manual staf AP (`FIN-DEC-015`) karena modul Purchasing belum ada |
| Catatan desain | Pasangan (`SupplierId`, `SupplierInvoiceNumber`) MUST unik di antara baris yang belum dihapus — inilah satu-satunya penjaga terhadap invoice supplier yang terinput dua kali, karena tidak ada PO yang bisa dicocokkan |
| Ekuivalen model lama | `PembayaranAP` dan `RekapAP` pada V1 |

### 4.10 `FinSupplierPayableItem`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinSupplierPayableItem.cs` |
| Kategori | Transaksi — rincian |
| Tanggung jawab utama | Merinci isi satu invoice supplier |
| Field penting | `PayableId`, `Description`, `Quantity`, `UnitPrice`, `Amount` |
| Navigation property dan relasi | Milik `FinSupplierPayable` |
| Pemakaian dalam alur bisnis | Diisi bersamaan saat utang diinput |
| Catatan desain | Jumlah seluruh `Amount` baris MUST sama dengan `OriginalAmount` induknya |
| Ekuivalen model lama | `DetailPembayaranAP` pada V1 |

### 4.11 `FinDoctorPayable`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinDoctorPayable.cs` |
| Kategori | Transaksi — aggregate root utang dokter |
| Tanggung jawab utama | Mencatat kewajiban membayar jasa medis dokter yang fee-nya sudah disetujui Medical Fee |
| Field penting | `PayableNumber`, `DoctorId`, `SourceDoctorServiceFeeId`, `SourceApHandoffId`, `PeriodCode`, `OriginalAmount`, `OutstandingAmount`, `PaidAmount`, `Status`, `RecognizedAt` |
| Navigation property dan relasi | Punya banyak `FinDoctorPayableItem` dan `FinPaymentAllocation` |
| Pemakaian dalam alur bisnis | Dibuat setelah `DoctorServiceFee` berstatus disetujui — **bukan** saat `BilApHandoff` datang |
| Catatan desain | `SourceDoctorServiceFeeId` MUST unik: satu fee disetujui menghasilkan paling banyak satu utang. `BilApHandoff` hanya rujukan kesiapan, bukan sumber nilai (`FIN-DEC-003`, Opsi B) |
| Ekuivalen model lama | AP Dokter / Jasa Medis pada V1 |

### 4.12 `FinDoctorPayableItem`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinDoctorPayableItem.cs` |
| Kategori | Transaksi — rincian |
| Tanggung jawab utama | Merinci layanan apa saja yang membentuk satu utang dokter |
| Field penting | `PayableId`, `SourceServiceFeeDetailId`, `Description`, `Amount` |
| Navigation property dan relasi | Milik `FinDoctorPayable` |
| Pemakaian dalam alur bisnis | Dibuat bersamaan dengan utangnya, disalin dari rincian fee |
| Catatan desain | Finance MUST NOT menghitung ulang nilai per layanan; ia menyalin |
| Ekuivalen model lama | — |

### 4.13 `FinPayment`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinPayment.cs` |
| Kategori | Transaksi — aggregate root pembayaran keluar |
| Tanggung jawab utama | Satu perintah bayar, yang boleh melunasi banyak utang sekaligus dalam bentuk rekap |
| Field penting | `PaymentNumber`, `PaymentType`, `PayeeReferenceId`, `BankAccountId`, `PaymentMethod`, `TotalAmount`, `AllocatedAmount`, `Status`, `ApprovalTier`, `RequestedBy`, `RequestedAt`, `ApprovedBy`, `ApprovedAt`, `PaidAt`, `ReferenceNumber` |
| Navigation property dan relasi | Menunjuk `MstBankAccount`; punya banyak `FinPaymentAllocation` |
| Pemakaian dalam alur bisnis | Dipakai staf AP untuk membayar supplier, dan untuk membayar rekap fee banyak dokter sekaligus |
| Catatan desain | `TotalAmount` MUST sama dengan jumlah seluruh alokasinya sebelum status boleh menjadi `PAID`. `ApprovalTier` diisi service dari total nominal (`FIN-DEC-022`) — ambangnya masih `FIN-OQ-010` |
| Ekuivalen model lama | `PembayaranAP` pada V1 |

### 4.14 `FinPaymentAllocation`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinPaymentAllocation.cs` |
| Kategori | Transaksi — baris alokasi |
| Tanggung jawab utama | Menjelaskan satu pembayaran rekap dipakai melunasi utang yang mana saja, sehingga tiap rupiah tetap tertelusur ke fee atau invoice aslinya |
| Field penting | `PaymentId`, `PayableType`, `SupplierPayableId`, `DoctorPayableId`, `Amount`, `IsReversal`, `ReversalOfAllocationId` |
| Navigation property dan relasi | Milik `FinPayment`; menunjuk salah satu dari dua jenis utang |
| Pemakaian dalam alur bisnis | Inilah yang menjawab keluhan sistem lama: dokter dobel atau lupa dibayar karena rekap dikerjakan di Excel terpisah (`FIN-DEC-019`) |
| Catatan desain | Tepat satu dari `SupplierPayableId`/`DoctorPayableId` terisi, dan MUST cocok dengan `PayableType` — ditegakkan check constraint (`FIN-DES-016`) |
| Ekuivalen model lama | `DetailPembayaranAP` pada V1 |

### 4.15 `FinPayableAdjustment`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinPayableAdjustment.cs` |
| Kategori | Transaksi — koreksi utang |
| Tanggung jawab utama | Mencatat retur atau koreksi nilai utang tanpa mengubah catatan aslinya |
| Field penting | `AdjustmentNumber`, `PayableType`, `SupplierPayableId`, `DoctorPayableId`, `Direction`, `Amount`, `Reason`, `Status`, `RequestedBy`, `ApprovedBy` |
| Navigation property dan relasi | Menunjuk salah satu dari dua jenis utang |
| Pemakaian dalam alur bisnis | Dipakai saat barang diretur atau nilai fee dikoreksi setelah utang terbentuk |
| Catatan desain | Memakai aturan tepat-satu-FK yang sama dengan `FinPaymentAllocation` |
| Ekuivalen model lama | — |

### 4.16 `FinBankDeposit`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/CashManagement/Models/FinBankDeposit.cs` |
| Kategori | Transaksi — setoran kas ke bank |
| Tanggung jawab utama | Mencatat perpindahan uang tunai dari brankas rumah sakit ke rekening bank |
| Field penting | `DepositNumber`, `DepositDate`, `BankAccountId`, `Amount`, `CashierShiftId`, `DepositSlipNumber`, `Status`, `PostedBy`, `PostedAt` |
| Navigation property dan relasi | Menunjuk `MstBankAccount`; boleh menunjuk shift kasir sebagai rujukan |
| Pemakaian dalam alur bisnis | Dibuat Treasury setelah menghitung uang fisik yang akan disetor |
| Catatan desain | Saat status menjadi `POSTED`, service MUST menghitung ulang saldo tersedia di dalam transaksi `Serializable` dan menolak bila nominal melebihi saldo (`FIN-DES-021`). Setoran sebagian diperbolehkan |
| Ekuivalen model lama | Setoran Bank pada V1 |

### 4.17 `FinDailyCashSnapshot`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/CashManagement/Models/FinDailyCashSnapshot.cs` |
| Kategori | Transaksi — posisi kas harian |
| Tanggung jawab utama | Menyimpan posisi kas satu tanggal: saldo awal, uang masuk, uang keluar, setoran, dan saldo akhir |
| Field penting | `CashDate`, `OpeningBalance`, `CashReceiptAmount`, `OtherReceiptAmount`, `DisbursementAmount`, `BankDepositAmount`, `ClosingBalance`, `Status`, `ClosedBy`, `ClosedAt` |
| Navigation property dan relasi | Tidak punya FK — angkanya diringkas dari `FinReceipt` dan `FinBankDeposit` saat penutupan |
| Pemakaian dalam alur bisnis | Ditutup Treasury setiap akhir hari |
| Catatan desain | `CashDate` MUST unik. Kas kecil **tidak** masuk perhitungan ini karena kolamnya terpisah (`FIN-DEC-020`, aturan bisnis #15). Baris yang sudah `CLOSED` MUST NOT berubah; transaksi terlambat masuk ke tanggal berikutnya (`FIN-DES-022`) |
| Ekuivalen model lama | Kas Harian pada V1 |

### 4.18 `MstBank`, `MstBankAccount`, `MstCurrency`, `MstExchangeRate`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` (keempatnya) |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/MasterData/Models/MstBank.cs`, `MstBankAccount.cs`, `MstCurrency.cs`, `MstExchangeRate.cs` |
| Kategori | Data induk milik Finance |
| Tanggung jawab utama | Menyediakan daftar bank, rekening rumah sakit, mata uang, dan kurs yang dipakai pembayaran dan setoran |
| Field penting | `MstBank`: `BankCode`, `BankName`, `SwiftCode`, `IsActive`. `MstBankAccount`: `BankId`, `AccountNumber`, `AccountName`, `AccountType`, `CurrencyCode`, `IsActive`. `MstCurrency`: `CurrencyCode`, `CurrencyName`, `Symbol`, `DecimalPlaces`, `IsBaseCurrency`, `IsActive`. `MstExchangeRate`: `CurrencyId`, `RateDate`, `BuyRate`, `SellRate`, `MiddleRate`, `Source` |
| Navigation property dan relasi | `MstBank` punya banyak `MstBankAccount`; `MstCurrency` punya banyak `MstExchangeRate` |
| Pemakaian dalam alur bisnis | Dipilih saat membuat pembayaran keluar dan saat mencatat setoran bank |
| Catatan desain | Memakai prefix `Mst`, bukan `Fin` (`FIN-DES-003`). Kurs hanya dipakai operasional; kejadian ke Accounting tetap IDR saja (`FIN-DEC-018`, aturan bisnis #7). Rekening yang sudah dipakai MUST dinonaktifkan, bukan dihapus — mengikuti pola `MstPettyCashCategory` |
| Ekuivalen model lama | Master Bank / Bank Account pada V1 |

### 4.19 `FinAccountingEventOutbox`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinAccountingEventOutbox.cs` |
| Kategori | Transaksi — kotak keluar integrasi |
| Tanggung jawab utama | Menyimpan salinan persis pesan yang akan dikirim ke Accounting, beserta status pengirimannya |
| Field penting | `EventNumber`, `EventTypeCode`, `SourceModule`, `SourceTransactionId`, `SourceVersion`, `EventOccurredAt`, `AccountingDate`, `Amount`, `CurrencyCode`, `LegalEntityId`, `CorrelationId`, `CausationId`, `ComponentsJson`, `PayloadJson`, `DeliveryStatus`, `HoldReason`, `AttemptCount`, `LastAttemptAt`, `LastResponseCode`, `AccountingReceiptNumber`, `AccountingJournalNumber` |
| Navigation property dan relasi | Punya banyak `FinAccountingEventAttempt` |
| Pemakaian dalam alur bisnis | Ditulis otomatis setiap kali Finance mengakui piutang, menerima uang, mengakui utang, atau membayar |
| Catatan desain | Ditulis di transaksi yang sama dengan fakta bisnisnya (`FIN-DES-017`). Dua lapis unique melindungi dari jurnal ganda (`FIN-DES-019`). `PayloadJson` MUST NOT memuat `PatientId`, nomor rekam medis, maupun `DoctorId` (aturan bisnis #6) |
| Ekuivalen model lama | — |

### 4.20 `FinAccountingEventAttempt`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinAccountingEventAttempt.cs` |
| Kategori | Transaksi — jejak percobaan kirim |
| Tanggung jawab utama | Menyimpan riwayat setiap percobaan pengiriman, supaya kegagalan berulang bisa ditelusuri |
| Field penting | `OutboxId`, `AttemptNumber`, `AttemptedAt`, `ResponseCode`, `ResponseBody`, `DurationMs`, `ErrorMessage` |
| Navigation property dan relasi | Milik `FinAccountingEventOutbox` |
| Pemakaian dalam alur bisnis | Diisi worker pengiriman |
| Catatan desain | Baris ini append-only. `ResponseBody` MUST dipotong panjangnya agar tidak menggelembungkan tabel |
| Ekuivalen model lama | — |

### 4.21 `FinSubledgerPeriodBalance`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinSubledgerPeriodBalance.cs` |
| Kategori | Transaksi — saldo tutup periode |
| Tanggung jawab utama | Menyimpan saldo akhir subledger per akun kontrol yang dikirim ke Accounting saat tutup periode |
| Field penting | `LegalEntityId`, `AccountingPeriodCode`, `ControlAccountCode`, `SubledgerBalance`, `AsOfDate`, `Status`, `SubmittedAt` |
| Navigation property dan relasi | — |
| Pemakaian dalam alur bisnis | Dibuat saat Finance menutup periode, sebelum Accounting menutup bukunya |
| Catatan desain | Nama field mengikuti draf `FIN-DEC-023` yang **belum dikonfirmasi Accounting** (`FIN-OQ-011`). Karena itu rumpun ini `POST-MVP` |
| Ekuivalen model lama | — |

### 4.22 Service

| Service | Status | Lokasi file | Fungsi utama | Dipanggil oleh | Membuka transaksi |
|---|---|---|---|---|:---:|
| `FinanceBillingIntakeService` | `Baru` | `BillingIntake/Services/FinanceBillingIntakeService.cs` | Membaca handoff Billing, membuat piutang/utang/penerimaan yang sesuai, lalu menandai ACK | `FinanceBillingIntakeController`, hosted job | Ya — `Serializable` |
| `FinanceReceivableService` | `Baru` | `Receivable/Services/FinanceReceivableService.cs` | Satu-satunya penulis `OutstandingAmount` piutang; mengurus aging, koreksi, write-off | `FinanceReceivablesController` | Ya — `Serializable` |
| `FinanceReceiptService` | `Baru` | `Collection/Services/FinanceReceiptService.cs` | Membuat penerimaan dari tender, mengalokasikan manual, dan membalik penerimaan | `FinanceReceiptsController`, `FinanceBillingIntakeService` | Ya — `Serializable` |
| `FinanceSupplierPayableService` | `Baru` | `Payable/Services/FinanceSupplierPayableService.cs` | Input manual utang supplier dan koreksinya | `FinanceSupplierPayablesController` | Ya |
| `FinanceDoctorPayableService` | `Baru` | `Payable/Services/FinanceDoctorPayableService.cs` | Membentuk utang dokter dari fee yang sudah disetujui | `FinanceDoctorPayablesController` | Ya |
| `FinancePaymentService` | `Baru` | `Payable/Services/FinancePaymentService.cs` | Menyusun pembayaran rekap, menegakkan approval berjenjang, mengalokasikan ke banyak utang | `FinancePaymentsController` | Ya — `Serializable` |
| `FinanceCashManagementService` | `Baru` | `CashManagement/Services/FinanceCashManagementService.cs` | Menghitung saldo kas tersedia, memposting setoran, menutup kas harian | `FinanceBankDepositsController`, `FinanceDailyCashController` | Ya — `Serializable` |
| `FinanceMasterDataService` | `Baru` | `MasterData/Services/FinanceMasterDataService.cs` | CRUD bank, rekening, mata uang, kurs | `FinanceBanksController` dan tiga controller master lain | Tidak — CRUD sederhana |
| `FinanceAccountingOutboxService` | `Baru` | `AccountingIntegration/Services/FinanceAccountingOutboxService.cs` | Menulis baris outbox di dalam transaksi pemanggil; melepas status tertahan saat tagihan final | Seluruh service Finance lain | Tidak membuka sendiri — **ikut** transaksi pemanggil (`FIN-DES-017`) |
| `FinanceAccountingDeliveryWorker` | `Baru` | `AccountingIntegration/Services/FinanceAccountingDeliveryWorker.cs` | `IHostedService` yang mengirim outbox ke Accounting dan mencatat percobaannya | Runtime | Ya, per baris |

`FinanceAccountingOutboxService` sengaja **tidak** membuka transaksi sendiri. Kalau ia membuka
transaksi terpisah, akan ada celah waktu ketika piutang sudah tersimpan tetapi kejadiannya
belum — persis masalah yang hendak dicegah pola outbox.

### 4.23 Controller

| Controller | Status | Lokasi file | Service yang dipakai | Grup Swagger |
|---|---|---|---|---|
| `FinanceBillingIntakeController` | `Baru` | `BillingIntake/Controllers/FinanceBillingIntakeController.cs` | `FinanceBillingIntakeService` | `Corporate / Finance Management / Billing Intake` |
| `FinanceReceivablesController` | `Baru` | `Receivable/Controllers/FinanceReceivablesController.cs` | `FinanceReceivableService` | `Corporate / Finance Management / Receivable` |
| `FinanceReceiptsController` | `Baru` | `Collection/Controllers/FinanceReceiptsController.cs` | `FinanceReceiptService` | `Corporate / Finance Management / Receipt` |
| `FinanceSupplierPayablesController` | `Baru` | `Payable/Controllers/FinanceSupplierPayablesController.cs` | `FinanceSupplierPayableService` | `Corporate / Finance Management / Supplier Payable` |
| `FinanceDoctorPayablesController` | `Baru` | `Payable/Controllers/FinanceDoctorPayablesController.cs` | `FinanceDoctorPayableService` | `Corporate / Finance Management / Doctor Payable` |
| `FinancePaymentsController` | `Baru` | `Payable/Controllers/FinancePaymentsController.cs` | `FinancePaymentService` | `Corporate / Finance Management / Payment` |
| `FinanceBankDepositsController` | `Baru` | `CashManagement/Controllers/FinanceBankDepositsController.cs` | `FinanceCashManagementService` | `Corporate / Finance Management / Bank Deposit` |
| `FinanceDailyCashController` | `Baru` | `CashManagement/Controllers/FinanceDailyCashController.cs` | `FinanceCashManagementService` | `Corporate / Finance Management / Daily Cash` |
| `FinanceBanksController` | `Baru` | `MasterData/Controllers/FinanceBanksController.cs` | `FinanceMasterDataService` | `Corporate / Finance Management / Master Data / Bank` |
| `FinanceBankAccountsController` | `Baru` | `MasterData/Controllers/FinanceBankAccountsController.cs` | `FinanceMasterDataService` | `Corporate / Finance Management / Master Data / Bank Account` |
| `FinanceCurrenciesController` | `Baru` | `MasterData/Controllers/FinanceCurrenciesController.cs` | `FinanceMasterDataService` | `Corporate / Finance Management / Master Data / Currency` |
| `FinanceAccountingEventsController` | `Baru` | `AccountingIntegration/Controllers/FinanceAccountingEventsController.cs` | `FinanceAccountingOutboxService` | `Corporate / Finance Management / Accounting Event Monitor` |
| `PettyCashBudgetController` | `Sudah ada` | `PettyCash/Controllers/PettyCashBudgetController.cs` | `PettyCashBudgetService` | `Corporate / Finance Management / Petty Cash / Budget` |
| `PettyCashCategoriesController` | `Sudah ada` | `MasterData/Controllers/PettyCashCategoriesController.cs` | `PettyCashCategoryService` | `Corporate / Finance Management / Master Data / Petty Cash Category` |

Seluruh controller baru memakai **satu** `[Route]` kanonik `api/v1/corporate/finance-management/...`.
Route alias `health-services/billing-management/...` yang ada pada dua controller Petty Cash
**MUST NOT** ditiru — alias itu warisan sejarah perpindahan folder, bukan pola yang berlaku.

---

## 5. Arsitektur folder

```text
Areas/Corporate/FinanceManagement/
├── BillingIntake/                      # BARU — wajib didaftarkan registry (FIN-DES-002)
│   ├── Controllers/FinanceBillingIntakeController.cs        # Baru
│   ├── Dtos/FinanceBillingIntakeDtos.cs                     # Baru
│   ├── Models/FinBillingHandoffIntake.cs                    # Baru
│   └── Services/FinanceBillingIntakeService.cs              # Baru
├── Receivable/                         # BARU
│   ├── Controllers/FinanceReceivablesController.cs          # Baru
│   ├── Dtos/FinanceReceivableDtos.cs                        # Baru
│   ├── Models/FinReceivable.cs                              # Baru
│   ├── Models/FinReceivableItem.cs                          # Baru
│   ├── Models/FinReceivableDocument.cs                      # Baru
│   ├── Models/FinReceivableAdjustment.cs                    # Baru
│   ├── Models/FinReceivableWriteOff.cs                      # Baru
│   └── Services/FinanceReceivableService.cs                 # Baru
├── Collection/                         # BARU
│   ├── Controllers/FinanceReceiptsController.cs             # Baru
│   ├── Dtos/FinanceReceiptDtos.cs                           # Baru
│   ├── Models/FinReceipt.cs                                 # Baru
│   ├── Models/FinReceiptAllocation.cs                       # Baru
│   └── Services/FinanceReceiptService.cs                    # Baru
├── Payable/                            # BARU
│   ├── Controllers/FinanceSupplierPayablesController.cs     # Baru
│   ├── Controllers/FinanceDoctorPayablesController.cs       # Baru
│   ├── Controllers/FinancePaymentsController.cs             # Baru
│   ├── Dtos/FinancePayableDtos.cs                           # Baru
│   ├── Dtos/FinancePaymentDtos.cs                           # Baru
│   ├── Models/FinSupplierPayable.cs                         # Baru
│   ├── Models/FinSupplierPayableItem.cs                     # Baru
│   ├── Models/FinDoctorPayable.cs                           # Baru
│   ├── Models/FinDoctorPayableItem.cs                       # Baru
│   ├── Models/FinPayment.cs                                 # Baru
│   ├── Models/FinPaymentAllocation.cs                       # Baru
│   ├── Models/FinPayableAdjustment.cs                       # Baru
│   ├── Services/FinanceSupplierPayableService.cs            # Baru
│   ├── Services/FinanceDoctorPayableService.cs              # Baru
│   └── Services/FinancePaymentService.cs                    # Baru
├── CashManagement/                     # BARU
│   ├── Controllers/FinanceBankDepositsController.cs         # Baru
│   ├── Controllers/FinanceDailyCashController.cs            # Baru
│   ├── Dtos/FinanceCashManagementDtos.cs                    # Baru
│   ├── Models/FinBankDeposit.cs                             # Baru
│   ├── Models/FinDailyCashSnapshot.cs                       # Baru
│   └── Services/FinanceCashManagementService.cs             # Baru
├── AccountingIntegration/              # BARU
│   ├── Controllers/FinanceAccountingEventsController.cs     # Baru
│   ├── Dtos/FinanceAccountingEventDtos.cs                   # Baru
│   ├── Models/FinAccountingEventOutbox.cs                   # Baru
│   ├── Models/FinAccountingEventAttempt.cs                  # Baru
│   ├── Models/FinSubledgerPeriodBalance.cs                  # Baru
│   ├── Services/FinanceAccountingOutboxService.cs           # Baru
│   └── Services/FinanceAccountingDeliveryWorker.cs          # Baru
├── MasterData/                         # SUDAH ADA — bertambah isi
│   ├── Controllers/PettyCashCategoriesController.cs         # Sudah ada
│   ├── Controllers/FinanceBanksController.cs                # Baru
│   ├── Controllers/FinanceBankAccountsController.cs         # Baru
│   ├── Controllers/FinanceCurrenciesController.cs           # Baru
│   ├── DTOs/PettyCashCategoryDtos.cs                        # Sudah ada
│   ├── DTOs/FinanceMasterDataDtos.cs                        # Baru
│   ├── Models/MstPettyCashCategory.cs                       # Sudah ada
│   ├── Models/MstBank.cs                                    # Baru
│   ├── Models/MstBankAccount.cs                             # Baru
│   ├── Models/MstCurrency.cs                                # Baru
│   ├── Models/MstExchangeRate.cs                            # Baru
│   ├── Services/PettyCashCategoryService.cs                 # Sudah ada
│   └── Services/FinanceMasterDataService.cs                 # Baru
└── PettyCash/                          # SUDAH ADA — TIDAK disentuh pass ini
    ├── Controllers/PettyCashBudgetController.cs             # Sudah ada
    ├── Dtos/PettyCashBudgetDtos.cs                          # Sudah ada
    ├── Models/FinPettyCashBudget.cs                         # Sudah ada
    ├── Models/FinPettyCashBudgetMovement.cs                 # Sudah ada
    └── Services/PettyCashBudgetService.cs                   # Sudah ada

Repositories/Configurations/Corporate/FinanceManagement/
├── BillingIntake/FinBillingHandoffIntakeConfiguration.cs    # Baru
├── Receivable/FinReceivableConfiguration.cs                 # Baru
├── Receivable/FinReceivableItemConfiguration.cs             # Baru
├── Receivable/FinReceivableDocumentConfiguration.cs         # Baru
├── Receivable/FinReceivableAdjustmentConfiguration.cs       # Baru
├── Receivable/FinReceivableWriteOffConfiguration.cs         # Baru
├── Collection/FinReceiptConfiguration.cs                    # Baru
├── Collection/FinReceiptAllocationConfiguration.cs          # Baru
├── Payable/FinSupplierPayableConfiguration.cs               # Baru
├── Payable/FinSupplierPayableItemConfiguration.cs           # Baru
├── Payable/FinDoctorPayableConfiguration.cs                 # Baru
├── Payable/FinDoctorPayableItemConfiguration.cs             # Baru
├── Payable/FinPaymentConfiguration.cs                       # Baru
├── Payable/FinPaymentAllocationConfiguration.cs             # Baru
├── Payable/FinPayableAdjustmentConfiguration.cs             # Baru
├── CashManagement/FinBankDepositConfiguration.cs            # Baru
├── CashManagement/FinDailyCashSnapshotConfiguration.cs      # Baru
├── AccountingIntegration/FinAccountingEventOutboxConfiguration.cs   # Baru
├── AccountingIntegration/FinAccountingEventAttemptConfiguration.cs  # Baru
├── AccountingIntegration/FinSubledgerPeriodBalanceConfiguration.cs  # Baru
├── MasterData/MstPettyCashCategoryConfiguration.cs          # Sudah ada
├── MasterData/MstBankConfiguration.cs                       # Baru
├── MasterData/MstBankAccountConfiguration.cs                # Baru
├── MasterData/MstCurrencyConfiguration.cs                   # Baru
├── MasterData/MstExchangeRateConfiguration.cs               # Baru
└── PettyCash/                                               # Sudah ada, tidak disentuh
```

**Catatan utang teknis yang MUST NOT ditiru:** dua controller Petty Cash memiliki `[Route]`
ganda (kanonik `corporate/finance-management` dan alias `health-services/billing-management`).
Alias itu peninggalan perpindahan folder 17 September 2026 dan hanya sah untuk kedua controller
tersebut. Controller baru memakai satu route kanonik saja. Perapian alias itu, bila kelak
diinginkan, MUST menjadi task tersendiri dengan approval pemilik modul — bukan dirapikan
diam-diam di tengah task lain.

### 5.1 Pendaftaran di luar folder modul

| Berkas | Perubahan | Alasan |
|---|---|---|
| `Repositories/ApplicationDbContext.cs` | Tambah 21 `DbSet<T>` baru | Pola existing: `DbSet<FinPettyCashBudget>` baris 619 |
| `Program.cs` | Tambah 9 `builder.Services.AddScoped<T>()` dan 1 `AddHostedService` | Pola existing: `AddScoped<PettyCashBudgetService>()` baris 732 |
| `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` | Tambah baris untuk enam submodul baru | `QBE-MOD-003` — **MUST** dilakukan sebelum file model pertama ditulis |

---

## 6. Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `FinBillingHandoffIntake` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceivable` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceivableItem` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceivableDocument` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceivableAdjustment` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceivableWriteOff` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceipt` | `Baru` | Seluruh kolom | Tabel baru |
| `FinReceiptAllocation` | `Baru` | Seluruh kolom | Tabel baru |
| `FinSupplierPayable` | `Baru` | Seluruh kolom | Tabel baru |
| `FinSupplierPayableItem` | `Baru` | Seluruh kolom | Tabel baru |
| `FinDoctorPayable` | `Baru` | Seluruh kolom | Tabel baru |
| `FinDoctorPayableItem` | `Baru` | Seluruh kolom | Tabel baru |
| `FinPayment` | `Baru` | Seluruh kolom | Tabel baru |
| `FinPaymentAllocation` | `Baru` | Seluruh kolom | Tabel baru |
| `FinPayableAdjustment` | `Baru` | Seluruh kolom | Tabel baru |
| `FinBankDeposit` | `Baru` | Seluruh kolom | Tabel baru |
| `FinDailyCashSnapshot` | `Baru` | Seluruh kolom | Tabel baru |
| `MstBank` | `Baru` | Seluruh kolom | Tabel baru |
| `MstBankAccount` | `Baru` | Seluruh kolom | Tabel baru |
| `MstCurrency` | `Baru` | Seluruh kolom | Tabel baru |
| `MstExchangeRate` | `Baru` | Seluruh kolom | Tabel baru |
| `FinAccountingEventOutbox` | `Baru` | Seluruh kolom | Tabel baru |
| `FinAccountingEventAttempt` | `Baru` | Seluruh kolom | Tabel baru |
| `FinSubledgerPeriodBalance` | `Baru` | Seluruh kolom | Tabel baru |
| `BilArHandoff` | `Diperbarui` — **milik Billing** | Tambah `BenefitOwnerId uuid NULL`, tambah `BenefitRelationship varchar(30) NULL`, tambah nilai `EMPLOYEE_BENEFIT` pada check constraint `DebtorType` | Dua kolom nullable, aman tanpa pengisian data lama. **Migration ini milik tim Billing**, bukan Finance |
| `BilCollectionHandoff` | `Baru` — **milik Billing** | Seluruh kolom | Tabel baru, dibangun tim Billing (`FIN-DES-023`) |
| `FinPettyCashBudget` | `Sudah ada` | Tidak ada | Tidak disentuh |
| `FinPettyCashBudgetMovement` | `Sudah ada` | Tidak ada | Tidak disentuh |
| `MstPettyCashCategory` | `Sudah ada` | Tidak ada | Tidak disentuh |
| `MstSupplier` | `Sudah ada` — milik Administrator | Tidak ada | Dipakai apa adanya (`FIN-DEC-014`) |

## 7. Rencana migration

Seluruh migration di bawah **memerlukan otorisasi terpisah** untuk dibuat maupun dijalankan
(`AGENTS.md`, bagian Keselamatan Database). Desain ini tidak memberi wewenang itu.

| Urut | Nama migration | Isi | Tanpa downtime | Pengisian data lama | Langkah mundur |
|---:|---|---|:---:|---|---|
| 1 | `AddFinanceMasterData` | `MstBank`, `MstBankAccount`, `MstCurrency`, `MstExchangeRate` | Ya | Tidak ada — tabel baru kosong | `Down()` menghapus empat tabel; belum ada yang menunjuknya |
| 2 | `AddFinanceReceivableAndCollection` | 5 tabel piutang + 2 tabel penerimaan | Ya | Tidak ada | `Down()` menghapus tujuh tabel |
| 3 | `AddFinanceBillingIntake` | `FinBillingHandoffIntake` | Ya | Tidak ada | `Down()` menghapus satu tabel |
| 4 | `AddFinanceAccountingOutbox` | `FinAccountingEventOutbox`, `FinAccountingEventAttempt` | Ya | Tidak ada | `Down()` menghapus dua tabel |
| 5 | `AddFinancePayable` | 7 tabel utang dan pembayaran | Ya | Tidak ada | `Down()` menghapus tujuh tabel |
| 6 | `AddFinanceCashManagement` | `FinBankDeposit`, `FinDailyCashSnapshot` | Ya | Tidak ada | `Down()` menghapus dua tabel |
| 7 | `AddFinanceSubledgerPeriodBalance` | `FinSubledgerPeriodBalance` | Ya | Tidak ada | `Down()` menghapus satu tabel |
| — | `ExtendBilArHandoffWithEmployeeBenefit` | Dua kolom nullable pada `BilArHandoff` + perluasan check constraint | Ya | Baris lama tetap sah dengan kedua kolom `NULL` | `Down()` menghapus dua kolom dan mengembalikan check constraint |

Migration nomor 1 sampai 7 seluruhnya **aditif**: tidak ada tabel existing yang diubah, tidak
ada kolom yang dihapus, dan tidak ada data yang dipindahkan. Karena itu urutannya boleh
dipecah menjadi beberapa rilis tanpa saling mengunci, asalkan nomor 1 mendahului nomor 5 dan 6
(keduanya menunjuk `MstBankAccount`).

Migration terakhir **bukan milik Finance**. Ia menyentuh tabel Billing dan MUST dikerjakan tim
Billing setelah `FIN-DEC-006` dikonfirmasi.

## 8. Rencana data master awal

Modul dengan master kosong tidak dapat dipakai sama sekali. Isi minimum berikut MUST ada
sebelum fitur diaktifkan.

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `MstCurrency` | Sekurang-kurangnya satu baris `IDR` dengan `IsBaseCurrency = true`, `DecimalPlaces = 2` | ISO 4217; kontrak Accounting hanya menerima IDR (`FIN-DEC-018`) |
| `MstBank` | Bank tempat rumah sakit membuka rekening operasional | Daftar rekening rumah sakit dari Treasury |
| `MstBankAccount` | Sekurang-kurangnya satu rekening bertipe `COLLECTION` (tujuan setoran kasir) dan satu bertipe `PAYMENT` (sumber pembayaran keluar) | Treasury. Tanpa keduanya, setoran bank dan pembayaran AP tidak bisa dijalankan |
| `MstExchangeRate` | Boleh kosong saat mulai | Hanya dipakai bila ada transaksi non-IDR |
| `MstPettyCashCategory` | Sudah terisi `TRANSPORT`, `OPERASIONAL`, `KONSUMSI`, `MAINTENANCE`, `ATK` | Sudah ada di source, tidak perlu tindakan |
| `MstSupplier` | Supplier yang invoice-nya akan diinput | Milik Administrator; Finance hanya memakai |
| `AccEventType` di Accounting | **24 kode kejadian** — 17 dari `FIN-DEC-002` (sudah diratifikasi Accounting 24 September 2026) ditambah tujuh dari AMENDMENT REVISI 3 yang masih menunggu ratifikasi (`FIN-OQ-017`) | **Milik Accounting.** Kejadian berjenis yang belum terdaftar akan dijawab `422` `EVENT_TYPE_NOT_REGISTERED` dan berstatus Tertahan di sisi Accounting |

Nilai seperti tipe rekening dan kode mata uang **MUST** berasal dari master, **MUST NOT**
di-hardcode di controller maupun frontend.

## 9. Invariant dan batas transaksi

| Invariant | Ditegakkan di mana | Bila dilanggar |
|---|---|---|
| `FinReceivable.OriginalAmount = OutstandingAmount + AllocatedAmount + AdjustedAmount + WrittenOffAmount` | Service, di dalam transaksi `Serializable` | Transaksi dibatalkan; tidak ada baris tersimpan sebagian |
| `FinReceivable.OutstandingAmount >= 0` | Check constraint database + service | `422` |
| Satu `SourceTenderId` → paling banyak satu `FinReceipt` | Partial unique index | `409` |
| Satu `SourceHandoffKey` → paling banyak satu `FinReceivable` | Unique index | Intake ditandai sudah dikonsumsi, tidak membuat baris kedua |
| Satu `SourceDoctorServiceFeeId` → paling banyak satu `FinDoctorPayable` | Unique index | `409` |
| `FinReceipt.Amount = AllocatedAmount + UnallocatedAmount` | Service | Transaksi dibatalkan |
| `RequestedBy <> ApprovedBy` pada adjustment, write-off, dan payment | Check constraint + service | `422` |
| `FinPayment.TotalAmount = Σ FinPaymentAllocation.Amount` sebelum status `PAID` | Service | `422` |
| `FinPaymentAllocation`: tepat satu FK utang terisi sesuai `PayableType` | Check constraint | Baris ditolak database |
| `FinBankDeposit.Amount <= saldo kas tersedia` saat posting | Service, dihitung ulang di dalam transaksi `Serializable` | `422` |
| `FinDailyCashSnapshot.CashDate` unik | Unique index | `409` |
| `FinAccountingEventOutbox.EventNumber` unik | Unique index | Pengiriman ulang dianggap duplikat, aman |
| (`SourceModule`, `SourceTransactionId`, `EventTypeCode`, `SourceVersion`) unik | Unique index | Melindungi dari jurnal ganda walau nomor kejadian berbeda |
| `CurrencyCode = 'IDR'` pada seluruh baris outbox | Check constraint | Kontrak Accounting hanya menerima IDR (aturan bisnis #7) |

**Batas transaksi.** Satu transaksi database mencakup: fakta bisnisnya, pembaruan saldo
induknya, dan baris outbox-nya. Ketiganya berhasil bersama atau gagal bersama. Pengiriman ke
Accounting berada **di luar** transaksi itu — ia pekerjaan worker terpisah yang membaca outbox.

## 10. Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| `FinPractitionerPayable` terpisah dari `FinDoctorPayable` | Dua tabel yang hampir identik beserta dua jalur pembayaran yang harus dijaga konsisten. Diganti satu entity dengan kolom jenis penerima — lihat amendment revisi 2, `FIN-DES-025` |
| `FinSupplier` | Supplier sudah dimiliki Administrator (`MstSupplier`) dan field-nya sudah memuat termin pembayaran, limit kredit, dan rekening bank. `FIN-DEC-014` menutup ini |
| `FinPatient`, `FinDoctor` | Identitas pasien dan dokter milik modul lain. Finance cukup menyimpan Id-nya |
| `FinChartOfAccount`, `FinJournal` | COA dan jurnal milik Accounting. Menyalinnya akan melahirkan dua buku besar yang pasti berbeda setelah revisi pertama |
| `FinCashierShift` | Shift kasir milik Billing. Finance hanya menyimpan `CashierShiftId` untuk rekonsiliasi (aturan bisnis #12) |
| Tabel alokasi terpisah `FinSupplierPaymentAllocation` dan `FinDoctorPaymentAllocation` | Memecah query rekap menjadi dua dan menduplikasi logika pembalikan. Diganti satu tabel dengan check constraint (`FIN-DES-016`) |
| `FinDoctorServiceFee` | Perhitungan fee milik Medical Fee. Finance hanya menerima hasil yang sudah disetujui (`FIN-DEC-003`, Opsi B) |
| View SQL untuk kas harian | Angka yang sudah ditutup akan diam-diam berubah bila ada transaksi terlambat. Diganti tabel snapshot (`FIN-DES-022`) |
| Pencocokan otomatis FIFO pada alokasi piutang | `FIN-DEC-011` memilih manual penuh. Menambahkannya "supaya praktis" adalah keputusan bisnis baru, bukan keputusan teknis |
| Tabel `FinAgingBucket` | Aging diturunkan dari `DueDate` dan `OutstandingAmount` saat query. Menyimpannya berarti harus menghitung ulang setiap hari dan berisiko basi |
| Endpoint Finance yang menerima kejadian dari Accounting | Kontrak `ACC-XMOD-0.2` satu arah. Accounting adalah muara dan tidak menerbitkan kejadian balik |

---

# AMENDMENT REVISI 2 — Rumpun Payable

| Field | Nilai |
|---|---|
| Revisi | `2` |
| Tanggal | 20 September 2026 |
| Status | `approved` — `FIN-DES-025`..`028` disetujui Yasmin 20 September 2026 |
| Dipicu oleh | `MF-DEC-002`, `MF-DEC-005`, `MF-DEC-008` pada blueprint `medical-fee` |
| Menutup | `FIN-OQ-013`, `FIN-OQ-014` |
| Yang TIDAK disentuh | Seluruh rumpun MVP: data induk, intake Billing, piutang, penerimaan, alokasi, koreksi, write-off, kotak keluar kejadian. Bagian 1 sampai 10 di atas tetap berlaku apa adanya kecuali yang disebut eksplisit di bawah |

Amendment ini menyentuh `EPIC FIN-08` dan `EPIC FIN-09` yang keduanya `POST-MVP` dan **nol baris
kode**, sehingga tidak ada yang perlu dibongkar.

## A.1 Mengapa amendment ini ada

Dua keputusan modul Medical Fee membuat rancangan revisi 1 tidak lagi cukup:

| Keputusan Medical Fee | Akibatnya pada Finance |
|---|---|
| `MF-DEC-002` — penerima jasa bukan hanya dokter, tetapi juga tenaga kesehatan lain | `FinDoctorPayable` yang namanya dan bentuknya khusus dokter tidak dapat menampungnya |
| `MF-DEC-005` — Medical Fee menyerahkan jasa **kotor**; seluruh potongan diterapkan Finance | `FinPayment` revisi 1 **tidak punya tempat sama sekali** untuk PPh 21, kasbon, potongan hutang pasien yang dijamin potong honor, sitting fee, KSO, dan iuran |

Praktik yang harus ditampung terdokumentasi pada `evidence/03-referensi-meeting-rs-mmc.md`:
jasa kotor per dokter direkap sebulan, lalu dikurangi dan ditambah beberapa pos sebelum
ditransfer sekali sebagai satu angka bersih.

## A.2 Keputusan arsitektur baru

| ID | Keputusan | Dasar | Konsekuensi |
|---|---|---|---|
| `FIN-DES-025` | `FinDoctorPayable` **digantikan** `FinMedicalServicePayable`. Jenis penerima dibedakan kolom `PayeeType` (`DOCTOR`, `NURSE`, `OTHER_PRACTITIONER`), bukan tabel terpisah per jenis | `MF-DEC-002`, `MF-DEC-008`; mengikuti pola `FIN-DES-015` yang sudah memakai satu `FinPayment` untuk supplier dan dokter | Menghindari tabel kembar. `PayeeReferenceId` menunjuk tenaga medis apa pun, bukan khusus dokter |
| `FIN-DES-026` | Entity baru `FinPaymentDeduction` menyimpan potongan dan tambahan pada satu pembayaran, satu baris per pos | `MF-DEC-005`; pos-pos pada `evidence/03-referensi-meeting-rs-mmc.md` | Potongan bersifat per-penerima-per-periode, jadi melekat pada **pembayaran**, bukan pada utang. Kasbon tidak perlu dibagi ke puluhan baris jasa |
| `FIN-DES-027` | `FinPayment` bertambah `NetTransferAmount`. **Invariant lama tetap berlaku**: `TotalAmount` = jumlah alokasi ke utang. Invariant baru mendampinginya: `NetTransferAmount` = `TotalAmount` − potongan + tambahan | Menjaga `FIN-DES-015` tetap benar alih-alih mengubah arti `TotalAmount` | Dua angka punya makna berbeda dan keduanya dibutuhkan: `TotalAmount` menjawab "berapa utang yang lunas", `NetTransferAmount` menjawab "berapa uang yang keluar" |
| `FIN-DES-028` | Utang jasa tetap lunas sebesar **alokasinya**, bukan sebesar uang yang ditransfer | Potongan adalah urusan antara rumah sakit dan penerima, bukan pengurang kewajiban | Dokter dengan jasa Rp 24.500.000 dan potongan Rp 4.500.000 menerima transfer Rp 20.000.000, tetapi utang jasanya **lunas penuh** Rp 24.500.000 |

`FIN-DES-028` adalah bagian yang paling mudah salah dirancang. Bila potongan diperlakukan
sebagai pengurang utang, utang jasa tidak akan pernah lunas dan sisanya menumpuk selamanya.

## A.3 Contoh berangka

> Dr. Andi (nama samaran) punya tiga utang jasa bulan Agustus 2026: Rp 12.000.000,
> Rp 9.500.000, dan Rp 3.000.000. Totalnya Rp 24.500.000.
>
> Potongan bulan itu: PPh 21 Rp 1.225.000, kasbon Rp 3.000.000, iuran kerohanian Rp 100.000.
> Ada tambahan sitting fee Rp 500.000.
>
> Yang tersimpan:
>
> | Angka | Nilai | Artinya |
> |---|---|---|
> | `TotalAmount` | Rp 24.500.000 | Jumlah utang jasa yang dilunasi |
> | Tiga baris `FinPaymentAllocation` | 12.000.000 + 9.500.000 + 3.000.000 | Utang mana saja yang lunas |
> | Empat baris `FinPaymentDeduction` | −1.225.000, −3.000.000, −100.000, +500.000 | Rincian potongan dan tambahan |
> | `NetTransferAmount` | Rp 20.675.000 | Uang yang benar-benar ditransfer |
>
> Ketiga utang jasa berstatus **lunas penuh**, walaupun yang ditransfer lebih kecil.

## A.4 Class diagram — rumpun Payable sesudah amendment

```mermaid
classDiagram
    class FinMedicalServicePayable {
        +Guid Id
        +string PayableNumber
        +string PayeeType
        +Guid PayeeReferenceId
        +Guid SourceMedicalServiceFeeId
        +string PeriodCode
        +decimal OutstandingAmount
        +string Status
        +Guid RowVersion
    }
    class FinPayment {
        +Guid Id
        +string PaymentType
        +decimal TotalAmount
        +decimal AllocatedAmount
        +decimal DeductionAmount
        +decimal AdditionAmount
        +decimal NetTransferAmount
        +string Status
        +Guid RowVersion
    }
    class FinPaymentAllocation {
        +Guid Id
        +Guid PaymentId
        +string PayableType
        +Guid SupplierPayableId
        +Guid MedicalServicePayableId
        +decimal Amount
    }
    class FinPaymentDeduction {
        +Guid Id
        +Guid PaymentId
        +string DeductionType
        +string Direction
        +decimal Amount
        +string Reason
    }
    FinPayment "1" --> "1..*" FinPaymentAllocation : melunasi lewat
    FinPayment "1" --> "0..*" FinPaymentDeduction : dipotong atau ditambah
    FinMedicalServicePayable "1" --> "0..*" FinPaymentAllocation : dilunasi oleh
```

## A.5 Penjelasan class baru dan berubah

### `FinMedicalServicePayable` — menggantikan `FinDoctorPayable`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` — menggantikan `FinDoctorPayable` yang belum pernah ditulis kodenya |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinMedicalServicePayable.cs` |
| Kategori | Transaksi — aggregate root utang jasa tenaga medis |
| Tanggung jawab utama | Mencatat kewajiban membayar jasa tenaga medis yang hasilnya sudah disetujui modul Medical Fee |
| Field penting | `PayableNumber`, `PayeeType`, `PayeeReferenceId`, `SourceMedicalServiceFeeId`, `PeriodCode`, `OriginalAmount`, `OutstandingAmount`, `PaidAmount`, `AdjustedAmount`, `Status`, `RecognizedAt`, `RowVersion` |
| Navigation property dan relasi | Punya banyak `FinMedicalServicePayableItem` dan `FinPaymentAllocation` |
| Pemakaian dalam alur bisnis | Dibuat setelah hasil jasa disetujui Medical Fee — bukan saat `BilApHandoff` datang |
| Catatan desain | `SourceMedicalServiceFeeId` MUST unik: satu hasil jasa yang disetujui menghasilkan paling banyak satu utang. `PayeeType` menentukan makna `PayeeReferenceId`, dan keduanya **sensitif** |
| Ekuivalen model lama | `FinDoctorPayable` pada revisi 1 — digantikan, belum pernah diimplementasikan |

### `FinPaymentDeduction` — baru

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinPaymentDeduction.cs` |
| Kategori | Transaksi — baris potongan dan tambahan |
| Tanggung jawab utama | Merinci mengapa uang yang ditransfer berbeda dari jumlah utang yang dilunasi |
| Field penting | `PaymentId`, `DeductionType`, `Direction`, `Amount`, `Reason`, `ReferenceNumber` |
| Navigation property dan relasi | Milik `FinPayment` |
| Pemakaian dalam alur bisnis | Diisi staf AP saat menyusun rekap pembayaran, sebelum diajukan untuk disetujui |
| Catatan desain | `Direction` membedakan potongan dari tambahan, karena "Atless" di praktik memuat keduanya. Nilai `Amount` selalu positif; arahnya ditentukan `Direction`. Baris ini **tidak pernah** mengurangi `OutstandingAmount` utang (`FIN-DES-028`) |
| Ekuivalen model lama | — |

### `FinPayment` — diperbarui

| Kolom yang ditambahkan | Tipe | Keterangan |
|---|---|---|
| `DeductionAmount` | `decimal(18,2)` | Jumlah seluruh baris berarah potongan |
| `AdditionAmount` | `decimal(18,2)` | Jumlah seluruh baris berarah tambahan |
| `NetTransferAmount` | `decimal(18,2)` | `TotalAmount` − `DeductionAmount` + `AdditionAmount` |

Kolom lain pada `FinPayment` **tidak berubah**.

### `FinPaymentAllocation` dan `FinPayableAdjustment` — diperbarui

Kolom `DoctorPayableId` diganti namanya menjadi `MedicalServicePayableId`, menunjuk
`FinMedicalServicePayable`. Nilai `PayableType` berubah dari `DOCTOR` menjadi
`MEDICAL_SERVICE`. Aturan tepat-satu-FK (`FIN-DES-016`) **tetap berlaku apa adanya**.

## A.6 Jenis potongan yang dikenal

Diturunkan dari praktik pada `evidence/03-referensi-meeting-rs-mmc.md`. Disimpan sebagai
`string` dengan check constraint, mengikuti `FIN-DES-004`.

| `DeductionType` | Arah lazim | Keterangan |
|---|---|---|
| `PPH21` | Potongan | Pajak penghasilan atas jasa |
| `KASBON` | Potongan | Pinjaman yang sudah diambil penerima |
| `PATIENT_DEBT` | Potongan | Hutang pasien yang dijamin dipotong dari honor |
| `SITTING_FEE` | Tambahan | Honor kehadiran |
| `KSO` | Potongan | Kerja sama operasional |
| `IURAN` | Potongan | Iuran kerohanian dan sejenisnya |
| `OTHER` | Keduanya | Wajib mengisi `Reason` |

Daftar ini **MUST** dapat bertambah tanpa perubahan skema — hanya check constraint yang
diperbarui.

## A.7 Status model sesudah amendment

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `FinMedicalServicePayable` | `Baru` | Seluruh kolom | Menggantikan rencana tabel `FinDoctorPayable` |
| `FinMedicalServicePayableItem` | `Baru` | Seluruh kolom | Menggantikan rencana `FinDoctorPayableItem` |
| `FinPaymentDeduction` | `Baru` | Seluruh kolom | Tabel baru |
| `FinPayment` | `Diperbarui` | Tambah `DeductionAmount`, `AdditionAmount`, `NetTransferAmount` | Tiga kolom uang, bawaan nol |
| `FinPaymentAllocation` | `Diperbarui` | `DoctorPayableId` → `MedicalServicePayableId`; nilai `PayableType` `DOCTOR` → `MEDICAL_SERVICE` | Belum ada data, jadi bukan rename melainkan definisi awal |
| `FinPayableAdjustment` | `Diperbarui` | Sama seperti di atas | Sama |
| `FinDoctorPayable`, `FinDoctorPayableItem` | **Dibatalkan** | — | Tidak pernah dibuat; dihapus dari rencana migration `AddFinancePayable` |

Rencana migration pada bagian 7 nomor 5 (`AddFinancePayable`) **belum dijalankan**, sehingga
seluruh perubahan di atas masuk ke migration yang sama — bukan menjadi migration tambahan.

## A.8 Invariant yang ditambahkan

| Invariant | Ditegakkan di mana | Bila dilanggar |
|---|---|---|
| `FinPayment.NetTransferAmount = TotalAmount − DeductionAmount + AdditionAmount` | Check constraint + service | Transaksi dibatalkan |
| `NetTransferAmount >= 0` | Check constraint | `422` — potongan tidak boleh melebihi jasa yang dibayarkan |
| `FinPaymentDeduction.Amount > 0` | Check constraint | Ditolak database |
| `DeductionType = 'OTHER'` mewajibkan `Reason` terisi | Check constraint | Ditolak database |
| Satu `SourceMedicalServiceFeeId` → paling banyak satu utang jasa | Unique index | `409` |
| Potongan **tidak pernah** mengurangi `OutstandingAmount` utang | Service | Utang lunas sebesar alokasinya (`FIN-DES-028`) |

## A.9 Yang tetap tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel utang terpisah per jenis tenaga medis | Melahirkan tabel kembar beserta dua jalur pembayaran; diganti kolom `PayeeType` (`FIN-DES-025`) |
| Perhitungan PPh 21 di dalam Finance | Finance hanya **mencatat** nilainya. Cara menghitungnya mengikuti ketentuan pajak, dan bila kelak perlu otomatis, itu keputusan tersendiri |
| Master jenis potongan sebagai tabel | Daftarnya pendek dan jarang berubah; check constraint sudah cukup, mengikuti pola `FIN-DES-004` |
| Pengurangan utang oleh potongan | Akan membuat utang jasa tidak pernah lunas (`FIN-DES-028`) |

---

# AMENDMENT REVISI 3 — Uang Muka, Deposit, dan Selisih Kas

| Field | Nilai |
|---|---|
| Tanggal | 25 September 2026 |
| Masukan | `00-interview-decisions.md` — `FIN-DEC-030`..`044`, seluruhnya `approved` 25 September 2026 |
| Backend SHA | `d6cdfaf9` (branch `Yasmina`) — bergerak dari `09101d05`, impact scan tercatat di `01-existing-capability-map.md` bagian 9.3 |
| Kontrak yang ikut naik | `FIN-INTEGRATION-1.1`, `FIN-STATE-1.1` |
| Status keputusan | `FIN-DES-029`..`036` **`approved`** — Yasmin, 25 September 2026. Approval ini BUKAN otorisasi migration, perubahan source, maupun pengaktifan pengiriman |
| Yang TIDAK berubah | Seluruh `FIN-DES-001`..`028` tetap berlaku apa adanya. Tidak ada keputusan lama yang dicabut |

## B.1 Mengapa amendment ini ada

Dua sebab, dan keduanya berasal dari luar dokumen ini:

1. **Accounting meminta satu perubahan perilaku** (`ACC-DEC-091`): penerimaan sebelum tagihan
   final tidak lagi ditahan, melainkan terbit segera sebagai Uang Muka Pasien. Owner Finance
   menyetujuinya (`FIN-DEC-030`). Ini membatalkan wujud teknis `FIN-DEC-004` yang **sudah
   terkode** — satu-satunya amendment pada blueprint ini yang menyentuh source berjalan.
2. **Gerbang cutover `G6` menuntut kejelasan** deposit pasien, kelebihan bayar, dan selisih kas
   shift kasir. Jawabannya melahirkan tujuh kode kejadian baru (`FIN-DEC-031`, `034`, `035`,
   `040`..`044`).

**Temuan yang paling mengubah rencana, dan arahnya menguntungkan:** ketiga rumpun itu ternyata
**sudah dimiliki Billing sepenuhnya** dan Finance sudah punya akses bacanya. Tidak ada satu pun
tabel baru yang perlu dibuat Finance, dan tidak ada kontrak baru yang perlu diminta dari Billing.
Bukti lengkap di `01-existing-capability-map.md` `FIN-CAP-022`..`025`.

## B.2 Keputusan arsitektur baru

| ID | Keputusan | Dasar | Kenapa begitu |
|---|---|---|---|
| `FIN-DES-029` | Empat jenis fakta baru masuk lewat `FinBillingHandoffIntake` yang **sudah ada**, dengan menambah nilai `HandoffType`: `DEPOSIT_MOVEMENT`, `REFUNDABLE_CREDIT`, `REFUND_CASE`, `CASH_VARIANCE_REVIEW`. **Bukan** tabel intake baru | `FIN-DEC-040`..`044`; `FIN-DES-008` sudah menetapkan tabel itu sebagai "satu pintu masuk seluruh fakta dari Billing" | Tabelnya memang dirancang untuk ini: `HandoffType` sudah menjadi kolom pembeda, dan unique index `(HandoffType, SourceHandoffKey)` sudah menjaga satu fakta hanya diolah satu kali. Membuat tabel intake kedua akan melahirkan dua jalur idempotensi yang bisa saling menyimpang |
| `FIN-DES-030` | `FinAccountingEventOutbox` **tidak bertambah satu kolom pun**. Tujuh kode baru cukup memakai nilai `EventTypeCode` baru, dan idempotensinya memakai unique index yang sudah ada `(SourceModule, SourceTransactionId, EventTypeCode, SourceVersion)` | `FIN-DEC-031`..`044`; konfigurasi `FinAccountingEventOutboxConfiguration` baris 53-55 | `EventTypeCode` sengaja tidak dibatasi check constraint (komentar pada model menyebutnya eksplisit), sehingga kode baru tidak menuntut migration. `SourceTransactionId` diisi kunci fakta Billing, sehingga satu mutasi deposit tidak mungkin melahirkan dua kejadian sejenis |
| `FIN-DES-031` | Batas `Amount > 0` pada `FinanceAccountingOutboxService.ValidateRequest` **dipersempit**: hanya berlaku untuk kejadian bernilai moneter searah. `SELISIH-KAS-SHIFT` boleh **negatif** (kekurangan kas), `SALDO-SUBLEDGER` boleh **nol atau negatif** | `FIN-DEC-034`, `043`, `035`; `integration-contract.md` bagian 5.6 | Diverifikasi langsung: pembatasan itu **hanya ada di kode**, bukan di database — konfigurasi hanya menetapkan `HasPrecision(18,2)` tanpa check constraint nilai. Jadi relaksasinya **nol migration** |
| `FIN-DES-032` | `AccountingOutboxEventRequest` bertambah satu properti opsional `SubledgerBalance` (`AccountingPeriodCode`, `ControlAccountCode`). `BuildPayloadJson` menyertakannya **hanya** bila terisi | `FIN-DEC-035`; `integration-contract.md` bagian 5.2 | Payload tetap dibangun di dalam service, bukan diterima mentah dari pemanggil — penjagaan `FR-FIN-073` (data pasien tidak pernah ikut) tetap terkunci di level tipe. Menambah satu objek bertipe tetap tidak membuka jalan field bebas |
| `FIN-DES-033` | Properti `RequiresFinalization` pada `AccountingOutboxEventRequest` **dicabut**. Penentuan perlakuan pra-finalisasi berpindah ke pemanggil sebagai **pemilihan `EventTypeCode`**, bukan sebagai penahanan status | `FIN-DEC-030` | Satu fakta hanya boleh punya satu representasi. Membiarkan `RequiresFinalization` tetap ada sementara tidak lagi berpengaruh akan menjadi properti yang menipu pembaca kode berikutnya |
| `FIN-DES-034` | Kode pembalikan penerimaan diturunkan dari **`FinReceipt.SourceInvoiceStatus` milik baris penerimaan ASLI** (yang ditunjuk `ReversalOfReceiptId`), bukan dari status tagihan saat pembalikan terjadi, dan bukan pula dengan menambah kolom baru | `FIN-DEC-044` | Kolomnya sudah ada dan sudah menyimpan status historis yang tepat. `FinanceReceiptService` juga sudah membaca baris asli untuk membuat pembalikan, sehingga tidak ada query tambahan sama sekali — **nol migration, nol biaya baca** |
| `FIN-DES-035` | Pemicu sinkronisasi empat fakta baru memakai **anti-join ke `FinBillingHandoffIntake`**, bukan ke kotak keluar, dengan penyempitan waktu (`OccurredAt`/`RecognizedAt`/`ReviewedAt`) | `FIN-DES-008`, `FIN-DES-029` | Tabel intake adalah catatan resmi "fakta ini sudah diolah". Memakai kotak keluar sebagai penanda akan mencampur dua urusan: apa yang sudah **diolah** dan apa yang sudah **dikirim** |
| `FIN-DES-036` | `SELISIH-KAS-SHIFT` memakai `BilCashVarianceReview.Id` sebagai `SourceTransactionId`, dan `AccountingDate` diambil dari **tanggal shift** (`BilCashierShift.OpenedAt`), bukan tanggal pengesahan | `FIN-DEC-043`; `FIN-CAP-024` | `BilCashVarianceReview` adalah baris yang benar-benar berarti "selisih disahkan", lengkap dengan `ReviewerId`, `Reason`, dan `Resolution`. Memakai `BilCashierShift.Id` akan gagal membedakan shift yang selisihnya ditinjau lebih dari sekali |

## B.3 Contoh berangka — tiga kejadian dari satu rawat inap

Pasien rawat inap menitipkan deposit, dipakai sebagian, sisanya dikembalikan.

| Tanggal | Fakta di Billing | Kejadian Finance | Nilai | Akibat di buku besar |
|---|---|---|---|---|
| 5 November | `BilDepositMovement` `TOP_UP` | `PENERIMAAN-UANG-MUKA` | Rp 10.000.000 | Debit Kas, Kredit Uang Muka Pasien |
| 12 November | `BilDepositMovement` `ALLOCATION` | `PEMAKAIAN-UANG-MUKA-DEPOSIT` | Rp 7.500.000 | Debit Uang Muka Pasien, Kredit Piutang — **kas tidak bergerak** |
| 13 November | `BilDepositMovement` `RELEASE` | ~~`PENGEMBALIAN-UANG-MUKA`~~ → **`PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`** | Rp 2.500.000 | ~~Debit Uang Muka Pasien, Kredit Kas~~ → **Debit Piutang, kredit Uang Muka Pasien**. **Contoh ini dikoreksi AMENDMENT REVISI 9** (`FIN-DES-064`): mutasi `RELEASE` tidak mengeluarkan kas. Jangan dipakai dalam bentuk lamanya |

Setelah ketiganya, saldo Uang Muka Pasien untuk pasien itu nol: Rp 10.000.000 masuk,
Rp 7.500.000 dipakai, Rp 2.500.000 dikembalikan. **Bila baris kedua dan ketiga memakai satu kode
yang sama** — sebagaimana `FIN-DEC-032` versi sebelum dikoreksi — Accounting tidak punya cara
membedakan mana yang mengurangi piutang dan mana yang mengeluarkan kas, sehingga salah satunya
pasti salah jurnal sementara buku besar tetap seimbang.

## B.4 Contoh berangka — kelebihan bayar

Pasien rawat jalan membayar tunai Rp 500.000 untuk tagihan Rp 450.000.

| Urutan | Fakta | Kejadian Finance | Nilai | Akibat |
|---:|---|---|---|---|
| 1 | Tender berhasil, tagihan sudah `FINAL` | `PENERIMAAN-KASIR` | Rp 500.000 | Debit Kas Rp 500.000 |
| 2 | Alokasi ke tagihan | *(tidak ada kejadian baru)* | Rp 450.000 | — |
| 3 | `BilRefundableCredit` `ALLOCATION_EXCESS` diakui | `PENGAKUAN-KELEBIHAN-BAYAR` | Rp 50.000 | Debit lawan jurnal penerimaan asli, Kredit Uang Muka Pasien — **kas tidak disentuh** |
| 4 | `BilRefundCase` `EXECUTED` | `PENGEMBALIAN-UANG-MUKA` | Rp 50.000 | Debit Uang Muka Pasien, Kredit Kas |

**Kenapa langkah 3 tidak digabung ke langkah 1.** Pada langkah 1 Finance **belum tahu** ada
kelebihan — Billing baru mengakuinya setelah alokasi. Menunggu sampai langkah 4 juga tidak bisa:
bila pengakuan terjadi November dan pengembaliannya Desember, jurnal koreksinya akan menabrak
periode November yang mungkin sudah ditutup Accounting, dan toleransi selisih mereka nol.

## B.5 Status model dan dampak migration

| Model | Status | Yang berubah | Dampak migration |
|---|---|---|---|
| `FinBillingHandoffIntake` | **Diperbarui** | **Tidak ada kolom yang berubah.** Yang berubah hanya himpunan nilai sah `HandoffType`: dari `AR`, `AP`, `COLLECTION`, `ADJUSTMENT` menjadi delapan nilai dengan tambahan `DEPOSIT_MOVEMENT`, `REFUNDABLE_CREDIT`, `REFUND_CASE`, `CASH_VARIANCE_REVIEW` | **Satu migration** — ubah check constraint `CK_FinBillingHandoffIntake_HandoffType` |
| `FinAccountingEventOutbox` | **Sudah ada, tidak disentuh skemanya** | Nol kolom. `EventTypeCode` menerima tujuh nilai baru tanpa check constraint; `Amount` sudah menerima nol/negatif di level database | **Nol migration** |
| `FinReceipt` | **Sudah ada, tidak disentuh** | Nol kolom. `SourceInvoiceStatus` yang sudah ada dipakai untuk memilih kode (`FIN-DES-034`) | **Nol migration** |
| `FinanceAccountingOutboxService` | **Diperbarui** (kode) | `ValidateRequest` dipersempit (`FIN-DES-031`); `AccountingOutboxEventRequest` bertambah `SubledgerBalance` dan kehilangan `RequiresFinalization` (`FIN-DES-032`, `033`); `BuildPayloadJson` menyertakan objek saldo bila ada | — |
| `FinanceReceiptService` | **Diperbarui** (kode) | Pemilihan `EventTypeCode` berdasarkan `SourceInvoiceStatus`; pembalikan memilih kode dari baris asli (`FIN-DES-034`) | — |
| `FinanceBillingIntakeService` | **Diperbarui** (kode) | Empat jalur sinkronisasi baru (`FIN-DES-035`) | — |
| `FinAccountingEventDeliveryStatuses` | **Sudah ada, tidak disentuh** | `HELD_FOR_FINALIZATION` **tetap** sebagai konstanta dan tetap sah pada check constraint, tetapi **tidak lagi dihasilkan kode baru** | **Nol migration** — lihat B.6 |

**Ringkasnya: satu migration untuk seluruh amendment ini.** Sisanya perubahan kode. Ini akibat
langsung dari keputusan memakai tabel dan kolom yang sudah ada (`FIN-DES-029`, `030`, `034`).

## B.6 Rencana migration

| Urutan | Migration | Tanpa downtime | Pengisian data lama | Cara mundur |
|---:|---|:---:|---|---|
| 1 | `AlterFinBillingHandoffIntakeHandoffTypeCheck` — `DROP CONSTRAINT` lalu `ADD CONSTRAINT` dengan delapan nilai | **Ya** | Tidak ada. Baris existing seluruhnya memakai empat nilai lama yang tetap sah | Kembalikan constraint ke empat nilai. **Hanya aman selama belum ada baris memakai nilai baru** — bila sudah ada, baris itu harus dihapus atau dipindah lebih dulu |

**Penanganan baris warisan `HELD_FOR_FINALIZATION`.** Nilai itu **tidak dihapus** dari check
constraint `CK_FinAccountingEventOutbox_DeliveryStatus`, supaya baris yang tersimpan sebelum
`FIN-DEC-030` berlaku tidak menjadi tidak valid. Tetapi baris seperti itu **tidak akan pernah
terkirim**, karena pemicu pelepasannya dicabut bersama `FIN-DES-033`. Karena itu:

1. Sebelum pengiriman diaktifkan (gerbang `G4`), hitung baris berstatus `HELD_FOR_FINALIZATION`.
2. Bila nol — kasus yang paling mungkin, karena worker pengiriman belum pernah hidup dan endpoint
   Accounting belum ada — tidak ada pekerjaan data sama sekali.
3. Bila ada, tiap baris diperiksa: `EventTypeCode`-nya dibetulkan menjadi `PENERIMAAN-UANG-MUKA`
   bila `SourceInvoiceStatus` penerimaannya `OPEN`, lalu statusnya dipindah ke `PENDING`
   (`state-transition-matrix.md` bagian 9, transisi migrasi satu kali).

Langkah 1 adalah **pembacaan database**, dan seperti seluruh dokumen ini ia **tidak** memberi
wewenang menjalankan apa pun terhadap database. Wewenang migration dan eksekusi tetap terpisah.

## B.7 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan |
|---|---|
| Tabel `FinPatientAdvance` / `FinDepositLedger` milik Finance | Deposit pasien dimiliki Billing (`BilDepositAccount`/`BilDepositMovement`, `FIN-CAP-022`). Membuat salinannya di Finance melahirkan dua saldo yang bisa berselisih, dan melanggar aturan bisnis #1 (Finance menyalin, tidak menghitung ulang) |
| Tabel `FinRefundRequest` milik Finance | Kasus pengembalian beserta approval-nya dimiliki Billing (`BilRefundCase`, `FIN-CAP-023`) dan sudah punya siklus `SUBMITTED→APPROVED→EXECUTED` sendiri. Finance hanya menerbitkan kejadian saat `EXECUTED` |
| Tabel intake kedua khusus deposit/refund | Melahirkan dua jalur idempotensi yang bisa saling menyimpang; `FinBillingHandoffIntake` memang dirancang untuk diperluas lewat `HandoffType` (`FIN-DES-029`) |
| Kolom `AccountingEventTypeCode` pada `FinReceipt` | `SourceInvoiceStatus` yang sudah ada cukup untuk menurunkan kodenya (`FIN-DES-034`), sehingga kolom itu hanya akan menduplikasi informasi yang sama dan berisiko menyimpang |
| Check constraint pada `FinAccountingEventOutbox.EventTypeCode` | Katalog kode adalah kesepakatan dua pihak yang masih menunggu ratifikasi Accounting (`FIN-OQ-017`). Mengunci nilainya di database sekarang berarti setiap penyesuaian nama kode menuntut migration |
| Satu kode gabungan untuk pemakaian dan pengembalian uang muka | Lawan jurnalnya berbeda — lihat B.3. Ini keputusan yang **sudah pernah diambil lalu dikoreksi** (`FIN-DEC-032` `superseded`), dan dicatat di sini supaya tidak diusulkan ulang |
| Kejadian untuk `BilRefundCase` bersumber `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` | Lawan jurnalnya belum digali (`FIN-OQ-018`); di luar permintaan gerbang `G6` |


# AMENDMENT REVISI 4 — Purchasing/AP, AR Invoice Agregat, dan Potongan AR

## C.1 Mengapa amendment ini ada

Amendment ini menutup tiga rumpun kapabilitas baru (`FIN-SC-008`, `FIN-SC-009`, `FIN-SC-010`)
yang ditemukan lewat audit `Keuangan.md` — dokumen evidence hasil analisis video sistem rujukan
eksternal, bukan sumber otoritatif, dipakai murni sebagai peta area yang perlu diperiksa.
Ketiga rumpun disetujui lewat `FIN-DEC-045` s.d. `FIN-DEC-055` (`00-interview-decisions.md`),
seluruhnya `approved` 25 September 2026, dan ditelusuri lewat `/trace-existing-capabilities`
menghasilkan `FIN-CAP-026` s.d. `FIN-CAP-036` (`01-existing-capability-map.md` bagian 12).

Berbeda dari REVISI 2 (Payable) dan REVISI 3 (Accounting Integration/Collection) yang masing-
masing memperluas rumpun yang **sudah ada**, amendment ini yang pertama kali membangun rumpun
yang **sama sekali belum ada satu barisnya pun** di backend (Purchasing/AP) — dikonfirmasi nol
lewat pencarian `rg` menyeluruh (`FIN-CAP-028`). Ini juga pertama kalinya Finance Management
menjadi **pemilik proses hulu** (procurement), bukan sekadar konsumen hilir dari modul lain —
konsekuensi eksplisit dari `FIN-DEC-045` yang sudah dicatat sebagai penyimpangan pola oleh owner
sendiri.

Tiga rumpun ini dirancang dalam satu amendment karena diputuskan dalam satu sesi keputusan yang
sama dan saling beririsan: rumpun Purchasing/AP memperbarui `FinSupplierPayable` (sisi Payable
yang sudah ada), rumpun AR Invoice Agregat membangun lapisan baru di atas `FinReceivable` (sisi
Receivable yang sudah ada), dan rumpun Potongan AR memperbarui invariant `FinReceivable` yang
sama. Merancangnya terpisah berisiko melahirkan keputusan yang saling bertentangan pada entity
yang sama.

## C.2 Keputusan arsitektur baru

### Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Data supplier (kode, NPWP, bank, TOP, lead time, PPN, diskon, limit kredit) | Finance Management (`MstSupplier`, `FIN-CAP-027`) | Ya — direferensikan seluruh entity Purchasing/AP baru | Tidak — `MstSupplier` sudah lengkap, tidak ada kolom baru |
| Utang ke supplier (ledger) | Finance Management (`FinSupplierPayable`) | Ya — jadi target penciptaan dari `FinPurchasingInvoice` | Tidak — diperluas (`Diperbarui`), bukan diganti |
| Piutang per invoice pasien/penjamin | Finance Management (`FinReceivable`, `FIN-CAP-031`) | Ya — jadi unit dasar yang dikelompokkan `FinReceivableInvoiceBatch`, dan target pengurangan `FinReceiptDeduction` | Tidak — dipakai apa adanya, nol kolom baru |
| Dokumen tagihan per invoice untuk penjamin perusahaan | Billing (`BillingCompanyGuarantorInvoiceDocumentService`, `FIN-CAP-030`) | Ya — dirujuk sebagai rincian baris dalam `FinReceivableInvoiceBatch` | Tidak — dipakai lewat pemanggilan service yang sudah ada (`Reuse with adapter`), bukan disalin |
| Potongan sisi Payable (pola struktur) | Finance Management (`FinPaymentDeduction`, `FIN-CAP-033`) | Ya — jadi pola struktural untuk `FinReceiptDeduction` (arah aliran dibalik, bukan tabel yang sama) | Tidak — entity baru terpisah, `FinPaymentDeduction` tidak disentuh |
| Ambang dan jenjang approval nominal (pola) | Finance Management (`FinancePaymentService.ResolveApprovalTier`, `FIN-CAP-035`) | Ya — logikanya diekstrak jadi helper bersama, dipakai ulang oleh PO dan Purchasing Invoice | Tidak — diekstrak (`Diperbarui`), logika nominal (Rp 50.000.000) tidak berubah |
| Purchase Order, Tanda Terima Barang, Tukar Faktur, Purchasing Invoice, Retur Pembelian, Deposit Retur | **Baru — Finance Management** | — | Ya — dikonfirmasi nol existing (`FIN-CAP-028`, `FIN-CAP-029`) |
| AR Invoice Agregat (batch tagihan gabungan) | **Baru — Finance Management** | — | Ya — dikonfirmasi nol existing (`FIN-CAP-032`) |
| Potongan sisi penerimaan piutang (PPh 23, biaya admin bank) | **Baru — Finance Management** | — | Ya — dikonfirmasi nol existing (`FIN-CAP-034`) |
| Kejadian akuntansi PPN Masukan Pembelian | Accounting (kode `PPN-MASUKAN-PEMBELIAN`, diusulkan `evidence/06`) | Ya — dipicu dari `FinPurchasingInvoice` disetujui | Tidak — Finance hanya mengirim envelope `ACC-XMOD-0.3` yang sudah ada, tidak membuat tabel Accounting |

### FIN-DES-037 — Rumpun Purchasing/AP: entity inti

Tujuh entity baru dibangun mengikuti alur `PO → Tanda Terima Barang → Tukar Faktur →
Purchasing Invoice`, sebagaimana ditegaskan `FIN-DEC-051`:

- `FinPurchaseOrder` + `FinPurchaseOrderItem` — permintaan pembelian ke supplier, menunggu
  approval bila di atas ambang (`FIN-DES-039`).
- `FinGoodsReceipt` + `FinGoodsReceiptItem` — pencatatan barang fisik diterima terhadap satu PO.
  **DEV_DISCRETION**: dirancang selalu terhadap satu `PurchaseOrderId` (tidak nullable) — jalur
  "tanpa PO" yang disebut `Keuangan.md` hanya berlaku pada Tukar Faktur/Purchasing Invoice
  (`FIN-DEC-051` eksplisit menyebut Tukar Faktur boleh tanpa PO), bukan pada penerimaan barang,
  karena menerima barang tanpa order yang mendahuluinya bukan pola yang diminta owner. Keputusan
  ini didelegasikan ke pelaksana desain karena tidak ada keputusan eksplisit soal GR tanpa PO
  pada decision log manapun; bila keliru, dapat diamandemen terpisah tanpa mengubah entity lain.
- `FinInvoiceExchange` ("Tukar Faktur") — checkpoint serah terima dokumen dari supplier,
  mencatat tanggal terima dan estimasi jatuh tempo dari TOP supplier (`MstSupplier.PaymentTermDays`,
  sudah ada — `FIN-CAP-027`). `PurchaseOrderId` dan `GoodsReceiptId` nullable sesuai `FIN-DEC-051`.
- `FinPurchasingInvoice` + `FinPurchasingInvoiceItem` — nilai final pembelian (PPN, diskon,
  potongan, DP/termin). Tepat satu `FinInvoiceExchange` menghasilkan tepat satu
  `FinPurchasingInvoice` (`FIN-DEC-051`, unique constraint pada `InvoiceExchangeId`).

### FIN-DES-038 — Retur Pembelian dan Deposit Retur

`FinSupplierReturn` + `FinSupplierReturnItem` mencatat pengembalian barang ke supplier.
`FinSupplierReturnDeposit` adalah entity kredit terpisah yang dapat dipakai lintas invoice/
pembelian berikutnya (`FIN-DEC-047`), secara struktural meniru pola `BilRefundableCredit`
(Billing) namun **bukan tabel yang sama** — arah aliran uang berlawanan (Billing: kredit ke
pasien; Finance: kredit dari supplier ke RS). `FinSupplierReturnDepositUsage` mencatat setiap
pemakaian deposit terhadap `FinPurchasingInvoice`/`FinSupplierPayable` tertentu, menjaga
`FinSupplierReturnDeposit.AvailableAmount` tetap konsisten (pola yang sama dengan bagaimana
`FinPaymentDeduction` diaudit — satu baris pemakaian, bukan pengurangan langsung tanpa jejak).

### FIN-DES-039 — Approval dua jenjang untuk PO dan Purchasing Invoice

`FIN-DEC-050` meminta jenjang approval bertingkat berdasarkan nominal sejak awal desain;
`FIN-DEC-052` menutup ambangnya di **Rp 50.000.000**, angka yang persis sama dengan placeholder
yang sudah ditemukan di `FinancePaymentService.ResolveApprovalTier` (`FIN-CAP-035`).

Alih-alih menulis ulang logika ambang tiga kali (Payment, PO, Purchasing Invoice), logika
`ResolveApprovalTier(decimal nominal)` dan `ApprovalTiers.Tier1`/`Tier2` **diekstrak** dari
`FinancePaymentService` menjadi helper bersama `FinanceApprovalTierResolver` (baru, di folder
`Payable/Services` karena dipakai lintas Payable — lihat C.7). `FinancePaymentService` diperbarui
untuk memanggil helper ini alih-alih menyimpan salinan logikanya sendiri, supaya tidak ada tiga
salinan ambang yang bisa menyimpang.

> **KOREKSI 25 September 2026 (ditemukan saat `/plan-module-delivery` membaca source).** Versi
> awal paragraf ini menyatakan "logika nominal tidak berubah, murni ekstraksi". **Itu keliru
> tepat pada satu nilai.** Kode yang berjalan (`FinancePaymentService.cs` baris 654-658) memakai
> `<= 50_000_000m → TIER_1`, sedangkan `FIN-DEC-052` yang sudah `approved` menetapkan
> `< Rp 50.000.000` → Supervisor Finance dan **`>= Rp 50.000.000` → Manajer Finance**.
>
> | Nominal | Kode hari ini | `FIN-DEC-052` |
> |---|---|---|
> | Rp 49.999.999 | `TIER_1` | `TIER_1` |
> | **Rp 50.000.000 tepat** | **`TIER_1`** | **`TIER_2`** |
> | Rp 50.000.001 | `TIER_2` | `TIER_2` |
>
> Resolver bersama **MUST** mengikuti `FIN-DEC-052` (`>= 50.000.000 → TIER_2`). Akibatnya ekstraksi
> ini **mengubah perilaku pembayaran yang sudah berjalan** untuk satu nilai batas itu:
> pembayaran tepat Rp 50.000.000 yang hari ini cukup disetujui Supervisor akan menuntut Manajer.
> Pembayaran yang sudah tersimpan tidak dihitung ulang — `ApprovalTier` dibekukan saat diajukan
> (`FIN-DEC-052`: jejak audit mencatat jenjang yang berlaku saat approval).

Komentar kode yang menyebut ambang ini "provisional"/"belum diratifikasi" (`FinPayment.cs` baris
18, `FinancePaymentsController.cs` baris 24-28, `FinancePaymentService.cs` baris 646-651)
diperbarui karena `FIN-DEC-052` sudah meratifikasi nilainya secara eksplisit.

`FinPurchaseOrder` dan `FinPurchasingInvoice` masing-masing mendapat kolom `ApprovalTier`,
`RequestedByUserId`, `RequestedAt`, `ApprovedByUserId`, `ApprovedAt`, mengikuti pola persis yang
sudah ada pada `FinPayment`. Checkpoint ini **berbeda** dari checkpoint approval pembayaran
(`FIN-DEC-022`) — PO/Purchasing Invoice disetujui sebelum utang tercatat; pembayaran disetujui
sebelum kas keluar. Keduanya kini memakai ambang yang sama (`FIN-DEC-052`) tapi tetap dua
checkpoint independen dengan actor dan record persetujuan masing-masing.

### FIN-DES-040 — Perluasan FinSupplierPayable

`FinSupplierPayable` (`Diperbarui`) mendapat kolom `SourcePurchasingInvoiceId` (nullable, FK ke
`FinPurchasingInvoice`). **Jalur input manual yang sudah ada tetap dipertahankan** — amendment
ini tidak menghapus kapasitas mencatat utang supplier secara manual, karena beberapa supplier
lama mungkin belum onboarding ke alur PO penuh dan tidak ada keputusan eksplisit untuk
mendeprekasinya. `SourcePurchasingInvoiceId` bernilai `NULL` untuk baris yang dibuat manual
(perilaku lama, tidak berubah) dan terisi otomatis untuk baris yang dibuat sistem saat
`FinPurchasingInvoice` berstatus `Approved` (`FIN-DEC-045`).

### FIN-DES-041 — AR Invoice Agregat

`FinReceivableInvoiceBatch` (baru) adalah aggregate root yang mengelompokkan baris `FinReceivable`
yang berbagi `DebtorType="PAYER"` dan `DebtorReferenceId` yang sama (kunci pengelompokan yang
sudah tersedia di `FinReceivable`, nol perubahan skema dibutuhkan — `FIN-CAP-031`) dalam satu
periode penagihan. Batch ini menjadi **dokumen resmi yang dikirim ke penjamin** (`FIN-DEC-048`),
menggantikan `BilInvoice` individual sebagai dokumen yang dikirim — namun `BilInvoice` dan
`FinReceivable` **tetap ada dan tidak diubah perannya** sebagai satuan internal; batch adalah
lapisan baru di atasnya, bukan pengganti. `FinReceivableInvoiceBatchItem` (baru) adalah tabel
penghubung `BatchId` ↔ `ReceivableId`; satu `FinReceivable` hanya boleh tergabung dalam satu
batch aktif pada satu waktu (unique constraint pada `ReceivableId` untuk baris yang batch-nya
belum `Cancelled`).

Saat batch diterbitkan (`Issued`), setiap baris `FinReceivable` anggotanya dapat merujuk balik
ke dokumen per-invoice yang sudah ada via `BillingCompanyGuarantorInvoiceDocumentService`
(`FIN-CAP-030`, `Reuse with adapter`) sebagai rincian baris pada dokumen batch gabungan —
service tersebut **dipanggil**, bukan disalin ulang logikanya.

### FIN-DES-042 — Potongan sisi penerimaan piutang

`FinReceiptDeduction` (baru) meniru struktur `FinPaymentDeduction` (`DeductionType`, `Amount`,
`Reason`, `ReferenceNumber`) namun melekat pada `FinReceipt`/alokasinya, bukan `FinPayment`, dan
`DeductionType` memakai daftar nilai berbeda: `PPH23`, `BANK_ADMIN_FEE`, `OTHER` (bukan daftar
`FinPaymentDeduction` yang memuat `PPH21`/`KASBON`/dst — konteksnya berbeda, sisi penerimaan
bukan sisi pembayaran ke pihak ketiga).

Per `FIN-DEC-055`, potongan ini **mengurangi `FinReceivable.OutstandingAmount`** — berfungsi
sebagai "pembayaran non-tunai", kebalikan tepat dari `FIN-DES-028` (potongan sisi Payable TIDAK
mengurangi `FinSupplierPayable` yang dibayarkan, karena di sana potongan adalah pengurang nilai
yang dibayar tunai, bukan pelunasan utang). Baris `FinReceiptDeduction` diperlakukan sama seperti
baris alokasi pembayaran biasa untuk keperluan invariant `FinReceivable`
(`OriginalAmount = OutstandingAmount + AllocatedAmount + AdjustedAmount + WrittenOffAmount`,
`FIN-CAP-031`) — nilainya masuk ke `AllocatedAmount`, bukan kategori baru, supaya invariant yang
sudah ada tidak perlu diubah bentuknya.

### FIN-DES-043 — PPN Masukan Pembelian

`FinPurchasingInvoice` menyimpan `PPNAmount` (nilai Pajak Masukan). Saat status berubah menjadi
`Approved`, sistem **menyiapkan** kejadian akuntansi kode `PPN-MASUKAN-PEMBELIAN` (diusulkan
lewat `evidence/06`, mengikuti kontrak amplop 12 field `ACC-XMOD-0.3` yang sudah diratifikasi
Accounting) ke `FinAccountingEventOutbox` yang sudah ada — **bukan mekanisme baru**, memakai
pola outbox transaksional yang sama dengan seluruh kejadian Finance lain.

**Gerbang keras**: sesuai `FIN-DEC-046`, worker pengiriman kejadian ini **tidak boleh diaktifkan**
sampai Accounting meratifikasi kode `PPN-MASUKAN-PEMBELIAN` (`FIN-OQ-020`, sisi Finance sudah
ditutup lewat `evidence/06`, ratifikasi masih ditunggu). Baris outbox tetap dibuat dan disimpan
berstatus `PENDING` sejak awal (tidak diblokir di level penulisan data), tapi worker pengiriman
untuk `EventTypeCode = PPN-MASUKAN-PEMBELIAN` secara eksplisit di-*feature-gate* menunggu
ratifikasi — pola yang sama persis dengan bagaimana kode lain di blueprint ini pernah menunggu
ratifikasi sebelum dikirim (`FIN-DES-029` dst).

Nilai pokok barang/jasa (bukan PPN-nya) dicatat lewat kejadian pengakuan utang supplier — kode
kejadian ini **belum diusulkan** pada amendment ini; menyusul sebagai keputusan operasional
terpisah sebelum `/plan-module-delivery` mengunci Purchasing/AP untuk implementasi
(dicatat sebagai open item baru di bagian C.11).

### FIN-DES-044 — Endpoint laporan (tanpa tabel baru)

Delapan kapabilitas pelaporan dari `Keuangan.md` (Aging AP, Rekap Purchasing AP, Laporan Tukar
Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan) dirancang sebagai **query service read-only**
di atas entity `FIN-DES-037`..`042` — tidak melahirkan tabel baru. Aging AP dan Laporan Jatuh
Tempo dihitung dari `FinSupplierPayable`/`FinPurchasingInvoice` beserta `EstimatedDueDate` pada
`FinInvoiceExchange`; Rekap Purchasing AP adalah agregasi periodik; Rekonsiliasi Tagihan
membandingkan `FinInvoiceExchange` terhadap `FinPurchasingInvoice` untuk menemukan Tukar Faktur
yang belum menghasilkan invoice. Ini konsisten dengan pola laporan Finance yang sudah ada
(tidak ada laporan Finance manapun yang punya tabel persisten tersendiri).

## C.3 Class diagram — rumpun Purchasing/AP

```mermaid
classDiagram
    class MstSupplier {
        +Guid Id
        +string Code
        +string Name
        +int PaymentTermDays
        +int LeadTimeDays
        +decimal TaxPercent
        +bool IsTaxable
        +decimal CreditLimitAmount
    }
    class FinPurchaseOrder {
        +Guid Id
        +string PONumber
        +Guid SupplierId
        +string Status
        +decimal TotalAmount
        +string ApprovalTier
        +Guid RequestedByUserId
        +DateTime RequestedAt
        +Guid? ApprovedByUserId
        +DateTime? ApprovedAt
        +Guid RowVersion
    }
    class FinPurchaseOrderItem {
        +Guid Id
        +Guid PurchaseOrderId
        +string ProductCategory
        +string ProductName
        +string Unit
        +decimal Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }
    class FinGoodsReceipt {
        +Guid Id
        +string GRNumber
        +Guid PurchaseOrderId
        +DateTime ReceivedDate
        +string Status
        +Guid RowVersion
    }
    class FinGoodsReceiptItem {
        +Guid Id
        +Guid GoodsReceiptId
        +Guid PurchaseOrderItemId
        +decimal ReceivedQuantity
        +string Notes
    }
    class FinInvoiceExchange {
        +Guid Id
        +string ExchangeNumber
        +Guid SupplierId
        +Guid? PurchaseOrderId
        +Guid? GoodsReceiptId
        +string SupplierInvoiceNumber
        +DateTime SupplierInvoiceDate
        +DateTime ReceivedDate
        +DateTime EstimatedDueDate
        +string Status
        +Guid RowVersion
    }
    class FinPurchasingInvoice {
        +Guid Id
        +string InvoiceNumber
        +Guid InvoiceExchangeId
        +Guid SupplierId
        +decimal SubtotalAmount
        +decimal DiscountAmount
        +decimal PPNAmount
        +decimal DownPaymentAmount
        +decimal OtherDeductionAmount
        +decimal TotalAmount
        +string Status
        +string ApprovalTier
        +Guid RequestedByUserId
        +DateTime RequestedAt
        +Guid? ApprovedByUserId
        +DateTime? ApprovedAt
        +Guid RowVersion
    }
    class FinPurchasingInvoiceItem {
        +Guid Id
        +Guid PurchasingInvoiceId
        +string ProductName
        +decimal Quantity
        +decimal UnitPrice
        +decimal LineTotal
    }
    class FinSupplierPayable {
        +Guid Id
        +Guid SupplierId
        +Guid? SourcePurchasingInvoiceId
        +decimal OutstandingAmount
    }
    class FinSupplierReturn {
        +Guid Id
        +string ReturnNumber
        +Guid PurchasingInvoiceId
        +string Reason
        +decimal TotalAmount
        +string Status
    }
    class FinSupplierReturnItem {
        +Guid Id
        +Guid SupplierReturnId
        +decimal Quantity
        +decimal LineTotal
    }
    class FinSupplierReturnDeposit {
        +Guid Id
        +Guid SupplierId
        +Guid SourceReturnId
        +decimal OriginalAmount
        +decimal AvailableAmount
        +string Status
    }
    class FinSupplierReturnDepositUsage {
        +Guid Id
        +Guid SupplierReturnDepositId
        +Guid PurchasingInvoiceId
        +decimal UsedAmount
    }
    class FinanceApprovalTierResolver {
        +ResolveApprovalTier(decimal nominal) string
    }

    FinPurchaseOrder "1" --> "*" FinPurchaseOrderItem
    FinPurchaseOrder "1" --> "0..*" FinGoodsReceipt
    FinGoodsReceipt "1" --> "*" FinGoodsReceiptItem
    FinGoodsReceiptItem --> FinPurchaseOrderItem
    FinPurchaseOrder "0..1" --> "0..*" FinInvoiceExchange
    FinGoodsReceipt "0..1" --> "0..*" FinInvoiceExchange
    FinInvoiceExchange "1" --> "1" FinPurchasingInvoice
    FinPurchasingInvoice "1" --> "*" FinPurchasingInvoiceItem
    FinPurchasingInvoice "1" --> "0..1" FinSupplierPayable
    FinPurchasingInvoice "1" --> "0..*" FinSupplierReturn
    FinSupplierReturn "1" --> "*" FinSupplierReturnItem
    FinSupplierReturn "1" --> "0..1" FinSupplierReturnDeposit
    FinSupplierReturnDeposit "1" --> "*" FinSupplierReturnDepositUsage
    FinSupplierReturnDepositUsage --> FinPurchasingInvoice
    FinPurchaseOrder --> MstSupplier
    FinInvoiceExchange --> MstSupplier
    FinPurchasingInvoice --> MstSupplier
    FinPurchaseOrder ..> FinanceApprovalTierResolver
    FinPurchasingInvoice ..> FinanceApprovalTierResolver
```

## C.4 Class diagram — rumpun AR Invoice Agregat

```mermaid
classDiagram
    class FinReceivable {
        +Guid Id
        +string DebtorType
        +Guid DebtorReferenceId
        +decimal OriginalAmount
        +decimal OutstandingAmount
        +decimal AllocatedAmount
    }
    class FinReceivableInvoiceBatch {
        +Guid Id
        +string BatchNumber
        +string DebtorType
        +Guid DebtorReferenceId
        +DateTime PeriodStart
        +DateTime PeriodEnd
        +decimal TotalAmount
        +string Status
        +DateTime? IssuedAt
        +Guid RowVersion
    }
    class FinReceivableInvoiceBatchItem {
        +Guid Id
        +Guid BatchId
        +Guid ReceivableId
    }
    class BillingCompanyGuarantorInvoiceDocumentService {
        +GetDocument(Guid invoiceId) CompanyGuarantorInvoiceDocumentResponse
    }

    FinReceivableInvoiceBatch "1" --> "*" FinReceivableInvoiceBatchItem
    FinReceivableInvoiceBatchItem "1" --> "1" FinReceivable
    FinReceivableInvoiceBatch ..> BillingCompanyGuarantorInvoiceDocumentService : rincian per baris
```

## C.5 Class diagram — rumpun Potongan AR

```mermaid
classDiagram
    class FinReceivable {
        +Guid Id
        +decimal OutstandingAmount
        +decimal AllocatedAmount
    }
    class FinReceipt {
        +Guid Id
        +decimal Amount
    }
    class FinReceiptDeduction {
        +Guid Id
        +Guid ReceiptId
        +string DeductionType
        +decimal Amount
        +string Reason
        +string ReferenceNumber
    }

    FinReceipt "1" --> "*" FinReceiptDeduction
    FinReceiptDeduction ..> FinReceivable : mengurangi OutstandingAmount
```

## C.6 Penjelasan class

> **KOREKSI 25 September 2026 (ditemukan saat `/plan-module-delivery` membaca source).** Versi
> awal tabel ini dan pohon C.7 memuat tiga kekeliruan terhadap pola yang **sudah berjalan** di
> repository: (1) service dan controller memakai prefix `Fin…` padahal seluruh service/controller
> Finance memakai `Finance…` (`FinancePaymentService`, `FinanceReceiptsController`); (2) EF
> configuration ditaruh di `Areas/…/Configurations/` padahal seluruhnya ada di
> `Repositories/Configurations/Corporate/FinanceManagement/<Submodul>/` (DoD backend #10);
> (3) `FinReceipt`, `FinanceReceiptService`, dan `FinanceReceiptsController` berada di submodul
> **`Collection`**, bukan `Receivable` — sehingga `FinReceiptDeduction` ikut ke `Collection`.
> Nama **entity** (`Fin…`) dan nama tabel **tidak berubah**; yang dikoreksi hanya nama
> service/controller dan lokasi berkas. Tabel di bawah adalah versi yang berlaku.

| Class | Status | Lokasi file |
|---|---|---|
| `FinPurchaseOrder`, `FinPurchaseOrderItem` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| `FinGoodsReceipt`, `FinGoodsReceiptItem` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| `FinInvoiceExchange` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| `FinPurchasingInvoice`, `FinPurchasingInvoiceItem` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| `FinSupplierReturn`, `FinSupplierReturnItem` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| `FinSupplierReturnDeposit`, `FinSupplierReturnDepositUsage` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Models/` |
| Sebelas configuration entity Purchasing | Baru | `Repositories/Configurations/Corporate/FinanceManagement/Purchasing/Fin…Configuration.cs` |
| `FinSupplierPayable` | Diperbarui — kolom `SourcePurchasingInvoiceId` (nullable, FK `SetNull`) | `Areas/Corporate/FinanceManagement/Payable/Models/FinSupplierPayable.cs`; configuration `Repositories/Configurations/Corporate/FinanceManagement/Payable/FinSupplierPayableConfiguration.cs` |
| `FinanceApprovalTierResolver` (+ `ApprovalTiers` dipindah ke sini) | Baru — ekstraksi `FinancePaymentService.ResolveApprovalTier`, batas `>= 50.000.000 → TIER_2` (lihat koreksi `FIN-DES-039`) | `Areas/Corporate/FinanceManagement/Payable/Services/FinanceApprovalTierResolver.cs` |
| `FinancePaymentService` | Diperbarui — memanggil resolver; komentar "provisional" dicabut | `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` |
| `FinancePurchaseOrderService` | Baru — buat/ubah/ajukan/setujui/tolak/batal PO | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinanceGoodsReceiptService` | Baru — catat/batalkan penerimaan barang, perbarui status PO | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinanceInvoiceExchangeService` | Baru — catat/batalkan Tukar Faktur, hitung `EstimatedDueDate` | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinancePurchasingInvoiceService` | Baru — siklus Purchasing Invoice; saat `APPROVED` membuat `FinSupplierPayable` dan menulis outbox `PPN-MASUKAN-PEMBELIAN` dalam satu transaksi | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinanceSupplierReturnService` | Baru — retur, terbitkan dan pakai Deposit Retur | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinancePurchasingReportService` | Baru — lima laporan read-only | `Areas/Corporate/FinanceManagement/Purchasing/Services/` |
| `FinancePurchaseOrdersController`, `FinanceGoodsReceiptsController`, `FinanceInvoiceExchangesController`, `FinancePurchasingInvoicesController`, `FinanceSupplierReturnsController`, `FinancePurchasingReportsController` | Baru | `Areas/Corporate/FinanceManagement/Purchasing/Controllers/` |
| `FinReceivableInvoiceBatch`, `FinReceivableInvoiceBatchItem` | Baru | `Areas/Corporate/FinanceManagement/Receivable/Models/`; configuration di `Repositories/Configurations/Corporate/FinanceManagement/Receivable/` |
| `FinanceReceivableInvoiceBatchService` | Baru — kelompokkan `FinReceivable`, terbitkan batch, rujuk dokumen per-invoice Billing. **MUST NOT** menulis `FinReceivable.OutstandingAmount` (`FinanceReceivableService` tetap satu-satunya penulis, DoD backend #13) | `Areas/Corporate/FinanceManagement/Receivable/Services/` |
| `FinanceReceivableInvoiceBatchesController` | Baru | `Areas/Corporate/FinanceManagement/Receivable/Controllers/` |
| `FinReceiptDeduction` | Baru | `Areas/Corporate/FinanceManagement/Collection/Models/`; configuration di `Repositories/Configurations/Corporate/FinanceManagement/Collection/` |
| `FinanceReceiptService` | Diperbarui — catat potongan; efeknya ke piutang **disalurkan lewat** `FinanceReceivableService.ApplyAllocationAsync` yang sudah ada, bukan ditulis langsung | `Areas/Corporate/FinanceManagement/Collection/Services/FinanceReceiptService.cs` |
| `FinanceReceiptsController` | Diperbarui — `GET`/`POST /receipts/{id}/deductions` | `Areas/Corporate/FinanceManagement/Collection/Controllers/FinanceReceiptsController.cs` |
| `BillingManagementServiceCollectionExtensions` | Diperbarui — registrasi DI tujuh service baru + resolver | `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` |
| `ApplicationDbContext` | Diperbarui — empat belas `DbSet` baru | `Repositories/ApplicationDbContext.cs` |
| `BillingCompanyGuarantorInvoiceDocumentService` | Sudah ada — dipanggil, tidak diubah | `Areas/HealthServices/BillingManagement/Billing/Services/BillingCompanyGuarantorInvoiceDocumentService.cs` |
| `MstSupplier` | Sudah ada — tidak diubah | `Areas/Administrator/MasterData/Models/MstSupplier.cs` |

**Utang teknis yang diikuti, bukan ditiru diam-diam.** Seluruh service Finance hari ini
didaftarkan DI di `BillingManagementServiceCollectionExtensions.cs` (milik Billing) — preseden
`BE-FIN-017`/`019`/`020`. Revisi ini **mengikuti** preseden itu agar tidak membuat dua titik
registrasi, dan **mencatatnya** sebagai utang teknis. Memindahkannya ke berkas registrasi milik
Finance adalah pekerjaan terpisah yang tidak dicakup revisi ini.

## C.7 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/
├── Purchasing/                                   (Baru — submodul ketujuh, WAJIB didaftarkan
│   │                                              di registry sebelum model pertama)
│   ├── Models/          11 entity                 (Baru)
│   ├── Dtos/            per entity: Create/Update/Response/PagedQuery + Approve/Reject/Cancel
│   ├── Services/        FinancePurchaseOrderService, FinanceGoodsReceiptService,
│   │                    FinanceInvoiceExchangeService, FinancePurchasingInvoiceService,
│   │                    FinanceSupplierReturnService, FinancePurchasingReportService   (Baru)
│   └── Controllers/     enam Finance…Controller   (Baru)
├── Payable/
│   ├── Models/FinSupplierPayable.cs                    (Diperbarui)
│   └── Services/FinanceApprovalTierResolver.cs         (Baru)
│              FinancePaymentService.cs                 (Diperbarui)
├── Receivable/
│   ├── Models/FinReceivableInvoiceBatch.cs, …Item.cs   (Baru)
│   ├── Dtos/                                           (Baru)
│   ├── Services/FinanceReceivableInvoiceBatchService.cs        (Baru)
│   └── Controllers/FinanceReceivableInvoiceBatchesController.cs (Baru)
└── Collection/
    ├── Models/FinReceiptDeduction.cs                   (Baru)
    ├── Services/FinanceReceiptService.cs               (Diperbarui)
    └── Controllers/FinanceReceiptsController.cs        (Diperbarui)

Repositories/Configurations/Corporate/FinanceManagement/
├── Purchasing/       11 configuration              (Baru)
├── Payable/FinSupplierPayableConfiguration.cs      (Diperbarui)
├── Receivable/       2 configuration               (Baru)
└── Collection/FinReceiptDeductionConfiguration.cs  (Baru)
```

**Satu prasyarat struktur baru:** folder `Purchasing/` belum terdaftar di
`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`. Enam submodul yang ada didaftarkan
eksplisit lewat `BE-FIN-001` (`FIN-DES-002`); `Purchasing` MUST mengikuti prosedur yang sama —
baris `Corporate / Finance | FinanceManagement / Purchasing / Pembelian | … | Fin | ACTIVE` —
sebelum file model pertama ditulis (`QBE-MOD-003`). Prefix tetap `Fin`, tidak ada prefix baru.

## C.8 Status model dan dampak migration

| Entity | Status | Kolom yang berubah |
|---|---|---|
| `FinPurchaseOrder` | Baru | Seluruh kolom baru (lihat C.3) |
| `FinPurchaseOrderItem` | Baru | Seluruh kolom baru |
| `FinGoodsReceipt` | Baru | Seluruh kolom baru |
| `FinGoodsReceiptItem` | Baru | Seluruh kolom baru |
| `FinInvoiceExchange` | Baru | Seluruh kolom baru |
| `FinPurchasingInvoice` | Baru | Seluruh kolom baru |
| `FinPurchasingInvoiceItem` | Baru | Seluruh kolom baru |
| `FinSupplierReturn` | Baru | Seluruh kolom baru |
| `FinSupplierReturnItem` | Baru | Seluruh kolom baru |
| `FinSupplierReturnDeposit` | Baru | Seluruh kolom baru |
| `FinSupplierReturnDepositUsage` | Baru | Seluruh kolom baru |
| `FinReceivableInvoiceBatch` | Baru | Seluruh kolom baru |
| `FinReceivableInvoiceBatchItem` | Baru | Seluruh kolom baru |
| `FinReceiptDeduction` | Baru | Seluruh kolom baru |
| `FinSupplierPayable` | Diperbarui | Tambah `SourcePurchasingInvoiceId Guid?` (FK ke `FinPurchasingInvoice`, `ON DELETE SET NULL`, nullable — baris lama tetap `NULL`) |
| `FinPayment` | Diperbarui (non-skema) | Tidak ada kolom baru — hanya komentar kode yang diperbarui (C.2, `FIN-DES-039`) |

Status model tiap entity transaksional baru mengikuti pola `Draft/PendingApproval/Approved/
Rejected/Cancelled` yang sudah dipakai `FinPayment` (kecuali `FinGoodsReceipt`/`FinInvoiceExchange`
yang lebih sederhana: `Received/Cancelled` dan `Received/LinkedToInvoice/Cancelled`), dijabarkan
penuh di `contracts/state-transition-matrix.md`.

## C.9 Rencana migration

1. Migration tunggal `AddPurchasingApRumpun` mencakup 11 tabel baru rumpun Purchasing/AP —
   seluruhnya `CREATE TABLE`, tidak mengganggu tabel yang sudah ada, dapat dijalankan tanpa
   mematikan layanan.
2. Migration kedua `AddArInvoiceBatchAndReceiptDeduction` mencakup `FinReceivableInvoiceBatch`,
   `FinReceivableInvoiceBatchItem`, `FinReceiptDeduction` — juga murni `CREATE TABLE`.
3. Migration ketiga `AddSourcePurchasingInvoiceIdToSupplierPayable` menambah satu kolom nullable
   ke `FinSupplierPayable` — aman dijalankan tanpa downtime, tidak butuh pengisian data lama
   (baris lama valid dengan `NULL`).
4. Ketiganya dipisah (bukan satu migration raksasa) supaya urutan dependency FK jelas dan mudah
   di-rollback satu-satu bila salah satu gagal — migration 2 dan 3 tidak bergantung pada isi data
   migration 1, hanya pada skema-nya.
5. Tidak ada langkah pengisian data lama (backfill) yang dibutuhkan — seluruh tabel baru kosong
   di awal, dan kolom baru pada `FinSupplierPayable` valid `NULL` untuk baris lama.
6. Langkah mundur bila gagal: `DROP TABLE` sesuai urutan FK terbalik untuk migration 1 dan 2;
   `DROP COLUMN SourcePurchasingInvoiceId` untuk migration 3. Seperti seluruh dokumen ini, bagian
   ini **hanya rencana** — wewenang membuat dan menjalankan migration tetap terpisah dan
   membutuhkan otorisasi eksplisit sendiri.

## C.10 Rencana data master awal

`MstSupplier` sudah punya data (tidak kosong) — tidak ada kebutuhan seed baru untuk rumpun ini.
Katalog `ApprovalTiers.Tier1`/`Tier2` sudah berupa konstanta kode (bukan tabel), dipakai ulang
apa adanya. Tidak ada tabel master baru yang lahir dari amendment ini — seluruh entity baru
bersifat transaksional (PO, Tukar Faktur, Purchasing Invoice, dst.), bukan master data, sehingga
bagian ini tidak berlaku secara substansial (mengikuti aturan skill: file/bagian tetap ditulis
dengan satu baris alasan, bukan dikosongkan).

## C.11 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan |
|---|---|
| `MstProduct`/`MstItem` sebagai katalog produk pembelian | Tidak ada permintaan eksplisit untuk katalog produk terstruktur; `Keuangan.md` menyebut "Kategori Produk, Nama Produk, Satuan" sebagai field deskriptif, bukan referensi ke master. `FinPurchaseOrderItem`/`FinPurchasingInvoiceItem` memakai kolom teks bebas. Bila ke depan dibutuhkan katalog terstruktur, ini keputusan terpisah yang butuh scope baru |
| `FinGoodsReceipt` tanpa `PurchaseOrderId` (nullable) | Tidak ada keputusan eksplisit yang meminta penerimaan barang tanpa PO mendahului; berbeda dari Tukar Faktur yang eksplisit diizinkan tanpa PO (`FIN-DEC-051`). Menjaga `PurchaseOrderId` wajib mencegah kapabilitas yang tidak diminta ikut terbangun diam-diam |
| Menghapus jalur input manual `FinSupplierPayable` | Tidak ada keputusan yang meminta deprekasi; beberapa supplier mungkin belum onboarding ke alur PO. Menghapusnya adalah keputusan produk terpisah di luar scope amendment ini |
| Kode kejadian akuntansi baru untuk pengakuan utang supplier (nilai pokok, bukan PPN) | Belum diusulkan ke Accounting — `evidence/06` hanya mengusulkan kode PPN Masukan. Mengusulkan keduanya sekaligus tanpa keputusan terpisah berisiko keliru menggabungkan dua kejadian yang lawan jurnalnya berbeda (lihat `evidence/06` bagian 2) |
| Tabel Accounting/COA untuk PPN Masukan di sisi Finance | Akun dan waktu pengakuan adalah wewenang Accounting (`evidence/06` bagian 3), bukan sesuatu yang diusulkan/dibangun Finance |
| Satu tabel gabungan untuk `FinPaymentDeduction` dan `FinReceiptDeduction` | Arah aliran dan invariant-nya berlawanan (`FIN-DEC-049`, `FIN-DEC-055`) — menggabungkannya memaksa satu tabel menampung dua semantik berbeda, meniru kesalahan yang sudah pernah dikoreksi pada `FIN-DEC-032` (kode gabungan uang muka) |
| `FinReceivableInvoiceBatch` menggantikan `FinReceivable`/`BilInvoice` sebagai unit internal | `FIN-DEC-048` eksplisit menyatakan batch adalah lapisan baru DI ATAS unit yang sudah ada, bukan pengganti — mengubah `FinReceivable` jadi unit sekunder akan memaksa migrasi ulang seluruh rumpun AR yang sudah berjalan (`FIN-DES-010`..`013`) tanpa keputusan yang memintanya |
| Endpoint kirim otomatis kejadian `PPN-MASUKAN-PEMBELIAN` tanpa feature gate | `FIN-DEC-046` menetapkan ratifikasi Accounting sebagai syarat keras sebelum rumpun ini masuk `/plan-module-delivery` — mengaktifkan pengiriman tanpa gate melanggar keputusan itu langsung |


# AMENDMENT REVISI 5 — Sumber Dana Deposit Retur dan Jalur Potongan AR

## D.1 Mengapa amendment ini ada

Amendment ini menggambar skema yang dituntut empat keputusan yang sudah `approved`:
`FIN-DEC-057` (Deposit Retur dipakai di dalam `FinPayment`), `FIN-DEC-058` (kode kejadian
potongan AR), `FIN-DEC-061` (kode kejadian retur dan pemakaian deposit), dan `FIN-DEC-062`
(kode pembalikan potongan AR). Keputusan bisnisnya sudah turun; yang belum ada adalah
bentuk tabel dan urutan transaksi yang mewujudkannya.

Pembacaan source pada `96bf9746` menemukan **dua kekurangan** pada rancangan REVISI 4 yang
ikut diperbaiki di sini, karena keduanya membuat `BE-FIN-036` dan `BE-FIN-040` tidak dapat
dibangun apa adanya:

| # | Kekurangan pada REVISI 4 | Akibat bila dibangun apa adanya |
|---|---|---|
| 1 | `FinSupplierReturnDepositUsage.PurchasingInvoiceId` menunjuk invoice, bukan pembayaran | Pemakaian deposit tidak punya tempat di siklus `FinPayment`, padahal `FIN-DEC-057` menaruhnya di sana. Invoice `APPROVED` juga sudah beku (`FIN-STATE-1.2` B.4) |
| 2 | `FinReceiptDeduction` hanya punya `ReceiptId` | Satu penerimaan dapat dialokasikan ke banyak piutang — tidak ada cara tahu piutang **mana** yang dikurangi PPh 23-nya |

Keduanya menyentuh tabel yang **belum dibangun** (`BE-FIN-030`, `BE-FIN-038` belum
dikerjakan), sehingga koreksinya tidak menuntut pembetulan data. Satu-satunya tabel **yang
sudah berjalan** yang berubah adalah `FinPayment` (satu kolom baru, satu check constraint
diganti) — lihat D.6.

## D.2 Keputusan arsitektur baru

### FIN-DES-045 — Deposit Retur sebagai baris sumber dana di tingkat pembayaran

`FIN-DEC-057` menyebut deposit dipakai sebagai "baris alokasi non-tunai di dalam `FinPayment`".
Desain ini mewujudkannya sebagai **baris sumber dana di tingkat pembayaran**, bukan penanda
pada tiap `FinPaymentAllocation`. Alasannya satu dan bersifat teknis, bukan keputusan bisnis
baru:

> `FIN-VAL-057` melarang satu utang muncul dua kali dalam satu pembayaran. Bila sumber dana
> ditandai per baris alokasi, satu faktur yang dilunasi "Rp 3.000.000 transfer + Rp 2.000.000
> deposit" butuh dua baris alokasi ke utang yang sama — langsung ditolak aturan itu.

Pola baris sumber dana di tingkat pembayaran **sudah ada** dan sudah berjalan:
`FinPaymentDeduction` (`FIN-DES-026`). Deposit mengikuti bentuk yang sama.

| Hal | Ketentuan |
|---|---|
| Alokasi ke utang | **Tidak berubah.** `FinPaymentAllocation` tetap melunasi utang sebesar nilai penuhnya; `OutstandingAmount` berkurang lewat `FinancePaymentService.MarkPaidAsync` yang sudah ada — nol penulis baru |
| Sumber dana deposit | `FinSupplierReturnDepositUsage` kini menunjuk `PaymentId` (bukan lagi `PurchasingInvoiceId`) |
| Uang yang benar-benar keluar | `NetTransferAmount = TotalAmount − DeductionAmount + AdditionAmount − DepositAppliedAmount` |
| Kolom baru pada `FinPayment` | `DepositAppliedAmount` — jumlah baris pemakaian deposit yang belum dilepas |
| Siapa boleh memakai deposit | Hanya `PaymentType = SUPPLIER`, dan hanya deposit milik supplier yang sama dengan `PayeeReferenceId` pembayaran |
| Kapan boleh ditambah/dilepas | Hanya selama pembayaran `DRAFT` — sama persis dengan aturan potongan (`FIN-STATE-0.2` A.2) |

**Contoh berangka.** Utang ke PT Contoh Farma dua faktur: Rp 6.000.000 dan Rp 4.000.000. Ada
Deposit Retur Rp 2.500.000 dari retur bulan lalu.

| Komponen | Nilai |
|---|---|
| `TotalAmount` (dua alokasi) | Rp 10.000.000 |
| `DepositAppliedAmount` | Rp 2.500.000 |
| `NetTransferAmount` | Rp 7.500.000 — yang benar-benar ditransfer |
| Sisa kedua utang sesudah `PAID` | Rp 0 dan Rp 0 |
| Sisa deposit | Rp 0 → deposit `EXHAUSTED` |

### FIN-DES-046 — Reservasi deposit dan pelepasannya

Deposit **dicadangkan** saat baris pemakaian ditambahkan ke pembayaran `DRAFT`, bukan saat
pembayaran `PAID`. Alasan: bila baru dikurangi saat `PAID`, dua pembayaran `DRAFT` dapat
sama-sama memakai deposit yang sama dan baru bertabrakan di ujung — setelah keduanya disetujui.

| Kejadian pada pembayaran | Status baris pemakaian | `AvailableAmount` deposit |
|---|---|---|
| Baris ditambahkan (pembayaran `DRAFT`) | `RESERVED` | Berkurang seketika |
| Baris dilepas oleh petugas (masih `DRAFT`) | `RELEASED` | Kembali |
| Pembayaran `REJECTED` atau `CANCELLED` | Seluruh baris `RESERVED` → `RELEASED` | Kembali |
| Pembayaran `PAID` | Seluruh baris `RESERVED` → `APPLIED` | Tidak bergerak lagi (sudah dikurangi saat reservasi) |

Baris **tidak pernah dihapus** — pelepasan adalah perubahan status, sehingga jejak "deposit ini
pernah dicadangkan lalu dilepas" tetap terbaca. Penulisan `AvailableAmount` hanya oleh
`FinanceSupplierReturnService`; `FinancePaymentService` memanggilnya, tidak menulis kolom deposit
sendiri. Seluruhnya `Serializable` dengan kunci `FIN_RETURN_DEPOSIT_{id}` dan `RowVersion`
deposit.

### FIN-DES-047 — Kejadian Accounting untuk retur dan pemakaian deposit (`FIN-DEC-061`)

| Kapan | Kode | `SourceTransactionId` | `Amount` |
|---|---|---|---|
| Retur `CONFIRMED` | `RETUR-PEMBELIAN` (ke-28) | `ReturnNumber` | `FinSupplierReturn.TotalAmount` |
| Pembayaran `PAID` dengan `DepositAppliedAmount > 0` | `PEMAKAIAN-DEPOSIT-RETUR` (ke-29) | `PaymentNumber` | `DepositAppliedAmount` |
| Pembayaran `PAID` (yang sudah ada) | `AP_PAYMENT` | `PaymentNumber` | **`TotalAmount − DepositAppliedAmount`** — sebelumnya `TotalAmount` |

**Satu perubahan pada kode yang sudah berjalan:** `FinancePaymentService.MarkPaidAsync`
(baris 553-563) menulis `Amount = payment.TotalAmount`. Sesudah amendment ini nilainya
dikurangi `DepositAppliedAmount`. Untuk seluruh pembayaran yang **tidak** memakai deposit,
`DepositAppliedAmount = 0` sehingga nilainya **identik** dengan hari ini — nol perubahan
perilaku bagi pembayaran lama.

**Pembayaran yang seluruhnya dilunasi deposit** (`TotalAmount − DepositAppliedAmount = 0`) **tidak**
menulis `AP_PAYMENT` sama sekali — `FIN-VAL-079` menolak kejadian bernilai nol, dan memang tidak
ada uang yang bergerak. Hanya `PEMAKAIAN-DEPOSIT-RETUR` yang terbit.

**Keterbatasan yang sudah ada dan tidak diubah amendment ini:** `AP_PAYMENT` memakai
`Components = TOTAL` (`FIN-DEC-038`), sehingga potongan (`DeductionAmount`) tetap tidak terpisah
di kejadian. Amendment ini hanya memisahkan porsi deposit, karena porsi itulah yang tanpa
pemisahan membukukan kas keluar untuk uang yang tidak pernah bergerak.

### FIN-DES-048 — Potongan AR melekat pada baris alokasi, dicatat bersama alokasinya

Menggantikan bentuk `FinReceiptDeduction` pada `FIN-DES-042`/`data-dictionary.md` C.15.

| Hal | Ketentuan |
|---|---|
| Melekat pada | `FinReceiptAllocation` (kolom baru `ReceiptAllocationId`) — alokasi itulah yang menyebut piutang mana (`ReceivableId`) |
| Syarat alokasi | Hanya alokasi `TargetType = RECEIVABLE` yang bukan baris pembalik. Alokasi `INVOICE_DIRECT` tidak punya piutang untuk dikurangi |
| Kapan dicatat | **Dalam permintaan yang sama** dengan alokasinya: `AllocateReceiptRequest` diperluas, tiap baris alokasi boleh membawa daftar potongan. Endpoint `POST /receipts/{id}/deductions` terpisah **dicabut** — setelah uang penerimaan habis teralokasi, `FIN-VAL-120` akan menolaknya, sehingga petugas tidak pernah bisa memakainya pada kasus PPh 23 biasa |
| Efek ke piutang | `FinanceReceiptService` memanggil `FinanceReceivableService.ApplyAllocationAsync(receivableId, deduction.Amount)` yang **sudah ada** — nilai masuk `AllocatedAmount`, sesuai `FIN-DES-042`/`FIN-DEC-055`. Nol penulis `OutstandingAmount` baru |
| Batas nilai | Uang alokasi + seluruh potongan pada baris itu ≤ sisa piutang (perluasan `FIN-VAL-033`). Potongan **tidak** memakai uang penerimaan, sehingga `UnallocatedAmount` tidak bergerak karenanya |
| Nomor | Kolom baru `DeductionNumber` (unik) — dipakai sebagai `SourceTransactionId` kejadian. Tanpa nomor sendiri, dua potongan pada satu penerimaan (PPh 23 **dan** biaya bank) akan berbagi kunci kejadian dan yang kedua terbaca sebagai koreksi yang pertama |

**Contoh berangka.** Piutang PT Asuransi Contoh Rp 10.000.000. Transfer masuk Rp 9.745.000.

| Baris dalam satu permintaan alokasi | Nilai | Efek |
|---|---|---|
| Alokasi uang | Rp 9.745.000 | `UnallocatedAmount` penerimaan → Rp 0 |
| Potongan `PPH23` | Rp 230.000 | `AllocatedAmount` piutang +230.000 |
| Potongan `BANK_ADMIN_FEE` | Rp 25.000 | `AllocatedAmount` piutang +25.000 |
| Sisa piutang | **Rp 0** — `SETTLED` | |

Kejadian yang terbit: satu kejadian penerimaan untuk Rp 9.745.000 (jalur yang sudah ada), dan
**dua** `POTONGAN-PIUTANG-NON-TUNAI` — Rp 230.000 dan Rp 25.000, masing-masing dengan
`DeductionNumber` sendiri.

### FIN-DES-049 — Pembalikan potongan AR (`FIN-DEC-062`)

Saat sebuah alokasi dibalik — manual oleh petugas, atau otomatis karena tender Billing
dibatalkan (`FIN-DEC-021`) — **seluruh potongan pada alokasi itu ikut dibalik dalam transaksi
yang sama**:

1. Untuk tiap `FinReceiptDeduction` pada alokasi itu, dibuat baris pembalik (`IsReversal = true`,
   `ReversalOfDeductionId` menunjuk baris asli, `DeductionNumber` baru).
2. `FinanceReceivableService.ReverseAllocationAsync(receivableId, deduction.Amount)` yang
   **sudah ada** dipanggil untuk tiap baris — piutang terbuka kembali.
3. Satu kejadian `PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI` per baris pembalik, `Amount` positif.

Potongan **tidak dapat dibalik sendirian** tanpa membalik alokasinya. Potongan yang keliru
dibetulkan dengan membalik alokasinya lalu mencatat ulang — sama seperti `FIN-STATE-1.2` B.8.

### FIN-DES-050 — Kejadian potongan AR (`FIN-DEC-058`)

| Kapan | Kode | `SourceTransactionId` | `Amount` |
|---|---|---|---|
| Potongan dicatat | `POTONGAN-PIUTANG-NON-TUNAI` (ke-26) | `DeductionNumber` | `FinReceiptDeduction.Amount` |
| Potongan dibalik | `PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI` (ke-27) | `DeductionNumber` baris pembalik | `Amount` baris asli, positif |

Kode **tidak pernah** `AR_PAYMENT`, `PENERIMAAN-PIUTANG`, maupun `PENYESUAIAN-PIUTANG`.

## D.3 Tabel kepemilikan data — perubahan

Tidak ada kelompok data baru dan tidak ada pemilik yang berubah. Yang berubah hanya bentuk dua
tabel Finance yang belum dibangun, dan satu kolom pada tabel Finance yang sudah berjalan.

| Kelompok data | Pemilik | Perubahan |
|---|---|---|
| Pembayaran keluar | Finance (`FinPayment`) | Tambah `DepositAppliedAmount`; ganti `CK_FinPayment_NetTransfer` |
| Pemakaian Deposit Retur | Finance (`FinSupplierReturnDepositUsage`) | `PurchasingInvoiceId` → `PaymentId`; tambah `Status`, `ReleasedAt`, `RowVersion` |
| Potongan AR | Finance (`FinReceiptDeduction`) | Tambah `ReceiptAllocationId`, `DeductionNumber`, `IsReversal`, `ReversalOfDeductionId` |

## D.4 Class diagram — sesudah amendment

```mermaid
classDiagram
    class FinPayment {
        +Guid Id
        +decimal TotalAmount
        +decimal DeductionAmount
        +decimal AdditionAmount
        +decimal DepositAppliedAmount  «Baru»
        +decimal NetTransferAmount
        +string Status
    }
    class FinPaymentAllocation {
        +Guid PaymentId
        +Guid? SupplierPayableId
        +decimal Amount
    }
    class FinPaymentDeduction {
        +Guid PaymentId
        +decimal Amount
    }
    class FinSupplierReturnDepositUsage {
        +Guid Id
        +Guid SupplierReturnDepositId
        +Guid PaymentId  «Diganti dari PurchasingInvoiceId»
        +decimal UsedAmount
        +string Status  «Baru: RESERVED/APPLIED/RELEASED»
        +DateTimeOffset UsedAt
        +DateTimeOffset? ReleasedAt  «Baru»
        +Guid RowVersion  «Baru»
    }
    class FinSupplierReturnDeposit {
        +Guid SupplierId
        +decimal AvailableAmount
        +string Status
    }
    FinPayment "1" --> "*" FinPaymentAllocation
    FinPayment "1" --> "*" FinPaymentDeduction
    FinPayment "1" --> "*" FinSupplierReturnDepositUsage : sumber dana
    FinSupplierReturnDeposit "1" --> "*" FinSupplierReturnDepositUsage
```

```mermaid
classDiagram
    class FinReceipt {
        +Guid Id
        +string ReceiptNumber
        +decimal UnallocatedAmount
    }
    class FinReceiptAllocation {
        +Guid Id
        +Guid ReceiptId
        +Guid? ReceivableId
        +string TargetType
        +decimal Amount
        +bool IsReversal
    }
    class FinReceiptDeduction {
        +Guid Id
        +string DeductionNumber  «Baru»
        +Guid ReceiptId
        +Guid ReceiptAllocationId  «Baru»
        +string DeductionType
        +decimal Amount
        +bool IsReversal  «Baru»
        +Guid? ReversalOfDeductionId  «Baru»
    }
    class FinanceReceivableService {
        +ApplyAllocationAsync(receivableId, amount)
        +ReverseAllocationAsync(receivableId, amount)
    }
    FinReceipt "1" --> "*" FinReceiptAllocation
    FinReceiptAllocation "1" --> "*" FinReceiptDeduction
    FinReceiptDeduction ..> FinanceReceivableService : satu-satunya jalur ke OutstandingAmount
```

## D.5 Penjelasan class — perubahan

| Class | Status | Perubahan | Lokasi file |
|---|---|---|---|
| `FinPayment` | Diperbarui | Tambah `DepositAppliedAmount` | `Areas/Corporate/FinanceManagement/Payable/Models/FinPayment.cs`; configuration `Repositories/Configurations/Corporate/FinanceManagement/Payable/FinPaymentConfiguration.cs` |
| `FinSupplierReturnDepositUsage` | Baru (bentuk dikoreksi dari REVISI 4) | Lihat D.3 | `Areas/Corporate/FinanceManagement/Purchasing/Models/`; configuration `Repositories/Configurations/Corporate/FinanceManagement/Purchasing/` |
| `FinSupplierReturnDepositUsageStatuses` | Baru | `RESERVED`, `APPLIED`, `RELEASED` — `static class`, bukan enum `int` | Idem, satu berkas dengan model |
| `FinReceiptDeduction` | Baru (bentuk dikoreksi dari REVISI 4) | Lihat D.3 | `Areas/Corporate/FinanceManagement/Collection/Models/`; configuration `Repositories/Configurations/Corporate/FinanceManagement/Collection/` |
| `FinancePaymentService` | Diperbarui | (a) `AddReturnDepositAsync`/`ReleaseReturnDepositAsync` — hanya `DRAFT`, membuka transaksi `Serializable`; (b) hitung `NetTransferAmount` dengan `DepositAppliedAmount`; (c) `SubmitAsync`: `FIN-VAL-091` hanya berlaku bila `DepositAppliedAmount = 0`; (d) `RejectAsync`/`CancelAsync`: lepas seluruh baris `RESERVED`; (e) `MarkPaidAsync`: baris → `APPLIED`, `AP_PAYMENT` bernilai `TotalAmount − DepositAppliedAmount` (dilewati bila nol), tulis `PEMAKAIAN-DEPOSIT-RETUR`; nomor bukti transfer wajib hanya bila `NetTransferAmount > 0` | `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` |
| `FinanceSupplierReturnService` | Baru (REVISI 4) + tanggung jawab tambahan | Satu-satunya penulis `AvailableAmount`: `ReserveAsync`, `ReleaseAsync`, `MarkAppliedAsync` — dipanggil `FinancePaymentService`, **ikut** transaksinya (tidak membuka transaksi sendiri); tulis `RETUR-PEMBELIAN` saat retur `CONFIRMED` | `Areas/Corporate/FinanceManagement/Purchasing/Services/FinanceSupplierReturnService.cs` |
| `FinancePaymentsController` | Diperbarui | `GET`/`POST /payments/{id}/return-deposits`, `DELETE /payments/{id}/return-deposits/{usageId}` | `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` |
| `FinanceSupplierReturnsController` | Baru (REVISI 4), cakupan menyempit | Endpoint `POST /deposits/{id}/apply` **dicabut** | `Areas/Corporate/FinanceManagement/Purchasing/Controllers/` |
| `FinanceReceiptService` | Diperbarui | `AllocateAsync` menerima potongan per baris alokasi; `ReverseAllocationAsync` ikut membalik potongannya; tulis `POTONGAN-…`/`PEMBALIKAN-POTONGAN-…` | `Areas/Corporate/FinanceManagement/Collection/Services/FinanceReceiptService.cs` |
| `FinanceReceiptsController` | Diperbarui | `GET /receipts/{id}/deductions` saja (baca); `POST` dicabut | `Areas/Corporate/FinanceManagement/Collection/Controllers/FinanceReceiptsController.cs` |
| `FinanceReceivableService` | **Sudah ada — tidak diubah** | `ApplyAllocationAsync`/`ReverseAllocationAsync` dipakai apa adanya | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableService.cs` |
| `FinAccountingEventTypeCodes` | Diperbarui | Empat konstanta: `PotonganPiutangNonTunai`, `PembalikanPotonganPiutangNonTunai`, `ReturPembelian`, `PemakaianDepositRetur` (bersama `PpnMasukanPembelian` dari REVISI 4) | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinAccountingEventOutbox.cs` |

**DTO yang berubah.**

| DTO | Jenis | Field |
|---|---|---|
| `AddPaymentReturnDepositRequest` | Create | `SupplierReturnDepositId` (Guid, wajib), `UsedAmount` (decimal > 0, wajib), `ExpectedRowVersion` (Guid, wajib — milik pembayaran) |
| `PaymentReturnDepositResponse` | Response | `Id`, `SupplierReturnDepositId`, `ReturnNumber`, `UsedAmount`, `Status`, `UsedAt`, `ReleasedAt` |
| `PaymentDetailResponse` | Response, diperluas | Tambah `depositAppliedAmount`, `returnDeposits[]` |
| `AllocateReceiptRequest.Lines[]` | Create, diperluas | Tiap baris tambah `Deductions[]`: `DeductionType` (`PPH23`/`BANK_ADMIN_FEE`/`OTHER`), `Amount`, `Reason` (wajib bila `OTHER`), `ReferenceNumber` |
| `ReceiptDeductionResponse` | Response | `Id`, `DeductionNumber`, `ReceiptAllocationId`, `ReceivableNumber`, `DeductionType`, `Amount`, `IsReversal`, `ReversalOfDeductionId` |

## D.6 Status model dan dampak migration

| Tabel | Status | Kolom yang berubah |
|---|---|---|
| `FinPayment` | **Diperbarui — tabel sudah berjalan** | Tambah `DepositAppliedAmount numeric(18,2) NOT NULL DEFAULT 0`. Ganti `CK_FinPayment_NetTransfer` menjadi `NetTransferAmount = TotalAmount − DeductionAmount + AdditionAmount − DepositAppliedAmount`. Tambah `CK_FinPayment_DepositApplied` (`DepositAppliedAmount >= 0`) |
| `FinSupplierReturnDepositUsage` | Baru — **menggantikan** bentuk `data-dictionary.md` C.11 | `PurchasingInvoiceId` diganti `PaymentId`; tambah `Status`, `ReleasedAt`, `RowVersion` |
| `FinReceiptDeduction` | Baru — **menggantikan** bentuk `data-dictionary.md` C.15 | Tambah `DeductionNumber`, `ReceiptAllocationId`, `IsReversal`, `ReversalOfDeductionId` |

## D.7 Rencana migration

| Urutan | Migration | Isi | Tanpa downtime? | Cara mundur |
|---:|---|---|---|---|
| 1 | `AddPurchasingApRumpun` (REVISI 4, `BE-FIN-031`) | **Dibuat dengan bentuk D.6** untuk `FinSupplierReturnDepositUsage` — belum pernah ditulis, jadi tidak ada migration koreksi | Ya | Sama seperti REVISI 4 |
| 2 | `AddArInvoiceBatchAndReceiptDeduction` (REVISI 4, `BE-FIN-038`) | **Dibuat dengan bentuk D.6** untuk `FinReceiptDeduction` | Ya | Sama seperti REVISI 4 |
| 3 | `AddDepositAppliedAmountToFinPayment` (**baru**) | `ADD COLUMN ... DEFAULT 0`; `DROP CONSTRAINT CK_FinPayment_NetTransfer`; `ADD CONSTRAINT` bentuk baru; `ADD CONSTRAINT CK_FinPayment_DepositApplied` | Ya — seluruh baris lama bernilai `0` sehingga constraint baru langsung terpenuhi; tidak ada backfill | `DROP CONSTRAINT` baru, `ADD CONSTRAINT` bentuk lama, `DROP COLUMN`. **Aman hanya** bila belum ada baris dengan `DepositAppliedAmount > 0` |

Migration 3 bergantung pada tabel `FinPayment` yang sudah ada (`AddFinancePayment`, `BE-FIN-020` ✅)
dan harus dijalankan **sebelum** kode `BE-FIN-036` membaca kolomnya. Seperti seluruh dokumen ini,
bagian ini hanya rencana — wewenang membuat dan menjalankan migration tetap terpisah.

## D.8 Rencana data master awal

Tidak berlaku — amendment ini tidak menambah tabel master. Empat konstanta kode kejadian
adalah konstanta kode, bukan data tabel.

## D.9 Invariant yang ditambahkan

| Invariant | Ditegakkan di |
|---|---|
| `NetTransferAmount = TotalAmount − DeductionAmount + AdditionAmount − DepositAppliedAmount` | Check constraint + service |
| `DepositAppliedAmount` = jumlah `UsedAmount` baris pemakaian berstatus `RESERVED` atau `APPLIED` | Service (`FinancePaymentService`) |
| Deposit hanya dipakai untuk pembayaran `SUPPLIER` kepada supplier pemilik deposit | Service |
| `FinSupplierReturnDeposit.AvailableAmount >= 0` | Check constraint (REVISI 4) + kunci `Serializable` |
| Satu baris potongan hanya dibalik sekali | Unique index parsial `ReversalOfDeductionId` |
| Uang alokasi + potongan pada satu baris alokasi ≤ sisa piutang | Service + `FinanceReceivableService` (sudah menolak alokasi melebihi sisa) |

## D.10 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Kolom `FundingSource` pada `FinPaymentAllocation` | Bertabrakan dengan `FIN-VAL-057` — lihat `FIN-DES-045` |
| Baris `FinPaymentAllocation` berjenis "deposit" | Sama seperti di atas, dan membuat `AllocatedAmount` tidak lagi berarti "utang yang dilunasi" |
| Mengurangi `AvailableAmount` baru saat `PAID` | Dua pembayaran `DRAFT` dapat memakai deposit yang sama tanpa ketahuan sampai ujung — lihat `FIN-DES-046` |
| `BankAccountId` nullable untuk pembayaran yang seluruhnya dari deposit | Mengubah kolom wajib pada tabel yang sudah berjalan demi kasus tepi. Rekening tetap wajib dipilih walau nilai transfernya nol; bila owner ingin menghapus kewajiban ini, itu keputusan terpisah |
| Endpoint `POST /receipts/{id}/deductions` terpisah | Tidak dapat dipakai pada kasus PPh 23 biasa — lihat `FIN-DES-048` |
| Membalik potongan tanpa membalik alokasinya | Potongan tanpa alokasi tidak punya arti; koreksi lewat pembalikan alokasi |
| Memisahkan potongan pembayaran (`DeductionAmount`) dari `AP_PAYMENT` | Di luar cakupan — keterbatasan `FIN-DEC-038` yang berlaku sejak REVISI 2, tidak dibuka ulang di sini |

---

# AMENDMENT REVISI 6 — Penyelarasan katalog kejadian dengan ratifikasi Accounting

| Field | Nilai |
|---|---|
| Keputusan arsitektur | `FIN-DES-051`..`FIN-DES-058`, seluruhnya `draft` — **belum** disetujui owner |
| Keputusan bisnis yang diturunkan | `FIN-DEC-063`..`FIN-DEC-071` (`approved` 28 September 2026, `/grill-me` closure pass) |
| Pemicu | `docs/module-blueprints/accounting/evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md` — ratifikasi, koreksi, dan tujuh pertanyaan balik owner Accounting |
| Backend SHA saat amendment | `cba60cb0` (branch `Yasmina`) — naik dari `96bf9746` pada manifest, lihat `E.1` |
| Frontend SHA saat amendment | `49b59cfaa` (branch `yasmina`) — naik dari `abed49b03` |
| Tabel baru | **Nol** |
| Tabel diperbarui | **Satu** — `FinSupplierReturn` (tambah `PPNAmount`) |
| Migration | **Satu** — `AddPPNAmountToFinSupplierReturn` |
| Perubahan perilaku pada kode yang sudah berjalan | **Tiga** — lihat `E.9` |

## E.1 Mengapa amendment ini ada, dan apa yang ditemukan saat memeriksa source

Owner Accounting meratifikasi dua belas kode yang diusulkan Finance, tetapi **tiga di antaranya
diminta dipecah** dan **dua diratifikasi bersyarat**. `/grill-me` 28 September 2026 sudah menutup
sisi keputusan bisnisnya (`FIN-DEC-063`..`071`). Amendment ini mengerjakan yang tersisa: memetakan
keputusan itu ke titik tulis yang konkret di source.

**Impact scan wajib dijalankan lebih dulu** karena kedua SHA sudah bergerak dari manifest
(backend `96bf9746` → `cba60cb0`, 79 commit, *fast-forward*, bukan *diverged*). Hasilnya mengubah
bentuk amendment ini, bukan hanya memperbarui angka:

| # | Temuan dari source | Akibat pada desain |
|---:|---|---|
| 1 | Seluruh rumpun Purchasing/AP REVISI 4-5 **sudah dibangun** (`FinPurchaseOrder`, `FinGoodsReceipt`, `FinInvoiceExchange`, `FinPurchasingInvoice`, `FinSupplierReturn`, `FinSupplierReturnDeposit`, `FinSupplierReturnDepositUsage` beserta lima controller dan lima service) | Kode `RETUR-PEMBELIAN` dan `PPN-MASUKAN-PEMBELIAN` **sudah ditulis dan sudah berjalan** — penamaan ulang dan pelurusan di bawah ini menyentuh kode hidup, bukan rencana |
| 2 | Endpoint penerima Accounting **sudah ada** — `Areas/Corporate/AccountingManagement/AccountingEvent/Services/AccAccountingEventService.cs` | `FIN-CAP-018` (`Missing`) **stale**. Gerbang G1 Accounting sudah dibangun seperti disebut `evidence/14` bagian 4.4. Ini menaikkan urgensi pelurusan bentuk pesan: begitu worker hidup, pesan yang salah bentuk akan benar-benar ditolak `400` |
| 3 | `FinReceiptDeduction` **belum dibangun** (`BE-FIN-040` masih ⛔) | Pemecahan kode potongan AR (`FIN-DEC-065`) dapat dipetakan ke `DeductionType` yang **sudah dirancang** `FIN-DES-048` tanpa mengubah tabel — nol migration |
| 4 | `FinSupplierReturn` hanya punya `TotalAmount`; **tidak ada** pemisahan PPN, padahal `FinPurchasingInvoice` sudah punya `PPNAmount` | `FIN-DEC-068` (porsi PPN retur) **tidak dapat** dilaksanakan tanpa satu kolom baru — lihat `FIN-DES-055` |
| 5 | `FinanceAccountingOutboxService.ValidateRequest` menolak `Amount <= 0` | Kode penanda shift tertutup (`FIN-DEC-070`) yang tidak membawa jurnal **akan ditolak layanan Finance sendiri** sebelum sampai ke Accounting — lihat `FIN-DES-054` |
| 6 | `FinanceAccountingEventService.GetFilterMetadataAsync` masih mendaftar **17** kode | `PPN-MASUKAN-PEMBELIAN` dan `RETUR-PEMBELIAN` yang sudah ditulis tidak dapat difilter di layar pantauan — drift yang sudah ada sebelum amendment ini |

**Empat temuan yang lebih keras, dan seluruhnya berasal dari membaca source Billing.** Keempatnya
membatalkan asumsi yang dipakai keputusan bisnis, sehingga dicatat di sini apa adanya dan
**membutuhkan pengakuan owner**, bukan diselesaikan sendiri oleh desain. **Keempatnya sudah
ditanggapi owner 28 September 2026** — temuan A oleh `FIN-DEC-072`, temuan B oleh `FIN-DEC-073`,
temuan D oleh `FIN-DEC-074`, dan temuan C tetap terbuka sebagai `FIN-OQ-034` (milik owner Billing).
Temuan 5 ditindaklanjuti `FIN-DEC-075`; lihat AMENDMENT REVISI 7 (`F.1`):

| # | Asumsi yang dipakai keputusan | Kenyataan di source | Konsekuensi |
|---:|---|---|---|
| A | `FIN-DEC-070`: penanda shift tertutup terbit saat `BilCashierShift.Status` menjadi `REVIEWED` | Shift **tanpa** selisih tidak pernah mencapai `REVIEWED`. `CashierShiftService.CloseAsync` baris 550-552: `Variance == 0` → status `CLOSED`, selesai. `REVIEWED` hanya dicapai shift yang **ada** selisihnya | Bila diikuti apa adanya, **mayoritas shift** (yang kasnya pas) tidak pernah menerbitkan penanda, dan penegakan `ACC-DEC-065` di Accounting akan menahan tutup bulan selamanya. Dikoreksi `FIN-DES-054` |
| B | `FIN-CAP-024` dan `FIN-DEC-070`: `SourceTransactionId` memakai `BilCashVarianceReview.Id` | Satu shift dapat menghasilkan **dua** baris `BilCashVarianceReview`: `ReviewVarianceAsync` (baris 609-627, hasil `NEEDS_FOLLOW_UP` → status `PERLU_TINDAK_LANJUT`), lalu `ResolveFollowUpAsync` (baris 737-750 → status `REVIEWED`). Keduanya menyimpan `Variance = shift.Variance` yang **sama** | Memakai `Id` baris review sebagai kunci membuat **satu selisih terjurnal dua kali**. Dikoreksi `FIN-DES-053` |
| C | `FIN-DEC-063` dan pertanyaan 7.1 Accounting: tender uang muka dapat dibatalkan sesudah uang mukanya dipakai | **Tidak ada jalur yang menghasilkannya.** `BillingDepositService` baris 457-464 hanya mengizinkan pembalikan movement `TOP_UP`, **dan menolak** bila `AvailableBalance < original.Amount` — yaitu tepat ketika dananya sudah terpakai. Jalur kedua, pembalikan tender (`BillingSettlementService` baris 508-511), menulis movement deposit **hanya** saat tender `SUCCEEDED`; pada `REVERSED` **tidak ada movement deposit apa pun yang ditulis** | Kode `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` tidak punya sumber fakta. Yang lebih penting: pembalikan tender top-up deposit meninggalkan saldo deposit yang **kelebihan catat** tanpa jejak — gap di Billing, bukan di Finance. Lihat `FIN-DES-057` dan `FIN-OQ-034` |
| D | `FIN-DEC-071`: refund `SETTLEMENT` dan `REFERRED_OUTPATIENT_ADMIN` sama-sama butuh kode baru | Keduanya **berbeda asal**. `SETTLEMENT` (`BillingAllocationService` baris 287-330) lahir dari uang yang **benar-benar diterima** melebihi yang dapat dialokasikan ke tagihan — ekonominya identik dengan `ALLOCATION_EXCESS`. `REFERRED_OUTPATIENT_ADMIN` (`AdministrationFeeCalculationService` baris 219-250, `BKC-DEC-119`) lahir dari biaya administrasi rawat jalan yang **sudah dibayar** lalu dialihkan sebagai kredit ke tagihan rawat inap — pendapatannya tetap terbuku | `SETTLEMENT` **tidak butuh kode baru** — cukup memperluas cakupan dua kode yang sudah ada. `REFERRED_OUTPATIENT_ADMIN` justru **tidak dapat diputuskan Finance**: akun debitnya bergantung pada apakah pendapatan administrasi rawat jalan dibalik, dan itu kebijakan Billing + Accounting. Lihat `FIN-DES-056` |

## E.2 Bounded context, ownership, dan batas transaksi

Tidak ada bounded context baru dan tidak ada kepemilikan yang berpindah. Amendment ini seluruhnya
berada di dalam konteks `FIN_ACCOUNTING_INTEGRATION` yang sudah ada, ditambah dua titik sentuh yang
sudah berjalan (`FIN_PURCHASING` untuk porsi PPN retur, `FIN_COLLECTION` untuk potongan AR).

| Hal | Ketentuan |
|---|---|
| Aggregate root | Tidak berubah. `FinAccountingEventOutbox` tetap bukan aggregate root — ia baris turunan yang ditulis di dalam transaksi fakta bisnis yang melahirkannya (`FIN-DES-017`) |
| Batas transaksi | Tidak berubah. `FinanceAccountingOutboxService.StageEventAsync` tetap **MUST NOT** membuka/commit transaksi; pemanggil yang memegangnya. Setiap kejadian baru pada amendment ini ditulis di dalam transaksi pemanggilnya yang sudah ada |
| Arah data | Tetap satu arah. Finance **MUST NOT** menulis ke tabel Billing mana pun (`FIN-OOS-001`..`004`), termasuk untuk menutup gap temuan C — itulah sebabnya temuan C menjadi permintaan ke owner Billing, bukan perbaikan di Finance |
| Rollback | Tidak berubah. Kegagalan penulisan kejadian menggugurkan fakta bisnisnya bersama-sama (satu `SaveChangesAsync`) |

## E.3 Tabel kepemilikan data — perubahan

Nol kelompok data baru. Nol pemilik berubah. Nol tabel milik modul lain yang dibuat ulang.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini | Perubahan amendment ini |
|---|---|:---:|---|---|
| Retur pembelian ke supplier | Finance (`FinSupplierReturn`) | Ya | Tidak | **Tambah `PPNAmount`** (`FIN-DES-055`) |
| Kredit retur supplier | Finance (`FinSupplierReturnDeposit`) | Ya | Tidak | Nol kolom baru; **arti `AvailableAmount` berubah** — lihat `E.9` |
| Potongan sisi penerimaan AR | Finance (`FinReceiptDeduction`, belum dibangun) | Ya | Tidak | Nol kolom baru; `DeductionType` yang sudah dirancang dipakai memilih kode |
| Kotak keluar kejadian | Finance (`FinAccountingEventOutbox`) | Ya | Tidak | Nol kolom baru; hanya konstanta kode dan isi `PayloadJson` |
| Shift kasir dan pengesahan selisihnya | **Billing** (`BilCashierShift`, `BilCashVarianceReview`) | Ya — baca saja | **Tidak** | Nol. Dibaca lewat `ApplicationDbContext` yang sudah terdaftar (`FIN-CAP-024`) |
| Deposit pasien dan mutasinya | **Billing** (`BilDepositAccount`, `BilDepositMovement`) | Ya — baca saja | **Tidak** | Nol (`FIN-CAP-022`) |
| Kelebihan bayar dan pengembaliannya | **Billing** (`BilRefundableCredit`, `BilRefundCase`) | Ya — baca saja | **Tidak** | Nol (`FIN-CAP-023`) |
| Tender dan settlement | **Billing** (`BilTender`, `BilSettlement`) | Ya — baca saja | **Tidak** | Nol. Dibaca hanya untuk pemeriksaan kecocokan `FIN-DES-057` |

## E.4 Keputusan arsitektur baru

### FIN-DES-051 — Penamaan ulang lima kode, tanpa satu pun migration

Menurunkan `FIN-DEC-064`, `065`, `066`. Seluruhnya konstanta di
`FinAccountingEventTypeCodes`; `EventTypeCode` **tidak** punya check constraint, sehingga penamaan
ulang tidak menyentuh skema sama sekali.

| Nama lama | Nama final | Keadaan kode hari ini | Yang harus dikerjakan |
|---|---|---|---|
| `SELISIH-KAS-SHIFT` | **dipecah** → `SELISIH-KAS-KURANG`, `SELISIH-KAS-LEBIH` | Konstanta belum pernah ditulis | Tulis dua konstanta baru; jangan pernah menulis nama lama |
| `POTONGAN-PIUTANG-NON-TUNAI` | **dipecah** → `POTONGAN-PPH23-PIUTANG`, `POTONGAN-BIAYA-BANK-PIUTANG` | Belum pernah ditulis (`BE-FIN-040` ⛔) | Tulis dua konstanta baru |
| `PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI` | **dipecah** → `PEMBALIKAN-POTONGAN-PPH23-PIUTANG`, `PEMBALIKAN-POTONGAN-BIAYA-BANK-PIUTANG` | Belum pernah ditulis | Tulis dua konstanta baru |
| `PEMAKAIAN-DEPOSIT-RETUR` | `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` | **Sudah ditulis** — lihat catatan di bawah tabel | Hapus alias `PemakaianDepositRetur` |
| `RETUR-PEMBELIAN` | **tidak berubah** — diratifikasi apa adanya | **Sudah ditulis dan berjalan** (`FinanceSupplierReturnService` baris 157) | Tidak ada perubahan nama; nilainya diperjelas `FIN-DES-055` |

Konstanta `PotonganPiutangNonTunai` dan `PembalikanPotonganPiutangNonTunai` yang dijanjikan
`FIN-DES-050` **MUST NOT** ditulis. Bila sudah tertulis di cabang mana pun, ia dihapus, bukan
dibiarkan sebagai alias — dua nama untuk satu kejadian adalah cara paling mudah membuat satu
potongan terkirim dua kali.

**Catatan keadaan source, 28 September 2026.** Implementasi `BE-FIN-036` sedang berjalan di working
tree (belum di-commit, karena itu **di luar** SHA `cba60cb0` yang diaudit). Pemeriksaan sepintas
menemukan konstanta nama final **sudah ditulis dengan benar**
(`PemakaianKreditReturPembelian = "PEMAKAIAN-KREDIT-RETUR-PEMBELIAN"`), tetapi didampingi satu
baris alias:

```csharp
public const string PemakaianDepositRetur = PemakaianKreditReturPembelian;
```

| Hal | Penilaian |
|---|---|
| Apakah ini menimbulkan risiko kirim ganda? | **Tidak.** Alias ini `const` yang menunjuk **nilai yang sama**, sehingga `EventTypeCode` yang tertulis ke kotak keluar tetap satu nilai. Risiko yang dicegah aturan di atas — dua **nilai** berbeda untuk satu kejadian — tidak terjadi di sini |
| Apakah tetap MUST dihapus? | **Ya.** Ia menghidupkan nama yang sudah dicabut katalog (`integration-contract.md` 5.10.2), dan pembaca berikutnya dapat memakainya lalu menganggap nama lama masih sah. Penghapusannya murni pembersihan, nol perubahan perilaku |
| Siapa yang mengerjakan | Task implementasi yang sedang berjalan, bukan pass desain ini. Dokumen ini hanya mencatat temuannya |

Temuan ini **belum** masuk `01-existing-capability-map.md` karena peta itu mencatat keadaan pada
SHA yang sudah di-commit, sementara perubahan ini masih di working tree. Ia MUST diverifikasi ulang
lewat `/trace-existing-capabilities` sesudah pekerjaan itu di-commit.

### FIN-DES-052 — Kode potongan AR dipilih dari `DeductionType`, dan `OTHER` ditutup

`FIN-DES-048` sudah merancang `FinReceiptDeduction.DeductionType` dengan tiga nilai
(`PPH23`/`BANK_ADMIN_FEE`/`OTHER`). Pemecahan yang diminta Accounting memetakan langsung ke dua
nilai pertama:

| `DeductionType` | Kejadian saat potongan dicatat | Kejadian saat potongan dibalik | Lawan jurnal Accounting |
|---|---|---|---|
| `PPH23` | `POTONGAN-PPH23-PIUTANG` | `PEMBALIKAN-POTONGAN-PPH23-PIUTANG` | Debit PPh 23 dibayar di muka, kredit Piutang |
| `BANK_ADMIN_FEE` | `POTONGAN-BIAYA-BANK-PIUTANG` | `PEMBALIKAN-POTONGAN-BIAYA-BANK-PIUTANG` | Debit beban administrasi bank, kredit Piutang |
| `OTHER` | **tidak ada kode** | **tidak ada kode** | **Belum ada** |

**Konsekuensi yang tidak boleh didiamkan.** Pemecahan dari satu kode menjadi dua meninggalkan
`OTHER` tanpa kode. Sebelum pemecahan, `OTHER` menumpang `POTONGAN-PIUTANG-NON-TUNAI`; sesudah
pemecahan, tidak ada akun debit yang sah untuknya — dan justru itu alasan Accounting memecahnya.

Keputusan desain, *fail-closed*: `DeductionType = OTHER` **MUST ditolak** validasi
(`FIN-VAL-137`) sampai Accounting meratifikasi kode ketiga. Menerima barisnya lalu tidak
menerbitkan kejadian adalah pilihan yang **MUST NOT** diambil: piutang berkurang di Finance tanpa
jejak di buku besar, yaitu persis kerusakan yang dicegah seluruh rumpun ini. Ratifikasi kode
ketiga dicatat sebagai `FIN-OQ-033`.

### FIN-DES-053 — Kejadian selisih kas: satu kejadian per shift, bukan per baris review

Menurunkan `FIN-DEC-064`, dan **mengoreksi** `FIN-CAP-024` beserta pemicu `FIN-DEC-043`
berdasarkan temuan B.

| Hal | Ketentuan |
|---|---|
| Kapan terbit | Saat shift mencapai `REVIEWED` — yaitu baris review yang **menyelesaikan** selisihnya |
| Kode | `SELISIH-KAS-KURANG` bila `BilCashierShift.Variance < 0`; `SELISIH-KAS-LEBIH` bila `> 0` |
| `Amount` | **Nilai mutlak** `Variance`, selalu positif |
| `AccountingDate` | Tanggal shift (`FIN-DEC-043`, tidak diubah) |
| `SourceTransactionId` | **`BilCashierShift.Id`** — bukan `BilCashVarianceReview.Id` |
| `SourceVersion` | **Dipatok `"1"`**, tidak dibiarkan null |
| `CorrelationId` | `BilCashierShift.Id` |
| `CausationId` | `BilCashVarianceReview.Id` baris yang menyelesaikan — jejak `ReviewerId`/`Reason`/`Resolution` tetap terjaga |
| Yang **tidak** menerbitkan apa pun | Baris review yang hasilnya `NEEDS_FOLLOW_UP` (shift menjadi `PERLU_TINDAK_LANJUT`) — selisihnya belum selesai |

**Kenapa `SourceVersion` dipatok.** `StageEventAsync` memanggil `ResolveNextSourceVersionAsync`
bila `SourceVersion` null, yang menaikkan versi menjadi `2` dan **melewati** unique index dua lapis
`(SourceModule, SourceTransactionId, EventTypeCode, SourceVersion)`. Dengan versi dipatok `"1"`,
percobaan kedua untuk shift yang sama ditolak database, bukan bergantung pada kebenaran logika
pemanggil. Inilah yang menutup temuan B di lapisan paling bawah.

**Contoh berangka.** Shift 20 November 2026, kas fisik kurang Rp 30.000. Petugas memilih
`NEEDS_FOLLOW_UP` lebih dulu (baris review ke-1, shift → `PERLU_TINDAK_LANJUT`): **tidak ada
kejadian**. Dua hari kemudian tindak lanjutnya selesai (baris review ke-2, shift → `REVIEWED`):
terbit **satu** `SELISIH-KAS-KURANG` `30000.00`, `AccountingDate` tetap 20 November 2026. Bila
kunci memakai `Id` baris review, kejadian yang sama akan terbit dua kali dengan nilai yang sama —
buku besar mencatat kekurangan Rp 60.000 untuk selisih Rp 30.000.

### FIN-DES-054 — Penanda shift tertutup: pemicu dikoreksi, nilai nol, dan pembaliknya

Menurunkan `FIN-DEC-070`, dengan **dua koreksi** dari temuan A dan temuan 5.

| Hal | Ketentuan |
|---|---|
| Kode | `PENUTUPAN-SHIFT-KASIR` |
| Kapan terbit | Saat shift mencapai keadaan tertutup final: **`CLOSED`** (tanpa selisih, dari `CloseAsync`) **atau `REVIEWED`** (selisihnya sudah disahkan) |
| Yang **tidak** menerbitkan | `CLOSED_WITH_VARIANCE` dan `PERLU_TINDAK_LANJUT` — keduanya justru **harus** tetap menahan tutup bulan, sesuai maksud `ACC-DEC-065` |
| `Amount` | **`0`** — penanda status, bukan transaksi, tidak membawa lawan jurnal |
| `SourceTransactionId` | `BilCashierShift.Id`; `SourceVersion` dipatok `"1"` |
| `AccountingDate` | Tanggal shift |

**Koreksi pertama (temuan A).** `FIN-DEC-070` menulis pemicunya "saat status menjadi `REVIEWED`".
Diikuti apa adanya, shift yang kasnya pas — mayoritas shift — tidak pernah menerbitkan penanda,
karena ia berhenti di `CLOSED` dan tidak pernah melewati `REVIEWED`. Akibatnya Accounting akan
memperlakukan setiap shift bersih sebagai shift yang belum ditutup dan tutup bulan tertahan
selamanya. Keduanya (`CLOSED` dan `REVIEWED`) adalah keadaan tertutup final dan keduanya
menerbitkan penanda.

**Koreksi kedua (temuan 5).** `FinanceAccountingOutboxService.ValidateRequest` baris 128 menolak
`Amount <= 0` dengan pesan "Amount kejadian harus lebih dari nol." Penanda bernilai `0` akan
**ditolak layanan Finance sendiri**, sebelum sampai ke Accounting. Karena itu `ValidateRequest`
diperluas: ia menerima `Amount = 0` **hanya** untuk daftar kode penanda yang disebut eksplisit
(`PENUTUPAN-SHIFT-KASIR`, `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR`, dan `SALDO-SUBLEDGER` bila kelak
ditulis lewat jalur yang sama). Untuk seluruh kode lain aturan lama berlaku tanpa pengecualian.
Daftar kode penanda ini **MUST** berupa daftar tertutup di satu tempat, bukan pemeriksaan
`Amount == 0` yang longgar — kalau longgar, setiap kejadian transaksi yang kebetulan bernilai nol
akan lolos diam-diam.

**Kode baru yang dituntut `ReopenAsync`.** `CashierShiftService.ReopenAsync` baris 839-841
mengizinkan shift `CLOSED` **atau** `REVIEWED` dibuka kembali menjadi `REOPENED`. Tanpa penanda
pembalik, Accounting akan terus menganggap shift itu tertutup dan mengizinkan tutup bulan atas
periode yang sebenarnya kembali terbuka. Karena itu dirancang satu kode pendamping:

| Kode | Kapan | `Amount` | `SourceTransactionId` | `SourceVersion` |
|---|---|---|---|---|
| `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` | Shift `CLOSED`/`REVIEWED` → `REOPENED` | `0` | `BilCashierShift.Id` | dinaikkan otomatis (shift boleh dibuka-tutup berulang) |

Pada kode ini `SourceVersion` justru **tidak** dipatok: satu shift memang boleh ditutup dan dibuka
berulang kali, dan setiap siklus adalah kejadian tersendiri. Pasangannya, `PENUTUPAN-SHIFT-KASIR`,
karena itu juga tidak dapat dipatok `"1"` selamanya — patokan berlaku **per siklus**, dan nomor
siklusnya diambil dari jumlah penanda pembalik yang sudah terbit untuk shift itu. Ratifikasi kode
pembalik ini, beserta konfirmasi bahwa kotak masuk Accounting menerima `Amount = 0` untuk kedua
penanda, dicatat sebagai `FIN-OQ-032`.

### FIN-DES-055 — Porsi PPN retur pembelian: satu kolom baru, satu kode baru

Menurunkan `FIN-DEC-068` dan syarat kedua ratifikasi `RETUR-PEMBELIAN` (`evidence/14` bagian 3.6):
nilai `RETUR-PEMBELIAN` **MUST** pokok tanpa PPN, dan porsi PPN dikirim lewat kode terpisah.

Temuan 4 membuat ini tidak dapat dikerjakan tanpa kolom baru: `FinSupplierReturn` hanya menyimpan
`TotalAmount`, sementara `FinPurchasingInvoice` di rumpun yang sama sudah memisahkan `PPNAmount`.

| Hal | Ketentuan |
|---|---|
| Kolom baru | `FinSupplierReturn.PPNAmount numeric(18,2) NOT NULL DEFAULT 0`, mengikuti nama yang sudah dipakai `FinPurchasingInvoice.PPNAmount` |
| Arti `TotalAmount` | **Diperjelas, tidak diubah**: pokok tanpa PPN, yaitu jumlah `FinSupplierReturnItem.LineTotal`. Inilah yang sudah dikirim `RETUR-PEMBELIAN` hari ini, sehingga nilai kejadian itu **sudah benar** dan tidak berubah |
| Nilai kredit retur | `FinSupplierReturnDeposit.AvailableAmount` = **`TotalAmount + PPNAmount`** — perubahan perilaku, lihat `E.9` |
| Kode baru | `PPN-MASUKAN-RETUR-PEMBELIAN`, terbit **hanya bila `PPNAmount > 0`**, di transaksi yang sama dengan `RETUR-PEMBELIAN` |
| `SourceTransactionId` | `ReturnNumber` — sama dengan `RETUR-PEMBELIAN`; yang membedakan baris kejadiannya adalah `EventTypeCode`, dan unique index dua lapis sudah memuatnya |
| `Amount` | `PPNAmount` |
| Lawan jurnal (usulan ke Accounting) | Debit Piutang Retur Supplier, kredit akun yang sama dengan debit `PPN-MASUKAN-PEMBELIAN` — cermin persis, sesuai permintaan `evidence/14` bagian 3.6 |

**Contoh berangka.** Obat pokok Rp 1.000.000 + PPN Rp 110.000 diretur; supplier memberi kredit
retur Rp 1.110.000.

| Yang tercatat | Nilai |
|---|---|
| `FinSupplierReturn.TotalAmount` | Rp 1.000.000 |
| `FinSupplierReturn.PPNAmount` | Rp 110.000 |
| `FinSupplierReturnDeposit.AvailableAmount` | **Rp 1.110.000** — hari ini Rp 1.000.000 |
| Kejadian `RETUR-PEMBELIAN` | Rp 1.000.000 |
| Kejadian `PPN-MASUKAN-RETUR-PEMBELIAN` | Rp 110.000 |

**Yang dicegah.** Tanpa kolom ini, kredit retur tercatat Rp 1.000.000 padahal supplier mengakui
Rp 1.110.000. Selisih Rp 110.000 tidak pernah dapat dipakai mengurangi utang, dan pada rekonsiliasi
supplier ia terbaca sebagai utang yang masih harus dibayar — padahal sudah diselesaikan lewat retur.
Ratifikasi kode ini dicatat sebagai `FIN-OQ-029`.

**Satu batas nilai yang MUST diperketat bersamaan.** `FinanceSupplierReturnService` baris 81-83
menguji nilai retur terhadap `FinPurchasingInvoice.TotalAmount`, dan total faktur itu **termasuk
PPN** — dipastikan dari baris 268 service invoice yang menghitung nilai kejadian utang sebagai
`TotalAmount − PPNAmount`. Selama retur hanya punya satu angka, perbandingan itu longgar tetapi
tidak berbahaya. Begitu PPN dipisah, batasnya **MUST** menjadi
`TotalAmount + PPNAmount ≤ FinPurchasingInvoice.TotalAmount` (`FIN-VAL-143`) — kalau tidak, retur
pokok sebesar total faktur ber-PPN tetap lolos, lalu porsi PPN-nya ditambahkan di atasnya, dan
kredit retur melebihi nilai faktur yang diretur.

### FIN-DES-056 — Refund kas: `SETTLEMENT` masuk jalur yang sudah ada, `REFERRED_OUTPATIENT_ADMIN` ditahan

Menurunkan `FIN-DEC-071`, dan **mempersempitnya** berdasarkan temuan D. `FIN-DEC-071`
memperlakukan kedua `SourceType` sebagai satu kelompok yang butuh kode baru; source menunjukkan
keduanya berbeda asal, dan hanya satu yang benar-benar butuh keputusan baru.

**`SETTLEMENT` — tidak butuh kode baru.**

`BillingAllocationService` baris 287-330: kredit ini lahir dari `settlement.SuccessfulAmount`
yang melebihi yang dapat dialokasikan ke tagihan — uang yang **benar-benar masuk**, lebih besar
dari tagihannya. Ekonominya identik dengan `ALLOCATION_EXCESS`; yang membedakan hanya **kapan**
Billing menyadarinya (saat settlement vs saat alokasi dihitung ulang). Karena itu:

| Perluasan | Dari | Menjadi |
|---|---|---|
| Intake `REFUNDABLE_CREDIT` | `SourceType = ALLOCATION_EXCESS` saja | `ALLOCATION_EXCESS` **atau** `SETTLEMENT` |
| `PENGAKUAN-KELEBIHAN-BAYAR` | `ALLOCATION_EXCESS` saja | keduanya — keduanya memenuhi syarat kedua `FIN-DEC-067` (lahir dari pembayaran yang mengkredit Piutang) |
| Intake `REFUND_CASE` | refund kredit `ALLOCATION_EXCESS` saja | refund kredit `ALLOCATION_EXCESS` **atau** `SETTLEMENT` |
| `PENGEMBALIAN-UANG-MUKA` | idem | idem |

Ini **mempersempit** `FIN-DEC-071` dan **MUST** diakui owner sebelum dipakai: keputusan bisnisnya
memerintahkan kode baru, desain ini menemukan bahwa separuh kasusnya sudah tercakup kode yang ada.

**`REFERRED_OUTPATIENT_ADMIN` — `OPEN DECISION`, dan Finance tidak berwenang menutupnya.**

`AdministrationFeeCalculationService` baris 219-250 (`BKC-DEC-119`): biaya administrasi rawat jalan
yang **sudah dibayar** dialihkan menjadi kredit pada tagihan rawat inap. Baris biaya aslinya
**tidak** di-void — pendapatan administrasinya tetap terbuku. Akun debit saat kredit ini dicairkan
tunai karena itu bergantung pada pertanyaan yang bukan milik Finance: apakah pendapatan
administrasi rawat jalan itu dibalik saat kredit lahir, atau kredit itu adalah kewajiban baru di
atas pendapatan yang tetap berdiri. Menebaknya berarti Finance menetapkan kebijakan pendapatan
milik Billing dan kebijakan akun milik Accounting sekaligus.

Perilaku yang dirancang, *fail-closed* dan **berbunyi**:

| Keadaan | Yang dilakukan Finance |
|---|---|
| `BilRefundCase` `EXECUTED` atas kredit `REFERRED_OUTPATIENT_ADMIN` | Baris intake ditulis berstatus **`ERROR`** dengan `ErrorMessage` yang menyebut `SourceType`-nya dan menunjuk `FIN-OQ-031` |
| Kejadian yang diterbitkan | **Nol.** `PENGEMBALIAN-UANG-MUKA` **MUST NOT** dipakai — lawan jurnalnya (debit Uang Muka Pasien) salah, karena tidak pernah ada uang muka yang diakui untuk kredit ini |
| Yang dilihat petugas | Baris `ERROR` muncul di layar pantauan Integrasi Accounting beserta sebabnya |

Diam-diam melewatkannya adalah pilihan yang **MUST NOT** diambil: itu persis bahaya yang
digambarkan Accounting di `evidence/14` bagian 4.2 — kas keluar tanpa kejadian, lalu rekonsiliasi
toleransi nol tertahan tanpa ada yang tahu sebabnya. Baris `ERROR` membuat lubangnya terlihat
sejak hari pertama, bukan saat tutup bulan.

### FIN-DES-057 — Pembalikan pemakaian uang muka: kode disiapkan, pemicunya tertahan gap Billing

Menurunkan `FIN-DEC-063`. Lawan jurnal yang disepakati tetap benar dan tetap dicatat sebagai
sasaran; yang tidak ada adalah **faktanya**.

| Hal | Ketentuan |
|---|---|
| Kode | `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` — debit Piutang, kredit Uang Muka Pasien |
| Pemicu sasaran | Baris `BilDepositMovement` `REVERSAL` yang membalik movement bertipe `ALLOCATION` |
| Keadaan pemicu hari ini | **Tidak ada.** `BillingDepositService` hanya membalik `TOP_UP` (baris 457-459) dan menolak bila dananya sudah terpakai (baris 462-464). Tidak ada jalur yang menghasilkan pembalikan `ALLOCATION` |
| Pasangannya | `PEMBALIKAN-PENERIMAAN-UANG-MUKA` (sudah diratifikasi) tetap dipicu pembalikan `TOP_UP`, dan itu **sudah berjalan sebagai rancangan** |
| Status | `OPEN DECISION` — kodenya masuk katalog, worker-nya tidak pernah menemukan baris untuk dikirim sampai gap Billing ditutup |

**Gap Billing yang ditemukan, dan kenapa ini lebih besar dari pertanyaan 7.1.** Saat tender yang
mendanai top-up deposit berubah menjadi `REVERSED` — misalnya kartu ditarik kembali oleh penerbit —
`BillingSettlementService` **tidak menulis movement deposit apa pun**. Movement deposit hanya
ditulis saat tender `SUCCEEDED` (baris 508-511). Akibatnya saldo deposit tetap mencatat uang yang
sebenarnya tidak pernah jadi diterima, dan Finance tidak melihat fakta apa pun untuk dikirim —
`PEMBALIKAN-PENERIMAAN-UANG-MUKA` pun tidak terbit, padahal kasusnya justru kasus yang paling
membutuhkannya.

Ini **tidak dapat** diperbaiki dari Finance: menulis movement pembalik berarti Finance menulis ke
tabel Billing, yang dilarang `FIN-OOS-001`..`004`. Yang dirancang di sini hanya pendeteksinya:

| Pemeriksaan | Isi | Hasil |
|---|---|---|
| Kecocokan tender-deposit | Untuk setiap `BilTender` berstatus `REVERSED` yang settlement-nya `Purpose = DepositTopUp`, periksa apakah ada `BilDepositMovement` `REVERSAL` yang membalik `TOP_UP` dari settlement itu | Bila tidak ada: baris intake `ERROR` menunjuk `FIN-OQ-034`, nol kejadian diterbitkan |

Pemeriksaan ini **membaca** `BilTender` dan `BilDepositMovement`, tidak menulis keduanya.
Permintaan perbaikan ke owner Billing dicatat sebagai `FIN-OQ-034` dan **MUST** dikirim sebagai
surat evidence tersendiri — bukan diselundupkan ke surat balasan untuk Accounting, karena
pemiliknya berbeda.

### FIN-DES-058 — Pelurusan bentuk pesan sebelum worker mana pun hidup

Menurunkan empat pelurusan `evidence/14` bagian 5. Temuan 2 (kotak masuk Accounting sudah ada)
menaikkan urgensinya dari dokumentasi menjadi kebenaran runtime.

**Pelurusan 1 — `Components` dikosongkan, bukan diisi teks.**

`BuildPayloadJson` menyusun objek anonim yang **selalu** memuat properti `Components`, sehingga
pesan tanpa komponen terkirim sebagai `"Components": null`. Accounting meminta field itu
**tidak ada sama sekali** bila seluruh nilai memakai komponen `TOTAL`.

| Hal | Ketentuan |
|---|---|
| Yang diubah | `FinanceAccountingOutboxService.BuildPayloadJson` — serialisasi memakai `JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull }`, atau properti `Components` tidak ikut disusun saat `request.Components` null |
| Yang **tidak** diubah | `ComponentsJson` pada tabel tetap `null` seperti sekarang — kolomnya sudah benar; yang salah hanya bentuk pesan yang dikirim |
| Cakupan | Seluruh kode, bukan hanya kode baru. Sepuluh pemanggil `StageEventAsync` yang sudah berjalan ikut terdampak, dan seluruhnya mengirim `Components = null` hari ini |

**Pelurusan 2 — nilai nol/negatif.** Hanya pesan penanda dan pesan saldo yang boleh bernilai nol
(`FIN-DES-054`). Tidak ada kejadian transaksi yang boleh bernilai negatif; `SELISIH-KAS-SHIFT`
bernilai bertanda sudah tidak ada lagi karena dipecah (`FIN-DES-051`).

**Pelurusan 3 — empat nama pendek diganti nama katalog.** Dugaan Accounting sudah diverifikasi
benar terhadap `contracts/integration-contract.md` baris 296-300. Lima titik tulis yang harus
diubah, seluruhnya kode yang **sudah berjalan**:

| # | Berkas | Baris | Dari | Menjadi |
|---:|---|---:|---|---|
| 1 | `Payable/Services/FinanceSupplierPayableService.cs` | 127 | `ApCreated` | `PengakuanHutangSupplier` |
| 2 | `Payable/Services/FinanceSupplierPayableService.cs` | 250 | `ApPayment` | `PembayaranHutangSupplier` |
| 3 | `Payable/Services/FinancePaymentService.cs` | 555 | `ApPayment` | `PembayaranHutangSupplier` |
| 4 | `Receivable/Services/FinanceReceivableService.cs` | 604 | `ArPayment` | `PenerimaanPiutang` |
| 5 | `Receivable/Services/FinanceReceivableService.cs` | 698 | `ArWriteOff` | `PemutihanPiutang` |

Kelima konstanta alias (`ArCreated`, `ArPayment`, `ArWriteOff`, `ApCreated`, `ApPayment`)
**dihapus** dari `FinAccountingEventTypeCodes` sesudahnya. Dibiarkan hidup, keduanya akan dipakai
berdampingan oleh penulis berikutnya, dan satu fakta akan terkirim dengan dua nama berbeda.

**Baris yang sudah tertulis dengan nama lama.** Baris outbox lama tetap memuat nama pendek dan
**MUST NOT** ditimpa oleh migration data: ia salinan pesan yang memang pernah disusun begitu.
Karena worker pengiriman belum pernah hidup, seluruh baris itu masih `PENDING` dan belum pernah
sampai ke Accounting. Penanganannya adalah keputusan operasional terpisah (dibuang atau ditulis
ulang sebagai versi baru) yang **MUST** diambil sebelum worker diaktifkan, dan **MUST NOT**
diputuskan oleh dokumen desain — ia menyentuh data yang sudah ada.

**Pelurusan 4 — contoh angka `evidence/06`.** Rp 11.000.000 → Rp 11.100.000. Perbaikan dokumen
pada surat evidence, bukan kode.

## E.5 Peta lengkap kode kejadian sesudah amendment

| Kode | Pemicu | `SourceTransactionId` | `Amount` | Keadaan kode |
|---|---|---|---|---|
| `SELISIH-KAS-KURANG` | Shift → `REVIEWED`, `Variance < 0` | `BilCashierShift.Id` | \|`Variance`\| | Baru |
| `SELISIH-KAS-LEBIH` | Shift → `REVIEWED`, `Variance > 0` | `BilCashierShift.Id` | `Variance` | Baru |
| `PENUTUPAN-SHIFT-KASIR` | Shift → `CLOSED` atau `REVIEWED` | `BilCashierShift.Id` | `0` | Baru |
| `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` | Shift → `REOPENED` | `BilCashierShift.Id` | `0` | Baru |
| `POTONGAN-PPH23-PIUTANG` | Potongan `PPH23` dicatat | `DeductionNumber` | `Amount` | Baru |
| `PEMBALIKAN-POTONGAN-PPH23-PIUTANG` | Potongan `PPH23` dibalik | `DeductionNumber` pembalik | `Amount` asli | Baru |
| `POTONGAN-BIAYA-BANK-PIUTANG` | Potongan `BANK_ADMIN_FEE` dicatat | `DeductionNumber` | `Amount` | Baru |
| `PEMBALIKAN-POTONGAN-BIAYA-BANK-PIUTANG` | Potongan `BANK_ADMIN_FEE` dibalik | `DeductionNumber` pembalik | `Amount` asli | Baru |
| `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` | Pembayaran `PAID` dengan `DepositAppliedAmount > 0` | `PaymentNumber` | `DepositAppliedAmount` | Baru (nama final) |
| `PPN-MASUKAN-RETUR-PEMBELIAN` | Retur `CONFIRMED` dengan `PPNAmount > 0` | `ReturnNumber` | `PPNAmount` | Baru |
| `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` | Mutasi `RELEASE` yang berpasangan dengan mutasi `REVERSAL` ber-`SettlementId` sama — **dikoreksi AMENDMENT REVISI 9**, sebelumnya "pembalikan movement `ALLOCATION`" yang tidak pernah ada | `BilDepositMovement.Id` | `Amount` mutasi `RELEASE` | Baru — **pemicunya kini ADA** sejak `BKC-DEC-131` (`FIN-DES-064`) |
| `RETUR-PEMBELIAN` | Retur `CONFIRMED` | `ReturnNumber` | `TotalAmount` (pokok) | **Sudah berjalan**, nilai diperjelas |
| `PPN-MASUKAN-PEMBELIAN` | Purchasing Invoice disetujui | `InvoiceNumber` | `PPNAmount` | **Sudah berjalan** |
| `PENGAKUAN-KELEBIHAN-BAYAR` | Kredit `ALLOCATION_EXCESS` **atau `SETTLEMENT`** diakui | `BilRefundableCredit.Id` | `OriginalAmount` | Cakupan diperluas |
| `PENGEMBALIAN-UANG-MUKA` | Refund `EXECUTED` atas kredit `ALLOCATION_EXCESS` **atau `SETTLEMENT`**. ~~atau movement `RELEASE`~~ — **butir `RELEASE` DICABUT AMENDMENT REVISI 9** (`FIN-DES-064`), lihat `H.4` | `BilRefundCase.Id` | Nilai refund | Cakupan diperluas revisi 6, **dipersempit revisi 9** |
| `PENGAKUAN-HUTANG-SUPPLIER` | Utang supplier diinput | `PayableNumber` | Nilai utang | **Sudah berjalan** — ganti nama dari `AP_CREATED` |
| `PEMBAYARAN-HUTANG-SUPPLIER` | Pembayaran `PAID` | `PaymentNumber` | `TotalAmount − DepositAppliedAmount` | **Sudah berjalan** — ganti nama dari `AP_PAYMENT` |
| `PENERIMAAN-PIUTANG` | Penerimaan piutang | `ReceiptNumber` | Nilai diterima | **Sudah berjalan** — ganti nama dari `AR_PAYMENT` |
| `PEMUTIHAN-PIUTANG` | Write-off disetujui | `ReceivableNumber` | Nilai dihapus | **Sudah berjalan** — ganti nama dari `AR_WRITEOFF` |

Kode yang **tidak ada lagi**: `SELISIH-KAS-SHIFT`, `POTONGAN-PIUTANG-NON-TUNAI`,
`PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI`, `PEMAKAIAN-DEPOSIT-RETUR`, dan kelima alias
`AR_*`/`AP_*`.

## E.6 Class diagram — konteks integrasi Accounting sesudah amendment

```mermaid
classDiagram
    class FinAccountingEventOutbox {
        +Guid Id
        +string EventNumber
        +string EventTypeCode
        +string SourceTransactionId
        +string SourceVersion
        +decimal Amount
        +string? ComponentsJson
        +string PayloadJson
        +string DeliveryStatus
    }
    class FinAccountingEventTypeCodes {
        +11 konstanta baru «Baru»
        +5 alias AR_/AP_ dihapus «Dihapus»
    }
    class FinanceAccountingOutboxService {
        +StageEventAsync(request)
        +ValidateRequest() «Diperbarui: izinkan Amount 0 utk kode penanda»
        +BuildPayloadJson() «Diperbarui: Components dihilangkan bila null»
    }
    class FinBillingHandoffIntake {
        +string HandoffType
        +Guid SourceHandoffId
        +string Status
        +string? ErrorMessage
    }
    class FinanceBillingIntakeService {
        +SyncNewFactsAsync() «Diperbarui: 4 jenis handoff dipetakan ke kode baru»
    }
    FinanceAccountingOutboxService ..> FinAccountingEventOutbox : satu-satunya penulis
    FinanceAccountingOutboxService ..> FinAccountingEventTypeCodes
    FinanceBillingIntakeService ..> FinBillingHandoffIntake
    FinanceBillingIntakeService ..> FinanceAccountingOutboxService
```

```mermaid
classDiagram
    class FinSupplierReturn {
        +Guid Id
        +string ReturnNumber
        +decimal TotalAmount
        +decimal PPNAmount  «Baru»
        +string Status
    }
    class FinSupplierReturnItem {
        +decimal Quantity
        +decimal LineTotal
    }
    class FinSupplierReturnDeposit {
        +Guid SupplierId
        +decimal AvailableAmount  «Arti berubah: TotalAmount + PPNAmount»
        +string Status
    }
    class FinanceSupplierReturnService {
        +ConfirmAsync() «Diperbarui: 2 kejadian, deposit termasuk PPN»
    }
    FinSupplierReturn "1" --> "*" FinSupplierReturnItem
    FinSupplierReturn "1" --> "1" FinSupplierReturnDeposit
    FinanceSupplierReturnService ..> FinSupplierReturn
```

## E.7 Penjelasan class — perubahan

| Class | Status | Perubahan | Lokasi file |
|---|---|---|---|
| `FinSupplierReturn` | **Diperbarui — tabel sudah berjalan** | Tambah `PPNAmount` | `Areas/Corporate/FinanceManagement/Purchasing/Models/FinSupplierReturn.cs`; configuration `Repositories/Configurations/Corporate/FinanceManagement/Purchasing/FinSupplierReturnConfiguration.cs` |
| `FinAccountingEventTypeCodes` | Diperbarui | **Tambah 11 konstanta**: `SelisihKasKurang`, `SelisihKasLebih`, `PenutupanShiftKasir`, `PembalikanPenutupanShiftKasir`, `PotonganPph23Piutang`, `PembalikanPotonganPph23Piutang`, `PotonganBiayaBankPiutang`, `PembalikanPotonganBiayaBankPiutang`, `PemakaianKreditReturPembelian`, `PpnMasukanReturPembelian`, `PembalikanPemakaianUangMukaDeposit`. **Hapus 5 alias**: `ArCreated`, `ArPayment`, `ArWriteOff`, `ApCreated`, `ApPayment`. **Tambah** daftar tertutup kode penanda bernilai nol | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinAccountingEventOutbox.cs` |
| `FinanceAccountingOutboxService` | Diperbarui | (a) `ValidateRequest`: `Amount = 0` diterima hanya untuk kode penanda pada daftar tertutup; (b) `BuildPayloadJson`: properti `Components` tidak ikut disusun bila null | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceAccountingOutboxService.cs` |
| `FinanceAccountingEventService` | Diperbarui | `GetFilterMetadataAsync`: `EventTypeCodeOptions` diisi dari seluruh katalog, bukan 17 yang ditulis tangan — menutup drift temuan 6 sekaligus mencegahnya terulang | Idem, folder `Services/` |
| `FinanceBillingIntakeService` | Diperbarui | Pemetaan empat jenis handoff (`DEPOSIT_MOVEMENT`, `REFUNDABLE_CREDIT`, `REFUND_CASE`, `CASH_VARIANCE_REVIEW`) ke kode kejadian `E.5`; perluasan cakupan `SETTLEMENT`; jalur `ERROR` untuk `REFERRED_OUTPATIENT_ADMIN` dan untuk pemeriksaan tender-deposit | `Areas/Corporate/FinanceManagement/BillingIntake/Services/FinanceBillingIntakeService.cs` |
| `FinanceSupplierReturnService` | Diperbarui | `ConfirmAsync`: `AvailableAmount = TotalAmount + PPNAmount`; terbitkan `PPN-MASUKAN-RETUR-PEMBELIAN` bila `PPNAmount > 0` | `Areas/Corporate/FinanceManagement/Purchasing/Services/FinanceSupplierReturnService.cs` |
| `FinanceSupplierPayableService` | Diperbarui | Dua nama kode (baris 127, 250) | `Areas/Corporate/FinanceManagement/Payable/Services/FinanceSupplierPayableService.cs` |
| `FinancePaymentService` | Diperbarui | Satu nama kode (baris 555); kode pemakaian deposit memakai nama final `FIN-DES-051` | `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` |
| `FinanceReceivableService` | Diperbarui | Dua nama kode (baris 604, 698) | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableService.cs` |
| `FinanceReceiptService` | Diperbarui | Pemilihan kode potongan dari `DeductionType` (`FIN-DES-052`); `OTHER` ditolak | `Areas/Corporate/FinanceManagement/Collection/Services/FinanceReceiptService.cs` |
| `FinReceiptDeduction` | Baru — **bentuk tidak berubah** dari `FIN-DES-048` | Nol kolom baru. `DeductionType` yang sudah dirancang dipakai memilih kode | `Areas/Corporate/FinanceManagement/Collection/Models/` |

**DTO yang berubah.**

| DTO | Jenis | Perubahan |
|---|---|---|
| `CreateSupplierReturnRequest` | Create, diperluas | Tambah `PPNAmount` (decimal, opsional, bawaan `0`, `>= 0`) |
| `SupplierReturnResponse` | Response, diperluas | Tambah `ppnAmount` |
| `AllocateReceiptRequest.Lines[].Deductions[]` | Create, **dipersempit** | `DeductionType` menerima `PPH23`/`BANK_ADMIN_FEE` saja; `OTHER` ditolak (`FIN-VAL-137`) |
| `AccountingEventFilterMetadataResponse` | Response | `eventTypeCodeOptions` bertambah mengikuti katalog |

**Enum/konstanta.** `FinReceiptDeductionTypes` tetap memuat `OTHER` sebagai nilai yang dikenal
tetapi **ditolak** validasi. Menghapus nilainya dari konstanta akan menyembunyikan keberadaannya
dari pembaca berikutnya; menolaknya di validasi membuat alasannya terbaca.

**Permission.** Nol butir hak akses baru. Seluruh kejadian pada amendment ini terbit sebagai efek
samping operasi yang hak aksesnya sudah ada (`FinanceSupplierReturn : Update`,
`FinanceReceipt : Update`, dan sinkronisasi intake yang berjalan sebagai akun layanan).

## E.8 Arsitektur folder

Nol berkas baru. Nol folder baru. Seluruh perubahan menyentuh berkas yang sudah ada.

```text
Areas/Corporate/FinanceManagement/
├── AccountingIntegration/
│   ├── Models/FinAccountingEventOutbox.cs              (Diperbarui — 11 konstanta, 5 alias dihapus)
│   └── Services/
│       ├── FinanceAccountingOutboxService.cs           (Diperbarui — ValidateRequest, BuildPayloadJson)
│       └── FinanceAccountingEventService.cs            (Diperbarui — EventTypeCodeOptions)
├── BillingIntake/Services/FinanceBillingIntakeService.cs   (Diperbarui — pemetaan 4 handoff)
├── Collection/Services/FinanceReceiptService.cs            (Diperbarui — kode potongan per DeductionType)
├── Payable/Services/
│   ├── FinanceSupplierPayableService.cs                (Diperbarui — 2 nama kode)
│   └── FinancePaymentService.cs                        (Diperbarui — 1 nama kode)
├── Purchasing/
│   ├── Models/FinSupplierReturn.cs                     (Diperbarui — PPNAmount)
│   └── Services/FinanceSupplierReturnService.cs         (Diperbarui — deposit + PPN, 2 kejadian)
└── Receivable/Services/FinanceReceivableService.cs      (Diperbarui — 2 nama kode)

Repositories/Configurations/Corporate/FinanceManagement/
└── Purchasing/FinSupplierReturnConfiguration.cs         (Diperbarui — kolom PPNAmount)
```

## E.9 Status model, dan tiga perubahan perilaku pada kode yang sudah berjalan

| Tabel | Status | Kolom yang berubah |
|---|---|---|
| `FinSupplierReturn` | **Diperbarui — tabel sudah berjalan** | Tambah `PPNAmount numeric(18,2) NOT NULL DEFAULT 0`; tambah check constraint `CK_FinSupplierReturn_PPNAmount` (`PPNAmount >= 0`) |
| Seluruh tabel lain | Tidak berubah | — |

Tiga perubahan perilaku yang menyentuh kode yang **sudah berjalan**, dan seluruhnya **MUST**
disebut di surat balasan ke Accounting supaya tidak mengejutkan saat pengiriman hidup:

| # | Yang berubah | Sebelum | Sesudah | Dampak pada data lama |
|---:|---|---|---|---|
| 1 | Nama empat `EventTypeCode` | `AP_CREATED`, `AP_PAYMENT`, `AR_PAYMENT`, `AR_WRITEOFF` | Nama katalog (`FIN-DES-058`) | Baris lama tetap bernama lama, tidak ditimpa. Seluruhnya masih `PENDING` dan belum pernah terkirim |
| 2 | `FinSupplierReturnDeposit.AvailableAmount` saat retur `CONFIRMED` | `TotalAmount` | `TotalAmount + PPNAmount` | Retur lama punya `PPNAmount = 0`, sehingga nilainya **identik** — nol perubahan bagi baris lama |
| 3 | Bentuk `PayloadJson` | Selalu memuat `"Components": null` | Properti dihilangkan bila null | Baris lama tetap memuat bentuk lama. Karena belum pernah terkirim, tidak ada pesan yang perlu dikirim ulang |

## E.10 Rencana migration

| Urutan | Migration | Isi | Tanpa downtime? | Cara mundur |
|---:|---|---|---|---|
| 1 | `AddPPNAmountToFinSupplierReturn` (**baru**) | `ALTER TABLE "FinSupplierReturn" ADD COLUMN "PPNAmount" numeric(18,2) NOT NULL DEFAULT 0;` lalu `ADD CONSTRAINT "CK_FinSupplierReturn_PPNAmount" CHECK ("PPNAmount" >= 0)` | **Ya** — kolom ber-default, seluruh baris lama langsung memenuhi constraint, nol backfill | `DROP CONSTRAINT` lalu `DROP COLUMN`. **Aman hanya** bila belum ada baris dengan `PPNAmount > 0`; bila sudah ada, nilai PPN-nya hilang dan kredit retur terkait **MUST** dihitung ulang lebih dulu |

Migration ini bergantung pada tabel `FinSupplierReturn` yang **sudah ada** (dibangun bersama
rumpun Purchasing/AP pada `cba60cb0`) dan **MUST** dijalankan sebelum kode `FIN-DES-055`
membacanya. Seperti seluruh dokumen ini, ini **rencana**: wewenang membuat dan menjalankan
migration tetap terpisah dan **MUST** diminta tersendiri (`AGENTS.md`, Keselamatan Database).

## E.11 Rencana data master awal

Tidak berlaku — amendment ini tidak menambah tabel master. Sebelas konstanta kode kejadian adalah
konstanta di dalam kode, bukan baris tabel, dan karena itu tidak butuh seeder.

Satu catatan yang berlaku bagi Accounting, bukan Finance: setiap kode baru pada `E.5` **MUST**
terdaftar sebagai `AccEventType` di sisi Accounting sebelum worker pengiriman hidup. Tanpa itu
kejadiannya tersimpan **Tertahan** dengan `EVENT_TYPE_NOT_REGISTERED` dan tidak pernah menjadi
jurnal (`evidence/14` bagian 5 butir 3). Pendaftaran itu pekerjaan modul Accounting.

## E.12 Invariant yang ditambahkan

| Invariant | Ditegakkan di |
|---|---|
| `FinSupplierReturn.PPNAmount >= 0` | Check constraint + validasi service |
| `FinSupplierReturn.TotalAmount` = jumlah `FinSupplierReturnItem.LineTotal`, **tanpa** PPN | Service (`FinanceSupplierReturnService`) |
| `FinSupplierReturnDeposit.AvailableAmount` awal = `TotalAmount + PPNAmount` | Service, di dalam transaksi konfirmasi retur |
| `TotalAmount + PPNAmount` retur ≤ `FinPurchasingInvoice.TotalAmount` | Service (`FIN-VAL-143`) — memperketat batas yang sudah ada, karena total faktur termasuk PPN |
| Satu shift menerbitkan **tepat satu** `SELISIH-KAS-*` per siklus tutup | `SourceVersion` dipatok + unique index dua lapis pada outbox |
| Satu shift menerbitkan **tepat satu** `PENUTUPAN-SHIFT-KASIR` per siklus tutup | Idem |
| `Amount = 0` hanya untuk kode pada daftar tertutup kode penanda | `FinanceAccountingOutboxService.ValidateRequest` |
| `PayloadJson` **tidak** memuat properti `Components` bila tidak ada komponen | `BuildPayloadJson` |
| Tidak ada `EventTypeCode` di luar katalog `E.5` yang ditulis | Konstanta; alias lama dihapus sehingga tidak dapat dipakai lagi |
| Potongan AR `DeductionType = OTHER` tidak dapat dicatat | Validasi (`FIN-VAL-137`) |

## E.13 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan |
|---|---|
| Tabel baru untuk penanda shift tertutup | Penanda adalah kejadian, bukan fakta yang perlu disimpan Finance. Sumbernya `BilCashierShift` milik Billing, dan kotak keluar sudah menyimpan jejaknya |
| Menulis movement pembalik ke `BilDepositMovement` untuk menutup gap temuan C | Finance **MUST NOT** menulis ke tabel Billing (`FIN-OOS-001`..`004`). Yang dibuat hanya pendeteksi baca-saja; perbaikannya milik owner Billing (`FIN-OQ-034`) |
| Memetakan refund `REFERRED_OUTPATIENT_ADMIN` ke `PENGEMBALIAN-UANG-MUKA` | Lawan jurnalnya salah — tidak pernah ada uang muka yang diakui untuk kredit itu. Memaksakannya menghasilkan jurnal yang seimbang tetapi keliru, yang lebih sulit ditemukan daripada baris `ERROR` |
| Kode baru untuk refund `SETTLEMENT` | Ekonominya identik `ALLOCATION_EXCESS` (temuan D) — cukup memperluas cakupan dua kode yang sudah ada. Menambah kode ketiga untuk ekonomi yang sama akan memecah laporan yang seharusnya satu |
| Menerima `DeductionType = OTHER` tanpa kejadian | Piutang berkurang tanpa jejak di buku besar — kerusakan yang justru dicegah seluruh rumpun ini |
| Mengizinkan `Amount = 0` secara umum | Membuka jalan bagi kejadian transaksi bernilai nol untuk lolos diam-diam. Daftar tertutup kode penanda lebih sempit dan dapat diuji |
| Memperbaiki nama kode pada baris outbox lama lewat migration data | Baris outbox adalah salinan pesan yang memang pernah disusun begitu; menimpanya menghapus jejak. Penanganannya keputusan operasional terpisah sebelum worker hidup |
| Mengaktifkan worker pengiriman | Di luar cakupan desain dan tetap menunggu `FIN-OQ-016` (kredensial akun layanan) beserta ratifikasi kode baru |
| Memecah `DeductionAmount` pembayaran dari `PEMBAYARAN-HUTANG-SUPPLIER` | Keterbatasan `FIN-DEC-038` sejak REVISI 2; tidak dibuka ulang di sini |

---

# AMENDMENT REVISI 7 — Gerbang penanda shift dan penyelarasan menu

| Field | Nilai |
|---|---|
| Keputusan arsitektur | `FIN-DES-059`, `FIN-DES-060` — `draft` |
| Keputusan bisnis yang diturunkan | `FIN-DEC-072`..`076` (`approved` 28 September 2026) |
| Pemicu | `/trace-existing-capabilities` 28 September 2026 (`01-existing-capability-map.md` bagian 15) — kontrak as-is kotak masuk Accounting terbaca langsung, dan tiga `Conflict` ditemukan |
| Status `FIN-DES-051`..`058` | **`approved` 28 September 2026** — lihat `F.1` |
| Tabel baru / diperbarui | **Nol / nol** |
| Migration | **Nol** |

## F.1 Apa yang berubah statusnya, dan apa yang benar-benar baru

Pass ini **tidak** merancang ulang apa pun dari revisi 6. Tiga koreksi yang menunggu pengakuan
owner sudah diakui, sehingga `FIN-DES-053`, `054`, dan `056` berlaku **apa adanya** seperti sudah
tertulis — bukan diubah:

| Yang menunggu pengakuan | Ditanggapi | Akibat pada desain revisi 6 |
|---|---|---|
| Temuan A — pemicu penanda shift MUST mencakup `CLOSED` | `FIN-DEC-072` **diterima** | `FIN-DES-054` berlaku apa adanya. Nol perubahan teks |
| Temuan B — kunci kejadian = Id shift, bukan Id baris review | `FIN-DEC-073` **diterima** | `FIN-DES-053` berlaku apa adanya. Nol perubahan teks |
| Temuan D — refund `SETTLEMENT` tidak butuh kode baru | `FIN-DEC-074` **diterima** | `FIN-DES-056` berlaku apa adanya. Nol perubahan teks |
| Temuan C — pembalikan tender top-up deposit tidak menulis mutasi | **Tetap terbuka** — `FIN-OQ-034`, milik owner **Billing** | `FIN-DES-057` berlaku apa adanya, termasuk pendeteksi baca-saja |

**Owner menyetujui `FIN-DES-051`..`058`** pada 28 September 2026 lewat pernyataan langsung
"Saya approve". Dicatat apa adanya; skill tidak menetapkannya sendiri. Approval ini **BUKAN**
otorisasi membuat atau menjalankan migration `AddPPNAmountToFinSupplierReturn`, dan **BUKAN**
otorisasi mengubah source.

Yang benar-benar baru pada pass ini hanya dua hal, keduanya lahir dari temuan audit:

### FIN-DES-059 — Gerbang worker untuk kedua kode penanda, dan kenapa bentuknya tidak diubah

Menurunkan `FIN-DEC-075`. Audit membaca langsung `AccAccountingEventService.cs` dan menemukan
kotak masuk Accounting **hari ini menolak kejadian bernilai nol lewat kedua jalur**:

| Jalur | Baris | Perilaku |
|---|---|---|
| Pesan transaksi biasa | 1098 | `Amount <= 0` → **`400`** "Nilai kejadian harus lebih besar dari nol." |
| Pesan saldo subledger | 1075-1079 | Jenis kejadian bertipe saldo → **`409`** "Pesan saldo subledger belum dapat diterima. Jalurnya dibangun pada `BE-ACC-P2-028`." |

Tidak ada celah yang lolos. Keputusan owner: **bentuk penanda tidak diubah** — `Amount = 0`
dipertahankan karena itu bentuk yang benar secara akuntansi (penanda status, bukan transaksi, dan
memberinya nilai palsu justru menyesatkan pembaca buku besar). Yang ditambahkan hanya gerbangnya:

| Hal | Ketentuan |
|---|---|
| Penulisan baris outbox | **Tetap berjalan** sejak shift mencapai keadaan tertutup final. Baris ditulis `PENDING` |
| Aktivasi worker pengiriman | **MUST NOT** diaktifkan untuk `PENUTUPAN-SHIFT-KASIR` dan `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` sebelum `FIN-OQ-035` dijawab Accounting — pola yang sama dengan `FIN-DEC-056` |
| Yang diminta ke Accounting | Memperluas validasi agar menerima `Amount = 0` untuk kedua kode ini, **atau** mengaktifkan jalur pesan saldo (`BE-ACC-P2-028`) yang memang dirancang untuk nilai nol. Permintaan dikirim lewat `evidence/16` — **terpisah** dari surat ratifikasi nama kode |
| Bila Accounting menolak keduanya | Bentuk penanda **MUST** dirancang ulang lewat amendment tersendiri. Desain ini **tidak** menyiapkan jalur cadangan, karena jalur cadangan yang dipilih sepihak (mis. nilai simbolis Rp 1) justru merusak arti angka di buku besar |

**Kenapa gerbangnya di worker, bukan di penulisan.** Konsisten dengan seluruh rumpun ini sejak
`FIN-DEC-056`: Finance adalah titik asal, dan kesiapan Finance tidak digantungkan pada kecepatan
pihak hilir. Baris outbox yang menumpuk `PENDING` aman — ia justru menjadi bukti berapa banyak
shift yang sudah tertutup sejak fitur dibangun, dan langsung terkirim begitu gerbangnya dibuka.

### FIN-DES-060 — Menu Purchasing disesuaikan ke `FIN-DEC-060`, bukan sebaliknya

Menurunkan `FIN-DEC-076`. Audit menemukan menu yang sudah dibangun menyimpang dari keputusan yang
sudah disetujui **sebelum** menu itu dibangun. Keputusan owner: keputusannya yang ditegakkan.

Pemetaan yang MUST dikerjakan ada di `03-frontend-architecture.md` bagian 15 — **bukan** di sini,
karena ini seluruhnya perubahan frontend: nol endpoint, nol tabel, nol hak akses baru.

**Satu hal yang MUST dicatat sebagai konsekuensi.** Butir menu "Purchase Order" dan "Receiving"
yang sudah ada mengarah ke layar yang **belum punya sumber data** (`FIN-CQ-07`). Audit memastikan
ini **celah implementasi, bukan celah desain**: `contracts/api-contract.md` bagian `B.1`-`B.5`
**sudah** memuat kelima endpoint `GET /` berpaging beserta query dan bentuk `PagedResult`-nya,
seluruhnya berlabel `Rencana (belum tersedia)`. Yang belum ada adalah kodenya, dan komentar
controller sendiri menyebut gap itu eksplisit.

Karena itu **tidak ada endpoint baru yang dirancang di sini.** Urutan penutupannya:

| Urutan | Pekerjaan | Sudah dikontrak? |
|---:|---|---|
| 1 | Bangun kelima `GET /` berpaging sesuai `api-contract.md` `B.1`-`B.5` | **Ya** — `Rencana (belum tersedia)` |
| 2 | Bangun layar Purchasing yang memakainya | Ya — `03-frontend-architecture.md` bagian 12.1 |
| 3 | Selaraskan butir menu (`FIN-DES-060`) | Ya — bagian 15 berkas frontend |

Menyelaraskan menu lebih dulu tanpa langkah 1 dan 2 hanya memindahkan butir yang tetap tidak dapat
menampilkan data. Ketiganya **MUST** dijadwalkan sebagai satu rangkaian di
`/plan-module-delivery`, bukan tiga task yang berdiri sendiri.

## F.2 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan |
|---|---|
| Nilai simbolis non-nol untuk kedua kode penanda | Ditolak owner (`FIN-DEC-075`). Nilai palsu di buku besar lebih berbahaya daripada baris `PENDING` yang menunggu gerbang — angka yang salah terbaca sebagai fakta oleh siapa pun yang tidak tahu konteksnya |
| Jalur cadangan bila Accounting menolak perluasan validasi | Merancang dua bentuk sekaligus berarti salah satunya pasti dibuang, dan yang dibuang tetap meninggalkan jejak di kontrak. Bila ditolak, itu amendment tersendiri |
| Endpoint `GET /` baru untuk rumpun Purchasing | **Sudah ada di `api-contract.md` `B.1`-`B.5`**. Menambahkannya lagi akan menghasilkan dua definisi untuk satu endpoint |
| Mengubah `FIN-DEC-060` mengikuti menu yang sudah dibangun | Ditolak owner (`FIN-DEC-076`). Implementasi yang mendahului keputusan tidak membatalkan keputusan itu |
| Merancang ulang `FIN-DES-053`/`054`/`056` | Ketiganya sudah benar; yang kurang hanya pengakuan owner, dan itu sudah diberikan |

---

# AMENDMENT REVISI 8 — Pemetaan Payung-ke-Granular FIN-CQ-08 dan Strategi Migrasi Peran

| Field | Nilai |
|---|---|
| Keputusan arsitektur | `FIN-DES-061`, `FIN-DES-062`, `FIN-DES-063` — `approved` |
| Keputusan bisnis yang diturunkan | `FIN-DEC-078`, `FIN-DEC-079` (`approved` 28 September 2026 oleh Yasmin) |
| Tanggal | 28 September 2026 |
| Masalah teknis yang diselesaikan | `FIN-CQ-08` (Penyelarasan 6 controller legacy), `FIN-CAP-043` (Audit kapabilitas controller), `FIN-OQ-036` (Granularitas hak akses butir menu) |
| Kontrak acuan | `contracts/permission-audit-matrix.md` (`FIN-PERM-1.3`, Bagian D) |

Amendment ini menetapkan arsitektur backend untuk menyelesaikan inkonsistensi nama resource otorisasi antara kode legacy dan kontrak kanonikal, mendefinisikan mekanisme ekspansi hak akses payung ke granular pada sistem otorisasi peran, serta merumuskan strategi migrasi data peran database yang aman dan teruji.

---

### FIN-DES-061 — Resource Payung Finance.AP dan Finance.AR serta Aturan Ekspansi Seeder Peran

Menurunkan `FIN-DEC-079` dan `FIN-PERM-1.3`.

#### 1. Masalah Arsitektur
Frontend mengelola menu navigasi sidebar (`corporateFinance.js`) dengan menggunakan dua resource tingkat payung: `Finance.AP` untuk seluruh alur kerja Hutang/Pengadaan, dan `Finance.AR` untuk alur kerja Piutang/Penerimaan. Sementara itu, backend ASP.NET Core menuntut evaluasi hak akses di tingkat granular pada masing-masing endpoint (`[AccessPermission("FinancePurchaseOrder", "Read")]`, `[AccessPermission("FinancePayment", "Read")]`, dst.). Bila otorisasi backend hanya mengenal resource granular tanpa jembatan dari payung, pengguna yang memegang hak payung akan melihat menu di frontend namun mengalami galat `403 Forbidden` saat memanggil API backend.

#### 2. Keputusan Arsitektur
1. `Finance.AP` dan `Finance.AR` secara resmi diakui dan didaftarkan sebagai **Group-Level Umbrella Resources** di dalam sistem otorisasi backend.
2. Mekanisme ekspansi peran diimplementasikan pada generator seeder peran (`AccessMenuSeeder`) atau layanan otorisasi peran runtime. Saat sebuah peran (*Role*) diberikan hak pada resource payung, sistem secara otomatis mengekspansi dan mendaftarkan seluruh resource granular terkait:
   - **Payung `Finance.AP`** diekspansi ke 9 resource granular: `FinancePayment`, `FinanceSupplierPayable`, `FinanceMedicalServicePayable`, `FinancePurchaseOrder`, `FinanceGoodsReceipt`, `FinanceInvoiceExchange`, `FinancePurchasingInvoice`, `FinanceSupplierReturn`, dan `FinancePurchasingReport`.
   - **Payung `Finance.AR`** diekspansi ke 4 resource granular: `FinanceReceivable`, `FinanceReceipt`, `FinanceReceivableInvoiceBatch`, dan `FinanceBillingIntake`.
3. Aturan pewarisan aksi payung ke granular:
   - Aksi `View` pada payung menghasilkan aksi `Read` pada seluruh resource granular di kelompoknya.
   - Aksi `Operate` pada payung menghasilkan aksi pembuat transaksi (*Maker*): `Create`, `Update`, `Submit`, `Allocate`, `RequestAdjustment`, `RequestWriteOff`, `Consume`.
   - Aksi `Approve` pada payung menghasilkan aksi pengesahan (*Checker*): `Approve`, `Confirm`, `MarkPaid`, `ApproveAdjustment`, `ApproveWriteOff`, `Reverse`, `Cancel`.

#### 3. Konsekuensi
- **Frontend tidak perlu diubah sedikit pun:** Filter menu sidebar yang sudah memakai `Finance.AP` dan `Finance.AR` tetap sah dan berfungsi penuh.
- Masalah `FIN-OQ-036` tertutup secara arsitektural: staf rumah sakit yang berhak melihat menu dijamin memiliki izin yang sesuai saat memanggil API granular.
- Setiap penambahan resource granular baru di masa depan wajib didaftarkan pada matriks ekspansi ini.

---

### FIN-DES-062 — Penyelarasan Nama Resource 6 Controller Legacy Mengikuti Kontrak FIN-PERM-1.3

Menurunkan `FIN-DEC-078`.

#### 1. Masalah Arsitektur
Enam controller Finance awal menggunakan string nama pendek tanpa awalan `Finance` pada atribut `[AccessPermission]`:
- `FinancePaymentsController` menggunakan `"Payment"`
- `FinanceReceiptsController` menggunakan `"Receipt"`
- `FinanceReceivablesController` menggunakan `"Receivable"`
- `FinanceSupplierPayablesController` menggunakan `"SupplierPayable"`
- `FinanceBillingIntakeController` menggunakan `"BillingIntake"`
- `FinanceAccountingEventsController` menggunakan `"AccountingEvents"` (jamak)

Hal ini menciptakan fragmentasi dengan 7 controller Purchasing baru yang sudah menggunakan awalan `"Finance"` (`FinancePurchaseOrdersController`, dst.) dan menyimpang dari kontrak `permission-audit-matrix.md`.

#### 2. Keputusan Arsitektur
Kode backend diselaraskan mengikuti kontrak (`FIN-DEC-078`). Implementer wajib mengubah nilai parameter resource pada seluruh atribut `[AccessPermission]` di keenam controller tersebut menjadi nama kanonikal berawalan `"Finance"`:
1. `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs`: seluruh string `"Payment"` diganti menjadi `"FinancePayment"`.
2. `Areas/Corporate/FinanceManagement/Collection/Controllers/FinanceReceiptsController.cs`: seluruh string `"Receipt"` diganti menjadi `"FinanceReceipt"`.
3. `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivablesController.cs`: seluruh string `"Receivable"` diganti menjadi `"FinanceReceivable"`.
4. `Areas/Corporate/FinanceManagement/Payable/Controllers/FinanceSupplierPayablesController.cs`: seluruh string `"SupplierPayable"` diganti menjadi `"FinanceSupplierPayable"`.
5. `Areas/Corporate/FinanceManagement/BillingIntake/Controllers/FinanceBillingIntakeController.cs`: seluruh string `"BillingIntake"` diganti menjadi `"FinanceBillingIntake"`.
6. `Areas/Corporate/FinanceManagement/AccountingIntegration/Controllers/FinanceAccountingEventsController.cs`: string `"AccountingEvents"` diganti menjadi `"FinanceAccountingEvent"` (bentuk tunggal).

#### 3. Konsekuensi & Acceptance Criteria
- Nol string nama pendek tersisa di atribut `[AccessPermission]` modul Finance.
- Arsitektur otorisasi controller menjadi seragam, bersih, dan mematuhi konvensi penamaan enterprise Quilvian.

---

### FIN-DES-063 — Strategi Migrasi Data Peran Database SysRolePermissions dan Idempotensi Eksekusi

Menurunkan `FIN-DEC-078`.

#### 1. Masalah Arsitektur
Mengubah nama resource di kode C# tanpa memperbarui tabel izin peran di database akan menyebabkan seluruh pengguna di lingkungan yang sudah berjalan kehilangan akses secara mendadak (`403 Forbidden`). Oleh karena itu, perubahan kode wajib digabungkan dengan skrip migrasi data yang aman dan deterministik.

#### 2. Keputusan Arsitektur
1. Strategi migrasi data peran dirancang menggunakan skrip SQL idempotent yang memperbarui kolom `ResourceName` pada tabel perizinan peran (`SysRolePermissions`):
   ```sql
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinancePayment' WHERE "ResourceName" = 'Payment';
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinanceReceipt' WHERE "ResourceName" = 'Receipt';
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinanceReceivable' WHERE "ResourceName" = 'Receivable';
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinanceSupplierPayable' WHERE "ResourceName" = 'SupplierPayable';
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinanceBillingIntake' WHERE "ResourceName" = 'BillingIntake';
   UPDATE "SysRolePermissions" SET "ResourceName" = 'FinanceAccountingEvent' WHERE "ResourceName" = 'AccountingEvents';
   ```
2. Skrip dibungkus dalam blok transaksi database eksplisit (`BEGIN TRANSACTION ... COMMIT;`) untuk menjamin sifat *all-or-nothing*.
3. Idempotensi: Klausa `WHERE "ResourceName" = '<NamaLama>'` menjamin bahwa skrip aman dijalankan berulang kali tanpa mengubah baris yang sudah termigrasi atau baris lain di luar modul Finance.
4. Rencana Rollback: Jika rilis backend dibatalkan, skrip pembalik simetris disediakan untuk mengembalikan nama kanonikal ke nama pendek sebelum aplikasi versi lama diaktifkan kembali.

#### 3. Batasan Keselamatan Database
Sesuai piagam tata kelola Quilvian (`AGENTS.md`), pass desain ini **hanya menetapkan rancangan skrip**. Wewenang untuk mengeksekusi skrip migrasi database pada lingkungan kerja tetap memerlukan otorisasi implementasi terpisah dan tidak boleh dijalankan otomatis oleh agen.

---

## G.2 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan penolakan |
|---|---|
| Mengubah filter menu sidebar frontend ke nama resource granular | Ditolak oleh owner (`FIN-DEC-079`). Mengubah frontend ke belasan nama granular akan memecah kesatuan menu dan membebani pengelolaan hak akses; pendekatan payung lebih bersih dan stabil |
| Membuat tabel database baru untuk relasi payung-ke-granular | Terlalu rumit dan menambah beban query (*overhead*). Pemetaan payung bersifat deklaratif dan cukup diselesaikan pada level seeder peran saat inisialisasi data |
| Mengeksekusi migrasi database atau mengubah source code aplikasi di pass ini | Melanggar batas kewenangan skill desain (`design-business-module`); eksekusi kode dan migrasi data adalah ranah `build-module-backend` setelah task disetujui |
| Membiarkan nama pendek pada controller lama | Ditolak oleh owner (`FIN-DEC-078`). Membiarkan nama pendek mempertahankan utang teknis dan inkonsistensi sistem otorisasi |

---

# AMENDMENT REVISI 9 — Arti tunggal mutasi `RELEASE` dan pemicu pembalikan pemakaian uang muka

| Field | Nilai |
|---|---|
| Revisi blueprint | 9 |
| Contract version | `FIN-INTEGRATION-1.6` (peta pemicu), `FIN-VAL-1.5` (`FIN-VAL-144`..`146`), `FIN-TEST-1.6` (bagian F) |
| Keputusan arsitektur | `FIN-DES-064`, `FIN-DES-065` — **`approved`** (disahkan Yasmin via Amendment Pass 29 September 2026: `FIN-DEC-080`, `FIN-DEC-081`) |
| Keputusan bisnis yang diturunkan | `FIN-DEC-063`, `FIN-DEC-077`, `FIN-DEC-080`, `FIN-DEC-081`; `BKC-DEC-128`..`131` |
| Yang dikoreksi | `FIN-DES-035` dan `FIN-DES-057`, beserta `FIN-DEC-041` (butir `RELEASE` dicabut) |
| Open question baru | `FIN-OQ-037` — permintaan penanda eksplisit kepada owner Billing (`evidence/19`) |
| Source SHA saat pemeriksaan | Backend `7811c048` (bergerak dari `cba60cb0`, dua commit) |
| Tabel baru | **Nol.** Kolom baru: **nol.** Migration: **nol.** Endpoint baru: **nol** |

## H.1 Mengapa amendment ini ada

`BE-FIN-047` tidak dapat direncanakan karena pemicunya tidak jelas. Pass perencanaan roadmap
29 September 2026 mencatatnya sebagai blocker dan menyerahkannya ke pass desain ini.

Pemeriksaan langsung ke source pada `7811c048` menemukan sesuatu yang **lebih tajam** daripada
dugaan pass perencanaan itu. Dugaannya: satu `MovementType = RELEASE` membawa dua arti sehingga
Finance perlu membedakannya. Kenyataannya: **`RELEASE` hari ini hanya punya satu penulis, dan
blueprint memetakannya ke kode kejadian yang salah.**

### Peta lengkap penulis `BilDepositMovement` pada `7811c048`

| # | Berkas dan baris | `MovementType` | `ReversesMovementId` | Arti bisnis sebenarnya |
|---:|---|---|---|---|
| 1 | `BillingDepositService.cs:329` | `TOP_UP` | — | Pasien menitip uang muka lewat kasir |
| 2 | `BillingSettlementService.cs:819` | `TOP_UP` | — | Top-up lahir dari tender yang `SUCCEEDED` |
| 3 | `BillingAllocationService.cs:169` | `ALLOCATION` | — | Uang muka dipakai melunasi tagihan |
| 4 | `BillingDepositService.cs:468` | `REVERSAL` | terisi, menunjuk `TOP_UP` | Pembalikan top-up manual |
| 5 | `BillingSettlementService.cs:974` | `REVERSAL` | terisi, menunjuk `TOP_UP` | Pembalikan tender top-up (`BKC-DEC-128`) |
| 6 | `BillingSettlementService.cs:949` | **`RELEASE`** | **tidak diisi** | **Pembatalan alokasi tagihan secara LIFO** (`BKC-DEC-131`) |

**Tidak ada penulis `RELEASE` untuk pengembalian uang muka tunai kepada pasien.**
`BillingDepositService` hanya punya dua operasi tulis — `TopUpAsync` dan `ReverseTopUpAsync` — dan
tidak ada operasi refund deposit sama sekali.

### Akibatnya bagi dua keputusan yang sudah `approved`

| Yang tertulis | Yang sebenarnya terjadi | Akibat bila dibangun apa adanya |
|---|---|---|
| `FIN-DES-035`/`FIN-DEC-041`: `RELEASE` menerbitkan `PENGEMBALIAN-UANG-MUKA`, debit Uang Muka Pasien, kredit **Kas** | Pada pembatalan alokasi LIFO **tidak ada kas yang bergerak**. Saldo deposit justru **naik kembali**, dan tagihan yang tadinya lunas kembali terbuka | Buku besar mencatat kas keluar untuk uang yang masih ada di saldo deposit pasien. Kas di buku besar menjadi lebih kecil daripada kas sebenarnya, dan rekonsiliasi toleransi nol Accounting (`ACC-DEC-076`) gagal tanpa sebab yang terlihat |
| `FIN-DES-057`: pemicu `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` adalah mutasi `REVERSAL` atas `ALLOCATION` | Billing **tidak pernah** menulis `REVERSAL` atas `ALLOCATION`. Yang ditulis untuk pembatalan alokasi adalah `RELEASE` | Kode itu tidak pernah menemukan baris untuk dikirim. Pembatalan alokasi uang muka tidak pernah sampai ke buku besar, dan piutang yang terbuka kembali tidak pernah diakui |

Keduanya **bertemu pada satu fakta yang sama**: mutasi `RELEASE` versi `BKC-DEC-131`. Satu kode
memetakannya ke tempat yang salah, satu kode lagi menunggu pemicu yang tidak akan pernah datang.

**Contoh berangka.** Pasien menitip uang muka Rp 20.000.000 lewat kartu, lalu uang muka itu dipakai
melunasi tagihan Rp 32.000.000 — sisa piutang Rp 12.000.000. Kartunya kemudian ditarik penerbit,
sehingga tendernya dibalik.

| Langkah Billing | Mutasi yang ditulis | Yang seharusnya diakui buku besar |
|---|---|---|
| Alokasi ke tagihan dibatalkan LIFO | `RELEASE` Rp 20.000.000 | Debit Piutang Rp 20.000.000, kredit Uang Muka Pasien — tagihan kembali terbuka |
| Top-up ditarik | `REVERSAL` Rp 20.000.000 | Debit Uang Muka Pasien Rp 20.000.000, kredit Kas — uangnya memang tidak pernah jadi diterima |
| **Hasil bersih** | — | **Debit Piutang, kredit Kas** — persis yang diminta Accounting pada `evidence/14` bagian 7.1 |

Bila mutasi `RELEASE` dikirim sebagai `PENGEMBALIAN-UANG-MUKA` seperti tertulis hari ini, hasil
bersihnya menjadi **kredit Kas dua kali** Rp 40.000.000 untuk uang Rp 20.000.000 yang tidak pernah
masuk, dan piutang Rp 20.000.000 tidak pernah terbuka kembali.

## H.2 Bounded context, ownership, dan batas transaksi — tidak ada yang berubah

| Hal | Ketentuan |
|---|---|
| Pemilik `BilDepositMovement` | Billing. Finance **hanya membaca** — `FIN-OOS-001`..`004` tetap berlaku penuh |
| Pemilik nama kode kejadian | Accounting meratifikasi namanya; Finance yang menerbitkan barisnya |
| Batas transaksi | Tidak berubah. Baris intake dan baris kejadian tetap ditulis dalam satu transaksi dengan pembacaan faktanya, pola `FIN-DES-017` |
| Aggregate yang disentuh | Nol. Amendment ini tidak menambah entity, kolom, maupun tabel |

## H.3 Keputusan arsitektur baru

### FIN-DES-064 — Mutasi `RELEASE` dipetakan ke pembalikan pemakaian, bukan ke pengembalian kas

Menurunkan `FIN-DEC-063`, `FIN-DEC-077`, dan `FIN-DEC-080` (**`approved`**, 29 September 2026), dan **mengoreksi** `FIN-DES-035`, `FIN-DEC-041`, beserta dua baris
katalog `E.5`.

| Hal | Ketentuan |
|---|---|
| Kode untuk mutasi `RELEASE` | **`PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`** — debit Piutang, kredit Uang Muka Pasien |
| Kode yang **dicabut** untuk mutasi `RELEASE` | `PENGEMBALIAN-UANG-MUKA`. Ia **tidak mati** — pemicunya yang benar tetap `BilRefundCase` berstatus `EXECUTED` (`FIN-DES-056`), jalur yang memang mengeluarkan kas |
| `SourceTransactionId` | `BilDepositMovement.Id` |
| `Amount` | `Amount` mutasi `RELEASE` — jumlah alokasi yang dibatalkan, selalu positif |
| `SourceVersion` | Dipatok `"1"` — satu mutasi adalah satu fakta yang tidak pernah berulang |
| `AccountingDate` | Tanggal `OccurredAt` mutasi |
| Pasangannya | Mutasi `REVERSAL` yang lahir dalam transaksi Billing yang sama menerbitkan `PEMBALIKAN-PENERIMAAN-UANG-MUKA` (`BE-FIN-046`, tidak berubah) |

**Kenapa arah koreksinya begini, bukan sebaliknya.** Yang menentukan lawan jurnal adalah
**pergerakan uang**, bukan nama `MovementType`. Pada mutasi `RELEASE` versi `BKC-DEC-131` tidak ada
kas yang bergerak sama sekali — saldo deposit naik dan tagihan terbuka kembali. Itu persis definisi
`PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` yang sudah diratifikasi Accounting. Memaksanya menjadi
`PENGEMBALIAN-UANG-MUKA` berarti menulis kas keluar yang tidak pernah terjadi.

### FIN-DES-065 — Syarat pembeda, dan perilaku *fail-closed* selama artinya belum tunggal

Menurunkan `FIN-DEC-081` (**`approved`**, 29 September 2026). Surat evidence resmi ke Billing diterbitkan via `evidence/19-permintaan-penanda-eksplisit-mutasi-release-ke-billing.md` (`FIN-OQ-037`).

`FIN-DES-064` benar untuk mutasi `RELEASE` **sebagaimana ditulis Billing hari ini**. Risikonya: nama
`RELEASE` sendiri masih bermakna ganda di sisi Billing, sehingga penulis berikutnya dapat
memakainya untuk pengembalian kas tanpa Finance mengetahuinya.

Bukti bahwa maknanya memang masih ganda di Billing: `BillingDepositService.cs:176` menjumlahkan
seluruh mutasi `RELEASE` sebagai **`totalRefunded`** — "dana yang dikembalikan". Sesudah
`BKC-DEC-131`, angka itu ikut memuat pembatalan alokasi, padahal uangnya masih ada di saldo
deposit. **Ini temuan milik Billing**, dilaporkan apa adanya dan **MUST NOT** diperbaiki dari
Finance.

| Keadaan mutasi `RELEASE` | Yang dilakukan Finance | Alasan |
|---|---|---|
| Ada mutasi `REVERSAL` dengan `SettlementId` yang sama | Terbitkan `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` | Inilah tanda pasti pembatalan alokasi LIFO: `BKC-DEC-131` selalu menulis keduanya dalam satu transaksi dengan `SettlementId` yang sama |
| Tidak ada mutasi `REVERSAL` yang bersesuaian | Baris intake `ERROR` menunjuk `FIN-OQ-037`, **nol kejadian** | Artinya mutasi itu lahir dari jalur yang belum dikenal Finance. Menebak lawan jurnalnya berarti memilih antara kas dan piutang tanpa dasar — persis kesalahan yang dicegah amendment ini |

**Kenapa *fail-closed*, bukan menebak.** Kedua kemungkinan lawan jurnalnya berbeda pada akun yang
paling sensitif: kas. Salah menebak berarti kas di buku besar bergerak untuk uang yang tidak
bergerak, dan itu baru ketahuan saat rekonsiliasi tutup bulan gagal. Baris `ERROR` membuatnya
terlihat pada hari pertama, di layar pantauan yang sudah direncanakan `FE-FIN-007`.

**Yang diminta dari owner Billing (`FIN-OQ-037`).** Satu dari dua, pilihan ada pada Billing:

| Opsi | Isi | Akibat bagi Finance |
|---|---|---|
| A — penanda eksplisit *(direkomendasikan)* | Mutasi `RELEASE` versi pembatalan alokasi mengisi `ReversesMovementId` menunjuk mutasi `ALLOCATION` yang dibatalkan | Pembedaannya menjadi langsung dan tidak bergantung korelasi `SettlementId`. Kolomnya **sudah ada**, jadi nol perubahan skema di kedua modul |
| B — `MovementType` tersendiri | Nilai baru, misalnya `ALLOCATION_CANCELLED` | Paling bersih secara makna, tetapi menyentuh check constraint dan setiap pembaca `MovementType` lain di Billing, termasuk perhitungan `totalRefunded` |

Sampai salah satunya turun, aturan pada tabel di atas berlaku apa adanya. Permintaan ini **MUST**
dikirim sebagai surat evidence tersendiri kepada owner Billing — bukan diselundupkan ke surat
Accounting, karena pemiliknya berbeda. Pola yang sama dengan `FIN-OQ-034`/`evidence/17`.

## H.4 Peta kode kejadian — tiga baris yang berubah

| Kode | Pemicu **sebelum** amendment ini | Pemicu **sesudah** | Keadaan |
|---|---|---|---|
| `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` | Mutasi `REVERSAL` atas `ALLOCATION` — **tidak pernah ada** | Mutasi `RELEASE` yang berpasangan dengan `REVERSAL` ber-`SettlementId` sama | Pemicunya **kini ada**; `BE-FIN-047` dapat direncanakan |
| `PENGEMBALIAN-UANG-MUKA` | `BilRefundCase` `EXECUTED` **atau** mutasi `RELEASE` | `BilRefundCase` `EXECUTED` saja | Cakupan **dipersempit**; kode tetap hidup |
| `PEMBALIKAN-PENERIMAAN-UANG-MUKA` | Mutasi `REVERSAL` atas `TOP_UP` | **Tidak berubah** | Tetap seperti rancangan `BE-FIN-046` |

## H.5 Status model, migration, dan data master

| Hal | Isi |
|---|---|
| Status model | **Nol perubahan.** Tidak ada entity, kolom, index, constraint, maupun `DeleteBehavior` yang bergerak |
| Rencana migration | **Nol migration.** Amendment ini murni pemetaan pemicu kejadian |
| Rencana data master awal | **Nol tambahan.** Tidak ada tabel master yang disentuh |
| Perubahan perilaku pada kode yang sudah berjalan | **Nol.** `FinanceBillingIntakeService` belum pernah memiliki jalur mutasi `RELEASE` — jalur itu baru lahir bersama `BE-FIN-025`, sehingga koreksi ini tiba **sebelum** kodenya ditulis, bukan sesudah |

Butir terakhir adalah alasan amendment ini murah: `BE-FIN-025` belum dikerjakan. Bila koreksi ini
datang setelahnya, ia akan menjadi perubahan perilaku pada kode berjalan beserta pembetulan baris
outbox yang sudah terbit.

## H.6 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan penolakan |
|---|---|
| Menebak arti mutasi `RELEASE` dari kolom `Reason` | `Reason` adalah teks bebas 500 karakter yang ditulis manusia. Menjadikannya kunci logika akuntansi berarti satu perubahan kalimat di Billing mengubah lawan jurnal di buku besar |
| Memperbaiki perhitungan `totalRefunded` milik Billing | Melanggar `FIN-OOS-001`..`004`. Dilaporkan sebagai temuan kepada owner Billing, bukan diperbaiki dari Finance |
| Menulis mutasi pembalik sendiri agar pemicunya "ada" | Finance tidak pernah menulis ke tabel `Bil*`. Itu pula yang sudah ditolak `FIN-DES-057` sejak awal |
| Kode kejadian baru untuk pembatalan alokasi | Tidak perlu. `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` sudah diratifikasi Accounting dengan lawan jurnal yang persis cocok; yang salah hanya pemicunya |
| Mencabut `PENGEMBALIAN-UANG-MUKA` sepenuhnya | Pemicunya yang benar tetap ada lewat `BilRefundCase` `EXECUTED` (`FIN-DES-056`). Mencabutnya akan menghilangkan satu-satunya kode untuk refund kas yang nyata |

---

# AMENDMENT REVISI 11 — Mekanisme resource payung hak akses (`FIN-DEC-082`, `FIN-DEC-083`)

| Field | Nilai |
|---|---|
| Pemicu | `/grill-me` Amendment pass 29 September 2026 (`FIN-DEC-082`, `FIN-DEC-083`), yang sendiri dipicu temuan implementasi `BE-FIN-042` bagian 7 |
| Keputusan yang diturunkan | `FIN-DEC-082` (payung memakai nama baru; controller V2 tidak disentuh), `FIN-DEC-083` (ekspansi materialized saat grant diberikan admin) |
| Keputusan arsitektur baru | `FIN-DES-066`..`FIN-DES-069` — seluruhnya **`draft`**, belum disetujui owner |
| Dampak skema | **NOL** tabel baru, **NOL** kolom baru, **NOL** migration |
| Dampak lintas modul | **ADA.** Titik tulis mekanismenya berada di area `Administrator` (`RoleAccessController`), milik rumpun `platform-authorization` — bukan milik Finance. Lihat `I.6` |
| Status gerbang | Satu gerbang terbuka: `FIN-OQ-038` (lihat `I.5`) menahan implementasi mekanisme ekspansi, **tidak** menahan `BE-FIN-042` D.5/D.6.1 yang sudah selesai |

## I.1 Apa yang diperiksa pada source, dan apa yang ternyata berbeda dari dugaan

Impact scan read-only dijalankan pada backend `7811c048` (**tidak bergerak** dari manifest) dan
frontend `a31da3c21` (**bergerak** dari `49b59cfaa`). Pemindaian dibatasi pada area terdampak:
jalur penulisan `SysAccessPolicy`, registry hak akses, dan penyaring menu frontend.

| # | Dugaan yang dipakai `FIN-DEC-079`/`FIN-DES-061`..`063` | Kenyataan pada source | Akibat |
|---:|---|---|---|
| 1 | `Finance.AP`/`Finance.AR` adalah nama bebas yang belum dipakai siapa pun | Dipakai `FinanceApController` dan `FinanceArController` (V2, berjalan) | Sudah dijawab `FIN-DEC-082` |
| 2 | Seeder peran dapat mendistribusikan izin granular | `AccessMenuSeeder` **tidak pernah** menulis `SysAccessPolicy`; ia hanya mengelola tiga tabel registry | Sudah dijawab `FIN-DEC-083` — titik tulis pindah ke layar Akses Role |
| 3 | Filter menu frontend memakai payung untuk menjaga butir menu **Purchasing** | Butir menu yang dijaga `Finance.AP`/`Finance.AR` seluruhnya menunjuk rute **V2** (`/finance/payable*`, `/finance/receivable*`) dengan aksi `View`/`Payment`/`Report` — yaitu aksi milik controller V2 itu sendiri. Butir menu Purchasing ("Pembelian") **belum ada sama sekali**; ia baru akan dibuat `FE-FIN-008`..`014` | Premis `FIN-OQ-036` keliru — lihat `I.4` dan `FIN-DES-069` |
| 4 | Berkas penyaring menu bernama `src/utils/menu-sidebar/corporateFinance.js` | Berkas itu **tidak ada**. Penyaringan ada di `src/utils/menu-sidebar/menu-items.jsx` (deklarasi `requiredPermission`) dan `src/utils/menu-sidebar/permission/filter-menu-items-by-permission.jsx` (fungsi penyaringnya) | `FIN-CQ-10`, dokumen dikoreksi |
| 5 | — (tidak pernah diperiksa sebelumnya) | Dua butir menu dijaga aksi yang **tidak pernah terdaftar**: `Finance.AR : Report` dan `Finance.AP : Report`. Kedua controller V2 hanya mendeklarasikan `View`, `Payment` (AP) dan `View`, `Payment`, `Create` (AR); endpoint `/report` keduanya justru dijaga `View` | `FIN-CQ-09` — dua butir menu mati permanen, lihat `I.4` |

**Temuan 5 dijelaskan lebih jauh.** Registry hanya memuat pasangan yang ditemukan dari atribut
source. Karena `Report` tidak pernah dideklarasikan, ia tidak pernah menjadi baris
`SysActionAccess`, sehingga tidak dapat dicentang admin, tidak pernah masuk `SysAccessPolicy`, dan
tidak pernah muncul pada daftar izin efektif. Penyaring menu bersifat *fail-closed* — hanya `true`
yang menampilkan — sehingga butir "Report AR" dan "Report AP" **tersembunyi bagi semua orang,
termasuk SuperAdmin**. Endpoint laporannya sendiri sehat dan dapat dipanggil pemegang `View`; yang
rusak hanya jalan masuk menunya.

## I.2 Tabel kepemilikan data — perubahan

Nol kelompok data baru. Nol pemilik berubah. Nol tabel dibuat ulang.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini | Perubahan amendment ini |
|---|---|:---:|---|---|
| Registry kemampuan (`SysApplicationModule`, `SysControllerAccess`, `SysActionAccess`) | **Platform** (`platform-authorization`) | Ya — baca, dan bertambah baris lewat pemindaian atribut | **Tidak** | Bertambah satu resource payung per kelompok beserta aksinya, lewat mekanisme pendaftaran yang sudah ada |
| Kebijakan hak akses (`SysAccessPolicy`) | **Platform** (`platform-authorization`) | Ya — **ditulis** oleh mekanisme ekspansi | **Tidak** | Nol kolom baru; bertambah baris hasil materialisasi |
| Peta payung ke granular | **Finance** (isi petanya), **Platform** (mekanismenya) | Ya | Tidak — `contracts/permission-audit-matrix.md` D.3 tetap satu-satunya sumber kebenaran isinya | Bentuk teknisnya ditetapkan `FIN-DES-068` |

## I.3 Keputusan arsitektur baru

### FIN-DES-066 — Resource payung wajib punya pembawa yang terdaftar, dan hari ini platform belum bisa menampungnya

Menurunkan `FIN-DEC-082`. Nama final yang dirancang: **`Finance.AP.Umbrella`** dan
**`Finance.AR.Umbrella`**, dengan tiga aksi `View`, `Operate`, `Approve` (`AccessType` berturut-turut
`Read`, `Create`, `Update`, supaya dapat dicentang pada layar Akses Role).

**Kendala mekanis yang ditemukan, dan ia menentukan bentuk seluruh desain ini.** Sebuah pasangan
`(resource, action)` hanya dapat diberikan admin bila ia **terdaftar** di registry. Registry disusun
`PermissionRegistryDescriptor` dari dua sumber, dan **hanya** dua: (a) pemindaian atribut
`[AccessController]`/`[AccessAction]` pada controller nyata, dan (b) `[assembly:
AccessExplicitPermission(...)]` — "hak akses penanda" untuk kewenangan yang tidak menempel pada
endpoint mana pun. Jalur (b) **tidak dapat dipakai membuat resource baru**: dokumentasi atributnya
menyatakan `ResourceName` wajib menunjuk resource yang sudah terdaftar dari pemindaian endpoint pada
modul yang sama, dan penanda yang menunjuk resource tak dikenal **ditolak keras** saat registry
disusun.

Konsekuensinya lugas: **resource payung yang tidak memiliki satu pun endpoint tidak dapat
didaftarkan dengan mekanisme platform hari ini.** Ini bukan pilihan gaya yang bisa disiasati desain
Finance; ini batas kemampuan platform yang nyata.

Dua jalan keluar yang sah, dan keduanya **bukan wewenang Finance untuk memilih sendiri** karena
salah satunya mengubah mekanisme milik modul lain:

| Jalan keluar | Bentuk | Konsekuensi |
|---|---|---|
| **(C) Pembawa milik Finance** | Satu controller Finance baru yang memiliki resource payung, dengan satu endpoint nyata sebagai pembawanya, ditambah dua aksi penanda lewat `[assembly: AccessExplicitPermission]` untuk tier yang tidak punya endpoint | Seluruhnya di dalam wewenang Finance. Harganya: satu endpoint yang keberadaannya sebagian besar untuk membawa resource — dan endpoint itu **MUST** punya kegunaan nyata bagi pemegangnya, bukan sekadar hiasan, kalau tidak ia melanggar prinsip "jangan membuat permukaan teknis tanpa kebutuhan" |
| **(D) Perluasan platform** | `platform-authorization` memperluas jalur penanda supaya dapat mendeklarasikan resource tanpa endpoint (*virtual resource*), dengan opt-in eksplisit | Bentuk yang paling jujur: kebutuhan "resource yang dapat diberikan tetapi tidak dijaga endpoint" memang belum dapat diungkapkan platform. Dapat dipakai ulang modul lain. Harganya: menyentuh mekanisme milik modul lain, **MUST** disetujui Security Owner dan pemilik `platform-authorization` |

Pilihan di antara keduanya dicatat sebagai `FIN-OQ-038` (`I.5`). Sampai ia dijawab, mekanisme
ekspansi **MUST NOT** diimplementasikan — bukan karena petanya belum jelas, melainkan karena
pembawa resource-nya belum ada.

### FIN-DES-067 — Titik tulis materialisasi: `ApplyPoliciesAsync`, sebelum gerbang validasi, di dalam transaksi yang sudah ada

Menurunkan `FIN-DEC-083`. Seluruh penulisan `SysAccessPolicy` di aplikasi ini bermuara pada **satu**
method: `RoleAccessController.ApplyPoliciesAsync`. Dua endpoint memakainya —
`POST /role-access/policies` (simpan) dan `POST /role-access/policies/copy` (salin dari role lain) —
sehingga menyisipkan ekspansi di sana mencakup kedua jalur sekaligus tanpa duplikasi.

Urutan yang dirancang:

```mermaid
flowchart TD
    A["Permintaan simpan: daftar pasangan Controller dan Action"] --> B["Deduplikasi permintaan"]
    B --> C{"Ada pasangan payung di dalam permintaan?"}
    C -- tidak --> E
    C -- ya --> D["EKSPANSI: tambahkan pasangan granular yang dicakup tier payung itu"]
    D --> E["Gerbang validasi registry yang SUDAH ADA: aktif, terlihat, bukan system-only, tipe CRUD"]
    E --> F["Transaksi dibuka"]
    F --> G{"overwriteTarget?"}
    G -- ya --> H["Seluruh policy lama dinonaktifkan"]
    G -- tidak --> I
    H --> I["Upsert per pasangan, kunci alami Departemen-Posisi-Controller-Action"]
    I --> J["SaveChanges dan Commit"]
```

| Keputusan penempatan | Alasan |
|---|---|
| Ekspansi **sebelum** gerbang validasi | Baris hasil ekspansi diperlakukan sama ketatnya dengan baris yang dicentang admin. Bila satu identitas granular pada peta ternyata sudah pensiun/tersembunyi, permintaan **ditolak** — bukan diam-diam menghasilkan payung yang memberi lebih sedikit daripada yang tertulis di kontrak |
| Pesan penolakannya **menyebut identitas yang hilang** | Gerbang validasi yang sudah ada hanya berkata "Terdapat akses yang tidak valid". Untuk ekspansi, pesan itu tidak dapat ditindaklanjuti siapa pun. Ekspansi **MUST** menolak dengan menyebut pasangan mana yang tidak terselesaikan, mengikuti gaya gerbang `be-sec-003b-policy-expansion.sql` |
| Ekspansi **di dalam** transaksi yang sudah ada | Payung dan granularnya tersimpan atau batal bersama. Tidak ada keadaan setengah jadi tempat payung tercatat tetapi granularnya tidak |
| Idempoten tanpa kode tambahan | Upsert di langkah terakhir sudah berkunci alami (Departemen, Posisi, Controller, Action). Menjalankan ekspansi dua kali menghasilkan keadaan yang sama |
| Nol perubahan pada `HasAccessAsync` | Inilah inti `FIN-DEC-083`. Algoritma otorisasi yang dipakai **seluruh** modul aplikasi tidak disentuh sama sekali |

**Perilaku pencabutan, ditulis apa adanya karena inilah yang paling mudah disalahpahami.** Layar
Akses Role mengirim **seluruh** himpunan izin yang diinginkan untuk satu Departemen x Posisi, dan
`SavePolicies` memakai `overwriteTarget: true`. Sesudah materialisasi, baris granular ikut tampil
**tercentang** pada layar (karena layar membaca policy yang benar-benar ada). Akibatnya:

| Yang dilakukan admin | Yang terjadi | Sesuai `FIN-DEC-083`? |
|---|---|---|
| Mencentang payung lalu simpan | Payung + seluruh granular tercakup tersimpan | Ya |
| **Hanya** melepas centang payung lalu simpan | Granular **tetap ada** — ia masih tercentang di layar, jadi ikut terkirim ulang | Ya — "mencabut payung tidak otomatis mencabut granularnya" |
| Melepas centang payung **dan** granularnya lalu simpan | Keduanya hilang | Ya — inilah "langkah eksplisit terpisah" yang dimaksud keputusan |
| Menyalin dari role lain | Baris granular yang sudah termaterialisasi ikut tersalin apa adanya; ekspansi berjalan lagi dan menjadi no-op | Ya |

Perilaku itu **tidak perlu kode tambahan**: ia jatuh langsung dari semantik `overwriteTarget` yang
sudah ada. Yang **MUST** dijaga implementasi adalah tidak menambahkan cascade pencabutan otomatis,
karena itu justru melanggar `FIN-DEC-083`.

**Contoh berangka.** Departemen Keuangan x Posisi Staf AP diberi `Finance.AP.Umbrella : View` dan
`Operate`. Sesudah simpan, baris `SysAccessPolicy` yang tersimpan: 2 baris payung + seluruh pasangan
granular tier `View` (9 resource x aksi `Read`) + tier `Operate` (aksi maker pada 9 resource itu).
Staf itu kemudian dapat membuka layar Purchase Order, membuat draf PO, dan mengajukannya — tanpa
admin pernah mencentang sembilan resource satu per satu.

### FIN-DES-068 — Peta payung ke granular: satu berkas, dan kontrak sinkronisasinya dengan dokumen

Peta ditulis sebagai **satu daftar statis di satu berkas**, bukan tabel database dan bukan atribut
yang disebar ke 13 controller.

| Pilihan | Diterima? | Alasan |
|---|:---:|---|
| Satu berkas statis | **Ya** | Satu tempat untuk dibaca saat audit ("apa saja yang diberikan payung AP?" dijawab satu berkas), dan dapat di-*diff* langsung terhadap D.3 kontrak. Nol perubahan pada 13 controller, sehingga nol risiko merusak izin yang sudah berjalan |
| Tabel database yang dapat disunting admin | **Tidak** | Siapa pun yang dapat menyunting peta dapat menaikkan hak aksesnya sendiri. Peta eskalasi hak akses yang dapat disunting dari layar adalah permukaan serangan baru, bukan kenyamanan |
| Atribut pada tiap aksi di 13 controller | **Tidak** | Sekitar 55 baris atribut tersebar di 13 berkas; untuk menjawab satu pertanyaan audit, peninjau harus membuka 13 berkas. Kedekatan kalah penting dibanding auditabilitas untuk peta sekuriti |

Kontrak sinkronisasi yang mengikat, diturunkan dari peringatan `FIN-DEC-079` sendiri:

1. `contracts/permission-audit-matrix.md` D.3 tetap **satu-satunya sumber kebenaran** isi peta.
   Berkas kode adalah cerminannya, bukan saingannya.
2. Setiap resource granular baru di rumpun AP/AR **MUST** ditambahkan ke keduanya pada perubahan
   yang sama. Menambah ke salah satu saja adalah cacat yang **MUST** ditolak saat review.
3. Peta **MUST NOT** memuat resource di luar daftar D.3 — termasuk `Finance.AP`/`Finance.AR` milik
   controller V2, yang justru **tidak** dicakup payung mana pun (`FIN-DEC-082`).

### FIN-DES-069 — Butir menu memakai resource granular; payung murni alat pemberian massal

Menutup `FIN-OQ-036` dengan jawaban yang berpijak pada source, bukan pada premis yang keliru
(`I.1` temuan 3).

| Hal | Ketentuan |
|---|---|
| Butir menu "Pembelian" dan "Tagihan Gabungan Penjamin" yang akan dibangun `FE-FIN-008`..`014` | Dijaga resource **granular** yang sama persis dengan yang dituntut endpointnya — mis. butir "Purchase Order" dijaga `FinancePurchaseOrder : Read`, bukan payung |
| Butir menu V2 yang sudah ada (`/finance/payable*`, `/finance/receivable*`) | **Tidak disentuh.** Tetap dijaga `Finance.AP`/`Finance.AR` milik controller V2 — konsisten dengan endpoint yang dipanggilnya, dan konsisten dengan `FIN-DEC-082` |
| Peran payung terhadap menu | **Nol.** Payung tidak pernah diperiksa penyaring menu. Ia hanya alat admin untuk memberi 9/4 izin granular sekaligus; sesudah materialisasi, pemegangnya memiliki pasangan granular yang sungguhan, sehingga penyaring menu granular menampilkannya |
| Kenapa ini aman | Penyaring menu (`filter-menu-items-by-permission.jsx`) memeriksa pasangan resource dan action terhadap daftar izin efektif dari `GET auth/permissions`, yang dibangun `GetEffectivePermissionsAsync` dari `SysAccessPolicy` apa adanya. Baris hasil materialisasi **adalah** baris `SysAccessPolicy` biasa, sehingga ikut terbaca tanpa perlakuan khusus |

Dengan ini, klaim "frontend tidak perlu diubah" pada `FIN-DEC-079` menjadi benar untuk alasan yang
**berbeda** dari yang tertulis di sana: bukan karena payung dipakai penyaring menu, melainkan karena
butir menu yang dijaga payung hari ini memang milik V2 dan tidak berubah — sementara butir menu
Purchasing yang baru memang belum pernah ada, sehingga tidak ada yang "diubah", hanya ditulis benar
sejak awal oleh `FE-FIN-014`.

## I.4 Dua temuan yang dilaporkan, bukan diperbaiki di sini

| ID | Temuan | Pemilik perbaikan | Kenapa tidak diperbaiki di sini |
|---|---|---|---|
| `FIN-CQ-09` | Butir menu "Report AR" dan "Report AP" dijaga `Finance.AR : Report` / `Finance.AP : Report` — aksi yang tidak pernah dideklarasikan controller mana pun, sehingga kedua butir tersembunyi permanen bagi semua orang | Frontend (memakai `View`, sesuai endpoint `/report` yang memang dijaga `View`) **atau** Backend (mendeklarasikan aksi `Report`) — keputusan pemilik | Menyentuh perilaku menu yang sudah berjalan, di luar cakupan amendment ini. Perbaikan satu baris, tetapi arah perbaikannya adalah keputusan, bukan pekerjaan mekanis |
| `FIN-CQ-10` | Dokumen menyebut berkas penyaring menu `src/utils/menu-sidebar/corporateFinance.js` yang **tidak ada**; yang nyata `menu-items.jsx` + `permission/filter-menu-items-by-permission.jsx` | Dokumentasi | Dikoreksi pada pass ini — lihat `03-frontend-architecture.md` bagian 15.4 |

## I.5 Gerbang yang terbuka

| ID | Pertanyaan | Pihak yang berwenang | Menahan apa |
|---|---|---|---|
| ~~`FIN-OQ-038`~~ | ~~Pembawa resource payung: **(C)** controller Finance baru yang memiliki resource payung beserta satu endpoint nyata, atau **(D)** perluasan `platform-authorization` supaya resource tanpa endpoint dapat dideklarasikan?~~ | — | **CLOSED 29 September 2026** oleh `FIN-DEC-084`: dipilih **(D) perluasan platform**. Opsi (C) ditolak karena endpoint yang keberadaannya terutama untuk membawa resource adalah jebakan jangka panjang — peninjau berikutnya wajar menghapusnya sebagai endpoint mati, dan itu diam-diam mematikan seluruh pemberian hak lewat payung |
| `FIN-OQ-039` | Persetujuan dan penjadwalan perluasan registry supaya resource tanpa endpoint dapat dideklarasikan (opt-in eksplisit, penjaga anti-typo yang ada **tetap** dipertahankan) | Security Owner + pemilik `platform-authorization`. `FIN-DEC-084` adalah keputusan **sisi Finance** — ia meminta, bukan menyetujui atas nama modul lain | **Hanya** implementasi mekanisme ekspansi. **Tidak** menahan `BE-FIN-042` D.5 (rename 6 controller) dan D.6.1 (skrip migrasi `SysAccessPolicy`) yang sudah selesai dan berdiri sendiri, maupun pekerjaan frontend mana pun |

## I.6 Batas kepemilikan yang MUST dijaga implementasi

Amendment ini menyentuh kode milik modul lain, dan itu dicatat terbuka — bukan diselundupkan sebagai
"pekerjaan Finance":

| Bagian | Pemilik | Catatan |
|---|---|---|
| `RoleAccessController.ApplyPoliciesAsync` (titik tulis ekspansi) | **Platform** (`platform-authorization`) | Finance menyumbang kebutuhan dan peta, bukan kewenangan. Perubahan di sini **MUST** ditinjau pemilik platform |
| Isi peta payung ke granular | **Finance** | Finance memiliki daftar resource AP/AR-nya sendiri |
| Mekanisme generik (bila kelak dipakai modul lain) | **Platform** | Dirancang generik sejak awal supaya modul lain tidak menyalin logika yang sama |

## I.7 Status model dan rencana migration

| Hal | Nilai |
|---|---|
| Tabel baru | **NOL** |
| Kolom baru | **NOL** |
| Migration EF Core | **NOL** |
| Skrip SQL data | **NOL** yang baru. Skrip `be-fin-042-role-permissions-migration.sql` (`BE-FIN-042`) berdiri sendiri dan tidak terdampak amendment ini |
| Data master awal | **NOL**. Payung bukan data master; ia identitas registry yang lahir dari atribut source |

## I.8 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan penolakan |
|---|---|
| Ekspansi dihitung saat request (`HasAccessAsync` diperluas) | Ditolak `FIN-DEC-083`. Mengubah algoritma otorisasi yang dipakai seluruh modul aplikasi demi kenyamanan satu modul |
| Cascade pencabutan otomatis payung ke granular | Melanggar `FIN-DEC-083`. Pencabutan granular adalah langkah eksplisit admin |
| Tabel peta payung yang dapat disunting dari layar | Permukaan eskalasi hak akses. Lihat `FIN-DES-068` |
| Mengganti nama resource `Finance.AP`/`Finance.AR` milik controller V2 | Ditolak `FIN-DEC-082`. Menuntut migrasi data peran tambahan tanpa kebutuhan langsung |
| Memperbaiki `FIN-CQ-09` di sini | Arah perbaikannya keputusan pemilik, bukan pekerjaan mekanis. Lihat `I.4` |
| Payung untuk rumpun di luar AP/AR (Cash, Master Data, Accounting Integration) | `FIN-DEC-079` D.3 secara eksplisit menempatkannya sebagai resource mandiri. Menambah payung ketiga tanpa permintaan adalah perluasan cakupan |


---

# AMENDMENT REVISI 13 — Pelacakan Klaim Penjamin dan Pemecahan Layar ke Bentuk V1 (`FIN-DEC-094`..`FIN-DEC-098`)

| Field | Nilai |
|---|---|
| Pemicu | `/grill-me` Amendment pass 1 Oktober 2026, yang sendiri dipicu perbandingan owner antara menu Keuangan sistem produksi V1 (`QuilvianSystemFrontendDev1`/`QuilvianSystemBackendDev1`, UAT-approved) dengan menu `finance` governed |
| Keputusan yang diturunkan | `FIN-DEC-094` (penempatan halaman mengikuti V1, supersedes `FIN-DEC-060`), `FIN-DEC-095` (Manajemen Klaim = sisi keuangan saja), `FIN-DEC-096` (Ayat Silang tidak butuh kapabilitas baru), `FIN-DEC-097` (Manajemen Klaim = perluasan `FinReceivableInvoiceBatch`), `FIN-DEC-098` (wewenang staf AR, tanpa jenjang approval) |
| Keputusan arsitektur baru | `FIN-DES-070`..`FIN-DES-073` — seluruhnya **`draft`**, belum disetujui owner |
| Dampak skema | **ADA.** Nol tabel baru. **Satu tabel `Diperbarui`** (`FinReceivableInvoiceBatch`, tujuh kolom baru) + satu check constraint + satu index. Satu migration |
| Dampak hak akses | **NOL** resource baru, **NOL** action baru. Seluruh endpoint baru memakai pasangan yang sudah terdaftar — karena itu amendment ini **tidak** bergantung pada gerbang `FIN-OQ-039` yang masih terbuka |
| Dampak lintas modul | **NOL.** Verifikasi dokumen klaim tetap milik Billing/Casemix (`FIN-DEC-095`); Finance tidak membaca maupun menulis ke sana pada amendment ini |

## J.1 Apa yang diperiksa pada source

Impact scan read-only dijalankan pada backend `d6978487` dan frontend `d2e8a3538` — **keduanya
bergerak** dari SHA yang tercatat `01-existing-capability-map.md` (`d6cdfaf9`/`49b59cfaa`), karena
pekerjaan `BE-FIN-044`..`051` dan `FE-FIN-004`..`015` berjalan sesudahnya. Pemindaian dibatasi pada
area terdampak: agregat Batch Tagihan AR, permukaan penerimaan/piutang, dan rute frontend `finance`.

Sebelum pass ini, `trace-existing-capabilities` penuh dijalankan atas **dua pasang repository**
(governed vs V1) untuk menjawab pertanyaan owner "menu apa yang belum tampil". Hasilnya memperkecil
cakupan amendment ini secara drastis, dan **MUST** dibaca sebagai pembatas scope:

| # | Dugaan sebelum audit | Kenyataan pada source | Akibat pada amendment ini |
|---:|---|---|---|
| 1 | Puluhan layar Keuangan V1 hilang dari sistem governed | Mayoritas sudah ada, sebagian bahkan lebih matang. Belasan lainnya sengaja dimiliki modul lain: COA/Buku Besar/Jurnal milik **Accounting** (`FIN-OOS-002`), Master Bank/Supplier milik **Administrator**, Master Tarif milik **Health Services** | Nol kapabilitas dibangun ulang untuk kelompok itu |
| 2 | Ayat Silang adalah kapabilitas yang hilang | Secara fungsional sama dengan alokasi penerimaan yang sudah berjalan (`FE-FIN-004`, `BE-FIN-016`..`018`) | `FIN-DEC-096` — nol model, nol endpoint, nol layar baru. Hanya butir menu |
| 3 | Manajemen Klaim punya aturan bisnis V1 yang bisa dirujuk | Layar V1-nya **murni `useState(dummyData)`** — tidak pernah memanggil API sama sekali | Aturan bisnisnya **MUST** digali dari owner, bukan disalin. Sudah dilakukan: `FIN-DEC-095`, `097`, `098` |
| 4 | Beberapa laporan AR/AP V1 butuh endpoint baru | `GET /goods-receipts`, `GET /receipts/register`, keempat laporan Purchasing, dan filter `Status` pada daftar batch **sudah ada** | Pemecahan layar sebagian besar nol pekerjaan backend |
| 5 | — (tidak diperiksa sebelumnya) | Daftar write-off **lintas piutang** tidak ada — `write-offs` hanya `POST` per piutang. Daftar alokasi yang dibalik juga tidak ada | Dua endpoint `GET` baru, lihat `J.5` |

## J.2 Tabel kepemilikan data — perubahan

Nol kelompok data baru. Nol pemilik berubah. Nol tabel dibuat ulang.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini | Perubahan amendment ini |
|---|---|:---:|---|---|
| Batch Tagihan AR (`FinReceivableInvoiceBatch`) | **Finance Management** | Ya | Tidak — sudah dimiliki sendiri | **Bertambah tujuh kolom** sumbu klaim |
| Piutang (`FinReceivable`) | Finance Management | Ya | Tidak | **Tidak berubah.** Selisih klaim **MUST NOT** mengurangi `OutstandingAmount` otomatis |
| Verifikasi dokumen klaim, SEP, kelengkapan administrasi | **Billing/Casemix** (modul lain) | **Tidak** pada amendment ini | **Tidak** | Dibatasi tegas `FIN-DEC-095` |
| Penghapusan piutang (`FinReceivableWriteOff`) | Finance Management | Ya | Tidak | Bertambah **satu endpoint baca lintas piutang**; model tidak berubah |
| Alokasi penerimaan (`FinReceiptAllocation`) | Finance Management | Ya | Tidak | Bertambah **satu endpoint baca** baris yang dibalik; model tidak berubah |

## J.3 Keputusan arsitektur baru

### `FIN-DES-070` — Status klaim adalah **sumbu kedua**, bukan perluasan enum status yang ada

Ini keputusan desain paling menentukan pada amendment ini, dan ia **berbeda dari bacaan harfiah**
`FIN-DEC-097`. Owner menyebut satu rantai: *Diajukan Diverifikasi Payer Disetujui (sebagian/
penuh) Dibayar Sebagian/Lunas Ditutup*. Pada source, dua ruas rantai itu sudah dipegang kolom
`Status` yang ada, dan **penulisnya berbeda**:

| Ruas rantai owner | Dipegang | Penulis | Bukti |
|---|---|---|---|
| Diajukan | `Status = ISSUED` | Petugas AR | `state-transition-matrix.md` B.7 |
| Diverifikasi Payer | **belum ada** | Petugas AR (manual) | — |
| Disetujui (sebagian/penuh) | **belum ada** | Petugas AR (manual) | — |
| Dibayar Sebagian / Lunas | `Status = PARTIALLY_PAID` / `PAID` | **Sistem**, diturunkan dari pelunasan anggota | `state-transition-matrix.md` B.7 |
| Ditutup | **belum ada** | Petugas AR (manual) | — |

Menggabungkan keduanya ke satu kolom berarti sebuah batch **tidak dapat** berada pada dua keadaan
yang sah secara bersamaan — misalnya "payer sudah menyetujui nominal, tetapi uangnya belum masuk
sama sekali". Keadaan itu justru keadaan normal pada klaim penjamin, dan merupakan inti dari apa
yang ingin dipantau. Penggabungan juga akan membuat petugas AR menjadi penulis status pelunasan,
membatalkan invariant yang dijaga sejak `FIN-DES-041`: **status batch tidak pernah menjadi sumber
kebenaran baru untuk pelunasan.**

Karena itu: kolom `ClaimStatus` baru, **nullable**, dengan empat nilai tersimpan; ruas "Dibayar"
tetap dibaca dari kolom `Status` yang sudah ada. Rantai tunggal yang dilihat owner disusun di
layar dari kedua sumbu — itu urusan penyajian, bukan urusan skema.

| `ClaimStatus` | Arti bagi petugas | Diisi oleh |
|---|---|---|
| `null` | Batch belum diterbitkan ke penjamin | — (bawaan) |
| `SUBMITTED` | Tagihan sudah dikirim ke penjamin | **Sistem**, saat batch diterbitkan (`POST /{id}/issue` yang sudah ada) |
| `PAYER_VERIFIED` | Penjamin menyatakan berkasnya diterima dan lengkap | Petugas AR, manual |
| `APPROVED` | Penjamin menyatakan nominal yang disetujui | Petugas AR, manual, **wajib menyertakan nominal** |
| `CLOSED` | Klaim ditutup; tidak ada tindak lanjut lagi | Petugas AR, manual |

Tidak ada nilai `NOT_SUBMITTED`. Owner tidak menyebutnya, dan `null` sudah menyatakan hal yang sama
tanpa mengarang status keenam.

### `FIN-DES-071` — Selisih nominal yang tidak disetujui penjamin **tidak** disentuh sistem

`FIN-DEC-097` menetapkan selisih dicatat sebagai item terpisah yang **memerlukan write-off manual**.
Konsekuensi arsitekturnya ditulis tegas supaya tidak diterjemahkan keliru saat implementasi:

| Yang **MUST** terjadi | Yang **MUST NOT** terjadi |
|---|---|
| Selisih `TotalAmount` dikurangi `ApprovedAmount` **dihitung pada response**, tidak disimpan | Menyimpan kolom selisih yang bisa basi terhadap kedua sumbernya |
| Selisih ditampilkan sebagai pekerjaan yang menunggu petugas | Sistem membuat baris write-off otomatis |
| Penghapusan dilakukan petugas per `FinReceivable` lewat jalur write-off yang sudah ada (`POST /receivables/{id}/write-offs`, maker-checker `BE-FIN-018`) | `OutstandingAmount` berkurang karena persetujuan klaim |
| Jenjang approval write-off yang sudah ada **tetap berlaku apa adanya** | Melewati maker-checker write-off dengan alasan "sudah disetujui di klaim" |

`FIN-DEC-098` (staf AR, tanpa jenjang) berlaku pada **perubahan status klaim**, bukan pada
write-off. Keduanya proses berbeda: menyatakan apa kata penjamin tidak sama dengan menghapus
piutang dari buku.

### `FIN-DES-072` — Nol resource dan nol action hak akses baru

Perubahan status klaim memakai `FinanceReceivableInvoiceBatch : Update` yang **sudah terdaftar**
(`[AccessAction("Update", ...)]` pada `FinanceReceivableInvoiceBatchesController`). Ini turunan
langsung `FIN-DEC-098`: wewenangnya sama dengan petugas yang sudah boleh mengelola batch, tanpa
jenjang tambahan.

Akibat yang perlu dicatat: amendment ini **tidak bergantung** pada `FIN-OQ-039` (perluasan registry
resource tanpa endpoint) yang masih menunggu Security Owner, dan **tidak** menambah baris registry
apa pun.

### `FIN-DES-073` — Layar hasil pemecahan memakai endpoint yang sudah ada, dengan saringan bawaan

`FIN-DEC-094` menuntut layar dipecah mengikuti V1. Pemecahan itu **MUST NOT** diterjemahkan menjadi
satu endpoint per layar. Belasan layar hasil pemecahan adalah **pandangan tersaring** atas permukaan
yang sudah ada — saringannya ditetapkan layar, datanya tetap satu sumber:

| Contoh layar hasil pemecahan | Endpoint yang dipakai | Saringan bawaan |
|---|---|---|
| Canceled Invoice | `GET /receivable-invoice-batches` | `Status = CANCELLED` |
| Rekap Purchasing AP, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan | Keempat endpoint `purchasing/reports` yang sudah ada | — (satu endpoint per laporan, memang sudah terpisah) |
| Penerima Pesanan | `GET /goods-receipts` | — |

Hanya dua layar yang benar-benar tidak punya permukaan baca: lihat `J.5`.

## J.4 Class diagram — agregat Batch Tagihan AR sesudah amendment

```mermaid
classDiagram
    class FinReceivableInvoiceBatch {
        +Guid Id
        +string BatchNumber
        +Guid DebtorReferenceId
        +decimal TotalAmount
        +string Status
        +DateTimeOffset IssuedAt
        +string ClaimStatus
        +decimal ApprovedAmount
        +string PayerClaimReference
        +string ClaimNote
    }
    class FinReceivableInvoiceBatchItem {
        +Guid Id
        +Guid BatchId
        +Guid ReceivableId
    }
    class FinReceivable {
        +Guid Id
        +Guid DebtorReferenceId
        +decimal OriginalAmount
        +decimal OutstandingAmount
        +string Status
    }
    class FinReceivableWriteOff {
        +Guid Id
        +Guid ReceivableId
        +decimal Amount
        +string Status
    }
    FinReceivableInvoiceBatch "1" --> "1..*" FinReceivableInvoiceBatchItem : menaungi
    FinReceivableInvoiceBatchItem "1" --> "1" FinReceivable : menunjuk
    FinReceivable "1" --> "0..*" FinReceivableWriteOff : dihapus sebagian lewat
```

Selisih klaim sengaja **tidak** digambar sebagai class. Ia angka turunan, bukan entity — lihat
`FIN-DES-071`.

### Penjelasan class yang berubah

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableInvoiceBatch.cs` |
| Kategori | Transaksi — aggregate root |
| Tanggung jawab utama | Menggabungkan beberapa piutang satu penjamin menjadi satu dokumen tagihan resmi. Amendment ini menambahkan **sumbu kedua**: apa jawaban penjamin atas tagihan itu, terpisah dari apakah uangnya sudah masuk |
| Field penting yang ditambahkan | `ClaimStatus`, `ApprovedAmount`, `PayerClaimReference`, `ClaimNote`, `PayerVerifiedAt`, `ClaimApprovedAt`, `ClaimClosedAt` |
| Navigation property dan relasi | Tidak berubah — tetap menaungi `FinReceivableInvoiceBatchItem` |
| Pemakaian dalam alur bisnis | Petugas AR mencatat jawaban penjamin setelah tagihan dikirim, lalu menutup klaim ketika tidak ada tindak lanjut lagi |
| Catatan desain | `ClaimStatus` **MUST NOT** mengubah `Status`, dan **MUST NOT** menyentuh `OutstandingAmount` piutang anggota. `ApprovedAmount` **MUST NOT** dipakai sebagai dasar perhitungan pelunasan |
| Ekuivalen model lama | `Fin_ARHeader` (V1) sebatas konsep dokumen tagihan; V1 tidak punya padanan sumbu klaim yang berfungsi |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableInvoiceBatchService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Bertambah tiga operasi perpindahan status klaim beserta penegakan syaratnya; menghitung selisih klaim pada response |
| Dipanggil oleh | `FinanceReceivableInvoiceBatchesController` |
| Membuka transaksi database | Ya, untuk setiap perpindahan status klaim — satu perpindahan satu transaksi, memakai `RowVersion` sebagai concurrency token yang sudah ada |
| Catatan desain | **MUST NOT** memanggil `FinanceReceivableService` untuk mengubah piutang. Jalur write-off tetap milik service piutang |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivableInvoiceBatchesController.cs` |
| Kategori | Controller |
| Service yang dipakai | `FinanceReceivableInvoiceBatchService` |
| Endpoint yang diurus | Bertambah tiga aksi klaim (lihat `J.5`) |
| Atribut akses | Ketiganya `[AccessPermission("FinanceReceivableInvoiceBatch", "Update")]` — **tidak ada** action baru |

## J.5 Endpoint yang bertambah

Rinciannya ada di `contracts/api-contract.md` (`FIN-API-1.3`). Ringkasnya lima, seluruhnya
`Rencana (belum tersedia)`:

| # | Method dan path | Kegunaan | Hak akses | Alasan keberadaannya |
|---:|---|---|---|---|
| 1 | `POST /receivable-invoice-batches/{id}/claim/verify` | Menandai berkas klaim diterima penjamin | `FinanceReceivableInvoiceBatch : Update` | `FIN-DEC-097` |
| 2 | `POST /receivable-invoice-batches/{id}/claim/approve` | Mencatat nominal yang disetujui penjamin | `FinanceReceivableInvoiceBatch : Update` | `FIN-DEC-097` |
| 3 | `POST /receivable-invoice-batches/{id}/claim/close` | Menutup klaim | `FinanceReceivableInvoiceBatch : Update` | `FIN-DEC-097` |
| 4 | `GET /receivables/write-offs` | Daftar penghapusan piutang **lintas piutang** | `FinanceReceivable : Read` | Layar "Pemutihan Piutang" (`FIN-DEC-094`); hari ini write-off hanya dapat dibuat, tidak dapat didaftar |
| 5 | `GET /receipts/reversed-allocations` | Daftar alokasi penerimaan yang dibalik | `FinanceReceipt : Read` | Layar "Receiveable AR Canceled" (`FIN-DEC-094`); grainnya baris alokasi, bukan penerimaan, sehingga tidak dapat ditumpangkan ke `GET /receipts/register` |

Aksi perpindahan status memakai bentuk `POST /{id}/<aksi>` sesuai `transaction-endpoint-standard`,
**bukan** `PATCH /{id}/status` generik.

## J.6 Status model, migration, dan data master

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `FinReceivableInvoiceBatch` | **`Diperbarui`** | tambah `ClaimStatus` varchar(30) null; tambah `ApprovedAmount` numeric(18,2) null; tambah `PayerClaimReference` varchar(100) null; tambah `ClaimNote` varchar(500) null; tambah `PayerVerifiedAt` timestamptz null; tambah `ClaimApprovedAt` timestamptz null; tambah `ClaimClosedAt` timestamptz null | Satu migration |
| `FinReceivableInvoiceBatchItem` | `Sudah ada` | — | — |
| `FinReceivable`, `FinReceivableWriteOff`, `FinReceiptAllocation` | `Sudah ada` | — | — |

### Rencana migration

| Field | Nilai |
|---|---|
| Nama | `AddClaimTrackingToFinReceivableInvoiceBatch` |
| Urutan | Satu-satunya pada amendment ini; tidak bergantung pada migration lain yang belum jalan |
| Dapat dijalankan tanpa mematikan layanan | **Ya.** Seluruh kolom nullable, nol kolom wajib, nol perubahan tipe, nol rename |
| Pengisian data lama | **Tidak ada backfill.** Batch lama berstatus `ClaimStatus` kosong, dibaca sebagai "belum diterbitkan ke penjamin" — benar secara bisnis untuk batch `DRAFT`, dan untuk batch `ISSUED` lama petugas mengisinya saat menindaklanjuti klaimnya |
| Constraint yang ditambahkan | `CK_FinReceivableInvoiceBatch_ClaimStatus`: `ClaimStatus` kosong, atau salah satu dari `SUBMITTED`, `PAYER_VERIFIED`, `APPROVED`, `CLOSED` |
| Index yang ditambahkan | `IX_FinReceivableInvoiceBatch_ClaimStatus` — layar Manajemen Klaim menyaring berdasarkan kolom ini |
| Langkah mundur | `Down()` menghapus ketujuh kolom beserta constraint dan index. Aman karena tidak ada kolom lama yang diubah |
| Wewenang | Pembuatan migration dan eksekusinya adalah **dua wewenang terpisah** dan keduanya **MUST** diminta eksplisit kepada pemilik repository, mengikuti pola seluruh amendment sebelumnya |

### Rencana data master awal

**Nol.** Amendment ini tidak menambah tabel master. Nilai `ClaimStatus` adalah konstanta domain pada
`static class FinReceivableInvoiceBatchClaimStatuses`, mengikuti pola
`FinReceivableInvoiceBatchStatuses` yang sudah ada — bukan tabel referensi, karena daftarnya
ditetapkan aturan bisnis dan tidak boleh disunting pengguna.

## J.7 Yang sengaja tidak dibuat pada amendment ini

| Yang ditolak | Alasan penolakan |
|---|---|
| Entity `FinClaim` tersendiri | Ditolak `FIN-DEC-097`. Satu klaim = satu batch yang sudah ada; entity baru akan menduplikasi `DebtorReferenceId`, periode, dan daftar anggota |
| Model Ayat Silang (`FinCrossEntry` atau sejenisnya) | Ditolak `FIN-DEC-096`. Secara fungsional sama dengan alokasi penerimaan yang sudah berjalan |
| Kolom selisih klaim yang disimpan | Dapat basi terhadap `TotalAmount` dan `ApprovedAmount`. Dihitung pada response — `FIN-DES-071` |
| Pembuatan write-off otomatis dari persetujuan klaim | Melanggar `FIN-DEC-097` secara langsung, dan melewati maker-checker write-off yang sudah ada |
| Tabel riwayat perpindahan status klaim | Tiga kolom tanda waktu sudah menjawab "kapan", dan kolom audit `IdentityModel` menjawab "oleh siapa" untuk perubahan terakhir. Tabel riwayat baru dibuat bila owner menuntut jejak setiap percobaan, bukan sekadar hasil akhirnya |
| Action hak akses baru (mis. `ManageClaim`) | Ditolak `FIN-DEC-098` — wewenangnya sama dengan pengelolaan batch. Action baru juga akan menambah baris registry yang menunggu pemberian admin, membuat layar mati sampai admin bertindak |
| Verifikasi dokumen klaim, SEP, kelengkapan berkas | Ditolak `FIN-DEC-095` — milik Billing/Casemix |
| Entity Jasa Medis AP | Sudah diputuskan milik modul Medical Fee (`FIN-OQ-012`/`FIN-OQ-013`), tidak dibuka ulang di sini |
| Satu endpoint baru per layar hasil pemecahan | Ditolak `FIN-DES-073`. Belasan layar adalah pandangan tersaring atas permukaan yang sama |

---

# AMENDMENT REVISI 13 (lanjutan) — Piutang Non-Pasien: Sewa Parkir dan Tenant (`FIN-DEC-099`..`FIN-DEC-104`)

| Field | Nilai |
|---|---|
| Pemicu | `/grill-me` penutupan `FIN-OQ-043`, 1 Oktober 2026 — gerbang yang dibuka pass desain hari yang sama |
| Keputusan yang diturunkan | `FIN-DEC-099` (milik Finance sepenuhnya), `FIN-DEC-100` (dicatat manual per periode, tanpa master kontrak), `FIN-DEC-101` (entity tersendiri, invariant `FinReceivable` tidak dilonggarkan), `FIN-DEC-102` (denda nominal manual), `FIN-DEC-103` (staf AR penuh, tanpa jenjang approval), `FIN-DEC-104` (satu entity, kolom `Category`) |
| Keputusan arsitektur baru | `FIN-DES-074`..`FIN-DES-077` — seluruhnya **`draft`** |
| Dampak skema | **ADA.** **Dua tabel baru** (`FinNonPatientReceivable`, `FinNonPatientReceivableSettlement`). Nol tabel lama berubah. Satu migration |
| Dampak hak akses | **ADA.** Satu resource baru `FinanceNonPatientReceivable` beserta tiga action. Terdaftar lewat pemindaian atribut biasa karena controllernya nyata — **tidak** bergantung pada `FIN-OQ-039` |
| Gerbang baru | `FIN-OQ-044` — integrasi pelunasan sewa ke kas harian, setoran bank, dan kotak keluar Accounting. Lihat `K.3`. **Diperbarui 1 Oktober 2026:** (a) dan (c) dijawab — sewa terpisah dari kas (`FIN-DEC-109`), rilis dengan banner (`FIN-DEC-110`); hanya (b) kode kejadian akuntansi yang terbuka |

## K.1 Apa yang diperiksa pada source

Impact scan read-only pada backend `d6978487` dan frontend `d2e8a3538` — tidak bergeser sejak pass
desain sebelumnya pada hari yang sama. Pemindaian dibatasi pada rumpun piutang dan penerimaan.

| # | Yang diperiksa | Temuan | Akibat pada desain ini |
|---:|---|---|---|
| 1 | Apakah `FinReceivable` dapat menampung piutang non-pasien | **Tidak.** Jenis debitur terbatas `PAYER`/`PATIENT_GUARANTOR`/`EMPLOYEE_BENEFIT`, dan setiap baris wajib punya `SourceHandoffKey`/`SourceHandoffId`/`InvoiceId` dari Billing | Dasar `FIN-DEC-101`; entity terpisah |
| 2 | Apakah `FinReceipt` dapat menerima uang yang bukan dari Billing | **Tidak.** Penerimaan lahir dari intake tender Billing; `POST /receipts` manual sengaja tidak pernah dibangun (dikecualikan sejak `BE-FIN-018`) | Pelunasan sewa butuh jalurnya sendiri — `FIN-DES-075` |
| 3 | Bagaimana kelompok umur piutang dihitung | `ReceivableAgingBuckets` pada `FinanceReceivableService.cs` baris 835-853: empat kelompok `0-30`, `31-60`, `61-90`, `di atas 90 hari` | **Dipakai ulang apa adanya** — `FIN-DES-074` |
| 4 | Bagaimana nomor bisnis dialokasikan rumpun ini | `GenerateBatchNumber()` memakai tanggal + GUID, dengan komentar `KNOWN ISSUE` bahwa provider number-series atomik (`QBE-CODE-001`..`006`) belum dipakai seluruh rumpun ini | Desain ini **mengikuti pola yang sama** dan **mewarisi utang teknis yang sama**, bukan memperbaikinya diam-diam — lihat `K.3` |
| 5 | Prefix pemilik pada registry | `Fin` untuk Finance Management, terbukti dari seluruh model rumpun ini | `FinNonPatientReceivable` sah; nol prefix baru diajukan |

## K.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini | Catatan |
|---|---|:---:|---|---|
| Piutang sewa parkir dan tenant | **Finance Management** | Ya | **Ya — tabel baru**, karena belum ada pemiliknya di modul mana pun (`FIN-DEC-099`) | Bukan duplikasi: tidak ada modul properti/konsesi yang memilikinya |
| Piutang pasien (`FinReceivable`) | Finance Management | **Tidak** oleh kapabilitas ini | **Tidak** | Sengaja tidak disentuh (`FIN-DEC-101`) |
| Penerimaan dari Billing (`FinReceipt`) | Finance Management | **Tidak** oleh kapabilitas ini | **Tidak** | Pelunasan sewa punya jalur sendiri — lihat `FIN-DES-075` dan `FIN-OQ-044` |
| Kelompok umur piutang (`ReceivableAgingBuckets`) | Finance Management | Ya — **dipakai ulang** | **Tidak** | Satu definisi kelompok umur untuk seluruh modul |
| Master penyewa, master area parkir, master unit tenant | **Tidak ada pemiliknya** | **Tidak** | **Tidak** | `FIN-DEC-100` meniadakan master kontrak; nama penyewa dan objek sewa diketik petugas sebagai teks |

## K.3 Keputusan arsitektur baru

### `FIN-DES-074` — Agregat berdiri sendiri, tetapi kelompok umur piutang dipakai ulang

`FinNonPatientReceivable` adalah aggregate root tersendiri. Ia **tidak** punya relasi database apa
pun ke `FinReceivable`, `FinReceipt`, atau `BilInvoice`, dan **tidak** pernah menulis ke ketiganya.
Invariant "setiap piutang berasal dari serah terima Billing" pada `FinReceivable` tetap berlaku
**tanpa satu pun pengecualian** — inilah yang dibeli `FIN-DEC-101`.

Satu hal **dipakai ulang dengan sengaja**: definisi kelompok umur (`ReceivableAgingBuckets`). Bila
kapabilitas ini mendefinisikan kelompoknya sendiri, dua laporan umur piutang di modul yang sama
dapat memakai batas hari berbeda dan angkanya tidak dapat dijumlahkan. Yang dipakai ulang adalah
**definisi kelompoknya**, bukan tabel maupun service-nya.

### `FIN-DES-075` — Pelunasan dicatat langsung pada piutangnya, dan akibatnya dicatat terbuka

`FinReceipt` tidak dapat dipakai: ia lahir dari intake tender Billing, dan jalur penerimaan manual
sengaja tidak pernah dibangun. Karena itu pelunasan sewa dicatat sebagai baris anak
`FinNonPatientReceivableSettlement` langsung di bawah piutangnya.

**Akibat yang MUST dicatat apa adanya, bukan disembunyikan di balik kata "sederhana":**

| Akibat | Keadaannya |
|---|---|
| Uang sewa yang diterima **tidak** muncul pada kas harian maupun setoran bank | Kedua layar itu membaca `FinReceipt`, yang tidak dilewati jalur ini |
| **Nol** kejadian akuntansi terbit untuk pendapatan sewa maupun pelunasannya | Kotak keluar Accounting hanya menerima kode yang sudah diratifikasi; sewa belum punya kode apa pun |
| Rekonsiliasi rekening koran **tidak** mencakup pelunasan sewa | Konsekuensi langsung dari dua baris di atas |

> **Diperbarui 1 Oktober 2026 (`FIN-DEC-109`, `FIN-DEC-110`):** baris pertama dan ketiga di atas kini
> **keputusan**, bukan batas sementara — piutang sewa dikelola terpisah dari kas harian dan setoran
> bank. Hanya baris kedua (kejadian akuntansi) yang masih menunggu ratifikasi Accounting
> (`FIN-OQ-044(b)`).

Ketiganya **bukan** cacat desain yang ditutupi — ketiganya adalah konsekuensi sah dari memisahkan
jalur, dan menjadi isi `FIN-OQ-044`. Desain ini **MUST NOT** diimplementasikan sampai pemilik tahu
bahwa pada rilis pertama, uang sewa tercatat sebagai pelunasan piutang tetapi belum tercatat
sebagai kas masuk di mana pun.

### `FIN-DES-076` — Tanpa jenjang approval, dan batas penularannya dikunci

`FIN-DEC-103` menetapkan staf AR berwenang penuh: mencatat tagihan, mencatat pelunasan, menghapus
piutang, dan membatalkan — seluruhnya selesai dalam satu aksi, tanpa pemeriksa kedua.

| Yang berlaku | Yang **MUST NOT** terjadi |
|---|---|
| Penghapusan piutang sewa adalah satu perpindahan status langsung | Jalur ini dipakai untuk menghapus `FinReceivable` (piutang pasien) |
| Service kapabilitas ini **tidak** memiliki konsep pengajuan dan persetujuan | Maker-checker pada `FinReceivableWriteOff` dilonggarkan dengan alasan "di sewa sudah boleh" |
| Jejaknya hanya kolom audit `IdentityModel` beserta alasan yang wajib diisi | Penghapusan tanpa alasan tertulis |

Risiko yang diterima sadar: satu orang dapat mencatat piutang lalu menghapusnya sendiri. Mitigasi
yang tersedia tanpa mengubah keputusan: alasan penghapusan **wajib** diisi (`FIN-VAL-158`), dan
seluruh perubahan tercatat logger.

### `FIN-DES-077` — Satu resource hak akses baru, tiga action

| Resource | Action | Dipakai untuk |
|---|---|---|
| `FinanceNonPatientReceivable` | `Read` | Daftar, rincian, umur piutang |
| `FinanceNonPatientReceivable` | `Create` | Mencatat tagihan sewa baru |
| `FinanceNonPatientReceivable` | `Update` | Mencatat pelunasan, menghapus piutang, membatalkan, mengoreksi |

Ketiganya terdaftar lewat pemindaian atribut biasa karena controllernya nyata dan punya endpoint —
**berbeda** dari resource payung `FIN-OQ-039` yang tertahan justru karena tidak punya endpoint.
Nol ketergantungan pada gerbang itu.

Penghapusan dan pembatalan sengaja **tidak** mendapat action sendiri: `FIN-DEC-103` menyamakan
wewenangnya dengan perubahan biasa, dan action terpisah akan menyiratkan jenjang yang tidak ada.

### Utang teknis yang diwarisi, bukan diperbaiki di sini

Alokasi nomor bisnis mengikuti pola rumpun ini apa adanya (tanggal + GUID), **termasuk** komentar
`KNOWN ISSUE` bahwa provider number-series atomik `QBE-CODE-001`..`006` belum dipakai. Memperbaikinya
hanya untuk tabel baru akan membuat satu rumpun punya dua cara menomori. Perapiannya **MUST** menjadi
task tersendiri untuk seluruh rumpun.

## K.4 Class diagram

```mermaid
classDiagram
    class FinNonPatientReceivable {
        +Guid Id
        +string ReceivableNumber
        +string Category
        +string CounterpartyName
        +string RentedObject
        +DateOnly PeriodStart
        +DateOnly PeriodEnd
        +DateOnly DueDate
        +decimal BilledAmount
        +decimal LateFeeAmount
        +decimal OutstandingAmount
        +string Status
        +Guid RowVersion
    }
    class FinNonPatientReceivableSettlement {
        +Guid Id
        +Guid NonPatientReceivableId
        +DateOnly SettlementDate
        +decimal Amount
        +string PaymentMethod
        +string ReferenceNumber
    }
    FinNonPatientReceivable "1" --> "0..*" FinNonPatientReceivableSettlement : dilunasi lewat
```

Diagram ini sengaja **tidak** menggambar `FinReceivable` maupun `FinReceipt`: tidak ada relasi
apa pun di antaranya, dan menggambarnya akan menyiratkan hubungan yang justru dilarang `FIN-DES-074`.

### Penjelasan class

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinNonPatientReceivable.cs` |
| Kategori | Transaksi — aggregate root |
| Tanggung jawab utama | Menyimpan satu tagihan sewa untuk satu periode, satu objek sewa, satu penyewa. Setiap periode adalah barisnya sendiri yang dicatat petugas (`FIN-DEC-100`) |
| Field penting | `Category` (`PARKING`/`TENANT`), `CounterpartyName`, `RentedObject`, `PeriodStart`, `PeriodEnd`, `DueDate`, `BilledAmount`, `LateFeeAmount`, `OutstandingAmount`, `Status` |
| Navigation property dan relasi | Memiliki banyak `FinNonPatientReceivableSettlement`. **Nol relasi** ke entity lain |
| Pemakaian dalam alur bisnis | Petugas AR mencatatnya tiap periode penagihan, lalu mencatat pelunasannya saat penyewa membayar |
| Catatan desain | **MUST NOT** diberi kolom rujukan ke `BilInvoice`, `FinReceivable`, atau `FinReceipt`. `OutstandingAmount` dihitung dari `BilledAmount + LateFeeAmount` dikurangi jumlah pelunasan — service ini **satu-satunya** penulisnya |
| Ekuivalen model lama | Tidak ada. Layar V1 Parkir/Tenant murni data contoh, nol tabel di baliknya |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinNonPatientReceivableSettlement.cs` |
| Kategori | Transaksi — anak |
| Tanggung jawab utama | Mencatat satu kali pembayaran yang diterima dari penyewa atas satu tagihan sewa |
| Field penting | `NonPatientReceivableId`, `SettlementDate`, `Amount`, `PaymentMethod`, `ReferenceNumber` |
| Navigation property dan relasi | Milik `FinNonPatientReceivable`, `DeleteBehavior.Restrict` |
| Pemakaian dalam alur bisnis | Dibuat petugas AR saat penyewa membayar, sebagian atau penuh |
| Catatan desain | Baris pelunasan **tidak pernah dihapus**; pembatalan pelunasan dilakukan dengan mencatat baris pelunasan bernilai negatif, mengikuti pola "tidak pernah menghapus, selalu menambah baris" yang berlaku di seluruh blueprint ini. **Belum** mengalir ke kas harian atau kotak keluar Accounting — `FIN-OQ-044` |
| Ekuivalen model lama | Tidak ada |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceNonPatientReceivableService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Seluruh CRUD dan perpindahan status piutang sewa, perhitungan `OutstandingAmount`, dan perhitungan kelompok umur memakai `ReceivableAgingBuckets` yang sudah ada |
| Dipanggil oleh | `FinanceNonPatientReceivablesController` |
| Membuka transaksi database | Ya — pencatatan pelunasan dan perubahan `OutstandingAmount` dalam satu transaksi, memakai `RowVersion` sebagai concurrency token |
| Catatan desain | **MUST NOT** memanggil `FinanceReceivableService`, `FinanceReceiptService`, atau `FinanceAccountingOutboxService`. Ketiadaan panggilan terakhir itu **disengaja** dan menjadi isi `FIN-OQ-044` |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceNonPatientReceivablesController.cs` |
| Kategori | Controller |
| Service yang dipakai | `FinanceNonPatientReceivableService` |
| Endpoint yang diurus | Sepuluh, lihat `K.6` |
| Atribut akses | `[AccessController(..., ControllerName = "FinanceNonPatientReceivable", ...)]`; tiga `[AccessAction]`: `Read`, `Create`, `Update` |

## K.5 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/Receivable/
├── Controllers/
│   ├── FinanceReceivablesController.cs                     # sudah ada
│   ├── FinanceReceivableInvoiceBatchesController.cs        # sudah ada, diperbarui amendment klaim
│   ├── FinanceArController.cs                              # sudah ada, V2 legacy
│   └── FinanceNonPatientReceivablesController.cs           # BARU
├── Models/
│   ├── FinReceivable.cs                                    # sudah ada, TIDAK disentuh
│   ├── FinNonPatientReceivable.cs                          # BARU
│   └── FinNonPatientReceivableSettlement.cs                # BARU
├── Services/
│   └── FinanceNonPatientReceivableService.cs               # BARU
└── DTOs/
    └── FinanceNonPatientReceivableDtos.cs                  # BARU

Repositories/Configurations/Corporate/FinanceManagement/Receivable/
├── FinNonPatientReceivableConfiguration.cs                 # BARU
└── FinNonPatientReceivableSettlementConfiguration.cs       # BARU
```

Configuration **tidak** berada di dalam `Areas/` — ia terpisah di `Repositories/Configurations/`,
mengikuti aturan struktur backend yang berlaku.

## K.6 Endpoint

Rinciannya pada `contracts/api-contract.md` bagian `E`. Sepuluh, seluruhnya
`Rencana (belum tersedia)`, memakai bentuk transaksi (`POST /{id}/<aksi>`), **tanpa**
`DELETE /{id}` dan **tanpa** `PATCH /{id}/status` generik.

| Method dan path | Kegunaan | Hak akses |
|---|---|---|
| `GET /` | Daftar tagihan sewa, bersaring kategori/status/periode | `FinanceNonPatientReceivable : Read` |
| `GET /{id}` | Rincian beserta riwayat pelunasan | `FinanceNonPatientReceivable : Read` |
| `GET /aging` | Umur piutang per kelompok, bersaring kategori | `FinanceNonPatientReceivable : Read` |
| `GET /summary` | Ringkasan nominal per status | `FinanceNonPatientReceivable : Read` |
| `GET /filters/metadata` | Isi pilihan saringan | `FinanceNonPatientReceivable : Read` |
| `POST /` | Mencatat tagihan sewa baru | `FinanceNonPatientReceivable : Create` |
| `PUT /{id}` | Mengoreksi tagihan yang belum dibayar sama sekali | `FinanceNonPatientReceivable : Update` |
| `POST /{id}/settlements` | Mencatat pembayaran dari penyewa | `FinanceNonPatientReceivable : Update` |
| `POST /{id}/write-off` | Menghapus piutang yang tidak tertagih | `FinanceNonPatientReceivable : Update` |
| `POST /{id}/cancel` | Membatalkan tagihan yang salah dicatat | `FinanceNonPatientReceivable : Update` |

## K.7 Status model, migration, dan data master

| Model | Status | Dampak migration |
|---|---|---|
| `FinNonPatientReceivable` | **`Baru`** | Tabel baru |
| `FinNonPatientReceivableSettlement` | **`Baru`** | Tabel baru |
| `FinReceivable`, `FinReceipt`, `FinReceivableWriteOff` | `Sudah ada` | **Nol perubahan** |

### Rencana migration

| Field | Nilai |
|---|---|
| Nama | `AddFinNonPatientReceivable` |
| Urutan | Sesudah `AddClaimTrackingToFinReceivableInvoiceBatch`; keduanya saling bebas, tetapi urutan ini menjaga satu amendment satu rangkaian |
| Dapat dijalankan tanpa mematikan layanan | **Ya.** Hanya menambah dua tabel baru; nol tabel lama disentuh |
| Pengisian data lama | **Tidak ada.** Tagihan sewa periode lalu dicatat petugas bila memang masih ditagih |
| Langkah mundur | `Down()` menghapus kedua tabel. Aman — tidak ada data lain yang merujuknya |
| Wewenang | Pembuatan migration dan eksekusinya **dua wewenang terpisah**, keduanya **MUST** diminta eksplisit kepada pemilik repository |

### Rencana data master awal

**Nol tabel master.** `FIN-DEC-100` meniadakan master kontrak sewa, dan `FIN-DEC-104` menjadikan
kategori sebagai konstanta domain (`FinNonPatientReceivableCategories`), bukan tabel referensi.

Konsekuensi yang dicatat terbuka: nama penyewa dan objek sewa adalah **teks bebas**. Dua baris untuk
penyewa yang sama dapat dieja berbeda, dan sistem tidak akan memergokinya. Ini harga langsung dari
meniadakan master — diterima sadar lewat `FIN-DEC-100`, dan **MUST NOT** diperbaiki diam-diam dengan
menambahkan master tanpa keputusan baru.

## K.8 Yang sengaja tidak dibuat

| Yang ditolak | Alasan penolakan |
|---|---|
| `MstLeaseContract` atau master kontrak sewa apa pun | Ditolak `FIN-DEC-100`. Tagihan dicatat manual tiap periode |
| Master penyewa, master area parkir, master unit tenant | Turunan langsung penolakan di atas — tanpa kontrak, master objek sewa kehilangan gunanya |
| Penerbitan tagihan otomatis per periode | Ditolak `FIN-DEC-100`. Risiko tagihan terlewat diterima sadar |
| Perhitungan denda otomatis dari tanggal jatuh tempo | Ditolak `FIN-DEC-102`. Denda adalah nominal yang diketik petugas |
| Jenjang approval untuk penghapusan piutang sewa | Ditolak `FIN-DEC-103` |
| Dua entity terpisah untuk Parkir dan Tenant | Ditolak `FIN-DEC-104` |
| Menambah jenis debitur baru pada `FinReceivable` | Ditolak `FIN-DEC-101`. Melonggarkan invariant yang menjaga piutang pasien |
| Mengalirkan pelunasan sewa ke `FinReceipt` | `FinReceipt` lahir dari intake Billing dan tidak punya jalur manual. Memaksanya berarti membangun penerimaan manual yang sengaja tidak pernah dibangun — keputusan tersendiri, bukan efek samping |
| Kode kejadian akuntansi untuk pendapatan sewa | **Bukan wewenang Finance sepihak.** Setiap kode wajib diratifikasi Accounting, mengikuti pola `FIN-DEC-053` dkk. Dicatat sebagai `FIN-OQ-044` |
| Definisi kelompok umur piutang tersendiri | Dipakai ulang dari `ReceivableAgingBuckets` supaya kedua laporan umur piutang dapat dibandingkan |

---

# AMENDMENT REVISI 14 — Jalur Pengiriman, Buku Mutasi, dan Cutover (`FIN-DEC-111`..`FIN-DEC-137`)

| Field | Nilai |
|---|---|
| Pemicu | `/grill-me` closure pass 1 Oktober 2026 menjawab balasan Accounting `accounting/evidence/16` (lima pertanyaan balik 16.1–16.5), lalu dua impact scan terarah yang menemukan celah lebih besar daripada pertanyaannya |
| Keputusan yang diturunkan | `FIN-DEC-111`..`FIN-DEC-137` (27 keputusan; `FIN-DEC-117` dan `FIN-DEC-119` `superseded`, rumus `FIN-DEC-127` digantikan `FIN-DEC-132`) |
| Keputusan arsitektur baru | `FIN-DES-078`..`FIN-DES-091` — seluruhnya **`draft`** |
| Dampak skema | **BESAR.** **Delapan tabel baru**, **dua tabel berjalan diperbarui** (`FinReceivable`, `FinSupplierPayable`), **empat migration** |
| Dampak runtime | **ADA.** **Tiga hosted service baru** didaftarkan di blok `runBackgroundJobs` — yang pertama bagi modul Finance. Dibangun dalam keadaan mati |
| Dampak hak akses | **ADA.** Tiga resource baru beserta action-nya — lihat `L.9` |
| Gerbang yang menahan implementasi | `FIN-OQ-051` (wewenang migration), `FIN-OQ-045`/`047`/`048` (persetujuan Accounting). **Diperbarui revisi 15:** ~~`FIN-OQ-077` (paket pembaca spreadsheet)~~ dan ~~`FIN-OQ-075` (aturan berkas bukti)~~ **sudah tertutup** oleh `FIN-DEC-140` dan `FIN-DEC-139`; penggantinya `FIN-OQ-081` yang menahan **bagian XLSX saja** — lihat bagian `M` |
| Nilai yang sengaja kosong | `FIN-OQ-074` (angka ambang) dan `FIN-OQ-076` (jumlah tagihan lama) — **data konfigurasi**, tidak dikarang di desain ini |

## L.1 Apa yang diperiksa pada source

Impact scan read-only tercatat lengkap pada `01-existing-capability-map.md` bagian **18** dan **19**,
backend `7f8c3014` dan frontend `0b54fdce6`. Manifest sebelum revisi ini masih mencatat
`7811c048`/`a31da3c21`; selisih itu **sudah** ditutup kedua bagian tersebut, dan manifest revisi 14
memperbaruinya.

Enam temuan yang **membentuk** desain ini, bukan sekadar melatarinya:

| # | Temuan | Bukti | Akibat pada desain |
|---:|---|---|---|
| 1 | Finance **belum punya jalur pengiriman apa pun** ke Accounting. Nol hosted service Finance terdaftar | `Program.cs:940-953` — sebelas hosted service, tidak satu pun milik Finance | `FIN-DES-078`; seluruh janji "G4 siap" pada `evidence/15`/`21` menjadi bersyarat |
| 2 | Pembayaran langsung piutang **tidak meninggalkan riwayat bertanggal** | `FinanceReceivableService.cs:621-701` — mengubah `OutstandingAmount` tanpa baris `FinReceipt`/`FinReceiptAllocation` | `FIN-DES-079`; rumus "asli − alokasi − penyesuaian − penghapusan" **gugur** |
| 3 | Pembayaran langsung utang supplier bocor dengan bentuk yang **sama** | `FinanceSupplierPayableService.cs:207-274`; `bankAccountId`/`paymentMethod`/`notes` diterima lalu dibuang | `FIN-DES-079`, `FIN-DES-085` |
| 4 | Rekap kas harian menghitung kas dari **shift Billing tanpa melihat statusnya**, dan penutupannya tidak memeriksa shift | `FinanceCashManagementService.cs:415,499,585-611` | `FIN-DES-081`; rekap diturunkan menjadi laporan operasional |
| 5 | `FinReceivable` **tidak dapat** menampung tagihan tanpa Billing | `SourceHandoffKey`/`SourceHandoffId`/`InvoiceId` `Guid` non-nullable; `IX_FinReceivable_SourceHandoffKey` unik | `FIN-DES-089`; kolom menjadi nullable bersyarat |
| 6 | `AccountingDate` dihitung dari UTC pada **20 titik**, ditambah batas hari rekap kas | capability map 18.2; `FinanceCashManagementService.cs:409` | `FIN-DES-082`; 21 titik |

Dua fakta yang **menguntungkan** dan ikut memperkecil desain:

| Fakta | Bukti | Manfaat |
|---|---|---|
| Kotak masuk Accounting menerima ruas tambahan tanpa menolaknya | `ReceiveAccountingEventRequest.AdditionalFields` ber-`[JsonExtensionData]` | Dimensi shift dan metode dapat dikirim **tanpa** menunggu Accounting mengubah kodenya — yang ditunggu hanya persetujuan kontraknya (`FIN-OQ-045`) |
| `StageEventAsync` sudah menaikkan `SourceVersion` otomatis | `FinanceAccountingOutboxService.cs:89-97` | Pernyataan ulang saldo (`FIN-DEC-114`) **tidak** butuh mekanisme versi baru |

## L.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini | Catatan |
|---|---|:---:|---|---|
| Mutasi saldo piutang, utang supplier, dan kas | **Finance Management** | Ya | **Ya — tiga tabel baru**, karena belum ada pemiliknya | Bukan duplikasi: tidak ada tabel riwayat saldo di modul mana pun |
| Pemetaan kelompok saldo ke kode akun control | **Finance Management** | Ya | **Ya — tabel baru** | Isi kodenya **milik Accounting** (bagan akun G2); yang dimiliki Finance hanya pemetaannya |
| Bagan akun dan aturan posting | Accounting Management | **Tidak** | **Tidak** | Finance hanya menyebut kode akun control sebagai teks, tidak pernah menyimpan bagan akunnya |
| Saldo dan mutasi rekening bank | **Accounting Management** | **Tidak** | **Tidak** | `FIN-DEC-137` — Finance menyimpan master rekening dan identitas rekening pada transaksi, **bukan** saldonya |
| Shift kasir (`BilCashierShift`) | Billing Kasir | Ya — **baca saja** | **Tidak** | Nol tulisan ke tabel `Bil*`, mengikuti `FIN-OOS-001`..`004` |
| Rekening bank (`MstBankAccount`) | Finance Management | Ya — dipakai ulang | **Tidak** | Sudah ada; dipakai sebagai sumber dana pembayaran |
| Kas kecil (`FinPettyCashBudget`) | Finance Management | Ya — dibaca snapshot | **Tidak** | `FIN-DEC-133` melarang pembayaran supplier memotong anggaran kas kecil |
| Utang jasa medis (`FinMedicalServicePayable`) | Finance Management | Ya — dibaca snapshot | **Tidak** | `FIN-DEC-122`; nol penulis hari ini, snapshot mengirim `0.00` |
| Berkas bukti pembayaran | **Finance Management** | Ya | **Ya — tabel metadata baru** | `FinReceivableDocument` **tidak** dipakai ulang (`FIN-DEC-135`) — tujuannya kelengkapan klaim penjamin |
| Pola unggah berkas dan akar penyimpanan | Platform (konfigurasi aplikasi) | Ya — **polanya** | **Tidak** | `FileStorage:UploadRootPath` dan `UseStaticFiles` dipakai ulang; kelas unggah milik HR **tidak** dipakai |
| Ambang nilai pembayaran langsung | **Finance Management** | Ya | **Ya — tabel master baru** | `FIN-DEC-134` |
| Saldo awal cutover sisi Finance | **Finance Management** | Ya | **Ya — tabel baru** | Angkanya **wajib sama** dengan saldo awal manual Accounting (G5); Finance tidak membaca tabel Accounting |
| Piutang sewa non-pasien (`FinNonPatientReceivable`) | Finance Management | **Tidak** oleh amandemen ini | **Tidak** | Sengaja tidak disentuh; `FIN-OQ-069` belum dijawab |

## L.3 Keputusan arsitektur baru

### `FIN-DES-078` — Tiga hosted service terpisah, satu gerbang konfigurasi, dibangun mati

`FIN-DEC-118` membuka kembali `EPIC FIN-12` sebagai paket tiga bagian. Desain ini memecahnya menjadi
**tiga hosted service terpisah**, bukan satu worker serba bisa:

| Hosted service | Tugas | Irama |
|---|---|---|
| `FinanceAccountingDispatchWorker` | Mengirim baris `FinAccountingEventOutbox` berstatus `PENDING` ke kotak masuk Accounting, mencatat percobaan pada `FinAccountingEventAttempt` | Berkala, jeda dari konfigurasi |
| `FinanceSubledgerSnapshotSchedulerHostedService` | Memicu snapshot saldo periode sebelumnya, lalu memeriksa kebutuhan pernyataan ulang | Harian pukul **00.05 WIB**; snapshot periode baru hanya pada tanggal 1 |
| `FinanceCashierShiftMarkerSchedulerHostedService` | Memanggil sinkronisasi penanda shift (pembukaan, penutupan, pembalikan) | Berkala, jeda dari konfigurasi |

**Kenapa dipecah tiga.** Ketiganya punya irama, bentuk kegagalan, dan gerbang yang berbeda.
Pengiriman tertahan `FIN-OQ-045`/`047` dan kredensial G3; penjadwal snapshot tertahan `FIN-DEC-113`
dan G2; pemicu penanda shift tidak tertahan apa pun. Menyatukannya membuat satu gerbang mematikan
tiga pekerjaan yang tidak saling bergantung.

**Dibangun dalam keadaan mati.** Ketiganya didaftarkan di dalam blok `runBackgroundJobs` yang sudah
ada pada `Program.cs:940`, mengikuti `AccAccountingEventSchedulerHostedService`. Masing-masing
membaca `Enabled` dari options-nya dan **berhenti dengan satu baris log** bila mati — pola yang sama
persis dengan penjadwal Accounting. Nilai bawaannya **mati**, sehingga menambahkan kode ini **tidak**
mengubah perilaku lingkungan mana pun sebelum seseorang menyalakannya.

| Gerbang yang berada di dalam kode, bukan hanya di konfigurasi | Perilaku |
|---|---|
| Penanda shift (`PENUTUPAN-`, `PEMBALIKAN-PENUTUPAN-`, `PEMBUKAAN-SHIFT-KASIR`) | **Dilewati** worker pengiriman — tetap `PENDING`, `AttemptCount` tidak bertambah — sampai Accounting menyatakan G6 siap (`FIN-OQ-035`, `FIN-OQ-047`). Mempertahankan `FIN-DES-059` apa adanya |
| Kode yang belum diratifikasi Accounting | Dilewati dengan alasan yang sama, mengikuti pola `FIN-OQ-026` |

Jadi ada **dua lapis**: satu gerbang konfigurasi untuk seluruh pengiriman, dan satu daftar kode yang
tetap dilewati walaupun pengiriman sudah hidup. Lapis kedua **MUST NOT** dihapus ketika lapis
pertama dinyalakan.

**Kredensial (G3) bukan bagian desain ini.** Mekanisme akun layanan masih terbuka bersama Platform
dan Accounting. Worker dirancang mengambil kredensialnya dari konfigurasi, dan **MUST NOT**
menanamkan kredensial apa pun di source.

### `FIN-DES-079` — Tiga buku mutasi per agregat, bukan satu tabel polimorfik

`FIN-DEC-123` menuntut buku mutasi untuk Piutang dan Utang supplier. `FIN-DEC-132` menambahkan
kebutuhan yang sama untuk kas. Desain ini membuat **tiga tabel**:

| Tabel | Agregat induk | Kenapa terpisah |
|---|---|---|
| `FinReceivableMovement` | `FinReceivable` | FK sungguhan, non-nullable |
| `FinSupplierPayableMovement` | `FinSupplierPayable` | FK sungguhan, non-nullable |
| `FinCashMovement` | **tanpa agregat induk** | Kas bukan baris tabel; ia posisi yang dihitung |

**Satu tabel polimorfik ditolak.** Pola `FinPaymentAllocation` (FK nullable + check constraint
"tepat satu terisi") memang sudah ada di blueprint ini, tetapi di sini ia merugikan: ketiga buku
punya himpunan jenis mutasi yang berbeda, dan query "posisi per tanggal" dijalankan per kelompok
saldo. FK non-nullable membuat kemustahilan mutasi tanpa induk dijaga **database**, bukan dijaga
service.

**Bentuk barisnya mengikuti `FinPettyCashBudgetMovement` yang sudah berjalan** — `Amount`,
`BalanceBefore`, `BalanceAfter`, waktu kejadian — sehingga tidak ada pola baru yang diperkenalkan.

**Satu titik tulis.** Ketiga buku ditulis **hanya** oleh `FinanceSubledgerMovementService`. Service
itu **tidak** membuka transaksi sendiri; ia dipanggil di dalam transaksi pemanggilnya, persis pola
`FinanceReceivableService.ApplyAllocationAsync` yang sudah menjadi satu-satunya penulis
`OutstandingAmount` walaupun dipanggil dari rumpun Collection.

**Daftar jalur yang MUST menulis mutasi.** Satu jalur yang terlewat membuat saldo per tanggal salah
tanpa ada yang tahu, jadi daftarnya ditulis lengkap di sini dan diuji satu per satu:

| Agregat | Jalur | Lokasi hari ini |
|---|---|---|
| Piutang | Pengakuan dari intake Billing | `FinanceBillingIntakeService.cs:437-494` |
| Piutang | Alokasi penerimaan dan pembalikannya | `FinanceReceivableService.ApplyAllocationAsync` / `ReverseAllocationAsync` |
| Piutang | Potongan PPh 23 dan biaya bank (memanggil alokasi tersendiri) | `FinanceReceiptService.cs:611,725` |
| Piutang | Penyesuaian disetujui | `FinanceReceivableService.cs:310,315` |
| Piutang | Penghapusan — jenjang approval maupun langsung | `FinanceReceivableService.cs:498,742` |
| Piutang | **Pembayaran langsung** | `FinanceReceivableService.cs:649` |
| Piutang | **Pembukaan item migrasi** | baru, `FIN-DES-089` |
| Utang supplier | Pembuatan utang | `FinanceSupplierPayableService.cs:99-139` |
| Utang supplier | Pembayaran lewat dokumen, satu baris per alokasi | `FinancePaymentService.cs:575` |
| Utang supplier | **Pembayaran langsung** | `FinanceSupplierPayableService.cs:239` |
| Utang supplier | Penyesuaian disetujui | `FinanceSupplierPayableService.cs:450,455` |
| Utang supplier | **Pembukaan item migrasi** | baru, `FIN-DES-089` |
| Kas | Shift kasir mencapai `CLOSED`/`REVIEWED` | baru, dari sinkronisasi penanda shift |
| Kas | Penerimaan tunai langsung piutang | baru, `FIN-DES-085` |
| Kas | Pengeluaran tunai — pembayaran langsung **dan** `FinPayment` bermetode `CASH` | baru, `FIN-DES-085` |
| Kas | Setoran bank `POSTED`/`VERIFIED` dan pembatalannya | `FinanceCashManagementService` |
| Kas | Saldo awal cutover | baru, `FIN-DES-088` |

**Satu jalur sengaja belum dibuat.** Utang jasa medis (`FinMedicalServicePayable`) **tidak** mendapat
buku mutasi, karena ia **tidak punya penulis apa pun** hari ini (`FinancePaymentService.cs:103,112`;
`BE-FIN-021` `BLOCKED`). Snapshot-nya membaca tabel apa adanya dan mengirim `0.00` (`FIN-DEC-122`).
Ketika `BE-FIN-021` dibangun, buku mutasinya **MUST** dibangun bersamaan — `FIN-DES-091`.

### `FIN-DES-080` — Pemetaan akun control berkelompok dan bersegmen, gagal tertutup

`FIN-DEC-113` menuntut satu baris saldo per akun control lewat pemetaan terkonfigurasi. Bentuk yang
harus dijawab: bila bagan akun sah memecah Piutang menjadi dua akun (pasien pribadi dan penjamin),
pemetaan **kelompok → satu kode** tidak cukup. Karena itu `FinSubledgerControlAccountMap` memetakan
**kelompok saldo + segmen → kode akun control**:

| Kelompok saldo | Segmen yang sah | Asal nilai segmen |
|---|---|---|
| `PIUTANG` | `PAYER`, `PATIENT_GUARANTOR`, `EMPLOYEE_BENEFIT` | `FinReceivableDebtorTypes` yang sudah ada |
| `UTANG-SUPPLIER` | `(seluruh)` | Belum ada sumbu pemecah yang disepakati |
| `KAS-KASIR`, `KAS-KECIL` | `(seluruh)` | Kas tidak punya sumbu debitur |
| `UTANG-JASA-MEDIS` | `DOCTOR`, `NURSE`, `OTHER_PRACTITIONER` | `FinMedicalServicePayeeTypes` yang sudah ada |

Segmen `(seluruh)` disimpan sebagai `NULL`, artinya satu akun menanggung seluruh kelompok.

**Gagal tertutup, dan cakupannya diperiksa menyeluruh.** Snapshot **MUST** menolak terbit — nol baris
outbox, bukan sebagian — bila salah satu keadaan ini terjadi:

| Keadaan | Kenapa ditolak |
|---|---|
| Sebuah kelompok tidak punya baris pemetaan aktif sama sekali | Periode Accounting akan tertahan "belum menerima saldo" |
| Sebuah kelompok memetakan **sebagian** segmennya saja | Saldo segmen yang tidak terpetakan hilang tanpa jejak — bentuk kegagalan paling berbahaya, karena totalnya tetap terlihat wajar |
| Satu kelompok punya baris `NULL` **dan** baris bersegmen sekaligus | Dua tafsir yang bertabrakan; nilainya terhitung dua kali |
| Satu kode akun control dipakai dua baris pemetaan | Accounting menerima dua saldo untuk satu akun |

Tiga yang pertama dijaga service beserta pesan yang menyebut kelompok dan segmennya; yang keempat
dijaga unique index.

**Yang TIDAK dilakukan pemetaan ini.** Ia **tidak** menyimpan nama akun, tipe akun, maupun saldo
normalnya. Seluruhnya milik bagan akun Accounting (G2). Yang disimpan Finance hanya kodenya sebagai
teks, persis seperti `SubledgerBalanceRequest.ControlAccountCode` hari ini.

### `FIN-DES-081` — Kas Kasir dihitung dari buku mutasi kas; rekap harian menjadi laporan

`FIN-DEC-124`, `125`, `132`, dan `133` bersama-sama memindahkan sumber kebenaran Kas Kasir.

| Hal | Sebelum | Sesudah |
|---|---|---|
| Sumber angka yang dikirim ke Accounting | `FinDailyCashSnapshot.ClosingBalance` hari tertutup terakhir | **Posisi dihitung dari `FinCashMovement`** sampai tanggal akhir periode (WIB) |
| Kedudukan rekap kas harian | Dasar saldo ke Accounting | **Laporan operasional** untuk petugas kas |
| Penutupan rekap harian | Direncanakan menjadi syarat snapshot (`FIN-DEC-119`) | **Bukan** syarat; boleh ditutup walau shift belum final (`FIN-DEC-124`) |
| Pengeluaran kas | Diketik petugas (`DisbursementAmount`) | **Dihitung** dari mutasi kas keluar bertanggal |

Rumus final (`FIN-DEC-132` di atas `FIN-DEC-127` dan `FIN-DEC-128`):

```text
Kas Kasir pada akhir periode P
  = saldo awal cutover  (FinOpeningBalance, kelompok KAS-KASIR)
  + Σ kas masuk   dari shift CLOSED/REVIEWED       bertanggal <= akhir P
  + Σ kas masuk   dari penerimaan tunai langsung    bertanggal <= akhir P
  − Σ kas keluar  dari pembayaran tunai             bertanggal <= akhir P
  − Σ setoran bank POSTED/VERIFIED                  bertanggal <= akhir P
```

Seluruh tanggal adalah **tanggal WIB** (`FIN-DES-082`), dan keempat sumbu itu **adalah** baris
`FinCashMovement` — bukan empat query terpisah ke empat tabel. Itulah gunanya buku mutasi kas.

**Satu jebakan yang dihindari sengaja.** Pengeluaran tunai lewat `FinPayment` **MUST NOT** dijumlah
dari alokasinya: `NetTransferAmount = TotalAmount − DeductionAmount + AdditionAmount −
DepositAppliedAmount` (`FinPayment.cs:13-15`), sehingga menjumlah alokasi akan **melebih-hitung** kas
keluar setiap kali ada potongan atau deposit retur terpakai. Mutasi kas untuk `FinPayment` bermetode
`CASH` karena itu bernilai **`NetTransferAmount`**, satu baris per pembayaran — berbeda dari mutasi
utang yang satu baris per alokasi. Keduanya memang menjawab pertanyaan yang berbeda.

**Pernyataan ulang jatuh sendiri.** Shift yang baru tertutup menulis mutasi kas **bertanggal tanggal
shift**. Bila tanggal itu berada di periode yang snapshot-nya sudah terbit, posisi periode itu
berubah, dan penjadwal menerbitkan ulang **hanya** akun yang nilainya berubah dengan `SourceVersion`
lebih tinggi (`FIN-DEC-114`). Tidak ada pembukaan kembali rekap harian, dan tidak ada koreksi
berantai antarhari — inilah yang dibeli dengan menurunkan rekap harian menjadi laporan.

**Selisih yang MUST ditampilkan.** Karena rekap harian dan snapshot kini dua perhitungan berbeda,
keduanya dapat berselisih secara sah. `FIN-DEC-125` mewajibkan selisihnya **ditampilkan sebagai
informasi**, bukan disembunyikan — permukaan bacanya pada `L.8`.

### `FIN-DES-082` — Tanggal WIB lewat helper lokal Finance, 21 titik

`FIN-DEC-116` menetapkan seluruh `AccountingDate` dan batas periode memakai tanggal WIB.

| Yang dipertimbangkan | Keputusan |
|---|---|
| Memperluas `Helpers/AppDateTimeHelper.cs` | **Ditolak.** Ia berkas bersama, dan namespace-nya bersarang ganda (`QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers`) — cacat yang akan ikut terbawa setiap pemakai baru. Memperbaikinya menyentuh source di luar scope Finance |
| Helper lokal milik Finance | **Dipilih.** `FinanceBusinessDate`, statis, satu tempat, dengan cadangan `SE Asia Standard Time` persis pola `AdministrationFeePolicyService.ResolveBusinessTimeZone()` |

Preseden source mendukung bentuk ini: `AdministrationFeePolicyService`, `NumberSeriesAllocator`, dan
`InpatientRoomChargeCalculationService` masing-masing sudah punya salinannya sendiri. Desain ini
**mengikuti** preseden itu dan **mencatat utang tekniknya**: empat salinan menjadi lima, dan
penyatuannya **MUST** menjadi task tersendiri lintas modul, bukan efek samping amandemen Finance.

**21 titik yang MUST berubah** — 20 titik `AccountingDate` (capability map 18.2), ditambah batas hari
rekap kas (`FinanceCashManagementService.cs:409,617`) dan batas akhir periode snapshot piutang
(`FinanceSubledgerSnapshotService.cs:104`) yang hari ini berzona nol.

Satu hal **tidak** berubah: `EventOccurredAt` tetap `DateTimeOffset` UTC. Yang berpindah ke WIB
adalah **tanggal akuntansi**, bukan tanda waktu kejadian.

### `FIN-DES-083` — Dimensi shift dan metode dibawa payload, bukan kolom outbox baru

`FIN-DEC-111` mempertahankan satu kejadian per kuitansi ditambah nomor shift dan metode bayar;
`FIN-DEC-120` menetapkan kuitansi pembalik memakai shift saat pembalikan terjadi.

| Yang dipertimbangkan | Keputusan |
|---|---|
| Kolom baru pada `FinAccountingEventOutbox` | **Ditolak.** Kedua dimensi ini tidak dipakai idempotensi (kuncinya tetap `SourceTransactionId` + `EventTypeCode` + `SourceVersion`) dan tidak dipakai saringan baca. Kolom baru pada tabel berjalan tanpa pemakai adalah biaya tanpa manfaat |
| Dibawa di `PayloadJson` | **Dipilih.** Ditambahkan pada `BuildPayloadJson`; kotak masuk Accounting menerimanya lewat `AdditionalFields` tanpa perubahan kode di sisi mereka |

Ruas yang ditambahkan: `CashierShiftId`, `CashierShiftNumber`, `PaymentMethodCode`,
`PaymentMethodAccountId`, dan `ReversalOfSourceTransactionId`. Seluruhnya **sudah tersimpan** pada
`FinReceipt` (`FinanceReceiptService.cs:105-111,170`), jadi tidak ada data baru yang perlu
dikumpulkan.

**Shift pada kuitansi pembalik.** Kode hari ini menyalin `CashierShiftId` dari handoff **pembalikan**
(`FinanceReceiptService.cs:165-180`) — dan `FIN-DEC-120` menyatakan itulah yang benar, karena uang
fisik keluar dari laci shift itu. Jadi perilaku kode **tidak berubah**; yang berubah hanya contoh
pada `FIN-DEC-111` yang semula menulis "shift yang sama". Rujukan ke kuitansi asli tetap dibawa lewat
`ReversalOfReceiptId` yang sudah ada dan ikut masuk payload.

Kejadian yang mendapat kedua dimensi: `PENERIMAAN-KASIR`, `PEMBALIKAN-PENERIMAAN-KASIR`,
`PENERIMAAN-UANG-MUKA`, `PEMBALIKAN-PENERIMAAN-UANG-MUKA`, serta `PENERIMAAN-PIUTANG` dan
`PEMBAYARAN-HUTANG-SUPPLIER` — dua yang terakhir mendapat metode dan sumber dana saja, karena
keduanya tidak punya shift.

### `FIN-DES-084` — Penanda pembukaan shift memakai pola siklus yang sudah ada

`FIN-DEC-115` dan `FIN-DEC-121` menambah satu kode: `PEMBUKAAN-SHIFT-KASIR`, bernilai nol,
diterbitkan saat Finance pertama kali melihat shift **belum final**.

| Hal | Isi |
|---|---|
| "Belum final" | Seluruh status selain `CLOSED` dan `REVIEWED`, yaitu `OPEN`, `HANDED_OVER`, `REOPENED`, `CLOSED_WITH_VARIANCE`, `PERLU_TINDAK_LANJUT` (`FIN-DEC-121`) |
| `SourceTransactionId` | Nomor shift — sama dengan kedua penanda yang sudah ada |
| `SourceVersion` | Nomor siklus: jumlah penanda pembalik yang sudah terbit untuk shift itu ditambah satu. **Pola yang sama persis** dengan `SyncCashierShiftClosureMarkersAsync` hari ini |
| `AccountingDate` | Tanggal shift (dari `OpenedAt`) dalam WIB — konvensi yang sama dengan `SELISIH-KAS-*` |
| Daftar nilai nol | Ditambahkan ke `ZeroAmountAllowedEventTypes` (`FinAccountingEventOutbox.cs:182-186`) |
| Gerbang | `FIN-OQ-047` — belum diratifikasi Accounting dan belum masuk daftar nilai nol **mereka**. Pengirimannya dilewati worker sampai itu turun |

Idempotensinya ikut dari unique index outbox yang sudah ada: satu shift pada satu siklus hanya
menghasilkan satu penanda pembukaan, berapa kali pun sinkronisasi berjalan.

**Pasangan yang terbentuk.** Satu siklus shift menghasilkan paling banyak satu `PEMBUKAAN-`, satu
`PENUTUPAN-`, dan — bila dibuka kembali — satu `PEMBALIKAN-PENUTUPAN-`. Accounting menahan tutup
bulan selama ada `PEMBUKAAN-` tanpa `PENUTUPAN-` pada siklus yang sama. Itulah yang membuat
`ACC-DEC-065` dapat ditegakkan **tanpa** Accounting membaca tabel Billing.

### `FIN-DES-085` — Metode, sumber dana, dan bukti dibawa baris mutasi

`FIN-DEC-126` dan `FIN-DEC-130` menuntut pembayaran langsung piutang maupun utang menyimpan metode,
sumber dana, catatan, dan bukti, dengan satu mekanisme untuk tunai dan non-tunai.

| Yang dipertimbangkan | Keputusan |
|---|---|
| Kolom baru pada `FinReceivable`/`FinSupplierPayable` | **Ditolak.** Agregatnya dapat menerima banyak pembayaran; metode adalah sifat **setiap pembayaran**, bukan sifat piutang atau utangnya |
| Tabel pembayaran langsung tersendiri | **Ditolak.** Ia akan menjadi kembaran buku mutasi — data, tanggal, dan nilai yang sama |
| Dibawa baris `FinReceivableMovement`/`FinSupplierPayableMovement` | **Dipilih.** Satu pembayaran langsung = satu baris mutasi yang memang sudah wajib ada (`FIN-DEC-123`), ditambah empat ruas |

Ruas yang dibawa baris mutasi: `PaymentMethodCode`, `FundingSourceType` + `FundingSourceId`
(rekening bank atau kas), `ReferenceNumber`, dan `ProofId`. Mutasi yang bukan pembayaran
mengosongkan seluruhnya.

**Hubungan dengan kas.** Mutasi bermetode `CASH` melahirkan **satu baris `FinCashMovement`** pada
transaksi yang sama: masuk untuk penerimaan piutang, keluar untuk pembayaran utang. Keduanya
menambah atau mengurangi **Kas Kasir** (`FIN-DEC-127`, `FIN-DEC-133`); anggaran kas kecil **tidak**
pernah tersentuh jalur ini.

**Ambang (`FIN-DEC-131`, `FIN-DEC-134`).** Pembayaran langsung di atas ambang **ditolak** beserta
pesan yang mengarahkan ke jalur `FinPayment` berjenjang. Ambangnya satu nilai rupiah yang berlaku
sama untuk piutang dan utang, dibaca dari `MstDirectPaymentThreshold` (`FIN-DES-086`).

**Yang diterima sadar.** Pembayaran yang dipecah-pecah agar tetap di bawah ambang **tidak**
tertangkap otomatis — `FIN-DEC-134` menolak kriteria "berisiko" pada rilis ini. Mitigasinya jejak
mutasi dan laporan, bukan blokir. Dicatat terbuka, bukan dianggap tidak ada.

### `FIN-DES-086` — Ambang disimpan sebagai master berjejak, bukan appsettings

`FIN-DEC-134` menuntut ambang yang dapat diubah pejabat berwenang dengan alasan dan jejak. Itu
meniadakan `appsettings.json`: berkas konfigurasi tidak punya pemilik perubahan, tidak punya alasan,
dan tidak tercatat logger.

`MstDirectPaymentThreshold` karena itu adalah **tabel master dengan satu baris aktif**, memuat
`Amount`, `ChangeReason` yang **wajib**, dan kolom audit `IdentityModel` yang menjawab siapa dan
kapan. Perubahannya dicatat logger seperti Update lain.

**Yang ditolak beserta alasannya.** Tabel riwayat perubahan ambang **tidak** dibuat: kolom audit
sudah menjawab perubahan terakhir dan logger menyimpan jejaknya. Riwayat penuh dibuat bila pemilik
menuntut dapat menelusuri setiap perubahan ambang di masa lalu — pertimbangan yang sama dengan tabel
riwayat status klaim yang ditolak pada revisi 13.

Nilai awalnya **tidak ditetapkan desain ini** (`FIN-OQ-074`). Tanpa baris aktif, seluruh pembayaran
langsung **ditolak fail-closed** beserta pesan yang menyebut ambang belum ditetapkan — bukan
dianggap tak terbatas.

### `FIN-DES-087` — Bukti pembayaran: tabel metadata milik Finance, pola unggah dipakai ulang

`FIN-DEC-135` menetapkan Finance membuat layanan penyimpanan buktinya sendiri.

| Hal | Keputusan |
|---|---|
| `FinReceivableDocument` dipakai ulang | **Tidak.** Ia melacak kelengkapan berkas klaim penjamin, tidak punya kolom berkas, dan komentarnya sendiri melarang dikaitkan dengan pengakuan nilai |
| Kelas unggah HR (`WorkflowFileStorageService` dkk.) dipakai langsung | **Tidak.** Melintasi batas modul |
| Pola dan konfigurasinya dipakai ulang | **Ya.** `FileStorage:UploadRootPath` dan `UseStaticFiles` (`Program.cs:1391-1419`) sudah berjalan; Finance menulis `FinanceTransactionProofService` sendiri di atasnya |
| Layanan berkas bersama dari Platform | Belum ada. Bila kelak ada, **Finance** yang memigrasikan |

`FinTransactionProof` menyimpan metadata saja: jenis, nama berkas asli, nama berkas tersimpan, jalur
relatif, tipe media, ukuran, dan pengunggah. Berkasnya sendiri berada di luar database, mengikuti
pola yang sudah berjalan.

Bukti terikat ke **tepat satu** baris mutasi lewat `ProofId` pada mutasi itu. Satu bukti **tidak
dapat** dipakai dua pembayaran — dijaga unique index pada `ProofId` di kedua tabel mutasi.

Jenis dan ukuran berkas yang diterima, lama simpan, serta siapa boleh melihat dan menggantinya
**belum ditetapkan** (`FIN-OQ-075`). Sampai itu turun, bagian **unggah** desain ini **MUST NOT**
diimplementasikan; bagian mutasinya tidak tertahan.

### `FIN-DES-088` — Saldo awal cutover: satu tabel untuk seluruh kelompok, sekali kunci

`FIN-DEC-128` menuntut saldo awal Kas Kasir yang diinput manual, disetujui, bernilai sama dengan
saldo awal manual Accounting, dan hanya boleh diisi sekali.

`FinOpeningBalance` menampung **seluruh kelompok saldo**, bukan hanya Kas Kasir, karena gerbang G5
menuntut hal yang sama untuk setiap akun control:

| Kelompok | Isi saldo awalnya | Alasan |
|---|---|---|
| `KAS-KASIR` | **Nominal**, diketik dan disetujui | Kas fisik tidak punya rincian item |
| `KAS-KECIL` | **Nominal** | Alasan yang sama |
| `PIUTANG`, `UTANG-SUPPLIER` | **`0.00`**, rinciannya datang dari item migrasi (`FIN-DES-089`) | `FIN-DEC-129` memilih item bertagihan, bukan nominal gelondongan |
| `UTANG-JASA-MEDIS` | **`0.00`** | Nol penulis hari ini (`FIN-DEC-122`) |

Barisnya berstatus `DRAFT` → `APPROVED` → `LOCKED`. Sesudah `LOCKED` nilainya **tidak dapat** diubah;
koreksi menuntut keputusan baru dan jalur tersendiri. Satu kelompok hanya boleh punya satu baris
aktif — dijaga unique index.

**Kenapa `PIUTANG` bernilai nol dan bukan total migrasi.** Bila keduanya diisi, saldo awal terhitung
dua kali: sekali sebagai nominal, sekali lagi sebagai mutasi pembuka item migrasi. Tabel ini
mencatatnya **eksplisit** sebagai nol beserta alasannya, bukan membiarkan barisnya kosong — supaya
pembaca berikutnya tidak menyangka saldo awal piutang terlupa diisi.

### `FIN-DES-089` — Item migrasi: penandanya FK batch; kolom Billing menjadi nullable bersyarat

`FIN-DEC-129` menempatkan tagihan lama sebagai item biasa di tabel Finance, berpenanda migrasi,
dibuka lewat mutasi pembuka. `FIN-DEC-136` menetapkan jalannya: spreadsheet, divalidasi, disetujui
per batch.

**Penandanya bukan kolom boolean.** `FinReceivable` dan `FinSupplierPayable` mendapat satu kolom
`OpeningItemBatchId` (FK nullable ke `FinOpeningItemBatch`). Terisi berarti item migrasi; kosong
berarti item normal. Satu kolom menjawab dua pertanyaan sekaligus — apakah ia migrasi, dan dari batch
mana — sehingga tidak ada penanda boolean yang dapat berselisih dari FK-nya.

**Kolom asal Billing menjadi nullable bersyarat.** Inilah bagian paling berisiko amandemen ini,
karena menyentuh tabel yang sudah berjalan:

| Kolom `FinReceivable` | Sebelum | Sesudah |
|---|---|---|
| `SourceHandoffKey`, `SourceHandoffId`, `InvoiceId` | `Guid` non-nullable | `Guid?` nullable |
| `CK_FinReceivable_OpeningItem` | — | **Baru**: ketiganya terisi **dan** `OpeningItemBatchId` kosong, **atau** ketiganya kosong **dan** `OpeningItemBatchId` terisi |
| `IX_FinReceivable_SourceHandoffKey` | Unik, filter `IsDelete = false` | Unik, filter `IsDelete = false AND "SourceHandoffKey" IS NOT NULL` |

Invariant "piutang pasien wajib berasal dari serah terima Billing" **tetap ditegakkan database**;
yang berubah hanya syaratnya menjadi bersyarat pada jenis barisnya. Ini **berbeda** dari melonggarkan
invariant: baris non-migrasi tetap wajib lengkap, dan baris migrasi tetap wajib punya batch.

> **Hubungan dengan `FIN-DEC-101`.** Piutang sewa non-pasien dulu **ditolak** masuk `FinReceivable`
> dengan alasan invariant ini. Keputusan itu **tidak dibuka ulang**: sewa tetap punya tabelnya
> sendiri. Yang diizinkan di sini hanya baris migrasi dari batch bersetujuan — bukan jenis piutang
> baru, dan bukan jalur input manual harian. `FIN-OQ-069` (apakah piutang sewa lama ikut
> dimigrasikan) **tidak** dijawab desain ini.

**Migrasi tidak menerbitkan kejadian.** `FIN-DEC-129` butir 3 melarangnya, sedangkan jalur pembuatan
utang supplier hari ini menerbitkan `PENGAKUAN-HUTANG-SUPPLIER` **tanpa syarat**
(`FinanceSupplierPayableService.cs:125-135`). Karena itu kedua jalur pembuatan mendapat parameter
eksplisit `isOpeningItem`; bila benar, **nol** baris outbox ditulis dan yang ditulis hanya mutasi
pembuka. Parameter itu **MUST** bernilai salah secara bawaan, sehingga jalur normal tidak dapat
diam-diam berhenti menerbitkan kejadian.

**Alur batch.** `DRAFT` → `VALIDATED` → `APPROVED` → `LOCKED`, dengan rekonsiliasi sebagai syarat
perpindahan ke `APPROVED`. Rinciannya pada `contracts/state-transition-matrix.md` bagian `F`.

### `FIN-DES-090` — Rekonsiliasi batch dibandingkan terhadap angka yang dinyatakan, bukan dibaca dari Accounting

`FIN-DEC-129` butir 1 menuntut total sisa migrasi direkonsiliasi dengan saldo awal AR/AP Accounting
sebelum batch dikunci. Pertanyaan desainnya: dari mana Finance tahu angka Accounting.

| Yang dipertimbangkan | Keputusan |
|---|---|
| Finance membaca tabel saldo awal Accounting | **Ditolak.** Melintasi batas bounded context tanpa kontrak. Setiap pertukaran dengan Accounting sejauh ini lewat kontrak tertulis (`FIN-DEC-053` dst.), dan desain ini tidak menjadi pengecualian pertama |
| Accounting menyediakan jalur baca saldo awal | **Tidak diminta pada rilis ini.** Ia kontrak baru, dan `evidence/22` sudah memuat tiga permintaan. Dicatat `FIN-OQ-078` sebagai bentuk yang lebih baik di kemudian hari |
| Petugas menyatakan angkanya, sistem membandingkan | **Dipilih.** `FinOpeningItemBatch` menyimpan `DeclaredAccountingOpeningAmount` beserta rujukan dokumen saldo awal Accounting; batch **tidak dapat** `APPROVED` bila total sisa itemnya berbeda |

Kelemahannya dicatat apa adanya: angka yang dinyatakan **dapat salah ketik**, dan sistem hanya
memeriksa kedua angka itu cocok — bukan bahwa angkanya benar. Mitigasi yang tersedia tanpa kontrak
baru: rujukan dokumen wajib diisi, dan persetujuan batch adalah tindakan bernama pada satu orang.

### `FIN-DES-091` — Utang jasa medis: dibaca apa adanya, dan kewajibannya dicatat ke depan

`FIN-DEC-122` menetapkan Finance mengirim saldo utang jasa medis dari tabelnya sendiri, `0.00` selama
tabel kosong. Hari ini tabel itu **tidak punya penulis apa pun**.

| Hari ini | Ketika `BE-FIN-021` dibangun |
|---|---|
| Snapshot menjumlah `FinMedicalServicePayable` apa adanya — hasilnya `0.00` | Jumlah langsung **tidak lagi sah** sebagai posisi per tanggal |
| Nol buku mutasi | `FinMedicalServicePayableMovement` **MUST** dibangun bersamaan, beserta seluruh jalur penulisnya |
| Pemetaan akun control kelompok `UTANG-JASA-MEDIS` tetap wajib ada | Tidak berubah |

Kewajiban ini ditulis di sini supaya `BE-FIN-021` tidak dibangun tanpa buku mutasinya, lalu mewarisi
persis cacat yang amandemen ini perbaiki pada piutang dan utang supplier.

## L.4 Class diagram

Dipecah tiga supaya setiap diagram muat dibaca dalam satu layar.

### L.4.1 Buku mutasi dan bukti

```mermaid
classDiagram
    class FinReceivable {
        +Guid Id
        +Guid? SourceHandoffKey
        +Guid? InvoiceId
        +Guid? OpeningItemBatchId
        +decimal OutstandingAmount
    }
    class FinReceivableMovement {
        +Guid Id
        +Guid ReceivableId
        +string MovementType
        +decimal Amount
        +decimal BalanceBefore
        +decimal BalanceAfter
        +DateOnly BusinessDate
        +DateTimeOffset OccurredAt
        +string? PaymentMethodCode
        +string? FundingSourceType
        +Guid? FundingSourceId
        +Guid? ProofId
    }
    class FinSupplierPayable {
        +Guid Id
        +Guid? OpeningItemBatchId
        +decimal OutstandingAmount
    }
    class FinSupplierPayableMovement {
        +Guid Id
        +Guid SupplierPayableId
        +string MovementType
        +decimal Amount
        +decimal BalanceBefore
        +decimal BalanceAfter
        +DateOnly BusinessDate
        +string? PaymentMethodCode
        +Guid? ProofId
    }
    class FinTransactionProof {
        +Guid Id
        +string ProofType
        +string OriginalFileName
        +string StoredFileName
        +string RelativePath
        +string MediaType
        +long SizeBytes
    }
    FinReceivable "1" --> "0..*" FinReceivableMovement : mutasinya
    FinSupplierPayable "1" --> "0..*" FinSupplierPayableMovement : mutasinya
    FinReceivableMovement "0..1" --> "0..1" FinTransactionProof : buktinya
    FinSupplierPayableMovement "0..1" --> "0..1" FinTransactionProof : buktinya
```

### L.4.2 Kas dan saldo awal

```mermaid
classDiagram
    class FinCashMovement {
        +Guid Id
        +string MovementType
        +string Direction
        +decimal Amount
        +DateOnly BusinessDate
        +DateTimeOffset OccurredAt
        +string SourceReferenceType
        +string SourceReferenceId
        +Guid? CashierShiftId
        +Guid CorrelationId
    }
    class FinOpeningBalance {
        +Guid Id
        +string BalanceGroup
        +decimal Amount
        +DateOnly CutoverDate
        +string Status
        +string Reason
        +string AccountingReferenceDocument
        +Guid? ApprovedBy
        +DateTimeOffset? ApprovedAt
        +DateTimeOffset? LockedAt
    }
    class FinDailyCashSnapshot {
        +DateOnly CashDate
        +decimal ClosingBalance
        +string Status
    }
    FinOpeningBalance ..> FinCashMovement : titik awal perhitungan
    FinDailyCashSnapshot ..> FinCashMovement : dibandingkan, tidak menjadi sumber
```

`FinDailyCashSnapshot` digambar **bergaris putus-putus** dan sengaja tanpa relasi database: sesudah
`FIN-DES-081` ia laporan operasional yang **dibandingkan** terhadap posisi kas, bukan sumbernya.

### L.4.3 Pemetaan akun control, batch migrasi, dan pengiriman

```mermaid
classDiagram
    class FinSubledgerControlAccountMap {
        +Guid Id
        +string BalanceGroup
        +string? SegmentKey
        +string ControlAccountCode
        +bool IsActive
    }
    class FinOpeningItemBatch {
        +Guid Id
        +string BatchNumber
        +string ItemKind
        +string Status
        +DateOnly CutoverDate
        +int TotalItemCount
        +decimal TotalOutstandingAmount
        +decimal DeclaredAccountingOpeningAmount
        +string AccountingReferenceDocument
        +Guid? ApprovedBy
        +DateTimeOffset? LockedAt
    }
    class FinAccountingEventOutbox {
        +string EventTypeCode
        +string SourceTransactionId
        +string SourceVersion
        +decimal Amount
        +DateOnly AccountingDate
        +string PayloadJson
        +string DeliveryStatus
    }
    class MstDirectPaymentThreshold {
        +Guid Id
        +decimal Amount
        +string ChangeReason
        +bool IsActive
    }
    FinSubledgerControlAccountMap ..> FinAccountingEventOutbox : menentukan baris SALDO-SUBLEDGER
    FinOpeningItemBatch ..> FinAccountingEventOutbox : NOL kejadian (FIN-DEC-129)
```

Panah `FinOpeningItemBatch` digambar justru untuk menegaskan yang **tidak** terjadi: batch migrasi
tidak pernah menulis ke kotak keluar.

### Penjelasan class

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableMovement.cs` |
| Kategori | Transaksi — buku mutasi, anak `FinReceivable` |
| Tanggung jawab utama | Mencatat setiap perubahan `OutstandingAmount` beserta tanggal bisnisnya, supaya posisi piutang pada tanggal mana pun dapat dihitung ulang (`FIN-DEC-123`) |
| Field penting | `ReceivableId`, `MovementType`, `Amount`, `BalanceBefore`, `BalanceAfter`, `BusinessDate` (WIB), `OccurredAt`, `PaymentMethodCode`, `FundingSourceType`/`FundingSourceId`, `ReferenceNumber`, `ProofId`, `CorrelationId` |
| Navigation property dan relasi | Milik `FinReceivable`, `DeleteBehavior.Restrict`. `ProofId` menunjuk `FinTransactionProof`, `DeleteBehavior.Restrict` |
| Pemakaian dalam alur bisnis | Ditulis **setiap** jalur pada daftar `FIN-DES-079`; dibaca `FinanceSubledgerBalanceCalculator` dan layar riwayat piutang |
| Catatan desain | Baris **tidak pernah diubah atau dihapus**; koreksi menambah baris. `BalanceAfter` baris terakhir **MUST** sama dengan `FinReceivable.OutstandingAmount` — invariant yang dapat diuji dan menjadi alat deteksi jalur yang lupa menulis mutasi |
| Ekuivalen model lama | Tidak ada. `FinReceiptAllocation` hanya memuat alokasi, bukan seluruh sumbu perubahan saldo |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Payable/Models/FinSupplierPayableMovement.cs` |
| Kategori | Transaksi — buku mutasi, anak `FinSupplierPayable` |
| Tanggung jawab utama | Padanan `FinReceivableMovement` untuk utang supplier |
| Field penting | Sama dengan buku mutasi piutang, dengan `SupplierPayableId` sebagai induk dan `PaymentId` opsional untuk mutasi yang lahir dari `FinPayment` |
| Navigation property dan relasi | Milik `FinSupplierPayable`, `DeleteBehavior.Restrict` |
| Pemakaian dalam alur bisnis | Ditulis pembuatan utang, pembayaran dokumen (satu baris per alokasi), pembayaran langsung, penyesuaian, dan pembukaan item migrasi |
| Catatan desain | `PaymentId` **tidak** cukup menggantikan `BusinessDate`: `FinPaymentAllocation` tidak punya tanggal sendiri, dan utang berkurang saat pembayaran **disetujui**, bukan saat `PaidAt` (`FinancePaymentService.cs:575`). Tanggal bisnis karena itu disalin ke baris mutasi saat ditulis |
| Ekuivalen model lama | Tidak ada |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/CashManagement/Models/FinCashMovement.cs` |
| Kategori | Transaksi — buku mutasi kas, tanpa agregat induk |
| Tanggung jawab utama | Menjadi satu-satunya sumbu perhitungan posisi Kas Kasir (`FIN-DES-081`) |
| Field penting | `MovementType`, `Direction` (`IN`/`OUT`), `Amount`, `BusinessDate` (WIB), `OccurredAt`, `SourceReferenceType` + `SourceReferenceId`, `CashierShiftId`, `CorrelationId` |
| Navigation property dan relasi | **Nol FK.** Rujukan ke shift, setoran, pembayaran, dan penerimaan disimpan sebagai pasangan jenis dan id tanpa FK, karena sumbernya melintasi submodul dan satu di antaranya milik Billing |
| Pemakaian dalam alur bisnis | Ditulis saat shift mencapai keadaan final, saat penerimaan dan pembayaran tunai, saat setoran bank diposting, dan sekali saat saldo awal cutover dikunci |
| Catatan desain | **Idempotensi wajib**: unique index pada (`SourceReferenceType`, `SourceReferenceId`, `MovementType`) supaya sinkronisasi penanda shift yang berjalan berkala tidak menulis kas shift yang sama dua kali. Ini pelajaran langsung dari idempotensi penanda shift yang sudah ada |
| Ekuivalen model lama | `FinDailyCashSnapshot` menghitung hal yang mirip, tetapi per hari, dari status shift yang tidak diperiksa, dan tidak dapat ditanya "posisi pada tanggal X" |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinSubledgerControlAccountMap.cs` |
| Kategori | Konfigurasi integrasi |
| Tanggung jawab utama | Memetakan kelompok saldo dan segmennya ke kode akun control milik Accounting (`FIN-DES-080`) |
| Field penting | `BalanceGroup`, `SegmentKey` (nullable = seluruh kelompok), `ControlAccountCode`, `IsActive`, `Notes` |
| Navigation property dan relasi | **Nol FK.** `ControlAccountCode` adalah teks milik Accounting, bukan FK lintas bounded context |
| Pemakaian dalam alur bisnis | Dibaca `FinanceSubledgerSnapshotService` sebelum menerbitkan satu baris `SALDO-SUBLEDGER` per akun |
| Catatan desain | Unique index pada (`BalanceGroup`, `SegmentKey`) dan pada `ControlAccountCode` untuk baris aktif. Ditempatkan di `AccountingIntegration` karena ia murni alat penyelarasan dengan Accounting — bukan master data operasional Finance |
| Ekuivalen model lama | `SubledgerControlAccountDefaults` — konstanta di kode ditambah override per permintaan. Konstanta itu **tetap ada** sebagai nilai bawaan seed, tetapi **berhenti** menjadi sumber kebenaran |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinOpeningBalance.cs` |
| Kategori | Konfigurasi cutover |
| Tanggung jawab utama | Menyimpan saldo awal per kelompok saldo pada tanggal cutover, sekali isi lalu dikunci (`FIN-DES-088`) |
| Field penting | `BalanceGroup`, `Amount`, `CutoverDate`, `Status` (`DRAFT`/`APPROVED`/`LOCKED`), `Reason` wajib, `AccountingReferenceDocument` wajib, `ApprovedBy`, `ApprovedAt`, `LockedAt` |
| Navigation property dan relasi | Nol FK |
| Pemakaian dalam alur bisnis | Dibaca `FinanceSubledgerBalanceCalculator` sebagai titik awal setiap kelompok |
| Catatan desain | Baris `LOCKED` **MUST NOT** dapat diubah service mana pun. Unique index satu baris aktif per kelompok. Kelompok piutang dan utang **wajib** bernilai `0.00` beserta alasan tertulis, supaya tidak terhitung dua kali bersama item migrasi |
| Ekuivalen model lama | Tidak ada. Rekap kas harian pertama menolak saldo awal selain nol (`FinanceCashManagementService.cs:608-612`), sehingga saldo awal kas memang belum punya tempat |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Models/FinOpeningItemBatch.cs` |
| Kategori | Transaksi — batch cutover |
| Tanggung jawab utama | Menampung satu unggahan migrasi tagihan lama beserta hasil validasi dan rekonsiliasinya (`FIN-DES-089`, `FIN-DES-090`) |
| Field penting | `BatchNumber`, `ItemKind` (`RECEIVABLE`/`SUPPLIER_PAYABLE`), `Status` (`DRAFT`/`VALIDATED`/`APPROVED`/`LOCKED`/`REJECTED`), `CutoverDate`, `TotalItemCount`, `TotalOutstandingAmount`, `DeclaredAccountingOpeningAmount`, `AccountingReferenceDocument`, `UploadedFileName`, `ApprovedBy`, `LockedAt` |
| Navigation property dan relasi | Dirujuk `FinReceivable.OpeningItemBatchId` dan `FinSupplierPayable.OpeningItemBatchId`, keduanya `DeleteBehavior.Restrict` |
| Pemakaian dalam alur bisnis | Petugas mengunggah spreadsheet, sistem memvalidasi per baris, petugas menyatakan saldo awal Accounting, lalu batch disetujui dan dikunci |
| Catatan desain | Satu `ItemKind` per batch — piutang dan utang **tidak** dicampur, supaya rekonsiliasinya dapat dibandingkan terhadap satu angka Accounting. Item hanya dibuat saat perpindahan ke `APPROVED`; selama `DRAFT`/`VALIDATED` tidak ada baris piutang atau utang yang lahir |
| Ekuivalen model lama | Tidak ada; nol mekanisme impor di seluruh `Areas` |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Collection/Models/FinTransactionProof.cs` |
| Kategori | Transaksi — metadata berkas |
| Tanggung jawab utama | Menyimpan keterangan berkas bukti pembayaran; berkasnya sendiri di luar database (`FIN-DES-087`) |
| Field penting | `ProofType`, `OriginalFileName`, `StoredFileName`, `RelativePath`, `MediaType`, `SizeBytes`, `UploadedBy`, `UploadedAt` |
| Navigation property dan relasi | Dirujuk `ProofId` pada kedua tabel mutasi, `DeleteBehavior.Restrict` |
| Pemakaian dalam alur bisnis | Diunggah bersama pembayaran langsung piutang maupun utang |
| Catatan desain | Ditempatkan di `Collection` karena rumpun itu sudah menampung keluarga penerimaan dan potongan, dan ia submodul terdaftar (`Fin`) — **folder baru sengaja tidak dibuat** supaya tidak memicu gerbang pendaftaran registry untuk satu tabel. `RelativePath` **MUST** divalidasi berada di bawah akar penyimpanan, mengikuti pemeriksaan jalur yang sudah ada pada pola unggah |
| Ekuivalen model lama | `FinReceivableDocument` — **bukan** padanannya; ia melacak kelengkapan klaim, tanpa kolom berkas |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/MasterData/Models/MstDirectPaymentThreshold.cs` |
| Kategori | Master — parameter kendali |
| Tanggung jawab utama | Menyimpan ambang nilai pembayaran langsung beserta alasan perubahannya (`FIN-DES-086`) |
| Field penting | `Amount`, `ChangeReason` wajib, `IsActive`, `EffectiveFrom` |
| Navigation property dan relasi | Nol FK |
| Pemakaian dalam alur bisnis | Dibaca sebelum setiap pembayaran langsung piutang maupun utang |
| Catatan desain | Memakai awalan `Mst` dan ditempatkan di `MasterData/` mengikuti `MstBankAccount`, `MstCurrency`, dan `MstPettyCashCategory` yang sudah ada di folder itu — tercakup baris registry `Mst`, sehingga **nol** prefix dan **nol** folder baru |
| Ekuivalen model lama | Tidak ada; jalur pembayaran langsung hari ini tidak punya batas apa pun |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerMovementService.cs` |
| Kategori | Service |
| Tanggung jawab utama | **Satu-satunya** penulis ketiga buku mutasi; menghitung `BalanceBefore`/`BalanceAfter` dan menetapkan `BusinessDate` WIB |
| Dipanggil oleh | `FinanceReceivableService`, `FinanceReceiptService`, `FinanceBillingIntakeService`, `FinanceSupplierPayableService`, `FinancePaymentService`, `FinanceCashManagementService`, `FinanceOpeningItemImportService` |
| Membuka transaksi database | **Tidak.** Dipanggil di dalam transaksi pemanggilnya, mengikuti pola `FinanceAccountingOutboxService.StageEventAsync` dan `FinanceReceivableService.ApplyAllocationAsync` |
| Catatan desain | Pemanggil **MUST** sudah memegang advisory lock atas agregatnya sebelum memanggil, karena `BalanceBefore` dibaca dari baris mutasi terakhir. Tanpa lock, dua mutasi bersamaan menghasilkan rantai saldo yang bercabang |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerBalanceCalculator.cs` |
| Kategori | Service — baca saja |
| Tanggung jawab utama | Menghitung posisi setiap kelompok saldo dan segmennya pada satu tanggal, dari saldo awal ditambah buku mutasi |
| Dipanggil oleh | `FinanceSubledgerSnapshotService`, dan permukaan baca perbandingan pada `L.8` |
| Membuka transaksi database | Tidak |
| Catatan desain | **Nol tulisan.** Ia tidak pernah membaca `OutstandingAmount` maupun `ClosingBalance` sebagai jawaban — keduanya posisi *sekarang*, bukan posisi *pada tanggal*. Membacanya akan menghidupkan kembali cacat yang amandemen ini perbaiki |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerSnapshotService.cs` |
| Kategori | Service |
| Yang berubah | (1) Sumber angka berpindah ke `FinanceSubledgerBalanceCalculator`; (2) `Math.Max(0m, …)` pada empat tempat **dihapus** (`FIN-DEC-112`); (3) jumlah baris tidak lagi tetap empat, melainkan sebanyak baris pemetaan aktif (`FIN-DEC-113`); (4) gagal tertutup bila pemetaan tidak lengkap; (5) menambahkan jalur pernyataan ulang yang membandingkan posisi terhitung dengan baris outbox terakhir per akun |
| Membuka transaksi database | Ya — tetap `Serializable` beserta advisory lock per periode, seperti sekarang |
| Catatan desain | `IsComplete = items.Count >= 4` pada jalur baca **MUST** diubah: angka empat tidak lagi bermakna sesudah `FIN-DEC-113` |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/BillingIntake/Services/FinanceBillingIntakeService.cs` |
| Kategori | Service |
| Yang berubah | (1) `SyncCashierShiftClosureMarkersAsync` mencakup status **belum final** dan menerbitkan `PEMBUKAAN-SHIFT-KASIR` (`FIN-DES-084`); (2) shift yang mencapai `CLOSED`/`REVIEWED` menulis satu `FinCashMovement` kas masuk; (3) `AccountingDate` memakai WIB |
| Membuka transaksi database | Ya — sudah |
| Catatan desain | Query hari ini menyaring tiga status (`cs:1049-1054`) dan **MUST** diperluas ke tujuh. Shift `Bil*` tetap **dibaca saja** |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceAccountingDispatchWorker.cs` |
| Kategori | Hosted service (`BackgroundService`) |
| Tanggung jawab utama | Mengirim baris outbox `PENDING` ke kotak masuk Accounting, mencatat `FinAccountingEventAttempt`, memperbarui `DeliveryStatus` |
| Dipanggil oleh | Runtime, lewat `AddHostedService` di blok `runBackgroundJobs` |
| Membuka transaksi database | Ya — per baris, supaya satu kegagalan tidak membatalkan seluruh siklus |
| Catatan desain | Memakai `IServiceScopeFactory.CreateScope()` per siklus seperti `AccAccountingEventSchedulerHostedService`. **Melewati** kode yang digerbang (`FIN-DES-078`). Balasan `200` dan `201` **sama-sama** sukses, dan `AccountingReceiptNumber` diisi dari `AccountingEventId` — keduanya sudah dikonfirmasi Accounting pada `evidence/16` bagian 5 |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerSnapshotSchedulerHostedService.cs` |
| Kategori | Hosted service |
| Tanggung jawab utama | Menjalankan snapshot periode sebelumnya pada tanggal 1 pukul 00.05 WIB, lalu tiap hari memeriksa kebutuhan pernyataan ulang |
| Membuka transaksi database | Tidak sendiri — memanggil service yang membukanya |
| Catatan desain | Jam dihitung dalam WIB lewat `FinanceBusinessDate`. Menjalankannya dua kali untuk periode yang sama **tidak** menggandakan baris, karena `SourceTransactionId` snapshot sudah deterministik dan idempotensinya dijaga unique index outbox |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceOpeningItemImportService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Membaca spreadsheet migrasi, memvalidasi per baris, menyimpan hasilnya, lalu membuat item piutang atau utang saat batch disetujui (`FIN-DES-089`) |
| Dipanggil oleh | `FinanceOpeningItemBatchesController` |
| Membuka transaksi database | Ya — pembuatan seluruh item satu batch dalam satu transaksi, supaya tidak ada batch setengah jadi |
| Catatan desain | Pembacaan spreadsheet menuntut paket yang **belum ada di proyek** (`FIN-OQ-077`). Sampai paketnya disetujui, service ini **MUST NOT** dibangun; bagian validasi dan pembuatan item dapat dirancang lebih dulu karena tidak bergantung pada pembacanya |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Collection/Services/FinanceTransactionProofService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menyimpan dan membaca berkas bukti beserta metadatanya |
| Catatan desain | Memakai `FileStorage:UploadRootPath` yang sudah ada. **MUST NOT** memanggil kelas unggah milik HR. ~~Aturan jenis dan ukuran berkas menunggu `FIN-OQ-075`~~ — **diperbarui revisi 15:** aturannya sudah turun (`FIN-DEC-139`) dan digambar `FIN-DES-092` beserta kedelapan pemeriksaannya pada bagian `M.3` |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceBusinessDate.cs` |
| Kategori | Helper statis |
| Tanggung jawab utama | Mengubah `DateTimeOffset`/`DateTime` menjadi `DateOnly` menurut kalender WIB, dan menyusun batas awal serta akhir periode dalam WIB |
| Catatan desain | Salinan kelima pola zona waktu di repository ini — utang teknis yang **diwarisi sadar**, lihat `FIN-DES-082` |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceAccountingOutboxService.cs` |
| Kategori | Service |
| Yang berubah | (1) `AccountingOutboxEventRequest` menerima lima ruas dimensi baru dan meneruskannya ke `BuildPayloadJson` (`FIN-DES-083`); (2) larangan nilai negatif pada `SALDO-SUBLEDGER` **dicabut** (`FIN-DEC-112`, mengamandemen `FIN-DEC-091`); (3) `ZeroAmountAllowedEventTypes` menerima `PEMBUKAAN-SHIFT-KASIR` |
| Catatan desain | Validasi `AccountingDate` wajib tanggal akhir periode untuk pesan saldo **tetap berlaku**, hanya perbandingannya kini memakai kalender WIB |

## L.5 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/
├── AccountingIntegration/
│   ├── Controllers/
│   │   ├── FinanceAccountingEventsController.cs                      # sudah ada, diperbarui
│   │   ├── FinanceSubledgerControlAccountMapsController.cs           # BARU
│   │   ├── FinanceOpeningBalancesController.cs                       # BARU
│   │   └── FinanceOpeningItemBatchesController.cs                    # BARU
│   ├── Models/
│   │   ├── FinAccountingEventOutbox.cs                               # sudah ada, konstanta kode baru
│   │   ├── FinSubledgerControlAccountMap.cs                          # BARU
│   │   ├── FinOpeningBalance.cs                                      # BARU
│   │   └── FinOpeningItemBatch.cs                                    # BARU
│   ├── Services/
│   │   ├── FinanceAccountingOutboxService.cs                         # sudah ada, diperbarui
│   │   ├── FinanceSubledgerSnapshotService.cs                        # sudah ada, diperbarui
│   │   ├── FinanceSubledgerMovementService.cs                        # BARU
│   │   ├── FinanceSubledgerBalanceCalculator.cs                      # BARU
│   │   ├── FinanceOpeningItemImportService.cs                        # BARU
│   │   ├── FinanceBusinessDate.cs                                    # BARU (helper statis)
│   │   ├── FinanceAccountingDispatchWorker.cs                        # BARU (hosted service)
│   │   └── FinanceSubledgerSnapshotSchedulerHostedService.cs         # BARU (hosted service)
│   └── DTOs/
│       ├── SubledgerSnapshotDtos.cs                                  # sudah ada, diperbarui
│       ├── SubledgerControlAccountMapDtos.cs                         # BARU
│       ├── OpeningBalanceDtos.cs                                     # BARU
│       └── OpeningItemBatchDtos.cs                                   # BARU
├── Receivable/
│   ├── Models/FinReceivable.cs                                       # sudah ada, DIPERBARUI (4 kolom)
│   ├── Models/FinReceivableMovement.cs                               # BARU
│   └── Services/FinanceReceivableService.cs                          # sudah ada, diperbarui
├── Payable/
│   ├── Models/FinSupplierPayable.cs                                  # sudah ada, DIPERBARUI (1 kolom)
│   ├── Models/FinSupplierPayableMovement.cs                          # BARU
│   └── Services/FinanceSupplierPayableService.cs                     # sudah ada, diperbarui
├── Collection/
│   ├── Models/FinTransactionProof.cs                                 # BARU
│   ├── Services/FinanceTransactionProofService.cs                    # BARU
│   └── Controllers/FinanceTransactionProofsController.cs             # BARU
├── CashManagement/
│   ├── Models/FinCashMovement.cs                                     # BARU
│   └── Services/FinanceCashManagementService.cs                      # sudah ada, diperbarui
├── BillingIntake/
│   └── Services/FinanceBillingIntakeService.cs                       # sudah ada, diperbarui
│       └── FinanceCashierShiftMarkerSchedulerHostedService.cs        # BARU (hosted service)
└── MasterData/
    ├── Models/MstDirectPaymentThreshold.cs                           # BARU
    ├── Services/DirectPaymentThresholdService.cs                     # BARU
    └── Controllers/DirectPaymentThresholdsController.cs              # BARU

Repositories/Configurations/Corporate/FinanceManagement/
├── Receivable/
│   ├── FinReceivableConfiguration.cs                                 # sudah ada, DIPERBARUI
│   └── FinReceivableMovementConfiguration.cs                         # BARU
├── Payable/
│   ├── FinSupplierPayableConfiguration.cs                            # sudah ada, DIPERBARUI
│   └── FinSupplierPayableMovementConfiguration.cs                    # BARU
├── CashManagement/FinCashMovementConfiguration.cs                    # BARU
├── Collection/FinTransactionProofConfiguration.cs                    # BARU
├── AccountingIntegration/
│   ├── FinSubledgerControlAccountMapConfiguration.cs                 # BARU
│   ├── FinOpeningBalanceConfiguration.cs                             # BARU
│   └── FinOpeningItemBatchConfiguration.cs                           # BARU
└── MasterData/MstDirectPaymentThresholdConfiguration.cs              # BARU

Program.cs                                                            # DIPERBARUI — 3 AddHostedService
```

Dua hal yang mengikuti aturan struktur dan sering salah:

1. Configuration **tidak** berada di dalam `Areas/`; ia terpisah di `Repositories/Configurations/`.
2. **Nol folder submodul baru dibuat.** Ketujuh submodul Finance sudah terdaftar pada
   `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (catatan 2026-09-21 dan 2026-09-26) dengan prefix `Fin`,
   dan `MasterData/` tercakup baris `Mst`. Karena itu **tidak ada** gerbang `QBE-MOD-003` baru pada
   amandemen ini — berbeda dari revisi 4 yang menuntut pendaftaran `Purchasing`.

## L.6 Endpoint

Rinciannya pada `contracts/api-contract.md` bagian `F`. Seluruhnya
**`Rencana (belum tersedia)`**, memakai bentuk transaksi (`POST /{id}/<aksi>`).

| Grup | Method dan path | Kegunaan | Hak akses |
|---|---|---|---|
| Pemetaan akun control | `GET /subledger-control-accounts` | Daftar pemetaan | `FinanceSubledgerSetup : Read` |
| Pemetaan akun control | `POST /subledger-control-accounts` | Menambah pemetaan | `FinanceSubledgerSetup : Create` |
| Pemetaan akun control | `PUT /subledger-control-accounts/{id}` | Mengoreksi pemetaan | `FinanceSubledgerSetup : Update` |
| Pemetaan akun control | `GET /subledger-control-accounts/coverage` | Memeriksa kelengkapan cakupan sebelum snapshot | `FinanceSubledgerSetup : Read` |
| Saldo awal | `GET /opening-balances` | Daftar saldo awal per kelompok | `FinanceSubledgerSetup : Read` |
| Saldo awal | `POST /opening-balances` | Mencatat saldo awal | `FinanceSubledgerSetup : Create` |
| Saldo awal | `POST /opening-balances/{id}/approve` | Menyetujui | `FinanceSubledgerSetup : Approve` |
| Saldo awal | `POST /opening-balances/{id}/lock` | Mengunci | `FinanceSubledgerSetup : Approve` |
| Batch migrasi | `GET /opening-item-batches` | Daftar batch | `FinanceOpeningItemBatch : Read` |
| Batch migrasi | `GET /opening-item-batches/{id}` | Rincian beserta hasil validasi per baris | `FinanceOpeningItemBatch : Read` |
| Batch migrasi | `POST /opening-item-batches` | Mengunggah spreadsheet, membuat batch `DRAFT` | `FinanceOpeningItemBatch : Create` |
| Batch migrasi | `POST /opening-item-batches/{id}/validate` | Menjalankan validasi per baris | `FinanceOpeningItemBatch : Update` |
| Batch migrasi | `POST /opening-item-batches/{id}/approve` | Membuat item dan mutasi pembuka | `FinanceOpeningItemBatch : Approve` |
| Batch migrasi | `POST /opening-item-batches/{id}/reject` | Menolak batch | `FinanceOpeningItemBatch : Update` |
| Mutasi | `GET /receivables/{id}/movements` | Buku mutasi satu piutang | `FinanceReceivable : Read` |
| Mutasi | `GET /supplier-payables/{id}/movements` | Buku mutasi satu utang | `FinanceSupplierPayable : Read` |
| Mutasi | `GET /cash-movements` | Buku mutasi kas, bersaring tanggal dan jenis | `FinanceCashManagement : Read` |
| Posisi saldo | `GET /subledger-balances/position` | Posisi terhitung per kelompok dan segmen pada satu tanggal | `FinanceAccountingEvent : Read` |
| Posisi saldo | `GET /subledger-balances/{periode}/variance` | Selisih rekap kas harian terhadap posisi terhitung (`FIN-DEC-125`) | `FinanceAccountingEvent : Read` |
| Ambang | `GET /direct-payment-threshold` | Ambang aktif | `MstDirectPaymentThreshold : Read` |
| Ambang | `PUT /direct-payment-threshold` | Mengubah ambang beserta alasan | `MstDirectPaymentThreshold : Update` |
| Bukti | `POST /transaction-proofs` | Mengunggah bukti, mengembalikan `ProofId` | `FinanceTransactionProof : Create` |
| Bukti | `GET /transaction-proofs/{id}` | Mengunduh bukti | `FinanceTransactionProof : Read` |

Dua endpoint yang **sudah ada** dan berubah bentuk requestnya:

| Endpoint | Perubahan | Kompatibilitas |
|---|---|---|
| `POST /receivables/{id}/payment` | `PaymentMethod` **menjadi wajib** dan disimpan; ditambah `FundingSourceType`/`FundingSourceId`, `ReferenceNumber`, `ProofId` wajib | **Memutus.** Hari ini `PaymentMethod` punya nilai bawaan `"TRANSFER"` dan diabaikan |
| `POST /supplier-payables/{id}/direct-payment` | Ruas yang sama menjadi wajib dan disimpan | **Memutus** dengan alasan yang sama |

Keduanya dicatat sebagai perubahan memutus di `contracts/api-contract.md`, dan konsumen
frontend-nya dibahas pada `03-frontend-architecture.md` bagian 19.

## L.7 Status model, migration, dan data master

| Model | Status | Dampak migration |
|---|---|---|
| `FinReceivableMovement` | **`Baru`** | Tabel baru |
| `FinSupplierPayableMovement` | **`Baru`** | Tabel baru |
| `FinCashMovement` | **`Baru`** | Tabel baru |
| `FinSubledgerControlAccountMap` | **`Baru`** | Tabel baru |
| `FinOpeningBalance` | **`Baru`** | Tabel baru |
| `FinOpeningItemBatch` | **`Baru`** | Tabel baru |
| `FinTransactionProof` | **`Baru`** | Tabel baru |
| `MstDirectPaymentThreshold` | **`Baru`** | Tabel baru |
| `FinReceivable` | **`Diperbarui`** | `SourceHandoffKey`, `SourceHandoffId`, `InvoiceId` menjadi nullable; kolom `OpeningItemBatchId` ditambah; `CK_FinReceivable_OpeningItem` ditambah; `IX_FinReceivable_SourceHandoffKey` diganti filternya |
| `FinSupplierPayable` | **`Diperbarui`** | Kolom `OpeningItemBatchId` ditambah |
| `FinAccountingEventOutbox` | `Sudah ada` | **Nol perubahan skema.** Hanya konstanta kode dan isi `PayloadJson` |
| `FinDailyCashSnapshot` | `Sudah ada` | **Nol perubahan skema.** Yang berubah kedudukannya, bukan kolomnya |
| `FinMedicalServicePayable` | `Sudah ada` | **Nol perubahan** |

### Rencana migration

Empat migration, berurutan. Urutannya penting karena yang belakangan merujuk tabel yang lebih dulu.

| # | Nama | Isi | Tanpa mematikan layanan | Langkah mundur |
|---:|---|---|---|---|
| 1 | `AddFinanceSubledgerMovementLedgers` | Tiga tabel buku mutasi | **Ya** — murni tabel baru | `Down()` menghapus ketiganya; aman selama belum ada baris |
| 2 | `AddFinanceSubledgerSetup` | `FinSubledgerControlAccountMap`, `FinOpeningBalance` | **Ya** | `Down()` menghapus keduanya |
| 3 | `AddFinanceTransactionProofAndDirectPaymentThreshold` | `FinTransactionProof`, `MstDirectPaymentThreshold` | **Ya** | `Down()` menghapus keduanya |
| 4 | `AddFinanceOpeningItemMigration` | `FinOpeningItemBatch`; perubahan `FinReceivable` dan `FinSupplierPayable` | **Ya, dengan syarat** — lihat di bawah | **Tidak sepenuhnya aman** — lihat di bawah |

**Kenapa migration ke-4 butuh perhatian khusus.** Ia satu-satunya yang menyentuh tabel berjalan:

| Langkah | Sifat di PostgreSQL | Catatan |
|---|---|---|
| `DROP NOT NULL` pada tiga kolom `FinReceivable` | Perubahan katalog, **tanpa penulisan ulang tabel** | Cepat; pembaca yang ada tidak terdampak |
| `ADD COLUMN "OpeningItemBatchId" uuid NULL` | Tanpa penulisan ulang | Cepat |
| `ADD CONSTRAINT ... CHECK (...) NOT VALID` lalu `VALIDATE CONSTRAINT` | Dua langkah **sengaja dipisah** | Menambahkannya langsung memaksa pemindaian seluruh tabel di dalam kunci tulis. `NOT VALID` menghindarinya, dan `VALIDATE` berjalan dengan kunci yang lebih ringan |
| `DROP INDEX` lalu `CREATE INDEX CONCURRENTLY` untuk filter unik yang baru | **MUST** `CONCURRENTLY` | Tanpa itu, pembuatan index unik memblokir tulisan ke piutang |

Satu catatan jujur: `CREATE INDEX CONCURRENTLY` **tidak dapat** berjalan di dalam transaksi, sehingga
migration ini **MUST** menandai dirinya tanpa transaksi untuk langkah tersebut. Bila pola itu tidak
dipakai di repository ini, alternatifnya menjalankan langkah index sebagai langkah operasional
terpisah di luar migration — dan itu **keputusan pemilik repository**, bukan keputusan desain ini.

| Field | Nilai |
|---|---|
| Pengisian data lama | **Tidak ada.** Baris `FinReceivable` dan `FinSupplierPayable` yang sudah ada tetap sah: ketiga kolom Billing-nya terisi dan `OpeningItemBatchId` kosong — persis cabang pertama check constraint |
| Buku mutasi untuk baris lama | **Tidak diisi mundur.** Lihat peringatan di bawah |
| Wewenang | Pembuatan migration dan eksekusinya **dua wewenang terpisah**, keduanya **MUST** diminta eksplisit (`FIN-OQ-051`) |

> **Peringatan yang MUST dibaca sebelum implementasi.** Buku mutasi **tidak** diisi mundur, sehingga
> posisi saldo untuk tanggal **sebelum** buku mutasi hidup tidak dapat dihitung. Dua akibatnya:
> (1) snapshot periode yang seluruhnya berada sebelum tanggal itu akan salah, dan (2) karena itu
> tanggal mulai buku mutasi **MUST** sama dengan atau lebih awal daripada `CutoverDate` pada
> `FinOpeningBalance`. Snapshot **MUST** menolak terbit untuk periode yang berakhir sebelum
> `CutoverDate`, beserta pesan yang menyebutnya — bukan mengembalikan angka yang kelihatan wajar.

### Rencana data master awal

| Master | Isi minimum | Sumber nilai |
|---|---|---|
| `MstDirectPaymentThreshold` | **Satu baris aktif** beserta `ChangeReason` | **Belum ada** — `FIN-OQ-074`. Tanpa baris ini seluruh pembayaran langsung ditolak, dan itu perilaku yang disengaja |
| `FinSubledgerControlAccountMap` | **Satu baris per kelompok saldo**; `PIUTANG` dan `UTANG-JASA-MEDIS` boleh satu baris `NULL` atau satu baris per segmen | Daftar kode akun control definitif dari Accounting, **menunggu G2**. Sebelum itu dapat diisi nilai sementara `SubledgerControlAccountDefaults` supaya jalurnya dapat diuji |
| `FinOpeningBalance` | **Lima baris**, satu per kelompok: `KAS-KASIR` dan `KAS-KECIL` bernominal, tiga sisanya `0.00` beserta alasan tertulis | Nominal kas dari perhitungan fisik saat cutover; **wajib sama** dengan saldo awal manual Accounting (G5) |

Nol tabel master lain. Kode metode pembayaran **tidak** dibuat sebagai master baru: `FinPaymentMethods`
(`TRANSFER`, `CASH`) sudah ada sebagai konstanta domain, dan master metode pembayaran kasir milik
Billing dipakai apa adanya untuk penerimaan.

## L.8 Permukaan baca baru yang bukan endpoint CRUD

Dua permukaan lahir dari kewajiban yang ditetapkan keputusan, bukan dari permintaan layar:

| Permukaan | Kewajiban yang memerintahkannya | Isi |
|---|---|---|
| `GET /subledger-control-accounts/coverage` | `FIN-DES-080` gagal tertutup | Daftar kelompok dan segmen yang **belum** terpetakan, supaya petugas tahu apa yang menahan snapshot sebelum tanggal 1 tiba |
| `GET /subledger-balances/{periode}/variance` | `FIN-DEC-125` mewajibkan selisih **ditampilkan** | Perbandingan `FinDailyCashSnapshot.ClosingBalance` terhadap posisi kas terhitung, beserta daftar mutasi yang menjelaskan selisihnya |

Keduanya **baca saja** dan tidak menulis apa pun.

## L.9 Hak akses

| Resource | Status | Action | Dipakai untuk |
|---|---|---|---|
| `FinanceSubledgerSetup` | **Baru** | `Read`, `Create`, `Update`, `Approve` | Pemetaan akun control dan saldo awal cutover |
| `FinanceOpeningItemBatch` | **Baru** | `Read`, `Create`, `Update`, `Approve` | Batch migrasi tagihan lama |
| `FinanceTransactionProof` | **Baru** | `Read`, `Create` | Unggah dan unduh bukti pembayaran |
| `MstDirectPaymentThreshold` | **Baru** | `Read`, `Update` | Ambang pembayaran langsung |
| `FinanceReceivable`, `FinanceSupplierPayable`, `FinanceCashManagement`, `FinanceAccountingEvent` | Sudah ada | `Read` | Permukaan baca mutasi dan posisi |

Keempat resource baru punya controller nyata beserta endpoint, sehingga terdaftar lewat pemindaian
atribut biasa — **nol** ketergantungan pada `FIN-OQ-039` yang tertahan justru karena resource tanpa
endpoint.

**Action `Approve` adalah action baru pada resource baru**, bukan action baru pada resource yang sudah
ada. Ia dipakai untuk menyetujui saldo awal dan batch migrasi: dua tindakan yang mengubah pembukaan
seluruh buku, dan karena itu **tidak** disamakan dengan `Update` biasa. Ini **berbeda** dari
`FIN-DEC-103`/`FIN-DEC-098` yang sengaja menolak jenjang approval — keduanya menyangkut transaksi
harian, bukan pembukaan buku.

## L.10 Yang sengaja tidak dibuat

| Yang ditolak | Alasan penolakan |
|---|---|
| Satu tabel mutasi polimorfik untuk ketiga agregat | Ditolak `FIN-DES-079`. FK non-nullable membuat mutasi tanpa induk mustahil di tingkat database |
| Buku mutasi untuk `FinMedicalServicePayable` | Belum ada penulis saldonya sama sekali (`BE-FIN-021` `BLOCKED`). Kewajiban membangunnya dicatat ke depan — `FIN-DES-091` |
| Tabel saldo per rekening bank | Ditolak `FIN-DEC-137`. Saldo bank, jurnal akun bank, dan rekonsiliasi rekening koran milik Accounting |
| Rekening bank sebagai kelompok saldo kelima yang dikirim | Turunan penolakan di atas — ia bukan akun control Finance |
| Kolom baru pada `FinAccountingEventOutbox` untuk shift dan metode | Ditolak `FIN-DES-083`. Tidak dipakai idempotensi maupun saringan baca |
| Jalur membuka kembali `FinDailyCashSnapshot` yang sudah ditutup | Ditolak `FIN-DEC-125` lewat pilihan menghitung posisi langsung. Pembukaan kembali menuntut koreksi berantai antarhari |
| Penanda boolean `IsOpeningItem` pada piutang dan utang | Ditolak `FIN-DES-089`. FK batch sudah menjawab pertanyaannya, dan dua penanda dapat berselisih |
| Melonggarkan jenis debitur `FinReceivable` untuk tagihan lama | Tidak perlu: tagihan lama tetap `PAYER`/`PATIENT_GUARANTOR`/`EMPLOYEE_BENEFIT`. Yang dilonggarkan bersyarat hanya kolom asal Billing |
| Memindahkan piutang sewa non-pasien ke `FinReceivable` | Ditolak `FIN-DEC-101`, tidak dibuka ulang di sini. `FIN-OQ-069` belum dijawab |
| Tabel riwayat perubahan ambang | Ditolak `FIN-DES-086`. Kolom audit dan logger sudah menjawab perubahan terakhir |
| Kriteria "berisiko" otomatis pada pembayaran langsung | Ditolak `FIN-DEC-134` secara eksplisit (pilihan B tidak diambil) |
| `FinReceivableDocument` dipakai untuk bukti pembayaran | Ditolak `FIN-DEC-135`. Tujuannya kelengkapan klaim penjamin, tanpa kolom berkas |
| Layanan penyimpanan berkas bersama lintas modul | **Bukan wewenang Finance.** Bila Platform membuatnya, Finance yang memigrasikan (`FIN-OQ-068`) |
| Finance membaca tabel saldo awal Accounting | Ditolak `FIN-DES-090`. Melintasi bounded context tanpa kontrak |
| Pembayaran supplier tunai memotong anggaran kas kecil | Ditolak `FIN-DEC-133`. Kas kecil hanya lewat mekanisme vouchernya sendiri |
| Penyatuan lima salinan helper zona waktu | **Bukan scope Finance.** Task tersendiri lintas modul (`FIN-DES-082`) |
| Perbaikan namespace bersarang `AppDateTimeHelper` | Menyentuh berkas bersama di luar scope; **MUST NOT** dirapikan diam-diam |
| Provider nomor seri atomik untuk tabel baru | Rumpun ini memakai pola tanggal + GUID beserta komentar `KNOWN ISSUE`-nya. Memperbaikinya hanya untuk tabel baru membuat satu rumpun punya dua cara menomori — utang teknis yang **diwarisi**, persis seperti revisi 13 |

---

# AMENDMENT REVISI 15 — Aturan berkas bukti dan pembaca dua format

| Field | Nilai |
|---|---|
| Keputusan yang diturunkan | `FIN-DEC-139` (aturan berkas bukti, menutup `FIN-OQ-075`), `FIN-DEC-140` (dua format migrasi beserta batas wewenang paket, menutup `FIN-OQ-077` dan memperjelas `FIN-DEC-136`) |
| Keputusan arsitektur baru | `FIN-DES-092`, `FIN-DES-093` — keduanya `draft`, **belum** disetujui owner |
| Yang dibuka kembali | `FIN-DES-087` menyisakan bagian unggah bukti sebagai **MUST NOT diimplementasikan** sampai `FIN-OQ-075` turun. Bagian itu kini **dibuka**, dan aturannya digambar `FIN-DES-092` |
| Dampak skema | **Satu kolom baru** (`FinOpeningItemBatch.SourceFormat`), **nol tabel baru**, **nol migration baru** — lihat `M.7` |
| Dampak paket | **Satu paket** pembaca XLSX ditambahkan ke `QuilvianSystemBackend.csproj`. Nama dan versinya **belum** ditetapkan (`FIN-OQ-081`) |

## M.1 Apa yang diperiksa pada source

Fakta `F21`-`F25` pada `00-interview-decisions.md` closure pass 1 Oktober 2026 dipakai apa adanya dan
tidak dibaca ulang di sini. Yang ditambahkan pass ini hanya dua hal yang menentukan bentuk kode:

| # | Fakta | Lokasi | Akibat pada desain |
|---|---|---|---|
| F26 | `ValidateFile` memeriksa berkas kosong, panjang nama, ekstensi wajib, daftar terlarang, daftar diizinkan, dan batas ukuran — **enam** pemeriksaan berurut, bukan satu | `WorkflowFileStorageService.ValidateFile:248-288` | `FIN-DES-092` menyalin **urutannya**, bukan hanya daftarnya |
| F27 | `ResolveAllowedExtensions()` membaca `<Modul>:<Fitur>:AllowedExtensions` dan memulangkan daftar bawaan bila kuncinya tidak ada | `ResolveAllowedExtensions()` | Perilaku bawaan itu **MUST NOT** ditiru untuk batas ukuran — lihat butir fail-closed pada `M.3` |

## M.2 Tabel kepemilikan data

Nol perubahan dari `L.2`. Pass ini tidak menyentuh kepemilikan satu kelompok data pun: berkas bukti
tetap milik Finance (`FIN-DEC-135`), retensi dokumen keuangan tetap **bukan** milik modul ini, dan
mekanisme hak akses per pemilik transaksi tetap milik Platform.

## M.3 Keputusan arsitektur baru

### `FIN-DES-092` — Aturan berkas bukti: delapan pemeriksaan berurut, dua sumber konfigurasi, fail-closed

`FIN-DEC-139` memilih mengikuti preseden repository. Yang digambar di sini adalah **urutan**
pemeriksaannya dan **apa yang terjadi ketika konfigurasinya kosong** — dua hal yang paling sering
salah ditebak implementer.

| # | Pemeriksaan | Sumber aturan | Bila dilanggar |
|---:|---|---|---|
| 1 | Berkas ada dan tidak kosong | Tertanam | `400` |
| 2 | Nama berkas maksimal 255 karakter | Tertanam | `400` |
| 3 | Ekstensi wajib ada | Tertanam | `400` |
| 4 | Ekstensi **tidak** ada pada daftar terlarang | Tertanam, dipakai ulang dari preseden | `400` |
| 5 | Ekstensi ada pada `FinanceManagement:TransactionProof:AllowedExtensions` | **Konfigurasi** | `400` |
| 6 | Tipe media cocok dengan ekstensinya | **Konfigurasi**, dipasangkan dengan butir 5 | `400` |
| 7 | Ukuran tidak melewati `FinanceManagement:TransactionProof:MaxFileSizeBytes` | **Konfigurasi** | `413` |
| 8 | Jalur simpan berada di bawah `FileStorage:UploadRootPath` | Tertanam | `400`, dan **MUST** dicatat sebagai percobaan keluar akar |

**Dua kunci konfigurasi, dan keduanya berperilaku berbeda ketika kosong.** Ini bukan
ketidakkonsistenan, melainkan pilihan yang disengaja:

| Kunci | Bila kuncinya tidak ada | Alasan |
|---|---|---|
| `FinanceManagement:TransactionProof:AllowedExtensions` | Memakai daftar bawaan `.pdf`, `.jpg`, `.jpeg`, `.png` beserta tipe medianya | Daftarnya **sudah diputuskan** `FIN-DEC-139`; konfigurasi hanya tempat mengubahnya kelak. Mengosongkannya tidak membuat aturannya hilang |
| `FinanceManagement:TransactionProof:MaxFileSizeBytes` | **Unggah ditolak seluruhnya** (`503`, bukan `400`) | Nilainya **belum pernah** diputuskan (`FIN-OQ-082`). Memberi bawaan di sini berarti mengarang keputusan owner, dan batas yang terlalu besar membuka pintu berkas raksasa. Fail-closed, dan pesannya **MUST** menyebut bahwa konfigurasi belum lengkap — bukan menyalahkan berkas penggunanya |

Perbedaan kode status itu disengaja: `400` berarti *berkas Anda salah*, `503` berarti *sistem belum
siap menerima berkas apa pun*. Menyatukan keduanya membuat petugas mengganti-ganti berkas untuk
masalah yang bukan miliknya.

**Bukti tidak dapat diganti, dan itu membentuk permukaan API.** `FIN-DEC-139` melarang penggantian
sesudah baris mutasi tertulis. Akibatnya **nol** endpoint `PUT` maupun `DELETE` pada grup bukti —
bukan endpoint yang ada lalu menolak, melainkan **tidak dibuat sama sekali**. Koreksi berjalan lewat
jalur yang sudah ada: pembayarannya dibalik, lalu dicatat ulang beserta bukti baru.

| Hal | Keputusan |
|---|---|
| Bukti terunggah tetapi pembayarannya gagal | Barisnya **menggantung tanpa mutasi**, dan itu **dibiarkan**. Ia tetap sah dipakai percobaan berikutnya; yang dilarang hanya memakai bukti yang **sudah** terpakai satu mutasi |
| Baris bukti menggantung dibersihkan otomatis | **Tidak.** `FIN-DEC-139` melarang penghapusan otomatis, dan pembersih berkala akan menghapus bukti sah yang pembayarannya sedang disiapkan |
| Penghapusan | Hanya `IsDelete` (`IdentityModel`). Berkas fisiknya **tidak** ikut dihapus — konsekuensi langsung dari "sistem tidak pernah menghapus bukti otomatis" |
| Akses | `FinanceTransactionProof : Read`, **tanpa** pembatasan per pemilik transaksi. Dicatat sebagai kewenangan yang tidak dijaga mesin hak akses pada `permission-audit-matrix.md` bagian `H.3` |

### `FIN-DES-093` — Pembaca dua format di balik satu antarmuka, satu paket, templat kembar

`FIN-DEC-140` menetapkan CSV dan XLSX pada satu endpoint unggah. Yang digambar di sini adalah **letak
batas lapisannya** — karena di situlah risiko "jalur yang jarang terpakai" dijinakkan atau dibiarkan.

```text
POST /opening-item-batches          (satu endpoint, dua format)
        |
        v
  IOpeningItemFileReader            <- antarmuka; memulangkan List<OpeningItemRawRow>
        |                              NOL pengetahuan tentang piutang/utang
        +-- CsvOpeningItemFileReader    <- kemampuan bawaan .NET, NOL paket
        +-- XlsxOpeningItemFileReader   <- SATU paket (FIN-OQ-081)
        |
        v
  FinanceOpeningItemBatchService     <- FIN-VAL-186..191 bekerja di atas baris terurai,
                                        BUKAN di atas berkasnya
```

| Hal | Keputusan |
|---|---|
| Letak batasnya | Antarmuka memulangkan **baris terurai** (`OpeningItemRawRow`), bukan `DataTable`, bukan `Stream`, bukan tipe milik paket XLSX. Tipe milik paket **MUST NOT** bocor melewati batas ini — itulah yang membuat paketnya dapat diganti kelak tanpa menyentuh validasi |
| Letak validasinya | **Satu** tempat, di atas baris terurai. `FIN-VAL-186`..`191` dan `FIN-VAL-214`..`220` tidak pernah ditulis dua kali |
| Pemilihan pembaca | Dari **tipe media dan ekstensi berkas**, bukan dari ruas yang diisi pengguna. Pengguna tidak dapat memaksa pembaca yang salah |
| Jumlah paket | **Tepat satu.** `QuilvianSystemBackend.csproj` **MUST** memuat satu paket pembaca XLSX, dan task yang membawanya **MUST** menyatakan wewenangnya sendiri (`AGENTS.md`) |
| Lisensi | **MUST** permisif. `ClosedXML` (MIT) memenuhi syarat. **`EPPlus` v5+ DILARANG** — lisensinya komersial sejak v5, dan memakainya memasukkan kewajiban lisensi ke sistem rumah sakit |
| Bentuk angka dan tanggal | CSV: satu format dikunci templat; baris yang tidak sesuai **ditolak beserta nomor barisnya**, **MUST NOT** ditebak. XLSX: sel bertipe, dibaca apa adanya |
| Templat | **Dua berkas per jenis item**, isinya setara, satu per format. Kolomnya **MUST** sama persis; perbedaan kolom antar keduanya adalah **cacat**, bukan variasi |

**Kenapa `SourceFormat` dicatat pada batch.** `FIN-DEC-140` sendiri mencatat risikonya: staf hampir
pasti memakai satu format saja, sehingga jalur yang lain jarang teruji. Ketika kelak muncul batch yang
hasil uraiannya mencurigakan, pertanyaan pertama yang ditanyakan adalah *berkas ini tadinya CSV atau
XLSX?* — dan tanpa kolom itu jawabannya hanya dapat diterka dari ekstensi pada `UploadedFileName`,
yang dapat berbeda dari isi sebenarnya. Satu kolom `string(10)` menutup pertanyaan itu permanen.

**Yang TIDAK dilakukan, dan ini batas yang MUST dijaga:**

| Yang mungkin disangka | Kenyataannya |
|---|---|
| Dua endpoint unggah, satu per format | **Tidak.** `FIN-DEC-140` mengunci satu endpoint. Dua endpoint melahirkan dua jalur validasi yang berselisih |
| Pembaca menentukan jenis item (`RECEIVABLE`/`SUPPLIER_PAYABLE`) | **Tidak.** Pembaca hanya menguraikan baris; jenis item datang dari `ItemKind` batch, dan baris yang kolomnya tidak sesuai jenis itu ditolak validasi |
| Paket XLSX juga dipakai menulis templat XLSX | **Boleh**, dan justru disarankan — satu paket untuk baca dan tulis tetap **satu** paket. Templat CSV ditulis tanpa paket |
| Konversi XLSX menjadi CSV lebih dulu lalu dibaca satu jalur | **Ditolak.** Konversi menghilangkan tipe sel, sehingga justru membuang keunggulan XLSX dan menambah bentuk kegagalan ketiga |

## M.4 Class diagram

Nol class domain baru. Yang bertambah hanya **satu antarmuka beserta dua implementasinya** pada
rumpun `AccountingIntegration`, dan **satu kolom** pada entity yang sudah digambar `L.4.3`.

```mermaid
classDiagram
    class IOpeningItemFileReader {
        <<interface>>
        +CanRead(mediaType, extension) bool
        +Read(stream) List~OpeningItemRawRow~
    }
    class CsvOpeningItemFileReader {
        +CanRead(mediaType, extension) bool
        +Read(stream) List~OpeningItemRawRow~
    }
    class XlsxOpeningItemFileReader {
        +CanRead(mediaType, extension) bool
        +Read(stream) List~OpeningItemRawRow~
    }
    class OpeningItemRawRow {
        +int RowNumber
        +Dictionary~string,string~ Cells
    }
    class FinOpeningItemBatch {
        +string SourceFormat
    }
    class FinanceOpeningItemBatchService {
        +UploadAsync()
        +ValidateAsync()
    }
    IOpeningItemFileReader <|.. CsvOpeningItemFileReader
    IOpeningItemFileReader <|.. XlsxOpeningItemFileReader
    IOpeningItemFileReader ..> OpeningItemRawRow : memulangkan
    FinanceOpeningItemBatchService ..> IOpeningItemFileReader : memilih satu
    FinanceOpeningItemBatchService ..> FinOpeningItemBatch : mencatat SourceFormat
```

### Penjelasan class

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Readers/IOpeningItemFileReader.cs` |
| Kategori | Antarmuka |
| Tanggung jawab utama | Menguraikan berkas menjadi baris mentah bernomor. **Nol** pengetahuan tentang piutang, utang, validasi, maupun database |
| Dipanggil oleh | `FinanceOpeningItemBatchService` |
| Membuka transaksi database | Tidak |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Readers/CsvOpeningItemFileReader.cs` |
| Kategori | Implementasi pembaca |
| Tanggung jawab utama | Membaca CSV dengan kemampuan bawaan .NET; menolak baris yang format angka/tanggalnya tidak sesuai templat beserta nomor barisnya |
| Paket yang dibutuhkan | **Nol** |
| Membuka transaksi database | Tidak |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Readers/XlsxOpeningItemFileReader.cs` |
| Kategori | Implementasi pembaca |
| Tanggung jawab utama | Membaca XLSX lewat **satu** paket berlisensi permisif; membaca sel bertipe apa adanya |
| Paket yang dibutuhkan | **Satu**, nama dan versinya `FIN-OQ-081`. `EPPlus` v5+ **DILARANG** |
| Membuka transaksi database | Tidak |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Readers/OpeningItemRawRow.cs` |
| Kategori | DTO internal (bukan DTO API) |
| Field | `RowNumber` (`int`, nomor baris pada berkas asal, dipakai seluruh pesan galat), `Cells` (`Dictionary<string,string>`, nilai sel sebagai teks mentah) |
| Catatan desain | Nilai disimpan sebagai **teks mentah** supaya penguraian angka/tanggal terjadi di satu tempat — lapisan validasi — bukan tersebar di dua pembaca |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Collection/Services/FinanceTransactionProofService.cs` |
| Kategori | Service |
| Yang berubah | Bagian unggah yang `FIN-DES-087` tahan kini **dibuka**: delapan pemeriksaan `M.3` ditegakkan berurut, dua kunci konfigurasi dibaca, dan fail-closed ketika `MaxFileSizeBytes` kosong |
| Membuka transaksi database | Ya — baris metadata ditulis sesudah berkasnya tersimpan. Bila penulisan metadata gagal, berkas yang sudah tersimpan **MUST** dihapus pada jalur gagal itu; ini satu-satunya penghapusan berkas yang diizinkan, dan ia **bukan** penghapusan otomatis berkala |

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceOpeningItemBatchService.cs` |
| Kategori | Service |
| Yang berubah | Memilih pembaca dari tipe media/ekstensi, mencatat `SourceFormat`, menjalankan validasi di atas baris terurai, dan memulangkan templat sesuai ruas `format` |
| Membuka transaksi database | Ya, tidak berubah dari `L.4.3` |

## M.5 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/AccountingIntegration/
├── Readers/                                                   # FOLDER BARU
│   ├── IOpeningItemFileReader.cs                              # BARU
│   ├── CsvOpeningItemFileReader.cs                            # BARU
│   ├── XlsxOpeningItemFileReader.cs                           # BARU
│   └── OpeningItemRawRow.cs                                   # BARU
├── Models/FinOpeningItemBatch.cs                              # diperbarui: SourceFormat
└── Services/FinanceOpeningItemBatchService.cs                 # diperbarui

Areas/Corporate/FinanceManagement/Collection/
└── Services/FinanceTransactionProofService.cs                 # diperbarui: bagian unggah dibuka

Storage/templates/finance/                                     # FOLDER BARU (berkas statis, bukan kode)
├── opening-item-receivable.csv                                # BARU
├── opening-item-receivable.xlsx                               # BARU
├── opening-item-supplier-payable.csv                          # BARU
└── opening-item-supplier-payable.xlsx                         # BARU
```

`Readers/` adalah folder baru di dalam submodule yang **sudah terdaftar** prefix `Fin`, sehingga
**nol** gerbang `QBE-MOD-003` — sama seperti revisi 14.

**Empat berkas templat, bukan dua.** `ItemKind` sudah memisahkan piutang dari utang (`L.4.3`), dan
`FIN-DEC-140` menuntut satu templat per format. Dua jenis kali dua format = empat berkas, dan
keempatnya **MUST** dijaga sinkron berpasangan.

## M.6 Endpoint

Perubahan kontrak selengkapnya pada `contracts/api-contract.md` bagian `F.2` dan `F.3`. Ringkasnya:

| Method dan path | Yang berubah | Hak akses |
|---|---|---|
| `GET /opening-item-batches/template` | **Ruas `format` ditambahkan** di samping `itemKind`. Keduanya wajib; `format` di luar `CSV`/`XLSX` ditolak `400` | `FinanceOpeningItemBatch : Read` |
| `POST /opening-item-batches` | Menerima **CSV dan XLSX** pada endpoint yang sama. Format ditentukan dari tipe media/ekstensi, bukan dari ruas pengguna | `FinanceOpeningItemBatch : Create` |
| `POST /transaction-proofs` | Bagian unggah **dibuka**: aturan berkas `M.3` ditegakkan. Kode status bertambah `413` dan `503` | `FinanceTransactionProof : Create` |
| `GET /transaction-proofs/{id}` | Bentuknya tidak berubah. Batas akses per pemilik dicatat pada `permission-audit-matrix.md` `H.3` | `FinanceTransactionProof : Read` |

**Nol endpoint `PUT` dan `DELETE` pada grup bukti** — lihat `FIN-DES-092`.

## M.7 Status model, migration, dan data master

| Model | Status | Dampak migration |
|---|---|---|
| `FinOpeningItemBatch` | **`Diperbarui`** | **Satu kolom**: `SourceFormat` `string(10)`, wajib, tanpa bawaan, tanpa index |
| `FinTransactionProof` | `Sudah ada` (rencana revisi 14) | **Nol perubahan kolom.** Dua keterangan kolom yang menyebut "menunggu `FIN-OQ-075`" diperbarui pada kamus data, bukan skemanya |
| Seluruh model lain | `Sudah ada` | **Nol perubahan** |

### Rencana migration

| # | Nama | Status | Alasan |
|---:|---|---|---|
| 4 | `AddFinanceOpeningItemMigration` | **Diperbarui, bukan ditambah** | Keempat migration revisi 14 **belum dibuat** (`FIN-OQ-051` masih terbuka; catatan revisi 14 menulis "NOL migration dibuat"). `SourceFormat` karena itu **MUST** masuk ke migration keempat yang sudah direncanakan, **bukan** menjadi migration kelima |

**Nol migration baru pada revisi ini.** Bila `FIN-OQ-051` sudah dijawab dan migration keempat sudah
dibuat sebelum kolom ini turun, barulah ia menjadi migration kelima tersendiri — dan pada keadaan itu
rencana ini **MUST** dibaca ulang, bukan diikuti apa adanya.

### Rencana data master awal

| Isi | Minimum | Catatan |
|---|---|---|
| `FinanceManagement:TransactionProof:AllowedExtensions` | `.pdf`, `.jpg`, `.jpeg`, `.png` beserta tipe medianya | Nilai bawaan sah dipakai bila kuncinya belum ada |
| `FinanceManagement:TransactionProof:MaxFileSizeBytes` | **Belum ada nilainya** (`FIN-OQ-082`) | Tanpa nilai, unggah bukti **ditolak** — fail-closed yang disengaja |
| Empat berkas templat | Keempatnya ada dan kolomnya sinkron berpasangan | Modul tidak dapat dipakai tanpa templat: petugas tidak punya bentuk berkas yang sah |

## M.8 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Endpoint `PUT`/`DELETE` bukti | `FIN-DEC-139` melarang penggantian. Endpoint yang ada lalu selalu menolak lebih buruk daripada endpoint yang tidak ada |
| Pembersih berkala baris bukti menggantung | Melanggar "sistem tidak pernah menghapus bukti otomatis", dan berisiko menghapus bukti yang pembayarannya sedang disiapkan |
| Kolom `RetentionUntil` pada bukti | Retensi dokumen keuangan **bukan** milik modul ini (batas scope closure pass `FIN-DEC-139`) |
| Pembatasan akses bukti per pemilik transaksi | Menuntut mekanisme hak akses yang belum dimiliki platform; menambahkannya menahan `EPIC FIN-23` lagi (`FIN-DEC-139`) |
| Dua paket XLSX — satu baca, satu tulis | `FIN-DEC-140` mengunci **tepat satu**. Satu paket yang mampu keduanya memenuhi kebutuhan |
| `EPPlus` versi 5 ke atas | **DILARANG** `FIN-DEC-140`: lisensinya komersial sejak v5 |
| Deteksi format dari ruas yang diisi pengguna | Pengguna dapat memaksa pembaca yang salah; tipe media dan ekstensi lebih sulit dipalsukan dan sudah tersedia |
| Konversi XLSX ke CSV sebelum dibaca | Menghilangkan tipe sel, membuang keunggulan XLSX, dan menambah bentuk kegagalan ketiga |
| Satu berkas templat untuk kedua jenis item | `ItemKind` memisahkan keduanya; satu templat bersama memaksa kolom yang tidak relevan ikut terbaca |
| Penguraian angka/tanggal di dalam masing-masing pembaca | Melahirkan dua aturan format yang dapat berselisih. Penguraian terjadi di lapisan validasi, dan pembaca memulangkan teks mentah |


---

# AMENDMENT REVISI 16 — Penyelarasan ambang, batch migrasi, dan selisih kas (`FIN-DEC-141`..`FIN-DEC-160`)

```yaml
blueprint_id: FIN-BP-001
revision: 16
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin (Product/Domain Finance)
approved_at: 2026-10-04
input_revision: 00-interview-decisions.md — dua Amendment pass 4 Oktober 2026 (FIN-DEC-141..FIN-DEC-160)
input_capability_map: 01-existing-capability-map.md bagian 20 beserta addendum 20.14 (4 Oktober 2026)
backend_source_sha: 5d6bb8bf
frontend_source_sha: ae2ed334e
contract_versions_dihasilkan: [FIN-API-1.7, FIN-VAL-1.9, FIN-TEST-1.10, FIN-MVP-1.11]
contract_versions_TIDAK_bergerak: [FIN-STATE-1.6, FIN-PERM-1.8, FIN-INTEGRATION-1.7]
dampak_kompatibilitas: ADA PERUBAHAN MEMUTUS pada satu endpoint yang sudah berjalan — bagian N.9
```

**Sifat revisi ini berbeda dari revisi 14 dan 15.** Keduanya menggambar kemampuan **baru**. Revisi 16
**menyelaraskan kemampuan yang sudah dibangun** terhadap dua puluh keputusan yang lahir **sesudah**
source-nya jadi. Jadi di sini tidak ada epic baru, tidak ada bounded context baru, dan tidak ada tabel
baru. Yang ada: satu kolom dibuang, satu kolom ditambah, tiga respons bertambah ruas, satu endpoint
diubah bentuknya, dan dua aturan validasi baru.

**Kenapa arahnya begitu.** Urutan normalnya adalah keputusan → desain → task. Pada `REV-14A`..`14E`
urutannya terbalik untuk sebagian hal: layar dibangun lebih dulu, dan pembangunannya **menemukan**
pertanyaan yang belum pernah ditanyakan — misalnya "apa arti tanggal berlaku pada ambang kalau tidak ada
yang membacanya". Revisi ini menutup selisih itu. Capability map bagian 20.9 mencatat akibatnya dengan
jelas: **source hari ini bukan lagi rujukan perilaku target.**

## N.1 Apa yang diperiksa pada source

| Hal | Temuan | Lokasi |
|---|---|---|
| `EffectiveFrom` pada ambang | Disimpan, tetapi **tidak satu pun** pemeriksaan pembayaran langsung membacanya | `FinanceReceivableService.cs:760`, `FinanceSupplierPayableService.cs:303` |
| Penanda versi pada ambang | **Tidak ada.** `PUT` menimpa baris aktif tanpa memeriksa apa pun | `DirectPaymentThresholdService.UpdateAsync` |
| Nama pelaku | Respons ambang dan batch hanya memuat ID pengguna | `DirectPaymentThresholdDtos.cs`, `OpeningItemBatchDtos.cs` |
| Periode tanpa rekap kas harian | Saldo penutupan `0`, tanggal rekap kosong, dan `HasVariance = true` | `FinanceSubledgerBalanceCalculator.CalculateCashVarianceAsync` |
| Batas jumlah baris berkas migrasi | **Tidak ada.** Berkas dibaca seluruhnya ke memori | `FinanceOpeningItemBatchService.UploadAsync` |
| Unggah ulang berkas batch | Sudah ada sejak `BE-FIN-085` | `FinanceOpeningItemBatchesController` `POST /{id}/reupload` |
| Pengecualian nol pada mutasi `SALDO-AWAL` | Sudah ada sejak `BE-FIN-084`, dijaga service **dan** batasan basis data | `FinanceSubledgerMovementService`, `FinCashMovementConfiguration` |

## N.2 Tabel kepemilikan data

Pertahanan terhadap duplikasi entity. Revisi ini **nol** tabel baru.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di sini |
|---|---|:---:|:---:|
| Ambang pembayaran langsung (`MstDirectPaymentThreshold`) | Finance Management | Ya | **Tidak** — kolomnya diubah, tabelnya tetap |
| Batch migrasi tagihan lama (`FinOpeningItemBatch`) | Finance Management | Ya | **Tidak** |
| Buku mutasi kas (`FinCashMovement`) | Finance Management | Ya | **Tidak** — hanya batasan nominalnya yang dilonggarkan |
| Rekap kas harian (`FinDailyCashSnapshot`) | Finance Management | Ya, dibaca | **Tidak** |
| Identitas pengguna (nama tampilan pelaku) | Platform (`Users`) | Ya, **dibaca saja** | **Tidak** — nama diambil saat menyusun respons, tidak disalin ke tabel Finance |
| Saldo awal cutover (`FinOpeningBalance`) | Finance Management | Ya | **Tidak** |

**Satu catatan penting tentang nama pelaku.** `FIN-DEC-151` menuntut nama pengubah dan penyetuju tampil di
layar. Nama itu **MUST NOT** disalin menjadi kolom pada tabel Finance. Alasannya: nama pegawai berubah
(menikah, koreksi ejaan), dan salinan akan membeku sambil mengaku sebagai fakta. Nama diambil saat
menyusun respons dari tabel pengguna milik Platform, pola yang sudah dipakai `PettyCashBudgetService` dan
kini juga `FinanceOpeningBalanceService` (`BE-FIN-084`).

## N.3 Keputusan arsitektur baru

### `FIN-DES-094` — Ambang memakai penanda versi, dan tanggal berlaku dibuang

`FIN-DEC-145` menetapkan ambang **selalu berlaku seketika**, dan `FIN-DEC-153` membuang kolom tanggal
berlakunya. `FIN-DEC-146` menuntut perubahan bersamaan tidak saling menimpa.

| Hal | Keputusan |
|---|---|
| Kolom `EffectiveFrom` | **Dibuang.** Ia menjanjikan perubahan terjadwal yang tidak pernah ditegakkan siapa pun |
| Kolom `RowVersion` | **Ditambah** (`Guid`, wajib, `[ConcurrencyCheck]`), mengikuti pola `FinOpeningBalance` dan `FinOpeningItemBatch` |
| Bentuk permintaan ubah | `ExpectedRowVersion` **wajib**, **kecuali** penetapan ambang pertama kali — saat itu belum ada baris, sehingga tidak ada versi yang dapat dikirim |
| Bila versi basi | `409` beserta pesan yang menyuruh memuat ulang. **Bukan** menimpa |
| Kapan ambang berlaku | Seketika setelah tersimpan. Tanggal perubahan terakhir dibaca dari kolom audit `IdentityModel`, bukan dari kolom tersendiri |

**Kenapa satu migration, bukan dua.** Menambah `RowVersion` dan membuang `EffectiveFrom` menyentuh tabel
yang sama. Memecahnya menjadi dua migration berarti dua kali menyentuh tabel yang sudah berjalan tanpa
manfaat apa pun.

**Contoh.** Pejabat A dan B sama-sama membuka layar ambang bernilai Rp 5.000.000. A menyimpan
Rp 8.000.000. B lalu menyimpan Rp 3.000.000 dari data lama; permintaan B membawa versi yang sudah basi,
sehingga ditolak `409`. B memuat ulang, melihat Rp 8.000.000 beserta alasan dan nama A, lalu memutuskan
apakah tetap mengubahnya.

### `FIN-DES-095` — Nama pelaku dikirim pada respons, bukan disimpan

`FIN-DEC-151` menuntut nama pengubah ambang dan nama penyetuju batch tampil.

| Hal | Keputusan |
|---|---|
| Cara memperolehnya | Dibaca dari tabel pengguna saat menyusun respons: `DisplayName ?? UserName ?? Email ?? UserCode` — pola yang sudah berjalan (`PettyCashBudgetService`, `FinanceOpeningBalanceService`) |
| Disimpan ke tabel Finance | **Tidak** (lihat N.2) |
| Bila penggunanya tidak lagi ditemukan | Ruas nama bernilai kosong; layar menuliskan keterangan bahwa namanya tidak tersedia, **bukan** menampilkan ID mentah |
| Biaya pembacaan | Satu kueri tambahan per permintaan. Untuk daftar batch, nama seluruh penyetuju diambil **sekali** untuk satu halaman, bukan satu kueri per baris |
| Privasi | Nama pegawai terlihat oleh siapa pun yang boleh membaca layar itu. Diterima sadar; **MUST** disampaikan saat menyerahkan modul |

### `FIN-DES-096` — Berkas migrasi dibatasi 10.000 baris, dan batasnya ditegakkan sebelum berkas disimpan

`FIN-DEC-155` menetapkan batas 10.000 baris per berkas.

| Hal | Keputusan |
|---|---|
| Tempat pemeriksaan | Di dalam pemeriksaan berkas yang sudah ada (`ReadAndCheckUploadAsync`), **sesudah** berkas berhasil diurai menjadi baris dan **sebelum** berkas disimpan ke disk maupun basis data |
| Kenapa sesudah diurai | Jumlah baris sebenarnya hanya diketahui setelah penguraian. Menghitung dari ukuran berkas adalah terkaan, dan `FIN-DEC-140` melarang menebak |
| Kenapa sebelum disimpan | Berkas yang ditolak **tidak boleh** meninggalkan jejak di disk maupun baris batch |
| Perilaku bila melewati batas | `400` beserta pesan yang menyebut batasnya dan menyarankan memecah berkas |
| Berlaku pada | Unggah **dan** unggah ulang — keduanya memakai pemeriksaan yang sama, sehingga aturannya tunggal |
| Batas disimpan di mana | **Konstanta kode**, bukan konfigurasi. Ia keputusan desain (`FIN-DEC-155`), bukan nilai yang disetel per lingkungan seperti batas ukuran berkas bukti |

**Kenapa bukan konfigurasi.** Batas ukuran berkas bukti (`FIN-OQ-082`) adalah nilai operasional yang
bergantung pada penyimpanan. Batas jumlah baris adalah batas **ketahanan transaksi**: persetujuan batch
melahirkan seluruh item dalam satu transaksi, dan angka ini menjaga transaksi itu tetap sanggup.
Menjadikannya konfigurasi membuka jalan seseorang menaikkannya tanpa memahami akibatnya.

### `FIN-DES-097` — Unggah ulang berkas batch Draf: aturan unggah tunggal, berkas lama baru diganti setelah basis data aman

Sudah dibangun `BE-FIN-085`; digambar di sini supaya desain menyusul source, bukan sebaliknya.

| Hal | Keputusan |
|---|---|
| Status yang boleh | **Hanya `DRAFT`.** `VALIDATED`, `APPROVED`, `LOCKED`, `REJECTED` ditolak `409` |
| Jenis item | **Tidak dapat diganti.** Pemeriksaan berkas memakai `ItemKind` milik batch |
| Hasil validasi lama | **Dibuang** — ia tidak lagi berlaku untuk berkas yang baru |
| Saldo awal Accounting yang sudah dinyatakan | **Dipertahankan.** Itu pernyataan petugas atas dokumen Accounting, bukan hasil bacaan berkas |
| Aturan pemeriksaan berkas | **Satu**, dipakai bersama unggah dan unggah ulang. Dua salinan aturan akan berselisih cepat atau lambat |
| Urutan penyimpanan | Berkas baru ditulis ke jalur sementara → basis data disimpan → berkas sementara menggantikan berkas final → berkas lama berformat berbeda dibuang |
| Bila basis data gagal | Berkas sementara dihapus; **berkas lama tidak tersentuh** |

**Risiko yang tidak ditutup desain ini, dan disebut apa adanya.** Bila penggantian berkas fisik gagal
**setelah** basis data tersimpan (misalnya berkas terkunci proses lain), metadata menunjuk berkas baru
sementara isinya masih yang lama. Jendelanya sempit, tetapi tidak nol: tidak ada transaksi yang mencakup
basis data dan sistem berkas sekaligus. Mitigasi yang dipilih adalah **urutan** di atas — basis data
disimpan lebih dulu sehingga kegagalan menyisakan keadaan yang dapat diulang, bukan batch tanpa berkas.

### `FIN-DES-098` — Selisih kas menyatakan "belum ada rekap" sebagai keadaan, bukan angka nol

`FIN-DEC-152`. Ini satu-satunya **perubahan memutus** revisi ini (lihat N.9).

| Hal | Keputusan |
|---|---|
| Masalahnya | Periode tanpa rekap kas harian dijawab saldo penutupan `0`, selisih = `0 − posisi`, dan `HasVariance = true`. Nol itu **bukan** angka rekap, dan selisihnya **bukan** selisih |
| Bentuk baru | `DailyCashClosingBalance` dan `VarianceAmount` menjadi **boleh kosong**; `HasVariance` bernilai salah; satu ruas penanda baru menyatakan rekap belum ada |
| Kenapa penanda tersendiri | Tanggal rekap yang kosong sudah menjadi petunjuk, tetapi itu **menyimpulkan** keadaan dari ketiadaan data. Penanda eksplisit membuat pembaca API mana pun — bukan hanya layar ini — membacanya sama |
| Mutasi penjelas | Tetap dikirim. Mutasi kas periode itu tetap ada walaupun rekapnya tidak |
| Posisi kas terhitung | Tetap dikirim apa adanya. Ia tidak bergantung pada rekap harian |

**Contoh.** Petugas membuka perbandingan kas Oktober 2026 sementara belum ada satu pun rekap kas harian
bulan itu. Sebelum keputusan ini layar menerima *"saldo penutupan Rp 0, selisih −Rp 70.000.000"* dan
seorang pembaca yang teliti akan mengira kas rumah sakit kosong. Sesudahnya layar menerima keadaan
*belum ada rekap* beserta posisi terhitung Rp 70.000.000, dan menulis "Belum ada rekap" pada kolom
saldo penutupan.

## N.4 Class diagram — hanya yang berubah

```mermaid
classDiagram
    class MstDirectPaymentThreshold {
        +Guid Id
        +decimal Amount
        +string ChangeReason
        +bool IsActive
        +Guid RowVersion
        --DIBUANG--
        -DateOnly EffectiveFrom
    }
    class DirectPaymentThresholdService {
        +GetActiveAsync() DirectPaymentThresholdResponse
        +UpdateAsync(request, actorUserId) DirectPaymentThresholdResponse
        -GetUserNamesAsync(userIds) Dictionary
    }
    class FinanceOpeningItemBatchService {
        +UploadAsync(file, itemKind, actor)
        +ReuploadAsync(id, file, expectedRowVersion, actor)
        -ReadAndCheckUploadAsync(file, itemKind)
        -GetUserNamesAsync(userIds) Dictionary
    }
    class FinanceSubledgerBalanceCalculator {
        +CalculatePositionAsync(asOfDate)
        +CalculateCashVarianceAsync(periodCode)
    }
    DirectPaymentThresholdService --> MstDirectPaymentThreshold : membaca dan memperbarui
    FinanceOpeningItemBatchService ..> MstDirectPaymentThreshold : tidak berhubungan
```

## N.5 Penjelasan class

| Class | Status | Lokasi file | Keterangan |
|---|---|---|---|
| `MstDirectPaymentThreshold` | **Diperbarui** | `Areas/Corporate/FinanceManagement/MasterData/Models/MstDirectPaymentThreshold.cs` | `RowVersion` ditambah; `EffectiveFrom` dibuang |
| `MstDirectPaymentThresholdConfiguration` | **Diperbarui** | `Repositories/Configurations/Corporate/FinanceManagement/MasterData/MstDirectPaymentThresholdConfiguration.cs` | Pemetaan `EffectiveFrom` dibuang; `RowVersion` ditambah. Unique index parsial satu baris aktif **tidak berubah** |
| `DirectPaymentThresholdService` | **Diperbarui** | `Areas/Corporate/FinanceManagement/MasterData/Services/DirectPaymentThresholdService.cs` | Memeriksa `ExpectedRowVersion`, memutar `RowVersion`, mengambil nama pengubah |
| `UpdateDirectPaymentThresholdRequest` | **Diperbarui** | `Areas/Corporate/FinanceManagement/MasterData/DTOs/DirectPaymentThresholdDtos.cs` | `EffectiveFrom` dibuang; `ExpectedRowVersion` ditambah |
| `DirectPaymentThresholdResponse` | **Diperbarui** | idem | `EffectiveFrom` dibuang; `RowVersion` dan `LastChangedByName` ditambah |
| `DirectPaymentThresholdController` | **Diperbarui** | `Areas/Corporate/FinanceManagement/MasterData/Controllers/DirectPaymentThresholdController.cs` | `PUT` menangani `409`. Atribut akses **tidak berubah** |
| `FinanceOpeningItemBatchService` | **Diperbarui** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceOpeningItemBatchService.cs` | Batas 10.000 baris; nama penyetuju pada respons |
| `OpeningItemBatchResponse` | **Diperbarui** | `Areas/Corporate/FinanceManagement/AccountingIntegration/DTOs/OpeningItemBatchDtos.cs` | `ApprovedByName` ditambah |
| `FinanceSubledgerBalanceCalculator` | **Diperbarui** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceSubledgerBalanceCalculator.cs` | Keadaan "belum ada rekap" |
| `CashVarianceResponse` | **Diperbarui** | `Areas/Corporate/FinanceManagement/AccountingIntegration/Dtos/SubledgerPositionDtos.cs` | Dua ruas menjadi boleh kosong; satu penanda baru |
| `ReuploadOpeningItemBatchRequest` | **Sudah ada** | `.../DTOs/OpeningItemBatchDtos.cs` | Dibuat `BE-FIN-085` |

## N.6 Arsitektur folder

Nol folder baru. Nol berkas baru. Seluruh perubahan terjadi pada berkas yang sudah ada:

```text
Areas/Corporate/FinanceManagement/
├── MasterData/
│   ├── Models/MstDirectPaymentThreshold.cs            [Diperbarui]
│   ├── DTOs/DirectPaymentThresholdDtos.cs             [Diperbarui]
│   ├── Services/DirectPaymentThresholdService.cs      [Diperbarui]
│   └── Controllers/DirectPaymentThresholdController.cs [Diperbarui]
└── AccountingIntegration/
    ├── DTOs/OpeningItemBatchDtos.cs                   [Diperbarui]
    ├── Dtos/SubledgerPositionDtos.cs                  [Diperbarui]
    └── Services/
        ├── FinanceOpeningItemBatchService.cs          [Diperbarui]
        └── FinanceSubledgerBalanceCalculator.cs       [Diperbarui]
Repositories/Configurations/Corporate/FinanceManagement/MasterData/
└── MstDirectPaymentThresholdConfiguration.cs          [Diperbarui]
```

**Utang teknis yang diwarisi, bukan dibuat revisi ini, dan jangan ditiru.** Dua folder DTO hidup
berdampingan pada rumpun `AccountingIntegration`: `DTOs/` (huruf besar) dan `Dtos/`. Keduanya sudah ada
sebelum revisi ini. Revisi ini **mengikuti** letak berkas yang sudah ada, dan **tidak** merapikannya
diam-diam — perapian folder adalah task tersendiri yang menyentuh banyak `using`. Dicatat agar pembaca
berikutnya tidak menyangka ini pilihan desain. Hal yang sama berlaku untuk pendaftaran DI layanan Finance
yang tinggal di berkas registrasi milik Billing (capability map `FIN-CAP-060`).

## N.7 Status model dan rencana migration

| Tabel | Status | Kolom yang berubah |
|---|---|---|
| `MstDirectPaymentThreshold` | **Diperbarui** | `EffectiveFrom` **dibuang**; `RowVersion` (`Guid`, wajib) **ditambah** |
| Tabel lain | Tidak berubah | — |

### Rencana migration

| Hal | Isi |
|---|---|
| Nama | `AlterMstDirectPaymentThresholdRowVersion` |
| Urutan | Sesudah `RelaxFinCashMovementAmountForZeroOpeningBalance` (migration terakhir yang sudah diterapkan) |
| Isi `Up` | (1) Tambah kolom `RowVersion` bertipe `uuid` `NOT NULL` dengan bawaan `gen_random_uuid()` agar baris yang sudah ada ikut terisi; (2) cabut bawaan itu sesudah terisi, supaya nilai berikutnya datang dari aplikasi; (3) buang kolom `EffectiveFrom` |
| Dapat dijalankan tanpa mematikan layanan | **Tidak sepenuhnya.** Membuang kolom pada tabel yang sudah berjalan **MUST NOT** dilakukan sementara aplikasi versi lama masih membacanya. Urutan yang aman: terapkan migration **bersamaan** dengan rilis aplikasi yang sudah berhenti memakai `EffectiveFrom`, atau pecah menjadi dua rilis (rilis 1 berhenti memakai kolomnya; rilis 2 membuangnya) |
| Pengisian data lama | Satu baris, atau nol baris bila ambang belum pernah ditetapkan. `gen_random_uuid()` menanganinya |
| Langkah mundur (`Down`) | Tambah kembali `EffectiveFrom` (`date NOT NULL` dengan bawaan `CURRENT_DATE` lalu cabut bawaannya), lalu buang `RowVersion`. **Nilai tanggal lama tidak dapat dikembalikan** — ia memang dibuang `FIN-DEC-153` |
| Wewenang | Pembuatan berkas migration memakai `FIN-DEC-138`; **penerapannya ke basis data tetap milik Yasmin** |

**Peringatan yang MUST dibaca sebelum task mengerjakannya.** Satu migration sebelumnya
(`RelaxFinCashMovementAmountForZeroOpeningBalance`) **ditulis tangan** tanpa `dotnet ef`. Sebelum migration
baru dibuat, `dotnet ef migrations has-pending-model-changes` **MUST** dijalankan dan bersih; bila tidak,
migration baru akan membawa perubahan yang tidak disengaja dari snapshot yang berselisih.

### Rencana data master awal

| Tabel master | Isi minimum |
|---|---|
| `MstDirectPaymentThreshold` | **Nol baris, dan itu disengaja.** `FIN-DEC-154` menetapkan sistem tidak mengisi angka bawaan; pejabat berwenang menetapkan ambang pertama lewat layar sebagai prasyarat go-live. Selama kosong, seluruh pembayaran langsung ditolak — perilaku yang diinginkan |

## N.8 Nilai konfigurasi yang MUST diisi sebelum go-live

Bukan kode, bukan migration — tetapi tanpanya kemampuan yang sudah dibangun tidak dapat dipakai.
Capability map 20.4 menemukan `appsettings.json` **nol** memuat kunci Finance.

| Kunci | Nilai yang diputuskan | Akibat bila kosong |
|---|---|---|
| `FinanceManagement:TransactionProof:MaxFileSizeBytes` | `10485760` (10 MB, `FIN-DEC-156`) | Unggah bukti **selalu** `503`, sehingga seluruh jalur pembayaran langsung tidak dapat dipakai |
| `FinanceManagement:TransactionProof:AllowedExtensions` | Boleh dikosongkan — daftar bawaannya sudah diputuskan `FIN-DEC-139` | Memakai bawaan; aman |
| `Finance:AccountingDispatch:*` | Menunggu G3 | Worker pengiriman mati; disengaja |
| `Finance:SubledgerSnapshotScheduler:*` | Menunggu keputusan operasional | Penjadwal mati; disengaja |
| `Finance:CashierShiftMarkerScheduler:*` | Menunggu keputusan operasional | Penjadwal mati; disengaja |

## N.9 Perubahan memutus — satu, dan ia pada permukaan baca

| Endpoint | Yang berubah | Siapa yang terdampak |
|---|---|---|
| `GET /accounting-events/subledger-balances/{accountingPeriodCode}/variance` | `DailyCashClosingBalance` dan `VarianceAmount` menjadi **boleh kosong**; satu ruas penanda ditambah | Pembaca mana pun yang mengira kedua ruas itu selalu berisi angka |

**Siapa yang sebenarnya membacanya hari ini.** Hanya layar Snapshot Saldo Subledger (`FE-FIN-029`).
Layar itu sudah menangani keadaan "belum ada rekap" dengan menyimpulkannya dari tanggal rekap yang kosong,
sehingga ia **tidak akan rusak** oleh perubahan ini; penyesuaiannya adalah berhenti menyimpulkan dan mulai
membaca penanda resmi. Tidak ada konsumen lain di dalam repository.

**Urutan rilis.** Karena satu-satunya pembaca sudah tahan terhadap nilai kosong, backend **boleh** dirilis
lebih dulu. Ini berbeda dari perubahan memutus revisi 14 (`FIN-API-1.5` F.8) yang menuntut layar dirilis
lebih dulu.

## N.10 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Tabel riwayat perubahan ambang | Ditolak `FIN-DES-086` dan tidak dihidupkan kembali. Kolom audit dan logger sudah menjawab perubahan terakhir, dan `FIN-DEC-145` menghapus satu-satunya alasan teknis untuk mengingat ambang lama (perubahan terjadwal) |
| Kolom `LastChangedByName` pada tabel ambang | Menyalin nama pegawai membuatnya membeku saat nama aslinya berubah. Nama dibaca saat menyusun respons (N.2) |
| Mempertahankan `EffectiveFrom` dan menegakkannya | Menegakkan tanggal berlaku menuntut sistem mengingat ambang lama dan baru sekaligus, yaitu tabel riwayat yang sudah ditolak |
| Batas jumlah baris sebagai konfigurasi | Ia batas ketahanan transaksi, bukan nilai operasional (`FIN-DES-096`) |
| Memecah persetujuan batch besar menjadi beberapa transaksi | Melanggar `FIN-DEC-129`: seluruh item lahir atau tidak sama sekali. Batas 10.000 baris ada justru supaya transaksi tunggal tetap sanggup |
| Menolak penguncian saldo awal Kas Kasir bernilai nol | Sudah diputuskan sebaliknya (`FIN-DEC-143`); mutasi nol tetap meninggalkan jejak |
| Endpoint menghidupkan ketiga hosted service dari layar | Menjadi jalan memutar gerbang G3 dan keputusan operasional. Pengaktifan lewat konfigurasi lingkungan |
| Mengembalikan `Notes` pada setujui/kunci saldo awal | Dibuang `FIN-DEC-141` karena tidak pernah disimpan. Menambah kolomnya berarti memutuskan retensi catatan persetujuan, yang belum pernah diminta |

---

# AMENDMENT REVISI 17 — Piutang Manfaat Karyawan, sisi Finance (`EPIC FIN-04`, bagian O)

| Field | Nilai |
|---|---|
| Revisi | 17 (amandemen kecil atas revisi 16) |
| Status | `approved` — disetujui pemilik (Yasmin, 5 Oktober 2026) |
| Tanggal | 5 Oktober 2026 |
| Masukan keputusan | `00-interview-decisions.md` — `FIN-DEC-161`..`182`, pass 5 Oktober 2026 |
| Masukan gerbang | `evidence/24-gerbang-kelengkapan-requirement-piutang-manfaat-karyawan.md`, kesiapan `PARTIALLY_READY` |
| `domain_architecture_readiness` | `DOMAIN_ARCHITECTURE_NOT_RUN` — meneruskan deviasi tercatat pemilik 20 September 2026. Kelima slice yang dirancang di sini seluruhnya berada di dalam batas Finance, sehingga batas konteks, ownership, dan lifecycle-nya dapat ditetapkan dari bukti yang disetujui tanpa arsitektur domain |
| Backend SHA | `46fa2a91` |
| Frontend SHA | `0ed37b5c4` |
| Keputusan arsitektur baru | `FIN-DES-099`..`FIN-DES-104` |

## O.1 Batas amandemen ini

Yang **dirancang** di sini hanya lima slice yang dinyatakan siap oleh gerbang kelengkapan:

| Slice | Kemampuan | Keputusan yang mendasarinya |
|---|---|---|
| `S2a` | Perjanjian angsuran beserta jadwalnya dan persetujuannya | `FIN-DEC-165`, `FIN-DEC-166` |
| `S2b` | Penumpukan tunggakan dan penerimaan potongan sebagian | `FIN-DEC-168`, `FIN-DEC-179` |
| `S4a` | Menghitung status "bebas tanggungan" per pegawai | `FIN-DEC-170` |
| `S7a` | Mencatat porsi benefit dan menutupnya berkala di Finance | `FIN-DEC-177`, `FIN-DEC-178` |
| `S8` | Penghapusan buku dan penyesuaian piutang karyawan | `FIN-DEC-176` |

Yang **MUST NOT** dirancang di amandemen ini, beserta pemblokirnya:

| Slice | Kemampuan | Pemblokir |
|---|---|---|
| `S1` | Pencatatan piutang porsi pegawai dari serah terima Billing | `FIN-OQ-096`, `FIN-OQ-087`, konfirmasi Billing atas `FIN-DEC-177` |
| `S3` | Pelunasan lewat potongan gaji, dua arah dengan HR | `FIN-OQ-091` |
| `S4b` | Gerbang berhenti kerja di HR | `FIN-OQ-095` |
| `S5` | Koreksi pemilik manfaat | `FIN-OQ-097` |
| `S6` | Batch migrasi piutang karyawan lama | `FIN-OQ-098` |
| `S7b` | Kontrak kejadian dan jurnal ke Accounting | `FIN-OQ-103` |

**Akibat yang MUST dibaca bersama:** kelima slice yang dirancang di sini **tidak dapat dipakai di
produksi** sebelum `S1` terbuka, karena tanpa `S1` tidak ada piutang karyawan yang bisa dilekati
perjanjian maupun dihitung status bebas tanggungannya. Yang diberikan amandemen ini adalah desain yang
siap, bukan kemampuan yang siap dirilis. `EPIC FIN-04` tetap `OPEN DECISION`.

## O.2 Tabel kepemilikan data

Pertahanan langsung terhadap duplikasi entity. Kolom terakhir adalah yang paling penting dibaca.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di sini |
|---|---|---|---|
| Kartu piutang pasien dan penjamin (`FinReceivable`, `FinReceivableItem`) | **Finance** | Ya, sebagai induk perjanjian dan sasaran pelunasan | **Tidak** — dipakai apa adanya |
| Buku mutasi piutang (`FinReceivableMovement`) | **Finance** | Ya, setiap perubahan saldo menulis satu baris | **Tidak** — hanya menambah dua nilai jenis mutasi |
| Penghapusan buku dan penyesuaian piutang (`FinReceivableWriteOff`, `FinReceivableAdjustment`) | **Finance** | Ya, dipakai ulang apa adanya untuk jenis debitur karyawan (`S8`) | **Tidak** |
| Penerimaan uang dan alokasinya (`FinReceipt`, `FinReceiptAllocation`) | **Finance** | **Tidak** — pelunasan internal bukan penerimaan uang, lihat `FIN-DES-102` | **Tidak** |
| Profil pegawai, enrollment benefit, dan tanggungannya | **HR** | Ya, **hanya Id pemilik manfaat** yang sudah tersimpan pada kartu piutang | **Tidak** — Finance tidak menyalin nama, plafon, maupun hubungan keluarga |
| Potongan gaji, slip, dan periode penggajian | **HR** | **Tidak pada amandemen ini** — jalurnya milik `S3` yang tertahan | **Tidak** |
| Master penjamin asuransi dan penjamin perusahaan | **Administrator** | Ya, **hanya Id** sebagai identitas debitur | **Tidak** |
| Kejadian dan jurnal akuntansi | **Accounting** | Ya, lewat outbox kejadian yang sudah ada | **Tidak** — bentuk kejadiannya sendiri tertahan `FIN-OQ-103` |
| **Perjanjian angsuran atas sebuah piutang beserta jadwalnya** | **Finance** | Ya | **Baru** — belum ada pemiliknya di modul mana pun |
| **Pelunasan internal porsi manfaat yang ditanggung rumah sakit** | **Finance** | Ya | **Baru** — belum ada pemiliknya di modul mana pun |

Dua kelompok data terakhir adalah satu-satunya yang benar-benar baru. Pemeriksaan sebelum memutuskan
"baru": `FinReceipt` ditolak karena ia berarti uang diterima (`FIN-DES-102`); cicilan pinjaman pegawai HR
(`TrxEmployeeLoanInstallment`) ditolak karena piutang layanan rumah sakit bukan pinjaman uang tunai dan
pemiliknya Finance, bukan HR (`FIN-DEC-166` menyatakannya eksplisit).

## O.3 Keputusan arsitektur baru

| ID | Keputusan | Alasan dan jejaknya |
|---|---|---|
| `FIN-DES-099` | **Perjanjian angsuran menjadi aggregate tersendiri (`FinReceivableInstallmentPlan`) dengan anak `FinReceivableInstallment`, BUKAN kolom tambahan pada `FinReceivable`.** | Satu piutang boleh berganti perjanjian sepanjang hidupnya — diajukan, ditolak, diajukan ulang — dan setiap pengajuan punya pengaju, penyetuju, dokumen, serta jadwalnya sendiri. Menempelkannya sebagai kolom pada kartu piutang akan menghapus histori pengajuan yang ditolak. Mengikuti `FIN-DEC-165`, `FIN-DEC-166` |
| `FIN-DES-100` | **Setiap baris cicilan menyimpan tunggakan terbawa (`CarriedOverAmount`) dan sisa (`OutstandingAmount`) sebagai nilai tersimpan, bukan dihitung ulang saat dibaca.** | `FIN-DEC-168` menyatakan cicilan gagal ikut periode berikutnya, dan `FIN-DEC-179` menambahkan potongan **sebagian**. Menghitungnya ulang setiap kali dibaca berarti hasil laporan berubah ketika aturan pembacaan berubah, dan tunggakan tidak dapat diaudit per periode |
| `FIN-DES-101` | **Status "bebas tanggungan" dihitung saat diminta dari saldo piutang aktif pemilik manfaat; NOL tabel dan NOL kolom baru.** | `FIN-DEC-170` mewajibkan status itu dihitung dan **MUST NOT** diisi tangan. Menyimpannya sebagai kolom membuka celah ia diisi manual atau menjadi basi |
| `FIN-DES-102` | **Pelunasan internal porsi benefit menjadi entity tersendiri (`FinBenefitSettlement` dengan anak `FinBenefitSettlementItem`), BUKAN `FinReceipt` dan BUKAN penghapusan buku.** | `FinReceipt` berarti uang benar-benar diterima, dan check constraint-nya mewajibkan jenis sumber dari daftar tertutup yang semuanya bermakna penerimaan. `FIN-DEC-178` melarang memakai penghapusan buku. Memaksa salah satunya berarti laporan penerimaan kas atau laporan penghapusan piutang menjadi salah |
| `FIN-DES-103` | **Dua nilai jenis mutasi baru ditambahkan pada `FinReceivableMovementTypes`: `POTONGAN-GAJI` dan `PELUNASAN-INTERNAL`. Tidak ada migration untuk ini.** | Diverifikasi pada source `46fa2a91`: `FinReceivableMovementConfiguration` hanya memasang check constraint untuk `Balance` dan `FundingSource`, **tidak** untuk `MovementType`. Nilai baru karena itu cukup ditambahkan pada static class. Nama `POTONGAN-GAJI` dipilih karena `POTONGAN` sudah terpakai untuk potongan atas penerimaan (`FinReceiptDeduction`) dan artinya berbeda |
| `FIN-DES-104` | **Penjamin internal yang ditutup pada satu pelunasan dipilih operator dari daftar penjamin yang sudah ada; TIDAK ada tabel konfigurasi "penjamin benefit".** | `FIN-OQ-102` belum menjawab apakah "RS Benefit" tersimpan sebagai penjamin asuransi atau penjamin perusahaan. Menebaknya sebagai konfigurasi berarti merancang di atas pertanyaan terbuka. Memilih eksplisit juga membuat jejaknya lebih jelas: tercatat penjamin mana yang ditutup pada periode mana |

## O.4 Class diagram

### O.4.1 Konteks perjanjian angsuran piutang

```mermaid
classDiagram
    class FinReceivable {
        +Guid Id
        +string ReceivableNumber
        +string DebtorType
        +Guid? BenefitOwnerId
        +string? BenefitRelationship
        +decimal OutstandingAmount
        +string Status
    }
    class FinReceivableInstallmentPlan {
        +Guid Id
        +string PlanNumber
        +Guid ReceivableId
        +int InstallmentCount
        +decimal InstallmentAmount
        +decimal TotalAgreedAmount
        +string FirstDeductionPeriod
        +string Status
        +Guid RequestedBy
        +Guid? ApprovedBy
    }
    class FinReceivableInstallment {
        +Guid Id
        +Guid PlanId
        +int InstallmentNumber
        +string DeductionPeriod
        +decimal ScheduledAmount
        +decimal CarriedOverAmount
        +decimal PaidAmount
        +decimal OutstandingAmount
        +string Status
    }
    class FinReceivableMovement {
        +Guid Id
        +Guid ReceivableId
        +string MovementType
        +decimal Amount
        +decimal BalanceAfter
    }

    FinReceivable "1" --> "0..*" FinReceivableInstallmentPlan : punya riwayat perjanjian
    FinReceivableInstallmentPlan "1" --> "1..*" FinReceivableInstallment : menjadwalkan
    FinReceivable "1" --> "0..*" FinReceivableMovement : mencatat perubahan saldo
```

### O.4.2 Konteks pelunasan internal porsi benefit

```mermaid
classDiagram
    class FinBenefitSettlement {
        +Guid Id
        +string SettlementNumber
        +string AccountingPeriodCode
        +Guid DebtorReferenceId
        +decimal TotalAmount
        +int ItemCount
        +string Status
        +Guid? PostedBy
    }
    class FinBenefitSettlementItem {
        +Guid Id
        +Guid SettlementId
        +Guid ReceivableId
        +decimal Amount
    }
    class FinReceivable {
        +Guid Id
        +string DebtorType
        +Guid? DebtorReferenceId
        +decimal OutstandingAmount
        +string Status
    }
    class FinAccountingEventOutbox {
        +Guid Id
        +string EventTypeCode
        +string DeliveryStatus
    }

    FinBenefitSettlement "1" --> "1..*" FinBenefitSettlementItem : menutup
    FinBenefitSettlementItem "1" --> "1" FinReceivable : atas
    FinBenefitSettlement "1" --> "0..1" FinAccountingEventOutbox : menerbitkan kejadian (tertahan FIN-OQ-103)
```

## O.5 Penjelasan setiap class

### O.5.1 `FinReceivableInstallmentPlan`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableInstallmentPlan.cs` |
| Kategori | Transaksi Piutang |
| Tanggung jawab utama | Menyimpan satu perjanjian pembayaran bertahap atas satu kartu piutang: berapa besar tiap angsuran, berapa kali, mulai periode gaji kapan, dokumen perjanjian yang ditandatangani, siapa mengajukan, dan siapa menyetujui. Satu kartu piutang boleh memiliki beberapa perjanjian sepanjang hidupnya, tetapi hanya satu yang boleh aktif |
| Field penting | `PlanNumber`, `ReceivableId`, `InstallmentCount`, `InstallmentAmount`, `TotalAgreedAmount`, `FirstDeductionPeriod`, `Status`, `AgreementDocumentPath`, `RequestedBy`, `RequestedAt`, `ApprovedBy`, `ApprovedAt`, `RejectedBy`, `RejectedAt`, `RejectionReason`, `CancelReason`, `RowVersion`, `Notes` |
| Navigation property dan relasi | Milik satu `FinReceivable`; punya banyak `FinReceivableInstallment` |
| Pemakaian dalam alur bisnis | Dibuat staf Finance saat pegawai menyepakati pembayaran bertahap. Berstatus menunggu persetujuan sampai pihak berwenang lain menyetujuinya; jadwal potongannya baru berlaku sesudah itu |
| Catatan desain | Pengaju **MUST NOT** menjadi penyetuju — ditegakkan check constraint, bukan hanya di service. Hanya boleh dibuat untuk piutang berjenis debitur manfaat karyawan pada rilis ini. Total yang disepakati **MUST** sama dengan sisa piutang pada saat disetujui; bila sisanya sudah berubah, perjanjian ditolak agar tidak menjadwalkan angka yang tidak lagi benar |
| Ekuivalen model lama | — |

### O.5.2 `FinReceivableInstallment`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableInstallment.cs` |
| Kategori | Transaksi Piutang |
| Tanggung jawab utama | Menyimpan satu baris jadwal: periode gaji mana, berapa yang dijadwalkan, berapa tunggakan yang ikut terbawa dari periode sebelumnya, berapa yang benar-benar terpotong, dan berapa sisanya |
| Field penting | `PlanId`, `InstallmentNumber`, `DeductionPeriod`, `ScheduledAmount`, `CarriedOverAmount`, `PaidAmount`, `OutstandingAmount`, `Status`, `LastResultAt`, `RowVersion` |
| Navigation property dan relasi | Milik satu `FinReceivableInstallmentPlan` |
| Pemakaian dalam alur bisnis | Dibuat sekaligus sebanyak jumlah angsuran saat perjanjian disetujui. Diperbarui setiap kali hasil potongan gaji diterima — penuh, sebagian, atau gagal |
| Catatan desain | Sisa **MUST** sama dengan dijadwalkan ditambah terbawa dikurangi terbayar, ditegakkan check constraint. Baris ini **MUST NOT** dihapus ketika potongan gagal; ia ditandai tertunggak dan sisanya ikut ke baris berikutnya (`FIN-DEC-168`). Jalur yang menerima hasil potongan dari HR adalah `S3` dan **tertahan** `FIN-OQ-091` — entity ini sudah siap menampungnya |
| Ekuivalen model lama | — |

### O.5.3 `FinBenefitSettlement`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinBenefitSettlement.cs` |
| Kategori | Transaksi Piutang |
| Tanggung jawab utama | Menyimpan satu penutupan berkala atas piutang porsi manfaat yang ditanggung rumah sakit. Satu baris mewakili satu periode akuntansi untuk satu penjamin internal, beserta total dan jumlah piutang yang ditutupnya |
| Field penting | `SettlementNumber`, `AccountingPeriodCode`, `DebtorReferenceId`, `TotalAmount`, `ItemCount`, `Status`, `PostedBy`, `PostedAt`, `CancelReason`, `AccountingEventId`, `RowVersion`, `Notes` |
| Navigation property dan relasi | Punya banyak `FinBenefitSettlementItem`; menunjuk satu baris outbox kejadian akuntansi bila sudah diterbitkan |
| Pemakaian dalam alur bisnis | Dibuat staf Finance pada penutupan periode. Petugas memilih periode dan penjamin internal, melihat lebih dulu piutang apa saja yang akan ditutup, lalu menerbitkannya |
| Catatan desain | Satu periode untuk satu penjamin **MUST** hanya punya satu pelunasan yang tidak dibatalkan — ditegakkan unique index, bukan hanya pemeriksaan di service, agar dua petugas yang menekan tombol hampir bersamaan tidak menutup dua kali. Penerbitan kejadian ke Accounting **tertahan** `FIN-OQ-103`; sampai kontraknya ada, kolom `AccountingEventId` tetap kosong dan itu **bukan** cacat |
| Ekuivalen model lama | — |

### O.5.4 `FinBenefitSettlementItem`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinBenefitSettlementItem.cs` |
| Kategori | Transaksi Piutang |
| Tanggung jawab utama | Menyimpan satu piutang yang ditutup oleh sebuah pelunasan internal, beserta nominal yang ditutup |
| Field penting | `SettlementId`, `ReceivableId`, `Amount` |
| Navigation property dan relasi | Milik satu `FinBenefitSettlement`; menunjuk satu `FinReceivable` |
| Pemakaian dalam alur bisnis | Dibuat bersama induknya; tidak pernah disunting sendiri |
| Catatan desain | Satu kartu piutang **MUST NOT** ditutup dua kali oleh dua pelunasan yang berbeda — ditegakkan unique index pada `ReceivableId` untuk baris yang induknya tidak dibatalkan |
| Ekuivalen model lama | — |

### O.5.5 `FinReceivableMovement`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Diperbarui` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivableMovement.cs` |
| Kategori | Transaksi Piutang |
| Kolom yang berubah | **Nol kolom.** Yang bertambah hanya dua nilai yang sah pada static class `FinReceivableMovementTypes`: `POTONGAN-GAJI` dan `PELUNASAN-INTERNAL` |
| Catatan desain | Tidak ada migration untuk perubahan ini (`FIN-DES-103`). Bila kelak check constraint untuk `MovementType` ditambahkan, kedua nilai ini **MUST** ikut didaftarkan |
| Ekuivalen model lama | — |

### O.5.6 `FinanceReceivableInstallmentPlanService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableInstallmentPlanService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Mengajukan, menyetujui, menolak, dan membatalkan perjanjian angsuran; membangkitkan jadwal angsuran saat disetujui; serta memposting hasil potongan ke baris angsuran dan ke buku mutasi piutang |
| Dipanggil oleh | `FinanceReceivableInstallmentPlansController` |
| Membuka transaksi database | **Ya** — persetujuan membuat jadwal sekaligus; pemostingan hasil potongan memperbarui angsuran, saldo piutang, dan buku mutasi dalam satu transaksi |
| Catatan desain | Nomor perjanjian dialokasikan di service, bukan di controller (`QBE-CODE-002`). Mengikuti pola yang berjalan di modul ini: tanggal ditambah Guid, bukan hitungan baris (`QBE-CODE-003`) |

### O.5.7 `FinanceBenefitSettlementService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceBenefitSettlementService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menghitung lebih dulu piutang porsi benefit yang layak ditutup untuk satu periode dan satu penjamin, membuat pelunasan, menerbitkannya, dan membatalkannya |
| Dipanggil oleh | `FinanceBenefitSettlementsController` |
| Membuka transaksi database | **Ya** — penerbitan menutup banyak kartu piutang, menulis banyak baris mutasi, dan memperbarui induknya sekaligus. Seluruhnya terbit, atau tidak sama sekali |
| Catatan desain | Perhitungan awal (*preview*) **MUST NOT** mengubah data apa pun. Penerbitan **MUST** memakai penguncian agar dua petugas tidak menutup periode yang sama dua kali |

### O.5.8 `FinanceReceivableClearanceService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableClearanceService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menghitung status bebas tanggungan satu atau beberapa pegawai dari saldo piutang aktifnya |
| Dipanggil oleh | `FinanceReceivablesController` (yang sudah ada, status `Diperbarui`) |
| Membuka transaksi database | **Tidak** — hanya membaca |
| Catatan desain | Hasilnya **MUST NOT** disimpan (`FIN-DES-101`). Yang dihitung hanya piutang berjenis debitur manfaat karyawan milik pemilik manfaat itu, dan **MUST NOT** ikut menghitung porsi benefit atas penjamin internal (`FIN-DEC-177`) |

### O.5.9 Controller

| Aspek | `FinanceReceivableInstallmentPlansController` | `FinanceBenefitSettlementsController` | `FinanceReceivablesController` |
|---|---|---|---|
| **Status** | `Baru` | `Baru` | **`Diperbarui`** — endpoint ditambahkan pada controller yang sudah ada |
| **Lokasi file** | `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivableInstallmentPlansController.cs` | `.../Controllers/FinanceBenefitSettlementsController.cs` | `.../Controllers/FinanceReceivablesController.cs` (sudah ada) |
| Service yang dipakai | `FinanceReceivableInstallmentPlanService` | `FinanceBenefitSettlementService` | `FinanceReceivableClearanceService` |
| `ControllerName` pada `[AccessController]` | `FinanceReceivableInstallmentPlan` (baru) | `FinanceBenefitSettlement` (baru) | `FinanceReceivable` — **sudah terdaftar**, tidak ditambah |
| Endpoint yang diurus | Pengajuan, daftar, detail, setujui, tolak, batalkan | Daftar, detail, hitung awal, buat, terbitkan, batalkan | Status bebas tanggungan per pegawai dan sekaligus beberapa pegawai |
| Catatan desain | Controller **MUST NOT** menyentuh `ApplicationDbContext` langsung (`QBE-SVC-001`) | Sama | **Dua endpoint status bebas tanggungan menempel di sini, BUKAN pada controller baru.** Controller baru dengan `ControllerName` yang sama akan mendaftarkan satu modul dua kali di layar Pengaturan → Manajemen Role → Akses Role. Konsekuensinya nol resource hak akses baru untuk kemampuan ini |

### O.5.10 Configuration

Keempat configuration berstatus `Baru` dan tinggal **di luar** `Areas/`, mengikuti aturan struktur:

| File | Lokasi | Relasi yang diatur | Index dan constraint | `DeleteBehavior` |
|---|---|---|---|---|
| `FinReceivableInstallmentPlanConfiguration.cs` | `Repositories/Configurations/Corporate/FinanceManagement/Receivable/` | Ke `FinReceivable` | Unique `PlanNumber`; unique terfilter satu perjanjian aktif per piutang; index `(Status, RequestedAt)`; `CK_..._Status`, `CK_..._MakerChecker`, `CK_..._Amount`, `CK_..._Total` | `Restrict` |
| `FinReceivableInstallmentConfiguration.cs` | sama | Ke `FinReceivableInstallmentPlan` | Unique `(PlanId, InstallmentNumber)`; index `(DeductionPeriod, Status)`; `CK_..._Status`, `CK_..._Balance`, `CK_..._Amount` | `Restrict` |
| `FinBenefitSettlementConfiguration.cs` | sama | Ke `FinAccountingEventOutbox` (opsional) | Unique `SettlementNumber`; unique terfilter `(AccountingPeriodCode, DebtorReferenceId)` untuk yang tidak dibatalkan; `CK_..._Status`, `CK_..._Total`, `CK_..._Posted` | `Restrict` |
| `FinBenefitSettlementItemConfiguration.cs` | sama | Ke `FinBenefitSettlement` dan `FinReceivable` | Unique `(SettlementId, ReceivableId)`; unique terfilter `ReceivableId` untuk induk yang tidak dibatalkan; `CK_..._Amount` | `Restrict` |

`Restrict` dipakai seluruhnya agar histori keuangan tidak terhapus berantai, sejalan dengan konvensi
modul ini.

## O.6 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/Receivable/
├── Models/
│   ├── FinReceivable.cs                               # Sudah ada — tidak disentuh
│   ├── FinReceivableMovement.cs                        # Diperbarui — dua nilai jenis mutasi baru
│   ├── FinReceivableInstallmentPlan.cs                 # Baru
│   ├── FinReceivableInstallment.cs                     # Baru
│   ├── FinBenefitSettlement.cs                         # Baru
│   └── FinBenefitSettlementItem.cs                     # Baru
├── DTOs/
│   ├── FinanceReceivableInstallmentPlanDtos.cs         # Baru
│   ├── FinanceBenefitSettlementDtos.cs                 # Baru
│   └── FinanceReceivableClearanceDtos.cs               # Baru
├── Services/
│   ├── FinanceReceivableInstallmentPlanService.cs      # Baru
│   ├── FinanceBenefitSettlementService.cs              # Baru
│   └── FinanceReceivableClearanceService.cs            # Baru
└── Controllers/
    ├── FinanceReceivablesController.cs                 # Diperbarui — dua endpoint status bebas tanggungan
    ├── FinanceReceivableInstallmentPlansController.cs  # Baru
    └── FinanceBenefitSettlementsController.cs          # Baru

Repositories/Configurations/Corporate/FinanceManagement/Receivable/
├── FinReceivableInstallmentPlanConfiguration.cs        # Baru
├── FinReceivableInstallmentConfiguration.cs            # Baru
├── FinBenefitSettlementConfiguration.cs                # Baru
└── FinBenefitSettlementItemConfiguration.cs            # Baru
```

**Utang teknis yang MUST diketahui, jangan ditiru dan jangan dirapikan diam-diam:** seluruh layanan
Finance didaftarkan di
`Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` —
berkas milik modul Billing, bukan Finance. Tiga service baru di atas **MUST** didaftarkan di berkas yang
sama agar konsisten dengan yang berjalan, dan perapiannya menjadi task tersendiri dengan approval
pemilik arsitektur backend.

## O.7 Status model dan dampak migration

| Tabel | Schema | Status | Kolom yang berubah | Dampak migration |
|---|---|:---:|---|---|
| `FinReceivableInstallmentPlan` | `public` | `Baru` | Seluruh kolom — lihat kamus data | Tabel baru |
| `FinReceivableInstallment` | `public` | `Baru` | Seluruh kolom — lihat kamus data | Tabel baru |
| `FinBenefitSettlement` | `public` | `Baru` | Seluruh kolom — lihat kamus data | Tabel baru |
| `FinBenefitSettlementItem` | `public` | `Baru` | Seluruh kolom — lihat kamus data | Tabel baru |
| `FinReceivableMovement` | `public` | `Diperbarui` | **Nol kolom.** Hanya dua nilai baru pada static class `FinReceivableMovementTypes` | **Nol migration** — tidak ada check constraint pada `MovementType`, diverifikasi pada `46fa2a91` |
| `FinReceivable` | `public` | `Sudah ada` | — | Nol |

**Catatan controller:** `FinanceReceivablesController` berstatus `Diperbarui` karena menerima dua endpoint baru, tetapi itu perubahan source tanpa dampak tabel maupun migration.

## O.8 Rencana migration

Satu migration, satu urutan.

| Hal | Isi |
|---|---|
| Nama yang diusulkan | `AddFinanceReceivableInstallmentAndBenefitSettlement` |
| Urutan | Satu-satunya pada amandemen ini; tidak bergantung migration lain |
| Dapat dijalankan tanpa mematikan layanan | **Ya.** Hanya menambah empat tabel baru; nol kolom pada tabel yang sudah ada, nol constraint pada tabel yang sudah ada, nol perubahan tipe |
| Pengisian data lama | **Tidak ada.** Keempat tabel lahir kosong. Piutang karyawan yang sudah ada belum mungkin ada, karena jalur intake-nya (`S1`) belum terbuka |
| Langkah mundur bila gagal | Menghapus keempat tabel. Aman karena nol data lama yang bergantung padanya dan nol tabel lain yang menunjuk mereka |
| Wewenang | Pembuatan berkas migration dan penerapannya ke basis data adalah **dua wewenang terpisah** yang **tidak** diberikan amandemen ini. Keduanya milik pemilik |

## O.9 Rencana data master awal

| Tabel master | Isi minimum | Keterangan |
|---|---|---|
| — | — | **Amandemen ini tidak membuat tabel master sama sekali.** Keempat tabel baru seluruhnya transaksi |

Satu data yang **MUST** ada sebelum slice `S7a` dapat dipakai, tetapi **bukan** milik Finance: baris
master penjamin "RS Benefit" pada master Administrator. Keberadaan dan jenisnya dilacak `FIN-OQ-102`, dan
pemiliknya pemilik Administrator. Finance tidak membuat baris itu dan tidak membuat salinannya.

## O.10 Invariant dan batas transaksi

| Invariant | Ditegakkan di mana |
|---|---|
| Pengaju perjanjian **MUST NOT** menjadi penyetujunya | Check constraint `CK_FinReceivableInstallmentPlan_MakerChecker`, ditambah pemeriksaan di service. Mengikuti pola `FinReceivableWriteOff` dan `FinPayment` yang sudah berjalan |
| Satu kartu piutang **MUST** hanya punya satu perjanjian aktif | Unique index terfilter pada `ReceivableId` untuk status menunggu persetujuan dan disetujui |
| Total yang disepakati **MUST** sama dengan jumlah seluruh angsuran | Check constraint pada induk, ditambah pemeriksaan saat jadwal dibangkitkan |
| Sisa angsuran **MUST** sama dengan dijadwalkan + terbawa − terbayar | Check constraint `CK_FinReceivableInstallment_Balance` |
| Satu periode untuk satu penjamin internal **MUST** hanya punya satu pelunasan yang tidak dibatalkan | Unique index terfilter |
| Satu kartu piutang **MUST NOT** ditutup dua pelunasan sekaligus | Unique index terfilter pada `ReceivableId` |
| Saldo piutang **MUST NOT** menjadi negatif | Check constraint `CK_FinReceivable_Outstanding` yang sudah ada |
| Setiap perubahan saldo piutang **MUST** meninggalkan satu baris buku mutasi | Service, di dalam transaksi yang sama |

| Batas transaksi | Yang terjadi di dalamnya |
|---|---|
| Menyetujui perjanjian | Mengubah status induk, membangkitkan seluruh baris angsuran, dan menulis satu baris buku mutasi bila diperlukan |
| Memposting hasil potongan (jalurnya tertahan `S3`) | Memperbarui satu baris angsuran, memindahkan tunggakan ke baris berikutnya, mengurangi saldo piutang, dan menulis satu baris buku mutasi `POTONGAN-GAJI` |
| Menerbitkan pelunasan internal | Menutup seluruh kartu piutang pada daftar, menulis satu baris buku mutasi `PELUNASAN-INTERNAL` per kartu, memperbarui total induk, dan — sesudah `FIN-OQ-103` terjawab — menitipkan satu kejadian ke outbox. Seluruhnya terbit atau tidak sama sekali |

## O.11 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Mengapa ditolak |
|---|---|
| Kolom perjanjian angsuran langsung pada `FinReceivable` | Menghapus histori pengajuan yang ditolak, dan membuat satu kartu piutang tidak dapat berganti perjanjian (`FIN-DES-099`) |
| Kolom "bebas tanggungan" pada profil pegawai atau pada kartu piutang | `FIN-DEC-170` mewajibkannya dihitung. Kolom tersimpan membuka celah diisi tangan dan menjadi basi (`FIN-DES-101`) |
| Memakai `FinReceipt` dengan jenis sumber baru untuk pelunasan internal | `FinReceipt` berarti uang diterima, dan laporan penerimaan kas akan memuat uang yang tidak pernah masuk (`FIN-DES-102`) |
| Memakai penghapusan buku untuk menutup porsi benefit | Dilarang eksplisit `FIN-DEC-178`; merusak laporan penghapusan piutang |
| Tabel konfigurasi "penjamin benefit internal" | `FIN-OQ-102` belum menjawab master mana yang dipakai; memilih eksplisit juga meninggalkan jejak yang lebih jelas (`FIN-DES-104`) |
| Memakai `TrxEmployeeLoanInstallment` milik HR | Piutang layanan rumah sakit bukan pinjaman uang tunai, dan `FIN-DEC-166` menyatakan perjanjian dicatat di Finance |
| Entity "potongan gaji" di Finance | Potongan gaji dieksekusi HR. Finance hanya menyimpan hasilnya pada baris angsuran. Jalur penerimaannya `S3`, tertahan `FIN-OQ-091` |
| Tabel riwayat perubahan status perjanjian | `IdentityModel` beserta buku mutasi piutang sudah menyimpan jejak yang dibutuhkan; tabel ketiga akan menjadi salinan |
| Endpoint menutup porsi benefit satu per satu per kartu piutang | `FIN-DEC-178` menyatakan penutupan **berkala**. Menyediakan penutupan per kartu membuka jalan memutar yang membuat umur piutang tetap tidak terkendali |

---

## P. Amandemen 6 Oktober 2026 (Revisi 18) — Arsitektur Backend Integrasi Hulu-Hilir Piutang Manfaat Karyawan (`EPIC FIN-04` Slices `S1`, `S3`, `S4b`, `S5`, `S6`, dan Integrasi Registrasi/Billing/HR)

```yaml
blueprint_id: FIN-BP-001
revision: 18
blueprint_shape: SINGLE
pass_mode: Amendment pass (Integrasi Hulu-Hilir Lintas Domain)
status: draft
input_revision: 00-interview-decisions.md (FIN-DEC-183..FIN-DEC-202)
input_evidence: evidence/23-permintaan-konfirmasi-piutang-manfaat-karyawan.md (LENGKAP TERJAWAB)
slices: S1, S3, S4b, S5, S6 (melengkapi S2a, S2b, S4a, S7a, S8 dari Revisi 17)
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN
domain_architecture_readiness_reason: >
  Handoff arsitektur domain tidak dijalankan karena seluruh batas domain, entitas perantara,
  dan kontrak pertukaran data telah berhasil disepakati dan diputuskan secara presisi melalui
  konfirmasi resmi dengan pemilik domain Billing (BIL-CASH-001), HR (Benefit/Payroll), dan Registrasi.
```

### P.1 Scope dan Rujukan Keputusan

Amandemen ini melengkapi perancangan internal Finance (Revisi 17) dengan **arsitektur integrasi hulu-hilir** yang menghubungkan empat bounded context: **Registrasi (Patient Management)**, **Billing & Kasir**, **Finance Management (AR)**, dan **Human Resource (Benefit & Payroll)**.

Keputusan bisnis dan teknis yang mendasari:
1. **Domain Billing (`B1` s.d. `B6`)**: `FIN-DEC-183` (2 baris handoff), `FIN-DEC-184` (perluasan `BilArHandoff`), `FIN-DEC-185` (Billing hitung porsi tanggungan pegawai), `FIN-DEC-186` (ratifikasi `BE-FIN-FIX-002`), `FIN-DEC-187` (reversal handoff bila salah orang), `FIN-DEC-188` (pengakuan benefit via pelunasan internal).
2. **Domain HR (`H1` s.d. `H8`)**: `FIN-DEC-189` (pembacaan plafon benefit dari `TrxEmployeeBenefitEnrollment`/`Dependent`), `FIN-DEC-190` (jadwal cicilan masuk `TrxPayrollVariableInput`), `FIN-DEC-191` (hasil payroll otomatis idempoten ke Finance), `FIN-DEC-192` (batas potongan take-home pay minimum), `FIN-DEC-193` (kunci `TrxExitClearance.IsFinanceCleared`), `FIN-DEC-194` (notifikasi pemisahan pegawai `TrxEmployeeSeparation`), `FIN-DEC-195` (restitusi salah potong via adjustment payroll), `FIN-DEC-196` (kunci impor saldo lama memakai NIP).
3. **Domain Registrasi (`R1` s.d. `R6`)**: `FIN-DEC-197` (pakai `CompanyGuarantor` internal eksisting), `FIN-DEC-198` (snapshot hubungan keluarga di kunjungan), `FIN-DEC-199` (petugas wajib autocomplete ke data HR untuk ID stabil), `FIN-DEC-200` (koreksi via Billing / pembalik handoff), `FIN-DEC-201` (tanggungan anak via No RM dan aturan HR), `FIN-DEC-202` (`RemainingLimitAmount` bukan batas keras).

### P.2 Tabel Kepemilikan Data Antarmodul

Tabel ini menetapkan secara tegas pembagian tanggung jawab data antar-modul untuk mencegah duplikasi entitas pasien, pegawai, atau master bersama:

| Kelompok Data | Modul Pemilik | Status di Modul Ini | Dipakai Modul Finance? | Dibuat Ulang? | Keterangan & Batas Tanggung Jawab |
|---|---|:---:|:---:|:---:|---|
| **Master Pegawai** (`MstEmployee`, `MstWorkforceProfile`) | Human Resource | `Sudah ada` | **Ya** (hanya dibaca via Guid / NIP) | **TIDAK** | Finance mereferensikan `EmployeeId`/`WorkforceProfileId` sebagai foreign key/penanda identitas debitur. Finance tidak membuat tabel pegawai sendiri. |
| **Enrollment & Plafon Benefit** (`TrxEmployeeBenefitEnrollment`, `TrxEmployeeBenefitDependent`) | Human Resource | `Sudah ada` | **Tidak langsung** (dibaca Billing) | **TIDAK** | Otoritas perhitungan sisa plafon dan eligibilitas dipegang HR. Billing membacanya saat kalkulasi penjaminan; Finance hanya menyalin nominal hasil pembagian. |
| **Input Variabel Penggajian** (`TrxPayrollVariableInput`) | Human Resource | `Sudah ada` | **Ya** (ditulis Finance) | **TIDAK** | Finance menyisipkan baris jadwal potongan (`SourceType = 'FinanceReceivableInstallment'`). Eksekusi pemotongan gaji dipegang penuh oleh mesin Payroll HR. |
| **Pemisahan & Exit Clearance** (`TrxEmployeeSeparation`, `TrxExitClearance`) | Human Resource | `Sudah ada` | **Ya** (dibaca & divalidasi) | **TIDAK** | HR memvalidasi status `IsFinanceCleared` melalui endpoint clearance Finance. Finance tidak mengelola proses offboarding. |
| **Penjamin Perusahaan RS** (`MstCompanyGuarantor`) | Patient Registration / Master | `Sudah ada` | **Ya** (dibaca sebagai Penjamin) | **TIDAK** | RS didaftarkan sebagai salah satu instansi penjamin internal (`FIN-DEC-197`). Enum tipe pembayaran tetap baku (`CompanyGuarantor`). |
| **Kartu Pasien Penjamin** (`MstPatientCompanyGuarantor`) | Patient Registration | `Sudah ada` | **Ya** (dibaca sebagai Master Hubungan) | **TIDAK** | Menyimpan relasi keluarga (`SELF`, `SPOUSE`, `CHILD`, dll.) dan tautan ke pegawai HR (`FIN-DEC-198`). |
| **Encounter Penjamin Pasien** (`RegPatientEncounterGuarantor`) | Patient Registration | `Sudah ada` | **Ya** (dibaca via Billing) | **TIDAK** | Menyimpan snapshot relasi keluarga dan nomor kartu per kunjungan. |
| **Serah Terima AR Tagihan** (`BilArHandoff`) | Billing Management | `Diperbarui` | **Ya** (dikonsumsi Finance) | **TIDAK** | Billing menerbitkan 2 baris serah terima per tagihan: `EMPLOYEE_BENEFIT` (porsi pegawai) dan `PAYER` (porsi RS Benefit) (`FIN-DEC-183`). |
| **Pembalik Serah Terima** (`BilHandoffAdjustment`) | Billing Management | `Sudah ada` | **Ya** (dikonsumsi Finance) | **TIDAK** | Digunakan saat pembatalan/koreksi serah terima salah orang (`FIN-DEC-187`, `FIN-DEC-200`). |
| **Kartu Piutang & Mutasi** (`FinReceivable`, `FinReceivableMovement`) | Finance Management | `Sudah ada` | **Pemilik Utama** | **N/A** | Finance mencatat kartu piutang pegawai dan mutasi pengurangan saldo (`POTONGAN-GAJI`, `PELUNASAN-INTERNAL`). |
| **Perjanjian & Angsuran** (`FinReceivableInstallmentPlan`, `FinReceivableInstallment`) | Finance Management | `Baru` (Rev 17) | **Pemilik Utama** | **N/A** | Mengelola jadwal angsuran potong gaji berjenjang (maker-checker). |
| **Pelunasan Internal Benefit** (`FinBenefitSettlement`, `FinBenefitSettlementItem`) | Finance Management | `Baru` (Rev 17) | **Pemilik Utama** | **N/A** | Menutup piutang penjamin internal "RS Benefit" secara berkala. |

---

### P.3 Desain Arsitektur Slice S1: Intake Serah Terima Piutang Pegawai dari Billing

#### Alur Integrasi:
1. **Registrasi**: Petugas mendaftarkan pasien (pegawai atau tanggungan keluarga) dengan penjamin instansi RS internal (`MstCompanyGuarantor`). Hubungan keluarga (`BenefitRelationship`) tersimpan di kartu pasien dan disalin otomatis sebagai *snapshot* ke `RegPatientEncounterGuarantor`. Pemilihan pegawai dilakukan via autocomplete data HR untuk memperoleh `BenefitOwnerId` (Guid stabil).
2. **Billing**: Saat invoice difinalisasi, adapter cakupan penjamin (`RegistrationBillingCoverageAdapter`) membaca sisa plafon dari HR (`FIN-DEC-189`). Billing menghitung porsi tagihan:
   - Porsi dalam batas plafon diakui sebagai beban penjamin internal RS Benefit.
   - Porsi kelebihan di atas plafon dibebankan kepada pegawai (`FIN-DEC-185`).
3. **Penerbitan 2 Baris Serah Terima (`BilArHandoff`)**:
   - **Baris 1 (`DebtorType = "PAYER"`)**: `Amount = PorsiBenefit`, `DebtorReferenceId = CompanyGuarantorId` ("RS Benefit").
   - **Baris 2 (`DebtorType = "EMPLOYEE_BENEFIT"`)**: `Amount = PorsiPegawai`, `BenefitOwnerId = Guid Pegawai`, `BenefitRelationship = "SPOUSE"`/dst.
4. **Konsumsi di Finance**:
   - `FinanceReceivableIntakeService` mengonsumsi serah terima `BilArHandoff`.
   - Untuk baris `EMPLOYEE_BENEFIT`: menerbitkan `FinReceivable` dengan `DebtorType = "EMPLOYEE_BENEFIT"`, menyalin `BenefitOwnerId` dan `BenefitRelationship`, serta mengisi `OutstandingAmount = Amount`.
   - Constraint database `CK_FinReceivable_EmployeeBenefit_BenefitOwnerId` terpenuhi sempurna karena `BenefitOwnerId` wajib terisi dan valid.

---

### P.4 Desain Arsitektur Slice S3: Sinkronisasi Jadwal Cicilan & Hasil Payroll (Finance ↔ HR)

#### Alur Outbound (Finance → HR):
1. Staf Finance membuat pengajuan perjanjian angsuran (`FE-FIN-038` / `POST /receivables/{id}/installment-plans`).
2. Pejabat berwenang menyetujui perjanjian (`POST /receivable-installment-plans/{planId}/approve`).
3. `FinanceReceivableInstallmentPlanService` menerbitkan baris angsuran (`FinReceivableInstallment`) dan secara otomatis menyisipkan jadwal pemotongan ke HR Payroll:
   - Membuat baris di `TrxPayrollVariableInput`:
     - `WorkforceProfileId = Plan.WorkforceProfileId`
     - `PayrollPeriodId = TargetPeriodId`
     - `ComponentId = DeductionComponentId` (Komponen Potongan Piutang RS)
     - `Amount = Installment.ScheduledAmount + Installment.CarriedOverAmount`
     - `SourceType = "FinanceReceivableInstallment"`
     - `SourceId = Installment.Id`
     - `Notes = "Cicilan Piutang RS No: {ReceivableNumber}"`

#### Alur Inbound (HR → Finance — Hasil Potongan Otomatis):
1. Tim HR/Payroll menjalankan siklus penggajian (*Payroll Run*).
2. Bila take-home pay pegawai tidak mencukupi angsuran tertunggak, HR menerapkan batas take-home pay minimum dan memotong sebagian (`FIN-DEC-192`).
3. Begitu status *Payroll Run* disahkan (`Finalized`/`Paid`), modul HR mengirimkan hasil pemotongan ke Finance melalui endpoint:
   `POST /api/v1/finance/receivables/installments/payroll-results`
4. **Idempotensi & Transaksi di Finance (`FinanceReceivablePayrollSyncService`)**:
   - Memeriksa apakah `PayrollExecutionId` dan `InstallmentId` sudah pernah diproses. Jika duplikat, kembalikan `200 OK` (idempoten, `FIN-VAL-240`).
   - Jika status `BERHASIL`:
     - `FinReceivableInstallment.PaidAmount = DeductedAmount`, `Status = "LUNAS"`.
     - Mengurangi `FinReceivable.OutstandingAmount`.
     - Menulis 1 baris mutasi `FinReceivableMovement` bertipe `POTONGAN-GAJI`.
   - Jika status `SEBAGIAN`:
     - `FinReceivableInstallment.PaidAmount = DeductedAmount`, `Status = "SEBAGIAN"`.
     - Sisa yang belum terpotong otomatis dimasukkan ke `CarriedOverAmount` pada angsuran periode berikutnya (`FIN-DEC-168`, `FIN-DEC-179`).
     - Mengurangi saldo piutang sebesar nominal yang riil terpotong.
     - Menulis 1 baris mutasi `POTONGAN-GAJI`.
   - Jika status `GAGAL`:
     - `FinReceivableInstallment.Status = "TERTUNGGAK"`.
     - Seluruh nominal dialihkan ke `CarriedOverAmount` pada angsuran periode berikutnya tanpa membatalkan perjanjian.

---

### P.5 Desain Arsitektur Slice S4b: Penegakan Gerbang Exit Clearance HR & Notifikasi Pemisahan

1. **Notifikasi Pemisahan Pegawai (HR → Finance)**:
   - Saat inisiasi pemisahan kerja (`TrxEmployeeSeparation`), HR mengirimkan notifikasi event ke Finance (`POST /api/v1/finance/receivables/separation-notice`).
   - Finance menandai kartu piutang pegawai bersangkutan sebagai `SEPARATION_PENDING` agar staf AR dapat mempersiapkan perhitungan kewajiban terhadap hak akhir / uang pesangon (`FIN-DEC-169`, `FIN-DEC-194`).
2. **Validasi Bebas Tanggungan (HR Exit Clearance)**:
   - Pada tahapan *offboarding*, formulir `TrxExitClearance` memanggil API Finance:
     `GET /api/v1/finance/receivables/clearance/{benefitOwnerId}`
   - Service `FinanceReceivableClearanceService` menghitung total piutang aktif:
     - Jika `OutstandingAmount == 0`: respons `IsCleared = true`. HR mencatat `TrxExitClearance.IsFinanceCleared = true`.
     - Jika `OutstandingAmount > 0`: respons `IsCleared = false` beserta daftar kartu piutang dan sisa kewajiban. Form exit clearance di HR terkunci dan tidak dapat ditutup (`FIN-DEC-170`, `FIN-DEC-193`).
   - Override darurat (misal pegawai meninggal) diizinkan di HR dengan otorisasi Direksi/HR, dan diselaraskan dengan prosedur penghapusan buku (`Write-Off`) di Finance (`FIN-DEC-176`).

---

### P.6 Desain Arsitektur Slice S5: Alur Koreksi Pemilik Manfaat Salah Orang

Mengikuti keputusan `FIN-DEC-187`, `FIN-DEC-195`, dan `FIN-DEC-200`:
1. **Koreksi Sebelum Tagihan Final**: Dilakukan langsung oleh kasir/registrasi di Billing via fitur eksisting "Ganti Penanggung" pada encounter.
2. **Koreksi Setelah Tagihan Final**:
   - Registrasi/Kasir menerbitkan Berita Acara Koreksi Pemilik Manfaat.
   - Billing membatalkan serah terima lama via serah terima pembalik `BilHandoffAdjustment` bertipe `REVERSAL`, lalu menerbitkan `BilArHandoff` baru yang merujuk pegawai yang benar (`BenefitOwnerId` baru).
   - Finance mengonsumsi serah terima pembalik: membatalkan kartu piutang atas pegawai yang salah (`Status = CANCELLED`, menulis mutasi pembatalan). Finance menerbitkan kartu piutang baru atas pegawai yang benar.
   - **Penyelesaian Potongan Gaji yang Terlanjur Terjadi**: Jika gaji pegawai yang salah sempat terpotong, Finance mengirim notifikasi pembalikan ke HR. HR mengembalikan dana tersebut kepada pegawai melalui penambahan gaji net (*payroll adjustment reimbursement*) pada slip gaji periode berikutnya (`FIN-DEC-195`). Finance **tidak** mengeluarkan kas manual.

---

### P.7 Desain Arsitektur Slice S6: Mesin Batch Migrasi Saldo Lama Berbasis Kunci NIP

1. **Format Spreadsheet & CSV Migrasi**:
   - Kolom wajib: `NomorKartuLama`, `NIP` (`EmployeeNumber`), `TanggalTransaksi`, `NomorInvoiceLama`, `NomorKunjungan`, `OriginalAmount`, `OutstandingAmount`, `HubunganKeluarga` (`SELF`/`SPOUSE`/`CHILD`), `Catatan`.
2. **Validasi Keras (`FIN-VAL-246`)**:
   - Petugas mengunggah berkas ke endpoint `POST /api/v1/finance/receivables/migration-batches/employee`.
   - Sistem mencocokkan `NIP` ke tabel `MstEmployee`. Jika NIP tidak ditemukan atau tidak aktif, baris migrasi ditolak dan dilaporkan spesifik per nomor baris.
   - Sistem memetakan `NIP` ke `BenefitOwnerId` (Guid `EmployeeId`).
   - Total nominal batch divalidasi terhadap total saldo awal akun kontrol AR Karyawan sebelum disahkan (`FIN-DEC-129`, `FIN-DEC-174`).

---

### P.8 Class Diagram Mermaid Antar Bounded Context

```mermaid
classDiagram
    %% BOUNDED CONTEXT REGISTRASI
    class MstCompanyGuarantor {
        +Guid Id
        +string CompanyCode
        +string CompanyName
        +bool IsInternalHospitalGuarantor
    }
    class MstPatientCompanyGuarantor {
        +Guid Id
        +Guid PatientId
        +Guid CompanyGuarantorId
        +Guid? EmployeeId
        +string EmployeeNumber
        +string BenefitRelationship
        +bool IsActive
    }
    class RegPatientEncounterGuarantor {
        +Guid Id
        +Guid EncounterId
        +Guid CompanyGuarantorId
        +Guid? BenefitOwnerId
        +string BenefitRelationshipSnapshot
    }

    %% BOUNDED CONTEXT BILLING
    class BilInvoice {
        +Guid Id
        +string InvoiceNumber
        +decimal TotalAmount
        +decimal PayerCoverageAmount
        +decimal PatientOutofPocketAmount
    }
    class BilArHandoff {
        +Guid Id
        +Guid InvoiceId
        +string DebtorType
        +Guid? DebtorReferenceId
        +decimal Amount
        +Guid? BenefitOwnerId
        +string BenefitRelationship
        +string HandoffStatus
    }
    class BilHandoffAdjustment {
        +Guid Id
        +Guid SourceHandoffId
        +string AdjustmentType
        +decimal AdjustedAmount
        +string Reason
    }

    %% BOUNDED CONTEXT FINANCE MANAGEMENT
    class FinReceivable {
        +Guid Id
        +string ReceivableNumber
        +string DebtorType
        +Guid? DebtorReferenceId
        +Guid? BenefitOwnerId
        +string BenefitRelationship
        +decimal OriginalAmount
        +decimal OutstandingAmount
        +string Status
    }
    class FinReceivableInstallmentPlan {
        +Guid Id
        +string PlanNumber
        +Guid ReceivableId
        +Guid BenefitOwnerId
        +decimal AgreedAmount
        +int TotalInstallments
        +string Status
    }
    class FinReceivableInstallment {
        +Guid Id
        +Guid InstallmentPlanId
        +int InstallmentOrder
        +Guid TargetPayrollPeriodId
        +decimal ScheduledAmount
        +decimal CarriedOverAmount
        +decimal PaidAmount
        +string Status
    }
    class FinReceivableMovement {
        +Guid Id
        +Guid ReceivableId
        +string MovementType
        +decimal Amount
        +string SourceReference
    }
    class FinBenefitSettlement {
        +Guid Id
        +string SettlementNumber
        +Guid TargetPayrollPeriodId
        +Guid InternalPayerId
        +decimal TotalSettledAmount
        +string Status
    }

    %% BOUNDED CONTEXT HUMAN RESOURCE
    class MstEmployee {
        +Guid Id
        +string EmployeeNumber
        +string FullName
        +bool IsActive
    }
    class TrxEmployeeBenefitEnrollment {
        +Guid Id
        +Guid EmployeeId
        +Guid BenefitPlanId
        +decimal CoverageLimitAmount
        +decimal UsedAmount
        +decimal RemainingAmount
        +bool IsActive
    }
    class TrxPayrollVariableInput {
        +Guid Id
        +Guid WorkforceProfileId
        +Guid PayrollPeriodId
        +Guid ComponentId
        +decimal Amount
        +string SourceType
        +Guid SourceId
    }
    class TrxExitClearance {
        +Guid Id
        +Guid EmployeeId
        +bool IsFinanceCleared
        +DateTime? FinanceClearedAt
    }

    %% RELASI LINTAS KONTEKS
    MstPatientCompanyGuarantor --> MstCompanyGuarantor : Penjamin Perusahaan RS
    MstPatientCompanyGuarantor --> MstEmployee : Lookup Pegawai HR (R3)
    RegPatientEncounterGuarantor --> MstPatientCompanyGuarantor : Snapshot Hubungan (R2)
    BilArHandoff --> RegPatientEncounterGuarantor : Membaca Snapshot Pasien
    BilArHandoff --> BilInvoice : Handoff Finalisasi Invoice
    FinReceivable --> BilArHandoff : Konsumsi 2 Baris Handoff (B1)
    FinReceivableInstallmentPlan --> FinReceivable : Perjanjian Cicilan
    FinReceivableInstallment --> FinReceivableInstallmentPlan : Jadwal Angsuran
    TrxPayrollVariableInput --> FinReceivableInstallment : Jadwal Potong Gaji (H2)
    FinReceivableMovement --> TrxPayrollVariableInput : Hasil Potongan Payroll (H3)
    TrxExitClearance --> FinReceivable : Cek Saldo Piutang (H5)
    BilHandoffAdjustment --> BilArHandoff : Reversal Salah Orang (B5)
```

---

### P.9 Penjelasan Setiap Class

| Nama Class | Status | Lokasi File | Fungsi Utama & Keterangan |
|---|:---:|---|---|
| `BilArHandoff` | `Diperbarui` | `Areas/HealthServices/BillingManagement/Billing/Models/BilArHandoff.cs` | Menampung 2 kolom baru: `Guid? BenefitOwnerId` dan `string? BenefitRelationship` (nullable), serta enum baru `BillingArDebtorTypes.EMPLOYEE_BENEFIT` (`FIN-DEC-184`). |
| `BillingArDebtorTypes` | `Diperbarui` | `Areas/HealthServices/BillingManagement/Billing/Models/BilArHandoff.cs` | Menambahkan konstanta `public const string EMPLOYEE_BENEFIT = "EMPLOYEE_BENEFIT";`. |
| `BillingArApHandoffService` | `Diperbarui` | `Areas/HealthServices/BillingManagement/Billing/Services/BillingArApHandoffService.cs` | Menerbitkan 2 baris serah terima untuk tagihan manfaat karyawan (`PAYER` dan `EMPLOYEE_BENEFIT`) saat finalisasi invoice (`FIN-DEC-183`). |
| `FinanceReceivableIntakeService` | `Diperbarui` | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableIntakeService.cs` | Mengonsumsi serah terima `BilArHandoff` tipe `EMPLOYEE_BENEFIT`, memvalidasi constraint, dan membuat kartu `FinReceivable`. |
| `FinanceReceivablePayrollSyncService` | `Baru` | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivablePayrollSyncService.cs` | Menerbitkan input variabel ke HR saat cicilan disetujui, dan memproses webhook/kiriman balik hasil payroll HR secara idempoten. |
| `FinanceReceivableClearanceService` | `Baru` (Rev 17) | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableClearanceService.cs` | Menghitung status bebas tanggungan per pegawai untuk dikonsumsi form `TrxExitClearance` HR. |
| `FinanceReceivableMigrationService` | `Diperbarui` | `Areas/Corporate/FinanceManagement/Receivable/Services/FinanceReceivableMigrationService.cs` | Memproses unggahan migrasi batch saldo lama piutang karyawan dengan validasi kunci NIP ke `MstEmployee`. |
| `FinanceReceivablesPayrollController` | `Baru` | `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivablesPayrollController.cs` | Endpoint penerima kiriman hasil payroll HR dan notifikasi pemisahan pegawai. |
| `FinanceReceivableMigrationController` | `Diperbarui` | `Areas/Corporate/FinanceManagement/Receivable/Controllers/FinanceReceivableMigrationController.cs` | Endpoint unggah berkas batch impor piutang karyawan. |
| `PayrollResultSyncDto` | `Baru` | `Areas/Corporate/FinanceManagement/Receivable/DTOs/FinanceReceivablePayrollDtos.cs` | DTO transfer hasil payroll: `InstallmentId`, `PayrollPeriodId`, `Status`, `DeductedAmount`, `ExecutionTimestamp`. |
| `EmployeeSeparationNoticeDto` | `Baru` | `Areas/Corporate/FinanceManagement/Receivable/DTOs/FinanceReceivablePayrollDtos.cs` | DTO transfer notifikasi pemisahan kerja dari HR ke Finance. |

---

### P.10 Arsitektur Folder Pohon File

```text
Areas/Corporate/FinanceManagement/Receivable/
├── Models/
│   ├── FinReceivable.cs                                   # Sudah ada (memiliki BenefitOwnerId & Relationship)
│   ├── FinReceivableMovement.cs                            # Diperbarui di Rev 17 (POTONGAN-GAJI, PELUNASAN-INTERNAL)
│   ├── FinReceivableInstallmentPlan.cs                     # Baru (Rev 17)
│   ├── FinReceivableInstallment.cs                         # Baru (Rev 17)
│   ├── FinBenefitSettlement.cs                             # Baru (Rev 17)
│   └── FinBenefitSettlementItem.cs                         # Baru (Rev 17)
├── DTOs/
│   ├── FinanceReceivableInstallmentPlanDtos.cs             # Baru (Rev 17)
│   ├── FinanceBenefitSettlementDtos.cs                     # Baru (Rev 17)
│   ├── FinanceReceivableClearanceDtos.cs                   # Baru (Rev 17)
│   ├── FinanceReceivablePayrollDtos.cs                     # Baru (Rev 18 — Hasil Payroll & Notifikasi HR)
│   └── FinanceReceivableMigrationDtos.cs                   # Diperbarui (Rev 18 — Templat Kunci NIP)
├── Services/
│   ├── FinanceReceivableInstallmentPlanService.cs          # Baru (Rev 17)
│   ├── FinanceBenefitSettlementService.cs                  # Baru (Rev 17)
│   ├── FinanceReceivableClearanceService.cs                # Baru (Rev 17)
│   ├── FinanceReceivableIntakeService.cs                   # Diperbarui (Rev 18 — Konsumsi 2 baris handoff)
│   ├── FinanceReceivablePayrollSyncService.cs              # Baru (Rev 18 — Sinkronisasi dua arah HR Payroll)
│   └── FinanceReceivableMigrationService.cs                # Diperbarui (Rev 18 — Validasi NIP)
└── Controllers/
    ├── FinanceReceivablesController.cs                     # Diperbarui (Rev 17 — Endpoint bebas tanggungan)
    ├── FinanceReceivableInstallmentPlansController.cs      # Baru (Rev 17)
    ├── FinanceBenefitSettlementsController.cs              # Baru (Rev 17)
    ├── FinanceReceivablesPayrollController.cs              # Baru (Rev 18 — Penerima Webhook HR Payroll)
    └── FinanceReceivableMigrationController.cs             # Diperbarui (Rev 18 — Impor Batch NIP)

Areas/HealthServices/BillingManagement/Billing/
├── Models/
│   └── BilArHandoff.cs                                     # Diperbarui (Rev 18 — BenefitOwnerId, Relationship, EMPLOYEE_BENEFIT)
├── DTOs/
│   └── BillingHandoffDtos.cs                               # Diperbarui (Rev 18 — Expose Benefit fields)
└── Services/
    └── BillingArApHandoffService.cs                        # Diperbarui (Rev 18 — Split handoff 2 baris)
```

---

### P.11 Status Model dan Rencana Migration

| Tabel | Modul | Schema | Status | Perubahan Kolom | Dampak Migration |
|---|---|---|:---:|---|---|
| `BilArHandoff` | Billing | `public` | `Diperbarui` | `BenefitOwnerId` (Guid, Nullable), `BenefitRelationship` (VARCHAR(50), Nullable), perluasan batasan `CK_BilArHandoff_DebtorType` | **Migration Billing**: `AddEmployeeBenefitColumnsToBilArHandoff`. Tanpa downtime, nol backfill data lama (`FIN-DEC-184`, `FIN-DEC-186`). |
| `FinReceivable` | Finance | `public` | `Sudah ada` | **Nol perubahan kolom**. Kolom `BenefitOwnerId` dan `BenefitRelationship` serta constraint `CK_FinReceivable_EmployeeBenefit_BenefitOwnerId` sudah ada di database sejak awal. | **Nol migration** di Finance untuk tabel ini. |
| `FinReceivableInstallmentPlan` | Finance | `public` | `Baru` | Seluruh kolom (Rev 17) | Termasuk dalam migration Finance `AddFinanceReceivableInstallmentAndBenefitSettlement`. |
| `FinReceivableInstallment` | Finance | `public` | `Baru` | Seluruh kolom (Rev 17) | Termasuk dalam migration Finance `AddFinanceReceivableInstallmentAndBenefitSettlement`. |
| `FinBenefitSettlement` | Finance | `public` | `Baru` | Seluruh kolom (Rev 17) | Termasuk dalam migration Finance `AddFinanceReceivableInstallmentAndBenefitSettlement`. |
| `FinBenefitSettlementItem` | Finance | `public` | `Baru` | Seluruh kolom (Rev 17) | Termasuk dalam migration Finance `AddFinanceReceivableInstallmentAndBenefitSettlement`. |

---

### P.12 Invariant dan Batas Transaksi

| Invariant / Batasan Sistem | Mekanisme Penegakan |
|---|---|
| Serah terima `EMPLOYEE_BENEFIT` **WAJIB** membawa `BenefitOwnerId` yang sah | Divalidasi oleh `BillingArApHandoffService` saat handoff, dan ditegakkan keras oleh basis data Finance lewat `CK_FinReceivable_EmployeeBenefit_BenefitOwnerId`. |
| Kiriman hasil pemotongan payroll HR **MUST** aman dari duplikasi (*idempotent*) | `FinanceReceivablePayrollSyncService` mencatat dan memeriksa riwayat `(InstallmentId, PayrollPeriodId)`. Pengiriman ulang dengan identitas yang sama tidak akan mengurangi saldo piutang dua kali (`FIN-VAL-240`). |
| Pemotongan gaji yang melebihi batas take-home pay dipotong sebagian tanpa membatalkan perjanjian | HR memotong sebagian sesuai aturan payroll dan mengirim status `SEBAGIAN`; Finance memindahkan sisa tunggakan ke angsuran periode berikutnya (`FIN-DEC-192`). |
| Exit clearance pegawai berpiutang aktif **MUST NOT** dapat ditutup | Validasi API `GET /receivables/clearance/{benefitOwnerId}` mengembalikan `IsCleared = false`, mengunci tombol simpan clearance di HR (`FIN-DEC-193`). |
| Pembatalan / koreksi salah orang **MUST** melalui pasangan pembalik dan serah terima baru | Billing menerbitkan `BilHandoffAdjustment` pembalik; Finance membatalkan piutang lama dan menerbitkan piutang baru; tidak ada edit manual debitur di Finance (`FIN-DEC-173`, `FIN-DEC-187`). |

---

### P.13 Yang Sengaja Tidak Dibuat

1. **Enum Payment Type Baru "Pegawai RS" di Registrasi**: Ditolak (`FIN-DEC-197`). Sistem tetap memakai enum baku `CompanyGuarantor` dengan mendaftarkan RS sebagai instansi penjamin internal, menghindari perombakan masif pada alur registrasi IGD, rawat inap, rawat jalan, dan kiosk.
2. **Kalkulasi Plafon Benefit di Modul Finance**: Ditolak (`FIN-DEC-164`, `FIN-DEC-185`). Finance tidak membaca aturan grade atau riwayat klaim kacamata; Finance menerima nominal hasil perhitungan bersih dari Billing.
3. **Penyimpanan Gaji Bruto Pegawai di Finance**: Ditolak. Finance hanya menerima angka cicilan dan hasil potongan, tidak menyimpan struktur gaji atau potongan pajak PPh 21 pegawai.
4. **Pengeluaran Kas Manual Finance untuk Restitusi Potongan Salah Orang**: Ditolak (`FIN-DEC-195`). Pengembalian dana dilakukan oleh HR via penyesuaian payroll slip gaji periode berikutnya agar rekonsiliasi beban gaji dan pajak pegawai tetap akurat.

---

## Q. Settlement AR V2 (Pembayaran & Pelunasan)

Didokumentasikan 2026-10-11 lewat `ISSUE-FIN-002`/`PLAN-REPAIR-FIN-002`, menyusul `FIN-DEC-203`
yang menetapkan layar ini sebagai desain resmi (menggantikan rencana reuse `/finance/receipts`
pada `FIN-DEC-107`). Service, endpoint, dan source-nya sudah berjalan sebelum dokumen ini
ditulis — bagian ini hanya menyusulkan dokumentasinya agar tidak lagi "di luar radar" blueprint.

### Q.1 Lingkup dan tujuan

Laporan dan monitoring **read-only** piutang per debitur (Perusahaan/Asuransi, Pasien Umum,
Karyawan), menampilkan Total Piutang, Beginning Balance, dan Ending Balance per piutang beserta
ringkasan global, dengan pagination 10 baris dan ekspor Excel/PDF atas seluruh hasil filter.
Service **tidak mengubah** status transaksi, tidak membuat mutasi, dan tidak menimbulkan side
effect — satu-satunya sumber kebenaran saldo tetap `FinReceivable` (agregat) dan
`FinReceivableMovement` (riwayat), sesuai batasan eksplisit pemilik.

### Q.2 Service dan entitas

`FinanceSettlementService`
(`Areas/Corporate/FinanceManagement/Receivable/Services/FinanceSettlementService.cs`) — service
tunggal untuk seluruh kebutuhan layar ini:

- `GetSettlementPagedAsync` — daftar terpaginasi + ringkasan, memanggil `BuildFilteredQueryable`,
  `ApplySorting`, lalu menghitung Beginning/Ending Balance per baris dengan `CalculateBalances`.
- `GetSettlementSummaryAsync`/`GetSettlementSummaryInternalAsync` — ringkasan global atas seluruh
  hasil filter (bukan hanya halaman aktif), menghitung ulang balance historis bila periode diisi.
- `GetSettlementDetailAsync`, `ExportExcelAsync`, `ExportPdfAsync` — detail satu piutang dan
  ekspor seluruh hasil filter.

Entitas yang digabung (`LEFT JOIN`, bukan navigasi FK untuk `InvoiceId` — lintas bounded
context): `FinReceivable` (agregat), `BilInvoice`, `RegPatientEncounter`, `MstPatient`,
`MstEmployee`, `MstCompanyGuarantor`, `MstInsuranceProvider`, dan membership aktif
`FinReceivableInvoiceBatchItem` (disaring `!IsDelete && IsActiveMembership && Batch.Status !=
Cancelled` — perbaikan `FIX-FIN-002-02` menambahkan syarat `!IsDelete` yang semula hilang,
mencegah duplikasi baris saat satu piutang pernah punya lebih dari satu baris membership).

Proyeksi `SettlementQueryRow` membawa `comp`/`ins` sebagai anggota record tersendiri (bukan
hanya `debtorResolvedName` yang sudah dihitung) — perbaikan `FIX-FIN-002-01` setelah ditemukan
`InvalidOperationException` EF Core saat `ApplySorting`/filter `Search` merujuk ulang hasil
proyeksi pada operator yang dipasang setelah `Select`.

### Q.3 Beginning Balance, Ending Balance, dan "Posisi Terkini"

`CalculateBalances` (statis, dipanggil pada data yang sudah dimaterialisasi, bukan di dalam
`IQueryable`):

- Tanpa `StartDate`/`EndDate`: Beginning = `OriginalAmount`, Ending = `OutstandingAmount`
  (posisi berjalan). Label periode: *"Semua Periode (Posisi Terkini)"*.
- `StartDate` diisi: Beginning = saldo (`BalanceAfter`) mutasi terakhir sebelum `StartDate`; bila
  tidak ada mutasi sebelum itu, `0` jika piutang baru terbentuk setelah `StartDate`, atau
  `OriginalAmount` jika piutang sudah ada sebelum `StartDate` tanpa mutasi tercatat.
- `EndDate` diisi: Ending = saldo mutasi terakhir s/d `EndDate` (inklusif).

### Q.4 Endpoint

Lihat `contracts/api-contract.md` bagian baru untuk kontrak lengkap. Lima endpoint di bawah
`api/v1/corporate/finance-management/receivables/settlement*`, hak akses `FinanceReceivable :
Read` di seluruhnya (baca-saja, tanpa aksi tulis).

### Q.5 Yang sengaja tidak dibuat

Perubahan saldo manual, endpoint tulis (POST/PUT/PATCH/DELETE), dan migration skema baru — layar
ini murni laporan; perbaikan/penyesuaian saldo tetap lewat proses resmi V2 (reversal, adjustment,
write-off) di modul Receivable yang sudah ada, bukan lewat Settlement AR.



---

## R. Amandemen 13 Oktober 2026 (Revisi 19) — Arsitektur Backend Plafon Benefit per Orang, Verifikasi Tanggungan, dan Pilihan Pegawai (`EPIC FIN-04`)

```yaml
last_changed_in: Revisi 19 (13 Oktober 2026)
status: draft
input_revision: 18
input_hash: 0e4abbee89f282ab   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 19
input_decisions: FIN-DEC-183..205; FIN-DEC-206..210 (baru)
input_contracts: FIN-INTEGRATION-1.9; FIN-API-1.10; FIN-STATE-1.9; FIN-VAL-1.12; FIN-PERM-1.11 (seluruhnya draft)
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN (alasan pada FIN-INTEGRATION-1.9)
```

### R.1 Scope dan rujukan keputusan

Revisi ini menutup tiga ruang kosong yang ditemukan audit 13 Oktober 2026: HR belum punya layanan plafon,
Registrasi belum menautkan pasien ke pegawai, dan Billing belum membagi dua porsi. **Finance tidak berubah**
selain satu kolom (`BenefitRelationship` diperlebar).

| Keputusan | Pengaruh pada arsitektur |
|---|---|
| `FIN-DEC-204` | Kartu internal hanya terbit bila anggota keluarga aktif **dan** tanggungan terverifikasi |
| `FIN-DEC-205` | Billing mengurangi plafon di HR dalam transaksi finalisasi, idempoten per serah terima `PAYER` |
| `FIN-DEC-206` | Slice HR (Benefit, Payroll, Offboarding) dibuka; wewenang tulis tetap eksplisit per task |
| `FIN-DEC-207` | Saldo per orang; `CoverageType` menentukan hubungan yang boleh |
| `FIN-DEC-208` | Pegawai memilih bayar lunas di kasir atau menjadikan utang atas bagian di luar kelebihan plafon |
| `FIN-DEC-209` | Pegawai tanpa enrollment aktif ditolak penjamin internal |
| `FIN-DEC-210` | Baris serah terima bernilai nol tidak diterbitkan (satu sampai tiga baris) |

### R.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai amandemen ini | Dibuat ulang |
|---|---|:---:|---|
| Pegawai (`MstEmployee`) dan anggota keluarga (`WfpFamilyMember`) | HR | Ya | Tidak |
| Master jenis dan plan benefit | HR | Ya | Tidak |
| Enrollment dan tanggungan benefit beserta saldo | HR | Ya | Tidak (hanya constraint) |
| **Buku mutasi plafon** | **HR** | Ya | **Ya, baru** (`HrdBenefitBalanceMovement`) |
| Kartu pasien–penjamin (`MstPatientCompanyGuarantor`) | Patient Management | Ya | Tidak (tiga kolom ditambah) |
| Snapshot penjamin kunjungan | Registration | Ya | Tidak (tiga kolom ditambah) |
| Aturan cakupan penjamin dan hasil kalkulasi (`PrimaryAmount`) | Billing | Ya | Tidak |
| Serah terima piutang (`BilArHandoff`) | Billing | Ya | Tidak (satu kolom ditambah) |
| Piutang pegawai dan piutang RS Benefit (`FinReceivable`) | Finance | Ya | Tidak (satu kolom diperlebar) |
| Saldo plafon **di Billing atau Registrasi** | — | Tidak | **Tidak dibuat** (`FIN-DEC-202`) |

### R.3 Bounded context, invariant, dan batas transaksi

| Konteks | Aggregate root | Invariant | Batas transaksi |
|---|---|---|---|
| HR / Benefit | Enrollment (memegang tanggungan) | `RemainingAmount ≥ 0`; `Used + Remaining = Limit`; satu enrollment layanan RS aktif per pegawai per periode | Satu `SaveChanges` per tindakan lifecycle |
| HR / Buku mutasi | Mutasi plafon | Hanya menambah; `(SourceHandoffKey, MovementType)` unik; satu `USE` dikembalikan sekali | **Ikut transaksi Billing** pada `pakai` dan `kembalikan` |
| Registrasi | Kartu penjamin | Tautan pegawai/keluarga konsisten dengan hubungan; hubungan ditentukan sistem | Satu `SaveChanges` per simpan kartu |
| Billing | Finalisasi invoice | Σ baris serah terima = `C + D`; tidak ada baris bernilai nol; plafon berkurang tepat `P` | `BillingFinalizationService` memegang transaksi dan `SaveChanges` |

### R.4 Alur teknis

1. **Kartu.** Controller kartu → `RegistrationEmployeeBenefitLookupService` → `EmployeeBenefitEligibilityService` (`PeriksaKelayakan`). Bila `OK`, kartu menyimpan `EmployeeId`, `FamilyMemberId`, dan hubungan hasil pemeriksaan.
2. **Kunjungan.** `EncounterPaymentSourceService` menyalin tiga kolom kartu ke snapshot kunjungan.
3. **Pratinjau finalisasi.** Controller → `BillingEmployeeBenefitSplitService.PreviewAsync` → `EmployeeBenefitBalanceService.BacaPlafon`. Tidak mengubah data.
4. **Finalisasi.** `BillingFinalizationService` membuka transaksi → `BillingEmployeeBenefitSplitService` menghitung `P`, `E`, `D` → `BillingArApHandoffService.StageHandoffsForFinalizationAsync` menambahkan baris → `EmployeeBenefitBalanceService.PakaiPlafon` (pembaruan bersyarat atomik + satu mutasi `USE`) → `SaveChanges`.
5. **Koreksi.** `EmployeeBenefitBalanceService.KembalikanPlafon` untuk kunci lama; serah terima pengganti memakai kunci baru (`BE-FIN-109`).

### R.5 Class diagram

**Konteks HR — enrollment, tanggungan, dan buku mutasi.**

```mermaid
classDiagram
    class MstBenefitPlan {
        +CoverageType
        +CoverageLimitAmount
        +MaximumDependents
    }
    class TrxEmployeeBenefitEnrollment {
        +EnrollmentStatus
        +CoverageLimitAmount
        +UsedAmount
        +RemainingAmount
    }
    class TrxEmployeeBenefitDependent {
        +DependentStatus
        +IsEligible
        +IsCovered
        +RemainingAmount
    }
    class WfpFamilyMember {
        +Relationship
        +IsActive
    }
    class HrdBenefitBalanceMovement {
        +MovementType
        +SourceHandoffKey
        +Amount
        +BalanceBefore
        +BalanceAfter
    }
    class EmployeeBenefitBalanceService {
        +BacaPlafon()
        +PakaiPlafon()
        +KembalikanPlafon()
    }
    class EmployeeBenefitEligibilityService {
        +CariPegawai()
        +DaftarKeluarga()
        +PeriksaKelayakan()
    }
    MstBenefitPlan "1" --> "*" TrxEmployeeBenefitEnrollment
    TrxEmployeeBenefitEnrollment "1" --> "*" TrxEmployeeBenefitDependent
    WfpFamilyMember "1" --> "*" TrxEmployeeBenefitDependent
    TrxEmployeeBenefitEnrollment "1" --> "*" HrdBenefitBalanceMovement
    TrxEmployeeBenefitDependent "1" --> "*" HrdBenefitBalanceMovement
    EmployeeBenefitBalanceService ..> HrdBenefitBalanceMovement
    EmployeeBenefitEligibilityService ..> TrxEmployeeBenefitDependent
```

**Konteks Registrasi dan Billing — tautan kartu, pembagian porsi, dan serah terima.**

```mermaid
classDiagram
    class MstPatientCompanyGuarantor {
        +EmployeeId
        +FamilyMemberId
        +BenefitRelationship
    }
    class RegPatientEncounterGuarantor {
        +EmployeeIdSnapshot
        +FamilyMemberIdSnapshot
        +BenefitRelationshipSnapshot
    }
    class BilArHandoff {
        +DebtorType
        +Amount
        +BenefitOwnerId
        +BenefitRelationship
        +DeferredPatientAmount
    }
    class BillingEmployeeBenefitSplitService {
        +PreviewAsync()
        +ComputeAsync()
    }
    class BillingFinalizationService
    class BillingArApHandoffService
    class FinReceivable {
        +BenefitOwnerId
        +BenefitRelationship
    }
    MstPatientCompanyGuarantor ..> RegPatientEncounterGuarantor : disalin saat registrasi
    BillingFinalizationService ..> BillingEmployeeBenefitSplitService
    BillingFinalizationService ..> BillingArApHandoffService
    BillingArApHandoffService ..> BilArHandoff
    BilArHandoff ..> FinReceivable : diproses intake Finance
```

### R.6 Penjelasan setiap class

**Model**

| Class | Status | Lokasi file | Keterangan |
|---|---|---|---|
| `HrdBenefitBalanceMovement` | **Baru** | `Areas/Corporate/HumanResource/BenefitManagement/Models/HrdBenefitBalanceMovement.cs` | Buku mutasi plafon (kamus data 9.2) |
| `TrxEmployeeBenefitEnrollment`, `TrxEmployeeBenefitDependent` | Diperbarui (constraint dan indeks, nol kolom) | `.../BenefitManagement/Models/` | Legacy `Trx*`; **bukan** ditiru untuk model baru |
| `MstPatientCompanyGuarantor` | Diperbarui (3 kolom) | `Areas/HealthServices/PatientManagement/MasterData/Models/MstPatientCompanyGuarantor.cs` | |
| `RegPatientEncounterGuarantor` | Diperbarui (3 kolom) | `Areas/HealthServices/RegistrationManagement/Models/RegPatientEncounterGuarantor.cs` | |
| `BilArHandoff` | Diperbarui (1 kolom; komentar `BenefitOwnerId` diperbaiki) | `Areas/HealthServices/BillingManagement/Billing/Models/BilArHandoff.cs` | |
| `FinReceivable` | Diperbarui (panjang kolom) | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivable.cs` | |

**Service**

| Class | Status | Lokasi file | Fungsi utama | Dipanggil siapa | Membuka transaksi? |
|---|---|---|---|---|:---:|
| `EmployeeBenefitEnrollmentService` | **Baru** | `Areas/Corporate/HumanResource/BenefitManagement/Services/` | CRUD dan lifecycle enrollment | `EmployeeBenefitEnrollmentController` | Ya |
| `EmployeeBenefitDependentService` | **Baru** | idem | Daftar, ajukan, verifikasi, tolak, akhiri tanggungan | `EmployeeBenefitDependentController` | Ya |
| `EmployeeBenefitEligibilityService` | **Baru** | idem | `CariPegawai`, `DaftarKeluarga`, `PeriksaKelayakan` (`INT-REG-HR-001`); dipakai juga `BacaPlafon` | `RegistrationEmployeeBenefitLookupService`, `EmployeeBenefitBalanceService` | Tidak |
| `EmployeeBenefitBalanceService` | **Baru** | idem | `BacaPlafon`, `PakaiPlafon`, `KembalikanPlafon` (`INT-BIL-HR-001`) | `BillingEmployeeBenefitSplitService`, `BillingFinalizationService` | **Tidak** pada `pakai`/`kembalikan` (ikut transaksi Billing) |
| `RegistrationEmployeeBenefitLookupService` | **Baru** | `Areas/HealthServices/RegistrationManagement/Services/` | Adapter sempit sisi Registrasi ke layanan HR (pola `RegistrationBillingCoverageAdapter`) | `EmployeeBenefitLookupController`, layanan kartu penjamin | Tidak |
| `BillingEmployeeBenefitSplitService` | **Baru** | `Areas/HealthServices/BillingManagement/Billing/Services/` | Menghitung `P`, `E`, `D`, tunai; pratinjau tanpa mengubah data | `BillingFinalizationService`, `BillingFinalizationsController` | Tidak |
| `BillingArApHandoffService` | Diperbarui | `.../Billing/Services/BillingArApHandoffService.cs` | `StageHandoffsForFinalizationAsync` menerbitkan `EMPLOYEE_BENEFIT` dan `PAYER` hasil pembagian | `BillingFinalizationService` | Tidak |
| `BillingFinalizationService` | Diperbarui | `.../Billing/Services/` | Memanggil pembagian, menyimpan baris, memanggil `PakaiPlafon` dalam satu transaksi | `BillingFinalizationsController` | Ya (sudah) |
| `EncounterPaymentSourceService` | Diperbarui | `Areas/HealthServices/RegistrationManagement/Services/EncounterPaymentSourceService.cs` | Menyalin tiga kolom kartu ke snapshot; mengosongkannya bersama snapshot lain (baris 457-458, 508-509) | Alur registrasi kunjungan | Ya (sudah) |

**Controller**

| Class | Status | Lokasi file | Service yang dipakai | Atribut akses |
|---|---|---|---|---|
| `EmployeeBenefitEnrollmentController` | **Baru** | `Areas/Corporate/HumanResource/BenefitManagement/Controllers/` | `EmployeeBenefitEnrollmentService` | `[AccessController("CORPORATE_HUMAN_RESOURCE_BENEFIT_ENROLLMENT", ...)]` |
| `EmployeeBenefitDependentController` | **Baru** | idem | `EmployeeBenefitDependentService` | `[AccessController("CORPORATE_HUMAN_RESOURCE_BENEFIT_DEPENDENT", ...)]` |
| `EmployeeBenefitLookupController` | **Baru** | `Areas/HealthServices/RegistrationManagement/Controllers/` | `RegistrationEmployeeBenefitLookupService` | `[AccessController("HEALTH_SERVICE_REGISTRATION_EMPLOYEE_BENEFIT_LOOKUP", ...)]` |
| `PatientCompanyGuarantorController` | Diperbarui (DTO) | `Areas/HealthServices/PatientManagement/MasterData/Controllers/` | Layanan yang sudah ada + `RegistrationEmployeeBenefitLookupService` | Tetap |
| `BillingFinalizationsController` | Diperbarui (DTO) | `Areas/HealthServices/BillingManagement/Billing/Controllers/` | `BillingFinalizationService`, `BillingEmployeeBenefitSplitService` | Tetap |

**DTO dan konstanta** — ditulis pada `contracts/api-contract.md` bagian `R`. Berkas: `EmployeeBenefitEnrollmentDtos.cs`,
`EmployeeBenefitDependentDtos.cs`, `EmployeeBenefitEligibilityDtos.cs` (HR/`BenefitManagement/DTOs/`, **Baru**);
`BillingFinalizationDtos.cs` (Diperbarui). Konstanta status, jenis mutasi, kode hubungan, dan kode alasan:
`HrBenefitConstants.cs` (HR/`BenefitManagement/Constants/`, **Baru**).

### R.7 Arsitektur folder

```text
Areas/Corporate/HumanResource/BenefitManagement/
├── Models/                          # entity legacy Trx* — utang teknis, jangan ditiru modul baru
│   ├── TrxEmployeeBenefitEnrollment.cs      (Diperbarui: constraint)
│   ├── TrxEmployeeBenefitDependent.cs       (Diperbarui: constraint)
│   └── HrdBenefitBalanceMovement.cs         (Baru; prefix Hrd)
├── Controllers/                     (Baru)
│   ├── EmployeeBenefitEnrollmentController.cs
│   └── EmployeeBenefitDependentController.cs
├── Services/                        (Baru)
│   ├── EmployeeBenefitEnrollmentService.cs
│   ├── EmployeeBenefitDependentService.cs
│   ├── EmployeeBenefitEligibilityService.cs
│   └── EmployeeBenefitBalanceService.cs
├── DTOs/                            (Baru)
└── Constants/                       (Baru)
    └── HrBenefitConstants.cs

Areas/HealthServices/RegistrationManagement/
├── Controllers/EmployeeBenefitLookupController.cs               (Baru)
└── Services/
    ├── RegistrationEmployeeBenefitLookupService.cs              (Baru)
    └── EncounterPaymentSourceService.cs                         (Diperbarui)

Areas/HealthServices/BillingManagement/Billing/Services/
├── BillingEmployeeBenefitSplitService.cs                        (Baru)
├── BillingArApHandoffService.cs                                 (Diperbarui)
└── BillingFinalizationService.cs                                (Diperbarui)

Repositories/Configurations/
├── Corporate/HumanResource/BenefitManagement/
│   ├── HrdBenefitBalanceMovementConfiguration.cs                (Baru)
│   ├── TrxEmployeeBenefitEnrollmentConfiguration.cs             (Diperbarui)
│   └── TrxEmployeeBenefitDependentConfiguration.cs              (Diperbarui)
├── Corporate/FinanceManagement/Receivable/FinReceivableConfiguration.cs   (Diperbarui)
└── HealthServices/BillingManagement/Billing/BilArHandoffConfiguration.cs  (Diperbarui)
```

Pendaftaran DI: seluruh service HR, adapter Registrasi, dan `BillingEmployeeBenefitSplitService` didaftarkan `AddScoped`
(`Program.cs` atau `BillingManagementServiceCollectionExtensions.cs`, mengikuti pola terdekat). `DbSet<HrdBenefitBalanceMovement>`
ditambahkan di `ApplicationDbContext`.

### R.8 Status model dan rencana migration

| Urutan | Nama migration (usulan) | Isi | Tanpa downtime? | Pengisian data lama | Langkah mundur |
|---:|---|---|:---:|---|---|
| 1 | `AddHrBenefitBalanceMovementAndConstraints` | Tabel `HrdBenefitBalanceMovement`; check constraint saldo dan indeks unik terfilter pada enrollment dan tanggungan | Ya (tabel baru; constraint cepat bila tabel kecil/kosong) | Tidak ada. **Pra-periksa:** kueri menghitung baris `TrxEmployeeBenefit*` dengan `UsedAmount < 0` atau `RemainingAmount < 0` atau duplikat terbuka; harus nol sebelum diterapkan | `Down()` menghapus tabel, constraint, dan indeks |
| 2 | `AddEmployeeLinkToPatientCompanyGuarantor` | Tiga kolom nullable pada kartu dan tiga pada snapshot kunjungan; check constraint dan indeks | Ya | Tidak ada (kartu lama tanpa tautan) | `Down()` menghapus kolom |
| 3 | `AddDeferredPatientAmountToBilArHandoff` | Kolom `DeferredPatientAmount` (bawaan 0) dan check constraint | Ya | Bawaan 0 untuk baris lama | `Down()` menghapus kolom |
| 4 | `WidenFinReceivableBenefitRelationship` | `BenefitRelationship` 30 → 50 | Ya | Tidak ada | `Down()` mengembalikan 30 (aman selama nilai ≤ 30 karakter) |

Migration 3 **menyusul** `20261010022402_AddEmployeeBenefitColumnsToBilArHandoff` yang belum diterapkan (`GATE-01`).
Migration 1, 2, dan 4 saling bebas. Pembuatan file migration memerlukan wewenang task; menerapkannya ke database adalah
tindakan pemilik (`dotnet ef database update`), bukan agent.

### R.9 Rencana data master awal

Lihat kamus data bagian 9.9. Tanpa jenis benefit `Medical`, plan berplafon, dan penjamin "RS Benefit", modul ini tidak dapat dipakai.

### R.10 Invariant dan batas transaksi

1. `RemainingAmount` tidak pernah negatif, dijaga oleh pembaruan bersyarat atomik **dan** check constraint.
2. `Used = Σ USE − Σ RETURN` untuk setiap orang (rekonsiliasi `FIN-INTEGRATION-1.9` `R.5`).
3. Pengurangan plafon dan penerbitan serah terima berada dalam **satu** transaksi finalisasi; salah satu gagal, keduanya batal.
4. Tidak ada baris serah terima bernilai nol; Σ baris = `C + D`.
5. Registrasi tidak pernah membaca atau menulis saldo.
6. Finance menyalin `Amount` apa adanya dan tidak mengetahui rincian `E` dan `D`.

### R.11 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Tabel saldo plafon di Billing atau Registrasi | Saldo otoritatif hanya di HR (`FIN-DEC-202`); salinan akan basi |
| Endpoint HTTP untuk `pakai` dan `kembalikan` | Dipanggil dalam transaksi Billing; endpoint publik membuka celah pengurangan di luar finalisasi |
| Tabel pilihan pegawai terpisah di Billing | Cukup `DeferredPatientAmount` pada baris serah terima; satu tempat, satu kebenaran |
| Saldo bersama keluarga (pool) | Ditolak (`FIN-DEC-207`) |
| `WfpDependent` sebagai sumber kelayakan | Itu data profil kepegawaian; kelayakan benefit ada di `TrxEmployeeBenefitDependent` (`FIN-DEC-204`) |
| Salinan data keluarga di Registrasi | Cukup `Guid` rujukan dan snapshot historis; data keluarga tetap milik HR |
| Hak akses terpisah untuk pilihan pegawai | Belum diputuskan (`FIN-OQ-108`); memakai `BillingFinalization : Create` |
| Pengembalian plafon sebagian | Selalu penuh; koreksi nominal lewat pembalikan dan serah terima pengganti |
| Normalisasi nama `Trx*` → `Hrd*` pada enrollment dan tanggungan | Task tersendiri dengan persetujuan pemilik arsitektur backend (`QBE-NAM-003`) |


---

## S. Amandemen 13 Oktober 2026 (Revisi 20) — Arsitektur Jembatan Manual Potong Gaji dan Persetujuan Pegawai

```yaml
last_changed_in: Revisi 20 (13 Oktober 2026)
status: draft
input_revision: 19
input_hash: 8bde7fd74bb5147e   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 20
input_decisions: FIN-DEC-214..FIN-DEC-222
input_contracts: FIN-INTEGRATION-1.10; FIN-API-1.11; FIN-STATE-1.10; FIN-VAL-1.13; FIN-PERM-1.12 (seluruhnya draft)
designs: FIN-DES-105 (satu inti pencatatan hasil potongan), FIN-DES-106 (batch hasil potongan), FIN-DES-107 (koreksi berselisih), FIN-DES-108 (master peralihan)
```

### S.1 Keputusan desain

| ID | Desain | Alasan | Alternatif yang ditolak |
|---|---|---|---|
| `FIN-DES-105` | **Satu inti pencatatan hasil.** Logika di `FinanceReceivablePayrollSyncService.ProcessResultAsync` dipisah menjadi inti `ApplyResultCoreAsync` yang **tidak** membuka transaksi sendiri; endpoint `payroll-results` dan pengesahan batch sama-sama memanggil inti itu | Aturan pelimpahan tunggakan, idempotensi `LastPayrollPeriodId`, dan mutasi tidak boleh berbeda antara jalur manual dan mesin | Menulis logika kedua untuk jalur manual (dua sumber kebenaran) |
| `FIN-DES-106` | **Batch dua tabel** (`FinPayrollDeductionBatch`, `FinPayrollDeductionBatchItem`) dengan pengesahan atomik; kunci per angsuran diambil berurutan menurut `InstallmentId` dalam satu transaksi | Total harus cocok dengan laporan penggajian; urutan kunci mencegah deadlock | Pengesahan baris per baris dengan transaksi masing-masing |
| `FIN-DES-107` | **Koreksi berselisih**: inti `ApplyCorrectionCoreAsync` menerapkan selisih (positif `POTONGAN-GAJI`, negatif `PEMBALIKAN-POTONGAN-GAJI`) dan menyesuaikan `CarriedOverAmount` angsuran berikutnya, hanya bila angsuran berikutnya belum menerima hasil | Idempotensi `LastPayrollPeriodId` membuat inti pencatatan biasa memperlakukan periode yang sama sebagai pengulangan, sehingga koreksi butuh jalur sendiri | Membatalkan seluruh batch lalu mengunggah ulang (merusak riwayat) |
| `FIN-DES-108` | **Master peralihan berversi** `MstPayrollDeductionCutover` mengikuti pola `MstDirectPaymentThreshold` | Satu nilai aktif, riwayat tercatat, tanpa konfigurasi berkas | Konfigurasi `appsettings` (tidak terlacak, tidak beralasan) |

### S.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai | Dibuat ulang |
|---|---|:---:|---|
| Angsuran dan saldo piutang | Finance | Ya | Tidak |
| **Batch dan baris hasil potongan** | **Finance / Receivable** | Ya | **Ya, baru** |
| **Nilai peralihan ke mesin** | **Finance / Master Data** | Ya | **Ya, baru** |
| Bukti transaksi | Finance / Collection | Ya | Tidak (satu jenis bukti baru) |
| Periode payroll | HR | Ya (baca) | Tidak |
| Laporan penggajian | Penggajian di luar sistem | Sebagai bukti berkas | Tidak |
| Serah terima piutang | Billing | Ya | Tidak (satu kolom) |

### S.3 Invariant dan batas transaksi

1. Pengesahan batch: **satu** transaksi; seluruh baris diterapkan atau tidak sama sekali.
2. Σ `DeductedAmount` batch = `ControlTotalAmount`; batch `REGULER` memuat seluruh angsuran terjadwal periode itu.
3. Satu batch `REGULER` aktif per periode; satu nilai peralihan aktif.
4. Jalur manual hanya untuk periode < `AutomaticFromPeriod`; jalur mesin hanya untuk periode ≥ nilai itu.
5. Pengaju ≠ pengesah (check constraint).
6. Koreksi tidak pernah menyentuh angsuran yang berikutnya sudah menerima hasil.

### S.4 Class diagram

```mermaid
classDiagram
    class FinPayrollDeductionBatch {
        +BatchNumber
        +DeductionPeriod
        +PayrollPeriodId
        +BatchType
        +Status
        +ControlTotalAmount
        +ProofId
    }
    class FinPayrollDeductionBatchItem {
        +InstallmentCode
        +EmployeeNumber
        +ResultStatus
        +DeductedAmount
        +DeltaAmount
        +ValidationStatus
    }
    class FinReceivableInstallment {
        +DeductionPeriod
        +OutstandingAmount
        +LastPayrollPeriodId
    }
    class FinTransactionProof
    class MstPayrollDeductionCutover {
        +AutomaticFromPeriod
        +IsActive
    }
    class FinancePayrollDeductionBatchService {
        +GetScheduleAsync()
        +UploadAsync()
        +SubmitAsync()
        +ApproveAsync()
    }
    class FinanceReceivablePayrollSyncService {
        +ProcessResultAsync()
        +ApplyResultCoreAsync()
        +ApplyCorrectionCoreAsync()
    }
    FinPayrollDeductionBatch "1" --> "*" FinPayrollDeductionBatchItem
    FinPayrollDeductionBatchItem "*" --> "0..1" FinReceivableInstallment
    FinPayrollDeductionBatch "*" --> "0..1" FinTransactionProof
    FinancePayrollDeductionBatchService ..> FinanceReceivablePayrollSyncService : inti pencatatan
    FinancePayrollDeductionBatchService ..> MstPayrollDeductionCutover
    FinanceReceivablePayrollSyncService ..> MstPayrollDeductionCutover
```

### S.5 Penjelasan class

| Class | Jenis | Status | Lokasi file | Fungsi / keterangan | Membuka transaksi? |
|---|---|---|---|---|:---:|
| `FinPayrollDeductionBatch`, `FinPayrollDeductionBatchItem` | Model | **Baru** | `Areas/Corporate/FinanceManagement/Receivable/Models/` | Kamus data 10.2, 10.3 | — |
| `MstPayrollDeductionCutover` | Model | **Baru** | `Areas/Corporate/FinanceManagement/MasterData/Models/` | Kamus data 10.4 | — |
| `BilArHandoff` | Model | Diperbarui | `.../BillingManagement/Billing/Models/` | + `DeferredConsentGivenBy` | — |
| `FinancePayrollDeductionBatchService` | Service | **Baru** | `.../Receivable/Services/` | Jadwal dan ekspor; unggah dan validasi per baris; ajukan; sahkan (atomik); koreksi; tolak; batal | Ya (sahkan) |
| `FinanceReceivablePayrollSyncService` | Service | Diperbarui | `.../Receivable/Services/` | Dipecah: `ProcessResultAsync` tetap untuk endpoint (membuka transaksi lalu memanggil inti); `ApplyResultCoreAsync` dan `ApplyCorrectionCoreAsync` tanpa transaksi; penjaga `FIN-VAL-287`, `288` | Ya (endpoint) / Tidak (inti) |
| `PayrollDeductionCutoverService` | Service | **Baru** | `Areas/Corporate/FinanceManagement/MasterData/Services/` | Baca dan tetapkan nilai peralihan | Ya |
| `FinanceTransactionProofService` | Service | Sudah ada | `.../Collection/Services/` | Unggah bukti jenis `LAPORAN-PENGGAJIAN` | Ya |
| `FinancePayrollDeductionBatchesController` | Controller | **Baru** | `.../Receivable/Controllers/` | `[AccessController("CORPORATE_FINANCE_MANAGEMENT_RECEIVABLE_PAYROLL_DEDUCTION_BRIDGE", ...)]` | — |
| `PayrollDeductionCutoverController` | Controller | **Baru** | `Areas/Corporate/FinanceManagement/MasterData/Controllers/` | `[AccessController("CORPORATE_FINANCE_MANAGEMENT_MASTER_DATA_PAYROLL_DEDUCTION_CUTOVER", ...)]` | — |
| `FinanceReceivablesPayrollController` | Controller | Diperbarui | `.../Receivable/Controllers/` | Penolakan panggilan tanpa `PayrollRunId` (`FIN-VAL-287`) | — |
| `BillingFinalizationService`, `BillingEmployeeBenefitSplitService` | Service | Diperbarui (di atas Revisi 19) | `.../Billing/Services/` | Isian dan penjaga nama pemberi persetujuan | Ya (sudah) |
| `FinReceivableMovementTypes`, `FinTransactionProofTypes` | Konstanta | Diperbarui | Model masing-masing | + `PEMBALIKAN-POTONGAN-GAJI`; + `LAPORAN-PENGGAJIAN` | — |
| `FinancePayrollDeductionDtos.cs`, `PayrollDeductionCutoverDtos.cs` | DTO | **Baru** | `DTOs/` modul masing-masing | `FIN-API-1.11` `S.1.1`, `S.2` | — |

### S.6 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/
├── Receivable/
│   ├── Models/FinPayrollDeductionBatch.cs                    (Baru)
│   ├── Models/FinPayrollDeductionBatchItem.cs                (Baru)
│   ├── Services/FinancePayrollDeductionBatchService.cs       (Baru)
│   ├── Services/FinanceReceivablePayrollSyncService.cs       (Diperbarui: inti dipisah)
│   ├── Controllers/FinancePayrollDeductionBatchesController.cs (Baru)
│   ├── Controllers/FinanceReceivablesPayrollController.cs    (Diperbarui)
│   └── DTOs/FinancePayrollDeductionDtos.cs                   (Baru)
└── MasterData/
    ├── Models/MstPayrollDeductionCutover.cs                  (Baru)
    ├── Services/PayrollDeductionCutoverService.cs            (Baru)
    ├── Controllers/PayrollDeductionCutoverController.cs      (Baru)
    └── DTOs/PayrollDeductionCutoverDtos.cs                   (Baru)

Repositories/Configurations/Corporate/FinanceManagement/
├── Receivable/FinPayrollDeductionBatchConfiguration.cs        (Baru)
├── Receivable/FinPayrollDeductionBatchItemConfiguration.cs    (Baru)
└── MasterData/MstPayrollDeductionCutoverConfiguration.cs      (Baru)
```

Lokasi `MasterData/Services/` dan `MasterData/Configurations/` diperiksa terhadap pola `DirectPaymentThreshold` saat QBE preflight.
DI: tiga service baru `AddScoped` di `Program.cs` bersama service Finance lain (baris 400-416).

### S.7 Rencana migration

| Urutan | Nama (usulan) | Isi | Tanpa downtime? | Data lama | Langkah mundur |
|---:|---|---|:---:|---|---|
| 5 | `AddFinancePayrollDeductionBridge` | Dua tabel batch, satu tabel master peralihan, constraint, indeks | Ya | Tidak ada | `Down()` menghapus ketiga tabel |
| 6 | `AddDeferredConsentToBilArHandoff` | Kolom `DeferredConsentGivenBy` dan `CK_BilArHandoff_Consent` | Ya | Baris lama: `DeferredPatientAmount = 0`, lolos constraint | `Down()` menghapus kolom dan constraint |

Nomor urut melanjutkan migration 1-4 Revisi 19. Migration 6 menyusul migration 3 (`AddDeferredPatientAmountToBilArHandoff`).

### S.8 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Logika pencatatan kedua untuk jalur manual | `FIN-DES-105` |
| Tabel jadwal potongan tersimpan | Jadwal dihitung dari angsuran; tabel salinan akan basi |
| FK lintas area ke `MstPayrollPeriod` | Pola Finance merujuk HR lewat `Guid` logis; keabsahan diperiksa service |
| Layar input hasil satu per satu | `FIN-DEC-221` |
| Endpoint koreksi tanpa batch | Koreksi wajib lewat batch `KOREKSI` beralasan dan disahkan pejabat |

## T. Amandemen 22 Oktober 2026 (Revisi 21) — Pemisahan AR Benefit Internal, AR Karyawan, dan AR Penjamin Pihak Luar

> Status: **diterapkan di source, belum dibuild, migration belum dijalankan**. Rinci Billing ada di
> `billing-kasir/02-backend-architecture.md` §16. Bagian ini hanya mencatat dampak di sisi Finance.

| Jenis piutang | Penanda | Dibentuk dari | Dilunasi lewat |
|---|---|---|---|
| AR penjamin/asuransi pihak luar | `DebtorType = PAYER`, `IsInternalBenefit = false` | Handoff Billing `PAYER` | Penerimaan uang (`FinReceipt` → alokasi `RECEIVABLE`) |
| Porsi Benefit RS (biaya RS sendiri, nol kas) | `DebtorType = PAYER`, `IsInternalBenefit = true` | Handoff `PAYER` porsi P atas penjamin internal | Penutupan Benefit (`FinanceBenefitSettlementService`), mutasi PELUNASAN-INTERNAL |
| AR Karyawan | `DebtorType = EMPLOYEE_BENEFIT`, `EmployeeArOrigin` (`OVER_ALLOWANCE` / `PATIENT_PORTION` / `MIXED`) | Handoff `EMPLOYEE_BENEFIT` (D yang ditangguhkan saat finalisasi) | Potong gaji/cicilan atau pembayaran karyawan |

Perubahan:

1. `FinReceivable` menambah `IsInternalBenefit` (bool, default false) dan `EmployeeArOrigin` (varchar 30, null), dengan `CK_FinReceivable_InternalBenefit` dan `CK_FinReceivable_EmployeeArOrigin`. Backfill migration menandai baris `PAYER` lama yang debiturnya penjamin berflag internal.
2. `FinanceBillingIntakeService` menyalin kedua penanda dari `BilArHandoff` apa adanya, di kedua jalur pembuatan piutang (intake biasa dan koreksi pemilik).
3. `FinanceReceiptService.AllocateAsync` menolak alokasi penerimaan uang ke piutang `IsInternalBenefit` (`ReceivableValidationException`): biaya RS sendiri tidak pernah dilunasi uang masuk.
4. `FinanceBenefitSettlementService` hanya memproses piutang `PAYER` dengan `IsInternalBenefit = true`.
5. Payroll tidak diubah: hanya piutang berpemilik benefit yang masuk, dan `CK_FinReceivable_BenefitOwner` membatasinya ke `EMPLOYEE_BENEFIT`.

Belum dikerjakan: laporan umur piutang, subledger, dan dokumen laporan belum memfilter `IsInternalBenefit` (penandanya sudah tersedia). Segmen subledger `PAYER`/`PATIENT_GUARANTOR`/`EMPLOYEE_BENEFIT` tidak diubah; memisahkan akun kontrol piutang benefit internal adalah keputusan Finance/Accounting yang terpisah.


## U. Amandemen 27 Oktober 2026 — Perluasan daftar perjanjian angsuran dan intake otomatis AR Karyawan

> Status: **diterapkan di source, belum dibuild, uji xUnit belum dijalankan, tanpa migration** (tidak ada perubahan skema).
> Dasar: perintah eksplisit pemilik pada sesi 27 Oktober 2026 (opsi C). Rinci layar FE ada di
> `03-frontend-architecture.md` §22.13.

### U.1 Daftar, ringkasan, dan rincian perjanjian angsuran (hanya baca, aditif)

| Perubahan | Berkas |
|---|---|
| `InstallmentPlanResponse.RequestedByUserId` (dipakai FE menyembunyikan Setujui / Tolak bagi pengaju; penegakan tetap di service dan `CK_FinReceivableInstallmentPlan_MakerChecker`) | `FinanceReceivableInstallmentPlanDtos.cs`, `FinanceReceivableInstallmentPlanService.cs` |
| `InstallmentPlanListResponse`: `BenefitOwnerName`, `BenefitOwnerEmployeeNumber`, `BenefitOwnerType` (lewat `FinanceBenefitOwnerDirectory`), `PaidAmount` (potongan yang BERHASIL), `ArrearsInstallmentCount`, `ArrearsAmount` (angsuran `TERTUNGGAK`). Satu kueri tetap per halaman, tanpa N+1 | sama |
| `InstallmentPlanDetailResponse`: pemilik, hubungan, `ReceivableOutstandingAmount` | sama |
| `InstallmentPlanQuery.HasArrears`; pencarian mencakup nama / NIP pemilik (`ToUpper().Contains`, bukan `EF.Functions.ILike`, agar teruji di SQLite) | sama |
| `GET /receivable-installment-plans/summary` (`FinanceReceivableInstallmentPlan : Read`): menunggu, berjalan, ada tunggakan, selesai | `FinanceReceivableInstallmentPlansController.cs` |

Uji: `FinanceReceivableInstallmentPlanListTests` (5 uji, tidak dijalankan).

### U.2 Intake otomatis AR Karyawan (opsi C, dibangun MATI)

**Keputusan pemilik:** Finance mengakui piutang AR Karyawan otomatis; jenis fakta lain (koleksi, deposit, kredit refund, refund,
selisih kas, koreksi) tetap manual. `FinanceBillingIntakeService` **tidak diubah**; semua logika baru ada di berkas tambahan.

| Komponen | Peran |
|---|---|
| `FinanceEmployeeBenefitArAutoIntakeService` | Menemukan handoff AR `EMPLOYEE_BENEFIT` berstatus `CREATED` yang melewati masa tunggu (bentuk baris intake sama dengan `SyncNewFactsAsync`), lalu mengolah baris AR berstatus `NEW` miliknya (termasuk yang sudah ditemukan sinkron manual) lewat `IBillingIntakeProcessor` |
| `BillingIntakeProcessor` | Adaptor ke `FinanceBillingIntakeService.ProcessAsync` apa adanya: jalur yang sama dengan tombol Proses (transaksi serializable, kunci per intake, pencatatan galat, audit, ACK ke Billing) |
| `FinanceEmployeeBenefitArIntakeSchedulerHostedService` | Irama polling; pola dan gerbang konfigurasi sama dengan `FinanceCashierShiftMarkerSchedulerHostedService` |
| `FinanceEmployeeBenefitArIntakeSchedulerOptions` | Konfigurasi di bawah |

Konfigurasi `Finance:EmployeeBenefitArIntakeScheduler` (nilai bawaan = mati; tanpa konfigurasi tidak ada perubahan perilaku):

| Kunci | Bawaan | Arti |
|---|---|---|
| `Enabled` | `false` | Gerbang utama |
| `PollIntervalSeconds` | `300` (minimum 30) | Jeda antar siklus |
| `GraceMinutes` | `15` | Masa tunggu sejak handoff dibuat Billing; memberi ruang bagi koreksi sesudah finalisasi. **Angka keputusan bisnis pemilik** |
| `MaxPerCycle` | `50` (1..500) | Batas fakta yang ditemukan dan diolah per siklus |
| `SystemActorUserId` | kosong (`Guid.Empty`) | Aktor pada piutang, baris intake, dan audit. Disarankan akun layanan khusus agar jejak audit terbedakan dari petugas |

Invariant dan batas:
1. Hanya `BilArHandoff.DebtorType = EMPLOYEE_BENEFIT`; handoff pengganti koreksi salah orang (yang punya `BilHandoffAdjustment` ber-`CorrelationId` sama) **tidak** diambil, mengikuti `SyncNewFactsAsync`.
2. Hanya baris intake `NEW` yang diolah. Baris `ERROR` **tidak** dicoba ulang otomatis; ia tetap terlihat di Pemantauan Finance sampai petugas menanganinya, dan siklus mencatat peringatan log berisi jumlahnya.
3. Fakta yang sudah diolah proses lain (kunci per intake + status) dihitung "dilewati", bukan galat. Duplikat penemuan dicegah `IX_FinBillingHandoffIntake_Identity`; duplikat piutang dicegah `IX_FinReceivable_SourceHandoffKey`.
4. Nilai piutang tetap `BilArHandoff.Amount` apa adanya; Finance tidak menghitung ulang dan tidak menulis ke tabel `Bil*` selain ACK yang sudah menjadi bagian jalur manual.
5. Sinkron manual tetap berjalan seperti biasa dan boleh mendahului masa tunggu.

Uji: `FinanceEmployeeBenefitArAutoIntakeServiceTests` (7 uji, pengolah diganti tiruan agar yang diuji pemilihan dan batasnya; tidak dijalankan).

**Prasyarat sebelum `Enabled = true`:** `dotnet build` dan kedua kelas uji lulus; akun layanan dibuat dan `SystemActorUserId` diisi; petugas yang memantau baris `ERROR` ditetapkan; nomor piutang (`IFinanceReceivableNumberGenerator`) dan outbox akuntansi sudah berjalan di lingkungan itu.
## V. Amandemen 3 November 2026 (Revisi 22) — Benefit RS: Pengajuan Atomik, Persetujuan yang Mengaktifkan, Aktivasi Terjadwal, dan Sinkronisasi Penjamin Pasien

```yaml
last_changed_in: Revisi 22 (3 November 2026)
status: approved   # 2026-11-03, pemilik (pengguna sesi)
input_revision: 00-interview-decisions.md (FIN-DEC-231..257); 01-existing-capability-map.md bagian 22; requirement-completeness-assessment.md FIN-RCG-001 revision 2
input_hash: dihitung di blueprint-manifest.md (artifact_hashes_revision_22)
backend_commit_sha: ba312826
frontend_commit_sha: fa7eb8d7
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN
domain_architecture_reason: >
  hospital-domain-architect opsional dan tidak dijalankan. Batas konteks, pemilik data, dan arah dependensi
  dapat diputuskan dari bukti yang sudah ada: registry prefix (Pat ACTIVE), preseden PatNewbornBirthSequence di
  PatientManagement/MasterData, dan fakta bahwa Registrasi sudah bergantung pada layanan HR (FIN-CAP-096).
  Tidak ada dampak keselamatan klinis (FIN-RCG-001 bagian 3).
```

> **Penomoran.** Manifest masih mencatat `revision: 20`, padahal bagian `T` (22 Oktober) dan kamus data bagian 11
> (13 Oktober) sudah memakai label "Revisi 21". Agar tidak bertabrakan, amandemen ini memakai **Revisi 22**.
> Catatan "usulan Revisi 21" pada `00-interview-decisions.md` (pass 3 November) dan `requirement-completeness-assessment.md`
> merujuk ke amandemen yang sama ini.

### V.1 Ringkasan untuk pembaca umum

Hari ini pendaftaran benefit pegawai berhenti di status Draft, persetujuan HRD tidak mengaktifkan benefit, dan kartu
penjamin "Benefit Karyawan RS" pada data pasien harus didaftarkan manual — dan form manualnya gagal (galat 422) karena
tidak mengirim identitas pegawai dari HR. Amandemen ini membuat satu alur:

1. Petugas HR menekan **Ajukan Benefit** → enrollment langsung berstatus **Diajukan** (satu langkah, tidak ada Draft sisa).
2. HRD menekan **Setujui** → bila tanggal mulai berlaku sudah tiba, benefit **langsung Aktif** di transaksi yang sama;
   bila belum, tetap **Disetujui** dan **penjadwal** mengaktifkannya pada tanggalnya.
3. Sesudah aktif, sistem **mencari sendiri** rekam pasien yang terbukti orang yang sama (NIK + tanggal lahir + jenis
   tanda pengenal KTP/NIK, tepat satu pasien) dan **memasang kartu** "Benefit Karyawan RS". Bila tidak yakin, sistem
   **tidak menebak**: hasilnya "menunggu pasien" atau "ditahan untuk ditinjau".
4. Petugas Registrasi melihat kartu itu di tab Penjamin Perusahaan beserta **status benefit yang dibaca langsung dari
   HR**, dan saat pendaftaran kunjungan sistem **mencocokkan ulang** identitas pasien untuk kartu yang dipasang otomatis.

Contoh: Rendy Saputra (karyawan, NIK 3201000100010001, lahir 5 Mei 1990) diajukan benefit "Medical Staf" mulai
1 November. HRD menyetujui pada 3 November → langsung Aktif dengan saldo awal sesuai plafon plan. Sistem menemukan satu
pasien ber-KTP 3201000100010001 lahir 5 Mei 1990 → kartu terpasang dengan nomor referensi enrollment `BEN000123`.
Bila pasien yang ditemukan justru Gilang Mahendra dengan tanggal lahir 12 Agustus 1988, kartu **tidak** dipasang.

### V.2 Batas konteks, pemilik, dan arah dependensi

| Konteks | Pemilik | Yang dimilikinya dalam amandemen ini | Boleh bergantung pada |
|---|---|---|---|
| HR Benefit Management (`Areas/Corporate/HumanResource/BenefitManagement`) | HR | Enrollment, status, aktivasi, saldo awal, penjadwal aktivasi, **antarmuka pemberi tahu** perubahan enrollment | Workforce (HR). **Tidak** bergantung pada Patient Management secara langsung |
| Patient Management (`Areas/HealthServices/PatientManagement/MasterData`) | Patient Management / Registrasi | Kartu penjamin pasien, **catatan hasil sinkronisasi** (baru), penyedia penjamin internal, daftar kerja Registrasi | HR Benefit Management lewat layanan baca yang sudah ada (resolver pemilik, kelayakan) |
| Registration Management (`Areas/HealthServices/RegistrationManagement`) | Registrasi | Validasi kartu saat kunjungan didaftarkan atau penanggung diganti | HR (sudah), Patient Management (sudah) |
| Billing | Billing | Tidak berubah; tetap membaca snapshot penanggung kunjungan dan kelayakan HR | — |

**Arah dependensi (`FIN-DES-113`).** Registrasi dan Patient Management sudah memanggil layanan HR
(`PatientWorkforceIdentityResolver` → `WorkforceBenefitOwnerResolver`). Bila HR juga memanggil kelas Patient Management
secara langsung, kedua konteks saling bergantung. Karena itu HR **mendefinisikan antarmuka** di wilayahnya sendiri,
dan Patient Management **mengimplementasikannya**. HR hanya mengenal antarmuka, tidak mengenal kelas Patient.

```
HR Benefit Management ──(memanggil antarmuka miliknya sendiri)──► IEmployeeBenefitPatientCardSync
                                                                        ▲
Patient Management  ──(mengimplementasikan)─────────────────────────────┘
Patient Management  ──(membaca, sudah ada)──► WorkforceBenefitOwnerResolver, EmployeeBenefitEligibilityService
```

**Batas transaksi.**

| Proses | Satu transaksi | Di luar transaksi itu |
|---|---|---|
| Ajukan Benefit (`S1`) | Buat enrollment langsung `Submitted` (kunci advisory per pemilik+plan, Serializable) | Alokasi nomor enrollment (aturan `QBE-CODE-002`, sama dengan Create sekarang) |
| Setujui (`S2`) | `Submitted` → `Approved` → (bila tanggal tiba) `Active` + saldo awal, satu `TransitionAsync` | Pemanggilan sinkronisasi kartu **sesudah commit** |
| Aktivasi terjadwal (`S3`) | Satu `TransitionAsync` per enrollment | Pemanggilan sinkronisasi sesudah commit |
| Sinkronisasi kartu (`S5a`) | Satu transaksi per enrollment: kunci per enrollment dan per pasien, cari pasien, buat/pakai ulang kartu, tulis catatan hasil | — |
| Batal (`S6`) | `CancelAsync` (tidak berubah) | Penonaktifan kartu sesudah commit, transaksi sendiri |

**Rollback.** Kegagalan syarat aktivasi membatalkan seluruh persetujuan (`FIN-DEC-234`). Kegagalan sinkronisasi **tidak**
membatalkan persetujuan atau aktivasi (`FIN-DEC-244`); ia dicatat sebagai "gagal sementara" dan diulang.

### V.3 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai amandemen ini | Dibuat ulang di sini |
|---|---|:---:|---|
| Enrollment benefit (`TrxEmployeeBenefitEnrollment`) | HR Benefit Management | Ya | Tidak — diperluas perilakunya, tanpa kolom baru |
| Profil SDM, karyawan, dokter (`MstWorkforceProfile`, `MstEmployee`, `MstDoctor`) | HR Workforce | Ya (baca) | Tidak |
| Pasien (`MstPatient`) | Patient Management | Ya (baca) | Tidak — tidak ada kolom tautan workforce baru |
| Kartu penjamin pasien (`MstPatientCompanyGuarantor`) | Patient Management | Ya (tulis lewat jalur validasi yang sama) | Tidak — tanpa kolom baru |
| Penjamin internal `SYS-RS-BENEFIT` (`MstCompanyGuarantor`) | Administrator Master Data | Ya (baca; dibuat bila belum ada) | Tidak |
| **Catatan hasil sinkronisasi kartu** (`PatEmployeeBenefitCardSync`) | **Patient Management** (`Pat`) | Ya | **Ya, baru** — tidak ada tabel existing yang memuat status, alasan, dan tautan enrollment↔kartu (`FIN-CAP-096`) |
| Snapshot penanggung kunjungan (`RegPatientEncounterGuarantor`) | Registration Management | Ya (dibaca validasi) | Tidak |
| Saldo dan mutasi plafon (`HrdBenefitBalanceMovement`) | HR Benefit Balance | **Tidak disentuh** | Tidak |
| Piutang, invoice, kwitansi | Finance dan Billing | **Tidak disentuh** | Tidak |

### V.4 Keputusan desain agen (`draft`, menunggu persetujuan pemilik)

| ID | Keputusan | Dasar | Alternatif yang ditolak |
|---|---|---|---|
| `FIN-DES-109` | **Ajukan Benefit** adalah endpoint baru `POST …/employee-benefit-enrollments/submit` yang membuat enrollment langsung `Submitted`. Dijaga `EmployeeBenefitEnrollment : Create`. Endpoint `POST /` (buat Draft) dan `POST /{id}/submit` tetap ada untuk Draft lama | `FIN-DEC-243`. Atribut `[AccessPermission]` hanya boleh satu per method (`AttributeUsage` tanpa `AllowMultiple`), sehingga usulan `FIN-GAP-001` (dua izin) diganti: siapa yang boleh membuat pengajuan baru boleh mengajukannya, karena "menyimpan = mengajukan" adalah maksud keputusan | Frontend memanggil Create lalu Submit (dilarang `FIN-DEC-243`); parameter `submit=true` pada `POST /` (mengubah arti endpoint lama diam-diam) |
| `FIN-DES-110` | **Setujui** menjalankan aktivasi pada transaksi yang sama bila tanggal mulai (hari operasional WIB) ≤ hari ini. Logika aktivasi diekstrak dari lambda `ActivateAsync` menjadi satu method privat yang dipakai Setujui, Aktifkan manual, dan penjadwal. **Aktifkan manual menolak** enrollment yang tanggal mulainya masih di masa depan (`FIN-VAL-291`) | `FIN-DEC-234`, `235`; permintaan pemilik "jangan memaksakan Active lebih awal" | Memanggil `ActivateAsync` dari dalam Setujui (transaksi dan kunci ganda); dua transaksi berurutan (bisa Approved tanpa Active) |
| `FIN-DES-111` | **Penjadwal aktivasi** `EmployeeBenefitActivationSchedulerHostedService` di HR, opsi `HumanResource:EmployeeBenefitActivationScheduler`, **mati bawaan**. Setiap putaran mengaktifkan enrollment `Approved` yang tanggal mulainya sudah tiba, satu per satu lewat jalur aktivasi yang sama, dengan akun layanan sistem. Enrollment yang seluruh periodenya sudah lewat **dilewati**, dicatat di log, dan tetap `Approved` | `FIN-DEC-235`; `FIN-OQ-127` (usulan); pola `FinanceEmployeeBenefitArIntakeSchedulerHostedService` | Mengaktifkan saat dibaca (menulis di GET); status baru `Expired` (`FIN-DEC-242`) |
| `FIN-DES-112` | **Catatan hasil sinkronisasi** adalah entity operasional `PatEmployeeBenefitCardSync`, pemilik **Patient Management**, prefix `Pat` (`ACTIVE`), di `Areas/HealthServices/PatientManagement/MasterData/Models/` mengikuti preseden `PatNewbornBirthSequence`. **Usulan jawaban `FIN-OQ-121`**; pemilik registry mengonfirmasi bahwa baris "PatientManagement operational" mencakup folder ini | `FIN-DEC-239`; registry baris 25; `FIN-CAP-096` | Pemilik HR BenefitManagement (belum terdaftar, `QBE-MOD-002`); kolom baru pada kartu (kartu manual dan kartu lama ikut membawa kolom yang tidak relevan) |
| `FIN-DES-113` | **Pemicu lintas konteks**: HR memanggil antarmuka `IEmployeeBenefitPatientCardSync` **sesudah commit**, dibungkus `try/catch` sehingga galat tidak pernah membatalkan atau menyembunyikan hasil persetujuan. **Ketahanan dijamin rekonsiliasi**, bukan outbox: penjadwal sinkronisasi memindai enrollment `Active` yang belum punya catatan atau catatannya perlu diulang. Bila server mati tepat sesudah commit, putaran berikutnya menemukannya | `FIN-DEC-244`; idempotensi lewat catatan unik per enrollment | Tabel outbox baru (dua tabel untuk satu fakta; catatan hasil sudah unik dan cukup sebagai keadaan tahan lama); menulis tabel Patient dari dalam transaksi HR (mengikat dua konteks) |
| `FIN-DES-114` | **Ekstraksi `InternalBenefitCardService`** (Patient Management) dari `PatientCompanyGuarantorController`: mencari atau menyiapkan penjamin internal, memakai ulang kartu internal aktif, dan membuat kartu internal `SELF` **lewat `ResolveCardLinkAsync` yang sama**. Endpoint `internal-benefit-card` dan sinkronisasi memanggil layanan yang sama | `FIN-CAP-093`; `QBE-SVC-001` untuk kode baru | Menyalin logika ke layanan sinkronisasi (dua aturan pembuatan kartu yang bisa menyimpang) |
| `FIN-DES-115` | **Algoritma pencocokan** (bagian V.8) | `FIN-DEC-237`, `250`, `251`, `249` | Mencocokkan nama; mencocokkan tanpa jenis tanda pengenal |
| `FIN-DES-116` | **Lima status, kode alasan, dan jadwal ulang** (bagian V.9). Jeda ulang adalah `CONFIGURABLE_DEFAULT` | `FIN-DEC-239`, `246`, `253` | Status tambahan "dihentikan" (`FIN-GAP-014` cukup dengan aturan "enrollment tidak aktif → tidak diproses") |
| `FIN-DES-117` | **Deteksi pencabutan**: catatan `SYNCED` yang kartunya kini nonaktif atau terhapus padahal enrollment masih `Active` diubah menjadi `REVOKED` oleh penjadwal; sesudah itu penjadwal tidak menyentuhnya | `FIN-DEC-253` | Menambah logika ke endpoint ubah status kartu (menyentuh controller legacy untuk hal yang dapat dideteksi) |
| `FIN-DES-118` | **Batal**: sesudah `CancelAsync` commit, kartu yang tercatat dinonaktifkan (`IsActive = false`, `IsPrimary = false`), tidak dihapus. Catatan yang belum berhasil berhenti diproses karena enrollment tidak lagi `Active` | `FIN-DEC-242`, `FIN-GAP-014` | Menghapus kartu (riwayat hilang) |
| `FIN-DES-119` | **Status benefit hidup pada daftar kartu**: respons daftar kartu penjamin pasien mendapat dua field tambahan untuk kartu internal, dihitung dari layanan HR baru `DescribeBenefitStateAsync`. Field lama tidak berubah (aditif) | `FIN-DEC-242`; `FIN-GAP-009`; `FIN-CAP-097` | Menyalin tanggal dan status ke kolom kartu (basi bila HR berubah) |
| `FIN-DES-120` | **Daftar kerja Registrasi**: controller baru `EmployeeBenefitCardSyncController` (Patient Management), izin baru `EmployeeBenefitCardSync : Read`, hanya baca, tanpa identitas pasien | `FIN-DEC-255` | Menampilkan nama/RM pasien kandidat (ditolak pemilik) |
| `FIN-DES-121` | **Ringkasan sinkronisasi pada enrollment HR** (daftar dan detail) dan endpoint **Sinkronkan ulang** `POST …/{id}/patient-card-sync`, izin baru `EmployeeBenefitEnrollment : SyncPatientCard` | `FIN-DEC-246`, `255` | Tombol di layar Patient (HRD tidak memegang layar itu) |
| `FIN-DES-122` | **Cek ulang identitas saat kunjungan**: `ValidateCardForServiceAsync` menerima ID pasien dan ID kartu; bila kartu tercatat `SYNCED` pada catatan hasil sinkronisasi, identitas pasien (kanonik) dicocokkan ulang dengan pemilik memakai aturan V.8 butir 2–4 | `FIN-DEC-256`, `257` | Kolom penanda "otomatis" pada kartu |
| `FIN-DES-123` | **Dokter tamu ditolak** di resolver (pakai `WorkforceBenefitOwnerPolicy` yang dibetulkan: hanya `Employee` dan `PermanentDoctor`) dan pencarian penerima (saring jenis SDM dan `IsCancel`; baris tanpa profil workforce tidak ditampilkan, ID peran **tidak pernah** dipakai sebagai ID pemilik) | `FIN-DEC-240`, `247`, `254`; `FIN-GAP-015` | Pengecualian untuk data lama (ditolak `FIN-DEC-254`) |
| `FIN-DES-124` | **Pesan kelayakan per keadaan** dalam Bahasa Indonesia, kode alasan lama tetap (kompatibel) | `FIN-DEC-245` butir (6); `FIN-GAP-008` | Kode alasan baru di respons galat (mengubah envelope `ApiResponse.Fail`) |
| `FIN-DES-125` | **Batas pemasangan massal**: penjadwal sinkronisasi hanya memproses enrollment yang **diaktifkan sejak `ActivationCutoffUtc`** (wajib diisi bila penjadwal dinyalakan). Enrollment yang sudah `Active` sebelum batas itu disinkronkan **per enrollment** lewat "Sinkronkan ulang" | Larangan pemilik "mengubah data pasien secara massal" | Menyapu semua enrollment `Active` saat penjadwal pertama kali dinyalakan |
| `FIN-DES-126` | **Galat jalur loket** (`FIN-GAP-010`): **diputuskan pemilik 3 November 2026**: jalur buat kunjungan mempertahankan envelope 400 dengan pesan khusus; jalur ganti penanggung tetap 422 + kode | `FIN-DEC-256`, `257` | — |

### V.5 Class diagram

#### V.5.1 HR Benefit Management

```mermaid
classDiagram
    class EmployeeBenefitEnrollmentController {
        <<Diperbarui>>
        +SubmitNew(CreateEmployeeBenefitEnrollmentRequest)
        +Approve(id, EnrollmentTransitionRequest)
        +Activate(id, EnrollmentTransitionRequest)
        +SyncPatientCard(id)
    }
    class EmployeeBenefitEnrollmentService {
        <<Diperbarui>>
        +CreateAndSubmitAsync()
        +ApproveAsync()
        +ActivateAsync()
        +ActivateDueAsync(id, systemActor)
        +CancelAsync()
        -ApplyActivationAsync(enrollment)
    }
    class EmployeeBenefitActivationSchedulerHostedService {
        <<Baru>>
    }
    class EmployeeBenefitActivationSchedulerOptions {
        <<Baru>>
    }
    class IEmployeeBenefitPatientCardSync {
        <<Baru, antarmuka>>
        +OnEnrollmentActivatedAsync(enrollmentId, actor)
        +OnEnrollmentCancelledAsync(enrollmentId, actor)
        +RequestResyncAsync(enrollmentId, actor)
        +GetSummariesAsync(enrollmentIds)
    }
    class TrxEmployeeBenefitEnrollment {
        <<Sudah ada>>
    }
    class WorkforceBenefitOwnerResolver {
        <<Diperbarui>>
    }
    class EmployeeBenefitEligibilityService {
        <<Diperbarui>>
        +SearchWorkforceAsync()
        +DescribeBenefitStateAsync()
    }
    EmployeeBenefitEnrollmentController --> EmployeeBenefitEnrollmentService
    EmployeeBenefitEnrollmentService --> TrxEmployeeBenefitEnrollment
    EmployeeBenefitEnrollmentService --> WorkforceBenefitOwnerResolver
    EmployeeBenefitEnrollmentService ..> IEmployeeBenefitPatientCardSync : sesudah commit
    EmployeeBenefitActivationSchedulerHostedService --> EmployeeBenefitEnrollmentService
    EmployeeBenefitActivationSchedulerHostedService --> EmployeeBenefitActivationSchedulerOptions
    EmployeeBenefitEligibilityService --> WorkforceBenefitOwnerResolver
```

#### V.5.2 Patient Management dan Registrasi

```mermaid
classDiagram
    class EmployeeBenefitCardSyncService {
        <<Baru>>
        +OnEnrollmentActivatedAsync()
        +OnEnrollmentCancelledAsync()
        +RequestResyncAsync()
        +GetSummariesAsync()
        +RunReconciliationAsync()
    }
    class EmployeeBenefitCardSyncSchedulerHostedService {
        <<Baru>>
    }
    class EmployeeBenefitCardSyncSchedulerOptions {
        <<Baru>>
    }
    class PatEmployeeBenefitCardSync {
        <<Baru>>
        EnrollmentId
        SyncStatus
        ReasonCode
        PatientCompanyGuarantorId
    }
    class InternalBenefitCardService {
        <<Baru, ekstraksi>>
        +FindOrProvisionInternalGuarantorAsync()
        +FindActiveInternalCardsAsync(patientId)
        +CreateSelfCardAsync()
    }
    class EmployeeBenefitCardSyncController {
        <<Baru>>
    }
    class PatientCompanyGuarantorController {
        <<Diperbarui>>
    }
    class RegistrationEmployeeBenefitLookupService {
        <<Diperbarui>>
        +ValidateCardForServiceAsync(…, patientId, cardId)
    }
    class MstPatientCompanyGuarantor {
        <<Sudah ada>>
    }
    class MstPatient {
        <<Sudah ada>>
    }
    EmployeeBenefitCardSyncService ..|> IEmployeeBenefitPatientCardSync
    EmployeeBenefitCardSyncService --> PatEmployeeBenefitCardSync
    EmployeeBenefitCardSyncService --> InternalBenefitCardService
    EmployeeBenefitCardSyncSchedulerHostedService --> EmployeeBenefitCardSyncService
    EmployeeBenefitCardSyncSchedulerHostedService --> EmployeeBenefitCardSyncSchedulerOptions
    InternalBenefitCardService --> MstPatientCompanyGuarantor
    InternalBenefitCardService --> RegistrationEmployeeBenefitLookupService : ResolveCardLinkAsync
    PatEmployeeBenefitCardSync --> MstPatientCompanyGuarantor
    PatEmployeeBenefitCardSync --> MstPatient
    EmployeeBenefitCardSyncController --> EmployeeBenefitCardSyncService
    PatientCompanyGuarantorController --> InternalBenefitCardService
    RegistrationEmployeeBenefitLookupService --> PatEmployeeBenefitCardSync : baca, kenali kartu otomatis
```

### V.6 Penjelasan setiap class

| Class | Status | Lokasi file | Fungsi | Membuka transaksi | Dipanggil oleh |
|---|---|---|---|---|---|
| `EmployeeBenefitEnrollmentController` | Diperbarui | `Areas/Corporate/HumanResource/BenefitManagement/Controllers/EmployeeBenefitEnrollmentController.cs` | Tambah `SubmitNew` (`POST /submit`) dan `SyncPatientCard` (`POST /{id}/patient-card-sync`); `Approve` dan `Activate` tetap, perilakunya berubah | Tidak | Frontend HR |
| `EmployeeBenefitEnrollmentService` | Diperbarui | `…/BenefitManagement/Services/EmployeeBenefitEnrollmentService.cs` | `CreateAndSubmitAsync`; `ApproveAsync` mengaktifkan bila tanggal tiba; `ActivateAsync` menolak tanggal masa depan; `ActivateDueAsync` untuk penjadwal; `ApplyActivationAsync` (ekstraksi); `AvailableActionsFor` menambah `SyncPatientCard` pada `Active` dan hanya menyertakan `Activate` untuk `Approved` yang tanggal mulainya sudah tiba; ringkasan sinkronisasi pada daftar dan detail lewat antarmuka | Ya, `TransitionAsync` (Serializable + advisory lock) | Controller, penjadwal |
| `EmployeeBenefitActivationSchedulerHostedService` | Baru | `…/BenefitManagement/Services/EmployeeBenefitActivationSchedulerHostedService.cs` | Putaran berkala; satu scope per putaran; memanggil `ActivateDueAsync` per enrollment | Tidak (layanan yang membuka) | Host |
| `EmployeeBenefitActivationSchedulerOptions` | Baru | `…/BenefitManagement/Services/EmployeeBenefitActivationSchedulerOptions.cs` | `Enabled`, `PollIntervalSeconds`, `MaxPerCycle`, `SystemActorUserId` | — | Penjadwal |
| `IEmployeeBenefitPatientCardSync` | Baru | `…/BenefitManagement/Services/IEmployeeBenefitPatientCardSync.cs` | Antarmuka milik HR; HR tidak mengenal kelas Patient | — | Layanan enrollment |
| `WorkforceBenefitOwnerResolver` | Diperbarui | `…/BenefitManagement/Services/WorkforceBenefitOwnerResolver.cs` | `GuestDoctor` → `OWNER_TYPE_NOT_ALLOWED`; memakai `WorkforceBenefitOwnerPolicy` | Tidak | Banyak modul |
| `WorkforceBenefitOwnerPolicy` | Diperbarui | `…/BenefitManagement/Constants/HrBenefitConstants.cs` | `AllowedUserTypes` = `Employee`, `PermanentDoctor` | — | Resolver, pencarian |
| `EmployeeBenefitEligibilityService` | Diperbarui | `…/BenefitManagement/Services/EmployeeBenefitEligibilityService.cs` | Pencarian menyaring jenis SDM dan `IsCancel`; pesan per keadaan (`FIN-DES-124`); method baru `DescribeBenefitStateAsync` (status benefit untuk tampilan) | Tidak | Registrasi, Patient |
| `EmployeeBenefitEnrollmentDtos` | Diperbarui | `…/BenefitManagement/DTOs/EmployeeBenefitEnrollmentDtos.cs` | `PatientCardSyncSummaryResponse` (baru); `EmployeeBenefitEnrollmentListResponse.PatientCardSyncStatus`; `EmployeeBenefitEnrollmentResponse.PatientCardSync`; `EmployeeBenefitEnrollmentPagedQuery.PatientCardSyncStatus` | — | — |
| `PatEmployeeBenefitCardSync` | Baru | `Areas/HealthServices/PatientManagement/MasterData/Models/PatEmployeeBenefitCardSync.cs` | Catatan hasil sinkronisasi per enrollment | — | Layanan sinkronisasi, validasi kunjungan |
| `PatEmployeeBenefitCardSyncConfiguration` | Baru | `Repositories/Configurations/HealthServices/PatientManagement/PatEmployeeBenefitCardSyncConfiguration.cs` | Index, unique, FK `Restrict`, check constraint | — | EF Core |
| `EmployeeBenefitCardSyncStatuses`, `EmployeeBenefitCardSyncReasonCodes` | Baru | `Areas/HealthServices/PatientManagement/MasterData/Enums/EmployeeBenefitCardSyncConstants.cs` | Konstanta string (pola konstanta string seperti `EmployeeBenefitEnrollmentStatuses`) | — | — |
| `EmployeeBenefitCardSyncService` | Baru | `…/PatientManagement/MasterData/Services/EmployeeBenefitCardSyncService.cs` | Implementasi antarmuka HR; pencocokan; pembuatan/pemakaian ulang kartu; catatan hasil; rekonsiliasi; deteksi pencabutan; penonaktifan saat batal | Ya, satu per enrollment | HR (lewat antarmuka), penjadwal, controller daftar kerja |
| `EmployeeBenefitCardSyncSchedulerHostedService` | Baru | `…/PatientManagement/MasterData/Services/EmployeeBenefitCardSyncSchedulerHostedService.cs` | Putaran rekonsiliasi | Tidak | Host |
| `EmployeeBenefitCardSyncSchedulerOptions` | Baru | `…/PatientManagement/MasterData/Services/EmployeeBenefitCardSyncSchedulerOptions.cs` | `Enabled`, `PollIntervalSeconds`, `MaxPerCycle`, `SystemActorUserId`, `ActivationCutoffUtc`, jeda ulang | — | Penjadwal |
| `InternalBenefitCardService` | Baru (ekstraksi) | `…/PatientManagement/MasterData/Services/InternalBenefitCardService.cs` | Logika yang kini privat di controller: penyedia `SYS-RS-BENEFIT`, kartu internal aktif pasien, pembuatan kartu `SELF` lewat `ResolveCardLinkAsync` | Ya (pembuatan kartu) atau ikut transaksi pemanggil | Controller kartu, layanan sinkronisasi |
| `EmployeeBenefitCardSyncController` | Baru | `…/PatientManagement/MasterData/Controllers/EmployeeBenefitCardSyncController.cs` | Daftar kerja Registrasi, hanya baca | Tidak | Frontend Registrasi |
| `EmployeeBenefitCardSyncDtos` | Baru | `…/PatientManagement/MasterData/DTOs/EmployeeBenefitCardSyncDtos.cs` | `EmployeeBenefitCardSyncPagedQuery`, `EmployeeBenefitCardSyncListResponse` | — | — |
| `PatientCompanyGuarantorController` | Diperbarui (legacy disentuh) | `…/PatientManagement/MasterData/Controllers/PatientCompanyGuarantorController.cs` | `EnsureInternalBenefitCard` memanggil `InternalBenefitCardService`; daftar kartu mengisi status benefit hidup (`FIN-DES-119`). Akses `DbContext` langsung yang sudah ada **tidak** dirapikan pada task ini (utang teknis) | Tidak berubah | Frontend |
| `PatientCompanyGuarantorDtos` | Diperbarui | `…/PatientManagement/MasterData/DTOs/PatientCompanyGuarantorDtos.cs` | `PatientCompanyGuarantorResponse` + `IsEmployeeBenefitGuarantor`, `EmployeeBenefitStatus` (objek, hanya kartu internal) | — | — |
| `RegistrationEmployeeBenefitLookupService` | Diperbarui | `Areas/HealthServices/RegistrationManagement/Services/RegistrationEmployeeBenefitLookupService.cs` | `ValidateCardForServiceAsync` versi dengan `patientId` dan `patientCompanyGuarantorId`; cek ulang identitas untuk kartu otomatis | Tidak | `PatientEncounterController`, `EncounterPaymentSourceService` |
| `PatientEncounterController` | Diperbarui (legacy disentuh) | `…/RegistrationManagement/Controllers/PatientEncounterController.cs` | `LoadValidPatientCompanyGuarantorAsync` meneruskan ID pasien dan ID kartu | Tidak berubah | — |
| `EncounterPaymentSourceService` | Diperbarui | `…/RegistrationManagement/Services/EncounterPaymentSourceService.cs` | Meneruskan ID pasien dan ID kartu ke validasi | Tidak berubah | Billing, Rawat Inap |
| `Program.cs` | Diperbarui | `Program.cs` | Registrasi `AddScoped` layanan baru, `IEmployeeBenefitPatientCardSync` → `EmployeeBenefitCardSyncService`, dua `Configure<Options>`, dua `AddHostedService` di blok hosted service yang sama dengan penjadwal Finance | — | — |

### V.7 Arsitektur folder

```text
Areas/Corporate/HumanResource/BenefitManagement/
├── Constants/HrBenefitConstants.cs                              Diperbarui (WorkforceBenefitOwnerPolicy)
├── Controllers/EmployeeBenefitEnrollmentController.cs           Diperbarui
├── DTOs/EmployeeBenefitEnrollmentDtos.cs                        Diperbarui
├── Models/TrxEmployeeBenefitEnrollment.cs                       Sudah ada — legacy Trx*, utang teknis, jangan ditiru
└── Services/
    ├── EmployeeBenefitEnrollmentService.cs                      Diperbarui
    ├── EmployeeBenefitEligibilityService.cs                     Diperbarui
    ├── WorkforceBenefitOwnerResolver.cs                         Diperbarui
    ├── IEmployeeBenefitPatientCardSync.cs                       Baru
    ├── EmployeeBenefitActivationSchedulerHostedService.cs       Baru
    └── EmployeeBenefitActivationSchedulerOptions.cs             Baru

Areas/HealthServices/PatientManagement/MasterData/
├── Controllers/
│   ├── PatientCompanyGuarantorController.cs                     Diperbarui — legacy: DbContext langsung, utang teknis
│   └── EmployeeBenefitCardSyncController.cs                     Baru
├── DTOs/
│   ├── PatientCompanyGuarantorDtos.cs                           Diperbarui
│   └── EmployeeBenefitCardSyncDtos.cs                           Baru
├── Enums/EmployeeBenefitCardSyncConstants.cs                    Baru
├── Models/PatEmployeeBenefitCardSync.cs                         Baru
└── Services/
    ├── InternalBenefitCardService.cs                            Baru (ekstraksi)
    ├── EmployeeBenefitCardSyncService.cs                        Baru
    ├── EmployeeBenefitCardSyncSchedulerHostedService.cs         Baru
    └── EmployeeBenefitCardSyncSchedulerOptions.cs               Baru

Areas/HealthServices/RegistrationManagement/
├── Controllers/PatientEncounterController.cs                    Diperbarui — legacy disentuh minimal
└── Services/
    ├── RegistrationEmployeeBenefitLookupService.cs              Diperbarui
    └── EncounterPaymentSourceService.cs                         Diperbarui

Repositories/
├── ApplicationDbContext.cs                                      Diperbarui (DbSet<PatEmployeeBenefitCardSync> PatEmployeeBenefitCardSyncs)
└── Configurations/HealthServices/PatientManagement/
    └── PatEmployeeBenefitCardSyncConfiguration.cs               Baru
    # Catatan: MstPatientCompanyGuarantorConfiguration dan PatNewbornBirthSequenceConfiguration ada di
    # Configurations/HealthServices/ (tanpa subfolder) — penyimpangan lama, tidak dipindah pada task ini.

Migrations/<timestamp>_AddPatEmployeeBenefitCardSync.cs          Baru (dibuat tim, bukan agen)

Tests/
└── <proyek test yang ditetapkan saat plan-module-delivery>      Baru — catatan: WorkforceBenefitOwnerAcceptanceTests
                                                                  saat ini tinggal di proyek PharmacyTests (penyimpangan lama)
```

### V.8 Algoritma pencocokan pasien (`FIN-DES-115`)

Berlaku untuk pemasangan otomatis saja. Jalur manual tetap `FIN-DEC-228`.

1. **Pemilik.** Resolver pemilik benefit harus menyatakan pemilik aktif dan berjenis yang diizinkan (karyawan atau
   dokter tetap). Kelayakan HR pada hari ini harus `OK` untuk hubungan `SELF`.
2. **Jenis tanda pengenal.** Hanya pasien dengan `IdentityType` `KTP` atau `NIK` (tanpa membedakan huruf besar kecil).
3. **NIK.** Angka saja pada kedua sisi: spasi, titik, dan tanda hubung dibuang (`FIN-GAP-011`). Tidak ada pencocokan
   sebagian.
4. **Tanggal lahir.** Tanggal kalender sama persis. Kosong di salah satu sisi → tidak cocok.
5. **Pasien kanonik.** Pasien yang sudah digabung ke pasien lain dibaca lewat pasien tujuannya; pasien terhapus atau
   nonaktif tidak dihitung.
6. **Jumlah.** Nol pasien → `WAITING_PATIENT`. Lebih dari satu → `ON_HOLD` (`MULTIPLE_MATCH`). Tepat satu → lanjut.
7. **Kartu internal yang sudah ada pada pasien itu** (`FIN-DEC-251`):
   - kartu aktif milik pemilik yang sama dan `SELF` → **pakai ulang**, `SYNCED`;
   - kartu aktif milik pemilik lain → `ON_HOLD` (`OTHER_INTERNAL_CARD_EXISTS`);
   - kartu aktif tanpa tautan HR → `ON_HOLD` (`LEGACY_UNLINKED_CARD`).
8. **Buat kartu** lewat `InternalBenefitCardService.CreateSelfCardAsync`, yang tetap melewati `ResolveCardLinkAsync`
   (kelayakan, NIK `FIN-DEC-228`, kode hubungan dari HR). Isi kartu sama dengan jalur `internal-benefit-card`:
   tanggal berlaku kosong, `IsEligible = true`, `IsNeedGuaranteeLetter = false`, `IsNeedEmployeeVerification = false`,
   `IsPrimary = true` **hanya bila** pasien belum punya kartu utama aktif. Tambahan: `LastEligibilityReferenceNumber`
   diisi nomor enrollment (kolom yang sudah ada) agar tab menampilkan nomor referensi benefit.
9. **Kunci.** Kunci advisory per enrollment dan per pasien di dalam transaksi, sehingga dua proses (penjadwal dan klik
   HRD) tidak membuat dua kartu.

Contoh: Rendy (KTP `3201 0001 0001 0001` di data pasien, lahir 5 Mei 1990) cocok dengan NIK HR `3201000100010001`
lahir 5 Mei 1990 karena spasi dibuang. Pasien yang sama dengan jenis ID "SIM" → `WAITING_PATIENT`
(`IDENTITY_TYPE_NOT_ALLOWED`).

### V.9 Status catatan hasil sinkronisasi dan jadwal ulang (`FIN-DES-116`)

| Status | Arti bagi petugas | Diulang otomatis | Alasan yang mungkin |
|---|---|---|---|
| `SYNCED` | Kartu terpasang atau dipakai ulang | Tidak | — |
| `WAITING_PATIENT` | Belum ada pasien yang terbukti sama | Ya, sekali sehari (bawaan) | `NO_MATCH`, `IDENTITY_TYPE_NOT_ALLOWED`, `IDENTITY_DATA_INCOMPLETE` |
| `ON_HOLD` | Ditahan untuk ditinjau Registrasi | **Tidak** (hanya Sinkronkan ulang) | `MULTIPLE_MATCH`, `OTHER_INTERNAL_CARD_EXISTS`, `LEGACY_UNLINKED_CARD` |
| `FAILED_RETRYABLE` | Gagal sementara | Ya, dengan jeda bertambah: 15 menit, 1 jam, 6 jam, lalu 24 jam (bawaan) | `HR_UNAVAILABLE`, `INTERNAL_GUARANTOR_UNAVAILABLE`, `CARD_VALIDATION_REJECTED`, `UNEXPECTED_ERROR` |
| `REVOKED` | Kartu dicabut Registrasi; tidak dipasang ulang otomatis | **Tidak** (hanya Sinkronkan ulang) | `CARD_REVOKED` |

`CARD_VALIDATION_REJECTED` dipakai bila `ResolveCardLinkAsync` menolak padahal pencocokan lolos (misalnya kelayakan
berubah di antara dua langkah); pesannya disimpan sebagai kode, bukan teks berisi data pribadi.

Kode alasan tidak pernah memuat nama, nomor rekam medis, atau NIK (`FIN-DEC-255`).

### V.10 Status model dan dampak migration

| Model | Status | Perubahan | Dampak migration |
|---|---|---|---|
| `PatEmployeeBenefitCardSync` | **Baru** | Seluruh kolom (kamus data bagian 12) | Satu migration aditif |
| `TrxEmployeeBenefitEnrollment` | Sudah ada | Tidak ada kolom baru; status `Active` dicapai dari `Approved` lewat Setujui atau penjadwal | Tidak ada |
| `MstPatientCompanyGuarantor` | Sudah ada | Tidak ada kolom baru; `LastEligibilityReferenceNumber` (sudah ada) diisi nomor enrollment untuk kartu otomatis | Tidak ada |
| `MstPatient`, `MstCompanyGuarantor`, `RegPatientEncounterGuarantor`, `MstWorkforceProfile` | Sudah ada | Tidak berubah | Tidak ada |

### V.11 Rencana migration

| Urutan | Nama | Isi | Tanpa mematikan layanan | Pengisian data lama | Langkah mundur |
|---:|---|---|:---:|---|---|
| 1 | `AddPatEmployeeBenefitCardSync` | Tabel baru, index, unique terfilter, FK `Restrict` ke enrollment, profil SDM, pasien, kartu; check constraint status | Ya (aditif, tanpa mengunci tabel yang ada) | **Tidak ada.** Enrollment lama tidak disapu (`FIN-DES-125`) | `Down` menghapus tabel; aman selama penjadwal sinkronisasi mati dan belum ada kartu yang bergantung pada catatan (kartu yang terlanjur dibuat tetap sah sebagai kartu internal biasa) |

Migration dibuat dan dijalankan oleh tim pengembang. Agen tidak membuat maupun menjalankan migration.

**Urutan rilis yang aman.** (1) migration; (2) kode dengan kedua penjadwal `Enabled = false`; (3) pemilik HR
menyelesaikan `R-1` (data dokter tamu); (4) admin memberi izin baru lewat Akses Role; (5) nyalakan penjadwal aktivasi;
(6) isi `ActivationCutoffUtc` lalu nyalakan penjadwal sinkronisasi. Mundur: matikan penjadwal; Setujui tetap
mengaktifkan dan kartu yang sudah terpasang tetap sah.

### V.12 Rencana data master dan konfigurasi awal

| Master / konfigurasi | Isi minimum | Sumber nilai |
|---|---|---|
| Penjamin internal `SYS-RS-BENEFIT` | Satu baris `IsEmployeeBenefitGuarantor = true`, aktif, tanpa batas kontrak | Sudah ada atau disiapkan otomatis oleh `InternalBenefitCardService` (perilaku yang sudah ada) |
| Izin baru | `EmployeeBenefitEnrollment : SyncPatientCard`, `EmployeeBenefitCardSync : Read` | Diturunkan otomatis dari atribut oleh `PermissionRegistryDescriptor` dan `AccessMenuSeeder`; **dicentang admin** pada Akses Role |
| `HumanResource:EmployeeBenefitActivationScheduler` | `Enabled=false`, `PollIntervalSeconds=3600`, `MaxPerCycle=100`, `SystemActorUserId=<akun layanan>` | `CONFIGURABLE_DEFAULT`; akun layanan ditetapkan pemilik |
| `PatientManagement:EmployeeBenefitCardSyncScheduler` | `Enabled=false`, `PollIntervalSeconds=900`, `MaxPerCycle=50`, `SystemActorUserId`, `ActivationCutoffUtc` (wajib bila `Enabled`), `RetryDelaysMinutes=[15,60,360,1440]`, `WaitingPatientRecheckHours=24` | `CONFIGURABLE_DEFAULT` |

Tidak ada master baru. Status dan kode alasan adalah konstanta kode, bukan master yang dapat diubah, karena maknanya
dipakai aturan bisnis.

### V.13 Keamanan, privasi, dan pencatatan

- Log dan audit hanya memuat `EnrollmentId`, `SyncId`, status, kode alasan, aktor. **Tidak** memuat NIK, nama, tanggal
  lahir, atau nomor rekam medis (`QBE-LOG-001`).
- Daftar kerja Registrasi dan ringkasan HRD tidak memuat identitas pasien kandidat (`FIN-DEC-255`).
- Semua penolakan identitas gagal tertutup: bila HR tidak dapat dibaca, kartu tidak dipasang dan kunjungan tidak lolos
  validasi kartu (perilaku sekarang dipertahankan).

### V.14 Strategi test

| Lapisan | Yang diuji | Catatan |
|---|---|---|
| Unit/integration xUnit (SQLite atau provider uji yang sudah dipakai proyek) | Ajukan atomik, Setujui+aktif, aktivasi gagal → tetap Submitted, Activate masa depan ditolak, penjadwal melewati periode lewat, dokter tamu ditolak, pencocokan (8 kasus V.8), lima status, pencabutan, batal, cek ulang kunjungan | Dua test dokter tamu yang ada (`WorkforceBenefitOwnerAcceptanceTests.cs:150`, `:240`) harus lulus kembali |
| Konkurensi | Dua Setujui bersamaan; penjadwal dan Sinkronkan ulang bersamaan → satu kartu | Butuh PostgreSQL untuk advisory lock; di SQLite kunci dilewati, sehingga diuji di lingkungan staging |
| Lintas modul | Resolver dipakai Enrollment, Registrasi, Billing split, Finance AR | Jalankan suite yang sudah ada untuk keempatnya |
| Frontend `node:test` | Label tombol, payload modal internal, galat berupa string | Test `employee-benefit-enrollment-create-form.test.mjs:230` diperbarui |

### V.15 Yang sengaja tidak dibuat

| Yang ditolak | Alasan |
|---|---|
| Kolom `WorkforceProfileId` pada `MstPatient` | Tautan disimpan per kartu; pasien bukan milik HR, dan satu pasien bisa terkait lebih dari satu pemilik (tanggungan) |
| Kolom status sinkronisasi pada `MstPatientCompanyGuarantor` | Kartu manual dan kartu lama akan membawa kolom yang tidak bermakna; catatan terpisah unik per enrollment lebih jelas |
| Tabel outbox / event bus | Catatan hasil yang unik per enrollment ditambah rekonsiliasi sudah tahan restart dan idempoten |
| Status enrollment `Expired` yang diisi sistem | `FIN-DEC-242`; pemakaian plafon hanya menerima `Active` |
| Master penjamin baru per enrollment | `FIN-DEC-236` |
| Kartu keluarga otomatis | `FIN-DEC-241` (`LATER SLICE`) |
| Endpoint yang mengubah 422 menjadi 200 | Larangan pemilik |
| Pemanggilan Create lalu Submit dari Frontend | `FIN-DEC-243` |
| Merapikan akses `DbContext` langsung di `PatientCompanyGuarantorController` | Di luar scope; menjadi task tersendiri dengan persetujuan arsitek backend |


---

## W. Amandemen 9 November 2026 (Revisi 23) — Penampung Data PO/GR dari BLM

```yaml
last_changed_in: Revisi 23 putaran 2 (9 November 2026)
status: approved   # 2026-11-09, pemilik (pengguna sesi), termasuk FIN-DES-141
scope: Entity penampung, identitas BLM, snapshot konversi satuan per produk, perhitungan penerimaan sah dan status PO,
  penjaga dokumen BLM di layanan GR, field tambahan DTO, dan tampilan kemajuan item. Integrasi (penerima kiriman,
  autentikasi server-ke-server, pengolah) DITUNDA.
input_revision: 00-interview-decisions.md (FIN-DEC-258..278, FIN-OQ-130..144; pass 9 November 2026)
input_hash: lihat blueprint-manifest.md (input_hashes_revision_23)
backend_commit_sha: 8fb11705   # branch Yasmina; working tree berisi perubahan sesi ini yang belum di-commit
frontend_commit_sha: f0a756bf  # branch yasmina; idem
blm_source_sha: 08e8a9ae       # PurchasingSystemDeveloper, hanya dibaca
requirement_readiness: NOT_ASSESSED   # requirement-completeness-gate tidak dijalankan; lihat W.13
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN
domain_architecture_reason: >
  Bukan kemampuan klinis dan tidak menyentuh billing pasien. Tabel PO/GR dimiliki Finance Purchasing (prefix Fin,
  registry ACTIVE), supplier milik Administrator Master Data, dan BLM adalah sistem luar yang hanya dirujuk lewat
  identitas eksternal dan snapshot.
```

**Riwayat putaran.** Putaran 1 (9 November 2026) mengusulkan tabel pemetaan satuan dengan faktor konversi dan kolom
jumlah sah untuk semua GR. Putaran 2 menerapkan keputusan pemilik `FIN-DEC-273`..`278`: tabel pemetaan produk tidak
dibuat, **faktor konversi diambil dari BLM per produk dan disimpan sebagai snapshot di setiap baris**, tabel pemetaan
satuan **dihapus**, dokumen lama tidak disentuh, dan perhitungan status PO BLM memakai jumlah sah yang sudah dinormalisasi.

### W.1 Ringkasan untuk pembaca umum

BLM akan mengirim PO dan Penerimaan Barang (GR) ke Quilvian. Sebelum jalur kirimnya dibangun, Quilvian menyiapkan
tempat menyimpannya dengan benar:

1. **Penanda sumber** pada PO dan GR: `QUILVIAN` (dibuat di sini) atau `BLM`. Dokumen lama otomatis `QUILVIAN` dan
   tetap dihitung dengan aturan lama.
2. **Identitas BLM** pada PO, item PO, GR, dan item GR, supaya kiriman yang sama tidak membuat dokumen ganda dan setiap
   baris GR menempel ke item PO yang benar.
3. **Snapshot produk dan satuan** dari BLM pada setiap item: kode produk, satuan asli, isi per satuan, dan satuan dasar.
4. **Kondisi barang** pada setiap baris GR BLM (Baik, Rusak, Menunggu Pemeriksaan) dan jumlah **diterima sah**.
5. **Kotak masuk**, **pemetaan supplier**, **catatan konflik**, dan **catatan pembatalan eksternal**.
6. **Penghitung penerimaan** yang menormalkan semua kuantitas BLM ke satuan dasar produk sebelum menentukan status PO.

**Contoh (dari keputusan pemilik).** PO BLM memesan **1 BOX** produk A. Menurut BLM, 1 BOX produk A berisi 12 PCS, dan
PCS adalah satuan dasar produk A.

| Kejadian | Dipesan (satuan dasar) | Diterima sah (satuan dasar) | Sisa | Status PO |
|---|---:|---:|---:|---|
| PO diterapkan | 12 PCS | 0 | 12 | `APPROVED` |
| GR-1: 6 PCS, kondisi Baik | 12 | 6 | 6 | `PARTIALLY_RECEIVED` |
| GR-2: 6 PCS, kondisi Baik | 12 | 12 | 0 | `FULLY_RECEIVED` |
| Bila GR-2 ternyata 4 Baik + 2 Menunggu Pemeriksaan | 12 | 10 | 2 | `PARTIALLY_RECEIVED` |
| Bila kiriman GR-2 tidak membawa isi per satuan | 12 | 6 (GR-2 tidak diterapkan) | 6 | `PARTIALLY_RECEIVED`, konflik `CONVERSION_UNRESOLVED` |

**Yang tidak dibuat di amandemen ini:** endpoint penerima kiriman, autentikasi, pengolah kiriman, layar pemetaan,
layar konflik, Monitoring Sinkronisasi, gerbang penerimaan penuh di Tukar Faktur, dan alokasi invoice multi-GR.

### W.2 Fakta source yang menjadi dasar desain (`VERIFIED`, bacaan statis)

| No | Fakta | Bukti | Akibat pada desain |
|---|---|---|---|
| F1 | V2 **tidak punya master produk maupun master satuan Purchasing**. Item PO menyimpan teks `ProductCategory`, `ProductName`, `Unit` | `FinPurchaseOrderItem.cs` | Tanpa tabel pemetaan produk (`FIN-DES-135`, disetujui `FIN-DEC-274`) |
| F2 | Supplier V2 adalah `MstSupplier` milik Administrator. Supplier BLM diisi dari API AdMedika dengan identitas BLM sendiri | `MstSupplier.cs`; BLM `ApiController.CreateSupplierApi` | Supplier tetap dipetakan (`FIN-DES-133`) |
| F3 | BLM `MstProductConversion` = (`ProductId`, `ToMeasurementId` [contoh BOX, BOX200], `QuantityPerUnit` ["isi per box"], `Status`). Satuan dasar produk adalah `MstProduct.MeasurementId`. Item PO BLM menyimpan satuan sebagai teks `Measurement`, item GR sebagai teks `Measure`, dan keduanya bisa berbeda | BLM `Areas/MasterData/Models/MstProductConversion.cs`, `MstProduct.cs`, `MstMeasurement.cs` (dibaca lewat API GitHub, SHA `08e8a9ae`) | Normalisasi ke **satuan dasar produk** dengan isi per satuan yang disalin per baris (`FIN-DES-131`, `FIN-DES-134`) |
| F4 | Kondisi barang BLM berupa teks `Remarks` per baris GR: "Good Condition, Damage & Pending Inspection" | BLM `WrhReceiveOrderItem.Remarks` | Kondisi per baris GR |
| F5 | ID dokumen, item, dan produk BLM bertipe `Guid` | Model BLM | Kolom identitas eksternal `uuid` |
| F6 | `FinPurchaseOrder` mewajibkan `SupplierId`, `RequestedByUserId`, `ApprovalTier` ∈ {`TIER_1`,`TIER_2`}. `PONumber` dan `GRNumber` unik global | Konfigurasi PO/GR | `FIN-DES-129`, `FIN-DES-130` |
| F7 | Aplikasi **tidak** menjalankan `Database.Migrate()` saat start | Pencarian `Migrate(` di luar `Migrations/` | `FIN-OQ-142` ditutup; rilis satu paket (`FIN-DES-138`, disetujui `FIN-DEC-273`) |
| F8 | Pola kotak keluar dan peta konfigurasi sudah ada (`FinAccountingEventOutbox`, `FinSubledgerControlAccountMap`) | `AccountingIntegration/Models/` | Kotak masuk dan pemetaan supplier meniru pola ini |
| F9 | `FinanceGoodsReceiptService.RecomputePurchaseOrderStatus` membandingkan **total** dipesan dengan **total** diterima untuk seluruh item. Untuk GR lokal ini setara dengan pemeriksaan per item karena `CreateAsync`/`UpdateAsync` menolak penerimaan melebihi pesanan per item | `FinanceGoodsReceiptService.cs` baris ±438–460, ±131, ±354 | Untuk dokumen BLM, total satuan dasar lintas produk tidak bermakna; status BLM diperiksa **per item** (`FIN-DES-142`) |
| F10 | `ReceivedQuantity` dipakai oleh `CreateAsync`, `UpdateAsync`, `CancelAsync` (penjumlahan per item), `FinancePurchasingDocumentTrailService` (`ItemProgress`), dan `PurchasingInvoiceAllocationPlanner` (sisa yang boleh ditagih) | Pencarian `ReceivedQuantity` di `Purchasing/` | Arti kolom ini **tidak diubah** untuk dokumen lama; dokumen BLM memakai kolom satuan dasar (`FIN-DES-140`) |
| F11 | Registry: Finance, prefix `Fin`, `ACTIVE`; folder `Purchasing/` sudah memuat model PO/GR | Registry | Tabel baru prefix `Fin` di folder yang sama |

### W.3 Keputusan desain

| ID | Keputusan | Alasan | Alternatif yang ditolak |
|---|---|---|---|
| `FIN-DES-127` | Semua tabel baru memakai prefix `Fin` di `Areas/Corporate/FinanceManagement/Purchasing/` | F11 | Folder subdomain baru; prefix `Mst` untuk pemetaan |
| `FIN-DES-128` | `SourceSystem` (`QUILVIAN` bawaan, `BLM`) pada **header** PO dan GR; check: `BLM` ⇔ identitas eksternal header terisi | Item mengikuti header | `SourceSystem` per item; boolean `IsFromBlm` |
| `FIN-DES-129` | `PONumber`/`GRNumber` tetap unik global; nomor BLM disimpan apa adanya; tabrakan → konflik `NUMBER_COLLISION`, kiriman tidak diterapkan | Pencarian lewat nomor tidak boleh ambigu | Unik gabungan; akhiran pada nomor BLM |
| `FIN-DES-130` | `ApprovalTier = EXTERNAL` untuk PO BLM (check diperluas), `RequestedByUserId = Guid.Empty`, `ApprovedAt` = waktu persetujuan BLM | Persetujuan terjadi di BLM | Memaksa `TIER_1` |
| `FIN-DES-131` | **Baris GR BLM** menyimpan: identitas baris BLM, kondisi (`GOOD`, `DAMAGED`, `PENDING_INSPECTION`), kuantitas asli (`SourceQuantity`) dalam satuan asli (`SourceUomCode`), isi per satuan dalam satuan dasar (`QuantityPerBaseUnit`), kode satuan dasar (`BaseUomCode`), kuantitas fisik dalam satuan dasar (`BaseQuantity` = `SourceQuantity` × `QuantityPerBaseUnit`), dan jumlah sah dalam satuan dasar (`AcceptedBaseQuantity`). **Baris GR lama membiarkan semua kolom itu kosong** (check "semua atau tidak sama sekali") dan tetap memakai aturan lama | Keputusan pemilik `FIN-DEC-276`, `277`: snapshot konversi, normalisasi, jumlah sah, dokumen lama tidak diubah. Menyimpan isi per satuan per baris menjaga hitungan historis walau master BLM berubah | Putaran 1: `ConditionCode`/`AcceptedQuantity` wajib untuk semua baris dengan backfill dokumen lama (mengubah dokumen lama tanpa dasar kondisi yang sebenarnya) |
| `FIN-DES-132` | Kotak masuk `FinPurchasingInboundMessage` menyimpan setiap kiriman dan sekaligus menjadi riwayat sinkronisasi; unik (`SourceSystem`, `EventId`) + `PayloadHash` | Pola kotak keluar Accounting | Tabel riwayat terpisah |
| `FIN-DES-133` | Pemetaan supplier `FinPurchasingSupplierMap`: satu pemetaan aktif per supplier BLM → satu `MstSupplier` | F2 | Kolom BLM di `MstSupplier` |
| `FIN-DES-134` | **Tabel pemetaan satuan dihapus.** Isi per satuan diambil dari BLM per produk (`MstProductConversion.QuantityPerUnit`; satuan dasar = faktor 1) dan dikirim BLM pada setiap item PO dan GR, lalu disalin ke baris. **Tidak ada nilai bawaan 1** bila data konversi tidak ada atau tidak sah | `FIN-DEC-276`: wajib konversi per produk dari BLM, dilarang faktor bawaan 1. Tabel pemetaan lokal akan menjadi sumber angka kedua yang bisa berselisih dengan BLM | Putaran 1: `FinPurchasingUomMap` dengan faktor yang dipelihara di Quilvian |
| `FIN-DES-135` | Tabel pemetaan produk **tidak dibuat**; item PO menyimpan `ExternalProductId`, `ExternalProductCode`, dan snapshot nama, kategori, satuan, kuantitas | **Disetujui pemilik** (`FIN-DEC-274`) | Tabel `FinPurchasingProductMap` |
| `FIN-DES-136` | Konflik `FinPurchasingSyncConflict`: `GR_CANCELLED_WITH_DEPENDENTS`, `PO_CANCELLED_WITH_DEPENDENTS`, `NUMBER_COLLISION`, `PAYLOAD_MISMATCH`, **`CONVERSION_UNRESOLVED`** (baru putaran 2). Satu konflik terbuka per (kiriman, jenis); penyelesaian memakai kode `FIN-DEC-264` | `FIN-DEC-264`; `FIN-DEC-276` ("ditandai sebagai masalah sinkronisasi") | Status di kotak masuk saja |
| `FIN-DES-137` | `FinPurchasingExternalCancellation` = audit pembatalan lintas sistem sekaligus antrean permintaan batal | Tidak ada permintaan batal yang hilang | Kotak keluar generik |
| `FIN-DES-138` | Model, konfigurasi, migration beserta `ModelSnapshot`, perubahan service, DTO, dan Frontend dirilis **satu paket**. Urutan deployment: **database dulu, lalu aplikasi** | **Disetujui pemilik** (`FIN-DEC-273`); F7 | Model lebih dulu, migration belakangan |
| `FIN-DES-139` | **Tanpa endpoint baru.** Respons yang ada mendapat field **tambahan** yang boleh kosong (W.6); endpoint tulis GR menolak dokumen BLM (`FIN-DES-141`). Layar: kolom tambahan di panel kemajuan item hanya untuk PO BLM | `FIN-DEC-273` mencakup DTO dan Frontend dalam satu paket; field tambahan tidak memecah klien lama | Putaran 1: nol perubahan DTO (data BLM tidak akan terlihat sama sekali) |
| `FIN-DES-140` | `ReceivedQuantity` dan `Quantity` (numeric 18,2) **tidak diubah arti maupun presisinya**. Untuk baris BLM: `FinGoodsReceiptItem.ReceivedQuantity` diisi jumlah **sah** dalam satuan PO, dibulatkan 2 desimal **hanya untuk tampilan dan kompatibilitas**. Seluruh perhitungan dokumen BLM (status, kemajuan, gerbang, alokasi invoice nanti) memakai kolom satuan dasar presisi 6 desimal | Melebarkan presisi kolom lama mengubah tampilan dokumen lama dan menyentuh tabel lama. Pembulatan awal dilarang `FIN-DEC-276`, jadi angka bulat hanya untuk tampilan | Melebarkan `ReceivedQuantity` ke (18,6); menyimpan jumlah fisik di `ReceivedQuantity` (alokasi invoice akan menagih barang rusak) |
| `FIN-DES-141` | `FinanceGoodsReceiptService.CreateAsync`, `UpdateAsync`, dan `CancelAsync` **menolak** dokumen BLM dengan `409` (`PURCHASING_EXTERNAL_DOCUMENT`): GR BLM dibuat, dikoreksi, dan dibatalkan oleh BLM lalu diterapkan pengolah kiriman. Untuk dokumen lama, ketiganya **tidak berubah** | `FIN-DEC-265`: Quilvian tidak boleh membuat/mengubah PO/GR BLM secara lokal; pembatalan lewat BLM (`FIN-DEC-262`). Normalisasi yang diminta untuk `CreateAsync`/`UpdateAsync`/`CancelAsync` (`FIN-DEC-277`) dipenuhi oleh penghitung bersama (`FIN-DES-142`) yang dipakai pengolah kiriman saat menerapkan GR baru, koreksi, dan pembatalan dari BLM | Menormalkan di `CreateAsync` untuk GR BLM yang dibuat lokal (bertentangan dengan `FIN-DEC-265`) |
| `FIN-DES-142` | Penghitung baru `PurchasingReceiptQuantityCalculator` (kelas tanpa akses database) menghitung per item PO BLM: dipesan, fisik, sah, menunggu periksa, rusak, sisa (semua satuan dasar), dan status `APPROVED`/`PARTIALLY_RECEIVED`/`FULLY_RECEIVED`. `FULLY_RECEIVED` **hanya** bila **setiap** item sah ≥ dipesan **dan** tidak ada baris yang konversinya tidak pasti. `RecomputePurchaseOrderStatus` memanggilnya untuk PO BLM dan tetap memakai rumus lama untuk PO lama | `FIN-DEC-268`, `276`, `277`; F9 | Menjumlah satuan dasar lintas produk (rumus lama untuk BLM) |

### W.4 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai slice ini | Dibuat ulang? |
|---|---|---|---|
| PO, item PO, GR, item GR | Finance Purchasing | Ya, **Diperbarui** | Tidak |
| Supplier (`MstSupplier`) | Administrator Master Data | Dirujuk FK dari pemetaan | **Tidak** |
| Produk, satuan, dan konversi satuan | BLM (`MstProduct`, `MstMeasurement`, `MstProductConversion`) | Hanya identitas dan **snapshot per transaksi** | Tidak; tidak ada master produk/satuan Purchasing di V2 |
| Master obat dan konversi satuan Health Services | Health Services | **Tidak disentuh** (`FIN-DEC-274`) | Tidak |
| Kotak masuk, pemetaan supplier, konflik, pembatalan eksternal | Finance Purchasing | Ya, **Baru** | — |
| Tukar Faktur, Purchasing Invoice, utang supplier | Finance Purchasing / AP | Dirujuk konflik tanpa FK | Tidak |
| Data PO/GR asli | BLM | Disalin lewat kiriman | Quilvian menyimpan salinan; BLM sumber utama |

### W.5 Class diagram

**Dokumen PO/GR yang diperbarui**

```mermaid
classDiagram
    class FinPurchaseOrder {
        +Guid Id
        +string PONumber
        +string SourceSystem «baru»
        +Guid? ExternalPurchaseOrderId «baru»
        +DateTimeOffset? ExternalUpdatedAt «baru»
        +DateTimeOffset? LastSyncedAt «baru»
        +string ApprovalTier «nilai EXTERNAL»
    }
    class FinPurchaseOrderItem {
        +Guid Id
        +decimal Quantity
        +string Unit
        +Guid? ExternalPurchaseOrderItemId «baru»
        +Guid? ExternalProductId «baru»
        +string? ExternalProductCode «baru»
        +string? SourceUomCode «baru»
        +decimal? QuantityPerBaseUnit «baru»
        +string? BaseUomCode «baru»
        +decimal? BaseQuantity «baru»
    }
    class FinGoodsReceipt {
        +Guid Id
        +string GRNumber
        +string SourceSystem «baru»
        +Guid? ExternalReceiveOrderId «baru»
        +DateTimeOffset? ExternalUpdatedAt «baru»
        +DateTimeOffset? LastSyncedAt «baru»
    }
    class FinGoodsReceiptItem {
        +Guid Id
        +decimal ReceivedQuantity
        +Guid? ExternalReceiveOrderItemId «baru»
        +string? ConditionCode «baru»
        +decimal? SourceQuantity «baru»
        +string? SourceUomCode «baru»
        +decimal? QuantityPerBaseUnit «baru»
        +string? BaseUomCode «baru»
        +decimal? BaseQuantity «baru»
        +decimal? AcceptedBaseQuantity «baru»
    }
    class PurchasingReceiptQuantityCalculator {
        «baru, tanpa database»
        +Calculate(po, items, grItems) ReceiptProgress
    }
    FinPurchaseOrder "1" --> "*" FinPurchaseOrderItem
    FinPurchaseOrder "1" --> "*" FinGoodsReceipt
    FinGoodsReceipt "1" --> "*" FinGoodsReceiptItem
    FinPurchaseOrderItem "1" --> "*" FinGoodsReceiptItem
    PurchasingReceiptQuantityCalculator ..> FinPurchaseOrderItem : membaca
    PurchasingReceiptQuantityCalculator ..> FinGoodsReceiptItem : membaca
```

**Penampung, pemetaan supplier, konflik, dan pembatalan (baru)**

```mermaid
classDiagram
    class FinPurchasingInboundMessage {
        +Guid Id
        +string SourceSystem
        +string EventId
        +string EventType
        +string DocumentType
        +Guid ExternalDocumentId
        +string PayloadJson
        +string PayloadHash
        +string ProcessingStatus
        +Guid? AppliedPurchaseOrderId
        +Guid? AppliedGoodsReceiptId
    }
    class FinPurchasingSupplierMap {
        +Guid Id
        +string SourceSystem
        +Guid ExternalSupplierId
        +Guid SupplierId
        +bool IsActive
    }
    class FinPurchasingSyncConflict {
        +Guid Id
        +Guid InboundMessageId
        +string ConflictType
        +string Status
        +string? ResolutionCode
    }
    class FinPurchasingExternalCancellation {
        +Guid Id
        +string Direction
        +string DocumentType
        +Guid ExternalDocumentId
        +string CategoryCode
        +string Reason
        +string Status
    }
    class MstSupplier
    class FinPurchaseOrder
    class FinGoodsReceipt
    FinPurchasingSupplierMap "*" --> "1" MstSupplier
    FinPurchasingInboundMessage "*" --> "0..1" FinPurchaseOrder : diterapkan ke
    FinPurchasingInboundMessage "*" --> "0..1" FinGoodsReceipt : diterapkan ke
    FinPurchasingSyncConflict "*" --> "1" FinPurchasingInboundMessage
    FinPurchasingSyncConflict "*" --> "0..1" FinPurchaseOrder
    FinPurchasingSyncConflict "*" --> "0..1" FinGoodsReceipt
    FinPurchasingExternalCancellation "*" --> "0..1" FinPurchaseOrder
    FinPurchasingExternalCancellation "*" --> "0..1" FinGoodsReceipt
    FinPurchasingExternalCancellation "*" --> "0..1" FinPurchasingInboundMessage : pemberitahuan BLM
```

### W.6 Penjelasan setiap class

Kolom lengkap ada di `data/data-dictionary.md` bagian 13.

| Class | Status | Lokasi file | Peran | Catatan |
|---|---|---|---|---|
| `FinPurchaseOrder` (+ `FinPurchasingSourceSystems`) | Diperbarui | `Areas/Corporate/FinanceManagement/Purchasing/Models/FinPurchaseOrder.cs` | Header PO | Empat kolom baru; check tier diperluas |
| `FinPurchaseOrderItem` | Diperbarui | `.../Purchasing/Models/FinPurchaseOrderItem.cs` | Item PO | Tujuh kolom baru; check "semua atau tidak sama sekali" |
| `FinGoodsReceipt` | Diperbarui | `.../Purchasing/Models/FinGoodsReceipt.cs` | Header GR | Empat kolom baru |
| `FinGoodsReceiptItem` (+ `FinGoodsReceiptConditionCodes`) | Diperbarui | `.../Purchasing/Models/FinGoodsReceiptItem.cs` | Item GR | Delapan kolom baru; check "semua atau tidak sama sekali" |
| Empat konfigurasi PO/GR | Diperbarui | `Repositories/Configurations/Corporate/FinanceManagement/Purchasing/Fin{PurchaseOrder,PurchaseOrderItem,GoodsReceipt,GoodsReceiptItem}Configuration.cs` | Konfigurasi EF | Check, index unik terfilter, presisi `(18, 6)` untuk kolom satuan dasar |
| `FinPurchasingInboundMessage` | Baru | `.../Purchasing/Models/FinPurchasingInboundMessage.cs` | Kotak masuk dan riwayat | `EventType` tidak dibatasi check (menunggu `FIN-OQ-141`) |
| `FinPurchasingSupplierMap` | Baru | `.../Purchasing/Models/FinPurchasingSupplierMap.cs` | Pemetaan supplier | FK `MstSupplier` `Restrict` |
| `FinPurchasingSyncConflict` | Baru | `.../Purchasing/Models/FinPurchasingSyncConflict.cs` | Konflik | Dokumen turunan tanpa FK |
| `FinPurchasingExternalCancellation` | Baru | `.../Purchasing/Models/FinPurchasingExternalCancellation.cs` | Audit dan antrean batal | — |
| Empat konfigurasi tabel baru | Baru | `Repositories/Configurations/Corporate/FinanceManagement/Purchasing/<Nama>Configuration.cs` | Konfigurasi EF | — |
| `ApplicationDbContext` | Diperbarui | `Repositories/ApplicationDbContext.cs` | Empat `DbSet` baru | `FinPurchasingInboundMessages`, `FinPurchasingSupplierMaps`, `FinPurchasingSyncConflicts`, `FinPurchasingExternalCancellations` |
| `PurchasingReceiptQuantityCalculator` | Baru | `.../Purchasing/Services/PurchasingReceiptQuantityCalculator.cs` | Hitung kemajuan dan status PO BLM (`FIN-DES-142`) | Kelas tanpa database, tanpa transaksi. Dipakai `FinanceGoodsReceiptService`, `FinancePurchasingDocumentTrailService`, dan pengolah kiriman nanti. Didaftarkan `AddScoped` atau dipakai sebagai kelas statis (pilihan implementasi) |
| `FinanceGoodsReceiptService` | Diperbarui | `.../Purchasing/Services/FinanceGoodsReceiptService.cs` | `CreateAsync`, `UpdateAsync`, `CancelAsync`: tolak dokumen BLM (`FIN-DES-141`). `RecomputePurchaseOrderStatus`: cabang BLM memakai penghitung; cabang lama tidak berubah | Transaksi yang ada tidak berubah |
| `FinancePurchasingDocumentTrailService` | Diperbarui | `.../Purchasing/Services/FinancePurchasingDocumentTrailService.cs` | `ItemProgress` untuk PO BLM diisi dari penghitung | Untuk PO lama tetap rumus lama |
| `PurchasingInvoiceAllocationPlanner` | **Tidak diubah** di slice ini | `.../Purchasing/Services/PurchasingInvoiceAllocationPlanner.cs` | Memakai `ReceivedQuantity`; untuk baris BLM berisi jumlah sah (`FIN-DES-140`) | Alokasi multi-GR BLM yang presisi memakai satuan dasar, dirancang di slice multi-GR (`FIN-DEC-269`) |
| `PurchasingTrailItemProgress` | Diperbarui | `.../Purchasing/Dtos/FinancePurchasingDocumentTrailDtos.cs` | Tambahan: `SourceSystem`, `BaseUomCode`, `OrderedBaseQuantity`, `PhysicalBaseQuantity`, `AcceptedBaseQuantity`, `PendingInspectionBaseQuantity`, `DamagedBaseQuantity`, `RemainingBaseQuantity`, `IsConversionResolved` | Semua boleh `null` untuk PO lama |
| `GoodsReceiptItemResponse` | Diperbarui | `.../Purchasing/Dtos/FinanceGoodsReceiptDtos.cs` | Tambahan: `ConditionCode`, `SourceQuantity`, `SourceUomCode`, `QuantityPerBaseUnit`, `BaseUomCode`, `BaseQuantity`, `AcceptedBaseQuantity` | Boleh `null` |
| `GoodsReceiptResponse`, `PurchaseOrderResponse` | Diperbarui | `FinanceGoodsReceiptDtos.cs`, `FinancePurchaseOrderDtos.cs` | Tambahan `SourceSystem` | Bawaan `QUILVIAN` |
| Controller | — | — | **Tidak ada controller baru**. Controller GR meneruskan `409` dari service | — |

### W.7 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/Purchasing/
├── Models/
│   ├── FinPurchaseOrder.cs                      Diperbarui (+ FinPurchasingSourceSystems)
│   ├── FinPurchaseOrderItem.cs                  Diperbarui
│   ├── FinGoodsReceipt.cs                       Diperbarui
│   ├── FinGoodsReceiptItem.cs                   Diperbarui (+ FinGoodsReceiptConditionCodes)
│   ├── FinPurchasingInboundMessage.cs           Baru
│   ├── FinPurchasingSupplierMap.cs              Baru
│   ├── FinPurchasingSyncConflict.cs             Baru
│   └── FinPurchasingExternalCancellation.cs     Baru
├── Dtos/
│   ├── FinanceGoodsReceiptDtos.cs               Diperbarui (field tambahan)
│   ├── FinancePurchaseOrderDtos.cs              Diperbarui (SourceSystem)
│   └── FinancePurchasingDocumentTrailDtos.cs    Diperbarui (field tambahan)
└── Services/
    ├── PurchasingReceiptQuantityCalculator.cs   Baru
    ├── FinanceGoodsReceiptService.cs            Diperbarui
    └── FinancePurchasingDocumentTrailService.cs Diperbarui
Repositories/
├── ApplicationDbContext.cs                      Diperbarui (empat DbSet)
└── Configurations/Corporate/FinanceManagement/Purchasing/
    ├── FinPurchaseOrderConfiguration.cs         Diperbarui
    ├── FinPurchaseOrderItemConfiguration.cs     Diperbarui
    ├── FinGoodsReceiptConfiguration.cs          Diperbarui
    ├── FinGoodsReceiptItemConfiguration.cs      Diperbarui
    ├── FinPurchasingInboundMessageConfiguration.cs        Baru
    ├── FinPurchasingSupplierMapConfiguration.cs           Baru
    ├── FinPurchasingSyncConflictConfiguration.cs          Baru
    └── FinPurchasingExternalCancellationConfiguration.cs  Baru
Migrations/
├── <timestamp>_AddFinPurchasingBlmStaging.cs    Rencana — TIDAK dibangkitkan otomatis
└── ApplicationDbContextModelSnapshot.cs         Ikut diperbarui saat migration dibangkitkan
QuilvianSystemFrontendDev/src/components/view/finance/purchasing/shared/
└── purchasing-document-trail-panel.jsx          Diperbarui (kolom tambahan untuk PO BLM)
```

### W.8 Status model dan dampak migration

| Tabel | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `FinPurchaseOrder` | Diperbarui | **Tambah:** `SourceSystem` varchar(20) NOT NULL bawaan `'QUILVIAN'`; `ExternalPurchaseOrderId` uuid NULL; `ExternalUpdatedAt` timestamptz NULL; `LastSyncedAt` timestamptz NULL. **Ubah:** `CK_FinPurchaseOrder_ApprovalTier` → `IN ('TIER_1','TIER_2','EXTERNAL')`. **Tambah check:** `CK_FinPurchaseOrder_SourceSystem`, `CK_FinPurchaseOrder_ExternalIdentity`, `CK_FinPurchaseOrder_ExternalTier`. **Tambah index:** unik terfilter (`SourceSystem`, `ExternalPurchaseOrderId`) | Bawaan konstan; baris lama `QUILVIAN` otomatis |
| `FinPurchaseOrderItem` | Diperbarui | **Tambah:** `ExternalPurchaseOrderItemId` uuid NULL; `ExternalProductId` uuid NULL; `ExternalProductCode` varchar(100) NULL; `SourceUomCode` varchar(30) NULL; `QuantityPerBaseUnit` numeric(18,6) NULL; `BaseUomCode` varchar(30) NULL; `BaseQuantity` numeric(18,6) NULL. **Tambah check:** `CK_FinPurchaseOrderItem_BlmFields`, `CK_FinPurchaseOrderItem_QuantityPerBaseUnit`. **Tambah index:** unik terfilter `ExternalPurchaseOrderItemId` | Semua nullable; **tanpa backfill** |
| `FinGoodsReceipt` | Diperbarui | **Tambah:** `SourceSystem`, `ExternalReceiveOrderId`, `ExternalUpdatedAt`, `LastSyncedAt` (sama dengan PO). **Tambah check** sumber dan identitas; **index** unik terfilter | Sama dengan PO |
| `FinGoodsReceiptItem` | Diperbarui | **Tambah:** `ExternalReceiveOrderItemId` uuid NULL; `ConditionCode` varchar(30) NULL; `SourceQuantity` numeric(18,6) NULL; `SourceUomCode` varchar(30) NULL; `QuantityPerBaseUnit` numeric(18,6) NULL; `BaseUomCode` varchar(30) NULL; `BaseQuantity` numeric(18,6) NULL; `AcceptedBaseQuantity` numeric(18,6) NULL. **Tambah check:** `CK_FinGoodsReceiptItem_BlmFields`, `CK_FinGoodsReceiptItem_ConditionCode`, `CK_FinGoodsReceiptItem_AcceptedBaseQuantity`, `CK_FinGoodsReceiptItem_QuantityPerBaseUnit`. **Tambah index:** unik terfilter `ExternalReceiveOrderItemId` | Semua nullable; **tanpa backfill** |
| `FinPurchasingInboundMessage` | Baru | Seluruh kolom (13.6) | Tabel baru |
| `FinPurchasingSupplierMap` | Baru | Seluruh kolom (13.7) | Tabel baru, kosong |
| `FinPurchasingSyncConflict` | Baru | Seluruh kolom (13.9) | Tabel baru |
| `FinPurchasingExternalCancellation` | Baru | Seluruh kolom (13.10) | Tabel baru |

### W.9 Rencana migration (rancangan; tidak dibangkitkan, tidak dijalankan)

| Urutan | Langkah | Tanpa downtime? | Cara mundur |
|---|---|---|---|
| 1 | Tambah kolom pada empat tabel PO/GR (nullable, atau NOT NULL dengan bawaan konstan) | Ya; PostgreSQL tidak menulis ulang tabel | Drop kolom |
| 2 | Ganti `CK_FinPurchaseOrder_ApprovalTier`; tambah semua check baru | Ya; baris lama lolos karena bertanda `QUILVIAN` dan kolom BLM kosong | Drop check baru; pasang ulang check tier lama (aman selama belum ada baris `EXTERNAL`) |
| 3 | Index unik terfilter identitas eksternal | Ya | Drop index |
| 4 | Empat tabel baru beserta FK `Restrict` | Ya | Drop tabel (urutan: konflik, pembatalan, kotak masuk, pemetaan supplier) |

Nama migration usulan: `AddFinPurchasingBlmStaging`, satu migration, aditif, **tanpa backfill**. Berkas migration dan
`ApplicationDbContextModelSnapshot.cs` harus konsisten satu sama lain. **Urutan rilis (`FIN-DES-138`, disetujui):**
migration direview, lalu diterapkan ke database, lalu aplikasi versi baru diaktifkan. Membangkitkan migration,
membangun, dan menerapkannya adalah wewenang terpisah yang belum diberikan (`FIN-DEC-273`).

### W.10 Rencana data master awal

| Tabel | Isi minimum | Keterangan |
|---|---|---|
| `FinPurchasingSupplierMap` | **Kosong** saat rilis | Disengaja. Tanpa pemetaan, kiriman BLM berstatus `WAITING_MAPPING`, tidak hilang. Cara pengisian: `FIN-OQ-144`, dijawab `FIN-DEC-281` dan dipersempit `FIN-DEC-287` (pemetaan memakai ID dan kode supplier BLM dengan konfirmasi petugas Finance; pencocokan otomatis NPWP ditunda sampai BLM menyediakan field pajak; layar dirancang di slice integrasi). Tabel menyimpan `ExternalSupplierId` dan `ExternalSupplierName`; perlu tidaknya kolom kode supplier BLM dipertimbangkan di slice integrasi |
| Konversi satuan | **Tidak ada tabel** | Datang dari BLM bersama setiap item (`FIN-DES-134`) |
| Konstanta sumber, kondisi, status | Di kode | Bukan tabel |

### W.11 Aturan perhitungan penerimaan (`FIN-DES-142`)

Berlaku **hanya** untuk PO bertanda `BLM`. PO lama memakai rumus lama tanpa perubahan.

| Besaran per item PO | Rumus | Satuan |
|---|---|---|
| Dipesan | `FinPurchaseOrderItem.BaseQuantity` = `Quantity` × `QuantityPerBaseUnit` (disalin saat PO diterapkan) | Satuan dasar |
| Fisik | Σ `BaseQuantity` baris GR yang menunjuk item ini, dari GR yang tidak `CANCELLED` dan tidak dihapus | Satuan dasar |
| Sah | Σ `AcceptedBaseQuantity` dari baris yang sama | Satuan dasar |
| Menunggu periksa | Σ `BaseQuantity` berkondisi `PENDING_INSPECTION` | Satuan dasar |
| Rusak | Σ `BaseQuantity` berkondisi `DAMAGED` | Satuan dasar |
| Sisa | maks(0, Dipesan − Sah) | Satuan dasar |

**Rumus normalisasi pemilik** (`FIN-DEC-276`): `QtyDalamSatuanPO = QtyGR × (QuantityPerUnitGR / QuantityPerUnitPO)`.
Desain ini menyimpan kedua sisi dalam satuan dasar, sehingga rumus pemilik terpenuhi tanpa pembagian dini:
`Sah / QuantityPerBaseUnitPO` = kuantitas dalam satuan PO. Pembagian hanya dilakukan untuk tampilan.

**Syarat konversi pasti.** Satu baris GR BLM dianggap pasti bila `QuantityPerBaseUnit > 0` dan `BaseUomCode` sama
dengan `BaseUomCode` item PO yang ditunjuknya (aturan pemilik: rumus berlaku bila satuan dasarnya sama). Bila tidak
pasti, pengolah kiriman **tidak menerapkan** GR itu dan membuat konflik `CONVERSION_UNRESOLVED`. Dengan begitu baris yang
tersimpan selalu pasti, dan penghitung tetap memeriksa ulang serta mengembalikan `IsConversionResolved = false` bila
menemukan baris yang tidak memenuhi.

**Status PO BLM.**

| Keadaan | Status |
|---|---|
| Sah = 0 untuk semua item | `APPROVED` |
| **Setiap** item Sah ≥ Dipesan **dan** semua baris pasti | `FULLY_RECEIVED` |
| Selain itu | `PARTIALLY_RECEIVED` |

Status hanya dihitung ulang untuk PO berstatus `APPROVED`, `PARTIALLY_RECEIVED`, atau `FULLY_RECEIVED`, sama seperti
rumus lama. Penerimaan melebihi pesanan pada PO BLM **tidak ditolak** (BLM sumber utama), tetapi tidak menambah apa
pun di atas "penuh"; kelebihannya terlihat di kemajuan item.

**Pembatalan dan koreksi GR BLM.** GR yang dibatalkan di BLM keluar dari semua jumlah di atas, lalu status dihitung
ulang. Koreksi dari BLM menimpa baris GR yang sama (dicocokkan lewat `ExternalReceiveOrderItemId`), lalu status
dihitung ulang. Bila GR itu sudah punya Tukar Faktur, invoice, utang, atau pembayaran, berlaku `FIN-DEC-264`.

### W.12 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Tabel pemetaan produk | `FIN-DEC-274` |
| Tabel pemetaan satuan dengan faktor lokal (`FinPurchasingUomMap`, putaran 1) | `FIN-DEC-276`: faktor dari BLM per produk; tabel lokal menjadi sumber angka kedua |
| Salinan lokal master konversi BLM | Snapshot per baris sudah cukup untuk hitungan historis. Ditinjau ulang hanya bila BLM tidak dapat mengirim isi per satuan pada setiap item (`FIN-OQ-141`) |
| `ConditionCode`/`AcceptedQuantity` untuk GR lama beserta backfill (putaran 1) | `FIN-DEC-277`: dokumen lama mempertahankan aturan lama; kondisi lama memang tidak pernah dicatat |
| Melebarkan presisi `ReceivedQuantity`/`Quantity` | `FIN-DES-140` |
| Tabel riwayat sinkronisasi terpisah, tabel percobaan, kotak keluar generik | Kotak masuk dan tabel pembatalan sudah menampung |
| Kolom `SourceSystem` di item; lima kolom kuantitas tersimpan | Item mengikuti header; kuantitas diturunkan |
| Kolom BLM di `MstSupplier` | Milik Administrator |
| Kolom data faktur BLM (`InvoiceNumber`, `DueDate`, `StampDuty`, ongkos kirim) | Milik alur Tukar Faktur; tetap di kiriman |
| Pencocokan produk lewat nama | Dilarang `FIN-DEC-275` |

### W.13 Kesiapan requirement, pertanyaan terbuka, dan risiko

`requirement-completeness-gate` **tidak dijalankan** untuk slice ini: keputusan bisnis diberikan eksplisit
(`FIN-DEC-261`..`278`), slice tidak klinis, dan pertanyaan terbuka tidak menentukan bentuk tabel. Disarankan dijalankan
sebelum slice integrasi.

| Pertanyaan | Memblokir slice ini? |
|---|---|
| `FIN-OQ-141` kontrak Tim BLM. **Syarat baru dari putaran 2:** setiap item PO dan GR yang dikirim BLM wajib membawa satuan asli, isi per satuan dalam satuan dasar produk (`QuantityPerUnit`; satuan dasar = 1), dan kode satuan dasar. **Dijawab sebagian sisi Quilvian 10 November 2026** (`FIN-DEC-282`..`285`: HMAC-SHA256, kontrak usulan `1.0.0-DRAFT`, daftar field per item, aturan pembatalan); **tetap `OPEN`** sampai Tim BLM berkomitmen tertulis, kontrak disepakati, dan jadwal ditetapkan. **Audit teknis repository BLM 10 November 2026** (`FIN-DEC-289`..`291`): `PARTIALLY READY — DEVELOPMENT REQUIRED`; kesanggupan resmi belum ada | Tidak untuk tabel. Memblokir integrasi |
| `FIN-OQ-144` cara mengisi pemetaan supplier — **dijawab** 10 November 2026 (`FIN-DEC-281`: konfirmasi petugas + layar pemeliharaan; bagian pencocokan otomatis NPWP **ditunda** oleh `FIN-DEC-287` karena master supplier BLM tidak punya field NPWP) | Tidak |
| `FIN-OQ-138` susunan menu, `FIN-OQ-143` retur fisik BLM — **dijawab** 10 November 2026 (`FIN-DEC-279`: menu A/P tidak berubah, "Monitoring Purchasing" tetap; `FIN-DEC-280`: retur BLM hanya informasi, kredit hanya dari `FinanceSupplierReturnService`) | Tidak |
| Persetujuan desain Revisi 23 putaran 2 | **Ya** untuk `plan-module-delivery` |

| Risiko | Penanganan |
|---|---|
| Model dirilis sebelum migration → query PO/GR gagal | `FIN-DES-138`, urutan database dulu; uji `W.T1` |
| Alokasi invoice untuk baris BLM memakai `ReceivedQuantity` yang dibulatkan 2 desimal | `ReceivedQuantity` BLM berisi jumlah **sah**, jadi barang rusak tidak tertagih. Selisih pembulatan untuk satuan pecahan (contoh 1 PCS dari BOX isi 12 = 0,083 BOX) ditangani di slice multi-GR dengan satuan dasar. Tukar Faktur PO BLM tidak mungkin terjadi sebelum integrasi |
| `BaseUomCode` dibandingkan sebagai teks | Dibandingkan setelah dipangkas dan diseragamkan huruf besar; BLM sebaiknya mengirim `MeasurementCode`, bukan nama (`FIN-OQ-141`) |
| Panjang kolom kategori/alasan batal BLM belum diketahui | Panjang usulan adalah asumsi; dicek saat kontrak diterima |

---

## X. Amandemen 3 Desember 2026 (Revisi 24) — Utang dan pembayaran jasa tenaga medis bukan pegawai, potongan pajak ber-DPP

| Field | Nilai |
|---|---|
| Status | **`draft`** — menunggu persetujuan pemilik |
| Keputusan | `FIN-DEC-296`, `FIN-DEC-297`, `FIN-DEC-300`, `FIN-DEC-304`, `MF-DEC-019`, `MF-DEC-020` |
| Desain | `FIN-DES-143`..`FIN-DES-150` |
| Desain induk slice | `medical-fee/02-backend-architecture.md` bagian 11 (tabel kepemilikan data lintas modul, urutan migration) |
| Alur | `medical-fee/flowcharts/jalur-bayar-jasa-tenaga-medis.md` (lintas modul) dan `flowcharts/06-alur-pembayaran-jasa-tenaga-medis.md` (di dalam Finance) |
| Menutup | Kewajiban `FIN-DES-091`; `BE-FIN-021` mendapat penulis |
| Dampak skema | 1 tabel baru (`FinMedicalServicePayableMovement`), 1 tabel diperbarui (`FinPaymentDeduction`). Migration `AddFinMedicalServicePayableMovementAndTaxDeductionDetail` (NOT GENERATED) |
| Dampak runtime | 1 hosted service baru, **mati secara bawaan** |
| Dampak hak akses | Resource baru `FinanceMedicalServicePayable` (`Read`, `Intake`); action baru `FinancePayment:CorrectTax` |

### X.1 Keputusan desain

| ID | Keputusan |
|---|---|
| `FIN-DES-143` | **Intake penyerahan jasa medis.** `FinanceMedicalServicePayableIntakeService` membaca `MdfFinanceHandoff` berstatus `Created` (**hanya** `Created`; `Withdrawn` tidak pernah dibaca). Per penyerahan, dalam satu transaksi: membuat `FinMedicalServicePayable` (`OUTSTANDING`, nilai = `GrossAmount`), satu `FinMedicalServicePayableItem`, mutasi `PENGAKUAN`, baris outbox `PENGAKUAN-HUTANG-DOKTER`, lalu memanggil `MedicalFeeHandoffService.AcknowledgeAsync` dengan `HandoffKey`. Data tidak sah (penerima tidak ditemukan, nilai ≤ 0) → `FailAsync` dengan alasan. Idempoten lewat unique `SourceMedicalServiceFeeId`: bila utang sudah ada, hanya ACK. Pemetaan jenis penerima: `Doctor` → `DOCTOR`, `Workforce` → `OTHER_PRACTITIONER` |
| `FIN-DES-144` | **Pemicu intake.** Hosted service `FinanceMedicalServicePayableIntakeWorker` (selang 15 menit, `Finance:MedicalServicePayableIntake:Enabled = false` secara bawaan) **dan** tombol **Ambil Penyerahan** untuk petugas. Saklar baru boleh dinyalakan sesudah Medical Fee menjalankan pengalihan penyerahan lama (`MDF-DES-026`) |
| `FIN-DES-145` | **Buku mutasi `FinMedicalServicePayableMovement`** (memenuhi `FIN-DES-091`), bentuk sama dengan `FinSupplierPayableMovement`. Setiap perubahan `OutstandingAmount` menulis satu mutasi di transaksi yang sama: `PENGAKUAN`, `PEMBAYARAN-DOKUMEN`, `PENYESUAIAN`. Snapshot saldo kelompok `UTANG-JASA-MEDIS` (`FIN-DEC-122`) dihitung dari mutasi sebagai posisi per tanggal, tidak lagi dari jumlah tabel |
| `FIN-DES-146` | **Pembayaran `MEDICAL_SERVICE`.** Alokasi hanya ke utang jasa medis milik penerima pembayaran itu, nominal ≤ sisa utang, utang berstatus `OUTSTANDING`/`PARTIAL`; pembayaran sebagian diperbolehkan (`FIN-DEC-304`). Saat `PAID`: `PaidAmount`/`OutstandingAmount`/status utang diperbarui, mutasi `PEMBAYARAN-DOKUMEN` ditulis, dan kejadian `PEMBAYARAN-HUTANG-DOKTER` (kode yang sudah ada) dibentuk dengan pola yang sama seperti pembayaran supplier, termasuk porsi potongannya |
| `FIN-DES-147` | **PPh 21 bukan pegawai dihitung sistem, tidak diketik.** `FinanceMedicalServiceTaxService` memanggil `PayrollTaxPolicyEngine` milik Payroll (PPh 21, kategori bukan pegawai) dengan versi Kebijakan PPh yang berlaku pada tanggal hitung, status NPWP penerima dari `PrlTax` (tidak ada → ditolak), dan — bila kebijakan memakai cara kumulatif — data tahun berjalan dari potongan PPh 21 sistem Finance atas penerima yang sama pada pembayaran `PAID`. Hasilnya **satu** baris potongan `PPH21` bertanda `IsSystemCalculated`, dihitung ulang setiap draft disimpan dan saat diajukan, lalu **dibekukan saat disetujui** beserta versi kebijakannya. Potongan lain (kasbon, KSO, iuran) tetap diketik petugas dan **tidak** mengurangi DPP (`MF-DEC-020`) |
| `FIN-DES-148` | **Kolom pajak pada `FinPaymentDeduction`.** Jenis baru `PPH23`, `PPH4_2`. Setiap baris pajak menyimpan bruto, DPP, tarif efektif, versi kebijakan, rincian hitung, masa pajak (diisi saat `PAID` dari tanggal bayar). Baris pajak yang diketik petugas (supplier: `PPH23`, `PPH4_2`, `PPH21`) wajib DPP dan tarif, dengan nilai = DPP × tarif (dibulatkan ke rupiah) |
| `FIN-DES-149` | **Koreksi Potongan Pajak (`FIN-DEC-297`).** Hanya pembayaran `PAID`, hanya baris jenis pajak, satu kali per baris. Membuat baris pembalik (nilai sama, `ReversalOfDeductionId` ke baris asli) dan baris pengganti (dihitung ulang sistem dari data terkini, atau diketik untuk baris yang memang diketik), keduanya bermasa pajak transaksi asal dan beralasan. **Tidak** mengubah transfer bersih maupun sisa utang: selisih uang diselesaikan petugas lewat koreksi utang yang sudah ada. Baris outbox koreksi ditulis, pengirimannya ditahan sampai `FIN-OQ-151` |
| `FIN-DES-150` | **Hak akses dan menu.** Resource `FinanceMedicalServicePayable` (`Read`, `Intake`), action `FinancePayment:CorrectTax`. Butir menu **Utang Jasa Medis** di Keuangan › Transaksi A/P — mengubah keadaan "Jasa Medis di luar scope Finance" pada keputusan menu 1 Oktober 2026, karena `FIN-DEC-300` membuka pembayarannya |

**Contoh pembayaran:** utang dr. Budi Juli 2027 Rp 20.000.000. Tanggal 5 Agustus petugas membayar
Rp 12.000.000 dengan potongan kasbon Rp 1.000.000. Sistem menghitung PPh 21: DPP 50% × Rp 12.000.000 =
Rp 6.000.000; dengan tarif lapisan pertama 5%, PPh 21 Rp 300.000. Transfer bersih = Rp 12.000.000 − Rp 300.000
− Rp 1.000.000 = Rp 10.700.000. Sisa utang Rp 8.000.000 (potongan tidak mengurangi sisa utang).

**Risiko yang harus diputuskan sebelum `MVP-J4`:** dengan cara hitung **per pembayaran**, memecah satu hak
jasa menjadi dua pembayaran membuat tarif progresif dimulai dari lapisan terbawah dua kali, sehingga pajaknya
lebih kecil. Cara **kumulatif** mencegahnya, tetapi membutuhkan data tahun berjalan yang lengkap. Pilihan cara
hitung ada di Kebijakan PPh (`FIN-OQ-152`).

### X.2 Class diagram

```mermaid
classDiagram
    class FinMedicalServicePayable {
        +Guid Id
        +string PayableNumber
        +Guid SourceMedicalServiceFeeId
        +decimal OriginalAmount
        +decimal OutstandingAmount
        +decimal PaidAmount
        +string Status
    }
    class FinMedicalServicePayableMovement {
        +Guid Id
        +Guid MedicalServicePayableId
        +string MovementType
        +decimal Amount
        +decimal BalanceBefore
        +decimal BalanceAfter
        +DateOnly BusinessDate
        +Guid? PaymentId
    }
    class FinPayment {
        +Guid Id
        +string PaymentType
        +string Status
        +decimal NetTransferAmount
    }
    class FinPaymentAllocation {
        +Guid? MedicalServicePayableId
        +decimal Amount
    }
    class FinPaymentDeduction {
        +string DeductionType
        +decimal Amount
        +decimal? TaxableGrossAmount
        +decimal? TaxBaseAmount
        +decimal? TaxRatePercent
        +string? TaxPolicyVersion
        +bool IsSystemCalculated
        +bool IsReversal
        +Guid? ReversalOfDeductionId
        +int? TaxPeriodYear
        +int? TaxPeriodMonth
    }
    class FinanceMedicalServicePayableIntakeService
    class FinanceMedicalServiceTaxService
    class FinancePaymentService
    class FinancePaymentTaxCorrectionService
    FinMedicalServicePayable "1" --> "*" FinMedicalServicePayableMovement
    FinMedicalServicePayable "1" --> "*" FinPaymentAllocation
    FinPayment "1" --> "*" FinPaymentAllocation
    FinPayment "1" --> "*" FinPaymentDeduction
    FinPaymentDeduction "0..1" --> "0..1" FinPaymentDeduction : membalik
    FinanceMedicalServicePayableIntakeService ..> FinMedicalServicePayable
    FinancePaymentService ..> FinanceMedicalServiceTaxService
    FinanceMedicalServiceTaxService ..> PayrollTaxPolicyEngine
```

### X.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi |
|---|---|---|---|---|---|
| `FinMedicalServicePayableMovement` | Baru | `Areas/Corporate/FinanceManagement/Payable/Models/FinMedicalServicePayableMovement.cs` | Buku mutasi utang jasa medis | — | — |
| `FinPaymentDeduction` | Diperbarui | `.../Payable/Models/FinPaymentDeduction.cs` | Kolom pajak dan pembalik; konstanta jenis `PPH23`, `PPH4_2` | — | — |
| `FinanceMedicalServicePayableIntakeService` | Baru | `.../Payable/Services/FinanceMedicalServicePayableIntakeService.cs` | `FIN-DES-143` | Worker, controller | Ya — satu per penyerahan |
| `FinanceMedicalServicePayableIntakeWorker` | Baru | `.../Payable/Services/FinanceMedicalServicePayableIntakeWorker.cs` | Hosted service berselang; mati secara bawaan | `Program.cs` blok `runBackgroundJobs` | Lewat service intake |
| `FinanceMedicalServicePayableService` | Baru | `.../Payable/Services/FinanceMedicalServicePayableService.cs` | Daftar, detail, mutasi, ringkasan penyerahan menunggu | Controller | Tidak (baca) |
| `FinanceMedicalServiceTaxService` | Baru | `.../Payable/Services/FinanceMedicalServiceTaxService.cs` | `FIN-DES-147`; juga pratinjau tanpa simpan | `FinancePaymentService`, controller pembayaran | Tidak (baca) |
| `FinancePaymentService` | Diperbarui | `.../Payable/Services/FinancePaymentService.cs` | Alokasi `MEDICAL_SERVICE`; potongan pajak sistem; validasi baris pajak ketik; pembekuan saat disetujui; pembaruan utang + mutasi + kejadian saat `PAID` | Controller pembayaran | Ya (yang sudah ada) |
| `FinancePaymentTaxCorrectionService` | Baru | `.../Payable/Services/FinancePaymentTaxCorrectionService.cs` | `FIN-DES-149` | Controller pembayaran | Ya |
| `FinanceMedicalServicePayablesController` | Baru | `.../Payable/Controllers/FinanceMedicalServicePayablesController.cs` | Endpoint utang jasa medis | — | — |
| `FinancePaymentsController` | Diperbarui | `.../Payable/Controllers/FinancePaymentsController.cs` | Pratinjau pajak jasa medis; koreksi potongan | — | — |
| `FinanceSubledgerSnapshotService` | Diperbarui | `.../AccountingIntegration/Services/FinanceSubledgerSnapshotService.cs` | `UTANG-JASA-MEDIS` dari mutasi (posisi per tanggal) | — | Yang sudah ada |
| DTO | Diperbarui/Baru | `.../Payable/Dtos/` | Lihat kontrak API bagian X | — | — |
| `FinMedicalServicePayableMovementConfiguration`, `FinPaymentDeductionConfiguration` | Baru / Diperbarui | Folder konfigurasi EF Finance yang sudah ada | FK `Restrict`, index, check | — | — |

### X.4 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/Payable/
├── Controllers/
│   ├── FinanceMedicalServicePayablesController.cs   Baru
│   └── FinancePaymentsController.cs                 Diperbarui
├── Dtos/  (DTO utang jasa medis, pratinjau pajak, koreksi)   Baru / Diperbarui
├── Models/
│   ├── FinMedicalServicePayableMovement.cs          Baru
│   └── FinPaymentDeduction.cs                       Diperbarui
└── Services/
    ├── FinanceMedicalServicePayableIntakeService.cs Baru
    ├── FinanceMedicalServicePayableIntakeWorker.cs  Baru
    ├── FinanceMedicalServicePayableService.cs       Baru
    ├── FinanceMedicalServiceTaxService.cs           Baru
    ├── FinancePaymentService.cs                     Diperbarui
    └── FinancePaymentTaxCorrectionService.cs        Baru
```

### X.5 Status model dan migration

| Tabel | Status | Kolom berubah |
|---|---|---|
| `FinMedicalServicePayableMovement` | Baru | Seluruh kolom — `data/data-dictionary.md` bagian X |
| `FinPaymentDeduction` | Diperbarui | `TaxableGrossAmount`, `TaxBaseAmount`, `TaxRatePercent`, `TaxPolicyVersion`, `TaxCalculationJson`, `IsSystemCalculated`, `IsReversal`, `ReversalOfDeductionId`, `TaxPeriodYear`, `TaxPeriodMonth`, `CorrectionReason`; check jenis ditambah `PPH23`, `PPH4_2` |
| `FinMedicalServicePayable`, `FinMedicalServicePayableItem` | Sudah ada | Tidak ada kolom baru; mendapat penulis |

Migration `AddFinMedicalServicePayableMovementAndTaxDeductionDetail`: urutan ke-4 slice (`medical-fee/02-backend-architecture.md` 11.8). Tanpa henti layanan (tabel baru, kolom nullable, dua kolom boolean ber-bawaan `false`). Data lama: nol baris buku mutasi (utang jasa medis kosong); potongan lama bernilai pajak null. Mundur: `Down` menghapus tabel dan kolom.

### X.6 Data master dan konfigurasi awal

| Hal | Isi | Jalur |
|---|---|---|
| `Finance:MedicalServicePayableIntake:Enabled` | `false` saat rilis; `true` sesudah pengalihan Medical Fee | `appsettings` per lingkungan |
| `Finance:MedicalServicePayableIntake:IntervalMinutes` | `15` | `appsettings` |
| Kebijakan PPh aktif | Formula bukan pegawai terisi (`NonEmployeeBasisPercent = 50`, cara hitung) | Payroll › Kebijakan › PPh |
| Data pajak penerima (`PrlTax`) | Status NPWP setiap dokter mitra | HR/Payroll › Data Penggajian, tab Pajak |
| Hak akses | `FinanceMedicalServicePayable:Read/Intake`, `FinancePayment:CorrectTax` ke peran Finance | Administrator › Akses Role |

### X.7 Yang sengaja tidak dibuat

| Dipertimbangkan | Alasan ditolak |
|---|---|
| Mesin PPh 21 di Finance | Melanggar "tidak ada mesin pajak kedua"; `PayrollTaxPolicyEngine` sudah menghitung bukan pegawai |
| Petugas mengetik PPh 21 jasa medis | Rawan salah dan tidak tertelusur; sistem menghitung, koreksi lewat `FIN-DES-149` |
| Koreksi potongan yang otomatis membuat utang tambahan | Menggerakkan uang diam-diam; selisih diputuskan petugas lewat koreksi utang |
| Penanda tahap 1/2 | `FIN-DEC-304`, `POST-MVP` |
| PPh 23 untuk penerima jasa medis berbadan | Medical Fee belum punya jenis penerima badan |

## Y. Amandemen 9 Desember 2026 (Revisi 25) — Register setoran pajak dan pembanding pajak masa

| Field | Nilai |
|---|---|
| Status | **`approved`** — Yasmin, 9 Desember 2026 (`blueprint-manifest.md` Revisi 25). Tidak memberi wewenang migration maupun build |
| Keputusan | `FIN-DEC-295`, `FIN-DEC-306`, `FIN-DEC-309`; asumsi `A-FIN-PJK-08` |
| Kontrak lintas modul | Lampiran A = `accounting/contracts/cross-module-contract.md` bagian 14 (`ACC-XMOD-0.8`): `IAccTaxDepositSource`, `AccTaxDepositRow`, `AccountTaxType`; surat Finance 26 dan 27 |
| Desain | `FIN-DES-151`..`FIN-DES-159` |
| Menutup | Gerbang `{KONTRAK-REGISTER}` roadmap REV-26 (`BE-FIN-157`..`160`, `FE-FIN-112`) — **terbuka** 9 Desember 2026; roadmap REV-26 diperbarui pada hari yang sama |
| Dampak skema | 1 tabel baru (`FinTaxDeposit`). Migration `AddFinTaxDeposit` (NOT GENERATED, NOT RUN; dibuat pemilik) |
| Dampak runtime | Tanpa hosted service, tanpa saklar konfigurasi |
| Dampak hak akses | Resource baru `FinanceTaxDeposit` (`Read`, `Create`, `Cancel`) |
| Readiness | `requirement_readiness: NOT_ASSESSED` — kemampuan administrasi pajak korporat, bukan alur klinis; seluruh aturan bisnis sudah diputuskan pemilik (`FIN-DEC-295`, `306`) dan kontrak lintas modul sudah disetujui Accounting. `domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN` — satu aggregate di satu bounded context Finance, tanpa master data bersama baru, tanpa dampak billing atau keselamatan klinis |
| Bukti source | Backend `0fd66f63`, frontend `0faba1dfa`. Pencarian `TaxDeposit`, `Ntpn`, `setoran pajak` pada source backend dan frontend: **nol** temuan — kemampuan ini `MISSING / NEW`, bukan duplikasi |

**Catatan rujukan.** `FIN-DEC-295` menyebut "sembilan kode Bagan Akun" sebagai isian jenis. Isian itu dipersempit
`A-FIN-PJK-08` menjadi **delapan jenis setoran** (PPh 21, PPh 23, PPh 4(2), PPh 26, PPh 25, PPh 29, PPN, Pajak Lainnya):
PPh 22 tidak berlaku (`FIN-DEC-302`) dan PPN Masukan tidak pernah disetor rumah sakit (`FIN-DEC-306`). Revisi ini
mengikuti delapan jenis.

### Y.1 Keputusan desain

| ID | Keputusan |
|---|---|
| `FIN-DES-151` | **Aggregate `FinTaxDeposit`: satu baris = satu setoran ber-NTPN.** Isian petugas: jenis setoran, masa pajak, tanggal setor, NTPN, nominal, rekening bank sumber, catatan. **Badan hukum tidak diisi petugas**: diisi server dari badan hukum utama (`AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync`), sama dengan badan hukum yang dicap Finance pada kejadian akuntansinya (`FIN-DEC-294`). Bila badan hukum utama tidak tepat satu, pencatatan ditolak 409 dengan pesan guard yang sudah ada. Ditempatkan di submodul baru `Areas/Corporate/FinanceManagement/Tax/` (prefix `Fin`, registry `Finance / Fin / ACTIVE`) karena register setoran bukan utang, bukan kas harian, dan akan menjadi rumah fitur pajak Finance berikutnya (mis. Lengkapi Nomor Bukti Potong) |
| `FIN-DES-152` | **Delapan jenis setoran dan pemetaannya ke Lampiran A.** Kode `DepositTaxType`: `PPH21` → `TaxType 1`, `PPH23` → `3`, `PPH4_2` → `4`, `PPH26` → `5`, `PPH25` → `6`, `PPH29` → `6`, `PPN` → `8`, `OTHER` (Pajak Lainnya: PBB, pajak daerah) → `9` (`A-FIN-PJK-08`, `FIN-DEC-306` butir 3). PPh 25 dan 29 dipisah di register karena kode setorannya kelak berbeda (`ACC-DEC-259`), walaupun di antarmuka keduanya satu jenis |
| `FIN-DES-153` | **Hanya catat dan batalkan.** Tidak ada ubah dan tidak ada hapus (`FIN-DEC-295`). Setoran keliru dibatalkan dengan alasan 10–500 karakter, memakai kolom batal `IdentityModel` (`IsCancel`, `CancelDateTime`, `CancelBy`) ditambah `CancelReason`; lalu petugas mencatat setoran baru. Setoran batal tetap tampil di riwayat dan tetap dikirim ke Accounting bertanda batal. Pembatalan memakai `expectedRowVersion` (409 bila data sudah berubah). Tanpa persetujuan berjenjang: satu petugas mencatat, petugas berhak batal membatalkan — lazim untuk register administrasi yang bukti utamanya NTPN dari bank |
| `FIN-DES-154` | **Anti-ganda.** Satu NTPN tidak boleh tercatat dua kali untuk badan hukum, jenis, dan masa yang sama di antara setoran yang masih aktif: diperiksa service (409) dan dijaga unique index parsial. NTPN yang sama **boleh** dipakai pada jenis atau masa lain, karena satu pembayaran Coretax dapat dialokasikan ke lebih dari satu kewajiban (`FIN-OQ-157`, tidak memblokir). Tombol simpan di layar dinonaktifkan selama permintaan berjalan |
| `FIN-DES-155` | **Nomor setoran** dialokasikan `NumberSeriesAllocator` platform dengan kunci `FIN_TAX_DEPOSIT`, awalan `SPJ`, reset harian, empat digit — pola yang sama dengan `FinanceReceivableNumberGenerator`. Tidak memakai Count/Max+1 |
| `FIN-DES-156` | **Ringkasan masa dan status setor turunan** (`FinanceTaxPeriodSummaryService`, tidak disimpan). Untuk badan hukum utama dan satu masa `M`: (1) **Total pajak per jenis** = jumlah `TaxAmount` baris pajak yang `TaxPeriodCode = M` dan arahnya **1 atau 3** (yang wajib disetor RS; arah 2 disetor pihak lain), dengan `RowStatus` 1 dan 4 ditambahkan, 3 dikurangkan, 2 diabaikan. (2) Sumber: bagian Finance dibaca langsung dari pembaca internal Finance; modul lain lewat seluruh implementasi `IAccTaxTransactionSource` terdaftar **selain** `SourceModule = "Finance"` (mencegah pemanggilan diri sendiri). (3) **Jendela baca** = bulan `M` sampai dua bulan sesudahnya, atau sampai bulan berjalan bila lebih awal, karena tanggal pembukuan baris (mis. pengesahan gaji Juli pada 2 Agustus) dapat jatuh sesudah masanya (`A-FIN-PJK-10`). Koreksi yang dibukukan lebih lambat dari jendela tidak dihitung dan layar menyebutnya (`FIN-OQ-147`). (4) **Status setor** per jenis × masa untuk PPh 21, 23, 4(2), 26: `Belum disetor` bila tidak ada setoran aktif; `Disetor sebagian` bila jumlah setoran aktif < total; `Disetor` bila ≥ total (total nol dengan setoran aktif = `Disetor`). Tanggal setor dan NTPN yang dibawa = setoran aktif **terakhir** (tanggal setor terbaru, lalu waktu catat). (5) Bila salah satu modul `Available = false`, melempar galat, atau melewati batas waktu, status **kosong** dengan alasan "total pajak masa dari modul lain belum tersedia" — tidak menebak. (6) PPh 25, PPh 29, dan Pajak Lainnya tidak punya pembanding transaksi: totalnya kosong beralasan "pajak dibayar sendiri; jumlahnya mengikuti setoran". (7) **PPN** tidak diberi status (`FIN-DEC-306`); ringkasan menampilkan PPN Keluaran (jenis 8, arah 1), PPN Masukan (jenis 7, arah 2), selisih Keluaran − Masukan (negatif = lebih bayar), dan jumlah setoran PPN aktif |
| `FIN-DES-157` | **`FinanceTaxDepositSource : IAccTaxDepositSource`** (`SourceModule` tidak ada di interface ini; Finance satu-satunya pemilik setoran). Mengembalikan setoran badan hukum yang diminta untuk **masa pajak** = `PeriodCode` (bukan tanggal setor), aktif maupun batal. `DepositId` = `Id` setoran (teks), `TaxType` menurut `FIN-DES-152`, `IsCancelled`/`CancelReason` dari kolom batal, kunci kejadian kosong (slice kejadian pajak belum ada). Badan hukum lain atau badan hukum utama tidak tepat satu → `Available = false` beralasan. Baca saja, 30 detik, `CancellationToken` |
| `FIN-DES-158` | **Perubahan pada `FinanceTaxTransactionSource` (kelas `BE-FIN-156`).** (1) Baris setoran: setiap setoran `PPH25`, `PPH29`, `OTHER` yang tanggal setornya di bulan kueri → satu baris `TaxType` 6/9, `Direction 3`, `DocumentType` "Setoran pajak", `DocumentNumber` = nomor setoran, `BookingDate` = tanggal setor, `TaxPeriodCode` = masa, DPP dan tarif kosong "transaksi tidak memiliki DPP", `TaxAmount` = nominal, status setor `3` dengan tanggal dan NTPN setoran itu, butir 10 kosong "dibayar sendiri, tanpa bukti potong", butir 11 kosong "belum ada kejadian akuntansi", pihak = badan hukum sendiri (`PartyKind 1`, nama utuh, NPWP empat digit terakhir dari `MstLegalEntity.TaxIdentificationNumber`). Setoran yang dibatalkan: baris asal tetap ada dengan `IsCorrected = true`, ditambah baris **Pembalik** (`RowStatus 3`) bertanggal pembatalan (WIB) dengan masa asal. Setoran jenis lain **tidak** menjadi baris transaksi (hanya di sumber setoran). (2) Status setor baris Finance PPh 21, 23, 4(2), 26 arah 1 dan 3 diturunkan menurut `FIN-DES-156`; arah 2 kosong "disetor oleh pemotong"; PPN kosong "status setor PPN tidak diturunkan per baris (setoran dikompensasi)" |
| `FIN-DES-159` | **Hak akses dan menu.** Resource `FinanceTaxDeposit` dengan action `Read` (daftar, detail, ringkasan masa), `Create` (catat setoran, opsi rekening sumber), `Cancel` (batalkan setoran). Butir menu baru **Setoran Pajak** di grup baru **Pajak** di bawah Keuangan (`/finance/tax-deposits`) — disetujui bersama Revisi 25 (9 Desember 2026). Grup terpisah dipilih karena setoran pajak bukan transaksi A/R maupun A/P, dan grup itu kelak menampung fitur pajak lain |

**Asumsi desain yang dapat dikoreksi pemilik.**

| ID | Asumsi | Dasar |
|---|---|---|
| `A-FIN-PJK-10` | Jendela baca total masa = bulan masa sampai dua bulan sesudahnya. Pengesahan gaji, finalisasi tagihan, dan koreksi rutin biasanya selesai sebelum batas setor tanggal 15 dan lapor tanggal 20 bulan berikutnya | Payroll membukukan baris pada tanggal pengesahan (`PAY-BE-28` kriteria 6); `FIN-OQ-147` belum dijawab |
| `A-FIN-PJK-11` | Setoran dicatat sesudah bank menerbitkan NTPN. Tanggal setor tidak boleh mendahului awal masa pajaknya dan tidak boleh melewati hari ini | Setoran PPh 25 masa Agustus lazim dibayar Agustus atau paling lambat 15 September; setoran sebelum masanya dimulai tidak lazim |

**Contoh.** PPh 21 masa Juli 2027: Payroll Rp 13.000.000 (run Juli disahkan 2 Agustus) dan pembayaran jasa dokter Finance
Rp 2.000.000. Dodi mencatat setoran PPh 21 masa Juli Rp 15.000.000 tanggal 10 Agustus 2027, NTPN `0A1B2C3D4E5F6G7H`, dari
rekening operasional. Ringkasan masa Juli membaca Juli sampai September, menemukan total Rp 15.000.000, dan menampilkan
"Disetor 10 Agustus 2027". Bila Dodi keliru mengetik Rp 10.000.000, statusnya "Disetor sebagian"; ia membatalkan setoran
itu dengan alasan "nominal salah ketik", statusnya kembali "Belum disetor", lalu ia mencatat ulang Rp 15.000.000.

### Y.2 Tabel kepemilikan data

| Kelompok data | Modul pemilik | Dipakai revisi ini | Dibuat ulang |
|---|---|---|---|
| Setoran pajak (`FinTaxDeposit`) | Finance | Ya — tulis | Baru |
| Badan hukum (`MstLegalEntity`) | HR / Organisasi | Ya — baca (`IsDefault`, nama, NPWP) | Tidak |
| Rekening bank (`MstBankAccount`) | Finance Master Data | Ya — baca (aktif) | Tidak |
| Seri nomor | Platform `NumberSeriesManagement` | Ya — alokasi | Tidak |
| Transaksi pajak Payroll dan Billing | Payroll, Billing | Ya — baca lewat `IAccTaxTransactionSource` (`PAY-BE-28`, `BE-BKC-094`) | Tidak — Finance tidak menyentuh tabel `Prl*`/`Bil*` |
| Transaksi pajak Finance | Finance | Ya — baca lewat pembaca `BE-FIN-156` | Tidak |
| Interface dan enum Lampiran A | Accounting | Ya — mengimplementasikan | Tidak |
| Kejadian akuntansi setoran (`PEMBAYARAN-PAJAK-*`) | Finance → Accounting | **Tidak** — slice kejadian pajak (`FIN-OQ-156`) | — |

### Y.3 Class diagram

```mermaid
classDiagram
    class FinTaxDeposit {
        +Guid Id
        +string DepositNumber
        +Guid LegalEntityId
        +string DepositTaxType
        +int TaxPeriodYear
        +short TaxPeriodMonth
        +DateOnly DepositDate
        +string Ntpn
        +decimal Amount
        +Guid SourceBankAccountId
        +string? Notes
        +string? CancelReason
        +Guid RowVersion
    }
    class MstLegalEntity
    class MstBankAccount
    class FinanceTaxDepositService {
        +ListAsync()
        +GetAsync()
        +CreateAsync()
        +CancelAsync()
        +GetSourceBankAccountOptionsAsync()
    }
    class FinanceTaxPeriodSummaryService {
        +GetPeriodSummaryAsync()
        +GetDepositStatusesAsync()
    }
    class FinanceTaxDepositSource
    class FinanceTaxTransactionSource
    class IAccTaxDepositSource
    class IAccTaxTransactionSource
    FinTaxDeposit --> MstLegalEntity : LegalEntityId
    FinTaxDeposit --> MstBankAccount : SourceBankAccountId
    FinanceTaxDepositService --> FinTaxDeposit
    FinanceTaxPeriodSummaryService --> FinTaxDeposit
    FinanceTaxPeriodSummaryService ..> IAccTaxTransactionSource : modul lain
    FinanceTaxDepositSource ..|> IAccTaxDepositSource
    FinanceTaxTransactionSource ..|> IAccTaxTransactionSource
    FinanceTaxTransactionSource --> FinanceTaxPeriodSummaryService : status setor
    FinanceTaxDepositSource --> FinTaxDeposit
```

### Y.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi |
|---|---|---|---|---|---|
| `FinTaxDeposit` | Baru | `Areas/Corporate/FinanceManagement/Tax/Models/FinTaxDeposit.cs` | Aggregate setoran; konstanta `FinTaxDepositTypes` (delapan kode) di berkas yang sama | — | — |
| `FinTaxDepositConfiguration` | Baru | `Repositories/Configurations/Corporate/FinanceManagement/Tax/FinTaxDepositConfiguration.cs` | Panjang kolom, check, FK `Restrict`, index, unique parsial, token konkurensi `RowVersion` | — | — |
| `ApplicationDbContext` | Diperbarui | `Repositories/ApplicationDbContext.cs` | `DbSet<FinTaxDeposit> FinTaxDeposits` | — | — |
| `FinanceTaxDepositNumberGenerator` | Baru | `.../Tax/Services/FinanceTaxDepositNumberGenerator.cs` | `FIN-DES-155` | `FinanceTaxDepositService` | Tidak (allocator mengelola sendiri) |
| `FinanceTaxDepositService` | Baru | `.../Tax/Services/FinanceTaxDepositService.cs` | Daftar, detail, catat, batalkan, opsi rekening sumber; validasi `FIN-VAL-331`..`343`; audit | Controller | Ya — catat dan batalkan |
| `FinanceTaxPeriodSummaryService` | Baru | `.../Tax/Services/FinanceTaxPeriodSummaryService.cs` | `FIN-DES-156`: total per jenis, status turunan, pembanding PPN | Controller, `FinanceTaxTransactionSource` | Tidak (baca) |
| `FinanceTaxDepositSource` | Baru | `.../AccountingIntegration/Services/FinanceTaxDepositSource.cs` | `FIN-DES-157` | Accounting (DI) | Tidak (baca) |
| `FinanceTaxTransactionSource` | Diperbarui (lahir di `BE-FIN-156`) | `.../AccountingIntegration/Services/FinanceTaxTransactionSource.cs` | `FIN-DES-158` | Accounting (DI) | Tidak (baca) |
| `FinanceTaxDepositsController` | Baru | `.../Tax/Controllers/FinanceTaxDepositsController.cs` | Endpoint bagian Y kontrak API; `[AccessController(..., ControllerName = "FinanceTaxDeposit")]` | — | — |
| DTO | Baru | `.../Tax/Dtos/FinanceTaxDepositDtos.cs` | `TaxDepositListQuery` (PagedQuery), `TaxDepositListItem`, `TaxDepositDetail` (Response), `CreateTaxDepositRequest` (Create), `CancelTaxDepositRequest` (Status), `TaxPeriodSummaryResponse`, `TaxSourceBankAccountOption` (Option) | — | — |
| Registry hak akses | Baru | `.../Tax/FinanceTaxDepositExplicitPermissions.cs` (pola `FinanceMedicalServicePayableExplicitPermissions`) | Daftar action `Read`, `Create`, `Cancel` | — | — |
| `Program.cs` | Diperbarui | Root | `AddScoped` service, generator, `IAccTaxDepositSource` | — | — |

### Y.5 Arsitektur folder

```text
Areas/Corporate/FinanceManagement/
├── Tax/                                              Baru (submodul)
│   ├── Controllers/FinanceTaxDepositsController.cs   Baru
│   ├── Dtos/FinanceTaxDepositDtos.cs                 Baru
│   ├── Models/FinTaxDeposit.cs                       Baru
│   ├── Services/
│   │   ├── FinanceTaxDepositNumberGenerator.cs       Baru
│   │   ├── FinanceTaxDepositService.cs               Baru
│   │   └── FinanceTaxPeriodSummaryService.cs         Baru
│   └── FinanceTaxDepositExplicitPermissions.cs       Baru
└── AccountingIntegration/Services/
    ├── FinanceTaxDepositSource.cs                    Baru
    └── FinanceTaxTransactionSource.cs                Diperbarui (lahir di BE-FIN-156)
Repositories/Configurations/Corporate/FinanceManagement/Tax/
└── FinTaxDepositConfiguration.cs                     Baru
```

Penyimpangan yang ditemukan dan **tidak** ditiru: submodul Finance memakai dua ejaan folder DTO (`Dtos` di `Payable`,
`DTOs` di `AccountingIntegration`). Submodul baru mengikuti `Dtos` seperti `Payable`; perapian ejaan lama bukan bagian
revisi ini.

### Y.6 Status model dan migration

| Tabel | Status | Kolom berubah |
|---|---|---|
| `FinTaxDeposit` | Baru | Seluruh kolom — `data/data-dictionary.md` bagian Y |
| `MstLegalEntity`, `MstBankAccount` | Sudah ada | Tidak berubah; hanya dirujuk FK |

Migration `AddFinTaxDeposit` (NOT GENERATED, NOT RUN; dibuat dan diterapkan pemilik, `BE-FIN-158`). Tanpa henti
layanan: satu tabel baru, tanpa mengubah tabel lama. Data lama: tidak ada (register baru); setoran sebelum go-live
**tidak** dimigrasikan otomatis — bila pemilik ingin riwayat, petugas mencatatnya lewat layar. Mundur: `Down` menghapus
tabel. Urutan rilis: migration diterapkan **sebelum** build yang memuat `FinanceTaxDepositService` dijalankan ke
database bersama (tanpa tabel, endpoint register menghasilkan 503).

### Y.7 Data master dan konfigurasi awal

| Hal | Isi minimum | Jalur |
|---|---|---|
| Badan hukum utama | Tepat **satu** `MstLegalEntity` aktif dengan `IsDefault = true`, berisi NPWP (`TaxIdentificationNumber`) | HR › Master Data › Organisasi (badan hukum) |
| Rekening bank sumber | Minimal satu `MstBankAccount` aktif (rekening operasional pembayar pajak) | Finance › Master Data › Rekening Bank |
| Seri nomor `FIN_TAX_DEPOSIT` | Dialokasikan saat setoran pertama dicatat; builder memastikan perilaku allocator sama dengan kunci `FIN_RECEIVABLE_AR` (dibuat otomatis atau perlu didaftarkan) | Platform › Penomoran |
| Hak akses | `FinanceTaxDeposit:Read/Create/Cancel` ke peran Finance yang mengurus pajak | Administrator › Akses Role |

### Y.8 Yang sengaja tidak dibuat

| Dipertimbangkan | Alasan ditolak |
|---|---|
| Mengubah atau menghapus setoran | `FIN-DEC-295`: setoran keliru dibatalkan beralasan lalu dicatat ulang, riwayat utuh |
| Kolom status tersendiri (`Status`) | Batal sudah diwakili `IsCancel`/`CancelDateTime`/`CancelBy` milik `IdentityModel`; kolom kedua membuka peluang dua nilai yang bertentangan |
| Menyimpan status setor turunan per transaksi | Status berubah setiap kali transaksi atau setoran berubah di modul mana pun; disimpan = cepat basi. Dihitung saat dibaca (`FIN-DES-156`) |
| Status setor PPN per baris atau per masa dari kewajiban bersih | `FIN-DEC-306`; butuh amandemen kontrak tiga pemilik modul |
| Badan hukum dipilih petugas | Hanya satu badan hukum yang boleh dibukukan sampai `ACC-DEP-008` selesai (`AccountingLegalEntityGuard`) |
| Satu setoran untuk beberapa jenis atau masa | Satu baris = satu jenis × satu masa supaya status turunan sederhana; satu NTPN untuk beberapa kewajiban dicatat sebagai beberapa setoran (`FIN-DES-154`) |
| Persetujuan berjenjang setoran | Prinsip sederhana; bukti utama adalah NTPN dari bank, dan pembatalan meninggalkan jejak |
| Kejadian akuntansi `PEMBAYARAN-PAJAK-*` dan pembaliknya | Slice kejadian pajak (`FIN-DEC-309` butir 6, `FIN-OQ-156`). Saat slice itu dibangun, pembatalan setoran yang sudah berkejadian harus menerbitkan pembalik — dicatat sebagai syarat slice itu |
| Impor setoran dari Coretax atau berkas bank | Belum diminta; dapat menjadi `POST-MVP` |
| Mesin hitung pajak di register | Register hanya mencatat setoran; nominal pajak dihitung modul sumbernya |
