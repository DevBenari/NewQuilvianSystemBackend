# Kabar Accounting: Berkas Interface Pajak Sudah Masuk Integration

| Field | Nilai |
|---|---|
| Dari | Rizki, owner modul Accounting |
| Untuk | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus PIC Pajak rumah sakit |
| Tanggal | 10 Desember 2026 |
| Menindaklanjuti | Surat kami `accounting/evidence/24` bagian 2.3 dan 7 ("nomor commit dikabarkan begitu ter-push") |
| Sifat | **Pemberitahuan.** Tidak ada keputusan baru, dan kontrak tidak berubah: tetap `ACC-XMOD-0.9` bagian 14 ([cross-module-contract.md](../contracts/cross-module-contract.md)) |
| Berlaku sejak | Branch `rizkiG` di-merge Rizki ke `QuilvianIntegrationBackend`. Berkas interface ada di commit `1836002d` |

Surat ini berdiri sendiri. Anda tidak perlu membuka dokumen blueprint Accounting lain untuk mulai bekerja.

---

## 1. Ringkasan

Berkas interface, DTO, dan enum Lampiran A kini ada di source Accounting, dengan bentuk persis Lampiran A bagian 14.2–14.4.
Dengan begitu gerbang `{ACC-LAMPIRAN-A}` di roadmap Finance terbuka, dan tiga pekerjaan Finance dapat jalan:

- `BE-FIN-156`;
- kriteria 8 `BE-FIN-159` (`FinanceTaxDepositSource`);
- tahap 2 `BE-FIN-160`.

Laporan **Transaksi & Rekonsiliasi Pajak** Accounting juga sudah jadi: backend `BE-ACC-FIN-008-07` dan layar
`FE-ACC-FIN-008-07`. Saat ini laporan itu menampilkan Finance "Belum menyediakan antarmuka". Begitu kelas Finance
terdaftar, data Finance terbaca tanpa perubahan apa pun di sisi kami.

---

## 2. Mengambil berkas

Ambil `QuilvianSystemBackend` integration ke branch `Yasmina` dengan alur yang biasa Anda pakai. Kami sudah
mensimulasikan penggabungan `rizkiG` ke `origin/Yasmina` secara baca saja (`git merge-tree`, 10 Desember 2026).
Hasilnya:

| Pemeriksaan | Hasil |
|---|---|
| Konflik | Tidak ada |
| Berkas Finance dan `Program.cs` | Tidak tersentuh |
| Snapshot EF | 1.147 blok tabel di `Yasmina` → 1.150 sesudah digabung. Tidak ada blok yang hilang; tiga blok baru milik migration di bawah |
| Migration baru bagi `Yasmina` | Satu: `20261209024013_AddBudgetAndPeriodClosingApprovalLevels` (persetujuan bertingkat anggaran dan tutup periode, milik Accounting) |

**Migration itu wajib diterapkan** ke database yang Anda pakai bila belum ada di `__EFMigrationsHistory`. Migration ini
menambah dua kolom pada `AccAccountingPeriod`. Tanpa kedua kolom itu, setiap pembacaan periode akuntansi gagal,
termasuk laporan pajak yang ingin Anda periksa.

Untuk memastikan berkasnya sudah ada di branch Anda:

```bash
git log --oneline -1 -- Areas/Corporate/AccountingManagement/GeneralLedger/Services/IAccTaxTransactionSource.cs
```

Perintah itu harus menampilkan `1836002d`.

---

## 3. Berkas yang tersedia

Semua berkas berada di `Areas/Corporate/AccountingManagement/GeneralLedger/`.

| Berkas | Namespace | Isi |
|---|---|---|
| `Services/IAccTaxTransactionSource.cs` | `QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services` | `SourceModule`, `SourceName`, `GetTaxTransactionsAsync(AccTaxSourceQuery, CancellationToken)` |
| `Services/IAccTaxDepositSource.cs` | sama | `GetTaxDepositsAsync(AccTaxSourceQuery, CancellationToken)` |
| `DTOs/TaxSourceContractDtos.cs` | `…GeneralLedger.DTOs` | `AccTaxSourceQuery`, `AccTaxSourceResult`, `AccTaxTransactionRow`, `AccTaxDepositResult`, `AccTaxDepositRow` |
| `Enums/AccTaxDirection.cs` | `…GeneralLedger.Enums` | `WithheldByHospital = 1`, `WithheldFromHospital = 2`, `SelfPaid = 3` |
| `Enums/AccTaxRowStatus.cs` | sama | `Active = 1`, `Cancelled = 2`, `Reversal = 3`, `Replacement = 4` |
| `Enums/AccTaxPartyKind.cs` | sama | `Business = 1`, `Person = 2`, `Unknown = 3` |

