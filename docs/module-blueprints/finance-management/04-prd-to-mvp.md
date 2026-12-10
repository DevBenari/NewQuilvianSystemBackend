# Finance Management — PRD ke MVP

## 1. Identitas dokumen

| Field | Nilai |
|---|---|
| Produk | Quilvian V2 — Sistem Informasi Rumah Sakit |
| Modul | Finance Management (`finance-management`), kode modul `FIN` |
| Blueprint ID | `FIN-BP-001` revisi `18` |
| Contract version | `FIN-MVP-1.13` — `approved` 6 Oktober 2026 (Revisi 18: disetujui pemilik / Yasmin) |
| `last_changed_in` | `FIN-MVP-1.13` — 6 Oktober 2026, AMENDMENT REVISI 18: FR-FIN-220..237 baru untuk slices S1, S3, S4b, S5, S6; penuntasan gerbang Billing, HR, dan Registrasi (`FIN-DEC-183`..`202`). Sebelumnya `FIN-MVP-1.12` — 5 Oktober 2026 (Revisi 17: FR-FIN-192..219 untuk slices S2a, S2b, S4a, S7a, S8) |
| Status | `approved` untuk `FIN-MVP-1.13` (disetujui Yasmin 6 Oktober 2026) |
| Penguncian kontrak | Seluruh kontrak turunan telah dimutakhirkan dan disetujui pada Revisi 18; EPIC FIN-04 lengkap dirancang namun mandiri di luar MVP-1..4 |
| Repository target | `NewQuilvianSystemBackend` (branch `Yasmina`), `QuilvianSystemFrontendDev` |
| Commit SHA baseline | Backend `09101d05`, Frontend `abed49b03` |
| Ringkasan cakupan | Rilis pertama membangun rantai utuh dari uang yang diterima kasir sampai piutang lunas, beserta kotak keluar kejadian ke Accounting yang terisi tetapi belum dikirim |

## 2. Ringkasan eksekutif

Hari ini rumah sakit sudah bisa menerima uang dari pasien — Billing dan kasir sudah berjalan
penuh. Yang belum ada adalah **buku keuangannya**: tidak ada satu pun tempat di sistem yang
mencatat berapa piutang yang masih menggantung di penjamin, berapa uang yang sudah masuk hari
ini, dan berapa yang sudah disetor ke bank.

Akibatnya, pertanyaan sesederhana "penjamin A masih berutang berapa?" hanya bisa dijawab dengan
membuka Excel di luar sistem. Setiap jawaban seperti itu adalah jawaban yang tidak dapat
diaudit.

Rilis pertama modul ini menutup satu rantai sampai selesai: uang yang dibayar pasien di kasir
tercatat sebagai penerimaan, sisa tanggungan penjamin tercatat sebagai piutang, penjamin
membayar, piutang lunas — seluruhnya di dalam sistem, dan setiap rupiahnya dapat ditelusuri
balik ke tagihan asalnya.

Yang sengaja **belum** dikerjakan rilis pertama: utang supplier, utang dokter, dan pengiriman
jurnal otomatis ke Accounting. Ketiganya punya alasan yang berbeda, dan seluruhnya dijelaskan
pada bagian 8.

## 3. Masalah produk

### 3.1 Yang sudah ada

Diverifikasi langsung dari source pada `09101d05`:

| Sudah ada | Bukti |
|---|---|
| Tagihan, kasir, tender, alokasi pembayaran, shift kasir | `BilInvoice`, `BilTender`, `BilSettlement`, `BilPaymentAllocation`, `BilCashierShift` |
| Fakta piutang dan utang dokter yang disiapkan Billing saat finalisasi | `BilArHandoff`, `BilApHandoff`, `BilHandoffAdjustment` |
| Kas kecil lengkap: kategori, anggaran per periode, ledger mutasi | `MstPettyCashCategory`, `FinPettyCashBudget`, `FinPettyCashBudgetMovement`, 9 endpoint aktif |
| Master supplier lengkap dengan termin dan limit kredit | `MstSupplier` milik Administrator |
| Master aturan fee dokter | `MstDoctorServiceRule` |
| Buku besar, jurnal, periode, aturan posting | Modul Accounting, approved revisi 11 |

### 3.2 Yang belum ada

| Belum ada | Bukti |
|---|---|
| Konsumen di Finance untuk fakta Billing | Pencarian `BilArHandoff` di `Areas/Corporate` — nol hasil |
| Piutang, penerimaan, alokasi | Pencarian `FinReceivable`, `FinReceipt` — nol hasil |
| Utang supplier dan utang dokter | Pencarian `FinSupplierPayable`, `FinDoctorPayable` — nol hasil |
| Setoran bank dan kas harian | Pencarian `FinBankDeposit`, `FinDailyCashSnapshot` — nol hasil |
| Kotak keluar kejadian Accounting | Pencarian `FinAccountingEventOutbox` — nol hasil |
| Kontrak fakta penerimaan dari Billing | Pencarian `BilCollectionHandoff` — nol hasil |
| Modul Medical Fee dan hasil fee yang disetujui | Pencarian `DoctorServiceFee` dan folder `*MedicalFee*` — nol hasil (`FIN-CAP-021`) |
| Modul Purchasing | Pencarian `PurchaseOrder`, `ReceiveOrder`, `SupplierInvoice` — nol hasil |
| Layar Finance selain kas kecil | `src/app/finance/` hanya berisi dua rute kas kecil |

### 3.3 Akibat nyata dari keadaan sekarang

1. Uang yang sudah diterima kasir tidak punya catatan di sisi keuangan — hanya ada di Billing.
2. Tanggungan penjamin yang belum dibayar tidak tercatat sebagai piutang di mana pun.
3. Tidak ada satu pun kejadian keuangan yang sampai ke Accounting, sehingga buku besar tidak
   pernah menerima transaksi operasional.
4. Rekonsiliasi kas kasir dengan setoran bank dikerjakan manual.

## 4. Visi produk

Rantai keterhubungan yang ingin dicapai, ditulis sebagai urutan:

1. Pasien dilayani, Billing menghitung tagihan.
2. Pasien membayar di kasir; Billing mencatat tender yang berhasil.
3. **Finance mencatat penerimaan** dengan nomor tender, kwitansi, dan shift kasirnya.
4. Billing memfinalisasi tagihan dan menyiapkan fakta piutang untuk sisa tanggungan penjamin.
5. **Finance mencatat piutang** — hanya untuk sisa yang memang belum dibayar, tidak pernah untuk
   jumlah yang sudah masuk di langkah 3.
6. Penjamin membayar; **Finance mengalokasikan** pembayaran itu ke piutang yang dipilih petugas.
7. Piutang lunas; sisa menjadi nol.
8. **Setiap langkah di atas menulis satu kejadian** ke kotak keluar, siap dikirim ke Accounting.
9. Kas hari itu ditutup; uang tunai disetor ke bank dengan nominal yang tidak mungkin melebihi
   kas yang benar-benar ada.
10. Accounting menerima kejadian dan menjurnalnya — **langkah ini belum aktif di rilis pertama**.

Kunci dari seluruh rantai ini ada di langkah 3 dan 5: uang yang sudah dibayar **tidak pernah**
dicatat ulang sebagai piutang.

## 5. Batas MVP

### 5.1 Titik mulai

1. Data induk Finance terisi: sekurang-kurangnya satu mata uang `IDR`, satu bank, satu rekening
   bertipe `COLLECTION`, dan satu rekening bertipe `PAYMENT`.
2. Billing sudah menghasilkan `BilArHandoff` saat memfinalisasi tagihan — sudah berjalan hari
   ini.
3. Billing sudah menyediakan fakta penerimaan (`BilCollectionHandoff`) sesuai kontrak pada
   `integration-contract.md` bagian 2.
4. Enam folder submodul baru sudah terdaftar di registry kepemilikan modul.

### 5.2 Titik akhir

1. Satu tagihan pasien berpenjamin dapat berjalan utuh: pasien membayar sebagian di kasir, sisa
   tanggungan penjamin menjadi piutang, penjamin melunasi, piutang berstatus lunas.
2. Jumlah tagihan dapat dibuktikan sama dengan penerimaan ditambah piutang ditambah koreksi yang
   disetujui — tanpa satu rupiah pun terhitung dua kali.
3. Koreksi dan penghapusan piutang hanya dapat disetujui pengguna selain pengajunya.
4. Kas harian dapat ditutup, dan setoran bank tidak mungkin melebihi kas yang benar-benar ada.
5. Setiap fakta keuangan di atas sudah menulis satu baris kejadian di kotak keluar, siap dikirim
   begitu Accounting membuka pintunya.
6. Tidak ada layar Finance yang memiliki COA, jurnal, atau periode akuntansi.

## 6. Pelaku sasaran

| Pelaku | Tanggung jawab di dalam MVP |
|---|---|
| Finance AR Staff | Memantau fakta masuk dari Billing, melengkapi berkas klaim, mengalokasikan penerimaan ke piutang, mengajukan koreksi dan penghapusan |
| Finance Supervisor | Menyetujui atau menolak koreksi dan penghapusan piutang yang diajukan orang lain |
| Cashier/Treasury | Memposting setoran bank, menutup kas harian |
| Finance Admin | Mengelola bank, rekening, dan mata uang |
| Auditor/Manager | Menelusuri piutang dan penerimaan kembali ke tagihan asalnya, tanpa dapat mengubah apa pun |
| Accounting Staff | Memantau kejadian yang tertahan di kotak keluar; **tidak** memiliki hak apa pun atas subledger Finance |

Peran **di luar** MVP: Finance AP Staff dan Medical Fee Admin — keduanya baru berperan saat
rumpun utang dikerjakan.

## 7. Pemilihan kemampuan MVP

Setiap kemampuan diuji dua pertanyaan: tanpa ini, apakah satu kasus nyata bisa selesai dari awal
sampai akhir? Kalau tidak, adakah jalan sementara yang aman dan dapat diaudit?

| Kemampuan | ID kemampuan asal | Keputusan MVP |
|---|---|---|
| Data induk Finance: bank, rekening, mata uang | `FIN-CAP-009` (`Missing`) | Wajib; tanpa rekening, setoran dan pembayaran tidak punya tujuan |
| Konsumsi fakta piutang dari Billing | `FIN-CAP-001`, `FIN-CAP-008` | Wajib; ini satu-satunya pintu masuk piutang |
| Piutang: daftar, rincian, umur piutang | `FIN-CAP-009` | Wajib; tanpa ini tidak ada buku piutang sama sekali |
| Penerimaan dari tender kasir | `FIN-CAP-004`, `FIN-CAP-007`, `FIN-CAP-009` | Wajib; tanpa ini uang yang masuk tidak punya catatan keuangan |
| Pembagian bayar-vs-piutang | `FIN-CAP-005`, `FIN-CAP-009` | Wajib; inilah yang mencegah dobel-hitung, dan tidak ada jalan manual yang aman untuk ini |
| Alokasi penerimaan ke piutang | `FIN-CAP-009` | Wajib; tanpa ini piutang tidak pernah bisa lunas |
| Koreksi dan penghapusan piutang berjenjang | `FIN-CAP-003`, `FIN-CAP-009` | Wajib; piutang yang tidak dapat dikoreksi akan dikoreksi di luar sistem |
| Setoran bank dan kas harian | `FIN-CAP-006`, `FIN-CAP-009` | Wajib; uang tunai yang masuk harus punya jalur keluar yang terkendali |
| Kotak keluar kejadian Accounting | `FIN-CAP-009`, `FIN-CAP-018` | Wajib; `FIN-DEC-004` mengharuskan kotak keluar ada sejak penerimaan pertama dibuat, walau pengirimannya belum aktif |

## 8. Kemampuan yang ditunda

Setiap baris menyebut **alasan bersebab** dan **pengganti selama MVP berjalan**. Menunda tanpa
pengganti berarti membuat pengguna kehilangan pekerjaan yang selama ini bisa dilakukan.

| Kemampuan | ID kemampuan asal | Alasan ditunda | Pengganti selama MVP |
|---|---|---|---|
| Utang supplier dan pembayarannya, kini siklus Purchasing/AP penuh (`EPIC FIN-15`) | `FIN-CAP-026`..`036` | **Diperbarui 25 September 2026.** Rantai PO-terima barang-faktur **sudah dirancang** (`02-backend-architecture.md` AMENDMENT REVISI 4), sehingga alasan "tidak ada rantai yang dapat divalidasi" sudah tidak berlaku lagi. Yang masih menahan: tetap `POST-MVP` per keputusan wave sebelumnya, belum ada permintaan owner memajukan urutan gelombang. **Gerbang `FIN-OQ-020` sudah dipersempit** (`FIN-DEC-056`) — tidak lagi menahan epic ini masuk `/plan-module-delivery`, hanya menahan aktivasi worker pengiriman kode `PPN-MASUKAN-PEMBELIAN` | Proses yang berjalan hari ini tetap dipakai. Jalur input manual `FinSupplierPayable` tetap ada sebagai fallback permanen (`FIN-DES-040`), bukan hanya sementara |
| Utang dokter dan pembayaran rekapnya | `FIN-CAP-021` (`Missing`) | **Ketergantungan eksternal keras.** `FinDoctorPayable` memakai `SourceDoctorServiceFeeId` sebagai kunci, dan `DoctorServiceFee` belum ada satu baris pun — modul Medical Fee belum dibangun | Perhitungan dan pembayaran fee dokter tetap berjalan seperti sekarang. Desainnya sudah lengkap dan siap dikerjakan begitu Medical Fee ada |
| Pengiriman kejadian ke Accounting | `FIN-CAP-018` (`Missing`) | Endpoint penerima di Accounting belum dibangun, diverifikasi langsung ke source | Kejadian tetap **ditulis** ke kotak keluar sejak MVP, sehingga tidak ada satu pun fakta keuangan yang hilang. Begitu endpoint ada, seluruh antrean tinggal dikirim |
| Saldo subledger per periode | `FIN-CAP-009` | Nama field pesannya belum dikonfirmasi Accounting (`FIN-OQ-011`), dan fiturnya baru berguna setelah pengiriman kejadian aktif | Rekonsiliasi periode dikerjakan manual seperti sekarang |
| Penyelarasan frontend kas kecil ke rute Finance | `FIN-CAP-015`, `FIN-CAP-016` | Halaman kas kecil **sudah berfungsi penuh** di rute lama; memindahkannya tidak menambah kemampuan apa pun bagi pengguna | Pengguna tetap memakai halaman kas kecil yang ada sekarang, termasuk voucher di rute `health-services/billing-management` |
| Piutang manfaat karyawan | `FIN-CAP-001` | Menunggu konfirmasi Billing **dan** HR atas `FIN-DEC-006` dan `FIN-DEC-016`. Kolomnya sudah disiapkan sehingga skema tidak perlu diubah lagi nanti | Piutang pegawai dicatat sebagai piutang penjamin biasa, dengan catatan tertulis pada keterangan — dapat diaudit walau belum dikelompokkan per pegawai |

## 9. Alur bisnis target

**`FLOW-FIN-MVP-001` — Dari pasien membayar sampai piutang penjamin lunas**

**Tujuan.** Setiap rupiah yang menjadi tanggungan rumah sakit tercatat tepat satu kali, dan
dapat ditelusuri balik ke tagihan asalnya.

**Pelaku.** Kasir (Billing), Finance AR Staff, Finance Supervisor, Treasury.

**Pemicu.** Pasien membayar di loket kasir.

**Prasyarat.** Tagihan sudah terbentuk di Billing; data induk Finance sudah terisi.

**Langkah utama:**

1. Kasir menerima pembayaran pasien; Billing mencatat tender berhasil.
2. Billing menyiapkan fakta penerimaan berisi nomor tender, nominal, kwitansi, dan shift kasir.
3. Finance mengolah fakta itu dan membuat satu penerimaan. Bila tagihan belum final, kejadian
   akuntansinya ditahan — uangnya tetap tercatat penuh di Finance.
4. Billing memfinalisasi tagihan dan menyiapkan fakta piutang untuk sisa tanggungan penjamin.
5. Finance mengolah fakta itu dan membuat piutang **hanya sebesar sisa tanggungan** — bukan
   sebesar seluruh tagihan.
6. Petugas AR melengkapi berkas klaim. Kelengkapan berkas **tidak** menahan pengakuan piutang.
7. Penjamin membayar. Petugas AR mencatat penerimaan dan memilih sendiri piutang mana yang
   dilunasi beserta nominalnya.
8. Sisa piutang berkurang. Bila mencapai nol, piutang berstatus lunas.
9. Treasury menutup kas hari itu dan menyetor uang tunai ke bank.

**Aturan bisnis yang berlaku:**

- Jumlah yang sudah dibayar pasien **tidak pernah** dicatat ulang sebagai piutang.
- Nilai dari Billing disalin apa adanya; Finance tidak menghitung ulang.
- Koreksi dan penghapusan piutang wajib disetujui pengguna selain pengajunya.
- Setoran bank tidak boleh melebihi kas yang benar-benar tersedia.

**Perubahan status:** lihat `contracts/state-transition-matrix.md`.

**Jalur tidak normal:**

| Keadaan | Yang terjadi |
|---|---|
| Fakta dari Billing gagal diolah | Tercatat berstatus `ERROR` beserta pesannya; dapat diulang tanpa membuat catatan ganda |
| Fakta yang sama terkirim dua kali | Ditolak kunci idempotensi; tidak ada piutang atau penerimaan kedua |
| Tender dibatalkan Billing setelah dialokasikan | Sistem membuat baris pembalik dan piutang **otomatis** terbuka kembali |
| Pasien membayar sebelum tagihan final | Penerimaan tetap dicatat; kejadian akuntansinya ditahan sampai tagihan final |
| Dua petugas menyetor bersamaan | Satu berhasil, satu ditolak; saldo tidak pernah negatif |
| Transaksi masuk setelah kas ditutup | Masuk ke tanggal berikutnya; angka kemarin tidak berubah |

**Hasil akhir.** Piutang berstatus lunas, penerimaan teralokasi penuh, kas harian tertutup, dan
setiap langkah sudah menulis kejadian di kotak keluar.

## 10. Epic dan functional requirement

### EPIC FIN-01 — Fondasi data induk Finance

**Tujuan.** Menyediakan bank, rekening, dan mata uang yang dipakai seluruh rumpun lain.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-001` — Rekening bank bertipe jelas**
> Sistem menyimpan rekening dengan tipe `OPERATIONAL`, `COLLECTION`, atau `PAYMENT`.
> **Contoh:** rekening `1234567890` atas nama RS Sehat Sentosa di Bank Contoh ditandai
> `COLLECTION`. Saat Treasury membuat setoran, hanya rekening bertipe `COLLECTION` yang muncul
> sebagai pilihan tujuan.

> **`FR-FIN-002` — Nomor rekening tidak boleh ganda dalam satu bank**
> **Contoh:** rekening `1234567890` di Bank Contoh sudah ada. Petugas menambahkan nomor yang
> sama di bank yang sama → ditolak `409`. Nomor sama di bank berbeda → diterima.

> **`FR-FIN-003` — Satu mata uang dasar**
> **Contoh:** `IDR` sudah ditandai sebagai mata uang dasar. Petugas menandai `USD` juga sebagai
> dasar → ditolak; hanya satu yang boleh.

> **`FR-FIN-004` — Data induk yang sudah dipakai dinonaktifkan, bukan dihapus**
> **Contoh:** rekening `1234567890` sudah dipakai tiga setoran. Petugas menekan Hapus → ditolak;
> yang tersedia adalah menonaktifkan, sehingga riwayat setoran tetap dapat dibaca.

### EPIC FIN-02 — Pintu masuk fakta dari Billing

**Tujuan.** Menerima fakta piutang dan penerimaan dari Billing tepat satu kali, dengan kegagalan
yang terlihat.
**Disposisi backend:** `MISSING / NEW` untuk konsumen; `EXISTING / REUSE` untuk sumbernya
(`BilArHandoff`); `EXTEND` untuk `BilCollectionHandoff` yang dibangun tim Billing

> **`FR-FIN-010` — Satu fakta hanya diolah satu kali**
> **Contoh:** fakta piutang dengan `HandoffKey` `a1b2…` diolah dan menghasilkan piutang
> `AR-2026-09-00871`. Fakta dengan `HandoffKey` yang sama dikirim lagi → dibalas `409`, dan
> jumlah baris piutang tetap satu.

> **`FR-FIN-011` — Kegagalan pengolahan terlihat, bukan hilang**
> **Contoh:** fakta piutang datang menyebut penjamin yang tidak dikenal. Pengolahan gagal;
> barisnya tersimpan berstatus `ERROR` dengan pesan yang menyebut penyebabnya. Tidak ada piutang
> setengah jadi yang tersimpan.

> **`FR-FIN-012` — Fakta yang gagal dapat diulang**
> **Contoh:** setelah penjamin didaftarkan, petugas menekan Ulangi pada baris `ERROR` tadi.
> Piutang terbentuk, status menjadi `CONSUMED`, dan penghitung pengulangan bertambah satu.

> **`FR-FIN-013` — Fakta yang sudah berhasil tidak dapat diulang**
> **Contoh:** petugas menekan Ulangi pada baris berstatus `CONSUMED` → ditolak `422`. Tanpa
> aturan ini, satu tagihan dapat melahirkan dua piutang.

### EPIC FIN-03 — Buku piutang

**Tujuan.** Menyediakan daftar, rincian, dan umur piutang yang dapat ditelusuri ke tagihan.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-020` — Piutang dibuat hanya sebesar sisa tanggungan**
> **Contoh:** tagihan Rp 5.000.000; pasien membayar Rp 1.500.000 di kasir; tanggungan penjamin
> Rp 3.500.000. Piutang yang terbentuk Rp 3.500.000, **bukan** Rp 5.000.000.

> **`FR-FIN-021` — Nilai piutang selalu seimbang**
> **Contoh:** piutang Rp 3.500.000 sudah dilunasi Rp 1.000.000 dan dikoreksi turun Rp 500.000.
> Sisa Rp 2.000.000. Jumlah 2.000.000 + 1.000.000 + 500.000 = 3.500.000 — selalu sama dengan
> nilai aslinya.

> **`FR-FIN-022` — Umur piutang memakai empat kelompok**
> **Contoh:** piutang jatuh tempo 15 Juli 2026 dilihat pada 20 September 2026 — sudah lewat 67
> hari, masuk kelompok "61-90 hari". Piutang yang jatuh tempo tepat 30 hari lalu masuk "0-30",
> bukan "31-60".

> **`FR-FIN-023` — Berkas klaim tidak menahan pengakuan piutang**
> **Contoh:** fakta piutang penjamin datang tanpa satu pun berkas. Piutang **tetap** terbentuk
> berstatus `OUTSTANDING` dengan status klaim `INCOMPLETE`. Nilainya tercatat penuh sejak hari
> pertama.

> **`FR-FIN-024` — Piutang dapat ditelusuri ke tagihan asalnya**
> **Contoh:** dari piutang `AR-2026-09-00871`, petugas dapat melihat nomor tagihan, daftar
> pasien, dan kunjungan penyusunnya.

### EPIC FIN-04 — Piutang manfaat karyawan

> **Dirancang 5 Oktober 2026 (revisi 17), status epic TIDAK berubah.** Lima slice — `S2a`, `S2b`,
> `S4a`, `S7a`, `S8` — kini punya arsitektur, kontrak, dan kriteria penerimaan; lihat bagian **59**
> beserta `FR-FIN-192`..`FR-FIN-219`. Epic ini **tetap `OPEN DECISION` dan tetap di luar seluruh
> gelombang**. Keterangan di bawah masih berlaku apa adanya.

**Disposisi backend:** `OPEN DECISION` — menunggu konfirmasi Billing dan HR atas `FIN-DEC-006`
dan `FIN-DEC-016`.

**Epic ini MUST NOT masuk gelombang pengiriman mana pun** sampai keputusannya turun. Kolom
`BenefitOwnerId` dan `BenefitRelationship` sudah disiapkan pada skema sehingga tidak diperlukan
perubahan tabel saat epic ini dibuka.

### EPIC FIN-05 — Penerimaan dan pembagian bayar-vs-piutang

**Tujuan.** Mencatat uang yang benar-benar diterima, dan memastikan uang itu tidak pernah
dicatat ulang sebagai piutang.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-030` — Satu tender berhasil menghasilkan satu penerimaan**
> **Contoh:** tender `T-9001` berhasil sebesar Rp 1.500.000. Fakta penerimaannya dikirim dua
> kali karena gangguan jaringan. Yang tersimpan tetap satu penerimaan Rp 1.500.000; kiriman
> kedua dibalas `409`.

> **`FR-FIN-031` — Pasien yang membayar lunas tidak melahirkan piutang**
> **Contoh:** tagihan Rp 500.000 dibayar lunas tunai. Yang terbentuk: satu penerimaan
> Rp 500.000. Piutang yang terbentuk: **nol**.

> **`FR-FIN-032` — Nominal disalin apa adanya dari kasir**
> **Contoh:** tender tercatat Rp 1.500.000 di Billing. Penerimaan di Finance juga Rp 1.500.000
> — Finance tidak menghitung ulang dari tarif atau dari sisa tagihan.

> **`FR-FIN-033` — Penerimaan tunai wajib menyebut shift kasirnya**
> **Contoh:** fakta penerimaan tunai datang tanpa nomor shift → ditolak `422`. Tanpa nomor
> shift, rekonsiliasi kas tidak mungkin dilakukan.

> **`FR-FIN-034` — Penerimaan sebelum tagihan final tetap tercatat**
> **Diperbarui 25 September 2026 (`FIN-DEC-030`).** Contoh lama (kejadiannya ditahan berstatus
> `HELD_FOR_FINALIZATION` sampai tagihan final) **tidak lagi berlaku**.
> **Contoh yang berlaku:** pasien membayar Rp 1.000.000 saat tagihan masih terbuka. Penerimaan
> langsung terlihat di Finance, dan kejadian akuntansinya **langsung siap kirim** dengan jenis
> `PENERIMAAN-UANG-MUKA` — dibukukan Accounting sebagai Uang Muka Pasien, bukan sebagai
> pendapatan. Setelah tagihan final dan uang muka itu dipakai melunasi piutangnya, terbit
> kejadian **baru** jenis `PEMAKAIAN-UANG-MUKA-DEPOSIT`; kejadian penerimaan yang pertama tidak
> diubah. Alasannya: uangnya sudah ada di kasir sejak diterima, jadi menahan jurnalnya hanya
> membuat kas buku besar berselisih dari kas fisik saat tutup buku.

> **`FR-FIN-035` — Total tagihan dapat dibuktikan tidak dobel**
> **Contoh:** tagihan Rp 5.000.000 = penerimaan kasir Rp 1.500.000 + piutang penjamin
> Rp 3.500.000. Sistem dapat menampilkan ketiga angka itu berdampingan untuk satu tagihan.

### EPIC FIN-06 — Pelunasan, koreksi, dan penghapusan piutang

**Tujuan.** Menutup piutang lewat pelunasan, koreksi, atau penghapusan yang seluruhnya terkendali.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-040` — Alokasi dipilih petugas, bukan dicocokkan otomatis**
> **Contoh:** penjamin membayar Rp 5.000.000 untuk tiga piutang. Petugas menentukan sendiri
> Rp 2.000.000 untuk piutang A, Rp 2.000.000 untuk B, dan Rp 1.000.000 untuk C. Sistem tidak
> pernah membagi sendiri berdasarkan piutang tertua.

> **`FR-FIN-041` — Alokasi tidak boleh melebihi uang yang ada**
> **Contoh:** penerimaan Rp 5.000.000 sudah dialokasikan Rp 4.000.000. Petugas mengalokasikan
> Rp 1.500.000 lagi → ditolak `422` dengan pesan menyebut sisa Rp 1.000.000.

> **`FR-FIN-042` — Alokasi tidak boleh melebihi sisa piutang**
> **Contoh:** sisa piutang B Rp 2.000.000. Petugas mengalokasikan Rp 3.000.000 → ditolak dengan
> pesan yang menyebut sisa sebenarnya.

> **`FR-FIN-043` — Pengaju tidak boleh menyetujui permohonannya sendiri**
> **Contoh:** Petugas Rina mengajukan koreksi turun Rp 500.000. Rina menekan Setujui → ditolak
> `422` dengan pesan "Pengaju tidak boleh menyetujui permohonannya sendiri." Petugas Dimas yang
> berwenang menyetujui → diterima, dan sisa piutang baru berubah saat itu.

> **`FR-FIN-044` — Nilai piutang belum berubah selama permohonan belum diputus**
> **Contoh:** koreksi Rp 500.000 masih berstatus diajukan. Sisa piutang tetap seperti semula.

> **`FR-FIN-045` — Pembalikan tidak menghapus riwayat**
> **Contoh:** tender yang sudah dialokasikan ke piutang dibatalkan Billing. Sistem membuat baris
> alokasi pembalik; piutang kembali berstatus belum lunas. Baris alokasi yang lama tetap
> terbaca.

> **`FR-FIN-046` — Piutang lunas tidak dapat dihapusbukukan**
> **Contoh:** piutang berstatus lunas diajukan penghapusan → ditolak `422`.

### EPIC FIN-07 — Utang supplier

**Digantikan `EPIC FIN-15` (AMENDMENT REVISI 4, 25 September 2026).** Audit `Keuangan.md`
menemukan bahwa "input faktur supplier" yang dibayangkan epic ini sesungguhnya bagian akhir dari
siklus Purchasing/AP penuh yang sebelumnya tidak diketahui cakupannya (`FIN-DEC-045`). Jalur
input manual yang epic ini rancang **tetap ada** sebagai fallback (`FIN-DES-040`), tetapi
desainnya sekarang tercakup di `EPIC FIN-15`, bukan berdiri sendiri di sini.

**Disposisi backend:** `MISSING / NEW` — **ditunda ke `POST-MVP`**, lihat bagian 8.

### EPIC FIN-08 — Utang jasa tenaga medis

**Diperbarui revisi 2, 20 September 2026.** Semula bernama "Utang dokter". Setelah `MF-DEC-002`
memperluas penerima jasa menjadi dokter **dan** tenaga kesehatan lain, dan `MF-DEC-008`
menggantikan `FinDoctorPayable` dengan `FinMedicalServicePayable`, epic ini berganti nama dan
cakupan.

**Disposisi backend:** `MISSING / NEW` dengan ketergantungan eksternal keras pada modul Medical
Fee (`FIN-CAP-021`) — **tetap ditunda ke `POST-MVP`**.

Ketergantungannya tidak berubah: `FinMedicalServicePayable` memakai `SourceMedicalServiceFeeId`
sebagai kunci, dan hasil jasa yang disetujui itu baru ada setelah modul Medical Fee dibangun.

### EPIC FIN-09 — Pembayaran keluar

**Disposisi backend:** `MISSING / NEW` — **ditunda ke `POST-MVP`**, karena tidak ada utang yang
dapat dibayar sebelum `EPIC FIN-07` atau `FIN-08` ada.

**Diperluas revisi 2, 20 September 2026.** Karena `MF-DEC-005` memutuskan Medical Fee
menyerahkan jasa **kotor**, epic ini kini juga mencakup potongan dan tambahan pada pembayaran
(`FIN-DES-026`, `FIN-DES-027`). Dua functional requirement ditambahkan:

> **`FR-FIN-050` — Uang yang keluar berbeda dari utang yang lunas**
> Sistem menyimpan dua angka terpisah: jumlah utang yang dilunasi, dan uang yang benar-benar
> ditransfer.
> **Contoh:** jasa dr. Andi (nama samaran) Rp 24.500.000; potongan PPh 21 Rp 1.225.000, kasbon
> Rp 3.000.000, iuran Rp 100.000; tambahan sitting fee Rp 500.000. Yang ditransfer
> Rp 20.675.000. Ketiga utang jasanya tetap berstatus **lunas penuh**.

> **`FR-FIN-051` — Potongan tidak menyisakan utang**
> Sisa utang jasa berkurang sebesar alokasinya, bukan sebesar uang yang ditransfer.
> **Contoh:** dari contoh di atas, sisa utang dr. Andi menjadi **nol**, bukan Rp 3.825.000.
> Bila sisanya bukan nol, sistem akan menganggap rumah sakit masih berutang padahal
> kewajibannya sudah selesai.

### EPIC FIN-10 — Setoran bank dan kas harian

