# Draf Bagan Akun dan Aturan Posting Rumah Sakit

| Field | Nilai |
|---|---|
| Status | **DRAF — belum disetujui.** Disusun agen AI atas permintaan Rizki, 15 Desember 2026 |
| Pembaca | Akuntan rumah sakit dan Rizki |
| Menutup | `ACC-TD-022`, gerbang cutover G2 (`ACC-DEC-089`), syarat K-2 laporan kesiapan 14 Desember 2026 |
| Daftar akun | [`02-draf-bagan-akun-rs.csv`](02-draf-bagan-akun-rs.csv) — 144 akun (30 akun grup, 114 akun posting), satu-satunya sumber; dokumen ini menjelaskannya |
| Dipakai di | UAT Accounting pada buku bersih PT Metropolitan Diagnostic Centre (DB dev). **Tidak** dipakai di produksi sebelum disetujui |

## 1. Yang perlu diketahui sebelum membaca

Draf ini **bukan** bagan akun rumah sakit yang sebenarnya. Isinya pola umum rumah sakit swasta
berbadan hukum PT di Indonesia, mengikuti standar akuntansi keuangan yang berlaku umum. Akun, nama,
dan pemisahan pendapatannya tidak berasal dari data rumah sakit.

Yang wajib dilakukan akuntan sebelum draf ini dipakai untuk pembukuan sungguhan:

1. Mencocokkan daftar akun dengan pembukuan yang sekarang berjalan (Excel atau sistem lama).
2. Menjawab pertanyaan di bagian 6.
3. Menyiapkan saldo awal per akun pada tanggal mulai. Saldo awal **tidak** ada di draf ini.
4. Menyetujui secara tertulis, lalu Rizki mencatat persetujuannya.

## 2. Bentuk kode yang dipaksa sistem

Sistem menolak kode di luar bentuk ini, sehingga draf ini mengikutinya.

| Tingkat | Bentuk | Contoh | Aturan |
|---|---|---|---|
| 1 | `N-0000` | `1-0000` ASET | Satu per jenis akun: 1 Aset, 2 Liabilitas, 3 Ekuitas, 4 Pendapatan, 5 Beban |
| 2 | `N-X000` | `1-1000` Kas dan Setara Kas | Paling banyak sembilan grup per jenis |
| 3 | `N-XNNN` | `1-1001` Kas Besar | Akun posting; paling banyak 999 per grup |
| 4 | `N-XNNN.NN` | `1-1101.01` | Rincian bila satu akun perlu dipecah, misalnya per rekening |

Akun tingkat 1 dan 2 tidak menerima jurnal (kolom `Posting` = Tidak). Jurnal hanya dicatat pada
akun tingkat 3 atau 4.

## 3. Isi kolom CSV

| Kolom | Arti | Dipakai sistem untuk |
|---|---|---|
| `Jenis` | 1–5 seperti tabel bagian 2 | Laba Rugi, Neraca, tutup tahun |
| `SaldoNormal` | Debit atau Kredit | Tanda saldo di laporan. Akun lawan (akumulasi penyusutan, cadangan piutang, pengurang pendapatan, dividen) bersaldo normal kebalikan jenisnya |
| `Klasifikasi` | Lancar atau Tidak Lancar | Pengelompokan Neraca dan rasio keuangan. Hanya Aset dan Liabilitas |
| `KategoriAsetLancar` | 1 Kas dan setara kas, 3 Piutang, 4 Persediaan, 5 Aset lancar lainnya | Rasio kas dan rasio cepat |
| `JenisPajak` | 1 PPh 21, 3 PPh 23, 4 PPh 4(2), 5 PPh 26, 6 PPh 25/29, 7 PPN Masukan, 8 PPN Keluaran, 9 Lainnya | Rekap Akun Pajak dan rekonsiliasi pajak. Sistem hanya menerima jenis pajak pada akun posting Aset dan Liabilitas |
| `Kontrol` | Akun kontrol subledger | Akun ini **hanya** dapat diisi lewat kejadian dari Finance, bukan jurnal manual. Saldonya dicocokkan dengan saldo subledger setiap tutup bulan |

## 4. Ringkasan isi

