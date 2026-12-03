# Balasan Finance, Payroll, Medical Fee, Billing, dan PIC Pajak atas Permintaan Ratifikasi Kontrak Sumber Data Pajak

| Field | Nilai |
|---|---|
| Dari | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus **PIC Pajak** rumah sakit untuk surat ini |
| Untuk | Rizki, owner modul Accounting |
| Tanggal | 3 Desember 2026 |
| Menjawab | `docs/module-blueprints/accounting/evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md`, **seluruh** butir `20.1` sampai `20.15` |
| Sifat | **Ratifikasi** aturan 1–4 oleh ketiga modul dengan tiga koreksi tabel, **jawaban** lima belas pertanyaan termasuk butir PIC Pajak, **satu koreksi** atas aturan 2 butir 12, dan **lima permintaan** kepada Accounting |
| Dasar keputusan | `finance-management/00-interview-decisions.md`: `FIN-DEC-293` sampai `FIN-DEC-303` · `payroll-management/00-interview-decisions.md`: `PRL-DEC-49` sampai `PRL-DEC-52` · `billing-kasir/00-interview-decisions.md`: `BKC-DEC-179` sampai `BKC-DEC-181` · `medical-fee/00-interview-decisions.md`: `MF-DEC-019`, `MF-DEC-020`. Seluruhnya `approved` 3 Desember 2026. Ketetapan pajak disahkan Yasmin selaku PIC Pajak (`FIN-DEC-301`) |
| Source yang dibaca | Backend `8ba5507b` (branch `Yasmina`), frontend `d9baae9bd` (branch `yasmina`). Hanya dibaca; tidak ada source atau migration yang diubah untuk surat ini |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint lain.

---

## 1. Ringkasan satu paragraf

Ketiga modul — Finance, Payroll, dan Billing — **meratifikasi aturan 1 sampai 4 apa adanya**. Kami
hanya mengoreksi beberapa baris tabel bagian 7 dan meminta satu kelonggaran pada aturan penyamaran:
nama **perusahaan** (penjamin, vendor) tampil utuh, karena bukan data pribadi dan dibutuhkan untuk
menelusuri; nama **orang** tetap disamarkan. Lima belas pertanyaan terjawab, termasuk `C-01` dan
butir PIC Pajak. Jasa tenaga medis **pegawai** dibayar dan dipotong PPh 21-nya lewat Payroll bersama
gaji; jasa dokter **mitra** dibayar dan dipotong lewat Finance. **PPh 22 tidak berlaku** sebagai
pemungut. Sewa tenant dan lahan parkir diperlakukan sebagai **sewa tanah/bangunan** (PPN dan PPh 4(2)).
PPN Keluaran diakui **saat tagihan final**. Finance bersedia memiliki pencatatan setoran pajak. Tiga
kode kejadian baru kami mintakan ratifikasinya: `PEMBAYARAN-PAJAK`, `PPN-KELUARAN-PENJUALAN`, dan
`POTONGAN-PPH42-PIUTANG`. Ratifikasi ini **tidak** disertai jadwal; setiap modul menjadwalkan satu task
antarmuka sesudah lampiran format dari Anda kami terima.

---

## 2. Ratifikasi aturan 1–4

| Modul | Keputusan | Ratifikasi |
|---|---|---|
| Finance | `FIN-DEC-294` | Aturan 1–4 **diterima apa adanya**, beserta baris Finance di tabel bagian 7 dengan koreksi di bagian 3 |
| Payroll | `PRL-DEC-49` | Aturan 1–4 **diterima apa adanya**, beserta baris PPh 21 pegawai dan PPh 26 (penerima lewat slip). Antarmuka hanya membaca run yang sudah disahkan, per badan hukum Payroll Run × masa |
| Billing | `BKC-DEC-179` | Aturan 1–4 **diterima apa adanya**, beserta baris PPN Keluaran dengan koreksi di bagian 3 |

**Badan hukum pada baris antarmuka.** Payroll memakai badan hukum yang tercatat pada Payroll Run.
Finance dan Billing memakai badan hukum yang sama dengan yang dicap Finance pada kejadian
akuntansinya (`FIN-DEC-036`). Saat ini itu satu badan hukum rumah sakit.

**Toleransi Rp 0 dapat kami penuhi.** Billing membebankan sisa pembulatan PPN ke komponen terakhir
setiap tagihan, sehingga jumlah PPN per tagihan selalu persis.

