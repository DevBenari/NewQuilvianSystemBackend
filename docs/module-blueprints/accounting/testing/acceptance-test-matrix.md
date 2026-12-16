# Accounting — Acceptance Test Matrix

| Field | Value |
|---|---|
| `contract_version` | `ACC-TEST-0.1` |
| Status | `draft` — approval adalah tindakan manusia |
| Owner | Rizki (Product/Domain Owner Accounting) |
| `approved_by` / `approved_at` | Belum ada |
| `input_revision` | `02-backend-architecture.md@3`, seluruh kontrak `ACC-*-0.1` |
| Cakupan | MVP tulang punggung akuntansi (`ACC-DEC-009`) |

Matriks ini memuat **jalur berhasil dan jalur gagal**. Setiap epic `MUST HAVE` punya sekurang-
kurangnya satu dari masing-masing.

Seluruh angka pada contoh adalah data samaran. Tidak ada data asli pasien maupun pegawai yang
dipakai — modul ini memang tidak menyimpan keduanya.

## 1. Matriks ringkas

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `FR-ACC-001` | Menambah akun baru | Unit + Integrasi | Baris `AccChartOfAccount` tersimpan dengan kode unik per badan hukum |
| `FR-ACC-002` | Kode akun kembar ditolak | Integrasi | `409` beserta pesan yang menyebut kodenya |
| `FR-ACC-003` | Akun induk tidak muncul pada daftar pilihan | Integrasi | `GET /options` tidak memuat akun ber-`IsPostable` salah |
| `FR-ACC-004` | Akun bersaldo gagal dinonaktifkan | Integrasi | `409` beserta jumlah saldonya |
| `FR-ACC-005` | Kode akun bertransaksi gagal diubah | Integrasi | `409` |
| `FR-ACC-010` | Membangkitkan dua belas periode | Integrasi | 12 baris `AccAccountingPeriod` berstatus terbuka |
| `FR-ACC-011` | Tahun buku ganda ditolak | Integrasi | `409` |
| `FR-ACC-012` | Tutup sementara menolak jurnal umum | Integrasi | `422` beserta nama periode |
| `FR-ACC-013` | Tutup sementara menerima jurnal penyesuaian | Integrasi | Jurnal `JP` berhasil disahkan |
| `FR-ACC-014` | Buka kembali menghasilkan tutup sementara | Integrasi | `PeriodStatus` menjadi `SoftClosed`, bukan `Open` |
| `FR-ACC-015` | Buka kembali tanpa alasan ditolak | Integrasi | `400` |
| `FR-ACC-020` | Menyimpan jurnal draft yang belum seimbang | Integrasi | Jurnal tersimpan berstatus `Draft` |
| `FR-ACC-021` | Mengajukan jurnal timpang ditolak | Unit + Integrasi | `400` beserta angka selisihnya |
| `FR-ACC-022` | Nomor jurnal terbentuk sesuai pola | Unit | Nomor sesuai `{prefix}/{yyyy}/{MM}/{00001}` |
| `FR-ACC-023` | Dua petugas menyimpan bersamaan | Integrasi | Dua jurnal tersimpan dengan nomor berbeda |
| `FR-ACC-024` | Akun beban tanpa unit biaya ditolak | Integrasi | `400` beserta nomor barisnya |
| `FR-ACC-025` | Baris mengisi debit dan kredit sekaligus ditolak | Unit | `400` |
| `FR-ACC-026` | Akun beda badan hukum ditolak | Integrasi | `409` |
| `FR-ACC-030` | Menyetujui lalu mengesahkan jurnal | Integrasi | Status menjadi `Posted`, riwayat persetujuan berisi 3 baris |
| `FR-ACC-031` | Menyetujui jurnal sendiri ditolak | Integrasi | `403` |
| `FR-ACC-032` | Mengesahkan jurnal yang belum disetujui ditolak | Integrasi | `409` |
| `FR-ACC-033` | Mengubah jurnal yang sudah disahkan ditolak | Integrasi | `409` |
| `FR-ACC-034` | Menghapus jurnal yang sudah disahkan ditolak | Integrasi | `409`, baris tetap ada dan `IsDelete` tetap salah |
| `FR-ACC-040` | Membalik jurnal penuh | Integrasi | Jurnal `JB` lahir berstatus menunggu persetujuan; jurnal asal tetap `Posted` |
| `FR-ACC-041` | Membalik dua kali ditolak | Integrasi | `409` beserta nomor jurnal pembalik yang sudah ada |
| `FR-ACC-042` | Koreksi lewat penyesuaian | Integrasi | Jurnal `JP` berisi baris selisih saja |
| `FR-ACC-050` | Neraca saldo seimbang | Integrasi | Total debit sama dengan total kredit; `IsBalanced` benar |
| `FR-ACC-051` | Laporan tidak memuat jurnal belum disahkan | Integrasi | Jurnal `Approved` tidak ikut terhitung |
| `FR-ACC-052` | Buku besar menampilkan saldo berjalan | Integrasi | Saldo berjalan bertambah sesuai urutan tanggal |
| `FR-ACC-053` | Laporan terpisah per badan hukum | Integrasi | Saldo PT A tidak tercampur PT B |
| `FR-ACC-060` | Saldo awal masuk sebagai jurnal | Integrasi | Jurnal `SA` berstatus `Posted`, ikut terhitung di neraca saldo |

## 2. Skenario UAT

Ditulis supaya penguji non-teknis dapat menjalankannya sendiri.

### `UAT-01` — Menyusun daftar akun dan mencatat jurnal pertama *(berhasil)*

**Kondisi awal:** modul baru dipasang. Master jenis jurnal sudah terisi empat baris. Periode
tahun 2027 sudah dibangkitkan. Daftar akun sudah berisi kerangka lima kelompok.

**Langkah:**
1. Administrator menambah akun `1-1001 Kas Besar` di bawah `1 Aset`, ditandai menerima transaksi.
2. Administrator menambah akun `4-1001 Pendapatan Rawat Jalan` di bawah `4 Pendapatan`.
3. Staf akuntansi membuat Jurnal Umum tanggal 5 Januari 2027: debit Kas Besar Rp 2.500.000,
   kredit Pendapatan Rawat Jalan Rp 2.500.000.
4. Staf menekan Ajukan.
5. Supervisor menekan Setujui.
6. Manajer menekan Sahkan.

**Hasil yang diharapkan:** jurnal bernomor `JU/2027/01/00001` berstatus disahkan. Buku besar
akun Kas Besar menampilkan satu baris bersaldo Rp 2.500.000. Neraca saldo Januari 2027 seimbang.

### `UAT-02` — Jurnal belum seimbang tertahan *(gagal)*

**Kondisi awal:** periode Januari 2027 terbuka.

**Langkah:** staf membuat jurnal berisi debit Beban Obat Rp 3.000.000, debit Beban Alat Habis
Pakai Rp 1.500.000, kredit Persediaan Farmasi Rp 4.000.000, lalu menekan Ajukan.

**Hasil yang diharapkan:** pengajuan ditolak dengan pesan "Jurnal belum seimbang. Total debit
Rp 4.500.000, total kredit Rp 4.000.000, selisih Rp 500.000." Jurnal **tetap tersimpan** sebagai
draft, sehingga pekerjaan staf tidak hilang.

### `UAT-03` — Menyetujui jurnal sendiri ditolak *(gagal)*

**Kondisi awal:** Manajer Akuntansi membuat sendiri sebuah jurnal, karena staf sedang cuti.
Manajer memiliki hak menyetujui maupun mengesahkan.

**Langkah:** Manajer membuka jurnal buatannya sendiri lalu menekan Setujui.

**Hasil yang diharapkan:** ditolak dengan pesan "Anda tidak dapat menyetujui jurnal yang Anda
buat sendiri." Tombol Setujui idealnya sudah tidak muncul di layar, tetapi walaupun permintaan
dikirim langsung ke backend, backend tetap menolaknya.

### `UAT-04` — Akun beban tanpa unit biaya tertahan *(gagal)*

**Kondisi awal:** akun `5-1001 Beban Obat` berjenis beban sudah ada. Unit biaya `RI-L3 Rawat
Inap Lantai 3` sudah ada dan aktif.

**Langkah:** staf membuat jurnal dengan baris ketiga berisi debit Beban Obat Rp 4.500.000, tetapi
kolom unit biaya dibiarkan kosong. Staf menekan Ajukan.

**Hasil yang diharapkan:** ditolak dengan pesan "Baris ke-3: akun beban 5-1001 wajib menyebutkan
unit biaya." Setelah unit biaya diisi `RI-L3`, pengajuan berhasil.

### `UAT-05` — Dua petugas menyimpan jurnal bersamaan *(berhasil)*

**Kondisi awal:** dua staf akuntansi masing-masing menyusun Jurnal Umum untuk Januari 2027.

**Langkah:** keduanya menekan Simpan pada waktu hampir bersamaan.

**Hasil yang diharapkan:** kedua jurnal tersimpan dengan nomor berbeda, misalnya
`JU/2027/01/00004` dan `JU/2027/01/00005`. Tidak ada yang menunggu, dan tidak ada yang gagal.
Urutan nomor tidak dijamin sesuai urutan penekanan tombol, dan itu wajar.

### `UAT-06` — Periode tutup sementara menolak jurnal umum *(gagal)*

**Kondisi awal:** periode September 2026 berstatus tutup sementara.

**Langkah:** staf menyusun Jurnal Umum bertanggal akuntansi 20 September 2026, lalu jurnal itu
disetujui dan Manajer menekan Sahkan.

**Hasil yang diharapkan:** pengesahan ditolak dengan pesan "Periode September 2026 sudah ditutup
sementara. Hanya jurnal penyesuaian dan pembalikan yang masih dapat disahkan." Jurnal tetap
berstatus disetujui, tidak hilang.

### `UAT-07` — Periode tutup sementara menerima jurnal penyesuaian *(berhasil)*

**Kondisi awal:** sama seperti `UAT-06`.

**Langkah:** staf menyusun Jurnal Penyesuaian bertanggal akuntansi 20 September 2026 untuk
mencatat penyusutan, lalu jurnal disetujui dan disahkan.

**Hasil yang diharapkan:** pengesahan berhasil. Inilah pembeda antara tutup sementara dan tutup
permanen.

### `UAT-08` — Membuka kembali periode yang sudah tutup permanen *(berhasil)*

**Kondisi awal:** periode September 2026 berstatus tutup permanen, laporannya sudah dikirim ke
manajemen. Ditemukan kesalahan besar.

**Langkah:** Manajer menekan Buka Kembali, lalu mengisi alasan "Ditemukan kesalahan pencatatan
beban listrik sebesar Rp 12.000.000 pada pemeriksaan internal."

**Hasil yang diharapkan:** periode menjadi **tutup sementara**, bukan terbuka. Alasan tersimpan
dan tercatat di jejak audit. Setelah itu jurnal penyesuaian bisa masuk, tetapi jurnal umum
September yang baru tetap ditolak.

### `UAT-09` — Membuka kembali tanpa alasan ditolak *(gagal)*

**Langkah:** Manajer menekan Buka Kembali lalu langsung menekan Simpan tanpa mengisi alasan.

**Hasil yang diharapkan:** ditolak dengan pesan "Alasan pembukaan kembali wajib diisi." Status
periode tidak berubah.

### `UAT-10` — Koreksi salah akun lewat pembalikan penuh *(berhasil)*

**Kondisi awal:** jurnal `JU/2026/09/00012` sudah disahkan, berisi debit Beban Air Rp 12.000.000
dan kredit Utang Rp 12.000.000. Seharusnya Beban Listrik, bukan Beban Air.

**Langkah:** Manajer membuka jurnal itu, menekan Balik, memilih pembalikan penuh, dan mengisi
alasan. Setelah jurnal pembalik disetujui dan disahkan, staf membuat jurnal baru yang benar.

**Hasil yang diharapkan:** lahir jurnal `JB/2026/09/00001` berisi kredit Beban Air Rp 12.000.000
dan debit Utang Rp 12.000.000. Jurnal asal **tetap** berstatus disahkan dan isinya tidak berubah
sama sekali. Saldo Beban Air kembali nol.

### `UAT-11` — Koreksi salah nominal lewat penyesuaian *(berhasil)*

**Kondisi awal:** jurnal beban listrik tercatat Rp 12.000.000, seharusnya Rp 12.500.000. Akunnya
sudah benar.

**Langkah:** Manajer menekan Balik, memilih jurnal penyesuaian, lalu mengisi baris selisih: debit
Beban Listrik Rp 500.000 dan kredit Utang Rp 500.000.

**Hasil yang diharapkan:** lahir jurnal `JP` berisi selisih Rp 500.000 saja, bukan pembalikan
penuh Rp 12.000.000. Saldo Beban Listrik menjadi Rp 12.500.000.

### `UAT-12` — Membalik jurnal dua kali ditolak *(gagal)*

**Kondisi awal:** jurnal `JU/2026/09/00012` sudah pernah dibalik dengan `JB/2026/09/00001`.

**Langkah:** Manajer membuka jurnal `JU/2026/09/00012` lalu menekan Balik lagi.

**Hasil yang diharapkan:** ditolak dengan pesan "Jurnal ini sudah pernah dibalik dengan jurnal
JB/2026/09/00001."

### `UAT-13` — Jurnal yang sudah disahkan tidak dapat diubah maupun dihapus *(gagal)*

**Langkah:** penguji mencoba dua hal pada jurnal berstatus disahkan: menekan Ubah, lalu mengirim
permintaan hapus langsung ke backend tanpa lewat layar.

**Hasil yang diharapkan:** keduanya ditolak. Baris jurnal masih ada di database, dan penanda
`IsDelete` tetap bernilai salah. Ini membuktikan `ACC-DEC-006` ditegakkan di backend, bukan hanya
disembunyikan di layar.

### `UAT-14` — Neraca saldo seimbang dan tidak mencampur status *(berhasil)*

**Kondisi awal:** periode Januari 2027 memuat lima jurnal disahkan dan dua jurnal yang baru
disetujui tetapi belum disahkan.

**Langkah:** penguji membuka Neraca Saldo Januari 2027.

