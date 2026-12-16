# Matriks Peran dan Hak Accounting untuk Produksi

| Field | Nilai |
|---|---|
| Status | Usulan siap pakai, teruji di UAT 15 Desember 2026. Admin sistem menerapkannya atas arahan Rizki |
| Menutup | Syarat K-1 laporan kesiapan 14 Desember 2026 |
| Acuan kontrak | `contracts/permission-audit-matrix.md` (`ACC-PERMISSION-0.19`), tujuh peran `ACC-DEC-055` |
| Bukti | `10-uji-matriks-izin.json`: ketujuh peran menerima 403 tepat sesuai matriks ini pada 150 endpoint (U02, label UAT agen) |
| Pembaca | Admin sistem, Rizki, akuntan |

## 1. Tujuh peran

| Peran | Untuk siapa | Inti pekerjaannya |
|---|---|---|
| Accounting Viewer | Pimpinan unit, pembaca laporan | Membaca semua menu Accounting kecuali rekonsiliasi pajak |
| Accounting Staff | Staf akuntansi | Menyusun dan mengajukan jurnal, menyusun anggaran, menjalankan alokasi biaya |
| Accounting Approver | Penyetuju tingkat 1 | Menyetujui jurnal dan anggaran tingkat 1 |
| Accounting Manager | Kepala akuntansi | Menyetujui tingkat 2, mengesahkan dan membalik jurnal, mengajukan dan menutup periode, mengurus kejadian Finance, tutup tahun |
| Accounting Auditor | Auditor internal | Membaca semua, termasuk transaksi pajak, aturan persetujuan, dan konfigurasi |
| Accounting Administrator | Admin akuntansi | Bagan akun, jenis jurnal, periode, pengaturan, jenis kejadian, aturan posting, aturan persetujuan, pengaturan alokasi |
| Accounting Director | Direktur keuangan | Menyetujui jurnal dan anggaran tingkat 3, menyetujui penutupan periode |

## 2. Pemisahan tugas yang dijaga matriks ini

| Alur | Langkah dan pemegangnya | Penjaga di backend |
|---|---|---|
| Jurnal | Staff menyusun dan mengajukan → Approver tk 1 → Manager tk 2 → Director tk 3 (sesuai ambang) → Manager mengesahkan | Pembuat tidak dapat menyetujui jurnalnya sendiri; setiap tingkat disetujui orang berbeda |
| Anggaran | Staff menyusun dan mengajukan → Approver tk 1 → Manager tk 2 → Director tk 3 | Tingkat tidak dapat dilompati (U08-06); setiap tingkat disetujui orang berbeda |
| Tutup periode | Manager mengajukan → Director menyetujui → Manager menutup permanen | Pengaju tidak dapat menyetujui pengajuannya sendiri (U11-13) |
| Kejadian Finance | Finance mengirim → Manager mengabaikan (wajib alasan) atau mencoba ulang; Administrator hanya mencoba ulang | Mengabaikan hanya untuk kejadian Gagal |
| Aturan persetujuan | Administrator menyusun; Auditor membaca | Penyetuju dan pengesah tidak memegang hak mengubah ambang persetujuan |

## 3. Hak dasar setiap peran

Setiap jabatan Accounting juga memegang hak dasar berikut supaya layar dapat memuat profil,
badan hukum, dan unit biaya:

`Profile : Read`, `Profile : Update`, `LegalEntity : Read`, `CostCenter : Read`.

## 4. Matriks hak per peran

59 pasangan Resource × Action Accounting. Tanda ✓ berarti dicentang.