**Contoh arti aturan 1 butir 5 bagi kami.** Bila Anda membuka rekonsiliasi PPh 23 masa Agustus 2027
sebelum antarmuka Billing dibangun, baris Billing tampil "sumber tidak tersedia". Finance tetap
mengembalikan potongan PPh 23-nya, misalnya tiga potongan dari penjamin senilai Rp 1.200.000.

---

## 3. Tabel bagian 7 sesudah koreksi

Tabel ini sekaligus jawaban butir `20.15` (ketetapan PIC Pajak, `FIN-DEC-302` dan `FIN-DEC-303`).

| Jenis pajak | Berlaku? | Arah | Pemilik transaksi dan bukti potong | Setoran | Yang berubah dari usulan Anda |
|---|---|---|---|---|---|
| PPh 21 — pegawai | Ya | Dipotong RS | **Payroll** | Finance | Tidak berubah |
| PPh 21 — jasa tenaga medis | Ya | Dipotong RS | **Payroll** untuk penerima pegawai (dihitung bersama gaji); **Finance** untuk penerima bukan pegawai (dipotong saat membayar) | Finance | **Dikoreksi:** semula "mengikuti `C-01`" |
| PPh 26 | Ya, hanya bila ada pembayaran ke penerima luar negeri | Dipotong RS | **Payroll** untuk penerima lewat slip. Di **Finance** dibangun saat kejadian pertama muncul | Finance | Bagian Finance ditunda sampai kejadian pertama |
| PPh 23 — atas RS | Ya | Dipotong penjamin/perusahaan saat membayar piutang RS | **Finance** (penerimaan) | Disetor pemotong | Tidak berubah |
| PPh 23 — oleh RS | Ya | Dipotong RS | **Finance** (jasa vendor, dan penerima jasa medis berbadan) | Finance | Ditambah: penerima jasa medis berbadan |
| PPh 4(2) — oleh RS | Ya | Dipotong RS atas sewa tanah/bangunan dan jasa konstruksi | **Finance** (pembayaran) | Finance | Tidak berubah |
| PPh 4(2) — atas RS | Ya | Sewa unit tenant dan sewa lahan parkir: dipotong penyewa badan usaha saat membayar; penyewa perorangan tidak memotong, RS menyetor sendiri | **Finance** (penerimaan) | Penyewa badan: disetor pemotong. Penyewa perorangan: Finance | **Ditetapkan** (semula menunggu PIC Pajak) |
| PPh 22 | **Tidak berlaku** sebagai pemungut | — | Tidak ada antarmuka. PPh 22 impor yang dipungut Bea Cukai saat RS mengimpor sendiri dijurnal manual oleh Accounting sebagai pajak dibayar di muka | — | **Ditetapkan tidak berlaku** |
| PPh 25/29 (Badan) | Ya | Dibayar sendiri | **Finance** (setoran saja) | Finance | Tidak berubah |
| PPN Masukan | Ya (RS berstatus PKP) | Dipungut pemasok atas RS | **Finance** | — | Tidak berubah |
| PPN Keluaran | Ya | Dipungut RS | **Billing** — hanya obat/alkes pada kunjungan non-rawat inap (rawat jalan, IGD, MCU, telemedicine, OTC); rawat inap dibebaskan. **Finance** — sewa unit tenant dan sewa lahan parkir | Finance | **Dikoreksi** porsi Billing; porsi Finance **ditetapkan** |
| Pajak Lainnya | Ya: PBB dan pajak daerah (misalnya reklame, air tanah) | Dibayar sendiri | **Finance** (setoran saja) | Finance | Tidak berubah. Pajak daerah atas karcis parkir menjadi kewajiban pengelola parkir, bukan RS |

---

## 4. Jawaban lima belas pertanyaan

### Sebagai owner Finance