**Tujuan.** Mengendalikan uang tunai dari laci kasir sampai rekening bank.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-060` — Setoran tidak boleh melebihi kas yang tersedia**
> **Contoh:** kasir menerima tunai Rp 15.000.000 hari itu; Treasury sudah menyetor
> Rp 10.000.000; ada selisih kurang Rp 200.000 yang sudah disahkan. Saldo tersedia
> Rp 4.800.000. Treasury memposting setoran Rp 5.000.000 → ditolak `422` dengan pesan "Nominal
> setoran melebihi kas yang tersedia. Saldo tersedia saat ini Rp 4.800.000."

> **`FR-FIN-061` — Setoran sebagian diperbolehkan**
> **Contoh:** dari saldo tersedia Rp 4.800.000, Treasury menyetor Rp 3.000.000 → diterima; saldo
> tersedia menjadi Rp 1.800.000.

> **`FR-FIN-062` — Saldo dihitung ulang saat posting, bukan saat layar dibuka**
> **Contoh:** dua petugas membuka layar setoran bersamaan, keduanya melihat saldo tersedia
> Rp 4.800.000. Petugas pertama memposting Rp 4.800.000 dan berhasil. Petugas kedua memposting
> Rp 4.800.000 → ditolak, karena saat posting saldo sudah nol. Saldo tidak pernah menjadi
> negatif.

> **`FR-FIN-063` — Kas kecil tidak memengaruhi kas kasir**
> **Contoh:** hari itu ada pencairan kas kecil Rp 500.000. Posisi kas harian kasir **tidak
> berubah sama sekali** — keduanya kolam terpisah.

> **`FR-FIN-064` — Penutupan hari menolak setoran yang belum diposting**
> **Contoh:** masih ada dua setoran berstatus draf. Treasury menutup kas → ditolak `422` dengan
> pesan menyebut jumlahnya.

> **`FR-FIN-065` — Angka yang sudah ditutup dibekukan**
> **Contoh:** kas 19 September sudah ditutup dengan saldo akhir Rp 2.000.000. Ada penerimaan
> terlambat tercatat untuk tanggal itu. Angka 19 September **tidak berubah**; penerimaan itu
> masuk ke 20 September dan terlihat sebagai selisih.

### EPIC FIN-11 — Kotak keluar kejadian Accounting

**Tujuan.** Memastikan tidak ada satu pun fakta keuangan yang hilang sebelum Accounting siap
menerima.
**Disposisi backend:** `MISSING / NEW`

> **`FR-FIN-070` — Fakta dan kejadiannya tersimpan bersama atau batal bersama**
> **Contoh:** penyimpanan piutang gagal di tengah jalan. Yang tersimpan: **nol** piutang dan
> **nol** baris kejadian. Tidak mungkin ada piutang tanpa kejadian, atau sebaliknya.

> **`FR-FIN-071` — Satu fakta menghasilkan satu kejadian**
> **Contoh:** piutang `AR-2026-09-00871` diakui. Yang terbentuk: satu baris kejadian
> `PENGAKUAN-PIUTANG`. Percobaan menulis kejadian kedua untuk transaksi, jenis, dan versi yang
> sama ditolak.

> **`FR-FIN-072` — Koreksi memakai versi baru**
> **Contoh:** piutang di atas dikoreksi. Kejadiannya dikirim dengan versi `2`. Bila dikirim
> dengan versi `1`, Accounting akan membacanya sebagai kiriman ulang dan koreksinya tidak akan
> pernah dijurnal.

> **`FR-FIN-073` — Data pasien tidak ikut ke Accounting**
> **Contoh:** piutang memuat tiga pasien. Payload kejadiannya tidak memuat satu pun nomor rekam
> medis, nama pasien, atau nomor kunjungan — hanya nomor transaksi Finance dan pengenal rantai.

> ~~**`FR-FIN-074` — Kejadian tertahan tidak terkirim**~~
> **DICABUT 25 September 2026** (`FIN-DEC-030` menggantikan `FIN-DEC-004`). Tidak ada lagi
> kejadian yang ditahan; yang membedakan penerimaan pra-final adalah **jenis kejadiannya**, bukan
> status pengirimannya. Penggantinya `FR-FIN-076` di bawah.

> **`FR-FIN-075` — Jasa medis tidak terbukukan dua kali**
> **Contoh:** tagihan memuat jasa medis dokter Rp 3.000.000. Kejadian `PENGAKUAN-PIUTANG`
> **tidak** memuat komponen `JASA_MEDIS`. Komponen itu hanya muncul lewat kejadian
> `PENGAKUAN-HUTANG-DOKTER` setelah fee-nya disetujui.

> **`FR-FIN-076` — Jenis kejadian penerimaan ditentukan status tagihan saat uang diterima**
> *(baru, `FIN-DEC-030`, `FIN-DES-034`)*
> **Contoh:** pasien membayar Rp 5.000.000 saat tagihan masih terbuka → kejadian
> `PENERIMAAN-UANG-MUKA`. Pasien lain membayar Rp 5.000.000 saat tagihannya sudah final →
> kejadian `PENERIMAAN-KASIR`. Keduanya langsung siap kirim. Bila penerimaan pertama kelak
> dibatalkan, pembalikannya `PEMBALIKAN-PENERIMAAN-UANG-MUKA` — **tetap begitu walaupun
> tagihannya sudah final saat pembalikan terjadi**, karena kode pembalikan mengikuti penerimaan
> aslinya.

> **`FR-FIN-077` — Uang titipan pasien tidak pernah terbukukan sebagai pendapatan**
> *(baru, `FIN-DEC-031`, `040`, `041`)*
> **Contoh:** pasien menitipkan deposit Rp 10.000.000, dipakai Rp 7.500.000 untuk tagihannya,
> sisa Rp 2.500.000 dikembalikan tunai. Tiga kejadian terbit dengan jenis berbeda:
> `PENERIMAAN-UANG-MUKA`, `PEMAKAIAN-UANG-MUKA-DEPOSIT`, dan `PENGEMBALIAN-UANG-MUKA`. Yang kedua
> mengurangi piutang tanpa menyentuh kas; yang ketiga mengeluarkan kas. Memakai satu jenis untuk
> keduanya membuat salah satunya pasti salah jurnal.

> **`FR-FIN-078` — Kelebihan bayar menjadi kewajiban ke pasien sejak diakui**
> *(baru, `FIN-DEC-042`)*
> **Contoh:** pasien membayar Rp 500.000 untuk tagihan Rp 450.000. Saat Billing mengakui
> kelebihan Rp 50.000, terbit kejadian `PENGAKUAN-KELEBIHAN-BAYAR` bernilai Rp 50.000 yang
> memindahkannya menjadi Uang Muka Pasien **tanpa menyentuh kas** — kasnya sudah didebit penuh
> saat penerimaan. Bila kelak dikembalikan, terbit `PENGEMBALIAN-UANG-MUKA`.

> **`FR-FIN-079` — Selisih kas shift hanya dikirim setelah disahkan**
> *(baru, `FIN-DEC-043`, `FIN-DES-036`)*
> **Contoh:** shift kasir ditutup dengan kas fisik Rp 30.000 lebih kecil dari catatan sistem.
> Selama selisih itu belum disahkan penyelia, **tidak ada** kejadian yang dikirim. Setelah
> disahkan, terbit `SELISIH-KAS-SHIFT` bernilai `-30.000` dengan tanggal pembukuan **tanggal
> shift**, bukan tanggal pengesahan. Shift yang ditutup tanpa selisih tidak menghasilkan kejadian
> apa pun.

> **`FR-FIN-080` — Saldo subledger dikirim dengan bentuk pesan yang sama**
> *(baru, `FIN-DEC-035`)*
> **Contoh:** saat Finance menutup November, terbit kejadian `SALDO-SUBLEDGER` bernilai
> Rp 425.000.000 untuk akun kontrol piutang, periode `2026-11`, tanggal cut-off 30 November.
> Nilainya **boleh nol atau negatif**. Pesan ini tidak pernah menjadi jurnal — Accounting hanya
> mencocokkannya dengan buku besar. Bila saldonya dinyatakan ulang, versinya naik menjadi `2`.

### EPIC FIN-14 — Uang muka, deposit, kelebihan bayar, dan selisih kas *(baru)*

**Tujuan.** Menutup gerbang cutover `G6` milik Accounting: memastikan uang titipan pasien,
kelebihan bayar, dan selisih kas kasir masuk ke buku besar dengan jenis kejadian yang benar,
tanpa Finance membuat satu pun tabel baru.

**Disposisi backend:** `OPEN DECISION` — tujuh kode kejadian barunya **menunggu ratifikasi
Accounting** (`FIN-OQ-017`). Seluruh bukti teknisnya sudah siap (`FIN-CAP-022`..`025`,
`FIN-DES-029`..`036`), dan hanya satu migration yang dibutuhkan, tetapi nama kode belum boleh
dianggap final sepihak.

**Functional requirement:** `FR-FIN-076` sampai `FR-FIN-080` di atas.

**Epic ini MUST NOT masuk gelombang pengiriman mana pun** sampai `FIN-OQ-017` tertutup. Yang
menahan hanya nama kodenya — bukan pemodelan data, bukan jalur datanya, dan bukan keputusan
bisnisnya.

### EPIC FIN-12 — Pengiriman ke Accounting

**Disposisi backend:** `OPEN DECISION` — endpoint penerima belum dibangun (`FIN-CAP-018`,
diverifikasi ulang belum ada pada `d6cdfaf9`) dan mekanisme autentikasi belum final
(`FIN-OQ-016`; tiga syarat organisasinya sudah ditetapkan `FIN-DEC-036`).

**Epic ini MUST NOT masuk gelombang pengiriman mana pun.**

### EPIC FIN-13 — Penyelarasan frontend kas kecil

**Disposisi backend:** `EXTEND` — **ditunda ke `POST-MVP`**, lihat bagian 8.

### EPIC FIN-15 — Purchasing dan siklus utang supplier penuh *(baru, AMENDMENT REVISI 4)*

**Tujuan.** Menutup rumpun `FIN-SC-008`: Purchase Order sampai Purchasing Invoice tercatat
sebagai utang supplier, lengkap dengan approval berjenjang, retur pembelian, dan laporan —
digantikan dari `EPIC FIN-07` yang semula hanya membayangkan input manual.

**Disposisi backend:** `MISSING / NEW` — **ditunda ke `POST-MVP`**, sama seperti pendahulunya.

**Gerbang dipersempit 25 September 2026 (`FIN-DEC-056`).** Semula `FIN-DEC-046` menuntut seluruh
epic ini menunggu ratifikasi Accounting atas `PPN-MASUKAN-PEMBELIAN` sebelum masuk
`/plan-module-delivery`. Owner meninjau ulang setelah desain arsitektur selesai dan
menyimpulkan: baris kejadian PPN Masukan sudah ditulis `PENDING` sejak Purchasing Invoice
disetujui (`FIN-DES-043`), dan HANYA worker pengirimannya yang tertahan (`FIN-VAL-122`) — pola
yang **identik** dengan `EPIC FIN-11` yang sudah berjalan penuh di `MVP-0`..`MVP-5` walau
endpoint penerima Accounting (`FIN-CAP-018`) sendiri belum ada. Alasan tambahan owner: Finance
adalah **titik asal (upstream)** bagi Accounting, sehingga kesiapan Finance **MUST NOT**
digantungkan pada kecepatan ratifikasi hilir.

**Akibatnya:** `EPIC FIN-15` — PO, Tanda Terima Barang, Tukar Faktur, Purchasing Invoice, Retur
Pembelian, Deposit Retur, approval berjenjang, dan seluruh laporan — **boleh** diteruskan penuh
ke `/plan-module-delivery` **tanpa** menunggu `FIN-OQ-020`. Yang **tetap** tertahan, sempit dan
eksplisit: **aktivasi worker pengiriman kejadian `PPN-MASUKAN-PEMBELIAN`** ke Accounting saja.

> **`FR-FIN-081` — Approval PO dan Purchasing Invoice berjenjang berdasarkan nominal**
> **Contoh:** PO senilai Rp 62.000.000 diajukan Petugas AP. Supervisor Finance mencoba
> menyetujui → ditolak; hanya Manajer Finance yang berhak karena di atas ambang Rp 50.000.000
> (`FIN-DEC-052`). PO senilai Rp 40.000.000 dapat disetujui Supervisor Finance.

> **`FR-FIN-082` — Tukar Faktur adalah checkpoint dokumen terpisah sebelum nilai final**
> **Contoh:** barang diterima 1 November (GR dicatat), dokumen faktur fisik dari supplier baru
> sampai 5 November (Tukar Faktur dicatat saat itu). Estimasi jatuh tempo dihitung otomatis dari
> TOP supplier (30 hari) terhitung sejak 5 November — **bukan** dari tanggal PO maupun tanggal
> barang diterima (`FIN-DEC-051`).

> **`FR-FIN-083` — Satu Tukar Faktur menghasilkan tepat satu Purchasing Invoice**
> **Contoh:** Purchasing Invoice sudah dibuat dari Tukar Faktur `TF-2026-09-00142`. Petugas
> mencoba membuat invoice kedua dari Tukar Faktur yang sama → ditolak, walau dua permintaan
> dikirim hampir bersamaan.

> **`FR-FIN-084` — Purchasing Invoice yang disetujui otomatis menjadi utang supplier**
> **Contoh:** Purchasing Invoice senilai barang Rp 10.000.000 + PPN 11% Rp 1.100.000 disetujui
> Manajer Finance. Seketika itu juga: `FinSupplierPayable` Rp 11.100.000 tercipta, Tukar Faktur
> sumbernya terkunci, dan satu baris kejadian akuntansi PPN Masukan Rp 1.100.000 tersimpan
> berstatus menunggu (belum terkirim — lihat `FR-FIN-087`).

> **`FR-FIN-085` — Retur pembelian menerbitkan kredit yang dapat dipakai lintas invoice**
> *(contoh diperbarui revisi 5, `FIN-DEC-057`)*
> **Contoh:** retur senilai Rp 2.000.000 atas Purchasing Invoice A menerbitkan Deposit Retur
> Rp 2.000.000. Saat petugas menyusun pembayaran untuk utang Purchasing Invoice B (supplier yang
> sama), ia memilih deposit itu sebagai sumber dana sebesar Rp 1.200.000. Utang B lunas penuh;
> uang yang ditransfer berkurang Rp 1.200.000; sisa deposit Rp 800.000 tetap tersedia untuk
> pembayaran berikutnya.

> **`FR-FIN-086` — Jalur input utang supplier manual tetap tersedia**
> **Contoh:** supplier lama yang belum diajak masuk alur PO tetap dapat dicatat utangnya secara
> manual seperti sebelumnya. `SourcePurchasingInvoiceId` baris itu kosong — bukan kegagalan,
> keadaan sah (`FIN-DES-040`).

> **`FR-FIN-087` — Kejadian PPN Masukan tidak terkirim sebelum ratifikasi**
> **Contoh:** Purchasing Invoice pertama rumpun ini disetujui. Baris kejadian
> `PPN-MASUKAN-PEMBELIAN` tersimpan di kotak keluar berstatus menunggu, **tidak** ikut terkirim
> oleh worker walau worker untuk kode lain sudah aktif — sampai Accounting meratifikasi
> (`evidence/06`, `FIN-OQ-020`).

> **`FR-FIN-088` — Laporan Purchasing/AP tidak punya tabel sendiri**
> **Contoh:** Rekap, Laporan Tukar Faktur, Laporan Jatuh Tempo, dan Rekonsiliasi Tagihan
> seluruhnya dihitung langsung dari `FinPurchaseOrder`, `FinInvoiceExchange`, dan
> `FinPurchasingInvoice` yang sudah ada — tidak ada satu pun tabel laporan baru (`FIN-DES-044`).
> **Aging AP tidak dibangun ulang** (`FIN-DEC-059`): layar dan endpoint aging utang supplier yang
> sudah berjalan tetap satu-satunya, dan otomatis memuat utang yang lahir dari Purchasing Invoice.

> **`FR-FIN-096` — Pembayaran boleh dilunasi sebagian atau seluruhnya dari Deposit Retur**
> *(baru, revisi 5, `FIN-DEC-057`, `061`)*
> **Contoh:** pembayaran Rp 10.000.000 memakai deposit Rp 2.500.000. Yang ditransfer
> Rp 7.500.000; kedua utang lunas penuh. Kejadian akuntansi yang terbit: pembayaran utang
> Rp 7.500.000 dan pemakaian deposit Rp 2.500.000 — **bukan** pembayaran utang Rp 10.000.000.
> Bila deposit menutup seluruh pembayaran, tidak ada nomor bukti transfer yang diminta.

> **`FR-FIN-097` — Deposit yang sedang dicadangkan tidak dapat dipakai dua kali**
> *(baru, revisi 5, `FIN-DES-046`)*
> **Contoh:** dua petugas menyusun dua pembayaran berbeda dan memilih deposit Rp 2.500.000 yang
> sama, masing-masing penuh. Yang kedua ditolak karena saldo sudah dicadangkan pembayaran
> pertama. Bila pembayaran pertama kemudian ditolak penyetuju, saldo deposit kembali dan dapat
> dipakai pembayaran lain.

> **`FR-FIN-098` — Retur pembelian tercatat di buku besar sejak dikonfirmasi**
> *(baru, revisi 5, `FIN-DEC-061`)*
> **Contoh:** retur Rp 2.500.000 dikonfirmasi. Satu kejadian `RETUR-PEMBELIAN` Rp 2.500.000
> tersimpan di kotak keluar, menunggu ratifikasi Accounting (`FIN-OQ-026`).

### EPIC FIN-16 — AR Invoice Agregat ke penjamin *(baru, AMENDMENT REVISI 4)*

**Tujuan.** Menutup rumpun `FIN-SC-009`: menggabungkan banyak piutang atas nama penjamin yang
sama menjadi satu dokumen tagihan resmi, tanpa mengubah peran `FinReceivable` sebagai satuan
piutang internal.

**Disposisi backend:** `MISSING / NEW`. Tidak bergantung modul lain — seluruh datanya diambil
dari `FinReceivable` yang sudah ada di dalam Finance sendiri.

> **`FR-FIN-089` — Batch hanya boleh berisi piutang penjamin yang sama**
> **Contoh:** petugas mencoba membuat satu batch berisi piutang PT Asuransi A dan PT Asuransi B
> sekaligus → ditolak. Batch dipisah menjadi dua.

> **`FR-FIN-090` — Piutang tidak boleh tergabung dua batch aktif sekaligus**
> **Contoh:** piutang `AR-2026-09-00871` sudah masuk Batch `BATCH-2026-09-001` yang masih
> `DRAFT`. Petugas mencoba memasukkannya ke batch lain → ditolak. Setelah batch pertama
> dibatalkan, piutang itu bebas digabung batch baru.

> **`FR-FIN-091` — Dokumen batch merujuk dokumen per-invoice yang sudah ada, bukan menyalinnya**
> **Contoh:** Batch berisi tiga `FinReceivable`. Dokumen gabungannya menampilkan tiga rincian
> baris, masing-masing diambil langsung dari layanan dokumen per-invoice Billing yang sudah
> berjalan (`BillingCompanyGuarantorInvoiceDocumentService`) — Finance tidak menyalin ulang
> nilainya ke tabel sendiri.

> **`FR-FIN-092` — Status batch mengikuti pelunasan anggotanya, bukan sumber kebenaran baru**
> **Contoh:** dari tiga piutang anggota batch, dua sudah lunas lewat alokasi penerimaan biasa.
> Status batch otomatis menjadi "sebagian lunas" — tanpa satu pun endpoint batch yang secara
> langsung mengubah nilai piutang.

### EPIC FIN-17 — Potongan sisi penerimaan piutang *(baru, AMENDMENT REVISI 4)*

**Tujuan.** Menutup rumpun `FIN-SC-010`: PPh 23 dan biaya admin bank yang mengurangi piutang
sebagai pembayaran non-tunai, arah berlawanan dari potongan sisi pembayaran (`EPIC FIN-09`).

**Disposisi backend:** `MISSING / NEW`. Tidak bergantung modul lain.

> **`FR-FIN-093` — Potongan mengurangi sisa piutang, kebalikan potongan pembayaran**
> **Contoh:** piutang penjamin Rp 10.000.000 diselesaikan dengan penerimaan tunai Rp 9.770.000
> ditambah potongan PPh 23 Rp 230.000. Sisa piutang menjadi **nol** — bukan Rp 230.000. Ini
> kebalikan tepat `FR-FIN-051`: di sana potongan tidak mengurangi utang yang dibayar; di sini
> potongan justru melunasi piutang.

> **`FR-FIN-094` — Pos lain-lain wajib menyebut alasan**
> **Contoh:** petugas mencatat potongan jenis "lain-lain" tanpa mengisi alasannya → ditolak.

> **`FR-FIN-095` — Potongan dicatat bersama alokasinya, dan dibetulkan lewat pembalikan alokasi**
> *(diperbarui revisi 5, `FIN-DES-048`, `049`, `FIN-DEC-062`)*
> **Contoh:** transfer penjamin Rp 9.745.000 untuk piutang Rp 10.000.000. Dalam **satu** langkah
> alokasi petugas mencatat uang Rp 9.745.000, PPh 23 Rp 230.000, dan biaya bank Rp 25.000 —
> piutang lunas. Tidak ada tombol "tambah potongan" sesudahnya. Bila PPh 23 ternyata keliru,
> alokasinya dibalik (potongannya ikut terbalik, piutang terbuka kembali) lalu dicatat ulang.
> Bila tender sumbernya dibatalkan Billing, pembalikan yang sama terjadi **otomatis**.

> **`FR-FIN-099` — Potongan tidak pernah tercatat sebagai uang masuk**
> *(baru, revisi 5, `FIN-DEC-058`, `062`)*
> **Contoh:** dari contoh di atas, kotak keluar memuat kejadian penerimaan Rp 9.745.000 dan dua
> kejadian `POTONGAN-PIUTANG-NON-TUNAI` (Rp 230.000 dan Rp 25.000) — **bukan** kejadian penerimaan
> Rp 10.000.000. Buku besar tidak mencatat kas Rp 255.000 yang tidak pernah diterima.

## 11. Model status yang diusulkan

Daftar lengkap beserta transisi sahnya ada di `contracts/state-transition-matrix.md`. Ringkasan
untuk entity MVP:

| Domain | Status | Invariant utama |
|---|---|---|
| Fakta masuk Billing | `NEW` → `CONSUMED` → `ACKNOWLEDGED`, atau `ERROR` | Satu kunci sumber hanya diolah satu kali |
| Piutang | `OUTSTANDING` → `PARTIAL` → `SETTLED`, atau `WRITTEN_OFF`, `CANCELLED` | Nilai asli selalu sama dengan sisa + terbayar + koreksi + dihapusbukukan; sisa tidak pernah negatif |
| Koreksi dan penghapusan | `REQUESTED` → `APPROVED` atau `REJECTED` | Penyetuju selalu berbeda dari pengaju; nilai berubah hanya saat disetujui |
| Penerimaan | `RECEIVED` → `ALLOCATED` → `RECONCILED`, atau `REVERSED` | Satu tender berhasil = satu penerimaan; nominal = teralokasi + belum teralokasi |
| Setoran bank | `DRAFT` → `POSTED` → `VERIFIED`, atau `CANCELLED` | Nominal tidak pernah melebihi kas tersedia saat posting |
| Kas harian | `OPEN` → `CLOSED` | Satu baris per tanggal; angka yang tertutup dibekukan |
| Kejadian Accounting | `PENDING` atau `HELD_FOR_FINALIZATION` → `SENT` → `ACKNOWLEDGED`, atau `HELD`, `FAILED` | Dua lapis kunci mencegah jurnal ganda |

## 12. Sasaran arsitektur

| Yang dipakai ulang | Yang diperluas | Yang baru |
|---|---|---|
| `BilArHandoff`, `BilApHandoff`, `BilHandoffAdjustment` sebagai sumber fakta | `BilArHandoff` bertambah dua kolom nullable untuk manfaat karyawan — **milik Billing**, `OPEN DECISION` | 24 tabel Finance baru, seluruhnya di `Areas/Corporate/FinanceManagement/` |
| `BilTender`, `BilSettlement`, `BilPaymentAllocation`, `BilCashierShift` sebagai rujukan baca | `BilCollectionHandoff` sebagai tabel baru **milik Billing** | Enam submodul baru, wajib didaftarkan registry lebih dulu |
| `MstSupplier` milik Administrator | — | Empat master Finance: bank, rekening, mata uang, kurs |
| Pola Petty Cash: `Guid RowVersion`, `Idempotency-Key`, transaksi `Serializable`, partial unique index | — | Kotak keluar kejadian dengan dua lapis kunci anti-dobel |
| Modul Accounting sebagai rujukan kode | — | — |

Rinciannya ada di `02-backend-architecture.md`, termasuk tabel kepemilikan data yang menjadi
dasar kolom "Yang baru".

## 13. Sasaran kemampuan API

Seluruh endpoint di bawah adalah bagian dari `contracts/api-contract.md` dan tidak melebihinya.

### Corporate / Finance Management / Receivable

Base URL: `api/v1/corporate/finance-management/receivables`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar piutang | `FinanceReceivable : Read` | `ReceivableQuery` | `ApiResponse<PagedResult<ReceivableResponse>>` | `EPIC FIN-03` | **Rencana (belum tersedia)** |
| `GET` | `/aging` | Umur piutang empat kelompok | `FinanceReceivable : Read` | `ReceivableAgingQuery` | `ApiResponse<ReceivableAgingResponse>` | `EPIC FIN-03` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/adjustments` | Ajukan koreksi | `FinanceReceivable : RequestAdjustment` | `CreateReceivableAdjustmentRequest` | `ApiResponse<ReceivableAdjustmentResponse>` | `EPIC FIN-06` | **Rencana (belum tersedia)** |
| `POST` | `/adjustments/{id:guid}/approve` | Setujui koreksi | `FinanceReceivable : ApproveAdjustment` | `ApproveRequest` | `ApiResponse<ReceivableAdjustmentResponse>` | `EPIC FIN-06` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/write-offs` | Ajukan penghapusan | `FinanceReceivable : RequestWriteOff` | `CreateWriteOffRequest` | `ApiResponse<ReceivableWriteOffResponse>` | `EPIC FIN-06` | **Rencana (belum tersedia)** |

### Corporate / Finance Management / Receipt

Base URL: `api/v1/corporate/finance-management/receipts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/register` | Buku penerimaan kasir | `FinanceReceipt : Read` | `ReceiptRegisterQuery` | `ApiResponse<PagedResult<ReceiptRegisterResponse>>` | `EPIC FIN-05` | **Rencana (belum tersedia)** |
| `GET` | `/shift-reconciliation` | Rekonsiliasi shift kasir | `FinanceReceipt : Read` | `ShiftReconciliationQuery` | `ApiResponse<ShiftReconciliationResponse>` | `EPIC FIN-05` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/allocations` | Alokasi ke piutang | `FinanceReceipt : Allocate` | `AllocateReceiptRequest` | `ApiResponse<ReceiptDetailResponse>` | `EPIC FIN-06` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/reverse` | Balik penerimaan | `FinanceReceipt : Reverse` | `ReverseReceiptRequest` | `ApiResponse<ReceiptResponse>` | `EPIC FIN-06` | **Rencana (belum tersedia)** |

### Corporate / Finance Management / Bank Deposit

Base URL: `api/v1/corporate/finance-management/bank-deposits`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/available-balance` | Saldo yang boleh disetor | `FinanceBankDeposit : Read` | `AvailableBalanceQuery` | `ApiResponse<AvailableCashBalanceResponse>` | `EPIC FIN-10` | **Rencana (belum tersedia)** |
| `POST` | `/{id:guid}/post` | Posting setoran | `FinanceBankDeposit : Post` | `PostBankDepositRequest` | `ApiResponse<BankDepositResponse>` | `EPIC FIN-10` | **Rencana (belum tersedia)** |

### Corporate / Finance Management / Accounting Event Monitor

Base URL: `api/v1/corporate/finance-management/accounting-events`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar kejadian beserta statusnya | `FinanceAccountingEvent : Read` | `AccountingEventQuery` | `ApiResponse<PagedResult<AccountingEventResponse>>` | `EPIC FIN-11` | **Rencana (belum tersedia)** |

Daftar lengkap seluruh grup ada di `contracts/api-contract.md`.

## 14. Matriks kewenangan

String permission ditulis persis seperti pada `contracts/permission-audit-matrix.md`.

| Tindakan | String yang dipakai | Peran yang diusulkan |
|---|---|---|
| Melihat piutang dan penerimaan | `[AccessPermission("FinanceReceivable", "Read")]`, `[AccessPermission("FinanceReceipt", "Read")]` | AR Staff, Supervisor, Treasury, Auditor |
| Mengalokasikan penerimaan | `[AccessPermission("FinanceReceipt", "Allocate")]` | AR Staff |
| Mengajukan koreksi | `[AccessPermission("FinanceReceivable", "RequestAdjustment")]` | AR Staff |
| Menyetujui koreksi | `[AccessPermission("FinanceReceivable", "ApproveAdjustment")]` | Supervisor |
| Mengajukan penghapusan | `[AccessPermission("FinanceReceivable", "RequestWriteOff")]` | AR Staff |
| Menyetujui penghapusan | `[AccessPermission("FinanceReceivable", "ApproveWriteOff")]` | Supervisor |
| Memposting setoran | `[AccessPermission("FinanceBankDeposit", "Post")]` | Treasury |
| Menutup kas harian | `[AccessPermission("FinanceDailyCash", "Close")]` | Treasury |
| Memantau kejadian Accounting | `[AccessPermission("FinanceAccountingEvent", "Read")]` | Supervisor, Accounting Staff, Auditor |

**Aturan penyusunan peran:** satu pengguna **MUST NOT** memegang `RequestAdjustment` dan
`ApproveAdjustment` sekaligus untuk Resource yang sama.

## 15. Batas integrasi dan billing

Yang modul ini **MUST NOT** buat sendiri:

| Yang tidak dibuat | Pemiliknya | Cara memakainya |
|---|---|---|
| Tagihan, perhitungan, tender, shift kasir | Billing | Dibaca lewat fakta handoff; Finance tidak pernah menulis |
| COA, jurnal, periode akuntansi, aturan posting | Accounting | Finance hanya mengirim kejadian; tidak pernah menyimpan nomor akun |
| Perhitungan dan persetujuan fee dokter | Medical Fee | Finance menerima hasil yang sudah disetujui |
| Master supplier | Administrator | Dirujuk lewat `SupplierId` |
| Identitas pasien, dokter, pegawai | Modul masing-masing | Dirujuk lewat Id |
| Aturan operasional kas kecil | Blueprint `billing-kasir` | `FIN-DEC-009` |

**Dampak pada tagihan pasien: nol.** Modul ini tidak pernah mengubah nilai tagihan, status
tagihan, maupun saldo shift kasir.

## 16. Guardrail regulasi

| Kewajiban | Wujudnya di modul ini |
|---|---|
| Kerahasiaan data pasien | `PatientId`, `EncounterId`, `BenefitOwnerId`, `DoctorId`, dan nomor rekening ditandai **Sensitif** pada kamus data; seluruhnya dilarang masuk log dan dilarang menyeberang ke Accounting |
| Jejak audit keuangan | Setiap perubahan nilai uang berupa baris baru, bukan pembaruan. Penghapusan bersifat penandaan; baris tidak pernah hilang |
| Pemisahan tugas | Pengaju dan penyetuju wajib berbeda orang, ditegakkan tiga lapis: hak akses terpisah, pemeriksaan service, dan check constraint database |
| Ketertelusuran | Setiap piutang dan penerimaan dapat ditelusuri ke tagihan Billing lewat pengenal rantai |
| Mata uang pelaporan | Hanya rupiah yang dikirim ke Accounting |

Modul ini **tidak** menyimpan rekam medis dan tidak mengambil keputusan klinis apa pun.

## 17. Kebutuhan non-fungsional

| ID | Kebutuhan | Wujudnya |
|---|---|---|
| `NFR-001` | Satu fakta bisnis tersimpan utuh atau tidak sama sekali | Transaksi mencakup fakta, saldo induknya, dan baris kejadiannya sekaligus |
| `NFR-002` | Dua petugas yang bekerja bersamaan tidak saling menimpa | `Guid RowVersion` beserta `ExpectedRowVersion`; balasan `409` bila basi |
| `NFR-003` | Perebutan saldo tidak menghasilkan angka negatif | Transaksi `Serializable` pada seluruh perintah yang menggerakkan uang |
| `NFR-004` | Menekan Simpan dua kali tidak membuat catatan ganda | `Idempotency-Key` wajib pada perintah uang |
| `NFR-005` | Koreksi tidak pernah menghapus riwayat | Pembalikan selalu berupa baris baru |
| `NFR-006` | Angka uang tidak kehilangan ketelitian | Seluruh kolom uang `decimal(18,2)`; tidak ada bilangan pecahan mengambang |
| `NFR-007` | Waktu tercatat beserta zonanya | Seluruh kolom waktu `timestamp with time zone` |
| `NFR-008` | Daftar dapat disaring dan dihalamankan | Seluruh endpoint daftar memakai `PagedResult<T>`, batas halaman 1–100 |
| `NFR-009` | Kegagalan integrasi terlihat, bukan hilang | Fakta gagal berstatus `ERROR` dengan pesannya; kejadian gagal punya riwayat percobaan |
| `NFR-010` | Data sensitif tidak bocor lewat log | `GET` tidak dicatat; payload log hanya pengenal, controller, action, dan status |

## 18. Skenario UAT

Setiap epic `MUST HAVE` punya sekurang-kurangnya satu skenario berhasil dan satu skenario gagal.

> **`UAT-01` — Data induk siap dipakai** (`EPIC FIN-01`, berhasil)
> **Kondisi awal:** modul baru dipasang, data induk kosong.
> **Langkah:** Admin menambahkan mata uang `IDR` sebagai dasar, satu bank, satu rekening
> `COLLECTION`, dan satu rekening `PAYMENT`.
> **Hasil:** keempatnya tersimpan; rekening `COLLECTION` muncul sebagai pilihan saat Treasury
> membuat setoran.

> **`UAT-02` — Nomor rekening ganda ditolak** (`EPIC FIN-01`, gagal)
> **Kondisi awal:** rekening `1234567890` di Bank Contoh sudah ada.
> **Langkah:** Admin menambahkan nomor yang sama di bank yang sama.
> **Hasil:** ditolak dengan pesan terbaca; jumlah rekening tetap satu.

> **`UAT-03` — Fakta piutang menjadi piutang** (`EPIC FIN-02`, `FIN-03`, berhasil)
> **Kondisi awal:** Billing memfinalisasi tagihan Rp 5.000.000; pasien sudah membayar
> Rp 1.500.000; tanggungan penjamin Rp 3.500.000.
> **Langkah:** petugas membuka layar fakta masuk dan menjalankan pengolahan.
> **Hasil:** terbentuk satu piutang Rp 3.500.000 berstatus belum lunas, dengan rincian pasien
> dan nomor tagihannya. Fakta berstatus sudah diolah.

> **`UAT-04` — Fakta yang sama dikirim dua kali** (`EPIC FIN-02`, gagal)
> **Kondisi awal:** fakta pada `UAT-03` sudah diolah.
> **Langkah:** fakta dengan kunci sumber yang sama dikirim lagi.
> **Hasil:** ditolak; jumlah piutang tetap satu. Tidak ada piutang Rp 7.000.000.

> **`UAT-05` — Pasien bayar lunas tidak melahirkan piutang** (`EPIC FIN-05`, berhasil)
> **Kondisi awal:** tagihan Rp 500.000, dibayar lunas tunai di kasir.
> **Langkah:** fakta penerimaannya diolah Finance.
> **Hasil:** satu penerimaan Rp 500.000 tercatat lengkap dengan nomor kwitansi dan shift.
> Jumlah piutang yang terbentuk: **nol**.