| Resource | Action | Viewer | Staff | Approver | Manager | Auditor | Administrator | Director |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| `AccountingConfiguration` | `Read` |  |  |  | ✓ | ✓ | ✓ | ✓ |
| `AccountingConfiguration` | `Update` |  |  |  | ✓ |  | ✓ |  |
| `AccountingEvent` | `Ignore` |  |  |  | ✓ |  |  |  |
| `AccountingEvent` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `AccountingEvent` | `Receive` |  |  |  |  |  |  |  |
| `AccountingEvent` | `Retry` |  |  |  | ✓ |  | ✓ |  |
| `AccountingPeriod` | `Approve` |  |  |  |  |  |  | ✓ |
| `AccountingPeriod` | `ApproveLevel2` |  |  |  |  |  |  |  |
| `AccountingPeriod` | `ApproveLevel3` |  |  |  |  |  |  |  |
| `AccountingPeriod` | `Close` |  |  |  | ✓ |  |  |  |
| `AccountingPeriod` | `Create` |  |  |  |  |  | ✓ |  |
| `AccountingPeriod` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `AccountingPeriod` | `Reopen` |  |  |  | ✓ |  |  |  |
| `AccountingReconciliation` | `Read` |  |  |  | ✓ | ✓ | ✓ | ✓ |
| `Budget` | `Approve` |  |  | ✓ | ✓ |  |  |  |
| `Budget` | `ApproveLevel2` |  |  |  | ✓ |  |  |  |
| `Budget` | `ApproveLevel3` |  |  |  |  |  |  | ✓ |
| `Budget` | `Create` |  | ✓ |  | ✓ |  |  |  |
| `Budget` | `Delete` |  | ✓ |  | ✓ |  |  |  |
| `Budget` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `Budget` | `Update` |  | ✓ |  | ✓ |  |  |  |
| `ChartOfAccount` | `Create` |  |  |  |  |  | ✓ |  |
| `ChartOfAccount` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `ChartOfAccount` | `Update` |  |  |  |  |  | ✓ |  |
| `CostAllocation` | `Generate` |  | ✓ |  | ✓ |  |  |  |
| `CostAllocation` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `CostAllocation` | `Update` |  |  |  | ✓ |  | ✓ |  |
| `EventType` | `Create` |  |  |  | ✓ |  | ✓ |  |
| `EventType` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `EventType` | `Update` |  |  |  | ✓ |  | ✓ |  |
| `GeneralLedger` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `GeneralLedger` | `ReadTaxTransaction` |  |  |  | ✓ | ✓ |  | ✓ |
| `Journal` | `Approve` |  |  | ✓ | ✓ |  |  |  |
| `Journal` | `ApproveLevel2` |  |  |  | ✓ |  |  |  |
| `Journal` | `ApproveLevel3` |  |  |  |  |  |  | ✓ |
| `Journal` | `Create` |  | ✓ |  | ✓ |  |  |  |
| `Journal` | `Delete` |  | ✓ |  | ✓ |  |  |  |
| `Journal` | `Post` |  |  |  | ✓ |  |  |  |
| `Journal` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `Journal` | `Reverse` |  |  |  | ✓ |  |  |  |
| `Journal` | `Submit` |  | ✓ |  | ✓ |  |  |  |
| `Journal` | `Update` |  | ✓ |  | ✓ |  |  |  |
| `JournalApprovalRule` | `Create` |  |  |  |  |  | ✓ |  |
| `JournalApprovalRule` | `Delete` |  |  |  |  |  | ✓ |  |
| `JournalApprovalRule` | `Read` |  |  |  |  | ✓ | ✓ |  |
| `JournalApprovalRule` | `Update` |  |  |  |  |  | ✓ |  |
| `JournalType` | `Create` |  |  |  |  |  | ✓ |  |
| `JournalType` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `JournalType` | `Update` |  |  |  |  |  | ✓ |  |
| `PostingRule` | `Create` |  |  |  | ✓ |  | ✓ |  |
| `PostingRule` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `PostingRule` | `Update` |  |  |  | ✓ |  | ✓ |  |
| `RecurringJournal` | `Activate` |  |  |  | ✓ |  | ✓ |  |
| `RecurringJournal` | `Create` |  | ✓ |  | ✓ |  | ✓ |  |
| `RecurringJournal` | `Generate` |  |  |  | ✓ |  | ✓ |  |
| `RecurringJournal` | `Read` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| `RecurringJournal` | `Update` |  |  |  | ✓ |  | ✓ |  |
| `YearEndClosing` | `Generate` |  |  |  | ✓ |  |  |  |
| `YearEndClosing` | `Read` |  |  |  | ✓ | ✓ |  | ✓ |

## 5. Tiga hak yang sengaja tidak diberikan ke peran manusia

| Hak | Alasan | Siapa yang memegang |
|---|---|---|
| `AccountingEvent : Receive` | Pintu masuk kejadian dari Finance. Pemegangnya dapat membuat jurnal otomatis | Hanya akun layanan Finance, satu-satunya hak akun itu (K-3, G3) |
| `AccountingPeriod : ApproveLevel2` | Tingkat persetujuan penutupan periode PT MDC masih 1 (bawaan) | Bila akuntan menaikkan tingkat penutupan menjadi 2 atau 3, berikan ke Director dan tambahkan satu peran direksi lain, supaya setiap tingkat disetujui orang berbeda |
| `AccountingPeriod : ApproveLevel3` | Sama | Sama |

## 6. Cara menerapkan

1. Buat departemen dan tujuh jabatan di HR, lalu tautkan pegawai atau akun pengguna ke jabatannya.
2. Centang hak lewat layar Pengaturan → Manajemen Role → Akses Role per Departemen × Jabatan.
3. Bila hak diisi lewat API, **ambil dulu policy yang ada, gabungkan, baru kirim**. Endpoint
   `POST role-access` menimpa seluruh policy jabatan itu, sehingga hak modul lain yang tidak ikut
   dikirim akan hilang.
4. Uji cepat: masuk sebagai setiap peran dan buka menu Jurnal, Kotak Masuk Kejadian, Periode, dan
   Rekonsiliasi Pajak. Viewer harus ditolak di Rekonsiliasi Pajak.

## 7. Catatan

- Tombol "+ Tambah Jurnal" tetap tampil untuk Viewer walau Viewer tidak memegang
  `Journal : Create`. Backend menolaknya 403. Lihat laporan UAT temuan T-7a.
- Hak berlaku untuk semua badan hukum. Penyaringan badan hukum per pengguna belum ada (K-7), jadi
  tetap jalankan satu badan hukum aktif untuk Accounting.
