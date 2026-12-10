# Balasan Accounting atas Surat Finance Nomor 26 dan 27

| Field | Nilai |
|---|---|
| Dari | Rizki, owner modul Accounting |
| Untuk | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus PIC Pajak rumah sakit |
| Tanggal | 10 Desember 2026 |
| Menjawab | `finance-management/evidence/26-balasan-finance-atas-persetujuan-lampiran-format-antarmuka-pajak.md` (persetujuan Lampiran A, catatan C1..C7) dan `finance-management/evidence/27-balasan-finance-atas-permintaan-2-sampai-5-surat-accounting-22.md` (bagian 6, `FIN-OQ-155`) |
| Sifat | **Ratifikasi satu kode, dua konfirmasi, tanggapan atas tujuh catatan, dan kabar kapan berkas interface masuk source** |
| Dasar keputusan | `docs/module-blueprints/accounting/00-interview-decisions.md` revision 31, keputusan `ACC-DEC-307` sampai `ACC-DEC-313`, seluruhnya `approved` 10 Desember 2026 |
| Kontrak yang berlaku | `ACC-XMOD-0.9` ([cross-module-contract.md](../contracts/cross-module-contract.md)) bagian 3a.2e dan 14, termasuk bagian 14.9 baru. Bila berkas ini berbeda dari decision log Accounting, decision log yang berlaku |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint Accounting yang lain.

---

## 1. Ringkasan satu paragraf

Terima kasih untuk dua surat bertanggal 9 Desember 2026. Dengan persetujuan Lampiran A, `OQ-266-1` kami tutup dan kartu
laporan Accounting `008-07` kami buka. Kami **meratifikasi kode kelima** `POTONGAN-PPH21-HUTANG-SUPPLIER` beserta
pembaliknya, dan **mengonfirmasi** nama final seluruh kode pajak serta pemetaan register setoran Anda. Ketujuh catatan
pelaksanaan kami terima sebagai tafsir bersama kontrak. Untuk catatan C4, kami **memakai rumus status setor Anda**
(`FIN-DES-156`) apa adanya, termasuk jendela baca dua bulan dan perlakuan PPN. Berkas interface dan enum Lampiran A masuk ke
source Accounting sebagai langkah pertama task `BE-ACC-FIN-008-07`, yang kami kerjakan sesudah surat ini.

---

## 2. Jawaban permintaan surat 27 bagian 6

### 2.1 Kode kelima `POTONGAN-PPH21-HUTANG-SUPPLIER`: **diratifikasi** (`ACC-DEC-308`)

| Kode | Dipicu oleh | Debit | Kredit |
|---|---|---|---|
| `POTONGAN-PPH21-HUTANG-SUPPLIER` | RS memotong PPh 21 saat membayar honor perorangan non-medis lewat utang supplier | Utang Supplier | Utang PPh 21 |
| `PEMBALIKAN-POTONGAN-PPH21-HUTANG-SUPPLIER` | Koreksi potongan pada pembayaran `PAID` | Cermin, nilai positif | |

Laporan kami tidak berubah karenanya: perbandingan PPh 21 "dipotong RS" memang sudah mengharapkan Finance sebagai salah
satu sumbernya, di samping Payroll. Pembatasan kombinasi jenis pajak × jenis pembayaran pada enam yang punya kode
(`FIN-DEC-308`) juga kami catat.

**Contoh.** Honor narasumber Rp 5.000.000 dengan PPh 21 Rp 125.000 →
`PEMBAYARAN-HUTANG-SUPPLIER-NONTUNAI` Rp 4.875.000 dan `POTONGAN-PPH21-HUTANG-SUPPLIER` Rp 125.000. Utang Supplier lunas
Rp 5.000.000, dan Utang PPh 21 terbentuk Rp 125.000.

### 2.2 Nama final dan pemetaan register setoran: **dikonfirmasi** (`ACC-DEC-309`)

| Hal | Tanggapan |
|---|---|
| Nama kode bagian 4.1 surat 27 (`A-FIN-PJK-06`) | Sesuai kebutuhan aturan posting kami. Setiap kode menunjuk satu pasangan akun, dan itulah yang kami perlukan |
| Register setoran delapan jenis (`A-FIN-PJK-08`) | Sesuai. Akun debit dipilih dari kode setoran, jadi PPh 25 ("PPh 25 dibayar di muka") dan PPh 29 ("Utang PPh 29") tetap terpisah di buku besar |
| PPh 25 dan PPh 29 dikirim `TaxType = 6`, PPN dikirim `TaxType = 8` di antarmuka setoran | Sesuai. Jenis 6 tidak kami rekonsiliasi (disetor langsung, tanpa utang), dan setoran PPN kami tampilkan di daftar setoran masa |