**Hasil yang diharapkan:** total debit sama persis dengan total kredit. Dua jurnal yang belum
disahkan **tidak** ikut terhitung. Bila salah satu dari kedua jurnal itu kemudian disahkan,
neraca saldo berubah dan tetap seimbang.

### `UAT-15` — Pembukuan dua badan hukum tidak tercampur *(berhasil)* — **`DEFERRED`**

> **Ditunda oleh `ACC-DEC-041`, 2 September 2026.** MVP berjalan pada **satu** badan hukum,
> sehingga skenario ini tidak dapat dijalankan pada rilis pertama. Ia **tidak dihapus**: seluruh
> penegakan yang diujinya — kode akun unik per badan hukum, dan jurnal yang menolak akun milik
> badan hukum lain — **tetap dibangun** dan tetap diuji lewat test integrasi `BE-ACC-010`.
> `UAT-15` kembali berlaku begitu badan hukum kedua didaftarkan, dan pada saat itu `ACC-DEP-008`
> sudah wajib selesai lebih dahulu.

**Kondisi awal:** PT Sehat Sentosa dan PT Sehat Mandiri sama-sama punya akun berkode
`1-1001 Kas Besar`. Masing-masing punya jurnal sendiri.

**Langkah:** penguji membuka Neraca Saldo untuk PT Sehat Sentosa, lalu untuk PT Sehat Mandiri.

**Hasil yang diharapkan:** saldo Kas Besar keduanya berbeda dan tidak pernah tercampur. Menyusun
jurnal PT Sehat Sentosa yang memuat akun milik PT Sehat Mandiri ditolak.

### `UAT-16` — Saldo awal menjadi titik mulai pembukuan *(berhasil)*

**Kondisi awal:** sistem baru akan dipakai mulai 1 Januari 2027. Saldo akhir dari sistem lama
sudah disiapkan pemilik proses.

**Langkah:** staf membuat jurnal berjenis Saldo Awal bertanggal akuntansi 1 Januari 2027,
mengisi seluruh saldo pembuka. Jurnal disetujui, lalu Manajer mengesahkan setelah mendapat
persetujuan pimpinan keuangan.

**Hasil yang diharapkan:** jurnal `SA/2027/01/00001` berstatus disahkan. Neraca saldo Januari
2027 menampilkan saldo pembuka itu, dan tetap seimbang. Seluruh jurnal berikutnya bertumpu di
atasnya.

### `UAT-17` — Akun bersaldo gagal dinonaktifkan *(gagal)*

**Kondisi awal:** akun `1-1201 Piutang Asuransi X` bersaldo Rp 15.000.000.

**Langkah:** administrator menekan Nonaktifkan pada akun itu.

**Hasil yang diharapkan:** ditolak dengan pesan "Akun masih bersaldo Rp 15.000.000 dan tidak
dapat dinonaktifkan. Pindahkan saldonya lebih dahulu lewat jurnal." Setelah saldonya dipindahkan
lewat jurnal yang disahkan, penonaktifan berhasil.

### `UAT-18` — Mengubah jenis jurnal sistem ditolak *(gagal)*

**Kondisi awal:** master jenis jurnal berisi empat baris. `JB` (Jurnal Pembalik) dan `SA` (Saldo
Awal) bertanda sistem.

**Langkah:** administrator membuka jenis `SA`, mengubah awalan nomornya dari `SA` menjadi `SAL`,
lalu menekan Simpan.

**Hasil yang diharapkan:** ditolak dengan pesan "Jenis jurnal SA dipakai sistem dan kode maupun
awalan nomornya tidak dapat diubah." Awalan nomor tetap `SA`, sehingga jurnal saldo awal yang
sudah ada tidak kehilangan pola nomornya.

**Kenapa skenario ini ada:** proses pembalikan dan saldo awal memanggil jenis jurnal ini
berdasarkan kodenya. Bila kodenya berubah, kedua proses itu berhenti bekerja tanpa pesan yang
jelas.

### `UAT-19` — Saldo awal tidak seimbang ditolak *(gagal)*

**Kondisi awal:** sistem baru akan dipakai mulai 1 Januari 2027. Daftar akun sudah terisi.

**Langkah:** staf membuat jurnal berjenis Saldo Awal berisi debit Kas Besar Rp 150.000.000, debit
Piutang Penjamin Rp 80.000.000, dan kredit Modal Disetor Rp 200.000.000. Lalu menekan Ajukan.

**Hasil yang diharapkan:** ditolak dengan pesan "Jurnal belum seimbang. Total debit
Rp 230.000.000, total kredit Rp 200.000.000, selisih Rp 30.000.000." Jurnal tetap tersimpan
sebagai draft.

**Kenapa skenario ini ada:** saldo awal adalah satu-satunya jurnal yang menjadi titik tumpu
seluruh pembukuan berikutnya. Bila ia masuk dalam keadaan timpang, setiap neraca saldo setelahnya
ikut timpang dan sumbernya sulit dilacak. Skenario ini membuktikan saldo awal tidak mendapat
pengecualian dari aturan keseimbangan, walaupun jenis jurnalnya khusus.

## 3. Catatan menjalankan test integrasi

Test integrasi menerapkan migration dan menulis baris nyata. Ia **wajib** menunjuk database
khusus test yang namanya mengandung `test`.

**Jangan pernah** mengarahkannya ke database pengembangan bersama. Database itu dipakai satu tim,
dan menulis ke sana mengubah data yang sedang dipakai orang lain.

Proyek unit test berjalan tanpa database sama sekali, sehingga aman dijalankan kapan saja.


---

## 4. Finishing ACC-FIN-005 + 008 *(24 November 2026, **`approved`**, `GATE-DESAIN-1124`)*

Diuji lewat Swagger dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test
(`ACC-DEC-081`; kesepakatan kerja Rizki). Data uji dibuat lewat layar Jurnal yang ada. Angka berikut
data samaran.

| Skenario | Requirement | Langkah | Hasil yang diharapkan |
|---|---|---|---|
| `F1` | `FR-FIN-041` | Buat jurnal beban Rp 1.000.000 lalu biarkan Draft; buka laba rugi periodenya | Beban tidak bertambah |
| `F2` | `FR-FIN-011` | Pada tahun buku uji yang sudah ditutup `JT`, buka laba rugi periode terakhirnya | Laba bersih YTD = pendapatan − beban sebenarnya, bukan Rp 0 |
| `F3` | `FR-FIN-011` | Balik penuh jurnal `JT` tahun uji, sahkan pembaliknya, buka laba rugi periode yang sama | Laba bersih tidak berubah dari `F2` |
| `F4` | `FR-FIN-021` | Tahun uji belum ditutup; buka neraca periode pertama tahun berikutnya | Baris Laba Tahun Lalu Belum Ditutup + peringatan; Seimbang |
| `F5` | `FR-FIN-021` | Sesudah `JT` disahkan, buka neraca yang sama | Baris tahun lalu hilang; Laba Ditahan naik sebesar baris itu; total ekuitas tetap |
| `F6` | `FR-FIN-010` | Bandingkan laba rugi YTD periode terakhir tahun buku dengan neraca saldo periode itu | Total pendapatan dan beban sama dengan saldo akun-akunnya, di luar jurnal `JT` |
| `F7` | `FR-FIN-010` | Buka laba rugi pada tahun buku pertama di sistem | Pembanding dan selisih `—` beserta alasannya |
| `F8` | `FR-FIN-012` | Akun Akumulasi Penyusutan bersaldo kredit | Tampil dalam kurung, mengurangi subtotal aset tetap |
| `F9` | `FR-FIN-012` | Akun bernilai nol di semua kolom; centang Tampilkan akun bersaldo nol | Tersembunyi lalu tampil |
| `F10` | `FR-FIN-001` | Buku besar akun beban dengan dua unit biaya; saring satu unit | Saldo awal, berjalan, dan akhir hanya dari unit itu; catatan bagian unit tampil |
| `F11` | `FR-FIN-013` | Laba rugi disaring unit biaya | Hanya baris unit itu; catatan tetap tampil |
| `F12` | `VAL-GL-01` | Kirim `CostCenterId` milik badan hukum lain lewat Swagger | `400` "Unit biaya tidak ditemukan pada badan hukum ini." |
| `F13` | `FR-FIN-003` | Buku besar akun yang menerima jurnal hasil kejadian | Asal "{modul} · {nomor transaksi}"; klik membuka kejadian; nomor jurnal membuka rincian jurnal |
| `F14` | `FR-FIN-005` | Klik baris akun di neraca | Buku besar akun itu terbuka dengan rentang sampai tanggal kolom |
| `F15` | `FR-FIN-004` | Unduh CSV buku besar yang lebih dari satu halaman | Berkas memuat seluruh baris, saldo awal, saldo akhir; angka sama dengan layar |
| `F16` | `FR-FIN-041` | Pengguna tanpa `GeneralLedger : Read` memanggil kedelapan endpoint | `403` semuanya |
| `F17` | `FR-FIN-015` | Buka laba rugi lalu unduh; buka buku besar | Dua baris log tanpa nominal untuk laba rugi; nol baris untuk buku besar |
| `F18` | `FR-FIN-030` | Unduh CSV neraca saldo | Tersedia; isi sama dengan layar |
| `F19` | `VAL-GL-06` | Unduh buku besar lebih dari 50.000 baris | `422` dengan anjuran mempersempit rentang |
| `F20` | `FR-FIN-014` | Buka CSV laba rugi di Excel komputer rumah sakit | Kolom terpisah benar; angka terbaca angka, bukan teks |

`F19` dan `F20` ditambahkan saat desain (`VAL-GL-06`, `evidence/19` butir 14b); `F1`..`F18` berasal dari
decision log.

**Register hasil developer verification (bukan UAT).** Diisi agent dari bukti mentah di
`QuilvianSystemFrontendDev/test-with-agy/accounting/`. Skenario yang tidak tercantum belum dijalankan.

| Skenario | Tanggal | Hasil | Bukti |
|---|---|---|---|
| `F1` | 25 Nov 2026 | `PASS` — jurnal Ditolak dan Diajukan yang menyentuh 4001 tidak masuk laba rugi | `fin-008-02-20261125` `06-jajak-draft` |
| `F2` | 25 Nov 2026 | `PASS` — laba rugi 2019-12 identik sebelum dan sesudah JT/2019/12/00001 | sama, J3 |
| `F3` | 25 Nov 2026 | `PASS` — tetap identik sesudah JB/2019/12/00001 disahkan | sama, J5 |
| `F4` | 25 Nov 2026 | `PASS` (API dan layar) — 2026-09: baris Laba Tahun Lalu Belum Ditutup 270.000, `UnclosedFiscalYears = [2019]`, seimbang | `fin-008-03-20261125` N2, N3, P2; `fin-008-03-20261125` S3 |
| `F5` | 25 Nov 2026 | `PASS` (API; layar: tahun 2020 tidak lagi disebut sesudah JT) — sesudah JT/2020/12/00001: baris tahun lalu turun 330.000 → 270.000, akun laba ditahan naik 60.000, total ekuitas tetap | sama, P3; `fin-008-03-20261125` S3 |
| `F6` | 25 Nov 2026 | `PASS` — YTD 2026-12 = saldo neraca saldo 2026-12 per akun (sebelum data 2019 dibuat) | sama, I3 |
| `F7` | 25 Nov 2026 | `PASS` — tanpa pembanding: `null` + alasan; dengan pembanding (2020 lawan 2019): angka dan selisih | sama, I2, J4 |
| `F8` | 25 Nov 2026 | `PASS` untuk laba rugi — 4-1002 −30.000 mengurangi subtotal, di layar tampil "(Rp 30.000)" dan dibaca "minus"; neraca (API dan layar): 1-1004 tampil (Rp 40.000) dan mengurangi subtotal 1-1000 | sama, J1; `07-uji-layar` L11; `fin-008-03-20261125` P1; `fin-008-03-20261125` S5 |
| `F9` | 25 Nov 2026 | `PASS` untuk laba rugi (API dan layar) dan neraca (API) | sama, I4, I5; `07-uji-layar` L5; `fin-008-03-20261125` N6 |
| `F11` | 25 Nov 2026 | `PASS` (API dan layar) | sama, I6; `07-uji-layar` L6 |
| `F10` | 24 Nov 2026 | `PASS` — akun 4001 unit `CC-MMC-00001` | `fe-acc-fin-005-01-20261124` A1/A2, U3 |
| `F12` | 24 Nov 2026 | `PASS` — `400` pada ketiga endpoint buku besar | sama, A8 |
| `F13` | 24 Nov 2026 | `PASS` untuk asal Manual dan Kejadian | sama, A5, U5, U7 |
| `F14` | 24 + 25 Nov 2026 | `PASS` — saringan dari alamat (U6); klik angka laba rugi membuka Buku Besar dengan rentang kolom (L8); klik saldo neraca membuka Buku Besar dari awal data sampai tanggal kolom, termasuk kolom pembanding (S8, S9) | `fe-acc-fin-005-01-20261124` U6, U8; `fin-008-02-20261125` L8; `fin-008-03-20261125` S8, S9 |
| `F15` | 24 + 25 Nov 2026 | `PASS` — berkas = layar; uji ulang sesudah penguatan identik | sama, A6/U4; `fin-005-01-ujiulang-20261125` U4; `fin-008-01-20261125` B7 |
| `F16` | 24 + 25 Nov 2026 | `PASS` — `403` untuk 8 dari 8 endpoint | `fe-acc-fin-005-01-20261124` U10; `fin-008-01-20261125` B6, V8; `fin-008-02-20261125` I11, L16; `fin-008-03-20261125` N10 |
| `F17` | 24 + 25 Nov 2026 | `PASS` — log unduhan buku besar dan neraca saldo, serta log baca dan unduh laba rugi dan neraca, tanpa nominal | A12; `fin-008-01-20261125` B8; `fin-008-02-20261125` I15; `fin-008-03-20261125` N12 |
| `F18` | 25 Nov 2026 | `PASS` — 5 akun, total dan status sama dengan JSON; CSV dari layar = CSV dari API | `fin-008-01-20261125` B1–B5, V5 |
| `F19` | — | **Ditunda** — runtime `WAIVED` (`ACC-DEC-156`); source tujuh butir terbukti. Untuk neraca saldo (`ACC-DEC-157`) hanya penanganan pesan di layar yang diuji, dengan simulasi (V10) | Laporan `BE-ACC-FIN-005-01` bagian 8 |
| `F20` | — | `NOT RUN` — butuh Excel komputer rumah sakit; milik tim UAT | — |