| # | Jawaban | Keputusan |
|---:|---|---|
| 20.1 | **Ratifikasi** aturan 1–4 beserta baris Finance, dengan koreksi tabel di bagian 3 dan koreksi penyamaran di bagian 5.3 | `FIN-DEC-294` |
| 20.2 | **Ya, Finance memiliki pencatatan setoran pajak**, dicatat per jenis pajak × masa × badan hukum. Dijadwalkan dalam slice yang sama dengan antarmuka baca Finance, sesudah lampiran format Anda diterima. Rincian di bagian 5.1 | `FIN-DEC-295` |
| 20.3 | **PPh 23 jasa vendor dan PPh 4(2) ditambahkan** sebagai jenis potongan pembayaran, masing-masing dengan DPP dan tarif yang dipakai. **PPh 4(2) juga ditambahkan sebagai potongan penerimaan** untuk sewa yang dipotong penyewa. **PPh 22 tidak berlaku. PPh 26** di Finance dibangun saat kejadian pertama muncul | `FIN-DEC-296`, `FIN-DEC-302`, `FIN-DEC-303` |
| 20.4 | Potongan pajak pada pembayaran yang sudah `PAID` dibetulkan dengan **baris pembalik dan baris pengganti**, pola yang sama dengan `FinReceiptDeduction`. Rincian di bagian 5.2 | `FIN-DEC-297` |
| 20.5 | Finance **tidak** menyimpan nomor jurnal per transaksi. Setiap baris pajak membawa **`SourceTransactionId`, `EventTypeCode`, dan `SourceVersion`** kejadian akuntansinya, sehingga Anda dapat menautkan ke jurnal sendiri | `FIN-DEC-298` |
| 20.6 | `ReferenceNumber` pada potongan penerimaan **kami nyatakan sebagai nomor bukti potong dari pemotong**; labelnya kami ganti, dan nomor yang datang belakangan dapat dilengkapi. Finance belum punya bentuk penyamaran; kami mengusulkan aturan di bagian 5.3 | `FIN-DEC-298` |

### Sebagai owner Payroll

| # | Jawaban | Keputusan |
|---:|---|---|
| 20.7 | **Ratifikasi** aturan 1–4 beserta baris PPh 21 pegawai dan PPh 26. Antarmuka hanya membaca run yang sudah disahkan | `PRL-DEC-49` |
| 20.8 | Payroll **tidak menomori** bukti potong sendiri; nomor resmi diterbitkan **Coretax**. Payroll **menyimpan nomor resmi** bulanan dan tahunan lewat impor per masa sesudah terbit. Rincian di bagian 5.4 | `PRL-DEC-50`, `PRL-DEC-52` |
| 20.9 | Kejadian akuntansi Payroll **belum dijadwalkan**. Ia menunggu pengesahan pemetaan akun Payroll bersama Anda dan keputusan aturan Finance Handoff yang kini menahan run produksi. Ini informasi, bukan janji jadwal | Asumsi `A-PRL-PJK-01` |

### Sebagai owner Medical Fee, tentang `C-01`

| # | Jawaban | Keputusan |
|---:|---|---|
| 20.10 | **Dipisah menurut status kepegawaian penerima di HR.** Pegawai, termasuk dokter dan perawat pegawai: jasa dibayar lewat **Payroll** sebagai penghasilan variabel, dan PPh 21 dihitung **bersama gaji**. Bukan pegawai (dokter mitra atau tamu): jasa menjadi **utang Finance** dan dibayar dua tahap; **Finance** memotong PPh 21 bukan pegawai saat membayar. Penerima berbadan dipotong PPh 23 oleh Finance. Cara hitungnya di bagian 5.6. Diputuskan 3 Desember 2026 | `MF-DEC-019`, `MF-DEC-020`, `PRL-DEC-51`, `FIN-DEC-300` |

### Sebagai owner Billing

| # | Jawaban | Keputusan |
|---:|---|---|
| 20.11 | **Ratifikasi** aturan 1–4 beserta baris PPN Keluaran, dengan koreksi isi baris di bagian 3 | `BKC-DEC-179` |
| 20.12 | **Ya, ada.** PPN Keluaran dipungut atas obat/alkes pada kunjungan non-rawat inap; rawat inap dibebaskan. Ini keputusan Billing yang sudah berjalan di kode (`BKC-DEC-076`..`083`). Aturan pajak aktif dapat diperiksa di layar Billing › Master Data › Aturan Pajak (`/health-services/billing-management/master-data/tax-rule`) | `BKC-DEC-180` |
| 20.13 | **Ikut serah terima Billing → Finance yang sudah ada.** Finance membukukannya lewat kode baru `PPN-KELUARAN-PENJUALAN` beserta pembaliknya, **saat tagihan final**. Billing **tidak** membangun jalur kejadian sendiri. Rincian di bagian 5.5 | `BKC-DEC-180`, `BKC-DEC-181`, `FIN-DEC-299` |
| 20.14 | **Quilvian tidak menomori faktur pajak keluaran** pada rilis ini. Transaksi pasien perorangan dilaporkan sebagai **rekap per masa**. Faktur individual hanya diterbitkan PIC Pajak di Coretax bila diminta penjamin atau perusahaan. Baris antarmuka Billing mengirim nomor faktur kosong dengan alasan "faktur pajak dikelola di luar Quilvian" | `BKC-DEC-180`, `BKC-DEC-181` |