> **`UAT-06` — Tender yang sama dikirim dua kali** (`EPIC FIN-05`, gagal)
> **Kondisi awal:** penerimaan pada `UAT-05` sudah tercatat.
> **Langkah:** fakta dengan nomor tender yang sama dikirim lagi.
> **Hasil:** ditolak; tetap satu penerimaan Rp 500.000.

> **`UAT-07` — Bayar sebelum tagihan final** (`EPIC FIN-05`, `FIN-11`, berhasil)
> **Kondisi awal:** tagihan masih terbuka; pasien membayar Rp 1.000.000.
> **Langkah:** fakta penerimaannya diolah; kemudian Billing memfinalisasi tagihan.
> **Hasil:** penerimaan langsung terlihat sejak awal. Kejadiannya berstatus tertahan, lalu
> berubah menjadi siap kirim setelah tagihan final.

> **`UAT-08` — Penjamin melunasi piutang** (`EPIC FIN-06`, berhasil)
> **Kondisi awal:** piutang Rp 3.500.000 dari `UAT-03`.
> **Langkah:** petugas mencatat penerimaan dari penjamin Rp 3.500.000 dan mengalokasikannya ke
> piutang itu.
> **Hasil:** sisa piutang nol, status lunas. Penerimaan teralokasi penuh.

> **`UAT-09` — Alokasi melebihi sisa piutang** (`EPIC FIN-06`, gagal)
> **Kondisi awal:** sisa piutang Rp 2.000.000.
> **Langkah:** petugas mengalokasikan Rp 3.000.000.
> **Hasil:** ditolak dengan pesan menyebut sisa sebenarnya. Sisa piutang tidak berubah.

> **`UAT-10` — Pengaju menyetujui permohonannya sendiri** (`EPIC FIN-06`, gagal)
> **Kondisi awal:** Petugas Rina mengajukan koreksi turun Rp 500.000.
> **Langkah:** Rina menekan Setujui.
> **Hasil:** ditolak dengan pesan "Pengaju tidak boleh menyetujui permohonannya sendiri." Nilai
> piutang tidak berubah.

> **`UAT-11` — Orang kedua menyetujui koreksi** (`EPIC FIN-06`, berhasil)
> **Kondisi awal:** koreksi pada `UAT-10` masih menunggu.
> **Langkah:** Petugas Dimas yang berwenang menekan Setujui.
> **Hasil:** koreksi disetujui; sisa piutang berkurang Rp 500.000 saat itu juga, bukan sebelumnya.

> **`UAT-12` — Tender dibatalkan setelah piutang lunas** (`EPIC FIN-06`, berhasil)
> **Kondisi awal:** piutang sudah lunas oleh penerimaan Rp 3.500.000.
> **Langkah:** Billing membatalkan tender penerimaan itu.
> **Hasil:** sistem membuat baris pembalik; piutang otomatis kembali belum lunas dengan sisa
> Rp 3.500.000. Baris alokasi lama tetap terbaca di riwayat.

> **`UAT-13` — Setoran melebihi kas tersedia** (`EPIC FIN-10`, gagal)
> **Kondisi awal:** kas tersedia Rp 4.800.000.
> **Langkah:** Treasury memposting setoran Rp 5.000.000.
> **Hasil:** ditolak dengan pesan menyebut saldo tersedia Rp 4.800.000. Tidak ada setoran
> tersimpan.

> **`UAT-14` — Dua petugas menyetor bersamaan** (`EPIC FIN-10`, gagal)
> **Kondisi awal:** kas tersedia Rp 4.800.000; dua petugas membuka layar setoran bersamaan dan
> keduanya melihat angka itu.
> **Langkah:** keduanya memposting Rp 4.800.000 pada waktu hampir bersamaan.
> **Hasil:** satu berhasil, satu ditolak. Saldo kas tidak pernah negatif.

> **`UAT-15` — Menutup kas harian** (`EPIC FIN-10`, berhasil)
> **Kondisi awal:** seluruh setoran hari itu sudah diposting.
> **Langkah:** Treasury menutup kas.
> **Hasil:** saldo akhir tersimpan dan dibekukan. Saldo awal hari berikutnya sama dengan saldo
> akhir hari ini.

> **`UAT-16` — Kas kecil tidak mengganggu kas kasir** (`EPIC FIN-10`, berhasil)
> **Kondisi awal:** ada pencairan kas kecil Rp 500.000 hari itu.
> **Langkah:** Treasury membuka posisi kas harian.
> **Hasil:** angka kas kasir tidak terpengaruh sama sekali oleh pencairan itu.

> **`UAT-17` — Setiap fakta menulis kejadian** (`EPIC FIN-11`, berhasil)
> **Kondisi awal:** piutang dari `UAT-03` baru terbentuk.
> **Langkah:** petugas membuka layar pemantauan kejadian.
> **Hasil:** ada tepat satu kejadian pengakuan piutang untuk transaksi itu, dengan nilai yang
> sama dengan piutangnya.

> **`UAT-18` — Kejadian kedua untuk fakta yang sama ditolak** (`EPIC FIN-11`, gagal)
> **Kondisi awal:** kejadian pada `UAT-17` sudah ada.
> **Langkah:** sistem mencoba menulis kejadian kedua untuk transaksi, jenis, dan versi yang sama.
> **Hasil:** ditolak. Ini yang mencegah satu piutang menjadi dua jurnal.

> **`UAT-19` — Data pasien tidak ikut ke Accounting** (`EPIC FIN-11`, berhasil)
> **Kondisi awal:** piutang memuat tiga pasien.
> **Langkah:** petugas membuka isi pesan kejadiannya.
> **Hasil:** tidak ada nama pasien, nomor rekam medis, maupun nomor kunjungan di dalamnya.

> **`UAT-20` — Membuktikan tidak ada dobel-hitung** (`EPIC FIN-05`, berhasil)
> **Kondisi awal:** tagihan Rp 5.000.000; dibayar Rp 1.500.000 di kasir; piutang penjamin
> Rp 3.500.000.
> **Langkah:** auditor membuka ringkasan tagihan itu di Finance.
> **Hasil:** terbaca penerimaan Rp 1.500.000 dan piutang Rp 3.500.000, berjumlah tepat
> Rp 5.000.000. Tidak ada piutang Rp 5.000.000 yang menghitung ulang uang yang sudah dibayar.

## 19. Definition of Done

Setiap butir dijawab "ya" atau "belum", beserta buktinya.

| Butir | Bukti |
|---|---|
| Satu tagihan berpenjamin dapat berjalan dari pasien membayar sampai piutang lunas | `UAT-03`, `UAT-08` |
| Jumlah yang sudah dibayar tidak pernah menjadi piutang | `UAT-05`, `UAT-20` |
| Fakta dari Billing yang sama tidak melahirkan catatan ganda | `UAT-04`, `UAT-06` |
| Kegagalan pengolahan fakta terlihat dan dapat diulang | `FR-FIN-011`, `FR-FIN-012` |
| Koreksi dan penghapusan tidak dapat disetujui pengajunya sendiri | `UAT-10`, `UAT-11` |
| Nilai piutang tidak berubah selama permohonan belum diputus | `FR-FIN-044` |
| Pembalikan tidak menghapus riwayat, dan piutang terbuka kembali otomatis | `UAT-12` |
| Setoran bank tidak mungkin melebihi kas yang benar-benar ada | `UAT-13`, `UAT-14` |
| Kas kecil tidak memengaruhi posisi kas kasir | `UAT-16` |
| Angka kas yang sudah ditutup tidak berubah | `FR-FIN-065` |
| Setiap fakta keuangan menulis tepat satu kejadian di kotak keluar | `UAT-17`, `UAT-18` |
| Data pasien tidak pernah masuk pesan ke Accounting | `UAT-19` |
| Jasa medis tidak terbukukan dua kali | `FR-FIN-075` |
| Seluruh tabel master MVP sudah terisi | Rencana data master awal pada `02-backend-architecture.md` bagian 8 |
| Tidak ada layar Finance yang memiliki COA, jurnal, atau periode akuntansi | Tabel kepemilikan data pada `02-backend-architecture.md` bagian 1.2 |
| Enam submodul baru sudah terdaftar di registry kepemilikan modul | `FIN-DES-002` |

## 20. Urutan pengiriman dan pertanyaan terbuka

### 20.1 Gelombang pengiriman

| Gelombang | Isi | Syarat mulai |
|---|---|---|
| `MVP-0` | `EPIC FIN-01` — data induk, enam submodul terdaftar, migration master | Blueprint disetujui dan registry diperbarui |
| `MVP-1` | `EPIC FIN-02` dan `EPIC FIN-03` — pintu masuk fakta Billing dan buku piutang | `MVP-0` selesai |
| `MVP-2` | `EPIC FIN-05` — penerimaan dan pembagian bayar-vs-piutang | `MVP-1` selesai **dan** `BilCollectionHandoff` tersedia dari tim Billing |
| `MVP-3` | `EPIC FIN-06` — alokasi, koreksi, penghapusan | `MVP-2` selesai |
| `MVP-4` | `EPIC FIN-10` — setoran bank dan kas harian | `MVP-2` selesai |
| `MVP-5` | `EPIC FIN-11` — kotak keluar kejadian | Dapat berjalan paralel sejak `MVP-1`, tetapi **selesai** setelah `MVP-4` agar seluruh jenis kejadian tercakup |
| `POST-MVP` | `EPIC FIN-15` (menggantikan `FIN-07`), `FIN-09` — Purchasing/AP dan pembayaran | Setelah MVP; **tidak lagi** menunggu ratifikasi `PPN-MASUKAN-PEMBELIAN` (`FIN-DEC-056` mempersempit `FIN-OQ-020`, 25 September 2026) — hanya aktivasi worker pengirimannya yang tertahan, dapat direncanakan terpisah setelah epic ini berjalan |
| `POST-MVP` | `EPIC FIN-08` — utang dokter | **Menunggu modul Medical Fee dibangun** (`FIN-CAP-021`) |
| `POST-MVP` | `EPIC FIN-13` — penyelarasan frontend kas kecil | Kapan saja; tidak mengunci apa pun |
| `POST-MVP` | `EPIC FIN-16` — AR Invoice Agregat *(baru)* | Setelah MVP; tidak menunggu pihak luar — dapat dipercepat bila owner memintanya lebih awal karena datanya sepenuhnya internal Finance |
| `POST-MVP` | `EPIC FIN-17` — Potongan sisi penerimaan AR *(baru)* | Setelah MVP; tidak menunggu pihak luar |

**Tidak masuk gelombang mana pun:** `EPIC FIN-04` (piutang manfaat karyawan),
`EPIC FIN-12` (pengiriman ke Accounting), dan `EPIC FIN-14` (uang muka, deposit, kelebihan
bayar, selisih kas). Keempatnya berstatus `OPEN DECISION`.

**`EPIC FIN-15`, `FIN-16`, `FIN-17` ditambahkan AMENDMENT REVISI 4 (25 September 2026)** sebagai
`POST-MVP`, bukan `OPEN DECISION` — keputusan bisnisnya sudah lengkap dan `approved`
(`FIN-DEC-045`..`055`). **Tidak satu pun dari ketiganya punya gerbang yang menahan masuk
`/plan-module-delivery`** — gerbang `FIN-OQ-020` yang semula menahan `EPIC FIN-15` sudah
dipersempit `FIN-DEC-056` (25 September 2026) menjadi hanya menahan aktivasi worker pengiriman
`PPN-MASUKAN-PEMBELIAN`, bukan epic-nya.

~~`MVP-2` adalah satu-satunya gelombang yang bergantung pada tim lain.~~ **Diperbarui
25 September 2026:** `BilCollectionHandoff` **sudah tersedia** dan sudah dikonsumsi Finance
(`FIN-CAP-007`, `FIN-CAP-025`), sehingga syarat luar `MVP-2` sudah terpenuhi. Yang tersisa
hanya verifikasi bahwa bentuk kolomnya cocok dengan yang diminta bagian 2.1
`contracts/integration-contract.md` — bukan lagi menunggu tim lain membangunnya.

### 20.2 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Siapa yang menjawab | Dampak bila belum dijawab | Memblokir |
|---|---|---|:---:|
| ~~Apakah owner menyetujui `FIN-DES-001`..`024`?~~ | Yasmin | — | **TERJAWAB 20 September 2026** — disetujui seluruhnya |
| ~~Apakah cakupan MVP pada bagian 7 dan 8 disetujui owner?~~ | Yasmin | — | **TERJAWAB 20 September 2026** — cakupan dan urutan gelombang dikunci apa adanya |
| ~~Apakah owner Billing menyetujui bentuk `BilCollectionHandoff` sesuai `FIN-DEC-005`?~~ | Billing Owner | — | **TERJAWAB 22 September 2026** — tabelnya dibangun (`BKC-DES-037`) dan sudah dikonsumsi `FinanceBillingIntakeService`; diverifikasi impact scan 25 September 2026 (`FIN-CAP-007`) |
| Apakah owner Billing dan HR menyetujui perluasan `BilArHandoff` untuk manfaat karyawan? | Billing Owner + HR Owner | `EPIC FIN-04` tetap `OPEN DECISION` | Tidak — epic-nya sudah dikeluarkan dari seluruh gelombang |
| ~~Berapa ambang nominal jenjang persetujuan pembayaran AP?~~ (`FIN-OQ-010`) | Yasmin | — | **TERJAWAB 25 September 2026** — Rp 50.000.000, dipakai seragam untuk approval pembayaran (`EPIC FIN-09`) **dan** approval PO/Purchasing Invoice (`FIN-DEC-052`) |
| ~~Apakah Accounting menyetujui nama field saldo subledger? (`FIN-OQ-011`)~~ | Rizki (Accounting) | — | **TERJAWAB 24-25 September 2026** — Accounting menetapkan bentuknya, Finance menerima (`FIN-DEC-035`) |
| ~~Apakah Accounting meratifikasi katalog 17 jenis kejadian?~~ | Rizki (Accounting) | — | **TERJAWAB 24 September 2026** — ketujuh belas kode diratifikasi apa adanya (`ACC-DEC-083`, `FIN-DEC-039`) |
| **Apakah Accounting meratifikasi TUJUH kode kejadian baru?** (`FIN-OQ-017`) | Rizki (Accounting) | `EPIC FIN-14` tetap `OPEN DECISION`; gerbang cutover `G6` tidak tuntas; perubahan `FIN-DEC-030` tidak dapat dieksekusi di source | **Ya, untuk `EPIC FIN-14` dan implementasi `FIN-DEC-030`** — epic-nya sudah dikeluarkan dari seluruh gelombang, jadi tidak memblokir `MVP-0`..`MVP-5` |
| Apakah pengesahan selisih kas shift punya batas waktu sebelum tutup buku? | Rizki (Accounting) + owner Billing | Selisih yang disahkan setelah periodenya ditutup tidak dapat dijurnalkan ke periode yang benar | Tidak — perlu kesepakatan operasional, bukan keputusan desain |
| Bagaimana lawan jurnal refund `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN`? (`FIN-OQ-018`) | Yasmin (Finance) | Refund kategori itu tidak diterbitkan sebagai kejadian apa pun | Tidak — sengaja di luar cakupan `EPIC FIN-14` |
| Kapan endpoint penerima Accounting dibangun? | Rizki (Accounting) | `EPIC FIN-12` tetap `OPEN DECISION` | Tidak — sudah dikeluarkan dari gelombang |
| Kapan modul Medical Fee dibangun? (`FIN-CAP-021`) | Owner Medical Fee | `EPIC FIN-08` tidak dapat dimulai | Tidak — sudah `POST-MVP` |
| Apakah Accounting meratifikasi kode `PPN-MASUKAN-PEMBELIAN`? (`FIN-OQ-020`) | Rizki (Accounting) | Worker pengiriman kode ini tetap dimatikan sampai dijawab | **Tidak** — `FIN-DEC-056` (25 September 2026) mempersempit dampaknya murni ke aktivasi worker. `EPIC FIN-15` sendiri sudah boleh diteruskan `/plan-module-delivery` tanpa menunggu jawaban ini |
| Apakah Accounting meratifikasi kode ke-26 s.d. 29 — potongan AR, pembaliknya, retur, pemakaian deposit? (`FIN-OQ-026`) | Rizki (Accounting) | Worker pengiriman keempat kode itu tetap dimatikan. **Surat belum dikirim** | **Tidak** — pola `FIN-DEC-056`; `EPIC FIN-15`/`FIN-17` tetap boleh dibangun |

**Keadaan pada 20 September 2026 sesudah approval owner:** kedua blocker tingkat dokumen sudah
tercabut. Yang tersisa hanya satu, dan ia memblokir **satu gelombang saja**:

- `MVP-0` dan `MVP-1` — **siap diteruskan ke `/plan-module-delivery`.** Tidak ada blocker.
- `MVP-2` — menunggu konfirmasi owner Billing atas `BilCollectionHandoff`.
- `MVP-3` — mengikuti `MVP-2`.
- `MVP-4` — bergantung pada `MVP-2` hanya untuk angka penerimaan tunai; dapat direncanakan
  bersamaan dengan `MVP-1`.
- `MVP-5` — dapat berjalan paralel sejak `MVP-1`.

Paket permintaan ke owner Billing sudah dikirim lewat
`evidence/02-permintaan-kontrak-untuk-owner-billing.md`.

**Keadaan diperbarui 25 September 2026 (AMENDMENT REVISI 3):**

- `MVP-2` dan `MVP-3` **tidak lagi tertahan tim lain** — `BilCollectionHandoff` sudah tersedia
  dan sudah dikonsumsi (`FIN-CAP-007`, `FIN-CAP-025`). Keduanya kini setara `MVP-0`/`MVP-1`
  dari sisi ketergantungan luar.
- `EPIC FIN-14` **baru** ditambahkan dan berstatus `OPEN DECISION` — di luar seluruh gelombang,
  menunggu ratifikasi tujuh kode kejadian oleh Accounting (`FIN-OQ-017`).
- `FR-FIN-034` diperbarui dan `FR-FIN-074` dicabut mengikuti `FIN-DEC-030`. Implementasi
  perubahan itu **menyentuh source yang sudah berjalan**, dan tertahan `FIN-OQ-017` yang sama.

**Status penerusan:** dokumen ini **boleh** diteruskan ke `/plan-module-delivery` untuk
`MVP-0` sampai `MVP-5`. `EPIC FIN-04`, `EPIC FIN-12`, dan `EPIC FIN-14` **MUST NOT** masuk
perencanaan pengiriman sampai keputusan yang menahannya turun.

**Ditambahkan AMENDMENT REVISI 4 (25 September 2026):**

- `EPIC FIN-15`, `FIN-16`, `FIN-17` (Purchasing/AP, AR Invoice Agregat, Potongan AR) ditambahkan
  berstatus `POST-MVP`, **bukan** `OPEN DECISION` — keputusan bisnisnya sudah `approved` penuh
  (`FIN-DEC-045`..`055`) dan rancangan teknisnya sudah lengkap
  (`02-backend-architecture.md` AMENDMENT REVISI 4).
- ~~`EPIC FIN-15` MUST NOT diteruskan `/plan-module-delivery` sampai `FIN-OQ-020` turun.~~
  **Dipersempit `FIN-DEC-056`:** `EPIC FIN-15` **boleh** diteruskan `/plan-module-delivery`; yang
  tetap menunggu `FIN-OQ-020` hanya aktivasi worker pengiriman kode `PPN-MASUKAN-PEMBELIAN`.
- `EPIC FIN-16` dan `EPIC FIN-17` **boleh** diteruskan `/plan-module-delivery` tanpa gerbang
  tambahan — keduanya murni internal Finance.
- Bagian ini (epic, FR, dan perubahan bagian 8 dan 20) **disetujui dan dikunci Yasmin
  25 September 2026** sebagai `FIN-MVP-1.3`, bersama `FIN-DES-037`..`044`.

---

**Status dokumen:** `MVP-0`..`MVP-5` dan AMENDMENT REVISI 4 `approved` dan `locked` oleh Yasmin.
Approval dicatat apa adanya dari pernyataan owner; skill tidak menetapkannya sendiri.

---

# AMENDMENT REVISI 6 — `FIN-MVP-1.5` (`draft`, 28 September 2026)

| Field | Nilai |
|---|---|
| Contract version | `FIN-MVP-1.5` — **`draft`, belum dikunci owner** |
| `last_changed_in` | `FIN-MVP-1.5` — 28 September 2026: `EPIC FIN-14` dan `EPIC FIN-12` diperbarui; `FR-FIN-100`..`107` baru; bagian 20.2 diperbarui |
| Diturunkan dari | `FIN-DEC-063`..`071`; `02-backend-architecture.md` AMENDMENT REVISI 6 (`FIN-DES-051`..`058`); `contracts/integration-contract.md` bagian 5.10 |
| Entity/status/permission/endpoint baru | **Nol** yang lahir di sini. Satu kolom (`FinSupplierReturn.PPNAmount`) sudah tercatat `02-backend-architecture.md` `E.9` dan `erd/data-dictionary.md` C.8 lebih dulu |

## 21. Apa yang berubah pada rilis karena ratifikasi Accounting

Ratifikasi owner Accounting (`evidence/14`) **tidak menambah kemampuan baru** bagi pengguna. Ia
mengubah dua hal yang menentukan kapan sebuah kemampuan boleh dinyatakan selesai: nama kode
kejadian, dan daftar keadaan yang sengaja tidak diterbitkan sebagai kejadian.

| Epic | Perubahan status | Alasan |
|---|---|---|
| `EPIC FIN-14` (uang muka, deposit, kelebihan bayar, selisih kas) | **Tetap `OPEN DECISION`, tetapi sebabnya berganti** — bukan lagi `FIN-OQ-017` (sudah tertutup), melainkan `FIN-OQ-027`, `030`, `031`, `032`, `034` | Ketujuh kode aslinya sudah diratifikasi; yang terbuka sekarang kode-kode **baru** yang lahir dari pemecahan dan dari dua temuan source (penanda shift, gap pembalikan tender) |
| `EPIC FIN-12` (pengiriman ke Accounting) | **Satu penghalang tertutup** — endpoint penerima Accounting **sudah ada** pada `cba60cb0` (`FIN-CAP-018` `stale`). Tetap `OPEN DECISION` karena `FIN-OQ-016` (kredensial akun layanan) belum turun | Gerbang `G1` sisi keberadaan endpoint tidak lagi menahan; UAT-nya milik Accounting |
| `EPIC FIN-15` (Purchasing/AP) | Tetap seperti REVISI 4-5. **Satu kolom baru** dan **satu kejadian baru** masuk cakupannya (`FR-FIN-102`, `103`) | Porsi PPN retur (`FIN-DEC-068`) |
| `EPIC FIN-17` (Potongan AR) | Tetap seperti REVISI 5, dengan **cakupan menyempit**: jenis potongan "lain-lain" dikeluarkan | `FIN-VAL-137`; tidak ada akun debit yang sah untuk jenis itu |

`EPIC FIN-14` dan `EPIC FIN-12` **MUST NOT** masuk gelombang pengiriman mana pun selama masih
`OPEN DECISION`. Gelombang `MVP-0`..`MVP-5` tidak berubah oleh amendment ini.

## 22. Functional requirement baru

Seluruhnya dapat diuji, dan seluruhnya menurunkan dari arsitektur/kontrak yang sudah berdiri.

| ID | Functional requirement | Disposisi | Bukti uji |
|---|---|---|---|
| `FR-FIN-100` | Setiap kejadian yang ditulis Finance memakai nama dari katalog resmi; kelima alias `AR_*`/`AP_*` tidak dapat lagi ditulis karena konstantanya dihapus | `EXTEND` — lima titik tulis pada kode yang sudah berjalan | `acceptance-test-matrix.md` D.1 |
| `FR-FIN-101` | Pesan kejadian yang tidak punya rincian komponen tidak memuat properti komponen sama sekali | `EXTEND` — satu method pada kode yang sudah berjalan | D.2 |
| `FR-FIN-102` | Retur pembelian dapat mencatat porsi PPN terpisah dari nilai pokoknya | `MISSING / NEW` — satu kolom, satu migration | D.5 |
| `FR-FIN-103` | Kredit retur yang lahir dari retur bernilai pokok + PPN, dan porsi PPN-nya terbit sebagai kejadian tersendiri | `EXTEND` — satu service yang sudah berjalan | D.5 |
| `FR-FIN-104` | Potongan piutang dicatat sebagai PPh 23 **atau** biaya administrasi bank, masing-masing dengan kejadian sendiri; jenis lain-lain ditolak dengan pesan yang menyebut jalan keluarnya | `MISSING / NEW` — `BE-FIN-040` | D.4 |
| `FR-FIN-105` | Setiap shift kasir yang tertutup final menerbitkan tepat satu penanda tertutup, termasuk shift yang kasnya pas; shift yang dibuka kembali menerbitkan penanda pembalik | `MISSING / NEW` — bergantung `FIN-OQ-030`/`032` | D.3 |
| `FR-FIN-106` | Selisih kas yang disahkan menerbitkan tepat satu kejadian per siklus tutup, walaupun pengesahannya melewati tahap tindak lanjut | `MISSING / NEW` — bergantung `FIN-OQ-030` | D.3 |
| `FR-FIN-107` | Fakta Billing yang tidak dapat diterbitkan sebagai kejadian — refund yang perlakuan akuntansinya belum ditetapkan, dan pembalikan tender top-up deposit tanpa mutasi pembalik — tercatat sebagai kegagalan yang terbaca petugas beserta sebabnya, bukan dilewati diam-diam | `MISSING / NEW` — bergantung `FIN-OQ-031`/`034` | D.6 |

## 23. Skenario UAT tambahan

Setiap butir memuat jalur berhasil **dan** jalur gagal, sesuai kontrak dokumen ini.

| # | Skenario | Jalur berhasil | Jalur gagal |
|---:|---|---|---|
| 1 | Kasir menutup shift yang kasnya **pas** | Shift tertutup; penanda tertutup terbit; Accounting dapat menutup bulan | Bila penanda tidak terbit, tutup bulan tertahan tanpa sebab yang terlihat — inilah skenario yang **MUST** diuji lebih dulu, karena inilah yang paling mudah terlewat |
| 2 | Kasir menutup shift dengan selisih Rp 30.000, supervisor menyatakan perlu tindak lanjut, dua hari kemudian diselesaikan | Tepat **satu** kejadian selisih terbit, bertanggal shift; penanda tertutup terbit sesudah selesai | Bila dua kejadian terbit, buku besar mencatat selisih dua kali lipat. Uji **MUST** membuktikan jumlahnya satu |
| 3 | Penjamin membayar piutang dipotong PPh 23 dan biaya bank | Piutang lunas penuh; tiga kejadian terbit dengan kode yang benar | Petugas memilih jenis potongan "lain-lain": ditolak dengan pesan yang menyebut jalan keluarnya, dan **seluruh** alokasi ditolak — tidak ada piutang yang berkurang tanpa kejadian |
| 4 | Petugas mencatat retur obat yang membawa PPN | Kredit retur bernilai pokok + PPN; dua kejadian terbit dengan nilai terpisah | PPN diisi negatif: ditolak sebelum retur tersimpan |
| 5 | Pasien dikembalikan uang dari kredit biaya administrasi rawat jalan | — | Tidak ada kejadian yang terbit; baris kegagalan muncul di layar pemantauan beserta sebabnya, dan tombol "ulangi" **tidak** ditawarkan karena mengulang tidak akan pernah berhasil |
| 6 | Kartu pasien ditarik kembali penerbit sesudah uang mukanya dipakai melunasi tagihan | — | Baris kegagalan muncul beserta sebabnya; Finance **tidak** menulis apa pun ke tabel Billing. Perbaikannya menunggu owner Billing |

## 24. Definition of Done tambahan

| # | Butir | Dijawab dengan |
|---:|---|---|
| 1 | Apakah seluruh kejadian yang ditulis memakai nama katalog, dan kelima alias sudah dihapus? | Pencarian kode: nol kemunculan konstanta alias; nol `EventTypeCode` di luar katalog |
| 2 | Apakah pesan tanpa komponen sudah tidak memuat properti komponen? | Satu uji unit atas `PayloadJson` |
| 3 | Apakah shift yang kasnya pas menerbitkan penanda tertutup? | Uji integrasi skenario UAT nomor 1 |
| 4 | Apakah satu shift tidak pernah menerbitkan dua kejadian selisih? | Uji integrasi skenario UAT nomor 2, termasuk jalur tindak lanjut |
| 5 | Apakah kedua keadaan yang sengaja tidak diterbitkan terlihat di layar pemantauan beserta sebabnya? | Uji integrasi skenario UAT nomor 5 dan 6 |
| 6 | Apakah kolom `PPNAmount` sudah ada dan kredit retur sudah mencakupnya? | Migration terpasang + uji integrasi skenario UAT nomor 4 |
| 7 | Apakah setiap kode pada katalog final sudah terdaftar sebagai jenis kejadian di sisi Accounting? | Konfirmasi tertulis dari owner Accounting — **di luar kendali Finance**, dan MUST dipastikan sebelum worker diaktifkan |

## 25. Pertanyaan terbuka sebelum development lock — pembaruan

Menggantikan baris yang bersesuaian pada bagian 20.2.

| Pertanyaan | Pemilik | Bila belum terjawab | Memblokir? |
|---|---|---|---|
| ~~Apakah Accounting meratifikasi tujuh kode kejadian baru? (`FIN-OQ-017`)~~ | Rizki | **TERTUTUP** 28 September 2026 | — |
| ~~Apakah Accounting meratifikasi `PPN-MASUKAN-PEMBELIAN`? (`FIN-OQ-020`)~~ | Rizki | **TERTUTUP** 28 September 2026 | — |
| ~~Kapan endpoint penerima Accounting dibangun?~~ | Rizki | **TERTUTUP** — sudah ada pada `cba60cb0` | — |
| Ratifikasi kode `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` (`FIN-OQ-027`) | Rizki | Worker kode itu tidak diaktifkan | Tidak — dan pemicunya sendiri masih tertahan `FIN-OQ-034` |
| Ratifikasi empat kode potongan piutang (`FIN-OQ-028`) | Rizki | Worker keempat kode tidak diaktifkan | Tidak — `BE-FIN-040` tetap boleh dibangun |
| Ratifikasi `PPN-MASUKAN-RETUR-PEMBELIAN` (`FIN-OQ-029`) | Rizki | Worker retur ber-PPN tidak diaktifkan | Tidak |
| Ratifikasi kedua kode penanda shift **dan** konfirmasi bahwa `Amount = 0` diterima (`FIN-OQ-030`, `032`) | Rizki | Penegakan `ACC-DEC-065` tidak dapat dijalankan | **Ya, untuk `FR-FIN-105`** — bila nilai nol tidak diterima, bentuk penandanya MUST dirancang ulang, jadi membangunnya lebih dulu berisiko dibongkar |
| Akun debit refund `REFERRED_OUTPATIENT_ADMIN` (`FIN-OQ-031`) | Billing Owner + Rizki | Refund kategori itu tercatat gagal, tidak terjurnal | Tidak — jalur `ERROR` sudah dirancang sebagai keadaan sah sementara |
| Kode potongan AR untuk jenis lain-lain (`FIN-OQ-033`) | Rizki | Jenis "lain-lain" tetap ditolak | Tidak |
| **Perbaikan gap pembalikan tender top-up deposit (`FIN-OQ-034`)** | **Billing Owner** | Saldo deposit dapat kelebihan catat tanpa jejak; kode 37 tidak pernah punya baris untuk dikirim | **Ya, untuk kelengkapan `EPIC FIN-14`** — bukan untuk gelombang `MVP-0`..`MVP-5` |
| Kredensial akun layanan (`FIN-OQ-016`) | Platform + Accounting | Worker pengiriman tidak dapat diaktifkan | **Ya, untuk `EPIC FIN-12`** |

**Status dokumen amendment ini:** `draft`. `FIN-MVP-1.5` **belum** dikunci owner, dan karena
bagian 25 memuat dua pertanyaan bertanda memblokir, bagian AMENDMENT REVISI 6 **MUST NOT**
diteruskan ke `/plan-module-delivery` sampai keduanya turun. Bagian dokumen yang sudah `locked`
sebelumnya tidak terpengaruh.

---

# AMENDMENT REVISI 7 — `FIN-MVP-1.6` (`draft`, 28 September 2026)

| Field | Nilai |
|---|---|
| Contract version | `FIN-MVP-1.6` — **`draft`** |
| `last_changed_in` | `FIN-MVP-1.6` — 28 September 2026: `FR-FIN-105` gerbangnya dipindah; `FR-FIN-108`..`110` baru; bagian 25 diperbarui |
| Diturunkan dari | `FIN-DEC-072`..`076`; `02-backend-architecture.md` AMENDMENT REVISI 7 (`FIN-DES-059`, `060`) |
| Entity/endpoint baru | **Nol.** Kelima endpoint daftar Purchasing **sudah** tercatat `contracts/api-contract.md` `B.1`-`B.5` sejak revisi 4 |

## 26. Apa yang berubah pada rilis

`FIN-DES-051`..`058` **disetujui owner** 28 September 2026 ("Saya approve"). Tiga koreksi yang
sebelumnya menunggu pengakuan kini tertutup (`FIN-DEC-072`..`074`), sehingga bagian AMENDMENT
REVISI 6 tidak lagi menyimpan asumsi yang belum diakui.

Yang **belum** selesai bukan lagi soal keputusan bisnis, melainkan tiga hal yang bergantung pihak
lain atau pada pekerjaan yang belum dijadwalkan:

| Epic | Status | Perubahan dari revisi 6 |
|---|---|---|
| `EPIC FIN-14` | Tetap `OPEN DECISION` | Sebabnya menyempit: `FIN-OQ-027`, `030`, `031`, `032`, `034`, dan `035`. Ketiga koreksi asumsi sudah tidak menjadi sebab lagi |
| `EPIC FIN-15` (Purchasing/AP) | Tetap seperti revisi 4-6 | **Satu celah implementasi dinyatakan eksplisit:** kelima `GET /` berpaging sudah dikontrak tetapi belum dibangun (`FR-FIN-109`) |
| `EPIC FIN-16` (Batch Tagihan AR) | Tetap `POST-MVP` | Butir menu "Tagihan Gabungan Penjamin" **MUST NOT** didaftarkan sebelum entity-nya ada (`FIN-CAP-032`, masih nol baris) |

## 27. Functional requirement baru dan yang gerbangnya berubah

| ID | Functional requirement | Disposisi | Bukti uji |
|---|---|---|---|
| `FR-FIN-105` | *(diperbarui)* Penanda shift tertutup terbit untuk shift `CLOSED` maupun `REVIEWED`; shift yang dibuka kembali menerbitkan penanda pembalik. **Gerbangnya berpindah** dari `FIN-OQ-030`/`032` menjadi **`FIN-OQ-035`** — baris outbox tetap ditulis, hanya worker pengirimannya yang tertahan | `MISSING / NEW` | `acceptance-test-matrix.md` D.3 |
| `FR-FIN-108` | Butir menu Purchasing mengikuti `FIN-DEC-060`: submenu "Pembelian" berlabel Indonesia, "Faktur Pembelian", dan butir flat "Tagihan Gabungan Penjamin" | `EXTEND` — frontend, murni relabel/restrukturisasi | `E.1` di bawah |
| `FR-FIN-109` | Kelima daftar berpaging Purchasing (`PO`, Tanda Terima Barang, Tukar Faktur, Faktur Pembelian, Retur) dapat dibuka petugas dengan penyaringan sesuai kontrak | `MISSING / NEW` — **kontraknya sudah ada**, kodenya belum | `E.1` di bawah |
| `FR-FIN-110` | Butir menu yang terlihat petugas tidak pernah mengarah ke layar yang menolaknya di endpoint | `OPEN DECISION` — menunggu `FIN-OQ-036` | `E.1` di bawah |

## 28. Skenario UAT tambahan

| # | Skenario | Jalur berhasil | Jalur gagal |
|---:|---|---|---|
| 1 | Petugas membuka daftar Purchase Order dari menu | Daftar tampil berpaging dengan penyaringan supplier/status/tanggal | Sebelum `FR-FIN-109` selesai: butir menu **MUST NOT** didaftarkan. Menu yang mengarah ke layar kosong dihitung **gagal**, bukan "menyusul" |
| 2 | Supervisor menutup shift, lalu Accounting menutup bulan | Penanda terbit dan tersimpan `PENDING`; sesudah `FIN-OQ-035` dijawab, terkirim dan tutup bulan berjalan | Selama `FIN-OQ-035` belum dijawab: baris menumpuk `PENDING` dan **tidak** ditandai `FAILED`. Worker yang mencoba mengirimnya lalu menandai `FAILED` dihitung gagal |
| 3 | Petugas ber-hak akses AP terbatas membuka menu Pembelian | Butir yang terlihat hanya yang benar-benar dapat dibuka | Petugas melihat butir lalu ditolak endpoint — inilah yang `FIN-OQ-036` harus mencegah |

## 29. Definition of Done tambahan

| # | Butir | Dijawab dengan |
|---:|---|---|
| 1 | Apakah label menu Purchasing sudah Bahasa Indonesia dan berada di submenu "Pembelian"? | Tangkapan layar menu + `menu-items.jsx` |
| 2 | Apakah kelima `GET /` berpaging sudah ada dan dipakai layar? | Uji integrasi + pemanggilan nyata dari frontend |
| 3 | Apakah butir menu hanya tampil bagi pengguna yang endpoint-nya benar-benar mengizinkan? | Keputusan `FIN-OQ-036` diterapkan + uji dengan dua peran berbeda |
| 4 | Apakah baris penanda shift menumpuk `PENDING` tanpa ditandai `FAILED` selama gerbang tertutup? | Uji integrasi worker dengan gerbang aktif |

## 30. Pertanyaan terbuka — pembaruan

Menggantikan baris yang bersesuaian pada bagian 25.

| Pertanyaan | Pemilik | Bila belum terjawab | Memblokir? |
|---|---|---|---|
| ~~Apakah kotak masuk Accounting menerima `Amount = 0`?~~ | Rizki | **TERJAWAB 28 September 2026 — TIDAK.** Dibaca langsung dari source; kedua jalur menolak | — |
| **Permintaan perluasan validasi `Amount = 0`, atau pengaktifan jalur pesan saldo (`FIN-OQ-035`)** | Rizki (Accounting) | Worker penanda shift tidak diaktifkan; baris tetap `PENDING` | **Ya, untuk aktivasi `FR-FIN-105`** — tidak memblokir pembangunannya |
| Ratifikasi `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` (`FIN-OQ-032`) | Rizki | Worker kode itu tidak diaktifkan | Tidak |
| **Resource hak akses butir menu Purchasing (`FIN-OQ-036`)** | Yasmin + Security Owner | Petugas dapat melihat butir menu yang endpoint-nya menolaknya | **Ya, untuk `FR-FIN-110`** — tidak memblokir `FR-FIN-108`/`109` |
| Perbaikan gap pembalikan tender top-up deposit (`FIN-OQ-034`) | **Billing Owner** | Kode 37 tidak pernah punya baris untuk dikirim | Ya, untuk kelengkapan `EPIC FIN-14` |
| Akun debit refund `REFERRED_OUTPATIENT_ADMIN` (`FIN-OQ-031`) | Billing + Rizki | Refund kategori itu tercatat `ERROR`, tidak terjurnal | Tidak |
| Kredensial akun layanan (`FIN-OQ-016`) | Platform + Accounting | Worker pengiriman tidak dapat diaktifkan | **Ya, untuk `EPIC FIN-12`** |

**Status dokumen amendment ini:** `draft`. Berbeda dari revisi 6, bagian AMENDMENT REVISI 7 **boleh**
diteruskan ke `/plan-module-delivery` untuk `FR-FIN-108` dan `FR-FIN-109` — keduanya tidak menunggu
pihak luar dan kontraknya sudah ada. `FR-FIN-105` boleh **dibangun** tetapi worker-nya digerbang;
`FR-FIN-110` **MUST NOT** masuk gelombang sampai `FIN-OQ-036` turun.

---

# AMENDMENT REVISI 13 — `FIN-MVP-1.7` (`draft`, 1 Oktober 2026)

Diturunkan dari `FIN-DEC-094`..`FIN-DEC-098` dan `FIN-DES-070`..`FIN-DES-073`.
Seluruh entity, status, hak akses, dan endpoint yang disebut di bawah **sudah** tercatat pada
`02-backend-architecture.md` AMENDMENT REVISI 13, `erd/data-dictionary.md`, dan `contracts/`.
Dokumen ini menurunkan, tidak menciptakan.

## 31. Apa yang berubah pada rilis

| Hal | Sebelum | Sesudah amendment ini |
|---|---|---|
| Bentuk navigasi Keuangan | Submenu "Pembelian" beserta beberapa kemampuan yang dikonsolidasikan ke satu layar (`FIN-DEC-060`) | Dua grup datar "Transaksi A/R" dan "Transaksi A/P" mengikuti sistem produksi V1 yang sudah lolos UAT (`FIN-DEC-094`) |
| Jawaban penjamin atas tagihan | Tidak terlacak di sistem | Terlacak sebagai sumbu kedua pada Batch Tagihan AR (`FIN-DEC-097`) |
| Selisih nominal yang tidak disetujui penjamin | — | Tampil sebagai pekerjaan yang menunggu write-off manual, **tidak** mengurangi piutang sendiri (`FIN-DES-071`) |
| Ayat Silang | Tercatat sebagai gap terbuka sejak audit awal | **Ditutup** — dilayani alokasi penerimaan yang sudah ada (`FIN-DEC-096`) |

**Yang tidak berubah:** seluruh aturan bisnis, alur persetujuan, dan endpoint yang sudah berjalan.
Pemecahan layar menambah jalan masuk, **tidak** memindahkan alur pencatatan mana pun.

## 32. `EPIC FIN-18` — Pelacakan klaim penjamin dan penyelarasan navigasi ke V1

| Kemampuan `MUST HAVE` | ID kemampuan asal | Disposisi backend |
|---|---|---|
| Petugas AR melacak jawaban penjamin atas tagihan gabungan | Baru — tidak ada di `01-existing-capability-map.md` maupun V1 yang berfungsi | **EXTEND** — tujuh kolom pada `FinReceivableInvoiceBatch`, tiga endpoint aksi |
| Petugas AR melihat selisih yang belum dihapus dari buku | Turunan dari kemampuan di atas | **EXISTING / REUSE** — dihitung pada response, nol penyimpanan baru |
| Petugas AR membuka daftar penghapusan piutang lintas piutang | `FIN-CAP` write-off (`BE-FIN-018`) | **MISSING / NEW** — satu endpoint baca |
| Petugas AR membuka daftar alokasi penerimaan yang dibalik | `FIN-CAP` alokasi (`BE-FIN-016`..`018`) | **MISSING / NEW** — satu endpoint baca |
| Seluruh layar Transaksi A/R dan A/P terjangkau dari sidebar sesuai bentuk V1 | `FIN-DEC-094` | **EXISTING / REUSE** — nol endpoint baru untuk sebelas layar hasil pemecahan |
| Ayat Silang | `FIN-DEC-096` | **LEGACY REFERENCE** — dilayani alokasi penerimaan; nol pekerjaan backend |

### Functional requirement

| ID | Requirement | Dapat diuji lewat |
|---|---|---|
| `FR-FIN-111` | Saat batch tagihan diterbitkan, sistem menandai klaimnya sebagai sudah diajukan ke penjamin tanpa tindakan tambahan petugas | `state-transition-matrix.md` `D.1` baris pertama |
| `FR-FIN-112` | Petugas AR dapat menandai berkas klaim sudah diterima dan dinyatakan lengkap oleh penjamin | `FIN-VAL-147`, `FIN-VAL-152` |
| `FR-FIN-113` | Petugas AR dapat mencatat nominal yang disetujui penjamin, termasuk nol bila klaim ditolak penuh | `FIN-VAL-148`..`150` |
| `FR-FIN-114` | Nominal yang disetujui lebih kecil dari tagihan wajib disertai alasan | `FIN-VAL-151` |
| `FR-FIN-115` | Selisih antara tagihan dan nominal yang disetujui ditampilkan dari backend, dan **tidak** mengurangi sisa piutang sampai petugas menghapusnya lewat jalur write-off yang sudah ada | `FIN-DES-071`; UAT 33.2 |
| `FR-FIN-116` | Status klaim dan status pelunasan ditampilkan berdampingan dan bergerak sendiri-sendiri | `FIN-DES-070`; UAT 33.3 |
| `FR-FIN-117` | Petugas AR dapat menutup klaim, dan klaim yang sudah ditutup tidak dapat diubah lagi | `FIN-VAL-152` |
| `FR-FIN-118` | Perubahan status klaim oleh dua petugas bersamaan ditolak pada petugas kedua, bukan saling menimpa | `FIN-VAL-153` |
| `FR-FIN-119` | Seluruh butir menu pada peta `03-frontend-architecture.md` bagian 17.2 terjangkau dari sidebar dan membuka layar yang benar | UAT 33.5 |
| `FR-FIN-120` | Layar pandangan tersaring mengirim saringan bawaannya ke backend, bukan menyaring di klien | Review kode; paginasi benar pada data lebih dari satu halaman |

## 33. Skenario UAT

| # | Jalur | Skenario | Hasil yang diharapkan |
|---|---|---|---|
| 33.1 | **Berhasil** | Terbitkan batch, tandai diverifikasi, catat persetujuan penuh, tutup klaim | Keempat perpindahan tersimpan beserta tanda waktunya; selisih nol |
| 33.2 | **Berhasil** | Penjamin menyetujui Rp 118,5 juta dari tagihan Rp 120 juta disertai alasan | Selisih Rp 1,5 juta tampil sebagai pekerjaan menunggu; **sisa piutang anggota tidak berubah sama sekali** sampai write-off disetujui |
| 33.3 | **Berhasil** | Batch berstatus klaim "Disetujui" menerima pembayaran sebagian | Status pelunasan berpindah ke "Dibayar Sebagian" oleh sistem; status klaim **tetap** "Disetujui" |
| 33.4 | **Gagal** | Aksi klaim dijalankan pada batch yang masih draft | Ditolak beserta pesan bahwa tagihan belum diterbitkan; nol perubahan tersimpan |
| 33.5 | **Berhasil** | Seluruh butir Transaksi A/R dan A/P dibuka satu per satu dari sidebar | Setiap butir membuka layar yang benar; nol butir menuju rute yang tidak ada; nol butir tersembunyi bagi peran yang berhak |
| 33.6 | **Gagal** | Petugas tanpa hak mengelola batch membuka Manajemen Klaim | Ketiga tombol aksi tidak tampil; pemanggilan langsung endpoint ditolak |
| 33.7 | **Gagal** | Nominal disetujui diisi melebihi total tagihan | Ditolak; nilai lama tidak tertimpa |

## 34. Definition of Done tambahan

| Butir | Dijawab "ya" bila |
|---|---|
| Migration kolom klaim dibuat **dan** dijalankan atas izin eksplisit pemilik repository | Ada laporan task yang mencatat keduanya terpisah |
| Nol penulis baru terhadap `OutstandingAmount` | Review kode membuktikan aksi klaim tidak memanggil service piutang |
| Nol resource dan nol action hak akses baru | Diff atribut `[AccessAction]` kosong untuk amendment ini |
| Seluruh butir menu bagian 17.2 terdaftar di `menu-items.jsx` | Peta menu dan berkas menu dapat diperiksa silang baris per baris |
| Saringan bawaan tiap layar tersaring dikirim ke backend | Review kode; nol `.filter()` atas hasil response untuk saringan bawaan |
| `FIN-OQ-040` sudah terjawab **atau** butir "Umur Piutang (A/R Aging)" sengaja belum dibuat dan dicatat sebagai sisa pekerjaan | Roadmap menyebut statusnya apa adanya, bukan didiamkan |

## 35. Urutan pengiriman

| Gelombang | Isi | Alasan urutan |
|---|---|---|
| `MVP-13A` | Menu dan layar yang **nol pekerjaan backend**: sebelas layar pandangan tersaring, Penerima Pesanan, Ayat Silang, serta penyusunan ulang kedua grup menu | Tidak bergantung pada migration mana pun; memberi hasil terlihat paling cepat |
| `MVP-13B` | Dua endpoint baca baru (`write-offs`, `reversed-allocations`) beserta kedua layarnya | Bergantung pada backend, tidak bergantung pada migration |
| `MVP-13C` | Kolom klaim, migration, tiga endpoint aksi, dan layar Manajemen Klaim | Satu-satunya yang menyentuh skema; dikerjakan terakhir supaya gelombang sebelumnya tidak tertahan izin migration |
| `MVP-13A` | Butir "Umur Piutang — Kasir" beserta saringan segmen pada `GET /receivables/aging` | `FIN-OQ-040` sudah terjawab; segmen Kasir tidak menuntut sumber piutang baru |
| **Di luar gelombang** | Butir "Umur Piutang — Parkir" dan "— Tenant" | Tertahan `FIN-OQ-043`. **MUST NOT** masuk gelombang mana pun sampai kepemilikan modul dan aturan bisnis sewa diputuskan |

`EPIC FIN-18` **tidak** berstatus `OPEN DECISION` — seluruh keputusan bisnisnya sudah turun
(`FIN-DEC-094`..`098`). Satu pertanyaan terbuka (`FIN-OQ-040`) memblokir **satu butir menu saja**
dan sudah dikeluarkan ke `POST-MVP`, sehingga tidak menahan gelombang mana pun.

## 36. Pertanyaan terbuka sebelum development lock — pembaruan

| ID | Memblokir | Keterangan |
|---|---|---|
| ~~`FIN-OQ-040`~~ | — | **CLOSED 1 Oktober 2026** — isi grupnya: Kasir, Parkir, Tenant |
| `FIN-OQ-043` | **Dua butir menu saja** (Umur Piutang Parkir dan Tenant) | Penagihan sewa parkir dan tenant adalah sumber piutang yang **belum ada sama sekali** di sistem governed, dan V1 tidak punya aturan bisnis yang bisa dirujuk (layarnya data contoh). Butuh `/grill-me` tersendiri sebelum dirancang. Tidak menahan `EPIC FIN-18` |
| ~~`FIN-OQ-041`~~ | — | **CLOSED 1 Oktober 2026** oleh `FIN-DEC-107` — keempat pasang butir adalah layar berbeda, seluruhnya dipertahankan |
| ~~`FIN-OQ-042`~~ | — | **CLOSED 1 Oktober 2026** oleh `FIN-DEC-108` — `PayerClaimReference` dipertahankan sebagai kolom opsional |
| `FIN-OQ-039` | **Tidak untuk amendment ini** | Perluasan registry resource tanpa endpoint; amendment ini sengaja dirancang nol resource baru supaya tidak bergantung padanya (`FIN-DES-072`) |

---

# AMENDMENT REVISI 13 (lanjutan) — `FIN-MVP-1.8` (`draft`, 1 Oktober 2026)

Diturunkan dari `FIN-DEC-099`..`FIN-DEC-104` dan `FIN-DES-074`..`FIN-DES-077`.
Seluruh entity, status, hak akses, dan endpoint yang disebut sudah tercatat pada
`02-backend-architecture.md` bagian `K`, `erd/data-dictionary.md`, dan `contracts/`.

## 37. `EPIC FIN-19` — Piutang sewa non-pasien (Parkir dan Tenant)

**Batas MVP.** Mulai: petugas AR mencatat satu tagihan sewa untuk satu periode. Selesai: tagihan itu
terbaca pada laporan umur piutang sewa, dan dapat dilunasi, dihapus, atau dibatalkan.
**Di luar batas:** pencatatan uang sewa sebagai kas masuk, dan penerbitan kejadian akuntansi atas
pendapatan sewa — kas masuk dicabut (`FIN-DEC-109`), kejadian akuntansi tertahan `FIN-OQ-044(b)`.

| Kemampuan `MUST HAVE` | ID kemampuan asal | Disposisi backend |
|---|---|---|
| Mencatat tagihan sewa parkir/tenant per periode | Baru — tidak ada di `01-existing-capability-map.md`; V1 hanya punya layar berisi data contoh | **MISSING / NEW** — dua tabel, satu controller, satu service |
| Mencatat pelunasan dari penyewa | Baru | **MISSING / NEW** |
| Mencatat denda keterlambatan | Baru | **MISSING / NEW** — kolom nominal, bukan perhitungan |
| Menghapus piutang sewa yang tidak tertagih | Baru | **MISSING / NEW** — satu aksi, tanpa jenjang (`FIN-DEC-103`) |
| Melihat umur piutang sewa per kategori | Baru | **MISSING / NEW** endpoint; **EXISTING / REUSE** untuk definisi kelompok umurnya |

### Functional requirement

| ID | Requirement | Dapat diuji lewat |
|---|---|---|
| `FR-FIN-121` | Petugas AR dapat mencatat tagihan sewa berkategori Parkir atau Tenant untuk satu periode, lengkap dengan penyewa, objek sewa, jatuh tempo, dan nominal | `FIN-VAL-154`..`157`; UAT 38.1 |
| `FR-FIN-122` | Setiap periode dicatat sebagai tagihan tersendiri; sistem **tidak** menerbitkan tagihan otomatis dan **tidak** menyimpan kontrak sewa | UAT 38.2; review skema — nol tabel master kontrak |
| `FR-FIN-123` | Petugas AR dapat mencatat denda keterlambatan sebagai nominal, dan sistem **tidak pernah** menghitungnya sendiri | UAT 38.3 |
| `FR-FIN-124` | Petugas AR dapat mencatat pelunasan sebagian maupun penuh, dan membetulkan pelunasan keliru lewat pencatatan bernilai minus | `FIN-VAL-161`, `162`; UAT 38.4 |
| `FR-FIN-125` | Petugas AR dapat menghapus piutang sewa dalam satu aksi tanpa persetujuan siapa pun, dengan alasan yang wajib diisi | `FIN-VAL-158`; UAT 38.5 |
| `FR-FIN-126` | Tagihan yang sudah menerima pembayaran tidak dapat dikoreksi maupun dibatalkan | `FIN-VAL-159`, `160`; UAT 38.6 |
| `FR-FIN-127` | Umur piutang sewa ditampilkan per kategori memakai kelompok umur yang sama persis dengan umur piutang pasien, tetapi angkanya terpisah | UAT 38.7 |
| `FR-FIN-128` | Pencatatan piutang sewa **tidak menambah satu baris pun** pada piutang pasien, dan **tidak** menerbitkan kejadian akuntansi | UAT 38.8; review kode |

## 38. Skenario UAT

| # | Jalur | Skenario | Hasil yang diharapkan |
|---|---|---|---|
| 38.1 | **Berhasil** | Catat tagihan sewa Tenant untuk unit Lt.1 A-01, periode satu bulan | Tagihan tersimpan berstatus Belum Dibayar, bernomor, dan muncul pada daftar |
| 38.2 | **Berhasil** | Catat tagihan periode berikutnya untuk penyewa yang sama | Tersimpan sebagai baris baru yang berdiri sendiri; nol kontrak terbentuk |
| 38.3 | **Berhasil** | Tambahkan denda pada tagihan yang lewat jatuh tempo | Sisa tagihan bertambah persis sebesar nominal yang diketik; nol perhitungan otomatis |
| 38.4 | **Berhasil** | Catat pelunasan sebagian, lalu pelunasan minus untuk membetulkan kekeliruan | Sisa tagihan bergerak sesuai; kedua baris pelunasan tetap terbaca di riwayat |
| 38.5 | **Berhasil** | Hapus piutang sewa yang tidak tertagih disertai alasan | Status menjadi Dihapus **seketika**, tanpa antrean persetujuan |
| 38.6 | **Gagal** | Batalkan tagihan yang sudah menerima pembayaran | Ditolak; petugas diarahkan memakai pelunasan minus |
| 38.7 | **Berhasil** | Buka umur piutang Parkir dan Tenant | Kelompok umurnya sama persis dengan umur piutang pasien; angkanya terpisah dan tidak bercampur |
| 38.8 | **Berhasil — pemeriksaan batas** | Sesudah mencatat tagihan dan pelunasan sewa, buka kas harian, setoran bank, dan pemantauan kejadian | Sisa tagihan sewa berkurang, **tetapi** uangnya tidak muncul di ketiganya. Perilaku ini **dirancang**, dan menjadi bukti bahwa `FIN-OQ-044` perlu diputuskan sebelum dipakai pada data sungguhan |
| 38.9 | **Gagal** | Hapus piutang tanpa mengisi alasan | Ditolak; status tidak berubah |

## 39. Definition of Done tambahan

| Butir | Dijawab "ya" bila |
|---|---|
| Dua tabel baru dibuat lewat migration, dan migration dijalankan atas izin eksplisit pemilik | Laporan task mencatat keduanya terpisah |
| Nol baris bertambah pada `FinReceivable` akibat kapabilitas ini | Review kode: service ini tidak pernah memanggil `FinanceReceivableService` |
| Definisi kelompok umur dipakai ulang, bukan disalin | Review kode: memakai `ReceivableAgingBuckets` yang sudah ada |
| Layar menyatakan terang bahwa pelunasan sewa belum tercatat sebagai kas masuk | Terbaca pada layar, bukan hanya pada dokumen |
| Konfirmasi hapus/batal menyebut ketiadaan persetujuan | Terbaca pada layar |
| Kapabilitas dinyatakan dipakai terbatas sampai `FIN-OQ-044(b)` dijawab (`FIN-DEC-110`) | Tercatat apa adanya pada roadmap, bukan didiamkan |

## 40. Urutan pengiriman

| Gelombang | Isi | Alasan urutan |
|---|---|---|
| `MVP-13D` | Dua tabel, migration, controller, service, dan ketiga layar (umur piutang Parkir/Tenant, daftar tagihan sewa, rincian) | Berdiri sendiri penuh — tidak bergantung pada gelombang `MVP-13A`..`13C` maupun sebaliknya |
| `POST-MVP` | Penyambungan pelunasan sewa ke kotak keluar Accounting (kejadian akuntansi) | Tertahan `FIN-OQ-044(b)`; menuntut ratifikasi kode kejadian oleh Accounting. Penyambungan ke kas harian dan setoran bank **dicabut** (`FIN-DEC-109`) |

`EPIC FIN-19` **tidak** berstatus `OPEN DECISION` — seluruh keputusan bisnisnya sudah turun
(`FIN-DEC-099`..`104`). `FIN-OQ-044` menahan **kelengkapan akuntansinya**, bukan pembangunan
kapabilitasnya, sehingga `MVP-13D` boleh berjalan.

## 41. Pertanyaan terbuka — pembaruan

| ID | Memblokir | Keterangan |
|---|---|---|
| `FIN-OQ-044` | **Hanya bagian (b)** — kelengkapan akuntansi `EPIC FIN-19`, bukan pembangunannya | Dijawab 1 Oktober 2026: (a) pelunasan sewa **tidak** masuk kas harian/setoran bank, dikelola terpisah (`FIN-DEC-109`); (c) rilis pertama **boleh** berjalan dengan banner peringatan (`FIN-DEC-110`). **Masih terbuka:** (b) kode kejadian akuntansi untuk pendapatan sewa dan pelunasannya — **menuntut ratifikasi Accounting**, mengikuti pola `FIN-DEC-053`. Pemilik: Rizki (Accounting) |
| ~~`FIN-OQ-043`~~ | — | **CLOSED 1 Oktober 2026** oleh `FIN-DEC-099`..`104` |

---

# Revisi 14 — Empat epic baru: jalur pengiriman, buku mutasi, cutover, dan pembayaran berkontrol

| Field | Nilai |
|---|---|
| Contract version | `FIN-MVP-1.9` — status **`draft`** |
| Naik dari | `FIN-MVP-1.8` (`approved` 1 Oktober 2026) |
| Diturunkan dari | `FIN-DEC-111`..`137`; `FIN-DES-078`..`091`; `01-existing-capability-map.md` bagian 18 dan 19 |
| Epic baru | `EPIC FIN-20`..`EPIC FIN-24` — **lima**, bukan empat. *Dikoreksi revisi 15:* baris ini semula menulis `EPIC FIN-20`..`EPIC FIN-23` dan catatan manifest revisi 14 menulis "EMPAT EPIC BARU", padahal `EPIC FIN-24` dibangun pada revisi yang sama (bagian 48). Salah hitung, bukan epic yang hilang |

## 42. Masalah produk yang diselesaikan revisi 14

Tiga masalah, dan ketiganya ditemukan dengan membaca source, bukan dilaporkan pengguna:

| # | Masalah | Akibat bila dibiarkan |
|---:|---|---|
| 1 | **Finance belum pernah mengirim apa pun ke Accounting.** Seluruh baris kotak keluar menumpuk `PENDING` karena tidak ada yang mengirimnya | Cutover Accounting tidak dapat terjadi. Seluruh pekerjaan kotak keluar sejak revisi 3 belum menghasilkan satu jurnal pun |
| 2 | **Saldo yang dikirim tidak dapat dipertanggungjawabkan per tanggal.** Dua jalur mengubah saldo tanpa meninggalkan riwayat, dan saldo dihitung dari posisi *sekarang* | Rekonsiliasi toleransi nol Accounting gagal, dan sebabnya tidak dapat dilacak |
| 3 | **Tagihan yang sudah berjalan sebelum go-live tidak punya tempat.** Kolomnya mewajibkan asal dari Billing | Piutang lama tidak dapat ditagih lewat sistem, dan saldo Finance berselisih tetap dari buku besar |

## 43. Batas rilis revisi 14

| Hal | Isi |
|---|---|
| **Titik mulai** | Keadaan hari ini: kotak keluar terisi tetapi tidak terkirim; saldo dihitung dari posisi sekarang; nol tempat bagi tagihan lama |
| **Titik akhir** | Finance dapat menerbitkan saldo per akun control yang **dapat dihitung ulang untuk tanggal mana pun**, mengirimkannya otomatis ketika dinyalakan, dan menampung tagihan lama lewat batch yang direkonsiliasi |
| **Pelaku sasaran** | Staf AR dan AP, petugas kas, penyiap dan penyetuju cutover, serta owner Accounting sebagai penerima |
| **Di luar batas** | Aturan posting dan bagan akun; saldo dan rekonsiliasi rekening bank; kredensial akun layanan (G3); kode kejadian pendapatan sewa |

## 44. `EPIC FIN-20` — Buku mutasi dan posisi saldo per tanggal

| Field | Nilai |
|---|---|
| Kemampuan asal | `FIN-CAP-057` (`Missing`), `FIN-CAP-050`..`052` sebagiannya |
| Disposisi menyeluruh | **`MISSING / NEW`** ditambah **`EXTEND`** pada jalur yang sudah ada |
| Gelombang | **`MVP-14A`** — paling awal, karena seluruh epic lain bergantung padanya |

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-130` | Sistem mencatat setiap perubahan sisa piutang sebagai satu baris buku mutasi bertanggal WIB | `MISSING / NEW` |
| `FR-FIN-131` | Sistem mencatat setiap perubahan sisa utang supplier dengan cara yang sama | `MISSING / NEW` |
| `FR-FIN-132` | Sistem mencatat setiap kas masuk dan kas keluar sebagai satu baris buku mutasi kas | `MISSING / NEW` |
| `FR-FIN-133` | Seluruh 17 jalur pengubah saldo pada `FIN-DES-079` menulis mutasi; nol jalur terlewat | `EXTEND` |
| `FR-FIN-134` | Sistem dapat menyatakan posisi setiap kelompok saldo pada tanggal mana pun sejak tanggal cutover | `MISSING / NEW` |
| `FR-FIN-135` | Sistem menolak menyatakan posisi untuk tanggal sebelum tanggal cutover | `MISSING / NEW` |
| `FR-FIN-136` | Seluruh tanggal akuntansi dan batas periode memakai kalender WIB pada 21 titik | `EXTEND` |
| `FR-FIN-137` | Posisi Kas Kasir dihitung dari buku mutasi kas, bukan dari rekap kas harian | `EXTEND` |
| `FR-FIN-138` | Rekap kas harian dapat ditutup walaupun masih ada shift belum final | `EXTEND` |
| `FR-FIN-139` | Sistem menampilkan selisih rekap kas harian terhadap posisi kas terhitung | `MISSING / NEW` |
| `FR-FIN-140` | Petugas dapat melihat buku mutasi satu piutang, satu utang, dan buku kas | `MISSING / NEW` |

**Prasyarat keras:** wewenang pembuatan dan eksekusi migration (`FIN-OQ-051`). Tanpa itu, epic ini
tidak dapat dimulai.

## 45. `EPIC FIN-21` — Pemetaan akun control dan saldo awal cutover

| Field | Nilai |
|---|---|
| Kemampuan asal | `FIN-CAP-054` (`Missing`) |
| Disposisi menyeluruh | **`MISSING / NEW`** |
| Gelombang | **`MVP-14B`** |

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-141` | Petugas dapat memetakan setiap kelompok saldo, dan bila perlu setiap segmennya, ke satu kode akun control | `MISSING / NEW` |
| `FR-FIN-142` | Snapshot menerbitkan satu baris saldo per akun control aktif, bukan tetap empat baris | `EXTEND` |
| `FR-FIN-143` | Snapshot menolak terbit dan menerbitkan nol baris bila ada kelompok atau segmen yang belum terpetakan | `EXTEND` |
| `FR-FIN-144` | Sistem menampilkan kelompok dan segmen yang belum terpetakan sebelum tanggal 1 tiba | `MISSING / NEW` |
| `FR-FIN-145` | Saldo yang tidak wajar dikirim bertanda negatif, tidak dipotong ke nol | `EXTEND` |
| `FR-FIN-146` | Petugas dapat mencatat saldo awal setiap kelompok, menyetujuinya, lalu menguncinya satu kali | `MISSING / NEW` |
| `FR-FIN-147` | Saldo awal kelompok piutang, utang supplier, dan utang jasa medis wajib nol beserta alasan tertulis | `MISSING / NEW` |
| `FR-FIN-148` | Saldo awal yang terkunci tidak dapat diubah siapa pun | `MISSING / NEW` |
| `FR-FIN-149` | Saldo utang jasa medis dikirim bernilai `0.00`, bukan dihilangkan | `EXTEND` |

**Catatan isi:** daftar kode akun control definitif **menunggu G2** milik Accounting. Epic ini dapat
dibangun dan diuji dengan nilai sementara; **mengisinya** menunggu Accounting.

## 46. `EPIC FIN-22` — Jalur pengiriman ke Accounting

