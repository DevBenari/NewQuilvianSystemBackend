# Permintaan Ratifikasi Kontrak Sumber Data Pajak (Laporan Pajak Cakupan B)

| Field | Nilai |
|---|---|
| Dari | Rizki, owner modul Accounting |
| Untuk | Yasmin, owner modul Finance, Payroll, dan Medical Fee · Owner Billing |
| Tembusan | PIC Pajak rumah sakit — untuk bagian 7 dan butir 20.15 |
| Tanggal | 2 Desember 2026 |
| Sifat | **Permintaan ratifikasi** empat aturan kontrak, satu **tabel usulan** pemilik per jenis pajak, dan **pertanyaan per owner** |
| Dasar keputusan | `docs/module-blueprints/accounting/00-interview-decisions.md` revision 25: `ACC-DEC-160` (arah, 25 November 2026) dan `ACC-DEC-218` sampai `ACC-DEC-222` (2 Desember 2026). Seluruhnya `approved` di sisi Accounting; bagian lintas modulnya `draft` sampai Anda meratifikasi (`OQ-218-1`) |
| Kontrak yang berlaku | Belum ada. Sesudah ratifikasi, isi surat ini kami masukkan ke kontrak lintas modul Accounting. Bila berkas ini berbeda dari decision log Accounting, decision log yang berlaku |
| Source yang dibaca | Backend `rizkiG` `1c8bba9d`, 2 Desember 2026. Hanya dibaca; tidak ada yang diubah di modul Anda |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint Accounting yang lain.

---

## 1. Ringkasan satu paragraf

Accounting sedang menyelesaikan laporan pajak (ACC-FIN-008). Bagian pertamanya, **Rekap Akun Pajak**,
sudah kami bangun: saldo dan mutasi akun pajak per bulan langsung dari buku besar. Bagian keduanya
membutuhkan Anda: **rincian transaksi pajak** (siapa dipotong, DPP, tarif, nilai, bukti potong,
setoran) dan **rekonsiliasinya** dengan buku besar. Data itu lahir di modul Anda, dan kami tidak
mau menjadi mesin pajak kedua. Karena itu kami mengusulkan satu aturan main: **setiap modul sumber
menyediakan satu antarmuka baca dengan bentuk yang sama, dan Accounting hanya membacanya saat
laporan dibuka.** Surat ini meminta Anda meratifikasi aturan itu (bagian 3 sampai 6), memeriksa
usulan kami tentang siapa memiliki apa (bagian 7), dan menjawab beberapa pertanyaan (bagian 9).
Ratifikasi tidak berarti Anda harus membangun sekarang; yang kami minta lebih dulu adalah
kesepakatan bentuk dan pemilik.

---

## 2. Yang sudah berdiri dan kenapa sisanya butuh Anda

| Bagian | Isi | Keadaan |
|---|---|---|
| **Cakupan A — Rekap Akun Pajak** | Akun Aset/Liabilitas di Bagan Akun dapat ditandai salah satu dari sembilan Jenis Pajak. Rekap per bulan menampilkan saldo awal, debit, kredit, dan saldo akhir setiap akun bertanda, dikelompokkan per jenis pajak. Angkanya sama dengan Buku Besar | Sudah dibangun (tahap pengembangan, 2 Desember 2026); UAT belum |
| **Cakupan B — Transaksi dan Rekonsiliasi Pajak** | Rincian per transaksi dari modul sumber, status setor, bukti potong, dan pencocokan dengan buku besar | **Menunggu surat ini.** Belum dirancang |

Rekap Akun Pajak hanya tahu **berapa** saldo utang PPh 21 bulan Juli. Ia tidak tahu **slip siapa**
yang membentuknya, apakah sudah disetor, atau apakah ada transaksi yang belum dibukukan. Pertanyaan
itu hanya dapat dijawab modul yang memotong dan membayar.

**Batas yang kami pegang (`ACC-DEC-160`):**

- Accounting **tidak menghitung ulang** pajak. Tarif dan nilai yang tampil adalah yang benar-benar
  dipakai transaksi di modul Anda.
- Accounting **tidak** memakai data pajak tiruan, dan **tidak pernah** menganggap pajak sudah
  disetor hanya karena saldo utangnya turun.
- Laporan ini **bukan** SPT dan bukan laporan pajak resmi. Coretax, e-Bupot, dan pelaporan SPT di
  luar cakupan.

---

