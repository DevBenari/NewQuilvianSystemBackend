# Usulan Kontrak Kejadian Akuntansi untuk Penyesuaian Utang Jasa Medis

| Field | Nilai |
|---|---|
| Dari | Owner Finance, Payroll, Medical Fee, dan Billing/Kasir |
| Untuk | Owner modul Accounting |
| Tanggal | 18 Desember 2026 |
| Sifat | **DRAF USULAN.** Belum disahkan oleh kedua pihak, belum ada source yang ditulis, belum ada aturan posting. Kode dan nama di bawah adalah usulan, bukan keputusan (`ACC-DEC-083(1)`: kode tidak boleh ditambah sepihak). |
| Dasar | Keputusan pemilik Finance 18 Desember 2026 (DR-5): kejadian akuntansi untuk penyesuaian utang jasa medis yang disetujui menjadi **syarat rilis operasional** layar Antrean Penyesuaian Utang Jasa Medis. Berkas desain: `evidence/DESAIN-BE-R1-R2-penyesuaian-utang-jasa-medis-2026-12-18.md`, bagian 13. |
| Source yang dibaca | Backend branch `Yasmina`, kondisi working tree 18 Desember 2026. **Hanya dibaca.** Source Accounting tidak dibaca: apakah aturan posting untuk kode usulan ini ada, tidak diketahui dan dianggap belum ada. |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen lain.

---

## 1. Ringkasan satu paragraf

Saat Finance menyetujui penyesuaian utang jasa medis (akibat koreksi nilai jasa di Medical Fee), saldo utang dan buku mutasi
subledger berubah, tetapi **tidak ada kejadian yang dikirim ke Accounting**. Akibatnya akun `2-1002` di buku besar hanya
digerakkan oleh pengakuan dan pembayaran, sedangkan saldo subledger yang dikirim lewat `SALDO-SUBLEDGER` ikut berubah oleh
penyesuaian. Selisih keduanya sama dengan jumlah bersih penyesuaian yang disetujui. Kami mengusulkan **dua kode kejadian baru**
(pengurangan dan penambahan utang dokter) dengan jurnal cermin dari `PENGAKUAN-HUTANG-DOKTER`, dikirim di transaksi yang sama
dengan persetujuan, plus tujuh pertanyaan yang hanya dapat dijawab Accounting (bagian 6).

---

## 2. Masalah yang ditemukan (fakta dari source)

1. **Persetujuan penyesuaian tidak menulis kejadian.** Saat Finance menyetujui, service mengubah `OutstandingAmount`,
   `AdjustedAmount`, dan status utang, lalu menulis satu mutasi bertipe `PENYESUAIAN` di buku mutasi utang jasa medis. Tidak ada
   baris outbox yang ditulis. Pada seluruh source Finance, hanya dua penulis kejadian yang menyentuh utang jasa medis:
   `PENGAKUAN-HUTANG-DOKTER` (saat penyerahan diterima) dan `PEMBAYARAN-HUTANG-DOKTER` (saat pembayaran ditandai dibayar).
2. **Saldo subledger dan buku besar akan berselisih.** `SALDO-SUBLEDGER` untuk kelompok Utang Jasa Medis dihitung murni dari
   buku mutasi (jumlah `BalanceAfter − BalanceBefore` seluruh mutasi bertanggal bisnis ≤ akhir periode), termasuk mutasi
   `PENYESUAIAN` dua arah. Buku besar `2-1002` tidak mendapat jurnal penyesuaian. Selisih rekonsiliasi = jumlah bersih
   penyesuaian disetujui.
3. **`PENYESUAIAN-HUTANG` yang sudah ada tidak dapat dipakai.** Kode itu diratifikasi (`ACC-DEC-083`) dengan aturan posting
   `2-1001` Utang Supplier / `5-1001` Beban Obat dan Alkes Terpakai, perlakuan Buat Draf. Itu akun utang **supplier**, bukan
   `2-1002` Utang Jasa Medis Dokter dan `5-1003` Beban Jasa Medis Dokter. Kode itu juga **belum punya penulis** di source
   Finance, jadi celah yang sama ada untuk supplier (di luar usulan ini).
4. **Nominal kejadian tidak boleh negatif.** Pintu penulisan outbox Finance menolak `Amount < 0`. Penyesuaian yang dapat
   mengurangi maupun menambah utang karena itu tidak dapat dikirim sebagai satu kode bernilai bertanda; arahnya harus dibawa
   oleh kode (pola yang sama dengan pasangan `PEMBALIKAN-*` bernilai positif).