### Sebagai PIC Pajak

| # | Jawaban | Keputusan |
|---:|---|---|
| 20.15 | Lihat tabel bagian 3. Ringkasnya: **berlaku** — PPh 21, PPh 23 (dua arah), PPh 4(2) (dua arah), PPh 25/29, PPN Masukan, PPN Keluaran, Pajak Lainnya; **PPh 26** hanya untuk pembayaran ke penerima luar negeri; **PPh 22 tidak berlaku** sebagai pemungut. Sewa tenant dan **lahan parkir** diperlakukan sebagai sewa tanah/bangunan: PPN dan PPh 4(2) final 10% | `FIN-DEC-302`, `FIN-DEC-303` |

---

## 5. Rincian yang Anda butuhkan untuk desain

### 5.1 Pencatatan setoran pajak (`FIN-DEC-295`)

**Cara kerja:**

1. Petugas Finance memilih jenis pajak (sembilan kode Bagan Akun) dan masa.
2. Layar menampilkan total pajak masa itu dari seluruh modul sumber sebagai pembanding.
3. Petugas mengisi tanggal setor, NTPN, nominal, dan rekening bank sumber.

**Status setor setiap transaksi pajak diturunkan dari setoran masanya:**

- "Disetor" bila nominal setoran sama dengan atau lebih dari total pajak masa itu;
- "Disetor sebagian" bila kurang;
- "Belum disetor" bila belum ada setoran.

Status "Disetor" hanya lahir dari setoran ber-NTPN, tidak pernah dari turunnya saldo utang, sejalan
dengan `ACC-DEC-160`. Setoran yang keliru dibatalkan dengan alasan lalu dicatat ulang; tidak ada
penghapusan.

**Contoh:** PPh 21 masa Juli 2027 berjumlah Rp 15.000.000 (Payroll Rp 13.000.000, jasa medis Rp
2.000.000). Pajak itu disetor 10 Agustus 2027 dengan NTPN `0A1B2C3D4E5F6G7H`. Petugas cukup
mencatat **satu** setoran, dan seluruh transaksi PPh 21 Juli tampil "Disetor 10 Agustus 2027".

Kas keluar setoran ini kami kirim kepada Anda lewat kode baru `PEMBAYARAN-PAJAK`: debit utang pajak,
kredit bank. Setoran yang sama juga dipakai untuk PPh 4(2) yang disetor sendiri atas sewa penyewa
perorangan, PPh 25/29, dan Pajak Lainnya.

### 5.2 Potongan pajak pada pembayaran dan penerimaan (`FIN-DEC-296`, `FIN-DEC-297`, `FIN-DEC-303`)

**Jenis baru:**

- Pada pembayaran: PPh 23 jasa vendor dan PPh 4(2).
- Pada penerimaan: PPh 4(2) yang dipotong penyewa badan usaha.

Setiap potongan pajak menyimpan DPP dan tarif yang benar-benar dipakai.

**Contoh:**

| Transaksi | Nilai | Potongan | Arah |
|---|---|---|---|
| Jasa kebersihan dari vendor | Rp 50.000.000 | PPh 23 2% = Rp 1.000.000 | Dipotong RS saat membayar |
| Sewa lahan parkir oleh PT Parkir Jaya | Rp 50.000.000 per bulan | PPh 4(2) Rp 5.000.000 | Dipotong penyewa saat membayar RS |
| Sewa lapak oleh pedagang perorangan | Rp 2.000.000 per bulan | Tidak dipotong | RS menyetor sendiri PPh 4(2) Rp 200.000 |

**Koreksi setelah `PAID`.** Baris lama tidak pernah diubah. Koreksi membuat baris pembalik yang
menunjuk baris asli dan baris pengganti bernilai benar; alasan wajib diisi. Selisih uang kepada
penerima diselesaikan lewat koreksi utang yang sudah ada.

