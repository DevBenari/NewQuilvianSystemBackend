# Accounting — PRD ke MVP

## 1. Identitas dokumen

| Field | Value |
|---|---|
| Produk | Quilvian V2 |
| Modul | Accounting — kode modul `ACC` |
| `contract_version` | `ACC-MVP-0.1` |
| Status | `draft` — approval adalah tindakan manusia, belum diberikan |
| Product/domain owner | Rizki |
| Repository target | `NewQuilvianSystemBackend`, `QuilvianSystemFrontendDev` |
| Backend commit SHA | `aa837d784ff51cb2b889cf975ada3a204018f1f5` (branch `rizkiG`) |
| Frontend commit SHA | `fc49cc7714baa9a2c37ed6519fbaba5dffcbda99` (branch `RizkiV2`) |
| `input_revision` | `02-backend-architecture.md@3`, `03-frontend-architecture.md@3`, seluruh kontrak `ACC-*-0.1` |
| Traceability | `ACC-DEC-001` sampai `ACC-DEC-037` |

**Ringkasan cakupan:** rilis pertama menghasilkan pembukuan berpasangan yang lengkap — daftar
akun, jurnal manual dengan persetujuan, pengesahan ke buku besar, penguncian periode, koreksi,
dan neraca saldo — tanpa satu pun sambungan otomatis ke modul lain.

---

## 2. Ringkasan eksekutif

Rumah sakit saat ini tidak punya buku besar di dalam sistem. Setiap akibat keuangan dari
kegiatan operasional dicatat di luar sistem, sehingga laporan keuangan tidak dapat ditelusuri
kembali ke transaksi asalnya.

Rilis pertama modul Accounting menutup kesenjangan itu untuk pencatatan yang **dibuat manusia**.
Setelah rilis ini, tim akuntansi dapat menyusun daftar akun, mencatat jurnal, meminta
persetujuan, mengesahkannya ke buku besar, mengunci periode, dan mencetak neraca saldo — semuanya
di dalam sistem, dengan jejak siapa mengerjakan apa.

Yang **belum** tercakup rilis pertama adalah pencatatan otomatis dari modul lain. Itu sengaja,
dan alasannya ada di bagian 8.

---

## 3. Masalah produk

### Kondisi sekarang, dengan bukti kode

| Kenyataan | Bukti |
|---|---|
| Tidak ada entity daftar akun, jurnal, buku besar, maupun periode akuntansi | Pencarian pada `NewQuilvianSystemBackend@aa837d7` tidak menemukan satu pun |
| Tidak ada layar akuntansi | Tidak ada folder akuntansi pada `QuilvianSystemFrontendDev/src@fc49cc7` |
| Slot folder backend masih kosong | `Areas/Corporate/@aa837d7` hanya berisi `HumanResource` |
| Modul Finance belum ada | Tidak ada kode Finance pada `aa837d7` |

### Apa yang sudah ada dan dapat dipakai ulang

| Yang sudah ada | Bukti | Dipakai untuk |
|---|---|---|
| Master Cost Center, lengkap dengan badan hukum | `Areas/Corporate/HumanResource/MasterData/Organization/Models/MstCostCenter.cs@aa837d7` | Unit biaya pada baris jurnal |
| Master badan hukum | `Repositories/ApplicationDbContext.cs#MstLegalEntities@aa837d7` | Pemisahan pembukuan per badan hukum |
| Layanan pencatatan jejak audit | `Services/Logging/LoggerService.cs@aa837d7` | Jejak audit akuntansi |
| Mekanisme hak akses | Atribut `[AccessController]`, `[AccessPermission]`@aa837d7 | Kewenangan peran akuntansi |
| Komponen tabel dan penyaring | `src/components/features/base-features/@fc49cc7` | Seluruh layar daftar |
| Pola slice CRUD master data | `src/lib/state/slice/master-data-resource-slice-factory.jsx@fc49cc7` | Slice daftar akun dan jenis jurnal |

Temuan yang mengubah rencana: `MstCostCenter` ternyata **sudah ada dan bahkan memuat kolom
`AccountingCode`**. Semula diperkirakan Accounting harus membuat master unit biaya sendiri.
Ternyata tidak perlu, dan membuatnya justru akan menjadi duplikasi.

---

## 4. Visi produk

Rantai keterhubungan data yang ingin dicapai, ditulis sebagai urutan:

1. Sebuah kejadian keuangan terjadi — pada MVP, kejadian itu diketahui dan dicatat manusia.
2. Petugas akuntansi menerjemahkannya menjadi jurnal berisi dua sisi yang seimbang.
3. Jurnal diperiksa orang lain, bukan pembuatnya.
4. Jurnal disahkan, dan sejak itu menjadi riwayat permanen.
5. Buku besar terbentuk dari seluruh jurnal yang sudah disahkan.
6. Neraca saldo menampilkan posisi seluruh akun pada satu periode.
7. Periode dikunci, sehingga angka yang sudah dilaporkan tidak berubah diam-diam.
8. Bila ditemukan kesalahan, koreksinya terlihat sebagai catatan tersendiri — bukan dengan
   mengubah riwayat.

Pada Phase 2, langkah 1 dan 2 digantikan sambungan otomatis dari modul lain. Rantai selebihnya
tidak berubah, dan itulah sebabnya MVP ini bukan pekerjaan yang akan dibongkar.

---

## 5. Batas MVP

### Titik mulai

1. Daftar akun kosong, hanya berisi kerangka lima kelompok.
2. Master jenis jurnal berisi empat baris.
3. Periode satu tahun buku sudah dibangkitkan untuk setiap badan hukum.
4. Peran akuntansi sudah terdaftar pada mekanisme hak akses.

### Titik akhir

1. Petugas dapat menyusun daftar akun bertingkat untuk setiap badan hukum.
2. Petugas dapat mencatat jurnal manual, mengajukannya, dan jurnal itu diperiksa orang lain.
3. Jurnal yang disahkan masuk buku besar dan tidak dapat diubah lagi.
4. Kesalahan dapat dikoreksi lewat pembalikan penuh atau jurnal penyesuaian.
5. Periode dapat ditutup sementara, ditutup permanen, dan dibuka kembali dengan alasan tertulis.
6. Neraca saldo satu periode dapat ditampilkan dan selalu seimbang.
7. Saldo awal tercatat sebagai jurnal dan menjadi titik tumpu seluruh pembukuan berikutnya.

MVP dinyatakan selesai ketika satu badan hukum dapat berjalan dari saldo awal sampai neraca
saldo satu periode penuh, tanpa satu pun sambungan ke modul lain.

---

## 6. Pelaku sasaran

| Pelaku | Tanggung jawabnya di dalam MVP |
|---|---|
| Accounting Administrator | Menyusun daftar akun, mengatur jenis jurnal, membangkitkan periode |
| Accounting Staff | Membuat dan mengajukan jurnal |
| Accounting Approver | Memeriksa lalu menyetujui atau menolak jurnal |
| Accounting Manager | Mengesahkan jurnal, membalik, menutup dan membuka periode |
| Auditor | Membaca seluruh riwayat dan jejak audit |
| Accounting Viewer | Melihat jurnal dan laporan tanpa mengubah apa pun |
| Pimpinan keuangan | Menyetujui saldo awal sebelum disahkan Manajer |

---

## 7. Pemilihan kemampuan MVP

Setiap kemampuan diuji dua pertanyaan: tanpa ini, apakah satu kasus nyata bisa selesai dari awal
sampai akhir? Kalau tidak, apakah ada jalan sementara yang aman dan tetap dapat diaudit?

| Kemampuan | ID kemampuan asal | Keputusan MVP |
|---|---|---|
| Daftar akun bertingkat per badan hukum | `ACC-CAP-001` | Wajib; tanpa akun, tidak ada tempat mencatat apa pun |
| Jurnal dan baris jurnal | `ACC-CAP-002` | Wajib; inilah catatan transaksinya |
| Buku besar | `ACC-CAP-003` | Wajib; tanpa ini pencatatan tidak menghasilkan apa-apa |
| Periode akuntansi | `ACC-CAP-004` | Wajib; tanpa penguncian, angka yang dilaporkan bisa berubah diam-diam |
| Layar akuntansi di aplikasi web | `ACC-CAP-005` | Wajib; tanpa layar, modul tidak dapat dipakai siapa pun |
| Rujukan master Cost Center | `ACC-CAP-007` | Wajib; `ACC-DEC-019` mewajibkannya pada akun beban |
| Rujukan master badan hukum | `ACC-CAP-008` | Wajib; `ACC-DEC-037` memisahkan pembukuan per badan hukum |
| Jejak audit | `ACC-CAP-009` | Wajib; pembukuan tanpa jejak tidak dapat diaudit |
| Hak akses berperan | `ACC-CAP-010` | Wajib; `ACC-DEC-015` dan `ACC-DEC-016` menuntut pemisahan tugas |

---

## 8. Kemampuan yang ditunda

Setiap penundaan menyebut alasan bersebab dan penggantinya selama MVP berjalan.

| Kemampuan | ID kemampuan asal | Alasan ditunda | Pengganti selama MVP |
|---|---|---|---|
| Pencatatan otomatis dari modul lain | `ACC-CAP-006` | Arah aliran kejadian keuangan belum diputuskan. Kontrak Billing `BIL-INTEGRATION-0.4` yang sudah disetujui mengarahkan akibat keuangan ke AR/AP milik Finance, sedangkan modul Finance belum ada dan belum ada developernya. Membangunnya sekarang berarti menebak bentuk kontrak yang `ACC-XM-001`-nya belum turun, dan menebak salah berarti membongkar ulang | Petugas akuntansi mencatat jurnal manual berdasarkan laporan dari unit terkait. Cara ini persis yang berjalan sekarang di luar sistem, tetapi sudah berada di dalam sistem dan sudah dapat diaudit |
| Pemetaan posting | `ACC-CAP-006` | Hanya bermakna bila ada kejadian otomatis yang perlu dipetakan | Petugas memilih akun sendiri saat menyusun jurnal |
| Jurnal berulang | — | `ACC-OQ-017` masih `DEFERRED`. Aturan pembuatan dan pengesahan otomatis belum diputuskan | Petugas menyalin jurnal bulan sebelumnya secara manual. Untuk penyusutan dan sewa dibayar di muka, jumlahnya sedikit dan nilainya tetap, sehingga masih wajar dikerjakan manual |
| Impor jurnal dari berkas CSV | — | Bermanfaat terutama untuk memasukkan data massal, dan pada MVP satu-satunya data massal adalah saldo awal yang cukup dimasukkan sekali | Saldo awal dimasukkan sebagai satu jurnal berjenis `SA` lewat layar biasa |
| Tutup bulan dan tutup tahun berdaftar periksa | — | `ACC-OQ-018` sampai `ACC-OQ-020` masih `DEFERRED`. Apa yang menghalangi penutupan belum diputuskan | Penutupan periode tetap tersedia lewat tombol Tutup, hanya tanpa daftar periksa otomatis. Manajer memeriksa sendiri sebelum menutup |
| Laporan Laba Rugi dan Neraca | — | Keduanya menuntut klasifikasi laporan keuangan pada daftar akun yang matang, dan daftar akun baru akan disusun pada rilis ini | Neraca Saldo sudah menampilkan posisi seluruh akun, dan dapat diolah di luar sistem bila laporan resmi dibutuhkan lebih cepat |
| Laporan pajak | — | `ACC-DEC-034` menetapkan laporan pajak berada di luar kepemilikan Accounting | Pihak yang memilikinya menyusun sendiri dari data Neraca Saldo dan Buku Besar |
| Banyak mata uang | — | `ACC-DEC-020` memilih rupiah saja untuk rilis pertama | Tidak ada penggantinya, dan tidak diperlukan: seluruh transaksi rumah sakit saat ini dalam rupiah |

---

## 9. Alur bisnis target

### `FLOW-ACC-MVP-001` — Dari kejadian keuangan sampai neraca saldo

**Tujuan.** Mencatat satu kejadian keuangan sampai terlihat pada laporan.

**Pelaku.** Accounting Staff membuat, Accounting Approver memeriksa, Accounting Manager
mengesahkan.

**Pemicu.** Ada kejadian yang punya akibat uang, misalnya pembelian obat dari pemasok.

**Prasyarat.** Daftar akun sudah terisi, periode tujuan menerima pencatatan, dan petugas punya
hak akses yang sesuai.

**Langkah utama:**

1. Staf membuka layar Jurnal, memilih badan hukum, lalu menekan Buat Jurnal.
2. Staf memilih jenis jurnal, mengisi tanggal akuntansi, dan menulis keterangan.
3. Staf menambahkan baris: akun, sisi debit atau kredit, nilai, dan unit biaya bila akunnya
   berjenis beban.
4. Sistem menghitung total kedua sisi setiap kali baris berubah, lalu menampilkan selisihnya.
5. Staf menekan Ajukan. Sistem memeriksa sembilan syarat pengajuan.
6. Sistem memberi nomor jurnal dan mengubah statusnya menjadi menunggu persetujuan.
7. Penyetuju membuka jurnal itu, memeriksa isinya, lalu menyetujui atau menolak beserta alasan.
8. Manajer mengesahkan jurnal. Sistem memeriksa ulang keseimbangan dan status periode.
9. Jurnal masuk buku besar dan tidak dapat diubah lagi.
10. Neraca saldo periode itu ikut berubah.

**Aturan bisnis yang berlaku sepanjang alur:**

> Total debit harus sama persis dengan total kredit sebelum jurnal boleh diajukan maupun
> disahkan.
>
> **Contoh:** jurnal pembelian obat berisi debit Beban Obat Rp 4.500.000 dan kredit Utang
> Pemasok Rp 4.500.000. Total kedua sisi Rp 4.500.000, sehingga jurnal boleh diajukan. Bila
> kreditnya keliru ditulis Rp 4.500.00 — kurang satu angka nol, menjadi Rp 450.000 — selisih
> Rp 4.050.000 akan menahan pengajuan.

**Jalur tidak normal:**

- *Petugas menutup layar di tengah pengisian.* Jurnal tetap tersimpan sebagai draft
  (`ACC-DEC-025`), sehingga pekerjaannya tidak hilang.
- *Periode ditutup saat jurnal masih menunggu persetujuan.* Pengesahan ditolak dengan pesan yang
  menyebut nama periodenya. Jurnal tidak hilang dan tetap berstatus disetujui.
- *Penyetuju kebetulan pembuat jurnal itu.* Permintaan ditolak tanpa pengecualian
  (`ACC-DEC-016`).
- *Dua petugas menyimpan jurnal bersamaan.* Keduanya berhasil dengan nomor berbeda, tanpa saling
  menunggu (`ACC-DEC-014`).
- *Jurnal ternyata salah setelah disahkan.* Tidak dapat diubah. Koreksi lewat pembalikan penuh
  atau jurnal penyesuaian (`ACC-DEC-017`).

**Hasil akhir.** Buku besar bertambah, saldo akun berubah, neraca saldo tetap seimbang, dan jejak
audit mencatat siapa membuat, menyetujui, serta mengesahkan beserta waktunya.

---

## 10. Epic dan functional requirement

### `EPIC ACC-01` — Daftar akun

**Tujuan.** Menyediakan tempat menggolongkan setiap rupiah. **Disposisi backend:**
`MISSING / NEW`.

> **`FR-ACC-001` — Menambah akun**
> Sistem menyimpan akun baru dengan kode unik per badan hukum.
> **Contoh:** administrator menambah `1-1001 Kas Besar` di bawah `1 Aset` pada PT Sehat Sentosa.
> Akun tersimpan dan muncul pada daftar pilihan jurnal.

> **`FR-ACC-002` — Menolak kode akun kembar**
> Sistem menolak akun yang kodenya sudah dipakai badan hukum yang sama.
> **Contoh:** menambah `1-1001` kedua kalinya pada PT Sehat Sentosa ditolak dengan kode `409`
> dan pesan "Kode akun 1-1001 sudah dipakai pada badan hukum ini." Menambah `1-1001` pada PT
> Sehat Mandiri **berhasil**, karena pembukuannya terpisah.

> **`FR-ACC-003` — Akun induk tidak menerima transaksi**
> Akun yang memiliki turunan tidak muncul pada daftar pilihan baris jurnal.
> **Contoh:** `1-1000 Kas dan Setara Kas` punya dua anak. Ia tidak muncul di daftar pilihan, dan
> permintaan yang memaksa memakainya ditolak dengan kode `409`.

> **`FR-ACC-004` — Akun bersaldo tidak dapat dinonaktifkan**
> **Contoh:** `1-1201 Piutang Asuransi X` bersaldo Rp 15.000.000. Penonaktifan ditolak dengan
> pesan yang menyebut angka saldonya. Setelah saldo dipindahkan lewat jurnal dan menjadi nol,
> penonaktifan berhasil.

> **`FR-ACC-005` — Kode akun terkunci setelah dipakai**
> **Contoh:** `5-1001 Beban Obat` sudah dipakai jurnal yang disahkan. Mengubah kodenya menjadi
> `5-1002` ditolak dengan kode `409`.

### `EPIC ACC-02` — Jenis jurnal

**Tujuan.** Menyimpan aturan alur per jenis jurnal. **Disposisi backend:** `MISSING / NEW`.

> **`FR-ACC-006` — Awalan nomor berasal dari master**
> **Contoh:** jenis `JU` berawalan `JU`, sehingga jurnal umum pertama September 2026 bernomor
> `JU/2026/09/00001`. Mengubah awalan pada master mengubah nomor jurnal berikutnya, tanpa
> menyentuh kode program.

> **`FR-ACC-007` — Jenis sistem terkunci**
> **Contoh:** jenis `JB` dan `SA` bertanda sistem. Mengubah kode maupun awalan nomornya ditolak
> dengan kode `409`.

### `EPIC ACC-03` — Periode akuntansi

**Tujuan.** Mengunci pembukuan agar angka yang dilaporkan tidak berubah diam-diam.
**Disposisi backend:** `MISSING / NEW`.

> **`FR-ACC-010` — Membangkitkan dua belas periode**
> **Contoh:** administrator membangkitkan tahun buku 2027 untuk PT Sehat Sentosa. Terbentuk 12
> periode, dari `2027-01` sampai `2027-12`, semuanya berstatus terbuka.

> **`FR-ACC-011` — Menolak tahun buku ganda**
> **Contoh:** membangkitkan tahun 2027 kedua kalinya untuk badan hukum yang sama ditolak dengan
> kode `409`.

> **`FR-ACC-012` — Tutup sementara menolak jurnal umum**
> **Contoh:** periode September 2026 berstatus tutup sementara. Mengesahkan Jurnal Umum ke
> periode itu ditolak dengan kode `422` dan pesan "Periode September 2026 sudah ditutup
> sementara. Hanya jurnal penyesuaian dan pembalikan yang masih dapat disahkan."

> **`FR-ACC-013` — Tutup sementara menerima jurnal penyesuaian**
> **Contoh:** pada periode yang sama, Jurnal Penyesuaian penyusutan Rp 8.000.000 **berhasil**
> disahkan. Inilah pembeda tutup sementara dari tutup permanen.

> **`FR-ACC-014` — Buka kembali menghasilkan tutup sementara**
> **Contoh:** periode September 2026 berstatus tutup permanen, lalu dibuka kembali. Statusnya
> menjadi **tutup sementara**, bukan terbuka, sehingga jurnal operasional September yang baru
> tetap ditolak.

> **`FR-ACC-015` — Buka kembali wajib beralasan**
> **Contoh:** menekan Buka Kembali tanpa mengisi alasan ditolak dengan kode `400`. Alasan yang
> diisi ikut tercatat di jejak audit.

### `EPIC ACC-04` — Jurnal manual

**Tujuan.** Mencatat transaksi akuntansi yang dibuat manusia. **Disposisi backend:**
`MISSING / NEW`.

> **`FR-ACC-020` — Draft belum seimbang tetap tersimpan**
> **Contoh:** jurnal penggajian 40 baris belum selesai diisi. Petugas menutup layar; jurnal tetap
> tersimpan sebagai draft dan dapat dilanjutkan besok.

> **`FR-ACC-021` — Pengajuan jurnal timpang ditolak**
> **Contoh:** total debit Rp 4.500.000 lawan total kredit Rp 4.000.000. Pengajuan ditolak dengan
> pesan "Jurnal belum seimbang. Total debit Rp 4.500.000, total kredit Rp 4.000.000, selisih
> Rp 500.000."

> **`FR-ACC-022` — Nomor jurnal terbentuk sesuai pola**
> **Contoh:** jurnal umum ketiga pada September 2026 untuk PT Sehat Sentosa bernomor
> `JU/2026/09/00003`.

> **`FR-ACC-023` — Penyimpanan bersamaan tidak saling menunggu**
> **Contoh:** dua staf menekan Simpan pada waktu hampir bersamaan. Keduanya berhasil dengan nomor
> `JU/2027/01/00004` dan `JU/2027/01/00005`. Tidak ada yang menunggu.

> **`FR-ACC-024` — Akun beban wajib menyebut unit biaya**
> **Contoh:** baris ketiga berisi debit `5-1001 Beban Obat` Rp 4.500.000 tanpa unit biaya.
> Pengajuan ditolak dengan pesan "Baris ke-3: akun beban 5-1001 wajib menyebutkan unit biaya."

> **`FR-ACC-025` — Satu baris hanya mengisi satu sisi**
> **Contoh:** baris berisi debit Rp 500.000 dan kredit Rp 200.000 sekaligus ditolak dengan kode
> `400`.

> **`FR-ACC-026` — Jurnal tidak mencampur dua badan hukum**
> **Contoh:** jurnal milik PT Sehat Sentosa yang memuat akun milik PT Sehat Mandiri ditolak
> dengan kode `409`.

### `EPIC ACC-05` — Persetujuan dan pengesahan

**Tujuan.** Memastikan setiap jurnal diperiksa orang kedua sebelum menjadi riwayat permanen.
**Disposisi backend:** `MISSING / NEW`.

> **`FR-ACC-030` — Alur penuh sampai disahkan**
> **Contoh:** jurnal diajukan staf, disetujui supervisor, disahkan manajer. Riwayat persetujuan
> berisi tiga baris beserta nama dan waktunya.

> **`FR-ACC-031` — Tidak boleh menyetujui jurnal sendiri**
> **Contoh:** Manajer membuat jurnal sendiri karena staf cuti, lalu mencoba menyetujuinya.
> Ditolak dengan kode `403`, walaupun Manajer memang punya hak menyetujui.

> **`FR-ACC-032` — Pengesahan menuntut persetujuan lebih dahulu**
> **Contoh:** mengesahkan jurnal yang masih menunggu persetujuan ditolak dengan kode `409`.

> **`FR-ACC-033` — Jurnal disahkan tidak dapat diubah**
> **Contoh:** menekan Ubah pada jurnal berstatus disahkan ditolak dengan kode `409`.

> **`FR-ACC-034` — Jurnal disahkan tidak dapat dihapus**
> **Contoh:** permintaan hapus dikirim langsung ke backend tanpa lewat layar. Ditolak, dan
> penanda `IsDelete` tetap bernilai salah.

### `EPIC ACC-06` — Koreksi dan pembalikan

**Tujuan.** Memperbaiki kesalahan tanpa menghapus riwayat. **Disposisi backend:**
`MISSING / NEW`.

> **`FR-ACC-040` — Pembalikan penuh untuk salah akun**
> **Contoh:** beban listrik Rp 12.000.000 keliru masuk akun beban air. Sistem membuat jurnal
> `JB` berisi kebalikannya. Jurnal asal **tetap** berstatus disahkan dan isinya utuh.

> **`FR-ACC-041` — Tidak boleh dibalik dua kali**
> **Contoh:** membalik jurnal yang sudah pernah dibalik ditolak dengan pesan "Jurnal ini sudah
> pernah dibalik dengan jurnal JB/2026/09/00001."

> **`FR-ACC-042` — Penyesuaian untuk salah nominal**
> **Contoh:** beban listrik tercatat Rp 12.000.000, seharusnya Rp 12.500.000. Sistem membuat
> jurnal `JP` berisi selisih Rp 500.000 saja, bukan pembalikan penuh.

> **`FR-ACC-043` — Jurnal pembalik tetap melewati persetujuan**
> **Contoh:** jurnal pembalik lahir berstatus menunggu persetujuan, bukan langsung disahkan.

### `EPIC ACC-07` — Buku besar dan neraca saldo

**Tujuan.** Menampilkan hasil pembukuan. **Disposisi backend:** `MISSING / NEW`.

> **`FR-ACC-050` — Neraca saldo selalu seimbang**
> **Contoh:** neraca saldo Januari 2027 menampilkan total debit Rp 128.500.000 dan total kredit
> Rp 128.500.000, dengan penanda seimbang bernilai benar.

> **`FR-ACC-051` — Laporan hanya memuat jurnal yang disahkan**
> **Contoh:** periode memuat lima jurnal disahkan dan dua jurnal yang baru disetujui. Neraca
> saldo hanya menghitung yang lima.

> **`FR-ACC-052` — Buku besar menampilkan saldo berjalan**
> **Contoh:** akun Kas Besar dengan tiga mutasi menampilkan saldo berjalan Rp 2.500.000,
> Rp 7.000.000, lalu Rp 6.500.000 sesuai urutan tanggal.