---

## 3. Usulan kontrak

### 3.1 Dua kode baru

| Kode usulan | Pemicu | Debit | Kredit | Nilai | Perlakuan usulan |
|---|---|---|---|---|---|
| `PENGURANGAN-HUTANG-DOKTER` | Penyesuaian utang jasa medis arah **DEBIT** (mengurangi utang) berstatus APPROVED | `2-1002` Utang Jasa Medis Dokter | `5-1003` Beban Jasa Medis Dokter | Nilai penyesuaian, selalu > 0 | **Buat Draf** (Pertanyaan 1) |
| `PENAMBAHAN-HUTANG-DOKTER` | Penyesuaian utang jasa medis arah **CREDIT** (menambah utang) berstatus APPROVED | `5-1003` Beban Jasa Medis Dokter | `2-1002` Utang Jasa Medis Dokter | Nilai penyesuaian, selalu > 0 | **Buat Draf** (Pertanyaan 1) |

Nama mengikuti akhiran `-HUTANG-DOKTER` yang sudah dipakai kode jasa dokter lain. Jurnalnya cermin dari
`PENGAKUAN-HUTANG-DOKTER` (debit `5-1003`, kredit `2-1002`): penambahan = jurnal yang sama dengan pengakuan, pengurangan =
kebalikannya.

### 3.2 Kapan kejadian ditulis

- **Hanya** saat penyesuaian berubah menjadi APPROVED. Tidak ada kejadian untuk REQUESTED maupun REJECTED (saldo tidak berubah,
  tidak ada yang dijurnal).
- Ditulis **di transaksi database yang sama** dengan perubahan saldo utang dan mutasi subledger (pola transactional outbox,
  `FIN-DES-017`): tidak mungkin ada perubahan saldo tanpa kejadian, atau sebaliknya.
- **Satu kejadian per penyesuaian.** Penyesuaian yang termasuk pengecualian (utang sudah lunas, pengurangan melebihi sisa,
  pembatalan penuh) tidak pernah menjadi APPROVED, sehingga tidak pernah menghasilkan kejadian.

### 3.3 Isi pesan

Dua belas field wajib `ACC-XMOD-0.2` ditambah lima ruas dimensi (null bila tidak relevan). Tanpa `Components`. Tanpa identitas
penerima, nama, atau `DoctorId` (`FR-FIN-073`).

| Field | Nilai |
|---|---|
| `EventTypeCode` | `PENGURANGAN-HUTANG-DOKTER` atau `PENAMBAHAN-HUTANG-DOKTER` |
| `SourceModule` | `Finance` |
| `SourceTransactionId` | Nomor penyesuaian utang (`AdjustmentNumber`, berbentuk `PADJ-yyyyMMdd-…`), unik per penyesuaian |
| `SourceVersion` | `1` |
| `EventOccurredAt` | Waktu persetujuan Finance |
| `AccountingDate` | Tanggal bisnis (WIB) persetujuan. **Sama persis** dengan tanggal bisnis mutasi subledger yang ditulis di transaksi yang sama, supaya `SALDO-SUBLEDGER` dan buku besar jatuh di periode yang sama |
| `Amount` | Nilai penyesuaian (`> 0`) |
| `CurrencyCode` | `IDR` |
| `LegalEntityId` | Badan hukum utama (cara yang sama dengan kejadian Finance lain) |
| `CorrelationId` | Id utang jasa medis (sama dengan mutasi subledger) |
| `CausationId` | Id penyesuaian utang |
| `ReversalOfSourceTransactionId` | `null` |

Contoh (utang Rp 3.000.000, koreksi Medical Fee mengurangi Rp 200.000, disetujui Finance 18 Desember 2026):

```json
{
  "EventNumber": "EVT-…",
  "EventTypeCode": "PENGURANGAN-HUTANG-DOKTER",
  "SourceModule": "Finance",
  "SourceTransactionId": "PADJ-20261218-3f1c…",
  "SourceVersion": "1",
  "EventOccurredAt": "2026-12-18T10:30:00+07:00",
  "AccountingDate": "2026-12-18",
  "Amount": 200000.00,
  "CurrencyCode": "IDR",
  "LegalEntityId": "…",
  "CorrelationId": "<id utang jasa medis>",
  "CausationId": "<id penyesuaian utang>"
}
```