| Field | Nilai |
|---|---|
| Kemampuan asal | `FIN-CAP-050`, `FIN-CAP-051`, `FIN-CAP-052` (ketiganya `Missing`) |
| Disposisi menyeluruh | **`MISSING / NEW`** |
| Gelombang | **`MVP-14C`** |
| Menggantikan | `EPIC FIN-12` yang ditunda sejak revisi awal — dibuka kembali `FIN-DEC-118` |

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-150` | Sistem mengirim baris kotak keluar berstatus menunggu ke kotak masuk Accounting secara berkala | `MISSING / NEW` |
| `FR-FIN-151` | Pengiriman mati secara bawaan; menyalakannya menuntut konfigurasi eksplisit | `MISSING / NEW` |
| `FR-FIN-152` | Pengiriman melewati kode yang belum diratifikasi Accounting, termasuk ketiga penanda shift | `MISSING / NEW` |
| `FR-FIN-153` | Setiap percobaan kirim tercatat beserta hasilnya; kegagalan dicoba ulang pada siklus berikutnya | `MISSING / NEW` |
| `FR-FIN-154` | Snapshot saldo periode sebelumnya terbit otomatis tanggal 1 pukul 00.05 WIB | `MISSING / NEW` |
| `FR-FIN-155` | Sistem menerbitkan ulang saldo yang berubah dengan versi lebih tinggi, hanya untuk akun yang berubah | `MISSING / NEW` |
| `FR-FIN-156` | Penanda shift terbit otomatis tanpa seseorang menekan tombol | `MISSING / NEW` |
| `FR-FIN-157` | Sistem menerbitkan penanda pembukaan shift untuk setiap shift yang belum final | `MISSING / NEW` |
| `FR-FIN-158` | Kejadian penerimaan kasir membawa nomor shift dan metode pembayaran | `EXTEND` |
| `FR-FIN-159` | Kejadian pembalik membawa shift saat pembalikan beserta rujukan kuitansi aslinya | `EXTEND` |

**Dua gerbang yang membatasi, dan keduanya tidak menahan pembangunan:**

| Gerbang | Yang tertahan |
|---|---|
| `FIN-OQ-045` (Accounting menyetujui `FIN-DEC-111`) | **Pengaktifan** dimensi shift dan metode sebagai kontrak, bukan pengirimannya |
| `FIN-OQ-047` (ratifikasi `PEMBUKAAN-SHIFT-KASIR`) | **Pengiriman** ketiga penanda shift |
| Kredensial akun layanan (G3) | **Pengaktifan** pengiriman di lingkungan nyata |

## 47. `EPIC FIN-23` — Pembayaran langsung berkontrol

> **Diperbarui 2 Oktober 2026 (revisi 15).** Epic ini **tidak lagi `OPEN DECISION`**. `FIN-OQ-075`
> ditutup `FIN-DEC-139`, dan aturan berkasnya digambar `FIN-DES-092`. Status sebelumnya —
> ~~`OPEN DECISION`, di luar seluruh gelombang~~ — **superseded**, dicatat apa adanya supaya
> riwayatnya tidak hilang.

| Field | Nilai |
|---|---|
| Kemampuan asal | `FIN-CAP-053` (`Extend`), bukti pembayaran (`Missing`) |
| Disposisi menyeluruh | **`MISSING / NEW`** untuk bukti dan ambang; **`EXTEND`** untuk jalur pembayaran yang sudah ada |
| Gelombang | **`MVP-14D`** |
| Yang sebelumnya menahannya | `FIN-OQ-075` — **CLOSED** oleh `FIN-DEC-139` (jenis dan ukuran dari konfigurasi, nol penghapusan otomatis, bukti tidak dapat diganti, akses tanpa batas per pemilik) |
| Yang masih terbuka tetapi **tidak** menahan | `FIN-OQ-074` (angka ambang) dan `FIN-OQ-082` (nilai batas ukuran berkas) — keduanya **data konfigurasi**, bukan keputusan desain. Keduanya berperilaku **fail-closed**: tanpa ambang, pembayaran langsung ditolak; tanpa batas ukuran, unggah bukti ditolak |

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-160` | Pembayaran langsung piutang dan utang menerima tunai maupun non-tunai dengan satu mekanisme | `EXTEND` |
| `FR-FIN-161` | Metode, sumber dana, nomor rujukan, dan bukti wajib disimpan | `MISSING / NEW` |
| `FR-FIN-162` | Pembayaran tunai menambah atau mengurangi Kas Kasir; anggaran kas kecil tidak tersentuh | `EXTEND` |
| `FR-FIN-163` | Pembayaran di atas ambang ditolak dan diarahkan ke jalur berjenjang | `MISSING / NEW` |
| `FR-FIN-164` | Tanpa ambang aktif, seluruh pembayaran langsung ditolak | `MISSING / NEW` |
| `FR-FIN-165` | Pejabat berwenang dapat mengubah ambang beserta alasan yang wajib | `MISSING / NEW` |
| `FR-FIN-166` | Metode dan sumber dana diteruskan ke Accounting | `MISSING / NEW` |
| `FR-FIN-174` | Berkas bukti divalidasi berurut: ada dan tidak kosong, panjang nama, ekstensi, daftar terlarang, daftar diizinkan, tipe media, ukuran, dan jalur simpan di bawah akar penyimpanan | `MISSING / NEW` |
| `FR-FIN-175` | Tanpa nilai batas ukuran pada konfigurasi, unggah bukti **ditolak** beserta keterangan konfigurasi belum lengkap — bukan dianggap tak terbatas | `MISSING / NEW` |
| `FR-FIN-176` | Bukti **tidak dapat diganti** sesudah baris mutasi tertulis; koreksi dilakukan dengan membalik pembayarannya lalu mencatat ulang | `MISSING / NEW` |
| `FR-FIN-177` | Sistem **tidak pernah** menghapus berkas bukti otomatis; penghapusan hanya penandaan dan berkas fisiknya tetap ada | `MISSING / NEW` |

**Batas yang diterima sadar, dan MUST disampaikan saat menyerahkan modul.** Staf AR/AP yang memegang
`FinanceTransactionProof : Read` dapat melihat bukti pembayaran transaksi yang **bukan** miliknya.
Pembatasan per pemilik menuntut mekanisme hak akses yang belum dimiliki platform
(`permission-audit-matrix.md` `H.3`). Mitigasinya: jalur unduh tetap bergerbang hak akses, setiap
unduhan tercatat, dan isi berkas **MUST NOT** masuk logger.

**Perubahan memutus yang MUST dijaga urutannya.** Dua endpoint yang sudah berjalan
(`POST /receivables/{id}/payment` dan `POST /supplier-payables/{id}/direct-payment`) berubah
kontraknya. Layar **MUST** disesuaikan sebelum atau bersamaan dengan backend, tidak sesudahnya —
tidak berubah dari revisi 14.

## 48. `EPIC FIN-24` — Migrasi tagihan lama

> **Diperbarui 2 Oktober 2026 (revisi 15).** Epic ini **tidak lagi `OPEN DECISION`**. `FIN-OQ-077`
> ditutup `FIN-DEC-140`: **dua format** didukung (CSV dan XLSX), dan wewenang penambahan **satu**
> paket pembaca XLSX **diberikan** dengan batas lisensi yang tegas. Status sebelumnya —
> ~~`OPEN DECISION`, di luar seluruh gelombang~~ — **superseded**, dicatat apa adanya.

| Field | Nilai |
|---|---|
| Kemampuan asal | Mekanisme impor (`Missing`), `FinReceivable` (`Repair`) |
| Disposisi menyeluruh | **`MISSING / NEW`** |
| Gelombang | **`MVP-14E`** |
| Yang sebelumnya menahannya | `FIN-OQ-077` — **CLOSED** oleh `FIN-DEC-140`. CSV dibaca dengan kemampuan bawaan .NET (nol paket); XLSX memakai **tepat satu** paket berlisensi permisif |
| Yang masih terbuka tetapi **tidak** menahan seluruh epic | `FIN-OQ-081` (nama dan versi paket XLSX) memblokir **bagian XLSX saja** — bagian CSV, validasi, rekonsiliasi, dan persetujuan batch **tidak** tertahan. `FIN-OQ-076` (jumlah tagihan lama) adalah data konfigurasi yang menentukan batas baris per unggahan |
| Batas lisensi yang MUST dijaga | Lisensi paket **MUST** permisif. `ClosedXML` (MIT) memenuhi syarat. **`EPPlus` v5+ DILARANG** — lisensinya komersial sejak v5, dan memakainya memasukkan kewajiban lisensi ke sistem rumah sakit |

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-167` | Petugas dapat mengunduh templat per jenis tagihan **dan per format** | `MISSING / NEW` |
| `FR-FIN-168` | Petugas dapat mengunggah tagihan lama, dan sistem memvalidasi setiap baris | `MISSING / NEW` |
| `FR-FIN-169` | Batch tidak dapat disetujui bila total sisanya berbeda dari saldo awal Accounting yang dinyatakan | `MISSING / NEW` |
| `FR-FIN-170` | Persetujuan batch melahirkan item tagihan beserta mutasi pembukanya dalam satu transaksi | `MISSING / NEW` |
| `FR-FIN-171` | Item migrasi tidak menerbitkan kejadian akuntansi apa pun | `MISSING / NEW` |
| `FR-FIN-172` | Sesudah diposting, item migrasi mengikuti proses penagihan, pelunasan, umur piutang, dan snapshot yang normal | `MISSING / NEW` |
| `FR-FIN-173` | Piutang non-migrasi tetap wajib berasal dari serah terima Billing | `MISSING / NEW` |
| `FR-FIN-178` | Satu endpoint unggah menerima **CSV dan XLSX**; formatnya ditentukan dari tipe media dan ekstensi berkas, **bukan** dari ruas yang diisi pengguna | `MISSING / NEW` |
| `FR-FIN-179` | Berkas CSV dan XLSX yang isinya sama **MUST** menghasilkan baris terurai yang identik, termasuk nomor baris pada pesan galatnya | `MISSING / NEW` |
| `FR-FIN-180` | Pembacanya berupa lapisan terpisah di balik satu antarmuka; validasi per baris bekerja di atas baris terurai, sehingga aturannya **tunggal** untuk kedua format | `MISSING / NEW` |
| `FR-FIN-181` | Berkas CSV yang format angka atau tanggalnya tidak sesuai templat **ditolak beserta nomor barisnya**, **MUST NOT** ditebak | `MISSING / NEW` |
| `FR-FIN-182` | Tersedia **empat** berkas templat (dua jenis item kali dua format); kolom pada pasangan jenis yang sama **MUST** identik | `MISSING / NEW` |
| `FR-FIN-183` | Asal format setiap batch dicatat supaya cacat paritas antar format dapat ditelusuri | `MISSING / NEW` |

**Risiko yang lahir langsung dari mendukung dua format, dan ia MUST dijaga.** Staf hampir pasti
memakai satu format saja, sehingga jalur yang lain menjadi jalur yang jarang terpakai dan jarang
teruji. Mitigasinya **bukan** harapan, melainkan kasus uji: paritas `FR-FIN-179` diuji dengan berkas
contoh yang isinya sama (`testing/acceptance-test-matrix.md` `J.3.1`), dan kedua format punya bentuk
kegagalan **berbeda** yang masing-masing diuji sendiri (CSV: format tidak sesuai templat; XLSX: tipe
sel tidak sesuai harapan).

**Biaya menunda yang sudah berjalan sampai epic ini jalan.** Tagihan lama belum dapat ditagih lewat
sistem, dan saldo Finance **berselisih tetap** dari buku besar sebesar saldo awal piutang dan utang.
Selisih itu **MUST** dijelaskan Accounting secara manual setiap bulan sampai `MVP-14E` selesai.

## 49. Skenario UAT revisi 14

Satu jalur berhasil dan satu jalur gagal untuk setiap epic `MUST HAVE`. Rinciannya pada
`testing/acceptance-test-matrix.md` bagian `I`.

| Epic | UAT berhasil | UAT gagal |
|---|---|---|
| `FIN-20` | Dua pembayaran piutang, 30 September dan 1 Oktober; posisi periode September hanya memuat yang pertama | Posisi diminta untuk tanggal sebelum cutover → ditolak beserta keterangan, bukan angka nol |
| `FIN-20` | Shift malam ditutup pagi berikutnya; posisi September berubah dan dinyatakan ulang | Sinkronisasi penanda shift berjalan dua kali; kas shift **tidak** tercatat dua kali |
| `FIN-21` | Enam pemetaan aktif menghasilkan enam baris saldo, satu di antaranya negatif dan terkirim negatif | Satu segmen piutang belum terpetakan → snapshot ditolak, **nol** baris outbox |
| `FIN-21` | Saldo awal kas dicatat, disetujui, dikunci; posisi tanggal cutover sama dengan nominalnya | Saldo awal kelompok piutang diisi selain nol → ditolak |
| `FIN-22` | Snapshot terbit otomatis tanggal 1 pukul 00.05 WIB tanpa dipicu manual | Kotak masuk Accounting menjawab galat → baris menjadi gagal beserta catatan percobaan, dicoba ulang siklus berikutnya |
| `FIN-22` | Shift `CLOSED_WITH_VARIANCE` yang belum pernah terlihat menerbitkan penanda pembukaan | Penanda shift **tidak** terkirim selama G6 belum siap; barisnya tetap menunggu |

**Ditambahkan revisi 15.** `EPIC FIN-23` dan `EPIC FIN-24` **tidak lagi `OPEN DECISION`**, sehingga
keduanya kini wajib punya skenario UAT jalur berhasil **dan** jalur gagal. Rinciannya pada
`testing/acceptance-test-matrix.md` bagian `J`.

| Epic | UAT berhasil | UAT gagal |
|---|---|---|
| `FIN-23` | Petugas memotret kuitansi `.jpg` di bawah batas ukuran, bukti tersimpan, pembayaran tercatat, satu baris mutasi membawa buktinya, posisi saldo bergerak | Berkas bernama `.pdf` tetapi isinya ZIP → ditolak karena **tipe medianya** tidak cocok, bukan karena ekstensinya |
| `FIN-23` | Nominal salah ketik dikoreksi dengan membalik pembayarannya lalu mencatat ulang beserta bukti baru | Batas ukuran dikosongkan dari konfigurasi → seluruh unggah ditolak beserta keterangan **konfigurasi belum lengkap**, bukan menyalahkan berkas petugas |
| `FIN-24` | 120 tagihan lama disiapkan sebagai `.xlsx`, tiga baris bertanggal melewati cutover ditolak beserta nomor barisnya, diperbaiki, diunggah ulang, saldo awal dinyatakan, total cocok, batch disetujui dan terkunci | Berkas yang sama disimpan sebagai `.csv` menghasilkan jumlah baris atau nomor baris yang **berbeda** → itu cacat paritas, dan test `J.3.1` memang dibuat untuk menangkapnya |
| `FIN-24` | Templat diunduh per jenis item **dan** per format; kolom pasangan CSV/XLSX terbukti identik | CSV memuat `1.500.000,00` saat templat mengunci format lain → baris ditolak beserta nomor barisnya, nilainya **tidak** ditebak |

## 50. Definition of Done revisi 14

Setiap butir dapat dijawab "ya" atau "belum" beserta buktinya.

| # | Butir | Bukti yang diminta |
|---:|---|---|
| 1 | Seluruh 17 jalur pengubah saldo menulis buku mutasi | 17 kasus test lulus, satu per jalur |
| 2 | Invariant saldo buku mutasi terjaga | Test yang membandingkan `BalanceAfter` terakhir terhadap sisa agregat lulus |
| 3 | Posisi saldo dapat dihitung untuk tanggal mana pun sejak cutover | Test posisi per tanggal lulus |
| 4 | Posisi sebelum cutover ditolak, bukan dijawab nol | Test penolakan lulus |
| 5 | 21 titik tanggal memakai WIB | Daftar 21 titik beserta test yang membuktikan tiap kelompoknya |
| 6 | Snapshot menerbitkan satu baris per akun control, dan gagal tertutup bila pemetaan tidak lengkap | Dua test lulus: cakupan lengkap dan cakupan sebagian |
| 7 | Saldo negatif terkirim apa adanya | Test lulus; `Math.Max` sudah tidak ada di source |
| 8 | Saldo awal dapat dikunci sekali dan tidak dapat diubah | Test lulus |
| 9 | Ketiga hosted service terdaftar dan **mati** secara bawaan | Satu baris log per service pada lingkungan tanpa konfigurasi |
| 10 | Pengiriman melewati kode yang digerbang | Test lulus; baris penanda tetap menunggu |
| 11 | Snapshot otomatis tidak menggandakan baris bila dijalankan dua kali | Test idempotensi lulus |
| 12 | Baris piutang dan utang yang sudah ada tetap sah sesudah migration | Pemeriksaan atas data yang ada: nol baris melanggar check constraint baru |
| 13 | Idempotensi intake Billing tetap terjaga sesudah index diganti filternya | Test sinkron ganda lulus |
| 14 | Layar pembayaran langsung disesuaikan **sebelum atau bersamaan** dengan backend | Urutan rilis tercatat; tidak ada jeda ketika layar lama memanggil kontrak baru |
| 15 | `dotnet build` lulus tanpa galat | Keluaran build |
| 16 | Wewenang migration diminta dan diberikan terpisah | Pernyataan pemilik, bukan asumsi |
| 17 | **(revisi 15)** Kedelapan pemeriksaan berkas bukti ditegakkan **berurut**, dan yang pertama gagal menghentikan sisanya | Delapan kasus test lulus, satu per pemeriksaan (`J.2`) |
| 18 | **(revisi 15)** Tanpa nilai batas ukuran, unggah bukti ditolak `503` — bukan `400`, bukan diterima | Test lulus (`J.2.3`) |
| 19 | **(revisi 15)** Grup bukti **nol** endpoint `PUT` dan `DELETE` | Pemeriksaan permukaan API: ketiadaannya terbukti, bukan ada lalu menolak (`J.2.5`) |
| 20 | **(revisi 15)** Berkas yatim tidak tertinggal ketika penulisan metadata gagal sesudah berkas tersimpan | Test lulus (`J.2.10`) |
| 21 | **(revisi 15)** Berkas CSV dan XLSX berisi data yang sama menghasilkan baris terurai **identik**, termasuk nomor baris pada galatnya | Dua test lulus (`J.3.1`, `J.4.2`) |
| 22 | **(revisi 15)** Keempat berkas templat ada, dan kolom pasangan jenis yang sama identik | Pemeriksaan baris judul keempat berkas (`J.3.3`) |
| 23 | **(revisi 15)** Tepat **satu** paket pembaca XLSX terpasang, lisensinya permisif, **nol** `EPPlus` v5+ | Pemeriksaan `QuilvianSystemBackend.csproj` (`J.3.4`) |
| 24 | **(revisi 15)** Tipe milik paket XLSX **tidak** bocor melewati antarmuka pembaca | Validasi tetap lulus ketika pembaca diganti ganda palsu (`J.3.8`) |
| 25 | **(revisi 15)** Wewenang penambahan paket dinyatakan eksplisit pada task yang membawanya | Pernyataan pemilik pada task itu, bukan merujuk keputusan ini saja |

## 51. Urutan pengiriman revisi 14

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-14A`** | `EPIC FIN-20` — buku mutasi, posisi per tanggal, WIB, Kas Kasir | Wewenang migration (`FIN-OQ-051`) |
| **`MVP-14B`** | `EPIC FIN-21` — pemetaan akun control dan saldo awal cutover | `MVP-14A` selesai; wewenang migration |
| **`MVP-14C`** | `EPIC FIN-22` — worker pengiriman, penjadwal snapshot, pemicu penanda shift | `MVP-14B` selesai. Pengaktifannya menunggu G3 dan `FIN-OQ-047` |
| **`MVP-14D`** | `EPIC FIN-23` — pembayaran langsung berkontrol beserta bukti wajib | `MVP-14A` selesai (buku mutasi menampung `ProofId`); wewenang migration ketiga. **Tidak** menunggu `MVP-14B`/`14C` |
| **`MVP-14E`** | `EPIC FIN-24` — migrasi tagihan lama, dua format | `MVP-14B` selesai (saldo awal cutover dan `CutoverDate` sudah terkunci); wewenang migration keempat. Bagian XLSX menunggu `FIN-OQ-081`; bagian CSV **tidak** |

> **Diperbarui revisi 15.** Baris `POST-MVP` yang sebelumnya memuat ~~`EPIC FIN-23` dan `EPIC FIN-24`
> di luar gelombang karena keduanya `OPEN DECISION`~~ **dicabut**: kedua gerbangnya tertutup
> (`FIN-DEC-139`, `FIN-DEC-140`), sehingga keduanya masuk gelombang sebagai `MVP-14D` dan `MVP-14E`.

Urutan ini bukan pilihan gaya: `MVP-14C` mengirim saldo yang bentuknya ditentukan `MVP-14B`, dan
`MVP-14B` menghitung dari buku mutasi yang dibangun `MVP-14A`. Membaliknya berarti mengirim angka
yang belum dapat dipertanggungjawabkan.

**Kenapa `MVP-14D` tidak menunggu `MVP-14B` dan `MVP-14C`.** Pembayaran langsung berkontrol hanya
menuntut buku mutasi sebagai tempat menuliskan `ProofId` — ia tidak menyentuh pemetaan akun control
maupun jalur pengiriman. Menggantungkannya pada `MVP-14B` berarti menunda kontrol atas pembayaran
tanpa batas nilai lebih lama daripada yang perlu, dan itu justru risiko yang `EPIC FIN-23` ada untuk
menutup.

**Kenapa `MVP-14E` menunggu `MVP-14B`.** Validasi baris migrasi membandingkan tanggal dokumen
terhadap `CutoverDate`, dan rekonsiliasi batch membandingkan totalnya terhadap saldo awal yang
dinyatakan. Keduanya lahir di `MVP-14B`. Menjalankan `MVP-14E` lebih dulu berarti memvalidasi
terhadap angka yang belum ada.

**Bagian CSV `MVP-14E` dapat berjalan sebelum `FIN-OQ-081` dijawab.** `FIN-DES-093` menempatkan kedua
pembaca di balik satu antarmuka, sehingga jalur CSV, validasi per baris, rekonsiliasi, dan persetujuan
batch **tidak** menunggu paket apa pun. Yang menunggu hanya satu implementasi pembaca — dan itu
pemisahan yang memang disengaja, bukan kebetulan.

## 52. Pertanyaan terbuka sebelum development lock — revisi 14

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-051` | Wewenang pembuatan dan eksekusi empat migration | Yasmin | **MEMBLOKIR** `MVP-14A`, `MVP-14B`, `MVP-14D`, `MVP-14E` |
| ~~`FIN-OQ-077`~~ | ~~Penambahan paket pembaca spreadsheet~~ | Yasmin | **CLOSED** 1 Oktober 2026 oleh `FIN-DEC-140` — dua format, satu paket, lisensi permisif wajib |
| ~~`FIN-OQ-075`~~ | ~~Aturan berkas bukti~~ | Yasmin | **CLOSED** 1 Oktober 2026 oleh `FIN-DEC-139` — jenis dan ukuran dari konfigurasi, nol penghapusan otomatis, bukti tidak dapat diganti |
| `FIN-OQ-081` | Nama dan versi paket pembaca XLSX. `ClosedXML` (MIT) adalah usulan; **`EPPlus` v5+ dilarang**. Dikonfirmasi pada task yang membawanya (`AGENTS.md`) | Yasmin | **MEMBLOKIR bagian XLSX saja** pada `MVP-14E`. Bagian CSV, validasi, rekonsiliasi, dan persetujuan batch **tidak** tertahan |
| `FIN-OQ-082` | Nilai awal batas ukuran berkas bukti | Yasmin | Data konfigurasi. **Tidak** memblokir `DESIGN` maupun pembangunan; tanpa nilainya unggah bukti **ditolak fail-closed** — perilaku yang disengaja |
| `FIN-OQ-045` | Accounting menyetujui dimensi shift dan metode | Rizki | Pengaktifan kontrak, bukan pembangunan |
| `FIN-OQ-047` | Ratifikasi `PEMBUKAAN-SHIFT-KASIR` | Rizki | Pengiriman penanda shift |
| `FIN-OQ-048` | Accounting menerima konvensi tanggal WIB | Rizki | Tidak memblokir |
| `FIN-OQ-074` | Angka ambang | Yasmin | Data konfigurasi |
| `FIN-OQ-076` | Jumlah tagihan lama | Yasmin | `DESIGN` batas baris unggahan |
| `FIN-OQ-079` | Penempatan tujuh butir menu baru | Yasmin | Penempatan menu, bukan pembangunan layar |
| `FIN-OQ-080` | Apakah ambang ditampilkan kepada staf | Yasmin | `DESIGN` dua layar |
| `FIN-OQ-078` | Apakah Accounting kelak menyediakan jalur baca saldo awal | Rizki | Tidak memblokir; rilis ini memakai angka yang dinyatakan |
| `FIN-OQ-057`, `065`, `069` | Saldo negatif selain Kas Kasir; migrasi utang jasa medis; migrasi piutang sewa | Yasmin | Tidak memblokir |

Dokumen ini **MUST NOT** diteruskan ke `/plan-module-delivery` sebelum `FIN-OQ-051` dijawab, karena
ketiga gelombang bergantung pada wewenang migration.

---

# Revisi 15 — Dua gerbang tertutup: aturan berkas bukti dan dua format migrasi

| Field | Nilai |
|---|---|
| Contract version | `FIN-MVP-1.10` — status **`draft`** |
| Naik dari | `FIN-MVP-1.9` (`draft`, revisi 14) |
| Diturunkan dari | `FIN-DEC-139`, `FIN-DEC-140`; dirancang `FIN-DES-092`, `FIN-DES-093` |
| Epic baru | **Nol.** Revisi ini tidak menambah epic — ia **membuka** dua epic yang revisi 14 tahan |
| Functional requirement baru | `FR-FIN-174`..`FR-FIN-183` (sepuluh), menempel pada `EPIC FIN-23` dan `EPIC FIN-24` |

## 53. Apa yang berubah pada revisi 15, dan apa yang tidak

| Hal | Sebelum (revisi 14) | Sesudah (revisi 15) |
|---|---|---|
| `EPIC FIN-23` | `OPEN DECISION`, di luar seluruh gelombang | **`MVP-14D`**, disposisi `EXTEND` + `MISSING / NEW` |
| `EPIC FIN-24` | `OPEN DECISION`, di luar seluruh gelombang | **`MVP-14E`**, disposisi `MISSING / NEW` |
| Jumlah gelombang revisi 14 | Tiga (`MVP-14A`..`14C`) | **Lima** (`MVP-14A`..`14E`) |
| Skenario UAT kedua epic | Tidak ada — keduanya `OPEN DECISION` | Dua jalur berhasil dan dua jalur gagal per epic (bagian 49) |
| Butir Definition of Done | 16 | **25** (butir 17-25 ditambahkan) |
| Tabel, kolom, dan migration | Delapan tabel baru, empat migration | **Nol tabel baru, nol migration baru.** Satu kolom (`FinOpeningItemBatch.SourceFormat`) masuk ke migration keempat yang **belum dibuat** |
| Paket | Nol paket ditambahkan | **Satu** paket pembaca XLSX, wewenangnya diberikan dengan batas lisensi tegas. Namanya `FIN-OQ-081` |
| Resource dan action hak akses | Empat resource, satu action baru | **Nol resource baru, nol action baru** |

## 54. Yang MUST disampaikan kepada pemilik saat menyerahkan modul

Dua hal, dan keduanya **bukan** cacat implementasi melainkan batas yang diterima sadar:

| # | Batas | Kenapa diterima | Kapan ditinjau ulang |
|---:|---|---|---|
| 1 | **Staf AR/AP yang memegang hak baca dapat melihat bukti pembayaran transaksi yang bukan miliknya** | Pembatasan per pemilik menuntut mekanisme hak akses yang belum dimiliki platform; menambahkannya menahan `EPIC FIN-23` lagi, sedangkan hari ini pembayaran langsung berjalan **tanpa bukti sama sekali** — keadaan yang lebih buruk | Ketika platform punya mekanisme hak akses per pemilik data. Pemberian `FinanceTransactionProof : Read` **SHOULD** dibatasi pada peran yang memang perlu |
| 2 | **Jalur format yang jarang dipakai staf akan jarang teruji di lapangan** | Konsekuensi langsung dari mendukung dua format atas permintaan owner. Mitigasinya kasus uji paritas, bukan harapan | Setiap kali templat atau pembaca berubah, paritas **MUST** diuji ulang |

## 55. Pertanyaan terbuka sesudah revisi 15

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-051` | Wewenang pembuatan dan eksekusi migration | Yasmin | **MEMBLOKIR** `MVP-14A`, `14B`, `14D`, `14E` |
| `FIN-OQ-081` | Nama dan versi paket pembaca XLSX | Yasmin | **MEMBLOKIR bagian XLSX saja** pada `MVP-14E` |
| `FIN-OQ-074` | Angka ambang pembayaran langsung | Yasmin | Data konfigurasi — fail-closed tanpa nilainya |
| `FIN-OQ-076` | Jumlah tagihan lama (batas baris per unggahan) | Yasmin | Data konfigurasi |
| `FIN-OQ-082` | Nilai awal batas ukuran berkas bukti | Yasmin | Data konfigurasi — fail-closed tanpa nilainya |
| `FIN-OQ-045`, `047`, `048` | Ratifikasi Accounting atas dimensi shift, kode pembukaan shift, konvensi tanggal WIB | Rizki (Accounting) | Pengaktifan pengiriman, **bukan** pembangunan. Sudah diminta lewat `evidence/22` |
| `FIN-OQ-079` | Penempatan butir menu tujuh layar baru revisi 14 | Yasmin | Pendaftaran butir menu, **bukan** pembangunan layar |
| `FIN-OQ-080` | Apakah angka ambang ditampilkan kepada staf | Yasmin | Tidak memblokir |
| `FIN-OQ-057`, `065`, `069`, `078` | — | Yasmin | Tidak memblokir |

**Nol keputusan bisnis yang menahan desain lagi.** Yang tersisa pada daftar di atas hanyalah nilai
konfigurasi, satu konfirmasi paket, wewenang migration, dan persetujuan Accounting — tidak satu pun
di antaranya menuntut pass desain baru.


---

## 56. Revisi 16 — apa yang berubah pada batas MVP, dan apa yang tidak

```yaml
contract_version: FIN-MVP-1.11
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin (Product/Domain Finance)
approved_at: 2026-10-04
input_revision: 00-interview-decisions.md — dua Amendment pass 4 Oktober 2026 (FIN-DEC-141..FIN-DEC-160)
naik_dari: FIN-MVP-1.10 (approved 2 Oktober 2026)
```

**Satu hal yang MUST dibaca lebih dulu.** Revisi 16 **tidak menambah epic, tidak menambah layar, dan tidak
menambah tabel**. Ia menyelaraskan apa yang sudah dibangun terhadap keputusan yang lahir sesudahnya, dan
**mengeluarkan satu kemampuan dari rilis pertama**. Jadi batas MVP di bawah menjadi **lebih kecil**, bukan
lebih besar.

### 56.1 Satu kemampuan keluar dari rilis pertama

| Kemampuan | Keadaan revisi 15 | Keadaan revisi 16 | Keputusan |
|---|---|---|---|
| Membaca berkas migrasi berformat **XLSX** | Masuk `MVP-14E`, tertahan `FIN-OQ-081` (nama paket) | **DITUNDA ke `POST-MVP`.** Rilis pertama **CSV saja** | `FIN-DEC-149` |

**Akibatnya pada gelombang pengiriman:**

| Task | Keadaan revisi 15 | Keadaan revisi 16 |
|---|---|---|
| `BE-FIN-083` (pembaca XLSX) | `MVP-14E`, ⛔ `BLOCKED` `FIN-OQ-081` | **Pindah ke `POST-MVP`.** Tidak lagi menahan `MVP-14E` dinyatakan selesai |
| `MVP-14E` sisanya (`BE-FIN-079`..`082`, `FE-FIN-032`) | Menunggu `BE-FIN-083` untuk kelengkapan dua format | **Dapat dinyatakan selesai tanpa XLSX.** Jalur CSV utuh |

**Yang MUST dijaga ketika XLSX kelak dikerjakan.** `FIN-DEC-140` **tidak** dicabut: dua format tetap tujuan,
`IOpeningItemFileReader` tetap memulangkan baris terurai, dan kriteria penerimaan paritas dua format
(`FIN-TEST-1.9` `J.3`) **tetap berlaku** untuk slice itu. Yang ditunda pelaksanaannya, bukan keputusannya.

### 56.2 Kemampuan yang disposisinya berubah

Seluruhnya `EXTEND` atas kemampuan yang sudah ada. Nol `MISSING / NEW`.

| FR | Kemampuan | Disposisi | ID capability | Keputusan |
|---|---|---|---|---|
| `FR-FIN-184` | Ambang hanya dapat diubah bila pengubah bekerja dari nilai terbaru | `EXTEND` | `FIN-CAP-063` | `FIN-DEC-146` |
| `FR-FIN-185` | Ambang berlaku seketika; tidak ada perubahan terjadwal | `EXTEND` | `FIN-CAP-063` | `FIN-DEC-145`, `153` |
| `FR-FIN-186` | Staf AR/AP mengetahui angka ambang sebelum mengirim pembayaran | `EXTEND` | `FIN-CAP-063` | `FIN-DEC-147` |
| `FR-FIN-187` | Layar ambang dan batch menampilkan nama pelaku, bukan ID | `EXTEND` | `FIN-CAP-061`, `063` | `FIN-DEC-151` |
| `FR-FIN-188` | Berkas migrasi dibatasi 10.000 baris, dan migrasi besar dipecah menjadi beberapa batch | `EXTEND` | `FIN-CAP-061` | `FIN-DEC-155` |
| `FR-FIN-189` | Berkas batch yang masih Draf dapat diunggah ulang pada batch yang sama | `EXISTING / REUSE` | `FIN-CAP-061` | `FIN-DEC-144` |
| `FR-FIN-190` | Periode tanpa rekap kas harian dinyatakan sebagai keadaan, bukan angka nol | `EXTEND` | `FIN-CAP-065` | `FIN-DEC-152` |
| `FR-FIN-191` | Ketujuh layar baru dapat ditemukan dari menu | `EXTEND` | `FIN-CAP-059`, `061`, `063` | `FIN-DEC-148`, `160` |

### 56.3 Skenario UAT revisi 16

**Jalur berhasil:**

| # | Skenario | Hasil yang diharapkan |
|---:|---|---|
| 1 | Pejabat menetapkan ambang pertama pada hari persiapan go-live, lalu staf mencatat pembayaran langsung di bawah ambang | Ambang tersimpan beserta alasannya; pembayaran diterima tanpa menunggu tanggal berlaku apa pun |
| 2 | Staf AR melihat peringatan ambang sebelum mengirim pembayaran yang melewati batas | Peringatan **menyebut angkanya**, dan staf memperbaiki nominalnya sendiri tanpa perlu mencoba mengirim |
| 3 | Petugas memecah 23.000 tagihan lama menjadi tiga berkas, lalu menyetujui ketiganya | Ketiga batch disetujui terpisah, masing-masing dengan dokumen rujukan Accounting sendiri |
| 4 | Petugas memperbaiki tiga baris bergalat lalu mengunggah ulang pada batch yang sama | Nomor batch tetap; saldo awal Accounting yang sudah dinyatakan tetap; validasi dijalankan lagi |
| 5 | Petugas membuka ketiga layar cutover dari menu, berurutan sesuai alur kerjanya | Submenu "Cutover & Subledger" memuat Pemetaan Akun → Saldo Awal → Batch Migrasi |