Jenis pajak memakai `AccountTaxType` yang sudah Anda pakai di `FinTaxDepositTypes`
(`…MasterData.ChartOfAccount.Enums`, nilai 1–9 bagian 14.3).

Lima enum lain di folder yang sama (`TaxSourceAvailability`, `TaxReconciliationSide`, `TaxReconciliationStatus`,
`TaxDepositStatus`, `TaxJournalLinkStatus`) hanya dipakai laporan Accounting. Finance tidak perlu memakainya.

---

## 4. Yang dikerjakan Finance

| Task Finance | Pekerjaan | Pendaftaran di blok Finance `Program.cs` (wewenang Finance, Lampiran A 14.1 butir 2) |
|---|---|---|
| `BE-FIN-156` | `FinanceTaxTransactionSource`, `SourceModule` persis `"Finance"` | `builder.Services.AddScoped<IAccTaxTransactionSource, FinanceTaxTransactionSource>();` |
| `BE-FIN-159` kriteria 8 | `FinanceTaxDepositSource` | `builder.Services.AddScoped<IAccTaxDepositSource, FinanceTaxDepositSource>();` |
| `BE-FIN-160` tahap 2 | Ringkasan masa membaca modul lain lewat implementasi `IAccTaxTransactionSource` selain Finance | Tidak ada baris baru |

Untuk laporan Accounting, `BE-FIN-156` dan kriteria 8 `BE-FIN-159` sudah cukup. Baris Finance yang status setornya
kosong beralasan ("total pajak masa dari modul lain belum tersedia") diturunkan statusnya oleh Accounting dari
`IAccTaxDepositSource`, dengan rumus yang sama dengan `FIN-DES-156` (`ACC-DEC-311`). `BE-FIN-160` tetap dibutuhkan untuk
layar Setoran Pajak Finance sendiri. Bila nanti baris Finance membawa status sendiri (kriteria 10), Accounting
menampilkannya apa adanya.

---

## 5. Cara Accounting memanggil kelas Anda

Ringkasan perilaku source Accounting (`AccGeneralLedgerService.TaxReconciliation.cs`), supaya implementasi Finance tidak
tersandung saat diuji.

| Hal | Perilaku |
|---|---|
| Urutan dan batas waktu | Finance → Payroll → Billing, berurutan. Setiap panggilan dibatasi 30 detik dan ikut batal bila pengguna membatalkan permintaan. Batas itu bekerja lewat `CancellationToken`: kelas yang tidak meneruskan token ke kuerinya tetap ditunggu sampai selesai, baru kemudian dinyatakan "Tidak menjawab dalam 30 detik" |
| Panggilan berulang | Dalam satu permintaan, antarmuka transaksi dapat dipanggil beberapa kali: sekali untuk bulan laporan, lalu sekali per bulan jendela P..P+2 bila perlu menurunkan status setor. Antarmuka setoran dipanggil sekali per masa. Setiap panggilan mendapat batas 30 detik sendiri |
| `AccTaxSourceQuery` | `StartDate` dan `EndDate` adalah tanggal pertama dan terakhir bulan, tanpa jam, `DateTimeKind.Unspecified`. Untuk setoran, `PeriodCode` = masa pajak yang diminta |
| `SourceModule` | Dicocokkan tanpa membedakan huruf besar dan kecil, sesudah spasi dibuang. Selain Finance, Payroll, dan Billing diabaikan. Bila satu modul terdaftar dua kali, yang pertama dipakai |
| Galat dan jawaban `null` | Modul tampil "Gagal dibaca". Jenis galatnya dicatat di log `FinancialStatement.TaxSource`; isi barisnya tidak |
| `Available = false` | `UnavailableReason` tampil apa adanya, dipotong 300 karakter |
| Pemeriksaan per baris, berurutan | Kombinasi jenis × arah ada di bagian 14.7 → status baris dikenal → `TaxAmount` ≥ 0 → `RowId` terisi dan tidak ganda dalam satu jawaban → baris Pembalik dan Pengganti punya `CorrectsRowId` → `BookingDate` di dalam `StartDate`..`EndDate` → setiap butir wajib berisi nilai atau alasan |
| Baris yang gagal diperiksa | Tetap tampil, tidak dihitung, dan alasannya ada di `notCountedReason` daftar transaksi. Jumlahnya ada di `uncountedRowCount` sumber |
| Penyamaran | Diulang Accounting untuk bulan laporan: digit NPWP/NIK selain empat terakhir menjadi `•`; nama selain badan usaha menjadi huruf awal per kata ditambah `*`. Bila ada yang diperbaiki, `maskingCorrected = true` dan log Warning tercatat |
| `DepositStatus` | 1–3 ditampilkan apa adanya. Nilai lain atau kosong → status diturunkan Accounting |
| Setoran yang dihitung | Tidak batal, jenis dan masa sama, `Amount` > 0, dan NTPN terisi |

