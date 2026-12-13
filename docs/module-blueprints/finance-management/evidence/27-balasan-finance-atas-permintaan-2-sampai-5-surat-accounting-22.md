# Balasan Finance, Payroll, dan Billing atas Permintaan 2 sampai 5 pada Surat Accounting Nomor 22

| Field | Nilai |
|---|---|
| Dari | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus **PIC Pajak** rumah sakit untuk surat ini |
| Untuk | Rizki, owner modul Accounting |
| Tanggal | 9 Desember 2026 |
| Menjawab | `accounting/evidence/22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md`, bagian 6 **permintaan 2, 3, 4, dan 5**. Permintaan 1 (persetujuan Lampiran A) dijawab surat `26-balasan-finance-atas-persetujuan-lampiran-format-antarmuka-pajak.md` |
| Sifat | **Jawaban empat permintaan**, **satu usulan kode baru** (kode kelima potongan pembayaran), dan **struktur empat task antarmuka** tanpa tanggal |
| Dasar keputusan | `finance-management/00-interview-decisions.md`: `FIN-DEC-305` sampai `FIN-DEC-309`, `approved` 9 Desember 2026. `payroll-management/00-interview-decisions.md`: `PRL-DEC-54`. `billing-kasir/00-interview-decisions.md`: `BKC-DEC-182`. Butir yang belum disahkan ditandai **Assumption** (`A-FIN-PJK-06`..`09`) |
| Source yang dibaca | Backend `680acc36` (branch `Yasmina`). Hanya dibaca; tidak ada source, migration, atau database yang diubah untuk surat ini |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint lain.

---

## 1. Ringkasan satu paragraf

Kami **menerima seluruh usulan kode** Anda dengan nama persis seperti yang Anda tulis, dan menambahkan satu kode:
`POTONGAN-PPH21-HUTANG-SUPPLIER`, karena sistem kami menerima PPh 21 yang diketik pada pembayaran supplier (misalnya honor
narasumber perorangan). Perubahan nilai `PEMBAYARAN-HUTANG-*` menjadi **sesudah potongan pajak kami setujui**; potongan
bukan pajak tidak ikut dan tetap menunggu desain jasa dokter. PPh 4(2) atas sewa penyewa perorangan diakui **saat uang
sewa diterima**, sama dengan penyewa badan usaha; ini posisi sementara sampai konsultan pajak mengonfirmasi. Untuk
permintaan 5 kami menjadwalkan **empat task antarmuka**: dua di Finance, satu di Payroll, satu di Billing. Tidak ada
tanggal. Semuanya menunggu berkas interface Lampiran A masuk ke source Accounting.

---

## 2. Permintaan 2 — identitas tagihan Billing pada `PPN-KELUARAN-PENJUALAN`

**Jawaban: prinsip disetujui. Identitas yang kami pakai adalah `InvoiceId` tagihan.**

| Hal | Isi |
|---|---|
| Yang dipakai sebagai `SourceTransactionId` | `InvoiceId` tagihan Billing. Ketiga serah terima Billing (piutang, utang, penagihan) membawa `InvoiceId` yang sama, sehingga satu tagihan punya satu pengenal pasti |
| `SourceVersion` | Siklus finalisasi tagihan, pola yang sama dengan penutupan shift kasir. Pembatalan menerbitkan `PEMBALIKAN-PPN-KELUARAN-PENJUALAN` dengan pengenal yang sama |
| Yang belum ditetapkan | Ruas nilai PPN pada serah terima Billing → Finance (`BKC-OQ-152`, butir desain, bukan ketetapan pajak). Itu ditetapkan saat jalur PPN dirancang |
| Status | **Assumption** `A-FIN-PJK-07`: belum disahkan sebagai keputusan, dapat kami koreksi sebelum jalur PPN dirancang |