## 3. Aturan 1 — jalur: antarmuka baca milik modul sumber (`ACC-DEC-218`)

| # | Aturan |
|---:|---|
| 1 | Finance, Payroll, Billing, dan pemilik pembayaran jasa dokter (bergantung `C-01`, butir 20.10) **masing-masing** menyediakan satu antarmuka baca: "transaksi pajak per badan hukum × masa pajak", dengan bentuk data yang **sama** untuk semua modul |
| 2 | Accounting hanya membaca saat laporan dibuka. Accounting **tidak menyimpan salinan** data pajak Anda |
| 3 | Kejadian akuntansi yang sudah berjalan **tidak diperluas**. Kejadian tetap hanya membawa nilai jurnal |
| 4 | Accounting **tidak membaca tabel internal** modul Anda secara langsung |
| 5 | Bila antarmuka satu modul tidak menjawab, laporan menyebut **"sumber tidak tersedia"**, bukan menampilkan nol |

**Kenapa antarmuka baca, bukan kejadian akuntansi yang diperluas.** Detail pajak memuat identitas
pihak (nama, NPWP/NIK). Bila dikirim lewat kejadian akuntansi, salinannya menetap di kotak masuk
Accounting selamanya, dan setiap koreksi di modul Anda harus dikirim ulang supaya kedua salinan
tetap sama. Dengan antarmuka baca, data tetap tinggal di modul Anda, koreksi langsung terlihat, dan
pemiliknya tetap satu.

**Arti butir 5 bagi Anda.** Daftar kosong dan antarmuka yang tidak menjawab kami tampilkan berbeda.
Daftar kosong berarti "bulan ini tidak ada transaksi pajak". Antarmuka yang tidak menjawab berarti
"data dari modul ini belum dapat dibaca". Dengan begitu, bulan tanpa transaksi tidak akan tertukar
dengan modul yang sedang gangguan.

**Akibatnya bagi roadmap Anda.** Setiap modul sumber butuh **satu task antarmuka** di roadmap
modulnya sendiri. Kapan task itu dijadwalkan, Anda yang memutuskan.

---

## 4. Aturan 2 — isi wajib per transaksi pajak (`ACC-DEC-219`)

Setiap baris yang dikembalikan antarmuka memuat dua belas butir berikut.

| # | Butir | Contoh |
|---:|---|---|
| 1 | Tanggal transaksi dan masa pajak | 28 Juli 2027, masa Juli 2027 |
| 2 | Nomor dan jenis dokumen sumber | Slip gaji `SLIP/2027/07/0153` |
| 3 | Jenis pajak, memakai **sembilan kode** di bagian 7 | PPh 21 |
| 4 | Arah: **dipotong/dipungut RS** · **dipotong/dipungut pihak lain atas RS** · **dibayar sendiri** | Dipotong RS |
| 5 | DPP (kosong bila transaksi memang tidak punya DPP) | Rp 9.500.000 |
| 6 | Tarif yang **benar-benar dipakai** transaksi | 5% |
| 7 | Nilai pajak | Rp 475.000 |
| 8 | Status: aktif / dibatalkan / koreksi, dengan rujukan ke transaksi asal | Aktif |
| 9 | Status setor, tanggal setor, dan NTPN | Belum disetor |
| 10 | Nomor bukti potong/pungut | (kosong — lihat aturan di bawah) |
| 11 | Nomor jurnal Accounting terkait | `JU/2027/07/00041` |
| 12 | Nama pihak dan NPWP/NIK, **disamarkan** | NPWP `••••••••••••1234` |

**Butir yang belum Anda miliki dikirim kosong beserta alasannya, bukan diisi angka atau teks
tiruan.** Contoh: "nomor bukti potong belum dicatat modul sumber". Kekosongan yang jujur justru
membantu kami: laporan menunjukkan apa yang belum ada, dan tidak ada yang mengira datanya lengkap.

**Penyamaran identitas.** Nilai utuh nama dan NPWP/NIK **tidak pernah keluar** dari modul Anda.
Untuk NPWP/NIK hanya empat digit terakhir yang tampil. Bila modul Anda sudah punya bentuk
penyamaran nama, kami mengikutinya (butir 20.6).

---

## 5. Aturan 3 — pemilik data setoran dan bukti potong (`ACC-DEC-220`)