> **`FR-ACC-053` — Laporan terpisah per badan hukum**
> **Contoh:** saldo Kas Besar PT Sehat Sentosa dan PT Sehat Mandiri berbeda dan tidak pernah
> tercampur, walaupun kode akunnya sama.

### `EPIC ACC-08` — Saldo awal

**Tujuan.** Menetapkan titik tumpu pembukuan. **Disposisi backend:** `MISSING / NEW`.

> **`FR-ACC-060` — Saldo awal dicatat sebagai jurnal**
> **Contoh:** saldo pembuka per 1 Januari 2027 dicatat sebagai jurnal `SA/2027/01/00001`. Karena
> berbentuk jurnal, ia tunduk pada aturan keseimbangan dan ikut tampil di buku besar tanpa
> perlakuan khusus.

> **`FR-ACC-061` — Saldo awal disahkan Manajer**
> **Contoh:** jenis jurnal `SA` menuntut persetujuan, dan hanya Manajer yang punya hak
> mengesahkan. Persetujuan pimpinan keuangan dilakukan di luar sistem sebelum Manajer menekan
> Sahkan.

Tidak ada epic berstatus `OPEN DECISION` pada daftar di atas.

---

## 11. Model status yang diusulkan

### Status jurnal

| Status | Artinya bagi pengguna | Invariant utama |
|---|---|---|
| `Draft` | Masih disusun | Boleh belum seimbang |
| `PendingApproval` | Menunggu penyetuju | Sudah seimbang dan lolos sembilan syarat |
| `Approved` | Sudah disetujui, menunggu pengesahan | Penyetuju bukan pembuatnya |
| `Posted` | Sudah masuk buku besar | **Permanen** — tidak dapat diubah maupun dihapus |
| `Rejected` | Ditolak penyetuju | Alasan penolakan tersimpan |

### Status periode

| Status | Artinya bagi pengguna | Invariant utama |
|---|---|---|
| `Open` | Terbuka | Semua jenis jurnal diterima |
| `SoftClosed` | Tutup sementara | Hanya penyesuaian dan pembalikan diterima |
| `Closed` | Tutup permanen | Tidak ada jurnal yang diterima |

Rincian lengkapnya, termasuk perpindahan yang tidak sah, ada di
[contracts/state-transition-matrix.md](contracts/state-transition-matrix.md).

---

## 12. Sasaran arsitektur

| Yang dipakai ulang | Yang diperluas | Yang baru |
|---|---|---|
| `MstCostCenter`, `MstLegalEntity`, `LoggerService`, mekanisme hak akses, `ApplicationDbContext`, `ApiResponse<T>`, `PagedResult<T>`, `DataTable`, `DataFilter`, slice factory master data | `ApplicationDbContext` bertambah tujuh `DbSet`; `Program.cs` bertambah empat baris registrasi service | Tujuh tabel akuntansi, empat service, lima controller, enam berkas configuration, sembilan layar |

Rincian lengkapnya ada di [02-backend-architecture.md](02-backend-architecture.md) dan
[03-frontend-architecture.md](03-frontend-architecture.md).

---

## 13. Sasaran kemampuan API

Seluruh endpoint berstatus **Rencana (belum tersedia)**. Daftar di bawah adalah bagian dari
[contracts/api-contract.md](contracts/api-contract.md) dan tidak melebihinya.

### Corporate / Accounting / Master Data / Chart of Account

Base URL: `api/v1/corporate/accounting/master-data/chart-of-accounts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar akun berhalaman | `ChartOfAccount : Read` | `ChartOfAccountPagedQuery` | `ApiResponse<PagedResult<ChartOfAccountListDto>>` | `EPIC ACC-01` |
| `GET` | `/tree` | Susunan induk-anak | `ChartOfAccount : Read` | query | `ApiResponse<List<ChartOfAccountTreeDto>>` | `EPIC ACC-01` |
| `GET` | `/options` | Akun yang menerima transaksi | `ChartOfAccount : Read` | query | `ApiResponse<List<ChartOfAccountOptionDto>>` | `EPIC ACC-01` |
| `POST` | `/` | Menambah akun | `ChartOfAccount : Create` | `CreateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` | `EPIC ACC-01` |
| `PUT` | `/{id}` | Mengubah akun | `ChartOfAccount : Update` | `UpdateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` | `EPIC ACC-01` |
| `PATCH` | `/{id}/deactivate` | Menonaktifkan akun | `ChartOfAccount : Update` | `DeactivateChartOfAccountDto` | `ApiResponse<ChartOfAccountDetailDto>` | `EPIC ACC-01` |

### Corporate / Accounting / Journal Management / Journal

Base URL: `api/v1/corporate/accounting/journals`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic |
|---|---|---|---|---|---|---|
| `GET` | `/` | Mencari jurnal | `Journal : Read` | `JournalPagedQuery` | `ApiResponse<PagedResult<JournalListDto>>` | `EPIC ACC-04` |
| `GET` | `/{id}` | Rincian jurnal | `Journal : Read` | — | `ApiResponse<JournalDetailDto>` | `EPIC ACC-04` |
| `POST` | `/` | Membuat draft | `Journal : Create` | `CreateJournalDto` | `ApiResponse<JournalDetailDto>` | `EPIC ACC-04` |
| `PUT` | `/{id}` | Mengubah draft | `Journal : Update` | `UpdateJournalDto` | `ApiResponse<JournalDetailDto>` | `EPIC ACC-04` |
| `DELETE` | `/{id}` | Menghapus draft | `Journal : Delete` | — | `ApiResponse<bool>` | `EPIC ACC-04` |
| `POST` | `/{id}/submit` | Mengajukan | `Journal : Submit` | — | `ApiResponse<JournalDetailDto>` | `EPIC ACC-04` |
| `POST` | `/{id}/approve` | Menyetujui | `Journal : Approve` | — | `ApiResponse<JournalDetailDto>` | `EPIC ACC-05` |
| `POST` | `/{id}/reject` | Menolak | `Journal : Approve` | `RejectJournalDto` | `ApiResponse<JournalDetailDto>` | `EPIC ACC-05` |
| `POST` | `/{id}/post` | Mengesahkan | `Journal : Post` | — | `ApiResponse<JournalDetailDto>` | `EPIC ACC-05` |
| `POST` | `/{id}/reverse` | Membalik atau menyesuaikan | `Journal : Reverse` | `ReverseJournalDto` | `ApiResponse<JournalDetailDto>` | `EPIC ACC-06` |

### Corporate / Accounting / Accounting Period

Base URL: `api/v1/corporate/accounting/periods`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic |
|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar periode | `AccountingPeriod : Read` | `AccountingPeriodPagedQuery` | `ApiResponse<PagedResult<AccountingPeriodDto>>` | `EPIC ACC-03` |
| `POST` | `/generate` | Membangkitkan setahun | `AccountingPeriod : Create` | `GenerateAccountingPeriodDto` | `ApiResponse<List<AccountingPeriodDto>>` | `EPIC ACC-03` |
| `POST` | `/{id}/close` | Menutup periode | `AccountingPeriod : Close` | `ClosePeriodDto` | `ApiResponse<AccountingPeriodDto>` | `EPIC ACC-03` |
| `POST` | `/{id}/reopen` | Membuka kembali | `AccountingPeriod : Reopen` | `ReopenPeriodDto` | `ApiResponse<AccountingPeriodDto>` | `EPIC ACC-03` |

### Corporate / Accounting / General Ledger

Base URL: `api/v1/corporate/accounting/general-ledger`

| Method | Path | Kegunaan | Hak akses | Request | Response | Epic |
|---|---|---|---|---|---|---|
| `GET` | `/movements` | Mutasi buku besar | `GeneralLedger : Read` | `LedgerMovementQuery` | `ApiResponse<PagedResult<LedgerMovementDto>>` | `EPIC ACC-07` |
| `GET` | `/trial-balance` | Neraca saldo | `GeneralLedger : Read` | `TrialBalanceQuery` | `ApiResponse<TrialBalanceDto>` | `EPIC ACC-07` |
| `GET` | `/account-balance/{accountId}` | Saldo satu akun | `GeneralLedger : Read` | query | `ApiResponse<AccountBalanceDto>` | `EPIC ACC-07` |

Grup Jenis Jurnal tidak diulang di sini; lengkapnya ada di kontrak API.

---

## 14. Matriks kewenangan

String permission ditulis persis sama dengan
[contracts/permission-audit-matrix.md](contracts/permission-audit-matrix.md).

| Tindakan | String permission | Viewer | Staff | Approver | Manager | Auditor | Administrator |
|---|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Lihat akun, jurnal, periode, buku besar | `[AccessPermission("...", "Read")]` | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Tambah dan ubah akun | `[AccessPermission("ChartOfAccount", "Create")]`, `("ChartOfAccount", "Update")` | | | | | | ✓ |
| Buat, ubah, hapus draft jurnal | `[AccessPermission("Journal", "Create")]`, `("Journal", "Update")`, `("Journal", "Delete")` | | ✓ | | ✓ | | |
| Ajukan jurnal | `[AccessPermission("Journal", "Submit")]` | | ✓ | | ✓ | | |
| Setujui atau tolak jurnal | `[AccessPermission("Journal", "Approve")]` | | | ✓ | ✓ | | |
| Sahkan jurnal | `[AccessPermission("Journal", "Post")]` | | | | ✓ | | |
| Balik jurnal | `[AccessPermission("Journal", "Reverse")]` | | | | ✓ | | |
| Bangkitkan periode | `[AccessPermission("AccountingPeriod", "Create")]` | | | | | | ✓ |
| Tutup dan buka kembali periode | `[AccessPermission("AccountingPeriod", "Close")]`, `("AccountingPeriod", "Reopen")` | | | | ✓ | | |

Manajer memiliki hak Staf juga, agar dapat bekerja saat staf berhalangan. Namun `ACC-DEC-016`
tetap berlaku penuh: Manajer yang membuat jurnal tidak boleh menyetujui jurnal itu sendiri.

---

## 15. Batas integrasi dan billing

Yang **MUST NOT** dibuat sendiri oleh modul ini:

| Larangan | Keputusan asal |
|---|---|
| Membaca atau menulis tabel Billing | `ACC-DEC-004` |
| Membaca atau menulis tabel Finance | `ACC-DEC-003` |
| Membuat tabel piutang atau utang sendiri | `ACC-DEC-005` |
| Membuat master Cost Center atau badan hukum sendiri | Tabel kepemilikan data pada `02-backend-architecture.md` |
| Mengubah kontrak Billing yang sudah disetujui | `ACC-PRD-001` §36 aturan 13 |
| Menerbitkan kejadian keuangan ke modul lain | `ACC-DEC-002` |

Perbedaan yang perlu dipahami: Accounting **memiliki akun** bernama `1-1201 Piutang Penjamin`,
tetapi **tidak memiliki** daftar siapa berutang berapa. Yang pertama laci penggolongan milik
Accounting; yang kedua transaksi operasional milik Finance.

Pada MVP, Accounting **tidak punya satu pun ketergantungan runtime** kepada Billing maupun
Finance. Itulah yang membuat `ACC-DEC-007` dapat dipenuhi.

---

## 16. Guardrail regulasi

| Kewajiban | Berlaku? | Keterangan |
|---|:---:|---|
| Kerahasiaan rekam medis | Tidak | MVP tidak menyimpan satu pun data pasien maupun isi klinis |
| Perlindungan data pribadi | Tidak langsung | MVP tidak menyimpan data pribadi. Yang dijaga adalah rahasia bisnis berupa nilai uang dan keterangan jurnal |
| Riwayat akuntansi tidak boleh dihapus | **Ya** | `ACC-DEC-006`, ditegakkan `AccJournalService` dan dibuktikan `UAT-13` |
| Pemisahan tugas pembuat dan penyetuju | **Ya** | `ACC-DEC-016`, dibuktikan `UAT-03` |
| Neraca terpisah per badan hukum | **Ya** | `ACC-DEC-037`, dibuktikan `UAT-15`. Setiap perseroan wajib punya laporan keuangan sendiri |
| Pelaporan pajak | Tidak | `ACC-DEC-034` menempatkannya di luar kepemilikan Accounting |

---

## 17. Kebutuhan non-fungsional

| ID | Kebutuhan | Ketentuan |
|---|---|---|
| `NFR-001` | Keutuhan penyimpanan | Jurnal dan seluruh barisnya disimpan dalam satu transaksi database. Tidak boleh ada jurnal tanpa baris |
| `NFR-002` | Penyimpanan bersamaan | Dua petugas dapat menyimpan jurnal pada saat bersamaan tanpa saling menunggu. Unique index nomor jurnal menjadi jaring pengaman terakhir |
| `NFR-003` | Jejak audit | Setiap perubahan status jurnal, penutupan periode, dan pembukaan kembali tercatat beserta pelaku dan waktunya |
| `NFR-004` | Kerahasiaan catatan log | Nilai uang dan keterangan jurnal **tidak boleh** masuk payload log |
| `NFR-005` | Otorisasi di backend | Menyembunyikan tombol di layar bukan pengamanan. Backend memeriksa ulang setiap tindakan |
| `NFR-006` | Koreksi tanpa menghapus | Kesalahan diperbaiki lewat pembalikan atau penyesuaian, tidak pernah dengan mengubah riwayat |
| `NFR-007` | Penanganan waktu | Tanggal akuntansi menentukan periode. Waktu tindakan disimpan seragam mengikuti pola yang berlaku di repository |
| `NFR-008` | Ketepatan angka | Nilai uang memakai `decimal(18,2)`. Perbandingan keseimbangan memakai kesamaan persis, bukan toleransi |

`NFR-008` perlu ditegaskan: **jangan memakai tipe pecahan mengambang untuk uang.** Perbandingan
keseimbangan menuntut kesamaan persis, dan tipe mengambang membuat Rp 4.500.000 bisa tidak sama
dengan Rp 4.500.000.

---

## 18. Skenario UAT

Sembilan belas skenario lengkap beserta kondisi awal, langkah, dan hasil yang diharapkan ada di
[testing/acceptance-test-matrix.md](testing/acceptance-test-matrix.md). Ringkasan cakupannya:

| Epic | UAT berhasil | UAT gagal |
|---|---|---|
| `EPIC ACC-01` Daftar akun | `UAT-01` | `UAT-17` |
| `EPIC ACC-02` Jenis jurnal | `UAT-01` | `UAT-18` |
| `EPIC ACC-03` Periode | `UAT-07`, `UAT-08` | `UAT-06`, `UAT-09` |
| `EPIC ACC-04` Jurnal manual | `UAT-01`, `UAT-05` | `UAT-02`, `UAT-04` |
| `EPIC ACC-05` Persetujuan dan pengesahan | `UAT-01` | `UAT-03`, `UAT-13` |
| `EPIC ACC-06` Koreksi dan pembalikan | `UAT-10`, `UAT-11` | `UAT-12` |
| `EPIC ACC-07` Buku besar dan neraca saldo | `UAT-14`, `UAT-15` | `UAT-14` bagian jurnal belum disahkan |
| `EPIC ACC-08` Saldo awal | `UAT-16` | `UAT-19` |

Kedelapan epic `MUST HAVE` memiliki sekurang-kurangnya satu skenario berhasil **dan** satu
skenario gagal.

---

## 19. Definition of Done

Setiap butir dijawab "ya" atau "belum", beserta buktinya.

| Butir | Bukti |
|---|---|
| Satu badan hukum dapat berjalan dari saldo awal sampai neraca saldo satu periode penuh | `UAT-16`, `UAT-01`, `UAT-14` |
| Jurnal tidak seimbang tidak pernah masuk buku besar | `UAT-02`, `FR-ACC-021` |
| Jurnal yang sudah disahkan tidak dapat diubah maupun dihapus lewat jalur mana pun | `UAT-13` |
| Pembuat jurnal tidak pernah dapat menyetujui jurnalnya sendiri | `UAT-03` |
| Periode tutup sementara menolak jurnal umum tetapi menerima penyesuaian | `UAT-06`, `UAT-07` |
| Periode yang dibuka kembali menjadi tutup sementara, bukan terbuka | `UAT-08` |
| Pembukaan kembali periode selalu punya alasan tertulis yang tercatat | `UAT-09` |
| Kesalahan dapat dikoreksi lewat pembalikan penuh maupun penyesuaian | `UAT-10`, `UAT-11` |
| Neraca saldo selalu seimbang dan tidak memuat jurnal yang belum disahkan | `UAT-14` |
| Pembukuan dua badan hukum tidak pernah tercampur | `UAT-15` |
| Seluruh tabel master MVP sudah terisi | Rencana data master awal pada `02-backend-architecture.md` bagian 9 |
| Migration Accounting hanya menghasilkan tujuh `CreateTable` bernama sesuai prefix terdaftar, dan lulus `CONTAMINATION GUARD` | Pemeriksaan berkas migration, `02-backend-architecture.md` bagian 8, `roadmap/backend-roadmap.md` `BE-ACC-006` |
| Setiap endpoint memiliki `[AccessPermission]` sesuai matriks kewenangan | `contracts/permission-audit-matrix.md` |
| Nilai uang dan keterangan jurnal tidak muncul di payload log | Pemeriksaan keluaran `LoggerService` |

---

## 20. Urutan pengiriman dan pertanyaan terbuka

### Gelombang pengiriman

Ditulis sebagai gelombang, bukan tanggal. Penjadwalan tetap wewenang manusia.

| Gelombang | Isi | Epic tercakup | Syarat mulai |
|---|---|---|---|
| `MVP-0` | Fondasi: enam entity, berkas configuration, migration, data master awal | `EPIC ACC-01`, `EPIC ACC-02`, `EPIC ACC-03` sisi backend | Blueprint disetujui **dan `ACC-DEP-002` selesai** |
| `MVP-1` | Jurnal manual sampai disahkan, beserta layarnya | `EPIC ACC-04`, `EPIC ACC-05` | `MVP-0` selesai |
| `MVP-2` | Buku besar dan neraca saldo | `EPIC ACC-07` | `MVP-1` selesai |
| `MVP-3` | Koreksi, pembalikan, dan saldo awal | `EPIC ACC-06`, `EPIC ACC-08` | `MVP-2` selesai |
| `POST-MVP` | Seluruh kemampuan yang ditunda pada bagian 8 | — | Di luar cakupan rilis pertama |

Tidak ada gelombang yang memuat epic berstatus `OPEN DECISION`.

`MVP-0` sengaja diberi syarat tambahan: entity pertama tidak boleh dibuat sebelum prefiksnya
terdaftar, dan satu pelanggaran menggagalkan penggabungan kode.

### Pertanyaan terbuka sebelum development lock

| Pertanyaan | Siapa yang menjawab | Dampak bila belum dijawab | Memblokir |
|---|---|---|:---:|
| ~~Prefix penamaan entity Accounting belum terdaftar (`ACC-DEP-002`)~~ | — | **SELESAI** 1 September 2026. `Acc` terdaftar, lifecycle `ACTIVE` lewat `ACC-DEC-038` | Tidak lagi |
| ~~Snapshot model EF bersama~~ (`ACC-DEP-001`) | — | **SELESAI** 30 Agustus 2026, diverifikasi 1 September 2026. Snapshot `aa837d7` identik dengan integration | Tidak lagi |
| Letak menu Accounting di navigasi (`ACC-FE-001`) | Product owner | Task frontend pertama tidak dapat dimulai | Ya, untuk frontend saja |
| Bentuk layar rincian jurnal: halaman, panel samping, atau modal (`ACC-FE-003`) | Product owner | Task layar rincian tidak dapat dimulai | Ya, untuk satu layar saja |
| Bagaimana hak atas badan hukum diberikan kepada pengguna (`ACC-DEP-008`) | Owner keamanan platform | **TERJAWAB sebagai audit** 2 September 2026 lewat `BE-ACC-002`: mekanismenya **tidak ada**. Pertanyaannya berubah dari "bagaimana caranya" menjadi "siapa yang membuatnya". Penyaringan `LegalEntityId` tetap tidak dapat ditegakkan sampai owner keamanan platform memutuskan. Bukti: `evidence/02-legal-entity-authority.md` | **Ya**, untuk `BE-ACC-007` ke atas |
| Makna kolom `AccountingCode` pada `MstCostCenter` setelah Accounting menjadi pemilik COA | Owner Human Resource | Tidak berdampak pada MVP, karena Accounting tidak membacanya | Tidak |
| Siapa menerbitkan kejadian keuangan resmi (`ACC-XM-001`) | Owner Billing, owner Finance, Rizki | Phase 2 tidak dapat dirancang | Tidak untuk MVP |

**Diperbarui 2 September 2026.** Dokumen ini sudah `APPROVED` bersama blueprint revisi 5 pada
1 September 2026, dan roadmap sudah tersusun — catatan `draft` di bawah ini sudah terlampaui.

Keadaan kedua pertanyaan memblokir sekarang:

| Pertanyaan | Keadaan |
|---|---|
| Prefix `Acc` (`ACC-DEP-002`) | **Tertutup.** Terdaftar dan `ACTIVE` sejak 1 September 2026 |
| Hak atas badan hukum (`ACC-DEP-008`) | **Terjawab sebagai audit, belum terselesaikan.** `BE-ACC-002` membuktikan mekanismenya tidak ada. Dicatat resmi sebagai `ACC-DEP-008` *Legal Entity Authorization Model Availability*, status `OPEN`, milik Security/Platform |

Keduanya tetap berada di luar wewenang owner modul. Yang berubah: `ACC-DEP-008` kini punya bukti
yang dapat ditindaklanjuti, bukan lagi sekadar pertanyaan terbuka.

---

## 21. Strategi perluasan source traceability Phase 2

Bagian ini **tidak** menambah tabel, kolom, maupun task ke MVP. Ia hanya membuktikan bahwa
rancangan MVP tidak menutup jalan Phase 2, sehingga tidak ada yang tergoda menambah kolom Phase 2
"selagi sempat".

### Keadaan MVP, dan kenapa demikian

`AccJournal` MVP **tidak** punya `SourceDomain` maupun `SourceTransactionId`. Itu benar dan
disengaja: MVP tidak punya jurnal otomatis sama sekali (`ACC-DEC-009`), sehingga setiap jurnal
punya satu sumber — manusia yang membuatnya, yang sudah tercatat pada `CreateBy` dan riwayat
persetujuan. Kolom sumber yang selalu kosong hanya akan menjadi kolom mati.

### Rantai yang harus dapat terbentuk nanti

```
Source Transaction  →  Accounting Event  →  Journal  →  Journal Line  →  General Ledger
```

### Kenapa rantai itu masih mungkin tanpa redesign besar

| Sambungan | Sudah tersedia di MVP? | Cara melengkapinya di Phase 2 |
|---|---|---|
| `Journal → Journal Line` | **Ya**, FK `JournalId` | — |
| `Journal Line → General Ledger` | **Ya**, buku besar dihitung dari `AccJournalLine` berstatus `Posted`, bukan tabel terpisah | — |
| `Accounting Event → Journal` | Belum | Ditambahkan **di sisi event**, bukan dengan mengubah `AccJournal` |
| `Source Transaction → Accounting Event` | Belum | Berada seluruhnya di dalam agregat event |

Kunci yang membuat ini murah: **buku besar dihitung, bukan disimpan** (`BE-ACC-012`). Karena
tidak ada tabel buku besar yang harus ikut dibongkar, menambah lapis penelusuran di atas jurnal
tidak menyentuh jalur pelaporan sama sekali.

### Bentuk yang mungkin dipakai, dan yang belum diputuskan

Arah yang paling kecil dampaknya adalah agregat penaut tersendiri — misalnya `AccountingEvent`
beserta tautan ke jurnal yang dihasilkannya — sehingga `AccJournal` tidak perlu berubah bentuk.
Dua index unik pencegah pembukuan ganda pada `ACC-DEC-035` tinggal di agregat itu juga.

**Ini belum keputusan.** Bentuk finalnya ditetapkan setelah `ACC-XM-001` diputuskan dan kedua
gerbang skill dilewati. Yang sudah pasti hanyalah: apa pun bentuknya, ia **menambah** di atas
rancangan MVP dan tidak menuntut `AccJournal`, `AccJournalLine`, atau jalur buku besar dirombak.

### Yang dilarang sekarang

Menambah tabel atau kolom Phase 2 ke MVP dengan alasan future proofing — termasuk
`SourceDomain`, `SourceTransactionId`, `CurrencyCode`, dan tabel kotak masuk kejadian.


---

# PHASE 2 (`ACC-PH-006`) — PRD ke Rilis

| Field | Nilai |
|---|---|
| Status | **`approved`** — Rizki, 8 September 2026 |
| Tanggal | 8 September 2026 |
| Masukan | `02-backend-architecture.md@4`, `03-frontend-architecture.md` bagian 9–14, seluruh kontrak Phase 2, `evidence/08`, `evidence/09` |
| Traceability | `ACC-DEC-044` sampai `ACC-DEC-057` |
| Amandemen 28 September 2026 | **Approved Rizki, 28 September 2026 (`GATE-DESAIN-0928`).** Kemampuan `ACC-P2-CAP-008` dan epic `ACC-P2-EPIC-07` (control account, saldo subledger, rekonsiliasi): `FR-P2-035`..`040` yang selama ini hanya tercatat di traceability dipindah ke sini, ditambah `FR-P2-041`..`044` baru; skenario `UAT-P2-24`..`33`; DoD, urutan pengiriman, dan pertanyaan terbuka disesuaikan. Dasar `ACC-DEC-062`, `064`..`066`, `071`, `076`, `087`, `093`, `107`..`114`. Isi yang sudah approved tidak diubah selain angka DoD butir 1–2 |
| Backend SHA | `02c3219` · Frontend SHA `e732424eb` |

## 21b. Penegasan lingkup Phase 1 — 9 September 2026

`ACC-DEC-066` menegaskan lingkup Phase 1 **tidak berubah** dan tetap lima hal: **COA, Jurnal,
Posting, Buku Besar, dan Neraca Saldo**. Rekonsiliasi control account masuk Phase 2, bukan
penghalang Phase 1.

Satu-satunya yang menyentuh artefak Phase 1 adalah `ACC-DEC-064`:

| Yang berubah | Berkas | Dikerjakan lewat |
|---|---|---|
| Kolom `IsControlAccount` | `AccChartOfAccount` | `BE-ACC-P2-011` |
| Penolakan baris jurnal manual ke akun control | `AccJournalService` | `BE-ACC-P2-012` |
| Bidang pada DTO akun | `ACC-API-0.8` | `BE-ACC-P2-011` |
| Kotak centang dan kolom penanda | Layar COA dan Form Akun | `FE-ACC-P2-007` |

**Ke-31 endpoint Phase 1 tidak bertambah maupun berkurang.** Yang bertambah hanya satu bidang
pada DTO akun yang sudah ada, dan satu pemeriksaan pada jalur simpan jurnal.

Kemampuan Phase 1 yang sudah berjalan — membuat akun, membuat jurnal manual, mengesahkannya, dan
membaca buku besar serta neraca saldo — **tidak satu pun berhenti bekerja**. Yang berubah hanya:
akun yang **sengaja ditandai** sebagai control account tidak lagi menerima jurnal manual.

## 22. Batas Phase 2 — titik mulai dan titik akhir

**Titik mulai:** MVP sudah berjalan. Daftar akun terisi, periode dibangkitkan, jurnal manual dapat
dibuat sampai disahkan, dan buku besar serta neraca saldo menampilkan angka. Keadaan itu sudah
tercapai per 7 September 2026.

**Titik akhir Phase 2:** satu kejadian keuangan yang diterbitkan Finance masuk ke buku besar
sebagai jurnal **tanpa disentuh manusia**, satu template jurnal berulang terbit sendiri dan
disahkan petugas, satu periode ditutup lewat pengajuan dan persetujuan dua orang berbeda, dan satu
tahun buku ditutup dengan labanya berpindah ke laba ditahan.

Keempatnya harus terjadi pada **satu badan hukum**, sama seperti batas MVP (`ACC-DEC-041`).

### Yang membuat Phase 2 berbeda dari MVP dalam satu kalimat

MVP membuat sistem akuntansi yang **dapat dipakai manusia**; Phase 2 membuatnya **berjalan
sendiri** untuk pekerjaan yang berulang, dan itulah yang membuat kesalahannya menjadi senyap.

## 23. Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal | Disposisi |
|---|---|---|---|
| `ACC-P2-CAP-001` | Menerima kejadian keuangan dari Finance tanpa pernah membukukannya dua kali | `ACC-DEC-044`, `ACC-DEC-035` | `MISSING / NEW` |
| `ACC-P2-CAP-002` | Menerjemahkan jenis kejadian menjadi jurnal lewat aturan posting | `ACC-DEC-045` | `MISSING / NEW` |
| `ACC-P2-CAP-003` | Menahan kejadian yang belum punya pemetaan akun tanpa menebak | `ACC-DEC-046` | `MISSING / NEW` |
| `ACC-P2-CAP-004` | Menangani kejadian gagal dengan percobaan ulang terbatas | `ACC-DEC-049` | `MISSING / NEW` |
| `ACC-P2-CAP-005` | Menerbitkan jurnal berulang sebagai draft setiap periode | `ACC-DEC-050` | `MISSING / NEW` |
| `ACC-P2-CAP-006` | Menutup bulan lewat pengajuan dan persetujuan dua orang berbeda | `ACC-DEC-051`, `ACC-DEC-052`, `ACC-DEC-055` | `EXTEND` atas periode yang sudah ada |
| `ACC-P2-CAP-007` | Menutup tahun dan memindahkan laba ke laba ditahan | `ACC-DEC-053`, `ACC-DEC-054` | `EXTEND` atas jurnal yang sudah ada |
| `ACC-P2-CAP-008` *(amandemen 28 Sep 2026)* | Mencocokkan saldo control account di buku besar dengan saldo subledger yang diterbitkan Finance setiap periode, dan menahan penutupan selama belum cocok | `ACC-DEC-062`, `064`, `066`, `071`, `076` | `EXTEND` atas daftar akun dan penutupan periode yang sudah ada |

## 24. Kemampuan yang ditunda beserta penggantinya

| Kemampuan | Alasan penundaan | Penggantinya selama Phase 2 berjalan |
|---|---|---|
| Laporan Laba Rugi dan Neraca | Tetap ditunda `ACC-DEC-030`; menuntut klasifikasi COA yang matang | Neraca Saldo dan Buku Besar yang sudah ada |
| Pemberitahuan lewat surel | Ditolak `ACC-DEC-057`; infrastrukturnya belum ada | Penanda angka pada butir menu |
| Jurnal berulang triwulanan dan tahunan | Enum `RecurringFrequency` menyediakan ruangnya, tetapi hanya `Bulanan` dibangun | Template bulanan, atau jurnal manual |
| Pembagian laba sebelum laba ditahan | Ditolak `ACC-DEC-054`; belum ada aturan pembagian dari pemegang saham | Jurnal manual terpisah sesudah jurnal penutup disahkan |
| Penyaringan badan hukum per pengguna | Diwarisi dari MVP, `ACC-TD-002` masih `OPEN` | Penjaga `IsDefault` (`ACC-DEC-043`) |
| Penahan shift kasir belum ditutup (`FR-P2-038`) *(amandemen 30 September 2026, **approved** Rizki — `GATE-DESAIN-0930`)* | Dipindah menjadi syarat gerbang cutover G6 (`ACC-DEC-124`). Penegakannya bergantung pada kejadian penanda shift dari Finance (`evidence/14` pertanyaan 7.4) dan jawaban OQ-124-1 — bagaimana Accounting mengetahui shift yang dibuka. Sebelum cutover tidak ada kas yang masuk buku lewat kejadian, sehingga tidak ada yang dapat diperiksa | Butir "Shift kasir belum ditutup" tetap tampil "belum dapat diperiksa" dan tidak menahan (`UAT-P2-26`). Sebelum cutover, transaksi kas kasir memang tidak dikirim ke Accounting (`ACC-XMOD` bagian 13). Cutover tidak boleh dimulai sebelum penegakan ini dibangun dan diuji |

## 25. Epic dan functional requirement

### `ACC-P2-EPIC-01` — Kotak masuk kejadian keuangan

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-001` | Sistem menerima pesan kejadian berisi **dua belas** bidang wajib dan menolak pesan yang kehilangan salah satunya | `MISSING / NEW` |
| `FR-P2-002` | Kejadian dengan nomor yang sudah pernah diterima mengembalikan nomor jurnal yang sama tanpa membuat jurnal baru | `MISSING / NEW` |
| `FR-P2-003` | Kejadian dengan gabungan modul asal, nomor transaksi, jenis, dan versi yang sudah pernah ada diperlakukan sama seperti `FR-P2-002` | `MISSING / NEW` |
| `FR-P2-004` | Pesan bermata uang selain rupiah ditolak | `EXTEND` atas `ACC-DEC-020` |
| `FR-P2-005` | Pesan yang memuat pengenal pasien ditolak | `MISSING / NEW` |
| `FR-P2-006` | Isi pesan asli disimpan utuh dan dapat dilihat kembali | `MISSING / NEW` |