## 5. Amendment ACC-FIN-001 Master COA *(25 November 2026, **`approved`**, `GATE-DESAIN-1125`)*

Diuji lewat Swagger dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test
(`ACC-DEC-081`; kesepakatan kerja Rizki). Data uji = akun berawalan nama "UJI COA" yang dibuat lewat
layar atau API, lalu dinonaktifkan sesudah uji (akun tidak dapat dihapus). Skenario klasifikasi
(`F34`..`F39`) baru dapat dijalankan sesudah migration `AddChartOfAccountReportClassification`
diterapkan Rizki. Kode akun di bawah mengikuti isi DB dev 25 November 2026 dan bergeser bila data
berubah; yang diuji adalah aturannya.

| Skenario | Requirement | Langkah | Hasil yang diharapkan |
|---|---|---|---|
| `F25` | `FR-FIN-050` | Tambah Akun, induk 1-1000, nama "UJI COA Bank", tanpa kode | Pratinjau `1-1005`; tersimpan `1-1005`; toast menyebut kode dari respons |
| `F26` | `FR-FIN-050` | Pratinjau untuk induk 1-0000 dan 3-0000 | `1-5000` dan `3-4000` — celah tidak diisi (`ACC-DEC-172` butir 1) |
| `F27` | `FR-FIN-053` | `POST` lewat Swagger dengan `accountCode` "9901" di bawah 1-1000, tidak menerima transaksi; lalu Tambah Akun di bawah 9901 lewat layar | Kode 9901 dipertahankan; anaknya `9901.01` |
| `F28` | `FR-FIN-050` | Dua `POST` serentak tanpa kode di bawah induk yang sama (skrip) | Dua akun tersimpan dengan dua kode berurutan; nol `409` |
| `F29` | `VAL-COA-06` | Tambah Akun tanpa induk, jenis Aset | `409` "Akun tingkat 1 untuk jenis Aset sudah ada (1-0000). …" — terlihat sejak pratinjau |
| `F30` | `VAL-COA-14` | `POST` berkode manual 20 karakter "UJI-PANJANG-12345678" sebagai induk; pratinjau anaknya | `409` "Kode induk … terlalu panjang …". Batas 999 dan 99 (`VAL-COA-13`) dibuktikan dari source |
| `F31` | `FR-FIN-051` | `POST` di bawah 1-1000 dengan `accountType` Liabilitas; lalu tanpa `accountType` | Pertama `409` "Jenis akun harus sama dengan akun induk 1-1000 (Aset)."; kedua tersimpan berjenis Aset. Di layar, Jenis Akun terkunci "Aset" |
| `F32` | `VAL-COA-05` | Perbarui akun uji berjenis Aset, pindahkan induk ke 2-1000 | `409` dengan pesan yang sama |
| `F33` | `FR-FIN-052` | Perbarui kode akun uji sebelum dipakai jurnal; regresi: akun yang sudah `Posted` | Sebelum `Posted` boleh; sesudah → `409` (lama) |
| `F34` | `FR-FIN-054` | Perbarui 1-1000: Lancar + Kas dan Setara Kas; buka Rincian 1-1004 | 1-1004 "Lancar (ikut 1-1000)" · "Kas dan Setara Kas (ikut 1-1000)" |
| `F35` | `VAL-COA-08`..`10` | Lewat Swagger: klasifikasi pada 4-1002; sub-klasifikasi pada 2-1001; sub-klasifikasi Persediaan pada 1-4001 sesudah 1-4000 diisi Tidak Lancar | Ketiganya `400` dengan pesan masing-masing |
| `F36` | `VAL-COA-11` | Akun uji di bawah 1-1000 diberi sub-klasifikasi Kas sendiri; lalu ubah 1-1000 menjadi Tidak Lancar | `409` menyebut kode akun uji; 1-1000 tidak berubah |
| `F37` | `FR-FIN-054` | Perbarui 1-1003 menjadi Tidak Lancar | 1-1003 efektif Tidak Lancar, sub-klasifikasi "Tidak berlaku"; 1-1004 tetap Lancar · Kas |
| `F38` | `FR-FIN-057` | Buka neraca 2026-09 sebelum dan sesudah `F34` | Sebelum: peringatan menyebut 1002, 1-1003, 1-1004 (dan akun bersaldo lain yang belum lengkap); sesudah: ketiganya hilang. Total aset, liabilitas, ekuitas, dan status seimbang **sama** di kedua pembukaan. Tautan membuka Daftar COA tersaring "Belum lengkap" |
| `F39` | `FR-FIN-055` | Sesudah `F34`, periksa log; buka neraca periode lain | Log `ChartOfAccount.Classification` memuat kode, nilai sebelum dan sesudah, pelaku; klasifikasi berlaku pada semua periode termasuk kolom pembanding |
| `F40` | `FR-FIN-058` | Akun tanpa `ChartOfAccount : Create` memanggil `GET next-code`; tanpa `ChartOfAccount : Update` memanggil `PUT` berkelompok `classification` | `403` keduanya |
| `F41` | `FR-FIN-056` | Buat jurnal manual ke akun uji yang klasifikasinya belum lengkap | Jurnal diterima seperti biasa (`ACC-DEC-168`) |

Regresi yang wajib diulang sesudah amendment: `F8`, `F9`, `F14` (neraca dan laba rugi memakai hierarki
yang sama), dan Tambah/Perbarui akun lama tanpa klasifikasi (permintaan lama yang tidak mengirim
`classification` tidak mengubah apa pun).

### Register hasil developer verification

| Skenario | Tanggal | Hasil | Bukti |
|---|---|---|---|
| `F25` | 25 Nov 2026 | `PASS` (API dan layar) — pratinjau `1-1005`; simpan otomatis berkode; layar menampilkan usulan dan toast kode final | `fin-001-01-20261125` A1, A4, A5; L2, L5 |
| `F26` | 25 Nov 2026 | `PASS` — `1-5000`, `3-4000`, `1-3001.01` | A2 |
| `F27` | 25 Nov 2026 | `PASS` — `9901` dipertahankan, anak `9901.01` | A7 |
| `F28` | 25 Nov 2026 | `PASS` — dua `POST` serentak → `9901.02`, `9901.03`, nol `409` | A8 |
| `F29` | 25 Nov 2026 | `PASS` (API dan layar) — pesan `409` di bawah Kode Akun, Simpan mati | A3; L4 |
| `F30` | 25 Nov 2026 | `PASS` — kode hasil > 20 → `409`; batas 999/99 `SOURCE VERIFIED` | A9 |
| `F31` | 25 Nov 2026 | `PASS` (API dan layar) — jenis diwarisi dan terkunci di layar; berbeda `409`; jenis tak dikenal `400` | A4, A6, B1, B2; L2 |
| `F32` | 25 Nov 2026 | `PASS` | A11 |
| `F33` | 25 Nov 2026 | `PASS` (API dan layar) — Perbarui Akun tetap berisian kode | A12; L6 |
| `F40` | 25–26 Nov 2026 | `PASS` (API) — `next-code` `403`; `PUT` klasifikasi `403` | A13; `fin-001-02-20261125` K9 |
| `F34` | 26 Nov 2026 | `PASS` (API dan layar) — pewarisan dua tingkat, sumber 1-5000; rincian "(ikut 1-5000)" | `fin-001-02-20261125` K2; L3, L4 |
| `F35` | 26 Nov 2026 | `PASS` (API) — empat penolakan `400` | K4 |
| `F36` | 26 Nov 2026 | `PASS` (API dan layar) — `409` pada ubah klasifikasi dan pindah induk; pesan tampil di form | K5; L6 |
| `F37` | 26 Nov 2026 | `PASS` (API dan layar) | K6; L7, L7b |
| `F39` | 26 Nov 2026 | `PASS` (API) sesudah perbaikan — log memuat kode akun dan nilai lama → baru; putaran pertama `FAIL` (`LoggerService` tidak menyimpan muatan) | K11, K11b |
| `F41` | 26 Nov 2026 | `PASS` — draft jurnal diterima lalu dihapus | K10 |
| `F38` | 26 Nov 2026 | `PASS` (API dan layar) — sebelum: 1002, 1-1003, 1-1004, 1-3002; sesudah 1-1000 diisi: hanya 1-3002; angka, CSV, dan laba rugi identik; peringatan layar ikut berkurang, tidak tercetak, tautan ke Daftar COA tersaring | `fin-001-03-20261126` G1–G6, G9b; V1–V9 |


---

## 6. Amendment ACC-FIN-008-04 Rasio keuangan *(26 November 2026, **`approved`**, `GATE-DESAIN-1126`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test
(`ACC-DEC-081`). DB dev 26 November 2026: total aset Rp 3.230.000, liabilitas Rp 0, ekuitas
Rp 3.230.000; tahun buku 2025 tidak ada; empat akun aset bersaldo tanpa klasifikasi (1002, 1-1003,
1-1004, 1-3002). Skenario yang membutuhkan data lain (liabilitas lancar, tahun buku 2025) memakai data
uji yang dibuat lewat aplikasi **hanya atas izin Rizki**; tanpa izin, jalurnya dibuktikan dari source dan
simulasi respons di layar, dan dicatat apa adanya.

| Skenario | Requirement | Langkah | Hasil yang diharapkan |
|---|---|---|---|
| `F42` | `FR-FIN-059` | `GET financial-ratios` 2026-09 | `200`; tepat delapan baris urutan kode 1..8; Debt to Asset `0.00` persen dan Debt to Equity `0.00` kali berstatus Dihitung; Net Profit Margin berstatus Dihitung bila pendapatan YTD ≠ 0 |
| `F43` | `VAL-RAT-09` | Klasifikasi seluruh akun aset bersaldo diisi sementara (izin), lalu `GET` 2026-09 | Current, Quick, Cash berstatus N/A "Penyebut bernilai nol." (liabilitas lancar Rp 0) |
| `F44` | `FR-FIN-061`, `VAL-RAT-06`, `07` | `GET` 2026-09 apa adanya; lalu dengan satu akun aset lancar tanpa sub-klasifikasi | Pertama: Current/Quick/Cash Tidak dapat dihitung, alasan menyebut 1002, 1-1003, 1-1004, 1-3002; Debt to Asset tetap Dihitung. Kedua: Current Dihitung atau N/A, Quick/Cash Tidak dapat dihitung |
| `F45` | `FR-FIN-063` | Bandingkan pembilang/penyebut Debt to Asset dan Debt to Equity dengan layar Neraca 2026-09; Net Profit Margin dengan kolom YTD Laba Rugi | Sama persis sampai rupiah |
| `F46` | `FR-FIN-059` | Data uji berizin: jurnal liabilitas lancar Rp 400.000 dan klasifikasi lengkap | Current = aset lancar ÷ 400.000, dua desimal, satuan kali; Quick dan Cash sesuai komponen `ACC-DEC-167` |
| `F47` | `FR-FIN-060`, `VAL-RAT-04`, `05` | `GET` 2026-09 (tahun 2025 tidak ada) | ROA/ROE kini Tidak dapat dihitung dengan alasan saldo awal; seluruh kolom pembanding Tidak dapat dihitung "Tahun buku 2025 belum ada di sistem." |
| `F48` | `FR-FIN-062`, `VAL-RAT-08` | Simulasi respons neraca tidak seimbang di layar; dari source untuk backend | Tujuh rasio Tidak sah dengan alasan selisih; Net Profit Margin tetap tampil |
| `F49` | `FR-FIN-064` | Buka menu Akuntansi → Rasio Keuangan; pilih 2026-09 | Butir tepat sesudah Neraca; delapan baris dengan rumus, pembilang ÷ penyebut, lencana status dan alasan; peringatan klasifikasi bertaut ke Bagan Akun tersaring |
| `F50` | `FR-FIN-065` | Unduh CSV; Cetak | CSV ber-BOM, `;`, koma desimal, hasil `0,00%`/`0,00x`, status bertulis; tampilan cetak tanpa filter, tombol, dan peringatan klasifikasi |
| `F51` | `FR-FIN-065` | Periksa log sesudah `F42` dan `F50` | `FinancialStatement.Ratio` dan `GeneralLedger.Export` tercatat; teks pesan memuat jumlah status, tanpa nominal |
| `F52` | `FR-FIN-066` | Akun tanpa `GeneralLedger : Read` memanggil kedua endpoint | `403` |

**Regresi.** Skenario laba rugi dan neraca bagian 4 serta `F38` tetap lulus tanpa perubahan angka maupun susunan,
karena `GetBalanceSheetAsync` dan `GetIncomeStatementAsync` tidak disentuh.

### Register hasil developer verification — bagian 6