| Data | Pemilik | Alasan |
|---|---|---|
| **Penyetoran pajak ke negara** — tanggal setor, NTPN, jenis, masa yang disetor | **Finance** | Penyetoran adalah kas keluar, dan kas keluar dicatat Finance. Satu setoran boleh menutup pajak dari beberapa modul sumber |
| **Bukti potong/pungut** | **Modul yang memotong atau memungut**: Payroll untuk PPh pegawai; Finance untuk potongan saat pembayaran atau penerimaan; pemilik pembayaran jasa dokter sesuai `C-01`; Billing untuk PPN Keluaran | Nomor bukti lahir bersama pemotongannya |

Accounting hanya membaca keduanya lewat antarmuka di bagian 3 dan **tidak** membuat register
setoran sendiri. Selama modul sumber belum mencatatnya, kolom setor dan bukti potong tampil kosong
dengan alasan "belum dicatat modul sumber".

---

## 6. Aturan 4 — rekonsiliasi dengan buku besar (`ACC-DEC-221`)

| # | Aturan |
|---:|---|
| 1 | Per **jenis pajak × masa**: total nilai pajak dari seluruh modul sumber dibandingkan dengan mutasi akun yang ditandai jenis pajak itu di Bagan Akun, untuk bulan yang sama. Sisi **kredit** untuk arah "dipotong/dipungut RS"; sisi **debit** untuk "dipotong pihak lain atas RS" dan PPN Masukan |
| 2 | Dinyatakan cocok **hanya bila selisihnya Rp 0**. Tidak ada toleransi |
| 3 | Bila tidak cocok, tampil dua daftar: (a) transaksi sumber yang **tidak punya jurnal terkait**; (b) baris jurnal akun pajak yang **tidak dirujuk** transaksi sumber mana pun, misalnya jurnal manual |
| 4 | Tidak ada jurnal koreksi otomatis. Koreksi dibuat lewat mekanisme jurnal yang sudah ada |
| 5 | Transaksi berstatus dibatalkan tidak dihitung; transaksi koreksi dihitung dengan nilai bertanda |

**Contoh.** PPh 21 masa Juli 2027:

| Sisi | Nilai |
|---|---:|
| Payroll — PPh 21 pegawai | Rp 13.000.000 |
| Jasa dokter — PPh 21 | Rp 2.000.000 |
| **Total modul sumber** | **Rp 15.000.000** |
| Kredit akun 2-2001 Utang PPh 21, Juli 2027 | Rp 14.500.000 |
| **Selisih** | **Rp 500.000 — tidak cocok** |

Daftar (a) memuat satu slip jasa dokter Rp 500.000 yang belum punya jurnal. Petugas Accounting
langsung tahu apa yang harus ditelusuri, tanpa membuka modul Anda satu per satu.

**Kenapa butir 11 di bagian 4 penting.** Daftar (a) dan (b) hanya dapat disusun bila setiap
transaksi pajak dapat ditautkan ke jurnalnya. Tanpa tautan itu, semua transaksi akan jatuh ke
daftar (a) walaupun jurnalnya ada. Butir 20.5 menanyakan cara termudah bagi Anda untuk mengisinya.

---

## 7. Tabel usulan pemilik per jenis pajak

Tabel ini **usulan**, bukan keputusan. Mohon dikoreksi di baris mana pun yang tidak sesuai
kenyataan di modul Anda. Kolom terakhir adalah yang kami temukan di source hari ini.