### `ACC-P2-EPIC-02` — Aturan posting dan kejadian tertahan

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-007` | Satu jenis kejadian hanya boleh punya satu aturan posting aktif per badan hukum | `MISSING / NEW` |
| `FR-P2-008` | Aturan posting menolak akun induk dan menolak akun dari badan hukum berbeda | `MISSING / NEW` |
| `FR-P2-009` | Kejadian yang jenisnya belum punya aturan aktif berstatus Tertahan, dan **tidak** menghasilkan jurnal | `MISSING / NEW` |
| `FR-P2-010` | Kejadian Tertahan diproses ulang dan menghasilkan jurnal begitu aturannya ditambahkan | `MISSING / NEW` |
| `FR-P2-011` | Kejadian Tertahan **tidak** dapat ditandai Diabaikan | `MISSING / NEW` |
| `FR-P2-012` | Aturan berperlakuan `LangsungSahkan` menghasilkan jurnal berstatus `Posted`; berperlakuan `BuatDraft` menghasilkan `Draft` | `MISSING / NEW` |

### `ACC-P2-EPIC-03` — Kejadian gagal

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-013` | Kejadian yang gagal karena gangguan teknis dicoba ulang paling banyak 3 kali dengan jeda makin panjang | `MISSING / NEW` |
| `FR-P2-014` | Sesudah percobaan ketiga gagal, kejadian berstatus Gagal dan berhenti dicoba otomatis | `MISSING / NEW` |
| `FR-P2-015` | Jumlah kejadian Gagal tampil sebagai penanda angka pada butir menu | `MISSING / NEW` |
| `FR-P2-016` | Kejadian Gagal dapat dicoba ulang manual oleh Accounting Manager | `MISSING / NEW` |
| `FR-P2-017` | Kejadian Gagal dapat ditandai Diabaikan disertai alasan tertulis wajib, dan tindakan itu permanen | `MISSING / NEW` |

### `ACC-P2-EPIC-04` — Jurnal berulang

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-018` | Template dengan baris tidak seimbang ditolak saat disimpan | `MISSING / NEW` |
| `FR-P2-019` | Template aktif menerbitkan jurnal berstatus `Draft` pada tanggal yang ditetapkan | `MISSING / NEW` |
| `FR-P2-020` | Satu template hanya menerbitkan satu jurnal per periode, ditegakkan **di database** | `MISSING / NEW` |
| `FR-P2-021` | Template tidak menerbitkan apa pun ke periode yang tidak menerima pencatatan | `MISSING / NEW` |
| `FR-P2-022` | Template baru berstatus tidak aktif sampai diaktifkan Accounting Manager | `MISSING / NEW` |

### `ACC-P2-EPIC-05` — Tutup bulan

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-023` | Daftar periksa penutupan dihitung saat diminta, bukan diambil dari data tersimpan | `MISSING / NEW` |
| `FR-P2-024` | Pengajuan penutupan ditolak selama masih ada jurnal belum disahkan atau kejadian Gagal | `MISSING / NEW` |
| `FR-P2-025` | Kejadian Tertahan tampil sebagai peringatan dan **tidak** menahan pengajuan | `MISSING / NEW` |
| `FR-P2-026` | Penutupan hanya dapat disetujui `Accounting Director` | `MISSING / NEW` |
| `FR-P2-027` | Penutupan **tidak** dapat disetujui oleh orang yang mengajukannya | `MISSING / NEW` |
| `FR-P2-028` | Penolakan penutupan wajib beralasan dan mengembalikan periode ke keadaan terbuka | `MISSING / NEW` |
| `FR-P2-029` | Periode yang ditutup sebelum Phase 2 berdiri tetap sah walau tanpa riwayat persetujuan | `EXTEND` |

### `ACC-P2-EPIC-06` — Tutup tahun

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-030` | Pratinjau tutup tahun menampilkan saldo tiap akun pendapatan dan beban beserta selisihnya, **tanpa membuat apa pun** | `MISSING / NEW` |
| `FR-P2-031` | Penyusunan jurnal penutup ditolak selama masih ada periode tahun itu yang belum tertutup | `MISSING / NEW` |
| `FR-P2-032` | Penyusunan ditolak bila akun laba ditahan belum ditetapkan | `MISSING / NEW` |
| `FR-P2-033` | Jurnal penutup lahir berstatus `Draft` berjenis `JT`, dan disahkan lewat jalur pengesahan jurnal yang sudah ada | `EXTEND` |
| `FR-P2-034` | Jurnal penutup yang sudah sah dapat dibalik lewat pembalikan jurnal yang sudah ada | `EXTEND` atas `ACC-DEC-029` |

### `ACC-P2-EPIC-07` — Control account, saldo subledger, dan rekonsiliasi *(amandemen 28 September 2026)*

`FR-P2-035`..`040` sudah ada sejak amandemen roadmap 9 September 2026 tetapi baru tercatat di
`roadmap/requirement-traceability-phase2.md`; di sini dicantumkan ulang dengan nomor yang sama.
`FR-P2-041`..`044` baru.

| ID | Functional requirement | Disposisi |
|---|---|---|
| `FR-P2-035` | Akun dapat ditandai sebagai control account | `EXTEND` atas daftar akun |
| `FR-P2-036` | Jurnal **manual** ke control account ditolak | `EXTEND` atas jurnal |
| `FR-P2-037` | Jurnal dari kejadian, template, dan tutup tahun **tidak** terkena larangan itu | `EXTEND` atas jurnal |
| `FR-P2-038` | Shift kasir belum ditutup menjadi penghalang ketiga tutup bulan | `MISSING / NEW` — **ditunda menjadi syarat gerbang cutover G6** (`ACC-DEC-124`; amandemen 30 September 2026, approved `GATE-DESAIN-0930`). Tidak dihitung pada DoD butir 1 Phase 2; lihat bagian 24 |
| `FR-P2-039` | Saldo control account dihitung hanya dari baris jurnal `Posted` | `MISSING / NEW` |
| `FR-P2-040` | Saldo subledger dibandingkan dengan saldo buku besar **per periode**, dan selisih serta keadaan tiap akun — cocok, berselisih, belum diterima, cut-off bukan akhir periode — dilaporkan di layar yang memilih periode, bukan tanggal | `MISSING / NEW` |
| `FR-P2-041` | Pesan saldo subledger disimpan sebagai saldo per badan hukum, periode, dan control account **tanpa menghasilkan jurnal**; versi lebih tinggi mengganti angkanya, versi sama atau lebih rendah tidak; periode `Closed` tidak diubah | `MISSING / NEW` — dibangun `BE-ACC-P2-027`/`028` |
| `FR-P2-042` | Sejak titik mulai, pengajuan penutupan ditolak selama ada control account wajib yang belum menerima saldo, saldonya bertanggal cut-off bukan akhir periode, atau berselisih — toleransi nol, tanpa jalan pengecualian | `EXTEND` atas penutupan periode |
| `FR-P2-043` | Rekonsiliasi berlaku otomatis mulai periode saldo subledger pertama untuk badan hukum itu; sebelumnya butirnya tampil "belum dapat diperiksa" dan tidak menahan | `EXTEND` atas penutupan periode |
| `FR-P2-044` | Tutup permanen ditolak selama rekonsiliasi periode itu belum bersih | `EXTEND` atas penutupan periode |

### `ACC-P2-EPIC-08` — Draft jurnal hasil kejadian *(amandemen 29 September 2026, **approved** `GATE-DESAIN-0929`)*

Dasar: `ACC-DEC-116`..`121`. Kemampuan asal: `ACC-P2-CAP-002` (kejadian menjadi jurnal lewat aturan posting), `ACC-P2-CAP-004` (kejadian gagal dan percobaan ulang), `ACC-P2-CAP-006` (tutup bulan), dan jurnal MVP.

| FR | Isi | Disposisi |
|---|---|---|
| `FR-P2-045` | Menghapus jurnal hasil kejadian — `Draft` maupun `Rejected` — mengembalikan kejadiannya ke Gagal dan mencatat penghapusan di riwayat percobaan | `EXTEND` atas hapus jurnal dan status kejadian |
| `FR-P2-046` | Jurnal hasil kejadian tidak dapat disunting | `EXTEND` atas ubah jurnal |
| `FR-P2-047` | Jurnal hasil kejadian berstatus Ditolak menahan tutup bulan sampai diajukan ulang atau dihapus | `EXTEND` atas penutupan periode |
| `FR-P2-048` | Rincian Jurnal menampilkan tombol Ubah dan Hapus dari `AvailableActions` dan asal kejadiannya | `EXTEND` atas `FE-ACC-007` — menutup gap tombol Ubah/Hapus yang belum pernah dibangun |

## 26. Skenario UAT

Setiap epic `MUST HAVE` punya jalur berhasil **dan** jalur gagal.

| ID | Skenario | Jalur | Hasil yang diharapkan |
|---|---|---|---|
| `UAT-P2-01` | Finance mengirim kejadian pengakuan piutang Rp 10.000.000 yang jenisnya sudah dipetakan | Berhasil | Jurnal terbentuk, debit Piutang, kredit Pendapatan, langsung `Posted` |
| `UAT-P2-02` | Kejadian yang sama dikirim tiga kali | **Gagal terkendali** | Hanya satu jurnal ada. Kiriman kedua dan ketiga mengembalikan nomor jurnal yang sama |
| `UAT-P2-03` | Finance mengirim pesan tanpa `AccountingDate` | Gagal | Ditolak `400`, nol kejadian tercatat |
| `UAT-P2-04` | Finance mengirim pesan bermata uang `USD` | Gagal | Ditolak `409` |
| `UAT-P2-05` | Kejadian berjenis yang belum dipetakan masuk | **Gagal terkendali** | Kejadian berstatus Tertahan, nol jurnal, muncul sebagai peringatan tutup bulan |
| `UAT-P2-06` | Akuntansi menambah aturan posting untuk jenis itu, lalu memproses ulang | Berhasil | Jurnal terbentuk, kejadian menjadi Terjurnal |
| `UAT-P2-07` | Petugas mencoba menandai kejadian Tertahan sebagai Diabaikan | Gagal | Ditolak; hanya kejadian Gagal yang boleh diabaikan |
| `UAT-P2-08` | Database dimatikan sementara saat kejadian masuk | **Gagal terkendali** | Dicoba 3 kali, lalu berstatus Gagal, penanda menu bertambah |
| `UAT-P2-09` | Accounting Manager menekan Coba Ulang setelah database pulih | Berhasil | Jurnal terbentuk |
| `UAT-P2-10` | Accounting Manager menandai kejadian Gagal sebagai Diabaikan tanpa mengisi alasan | Gagal | Ditolak `400` |
| `UAT-P2-11` | Template penyusutan bulanan aktif, tanggal terbit tiba | Berhasil | Jurnal `Draft` terbentuk satu buah |
| `UAT-P2-12` | Penjadwal dijalankan dua kali pada hari yang sama | **Gagal terkendali** | Tetap satu jurnal. Penerbitan kedua ditolak database |
| `UAT-P2-13` | Template disimpan dengan debit Rp 1.000.000 lawan kredit Rp 900.000 | Gagal | Ditolak `400` |
| `UAT-P2-14` | Manager mengajukan penutupan saat masih ada 3 jurnal belum disahkan | Gagal | Tombol Ajukan mati, daftar penghalang menyebut angkanya |
| `UAT-P2-15` | Manager mengajukan penutupan saat penghalang nol | Berhasil | Periode menjadi Menunggu Persetujuan |
| `UAT-P2-16` | Manager yang sama mencoba menyetujui penutupan yang ia ajukan | Gagal | Ditolak `403` |
| `UAT-P2-17` | Pimpinan keuangan menyetujui penutupan | Berhasil | Periode Tertutup Sementara, riwayat memuat dua nama berbeda |
| `UAT-P2-18` | Pimpinan keuangan menolak tanpa alasan | Gagal | Ditolak `400` |
| `UAT-P2-19` | Tutup tahun dijalankan saat periode November masih terbuka | Gagal | Ditolak `409`, menyebut periode mana |
| `UAT-P2-20` | Tutup tahun dijalankan saat akun laba ditahan belum ditetapkan | Gagal | Ditolak `422` beserta tautan ke Pengaturan Akuntansi |
| `UAT-P2-21` | Pratinjau tutup tahun ditekan | Berhasil | Angka tampil, **nol jurnal terbentuk** |
| `UAT-P2-22` | Jurnal penutup disusun lalu disahkan | Berhasil | Akun pendapatan dan beban bersaldo nol; laba ada di laba ditahan |
| `UAT-P2-23` | Ditemukan jurnal Desember terlewat sesudah jurnal penutup sah | **Gagal terkendali** | Jurnal penutup dibalik, Desember dibuka kembali beralasan, jurnal penutup disusun ulang |
| `UAT-P2-24` *(amandemen)* | Petugas menyimpan jurnal manual yang barisnya menunjuk Kas Kecil (control account) | Gagal | Ditolak `422`, pesannya menyebut akunnya |
| `UAT-P2-25` *(amandemen)* | Kejadian dari Finance dan draft template yang menyentuh control account diajukan | Berhasil | Lolos; larangan hanya berlaku untuk jurnal manual |
| `UAT-P2-26` *(amandemen)* | Daftar periksa dibuka sebelum kejadian penutupan shift mengalir | **Gagal terkendali** | Penghalang shift kasir tampil "belum dapat diperiksa", tanpa angka |
| `UAT-P2-27` *(amandemen)* | Kas Kasir punya satu jurnal `Posted` Rp 14.500.000 dan satu jurnal `Draft` | Berhasil | Saldo buku besar di layar Rekonsiliasi Rp 14.500.000 — draft tidak dihitung |
| `UAT-P2-28` *(amandemen)* | Periode September dipilih di layar Rekonsiliasi sesudah Finance mengirim saldo | Berhasil | Buku besar, subledger, selisih, dan keadaan tampil per akun; akun tanpa saldo berbunyi "belum diterima", bukan `Rp 0` |
| `UAT-P2-29` *(amandemen)* | Finance mengirim saldo Piutang versi 2, lalu versi 1 datang terlambat | **Gagal terkendali** | Angka versi 2 tetap berlaku; kejadian versi 1 `Tercatat` tanpa mengubah saldo |
| `UAT-P2-30` *(amandemen)* | Daftar periksa dibuka di badan hukum yang belum pernah menerima saldo subledger | Berhasil | Butir rekonsiliasi "belum dapat diperiksa", Ajukan tetap menyala bila penghalang lain nol |
| `UAT-P2-31` *(amandemen)* | Sesudah saldo pertama, Kas Kecil belum dikirimi saldo dan Utang Supplier berselisih Rp 500 | Gagal | Ajukan mati; `submit-closing` langsung ditolak `409` dengan rincian dua akun |
| `UAT-P2-32` *(amandemen)* | Finance melengkapi saldo Kas Kecil Rp 0 dan menyatakan ulang Utang Supplier dengan angka yang cocok | Berhasil | Butir rekonsiliasi bersih, periode dapat diajukan |
| `UAT-P2-33` *(amandemen)* | Sesudah disetujui, Finance mengirim saldo Piutang versi baru yang berselisih, lalu Manager menutup permanen | Gagal | Ditolak `409`; periode tetap Tutup Sementara |
| `UAT-P2-34` *(amandemen 29 Sep)* | Petugas menghapus draft jurnal hasil kejadian yang salah akun | Berhasil | Kejadian kembali Gagal, riwayat percobaan mencatat penghapusan, daftar periksa menghitung satu kejadian gagal |
| `UAT-P2-35` *(amandemen 29 Sep)* | Sesudah aturan posting dibetulkan, kejadian dari `UAT-P2-34` dicoba ulang | Berhasil | Draft baru terbit dengan akun yang benar; kejadian Terjurnal |
| `UAT-P2-36` *(amandemen 29 Sep)* | Petugas mencoba mengubah keterangan jurnal hasil kejadian | Gagal | Ditolak `409`; tombol Ubah memang tidak ditawarkan layar |
| `UAT-P2-37` *(amandemen 29 Sep)* | Penyetuju menolak jurnal hasil kejadian, lalu Manager mengajukan penutupan periodenya | Gagal | Ditolak `409` jurnal belum disahkan; jurnal manual yang ditolak tidak ikut dihitung |
| `UAT-P2-38` *(amandemen 29 Sep)* | Petugas menghapus jurnal hasil kejadian berstatus Ditolak | Berhasil | Jurnal terhapus, kejadian kembali Gagal; jurnal manual Ditolak tetap tidak dapat dihapus |

## 27. Definition of Done

Setiap butir dapat dijawab "ya" atau "belum", beserta buktinya.

| # | Butir | Bukti yang diterima |
|---:|---|---|
| 1 | Seluruh 34 functional requirement punya kode yang berjalan — **44** sesudah amandemen 28 September 2026 (`FR-P2-035`..`044`); **48** sesudah amandemen 29 September 2026 (`FR-P2-045`..`048`); **47** sesudah amandemen 30 September 2026 (approved `GATE-DESAIN-0930`), karena `FR-P2-038` dipindah menjadi syarat gerbang cutover G6 (`ACC-DEC-124`) | Laporan task tracked per task |
| 2 | Seluruh 23 skenario UAT sudah dijalankan dan hasilnya tercatat — **33** sesudah amandemen 28 September 2026 (`UAT-P2-24`..`33`); **38** sesudah amandemen 29 September 2026 (`UAT-P2-34`..`38`) | Matriks acceptance dengan **kolom bukti yang sudah ada**, bukan hanya "bukti yang diharapkan" |
| 3 | `UAT-P2-02` dan `UAT-P2-12` terbukti terhadap **PostgreSQL sungguhan** | Test integrasi di `Tests/QuilvianSystemBackend.IntegrationTests.Postgres` |
| 4 | Seluruh endpoint Phase 2 membawa `[AccessPermission]` | Hitungan endpoint lawan atribut, seperti audit 7 September |
| 5 | Seluruh service Phase 2 memanggil `AccountingLegalEntityGuard` | Pemeriksaan source |
| 6 | Nol kolom pengenal pasien di seluruh tabel Phase 2 | Pemeriksaan kamus data lawan migration |
| 7 | Solusi kompilasi bersih pada konfigurasi yang **membangun project test** | `dotnet build -c Release` atau `Debug|x64`, bukan `Debug|Any CPU` |
| 8 | `ACC-XM-001` sudah diratifikasi owner Billing dan owner Finance | Catatan persetujuan tertulis |
| 9 | Daftar jenis kejadian sudah ditetapkan bersama Finance | `DEC-ACC-P2-002` tertutup |
| 10 | Aturan posting terisi untuk setiap jenis kejadian yang akan diterima | Isi tabel `AccPostingRule` |
| 11 | Akun laba ditahan sudah dibuat dan ditetapkan | Isi tabel `AccAccountingConfiguration` |
| 12 | Migration Phase 2 sudah lewat Migration Coordination Gate | `evidence/04-migration-coordination-gate.md` diperbarui |

**Butir 8 sampai 11 tidak dapat dipenuhi tim pengembang sendirian.** Keempatnya menuntut pihak
lain — owner Billing, Yasmin, dan pemilik proses akuntansi. Menyatakan Phase 2 selesai tanpa
keempatnya berarti menyatakan selesai sesuatu yang belum pernah dijalankan sungguhan.

## 28. Urutan pengiriman

Gelombang, bukan tanggal.

| Gelombang | Isi | Prasyarat | Dapat dikerjakan sekarang? |
|---|---|---|:---:|
| `P2-0` | Master data: `AccEventType`, `AccPostingRule`, `AccAccountingConfiguration`, ditambah jenis jurnal `JT` | Migration disetujui | **Ya** |
| `P2-1` | Kotak masuk kejadian beserta dua kunci anti-ganda, tanpa penerbit sungguhan — diuji dengan pesan tiruan | `P2-0` | **Ya** |
| `P2-2` | Kejadian tertahan, kejadian gagal, percobaan ulang, pengabaian | `P2-1` | **Ya** |
| `P2-3` | Jurnal berulang beserta penjadwalnya | `P2-0` | **Ya** — tidak bergantung pada Finance sama sekali |
| `P2-4` | Tutup bulan: daftar periksa, pengajuan, persetujuan, peran ketujuh | MVP | **Ya** — tidak bergantung pada Finance sama sekali |
| `P2-5` | Tutup tahun | `P2-4` | **Ya** |
| `P2-6` | Frontend keempat slice | `P2-1` sampai `P2-5` | **Ya** |
| `P2-RECON` *(amandemen 28 Sep 2026)* | Control account (`FR-P2-035`..`039`), penyimpanan saldo subledger (`FR-P2-041`, `027`/`028` ✅), lalu pembanding dan penghalang rekonsiliasi (`FR-P2-040`, `042`..`044`) | `P2-1`, `P2-4` | **Ya** — diuji dengan pesan saldo tiruan lewat Swagger; baru menahan tutup bulan sejak saldo pertama diterima |
| `POST-MVP` | **Penyambungan sungguhan ke Finance** | `ACC-XM-001` diratifikasi, modul Finance berdiri | **Tidak** — menunggu pihak lain |

**Temuan yang paling berguna dari urutan ini:** hanya gelombang terakhir yang benar-benar
menunggu pihak lain. `P2-3`, `P2-4`, dan `P2-5` — jurnal berulang, tutup bulan, dan tutup tahun
— **tidak menyentuh Finance sama sekali** dan dapat dikerjakan tuntas hari ini juga. Bila
tujuannya menunjukkan kemajuan Phase 2 tanpa menunggu Yasmin, ketiga gelombang itulah jalurnya.

## 29. Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-XM-001` | Ratifikasi `ACC-DEC-044` dan `ACC-DEC-048` | **Ya**, untuk `POST-MVP` saja | Owner Billing, Yasmin |
| `DEC-ACC-P2-002` | Daftar jenis kejadian keuangan | **Ya**, untuk pengisian data `P2-0` | Rizki, Yasmin |
| ~~`DEC-ACC-P2-005`~~ | ~~Isi template jurnal berulang: nominal tetap atau rumus~~ | **DITUTUP 14 September 2026 — `ACC-DEC-078`**: nominal tetap, sesuai yang sudah dibangun `BE-ACC-P2-007` | Rizki |
| ~~`DEC-ACC-P2-006`~~ | ~~Koreksi sesudah jurnal penutup tahun sah~~ | **DITUTUP 10 September 2026 — `ACC-DEC-068`**: pakai pembalikan jurnal yang sudah ada, tanpa mekanisme buka-kembali-tahun-buku | Rizki |
| ~~`DEC-ACC-P2-007`~~ | ~~Status `Diabaikan` pada kejadian gagal~~ | **DITUTUP 14 September 2026 — `ACC-DEC-078`**: `Diabaikan` dipakai untuk kejadian Gagal dengan alasan tertulis wajib, sesuai `ACC-STATE` Phase 2 | Rizki |
| `ACC-P2-OQ-REC-1` *(amandemen)* | Kesanggupan Finance mengirim saldo untuk keempat kelompok control account, termasuk Rp 0, dengan `Amount` menurut saldo normal dan bertanggal akhir periode (`ACC-XMOD-0.4` bagian 8a) | Tidak untuk development; **Ya** untuk cutover G4 | Yasmin |
| ~~`ACC-P2-OQ-REC-2`~~ *(amandemen)* | ~~Pembacaan layar Rekonsiliasi dicatat `LoggerService` atau tidak~~ | **DITUTUP 28 September 2026 — `ACC-DEC-115`**: tidak dicatat | Rizki |
| `DEC-ACC-P2-008` | Cara mendeteksi aturan posting yang ada tetapi salah | Tidak — usulan: laporan jurnal otomatis per aturan per periode. **Tetap terbuka** per `ACC-DEC-078`, dan tidak memblokir Wave A | Rizki |