| Skenario | Tanggal | Hasil | Bukti (`fin-008-04-20261126`) |
|---|---|---|---|
| `F42` | 26 Nov 2026 | `PASS` (API) — delapan baris; DAR `0.00` persen, DER `0.00` kali, NPM `100.00` persen berstatus Dihitung | H1 |
| `F43` | 26 Nov 2026 | `PASS` (API) — sesudah klasifikasi sementara 1-1000 dan 1-3000: Current/Quick/Cash N/A "Penyebut bernilai nol." | H5 |
| `F44` | 26 Nov 2026 | `PASS` (API) — 4 akun penyebab disebut; bagian 2: hanya sub-klasifikasi kosong → Current N/A, Quick/Cash tidak dapat dihitung menyebut 1-3002 | H3, H7 |
| `F45` | 26 Nov 2026 | `PASS` (API) — DAR/DER = total Neraca (0; 3.230.000; 3.230.000); NPM = Laba Rugi YTD (2.000.000 ÷ 2.000.000) | H2 |
| `F46` | 26 Nov 2026 | `SOURCE VERIFIED` — jurnal liabilitas lancar tidak diizinkan; agregasi pembilang terbukti runtime (3.230.000 / 2.330.000 / 2.330.000) | H6 |
| `F47` | 26 Nov 2026 | `PASS` (API) — pembanding dan ROA/ROE kini tidak dapat dihitung, alasan kontrak | H4 |
| `F48` | 26 Nov 2026 | Backend `SOURCE VERIFIED`; layar `PASS` (simulasi `route.fulfill`) — tujuh Tidak sah, NPM tetap, catatan ekuitas negatif | `fin-008-04-20261126` V6 |
| `F49` | 26 Nov 2026 | `PASS` (layar) — menu sesudah Neraca, delapan baris, lencana + alasan, peringatan klasifikasi bertaut | V1–V4, V7 |
| `F50` | 26 Nov 2026 | `PASS` (API, CSV) — BOM, `;`, `0,00%`/`0,00x`/`100,00%`, status bertulis, empat Catatan; layar: unduh dan cetak `PASS` | H9; V5 |
| `F51` | 26 Nov 2026 | `PASS` — log `FinancialStatement.Ratio` jumlah status di teks pesan, WRN 404, `GeneralLedger.Export`; tanpa nominal | H12 |
| `F52` | 26 Nov 2026 | `PASS` — `403` pada kedua endpoint | H10 |


---

## 7. Amendment ACC-FIN-013 Anggaran *(26 November 2026, **`approved`**, `GATE-DESAIN-1201`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test
(`ACC-DEC-081`), sesudah migration `AddAccountingBudget` diterapkan Rizki (diizinkan 1 Desember 2026). Tahun uji: tahun buku yang sudah
punya dua belas periode di DB dev (2026; Januari–Oktober 2026 berstatus sesuai DB dev saat uji). Uji
persetujuan meninggalkan versi Disetujui/Digantikan yang tidak dapat dihapus — **izin Rizki diminta saat
uji**. Empat mata memakai akun penyetuju uji yang ada.

| Skenario | Requirement | Langkah | Hasil yang diharapkan |
|---|---|---|---|
| `F53` | `FR-FIN-067` | Buat anggaran 2026; buat lagi | Pertama `201` v1 Draft; kedua `409` |
| `F54` | `VAL-BGT-02` | Buat anggaran untuk tahun tanpa periode (mis. 2028) | `422` |
| `F55` | `FR-FIN-068` | Simpan baris: 4-1001 tanpa unit; 5-xxxx dengan unit | `200`; total per bulan Pendapatan/Beban benar |
| `F56` | `VAL-BGT-05`..`08` | Baris akun Aset; akun induk; Beban tanpa unit; nilai negatif; baris kembar | Masing-masing `400` menyebut nomor baris |
| `F57` | `FR-FIN-069` | Layar: isi tahunan Rp 1.000.000, Sebar rata | Jan–Nov Rp 83.333, Des Rp 83.337 |
| `F58` | `FR-FIN-070` | Unduh templat CSV (versi kosong), isi, unggah | Baris tersimpan sama dengan berkas; unduh ulang menghasilkan isi yang sama |
| `F59` | `VAL-BGT-16` | Unggah CSV dengan satu kode akun salah | `400` daftar galat; baris lama tidak berubah |
| `F60` | `FR-FIN-071` | Ajukan; pengaju mencoba menyetujui | Diajukan; `403` |
| `F61` | `FR-FIN-071` | Tarik oleh pengaju; ajukan ulang | Draft; Diajukan |
| `F62` | `FR-FIN-071` | Penyetuju menolak tanpa alasan, lalu dengan alasan; penyusun memperbaiki dan mengajukan ulang | `400`; Ditolak + alasan tampil; Diajukan |
| `F63` | `FR-FIN-071` | Penyetuju menyetujui | Disetujui; riwayat empat aksi |
| `F64` | `FR-FIN-072` | Revisi v1 → v2 berisi salinan baris; buat revisi kedua saat v2 masih Draft | `201`; `409` |
| `F65` | `VAL-BGT-10` | v2 mengubah nilai bulan berperiode bukan Terbuka; lalu hanya bulan Terbuka | `422` menyebut baris; `200` |
| `F66` | `FR-FIN-072` | Setujui v2 | v2 Disetujui, v1 Digantikan; daftar menampilkan keduanya |
| `F67` | `VAL-BGT-15`, `FR-FIN-073` | Hapus v Disetujui; hapus Draft | `409`; terhapus |
| `F68` | `FR-FIN-074` | Akun tanpa `Budget : Approve` menyetujui; tanpa `Budget : Read` membuka daftar | `403`; layar menolak |

**Regresi.** Laporan keuangan, jurnal, dan bagan akun tidak berubah (anggaran tidak menulis ke tabel lain).

---

## 8. Amendment ACC-FIN-008-05 Target pendapatan *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1202`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`).
DB dev 2 Desember 2026: 2026 v2 Disetujui (4001 tanpa unit: Januari Rp 101.000.000, Februari–Desember
Rp 100.000.000; 5-1001 berunit) dan v1 Digantikan (Januari Rp 100.000.000); 2019 v1 dan 2031 v1 Disetujui;
2020 berperiode tanpa anggaran. Skenario dijalankan pada data itu tanpa membuat data baru, kecuali yang
ditandai butuh izin.

| Skenario | Requirement | Langkah | Hasil yang diharapkan |
|---|---|---|---|
| `F69` | `FR-FIN-076`, `080` | `GET revenue-targets` 2026-11 | `200`; kepala versi 2; 4001 target bulan 100.000.000, kumulatif 1.101.000.000, setahun 1.201.000.000; selisih = realisasi − target; capaian = realisasi ÷ target × 100 dua desimal; sisa = 1.201.000.000 − realisasi kumulatif |
| `F70` | `FR-FIN-077` | Bandingkan realisasi bulan dan kumulatif setiap akun serta Total dengan `income-statement` 2026-11 bagian Pendapatan | Sama persis sampai rupiah |
| `F71` | `FR-FIN-078`, `VAL-TGT-07` | Akun Pendapatan dengan realisasi tanpa baris anggaran (bila ada di DB dev) | Target `0`, capaian `null`; bila DB dev tidak punya akun seperti itu: simulasi layar + `SOURCE VERIFIED` backend |
| `F72` | `FR-FIN-079`, `VAL-TGT-05` | `GET` 2020-06 | `200`; `TargetAvailable = false`; alasan "Belum ada anggaran disetujui untuk 2020."; seluruh target/selisih/capaian/sisa `null`; realisasi tetap |
| `F73` | `FR-FIN-079`, `VAL-TGT-06` | `GET` 2026-01 | Target Januari 4001 = 101.000.000 (v2), bukan 100.000.000 (v1 Digantikan); kepala versi 2 |
| `F74` | `VAL-TGT-02`, `03` | `PeriodCode` `2026/11`; lalu `2099-01` | `400`; `404` |
| `F75` | `FR-FIN-081`, `VAL-TGT-04` | Akun tanpa `GeneralLedger : Read` (LOKET); akun penyetuju (punya `Budget : Read`, tanpa `GeneralLedger : Read`); akun ber-`GeneralLedger : Read` tanpa `Budget : Read` (butuh izin pengaturan hak sementara) | `403` ketiganya; tanpa izin, lapis 2 `SOURCE VERIFIED` |
| `F76` | `FR-FIN-078`, `VAL-TGT-08`, `09` | Periksa baris `F69` | Hanya akun Pendapatan; 5-1001 dan akun Beban lain tidak ada; akun Pendapatan tanpa target dan tanpa realisasi tidak tampil; induk menjumlah anak |
| `F77` | `FR-FIN-082` | Buka menu Akuntansi → Target Pendapatan; pilih 2026-11 lalu 2020-06; klik realisasi 4001 | Butir tepat sesudah Anggaran; baris versi target; tabel sebelas kolom angka, capaian "92,00 %" atau "—"; 2020: catatan + Buka Anggaran; klik membuka Buku Besar 4001 rentang yang sesuai |
| `F78` | `FR-FIN-083` | Unduh CSV; Cetak | CSV ber-BOM, `;`, koma desimal, kepala menyebut versi target, capaian kosong untuk "—", baris Total Pendapatan; cetakan tanpa filter dan tombol |
| `F79` | `FR-FIN-083` | Periksa log sesudah `F69`, `F72`, `F75`, `F78` | `FinancialStatement.RevenueTarget` (Info dan Warning) dan `GeneralLedger.Export` tercatat; teks memuat badan hukum, periode, versi; tanpa nominal |

**Regresi.** Laba Rugi, Neraca, Rasio, dan seluruh layar Anggaran tetap lulus tanpa perubahan angka maupun
susunan, karena `GetIncomeStatementAsync`, `SusunBagian`, dan `Budget/**` tidak disentuh.