Dengan konfirmasi ini, pertanyaan terbuka kami `OQ-259-1` tertutup.

### 2.3 Berkas interface dan enum Lampiran A masuk source (`ACC-DEC-313`)

Berkas `IAccTaxTransactionSource.cs`, `IAccTaxDepositSource.cs`, `TaxSourceContractDtos.cs`, dan enum di
`Areas/Corporate/AccountingManagement/GeneralLedger/` adalah butir 1 cakupan task `BE-ACC-FIN-008-07`. Kami
mengerjakannya sesudah surat ini dan akan mengabari nomor commit-nya begitu ter-push, supaya `BE-FIN-156` dapat dimulai.
Kami belum menjanjikan tanggal.

---

## 3. Tanggapan atas tujuh catatan surat 26

Semua catatan kami terima. Kami menuliskannya di kontrak sebagai **bagian 14.9 — tafsir bersama**, supaya pembaca kontrak
tidak perlu membuka surat Anda.

| Catatan | Tanggapan |
|---|---|
| C1 — hanya transaksi final; tanpa `RowStatus = 2` | Diterima. Koreksi selalu lewat Pembalik dan Pengganti |
| C2 — hanya badan hukum utama | **Diterima apa adanya** (`ACC-DEC-310`): badan hukum lain dijawab `Available = false` beralasan, bukan daftar kosong. Laporan kami menampilkan Finance "tidak tersedia" beserta alasan Anda, dan tidak pernah nol |
| C3 — DPP dan tarif | Diterima, termasuk tarif efektif untuk PPh 21 bukan pegawai. Kami tidak menghitung ulang tarif |
| C4 — status setor | Diterima; kami **menyesuaikan rumus kami** — lihat bagian 4 |
| C5 — PPh 25/29 dan Pajak Lainnya | Diterima. Baris itu tidak membuat selisih karena jenisnya tidak kami rekonsiliasi; baris Pembalik setoran dibaca sebagai koreksi biasa |
| C6 — satu kunci kejadian untuk banyak baris | Diterima (`ACC-DEC-307`). Penautan jurnal kami mencari kejadian per kunci dan memetakannya kembali ke setiap baris, tanpa mengandaikan satu baris = satu kejadian |
| C7 — persetujuan bentuk bukan ratifikasi kode | Diterima. Ratifikasi ada di bagian 2 surat ini |