| Jenis pajak | Arah | Usulan pemilik transaksi dan bukti potong | Setoran | Keadaan source 2 Desember 2026 |
|---|---|---|---|---|
| PPh 21 — pegawai | Dipotong RS | **Payroll** | Finance | Mesin PPh 21/26 ada (`PayrollTaxCalculationService`, rujukan PP 58/2023 dan PMK 168/2023). Penomoran bukti potong tidak ditemukan. Payroll belum mengirim kejadian akuntansi (`PayrollReportService.cs` baris 15–16: pemetaan akun belum disahkan) |
| PPh 21 — jasa dokter | Dipotong RS | **Mengikuti `C-01`**: Finance bila dibayar lewat utang Finance; Payroll bila lewat slip | Finance | **Belum ada modul yang memotongnya.** Lihat bagian 8 |
| PPh 26 | Dipotong RS | **Payroll** untuk penerima lewat slip; **Finance** bila jasa luar negeri dibayar lewat utang | Finance | Payroll mengenal `PPH26`. `FinPaymentDeduction` tidak punya jenis PPh 26 |
| PPh 23 — atas RS | Dipotong pihak lain atas RS (pelanggan/penjamin memotong saat membayar piutang RS) | **Finance** (penerimaan) | Disetor pemotong | **Sudah berjalan**: `FinReceiptDeduction` jenis `PPH23`, ditulis `FinanceReceiptService`, dengan baris pembalik; kejadian `POTONGAN-PPH23-PIUTANG` dan pembaliknya |
| PPh 23 — oleh RS | Dipotong RS (saat membayar jasa vendor) | **Finance** (pembayaran) | Finance | `FinPaymentDeduction` tidak punya jenis PPh 23 |
| PPh 4(2) | Atas RS (sewa tenant, dipotong penyewa) dan oleh RS (sewa atau jasa konstruksi yang dibayar RS) | **Finance** | Finance untuk yang dipotong RS; yang dipotong penyewa disetor penyewa | Belum ada jenis potongannya. Untuk sewa tenant menunggu konfirmasi PIC Pajak (`evidence/18` bagian 7.4) |
| PPh 22 | Bila berlaku | **Finance** (pembelian) | Finance | Tidak ada jejak di source. Berlaku atau tidaknya ditetapkan PIC Pajak |
| PPh 25/29 (Badan) | Dibayar sendiri | **Finance** | Finance | Pencatatan setoran belum ada |
| PPN Masukan | Dipungut pemasok atas RS | **Finance** (tagihan pemasok) | — (dikreditkan) | Kejadian `PPN-MASUKAN-PEMBELIAN` dan `PPN-MASUKAN-RETUR-PEMBELIAN` sudah ada (`FinAccountingEventOutbox.cs` baris 141, 159). Akun debitnya ditetapkan saat pengesahan bagan akun bersama PIC Pajak (`ACC-DEC-103`) |
| PPN Keluaran | Dipungut RS | **Billing** untuk tagihan pasien kena pajak; **Finance** untuk sewa bila PPN berlaku | Finance | Billing menghitung `TaxAmount` (`BilCalculationVersion`, aturan `MstTaxRule`, `BKC-DEC-041`). Katalog kejadian Accounting **tidak punya** kode PPN Keluaran, jadi pajak ini belum sampai ke buku besar |
| Pajak Lainnya (PBB, pajak daerah) | Dibayar sendiri | **Finance** | Finance | Pencatatan setoran belum ada |

Sembilan kode jenis pajak di kolom pertama sama dengan pilihan Jenis Pajak di Bagan Akun: PPh 21,
PPh 22, PPh 23, PPh 4(2), PPh 26, PPh 25/29 (Badan), PPN Masukan, PPN Keluaran, Pajak Lainnya. PPh
21 pegawai dan PPh 21 jasa dokter memakai kode yang sama; keduanya dibedakan oleh modul sumbernya.

---

## 8. Tiga temuan yang perlu Anda ketahui

**1. PPh 21 jasa dokter saat ini tidak dipotong siapa pun.** Rantainya:

| Langkah | Perilaku | Bukti |
|---|---|---|
| Medical Fee menyetujui periode | Semua hasil jasa diserahkan ke Finance sebagai utang | `PayrollMedicalFeeIntakeService.cs` baris 30–37 (`PolicyNote`) |
| Jalur Payroll untuk jasa medis | Mati secara bawaan (NEEDS CONFIRMATION); bila dinyalakan pun, PPh 21 jasa medis **belum dihitung** | Berkas yang sama, `TaxNote` |
| Finance membayar utang jasa medis | **Ditolak**: "Jenis utang MEDICAL_SERVICE belum didukung" | `FinancePaymentService.cs` baris 123 dan 293 |
| Tabel utang jasa medis Finance | Ada, tetapi **tidak punya penulis** | `FinMedicalServicePayable` |

Inilah `C-01`. Keputusannya ada di tangan pemilik Medical Fee, Finance, dan Payroll, ketiganya
Yasmin, bersama Rizki. Butir 20.10 menanyakannya.

**2. PPN Keluaran Billing belum punya jalan ke buku besar.** Billing menghitung pajak per tagihan,
tetapi tidak ada kode kejadian yang membawanya ke Accounting. Bila memang ada layanan yang dikenai
PPN, rekonsiliasi PPN Keluaran akan selalu berselisih sampai jalannya dibuat (butir 20.13).