| Jenis | Grup | Akun posting | Catatan |
|---|---|---:|---|
| Aset | Kas dan setara kas, Piutang, Persediaan, Aset lancar lainnya, Aset tetap, Akumulasi penyusutan, Aset tidak lancar lainnya | 38 | Kas Kasir, Kas Kecil, dan Piutang Pasien dan Penjamin adalah akun kontrol |
| Liabilitas | Utang usaha, Utang pajak, Liabilitas lancar lainnya, Liabilitas jangka panjang | 17 | Utang Supplier dan Utang Jasa Medis adalah akun kontrol |
| Ekuitas | Modal, Saldo laba | 4 | `3-2001` Saldo Laba Ditahan diisi di Pengaturan Akuntansi |
| Pendapatan | Rawat jalan, Rawat inap, Gawat darurat, Penunjang medis, Lain-lain, Pengurang pendapatan | 22 | Rawat jalan dipisah per cara bayar; rawat inap per komponen |
| Beban | Pokok pelayanan, Pegawai, Umum dan administrasi, Penyusutan, Lain-lain, Akun alokasi | 33 | `5-9001` dan `5-9002` khusus jurnal alokasi biaya |

## 5. Pengaturan yang ikut ditetapkan

| Pengaturan | Akun | Kenapa |
|---|---|---|
| Akun laba ditahan (Pengaturan Akuntansi) | `3-2001` Saldo Laba Ditahan | Tujuan jurnal tutup tahun |
| Akun alokasi keluar dan masuk (Alokasi Biaya → Akun Alokasi) | `5-9001`, `5-9002` | Wajib akun Beban yang belum pernah dipakai jurnal, aturan posting, template berulang, atau baris anggaran |
| Akun kontrol | `1-1002`, `1-1003`, `1-2001`, `2-1001`, `2-1002` | Satu akun untuk setiap kelompok saldo yang dikirim Finance (`SALDO-SUBLEDGER`), lihat 5a |

**Urutan go-live untuk akun kontrol.** Jurnal manual, termasuk jurnal Saldo Awal, ditolak bila
menyentuh akun kontrol. Karena itu:

1. Buat seluruh akun dengan tanda kontrol **mati**.
2. Catat dan sahkan jurnal Saldo Awal.
3. Nyalakan tanda kontrol pada kelima akun di atas.
4. Sesudah itu baru Finance mulai mengirim kejadian.

Urutan ini diuji di UAT pada PT Metropolitan Diagnostic Centre.

### 5a. Akun kontrol harus sama dengan pemetaan saldo Finance

Revisi 15 Desember 2026 sesudah UAT membaca kode Finance. Draf pertama memasang tanda kontrol pada
tujuh akun. Tiga di antaranya (`1-2002`, `1-2003`, `2-3001`) tidak akan pernah cocok dengan saldo
yang dikirim Finance, dan satu akun yang saldonya dikirim Finance (`1-1003`) justru tidak bertanda.

Finance mengirim saldo subledger untuk lima kelompok (`FinSubledgerBalanceGroups`): `KAS-KASIR`,
`KAS-KECIL`, `PIUTANG`, `UTANG-SUPPLIER`, dan `UTANG-JASA-MEDIS`. Setiap kelompok dipetakan ke
satu kode akun pada tabel pemetaan Finance (`FinSubledgerControlAccountMap`). Accounting
mewajibkan saldo untuk **setiap** akun bertanda kontrol (`ACC-DEC-108`). Akun kontrol tanpa
pasangan kelompok menahan tutup bulan selamanya dengan alasan "belum menerima saldo".

| Kelompok Finance | Akun | Catatan |
|---|---|---|
| `KAS-KASIR` | `1-1002` Kas Kasir | — |
| `KAS-KECIL` | `1-1003` Kas Kecil | Draf pertama tidak menandainya |
| `PIUTANG` tanpa segmen | `1-2001` Piutang Pasien dan Penjamin | Satu akun untuk seluruh piutang, lihat di bawah |
| `UTANG-SUPPLIER` | `2-1001` Utang Supplier | — |
| `UTANG-JASA-MEDIS` tanpa segmen | `2-1002` Utang Jasa Medis Dokter | — |