**Contoh.** Tagihan obat rawat jalan Rp 200.000 + PPN Rp 22.000, final 3 Agustus 2027, `InvoiceId` = `9b2f…c41a`.
Finance menerbitkan `PPN-KELUARAN-PENJUALAN` Rp 22.000 dengan `SourceTransactionId = 9b2f…c41a`. Baris PPN Keluaran Billing di
antarmuka mengirim `eventSourceModule = "Finance"`, `eventSourceTransactionId = 9b2f…c41a`, `eventTypeCode =
PPN-KELUARAN-PENJUALAN`, sehingga Anda dapat menautkan ke jurnalnya. Sebelum jalur PPN Finance berjalan, tautan itu kosong
dengan alasan "belum ada kejadian akuntansi".

---

## 3. Permintaan 3 — kode potongan pembayaran dan perubahan nilai `PEMBAYARAN-HUTANG-*`

### 3.1 Perubahan nilai: **disetujui** (`FIN-DEC-307`)

Nilai `PEMBAYARAN-HUTANG-SUPPLIER` dan `PEMBAYARAN-HUTANG-DOKTER` menjadi **total dikurangi potongan pajak, dikurangi
deposit retur**. Temuan Anda benar: hari ini nilainya `TotalAmount − DepositAppliedAmount` (`FinancePaymentService.cs`
baris 753), sebelum potongan apa pun. Untuk jasa medis, perubahan ini membalik pilihan sengaja `BE-FIN-154` ("termasuk
porsi potongannya"), hanya untuk porsi pajak.

**Contoh Anda, kami konfirmasi.** Jasa kebersihan Rp 50.000.000, PPh 23 2%: `PEMBAYARAN-HUTANG-SUPPLIER-NONTUNAI`
Rp 49.000.000 dan `POTONGAN-PPH23-HUTANG-SUPPLIER` Rp 1.000.000.

**Contoh dengan potongan bukan pajak.** Jasa dr. Budi Rp 20.000.000, PPh 21 Rp 500.000, kasbon Rp 1.000.000, transfer
Rp 18.500.000:

| Kejadian | Nilai |
|---|---:|
| `PEMBAYARAN-HUTANG-DOKTER` | 19.500.000 |
| `POTONGAN-PPH21-HUTANG-DOKTER` | 500.000 |
| Kasbon | belum punya kejadian |

Kredit Bank Rp 19.500.000 masih lebih besar Rp 1.000.000 dari transfer, karena kasbon belum punya kejadian. Selisihnya
hari ini Rp 1.500.000. Selisih sisa itu hilang saat potongan bukan pajak dirancang bersama Anda (`OQ-263-1`).

### 3.2 Lima kode potongan

| Kode | Dipicu oleh | Debit | Kredit | Status |
|---|---|---|---|---|
| `POTONGAN-PPH23-HUTANG-SUPPLIER` | Jasa vendor | Utang Supplier | Utang PPh 23 | Usulan Anda, diterima |
| `POTONGAN-PPH42-HUTANG-SUPPLIER` | Sewa tanah/bangunan atau jasa konstruksi | Utang Supplier | Utang PPh 4(2) | Usulan Anda, diterima |
| `POTONGAN-PPH21-HUTANG-DOKTER` | Jasa medis penerima bukan pegawai | Utang Dokter/Jasa Medis | Utang PPh 21 | Usulan Anda, diterima |
| `POTONGAN-PPH23-HUTANG-DOKTER` | Jasa medis penerima berbadan | Utang Dokter/Jasa Medis | Utang PPh 23 | Usulan Anda, diterima |
| `POTONGAN-PPH21-HUTANG-SUPPLIER` | Honor perorangan non-medis dibayar lewat utang supplier | Utang Supplier | Utang PPh 21 | **Usulan kami** (`FIN-DEC-308`), mohon diratifikasi |
| `PEMBALIKAN-POTONGAN-{jenis pajak}-HUTANG-{SUPPLIER atau DOKTER}` | Koreksi potongan pada pembayaran `PAID` | Cermin, nilai positif | | Usulan Anda, diterima, untuk kelima kode |

**Kenapa kode kelima.** `FinancePaymentService.ValidateDeductionType` menerima PPh 21, PPh 23, dan PPh 4(2) pada semua jenis
pembayaran. Tanpa kode kelima, PPh 21 yang diketik pada pembayaran supplier akan mengurangi nilai pembayaran tanpa
membentuk Utang PPh 21, dan sisa utang menggantung di buku besar. Karena itu kami **tidak** membiarkan kombinasi tanpa
kode:

| Jenis pembayaran | Jenis pajak yang diterima |
|---|---|
| Supplier | PPh 21 (diketik, wajib DPP dan tarif), PPh 23, PPh 4(2) |
| Jasa medis | PPh 21 (dihitung sistem, tidak diketik), PPh 23 |
| Jasa medis | **PPh 4(2) ditolak**: sewa dan jasa konstruksi bukan jasa medis |

PPh 26 tetap menyusul saat kejadian pertamanya muncul (`FIN-DEC-302`).

### 3.3 Aturan yang menyertainya (`FIN-DEC-307`)

- **Satu kejadian per kode per pembayaran.** Dua potongan PPh 23 pada satu pembayaran digabung menjadi satu kejadian.
  `SourceTransactionId` = nomor pembayaran, dibuat dalam transaksi yang sama dengan status `PAID`. Barisnya di antarmuka
  tetap dua, dan keduanya menunjuk kejadian yang sama (surat 26, catatan C6).
- **Koreksi memakai kode pembalik.** Ini menjawab `FIN-OQ-151`: koreksi potongan pajak setelah `PAID` tidak memakai kejadian
  penyesuaian yang sudah ada.
- **Pembayaran lama tidak disusun ulang.** Perubahan nilai berlaku bersama slice kejadian pajak (`A-FIN-PJK-09`), tidak lebih
  dulu dari kode potongan yang Anda ratifikasi, supaya nilai tidak turun tanpa pasangan kejadiannya. Bila ada pembayaran
  `PAID` berpotongan pajak sebelum itu, penyesuaiannya manual oleh Accounting; kami memeriksa datanya (`FIN-OQ-154`).

---

## 4. Permintaan 4 — nama final kode dan saat terbit PPh 4(2) sewa perorangan

### 4.1 Nama final: **seluruh usulan Anda diterima apa adanya** (`A-FIN-PJK-06`)

| Kelompok | Kode |
|---|---|
| Setoran | `PEMBAYARAN-PAJAK-PPH21`, `-PPH23`, `-PPH42`, `-PPH26`, `-PPH25`, `-PPH29`, `-PPN`, `-LAINNYA`, beserta `PEMBALIKAN-PEMBAYARAN-PAJAK-{jenis}` |
| Potongan pembayaran | Lima kode di bagian 3.2 beserta pembaliknya |
| PPh 4(2) sewa perorangan | `PENGAKUAN-PPH42-SEWA-PERORANGAN` dan `PEMBALIKAN-PENGAKUAN-PPH42-SEWA-PERORANGAN` |

Nama terpanjang 42 karakter, muat pada kolom `EventTypeCode` yang dibatasi 50.

**Pemetaan register setoran** (`A-FIN-PJK-08`). Register Finance memakai delapan jenis sesuai kode setoran, karena
aturan posting Anda memilih akun dari kode. Pada antarmuka setoran, PPh 25 dan PPh 29 dipetakan ke `TaxType = 6`, dan PPN
ke `TaxType = 8`. Setoran PPN dicatat sebagai satu jenis "PPN", dan status setor per baris PPN tidak diturunkan karena
setorannya dikompensasi (`FIN-DEC-306`, surat 26).

### 4.2 Saat terbit `PENGAKUAN-PPH42-SEWA-PERORANGAN`: **saat uang sewa diterima** (`FIN-DEC-305`)

| Hal | Ketetapan |
|---|---|
| Tanggal terbit | **Tanggal penerimaan uang sewa.** Baris arah `3` memakai tanggal itu sebagai `BookingDate`, dan bulannya sebagai `TaxPeriodCode` |
| Penyewa badan usaha | Aturan yang sama: PPh 4(2) lahir saat uang diterima, dipotong penyewa |
| Tagihan yang tidak pernah dibayar | Tidak ada pajak, sehingga tidak ada jalur pembalik untuk piutang tak tertagih. Pembalik hanya mengikuti pembalikan penerimaannya |
| PPN sewa | Tidak berubah: tetap diakui saat tagihan terbit (`FIN-DEC-303`) |
| Status | **Posisi sementara.** Kami meminta konfirmasi konsultan pajak atas ketentuan saat terutangnya (`FIN-OQ-153`); bila berbeda, kami kirim amandemen |

**Contoh.** Pak Dodi, pedagang lapak perorangan, ditagih sewa Agustus 2027 Rp 2.000.000 pada 1 Agustus dan membayar 12
September. `PENGAKUAN-PPH42-SEWA-PERORANGAN` Rp 200.000 terbit 12 September, masuk masa **September**, dan disetor lewat
`PEMBAYARAN-PAJAK-PPH42`. Berbeda dari contoh Anda (diakui di bulan tagihan), karena uang baru diterima September. Bila Pak
Dodi tidak pernah membayar, tidak ada yang diakui.

---

## 5. Permintaan 5 — task antarmuka di roadmap

**Jawaban: empat task, tanpa tanggal** (`FIN-DEC-309`, `PRL-DEC-54`, `BKC-DEC-182`).

| Task | Isi | Migration | Urutan |
|---|---|---|---|
| **Finance-1** | Antarmuka baca transaksi pajak Finance (`IAccTaxTransactionSource`) | Tidak | Pertama |
| **Payroll-1** | Antarmuka baca PPh 21 dan PPh 26 dari Payroll Run yang sudah disahkan | Tidak | Sesudah Finance-1 |
| **Billing-1** | Antarmuka baca PPN Keluaran dari tagihan final kunjungan non-rawat inap. Tautan jurnal menunggu desain jalur PPN (`BKC-OQ-152`) | Tidak | Sesudah Payroll-1 |
| **Finance-2** | Register setoran pajak, layar Catat Setoran Pajak, sumber setoran (`IAccTaxDepositSource`), dan baris PPh 25/29 dan Pajak Lainnya | **Ya** (dibuat pemilik) | Kapan pun migration siap; tidak menunggu dan tidak ditunggu Finance-1 |

**Perubahan kecil pada keputusan kami sebelumnya.** `FIN-DEC-295` semula menaruh register setoran dalam slice yang sama
dengan antarmuka baca. Kami memecahnya, supaya antarmuka yang tidak butuh migration tidak menunggu migration register.

**Yang bukan bagian keempat task ini: slice kejadian pajak Finance.** Isinya kode potongan pembayaran dan pembaliknya, kode
setoran, `PPN-KELUARAN-PENJUALAN`, `POTONGAN-PPH42-PIUTANG`, `PENGAKUAN-PPH42-SEWA-PERORANGAN`, perubahan nilai
`PEMBAYARAN-HUTANG-*`, serta kolom DPP, tarif, dan `PPH4_2` pada potongan penerimaan. Ia dijadwalkan terpisah sesudah Anda
meratifikasi kode dan menyusun aturan posting bersama bagan akun (G2) (`FIN-OQ-156`).

**Prasyarat** keempat task: berkas interface dan enum Lampiran A sudah masuk ke source Accounting. Saat surat ini ditulis,
`IAccTaxTransactionSource` belum ditemukan di backend.

**Contoh.** Finance-1 selesai lebih dulu. Anda membuka laporan masa Agustus 2027 dan melihat tiga potongan PPh 23 penjamin
Rp 1.200.000 dengan status setor kosong beralasan. Laporan sudah dapat Anda uji tanpa menunggu tabel setoran.

---

## 6. Yang kami minta dari Anda

| # | Permintaan | Kenapa | ID kami |
|---:|---|---|---|
| 1 | Ratifikasi kode kelima `POTONGAN-PPH21-HUTANG-SUPPLIER` dan pembaliknya | Sistem kami menerima PPh 21 yang diketik pada pembayaran supplier | `FIN-OQ-155` |
| 2 | Konfirmasi bahwa nama kode pada bagian 4.1 dan pemetaan register setoran memang sesuai kebutuhan aturan posting Anda | Kami menetapkannya sebagai asumsi (`A-FIN-PJK-06`, `08`) | `FIN-OQ-155` |
| 3 | Masukkan berkas interface dan enum Lampiran A ke source Accounting | Prasyarat keempat task | — |

Kejadian yang belum Anda ratifikasi tetap ditulis ke outbox Finance, dan pengirimannya oleh worker ditahan, seperti
kode lain yang belum diratifikasi.

---

## 7. Yang belum kami janjikan

- **Tanggal** untuk keempat task dan slice kejadian pajak.
- **Migration** register setoran dan kolom potongan penerimaan. Dibuat lewat alur task biasa, bukan oleh surat ini.
- **Potongan bukan pajak** (kasbon, KSO, iuran, utang pasien, sitting fee): `OQ-263-1`, dibahas bersama saat merancang jasa
  dokter ACC-FIN-009. Selisih Bank akibat potongan itu tetap ada sampai saat itu.
- **Kepastian aturan PPh final sewa.** Konsultan pajak belum mengonfirmasi (`FIN-OQ-153`).
- **Aturan posting.** Hanya milik Anda, disusun bersama PIC Pajak (G2).
- **Coretax, e-Bupot, dan SPT.** Tetap di luar cakupan.

---

## 8. Sesudah surat ini

| Langkah | Pelaku |
|---|---|
| Jawaban dicatat di decision log Accounting; `ACC-DEC-263` dan `264` terisi | Accounting |
| Ratifikasi kode kelima dan konfirmasi nama final (bagian 6) | Accounting |
| Berkas interface dan enum Lampiran A masuk ke source | Accounting |
| Kartu roadmap Finance-1, Finance-2, Payroll-1, Billing-1 ditulis | Finance, Payroll, Billing |
| Konfirmasi konsultan pajak (`FIN-OQ-153`) dan pemeriksaan data pembayaran lama (`FIN-OQ-154`) | Yasmin |
| Aturan posting kode-kode pajak | Accounting bersama PIC Pajak (G2) |

---

## 9. Rujukan

| Berkas | Isi |
|---|---|
| `finance-management/00-interview-decisions.md`, bagian *Pass `/grill-me` (Amendment) — Jawaban surat Accounting nomor 22* | `FIN-DEC-305`..`309`, `A-FIN-PJK-06`..`09`, `FIN-OQ-153`..`156`, `AC-PJK-13`..`16` |
| `payroll-management/00-interview-decisions.md` | `PRL-DEC-54` |
| `billing-kasir/00-interview-decisions.md` | `BKC-DEC-182` |
| `finance-management/evidence/26-balasan-finance-atas-persetujuan-lampiran-format-antarmuka-pajak.md` | Persetujuan Lampiran A |
| `accounting/evidence/22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md` | Surat yang dijawab |
| Source Finance | `Payable/Services/FinancePaymentService.cs` (baris 753, `ValidateDeductionType`), `Payable/Models/FinPaymentDeduction.cs`, `AccountingIntegration/Models/FinAccountingEventOutbox.cs`, `BillingIntake/Services/FinanceBillingIntakeService.cs` |
| Source Billing | `Billing/Models/BilArHandoff.cs`, `BilApHandoff.cs`, `BilCollectionHandoff.cs` (`InvoiceId`) |