**Nol epic berstatus `OPEN DECISION`.** Keenam pertanyaan di atas menyangkut isi data dan
penyempurnaan, bukan bentuk yang belum diputuskan, sehingga seluruh epic boleh masuk gelombang
pengiriman. `POST-MVP` sendiri sengaja dipisahkan justru karena ia yang bergantung pada
`ACC-XM-001`.


---

## 30. Finishing ACC-FIN-005 + 008 — buku besar, laba rugi, dan neraca *(24 November 2026, **`approved`** Rizki, `GATE-DESAIN-1124`)*

Dasar: `ACC-DEC-141`..`155`; `02-backend-architecture.md` bagian 25; `03-frontend-architecture.md`
bagian 15; kontrak `ACC-API-0.17`, `ACC-VALIDATION-0.12`, `ACC-PERMISSION-0.8`; gerbang
`evidence/19`.

### 30.1 Batas rilis slice

| Batas | Isi |
|---|---|
| **Titik mulai** | Petugas memilih satu periode akuntansi pada layar Laba Rugi atau Neraca, atau satu akun pada Buku Besar |
| **Titik akhir** | Petugas membaca laporan beserta pembandingnya, menelusuri angka sampai rincian jurnal dan asalnya, lalu mengunduh CSV atau mencetaknya |
| **Bukan bagian slice** | Mengubah jurnal, menutup periode, atau menyimpan laporan |

### 30.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-FIN-1` | Buku besar dapat disaring unit biaya, menampilkan saldo awal dan akhir, asal jurnal, dan tautan ke jurnal | `ACC-FIN-005` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Extend` |
| `MH-FIN-2` | Laba rugi per periode dan YTD dengan pembanding tahun lalu | `ACC-FIN-008` — `Extend` |
| `MH-FIN-3` | Neraca per akhir periode dengan pembanding akhir tahun buku lalu | `ACC-FIN-008` — `Extend` |
| `MH-FIN-4` | CSV untuk buku besar, neraca saldo, laba rugi, neraca; cetak laba rugi dan neraca | `ACC-FIN-005`, `008` |

### 30.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Rasio keuangan | Pembeda aset lancar belum ada (`U-05`) | Dihitung manual dari CSV neraca dan laba rugi |
| Analisis target pendapatan | Konflik anggaran `C-02` | Tidak ada |
| Laporan pajak | Data pajak milik Finance dan Payroll | Laporan di modul pemiliknya |
| Laba rugi per pusat laba | ACC-FIN-003 | Saringan unit biaya dengan catatan keterbatasannya (`ACC-DEC-147`) |
| Berkas `.xlsx` | Dependency baru (`ACC-DEC-149`) | CSV |

### 30.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-001` | E-FIN-1 Buku besar | Saringan unit biaya; saldo awal dan berjalan dari baris unit itu saja | `EXTEND` | `147` |
| `FR-FIN-002` | E-FIN-1 | Ringkasan saldo awal, debit, kredit, saldo akhir untuk seluruh rentang | `EXTEND` | `141` |
| `FR-FIN-003` | E-FIN-1 | Kolom Asal lima jenis; nomor jurnal membuka rincian jurnal; asal kejadian membuka rincian kejadian | `EXTEND` | `148` |
| `FR-FIN-004` | E-FIN-1 | Unduh CSV seluruh mutasi sesuai saringan; ditolak di atas 50.000 baris | `MISSING / NEW` | `149` |
| `FR-FIN-005` | E-FIN-1 | Buku besar menerima saringan awal dari tautan laporan | `EXTEND` | `148` |
| `FR-FIN-010` | E-FIN-2 Laba rugi | Kolom periode, YTD, dan pembanding tahun lalu; pembanding tidak ada tampil `—` | `MISSING / NEW` | `144` |
| `FR-FIN-011` | E-FIN-2 | Jurnal `JT` dan pembaliknya tidak dihitung | `MISSING / NEW` | `142` |
| `FR-FIN-012` | E-FIN-2, E-FIN-3 | Tanda per kelompok; hierarki bagan akun; akun nol tersembunyi dengan pilihan menampilkan | `MISSING / NEW` | `145`, `146` |
| `FR-FIN-013` | E-FIN-2 | Saringan unit biaya dengan catatan tetap | `MISSING / NEW` | `147` |
| `FR-FIN-014` | E-FIN-2, E-FIN-3 | Unduh CSV dan Cetak | `MISSING / NEW` | `149` |
| `FR-FIN-015` | E-FIN-2, E-FIN-3 | Pembacaan dan unduhan dicatat tanpa nominal | `MISSING / NEW` | `155` |
| `FR-FIN-020` | E-FIN-3 Neraca | Saldo per akhir periode dan pembanding akhir tahun buku lalu | `MISSING / NEW` | `144` |
| `FR-FIN-021` | E-FIN-3 | Baris Laba Tahun Berjalan dan Laba Tahun Lalu Belum Ditutup beserta peringatan | `MISSING / NEW` | `143` |
| `FR-FIN-022` | E-FIN-3 | Status seimbang; tidak seimbang tetap tampil dengan selisihnya | `MISSING / NEW` | `154` |
| `FR-FIN-030` | E-FIN-4 Neraca saldo | Unduh CSV | `MISSING / NEW` | `153` |
| `FR-FIN-040` | E-FIN-5 Menu | Butir Laba Rugi dan Neraca sesudah Neraca Saldo | `MISSING / NEW` | `152` |
| `FR-FIN-041` | Semua | Hanya jurnal `Posted`; hak `GeneralLedger : Read` ditegakkan backend | `EXISTING / REUSE` | `141`, `150` |

Nol epic berstatus `OPEN DECISION`.

### 30.5 Skenario UAT

Skenario `F1`..`F20` dirinci per langkah di `testing/acceptance-test-matrix.md` bagian 4.

| Epic | Jalur berhasil | Jalur gagal |
|---|---|---|
| E-FIN-1 | `F10`, `F13`, `F15` | `F12` (unit biaya badan hukum lain), `F19` (unduhan > 50.000 baris) |
| E-FIN-2 | `F2`, `F3`, `F6`, `F11` | `F16` (tanpa hak), `F7` (pembanding tidak ada) |
| E-FIN-3 | `F4`, `F5`, `F8`, `F14` | `F16`, neraca tidak seimbang (`ACC-DEC-154`) |
| E-FIN-4 | `F18` | `F16` |
| E-FIN-5 | Kedua butir menu membuka layarnya | Pengguna tanpa hak → `AccessDeniedGate` |

### 30.6 Definition of Done slice

| # | Butir | Bukti |
|---:|---|---|
| 1 | Kedelapan endpoint berdiri dengan path, method, dan hak persis `ACC-API-0.17` | Swagger |
| 2 | Nol tabel, kolom, migration, hak, controller, dan baris `Program.cs` baru | Diff |
| 3 | `F6`: laba rugi YTD periode terakhir tahun buku cocok dengan neraca saldo periode itu di luar `JT` | Tangkapan dua layar |
| 4 | `F4`: neraca seimbang dengan baris laba belum ditutup | Tangkapan layar |
| 5 | CSV keempat laporan terbuka rapi sebagai angka di Excel komputer rumah sakit (`F20`, `evidence/19` butir 14b) | Tangkapan Excel |
| 6 | Log pembacaan dan unduhan tanpa nominal (`F17`) | Kutipan log |
| 7 | Kedua butir menu terjangkau | Tangkapan sidebar |
| 8 | `npm run lint` nol galat pada berkas tersentuh; build backend dijalankan Rizki | Keluaran perintah |
| 9 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 30.7 Urutan pengiriman

Kartu backend dan frontend berpasangan, supaya uji cukup sekali dari layar.

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-0` | Backend: buku besar diperluas, ringkasan, pembantu CSV, CSV buku besar dan neraca saldo — lalu frontend Buku Besar dan tombol unduh Neraca Saldo | — |
| `FIN-1` | Backend: laba rugi dan neraca beserta CSV-nya — lalu frontend Laba Rugi, Neraca, dan menu | `FIN-0` (pembantu CSV, tautan ke Buku Besar) |
| `POST-SLICE` | Rasio, target pendapatan, laporan pajak, pusat laba | Bagian 30.3 |

### 30.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `C-05` | Jenis akun anak berbeda dari induk — **tertutup 25 November 2026 → `ACC-DEC-166`** (wajib sama, diwarisi); aturan cadangan tetap sebagai pengaman data lama | Tidak — aturan cadangan `ACC-DEC-146` butir 5 | Rizki + pemilik proses akuntansi |
| `U-01` | Isi ClickUp `z8m132yv7x`, `z8m132yv84` | Tidak | Rizki |


## 31. Amendment ACC-FIN-001 — Master COA: kode otomatis, jenis warisan, klasifikasi laporan *(25 November 2026, **`approved`** Rizki, `GATE-DESAIN-1125`)*

Dasar: `ACC-DEC-162`..`170`, `172`, `173` (`172`/`173` disahkan bersama `GATE-DESAIN-1125`); urutan
`ACC-DEC-171` butir 2; `02-backend-architecture.md` bagian 26; `03-frontend-architecture.md` bagian 16;
kontrak `ACC-API-0.18`, `ACC-VALIDATION-0.13`, `ACC-PERMISSION-0.9`; `erd/data-dictionary.md`
bagian 21; `flowcharts/07-master-coa.md`; `testing/acceptance-test-matrix.md` bagian 5.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri.
Alasannya: amendment ini berada di dalam kemampuan ACC-FIN-001 yang sudah dipetakan
(`finishing/01-capability-map-finishing.md`, `Extend`), seluruh keputusan bisnisnya `approved` Rizki
25 November 2026 dengan fakta source dan DB dev yang diambil ulang hari itu, kemampuannya master data
internal Accounting tanpa dampak billing atau keselamatan klinis, dan tidak ada open question
berpenanda `BLOCKING` selain izin migration (`OQ-167-1`, penanda `IMPLEMENTATION`). Arsitektur domain:
`DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 31.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Admin akuntansi membuka Tambah Akun atau Perbarui Akun; atau petugas membuka Neraca |
| **Titik akhir** | Akun tersimpan dengan kode yang disusun backend dan jenis yang sama dengan induknya; klasifikasi laporan setiap akun Aset dan Liabilitas yang bersaldo dapat dibaca, diwariskan, dan dilengkapi; neraca memberi tahu akun yang belum lengkap |
| **Bukan bagian amendment** | Rasio keuangan (008-04, memakai hasil amendment ini); penguncian grup per periode (ACC-FIN-002); impor bagan akun resmi; neraca terkelompok Lancar/Tidak Lancar (`OQ-173-1`) |

### 31.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-COA-1` | Kode akun otomatis berpola, final saat simpan, dengan pratinjau | `ACC-FIN-001` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Extend` |
| `MH-COA-2` | Jenis akun anak sama dengan induk dan diwarisi | `ACC-FIN-001` — `Extend` (kekurangan butir (a) di peta kemampuan) |
| `MH-COA-3` | Klasifikasi Lancar/Tidak Lancar dan sub-klasifikasi aset lancar di bagan akun, diwariskan dari leluhur | `ACC-FIN-001` + `ACC-FIN-008` rasio (`U-05` → `ACC-DEC-161` butir 10) — `Extend` |
| `MH-COA-4` | Peringatan klasifikasi belum lengkap di neraca dan saringan perbaikannya di bagan akun | `ACC-DEC-168` |

### 31.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Rasio keuangan | Slice 008-04 sesudah amendment ini (`ACC-DEC-171`) | — |
| Kunci grup COA per periode | ACC-FIN-002, belum dirancang; definisi grup sudah dikunci (`ACC-DEC-165`) | Kunci periode yang ada |
| Neraca terkelompok Lancar/Tidak Lancar | `OQ-173-1` | Neraca menurut hierarki bagan akun (`ACC-DEC-146`) |
| Layar impor bagan akun | Belum diputuskan | Skrip sekali jalan memanggil `POST` berkode (`ACC-DEC-170`, `172` butir 4) |
| Validasi `NormalBalance = 0` | Catatan impor 30 September 2026 | Pemeriksaan berkas impor sebelum dikirim |

### 31.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-050` | E-FIN-6 Master COA | Kode akun disusun backend saat simpan dengan pola `X-0000`/`X-N000`/`X-NNNN`/`.NN`; layar menampilkan pratinjau; dua penyimpanan bersamaan tidak bentrok; nomor penuh dan kode terlalu panjang ditolak | `MISSING / NEW` | `163`, `164`, `172` |
| `FR-FIN-051` | E-FIN-6 | Jenis akun anak diwarisi dan dikunci di layar; induk berjenis lain ditolak saat tambah maupun pindah induk | `MISSING / NEW` | `166` |
| `FR-FIN-052` | E-FIN-6 | Induk dipilih dari daftar, tingkat mengikuti induk, validasi hierarki lama; kode masih dapat diubah selama belum dipakai jurnal `Posted` | `EXISTING / REUSE` | `162`, `164` butir 2 |
| `FR-FIN-053` | E-FIN-6 | Kode historis tidak diubah; kode yang dikirim jalur impor dipertahankan; anak dari induk di luar pola berbentuk `{kode induk}.NN` | `EXTEND` | `170`, `172` |
| `FR-FIN-054` | E-FIN-6 | Klasifikasi Lancar/Tidak Lancar (Aset, Liabilitas) dan sub-klasifikasi aset lancar disimpan di akun, diwariskan dari leluhur terdekat, dapat ditimpa anak; terlihat di daftar, pohon, dan rincian beserta asal warisannya | `MISSING / NEW` | `167`, `173` |
| `FR-FIN-055` | E-FIN-6 | Perubahan klasifikasi berlaku untuk semua periode dan tercatat di log dengan nilai lama dan baru | `MISSING / NEW` | `169` |
| `FR-FIN-056` | E-FIN-6 | Akun belum lengkap tetap dapat dipakai jurnal; Bagan Akun dapat disaring "Belum lengkap" | `MISSING / NEW` | `168` |
| `FR-FIN-057` | E-FIN-3 Neraca | Neraca memberi peringatan akun bersaldo yang klasifikasinya belum lengkap, bertaut ke Bagan Akun tersaring; angka dan CSV tidak berubah | `EXTEND` | `168`, `173` butir 6 |
| `FR-FIN-058` | E-FIN-6 | Hak `ChartOfAccount : Read/Create/Update` yang ada ditegakkan backend pada endpoint baru dan yang diperluas | `EXISTING / REUSE` | `169` |

Nol epic berstatus `OPEN DECISION`. Definisi grup COA (`ACC-DEC-165`) tidak menjadi FR di sini; ia
mengikat desain ACC-FIN-002.

### 31.5 Skenario UAT

Skenario `F25`..`F41` dirinci per langkah di `testing/acceptance-test-matrix.md` bagian 5.

| Kelompok | Jalur berhasil | Jalur gagal |
|---|---|---|
| Kode otomatis | `F25`, `F26`, `F27`, `F28` | `F29` (akar kedua), `F30` (kode terlalu panjang) |
| Jenis warisan | `F31` (tanpa jenis) | `F31` (jenis berbeda), `F32` (pindah induk) |
| Klasifikasi | `F34`, `F37`, `F39` | `F35` (jenis/sub-klasifikasi tidak berlaku), `F36` (turunan kehilangan Lancar) |
| Neraca | `F38` | — (peringatan bukan galat) |
| Hak dan regresi | `F33`, `F41` | `F40` (tanpa hak) |

### 31.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | `GET next-code` berdiri; `GET /`, `/{id}`, `/tree`, `POST`, `PUT`, `GET /balance-sheet` diperluas persis `ACC-API-0.18` | Swagger |
| 2 | Migration hanya berisi dua kolom `AccChartOfAccount`, dibuat dan diterapkan Rizki | Diff migration; pemeriksaan model lawan snapshot |
| 3 | Nol tabel baru, nol hak baru, nol controller baru, nol baris `Program.cs` | Diff |
| 4 | `F28`: dua simpan serentak menghasilkan dua kode berurutan tanpa `409` | Keluaran skrip |
| 5 | `F38`: angka neraca identik sebelum dan sesudah klasifikasi diisi; peringatan berkurang | Tangkapan dua layar + JSON |
| 6 | `F39`: log klasifikasi berisi nilai lama dan baru | Kutipan log |
| 7 | Permintaan lama tanpa `classification` tidak mengubah klasifikasi | JSON sebelum/sesudah |
| 8 | `npm run lint` nol galat pada berkas tersentuh; build backend dijalankan Rizki | Keluaran perintah |
| 9 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 31.7 Urutan pengiriman

Kartu backend dan frontend berpasangan, supaya uji cukup sekali dari layar.

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-2` | Backend: kode otomatis, pratinjau, jenis warisan — lalu frontend Tambah Akun (pratinjau, jenis terkunci, usulan saldo normal) | FIN-1 selesai (sudah) |
| `FIN-3` | Backend: kolom klasifikasi, penghitung klasifikasi, `POST`/`PUT` berkelompok `classification`, respons dan saringan — lalu frontend form, rincian, daftar | `FIN-2` (berkas service yang sama); izin migration `OQ-167-1` (diberikan 25 November 2026) dan migration dibuat Rizki |
| `FIN-4` | Backend: peringatan di `GET /balance-sheet` — lalu frontend peringatan Neraca | `FIN-3` |
| `POST-AMENDMENT` | Rasio 008-04; ACC-FIN-002; neraca terkelompok | Bagian 31.3 |

### 31.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-172`, `173` | Pengesahan turunan desain kode otomatis dan klasifikasi | **Tertutup** — disahkan `GATE-DESAIN-1125` | Rizki |
| `OQ-167-1` | Izin migration kolom klasifikasi | **Tertutup** — diizinkan 25 November 2026; migration dibuat Rizki sendiri | Rizki |
| `OQ-173-1` | Neraca terkelompok Lancar/Tidak Lancar | Tidak | Rizki + pemilik proses akuntansi |
| `U-01` | Isi ClickUp ACC-FIN-001 belum dibaca | Tidak; bila berbeda, amendment ini diubah | Rizki |

---

## 32. Amendment ACC-FIN-008-04 — Rasio keuangan *(26 November 2026, **`approved`** Rizki, `GATE-DESAIN-1126`)*