**3. Payroll belum mengirim jurnal.** Sampai kejadian akuntansi Payroll tersedia, utang PPh 21
pegawai hanya masuk buku besar lewat jurnal manual. Rekonsiliasi tetap berjalan, tetapi slip
Payroll akan muncul di daftar (a) kecuali jurnal manualnya dapat ditautkan (butir 20.9).

Ketiga temuan ini **bukan** keluhan atas modul Anda. Semuanya keadaan yang sudah tercatat jujur di
source masing-masing. Kami menyampaikannya supaya rencana kita bersama tidak berangkat dari anggapan
yang keliru.

---

## 9. Pertanyaan per owner

Jawaban boleh digabung dalam satu surat, dan ratifikasi boleh per modul. Satu modul yang belum siap
tidak menahan modul lain (aturan 1 butir 5).

### Untuk Yasmin — sebagai owner Finance

| # | Pertanyaan | Kenapa penting |
|---:|---|---|
| 20.1 | Apakah Finance meratifikasi aturan 1 sampai 4 (bagian 3–6) beserta baris Finance di tabel bagian 7? Bila ada koreksi, mohon sebutkan butirnya | Syarat desain Cakupan B |
| 20.2 | Pencatatan setoran pajak (tanggal setor, NTPN, jenis, masa) belum ada di source Finance. Bersediakah Finance memilikinya, dan kira-kira kapan masuk roadmap Finance? | Tanpanya, kolom setor selalu kosong |
| 20.3 | Jenis potongan yang belum ada: PPh 23 atas jasa vendor, PPh 4(2), PPh 22, PPh 26 non-pegawai. Mana yang memang terjadi di rumah sakit? (Boleh dijawab bersama PIC Pajak) | Menentukan ruang lingkup antarmuka Finance |
| 20.4 | `FinReceiptDeduction` punya baris pembalik, tetapi `FinPaymentDeduction` tidak. Bagaimana potongan PPh 21 pada pembayaran yang keliru dibetulkan? | Butir 8 (status koreksi dan rujukan asal) |
| 20.5 | Apakah Finance menyimpan nomor jurnal Accounting per transaksi? Bila tidak, bolehkah dikirim pengenal yang sama dengan `SourceTransactionId` kejadian akuntansinya? Dengan itu kami dapat menautkan ke jurnal sendiri | Butir 11; tanpa tautan, rekonsiliasi tidak dapat menyusun daftar (a) dan (b) |
| 20.6 | Apakah `ReferenceNumber` pada `FinReceiptDeduction` berisi nomor bukti potong dari pemotong? Apakah ada bentuk penyamaran nama pihak yang sudah dipakai di modul Anda? | Butir 10 dan 12 |

### Untuk Yasmin — sebagai owner Payroll

| # | Pertanyaan | Kenapa penting |
|---:|---|---|
| 20.7 | Apakah Payroll meratifikasi aturan 1 sampai 4 beserta baris PPh 21 pegawai dan PPh 26 di bagian 7? Antarmukanya membaca run yang sudah disahkan, per badan hukum × masa | Syarat desain Cakupan B |
| 20.8 | Apakah Payroll akan menomori dan menyimpan bukti potong PPh 21 (bulanan dan tahunan)? Di source kami hanya menemukan rujukan 1721-A1 pada saldo awal pajak | Butir 10 |
| 20.9 | Kira-kira kapan kejadian akuntansi Payroll direncanakan? Ini informasi, bukan tuntutan | Menentukan apakah slip Payroll dapat ditautkan ke jurnal (temuan 3) |

### Untuk Yasmin — sebagai owner Medical Fee, tentang `C-01`

| # | Pertanyaan | Kenapa penting |
|---:|---|---|
| 20.10 | Jasa dokter dibayar lewat **Payroll**, lewat **utang Finance**, atau dipisah (dokter pegawai lewat Payroll, dokter mitra lewat Finance)? Siapa yang memotong PPh 21-nya, dan kira-kira kapan diputuskan? | Menentukan baris PPh 21 jasa dokter di bagian 7, dan menutup rantai di temuan 1 |

### Untuk Owner Billing