**Jalur gagal:**

| # | Skenario | Hasil yang diharapkan |
|---:|---|---|
| 6 | Dua pejabat mengubah ambang bersamaan | Yang kalah **ditolak** dan diminta memuat ulang. Nilai yang menang **tidak hilang** |
| 7 | Petugas mengunggah berkas berisi 10.001 baris | Ditolak beserta pesan yang menyebut batas dan menyarankan memecah berkas. Nol batch terbentuk |
| 8 | Petugas mengunggah berkas XLSX pada rilis pertama | Ditolak beserta keterangan pembaca XLSX belum tersedia dan saran memakai CSV — **bukan** "berkas Anda salah" |
| 9 | Petugas membuka perbandingan kas pada periode yang belum punya rekap harian | Saldo penutupan berbunyi "Belum ada rekap", selisih "Tidak dapat dinyatakan". **Bukan** `Rp 0` |
| 10 | Petugas mencoba mengunggah ulang berkas pada batch yang sudah Tervalidasi | Ditolak; batch itu harus ditolak lalu dibuat ulang |
| 11 | Staf AR mencoba mengubah ambang | Ditolak backend, bukan hanya disembunyikan layar |

### 56.4 Definition of Done revisi 16

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 26 | Ambang menolak perubahan dari nilai basi, dan penetapan pertama tetap dapat dilakukan tanpa penanda versi | Uji `K.1.1` dan `K.2.1` |
| 27 | Kolom tanggal berlaku **tidak lagi ada** pada tabel ambang, dan penanda versi ada | Periksa skema sesudah migration; uji `K.2.6` |
| 28 | Nama pelaku tampil pada layar ambang dan batch; ID mentah **tidak pernah** tampil | Uji `K.1.4` dan pengamatan layar |
| 29 | Berkas 10.000 baris diterima, 10.001 ditolak, dan berkas yang ditolak nol meninggalkan jejak | Uji `K.3.1`, `K.3.2`, `K.3.3` |
| 30 | Periode tanpa rekap kas harian **tidak pernah** menampilkan `Rp 0` sebagai saldo | Uji `K.5.1`, `K.5.2`, `K.5.7` |
| 31 | Ketujuh layar baru dapat dicapai dari menu, dan menu Transaksi A/R serta A/P **tidak berubah** | Pengamatan menu, dibandingkan dengan daftar V1 |
| 32 | Konfigurasi `MaxFileSizeBytes` bernilai `10485760` terisi, sehingga unggah bukti dapat dipakai | Periksa konfigurasi lingkungan; uji unggah bukti berhasil dan `K.7.2` |
| 33 | Peran staf AR/AP diberi hak baca ambang, sehingga peringatan menyebut angkanya | Periksa pemberian hak; uji `K.1.5` |
| 34 | Migration ambang diterapkan, dan `has-pending-model-changes` bersih | Laporan pengguna beserta keluaran perintahnya |
| 35 | Keputusan `FIN-DEC-141`..`160` tercermin di kontrak, dan **tidak ada lagi** selisih keputusan-vs-source | Pemeriksaan silang kontrak terhadap source; impact scan lanjutan |

### 56.5 Urutan pengiriman revisi 16

Bukan tanggal, melainkan gelombang. Seluruhnya **sesudah** `MVP-14E`.

| Gelombang | Isi | Boleh mulai setelah |
|---|---|---|
| `MVP-16A` | Migration ambang (penanda versi + buang kolom tanggal berlaku) beserta penyesuaian service, DTO, dan layar ambang | `has-pending-model-changes` bersih |
| `MVP-16B` | Nama pelaku pada respons ambang dan batch; batas 10.000 baris; penanda "belum ada rekap" pada selisih kas | `MVP-16A` selesai, atau berjalan sejajar — keduanya tidak bertabrakan |
| `MVP-16C` | Butir menu: submenu "Cutover & Subledger" dan Ambang pada Master Data | Kapan saja. **Tidak** bergantung pada 16A maupun 16B |
| `POST-MVP` | `BE-FIN-083` pembaca XLSX beserta kriteria paritas dua format | `FIN-OQ-081` dijawab |

**Kenapa `MVP-16C` tidak bergantung pada apa pun.** Butir menu hanya menambah jalan masuk ke layar yang
sudah hidup seluruhnya. Mengerjakannya lebih dulu memberi manfaat paling cepat dengan risiko paling kecil,
dan **tidak** menunggu migration apa pun.

**Satu urutan yang MUST dijaga di dalam `MVP-16A`.** Membuang kolom tanggal berlaku pada tabel yang sudah
berjalan **MUST NOT** dilakukan sementara aplikasi versi lama masih membacanya. Pilihannya: terapkan
migration **bersamaan** dengan rilis aplikasi yang sudah berhenti memakai kolom itu, atau pecah menjadi dua
rilis. Rinciannya pada `02-backend-architecture.md` N.7.

### 56.6 Prasyarat go-live yang MUST dicentang saat menyerahkan modul

Bukan kode, tetapi tanpanya kemampuan yang sudah dibangun **tidak dapat dipakai sama sekali**.

| # | Prasyarat | Akibat bila dilewatkan |
|---:|---|---|
| 1 | `FinanceManagement:TransactionProof:MaxFileSizeBytes` = `10485760` | Unggah bukti selalu `503`, sehingga **seluruh jalur pembayaran langsung** tidak dapat dipakai |
| 2 | Pejabat berwenang menetapkan ambang pertama lewat layar | Seluruh pembayaran langsung ditolak `404` |
| 3 | Peran staf AR/AP diberi `MstDirectPaymentThreshold : Read` | Peringatan ambang tidak menyebut angkanya |
| 4 | Seluruh migration Finance yang tertunda diterapkan | Kemampuan yang bergantung padanya gagal di tingkat basis data |
| 5 | Ketiga hosted service dibiarkan **mati** sampai G3 dan keputusan operasional turun | Pengiriman ke Accounting berjalan sebelum kotak masuknya siap |

### 56.7 Pertanyaan terbuka sesudah revisi 16

| ID | Keadaan | Memblokir |
|---|---|---|
| `FIN-OQ-045`, `047`, `048` | **TERBUKA**, milik Accounting (Rizki) | `045`/`047` memblokir `IMPLEMENTATION` sisi `PENERIMAAN-KASIR` dan `PEMBUKAAN-SHIFT-KASIR`. `048` `LATER SLICE` |
| `FIN-OQ-078` | **TERBUKA**, milik Accounting | `LATER SLICE` |
| `FIN-OQ-081` | **DITUNDA** (`FIN-DEC-149`) | `POST-MVP` saja. **Tidak** memblokir rilis pertama |

**Nol pertanyaan terbuka milik Finance.** Seluruh `FIN-OQ` yang menjadi milik Finance ditutup dua Amendment
pass 4 Oktober 2026. Karena itu dokumen ini **boleh** diteruskan ke `/plan-module-delivery` begitu pemilik
menyetujuinya — tidak ada pertanyaan memblokir yang menahannya.

### 56.8 Yang MUST disampaikan kepada pemilik saat menyerahkan modul (tambahan revisi 16)

| # | Hal |
|---:|---|
| 1 | **Pemisahan penyiap dan penyetuju tidak dijaga mesin** (`FIN-PERM-1.7` G.5) — tidak berubah, dan tetap berlaku untuk saldo awal maupun batch migrasi |
| 2 | **Risiko pembayaran dipecah di bawah ambang diperlebar dengan sadar** oleh `FIN-DEC-147`: angka ambang kini diketahui staf yang mencatat pembayaran |
| 3 | **Nama pegawai terlihat** oleh siapa pun yang boleh membaca layar ambang dan batch (`FIN-DEC-151`) |
| 4 | **Rilis pertama hanya menerima CSV.** Staf yang bekerja di Excel **MUST** menyimpan sebagai CSV dengan format angka yang dikunci templat |
| 5 | **Utang jasa medis lama tidak dimigrasikan** (`FIN-DEC-157`); saldo awalnya nol dan kewajiban sebelum cutover tidak terlacak di Finance sampai keputusan lanjutan |
| 6 | **Piutang sewa non-pasien lama dicatat satu per satu** lewat layar yang sudah ada (`FIN-DEC-158`) |
| 7 | **Saldo negatif terbit apa adanya** dan ditandai; penelusurannya manual (`FIN-DEC-159`) |

---

# Revisi 17 — `EPIC FIN-04` dirancang, tetap `OPEN DECISION`

```yaml
contract_version: FIN-MVP-1.12
status: approved
owner: Yasmin (Product/Domain Finance)
approved_by: Yasmin
approved_at: 2026-10-05
input_revision: 00-interview-decisions.md — Amendment pass 5 Oktober 2026 (FIN-DEC-161..FIN-DEC-179)
input_design: 02-backend-architecture.md bagian O (FIN-DES-099..FIN-DES-104); data/data-dictionary.md
input_contracts: FIN-API-1.8; FIN-STATE-1.7; FIN-VAL-1.10; FIN-PERM-1.9; FIN-TEST-1.11
input_gate: evidence/24-gerbang-kelengkapan-requirement-piutang-manfaat-karyawan.md
naik_dari: FIN-MVP-1.11 (approved 4 Oktober 2026)
```

## 57. Satu hal yang MUST dibaca lebih dulu

Revisi 17 **merancang** lima slice `EPIC FIN-04`, dan **tidak memasukkan satu pun** ke gelombang
pengiriman. Keduanya benar sekaligus, dan itu bukan kelalaian:

| Pernyataan | Keadaan |
|---|---|
| Lima slice sudah punya arsitektur, kamus data, lima kontrak, flowchart, dan kriteria penerimaan | **Benar.** Desainnya telah disetujui (**`approved`**) oleh pemilik (Yasmin, 5 Oktober 2026) |
| `EPIC FIN-04` keluar dari batas MVP | **Benar, dan tidak berubah** sejak revisi 1. Epic ini **MUST NOT** masuk `MVP-0` sampai `MVP-16` maupun gelombang berikutnya sampai gerbangnya dibuka |
| Desain yang selesai berarti task boleh dibuat | **Tidak.** Approval desain atas slice Finance **BUKAN** pembukaan gerbang rilis/delivery epic; epic `OPEN DECISION` tetap **MUST NOT** diteruskan ke `plan-module-delivery` sampai prasyarat eksternal (Billing & HR) dibuka |

**Mengapa dirancang sekarang kalau belum boleh dikerjakan.** Lima slice itu tidak bergantung pada
keputusan pihak lain — bentuk perjanjian cicilan, rumus bebas tanggungan, cara menutup porsi benefit, dan
pola penghapusan buku semuanya sudah diputuskan pemilik Finance. Merancangnya sekarang menghindarkan
keadaan yang lebih buruk: ketika Billing dan HR akhirnya menjawab, yang tersisa hanyalah slice yang
memang menunggu mereka, bukan seluruh kemampuan dari nol.

## 58. Batas revisi 17: titik mulai dan titik akhir

| Hal | Isi |
|---|---|
| **Titik mulai** | Sebuah kartu piutang manfaat karyawan **sudah ada** di Finance, apa pun cara ia lahir |
| **Titik akhir** | Piutang itu lunas lewat potongan gaji, atau ditutup lewat pelunasan internal untuk porsi benefit, atau dihapus buku lewat persetujuan — dan status bebas tanggungan pegawainya dapat dibaca |
| **Di luar batas** | Cara kartu piutang itu **lahir** (slice `S1`), bentuk pesan dari HR (`S3`), gerbang berhenti kerja di HR (`S4b`), koreksi pemilik manfaat yang salah (`S5`), piutang karyawan lama (`S6`), dan jurnal beban benefit di Accounting (`S7b`) |

**Akibat yang MUST dipahami pemilik.** Dengan titik mulai itu, kelima slice yang dirancang **belum
berguna di produksi** sampai `S1` dibuka — tidak akan ada piutang karyawan untuk diangsur, dihitung, atau
ditutup. Siap dibangun dan berguna dipakai adalah dua hal berbeda, dan revisi ini hanya mencapai yang
pertama.

## 59. `EPIC FIN-04` — functional requirement lima slice yang dirancang

**Disposisi menyeluruh epic:** **`OPEN DECISION`** — tidak berubah. Yang berubah: butir-butir di bawah
kini punya desain, kontrak, dan kriteria penerimaan, sehingga ia bukan lagi epic yang hanya berisi niat.

| Field | Nilai |
|---|---|
| Kemampuan asal | `FIN-CAP-067`..`085` pada `01-existing-capability-map.md` bagian 21 |
| Gelombang | **Nol.** Di luar seluruh gelombang, sama seperti revisi 1 sampai 16 |
| Yang menahannya | Konfirmasi pemilik Billing atas `FIN-DEC-006` dan `FIN-DEC-177` (`evidence/23` butir `B1`/`B2`), dan kesanggupan HR pada `FIN-OQ-091` |
| Yang **tidak** lagi menahan | Bentuk perjanjian cicilan, pola penghapusan buku, cara menutup porsi benefit, dan batas potongan — keempatnya ditutup `FIN-DEC-165`..`179` |

### 59.1 Perjanjian dan jadwal cicilan (`S2a`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-192` | Piutang manfaat karyawan boleh dilunasi sekali bayar **tanpa** perjanjian apa pun | `MISSING / NEW` |
| `FR-FIN-193` | Pencicilan **MUST** melalui perjanjian yang memuat total, jumlah angsuran, nominal tiap angsuran, dan periode gaji pertama | `MISSING / NEW` |
| `FR-FIN-194` | Perjanjian hanya sah sesudah disetujui pengguna **lain**; pengaju **MUST NOT** menyetujui pengajuannya sendiri, berapa pun nominalnya | `MISSING / NEW` |
| `FR-FIN-195` | Seluruh baris jadwal dibangkitkan pada saat **persetujuan**, bukan pada saat pengajuan | `MISSING / NEW` |
| `FR-FIN-196` | Satu kartu piutang **MUST NOT** punya lebih dari satu perjanjian yang menunggu persetujuan atau sudah disetujui | `MISSING / NEW` |
| `FR-FIN-197` | Pada saat disetujui, total yang disepakati **MUST** masih sama dengan sisa piutang; bila sudah berubah, persetujuan ditolak beserta angka barunya | `MISSING / NEW` |
| `FR-FIN-198` | Jumlah seluruh baris jadwal **MUST** sama persis dengan total yang disepakati; pembulatan jatuh pada baris terakhir | `MISSING / NEW` |
| `FR-FIN-199` | Pembatalan perjanjian membatalkan angsuran yang belum terbayar, dan **MUST NOT** menyentuh angsuran yang sudah terbayar | `MISSING / NEW` |

### 59.2 Tunggakan dan batas potongan (`S2b`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-200` | Potongan yang lebih kecil daripada jadwal dicatat sebagai terbayar sebagian, dan sisanya **tetap terhutang** | `MISSING / NEW` |
| `FR-FIN-201` | Sisa dan tunggakan **MUST** ikut jadwal periode berikutnya sampai lunas; tidak ada tunggakan yang hangus | `MISSING / NEW` |
| `FR-FIN-202` | Satu kali potongan gagal **MUST NOT** membatalkan perjanjian | `MISSING / NEW` |
| `FR-FIN-203` | Batas potongan per periode ditegakkan **HR**; Finance mengirim jadwal dan menerima hasilnya apa adanya | `MISSING / NEW` |
| `FR-FIN-204` | Hasil potongan yang dikirim ulang **MUST NOT** mengurangi piutang dua kali | `MISSING / NEW` |
| `FR-FIN-205` | Hasil potongan **MUST NOT** melebihi sisa angsuran periode itu | `MISSING / NEW` |

### 59.3 Status bebas tanggungan (`S4a`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-206` | Status bebas tanggungan dihitung dari saldo piutang aktif per pemilik manfaat, dan **MUST NOT** dapat diisi tangan maupun disimpan sebagai kolom | `MISSING / NEW` |
| `FR-FIN-207` | Piutang atas keluarga pegawai ikut terhitung pada pemilik manfaatnya | `MISSING / NEW` |
| `FR-FIN-208` | Pegawai tanpa piutang aktif berstatus **bebas tanggungan**; itu hasil yang sah, bukan data tidak ditemukan | `MISSING / NEW` |
| `FR-FIN-209` | Sisa piutang pegawai yang berhenti kerja **MUST NOT** terhapus otomatis, sehingga statusnya tetap tidak bebas | `MISSING / NEW` |
| `FR-FIN-210` | Status beberapa pegawai dapat diminta sekaligus, maksimum 100 per permintaan | `MISSING / NEW` |

### 59.4 Porsi benefit dan penutupannya (`S7a`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-211` | Porsi tagihan yang ditanggung rumah sakit dicatat sebagai piutang atas penjamin internal, bukan dibiarkan tak tertagih ke siapa pun | `OPEN DECISION` — bentuknya di Billing menunggu konfirmasi |
| `FR-FIN-212` | Piutang itu ditutup **berkala** lewat pelunasan internal non-kas, satu pelunasan per periode per penjamin internal | `MISSING / NEW` |
| `FR-FIN-213` | Piutang porsi benefit **MUST NOT** ditutup lewat penghapusan buku | `MISSING / NEW` |
| `FR-FIN-214` | Hasil hitung awal dapat diminta berulang tanpa mengubah data apa pun | `MISSING / NEW` |
| `FR-FIN-215` | Penerbitan menutup seluruh piutang pada daftar dalam **satu** transaksi; penutupan sebagian **MUST NOT** terjadi | `MISSING / NEW` |
| `FR-FIN-216` | Pembatalan pelunasan yang sudah terbit membuka kembali saldo piutangnya dan menulis baris pembalik; jejak semula tetap ada | `MISSING / NEW` |
| `FR-FIN-217` | Penutupan piutang di Finance **MUST** berhasil walaupun jurnal beban benefit belum dikirim ke Accounting | `MISSING / NEW` |

### 59.5 Penghapusan buku dan penyesuaian (`S8`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-218` | Penghapusan buku dan penyesuaian piutang karyawan memakai pola pengaju–penyetuju yang **sudah ada**, tanpa ambang nominal bertingkat | `EXISTING / REUSE` |
| `FR-FIN-219` | Saringan jenis debitur pada daftar piutang dan laporan AR **MUST** menjangkau jenis manfaat karyawan | `EXTEND` |

## 60. Skenario UAT revisi 17

Nomor kriteria penerimaannya ada di `testing/acceptance-test-matrix.md` bagian `L`.

### 60.1 Jalur berhasil

| # | Skenario | Yang dilihat pemilik | Kriteria |
|---:|---|---|---|
| 1 | Budi berutang Rp 4.000.000 dan minta dicicil 4 kali | Staf mengajukan, pejabat lain menyetujui, dan **empat** baris jadwal muncul sekaligus | `L.1.1`, `L.1.2`, `L.1.3` |
| 2 | Empat periode gaji berjalan lancar | Setiap periode satu angsuran lunas; sesudah yang keempat, perjanjian **selesai** dan piutang **lunas** | `L.1.7` |
| 3 | Bagian HR menanyakan status Budi sesudah lunas | Budi **bebas tanggungan** | `L.4.1`, `L.4.4` |
| 4 | Penutupan bulan Oktober atas porsi benefit | Staf melihat 3 kartu senilai Rp 85.000.000, pejabat menerbitkan, dan ketiganya menjadi nol dalam satu langkah | `L.5.1`, `L.5.3`, `L.5.4` |
| 5 | Piutang karyawan Rp 700.000 yang tidak tertagih | Diajukan hapus buku lewat layar yang **sudah ada**, dan disetujui pejabat lain | `L.6.1`, `L.6.2`, `L.6.3` |

### 60.2 Jalur gagal

| # | Skenario | Yang dilihat pemilik | Kriteria |
|---:|---|---|---|
| 1 | Staf yang mengajukan mencoba menyetujui sendiri, dan peranannya memegang kedua hak | **Ditolak**, walaupun administrator sudah memberi kedua hak itu | `L.2.1`, `L.8.1` |
| 2 | Budi menyetor tunai Rp 500.000 sesudah pengajuan dibuat | Persetujuan **ditolak** beserta sisa yang baru, dan jadwal **tidak** terbentuk | `L.2.6` |
| 3 | Gaji Budi bulan ini hanya cukup untuk Rp 600.000 dari Rp 1.000.000 | Angsuran terbayar sebagian, dan Rp 400.000 terlihat ikut periode berikutnya | `L.3.1`, `L.3.2` |
| 4 | Potongan Budi gagal sama sekali satu periode | Angsuran tertunggak, dan perjanjiannya **tetap berjalan** | `L.3.3` |
| 5 | Hasil potongan HR terkirim dua kali karena gangguan jaringan | Saldo piutang bergerak **satu kali** | `L.3.8`, `L.8.3` |
| 6 | Dua petugas menerbitkan penutupan Oktober hampir bersamaan | Yang kedua ditolak beserta nomor pelunasan yang pertama | `L.5.6` |
| 7 | Satu kartu pada daftar terlanjur lunas sebelum diterbitkan | **Nol** kartu tertutup, dan daftarnya diminta dihitung ulang | `L.5.5` |
| 8 | Budi berhenti kerja dengan sisa cicilan Rp 700.000 | Budi **tidak** bebas tanggungan, dan sisanya **tidak** terhapus sendiri | `L.4.6`, `L.6.1` |
| 9 | Accounting belum menyepakati jurnal beban benefit | Penutupan piutang **tetap berhasil**, dan penanda kejadiannya berbunyi belum dikirim | `L.5.12` |

## 61. Definition of Done revisi 17

Setiap butir dapat dijawab "ya" atau "belum" beserta buktinya.

| # | Butir | Bukti yang menjawabnya |
|---:|---|---|
| 1 | Keempat tabel baru terbentuk lewat satu migration, tanpa pengisian data lama | `L.7.1`; laporan task backend |
| 2 | Dua nilai jenis mutasi baru diterima tanpa migration | `L.7.2` |
| 3 | Dua resource hak akses baru muncul di layar Akses Role, masing-masing **satu kali** | `L.7.3` |
| 4 | Endpoint bebas tanggungan **tidak** menambah resource hak akses | `L.7.4` |
| 5 | Pemisahan pengaju–penyetuju ditegakkan **check constraint**, bukan hanya layar dan hak akses | `L.2.1`, `L.8.1` |
| 6 | Kiriman hasil potongan ganda tidak mengurangi piutang dua kali | `L.3.8` |
| 7 | Penerbitan pelunasan internal bersifat satu kesatuan | `L.5.5`, `L.5.7` |
| 8 | Nol permukaan yang menutup porsi benefit lewat penghapusan buku | `L.5.11` |
| 9 | Nol permukaan yang menerima status bebas tanggungan dari permintaan | `L.4.7` |
| 10 | Nilai jenis debitur di frontend dan backend sama persis | `L.8.2`; laporan `FE-FIN-FIX-002` |
| 11 | Peran tanpa hak dijawab `403`, bukan `500` dan bukan lolos | `L.7.5` |
| 12 | Kolom bertanda **Sensitif** tidak muncul di custom logger | Telaah diff; `data/data-dictionary.md` |
| 13 | UI brief `FIN-OQ-099` **sudah** disetujui sebelum satu pun task frontend dibuat | **DIPENUHI** via `FIN-DEC-180`..`182` (5 Oktober 2026); `FIN-DEC-175` |
| 14 | Desain ini **MUST NOT** ditandai `approved` oleh agent | **DIPENUHI** — status disetujui langsung oleh manusia/pemilik (Yasmin, 5 Oktober 2026) |

**Butir 13 adalah gerbang, bukan ceklis.** UI brief sudah turun via `FIN-DEC-180`..`182` (gerbang UI terpenuhi), namun task frontend piutang karyawan **tetap MUST NOT** dibuat sebelum gerbang epic dibuka (`EPIC FIN-04` tetap `OPEN DECISION`). Butir 14 juga gerbang: approval telah resmi diberikan oleh pemilik (Yasmin, 5 Oktober 2026).

## 62. Urutan pengiriman — BUKAN gelombang

Tabel di bawah **bukan** gelombang pengiriman. `EPIC FIN-04` berstatus `OPEN DECISION`, sehingga ia
**MUST NOT** masuk `MVP-n` mana pun. Yang ditulis di sini adalah urutan yang **akan** berlaku **hanya
setelah** gerbangnya dibuka, supaya `plan-module-delivery` kelak tidak menyusunnya dari nol.

| Urutan bersyarat | Slice | Prasyarat yang MUST turun lebih dulu |
|---|---|---|
| 1 | `S1` — piutang porsi pegawai lahir dari serah terima Billing | Konfirmasi Billing atas `FIN-DEC-006` dan `FIN-DEC-177` |
| 2 | `S2a` dan `S4a` | `S1`, supaya ada piutang untuk diangsur dan dihitung |
| 3 | `S7a` | `S1` bagian porsi benefit |
| 4 | `S2b` dan `S3` | `S2a`, **dan** `FIN-OQ-091` dengan HR |
| 5 | `S8` | `S1`. Nol pekerjaan baru selain saringan jenis debitur |
| Tidak diurutkan | `S4b`, `S5`, `S6`, `S7b` | Masing-masing masih terblokir; lihat 63 |

**Satu pengecualian yang MUST dicatat.** `S4a` tidak menyentuh tabel baru sama sekali, sehingga ia dapat
dibangun kapan saja secara teknis. Ia tetap diletakkan pada urutan 2 karena tanpa `S1` tidak ada piutang
karyawan untuk dihitung, dan permukaan yang selalu menjawab "bebas tanggungan" lebih berbahaya daripada
permukaan yang belum ada.

## 63. Pertanyaan terbuka sebelum development lock — revisi 17

| Pertanyaan | Pemilik | Memblokir | Masih menahan epic? |
|---|---|---|---|
| Apakah Billing menerbitkan **dua** baris serah terima untuk satu tagihan manfaat karyawan (`FIN-DEC-177`)? | Billing Owner | `S1`, dan karenanya seluruh kegunaan produksi | **Ya** |
| Apakah Billing menyanggupi perluasan `BilArHandoff` bertipe manfaat karyawan (`FIN-DEC-006`)? | Billing Owner | `S1` | **Ya** |
| Bentuk pesan hasil potongan dari HR (`FIN-OQ-091`) | HR / Payroll Owner | `S3`, dan penerimaan nyata hasil potongan | **Ya**, untuk `S3` |
| Siapa menandai pasien sebagai pegawai saat pendaftaran, dan dari mana data HR dibaca (`FIN-OQ-093`..`097`) | Registrasi + HR Owner | `S1` | **Ya** |
| Kunci pegawai pada templat impor saldo lama (`FIN-OQ-098`) | HR Owner | `S6` — implementasi saja | Tidak, untuk kelima slice ini |
| ~~UI brief layar piutang karyawan (`FIN-OQ-099`)~~ **CLOSED 5 Oktober 2026** (`FIN-DEC-180`..`182`) | Yasmin | ~~Seluruh task **frontend** karyawan~~ — gerbang UI terpenuhi; pembuatan task tetap tertahan gerbang epic | Tidak, untuk desain dan backend |
| Master penjamin "RS Benefit" yang dipakai (`FIN-OQ-102`) | Administrator + Yasmin | Implementasi `S7a` | Tidak, untuk desainnya |
| Jenis kejadian dan jurnal beban benefit (`FIN-OQ-103`) | Accounting Owner + Yasmin | `S7b` saja | Tidak — `S7a` berjalan tanpanya |

## 64. Yang MUST disampaikan kepada pemilik saat menyerahkan modul (tambahan revisi 17)

| # | Hal |
|---:|---|
| 1 | **`EPIC FIN-04` tetap di luar rilis pertama.** Yang selesai adalah desainnya, bukan kemampuannya |
| 2 | **Lima slice yang dirancang belum berguna sampai `S1` dibuka** — tidak akan ada piutang karyawan untuk diangsur, dihitung, atau ditutup (58) |
| 3 | **Jurnal beban manfaat karyawan belum terbukukan di Accounting.** Piutang porsi benefit tetap ditutup di Finance, tetapi bebannya belum masuk pembukuan sampai `FIN-OQ-103` selesai |
| 4 | **Batas potongan gaji tidak diperiksa Finance** (`FIN-DEC-179`). Bila HR tidak menegakkannya, tidak ada lapisan kedua yang menahannya |
| 5 | **Hak `Approve` MUST diberikan kepada peran yang berbeda dari pemegang `Create`.** Check constraint menolaknya di tingkat data, tetapi pemberian hak yang benar mencegah petugas menempuh langkah yang pasti gagal |
| 6 | **Hubungan pemilik manfaat — pasangan, anak, diri sendiri — terlihat** oleh pemegang hak baca layar perjanjian dan rincian piutang |
| 7 | **Berkas perjanjian cicilan mewarisi batas yang sama** dengan berkas bukti pembayaran, termasuk keterbatasan akses per pemilik yang belum dimiliki platform |
| 8 | **Task frontend belum boleh dibuat** karena `EPIC FIN-04` tetap `OPEN DECISION` dan di luar seluruh gelombang pengiriman (`MVP-n`). UI brief `FIN-OQ-099` sudah turun via `FIN-DEC-180`..`182`, namun pembukaan gerbang UI bukan pembukaan gerbang epic (`evidence/23` B1/B2 Billing dan `FIN-OQ-091` HR masih menahan epic) |

---

# Revisi 18 — `EPIC FIN-04` Integrasi Lintas Domain Lengkap Dirancang (`READY_FOR_DOMAIN_DESIGN` / Desain Tuntas, Rilis Tersendiri)

```yaml
contract_version: FIN-MVP-1.13
status: draft
owner: Yasmin (Product/Domain Finance)
last_changed_in: Revisi 18 (6 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-183..FIN-DEC-202)
input_design: 02-backend-architecture.md bagian P; contracts/integration-contract.md bagian P; contracts/api-contract.md bagian P; contracts/validation-matrix.md bagian P; contracts/state-transition-matrix.md bagian P; contracts/permission-audit-matrix.md bagian P; flowcharts/01-alur-piutang-manfaat-karyawan-end-to-end.md
input_evidence: evidence/23-permintaan-konfirmasi-piutang-manfaat-karyawan.md (LENGKAP TERJAWAB)
naik_dari: FIN-MVP-1.12 (approved 5 Oktober 2026)
```

## 65. Penuntasan Gerbang Hulu-Hilir dan Desain Integrasi 4 Domain

Pada Revisi 18 (6 Oktober 2026), seluruh pertanyaan konfirmasi integrasi lintas domain pada `evidence/23-permintaan-konfirmasi-piutang-manfaat-karyawan.md` telah **LENGKAP TERJAWAB DAN DISETUJUI**:
1. **Domain Billing (`B1` s.d. `B6`)**: `FIN-DEC-183` s.d. `FIN-DEC-188` (2 baris handoff, skema `EMPLOYEE_BENEFIT` diperluas, Billing hitung porsi tanggungan pegawai, ratifikasi `BE-FIN-FIX-002`, reversal handoff bila salah orang, pengakuan benefit via pelunasan internal).
2. **Domain HR (`H1` s.d. `H8`)**: `FIN-DEC-189` s.d. `FIN-DEC-196` (baca sisa plafon dari HR, jadwal cicilan ke `TrxPayrollVariableInput`, hasil payroll otomatis idempoten, batas potongan take-home pay, exit clearance `IsFinanceCleared`, notifikasi pemisahan pegawai, restitusi salah potong via payroll adjustment, kunci NIP impor).
3. **Domain Registrasi (`R1` s.d. `R6`)**: `FIN-DEC-197` s.d. `FIN-DEC-202` (pakai `CompanyGuarantor` internal eksisting, snapshot relasi keluarga di encounter, petugas wajib lookup HR untuk ID stabil, koreksi sebelum/sesudah invoice, tanggungan anak via No RM, `RemainingLimitAmount` bukan batas keras).

Dengan penutupan gerbang ini, seluruh 10 slice `EPIC FIN-04` kini telah memiliki arsitektur, kamus data, matriks validasi, transisi status, hak akses, kontrak integrasi, flowchart, dan kriteria penerimaan yang utuh.

**Status Tata Kelola Rilis:** `EPIC FIN-04` berstatus `READY_FOR_DOMAIN_DESIGN` (desain domain selesai), namun **TETAP BERADA DI LUAR** gelombang pengiriman aktif `MVP-1` s.d. `MVP-4`. Pengiriman kemampuan ini dialokasikan ke rilis gelombang tersendiri setelah delivery plan disetujui pemilik produk.

## 66. Functional Requirements Slice Integrasi Baru (S1, S3, S4b, S5, S6)

### 66.1 Serah Terima Tagihan dari Billing (`S1`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-220` | Billing menerbitkan tepat dua baris serah terima `BilArHandoff` untuk tagihan manfaat karyawan yang melebihi plafon: satu baris `PAYER` dan satu baris `EMPLOYEE_BENEFIT` | `EXTEND` |
| `FR-FIN-221` | Serah terima `EMPLOYEE_BENEFIT` wajib membawa `BenefitOwnerId` (Guid stabil pegawai dari HR) dan snapshot relasi `BenefitRelationship` | `EXTEND` |
| `FR-FIN-222` | Nominal piutang pegawai pada serah terima adalah nilai kelebihan di atas plafon yang dihitung Billing; Finance menyalin nominal tersebut apa adanya | `EXISTING / REUSE` |
| `FR-FIN-223` | Registrasi mendaftarkan pegawai dan keluarganya via penjamin instansi internal RS eksisting (`MstCompanyGuarantor`), tanpa membuat enum payment type baru | `EXISTING / REUSE` |