Dasar: `ACC-DEC-161`, `167` butir 4, `169`, `174`..`183` (approved Rizki 26 November 2026), turunan
`184` (disahkan `GATE-DESAIN-1126`); `02-backend-architecture.md` bagian 27; `03-frontend-architecture.md` bagian 17;
kontrak `ACC-API-0.19`, `ACC-VALIDATION-0.14`, `ACC-PERMISSION-0.10`; `erd/data-dictionary.md`
bagian 22; `flowcharts/08-rasio-keuangan.md`; `testing/acceptance-test-matrix.md` bagian 6.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri.
Alasannya: kemampuan ini bagian ACC-FIN-008 yang sudah dipetakan (`finishing/01-capability-map-finishing.md`,
`Extend`; `U-05` ditutup `ACC-DEC-161`), seluruh keputusan bisnisnya `approved` Rizki 25–26 November
2026, kemampuannya laporan internal Accounting yang hanya membaca data Accounting sendiri tanpa dampak
billing atau keselamatan klinis, dan tidak ada open question berpenanda `BLOCKING`. Arsitektur domain:
`DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 32.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Petugas akuntansi membuka menu Rasio Keuangan dan memilih periode |
| **Titik akhir** | Delapan rasio tampil untuk kolom kini dan pembanding, masing-masing dengan rumus, pembilang, penyebut, dan status beserta alasannya; dapat diunduh sebagai CSV dan dicetak; pembukaan dan unduhan tercatat di log |
| **Bukan bagian amendment** | Target pendapatan (008-05); laporan pajak (008-06); ambang sehat/tidak sehat; rasio tambahan di luar delapan; neraca terkelompok (`OQ-173-1`); tren antar periode |

### 32.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-RAT-1` | Delapan rasio dihitung dari neraca dan laba rugi yang ada, kini dan pembanding | `ACC-FIN-008` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Extend`; `U-05` → `ACC-DEC-161` |
| `MH-RAT-2` | Rasio yang datanya tidak cukup atau tidak sah tidak pernah tampil sebagai angka; alasannya disebut | `ACC-DEC-161` butir 4–8, `175`, `177` |
| `MH-RAT-3` | Rincian rumus, pembilang, penyebut; unduh CSV, cetak, log | `ACC-DEC-181`, `182` |

### 32.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Ambang sehat/tidak sehat | `ACC-DEC-161` butir 9 | Pembaca menilai sendiri; layar menyatakan tidak ada ambang |
| Rasio lain (perputaran piutang, persediaan, dll.) | Di luar tahap pertama | — |
| Tautan pembilang/penyebut ke laporan | `ACC-DEC-181` | Menu Neraca dan Laba Rugi periode yang sama; angkanya cocok |
| Rasio per unit biaya | Neraca tidak per unit (`ACC-DEC-147`) | — |

### 32.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-059` | E-FIN-7 Rasio keuangan | Delapan rasio dengan rumus bagian 27.5 untuk kolom kini (akhir periode, laba YTD) dan pembanding (akhir tahun buku lalu, laba setahun penuh) | `MISSING / NEW` | `161`, `167`, `176`, `178`, `184` |
| `FR-FIN-060` | E-FIN-7 | ROA dan ROE memakai rata-rata posisi awal tahun buku dan akhir periode, tanpa disetahunkan; saldo awal tidak tersedia → tidak dapat dihitung | `MISSING / NEW` | `161` butir 3, `177` |
| `FR-FIN-061` | E-FIN-7 | Klasifikasi belum lengkap hanya menahan Current/Quick/Cash sesuai jenis celahnya, dengan akun penyebab disebut | `MISSING / NEW` | `168`, `175` |
| `FR-FIN-062` | E-FIN-7 | Status N/A (penyebut nol), Tidak sah (neraca tidak seimbang; NPM tetap), catatan ekuitas negatif; urutan status tetap | `MISSING / NEW` | `161` butir 5, 6, 8; `184` |
| `FR-FIN-063` | E-FIN-7 | Hasil dua desimal dalam kali atau persen; pembilang dan penyebut dalam rupiah cocok dengan Neraca/Laba Rugi | `MISSING / NEW` | `179`, `181` |
| `FR-FIN-064` | E-FIN-7 | Layar Rasio Keuangan di menu sesudah Neraca, dengan peringatan klasifikasi bertaut ke Bagan Akun tersaring | `MISSING / NEW` | `180`, `168` |
| `FR-FIN-065` | E-FIN-7 | CSV dari backend, Cetak, log `FinancialStatement.Ratio` dan `GeneralLedger.Export` tanpa nominal | `EXTEND` | `182` |
| `FR-FIN-066` | E-FIN-7 | Hak `GeneralLedger : Read` ditegakkan backend pada kedua endpoint | `EXISTING / REUSE` | `183` |

Nol epic berstatus `OPEN DECISION`.

### 32.5 Skenario UAT

Skenario `F42`..`F52` dirinci di `testing/acceptance-test-matrix.md` bagian 6.

| Kelompok | Jalur berhasil | Jalur gagal / tidak dihitung |
|---|---|---|
| Rumus dan kecocokan angka | `F42`, `F45`, `F46` | — |
| Status | `F43` (N/A) | `F44` (klasifikasi), `F47` (saldo awal), `F48` (tidak seimbang, simulasi) |
| Layar, unduhan, cetak, log | `F49`, `F50`, `F51` | `F52` (tanpa hak) |

### 32.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | `GET /general-ledger/financial-ratios` dan `/financial-ratios/export` berdiri persis `ACC-API-0.19` | Swagger, JSON |
| 2 | Nol tabel, nol kolom, nol migration, nol hak baru, nol controller baru, nol baris `Program.cs`; `GetBalanceSheetAsync`/`GetIncomeStatementAsync` tidak berubah | Diff |
| 3 | `F45`: pembilang/penyebut Debt to Asset dan Debt to Equity sama persis dengan total layar Neraca; Net Profit Margin dengan kolom YTD Laba Rugi | JSON + tangkapan |
| 4 | `F44`: akun penyebab klasifikasi disebut; Debt to Asset tetap dihitung | JSON |
| 5 | Jalur Dihitung untuk Current/Quick/Cash/ROA/ROE terbukti dengan data uji berizin, atau dicatat `SOURCE VERIFIED` + simulasi bila izin tidak diberikan | JSON atau laporan |
| 6 | `F51`: log tanpa nominal, jumlah status di teks pesan | Kutipan log |
| 7 | Menu Rasio Keuangan tepat sesudah Neraca | Tangkapan |
| 8 | `npm run lint` nol galat pada berkas tersentuh; build backend dijalankan Rizki | Keluaran perintah |
| 9 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 32.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-5` | Backend: dua endpoint rasio + CSV + log — lalu frontend: menu, layar, unduh, cetak | `FIN-4` selesai (sudah, 26 November 2026); gerbang desain amendment ini |
| `POST-AMENDMENT` | 008-05 target pendapatan (ACC-FIN-013); 008-06 pajak (`OQ-160-1`) | Bagian 32.3 dan `ACC-DEC-171` |

### 32.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-184` | Pengesahan turunan rumus dan status | **Tertutup** — disahkan `GATE-DESAIN-1126` | Rizki |
| Data uji jalur Dihitung | Izin membuat data uji (jurnal liabilitas lancar, klasifikasi sementara, tahun buku 2025) di DB dev | Tidak memblokir desain; ditanyakan saat uji | Rizki |
| `OQ-173-1` | Neraca terkelompok | Tidak | Rizki + pemilik proses akuntansi |

---

## 33. Amendment ACC-FIN-013 — Fondasi anggaran Accounting *(26 November 2026, **`approved`** Rizki 1 Desember 2026, `GATE-DESAIN-1201`)*

Dasar: `ACC-DEC-159`, `185`..`198` (approved), turunan `197`, `199` (disahkan `GATE-DESAIN-1201`); `02-backend-architecture.md`
bagian 28; `03-frontend-architecture.md` bagian 18; kontrak `ACC-API-0.20`, `ACC-VALIDATION-0.15`,
`ACC-PERMISSION-0.11`, `ACC-STATE-0.7`; `erd/data-dictionary.md` bagian 23; `flowcharts/09-anggaran.md`;
`testing/acceptance-test-matrix.md` bagian 7.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence`. Alasannya: kemampuan
ini ACC-FIN-013 yang sudah dipetakan (`Conflict` di peta kemampuan finishing, arah ditutup `ACC-DEC-159`),
seluruh keputusan bisnisnya `approved` Rizki 25–26 November 2026, datanya internal Accounting tanpa dampak
billing atau keselamatan klinis, dan tidak ada open question berpenanda `BLOCKING`. Arsitektur domain:
`DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 33.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Staf anggaran membuka menu Anggaran untuk tahun buku yang sudah dibangkitkan |
| **Titik akhir** | Satu versi anggaran pendapatan dan beban per badan hukum × tahun buku **Disetujui** oleh pengguna lain, dapat direvisi berversi tanpa mengubah bulan tertutup, dapat diunduh/diunggah CSV; target pendapatan resmi tersedia sebagai data untuk 008-05 |
| **Bukan bagian amendment** | Realisasi lawan target (008-05); CAPEX (014); OPEX rinci (015); konsolidasi (016); pengendalian jurnal (017); integrasi `PrcBudget` (`OQ-159-1`); target per unit (`OQ-159-2`); persetujuan bertingkat (ACC-FIN-004) |

### 33.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-BGT-1` | Versi anggaran per badan hukum × tahun buku dengan baris akun × unit biaya × bulan | ACC-FIN-013 di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Conflict` → `ACC-DEC-159` |
| `MH-BGT-2` | Pengisian lewat layar (sebar rata) dan CSV | `ACC-DEC-189`, `192` |
| `MH-BGT-3` | Ajukan, tarik, setujui (empat mata), tolak beralasan | `ACC-DEC-190` |
| `MH-BGT-4` | Revisi berversi dengan bulan tertutup terkunci | `ACC-DEC-191` |

### 33.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Laporan realisasi lawan target | 008-05 sesudah fondasi ini | Rincian anggaran menampilkan target per bulan; realisasi dibaca di Laba Rugi |
| Anggaran aset (CAPEX) | `ACC-DEC-187`; ACC-FIN-014 | Rencana kebutuhan Pengadaan yang ada |
| Peringatan/blokir lewat anggaran | ACC-FIN-017 | Tidak ada |
| Pemetaan `PrcBudget` | `OQ-159-1` | Dua anggaran berjalan terpisah |
| Persetujuan bertingkat | ACC-FIN-004 | Satu penyetuju berhak, empat mata |

### 33.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-067` | E-FIN-8 Anggaran | Buat versi 1 per badan hukum × tahun buku yang sudah dibangkitkan; satu dalam proses, satu Disetujui | `MISSING / NEW` | `185`, `190`, `197` butir 4, `199` butir 1 |
| `FR-FIN-068` | E-FIN-8 | Baris akun Pendapatan/Beban penerima transaksi aktif × unit biaya (wajib untuk Beban) × 12 bulan, nilai ≥ 0, tanpa kembar | `MISSING / NEW` | `187`, `188`, `194`, `197` butir 1–2 |
| `FR-FIN-069` | E-FIN-8 | Sebar rata tahunan ke 12 bulan, sisa pembulatan di Desember | `MISSING / NEW` | `189`, `197` butir 8 |
| `FR-FIN-070` | E-FIN-8 | Unduh templat/baris CSV dan unggah CSV pengganti seluruh baris, gagal utuh dengan daftar galat | `MISSING / NEW` | `192`, `199` butir 8 |
| `FR-FIN-071` | E-FIN-8 | Ajukan, tarik (pengaju), setujui/tolak (bukan pengaju, tolak beralasan), ajukan ulang dari Ditolak | `MISSING / NEW` | `190`, `199` butir 5 |
| `FR-FIN-072` | E-FIN-8 | Revisi = versi baru salinan baris; bulan berperiode bukan Terbuka tidak boleh berubah; persetujuan menjadikan versi lama Digantikan | `MISSING / NEW` | `191`, `197` butir 5, `199` butir 4, 6 |
| `FR-FIN-073` | E-FIN-8 | Hapus lunak hanya Draft/Ditolak | `MISSING / NEW` | `196` |
| `FR-FIN-074` | E-FIN-8 | Resource `Budget` Read/Create/Update/Approve/Delete ditegakkan backend; log aksi tulis tanpa nominal | `MISSING / NEW` | `193`, `197` butir 7 |
| `FR-FIN-075` | E-FIN-8 | Layar daftar, buat, rincian (aksi menurut status), ubah baris; butir menu Anggaran sesudah Rasio Keuangan | `MISSING / NEW` | `195` |

Nol epic berstatus `OPEN DECISION`.

### 33.5 Skenario UAT

Skenario `F53`..`F68` di `testing/acceptance-test-matrix.md` bagian 7.

| Kelompok | Jalur berhasil | Jalur gagal |
|---|---|---|
| Buat dan baris | `F53`, `F55`, `F57`, `F58` | `F53` (kedua kali), `F54`, `F56`, `F59` |
| Persetujuan | `F61`, `F62`, `F63` | `F60` (pengaju menyetujui), `F62` (tolak tanpa alasan) |
| Revisi | `F64`, `F66` | `F64` (revisi kedua), `F65` |
| Hapus dan hak | `F67` (Draft) | `F67` (Disetujui), `F68` |

### 33.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Tiga belas endpoint berdiri persis `ACC-API-0.20` | Swagger, JSON |
| 2 | Migration hanya berisi tiga tabel anggaran, dibuat dan diterapkan Rizki | Diff migration; pemeriksaan model lawan snapshot |
| 3 | Satu baris `Program.cs`; nol perubahan `ApplicationDbContext` dan tabel lama | Diff |
| 4 | Modul akses `ACCOUNTING_BUDGET` muncul di Akses Role dengan lima aksi | Tangkapan Akses Role |
| 5 | `F60`, `F63`, `F66`: empat mata, satu Disetujui, versi lama Digantikan | JSON |
| 6 | `F65`: bulan tertutup tidak dapat diubah | JSON |
| 7 | `F58`/`F59`: CSV pulang-pergi dan gagal utuh | Berkas + JSON |
| 8 | Log aksi tanpa nominal | Kutipan log |
| 9 | Layar `FE-B1`..`FE-B4` dan butir menu; `npm run lint` nol galat | Tangkapan + keluaran |
| 10 | Laporan task BE dan FE; status Implementation, Developer Verification, UAT dipisah | `task/report/` |

### 33.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-6` | Backend: entity + migration (Rizki) + buat/rincian/baris/CSV/hapus — lalu frontend daftar, buat, rincian, ubah baris | Gerbang desain ini; izin migration |
| `FIN-7` | Backend: ajukan/tarik/setujui/tolak/revisi + bulan terkunci — lalu frontend aksi rincian dan revisi | `FIN-6` |
| `POST-AMENDMENT` | 008-05 realisasi lawan target; 014–017 | Bagian 33.3 |

### 33.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-197`, `199` | Pengesahan turunan desain | **Tertutup** — disahkan `GATE-DESAIN-1201` | Rizki |
| Izin migration `AddAccountingBudget` | Rizki membuat dan menerapkan | **Tertutup** — diizinkan Rizki 1 Desember 2026 saat `plan-module-delivery` | Rizki |
| Data uji persetujuan | Versi Disetujui tidak dapat dihapus | Tidak memblokir desain; ditanyakan saat uji | Rizki |
| `OQ-159-1`, `OQ-159-2` | Integrasi `PrcBudget`; target per unit | Tidak | Rizki + owner Procurement / pemilik proses akuntansi |

---

## 34. Amendment ACC-FIN-008-05 — Analisis target pendapatan *(2 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1202`)*

Dasar: `ACC-DEC-159`, `199` butir 9, `200`..`209` (approved Rizki 2 Desember 2026), turunan `210` (disahkan `GATE-DESAIN-1202`);
`02-backend-architecture.md` bagian 29; `03-frontend-architecture.md` bagian 19; kontrak `ACC-API-0.21`,
`ACC-VALIDATION-0.16`, `ACC-PERMISSION-0.12`; `erd/data-dictionary.md` bagian 24;
`flowcharts/10-target-pendapatan.md`; `testing/acceptance-test-matrix.md` bagian 8.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya:
kemampuan ini bagian ACC-FIN-008 yang sudah dipetakan (`finishing/01-capability-map-finishing.md`; konflik
`C-02` ditutup `ACC-DEC-159`), fondasi datanya (ACC-FIN-013) sudah berdiri dan teruji 1 Desember 2026, seluruh
keputusan bisnisnya `approved` Rizki 2 Desember 2026, kemampuannya laporan internal Accounting yang hanya
membaca data Accounting sendiri tanpa dampak billing atau keselamatan klinis, dan tidak ada open question
berpenanda `BLOCKING`. Arsitektur domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 34.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Staf keuangan membuka menu Target Pendapatan dan memilih periode |
| **Titik akhir** | Target, realisasi, selisih, dan capaian setiap akun Pendapatan tampil untuk bulan terpilih dan sejak awal tahun, beserta target setahun dan sisanya; versi target disebut; tahun tanpa anggaran Disetujui tetap terbaca; dapat diunduh CSV dan dicetak; pembukaan dan unduhan tercatat di log |
| **Bukan bagian amendment** | Anggaran Beban lawan realisasi (ACC-FIN-015); per unit biaya (`OQ-159-2`); integrasi `PrcBudget` (`OQ-159-1`); perkiraan akhir tahun; pembanding tahun lalu; ambang capaian; endpoint target berlaku terpisah; kartu beranda; laporan pajak (008-06) |

### 34.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-TGT-1` | Target dari versi anggaran Disetujui lawan realisasi yang sama dengan Laba Rugi, per akun Pendapatan, bulan dan kumulatif | `ACC-FIN-008` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Extend`; `C-02` → `ACC-DEC-159`; fondasi ACC-FIN-013 |
| `MH-TGT-2` | Keadaan tanpa target dan akun tak dianggarkan tidak pernah tampil sebagai capaian palsu | `ACC-DEC-203`, `204`, `205` |
| `MH-TGT-3` | Hak ganda, CSV, cetak, log tanpa nominal | `ACC-DEC-206`, `208` |

### 34.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Anggaran Beban lawan realisasi | `ACC-DEC-200`; ACC-FIN-015 | Rincian anggaran Beban di layar Anggaran; realisasi di Laba Rugi |
| Target per unit biaya | `OQ-159-2` — pendapatan tanpa unit belum terpetakan | Laporan per akun |
| Ambang capaian berwarna | `ACC-DEC-205` — belum ada kebijakan tertulis | Pembaca menilai sendiri dari angka |
| Pembanding tahun lalu, perkiraan akhir tahun | Di luar scope `ACC-DEC-200` | Laba Rugi menampilkan pembanding tahun lalu |
| Endpoint target berlaku untuk modul lain | `ACC-DEC-209` | Endpoint laporan |

### 34.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-076` | E-FIN-9 Target pendapatan | Per akun Pendapatan: target, realisasi, selisih, capaian bulan terpilih dan kumulatif Januari s.d. bulan itu; target setahun dan sisa target | `MISSING / NEW` | `201`, `205` |
| `FR-FIN-077` | E-FIN-9 | Realisasi = aturan Laba Rugi (jurnal `Posted`, tanpa `JT`, bertanda); angka per akun dan total sama dengan Laba Rugi | `EXISTING / REUSE` | `202` |
| `FR-FIN-078` | E-FIN-9 | Hierarki COA gabungan target dan realisasi, akun nol disembunyikan, akun tak dianggarkan bertarget 0 dengan capaian "—", target per unit dijumlah ke akun, akun Beban tidak tampil | `MISSING / NEW` | `200`, `203`, `210` |
| `FR-FIN-079` | E-FIN-9 | Target hanya dari versi Disetujui yang berlaku, versinya disebut; tanpa versi Disetujui laporan tetap terbuka dengan catatan | `MISSING / NEW` | `204` |
| `FR-FIN-080` | E-FIN-9 | Capaian dua desimal, target ≤ 0 → "—"; tanpa ambang warna | `MISSING / NEW` | `205` |
| `FR-FIN-081` | E-FIN-9 | `GeneralLedger : Read` dan `Budget : Read` ditegakkan backend pada kedua endpoint | `EXTEND` | `206` |
| `FR-FIN-082` | E-FIN-9 | Layar Target Pendapatan di menu sesudah Anggaran; realisasi bertaut ke Buku Besar; catatan tanpa target bertaut ke Anggaran | `MISSING / NEW` | `207` |
| `FR-FIN-083` | E-FIN-9 | CSV dari backend, Cetak, log `FinancialStatement.RevenueTarget` dan `GeneralLedger.Export` tanpa nominal | `EXTEND` | `208` |

Nol epic berstatus `OPEN DECISION`.

### 34.5 Skenario UAT

Skenario `F69`..`F79` dirinci di `testing/acceptance-test-matrix.md` bagian 8.

| Kelompok | Jalur berhasil | Jalur gagal / tanpa target |
|---|---|---|
| Hitungan dan kecocokan angka | `F69`, `F70`, `F73` | `F71` (tak dianggarkan) |
| Versi dan susunan | `F73`, `F76` | `F72` (tanpa versi Disetujui) |
| Layar, unduhan, cetak, log | `F77`, `F78`, `F79` | `F74` (periode), `F75` (tanpa hak) |

### 34.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | `GET /general-ledger/revenue-targets` dan `/revenue-targets/export` berdiri persis `ACC-API-0.21` | Swagger, JSON |
| 2 | Nol tabel, nol kolom, nol migration, nol Resource/Action baru, nol controller baru, nol baris `Program.cs`; `GetIncomeStatementAsync`, `SusunBagian`, dan `Budget/**` tidak berubah | Diff |
| 3 | `F70`: realisasi setiap akun dan Total sama persis dengan Laba Rugi periode yang sama | JSON |
| 4 | `F72`, `F73`: tanpa versi Disetujui → catatan; versi Digantikan tidak pernah dipakai | JSON |
| 5 | `F75`: `403` untuk tiap hak yang kurang, atau lapis 2 `SOURCE VERIFIED` bila izin akun uji tidak diberikan | JSON atau laporan |
| 6 | `F79`: log tanpa nominal, versi dan periode di teks pesan | Kutipan log |
| 7 | Menu Target Pendapatan tepat sesudah Anggaran | Tangkapan |
| 8 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 9 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 34.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-8` | Backend: dua endpoint + CSV + log + hak ganda — lalu frontend: menu, layar, unduh, cetak, tautan Buku Besar | `FIN-7` selesai (sudah, 1 Desember 2026); gerbang desain amendment ini |
| `POST-AMENDMENT` | 008-06 pajak (`OQ-160-1`); ACC-FIN-014..017 | `ACC-DEC-171` |

### 34.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-210` | Pengesahan turunan desain (termasuk koreksi butir 1: `400`/`404`, bukan `422`) | **Tertutup** — disahkan `GATE-DESAIN-1202` | Rizki |
| Akun uji `F75` lapis 2 | Izin mengatur hak sementara akun ber-`GeneralLedger : Read` tanpa `Budget : Read` | Tidak memblokir desain; ditanyakan saat uji | Rizki |
| `OQ-159-1`, `OQ-159-2` | Pemetaan `PrcBudget`; target per unit | Tidak | Rizki + pihak terkait |


## 35. Amendment ACC-FIN-008-06 Cakupan A — Jenis Pajak di Bagan Akun dan Rekap Akun Pajak *(2 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1202B`)*

Dasar: `ACC-DEC-160`, `211`..`217`, `223` (approved Rizki 2 Desember 2026), turunan `224` (disahkan `GATE-DESAIN-1202B`);
`02-backend-architecture.md` bagian 30; `03-frontend-architecture.md` bagian 20; kontrak `ACC-API-0.22`,
`ACC-VALIDATION-0.17`, `ACC-PERMISSION-0.13`; `erd/data-dictionary.md` bagian 25;
`flowcharts/11-rekap-akun-pajak.md`; `testing/acceptance-test-matrix.md` bagian 9.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya:
kemampuan ini bagian ACC-FIN-008 yang sudah dipetakan (`finishing/01-capability-map-finishing.md`, `U-07` →
`ACC-DEC-160`), `OQ-160-1` bagian Cakupan A ditutup `ACC-DEC-212`..`217` (approved Rizki 2 Desember 2026),
kemampuannya penanda pada master Accounting dan laporan yang hanya membaca jurnal Accounting tanpa dampak
billing atau keselamatan klinis, dan tidak ada open question berpenanda `BLOCKING` untuk Cakupan A. Arsitektur
domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama. Cakupan B **tidak** dinilai siap: kontraknya
menunggu ratifikasi `OQ-218-1`.

### 35.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | PIC Pajak menandai akun pajak lewat form Tambah/Perbarui Akun |
| **Titik akhir** | Staf akuntansi membuka Rekap Akun Pajak untuk satu bulan, membaca saldo awal, debit, kredit, dan saldo akhir setiap akun bertanda yang berkelompok per jenis pajak, menelusuri ke Buku Besar, mengunduh CSV, mencetak; penandaan, pembukaan, dan unduhan tercatat di log |
| **Bukan bagian amendment** | Cakupan B — detail transaksi pajak, DPP, tarif, setoran, NTPN, bukti potong, rekonsiliasi dengan modul sumber (kartu `008-07` ⛔, `OQ-218-1`); SPT, e-Bupot, Coretax; menghitung pajak; kolom kumulatif dan pembanding; total keseluruhan; saringan Jenis Pajak di daftar Bagan Akun; kartu beranda |

### 35.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-TAX-1` | Penanda Jenis Pajak pada akun Aset/Liabilitas penerima transaksi, sembilan pilihan, tercatat di log | `ACC-FIN-008` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — laporan pajak `Extend`; `U-07` → `ACC-DEC-160`, `212`..`214` |
| `MH-TAX-2` | Rekap per bulan yang angkanya sama dengan Buku Besar, berkelompok jenis pajak, tidak pernah mengarang akun pajak | `ACC-DEC-215`, `224` |
| `MH-TAX-3` | Hak `GeneralLedger : Read`, CSV, cetak, log tanpa nominal, tidak disebut SPT | `ACC-DEC-216`, `217` |

### 35.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Transaksi pajak dan rekonsiliasi dengan modul sumber (Cakupan B) | `OQ-218-1` — kontrak menunggu ratifikasi Finance, Payroll, Billing, pemilik jasa dokter | Rekap saldo akun (amendment ini) + laporan masing-masing modul sumber |
| Status setor dan NTPN | `ACC-DEC-220` — milik Finance, belum dicatat | Debit akun utang pajak di rekap menunjukkan pengurangan tercatat, **bukan** bukti setor |
| Kolom kumulatif dan pembanding | `ACC-DEC-215` | Buka rekap per bulan; Buku Besar untuk rentang bebas |
| Saringan Jenis Pajak di daftar Bagan Akun | Tidak diputuskan | Rincian akun dan rekap |