**Piutang tidak dapat dipisah per penjamin.** Finance sanggup memecah saldo piutang per jenis
debitur (penjamin/asuransi, pasien pribadi, manfaat karyawan). Akan tetapi aturan posting memilih
akun menurut kode kejadian saja, dan `PENGAKUAN-PIUTANG` serta `PENERIMAAN-PIUTANG-*` tidak dipisah
per penjamin. Bila saldo Finance dipecah ke `1-2001`, `1-2002`, dan `1-2003`, sedangkan seluruh
jurnal piutang masuk `1-2001`, rekonsiliasi tidak akan pernah cocok. Karena itu pemetaan Finance
untuk `PIUTANG` wajib **tanpa segmen** ke `1-2001`. `1-2002` dan `1-2003` dibiarkan tanpa tanda
kontrol dan tidak dipakai, kecuali Finance kelak mengirim kode kejadian per jenis penjamin
(keputusan bersama di G2). Rincian per penjamin tetap tersedia di subledger Finance.

**Uang Muka Pasien bukan akun kontrol.** Finance tidak mempunyai kelompok saldo untuk deposit,
sehingga `2-3001` tidak bertanda kontrol. Akibatnya jurnal manual ke `2-3001` tidak diblokir
sistem; pengawasannya lewat hak akses jurnal dan jejak audit. Bila Finance kelak menambah kelompok
saldo deposit, tanda kontrol dipasang sesudah saldo awalnya cocok.

**Syarat go-live.** Daftar akun bertanda kontrol di Accounting dan daftar kode akun aktif di
pemetaan Finance harus sama persis sebelum saldo subledger pertama dikirim (`ACC-DEC-107`).

## 6. Pertanyaan untuk akuntan

| # | Pertanyaan | Dampak pada draf |
|---:|---|---|
| 1 | Apakah rumah sakit PKP, dan apakah PPN Masukan dapat dikreditkan? | Bila tidak, `1-4101` dinonaktifkan dan PPN pembelian masuk `5-5005` |
| 2 | Berapa rekening bank, dan apakah setiap rekening perlu akunnya sendiri? | Tambah akun tingkat 4 di bawah `1-1101`/`1-1102` |
| 3 | Apakah penerimaan non-tunai (EDC, QRIS, transfer) dicatat langsung ke bank atau lewat akun kliring? | Draf memakai `1-1004` Kliring; bila langsung, akun itu dihapus |
| 4 | Apakah pendapatan rawat inap, IGD, dan penunjang juga dipisah per cara bayar seperti rawat jalan? | Tambah akun per penjamin di grup itu |
| 5 | Apakah jasa medis dokter dicatat bruto (pendapatan penuh lalu beban jasa medis) atau neto? | Draf memakai bruto: `5-1003` dan `2-1002` |
| 6 | Metode cadangan kerugian piutang | `1-2009` dan `5-5003` |
| 7 | Apakah persediaan dicatat perpetual (dari modul Farmasi/Logistik) atau periodik? | Menentukan kapan `5-1001` diisi |
| 8 | Pemisahan aset tetap dan umur manfaatnya | Grup `1-5000` dan `1-6000` |
| 9 | Pajak sewa lahan parkir: PPN, pajak daerah, atau keduanya (`ACC-DEC-139`) | `2-2006`, `2-2007` |
| 10 | Apakah ada unit usaha selain rumah sakit (apotek luar, klinik) yang perlu dipisah | Grup pendapatan tambahan, atau badan hukum sendiri |

## 7. Draf aturan posting per kode kejadian Finance

Kode dari `ACC-XMOD-0.9` bagian 3a. Aturan posting dipilih menurut kode kejadian saja; setiap baris
menunjuk satu akun tetap. Perlakuan **Langsung Sahkan** dipakai untuk transaksi rutin, **Buat Draf**
untuk koreksi yang perlu diperiksa manusia.