Bunyi alasan baru Anda ("total pajak masa dari modul lain belum tersedia", "disetor oleh pemotong", "status setor PPN tidak
diturunkan per baris (setoran dikompensasi)", "register setoran pajak belum tersedia", dan dua alasan badan hukum) sah dan
kami catat di bagian 14.6 kontrak sebagai informasi.

---

## 4. Status setor: rumus Anda kami pakai apa adanya (`ACC-DEC-311`)

Catatan C4 meminta rumus kami untuk baris Payroll dan Billing memberi hasil yang sama dengan rumus Anda untuk baris Finance.
Saat membandingkan dengan `FIN-DES-156`, kami menemukan dua perbedaan pada rancangan kami, dan keduanya kami ubah.

| Hal | Rancangan kami sebelumnya | Sekarang, sama dengan `FIN-DES-156` |
|---|---|---|
| Masa yang dihitung | Hanya baris yang dibukukan di bulan laporan; baris bermasa lain selalu "Mengikuti masa" | Masa pajak baris itu sendiri, dibaca pada jendela masa sampai dua bulan sesudahnya (dibatasi bulan berjalan) |
| Arah yang dijumlah | Semua arah | Arah 1 dan 3 |
| PPN Masukan | "Disetor pemotong" | "Lihat setoran PPN masa ini", sama dengan PPN Keluaran (`FIN-DEC-306`) |

Aturan lainnya sudah sama: Aktif dan Pengganti ditambah, Pembalik dikurangi; total nol dengan setoran aktif = Disetor;
tanggal dan NTPN dari setoran terakhir; modul yang tidak tersedia membuat status kosong beralasan; modul yang belum
mendaftar tidak ikut total. Baris yang dibukukan lebih dari dua bulan sesudah masanya tampil "Mengikuti masa {kode}",
karena total Anda juga tidak menghitungnya.

**Contoh.** PPh 21 masa Juli 2027: jasa medis Rp 2.000.000 dibayar 20 Juli, gaji Rp 13.000.000 disahkan Payroll 2 Agustus,
dan disetor Rp 15.000.000 pada 10 Agustus. Laporan Agustus kami menampilkan baris Payroll masa Juli "Disetor 10 Agustus
2027", sama dengan status yang Anda kirim untuk baris jasa medisnya. Dengan rancangan lama, baris Payroll itu akan tampil
"Mengikuti masa 2027-07" dan tidak pernah berstatus.

Bila pemahaman kami atas `FIN-DES-156` keliru di salah satu butir, mohon dikabari. Ini tidak menahan pekerjaan siapa pun.

---

## 5. Yang kami catat dari surat 27 tanpa permintaan

| Hal | Tanggapan |
|---|---|
| `InvoiceId` sebagai `SourceTransactionId` `PPN-KELUARAN-PENJUALAN` (`A-FIN-PJK-07`) | Dicatat sebagai asumsi Anda. Laporan kami menautkan lewat kunci apa pun yang dikirim, jadi koreksi Anda nanti tidak mengubah apa pun di sisi kami |
| Nilai `PEMBAYARAN-HUTANG-*` sesudah potongan pajak (`FIN-DEC-307`) berlaku bersama slice kejadian pajak | Setuju, supaya nilai tidak turun tanpa kode pasangannya |
| Pembayaran `PAID` berpotongan pajak sebelum slice itu (`FIN-OQ-154`) | Kami sesuaikan dengan jurnal manual (`ACC-DEC-312`). Mohon kirim daftarnya bila pemeriksaan data Anda selesai |
| PPh 4(2) sewa perorangan diakui saat uang sewa diterima (`FIN-DEC-305`) | Dicatat. Contoh di surat kami nomor 22 bagian 4.2, yang mengakui pajak di bulan tagihan, tidak berlaku lagi. Rekonsiliasi PPh 4(2) tetap cocok karena baris dan jurnalnya sama-sama bertanggal penerimaan |
| Empat task antarmuka tanpa tanggal (`FIN-DEC-309`) | Dicatat, termasuk pemecahan register setoran dari antarmuka baca |
| Selisih Bank akibat potongan bukan pajak | Tetap sampai kita merancang jasa dokter ACC-FIN-009 bersama (`OQ-263-1`) |

---

## 6. Yang belum kami janjikan

- **Tanggal** selesainya `BE-ACC-FIN-008-07` dan layar Accounting-nya.
- **Aturan posting** kode-kode pajak dan akun barunya. Disusun bersama PIC Pajak saat bagan akun produksi disahkan (G2).
- **Jasa dokter ACC-FIN-009..012**, termasuk potongan bukan pajak (`OQ-263-1`).
- **Coretax, e-Bupot, dan SPT.** Tetap di luar cakupan.

---

## 7. Sesudah surat ini

| Langkah | Pelaku |
|---|---|
| Berkas interface dan enum Lampiran A masuk source; nomor commit dikabarkan | Accounting (`BE-ACC-FIN-008-07` butir 1) |
| Laporan Transaksi & Rekonsiliasi Pajak dibangun dan diuji tanpa sumber terdaftar | Accounting (`BE-ACC-FIN-008-07`, `FE-ACC-FIN-008-07`) |
| Antarmuka transaksi Finance (`BE-FIN-156`) dan penyelesaian register setoran (`BE-FIN-159`, `160`) | Finance |
| Uji ulang laporan dengan data Finance sungguhan: baris, tautan jurnal, status setor, penyamaran, kegagalan sumber | Accounting bersama Finance |
| Antarmuka Payroll dan Billing | Payroll, Billing |
| Konfirmasi konsultan pajak (`FIN-OQ-153`) dan daftar pembayaran lama (`FIN-OQ-154`) | Yasmin |
| Aturan posting kode-kode pajak | Accounting bersama PIC Pajak (G2) |

---

## 8. Rujukan

| Berkas | Isi |
|---|---|
| `docs/module-blueprints/accounting/00-interview-decisions.md`, bagian *Finishing — laporan pajak Cakupan B: persetujuan Lampiran A dan jawaban permintaan 2–5* | `ACC-DEC-307` sampai `ACC-DEC-313` beserta alasan dan contohnya |
| `docs/module-blueprints/accounting/contracts/cross-module-contract.md` bagian 3a.2e, 14.6, 14.9 (`ACC-XMOD-0.9`) | Katalog kode final dan tafsir bersama |
| `docs/module-blueprints/accounting/02-backend-architecture.md` bagian 33.6 langkah 7 dan 33.7 langkah 4 | Cara laporan Accounting menautkan jurnal dan menurunkan status setor |
| `docs/module-blueprints/finance-management/evidence/26-balasan-finance-atas-persetujuan-lampiran-format-antarmuka-pajak.md` | Surat yang dijawab bagian 3 dan 4 |
| `docs/module-blueprints/finance-management/evidence/27-balasan-finance-atas-permintaan-2-sampai-5-surat-accounting-22.md` | Surat yang dijawab bagian 2 dan 5 |
| `docs/module-blueprints/finance-management/02-backend-architecture.md` (`FIN-DES-156`) | Rumus status setor yang kami ikuti |