**Contoh:** pada 5 Agustus 2027, PPh 23 jasa kalibrasi salah ketik Rp 4.000.000; seharusnya Rp
400.000. Koreksi 20 Agustus menghasilkan pembalik Rp 4.000.000 dan pengganti Rp 400.000. Di
antarmuka, baris asli tampil "dikoreksi" dan baris pengganti membawa rujukan ke baris asli.

### 5.3 Tautan jurnal, nomor bukti potong, dan penyamaran (`FIN-DEC-298`)

| Butir aturan 2 | Yang kami kirim |
|---|---|
| 10 — bukti potong | Untuk potongan yang dilakukan pihak lain atas RS (PPh 23 dari penjamin, PPh 4(2) dari penyewa): nomor bukti potong dari pemotong, yang boleh dilengkapi belakangan. Bila belum ada, dikirim kosong dengan alasan |
| 11 — tautan jurnal | `SourceTransactionId`, `EventTypeCode`, `SourceVersion` kejadian akuntansi. Kosong dengan alasan "belum ada kejadian akuntansi" bila transaksinya belum punya kejadian |
| 12 — identitas | NPWP/NIK hanya empat digit terakhir. **Nama badan usaha** (penjamin, vendor, perusahaan, penyewa badan) **tampil utuh**. **Nama orang perorangan** disamarkan menjadi huruf awal tiap kata diikuti bintang. Bila jenis pihak tidak dapat dipastikan dari master, nama disamarkan |

**Contoh:**

| Pihak | Yang tampil |
|---|---|
| PT Asuransi Sehat Sentosa, NPWP berakhiran 4321 | "PT Asuransi Sehat Sentosa", NPWP `••••••••••••4321` |
| dr. Budi Santoso | "B**** S*******" |

Aturan yang sama kami pakai untuk antarmuka Payroll (seluruh penerimanya orang, jadi selalu
disamarkan) dan Billing (nama pasien disamarkan, nama penjamin utuh).

**Kenapa kami mengoreksi butir 12:** nama perusahaan bukan data pribadi dan tercantum terbuka di
tagihan. Bila disamarkan, petugas Accounting tidak dapat menelusuri potongan dari penjamin tertentu
tanpa membuka Finance — tepat hal yang ingin dihindari aturan 1.

### 5.4 Bukti potong PPh 21 Payroll (`PRL-DEC-50`, `PRL-DEC-52`)

**Cara kerja:**

1. PIC Pajak menerbitkan bukti potong di Coretax seperti biasa. Nomornya diterbitkan Coretax; rumah sakit tidak menomori sendiri.
2. Petugas Payroll mengunduh daftarnya per masa dan mengimpornya ke Payroll.
3. Sistem mencocokkan setiap baris dengan slip yang sudah disahkan berdasarkan NIK/NPWP dan masa. Baris yang tidak cocok ditampilkan untuk diperiksa, tidak ditebak.

**Contoh:** masa Juli 2027, dari 350 baris bukti potong, 348 cocok dan 2 tampil untuk diperiksa.

Sampai nomor diimpor, antarmuka mengirim nomor kosong dengan alasan "bukti potong belum dicatat
Payroll". Impor ini dijadwalkan sesudah antarmuka baca Payroll.

### 5.5 PPN Keluaran Billing (`BKC-DEC-180`, `BKC-DEC-181`, `FIN-DEC-299`)

**Contoh keadaan hari ini:** pada 3 Agustus 2027 pasien rawat jalan menebus obat Rp 200.000,
ditambah PPN Rp 22.000 (contoh tarif), dan membayar tunai Rp 222.000. Seluruh Rp 222.000 sampai ke
Anda sebagai penerimaan kasir, sehingga akun Utang PPN Keluaran tetap nol.

**Sesudah kode baru berjalan:**

- Fakta serah terima Billing → Finance membawa nilai PPN.
- Finance menerbitkan `PPN-KELUARAN-PENJUALAN` senilai Rp 22.000 ke Utang PPN Keluaran **pada tanggal tagihan final**.
- Pembatalan tagihan menghasilkan `PEMBALIKAN-PPN-KELUARAN-PENJUALAN` pada tanggal koreksi.

**Saat pengakuan.** PPN masuk masa tanggal tagihan final, juga untuk porsi yang ditanggung asuransi.