Jurnal: debit `2-1002` Rp 200.000, kredit `5-1003` Rp 200.000. Setelahnya saldo `2-1002` untuk utang itu
Rp 2.800.000 = saldo subledger Rp 2.800.000.

### 3.4 Pencegahan jurnal ganda

Dua lapis yang sudah ada dipakai apa adanya: `EventNumber` unik, dan kombinasi `SourceModule` + `SourceTransactionId` +
`EventTypeCode` + `SourceVersion` unik. Nomor penyesuaian unik, dan satu koreksi Medical Fee menghasilkan paling banyak satu
penyesuaian utang (indeks unik), jadi satu keputusan tidak dapat menghasilkan dua kejadian. `SourceVersion` dinaikkan hanya bila
Finance mengoreksi kejadian yang sama (`FR-FIN-072`); usulan ini tidak memakainya.

### 3.5 Periode yang sudah ditutup

Finance **tidak menggeser tanggal**. `AccountingDate` tetap tanggal persetujuan. Bila periodenya sudah ditutup, Accounting
menerapkan `ACC-DEC-047` (masuk periode terbuka berikutnya, tanggal dokumen asli disimpan), seperti pada kejadian jasa medis
lain. Akibatnya terhadap rekonsiliasi `SALDO-SUBLEDGER` periode tertutup ada di Pertanyaan 4.

---

## 4. Yang tidak termasuk usulan ini

| Hal | Alasan |
|---|---|
| **Pembatalan utang penuh** | Ditunda oleh pemilik (DR-4) sampai kontrak pembalik Accounting ada. Pertanyaan 5 menanyakan bentuknya agar rancangannya tidak menunggu. |
| **Pembalikan koreksi Medical Fee (R-1)** | Hanya berlaku untuk penyesuaian yang **ditolak** Finance, yang tidak pernah mengubah saldo dan tidak pernah dijurnal. Tidak ada kejadian yang perlu dikirim. Pembalikan atas penyesuaian yang sudah disetujui tidak dibuat. |
| **Pajak (PPh 21/23 jasa medis)** | Potongan pajak dikirim saat pembayaran (`POTONGAN-PPH21/23-HUTANG-DOKTER`). **Asumsi Finance, belum diverifikasi ulang untuk usulan ini:** penyesuaian utang tidak menggeser potongan yang sudah terjadi. Akan dikonfirmasi bersama keputusan perpajakan sebelum rilis. |
| **`PENYESUAIAN-HUTANG` (supplier)** | Celah yang sama ada untuk utang supplier tetapi di luar keputusan pemilik kali ini. Lihat Pertanyaan 6. |

---

## 5. Dampak di sisi Finance bila usulan disahkan

- Dua konstanta kode ditambahkan ke `FinAccountingEventTypeCodes`; satu pemanggilan penulisan outbox ditambahkan di service
  keputusan penyesuaian, di dalam transaksi persetujuan, tanpa perubahan skema dan tanpa migration.
- Penulisan baris outbox **tidak menunggu** ratifikasi; **pengiriman oleh worker ditahan** sampai Accounting meratifikasi kode
  dan menyusun aturan posting (pola yang sama dengan `PPN-MASUKAN-PEMBELIAN`: gerbang di worker, bukan di penulisan). Jadi
  jurnal tidak hilang, hanya menunggu.
- Tes: arah DEBIT menulis tepat satu `PENGURANGAN-…`, arah CREDIT tepat satu `PENAMBAHAN-…`, nilai sama dengan penyesuaian,
  `AccountingDate` sama dengan tanggal bisnis mutasi, tidak ada kejadian untuk REQUESTED/REJECTED/pengecualian, tidak ada
  identitas penerima di payload, dan kegagalan penulisan membatalkan seluruh persetujuan.
- **Data lama.** Penyesuaian yang sudah APPROVED sebelum kode ini berjalan tidak punya kejadian. Hasil pemeriksaan fase 0
  menunjukkan tabel terkait kosong di lingkungan yang dicek, tetapi lingkungan lain perlu dihitung dulu. Pemeriksaan baca-saja:

  ```sql
  SELECT a."AdjustmentNumber", a."Direction", a."Amount", a."ApprovedAt"
  FROM public."FinPayableAdjustment" a
  WHERE a."Status" = 'APPROVED'
    AND a."MedicalServicePayableId" IS NOT NULL
    AND a."IsDelete" = false
    AND NOT EXISTS (
      SELECT 1 FROM public."FinAccountingEventOutbox" o
      WHERE o."SourceTransactionId" = a."AdjustmentNumber"
        AND o."EventTypeCode" IN ('PENGURANGAN-HUTANG-DOKTER', 'PENAMBAHAN-HUTANG-DOKTER'))
  ORDER BY a."ApprovedAt";
  ```

  Bila hasilnya tidak kosong di suatu lingkungan, perlu keputusan terpisah (kejadian susulan bertanggal persetujuan asli atau
  penyesuaian manual di Accounting). Finance tidak akan menjalankan perbaikan data sendiri.