| Kode kejadian | Debit | Kredit | Perlakuan |
|---|---|---|---|
| `PENGAKUAN-PIUTANG` | `1-2001` Piutang Pasien dan Penjamin | `4-1001` Pendapatan Rawat Jalan Pasien Umum | Langsung Sahkan |
| `PENERIMAAN-KASIR-TUNAI` | `1-1002` Kas Kasir | `1-2001` | Langsung Sahkan |
| `PENERIMAAN-KASIR-NONTUNAI` | `1-1004` Kliring Pembayaran Non-Tunai | `1-2001` | Langsung Sahkan |
| `PEMBALIKAN-PENERIMAAN-KASIR-TUNAI` | `1-2001` | `1-1002` | Langsung Sahkan |
| `PEMBALIKAN-PENERIMAAN-KASIR-NONTUNAI` | `1-2001` | `1-1004` | Langsung Sahkan |
| `PENERIMAAN-PIUTANG-TUNAI` | `1-1002` | `1-2001` | Langsung Sahkan |
| `PENERIMAAN-PIUTANG-NONTUNAI` | `1-1102` Bank Penerimaan Penjamin | `1-2001` | Langsung Sahkan |
| `PENYESUAIAN-PIUTANG` | `4-9001` Diskon dan Potongan Pasien | `1-2001` | Buat Draf |
| `PEMUTIHAN-PIUTANG` | `1-2009` Cadangan Kerugian Penurunan Nilai Piutang | `1-2001` | Buat Draf |
| `SETORAN-BANK` | `1-1101` Bank Operasional | `1-1002` Kas Kasir | Langsung Sahkan |
| `PETTY-CASH-TOP-UP` | `1-1003` Kas Kecil | `1-1001` Kas Besar | Langsung Sahkan |
| `PETTY-CASH-DISBURSEMENT` | `5-3004` Beban Alat Tulis dan Cetakan | `1-1003` | Buat Draf |
| `PETTY-CASH-RETURN` | `1-1001` | `1-1003` | Langsung Sahkan |
| `PETTY-CASH-REVERSAL` | `1-1003` | `5-3004` | Buat Draf |
| `PETTY-CASH-ADJUSTMENT` | `5-5004` Beban Selisih Kas Kurang | `1-1003` | Buat Draf |
| `PENERIMAAN-UANG-MUKA` | `1-1002` | `2-3001` Uang Muka Pasien | Langsung Sahkan |
| `PEMAKAIAN-UANG-MUKA-DEPOSIT` | `2-3001` | `1-2001` | Langsung Sahkan |
| `PENGEMBALIAN-UANG-MUKA` | `2-3001` | `1-1002` | Langsung Sahkan |
| `PEMBALIKAN-PENERIMAAN-UANG-MUKA` | `2-3001` | `1-1002` | Langsung Sahkan |
| `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` | `1-2001` | `2-3001` | Langsung Sahkan |
| `PENGAKUAN-KELEBIHAN-BAYAR` | `1-2001` | `2-3001` | Langsung Sahkan |
| `SELISIH-KAS-KURANG` | `5-5004` | `1-1002` | Langsung Sahkan |
| `SELISIH-KAS-LEBIH` | `1-1002` | `4-5006` Pendapatan Selisih Kas Lebih | Langsung Sahkan |
| `POTONGAN-PPH23-PIUTANG` | `1-4102` PPh 23 Dibayar di Muka | `1-2001` Piutang Pasien dan Penjamin | Langsung Sahkan |
| `POTONGAN-BIAYA-BANK-PIUTANG` | `5-5001` Beban Administrasi Bank | `1-2001` | Langsung Sahkan |
| `PENGAKUAN-HUTANG-SUPPLIER` | `1-3001` Persediaan Obat | `2-1001` Utang Supplier | Langsung Sahkan |
| `PEMBAYARAN-HUTANG-SUPPLIER-NONTUNAI` | `2-1001` | `1-1101` | Langsung Sahkan |
| `PEMBAYARAN-HUTANG-SUPPLIER-TUNAI` | `2-1001` | `1-1001` | Langsung Sahkan |
| `PENGAKUAN-HUTANG-DOKTER` | `5-1003` Beban Jasa Medis Dokter | `2-1002` Utang Jasa Medis Dokter | Langsung Sahkan |
| `PEMBAYARAN-HUTANG-DOKTER` | `2-1002` | `1-1101` | Langsung Sahkan |
| `PENYESUAIAN-HUTANG` | `2-1001` | `5-1001` Beban Obat dan Alkes Terpakai | Buat Draf |
| `PPN-MASUKAN-PEMBELIAN` | `1-4101` PPN Masukan (atau `5-5005`, pertanyaan 1) | `2-1001` | Langsung Sahkan |
| `RETUR-PEMBELIAN` | `1-2005` Piutang Retur Supplier | `1-3001` | Langsung Sahkan |
| `PPN-MASUKAN-RETUR-PEMBELIAN` | `1-2005` | `1-4101` (sama dengan debit `PPN-MASUKAN-PEMBELIAN`) | Langsung Sahkan |
| `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` | `2-1001` | `1-2005` | Langsung Sahkan |
| `POTONGAN-PPH23-HUTANG-SUPPLIER` | `2-1001` | `2-2002` Utang PPh 23 | Langsung Sahkan |
| `POTONGAN-PPH42-HUTANG-SUPPLIER` | `2-1001` | `2-2003` Utang PPh 4(2) | Langsung Sahkan |
| `POTONGAN-PPH21-HUTANG-SUPPLIER` | `2-1001` | `2-2001` Utang PPh 21 | Langsung Sahkan |
| `POTONGAN-PPH21-HUTANG-DOKTER` | `2-1002` | `2-2001` | Langsung Sahkan |
| `POTONGAN-PPH23-HUTANG-DOKTER` | `2-1002` | `2-2002` | Langsung Sahkan |
| `PEMBAYARAN-PAJAK-PPH21` / `PPH23` / `PPH42` / `PPH26` / `PPH29` | `2-2001` / `2-2002` / `2-2003` / `2-2004` / `2-2005` | `1-1101` | Langsung Sahkan |
| `PEMBAYARAN-PAJAK-PPH25` | `1-4104` PPh 25 Dibayar di Muka | `1-1101` | Langsung Sahkan |
| `PEMBAYARAN-PAJAK-PPN` | `2-2006` Utang PPN Keluaran | `1-1101` | Langsung Sahkan |
| `PEMBAYARAN-PAJAK-LAINNYA` | `5-5006` Beban Pajak Lainnya | `1-1101` | Langsung Sahkan |
| `PPN-KELUARAN-PENJUALAN` | `4-9003` PPN Keluaran atas Penjualan | `2-2006` | Langsung Sahkan |
| `PENGAKUAN-PIUTANG-SEWA-TENANT` / `-PARKIR` | `1-2004` Piutang Sewa | `4-5002` / `4-5003` | Langsung Sahkan |
| `PENGAKUAN-DENDA-SEWA-TENANT` / `-PARKIR` | `1-2004` | `4-5004` | Langsung Sahkan |
| `PENERIMAAN-PIUTANG-SEWA-TENANT` / `-PARKIR` | `1-1101` (bukan Kas Kasir, `FIN-DEC-109`) | `1-2004` | Langsung Sahkan |
| `PEMUTIHAN-PIUTANG-SEWA-TENANT` / `-PARKIR` | `1-2009` | `1-2004` | Buat Draf (`ACC-DEC-138`) |
| `POTONGAN-PPH42-PIUTANG` | `1-4103` PPh 4(2) Dibayar di Muka | `1-2004` | Langsung Sahkan |
| `PENGAKUAN-PPH42-SEWA-PERORANGAN` | `5-5006` | `2-2003` | Langsung Sahkan |
| Setiap kode `PEMBALIKAN-…` | Cermin kode asalnya | Cermin kode asalnya | Sama dengan kode asal |

**Batas draf ini.** Pemisahan pendapatan per penjamin pada `PENGAKUAN-PIUTANG` belum mungkin.
Aturan posting tidak memilih akun dari isi pesan, sehingga satu kode menunjuk satu pasangan akun.
Pemisahan per penjamin membutuhkan kode kejadian per penjamin dari Finance (sama dengan pola
`ACC-DEC-132` per metode bayar), dan itu keputusan bersama Finance di G2.

## 8. Cara memasukkan

Untuk UAT, daftar akun dimasukkan lewat API Bagan Akun yang sama dengan layar (tanpa SQL), urut
induk dahulu. Skripnya `test-with-agy/accounting/uat-acc-20261215/` membaca berkas CSV ini. Untuk
produksi, cara yang sama dipakai sesudah draf disetujui, atau akun dimasukkan dari layar Bagan Akun.