## 9. Amendment ACC-FIN-008-06 Cakupan A Rekap Akun Pajak *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1202B`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`).
DB dev 2 Desember 2026: 48 akun, **nol** akun pajak, nol akun bertanda (kolom belum ada). Skenario bertanda
"izin" membutuhkan izin Rizki saat uji untuk membuat akun uji bertanda dan satu jurnal `Posted` yang
menyentuhnya (`02-backend-architecture.md` bagian 30.16). Akun uji contoh: `2-2001 UJI Utang PPh 21`
(Liabilitas) di bawah grup uji `2-2000`, dan satu akun Aset uji bertanda PPh 23.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F80` | `FR-FIN-084` | `PUT` akun uji Liabilitas menerima transaksi dengan `tax: { taxType: 1 }`; `GET /{id}` | `200`; `taxType = 1`; log `ChartOfAccount.TaxType` "Akun {kode}: jenis pajak kosong -> PPh 21." | Izin |
| `F81` | `FR-FIN-084` | `POST` akun Aset uji baru dengan `tax: { taxType: 3 }` | `201`; `taxType = 3`; log `ChartOfAccount.TaxType` | Izin |
| `F82` | `FR-FIN-085`, `VAL-TAX-02` | `PUT` 4-1002 dan 5-2001 dengan `tax: { taxType: 1 }` | `400` "Jenis pajak hanya untuk akun Aset dan Liabilitas."; tidak ada yang tersimpan | Tanpa izin |
| `F83` | `FR-FIN-085`, `VAL-TAX-03` | `PUT` grup 2-1000 dengan `tax`; lalu (izin) `PUT` akun uji bertanda dengan `isPostable: false` tanpa mengosongkan `tax` | `400` "Jenis pajak hanya untuk akun yang menerima transaksi." keduanya | Sebagian izin |
| `F84` | `VAL-TAX-01` | `PUT` akun mana pun dengan `taxType: 10` | `400` "Jenis pajak tidak dikenal." | Tanpa izin |
| `F85` | `FR-FIN-085`, `VAL-TAX-04` | `POST` akun baru dengan induk = akun uji bertanda (belum bertransaksi); `PUT` akun uji lain pindah induk ke bawahnya | `409` "Akun {kode} bertanda jenis pajak PPh 21, sehingga tidak dapat diberi akun turunan. …" keduanya; induk tetap menerima transaksi dan tetap bertanda | Izin |
| `F86` | `FR-FIN-084` | `PUT` akun bertanda **tanpa** kelompok `tax`; lalu `PUT` dengan `tax: { taxType: null }` | Pertama: tanda tetap, tidak ada log `TaxType`; kedua: tanda kosong, log "PPh 21 -> kosong" | Izin |
| `F87` | `FR-FIN-086`, `087` | `GET tax-account-summary` bulan jurnal uji; bandingkan per akun dengan `movements/summary` (akun itu, rentang bulan) dan `trial-balance` | Kelompok urut jenis lalu Aset sebelum Liabilitas; `debit`/`credit` sama persis; saldo Aset sama persis; saldo Liabilitas sama dengan tanda terbalik dari Buku Besar; subtotal = jumlah baris | Izin; tanpa izin `SOURCE VERIFIED` |
| `F88` | `FR-FIN-087`, `VAL-TAX-09`, `10` | Rekap bulan tanpa jurnal untuk akun bertanda; nonaktifkan satu akun bertanda yang nol | Akun bertanda aktif tampil dengan empat nilai `0`; akun nonaktif nol tidak tampil tetapi `taggedAccountCount` tetap menghitungnya; akun tanpa tanda tidak tampil | Izin; tanpa izin `SOURCE VERIFIED` |
| `F89` | `FR-FIN-087`, `VAL-TAX-08` | `GET tax-account-summary` 2026-11 **sebelum** akun uji ditandai | `200`; `groups = []`; `taggedAccountCount = 0` | Tanpa izin |
| `F90` | `VAL-TAX-06`, `07` | `periodCode` `2026/11`; lalu `2099-01` | `400`; `404` | Tanpa izin |
| `F91` | `FR-FIN-088` | Akun tanpa `GeneralLedger : Read` (LOKET) membuka rekap dan CSV; akun tanpa `ChartOfAccount : Update` mengirim `PUT` dengan `tax` | `403` ketiganya | Tanpa izin |
| `F92` | `FR-FIN-089`, `084` | Menu Akuntansi → Rekap Akun Pajak; form Tambah/Perbarui Akun untuk akun Pendapatan, grup Aset, dan akun Liabilitas penerima transaksi; Rincian Akun; klik kode akun di rekap | Butir tepat sesudah Target Pendapatan; isian Jenis Pajak tersembunyi untuk Pendapatan, nonaktif untuk grup, aktif untuk Liabilitas penerima transaksi; rincian menulis jenisnya; keadaan kosong `F89` memuat tombol Buka Bagan Akun; klik membuka Buku Besar akun itu rentang bulan; tidak ada kata "SPT" sebagai judul | Sebagian izin |
| `F93` | `FR-FIN-090` | Unduh CSV; Cetak; periksa log sesudah `F80`, `F87`, `F89`, `F90` | CSV ber-BOM, `;`, koma desimal, kepala "Bukan SPT", baris subtotal per kelompok; cetakan tanpa filter dan tombol; `FinancialStatement.TaxAccountSummary` (Info dan Warning) dan `GeneralLedger.Export` tercatat dengan badan hukum dan periode, tanpa nominal | Sebagian izin |

**Regresi.** Neraca Saldo, Buku Besar, Laba Rugi, Neraca, Rasio, Target Pendapatan tidak berubah angka maupun
susunan. Bagan Akun: `F25`..`F41` (bagian 5) tetap lulus — kode otomatis, jenis warisan, dan klasifikasi tidak
berubah; permintaan tanpa kelompok `tax` berperilaku persis seperti sebelumnya.

## 10. Amendment ACC-FIN-002 Kunci grup COA per periode *(2 Desember 2026, **`approved`**, `GATE-DESAIN-1203`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`).
Setiap Kunci/Buka menambah baris riwayat permanen, sehingga skenario bertanda "izin" membutuhkan izin Rizki saat uji
(`02-backend-architecture.md` bagian 31.15). Usulan data: periode **2031-01** (`Open`, belum dipakai) untuk grup
asli (1-1000 Kas dan Setara Kas, 4-0000 > 4-1000), dan grup uji nonaktif **1-5000 UJI COA Grup** untuk pindah induk;
Draft uji dibuat lalu dihapus. DB dev tidak punya periode `Closed`.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F94` | `FR-FIN-091`, `099` | `GET /periods/{2031-01}/account-group-locks` sebelum mengunci | `200`; `groups` = seluruh akun grup badan hukum urut kode, termasuk 1-5000 nonaktif; semua `isLocked = false`, `lockedByAncestor = null`; `lockedGroupCount = 0`; `canChangeLocks = true` | Tanpa izin |
| `F95` | `FR-FIN-091` | `POST` kunci 1-1000 untuk 2031-01 dengan catatan; `GET` overview dan riwayat | `200`, pesan "Grup 1-1000 Kas dan Setara Kas dikunci untuk periode Januari 2031. Catatan: …"; 1-1000 `isLocked`; riwayat satu baris "Dikunci" berpelaku dan catatan; log `AccountingPeriod.LockAccountGroup` berisi kode, periode, catatan | Izin |
| `F96` | `FR-FIN-091`, `VAL-LCK-05`, `07`, `08`, `03` | Kunci 1-1003 (akun penerima transaksi); kunci 1-1000 lagi; catatan 501 karakter; `accountId` kosong | `400` "Hanya akun grup …"; `409` "sudah terkunci"; `400`; `400`. Tidak ada baris riwayat bertambah | Sebagian izin (kunci ganda butuh `F95`) |
| `F97` | `VAL-LCK-02`, `06` | Periode acak; periode `Closed` | `404`; `409` "sudah ditutup permanen" | `404` tanpa izin; `Closed` `SOURCE VERIFIED` |
| `F98` | `FR-FIN-093`, `VAL-LCK-11` | Saat 1-1000 terkunci 2031-01: buat Draft JU bertanggal 15 Januari 2031 (1-1003 debit, 1-1004 kredit) → Simpan; Ajukan; ubah tanggal ke 1 Februari 2031 → Ajukan; hapus draft | Simpan `200`; Ajukan pertama `422` "Baris ke-1: akun 1-1003 berada di grup 1-1000 … Januari 2031 …", status tetap Draft; Ajukan kedua lolos (atau ditarik/hapus sesuai izin) | Izin |
| `F99` | `FR-FIN-093` | Jurnal Disetujui sebelum dikunci → kunci → Sahkan → buka → Sahkan | Sahkan pertama `422`, status tetap Disetujui; sesudah buka, Sahkan `200` | Izin (menghasilkan jurnal `Posted` permanen) atau `SOURCE VERIFIED` |
| `F100` | `FR-FIN-093` | Kunci grup akun jurnal `Posted` yang ada pada periodenya; `POST /journals/{id}/reverse` bertanggal di periode itu | `422` syarat 10; tidak ada jurnal pembalik yang dibuat | Izin; tanpa izin `SOURCE VERIFIED` |
| `F101` | `FR-FIN-093` | Jurnal `JT` menyentuh grup terkunci | Lolos Ajukan dan Sahkan | `SOURCE VERIFIED` (DB dev tidak punya tahun yang siap ditutup) |
| `F102` | `FR-FIN-094` | Kejadian `LangsungSahkan` bertanggal di periode terkunci yang menyentuh grup terkunci; buka; Coba Ulang | Kejadian `Gagal`, alasan syarat 10, `AccountingDate` jurnal tidak bergeser; sesudah buka, `retry` → `Terjurnal` pada tanggal aslinya | Izin bila ada jalur kirim kejadian uji; selain itu `SOURCE VERIFIED` |
| `F103` | `FR-FIN-095`, `VAL-LCK-10`, `15` | Kunci 4-0000 dan 4-1000 untuk 2031-01; `GET` overview; buka 4-0000; `GET`; buka 4-1000; buka 4-1000 sekali lagi | Sebelum: 4-0000 `isLocked`, `lockedByAncestor = null`; 4-1000 `isLocked`, `lockedByAncestor` = 4-0000. Sesudah 4-0000 dibuka: 4-1000 tetap `isLocked`, `lockedByAncestor = null`. Buka 4-1000 pertama `200`, kedua `409` "tidak sedang terkunci" | Izin |
| `F104` | `FR-FIN-095`, `092` | Kunci 1-0000 (bila ada) dan 1-1000; buka 1-1000 | Pesan buka memuat "Akun turunannya masih terkunci oleh grup 1-0000 …"; jurnal ke 1-1003 tetap `422` dengan grup 1-0000 di pesannya | Izin; bila DB dev tidak punya grup di atas 1-1000, pakai 4-0000/4-1000 dari `F103` |
| `F105` | `FR-FIN-096`, `VAL-LCK-12`, `14` | Kunci 1-5000 untuk 2031-01; `PUT` 1-5002 dengan induk lain; tambah akun uji baru di bawah 1-5000 (bila diizinkan) | Pindah keluar `409` "Akun 1-5002 masih terkunci oleh grup 1-5000 …"; induk tidak berubah; akun baru ikut terkunci (Draft ke akun itu ditolak saat Ajukan) | Izin |
| `F106` | `FR-FIN-097`, `VAL-LCK-13` | Buat Draft dan (bila diizinkan) jurnal Diajukan yang menyentuh 1-1000 di 2031-01; `GET …/1-1000/pending-journals`; lalu kunci | Jumlah per status dan `sampleJournalNumbers` sesuai; kunci tetap `200` | Izin |
| `F107` | `FR-FIN-092`, `VAL-LCK-09` | Buka 1-1000 tanpa alasan; dengan alasan spasi; dengan alasan | `400`, `400`; lalu `200`, pesan memuat alasan; riwayat "Dibuka" beralasan; log `AccountingPeriod.UnlockAccountGroup` | Izin |
| `F108` | `FR-FIN-098` | Akun LOKET (tanpa hak periode) memanggil kelima endpoint; akun dengan `Close` tanpa `Reopen` memanggil Buka | `403` semuanya; Buka `403` | Tanpa izin (penolakan tidak menulis) |
| `F109` | `FR-FIN-099` | Layar: Periode Akuntansi → Tindakan → Kunci Grup Akun; Kunci dengan dialog peringatan; Buka dengan alasan; periode `Closed` (lewat `route.fulfill`); pengguna tanpa `Close`/`Reopen` | Butir tersedia untuk semua status; pohon, status, leluhur, riwayat sesuai API; tombol Buka Kunci mati selama alasan kosong; periode `Closed` hanya-baca dengan catatan; tanpa hak tombol tidak tampil | Sebagian izin |
| `F110` | `FR-FIN-100` | Baca kode `PostAsync`, `SahkanDariKejadianAsync`, `LockAccountGroupAsync`, `UpdateAsync` Bagan Akun | Kunci bersama diambil di dalam transaksi sebelum syarat diperiksa; kunci eksklusif pada Kunci; kunci dan pindah induk memakai kunci yang sama | `SOURCE VERIFIED` (waktu bersamaan tidak dapat diatur andal) |

**Regresi.** Tanpa satu pun kunci, Ajukan/Sahkan/Balik jurnal, sah dari kejadian, jurnal berulang, dan tutup tahun
berperilaku persis seperti sebelumnya; `PUT` Bagan Akun tanpa ganti induk tidak berubah. Tutup periode, buka kembali
periode, dan daftar periksa penutupan tidak berubah. Skenario bagian 1–9 yang menyentuh jurnal tetap lulus.

## 11. Amendment ACC-FIN-003 Pusat biaya/pusat laba dan alokasi biaya *(3 Desember 2026, **`approved`**, `GATE-DESAIN-1203B`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`).
Sebagian besar skenario menulis data permanen — akun Bagan Akun, klasifikasi, peta, aturan, jurnal `JA`/`JB`, log —
sehingga skenario bertanda "izin" membutuhkan izin Rizki saat uji (`02-backend-architecture.md` bagian 32.23).
Usulan data: periode **2031-01** (`Open`; berisi 5 jurnal dalam proses, JU/2031/01/00008 Menunggu Persetujuan
permanen) untuk jalur utama; periode 2019 atau 2020 (`SoftClosed`) untuk penerimaan `JA` di Tutup Sementara; unit
CC-MMC-00001..5 sebagai Unit Penunjang dan Pusat Laba uji; dua akun Beban uji **baru** sebagai akun alokasi; akun
1002/1-1004 untuk jurnal manual (1-1003 Kas Kecil adalah control account). Kolam uji membutuhkan sekurang-kurangnya
satu jurnal beban **Posted** berunit Unit Penunjang uji di 2031-01 — dibuat lewat jurnal uji yang disahkan dengan izin.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F111` | `FR-FIN-101`, `VAL-ALC-03` | `GET /cost-allocation/cost-centers`; `PUT …/classification` CC-MMC-00001 → `2`, CC-MMC-00002..3 → `1`; ulangi nilai sama; nilai `3` | Daftar memuat seluruh unit badan hukum urut kode, hitungan per peran benar; ubah `200` dengan log "Klasifikasi …: Belum diklasifikasi → Unit Penunjang"; nilai sama `200` tanpa log; nilai `3` → `400` | Izin |
| `F112` | `FR-FIN-101`, `VAL-ALC-02`, `04` | Unit badan hukum lain; ubah CC-MMC-00001 (sumber aturan aktif dari `F114`) menjadi Pusat Laba; ubah CC-MMC-00002 (tujuan) menjadi Unit Penunjang; kosongkan klasifikasi unit tanpa ketergantungan | `409`; `409` menyebut aturan; `409` menyebut aturan/peta; kosongkan `200` dan unit kembali "Belum diklasifikasi" | Izin |
| `F113` | `FR-FIN-102`, `VAL-ALC-05`, `06` | Peta grup Pendapatan (mis. 4-1000) → CC-MMC-00002; `GET` peta; peta langsung 4-1002 → CC-MMC-00003; peta akun Beban; peta ke Unit Penunjang; hapus peta | Anak 4-1000 punya peta efektif CC-MMC-00002 dengan `inheritedFromAccountCode = "4-1000"`; 4-1002 efektif CC-MMC-00003; akun Beban `409`; Unit Penunjang `409`; hapus `200`; log lama → baru | Izin |
| `F114` | `FR-FIN-103`, `VAL-ALC-07`..`11` | `POST /rules` sumber CC-MMC-00001, satuan "kg cucian", tujuan CC-MMC-00002 = 1.200 dan CC-MMC-00003 = 800; aturan kedua untuk sumber yang sama; sumber Pusat Laba; tujuan Unit Penunjang; tujuan ganda; semua angka 0; satuan kosong | `201`, porsi 0,6/0,4; `409`; `409`; `409`; `400`; `400`; `400`. Log `CostAllocation.RuleCreate` tanpa rupiah | Izin |
| `F115` | `FR-FIN-103` | `PUT /rules/{id}` angka 1.200 → 1.500 dan tambah tujuan; `PATCH …/status` nonaktif lalu aktif; `GET /rules/{id}` | `200`; log memuat "1.200 → 1.500" dan "baru"; rincian menampilkan porsi baru; nonaktif tidak muncul di simulasi | Izin |
| `F116` | `FR-FIN-104`, `VAL-ALC-13`..`15` | `PUT /settings` dengan akun Pendapatan; akun yang sama dua kali; akun Beban yang sudah bersaldo (5-1001); dua akun Beban uji baru; `GET /settings` | `409`/`400`; `400`; `409` "sudah dipakai jurnal atau aturan lain"; `200`, `isConfigured = true`, `isLocked = false` | Izin (akun uji baru) |
| `F117` | `FR-FIN-105`, `VAL-ALC-32`, `33` | Buat dan sahkan satu jurnal beban uji berunit CC-MMC-00001 di 2031-01; buat Draft beban lain berunit sama; `GET /simulation` 2031-01 | Kolam = jumlah jurnal **Posted** saja (Draft tidak dihitung); porsi dan nominal sesuai; pembulatan sesuai bagian 32.9; aturan tanpa beban "Dilewati"; unit bertransaksi tanpa klasifikasi tampil di `unclassifiedUnits`; `periodState = 1`; `canGenerate = true` | Izin |
| `F118` | `FR-FIN-106`, `107`, `VAL-ALC-23` | `POST /runs` 2031-01; `GET /journals/{JA}`; `GET /runs/{id}`; setujui `JA` dengan akun pembuat; setujui dan sahkan dengan akun penyetuju | `201`; JA/2031/01/00001 Menunggu Persetujuan, tanggal 31 Januari 2031, 1 kredit akun Keluar + n debit akun Masuk, debit = kredit = kolam; jejak baris sama dengan simulasi; log `CostAllocation.Generate` tanpa rupiah; pembuat tidak dapat menyetujui; sesudah sah status alokasi Berlaku, `periodState = 3` | Izin (jurnal Sah permanen) |
| `F119` | `FR-FIN-106`, `VAL-ALC-17`..`22` | `POST /runs` 2031-01 lagi; badan hukum tanpa pengaturan akun; aturan dengan tujuan yang dikosongkan klasifikasinya lewat status nonaktif HR (bila diizinkan) atau `SOURCE VERIFIED`; periode tanpa beban penunjang; periode `Closed` | `409` "sudah punya jurnal alokasi"; `409` "akun alokasi belum diatur"; `422` aturan tidak sah; `422` "Tidak ada biaya …"; `409` periode (`SOURCE VERIFIED` — DB dev tanpa periode `Closed`) | Sebagian izin |
| `F120` | `FR-FIN-107`, `VAL-ALC-29` | Buat `JA` di periode uji lain, tolak; `PUT /journals/{JA}`; `POST /journals/{JA}/submit`; `GET /journals/{JA}` (`availableActions`); `DELETE /journals/{JA}`; `POST /runs` lagi | `PUT` `409`; submit `409`; `availableActions = ["delete"]`; hapus `200`; riwayat alokasi menampilkan Ditolak lalu Dihapus; alokasi baru `201` | Izin |
| `F121` | `FR-FIN-108` | Atas `JA` Berlaku (`F118`): sahkan jurnal beban tambahan berunit sumber; `GET /simulation` (usang); `POST /runs/{id}/reallocate` dengan alasan; `POST /runs`; setujui dan sahkan `JB`; `POST /runs` | Keadaan `Stale` dengan kolam tersimpan vs terkini; reallocate `200`, `JB` Menunggu Persetujuan bertanggal sama, status Pembalikan Diproses; `POST /runs` `409`; sesudah `JB` sah status Digantikan, `periodState = 1`; `POST /runs` `201` dengan kolam terkini; log `CostAllocation.Reallocate` memuat alasan | Izin (jurnal Sah permanen) |
| `F122` | `FR-FIN-108`, `VAL-ALC-24`, `25` | Reallocate atas alokasi Diajukan; alasan kosong; alokasi Digantikan | `409`; `400`; `409` | Sebagian izin |
| `F123` | `FR-FIN-110`, `VAL-ALC-27` | Draft JU manual (1002 debit, akun Masuk kredit) → Simpan → Ajukan; jurnal penyesuaian atas `JA` yang menyentuh akun alokasi; pembalikan penuh `JA` dari layar Jurnal | Simpan `200`; Ajukan `422` "hanya untuk Jurnal Alokasi (JA)"; penyesuaian `422`; pembalikan penuh `200` (status alokasi Pembalikan Diproses) | Izin |
| `F124` | `FR-FIN-111`, `VAL-ALC-28`, `30` | Buat jurnal manual berjenis `JA`; ubah Draft manual menjadi jenis `JA`; simpan template berulang berjenis `JA`; simpan aturan posting dengan baris akun alokasi | `422`; `422`; `422`; `409`. Tidak ada data tersimpan | Tanpa izin (penolakan tidak menulis) |
| `F125` | `FR-FIN-109` | `POST /master-data/journal-types/seed`; `GET /journal-types`; `GET /periods` untuk 2031-01 dan 2019-xx; `POST /runs` pada periode `SoftClosed` | `JA` bertambah satu baris `IsSystemType = true` (atau dilewati bila sudah ada); `acceptedJournalTypeCodes` memuat `JA` untuk `Open` dan `SoftClosed`; `JA` lahir di periode `SoftClosed` | Izin (seed + jurnal) |
| `F126` | `FR-FIN-112`, `VAL-ALC-34` | `GET /periods/{2031-01}/closing-checklist` sebelum alokasi (aturan aktif ada), sesudah `JA` Sah, dan sesudah kolam berubah | `ALLOCATION_NOT_RUN` count = jumlah aturan aktif; lalu nol; lalu `ALLOCATION_STALE` menyebut unit, tersimpan, terkini; `canSubmitClosing` tidak dipengaruhi kedua butir | Bagian dari `F118`/`F121` |
| `F127` | `FR-FIN-113`, `VAL-ALC-16` | `GET /general-ledger/unit-income-statement` 2031-01 sesudah `F118`; bandingkan dengan `GET /income-statement` 2031-01; periode `2031-13` | Kelompok Pusat Laba/Unit Penunjang/Belum Diklasifikasi/Belum Teratribusi sesuai klasifikasi terkini; pendapatan akun terpeta masuk pusat laba peta walau barisnya berunit lain; total Laba Sesudah = laba bersih Laba Rugi; total Alokasi = 0; unit nol disembunyikan; `notices` sesuai; `404` | Bergantung `F118` |
| `F128` | `FR-FIN-114`, `VAL-ALC-31` | `GET …/detail` untuk satu pusat laba, satu unit penunjang, `UNATTRIBUTED`, `rowKey=abc`, unit badan hukum lain | Rincian per akun dalam hierarki; akun alokasi Sebelum = 0; laba Sebelum/Sesudah sama dengan ringkasan; `400`; `404` | Bergantung `F118` |
| `F129` | `FR-FIN-115` | `GET …/export`; periksa log baca dan unduh | CSV kolom dan subtotal sesuai bagian 32.14; log `FinancialStatement.UnitIncomeStatement` dan `GeneralLedger.Export` tanpa rupiah | Tanpa izin tambahan |
| `F130` | `FR-FIN-116` | Akun LOKET memanggil endpoint `CostAllocation` dan laporan; akun dengan `Read` saja memanggil endpoint `Update` dan `Generate`; akun dengan `Update` saja memanggil `POST /runs` | `403` semuanya sesuai baris tabel hak | Tanpa izin |
| `F131` | `FR-FIN-118` | `GET /general-ledger/movements` akun Masuk 2031-01 | Baris `JA`: `sourceKind = 6`, label "Alokasi Biaya · Januari 2031"; baris `JB` pembalik: `Correction` | Bergantung `F118`/`F121` |
| `F132` | `FR-FIN-117` | Layar `FE-A1`: menu, pilih periode, simulasi, peringatan, Buat Jurnal Alokasi (konfirmasi), riwayat, Alokasi Ulang (alasan wajib), klasifikasi per baris dengan penolakan `409` tampil di baris, peta, saklar aturan, akun alokasi terkunci; pengguna tanpa `Update`/`Generate` | Isi dan bunyi sesuai bagian 22.4; tombol tanpa hak tidak tampil atau hanya-baca | Sebagian izin |
| `F133` | `FR-FIN-117` | Layar `FE-A2`..`FE-A5`: tambah aturan (pratinjau porsi), rincian aturan (Kembali/Perbarui/Hapus), perbarui, rincian alokasi dengan tautan jurnal | Sesuai bagian 22.5–22.6 | Izin |
| `F134` | `FR-FIN-113`..`115`, `117` | Layar `FE-U1`/`FE-U2`: menu sesudah Laba Rugi, periode, catatan bertaut (dengan dan tanpa `CostAllocation : Read`), klik unit, cetak, unduh; pengguna tanpa `GeneralLedger : Read` | Sesuai bagian 22.7; `AccessDeniedGate` tanpa hak | Tanpa izin tambahan |
| `F135` | `FR-FIN-110`, `119` | Baca kode: `GenerateAsync` (kunci advisory sebelum memeriksa alokasi hidup), syarat 11 untuk `JT` dan pembaliknya, `AccYearEndClosingService` baris 320–337 | Dua Buat Jurnal Alokasi bersamaan tidak menghasilkan dua alokasi hidup; `JT` yang menutup akun alokasi lolos syarat 11 | `SOURCE VERIFIED` (waktu bersamaan dan `JT` tidak dapat diatur andal di DB dev) |

**Regresi.** Tanpa pengaturan akun alokasi dan tanpa aturan: Ajukan/Sahkan/Balik jurnal, sah dari kejadian, jurnal
berulang, tutup tahun, aturan posting, dan daftar periksa penutupan berperilaku persis seperti sebelumnya (dua butir
peringatan baru bernilai nol). Laba Rugi, Neraca, Buku Besar, dan saringan unit biaya Laba Rugi (`ACC-DEC-147`) tidak
berubah angkanya. Seeder jenis jurnal tetap tidak mengubah `JU`, `JP`, `JB`, `SA`, `JT`. Skenario bagian 1–10 yang
menyentuh jurnal tetap lulus.


## 12. Amendment ACC-FIN-008-07 Cakupan B Transaksi dan Rekonsiliasi Pajak *(7 Desember 2026, **`approved`**, `GATE-DESAIN-1207`)*

Dasar: `ACC-DEC-218`..`221`, `257`..`273`; `ACC-API-0.25`, `ACC-VALIDATION-0.20` bagian 14, `ACC-PERMISSION-0.16`,
`ACC-XMOD-0.8` bagian 14. **Dua lapis uji** (`ACC-DEC-266`): `F136`..`F143` dan `F153`..`F155` dapat dijalankan saat
kartu 008-07 dibangun, ketika belum ada sumber terdaftar; `F144`..`F152` **bergantung sumber** — dijalankan ulang pada task
antarmuka sumber pertama (Finance) dengan data Finance sungguhan, tanpa sumber tiruan (`ACC-DEC-160`).

| ID | Requirement / validasi | Langkah | Hasil diharapkan | Data uji |
|---|---|---|---|---|
| `F136` | `FR-FIN-121`, `125`, `VAL-TXR-08` | `GET /general-ledger/tax-reconciliation` satu bulan, belum ada implementasi terdaftar | `200`; tiga sumber "Belum menyediakan antarmuka"; sebelas baris; jenis bersumber diharapkan → `SourceIncomplete`; PPh 25/29, Pajak Lainnya, PPh 22 → `NotReconciled` dengan nilai `null`; `notices` menyebut ketiga modul | Akun bertanda yang sudah ada (Cakupan A) |
| `F137` | `FR-FIN-125`, `ACC-DEC-273` butir 3 | Jurnal `Posted` bulan itu: kredit dan debit pada akun utang bertanda, debit dan kredit pada akun aset bertanda | Nilai buku besar sisi kredit = jumlah kredit akun Liabilitas bertanda saja; sisi debit = jumlah debit akun Aset bertanda saja; debit utang (mis. setoran) tidak ikut; angka sama dengan kolom Kredit/Debit Rekap Akun Pajak bulan yang sama | **Izin**: dua JU Sah pada akun bertanda |
| `F138` | `FR-FIN-126` | `GET …/journal-lines?taxType=` jenis dari `F137` | Seluruh baris sisi pembanding tampil (tanpa sumber, semuanya tidak dirujuk); jumlahnya = nilai buku besar baris pembanding; sisi seberang tidak tampil; `taxType` kosong → `400` "Jenis pajak wajib dipilih." | Sama dengan `F137` |
| `F139` | `VAL-TXR-02` | Kelima endpoint dengan `2027-13` dan `2099-01` | `400` "Kode periode harus berbentuk YYYY-MM."; `404` "Periode akuntansi 2099-01 tidak ditemukan." | Tanpa izin |
| `F140` | `VAL-TXR-03`..`06` | `taxType=10`, `sourceModule=Farmasi`, `pageNumber=0`, `pageSize=500` | `400` dengan bunyi masing-masing persis | Tanpa izin |
| `F141` | `FR-FIN-127`, `VAL-TXR-11` | LOKET; akun dengan `GeneralLedger : Read` saja; akun dengan `ReadTaxTransaction` | Dua yang pertama `403` di kelima endpoint; yang ketiga `200`. Rekap Akun Pajak tetap terbuka bagi `GeneralLedger : Read` | **Izin** hak sementara, dicadangkan dan dipulihkan |
| `F142` | `FR-FIN-127` | Akses Role → General Ledger | Aksi "Read Tax Transaction" tampil terpisah dari "Read General Ledger"; belum dicentang peran mana pun | Tanpa izin |
| `F143` | `FR-FIN-129`, `VAL-TXR-07` | Dua unduhan; baca log | `rekonsiliasi-pajak-{periode}.csv` dan `transaksi-pajak-{periode}.csv`, BOM, kolom bagian 33.10; log `FinancialStatement.TaxReconciliation` dan `GeneralLedger.Export` berisi badan hukum, bulan, jumlah baris, sumber tak tersedia — **tanpa** rupiah dan nama | Tanpa izin |
| `F144` | `FR-FIN-120`, `122` | Finance terdaftar; bulan berisi potongan PPh 23 penjamin | Baris tampil dengan dua belas butir; butir kosong tampil beserta alasannya; baris tanpa alasan → tidak dihitung "Isian … kosong tanpa alasan" | **Bergantung sumber** |
| `F145` | `FR-FIN-123` | Baris dengan kejadian `Posted` bulan sama, jurnal di bulan lain, jurnal Draft, kejadian Tertahan, kunci tak dikenal, kunci kosong | Enam keadaan tautan sesuai bagian 33.6 langkah 7; hanya `Linked` keluar dari daftar (a). *10 Desember 2026 (`ACC-DEC-307`):* dua baris potongan sejenis pada satu pembayaran dengan kunci kejadian yang sama → keduanya `Linked` ke jurnal yang sama, tanpa galat | **Bergantung sumber** |
| `F146` | `FR-FIN-125`, `ACC-DEC-262`, `273` | Potongan dikoreksi di bulan berikutnya | Bulan koreksi memuat pembalik bertanda minus (`counted = false`, alasan baris pembalik) dan pengganti (`counted = true`), keduanya bermasa pajak asal; bulan asal dan bulan koreksi sama-sama `Matched` bila jurnalnya benar | **Bergantung sumber** |
| `F147` | `FR-FIN-124` | Finance dengan antarmuka setoran; baris Finance berstatus sendiri; baris tanpa status | Status Finance tampil apa adanya; baris tanpa status diturunkan untuk masa pajaknya sendiri dengan jendela masa sampai dua bulan sesudahnya (Disetor/sebagian/belum), sama dengan status Finance untuk jenis × masa itu; PPN Masukan dan PPN Keluaran "Lihat setoran PPN masa ini"; arah atas RS selain PPN "Disetor pemotong"; baris yang dibukukan lebih dari dua bulan sesudah masanya "Mengikuti masa {kode}"; tanpa antarmuka setoran atau sumber gagal pada bulan jendela "Status setor tidak tersedia" *(diselaraskan 10 Desember 2026, `ACC-DEC-311`)* | **Bergantung sumber** |
| `F148` | `FR-FIN-122`, `VAL-TXR-10` | Sumber mengirim NPWP utuh atau nama orang belum tersamar (dibuat sementara di lingkungan uji modul sumber) | Layar dan CSV hanya memuat empat digit terakhir dan nama tersamar; catatan penyamaran diperbaiki; log tanpa isi | **Bergantung sumber** |
| `F149` | `FR-FIN-121`, `VAL-TXR-08` | Sumber menyatakan tidak tersedia; sumber melempar galat; sumber lambat > 30 detik | `200`; modul itu "tidak tersedia" / "gagal dibaca" / "tidak menjawab dalam 30 detik"; modul lain tetap tampil; log `FinancialStatement.TaxSource` tanpa isi baris | **Bergantung sumber** |
| `F150` | `VAL-TXR-09` | Baris dengan kombinasi jenis × arah tidak dikenal, nilai negatif, `RowId` ganda | Tampil, tidak dihitung, beralasan; catatan jumlah baris tidak dihitung | **Bergantung sumber** |
| `F151` | `ACC-DEC-270` butir 3 | PPh 4(2) dipotong RS dan dibayar sendiri pada bulan yang sama | Satu baris pembanding sisi kredit Utang PPh 4(2) berisi jumlah keduanya | **Bergantung sumber** |
| `F152` | `FR-FIN-121` | Dua implementasi bermodul sama; implementasi bermodul asing | Yang pertama dipakai; yang kedua dan yang asing diabaikan dengan peringatan log | **Bergantung sumber** — dapat dibuktikan `SOURCE VERIFIED` bila tidak ada modul yang mendaftar ganda |
| `F153` | `FR-FIN-128` | Menu dan layar dengan akun ber-`ReadTaxTransaction` | Butir "Transaksi & Rekonsiliasi Pajak" tepat sesudah Rekap Akun Pajak, sebelum Alokasi Biaya; sumber tidak tersedia tampil sebagai teks keadaan, bukan nol; nilai `null` tampil "—" | Tanpa izin |
| `F154` | `FR-FIN-126`, `128`, `129` | Saring jenis, modul, hanya tanpa jurnal; halaman; daftar jurnal tanpa sumber; tautan nomor jurnal; dua unduhan; cetak | Permintaan membawa saringan; tautan membuka rincian jurnal bertoken; berkas dari backend; cetak tanpa saringan dan tombol | Sama dengan `F137` |
| `F155` | Regresi | Rekap Akun Pajak, Laba Rugi, Neraca, Buku Besar, Laba Rugi per Unit bulan yang sama | Angka dan hak tidak berubah; `GeneralLedger : Read` tetap membuka kelima layar itu | Tanpa izin |

## 13. Amendment ACC-FIN-004 Persetujuan bertingkat jurnal *(7 Desember 2026, **`approved`**, `GATE-DESAIN-1207B`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`). Riwayat
persetujuan dan putaran tidak dapat dihapus lewat API, sehingga skenario bertanda "izin" membutuhkan izin Rizki saat uji
(`02-backend-architecture.md` bagian 34.17). Usulan data: ambang uji dipasang pada **jenis jurnal yang jarang dipakai**
(bukan JU asli selama jam kerja) lalu dihapus-tanda sesudahnya; tiga akun penyetuju uji pada pasangan Departemen ×
Jabatan khusus uji (`POST` role-access menimpa seluruh policy pasangan itu); jurnal uji Draft dibuat lalu ditolak atau
dihapus bila tidak perlu `Posted`.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F156` | `FR-FIN-130` | `GET` metadata, ringkasan, daftar ambang sebelum ada ambang | `200`; `levelOptions = [1,2,3]`; `totalRule = 0`; `activeJournalTypeWithoutRule` = jumlah jenis aktif; daftar kosong | Tanpa izin |
| `F157` | `FR-FIN-130` | `POST` tiga ambang jenis uji: 0 → 1, 10.000.000 → 2, 100.000.000 → 3; `GET` daftar | `201` ×3; `nextStartAmount` 10.000.000 / 100.000.000 / `null`; log `JournalApprovalRule.Create` bertekst kode jenis, nominal, tingkat | Izin (ambang memengaruhi pengajuan jenis itu) |
| `F158` | `VAL-APR-03`..`07` | Tingkat 4; nominal −1; nominal 3 desimal; keterangan 501; ambang kembar; jenis jurnal nonaktif | `400` ×4 dengan pesan masing-masing; `409` kembar; `409` jenis nonaktif. Jumlah ambang tidak bertambah | Tanpa izin |
| `F159` | `FR-FIN-131`, `VAL-APR-08` | Dengan 0 → 3 aktif: tambah 100.000.000 → 1; nonaktifkan 0 → 3 lalu tambah lagi; aktifkan 0 → 3 | `409` menyebut ambang Rp 0 (3 tingkat); tambah sesudah dinonaktifkan `201`; mengaktifkan `409`. Menonaktifkan tidak pernah ditolak | Izin |
| `F160` | `FR-FIN-130` | `PUT` ubah tingkat 2 → 3; `PATCH` status; `DELETE`; `GET {id}` sesudah hapus | `200` ×3; `404` sesudah hapus; log `Update` memuat "2 → 3 tingkat", `UpdateStatus`, `Delete` | Izin |
| `F161` | `VAL-APR-18` | Sembilan endpoint ambang dengan akun tanpa `JournalApprovalRule`; layar `FE-A1` | `403` ×9; layar `AccessDeniedGate` | Tanpa izin |
| `F162` | `FR-FIN-132`, AB1 | Jenis tanpa ambang: Ajukan jurnal, Setujui lewat `/approve` | Ajukan pesan lama; `approvalProgress.requiredLevels = 1`; Setujui → Disetujui, pesan lama | Izin (jurnal uji) |
| `F163` | `FR-FIN-132`, AB2 | Jenis uji 0/10 jt/100 jt: ajukan jurnal 9.999.999, 10.000.000, 100.000.000 | `requiredLevels` 1, 2, 3; `ruleStartAmount` 0, 10.000.000, 100.000.000; pesan "membutuhkan 2/3 tingkat"; batas bawah termasuk | Izin |
| `F164` | `FR-FIN-134`, AB3 | Jurnal 3 tingkat: B setuju tk 1; C setuju tk 2; D setuju tk 3; Manajer Sahkan | Sesudah tk 1/2: status tetap Menunggu Persetujuan, `currentLevel` 2/3, pesan "Menunggu persetujuan tingkat …"; sesudah tk 3: Disetujui, `approvedBy` = D, pesan "siap disahkan"; Sahkan `200` → Disahkan | Izin (jurnal `Posted` permanen) atau `SOURCE VERIFIED` untuk Sahkan |
| `F165` | `FR-FIN-135`, AB4 | Pembuat yang memegang tk 2 menyetujui di tk 2; B (tk 1 sudah) yang juga memegang tk 2 menyetujui di tk 2; SuperAdmin yang sudah setuju tk 1 mencoba tk 2 | `403` "jurnal yang Anda buat sendiri"; `403` "sudah menyetujui jurnal ini di tingkat 1" ×2; keadaan jurnal tidak berubah | Izin |
| `F166` | `VAL-APR-18`, AB5 | Akun hanya `Journal : Approve` memanggil `/approve/level-2` dan `/reject/level-2`; akun hanya `ApproveLevel2` (tanpa `Approve`) Setujui dan Tolak di tk 2 | `403` ×2; pemegang tk 2 saja: `200` | Izin (hak uji) |
| `F167` | `FR-FIN-136`, AB6 | Tolak di tk 2 tanpa alasan; dengan alasan; sunting dan ajukan ulang; B setuju tk 1 lagi | `400`; `200` → Ditolak, `rounds[0].outcome = Rejected`, `rejectedLevel = 2`; ajukan ulang → `currentRound = 2`, tingkat 1, N dinilai ulang; B diterima di putaran 2; putaran 1 tampil sebagai riwayat | Izin |
| `F168` | `FR-FIN-133`, AB7 | Jurnal 70 jt diajukan saat ambang 3 tingkat = 100 jt (N = 2); ubah ambang menjadi 50 jt; setujui sampai selesai; ajukan jurnal 70 jt baru | Jurnal pertama selesai pada tk 2; jurnal kedua N = 3 | Izin |
| `F169` | `FR-FIN-133`, AB8 | Jurnal yang sudah Menunggu Persetujuan sebelum migration (bila ada di DB dev): `GET` rincian; `/approve/level-2`; `/approve` | `hasSnapshot = false`, `requiredLevels = 1`, `currentRound = 0`; `409` "hanya membutuhkan 1 tingkat"; `/approve` → Disetujui | Izin; tanpa jurnal lama yang menunggu → `SOURCE VERIFIED` |
| `F170` | `FR-FIN-137`, AB9 | B dan B2 (keduanya tk 1) membuka jurnal tk 1; B setuju; B2 setuju dari layar lama; skrip dua `POST /approve` paralel pada jurnal baru | B2 `409` "sudah berpindah ke tingkat 2 dari 3"; paralel: tepat satu `200`, satu `409`; riwayat satu baris tk 1 | Izin |
| `F171` | `FR-FIN-132`, AB10 | Ambang pada `JB` uji: balik jurnal `Posted` uji; ambang pada `JA`: buat jurnal alokasi; kejadian `LangsungSahkan` bernilai di atas ambang jenisnya | `JB` lahir Menunggu Persetujuan dengan N sesuai ambang dan pesan "menunggu N tingkat"; `JA` sama; kejadian langsung Disahkan tanpa putaran | Izin; `LangsungSahkan` `SOURCE VERIFIED` bila tidak ada kejadian uji |
| `F172` | `FR-FIN-138`, AB11 | `GET /journals?awaitingMyAction=true` sebagai B, C, D, pembuat, staf tanpa hak setuju, pada jurnal di tk 2 | Hanya C (pemegang tk 2, belum setuju di putaran ini) mendapat jurnal itu; B (sudah tk 1) tidak; pembuat tidak; staf: `200` kosong. Baris membawa `currentApprovalLevel = 2`, `requiredApprovalLevels = 3` | Izin |
| `F173` | `FR-FIN-139`, AB12 | `GET` rincian jurnal 3 tingkat di tk 2, dan jurnal yang punya dua putaran | Potret (jenis, total, ambang, N), tingkat 1 `Approved` bernama, tingkat 2 `Waiting` tanpa nama calon, tingkat 3 `NotReached`; putaran lama terurut sesudah putaran berjalan | Izin |
| `F174` | `FR-FIN-136`, AB14 | Jurnal Disetujui: `/reject/level-3`; `/reject` oleh pemegang `Journal : Approve` dengan alasan | `409` "sudah disetujui di semua tingkat"; `200` → Ditolak, `rejectedLevel = null`, `rejectedAt` terisi | Izin |
| `F175` | `FR-FIN-140` | Menu dan layar `FE-A1` dengan Administrator; dengan Auditor (Read saja) | Butir "Aturan Persetujuan Jurnal" tepat sesudah Jenis Jurnal; ringkasan, saringan, tabel dengan rentang; Administrator melihat Tambah/Ubah/Nonaktifkan/Hapus; Auditor tanpa tombol; `409` urutan tampil di form | Izin (ambang uji) |
| `F176` | `FR-FIN-141` | Daftar Jurnal: saringan "Menunggu tindakan saya" dan keterangan tingkat; Rincian: bagian persetujuan, tombol "Setujui Tingkat 2", `409` dari layar basi | Saringan mengirim `awaitingMyAction=true`; keterangan "Tingkat 2 dari 3"; tombol memanggil `/approve/level-2`; `409` → pesan backend + Muat Ulang | Izin |
| `F177` | Regresi | Jenis tanpa ambang: Ajukan, Setujui, Tolak, Ajukan ulang, Sahkan, Balik; tutup bulan dengan jurnal menunggu; kunci grup | Pesan dan perilaku sama dengan sebelum amendment; jurnal Menunggu Persetujuan tetap menahan tutup bulan; syarat kunci grup tetap `422` | Izin (jurnal uji) |

## 14. Amendment ACC-FIN-028 Persetujuan bertingkat anggaran dan tutup periode *(8 Desember 2026, **`approved`**, `GATE-DESAIN-1208`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`). Riwayat
dan putaran tidak dapat dihapus lewat API; versi anggaran yang Disetujui menggantikan versi berlaku tahun itu, dan periode
yang ditutup menolak jurnal operasional. Karena itu skenario bertanda "izin" membutuhkan izin Rizki saat uji
(`02-backend-architecture.md` bagian 35.17). Usulan data: tahun buku uji (mis. 2031) untuk anggaran dan periode; akun
penyetuju uji pada pasangan Departemen × Jabatan khusus uji; pengaturan dikembalikan ke 1 sesudah uji.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F178` | `FR-FIN-142` | `GET process-levels` badan hukum tanpa pengaturan | `200`; dua baris: Anggaran 1 dan Penutupan Periode 1, `isConfigured = false` | Tanpa izin |
| `F179` | `FR-FIN-142`, AP11 | `PUT` Anggaran 3, Penutupan 2; `PUT` Anggaran 3 lagi; `GET` | `200` "diubah dari 1 menjadi 3 tingkat"; kedua `PUT` sama → "tetap 3 tingkat"; `GET` menampilkan nilai dan pengubah; log `JournalApprovalRule.UpdateProcessLevel` bertekst lama → baru | Izin |
| `F180` | `VAL-APR-19`, `20`, `31` | `PUT` tingkat 4; proses 9; tanpa `legalEntityId`; akun tanpa `JournalApprovalRule : Update`; akun `Read` saja melakukan `GET` | `400` ×3; `403`; `GET` `200` | Tanpa izin |
| `F181` | `FR-FIN-143`, AP1 | Tanpa pengaturan: Ajukan anggaran uji, Setujui oleh pemegang `Budget : Approve` yang bukan pengaju | Pesan Ajukan dan Setujui lama; `approvalProgress.requiredLevels = 1`; Disetujui | Izin |
| `F182` | `FR-FIN-143`, `144`, AP2 | Anggaran 3 tingkat: ajukan versi revisi; F tk 1, G tk 2, H tk 3 | Pesan "membutuhkan 3 tingkat"; sesudah tk 1/2 status tetap Diajukan, `currentLevel` 2/3; versi lama tetap Disetujui sampai tk 3; sesudah tk 3 versi baru Disetujui, `approvedBy` = H, versi lama Digantikan | Izin |
| `F183` | `FR-FIN-145`, AP4, AP5 | Pengaju yang memegang tk 2 menyetujui di tk 2; F (tk 1 sudah) yang juga memegang tk 2; SuperAdmin yang sudah tk 1; akun `Budget : Approve` saja memanggil `/approve/level-2`; akun `Journal : ApproveLevel2` saja memanggil `/budgets/{id}/approve/level-2` | `403` "pengajunya sendiri"; `403` "sudah menyetujui anggaran ini di tingkat 1" ×2; `403` filter ×2; keadaan tidak berubah | Izin (hak uji) |
| `F184` | `FR-FIN-144`, `145`, AP6, AP7 | Menunggu tk 2: pemegang tk 1 saja menolak lewat `/reject`; pengaju menolak; tk 2 tanpa alasan; tk 2 dengan alasan; ajukan ulang | `409` "sudah berpindah ke tingkat 2" (alamat tk 1); `403` pengaju; `400`; `200` Ditolak, `rounds[0].outcome = 3`, `rejectedLevel = 2`; ajukan ulang → putaran 2 tingkat 1 | Izin |
| `F185` | `FR-FIN-146`, AP8 | Sesudah tk 2 setuju, pengaju Tarik; bukan pengaju Tarik; ajukan ulang | Pengaju `200` Draft, `rounds[0].outcome = 4` Ditarik dengan `withdrawnAt`; bukan pengaju `403` lama; ajukan ulang putaran 2 tingkat 1 | Izin |
| `F186` | `FR-FIN-143`, AP9 | Anggaran menunggu dengan N = 3; ubah pengaturan ke 1; selesaikan 3 tingkat; ajukan anggaran lain | Yang menunggu tetap butuh 3; berikutnya 1. Anggaran yang sudah Diajukan sebelum migration (bila ada): `hasSnapshot = false`, `/approve/level-2` → `409` "hanya membutuhkan 1 tingkat" | Izin; tanpa anggaran lama → `SOURCE VERIFIED` |
| `F187` | `FR-FIN-144`, AP10 | F dan F2 (keduanya tk 1) membuka anggaran tk 1; F setuju; F2 setuju dari layar lama; skrip dua `POST /approve` paralel pada anggaran lain | F2 `409` "sudah berpindah ke tingkat 2 dari 3"; paralel: tepat satu `200`, satu `409`; riwayat satu baris tk 1 | Izin |
| `F188` | `FR-FIN-150`, AP12 | `GET /budgets` dan `GET /budgets/{id}` saat menunggu tk 2, sebagai G (tk 2), F (sudah tk 1), pengaju | Baris membawa `currentApprovalLevel = 2`, `requiredApprovalLevels = 3`; rincian: tk 1 bernama, tk 2 `Waiting` tanpa nama calon, tk 3 `NotReached`; `availableActions` G memuat `approve`/`reject`, F tidak memuat `approve`, pengaju tidak memuat keduanya | Izin |
| `F189` | `FR-FIN-147`, AP1 | Tanpa pengaturan: Ajukan penutupan periode uji; Accounting Director setuju | Pesan lama; Tutup Sementara | Izin (periode uji) |
| `F190` | `FR-FIN-147`, `148`, AP3 | Penutupan 2 tingkat: ajukan; tk 1 setuju; coba ajukan jurnal bertanggal periode itu; tk 2 setuju | Pesan "membutuhkan 2 tingkat"; sesudah tk 1 tetap Menunggu Persetujuan Penutupan, `currentLevel = 2`; jurnal ditolak dengan pesan periode menunggu persetujuan; sesudah tk 2 Tutup Sementara, `closedBy` = tk 2 | Izin |
| `F191` | `FR-FIN-149`, AP5..AP7 | Pengaju menyetujui; tk 1 yang juga memegang tk 2 menyetujui tk 2; pemegang `AccountingPeriod : Approve` saja memanggil `/approve-closing/level-2`; tk 2 menolak dengan alasan; ajukan ulang | `403` pengaju; `403` "sudah menyetujui penutupan periode ini di tingkat 1"; `403` filter; Tolak → Terbuka, `rejectedLevel = 2`; ajukan ulang → putaran 2 tingkat 1, penghalang dihitung ulang | Izin |
| `F192` | `FR-FIN-149`, AP10 | Dua `POST /approve-closing` paralel; dua `POST /submit-closing` paralel pada periode lain | Tepat satu `200` per pasangan, yang lain `409`; `ActionSequence` riwayat tidak kembar | Izin |
| `F193` | `FR-FIN-150`, AP12 | `GET /periods`, `/{id}/closing-checklist`, `/{id}/closing-history` saat menunggu tk 2 | Daftar: `currentClosingApprovalLevel = 2`, `requiredClosingApprovalLevels = 2`; daftar periksa: `approvalProgress` dan `availableActions` sesuai pengguna; riwayat: `actionByName`, `approvalRound`, `approvalLevel` | Izin |
| `F194` | `FR-FIN-151`, AP11 | Layar `FE-A1` sebagai Administrator dan Auditor; menu | Label menu dan judul "Aturan Persetujuan"; bagian jenjang menampilkan dua proses; Administrator mengubah lewat dialog, toast pesan backend; Auditor tanpa tombol Ubah; tabel ambang jurnal tidak berubah | Izin |
| `F195` | `FR-FIN-152` | Daftar dan Rincian Anggaran: keterangan tingkat, jejak putaran (termasuk putaran Ditarik terlipat), tombol "Setujui Tingkat 2", `409` dari layar basi, tombol mati tanpa hak | Tombol memanggil `/approve/level-2`; `409` → pesan backend sekali + Muat Ulang; pengaju melihat tombol Setujui mati | Izin |
| `F196` | `FR-FIN-153` | Daftar Periode dan Penutupan Periode: keterangan tingkat, tombol dari `availableActions`, jejak, riwayat bernama, `409` | Tombol "Setujui Penutupan Tingkat 2" memanggil `/approve-closing/level-2`; tidak ada lagi keputusan tombol dari `usePermission`; riwayat menampilkan nama, bukan Id | Izin |
| `F197` | Regresi, `FR-FIN-154` | Rincian Jurnal bertingkat sesudah komponen jejak dipindah; anggaran tanpa pengaturan: Revisi, Hapus, CSV; periode: Tutup Permanen, Buka Kembali, kunci grup, tutup tahun dengan periode menunggu | Tampilan jejak jurnal sama dengan sebelum amendment; perilaku dan pesan anggaran/periode lama tidak berubah; tutup tahun tetap tertahan periode yang menunggu | Izin |


## 15. Amendment ACC-FIN-015 Realisasi Anggaran Beban *(14 Desember 2026, **`approved`**, `GATE-DESAIN-1214`)*

Diuji lewat API dan layar terhadap database dev, **tanpa SQL tulis** dan tanpa automated test (`ACC-DEC-081`). Data
yang diharapkan sudah ada: 2026 v2 Disetujui (v1 Digantikan) dengan baris Beban berunit (antara lain 5-1001); jurnal
`Posted` 2026; alokasi biaya November 2026 beserta dua akun alokasi uji dan jurnal `JA` (uji `fin-003`); 2020 berperiode
tanpa anggaran. Bila baris anggaran Beban yang ada terlalu sedikit untuk membuktikan dua tanda dan dua unit, revisi
anggaran uji dibuat dengan izin Rizki (`02-backend-architecture.md` bagian 36.17). Angka harapan ditulis sebagai
rumus atas data saat uji, kecuali yang disebut.

| Skenario | Requirement | Langkah | Hasil yang diharapkan | Data |
|---|---|---|---|---|
| `F198` | `FR-FIN-155` | `GET expense-budget-actuals` 2026-11, semua unit | `200`; kepala "Anggaran 2026 versi 2"; per akun: selisih = realisasi − anggaran; terpakai = realisasi ÷ anggaran × 100 dua desimal; anggaran kumulatif = jumlah Jan–Nov; setahun = jumlah Jan–Des; sisa = setahun − realisasi kumulatif | Tanpa izin |
| `F199` | `FR-FIN-156` | Bandingkan `F198` dengan `GET income-statement` 2026-11 tanpa unit | `Total.MonthActual` = Total Beban periode; `Total.YearToDateActual` = Total Beban YTD; realisasi tiap akun Beban yang bukan akun alokasi sama dengan kolom Laba Rugi | Tanpa izin |
| `F200` | `FR-FIN-156`, `157` | Pilih satu Pusat Laba yang menerima alokasi November 2026; bandingkan dengan `GET unit-income-statement` 2026-11 | `CostCenterCode` dan `CostCenterNotice` terisi; `Total.MonthActual` = Beban Langsung unit itu; anggaran hanya baris unit itu | Tanpa izin |
| `F201` | `FR-FIN-156`, `VAL-RAB-12` | Periksa baris `F198` dan `F200` | Kedua akun alokasi uji tidak ada di `rows`; `AllocationNotice` menyebut kedua kodenya; realisasi unit penunjang yang dialokasikan tetap biaya langsungnya | Tanpa izin |
| `F202` | `FR-FIN-158`, `VAL-RAB-09` | Akun dengan realisasi bulan > anggaran bulan; induknya; total | `monthFlag = 1` pada akun; pada induk dan total `1` hanya bila jumlahnya melebihi; `yearToDateFlag` dinilai terpisah | Izin bila data yang ada tidak memuat akun melebihi |
| `F203` | `FR-FIN-158`, `VAL-RAB-08`, `09` | Akun Beban berealisasi tanpa baris anggaran | `monthBudget = 0`, `monthUsage = null`, `monthFlag = 2`; layar "—" dan "Tanpa anggaran" | Tanpa izin |
| `F204` | `FR-FIN-159`, `VAL-RAB-06` | `GET` 2020-xx | `200`; `budgetAvailable = false`; alasan "Belum ada anggaran disetujui untuk 2020."; semua field anggaran, selisih, terpakai, tanda, sisa `null`; realisasi tetap | Tanpa izin |
| `F205` | `FR-FIN-159`, `VAL-RAB-07`, `10`, `11` | Periksa `F198` | Versi 2 dipakai, v1 Digantikan tidak; akun Pendapatan tidak ada; akun nol di kelima nilai dasar tidak dikirim; induk menjumlah anak | Tanpa izin |
| `F206` | `FR-FIN-157`, `VAL-RAB-04`, `13` | Unit nonaktif badan hukum ini; Guid unit badan hukum lain; Guid acak | `200` dengan data lama unit itu; `400` "Unit biaya tidak ditemukan pada badan hukum ini." ×2 | Tanpa izin (unit nonaktif bila ada) |
| `F207` | `VAL-RAB-02`, `03` | `periodCode` `2026/11`; `2099-01` | `400`; `404` | Tanpa izin |
| `F208` | `FR-FIN-160`, `VAL-RAB-05` | Akun tanpa `GeneralLedger : Read`; akun dengan `GeneralLedger : Read` tanpa `Budget : Read`; keduanya pada `/export` | `403` ×4 dengan pesan yang sama; log Warning lapis 2 | Izin (role-access dicadangkan dan dipulihkan) |
| `F209` | `FR-FIN-161` | Layar: menu sesudah Target Pendapatan; pilih periode dan unit; klik realisasi bulan dan kumulatif; catatan tanpa anggaran → Buka Anggaran | Buku Besar terbuka tersaring akun, rentang, dan unit; tanda tertulis sebagai teks; persen "—" tidak ditulis 0 % | Tanpa izin |
| `F210` | `FR-FIN-162` | Unduh CSV semua unit dan satu unit; cetak | Nama berkas sesuai; BOM, `;`, koma desimal; kolom tanda berisi teks; kepala memuat unit dan versi; cetakan tanpa filter dan tombol | Tanpa izin |
| `F211` | `FR-FIN-162` | Periksa log sesudah `F198`, `F204`, `F206`, `F208`, `F210` | `FinancialStatement.ExpenseBudgetActual` (Info dan Warning) dan `GeneralLedger.Export`; teks memuat badan hukum, periode, unit, versi; tanpa nominal | Tanpa izin |
| `F212` | `FR-FIN-163`, `VAL-BGT-18a` | Draft anggaran uji: simpan baris baru pada akun alokasi uji (layar, lalu CSV) | `400`; "Baris {n}: akun … adalah akun alokasi biaya dan tidak boleh dianggarkan." / bentuk CSV "Baris {n} kolom Kode Akun: …"; baris lama tidak berubah | Izin |
| `F213` | `FR-FIN-163`, `VAL-BGT-18c` | Ajukan Draft yang memuat baris akun alokasi (bila ada Draft lama semacam itu); bila tidak ada, buktikan dari source | `422` menyebut "{kode} · {unit}" | Izin atau `SOURCE VERIFIED` |
| `F214` | `FR-FIN-163`, `VAL-BGT-18b` | Revisi dari versi Disetujui yang memuat baris akun alokasi: simpan tanpa perubahan; nolkan bulan Terbuka; ubah bulan tertutup | `400` menyebut bulan Terbuka pertama; `200`; `422` `VAL-BGT-10` | Izin bila baris warisan ada di DB dev; bila tidak ada, `SOURCE VERIFIED` (baris warisan tidak dapat dibuat lewat API sesudah rilis) |
| `F215` | `FR-FIN-164`, `VAL-ALC-14` | `PUT cost-allocation/settings` pada badan hukum yang belum terkunci `JA` dengan akun Beban yang sudah dianggarkan; lalu akun Beban baru yang belum pernah dipakai | `409` dengan teks lama; `200` | Izin; bila pengaturan terkunci `JA`, `VAL-ALC-15` mendahului → `SOURCE VERIFIED` |

**Regresi.** Target Pendapatan `F69`..`F79` (respons dan teks penolakan hak lapis 2 tidak berubah walau pembantunya
diperumum); anggaran `F53`..`F68` (simpan, impor, Ajukan, revisi tanpa akun alokasi tidak berubah); alokasi `F116`
(teks `VAL-ALC-14` sama); Laba Rugi dan Laba Rugi per Unit tetap, karena `GetIncomeStatementAsync`, `SusunBagian`, dan
jalur laporan per unit tidak disentuh.