### 66.2 Sinkronisasi Dua Arah Jadwal & Hasil Potongan Payroll HR (`S3`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-224` | Persetujuan perjanjian cicilan otomatis menerbitkan baris input variabel ke HR (`TrxPayrollVariableInput`) dengan `SourceType = 'FinanceReceivableInstallment'` | `MISSING / NEW` |
| `FR-FIN-225` | Finance menerima laporan hasil potongan penggajian dari HR secara otomatis via webhook `POST /receivables/installments/payroll-results` | `MISSING / NEW` |
| `FR-FIN-226` | Pesan hasil pemotongan payroll diproses secara idempoten berbasis pasangan kunci `(InstallmentId, PayrollPeriodId)` | `MISSING / NEW` |
| `FR-FIN-227` | Bila potongan gaji hanya sebagian akibat batas take-home pay minimum di HR, sisa angsuran otomatis dibawa sebagai tunggakan ke periode berikutnya | `MISSING / NEW` |

### 66.3 Penegakan Gerbang Berhenti Kerja HR Offboarding (`S4b`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-228` | HR Offboarding memvalidasi status `TrxExitClearance.IsFinanceCleared` via API clearance Finance `GET /receivables/clearance/{benefitOwnerId}` | `MISSING / NEW` |
| `FR-FIN-229` | Pegawai dengan saldo piutang aktif atau angsuran tertunggak ditolak menyelesaikan exit clearance di HR | `MISSING / NEW` |
| `FR-FIN-230` | HR mengirim notifikasi pemisahan pegawai `TrxEmployeeSeparation` ke Finance saat inisiasi resign/PHK | `MISSING / NEW` |

### 66.4 Koreksi Serah Terima Salah Orang (`S5`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-231` | Koreksi sebelum tagihan final dilakukan langsung di Billing via ganti penanggung pada encounter | `EXISTING / REUSE` |
| `FR-FIN-232` | Koreksi setelah tagihan final dilakukan melalui penerbitan penyesuaian pembalik `BilHandoffAdjustment` (`REVERSAL`) dan serah terima baru oleh Billing | `EXTEND` |
| `FR-FIN-233` | Finance membatalkan kartu piutang lama dan menerbitkan kartu piutang baru atas pegawai yang benar tanpa manipulasi manual identitas debitur | `EXTEND` |
| `FR-FIN-234` | Restitusi potongan gaji yang keliru diselesaikan HR melalui penyesuaian penambah gaji net slip gaji periode depan; Finance tidak mengeluarkan kas manual | `MISSING / NEW` |

### 66.5 Migrasi Saldo Lama Piutang Karyawan Berbasis NIP (`S6`)

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-235` | Unggah berkas impor saldo lama piutang karyawan menggunakan Nomor Induk Pegawai (NIP / `EmployeeNumber`) sebagai kunci identitas bisnis | `EXTEND` |
| `FR-FIN-236` | Sistem memvalidasi keaktifan NIP ke master kepegawaian HR (`MstEmployee`) dan memetakannya otomatis ke `BenefitOwnerId` (Guid) | `MISSING / NEW` |
| `FR-FIN-237` | Baris impor dengan NIP tidak terdaftar atau non-aktif ditolak dengan galat validasi terperinci | `MISSING / NEW` |

## 67. Skenario UAT Integrasi Revisi 18

Nomor kriteria penerimaan terinci merujuk ke `testing/acceptance-test-matrix.md` Bagian `M`.

### 67.1 Jalur Berhasil Integrasi

| # | Skenario | Yang Dilihat Pemilik / Pengguna | Kriteria |
|---:|---|---|---|
| 1 | Tagihan berobat melebihi plafon difinalisasi | Terbit 2 baris serah terima di Billing; Finance otomatis mencatat piutang pegawai dan piutang subsidi RS | `M.1.1`, `M.1.5` |
| 2 | Perjanjian cicilan disetujui pejabat | Baris potongan otomatis tercatat di data variabel gaji HR tanpa input manual ulang | `M.2.1` |
| 3 | Penggajian bulanan HR disahkan | Hasil potongan terkirim otomatis ke Finance; angsuran pegawai tercatat lunas tepat waktu | `M.2.2` |
| 4 | Pegawai resign tanpa piutang | Formulir exit clearance di HR menampilkan status bebas tanggungan dan proses offboarding dapat diselesaikan | `M.3.2` |
| 5 | Migrasi saldo lama dengan data NIP valid | Seluruh baris saldo lama berhasil terimpor dan tertaut ke profil pegawai yang benar di sistem | `M.5.1` |

### 67.2 Jalur Gagal Integrasi

| # | Skenario | Yang Dilihat Pemilik / Pengguna | Kriteria |
|---:|---|---|---|
| 1 | Serah terima pegawai tanpa identitas pegawai sah | Ditolak dengan pesan validasi dan basis data menolak lewat check constraint | `M.1.4` |
| 2 | Gaji tidak cukup menanggung angsuran bulan ini | HR memotong sebagian sesuai batas upah minimum; Finance mencatat sisa sebagai tunggakan periode berikutnya | `M.2.3` |
| 3 | Gangguan jaringan memicu kiriman ulang hasil payroll | Finance menerima pesan duplikat secara aman tanpa memotong saldo piutang dua kali | `M.2.4` |
| 4 | Pegawai berpiutang aktif mencoba exit clearance di HR | Sistem HR menolak dan mengunci penyelesaian offboarding dengan rincian kartu piutang yang menahan | `M.3.1` |
| 5 | Berkas impor saldo lama memuat NIP tidak terdaftar | Baris bermasalah ditolak dengan pesan jelas; batch ditolak atau baris dilaporkan pada daftar galat | `M.5.2` |

## 68. Definition of Done Tambahan Revisi 18

| # | Butir Definition of Done | Bukti yang Menjawabnya |
|---:|---|---|
| 1 | Skema `BilArHandoff` menerima kolom `BenefitOwnerId` dan `BenefitRelationship` tanpa downtime | Migration Billing `AddEmployeeBenefitColumnsToBilArHandoff` |
| 2 | Serah terima porsi pegawai ditegakkan constraint keras database | `CK_FinReceivable_EmployeeBenefit_BenefitOwnerId` |
| 3 | Sinkronisasi dua arah dengan Payroll HR beroperasi secara idempoten | Uji replay payload `(InstallmentId, PayrollPeriodId)` |
| 4 | Exit clearance HR terintegrasi langsung dengan API clearance Finance | Validasi respons `TrxExitClearance.IsFinanceCleared` |
| 5 | Alur koreksi salah orang terbukti tidak mengedit manual identitas debitur | Jejak pembatalan via `BilHandoffAdjustment` |
| 6 | Berkas migrasi saldo lama menolak NIP yang tidak terdaftar di HR | Uji validasi berkas impor NIP |
| 7 | Alur proses integrasi 4 bounded context tergambar jelas dan runtut | `flowcharts/01-alur-piutang-manfaat-karyawan-end-to-end.md` |

## 69. Pertanyaan Terbuka Tersisa Sesudah Revisi 18

| Pertanyaan | Pemilik | Dampak | Status |
|---|---|---|---|
| Master penjamin "RS Benefit" di Administrator (`FIN-OQ-102`) | Administrator + Finance | Pengisian data seeder penjamin internal | Menahan eksekusi seeder; tidak menahan desain |
| Akun beban manfaat karyawan di Accounting (`FIN-OQ-103`) | Accounting + Finance | Format kejadian outbox pelunasan internal (`S7b`) | Menahan pengiriman jurnal ke Accounting; pelunasan internal Finance tetap berjalan |

## 70. Catatan Penyerahan Desain Revisi 18 kepada Pemilik

1. **Kelengkapan Desain Domain Selesai**: Seluruh rantai 10 slice pada `EPIC FIN-04` kini telah memiliki blueprint desain dan spesifikasi kontrak yang lengkap dan terpadu.
2. **Kemandirian Rilis**: Kemampuan ini dirancang untuk dapat diimplementasikan dan dirilis secara independen tanpa mengganggu stabilitas modul-modul yang berada di dalam paket `MVP-1` s.d. `MVP-4`.
3. **Nol Kode & Nol Migrasi Dijalankan**: Seluruh artefak Revisi 18 murni berada di lapisan tata kelola perancangan dan dokumentasi kontrak.



---

# Revisi 19 — `EPIC FIN-04` Plafon Benefit per Orang, Verifikasi Tanggungan, dan Pilihan Pegawai (Desain Draft, Rilis Tersendiri)

```yaml
contract_version: FIN-MVP-1.14
status: draft
owner: Pemilik Finance (Product/Domain), bersama pemilik HR, Billing, dan Registrasi
last_changed_in: Revisi 19 (13 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-204..FIN-DEC-210)
input_hash: 7679cc19709fb946   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 19
input_design: 02-backend-architecture.md bagian R; contracts/integration-contract.md bagian R; contracts/api-contract.md bagian R; contracts/validation-matrix.md bagian R; contracts/state-transition-matrix.md bagian R; contracts/permission-audit-matrix.md bagian R; data/data-dictionary.md bagian 9; 03-frontend-architecture.md bagian 24; flowcharts/02-alur-plafon-benefit-pasien-keluarga.md
naik_dari: FIN-MVP-1.13
```

## 71. Mengapa Revisi Ini Ada

Audit kemampuan 13 Oktober 2026 menemukan bahwa Finance sudah siap mencatat piutang karyawan, tetapi tiga bagian di hulu belum
tersambung: HR belum punya layanan plafon, Registrasi belum menautkan pasien ke pegawai, dan Billing belum membagi dua porsi.
Akibatnya piutang karyawan belum dapat lahir dari kunjungan pasien sungguhan.

**Batas.** Titik mulai: pasien keluarga pegawai datang ke loket Registrasi. Titik akhir: dua serah terima (porsi RS Benefit dan
porsi pegawai) tercatat di Finance dan plafon di HR berkurang tepat sekali. Penagihan, cicilan, potong gaji, dan gerbang berhenti kerja
tetap milik `REV-18` dan tidak diulang.

**Status tata kelola rilis.** `EPIC FIN-04` tetap berada **di luar** `MVP-1` s.d. `MVP-4` dan dikirim sebagai rilis tersendiri.
Dokumen ini `draft` dan **belum boleh diteruskan** ke `plan-module-delivery` sampai kontrak `FIN-INTEGRATION-1.9` disetujui.

## 72. Functional Requirements Revisi 19

Nomor melanjutkan `FR-FIN-237`. Ini menutup gap traceability `G-TR-01` pada roadmap `REV-19`.

### 72.1 Registrasi dan Verifikasi Tanggungan

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-238` | Petugas Registrasi mencari pegawai aktif dengan NIP, NIK, atau nama (minimal 3 karakter, maksimum 20 hasil); NIK tampil tersamar | `MISSING / NEW` |
| `FR-FIN-239` | Sistem menampilkan anggota keluarga aktif milik pegawai beserta status verifikasi tanggungan benefit | `MISSING / NEW` |
| `FR-FIN-240` | Kartu penjamin internal hanya terbit bila anggota keluarga aktif **dan** tanggungan benefit terverifikasi (pegawai sendiri: enrollment aktif); selain itu ditolak dengan alasan dan pasien didaftarkan sebagai Pasien Umum tunai (`FIN-DEC-204`, `209`) | `EXTEND` |
| `FR-FIN-241` | Kartu menyimpan tautan ke pegawai dan anggota keluarga serta kode hubungan yang **ditentukan sistem**, lalu tersalin ke data kunjungan | `EXTEND` |

### 72.2 Enrollment dan Plafon di HR

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-242` | HR mendaftarkan pegawai ke plan benefit dan mengaktifkannya dengan pengaju ≠ penyetuju; saldo awal diambil dari batas plafon plan | `MISSING / NEW` |
| `FR-FIN-243` | HR mendaftarkan dan memverifikasi tanggungan; hubungan dibatasi `CoverageType` plan dan jumlah dibatasi `MaximumDependents` (`FIN-DEC-207`) | `MISSING / NEW` |
| `FR-FIN-244` | Sistem menyediakan sisa plafon **per orang** kepada Billing | `MISSING / NEW` |
| `FR-FIN-245` | Pemakaian dan pengembalian plafon dicatat pada buku mutasi yang hanya menambah, idempoten per serah terima, dan saldo tidak pernah negatif | `MISSING / NEW` |

### 72.3 Billing: Pembagian Porsi dan Pilihan Pegawai

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-246` | Billing membagi porsi yang ditanggung penjamin: porsi RS Benefit = yang terkecil antara cakupan dan sisa plafon; kelebihannya menjadi utang pegawai. Menyempurnakan `FR-FIN-220`..`222` | `EXTEND` |
| `FR-FIN-247` | Baris serah terima bernilai nol tidak diterbitkan. Jumlah baris satu atau dua (ditambah satu baris pasien pulang tanpa bayar bila terjadi). **Mengoreksi** `FR-FIN-220` ("tepat dua baris") | `EXTEND` |
| `FR-FIN-248` | Untuk bagian tagihan pasien di luar cakupan (co-pay, item di luar cakupan), pegawai memilih bayar lunas di kasir atau menjadikannya utang pegawai; kasir mencatat pilihan itu (`FIN-DEC-208`) | `EXTEND` |
| `FR-FIN-249` | Plafon dikurangi di dalam transaksi finalisasi yang sama dengan penerbitan serah terima, dan dikembalikan saat tagihan dikoreksi atau dibatalkan (`FIN-DEC-205`) | `EXTEND` |
| `FR-FIN-250` | Finalisasi ditahan bila plafon tidak terbaca atau orang tidak lagi layak; tidak ada tebakan "semua ditanggung RS" atau "semua ditanggung pegawai" | `EXTEND` |
| `FR-FIN-251` | Pratinjau finalisasi menampilkan pembagian dua porsi dan pilihan pegawai sebelum disahkan | `EXTEND` |
| `FR-FIN-252` | Kunjungan berpenjamin internal dengan penjamin kedua ditolak pada finalisasi karena belum didukung | `EXTEND` |

## 73. Skenario UAT Revisi 19

Nomor kriteria merujuk ke `testing/acceptance-test-matrix.md` Bagian `N`.

### 73.1 Jalur Berhasil

| # | Skenario | Yang Dilihat Pemilik / Pengguna | Kriteria |
|---:|---|---|---|
| 1 | HR mendaftarkan Budi dan anaknya Sari, lalu memverifikasi tanggungan | Enrollment `Active`, Sari `Verified`, saldo per orang tampil | `N.2.1` |
| 2 | Petugas Registrasi mencari "Budi" dan memilih Sari | Kartu internal terbit, hubungan "anak" terisi sistem | `N.1.1`, `N.1.3` |
| 3 | Tagihan Sari Rp 5.000.000 difinalisasi; sisa plafon Rp 3.000.000 | Serah terima: RS Benefit Rp 3.000.000, pegawai Rp 2.000.000; plafon menjadi Rp 0 | `N.4.1`, `N.3.1` |
| 4 | Pegawai menjadikan co-pay Rp 1.000.000 sebagai utang | Piutang pegawai bertambah Rp 1.000.000; tunai Rp 0 | `N.4.3` |
| 5 | Tagihan dikoreksi | Plafon kembali penuh; serah terima pengganti terbit | `N.3.5`, `N.5.1` |

### 73.2 Jalur Gagal

| # | Skenario | Yang Dilihat Pemilik / Pengguna | Kriteria |
|---:|---|---|---|
| 1 | Pak Andi (tidak terdaftar di HR) didaftarkan memakai penjamin internal | Ditolak dengan pesan; jalur Pasien Umum tunai | `N.1.4` |
| 2 | Tanggungan Sari belum diverifikasi | Ditolak dengan pesan berbeda | `N.1.5` |
| 3 | Pegawai tanpa enrollment aktif | Ditolak; Pasien Umum tunai | `N.1.6` |
| 4 | HR tidak terbaca saat finalisasi | Finalisasi ditahan; tidak ada serah terima; plafon tidak berubah | `N.4.7` |
| 5 | Dua finalisasi bersamaan menguras plafon yang sama | Saldo tidak negatif; yang kedua menghitung ulang | `N.3.6` |
| 6 | Finalisasi diulang karena jaringan putus | Tidak ada baris ganda; plafon tidak berkurang dua kali | `N.4.9` |
| 7 | Pilihan utang melebihi sisa tagihan pasien | Ditolak dengan pesan | `N.4.6` |

## 74. Definition of Done Tambahan Revisi 19

| # | Butir Definition of Done | Bukti yang Menjawabnya |
|---:|---|---|
| 1 | Saldo plafon per orang dapat dibaca, dipakai, dan dikembalikan tanpa pernah negatif | Pembacaan mutasi dan rekonsiliasi `N.3.7` |
| 2 | Pengurangan plafon dan penerbitan serah terima berhasil atau gagal bersama | Verifikasi proses bisnis `N.4.10` |
| 3 | Hanya orang yang terdaftar dan terverifikasi di HR yang dapat memakai penjamin internal | `N.1.3`..`N.1.6` |
| 4 | Tidak ada baris serah terima bernilai nol | `N.4.4`, `N.4.5` |
| 5 | Kartu lama tetap terbaca tanpa tautan | `N.1.8` |
| 6 | Pilihan pegawai tercatat dan dapat diaudit | `N.4.3`, kolom `DeferredPatientAmount` |
| 7 | Alur dua porsi, pendaftaran, dan koreksi tergambar runtut | `flowcharts/02-alur-plafon-benefit-pasien-keluarga.md` |
| 8 | `dotnet build` aplikasi backend lulus dan migration 1-4 (lihat arsitektur `R.8`) siap diterapkan pemilik | Laporan task tracked; **NOT RUN** sampai pemilik meminta |

## 75. Pertanyaan Terbuka Sesudah Revisi 19

| Pertanyaan | Pemilik | Dampak | Status |
|---|---|---|---|
| Persetujuan `FIN-INTEGRATION-1.9` dan kontrak turunan | Finance + HR + Billing + Registrasi | **Memblokir** `BE-FIN-103`, `104`, `106`, `107`, `108` (`FIN-OQ-105` menunggu persetujuan) | Draft ditulis |
| Siapa yang boleh mencatat pilihan pegawai, dan apakah persetujuan pegawai dicatat bila pasien bukan pegawai (`FIN-OQ-108`) | Billing + Finance | Isian tambahan dan butir hak akses; **tidak** memblokir `BE-FIN-105` | `OPEN` |
| Kategori benefit untuk layanan RS dan pemetaan teks hubungan keluarga (`FIN-OQ-109`) | HR | Aturan penanda enrollment layanan RS dan kode hubungan; usulan baseline tersedia | `OPEN` |
| Bentuk mesin potongan payroll HR (`FIN-OQ-106`) | HR / Payroll | **Memblokir** `BE-FIN-110` | `OPEN` |
| Master "RS Benefit" (`FIN-OQ-102`) dan akun beban (`FIN-OQ-103`) | Administrator, Accounting | Seeder penjamin internal; jurnal pelunasan internal | `OPEN` (tidak berubah) |

## 76. Catatan Penyerahan Desain Revisi 19 kepada Pemilik

1. **Status `draft`.** Tidak ada kontrak yang ditandai `approved`. Persetujuan tetap tindakan manusia.
2. **Nol kode dan nol migration.** Seluruh artefak Revisi 19 berada di lapisan dokumentasi desain.
3. **Satu koreksi atas kontrak yang sudah disetujui:** §`P.1` menyebut "tepat dua baris"; basis data menolak baris bernilai nol, sehingga
   yang benar adalah satu atau dua baris (`FIN-DEC-210`). Mohon dinyatakan eksplisit saat persetujuan.
4. **Satu tafsiran yang perlu dikonfirmasi:** jawaban "bisa keduanya" dan "pegawai bisa memilih bayar lunas di kasir atau jadi utang" dibaca
   sebagai pilihan pegawai atas bagian di luar kelebihan plafon, dengan nominal bebas antara 0 dan seluruhnya (`FIN-DEC-208`).
5. **Blueprint HR belum diselaraskan.** `docs/module-blueprints/human-resource` masih mencatat slice Benefit `S-D3` sebagai `BLOCKED`;
   pembukaannya (`FIN-DEC-206`) perlu dicatat di sana oleh pemilik blueprint HR.


---

# Revisi 20 — `EPIC FIN-04` Jembatan Manual Potong Gaji (Desain Draft)

```yaml
contract_version: FIN-MVP-1.15
status: approved
approved_by: Pemilik Finance, HR, dan Billing (pengguna sesi); konfirmasi pemilik Registrasi belum turun
approved_at: 2026-10-13
owner: Pemilik Finance (Product/Domain), bersama pemilik HR dan Billing
last_changed_in: Revisi 20 (13 Oktober 2026)
input_revision: 00-interview-decisions.md (FIN-DEC-214..FIN-DEC-222)
input_hash: 2371839c76af42b3   # SHA-256 (16 karakter pertama) berkas ini sebelum amandemen Revisi 20
input_design: 02-backend-architecture.md bagian S; contracts bagian S; data/data-dictionary.md bagian 10; 03-frontend-architecture.md bagian 25; flowcharts/03-alur-jembatan-manual-potong-gaji.md
naik_dari: FIN-MVP-1.14
```

## 77. Batas

**Titik mulai:** perjanjian cicilan disetujui dan angsuran terjadwal pada satu periode. **Titik akhir:** hasil potongan periode itu
tercatat, saldo piutang dan angsuran berubah, tunggakan dilimpahkan. Berlaku **sampai** mesin payroll HR aktif (`FIN-DEC-214`, `222`).
**Penggantinya selama mesin belum ada** adalah jembatan ini sendiri; setelah mesin aktif, hasil otomatis `FIN-DEC-191` mengambil alih.

## 78. Functional Requirements Revisi 20

| # | Functional requirement | Disposisi |
|---:|---|---|
| `FR-FIN-253` | Finance melihat dan mengekspor jadwal potongan per periode (Excel, PDF), termasuk tunggakan yang dilimpahkan | `MISSING / NEW` |
| `FR-FIN-254` | Finance mengunggah berkas hasil potongan per periode; sistem memvalidasi tiap baris (kode angsuran dan NIP cocok, periode benar, status sesuai nominal, tanpa duplikat) | `MISSING / NEW` |
| `FR-FIN-255` | Batch hanya dapat diajukan bila lengkap, seluruh baris valid, total kontrol cocok, dan ada nomor serta bukti laporan penggajian | `MISSING / NEW` |
| `FR-FIN-256` | Pengesah berbeda dari pengaju; pengesahan menerapkan seluruh baris dalam satu transaksi memakai inti pencatatan yang sama dengan jalur otomatis | `EXTEND` |
| `FR-FIN-257` | Koreksi berotorisasi pejabat dengan alasan, menerapkan selisih termasuk pembalikan, hanya bila angsuran berikutnya belum menerima hasil | `MISSING / NEW` |
| `FR-FIN-258` | Nilai peralihan ke mesin menentukan jalur: manual untuk periode sebelumnya, mesin untuk periode itu dan sesudahnya | `MISSING / NEW` |
| `FR-FIN-259` | Pilihan utang pada pasien bukan pegawai wajib mencatat nama pemberi persetujuan | `EXTEND` |
| `FR-FIN-260` | Penerima hasil potongan menerima `PayrollRunId` kosong hanya dari pengesahan batch; panggilan langsung tanpa `PayrollRunId` ditolak | `EXTEND` |

## 79. Skenario UAT

| # | Jalur | Skenario | Yang dilihat | Kriteria |
|---:|---|---|---|---|
| 1 | Berhasil | Ekspor jadwal September | Budi terutang Rp 3.000.000 (termasuk tunggakan Rp 2.000.000) | `O.1.1` |
| 2 | Berhasil | Unggah, ajukan, sahkan batch September | Saldo berubah sekaligus; sisa terlimpah ke Oktober | `O.2.1`, `O.2.6` |
| 3 | Berhasil | Koreksi Rp 1.500.000 → Rp 1.200.000 | Piutang naik Rp 300.000; tunggakan Oktober Rp 1.800.000 | `O.3.1` |
| 4 | Gagal | Berkas tanpa angsuran Ani | Tidak dapat diajukan; Ani tampil di daftar belum ada | `O.2.2` |
| 5 | Gagal | Pengaju mencoba mengesahkan | Ditolak | `O.2.4` |
| 6 | Gagal | Unggah manual untuk periode yang ditangani mesin | Ditolak | `O.4.1` |
| 7 | Gagal | Anak berobat, utang tanpa nama pemberi persetujuan | Finalisasi ditolak | `O.5.1` |

## 80. Definition of Done Tambahan Revisi 20

| # | Butir | Bukti |
|---:|---|---|
| 1 | Jalur manual dan jalur otomatis memakai satu inti pencatatan | Review diff: `ApplyResultCoreAsync` dipanggil keduanya |
| 2 | Pengesahan batch atomik | `O.2.6` |
| 3 | Pengaju ≠ pengesah ditegakkan service dan database | `O.2.4` |
| 4 | Peralihan menolak jalur yang salah di kedua arah | `O.4.1`, `O.4.2` |
| 5 | Migration 5 dan 6 siap diterapkan pemilik | Laporan task; **NOT RUN** sampai pemilik meminta |

## 81. Pertanyaan Terbuka

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| `FIN-OQ-111` nilai persen batas potongan dan dasar "gaji bersih" | HR | Prosedur penggajian dan mesin; **bukan** desain jembatan |
| Konfirmasi pemilik Billing atas `FIN-DEC-218` | Billing | Implementasi isian persetujuan |

## 82. Catatan Penyerahan

1. Seluruh Revisi 20 berstatus **draft**; persetujuan tetap tindakan pemilik.
2. Revisi 20 **mengoreksi dua bagian kontrak yang sudah disetujui** (`payrollRunId` opsional dan isian persetujuan). Mohon dinyatakan eksplisit saat persetujuan.
3. Batas 2.000 baris per berkas adalah pilihan desain agen; dapat diubah saat persetujuan.

---

# Revisi 22 (3 November 2026) — Benefit RS: Pengajuan sampai Penjamin Pasien Siap Dipakai

```yaml
last_changed_in: FIN-MVP-1.16
status: approved
owner: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_by: Pemilik Finance, HR, dan Registrasi (pengguna sesi)
approved_at: 2026-11-03
input_revision: 00-interview-decisions.md FIN-DEC-231..257; requirement-completeness-assessment.md FIN-RCG-001 rev 2;
  02-backend-architecture.md V; 03-frontend-architecture.md 26; contracts V; testing V
backend_commit_sha: ba312826
frontend_commit_sha: fa7eb8d7
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN (alasan: 02-backend-architecture.md V)
```

## 83. Identitas dan ringkasan

| Field | Nilai |
|---|---|
| Produk | Quilvian V2 |
| Modul | Finance Management (`FIN-BP-001`), titik sentuh HR Benefit, Patient Management, Registrasi |
| Repository target | `NewQuilvianSystemBackend` (`Yasmina`), `QuilvianSystemFrontendDev` (`yasmina`) |
| Cakupan satu baris | Benefit RS diajukan sekali, disetujui HRD, aktif sesuai tanggal efektif, dan kartu penjaminnya tersedia sendiri di data pasien yang terbukti orang yang sama |

**Ringkasan eksekutif.** Hari ini karyawan dan dokter tetap yang sudah disetujui benefitnya tetap tidak bisa memakai
Benefit RS di loket: enrollment berhenti di Draft, persetujuan HRD tidak mengaktifkan, dan kartu penjamin pasien harus
didaftarkan manual — dan form manualnya gagal. Revisi ini menutup rantai itu tanpa mengorbankan keamanan identitas:
kartu hanya dipasang ke pasien yang terbukti sama, dan dicek ulang saat kunjungan.

## 84. Masalah produk dan visi

| Kondisi sekarang | Bukti |
|---|---|
| "Simpan Draft" membuat Draft; Ajukan adalah langkah terpisah | `EmployeeBenefitEnrollmentService.CreateAsync` baris 341; capability map `FIN-CAP-086` |
| Setujui tidak mengaktifkan; Aktifkan manual tanpa cek tanggal | `FIN-CAP-087` |
| Tidak ada penjadwal; status `Expired` tidak pernah diisi | `FIN-CAP-088` |
| Kartu internal pasien tidak pernah dibuat otomatis | `FIN-CAP-095` |
| Modal Daftarkan Penjamin tidak mengirim identitas HR → 422; pesannya hilang | `FIN-CAP-098`, `099`; `FIN-DEC-248` |
| Dokter tamu diterima sejak `e5fc5888` | `FIN-CAP-090`, `091`; `FIN-DEC-247` |

**Visi (rantai data).** Enrollment HR (pemilik = `WorkforceProfileId`) → Active dengan saldo awal → catatan hasil
sinkronisasi → kartu penjamin pasien (pasien kanonik, NIK + tanggal lahir + KTP/NIK) → snapshot penanggung kunjungan →
Billing membaca plafon HR aktual.

## 85. Batas MVP dan pelaku

**Titik mulai.**
1. Staf HR membuka modal Pendaftaran Benefit Pegawai Baru.
2. Penerima adalah karyawan atau dokter tetap aktif di HR.

**Titik akhir.**
1. Kunjungan pasien terdaftar dengan kartu "Benefit Karyawan RS" tanpa pendaftaran kartu manual, atau sistem menyatakan
   dengan jelas mengapa belum (menunggu pasien, ditahan, gagal sementara, dicabut).
2. Billing membaca plafon HR seperti sekarang. Tidak ada piutang, kwitansi, atau pelunasan yang dibuat revisi ini.

| Pelaku | Tanggung jawab di MVP |
|---|---|
| Staf HR | Mengajukan benefit |
| HRD | Menyetujui, mengaktifkan manual bila perlu, membatalkan, Sinkronkan ulang |
| Petugas Registrasi | Meninjau kasus menunggu/ditahan, mencabut kartu salah pasien, mendaftarkan kartu manual (termasuk keluarga) |
| Kasir | Tidak berubah; ganti penanggung kini menolak kartu otomatis yang identitasnya berubah |
| Sistem (akun layanan) | Aktivasi terjadwal, sinkronisasi, rekonsiliasi |

## 86. Pemilihan kemampuan

| Kemampuan `MUST HAVE` | ID kemampuan asal | Slice |
|---|---|---|
| Ajukan Benefit atomik | `FIN-CAP-086` | `S1` |
| Setujui yang mengaktifkan | `FIN-CAP-087` | `S2` |
| Aktivasi terjadwal | `FIN-CAP-088` | `S3` |
| Hanya karyawan dan dokter tetap | `FIN-CAP-090`, `091` | `S4` |
| Sinkronisasi kartu otomatis | `FIN-CAP-093`, `094`, `095`, `096`, `100` | `S5a` |
| Status sinkronisasi untuk HRD dan Registrasi | `FIN-CAP-089`, `096` | `S5b` |
| Batal dan pencabutan mengikuti | `FIN-CAP-096` | `S6` |
| Modal Daftarkan Penjamin internal + 422 spesifik | `FIN-CAP-098`, `099` | `S7` |
| Status benefit hidup di tab | `FIN-CAP-097` | `S8` |
| Cek ulang identitas saat kunjungan | `FIN-CAP-102` | `S9` |

| Ditunda | Alasan tidak memblokir | Pengganti selama MVP |
|---|---|---|
| Kartu keluarga otomatis | `FIN-DEC-241` | Petugas mendaftarkan kartu keluarga lewat Daftarkan Penjamin (pemilih HR + anggota keluarga) |
| Pilihan kartu bila pasien punya lebih dari satu kartu internal (`FIN-OQ-128`) | Sinkronisasi tidak menciptakan keadaan itu (`FIN-DEC-251`) | Petugas memilih kartu di tabel penjamin langkah pembayaran |
| Validasi kartu pada kunjungan warisan bayi baru lahir (`FIN-OQ-129`) | Perilaku lama, tidak diubah | Perilaku sekarang |
| Pemasangan untuk enrollment yang aktif sebelum `ActivationCutoffUtc` | Larangan perubahan data pasien massal | Sinkronkan ulang per enrollment oleh HRD |

## 87. Alur bisnis target

1. Staf HR memilih penerima dari HR, program, dan tanggal, lalu menekan **Ajukan Benefit** → Diajukan.
2. HRD menekan **Setujui** → Aktif bila tanggal mulai tiba; selain itu Disetujui.
3. Pada tanggal mulai, penjadwal mengaktifkan enrollment yang Disetujui.
4. Sesudah aktif, sistem mencari tepat satu pasien yang terbukti sama dan memasang atau memakai ulang kartu.
5. Bila tidak yakin, hasilnya menunggu atau ditahan; Registrasi meninjau, HRD menekan Sinkronkan ulang.
6. Petugas Registrasi melihat kartu dan status benefit hidup di tab Penjamin Perusahaan.
7. Saat kunjungan didaftarkan, kartu otomatis dicek ulang identitasnya; bila cocok, kunjungan memakai benefit.
8. Billing membaca plafon HR seperti sekarang.

## 88. Epic dan functional requirement

### EPIC FIN-25 — Benefit RS dari Pengajuan sampai Penjamin Pasien

| FR | Requirement | Disposisi | Rujukan |
|---|---|---|---|
| `FR-FIN-261` | Ajukan Benefit membuat enrollment `Submitted` dalam satu operasi; tanpa Draft sisa saat gagal | `EXTEND` | `FIN-DES-109`; api V.1 |
| `FR-FIN-262` | Setujui mengaktifkan dalam transaksi yang sama bila tanggal mulai tiba; kegagalan syarat membatalkan persetujuan | `EXTEND` | `FIN-DES-110` |
| `FR-FIN-263` | Penjadwal mengaktifkan `Approved` pada tanggal mulai; Aktifkan manual menolak tanggal depan | `MISSING / NEW` | `FIN-DES-111`; `FIN-VAL-291` |
| `FR-FIN-264` | Dokter tamu tidak dapat menjadi penerima di jalur mana pun | `EXTEND` (perbaikan) | `FIN-DES-123` |
| `FR-FIN-265` | Sinkronisasi memasang kartu `SYS-RS-BENEFIT` hanya ke tepat satu pasien yang NIK, tanggal lahir, dan jenis ID KTP/NIK-nya cocok; kartu pemilik sama dipakai ulang; kartu orang lain ditahan | `MISSING / NEW` | `FIN-DES-112..116` |
| `FR-FIN-266` | HRD melihat status sinkronisasi dan dapat Sinkronkan ulang | `MISSING / NEW` | `FIN-DES-121` |
| `FR-FIN-267` | Registrasi punya daftar kerja kasus menunggu/ditahan tanpa data pasien | `MISSING / NEW` | `FIN-DES-120` |
| `FR-FIN-268` | Batal menonaktifkan kartu tercatat; kartu yang dicabut tidak dipasang ulang otomatis | `MISSING / NEW` | `FIN-DES-117`, `118` |
| `FR-FIN-269` | Modal Daftarkan Penjamin internal memakai pemilih HR dan payload canonical; galat 422 tampil spesifik | `EXTEND` (perbaikan) | `FIN-DES-124`; frontend 26 |
| `FR-FIN-270` | Tab Penjamin Perusahaan menampilkan status dan masa berlaku benefit langsung dari HR | `EXTEND` | `FIN-DES-119` |
| `FR-FIN-271` | Kunjungan dengan kartu otomatis menolak bila identitas pasien tidak lagi cocok | `EXTEND` | `FIN-DES-122`, `126` |

