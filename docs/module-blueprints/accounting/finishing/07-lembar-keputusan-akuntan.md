# Lembar Keputusan Akuntan — Modul Akuntansi SIMRS

| | |
|---|---|
| Untuk | Akuntan rumah sakit |
| Dari | Rizki |
| Tanggal | 16 Desember 2026 |
| Lampiran 1 | [`02-draf-bagan-akun-rs.csv`](02-draf-bagan-akun-rs.csv) — daftar 144 akun usulan |
| Lampiran 2 | [`03-draf-katalog-kejadian-aturan-posting.csv`](03-draf-katalog-kejadian-aturan-posting.csv) — 69 jenis transaksi dari modul Keuangan yang dijurnal otomatis, ditambah kiriman saldo bulanan untuk pencocokan |
| Cara mengisi | Isi kolom **Keputusan**. Tandai baris lampiran yang perlu diubah. Bila ragu, tulis pertanyaannya di kolom yang sama. Tanda tangani bagian 7 |

Modul Akuntansi sudah diuji satu tahun buku penuh pada data uji, Januari sampai Desember 2026
termasuk tutup tahun. Sebelum dipakai untuk pembukuan sungguhan, butir di bawah ini harus
diputuskan akuntan.

Setiap **usulan** adalah angka yang dipakai saat uji. Usulan disusun agen AI atas permintaan Rizki
dari pola umum rumah sakit swasta, **bukan** dari data rumah sakit ini, dan boleh diubah seluruhnya.

## 1. Keputusan yang menahan mulai pembukuan

| No | Yang diputuskan | Usulan | Keputusan |
|---|---|---|---|
| 1.1 | Bagan akun. Cocokkan lampiran 1 dengan pembukuan yang berjalan sekarang | 144 akun: 30 akun induk dan 114 akun transaksi. Bentuk kode `1-1001` diwajibkan sistem | ☐ Setuju tanpa perubahan<br>☐ Setuju dengan perubahan yang ditandai di lampiran 1 |
| 1.2 | Akun tujuan laba atau rugi saat tutup tahun | `3-2001` Saldo Laba Ditahan | |
| 1.3 | Tanggal mulai pembukuan di sistem | Saran: awal tahun buku (1 Januari), supaya laba rugi setahun utuh di satu sistem. Bila mulai di tengah tahun, cara memasukkan laba rugi berjalan perlu dibicarakan dengan Rizki | Tanggal: ……………… |
| 1.4 | Saldo awal setiap akun pada tanggal mulai | Belum ada. Diambil dari neraca penutup pembukuan lama. Jumlah debit harus sama dengan jumlah kredit | Diserahkan tanggal: ……………… |
| 1.5 | Sumber jurnal penyusutan aset tetap. **Pilih satu.** Bila keduanya berjalan, penyusutan tercatat dua kali | (a) Jurnal berulang bulanan yang disusun di modul Akuntansi; sudah diuji.<br>(b) Dikirim otomatis dari modul Aset per aset; belum siap dipakai | ☐ a ☐ b |

## 2. Persetujuan jurnal, anggaran, dan tutup bulan

Sistem dapat meminta 1, 2, atau 3 tingkat persetujuan menurut nilai jurnal:

- Tingkat 1: Penyetuju.
- Tingkat 2: Manajer Akuntansi.
- Tingkat 3: Direktur Keuangan.

Pembuat jurnal tidak dapat menyetujui jurnalnya sendiri. Jenis jurnal yang tidak punya aturan
cukup disetujui satu orang, berapa pun nilainya.

| Jenis jurnal | Dipakai untuk | Usulan saat uji | Keputusan |
|---|---|---|---|
| JU Jurnal Umum | Transaksi manual sehari-hari | 2 tingkat mulai Rp 25 jt; 3 tingkat mulai Rp 100 jt | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |
| JP Jurnal Penyesuaian | Penyesuaian akhir bulan, termasuk penyusutan | Tanpa aturan, 1 tingkat | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |
| JB Jurnal Pembalik | Membalik jurnal sebelumnya, misalnya akrual | Tanpa aturan, 1 tingkat | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |
| SA Saldo Awal | Saldo awal saat mulai | Tanpa aturan, 1 tingkat | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |
| JA Jurnal Alokasi | Pembagian biaya unit penunjang | Tanpa aturan, 1 tingkat | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |
| JT Jurnal Tutup Tahun | Memindahkan laba rugi ke laba ditahan | Tanpa aturan, 1 tingkat. Saat uji, jurnal tutup tahun Rp 784 jt disahkan dengan satu persetujuan | 2 tingkat mulai Rp ………<br>3 tingkat mulai Rp ……… |