**Contoh:** pasien asuransi menebus obat Rp 300.000 + PPN Rp 33.000 pada 3 Agustus 2027, dan asuransi
baru membayar 15 Oktober. PPN Rp 33.000 masuk masa **Agustus**.

**Sumber lain PPN Keluaran.** PPN atas sewa unit tenant dan sewa lahan parkir ditagih Finance
dalam dua komponen (nilai sewa dan PPN), sesuai evidence/18 bagian 7.4.

### 5.6 Jasa tenaga medis — `C-01` ditutup (`MF-DEC-019`, `MF-DEC-020`, `PRL-DEC-51`, `FIN-DEC-300`)

**Cara kerja:**

1. Medical Fee menghitung jasa seperti biasa.
2. Status penerima dibaca otomatis dari HR pada tanggal akhir periode jasa: punya hubungan kerja aktif sebagai pegawai, atau tidak. Petugas tidak memilih apa pun.
3. Satu hak jasa hanya punya satu jalur bayar. Penjaga ini sudah ada di Payroll.

| Penerima | Jalur | Pemotong dan dasar hitung | Contoh Juli 2027 |
|---|---|---|---|
| Pegawai (dokter, perawat) | Slip Payroll | Payroll: jasa dijumlahkan dengan gaji, tarif efektif bulanan pegawai, dihitung ulang di masa terakhir tahun pajak; satu bukti potong | dr. Sari, gaji Rp 15.000.000 + jasa Rp 25.000.000 → dipotong atas Rp 40.000.000 |
| Bukan pegawai | Utang Finance, dibayar dua tahap | Finance: DPP = 50% × jasa kotor hak penerima, **sebelum** kasbon/KSO/iuran; tarif progresif Pasal 17 | dr. Budi, jasa Rp 20.000.000, kasbon Rp 1.000.000 → DPP Rp 10.000.000; dengan tarif 5%, PPh 21 Rp 500.000; transfer Rp 18.500.000 |
| Berbentuk badan (klinik, KSO) | Utang Finance | Finance: PPh 23 atas nilai jasa | Klinik Mata Sejahtera, jasa Rp 30.000.000 → dengan tarif 2%, PPh 23 Rp 600.000 |

Angka tarif tidak ditulis dalam keputusan. Tarif disimpan sebagai versi **Kebijakan PPh** yang
disahkan, sehingga perubahan peraturan cukup ditangani dengan versi baru.

**Keadaan hari ini, supaya tidak ada anggapan keliru:** sampai ketiga perubahan ini dibangun —
Medical Fee berhenti menyerahkan jasa pegawai ke Finance, jalur Payroll dinyalakan, dan Finance
membuka pembayaran utang jasa medis — PPh 21 jasa tenaga medis **masih belum dipotong siapa pun**.
Temuan 1 surat Anda tetap benar sampai saat itu.

---

## 6. Yang kami minta dari Anda

| # | Permintaan | Kenapa | ID kami |
|---:|---|---|---|
| 1 | Ratifikasi kode `PEMBAYARAN-PAJAK` (debit utang pajak, kredit bank) | Setoran pajak adalah kas keluar Finance (bagian 5.1) | `FIN-OQ-145` |
| 2 | Ratifikasi kode `PPN-KELUARAN-PENJUALAN` dan `PEMBALIKAN-PPN-KELUARAN-PENJUALAN` | Membawa PPN Keluaran Billing ke buku besar (bagian 5.5) | `FIN-OQ-148` |
| 3 | Usulan dan ratifikasi kode `POTONGAN-PPH42-PIUTANG` beserta pembaliknya | PPh 4(2) yang dipotong penyewa badan usaha atas sewa tenant dan lahan parkir — sesuai janji evidence/18 bagian 7.4 untuk mengusulkannya sesudah konfirmasi PIC Pajak | `FIN-OQ-150` |
| 4 | Bila potongan pajak dikoreksi pada bulan berbeda dari transaksi asalnya, di masa mana baris koreksi dihitung dalam rekonsiliasi: masa asal (mengikuti pembetulan bukti potong) atau bulan jurnal koreksinya? | Kami mengisi masa pajak transaksi asal **dan** tanggal koreksi pada kedua baris; penempatannya dalam rekonsiliasi adalah aturan Anda | `FIN-OQ-147` |
| 5 | Penerimaan koreksi aturan 2 butir 12: nama badan usaha tampil utuh | Bagian 5.3 | `FIN-OQ-149` |