---

## 6. Empat hal yang perlu dijaga

**1. Konstruktor kelas Anda ikut dibentuk di setiap endpoint General Ledger.** `AccGeneralLedgerService` menerima
`IEnumerable<IAccTaxTransactionSource>` dan `IEnumerable<IAccTaxDepositSource>` di konstruktornya. Kontainer DI membentuk
semua implementasi terdaftar setiap kali service itu dibentuk, jadi tidak hanya untuk laporan pajak, tetapi juga untuk Buku
Besar, Neraca Saldo, Laba Rugi, Neraca, Rekap Akun Pajak, dan Laba Rugi per Unit. Perlindungan 30 detik dan penangkapan
galat kami hanya berlaku saat method dipanggil, bukan saat objek dibentuk. Karena itu:

- jaga konstruktor tetap ringan, tanpa kueri;
- pastikan setiap dependensinya terdaftar;
- sesudah mendaftar, buka satu laporan General Ledger (misalnya Buku Besar) dan pastikan masih `200`.

**2. Hindari lingkaran DI di `BE-FIN-160`.** Kriteria 2 kartu itu meminta ringkasan masa membaca modul lain lewat
`IAccTaxTransactionSource` selain Finance, dan kriteria 10 meminta baris Finance membawa status setor turunan. Lingkaran
terjadi bila dua hal ini berlaku bersamaan:

- `FinanceTaxTransactionSource` menyuntik `FinanceTaxPeriodSummaryService`;
- `FinanceTaxPeriodSummaryService` menyuntik `IEnumerable<IAccTaxTransactionSource>`.

Penyaringan `SourceModule != "Finance"` mencegah kelas memanggil dirinya sendiri, tetapi tidak mencegah lingkaran saat
objek dibentuk. Akibatnya kembali ke butir 1: seluruh endpoint General Ledger gagal. Ambil daftar sumber saat method
berjalan, atau pisahkan perhitungan status dari kelas antarmuka.

**3. Tanggal memakai kalender WIB.** `FinPayment.PaidAt` bertipe `DateTimeOffset` (`timestamptz`). Npgsql 9 hanya
menerima nilai UTC untuk kolom itu, dan Accounting menilai `BookingDate.Date` terhadap `StartDate`..`EndDate`. Saring dan
isi tanggal dengan WIB:

```csharp
var wib = TimeSpan.FromHours(7);
var dari = new DateTimeOffset(query.StartDate.Date, wib).ToUniversalTime();
var sampai = new DateTimeOffset(query.EndDate.Date.AddDays(1), wib).ToUniversalTime();

var pembayaran = db.FinPayments.AsNoTracking()
    .Where(x => x.PaidAt >= dari && x.PaidAt < sampai);

var bookingDate = paidAt.ToOffset(wib).Date;
```

**Contoh.** Pembayaran `PAID` 1 September 2026 pukul 06.30 WIB tersimpan sebagai 31 Agustus 23.30 UTC. Bila
`BookingDate` diambil dari tanggal UTC, baris itu ikut terkirim saat laporan September diminta, tetapi bertanggal 31 Agustus.
Accounting lalu menandainya "Di luar bulan yang diminta" dan tidak menghitungnya.

**4. `ApplicationDbContext` dipakai bersama.** Dalam satu permintaan, kelas Anda dan Accounting memakai instance yang sama.
Accounting menunggu setiap panggilan selesai lebih dulu, jadi aman, asalkan:

- kueri di dalam kelas Anda juga dijalankan berurutan, tanpa `Task.WhenAll` pada konteks yang sama;
- semua kueri memakai `AsNoTracking`, sesuai aturan 14.5 butir 1.

---

## 7. Cara memeriksa dari sisi Accounting