### 35.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-084` | E-FIN-10 Rekap akun pajak | Isian Jenis Pajak (sembilan pilihan, kosong = bukan akun pajak) di Tambah/Perbarui Akun lewat kelompok `tax`; tidak dikirim = tidak berubah; tampil di Rincian Akun; perubahan tercatat log `ChartOfAccount.TaxType` lama → baru | `EXTEND` | `212`, `213`, `216`, `224` |
| `FR-FIN-085` | E-FIN-10 | Jenis Pajak hanya pada akun Aset/Liabilitas penerima transaksi, tanpa pewarisan; akun bertanda tidak dapat diberi turunan | `EXTEND` | `214`, `224` |
| `FR-FIN-086` | E-FIN-10 | Rekap satu bulan per akun bertanda: Saldo Awal, Debit, Kredit, Saldo Akhir dari jurnal `Posted`; debit dan kredit sama persis dengan Buku Besar; saldo bertanda menurut jenis akun seperti Neraca | `MISSING / NEW` (memakai jalur hitung Neraca Saldo yang ada) | `215`, `224` |
| `FR-FIN-087` | E-FIN-10 | Kelompok Jenis Pajak × jenis akun dengan subtotal; akun bertanda tampil walau nol kecuali nonaktif dan nol; tanpa akun bertanda → catatan; akun tanpa tanda tidak pernah tampil | `MISSING / NEW` | `212`, `215`, `224` |
| `FR-FIN-088` | E-FIN-10 | `GeneralLedger : Read` untuk rekap; `ChartOfAccount : Create`/`Update` untuk penandaan; tanpa Resource baru | `EXISTING / REUSE` | `216` |
| `FR-FIN-089` | E-FIN-10 | Layar Rekap Akun Pajak di menu sesudah Target Pendapatan; kode akun bertaut ke Buku Besar; catatan tanpa akun bertanda bertaut ke Bagan Akun; tidak disebut SPT | `MISSING / NEW` | `217`, `160` |
| `FR-FIN-090` | E-FIN-10 | CSV dari backend, Cetak, log `FinancialStatement.TaxAccountSummary` dan `GeneralLedger.Export` tanpa nominal | `EXTEND` | `217` |

Nol epic berstatus `OPEN DECISION`.

### 35.5 Skenario UAT

Skenario `F80`..`F93` dirinci di `testing/acceptance-test-matrix.md` bagian 9.

| Kelompok | Jalur berhasil | Jalur gagal / kosong |
|---|---|---|
| Penandaan akun | `F80`, `F81`, `F86` | `F82`, `F83`, `F84`, `F85` |
| Hitungan dan kecocokan angka | `F87`, `F88` | `F89` (tanpa akun bertanda), `F90` (periode) |
| Hak, layar, unduhan, log | `F92`, `F93` | `F91` (tanpa hak) |

### 35.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Kelompok `tax` di `POST`/`PUT`, field `taxType` di respons Bagan Akun, `GET /general-ledger/tax-account-summary` dan `/export` berdiri persis `ACC-API-0.22` | Swagger, JSON |
| 2 | Migration `AddChartOfAccountTaxType` hanya berisi satu kolom, dibuat dan diterapkan Rizki | Isi berkas migration, `__EFMigrationsHistory` |
| 3 | Nol tabel baru, nol Resource/Action baru, nol controller baru, nol baris `Program.cs`; Neraca Saldo, Buku Besar, dan laporan lain tidak berubah | Diff |
| 4 | `F82`..`F85`: setiap aturan isian menolak dengan kode dan pesan `ACC-VALIDATION-0.17` | JSON |
| 5 | `F87`: debit dan kredit setiap akun sama persis dengan Buku Besar; saldo sesuai aturan tanda | JSON, atau `SOURCE VERIFIED` bila izin data uji tidak diberikan |
| 6 | `F89`: tanpa akun bertanda → `200` dan catatan | JSON, tangkapan |
| 7 | `F93`: log tanpa nominal; perubahan Jenis Pajak tercatat lama → baru | Kutipan log |
| 8 | Menu Rekap Akun Pajak tepat sesudah Target Pendapatan; tidak ada judul "SPT" | Tangkapan |
| 9 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 10 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |
| 11 | ACC-FIN-008 berstatus "selesai kecuali 008-07 (menunggu lintas modul)", tidak selesai penuh | Roadmap, `MODULE-STATUS.md` |

### 35.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-9` | Backend: enum, kolom, migration (Rizki), aturan isian, log Bagan Akun → frontend: isian form dan rincian → backend: rekap + CSV + log → frontend: menu, layar rekap, unduh, cetak, tautan Buku Besar. Pembagian kartu ditetapkan `plan-module-delivery` | `FIN-8` selesai (sudah, 2 Desember 2026); gerbang desain amendment ini; izin migration |
| `POST-AMENDMENT` | `008-07` Cakupan B (`OQ-218-1`); ACC-FIN-014..017 | Ratifikasi `evidence/20`; `ACC-DEC-171` |

### 35.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-224` | Pengesahan turunan desain — terutama butir 2 (subtotal per Jenis Pajak × jenis akun, merinci "subtotal per jenis" `215`) dan butir 4 (akun bertanda tidak boleh menjadi induk) | **Tertutup** — disahkan `GATE-DESAIN-1202B` | Rizki |
| Izin migration `AddChartOfAccountTaxType` | Rizki membuat dan menerapkan sendiri | **Tertutup** — izin diberikan Rizki 2 Desember 2026 (pertanyaan pilihan saat `plan-module-delivery`) | Rizki |
| Izin data uji | Akun uji bertanda dan satu jurnal `Posted` di DB dev | Tidak memblokir desain; ditanyakan saat uji | Rizki |
| `OQ-218-1` | Ratifikasi kontrak Cakupan B | Tidak untuk amendment ini; memblokir `008-07` | Yasmin, owner Payroll, owner Billing, pemilik jasa dokter |

## 36. Amendment ACC-FIN-002 — Kunci/Buka Grup COA per Periode *(2 Desember 2026, **`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203`)*

Dasar: `ACC-DEC-165`, `225`..`234` (approved Rizki 2 Desember 2026), turunan `235` (disahkan `GATE-DESAIN-1203`);
`02-backend-architecture.md` bagian 31; `03-frontend-architecture.md` bagian 21; kontrak `ACC-API-0.23`,
`ACC-VALIDATION-0.18`, `ACC-PERMISSION-0.14`, `ACC-STATE-0.8`; `erd/data-dictionary.md` bagian 26;
`flowcharts/12-kunci-grup-coa.md`; `testing/acceptance-test-matrix.md` bagian 10.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya:
kemampuan ini sudah dipetakan (`finishing/01-capability-map-finishing.md` baris ACC-FIN-002, `Missing`; dicek ulang
di source `2f68ce14` dan masih berlaku), definisi grup sudah dikunci `ACC-DEC-165` (`C-03`), seluruh aturan bisnisnya
ditutup `ACC-DEC-225`..`234` (approved Rizki 2 Desember 2026), kemampuannya kendali internal pembukuan Accounting
tanpa dampak billing atau keselamatan klinis, dan tidak ada open question berpenanda `BLOCKING`. Arsitektur
domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 36.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Accounting Manager membuka halaman Kunci Grup Akun sebuah periode dari menu Tindakan di layar Periode Akuntansi |
| **Titik akhir** | Grup terkunci untuk bulan itu menolak setiap jurnal yang menyentuh turunannya — dari staf, template berulang, pembalikan, maupun kejadian modul lain — kecuali jurnal penutup tahun; kunci dapat dibuka dengan alasan; setiap kunci dan buka tercatat di riwayat layar dan di log |
| **Bukan bagian amendment** | Kunci otomatis terjadwal; kunci akun penerima transaksi tunggal; kunci "sampai dengan" atau multi-bulan; matriks setahun; lencana kunci di Bagan Akun; peringatan di form jurnal sebelum Ajukan; persetujuan empat mata untuk membuka; penutupan subledger modul lain; perubahan pada kunci periode yang ada |

### 36.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-LCK-1` | Mengunci dan membuka grup akun per bulan, dengan riwayat dan log | `ACC-FIN-002` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Missing`; `ACC-DEC-165`, `226`, `227`, `233` |
| `MH-LCK-2` | Penjaga di setiap jalur pengesahan jurnal, termasuk kejadian modul lain, tanpa pengecualian kecuali `JT` | `ACC-DEC-228`..`230` |
| `MH-LCK-3` | Kunci tidak dapat dilangkahi: kunci bertumpuk, pohon terkini dengan larangan pindah keluar, kunci dan pengesahan bersamaan tidak meloloskan jurnal | `ACC-DEC-231`, `232`, `235` butir 7 |
| `MH-LCK-4` | Halaman per periode dengan peringatan jurnal dalam proses dan hak periode yang ada | `ACC-DEC-229` butir 4, `233`, `234` |

### 36.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Kunci otomatis terjadwal | `ACC-DEC-225` | Manager mengunci manual tiap bulan |
| Kunci per rekening (akun tunggal) | `ACC-DEC-227` | Beri rekening grup sendiri di Bagan Akun, atau kunci grup sesudah seluruh isinya selesai |
| Kunci beberapa bulan sekaligus | `ACC-DEC-234` butir 4 | Kunci dari halaman tiap periode |
| Tanda kunci di Bagan Akun dan form jurnal | Di luar scope pass | Pesan penolakan saat Ajukan menyebut grup dan bulan; halaman Kunci Grup Akun |

### 36.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-091` | E-FIN-11 Kunci grup COA | Kunci satu akun grup untuk satu periode dengan catatan opsional; akun penerima transaksi `400`; kunci ganda `409`; periode `Closed` `409`; grup nonaktif boleh | `MISSING / NEW` | `226`, `227`, `233`, `235` |
| `FR-FIN-092` | E-FIN-11 | Buka kunci dengan alasan wajib; riwayat Dikunci/Dibuka tidak pernah diubah; log `AccountingPeriod.LockAccountGroup`/`UnlockAccountGroup` berisi grup, periode, catatan/alasan di teks pesan | `MISSING / NEW` | `233`, `235` |
| `FR-FIN-093` | E-FIN-11 | Syarat 10 jurnal: baris pada turunan grup terkunci di periode jurnal ditolak `422` saat Ajukan, Sahkan, sah dari kejadian, dan Balik; `JT` lolos; Simpan Draft dan Setujui tidak diperiksa; jurnal Disetujui tertahan | `EXTEND` | `228`, `229`, `235` |
| `FR-FIN-094` | E-FIN-11 | Kejadian modul lain yang tertolak syarat 10 menjadi `Gagal` tanpa pergeseran tanggal; Coba Ulang sesudah buka menghasilkan `Terjurnal` pada tanggal aslinya | `EXTEND` | `230` |
| `FR-FIN-095` | E-FIN-11 | Akun terkunci bila leluhur mana pun terkunci; kunci induk dan anak berdiri sendiri; status "terkunci oleh grup leluhur" tampil; pesan buka menyebut leluhur yang masih mengunci | `MISSING / NEW` | `231` |
| `FR-FIN-096` | E-FIN-11 | Penjaga membaca pohon terkini; memindah induk akun keluar dari grup terkunci (periode belum `Closed`) ditolak `409`; akun baru dan akun yang dipindah masuk ikut terkunci | `EXTEND` | `232` |
| `FR-FIN-097` | E-FIN-11 | Peringatan jumlah dan contoh jurnal dalam proses (Draft, Diajukan, Disetujui, Ditolak) sebelum mengunci; tidak menghalangi | `MISSING / NEW` | `229`, `235` |
| `FR-FIN-098` | E-FIN-11 | Hak `AccountingPeriod : Read`/`Close`/`Reopen` yang ada; nol Resource/Action baru | `EXISTING / REUSE` | `233` |
| `FR-FIN-099` | E-FIN-11 | Halaman `/corporate/accounting/periods/[slug]/account-group-locks` dari menu Tindakan baris periode, semua status; pohon grup, status, kunci/buka, riwayat; hanya-baca pada periode `Closed`; tanpa menu baru | `MISSING / NEW` | `234` |
| `FR-FIN-100` | E-FIN-11 | Kunci dan Sahkan bersamaan: tidak ada jurnal sah sesudah kunci tersimpan | `MISSING / NEW` | `235` butir 7 |

Nol epic berstatus `OPEN DECISION`.

### 36.5 Skenario UAT

Skenario `F94`..`F110` dirinci di `testing/acceptance-test-matrix.md` bagian 10.

| Kelompok | Jalur berhasil | Jalur gagal / tertahan |
|---|---|---|
| Kunci dan buka | `F94`, `F95`, `F107` | `F96`, `F97`, `F108` |
| Akibat pada jurnal dan kejadian | `F101` (`JT` lolos), `F99` sesudah buka, `F102` sesudah buka | `F98`, `F99`, `F100`, `F102` |
| Kunci tidak dapat dilangkahi | `F103`, `F104` | `F105`, `F110` |
| Peringatan dan layar | `F106`, `F109` | `F109` (periode `Closed`, tanpa hak) |

### 36.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Lima endpoint berdiri persis `ACC-API-0.23` dengan hak `AccountingPeriod` yang ada | Swagger, JSON |
| 2 | Migration `AddAccountGroupLock` hanya berisi dua `CreateTable` dan index-nya, dibuat dan diterapkan Rizki | Isi berkas migration, `__EFMigrationsHistory` |
| 3 | Nol Resource/Action baru, nol controller baru, nol baris `Program.cs`, nol `DbSet` baru; `AccAccountingEventService` tidak disunting | Diff |
| 4 | `F98`: Ajukan ditolak `422` dengan bunyi `VAL-LCK-11`; draft tetap tersimpan; tanggal di luar periode terkunci lolos | JSON |
| 5 | `F103`/`F105`: kunci bertumpuk dan larangan pindah keluar sesuai | JSON |
| 6 | `F107`: alasan wajib; riwayat dan log memuat alasan | JSON, kutipan log |
| 7 | `F108`: `403` tanpa hak | JSON |
| 8 | `F109`: butir Tindakan, halaman, dialog peringatan, dialog alasan, hanya-baca pada `Closed` | Tangkapan |
| 9 | Regresi: tanpa kunci, jalur jurnal, kejadian, jurnal berulang, tutup tahun, dan Bagan Akun tidak berubah | JSON regresi |
| 10 | `F99`–`F102`, `F110` diuji atau berstatus `SOURCE VERIFIED` dengan rujukan baris source | Laporan task |
| 11 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 12 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 36.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-10` | Backend: model, konfigurasi, migration (Rizki), kunci/buka/baca + log → backend: syarat 10 di jalur jurnal + kunci bersama + pindah induk → frontend: butir Tindakan, halaman Kunci Grup Akun, dialog, riwayat. Pembagian kartu ditetapkan `plan-module-delivery` | `FIN-9` selesai (sudah, 2 Desember 2026); `GATE-DESAIN-1203` (3 Desember 2026); izin migration (diberikan 3 Desember 2026) |
| `POST-AMENDMENT` | Kunci otomatis terjadwal; kunci akun tunggal; tanda kunci di Bagan Akun dan form jurnal — bila kelak diputuskan | Keputusan baru |

### 36.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `ACC-DEC-235` | Pengesahan turunan teknis — terutama butir 7 (kunci bersamaan memakai kunci advisory bersama/eksklusif per badan hukum dan transaksi baru di `PostAsync`), butir 10 (jurnal Ditolak ikut dihitung peringatan), dan butir 3 (kunci tetap berlaku sesudah periode dibuka kembali) | **Tertutup** — disahkan `GATE-DESAIN-1203` | Rizki |
| Izin migration `AddAccountGroupLock` | Rizki membuat dan menerapkan sendiri | **Tertutup** — izin diberikan Rizki 3 Desember 2026 (pertanyaan pilihan saat `plan-module-delivery`) | Rizki |
| Izin data uji | Kunci dan riwayat permanen di DB dev (periode 2031-01, grup uji 1-5000), Draft uji, jurnal `Posted` uji | Tidak memblokir desain; ditanyakan saat uji | Rizki |

## 37. Amendment ACC-FIN-003 — Pusat Biaya/Pusat Laba dan Alokasi Biaya *(3 Desember 2026, **`approved`** Rizki 3 Desember 2026, `GATE-DESAIN-1203B`)*

Dasar: `ACC-DEC-236`..`254` (approved Rizki 3 Desember 2026), turunan `255`, `256` (disahkan `GATE-DESAIN-1203B`);
`02-backend-architecture.md` bagian 32; `03-frontend-architecture.md` bagian 22; kontrak `ACC-API-0.24`,
`ACC-VALIDATION-0.19`, `ACC-PERMISSION-0.15`, `ACC-STATE-0.9`; `erd/data-dictionary.md` bagian 27;
`flowcharts/13-alokasi-biaya.md`; `testing/acceptance-test-matrix.md` bagian 11.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya: kemampuan
ini sudah dipetakan (`finishing/01-capability-map-finishing.md` baris ACC-FIN-003, `Missing`; dicek ulang di source
`cf0882ac` 3 Desember 2026 dan masih berlaku, dengan satu fakta tambahan tentang unit pada jurnal kejadian); seluruh
aturan bisnisnya — termasuk dasar alokasi yang oleh peta kemampuan ditandai "wajib diputuskan pemilik proses" —
ditutup `ACC-DEC-236`..`254` oleh pemilik proses; kemampuannya pelaporan manajemen dan pembebanan internal di dalam
pembukuan Accounting, tanpa dampak billing, tarif, klaim, atau keselamatan klinis; dan tidak ada open question
berpenanda `BLOCKING` di luar pengesahan turunan teknis. Arsitektur domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan
alasan yang sama; master unit biaya milik HR hanya dibaca.

### 37.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Pengelola alokasi membuka menu Alokasi Biaya, menyiapkan akun alokasi, klasifikasi unit, peta akun pendapatan, dan aturan alokasi |
| **Titik akhir** | Biaya unit penunjang satu bulan terbagi ke pusat laba lewat satu jurnal alokasi yang disetujui orang kedua dan disahkan; laporan Laba Rugi per Unit menampilkan pendapatan, beban langsung, alokasi, dan laba sebelum/sesudah alokasi per unit dengan total yang sama dengan Laba Rugi; alokasi dapat diulang lewat pembalikan bila bebannya berubah; daftar periksa penutupan memperingatkan alokasi yang belum dijalankan atau usang |
| **Bukan bagian amendment** | Pengelolaan unit biaya (HR); unit per kejadian dari modul sumber; anggaran dan target per unit; penyusutan per unit; metode bertingkat dan distribusi ganda; angka statistik wajib per periode atau tarikan otomatis; aturan per akun beban; pembanding tahun lalu di laporan per unit; riwayat klasifikasi berlaku-mulai; impor CSV aturan |

### 37.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-ALC-1` | Pusat laba sebagai klasifikasi unit di Accounting dan atribusi pendapatan lewat peta akun | `ACC-FIN-003` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Missing` ("konsep pusat laba"); `ACC-DEC-238`..`240`, `251`, `252` |
| `MH-ALC-2` | Aturan alokasi metode langsung dengan angka dasar per tujuan, dan dua akun alokasi khusus | `ACC-FIN-003` ("aturan alokasi"); `ACC-DEC-241`..`244`, `254` |
| `MH-ALC-3` | Simulasi, jurnal alokasi `JA` lewat alur jurnal yang ada, dan Alokasi Ulang | `ACC-FIN-003` ("simulasi, jurnal alokasi"); `ACC-DEC-245`..`247` |
| `MH-ALC-4` | Laporan Laba Rugi per Unit beserta rincian per akun | `ACC-FIN-003` ("laporan per unit"); `ACC-DEC-250`, `253` |
| `MH-ALC-5` | Hak `CostAllocation` dan peringatan daftar periksa penutupan | `ACC-DEC-248`, `249` |

### 37.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Unit per kejadian dari Billing/Finance/Farmasi | `ACC-DEC-236` butir b | Peta akun pendapatan → pusat laba (`ACC-DEC-239`, `240`) |
| Metode bertingkat / distribusi ganda | `ACC-DEC-241` | Metode langsung; layanan antarpenunjang diabaikan |
| Angka statistik bulanan wajib, tarikan otomatis | `ACC-DEC-242`, `236` butir e | Angka per tujuan disunting sebelum alokasi bila berubah |
| Anggaran dan target per unit | ACC-FIN-013, `OQ-159-2` | Laporan per unit realisasi saja |
| Penyusutan per unit | ACC-FIN-023 (`OQ-236-1`) | Penyusutan tercatat di unit aturan posting; ikut kolam bila unit itu Unit Penunjang |
| Pembanding tahun lalu di laporan per unit | `ACC-DEC-255` butir 13 | Laporan per unit per bulan; Laba Rugi tetap punya pembanding |

### 37.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-101` | E-FIN-12 Alokasi biaya | Klasifikasi unit biaya Pusat Laba/Unit Penunjang/kosong di tabel Accounting; penjaga perubahan peran yang dipakai aturan atau peta; log lama → baru | `MISSING / NEW` | `238`, `251`, `252`, `255` |
| `FR-FIN-102` | E-FIN-12 | Peta akun Pendapatan (grup atau penerima transaksi) → Pusat Laba, diwarisi turunan, peta terdekat menang; log lama → baru | `MISSING / NEW` | `239`, `252`, `255` |
| `FR-FIN-103` | E-FIN-12 | Aturan per Unit Penunjang: satuan, tujuan Pusat Laba, angka dasar; satu aturan per unit; aktif/nonaktif; hapus; ganti seluruh tujuan; log angka lama → baru | `MISSING / NEW` | `241`..`243`, `255` |
| `FR-FIN-104` | E-FIN-12 | Dua akun alokasi khusus per badan hukum; terkunci sesudah dipakai `JA` | `MISSING / NEW` | `244`, `255` |
| `FR-FIN-105` | E-FIN-12 | Simulasi satu periode: kolam dari beban Posted, porsi, nominal dengan aturan pembulatan, aturan dilewati/tidak sah, unit belum diklasifikasi, keadaan alokasi; tidak disimpan | `MISSING / NEW` | `243`, `246`, `251`, `255` |
| `FR-FIN-106` | E-FIN-12 | Buat Jurnal Alokasi: satu `JA` Menunggu Persetujuan per badan hukum × periode, tanggal akhir periode, 1 kredit + n debit per aturan, jejak angka tersimpan; satu alokasi hidup | `MISSING / NEW` | `244`, `246`, `255` |
| `FR-FIN-107` | E-FIN-12 | `JA` melewati syarat jurnal 1–11 saat lahir; disetujui/disahkan lewat layar Jurnal (empat mata); tidak dapat disunting; `JA` Ditolak tidak dapat diajukan ulang tetapi boleh dihapus | `EXTEND` | `246`, `247` |
| `FR-FIN-108` | E-FIN-12 | Alokasi Ulang beralasan: `JB` pembalik lewat `ReverseAsync` yang ada; alokasi lama Digantikan sesudah `JB` sah; status alokasi diturunkan dari jurnal | `MISSING / NEW` + `EXISTING / REUSE` | `247`, `255` |
| `FR-FIN-109` | E-FIN-12 | Jenis jurnal `JA` lewat seeder; periode `Open` dan `SoftClosed` menerima `JA` | `EXTEND` | `245` |
| `FR-FIN-110` | E-FIN-12 | Syarat 11: akun alokasi hanya di `JA`, `JT`, dan pembalikan penuhnya; diperiksa Ajukan, Sahkan, sah dari kejadian, penyesuaian | `EXTEND` | `254` |
| `FR-FIN-111` | E-FIN-12 | Jenis `JA` ditolak untuk jurnal manual dan template; akun alokasi ditolak di aturan posting | `EXTEND` | `254`, `256` |
| `FR-FIN-112` | E-FIN-12 | Daftar periksa penutupan: peringatan `ALLOCATION_NOT_RUN` dan `ALLOCATION_STALE`, tidak menahan | `EXTEND` | `248` |
| `FR-FIN-113` | E-FIN-12 | Laporan Laba Rugi per Unit: kelompok, lima kolom, subtotal, total = Laba Rugi, catatan | `MISSING / NEW` | `240`, `250`..`252` |
| `FR-FIN-114` | E-FIN-12 | Rincian satu baris laporan per akun, sebelum dan sesudah alokasi | `MISSING / NEW` | `250` |
| `FR-FIN-115` | E-FIN-12 | CSV ringkasan, cetak, log baca/unduh tanpa rupiah | `MISSING / NEW` | `255` butir 13 |
| `FR-FIN-116` | E-FIN-12 | Resource `CostAllocation` (`Read`, `Update`, `Generate`); laporan `GeneralLedger : Read` | `MISSING / NEW` | `249` |
| `FR-FIN-117` | E-FIN-12 | Menu Laba Rugi per Unit sesudah Laba Rugi dan Alokasi Biaya sesudah Rekap Akun Pajak; layar `FE-A1`..`A5`, `FE-U1`..`U2` | `MISSING / NEW` | `253` |
| `FR-FIN-118` | E-FIN-12 | Buku besar menandai jurnal `JA` sebagai asal "Alokasi Biaya" | `EXTEND` | `255` |
| `FR-FIN-119` | E-FIN-12 | Buat Jurnal Alokasi bersamaan tidak menghasilkan dua alokasi hidup | `MISSING / NEW` | `255` butir 10 |