Tidak ada FR berstatus `OPEN DECISION`. `FIN-DES-126` (envelope galat loket) adalah pilihan desain yang disetujui
bersama dokumen ini, bukan keputusan bisnis yang menggantung.

## 89. Model status, arsitektur, API, dan kewenangan

| Topik | Rujukan |
|---|---|
| Model status enrollment dan catatan sinkronisasi | `contracts/state-transition-matrix.md` V.1, V.2. Invariant: tidak ada `Approved` yang gagal `Active` karena syarat; saldo awal sekali; kartu hanya ke tepat satu pasien terbukti |
| Sasaran arsitektur (pakai ulang / perluas / baru) | `02-backend-architecture.md` V.3, V.6, V.7. Baru: `PatEmployeeBenefitCardSync`, dua penjadwal, satu controller, satu antarmuka |
| Sasaran kemampuan API | `contracts/api-contract.md` V.1–V.4; endpoint baru berlabel **Rencana (belum tersedia)** |
| Matriks kewenangan | `contracts/permission-audit-matrix.md` V.2–V.4; izin baru `EmployeeBenefitEnrollment : SyncPatientCard`, `EmployeeBenefitCardSync : Read` |

## 90. Batas integrasi, billing, regulasi, dan non-fungsional

| Batas | Isi |
|---|---|
| Billing dan Finance | Revisi ini **MUST NOT** memotong plafon, membuat Invoice, Finance AR, kwitansi, atau melunasi piutang; **MUST NOT** mengubah refill plafon bulanan atau angsuran |
| Master pasien | **MUST NOT** membuat atau menggabung pasien |
| Privasi | NIK, tanggal lahir, dan tautan pegawai↔pasien tidak masuk log; daftar kerja dan ringkasan HRD tanpa data pasien |
| Atomicity | Ajukan dan Setujui+aktif masing-masing satu transaksi Serializable dengan kunci advisory |
| Konkurensi | `RowVersion` pada enrollment dan catatan sinkronisasi; kunci per enrollment dan per pasien |
| Ketahanan | Rekonsiliasi berkala; tidak ada pekerjaan hilang saat server mulai ulang |
| Waktu | Tanggal operasional WIB (`AppDateTimeHelper`) untuk tanggal mulai dan tanggal pelayanan |
| Koreksi | Batal dan pencabutan tidak menghapus apa pun |

## 91. Skenario UAT

Rincian dan buktinya di `testing/acceptance-test-matrix.md` bagian V.

| Slice | Berhasil | Gagal |
|---|---|---|
| `S1` | V.1.1 Ajukan → Diajukan | V.1.2 program kosong ditolak, nol baris; V.1.3 klik ganda 409 |
| `S2` | V.2.1 Setujui → Aktif | V.2.2 irisan periode → tetap Diajukan |
| `S3` | V.2.3 penjadwal mengaktifkan pada tanggal mulai | V.2.7 Aktifkan manual sebelum tanggal ditolak |
| `S4` | V.3.2 dokter tetap tanpa `EmployeeId` diterima | V.1.4 dokter tamu ditolak |
| `S5a` | V.3.1 kartu terpasang sekali | V.3.4 Gilang tidak menerima kartu Rendy; V.3.7 kartu orang lain → ditahan |
| `S5b` | V.3.15 daftar kerja berisi tanpa data pasien | V.3.15 tanpa izin 403 |
| `S6` | V.3.12 batal menonaktifkan kartu | V.3.11 kartu dicabut tidak dipasang ulang |
| `S7` | V.4.2 simpan dengan penerima HR | V.4.3 422 tampil spesifik |
| `S8` | V.4.6 status Aktif tampil | V.4.6 HR tidak terbaca → tidak tampak aktif |
| `S9` | V.4.9 kunjungan memakai kartu otomatis yang sah | V.4.7 identitas berubah → kartu ditolak |

## 92. Definition of Done Revisi 22

| # | Butir | Bukti |
|---:|---|---|
| 1 | Tombol "Ajukan Benefit" dan satu permintaan Ajukan | V.1.1; review diff FE |
| 2 | Ajukan atomik, tanpa Draft sisa | V.1.2 |
| 3 | Setujui mengaktifkan bila tanggal tiba; gagal syarat → tetap Diajukan | V.2.1, V.2.2 |
| 4 | Tanggal depan tidak aktif sebelum waktunya | V.2.3, V.2.7 |
| 5 | Saldo awal tidak pernah diatur ulang | V.2.5, V.2.9 |
| 6 | Dokter tamu ditolak; test 19 Oktober lulus | V.1.4, V.4.11 |
| 7 | Kartu hanya ke tepat satu pasien terbukti; tidak ada kartu ganda | V.3.1, V.3.4, V.3.7, V.3.8 |
| 8 | Sinkronisasi gagal tidak membatalkan aktivasi; pulih otomatis | V.3.9, V.3.10 |
| 9 | Batal dan pencabutan tidak menghapus | V.3.11, V.3.12 |
| 10 | Modal Daftarkan Penjamin internal tanpa 422 palsu; 422 asli tampil spesifik | V.4.2, V.4.3 |
| 11 | Tab menampilkan status benefit hidup | V.4.6 |
| 12 | Kunjungan menolak kartu otomatis yang identitasnya berubah | V.4.7 |
| 13 | Nol mutasi plafon, invoice, piutang, kwitansi | V.3.18 |
| 14 | Butir menu `SCR-BRS-06` terdaftar dan terjaga izin | Review `menu-items.jsx` |
| 15 | Migration `AddPatEmployeeBenefitCardSync` siap diterapkan tim | Laporan task; **NOT RUN** sampai pemilik meminta |
| 16 | Syarat rilis `R-1`..`R-4` terpenuhi | Konfirmasi pemilik |

## 93. Urutan pengiriman

| Gelombang | Isi | Alasan urutan |
|---|---|---|
| `MVP-17` | `S1`, `S2` (dengan titik panggil sinkronisasi berupa antarmuka tanpa implementasi aktif), `S4`, `S7`, `S8` | Tidak bergantung pada tabel baru; langsung menghapus Draft, mengaktifkan saat Setujui, dan memperbaiki 422 |
| `MVP-18` | Migration; `S5a`, `S6`, `S9`, `S3`; `S5b` | Bergantung pada tabel catatan sinkronisasi (`R-3`); `S9` dan `S6` membaca catatan itu; `S3` dirilis bersama agar aktivasi terjadwal langsung memicu sinkronisasi |
| `POST-MVP` | Kartu keluarga otomatis, `FIN-OQ-128`, `FIN-OQ-129` | Ditunda pemilik |

## 94. Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| `FIN-DES-126`: envelope galat jalur loket 400 (usulan) atau disamakan 422 | Registrasi | Tidak memblokir desain; wajib dipilih saat persetujuan, sebelum task `S9` |
| `FIN-OQ-121`: konfirmasi registry bahwa `PatEmployeeBenefitCardSync` di `PatientManagement/MasterData` tercakup baris `Pat` | Pemilik registry | **Memblokir implementasi `MVP-18`** (`QBE-MOD-002`); tidak memblokir `MVP-17` |
| `FIN-OQ-127`: enrollment `Approved` yang periodenya sudah lewat | HR | Tidak |
| Syarat rilis `R-1` (data dokter tamu), `R-2` (format NIK) | HR, Registrasi | Memblokir rilis `S4` dan `S5a`, bukan development |

## 95. Catatan penyerahan

1. Seluruh Revisi 22 berstatus **draft**; persetujuan tetap tindakan pemilik.
2. Revisi 22 **menggantikan** `FIN-VAL-271` dan butir uji `N.2.2` atas keputusan `FIN-DEC-233`. Mohon dinyatakan eksplisit saat persetujuan.
3. Label "Revisi 21" sudah dipakai dua kali tanpa tercatat di manifest (kamus data bagian 11, arsitektur bagian T). Revisi ini memakai nomor 22; manifest dicatat ulang.


---

# Revisi 23 (9 November 2026) — Penampung Data PO/GR dari BLM

```yaml
last_changed_in: FIN-MVP-1.17 (putaran 2)
status: approved   # 2026-11-09, pemilik (pengguna sesi), termasuk FIN-DES-141
input_revision: 00-interview-decisions.md (FIN-DEC-258..278); 02-backend-architecture.md bagian W; data/data-dictionary.md bagian 13
```

## 96. Identitas dan ringkasan

| Field | Nilai |
|---|---|
| Produk | Quilvian V2 |
| Modul | Finance Management (`FIN-BP-001`), subdomain Purchasing |
| Repository target | `NewQuilvianSystemBackend` (`Yasmina`); `QuilvianSystemFrontendDev` (`yasmina`), satu komponen |
| Cakupan satu baris | Quilvian dapat menyimpan PO/GR kiriman BLM dengan identitas, snapshot produk, dan konversi satuan per produk, lalu menghitung penerimaan sah dan status PO dengan benar, tanpa mengubah dokumen lama |

**Ringkasan eksekutif.** BLM akan menjadi sumber utama PO dan GR (`FIN-DEC-261`). Pemilik meminta tabel penampung lebih
dulu, integrasinya menyusul. Revisi ini menambah penanda sumber, identitas BLM, snapshot konversi satuan per produk,
kondisi barang, kotak masuk, pemetaan supplier, konflik, dan pembatalan eksternal; menambah penghitung penerimaan untuk PO
BLM; dan membuat layanan GR menolak perubahan lokal atas dokumen BLM.

## 97. Masalah produk dan batas MVP

| Hal | Isi |
|---|---|
| Masalah | Tabel PO/GR tidak bisa membedakan dokumen BLM, tidak menyimpan identitas BLM, tidak mengenal barang rusak atau menunggu periksa, dan menjumlah kuantitas tanpa memperhatikan satuan. Contoh: PO 1 BOX berisi 12 PCS dengan GR 6 PCS akan terbaca "6 dari 1, sudah penuh" |
| Titik mulai MVP | Migration `AddFinPurchasingBlmStaging` diterapkan ke database, lalu aplikasi baru diaktifkan |
| Titik akhir MVP | Semua tabel dan constraint ada; dokumen lama tetap `QUILVIAN` dan berperilaku sama; penghitung memberi status benar untuk contoh pemilik (W.T5..W.T12); GR lokal atas dokumen BLM ditolak 409; panel kemajuan menampilkan satuan dasar untuk PO BLM |
| Pelaku | Tidak ada pelaku baru |
| Di luar MVP | Penerima kiriman BLM, autentikasi, pengolah, layar pemetaan dan konflik, Monitoring Sinkronisasi, penyembunyian tombol untuk dokumen BLM, gerbang Tukar Faktur, alokasi invoice multi-GR |

## 98. Epic dan functional requirement

**`EPIC FIN-26` — Penampung Data Purchasing BLM.** Disposisi: `EXTEND` dan `MISSING / NEW`.

| ID | Requirement yang dapat diuji | Disposisi | Asal |
|---|---|---|---|
| `FR-FIN-272` | PO dan GR menyimpan sistem sumber; dokumen lama otomatis `QUILVIAN` | `EXTEND` | `FIN-DEC-265`, `FIN-DES-128` |
| `FR-FIN-273` | PO, item PO, GR, dan item GR menyimpan identitas BLM unik per sistem sumber; baris GR dicocokkan ke item PO lewat identitas item BLM | `EXTEND` | `FIN-DEC-263`, `275` |
| `FR-FIN-274` | Item PO BLM menyimpan ID dan kode produk BLM serta snapshot nama, kategori, satuan, kuantitas, isi per satuan, dan satuan dasar | `EXTEND` | `FIN-DEC-274`, `275`, `276` |
| `FR-FIN-275` | Baris GR BLM menyimpan kondisi, kuantitas dan satuan asli, faktor konversi yang dipakai, hasil normalisasi, dan jumlah sah | `EXTEND` | `FIN-DEC-268`, `276` |
| `FR-FIN-276` | Kotak masuk menyimpan setiap kiriman BLM dan menolak nomor kejadian ganda | `MISSING / NEW` | `FIN-DEC-261` |
| `FR-FIN-277` | Pemetaan supplier BLM ke `MstSupplier`, satu aktif per supplier BLM | `MISSING / NEW` | `FIN-DEC-263` |
| `FR-FIN-278` | Konversi satuan tidak dipelihara di Quilvian dan tidak pernah bernilai bawaan 1; konversi yang tidak pasti menjadi konflik `CONVERSION_UNRESOLVED` | `MISSING / NEW` | `FIN-DEC-276` |
| `FR-FIN-279` | Konflik sinkronisasi tercatat beserta penyelesaiannya, tanpa pembalikan otomatis | `MISSING / NEW` | `FIN-DEC-264` |
| `FR-FIN-280` | Pembatalan PO/GR lintas sistem tercatat dengan kategori, alasan, pelaku, dan status | `MISSING / NEW` | `FIN-DEC-262` |
| `FR-FIN-281` | Dokumen lama: perilaku buat, ubah, batal GR dan status PO tidak berubah; field respons lama tidak berubah | `EXISTING / REUSE` | `FIN-DEC-277` |
| `FR-FIN-282` | Status PO BLM dihitung dari jumlah sah ternormalisasi per item; `FULLY_RECEIVED` hanya bila setiap item terpenuhi dan semua konversi pasti | `MISSING / NEW` | `FIN-DEC-268`, `277`, `FIN-DES-142` |
| `FR-FIN-283` | Buat, ubah, batal GR lewat Quilvian untuk dokumen BLM ditolak 409 | `EXTEND` | `FIN-DEC-265`, `FIN-DES-141` |
| `FR-FIN-284` | Respons PO/GR dan kemajuan item memuat field tambahan; panel kemajuan menampilkan satuan dasar untuk PO BLM | `EXTEND` | `FIN-DEC-273`, `FIN-DES-139` |

## 99. Arsitektur, status, dan kewenangan

Arsitektur: `02-backend-architecture.md` W. Kolom: `data/data-dictionary.md` 13. Status: `contracts/state-transition-matrix.md`
W (termasuk W.4 status PO BLM). Validasi: `FIN-VAL-300`..`316`. API: `contracts/api-contract.md` W. Tidak ada endpoint dan
butir izin baru.

## 100. Batas non-fungsional

| Batas | Isi |
|---|---|
| Kompatibilitas | Field respons lama tetap; field baru boleh kosong |
| Rilis | Satu paket: model, konfigurasi, migration dan `ModelSnapshot`, service, DTO, Frontend. Database dulu, lalu aplikasi (`FIN-DEC-273`) |
| Presisi | Satuan dasar `numeric(18,6)`; pembagian ke satuan PO hanya untuk tampilan |
| Riwayat | Snapshot produk dan konversi per baris; perubahan master BLM tidak mengubah PO/GR yang sudah tercatat |
| Privasi | `PayloadJson` dan `CancelledBy` sensitif; tanpa data pasien |
| Database | Migration aditif, tanpa backfill, dapat dimundurkan |

## 101. Skenario UAT

Rincian di `testing/acceptance-test-matrix.md` bagian W.

| Kemampuan | Berhasil | Gagal |
|---|---|---|
| Dokumen lama | W.T1..W.T4 | — |
| Penerimaan BLM | W.T5 (sebagian), W.T6 (penuh), W.T9 (GR dalam BOX) | W.T7 menunggu periksa, W.T8 rusak, W.T10 konversi tidak pasti, W.T12 satu item belum diterima |
| Pembatalan | W.T11 | — |
| Penjaga | — | W.T13 409; W.T14..W.T17 constraint |
| Mundur | W.T18 | — |

## 102. Definition of Done Revisi 23

| # | Butir | Bukti |
|---:|---|---|
| 1 | Empat model diperbarui dan empat model baru sesuai kamus data 13 | Review diff |
| 2 | Delapan konfigurasi EF memuat check, index, presisi, dan FK | Review diff |
| 3 | Empat `DbSet` terdaftar | Review diff |
| 4 | `PurchasingReceiptQuantityCalculator` dan cabang BLM `RecomputePurchaseOrderStatus` | Review diff; W.T5..W.T12 |
| 5 | Penjaga 409 di `CreateAsync`, `UpdateAsync`, `CancelAsync` | W.T13 |
| 6 | DTO dan `ItemProgress` mendapat field tambahan; panel kemajuan diperbarui | Review diff BE dan FE; W.T4 |
| 7 | Migration dan `ModelSnapshot` dibangkitkan, direview, diterapkan pada database uji **atas wewenang terpisah** | W.T1, W.T2 |
| 8 | `dotnet build` lulus **atas wewenang terpisah** | Keluaran build |
| 9 | Langkah mundur teruji | W.T18 |
| 10 | Laporan task tracked ada | `task/report/backend/<TASK-ID>.md` dan `task/report/frontend/<TASK-ID>.md` |

## 103. Urutan pengiriman

| Gelombang | Isi | Alasan urutan |
|---|---|---|
| `MVP-19` | `FR-FIN-272`..`284` dalam satu paket rilis | Saling bergantung; model tanpa migration memecah query PO/GR (`FIN-DES-138`) |
| `POST-MVP` | Integrasi BLM (penerima kiriman, autentikasi, pengolah), layar pemetaan dan konflik, Monitoring Sinkronisasi, penyembunyian tombol, gerbang Tukar Faktur, alokasi invoice multi-GR dalam satuan dasar | Menunggu `FIN-OQ-141` |

## 104. Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| Persetujuan desain Revisi 23 putaran 2 | Product Owner Finance | **Selesai** 9 November 2026 |
| Wewenang membangkitkan dan menerapkan migration serta menjalankan build | Product Owner dan pemilik database | **Memblokir DoD 7–8 dan rilis `MVP-19`**; tidak memblokir penulisan kode di branch kerja selama tidak dirilis |
| `FIN-OQ-141`: kontrak Tim BLM, termasuk isi per satuan dan satuan dasar per item | Tim BLM | Tidak untuk `MVP-19`. **Dijawab sebagian sisi Quilvian** 10 November 2026 (`FIN-DEC-282`..`285`); tetap `OPEN` menunggu komitmen tertulis, kontrak, dan jadwal Tim BLM. Audit teknis BLM 10 November 2026: tersedia sebagian, perlu pengembangan (`FIN-DEC-289`..`291`) |
| `FIN-OQ-144`: cara mengisi pemetaan supplier | Finance dan Tim BLM | Tidak. **Dijawab** 10 November 2026 (`FIN-DEC-281`), dipersempit `FIN-DEC-287` (NPWP ditunda) |

## 105. Catatan penyerahan

1. Revisi 23 putaran 2 **disetujui** pemilik pada 9 November 2026 ("saya setujui, lakukan plan-module-delivery"), termasuk `FIN-DES-141`.
2. Putaran 2 menerapkan `FIN-DEC-273`..`278`: tabel pemetaan produk dan pemetaan satuan **tidak dibuat**; konversi per
   produk dari BLM disimpan per baris; dokumen lama tidak disentuh (putaran 1 sempat mengusulkan backfill, kini dicabut).
3. `FIN-DES-141` memenuhi permintaan perbaikan `CreateAsync`/`UpdateAsync`/`CancelAsync` dengan **menolak** dokumen BLM,
   karena `FIN-DEC-265` melarang membuat atau mengubah GR BLM secara lokal. Normalisasi dijalankan penghitung bersama
   yang juga dipakai pengolah kiriman. Mohon dikonfirmasi saat persetujuan.
4. `requirement-completeness-gate` tidak dijalankan untuk slice ini (alasan di W.13).

---

## 106. Amandemen 3 Desember 2026 (Revisi 24) — EPIC FIN-27 Utang dan pembayaran jasa tenaga medis

Status `draft`. Batas MVP dan urutan gelombang seluruh slice: `medical-fee/04-prd-to-mvp.md` bagian 9.
Bagian Finance = gelombang `MVP-J3` (intake, utang, layar) dan `MVP-J4` (pembayaran, pajak, koreksi).

## 107. Requirement

| FR | Requirement yang dapat diuji | Disposisi | Gelombang |
|---|---|---|---|
| `FR-FIN-285` | Intake mengubah setiap penyerahan `Created` menjadi satu utang + item + mutasi `PENGAKUAN` + kejadian `PENGAKUAN-HUTANG-DOKTER`, lalu ACK; penyerahan tidak sah → `Failed` beralasan | `EXTEND` (`BE-FIN-021`) | `MVP-J3` |
| `FR-FIN-286` | Hosted service intake mati secara bawaan; tombol Ambil Penyerahan berjalan walau service mati | `MISSING / NEW` | `MVP-J3` |
| `FR-FIN-287` | Daftar dan detail Utang Jasa Medis beserta buku mutasi | `MISSING / NEW` | `MVP-J3` |
| `FR-FIN-288` | Saldo `UTANG-JASA-MEDIS` pada snapshot dihitung dari mutasi | `EXTEND` (`FIN-DES-091`) | `MVP-J3` |
| `FR-FIN-289` | Pembayaran `MEDICAL_SERVICE`: alokasi milik penerima, ≤ sisa, sebagian boleh | `EXTEND` | `MVP-J4` |
| `FR-FIN-290` | PPh 21 bukan pegawai dihitung sistem lewat mesin Payroll; dibekukan saat disetujui; versi tersimpan | `MISSING / NEW` | `MVP-J4` |
| `FR-FIN-291` | Tanpa data pajak penerima → draft ditolak 422 | `MISSING / NEW` | `MVP-J4` |
| `FR-FIN-292` | Saat `PAID`: utang, mutasi `PEMBAYARAN-DOKUMEN`, kejadian `PEMBAYARAN-HUTANG-DOKTER`, masa pajak | `EXTEND` | `MVP-J4` |
| `FR-FIN-293` | Jenis potongan `PPH23`, `PPH4_2`; baris pajak ketik wajib DPP dan tarif | `EXTEND` | `MVP-J4` |
| `FR-FIN-294` | Koreksi Potongan Pajak: pembalik + pengganti, sekali per baris, tanpa mengubah transfer dan sisa utang | `MISSING / NEW` | `MVP-J4` |

## 108. UAT

| ID | Skenario | Hasil |
|---|---|---|
| `JM-UAT-01` | Dua penyerahan `Created` (dr. Budi Rp 20.000.000, dr. Andi Rp 8.000.000); Ambil Penyerahan | Dua utang `OUTSTANDING`, dua mutasi, dua kejadian, kedua penyerahan `Acknowledged` |
| `JM-UAT-02` | Ambil Penyerahan diulang | Nol utang baru |
| `JM-UAT-03` **Gagal** | Penyerahan `Withdrawn` milik dr. Sari | Tidak pernah menjadi utang |
| `JM-UAT-04` | Bayar Rp 12.000.000 dari utang dr. Budi, kasbon Rp 1.000.000 | PPh 21 Rp 300.000 (DPP Rp 6.000.000, contoh tarif 5%), transfer Rp 10.700.000, sisa Rp 8.000.000 |
| `JM-UAT-05` **Gagal** | dr. Budi tanpa data pajak | Draft ditolak 422 dengan pesan data NPWP |
| `JM-UAT-06` **Gagal** | Alokasi utang dr. Andi ke pembayaran dr. Budi | 422 |
| `JM-UAT-07` | Potongan PPh 23 supplier DPP Rp 50.000.000 tarif 2% | Nilai Rp 1.000.000 terisi otomatis |
| `JM-UAT-08` **Gagal** | Potongan PPh 23 diketik Rp 900.000 untuk DPP Rp 50.000.000 tarif 2% | 400 |
| `JM-UAT-09` | Koreksi PPh 21 setelah NPWP diperbaiki | Pembalik Rp 450.000, pengganti Rp 375.000, selisih Rp 75.000; transfer dan sisa utang tidak berubah |
| `JM-UAT-10` **Gagal** | Koreksi kedua atas baris yang sama | 409 |

## 109. Definition of Done Revisi 24

| # | Butir | Bukti |
|---:|---|---|
| 1 | `JM-UAT-01`..`10` lulus | Laporan task, tangkapan layar |
| 2 | Migration dibuat dan dijalankan pemilik **sesudah** pengalihan Medical Fee | Urutan waktu di audit |
| 3 | Saklar intake dinyalakan hanya sesudah pengalihan | Konfigurasi lingkungan |
| 4 | Resource dan action baru terdaftar dan diberikan ke peran Finance | Layar Akses Role |
| 5 | Kebijakan PPh aktif memuat formula bukan pegawai dan cara hitungnya sudah diputuskan (`FIN-OQ-152`) | Versi kebijakan |
| 6 | `dotnet build` dan QBE dijalankan atas permintaan pemilik | Laporan task |

## 110. Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-151` | Kode kejadian akuntansi untuk koreksi potongan pajak setelah dibayar | Accounting (Rizki) | Pengiriman kejadian koreksi saja |
| `FIN-OQ-152` | Cara hitung PPh 21 bukan pegawai di Kebijakan PPh: per pembayaran atau kumulatif tahun berjalan; bila kumulatif, sumber data sebelum sistem berjalan | Yasmin (PIC Pajak) | Go-live `MVP-J4` saja; desain berlaku untuk keduanya |

## 111. Amandemen 9 Desember 2026 (Revisi 25) — EPIC FIN-28 Register setoran pajak

Status `approved` (Yasmin, 9 Desember 2026; `blueprint-manifest.md` Revisi 25). Desain: `02-backend-architecture.md` bagian Y; layar: `03-frontend-architecture.md` bagian 29; alur:
`flowcharts/07-alur-setoran-pajak.md`.

**Batas MVP.** Mulai: petugas pajak membuka Setoran Pajak untuk satu masa. Selesai: setoran ber-NTPN tercatat, status setor
jenis × masa terbaca di layar dan di antarmuka Accounting, dan setoran keliru dapat dibatalkan beralasan. **Di luar MVP:**
kejadian akuntansi kas keluar setoran (`PEMBAYARAN-PAJAK-*`, slice kejadian pajak, `FIN-OQ-156`) — selama itu Accounting
menjurnal setoran secara manual dari daftar setoran; impor setoran dari Coretax atau bank (`POST-MVP`).

**Kemampuan `MUST HAVE`.** Catat setoran; batalkan setoran; daftar dan detail; ringkasan masa dengan status turunan;
pembanding PPN; sumber setoran untuk Accounting; baris PPh 25/29 dan Pajak Lainnya pada antarmuka transaksi. Kemampuan asal:
`FIN-DEC-295` (`01-existing-capability-map.md` belum memuat baris register setoran — kemampuan baru, pencarian source nol
temuan, lihat `02` bagian Y).

## 112. Requirement

| FR | Requirement yang dapat diuji | Disposisi | Gelombang | Task roadmap |
|---|---|---|---|---|
| `FR-FIN-295` | Petugas mencatat setoran: delapan jenis, masa, tanggal setor, NTPN, nominal, rekening bank sumber; nomor `SPJ` dialokasikan; badan hukum diisi server | `MISSING / NEW` | `MVP-20` | `BE-FIN-157`, `158`, `159`; `FE-FIN-112` |
| `FR-FIN-296` | Setoran dibatalkan dengan alasan; riwayat utuh; koreksi = catat ulang; tidak ada ubah atau hapus | `MISSING / NEW` | `MVP-20` | `BE-FIN-159`; `FE-FIN-112` |
| `FR-FIN-297` | Daftar dan detail setoran dengan saringan masa, jenis, status, dan pencarian nomor/NTPN | `MISSING / NEW` | `MVP-20` | `BE-FIN-159`; `FE-FIN-112` |
| `FR-FIN-298` | Ringkasan masa: total pajak per jenis dari seluruh modul dan status setor turunan; kosong beralasan bila modul lain tidak tersedia | `MISSING / NEW` | `MVP-20` | `BE-FIN-160`; `FE-FIN-112` |
| `FR-FIN-299` | Pembanding PPN per masa (Keluaran, Masukan, selisih, disetor) tanpa status setor | `MISSING / NEW` | `MVP-20` | `BE-FIN-160`; `FE-FIN-112` |
| `FR-FIN-300` | `IAccTaxDepositSource` mengembalikan setoran per masa pajak, aktif dan batal, dengan pemetaan jenis Lampiran A | `MISSING / NEW` | `MVP-20` | `BE-FIN-159` |
| `FR-FIN-301` | Antarmuka transaksi Finance memuat baris setoran PPh 25/29 dan Pajak Lainnya (arah 3, pembalik saat batal) dan status setor turunan pada baris Finance | `EXTEND` (`BE-FIN-156`) | `MVP-20` | `BE-FIN-160` |
| `FR-FIN-302` | Hak akses `FinanceTaxDeposit:Read/Create/Cancel` dan butir menu Finance › Pajak › Setoran Pajak | `MISSING / NEW` | `MVP-20` | `BE-FIN-159`; `FE-FIN-112` |

## 113. UAT

| ID | Skenario | Hasil |
|---|---|---|
| `SP-UAT-01` | Dodi mencatat PPh 21 masa Juli 2027 Rp 15.000.000, 10 Agustus 2027, NTPN `0A1B2C3D4E5F6G7H`; total masa Juli Rp 15.000.000 (Payroll 13 jt + Finance 2 jt) | Setoran bernomor; kartu PPh 21 "Disetor 10 Agustus 2027" (`AC-PJK-02`) |
| `SP-UAT-02` | Setoran yang sama Rp 10.000.000 | "Disetor sebagian" |
| `SP-UAT-03` | Setoran dibatalkan dengan alasan "nominal salah ketik" | Status "Belum disetor"; setoran lama tampil bertanda batal |
| `SP-UAT-04` **Gagal** | NTPN yang sama dicatat dua kali untuk PPh 21 masa Juli | 409 |
| `SP-UAT-05` **Gagal** | Setoran masa September bertanggal 31 Agustus | 400 |
| `SP-UAT-06` **Gagal** | Payroll belum dapat dibaca | Kartu PPh 21 tanpa lencana, alasan "total pajak masa dari modul lain belum tersedia" |
| `SP-UAT-07` | Masa Agustus: PPN Keluaran 40 jt, Masukan 25 jt, setoran PPN 15 jt | Kartu PPN selisih Rp 15.000.000, disetor Rp 15.000.000, tanpa status (`AC-PJK-14`) |
| `SP-UAT-08` | Setoran PPh 25 Agustus Rp 5.000.000 | Accounting menerima baris PPh 25/29 arah 3 dan setoran `TaxType 6` |
| `SP-UAT-09` **Gagal** | Pengguna tanpa hak Batalkan | Tombol tidak tampil; API 403 |
| `SP-UAT-10` **Gagal** | Dua petugas membatalkan setoran yang sama hampir bersamaan | Satu berhasil, satu 409 lalu layar dimuat ulang |

## 114. Definition of Done Revisi 25

| # | Butir | Bukti |
|---:|---|---|
| 1 | `SP-UAT-01`..`10` lulus | Laporan task, tangkapan layar |
| 2 | Migration `AddFinTaxDeposit` dibuat dan diterapkan pemilik sebelum build register dijalankan | Laporan `BE-FIN-158` |
| 3 | Badan hukum utama tepat satu dan ber-NPWP; minimal satu rekening bank aktif | Layar master |
| 4 | Resource `FinanceTaxDeposit` terdaftar dan diberikan ke peran pajak Finance | Layar Akses Role |
| 5 | Antarmuka Payroll (`PAY-BE-28`) dan Billing (`BE-BKC-094`) sudah ada sebelum status turunan dianggap lengkap; sebelum itu status kosong beralasan diterima | Laporan task |
| 6 | `dotnet build` dan QBE dijalankan atas permintaan pemilik | Laporan task |

## 115. Gelombang dan pertanyaan terbuka

**Gelombang.** `MVP-20` = seluruh `FR-FIN-295`..`302`. Urutan di dalam gelombang mengikuti roadmap REV-26: register
(`157`→`158`→`159`) tidak menunggu `BE-FIN-156`; ringkasan masa, status turunan, dan baris setoran (`160`) menunggu
`BE-FIN-156`; layar penuh (`FE-FIN-112`) menunggu `159` dan `160`. `POST-MVP`: impor setoran dari Coretax/bank.

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-157` | Apakah satu NTPN (mis. pembayaran lewat deposit pajak Coretax) boleh mewakili lebih dari satu jenis atau masa? Desain mengizinkannya; anti-ganda hanya per jenis × masa | Yasmin (PIC Pajak) | Tidak — bila jawabannya "tidak boleh", unique index dipersempit lewat revisi kecil |
| `FIN-OQ-158` | Apakah Accounting bersedia menurunkan status setor untuk **semua** baris (termasuk Finance) dari `IAccTaxDepositSource`, sehingga Finance tidak perlu memanggil modul lain di dalam jawaban antarmukanya? Menyederhanakan `FIN-DES-158` butir 2, tetapi mengubah Lampiran A butir 9 (amandemen tiga pemilik modul) | Accounting (Rizki) | Tidak — desain saat ini tetap berlaku |
| `FIN-OQ-147` | (sudah ada) Masa baris koreksi antarbulan | Accounting, PIC Pajak | Tidak — jendela baca `A-FIN-PJK-10` dipakai sementara |
| `FIN-OQ-156` | (sudah ada) Jadwal slice kejadian pajak, termasuk `PEMBAYARAN-PAJAK-*` | Yasmin | Tidak — di luar MVP ini |