| # | Pertanyaan | Kenapa penting |
|---:|---|---|
| 20.11 | Apakah Billing meratifikasi aturan 1 sampai 4 beserta baris PPN Keluaran di bagian 7? | Syarat desain Cakupan B |
| 20.12 | Apakah ada transaksi pasien yang **benar-benar** dikenai PPN Keluaran, dan apakah ada aturan pajak aktif di `MstTaxRule`? Panduan umumnya: jasa pelayanan kesehatan medis tidak dipungut PPN, sehingga yang mungkin terkena hanya layanan non-medis. Ketetapannya milik PIC Pajak | Bila tidak ada, Billing cukup menyediakan antarmuka yang mengembalikan daftar kosong |
| 20.13 | Bila ada: lewat jalur mana PPN itu dibukukan — ikut serah terima ke Finance, atau kode kejadian sendiri? Bila hasilnya kode baru, kami ratifikasi lewat surat terpisah | Temuan 2 |
| 20.14 | Siapa yang menerbitkan dan menyimpan nomor faktur pajak keluaran? | Butir 10 |

### Untuk PIC Pajak rumah sakit (tembusan)

| # | Pertanyaan | Kenapa penting |
|---:|---|---|
| 20.15 | Dari sembilan jenis di bagian 7, mana yang benar-benar berlaku di rumah sakit, dan arahnya masing-masing? Termasuk PPN dan PPh 4(2) atas sewa tenant dan lahan parkir (`evidence/18` bagian 7.4) | Jenis yang tidak berlaku tidak perlu antarmuka |

**Satu kabar untuk PIC Pajak.** Rekap Akun Pajak (Cakupan A) dapat dipakai begitu bagan akun
disahkan: tandai setiap akun utang pajak dan pajak dibayar dimuka dengan Jenis Pajak-nya di layar
Bagan Akun. Akun tanpa tanda tidak masuk rekap, walaupun namanya mengandung kata "pajak". Sistem
sengaja tidak menebak dari nama akun.

---

## 10. Yang tidak kami minta

- Membangun antarmuka **sekarang**. Ratifikasi dulu, jadwal di tangan Anda.
- Mengubah cara modul Anda menghitung pajak, atau aturan internal modul Anda yang lain.
- Mengirim detail pajak lewat kejadian akuntansi (aturan 1 butir 3).
- Membuka tabel Anda untuk dibaca langsung oleh Accounting (aturan 1 butir 4).
- Apa pun yang menyangkut Coretax, e-Bupot, atau SPT.

---

## 11. Sesudah ratifikasi

| Langkah | Pelaku |
|---|---|
| Hasil ratifikasi dicatat di decision log Accounting dan masuk kontrak lintas modul | Accounting |
| Usulan nama ruas dan format teknis antarmuka dikirim sebagai lampiran kontrak, untuk disepakati bersama | Accounting → Anda |
| Satu task antarmuka dijadwalkan di roadmap tiap modul sumber | Masing-masing owner |
| Laporan Transaksi dan Rekonsiliasi Pajak dirancang dan dibangun. Modul yang antarmukanya belum siap tampil "sumber tidak tersedia", sehingga pekerjaan tidak perlu menunggu semua modul selesai | Accounting |

---

## 12. Rujukan

| Berkas | Isi |
|---|---|
| `docs/module-blueprints/accounting/00-interview-decisions.md` bagian *Finishing — laporan pajak (008-06)* | `ACC-DEC-211` sampai `ACC-DEC-224` beserta alasan dan contohnya; `OQ-218-1`; `C-01` |
| `docs/module-blueprints/accounting/00-interview-decisions.md`, `ACC-DEC-160` | Arah: Accounting pusat konsolidasi dan rekonsiliasi, bukan mesin pajak kedua |
| `docs/module-blueprints/accounting/finishing/01-capability-map-finishing.md` bagian 6 | `C-01` dan kebutuhan jasa dokter ACC-FIN-009 sampai 012 |
| `docs/module-blueprints/accounting/evidence/18` bagian 7.4 | Panduan awal pajak sewa tenant dan lahan parkir |
| Source Finance | `Payable/Models/FinPaymentDeduction.cs`, `Collection/Models/FinReceiptDeduction.cs`, `Collection/Services/FinanceReceiptService.cs`, `Payable/Services/FinancePaymentService.cs` baris 123 dan 293, `AccountingIntegration/Models/FinAccountingEventOutbox.cs` baris 141–167 |
| Source Payroll | `Services/PayrollTaxCalculationService.cs`, `Services/PayrollMedicalFeeIntakeService.cs` baris 15–37, `Services/PayrollReportService.cs` baris 15–16 dan 554, `Constants/PayrollTaxInsuranceCatalog.cs` |
| Source Billing | `Billing/Models/BilCalculationVersion.cs` (`TaxAmount`), `MasterData/Models/MstTaxRule.cs`; keputusan `BKC-DEC-041` |