Nol epic berstatus `OPEN DECISION`.

### 37.5 Skenario UAT

Skenario `F111`..`F135` dirinci di `testing/acceptance-test-matrix.md` bagian 11.

| Kelompok | Jalur berhasil | Jalur gagal / tertahan |
|---|---|---|
| Pengaturan | `F111`, `F113`, `F114`, `F115`, `F116` | `F111` (nilai salah), `F112`, `F113` (akun/unit salah), `F114` (aturan salah), `F116` (akun terpakai) |
| Simulasi dan jurnal alokasi | `F117`, `F118`, `F125` | `F119`, `F120` |
| Koreksi | `F121` | `F122` |
| Penjaga jurnal | `F123` (pembalikan penuh lolos), `F135` (`JT`) | `F123`, `F124` |
| Daftar periksa | `F126` | `F126` (usang) |
| Laporan | `F127`, `F128`, `F129`, `F131` | `F127`/`F128` (periode dan baris salah) |
| Hak dan layar | `F132`, `F133`, `F134` | `F130`, `F132`/`F134` (tanpa hak) |

### 37.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | 17 endpoint `CostAllocation` dan 3 endpoint laporan berdiri persis `ACC-API-0.24` dengan hak `ACC-PERMISSION-0.15` | Swagger, JSON |
| 2 | Migration `AddCostAllocation` hanya berisi tujuh `CreateTable` beserta index-nya, dibuat dan diterapkan Rizki | Isi berkas migration, `__EFMigrationsHistory` |
| 3 | Satu baris `Program.cs`, nol `DbSet` baru, nol kolom baru di tabel lama, `MstCostCenter` tidak disunting, `AccAccountingEventService` tidak disunting | Diff |
| 4 | `F117`/`F118`: kolam dari jurnal Posted saja, pembulatan, `JA` seimbang dan lahir Menunggu Persetujuan, jejak sama dengan simulasi, empat mata | JSON |
| 5 | `F119`/`F120`: alokasi kedua `409`, aturan tidak sah dan tanpa kolam `422`, `JA` tidak dapat disunting dan diajukan ulang, `JA` Ditolak dapat dihapus | JSON |
| 6 | `F121`: Alokasi Ulang lewat `JB`, status Pembalikan Diproses → Digantikan, alokasi baru dari kolam terkini | JSON, kutipan log |
| 7 | `F123`/`F124`: syarat 11 dan penolakan jenis `JA` | JSON |
| 8 | `F126`: dua peringatan daftar periksa, tidak menahan | JSON |
| 9 | `F127`/`F128`: total laporan per unit = laba bersih Laba Rugi; total Alokasi = 0; peta menang atas unit di baris | JSON |
| 10 | `F130`: `403` per hak | JSON |
| 11 | `F132`..`F134`: layar sesuai skema bagian 22, termasuk keadaan tanpa hak | Tangkapan |
| 12 | Regresi bagian 11: tanpa pengaturan, jalur jurnal, kejadian, jurnal berulang, tutup tahun, aturan posting, daftar periksa, dan laporan lama tidak berubah | JSON regresi |
| 13 | `F119` (periode `Closed`) dan `F135` diuji atau berstatus `SOURCE VERIFIED` dengan rujukan baris source | Laporan task |
| 14 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 15 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 37.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-11` | Backend: model, konfigurasi, migration (Rizki), seeder `JA`, pengaturan (klasifikasi, peta, aturan, akun) + log → backend: simulasi, Buat Jurnal Alokasi, riwayat, Alokasi Ulang, perlakuan `JA` dan syarat 11 di jalur jurnal, aturan periode, daftar periksa, asal buku besar → backend: laporan per unit + CSV → frontend: Alokasi Biaya (pengaturan + proses + riwayat + rincian) → frontend: Laba Rugi per Unit. Pembagian kartu dan pasangan BE/FE ditetapkan `plan-module-delivery` | `FIN-10` selesai (development, 3 Desember 2026); `GATE-DESAIN-1203B` (3 Desember 2026); izin migration (diberikan 3 Desember 2026). Kartu: `BE-ACC-FIN-003-01`..`04`, `FE-ACC-FIN-003-01`..`03` (roadmap finishing revisi 8) |
| `POST-AMENDMENT` | Unit per kejadian dari modul sumber; metode bertingkat; pembanding tahun lalu; anggaran/target per unit; penyusutan per unit — bila kelak diputuskan | Keputusan baru |

### 37.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `OQ-255-1` | Pengesahan `ACC-DEC-255` dan `256` — terutama pengecualian `JT` (`254` butir 4), urutan dua langkah Alokasi Ulang (`255` butir 9), akun alokasi wajib akun baru yang belum pernah dipakai (`255` butir 17), satu baris `Program.cs` (`256`), dan koreksi bunyi `245` butir 1 (jenis `JA` global) | **Tertutup** — `GATE-DESAIN-1203B`, 3 Desember 2026 | Rizki |
| Izin migration `AddCostAllocation` | Rizki membuat dan menerapkan sendiri | **Tertutup** — izin diberikan Rizki 3 Desember 2026 (pertanyaan pilihan saat `plan-module-delivery`) | Rizki |
| `OQ-239-1` | Apakah bagan akun memisah pendapatan per layanan | Tidak — kesiapan uji dan cutover | Rizki |
| Izin data uji | Akun Beban uji baru, klasifikasi, aturan, jurnal beban uji Posted, jurnal `JA`/`JB` Sah permanen di 2031-01 dan periode `SoftClosed`, seed `JA` | Tidak memblokir desain; ditanyakan saat uji | Rizki |


## 38. Amendment ACC-FIN-008-07 Cakupan B — Transaksi dan Rekonsiliasi Pajak *(7 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1207`)*

Dasar: `ACC-DEC-160`, `218`..`221` (diratifikasi lintas modul, `268`), `257`..`272` (approved Rizki 7 Desember 2026),
turunan `273` (`draft`); `02-backend-architecture.md` bagian 33; `03-frontend-architecture.md` bagian 23; kontrak
`ACC-API-0.25`, `ACC-VALIDATION-0.20`, `ACC-PERMISSION-0.16`, `ACC-XMOD-0.8`; `erd/data-dictionary.md` bagian 28;
`flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md`; `testing/acceptance-test-matrix.md` bagian 12.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya: kemampuan ini
bagian ACC-FIN-008 yang sudah dipetakan (`U-07` → `ACC-DEC-160`); blocker `OQ-218-1` tertutup lewat ratifikasi
`finance-management/evidence/25` (`ACC-DEC-268`), termasuk `C-01` dan ketetapan PIC Pajak; keputusan sisa dijawab
`grill-me` 7 Desember 2026 (`257`..`268`) dan pertanyaan desain (`269`..`272`). Laporan hanya membaca data milik modul
sumber dan buku besar Accounting, tanpa dampak tagihan pasien maupun keselamatan klinis. Arsitektur domain:
`DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama. Satu syarat lintas modul tersisa memblokir **implementasi**, bukan
desain: persetujuan lampiran format oleh Finance (`OQ-266-1`). *10 Desember 2026:* syarat itu terpenuhi — Finance
menyetujui lampiran seluruhnya (`finance-management/evidence/26`, `ACC-DEC-307`); status setor diselaraskan dengan rumus
Finance (`ACC-DEC-311`).

### 38.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Admin mencentang `GeneralLedger : ReadTaxTransaction`; staf pajak membuka menu Transaksi & Rekonsiliasi Pajak dan memilih bulan |
| **Titik akhir** | Staf membaca ketersediaan tiap modul sumber, sebelas baris pembanding jenis × sisi dengan statusnya, setoran masa, daftar transaksi bersaring dengan keadaan tautan dan status setor, daftar baris jurnal tanpa sumber; mengunduh dua CSV; mencetak; seluruh pembacaan tercatat di log tanpa rupiah dan nama |
| **Bukan bagian amendment** | Implementasi antarmuka di Finance, Payroll, Billing (task modul masing-masing); register setoran, jenis potongan baru, impor bukti potong; kode kejadian baru dan aturan posting-nya (G2); jurnal koreksi otomatis; menghitung pajak; SPT, e-Bupot, Coretax; potongan bukan pajak pada pembayaran (`OQ-263-1`) |

### 38.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-TXR-1` | Transaksi pajak dari Finance, Payroll, Billing terbaca dalam satu layar tanpa salinan di Accounting; modul yang belum siap tampil "tidak tersedia", bukan nol | `ACC-FIN-008` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — laporan pajak `Extend`; `ACC-DEC-218`, `265` |
| `MH-TXR-2` | Rekonsiliasi per jenis pajak × sisi dengan buku besar, cocok hanya Rp 0, dengan dua daftar telusur | `ACC-DEC-221`, `262`, `270`, `273` |
| `MH-TXR-3` | Status setor dari setoran ber-NTPN Finance, tidak pernah dari saldo buku besar | `ACC-DEC-220`, `FIN-DEC-295` |
| `MH-TXR-4` | Hak terpisah, identitas tersamar, CSV, log tanpa rupiah dan nama | `ACC-DEC-258`, `269`, `272` |

### 38.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Baris transaksi Payroll dan Billing | Task antarmuka modul masing-masing, dijadwalkan sesudah lampiran format disetujui | Tampil "Sumber belum lengkap"; jurnal manual PPh 21 terbaca di daftar jurnal tanpa sumber |
| Tautan jurnal untuk slip Payroll | Kejadian akuntansi Payroll belum dijadwalkan (`A-PRL-PJK-01`) | Keadaan "belum ada kejadian akuntansi" |
| Rekonsiliasi PPh 25/29 dan Pajak Lainnya | Disetor langsung tanpa utang (`ACC-DEC-270` butir 4) | Daftar transaksi dengan status setor + saldo di Rekap Akun Pajak |
| Kode setoran, potongan pembayaran, PPN Keluaran, PPh 4(2) | Aturan posting disusun di G2; dua kelompok masih usulan | Jurnal manual; terbaca di daftar jurnal tanpa sumber |

### 38.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-120` | E-FIN-13 Transaksi dan rekonsiliasi pajak | Kontrak `IAccTaxTransactionSource`, `IAccTaxDepositSource`, DTO, dan enum diterbitkan Accounting; implementasi dibaca lewat DI tanpa baris `Program.cs` di sisi Accounting | `MISSING / NEW` | `265`, `273` |
| `FR-FIN-121` | E-FIN-13 | Sumber dibaca berurutan, batas waktu 30 detik; tidak terdaftar, tidak tersedia, gagal, dan lambat dibedakan dan tidak menggagalkan permintaan; modul ganda atau asing diabaikan dengan log | `MISSING / NEW` | `218`, `273` |
| `FR-FIN-122` | E-FIN-13 | Pemeriksaan baris (`VAL-TXR-09`) dan penyamaran ulang defensif (`VAL-TXR-10`) | `MISSING / NEW` | `258`, `273` |
| `FR-FIN-123` | E-FIN-13 | Tautan baris → jurnal lewat kunci anti-ganda kedua kejadian, enam keadaan | `MISSING / NEW` (memakai index unik yang ada) | `219`, `273` |
| `FR-FIN-124` | E-FIN-13 | Status setor: dari sumber bila diisi, diturunkan dari setoran Finance bila kosong; pengecualian PPN Keluaran, atas RS, masa asal | `MISSING / NEW` | `220`, `273` |
| `FR-FIN-125` | E-FIN-13 | Sebelas baris pembanding: sisi kredit Liabilitas / debit Aset bertanda; pembalik tidak dijumlah ke pembanding; status Cocok / Tidak cocok / Sumber belum lengkap / Tidak direkonsiliasi | `MISSING / NEW` (memakai `BarisDisahkan`) | `221`, `262`, `270`, `273` |
| `FR-FIN-126` | E-FIN-13 | Daftar (a) transaksi tanpa jurnal dan daftar (b) baris jurnal tanpa sumber per jenis | `MISSING / NEW` | `221` |
| `FR-FIN-127` | E-FIN-13 | Aksi `GeneralLedger : ReadTaxTransaction`; log baca `FinancialStatement.TaxReconciliation` dan `FinancialStatement.TaxSource` tanpa rupiah dan nama | `EXTEND` (controller dan Resource yang ada) | `269` |
| `FR-FIN-128` | E-FIN-13 | Layar `FE-P2` dan butir menu sesudah Rekap Akun Pajak | `MISSING / NEW` | `271` |
| `FR-FIN-129` | E-FIN-13 | Dua CSV dari backend, cetak | `EXTEND` (`AccLedgerCsv`) | `272` |

Nol epic berstatus `OPEN DECISION`.

### 38.5 Skenario UAT

Skenario `F136`..`F155` dirinci di `testing/acceptance-test-matrix.md` bagian 12.

| Kelompok | Jalur berhasil | Jalur gagal / kosong |
|---|---|---|
| Tanpa sumber terdaftar (saat dibangun) | `F136`, `F137`, `F138`, `F143`, `F153`, `F154` | `F139`, `F140`, `F141` |
| Bergantung sumber (task antarmuka pertama) | `F144`, `F145`, `F146`, `F147`, `F151` | `F148`, `F149`, `F150`, `F152` |
| Hak dan regresi | `F142`, `F155` | `F141` |

### 38.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Lima endpoint berdiri persis `ACC-API-0.25`; kontrak antarmuka berdiri persis `ACC-XMOD-0.8` bagian 14 | Swagger, JSON, diff |
| 2 | Nol tabel, nol migration, nol baris `Program.cs` sisi Accounting, nol controller baru | Diff |
| 3 | `F136`..`F143`: lulus dengan seluruh sumber belum terdaftar | JSON |
| 4 | `F141`: `GeneralLedger : Read` saja ditolak `403`; Rekap Akun Pajak tidak terdampak | JSON |
| 5 | Log tanpa rupiah, nama, NPWP/NIK, nomor bukti potong | Kutipan log |
| 6 | Menu tepat sesudah Rekap Akun Pajak; sumber tidak tersedia tidak tampil sebagai nol | Tangkapan |
| 7 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 8 | `F144`..`F152` tercatat sebagai "bergantung sumber" dan dijalankan ulang pada task antarmuka Finance — **tidak** menahan status selesai kartu 008-07 (`ACC-DEC-266`) | Laporan task, roadmap |
| 9 | Surat `evidence/22` beserta lampiran format dikirim Rizki dan persetujuan Finance tercatat (`OQ-266-1`) **sebelum** kartu dibangun — **terpenuhi 10 Desember 2026** (`finance-management/evidence/26`, `ACC-DEC-307`) | `evidence/22`, decision log |
| 10 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |
| 11 | ACC-FIN-008 berstatus selesai development sesudah 008-07 ✅; UAT tetap terpisah | Roadmap, `MODULE-STATUS.md` |

### 38.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-12` | Backend: kontrak antarmuka, enum, DTO → ringkasan, daftar, daftar jurnal, CSV, hak, log → frontend: menu, layar `FE-P2`, unduh, cetak. Pembagian kartu ditetapkan `plan-module-delivery` | Gerbang desain amendment ini; `OQ-266-1` (persetujuan lampiran oleh Finance) — keduanya terpenuhi, yang terakhir 10 Desember 2026 |
| `POST-AMENDMENT` | Uji ulang `F144`..`F152` pada task antarmuka Finance; Payroll dan Billing menyusul; aturan posting kode pajak baru di G2 | Task di roadmap Finance, Payroll, Billing |

### 38.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `OQ-273-1` | Pengesahan turunan desain `ACC-DEC-273`, terutama butir 3 (pembalik tidak dijumlah ke angka pembanding — menyempurnakan contoh `ACC-DEC-262`) dan butir 2 (antarmuka setoran terpisah) | **Tertutup** — disahkan `GATE-DESAIN-1207` | Rizki |
| `OQ-266-1` | Persetujuan Finance atas lampiran format | **Tertutup 10 Desember 2026** — `finance-management/evidence/26` (`ACC-DEC-307`) | Yasmin |
| `OQ-259-1` | Nama final kode pajak baru dan saat terbit `PENGAKUAN-PPH42-SEWA-PERORANGAN` | **Tertutup 10 Desember 2026** — `finance-management/evidence/27` (`ACC-DEC-309`) | Yasmin |
| `OQ-263-1` | Potongan bukan pajak pada pembayaran jasa dokter | Tidak — ACC-FIN-009 | Rizki + Yasmin |
| Izin data uji | Dua JU Sah pada akun bertanda dan hak sementara | Tidak — ditanyakan saat uji | Rizki |

## 39. Amendment ACC-FIN-004 — Persetujuan Bertingkat Jurnal *(7 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1207B`)*

Dasar: `ACC-DEC-274`..`294` (approved Rizki 7 Desember 2026), `295` (pertanyaan desain), turunan `296` (`draft`);
`02-backend-architecture.md` bagian 34; `03-frontend-architecture.md` bagian 24; kontrak `ACC-API-0.26`,
`ACC-STATE-0.10`, `ACC-VALIDATION-0.21`, `ACC-PERMISSION-0.17`; `erd/data-dictionary.md` bagian 29;
`flowcharts/15-persetujuan-bertingkat-jurnal.md`; `testing/acceptance-test-matrix.md` bagian 13.

**Gerbang kelengkapan requirement.** Tidak dijalankan sebagai berkas `evidence` tersendiri. Alasannya: kebutuhan ini
dipetakan di peta kemampuan finishing (ACC-FIN-004, `Extend`) dengan satu conflict `C-04` yang ditutup `ACC-DEC-276`;
seluruh keputusan bisnis dijawab `grill-me` 7 Desember 2026 (`274`..`294`) dan satu pertanyaan desain (`295`). Kendali
internal pembukuan atas jurnal Accounting sendiri, tanpa dampak tagihan pasien maupun keselamatan klinis. Arsitektur
domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama. Tidak ada blocker lintas modul.

### 39.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Admin Akses Role memberi hak tingkat 2/3 dan hak ambang; Administrator Akuntansi membuka Master Data → Aturan Persetujuan Jurnal dan mengisi ambang per jenis jurnal |
| **Titik akhir** | Jurnal yang diajukan membawa potret aturan; penyetuju tiap tingkat menemukan jurnalnya lewat saringan, menyetujui atau menolak berurutan dengan orang berbeda per tingkat; jurnal Disetujui sesudah tingkat terakhir lalu disahkan seperti biasa; rincian jurnal menampilkan potret dan jejak per putaran |
| **Bukan bagian amendment** | Persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028); kotak masuk, notifikasi, eskalasi, delegasi; tingkat ke-4; masa berlaku dan persetujuan atas perubahan ambang; mesin Workflow HR |

### 39.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-APR-1` | Matriks ambang per jenis jurnal × badan hukum (1–3 tingkat, urutan tidak turun) diatur Administrator, berlaku untuk pengajuan berikutnya | `ACC-FIN-004` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md); `ACC-DEC-281`, `288`, `294`, `295` |
| `MH-APR-2` | Jenjang berurutan pada setiap jurnal yang melewati persetujuan; orang berbeda per tingkat, pembuat dilarang; status tetap + keterangan tingkat; Sahkan terpisah | `ACC-DEC-277`..`279`, `283`, `284` |
| `MH-APR-3` | Potret aturan per putaran; tolak penuh dan putaran baru; jurnal lama 1 tingkat | `ACC-DEC-285`, `287` |
| `MH-APR-4` | Penyetuju menemukan jurnalnya; rincian menampilkan jejak; aman dari klik bersamaan | `ACC-DEC-289`, `291`, `292` |

### 39.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Persetujuan bertingkat anggaran dan tutup periode | ACC-FIN-028 mewawancarai dimensinya sendiri (`ACC-DEC-293`) | Persetujuan empat mata anggaran (`ACC-DEC-190`) dan persetujuan tutup periode oleh Accounting Director (`ACC-DEC-055`) yang sudah berjalan |
| Kotak masuk, notifikasi, eskalasi, delegasi | `ACC-DEC-276` butir 4, `289` butir 4 | Saringan "Menunggu tindakan saya" di Daftar Jurnal |
| Riwayat ambang di layar | `ACC-DEC-294` butir 3 | Log perubahan ambang berisi nilai lama → baru |
| Tingkat ke-4 | `ACC-DEC-278` | Tiga tingkat; tingkat 3 dipegang pimpinan keuangan |

### 39.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-130` | E-FIN-14 Persetujuan bertingkat jurnal | Master ambang `AccJournalApprovalRule`: sembilan endpoint, validasi `VAL-APR-01`..`07`, `09`, Resource `JournalApprovalRule`, log nilai lama → baru | `MISSING / NEW` | `281`, `288`, `294`, `296` |
| `FR-FIN-131` | E-FIN-14 | Urutan ambang aktif tidak turun (`VAL-APR-08`) | `MISSING / NEW` | `295` |
| `FR-FIN-132` | E-FIN-14 | Penilaian jumlah tingkat saat masuk Menunggu Persetujuan dari total debit; tanpa ambang = 1; berlaku untuk Ajukan (termasuk `JA`) dan pembalikan `JB`/`JP`; `LangsungSahkan` tidak | `EXTEND` (`SubmitAsync`, `ReverseAsync`) | `280`, `282`, `283` |
| `FR-FIN-133` | E-FIN-14 | Putaran `AccJournalApprovalRound` sebagai potret; perubahan ambang tidak mengubah putaran berjalan; jurnal tanpa putaran = 1 tingkat | `MISSING / NEW` | `287` |
| `FR-FIN-134` | E-FIN-14 | Setujui per tingkat lewat alamat tingkat; hak `Journal : ApproveLevel2`/`ApproveLevel3`; status tetap sampai tingkat N; `ApprovedBy` = tingkat terakhir; Sahkan terpisah | `EXTEND` (`ApproveAsync`, `JournalController`) | `277`, `278`, `284`, `296` |
| `FR-FIN-135` | E-FIN-14 | Larangan pembuat di semua tingkat dan satu orang satu tingkat per putaran (`403`), termasuk SuperAdmin | `EXTEND` | `016`, `279` |
| `FR-FIN-136` | E-FIN-14 | Tolak per tingkat oleh pemegang tingkat berjalan; tolak penuh; ajukan ulang = putaran baru dari tingkat 1; jurnal Disetujui ditolak lewat tingkat 1 | `EXTEND` (`RejectAsync`) | `285`, `286` |
| `FR-FIN-137` | E-FIN-14 | Alamat ≠ tingkat berjalan → `409`; kunci per jurnal pada Ajukan/Setujui/Tolak/Sahkan; dua index unik riwayat | `MISSING / NEW` | `291`, `296` |
| `FR-FIN-138` | E-FIN-14 | Saringan `awaitingMyAction` dan kolom tingkat di daftar jurnal | `EXTEND` (`GetPagedAsync`) | `289` |
| `FR-FIN-139` | E-FIN-14 | `approvalProgress` di rincian: potret dan jejak per tingkat per putaran, tanpa nama calon | `EXTEND` | `292` |
| `FR-FIN-140` | E-FIN-14 | Layar `FE-A1` dan butir menu sesudah Jenis Jurnal | `MISSING / NEW` | `290` |
| `FR-FIN-141` | E-FIN-14 | Daftar dan Rincian Jurnal: saringan, keterangan tingkat, tombol per tingkat, `409` → Muat Ulang | `EXTEND` (`journal-view.jsx`, `journal-detail-view.jsx`) | `289`, `291`, `292` |

Nol epic berstatus `OPEN DECISION`.

### 39.5 Skenario UAT

Skenario `F156`..`F177` dirinci di `testing/acceptance-test-matrix.md` bagian 13.

| Kelompok | Jalur berhasil | Jalur gagal / kosong |
|---|---|---|
| Matriks ambang | `F156`, `F157`, `F160`, `F175` | `F158`, `F159`, `F161` |
| Pengajuan dan jenjang | `F162`, `F163`, `F164`, `F171` | `F165`, `F166` |
| Tolak, potret, jurnal lama | `F167`, `F168`, `F169` | `F174` |
| Menemukan, rincian, bersamaan | `F172`, `F173`, `F176` | `F170` |
| Regresi | `F177` | — |

### 39.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Endpoint berdiri persis `ACC-API-0.26`: empat endpoint tingkat 2/3, sembilan endpoint ambang, isian baru daftar dan rincian | Swagger, JSON |
| 2 | Dua tabel baru, dua tabel diperbarui, dua index unik persis `erd/data-dictionary.md` bagian 29; migration `AddJournalApprovalLevels` hanya berisi itu | Diff migration, dibuat Rizki |
| 3 | `Program.cs` hanya +1 baris `AddScoped` di blok Accounting; nol `DbSet` baru | Diff |
| 4 | `F162` dan `F177`: tanpa ambang, perilaku dan pesan sama dengan sebelum amendment | JSON |
| 5 | `F164`..`F167`, `F170`, `F174`: urutan, orang berbeda, tolak, dan klik bersamaan sesuai `ACC-STATE-0.10` | JSON |
| 6 | Hak `ApproveLevel2`, `ApproveLevel3`, `JournalApprovalRule : *` muncul di Akses Role; tanpa hak → `403` | Tangkapan Akses Role, JSON |
| 7 | Log ambang memuat nilai lama → baru di teks pesan; log jurnal tanpa nominal | Kutipan log |
| 8 | Menu tepat sesudah Jenis Jurnal; layar `FE-A1`, saringan, rincian, dan `409` sesuai bagian 24 | Tangkapan |
| 9 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 10 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |
| 11 | Langkah operasional bagian 34.15 tercatat sebagai catatan rilis, bukan kartu | Laporan task |