| No | Yang diputuskan | Usulan | Keputusan |
|---|---|---|---|
| 2.1 | Jumlah tingkat persetujuan anggaran | 3 tingkat: Penyetuju, Manajer, Direktur | ☐ 1 ☐ 2 ☐ 3 |
| 2.2 | Jumlah tingkat persetujuan tutup bulan | 1 tingkat: Direktur Keuangan. Bila 2 atau 3 tingkat, perlu satu orang direksi lagi sebagai penyetuju | ☐ 1 ☐ 2 ☐ 3 |

Isi nama petugas bila sudah diketahui. Admin sistem memakainya untuk membuat akun.

| Peran | Tugas | Nama |
|---|---|---|
| Staf Akuntansi | Menyusun dan mengajukan jurnal dan anggaran | |
| Penyetuju | Persetujuan tingkat 1 | |
| Manajer Akuntansi | Persetujuan tingkat 2, mengesahkan jurnal, menutup bulan dan tahun | |
| Direktur Keuangan | Persetujuan tingkat 3, menyetujui tutup bulan | |
| Admin Akuntansi | Mengatur bagan akun, aturan persetujuan, dan aturan jurnal otomatis | |
| Auditor | Membaca seluruh isi tanpa mengubah | |
| Pembaca laporan | Membaca laporan, misalnya pimpinan unit | |

## 3. Pertanyaan tentang bagan akun

| No | Pertanyaan | Akibat pada lampiran 1 | Jawaban |
|---|---|---|---|
| 3.1 | Apakah rumah sakit PKP, dan apakah PPN Masukan dapat dikreditkan? | Bila tidak, `1-4101` PPN Masukan dinonaktifkan dan PPN pembelian dibebankan ke `5-5005` | |
| 3.2 | Berapa rekening bank, dan apakah setiap rekening perlu akun sendiri? | Ditambah rincian di bawah `1-1101` dan `1-1102` | |
| 3.3 | Apakah penerimaan EDC, QRIS, dan transfer dicatat langsung ke bank atau lewat akun perantara? | Usulan memakai `1-1004` Kliring Pembayaran Non-Tunai. Bila langsung ke bank, akun itu dihapus | |
| 3.4 | Apakah pendapatan rawat inap, IGD, dan penunjang juga dipisah per cara bayar seperti rawat jalan? | Ditambah akun per penjamin. Lihat juga 5.2 | |
| 3.5 | Apakah jasa medis dokter dicatat bruto atau neto? | Usulan bruto: pendapatan penuh, lalu `5-1003` Beban Jasa Medis Dokter dan `2-1002` Utang Jasa Medis Dokter | |
| 3.6 | Metode cadangan kerugian piutang | `1-2009` dan `5-5003` | |
| 3.7 | Apakah persediaan dicatat perpetual dari modul Farmasi dan Logistik, atau periodik? | Menentukan kapan `5-1001` Beban Obat dan Alat Kesehatan Terpakai diisi | |
| 3.8 | Pengelompokan aset tetap dan umur manfaatnya | Grup `1-5000` dan `1-6000` | |
| 3.9 | Pajak sewa lahan parkir: PPN, pajak daerah, atau keduanya? | `2-2006` dan `2-2007` | |
| 3.10 | Apakah ada unit usaha selain rumah sakit, misalnya apotek luar atau klinik, yang perlu dipisah? | Grup pendapatan tambahan, atau badan hukum sendiri | |

## 4. Unit biaya dan pembagian biaya

Biaya unit penunjang dapat dibagi ke unit pusat laba setiap bulan. Dasar pembagiannya bebas,
misalnya luas ruangan (m²), jumlah pegawai, atau jumlah pasien, diisi angka per unit tujuan. Saat
uji dipakai enam unit dan dua aturan pembagian.

