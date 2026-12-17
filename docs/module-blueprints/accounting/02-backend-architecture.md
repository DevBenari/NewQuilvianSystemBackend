# Accounting — Backend Architecture

| Field | Value |
|---|---|
| Blueprint ID | `ACC-BP-001` |
| Revision | `6` — 28 September 2026, bagian 23 (rekonsiliasi saldo subledger, `ACC-DEC-107`..`114`) ditambahkan, **approved Rizki, 28 September 2026 (`GATE-DESAIN-0928`)**; diagram 22.3 dan butir terbuka 22.6 dirapikan. Sebelumnya `5` — 24 September 2026, bagian 22 (amendment sesudah ratifikasi Finance) ditambahkan, approved Rizki, 24 September 2026 (`GATE-DESAIN-0924`). Sebelumnya `4` — dinaikkan 8 September 2026, bagian 14 sampai 21 (Phase 2) ditambahkan |
| Status | Bagian 1–13 (MVP): mengikuti approval `ACC-BP-001` revisi 5, 1 September 2026. Bagian 14–21 (Phase 2): **`approved`** — Rizki, 8 September 2026 |
| Cakupan | MVP tulang punggung akuntansi (`ACC-DEC-009`) **dan** Phase 2 (`ACC-PH-006`, bagian 14–21) |
| Bentuk blueprint | `SINGLE` — melanjutkan bentuk yang sudah melekat sejak approval, tidak dinilai ulang |
| `domain_architecture_readiness` | `DOMAIN_ARCHITECTURE_READY` — `ACC-DOMAIN-P2-0.1`, [evidence/09](evidence/09-phase2-hospital-domain-architecture.md) |
| Backend SHA | `aa837d784ff51cb2b889cf975ada3a204018f1f5` (branch `rizkiG`) |
| Frontend SHA | `fc49cc7714baa9a2c37ed6519fbaba5dffcbda99` (branch `RizkiV2`) — baseline **saat dokumen ini disusun**. Baseline blueprint kini `31a82c8` (`QuilvianIntegrationFrontend`); kutipan di bawah tetap berlaku, lihat `evidence/02-frontend-rebaseline-impact-scan.md` |
| Masukan | `00-interview-decisions.md@3`, `01-existing-capability-map.md@2` |
| Decision revision | `1.1` — `ACC-DEC-001` sampai `ACC-DEC-037` |
| Sumber konvensi | `AGENTS.md@aa837d7`, `backend-structure-rules.md` |

## Peringatan sebelum membaca

Dokumen ini **tidak memberi wewenang menulis kode**. Ia menetapkan bentuk target. Pembuatan
entity dan migration masih terblokir oleh `ACC-DEP-001` dan `ACC-DEP-002`; lihat
[05-prerequisite-readiness.md](05-prerequisite-readiness.md).

Seluruh nama kelas berawalan `Acc` di dokumen ini adalah **nama sementara**. Prefix penamaan
resmi belum terdaftar di registry kepemilikan modul. Yang sudah pasti adalah **bentuknya** —
kolom, kunci, relasi, dan aturannya. Bila lead mendaftarkan prefix lain, hanya namanya yang
berubah.

---

## 1. Keputusan gerbang: Accounting MVP diperlakukan sebagai kemampuan non-rumah-sakit

Skill penyusun blueprint mewajibkan bukti `requirement-completeness-gate` dan handoff
`hospital-domain-architect` **untuk kemampuan bisnis rumah sakit**. Keduanya belum dijalankan.
Karena itu klasifikasinya dinyatakan terbuka di sini, bukan dilewati diam-diam.

**Penilaian:** Accounting MVP diperlakukan sebagai kemampuan **korporat/keuangan umum**, bukan
kemampuan bisnis rumah sakit. Dasarnya:

| Uji | Hasil pada MVP |
|---|---|
| Memuat data pasien? | Tidak ada satu pun kolom pasien |
| Memuat isi klinis atau menyentuh keselamatan pasien? | Tidak |
| Melintasi bounded context lain? | Tidak — seluruh integrasi ditunda ke Phase 2 oleh `ACC-DEC-009` |
| Berdampak pada billing? | Tidak pada MVP; jalur Billing ada di Phase 2 |
| Apakah aturannya khas rumah sakit? | Tidak. Pembukuan berpasangan berlaku sama di industri mana pun |

Karena itu bounded context, batas aggregate, dan ownership pada dokumen ini ditetapkan di sini
dari bukti yang sudah disetujui — 37 keputusan `ACC-DEC-*` — sebagaimana diizinkan untuk
kemampuan non-rumah-sakit.

**Syarat yang mengikat penilaian ini:**

> Phase 2 Accounting **bukan** kemampuan non-rumah-sakit. Begitu modul ini menerima kejadian
> keuangan yang berasal dari tagihan pasien, ia melintasi bounded context Billing dan menyentuh
> data yang terikat pada kunjungan pasien. Sebelum Phase 2 dirancang,
> `requirement-completeness-gate` dan `hospital-domain-architect` **wajib** dijalankan lebih
> dahulu.

Satu hal lagi yang perlu dicatat jujur: folder tata kelola `docs/engineering/` dan `.codex/`
tidak ada di repository ini. `AGENTS.md`, yang menyatakan dirinya otoritatif untuk governance
level-repository, dapat dibaca dan diikuti. Yang tidak dapat dibaca hanyalah kontrak penamaan
QBE, dan konsekuensinya sudah ditangani sebagai `ACC-DEP-002` — penamaan memang sengaja tidak
dikunci di sini.

---

## 2. Bounded context dan ownership

Accounting adalah satu bounded context dengan tiga area di dalamnya. Pembagian mengikuti batas
aggregate, bukan sekadar pengelompokan menu.

| Area | Aggregate root | Invariant yang dijaga |
|---|---|---|
| Master Data Akuntansi | `AccChartOfAccount`, `AccJournalType` | Akun induk tidak menerima transaksi; kode akun unik per badan hukum; kode tidak berubah setelah dipakai |
| Journal Management | `AccJournal` | Total debit sama dengan total kredit; jurnal yang sudah disahkan tidak dapat diubah; pembuat bukan penyetuju |
| Accounting Period | `AccAccountingPeriod` | Pencatatan hanya masuk periode yang menerimanya; penutupan dan pembukaan kembali tercatat alasannya |

`AccJournal` adalah aggregate root yang membawahi `AccJournalLine` dan `AccJournalApproval`.
Barisnya **tidak** boleh diubah lewat endpoint tersendiri — selalu melalui jurnalnya, agar
keseimbangan tidak pernah dinilai setengah jalan.

### Batas transaksi database

| Operasi | Cakupan transaksi | Bila gagal di tengah |
|---|---|---|
| Simpan jurnal beserta barisnya | Satu transaksi mencakup header dan seluruh baris | Seluruhnya dibatalkan; tidak ada jurnal tanpa baris |
| Sahkan jurnal | Satu transaksi: ubah status, isi `PostedBy`/`PostedAt`, tulis riwayat persetujuan | Status tidak berubah sama sekali |
| Balik jurnal | Satu transaksi: buat jurnal pembalik beserta barisnya, tautkan ke jurnal asal | Tidak ada jurnal pembalik separuh jadi |
| Tutup periode | Satu transaksi: ubah status periode, catat alasan | Periode tetap pada status semula |

### Buku besar tidak disimpan sebagai tabel

Buku besar **dihitung** dari baris jurnal berstatus `Posted`, bukan disimpan sebagai tabel
tersendiri. Alasannya:

1. Tidak mungkin ada selisih antara jurnal dan buku besar, karena keduanya satu sumber.
2. `ACC-DEC-018` memulai sistem dari saldo awal saja, tanpa memindahkan riwayat lama, sehingga
   jumlah baris pada tahun pertama kecil.

**Contoh perhitungannya.** Saldo akhir akun `5-1001 Beban Obat` untuk badan hukum A pada periode
`2026-09` adalah jumlah seluruh `DebitAmount` dikurangi jumlah seluruh `CreditAmount` pada baris
jurnal berstatus `Posted` yang tanggal akuntansinya sampai 30 September 2026. Bila ada tiga
jurnal yang masing-masing mendebit Rp 3.000.000, mendebit Rp 1.500.000, dan mengkredit
Rp 500.000, maka saldonya Rp 4.000.000.

Bila kelak pengukuran nyata menunjukkan laporan melambat, tabel ringkasan saldo per akun per
periode ditambahkan sebagai optimasi — dan itu keputusan teknis, bukan keputusan bisnis.

### Saldo awal adalah jurnal, bukan tabel tersendiri

`ACC-DEC-018` menetapkan sistem dimulai dari saldo awal. Saldo awal diwujudkan sebagai **satu
jurnal biasa** berjenis `SA` (Saldo Awal), bukan tabel terpisah. Keuntungannya: saldo awal
otomatis tunduk pada aturan keseimbangan, otomatis masuk jejak audit, dan otomatis tampil di
buku besar tanpa kode khusus.

`ACC-DEC-033` menuntut pengesahan oleh Accounting Manager dengan persetujuan pimpinan keuangan.
Itu diwujudkan lewat `AccJournalType.RequiresApproval` bernilai benar pada jenis `SA`, ditambah
hak akses `Journal : Post` yang memang hanya dimiliki Manager.

---

## 3. Tabel kepemilikan data

Ini pertahanan paling langsung terhadap duplikasi entity.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Daftar akun (COA) | **Accounting** | Ya | Ya — memang milik modul ini (`ACC-DEC-002`) |
| Jurnal dan baris jurnal | **Accounting** | Ya | Ya — memang milik modul ini |
| Riwayat persetujuan jurnal | **Accounting** | Ya | Ya — data bisnis, bukan sekadar log |
| Periode akuntansi | **Accounting** | Ya | Ya — memang milik modul ini |
| Jenis jurnal | **Accounting** | Ya | Ya — master khusus akuntansi |
| Buku besar | **Accounting** | Ya | **Tidak** — dihitung dari baris jurnal |
| Cost Center | Corporate / Human Resource / Master Data / Organization | Ya | **Tidak** — dirujuk lewat `CostCenterId` |
| Badan hukum (`MstLegalEntity`) | Corporate / Master Data | Ya | **Tidak** — dirujuk lewat `LegalEntityId` |
| Lokasi rumah sakit (`MstHospitalSite`) | Corporate / Master Data | Tidak pada MVP | **Tidak** |
| Departemen dan unit organisasi | Corporate / Human Resource | Tidak langsung | **Tidak** — dicapai lewat `MstCostCenter` |
| Pengguna dan hak akses | Platform | Ya | **Tidak** — memakai mekanisme yang ada |
| Jejak audit teknis | Platform (`LoggerService`) | Ya | **Tidak** — memakai layanan yang ada |
| Faktur, item tagihan, pembayaran pasien | Billing dan Kasir | Tidak pada MVP | **Tidak** — dilarang `ACC-DEC-004` |
| Piutang dan utang operasional | Finance | Tidak pada MVP | **Tidak** — dilarang `ACC-DEC-003` |

---

## 4. Class diagram

Dipecah per area agar satu diagram muat dibaca dalam satu layar.

### 4.1 Master Data Akuntansi

```mermaid
classDiagram
    class AccChartOfAccount {
        +Guid Id
        +Guid LegalEntityId
        +string AccountCode
        +string AccountName
        +Guid ParentAccountId
        +int AccountLevel
        +AccountType AccountType
        +NormalBalance NormalBalance
        +bool IsPostable
        +bool IsActive
        +bool IsControlAccount
    }
    class AccJournalType {
        +Guid Id
        +string JournalTypeCode
        +string JournalTypeName
        +string NumberPrefix
        +bool RequiresApproval
        +bool IsSystemType
        +bool IsActive
    }
    class MstLegalEntity {
        +Guid Id
    }
    MstLegalEntity "1" --> "0..*" AccChartOfAccount : membatasi buku
    AccChartOfAccount "0..1" --> "0..*" AccChartOfAccount : induk-anak
```

### 4.2 Journal Management

```mermaid
classDiagram
    class AccJournal {
        +Guid Id
        +Guid LegalEntityId
        +string JournalNumber
        +Guid JournalTypeId
        +Guid AccountingPeriodId
        +DateTime AccountingDate
        +JournalStatus JournalStatus
        +decimal TotalDebit
        +decimal TotalCredit
        +Guid ReversalOfJournalId
        +JournalCorrectionType CorrectionType
    }
    class AccJournalLine {
        +Guid Id
        +Guid JournalId
        +int LineNumber
        +Guid AccountId
        +Guid CostCenterId
        +decimal DebitAmount
        +decimal CreditAmount
    }
    class AccJournalApproval {
        +Guid Id
        +Guid JournalId
        +JournalApprovalAction ApprovalAction
        +Guid ActionBy
        +DateTime ActionAt
        +string Reason
    }
    AccJournal "1" --> "2..*" AccJournalLine : memiliki
    AccJournal "1" --> "0..*" AccJournalApproval : riwayat
    AccJournal "0..1" --> "0..1" AccJournal : membalik
```

### 4.3 Accounting Period

```mermaid
classDiagram
    class AccAccountingPeriod {
        +Guid Id
        +Guid LegalEntityId
        +string PeriodCode
        +int FiscalYear
        +int PeriodMonth
        +DateTime StartDate
        +DateTime EndDate
        +AccountingPeriodStatus PeriodStatus
        +string LastReasonNote
    }
    class AccJournal {
        +Guid AccountingPeriodId
    }
    AccAccountingPeriod "1" --> "0..*" AccJournal : menampung
```

### 4.4 Layanan dan controller

```mermaid
classDiagram
    class ChartOfAccountController
    class JournalController
    class AccountingPeriodController
    class GeneralLedgerController
    class AccChartOfAccountService
    class AccJournalService
    class AccAccountingPeriodService
    class AccGeneralLedgerService
    class LoggerService

    ChartOfAccountController --> AccChartOfAccountService
    JournalController --> AccJournalService
    JournalController --> AccAccountingPeriodService
    AccountingPeriodController --> AccAccountingPeriodService
    GeneralLedgerController --> AccGeneralLedgerService
    AccJournalService --> LoggerService
    AccAccountingPeriodService --> LoggerService
```

---

## 5. Penjelasan setiap class

### 5.1 `AccChartOfAccount`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` |
| Kategori | Master akuntansi |
| Tanggung jawab utama | Menyimpan satu akun pada daftar akun. Setiap akun adalah "laci" tempat rupiah digolongkan. Akun tersusun bertingkat: akun induk hanya menjumlahkan, akun paling bawah yang menerima transaksi |
| Field penting | `LegalEntityId`, `AccountCode`, `AccountName`, `ParentAccountId`, `AccountLevel`, `AccountType`, `NormalBalance`, `IsPostable`, `IsActive` |
| Navigation property dan relasi | Menunjuk `MstLegalEntity`; menunjuk dirinya sendiri lewat `ParentAccountId`; dirujuk banyak `AccJournalLine` |
| Pemakaian dalam alur bisnis | Dipakai saat petugas memilih akun pada baris jurnal, dan saat buku besar dikelompokkan |
| Catatan desain | `IsPostable` **tidak** boleh bernilai benar bila akun punya anak (`ACC-DEC-022`). `AccountCode` tidak boleh diubah setelah akun punya baris jurnal berstatus `Posted` (`ACC-DEC-023`). Akun tidak boleh dinonaktifkan bila saldonya belum nol (`ACC-DEC-024`). Kewajiban Cost Center **diturunkan** dari `AccountType == Expense`, tidak disimpan sebagai kolom tersendiri, agar tidak ada dua sumber kebenaran |
| Ekuivalen model lama | — |

### 5.2 `AccJournalType`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/MasterData/JournalType/Models/AccJournalType.cs` |
| Kategori | Master akuntansi |
| Tanggung jawab utama | Menyimpan jenis jurnal beserta aturan alurnya. Inilah yang mewujudkan `ACC-DEC-010`, yaitu alur berbeda menurut jenis jurnal |
| Field penting | `JournalTypeCode`, `JournalTypeName`, `NumberPrefix`, `RequiresApproval`, `IsSystemType`, `IsActive` |
| Navigation property dan relasi | Dirujuk banyak `AccJournal` |
| Pemakaian dalam alur bisnis | Dipilih petugas saat membuat jurnal; menentukan awalan nomor dan apakah jurnal perlu disetujui |
| Catatan desain | Berlaku lintas badan hukum, jadi **tidak** punya `LegalEntityId` — jenis jurnal bersifat struktural. `IsSystemType` menandai jenis yang tidak boleh dihapus pengguna, yaitu Jurnal Pembalik dan Saldo Awal |
| Ekuivalen model lama | — |

### 5.3 `AccAccountingPeriod`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/AccountingPeriod/Models/AccAccountingPeriod.cs` |
| Kategori | Transaksi akuntansi |
| Tanggung jawab utama | Menyimpan satu periode akuntansi beserta statusnya. Periode inilah yang mengunci pembukuan agar angka yang sudah dilaporkan tidak berubah diam-diam |
| Field penting | `LegalEntityId`, `PeriodCode`, `FiscalYear`, `PeriodMonth`, `StartDate`, `EndDate`, `PeriodStatus`, `ClosedBy`, `ClosedAt`, `ReopenedBy`, `ReopenedAt`, `LastReasonNote` |
| Navigation property dan relasi | Menunjuk `MstLegalEntity`; menampung banyak `AccJournal` |
| Pemakaian dalam alur bisnis | Diperiksa setiap kali jurnal disahkan; diubah statusnya saat tutup buku |
| Catatan desain | Periode bulanan mengikuti tahun kalender (`ACC-DEC-013`), sehingga `PeriodCode` berbentuk `2026-09`. Tiga status sesuai `ACC-DEC-012`. Riwayat penuh penutupan dan pembukaan kembali disimpan `LoggerService`; kolom pada tabel ini hanya menyimpan keadaan terakhir, agar tidak menduplikasi jejak audit |
| Ekuivalen model lama | — |

### 5.4 `AccJournal`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/JournalManagement/Models/AccJournal.cs` |
| Kategori | Transaksi akuntansi — aggregate root |
| Tanggung jawab utama | Menyimpan kepala satu catatan transaksi akuntansi: nomor, tanggal, jenis, status, dan siapa yang mengerjakan setiap tahapnya |
| Field penting | `LegalEntityId`, `JournalNumber`, `JournalTypeId`, `AccountingPeriodId`, `DocumentNumber`, `DocumentDate`, `AccountingDate`, `Description`, `JournalStatus`, `TotalDebit`, `TotalCredit`, `SubmittedBy`, `SubmittedAt`, `ApprovedBy`, `ApprovedAt`, `PostedBy`, `PostedAt`, `RejectionReason`, `ReversalOfJournalId`, `CorrectionType` |
| Navigation property dan relasi | Menunjuk `MstLegalEntity`, `AccJournalType`, `AccAccountingPeriod`; memiliki banyak `AccJournalLine` dan `AccJournalApproval`; menunjuk dirinya sendiri lewat `ReversalOfJournalId` |
| Pemakaian dalam alur bisnis | Dibuat petugas akuntansi, diajukan, disetujui, lalu disahkan. Setelah disahkan tidak dapat diubah |
| Catatan desain | `TotalDebit` dan `TotalCredit` adalah **salinan untuk mempercepat tampilan daftar**, bukan sumber kebenaran. Keduanya dihitung ulang dari baris setiap kali baris berubah, dan dihitung ulang **sekali lagi saat pengesahan**. Nilai yang dipakai memutuskan boleh atau tidaknya pengesahan selalu hasil hitungan dari baris, bukan isi kolom ini. Satu jurnal **tidak boleh** mencampur dua badan hukum (`ACC-DEC-037`): seluruh barisnya harus menunjuk akun milik `LegalEntityId` yang sama dengan jurnalnya |
| Ekuivalen model lama | — |

### 5.5 `AccJournalLine`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/JournalManagement/Models/AccJournalLine.cs` |
| Kategori | Transaksi akuntansi |
| Tanggung jawab utama | Menyimpan satu baris jurnal: akun mana, sisi debit atau kredit, berapa nilainya, dan unit biaya mana yang menanggung |
| Field penting | `JournalId`, `LineNumber`, `AccountId`, `CostCenterId`, `Description`, `DebitAmount`, `CreditAmount` |
| Navigation property dan relasi | Milik `AccJournal`; menunjuk `AccChartOfAccount`; menunjuk `MstCostCenter` |
| Pemakaian dalam alur bisnis | Diisi petugas saat menyusun jurnal; dijumlahkan untuk memeriksa keseimbangan; menjadi sumber tunggal buku besar |
| Catatan desain | Tepat satu dari `DebitAmount` atau `CreditAmount` harus lebih besar dari nol dan yang lain nol — satu baris tidak boleh mengisi keduanya. `CostCenterId` wajib bila akunnya berjenis beban (`ACC-DEC-019`), dan **tidak boleh** dibuatkan master sendiri karena `MstCostCenter` sudah ada. Tidak ada kolom mata uang maupun kurs (`ACC-DEC-020`) |
| Ekuivalen model lama | — |

### 5.6 `AccJournalApproval`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/JournalManagement/Models/AccJournalApproval.cs` |
| Kategori | Transaksi akuntansi |
| Tanggung jawab utama | Menyimpan riwayat setiap tindakan pada sebuah jurnal: diajukan, disetujui, ditolak, disahkan, dibalik. Berbeda dari log teknis, riwayat ini ditampilkan kepada pengguna di layar rincian jurnal |
| Field penting | `JournalId`, `ApprovalAction`, `ActionBy`, `ActionAt`, `Reason` |
| Navigation property dan relasi | Milik `AccJournal` |
| Pemakaian dalam alur bisnis | Ditulis otomatis setiap kali status jurnal berubah; dibaca auditor dan penyetuju |
| Catatan desain | Baris pada tabel ini **tidak pernah** diubah atau dihapus. `Reason` wajib diisi untuk tindakan penolakan dan pembalikan. Tabel ini menjawab pertanyaan audit "siapa menyetujui apa" tanpa harus membaca log teknis |
| Ekuivalen model lama | — |

### 5.7 `AccChartOfAccountService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menjaga aturan daftar akun: akun induk tidak menerima transaksi, kode tidak berubah setelah dipakai, akun bersaldo tidak boleh dinonaktifkan |
| Dipanggil oleh | `ChartOfAccountController` |
| Membuka transaksi database | Ya, saat menambah atau mengubah akun yang mengubah susunan induk-anak |
| Catatan desain | Tanpa interface, didaftarkan `AddScoped<AccChartOfAccountService>()`, di-inject langsung ke constructor controller — mengikuti pola yang berlaku di repository |

### 5.8 `AccJournalService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/JournalManagement/Services/AccJournalService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Mengurus seluruh daur hidup jurnal: menyimpan beserta barisnya, memeriksa keseimbangan, mengajukan, menyetujui, menolak, mengesahkan, membalik, dan membangkitkan nomor jurnal |
| Dipanggil oleh | `JournalController` |
| Membuka transaksi database | Ya, pada setiap perubahan status dan pada penyimpanan jurnal beserta barisnya |
| Catatan desain | Inilah tempat `ACC-DEC-016` ditegakkan: persetujuan ditolak bila `ActionBy` sama dengan `CreateBy` jurnal. Nomor jurnal dibangkitkan **saat penyimpanan**, bukan saat layar dibuka, dan tanpa penguncian antrean nomor sesuai `ACC-DEC-014`. Larangan menghapus jurnal yang sudah disahkan — termasuk lewat penandaan `IsDelete` — ditegakkan di sini, bukan diserahkan pada kebiasaan pemanggil |

### 5.9 `AccAccountingPeriodService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/AccountingPeriod/Services/AccAccountingPeriodService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Membangkitkan periode satu tahun buku, menutup, dan membuka kembali periode. Menyediakan pemeriksaan "apakah periode ini masih menerima pencatatan" yang dipakai `AccJournalService` |
| Dipanggil oleh | `AccountingPeriodController`, dan `AccJournalService` saat mengesahkan jurnal |
| Membuka transaksi database | Ya, saat menutup dan membuka kembali periode |
| Catatan desain | Pemeriksaan penerimaan pencatatan dibuat `public static` dengan `ApplicationDbContext` sebagai parameter, agar dapat dipakai controller maupun service lain **tanpa menambah baris registrasi baru** — mengikuti pola `EmergencyVisitService.PeriksaJenisEncounter` yang sudah ada di repository |

### 5.10 `AccGeneralLedgerService`

| Aspek | Penjelasan |
|---|---|
| **Status** | `Baru` |
| **Lokasi file** | `Areas/Corporate/AccountingManagement/GeneralLedger/Services/AccGeneralLedgerService.cs` |
| Kategori | Service |
| Tanggung jawab utama | Menghitung mutasi buku besar, saldo berjalan, dan neraca saldo dari baris jurnal berstatus `Posted` |
| Dipanggil oleh | `GeneralLedgerController` |
| Membuka transaksi database | Tidak — hanya membaca, memakai `AsNoTracking` |
| Catatan desain | Seluruh perhitungan menyaring `JournalStatus == Posted` dan `LegalEntityId`. Laporan **tidak boleh** mencampur jurnal yang sudah dan belum disahkan |

### 5.11 Controller

| Controller | Status | Lokasi file | Service yang dipakai | Endpoint yang diurus |
|---|---|---|---|---|
| `ChartOfAccountController` | `Baru` | `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | `AccChartOfAccountService` | Daftar, rincian, susunan pohon, opsi, tambah, ubah, nonaktifkan akun |
| `JournalTypeController` | `Baru` | `Areas/Corporate/AccountingManagement/MasterData/JournalType/Controllers/JournalTypeController.cs` | — | CRUD sederhana, memakai `ApplicationDbContext` langsung sesuai konvensi |
| `JournalController` | `Baru` | `Areas/Corporate/AccountingManagement/JournalManagement/Controllers/JournalController.cs` | `AccJournalService`, `AccAccountingPeriodService` | Daftar, rincian, buat, ubah, hapus draft, ajukan, setujui, tolak, sahkan, balik |
| `AccountingPeriodController` | `Baru` | `Areas/Corporate/AccountingManagement/AccountingPeriod/Controllers/AccountingPeriodController.cs` | `AccAccountingPeriodService` | Daftar periode, periode berjalan, bangkitkan setahun, tutup, buka kembali |
| `GeneralLedgerController` | `Baru` | `Areas/Corporate/AccountingManagement/GeneralLedger/Controllers/GeneralLedgerController.cs` | `AccGeneralLedgerService` | Mutasi buku besar, neraca saldo, saldo per akun |

`JournalTypeController` sengaja tidak memakai service, karena isinya CRUD sederhana tanpa aturan
bisnis lintas tabel. Ini sesuai konvensi yang berlaku di repository.

---

## 5b. Di mana proses bisnis dan aturannya ditulis

Dokumen ini sengaja **tidak** mengulang alur proses, transisi status, maupun aturan validasi.
Ketiganya punya berkas sendiri, supaya tidak ada dua salinan yang lama-lama berbeda.

| Yang dicari | Berkasnya |
|---|---|
| Alur bisnis dari kejadian sampai laporan, langkah demi langkah | [04-prd-to-mvp.md](04-prd-to-mvp.md) bagian 9 |
| Perpindahan status jurnal dan periode, termasuk yang **tidak** sah | [contracts/state-transition-matrix.md](contracts/state-transition-matrix.md) |
| Aturan validasi beserta pesan untuk pengguna | [contracts/validation-matrix.md](contracts/validation-matrix.md) |
| Daftar endpoint bergaya Swagger | [contracts/api-contract.md](contracts/api-contract.md) |
| Hak akses dan apa yang dicatat logger | [contracts/permission-audit-matrix.md](contracts/permission-audit-matrix.md) |
| Kolom, tipe, index, dan bentuk DDL | [erd/data-dictionary.md](erd/data-dictionary.md) |
| Skenario pengujian, termasuk jalur gagal | [testing/acceptance-test-matrix.md](testing/acceptance-test-matrix.md) |

---

## 6. Arsitektur folder

```text
Areas/Corporate/AccountingManagement/                    # Baru — seluruh isi
├── MasterData/
│   ├── ChartOfAccount/
│   │   ├── Controllers/ChartOfAccountController.cs      # Baru
│   │   ├── DTOs/ChartOfAccountDtos.cs                   # Baru
│   │   ├── Enums/AccountType.cs                         # Baru
│   │   ├── Enums/NormalBalance.cs                       # Baru
│   │   ├── Models/AccChartOfAccount.cs                  # Baru
│   │   └── Services/AccChartOfAccountService.cs         # Baru
│   └── JournalType/
│       ├── Controllers/JournalTypeController.cs         # Baru
│       ├── DTOs/JournalTypeDtos.cs                      # Baru
│       └── Models/AccJournalType.cs                     # Baru
├── JournalManagement/
│   ├── Controllers/JournalController.cs                 # Baru
│   ├── DTOs/JournalDtos.cs                              # Baru
│   ├── Enums/JournalStatus.cs                           # Baru
│   ├── Enums/JournalApprovalAction.cs                   # Baru
│   ├── Enums/JournalCorrectionType.cs                   # Baru
│   ├── Models/AccJournal.cs                             # Baru
│   ├── Models/AccJournalLine.cs                         # Baru
│   ├── Models/AccJournalApproval.cs                     # Baru
│   └── Services/AccJournalService.cs                    # Baru
├── AccountingPeriod/
│   ├── Controllers/AccountingPeriodController.cs        # Baru
│   ├── DTOs/AccountingPeriodDtos.cs                     # Baru
│   ├── Enums/AccountingPeriodStatus.cs                  # Baru
│   ├── Models/AccAccountingPeriod.cs                    # Baru
│   └── Services/AccAccountingPeriodService.cs           # Baru
└── GeneralLedger/
    ├── Controllers/GeneralLedgerController.cs           # Baru
    ├── DTOs/GeneralLedgerDtos.cs                        # Baru
    └── Services/AccGeneralLedgerService.cs              # Baru

Repositories/Configurations/Corporate/AccountingManagement/   # Baru
├── MasterData/AccChartOfAccountConfiguration.cs         # Baru
├── MasterData/AccJournalTypeConfiguration.cs            # Baru
├── JournalManagement/AccJournalConfiguration.cs         # Baru
├── JournalManagement/AccJournalLineConfiguration.cs     # Baru
├── JournalManagement/AccJournalApprovalConfiguration.cs # Baru
└── AccountingPeriod/AccAccountingPeriodConfiguration.cs # Baru

Repositories/ApplicationDbContext.cs                     # Diperbarui — 6 baris DbSet
Program.cs                                               # Diperbarui — 4 baris AddScoped
Migrations/                                              # Baru — satu migration, TERBLOKIR
```

Tiga hal yang mudah salah dan sengaja ditegaskan:

1. **Berkas configuration tidak berada di dalam `Areas/`.** Ia terpisah di
   `Repositories/Configurations/Corporate/AccountingManagement/`. Pola ini diambil apa adanya
   dari `Repositories/Configurations/Corporate/HumanResource/MasterData/Organization/MstCostCenterConfiguration.cs@aa837d7`.
2. **Nama domain di folder configuration adalah `Corporate`**, sama seperti di `Areas/`. Ini
   berbeda dari `HealthService` (tunggal) yang merupakan utang teknis modul lain — **jangan
   ditiru**.
3. **Folder controller memakai bentuk jamak `Controllers/`.** Bentuk tunggal `Controller/` yang
   ada di modul IGD adalah utang teknis dan tidak boleh ditiru.

### Tentang menyentuh `Program.cs`

Modul ini menambahkan **empat baris** `AddScoped<TService>()` ke `Program.cs`. Ini memang
diperlukan dan sesuai konvensi — sudah ada 164 baris sejenis di sana.

Yang **tidak** boleh ditambahkan ke `Program.cs`: pemanggilan seeder, logika startup, atau
konfigurasi khusus Accounting. Kebutuhan semacam itu diselesaikan di dalam
`Areas/Corporate/AccountingManagement/`. Bila sebuah logika perlu dipakai controller dan service
sekaligus tanpa menambah registrasi baru, pakai `public static` pada service yang sudah
terdaftar dan oper `ApplicationDbContext` sebagai parameter.

---

## 7. Status model dan dampak migration

| Model | Status | Kolom yang berubah | Dampak migration |
|---|---|---|---|
| `AccChartOfAccount` | `Baru` | Seluruh kolom baru | `CreateTable` + 2 index |
| `AccJournalType` | `Baru` | Seluruh kolom baru | `CreateTable` + 1 unique index |
| `AccAccountingPeriod` | `Baru` | Seluruh kolom baru | `CreateTable` + 1 unique index |
| `AccJournal` | `Baru` | Seluruh kolom baru | `CreateTable` + 4 index |
| `AccJournalLine` | `Baru` | Seluruh kolom baru | `CreateTable` + 3 index |
| `AccJournalApproval` | `Baru` | Seluruh kolom baru | `CreateTable` + 1 index |
| `MstCostCenter` | `Sudah ada` | **Tidak ada perubahan** | Hanya menjadi tujuan foreign key baru |
| `MstLegalEntity` | `Sudah ada` | **Tidak ada perubahan** | Hanya menjadi tujuan foreign key baru |
| `ApplicationDbContext` | `Diperbarui` | Menambah 6 properti `DbSet` | Tidak menghasilkan operasi tabel tersendiri |

Tidak ada satu pun tabel milik modul lain yang diubah. Ini penting: seluruh dampak migration
Accounting seharusnya berupa tujuh `CreateTable` beserta index dan foreign key-nya. **Bila
migration yang dihasilkan memuat operasi di luar itu, hentikan** — artinya `ACC-DEP-001` belum
selesai.

---

## 8. Rencana migration

**Status: TERBLOKIR oleh `ACC-DEP-002` saja.** `ACC-DEP-001` sudah selesai pada 30 Agustus 2026 dan
diverifikasi 1 September 2026 — snapshot `aa837d7` berisi 530 blok dengan 28 `Bil`, identik dengan
`origin/QuilvianIntegrationBackend@c081939`.

| Langkah | Isi | Tanpa mematikan layanan? | Cara mundur |
|---|---|:---:|---|
| 1 | ~~Pemulihan snapshot model EF bersama~~ | — | **Sudah selesai** 30 Agustus 2026 |
| 2 | Pendaftaran prefix `Acc` di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` | — | Prasyarat, bukan migration. **Satu-satunya yang tersisa** |
| 3 | Buat tujuh tabel Accounting beserta index dan foreign key | Ya — seluruhnya tabel baru, tidak ada tabel berjalan yang disentuh | `DROP TABLE` ketujuh tabel; aman karena belum ada modul lain yang bergantung |
| 4 | Isi data master awal (lihat bagian 9) | Ya | Hapus baris master yang baru diisi |
| 5 | Buat jurnal Saldo Awal lewat aplikasi, bukan lewat skrip | Ya | Batalkan lewat jurnal pembalik, sesuai `ACC-DEC-006` |

Pengisian data lama tidak diperlukan, karena `ACC-DEC-018` memulai sistem dari saldo awal saja
tanpa memindahkan riwayat jurnal lama.

**Pemeriksaan wajib sebelum migration diterima.** Setelah `dotnet ef migrations add` dijalankan,
buka berkas migration yang dihasilkan lalu hitung operasinya. Yang benar hanya tujuh `CreateTable`
bernama `Acc*` beserta index dan foreign key-nya. Bila muncul operasi bernama `Bil*`, `Opr*`,
atau `Mst*`, berarti snapshot masih rusak — buang migration itu dan laporkan ke lead.

Pembuatan maupun penjalanan migration dilakukan sendiri oleh owner modul dengan wewenang
terpisah. Dokumen ini tidak memberi wewenang itu.

---

## 9. Rencana data master awal

Modul dengan tabel master kosong tidak dapat dipakai sama sekali. Berikut isi minimumnya.

### 9.1 `AccJournalType` — empat jenis

| Kode | Nama | Awalan nomor | Perlu persetujuan | Jenis sistem | Sumber nilai |
|---|---|---|:---:|:---:|---|
| `JU` | Jurnal Umum | `JU` | Ya | Tidak | Kebijakan akuntansi, `ACC-DEC-010` |
| `JP` | Jurnal Penyesuaian | `JP` | Ya | Tidak | Kebijakan akuntansi, `ACC-DEC-017` |
| `JB` | Jurnal Pembalik | `JB` | Ya | **Ya** | Dibuat sistem saat pembalikan, `ACC-DEC-029` |
| `SA` | Saldo Awal | `SA` | Ya | **Ya** | `ACC-DEC-018`, `ACC-DEC-033` |

Awalan nomor **wajib** berasal dari master ini, dan tidak boleh ditulis langsung di dalam
controller maupun frontend.

### 9.2 `AccAccountingPeriod` — dua belas periode per tahun buku

Dibangkitkan sekaligus lewat endpoint `POST /generate`, bukan diisi satu per satu. Contoh untuk
tahun buku 2027 pada satu badan hukum:

| `PeriodCode` | `FiscalYear` | `PeriodMonth` | `StartDate` | `EndDate` | Status awal |
|---|---:|---:|---|---|---|
| `2027-01` | 2027 | 1 | 1 Januari 2027 | 31 Januari 2027 | `Open` |
| `2027-02` | 2027 | 2 | 1 Februari 2027 | 28 Februari 2027 | `Open` |
| … | … | … | … | … | `Open` |
| `2027-12` | 2027 | 12 | 1 Desember 2027 | 31 Desember 2027 | `Open` |

Tahun kabisat ditangani perhitungan tanggal, bukan didaftar manual.

### 9.3 `AccChartOfAccount` — kerangka minimum lima kelompok

Daftar akun lengkap adalah kebijakan akuntansi rumah sakit dan **wajib disusun pemilik proses**,
bukan dikarang di sini. Yang dapat dipastikan hanya kerangka tingkat pertamanya, karena ia
mengikuti klasifikasi laporan keuangan yang baku:

| Kode | Nama | Jenis | Saldo normal | Menerima transaksi |
|---|---|---|---|:---:|
| `1` | Aset | `Asset` | Debit | Tidak |
| `2` | Liabilitas | `Liability` | Kredit | Tidak |
| `3` | Ekuitas | `Equity` | Kredit | Tidak |
| `4` | Pendapatan | `Revenue` | Kredit | Tidak |
| `5` | Beban | `Expense` | Debit | Tidak |

Kelimanya berstatus tidak menerima transaksi, sesuai `ACC-DEC-022`. Akun turunannya diisi
pemilik proses sebelum modul dipakai, dan wajib dibuat per badan hukum sesuai `ACC-DEC-037`.

**Contoh turunan yang wajar**, sebagai gambaran saja dan bukan keputusan: `1-1001 Kas Besar`,
`1-1201 Piutang Penjamin`, `4-1001 Pendapatan Rawat Inap`, `5-1001 Beban Obat`. Yang berjenis
`Expense` akan mewajibkan Cost Center pada setiap baris jurnalnya.

---

## 10. Yang sengaja tidak dibuat

Bagian ini mencegah orang berikutnya mengusulkan ulang hal yang sama.

| Yang ditolak | Alasan |
|---|---|
| Tabel Cost Center milik Accounting | `MstCostCenter` sudah ada di `Areas/Corporate/HumanResource/MasterData/Organization/Models/`, lengkap dengan `LegalEntityId` dan bahkan kolom `AccountingCode`. Dirujuk lewat `CostCenterId` |
| Tabel badan hukum milik Accounting | `MstLegalEntity` sudah ada dan dipakai 83 berkas di domain Corporate |
| Tabel buku besar tersendiri | Buku besar dihitung dari baris jurnal berstatus `Posted`. Tabel terpisah menambah risiko selisih tanpa manfaat pada volume MVP |
| Tabel saldo awal tersendiri | Saldo awal diwujudkan sebagai jurnal berjenis `SA`, sehingga otomatis tunduk pada aturan keseimbangan dan jejak audit |
| Tabel jejak audit milik Accounting | `Services/Logging/LoggerService.cs` sudah ada dan dipakai seluruh modul. `AccJournalApproval` bukan penggantinya — ia data bisnis yang ditampilkan ke pengguna, bukan log teknis |
| `DbContext` khusus Accounting | `AGENTS.md` menetapkan satu `ApplicationDbContext` untuk seluruh aplikasi |
| Lapisan repository atau interface service | Repository ini memakai `ApplicationDbContext` langsung, dan service tanpa interface. Menambah abstraksi baru melanggar konvensi yang berlaku |
| Kolom `RequiresCostCenter` pada `AccChartOfAccount` | Kewajiban Cost Center diturunkan dari `AccountType == Expense` sesuai `ACC-DEC-019`. Kolom tersendiri menciptakan sumber kebenaran kedua yang bisa bertentangan |
| ~~Kolom penanda control account~~ | **DIBATALKAN 9 September 2026 oleh `ACC-DEC-064`.** Kolom `IsControlAccount` **dibuat**. Berbeda dari baris di atasnya, penanda ini **tidak dapat diturunkan** dari data lain: `Kas Kasir` dan `Piutang` sama-sama berjenis `Asset`, tetapi tidak setiap akun `Asset` adalah control account. Tidak ada sumber kebenaran kedua yang mungkin bertentangan, karena memang tidak ada sumber pertama |
| Kolom mata uang, kurs, dan selisih kurs | Dilarang `ACC-DEC-020`; rilis pertama hanya rupiah |
| Kolom `SourceDomain` dan `SourceTransactionId` pada `AccJournal` | Milik jalur jurnal otomatis yang ada di Phase 2. Menambahkannya sekarang berarti menebak bentuk kontrak yang `ACC-XM-001`-nya belum diputuskan. Ditambahkan nanti sebagai kolom baru yang boleh kosong |
| Tabel kotak masuk kejadian dan pemetaan posting | Phase 2 (`ACC-DEC-009`, `ACC-DEC-036`) |
| Endpoint ubah dan hapus baris jurnal tersendiri | Baris selalu diubah lewat jurnalnya, agar keseimbangan tidak pernah dinilai setengah jalan |
| Penomoran jurnal tanpa celah | Ditolak `ACC-DEC-014`, karena menuntut penguncian antrean nomor yang memperlambat penyimpanan bersamaan |

---

## 11. Keamanan, privasi, dan pencatatan

| Aspek | Ketentuan |
|---|---|
| Autentikasi | `[Authorize]` pada seluruh controller, mengikuti pola yang berlaku |
| Hak akses | `[AccessController]` di kelas, `[AccessAction]` dan `[AccessPermission("Resource","Action")]` di setiap endpoint. Daftar lengkapnya di [contracts/permission-audit-matrix.md](contracts/permission-audit-matrix.md) |
| Data pribadi | **Tidak ada.** MVP tidak menyimpan satu pun kolom pasien maupun pegawai. Nilai uang bersifat rahasia bisnis, bukan data pribadi |
| Pencatatan | `LoggerService` mencatat tindakan Create, Update, perubahan status, dan Delete. Permintaan `GET` tidak dicatat, kecuali dua pengecualian pada `ACC-DEC-032` |
| Isi catatan | Hanya `EntityId`, controller, action, dan status. **Tidak boleh** memuat nilai uang maupun keterangan jurnal |
| Penyimpanan | Jurnal berstatus `Posted` tidak pernah dihapus, termasuk lewat penandaan `IsDelete` |

Perlu dicatat: seluruh model mewarisi `IdentityModel`, yang menyediakan penghapusan berupa
penandaan `IsDelete`. Untuk jurnal yang sudah disahkan, penandaan itu **tetap dilarang** oleh
`ACC-DEC-006`, dan larangannya ditegakkan di `AccJournalService`.

---

## 12. Strategi pengujian

| Lapis | Yang diuji | Catatan |
|---|---|---|
| Unit | Perhitungan keseimbangan, pembangkitan nomor jurnal, penurunan kewajiban Cost Center, penentuan periode dari tanggal akuntansi | Proyek `QuilvianSystemBackend.Tests` berjalan tanpa database |
| Integrasi | Daur hidup jurnal ujung ke ujung, penolakan saat periode tertutup, penolakan menyetujui jurnal sendiri | Menuntut database khusus test yang namanya mengandung `test`. **Jangan** memakai database pengembangan bersama |
| Acceptance | Skenario pada [testing/acceptance-test-matrix.md](testing/acceptance-test-matrix.md) | Termasuk jalur gagal, bukan hanya jalur berhasil |

---

## 13. Ketergantungan yang tersisa

| Butir | Status | Memblokir apa |
|---|---|---|
| `ACC-DEP-001` snapshot model EF bersama | **`RESOLVED`** 30 Agustus 2026 | Tidak lagi memblokir apa pun |
| `ACC-DEP-002` prefix penamaan entity | `MISSING`, milik lead | Penamaan kelas dan tabel. **Tidak** memblokir bentuk kolom dan relasi |
| `ACC-XM-001` penerbit kejadian keuangan | Terbuka, lintas modul | Phase 2 saja |
| `requirement-completeness-gate` dan `hospital-domain-architect` | Belum dijalankan | Phase 2 saja, sesuai penilaian gerbang di bagian 1 |
| Daftar akun lengkap per badan hukum | Milik pemilik proses akuntansi | Pemakaian nyata, bukan pembangunan. Modul dapat dibangun dan diuji dengan kerangka lima kelompok |


---

# BAGIAN PHASE 2 (`ACC-PH-006`)

> **APPROVED — Rizki, 8 September 2026.** Bentuk target Phase 2 disetujui owner modul, termasuk koreksi
> `ACC-DEC-058` yang mengubah aturan posting menjadi daftar baris.
>
> **Approval bentuk bukan wewenang menulis kode.** Task implementasi tetap harus disetujui satu
> per satu dari roadmap, dan migration menuntut wewenang tersendiri. Penulisan kode integrasi masih dilarang
> [`contracts/integration-contract.md`](contracts/integration-contract.md) bagian 5 sampai
> `ACC-XM-001` diratifikasi owner Billing dan owner Finance.

| Field | Nilai |
|---|---|
| Masukan | `00-interview-decisions.md@4`, `evidence/08` gerbang kelengkapan, `evidence/09` arsitektur domain |
| Decision masukan | `ACC-DEC-044` sampai `ACC-DEC-057` |
| Backend SHA | `02c3219` (branch `rizkiG`) |
| Slice | `ACC-P2-S1` kotak masuk kejadian, `ACC-P2-S2` jurnal berulang, `ACC-P2-S3` tutup bulan, `ACC-P2-S4` tutup tahun |
| Yang masih terbuka | `DEC-ACC-P2-002` dan `008` — seluruhnya soal isi, bukan bentuk. `005` dan `007` **ditutup** `ACC-DEC-078` (14 September 2026); `006` ditutup `ACC-DEC-068` (10 September 2026) |

## 14. Tabel kepemilikan data Phase 2

Melanjutkan tabel bagian 3. Hanya baris yang **baru muncul di Phase 2** yang ditulis di sini.

| Kelompok data | Modul pemilik | Dipakai modul ini | Dibuat ulang di modul ini |
|---|---|:---:|---|
| Kejadian keuangan yang diterima | **Accounting** | Ya | Ya — kotak masuk milik penerima, bukan milik penerbit |
| Riwayat percobaan pemrosesan kejadian | **Accounting** | Ya | Ya — bagian dari kejadian |
| Aturan posting (jenis kejadian ke akun) | **Accounting** | Ya | Ya — kebijakan internal akuntansi |
| Daftar jenis kejadian keuangan | **Accounting** | Ya | Ya — tetapi **isinya** disepakati bersama Finance (`DEC-ACC-P2-002`) |
| Template jurnal berulang | **Accounting** | Ya | Ya |
| Riwayat penerbitan jurnal berulang | **Accounting** | Ya | Ya |
| Riwayat persetujuan penutupan periode | **Accounting** | Ya | Ya — data bisnis, bukan log teknis |
| Pengaturan akuntansi per badan hukum | **Accounting** | Ya | Ya — memuat akun laba ditahan (`ACC-DEC-054`) |
| **Piutang dan utang** | Finance | **Tidak** | **Tidak** — tetap dilarang `ACC-DEC-003` |
| **Faktur dan pembayaran pasien** | Billing dan Kasir | **Tidak** | **Tidak** — tetap dilarang `ACC-DEC-004`, dan `ACC-DEC-044` menutup jalurnya |
| **Identitas pasien** | Patient Management | **Tidak** | **Tidak** — dilarang `ACC-DEC-056`. Hanya nomor transaksi asal yang disimpan |
| Pemberitahuan | Platform (`LoggerService`) | Ya | **Tidak** — memakai penanda jumlah menu, tanpa Hub baru (`ACC-DEC-057`) |
| Penjadwal tugas berkala | Platform (`BackgroundService`) | Ya | **Tidak** — meniru `LeaveAccrualSchedulerHostedService` |

## 15. Class diagram Phase 2

Dipecah per slice agar satu diagram muat dibaca dalam satu layar.

### 15.1 Kotak masuk kejadian dan aturan posting (`ACC-P2-S1`)

```mermaid
classDiagram
    class AccAccountingEvent {
        +Guid Id
        +Guid LegalEntityId
        +string EventNumber
        +Guid? EventTypeId
        +string EventTypeCode
        +string SourceModule
        +string SourceTransactionId
        +string SourceVersion
        +DateTime EventOccurredAt
        +DateTime AccountingDate
        +DateTime DocumentDate
        +decimal Amount
        +string CurrencyCode
        +AccountingEventStatus EventStatus
        +Guid JournalId
        +string RawPayload
        +Guid CorrelationId
        +Guid CausationId
        +int AttemptCount
        +string IgnoreReason
    }
    class AccAccountingEventAttempt {
        +Guid Id
        +Guid AccountingEventId
        +int AttemptNumber
        +DateTime AttemptedAt
        +bool IsSuccess
        +string FailureMessage
    }
    class AccPostingRule {
        +Guid Id
        +Guid LegalEntityId
        +Guid EventTypeId
        +Guid JournalTypeId
        +AccountingEventTreatment Treatment
        +bool IsActive
    }
    class AccPostingRuleLine {
        +Guid Id
        +Guid PostingRuleId
        +int LineNumber
        +string ComponentCode
        +Guid AccountId
        +Guid CostCenterId
        +PostingSide Side
    }
    class AccAccountingEventComponent {
        +Guid Id
        +Guid AccountingEventId
        +string ComponentCode
        +decimal Amount
    }
    class AccEventType {
        +Guid Id
        +string EventTypeCode
        +string EventTypeName
        +string SourceModule
        +bool IsActive
    }
    class AccJournal {
        +Guid Id
    }
    class AccChartOfAccount {
        +Guid Id
    }
    AccAccountingEvent "1" --> "0..*" AccAccountingEventAttempt : riwayat percobaan
    AccAccountingEvent "1" --> "0..*" AccAccountingEventComponent : rincian nilai
    AccAccountingEvent "0..1" --> "1" AccJournal : menghasilkan
    AccAccountingEvent "*" --> "1" AccEventType : berjenis
    AccPostingRule "*" --> "1" AccEventType : memetakan
    AccPostingRule "1" --> "2..*" AccPostingRuleLine : baris aturan
    AccPostingRuleLine "*" --> "1" AccChartOfAccount : akun
```

**Dua penyesuaian 14 September 2026.** `AccPostingRule` bertambah `JournalTypeId` — jenis jurnal
yang dihasilkan aturan, dan pelaku jurnal otomatis diambil dari konfigurasi `SystemActorUserId`
(`ACC-DEC-074`). `AccAccountingEvent.EventTypeId` menjadi boleh kosong dan kode jenis asli disimpan
pada `EventTypeCode`, supaya kejadian berjenis belum terdaftar tetap tersimpan sebagai Tertahan
(`ACC-DEC-075`).

**`AccPostingRule` berbentuk induk dan baris, bukan sepasang akun** (`ACC-DEC-058`). Bentuk lama
tidak dapat mengungkapkan pendapatan rumah sakit yang lazim disertai jasa medis dokter maupun
potongan penjualan. Baris aturan menunjuk **komponen** nilai mana yang dipakainya, dan komponen
itu dibawa kejadian lewat `AccAccountingEventComponent`. Contoh isinya ada di
[`erd/data-dictionary.md`](erd/data-dictionary.md) bagian 12b.

### 15.2 Jurnal berulang (`ACC-P2-S2`)

```mermaid
classDiagram
    class AccRecurringJournalTemplate {
        +Guid Id
        +Guid LegalEntityId
        +string TemplateCode
        +string TemplateName
        +Guid JournalTypeId
        +RecurringFrequency Frequency
        +int DayOfMonth
        +DateTime StartDate
        +DateTime EndDate
        +bool IsActive
    }
    class AccRecurringJournalTemplateLine {
        +Guid Id
        +Guid TemplateId
        +int LineNumber
        +Guid AccountId
        +Guid CostCenterId
        +decimal DebitAmount
        +decimal CreditAmount
        +string Description
    }
    class AccRecurringJournalRun {
        +Guid Id
        +Guid TemplateId
        +Guid AccountingPeriodId
        +Guid JournalId
        +DateTime GeneratedAt
    }
    class AccJournal {
        +Guid Id
    }
    AccRecurringJournalTemplate "1" --> "2..*" AccRecurringJournalTemplateLine : baris template
    AccRecurringJournalTemplate "1" --> "0..*" AccRecurringJournalRun : riwayat terbit
    AccRecurringJournalRun "1" --> "1" AccJournal : menghasilkan draft
```

### 15.3 Tutup bulan dan tutup tahun (`ACC-P2-S3`, `ACC-P2-S4`)

```mermaid
classDiagram
    class AccAccountingPeriod {
        +Guid Id
        +AccountingPeriodStatus PeriodStatus
        +Guid ClosingSubmittedBy
        +DateTime ClosingSubmittedAt
    }
    class AccPeriodClosingApproval {
        +Guid Id
        +Guid AccountingPeriodId
        +int ActionSequence
        +PeriodClosingAction Action
        +Guid ActionBy
        +DateTime ActionAt
        +string ActionNote
    }
    class AccAccountingConfiguration {
        +Guid Id
        +Guid LegalEntityId
        +Guid RetainedEarningsAccountId
        +bool IsActive
    }
    class AccChartOfAccount {
        +Guid Id
    }
    AccAccountingPeriod "1" --> "0..*" AccPeriodClosingApproval : riwayat penutupan
    AccAccountingConfiguration "1" --> "1" AccChartOfAccount : akun laba ditahan
```

**Tutup tahun tidak muncul sebagai class.** Jurnal penutup tahun **adalah** `AccJournal`
berjenis `JT`, persis seperti saldo awal yang memakai jenis `SA` pada MVP. Yang dibutuhkan hanya
`AccAccountingConfiguration` untuk mengetahui akun laba ditahan mana yang dituju.

## 16. Penjelasan setiap class Phase 2

### Model

| Class | Status | Lokasi file | Kegunaan |
|---|---|---|---|
| `AccAccountingEvent` | **Baru** | `Areas/Corporate/AccountingManagement/AccountingEvent/Models/AccAccountingEvent.cs` | Satu baris per kejadian keuangan yang pernah diterima, berhasil maupun tidak |
| `AccAccountingEventAttempt` | **Baru** | `Areas/Corporate/AccountingManagement/AccountingEvent/Models/AccAccountingEventAttempt.cs` | Riwayat tiap percobaan pemrosesan beserta pesan kegagalannya |
| `AccPostingRule` | **Baru** | `Areas/Corporate/AccountingManagement/MasterData/PostingRule/Models/AccPostingRule.cs` | Kepala aturan: jenis kejadian, badan hukum, dan perlakuannya |
| `AccPostingRuleLine` | **Baru** | `Areas/Corporate/AccountingManagement/MasterData/PostingRule/Models/AccPostingRuleLine.cs` | Baris aturan: komponen, akun, dan sisi debit atau kredit (`ACC-DEC-058`) |
| `AccAccountingEventComponent` | **Baru** | `Areas/Corporate/AccountingManagement/AccountingEvent/Models/AccAccountingEventComponent.cs` | Rincian nilai yang dibawa kejadian, di samping nilai totalnya |
| `AccEventType` | **Baru** | `Areas/Corporate/AccountingManagement/MasterData/EventType/Models/AccEventType.cs` | Daftar jenis kejadian keuangan yang dikenal |
| `AccRecurringJournalTemplate` | **Baru** | `Areas/Corporate/AccountingManagement/RecurringJournal/Models/AccRecurringJournalTemplate.cs` | Template jurnal yang terbit tiap periode |
| `AccRecurringJournalTemplateLine` | **Baru** | `Areas/Corporate/AccountingManagement/RecurringJournal/Models/AccRecurringJournalTemplateLine.cs` | Baris template beserta nominalnya |
| `AccRecurringJournalRun` | **Baru** | `Areas/Corporate/AccountingManagement/RecurringJournal/Models/AccRecurringJournalRun.cs` | Bukti bahwa satu template sudah terbit untuk satu periode |
| `AccPeriodClosingApproval` | **Baru** | `Areas/Corporate/AccountingManagement/AccountingPeriod/Models/AccPeriodClosingApproval.cs` | Riwayat pengajuan, persetujuan, dan penolakan penutupan periode |
| `AccAccountingConfiguration` | **Baru** | `Areas/Corporate/AccountingManagement/MasterData/Configuration/Models/AccAccountingConfiguration.cs` | Pengaturan per badan hukum; saat ini hanya akun laba ditahan |
| `AccAccountingPeriod` | **Diperbarui** | `Areas/Corporate/AccountingManagement/AccountingPeriod/Models/AccAccountingPeriod.cs` | Bertambah `ClosingSubmittedBy` dan `ClosingSubmittedAt` |
| `AccJournal` | **Sudah ada, tidak berubah** | `Areas/Corporate/AccountingManagement/JournalManagement/Models/AccJournal.cs` | Dipakai apa adanya oleh keempat slice |
| `AccJournalType` | **Sudah ada, tidak berubah bentuknya** | `Areas/Corporate/AccountingManagement/MasterData/JournalType/Models/AccJournalType.cs` | Bertambah **satu baris data** `JT`, nol perubahan kolom |

### Service

| Service | Status | Fungsi utama | Dipanggil siapa | Membuka transaksi? |
|---|---|---|---|---|
| `AccAccountingEventService` | **Baru** | Menerima, memproses, menahan, dan mengabaikan kejadian | Controller dan penjadwal | **Ya** — ~~satu transaksi mencakup kejadian, jurnal, dan percobaan~~ **diganti bagian 22.4**: kejadian di-commit lebih dahulu (T1), baru dijurnal (T2) (`ACC-DEC-084`) |
| `AccPostingRuleService` | **Baru** | CRUD aturan posting | Controller | Tidak |
| `AccEventTypeService` | **Baru** | CRUD jenis kejadian | Controller | Tidak |
| `AccRecurringJournalService` | **Baru** | CRUD template dan penerbitan jurnal berulang | Controller dan penjadwal | **Ya** — penerbitan satu periode |
| `AccPeriodClosingService` | **Baru** | Menghitung penghalang, mengajukan, menyetujui, menolak penutupan | Controller | **Ya** — perubahan status periode |
| `AccYearEndClosingService` | **Baru** | Menghitung saldo dan menyusun jurnal penutup tahun | Controller | **Ya** — penyusunan jurnal penutup |
| `AccAccountingEventSchedulerHostedService` | **Baru** | Menjalankan percobaan ulang kejadian ~~gagal~~ yang **masih `Diterima`** karena gangguan teknis — aturan pengambilan di bagian 22.5 | Runtime | Tidak langsung; memakai scope per siklus |
| `AccRecurringJournalSchedulerHostedService` | **Baru** | Menerbitkan jurnal berulang yang jatuh tempo | Runtime | Tidak langsung; memakai scope per siklus |
| `AccJournalService` | **Diperbarui** | Bertambah jalur pembuatan jurnal dari kejadian dan dari template | `AccAccountingEventService`, `AccRecurringJournalService` | Ya, sudah sejak MVP |
| `AccountingLegalEntityGuard` | **Sudah ada** | Penjaga badan hukum utama | Seluruh service Phase 2 | Tidak |

**Aturan yang diwarisi dari `BE-ACC-007` dan tetap berlaku:** logika yang dipakai lebih dari satu
service dibuat `public static` menerima `ApplicationDbContext`, bukan didaftarkan sebagai DI baru.
Contoh Phase 2: `AccPostingRuleService.CariAturanAktifAsync` dipanggil `AccAccountingEventService`
tanpa registrasi tambahan di `Program.cs`.

### Controller

| Controller | Status | Lokasi file | Service yang dipakai |
|---|---|---|---|
| `AccountingEventController` | **Baru** | `AccountingEvent/Controllers/AccountingEventController.cs` | `AccAccountingEventService` |
| `PostingRuleController` | **Baru** | `MasterData/PostingRule/Controllers/PostingRuleController.cs` | `AccPostingRuleService` |
| `EventTypeController` | **Baru** | `MasterData/EventType/Controllers/EventTypeController.cs` | `AccEventTypeService` |
| `RecurringJournalController` | **Baru** | `RecurringJournal/Controllers/RecurringJournalController.cs` | `AccRecurringJournalService` |
| `AccountingConfigurationController` | **Baru** | `MasterData/Configuration/Controllers/AccountingConfigurationController.cs` | — |
| `AccountingPeriodController` | **Diperbarui** | `AccountingPeriod/Controllers/AccountingPeriodController.cs` | Bertambah `AccPeriodClosingService` dan `AccYearEndClosingService` |

Seluruh controller mengikuti pola MVP: `[Authorize]`, `[AccessController]`,
`[AccessPermission("Resource","Action")]` per endpoint, dan pemetaan hasil lewat
`AccountingServiceResult<T>.ToActionResult`. **Jangan** meniru `CostCenterController` yang memakai
`ApplicationDbContext` langsung di controller.

### Enum

| Enum | Status | Nilai | Catatan |
|---|---|---|---|
| `AccountingEventStatus` | **Baru** | `Diterima = 1`, `Tertahan = 2`, `Gagal = 3`, `Terjurnal = 4`, `Diabaikan = 5`, **`Tercatat = 6`** *(bagian 22.9, `ACC-DEC-087`)* | `Diabaikan` ditetapkan `ACC-DEC-078` (`DEC-ACC-P2-007` ditutup 14 September 2026). **Belum dibangun** — bagian kotak masuk kejadian |
| `AccountingEventTreatment` | **Baru** | `LangsungSahkan = 1`, `BuatDraft = 2` | Mewujudkan `ACC-DEC-045` |
| `RecurringFrequency` | **Baru** | `Bulanan = 1` | Hanya satu nilai pada rilis pertama Phase 2; ruang untuk `Triwulanan` dan `Tahunan` disediakan tanpa dibangun |
| `PeriodClosingAction` | **Baru** | `Diajukan = 1`, `Disetujui = 2`, `Ditolak = 3` | Meniru `JournalApprovalAction` yang sudah ada |
| `PostingSide` | **Baru** | `Debit = 1`, `Kredit = 2` | Sisi baris aturan posting (`ACC-DEC-058`) |
| `AccountingPeriodStatus` | **Diperbarui** | `Open = 1`, `SoftClosed = 2`, `Closed = 3`, **`PendingClosingApproval = 4`** | Nilai baru **ditambahkan di belakang**. Menyisipkannya di tengah akan mengubah arti angka yang sudah tersimpan di database |

## 17. Arsitektur folder Phase 2

```
Areas/Corporate/AccountingManagement/
+-- AccountingEvent/                          [BARU]
|   +-- Controllers/AccountingEventController.cs          [Baru]
|   +-- DTOs/AccountingEventDtos.cs                       [Baru]
|   +-- Enums/AccountingEventStatus.cs                    [Baru]
|   +-- Enums/AccountingEventTreatment.cs                 [Baru]
|   +-- Models/AccAccountingEvent.cs                      [Baru]
|   +-- Models/AccAccountingEventAttempt.cs               [Baru]
|   +-- Models/AccAccountingEventComponent.cs             [Baru]
|   +-- Services/AccAccountingEventService.cs             [Baru]
|   +-- Services/AccAccountingEventSchedulerHostedService.cs [Baru]
+-- RecurringJournal/                         [BARU]
|   +-- Controllers/RecurringJournalController.cs         [Baru]
|   +-- DTOs/RecurringJournalDtos.cs                      [Baru]
|   +-- Enums/RecurringFrequency.cs                       [Baru]
|   +-- Models/AccRecurringJournalTemplate.cs             [Baru]
|   +-- Models/AccRecurringJournalTemplateLine.cs         [Baru]
|   +-- Models/AccRecurringJournalRun.cs                  [Baru]
|   +-- Services/AccRecurringJournalService.cs            [Baru]
|   +-- Services/AccRecurringJournalSchedulerHostedService.cs [Baru]
+-- AccountingPeriod/                         [DIPERBARUI]
|   +-- Controllers/AccountingPeriodController.cs         [Diperbarui]
|   +-- DTOs/AccountingPeriodDtos.cs                      [Diperbarui]
|   +-- Enums/AccountingPeriodStatus.cs                   [Diperbarui]
|   +-- Enums/PeriodClosingAction.cs                      [Baru]
|   +-- Models/AccAccountingPeriod.cs                     [Diperbarui]
|   +-- Models/AccPeriodClosingApproval.cs                [Baru]
|   +-- Services/AccAccountingPeriodService.cs            [Sudah ada]
|   +-- Services/AccPeriodClosingService.cs               [Baru]
|   +-- Services/AccYearEndClosingService.cs              [Baru]
+-- MasterData/                               [DIPERBARUI]
|   +-- ChartOfAccount/                                   [Sudah ada, tidak disentuh]
|   +-- JournalType/                                      [Sudah ada, hanya bertambah data]
|   +-- EventType/                                        [BARU]
|   +-- PostingRule/                                      [BARU]
|   +-- Configuration/                                    [BARU]
+-- JournalManagement/                        [DIPERBARUI]
|   +-- Services/AccJournalService.cs                     [Diperbarui]
+-- GeneralLedger/                            [Sudah ada, tidak disentuh]
+-- Services/                                 [Sudah ada, tidak disentuh]

Repositories/Configurations/Accounting/                   [DIPERBARUI]
+-- AccAccountingEventConfiguration.cs                    [Baru]
+-- AccAccountingEventAttemptConfiguration.cs             [Baru]
+-- AccPostingRuleConfiguration.cs                        [Baru]
+-- AccEventTypeConfiguration.cs                          [Baru]
+-- AccRecurringJournalTemplateConfiguration.cs           [Baru]
+-- AccRecurringJournalTemplateLineConfiguration.cs       [Baru]
+-- AccRecurringJournalRunConfiguration.cs                [Baru]
+-- AccPeriodClosingApprovalConfiguration.cs              [Baru]
+-- AccAccountingConfigurationConfiguration.cs            [Baru]

Tests/QuilvianSystemBackend.UnitTests.Sqlite/             [DIPERBARUI]
Tests/QuilvianSystemBackend.IntegrationTests.Postgres/    [DIPERBARUI]
```

**Penyimpangan yang sengaja dicatat, bukan ditiru.** `GeneralLedger/` tidak punya folder `Models/`
karena buku besar dihitung, bukan disimpan. Itu benar dan disengaja, tetapi berbeda dari pola
folder standar; jangan disimpulkan bahwa modul lain boleh melewatkan `Models/`.

## 18. Status model dan dampak migration

| Tabel | Status | Kolom yang berubah | Index dan unique constraint |
|---|---|---|---|
| `AccAccountingEvent` | **Baru** | — | Unique `(EventNumber)`; unique `(SourceModule, SourceTransactionId, EventTypeCode, SourceVersion)` — memakai kode, bukan FK, karena `EventTypeId` boleh kosong (`ACC-DEC-075`); index `(EventTypeId)`; index `(LegalEntityId, EventStatus)`; index `(AccountingDate)`; **index `(CorrelationId)`** untuk penelusuran balik ke Billing (`ACC-DEC-060`) |
| `AccAccountingEventAttempt` | **Baru** | — | Unique `(AccountingEventId, AttemptNumber)` |
| `AccPostingRule` | **Baru** | — | Unique `(LegalEntityId, EventTypeId)` **dengan filter `IsActive = true`**; index `(JournalTypeId)` (`ACC-DEC-074`) |
| `AccPostingRuleLine` | **Baru** | — | Unique `(PostingRuleId, LineNumber)`; index `(ComponentCode)` |
| `AccAccountingEventComponent` | **Baru** | — | Unique `(AccountingEventId, ComponentCode)` — satu komponen tidak boleh dikirim dua kali dalam satu kejadian |
| `AccEventType` | **Baru** | — | Unique `(EventTypeCode)` |
| `AccRecurringJournalTemplate` | **Baru** | — | Unique `(LegalEntityId, TemplateCode)` |
| `AccRecurringJournalTemplateLine` | **Baru** | — | Unique `(TemplateId, LineNumber)` |
| `AccRecurringJournalRun` | **Baru** | — | **Unique `(TemplateId, AccountingPeriodId)`** — inilah penjaga terbit ganda |
| `AccPeriodClosingApproval` | **Baru** | — | Unique `(AccountingPeriodId, ActionSequence)` |
| `AccAccountingConfiguration` | **Baru** | — | Unique `(LegalEntityId)` |
| `AccChartOfAccount` | **Diperbarui** | Bertambah **satu kolom**: `IsControlAccount` (`bool`, bawaan `false`, tidak boleh kosong). Index biasa. **Ini artefak Phase 1 yang diubah oleh keputusan Phase 2** (`ACC-DEC-064`) | Index `(IsControlAccount)` |
| `AccAccountingPeriod` | **Diperbarui** | Bertambah **dua kolom**: `ClosingSubmittedBy` (`uuid`, boleh kosong) dan `ClosingSubmittedAt` (`timestamptz`, boleh kosong). Enum `PeriodStatus` bertambah nilai `4`; **kolomnya tidak berubah tipe** | Tidak ada index baru |

**Dua unique index yang paling menentukan**, dan alasannya:

1. `AccAccountingEvent` punya **dua** unique index, bukan satu. Ini mewujudkan `ACC-DEC-035` apa
   adanya: nomor kejadian sebagai kunci utama, dan gabungan empat kolom sebagai jaring pengaman
   bila penerbit keliru membuat nomor baru untuk kejadian yang sama.
2. `AccRecurringJournalRun` unique `(TemplateId, AccountingPeriodId)` adalah **satu-satunya**
   hal yang mencegah penyusutan bulan September tercatat dua kali ketika penjadwal tidak sengaja
   berjalan dua kali. Menaruh penjagaan itu hanya di kode C# tidak cukup, karena dua proses
   yang berjalan bersamaan dapat lolos keduanya.

### Rencana migration

| Urutan | Nama migration | Isi | Tanpa downtime? | Langkah mundur |
|---:|---|---|:---:|---|
| 1 | `AddAccountingPhase2MasterData` | `AccEventType`, `AccPostingRule`, **`AccPostingRuleLine`**, `AccAccountingConfiguration`, ditambah **satu kolom `IsControlAccount` pada `AccChartOfAccount`** (`ACC-DEC-064`) | **Ya** — tabel baru, dan kolom baru berbawaan `false` sehingga baris lama terisi sendiri | `Down` menghapus keempat tabel dan kolom itu; nol data lama tersentuh |
| 2 | `AddAccountingEventInbox` | `AccAccountingEvent`, `AccAccountingEventAttempt`, **`AccAccountingEventComponent`** | **Ya** — hanya tabel baru | `Down` menghapus ketiganya |
| 3 | `AddAccountingRecurringJournal` | Tiga tabel jurnal berulang | **Ya** — hanya tabel baru | `Down` menghapus ketiganya |
| 4 | `AddAccountingPeriodClosingApproval` | `AccPeriodClosingApproval`, ditambah dua kolom pada `AccAccountingPeriod` | **Ya** — kedua kolom baru boleh kosong | `Down` menghapus tabel dan kedua kolom |

**Keadaan sebenarnya per 14 September 2026.** Rencana empat migration di atas tidak dijalankan
persis seperti tertulis. Migration `20260909060515_AddAccountingPhase2Independent` (`BE-ACC-P2-004`)
sudah memuat `AccAccountingConfiguration`, kolom `IsControlAccount`, tiga tabel jurnal berulang,
`AccPeriodClosingApproval`, dan dua kolom periode. Yang tersisa dari urutan 1 hanyalah
`AccEventType`, `AccPostingRule` (termasuk `JournalTypeId`, `ACC-DEC-074`), dan
`AccPostingRuleLine` — direncanakan sebagai migration tersendiri `BE-ACC-P2-016`. Urutan 2 kotak
masuk kejadian belum direncanakan task-nya.

**Pengisian data lama:** tidak ada. Keempat migration hanya menambah; nol baris existing perlu
diubah. Periode yang sudah tertutup sebelum Phase 2 tetap `SoftClosed` atau `Closed` tanpa riwayat
persetujuan, dan itu benar — mereka memang ditutup sebelum aturannya ada.

**Peringatan yang mengikat.** Migration ini **belum boleh dibuat**. `06-shared-migration-coordination-rule.md`
dan `evidence/04-migration-coordination-gate.md` tetap berlaku; pembuatan dan penerapannya
menuntut wewenang terpisah dari owner.

## 19. Rencana data master awal Phase 2

Tanpa isi ini, Phase 2 berdiri tetapi tidak dapat dipakai sama sekali.

| Tabel | Isi minimum agar dapat dipakai | Siapa yang mengisi | Keadaan |
|---|---|---|---|
| `AccEventType` | Minimal satu jenis kejadian yang benar-benar diterbitkan Finance | Rizki bersama Yasmin | **Belum dapat diisi** — `DEC-ACC-P2-002` masih `OPEN` |
| `AccPostingRule` | Satu aturan aktif untuk setiap jenis kejadian, per badan hukum | Pemilik proses akuntansi | Menunggu `AccEventType` |
| `AccAccountingConfiguration` | Satu baris per badan hukum, menunjuk akun laba ditahan | Pemilik proses akuntansi | **Dapat diisi sekarang** setelah akun laba ditahan dibuat di daftar akun |
| `AccJournalType` | Satu baris tambahan `JT` Jurnal Tutup Tahun, `RequiresApproval = true` | Seeder | **Dapat dikerjakan sekarang** — memperluas seeder yang sudah ada |
| `AccRecurringJournalTemplate` | Kosong pun modul tetap jalan | Pemilik proses akuntansi | Opsional |

**Urutan yang benar** dan sering terbalik: akun laba ditahan dibuat di daftar akun **lebih dahulu**,
baru `AccAccountingConfiguration` dapat menunjuknya. Mengisi pengaturan sebelum akunnya ada akan
ditolak dengan `422`.

## 20. Yang sengaja tidak dibuat pada Phase 2

Mencegah orang berikutnya mengusulkan ulang hal yang sama.

| Yang ditolak | Alasan |
|---|---|
| Kolom `SourceDomain` dan `SourceTransactionId` pada `AccJournal` | Penelusuran ditaruh di sisi kejadian, bukan dengan mengubah `AccJournal`. Sudah diputuskan `04-prd-to-mvp.md` bagian 21, dan arsitektur domain menguatkannya: kejadian tertahan tidak punya jurnal, sehingga kolom di jurnal tidak akan pernah memuatnya |
| Tabel buku besar untuk mempercepat tutup tahun | Buku besar tetap dihitung. Tutup tahun berjalan sekali setahun; mengoptimalkan jalur yang dipakai sekali setahun dengan menambah tabel yang harus dijaga selaras sepanjang tahun adalah pertukaran yang buruk |
| Aggregate `AccFiscalYear` untuk tutup tahun | Tutup tahun adalah rangkaian tindakan atas periode dan jurnal yang sudah ada, bukan konsep dengan identitas dan lifecycle sendiri |
| Tabel akun sementara (*suspense*) | Ditolak `ACC-DEC-046`. Kejadian tanpa pemetaan ditahan, tidak dijurnal ke akun tebakan |
| Kolom identitas pasien pada `AccAccountingEvent` | Dilarang `ACC-DEC-056`. Penelusuran dilakukan lewat nomor transaksi asal ke modul asalnya |
| SignalR Hub khusus Accounting | Ditolak `ACC-DEC-057`. Pemberitahuan memakai penanda jumlah pada menu |
| Tabel antrean kejadian terpisah dari kotak masuk | Kotak masuk **adalah** antreannya. Tabel terpisah menciptakan dua sumber kebenaran tentang kejadian mana yang belum diproses |
| Kolom `IsProcessed` pada `AccAccountingEvent` | Keadaan sudah dinyatakan `EventStatus`. Menambah penanda kedua membuka celah keduanya berselisih |
| Percobaan ulang tanpa batas | Ditolak `ACC-DEC-049`. Kejadian rusak akan mengulang selamanya |
| `DbContext` khusus Accounting | Tetap ditolak, sama seperti MVP. `AGENTS.md` menetapkan satu `ApplicationDbContext` |

## 21. Strategi pengujian Phase 2

Menggantikan bagian 12 untuk lingkup Phase 2, karena nama project test sudah berubah sejak
restrukturisasi `BE-OPS-001A`.

| Lapis | Yang diuji | Project |
|---|---|---|
| Unit | Pemilihan aturan posting, penentuan periode dari tanggal akuntansi, perhitungan penghalang penutupan, perhitungan saldo tutup tahun | `Tests/QuilvianSystemBackend.UnitTests.InMemory` |
| Unit dengan database | Keseimbangan template, penolakan aturan posting berakun lintas badan hukum | `Tests/QuilvianSystemBackend.UnitTests.Sqlite` |
| Integrasi | **Kejadian sama dikirim tiga kali hanya menghasilkan satu jurnal**, penerbitan template dua kali hanya menghasilkan satu jurnal, penyetuju penutupan bukan pengaju | `Tests/QuilvianSystemBackend.IntegrationTests.Postgres` |

**Tiga hal wajib diuji terhadap PostgreSQL sungguhan, bukan SQLite:**

1. Kedua unique index anti-ganda pada `AccAccountingEvent`. SQLite tidak menegakkan unique index
   berfilter dengan cara yang sama.
2. Unique `(TemplateId, AccountingPeriodId)` di bawah dua proses bersamaan.
3. Seluruh yang menyentuh `decimal`, karena EF menyimpannya sebagai TEXT di SQLite — jebakan
   `ACC-TD-001` yang sudah memakan waktu sekali.

**Peringatan yang mahal bila terlewat:** keempat project test **tidak ikut terbangun** pada
konfigurasi `Debug|Any CPU`, yang merupakan bawaan `dotnet build`. Baris `Debug|Any CPU.Build.0`
memang tidak ada di `QuilvianSystemBackend.sln`. Jangan membaca "build hijau" sebagai
"test terbangun"; pakai `Debug|x64` atau `Release`.


---

## 22. Amendment 24 September 2026 — kotak masuk sesudah ratifikasi Finance

| Field | Nilai |
|---|---|
| Status | **`approved`** — Rizki, 24 September 2026 (`GATE-DESAIN-0924`). Bagian ini **mengubah** tiga hal di bagian 14–21 dan menandainya di tempat |
| Pass | `design-business-module` amendment, 24 September 2026 |
| Masukan | `00-interview-decisions.md@10` (`ACC-DEC-082`..`091`); `ACC-XMOD-0.3`; `finance-management/evidence/01` |
| Source SHA | `rizkiG` `b2b265af`, `RizkiV2` `c941012ac` — diperiksa hari itu; nol kode kotak masuk, `AccEventType` dan `AccControlAccountReconciliationService` sudah berdiri |
| Bentuk blueprint | `SINGLE` — tidak dinilai ulang |
| `domain_architecture_readiness` | `DOMAIN_ARCHITECTURE_READY` (`ACC-DOMAIN-P2-0.1`). Amendment ini tidak menambah bounded context maupun konsep domain baru; saldo subledger sudah ada sebagai konsep sejak `ACC-DEC-071` |
| Traceability | `ACC-DEC-084` (pemrosesan), `085` (tanda terima), `087` (saldo subledger), `088` (akun layanan), `091` (uang muka) |

### 22.1 Yang berubah dari bagian 14–21

| # | Bagian lama | Isi lama | Isi baru | Dasar |
|---:|---|---|---|---|
| 1 | 16, baris `AccAccountingEventService` | "satu transaksi mencakup kejadian, jurnal, dan percobaan" | **Dua transaksi**: kejadian di-commit lebih dahulu, baru dijurnal (bagian 22.4) | `ACC-DEC-084` |
| 2 | 16, baris `AccAccountingEventSchedulerHostedService` | "percobaan ulang kejadian gagal" | Mencoba ulang kejadian yang **masih `Diterima`** karena gangguan teknis; `Gagal` hanya dicoba ulang manual | `ACC-DEC-049`, `084` |
| 3 | 16, enum `AccountingEventStatus` | Lima nilai | Bertambah **`Tercatat = 6`** untuk pesan saldo subledger | `ACC-DEC-087` |

### 22.2 Tabel kepemilikan data — tambahan

| Kelompok data | Modul pemilik | Dipakai Accounting | Dibuat ulang di Accounting |
|---|---|:---:|---|
| Saldo subledger per akun kontrol per periode, **sebagaimana dinyatakan Finance** | **Finance** (angka), **Accounting** (salinan untuk rekonsiliasi) | Ya | **Ya, sebagai salinan pesan** — Accounting menyimpan angka yang *dikirim*, bukan menghitungnya dari data Finance (`ACC-DEC-071`, `003`) |
| Akun layanan pengirim dan penugasan organisasinya | **Platform** (akun, login) + pemilik hak akses (`SysAccessPolicy`) | Ya | **Tidak** — Accounting hanya menetapkan syarat (`ACC-DEC-088`) |
| Uang muka pasien | **Finance** (subledger), **Accounting** (akun di buku besar) | Ya, lewat kejadian | **Tidak** — cukup aturan posting dan akun; nol tabel (`ACC-DEC-091`) |

### 22.3 Class diagram — potongan yang berubah

```mermaid
classDiagram
    class AccEventType {
        +Guid Id
        +string EventTypeCode
        +string EventTypeName
        +string SourceModule
        +EventTypeKind EventKind
        +bool IsActive
    }
    class AccAccountingEvent {
        +Guid Id
        +string EventNumber
        +Guid? EventTypeId
        +string EventTypeCode
        +AccountingEventStatus EventStatus
        +string? HoldReasonCode
        +Guid? JournalId
        +string RawPayload
        +int AttemptCount
    }
    class AccSubledgerBalance {
        +Guid Id
        +Guid LegalEntityId
        +Guid AccountingPeriodId
        +Guid ChartOfAccountId
        +decimal Balance
        +DateTime AsOfDate
        +int SourceVersionNumber
        +Guid AccountingEventId
    }
    class AccAccountingPeriod
    class AccChartOfAccount
    AccAccountingEvent "*" --> "0..1" AccEventType : berjenis
    AccSubledgerBalance "*" --> "1" AccAccountingEvent : berasal dari
    AccSubledgerBalance "*" --> "1" AccAccountingPeriod : untuk periode
    AccSubledgerBalance "*" --> "1" AccChartOfAccount : akun kontrol
```

**Koreksi 28 September 2026.** `AsOfDate` semula ditulis `DateOnly`. Model yang dibangun
`BE-ACC-P2-027` memakai **`DateTime`** yang disimpan sebagai kolom **`date`** — konvensi tanggal bisnis
modul Accounting, sama dengan `AccJournal.AccountingDate` dan `AccAccountingPeriod.StartDate`. Yang
benar adalah kode; kamus data bagian 12d sejak awal menulis `date`.

### 22.4 Alur penerimaan — batas transaksi

Mewujudkan `ACC-DEC-084`. Semua langkah dikerjakan `AccAccountingEventService.TerimaAsync`.

| Langkah | Isi | Transaksi | Bila gagal |
|---:|---|---|---|
| 1 | Validasi pesan: kedua belas bidang, mata uang, larangan data pasien. Bila jenisnya **sudah terdaftar**, validasi yang bergantung jenis ikut dijalankan di sini: `SubledgerBalance` wajib/dilarang, tanda `Amount`, `SourceVersion` bilangan bulat, periode ada, akun adalah control account | Tanpa transaksi | `400`/`409`, nol baris tersimpan. Seluruh penolakan `400` terjadi **sebelum** kejadian disimpan |
| 2 | Cari kiriman ulang lewat kedua kunci anti-ganda | Tanpa transaksi | Bila ketemu: `200` + tanda terima keadaan terkini, **berhenti** |
| 3 | Simpan `AccAccountingEvent` (`Diterima`) beserta komponennya | **T1**, di-commit | Tabrakan unique index karena dua kiriman bersamaan → baca ulang, jawab `200` |
| 4 | Tentukan jenis: tidak terdaftar → `Tertahan` (`EVENT_TYPE_NOT_REGISTERED`); `EventKind = SaldoSubledger` → langkah 5b; selain itu → langkah 5a | — | — |
| 5a | Cari aturan posting, cocokkan komponen, buat jurnal, ubah status `Diterima` → `Terjurnal` **bersyarat**, tulis percobaan nomor 1 | **T2** | Aturan/komponen bermasalah → `Tertahan` + `HoldReasonCode`, jawab `422`. Gangguan teknis → T2 dibatalkan; percobaan gagal ditulis di **T3**; status tetap `Diterima`; jawab `201` tanpa nomor jurnal |
| 5b | Tulis atau ganti `AccSubledgerBalance` (rinciannya sudah divalidasi di langkah 1), ubah status → `Tercatat` bersyarat | **T2** | Gangguan teknis → sama seperti 5a. Kejadian saldo yang tertahan karena jenisnya belum terdaftar divalidasi ulang saat diproses ulang; bila rinciannya ternyata tidak sah, ia menjadi `Gagal` (bukan `400`, karena sudah tersimpan) |

**Ubah status bersyarat.** Perpindahan dari `Diterima` dikerjakan sebagai
`UPDATE ... WHERE Id = @id AND EventStatus = Diterima` di dalam T2. Bila nol baris berubah, T2
dibatalkan — artinya penjadwal (atau request lain) sudah lebih dulu memprosesnya. Inilah yang
mencegah satu kejadian menjadi dua jurnal ketika request dan penjadwal berjalan bersamaan. Tidak
perlu kolom concurrency baru.

**Contoh balapan yang dicegah.** Request `EVT-300` gagal di T2 pukul 10.00.00 dan meninggalkan
kejadian `Diterima`. Penjadwal mengambilnya pukul 10.02.00. Pada detik yang sama Finance mengirim
ulang `EVT-300` — kiriman ulang hanya **membaca** (langkah 2) dan tidak pernah memproses, jadi
satu-satunya pemroses adalah penjadwal.

### 22.5 Penjadwal — aturan pengambilan

| Aturan | Isi |
|---|---|
| Yang diambil | Kejadian `Diterima` yang percobaan terakhirnya lebih tua dari **masa tenggang** |
| Masa tenggang | Konfigurasi `AccAccountingEventSchedulerOptions.GracePeriodSeconds`, bawaan `120`. Mencegah penjadwal menyerobot kejadian yang request-nya masih berjalan |
| Jeda antar-percobaan | Makin panjang: 1, 5, 15 menit sesudah percobaan sebelumnya — dihitung dari `AccAccountingEventAttempt.AttemptedAt`, tanpa kolom jadwal baru |
| Hitungan | Percobaan di dalam request dicatat sebagai `AttemptNumber = 1` tetapi **tidak** menambah `AttemptCount`. `AttemptCount` menghitung coba ulang penjadwal saja; sesudah 3 → `Gagal` (`ACC-DEC-049`) |
| Yang **tidak** diambil | `Tertahan` (menunggu aturan, diproses ulang lewat `ACC-DEC-046`), `Gagal` (hanya coba ulang manual), `Terjurnal`, `Tercatat`, `Diabaikan` |
| Pelaku jurnal | `SystemActorUserId` dari konfigurasi (`ACC-DEC-074`) |

### 22.6 Pesan saldo subledger — `ACC-DEC-087`

**Bagaimana mesin tahu sebuah pesan adalah saldo.** Lewat kolom baru **`AccEventType.EventKind`**,
bukan lewat kode yang ditulis mati di program. Kode `SALDO-SUBLEDGER` masih usulan dan menunggu
persetujuan Finance; bila Finance memilih nama lain, cukup data master yang berubah.

| `EventKind` | Arti | Aturan posting dicari? | Status akhir yang mungkin |
|---|---|:---:|---|
| `Transaksi = 1` (bawaan) | Kejadian yang menjadi jurnal | Ya | `Terjurnal`, `Tertahan`, `Gagal`, `Diabaikan` |
| `SaldoSubledger = 2` | Pernyataan saldo akun kontrol per periode | **Tidak** | `Tercatat`, `Gagal`, `Diabaikan` |

**Aturan penyimpanan saldo.**

| Keadaan | Perlakuan |
|---|---|
| Belum ada saldo untuk (badan hukum, periode, akun kontrol) | Baris `AccSubledgerBalance` baru |
| Sudah ada, versi pesan **lebih tinggi** | Baris yang sama **diganti** angkanya, dan dirujukkan ke kejadian terbaru. Kejadian lama tetap tersimpan sebagai jejak |
| Sudah ada, versi pesan **lebih rendah atau sama** | Kejadian `Tercatat`, baris saldo **tidak** berubah. Mencegah pesan lama yang datang terlambat menimpa koreksi |
| `SourceVersion` tidak dapat dibaca sebagai bilangan bulat positif | `400` — hanya untuk pesan saldo, karena urutan versi menentukan baris mana yang berlaku |
| Periode yang dituju berstatus **`Closed`** | Kejadian `Tercatat`, baris saldo **tidak** berubah. Angka periode tertutup tidak digeser diam-diam; selisihnya tampak saat Finance dan Accounting membandingkan catatan. Tanpa peringatan tersendiri — **diputuskan `ACC-DEC-093`** |
| Jenis belum terdaftar | `Tertahan` (`EVENT_TYPE_NOT_REGISTERED`), rincian saldo hanya ada di `RawPayload`; dibaca ulang saat diproses ulang |

**Dipakai oleh siapa.** Penghalang rekonsiliasi `ACC-DEC-076` (Wave D, `BE-ACC-P2-014`)
membandingkan `AccSubledgerBalance.Balance` dengan saldo buku besar dari
`AccControlAccountReconciliationService` yang sudah berdiri. Baris yang tidak ada = saldo belum
lengkap = penutupan ditahan. **Rinciannya kini bagian 23** — termasuk kapan penghalang mulai
berlaku (`ACC-DEC-107`), sehingga "baris yang tidak ada" hanya menahan sejak titik mulai itu.

### 22.7 Tanda terima — `ACC-DEC-085`

| Bidang DTO | Diambil dari | Catatan |
|---|---|---|
| `AccountingEventId` | `AccAccountingEvent.Id` | — |
| `EventNumber` | `AccAccountingEvent.EventNumber` | — |
| `EventStatus` | `AccAccountingEvent.EventStatus`, sebagai teks | `Diterima`, `Terjurnal`, `Tertahan`, **`Tercatat`** (pesan saldo). `Gagal`/`Diabaikan` hanya mungkin terbaca lewat kiriman ulang `200` |
| `JournalNumber` | `AccJournal.JournalNumber` lewat `JournalId` | Kosong selain `Terjurnal` |
| `AccountingPeriodCode` | Periode jurnal; untuk pesan saldo, periode rincian | — |
| `HoldReasonCode` | **Kolom baru** `AccAccountingEvent.HoldReasonCode` | Disimpan, bukan dihitung ulang, supaya kiriman ulang `200` menjawab alasan yang sama |
| `ReceivedAt` | `AccAccountingEvent.CreateDateTime`, dikirim berzona `+07:00` | Tanpa kolom baru |

`EventStatus` bertambah `Tercatat` sebagai akibat desain dari `ACC-DEC-087` — keputusan
`ACC-DEC-085` hanya menyebut tiga nilai karena ditulis untuk kejadian transaksi.

### 22.8 Akun layanan — `ACC-DEC-088`

**Nol kode Accounting.** Seluruh syaratnya diwujudkan dengan data dan pemeriksaan yang sudah ada:

| Syarat | Diwujudkan oleh | Keadaan |
|---|---|---|
| Bukan akun manusia, bukan SuperAdmin | Tata kelola akun oleh Platform | Di luar kode Accounting |
| Penugasan Departemen + Jabatan khusus yang hanya berhak `Receive` | Baris `SysAccessPolicy` — dicentang di layar Akses Role | Belum ada; syarat gerbang G3 |
| Berhak atas badan hukum tujuan | **Sementara** penjaga badan hukum `IsDefault` yang sudah ada (`ACC-DEC-043`): `LegalEntityId` pesan wajib sama dengan badan hukum utama, selain itu `403`. Otorisasi badan hukum per pengguna menunggu `ACC-DEP-008` | Penjaga sudah berdiri |
| `[AccessPermission("AccountingEvent", "Receive")]` pada `POST /` | `AccountingEventController` | Rencana |

`AccountingEvent : Receive` **dicabut dari peran Administrator** (`ACC-PERMISSION-0.7`).

### 22.9 Status model dan dampak migration

| Model | Status | Perubahan kolom | Index / unique | Migration |
|---|---|---|---|---|
| `AccAccountingEvent` | **Baru** (belum dibangun) | Tambah **`HoldReasonCode`** `string(50)?` — hanya terisi saat `Tertahan` | Tetap | Ikut migration 2 `AddAccountingEventInbox` — tabelnya belum ada, jadi cukup rancangannya yang berubah |
| `AccEventType` | **Diperbarui** (sudah berdiri, `BE-ACC-P2-017`) | Tambah **`EventKind`** `int`, wajib, bawaan `1` (`Transaksi`), `HasConversion<int>` | Tidak ada index baru | **Baru**: `AddEventKindToAccEventType`. Tanpa henti layanan — kolom baru berbawaan, baris lama otomatis `Transaksi`. Mundur: hapus kolom |
| `AccSubledgerBalance` | **Baru** | Seluruh kolom — kamus data bagian 12d | Unique `(LegalEntityId, AccountingPeriodId, ChartOfAccountId)` | **Baru**: `AddAccSubledgerBalance`, Wave D. Tanpa henti layanan — tabel baru. Mundur: hapus tabel |

| Enum | Status | Nilai | Bawaan |
|---|---|---|---|
| `AccountingEventStatus` | **Baru** (diperluas) | `Diterima = 1`, `Tertahan = 2`, `Gagal = 3`, `Terjurnal = 4`, `Diabaikan = 5`, **`Tercatat = 6`** | `Diterima` |
| `EventTypeKind` | **Baru** | `Transaksi = 1`, `SaldoSubledger = 2` | `Transaksi` |

Migration dibuat Rizki sendiri; rancangan ini hanya menetapkan isinya.

### 22.10 Class baru dan yang diperbarui

| Class | Status | Lokasi file | Fungsi | Membuka transaksi |
|---|---|---|---|---|
| `AccSubledgerBalance` | **Baru** | `Areas/Corporate/AccountingManagement/Reconciliation/Models/AccSubledgerBalance.cs` | Saldo subledger terakhir yang dinyatakan Finance per akun kontrol per periode | — |
| `AccSubledgerBalanceConfiguration` | **Baru** | `Repositories/Configurations/Corporate/AccountingManagement/Reconciliation/AccSubledgerBalanceConfiguration.cs`, mengikuti letak `MasterData/AccEventTypeConfiguration.cs` | Unique index, FK `Restrict` ke keempat induk | — |
| `EventTypeKind` | **Baru** | `Areas/Corporate/AccountingManagement/MasterData/EventType/Enums/EventTypeKind.cs` | Jenis perlakuan kejadian | — |
| `AccEventType` | **Diperbarui** | Letak sekarang | + `EventKind` | — |
| `AccEventTypeService` | **Diperbarui** | Letak sekarang | Menerima dan mengembalikan `EventKind`; **menolak mengubah `EventKind`** bila jenis itu sudah punya kejadian (`409`) | Sudah |
| `AccAccountingEventService` | **Baru** | Seperti bagian 17 | Alur bagian 22.4 | **Ya — T1, T2, T3 terpisah** |
| `AccAccountingEventSchedulerHostedService` | **Baru** | Seperti bagian 17 | Aturan bagian 22.5 | Tidak langsung |
| `AccAccountingEventSchedulerOptions` | **Baru** | `AccountingEvent/Services/`, meniru `AccRecurringJournalSchedulerOptions` | `SystemActorUserId`, `GracePeriodSeconds` | — |

**Kenapa `AccSubledgerBalance` di folder `Reconciliation`, bukan `AccountingEvent`.** Yang
memakainya adalah rekonsiliasi; kejadian hanya jalan masuknya. Folder `Reconciliation/` sudah
berdiri dengan controller, DTO, dan service, tetapi belum punya `Models/` — folder itu dibuat
bersama model pertamanya. Prefix `Acc` sudah terdaftar di registry.

### 22.11 Uang muka pasien — `ACC-DEC-091`

**Nol class, nol tabel, nol endpoint di Accounting.** Keputusan ini diwujudkan dengan:

1. Akun **Uang Muka Pasien** (kewajiban) di bagan akun sah — gerbang G2 (`ACC-TD-022`).
2. Aturan posting `PENERIMAAN-KASIR`: debit Kas, kredit Uang Muka Pasien.
3. Aturan posting untuk **kode pemakaian uang muka** yang masih ditunggu dari Finance: debit Uang
   Muka Pasien, kredit Piutang.

Yang berubah ada di Finance (`FIN-DEC-004`). Bila Finance menolak, keputusan kembali ke `grill-me`.

### 22.12 Dampak frontend

| Layar | Perubahan | Wewenang UI |
|---|---|---|
| Form jenis kejadian (`FE-ACC-P2-009`/`010`, sudah berdiri) | Satu isian pilihan **Jenis perlakuan**: Transaksi / Saldo subledger, bawaan Transaksi; terkunci bila jenis sudah punya kejadian | Letak dan bentuk isian `DEV_DISCRETION` mengikuti form yang ada |
| Daftar kotak masuk kejadian (Wave B/C, belum dibangun) | Status `Tercatat` ikut disaring dan dilabeli | `DEV_DISCRETION` |

### 22.13 Yang sengaja tidak dibuat

| Yang ditimbang | Alasan ditolak |
|---|---|
| Kolom nomor tanda terima berpenomoran | `ACC-DEC-085` memilih `Id` sebagai tanda terima |
| Kolom saldo, periode, dan akun kontrol di `AccAccountingEvent` | Hanya dipakai satu jenis kejadian; kolom kosong di hampir semua baris. `AccSubledgerBalance` menyimpannya, `RawPayload` menyimpan aslinya |
| Kode `SALDO-SUBLEDGER` ditulis mati di program | Nama kode belum disetujui Finance; `EventKind` membuatnya urusan data master |
| Endpoint terpisah untuk saldo | Bertentangan `ACC-DEC-071` dan `ACC-DEC-087` — pintu masuk yang sama |
| Pemberitahuan balik ke Finance saat penjadwal berhasil | Dilarang `ACC-DEC-002`; Finance mendapat nomor jurnal lewat kiriman ulang |
| Validasi kode yang melarang `JASA_MEDIS` pada aturan `PENGAKUAN-PIUTANG` | Ditolak `ACC-DEC-086` |
| Kolom concurrency baru di `AccAccountingEvent` | Ubah status bersyarat (bagian 22.4) sudah cukup |
| Kolom jadwal percobaan berikutnya | Dihitung dari waktu percobaan terakhir di `AccAccountingEventAttempt` |

## 23. Amendment 28 September 2026 — rekonsiliasi saldo subledger (`BE-ACC-P2-014`)

| Field | Nilai |
|---|---|
| Status | **`approved`** — Rizki, 28 September 2026 (`GATE-DESAIN-0928`) |
| Pass | `design-business-module` amendment, 28 September 2026 |
| Masukan | `00-interview-decisions.md@14` (`ACC-DEC-107`..`114`, ditambah `071`, `076`, `087`, `093`); `ACC-XMOD-0.3`; bagian 22 |
| Source SHA | `rizkiG` `b476527d`, `RizkiV2` `a6d269077` — diperiksa hari itu: `AccSubledgerBalance` dan jalur pesan saldo sudah berdiri (`027`, `028` ✅); `AccPeriodClosingService`, `AccAccountingPeriodService`, dan `AccControlAccountReconciliationService` sudah terdaftar di `Program.cs` |
| Bentuk blueprint | `SINGLE` — tidak dinilai ulang |
| `domain_architecture_readiness` | `DOMAIN_ARCHITECTURE_READY` (`ACC-DOMAIN-P2-0.1`). Nol bounded context dan nol konsep domain baru |
| Traceability | `ACC-DEC-066`, `071`, `076`, `107`, `108`, `109`, `110`, `111`, `112`, `113`, `114`; `FR-P2-040`..`044` |

### 23.1 Ringkasan — yang bertambah dan yang tidak

| Bertambah | Tidak bertambah |
|---|---|
| **Satu endpoint baca:** `GET api/v1/corporate/accounting/reconciliation/subledger-comparison` | Tabel, kolom, index, migration — **nol** (`ACC-DEC-112`) |
| **Satu butir penghalang** pada daftar periksa penutupan: `SUBLEDGER_RECONCILIATION` | Hak akses — tetap `AccountingReconciliation : Read` dan `AccountingPeriod : Close` |
| **Dua penolakan `409`:** `submit-closing` dan `close` ber-`Permanent = true` | Baris di `Program.cs` — ketiga service sudah terdaftar (baris 706, 707, 715) |
| Dua enum baru, tiga DTO baru | Pengaturan, tombol, atau hak untuk mengecualikan penghalang (`ACC-DEC-113`) |
| — | Catatan `LoggerService` untuk pembacaan layar Rekonsiliasi (`ACC-DEC-115`) |

### 23.2 Tabel kepemilikan data — tambahan

| Kelompok data | Modul pemilik | Dipakai Accounting | Dibuat ulang di Accounting |
|---|---|:---:|---|
| Hasil rekonsiliasi per akun per periode (saldo buku besar, saldo subledger, selisih, keadaan) | **Accounting** | Ya | **Tidak disimpan** — dihitung setiap kali diminta dari `AccJournalLine` dan `AccSubledgerBalance` (`ACC-DEC-112`) |

### 23.3 Aturan perhitungan — satu fungsi, tiga pemakai

Perhitungannya ditulis **sekali** sebagai method `public static` pada
`AccControlAccountReconciliationService`, lalu dipanggil layar rekonsiliasi, daftar periksa, dan
kedua titik penegakan. Kalau ketiganya menghitung sendiri-sendiri, cepat atau lambat hasilnya
berbeda — dan petugas melihat daftar periksa bersih tetapi pengajuannya ditolak `409`. Pola ini
sudah dipakai `AccPeriodClosingService.HitungKejadianAsync`.

| Langkah | Aturan | Dasar |
|---:|---|---|
| 1 | **Titik mulai.** Cari periode paling awal (menurut `StartDate`) yang punya baris `AccSubledgerBalance` belum terhapus untuk badan hukum periode ini. Bila tidak ada, atau periode yang dihitung lebih awal dari titik mulai, keadaan laporan = **`BelumBerlaku`** | `ACC-DEC-107` |
| 2 | **Akun yang ditampilkan.** Seluruh akun ber-`IsControlAccount = true` milik badan hukum itu yang belum dihapus, **ditambah** akun lain yang punya baris saldo untuk periode ini (misalnya penanda control-nya dicabut sesudah saldo tiba). Diurutkan menurut kode akun | `ACC-DEC-108` |
| 3 | **Saldo buku besar.** Jumlah baris jurnal `Posted` dengan `AccountingDate` sampai `EndDate` periode, **inklusif** — rumus yang sama dengan `gl-balances`. Yang dibandingkan adalah **`BalanceInNormalBalance`** | `ACC-DEC-109`, `110` |
| 4 | **Akun wajib.** `IsControlAccount = true` **dan** `IsPostable = true` **dan** (`IsActive = true` **atau** saldo buku besar langkah 3 bukan nol) | `ACC-DEC-108` |
| 5 | **Saldo subledger.** Baris `AccSubledgerBalance` untuk (badan hukum, periode, akun). Tanggal cut-off-nya sah hanya bila `AsOfDate` **sama dengan** `EndDate` periode | `ACC-DEC-110` |
| 6 | **Keadaan per akun.** Tanpa baris → `BelumDiterima`. Ada baris, cut-off bukan akhir periode → `CutOffBukanAkhirPeriode`. Ada baris, cut-off sah, `Balance` **sama persis** dengan saldo buku besar → `Cocok`. Selain itu → `Berselisih` | `ACC-DEC-076`, `110` |
| 7 | **Menahan per akun.** Akun wajib yang keadaannya **bukan** `Cocok`; **atau** akun tidak wajib yang keadaannya `Berselisih`. Akun tidak wajib yang tak punya saldo tidak menahan | `ACC-DEC-108` |
| 8 | **Keadaan laporan.** `BelumBerlaku` (langkah 1) → tidak ada akun yang menahan. Sudah berlaku dan nol akun menahan → **`Bersih`**. Sudah berlaku dan sekurang-kurangnya satu akun menahan → **`BelumBersih`** | `ACC-DEC-107`, `113` |

**Selisih** = saldo buku besar − saldo subledger, hanya dihitung untuk `Cocok` dan `Berselisih`.
Positif berarti buku besar **lebih besar** daripada subledger. Toleransinya nol: dibandingkan pada
dua angka desimal, tanpa pembulatan dan tanpa batas "cukup dekat" (`ACC-DEC-076`).

**Contoh — periode `2026-09`, badan hukum yang menerima saldo pertamanya untuk `2026-09`:**

| Akun | Wajib? | Buku besar per 30 Sep | Saldo subledger | Keadaan | Menahan? |
|---|:---:|---:|---|---|:---:|
| 1-1100 Kas (induk) | Tidak | 0 | — | `BelumDiterima` | Tidak |
| 1-1101 Kas Kasir | Ya | 25.000.000 | 25.000.000, cut-off 30 Sep, versi 3 | `Cocok`, selisih 0 | Tidak |
| 1-1201 Piutang Penjamin | Ya | 80.000.000 | 78.500.000, cut-off 15 Sep, versi 1 | `CutOffBukanAkhirPeriode` | **Ya** |
| 2-1101 Utang Supplier | Ya | 30.000.000 | 29.999.500, cut-off 30 Sep | `Berselisih`, selisih 500 | **Ya** |
| 1-1102 Kas Kecil | Ya | 0 | — | `BelumDiterima` | **Ya** — nol di buku besar tidak membebaskan |

Keadaan laporan: **`BelumBersih`**, tiga akun menahan. Periode `2026-08` badan hukum yang sama
dihitung `BelumBerlaku`, karena saldo pertamanya untuk `2026-09`.

### 23.4 Butir penghalang pada daftar periksa penutupan

`GET /periods/{id}/closing-checklist` membawa **empat** penghalang. Butir keempat ditambahkan di
**belakang** tiga yang sudah ada; bentuk respons tidak berubah.

| Bidang | `BelumBerlaku` | `Bersih` | `BelumBersih` |
|---|---|---|---|
| `Code` | `SUBLEDGER_RECONCILIATION` | sama | sama |
| `Title` | "Rekonsiliasi saldo subledger" | sama | sama |
| `State` | `NotYetAvailable` | `Evaluated` | `Evaluated` |
| `Count` | `0` | `0` | Jumlah akun yang menahan |
| `IsBlocking` | `false` | `false` | `true` |
| `Message` | "Belum dapat diperiksa: rekonsiliasi saldo subledger belum berlaku untuk periode ini." | "Seluruh control account cocok dengan saldo subledger." | Rincian per keadaan, contoh: "1 control account belum menerima saldo subledger, 1 saldonya bertanggal cut-off bukan akhir periode, 1 berselisih." |
| `UnavailableReason` | "Finance belum pernah mengirim saldo subledger untuk badan hukum ini." — **atau**, bila titik mulai sudah ada: "Rekonsiliasi saldo subledger berlaku mulai periode 2026-11." | — | — |

Akibat pada akar respons: `CanSubmitClosing` otomatis salah selama keadaan `BelumBersih`, karena
butirnya `Evaluated` dengan `Count` lebih dari nol — mesin yang ada tidak diubah. Selama
`BelumBerlaku`, butir ini ikut dihitung `NotYetAvailableCount` dan `IsComplete` bernilai salah.

### 23.5 Dua titik penegakan — `ACC-DEC-111`

| Titik | Method | Kapan diperiksa | Bila `BelumBersih` |
|---|---|---|---|
| Ajukan | `AccPeriodClosingService.SubmitClosingAsync` | Sesudah pemeriksaan `UNPOSTED_JOURNALS` dan `FAILED_EVENTS`, sebelum riwayat ditulis | `409` "Rekonsiliasi saldo subledger periode September 2026 belum bersih: {rincian}." Nol perubahan data |
| Tutup permanen | `AccAccountingPeriodService.CloseAsync` | Hanya bila `Permanent = true` dan perpindahan `SoftClosed` → `Closed` sah menurut `PeriksaPerpindahanTutup` | `409` "Periode September 2026 belum dapat ditutup permanen: rekonsiliasi saldo subledger belum bersih — {rincian}." Periode tetap `SoftClosed` |
| Setujui, Tolak, Buka kembali | — | **Tidak** diperiksa | — |

`{rincian}` memakai kalimat yang sama dengan `Message` butir daftar periksa, supaya layar dan
penolakan tidak pernah berbunyi berbeda. Keadaan `BelumBerlaku` **tidak** menahan di titik mana pun.

**Risiko yang diterima.** Pemeriksaan dan perubahan status tidak dikunci bersama. Pesan saldo yang
tiba pada milidetik yang sama dengan Tutup Permanen dapat lolos membaca status `SoftClosed` lalu
mengganti baris sesudah periode menjadi `Closed`. Kemungkinannya kecil: Finance mengirim saldo saat
menutup periodenya sendiri, sedangkan Tutup Permanen adalah tindakan manual beberapa hari
sesudahnya. Selisih seperti itu tetap terlihat di layar Rekonsiliasi dan dibereskan lewat pembukaan
kembali beralasan (`ACC-DEC-027`).

### 23.6 Endpoint baru

`[Tags("Corporate / Accounting / Reconciliation")]` — tag yang sama dengan `gl-balances`.
Base URL: `api/v1/corporate/accounting/reconciliation` — **Rencana (belum tersedia)**.

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/subledger-comparison` | Perbandingan saldo buku besar dengan saldo subledger seluruh control account pada **satu periode**, beserta selisih dan keadaan per akun. **Tidak menyimpan apa pun** | `[AccessPermission("AccountingReconciliation", "Read")]` | `SubledgerComparisonQuery` — `accountingPeriodId` wajib, pada query | `ApiResponse<SubledgerComparisonReportResponse>` |

Kode status: `200` berhasil — termasuk keadaan `BelumBerlaku` dan badan hukum tanpa control
account (daftar kosong); `400` `accountingPeriodId` kosong; `404` periode tidak ditemukan; `409`
penjaga badan hukum utama (`ACC-DEC-043`); `401`/`403` seperti seluruh endpoint Accounting. Bentuk
bidang lengkap ada di `contracts/api-contract.md` grup Reconciliation.

### 23.7 Class diagram — potongan yang berubah

```mermaid
classDiagram
    class ReconciliationController {
        +GetGlBalances(query)
        +GetSubledgerComparison(query)
    }
    class AccControlAccountReconciliationService {
        +GetGlBalancesAsync(query)
        +GetSubledgerComparisonAsync(query)
        +HitungRekonsiliasiSubledgerAsync(db, periode)$
    }
    class AccPeriodClosingService {
        +GetChecklistAsync(periodId)
        +SubmitClosingAsync(periodId, request, actor)
    }
    class AccAccountingPeriodService {
        +CloseAsync(id, request, actor)
    }
    class SubledgerComparisonReportResponse {
        +SubledgerReconciliationState ReconciliationState
        +List~SubledgerComparisonAccountResponse~ Accounts
    }
    class AccSubledgerBalance
    ReconciliationController --> AccControlAccountReconciliationService
    AccPeriodClosingService ..> AccControlAccountReconciliationService : static
    AccAccountingPeriodService ..> AccControlAccountReconciliationService : static
    AccControlAccountReconciliationService --> AccSubledgerBalance : membaca
    AccControlAccountReconciliationService --> SubledgerComparisonReportResponse : menghasilkan
```

### 23.8 Class baru dan yang diperbarui

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Membuka transaksi |
|---|---|---|---|---|---|
| `ReconciliationController` | **Diperbarui** | `Areas/Corporate/AccountingManagement/Reconciliation/Controllers/ReconciliationController.cs` | + action `GetSubledgerComparison`, `[HttpGet("subledger-comparison")]`, `[AccessAction("Read", "Read Control Account Reconciliation", ...)]`, `[AccessPermission("AccountingReconciliation", "Read")]` | Frontend | Tidak |
| `AccControlAccountReconciliationService` | **Diperbarui** | `.../Reconciliation/Services/AccControlAccountReconciliationService.cs` | + `GetSubledgerComparisonAsync` (penjaga badan hukum, cari periode, panggil fungsi statis); + `public static HitungRekonsiliasiSubledgerAsync(ApplicationDbContext, AccAccountingPeriod, CancellationToken)` — aturan bagian 23.3. Perhitungan saldo buku besar dipisah menjadi pembantu statis yang dipakai bersama `GetGlBalancesAsync`, **tanpa** mengubah angka `gl-balances` | Controller; `AccPeriodClosingService`; `AccAccountingPeriodService` | Tidak — hanya membaca |
| `SubledgerReconciliationState` | **Baru** | `.../Reconciliation/Enums/SubledgerReconciliationState.cs` | `BelumBerlaku = 1`, `Bersih = 2`, `BelumBersih = 3`. Tanpa bawaan — selalu diisi | — | — |
| `SubledgerReconciliationItemStatus` | **Baru** | `.../Reconciliation/Enums/SubledgerReconciliationItemStatus.cs` | `Cocok = 1`, `Berselisih = 2`, `BelumDiterima = 3`, `CutOffBukanAkhirPeriode = 4`. Tanpa bawaan | — | — |
| `SubledgerComparisonQuery`, `SubledgerComparisonReportResponse`, `SubledgerComparisonAccountResponse` | **Baru** | `.../Reconciliation/DTOs/ControlAccountReconciliationDtos.cs` — berkas yang sama dengan DTO `gl-balances` | Bentuk di `api-contract.md` | — | — |
| `AccPeriodClosingService` | **Diperbarui** | `.../AccountingPeriod/Services/AccPeriodClosingService.cs` | + konstanta `KodeRekonsiliasiSubledger = "SUBLEDGER_RECONCILIATION"`; butir keempat di `GetChecklistAsync` (bagian 23.4); pemeriksaan ulang di `SubmitClosingAsync` (bagian 23.5) | Controller periode | Tidak berubah |
| `AccAccountingPeriodService` | **Diperbarui** | `.../AccountingPeriod/Services/AccAccountingPeriodService.cs` | Pemeriksaan di `CloseAsync` untuk tutup permanen (bagian 23.5) | Controller periode | Tidak berubah |

### 23.9 Arsitektur folder

```
Areas/Corporate/AccountingManagement/Reconciliation/
├── Controllers/ReconciliationController.cs              Diperbarui
├── DTOs/ControlAccountReconciliationDtos.cs             Diperbarui (+3 DTO)
├── Enums/                                               Baru — folder dibuat bersama enum pertamanya
│   ├── SubledgerReconciliationState.cs                  Baru
│   └── SubledgerReconciliationItemStatus.cs             Baru
├── Models/AccSubledgerBalance.cs                        Sudah ada (BE-ACC-P2-027)
└── Services/AccControlAccountReconciliationService.cs   Diperbarui
Areas/Corporate/AccountingManagement/AccountingPeriod/Services/
├── AccPeriodClosingService.cs                           Diperbarui
└── AccAccountingPeriodService.cs                        Diperbarui
```

Folder `Enums/` per sub-area mengikuti `AccountingEvent/Enums/` dan `MasterData/EventType/Enums/`.

### 23.10 Status model, migration, dan data master

| Hal | Isi |
|---|---|
| Model | **Nol berubah.** `AccSubledgerBalance`, `AccChartOfAccount`, `AccAccountingPeriod`, `AccJournal`, `AccJournalLine` dibaca apa adanya |
| Migration | **Tidak ada.** `BE-ACC-P2-014` tidak menyentuh `ApplicationDbContext` maupun snapshot |
| Data master awal | Tidak ada yang baru. **Prasyarat pakai:** control account ditandai di daftar akun, dan jenis kejadian ber-`EventKind = SaldoSubledger` terdaftar (sudah ada sejak `022`/`028`) |
| Mundur bila gagal | Kembalikan source; tidak ada data yang perlu dipulihkan |

**Akibat di `QuilvianNewDevRizki`.** Baris saldo `2026-09` untuk 1-1002 (versi 4, Rp 0) dan 1-1003
(Rp 1.000.000) sudah ada, sehingga begitu `014` berjalan rekonsiliasi di dev **menyala sejak
September 2026**. Setiap control account wajib lain di badan hukum itu akan menahan penutupan
September sampai saldonya dikirim lewat Swagger.

### 23.11 Yang sengaja tidak dibuat

| Yang ditimbang | Alasan ditolak |
|---|---|
| Tabel potret hasil rekonsiliasi | `ACC-DEC-112` — potret saat ditutup sudah terjaga oleh baris saldo yang membeku di periode `Closed` |
| Kolom atau isian "periode mulai rekonsiliasi" | `ACC-DEC-107` — titik mulai diturunkan dari data, supaya tidak ada tuas untuk menghindari penghalang |
| Service baru khusus rekonsiliasi subledger | Menuntut baris baru di `Program.cs`; method statis pada service yang sudah terdaftar cukup |
| Memperluas `gl-balances` dengan parameter periode | Mengubah arti endpoint yang sudah dipakai layar lain; satu endpoint satu pertanyaan |
| Pemeriksaan rekonsiliasi pada Setujui | `ACC-DEC-111` |
| Hak atau tombol pengecualian | `ACC-DEC-113` |
| Menolak `400` pesan saldo bertanggal cut-off bukan akhir periode | `ACC-DEC-110` — `028` dan `ACC-XMOD` tidak diubah |
| Toleransi selisih, pembulatan ke ribuan | `ACC-DEC-076` — toleransi nol |

## 24. Amendment 29 September 2026 — draft jurnal hasil kejadian — **approved** Rizki (`GATE-DESAIN-0929`)

Dasar: `ACC-DEC-116`..`121` (`00-interview-decisions.md` revision 15). Nol tabel baru, nol kolom
baru, **nol migration** — `AccAccountingEvent.JournalId` sudah ber-index
(`AccAccountingEventConfiguration`, `HasIndex(x => x.JournalId)`). Nol endpoint baru, nol hak baru,
nol perubahan `Program.cs`.

### 24.1 Kepemilikan dan batas transaksi

Jurnal milik `JournalManagement`; kejadian milik `AccountingEvent`. Penghapusan jurnal hasil
kejadian mengubah keduanya, sehingga dikerjakan **satu transaksi database** yang dibuka
`AccJournalService.DeleteAsync`:

1. Periksa status jurnal (aturan lama).
2. Cari kejadian tidak terhapus yang `JournalId`-nya menunjuk jurnal ini. Tidak ada → aturan lama
   apa adanya (jurnal manual).
3. Ada → izinkan `Draft` **dan** `Rejected`; tandai jurnal dan barisnya terhapus.
4. Kejadian: `ExecuteUpdate` bersyarat `EventStatus = Terjurnal AND JournalId = {id}` → `Gagal`,
   `JournalId = null`. Nol baris berubah → rollback, `409`.
5. Tambah satu `AccAccountingEventAttempt` gagal (`AttemptNumber` = terakhir + 1) berpesan
   "Jurnal draft {nomor} dihapus oleh {nama}.", nama dari pembaca nama aktor `BE-ACC-015`.
6. Commit. Gagal di langkah mana pun → rollback penuh.

Langkah 4–5 ditulis sebagai method `public static` milik `AccAccountingEventService` yang menerima
`ApplicationDbContext` dan dipanggil `AccJournalService` di dalam transaksinya — pola "static pada
service yang sudah terdaftar", tanpa registrasi DI baru.

### 24.2 Class yang berubah

| Class | Status | Lokasi | Perubahan |
|---|---|---|---|
| `AccJournalService` | Diperbarui | `JournalManagement/Services/` | `DeleteAsync` (langkah 24.1), `UpdateAsync` (`409` jurnal hasil kejadian), `PeriksaDapatDisunting` (pengecualian `Rejected` hasil kejadian), `TindakanTersedia` (tanpa `update`; `delete` pada `Rejected` hasil kejadian), pemetaan rincian (+2 bidang) |
| `AccAccountingEventService` | Diperbarui | `AccountingEvent/Services/` | + method `public static` pelepas tautan jurnal (langkah 24.1 butir 4–5) |
| `AccPeriodClosingService` | Diperbarui | `AccountingPeriod/Services/` | `HitungJurnalBelumDisahkanAsync`: `Draft`/`PendingApproval`/`Approved` **atau** (`Rejected` **dan** ditunjuk kejadian tidak terhapus) — dipakai daftar periksa dan `submit-closing` sekaligus |
| `JournalDetailResponse` | Diperbarui | `JournalManagement/DTOs/` | + `SourceAccountingEventId` (`Guid?`), `SourceAccountingEventNumber` (`string?`, maks 50 seperti `EventNumber`), tidak sensitif |
| `JournalController` | Sudah ada | `JournalManagement/Controllers/` | Tidak berubah — atribut akses tetap `Journal : Update` / `Journal : Delete` |

### 24.3 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Status kejadian baru (mis. "Jurnal Dihapus") | `Gagal` sudah membawa arti yang dibutuhkan: tampil di Kotak Masuk, dapat dicoba ulang atau diabaikan, dan menahan tutup bulan |
| Body alasan pada `DELETE` | `ACC-DEC-117` — catatan otomatis; alasan tertulis terjamin lewat Abaikan |
| Hak `Journal : DeleteEventDraft` | `ACC-DEC-121` |
| Membalik kejadian otomatis saat penyetuju menolak | Risiko terjurnal dua kali (`ACC-DEC-120` memilih penahan tutup bulan) |
| Kolom asal-usul di `AccJournal` | Tautan sudah ada di sisi kejadian; menambah kolom menuntut migration dan dua sumber kebenaran |

### 24.4 Pengujian developer

Skenario `A1`..`A10` pada `00-interview-decisions.md` bagian *Keputusan draft jurnal hasil kejadian*,
lewat Swagger dan layar; tanpa SQL. Automated test bukan acceptance (`ACC-DEC-081`).

## 25. Amendment 24 November 2026 — buku besar, laba rugi, dan neraca (ACC-FIN-005 + 008) — **approved** Rizki (`GATE-DESAIN-1124`)

Dasar: `ACC-DEC-141`..`154` (`00-interview-decisions.md` revision 19), gerbang
[`evidence/19`](evidence/19-finishing-005-008-requirement-completeness-gate.md)
(`READY_FOR_DOMAIN_DESIGN`, arsitektur domain `NOT_RUN`), dan
[peta kemampuan finishing](finishing/01-capability-map-finishing.md). Source acuan: `rizkiG`
`1f353c45`.

**Ringkasnya:** nol tabel baru, nol kolom baru, **nol migration**, nol hak akses baru, nol
perubahan `Program.cs`. Tujuh endpoint baru dan satu endpoint lama yang diperluas tanpa
mematahkan bentuknya, seluruhnya di `GeneralLedgerController` yang sudah ada — nol controller baru. Seluruhnya **membaca**; tidak satu pun menulis ke database.

### 25.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai slice ini | Dibuat ulang? |
|---|---|---|---|
| Baris jurnal, kepala jurnal | Accounting — `JournalManagement` | Dibaca sebagai satu-satunya sumber angka | Tidak |
| Bagan akun (jenis, induk, tingkat) | Accounting — `MasterData/ChartOfAccount` | Dibaca untuk pengelompokan dan hierarki | Tidak |
| Jenis jurnal (`JT`) | Accounting — `MasterData/JournalType` | Dibaca untuk mengenali jurnal penutup tahun | Tidak |
| Periode akuntansi | Accounting — `AccountingPeriod` | Dibaca untuk rentang tanggal dan tahun buku | Tidak |
| Kejadian akuntansi | Accounting — `AccountingEvent` | Dibaca untuk kolom Asal | Tidak |
| Penerbitan jurnal berulang | Accounting — `RecurringJournal` | Dibaca untuk kolom Asal | Tidak |
| Unit biaya (`MstCostCenter`) | HR Master Data — Organization | Dibaca untuk saringan dan nama unit | Tidak |
| Badan hukum (`MstLegalEntity`) | HR Master Data — Organization | Dibaca lewat penjaga badan hukum yang ada | Tidak |
| Hasil hitung laporan | — | **Tidak disimpan.** Dihitung ulang setiap permintaan | — |

**Contoh mengapa hasil tidak disimpan:** bila neraca November disimpan pukul 10.00, lalu sebuah jurnal
koreksi November disahkan pukul 11.00, neraca tersimpan menjadi salah tanpa ada yang tahu. Menghitung
ulang dari baris jurnal menjamin neraca, neraca saldo, dan buku besar selalu sepakat.

### 25.2 Class diagram

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetMovements(query)
        +GetMovementSummary(query)
        +ExportMovements(query)
        +ExportTrialBalance(query)
        +GetIncomeStatement(query)
        +ExportIncomeStatement(query)
        +GetBalanceSheet(query)
        +ExportBalanceSheet(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetMovementsAsync()
        +GetMovementSummaryAsync()
        +GetTrialBalanceAsync()
        +GetIncomeStatementAsync()
        +GetBalanceSheetAsync()
        +BuildMovementCsvAsync()
        +BuildTrialBalanceCsvAsync()
        +BuildIncomeStatementCsvAsync()
        +BuildBalanceSheetCsvAsync()
    }
    class AccLedgerCsv {
        <<Baru, static>>
        +Tulis(kepala, kolom, baris) byte[]
        +Angka(decimal) string
        +Teks(string) string
    }
    class AccJournalLine
    class AccJournal
    class AccChartOfAccount
    class AccAccountingPeriod
    class AccAccountingEvent
    class AccRecurringJournalRun
    class MstCostCenter

    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService --> AccLedgerCsv
    AccGeneralLedgerService ..> AccJournalLine : baca Posted
    AccGeneralLedgerService ..> AccJournal
    AccGeneralLedgerService ..> AccChartOfAccount
    AccGeneralLedgerService ..> AccAccountingPeriod
    AccGeneralLedgerService ..> AccAccountingEvent : asal
    AccGeneralLedgerService ..> AccRecurringJournalRun : asal
    AccGeneralLedgerService ..> MstCostCenter : saringan
```

Ketujuh model di bagian bawah diagram berstatus **Sudah ada** dan tidak berubah.

### 25.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Transaksi DB |
|---|---|---|---|---|
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + tujuh action: `GET movements/summary`, `GET movements/export`, `GET trial-balance/export`, `GET income-statement`, `GET income-statement/export`, `GET balance-sheet`, `GET balance-sheet/export`. Semua `[AccessPermission("GeneralLedger", "Read")]` dan `[AccessAction("Read", ...)]`. **Bukan** controller baru: atribut kelas `[AccessController(moduleCode: "ACCOUNTING_GENERAL_LEDGER")]` membuat setiap controller menjadi modul akses tersendiri di Akses Role, dan `ACC-DEC-150` menetapkan nol hak baru | Tidak |
| `AccGeneralLedgerService` | Diperbarui — dijadikan `partial` | `GeneralLedger/Services/AccGeneralLedgerService.cs` (yang ada) + `AccGeneralLedgerService.Movement.cs`, `AccGeneralLedgerService.FinancialStatement.cs`, `AccGeneralLedgerService.Export.cs` (baru) | Satu-satunya service buku besar. Dipecah per berkas supaya berkas lama tidak membengkak, tetapi tetap **satu** registrasi `AddScoped<AccGeneralLedgerService>()` yang sudah ada | Tidak — seluruh query `AsNoTracking` |
| `AccLedgerCsv` | Baru, `static` | `GeneralLedger/Services/AccLedgerCsv.cs` | Menyusun berkas CSV (bagian 25.7). Murni, tanpa database | — |
| `LedgerMovementQuery` | Diperbarui | `GeneralLedger/DTOs/GeneralLedgerDtos.cs` | + `CostCenterId` (`Guid?`) | — |
| `LedgerMovementResponse` | Diperbarui | sama | + 11 field asal dan unit biaya (bagian 25.5) | — |
| `LedgerMovementSummaryResponse` | Baru | sama | Saldo awal, total debit, total kredit, saldo akhir, jumlah baris | — |
| `IncomeStatementQuery`, `BalanceSheetQuery` | Baru | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Query laporan | — |
| `IncomeStatementResponse`, `BalanceSheetResponse`, `FinancialStatementSectionResponse`, `FinancialStatementRowResponse`, `FinancialStatementAmountsResponse` | Baru | sama | Bentuk laporan (kontrak `ACC-API-0.17`) | — |
| `LedgerSourceKind` | Baru, enum | `GeneralLedger/Enums/LedgerSourceKind.cs` | `Manual = 1`, `AccountingEvent = 2`, `RecurringJournal = 3`, `YearEnd = 4`, `Correction = 5`; tanpa nilai bawaan | — |
| `FinancialStatementRowKind` | Baru, enum | `GeneralLedger/Enums/FinancialStatementRowKind.cs` | `Account = 1` (akun transaksi), `Group = 2` (akun induk, subtotal), `Computed = 3` (baris laba hitungan neraca) | — |

**Mengapa `partial`, bukan service baru.** Service baru menuntut satu baris registrasi baru di
`Program.cs`, sedangkan kesepakatan kerja Accounting adalah tidak menambah kode ke berkas itu dan
memakai service yang sudah terdaftar. Kelima kemampuan juga memakai penyaring yang sama,
`BarisDisahkan`; memecahnya ke service lain berarti menyalin penyaring itu, persis yang dihindari
kepala service ini.

### 25.4 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                     Diperbarui
├── DTOs/
│   ├── GeneralLedgerDtos.cs                           Diperbarui
│   └── FinancialStatementDtos.cs                      Baru
├── Enums/                                             Baru (folder)
│   ├── LedgerSourceKind.cs                            Baru
│   └── FinancialStatementRowKind.cs                   Baru
└── Services/
    ├── AccGeneralLedgerService.cs                     Diperbarui (kata kunci partial; GetMovementsAsync dipindah)
    ├── AccGeneralLedgerService.Movement.cs            Baru
    ├── AccGeneralLedgerService.FinancialStatement.cs  Baru
    ├── AccGeneralLedgerService.Export.cs              Baru
    └── AccLedgerCsv.cs                                Baru
```

`GetMovementsAsync` **dipindah** ke `AccGeneralLedgerService.Movement.cs` bersama perluasannya, karena
method itu yang berubah paling banyak. Komentar lama ikut pindah apa adanya; baris baru tanpa
komentar. `BarisDisahkan` tetap di berkas lama dan tetap `private` — `partial` membuatnya terlihat
dari berkas lain kelas yang sama.

### 25.5 Buku besar — perluasan mutasi

**Saringan unit biaya (`ACC-DEC-147` butir 1).** Bila `CostCenterId` diisi, penyaring
`CostCenterId == nilai` diterapkan pada dasar query **sebelum** saldo pembuka dan saldo sebelum
halaman dihitung. Ketiga angka — saldo awal, saldo berjalan, saldo akhir — menjadi bagian akun milik
unit itu.

**Contoh:** akun Beban Obat (5-1001) November 2026: Radiologi Rp 4.000.000, Farmasi Rp 9.000.000.
Tanpa saringan, saldo akhir Rp 13.000.000. Dengan saringan Radiologi, saldo akhir Rp 4.000.000.

**Field baru per baris mutasi** — seluruhnya tambahan; field lama tidak berubah nama, tipe, maupun
arti:

| Field | Tipe | Isi |
|---|---|---|
| `JournalId` | `Guid` | Pengenal jurnal untuk membuka rinciannya |
| `JournalTypeCode` | `string` | Contoh `JU`, `JP`, `JB`, `JT` |
| `DocumentNumber` | `string?` | Nomor dokumen kepala jurnal |
| `CostCenterId` | `Guid?` | Unit biaya baris |
| `CostCenterCode` | `string?` | Kode unit biaya |
| `CostCenterName` | `string?` | Nama unit biaya |
| `SourceKind` | `LedgerSourceKind` | Asal jurnal |
| `SourceLabel` | `string` | Bunyi asal untuk layar dan CSV |
| `AccountingEventId` | `Guid?` | Diisi bila asalnya kejadian, untuk tautan ke Kotak Masuk Kejadian |
| `RecurringTemplateId` | `Guid?` | Diisi bila asalnya jurnal berulang |
| `ReversalOfJournalId` | `Guid?` | Diisi bila asalnya koreksi |

**Penentuan asal (`ACC-DEC-148`).** Diperiksa berurutan; yang pertama cocok dipakai:

| Urutan | `LedgerSourceKind` | Syarat | `SourceLabel` |
|---:|---|---|---|
| 1 | `Correction` | `ReversalOfJournalId` terisi | `Koreksi · {nomor jurnal yang dikoreksi}` |
| 2 | `YearEnd` | Jenis jurnal `JT` | `Tutup Tahun` |
| 3 | `AccountingEvent` | Ada `AccAccountingEvent` tidak terhapus dengan `JournalId` = jurnal ini | `{SourceModule} · {SourceTransactionId}` |
| 4 | `RecurringJournal` | Ada `AccRecurringJournalRun` dengan `JournalId` = jurnal ini | `Jurnal Berulang · {TemplateName}` |
| 5 | `Manual` | Selain di atas | `Manual`, atau `Manual · {DocumentNumber}` bila ada |

Pencarian asal dilakukan **sekali per halaman** untuk seluruh `JournalId` di halaman itu (paling
banyak 200), bukan per baris. Kedua kolom pencariannya sudah ber-index
(`AccAccountingEvent.JournalId`, `AccRecurringJournalRun.JournalId`).

**Endpoint ringkasan.** `GET movements/summary` menerima query yang sama tanpa nomor halaman dan
mengembalikan saldo awal, total debit, total kredit, saldo akhir, dan jumlah baris untuk **seluruh**
rentang. Dipisah dari daftar berhalaman supaya bentuk `PagedResult` yang sudah dipakai layar tidak
berubah. **Contoh:** akun 1-1001, 1–30 November, saldo awal Rp 12.000.000, debit Rp 40.000.000, kredit
Rp 31.000.000 → saldo akhir Rp 21.000.000, 640 baris.

### 25.6 Laba rugi dan neraca — cara menghitung

Seluruh hitungan memakai `BarisDisahkan(legalEntityId)` yang sudah ada sebagai pintu masuk tunggal.

**Rentang tanggal (`ACC-DEC-144`).** Dari periode terpilih `P`:

| Besaran | Rumus |
|---|---|
| Awal tahun buku `AwalTB(P)` | `StartDate` terkecil dari periode badan hukum yang sama dengan `FiscalYear = P.FiscalYear` |
| Periode pembanding laba rugi `Q` | Periode badan hukum yang sama dengan `FiscalYear = P.FiscalYear − 1` dan `PeriodMonth = P.PeriodMonth`; boleh tidak ada |
| Tanggal pembanding neraca | `EndDate` terbesar dari periode `FiscalYear = P.FiscalYear − 1`; boleh tidak ada |
| Kolom laba rugi | Periode `[P.StartDate, P.EndDate]`; YTD `[AwalTB(P), P.EndDate]`; pembanding `[Q.StartDate, Q.EndDate]` dan `[AwalTB(Q), Q.EndDate]` |
| Kolom neraca | Saldo sampai `P.EndDate`; pembanding saldo sampai tanggal pembanding |

**Pengecualian laba rugi (`ACC-DEC-142`).** Baris jurnal dikecualikan bila jurnalnya berjenis `JT`,
atau `ReversalOfJournalId`-nya menunjuk jurnal berjenis `JT`. Jenis `JT` dicari menurut kodenya lewat
`AccJournalTypeService.CariMenurutKodeAsync` yang sudah ada — tidak ada Guid tertulis di kode. Bila
jenis `JT` tidak ada di master, tidak ada yang dikecualikan.

**Nilai per akun (`ACC-DEC-145`).** Aset dan Beban: debit − kredit. Liabilitas, Ekuitas, Pendapatan:
kredit − debit. `NormalBalance` tidak dipakai. Laba bersih = total Pendapatan − total Beban.

**Baris laba hitungan neraca (`ACC-DEC-143`).** Untuk tanggal neraca `T` dengan awal tahun buku
`AwalTB`:

| Baris | Rumus |
|---|---|
| Laba (Rugi) Tahun Berjalan | Σ (kredit − debit) seluruh baris akun Pendapatan dan Beban bertanggal `[AwalTB, T]`, **termasuk** `JT` |
| Laba (Rugi) Tahun Lalu Belum Ditutup | Σ (kredit − debit) seluruh baris akun Pendapatan dan Beban bertanggal `< AwalTB`, termasuk `JT`. Tampil hanya bila ≠ 0 |
| Tahun buku yang belum ditutup | Dari baris yang sama, dikelompokkan menurut `FiscalYear` periode jurnalnya; setiap tahun yang jumlahnya ≠ 0 disebut dalam peringatan |

**Contoh lengkap neraca 31 Maret 2027.** 2026: pendapatan Rp 900.000.000, beban Rp 700.000.000, belum
ada `JT`. Januari–Maret 2027: pendapatan Rp 250.000.000, beban Rp 205.000.000.
Laba Tahun Lalu Belum Ditutup = Rp 200.000.000, dengan peringatan "Tahun buku 2026 belum ditutup";
Laba Tahun Berjalan = Rp 45.000.000. Sesudah `JT` 2026 (31 Desember 2026) disahkan: baris pertama
menjadi Rp 0 dan hilang, akun Laba Ditahan bertambah Rp 200.000.000, total ekuitas tidak berubah.

**Hierarki (`ACC-DEC-146`).** Seluruh akun badan hukum dari jenis yang relevan dimuat sekali
(termasuk nonaktif), lalu pohonnya disusun di memori dari `ParentAccountId`:

1. Akun berjenis sama dengan induknya → anak induk itu.
2. Induk berjenis lain → naik ke leluhur terdekat berjenis sama; tidak ada → akar kelompok jenisnya
   (cadangan `C-05`).
3. Nilai akun induk = jumlah nilai turunannya. Akun induk tidak pernah punya baris jurnal sendiri,
   karena `AccChartOfAccountService.CreateAsync` menolak memberi anak pada akun yang sudah
   bertransaksi.
4. Baris disembunyikan bila seluruh kolom nilainya nol dan `IncludeZeroAccounts = false`; induk
   disembunyikan bila semua turunannya tersembunyi.
5. Urutan dalam satu tingkat: `AccountCode` naik.

Pohon dikirim sebagai **daftar datar berurutan pra-order** dengan `Depth` dan `ParentAccountId`,
supaya layar dan CSV membaca urutan yang sama tanpa menyusun ulang.

**Beban query.** Laba rugi: empat jumlah terkelompok per akun (periode, YTD, dan kedua
pembandingnya). Neraca: dua jumlah terkelompok per akun ditambah dua jumlah laba dan satu
pengelompokan tahun buku. Seluruhnya `GROUP BY` di database; tidak ada baris jurnal yang ditarik ke
memori.

**Saringan unit biaya laba rugi (`ACC-DEC-147` butir 2).** Bila diisi, keempat jumlah hanya memuat
baris berunit biaya itu, dan respons membawa `CostCenterNotice` berbunyi tetap: "Hanya baris jurnal
yang mencatat unit biaya ini yang dihitung. Pendapatan dan beban yang dicatat tanpa unit biaya tidak
ikut."

### 25.7 Berkas CSV (`ACC-DEC-149`, `153`)

| Aspek | Ketetapan desain | Alasan |
|---|---|---|
| Pengodean | UTF-8 dengan BOM | Excel mengenali huruf non-ASCII pada nama akun |
| Pemisah kolom | `;` | Pemisah daftar bawaan Excel berbahasa Indonesia |
| Angka | Tanpa pemisah ribuan, desimal koma, dua angka di belakang koma, minus di depan. Contoh `-1250000,00` | Terbaca sebagai angka oleh Excel berbahasa Indonesia |
| Teks | Diapit `"`; tanda `"` di dalamnya digandakan | Keterangan jurnal dapat memuat `;` |
| Pengaman rumus | Teks yang diawali `=`, `+`, `-`, `@` diberi awalan `'` | Mencegah sel dibaca sebagai rumus saat dibuka (*CSV injection*) |
| Baris kepala | Nama laporan, badan hukum, periode atau rentang, saringan, waktu unduh WIB; satu baris kosong; lalu judul kolom | Berkas tetap bermakna bila diteruskan ke orang lain |
| Nama berkas | `buku-besar_{kode akun}_{yyyyMMdd}-{yyyyMMdd}.csv`, `neraca-saldo_{kode periode}.csv`, `laba-rugi_{kode periode}[_{kode unit}].csv`, `neraca_{kode periode}.csv` | — |
| Batas baris buku besar | 50.000 baris; lebih dari itu ditolak `422` dengan anjuran mempersempit rentang | Menjaga memori server; satu akun satu tahun jarang melewatinya |

Butir pemisah kolom dan angka berstatus `PROPOSED` (`evidence/19` butir 14b) dan **wajib dibuktikan**
dengan membuka berkasnya di Excel pada komputer rumah sakit saat uji. Bila komputer rumah sakit
memakai Excel berpengaturan bahasa Inggris, yang diubah hanya dua konstanta di `AccLedgerCsv`.

**Pencatatan (`ACC-DEC-155`).** `GET income-statement` dan `GET balance-sheet` mencatat setiap pembacaan dengan pola log neraca saldo yang ada (aksi `FinancialStatement.IncomeStatement` dan `FinancialStatement.BalanceSheet`, muatan tanpa nominal); `GET movements` dan `GET movements/summary` tidak mencatat. Setiap endpoint `export` memanggil `LoggerService.InfoAsync` dengan
kategori `Corporate.Accounting.GeneralLedger`, aksi `GeneralLedger.Export`, dan muatan: jenis laporan,
`LegalEntityId`, `PeriodCode` atau `DateFrom`/`DateTo`, `AccountId`, `CostCenterId`, jumlah baris.
Pelaku dibaca `LoggerService` sendiri dari klaim permintaan. **Tidak ada** nominal, keterangan, atau
isi berkas di muatan. Unduhan yang gagal dicatat `WarningAsync` dengan muatan yang sama.

### 25.8 Status model dan migration

| Tabel | Status | Kolom berubah | Migration |
|---|---|---|---|
| Seluruh tabel yang dibaca (bagian 25.1) | Sudah ada | Tidak ada | **Tidak ada** |

Rencana migration: tidak ada. Langkah mundur: membuang commit — tidak ada data yang tertulis.

### 25.9 Data master awal

Tidak ada data master baru. Syarat agar laporan bermakna — semuanya sudah ada atau sudah menjadi
langkah operasional yang tercatat:

| Syarat | Keadaan |
|---|---|
| Bagan akun bersusun dengan jenis akun benar | Langkah operasional T-6 (bagan akun sah dari ekspor `gl_coa`) |
| Periode akuntansi tahun buku dibuat | Endpoint `periods/generate` sudah ada |
| Jenis jurnal `JT` | Sudah terisi lewat data awal Phase 2 (`erd/data-dictionary.md` bagian 19) |
| Hak `GeneralLedger : Read` pada peran | Langkah operasional T-5 |

### 25.10 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel saldo atau snapshot laporan | Sumber kebenaran kedua yang dapat menyimpang (bagian 25.1) |
| Kolom klasifikasi laporan di `AccChartOfAccount` | Diturunkan dari `AccountType` (PRD ACC-FIN-001). **Dilampaui 25 November 2026:** `ACC-DEC-167` menambah klasifikasi Lancar/Tidak Lancar dan sub-klasifikasi aset lancar sebagai kolom — lihat bagian 26. Pengelompokan laporan menurut jenis akun tetap berlaku |
| Service laporan tersendiri | Menuntut registrasi `Program.cs` dan menyalin `BarisDisahkan` (bagian 25.3) |
| Controller laporan tersendiri (`FinancialStatementController`) | Menjadi modul akses kedua di Akses Role (bagian 25.3); sempat ditulis di draft awal bagian ini lalu dikoreksi |
| Hak `FinancialReport : Read` | `ACC-DEC-150` |
| Pustaka Excel atau PDF | `ACC-DEC-149` |
| Tautan ke layar modul sumber | `ACC-DEC-148` butir 3 |
| Saringan unit biaya pada neraca | `ACC-DEC-147` butir 3 |
| Memasukkan saldo awal ke bentuk `PagedResult` mutasi | Mematahkan konsumen yang ada; diganti endpoint ringkasan |

### 25.11 Pengujian developer

Skenario `F1`..`F18` pada `00-interview-decisions.md` bagian *Finishing — buku besar, laba rugi, dan
neraca*, lewat Swagger dan layar terhadap database dev, tanpa SQL tulis. Automated test bukan
acceptance (`ACC-DEC-081`) dan tidak ditulis (kesepakatan kerja Rizki). Bukti kesetaraan angka: laba
rugi YTD periode terakhir tahun buku dicocokkan dengan neraca saldo periode yang sama (`F6`).

## 26. Amendment 25 November 2026 — Master COA: kode otomatis, jenis warisan, klasifikasi laporan (ACC-FIN-001) — **approved** Rizki (`GATE-DESAIN-1125`)

Dasar: `ACC-DEC-162`..`170` (approved Rizki 25 November 2026), turunan desain `ACC-DEC-172` dan
`173` (disahkan bersama `GATE-DESAIN-1125`), dan urutan `ACC-DEC-171` butir 2. Source acuan:
`rizkiG` `0f67c5c2`, `RizkiV2` `a2ddb52d2` — sama dengan SHA pada decision log pass 25 November,
sehingga fakta source di sana masih berlaku. Arsitektur domain rumah sakit: `NOT_RUN` — kemampuan ini
master data internal Accounting, tidak melintasi bounded context, tidak menyentuh billing maupun
keselamatan klinis.

**Ringkasnya:** satu tabel **Diperbarui** (`AccChartOfAccount`, dua kolom baru yang boleh kosong),
**satu migration** yang diizinkan Rizki 25 November 2026 (`OQ-167-1` tertutup), satu endpoint baru (pratinjau kode), enam
endpoint lama yang bentuknya diperluas tanpa dipatahkan (daftar, rincian, pohon, tambah, ubah, neraca), nol hak akses baru, nol controller baru, nol baris
`Program.cs`. Tidak ada pengisian data otomatis (`ACC-DEC-168`).

**Contoh ujung ke ujung.** Petugas membuka Tambah Akun, memilih induk 1-1000 Kas dan Setara Kas. Layar
langsung menampilkan *Kode otomatis: 1-1005*, jenis Aset terkunci (warisan induk), saldo normal Debit
(usulan dari induk, boleh diganti), dan *Klasifikasi: ikut 1-1000 — Lancar · Kas dan Setara Kas*.
Petugas mengisi nama "Bank Mandiri" lalu menyimpan. Bila pada detik yang sama petugas lain juga
menyimpan akun di bawah 1-1000, salah satunya mendapat 1-1005 dan yang lain 1-1006 — tidak ada yang
ditolak karena kode kembar.

### 26.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Bagan akun — kode, induk, tingkat, jenis | Accounting — `MasterData/ChartOfAccount` | Ditulis (kode otomatis, jenis warisan) | Tidak |
| Klasifikasi laporan akun | Accounting — `MasterData/ChartOfAccount` | **Baru**, dua kolom di tabel yang sama (`ACC-DEC-167` butir 5) | Tidak — tidak ada master COA kedua maupun tabel klasifikasi |
| Grup COA | Accounting — akun induk di `AccChartOfAccount` (`ACC-DEC-165`) | Hanya didefinisikan; penguncian grup milik ACC-FIN-002 | Tidak — tidak ada tabel grup |
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: menentukan akun "bertransaksi" (aturan lama) dan nilai neraca untuk peringatan klasifikasi | Tidak |
| Badan hukum (`MstLegalEntity`) | HR Master Data — Organization | Dibaca lewat penjaga badan hukum yang ada | Tidak |
| Hasil klasifikasi efektif | — | **Tidak disimpan.** Dihitung dari pohon akun setiap permintaan | — |

**Contoh mengapa klasifikasi efektif tidak disimpan:** bila 1-1000 diubah dari Lancar menjadi
Tidak Lancar dan nilai efektif setiap turunannya disimpan, seluruh turunannya harus ikut ditulis
ulang; satu yang terlewat membuat Current Ratio salah tanpa ada yang tahu. Menghitung dari pohon
menjamin satu perubahan di induk langsung berlaku bagi semua turunan (`ACC-DEC-169`).

### 26.2 Class diagram

```mermaid
classDiagram
    class ChartOfAccountController {
        <<Diperbarui>>
        +GetPaged(query)
        +GetById(id)
        +GetTree(legalEntityId)
        +GetNextCode(query)
        +Create(request)
        +Update(id, request)
    }
    class AccChartOfAccountService {
        <<Diperbarui, partial>>
        +GetPagedAsync()
        +GetNextCodeAsync()
        +CreateAsync()
        +UpdateAsync()
    }
    class AccChartOfAccountClassification {
        <<Baru, static>>
        +MuatAsync(db, legalEntityId) List
        +Hitung(akun) Dictionary
        +Celah(akun, efektif) ClassificationGapKind?
    }
    class AccChartOfAccount {
        <<Diperbarui>>
        +ReportClassification? AccountReportClassification
        +CurrentAssetCategory? CurrentAssetCategory
    }
    class AccountReportClassification {
        <<Baru, enum>>
        Current = 1
        NonCurrent = 2
    }
    class CurrentAssetCategory {
        <<Baru, enum>>
        CashAndCashEquivalents = 1
        ShortTermInvestment = 2
        Receivable = 3
        Inventory = 4
        OtherCurrentAsset = 5
    }
    class ClassificationGapKind {
        <<Baru, enum>>
        MissingReportClassification = 1
        MissingCurrentAssetCategory = 2
    }

    ChartOfAccountController --> AccChartOfAccountService
    AccChartOfAccountService --> AccChartOfAccountClassification
    AccChartOfAccountService ..> AccChartOfAccount : tulis
    AccChartOfAccount --> AccountReportClassification
    AccChartOfAccount --> CurrentAssetCategory
    AccChartOfAccountClassification ..> ClassificationGapKind
```

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Sudah ada>>
        +GetBalanceSheet(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetBalanceSheetAsync()
    }
    class AccChartOfAccountClassification {
        <<Baru, static>>
    }
    class BalanceSheetResponse {
        <<Diperbarui>>
        +UnclassifiedAccountCount int
        +ClassificationGaps List
    }
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService --> AccChartOfAccountClassification : peringatan neraca
    AccGeneralLedgerService ..> BalanceSheetResponse
```

Diagram kedua sengaja dipisah: ia satu-satunya titik amendment ini yang menyentuh FIN-1 (neraca),
dan dapat dikirim sebagai kartu tersendiri (`ACC-DEC-171`: perubahan FIN-1 hanya lewat dependency
yang disetujui — di sini `ACC-DEC-168`).

### 26.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccChartOfAccount` | Diperbarui | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` | + `ReportClassification` (`AccountReportClassification?`), + `CurrentAssetCategory` (`CurrentAssetCategory?`) | — | — |
| `AccountReportClassification` | Baru, enum | `MasterData/ChartOfAccount/Enums/AccountReportClassification.cs` | `Current = 1` (Lancar), `NonCurrent = 2` (Tidak Lancar). Tanpa nilai bawaan; kosong = ikut leluhur | — | — |
| `CurrentAssetCategory` | Baru, enum | `MasterData/ChartOfAccount/Enums/CurrentAssetCategory.cs` | `CashAndCashEquivalents = 1` (Kas dan Setara Kas), `ShortTermInvestment = 2` (Investasi Jangka Pendek), `Receivable = 3` (Piutang), `Inventory = 4` (Persediaan), `OtherCurrentAsset = 5` (Aset Lancar Lainnya). Tanpa nilai bawaan | — | — |
| `ClassificationGapKind` | Baru, enum | `MasterData/ChartOfAccount/Enums/ClassificationGapKind.cs` | `MissingReportClassification = 1`, `MissingCurrentAssetCategory = 2` | — | — |
| `AccChartOfAccountConfiguration` | Diperbarui | `Repositories/Configurations/Corporate/AccountingManagement/MasterData/AccChartOfAccountConfiguration.cs` | Dua properti baru `HasConversion<int>()`, `IsRequired(false)`, **tanpa** `HasDefaultValue`, tanpa index. Relasi dan `DeleteBehavior` lama tidak berubah | — | — |
| `AccChartOfAccountService` | Diperbarui — dijadikan `partial` | `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` (yang ada) + `AccChartOfAccountService.Code.cs` + `AccChartOfAccountService.Classification.cs` (baru) | Berkas lama: `CreateAsync` memakai kode otomatis dan jenis warisan; `UpdateAsync` menolak induk berjenis lain dan menjaga konsistensi klasifikasi turunan; respons daftar, rincian, dan pohon membawa klasifikasi. `.Code.cs`: `GetNextCodeAsync`, penyusun kode, kunci. `.Classification.cs`: validasi dan penerapan kelompok klasifikasi, dipakai `CreateAsync` dan `UpdateAsync`. Tetap **satu** registrasi `AddScoped<AccChartOfAccountService>()` yang ada | `ChartOfAccountController` | `CreateAsync` selalu, dan `UpdateAsync` bila kelompok klasifikasi dikirim atau induk berganti, membuka transaksi bila Npgsql (kunci penomoran / konsistensi klasifikasi) |
| `AccChartOfAccountClassification` | Baru, `static` | `MasterData/ChartOfAccount/Services/AccChartOfAccountClassification.cs` | Satu-satunya penghitung klasifikasi efektif: memuat ringkasan akun sebadan hukum, menelusuri leluhur, mengembalikan klasifikasi, sub-klasifikasi, akun sumbernya, dan jenis celahnya. Murni kecuali `MuatAsync` | `AccChartOfAccountService`, `AccGeneralLedgerService` (neraca sekarang; rasio 008-04 kelak) | Tidak — `AsNoTracking` |
| `ChartOfAccountController` | Diperbarui | `MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | + `GET next-code` (`[AccessPermission("ChartOfAccount", "Create")]`). `Update` menulis satu log tambahan `ChartOfAccount.Classification` bila nilai klasifikasi berubah. Atribut `[AccessController]` kelas tidak berubah, sehingga Akses Role tidak mendapat modul baru | — | — |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.FinancialStatement.cs` | `GetBalanceSheetAsync` mengisi `UnclassifiedAccountCount` dan `ClassificationGaps` dari akun yang sudah dimuatnya (bagian 26.9). Angka neraca tidak berubah | `GeneralLedgerController` | Tidak |
| `ChartOfAccountPagedQuery` | Diperbarui | `MasterData/ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | + `UnclassifiedOnly` (`bool?`) | — | — |
| `ChartOfAccountListResponse`, `ChartOfAccountDetailResponse`, `ChartOfAccountTreeResponse` | Diperbarui | sama | + field klasifikasi milik sendiri dan efektif (kontrak `ACC-API-0.18`) | — | — |
| `CreateChartOfAccountRequest` | Diperbarui | sama | `AccountCode` jadi opsional (kosong = otomatis); `AccountType` jadi `AccountType?` (wajib hanya tanpa induk); + `Classification` (`ChartOfAccountClassificationRequest?`; kosong = seluruhnya ikut leluhur) | — | — |
| `UpdateChartOfAccountRequest` | Diperbarui | sama | + `Classification` (`ChartOfAccountClassificationRequest?`): **tidak dikirim = klasifikasi tidak berubah**; dikirim = ganti penuh, nilai `null` di dalamnya = ikut leluhur | — | — |
| `ChartOfAccountClassificationRequest` | Baru | sama | `ReportClassification` (`AccountReportClassification?`), `CurrentAssetCategory` (`CurrentAssetCategory?`) | — | — |
| `ChartOfAccountNextCodeQuery`, `ChartOfAccountNextCodeResponse` | Baru | sama | Pratinjau kode, tingkat, jenis warisan, usulan saldo normal, klasifikasi warisan | — | — |
| `BalanceSheetResponse` | Diperbarui | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | + `UnclassifiedAccountCount` (`int`), + `ClassificationGaps` (`List<FinancialStatementClassificationGapResponse>`) | — | — |
| `FinancialStatementClassificationGapResponse` | Baru | sama | `AccountId`, `AccountCode`, `AccountName`, `AccountType`, `GapKind` | — | — |

**Mengapa `partial` dan `static`, bukan service baru.** Service baru menuntut registrasi di
`Program.cs`, sedangkan kesepakatan kerja Accounting adalah tidak menambah kode ke berkas itu dan
memakai service yang sudah terdaftar. Penghitung klasifikasi dibuat `static` menerima
`ApplicationDbContext` — pola `AccChartOfAccountService.HitungSaldoAsync` yang sudah dipakai buku
besar — supaya neraca dan rasio memakai **satu** aturan pewarisan yang sama dengan layar Bagan Akun.

### 26.4 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/
├── Controllers/
│   └── ChartOfAccountController.cs                       Diperbarui
├── DTOs/
│   └── ChartOfAccountDtos.cs                             Diperbarui
├── Enums/
│   ├── AccountType.cs                                    Sudah ada
│   ├── NormalBalance.cs                                  Sudah ada
│   ├── AccountReportClassification.cs                    Baru
│   ├── CurrentAssetCategory.cs                           Baru
│   └── ClassificationGapKind.cs                          Baru
├── Models/
│   └── AccChartOfAccount.cs                              Diperbarui (+2 properti)
└── Services/
    ├── AccChartOfAccountService.cs                       Diperbarui (kata kunci partial)
    ├── AccChartOfAccountService.Code.cs                  Baru
    ├── AccChartOfAccountService.Classification.cs        Baru
    └── AccChartOfAccountClassification.cs                Baru (static)

Areas/Corporate/AccountingManagement/GeneralLedger/
├── DTOs/FinancialStatementDtos.cs                        Diperbarui
└── Services/AccGeneralLedgerService.FinancialStatement.cs Diperbarui

Repositories/Configurations/Corporate/AccountingManagement/MasterData/
└── AccChartOfAccountConfiguration.cs                     Diperbarui

Migrations/
└── {timestamp}_AddChartOfAccountReportClassification.cs  Baru — dibuat Rizki sendiri
```

Berkas lama memuat komentar `///` dan `//`; komentar itu **tidak** disunting, dan baris baru ditulis
tanpa komentar (kesepakatan kerja Rizki). Tidak ada penyimpangan pola folder.

### 26.5 Jenis akun anak diwarisi (`ACC-DEC-166`)

| Situasi | `AccountType` di request | Hasil |
|---|---|---|
| Tambah, tanpa induk | Wajib, 1–5 | Dipakai. Kosong → `400` "Jenis akun wajib dipilih untuk akun tingkat 1."; di luar 1–5 → `400` "Jenis akun tidak dikenal." |
| Tambah, dengan induk | Kosong | Diisi jenis induk |
| Tambah, dengan induk | Sama dengan induk | Dipakai (permintaan lama tetap diterima) |
| Tambah, dengan induk | Berbeda | `409` "Jenis akun harus sama dengan akun induk 1-1000 (Aset)." |
| Ubah, induk berganti | — (jenis memang tidak dapat diubah) | Induk baru berjenis lain → `409` dengan pesan yang sama |

`NormalBalance` **tidak** diwarisi, karena akun kontra seperti 1-4002 Akumulasi Penyusutan berjenis
Aset tetapi bersaldo normal Kredit. Pratinjau kode mengirim saldo normal induk sebagai usulan; field
request tetap wajib.

Aturan cadangan laporan `ACC-DEC-146` butir 5 tidak dihapus dari `SusunBagian`: ia pengaman untuk data
impor lama yang kelak mungkin melanggar aturan ini sebelum dibetulkan.

### 26.6 Kode otomatis (`ACC-DEC-163`, `164`, `170`, `172`)

**Penentuan bentuk.** `t` = nilai jenis akun (1–5). Aturan dipilih dari **kode induk**, berurutan; yang
pertama cocok dipakai:

| Urutan | Syarat | Bentuk kode baru | Wilayah pencarian nomor terbesar | Batas | Lingkup kunci |
|---:|---|---|---|---|---|
| 1 | Tanpa induk | `{t}-0000` | Kode `{t}-0000` di badan hukum | Satu; sudah ada → `409` | Jenis |
| 2 | Kode induk `^[1-5]-0000$` | `{t}-N000` | Kode `^{t}-([1-9])000$` di badan hukum | N = 9 | Jenis |
| 3 | Kode induk `^[1-5]-[1-9]000$` | `{t}-{N}NNN` | Kode `^{t}-{N}(\d{3})$` di badan hukum, nilai 001–999 | 999 | Induk |
| 4 | Selain itu — induk tingkat 3 berpola, tingkat 4, atau kode di luar pola | `{kode induk}.NN` | Kode `^{kode induk}\.(\d{2})$` di badan hukum | 99; dan panjang hasil ≤ 20 | Induk |

Nomor baru = nomor terbesar yang cocok + 1 (celah tidak diisi ulang, `ACC-DEC-172` butir 1). Pencarian
mencakup akun aktif maupun nonaktif yang belum dihapus — kode akun nonaktif tetap miliknya.

**Contoh dari DB dev (25 November 2026):**

| Induk | Kode yang sudah ada | Kode baru |
|---|---|---|
| 1-1000 Kas dan Setara Kas | 1-1002, 1-1003, 1-1004 (1002 di luar pola, diabaikan) | `1-1005` |
| 1-0000 ASET | 1-1000, 1-2000, 1-3000, 1-4000 | `1-5000` |
| 3-0000 EKUITAS | 3-1000, 3-3000 | `3-4000` |
| 1-3001 Persediaan Obat | — | `1-3001.01` |
| Tanpa induk, jenis Aset | 1-0000 | `409` "Akun tingkat 1 untuk jenis Aset sudah ada (1-0000). Tambahkan akun di bawahnya." |

Induk berkode di luar pola, misalnya 1002 Kas Besar, memberi bentuk `1002.01`. Di DB dev 1002 sudah
dipakai jurnal `Posted`, sehingga menambah anak di bawahnya tetap ditolak aturan lama ("… sudah
memiliki transaksi …"); bentuk ini diuji dengan akun uji berkode manual (`F27`).

**Penuh.** Bila batas tercapai: `409` "Nomor akun di bawah 1-1000 sudah penuh (1-1999). Gunakan induk
lain." Untuk aturan 4 yang melewati 20 karakter: `409` "Kode induk UJI-PANJANG-12345678 terlalu
panjang untuk diberi turunan otomatis."

**Urutan `CreateAsync` sesudah amendment.** Langkah bertanda **baru** adalah tambahan; urutan pemeriksaan
lama dipertahankan.

1. Penjaga badan hukum (lama).
2. Isian dasar: nama wajib; **kode boleh kosong** — bila diisi, ≤ 20 karakter (lama, dilonggarkan).
3. Badan hukum ada (lama).
4. Induk: ada, badan hukum sama, bukan lingkaran (lama); induk sudah bertransaksi → `409` (lama).
5. **Baru:** jenis — diwarisi atau diperiksa (bagian 26.5).
6. Tingkat = tingkat induk + 1 (lama).
7. **Baru:** klasifikasi isian divalidasi (bagian 26.8) terhadap jenis dan klasifikasi leluhur.
8. **Baru:** bila Npgsql, buka transaksi dan ambil
   `pg_advisory_xact_lock(hashtext('ACC_COA_KODE_{LegalEntityId:N}_{lingkup}'))`, lingkup =
   `JENIS_{t}` atau `INDUK_{ParentAccountId:N}` menurut tabel di atas — pola kunci yang sama dengan
   `AccJournalService` dan `AccYearEndClosingService`.
9. **Baru:** kode kosong → susun kode (tabel di atas) **di dalam** kunci. Kode diisi (jalur impor,
   `ACC-DEC-170` butir 2, `172` butir 4) → dipakai apa adanya, hanya diperiksa unik.
10. Kode kembar → `409` (lama).
11. Simpan; induk yang masih `IsPostable` dijadikan induk (lama); commit.
12. `DbUpdateException` pelanggaran indeks unik `(LegalEntityId, AccountCode)` → `409` "Kode 1-1005
    baru saja dipakai penyimpanan lain. Simpan ulang untuk mendapat kode berikutnya." — pengaman
    terakhir `ACC-DEC-164` butir 3, misalnya bila kode impor manual kebetulan sama dengan kode yang
    sedang disusun di bawah kunci lain.

Pesan sukses berubah menjadi "Akun berhasil ditambahkan dengan kode 1-1005." supaya layar dapat
memberi tahu kode final, yang bisa berbeda dari pratinjau.

**Pratinjau `GET next-code`.** Menjalankan langkah 1, 3, 4, 5, 6, dan penyusunan kode **tanpa** kunci
dan tanpa menulis. Hasilnya usulan, bukan janji: dua petugas yang membuka form bersamaan dapat
melihat kode yang sama; kode final tetap ditentukan saat simpan (`ACC-DEC-164` butir 1). Kegagalan
yang sama dengan `CreateAsync` — induk bertransaksi, tingkat 5, nomor penuh — dikembalikan dengan
kode status dan pesan yang sama, sehingga petugas tahu sebelum mengetik nama akun.

**`UpdateAsync`.** Kode tidak disusun ulang, termasuk saat induk berganti (`ACC-DEC-172` butir 5).
Aturan lama "kode terkunci sesudah dipakai jurnal `Posted`" tetap.

### 26.7 Grup COA (`ACC-DEC-165`)

Tidak ada kode baru untuk grup pada amendment ini. Definisinya mengikat ACC-FIN-002 kelak: grup =
akun yang punya anak; mengunci grup berarti mengunci seluruh turunannya menurut `ParentAccountId`.
Penelusuran turunan memakai `AmbilTurunanAsync` yang sudah ada.

### 26.8 Klasifikasi laporan (`ACC-DEC-167`..`169`, `173`)

**Nilai efektif.** Untuk akun Aset atau Liabilitas:

| Besaran | Aturan |
|---|---|
| Klasifikasi efektif | Nilai milik akun itu; kosong → leluhur terdekat yang mengisinya; tidak ada → kosong. Penelusuran berhenti di batas jenis (data lama yang melanggar `ACC-DEC-166`) |
| Sub-klasifikasi efektif | Hanya bila klasifikasi efektif Lancar **dan** jenis Aset: nilai milik sendiri; kosong → leluhur terdekat yang mengisinya. Selain itu kosong |
| Akun sumber | Akun yang nilainya dipakai — dirinya sendiri atau leluhur itu — dikirim di respons supaya layar dapat menulis "ikut 1-1000" |
| Ekuitas, Pendapatan, Beban | Klasifikasi tidak berlaku; seluruh field efektif `null` |

**Contoh.** 1-0000 ASET kosong; 1-1000 Lancar + Kas dan Setara Kas; 1-4000 Tidak Lancar.
1-1004 Bank Operasional (kosong) → Lancar · Kas dan Setara Kas, sumber 1-1000. 1-4002 Akumulasi
Penyusutan (kosong) → Tidak Lancar, sub-klasifikasi tidak berlaku. 1-2001 Piutang Pasien Umum (kosong,
1-2000 juga kosong) → **belum lengkap**.

**Validasi isian** — berlaku pada `POST` dan `PUT` yang membawa kelompok `Classification`:

| # | Aturan | Kode |
|---:|---|---|
| 1 | Nilai enum di luar daftar | `400` |
| 2 | Klasifikasi diisi pada akun Ekuitas, Pendapatan, atau Beban | `400` |
| 3 | Sub-klasifikasi diisi pada akun selain Aset | `400` |
| 4 | Sub-klasifikasi diisi, tetapi klasifikasi efektif akun itu sesudah perubahan bukan Lancar | `400` |
| 5 | Sesudah perubahan, ada turunan yang **menyimpan** sub-klasifikasi sendiri tetapi klasifikasi efektifnya bukan lagi Lancar | `409`, menyebut paling banyak lima kode turunan |

Aturan 5 juga diperiksa `UpdateAsync` bila induk berganti, karena pindah induk mengubah warisan
klasifikasi akun itu dan turunannya. Bunyi pesan: `contracts/validation-matrix.md` bagian 7.

**Mengubah klasifikasi lewat `PUT`.** Kelompok `Classification` yang dikirim mengganti penuh kedua
nilai milik akun; `null` di dalamnya berarti kosongkan (ikut leluhur). Kelompok yang tidak dikirim —
misalnya permintaan lama — membiarkan klasifikasi apa adanya, mengikuti alasan yang sama dengan
`IsControlAccount` yang ber-`bool?`. Langkah tambahan di `UpdateAsync`, sesudah pemeriksaan lama: bila
Npgsql, transaksi + kunci `ACC_COA_KLASIFIKASI_{LegalEntityId:N}` supaya dua perubahan bersamaan pada
induk dan anak tidak saling melewati aturan 5 → muat ringkasan pohon sebadan hukum
(`AccChartOfAccountClassification.MuatAsync`) → terapkan induk dan klasifikasi baru pada salinan di
memori → aturan 1–5 → simpan bersama perubahan akun lainnya dalam **satu** `SaveChanges`. Kunci yang
sama diambil `CreateAsync` bila request membawa klasifikasi, dan `UpdateAsync` bila induk berganti
walau kelompok klasifikasi tidak dikirim. Hasil service membawa nilai sebelum dan sesudah, supaya
controller dapat menulis log `ChartOfAccount.Classification` hanya bila nilainya benar-benar berubah.

Hak: `ChartOfAccount : Update` (`ACC-DEC-169`). Akun nonaktif boleh diklasifikasi, karena nilainya
masih tampil di neraca (`ACC-DEC-146` butir 4). Akun yang sudah dipakai jurnal `Posted` boleh
diklasifikasi; perubahan berlaku untuk semua periode (`ACC-DEC-169`).

**Akun belum lengkap** (`ACC-DEC-168`, `173` butir 5) — dihitung `AccChartOfAccountClassification.Celah`:
akun `IsPostable`, berjenis Aset atau Liabilitas, dengan klasifikasi efektif kosong
(`MissingReportClassification`), atau Aset Lancar dengan sub-klasifikasi efektif kosong
(`MissingCurrentAssetCategory`). Akun induk tidak dihitung, karena nilainya jumlah turunannya.
Jurnal tetap boleh memakai akun belum lengkap; tidak ada penolakan di `AccJournalService`.

**Saringan Bagan Akun `UnclassifiedOnly = true`.** Mengembalikan akun yang `Celah`-nya tidak kosong,
tanpa melihat saldo. Wajib bersama `LegalEntityId` (`400` bila tidak), karena pewarisan dihitung
per badan hukum. Saringan lain tetap berlaku; penyaringan dan penomoran halaman untuk kasus ini
dilakukan di memori sesudah pohon dihitung — wajar untuk ratusan akun per badan hukum (500 akun pada
ekspor `gl_coa`). Tanpa saringan ini, daftar tetap berhalaman di database seperti sekarang; field
efektif pada halaman itu dihitung dari satu pemuatan ringkasan pohon badan hukum yang tampil.

### 26.9 Peringatan klasifikasi di neraca

`GetBalanceSheetAsync` sudah memuat seluruh akun badan hukum (`MuatAkunLaporanAsync`). Pemuatan itu
diperluas dengan tiga kolom (`IsPostable`, `ReportClassification`, `CurrentAssetCategory`), lalu
`AccChartOfAccountClassification.Hitung` dipanggil sekali.

| Field | Isi |
|---|---|
| `ClassificationGaps` | Akun yang `Celah`-nya tidak kosong **dan** nilainya tidak nol pada kolom berjalan atau pembanding, urut kode |
| `UnclassifiedAccountCount` | Jumlah butir `ClassificationGaps` |

Angka, susunan baris, `IsBalanced`, dan CSV neraca **tidak berubah** (`ACC-DEC-173` butir 6). Log
`FinancialStatement.BalanceSheet` mendapat satu muatan tambahan `UnclassifiedAccountCount` — jumlah,
bukan nominal.

**Contoh.** Neraca 2026-09 DB dev sebelum satu pun klasifikasi diisi: 1002, 1-1003, 1-1004, dan akun
Aset/Liabilitas lain yang bersaldo muncul di `ClassificationGaps` dengan `MissingReportClassification`.
Sesudah 1-1000 diisi Lancar + Kas dan Setara Kas, ketiganya hilang dari daftar.

### 26.10 Pencatatan audit (`ACC-DEC-169`)

| Aksi logger | Kapan | Muatan | Dilarang masuk |
|---|---|---|---|
| `ChartOfAccount.Create` (lama) | Tambah akun | Request apa adanya (kode kosong bila otomatis); pesan hasil memuat kode final | Saldo (pola `TanpaNominal` lama) |
| `ChartOfAccount.Update` (lama) | Ubah akun | `{ id, request }` (lama) | sama |
| `ChartOfAccount.Classification` (**baru**) | `PUT` yang mengubah nilai klasifikasi milik akun; juga `POST` yang membawa klasifikasi | `AccountId`, `AccountCode`, `Before { ReportClassification, CurrentAssetCategory }`, `After { … }`, `StatusCode` | — (tidak ada nominal di alur ini) |

Pelaku dan waktu dibaca `LoggerService` dari klaim permintaan; kolom `UpdateBy`/`UpdateDateTime`
tabel ikut terisi. Pindah induk yang mengubah klasifikasi **efektif** turunan tidak dicatat sebagai
perubahan klasifikasi, karena nilai milik akun tidak berubah; jejaknya ada di log `ChartOfAccount.Update`.

### 26.11 Status model dan migration

| Tabel | Status | Kolom berubah | Index / unique | Perilaku hapus | Migration |
|---|---|---|---|---|---|
| `AccChartOfAccount` | **Diperbarui** | + `ReportClassification` `integer NULL`; + `CurrentAssetCategory` `integer NULL`. Kolom lama tidak berubah | Tidak ada index baru; unique `(LegalEntityId, AccountCode)` tetap | Tidak berubah (`Restrict`) | `AddChartOfAccountReportClassification` |

Rincian kolom: `erd/data-dictionary.md` bagian 21.

### 26.12 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddChartOfAccountReportClassification` |
| Isi `Up` | Dua `AddColumn<int>` nullable pada `public."AccChartOfAccount"`; tanpa `defaultValue`, tanpa index |
| Isi `Down` | Dua `DropColumn` |
| Urutan | Sesudah migration terakhir yang sudah diterapkan; tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Menambah kolom nullable tanpa default di PostgreSQL hanya mengubah katalog, tanpa menulis ulang baris; aplikasi lama yang tidak mengenal kolom tetap berjalan |
| Pengisian data lama | **Tidak ada** — sengaja (`ACC-DEC-168`). Seluruh akun lama mulai dengan klasifikasi kosong |
| Langkah mundur | `Down` membuang kedua kolom; nilai klasifikasi yang sempat diisi hilang, angka laporan tidak terpengaruh. Kode aplikasi dikembalikan bersama |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add` dan menerapkannya, sesudah izin `OQ-167-1`. Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November 2026, tabel HR ikut `AddAssetMovement`). Migration yang terbentuk harus hanya berisi dua kolom ini |

Kode otomatis dan jenis warisan **tidak** membutuhkan migration, sehingga dapat dibangun dan diuji
lebih dulu; kartu klasifikasi menunggu migration.

### 26.13 Data master awal

Tidak ada seed baru, dan klasifikasi **tidak** diisi otomatis saat rilis (`ACC-DEC-168`). Langkah
operasional sesudah rilis, dikerjakan pemilik proses akuntansi lewat form Perbarui Akun. Usulan untuk
DB dev, yang tetap ditetapkan pemilik proses akuntansi:

| Akun (DB dev) | Klasifikasi | Sub-klasifikasi |
|---|---|---|
| 1-1000 Kas dan Setara Kas | Lancar | Kas dan Setara Kas |
| 1-2000 Piutang Usaha | Lancar | Piutang |
| 1-3000 Persediaan | Lancar | Persediaan |
| 1-4000 Aset Tetap | Tidak Lancar | — |
| 2-1000 Utang Usaha | Lancar | — |

Isian di tingkat 2 cukup untuk seluruh turunannya. Bagan akun resmi rumah sakit (impor `gl_coa`)
diklasifikasi dengan cara yang sama sesudah impor.

### 26.14 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Kolom induk kedua ("ParentCoa menyimpan COA ID") | `ParentAccountId` sudah ada (`ACC-DEC-162` butir 1) |
| Tabel grup COA | Grup = akun induk (`ACC-DEC-165`) |
| Tabel klasifikasi atau master COA kedua | `ACC-DEC-167` butir 5 |
| Menyimpan klasifikasi efektif | Bagian 26.1 |
| Mengisi klasifikasi dari nama akun atau awalan kode | `ACC-DEC-168` |
| Menolak jurnal ke akun belum diklasifikasi | `ACC-DEC-168` |
| Menyusun ulang kode akun lama ke pola | `ACC-DEC-170` butir 1 |
| Menyusun ulang kode saat induk berganti | `ACC-DEC-172` butir 5 |
| Tabel nomor urut (seperti `AccNumberSeries`) untuk kode akun | Nomor terbesar dibaca dari kode yang ada di bawah kunci; tabel kedua dapat menyimpang dari kode yang diubah manual |
| Endpoint terpisah `PATCH {id}/classification` dan tombol Ubah Klasifikasi di Rincian Akun | `ACC-DEC-173` butir 4: `AGENTS.md` frontend membatasi aksi rincian master data ke Kembali, Perbarui, Hapus; kelompok `Classification` di `PUT` sudah dapat mengosongkan nilai dan tersimpan atomik bersama perubahan lain. Sempat ditulis di draft awal bagian ini lalu dikoreksi |
| Mewariskan `NormalBalance` | Akun kontra (bagian 26.5) |
| Validasi `NormalBalance = 0` | Tetap catatan impor (keputusan 30 September 2026); di luar `ACC-DEC-162`..`170`. Nilai `AccountType` di luar 1–5 kini ditolak karena kode otomatis membutuhkannya |
| Neraca terkelompok Lancar/Tidak Lancar | `OQ-173-1` |
| Endpoint impor bagan akun | Belum diputuskan; impor `gl_coa` memakai `POST` berkode (`ACC-DEC-172` butir 4) |
| Penguncian grup per periode | ACC-FIN-002, belum dirancang |

### 26.15 Pengujian developer

Skenario `F25`..`F41` di `testing/acceptance-test-matrix.md` bagian 5, lewat Swagger dan layar terhadap
database dev, tanpa SQL tulis (data uji = akun uji yang dibuat lewat layar atau API). Automated test
bukan acceptance (`ACC-DEC-081`) dan tidak ditulis. Uji bersamaan kode otomatis (`F28`) memakai dua
permintaan `POST` serentak dari skrip. Batas kapasitas (999 dan 99) dibuktikan dari source, bukan
dengan membuat ratusan akun di DB dev.

---

## 27. Amendment 26 November 2026 — rasio keuangan (ACC-FIN-008-04) — **approved** Rizki (`GATE-DESAIN-1126`)

Dasar: `ACC-DEC-161` (delapan rasio dan aturannya), `167` butir 4 (komponen Cash dan Quick Ratio),
`169` (klasifikasi terkini), `174`..`183` (approved Rizki 26 November 2026), dan turunan desain
`ACC-DEC-184` (`draft`, disahkan bersama gerbang desain). Source acuan: `rizkiG` `26229ec7` +
`BE-ACC-FIN-001-03` (belum di-commit), `RizkiV2` `64ba2c07e` + `FE-ACC-FIN-001-03` (belum di-commit).
Arsitektur domain rumah sakit: `NOT_RUN` — kemampuan ini laporan internal Accounting yang hanya membaca
data Accounting sendiri, tidak melintasi bounded context, tidak menyentuh billing maupun keselamatan klinis.

**Ringkasnya:** dua endpoint baru di `GeneralLedgerController` yang ada (layar dan CSV), satu berkas
`partial` baru di `AccGeneralLedgerService`, tiga enum baru, DTO baru di berkas DTO laporan yang ada.
**Nol tabel, nol kolom, nol migration, nol hak baru, nol controller baru, nol baris `Program.cs`.**
Rasio **tidak disimpan**; dihitung setiap kali diminta dari jurnal `Posted` dan bagan akun.

**Contoh ujung ke ujung.** Staf akuntansi membuka menu Rasio Keuangan dan memilih September 2026.
Backend menyusun posisi neraca per 30 September 2026 (aset Rp 3.230.000, liabilitas Rp 0, ekuitas
Rp 3.230.000) dan laba rugi Januari–September 2026. Hasilnya: Debt to Asset `0,00%` dan Debt to
Equity `0,00x` (liabilitas nol, penyebutnya aset dan ekuitas); Current, Quick, dan Cash *tidak dapat
dihitung* karena empat akun aset bersaldo (1002, 1-1003, 1-1004, 1-3002) belum berklasifikasi — alasannya
menyebut keempat akun itu; ROA dan ROE *tidak dapat dihitung* karena tahun buku 2025 tidak ada sehingga
saldo awal tahun tidak tersedia; Net Profit Margin dihitung dari laba rugi Januari–September; seluruh
kolom pembanding *tidak dapat dihitung* karena tahun buku 2025 tidak ada. Sesudah seluruh akun aset
bersaldo diklasifikasi, Current/Quick/Cash berubah menjadi `N/A`, karena liabilitas lancar masih nol.

### 27.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: posisi neraca dan laba YTD | Tidak |
| Bagan akun dan klasifikasi laporan | Accounting — `MasterData/ChartOfAccount` | Dibaca lewat `AccChartOfAccountClassification` | Tidak |
| Periode dan tahun buku | Accounting — `AccountingPeriod` | Dibaca: akhir periode, awal tahun, akhir tahun buku lalu dan dua tahun lalu | Tidak |
| Jenis jurnal `JT` | Accounting — `MasterData/JournalType` | Dibaca: pengecualian sisi laba rugi (`ACC-DEC-142`) | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum | Tidak |
| Hasil rasio | — | **Tidak disimpan** | — |

**Mengapa hasil rasio tidak disimpan:** setiap rasio adalah turunan neraca dan laba rugi pada saat
diminta. Menyimpannya berarti hasil lama tetap terbaca sesudah jurnal koreksi disahkan atau sesudah
klasifikasi akun diperbaiki (`ACC-DEC-169`), padahal neraca di sebelahnya sudah berubah.

### 27.2 Class diagram

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetFinancialRatios(query)
        +ExportFinancialRatios(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetFinancialRatiosAsync(query)
        +BuildFinancialRatioCsvAsync(query)
        -HitungPosisiAsync(akun, awalTahun, sampai)
        -HitungLabaYtdAsync(akun, dari, sampai)
        -SusunRasio(posisi, posisiAwal, laba, celah)
    }
    class AccChartOfAccountClassification {
        <<Sudah ada, static>>
        +Hitung(akun) Dictionary
    }
    class FinancialRatioResponse {
        <<Baru>>
        +Ratios List
    }
    class FinancialRatioRowResponse {
        <<Baru>>
        +Code FinancialRatioCode
        +Unit FinancialRatioUnit
        +Current FinancialRatioValueResponse
        +Comparison FinancialRatioValueResponse
    }
    class FinancialRatioValueResponse {
        <<Baru>>
        +Status FinancialRatioStatus
        +Value decimal?
        +Numerator decimal?
        +Denominator decimal?
    }
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService --> AccChartOfAccountClassification : klasifikasi efektif
    AccGeneralLedgerService ..> FinancialRatioResponse
    FinancialRatioResponse --> FinancialRatioRowResponse
    FinancialRatioRowResponse --> FinancialRatioValueResponse
```

### 27.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + `GetFinancialRatios` (`GET financial-ratios`) dan `ExportFinancialRatios` (`GET financial-ratios/export`), keduanya `[AccessAction("Read", "Read General Ledger", ...)]` + `[AccessPermission("GeneralLedger", "Read")]`; log `FinancialStatement.Ratio` dan `GeneralLedger.Export` | — | — |
| `AccGeneralLedgerService` | Diperbarui — berkas `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.FinancialRatio.cs` | `GetFinancialRatiosAsync`: penjaga badan hukum → periode (`SiapkanPeriodeLaporanAsync` yang ada) → posisi akhir periode, akhir tahun buku lalu, akhir dua tahun buku lalu → laba YTD kini dan setahun penuh tahun lalu → klasifikasi efektif sekali → delapan rasio per kolom. Memakai pembantu yang ada: `MuatAkunLaporanAsync`, `BarisDisahkan`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `HitungLabaBelumDipindahAsync`, `NilaiMenurutJenis` | `GeneralLedgerController` | Tidak — baca saja, `AsNoTracking` |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildFinancialRatioCsvAsync`: memanggil `GetFinancialRatiosAsync`, menulis CSV lewat `AccLedgerCsv` yang ada | `GeneralLedgerController` | Tidak |
| `AccChartOfAccountClassification` | Sudah ada | `MasterData/ChartOfAccount/Services/AccChartOfAccountClassification.cs` | Dipakai apa adanya (`Hitung`, `BerlakuUntuk`); tidak diubah | — | — |
| `FinancialRatioCode` | Baru, enum | `GeneralLedger/Enums/FinancialRatioCode.cs` | `CurrentRatio = 1`, `QuickRatio = 2`, `CashRatio = 3`, `NetProfitMargin = 4`, `ReturnOnAssets = 5`, `ReturnOnEquity = 6`, `DebtToAssetRatio = 7`, `DebtToEquityRatio = 8`. Tanpa nilai bawaan; urutan tampil = urutan nilai | — | — |
| `FinancialRatioUnit` | Baru, enum | `GeneralLedger/Enums/FinancialRatioUnit.cs` | `Times = 1` (kali), `Percent = 2` (persen) — `ACC-DEC-179` | — | — |
| `FinancialRatioStatus` | Baru, enum | `GeneralLedger/Enums/FinancialRatioStatus.cs` | `Calculated = 1` (Dihitung), `NotApplicable = 2` (N/A), `Unavailable = 3` (Tidak dapat dihitung), `Invalid = 4` (Tidak sah) — `ACC-DEC-184` butir 2 | — | — |
| `FinancialRatioQuery` | Baru | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | `LegalEntityId` (`Guid`), `PeriodCode` (`string?`) — tanpa unit biaya, tanpa akun nol (`ACC-DEC-184` butir 5) | — | — |
| `FinancialRatioResponse` | Baru | sama | Kepala laporan + `Ratios` (delapan baris, urutan tetap) + `ClassificationGaps` per kolom | — | — |
| `FinancialRatioRowResponse` | Baru | sama | `Code`, `Name`, `Formula`, `Unit`, `Current`, `Comparison` | — | — |
| `FinancialRatioValueResponse` | Baru | sama | `Status`, `Value`, `Numerator`, `Denominator`, `DenominatorOpening`, `DenominatorClosing`, `Reason`, `Note` | — | — |

**Mengapa di `GeneralLedgerController` dan `AccGeneralLedgerService`, bukan controller/service baru.**
Controller baru dengan `[AccessController]` sendiri memunculkan modul akses baru di Akses Role, padahal
`ACC-DEC-183` memakai `GeneralLedger : Read` yang sama. Service baru menuntut baris `Program.cs`. Seluruh
pembantu neraca dan laba rugi yang dibutuhkan sudah `private` di kelas `partial` ini, sehingga berkas
`partial` baru dapat memakainya tanpa membuka akses baru.

**Mengapa `GetBalanceSheetAsync` dan `GetIncomeStatementAsync` tidak dipanggil atau diubah.** Keduanya
menyusun tabel bertingkat lengkap untuk layar, sementara rasio hanya butuh total per kelompok untuk
**tiga** tanggal (akhir periode, akhir tahun lalu, akhir dua tahun lalu). Memanggil neraca tiga kali
berarti tiga kali membangun pohon yang dibuang. Mengubah keduanya menyentuh FIN-1 tanpa kebutuhan
(`ACC-DEC-171`). Kecocokan angka dijamin karena rasio memakai **pembantu yang sama** dan rumus total
yang sama: total satu kelompok neraca = jumlah nilai milik setiap akun berjenis itu, persis seperti
total bagian di `SusunBagian`. Uji `F45` membandingkan langsung dengan layar Neraca.

### 27.4 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                       Diperbarui (+2 action)
├── DTOs/
│   └── FinancialStatementDtos.cs                        Diperbarui (+5 class)
├── Enums/
│   ├── FinancialStatementRowKind.cs                     Sudah ada
│   ├── LedgerSourceKind.cs                              Sudah ada
│   ├── FinancialRatioCode.cs                            Baru
│   ├── FinancialRatioUnit.cs                            Baru
│   └── FinancialRatioStatus.cs                          Baru
└── Services/
    ├── AccGeneralLedgerService.cs                       Sudah ada
    ├── AccGeneralLedgerService.FinancialStatement.cs    Sudah ada (tidak diubah)
    ├── AccGeneralLedgerService.Export.cs                Diperbarui (+BuildFinancialRatioCsvAsync)
    └── AccGeneralLedgerService.FinancialRatio.cs        Baru
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 27.5 Rumus (`ACC-DEC-161`, `167` butir 4, `178`, `184` butir 1)

| Kode | Rasio | Pembilang | Penyebut | Satuan |
|---|---|---|---|---|
| 1 | Current Ratio | Aset Lancar | Liabilitas Lancar | kali |
| 2 | Quick Ratio | Kas dan Setara Kas + Investasi Jangka Pendek + Piutang | Liabilitas Lancar | kali |
| 3 | Cash Ratio | Kas dan Setara Kas | Liabilitas Lancar | kali |
| 4 | Net Profit Margin | Laba Bersih YTD | Total Pendapatan YTD | persen |
| 5 | Return on Assets | Laba Bersih YTD | rata-rata Total Aset awal tahun buku dan akhir periode | persen |
| 6 | Return on Equity | Laba Bersih YTD | rata-rata Total Ekuitas awal tahun buku dan akhir periode | persen |
| 7 | Debt to Asset Ratio | Total Liabilitas | Total Aset | persen |
| 8 | Debt to Equity Ratio | Total Liabilitas | Total Ekuitas | kali |

**Besaran yang dipakai.**

| Besaran | Cara menghitung | Cocok dengan |
|---|---|---|
| Total Aset / Liabilitas | Jumlah `NilaiMenurutJenis` setiap akun berjenis itu dari baris jurnal `Posted` sampai tanggal kolom | Total bagian layar Neraca |
| Total Ekuitas | Jumlah nilai akun Ekuitas + Laba Tahun Berjalan + Laba Tahun Lalu Belum Ditutup (`HitungLabaBelumDipindahAsync`) | Total Ekuitas layar Neraca (`ACC-DEC-178`) |
| Aset Lancar, Kas dan Setara Kas, Investasi Jangka Pendek, Piutang | Jumlah nilai akun Aset yang klasifikasi efektifnya Lancar, dan untuk komponen, sub-klasifikasi efektifnya sesuai | — |
| Liabilitas Lancar | Jumlah nilai akun Liabilitas yang klasifikasi efektifnya Lancar | — |
| Laba Bersih YTD, Total Pendapatan YTD | Baris jurnal `Posted` tanpa `JT` dan pembaliknya (`BarisTanpaTutupTahunAsync`), dari awal tahun buku sampai akhir periode; pendapatan = jumlah nilai akun Pendapatan (sudah bersih dari akun kontra) | Kolom YTD layar Laba Rugi |
| Awal tahun buku | Posisi akhir tahun buku sebelumnya (`ACC-DEC-177`) | Kolom pembanding layar Neraca |

Klasifikasi efektif memakai **klasifikasi terkini** untuk kedua kolom (`ACC-DEC-169`). Hasil dibulatkan
dua desimal dalam satuan tampilnya (`MidpointRounding.AwayFromZero`); pembilang dan penyebut dikirim
tanpa pembulatan. Contoh: liabilitas lancar Rp 400.000, aset lancar Rp 500.000 → Current Ratio `1,25`
kali; laba Rp 25.000 atas pendapatan Rp 200.000 → Net Profit Margin `12,50` persen.

### 27.6 Kolom dan tanggal (`ACC-DEC-176`, `177`)

| Kolom | Posisi neraca per | Laba | Awal tahun untuk ROA/ROE |
|---|---|---|---|
| Kini | Akhir periode terpilih | Awal tahun buku periode itu s.d. akhir periode | Akhir tahun buku lalu |
| Pembanding | Akhir tahun buku lalu | Setahun penuh tahun buku lalu | Akhir dua tahun buku lalu |

"Akhir tahun buku" = tanggal akhir terbesar di antara periode tahun buku itu; "awal tahun buku" = tanggal
mulai terkecil — cara yang sama dengan neraca dan laba rugi.

### 27.7 Status per rasio per kolom (`ACC-DEC-184` butir 2–4)

Diperiksa berurutan; yang pertama berlaku menentukan status.

| Urutan | Kondisi | Status | Alasan (`Reason`) | Berlaku untuk |
|---:|---|---|---|---|
| 1 | Kolom pembanding dan tahun buku lalu tidak ada | Tidak dapat dihitung | "Tahun buku {t} belum ada di sistem." | Delapan rasio kolom pembanding |
| 2 | Tahun buku sebelum tahun kolom itu tidak ada (saldo awal) | Tidak dapat dihitung | "Saldo awal tahun buku {t} tidak tersedia: tahun buku {t-1} belum ada di sistem." | ROA, ROE |
| 3 | Ada akun Aset/Liabilitas bernilai ≠ 0 di kolom itu dengan klasifikasi efektif kosong | Tidak dapat dihitung | "Klasifikasi laporan belum lengkap pada {n} akun bersaldo: {kode nama, maks. lima}." | Current, Quick, Cash |
| 4 | Ada akun Aset Lancar bernilai ≠ 0 dengan sub-klasifikasi efektif kosong | Tidak dapat dihitung | "Sub-klasifikasi aset lancar belum diisi pada {n} akun bersaldo: …" | Quick, Cash |
| 5 | Posisi neraca kolom itu — atau posisi awal tahunnya untuk ROA/ROE — tidak seimbang | Tidak sah | "Neraca per {tanggal} tidak seimbang, selisih Rp {x}. Rasio ini tidak dapat dipakai." | Tujuh rasio selain Net Profit Margin |
| 6 | Penyebut = 0 | N/A | "Penyebut bernilai nol." | Semua |
| — | Selain itu | Dihitung | — | Semua |

**Catatan (`Note`)** — tidak mengubah status: penyebut ROE atau Debt to Equity negatif → "Ekuitas
negatif; tafsirkan dengan hati-hati." (`ACC-DEC-161` butir 6). Pembilang negatif (rugi) tetap dihitung
dan hasilnya negatif.

Pembilang dan penyebut tetap dikirim pada status Tidak sah dan N/A supaya pengguna melihat penyebabnya;
pada status Tidak dapat dihitung keduanya `null` bila besaran itu memang tidak dapat disusun (misalnya
Aset Lancar ketika ada akun tanpa klasifikasi).

### 27.8 Pencatatan audit

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.Ratio` (**baru**) | `GET financial-ratios` | "Rasio keuangan {periode} berhasil diambil. Kolom kini: dihitung {a}, N/A {b}, tidak dapat dihitung {c}, tidak sah {d}." | Seluruh nominal, hasil rasio, nama akun |
| `GeneralLedger.Export` (lama) | `GET financial-ratios/export` | Pesan unduhan yang ada + jenis laporan `RasioKeuangan` | Seluruh nominal dan isi berkas |

Jumlah per status ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan (temuan
`BE-ACC-FIN-001-02`). Gagal → `WarningAsync` dengan pesan galat.

### 27.9 CSV (`ACC-DEC-182`)

Format sama dengan CSV laporan lain lewat `AccLedgerCsv`: BOM UTF-8, pemisah `;`, koma desimal, sel
berawalan `=`, `+`, `-`, `@` dinetralkan. Nama berkas `rasio-keuangan_{periode}.csv`.

| Bagian | Isi |
|---|---|
| Kepala | Laporan "Rasio Keuangan"; Badan Hukum; Periode; Per Tanggal; Pembanding (tanggal atau alasan tidak tersedia); Diunduh |
| Kolom | Rasio; Rumus; Pembilang Kini; Penyebut Kini; Hasil Kini; Status Kini; Keterangan Kini; Pembilang Pembanding; Penyebut Pembanding; Hasil Pembanding; Status Pembanding; Keterangan Pembanding |
| Baris | Delapan, urutan tetap. Hasil ditulis `1,25x` atau `12,50%`; status selain Dihitung ditulis "N/A", "Tidak dapat dihitung", atau "Tidak sah" di kolom Hasil |
| Catatan | Satu baris "Catatan" per akun penyebab klasifikasi belum lengkap, bila ada |

### 27.10 Status model dan migration

**Tidak ada tabel atau kolom yang berubah. Tidak ada migration.** Klasifikasi yang dibutuhkan sudah
tersedia sejak `AddChartOfAccountReportClassification` (`BE-ACC-FIN-001-02`).

### 27.11 Data master awal

Tidak ada. Rasio likuiditas baru dapat dihitung sesudah pemilik proses akuntansi melengkapi klasifikasi
akun bersaldo (bagian 26.13); sebelum itu layar menyebut akun penyebabnya.

### 27.12 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel atau cache hasil rasio | Bagian 27.1 |
| Ambang sehat/tidak sehat, warna merah-hijau per rasio | `ACC-DEC-161` butir 9 |
| Rasio disetahunkan | `ACC-DEC-161` butir 3 |
| Saringan unit biaya | `ACC-DEC-184` butir 5 |
| Rasio di luar delapan (perputaran piutang, perputaran persediaan, dll.) | Di luar tahap pertama `ACC-DEC-161` butir 1 |
| Menebak klasifikasi akun yang kosong | `ACC-DEC-168` |
| Memanggil atau mengubah `GetBalanceSheetAsync`/`GetIncomeStatementAsync` | Bagian 27.3 |
| Controller atau service baru | Bagian 27.3 |
| Tautan pembilang/penyebut ke Neraca atau Laba Rugi | `ACC-DEC-181` |

### 27.13 Pengujian developer

Skenario `F42`..`F52` di `testing/acceptance-test-matrix.md` bagian 6, lewat API dan layar terhadap DB
dev, tanpa SQL tulis. Karena DB dev saat ini tidak punya liabilitas maupun tahun buku 2025, jalur
`Dihitung` untuk Current/Quick/Cash/ROA/ROE dibuktikan dengan data uji yang dibuat lewat aplikasi atas
izin Rizki (jurnal liabilitas lancar, klasifikasi sementara, pembangkitan tahun buku) atau, bila tidak
diizinkan, dari source beserta simulasi respons di layar. Neraca tidak seimbang hanya dapat disimulasikan
(`ACC-DEC-154`).

---

## 28. Amendment 26 November 2026 — fondasi anggaran Accounting (ACC-FIN-013) — **approved** Rizki (`GATE-DESAIN-1201`)

Dasar: `ACC-DEC-159` (arah), `185`..`198` (approved Rizki 26 November 2026), turunan `197` dan `199`
(disahkan `GATE-DESAIN-1201`, 1 Desember 2026). Source acuan: `rizkiG` `26229ec7` + pekerjaan 26 November belum
di-commit; `RizkiV2` `64ba2c07e` + pekerjaan 26 November belum di-commit. Arsitektur domain rumah sakit:
`NOT_RUN` — anggaran finansial adalah data internal Accounting; ia hanya **membaca** bagan akun, periode,
dan unit biaya (milik HR Master Data), tidak menyentuh billing maupun keselamatan klinis, dan tidak
menulis ke modul lain. `PrcBudget` milik Procurement tidak dibaca maupun ditulis.

**Ringkasnya:** satu aggregate baru `AccBudget` (satu baris = satu **versi** anggaran) dengan dua tabel
anak (`AccBudgetLine`, `AccBudgetApproval`) → **tiga tabel baru, satu migration** (dibuat Rizki sendiri,
izin terpisah). Satu controller baru `BudgetController` (modul akses baru `ACCOUNTING_BUDGET`), satu
service baru `AccBudgetService` (tepat satu baris `Program.cs`, `ACC-DEC-198`), dua enum baru. Tidak ada
tabel atau kolom lama yang berubah.

**Contoh ujung ke ujung.** Staf anggaran membuat "Anggaran 2027" untuk PT Metropolitan Medical Centre
(versi 1, Draft), mengunduh templat CSV berisi akun Pendapatan dan Beban, mengisinya di Excel (4-1001
Pendapatan Rawat Jalan Rp 1.200.000.000 setahun tanpa unit; 5-1001 Beban Gaji per unit Rawat Inap dan
IGD), lalu mengunggahnya. Ia mengajukan. Kepala Keuangan — pengguna lain yang memegang `Budget : Approve` —
menyetujui; versi 1 menjadi **Disetujui** dan target pendapatan 2027 berlaku. Juli 2027 periode
Januari–Juni sudah ditutup; staf membuat **Revisi** (versi 2, salinan versi 1), menaikkan target
Juli–Desember, mengajukan, dan disetujui: versi 2 berlaku, versi 1 menjadi **Digantikan**. Bila staf
mencoba mengubah angka Maret di versi 2, penyimpanan ditolak karena periode Maret 2027 sudah tidak Terbuka.

### 28.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Anggaran finansial dan target pendapatan | **Accounting** (`ACC-DEC-159`) | **Baru**: `AccBudget`, `AccBudgetLine`, `AccBudgetApproval` | — |
| Anggaran pengadaan (`PrcBudget`, `PrcBudgetCommitment`) | Procurement | **Tidak dipakai** (`OQ-159-1`) | Tidak — dimensinya berbeda; pemetaan menunggu ratifikasi |
| Bagan akun | Accounting — `MasterData/ChartOfAccount` | Dibaca: akun Pendapatan/Beban penerima transaksi aktif | Tidak |
| Periode dan tahun buku | Accounting — `AccountingPeriod` | Dibaca: tahun buku dibangkitkan, status per bulan untuk bulan terkunci | Tidak |
| Unit biaya (`MstCostCenter`) | HR Master Data | Dibaca: milik badan hukum, aktif | Tidak |
| Badan hukum (`MstLegalEntity`) | HR Master Data | Dibaca lewat penjaga badan hukum | Tidak |
| Realisasi (baris jurnal `Posted`) | Accounting — `JournalManagement` | **Tidak** dipakai di slice ini; dibandingkan di 008-05 | Tidak |

### 28.2 Class diagram

```mermaid
classDiagram
    class BudgetController {
        <<Baru>>
        +GetPaged(query)
        +GetById(id)
        +Create(request)
        +Revise(id)
        +UpdateHeader(id, request)
        +ReplaceLines(id, request)
        +ImportLines(id, file)
        +ExportLines(id)
        +Submit(id)
        +Withdraw(id)
        +Approve(id)
        +Reject(id, request)
        +Delete(id)
    }
    class AccBudgetService {
        <<Baru>>
        +GetPagedAsync()
        +GetByIdAsync()
        +CreateAsync()
        +ReviseAsync()
        +ReplaceLinesAsync()
        +ImportLinesAsync()
        +BuildLinesCsvAsync()
        +SubmitAsync()
        +WithdrawAsync()
        +ApproveAsync()
        +RejectAsync()
        +DeleteAsync()
    }
    class AccBudget {
        <<Baru>>
        +LegalEntityId Guid
        +FiscalYear int
        +VersionNo int
        +BudgetStatus BudgetStatus
        +SourceBudgetId Guid?
    }
    class AccBudgetLine {
        <<Baru>>
        +BudgetId Guid
        +AccountId Guid
        +CostCenterId Guid?
        +Amount01..Amount12 decimal
    }
    class AccBudgetApproval {
        <<Baru>>
        +BudgetId Guid
        +ApprovalAction BudgetApprovalAction
        +ActionBy Guid
        +Reason string?
    }
    class AccChartOfAccount {
        <<Sudah ada>>
    }
    class AccAccountingPeriod {
        <<Sudah ada>>
    }
    class MstCostCenter {
        <<Sudah ada, HR>>
    }
    BudgetController --> AccBudgetService
    AccBudgetService ..> AccBudget : tulis
    AccBudget "1" --> "*" AccBudgetLine
    AccBudget "1" --> "*" AccBudgetApproval
    AccBudget --> AccBudget : SourceBudgetId (revisi)
    AccBudgetLine --> AccChartOfAccount
    AccBudgetLine --> MstCostCenter
    AccBudgetService ..> AccAccountingPeriod : baca status bulan
```

### 28.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccBudget` | Baru | `Budget/Models/AccBudget.cs` | Satu versi anggaran: badan hukum, tahun buku, nomor versi, status, versi asal revisi, jejak ajukan/setuju/tolak/digantikan | — | — |
| `AccBudgetLine` | Baru | `Budget/Models/AccBudgetLine.cs` | Satu akun × unit biaya dengan dua belas nilai bulan | — | — |
| `AccBudgetApproval` | Baru | `Budget/Models/AccBudgetApproval.cs` | Riwayat aksi (ajukan, tarik, setujui, tolak) — pola `AccJournalApproval` | — | — |
| `BudgetStatus` | Baru, enum | `Budget/Enums/BudgetStatus.cs` | `Draft = 1`, `Submitted = 2` (Diajukan), `Approved = 3` (Disetujui), `Rejected = 4` (Ditolak), `Superseded = 5` (Digantikan). Bawaan `Draft` | — | — |
| `BudgetApprovalAction` | Baru, enum | `Budget/Enums/BudgetApprovalAction.cs` | `Submitted = 1`, `Withdrawn = 2`, `Approved = 3`, `Rejected = 4` | — | — |
| `AccBudgetConfiguration`, `AccBudgetLineConfiguration`, `AccBudgetApprovalConfiguration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/Budget/` | Index, unique, presisi, `DeleteBehavior` (bagian 28.10). Terbaca otomatis oleh `ApplyConfigurationsFromAssembly`; **tanpa** `DbSet` baru di `ApplicationDbContext` (service memakai `_db.Set<T>()` seperti service Accounting lain) | — | — |
| `AccBudgetService` | Baru | `Budget/Services/AccBudgetService.cs` (+ `partial` `.Lines.cs`, `.Workflow.cs`, `.Csv.cs` bila berkas melebihi ±600 baris) | Seluruh aturan bagian 28.6–28.9 | `BudgetController` | Ya: `CreateAsync`, `ReviseAsync`, `ReplaceLinesAsync`, `ImportLinesAsync`, `SubmitAsync`, `WithdrawAsync`, `ApproveAsync`, `RejectAsync`, `DeleteAsync` — masing-masing satu transaksi; yang menyentuh status memakai kunci `ACC_ANGGARAN_{LegalEntityId:N}_{FiscalYear}` (`pg_advisory_xact_lock`, pola `AccChartOfAccountService`) |
| `BudgetController` | Baru | `Budget/Controllers/BudgetController.cs` | Endpoint bagian 28.5; `[AccessController(moduleCode: "ACCOUNTING_BUDGET", ControllerName = "Budget", ...)]`; log bagian 28.11 | — | — |
| DTO | Baru | `Budget/DTOs/BudgetDtos.cs` | `BudgetPagedQuery`, `CreateBudgetRequest`, `UpdateBudgetHeaderRequest`, `ReplaceBudgetLinesRequest`, `BudgetLineRequest`, `RejectBudgetRequest`, `BudgetListResponse`, `BudgetDetailResponse`, `BudgetLineResponse`, `BudgetApprovalResponse`, `BudgetMonthTotalResponse`, `BudgetImportResultResponse`, `BudgetImportErrorResponse` | — | — |
| `Program.cs` | Diperbarui — **satu baris** | `Program.cs` blok CORPORATE - ACCOUNTING | `builder.Services.AddScoped<AccBudgetService>();` (`ACC-DEC-198`) | — | — |

**Mengapa satu tabel = satu versi, bukan header + tabel versi.** Versi anggaran adalah unit yang diajukan,
disetujui, dan digantikan; pengguna memperlakukannya sebagai dokumen tersendiri ("Anggaran 2027 v2").
Menyimpan "anggaran" dan "versi" di dua tabel menambah satu join di setiap query tanpa aturan bisnis
yang membutuhkannya — semua aturan (satu Disetujui, satu dalam proses) dapat dijaga per badan hukum ×
tahun langsung di `AccBudget`.

### 28.4 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/Budget/                Baru
├── Controllers/BudgetController.cs                         Baru
├── DTOs/BudgetDtos.cs                                      Baru
├── Enums/
│   ├── BudgetStatus.cs                                     Baru
│   └── BudgetApprovalAction.cs                             Baru
├── Models/
│   ├── AccBudget.cs                                        Baru
│   ├── AccBudgetLine.cs                                    Baru
│   └── AccBudgetApproval.cs                                Baru
└── Services/AccBudgetService.cs (+ partial bila perlu)     Baru

Repositories/Configurations/Corporate/AccountingManagement/Budget/   Baru
├── AccBudgetConfiguration.cs                               Baru
├── AccBudgetLineConfiguration.cs                           Baru
└── AccBudgetApprovalConfiguration.cs                       Baru

Migrations/{timestamp}_AddAccountingBudget.cs               Baru — dibuat Rizki sendiri
Program.cs                                                  Diperbarui — satu baris AddScoped
```

Folder `Budget/` sejajar dengan `JournalManagement/`, `AccountingPeriod/`, dan subdomain Accounting lain.
Tidak ada penyimpangan pola. Baris baru tanpa komentar (kesepakatan kerja Rizki).

### 28.5 Endpoint (rangkuman; kontrak lengkap `ACC-API-0.20`)

Base URL `api/v1/corporate/accounting/budgets`, `[Tags("Corporate / Accounting / Budget")]`. Arketipe
transaksi **aggregate ber-lifecycle**: perpindahan status lewat `POST /{id}/<aksi>`; tidak ada
`/options` maupun `PATCH /{id}/status` generik.

| Method | Path | Hak (`[AccessPermission("Budget", ...)]`) | Kegunaan |
|---|---|---|---|
| `GET` | `/` | `Read` | Daftar versi, saringan badan hukum, tahun, status |
| `GET` | `/{id}` | `Read` | Rincian versi: kepala, baris, total per bulan per jenis, bulan terkunci, riwayat |
| `POST` | `/` | `Create` | Buat versi 1 sebuah tahun buku (Draft, tanpa baris) |
| `POST` | `/{id}/revise` | `Create` | Buat versi N+1 (Draft) dari versi Disetujui, menyalin seluruh baris |
| `PUT` | `/{id}` | `Update` | Ubah keterangan versi (Draft/Ditolak) |
| `PUT` | `/{id}/lines` | `Update` | Ganti seluruh baris (simpan dari layar) |
| `POST` | `/{id}/lines/import` | `Update` | Unggah CSV → ganti seluruh baris |
| `GET` | `/{id}/lines/export` | `Read` | Unduh CSV baris; versi tanpa baris → templat akun |
| `POST` | `/{id}/submit` | `Update` | Ajukan |
| `POST` | `/{id}/withdraw` | `Update` | Tarik pengajuan (pengaju sendiri) |
| `POST` | `/{id}/approve` | `Approve` | Setujui (bukan pengaju) |
| `POST` | `/{id}/reject` | `Approve` | Tolak dengan alasan |
| `DELETE` | `/{id}` | `Delete` | Hapus lunak versi Draft/Ditolak |

### 28.6 Status dan transisi (`ACC-STATE-0.7` bagian 6)

| Dari | Aksi | Ke | Syarat |
|---|---|---|---|
| — | Buat | Draft (v1) | Belum ada versi untuk badan hukum × tahun; tahun buku sudah dibangkitkan |
| Disetujui | Revisi | (versi baru) Draft v N+1 | Tidak ada versi lain dalam proses |
| Draft / Ditolak | Simpan baris, ubah keterangan | tetap | — |
| Draft / Ditolak | Ajukan | Diajukan | ≥ 1 baris; aturan bulan terkunci lulus |
| Diajukan | Tarik | Draft | Pelaku = pengaju |
| Diajukan | Setujui | Disetujui | Pelaku ≠ pengaju; versi Disetujui lama (bila ada) → Digantikan dalam transaksi yang sama |
| Diajukan | Tolak | Ditolak | Pelaku ≠ pengaju; alasan 1–500 karakter |
| Draft / Ditolak | Hapus | (terhapus lunak) | — |
| Disetujui, Digantikan | apa pun selain Revisi (dari Disetujui) | — | Ditolak `409` |

### 28.7 Aturan baris

| Aturan | Kode | Contoh |
|---|---|---|
| Akun milik badan hukum yang sama, belum dihapus, aktif, penerima transaksi (`IsPostable`), berjenis Pendapatan atau Beban | `400` | 1-1003 Kas Kecil → ditolak (jenis Aset); 4-0000 (induk) → ditolak |
| Akun Beban wajib unit biaya; unit biaya harus milik badan hukum yang sama, belum dihapus, aktif | `400` | 5-1001 tanpa unit → ditolak |
| Satu akun × unit biaya hanya sekali per versi (unit kosong dihitung sebagai satu nilai) | `400` | 4-1001 tanpa unit dua kali → ditolak |
| Setiap nilai bulan ≥ 0, paling banyak dua desimal, ≤ 999.999.999.999.999,99 | `400` | −5.000 → ditolak |
| Hanya versi Draft atau Ditolak yang dapat diubah | `409` | Ubah versi Diajukan → ditolak |
| Versi revisi: nilai bulan yang periodenya bukan Terbuka harus sama dengan versi Disetujui yang berlaku (baris tidak ada = 0) | `422` | Maret 2027 Tutup Sementara, nilai berubah 100.000 → 120.000 → ditolak, pesan menyebut paling banyak lima baris |

Nilai disimpan dalam arah saldo normal akun (`ACC-DEC-197` butir 1): akun kontra pendapatan (mis.
potongan) diisi positif dan mengurangi total Pendapatan pada total per bulan.

### 28.8 Sebar rata (`ACC-DEC-189`, `197` butir 8)

Sebar rata dikerjakan **layar** sebagai bantuan isian; backend hanya menerima dua belas nilai. Rumus:
nilai bulan = pembulatan ke bawah (tahunan ÷ 12) ke rupiah utuh; Desember = tahunan − 11 × nilai bulan.
Contoh Rp 1.000.000 → Rp 83.333 × 11 + Rp 83.337.

### 28.9 CSV (`ACC-DEC-192`, `199` butir 8)

| Butir | Isi |
|---|---|
| Format | Sama dengan CSV laporan (`AccLedgerCsv`): BOM UTF-8, pemisah `;`, koma desimal |
| Kolom | Kode Akun; Nama Akun (diabaikan saat impor); Kode Unit Biaya (kosong boleh untuk Pendapatan); Jan; Feb; Mar; Apr; Mei; Jun; Jul; Agu; Sep; Okt; Nov; Des |
| Templat (`export` pada versi tanpa baris) | Satu baris per akun Pendapatan/Beban aktif penerima transaksi, nilai 0, unit kosong; pengguna menggandakan baris Beban per unit |
| Impor | Paling banyak 10.000 baris data, 2 MB. Diproses utuh: satu baris tidak sah → seluruh impor ditolak `400` dengan daftar galat `{ nomor baris, kolom, pesan }` (paling banyak 50); tidak ada yang disimpan. Sah → mengganti seluruh baris versi dalam satu transaksi |
| Pengenal | Akun dicari menurut kode di badan hukum versi; unit biaya menurut `CostCenterCode` di badan hukum yang sama |

### 28.10 Status model dan migration

| Tabel | Status | Kolom | Index / unique | Perilaku hapus |
|---|---|---|---|---|
| `AccBudget` | **Baru** | Lihat kamus data bagian 23.1 | Unique `(LegalEntityId, FiscalYear, VersionNo)` bersaring `IsDelete = false`; unique `(LegalEntityId, FiscalYear)` bersaring `BudgetStatus = 3 AND IsDelete = false` (satu Disetujui); unique `(LegalEntityId, FiscalYear)` bersaring `BudgetStatus IN (1,2,4) AND IsDelete = false` (satu dalam proses); index `BudgetStatus` | FK `LegalEntityId` → `MstLegalEntity` `Restrict`; `SourceBudgetId` → `AccBudget` `Restrict` |
| `AccBudgetLine` | **Baru** | Bagian 23.2 | Unique `(BudgetId, AccountId, CostCenterId)` bersaring `IsDelete = false`; index `AccountId`, `CostCenterId` | FK `BudgetId` `Cascade` (baris ikut aggregate); `AccountId` → `AccChartOfAccount` `Restrict`; `CostCenterId` → `MstCostCenter` `Restrict` |
| `AccBudgetApproval` | **Baru** | Bagian 23.3 | Index `BudgetId` | FK `BudgetId` `Cascade` |

Index unik baris tidak menangkap dua baris berunit kosong pada PostgreSQL (`NULL` dianggap berbeda);
keunikan itu karena itu juga diperiksa service di dalam transaksi.

### 28.11 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddAccountingBudget` |
| Isi `Up` | Tiga `CreateTable` di schema `public` + index di atas. **Tidak** ada operasi pada tabel lain |
| Isi `Down` | Tiga `DropTable` (urutan anak dulu) |
| Tanpa downtime? | **Ya** — hanya tabel baru; aplikasi lama tidak mengenalnya |
| Pengisian data lama | Tidak ada |
| Langkah mundur | `Down`; anggaran yang sempat diisi hilang, tidak ada data lain terdampak |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add AddAccountingBudget` dan menerapkannya; izin diberikan 1 Desember 2026 saat `plan-module-delivery` (task `BE-ACC-FIN-013-01`). Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 dan 25 November 2026). Migration yang terbentuk harus hanya berisi tiga tabel ini |

### 28.12 Pencatatan audit

| Aksi logger | Kapan | Teks pesan (contoh) |
|---|---|---|
| `Budget.Create` | Buat v1 | "Anggaran 2027 versi 1 dibuat." |
| `Budget.Revise` | Revisi | "Anggaran 2027 versi 2 dibuat dari versi 1 (148 baris disalin)." |
| `Budget.Update` | Ubah keterangan | "Keterangan anggaran 2027 versi 2 diubah." |
| `Budget.Lines` | Simpan baris / impor | "Baris anggaran 2027 versi 2 disimpan: 152 baris (impor CSV)." |
| `Budget.Submit` / `Withdraw` / `Approve` / `Reject` / `Delete` | Aksi status | "Anggaran 2027 versi 2 disetujui; versi 1 digantikan." / "… ditolak: {alasan}." |

**Tanpa nominal** (`ACC-DEC-155`, `197` butir 7); isi wajib di teks pesan karena `LoggerService` tidak
menyimpan muatan. Penolakan validasi dicatat `WarningAsync`. Membaca anggaran tidak dicatat.

### 28.13 Data master awal

Tidak ada seed. Prasyarat operasional sebelum dipakai: tahun buku anggaran sudah dibangkitkan di layar
Periode Akuntansi; bagan akun Pendapatan/Beban dan unit biaya badan hukum sudah ada; admin mencentang
`Budget : Read/Create/Update/Delete` untuk penyusun dan `Budget : Read/Approve` untuk penyetuju di Akses
Role (modul akses baru muncul otomatis dari `[AccessController]`).

### 28.14 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Memakai atau mengubah `PrcBudget` | `ACC-DEC-159`; pemetaan `OQ-159-1` |
| Tabel induk "anggaran" terpisah dari tabel versi | Bagian 28.3 |
| Tabel nilai per bulan (baris × bulan) | `ACC-DEC-199` butir 2; dua belas kolom cukup untuk grid, CSV, dan penjumlahan per bulan |
| Anggaran akun Aset/Liabilitas/Ekuitas, CAPEX | `ACC-DEC-187`; ACC-FIN-014 |
| Persetujuan bertingkat | `ACC-DEC-190`; ACC-FIN-004 belum dirancang |
| Peringatan/blokir jurnal yang melewati anggaran | ACC-FIN-017 |
| Laporan realisasi lawan target, endpoint target berlaku | 008-05 (`ACC-DEC-199` butir 9) |
| Nomor dokumen anggaran dari `AccNumberSeries` | Pengenal versi = tahun + nomor versi; tidak dibutuhkan nomor seri |
| Sebar rata di backend | Bagian 28.8 — bantuan isian, bukan aturan data |
| `DbSet` baru di `ApplicationDbContext` | Tidak dibutuhkan; menghindari berkas bersama |

### 28.15 Pengujian developer

Skenario `F53`..`F68` di `testing/acceptance-test-matrix.md` bagian 7, lewat API dan layar terhadap DB
dev, tanpa SQL tulis. Data uji: anggaran tahun buku yang sudah ada di DB dev (2026), dibuat lewat aplikasi
lalu dihapus (Draft) bila memungkinkan; versi Disetujui tidak dapat dihapus sehingga uji persetujuan
meninggalkan data — **izin Rizki diminta saat uji**. Aturan empat mata memakai akun penyetuju uji yang ada.

---

## 29. Amendment 2 Desember 2026 — analisis target pendapatan (ACC-FIN-008-05) — **approved** Rizki (`GATE-DESAIN-1202`)

Dasar: `ACC-DEC-159` (target resmi = anggaran Disetujui; realisasi = jurnal `Posted`), `199` butir 9,
`200`..`209` (approved Rizki 2 Desember 2026), dan turunan desain `ACC-DEC-210` (disahkan `GATE-DESAIN-1202`). Dibangun di atas fondasi anggaran (bagian 28, `BE-ACC-FIN-013-01`..`04` selesai
1 Desember 2026) dan laba rugi (bagian 25, `BE-ACC-FIN-008-02`). Source acuan: `rizkiG` `9bf16814`,
`RizkiV2` `48ca312a4`. Arsitektur domain rumah sakit: `NOT_RUN` — laporan internal Accounting yang hanya
membaca data Accounting sendiri (jurnal dan anggaran), tidak melintasi bounded context, tidak menyentuh
billing maupun keselamatan klinis.

**Ringkasnya:** dua endpoint baru di `GeneralLedgerController` yang ada (layar dan CSV), satu berkas
`partial` baru `AccGeneralLedgerService.RevenueTarget.cs`, empat DTO baru di berkas DTO laporan yang ada.
**Nol tabel, nol kolom, nol migration, nol Resource/Action hak baru, nol controller baru, nol baris
`Program.cs`.** Target dan capaian **tidak disimpan**; dihitung setiap kali diminta.

**Contoh ujung ke ujung.** Anggaran 2027 versi 2 sudah Disetujui; akun 4001 Pendapatan Rawat Jalan
dianggarkan Rp 100.000.000 per bulan. Staf keuangan membuka menu Target Pendapatan dan memilih Juli 2027.
Kepala laporan menulis "Target: Anggaran 2027 versi 2". Baris 4001: target Juli Rp 100.000.000, realisasi
Juli Rp 92.000.000, selisih −Rp 8.000.000, capaian 92,00 %; target Januari–Juli Rp 700.000.000, realisasi
Rp 690.000.000, selisih −Rp 10.000.000, capaian 98,57 %; target setahun Rp 1.200.000.000, sisa target
Rp 510.000.000. Akun 4009 Pendapatan Lain-lain tidak dianggarkan tetapi menerima Rp 3.000.000 pada Juli:
tampil dengan target Rp 0 dan capaian "—". Angka realisasi Juli dan Januari–Juli sama persis dengan layar
Laba Rugi Juli 2027.

### 29.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Versi dan baris anggaran | Accounting — `Budget` (bagian 28) | Dibaca: versi Disetujui yang berlaku per badan hukum × tahun buku, baris akun Pendapatan | Tidak |
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: realisasi bulan dan kumulatif, aturan Laba Rugi | Tidak |
| Bagan akun | Accounting — `MasterData/ChartOfAccount` | Dibaca: jenis, saldo normal (tanda nilai target), induk (hierarki) | Tidak |
| Periode dan tahun buku | Accounting — `AccountingPeriod` | Dibaca: bulan terpilih, awal tahun buku | Tidak |
| Jenis jurnal `JT` | Accounting — `MasterData/JournalType` | Dibaca: pengecualian jurnal penutup (`ACC-DEC-142`) | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum dan nama untuk teks log | Tidak |
| Anggaran pengadaan `PrcBudget` | Procurement | **Tidak dipakai** (`ACC-DEC-159` butir 1, `OQ-159-1`) | — |
| Hasil target lawan realisasi | — | **Tidak disimpan** | — |

**Mengapa hasilnya tidak disimpan:** realisasi berubah setiap jurnal disahkan atau dibalik, dan target
berubah ketika revisi disetujui. Hasil yang disimpan akan basi tanpa tanda, sementara Laba Rugi di sebelahnya
sudah berubah (`ACC-DEC-202`).

### 29.2 Class diagram

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetRevenueTargets(query)
        +ExportRevenueTargets(query)
    }
    class AccessPermissionService {
        <<Sudah ada>>
        +HasAccessAsync(user, resource, action)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetRevenueTargetAsync(query)
        +BuildRevenueTargetCsvAsync(query)
        -AmbilTargetBerlakuAsync(badanHukum, tahun)
        -SusunBarisTarget(akun, nilai)
    }
    class AccBudgetService {
        <<Sudah ada>>
        +NilaiBertanda(jenis, saldoNormal, nilai)$
    }
    class RevenueTargetResponse {
        <<Baru>>
        +TargetAvailable bool
        +TargetVersionNo int?
        +Rows List
        +Total RevenueTargetAmountsResponse
    }
    class RevenueTargetRowResponse {
        <<Baru>>
        +RowKind FinancialStatementRowKind
        +Depth int
        +Amounts RevenueTargetAmountsResponse
    }
    class RevenueTargetAmountsResponse {
        <<Baru>>
        +MonthTarget decimal?
        +MonthActual decimal
        +MonthAchievement decimal?
        +YearToDateTarget decimal?
        +YearToDateActual decimal
        +AnnualTarget decimal?
        +RemainingTarget decimal?
    }
    GeneralLedgerController --> AccessPermissionService : Budget Read
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService --> AccBudgetService : tanda nilai target
    AccGeneralLedgerService ..> RevenueTargetResponse
    RevenueTargetResponse --> RevenueTargetRowResponse
    RevenueTargetRowResponse --> RevenueTargetAmountsResponse
```

### 29.3 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + `GetRevenueTargets` (`GET revenue-targets`) dan `ExportRevenueTargets` (`GET revenue-targets/export`), keduanya `[AccessAction("Read", "Read General Ledger", ...)]` + `[AccessPermission("GeneralLedger", "Read")]`; sebelum memanggil service memeriksa `Budget : Read` lewat `AccessPermissionService.HasAccessAsync(User, "Budget", "Read")` → `403` bila tidak ada. Konstruktor menerima `AccessPermissionService` (sudah terdaftar; dipakai `BudgetController`). Log `FinancialStatement.RevenueTarget` dan `GeneralLedger.Export` | — | — |
| `AccGeneralLedgerService` | Diperbarui — berkas `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.RevenueTarget.cs` | `GetRevenueTargetAsync`: penjaga badan hukum → periode (`SiapkanPeriodeLaporanAsync` yang ada) → awal tahun buku → akun (`MuatAkunLaporanAsync`) → realisasi bulan dan kumulatif akun Pendapatan dari `BarisTanpaTutupTahunAsync` + `JumlahPerAkunAsync` + `NilaiMenurutJenis` (persis jalur `GetIncomeStatementAsync`) → target berlaku (`AmbilTargetBerlakuAsync`) → baris hierarki (`SusunBarisTarget`) dan total. `AmbilTargetBerlakuAsync`: versi `Approved` yang tidak dihapus untuk badan hukum × tahun buku (paling banyak satu, index unik bagian 28), lalu baris akun berjenis Pendapatan, nilai bulan diberi tanda dengan `AccBudgetService.NilaiBertanda`, dijumlah per akun (seluruh unit biaya) | `GeneralLedgerController` | Tidak — baca saja, `AsNoTracking` |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildRevenueTargetCsvAsync`: memanggil `GetRevenueTargetAsync`, menulis CSV lewat `AccLedgerCsv` yang ada | `GeneralLedgerController` | Tidak |
| `AccBudgetService` | Sudah ada | `Budget/Services/AccBudgetService.cs` | `NilaiBertanda` (`public static`) dipakai apa adanya; tidak diubah | — | — |
| `AccessPermissionService` | Sudah ada | Platform | `HasAccessAsync` dipakai apa adanya | — | — |
| `RevenueTargetQuery` | Baru | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | `LegalEntityId` (`Guid`), `PeriodCode` (`string?`) | — | — |
| `RevenueTargetResponse` | Baru | sama | Kepala laporan + `Rows` + `Total` | — | — |
| `RevenueTargetRowResponse` | Baru | sama | `RowKind`, `AccountId`, `ParentAccountId`, `AccountCode`, `AccountName`, `Depth`, `IsActive`, `Amounts` — bentuk sama dengan `FinancialStatementRowResponse` | — | — |
| `RevenueTargetAmountsResponse` | Baru | sama | Sepuluh nilai bagian 29.5 | — | — |
| `FinancialStatementRowKind` | Sudah ada, enum | `GeneralLedger/Enums/FinancialStatementRowKind.cs` | Dipakai apa adanya (`Group`, `Account`) | — | — |

**Mengapa di `GeneralLedgerController`/`AccGeneralLedgerService`, bukan di `BudgetController`/`AccBudgetService`.**
Realisasi wajib sama persis dengan Laba Rugi (`ACC-DEC-202`), dan seluruh pembantu jalur Laba Rugi
(`BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `NilaiMenurutJenis`, `IndukTampilan`,
`MuatAkunLaporanAsync`, `SiapkanPeriodeLaporanAsync`) adalah `private` di kelas `partial` ini. Menaruh laporan di
`AccBudgetService` berarti menyalin jalur realisasi — dua salinan aturan Laba Rugi yang bisa menyimpang.
Atribut `GeneralLedger : Read` juga keputusan `ACC-DEC-206`; hak anggaran diperiksa di dalam.

**Mengapa `Budget : Read` diperiksa di controller, bukan atribut kedua.** `AccessPermissionAttribute` tidak
`AllowMultiple`, sehingga satu action hanya membawa satu atribut. Pola pemeriksaan hak kedua lewat
`AccessPermissionService` sudah dipakai `BudgetController#AmbilIzinAsync`. Pemeriksaan di controller
(bukan service) supaya service tetap tidak bergantung pada `ClaimsPrincipal`, sama dengan laporan lain.

**Mengapa `GetIncomeStatementAsync` dan `SusunBagian` tidak dipanggil atau diubah.** `GetIncomeStatementAsync`
juga menghitung Beban dan pembanding tahun lalu yang dibuang di sini, dan menyembunyikan akun nol menurut
nilai Laba Rugi saja — padahal di sini akun tanpa realisasi tetap tampil bila punya target. `SusunBagian`
bekerja atas `NilaiLaporan` (kini, pembanding, YTD); memperluasnya untuk sepuluh nilai target menyentuh tiga
laporan yang sudah diuji (Laba Rugi, Neraca, Rasio). `SusunBarisTarget` memakai **algoritma yang sama**
(induk tampilan lewat `IndukTampilan`, urutan kode ordinal, pohon yang tidak terjangkau dijadikan akar) atas
nilai target. Kecocokan realisasi dijamin karena keduanya memakai pembantu yang sama atas baris yang sama;
uji `F70` membandingkan langsung dengan layar Laba Rugi.

### 29.4 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                       Diperbarui (+2 action, +AccessPermissionService di konstruktor)
├── DTOs/
│   └── FinancialStatementDtos.cs                        Diperbarui (+4 class)
├── Enums/
│   └── FinancialStatementRowKind.cs                     Sudah ada
└── Services/
    ├── AccGeneralLedgerService.FinancialStatement.cs    Sudah ada (tidak diubah)
    ├── AccGeneralLedgerService.Export.cs                Diperbarui (+BuildRevenueTargetCsvAsync)
    └── AccGeneralLedgerService.RevenueTarget.cs         Baru

Areas/Corporate/AccountingManagement/Budget/              Sudah ada (dibaca; tidak diubah)
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 29.5 Nilai per akun (`ACC-DEC-201`, `202`, `205`, `210` butir 2–3)

`b` = bulan terpilih (1–12), `t` = tahun buku periode terpilih.

| Nilai | Field | Cara menghitung | Bila target tidak tersedia |
|---|---|---|---|
| Target bulan | `MonthTarget` | Jumlah nilai bulan `b` seluruh baris akun itu pada versi berlaku, bertanda `NilaiBertanda` | `null` |
| Realisasi bulan | `MonthActual` | `NilaiMenurutJenis` dari baris jurnal `Posted` tanpa `JT` pada rentang tanggal periode `b` | Tetap dihitung |
| Selisih bulan | `MonthVariance` | Realisasi − target | `null` |
| Capaian bulan | `MonthAchievement` | Realisasi ÷ target × 100, dua desimal `AwayFromZero`; target ≤ 0 → `null` | `null` |
| Target kumulatif | `YearToDateTarget` | Jumlah nilai bulan 1..`b` | `null` |
| Realisasi kumulatif | `YearToDateActual` | Sama, rentang awal tahun buku s.d. akhir periode `b` | Tetap dihitung |
| Selisih kumulatif | `YearToDateVariance` | Realisasi kumulatif − target kumulatif | `null` |
| Capaian kumulatif | `YearToDateAchievement` | Sama dengan capaian bulan atas angka kumulatif | `null` |
| Target setahun | `AnnualTarget` | Jumlah nilai bulan 1..12 | `null` |
| Sisa target | `RemainingTarget` | Target setahun − realisasi kumulatif (negatif = sudah melampaui) | `null` |

Akun tanpa baris anggaran pada versi yang ada → target `0` (bukan `null`), capaian `null` ("—").

**Baris induk dan total.** Target dan realisasi induk = jumlah anak (dan nilai akun induk itu sendiri, bila
ada); selisih, capaian, dan sisa dihitung **dari jumlah itu**, bukan rata-rata capaian anak (`210` butir 3).
`Total` = jumlah akar, sama dengan Total Pendapatan Laba Rugi untuk realisasi.

**Tanda.** Akun kontra pendapatan (saldo normal Debit) bertanda negatif di kedua sisi: realisasi lewat
`NilaiMenurutJenis` (kredit − debit) dan target lewat `NilaiBertanda`. Akun kontra yang dianggarkan Rp 2.000.000
per bulan mengurangi target total Rp 2.000.000; capaiannya "—" karena targetnya ≤ 0.

Nilai rupiah dikirim tanpa pembulatan; hanya capaian yang dibulatkan dua desimal.

### 29.6 Versi target (`ACC-DEC-204`)

| Keadaan | Respons |
|---|---|
| Ada versi `Approved` untuk badan hukum × `t` | `TargetAvailable = true`; `TargetBudgetId`, `TargetVersionNo`, `TargetApprovedAt` terisi; semua target terisi |
| Tidak ada versi `Approved` (belum pernah disetujui, atau hanya Draft/Diajukan/Ditolak) | `TargetAvailable = false`; `TargetUnavailableReason` = "Belum ada anggaran disetujui untuk {t}."; seluruh field target, selisih, capaian, sisa `null`; realisasi tetap |
| Versi lama berstatus `Superseded` | Tidak pernah dipakai |

Satu versi berlaku untuk seluruh bulan. Bulan yang periodenya sudah tidak Terbuka tetap konsisten antar
versi karena revisi tidak dapat mengubahnya (`VAL-BGT-10`).

### 29.7 Susunan baris (`ACC-DEC-203`)

1. Anggota: akun berjenis Pendapatan milik badan hukum (`MuatAkunLaporanAsync`, termasuk induk dan akun
   nonaktif).
2. Induk tampilan: `IndukTampilan` yang ada (naik ke induk berjenis sama).
3. Akun ditampilkan bila sekurang-kurangnya satu dari target bulan, realisasi bulan, target kumulatif,
   realisasi kumulatif, atau target setahun ≠ 0 pada dirinya atau keturunannya (`null` dianggap 0).
4. Baris induk ber-`RowKind = Group`, akun daun `Account`; `Depth` mulai 0; urut kode akun ordinal.
5. Akun Beban tidak pernah tampil (`ACC-DEC-200`).

### 29.8 Hak akses (`ACC-DEC-206`)

| Lapis | Tempat | Hasil bila tidak punya |
|---|---|---|
| `GeneralLedger : Read` | `[AccessPermission("GeneralLedger", "Read")]` | `403` dari filter platform |
| `Budget : Read` | Controller, `AccessPermissionService.HasAccessAsync(User, "Budget", "Read")`, sebelum service dipanggil | `403` `ApiResponse.Fail` dengan pesan yang sama dengan filter: "Anda tidak memiliki akses ke menu atau fitur ini." |

Akses Role tidak berubah: action tetap "Read" di modul akses buku besar yang ada.

### 29.9 Pencatatan audit (`ACC-DEC-208`)

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.RevenueTarget` (**baru**) | `GET revenue-targets` berhasil | "Target pendapatan {periode} badan hukum {nama} berhasil diambil; target: Anggaran {t} versi {n}." atau "…; belum ada anggaran disetujui untuk {t}." | Seluruh nominal, capaian, nama akun |
| `FinancialStatement.RevenueTarget` | Gagal validasi atau tanpa `Budget : Read` | `WarningAsync` dengan pesan galatnya; untuk hak: "Akses target pendapatan ditolak: tanpa hak Budget : Read." | Sama |
| `GeneralLedger.Export` (lama) | `GET revenue-targets/export` | "Target pendapatan {periode} badan hukum {nama} diunduh: {jumlah} baris; target: Anggaran {t} versi {n}." | Seluruh nominal dan isi berkas |

Isi wajib ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan.

### 29.10 CSV (`ACC-DEC-208`)

Format sama dengan CSV laporan lain lewat `AccLedgerCsv`: BOM UTF-8, pemisah `;`, koma desimal, sel
berawalan `=`, `+`, `-`, `@` dinetralkan. Nama berkas `target-pendapatan_{periode}.csv`.

| Bagian | Isi |
|---|---|
| Kepala | Laporan "Target Pendapatan"; Badan Hukum; Periode; Kumulatif (tanggal awal s.d. akhir); Target ("Anggaran 2027 versi 2" atau alasan tidak tersedia); Diunduh |
| Kolom | Kode Akun; Nama Akun; Target Bulan; Realisasi Bulan; Selisih Bulan; Capaian Bulan (%); Target Kumulatif; Realisasi Kumulatif; Selisih Kumulatif; Capaian Kumulatif (%); Target Setahun; Sisa Target |
| Baris | Hierarki seperti CSV Laba Rugi: nama akun diberi inden dua spasi per tingkat; sel bernilai `null` ditulis kosong (capaian "—" → kosong) |
| Penutup | Baris "Total Pendapatan" |

### 29.11 Kode status

| Kode | Kapan | Contoh pesan |
|---|---|---|
| `200` | Berhasil, termasuk tanpa target Disetujui | "Target pendapatan Juli 2027 badan hukum … berhasil diambil; target: Anggaran 2027 versi 2." |
| `400` | Bentuk periode salah; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| `403` | Tanpa `GeneralLedger : Read` atau tanpa `Budget : Read` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |

**Koreksi saat desain.** `ACC-DEC-210` butir 1 (draft) menulis bulan yang periodenya belum dibangkitkan
"ditolak `422` seperti Laba Rugi". Source Laba Rugi menolak `400` untuk bentuk kode periode yang salah dan
`404` untuk periode yang tidak ada (`SiapkanPeriodeLaporanAsync`). Desain mengikuti source; butir 1 dibetulkan
di decision log.

### 29.12 Status model dan migration

**Tidak ada tabel atau kolom yang berubah. Tidak ada migration.** Seluruh data yang dibaca sudah ada sejak
`AddAccountingBudget` (bagian 28) dan laba rugi (bagian 25).

### 29.13 Data master awal

Tidak ada. Laporan bermakna setelah ada versi anggaran Disetujui untuk tahun buku yang dipilih; sebelum itu
laporan tetap terbuka dengan realisasi dan catatan tanpa target.

### 29.14 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel atau cache hasil target lawan realisasi | Bagian 29.1 |
| Endpoint "target pendapatan berlaku" terpisah | `ACC-DEC-209` |
| Anggaran Beban lawan realisasi | `ACC-DEC-200`; ACC-FIN-015 |
| Saringan atau rincian per unit biaya | `OQ-159-2` |
| Pemilihan versi lama (Digantikan) | `ACC-DEC-204` |
| Ambang warna/status capaian | `ACC-DEC-205` |
| Pembanding tahun lalu, perkiraan akhir tahun | Di luar scope `ACC-DEC-200` |
| Memanggil/mengubah `GetIncomeStatementAsync` atau `SusunBagian` | Bagian 29.3 |
| Controller, service, Resource, atau Action hak baru | Bagian 29.3, 29.8 |
| Membaca `PrcBudget` | `ACC-DEC-159` butir 1 |

### 29.15 Pengujian developer

Skenario `F69`..`F79` di `testing/acceptance-test-matrix.md` bagian 8, lewat API dan layar terhadap DB dev,
tanpa SQL tulis. DB dev 2 Desember 2026: 2026 v2 Disetujui (v1 Digantikan), 2019 v1 dan 2031 v1 Disetujui,
2020 tanpa anggaran — sehingga jalur target ada, versi Digantikan, dan tanpa target dapat dibuktikan tanpa
membuat data baru. Akun yang punya `GeneralLedger : Read` tetapi tidak `Budget : Read` belum ada; jalur
`403` lapis kedua membutuhkan izin Rizki mengatur hak sementara, atau dibuktikan dari source.

---

## 30. Amendment 2 Desember 2026 — Jenis Pajak di Bagan Akun dan Rekap Akun Pajak (ACC-FIN-008-06 Cakupan A) — **approved** Rizki (`GATE-DESAIN-1202B`)

Dasar: `ACC-DEC-160` (arah: Accounting pusat konsolidasi, bukan mesin pajak kedua), `211`..`217` dan `223`
(approved Rizki 2 Desember 2026), turunan desain `ACC-DEC-224` (disahkan `GATE-DESAIN-1202B`).
Cakupan B (transaksi dan rekonsiliasi, `ACC-DEC-218`..`221`) **di luar bagian ini** — menunggu ratifikasi
`evidence/20` dan menjadi kartu `008-07` ⛔. Source acuan: `rizkiG` `1d99e57e`, `RizkiV2` `f9d02ae54`.
Arsitektur domain rumah sakit: `NOT_RUN` — penanda pada master Accounting sendiri dan laporan yang hanya
membaca jurnal Accounting; tidak melintasi bounded context, tidak menyentuh billing maupun keselamatan klinis.

**Ringkasnya:** satu kolom nullable `TaxType` di `AccChartOfAccount` (satu migration, dibuat Rizki sendiri),
satu enum baru `AccountTaxType` (sembilan nilai), satu kelompok isian opsional `Tax` di Tambah/Ubah Akun,
satu log baru `ChartOfAccount.TaxType`; dua endpoint baru di `GeneralLedgerController` yang ada (rekap dan
CSV), satu berkas `partial` baru di masing-masing service. **Nol tabel baru, nol Resource/Action hak baru,
nol controller baru, nol baris `Program.cs`.** Rekap **tidak disimpan**; dihitung setiap kali diminta.

**Contoh ujung ke ujung.** PIC Pajak RS membuka Bagan Akun, memperbarui 2-2001 Utang PPh 21 (Liabilitas,
menerima transaksi) dan mengisi Jenis Pajak = PPh 21; log mencatat "Akun 2-2001: jenis pajak kosong -> PPh 21."
Pada Agustus 2027 staf akuntansi membuka menu Rekap Akun Pajak dan memilih Juli 2027. Kelompok
"PPh 21 — Liabilitas" memuat 2-2001: Saldo Awal Rp 12.000.000, Debit Rp 12.000.000 (setoran Juni), Kredit
Rp 13.000.000 (potongan gaji Juli), Saldo Akhir Rp 13.000.000. Debit dan Kredit sama persis dengan Buku Besar
2-2001 rentang 1–31 Juli 2027; Buku Besar menulis saldo akhirnya −Rp 13.000.000 (debit − kredit), rekap
menulis Rp 13.000.000 seperti Neraca. Kode 2-2001 menaut ke Buku Besar itu.

### 30.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Bagan akun | Accounting — `MasterData/ChartOfAccount` | **Diperbarui**: + kolom `TaxType`; dibaca: jenis akun, kode, nama, status aktif, menerima transaksi | Tidak |
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: saldo sebelum bulan terpilih dan mutasi debit/kredit di dalamnya, jalur `BarisDisahkan` yang sama dengan Neraca Saldo dan Buku Besar | Tidak |
| Periode akuntansi | Accounting — `AccountingPeriod` | Dibaca: rentang bulan terpilih | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum dan nama untuk teks log | Tidak |
| Data pajak transaksi (potongan, pungutan, setoran, bukti potong) | Finance, Payroll, Billing, pemilik jasa dokter | **Tidak dipakai** di Cakupan A (`ACC-DEC-218`; kartu `008-07`) | — |
| Tarif pajak | Payroll (`PrlTaxPolicy`), Billing (`MstTaxRule`) | **Tidak dipakai**; Accounting tidak menghitung pajak (`ACC-DEC-160` butir 4) | — |
| Hasil rekap | — | **Tidak disimpan** | — |

**Mengapa penanda di `AccChartOfAccount`, bukan tabel pemetaan.** Keputusan `ACC-DEC-212`: satu sumber
kebenaran, akun pajak baru langsung masuk rekap tanpa langkah pemetaan kedua, pola yang sama dengan
klasifikasi laporan (bagian 26.8). Tidak ada pewarisan (`ACC-DEC-214`), sehingga nilai yang disimpan adalah
nilai yang berlaku — tidak ada "nilai efektif" yang dihitung.

### 30.2 Class diagram — Bagan Akun

```mermaid
classDiagram
    class ChartOfAccountController {
        <<Diperbarui>>
        +Create(request)
        +Update(id, request)
        -CatatJenisPajakAsync(hasil)
    }
    class AccChartOfAccountService {
        <<Diperbarui, partial>>
        +CreateAsync(request, actor)
        +UpdateAsync(id, request, actor)
        +PerubahanJenisPajakTerakhir PerubahanJenisPajak
        -PeriksaIsianJenisPajak(jenis, menerimaTransaksi, jenisPajak)$
        -PeriksaIndukBertandaPajak(induk)$
    }
    class AccChartOfAccount {
        <<Diperbarui>>
        +AccountType AccountType
        +IsPostable bool
        +TaxType AccountTaxType?
    }
    class AccountTaxType {
        <<Baru, enum>>
        Pph21 = 1
        Pph22 = 2
        Pph23 = 3
        Pph4Ayat2 = 4
        Pph26 = 5
        Pph25Dan29 = 6
        PpnMasukan = 7
        PpnKeluaran = 8
        Lainnya = 9
    }
    class ChartOfAccountTaxRequest {
        <<Baru>>
        +TaxType AccountTaxType?
    }
    ChartOfAccountController --> AccChartOfAccountService
    AccChartOfAccountService --> AccChartOfAccount
    AccChartOfAccount --> AccountTaxType
    ChartOfAccountController ..> ChartOfAccountTaxRequest
```

### 30.3 Class diagram — Rekap Akun Pajak

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetTaxAccountSummary(query)
        +ExportTaxAccountSummary(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetTaxAccountSummaryAsync(query)
        +BuildTaxAccountSummaryCsvAsync(query)
        -SiapkanPeriodeLaporanAsync(badanHukum, periode)
        -BarisDisahkan(badanHukum)
    }
    class TaxAccountSummaryResponse {
        <<Baru>>
        +PeriodCode string
        +TaggedAccountCount int
        +Groups List
    }
    class TaxAccountSummaryGroupResponse {
        <<Baru>>
        +TaxType AccountTaxType
        +AccountType AccountType
        +Rows List
        +Subtotal TaxAccountSummaryAmountsResponse
    }
    class TaxAccountSummaryRowResponse {
        <<Baru>>
        +AccountId Guid
        +AccountCode string
        +IsActive bool
        +Amounts TaxAccountSummaryAmountsResponse
    }
    class TaxAccountSummaryAmountsResponse {
        <<Baru>>
        +OpeningBalance decimal
        +Debit decimal
        +Credit decimal
        +ClosingBalance decimal
    }
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService ..> TaxAccountSummaryResponse
    TaxAccountSummaryResponse --> TaxAccountSummaryGroupResponse
    TaxAccountSummaryGroupResponse --> TaxAccountSummaryRowResponse
    TaxAccountSummaryRowResponse --> TaxAccountSummaryAmountsResponse
```

### 30.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccountTaxType` | Baru, enum | `MasterData/ChartOfAccount/Enums/AccountTaxType.cs` | Sembilan nilai bagian 30.6, `[Display(Name = ...)]` berbahasa Indonesia seperti enum klasifikasi | — | — |
| `AccChartOfAccount` | Diperbarui | `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` | + `TaxType` (`AccountTaxType?`) | — | — |
| `AccChartOfAccountConfiguration` | Diperbarui | `Repositories/Configurations/Corporate/AccountingManagement/MasterData/AccChartOfAccountConfiguration.cs` | + `entity.Property(x => x.TaxType).HasConversion<int>().IsRequired(false)`, persis pola `ReportClassification`; tanpa `HasDefaultValue`, tanpa index | — | — |
| `AccChartOfAccountService` | Diperbarui — berkas `partial` baru | `MasterData/ChartOfAccount/Services/AccChartOfAccountService.TaxType.cs` | Kelas `PerubahanJenisPajak` (`AccountId`, `AccountCode`, `TaxTypeBefore`, `TaxTypeAfter`, `Changed`); properti `PerubahanJenisPajakTerakhir`; `PeriksaIsianJenisPajak` (aturan `VAL-TAX-01`..`03` atas keadaan **akhir** akun); `PeriksaIndukBertandaPajak` (`VAL-TAX-04`) | `CreateAsync`, `UpdateAsync` | — |
| `AccChartOfAccountService` | Diperbarui | `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | `CreateAsync`: sesudah jenis ditentukan → `PeriksaIndukBertandaPajak(induk)` → `PeriksaIsianJenisPajak(jenis, request.IsPostable, request.Tax?.TaxType)`; isi `TaxType` dan `PerubahanJenisPajakTerakhir` bila `Tax` dikirim. `UpdateAsync`: bila induk berganti → `PeriksaIndukBertandaPajak(indukBaru)`; jenis pajak akhir = `request.Tax` dikirim ? nilainya : nilai tersimpan → `PeriksaIsianJenisPajak(akun.AccountType, request.IsPostable, akhir)`; isi `PerubahanJenisPajakTerakhir` bila `Tax` dikirim; simpan dalam `SaveChanges` yang sama. Proyeksi daftar, rincian, pohon + `TaxType` | `ChartOfAccountController` | Ikut transaksi yang sudah ada; tidak membuka transaksi baru |
| `ChartOfAccountController` | Diperbarui | `MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | + `CatatJenisPajakAsync` (pola `CatatKlasifikasiAsync`) dipanggil di `Create` dan `Update` sesudah log lama; hak tidak berubah (`ChartOfAccount : Create` / `Update`) | — | — |
| `ChartOfAccountTaxRequest` | Baru | `MasterData/ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | `TaxType` (`AccountTaxType?`) | — | — |
| `CreateChartOfAccountRequest`, `UpdateChartOfAccountRequest` | Diperbarui | sama | + `Tax` (`ChartOfAccountTaxRequest?`) | — | — |
| `ChartOfAccountListResponse`, `ChartOfAccountDetailResponse`, `ChartOfAccountTreeResponse` | Diperbarui | sama | + `TaxType` (`AccountTaxType?`); detail mewarisi dari list | — | — |
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + `GetTaxAccountSummary` (`GET tax-account-summary`) dan `ExportTaxAccountSummary` (`GET tax-account-summary/export`), keduanya `[AccessAction("Read", "Read General Ledger", ...)]` + `[AccessPermission("GeneralLedger", "Read")]`. Log `FinancialStatement.TaxAccountSummary` dan `GeneralLedger.Export` | — | — |
| `AccGeneralLedgerService` | Diperbarui — berkas `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.TaxAccountSummary.cs` | `GetTaxAccountSummaryAsync`: penjaga badan hukum → `SiapkanPeriodeLaporanAsync` (yang ada) → akun bertanda badan hukum itu → saldo sebelum `StartDate` dan mutasi `StartDate`..`EndDate` per akun dari `BarisDisahkan` (bentuk query sama dengan `GetTrialBalanceAsync`, dibatasi akun bertanda) → nilai bertanda jenis akun → kelompok dan subtotal (bagian 30.7) | `GeneralLedgerController` | Tidak — baca saja, `AsNoTracking` |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildTaxAccountSummaryCsvAsync`: memanggil `GetTaxAccountSummaryAsync`, menulis lewat `AccLedgerCsv` yang ada | `GeneralLedgerController` | Tidak |
| `TaxAccountSummaryQuery`, `TaxAccountSummaryResponse`, `TaxAccountSummaryGroupResponse`, `TaxAccountSummaryRowResponse`, `TaxAccountSummaryAmountsResponse` | Baru | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Bentuk di `ACC-API-0.22` | — | — |

**Mengapa rekap di `AccGeneralLedgerService`, bukan di layanan Bagan Akun.** Saldo dan mutasi wajib sama dengan
Buku Besar dan Neraca (`ACC-DEC-215` butir 3); pembantunya (`BarisDisahkan`, `SiapkanPeriodeLaporanAsync`,
`NamaPeriode`) adalah `private` di kelas `partial` ini. Hak `GeneralLedger : Read` juga keputusan `ACC-DEC-216`.

**Mengapa tidak memanggil `GetTrialBalanceAsync` lalu menyaring.** Neraca Saldo menerima kode periode tanpa
pemeriksaan bentuk (hanya `404`), menghitung seluruh akun badan hukum, dan tidak membawa jenis akun maupun
status aktif. Rekap memakai **bentuk query yang sama** atas akun bertanda saja, dengan penolakan periode
pola Laba Rugi (`ACC-DEC-224` butir 6). Neraca Saldo tidak diubah.

### 30.5 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/
├── Controllers/
│   └── ChartOfAccountController.cs                      Diperbarui (+CatatJenisPajakAsync)
├── DTOs/
│   └── ChartOfAccountDtos.cs                            Diperbarui (+ChartOfAccountTaxRequest, +Tax, +TaxType)
├── Enums/
│   └── AccountTaxType.cs                                Baru
├── Models/
│   └── AccChartOfAccount.cs                             Diperbarui (+TaxType)
└── Services/
    ├── AccChartOfAccountService.cs                      Diperbarui (Create/Update, proyeksi)
    └── AccChartOfAccountService.TaxType.cs              Baru

Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                       Diperbarui (+2 action)
├── DTOs/
│   └── FinancialStatementDtos.cs                        Diperbarui (+5 class)
└── Services/
    ├── AccGeneralLedgerService.Export.cs                Diperbarui (+BuildTaxAccountSummaryCsvAsync)
    └── AccGeneralLedgerService.TaxAccountSummary.cs     Baru

Repositories/Configurations/Corporate/AccountingManagement/MasterData/
└── AccChartOfAccountConfiguration.cs                    Diperbarui (+1 properti)

Migrations/
└── {timestamp}_AddChartOfAccountTaxType.cs              Baru — dibuat Rizki sendiri
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 30.6 Jenis Pajak di Bagan Akun (`ACC-DEC-212`..`214`, `224` butir 4–5)

**Daftar nilai** (`ACC-DEC-213`), dikirim sebagai angka seperti `AccountType`:

| Nilai | Nama enum | Tampil |
|---:|---|---|
| 1 | `Pph21` | PPh 21 |
| 2 | `Pph22` | PPh 22 |
| 3 | `Pph23` | PPh 23 |
| 4 | `Pph4Ayat2` | PPh 4(2) |
| 5 | `Pph26` | PPh 26 |
| 6 | `Pph25Dan29` | PPh 25/29 (Badan) |
| 7 | `PpnMasukan` | PPN Masukan |
| 8 | `PpnKeluaran` | PPN Keluaran |
| 9 | `Lainnya` | Pajak Lainnya |

Kode yang sama dipakai kontrak Cakupan B (`ACC-DEC-219` butir 3), sehingga modul sumber kelak mengirim angka
yang sama.

**Validasi isian** — dinilai atas keadaan **akhir** akun sesudah permintaan diterapkan:

| # | Aturan | Kode | Titik |
|---:|---|---|---|
| 1 | Nilai di luar 1–9 | `400` | `POST`, `PUT` yang membawa `Tax` |
| 2 | Jenis Pajak terisi pada akun selain Aset dan Liabilitas | `400` | `POST`, `PUT` |
| 3 | Jenis Pajak terisi pada akun yang tidak menerima transaksi — termasuk `PUT` yang mematikan "menerima transaksi" tanpa mengosongkan Jenis Pajak | `400` | `POST`, `PUT` |
| 4 | Induk yang dipilih (tambah akun, atau pindah induk saat Ubah Akun) bertanda Jenis Pajak | `409` | `POST`, `PUT` |

Urutan di `CreateAsync`: aturan lama (dasar, badan hukum, kode, induk, induk bertransaksi, jenis, tingkat)
→ aturan 4 → aturan 1–3 → klasifikasi (lama). Di `UpdateAsync`: aturan lama sampai pemeriksaan "akun induk
tidak menerima transaksi" → aturan 4 bila induk berganti → aturan 1–3 → klasifikasi (lama).

**Mengapa aturan 4 menolak, bukan mengosongkan diam-diam.** Saat akun diberi anak, `JadikanIndukTanpaTransaksi`
otomatis mematikan "menerima transaksi" pada induk. Bila induk itu bertanda, tandanya menjadi melanggar aturan 3
tanpa ada yang memutuskan. Menolak memaksa PIC memindahkan tanda ke akun turunan secara sadar. Akun bertanda
yang sudah bertransaksi memang sudah tidak dapat diberi anak (aturan lama), sehingga aturan 4 hanya menggigit
akun bertanda yang belum bertransaksi.

**Mengubah lewat `PUT`.** Kelompok `Tax` yang dikirim mengganti Jenis Pajak; `taxType: null` di dalamnya berarti
kosongkan. Kelompok yang tidak dikirim membiarkan Jenis Pajak apa adanya — permintaan lama tetap aman (pola
`Classification`, bagian 26.8). Akun nonaktif dan akun yang sudah dipakai jurnal `Posted` boleh ditandai dan
diubah tandanya; tanda berlaku untuk semua periode, sama dengan klasifikasi (`ACC-DEC-169`).

**Balapan.** Penandaan induk dan penambahan anak yang terjadi bersamaan dapat sama-sama lolos. Risiko ini sama
dengan aturan lama "akun induk tidak menerima transaksi" yang juga dibaca dari keadaan tersimpan; tidak ditambah
kunci baru. Akibatnya terbatas: akun grup bertanda tidak punya baris jurnal sendiri, sehingga di rekap ia tampil
bernilai nol dan dapat dikosongkan tandanya.

### 30.7 Rekap Akun Pajak — cara menghitung (`ACC-DEC-215`, `224` butir 1–3, 7–8)

`s` = `StartDate`, `e` = `EndDate` periode terpilih; baris = baris jurnal `Posted` badan hukum itu
(`BarisDisahkan`), sama dengan Neraca Saldo dan Buku Besar.

| Nilai | Field | Aset | Liabilitas |
|---|---|---|---|
| Saldo Awal | `OpeningBalance` | Σ(debit − kredit) baris bertanggal sebelum `s` | Σ(kredit − debit) baris bertanggal sebelum `s` |
| Debit | `Debit` | Σ debit baris bertanggal `s`..`e` | sama |
| Kredit | `Credit` | Σ kredit baris bertanggal `s`..`e` | sama |
| Saldo Akhir | `ClosingBalance` | Saldo Awal + Debit − Kredit | Saldo Awal + Kredit − Debit |

Jenis jurnal `JT` tidak dikecualikan, sama dengan Neraca Saldo dan Buku Besar; jurnal penutup tidak pernah
menyentuh akun Aset atau Liabilitas pajak, sehingga hasilnya sama dengan Neraca.

**Kecocokan dengan Buku Besar** (`GET /general-ledger/movements/summary`, akun itu, `dateFrom = s`, `dateTo = e`):
`Debit` = `TotalDebit`, `Credit` = `TotalCredit` persis; untuk akun Aset `OpeningBalance`/`ClosingBalance` sama
persis; untuk akun Liabilitas sama dengan tanda terbalik, karena Buku Besar menulis saldo sebagai debit − kredit.

**Kelompok** (`ACC-DEC-224` butir 2):

1. Anggota: akun badan hukum itu yang `TaxType` terisi dan tidak dihapus.
2. Kunci kelompok = (`TaxType`, `AccountType`); urutan = nilai `TaxType` 1..9, lalu Aset sebelum Liabilitas.
3. Baris dalam kelompok urut kode akun ordinal; tidak ada hierarki induk.
4. `Subtotal` = jumlah keempat nilai baris dalam kelompok. Tidak ada total keseluruhan.
5. Akun tampil walau keempat nilainya nol (`224` butir 3), **kecuali** akun nonaktif yang keempat nilainya nol.
6. Kelompok tanpa baris tidak dikirim. `TaggedAccountCount` = jumlah akun bertanda (termasuk yang disembunyikan
   butir 5), supaya layar dapat membedakan "belum ada akun ditandai" (`0`) dari "semua akun bertanda nonaktif dan nol".

**Contoh.** Badan hukum dengan 1-1201 PPh 23 Dibayar Dimuka (Aset, PPh 23), 2-2001 Utang PPh 21 (Liabilitas,
PPh 21), 2-2003 Utang PPh 23 (Liabilitas, PPh 23) → tiga kelompok berurutan: "PPh 21 — Liabilitas" (2-2001),
"PPh 23 — Aset" (1-1201), "PPh 23 — Liabilitas" (2-2003).

Nilai rupiah dikirim tanpa pembulatan.

### 30.8 Hak akses (`ACC-DEC-216`)

| Tindakan | Hak | Tempat | Hasil bila tidak punya |
|---|---|---|---|
| Membuka rekap dan CSV | `GeneralLedger : Read` | `[AccessPermission("GeneralLedger", "Read")]` | `403` dari filter platform |
| Mengisi Jenis Pajak saat tambah akun | `ChartOfAccount : Create` | Atribut lama di `Create` | `403` |
| Mengubah atau mengosongkan Jenis Pajak | `ChartOfAccount : Update` | Atribut lama di `Update` | `403` |

Akses Role tidak berubah.

### 30.9 Pencatatan audit (`ACC-DEC-216` butir 3, `217`)

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `ChartOfAccount.TaxType` (**baru**) | `POST` yang membawa `Tax` terisi; `PUT` yang membawa `Tax` dan nilainya berubah; juga penolakannya | Berhasil: "Jenis pajak akun diubah. Akun {kode}: jenis pajak {lama atau kosong} -> {baru atau kosong}." Ditolak (`WarningAsync`): "{pesan galat} Ditolak: Akun {kode}: jenis pajak {lama} -> {baru}." | Saldo (pesan lewat `TanpaNominal`) |
| `ChartOfAccount.Create`, `ChartOfAccount.Update` (lama) | Tidak berubah | — | — |
| `FinancialStatement.TaxAccountSummary` (**baru**) | `GET tax-account-summary` berhasil atau gagal validasi | "Rekap akun pajak {periode} badan hukum {nama} berhasil diambil: {n} akun dalam {k} kelompok." Gagal: `WarningAsync` dengan pesan galatnya | Seluruh nominal, nama akun |
| `GeneralLedger.Export` (lama) | `GET tax-account-summary/export` | "Rekap akun pajak {periode} badan hukum {nama} diunduh: {n} baris." | Seluruh nominal dan isi berkas |

Isi wajib ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan.

### 30.10 CSV (`ACC-DEC-217`)

Format sama dengan CSV laporan lain lewat `AccLedgerCsv`: BOM UTF-8, pemisah `;`, koma desimal, sel berawalan
`=`, `+`, `-`, `@` dinetralkan. Nama berkas `rekap-akun-pajak_{periode}.csv`.

| Bagian | Isi |
|---|---|
| Kepala | Laporan "Rekap Akun Pajak"; Badan Hukum; Periode (nama dan rentang tanggal); Keterangan "Saldo menurut buku besar. Bukan SPT."; Diunduh |
| Kolom | Jenis Pajak; Jenis Akun; Kode Akun; Nama Akun; Status; Saldo Awal; Debit; Kredit; Saldo Akhir |
| Baris | Per akun, berurutan seperti layar; sesudah baris akun terakhir tiap kelompok, baris "Subtotal {Jenis Pajak} — {Jenis Akun}" |
| Tanpa akun bertanda | Kepala saja ditambah baris "Belum ada akun bertanda jenis pajak." |

### 30.11 Kode status

| Endpoint | Kode | Kapan | Contoh pesan |
|---|---|---|---|
| `GET tax-account-summary`, `/export` | `200` | Berhasil, termasuk tanpa akun bertanda | "Rekap akun pajak Juli 2027 berhasil diambil." |
| sama | `400` | Bentuk periode salah; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| sama | `403` | Tanpa `GeneralLedger : Read` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| sama | `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |
| `POST`/`PUT` Bagan Akun | `400` | `VAL-TAX-01`..`03` | "Jenis pajak hanya untuk akun Aset dan Liabilitas." |
| sama | `409` | `VAL-TAX-04` | "Akun 2-2001 bertanda jenis pajak PPh 21, sehingga tidak dapat diberi akun turunan. Kosongkan jenis pajaknya lebih dahulu." |

Bunyi lengkap: `contracts/validation-matrix.md` bagian 11.

### 30.12 Status model dan migration

| Tabel | Status | Kolom berubah | Index / unique | Perilaku hapus | Migration |
|---|---|---|---|---|---|
| `AccChartOfAccount` | **Diperbarui** | + `TaxType` `integer NULL`. Kolom lama tidak berubah | Tidak ada index baru; unique `(LegalEntityId, AccountCode)` tetap | Tidak berubah (`Restrict`) | `AddChartOfAccountTaxType` |

Rincian kolom: `erd/data-dictionary.md` bagian 25.

### 30.13 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddChartOfAccountTaxType` |
| Isi `Up` | Satu `AddColumn<int>` nullable `TaxType` pada `public."AccChartOfAccount"`; tanpa `defaultValue`, tanpa index |
| Isi `Down` | Satu `DropColumn` |
| Urutan | Sesudah migration terakhir yang sudah diterapkan; tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Kolom nullable tanpa default di PostgreSQL hanya mengubah katalog; aplikasi lama yang tidak mengenal kolom tetap berjalan |
| Pengisian data lama | **Tidak ada** — sengaja (`ACC-DEC-212` butir 2). Seluruh akun mulai tanpa Jenis Pajak |
| Langkah mundur | `Down` membuang kolom; tanda yang sempat diisi hilang, angka laporan lain tidak terpengaruh. Kode aplikasi dikembalikan bersama |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add` dan menerapkannya; izin **diberikan** Rizki 2 Desember 2026 lewat pertanyaan pilihan saat `plan-module-delivery` (`ACC-DEC-212` butir 4). Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November dan 1 Desember 2026). Migration yang terbentuk harus hanya berisi satu kolom ini |
| Urutan nyala | DLL baru tanpa kolom di database → `42703` di semua query Bagan Akun (pelajaran `BE-ACC-FIN-001-02`); migration diterapkan dulu, baru backend baru dinyalakan |

### 30.14 Data master awal

Tidak ada seed, dan Jenis Pajak **tidak** diisi otomatis (`ACC-DEC-212` butir 2). DB dev 2 Desember 2026 tidak
punya satu pun akun pajak, sehingga tidak ada usulan pengisian. Langkah operasional sesudah rilis, dikerjakan
PIC Pajak RS lewat form Perbarui Akun pada bagan akun resmi (impor `gl_coa`): menandai setiap akun utang pajak,
pajak dibayar dimuka, dan PPN. Sebelum itu, rekap terbuka dengan catatan "belum ada akun bertanda".

### 30.15 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel pemetaan jenis pajak → akun, atau layar Pengaturan Pajak | `ACC-DEC-212` (opsi pemetaan ditolak) |
| Master data jenis pajak | `ACC-DEC-213` butir 3 (daftar tetap) |
| Pewarisan Jenis Pajak dari induk; "nilai efektif" | `ACC-DEC-214` butir 2 |
| Jenis Pajak pada akun Beban (Beban PPh Badan, PPN tak dapat dikreditkan) | `ACC-DEC-214` butir 3 |
| Menebak Jenis Pajak dari nama atau kode akun; mengisi otomatis saat migration | `ACC-DEC-212` butir 2, `ACC-DEC-168` |
| Menolak jurnal ke akun pajak, atau ke akun pajak tanpa tanda | Penanda hanya untuk laporan |
| Total keseluruhan rekap | `ACC-DEC-224` butir 2 |
| Hierarki induk di rekap | Kelompok sudah per jenis; akun bertanda selalu menerima transaksi (daun) |
| Kolom kumulatif tahun berjalan, pembanding | `ACC-DEC-215` (opsi kumulatif ditolak) |
| Saringan Jenis Pajak di daftar Bagan Akun, kolom daftar baru | Tidak diputuskan; rincian akun dan rekap sudah menunjukkan tanda |
| Data transaksi pajak, DPP, tarif, setoran, NTPN, bukti potong, rekonsiliasi | Cakupan B, kartu `008-07` ⛔ (`ACC-DEC-218`..`223`) |
| Menyebut rekap sebagai SPT atau laporan pajak resmi; integrasi Coretax | `ACC-DEC-160` butir 1, 5; `217` |
| Mengubah `GetTrialBalanceAsync`, `GetMovementSummaryAsync`, atau laporan lain | Bagian 30.4 |
| Resource, Action, atau controller baru | `ACC-DEC-216` |
| Endpoint `PATCH {id}/tax-type` atau tombol di Rincian Akun | Aksi rincian master data hanya Kembali, Perbarui, Hapus (`AGENTS.md` frontend; alasan sama dengan bagian 26.14) |

### 30.16 Pengujian developer

Skenario `F80`..`F93` di `testing/acceptance-test-matrix.md` bagian 9, lewat API dan layar terhadap DB dev,
tanpa SQL tulis dan tanpa automated test (`ACC-DEC-081`). DB dev tidak punya akun pajak, sehingga skenario yang
menulis membutuhkan **izin Rizki** saat uji untuk membuat akun uji bertanda (contoh: grup Liabilitas baru
`2-2000 UJI Utang Pajak` dengan `2-2001 UJI Utang PPh 21`, dan satu akun Aset uji) serta satu jurnal `Posted`
yang menyentuhnya (pengaju dan penyetuju berbeda). Kode akun uji terpakai permanen; sesudah uji, akun uji
dinonaktifkan atau dikosongkan tandanya sesuai izin.

| Tanpa izin data uji | Dengan izin |
|---|---|
| `F89` (tanpa akun bertanda — keadaan DB dev sekarang, diuji **sebelum** akun uji ditandai), `F90` (periode), `F91` (hak), penolakan `F82`/`F83`/`F84` atas akun yang ada (permintaan ditolak, tidak menulis) | `F80`, `F81`, `F85`, `F86`, `F87`, `F88`; tanpa izin, `F87`/`F88` berstatus `SOURCE VERIFIED` |

## 31. Amendment 2 Desember 2026 — Kunci/Buka Grup COA per Periode (ACC-FIN-002) — **approved** Rizki (`GATE-DESAIN-1203`)

Dasar: `ACC-DEC-165` (grup = akun induk), `225`..`234` (approved Rizki 2 Desember 2026, `grill-me`), turunan teknis
`ACC-DEC-235` (disahkan `GATE-DESAIN-1203`, 3 Desember 2026). Source acuan: `rizkiG` `2f68ce14`, `RizkiV2` `de1874450`.
Arsitektur domain rumah sakit: `NOT_RUN` — kendali internal pembukuan Accounting atas master dan jurnal Accounting
sendiri; tidak melintasi bounded context, tidak menyentuh billing maupun keselamatan klinis. Modul sumber kejadian
tidak berubah apa pun (`ACC-DEC-230` butir 5).

**Ringkasnya:** dua tabel baru di folder `AccountingPeriod` — `AccAccountGroupLock` (kunci yang sedang berlaku,
satu baris per grup × periode) dan `AccAccountGroupLockHistory` (riwayat kunci/buka, hanya ditambah barisnya) —
satu enum baru `AccountGroupLockAction`, satu migration `AddAccountGroupLock` yang dibuat Rizki sendiri. Lima
endpoint baru di `AccountingPeriodController` yang ada, memakai hak periode yang ada (`Read`, `Close`, `Reopen`).
Satu berkas `partial` baru `AccAccountingPeriodService.AccountGroupLock.cs` memuat layanan kunci dan tiga method
`public static` yang dipanggil `AccJournalService` (Ajukan, Sahkan, sah dari kejadian, pembalikan) dan
`AccChartOfAccountService` (pindah induk). **Nol Resource/Action hak baru, nol controller baru, nol baris
`Program.cs`, nol `DbSet` baru.**

**Contoh ujung ke ujung.** 11 Desember 2026, Accounting Manager selesai merekonsiliasi rekening bank November.
Ia membuka Periode Akuntansi → baris November 2026 → Tindakan → **Kunci Grup Akun**, memilih grup 1-1000 Kas dan
Setara Kas, dan menekan Kunci. Dialog memberi tahu "1 jurnal dalam proses menyentuh grup ini: JU/2026/11/00007
(Disetujui)". Ia mengisi catatan "Rekonsiliasi bank November selesai" dan mengunci. Sistem menyimpan satu baris
kunci dan satu baris riwayat "Dikunci", lalu mencatat log "Grup 1-1000 Kas dan Setara Kas dikunci untuk periode
November 2026. Catatan: Rekonsiliasi bank November selesai." 12 Desember staf menekan Sahkan pada JU/2026/11/00007
(tanggal 28 November, debit 1-1003 BCA) dan ditolak `422`: "Baris ke-1: akun 1-1003 berada di grup 1-1000 Kas dan
Setara Kas yang terkunci untuk periode November 2026. Minta pemegang hak membuka kuncinya lebih dahulu." Kejadian
Finance bertanggal 27 November yang tiba hari itu dan mendebit 1-1004 menjadi `Gagal` dengan alasan yang sama.
Manager membuka kunci dengan alasan "Jurnal penerimaan 27–28 November tertinggal", staf mengesahkan jurnal dan
mencoba ulang kejadian, lalu Manager mengunci lagi.

### 31.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Kunci grup per periode dan riwayatnya | Accounting — `AccountingPeriod` | **Baru**: `AccAccountGroupLock`, `AccAccountGroupLockHistory` | — |
| Bagan akun dan pohonnya | Accounting — `MasterData/ChartOfAccount` | Dibaca: `ParentAccountId`, kode, nama, jenis, tingkat, status aktif; grup = akun yang punya turunan belum dihapus (`ACC-DEC-165`). `UpdateAsync` mendapat satu pemeriksaan pindah induk | Tidak — tanpa tabel grup (`ACC-DEC-165`) |
| Periode akuntansi | Accounting — `AccountingPeriod` | Dibaca: badan hukum, status, rentang, nama. Status periode **tidak** berubah karena kunci grup | Tidak |
| Jurnal dan barisnya | Accounting — `JournalManagement` | Dibaca: status, periode, akun baris; penjaga di Ajukan, Sahkan, sah dari kejadian, pembalikan | Tidak |
| Kejadian akuntansi | Accounting — `AccountingEvent` | Tidak diubah; penolakan penjaga menjadi `Gagal` lewat jalur yang ada | Tidak |
| Pengguna | Platform Identity | Dibaca: nama pelaku untuk tampilan (pola `AccBudgetService#AmbilNamaAktorAsync`) | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum | Tidak |

**Mengapa dua tabel, bukan satu.** `ACC-DEC-233` butir 6 meminta riwayat yang barisnya tidak pernah diubah. Tabel
kunci justru berubah (kunci dicabut saat dibuka), dan penjaga jurnal hanya perlu bertanya "grup mana yang sedang
terkunci untuk periode ini" lewat satu index. Memisahkan keduanya membuat riwayat murni ditambah, dan pertanyaan
penjaga murah.

**Mengapa di folder `AccountingPeriod`.** Kunci grup adalah penutupan sebagian sebuah periode (`ACC-DEC-233`),
dijaga hak periode, dan halamannya anak dari layar periode (`ACC-DEC-234`). Prefix `Acc` sudah terdaftar untuk
`AccountingManagement` di registry; folder `AccountingPeriod` sudah memuat `AccAccountingPeriod` dan
`AccPeriodClosingApproval`. Tidak ada pendaftaran registry baru.

### 31.2 Class diagram — kunci grup

```mermaid
classDiagram
    class AccountingPeriodController {
        <<Diperbarui>>
        +GetAccountGroupLocks(id)
        +GetAccountGroupLockHistory(id)
        +GetAccountGroupLockPendingJournals(id, accountId)
        +LockAccountGroup(id, request)
        +UnlockAccountGroup(id, accountId, request)
    }
    class AccAccountingPeriodService {
        <<Diperbarui, partial>>
        +GetAccountGroupLocksAsync(periodId)
        +GetAccountGroupLockHistoryAsync(periodId)
        +GetPendingJournalsAsync(periodId, accountId)
        +LockAccountGroupAsync(periodId, request, actor)
        +UnlockAccountGroupAsync(periodId, accountId, request, actor)
        +AlasanKunciGrupAsync(db, legalEntityId, periodId, kodeJenis, baris)$
        +AlasanPindahIndukTerkunciAsync(db, akun)$
        +KunciGrupBersamaAsync(db, legalEntityId)$
    }
    class AccAccountGroupLock {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +AccountingPeriodId Guid
        +AccountId Guid
        +LockedBy Guid
        +LockedAt DateTime
        +Note string?
    }
    class AccAccountGroupLockHistory {
        <<Baru>>
        +Id Guid
        +AccountGroupLockId Guid
        +LegalEntityId Guid
        +AccountingPeriodId Guid
        +AccountId Guid
        +Action AccountGroupLockAction
        +ActionBy Guid
        +ActionAt DateTime
        +Note string?
    }
    class AccountGroupLockAction {
        <<Baru, enum>>
        Locked = 1
        Unlocked = 2
    }
    class AccAccountingPeriod {
        <<Sudah ada>>
    }
    class AccChartOfAccount {
        <<Sudah ada>>
    }
    AccountingPeriodController --> AccAccountingPeriodService
    AccAccountingPeriodService --> AccAccountGroupLock
    AccAccountingPeriodService --> AccAccountGroupLockHistory
    AccAccountGroupLock --> AccAccountingPeriod
    AccAccountGroupLock --> AccChartOfAccount
    AccAccountGroupLockHistory --> AccAccountGroupLock
    AccAccountGroupLockHistory --> AccountGroupLockAction
```

### 31.3 Class diagram — penjaga di jalur lain

```mermaid
classDiagram
    class AccJournalService {
        <<Diperbarui>>
        +PostAsync(id, actor)
        +SahkanDariKejadianAsync(id, actor)
        +ReverseAsync(id, request, actor)
        -PeriksaSembilanSyaratAsync(jurnal)
    }
    class AccChartOfAccountService {
        <<Diperbarui>>
        +UpdateAsync(id, request, actor)
    }
    class AccAccountingEventService {
        <<Sudah ada, tidak diubah>>
    }
    class AccAccountingPeriodService {
        <<Diperbarui, partial>>
        +AlasanKunciGrupAsync(...)$
        +AlasanPindahIndukTerkunciAsync(...)$
        +KunciGrupBersamaAsync(...)$
    }
    AccJournalService ..> AccAccountingPeriodService : syarat 10, kunci bersama
    AccChartOfAccountService ..> AccAccountingPeriodService : pindah induk, kunci bersama
    AccAccountingEventService --> AccJournalService : SahkanDariKejadianAsync
```

`AccAccountingEventService` tidak disunting: penolakan dari `SahkanDariKejadianAsync` sudah melempar
`PemrosesanKejadianException` dan kejadian menjadi `Gagal` (baris 604–643).

### 31.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccAccountGroupLock` | Baru | `AccountingPeriod/Models/AccAccountGroupLock.cs` | Satu kunci yang sedang berlaku: grup × periode, siapa, kapan, catatan. Dibuka = ditandai `IsDelete = true` dengan `DeleteBy`/`DeleteDateTime` = pembuka | — | — |
| `AccAccountGroupLockHistory` | Baru | `AccountingPeriod/Models/AccAccountGroupLockHistory.cs` | Satu baris per tindakan Kunci atau Buka; tidak pernah diubah maupun dihapus | — | — |
| `AccountGroupLockAction` | Baru, enum | `AccountingPeriod/Enums/AccountGroupLockAction.cs` | `Locked = 1` ("Dikunci"), `Unlocked = 2` ("Dibuka"), `[Display(Name = ...)]` pola `PeriodClosingAction` | — | — |
| `AccAccountGroupLockConfiguration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/AccAccountGroupLockConfiguration.cs` | Tabel, FK `Restrict`, unique bersaring, index (bagian 31.11) — pola `AccPeriodClosingApprovalConfiguration` | — | — |
| `AccAccountGroupLockHistoryConfiguration` | Baru | `.../AccountingPeriod/AccAccountGroupLockHistoryConfiguration.cs` | Sama | — | — |
| `AccAccountingPeriodService` | Diperbarui — kata `partial` di deklarasi kelas | `AccountingPeriod/Services/AccAccountingPeriodService.cs` | `public class` → `public partial class`; isi lain tidak berubah | — | — |
| `AccAccountingPeriodService` | Diperbarui — berkas `partial` baru | `AccountingPeriod/Services/AccAccountingPeriodService.AccountGroupLock.cs` | Lima method layanan (bagian 31.6–31.8) dan tiga `public static`: `AlasanKunciGrupAsync` (syarat 10 jurnal), `AlasanPindahIndukTerkunciAsync` (pindah induk), `KunciGrupBersamaAsync` (kunci advisory bersama). Pembantu nama pelaku disalin dari pola `AccBudgetService` | `AccountingPeriodController`; static: `AccJournalService`, `AccChartOfAccountService` | Kunci dan Buka membuka transaksi sendiri; baca tidak |
| `AccountingPeriodController` | Diperbarui | `AccountingPeriod/Controllers/AccountingPeriodController.cs` | + lima action (bagian 31.9), log lewat `CatatAsync` yang ada | — | — |
| `AccountGroupLockDtos` (berkas) | Baru | `AccountingPeriod/DTOs/AccountGroupLockDtos.cs` | `AccountGroupLockOverviewResponse`, `AccountGroupLockRowResponse`, `AccountGroupLockAncestorResponse`, `AccountGroupLockHistoryResponse`, `AccountGroupLockPendingJournalResponse`, `LockAccountGroupRequest`, `UnlockAccountGroupRequest` — bentuk di `ACC-API-0.23` | — | — |
| `AccJournalService` | Diperbarui | `JournalManagement/Services/AccJournalService.cs` | `PeriksaSembilanSyaratAsync`: sesudah syarat 9 memanggil `AlasanKunciGrupAsync` (syarat 10) → `422`. `PostAsync` dan `SahkanDariKejadianAsync`: sebelum memeriksa syarat, membuka transaksi bila belum ada lalu `KunciGrupBersamaAsync`. `ReverseAsync`: sesudah baris pembalik/penyesuaian tersusun, sebelum disimpan, memanggil `AlasanKunciGrupAsync` | Controller jurnal, `AccAccountingEventService` | `PostAsync` kini membuka transaksi bila belum ada; `SahkanDariKejadianAsync` memakai transaksi kejadian yang sudah ada |
| `AccChartOfAccountService` | Diperbarui | `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | `UpdateAsync`, bila induk berganti: di dalam transaksi yang sudah dibuka untuk perubahan induk (baris 635), sesudah `KunciKlasifikasiAsync` → `KunciGrupBersamaAsync` → `AlasanPindahIndukTerkunciAsync` → `409` | `ChartOfAccountController` | Ikut transaksi yang ada |

**Mengapa `partial` pada layanan periode, bukan layanan baru.** Layanan baru butuh satu baris `AddScoped` di
`Program.cs`; menambah kode ke `Program.cs` dihindari bila ada layanan modul yang sudah terdaftar dan cocok. Pola
`static` yang menerima `ApplicationDbContext` sudah dipakai `AlasanPenolakanJenisJurnalAsync` di kelas yang sama,
sehingga `AccJournalService` dan `AccChartOfAccountService` tidak perlu menyuntikkan layanan lain.

**Mengapa tanpa `DbSet`.** Pola tabel Accounting terbaru (`AccBudget`, `AccBudgetLine`, `AccBudgetApproval`)
didaftarkan lewat konfigurasi (`ApplyConfigurationsFromAssembly`) dan dibaca lewat `_db.Set<T>()`, tanpa menyentuh
`ApplicationDbContext.cs`.

### 31.5 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/AccountingPeriod/
├── Controllers/
│   └── AccountingPeriodController.cs                    Diperbarui (+5 action)
├── DTOs/
│   └── AccountGroupLockDtos.cs                          Baru
├── Enums/
│   └── AccountGroupLockAction.cs                        Baru
├── Models/
│   ├── AccAccountGroupLock.cs                           Baru
│   └── AccAccountGroupLockHistory.cs                    Baru
└── Services/
    ├── AccAccountingPeriodService.cs                    Diperbarui (kata partial saja)
    └── AccAccountingPeriodService.AccountGroupLock.cs   Baru

Areas/Corporate/AccountingManagement/JournalManagement/Services/
└── AccJournalService.cs                                 Diperbarui (syarat 10, kunci bersama, pembalikan)

Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Services/
└── AccChartOfAccountService.cs                          Diperbarui (pindah induk)

Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/
├── AccAccountGroupLockConfiguration.cs                  Baru
└── AccAccountGroupLockHistoryConfiguration.cs           Baru

Migrations/
└── {timestamp}_AddAccountGroupLock.cs                   Baru — dibuat Rizki sendiri
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 31.6 Mengunci dan membuka (`ACC-DEC-226`, `227`, `231`, `233`, `235` butir 3–6)

**Kunci — `LockAccountGroupAsync(periodId, request, actor)`**

1. Penjaga badan hukum yang ada.
2. Muat periode (belum dihapus) → tidak ada: `404`.
3. Periode `Closed` → `409` (`VAL-LCK-06`).
4. Muat akun `request.AccountId` (belum dihapus) → tidak ada: `400`; badan hukum berbeda dari periode: `409`;
   tidak punya satu pun turunan belum dihapus: `400` (`VAL-LCK-03`..`05`). Status aktif grup **tidak** diperiksa
   (`ACC-DEC-235` butir 11).
5. Buka transaksi; ambil kunci advisory **eksklusif**
   `pg_advisory_xact_lock(hashtext('ACC_KUNCI_GRUP_{LegalEntityId}'))` (hanya pada Npgsql, pola
   `AlokasikanNomorJurnalAsync`).
6. Sudah ada kunci berlaku untuk grup dan periode itu → `409` (`VAL-LCK-07`).
7. Tambah `AccAccountGroupLock` (`LockedBy` = pelaku, `LockedAt` = sekarang UTC, `Note` dipangkas) dan
   `AccAccountGroupLockHistory` (`Action = Locked`, `Note` sama); simpan; commit. Pelanggaran unique bersaring
   (`23505`, dua permintaan lolos bersamaan pada penyedia tanpa kunci advisory) → `409` dengan pesan `VAL-LCK-07`.
8. Pesan berhasil: "Grup {kode} {nama} dikunci untuk periode {nama periode}." ditambah " Catatan: {catatan}." bila
   ada. Respons = baris grup itu (`AccountGroupLockRowResponse`).

**Buka — `UnlockAccountGroupAsync(periodId, accountId, request, actor)`**

1. Penjaga badan hukum; `Reason` dipangkas wajib 1–500 karakter → `400` (`VAL-LCK-09`).
2. Periode tidak ada → `404`; `Closed` → `409`.
3. Akun tidak ada pada badan hukum periode → `404`.
4. Buka transaksi; muat kunci berlaku grup × periode → tidak ada: `409` (`VAL-LCK-10`).
5. Tandai kunci `IsDelete = true`, `DeleteBy` = pelaku, `DeleteDateTime` = sekarang; tambah riwayat
   (`Action = Unlocked`, `Note` = alasan); simpan; commit. Membuka tidak memakai kunci advisory: membuka hanya
   melonggarkan, sehingga balapan dengan Sahkan tidak pernah meloloskan jurnal yang seharusnya ditolak.
6. Pesan: "Kunci grup {kode} {nama} periode {nama periode} dibuka. Alasan: {alasan}." Bila leluhurnya masih
   terkunci untuk periode itu, ditambah " Akun turunannya masih terkunci oleh grup {kode leluhur} {nama leluhur}."
   (`ACC-DEC-231` butir 4).

**Contoh:** November 2026 terkunci 1-0000 Aset dan 1-1000 Kas. Buka 1-1000 dengan alasan "Koreksi biaya admin
bank" → `200`, pesan "… dibuka. Alasan: Koreksi biaya admin bank. Akun turunannya masih terkunci oleh grup 1-0000
Aset." Jurnal ke 1-1003 bertanggal November tetap ditolak, kini dengan grup 1-0000 di pesannya.

**Kunci periode tidak tersentuh.** Membuka kembali periode dari `Closed` ke `SoftClosed` tidak menghapus kunci
grup (`ACC-DEC-235` butir 3). Kunci boleh dipasang pada periode yang sudah dibangkitkan tetapi belum berjalan
(butir 4).

### 31.7 Penjaga jurnal — syarat 10 (`ACC-DEC-228`..`232`, `235` butir 1–2, 7)

**`AlasanKunciGrupAsync(db, legalEntityId, accountingPeriodId, kodeJenisJurnal, baris, ct)`**, `baris` =
daftar (nomor baris, `AccountId`) urut nomor baris. Mengembalikan pesan penolakan atau `null`.

1. Kode jenis `JT` → `null` (`ACC-DEC-228` butir 2).
2. Muat kunci berlaku periode itu (`AccountId` saja, lewat unique index). Kosong → `null`. Inilah jalur biasa
   ketika tidak ada yang mengunci: satu query kecil, tanpa memuat pohon.
3. Muat peta akun badan hukum (`Id`, `ParentAccountId`, `AccountCode`, `AccountName`; termasuk akun nonaktif,
   tanpa yang dihapus) dalam satu query `AsNoTracking`.
4. Untuk setiap baris, telusuri leluhur akunnya ke atas menurut `ParentAccountId` **saat ini** (`ACC-DEC-232`
   butir 1), dengan pagar tingkat maksimum seperti `PeriksaIndukAsync`. Leluhur **terdekat** yang terkunci menjadi
   alasan (`ACC-DEC-235` butir 12). Baris pertama yang terkena menghentikan pemeriksaan.
5. Pesan: "Baris ke-{n}: akun {kode akun} berada di grup {kode grup} {nama grup} yang terkunci untuk periode
   {nama periode}. Minta pemegang hak membuka kuncinya lebih dahulu."

**Di mana dipanggil:**

| Jalur | Tempat | Kode | Akibat |
|---|---|---|---|
| Ajukan (`SubmitAsync`) | `PeriksaSembilanSyaratAsync`, sesudah syarat 9 | `422` | Jurnal tetap Draft/Ditolak |
| Sahkan (`PostAsync`) | Sama | `422` | Jurnal tetap Disetujui (tertahan, `ACC-DEC-229` butir 3) |
| Sah dari kejadian (`SahkanDariKejadianAsync`) | Sama | `422` → `PemrosesanKejadianException` | Transaksi kejadian dibatalkan, kejadian `Gagal` dengan pesan itu (`ACC-DEC-230`) |
| Pembalikan/penyesuaian (`ReverseAsync`) | Sesudah baris tersusun, sebelum simpan; periode = periode tanggal pembalikan | `422` | Tidak ada jurnal pembalik yang dibuat |
| Jurnal berulang, jurnal penutup tahun | Lahir Draft lewat `CreateAsync`; terjaring saat Ajukan/Sahkan | — | Pembuatan draft tidak ditolak (`ACC-DEC-229` butir 1); `JT` lolos |
| Simpan/sunting Draft (`CreateAsync`, `UpdateAsync`), Setujui (`ApproveAsync`) | **Tidak** dipanggil | — | `ACC-DEC-229` butir 1, 5 |

Kode `422` dipilih sama dengan syarat 9 (`ACC-DEC-235` butir 2): keduanya berarti "isian benar, tetapi keadaan
pembukuan saat ini tidak menerima jurnal ini".

**Urutan pada kejadian.** `TentukanTanggalAkuntansiAsync` tidak disunting: tanggal ditentukan dulu menurut status
periode (boleh bergeser ke periode terbuka berikutnya, `ACC-DEC-047`), lalu syarat 10 memeriksa periode
hasilnya. Kunci grup tidak pernah menggeser tanggal (`ACC-DEC-230` butir 2).

**Bersamaan dengan Kunci (`ACC-DEC-235` butir 7).** `PostAsync` dan `SahkanDariKejadianAsync` memanggil
`KunciGrupBersamaAsync` — `pg_advisory_xact_lock_shared(hashtext('ACC_KUNCI_GRUP_{LegalEntityId}'))` — di dalam
transaksi **sebelum** syarat diperiksa, dan memegangnya sampai jurnal tersimpan. Kunci mengambil versi eksklusif
dari kunci yang sama. Akibatnya:

| Urutan kejadian | Hasil |
|---|---|
| Sahkan memegang kunci bersama lebih dulu | Kunci menunggu sampai jurnal tersimpan; jurnal sah **sebelum** kunci ada — benar |
| Kunci memegang kunci eksklusif lebih dulu | Sahkan menunggu, lalu membaca kunci yang sudah tersimpan dan menolak — benar |
| Dua Sahkan bersamaan | Kunci bersama tidak saling menunggu; tidak ada perlambatan antar-pengesahan |

`PostAsync` saat ini menyimpan tanpa transaksi eksplisit; ia kini membuka transaksi bila belum ada (pola
`_db.Database.CurrentTransaction is null`). `SahkanDariKejadianAsync` dipanggil di dalam transaksi kejadian, jadi
memakai transaksi itu. `SubmitAsync` dan `ReverseAsync` tidak perlu kunci bersama: jurnal yang lolos di sana tetap
diperiksa ulang saat Sahkan. Pada penyedia selain Npgsql kunci advisory dilewati, pola yang sama dengan nomor
jurnal.

### 31.8 Pindah induk dan peringatan jurnal dalam proses (`ACC-DEC-229` butir 4, `232`, `235` butir 10)

**`AlasanPindahIndukTerkunciAsync(db, akun, ct)`** dipanggil `UpdateAsync` Bagan Akun hanya bila induk berganti:

1. Kumpulkan leluhur akun menurut induk **lama** (keadaan tersimpan), tanpa akun itu sendiri — kunci milik akun itu
   ikut pindah bersamanya.
2. Cari kunci berlaku pada leluhur itu yang periodenya **bukan** `Closed` (`ACC-DEC-232` butir 5).
3. Ada → `409`: "Akun {kode} masih terkunci oleh grup {kode grup} {nama grup} untuk periode {nama periode}. Buka
   kuncinya lebih dahulu." Bila lebih dari satu, disebut leluhur terdekat dan periode paling awal.
4. Memindah **masuk** ke bawah grup terkunci, dan menambah akun baru di bawahnya, tidak diperiksa: akunnya otomatis
   ikut terkunci karena penjaga membaca pohon terkini (`ACC-DEC-232` butir 3–4).

**`GetPendingJournalsAsync(periodId, accountId)`** untuk dialog Kunci: jurnal belum dihapus pada periode itu
dengan status Draft, Menunggu Persetujuan, Disetujui, **atau Ditolak**, yang punya sekurang-kurangnya satu baris
pada turunan grup. Jurnal Ditolak ikut dihitung karena juga akan tertolak saat diajukan ulang (`ACC-DEC-235`
butir 10). Mengembalikan jumlah per status, total, dan paling banyak lima nomor jurnal sebagai contoh,
urut tanggal akuntansi. Peringatan **tidak** menghalangi Kunci.

**Contoh:** grup 1-1000 November 2026 → `{ draftCount: 0, pendingApprovalCount: 0, approvedCount: 1,
rejectedCount: 0, totalCount: 1, sampleJournalNumbers: ["JU/2026/11/00007"] }` → dialog: "1 jurnal dalam proses
menyentuh grup ini dan akan tertahan saat diajukan atau disahkan: JU/2026/11/00007."

### 31.9 Hak akses (`ACC-DEC-233`)

| Endpoint | Hak | `AccessAction` (pola atribut yang ada di controller ini) | Tanpa hak |
|---|---|---|---|
| `GET {id}/account-group-locks` | `AccountingPeriod : Read` | `("Read", "Read Accounting Period", Description = "Melihat kunci grup akun periode", AccessType = AccessTypes.Read, SortOrder = 1)` | `403` |
| `GET {id}/account-group-locks/history` | `AccountingPeriod : Read` | Sama, Description "Melihat riwayat kunci grup akun" | `403` |
| `GET {id}/account-group-locks/{accountId}/pending-journals` | `AccountingPeriod : Read` | Sama, Description "Melihat jurnal dalam proses pada grup akun" | `403` |
| `POST {id}/account-group-locks` | `AccountingPeriod : Close` | `("Close", "Close Accounting Period", Description = "Mengunci grup akun untuk periode", AccessType = AccessTypes.Update, SortOrder = 3)` | `403` |
| `POST {id}/account-group-locks/{accountId}/unlock` | `AccountingPeriod : Reopen` | `("Reopen", "Reopen Accounting Period", Description = "Membuka kunci grup akun untuk periode", AccessType = AccessTypes.Update, SortOrder = 4)` | `403` |

Nama dan `AccessType` aksi persis sama dengan aksi lama di controller ini, sehingga Akses Role tidak bertambah
butir. Akses Role tidak berubah.

### 31.10 Pencatatan audit (`ACC-DEC-233` butir 6, `235` butir 8)

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `AccountingPeriod.LockAccountGroup` (**baru**) | `POST account-group-locks`, berhasil (`InfoAsync`) atau ditolak (`WarningAsync`) | Berhasil: pesan bagian 31.6 (kode dan nama grup, nama periode, catatan). Ditolak: pesan galat | — |
| `AccountingPeriod.UnlockAccountGroup` (**baru**) | `POST …/unlock`, berhasil atau ditolak | Berhasil: kode dan nama grup, periode, alasan (+ leluhur yang masih mengunci). Ditolak: pesan galat | — |
| Log jurnal dan Bagan Akun yang ada | Penolakan syarat 10 dan pindah induk | Pesan galatnya, lewat log lama controller jurnal dan `ChartOfAccount.Update` | Tidak berubah |
| GET kunci, riwayat, jurnal dalam proses | **Tidak dicatat** — pola GET periode yang ada | — | — |

Isi wajib ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan. Tabel riwayat adalah
data bisnis untuk layar; log adalah jejak teknis. Keduanya ditulis.

### 31.11 Status model dan migration

| Tabel | Status | Kolom | Index / unique | Perilaku hapus | Migration |
|---|---|---|---|---|---|
| `AccAccountGroupLock` | **Baru** | `Id`, `LegalEntityId`, `AccountingPeriodId`, `AccountId`, `LockedBy`, `LockedAt`, `Note` + `IdentityModel` | Unique `(AccountingPeriodId, AccountId)` bersaring `"IsDelete" = false`; index `AccountId`; index `LegalEntityId` | FK periode, akun, badan hukum `Restrict` | `AddAccountGroupLock` |
| `AccAccountGroupLockHistory` | **Baru** | `Id`, `AccountGroupLockId`, `LegalEntityId`, `AccountingPeriodId`, `AccountId`, `Action`, `ActionBy`, `ActionAt`, `Note` + `IdentityModel` | Index `(AccountingPeriodId, ActionAt)`; index `AccountGroupLockId`; index `ActionBy` | FK kunci, periode, akun, badan hukum `Restrict` | `AddAccountGroupLock` |
| `AccChartOfAccount`, `AccAccountingPeriod`, `AccJournal`, `AccJournalLine`, `AccAccountingEvent` | Sudah ada | Tidak berubah | Tidak berubah | Tidak berubah | — |

Rincian kolom: `erd/data-dictionary.md` bagian 26.

### 31.12 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddAccountGroupLock` |
| Isi `Up` | Dua `CreateTable` (`AccAccountGroupLock`, `AccAccountGroupLockHistory`) beserta FK `Restrict` dan index bagian 31.11. Tidak ada perubahan pada tabel lama |
| Isi `Down` | Dua `DropTable`, riwayat dulu |
| Urutan | Sesudah migration terakhir yang sudah diterapkan (`AddChartOfAccountTaxType`); tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Tabel baru kosong; aplikasi lama tidak membacanya |
| Pengisian data lama | **Tidak ada.** Tabel kosong = tidak ada grup terkunci = perilaku hari ini |
| Langkah mundur | `Down` membuang kedua tabel; kunci dan riwayat yang sempat dibuat hilang, jurnal dan saldo tidak terpengaruh. Kode aplikasi dikembalikan bersama — DLL baru tanpa tabel membuat **setiap** Ajukan/Sahkan gagal `42P01` begitu syarat 10 membaca tabel kunci |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add` dan menerapkannya; izin **diberikan** Rizki 3 Desember 2026 lewat pertanyaan pilihan saat `plan-module-delivery` (`ACC-DEC-225`). Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November dan 1 Desember 2026). Migration yang terbentuk harus hanya berisi dua `CreateTable` ini |
| Urutan nyala | Migration diterapkan dulu, baru backend baru dinyalakan — karena syarat 10 ada di jalur setiap pengesahan jurnal |

### 31.13 Data master awal

Tidak ada. Tabel kunci dan riwayat mulai kosong, dan tidak ada grup yang dikunci otomatis (kunci otomatis
terjadwal di luar scope, `ACC-DEC-225`). Langkah operasional sesudah rilis: Accounting Manager mulai mengunci
grup yang selesai direkonsiliasi, per bulan, dari halaman periode.

### 31.14 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel grup atau daftar anggota grup yang dibekukan | `ACC-DEC-165`, `232` butir 1 |
| Kunci akun penerima transaksi tunggal | `ACC-DEC-227` |
| Kunci "sampai dengan periode" atau rentang tanggal | `ACC-DEC-226` |
| Pengecualian `JP`/`JB` seperti Tutup Sementara | `ACC-DEC-228` (opsi ditolak) |
| Pemeriksaan kunci saat Simpan Draft atau Setujui | `ACC-DEC-229` butir 1, 5 |
| Kunci yang dihalangi jurnal dalam proses | `ACC-DEC-229` butir 4 — peringatan saja |
| Menggeser tanggal kejadian karena kunci grup; status kejadian baru | `ACC-DEC-230` |
| Penolakan kunci anak karena leluhur sudah terkunci; memecah kunci induk ke grup anak | `ACC-DEC-231` (opsi ditolak) |
| Hak atau Resource baru (`LockAccountGroup`), persetujuan empat mata untuk Buka | `ACC-DEC-233` |
| Menu baru, matriks setahun, kunci beberapa bulan sekaligus | `ACC-DEC-234` |
| Kunci otomatis terjadwal | `ACC-DEC-225` |
| Lencana kunci di Bagan Akun, peringatan di form jurnal sebelum Ajukan | Di luar scope pass (`00-interview-decisions.md`, tabel *Di luar scope*) |
| `AvailableActions` per grup dari backend berbasis hak | Layar periode yang ada membaca hak lewat `usePermission`; backend tetap menolak `403`. Respons hanya membawa `CanChangeLocks` berbasis status periode (`ACC-DEC-235` butir 13) |
| Salinan kode/nama grup di riwayat | Kode grup jarang berubah dan tidak dibekukan jurnal (grup tidak menerima transaksi); riwayat menampilkan kode dan nama terkini |
| Layanan baru dan baris `Program.cs`; `DbSet` baru | Bagian 31.4 |
| Mengubah `AccAccountingEventService`, `TentukanTanggalAkuntansiAsync`, atau status periode | Bagian 31.3, 31.7 |

### 31.15 Pengujian developer

Skenario `F94`..`F110` di `testing/acceptance-test-matrix.md` bagian 10, lewat API dan layar terhadap DB dev,
tanpa SQL tulis dan tanpa automated test (`ACC-DEC-081`). Mengunci di DB dev menambah baris riwayat permanen
(tidak dapat dihapus lewat API), sehingga **setiap** skenario yang mengunci membutuhkan **izin Rizki** saat uji.
Usulan agar data asli tidak terganggu: kunci dipasang pada periode yang belum dipakai (mis. 2031-01, `Open`) atau
pada grup uji yang sudah nonaktif (1-5000 UJI COA Grup), lalu dibuka lagi di akhir. Skenario yang butuh jurnal
memakai Draft uji yang dihapus sesudahnya; yang butuh jurnal `Posted` baru, jurnal `JT`, atau kejadian modul lain
berstatus `SOURCE VERIFIED` bila izin tidak diberikan. DB dev tidak punya periode `Closed`, sehingga penolakan
periode `Closed` dan pindah induk pada kunci periode `Closed` berstatus `SOURCE VERIFIED`.

## 32. Amendment 3 Desember 2026 — Pusat Biaya/Pusat Laba dan Alokasi Biaya (ACC-FIN-003) — **approved** Rizki (`GATE-DESAIN-1203B`)

Dasar: `ACC-DEC-236`..`254` (approved Rizki 3 Desember 2026, `grill-me`), turunan teknis `ACC-DEC-255` dan
`256` (disahkan `GATE-DESAIN-1203B`, 3 Desember 2026). Source acuan: `rizkiG` `cf0882ac`, `RizkiV2` `40272c45c`. Arsitektur
domain rumah sakit: `NOT_RUN` — pelaporan manajemen dan pembebanan internal di dalam pembukuan Accounting sendiri;
tidak mengubah tarif, tagihan, klaim, maupun keselamatan klinis, dan tidak menyentuh modul sumber kejadian
(`ACC-DEC-236` butir b). `MstCostCenter` milik HR Master Data hanya **dibaca** (`ACC-DEC-236` butir a).

**Ringkasnya:** folder subdomain baru `CostAllocation/` berisi tujuh tabel baru — klasifikasi unit, peta akun
pendapatan, aturan alokasi beserta tujuannya, pengaturan dua akun alokasi, dan jejak setiap jurnal alokasi —
satu controller baru `CostAllocationController` (modul akses baru `ACCOUNTING_COST_ALLOCATION`, Resource
`CostAllocation`: `Read`, `Update`, `Generate`), satu layanan baru `AccCostAllocationService` (satu baris
`AddScoped` di blok Accounting `Program.cs`, `ACC-DEC-256`), dan satu migration `AddCostAllocation` yang dibuat
Rizki sendiri. Jenis jurnal baru `JA` diisi lewat seeder jenis jurnal yang ada. Laporan Laba Rugi per Unit menjadi
berkas `partial` baru `AccGeneralLedgerService.UnitIncomeStatement.cs` dengan tiga endpoint di
`GeneralLedgerController`. Jalur lama yang disentuh: `AccJournalService` (syarat 11 dan perlakuan `JA`),
`AccAccountingPeriodService` (aturan periode `JA`), `AccPeriodClosingService` (dua peringatan),
`AccPostingRuleService` dan `AccRecurringJournalService` (penolakan saat simpan), `AccountingMasterDataSeeder`
(+`JA`), dan `LedgerSourceKind` (+`CostAllocation`).

**Contoh ujung ke ujung.** November 2026. Pengaturan sudah ada sejak awal bulan: LDR-01 Laundry dan IT-01 IT
diklasifikasi Unit Penunjang; RI-01 Rawat Inap, IGD-01 IGD, OK-01 Kamar Operasi, dan RAD-01 Radiologi Pusat Laba;
4-1200 Pendapatan Radiologi dipetakan ke RAD-01; aturan Laundry (satuan "kg cucian": RI-01 1.200, IGD-01 500,
OK-01 300) dan aturan IT (satuan "perangkat": RI-01 7, IGD-01 5, RAD-01 3); akun alokasi 6-9200 Alokasi Biaya
Keluar dan 6-9100 Beban Alokasi Masuk. 6 Desember staf akuntansi membuka **Alokasi Biaya**, memilih November 2026,
dan membaca simulasi: kolam Laundry Rp 20.000.000 (Gaji 12 jt, Listrik 5 jt, Bahan Kimia 3 jt dari jurnal Sah) →
RI-01 Rp 12.000.000, IGD-01 Rp 5.000.000, OK-01 Rp 3.000.000; kolam IT Rp 30.000.000 → RI-01 Rp 14.000.000,
IGD-01 Rp 10.000.000, RAD-01 Rp 6.000.000; peringatan "1 unit belum diklasifikasi: HD-01 Hemodialisa, beban
Rp 8.000.000". Ia menekan **Buat Jurnal Alokasi** → JA/2026/11/00001 lahir **Menunggu Persetujuan** dengan delapan
baris (dua kredit 6-9200 di LDR-01 dan IT-01, enam debit 6-9100), tanggal akuntansi 30 November 2026; jejak angka
dasar dan porsinya tersimpan. Accounting Manager menyetujui dan mengesahkannya dari layar Jurnal. Direksi membuka
**Laba Rugi per Unit** November: Rawat Inap Laba Sebelum Alokasi Rp 120 jt, Alokasi −Rp 26 jt, Laba Sesudah
Rp 94 jt; Laundry dan IT Sesudah Alokasi Rp 0; total sama dengan Laba Rugi November. 8 Desember masuk `JP`
+Rp 2.000.000 beban Laundry November; daftar periksa November menampilkan peringatan "Alokasi usang — LDR-01
Laundry: tersimpan Rp 20.000.000, terkini Rp 22.000.000". Staf menekan **Alokasi Ulang** dengan alasan → `JB`
pembalik JA-00001 lahir Menunggu Persetujuan; sesudah `JB` Sah, JA-00001 berstatus Digantikan dan staf membuat
JA/2026/11/00002 dari kolam terkini.

### 32.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Unit biaya (pusat biaya) | HR Master Data — `MstCostCenter` | Dibaca: `Id`, `LegalEntityId`, `CostCenterCode`, `CostCenterName`, `IsActive`. Tidak ada kolom yang ditambah | **Tidak** — `ACC-DEC-236` butir a |
| Klasifikasi Pusat Laba / Unit Penunjang | Accounting — `CostAllocation` | **Baru**: `AccCostCenterClassification` | — |
| Peta akun pendapatan → pusat laba | Accounting — `CostAllocation` | **Baru**: `AccRevenueAccountMapping` | — |
| Aturan alokasi dan angka dasarnya | Accounting — `CostAllocation` | **Baru**: `AccCostAllocationRule`, `AccCostAllocationRuleTarget` | — |
| Dua akun alokasi per badan hukum | Accounting — `CostAllocation` | **Baru**: `AccCostAllocationSetting` | Tidak — kolom `AccAccountingConfiguration` sengaja tidak dipakai (bagian 32.8) |
| Jejak setiap jurnal alokasi | Accounting — `CostAllocation` | **Baru**: `AccCostAllocationRun`, `AccCostAllocationRunLine` | — |
| Jurnal dan barisnya | Accounting — `JournalManagement` | Jurnal `JA` dibuat lewat `CreateAsync` + `SubmitAsync` yang ada; pembalik lewat `ReverseAsync` yang ada; syarat 11 baru | Tidak |
| Jenis jurnal | Accounting — `MasterData/JournalType` | + satu baris global `JA` lewat seeder yang ada | Tidak |
| Bagan akun | Accounting — `MasterData/ChartOfAccount` | Dibaca: jenis, induk, penerima transaksi, aktif, control account | Tidak |
| Periode akuntansi | Accounting — `AccountingPeriod` | Dibaca; aturan jenis jurnal per status bertambah `JA`; daftar periksa bertambah dua peringatan | Tidak |
| Aturan posting, template berulang | Accounting — `MasterData/PostingRule`, `RecurringJournal` | Penolakan baru saat disimpan | Tidak |
| Kejadian modul lain | Accounting — `AccountingEvent` | Tidak diubah. Unit pada jurnal kejadian tetap disalin dari aturan posting; laporan per unit menutup celahnya lewat peta akun | Tidak |
| Pengguna | Platform Identity | Dibaca: nama pelaku | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum | Tidak |

**Mengapa folder subdomain sendiri.** Kemampuan ini punya Resource hak sendiri (`ACC-DEC-249`), tabelnya tidak
dimiliki subdomain lain, dan `Budget/` (ACC-FIN-013) sudah menjadi preseden folder subdomain sejajar
`JournalManagement/`. Prefix `Acc` sudah terdaftar untuk `AccountingManagement`; folder baru di bawahnya tercakup
baris itu, sama seperti `Budget/`. Tidak ada pendaftaran registry baru.

### 32.2 Class diagram — pengaturan

```mermaid
classDiagram
    class CostAllocationController {
        <<Baru>>
        +GetCostCenters(legalEntityId)
        +SetClassification(costCenterId, request)
        +GetRevenueAccountMappings(legalEntityId)
        +SetRevenueAccountMapping(accountId, request)
        +GetRules(legalEntityId)
        +GetRule(id)
        +CreateRule(request)
        +UpdateRule(id, request)
        +SetRuleStatus(id, request)
        +DeleteRule(id)
        +GetSetting(legalEntityId)
        +SaveSetting(request)
    }
    class AccCostAllocationService {
        <<Baru>>
        +IdAkunAlokasiAsync(db, legalEntityId)$
    }
    class AccCostCenterClassification {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +CostCenterId Guid
        +Classification CostCenterClassification
    }
    class AccRevenueAccountMapping {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +AccountId Guid
        +CostCenterId Guid
    }
    class AccCostAllocationRule {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +SourceCostCenterId Guid
        +BasisUnitName string
        +Description string?
        +IsActive bool
    }
    class AccCostAllocationRuleTarget {
        <<Baru>>
        +Id Guid
        +RuleId Guid
        +TargetCostCenterId Guid
        +BasisValue decimal
    }
    class AccCostAllocationSetting {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +AllocationOutAccountId Guid
        +AllocationInAccountId Guid
    }
    class CostCenterClassification {
        <<Baru, enum>>
        ProfitCenter = 1
        SupportUnit = 2
    }
    class MstCostCenter {
        <<Sudah ada, milik HR>>
    }
    class AccChartOfAccount {
        <<Sudah ada>>
    }
    CostAllocationController --> AccCostAllocationService
    AccCostAllocationService --> AccCostCenterClassification
    AccCostAllocationService --> AccRevenueAccountMapping
    AccCostAllocationService --> AccCostAllocationRule
    AccCostAllocationService --> AccCostAllocationSetting
    AccCostAllocationRule "1" --> "1..*" AccCostAllocationRuleTarget
    AccCostCenterClassification --> MstCostCenter
    AccCostCenterClassification --> CostCenterClassification
    AccRevenueAccountMapping --> AccChartOfAccount
    AccRevenueAccountMapping --> MstCostCenter
    AccCostAllocationRule --> MstCostCenter : sumber
    AccCostAllocationRuleTarget --> MstCostCenter : tujuan
    AccCostAllocationSetting --> AccChartOfAccount : dua akun
```

### 32.3 Class diagram — proses dan laporan

```mermaid
classDiagram
    class CostAllocationController {
        <<Baru>>
        +GetSimulation(legalEntityId, periodCode)
        +Generate(request)
        +GetRuns(legalEntityId, fiscalYear)
        +GetRun(id)
        +Reallocate(id, request)
    }
    class AccCostAllocationService {
        <<Baru, partial .Run.cs>>
        +GetSimulationAsync(legalEntityId, periodCode)
        +GenerateAsync(request, actor)
        +GetRunsAsync(legalEntityId, fiscalYear)
        +GetRunAsync(id)
        +ReallocateAsync(id, request, actor)
        +HitungKolamAsync(db, legalEntityId, periode, idUnit)$
        +KeadaanAlokasiPeriodeAsync(db, legalEntityId, periode)$
    }
    class AccCostAllocationRun {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +AccountingPeriodId Guid
        +JournalId Guid
        +RuleCount int
        +TotalAmount decimal
    }
    class AccCostAllocationRunLine {
        <<Baru>>
        +Id Guid
        +RunId Guid
        +RuleId Guid
        +SourceCostCenterId Guid
        +BasisUnitName string
        +PoolAmount decimal
        +TotalBasisValue decimal
        +TargetCostCenterId Guid
        +BasisValue decimal
        +Proportion decimal
        +Amount decimal
        +LineOrder int
    }
    class AccJournalService {
        <<Diperbarui>>
        +CreateAsync(request, actor)
        +SubmitAsync(id, actor)
        +ReverseAsync(id, request, actor)
    }
    class AccJournal {
        <<Sudah ada>>
    }
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetUnitIncomeStatement(query)
        +GetUnitIncomeStatementDetail(query)
        +ExportUnitIncomeStatement(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial .UnitIncomeStatement.cs>>
        +GetUnitIncomeStatementAsync(query)
        +GetUnitIncomeStatementDetailAsync(query)
        +BuildUnitIncomeStatementCsvAsync(query)
    }
    CostAllocationController --> AccCostAllocationService
    AccCostAllocationService --> AccJournalService : buat JA, balik JA
    AccCostAllocationService --> AccCostAllocationRun
    AccCostAllocationRun "1" --> "1..*" AccCostAllocationRunLine
    AccCostAllocationRun --> AccJournal : JournalId
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService ..> AccCostAllocationService : baca klasifikasi, peta, akun alokasi
```

### 32.4 Class diagram — penjaga di jalur lain

```mermaid
classDiagram
    class AccJournalService {
        <<Diperbarui>>
        -PeriksaSembilanSyaratAsync(jurnal)
        +CreateManualAsync(request, actor)
        +UpdateAsync(id, request, actor)
        +SubmitAsync(id, actor)
        +DeleteAsync(id, actor)
        +ReverseAsync(id, request, actor)
        -TindakanTersedia(...)
    }
    class AccAccountingPeriodService {
        <<Diperbarui>>
        +AlasanPenolakanJenisJurnal(status, nama, kode)$
        +JenisJurnalYangDiterima(status)$
    }
    class AccPeriodClosingService {
        <<Diperbarui>>
        +GetChecklistAsync(periodId)
    }
    class AccPostingRuleService {
        <<Diperbarui>>
    }
    class AccRecurringJournalService {
        <<Diperbarui>>
    }
    class AccountingMasterDataSeeder {
        <<Diperbarui>>
    }
    class LedgerSourceKind {
        <<Diperbarui, enum>>
        CostAllocation = 6
    }
    class AccCostAllocationService {
        <<Baru>>
        +IdAkunAlokasiAsync(db, legalEntityId)$
        +KeadaanAlokasiPeriodeAsync(db, legalEntityId, periode)$
    }
    AccJournalService ..> AccCostAllocationService : syarat 11
    AccPeriodClosingService ..> AccCostAllocationService : dua peringatan
    AccPostingRuleService ..> AccCostAllocationService : tolak akun alokasi
```

`AccAccountingEventService` tidak disunting: jurnal kejadian yang menyentuh akun alokasi tertolak syarat 11 di
`SahkanDariKejadianAsync`, dan kejadian menjadi `Gagal` lewat jalur yang ada. Dalam praktik ini tidak terjadi,
karena aturan posting sudah menolak akun alokasi saat disimpan (`ACC-DEC-254` butir 3).

### 32.5 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccCostCenterClassification` | Baru | `CostAllocation/Models/AccCostCenterClassification.cs` | Satu peran per unit biaya: Pusat Laba atau Unit Penunjang (`ACC-DEC-238`). Mengosongkan klasifikasi = `IsDelete = true` | — | — |
| `AccRevenueAccountMapping` | Baru | `CostAllocation/Models/AccRevenueAccountMapping.cs` | Satu akun Pendapatan (grup atau penerima transaksi) → satu Pusat Laba (`ACC-DEC-239`, `255` butir 4) | — | — |
| `AccCostAllocationRule` | Baru | `CostAllocation/Models/AccCostAllocationRule.cs` | Satu aturan per Unit Penunjang: satuan dasar, keterangan, aktif (`ACC-DEC-242`, `243`) | — | — |
| `AccCostAllocationRuleTarget` | Baru | `CostAllocation/Models/AccCostAllocationRuleTarget.cs` | Satu Pusat Laba tujuan beserta angka dasarnya | — | — |
| `AccCostAllocationSetting` | Baru | `CostAllocation/Models/AccCostAllocationSetting.cs` | Dua akun alokasi per badan hukum (`ACC-DEC-244`) | — | — |
| `AccCostAllocationRun` | Baru | `CostAllocation/Models/AccCostAllocationRun.cs` | Satu baris per jurnal `JA` yang pernah dibuat: badan hukum, periode, jurnal, jumlah aturan, total. Statusnya **diturunkan** dari jurnal (bagian 32.11), tidak disimpan | — | — |
| `AccCostAllocationRunLine` | Baru | `CostAllocation/Models/AccCostAllocationRunLine.cs` | Jejak angka per aturan × tujuan pada saat `JA` dibuat (`ACC-DEC-242` butir 4) | — | — |
| `CostCenterClassification` | Baru, enum | `CostAllocation/Enums/CostCenterClassification.cs` | `ProfitCenter = 1` ("Pusat Laba"), `SupportUnit = 2` ("Unit Penunjang"), `[Display(Name = ...)]` | — | — |
| `CostAllocationRunStatus` | Baru, enum | `CostAllocation/Enums/CostAllocationRunStatus.cs` | Status turunan untuk respons (bagian 32.11) | — | — |
| `CostAllocationPeriodState` | Baru, enum | `CostAllocation/Enums/CostAllocationPeriodState.cs` | Keadaan alokasi satu periode untuk simulasi dan daftar periksa | — | — |
| Tujuh `*Configuration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/` | Tabel, FK `Restrict`, unique bersaring, index, presisi desimal (bagian 32.19) — pola `AccBudget*Configuration` | — | — |
| `AccCostAllocationService` | Baru | `CostAllocation/Services/AccCostAllocationService.cs` | Pengaturan: klasifikasi, peta, aturan, akun alokasi (bagian 32.7–32.8). Static `IdAkunAlokasiAsync`, `PetaEfektifAsync`, `KlasifikasiAsync` | `CostAllocationController`; static: `AccJournalService`, `AccPostingRuleService`, `AccGeneralLedgerService` | Setiap tulis satu `SaveChangesAsync`; ganti tujuan aturan dalam satu transaksi |
| `AccCostAllocationService` | Baru, `partial` | `CostAllocation/Services/AccCostAllocationService.Run.cs` | Simulasi, Buat Jurnal Alokasi, riwayat, Alokasi Ulang (bagian 32.9–32.11). Static `HitungKolamAsync`, `KeadaanAlokasiPeriodeAsync` | `CostAllocationController`; static: `AccPeriodClosingService` | Buat Jurnal Alokasi membuka transaksi + kunci advisory; Alokasi Ulang memakai transaksi `ReverseAsync` |
| `CostAllocationController` | Baru | `CostAllocation/Controllers/CostAllocationController.cs` | 17 endpoint (bagian 32.16), log lewat pola `CatatAsync` controller Accounting | — | — |
| `CostAllocationDtos` (berkas) | Baru | `CostAllocation/DTOs/CostAllocationDtos.cs` | Request/response di `ACC-API-0.24` | — | — |
| `AccJournalService` | Diperbarui | `JournalManagement/Services/AccJournalService.cs` | Syarat 11 di `PeriksaSembilanSyaratAsync`; pemeriksaan akun alokasi di cabang penyesuaian `ReverseAsync`; `JA` tidak dapat disunting, `JA` Ditolak tidak dapat diajukan ulang tetapi boleh dihapus; jenis `JA` ditolak di `CreateManualAsync`/`UpdateAsync`; `TindakanTersedia` mengenali `JA` (bagian 32.12) | Controller jurnal, `AccCostAllocationService`, `AccAccountingEventService` | Tidak berubah |
| `AccRecurringJournalService` | Diperbarui | `RecurringJournal/Services/AccRecurringJournalService.cs` | Template berjenis `JA` ditolak saat disimpan (di dua tempat yang sudah memanggil `AlasanControlAccountAsync`, baris 430 dan 1121) | `RecurringJournalController` | Tidak berubah |
| `AccPostingRuleService` | Diperbarui | `MasterData/PostingRule/Services/AccPostingRuleService.cs` | Baris aturan posting pada akun alokasi ditolak (pemeriksaan baris, sekitar baris 562) | `PostingRuleController` | Tidak berubah |
| `AccAccountingPeriodService` | Diperbarui | `AccountingPeriod/Services/AccAccountingPeriodService.cs` | `SoftClosed` menerima `JA` (baris 378, bunyi pesan ikut); `JenisJurnalYangDiterima` memuat `JA` untuk `Open` dan `SoftClosed` (baris 406–407) | Jalur jurnal, layar periode | — |
| `AccPeriodClosingService` | Diperbarui | `AccountingPeriod/Services/AccPeriodClosingService.cs` | Dua butir peringatan `ALLOCATION_NOT_RUN`, `ALLOCATION_STALE` (bagian 32.13) | `AccountingPeriodController` | — |
| `AccountingMasterDataSeeder` | Diperbarui | `MasterData/Seeders/AccountingMasterDataSeeder.cs` | + `new JournalTypeDefinition("JA", "Jurnal Alokasi", "JA", true, true)` | `POST /master-data/journal-types/seed` | Tidak berubah |
| `AccGeneralLedgerService` | Diperbarui, `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.UnitIncomeStatement.cs` | Laporan ringkasan dan rincian per unit (bagian 32.14); memakai `BarisTanpaTutupTahunAsync`, `MuatAkunLaporanAsync`, `SiapkanPeriodeLaporanAsync`, `SusunBagian` yang ada di kelas yang sama | `GeneralLedgerController` | Tidak |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildUnitIncomeStatementCsvAsync` (format `AccLedgerCsv`) | `GeneralLedgerController` | Tidak |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Movement.cs` | Asal jurnal `JA` → `LedgerSourceKind.CostAllocation`, label "Alokasi Biaya · {nama periode}" (bagian 32.15) | — | — |
| `LedgerSourceKind` | Diperbarui, enum | `GeneralLedger/Enums/LedgerSourceKind.cs` | + `CostAllocation = 6` ("Alokasi Biaya"), ditambahkan di belakang | — | — |
| `UnitIncomeStatementGroupKind` | Baru, enum | `GeneralLedger/Enums/UnitIncomeStatementGroupKind.cs` | `ProfitCenter = 1`, `SupportUnit = 2`, `Unclassified = 3`, `Unattributed = 4` | — | — |
| `FinancialStatementDtos` (berkas) | Diperbarui | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | + DTO laporan per unit (`ACC-API-0.24`) | — | — |
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + tiga action, hak `GeneralLedger : Read`, log pola laporan | — | — |
| `Program.cs` | Diperbarui | `Program.cs` blok `CORPORATE - ACCOUNTING`, sesudah baris `AccBudgetService` (±baris 1489) | + `builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services.AccCostAllocationService>();` — satu baris, nama lengkap, tanpa seeder atau logika startup (`ACC-DEC-256`, pola `ACC-DEC-198`) | — | — |

**Mengapa layanan baru, bukan `partial` layanan lain.** Pengaturan, proses, dan jejak alokasi adalah aggregate
sendiri dengan Resource hak sendiri; menempelkannya ke `AccJournalService` atau `AccGeneralLedgerService` membuat
kelas yang sudah besar menanggung tanggung jawab yang tidak berhubungan. `AccBudgetService` (ACC-FIN-013) memakai
jalan yang sama dengan satu baris `Program.cs` yang disetujui (`ACC-DEC-198`). Pemeriksaan yang dipakai layanan
lain dibuat `public static` dengan `ApplicationDbContext` sebagai parameter, sehingga `AccJournalService`,
`AccPeriodClosingService`, `AccPostingRuleService`, dan `AccGeneralLedgerService` tidak perlu menyuntikkan layanan
baru. Tidak ada ketergantungan melingkar: `AccCostAllocationService` menyuntikkan `AccJournalService`, bukan
sebaliknya.

**Mengapa laporan di `AccGeneralLedgerService`.** Laporan per unit adalah laporan keuangan yang dibaca dengan hak
`GeneralLedger : Read` (`ACC-DEC-249` butir 5) dan memakai pembantu laba rugi yang ada (pengecualian `JT`, akun
laporan, periode laporan, susunan bagian). Polanya sama dengan rasio, target pendapatan, dan rekap pajak.

**Mengapa tanpa `DbSet`.** Sama dengan `AccBudget*` dan `AccAccountGroupLock*`: tabel terdaftar lewat konfigurasi
(`ApplyConfigurationsFromAssembly`) dan dibaca lewat `_db.Set<T>()`.

### 32.6 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/CostAllocation/              Baru
├── Controllers/
│   └── CostAllocationController.cs                               Baru
├── DTOs/
│   └── CostAllocationDtos.cs                                     Baru
├── Enums/
│   ├── CostCenterClassification.cs                               Baru
│   ├── CostAllocationRunStatus.cs                                Baru
│   └── CostAllocationPeriodState.cs                              Baru
├── Models/
│   ├── AccCostCenterClassification.cs                            Baru
│   ├── AccRevenueAccountMapping.cs                               Baru
│   ├── AccCostAllocationRule.cs                                  Baru
│   ├── AccCostAllocationRuleTarget.cs                            Baru
│   ├── AccCostAllocationSetting.cs                               Baru
│   ├── AccCostAllocationRun.cs                                   Baru
│   └── AccCostAllocationRunLine.cs                               Baru
└── Services/
    ├── AccCostAllocationService.cs                               Baru
    └── AccCostAllocationService.Run.cs                           Baru

Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/GeneralLedgerController.cs                        Diperbarui (+3 action)
├── DTOs/FinancialStatementDtos.cs                                Diperbarui
├── Enums/
│   ├── LedgerSourceKind.cs                                       Diperbarui (+CostAllocation = 6)
│   └── UnitIncomeStatementGroupKind.cs                           Baru
└── Services/
    ├── AccGeneralLedgerService.UnitIncomeStatement.cs            Baru
    ├── AccGeneralLedgerService.Export.cs                         Diperbarui
    └── AccGeneralLedgerService.Movement.cs                       Diperbarui

Areas/Corporate/AccountingManagement/
├── JournalManagement/Services/AccJournalService.cs               Diperbarui
├── RecurringJournal/Services/AccRecurringJournalService.cs       Diperbarui
├── MasterData/PostingRule/Services/AccPostingRuleService.cs      Diperbarui
├── MasterData/Seeders/AccountingMasterDataSeeder.cs              Diperbarui
└── AccountingPeriod/Services/
    ├── AccAccountingPeriodService.cs                             Diperbarui
    └── AccPeriodClosingService.cs                                Diperbarui

Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/   Baru
├── AccCostCenterClassificationConfiguration.cs                   Baru
├── AccRevenueAccountMappingConfiguration.cs                      Baru
├── AccCostAllocationRuleConfiguration.cs                         Baru
├── AccCostAllocationRuleTargetConfiguration.cs                   Baru
├── AccCostAllocationSettingConfiguration.cs                      Baru
├── AccCostAllocationRunConfiguration.cs                          Baru
└── AccCostAllocationRunLineConfiguration.cs                      Baru

Migrations/{timestamp}_AddCostAllocation.cs                       Baru — dibuat Rizki sendiri
Program.cs                                                        Diperbarui — satu baris AddScoped
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 32.7 Klasifikasi unit dan peta akun pendapatan (`ACC-DEC-238`..`240`, `251`, `252`, `255` butir 3–4)

**Daftar unit — `GET /cost-centers`.** Seluruh `MstCostCenter` badan hukum yang belum dihapus, aktif maupun
nonaktif, urut kode, dengan klasifikasi saat ini (atau kosong) dan tiga hitungan yang menjelaskan mengapa
klasifikasi mungkin terkunci: menjadi sumber aturan aktif, menjadi tujuan berapa aturan aktif, dan menjadi tujuan
berapa peta akun.

**Mengubah klasifikasi — `PUT /cost-centers/{costCenterId}/classification`**, badan `{ legalEntityId,
classification: 1 | 2 | null }`:

1. Penjaga badan hukum; unit tidak ada → `404`; badan hukum unit berbeda dari `legalEntityId` → `409`.
2. Nilai di luar `1`, `2`, `null` → `400`.
3. Nilai sama dengan yang tersimpan → `200` tanpa menulis dan tanpa log.
4. **Penjaga `ACC-DEC-255` butir 3** — ditolak `409` bila unit sedang menjadi sumber aturan **aktif** dan nilai
   baru bukan Unit Penunjang, atau unit sedang menjadi tujuan aturan aktif atau tujuan peta akun dan nilai baru
   bukan Pusat Laba. Pesan menyebut aturan atau akun yang menahan.
5. Belum ada baris → tambah; sudah ada → ubah `Classification`; `null` → tandai `IsDelete`. Simpan.
6. Log `CostAllocation.Classification`: "Klasifikasi {kode} {nama}: {lama} → {baru}." dengan "Belum diklasifikasi"
   untuk kosong (`ACC-DEC-252` butir 3).

Unit nonaktif boleh diklasifikasi; status aktif baru diperiksa saat aturan disimpan dan saat alokasi dibuat.

**Daftar peta — `GET /revenue-account-mappings`.** Seluruh akun berjenis Pendapatan badan hukum (grup dan penerima
transaksi, termasuk nonaktif), urut kode, masing-masing dengan peta langsung (bila ada) dan **peta efektif**:
peta pada dirinya atau leluhur terdekat (`ACC-DEC-255` butir 4). `inheritedFromAccountCode` terisi bila peta
efektif berasal dari leluhur.

**Mengubah peta — `PUT /revenue-account-mappings/{accountId}`**, badan `{ legalEntityId, costCenterId | null }`:

1. Akun tidak ada → `404`; badan hukum lain → `409`; jenis bukan Pendapatan → `409`.
2. `costCenterId` terisi: unit harus ada, milik badan hukum yang sama, aktif, dan berklasifikasi Pusat Laba —
   selain itu `409`.
3. Tambah, ubah, atau tandai `IsDelete` (`null`); simpan; log `CostAllocation.RevenueMapping`: "Peta akun {kode}
   {nama}: {lama} → {baru}."

**Contoh:** peta 4-1200 Pendapatan Radiologi (grup) → RAD-01. Anaknya 4-1201 Pendapatan CT Scan dan 4-1202
Pendapatan Rontgen ikut terpeta ke RAD-01 tanpa baris sendiri. Peta langsung 4-1202 → RAD-02 menimpa pewarisan
untuk 4-1202 saja.

**Atribusi di laporan (`ACC-DEC-240`).** Untuk baris jurnal akun Pendapatan: (1) peta efektif ada → pusat laba
peta, apa pun unit di baris; (2) tanpa peta dan unit di baris berklasifikasi Pusat Laba → unit di baris;
(3) selain itu → "Belum teratribusi". Unit di baris yang belum diklasifikasi termasuk butir 3: pendapatannya tidak
ditebak masuk unit mana pun. Beban selalu mengikuti unit di baris (syarat 7 menjamin unitnya ada).

### 32.8 Aturan alokasi dan akun alokasi (`ACC-DEC-241`..`244`, `254`, `255` butir 2, 12)

**Aturan.** `POST /rules` (`CreateCostAllocationRuleRequest`), `PUT /rules/{id}`
(`UpdateCostAllocationRuleRequest` — sumber tidak dapat diganti; ganti sumber = buat aturan baru), `PATCH
/rules/{id}/status`, dan `DELETE /rules/{id}` (tandai `IsDelete`). Aturan pemeriksaan (`VAL-ALC-07`..`12`):

| Butir | Aturan |
|---|---|
| Sumber | Ada, milik badan hukum, aktif, berklasifikasi Unit Penunjang |
| Satu aturan per sumber | Unique `SourceCostCenterId` di antara aturan belum dihapus, aktif maupun nonaktif; aturan kedua → `409` |
| Satuan dasar | Wajib, 1–50 karakter sesudah dipangkas, teks bebas ("kg cucian", "m²", "orang", "persen") |
| Keterangan | Opsional, ≤ 500 karakter |
| Tujuan | 1–200 baris; tiap tujuan ada, milik badan hukum, aktif, berklasifikasi Pusat Laba; tidak boleh ganda |
| Angka dasar | ≥ 0, paling banyak 4 desimal, ≤ 99.999.999.999.999,9999; jumlah seluruh tujuan > 0 |
| Mengaktifkan kembali | Sumber dan tujuan diperiksa ulang seperti saat disimpan |

`PUT` mengganti **seluruh** tujuan: baris lama ditandai `IsDelete` dan baris baru ditambah dalam satu transaksi, jadi
riwayat angka tetap terbaca di tabel dan di log. Log `CostAllocation.RuleUpdate` menyebut perubahan angka per tujuan:
"Aturan LDR-01 Laundry (kg cucian): RI-01 1.200 → 1.400; IGD-01 500 tetap; OK-01 300 → dihapus; RAD-01 baru 200."
Angka dasar bukan rupiah, sehingga boleh masuk log. Mengubah, menonaktifkan, atau menghapus aturan **tidak**
mengubah jurnal `JA` yang sudah ada: jejaknya tersimpan di `AccCostAllocationRunLine`.

**Akun alokasi — `GET /settings`, `PUT /settings`.** Disimpan di tabel sendiri `AccCostAllocationSetting`, satu
baris per badan hukum. Aturan (`VAL-ALC-13`..`15`):

1. Kedua akun ada, milik badan hukum, berjenis Beban, menerima transaksi, aktif, dan berbeda satu sama lain.
2. Kedua akun bukan control account dan belum dipakai baris jurnal mana pun (status apa pun, belum dihapus), baris
   aturan posting, maupun baris template berulang — selain itu `409`. Akun alokasi harus akun **khusus** yang baru
   dibuat, supaya angka "Alokasi" di laporan tidak pernah tercampur transaksi lain.
3. Sesudah salah satu akun dipakai jurnal `JA` mana pun (termasuk yang Ditolak atau dihapus), pengaturan tidak dapat
   diubah lagi → `409` (`ACC-DEC-255` butir 12).
4. Log `CostAllocation.Setting`: "Akun alokasi {nama badan hukum}: Keluar {lama} → {baru}; Masuk {lama} → {baru}."

**Mengapa tabel sendiri, bukan kolom di `AccAccountingConfiguration`.** Baris pengaturan Accounting baru lahir bila
akun laba ditahan sudah dipilih (`RetainedEarningsAccountId` wajib) dan dijaga hak `AccountingConfiguration :
Update`, sedangkan `ACC-DEC-249` butir 2 menempatkan akun alokasi di bawah `CostAllocation : Update`. Tabel sendiri
menjaga kedua kendali itu terpisah. Bunyi `ACC-DEC-244` butir 2 ("pengaturan Accounting") tetap terpenuhi: ini
pengaturan milik Accounting, di layar Alokasi Biaya.

### 32.9 Simulasi — cara menghitung (`ACC-DEC-241`..`243`, `246` butir 1, `251`, `255` butir 5–6, 14)

`GET /simulation?legalEntityId=&periodCode=` membaca keadaan saat ini dan **tidak menyimpan apa pun**. Urutan:

1. Periode dari kode (pola `SiapkanPeriodeLaporanAsync`: format salah `400`, tidak ada `404`). Simulasi boleh dibaca
   pada status periode apa pun; `canGenerate` menjawab apakah Buat Jurnal Alokasi boleh dijalankan.
2. **Kolam per Unit Penunjang** — `HitungKolamAsync(db, legalEntityId, periode, idUnit)`: jumlah (debit − kredit)
   baris jurnal **Posted** badan hukum itu, bertanggal akuntansi di dalam periode, akun berjenis Beban,
   `CostCenterId` = unit itu; **di luar** kedua akun alokasi serta jurnal `JT` beserta pembaliknya (pola
   `BarisTanpaTutupTahunAsync`). Satu query `GROUP BY CostCenterId` untuk seluruh sumber.
3. Untuk setiap aturan **aktif**, urut kode unit sumber:
   - **Tidak sah** bila sumber tidak lagi Unit Penunjang atau tidak aktif, atau salah satu tujuan tidak lagi Pusat
     Laba atau tidak aktif. Alasannya disebut dan aturan tidak dihitung.
   - **Dilewati** bila kolam ≤ 0: "Kolam biaya LDR-01 Laundry November 2026 Rp 0 — tidak ada yang dialokasikan."
   - Selain itu: porsi tiap tujuan = angka ÷ jumlah angka, presisi penuh; nominal = kolam × porsi, dibulatkan 2
     desimal (`MidpointRounding.AwayFromZero`); selisih (kolam − jumlah nominal) ditambahkan ke tujuan dengan porsi
     terbesar, seri → kode unit terkecil (`ACC-DEC-255` butir 6).
4. **Unit belum diklasifikasi** yang punya beban Posted di periode itu: daftar unit beserta jumlah bebannya
   (`ACC-DEC-251` butir 3). Tidak menghalangi.
5. **Keadaan alokasi periode** — `KeadaanAlokasiPeriodeAsync` (bagian 32.11): belum dijalankan, menunggu
   pengesahan, berlaku, usang (dengan daftar unit yang kolamnya berubah), atau pembalikan diproses.
6. `canGenerate = true` hanya bila periode `Open`/`SoftClosed`, akun alokasi sudah diatur, jenis `JA` ada, tidak ada
   alokasi hidup, nol aturan tidak sah, dan sekurang-kurangnya satu aturan berkolam > 0. Setiap syarat yang gagal
   masuk `cannotGenerateReasons` dengan bunyi yang sama dengan penolakan `POST /runs`.

**Contoh pembulatan:** kolam IT Rp 10.000.000, tiga tujuan masing-masing angka 1 → porsi 1/3; nominal
Rp 3.333.333,33 × 3 = Rp 9.999.999,99; selisih Rp 0,01 masuk ke tujuan berkode terkecil (IGD-01) → Rp 3.333.333,34.

### 32.10 Buat Jurnal Alokasi (`ACC-DEC-244`..`246`, `255` butir 7, 8, 10, 11)

`POST /runs`, badan `{ legalEntityId, periodCode }`, hak `CostAllocation : Generate`:

1. Penjaga badan hukum; periode dari kode (`400`/`404`).
2. Status periode bukan `Open`/`SoftClosed` → `409` (`VAL-ALC-17`).
3. Pengaturan akun alokasi belum ada → `409`; akun tidak lagi memenuhi bagian 32.8 butir 1 → `409`.
4. Jenis `JA` tidak ada pada master → `422` "Jenis jurnal JA belum ada pada master jenis jurnal. Jalankan pengisian
   data master jenis jurnal lebih dahulu." (bunyi sama dengan `ReverseAsync` untuk `JB`/`JP`).
5. Buka transaksi; ambil kunci advisory eksklusif
   `pg_advisory_xact_lock(hashtext('ACC_ALOKASI_{LegalEntityId:N}_{AccountingPeriodId:N}'))` (hanya pada Npgsql).
6. Alokasi hidup sudah ada untuk badan hukum × periode → `409` "Periode {nama} sudah punya jurnal alokasi {nomor}
   ({status}). Gunakan Alokasi Ulang untuk mengoreksinya." (`VAL-ALC-20`).
7. Hitung ulang simulasi **di dalam transaksi**. Ada aturan tidak sah → `422` dengan daftar alasannya; semua aturan
   dilewati → `422` "Tidak ada biaya unit penunjang yang dapat dialokasikan pada periode {nama}."
8. Susun `CreateJournalRequest`: `JournalTypeId` = `JA`; `AccountingDate` = `EndDate` periode; `DocumentDate` = hari
   ini (tanggal WIB, `ACC-DEC-136`); `DocumentNumber` kosong; `Description` = "Alokasi biaya {nama periode} — {n}
   unit penunjang". Baris per aturan, urut kode sumber: satu kredit akun Alokasi Biaya Keluar berunit sumber sebesar
   kolam ("Alokasi biaya {kode} {nama} ke {k} pusat laba"), lalu satu debit akun Beban Alokasi Masuk per tujuan urut
   kode ("Alokasi dari {kode sumber} {nama sumber} — {angka}/{jumlah angka} {satuan}").
9. `_journal.CreateAsync(...)` → Draft; lalu `_journal.SubmitAsync(id, actor)` → **Menunggu Persetujuan**. Ajukan
   menjalankan seluruh syarat jurnal yang ada — seimbang, akun aktif dan menerima transaksi, unit aktif dan satu badan
   hukum, syarat 9 periode menerima `JA`, syarat 10 kunci grup, syarat 11 akun alokasi — sehingga `JA` tidak punya
   jalan pintas. Penolakan apa pun dari kedua panggilan membatalkan seluruh transaksi (tidak ada draft tertinggal)
   dan diteruskan dengan kode aslinya.
10. Tambah `AccCostAllocationRun` (`JournalId`, `RuleCount`, `TotalAmount` = jumlah kolam) dan satu
    `AccCostAllocationRunLine` per aturan × tujuan (urutan = urutan baris debit); simpan; commit.
11. Log `CostAllocation.Generate`: "Jurnal alokasi {nomor} dibuat untuk periode {nama}: {n} aturan, {m} baris."
    Tanpa nominal (pola log Accounting).
12. Respons `201` = rincian alokasi (`CostAllocationRunDetailResponse`), termasuk nomor dan status jurnal.

`SubmitAsync` mengisi `SubmittedBy` dengan pembuat, dan aturan jurnal yang ada melarang pembuat menyetujui
jurnalnya sendiri (`TindakanTersedia` hanya menawarkan "approve" bila bukan pembuatnya; `ApproveAsync` memanggil
`PeriksaBukanJurnalSendiri`). Persetujuan dan pengesahan `JA` berjalan di layar Jurnal dengan `Journal : Approve`
dan `Journal : Post` (`ACC-DEC-249` butir 4).

**Bersamaan (`ACC-DEC-255` butir 10).** Dua permintaan Buat Jurnal Alokasi untuk badan hukum × periode yang sama
antre di kunci advisory; yang kedua membaca alokasi hidup yang baru tersimpan dan ditolak `409`. Pada penyedia
selain Npgsql kunci dilewati, pola yang sama dengan nomor jurnal.

### 32.11 Status alokasi dan Alokasi Ulang (`ACC-DEC-246`, `247`, `255` butir 9)

Status sebuah `AccCostAllocationRun` **diturunkan** dari jurnal `JA`-nya dan pembaliknya. Tidak ada kolom status,
sehingga tidak pernah berselisih dengan jurnal:

| Status (`CostAllocationRunStatus`) | Syarat | Hidup? |
|---|---|:---:|
| `1` Diajukan | `JA` Menunggu Persetujuan | Ya |
| `2` Disetujui | `JA` Disetujui | Ya |
| `3` Berlaku | `JA` Disahkan, tanpa jurnal pembalik yang belum dihapus | Ya |
| `4` Pembalikan Diproses | `JA` Disahkan dan ada pembalik (`ReversalOfJournalId` = `JA`) yang belum Disahkan: Draft, Menunggu Persetujuan, Disetujui, atau Ditolak | Ya |
| `5` Digantikan | `JA` Disahkan dan pembaliknya Disahkan | Tidak |
| `6` Ditolak | `JA` Ditolak | Tidak |
| `7` Dihapus | `JA` ditandai `IsDelete` (hanya mungkin dari Ditolak) | Tidak |

"Hidup" = status 1–4. Paling banyak satu alokasi hidup per badan hukum × periode (`ACC-DEC-246` butir 4), dijaga
langkah 6 bagian 32.10.

**Keadaan alokasi periode (`CostAllocationPeriodState`)** untuk simulasi dan daftar periksa: `NotRun` (tidak ada
alokasi hidup), `InProgress` (hidup, status 1–2), `Effective` (status 3 dan tidak usang), `Stale` (status 3 tetapi
usang), `ReversalInProgress` (status 4). **Usang** (`ACC-DEC-248` butir 2, `255` butir 16) berarti ada Unit Penunjang
yang kolam terkininya berbeda dari `PoolAmount` tersimpan, atau ada aturan aktif berkolam > 0 yang sumbernya tidak
ada di jejak alokasi itu.

**Alokasi Ulang — `POST /runs/{id}/reallocate`**, badan `{ reason }`, hak `CostAllocation : Generate`:

1. Alasan wajib 1–500 karakter sesudah dipangkas → `400`.
2. Alokasi tidak ada → `404`; penjaga badan hukum → `400`/`403`.
3. Status bukan **Berlaku** → `409`. Diajukan/Disetujui: "Jurnal alokasi {nomor} belum disahkan. Tolak jurnal itu di
   layar Jurnal bila perlu dikoreksi, lalu buat jurnal alokasi baru." Pembalikan Diproses: "Jurnal alokasi {nomor}
   sedang dibalik dengan {nomor JB} ({status})." Digantikan/Ditolak/Dihapus: "Alokasi ini sudah tidak berlaku."
4. `_journal.ReverseAsync(JournalId, { CorrectionType = FullReversal, Reason = "Alokasi ulang: {alasan}",
   AccountingDate = null }, actor)` — tanggal pembalik = tanggal `JA`. `ReverseAsync` yang ada memeriksa periode
   menerima `JB` (`422`), kunci grup (`422`), dan pembalik ganda (`409`), lalu melahirkan `JB` Menunggu Persetujuan.
   Hak `Journal : Reverse` tidak dituntut (`ACC-DEC-249` butir 4).
5. Log `CostAllocation.Reallocate`: "Alokasi ulang {nama periode}: jurnal alokasi {nomor JA} dibalik dengan {nomor
   JB}. Alasan: {alasan}."
6. Respons `200` = rincian alokasi dengan status Pembalikan Diproses dan nomor `JB`.

**Langkah kedua** terjadi sendiri: sesudah `JB` disetujui dan disahkan di layar Jurnal, alokasi lama berstatus
Digantikan, keadaan periode kembali `NotRun`, dan Buat Jurnal Alokasi tersedia lagi dengan kolam dan angka dasar
terkini. Bila `JB` ditolak, `JA` lama tetap hidup (Pembalikan Diproses) sampai `JB` diperbaiki dan diajukan ulang dari
layar Jurnal (aturan jurnal Ditolak yang ada). Dengan urutan ini tidak pernah ada dua alokasi berlaku sekaligus.

**Membalik `JA` dari layar Jurnal.** Tombol Balik di rincian jurnal `JA` tetap tersedia bagi pemegang
`Journal : Reverse`: pembalikan penuh berakibat sama dengan langkah 1 Alokasi Ulang dan terbaca sama di riwayat
alokasi. Jurnal **penyesuaian** atas `JA` tertolak syarat 11 (bagian 32.12), karena menyentuh akun alokasi tanpa
mencerminkan `JA` utuh.

### 32.12 Penjaga jurnal — syarat 11 dan jenis `JA` (`ACC-DEC-246` butir 3, `247` butir 4, `254`)

**Syarat 11 — akun alokasi hanya untuk jurnal alokasi.** Di `PeriksaSembilanSyaratAsync`, sesudah syarat 10:

1. `IdAkunAlokasiAsync(db, legalEntityId)` → dua Id akun alokasi badan hukum jurnal; belum diatur → lolos.
2. Tidak ada baris pada kedua akun → lolos (jalur biasa, satu query kecil).
3. Lolos bila kode jenis jurnal `JA` atau `JT`; atau bila jurnal adalah pembalikan penuh (`CorrectionType =
   FullReversal`) atas jurnal berjenis `JA` atau `JT` yang barisnya mencerminkan jurnal asal utuh (pembantu
   `MencerminkanJurnalAsalAsync` yang ada).
4. Selain itu `422`: "Baris ke-{n}: akun {kode} {nama} hanya untuk Jurnal Alokasi (JA)." — baris pertama yang terkena.

Karena `PeriksaSembilanSyaratAsync` dipanggil Ajukan, Sahkan, dan sah dari kejadian, syarat 11 berlaku di ketiganya;
Simpan Draft tetap berhasil (`ACC-DEC-254` butir 1). Cabang **penyesuaian** di `ReverseAsync`, yang melahirkan `JP`
Menunggu Persetujuan tanpa Ajukan, memanggil pemeriksaan yang sama sesudah `AlasanControlAccountAsync`; cabang
pembalikan penuh lolos lewat butir 3. **Butir 3 untuk `JT` adalah turunan `ACC-DEC-254` butir 4 (disahkan `GATE-DESAIN-1203B`):** jurnal
penutup tahun mengelompokkan saldo Pendapatan dan Beban per unit biaya (`AccYearEndClosingService` baris 320–337),
sehingga ikut menutup saldo kedua akun alokasi.

**Perlakuan jurnal `JA` di `AccJournalService`:**

| Jalur | Perlakuan baru | Kode | Bunyi |
|---|---|---|---|
| `UpdateAsync` atas jurnal `JA` | Ditolak (pola jurnal hasil kejadian) | `409` | "Jurnal alokasi {nomor} dibentuk dari layar Alokasi Biaya dan tidak dapat diubah." |
| `CreateManualAsync`, atau `UpdateAsync` yang memilih jenis `JA` | Ditolak | `422` | "Jenis jurnal JA hanya dibentuk dari layar Alokasi Biaya." |
| `SubmitAsync` atas `JA` Ditolak | Ditolak | `409` | "Jurnal alokasi yang ditolak tidak dapat diajukan ulang. Buat jurnal alokasi baru dari layar Alokasi Biaya." |
| `DeleteAsync` atas `JA` Ditolak | **Diizinkan** (pengecualian seperti jurnal kejadian Ditolak) | `200` | "Jurnal alokasi {nomor} dihapus." |
| `DeleteAsync` atas `JA` status lain | Aturan lama | `409` | Pesan lama |
| `TindakanTersedia` untuk `JA` | Draft tidak pernah terjadi; Ditolak → hanya `delete` (bila `CanDelete`); Menunggu Persetujuan, Disetujui, Disahkan → aturan lama | — | — |

Template berulang berjenis `JA` ditolak saat disimpan (`422`, bunyi sama dengan baris kedua). Baris aturan posting
pada akun alokasi ditolak saat disimpan (`409`): "Akun {kode} {nama} adalah akun alokasi biaya dan hanya dipakai
Jurnal Alokasi (JA)." Jenis jurnal dikenali dari **kodenya** (`JA`) — pola `JT` dan `SA` — dan karena jenis `JA`
bertanda `IsSystemType`, kode dan awalan nomornya tidak dapat diubah lewat master jenis jurnal.

### 32.13 Periode dan daftar periksa penutupan (`ACC-DEC-245`, `248`)

**Aturan periode.** `AlasanPenolakanJenisJurnal`: `Open` sudah menerima kode apa pun (tidak berubah); `SoftClosed`
menerima `JP`, `JB`, `JT`, **`JA`**, dengan bunyi penolakan "Periode {nama} sudah ditutup sementara. Hanya jurnal
penyesuaian, pembalikan, alokasi, dan penutup tahun yang masih dapat disahkan."; `Closed` dan
`PendingClosingApproval` tetap menolak semuanya. `JenisJurnalYangDiterima`: `Open` → `JU`, `JP`, `JB`, `SA`, `JT`,
`JA`; `SoftClosed` → `JP`, `JB`, `JT`, `JA`.

Periode menjadi `SoftClosed` sesudah penutupan bulanannya disetujui. Jadi alokasi dapat dijalankan sebelum penutupan
diajukan (periode `Open`, daftar periksa memberi peringatan bila belum) maupun sesudah penutupan disetujui (periode
`SoftClosed`), sampai periode ditutup permanen.

**Dua peringatan baru** di daftar `peringatan` milik `GetChecklistAsync`, sesudah `KodeKejadianTertahan`, keduanya
`menahan: false`:

| Kode | Judul | Dihitung bila | Count | Bunyi |
|---|---|---|---|---|
| `ALLOCATION_NOT_RUN` | Alokasi biaya belum dijalankan | Badan hukum periode punya ≥ 1 aturan aktif dan keadaan alokasi periode bukan `Effective`, `Stale`, maupun `ReversalInProgress` (tidak ada `JA` Sah yang hidup) | Jumlah aturan aktif | "Ada {n} aturan alokasi aktif, tetapi periode ini belum punya jurnal alokasi yang disahkan." / "Alokasi biaya periode ini sudah disahkan atau tidak ada aturan alokasi aktif." |
| `ALLOCATION_STALE` | Alokasi biaya usang | Keadaan `Stale` | Jumlah unit penunjang yang berubah | "Alokasi usang — {kode} {nama}: tersimpan Rp {x}, terkini Rp {y}; …" (paling banyak tiga unit, lalu "dan {k} unit lain") / "Alokasi biaya periode ini sesuai dengan beban terkini." |

`JA` yang masih Menunggu Persetujuan atau Disetujui sudah menahan lewat penghalang `UNPOSTED_JOURNALS` yang ada
(`ACC-DEC-248` butir 4); tidak ada penghalang baru. Nominal di bunyi peringatan hanya tampil di layar; daftar periksa
tidak dicatat ke log.

### 32.14 Laporan Laba Rugi per Unit (`ACC-DEC-240`, `250`..`252`, `255` butir 13)

**Ringkasan — `GET /general-ledger/unit-income-statement?legalEntityId=&periodCode=`:**

1. Periode lewat `SiapkanPeriodeLaporanAsync` yang ada (`400`/`404`).
2. Dasar = `BarisTanpaTutupTahunAsync` (jurnal Posted, tanpa `JT` dan pembaliknya — sama dengan Laba Rugi,
   `ACC-DEC-142`), akun Pendapatan dan Beban, tanggal di dalam periode, dijumlah per `(AccountId, CostCenterId)`.
3. Dimuat sekali: akun laporan (`MuatAkunLaporanAsync`), klasifikasi unit, peta efektif akun Pendapatan, kedua akun
   alokasi (`IdAkunAlokasiAsync`), dan unit biaya badan hukum.
4. Setiap kelompok baris jurnal masuk ke satu **baris laporan** (`rowKey`):

| Jenis baris jurnal | Baris laporan | Kolom |
|---|---|---|
| Akun Pendapatan | Pusat laba menurut atribusi bagian 32.7, atau `UNATTRIBUTED` | Pendapatan (+ kredit − debit) |
| Akun Beban selain akun alokasi | Unit di baris; tanpa unit (hanya data lama) → `UNATTRIBUTED` | Beban Langsung (+ debit − kredit) |
| Akun alokasi (Keluar atau Masuk) | Unit di baris | Alokasi (+ kredit − debit): pusat laba bernilai negatif, unit penunjang positif |

5. Per baris: Laba Sebelum Alokasi = Pendapatan − Beban Langsung; Laba Sesudah Alokasi = Laba Sebelum + Alokasi.
6. Kelompok (`UnitIncomeStatementGroupKind`) menurut klasifikasi **terkini** (`ACC-DEC-252`): Pusat Laba, Unit
   Penunjang, Belum Diklasifikasi, Belum Teratribusi — masing-masing dengan subtotal; baris urut kode unit. Unit yang
   nol di kelima kolom disembunyikan; kelompok tanpa baris tidak tampil.
7. Total = jumlah semua kelompok. Total Laba Sesudah Alokasi = laba bersih Laba Rugi periode yang sama (kolom
   "Kini"); total Alokasi = 0 selama setiap `JA` seimbang.
8. `notices`: pendapatan belum teratribusi bila ≠ 0 ("Pendapatan Rp {x} belum teratribusi ke pusat laba. Petakan akun
   pendapatannya di Alokasi Biaya."); jumlah unit belum diklasifikasi bila ada; keadaan alokasi periode bila bukan
   `Effective` ("Alokasi biaya periode ini belum disahkan — kolom Alokasi belum terisi." atau "Alokasi biaya periode
   ini usang …").

**Rincian satu baris — `GET /general-ledger/unit-income-statement/detail?legalEntityId=&periodCode=&rowKey=`.**
`rowKey` = Id unit biaya atau `UNATTRIBUTED`; selain itu `400`, unit bukan milik badan hukum `404`. Isinya laba rugi
per akun untuk baris itu dalam hierarki COA: dua bagian (Pendapatan, Beban) dengan subtotal grup, memakai pembantu
`SusunBagian`/`IndukTampilan` yang ada, dan **dua kolom**: Sebelum Alokasi (tanpa akun alokasi) dan Sesudah Alokasi
(dengan akun alokasi). Akun alokasi tampil sebagai baris di bagian Beban dengan nilai Sebelum = 0. Pendapatan yang
diatribusikan lewat peta tampil di pusat laba tujuannya walaupun baris jurnalnya berunit lain.

**CSV — `GET /general-ledger/unit-income-statement/export`.** Format `AccLedgerCsv` yang ada; kolom Kelompok, Kode
Unit, Nama Unit, Pendapatan, Beban Langsung, Laba Sebelum Alokasi, Alokasi, Laba Sesudah Alokasi; baris subtotal dan
total; nama berkas `laba-rugi-per-unit-{periodCode}.csv`. Rincian per unit tidak diunduh — dicetak dari layar.

**Hubungan dengan saringan unit biaya Laba Rugi (`ACC-DEC-147`).** Tidak berubah. Saringan itu tetap membaca unit di
baris jurnal apa adanya; laporan per unit adalah laporan terpisah dengan atribusi peta.

### 32.15 Buku besar — asal jurnal

`LedgerSourceKind.CostAllocation = 6` ditambahkan di belakang. Di `AccGeneralLedgerService.Movement.cs`, sesudah
cabang `Correction` dan `YearEnd`: kode jenis `JA` → `CostAllocation`, label "Alokasi Biaya · {nama periode
jurnal}". Pembalik `JA` tetap `Correction` (cabang pertama). Frontend menampilkan label sebagai teks untuk jenis yang
tidak dikenalnya (`general-ledger-view.jsx` baris 104–120), sehingga label tampil benar tanpa perubahan layar.

### 32.16 Hak akses (`ACC-DEC-249`)

`[AccessController(moduleCode: "ACCOUNTING_COST_ALLOCATION", moduleName: "Accounting Cost Allocation", displayName:
"Cost Allocation", AreaName = "Corporate", ControllerName = "CostAllocation", Description = "Corporate accounting cost
and profit center allocation", SortOrder = 1)]`, route `api/v1/corporate/accounting/cost-allocation`,
`[Tags("Corporate / Accounting / Cost Allocation")]`.

| Endpoint | Hak | `AccessAction` |
|---|---|---|
| `GET /cost-centers`, `GET /revenue-account-mappings`, `GET /rules`, `GET /rules/{id}`, `GET /settings`, `GET /simulation`, `GET /runs`, `GET /runs/{id}` | `CostAllocation : Read` | `("Read", "Read Cost Allocation", AccessType = AccessTypes.Read, SortOrder = 1)` |
| `PUT /cost-centers/{costCenterId}/classification`, `PUT /revenue-account-mappings/{accountId}`, `POST /rules`, `PUT /rules/{id}`, `PATCH /rules/{id}/status`, `DELETE /rules/{id}`, `PUT /settings` | `CostAllocation : Update` | `("Update", "Update Cost Allocation", AccessType = AccessTypes.Update, SortOrder = 2)` |
| `POST /runs`, `POST /runs/{id}/reallocate` | `CostAllocation : Generate` | `("Generate", "Generate Cost Allocation Journal", AccessType = AccessTypes.Create, SortOrder = 3)` |
| `GET /general-ledger/unit-income-statement`, `/detail`, `/export` | `GeneralLedger : Read` | Atribut `Read` yang ada di `GeneralLedgerController` |

Membuat dan menghapus aturan memakai `Update`, bukan `Create`/`Delete`, karena `ACC-DEC-249` hanya menetapkan tiga
aksi. Persetujuan dan pengesahan `JA`/`JB` tetap `Journal : Approve`/`Post` di layar Jurnal. Tanpa hak → `403` dari
filter. Modul akses baru muncul di Akses Role dari `[AccessController]`; belum ada peran yang memegangnya sampai
admin mencentang.

### 32.17 Pencatatan audit (`ACC-DEC-252` butir 3, `255` butir 15)

| Aksi logger | Kapan | Isi di teks pesan | Dilarang masuk |
|---|---|---|---|
| `CostAllocation.Classification` | `PUT …/classification` berhasil (`InfoAsync`) atau ditolak (`WarningAsync`) | Kode dan nama unit, lama → baru | — |
| `CostAllocation.RevenueMapping` | `PUT /revenue-account-mappings/{accountId}` | Kode dan nama akun, pusat laba lama → baru | — |
| `CostAllocation.RuleCreate`, `RuleUpdate`, `RuleStatus`, `RuleDelete` | Tulis aturan | Kode sumber, satuan, angka per tujuan (lama → baru saat ubah), aktif/nonaktif | Rupiah |
| `CostAllocation.Setting` | `PUT /settings` | Kode dan nama kedua akun, lama → baru | — |
| `CostAllocation.Generate` | `POST /runs` | Nomor `JA`, periode, jumlah aturan dan baris; saat ditolak, pesan galatnya | Rupiah |
| `CostAllocation.Reallocate` | `POST /runs/{id}/reallocate` | Nomor `JA`, nomor `JB`, periode, alasan | Rupiah |
| `FinancialStatement.UnitIncomeStatement` | `GET` ringkasan dan rincian | Badan hukum, periode, baris yang dibuka (rincian) | Rupiah |
| `GeneralLedger.Export` (yang ada) | `GET …/export` | Badan hukum, periode, nama berkas | Rupiah |
| GET pengaturan, simulasi, riwayat | **Tidak dicatat** (`ACC-DEC-255` butir 14; pola GET master) | — | — |

Isi wajib ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan.

### 32.18 Kode status

| Kode | Kapan |
|---|---|
| `200` | Baca; ubah klasifikasi, peta, aturan, status aturan, pengaturan; hapus aturan; Alokasi Ulang |
| `201` | `POST /rules`, `POST /runs` |
| `400` | Penjaga badan hukum; isian tidak lengkap atau di luar batas (satuan, angka, tujuan ganda, alasan kosong); kode periode salah bentuk; `rowKey` salah bentuk |
| `403` | Tanpa hak |
| `404` | Unit, akun, aturan, alokasi, atau periode tidak ditemukan |
| `409` | Badan hukum berbeda; klasifikasi tertahan aturan/peta; aturan ganda per sumber; sumber bukan Unit Penunjang atau tujuan bukan Pusat Laba; akun alokasi tidak memenuhi syarat atau sudah terpakai; periode bukan `Open`/`SoftClosed`; alokasi hidup sudah ada; Alokasi Ulang atas alokasi yang tidak Berlaku; `JA` disunting atau diajukan ulang |
| `422` | Jenis `JA` belum ada; aturan tidak sah atau semua dilewati saat Buat Jurnal Alokasi; syarat jurnal 1–11 saat `JA`/`JB` lahir; syarat 11 pada jurnal lain; jenis `JA` dipakai jurnal manual atau template |

### 32.19 Status model dan migration

| Tabel | Status | Kolom utama | Index / unique | Perilaku hapus |
|---|---|---|---|---|
| `AccCostCenterClassification` | **Baru** | `Id`, `LegalEntityId`, `CostCenterId`, `Classification` | Unique `CostCenterId` bersaring `"IsDelete" = false`; index `LegalEntityId` | FK badan hukum, unit `Restrict` |
| `AccRevenueAccountMapping` | **Baru** | `Id`, `LegalEntityId`, `AccountId`, `CostCenterId` | Unique `AccountId` bersaring; index `CostCenterId`; index `LegalEntityId` | FK `Restrict` |
| `AccCostAllocationRule` | **Baru** | `Id`, `LegalEntityId`, `SourceCostCenterId`, `BasisUnitName`, `Description`, `IsActive` | Unique `SourceCostCenterId` bersaring; index `LegalEntityId` | FK `Restrict` |
| `AccCostAllocationRuleTarget` | **Baru** | `Id`, `RuleId`, `TargetCostCenterId`, `BasisValue` `numeric(18,4)` | Unique `(RuleId, TargetCostCenterId)` bersaring; index `TargetCostCenterId` | FK aturan, unit `Restrict` |
| `AccCostAllocationSetting` | **Baru** | `Id`, `LegalEntityId`, `AllocationOutAccountId`, `AllocationInAccountId` | Unique `LegalEntityId` bersaring; index kedua akun | FK `Restrict` |
| `AccCostAllocationRun` | **Baru** | `Id`, `LegalEntityId`, `AccountingPeriodId`, `JournalId`, `RuleCount`, `TotalAmount` `numeric(18,2)` | Unique `JournalId`; index `(LegalEntityId, AccountingPeriodId)` | FK badan hukum, periode, jurnal `Restrict` |
| `AccCostAllocationRunLine` | **Baru** | `Id`, `RunId`, `RuleId`, `SourceCostCenterId`, `BasisUnitName`, `PoolAmount` `numeric(18,2)`, `TotalBasisValue` `numeric(22,4)`, `TargetCostCenterId`, `BasisValue` `numeric(18,4)`, `Proportion` `numeric(18,10)`, `Amount` `numeric(18,2)`, `LineOrder` | Index `RunId`; index `RuleId` | FK `Restrict` |
| `AccJournalType` | Sudah ada | Tidak berubah — `JA` adalah **baris** data | — | — |
| `AccJournal`, `AccJournalLine`, `AccAccountingPeriod`, `AccChartOfAccount`, `MstCostCenter` | Sudah ada | Tidak berubah | Tidak berubah | — |

Semua tabel baru mewarisi `IdentityModel`. Rincian kolom: `erd/data-dictionary.md` bagian 27.

### 32.20 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddCostAllocation` |
| Isi `Up` | Tujuh `CreateTable` beserta FK `Restrict`, unique bersaring, dan index bagian 32.19. Tidak ada perubahan pada tabel lama; tidak ada `InsertData` |
| Isi `Down` | Tujuh `DropTable`, urutan terbalik (baris jejak → jejak → tujuan → aturan → peta, klasifikasi, pengaturan) |
| Urutan | Sesudah migration terakhir yang sudah diterapkan (`AddAccountGroupLock`); tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Tabel baru kosong; aplikasi lama tidak membacanya |
| Pengisian data lama | **Tidak ada.** Tanpa pengaturan akun alokasi, syarat 11 lolos untuk semua jurnal — perilaku hari ini |
| Langkah mundur | `Down` membuang ketujuh tabel. Jurnal `JA` yang sempat dibuat tetap ada di `AccJournal` (tidak dapat dihapus bila sudah Sah) tetapi kehilangan jejak angka dasarnya; kode aplikasi dikembalikan bersama. DLL baru tanpa tabel membuat **setiap** Ajukan/Sahkan gagal `42P01` begitu syarat 11 membaca `AccCostAllocationSetting` |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add AddCostAllocation` dan menerapkannya; izin **diberikan** Rizki 3 Desember 2026 lewat pertanyaan pilihan saat `plan-module-delivery`. Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November, 1 Desember, dan 3 Desember 2026 — tabel farmasi BenariDev02 ikut `AddAccountGroupLock`). Migration yang terbentuk harus hanya berisi ketujuh `CreateTable` ini; selebihnya dilaporkan ke Rizki sebelum diterapkan |
| Urutan nyala | Migration diterapkan dulu, baru backend baru dinyalakan — syarat 11 ada di jalur setiap pengesahan jurnal |

### 32.21 Data master awal

| Data | Isi minimum | Cara |
|---|---|---|
| Jenis jurnal `JA` | Satu baris global: kode `JA`, nama "Jurnal Alokasi", awalan nomor `JA`, butuh persetujuan, `IsSystemType = true` | `POST /master-data/journal-types/seed` yang ada, sesudah rilis. **Prasyarat:** seeder melewati seluruh pengisian bila master memuat kode hidup di luar daftarnya (`IsOwnedByAnotherSource`); sebelum menjalankannya, periksa master jenis jurnal DB tujuan hanya berisi `JU`, `JP`, `JB`, `SA`, `JT`. Bila ada kode lain, `JA` dibuat lewat `POST /master-data/journal-types` dengan isian yang sama; `IsSystemType` tidak dapat diisi lewat sana, sehingga kode dan awalannya tidak terkunci — dicatat sebagai keterbatasan dan dilaporkan |
| Dua akun alokasi | Dua akun Beban penerima transaksi **baru** per badan hukum, mis. 6-9200 Alokasi Biaya Keluar dan 6-9100 Beban Alokasi Masuk | Dibuat petugas lewat Bagan Akun, lalu dipilih di Alokasi Biaya → Akun Alokasi. Tidak diisi otomatis |
| Klasifikasi, peta, aturan | Kosong | Diisi pemilik proses lewat layar. Tanpa aturan aktif, tidak ada peringatan `ALLOCATION_NOT_RUN` dan tidak ada yang dialokasikan |
| Hak `CostAllocation` | Belum dipegang peran mana pun | Admin mencentang di Akses Role |

### 32.22 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Kolom di `MstCostCenter` (jenis unit, penanda pusat laba) | `ACC-DEC-236` butir a, `238` butir 2 |
| Entitas pusat laba atau kelompok unit di atas unit biaya | `ACC-DEC-238` butir 3 |
| Unit per kejadian, perubahan kontrak kejadian | `ACC-DEC-236` butir b |
| Metode bertingkat, distribusi ganda, penunjang sebagai tujuan | `ACC-DEC-241` |
| Angka statistik wajib per periode, tarikan otomatis dari modul lain | `ACC-DEC-242`, `236` butir e |
| Aturan per akun atau grup beban, nominal tetap, anggaran sebagai kolam | `ACC-DEC-243` |
| Reklasifikasi per akun asli, akun alokasi per unit penunjang | `ACC-DEC-244` |
| Jenis `JA` per badan hukum | Master jenis jurnal global (`AccJournalType` tanpa `LegalEntityId`); koreksi atas bunyi `ACC-DEC-245` butir 1 |
| `JA` lahir Draft, `JA` per aturan, simulasi yang disimpan | `ACC-DEC-246` |
| `JA` tambahan sebesar selisih | `ACC-DEC-247` |
| Penghalang penutupan karena alokasi | `ACC-DEC-248` |
| Aksi `Create`/`Delete`/`Approve` untuk alokasi; persetujuan orang kedua atas aturan | `ACC-DEC-249` |
| Matriks akun × unit, laba rugi satu unit tanpa ringkasan, mode per unit di halaman Laba Rugi | `ACC-DEC-250`, `253` |
| Pembanding tahun lalu dan kumulatif di laporan per unit | `ACC-DEC-255` butir 13 |
| Riwayat klasifikasi/peta berlaku-mulai-periode | `ACC-DEC-252` |
| Kolom status di `AccCostAllocationRun` | Status diturunkan dari jurnal (bagian 32.11) supaya tidak pernah berselisih |
| Salinan kode/nama unit di jejak alokasi | Kode unit milik HR jarang berubah; jejak memakai FK dan menampilkan kode terkini, pola riwayat kunci grup |
| Kolom akun alokasi di `AccAccountingConfiguration` | Bagian 32.8 |
| Tombol tolak atau hapus `JA` di layar Alokasi Biaya | Tolak dan hapus memakai layar Jurnal yang ada |
| Unduhan CSV rincian per unit | Rincian dicetak dari layar (bagian 32.14) |

### 32.23 Pengujian developer

Skenario `F111`..`F135` di `testing/acceptance-test-matrix.md` bagian 11, lewat API dan layar terhadap DB dev, tanpa
SQL tulis dan tanpa automated test (`ACC-DEC-081`). Sebagian besar skenario **menulis data permanen**: akun alokasi
baru di Bagan Akun, klasifikasi dan aturan (dapat dikosongkan lagi), jurnal `JA` dan `JB` (yang Sah tidak dapat
dihapus), serta log. Karena itu setiap skenario bertanda "izin" membutuhkan izin Rizki saat uji. Usulan supaya data
asli tidak terganggu: periode **2031-01** (`Open`) untuk jalur utama, periode 2019/2020 (`SoftClosed`) untuk
penerimaan `JA` di Tutup Sementara, unit CC-MMC-00001..5 sebagai sumber/tujuan uji, dan dua akun Beban uji baru
sebagai akun alokasi. Skenario yang membutuhkan `JT`, periode `Closed`, atau permintaan bersamaan berstatus
`SOURCE VERIFIED`.


## 33. Amendment 7 Desember 2026 — Transaksi dan Rekonsiliasi Pajak (ACC-FIN-008-07 Cakupan B) — **approved** Rizki (`GATE-DESAIN-1207`)

Dasar: `ACC-DEC-160` (Accounting pusat konsolidasi dan rekonsiliasi, bukan mesin pajak kedua), `218`..`221` (kontrak
Cakupan B, kini diratifikasi Finance, Payroll, Billing — `ACC-DEC-268`), `257`..`272` (approved Rizki 7 Desember 2026),
turunan desain `ACC-DEC-273` (disahkan `GATE-DESAIN-1207` 7 Desember 2026). Masukan lintas modul: `finance-management/evidence/25`.
Source acuan: `rizkiG` `cced136b`, `RizkiV2` `e98987fda`. Arsitektur domain rumah sakit: `NOT_RUN` — laporan baca
yang hanya menyatukan data milik modul sumber dan buku besar Accounting; tidak ada penulisan, tidak menyentuh tagihan
pasien maupun keselamatan klinis.

**Ringkasnya:** dua **kontrak antarmuka** milik Accounting yang diimplementasikan modul sumber — `IAccTaxTransactionSource`
(Finance, Payroll, Billing) dan `IAccTaxDepositSource` (Finance saja) — beserta DTO dan enum kontraknya; satu berkas
`partial` baru `AccGeneralLedgerService.TaxReconciliation.cs`; konstruktor `AccGeneralLedgerService` menerima daftar
implementasi lewat DI; lima endpoint baru di `GeneralLedgerController` yang ada, dijaga aksi baru
`GeneralLedger : ReadTaxTransaction`; dua CSV di `.Export.cs`. **Nol tabel baru, nol migration, nol baris
`Program.cs` di sisi Accounting, nol controller baru.** Tidak ada salinan data pajak yang disimpan (`ACC-DEC-218`
butir 2); setiap pembukaan layar membaca ulang sumber. Implementasi antarmuka di Finance, Payroll, dan Billing — termasuk
baris pendaftarannya di `Program.cs` — adalah task di roadmap modul masing-masing (`ACC-DEC-265` butir 2).

**Contoh ujung ke ujung.** September 2027 staf pajak membuka "Transaksi & Rekonsiliasi Pajak" dan memilih Agustus 2027.
Finance sudah mendaftarkan antarmukanya; Payroll dan Billing belum. Ringkasan menampilkan:

| Jenis × sisi | Modul sumber | Sumber | Buku besar | Selisih | Status |
|---|---|---:|---:|---:|---|
| PPh 23 — dipotong RS (kredit Utang PPh 23) | Finance | 1.000.000 | 1.000.000 | 0 | Cocok |
| PPh 23 — atas RS (debit PPh 23 dibayar di muka) | Finance | 1.200.000 | 1.200.000 | 0 | Cocok |
| PPh 4(2) — dipotong RS + dibayar sendiri (kredit Utang PPh 4(2)) | Finance | 3.200.000 | 3.200.000 | 0 | Cocok |
| PPh 21 — dipotong RS (kredit Utang PPh 21) | Payroll, Finance | 2.000.000 | 15.000.000 | −13.000.000 | Sumber belum lengkap — Payroll tidak tersedia |
| PPN Keluaran — dipungut RS (kredit Utang PPN Keluaran) | Billing, Finance | 0 | 33.000 | −33.000 | Sumber belum lengkap — Billing tidak tersedia |
| PPh 25/29 | Finance | — | — | — | Disetor langsung, tidak direkonsiliasi |

Membuka PPh 21 menampilkan daftar jurnal tanpa sumber: JU/2027/08/00041 kredit 2-2001 Rp 13.000.000 (jurnal manual
gaji). Status setor PPh 21 jasa medis mitra tampil "Disetor 10 September 2027, NTPN `0A1B2C3D4E5F6G7H`" karena
diturunkan dari setoran Finance.

**Amandemen 10 Desember 2026 (`ACC-DEC-307`..`313`, manifest revisi 29).** Finance menyetujui lampiran format
(`finance-management/evidence/26`; `OQ-266-1` tertutup) dan menjawab permintaan 2–5 (`evidence/27`). Yang berubah di bagian
ini: langkah 7 bagian 33.6 (satu kunci kejadian dirujuk banyak baris), langkah 4 bagian 33.7 (status setor diselaraskan
dengan rumus Finance `FIN-DES-156`, termasuk PPN Masukan), bagian 33.14, 33.15, dan risiko bagian 33.16. Bentuk respons,
enum, endpoint, dan hak **tidak** berubah.

### 33.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Transaksi pajak (DPP, tarif, nilai, status, bukti potong, pihak tersamar) | Finance, Payroll, Billing — masing-masing atas transaksinya (`ACC-DEC-268`) | Dibaca lewat `IAccTaxTransactionSource` saat layar dibuka | **Tidak** — tidak disimpan, tidak disalin |
| Setoran pajak (tanggal, NTPN, nominal, masa) | Finance (`FIN-DEC-295`) | Dibaca lewat `IAccTaxDepositSource` untuk menurunkan status setor | **Tidak** |
| Bukti potong PPh 21 pegawai | Payroll (impor Coretax, `PRL-DEC-50`) | Ikut baris transaksi Payroll | Tidak |
| Kontrak antarmuka (interface, DTO, enum) | Accounting | **Baru** — diterbitkan Accounting, diimplementasikan modul sumber | — |
| Bagan akun dan Jenis Pajak | Accounting — `MasterData/ChartOfAccount` | Dibaca: `TaxType`, `AccountType` untuk sisi buku besar | Tidak |
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: mutasi akun bertanda satu bulan | Tidak |
| Kejadian akuntansi | Accounting — `AccountingEvent` | Dibaca: tautan baris pajak → jurnal lewat kunci anti-ganda kedua | Tidak |
| Periode, badan hukum | Accounting, HR Master Data | Dibaca | Tidak |
| Hasil rekonsiliasi | — | **Tidak disimpan**; dihitung setiap permintaan | — |

**Mengapa Accounting tidak menyimpan cache hasil sumber.** `ACC-DEC-218` butir 2: koreksi di modul sumber harus langsung
terlihat dan identitas pihak tidak boleh menetap di Accounting. Biayanya: setiap pembukaan ringkasan dan setiap halaman
daftar membaca ulang sumber (bagian 33.7, risiko performa di bagian 33.16).

### 33.2 Class diagram — kontrak antarmuka sumber

```mermaid
classDiagram
    class IAccTaxTransactionSource {
        <<Baru, interface>>
        +SourceModule string
        +SourceName string
        +GetTaxTransactionsAsync(query, ct) AccTaxSourceResult
    }
    class IAccTaxDepositSource {
        <<Baru, interface>>
        +GetTaxDepositsAsync(query, ct) AccTaxDepositResult
    }
    class AccTaxSourceQuery {
        <<Baru>>
        +LegalEntityId Guid
        +PeriodCode string
        +StartDate DateTime
        +EndDate DateTime
    }
    class AccTaxSourceResult {
        <<Baru>>
        +Available bool
        +UnavailableReason string?
        +Rows List~AccTaxTransactionRow~
    }
    class AccTaxTransactionRow {
        <<Baru>>
        +RowId string
        +BookingDate DateTime
        +TaxPeriodCode string
        +TaxType AccountTaxType
        +Direction AccTaxDirection
        +TaxAmount decimal
        +RowStatus AccTaxRowStatus
        +PartyKind AccTaxPartyKind
        +EventSourceModule string?
    }
    class AccTaxDepositResult {
        <<Baru>>
        +Available bool
        +Deposits List~AccTaxDepositRow~
    }
    class AccTaxDepositRow {
        <<Baru>>
        +DepositId string
        +TaxType AccountTaxType
        +TaxPeriodCode string
        +DepositDate DateTime
        +Ntpn string
        +Amount decimal
        +IsCancelled bool
    }
    class AccTaxDirection {
        <<Baru, enum>>
        WithheldByHospital = 1
        WithheldFromHospital = 2
        SelfPaid = 3
    }
    class AccTaxRowStatus {
        <<Baru, enum>>
        Active = 1
        Cancelled = 2
        Reversal = 3
        Replacement = 4
    }
    class AccTaxPartyKind {
        <<Baru, enum>>
        Business = 1
        Person = 2
        Unknown = 3
    }
    IAccTaxTransactionSource ..> AccTaxSourceQuery
    IAccTaxTransactionSource ..> AccTaxSourceResult
    AccTaxSourceResult --> AccTaxTransactionRow
    IAccTaxDepositSource ..> AccTaxSourceQuery
    IAccTaxDepositSource ..> AccTaxDepositResult
    AccTaxDepositResult --> AccTaxDepositRow
    AccTaxTransactionRow --> AccTaxDirection
    AccTaxTransactionRow --> AccTaxRowStatus
    AccTaxTransactionRow --> AccTaxPartyKind
```

Ruas lengkap tiap DTO kontrak, bunyi alasan baku, dan aturan pengisiannya ada di `contracts/cross-module-contract.md`
bagian 14 (lampiran format). Diagram ini hanya memuat ruas yang dipakai aturan hitung.

### 33.3 Class diagram — laporan

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetTaxReconciliation(query)
        +GetTaxReconciliationTransactions(query)
        +GetTaxReconciliationJournalLines(query)
        +ExportTaxReconciliation(query)
        +ExportTaxReconciliationTransactions(query)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        -_taxSources IReadOnlyList
        -_depositSources IReadOnlyList
        +GetTaxReconciliationAsync(query)
        +GetTaxReconciliationTransactionsAsync(query)
        +GetTaxReconciliationJournalLinesAsync(query)
        +BuildTaxReconciliationCsvAsync(query)
        +BuildTaxReconciliationTransactionsCsvAsync(query)
        -BacaSumberPajakAsync(badanHukum, periode)
        -TautkanJurnalAsync(baris)
        -TurunkanStatusSetor(baris, setoran)
    }
    class TaxReconciliationResponse {
        <<Baru>>
        +Sources List
        +DepositSourceAvailable bool
        +Rows List~TaxReconciliationRowResponse~
        +Notices List
    }
    class TaxReconciliationRowResponse {
        <<Baru>>
        +TaxType AccountTaxType
        +Side TaxReconciliationSide
        +SourceAmount decimal
        +LedgerAmount decimal
        +Difference decimal
        +Status TaxReconciliationStatus
    }
    class TaxTransactionPagedResponse {
        <<Baru>>
        +Items List~TaxTransactionRowResponse~
        +TotalData int
    }
    class TaxReconciliationSide {
        <<Baru, enum>>
        LiabilityCredit = 1
        AssetDebit = 2
        NotReconciled = 3
    }
    class TaxReconciliationStatus {
        <<Baru, enum>>
        Matched = 1
        Mismatched = 2
        SourceIncomplete = 3
        NotReconciled = 4
    }
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService ..> IAccTaxTransactionSource : IEnumerable lewat DI
    AccGeneralLedgerService ..> IAccTaxDepositSource : IEnumerable lewat DI
    AccGeneralLedgerService ..> TaxReconciliationResponse
    TaxReconciliationResponse --> TaxReconciliationRowResponse
    TaxReconciliationRowResponse --> TaxReconciliationSide
    TaxReconciliationRowResponse --> TaxReconciliationStatus
    AccGeneralLedgerService ..> TaxTransactionPagedResponse
```

### 33.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `IAccTaxTransactionSource` | Baru, interface | `GeneralLedger/Services/IAccTaxTransactionSource.cs` | `SourceModule` (`"Finance"`, `"Payroll"`, `"Billing"`), `SourceName` (label tampil), `GetTaxTransactionsAsync(AccTaxSourceQuery, CancellationToken)` | Diimplementasikan modul sumber; dibaca `AccGeneralLedgerService` | — |
| `IAccTaxDepositSource` | Baru, interface | `GeneralLedger/Services/IAccTaxDepositSource.cs` | `GetTaxDepositsAsync(AccTaxSourceQuery, CancellationToken)` — setoran ber-NTPN per jenis × masa | Diimplementasikan Finance | — |
| `AccTaxSourceQuery`, `AccTaxSourceResult`, `AccTaxTransactionRow`, `AccTaxDepositResult`, `AccTaxDepositRow` | Baru | `GeneralLedger/DTOs/TaxSourceContractDtos.cs` | Bentuk kontrak lampiran format (`ACC-XMOD-0.8` bagian 14) | — | — |
| `AccTaxDirection`, `AccTaxRowStatus`, `AccTaxPartyKind` | Baru, enum | `GeneralLedger/Enums/` (satu berkas per enum) | Nilai pada bagian 33.2; `[Display(Name = ...)]` berbahasa Indonesia | — | — |
| `TaxSourceAvailability`, `TaxReconciliationSide`, `TaxReconciliationStatus`, `TaxDepositStatus`, `TaxJournalLinkStatus` | Baru, enum | `GeneralLedger/Enums/` | Nilai turunan laporan (bagian 33.7); tidak pernah dikirim modul sumber | — | — |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.cs` | Konstruktor + `IEnumerable<IAccTaxTransactionSource> taxSources`, `IEnumerable<IAccTaxDepositSource> depositSources`, disimpan sebagai `IReadOnlyList` | DI | — |
| `AccGeneralLedgerService` | Diperbarui — berkas `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.TaxReconciliation.cs` | Penjaga badan hukum → periode (pesan `VAL-ALC-16`) → baca setiap sumber berurutan dengan batas waktu → normalisasi dan penyamaran ulang → tautan jurnal → status setor → ringkasan per jenis × sisi, daftar transaksi berhalaman, daftar baris jurnal tanpa sumber (bagian 33.6–33.7) | `GeneralLedgerController` | Tidak — baca saja, `AsNoTracking`; tidak membuka transaksi |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildTaxReconciliationCsvAsync`, `BuildTaxReconciliationTransactionsCsvAsync` lewat `AccLedgerCsv` | `GeneralLedgerController` | Tidak |
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + lima action (bagian 33.8), masing-masing `[AccessAction("ReadTaxTransaction", "Read Tax Transaction", AccessType = AccessTypes.Read, SortOrder = 2)]` + `[AccessPermission("GeneralLedger", "ReadTaxTransaction")]`; log bagian 33.9 | — | — |
| `TaxReconciliationQuery`, `TaxTransactionQuery`, `TaxReconciliationResponse`, `TaxReconciliationSourceResponse`, `TaxReconciliationRowResponse`, `TaxReconciliationDepositResponse`, `TaxTransactionPagedResponse`, `TaxTransactionRowResponse`, `TaxJournalLineResponse` | Baru | `GeneralLedger/DTOs/TaxReconciliationDtos.cs` | Bentuk di `ACC-API-0.25` (tanpa `[Required]`; isian query nullable — pelajaran `VAL-ALC-09`) | — | — |

**Pengecualian pola "service tanpa interface".** Aturan struktur backend menulis service tanpa interface. Dua interface di
atas bukan abstraksi atas satu service, melainkan **titik sambung lintas modul** yang diimplementasikan modul lain — pola
yang sudah ada di source: `IEncounterContinuationProbe` diterbitkan Registration (`RegistrationManagement/Services/`),
diimplementasikan Lab (`LabEncounterContinuationProbe`), didaftarkan modul pengimplementasi di `Program.cs`, dan
dibaca konsumen lewat `IEnumerable<IEncounterContinuationProbe>`. Cakupan B memakai pola yang sama persis. Ini bukan
penyimpangan yang ditiru untuk service biasa.

**Mengapa di `GeneralLedger`, bukan subdomain baru.** Laporan memakai pembantu `private` kelas `partial` ini
(`BarisDisahkan`, `SiapkanPeriodeLaporanAsync`, `MuatAkunLaporanAsync`, `NamaBadanHukumAsync`), dan bersaudara dengan Rekap
Akun Pajak (bagian 30). Subdomain baru berarti menyalin pembantu itu.

**Mengapa konstruktor tidak menyentuh `Program.cs`.** `AccGeneralLedgerService` sudah didaftarkan (`Program.cs` baris 1497)
dan hanya dibuat lewat DI (nol `new AccGeneralLedgerService` di source). Container ASP.NET Core mengembalikan daftar kosong
untuk `IEnumerable<T>` yang belum punya implementasi, sehingga sebelum modul sumber mendaftar, layanan tetap terbentuk dan
seluruh sumber tampil "tidak tersedia".

### 33.5 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                          Diperbarui (+5 action, aksi ReadTaxTransaction)
├── DTOs/
│   ├── TaxReconciliationDtos.cs                            Baru (query + respons laporan)
│   └── TaxSourceContractDtos.cs                            Baru (DTO kontrak sumber, lampiran format)
├── Enums/
│   ├── AccTaxDirection.cs                                  Baru
│   ├── AccTaxRowStatus.cs                                  Baru
│   ├── AccTaxPartyKind.cs                                  Baru
│   ├── TaxSourceAvailability.cs                            Baru
│   ├── TaxReconciliationSide.cs                            Baru
│   ├── TaxReconciliationStatus.cs                          Baru
│   ├── TaxDepositStatus.cs                                 Baru
│   └── TaxJournalLinkStatus.cs                             Baru
└── Services/
    ├── IAccTaxTransactionSource.cs                         Baru (kontrak lintas modul)
    ├── IAccTaxDepositSource.cs                             Baru (kontrak lintas modul)
    ├── AccGeneralLedgerService.cs                          Diperbarui (konstruktor)
    ├── AccGeneralLedgerService.Export.cs                   Diperbarui (+2 CSV)
    └── AccGeneralLedgerService.TaxReconciliation.cs        Baru

Di luar wewenang Accounting — task roadmap modul sumber:
Areas/Corporate/FinanceManagement/.../FinTaxTransactionSource.cs   Finance (implementasi kedua interface)
Areas/Corporate/PayrollManagement/.../PrlTaxTransactionSource.cs   Payroll
Areas/HealthServices/BillingManagement/.../BilTaxTransactionSource.cs  Billing
Program.cs — satu baris AddScoped<IAccTaxTransactionSource, …> per modul, dan untuk Finance satu baris
AddScoped<IAccTaxDepositSource, …>; ditulis pemilik modul masing-masing
```

Nama dan letak berkas implementasi di modul sumber hanya contoh; pemiliknya yang menetapkan. Tidak ada penyimpangan pola
folder di sisi Accounting. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki).

### 33.6 Membaca sumber (`ACC-DEC-218`, `258`, `262`, `265`)

Setiap permintaan ringkasan, daftar transaksi, daftar baris jurnal, dan CSV menjalankan langkah yang sama:

1. **Sumber yang diharapkan** tetap: Finance, Payroll, Billing (urutan tampil). Implementasi terdaftar dicocokkan lewat
   `SourceModule` (tanpa membedakan huruf besar). Implementasi dengan `SourceModule` lain diabaikan dan dicatat
   `WarningAsync` (nama modul saja). Dua implementasi dengan `SourceModule` sama → yang pertama dipakai, yang kedua
   diabaikan dengan peringatan log.
2. **Dibaca berurutan**, bukan paralel — implementasi berbagi `ApplicationDbContext` permintaan yang sama. Tiap sumber
   diberi batas waktu **30 detik** lewat token turunan dari token permintaan.
3. **Gagal tidak menular.** Sumber belum terdaftar → "Modul {nama} belum menyediakan antarmuka transaksi pajak."; sumber
   mengembalikan `Available = false` → alasannya ditampilkan apa adanya (dipotong 300 karakter); sumber melempar galat →
   "Data dari modul {nama} gagal dibaca." dan `ErrorAsync` berisi nama modul dan jenis galat, tanpa isi baris; batas waktu
   habis → "Modul {nama} tidak menjawab dalam 30 detik." Pembatalan oleh pengguna (token permintaan) tetap membatalkan
   seluruh permintaan.
4. **Rentang.** Kueri membawa badan hukum, kode periode, tanggal awal dan akhir bulan. Sumber mengembalikan baris yang
   **tanggal pembukuannya** (`BookingDate`) jatuh di bulan itu — tanggal transaksi untuk baris asli, tanggal koreksi untuk
   baris pembalik dan pengganti (`ACC-DEC-262`). Baris dengan `BookingDate` di luar rentang tidak dihitung dan ditandai
   "di luar bulan yang diminta".
5. **Pemeriksaan baris** (baris yang gagal tidak dihitung, tetap tampil dengan alasan — `VAL-TXR-09`): `TaxType` 1–9;
   `Direction` 1–3; kombinasi jenis × arah dikenal (tabel bagian 33.7); `TaxAmount` ≥ 0; `RowId` tidak kosong dan unik
   per sumber (duplikat kedua ditandai); `CorrectsRowId` wajib untuk `Reversal` dan `Replacement`.
6. **Penyamaran ulang defensif** (`ACC-DEC-258` butir 5 — penyamaran tetap tugas sumber; Accounting hanya jaring
   pengaman): `PartyTaxIdMasked` yang memuat lebih dari empat digit tampak diganti `•` kecuali empat digit terakhir;
   `PartyName` dengan `PartyKind` selain `Business` diterapkan ulang aturan huruf awal + bintang (idempoten terhadap nama
   yang sudah tersamar). Bila terjadi perbaikan, ringkasan memuat catatan "Penyamaran data dari modul {nama} diperbaiki
   Accounting." dan `WarningAsync` mencatat nama modul dan jumlah baris, tanpa isi.
7. **Tautan jurnal** (`ACC-DEC-219` butir 11, `FIN-DEC-298`): baris membawa `EventSourceModule`, `EventSourceTransactionId`,
   `EventTypeCode`, `EventSourceVersion` — kunci anti-ganda kedua `AccAccountingEvent`. Satu kueri `AccAccountingEvent`
   (belum dihapus, badan hukum sama) atas seluruh kunci yang dikirim, lalu `AccJournal` yang dirujuk `JournalId`.
   **Satu kunci boleh dirujuk banyak baris** *(10 Desember 2026, `ACC-DEC-307`, catatan Finance C6)*: dua potongan PPh 23
   pada satu pembayaran dikirim dua baris dengan kunci kejadian yang sama. Kunci dikumpulkan tanpa duplikat untuk kueri,
   dan hasilnya dipetakan kembali ke setiap baris; tidak ada asumsi satu baris = satu kejadian.
   Keadaan tautan (`TaxJournalLinkStatus`):

| Nilai | Syarat | Bunyi di layar |
|---|---|---|
| `1` `Linked` | Kejadian ada, `JournalId` terisi, jurnal `Posted`, belum dihapus, `AccountingDate` di bulan yang diminta | Nomor jurnal bertaut ke rincian jurnal |
| `2` `JournalInOtherMonth` | Seperti `1`, tetapi tanggal akuntansi jurnal di bulan lain | "Jurnal {nomor} bertanggal {tanggal}, di luar bulan ini." |
| `3` `JournalNotPosted` | Jurnal ada tetapi belum `Posted` | "Jurnal {nomor} masih {status}." |
| `4` `EventNotJournaled` | Kejadian ada tanpa jurnal | "Kejadian {nomor} belum dijurnal ({status kejadian})." |
| `5` `EventNotFound` | Kunci dikirim tetapi kejadian tidak ada | "Kejadian akuntansi tidak ditemukan di Accounting." |
| `6` `NoEventReference` | Kunci kosong | Alasan dari sumber, mis. "belum ada kejadian akuntansi" |

8. **Status setor** (`ACC-DEC-220`, `FIN-DEC-295`) — bagian 33.7 langkah 4.

### 33.7 Rekonsiliasi — cara menghitung (`ACC-DEC-221`, `262`, `270`, `273`)

**1. Sisi pembanding per jenis × arah.**

| Jenis pajak | Arah yang dikenal | Sisi buku besar | Sumber yang diharapkan |
|---|---|---|---|
| PPh 21 | Dipotong RS | Kredit akun Liabilitas bertanda PPh 21 | Payroll, Finance |
| PPh 23 | Dipotong RS | Kredit Liabilitas bertanda PPh 23 | Finance |
| PPh 23 | Dipotong pihak lain atas RS | Debit Aset bertanda PPh 23 | Finance |
| PPh 4(2) | Dipotong RS; dibayar sendiri | Kredit Liabilitas bertanda PPh 4(2) — keduanya satu perbandingan (`ACC-DEC-270` butir 3) | Finance |
| PPh 4(2) | Dipotong pihak lain atas RS | Debit Aset bertanda PPh 4(2) | Finance |
| PPh 26 | Dipotong RS | Kredit Liabilitas bertanda PPh 26 | Payroll (Finance bila mengirim, `FIN-DEC-302`) |
| PPN Masukan | Dipotong/dipungut pihak lain atas RS | Debit Aset bertanda PPN Masukan | Finance |
| PPN Keluaran | Dipungut RS | Kredit Liabilitas bertanda PPN Keluaran | Billing, Finance |
| PPh 25/29 | Dibayar sendiri | **Tidak direkonsiliasi** — "Disetor langsung, tidak direkonsiliasi" (`270` butir 4) | Finance |
| Pajak Lainnya | Dibayar sendiri | **Tidak direkonsiliasi** | Finance |
| PPh 22 | — (tidak berlaku, `FIN-DEC-302`) | **Tidak direkonsiliasi**; baris jurnal akun bertanda PPh 22 tetap terbaca di daftar jurnal tanpa sumber | — |

Kombinasi lain (mis. PPh 21 dibayar sendiri, PPN Keluaran atas RS) tidak dikenal → baris tidak dihitung, ditandai
"Kombinasi jenis dan arah tidak dikenal".

**2. Nilai sumber.** Per baris pembanding: jumlah `TaxAmount` baris **`Active` dan `Replacement`** yang lolos pemeriksaan.
Baris `Cancelled` tidak dihitung (`ACC-DEC-221` butir 5). Baris **`Reversal` tidak dijumlahkan ke sisi pembanding**:
jurnal pembaliknya jatuh di sisi seberang (debit utang, kredit aset) — sisi yang juga menampung setoran, kompensasi PPN, dan
pemindahan pajak dibayar di muka ke beban. Nilai pembalik tetap tampil **bertanda negatif** di daftar transaksi, sehingga
butir 5 "koreksi dihitung dengan nilai bertanda" berlaku pada daftar, bukan pada angka pembanding (`ACC-DEC-273` butir 3;
menyempurnakan contoh `ACC-DEC-262`).

**3. Nilai buku besar.** Dari `BarisDisahkan` (jurnal `Posted`, sama dengan Rekap Akun Pajak), tanggal akuntansi di bulan
itu, akun badan hukum yang bertanda jenis itu: sisi kredit = jumlah `CreditAmount` pada akun berjenis Liabilitas; sisi
debit = jumlah `DebitAmount` pada akun berjenis Aset. Sisi seberang (debit utang, kredit aset) **tidak** dibaca.

**Contoh koreksi.** PPh 23 jasa kalibrasi 5 Agustus 2027 salah ketik Rp 4.000.000 (seharusnya Rp 400.000), dikoreksi
20 September. Agustus: sumber `Active` Rp 4.000.000; kredit Utang PPh 23 Rp 4.000.000 → cocok. September: sumber
`Replacement` Rp 400.000 (pembalik −Rp 4.000.000 tampil di daftar tetapi tidak dijumlah); kredit Utang PPh 23 September
Rp 400.000 (debit pembalik Rp 4.000.000 di sisi seberang) → cocok. Setoran PPh 23 Agustus pada 10 September mendebit Utang
PPh 23 dan tidak mengganggu perbandingan mana pun.

**4. Status setor per baris** (`TaxDepositStatus`) — *diselaraskan dengan rumus Finance `FIN-DES-156` 10 Desember 2026
(`ACC-DEC-311`, catatan Finance C4; kontrak `ACC-XMOD-0.9` bagian 14.9)*. Status adalah satu nilai per jenis × masa pajak,
sama untuk baris Finance (dihitung Finance) dan baris tanpa status (dihitung Accounting). Urutan pemeriksaan:

| # | Keadaan baris | Status |
|---:|---|---|
| 1 | Baris mengirim status setor sendiri (Finance; baris setoran PPh 25/29 dan Pajak Lainnya) | Nilai dari sumber, beserta tanggal dan NTPN-nya |
| 2 | PPN Masukan atau PPN Keluaran | `SeeMonthlyDeposit` ("Lihat setoran PPN masa ini") — setoran PPN adalah selisih keluaran dan masukan (`FIN-DEC-306`). *Sebelum 10 Desember 2026 PPN Masukan mendapat `DepositedByWithholder`* |
| 3 | Arah "dipotong pihak lain atas RS" | `DepositedByWithholder` ("Disetor pemotong") |
| 4 | Jenis selain PPh 21, 23, 4(2), 26 | `Unavailable` ("Status setor tidak tersedia") |
| 5 | Bulan laporan lebih dari dua bulan sesudah masa pajak baris (P) | `FollowsOriginalPeriod` ("Mengikuti masa {kode}") — di luar jendela masa P, sehingga tidak ikut totalnya, sama dengan Finance |
| 6 | Finance tidak menyediakan antarmuka setoran, atau sumber terdaftar yang tidak tersedia, gagal, atau lambat pada salah satu bulan jendela masa P | `Unavailable` ("Status setor tidak tersedia") |
| 7 | Selebihnya | Diturunkan untuk masa P, di bawah |

**Penurunan untuk masa P.** Jendela baca = bulan P sampai P+2, dibatasi bulan berjalan WIB (`A-FIN-PJK-10`), karena tanggal
pembukuan dapat jatuh sesudah masanya (gaji Juli disahkan 2 Agustus). Total masa P = jumlah `TaxAmount` baris jenis itu
yang bermasa P, berarah 1 atau 3, `Active` dan `Replacement` ditambah, `Reversal` dikurangi, `Cancelled` dan baris yang gagal
diperiksa (langkah 5 bagian 33.6) diabaikan, dari seluruh sumber **terdaftar** pada setiap bulan jendela. Sumber yang belum
terdaftar tidak ikut total, sama dengan Finance; baris pembandingnya tetap `SourceIncomplete`. Setoran = setoran tidak
batal berjenis itu dari `IAccTaxDepositSource` dengan `PeriodCode` = P. Hasil: `Deposited` bila setoran ≥ total (total nol
dengan setoran = `Deposited`); `PartiallyDeposited` bila ada setoran tetapi kurang; `NotDeposited` bila tanpa setoran.
Tanggal dan NTPN = setoran tidak batal dengan tanggal setor terbaru.

**Pembacaan bulan tambahan.** Bulan di luar bulan laporan dibaca hanya untuk status setor, paling banyak sekali per sumber
per bulan dalam satu permintaan, dengan aturan batas waktu dan kegagalan langkah 3 bagian 33.6. Bulan laporan M menuntut
paling luas bulan M−2 sampai M+2 (dibatasi bulan berjalan), dan hanya bila ada baris yang membutuhkannya. Hasil bacaan
tambahan **tidak** mengubah angka pembanding, daftar transaksi, daftar jurnal, maupun catatan ketersediaan sumber bulan M.

Status "Disetor" tidak pernah diturunkan dari saldo buku besar (`ACC-DEC-160`, `220`).

**Contoh.** PPh 21 masa Juli 2027: Finance jasa medis Rp 2.000.000 dibukukan 20 Juli; Payroll Rp 13.000.000 disahkan
2 Agustus (dibukukan Agustus, masa Juli); setoran Rp 15.000.000 pada 10 Agustus. Laporan Agustus yang dibuka 20 September
membaca Juli–September untuk masa Juli: total Rp 15.000.000, sehingga baris Payroll tampil "Disetor 10 Agustus 2027", sama
dengan status yang dikirim Finance untuk baris jasa medisnya. Koreksi masa Juli yang dibukukan November tampil "Mengikuti
masa 2027-07".

**5. Status baris pembanding** (`TaxReconciliationStatus`): `NotReconciled` untuk tiga jenis tak direkonsiliasi;
`SourceIncomplete` bila salah satu sumber yang diharapkan tidak tersedia (selisih tetap tampil sebagai informasi, tanpa
vonis); selain itu `Matched` bila selisih = Rp 0, `Mismatched` bila tidak (`ACC-DEC-221` butir 2). Selisih = nilai
sumber − nilai buku besar. Seluruh sebelas baris pembanding pada tabel langkah 1 selalu tampil, termasuk yang nol, supaya
"nol" tidak tertukar dengan "tidak dibaca".

**6. Dua daftar telusur** (`ACC-DEC-221` butir 3), per jenis × sisi:

| Daftar | Isi | Urut |
|---|---|---|
| (a) Transaksi sumber tanpa jurnal terkait | Baris yang dihitung atau baris pembalik, tidak `Cancelled`, dengan keadaan tautan `2`..`6` | Sumber, tanggal pembukuan, nomor dokumen |
| (b) Baris jurnal tanpa sumber | Baris buku besar pada sisi pembanding (langkah 3) yang jurnalnya **tidak** dirujuk baris sumber mana pun jenis itu yang bertautan `1`; mis. jurnal manual gaji, jurnal PPh 22 impor | Tanggal akuntansi, nomor jurnal |

Tidak ada jurnal koreksi otomatis (`ACC-DEC-221` butir 4); daftar hanya menunjukkan apa yang perlu ditelusuri.

**7. Catatan ringkasan** (`notices`): sumber tidak tersedia beserta alasannya; antarmuka setoran tidak tersedia; penyamaran
diperbaiki Accounting; jumlah baris tidak dihitung (`VAL-TXR-09`); "Belum ada akun bertanda Jenis Pajak. Tandai akun pajak
di Bagan Akun." bila badan hukum belum punya akun bertanda.

### 33.8 Endpoint dan hak akses (`ACC-DEC-269`, `271`, `272`)

Base URL `api/v1/corporate/accounting/general-ledger`, `[Tags("Corporate / Accounting / General Ledger")]`.

| Method | Path | Kegunaan |
|---|---|---|
| `GET` | `/tax-reconciliation?legalEntityId=&periodCode=` | Ringkasan: ketersediaan sumber, sebelas baris pembanding, catatan |
| `GET` | `/tax-reconciliation/transactions?legalEntityId=&periodCode=&taxType=&sourceModule=&onlyUnlinked=&pageNumber=&pageSize=` | Daftar transaksi berhalaman; `onlyUnlinked=true` = daftar (a) |
| `GET` | `/tax-reconciliation/journal-lines?legalEntityId=&periodCode=&taxType=` | Daftar (b) baris jurnal tanpa sumber satu jenis |
| `GET` | `/tax-reconciliation/export?legalEntityId=&periodCode=` | CSV ringkasan |
| `GET` | `/tax-reconciliation/transactions/export?legalEntityId=&periodCode=&taxType=&sourceModule=` | CSV daftar transaksi |

Seluruhnya `[AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = ..., AccessType = AccessTypes.Read,
SortOrder = 2)]` + `[AccessPermission("GeneralLedger", "ReadTaxTransaction")]`. Argumen pertama `[AccessPermission]` sama
dengan `ControllerName = "GeneralLedger"` dan argumen kedua sama dengan argumen pertama `[AccessAction]`. Aksi baru muncul di
Akses Role di bawah General Ledger dengan sendirinya; belum ada peran yang memegangnya sampai admin mencentang. Tanpa hak →
`403` dari filter ("Anda tidak memiliki akses ke menu atau fitur ini."). Rincian bentuk di `ACC-API-0.25`.

### 33.9 Pencatatan audit

| Aksi logger | Kapan | Isi di teks pesan | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.TaxReconciliation` | `GET` ringkasan, daftar transaksi, daftar baris jurnal (berhasil `InfoAsync`, ditolak `WarningAsync`) | Badan hukum, bulan, saringan (jenis, modul, hanya tanpa jurnal, halaman), jumlah baris, sumber yang tidak tersedia | Rupiah, nama pihak, NPWP/NIK, nomor bukti potong |
| `GeneralLedger.Export` (yang ada) | `GET …/export` | Badan hukum, bulan, nama berkas, jumlah baris | Sama |
| `FinancialStatement.TaxSource` | Sumber gagal, melempar galat, melewati batas waktu, terdaftar ganda, atau penyamarannya diperbaiki (`WarningAsync`/`ErrorAsync`) | Nama modul, jenis kejadian, jumlah baris terdampak | Isi baris |

Isi wajib di teks pesan karena `LoggerService` tidak menyimpan objek muatan; muatan tidak memakai kunci `Id`/`Name`.
Membaca laporan berisi DPP per orang dicatat — berbeda dengan pola GET master yang tidak dicatat — karena hak terpisahnya
dibuat untuk alasan privasi (`ACC-DEC-269`).

### 33.10 CSV (`ACC-DEC-272`)

| Berkas | Kolom | Nama berkas |
|---|---|---|
| Ringkasan | Jenis Pajak, Sisi, Sumber Diharapkan, Nilai Sumber, Nilai Buku Besar, Selisih, Status; kepala: badan hukum, periode, rentang, ketersediaan tiap sumber, catatan, waktu unduh | `rekonsiliasi-pajak-{periodCode}.csv` |
| Daftar transaksi | Modul, Tanggal Pembukuan, Masa Pajak, Jenis Dokumen, Nomor Dokumen, Jenis Pajak, Arah, DPP, Tarif, Nilai (bertanda), Status Baris, Merujuk Baris, Status Setor, Tanggal Setor, NTPN, Nomor Bukti Potong, Pihak, NPWP/NIK (tersamar), Jurnal, Keadaan Tautan, Keterangan Kosong | `transaksi-pajak-{periodCode}.csv` |

Format `AccLedgerCsv` yang ada (titik koma, koma desimal, BOM, sel teks berawalan rumus diberi `'`). Isi sama dengan layar,
sudah tersamar. Batas 50.000 baris (`BatasBarisUnduhan` yang ada); lebih dari itu → `422` dengan saran mempersempit
saringan, pola unduhan Buku Besar yang ada.

### 33.11 Kode status

| Kode | Kapan |
|---|---|
| `200` | Baca dan unduh berhasil — **termasuk** ketika sebagian atau seluruh sumber tidak tersedia |
| `400` | Penjaga badan hukum; kode periode salah bentuk; `taxType` di luar 1–9; `sourceModule` bukan Finance/Payroll/Billing; `pageNumber` < 1; `pageSize` di luar 1–100; `taxType` kosong pada daftar baris jurnal |
| `422` | Unduhan melebihi 50.000 baris (pola unduhan Buku Besar) |
| `403` | Tanpa `GeneralLedger : ReadTaxTransaction` |
| `404` | Periode tidak ditemukan |

Tidak ada `409`: Cakupan B tidak menulis apa pun. Kegagalan sumber **tidak pernah** menjadi `5xx`.

### 33.12 Status model dan migration

Nol model baru, nol model diperbarui, nol kolom, nol index. **Tidak ada migration.** Enum baru hanya dipakai DTO dan tidak
dipersistensi.

### 33.13 Rencana migration

Tidak ada. Langkah mundur bila gagal: kembalikan berkas kode; tidak ada skema maupun data yang perlu dipulihkan.

### 33.14 Data master awal dan prasyarat operasional

| Hal | Isi |
|---|---|
| Data master baru | Tidak ada |
| Akun bertanda Jenis Pajak | Prasyarat Cakupan A: PIC Pajak menandai akun utang pajak, pajak dibayar di muka, PPN Masukan, dan PPN Keluaran. Tanpa tanda, sisi buku besar nol dan ringkasan memuat catatan |
| Akun baru untuk kode `ACC-DEC-260`, `261`, `264` | "PPN Keluaran atas Penjualan" (Pendapatan, bersaldo debit), "PPh 4(2) dibayar di muka" (Aset, bertanda PPh 4(2)), "Beban PPh Final" — dibuat saat aturan posting kode-kode itu disusun (G2), bukan oleh task ini |
| Hak | Admin mencentang `GeneralLedger : ReadTaxTransaction` pada peran staf pajak/akuntansi |
| Antarmuka sumber | Task roadmap Finance, Payroll, Billing sesudah lampiran format disetujui (`OQ-266-1`). *10 Desember 2026:* lampiran disetujui (`evidence/26`); task terjadwal tanpa tanggal — Finance-1 `BE-FIN-156`, Finance-2 `BE-FIN-157`..`160` (register setoran), Payroll-1, Billing-1 (`FIN-DEC-309`). Prasyarat semuanya: berkas interface dan enum bagian 33.2 sudah di source, yaitu butir 1 cakupan `BE-ACC-FIN-008-07` |

### 33.15 Katalog kode kejadian yang berubah (`ACC-DEC-259`..`261`, `263`, `264`)

Ditulis lengkap di `contracts/cross-module-contract.md` bagian 3a.2e (`ACC-XMOD-0.8`). Ringkas:

| Kode | Keadaan | Jurnal | Keputusan |
|---|---|---|---|
| `PEMBAYARAN-PAJAK-{PPH21,PPH23,PPH42,PPH26,PPH25,PPH29,PPN,LAINNYA}` + `PEMBALIKAN-…` | Diratifikasi; nama final dikonfirmasi 10 Desember 2026 (`309`) | Debit utang pajak/pajak dibayar di muka/beban pajak lainnya per jenis, kredit Bank | `259` |
| `PPN-KELUARAN-PENJUALAN` + `PEMBALIKAN-…` | Diratifikasi | Debit PPN Keluaran atas Penjualan, kredit Utang PPN Keluaran | `260` |
| `POTONGAN-PPH42-PIUTANG` + `PEMBALIKAN-…` | Diratifikasi | Debit PPh 4(2) dibayar di muka, kredit Piutang Sewa | `261` |
| `POTONGAN-{PPH23,PPH42}-HUTANG-SUPPLIER`, `POTONGAN-{PPH21,PPH23}-HUTANG-DOKTER` + `PEMBALIKAN-…` | **Diratifikasi** 10 Desember 2026 (`FIN-DEC-307`) | Debit utang penerima, kredit Utang PPh; `PEMBAYARAN-HUTANG-*` membawa nilai sesudah potongan pajak, berlaku bersama slice kejadian pajak Finance | `263`, `308` |
| `POTONGAN-PPH21-HUTANG-SUPPLIER` + `PEMBALIKAN-…` | **Diratifikasi** 10 Desember 2026 — usulan Finance (`FIN-DEC-308`) | Debit Utang Supplier, kredit Utang PPh 21 | `308` |
| `PENGAKUAN-PPH42-SEWA-PERORANGAN` + `PEMBALIKAN-…` | **Diratifikasi** 10 Desember 2026; terbit pada tanggal penerimaan uang sewa (`FIN-DEC-305`, sementara) | Debit Beban PPh Final, kredit Utang PPh 4(2) | `264`, `309` |

Seperti kode lain, ratifikasi bukan aturan posting: kejadian kode-kode ini **Tertahan** sampai aturan posting disusun di
layar Aturan Posting. Tidak ada perubahan kode Accounting untuk menerimanya — kotak masuk kejadian menerima kode apa pun
yang terdaftar di katalog jenis kejadian, dan penambahan baris katalog dilakukan lewat layar master yang ada.

### 33.16 Yang sengaja tidak dibuat

| Dipertimbangkan | Ditolak karena |
|---|---|
| Tabel salinan transaksi pajak atau cache hasil sumber | `ACC-DEC-218` butir 2; koreksi sumber harus langsung terlihat dan identitas pihak tidak boleh menetap di Accounting |
| Endpoint HTTP per modul sumber | `ACC-DEC-265` |
| Membaca tabel Finance/Payroll/Billing langsung | `ACC-DEC-218` butir 4 |
| Sumber tiruan untuk uji atau "mode demo" | `ACC-DEC-160` — tidak ada data pajak tiruan; jalur baris diuji ulang saat sumber pertama terdaftar (`ACC-DEC-266`) |
| Jurnal koreksi otomatis atau tombol "sesuaikan" | `ACC-DEC-221` butir 4 |
| Menghitung ulang DPP, tarif, atau nilai pajak | `ACC-DEC-160` butir 4 |
| Membandingkan mutasi bersih (kredit − debit) | Setoran, kompensasi PPN, dan pemindahan ke beban jatuh di sisi seberang; mutasi bersih membuat setiap bulan bersetoran tidak cocok (`ACC-DEC-273` butir 3) |
| Menjalankan sumber paralel | Implementasi berbagi `ApplicationDbContext` permintaan; paralel = galat konkurensi EF |
| Register setoran di Accounting | `ACC-DEC-220` butir 3 — milik Finance |
| Nomor faktur pajak keluaran | Tidak dinomori Quilvian (`BKC-DEC-180`) |
| Coretax, e-Bupot, SPT | `evidence/20` bagian 10 |

**Risiko yang diterima.** Setiap pembukaan ringkasan dan setiap halaman daftar membaca ulang ketiga sumber; Payroll
±350 baris per bulan, Finance dan Billing ratusan sampai ribuan. Bila waktu tanggap melebihi beberapa detik saat sumber
sudah terdaftar, pilihan perbaikannya (cache per permintaan pengguna, kueri sumber yang lebih ringan) diputuskan sebagai
amandemen, bukan diam-diam. *10 Desember 2026 (`ACC-DEC-311`):* status setor membaca bulan jendela tambahan, sehingga satu
permintaan dapat memanggil setiap sumber sampai lima bulan (M−2 sampai M+2, dibatasi bulan berjalan) bila ada baris yang
membutuhkannya. Ini harga untuk status yang sama dengan Finance; pengukurannya ikut uji ulang saat sumber pertama terdaftar.

### 33.17 Pengujian developer

Pada saat dibangun belum ada sumber terdaftar (`ACC-DEC-266`). Yang dapat dibuktikan runtime: ketersediaan sumber "belum
menyediakan antarmuka"; sebelas baris pembanding dengan sisi buku besar dari jurnal `Posted` akun bertanda; `Status`
`SourceIncomplete`/`NotReconciled`; daftar (b) memuat jurnal akun bertanda; validasi `400`/`404`; `403` tanpa
`ReadTaxTransaction` dan `200` dengannya; CSV; log tanpa rupiah dan nama. Jalur baris transaksi, tautan jurnal, status
setor, penyamaran ulang, batas waktu, dan kegagalan satu sumber dibuktikan ulang pada task antarmuka sumber pertama
(Finance), memakai data Finance yang sungguhan — skenario `F144`..`F152` bertanda "bergantung sumber". Data uji jurnal
akun bertanda di DB dev ditanyakan saat uji.

## 34. Amendment 7 Desember 2026 — Persetujuan Bertingkat Jurnal (ACC-FIN-004) — **approved** Rizki (`GATE-DESAIN-1207B`)

Dasar: `ACC-DEC-274`..`294` (approved Rizki 7 Desember 2026, `grill-me`), `295` (approved lewat pertanyaan desain),
turunan teknis `ACC-DEC-296` (disahkan `GATE-DESAIN-1207B`, 7 Desember 2026). Source acuan: `rizkiG` `cced136b`, `RizkiV2`
`e98987fda`. Arsitektur domain rumah sakit: `NOT_RUN` — kendali internal pembukuan atas jurnal Accounting sendiri; tidak
melintasi bounded context, tidak menyentuh tagihan, klaim, maupun keselamatan klinis. Mesin Workflow HR (`Wfl`) **tidak**
dipakai (`ACC-DEC-276`); modul sumber kejadian tidak berubah apa pun.

**Ringkasnya:** folder `JournalManagement/` menerima tabel ambang `AccJournalApprovalRule` (bukan folder `MasterData/`,
lihat bagian 34.5), controller baru `JournalApprovalRuleController` (Resource baru `JournalApprovalRule`: `Read`, `Create`, `Update`,
`Delete`; sembilan endpoint baseline master), dan layanan baru `AccJournalApprovalRuleService` (satu baris `AddScoped`
di blok Accounting `Program.cs`). Di sisi jurnal: tabel baru `AccJournalApprovalRound` (satu baris per putaran pengajuan
= potret aturan), dua kolom baru di `AccJournal` (`ApprovalRound`, `CurrentApprovalLevel`), dua kolom baru di
`AccJournalApproval` (`ApprovalRound`, `ApprovalLevel`) beserta dua index unik bersaring, dan empat endpoint baru di
`JournalController` untuk tingkat 2 dan 3 dengan dua aksi hak baru `Journal : ApproveLevel2` dan `ApproveLevel3`.
`AccJournalService` menilai jenjang saat jurnal masuk Menunggu Persetujuan, menegakkan urutan tingkat, satu orang satu
tingkat, dan kunci per jurnal. Satu migration `AddJournalApprovalLevels` dibuat Rizki sendiri. **Nilai `JournalStatus`
tidak bertambah** (`ACC-DEC-284`).

**Contoh ujung ke ujung.** Administrator Akuntansi membuka Master Data → Aturan Persetujuan Jurnal dan menambah tiga
ambang JU untuk RS Quilvian: mulai Rp 0 → 1 tingkat, mulai Rp 10.000.000 → 2 tingkat, mulai Rp 100.000.000 → 3 tingkat.
Admin Akses Role memberi `Journal : ApproveLevel2` ke Akuntansi × Manajer dan `Journal : ApproveLevel3` ke Keuangan ×
Direktur. 8 Desember 2026 Staf A membuat JU/2026/12/00031 senilai Rp 120.000.000 dan mengajukannya. Sistem membuka
putaran 1 dengan potret "JU, total Rp 120.000.000, ambang mulai Rp 100.000.000 → 3 tingkat" dan menjawab "Jurnal berhasil
diajukan dan membutuhkan 3 tingkat persetujuan." Supervisor B menyaring "Menunggu tindakan saya", membuka jurnal, menekan
Setujui → "Jurnal disetujui di tingkat 1 dari 3. Menunggu persetujuan tingkat 2." Manajer C (memegang tingkat 1 dan 2)
menekan Setujui → tingkat 2 tercatat. Direktur D menekan Setujui → "Jurnal disetujui di tingkat 3 dari 3 dan siap
disahkan."; status menjadi Disetujui. Manajer C mengesahkan seperti biasa. Bila Manajer C tadi menolak di tingkat 2
dengan alasan "akun beban salah", jurnal kembali Ditolak; Staf A memperbaiki dan mengajukan ulang, putaran 2 dimulai
dari tingkat 1 dengan aturan saat itu.

### 34.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Ambang persetujuan per jenis jurnal | Accounting — `JournalManagement` (menu dan rute di Master Data) | **Baru**: `AccJournalApprovalRule` | — |
| Putaran pengajuan beserta potret aturannya | Accounting — `JournalManagement` | **Baru**: `AccJournalApprovalRound` | — |
| Jurnal | Accounting — `JournalManagement` | **Diperbarui**: `AccJournal` + `ApprovalRound`, `CurrentApprovalLevel` | Tidak |
| Riwayat tindakan jurnal | Accounting — `JournalManagement` | **Diperbarui**: `AccJournalApproval` + `ApprovalRound`, `ApprovalLevel` | Tidak |
| Jenis jurnal | Accounting — `MasterData/JournalType` | Dibaca: kode, nama, status aktif; FK ambang dan potret. `RequiresApproval` tidak disentuh (`ACC-DEC-010`) | Tidak |
| Hak akses (Akses Role) | Platform Security — `SysActionAccess`, `SysAccessPolicy` | Dua aksi baru pada Resource `Journal`, satu Resource baru `JournalApprovalRule` — terdaftar lewat pemindaian atribut yang ada | Tidak |
| Pengguna | Platform Identity | Dibaca: nama pelaku untuk tampilan (pola `AmbilNamaAktorAsync` yang ada) | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum; FK ambang | Tidak |
| Mesin Workflow HR (`MstWorkflowDefinition`, `TrxWorkflowInstance`) | HR — `Wfl` | **Tidak dipakai** (`ACC-DEC-276`) | Tidak |

**Mengapa potret menjadi tabel sendiri, bukan kolom di riwayat.** Riwayat `AccJournalApproval` adalah daftar tindakan;
potret adalah keadaan satu putaran (jenis jurnal saat diajukan, total debit, ambang, jumlah tingkat). Menaruh lima kolom
yang hanya bermakna pada baris "Diajukan" membuat riwayat bercampur makna. Satu baris per putaran juga memberi index unik
alami `(JournalId, RoundNumber)` yang menolak pengajuan ganda.

**Mengapa folder master sendiri.** Ambang adalah master yang diatur Administrator dan berdiri di menu Master Data
(`ACC-DEC-290`), dengan Resource sendiri (`ACC-DEC-288`). Pola folder master Accounting (`MasterData/<Nama>/Controllers,
DTOs, Models, Services`) diikuti. Prefix `Acc` sudah terdaftar; tidak ada pendaftaran registry baru.

### 34.2 Class diagram — matriks ambang

```mermaid
classDiagram
    class JournalApprovalRuleController {
        <<Baru>>
        +GetFilterMetadata()
        +GetSummary(legalEntityId)
        +GetPaged(query)
        +GetOptions(legalEntityId, journalTypeId, onlyActive)
        +GetById(id)
        +Create(request)
        +Update(id, request)
        +UpdateStatus(id, request)
        +Delete(id)
    }
    class AccJournalApprovalRuleService {
        <<Baru>>
        +GetFilterMetadataAsync()
        +GetSummaryAsync(legalEntityId)
        +GetPagedAsync(query)
        +GetOptionsAsync(legalEntityId, journalTypeId, onlyActive)
        +GetByIdAsync(id)
        +CreateAsync(request, actor)
        +UpdateAsync(id, request, actor)
        +UpdateStatusAsync(id, request, actor)
        +DeleteAsync(id, actor)
        +TentukanJenjangAsync(db, legalEntityId, journalTypeId, totalDebit)$
        -PeriksaUrutanAsync(rule)
        -KunciAmbangAsync(legalEntityId, journalTypeId)
    }
    class AccJournalApprovalRule {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +JournalTypeId Guid
        +StartAmount decimal
        +RequiredApprovalLevels int
        +Description string?
        +IsActive bool
    }
    class AccJournalType {
        <<Sudah ada>>
    }
    class MstLegalEntity {
        <<Sudah ada, HR Master Data>>
    }
    JournalApprovalRuleController --> AccJournalApprovalRuleService
    AccJournalApprovalRuleService --> AccJournalApprovalRule
    AccJournalApprovalRule --> AccJournalType
    AccJournalApprovalRule --> MstLegalEntity
```

### 34.3 Class diagram — jenjang pada jurnal

```mermaid
classDiagram
    class JournalController {
        <<Diperbarui>>
        +GetPaged(query)
        +Approve(id)
        +Reject(id, request)
        +ApproveLevel2(id)
        +RejectLevel2(id, request)
        +ApproveLevel3(id)
        +RejectLevel3(id, request)
        -AmbilIzinAsync()
    }
    class AccJournalService {
        <<Diperbarui>>
        +GetPagedAsync(query, actor, izin)
        +SubmitAsync(id, actor, izin)
        +ApproveAsync(id, tingkat, actor, izin)
        +RejectAsync(id, tingkat, request, actor, izin)
        +PostAsync(id, actor, izin)
        +ReverseAsync(id, request, actor, izin)
        -MulaiPutaranAsync(jurnal, actor, sekarang)
        -KunciJurnalAsync(id)
        -TindakanTersedia(...)
    }
    class AccJournal {
        <<Diperbarui>>
        +ApprovalRound int
        +CurrentApprovalLevel int?
    }
    class AccJournalApprovalRound {
        <<Baru>>
        +Id Guid
        +JournalId Guid
        +RoundNumber int
        +JournalTypeId Guid
        +BasisAmount decimal
        +RuleStartAmount decimal?
        +RequiredApprovalLevels int
        +SubmittedBy Guid
        +SubmittedAt DateTime
    }
    class AccJournalApproval {
        <<Diperbarui>>
        +ApprovalRound int
        +ApprovalLevel int?
    }
    class AccJournalApprovalRuleService {
        <<Baru>>
        +TentukanJenjangAsync(...)$
    }
    class AccCostAllocationService {
        <<Sudah ada, tidak diubah>>
    }
    JournalController --> AccJournalService
    AccJournalService --> AccJournal
    AccJournalService --> AccJournalApprovalRound
    AccJournalService --> AccJournalApproval
    AccJournalService ..> AccJournalApprovalRuleService : nilai ambang, tanpa injeksi
    AccJournalApprovalRound --> AccJournal
    AccJournalApproval --> AccJournal
    AccCostAllocationService --> AccJournalService : SubmitAsync
```

`AccCostAllocationService` tidak disunting: jurnal `JA` diajukan lewat `SubmitAsync`, sehingga ikut dinilai matriks
tanpa perubahan di sana (`ACC-DEC-283`). `AccAccountingEventService` juga tidak disunting: `LangsungSahkan` tetap lewat
`SahkanDariKejadianAsync` tanpa putaran.

### 34.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccJournalApprovalRule` | Baru | `JournalManagement/Models/AccJournalApprovalRule.cs` | Satu ambang: badan hukum × jenis jurnal × nominal mulai → jumlah tingkat (1–3), keterangan, aktif | — | — |
| `AccJournalApprovalRuleConfiguration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRuleConfiguration.cs` | Tabel, `HasPrecision(18, 2)`, FK `Restrict`, unique bersaring (bagian 34.13) — pola `AccJournalTypeConfiguration` | — | — |
| `AccJournalApprovalRuleService` | Baru | `JournalManagement/Services/AccJournalApprovalRuleService.cs` | Sembilan layanan master (bagian 34.10) dan `public static TentukanJenjangAsync` (bagian 34.6). Satu baris `AddScoped` di blok Accounting `Program.cs` | `JournalApprovalRuleController`; static: `AccJournalService` | Tambah, ubah, status, hapus membuka transaksi + kunci advisory per badan hukum × jenis; baca tidak |
| `JournalApprovalRuleController` | Baru | `JournalManagement/Controllers/JournalApprovalRuleController.cs` | Sembilan endpoint, `[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", ..., ControllerName = "JournalApprovalRule")]`, log selain GET | — | — |
| `JournalApprovalRuleDtos` (berkas) | Baru | `JournalManagement/DTOs/JournalApprovalRuleDtos.cs` | `JournalApprovalRuleQuery`, `CreateJournalApprovalRuleRequest`, `UpdateJournalApprovalRuleRequest`, `UpdateJournalApprovalRuleStatusRequest`, `JournalApprovalRuleResponse`, `JournalApprovalRuleOptionResponse`, `JournalApprovalRuleSummaryResponse`, `JournalApprovalRuleDefaultFilterResponse`, `JournalApprovalRuleFilterMetadataResponse`, `JournalApprovalRuleDeleteResponse` — bentuk di `ACC-API-0.26` | — | — |
| `AccJournalApprovalRound` | Baru | `JournalManagement/Models/AccJournalApprovalRound.cs` | Satu putaran pengajuan = potret: jenis jurnal saat diajukan, total debit, nominal mulai ambang atau kosong, jumlah tingkat, pengaju, waktu. Tidak pernah diubah maupun dihapus | — | — |
| `AccJournalApprovalRoundConfiguration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRoundConfiguration.cs` | Unique `(JournalId, RoundNumber)`, FK `Restrict` — pola `AccJournalApprovalConfiguration` | — | — |
| `AccJournal` | Diperbarui | `JournalManagement/Models/AccJournal.cs` | + `ApprovalRound` (int, bawaan 0), + `CurrentApprovalLevel` (int?) | — | — |
| `AccJournalConfiguration` | Diperbarui | `.../JournalManagement/AccJournalConfiguration.cs` | + `ApprovalRound` `HasDefaultValue(0)` | — | — |
| `AccJournalApproval` | Diperbarui | `JournalManagement/Models/AccJournalApproval.cs` | + `ApprovalRound` (int, bawaan 0), + `ApprovalLevel` (int?) | — | — |
| `AccJournalApprovalConfiguration` | Diperbarui | `.../JournalManagement/AccJournalApprovalConfiguration.cs` | + `HasDefaultValue(0)`; + dua unique bersaring (bagian 34.8) | — | — |
| `JournalApprovalLevelState`, `JournalApprovalRoundOutcome` | Baru, enum | `JournalManagement/Enums/JournalApprovalLevelState.cs`, `JournalApprovalRoundOutcome.cs` | Keadaan tiap tingkat dan hasil putaran untuk tampilan; **dihitung**, tidak disimpan (bagian 34.9) | — | — |
| `JournalDtos` | Diperbarui | `JournalManagement/DTOs/JournalDtos.cs` | `JournalPagedQuery` + `AwaitingMyAction`; `JournalListResponse` + `CurrentApprovalLevel`, `RequiredApprovalLevels`; `JournalDetailResponse` + `ApprovalProgress`; `JournalApprovalResponse` + `ApprovalRound`, `ApprovalLevel`; DTO baru `JournalApprovalProgressResponse`, `JournalApprovalRoundResponse`, `JournalApprovalLevelResponse`; `JournalActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3` | — | — |
| `AccJournalService` | Diperbarui | `JournalManagement/Services/AccJournalService.cs` | `SubmitAsync`, `ReverseAsync`: putaran baru (bagian 34.6). `ApproveAsync`, `RejectAsync`: parameter `tingkat` (bagian 34.7). `SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`: kunci per jurnal (bagian 34.8). `GetPagedAsync`: saringan dan dua kolom (bagian 34.9). Pemetaan rincian + `TindakanTersedia` | `JournalController`, `AccCostAllocationService`, `AccAccountingEventService` | Keempat transisi membuka transaksi bila belum ada |
| `JournalController` | Diperbarui | `JournalManagement/Controllers/JournalController.cs` | + empat action tingkat 2/3 (bagian 34.11); `Approve`/`Reject` lama meneruskan `tingkat = 1`; `GetPaged` menilai hak hanya bila saringan dipakai; `AmbilIzinAsync` + dua hak | — | — |
| `Program.cs` | Diperbarui | `Program.cs` | + `builder.Services.AddScoped<...AccJournalApprovalRuleService>();` di blok CORPORATE - ACCOUNTING, sesudah baris `AccCostAllocationService` | — | — |

**Mengapa layanan baru, bukan `partial` layanan jenis jurnal.** Ambang punya controller, Resource, dan sembilan
endpoint sendiri; meletakkannya sebagai `partial` `AccJournalTypeService` akan memisahkan folder model dan layanannya.
Satu baris `AddScoped` di blok Accounting adalah pengecualian yang sudah disetujui untuk layanan fitur baru
(`ACC-DEC-198`, `256`). Penilaian ambang tetap `static` supaya `AccJournalService` tidak perlu menyuntikkan layanan lain.

### 34.5 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/JournalManagement/
├── Controllers/
│   ├── JournalApprovalRuleController.cs                 Baru (004-01)
│   └── JournalController.cs                             Diperbarui (+4 action, izin, saringan)
├── DTOs/
│   ├── JournalApprovalRuleDtos.cs                       Baru (004-01)
│   └── JournalDtos.cs                                   Diperbarui
├── Enums/
│   ├── JournalApprovalLevelState.cs                     Baru
│   └── JournalApprovalRoundOutcome.cs                   Baru
├── Models/
│   ├── AccJournal.cs                                    Diperbarui (+2 kolom)
│   ├── AccJournalApproval.cs                            Diperbarui (+2 kolom)
│   ├── AccJournalApprovalRound.cs                       Baru
│   └── AccJournalApprovalRule.cs                        Baru (004-01)
└── Services/
    ├── AccJournalApprovalRuleService.cs                 Baru (004-01)
    └── AccJournalService.cs                             Diperbarui

Repositories/Configurations/Corporate/AccountingManagement/
└── JournalManagement/
    ├── AccJournalConfiguration.cs                       Diperbarui
    ├── AccJournalApprovalConfiguration.cs               Diperbarui
    ├── AccJournalApprovalRoundConfiguration.cs          Baru
    └── AccJournalApprovalRuleConfiguration.cs           Baru (004-01)

Program.cs                                               Diperbarui (+1 baris AddScoped)

Migrations/
└── {timestamp}_AddJournalApprovalLevels.cs              Baru — dibuat Rizki sendiri
```

**Mengapa ambang di `JournalManagement/`, bukan `MasterData/JournalApprovalRule/`.** Rancangan awal menaruh ambang di
folder master. Saat `BE-ACC-FIN-004-01` dikerjakan, QBE Strict menolaknya dengan `QBE-MOD-002`. Penyebabnya, registry
kepemilikan memetakan folder bernama `MasterData` ke prefix `Mst`, sehingga entitas `Acc*` di sana dianggap salah
pemilik. Atas izin Rizki (7 Desember 2026) seluruh berkas ambang dipindah ke `JournalManagement/`. Rute
(`master-data/journal-approval-rules`), Tag, modul akses `ACCOUNTING_MASTER_DATA`, Resource `JournalApprovalRule`, dan
letak menu di frontend **tidak berubah**. `DbSet` tidak ditambahkan; tabel baru dibaca lewat `_db.Set<T>()` dan didaftarkan
konfigurasi (`ApplyConfigurationsFromAssembly`), pola `AccBudget` dan `AccAccountGroupLock`. Baris baru ditulis tanpa
komentar (kesepakatan kerja Rizki).

### 34.6 Menilai jenjang saat jurnal masuk Menunggu Persetujuan (`ACC-DEC-280`..`283`, `287`)

**`AccJournalApprovalRuleService.TentukanJenjangAsync(db, legalEntityId, journalTypeId, totalDebit, ct)`** — `static`,
mengembalikan `(JumlahTingkat, NominalMulai?)`:

1. Cari ambang `AccJournalApprovalRule` yang belum dihapus, **aktif**, dengan badan hukum dan jenis jurnal itu, dan
   `StartAmount <= totalDebit`; ambil yang `StartAmount`-nya terbesar.
2. Ada → `(RequiredApprovalLevels, StartAmount)`. Tidak ada → `(1, null)` (`ACC-DEC-282`).
3. Satu query `AsNoTracking`, memakai unique index `(LegalEntityId, JournalTypeId, StartAmount)`.

**`MulaiPutaranAsync(jurnal, actor, sekarang)`** — private di `AccJournalService`, dipanggil di dalam transaksi yang sama
dengan perpindahan ke `PendingApproval`:

1. `(n, mulai) = TentukanJenjangAsync(_db, jurnal.LegalEntityId, jurnal.JournalTypeId, jurnal.TotalDebit, ct)`.
   `TotalDebit` adalah kolom tersimpan yang selalu sama dengan jumlah baris debit (disusun ulang setiap simpan draft
   dan pembalikan); syarat 1 (`ACC-STATE-0.1` bagian 1.3) memastikan jurnal seimbang sebelum titik ini.
2. `jurnal.ApprovalRound += 1`; `jurnal.CurrentApprovalLevel = 1`.
3. Tambah `AccJournalApprovalRound` (`RoundNumber` = putaran baru, `JournalTypeId`, `BasisAmount = TotalDebit`,
   `RuleStartAmount = mulai`, `RequiredApprovalLevels = n`, `SubmittedBy`, `SubmittedAt`).
4. Riwayat `Submitted` ditulis dengan `ApprovalRound` = putaran baru, `ApprovalLevel = null`.
5. Pesan: `n = 1` → pesan lama; `n > 1` → "Jurnal berhasil diajukan dan membutuhkan {n} tingkat persetujuan." (untuk
   pembalikan: "Jurnal pembalik {nomor} berhasil dibuat dan menunggu {n} tingkat persetujuan.").

**Di mana dipanggil (`ACC-DEC-283` butir 4 — titik penilaian tunggal):**

| Jalur | Tempat | Catatan |
|---|---|---|
| Ajukan manual, draft kejadian, template berulang, `JT`, `SA` | `SubmitAsync`, sesudah sembilan syarat dan pemeriksaan control account, sebelum simpan | Ajukan ulang dari `Rejected` = putaran baru (`ACC-DEC-285`) |
| Jurnal alokasi `JA` | `SubmitAsync` lewat `AccCostAllocationService` | Tidak ada perubahan di layanan alokasi |
| Pembalik `JB` / penyesuaian `JP` | `ReverseAsync`, sesudah baris koreksi tersusun dan syarat kunci grup lolos, sebelum simpan | Jurnal koreksi lahir dengan `ApprovalRound = 1` |
| Kejadian `LangsungSahkan` | **Tidak** dipanggil | Draft → `Posted` tanpa putaran (`ACC-DEC-283` butir 3) |

**Contoh:** ambang JU aktif: Rp 0 → 1, Rp 10.000.000 → 2, Rp 100.000.000 → 3. JU Rp 9.999.999 → `(1, 0)`; Rp 10.000.000
→ `(2, 10.000.000)`; Rp 100.000.000 → `(3, 100.000.000)`. Bila ambang Rp 0 tidak ada, JU Rp 9.999.999 → `(1, null)`.

### 34.7 Setujui dan Tolak per tingkat (`ACC-DEC-277`, `279`, `284`..`286`, `291`, `296` butir 1–2)

Endpoint menentukan `tingkat`: `/approve` dan `/reject` = 1; `/approve/level-2` dan `/reject/level-2` = 2;
`/approve/level-3` dan `/reject/level-3` = 3. Hak sudah ditegakkan filter sebelum service dipanggil.

**`ApproveAsync(id, tingkat, actor, izin)`**

1. Penjaga badan hukum yang ada.
2. Buka transaksi bila belum ada; `KunciJurnalAsync(id)` (bagian 34.8); **baru** muat jurnal (lacak) beserta putaran
   berjalannya.
3. Tidak ada → `404`. `Rejected` → `409` (pesan lama). Bukan `PendingApproval` → `409` (pesan lama "tidak sedang menunggu
   persetujuan"), kecuali `Approved` pada `tingkat ≥ 2` → `409` "Jurnal sudah disetujui di semua tingkat. Muat ulang
   halaman." (`VAL-APR-15`).
4. `k = jurnal.CurrentApprovalLevel ?? 1`; `n = putaran?.RequiredApprovalLevels ?? 1` (jurnal tanpa putaran = 1 tingkat,
   `ACC-DEC-287` butir 4).
5. `tingkat > n` → `409` "Jurnal ini hanya membutuhkan {n} tingkat persetujuan." `tingkat < k` → `409` "Jurnal sudah
   berpindah ke tingkat {k} dari {n}. Muat ulang halaman." `tingkat > k` → `409` "Jurnal belum sampai di tingkat
   {tingkat}; saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman." (`VAL-APR-12`).
6. Pembuat (`CreateBy == actor`) → `403` pesan lama (`ACC-DEC-016`).
7. `jurnal.ApprovalRound > 0` dan ada riwayat `Approved` pada putaran itu oleh `actor` → `403` "Anda sudah menyetujui
   jurnal ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." (`ACC-DEC-279`, `VAL-APR-14`).
8. Tambah riwayat `Approved` (`ApprovalRound = jurnal.ApprovalRound`, `ApprovalLevel = tingkat`).
9. `tingkat == n` → `JournalStatus = Approved`, `ApprovedBy`/`ApprovedAt` = pelaku/sekarang, `CurrentApprovalLevel =
   null`. Selain itu → `CurrentApprovalLevel = tingkat + 1`, status tetap `PendingApproval`.
10. Simpan; commit. `23505` pada index unik riwayat → `409` "Jurnal baru saja diubah pengguna lain. Muat ulang halaman."
    (`VAL-APR-17`).
11. Pesan: `n = 1` → "Jurnal berhasil disetujui." (lama); `tingkat < n` → "Jurnal disetujui di tingkat {tingkat} dari
    {n}. Menunggu persetujuan tingkat {tingkat+1}."; `tingkat == n > 1` → "Jurnal disetujui di tingkat {n} dari {n} dan
    siap disahkan."

**`RejectAsync(id, tingkat, request, actor, izin)`**

1. Penjaga badan hukum; alasan dipangkas wajib 1–500 (pesan lama, `400`).
2. Transaksi + kunci per jurnal; muat.
3. `PendingApproval`: langkah 4–5 `ApproveAsync` berlaku sama (`tingkat` harus sama dengan tingkat berjalan). Riwayat
   `Rejected` dengan `ApprovalLevel = tingkat`.
4. `Approved`: hanya lewat `tingkat = 1` (`/reject`, `ACC-DEC-286` butir 2); `tingkat ≥ 2` → `409` `VAL-APR-15`. Riwayat
   `Rejected` dengan `ApprovalLevel = null` (ditolak sesudah seluruh tingkat setuju).
5. Status lain → `409` pesan lama.
6. `JournalStatus = Rejected`, `RejectionReason`, `CurrentApprovalLevel = null`; `ApprovalRound` **tidak** berubah —
   putaran berikutnya baru dibuka saat diajukan ulang.
7. Larangan pembuat dan larangan dua tingkat **tidak** diperiksa (`ACC-DEC-286` butir 3).

**Jurnal tanpa putaran** (`ApprovalRound = 0`, sudah menunggu atau disetujui saat rilis): Setujui lewat `/approve`
menulis riwayat `ApprovalRound = 0`, `ApprovalLevel = 1` lalu langsung `Approved`; endpoint tingkat 2/3 → `409`
"hanya membutuhkan 1 tingkat". Index unik (bersaring `ApprovalRound > 0`) tidak berlaku pada mereka; kunci per jurnal
tetap menjaga.

### 34.8 Kunci bersamaan (`ACC-DEC-291`, `296` butir 4)

**`KunciJurnalAsync(id)`** — `pg_advisory_xact_lock(hashtext('ACC_JURNAL_' || id))`, hanya pada Npgsql (pola
`AlokasikanNomorJurnalAsync` dan `KunciGrupBersamaAsync`). Diambil **sebelum** jurnal dibaca di `SubmitAsync`,
`ApproveAsync`, `RejectAsync`, dan `PostAsync`; dilepas saat transaksi selesai.

| Urutan kejadian | Hasil |
|---|---|
| B dan C (tingkat 1) menekan Setujui bersamaan | Yang kedua menunggu, lalu membaca tingkat 2 → `409` "sudah berpindah ke tingkat 2" — tidak pernah dihitung sebagai tingkat 2 |
| Setujui tingkat 1 dan Tolak tingkat 1 bersamaan | Yang kedua membaca keadaan sesudah yang pertama → `409` |
| Tolak jurnal `Approved` dan Sahkan bersamaan | Yang kedua membaca status baru → `409` pesan lama |
| Ajukan ganda (dua tab) | Yang kedua membaca `PendingApproval` → `409` pesan lama; unique `(JournalId, RoundNumber)` menjadi jaring kedua |

**Jaring kedua di database** (`AccJournalApproval`, bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0`):

| Index | Menjamin |
|---|---|
| Unique `(JournalId, ApprovalRound, ApprovalLevel)` | Satu persetujuan per tingkat per putaran |
| Unique `(JournalId, ApprovalRound, ActionBy)` | Satu orang satu tingkat per putaran (`ACC-DEC-279`) |

Dengan `PostAsync` ikut mengambil kunci per jurnal, sisa kecil ACC-FIN-007 (dua Sahkan pada detik yang sama tercatat dua
kali di riwayat) ikut tertutup. Kunci per jurnal dan kunci grup (`KunciGrupBersamaAsync`) berbeda kunci dan tidak saling
menunggu; urutannya di `PostAsync`: kunci jurnal dulu, lalu kunci grup.

### 34.9 Tindakan tersedia, saringan, dan rincian (`ACC-DEC-289`, `292`)

**`JournalActorPermissions`** bertambah `CanApproveLevel2`, `CanApproveLevel3`, dinilai `AmbilIzinAsync` lewat
`HasAccessAsync(User, "Journal", "ApproveLevel2"/"ApproveLevel3")`. Pembantu `BolehTingkat(k)`: `k = 1` → `CanApprove`;
`2` → `CanApproveLevel2`; `3` → `CanApproveLevel3`.

**`TindakanTersedia`** — nama tindakan tidak berubah (`approve`, `reject`, ...). Frontend memilih alamat dari
`ApprovalProgress.CurrentLevel`. Hanya kasus `PendingApproval` yang berubah:

| Kondisi | Tindakan |
|---|---|
| `BolehTingkat(k)` dan bukan pembuat dan belum menyetujui tingkat lain pada putaran berjalan | `approve` |
| `BolehTingkat(k)` | `reject` |
| `Approved` | `post` bila `CanPost`; `reject` bila `CanApprove` — tidak berubah |

**Saringan "Menunggu tindakan saya"** — `JournalPagedQuery.AwaitingMyAction = true`. Controller menilai tiga hak tingkat
hanya bila saringan ini dipakai. Service menambah syarat: `JournalStatus = PendingApproval`; `(CurrentApprovalLevel ?? 1)`
termasuk tingkat yang haknya dipegang; `CreateBy ≠ actor`; tidak ada riwayat `Approved` oleh `actor` pada `ApprovalRound`
jurnal itu (hanya bila `ApprovalRound > 0`). Pengguna tanpa satu pun hak tingkat mendapat daftar kosong (`200`), bukan
`403`. Saringan lain (tanggal, jenis, cari) tetap berlaku bersama.

**Daftar** — `JournalListResponse.CurrentApprovalLevel` dan `RequiredApprovalLevels` terisi hanya bila status
`PendingApproval` (`?? 1` untuk jurnal tanpa putaran; `RequiredApprovalLevels` dibaca dari baris putaran berjalan lewat
subquery). Status lain: keduanya `null`.

**Rincian** — `JournalDetailResponse.ApprovalProgress`:

| Isian | Isi |
|---|---|
| `CurrentRound` | `AccJournal.ApprovalRound` |
| `CurrentLevel` | Tingkat yang menunggu; hanya saat `PendingApproval` (`?? 1`) |
| `RequiredLevels` | Jumlah tingkat putaran berjalan; `1` bila jurnal `PendingApproval`/`Approved` tanpa putaran; `null` bila belum pernah diajukan |
| `HasSnapshot` | `false` untuk jurnal yang menunggu atau disetujui tanpa putaran (tampil 1 tingkat tanpa keterangan ambang, `ACC-DEC-292` butir 4) |
| `Rounds` | Seluruh putaran, terbaru di atas. Per putaran: nomor, jenis jurnal (kode, nama) saat diajukan, `BasisAmount`, `RuleStartAmount`, `RequiredLevels`, pengaju (nama), waktu, `Outcome`, penolakan (tingkat atau kosong, pelaku, waktu, alasan), dan `Levels` 1..N |
| `Levels[]` | `Level`, `State` (`Approved`/`Waiting`/`Rejected`/`NotReached`), pelaku (nama), waktu, alasan — tanpa nama calon penyetuju (`ACC-DEC-292` butir 2) |

`Outcome` dan `State` **dihitung** dari baris putaran dan riwayat, tidak disimpan. Aturannya: tingkat dengan riwayat
`Approved` → `Approved`; tingkat dengan riwayat `Rejected` → `Rejected`; tingkat sama dengan `CurrentLevel` pada putaran
berjalan yang masih menunggu → `Waiting`; selebihnya `NotReached`. Putaran dengan riwayat `Rejected` → `Rejected`;
putaran yang seluruh tingkatnya `Approved` → `Approved`; selebihnya `InProgress`. Riwayat lama (`Approvals`) tetap
dikirim seperti sekarang, kini dengan `ApprovalRound` dan `ApprovalLevel`.

### 34.10 Matriks ambang — sembilan endpoint (`ACC-DEC-281`, `288`, `290`, `294`, `295`, `296` butir 5)

| Layanan | Aturan |
|---|---|
| `GetFilterMetadataAsync` | Saringan bawaan (`IsActive = null`, `Search = null`, `JournalTypeId = null`, urut `journalTypeCode` naik), ukuran halaman `10/25/50/100`, kolom urut (`journalTypeCode`, `startAmount`, `requiredApprovalLevels`, `updateDateTime`), pilihan tingkat `[1, 2, 3]`, `MaxApprovalLevels = 3` |
| `GetSummaryAsync(legalEntityId)` | Jumlah ambang, aktif, nonaktif; jumlah jenis jurnal ber-ambang aktif; jumlah jenis jurnal aktif **tanpa** ambang aktif (= 1 tingkat) |
| `GetPagedAsync(query)` | Ambang belum dihapus pada badan hukum itu; saring jenis, status, cari kode/nama jenis; urutan sekunder selalu `StartAmount` naik. `NextStartAmount` = nominal mulai ambang aktif berikutnya pada jenis yang sama (kosong untuk ambang tertinggi atau ambang nonaktif) |
| `GetOptionsAsync(legalEntityId, journalTypeId?, onlyActive = true)` | Label "{kode jenis} mulai Rp {nominal} → {n} tingkat" |
| `GetByIdAsync(id)` | `404` bila tidak ada atau dihapus |
| `CreateAsync` | Transaksi + `KunciAmbangAsync` (`pg_advisory_xact_lock(hashtext('ACC_AMBANG_{LegalEntityId}_{JournalTypeId}'))`); validasi `VAL-APR-01`..`08`; bila aktif, `PeriksaUrutanAsync`; simpan |
| `UpdateAsync` | Badan hukum dan jenis jurnal **tidak** dapat diubah (tidak ada di request). Nominal mulai, jumlah tingkat, keterangan, aktif. Kunci yang sama; kembar dan urutan diperiksa terhadap ambang lain |
| `UpdateStatusAsync` | Mengaktifkan → `PeriksaUrutanAsync`; menonaktifkan tanpa pemeriksaan (`ACC-DEC-295` butir 3) |
| `DeleteAsync` | Tandai hapus (`IsDelete`, `DeleteBy`, `DeleteDateTime`); tidak pernah ditolak karena "dipakai" — potret menyalin nilai, tidak merujuk baris ambang |
| `PeriksaUrutanAsync(rule)` | Di antara ambang aktif belum dihapus pada badan hukum × jenis yang sama (selain dirinya): ada ambang dengan nominal mulai **lebih kecil** dan tingkat **lebih banyak**, atau nominal mulai **lebih besar** dan tingkat **lebih sedikit** → `409` `VAL-APR-08` menyebut ambang pertama yang bertentangan |

**Ambang nonaktif** diperlakukan seperti tidak ada oleh `TentukanJenjangAsync` dan oleh pemeriksaan urutan, tetapi
tetap menghalangi ambang kembar (unique bersaring `IsDelete = false`) — admin mengaktifkan ulang, bukan membuat ganda.
Seluruh perubahan berlaku untuk pengajuan berikutnya saja (`ACC-DEC-294`); jurnal yang menunggu dilindungi putarannya.

### 34.11 Hak akses (`ACC-DEC-277`, `278`, `286`, `288`)

| Endpoint | Hak | `AccessAction` |
|---|---|---|
| `POST journals/{id}/approve`, `/reject` (lama, kini tingkat 1) | `Journal : Approve` | Tidak berubah |
| `POST journals/{id}/approve/level-2` | `Journal : ApproveLevel2` | `("ApproveLevel2", "Approve Journal Level 2", Description = "Menyetujui jurnal di tingkat 2", AccessType = AccessTypes.Update, SortOrder = 9)` |
| `POST journals/{id}/reject/level-2` | `Journal : ApproveLevel2` | Sama, Description "Menolak jurnal di tingkat 2 beserta alasannya" |
| `POST journals/{id}/approve/level-3` | `Journal : ApproveLevel3` | `("ApproveLevel3", "Approve Journal Level 3", Description = "Menyetujui jurnal di tingkat 3", AccessType = AccessTypes.Update, SortOrder = 10)` |
| `POST journals/{id}/reject/level-3` | `Journal : ApproveLevel3` | Sama, Description "Menolak jurnal di tingkat 3 beserta alasannya" |
| `GET journals` dengan `awaitingMyAction` | `Journal : Read` (tidak berubah) | Tidak berubah |
| `GET master-data/journal-approval-rules/filters/metadata`, `/summary`, `/`, `/options`, `/{id}` | `JournalApprovalRule : Read` | `("Read", "Read Journal Approval Rule", AccessType = AccessTypes.Read, SortOrder = 1)` |
| `POST master-data/journal-approval-rules` | `JournalApprovalRule : Create` | `("Create", "Create Journal Approval Rule", AccessType = AccessTypes.Create, SortOrder = 2)` |
| `PUT .../{id}`, `PATCH .../{id}/status` | `JournalApprovalRule : Update` | `("Update", "Update Journal Approval Rule", AccessType = AccessTypes.Update, SortOrder = 3)`; Description membedakan ubah dan status |
| `DELETE .../{id}` | `JournalApprovalRule : Delete` | `("Delete", "Delete Journal Approval Rule", AccessType = AccessTypes.Delete, SortOrder = 4)` |

`[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", moduleName: "Accounting Master Data", displayName: "Journal
Approval Rule", AreaName = "Corporate", ControllerName = "JournalApprovalRule", Description = "Corporate accounting
master data journal approval rule", SortOrder = …)]` — `SortOrder` = nilai berikutnya sesudah controller master
Accounting terakhir, diperiksa saat build. Tags: `Corporate / Accounting / Master Data / Journal Approval Rule`.

Kedua aksi tingkat ditegakkan endpoint sendiri, sehingga tidak perlu `AccessExplicitPermission` dan tidak ada endpoint
tanpa `[AccessPermission]` (registry hak tetap fail-closed). Aksi baru terdaftar lewat pemindaian atribut yang ada;
**tidak** ada `SysAccessPolicy` yang dibuat otomatis — pemberian hak adalah langkah admin Akses Role.

### 34.12 Pencatatan audit (`ACC-DEC-288` butir 3)

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `Journal.Approve`, `Journal.Reject` (lama) | Setiap tingkat, berhasil (`InfoAsync`) atau ditolak (`WarningAsync`) — keempat endpoint baru memakai nama aksi yang sama | Pesan hasil yang memuat tingkat ("… disetujui di tingkat 2 dari 3 …"); penolakan: pesan galat | Nominal jurnal — tidak berubah dari log jurnal sekarang |
| `JournalApprovalRule.Create` (**baru**) | Tambah ambang | "Ambang persetujuan {kode jenis} {badan hukum} mulai Rp {nominal} → {n} tingkat ditambahkan (aktif/nonaktif)." | — |
| `JournalApprovalRule.Update` (**baru**) | Ubah ambang | "Ambang persetujuan {kode jenis} {badan hukum}: mulai Rp {lama} → Rp {baru}; {n lama} → {n baru} tingkat; aktif {lama} → {baru}." — hanya bagian yang berubah | — |
| `JournalApprovalRule.UpdateStatus` (**baru**) | Aktifkan/nonaktifkan | "Ambang persetujuan {kode jenis} mulai Rp {nominal} diaktifkan/dinonaktifkan." | — |
| `JournalApprovalRule.Delete` (**baru**) | Hapus | "Ambang persetujuan {kode jenis} mulai Rp {nominal} → {n} tingkat dihapus." | — |
| GET ambang, GET jurnal | **Tidak dicatat** — konvensi GET | — | — |

Isi wajib ditulis di **teks pesan** karena `LoggerService` tidak menyimpan objek muatan. Riwayat tindakan jurnal
(`AccJournalApproval`) dan potret (`AccJournalApprovalRound`) adalah data bisnis untuk layar dan tidak pernah diubah atau
dihapus; ambang tidak punya tabel riwayat — riwayat perubahannya dibaca dari log (`ACC-DEC-294` butir 3).

### 34.13 Status model dan migration

| Tabel | Status | Kolom | Index / unique | Perilaku hapus | Migration |
|---|---|---|---|---|---|
| `AccJournalApprovalRule` | **Baru** | `Id`, `LegalEntityId`, `JournalTypeId`, `StartAmount` numeric(18,2), `RequiredApprovalLevels` int, `Description` varchar(500)?, `IsActive` bool + `IdentityModel` | Unique `(LegalEntityId, JournalTypeId, StartAmount)` bersaring `"IsDelete" = false`; index `JournalTypeId` | FK badan hukum, jenis jurnal `Restrict` | `AddJournalApprovalLevels` |
| `AccJournalApprovalRound` | **Baru** | `Id`, `JournalId`, `RoundNumber` int, `JournalTypeId`, `BasisAmount` numeric(18,2), `RuleStartAmount` numeric(18,2)?, `RequiredApprovalLevels` int, `SubmittedBy`, `SubmittedAt` + `IdentityModel` | Unique `(JournalId, RoundNumber)`; index `JournalTypeId` | FK jurnal, jenis jurnal `Restrict` | `AddJournalApprovalLevels` |
| `AccJournal` | **Diperbarui** | + `ApprovalRound` int NOT NULL bawaan `0`; + `CurrentApprovalLevel` int NULL | Tidak ada index baru (`JournalStatus` sudah ber-index) | Tidak berubah | `AddJournalApprovalLevels` |
| `AccJournalApproval` | **Diperbarui** | + `ApprovalRound` int NOT NULL bawaan `0`; + `ApprovalLevel` int NULL | + unique `(JournalId, ApprovalRound, ApprovalLevel)` dan unique `(JournalId, ApprovalRound, ActionBy)`, keduanya bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0` | Tidak berubah | `AddJournalApprovalLevels` |
| `AccJournalType`, `AccJournalLine`, `AccAccountingEvent` | Sudah ada | Tidak berubah | Tidak berubah | Tidak berubah | — |

Rincian kolom: `erd/data-dictionary.md` bagian 29.

### 34.14 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddJournalApprovalLevels` |
| Isi `Up` | Dua `CreateTable` (`AccJournalApprovalRule`, `AccJournalApprovalRound`) beserta FK dan index; empat `AddColumn` (`AccJournal.ApprovalRound` bawaan 0, `AccJournal.CurrentApprovalLevel`, `AccJournalApproval.ApprovalRound` bawaan 0, `AccJournalApproval.ApprovalLevel`); dua `CreateIndex` unik bersaring pada `AccJournalApproval` |
| Isi `Down` | Buang dua index, empat kolom, lalu dua tabel (putaran dulu) |
| Urutan | Sesudah migration terakhir yang sudah diterapkan (`AddCostAllocation` saat desain); tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Kolom baru berbawaan konstanta (PostgreSQL menambahkannya tanpa menulis ulang tabel); tabel baru kosong; aplikasi lama tidak membaca kolom baru |
| Pengisian data lama | **Tidak ada** (`ACC-DEC-287` butir 4). Seluruh jurnal lama `ApprovalRound = 0`, `CurrentApprovalLevel = NULL` = jurnal tanpa potret, dianggap 1 tingkat; riwayat lama `ApprovalRound = 0` tidak terjaring index unik |
| Langkah mundur | `Down` membuang tabel dan kolom; ambang dan potret hilang, jurnal dan saldo tidak terpengaruh. **Sebelum mundur**, pastikan tidak ada jurnal Menunggu Persetujuan dengan tingkat berjalan ≥ 2 — kode lama akan menyetujuinya dalam satu langkah. Kode aplikasi dikembalikan bersama |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add` dan menerapkannya; izin ditanyakan saat `plan-module-delivery`. Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November dan 1 Desember 2026). Migration yang terbentuk harus hanya berisi isi `Up` di atas |
| Urutan nyala | Migration diterapkan dulu, baru backend baru dinyalakan — Ajukan, Setujui, dan daftar jurnal membaca kolom baru |

### 34.15 Data master awal

Tidak ada. Tabel ambang mulai kosong = setiap jurnal 1 tingkat = perilaku hari ini (`ACC-DEC-282`). Seeder jenis jurnal
tidak disentuh. Langkah operasional sesudah rilis, **bukan** kartu kode:

1. Admin Akses Role memberi `JournalApprovalRule : Read/Create/Update/Delete` ke Departemen × Jabatan Accounting
   Administrator, dan `Read` ke Auditor bila diinginkan.
2. Admin Akses Role memberi `Journal : ApproveLevel2` dan `Journal : ApproveLevel3` ke Departemen × Jabatan yang
   ditetapkan pimpinan keuangan (usulan: Manajer Akuntansi dan pimpinan keuangan, `ACC-DEC-278` butir 3). Pemegang hak
   tingkat juga perlu `Journal : Read` dan `LegalEntity : Read` untuk membuka layar jurnal.
3. Administrator Akuntansi mengisi ambang per jenis jurnal sesuai kebijakan tertulis. Ambang hanya diisi **sesudah**
   langkah 2, supaya tidak ada jurnal yang tertahan tanpa pemegang hak.

### 34.16 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Menumpang `TrxWorkflowInstance`/`MstWorkflowDefinition`, lifecycle handler | `ACC-DEC-276` |
| Status jurnal baru per tingkat | `ACC-DEC-284` |
| Jabatan, Departemen, atau nama orang di matriks | `ACC-DEC-277` butir 3 |
| Tingkat ke-4 dan seterusnya | `ACC-DEC-278` |
| Isian `level` di badan Setujui/Tolak; satu endpoint dengan pemeriksaan hak manual; `AccessExplicitPermission` | Endpoint per tingkat membuat filter hak yang ada menegakkan tingkatnya dan alamatnya sekaligus menjadi "tingkat yang dilihat" (`ACC-DEC-296` butir 1–2) |
| Rujukan potret ke baris ambang (`RuleId`) | Ambang dapat diubah atau dihapus sesudahnya; potret menyalin nilai (`ACC-DEC-287`) |
| Kolom potret di riwayat `AccJournalApproval` | Bagian 34.1 |
| Riwayat ambang berversi, masa berlaku, persetujuan perubahan ambang | `ACC-DEC-294` |
| Kolom "proses" pada matriks untuk anggaran/tutup periode | `ACC-DEC-293` |
| Kotak masuk, notifikasi, eskalasi, delegasi | `ACC-DEC-276` butir 4, `289` butir 4 |
| Nama calon penyetuju di rincian jurnal | `ACC-DEC-292` butir 2 |
| Menilai ulang jurnal yang menunggu saat ambang berubah atau saat rilis | `ACC-DEC-287` |
| Mengubah `AccCostAllocationService`, `AccAccountingEventService`, `RequiresApproval` jenis jurnal | Bagian 34.3, `ACC-DEC-010` |
| `DbSet` baru | Bagian 34.5 |

### 34.17 Pengujian developer

Skenario `F156`..`F177` di `testing/acceptance-test-matrix.md` bagian 13, lewat API dan layar terhadap DB dev, tanpa SQL
tulis dan tanpa automated test (`ACC-DEC-081`). Kebutuhan data dan izin:

| Kebutuhan | Mengapa | Izin |
|---|---|---|
| Tiga akun penyetuju berbeda (tingkat 1, tingkat 2, tingkat 3) selain pembuat | Satu orang satu tingkat; pembuat dilarang | Rizki — pemberian hak lewat Akses Role. **Perhatian:** `POST` role-access menimpa **seluruh** policy pasangan Departemen × Jabatan itu; pasangan uji dibuat khusus, bukan pasangan yang dipakai orang |
| Ambang uji pada jenis jurnal yang jarang dipakai, dihapus (tanda) sesudah uji | Ambang JU asli memengaruhi pengajuan orang lain selama uji | Rizki |
| Jurnal JU uji yang diajukan, disetujui bertingkat, lalu ditolak atau disahkan | Riwayat persetujuan dan putaran permanen (tidak dapat dihapus lewat API); jurnal yang disahkan permanen | Rizki; jalur sah `Posted` dapat berstatus `SOURCE VERIFIED` bila izin tidak diberikan |
| Klik bersamaan | Dua permintaan paralel dari skrip | Tanpa izin khusus (jurnal uji yang sama) |

## 35. Amendment 8 Desember 2026 — Persetujuan Bertingkat Anggaran dan Tutup Periode (ACC-FIN-028) — **approved** Rizki (`GATE-DESAIN-1208`)

Dasar: `ACC-DEC-297`..`305` (approved Rizki 8 Desember 2026, `grill-me`), turunan teknis `ACC-DEC-306` (disahkan
`GATE-DESAIN-1208`, 8 Desember 2026). Pola yang diwarisi: bagian 34 (ACC-FIN-004, `ACC-DEC-293` butir 2). Source acuan: `rizkiG` `a1e6a093`,
`RizkiV2` `098647754`. Arsitektur domain rumah sakit: `NOT_RUN` — kendali internal pembukuan atas anggaran dan penutupan
periode milik Accounting sendiri; tidak melintasi bounded context, tidak menyentuh tagihan, klaim, maupun keselamatan
klinis. Mesin Workflow HR tidak dipakai (`ACC-DEC-276`); modul lain tidak berubah apa pun.

**Ringkasnya:** satu tabel pengaturan baru `AccApprovalLevelSetting` (badan hukum × proses → jumlah tingkat 1–3) yang
dikelola lewat dua endpoint baru di `JournalApprovalRuleController` (Resource `JournalApprovalRule` yang sudah ada). Di
sisi anggaran: tabel baru `AccBudgetApprovalRound` (potret per putaran), dua kolom baru di `AccBudget` dan di
`AccBudgetApproval`, empat endpoint tingkat 2/3 dengan hak baru `Budget : ApproveLevel2`/`ApproveLevel3`. Di sisi
penutupan periode: tabel baru `AccPeriodClosingApprovalRound`, dua kolom baru di `AccAccountingPeriod` dan di
`AccPeriodClosingApproval`, empat endpoint tingkat 2/3 dengan hak baru `AccountingPeriod : ApproveLevel2`/`ApproveLevel3`,
kunci per periode, dan tindakan tersedia yang kini dihitung backend. Satu migration
`AddBudgetAndPeriodClosingApprovalLevels`, dibuat Rizki sendiri. **Nilai `BudgetStatus` dan `AccountingPeriodStatus`
tidak bertambah**; **nol baris `Program.cs`**.

**Contoh ujung ke ujung.** Administrator Akuntansi membuka Master Data → Aturan Persetujuan dan mengisi untuk RS
Quilvian: Anggaran 3 tingkat, Penutupan Periode 2 tingkat. Admin Akses Role memberi `Budget : ApproveLevel2` ke Keuangan ×
Manajer Keuangan, `Budget : ApproveLevel3` ke Direksi × Direktur Utama, dan `AccountingPeriod : ApproveLevel2` ke Keuangan ×
Direktur Keuangan. Staf Anggaran E mengajukan Anggaran 2027 versi 2 → "Anggaran 2027 versi 2 diajukan dan membutuhkan 3
tingkat persetujuan." Supervisor F (`Budget : Approve`) menyetujui → "… disetujui di tingkat 1 dari 3. Menunggu persetujuan
tingkat 2." Manajer Keuangan G dan Direktur Utama H menyusul; pada tingkat 3 versi 2 menjadi Disetujui dan versi 1 menjadi
Digantikan. Di akhir Januari 2027, Manajer Akuntansi J mengajukan penutupan Januari → "… membutuhkan 2 tingkat
persetujuan." Accounting Director K menyetujui tingkat 1; Januari **tetap** Menunggu Persetujuan Penutupan dan tetap
menolak jurnal. Direktur Keuangan L menyetujui tingkat 2 → Januari menjadi Tutup Sementara. Bila L menolak dengan alasan
"rekonsiliasi kas kecil belum dilampirkan", Januari kembali Terbuka; J memperbaiki dan mengajukan ulang, putaran 2 dimulai
dari tingkat 1.

### 35.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Jumlah tingkat per badan hukum × proses | Accounting — `JournalManagement` (rute dan menu di Master Data, Resource `JournalApprovalRule`) | **Baru**: `AccApprovalLevelSetting` | — |
| Ambang persetujuan jurnal | Accounting — `JournalManagement` | Tidak disentuh (`ACC-DEC-293` butir 1: tanpa kolom proses) | Tidak |
| Anggaran | Accounting — `Budget` | **Diperbarui**: `AccBudget` + `ApprovalRound`, `CurrentApprovalLevel` | Tidak |
| Putaran pengajuan anggaran | Accounting — `Budget` | **Baru**: `AccBudgetApprovalRound` | — |
| Riwayat tindakan anggaran | Accounting — `Budget` | **Diperbarui**: `AccBudgetApproval` + `ApprovalRound`, `ApprovalLevel` | Tidak |
| Periode akuntansi | Accounting — `AccountingPeriod` | **Diperbarui**: `AccAccountingPeriod` + `ClosingApprovalRound`, `CurrentClosingApprovalLevel` | Tidak |
| Putaran pengajuan penutupan | Accounting — `AccountingPeriod` | **Baru**: `AccPeriodClosingApprovalRound` | — |
| Riwayat penutupan periode | Accounting — `AccountingPeriod` | **Diperbarui**: `AccPeriodClosingApproval` + `ApprovalRound`, `ApprovalLevel` | Tidak |
| Kosakata jejak tingkat | Accounting — `JournalManagement/Enums` | **Dipakai ulang**: `JournalApprovalLevelState`; `JournalApprovalRoundOutcome` **Diperbarui** + nilai `Withdrawn` | Tidak |
| Hak akses (Akses Role) | Platform Security | Dua aksi baru pada Resource `Budget`, dua pada `AccountingPeriod`; label tampilan Resource `JournalApprovalRule` | Tidak |
| Pengguna | Platform Identity | Dibaca: nama pelaku (pola `AmbilNamaAktorAsync`) | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum; FK pengaturan | Tidak |
| Mesin Workflow HR | HR — `Wfl` | **Tidak dipakai** (`ACC-DEC-276`) | Tidak |

**Mengapa satu tabel pengaturan dengan kolom proses, bukan kolom di tabel ambang jurnal.** `ACC-DEC-293` butir 1 mengunci
matriks jurnal tanpa kolom proses dan dengan jenis jurnal wajib. Anggaran dan penutupan tidak punya jenis maupun nominal
(`ACC-DEC-299`, `300`), sehingga bentuknya cukup satu angka per badan hukum × proses. Satu tabel untuk dua proses
menghindari dua tabel berisi satu kolom yang sama, dan diletakkan di `JournalManagement` karena controller, layanan, dan
Resource yang mengelolanya ada di sana (`ACC-DEC-303`).

**Mengapa putaran menjadi tabel sendiri per proses.** Alasan bagian 34.1 berlaku sama: riwayat adalah daftar tindakan,
potret adalah keadaan satu putaran (jumlah tingkat yang dibekukan, pengaju, waktu), dan putaran lama tetap harus
menunjukkan "3 tingkat, ditolak di tingkat 2" walau pengaturan sudah berubah. Index unik `(induk, RoundNumber)` menjadi
jaring pengajuan ganda.

### 35.2 Class diagram — pengaturan jumlah tingkat

```mermaid
classDiagram
    class JournalApprovalRuleController {
        <<Diperbarui>>
        +GetProcessLevels(legalEntityId)
        +UpdateProcessLevel(request)
    }
    class AccJournalApprovalRuleService {
        <<Diperbarui>>
        +GetProcessLevelsAsync(legalEntityId)
        +UpdateProcessLevelAsync(request, actor)
        +TentukanJumlahTingkatProsesAsync(db, legalEntityId, proses)$
        -KunciPengaturanAsync(legalEntityId, proses)
    }
    class AccApprovalLevelSetting {
        <<Baru>>
        +Id Guid
        +LegalEntityId Guid
        +ApprovalProcess ApprovalLevelProcess
        +RequiredApprovalLevels int
    }
    class ApprovalLevelProcess {
        <<Baru, enum>>
        Budget = 1
        PeriodClosing = 2
    }
    class MstLegalEntity {
        <<Sudah ada, HR Master Data>>
    }
    JournalApprovalRuleController --> AccJournalApprovalRuleService
    AccJournalApprovalRuleService --> AccApprovalLevelSetting
    AccApprovalLevelSetting --> MstLegalEntity
    AccApprovalLevelSetting --> ApprovalLevelProcess
```

### 35.3 Class diagram — jenjang anggaran

```mermaid
classDiagram
    class BudgetController {
        <<Diperbarui>>
        +Approve(id)
        +Reject(id, request)
        +ApproveLevel2(id)
        +RejectLevel2(id, request)
        +ApproveLevel3(id)
        +RejectLevel3(id, request)
        -AmbilIzinAsync()
    }
    class AccBudgetService {
        <<Diperbarui, partial>>
        +GetPagedAsync(query)
        +SubmitAsync(id, actor, izin)
        +WithdrawAsync(id, actor, izin)
        +ApproveAsync(id, tingkat, actor, izin)
        +RejectAsync(id, tingkat, request, actor, izin)
        -MulaiPutaranAsync(anggaran, actor, sekarang)
        -SusunKemajuanPersetujuan(...)
        -TindakanTersedia(...)
    }
    class AccBudget {
        <<Diperbarui>>
        +ApprovalRound int
        +CurrentApprovalLevel int?
    }
    class AccBudgetApprovalRound {
        <<Baru>>
        +Id Guid
        +BudgetId Guid
        +RoundNumber int
        +RequiredApprovalLevels int
        +SubmittedBy Guid
        +SubmittedAt DateTime
    }
    class AccBudgetApproval {
        <<Diperbarui>>
        +ApprovalRound int
        +ApprovalLevel int?
    }
    class AccJournalApprovalRuleService {
        <<Diperbarui>>
        +TentukanJumlahTingkatProsesAsync(...)$
    }
    BudgetController --> AccBudgetService
    AccBudgetService --> AccBudget
    AccBudgetService --> AccBudgetApprovalRound
    AccBudgetService --> AccBudgetApproval
    AccBudgetService ..> AccJournalApprovalRuleService : baca jumlah tingkat, tanpa injeksi
    AccBudgetApprovalRound --> AccBudget
    AccBudgetApproval --> AccBudget
```

### 35.4 Class diagram — jenjang penutupan periode

```mermaid
classDiagram
    class AccountingPeriodController {
        <<Diperbarui>>
        +GetChecklist(id)
        +GetClosingHistory(id)
        +ApproveClosing(id, request)
        +RejectClosing(id, request)
        +ApproveClosingLevel2(id, request)
        +RejectClosingLevel2(id, request)
        +ApproveClosingLevel3(id, request)
        +RejectClosingLevel3(id, request)
        -AmbilIzinPenutupanAsync()
    }
    class AccPeriodClosingService {
        <<Diperbarui>>
        +GetChecklistAsync(id, izin)
        +GetClosingHistoryAsync(id)
        +SubmitClosingAsync(id, request, actor)
        +ApproveClosingAsync(id, tingkat, request, actor)
        +RejectClosingAsync(id, tingkat, request, actor)
        -JalankanBerkunciAsync(id, kerja)
        -MulaiPutaranAsync(periode, actor, sekarang)
    }
    class AccAccountingPeriodService {
        <<Diperbarui>>
        +GetPagedAsync(query)
    }
    class AccAccountingPeriod {
        <<Diperbarui>>
        +ClosingApprovalRound int
        +CurrentClosingApprovalLevel int?
    }
    class AccPeriodClosingApprovalRound {
        <<Baru>>
        +Id Guid
        +AccountingPeriodId Guid
        +RoundNumber int
        +RequiredApprovalLevels int
        +SubmittedBy Guid
        +SubmittedAt DateTime
    }
    class AccPeriodClosingApproval {
        <<Diperbarui>>
        +ApprovalRound int
        +ApprovalLevel int?
    }
    AccountingPeriodController --> AccPeriodClosingService
    AccountingPeriodController --> AccAccountingPeriodService
    AccPeriodClosingService --> AccAccountingPeriod
    AccPeriodClosingService --> AccPeriodClosingApprovalRound
    AccPeriodClosingService --> AccPeriodClosingApproval
    AccPeriodClosingService ..> AccJournalApprovalRuleService : baca jumlah tingkat, tanpa injeksi
    AccPeriodClosingApprovalRound --> AccAccountingPeriod
    AccPeriodClosingApproval --> AccAccountingPeriod
```

`AccYearEndClosingService`, `AccCostAllocationService`, dan `AccAccountingEventService` **tidak** disunting: ketiganya
membaca `AccountingPeriodStatus`, dan nilai status tidak bertambah. Periode yang menunggu di tingkat mana pun tetap
`PendingClosingApproval`, sehingga tetap menolak jurnal, menahan tutup tahun, dan menggeser kejadian ke periode terbuka
berikutnya (`ACC-DEC-300` butir 2, `305` butir 7).

### 35.5 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `AccApprovalLevelSetting` | Baru | `JournalManagement/Models/AccApprovalLevelSetting.cs` | Satu pengaturan: badan hukum × proses → jumlah tingkat (1–3) | — | — |
| `AccApprovalLevelSettingConfiguration` | Baru | `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccApprovalLevelSettingConfiguration.cs` | Tabel, FK `Restrict`, unique bersaring `(LegalEntityId, ApprovalProcess)` — pola `AccJournalApprovalRuleConfiguration` | — | — |
| `ApprovalLevelProcess` | Baru, enum | `JournalManagement/Enums/ApprovalLevelProcess.cs` | `1` `Budget` (Anggaran), `2` `PeriodClosing` (Penutupan Periode) | — | — |
| `JournalApprovalRoundOutcome` | Diperbarui, enum | `JournalManagement/Enums/JournalApprovalRoundOutcome.cs` | + `4` `Withdrawn` (Ditarik) — hanya dihasilkan anggaran (`ACC-DEC-302`); jurnal tidak pernah menghasilkannya | — | — |
| `JournalApprovalLevelState` | Sudah ada, dipakai ulang | `JournalManagement/Enums/JournalApprovalLevelState.cs` | Keadaan tiap tingkat pada jejak anggaran dan penutupan | — | — |
| `AccJournalApprovalRuleService` | Diperbarui | `JournalManagement/Services/AccJournalApprovalRuleService.cs` | + `GetProcessLevelsAsync`, `UpdateProcessLevelAsync` (bagian 35.7); + `public static TentukanJumlahTingkatProsesAsync` | `JournalApprovalRuleController`; static: `AccBudgetService`, `AccPeriodClosingService` | Ubah pengaturan membuka transaksi + kunci advisory per badan hukum × proses |
| `JournalApprovalRuleController` | Diperbarui | `JournalManagement/Controllers/JournalApprovalRuleController.cs` | + `GET process-levels`, `PUT process-levels`; `displayName` `AccessController` "Journal Approval Rule" → "Approval Rule"; `ControllerName`, rute, dan Tag tidak berubah | — | — |
| `JournalApprovalRuleDtos` | Diperbarui | `JournalManagement/DTOs/JournalApprovalRuleDtos.cs` | + `UpdateApprovalProcessLevelRequest`, `ApprovalProcessLevelResponse` | — | — |
| `AccBudget` | Diperbarui | `Budget/Models/AccBudget.cs` | + `ApprovalRound` (int, bawaan 0), + `CurrentApprovalLevel` (int?) | — | — |
| `AccBudgetConfiguration` | Diperbarui | `Repositories/.../Budget/AccBudgetConfiguration.cs` | + `ApprovalRound` `HasDefaultValue(0)` | — | — |
| `AccBudgetApprovalRound` | Baru | `Budget/Models/AccBudgetApprovalRound.cs` | Potret satu putaran: jumlah tingkat, pengaju, waktu. Tidak pernah diubah maupun dihapus | — | — |
| `AccBudgetApprovalRoundConfiguration` | Baru | `Repositories/.../Budget/AccBudgetApprovalRoundConfiguration.cs` | Unique `(BudgetId, RoundNumber)`, FK `Restrict` | — | — |
| `AccBudgetApproval` | Diperbarui | `Budget/Models/AccBudgetApproval.cs` | + `ApprovalRound` (int, bawaan 0), + `ApprovalLevel` (int?) | — | — |
| `AccBudgetApprovalConfiguration` | Diperbarui | `Repositories/.../Budget/AccBudgetApprovalConfiguration.cs` | + `HasDefaultValue(0)`; + dua unique bersaring (bagian 35.8) | — | — |
| `BudgetDtos` | Diperbarui | `Budget/DTOs/BudgetDtos.cs` | `BudgetListResponse` + `CurrentApprovalLevel`, `RequiredApprovalLevels`; `BudgetDetailResponse` + `ApprovalProgress`; `BudgetApprovalResponse` + `ApprovalRound`, `ApprovalLevel`; baru `BudgetApprovalProgressResponse`, `BudgetApprovalRoundResponse`, `BudgetApprovalLevelResponse`; `BudgetActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3` | — | — |
| `AccBudgetService` (partial) | Diperbarui | `Budget/Services/AccBudgetService.cs`, `.Workflow.cs` | `.Workflow`: Ajukan membuka putaran; Setujui/Tolak menerima `tingkat`; Tarik mengakhiri putaran; `Catat` + putaran/tingkat. Utama: `GetPagedAsync` dua kolom, `SusunRincianAsync` + kemajuan, `TindakanTersedia` per tingkat | `BudgetController` | Seluruh aksi sudah berjalan di `JalankanBerkunciAsync` (transaksi + kunci per badan hukum × tahun buku) — tidak berubah |
| `BudgetController` | Diperbarui | `Budget/Controllers/BudgetController.cs` | + empat action tingkat 2/3; `Approve`/`Reject` lama meneruskan `tingkat = 1`; `AmbilIzinAsync` + dua hak | — | — |
| `AccAccountingPeriod` | Diperbarui | `AccountingPeriod/Models/AccAccountingPeriod.cs` | + `ClosingApprovalRound` (int, bawaan 0), + `CurrentClosingApprovalLevel` (int?) | — | — |
| `AccAccountingPeriodConfiguration` | Diperbarui | `Repositories/.../AccountingPeriod/AccAccountingPeriodConfiguration.cs` | + `ClosingApprovalRound` `HasDefaultValue(0)` | — | — |
| `AccPeriodClosingApprovalRound` | Baru | `AccountingPeriod/Models/AccPeriodClosingApprovalRound.cs` | Potret satu putaran penutupan: jumlah tingkat, pengaju, waktu | — | — |
| `AccPeriodClosingApprovalRoundConfiguration` | Baru | `Repositories/.../AccountingPeriod/AccPeriodClosingApprovalRoundConfiguration.cs` | Unique `(AccountingPeriodId, RoundNumber)`, FK `Restrict` | — | — |
| `AccPeriodClosingApproval` | Diperbarui | `AccountingPeriod/Models/AccPeriodClosingApproval.cs` | + `ApprovalRound` (int, bawaan 0), + `ApprovalLevel` (int?) | — | — |
| `AccPeriodClosingApprovalConfiguration` | Diperbarui | `Repositories/.../AccountingPeriod/AccPeriodClosingApprovalConfiguration.cs` | + `HasDefaultValue(0)`; + dua unique bersaring (bagian 35.9) | — | — |
| `PeriodClosingDtos` | Diperbarui | `AccountingPeriod/DTOs/PeriodClosingDtos.cs` | `PeriodClosingChecklistResponse` + `ApprovalProgress`, `AvailableActions`; `PeriodClosingApprovalResponse` + `ApprovalRound`, `ApprovalLevel`, `ActionByName`; baru `PeriodClosingApprovalProgressResponse`, `PeriodClosingApprovalRoundResponse`, `PeriodClosingApprovalLevelResponse`, `PeriodClosingActorPermissions` | — | — |
| `AccountingPeriodDtos` | Diperbarui | `AccountingPeriod/DTOs/AccountingPeriodDtos.cs` | `AccountingPeriodResponse` + `CurrentClosingApprovalLevel`, `RequiredClosingApprovalLevels` | — | — |
| `AccPeriodClosingService` | Diperbarui | `AccountingPeriod/Services/AccPeriodClosingService.cs` | Ajukan/Setujui/Tolak Penutupan dibungkus transaksi + kunci per periode; Ajukan membuka putaran; Setujui/Tolak menerima `tingkat`; daftar periksa + kemajuan dan tindakan tersedia; riwayat + nama, putaran, tingkat | `AccountingPeriodController` | **Baru**: ketiga transisi membuka transaksi (hari ini satu `SaveChanges` tanpa transaksi) |
| `AccAccountingPeriodService` | Diperbarui | `AccountingPeriod/Services/AccAccountingPeriodService.cs` | Daftar periode mengisi dua kolom tingkat untuk periode yang menunggu | `AccountingPeriodController` | Tidak berubah |
| `AccountingPeriodController` | Diperbarui | `AccountingPeriod/Controllers/AccountingPeriodController.cs` | + empat action tingkat 2/3; `ApproveClosing`/`RejectClosing` lama meneruskan `tingkat = 1`; `GetChecklist` meneruskan izin; `AmbilIzinPenutupanAsync` baru | — | — |
| `Program.cs` | **Tidak berubah** | — | Seluruh layanan yang diubah sudah terdaftar; tidak ada layanan baru | — | — |

### 35.6 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/
├── JournalManagement/
│   ├── Controllers/JournalApprovalRuleController.cs     Diperbarui (+2 endpoint, displayName)
│   ├── DTOs/JournalApprovalRuleDtos.cs                  Diperbarui (+2 DTO)
│   ├── Enums/
│   │   ├── ApprovalLevelProcess.cs                      Baru
│   │   ├── JournalApprovalLevelState.cs                 Sudah ada (dipakai ulang)
│   │   └── JournalApprovalRoundOutcome.cs               Diperbarui (+Withdrawn)
│   ├── Models/AccApprovalLevelSetting.cs                Baru
│   └── Services/AccJournalApprovalRuleService.cs        Diperbarui
├── Budget/
│   ├── Controllers/BudgetController.cs                  Diperbarui (+4 action, izin)
│   ├── DTOs/BudgetDtos.cs                               Diperbarui
│   ├── Models/
│   │   ├── AccBudget.cs                                 Diperbarui (+2 kolom)
│   │   ├── AccBudgetApproval.cs                         Diperbarui (+2 kolom)
│   │   └── AccBudgetApprovalRound.cs                    Baru
│   └── Services/
│       ├── AccBudgetService.cs                          Diperbarui (daftar, rincian, tindakan)
│       └── AccBudgetService.Workflow.cs                 Diperbarui (putaran, tingkat)
└── AccountingPeriod/
    ├── Controllers/AccountingPeriodController.cs        Diperbarui (+4 action, izin)
    ├── DTOs/
    │   ├── AccountingPeriodDtos.cs                      Diperbarui (+2 isian)
    │   └── PeriodClosingDtos.cs                         Diperbarui
    ├── Models/
    │   ├── AccAccountingPeriod.cs                       Diperbarui (+2 kolom)
    │   ├── AccPeriodClosingApproval.cs                  Diperbarui (+2 kolom)
    │   └── AccPeriodClosingApprovalRound.cs             Baru
    └── Services/
        ├── AccAccountingPeriodService.cs                Diperbarui (daftar)
        └── AccPeriodClosingService.cs                   Diperbarui (kunci, putaran, tingkat)

Repositories/Configurations/Corporate/AccountingManagement/
├── JournalManagement/AccApprovalLevelSettingConfiguration.cs          Baru
├── Budget/
│   ├── AccBudgetConfiguration.cs                        Diperbarui
│   ├── AccBudgetApprovalConfiguration.cs                Diperbarui
│   └── AccBudgetApprovalRoundConfiguration.cs           Baru
└── AccountingPeriod/
    ├── AccAccountingPeriodConfiguration.cs              Diperbarui
    ├── AccPeriodClosingApprovalConfiguration.cs         Diperbarui
    └── AccPeriodClosingApprovalRoundConfiguration.cs    Baru

Migrations/
└── {timestamp}_AddBudgetAndPeriodClosingApprovalLevels.cs   Baru — dibuat Rizki sendiri
```

Tidak ada folder `MasterData/` baru (pelajaran `QBE-MOD-002`, bagian 34.5); tidak ada `DbSet` baru — tabel dibaca lewat
`_db.Set<T>()`, pola `AccBudget`. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki); komentar lama yang menjadi
basi (misalnya `<remarks>` "prinsip empat mata" di `ApproveClosingAsync`) **tidak** disunting.

### 35.7 Pengaturan jumlah tingkat (`ACC-DEC-299`, `300`, `303`)

**`TentukanJumlahTingkatProsesAsync(db, legalEntityId, proses, ct)`** — `public static` di `AccJournalApprovalRuleService`,
satu query `AsNoTracking` pada unique `(LegalEntityId, ApprovalProcess)`. Ada baris belum dihapus → `RequiredApprovalLevels`;
tidak ada → `1`.

**`GetProcessLevelsAsync(legalEntityId)`** — penjaga badan hukum; mengembalikan **selalu dua** baris (Anggaran, Penutupan
Periode) urut nilai enum. Baris tanpa pengaturan: `RequiredApprovalLevels = 1`, `IsConfigured = false`, pengubah kosong.

**`UpdateProcessLevelAsync(request, actor)`** — menambah atau mengubah (tanpa endpoint hapus; kembali ke perilaku lama =
isi `1`):

1. Penjaga badan hukum; `legalEntityId` wajib dan sama dengan badan hukum aktif (`VAL-APR-02`).
2. `process` harus `1` atau `2` (`VAL-APR-19`); `requiredApprovalLevels` 1–3 (`VAL-APR-20`).
3. Transaksi + `pg_advisory_xact_lock(hashtext('ACC_TINGKAT_PROSES_{LegalEntityId:N}_{process}'))`, hanya pada Npgsql.
4. Baris ada → nilai sama: tidak menulis, `200` "Jumlah tingkat persetujuan {proses} tetap {n} tingkat."; nilai beda:
   ubah, `UpdateBy`/`UpdateDateTime`. Baris tidak ada → tambah.
5. Pesan berhasil: "Jumlah tingkat persetujuan {proses} diubah dari {lama} menjadi {baru} tingkat." (`lama` = 1 bila
   sebelumnya belum diatur). Berlaku untuk pengajuan berikutnya; anggaran dan penutupan yang menunggu dilindungi
   putarannya (`ACC-DEC-303` butir 4).
6. `23505` pada unique (dua admin menambah bersamaan di luar kunci) → `409` "Pengaturan baru saja diubah pengguna lain. Muat
   ulang halaman." (`VAL-APR-32`)

**Contoh:** RS Quilvian belum diatur → `GET` mengembalikan Anggaran 1 (belum diatur) dan Penutupan Periode 1 (belum
diatur). Admin `PUT {process: 1, requiredApprovalLevels: 3}` → "Jumlah tingkat persetujuan Anggaran diubah dari 1 menjadi 3
tingkat."

### 35.8 Anggaran — Ajukan, Setujui, Tolak, Tarik per tingkat (`ACC-DEC-299`, `301`, `302`, `305`)

Seluruh aksi tetap lewat `JalankanAksiAsync` → `JalankanBerkunciAsync` (transaksi + `ACC_ANGGARAN_{badan hukum}_{tahun}`),
sehingga **tidak** perlu kunci baru: dua tindakan pada versi anggaran yang sama selalu berurutan. Endpoint menentukan
`tingkat`: `/approve`, `/reject` = 1; `/approve/level-2`, `/reject/level-2` = 2; `/approve/level-3`, `/reject/level-3` = 3.

**`SubmitAsync`** — sesudah syarat lama (baris ada, bulan terkunci) lolos, `MulaiPutaranAsync`:

1. `n = TentukanJumlahTingkatProsesAsync(_db, anggaran.LegalEntityId, Budget)`.
2. `anggaran.ApprovalRound += 1`; `anggaran.CurrentApprovalLevel = 1`.
3. Tambah `AccBudgetApprovalRound` (`RoundNumber`, `RequiredApprovalLevels = n`, `SubmittedBy`, `SubmittedAt`).
4. Riwayat `Submitted` dengan `ApprovalRound` = putaran baru, `ApprovalLevel = null`.
5. Pesan: `n = 1` → lama; `n > 1` → "Anggaran {tahun} versi {v} diajukan dan membutuhkan {n} tingkat persetujuan."

**`ApproveAsync(id, tingkat, actor, izin)`**

1. `Approved`: `tingkat = 1` → `409` lama "… baru saja disetujui oleh pengguna lain. Muat ulang."; `tingkat ≥ 2` → `409`
   "Anggaran {tahun} versi {v} sudah disetujui di semua tingkat. Muat ulang halaman." (`VAL-APR-26`).
2. Bukan `Submitted` → `409` lama.
3. `k = CurrentApprovalLevel ?? 1`; `n = putaran?.RequiredApprovalLevels ?? 1` (anggaran tanpa putaran = 1 tingkat).
4. `tingkat > n` → `409` "Anggaran ini hanya membutuhkan {n} tingkat persetujuan."; `tingkat < k` → `409` "Anggaran sudah
   berpindah ke tingkat {k} dari {n}. Muat ulang halaman."; `tingkat > k` → `409` "Anggaran belum sampai di tingkat {t};
   saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman." (`VAL-APR-21`).
5. Pengaju (`SubmittedBy == actor`) → `403` lama (`VAL-APR-22`).
6. `ApprovalRound > 0` dan ada riwayat `Approved` oleh `actor` pada putaran itu → `403` "Anda sudah menyetujui anggaran
   ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." (`VAL-APR-23`).
7. Riwayat `Approved` (`ApprovalRound`, `ApprovalLevel = tingkat`).
8. `tingkat == n` → langkah lama: versi Disetujui sebelumnya menjadi `Superseded`; `BudgetStatus = Approved`,
   `ApprovedBy`/`ApprovedAt` = pelaku/sekarang; `CurrentApprovalLevel = null`. Selain itu → `CurrentApprovalLevel = tingkat
   + 1`, status tetap `Submitted`, versi lama **tidak** disentuh.
9. Pesan: `n = 1` → lama; `tingkat < n` → "Anggaran {tahun} versi {v} disetujui di tingkat {t} dari {n}. Menunggu
   persetujuan tingkat {t+1}."; `tingkat == n > 1` → "Anggaran {tahun} versi {v} disetujui di tingkat {n} dari {n}." +
   "; versi {x} digantikan." bila ada.
10. `23505` pada index unik riwayat → pesan bentrok lama "Anggaran {tahun} baru saja berubah oleh pengguna lain. Muat
    ulang." (`VAL-APR-24`, sudah ditangani `JalankanBerkunciAsync`).

**`RejectAsync(id, tingkat, request, actor, izin)`** — urutan pemeriksaan lama dipertahankan: status (`Submitted`, `409`
lama) → langkah 3–4 di atas (`409`) → pengaju (`403` lama) → alasan 1–500 (`400` lama). Lalu `BudgetStatus = Rejected`,
`RejectedBy`/`RejectedAt`/`RejectionReason`, `CurrentApprovalLevel = null`, riwayat `Rejected` (`ApprovalLevel = tingkat`).
Larangan satu orang satu tingkat **tidak** diperiksa pada Tolak (pola `ACC-DEC-286` butir 3). Pesan: `n = 1` → lama;
`n > 1` → "Anggaran {tahun} versi {v} ditolak di tingkat {t} dari {n}: {alasan}".

**`WithdrawAsync`** — syarat lama (status `Submitted`, hanya pengaju) berlaku di tingkat mana pun (`ACC-DEC-302`).
`CurrentApprovalLevel = null`; riwayat `Withdrawn` (`ApprovalRound` berjalan, `ApprovalLevel = null`); status `Draft`;
pesan lama. Persetujuan tingkat yang sudah ada tetap di riwayat dan tidak berlaku untuk putaran berikutnya.

**`ReviseAsync`, `DeleteAsync`, CSV** — tidak berubah. Versi revisi baru lahir dengan `ApprovalRound = 0` dan memulai
putaran 1 saat diajukan.

**Jaring kedua di database** (`AccBudgetApproval`, bersaring `"ApprovalAction" = 3 AND "ApprovalRound" > 0`):

| Index | Menjamin |
|---|---|
| Unique `(BudgetId, ApprovalRound, ApprovalLevel)` | Satu persetujuan per tingkat per putaran |
| Unique `(BudgetId, ApprovalRound, ActionBy)` | Satu orang satu tingkat per putaran (`ACC-DEC-305` butir 2) |

**Anggaran tanpa putaran** (`ApprovalRound = 0`, sudah Diajukan saat rilis): Setujui lewat `/approve` menulis riwayat
`ApprovalRound = 0`, `ApprovalLevel = 1` lalu langsung Disetujui; endpoint tingkat 2/3 → `409` "hanya membutuhkan 1
tingkat"; Tarik dan Tolak seperti hari ini.

### 35.9 Penutupan periode — Ajukan, Setujui, Tolak per tingkat (`ACC-DEC-300`, `301`, `305`)

**`JalankanBerkunciAsync(id, kerja)`** — baru, private: buka transaksi bila belum ada,
`pg_advisory_xact_lock(hashtext('ACC_PERIODE_' || id))` (Npgsql saja) **sebelum** periode dibaca, jalankan, commit bila
berhasil, rollback bila gagal; `23505` → `409` "Penutupan periode {nama} baru saja diubah pengguna lain. Muat ulang
halaman." (`VAL-APR-29`). Dipakai `SubmitClosingAsync`, `ApproveClosingAsync`, `RejectClosingAsync`. `CatatTindakanAsync`
(nomor `ActionSequence` = maks + 1) kini selalu di dalam kunci, sehingga dua tindakan bersamaan tidak berebut nomor.

**`SubmitClosingAsync`** — penghalang lama dihitung ulang seperti hari ini; lalu `MulaiPutaranAsync`:
`n = TentukanJumlahTingkatProsesAsync(_db, periode.LegalEntityId, PeriodClosing)`; `ClosingApprovalRound += 1`;
`CurrentClosingApprovalLevel = 1`; tambah `AccPeriodClosingApprovalRound`; riwayat `Submitted` (putaran baru, tingkat
kosong). Pesan: `n = 1` → lama; `n > 1` → "Penutupan periode {nama} berhasil diajukan dan membutuhkan {n} tingkat
persetujuan."

**`ApproveClosingAsync(id, tingkat, request, actor)`**

1. Bukan `PendingClosingApproval` → `409` lama "Periode {nama} tidak sedang menunggu persetujuan penutupan." (termasuk
   periode yang baru saja menjadi Tutup Sementara oleh tingkat terakhir).
2. `k = CurrentClosingApprovalLevel ?? 1`; `n = putaran?.RequiredApprovalLevels ?? 1`.
3. `tingkat > n` → `409` "Penutupan periode {nama} hanya membutuhkan {n} tingkat persetujuan."; `tingkat < k` → `409`
   "Penutupan periode {nama} sudah berpindah ke tingkat {k} dari {n}. Muat ulang halaman."; `tingkat > k` → `409`
   "Penutupan periode {nama} belum sampai di tingkat {t}; saat ini menunggu tingkat {k} dari {n}. Muat ulang halaman."
   (`VAL-APR-27`).
4. Pengaju (`ClosingSubmittedBy == actor`) → `403` lama "Penutupan tidak dapat disetujui oleh orang yang mengajukannya." (`VAL-APR-30`)
5. `ClosingApprovalRound > 0` dan ada riwayat `Approved` oleh `actor` pada putaran itu → `403` "Anda sudah menyetujui
   penutupan periode ini di tingkat {j}. Setiap tingkat harus disetujui orang yang berbeda." (`VAL-APR-28`).
6. Riwayat `Approved` (`ApprovalRound`, `ApprovalLevel = tingkat`, `ActionNote` = catatan opsional lama).
7. `tingkat == n` → `SoftClosed`, `ClosedBy`/`ClosedAt` = pelaku/sekarang, `CurrentClosingApprovalLevel = null`. Selain
   itu → `CurrentClosingApprovalLevel = tingkat + 1`; status tetap `PendingClosingApproval`.
8. Pesan: `n = 1` → lama; `tingkat < n` → "Penutupan periode {nama} disetujui di tingkat {t} dari {n}. Menunggu
   persetujuan tingkat {t+1}."; `tingkat == n > 1` → "Penutupan periode {nama} disetujui di tingkat {n} dari {n};
   periode menjadi tutup sementara."
9. Penghalang **tidak** dihitung ulang di tingkat mana pun (`ACC-DEC-305` butir 7).

**`RejectClosingAsync(id, tingkat, request, actor)`** — alasan diperiksa paling awal seperti hari ini (`400` lama); lalu
kunci; status (`409` lama); langkah 2–3 di atas (`409`). Pengaju **tidak** diperiksa (aturan lama, `ACC-DEC-305` butir 3).
Riwayat `Rejected` (`ApprovalLevel = tingkat`); `Open`; `ClosingSubmittedBy`/`ClosingSubmittedAt` dikosongkan;
`CurrentClosingApprovalLevel = null`; `LastReasonNote = alasan`. Pesan: `n = 1` → lama; `n > 1` → "Penutupan periode
{nama} ditolak di tingkat {t} dari {n}; periode kembali terbuka."

**Jaring kedua di database** (`AccPeriodClosingApproval`, bersaring `"Action" = 2 AND "ApprovalRound" > 0`):

| Index | Menjamin |
|---|---|
| Unique `(AccountingPeriodId, ApprovalRound, ApprovalLevel)` | Satu persetujuan per tingkat per putaran |
| Unique `(AccountingPeriodId, ApprovalRound, ActionBy)` | Satu orang satu tingkat per putaran |

**Periode tanpa putaran** (`ClosingApprovalRound = 0`, sudah menunggu saat rilis) = 1 tingkat, perilaku sama dengan
anggaran tanpa putaran. `CloseAsync` (Tutup Permanen) dan `ReopenAsync` tidak berubah (`ACC-DEC-297` butir b).

| Urutan kejadian | Hasil |
|---|---|
| K (tingkat 1) dan K2 (tingkat 1) menekan Setujui bersamaan | Yang kedua menunggu kunci, lalu membaca tingkat 2 → `409` "sudah berpindah ke tingkat 2" |
| L menekan Setujui tingkat 2 dan M menekan Tolak tingkat 2 bersamaan | Yang kedua membaca keadaan sesudah yang pertama → `409` |
| J mengajukan penutupan dua kali dari dua tab | Yang kedua membaca `PendingClosingApproval` → `409` lama; unique `(AccountingPeriodId, RoundNumber)` jaring kedua |

### 35.10 Tindakan tersedia, daftar, dan kemajuan (`ACC-DEC-304`)

**Izin aktor.** `BudgetActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3` (dinilai `AmbilIzinAsync` dengan
`HasAccessAsync(User, "Budget", "ApproveLevel2"/"ApproveLevel3")`). `PeriodClosingActorPermissions` baru: `CanClose`,
`CanApprove`, `CanApproveLevel2`, `CanApproveLevel3`, `ActorUserId` — dinilai `AmbilIzinPenutupanAsync` dan diteruskan ke
`GetChecklistAsync`. Pembantu `BolehTingkat(k)`: 1 → `CanApprove`; 2 → `CanApproveLevel2`; 3 → `CanApproveLevel3`.

| Proses | Kondisi | Tindakan |
|---|---|---|
| Anggaran `Submitted` | `BolehTingkat(k)`, bukan pengaju, belum menyetujui tingkat lain pada putaran berjalan | `approve` |
| Anggaran `Submitted` | `BolehTingkat(k)`, bukan pengaju | `reject` |
| Anggaran — tindakan lain | Tidak berubah (`update`, `lines`, `submit`, `withdraw`, `revise`, `delete`, `export`) | — |
| Periode `Open` | `CanSubmitClosing` dan `CanClose` | `submit` |
| Periode `PendingClosingApproval` | `BolehTingkat(k)`, bukan pengaju, belum menyetujui tingkat lain pada putaran berjalan | `approve` |
| Periode `PendingClosingApproval` | `BolehTingkat(k)` | `reject` |

Nama tindakan tidak menyebut tingkat; frontend memilih alamat dari `approvalProgress.currentLevel` (pola bagian 34.9).
Layar Penutupan Periode **berhenti** menebak hak dan pengaju di peramban (`usePermission` + pembandingan `actionBy` hari
ini); keputusan pindah ke `availableActions`.

**Daftar.** `BudgetListResponse.CurrentApprovalLevel` dan `RequiredApprovalLevels` terisi hanya pada `Submitted`;
`AccountingPeriodResponse.CurrentClosingApprovalLevel` dan `RequiredClosingApprovalLevels` hanya pada
`PendingClosingApproval` (`?? 1` tanpa putaran). Jumlah tingkat dibaca dari baris putaran berjalan dalam satu query
tambahan per halaman.

**Kemajuan.** `BudgetDetailResponse.ApprovalProgress` dan `PeriodClosingChecklistResponse.ApprovalProgress` berbentuk sama:

| Isian | Isi |
|---|---|
| `CurrentRound` | `ApprovalRound` / `ClosingApprovalRound` |
| `CurrentLevel` | Tingkat yang menunggu; hanya saat menunggu (`?? 1`) |
| `RequiredLevels` | Jumlah tingkat putaran berjalan; `1` bila menunggu/disetujui tanpa putaran; `null` bila belum pernah diajukan |
| `HasSnapshot` | `false` bila menunggu atau selesai tanpa putaran |
| `Rounds` | Seluruh putaran, terbaru di atas: nomor, jumlah tingkat, pengaju (nama), waktu, `Outcome`, penolakan (tingkat, pelaku, waktu, alasan), `WithdrawnAt` (anggaran), `Levels` 1..N |
| `Levels[]` | `Level`, `State` (`JournalApprovalLevelState`), pelaku (nama), waktu, alasan/catatan — tanpa nama calon penyetuju |

`Outcome` dihitung: riwayat `Rejected` → `Rejected`; riwayat `Withdrawn` (anggaran) → `Withdrawn`; seluruh tingkat
`Approved` → `Approved`; selebihnya `InProgress`. `State` dihitung seperti bagian 34.9. Riwayat penutupan
(`GET closing-history`) kini membawa `ApprovalRound`, `ApprovalLevel`, dan `ActionByName`; riwayat anggaran membawa
`ApprovalRound`, `ApprovalLevel`.

### 35.11 Hak akses (`ACC-DEC-301`, `303`)

| Endpoint | Hak | `AccessAction` |
|---|---|---|
| `POST budgets/{id}/approve`, `/reject` (lama, kini tingkat 1) | `Budget : Approve` | Tidak berubah |
| `POST budgets/{id}/approve/level-2`, `/reject/level-2` | `Budget : ApproveLevel2` | `("ApproveLevel2", "Approve Budget Level 2", Description = "Menyetujui anggaran di tingkat 2" / "Menolak anggaran di tingkat 2 beserta alasannya", AccessType = AccessTypes.Update, SortOrder = 6)` |
| `POST budgets/{id}/approve/level-3`, `/reject/level-3` | `Budget : ApproveLevel3` | `("ApproveLevel3", "Approve Budget Level 3", …, SortOrder = 7)` |
| `POST periods/{id}/approve-closing`, `/reject-closing` (lama, kini tingkat 1) | `AccountingPeriod : Approve` | Tidak berubah |
| `POST periods/{id}/approve-closing/level-2`, `/reject-closing/level-2` | `AccountingPeriod : ApproveLevel2` | `("ApproveLevel2", "Approve Accounting Period Closing Level 2", Description = "Menyetujui penutupan periode di tingkat 2" / "Menolak penutupan periode di tingkat 2", AccessType = AccessTypes.Update, SortOrder = 6)` |
| `POST periods/{id}/approve-closing/level-3`, `/reject-closing/level-3` | `AccountingPeriod : ApproveLevel3` | `("ApproveLevel3", "Approve Accounting Period Closing Level 3", …, SortOrder = 7)` |
| `GET master-data/journal-approval-rules/process-levels` | `JournalApprovalRule : Read` | `("Read", "Read Journal Approval Rule", …, SortOrder = 1)` — aksi yang ada |
| `PUT master-data/journal-approval-rules/process-levels` | `JournalApprovalRule : Update` | `("Update", "Update Journal Approval Rule", Description = "Mengubah jumlah tingkat persetujuan anggaran atau penutupan periode", …, SortOrder = 3)` |

Nilai `SortOrder` 6 dan 7 adalah nilai berikutnya sesudah aksi terakhir masing-masing controller (Budget: Delete 5;
AccountingPeriod: Approve 5). `displayName` `JournalApprovalRuleController` menjadi "Approval Rule": kunci Resource di
registry adalah `ModuleCode|ResourceName` dan pemeriksaan hak memakai `ControllerName`, sehingga hak yang sudah diberikan
tidak terputus (`PermissionRegistryDescriptor.RegisterAction`, `AccessPermissionService`). Tidak ada `SysAccessPolicy` yang
dibuat otomatis.

### 35.12 Pencatatan audit

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `Budget.Approve`, `Budget.Reject` (lama) | Keenam endpoint Setujui/Tolak anggaran | Pesan hasil yang memuat tingkat ("… disetujui di tingkat 2 dari 3 …"); penolakan: pesan galat | Angka anggaran — tidak berubah dari hari ini |
| `Budget.Submit`, `Budget.Withdraw` (lama) | Ajukan, Tarik | Pesan hasil, kini menyebut jumlah tingkat bila > 1 | — |
| `AccountingPeriod.SubmitClosing`, `ApproveClosing`, `RejectClosing` (lama) | Ajukan dan keenam endpoint Setujui/Tolak penutupan | Pesan hasil yang memuat tingkat; alasan tolak | — |
| `JournalApprovalRule.UpdateProcessLevel` (**baru**) | `PUT process-levels`, berhasil atau ditolak | "Jumlah tingkat persetujuan {proses} {badan hukum} diubah dari {lama} menjadi {baru} tingkat." / "… tetap {n} tingkat." | — |
| `GET` pengaturan, daftar, rincian, daftar periksa, riwayat | **Tidak dicatat** — konvensi GET | — | — |

Isi wajib ditulis di teks pesan karena `LoggerService` tidak menyimpan objek muatan (`ACC-DEC-303` butir 5). Riwayat
(`AccBudgetApproval`, `AccPeriodClosingApproval`) dan potret putaran adalah data bisnis yang tidak pernah diubah atau
dihapus; pengaturan tidak punya tabel riwayat — riwayat perubahannya dibaca dari log.

### 35.13 Status model dan migration

| Tabel | Status | Kolom | Index / unique | Perilaku hapus | Migration |
|---|---|---|---|---|---|
| `AccApprovalLevelSetting` | **Baru** | `Id`, `LegalEntityId`, `ApprovalProcess` int, `RequiredApprovalLevels` int + `IdentityModel` | Unique `(LegalEntityId, ApprovalProcess)` bersaring `"IsDelete" = false` | FK badan hukum `Restrict` | `AddBudgetAndPeriodClosingApprovalLevels` |
| `AccBudgetApprovalRound` | **Baru** | `Id`, `BudgetId`, `RoundNumber` int, `RequiredApprovalLevels` int, `SubmittedBy`, `SubmittedAt` + `IdentityModel` | Unique `(BudgetId, RoundNumber)` | FK anggaran `Restrict` | Sama |
| `AccPeriodClosingApprovalRound` | **Baru** | `Id`, `AccountingPeriodId`, `RoundNumber` int, `RequiredApprovalLevels` int, `SubmittedBy`, `SubmittedAt` + `IdentityModel` | Unique `(AccountingPeriodId, RoundNumber)` | FK periode `Restrict` | Sama |
| `AccBudget` | **Diperbarui** | + `ApprovalRound` int NOT NULL bawaan `0`; + `CurrentApprovalLevel` int NULL | Tidak ada index baru | Tidak berubah | Sama |
| `AccBudgetApproval` | **Diperbarui** | + `ApprovalRound` int NOT NULL bawaan `0`; + `ApprovalLevel` int NULL | + unique `(BudgetId, ApprovalRound, ApprovalLevel)` dan unique `(BudgetId, ApprovalRound, ActionBy)`, bersaring `"ApprovalAction" = 3 AND "ApprovalRound" > 0` | Tidak berubah (`Cascade` lama) | Sama |
| `AccAccountingPeriod` | **Diperbarui** | + `ClosingApprovalRound` int NOT NULL bawaan `0`; + `CurrentClosingApprovalLevel` int NULL | Tidak ada index baru | Tidak berubah | Sama |
| `AccPeriodClosingApproval` | **Diperbarui** | + `ApprovalRound` int NOT NULL bawaan `0`; + `ApprovalLevel` int NULL | + unique `(AccountingPeriodId, ApprovalRound, ApprovalLevel)` dan unique `(AccountingPeriodId, ApprovalRound, ActionBy)`, bersaring `"Action" = 2 AND "ApprovalRound" > 0` | Tidak berubah | Sama |
| `AccJournalApprovalRule`, `AccJournal*`, `AccBudgetLine` | Sudah ada | Tidak berubah | Tidak berubah | Tidak berubah | — |

Rincian kolom: `erd/data-dictionary.md` bagian 30.

### 35.14 Rencana migration

| Butir | Rencana |
|---|---|
| Nama | `AddBudgetAndPeriodClosingApprovalLevels` |
| Isi `Up` | Tiga `CreateTable` (`AccApprovalLevelSetting`, `AccBudgetApprovalRound`, `AccPeriodClosingApprovalRound`) beserta FK dan index; delapan `AddColumn` (dua per tabel diperbarui; empat berbawaan 0); empat `CreateIndex` unik bersaring pada dua tabel riwayat |
| Isi `Down` | Buang empat index, delapan kolom, lalu tiga tabel |
| Urutan | Sesudah `AddJournalApprovalLevels`; tidak bergantung pada modul lain |
| Tanpa downtime? | **Ya.** Kolom baru berbawaan konstanta; tabel baru kosong; aplikasi lama tidak membaca kolom baru |
| Pengisian data lama | **Tidak ada** (`ACC-DEC-305` butir 5). Seluruh anggaran dan periode lama `…Round = 0` = tanpa potret = 1 tingkat; riwayat lama `ApprovalRound = 0` tidak terjaring index unik. Riwayat `AccPeriodClosingApproval` lama yang sudah berisi beberapa putaran (`ActionSequence`) tetap tampil sebagai riwayat datar, tanpa jejak tingkat |
| Langkah mundur | `Down` membuang tabel dan kolom; pengaturan dan potret hilang, anggaran, periode, dan saldo tidak terpengaruh. **Sebelum mundur**, pastikan tidak ada anggaran Diajukan atau periode Menunggu Persetujuan Penutupan dengan tingkat berjalan ≥ 2 — kode lama akan menuntaskannya dalam satu langkah. Kode aplikasi dikembalikan bersama |
| Siapa | **Rizki sendiri** menjalankan `dotnet ef migrations add` dan menerapkannya; izin ditanyakan saat `plan-module-delivery`. Agent berhenti sebelum langkah itu |
| Pemeriksaan sebelum `migrations add` | Bandingkan model dengan snapshot: model modul lain tanpa migration dapat ikut tersapu (19 November, 1 dan 7 Desember 2026). Migration yang terbentuk harus hanya berisi isi `Up` di atas |
| Urutan nyala | Migration diterapkan dulu, baru backend baru dinyalakan |

### 35.15 Data master awal

Tidak ada. Tabel pengaturan mulai kosong = anggaran dan penutupan 1 tingkat = perilaku hari ini (`ACC-DEC-299` butir 2,
`300` butir 1). Langkah operasional sesudah rilis, **bukan** kartu kode:

1. Admin Akses Role memberi `Budget : ApproveLevel2`/`ApproveLevel3` dan `AccountingPeriod : ApproveLevel2`/`ApproveLevel3`
   ke Departemen × Jabatan yang ditetapkan pimpinan keuangan. Pemegang hak tingkat juga perlu `Budget : Read` atau
   `AccountingPeriod : Read` dan `LegalEntity : Read` untuk membuka layarnya.
2. Administrator Akuntansi mengisi jumlah tingkat **sesudah** langkah 1, supaya tidak ada pengajuan yang tertahan tanpa
   pemegang hak.

### 35.16 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Kolom proses di `AccJournalApprovalRule`; ambang nominal untuk anggaran | `ACC-DEC-293` butir 1, `299` |
| Pembedaan versi awal/revisi atau bulan biasa/akhir tahun | `ACC-DEC-299`, `300` |
| Memakai ulang `Journal : ApproveLevel2/3` untuk anggaran/penutupan | `ACC-DEC-301` butir 3 |
| Resource, menu, atau halaman baru untuk pengaturan | `ACC-DEC-303` |
| Endpoint hapus pengaturan | Kembali ke perilaku lama cukup dengan mengisi 1; baris pengaturan tidak dirujuk potret |
| Status anggaran/periode baru per tingkat | `ACC-DEC-305` butir 1 |
| Isian `level` di badan Setujui/Tolak | Pola `ACC-DEC-296` butir 2: alamat endpoint = tingkat yang dilihat |
| Kunci baru untuk anggaran | Kunci per badan hukum × tahun buku yang ada sudah membuat aksi pada satu versi berurutan |
| Menghitung ulang penghalang penutupan saat Setujui | `ACC-DEC-305` butir 7 |
| Enum hasil/keadaan terpisah per proses | Kosakata jejak sama; `JournalApprovalRoundOutcome` + `Withdrawn` dipakai ketiga proses |
| Saringan "Menunggu tindakan saya" untuk anggaran/periode | `ACC-DEC-304` butir 3 |
| Persetujuan atas Tutup Permanen, Buka Kembali, kunci grup | `ACC-DEC-297` butir b |
| Riwayat pengaturan berversi, persetujuan perubahan pengaturan | Pola `ACC-DEC-294` (`303` butir 4) |
| Membenahi komentar basi atau tampilan Guid lama di luar yang dibutuhkan | Kesepakatan kerja Rizki; `ActionByName` riwayat penutupan ditambahkan karena jejak `ACC-DEC-304` butir 2 membutuhkan nama |
| `DbSet` baru, baris `Program.cs` | Bagian 35.6 |

### 35.17 Pengujian developer

Skenario `F178`..`F197` di `testing/acceptance-test-matrix.md` bagian 14, lewat API dan layar terhadap DB dev, tanpa SQL
tulis dan tanpa automated test (`ACC-DEC-081`). Kebutuhan data dan izin:

| Kebutuhan | Mengapa | Izin |
|---|---|---|
| Tiga akun penyetuju berbeda selain pengaju, untuk anggaran dan untuk penutupan | Satu orang satu tingkat; pengaju dilarang. Akun Tk2/Tk3 jurnal yang ada dapat diberi hak `Budget`/`AccountingPeriod` tingkat yang sesuai | Rizki — `POST` role-access menimpa **seluruh** policy pasangan Departemen × Jabatan; pakai pasangan khusus uji |
| Pengaturan uji (Anggaran 3, Penutupan 2) dikembalikan ke 1 sesudah uji | Memengaruhi pengajuan orang lain selama uji | Rizki |
| Versi anggaran uji yang diajukan, disetujui bertingkat, lalu ditolak/ditarik atau disetujui | Riwayat dan putaran permanen; versi Disetujui menggantikan versi berlaku tahun itu | Rizki; pakai tahun buku uji (mis. 2031) bila ada |
| Periode uji yang ditutup bertingkat | Periode Tutup Sementara menolak jurnal operasional; membuka kembali tercatat permanen | Rizki; pakai periode tahun uji 2031 |
| Klik bersamaan | Dua permintaan paralel dari skrip | Tanpa izin khusus |

---

## 36. Amendment 14 Desember 2026 — Realisasi Anggaran Beban (ACC-FIN-015) — **approved** Rizki (`GATE-DESAIN-1214`)

Dasar: `ACC-DEC-314`..`323` (approved Rizki 14 Desember 2026, `grill-me`), turunan teknis `ACC-DEC-324` (disahkan
`GATE-DESAIN-1214`, 14 Desember 2026; `OQ-324-1` tertutup). Pola yang diwarisi utuh: bagian 29 (target pendapatan, ACC-FIN-008-05,
`ACC-DEC-318`, `321`). Fondasi: anggaran (bagian 28 dan 35), laba rugi dan saringan unit (bagian 25), akun alokasi dan
laba rugi per unit (bagian 32). Source acuan: `rizkiG` `ba7b30e6`, `RizkiV2` `26abb332b`. Arsitektur domain rumah
sakit: `NOT_RUN` — laporan internal Accounting yang hanya membaca jurnal dan anggaran milik Accounting sendiri; tidak
melintasi bounded context, tidak menyentuh tagihan, klaim, maupun keselamatan klinis. Anggaran pengadaan
(`PrcBudget`) dan komitmennya tidak dibaca (`ACC-DEC-320`).

**Ringkasnya:**

1. **Laporan baru (inti).** Dua endpoint baru di `GeneralLedgerController` yang ada (layar dan CSV), satu berkas
   `partial` baru `AccGeneralLedgerService.ExpenseBudgetActual.cs`, empat DTO baru di berkas DTO laporan yang ada, dan
   satu enum kecil untuk tanda. Laporan membandingkan anggaran Beban versi Disetujui dengan realisasi beban langsung
   per akun, untuk bulan terpilih, kumulatif sejak awal tahun buku, dan setahun, dengan saringan unit biaya.
2. **Penjagaan anggaran (`ACC-DEC-317` butir 4).** Baris anggaran pada dua akun alokasi biaya ditolak saat baris
   disimpan (layar maupun CSV) dan saat Ajukan (`VAL-BGT-18`, baru). Pengaturan akun alokasi kini juga menolak akun
   yang sudah dipakai baris anggaran (`VAL-ALC-14` diperluas). Ini satu-satunya perubahan pada perilaku yang sudah ada.

**Nol tabel, nol kolom, nol migration, nol Resource/Action hak baru, nol controller baru, nol baris `Program.cs`.**
Hasil laporan **tidak disimpan**; dihitung setiap kali diminta.

**Contoh ujung ke ujung.** Anggaran 2027 versi 2 badan hukum RS Quilvian sudah Disetujui. Akun 6-1100 Beban Listrik
dianggarkan per bulan Rp 30.000.000 untuk unit Rawat Inap (RI) dan Rp 20.000.000 untuk IGD — Rp 50.000.000 sebulan,
Rp 600.000.000 setahun. Staf keuangan membuka menu **Realisasi Anggaran Beban**, memilih Juli 2027, unit "Semua unit".
Kepala laporan menulis "Anggaran: Anggaran 2027 versi 2". Baris 6-1100:

| Kolom | Juli | Januari–Juli | Setahun |
|---|---:|---:|---:|
| Anggaran | Rp 50.000.000 | Rp 350.000.000 | Rp 600.000.000 |
| Realisasi | Rp 56.000.000 | Rp 330.000.000 | — |
| Selisih (realisasi − anggaran) | Rp 6.000.000 | −Rp 20.000.000 | — |
| Terpakai | 112,00 % **Melebihi anggaran** | 94,29 % | — |
| Sisa anggaran | — | — | Rp 270.000.000 |

Dengan unit **RI** saja: anggaran Juli Rp 30.000.000, realisasi Rp 38.000.000, selisih Rp 8.000.000, terpakai 126,67 %
Melebihi anggaran. Dengan unit **IGD** saja: anggaran Rp 20.000.000, realisasi Rp 18.000.000, selisih −Rp 2.000.000,
terpakai 90,00 %. Akun 6-5300 Beban Perbaikan Gedung tidak dianggarkan tetapi menerima Rp 4.000.000 pada Juli: tampil
dengan anggaran Rp 0, terpakai "—", tanda **Tanpa anggaran**. Jurnal alokasi Juli memindahkan Rp 20.000.000 biaya
Laundry ke RI dan IGD lewat akun 6-9100 Alokasi Biaya Keluar dan 6-9200 Beban Alokasi Masuk; kedua akun itu **tidak**
tampil dan tidak dihitung di sisi mana pun, sehingga realisasi RI tetap beban langsung RI. Total Beban realisasi Juli
"Semua unit" sama persis dengan Total Beban layar Laba Rugi Juli 2027; realisasi Juli unit RI sama dengan Beban
Langsung RI di Laba Rugi per Unit Juli 2027.

### 36.1 Kepemilikan data

| Kelompok data | Pemilik | Dipakai amendment ini | Dibuat ulang? |
|---|---|---|---|
| Versi dan baris anggaran | Accounting — `Budget` (bagian 28, 35) | Dibaca: versi Disetujui yang berlaku per badan hukum × tahun buku, baris akun Beban, unit biaya baris. **Aturan simpan dan Ajukan bertambah** (`VAL-BGT-18`) | Tidak |
| Baris jurnal `Posted` | Accounting — `JournalManagement` | Dibaca: realisasi bulan dan kumulatif, aturan Laba Rugi (tanpa `JT` dan pembaliknya), unit biaya baris | Tidak |
| Bagan akun | Accounting — `MasterData/ChartOfAccount` | Dibaca: jenis, saldo normal (tanda nilai anggaran), induk (hierarki) | Tidak |
| Periode dan tahun buku | Accounting — `AccountingPeriod` | Dibaca: bulan terpilih, awal tahun buku, bulan yang sudah tidak Terbuka (pengecualian baris warisan `VAL-BGT-18`) | Tidak |
| Pengaturan akun alokasi | Accounting — `CostAllocation` (bagian 32) | Dibaca: dua akun alokasi badan hukum (`IdAkunAlokasiAsync`). **Aturan `PUT settings` bertambah** (`VAL-ALC-14` diperluas) | Tidak |
| Unit biaya | HR Master Data — Organization (`MstCostCenter`; klasifikasi Pusat Biaya/Pusat Laba milik Accounting, bagian 32) | Dibaca: saringan unit (`CariUnitBiayaAsync` yang ada), kode dan nama untuk kepala laporan, CSV, dan log | Tidak |
| Badan hukum | HR Master Data — Organization | Dibaca lewat penjaga badan hukum dan nama untuk teks log | Tidak |
| Anggaran dan komitmen pengadaan (`PrcBudget`, `PrcBudgetCommitment`) | Procurement | **Tidak dipakai** (`ACC-DEC-320`, `OQ-159-1`) | — |
| Hasil anggaran lawan realisasi | — | **Tidak disimpan** | — |

**Mengapa hasilnya tidak disimpan:** alasan bagian 29.1 berlaku sama — realisasi berubah setiap jurnal disahkan atau
dibalik, anggaran berubah ketika revisi disetujui, dan akun alokasi dapat diatur sesudahnya. Hasil yang disimpan akan
basi tanpa tanda, sementara Laba Rugi di menu sebelahnya sudah berubah.

### 36.2 Class diagram — laporan

```mermaid
classDiagram
    class GeneralLedgerController {
        <<Diperbarui>>
        +GetExpenseBudgetActuals(query)
        +ExportExpenseBudgetActuals(query)
        -TolakTanpaHakAnggaranAsync(query, aksi)
    }
    class AccGeneralLedgerService {
        <<Diperbarui, partial>>
        +GetExpenseBudgetActualAsync(query)
        +BuildExpenseBudgetActualCsvAsync(query)
        -AmbilAnggaranBebanBerlakuAsync(badanHukum, tahun, unit, akunAlokasi)
        -SusunBarisAnggaranBeban(akun, nilai)
    }
    class AccCostAllocationService {
        <<Sudah ada>>
        +IdAkunAlokasiAsync(db, badanHukum)$
    }
    class AccBudgetService {
        <<Sudah ada>>
        +NilaiBertanda(jenis, saldoNormal, nilai)$
        +NilaiBulan(baris)$
    }
    class ExpenseBudgetActualResponse {
        <<Baru>>
        +BudgetAvailable bool
        +BudgetVersionNo int?
        +CostCenterCode string?
        +AllocationNotice string?
        +Rows List
        +Total ExpenseBudgetActualAmountsResponse
    }
    class ExpenseBudgetActualRowResponse {
        <<Baru>>
        +RowKind FinancialStatementRowKind
        +Depth int
        +Amounts ExpenseBudgetActualAmountsResponse
    }
    class ExpenseBudgetActualAmountsResponse {
        <<Baru>>
        +MonthBudget decimal?
        +MonthActual decimal
        +MonthUsage decimal?
        +MonthFlag BudgetUsageFlag?
        +YearToDateBudget decimal?
        +YearToDateActual decimal
        +AnnualBudget decimal?
        +RemainingBudget decimal?
    }
    class BudgetUsageFlag {
        <<Baru, enum>>
        OverBudget = 1
        NoBudget = 2
    }
    GeneralLedgerController --> AccGeneralLedgerService
    AccGeneralLedgerService --> AccCostAllocationService : dua akun alokasi
    AccGeneralLedgerService --> AccBudgetService : tanda dan nilai bulan
    AccGeneralLedgerService ..> ExpenseBudgetActualResponse
    ExpenseBudgetActualResponse --> ExpenseBudgetActualRowResponse
    ExpenseBudgetActualRowResponse --> ExpenseBudgetActualAmountsResponse
    ExpenseBudgetActualAmountsResponse --> BudgetUsageFlag
```

### 36.3 Class diagram — penjagaan akun alokasi

```mermaid
classDiagram
    class BudgetController {
        <<Sudah ada>>
        +ReplaceLines(id, request)
        +ImportLines(id, file)
        +Submit(id)
    }
    class AccBudgetService {
        <<Diperbarui, partial>>
        +ReplaceLinesAsync(id, request, actor, izin)
        +ImportLinesAsync(id, file, actor, izin)
        +SubmitAsync(id, actor, izin)
        -PeriksaAkunAlokasiAsync(anggaran, baris, dariCsv)
        -AmbilBulanTerkunciAsync(badanHukum, tahun)
    }
    class CostAllocationController {
        <<Sudah ada>>
        +SaveSetting(request)
    }
    class AccCostAllocationService {
        <<Diperbarui>>
        +SaveSettingAsync(request, actor)
        +IdAkunAlokasiAsync(db, badanHukum)$
        -AkunSudahDipakaiAsync(akun)
    }
    class AccBudgetLine {
        <<Sudah ada>>
        +AccountId Guid
        +CostCenterId Guid?
    }
    BudgetController --> AccBudgetService
    AccBudgetService --> AccCostAllocationService : dua akun alokasi
    CostAllocationController --> AccCostAllocationService
    AccCostAllocationService --> AccBudgetLine : akun sudah dianggarkan?
```

### 36.4 Penjelasan class

| Class | Status | Lokasi file | Fungsi | Dipanggil oleh | Transaksi DB |
|---|---|---|---|---|---|
| `GeneralLedgerController` | Diperbarui | `GeneralLedger/Controllers/GeneralLedgerController.cs` | + `GetExpenseBudgetActuals` (`GET expense-budget-actuals`) dan `ExportExpenseBudgetActuals` (`GET expense-budget-actuals/export`), keduanya `[AccessAction("Read", "Read General Ledger", ...)]` + `[AccessPermission("GeneralLedger", "Read")]`; sebelum service dipanggil, `TolakTanpaHakAnggaranAsync` memeriksa `Budget : Read`. Pembantu itu **diperbarui**: kini menerima badan hukum, kode periode, nama laporan, dan jenis laporan, bukan `RevenueTargetQuery`, sehingga dipakai kedua laporan; teks penolakan target pendapatan tetap persis sama ("Akses target pendapatan ditolak: tanpa hak Budget : Read."). Konstruktor tidak berubah | — | — |
| `AccGeneralLedgerService` | Diperbarui — berkas `partial` baru | `GeneralLedger/Services/AccGeneralLedgerService.ExpenseBudgetActual.cs` | `GetExpenseBudgetActualAsync`: penjaga badan hukum → periode (`SiapkanPeriodeLaporanAsync`) → unit biaya bila dipilih (`CariUnitBiayaAsync`, nonaktif boleh) → awal tahun buku → akun (`MuatAkunLaporanAsync`) → dua akun alokasi (`AccCostAllocationService.IdAkunAlokasiAsync(_db, …)`) → realisasi bulan dan kumulatif akun Beban selain akun alokasi dari `BarisTanpaTutupTahunAsync` (disaring `CostCenterId` bila unit dipilih) + `JumlahPerAkunAsync` + `NilaiMenurutJenis` → anggaran berlaku (`AmbilAnggaranBebanBerlakuAsync`) → baris hierarki (`SusunBarisAnggaranBeban`) dan total. `AmbilAnggaranBebanBerlakuAsync`: versi `Approved` yang tidak dihapus untuk badan hukum × tahun buku, lalu baris akun berjenis Beban selain akun alokasi (disaring unit bila dipilih), nilai bulan `AccBudgetService.NilaiBulan` diberi tanda `AccBudgetService.NilaiBertanda`, dijumlah per akun | `GeneralLedgerController` | Tidak — baca saja, `AsNoTracking` |
| `AccGeneralLedgerService` | Diperbarui | `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildExpenseBudgetActualCsvAsync`: memanggil `GetExpenseBudgetActualAsync`, menulis CSV lewat `AccLedgerCsv` yang ada | `GeneralLedgerController` | Tidak |
| `AccBudgetService` | Diperbarui — berkas `partial` yang ada | `Budget/Services/AccBudgetService.Lines.cs`, `AccBudgetService.Csv.cs`, `AccBudgetService.Workflow.cs` | + `PeriksaAkunAlokasiAsync(anggaran, baris, dariCsv, ct)` (di `Lines.cs`): mengambil dua akun alokasi lewat `IdAkunAlokasiAsync`; bila belum diatur → tanpa galat. Baris pada akun alokasi menjadi galat kecuali baris warisan (bagian 36.9). Dipanggil `ReplaceLinesAsync` dan `ImportLinesAsync` sesudah `ValidasiBarisAsync` (galat digabung dalam ringkasan yang sama), dan `SubmitAsync` sesudah pemeriksaan "tanpa baris" dan sebelum `PeriksaBulanTerkunciAsync` (galat pertama menjadi `422`). `ValidasiBarisAsync` sendiri **tidak diubah** | `BudgetController` | `SubmitAsync` di dalam transaksi `JalankanAksiAsync` yang ada; pemeriksaan hanya membaca |
| `AccBudgetService` | Sudah ada | `Budget/Services/AccBudgetService.Revision.cs` | `AmbilBulanTerkunciAsync` dan cara memilih versi acuan di `PeriksaBulanTerkunciAsync` dipakai ulang untuk baris warisan; tidak diubah | — | — |
| `AccCostAllocationService` | Diperbarui | `CostAllocation/Services/AccCostAllocationService.cs` | `AkunSudahDipakaiAsync` + pemeriksaan keempat: ada `AccBudgetLine` tidak dihapus pada akun itu yang `AccBudget`-nya tidak dihapus (status apa pun) → `true`. Teks pesan `409` **tidak berubah** (bagian 36.9). `IdAkunAlokasiAsync` dipakai apa adanya | `CostAllocationController` | Tidak — sudah di jalur `PUT settings` yang ada |
| `ExpenseBudgetActualQuery` | Baru | `GeneralLedger/DTOs/FinancialStatementDtos.cs` | `LegalEntityId` (`Guid`), `PeriodCode` (`string?`), `CostCenterId` (`Guid?`) | — | — |
| `ExpenseBudgetActualResponse` | Baru | sama | Kepala laporan (bagian 36.7) + `Rows` + `Total` | — | — |
| `ExpenseBudgetActualRowResponse` | Baru | sama | `RowKind`, `AccountId`, `ParentAccountId`, `AccountCode`, `AccountName`, `Depth`, `IsActive`, `Amounts` — bentuk sama dengan `RevenueTargetRowResponse` | — | — |
| `ExpenseBudgetActualAmountsResponse` | Baru | sama | Empat belas nilai bagian 36.6 | — | — |
| `BudgetUsageFlag` | Baru, enum | `GeneralLedger/Enums/BudgetUsageFlag.cs` | `OverBudget = 1` (Melebihi anggaran), `NoBudget = 2` (Tanpa anggaran). Tanpa nilai bawaan: field tanda bertipe nullable, `null` = tanpa tanda. Dikirim sebagai angka, sama dengan `FinancialStatementRowKind` | — | — |
| `FinancialStatementRowKind` | Sudah ada, enum | `GeneralLedger/Enums/FinancialStatementRowKind.cs` | Dipakai apa adanya (`Account`, `Group`) | — | — |
| `AccessPermissionService` | Sudah ada | Platform | `HasAccessAsync` dipakai lewat `TolakTanpaHakAnggaranAsync` | — | — |

**Mengapa di `GeneralLedgerController`/`AccGeneralLedgerService`.** Alasan bagian 29.3 berlaku sama: realisasi wajib
sama dengan Laba Rugi (`ACC-DEC-317`), dan seluruh pembantu jalur Laba Rugi (`BarisTanpaTutupTahunAsync`,
`JumlahPerAkunAsync`, `NilaiMenurutJenis`, `IndukTampilan`, `MuatAkunLaporanAsync`, `SiapkanPeriodeLaporanAsync`,
`CariUnitBiayaAsync`) adalah `private` di kelas `partial` ini.

**Mengapa berkas `partial` sendiri, bukan memperumum target pendapatan.** Laporan ini menambah saringan unit, akun
alokasi, dan tanda, yang tidak ada di target pendapatan. Memperumum `RevenueTarget.cs` menjadi satu mesin untuk dua
jenis akun menyentuh layar yang sudah diuji (`F69`..`F79`) demi menghemat kira-kira 120 baris. `SusunBarisAnggaranBeban`
memakai **algoritma yang sama** dengan `SusunBarisTarget` (induk tampilan lewat `IndukTampilan`, urutan kode ordinal,
pohon tak terjangkau dijadikan akar); pemersatuan keduanya dicatat sebagai kemungkinan perapian, bukan bagian slice ini.

**Mengapa akun alokasi dibuang di sisi baca, bukan ditandai di bagan akun.** Dua akun alokasi ditentukan di pengaturan
alokasi per badan hukum (bagian 32) dan dapat diatur sesudah anggaran disusun. Membaca `IdAkunAlokasiAsync` setiap
permintaan menjamin laporan selalu sama dengan Laba Rugi per Unit, yang juga membacanya setiap permintaan
(`ACC-DEC-324` butir 6).

### 36.5 Arsitektur folder

```text
Areas/Corporate/AccountingManagement/GeneralLedger/
├── Controllers/
│   └── GeneralLedgerController.cs                          Diperbarui (+2 action, TolakTanpaHakAnggaranAsync diperumum)
├── DTOs/
│   └── FinancialStatementDtos.cs                           Diperbarui (+4 class)
├── Enums/
│   ├── FinancialStatementRowKind.cs                        Sudah ada
│   └── BudgetUsageFlag.cs                                  Baru
└── Services/
    ├── AccGeneralLedgerService.FinancialStatement.cs       Sudah ada (tidak diubah)
    ├── AccGeneralLedgerService.RevenueTarget.cs            Sudah ada (tidak diubah)
    ├── AccGeneralLedgerService.Export.cs                   Diperbarui (+BuildExpenseBudgetActualCsvAsync)
    └── AccGeneralLedgerService.ExpenseBudgetActual.cs      Baru

Areas/Corporate/AccountingManagement/Budget/Services/
├── AccBudgetService.Lines.cs                               Diperbarui (+PeriksaAkunAlokasiAsync, dipanggil ReplaceLinesAsync)
├── AccBudgetService.Csv.cs                                 Diperbarui (ImportLinesAsync memanggil PeriksaAkunAlokasiAsync)
├── AccBudgetService.Workflow.cs                            Diperbarui (SubmitAsync memanggil PeriksaAkunAlokasiAsync)
└── AccBudgetService.Revision.cs                            Sudah ada (dipakai ulang, tidak diubah)

Areas/Corporate/AccountingManagement/CostAllocation/Services/
└── AccCostAllocationService.cs                             Diperbarui (AkunSudahDipakaiAsync + baris anggaran)
```

Tidak ada penyimpangan pola folder. Baris baru ditulis tanpa komentar (kesepakatan kerja Rizki). Tidak ada `DbSet`
baru dan tidak ada pendaftaran service baru: `AccGeneralLedgerService`, `AccBudgetService`, dan
`AccCostAllocationService` sudah terdaftar; `IdAkunAlokasiAsync` bersifat `static` sehingga tidak menambah dependensi
konstruktor.

### 36.6 Nilai per akun (`ACC-DEC-317`..`319`, `324` butir 2–3)

`b` = bulan terpilih (1–12), `t` = tahun buku periode terpilih, `u` = unit terpilih (kosong = semua unit). Akun yang
dihitung: akun berjenis Beban milik badan hukum **selain** dua akun alokasi.

| Nilai | Field | Cara menghitung | Bila anggaran tidak tersedia |
|---|---|---|---|
| Anggaran bulan | `MonthBudget` | Jumlah nilai bulan `b` baris akun itu pada versi berlaku (hanya unit `u` bila dipilih), bertanda `NilaiBertanda` | `null` |
| Realisasi bulan | `MonthActual` | `NilaiMenurutJenis` (debit − kredit) dari baris jurnal `Posted` tanpa `JT` dan pembaliknya pada rentang tanggal periode `b` (hanya unit `u` bila dipilih) | Tetap dihitung |
| Selisih bulan | `MonthVariance` | Realisasi − anggaran (positif = melebihi) | `null` |
| Terpakai bulan | `MonthUsage` | Realisasi ÷ anggaran × 100, dua desimal `AwayFromZero`; anggaran ≤ 0 → `null` ("—") | `null` |
| Tanda bulan | `MonthFlag` | `OverBudget` bila anggaran > 0 dan realisasi > anggaran; `NoBudget` bila anggaran = 0 dan realisasi > 0; selain itu `null` | `null` |
| Anggaran kumulatif | `YearToDateBudget` | Jumlah nilai bulan 1..`b` | `null` |
| Realisasi kumulatif | `YearToDateActual` | Sama dengan realisasi bulan, rentang awal tahun buku s.d. akhir periode `b` | Tetap dihitung |
| Selisih kumulatif | `YearToDateVariance` | Realisasi kumulatif − anggaran kumulatif | `null` |
| Terpakai kumulatif | `YearToDateUsage` | Sama dengan terpakai bulan atas angka kumulatif | `null` |
| Tanda kumulatif | `YearToDateFlag` | Sama dengan tanda bulan atas angka kumulatif | `null` |
| Anggaran setahun | `AnnualBudget` | Jumlah nilai bulan 1..12 | `null` |
| Sisa anggaran | `RemainingBudget` | Anggaran setahun − realisasi kumulatif (negatif = sudah melampaui anggaran setahun) | `null` |

Empat belas field termasuk dua tanda. Akun tanpa baris anggaran pada versi yang ada → anggaran `0` (bukan `null`),
terpakai `null`, dan bila ada realisasi → `NoBudget`.

**Baris induk dan total.** Anggaran dan realisasi induk = jumlah anak (dan nilai akun induk itu sendiri, bila ada);
selisih, terpakai, tanda, dan sisa dihitung **dari jumlah itu** (`ACC-DEC-324` butir 2). Contoh: induk 6-1000 Beban
Utilitas berisi Listrik (anggaran 50 jt, realisasi 56 jt) dan Air (anggaran 10 jt, realisasi 7 jt) → induk anggaran
60 jt, realisasi 63 jt, selisih 3 jt, terpakai 105,00 % Melebihi anggaran — walau Air di bawah anggaran. `Total` =
jumlah akar, berlabel "Total Beban".

**Tanda nilai.** Akun kontra beban (saldo normal Kredit) bertanda negatif di kedua sisi: realisasi lewat
`NilaiMenurutJenis` dan anggaran lewat `NilaiBertanda` (`ACC-DEC-324` butir 3). Anggarannya ≤ 0 sehingga terpakai "—"
dan tidak pernah bertanda.

Nilai rupiah dikirim tanpa pembulatan; hanya persen terpakai yang dibulatkan dua desimal.

**Jaminan kecocokan (`ACC-DEC-317`).** (a) "Semua unit": total realisasi = Total Beban Laba Rugi periode yang sama,
karena kedua akun alokasi saling menghapus per badan hukum pada setiap jurnal `JA`. (b) Satu unit: realisasi bulan =
Beban Langsung unit itu di Laba Rugi per Unit bulan yang sama, karena keduanya memakai baris dasar yang sama dan
membuang akun alokasi yang sama. Kumulatif tidak punya pembanding di Laba Rugi per Unit (laporan itu bulanan).

### 36.7 Kepala laporan, versi, dan unit (`ACC-DEC-316`, `318`, `324` butir 4)

| Field | Isi |
|---|---|
| `LegalEntityId`, `PeriodCode`, `PeriodName`, `FiscalYear`, `PeriodMonth`, `PeriodStartDate`, `PeriodEndDate`, `YearToDateStartDate` | Sama dengan target pendapatan |
| `BudgetAvailable`, `BudgetId`, `BudgetVersionNo`, `BudgetApprovedAt` | Versi `Approved` yang tidak dihapus untuk badan hukum × `t` (paling banyak satu, index unik bagian 28) |
| `BudgetUnavailableReason` | "Belum ada anggaran disetujui untuk {t}." bila tidak ada versi Disetujui; selain itu `null` |
| `CostCenterId`, `CostCenterCode`, `CostCenterName` | Unit terpilih; `null` = semua unit |
| `CostCenterNotice` | Bila unit dipilih: "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung." |
| `AllocationNotice` | Bila akun alokasi sudah diatur: "Realisasi adalah beban langsung. Akun alokasi biaya {kode keluar} dan {kode masuk} tidak dihitung." Bila belum diatur: `null` |

| Keadaan | Respons |
|---|---|
| Ada versi `Approved` | Semua nilai anggaran terisi; versi tampil di kepala |
| Tidak ada versi `Approved` (belum pernah disetujui, atau hanya Draft/Diajukan/Ditolak) | `BudgetAvailable = false`, alasan terisi, seluruh field anggaran, selisih, terpakai, tanda, sisa `null`; realisasi tetap |
| Versi `Superseded` | Tidak pernah dipakai |
| Unit nonaktif dipilih | Diterima; data lama unit itu tetap terbaca (`ACC-DEC-324` butir 4) |
| Unit badan hukum lain atau tidak ada | `400` "Unit biaya tidak ditemukan pada badan hukum ini." (pesan Laba Rugi yang ada) |

Satu versi berlaku untuk seluruh bulan; bulan yang periodenya sudah tidak Terbuka tetap konsisten antar versi karena
revisi tidak dapat mengubahnya (`VAL-BGT-10`).

### 36.8 Susunan baris (`ACC-DEC-318`)

1. Anggota: akun berjenis Beban milik badan hukum (`MuatAkunLaporanAsync`, termasuk induk dan akun nonaktif)
   **kecuali** dua akun alokasi.
2. Induk tampilan: `IndukTampilan` yang ada (naik ke induk berjenis sama).
3. Akun ditampilkan bila sekurang-kurangnya satu dari anggaran bulan, realisasi bulan, anggaran kumulatif, realisasi
   kumulatif, atau anggaran setahun ≠ 0 pada dirinya atau keturunannya (`null` dianggap 0). Akun yang nol di semua
   kolom disembunyikan.
4. Baris induk ber-`RowKind = Group`, akun daun `Account`; `Depth` mulai 0; urut kode akun ordinal.
5. Akun Pendapatan tidak pernah tampil (`ACC-DEC-314`).
6. Induk yang anaknya hanya akun alokasi tidak tampil, karena jumlahnya nol.

### 36.9 Akun alokasi pada anggaran dan pada pengaturan alokasi (`ACC-DEC-317` butir 4, `324` butir 7)

**Masalah yang diselesaikan desain.** `ACC-DEC-317` butir 4 menolak baris anggaran pada akun alokasi. Namun anggaran
yang sudah Disetujui sebelum aturan ini mungkin memuat baris semacam itu, dan revisinya menyalin seluruh baris
(`ReviseAsync`). Bila baris itu bernilai di bulan yang sudah tidak Terbuka, menghapusnya mengubah bulan terkunci dan
ditolak `VAL-BGT-10`; mempertahankannya ditolak aturan baru. Revisi menjadi buntu. Karena itu aturannya dipersempit
(`VAL-BGT-18`):

| Keadaan baris pada akun alokasi | Simpan baris (layar, CSV) | Ajukan |
|---|---|---|
| Akun alokasi belum diatur untuk badan hukum itu | Tidak diperiksa | Tidak diperiksa |
| Baris baru, atau versi bukan revisi (`SourceBudgetId` kosong) | **Ditolak** | **Ditolak** `422` |
| **Baris warisan**: versi revisi, pasangan akun × unit yang sama ada di versi acuan (versi Disetujui tahun itu selain dirinya; bila tidak ada, versi sumber — cara yang sama dengan `VAL-BGT-10`), dan seluruh nilai bulan yang periodenya **masih Terbuka** = 0 | Diterima | Diterima |
| Baris warisan yang masih bernilai di bulan Terbuka | **Ditolak**, menyebut bulan Terbuka pertama yang bernilai | **Ditolak** `422` |

Bulan yang sudah tidak Terbuka pada baris warisan tetap wajib sama dengan versi acuan (`VAL-BGT-10`, tidak berubah).
Baris warisan tidak pernah dihitung laporan ini (bagian 36.6). Versi yang sudah Disetujui atau sedang Diajukan saat
rilis **tidak diubah**; persetujuan tidak memeriksa ulang baris.

Contoh. Anggaran 2027 versi 2 Disetujui memuat 6-9100 Alokasi Biaya Keluar unit LDR Rp 1.000.000 per bulan (disusun
sebelum aturan ini). Pada Agustus 2027, Januari–Juli sudah tidak Terbuka. Staf membuat revisi versi 3: baris 6-9100 LDR
ikut tersalin. Menyimpan baris tanpa perubahan → ditolak "Baris 4: akun 6-9100 adalah akun alokasi biaya; nilai Agustus
yang masih Terbuka wajib 0." Staf mengosongkan Agustus–Desember → diterima; Januari–Juli tetap Rp 1.000.000. Menambah
baris baru 6-9200 unit RI → ditolak "Baris 9: akun 6-9200 adalah akun alokasi biaya dan tidak boleh dianggarkan."

**Pengaturan akun alokasi (`VAL-ALC-14` diperluas).** `AkunSudahDipakaiAsync` kini juga mengembalikan `true` bila akun
itu dipakai baris anggaran yang tidak dihapus pada anggaran yang tidak dihapus, berstatus apa pun. Dengan begitu baris
warisan baru tidak dapat lahir lagi: akun yang sudah dianggarkan tidak dapat dijadikan akun alokasi. Pemeriksaan tetap
hanya untuk akun yang **baru** dipilih (akun yang sudah terpasang tidak diperiksa ulang, perilaku yang ada). Teks pesan
`409` sengaja **tidak diubah** — "Akun {kode} {nama} sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi
yang belum pernah dipakai." — supaya uji `F116` dan skrip `fin-003-01` tetap berlaku; saran di kalimat kedua tetap
benar untuk penyebab baris anggaran.

### 36.10 Hak akses (`ACC-DEC-321`)

| Lapis | Tempat | Hasil bila tidak punya |
|---|---|---|
| `GeneralLedger : Read` | `[AccessPermission("GeneralLedger", "Read")]` | `403` dari filter platform |
| `Budget : Read` | Controller, `TolakTanpaHakAnggaranAsync` yang ada (memanggil `AccessPermissionService.HasAccessAsync(User, "Budget", "Read")`) sebelum service dipanggil | `403` `ApiResponse.Fail` dengan pesan yang sama dengan filter: "Anda tidak memiliki akses ke menu atau fitur ini." |

Tidak ada batas baca per unit: pemegang kedua hak melihat seluruh unit (`ACC-DEC-321`). Hak simpan dan Ajukan anggaran
(`Budget : Create`/`Update`) serta hak pengaturan alokasi (`CostAllocation : Update`) tidak berubah; yang bertambah
hanya aturan validasinya.

### 36.11 Pencatatan audit (`ACC-DEC-321`)

| Aksi logger | Kapan | Teks pesan | Dilarang masuk |
|---|---|---|---|
| `FinancialStatement.ExpenseBudgetActual` (**baru**) | `GET expense-budget-actuals` berhasil | "Realisasi anggaran beban {periode} badan hukum {nama} unit {kode unit atau semua unit} berhasil diambil; anggaran: Anggaran {t} versi {n}." atau "…; belum ada anggaran disetujui untuk {t}." | Seluruh nominal, persen terpakai, nama akun |
| `FinancialStatement.ExpenseBudgetActual` | Gagal validasi atau tanpa `Budget : Read` | `WarningAsync` dengan pesan galatnya; untuk hak: "Akses realisasi anggaran beban ditolak: tanpa hak Budget : Read." | Sama |
| `GeneralLedger.Export` (lama) | `GET expense-budget-actuals/export` | "Realisasi anggaran beban {periode} badan hukum {nama} unit {kode unit atau semua unit} diunduh: {jumlah} baris; anggaran: Anggaran {t} versi {n}." | Seluruh nominal dan isi berkas |
| `Budget.Lines` (lama, dipakai `PUT lines` dan `POST lines/import`), `Budget.Submit` (lama) | Ditolak `VAL-BGT-18` | Pesan galat yang ada (ringkasan baris), lewat `CatatAsync` controller yang sudah ada | Angka anggaran |
| `CostAllocation.Setting` (lama) | Ditolak `VAL-ALC-14` karena baris anggaran | Pesan `409` yang sama | — |

Isi wajib ditulis di **teks pesan**, karena `LoggerService` tidak menyimpan objek muatan. Tidak ada aksi logger baru di
sisi anggaran maupun alokasi.

### 36.12 CSV (`ACC-DEC-321`, `324` butir 10)

Format sama dengan CSV laporan lain lewat `AccLedgerCsv`: BOM UTF-8, pemisah `;`, koma desimal, sel berawalan `=`, `+`,
`-`, `@` dinetralkan. Nama berkas `realisasi-anggaran-beban_{periode}.csv`, atau `realisasi-anggaran-beban_{periode}_{kode
unit}.csv` bila unit dipilih.

| Bagian | Isi |
|---|---|
| Kepala | Laporan "Realisasi Anggaran Beban"; Badan Hukum; Periode; Kumulatif (tanggal awal s.d. akhir); Unit ("Semua unit" atau kode dan nama); Anggaran ("Anggaran 2027 versi 2" atau alasan tidak tersedia); Catatan alokasi (bila ada); Diunduh |
| Kolom | Kode Akun; Nama Akun; Anggaran Bulan; Realisasi Bulan; Selisih Bulan; Terpakai Bulan (%); Tanda Bulan; Anggaran Kumulatif; Realisasi Kumulatif; Selisih Kumulatif; Terpakai Kumulatif (%); Tanda Kumulatif; Anggaran Setahun; Sisa Anggaran |
| Isi kolom tanda | "Melebihi anggaran", "Tanpa anggaran", atau kosong |
| Baris | Hierarki seperti CSV Laba Rugi: nama akun diberi inden dua spasi per tingkat; sel bernilai `null` ditulis kosong |
| Penutup | Baris "Total Beban" |

### 36.13 Kode status

| Kode | Endpoint | Kapan | Contoh pesan |
|---|---|---|---|
| `200` | Laporan | Berhasil, termasuk tanpa anggaran Disetujui | "Realisasi anggaran beban Juli 2027 badan hukum … unit semua unit berhasil diambil; anggaran: Anggaran 2027 versi 2." |
| `400` | Laporan | Bentuk periode salah; unit tidak ada di badan hukum itu; penjaga badan hukum | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." / "Unit biaya tidak ditemukan pada badan hukum ini." |
| `403` | Laporan | Tanpa `GeneralLedger : Read` atau tanpa `Budget : Read` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Laporan | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |
| `400` | `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import` | Baris akun alokasi (`VAL-BGT-18`), digabung dengan galat baris lain | "Baris anggaran tidak disimpan: …" dengan daftar galat per baris (pola yang ada) |
| `422` | `POST /budgets/{id}/submit` | Baris tersimpan memuat akun alokasi (`VAL-BGT-18`) | "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: 6-9100 · Laundry. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya." |
| `409` | `PUT /cost-allocation/settings` | Akun baru dipilih sudah dipakai baris anggaran (`VAL-ALC-14`) | "Akun 6-1100 Beban Listrik sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." |

Periode memakai `SiapkanPeriodeLaporanAsync` yang ada (`400` bentuk salah, `404` tidak ada), sama dengan target
pendapatan (`ACC-DEC-324` butir 1).

### 36.14 Status model dan migration

**Tidak ada tabel atau kolom yang berubah. Tidak ada migration.** Seluruh data yang dibaca sudah ada sejak
`AddAccountingBudget` (bagian 28), `AddBudgetAndPeriodClosingApprovalLevels` (bagian 35), dan alokasi biaya (bagian 32).
Enum `BudgetUsageFlag` hanya hidup di respons, tidak disimpan.

**Rilis dan mundur.** Rilis cukup memasang kode; tanpa downtime dan tanpa pengisian data. Mundur = memasang kode
sebelumnya; tidak ada data yang perlu dikembalikan karena laporan tidak menulis apa pun dan aturan baru hanya
menolak. Sebelum rilis ke produksi, Rizki dapat memeriksa lewat layar Anggaran apakah ada versi berlaku yang memuat
baris akun alokasi (bagian 36.17); temuan itu tidak menahan rilis.

### 36.15 Data master awal

Tidak ada. Laporan bermakna setelah ada versi anggaran Disetujui untuk tahun buku yang dipilih; sebelum itu laporan
tetap terbuka dengan realisasi dan catatan tanpa anggaran. Tanpa pengaturan akun alokasi, laporan tetap berjalan dan
seluruh akun Beban dihitung (`AllocationNotice` kosong).

### 36.16 Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Tabel atau cache hasil anggaran lawan realisasi | Bagian 36.1 |
| Peringatan atau blokir saat jurnal melebihi anggaran | `ACC-DEC-323`, `OQ-323-1` (ACC-FIN-017 bagian pengendalian) |
| Komitmen pengadaan (PO belum diterima) | `ACC-DEC-320`, `OQ-159-1` |
| Ringkasan per unit di satu layar, atau rincian per unit dalam satu baris akun | `ACC-DEC-316` — satu unit per tampilan lewat saringan |
| Laba anggaran, Pendapatan di laporan yang sama | `ACC-DEC-314`; Target Pendapatan tetap terpisah; laba → ACC-FIN-016 |
| CAPEX | `ACC-DEC-314`; ACC-FIN-014 |
| Pemilihan versi lama (Digantikan) | `ACC-DEC-318` |
| Ambang selain dua tanda | `ACC-DEC-319` |
| Pembanding tahun lalu, perkiraan akhir tahun | `ACC-DEC-314` |
| Batas baca per unit | `ACC-DEC-321` |
| Memperumum `RevenueTarget.cs` menjadi satu mesin untuk dua laporan | Bagian 36.4 |
| Mengubah `ValidasiBarisAsync` atau `PeriksaBulanTerkunciAsync` | Bagian 36.4 — pemeriksaan baru berdiri sendiri agar `VAL-BGT-01`..`17` tidak bergeser |
| Mengubah teks pesan `VAL-ALC-14` | Bagian 36.9 |
| Membersihkan baris akun alokasi pada versi yang sudah Disetujui | `ACC-DEC-324` butir 7 — versi Disetujui tidak pernah diubah |
| Menandai akun alokasi di bagan akun | Bagian 36.4 |
| Controller, service, Resource, atau Action hak baru | Bagian 36.4, 36.10 |
| Membaca `PrcBudget` | `ACC-DEC-320` |
| Menyentuh `PeriksaSembilanSyaratAsync`, kejadian keuangan, jurnal berulang, `JA`, `JT`, Procurement | `ACC-DEC-323` |

### 36.17 Pengujian developer

Skenario `F198`..`F215` di `testing/acceptance-test-matrix.md` bagian 15, lewat API dan layar terhadap DB dev, tanpa
SQL tulis dan tanpa automated test (`ACC-DEC-081`). Kebutuhan data dan izin:

| Kebutuhan | Mengapa | Izin |
|---|---|---|
| Versi anggaran Disetujui yang memuat beberapa akun Beban di dua unit atau lebih | Membuktikan saringan unit, tanda, dan hierarki | Bila versi yang ada (2026 v2, 2031 v4) tidak mencukupi: Rizki — pembuatan dan persetujuan revisi anggaran uji bersifat permanen |
| Jurnal `Posted` beban di unit yang dianggarkan, ada yang melebihi | Tanda Melebihi anggaran | Pakai jurnal yang ada bila cukup; jurnal uji baru butuh izin Rizki |
| Akun alokasi sudah diatur dan ada jurnal `JA` pada bulan uji | Membuktikan akun alokasi dibuang dan jaminan Laba Rugi per Unit | Alokasi November 2026 (uji `fin-003`) sudah ada di DB dev |
| Draft revisi anggaran uji untuk `VAL-BGT-18` | Simpan dan Ajukan dengan baris akun alokasi | Rizki; draft dihapus atau dibiarkan Draft sesudah uji |
| Akun Beban uji yang sudah dianggarkan untuk `VAL-ALC-14` | `PUT settings` dengan akun itu ditolak sebelum menyentuh pengaturan; pengaturan sudah terkunci `JA` sehingga penolakan `VAL-ALC-15` dapat mendahului | Rizki — bila terkunci, `VAL-ALC-14` dibuktikan dari source dan pada badan hukum tanpa pengaturan bila ada |
| Akun dengan `GeneralLedger : Read` tanpa `Budget : Read` | `403` lapis dua | Rizki — `POST` role-access menimpa seluruh policy pasangan; cadangkan dan pulihkan |
| Pemeriksaan baris warisan di DB dev | Mengetahui apakah versi berlaku yang ada memuat baris akun alokasi | Baca saja lewat `GET /budgets/{id}`; tanpa izin khusus |

### 36.18 Keputusan yang diminta di gerbang (`OQ-324-1`)

**Disetujui seluruhnya** sebagai usulan desain — Rizki, 14 Desember 2026, `GATE-DESAIN-1214` ("saya setujui desain
ACC-FIN-015"). Kolom "Pilihan lain" tetap dicatat sebagai jejak alternatif yang ditolak.

| # | Usulan desain | Pilihan lain | Bila pilihan lain dipilih |
|---|---|---|---|
| 1 | `VAL-BGT-18` dengan pengecualian baris warisan (bulan Terbuka wajib 0) — bagian 36.9 | (a) Tolak mutlak semua baris akun alokasi; (b) baris warisan boleh dipertahankan dengan nilai apa pun | (a) revisi anggaran lama yang memuat baris semacam itu buntu di `VAL-BGT-10`; (b) total anggaran Beban di layar Anggaran bisa berbeda dari laporan untuk bulan mendatang |
| 2 | Teks `VAL-ALC-14` tidak diubah | Ganti menjadi "…sudah dipakai jurnal, aturan, atau anggaran…" | Uji `F116` dan skrip `fin-003-01` perlu diperbarui |
| 3 | Berkas `partial` sendiri, tidak memperumum target pendapatan | Satu mesin untuk dua laporan | Uji ulang `F69`..`F79` wajib, slice membesar |
| 4 | Enum `BudgetUsageFlag` (nullable) untuk tanda | Dua field boolean per rentang | Empat field, bentuk respons lebih panjang; perilaku sama |
| 5 | Catatan alokasi (`AllocationNotice`) selalu tampil bila akun alokasi diatur | Tanpa catatan | Pembaca tidak tahu mengapa angka berbeda dari "beban" yang memuat alokasi |