Endpoint (semua `GET`, prefix `api/v1/corporate/accounting/general-ledger`, Swagger tag "Corporate / Accounting / General
Ledger"):

| Path | Query |
|---|---|
| `/tax-reconciliation` | `legalEntityId`, `periodCode` (`YYYY-MM`) |
| `/tax-reconciliation/transactions` | + `taxType`, `sourceModule`, `onlyUnlinked`, `pageNumber`, `pageSize` (maks. 100) |
| `/tax-reconciliation/journal-lines` | + `taxType` (wajib) |
| `/tax-reconciliation/export`, `/tax-reconciliation/transactions/export` | CSV |

**Hak akses.** Akses Role → General Ledger → "Read Tax Transaction" (`GeneralLedger : ReadTaxTransaction`). Hak ini
belum dicentang di pasangan Departemen × Jabatan mana pun. SuperAdmin lolos. Sebagai PIC Pajak, Anda yang menentukan
peran mana yang perlu diberi hak ini. Layarnya ada di menu Akuntansi → **Transaksi & Rekonsiliasi Pajak**
(`/corporate/accounting/tax-reconciliation`), sesudah frontend `RizkiV2` juga di-merge ke integration.

**Yang diharapkan sesudah `FinanceTaxTransactionSource` dan `FinanceTaxDepositSource` terdaftar:**

| Bagian respons | Harapan |
|---|---|
| `sources[]` Finance | `availability` 1 "Tersedia", `rowCount` sesuai data, `uncountedRowCount` 0, `maskingCorrected` `false` |
| `depositSource` | `availability` 1 "Tersedia" |
| `/transactions?sourceModule=Finance` | Tidak ada `notCountedReason` yang menyebut isian kosong, kombinasi, tanggal, atau pengenal. `counted` `false` hanya wajar untuk Pembalik ("tidak dijumlah ke pembanding") serta PPh 25/29 dan Pajak Lainnya ("tidak direkonsiliasi") |
| `journalLinkStatus` baris Finance | 6 "Tanpa rujukan kejadian". Ini wajar selama slice kejadian pajak Finance (`FIN-OQ-156`) belum ada, karena butir 11 dikirim kosong "belum ada kejadian akuntansi" |
| Baris pembanding | Selisih terhadap buku besar **bukan** tanda antarmuka keliru. Sisi buku besar hanya membaca akun bertanda Jenis Pajak di Bagan Akun, dan jurnal pajak Finance belum ada |
| Log `FinancialStatement.TaxSource` | Kosong. Entri Warning atau Error di sini berarti ada sumber ganda, sumber asing, penyamaran diperbaiki, sumber lambat, atau galat |

---

## 8. Sesudah ini

| Langkah | Pelaku |
|---|---|
| Menerapkan migration `20261209024013` ke database Finance bila belum ada | Yasmin |
| `BE-FIN-156`, kriteria 8 `BE-FIN-159`, tahap 2 `BE-FIN-160`, termasuk pendaftaran DI | Finance |
| Mengabari Rizki: commit, bulan pajak yang berisi data Finance, dan database yang dipakai | Yasmin |
| Uji ulang `F144`..`F152` bersama: dua belas butir, tautan jurnal, pembalik/pengganti, status setor, penyamaran, sumber gagal/lambat, baris tidak sah. Hasilnya dicatat di laporan `BE-ACC-FIN-008-07` | Rizki bersama Yasmin |
| Memberi hak `GeneralLedger : ReadTaxTransaction` ke peran staf pajak | Admin sistem, atas arahan PIC Pajak |
| Antarmuka Payroll dan Billing | Payroll, Billing |

Bila menemukan perbedaan antara berkas di source dan Lampiran A, mohon kabari kami. Source Accounting yang kami sesuaikan,
bukan implementasi Finance.

---

## 9. Rujukan

| Berkas | Isi |
|---|---|
| `docs/module-blueprints/accounting/contracts/cross-module-contract.md` bagian 14 (`ACC-XMOD-0.9`) | Bentuk interface, ruas, aturan perilaku, bunyi alasan baku, kombinasi jenis × arah, tafsir bersama |
| `docs/module-blueprints/accounting/task/report/backend/BE-ACC-FIN-008-07.md` | Laporan backend: berkas, rujukan baris source, hasil uji, butir `SOURCE VERIFIED` `F144`..`F152` |
| `docs/module-blueprints/accounting/task/report/frontend/FE-ACC-FIN-008-07.md` | Laporan layar Transaksi & Rekonsiliasi Pajak |
| `docs/module-blueprints/accounting/evidence/24-balasan-accounting-atas-surat-finance-26-dan-27.md` | Surat sebelumnya: ratifikasi kode kelima, konfirmasi pemetaan, rumus status setor |
| `docs/module-blueprints/finance-management/roadmap/01-backend-roadmap.md` (branch `Yasmina`), bagian REV-26 | Kartu `BE-FIN-156`..`160` dan gerbang `{ACC-LAMPIRAN-A}` |