| No | Yang diputuskan | Keputusan |
|---|---|---|
| 4.1 | Unit mana yang **pusat laba** (menghasilkan pendapatan, misalnya rawat jalan, rawat inap, IGD, laboratorium, radiologi, farmasi) | |
| 4.2 | Unit mana yang **unit penunjang** (misalnya administrasi umum, keuangan, laundri) | |
| 4.3 | Apakah biaya unit penunjang dibagi ke pusat laba setiap bulan? | ☐ Ya ☐ Tidak |

Bila 4.3 = Ya:

| Unit penunjang | Dibagi ke unit | Dasar pembagian (satuan) |
|---|---|---|
| | | |
| | | |
| | | |

## 5. Jurnal otomatis dari modul Keuangan

Lampiran 2 berisi 69 jenis transaksi dari modul Keuangan: penerimaan kasir, piutang, uang muka
pasien, kas kecil, utang supplier dan dokter, serta pajak. Setiap jenis transaksi dijurnal otomatis
ke satu pasangan akun tetap. Baris `SALDO-SUBLEDGER` tidak dijurnal; isinya saldo bulanan untuk
pencocokan akun kontrol (bagian 6). Jurnal otomatis baru berjalan sesudah modul Keuangan
tersambung. Sampai saat itu, transaksi ini dicatat manual.

| No | Yang diputuskan | Usulan | Keputusan |
|---|---|---|---|
| 5.1 | Periksa kolom `Debit`, `Kredit`, dan `Perlakuan` di setiap baris lampiran 2 | Perlakuan **1 = langsung sah** (masuk buku tanpa diperiksa) untuk transaksi rutin. Perlakuan **2 = draf** (menunggu diperiksa staf) untuk enam baris: penyesuaian piutang dan utang, pemutihan piutang, serta pengeluaran, pembalikan, dan penyesuaian kas kecil | ☐ Setuju tanpa perubahan<br>☐ Setuju dengan perubahan yang ditandai di lampiran 2 |
| 5.2 | Pendapatan dari tagihan pasien. Karena satu jenis transaksi menunjuk satu akun, seluruh pendapatan tagihan pasien masuk satu akun `4-1001`. Pemisahan per layanan atau per penjamin butuh kode transaksi terpisah dari modul Keuangan | Sementara satu akun, lalu direklasifikasi manual bila perlu | ☐ Setuju sementara<br>☐ Wajib dipisah sebelum tersambung; dibahas dengan tim Keuangan |

## 6. Sudah ditetapkan sistem — untuk diketahui

Butir di bawah ini tidak perlu diputuskan.

- **Lima akun kontrol** diisi otomatis dari modul Keuangan, dan saldonya dicocokkan dengan modul
  Keuangan setiap tutup bulan. Kelima akun itu adalah `1-1002` Kas Kasir, `1-1003` Kas Kecil,
  `1-2001` Piutang Pasien dan Penjamin, `2-1001` Utang Supplier, dan `2-1002` Utang Jasa Medis
  Dokter.
- **Piutang tidak dipecah per penjamin di buku besar.** Rincian per penjamin ada di modul Keuangan.
- **Saldo awal dicatat lebih dulu.** Akun kontrol baru dikunci untuk jurnal manual sesudah saldo
  awal dicatat. Sampai modul Keuangan tersambung, kas, piutang, dan utang dicatat manual.
- **Tutup bulan** berjalan begini: Manajer mengajukan, Direktur menyetujui, lalu Manajer menutup
  permanen. Pengaju tidak dapat menyetujui pengajuannya sendiri.

## 7. Persetujuan

Saya telah memeriksa lembar ini beserta kedua lampirannya. Keputusan di atas berlaku untuk
pembukuan di modul Akuntansi SIMRS.

| | |
|---|---|
| Nama | |
| Jabatan | |
| Tanggal | |
| Tanda tangan | |

Rizki mencatat keputusan ini di
[`06-daftar-periksa-go-live.md`](06-daftar-periksa-go-live.md) bagian A, lalu menerapkannya di
sistem.