---

## 6. Pertanyaan untuk owner Accounting

| # | Pertanyaan | Rekomendasi Finance |
|---|---|---|
| 1 | **Perlakuan posting.** Buat Draf (pemeriksa kedua) atau Langsung Sahkan? | Buat Draf, sama dengan `PENYESUAIAN-HUTANG` dan `PENYESUAIAN-PIUTANG`: koreksi nilai layak mendapat pemeriksa kedua, dan Finance sudah menerapkan pemisahan penyetuju sendiri. |
| 2 | **Bentuk kode.** Dua kode baru (usulan) atau satu kode dengan komponen arah? | Dua kode: nilai tidak boleh negatif, satu kode = satu pasang akun, dan pola `PEMBALIKAN-*` positif sudah diratifikasi. Nama boleh diganti. |
| 3 | **Unit biaya `5-1003`.** Aturan `PENGAKUAN-HUTANG-DOKTER` memakai unit tetap pada sisi beban. Apakah dua kode ini memakai unit yang sama persis, supaya pengurangan beban jatuh di unit yang sama dengan pengakuannya? | Ya. Finance tidak mengirim unit pada kejadian apa pun. |
| 4 | **Periode tertutup dan rekonsiliasi.** Mutasi subledger bertanggal bisnis persetujuan, sedangkan jurnal bisa masuk periode terbuka berikutnya (`ACC-DEC-047`). Untuk `SALDO-SUBLEDGER` periode yang sudah tertutup, selisih ini diperlakukan bagaimana? | Mohon penjelasan; Finance tidak mengubah tanggal dan tidak membuka periode. |
| 5 | **Pembatalan utang penuh (nanti).** Utang belum pernah dibayar dibatalkan seluruhnya: pakai `PENGURANGAN-HUTANG-DOKTER` dengan nilai penuh dan `ReversalOfSourceTransactionId` = nomor utang, atau kode `PEMBALIKAN-PENGAKUAN-HUTANG-DOKTER` tersendiri? | Kode tersendiri, agar pembatalan penuh dan koreksi nilai dapat dibedakan di laporan. Cukup jawab prinsipnya sekarang. |
| 6 | **Utang supplier.** `PENYESUAIAN-HUTANG` punya aturan posting tetapi belum ada penulisnya di Finance. Apakah Accounting ingin penulisnya dikerjakan berpasangan? | Ya, sebagai usulan terpisah dengan keputusan terpisah. |
| 7 | **Gerbang pengiriman.** Setuju bila baris outbox ditulis sejak rilis dan worker menahan pengirimannya sampai kedua kode diratifikasi dan aturan posting aktif? | Ya, pola yang sama dengan kode yang menunggu ratifikasi. |

---

## 7. Gerbang rilis yang bergantung pada surat ini

Layar Antrean Penyesuaian Utang Jasa Medis baru dinyatakan siap operasional bila: (a) kedua kode diratifikasi dan aturan
posting aktif, (b) penulisan kejadian selesai dibangun dan diuji di Finance, (c) pemeriksaan data lama (bagian 5) bersih atau
sudah diputuskan, dan (d) izin baru sudah diberikan. Sebelum itu layar boleh dipakai untuk meninjau, tetapi pemakaian
operasional menimbulkan selisih rekonsiliasi `2-1002` seperti pada bagian 2.

## 8. Batas berkas ini

Tidak ada source, migration, atau database yang diubah. Build dan tes backend belum dijalankan. Isi aturan posting, akun, dan
unit di sisi Accounting tidak dibaca dan hanya diambil dari katalog draf (`accounting/finishing/03-draf-katalog-kejadian-aturan-posting.csv`)
dan bagan akun draf (`02-draf-bagan-akun-rs.md`); bila akun di sana sudah berubah, tabel bagian 3.1 harus diperbarui.