Seperti kode lain yang belum diratifikasi, baris outbox untuk kode 1 sampai 3 tetap ditulis, tetapi
pengirimannya oleh worker ditahan sampai ratifikasi Anda turun.

**Untuk Cakupan A (Rekap Akun Pajak).** Karena PPh 22 tidak berlaku sebagai pemungut, akun yang
ditandai PPh 22 di Bagan Akun hanya menampung PPh 22 impor yang dijurnal manual sebagai pajak
dibayar di muka.

---

## 7. Yang masih tersisa dari sisi PIC Pajak

| # | Butir | ID |
|---:|---|---|
| 1 | Contoh berkas unduhan daftar bukti potong PPh 21 dari Coretax, bulanan dan tahunan. Diserahkan saat impor Payroll dirancang; tidak memblokir antarmuka baca | `DEC-PRL-018` |

Seluruh ketetapan lain dari surat Anda sudah dijawab di bagian 3 dan 4.

---

## 8. Yang belum kami janjikan

- **Jadwal antarmuka.** Ratifikasi tidak disertai tanggal. Setiap modul menjadwalkan satu task antarmuka sesudah lampiran format dari Anda kami terima.
- **Kejadian akuntansi Payroll** (butir 20.9). Belum dijadwalkan.
- **Migration.** Jenis potongan baru, kolom DPP dan tarif, dan kolom pembalik membutuhkan perubahan skema. Perubahan itu dibuat lewat alur task biasa, bukan oleh surat ini.
- **Parkir yang dikelola RS sendiri.** Bila kelak RS menyelenggarakan parkir dengan karcis sendiri, perlakuan pajaknya diputuskan ulang.
- **Coretax, e-Bupot, dan SPT.** Tetap di luar cakupan, sesuai surat Anda bagian 10.

---

## 9. Sesudah surat ini

| Langkah | Pelaku |
|---|---|
| Ratifikasi dicatat di decision log Accounting dan masuk kontrak lintas modul | Accounting |
| Lampiran format antarmuka dikirim kepada kami | Accounting |
| Ratifikasi tiga kode baru (bagian 6, permintaan 1–3) dan jawaban permintaan 4–5 | Accounting |
| Desain slice antarmuka pajak, register setoran, potongan pajak pembayaran dan penerimaan, jalur jasa medis, dan PPN Keluaran | Finance, Payroll, Billing, Medical Fee |

---

## 10. Rujukan

| Berkas | Isi |
|---|---|
| `finance-management/00-interview-decisions.md`, bagian *Pass `/grill-me` (Amendment) — Jawaban surat Accounting nomor 20* | Scope, fakta source `F-PJK-01`..`09`, `FIN-DEC-293`..`303`, asumsi, pertanyaan terbuka, kriteria penerimaan `AC-PJK-01`..`12` |
| `payroll-management/00-interview-decisions.md` bagian 8 | `PRL-DEC-49`..`52`, `A-PRL-PJK-01`..`02`, `DEC-PRL-018` |
| `billing-kasir/00-interview-decisions.md`, bagian *Jawaban surat Accounting nomor 20* | `BKC-DEC-179`..`181`, `BKC-OQ-152`, `BKC-AC-127`..`128` |
| `medical-fee/00-interview-decisions.md`, bagian *jawaban surat Accounting nomor 20* | `MF-DEC-019`, `MF-DEC-020` |
| `accounting/evidence/18` bagian 7.4 | Panduan awal pajak sewa tenant dan lahan parkir yang kini ditetapkan (`FIN-DEC-303`) |
| Source Finance | `Payable/Models/FinPaymentDeduction.cs`, `Payable/Services/FinancePaymentService.cs` (`UpdateAsync`, `CancelAsync`, baris 123 dan 293), `Collection/Models/FinReceiptDeduction.cs`, `AccountingIntegration/Models/FinAccountingEventOutbox.cs` |
| Source Payroll | `Models/PrlPayrollRun.cs` (`LegalEntityId`), `Services/PayrollMedicalFeeIntakeService.cs`, `Services/PayrollFinanceHandoffGuard.cs`, `Services/PayrollReportService.cs` |
| Source Billing | `Billing/Services/BillingCalculationService.cs` (`ApplyInvoiceTax`), `MasterData/Models/MstTaxRule.cs` |