### 39.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-13` | Backend: model, konfigurasi, migration (Rizki) → master ambang → putaran, Setujui/Tolak per tingkat, kunci, saringan, rincian → frontend: layar `FE-A1` dan menu → Daftar dan Rincian Jurnal. Pembagian kartu ditetapkan `plan-module-delivery` | Gerbang desain amendment ini; izin migration Rizki |
| `POST-AMENDMENT` | ACC-FIN-028 memakai pola yang sama untuk anggaran dan tutup periode | `grill-me` ACC-FIN-028 |

### 39.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `OQ-296-1` | Pengesahan turunan desain `ACC-DEC-296` (alamat per tingkat sebagai jawaban `OQ-286-1`/`OQ-291-1`, tabel putaran, kunci per jurnal, sembilan endpoint ambang dan arti nonaktif, satu baris `AddScoped`) | **Tertutup** — disahkan `GATE-DESAIN-1207B` | Rizki |
| Izin migration `AddJournalApprovalLevels` | Ditanyakan saat `plan-module-delivery` | **Tertutup** — diizinkan 7 Desember 2026; dibuat Rizki sendiri | Rizki |
| Izin data uji | Ambang uji, tiga akun penyetuju uji, jurnal uji `Posted` | Tidak — ditanyakan saat uji | Rizki |

## 40. Amendment ACC-FIN-028 — Persetujuan Bertingkat Anggaran dan Tutup Periode *(8 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1208`)*

Dasar: `ACC-DEC-297`..`305` (approved Rizki 8 Desember 2026), turunan `306` (disahkan `GATE-DESAIN-1208`); `02-backend-architecture.md`
bagian 35; `03-frontend-architecture.md` bagian 25; kontrak `ACC-API-0.27`, `ACC-STATE-0.11`, `ACC-VALIDATION-0.22`,
`ACC-PERMISSION-0.18`; `erd/data-dictionary.md` bagian 30; `flowcharts/16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md`;
`testing/acceptance-test-matrix.md` bagian 14.

**Gerbang kelengkapan requirement.** Tidak dijalankan sebagai berkas `evidence` tersendiri. Kebutuhan ini dipetakan di
peta kemampuan finishing (ACC-FIN-028, `Extend`, bergantung pada 004 yang sudah selesai); `ACC-DEC-293` sudah menetapkan
pola yang diwarisi; seluruh keputusan bisnis yang tersisa dijawab `grill-me` 8 Desember 2026 (`297`..`305`). Kendali
internal pembukuan atas anggaran dan penutupan periode milik Accounting sendiri, tanpa dampak tagihan pasien maupun
keselamatan klinis. Arsitektur domain: `DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama. Tidak ada blocker lintas
modul.

### 40.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Admin Akses Role memberi hak tingkat 2/3 anggaran dan penutupan; Administrator Akuntansi membuka Master Data → Aturan Persetujuan dan mengisi jumlah tingkat Anggaran dan Penutupan Periode |
| **Titik akhir** | Anggaran dan penutupan yang diajukan membawa potret jumlah tingkat; penyetuju tiap tingkat menyetujui atau menolak berurutan dengan orang berbeda per tingkat; anggaran Disetujui (versi lama Digantikan) dan periode Tutup Sementara hanya sesudah tingkat terakhir; rincian anggaran dan layar penutupan menampilkan jejak per putaran |
| **Bukan bagian amendment** | Persetujuan atas Tutup Permanen, Buka Kembali, kunci grup akun; saringan "Menunggu tindakan saya" untuk anggaran/periode; kotak masuk, notifikasi, eskalasi, delegasi; tingkat ke-4; persetujuan Finance; mesin Workflow HR |

### 40.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-APR-5` | Jumlah tingkat (1–3) per badan hukum untuk Anggaran dan Penutupan Periode, diatur Administrator di halaman Aturan Persetujuan, berlaku untuk pengajuan berikutnya | `ACC-FIN-028` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md); `ACC-DEC-299`, `300`, `303` |
| `MH-APR-6` | Jenjang berurutan pada anggaran: orang berbeda per tingkat, pengaju dilarang, Tarik kapan saja, versi lama digantikan di tingkat terakhir | `ACC-DEC-301`, `302`, `305` |
| `MH-APR-7` | Jenjang berurutan pada penutupan periode: periode tetap beku sampai tingkat terakhir, Tolak membuka kembali, aman dari klik bersamaan | `ACC-DEC-300`, `301`, `305` |
| `MH-APR-8` | Keterangan tingkat di daftar dan jejak per putaran di rincian; tombol dari tindakan tersedia backend | `ACC-DEC-304` |

### 40.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Persetujuan atas Tutup Permanen, Buka Kembali, kunci grup akun | `ACC-DEC-297` butir b — perubahan aturan tersendiri | Hak `AccountingPeriod : Close`/`Reopen` dan alasan wajib yang sudah berjalan |
| Saringan "Menunggu tindakan saya" untuk anggaran/periode | `ACC-DEC-304` butir 3 | Keterangan "Tingkat k dari N" di daftar yang pendek |
| Kotak masuk, notifikasi, eskalasi, delegasi | `ACC-DEC-297` butir f | Keterangan tingkat di daftar |
| Riwayat pengaturan di layar | Pola `ACC-DEC-294` | Log nilai lama → baru |

### 40.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-142` | E-FIN-15 Persetujuan bertingkat anggaran dan tutup periode | Pengaturan `AccApprovalLevelSetting` per badan hukum × proses; `GET`/`PUT process-levels` di bawah `JournalApprovalRule`; tanpa pengaturan = 1; log lama → baru | `MISSING / NEW` | `299`, `300`, `303`, `306` |
| `FR-FIN-143` | E-FIN-15 | Ajukan anggaran membuka putaran `AccBudgetApprovalRound` dengan N dibekukan; anggaran tanpa putaran = 1 tingkat | `EXTEND` (`SubmitAsync`) | `299`, `305` |
| `FR-FIN-144` | E-FIN-15 | Setujui/Tolak anggaran per tingkat lewat alamat tingkat; hak `Budget : ApproveLevel2/3`; status tetap Diajukan; versi lama digantikan di tingkat N; `409` bila tingkat berpindah | `EXTEND` (`ApproveAsync`, `RejectAsync`, `BudgetController`) | `301`, `305`, `306` |
| `FR-FIN-145` | E-FIN-15 | Larangan pengaju di semua tingkat (setuju dan tolak), satu orang satu tingkat per putaran, dua index unik riwayat | `EXTEND` | `190`, `305` |
| `FR-FIN-146` | E-FIN-15 | Tarik kapan saja selama Diajukan mengakhiri putaran (hasil Ditarik) | `EXTEND` (`WithdrawAsync`) | `302` |
| `FR-FIN-147` | E-FIN-15 | Ajukan Penutupan membuka putaran `AccPeriodClosingApprovalRound`; penghalang dihitung saat Ajukan saja | `EXTEND` (`SubmitClosingAsync`) | `300`, `305` |
| `FR-FIN-148` | E-FIN-15 | Setujui/Tolak penutupan per tingkat; hak `AccountingPeriod : ApproveLevel2/3`; tetap `PendingClosingApproval` sampai tingkat N; Tolak → Terbuka | `EXTEND` (`ApproveClosingAsync`, `RejectClosingAsync`, controller) | `301`, `305`, `306` |
| `FR-FIN-149` | E-FIN-15 | Larangan pengaju, satu orang satu tingkat; transaksi + kunci per periode pada Ajukan/Setujui/Tolak Penutupan; dua index unik riwayat | `MISSING / NEW` (kunci) + `EXTEND` | `305`, `306` |
| `FR-FIN-150` | E-FIN-15 | Respons: keterangan tingkat di daftar anggaran dan periode; `approvalProgress` anggaran dan penutupan; `availableActions` penutupan; riwayat penutupan dengan nama, putaran, tingkat | `EXTEND` | `304`, `306` |
| `FR-FIN-151` | E-FIN-15 | `FE-A1`: bagian jenjang + dialog `FE-A1b`; label menu dan judul "Aturan Persetujuan" | `EXTEND` (`journal-approval-rule-view.jsx`, `menu-items.jsx`) | `303` |
| `FR-FIN-152` | E-FIN-15 | Layar Anggaran: keterangan tingkat, jejak, tombol per tingkat, `409` → Muat Ulang | `EXTEND` (`budget-view.jsx`, `budget-detail-view.jsx`) | `304` |
| `FR-FIN-153` | E-FIN-15 | Layar Periode dan Penutupan: keterangan tingkat, tombol dari `availableActions`, jejak, riwayat bernama, `409` → Muat Ulang | `EXTEND` (`accounting-period-view.jsx`, `period-closing-view.jsx`) | `304` |
| `FR-FIN-154` | E-FIN-15 | Komponen jejak putaran dan konstanta keadaan tingkat menjadi milik bersama dan dipakai Rincian Jurnal tanpa perubahan tampilan | `EXTEND` (pindah dari `journal-detail-view.jsx`) | `306` |

Nol epic berstatus `OPEN DECISION`.

### 40.5 Skenario UAT

Skenario `F178`..`F197` dirinci di `testing/acceptance-test-matrix.md` bagian 14.

| Kelompok | Jalur berhasil | Jalur gagal / kosong |
|---|---|---|
| Pengaturan jumlah tingkat | `F178`, `F179` | `F180` |
| Anggaran bertingkat | `F181`, `F182`, `F185`, `F186` | `F183`, `F184`, `F187` |
| Penutupan bertingkat | `F189`, `F190` | `F191`, `F192` |
| Tampilan dan respons | `F188`, `F193`, `F194`, `F195`, `F196` | `F195` (`409`), `F196` (`409`) |
| Regresi | `F197` | — |

### 40.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | Endpoint berdiri persis `ACC-API-0.27`: delapan endpoint tingkat 2/3, dua endpoint pengaturan, isian baru daftar, rincian, daftar periksa, dan riwayat | Swagger, JSON |
| 2 | Tiga tabel baru, empat tabel diperbarui, empat index unik persis `erd/data-dictionary.md` bagian 30; migration `AddBudgetAndPeriodClosingApprovalLevels` hanya berisi itu | Diff migration, dibuat Rizki |
| 3 | `Program.cs` tidak berubah; nol `DbSet` baru | Diff |
| 4 | `F181`, `F189`, `F197`: tanpa pengaturan, perilaku dan pesan sama dengan sebelum amendment | JSON |
| 5 | `F182`..`F187`, `F190`..`F192`: urutan, orang berbeda, tolak, tarik, dan klik bersamaan sesuai `ACC-STATE-0.11` | JSON |
| 6 | Hak `Budget : ApproveLevel2/3`, `AccountingPeriod : ApproveLevel2/3` muncul di Akses Role; label "Approval Rule"; hak lama tetap berlaku; tanpa hak → `403` | Tangkapan Akses Role, JSON |
| 7 | Log pengaturan memuat nilai lama → baru di teks pesan; log alur memuat tingkat | Kutipan log |
| 8 | Layar `FE-A1`, Anggaran, Periode, Penutupan sesuai bagian 25; Rincian Jurnal tampil sama | Tangkapan |
| 9 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 10 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |
| 11 | Langkah operasional bagian 35.15 tercatat sebagai catatan rilis, bukan kartu | Laporan task |

### 40.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-14` | Backend: model, konfigurasi, migration (Rizki) → pengaturan → anggaran bertingkat → penutupan bertingkat → frontend: bagian `FE-A1` + komponen jejak bersama → layar Anggaran → layar Periode dan Penutupan. Pembagian kartu ditetapkan `plan-module-delivery`, berpasangan BE → FE | Gerbang desain amendment ini; izin migration Rizki |

### 40.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `OQ-306-1` | Pengesahan turunan desain `ACC-DEC-306` beserta artefak bertanda `draft` (manifest revisi 28) | **Tertutup** — disahkan `GATE-DESAIN-1208`, 8 Desember 2026 | Rizki |
| Izin migration `AddBudgetAndPeriodClosingApprovalLevels` | Ditanyakan saat `plan-module-delivery` | **Tertutup** — diizinkan 8 Desember 2026 ("Izinkan, saya buat sendiri"); dibuat Rizki sendiri | Rizki |
| Izin data uji | Pengaturan uji, akun penyetuju uji, anggaran dan periode tahun uji | Tidak — ditanyakan saat uji | Rizki |

---

## 41. Amendment ACC-FIN-015 — Realisasi Anggaran Beban *(14 Desember 2026, **`approved`** Rizki, `GATE-DESAIN-1214`)*

Dasar: `ACC-DEC-314`..`323` (approved Rizki 14 Desember 2026), turunan `324` (disahkan `GATE-DESAIN-1214`);
`02-backend-architecture.md` bagian 36; `03-frontend-architecture.md` bagian 26; kontrak `ACC-API-0.28`,
`ACC-VALIDATION-0.23`, `ACC-PERMISSION-0.19`; `erd/data-dictionary.md` bagian 31;
`flowcharts/17-realisasi-anggaran-beban.md`; `testing/acceptance-test-matrix.md` bagian 15.

**Gerbang kelengkapan requirement.** Tidak dijalankan ulang sebagai berkas `evidence` tersendiri. Alasannya: kemampuan
ini sudah dipetakan (`finishing/01-capability-map-finishing.md` baris ACC-FIN-015; konflik `C-02` sudah ditutup
`ACC-DEC-159`), fondasinya (anggaran ACC-FIN-013 dan 028, laba rugi per unit ACC-FIN-003, target pendapatan 008-05)
sudah berdiri dan teruji, seluruh keputusan bisnisnya `approved` Rizki 14 Desember 2026, kemampuannya laporan internal
Accounting yang hanya membaca data Accounting sendiri tanpa dampak billing atau keselamatan klinis, dan satu-satunya
open question yang menyangkut desain (`OQ-324-1`) dijawab di gerbang ini. Arsitektur domain:
`DOMAIN_ARCHITECTURE_NOT_RUN` dengan alasan yang sama.

### 41.1 Batas rilis amendment

| Batas | Isi |
|---|---|
| **Titik mulai** | Staf keuangan membuka menu Realisasi Anggaran Beban, memilih periode, dan bila perlu satu unit biaya |
| **Titik akhir** | Anggaran, realisasi beban langsung, selisih, persen terpakai, dan tanda setiap akun Beban tampil untuk bulan terpilih dan sejak awal tahun, beserta anggaran setahun dan sisanya; versi anggaran disebut; tahun tanpa anggaran Disetujui tetap terbaca; dapat diunduh CSV dan dicetak; pembukaan dan unduhan tercatat di log. Anggaran baru tidak dapat lagi memuat baris akun alokasi, dan akun yang sudah dianggarkan tidak dapat dijadikan akun alokasi |
| **Bukan bagian amendment** | Peringatan/blokir jurnal yang melebihi anggaran (`OQ-323-1`); komitmen pengadaan (`OQ-159-1`); Target Pendapatan (tetap seperti `ACC-DEC-200`..`210`); laba anggaran (ACC-FIN-016); CAPEX (ACC-FIN-014); perkiraan akhir tahun; pembanding tahun lalu; ringkasan antar-unit; batas baca per unit; perubahan layar Anggaran |

### 41.2 Kemampuan `MUST HAVE`

| ID | Kemampuan | Asal kemampuan |
|---|---|---|
| `MH-RAB-1` | Anggaran Beban dari versi Disetujui lawan realisasi beban langsung, per akun, bulan dan kumulatif, dengan saringan unit | `ACC-FIN-015` di [peta kemampuan finishing](finishing/01-capability-map-finishing.md) — `Missing`; `C-02` → `ACC-DEC-159`; fondasi ACC-FIN-013, 003, 008-05 |
| `MH-RAB-2` | Selisih, persen terpakai, dan dua tanda (Melebihi anggaran, Tanpa anggaran) tanpa capaian palsu | `ACC-DEC-318`, `319` |
| `MH-RAB-3` | Hak ganda, CSV, cetak, log tanpa nominal | `ACC-DEC-321` |
| `MH-RAB-4` | Anggaran dan pengaturan alokasi menjaga agar akun alokasi tidak pernah dianggarkan | `ACC-DEC-317` butir 4, `324` butir 7 |

### 41.3 Yang ditunda

| Kemampuan | Alasan | Pengganti selama ditunda |
|---|---|---|
| Peringatan atau blokir jurnal yang melebihi anggaran | `ACC-DEC-323`; `OQ-323-1` (ACC-FIN-017 bagian pengendalian) | Staf membaca tanda Melebihi anggaran di laporan ini |
| Komitmen pengadaan (PO belum diterima) | `ACC-DEC-320`; `OQ-159-1` | Daftar PO di modul Procurement |
| Laba anggaran | `ACC-DEC-314`; ACC-FIN-016 | Target Pendapatan + laporan ini dibaca berdampingan |
| Ringkasan per unit di satu layar | `ACC-DEC-316` | Ganti pilihan unit; Laba Rugi per Unit untuk satu bulan |
| Pembanding tahun lalu, perkiraan akhir tahun | `ACC-DEC-314` | Laba Rugi menampilkan pembanding tahun lalu |

### 41.4 Epic dan functional requirement

| FR | Epic | Requirement | Disposisi | Keputusan |
|---|---|---|---|---|
| `FR-FIN-155` | E-FIN-16 Realisasi anggaran beban | Per akun Beban selain akun alokasi: anggaran, realisasi, selisih (realisasi − anggaran), persen terpakai, dan tanda bulan terpilih dan kumulatif Januari s.d. bulan itu; anggaran setahun dan sisa anggaran | `MISSING / NEW` | `318`, `319` |
| `FR-FIN-156` | E-FIN-16 | Realisasi = aturan Laba Rugi (jurnal `Posted`, tanpa `JT` dan pembaliknya, bertanda) tanpa dua akun alokasi di kedua sisi; "Semua unit" total = Total Beban Laba Rugi; satu unit = Beban Langsung Laba Rugi per Unit bulan yang sama | `EXTEND` | `317`, `324` butir 6 |
| `FR-FIN-157` | E-FIN-16 | Saringan unit: "Semua unit" bawaan menjumlah seluruh unit; satu unit membandingkan anggaran dan realisasi unit itu saja; unit nonaktif boleh; unit badan hukum lain ditolak | `MISSING / NEW` | `316`, `324` butir 4 |
| `FR-FIN-158` | E-FIN-16 | Hierarki COA, subtotal dihitung dari jumlah, akun nol di semua kolom disembunyikan, akun tak dianggarkan beranggaran 0 dengan terpakai "—" dan tanda Tanpa anggaran bila ada realisasi | `MISSING / NEW` | `318`, `319`, `324` butir 2–3 |
| `FR-FIN-159` | E-FIN-16 | Anggaran hanya dari versi Disetujui yang berlaku, versinya disebut; tanpa versi Disetujui laporan tetap terbuka dengan catatan "Belum ada anggaran disetujui untuk {t}." | `MISSING / NEW` | `318` |
| `FR-FIN-160` | E-FIN-16 | `GeneralLedger : Read` dan `Budget : Read` ditegakkan backend pada kedua endpoint; tanpa batas baca per unit | `EXTEND` | `321` |
| `FR-FIN-161` | E-FIN-16 | Layar Realisasi Anggaran Beban di menu tepat sesudah Target Pendapatan; realisasi bertaut ke Buku Besar dengan akun, rentang, dan unit; catatan tanpa anggaran bertaut ke Anggaran | `MISSING / NEW` | `322`, `324` butir 5 |
| `FR-FIN-162` | E-FIN-16 | CSV dari backend dengan kolom tanda, Cetak, log `FinancialStatement.ExpenseBudgetActual` dan `GeneralLedger.Export` tanpa nominal, memuat badan hukum, periode, unit, versi | `EXTEND` | `321`, `324` butir 10 |
| `FR-FIN-163` | E-FIN-16 | Simpan baris anggaran (layar dan CSV) dan Ajukan menolak baris akun alokasi, kecuali baris warisan versi acuan yang bulan Terbuka-nya 0 (`VAL-BGT-18`) | `EXTEND` | `317` butir 4, `324` butir 7 |
| `FR-FIN-164` | E-FIN-16 | Pengaturan akun alokasi menolak akun yang sudah dipakai baris anggaran (`VAL-ALC-14` diperluas, teks tetap) | `EXTEND` | `324` butir 7 |

Nol epic berstatus `OPEN DECISION`. `FR-FIN-163` dan `164` mengikuti usulan gerbang `OQ-324-1` butir 1–2 yang disetujui
`GATE-DESAIN-1214` (baris warisan; teks `VAL-ALC-14` tetap).

### 41.5 Skenario UAT

Skenario `F198`..`F215` dirinci di `testing/acceptance-test-matrix.md` bagian 15.

| Kelompok | Jalur berhasil | Jalur gagal / tanpa anggaran |
|---|---|---|
| Hitungan dan kecocokan angka | `F198`, `F199`, `F200`, `F201` | `F203` (tak dianggarkan) |
| Tanda, versi, dan susunan | `F202`, `F205` | `F204` (tanpa versi Disetujui) |
| Saringan unit dan periode | `F200`, `F206` (unit nonaktif) | `F206` (unit badan hukum lain), `F207` (periode) |
| Layar, unduhan, cetak, log | `F209`, `F210`, `F211` | `F208` (tanpa hak) |
| Penjagaan anggaran dan alokasi | `F214` (baris warisan dinolkan), `F215` (akun belum dipakai) | `F212`, `F213`, `F214`, `F215` (akun sudah dianggarkan) |

### 41.6 Definition of Done amendment

| # | Butir | Bukti |
|---:|---|---|
| 1 | `GET /general-ledger/expense-budget-actuals` dan `/expense-budget-actuals/export` berdiri persis `ACC-API-0.28` | Swagger, JSON |
| 2 | Nol tabel, nol kolom, nol migration, nol Resource/Action baru, nol controller baru, nol baris `Program.cs`; `GetIncomeStatementAsync`, `SusunBagian`, `RevenueTarget.cs`, `ValidasiBarisAsync`, dan `PeriksaBulanTerkunciAsync` tidak berubah | Diff |
| 3 | `F199`: realisasi "Semua unit" Total sama persis dengan Total Beban Laba Rugi periode yang sama, bulan dan kumulatif | JSON |
| 4 | `F200`, `F201`: realisasi satu unit sama dengan Beban Langsung Laba Rugi per Unit; akun alokasi tidak tampil | JSON |
| 5 | `F202`..`F205`: tanda, "—", dan catatan tanpa anggaran sesuai bagian 36.6–36.7 backend | JSON |
| 6 | `F208`: `403` untuk tiap hak yang kurang, atau lapis 2 `SOURCE VERIFIED` bila izin akun uji tidak diberikan | JSON atau laporan |
| 7 | `F211`: log tanpa nominal; badan hukum, periode, unit, versi di teks pesan | Kutipan log |
| 8 | `F212`..`F215`: penjagaan anggaran dan alokasi sesuai `VAL-BGT-18` dan `VAL-ALC-14`; regresi `F53`..`F68` anggaran dan `F116` alokasi tetap lulus | JSON |
| 9 | Regresi `F69`..`F79` Target Pendapatan: respons dan teks penolakan hak tidak berubah | JSON |
| 10 | Menu Realisasi Anggaran Beban tepat sesudah Target Pendapatan | Tangkapan |
| 11 | `npm run lint` nol galat; build backend dijalankan Rizki | Keluaran perintah |
| 12 | Laporan task BE dan FE tertulis; status Implementation, Developer Verification, dan UAT dipisah | `task/report/` |

### 41.7 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `FIN-15` | Backend: laporan dua endpoint + CSV + log + hak ganda, lalu penjagaan anggaran dan alokasi — frontend: menu, layar, saringan unit, unduh, cetak, tautan Buku Besar. Pembagian kartu ditetapkan `plan-module-delivery`, berpasangan BE → FE | Gerbang desain amendment ini; tanpa migration |
| `POST-AMENDMENT` | ACC-FIN-017 bagian pengendalian (`OQ-323-1`); komitmen (`OQ-159-1`); ACC-FIN-014, 016 | Keputusan bisnis terpisah |

### 41.8 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir? | Pemilik |
|---|---|:---:|---|
| `OQ-324-1` | Pengesahan turunan desain `ACC-DEC-324` beserta usulan bagian 36.18 backend dan manifest revisi 30 (terutama `VAL-BGT-18` baris warisan dan teks `VAL-ALC-14`) | **Tertutup** — disahkan `GATE-DESAIN-1214`, 14 Desember 2026 | Rizki |
| Baris warisan di DB dev | Apakah versi anggaran yang ada memuat baris akun alokasi (menentukan `F214` dapat diuji langsung atau `SOURCE VERIFIED`) | Tidak — dibaca saat uji | Agent, baca saja |
| Izin data uji | Revisi anggaran uji, jurnal uji bila data yang ada kurang, akun tanpa `Budget : Read` | Tidak — ditanyakan saat uji | Rizki |
| `OQ-323-1`, `OQ-159-1` | Pengendalian anggaran; komitmen pengadaan | Tidak | Rizki + pihak terkait |
