# Laboratorium — PRD ke MVP

## 1. Identitas Dokumen

| Field | Value |
|---|---|
| Blueprint ID | `LAB-BP-001` |
| Revision | `26` — bagian 38, 2026-12-16: `EPIC-LAB-26` koreksi ganti nilai sesudah rilis (`S6-1`), gelombang `MVP-21a`..`g` (kontrak **`approved`** 2026-12-16). `25` — bagian 37, 2026-12-10: `EPIC-LAB-25` nilai kritis dan pelaporannya (`S5`), gelombang `MVP-20a`..`g` (kontrak `approved` 2026-12-10). `24` — bagian 36, 2026-12-10: `EPIC-LAB-24` validasi dan rilis Patologi Anatomi (`S4e`), gelombang `MVP-19` (kontrak `approved` 2026-12-10). `23` — bagian 35, 2026-12-08: `EPIC-LAB-23` jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`), gelombang `MVP-18a`..`c`; kontrak dan `F21-*` **`approved` 2026-12-08**. Sebelumnya `22` — bagian 34, 2026-11-27: `EPIC-LAB-22` penyerahan hasil kepada pasien (`S17-1`), gelombang `MVP-17a`..`e`; kontrak, 34.10, dan F-1/F-2 **`approved` 2026-11-27**. Sebelumnya `21` — bagian 33, 2026-11-25: `EPIC-LAB-21` penjadwalan ulang pemeriksaan (`S20-1`), gelombang `MVP-16a`..`e`; kontrak dan enam butir 33.10 **`approved` 2026-11-25**. Sebelumnya `20` — bagian 32, 2026-10-20: `EPIC-LAB-20` Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`), gelombang `MVP-15a`..`e`; kontrak **`approved` 2026-10-20** beserta keenam butir 32.10. Sebelumnya `19` — bagian 31, pencatatan susulan kolom tabel v1 dan halaman hasil v1 (`r47`, `r48`), 2026-10-14 — `LAB-REQ-024`, `LAB-REQ-025`. Sebelumnya `18` — bagian 30.1, rencana ulang sesudah wadah dibatalkan (putaran 29), 2026-10-09 — kontrak usulan `LAB-REQ-023`. Sebelumnya `17` — bagian 30, CITO dari pemesanan sampai ke pemeriksaan (putaran 28), 2026-10-09 — kontrak usulan `LAB-REQ-022`. Sebelumnya `16` — bagian 29, `EPIC-LAB-19` Beranda Lab mengikuti susunan v1 (BR-140), 2026-10-08 — kontrak usulan `LAB-REQ-021`. Sebelumnya `15` — bagian 28, lingkup kunci Lunas (putaran 27), 2026-10-08 — kontrak usulan `LAB-REQ-020`. Sebelumnya `14` — bagian 27, alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141), 2026-10-08 — kontrak usulan `LAB-REQ-019`. Sebelumnya `13` — bagian 26, `EPIC-LAB-18` diperluas (dokter pemeriksa bagi pengonfirmasi, jejak konfirmasi), 2026-10-07 — kontrak `r41`/revision 14 masih usulan `LAB-REQ-017`. Sebelumnya `12` — bagian 25, `EPIC-LAB-18` urutan kerja v1 di daftar pasien lab, 2026-10-07 — kontrak `r40`/`r8`/`r17`/revision 13 masih usulan `LAB-REQ-016`. Sebelumnya `11` — bagian 24, `EPIC-LAB-17` tiga laporan operasional (`S16a`), 2026-09-28 — kontrak `r37`/`r15`/revision 12 disetujui hari yang sama. Sebelumnya `10` — bagian 23, penyelesaian order, hasil resmi, dan label keadaan (`LAB-DEC-154`..`LAB-DEC-156`), 2026-09-25 — kontrak `r36`/`r14`/`r7` disetujui hari yang sama. Sebelumnya `9` — bagian 22, `EPIC-LAB-16` validasi dan rilis Mikrobiologi, 2026-09-25 — kontraknya disetujui hari yang sama. Sebelumnya `8` — bagian 21, `EPIC-LAB-15` validasi dan rilis Patologi Klinik, 2026-09-25 — kontraknya disetujui hari yang sama. Sebelumnya `7` — bagian 20, `EPIC-LAB-14`, 2026-09-24 |
| Status | `draft` |
| Scope tambahan revision 4 | **`EPIC-LAB-11` Penerimaan Sampling/Specimen** dan gelombang `MVP-5` — lihat bagian 16 |
| Scope tambahan revision 5 | **`EPIC-LAB-12` Konfirmasi Pesanan dan Pembatalan Beralasan** dan gelombang `MVP-5c` — lihat bagian 17. Ditambahkan 2026-09-15 dari rekonsiliasi bukti putaran 2 |
| Product/domain owner | Yoga Aji Pratama (`yogaaji452@gmail.com`) |
| `approved_by` / `approved_at` | **belum** — approval adalah tindakan manusia |
| Backend SHA | `c87d9c0` |
| Frontend SHA | `688daff90` |
| Masukan | Decisions rev 20; capability map rev 2; `LAB-RCG-001` rev 5; `LAB-DA-001` rev 4; `LAB-REC-001` rev 2; seluruh kontrak `LAB-*-v1` |

> **Dokumen ini menurunkan, tidak menciptakan.** Setiap entity, status, kewenangan, dan endpoint
> yang disebut di sini sudah tercatat lebih dulu pada `02-backend-architecture.md`, `erd/`, atau
> `contracts/`. Tidak ada satu pun yang lahir dari nama epic.

---

## 2. Ringkasan Eksekutif

Modul Laboratorium sudah punya separuh perjalanan yang bekerja di backend: pesanan dokter,
siklus hidup sampel, dan penyerahan fakta tagihan ke Billing — seluruhnya terbukti oleh 31
pengujian otomatis. Tetapi modul itu **belum pernah dipakai satu orang pun**, karena tidak ada
satu layar pun yang dibangun untuknya.

MVP ini menutup tiga hal yang membuat modul belum berguna:

1. **Fondasi penilaian hasil belum ada** — tidak ada tempat menyimpan satuan, batas normal, dan
   batas kritis. Tanpa itu, sistem tidak akan pernah tahu sebuah angka berbahaya atau tidak.
2. **Wadah fisik dan pemeriksaan masih menyatu** — sehingga dua pemeriksaan dari satu tabung
   memaksa dua barcode, dan sistem mengizinkan menolak sebagian tabung, sesuatu yang mustahil
   secara fisik.
3. **Pekerjaan mendesak tidak dapat didahulukan** — tidak ada penanda cito dan tidak ada daftar
   kerja.

Yang **tidak** ditutup MVP ini: pengisian dan validasi hasil. Bagian itu menunggu tanda tangan
klinis yang belum turun.

---

## 3. Masalah Produk

| Masalah | Bukti | Akibat bagi rumah sakit |
|---|---|---|
| Petugas laboratorium tidak punya layar apa pun | `01-existing-capability-map.md#CAP-21` | Alur yang sudah dibangun tidak dapat dipakai; pekerjaan lab tetap manual |
| Batas normal dan batas kritis tidak punya tempat | `#CAP-07` | Hasil tidak dapat dinilai sistem; nilai berbahaya tidak terdeteksi |
| Wadah dan pemeriksaan menyatu | `03-domain-architecture.md#DEC-LAB-008` | Risiko salah label, dan penolakan sebagian yang tidak masuk akal |
| Pesanan mendesak tidak dapat didahulukan | Tidak ada kolom kesegeraan pada `LabOrder@c87d9c0` | Pemeriksaan IGD mengantre di belakang rawat jalan rutin |
| Daftar alasan penolakan tidak dapat dikelola | `#CAP-05` | Petugas memilih "lainnya" sehingga data penolakan kehilangan makna |

---

## 4. Visi Produk

Laboratorium memiliki satu tempat kerja tunggal yang mencatat perjalanan setiap pemeriksaan
dengan jujur — siapa mengambil, siapa menyatakan layak, kapan, dan atas dasar apa — sekaligus
menyerahkan fakta yang tepat kepada Billing tanpa pernah menyentuh angka uang.

---

## 5. Batas MVP

> **Diperluas pada revision 2.** Batas lama dimulai dari "dokter membuat pesanan", yang
> mengandaikan pasien sudah terdaftar. Setelah `LAB-DEC-032` dan `LAB-DEC-035`, MVP dimulai
> lebih hulu: dari pasien yang datang sendiri ke laboratorium.

| Aspek | Isi |
|---|---|
| **Titik mulai** | Pasien tiba di laboratorium — sudah terdaftar, datang langsung, atau dikirim institusi luar |
| **Titik akhir** | Wadah dinyatakan layak atau ditolak, fakta kelayakan tagih tersampaikan ke Billing, dan pekerjaan terlihat pada daftar pantau disiplinnya |
| **Yang tidak termasuk** | Pengisian hasil, validasi, rilis, nilai kritis, koreksi hasil, pemberitahuan, pendaftaran rekam medis |

### Kenapa perluasan ini penting

| Batas lama | Batas baru |
|---|---|
| Pasien datang langsung **tidak dapat dilayani** — harus lewat loket dulu | Petugas lab mendaftarkannya sendiri dari layar Laboratorium |
| Harga pemeriksaan **tidak terlihat** saat memesan | Harga, subtotal, total, dan status cakupan penjamin terlihat sebelum pemeriksaan dikerjakan |
| Satu daftar pesanan untuk semua | Tiga daftar pantau sejajar sesuai cara kerja laboratorium |

Dengan ketiganya, MVP menjadi modul yang **dapat dipakai petugas dari layar pertama**, bukan
potongan alur yang berhenti di tengah.

### Pelaku sasaran

| Pelaku | Yang dilakukan pada MVP ini |
|---|---|
| Dokter pemesan | Membuat pesanan, menambah pemeriksaan, menandai cito |
| Perawat atau flebotomis | Mencatat pengambilan wadah |
| Petugas penerimaan laboratorium | Mencatat wadah tiba |
| Petugas berwenang menetapkan kelayakan | Menyatakan layak, menolak, meminta ambil ulang |
| Kepala instalasi laboratorium | Mengelola batas nilai dan alasan penolakan, memantau keterlambatan cito |
| Pemegang kewenangan persetujuan batas kritis | Menyetujui atau menolak perubahan batas kritis |
| Petugas Billing | Menerima fakta, tanpa perubahan cara kerja |

---

## 6. Kemampuan `MUST HAVE`

| Kemampuan | ID capability map | Disposisi |
|---|---|---|
| Pesanan laboratorium beserta siklus hidupnya | `CAP-01` | `EXTEND` |
| Penandaan cito dan batas waktunya | `CAP-01` | `MISSING / NEW` |
| Siklus hidup wadah fisik | `CAP-02` | `EXTEND` |
| Pemeriksaan terpesan sebagai satuan tersendiri | `CAP-02` | `MISSING / NEW` |
| Riwayat perpindahan status | `CAP-04` | `EXISTING / REUSE` |
| Alasan penolakan sampel beserta pengelolaannya | `CAP-05` | `EXTEND` |
| Batas nilai, batas kritis, dan batas waktu cito | `CAP-07` | `MISSING / NEW` |
| Persetujuan klinis atas perubahan batas kritis | `CAP-07` | `MISSING / NEW` |
| Daftar kerja dan pemantauan keterlambatan cito | `CAP-02`, `CAP-01` | `MISSING / NEW` |
| Fakta kelayakan tagih ke Billing | `CAP-11` | `EXISTING / REUSE`, satuannya `EXTEND` |
| Batas kewenangan finansial | `CAP-12` | `EXISTING / REUSE` |
| Kewenangan per aksi | `CAP-13`, `CAP-14` | `EXISTING / REUSE` |
| Perlindungan dua petugas bertindak bersamaan | `CAP-17` | `EXISTING / REUSE` |
| Layar Laboratorium untuk seluruh kemampuan di atas | `CAP-21` | `MISSING / NEW` |

---

## 7. Kemampuan yang Ditunda

Setiap penundaan menyebut **alasan bersebab** dan **penggantinya selama MVP berjalan**.

| Kemampuan | Alasan penundaan | Pengganti selama MVP |
|---|---|---|
| Pengisian dan validasi hasil (`S4`) | `LAB-SIGN-001` — `LAB-DEC-011` mensyaratkan tanda tangan klinis sebelum desain final | Hasil tetap dicatat di luar sistem seperti sekarang. Sistem sudah menyimpan seluruh riwayat sampai wadah dinyatakan layak, sehingga penelusuran tidak mundur |
| Nilai kritis dan pelaporannya (`S5`) | `LAB-SIGN-001`. Seluk-beluk alurnya — ambang, batas waktu tanggap, eskalasi — masih menunggu `LAB-P0-004` dan `LAB-OPEN-014` | Pelaporan lisan berjalan seperti sekarang. Batas kritis **sudah tersimpan** pada MVP ini, sehingga saat slice dibuka tidak ada pekerjaan data yang tertinggal |
| Koreksi hasil setelah rilis (`S6`) | `LAB-SIGN-001` | Belum ada hasil yang dapat dikoreksi, jadi tidak ada kemampuan yang hilang |
| Pemberitahuan tersimpan (`S8`) | `LAB-COORD-001` — kepemilikannya ada di platform, bukan Laboratorium | Kepala instalasi memakai daftar pantau keterlambatan cito yang **sudah ada** pada MVP ini |
| Pendaftaran hasil ke rekam medis (`S9`) | `LAB-COORD-002` | Belum ada hasil yang perlu didaftarkan |
| Penyuntingan pesanan oleh dokter (`S1b`) | `LAB-AMD-001` — menyentuh keputusan terkunci milik blueprint `rawat-jalan` | Dokter yang salah pesan membatalkan lalu membuat pesanan baru. Aman secara uang karena pembatalan sebelum wadah layak tidak menimbulkan tagihan |
| Sisa katalog laboratorium: jenis sampel, wadah, volume minimal, metode, panel | `LAB-DEC-001` menundanya ke Rilis 2 | Katalog memakai `MstProcedure` yang sudah ada |
| Sambungan otomatis ke alat laboratorium | `LAB-DEC-005` | Belum ada hasil untuk dikirim alat, jadi belum ada yang hilang. Perhatikan `LAB-RISK-001` |

> **Catatan penahan, diperbarui 2026-09-09.** `LAB-COORD-001` dan `LAB-COORD-002` berstatus
> `closed` sejak 2026-09-01 lewat `LAB-REQ-001` butir 7 dan 8. Keduanya tidak lagi menahan `S5`
> maupun `S6`, dan versi terdahulu tabel ini keliru mencantumkannya di sana. `S8` dan `S9` tetap
> tertunda, tetapi yang ditunggu adalah **pengerjaan** kemampuan itu oleh modul pemiliknya —
> platform dan `rekam-medis` — bukan lagi kesepakatannya.
>
> Akibatnya `LAB-SIGN-001` kini satu-satunya penahan `S4`, `S4b`, `S4c`, `S5`, dan `S6`.
> Permintaan tanda tangannya diajukan 2026-09-09 sebagai `LAB-REQ-004`.

> ### ✅ Diperbarui 2026-09-17 — `LAB-SIGN-001` ditutup
>
> `LAB-DEC-079`: ketiga keputusan klinis ditandatangani **apa adanya**, **per disiplin**, oleh
> `DR-LAB-001` (Patologi Klinik), `DR-LAB-002` (Mikrobiologi Klinik), dan `DR-LAB-003`
> (Patologi Anatomi), sesudah `LAB-DEC-078` menetapkan ketiganya pada hari yang sama.
>
> **Tabel di atas tetap berlaku, dan itu yang perlu dibaca tepat.** Kelima slice **belum**
> pindah ke MVP Rilis 1. Yang berubah adalah izin merancangnya; arsitektur domain, amandemen
> kontrak, dan task-nya **nol ada**. Penempatan rilisnya keputusan pemilik modul.
>
> **Dan tiga baris tabel itu punya sisa penahan masing-masing di luar `LAB-SIGN-001`:** `S5`
> masih menunggu `LAB-P0-004` dan `LAB-OPEN-014` — persis seperti yang sudah tertulis di
> barisnya sendiri — `S6` menunggu `LAB-P0-003`, dan `S4b` menunggu `LAB-OPEN-017`. Ditambah
> `LAB-OPEN-034` yang lahir dari bentuk per-disiplin tanda tangannya.

---

## 8. Alur Bisnis Target

1. **Tujuan:** rumah sakit memperoleh catatan tepercaya bahwa sebuah pemeriksaan sah dikerjakan
   dan sah ditagihkan.
2. **Pelaku:** dokter pemesan, perawat, petugas penerimaan, petugas berwenang menetapkan
   kelayakan.
3. **Pemicu:** dokter memutuskan pasien perlu diperiksa laboratorium.
4. **Prasyarat:** pasien punya kunjungan aktif; jenis pemeriksaan ada di katalog dan bertarif;
   batas nilainya sudah diatur.
5. **Langkah utama:**
   1. Dokter membuat pesanan berisi satu atau beberapa pemeriksaan.
   2. Bila mendesak, dokter menandainya cito.
   3. Petugas merencanakan wadah, dan menentukan pemeriksaan mana yang ditopang wadah itu.
   4. Perawat mengambil bahan, memindai barcode wadah.
   5. Wadah tiba di laboratorium dan dicatat penerimaannya.
   6. Petugas berwenang memeriksa kelayakan wadah, lalu menyatakannya layak atau menolaknya.
   7. Bila layak, fakta kelayakan tagih terbit untuk **setiap** pemeriksaan pada wadah itu.
6. **Aturan bisnis:** BR-01 sampai BR-20 pada `00-interview-decisions.md`.
7. **Perubahan status:** `contracts/state-transition-matrix.md`.
8. **Jalur tidak normal:** penolakan, ambil ulang, penahanan, pembatalan — seluruhnya tercatat.
9. **Hasil akhir:** pekerjaan terlihat pada daftar kerja; Billing menerima fakta; seluruh
   perjalanan dapat ditelusuri.

---

## 9. Epic dan Functional Requirement

### `EPIC-LAB-01` — Penandaan Cito dan Batas Waktunya

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-01.1` | Dokter pemesan dapat menandai pesanannya sebagai cito saat membuat maupun sesudahnya | `MISSING / NEW` |
| `FR-01.2` | Hanya dokter pemesan pesanan itu yang boleh menandainya | `MISSING / NEW` |
| `FR-01.3` | Penandaan menyimpan waktu dan pelakunya, serta menghasilkan riwayat | `EXTEND` |
| `FR-01.4` | Setiap jenis pemeriksaan dapat memiliki batas waktu penyelesaian cito | `MISSING / NEW` |

### `EPIC-LAB-02` — Pemisahan Wadah Fisik dan Pemeriksaan Terpesan

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-02.1` | Satu wadah memiliki satu barcode dan dapat menopang beberapa pemeriksaan | `EXTEND` |
| `FR-02.2` | Keputusan layak atau tolak diambil atas wadah, bukan atas pemeriksaan | `EXTEND` |
| `FR-02.3` | Menolak wadah menggugurkan seluruh pemeriksaan yang ditopangnya | `MISSING / NEW` |
| `FR-02.4` | Salinan tarif tersimpan pada pemeriksaan, bukan pada wadah | `EXTEND` |
| `FR-02.5` | Ambil ulang memindahkan seluruh pemeriksaan ke wadah pengganti | `EXTEND` |
| `FR-02.6` | Data lama dipindahkan tanpa memutus tautan tagihan yang sudah ada | `MISSING / NEW` |

### `EPIC-LAB-03` — Batas Nilai dan Persetujuan Klinis

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-03.1` | Satu jenis pemeriksaan dapat memiliki beberapa baris batas menurut jenis kelamin dan kelompok umur | `MISSING / NEW` |
| `FR-03.2` | Batas nilai mendukung dua bentuk hasil: angka dan pilihan terbatas | `MISSING / NEW` |
| `FR-03.3` | Batas normal dapat diubah kepala instalasi dan langsung berlaku | `MISSING / NEW` |
| `FR-03.4` | Batas kritis hanya berubah lewat pengajuan yang disetujui pihak klinis | `MISSING / NEW` |
| `FR-03.5` | Seluruh perubahan batas menghasilkan riwayat permanen | `MISSING / NEW` |
| `FR-03.6` | `MstProcedure` tidak bertambah satu kolom pun | `MISSING / NEW` |

### `EPIC-LAB-04` — Daftar Kerja dan Pemantauan Keterlambatan

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-04.1` | Daftar kerja menampilkan pekerjaan yang belum selesai, cito di urutan atas | `MISSING / NEW` |
| `FR-04.2` | Daftar pantau menampilkan pesanan cito yang melewati batas waktunya | `MISSING / NEW` |
| `FR-04.3` | Keterlambatan dihitung sejak wadah dinyatakan layak | `MISSING / NEW` |
| `FR-04.4` | Daftar kerja diturunkan, tidak disimpan sebagai tabel | `MISSING / NEW` |

### `EPIC-LAB-05` — Fakta Kelayakan Tagih per Pemeriksaan

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-05.1` | Satu wadah yang dinyatakan layak menerbitkan fakta sebanyak pemeriksaan yang ditopangnya | `EXTEND` |
| `FR-05.2` | Fakta menunjuk identitas pemeriksaan, bukan wadah | `EXTEND` |
| `FR-05.3` | Penetapan layak berulang tidak menggandakan fakta | `EXISTING / REUSE` |
| `FR-05.4` | Laboratorium tidak memiliki kolom maupun tindakan finansial | `EXISTING / REUSE` |

### `EPIC-LAB-06` — Pengelolaan Alasan Penolakan

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-06.1` | Kepala instalasi dapat menambah, mengubah, mengurutkan, dan menonaktifkan alasan | `MISSING / NEW` |
| `FR-06.2` | Penanda kesalahan internal dan penanda wajib catatan hanya dapat disetel administrator sistem | `MISSING / NEW` |
| `FR-06.3` | Data awal alasan penolakan tersedia sebelum modul dipakai | `MISSING / NEW` |

### `EPIC-LAB-08` — Pendaftaran Pasien Datang Langsung dan Rujukan Luar

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-08.1` | Petugas mencari pasien terdaftar sebelum mendaftarkan yang baru | `MISSING / NEW` |
| `FR-08.2` | Layar pendaftaran berada di modul Laboratorium; kunjungan dibuat Registrasi | `MISSING / NEW` |
| `FR-08.3` | Pendaftaran rujukan luar menyimpan penunjuk instansi dan dokter perujuk, bukan teks bebas | `MISSING / NEW` |
| `FR-08.4` | Permintaan pendaftaran bersifat idempoten; kirim ganda tidak menghasilkan dua kunjungan | `MISSING / NEW` |
| `FR-08.5` | Kegagalan Registrasi diteruskan apa adanya; tidak ada data setengah jadi tersimpan | `MISSING / NEW` |

### `EPIC-LAB-09` — Katalog, Harga, dan Cakupan Penjamin

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-09.1` | Katalog pemeriksaan laboratorium disaring per disiplin | `EXISTING / REUSE` atas `MstProcedure`, ditambah kolom disiplin |
| `FR-09.2` | Harga satuan, subtotal, dan total tampil saat memesan | `EXISTING / REUSE` atas `MstTariff` |
| `FR-09.3` | Status cakupan penjamin tampil per pemeriksaan | `EXISTING / REUSE` atas `MstInsuranceTariff` |
| `FR-09.4` | Seluruh jalur katalog dan tarif **baca saja** | `MISSING / NEW` |
| `FR-09.5` | Pemeriksaan yang disiplinnya tidak sesuai pesanan ditolak | `MISSING / NEW` |

### `EPIC-LAB-10` — Monitoring per Disiplin

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-10.1` | Tiga daftar pantau sejajar: Patologi Klinik, Patologi Anatomi, Mikrobiologi | `MISSING / NEW` |
| `FR-10.2` | Penyaring sama pada ketiganya: pasien, periode, unit, penjamin, status, penanda cito | `MISSING / NEW` |
| `FR-10.3` | Pesanan menyimpan disiplinnya dan tidak dapat berpindah setelah dibuat | `EXTEND` |

### `EPIC-LAB-07` — Layar Laboratorium

| FR | Kebutuhan | Disposisi |
|---|---|---|
| `FR-07.1` | Layar pesanan beserta penandaan cito | `MISSING / NEW` |
| `FR-07.2` | Layar wadah dan pemeriksaan, menampilkan seluruh pemeriksaan sebelum penolakan | `MISSING / NEW` |
| `FR-07.3` | Layar daftar kerja dan daftar pantau keterlambatan | `MISSING / NEW` |
| `FR-07.4` | Layar batas nilai dengan jalur pengajuan untuk batas kritis | `MISSING / NEW` |
| `FR-07.5` | Layar alasan penolakan dengan kolom terkunci yang terlihat | `MISSING / NEW` |

**Tidak ada epic berstatus `OPEN DECISION`.** Seluruh epic di atas berdiri di atas keputusan
yang sudah `approved`, dan seluruh slicenya sudah `DOMAIN_ARCHITECTURE_READY`.

---

## 10. Sasaran Teknis

| Aspek | Rujukan |
|---|---|
| Model status | `contracts/state-transition-matrix.md` |
| Sasaran arsitektur | `02-backend-architecture.md`, `03-frontend-architecture.md` |
| Sasaran kemampuan API | `contracts/api-contract.md` — `LAB-API-v1` |
| Matriks kewenangan | `contracts/permission-audit-matrix.md` — `LAB-PERM-v1` |
| Validasi | `contracts/validation-matrix.md` — `LAB-VAL-v1` |
| Bentuk data | `erd/data-dictionary.md` |

---

## 11. Batas Integrasi dan Billing

| Batas | Ketentuan |
|---|---|
| Laboratorium ke Billing | Satu arah, berisi fakta, idempoten. `contracts/integration-contract.md#INT-01` |
| Wewenang finansial | Laboratorium **tidak punya** `Paid`, penyelesaian pembayaran, persetujuan penjamin, void, refund, maupun pembalikan |
| Ambil ulang karena kesalahan internal | Tidak menambah tanggungan pasien secara otomatis |
| Sistem luar | Tidak ada. `LAB-DEC-005` menetapkan tidak ada sambungan alat pada rilis ini |

### Guardrail regulasi dan keselamatan

| Guardrail | Wujudnya |
|---|---|
| Penelusuran sampel | Setiap wadah punya barcode unik dan tautan pasti ke pesanan, kunjungan, dan pasien |
| Barcode tidak memuat identitas pasien | Sudah dijaga pengujian yang ada |
| Penolakan beralasan terkendali | Alasan bebas tidak diterima |
| Batas kritis terlindungi | Perubahannya memerlukan persetujuan klinis dan seluruhnya berriwayat |
| Riwayat tidak dapat diubah | Seluruh perpindahan status tersimpan permanen |

### Kebutuhan non-fungsional

| Aspek | Ketentuan |
|---|---|
| Konkurensi | Dua petugas bertindak bersamaan atas objek yang sama, hanya satu berhasil |
| Idempotensi | Penetapan layak berulang tidak menggandakan fakta |
| Jejak audit | Setiap perpindahan material menghasilkan satu baris permanen |
| Privasi | Kolom bertanda sensitif tidak masuk logger |
| Penghapusan | Penandaan `IsDelete`, bukan penghapusan baris |

---

## 12. Skenario UAT

Setiap epic `MUST HAVE` memiliki sekurang-kurangnya satu jalur berhasil dan satu jalur gagal.

| Epic | Jalur | Skenario | Hasil yang diharapkan |
|---|---|---|---|
| `EPIC-LAB-01` | Berhasil | dr. Rina menandai pesanannya cito | Pesanan bertanda cito; waktu dan pelaku tercatat |
| `EPIC-LAB-01` | **Gagal** | dr. Budi menandai cito pesanan milik dr. Rina | Ditolak; pesan menyebut hanya dokter pemesan yang boleh |
| `EPIC-LAB-02` | Berhasil | Satu tabung serum menopang Fungsi hati dan Fungsi ginjal, dinyatakan layak | Satu barcode; dua pemeriksaan menjadi layak tagih |
| `EPIC-LAB-02` | **Gagal** | Petugas menolak Fungsi hati saja pada tabung berisi dua pemeriksaan | Ditolak; pesan menjelaskan penolakan berlaku untuk seluruh pemeriksaan pada wadah itu |
| `EPIC-LAB-03` | Berhasil | Kepala instalasi membuat tiga baris batas Hemoglobin: pria dewasa, wanita dewasa, anak | Ketiganya tersimpan dan berlaku bersamaan |
| `EPIC-LAB-03` | **Gagal** | Kepala instalasi mengubah batas kritis Kalium dari 6,0 menjadi 8,0 lewat simpan biasa | Ditolak; batas tetap 6,0; diarahkan ke jalur pengajuan |
| `EPIC-LAB-04` | Berhasil | Pesanan cito IGD masuk saat 14 pesanan rutin menunggu | Pesanan cito berada di urutan pertama daftar kerja |
| `EPIC-LAB-04` | **Gagal** | Pesanan cito Kalium berbatas 60 menit belum selesai setelah 80 menit | Muncul pada daftar pantau keterlambatan dengan kelebihan 20 menit |
| `EPIC-LAB-05` | Berhasil | Wadah dua pemeriksaan Rp150.000 dan Rp120.000 dinyatakan layak | Dua fakta terbit dengan salinan tarif masing-masing; total rujukan Rp270.000 |
| `EPIC-LAB-05` | **Gagal** | Petugas menekan tombol menyatakan layak dua kali | Jumlah fakta tetap dua, bukan empat |
| `EPIC-LAB-06` | Berhasil | Kepala instalasi menambah alasan "Sampel tidak diberi label" | Alasan tersimpan dan langsung dapat dipakai |
| `EPIC-LAB-06` | **Gagal** | Kepala instalasi mengubah penanda kesalahan internal | Ditolak; pesan menjelaskan penanda itu menentukan siapa menanggung biaya |
| `EPIC-LAB-07` | Berhasil | Petugas membuka layar penolakan wadah berisi dua pemeriksaan | Kedua pemeriksaan terlihat, dan peringatan muncul sebelum penolakan dikonfirmasi |
| `EPIC-LAB-07` | **Gagal** | Pengguna tanpa kewenangan membuka layar batas nilai | Tombol tindakan tersembunyi atau nonaktif, bukan gagal saat ditekan |

---

## 13. Definition of Done

Setiap butir dapat dijawab "ya" atau "belum" beserta buktinya.

| No | Butir | Bukti yang diminta |
|---:|---|---|
| 1 | Seluruh FR pada epic `MUST HAVE` terpenuhi | Daftar FR dengan tautan ke commit atau berkas |
| 2 | Seluruh acceptance criteria AC-10 sampai AC-13, AC-17, AC-18, AC-24 sampai AC-26, AC-28, AC-33 sampai AC-38 lulus | Laporan hasil pengujian |
| 3 | Tiga puluh satu pengujian yang sudah ada tetap lulus setelah penyesuaian | Keluaran test runner |
| 4 | Setiap jalur gagal pada bagian 12 benar-benar ditolak sistem | Laporan hasil pengujian |
| 5 | `LAB-OPEN-012` sudah dijawab sebelum migration pemisahan dijalankan | Catatan jumlah baris `TrxLabSpecimen` di lingkungan sasaran |
| 6 | Migration pemisahan tidak memutus tautan `BilChargeLines.SourceItemId` | Pengujian migration |
| 7 | Data master awal alasan penolakan dan batas nilai sudah terisi | Cuplikan isi tabel di lingkungan sasaran |
| 8 | Batas kritis pada data master awal sudah disahkan pihak klinis | Dokumen pengesahan |
| 9 | Kewenangan baru terdaftar otomatis dan menolak pengguna tanpa hak | Uji `403` pada tiap endpoint baru |
| 10 | Kolom bertanda sensitif tidak muncul pada log | Cuplikan log |
| 11 | Tidak ada kolom maupun method finansial pada modul Laboratorium | Pengujian yang sudah ada tetap lulus |
| 12 | Utang teknis struktur folder **tidak** dirapikan diam-diam | Tinjauan perubahan berkas |
| 13 | Seluruh layar menangani muat, kosong, gagal, kirim ganda, dan `403` | Tinjauan tampilan |

---

## 14. Urutan Pengiriman

Diurutkan menurut ketergantungan, bukan tanggal.

| Gelombang | Isi | Kenapa urutan ini | Prasyarat |
|---|---|---|---|
| **`MVP-0`** | `EPIC-LAB-03` batas nilai, `EPIC-LAB-06` alasan penolakan, `EPIC-LAB-09` katalog dan harga | Ketiganya **murni penambahan atau penyajian** — tidak menyentuh satu baris pun kode yang sudah berjalan. `EPIC-LAB-09` bahkan nol tabel baru | `LAB-COORD-005` untuk kolom disiplin |
| **`MVP-1`** | `EPIC-LAB-08` pendaftaran pasien, `EPIC-LAB-01` cito dan duplo | Pendaftaran adalah hulu alur; cito melekat pada pemeriksaan yang dibuat di situ | `LAB-COORD-003`, `LAB-COORD-004` |
| **`MVP-2`** | `EPIC-LAB-02` pemisahan wadah dan pemeriksaan, `EPIC-LAB-05` fakta per pemeriksaan | Satu perubahan struktural yang tidak dapat dipisah; fakta mengikuti satuan baru | **`LAB-OPEN-012` wajib dijawab lebih dulu** |
| **`MVP-3`** | `EPIC-LAB-04` daftar kerja, `EPIC-LAB-10` monitoring per disiplin | Keduanya membutuhkan penanda cito dari `MVP-1` dan satuan pekerjaan dari `MVP-2` | `MVP-1`, `MVP-2` |
| **`MVP-4`** | `EPIC-LAB-07` layar Laboratorium | Layar hanya dapat dibangun setelah perilaku backendnya pasti | `MVP-0` sampai `MVP-3` |
| **`MVP-5a`** | `EPIC-LAB-11` bagian yang bebas hambatan — jenis specimen, volume, waktu penerimaan, Qty, titik kunci, dan menu Penerimaan Sampling/Specimen | Ditambahkan 2026-09-14. Berdiri sebagai gelombang tersendiri agar penahan `LAB-REQ-005` tidak menular ke gelombang yang sudah siap jalan | `MVP-2`, `MVP-4`, dan lima baris satuan `MstMeasurement` dari Master Data |
| **`POST-MVP`** | Slice `S1b`, `S2b`, `S4`, `S4b`, `S4c`, `S5`, `S6`, `S8`, `S9`, `S16`, `S17`, `S18`, `S19` | Seluruhnya masih terblokir pihak di luar modul atau belum diputuskan | `LAB-SIGN-001`, `LAB-P0-001` sampai `LAB-P0-008`, `LAB-COORD-001`, `LAB-COORD-002`, `LAB-AMD-001` |

> **`FR-11.9` dan `FR-11.10` sengaja tidak muncul pada tabel di atas.** Keduanya berstatus
> `OPEN DECISION`, dan kontrak PRD melarang epic berstatus itu masuk gelombang pengiriman mana
> pun. Keduanya dicatat pada bagian 16.6 sebagai **pekerjaan yang belum dijadwalkan**, dan baru
> memperoleh gelombang setelah `LAB-REQ-005` dijawab.

**Perubahan urutan sejak revision 1, dan alasannya.** `EPIC-LAB-09` katalog dan harga naik ke
`MVP-0` karena ternyata **nol tabel baru** — seluruhnya penyajian data milik Master Data. Ia
justru pekerjaan paling ringan dari seluruh gelombang, sekaligus yang paling cepat terlihat
manfaatnya oleh petugas.

`EPIC-LAB-08` pendaftaran ditempatkan sebelum pemisahan wadah karena ia **hulu alur** — tanpa
pendaftaran, pasien datang langsung tidak dapat dilayani sama sekali, sementara pemisahan wadah
hanya memperbaiki bentuk data yang sudah bekerja.

**Catatan tentang `MVP-3`.** Layar untuk kemampuan `MVP-0` sebenarnya dapat dibangun lebih awal
tanpa menunggu `MVP-1`, karena batas nilai dan alasan penolakan tidak tersentuh pemisahan. Bila
rumah sakit membutuhkan hasil terlihat lebih cepat, pemecahan itu sah dan tidak menimbulkan
pekerjaan ulang.

---

## 15. Pertanyaan Terbuka Sebelum Development Lock

| ID | Pertanyaan | Memblokir | Pemilik |
|---|---|:---:|---|
| `LAB-OPEN-012` | Berapa banyak data laboratorium yang sudah terisi di basis data produksi? | **Ya** — memblokir `MVP-1` | Pemilik repository backend + DBA |
| `LAB-OPEN-002` | ~~Di mana `BACKEND_ENGINEERING_CONTRACT.md` dan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` yang disebut `AGENTS.md`?~~ **Terjawab 2026-09-01** (`LAB-FACT-007`): `QuilvianEngineeringSkills/agents/rules/backend/engineering/`, keduanya masih berlaku | Tidak — **ditutup** | — |
| `LAB-OPEN-018` | Kapan suite Skill yang memuat `rules/backend/engineering/` dipublikasikan ke marketplace yang terpasang, sehingga rules root runtime memenuhi `AGENTS.md`? | **Ya** — memblokir seluruh implementasi backend | Pemilik repository backend + pemilik suite Skill |
| `LAB-OPEN-019` | Apakah lifecycle `LaboratoryManagement` pada registry dinaikkan dari `PLANNED` ke `ACTIVE`, sehingga `QBE-MOD-002` tidak lagi menahan entity `Lab*`? | **Ya** — memblokir seluruh slice yang membuat entity `Lab*` | Pemilik repository backend |
| `DEC-LAB-005` | Isi data awal batas nilai: pemeriksaan mana saja beserta angkanya, disahkan siapa | **Ya** — memblokir Definition of Done butir 7 dan 8 | Kepala instalasi + pihak klinis |
| `DEC-LAB-006` | Isi data awal alasan penolakan beserta penanda kesalahan internalnya | **Ya** — memblokir Definition of Done butir 7 | Kepala instalasi + Billing |
| — | Siapa pemegang kewenangan `LabCriticalBound : Approve` di rumah sakit ini | **Ya** — memblokir `EPIC-LAB-03` `FR-03.4` | Manajemen rumah sakit |

### Akibat bagi langkah berikutnya

Dokumen ini berstatus **`draft`** dan memuat pertanyaan terbuka yang ditandai memblokir.
Menurut kontrak keluaran, dokumen dengan keadaan seperti ini **tidak boleh** diteruskan ke
`/plan-module-delivery` sebelum kelimanya dijawab.

Yang perlu ditegaskan agar tidak disalahpahami: kelima pertanyaan itu **bukan** pertanyaan
desain. Desainnya sudah lengkap. Kelimanya adalah pertanyaan **kesiapan lapangan** — data,
dokumen tata kelola, dan penunjukan orang. Tidak satu pun akan mengubah arsitektur bila
dijawab.

---

## Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 3 | 2026-09-09 | Penahan bagian 7 dikoreksi: `LAB-COORD-001` dan `LAB-COORD-002` sudah `closed` sejak 2026-09-01 dan tidak lagi menahan `S5` maupun `S6`. Penahan `S5` yang sebenarnya diperjelas menjadi `LAB-P0-004` dan `LAB-OPEN-014`. Dicatat bahwa `LAB-SIGN-001` kini satu-satunya penahan `S4`, `S4b`, `S4c`, `S5`, dan `S6`, dan permintaan tanda tangannya diajukan sebagai `LAB-REQ-004` | `draft` |
| 2 | 2026-09-01 | Batas MVP diperluas ke hulu: dimulai dari pasien tiba di laboratorium, bukan dari pesanan dibuat. Tiga epic ditambahkan — `EPIC-LAB-08` pendaftaran, `EPIC-LAB-09` katalog dan harga, `EPIC-LAB-10` monitoring per disiplin. Gelombang pengiriman disusun ulang menjadi lima; `EPIC-LAB-09` naik ke `MVP-0` karena nol tabel baru | `draft` |
| 1 | 2026-09-01 | PRD ke MVP pertama. Tujuh epic dengan 30 functional requirement, 14 skenario UAT berpasangan berhasil dan gagal, 13 butir Definition of Done, dan empat gelombang pengiriman. Lima pertanyaan terbuka memblokir handoff ke perencanaan delivery | `draft` |

---

## 16. Amandemen 2026-09-14 — `EPIC-LAB-11` Penerimaan Sampling/Specimen

Menurunkan `LAB-DEC-038` sampai `LAB-DEC-042` dan `LAB-DEC-045` dari decision log revision 26.
Seluruh entity, status, hak akses, dan endpoint yang disebut di bawah **sudah tercatat** pada
`02-backend-architecture.md` bagian 11, `erd/data-dictionary.md` bagian 12, dan
`contracts/api-contract.md` amandemen `r7`.

### 16.1 Batas kemampuan — titik mulai dan titik akhir

| Batas | Isi |
|---|---|
| **Mulai** | Petugas laboratorium membuka menu `Penerimaan Sampling/Specimen` dan mengidentifikasi pasien rujukan luar atau pasien datang langsung |
| **Selesai** | Kelayakan wadah ditetapkan `Layak` atau `Tidak Layak`, daftar pemeriksaan terkunci, dan fakta kelayakan tagih terbit sebanyak baris pemeriksaannya |

**Di luar batas ini**, dan tetap milik alur yang sudah ada: pengisian hasil, validasi, dan
rilis hasil. Penerimaan berakhir tepat ketika pekerjaan analis dimulai.

### 16.2 `EPIC-LAB-11` — functional requirement

| ID | Kebutuhan | Kemampuan asal | Disposisi |
|---|---|---|---|
| `FR-11.1` | Jenis specimen dipilih dari daftar terkendali milik Laboratorium, dengan `Lainnya` yang wajib berketerangan | — | `MISSING / NEW` |
| `FR-11.2` | Pemakaian `Lainnya` terlihat pada daftar pantau kepala instalasi, yang dapat menaikkannya menjadi nilai tetap | — | `MISSING / NEW` |
| `FR-11.3` | Volume specimen tersimpan sebagai angka beserta satuannya, tanpa batas minimum maupun maksimum | — | `MISSING / NEW` |
| `FR-11.4` | Satuan volume dibaca dari `MstMeasurement` yang ber-`IsForLaboratory`, bukan dari daftar milik Laboratorium | `LAB-CAP-*` data induk Master Data | `EXISTING / REUSE` |
| `FR-11.5` | Waktu penerimaan fisik diisi petugas, terpisah dari `ReceivedAt` yang diisi server dan tidak dapat diubah | — | `EXTEND` |
| ~~`FR-11.6`~~ | ~~Qty pada layar memperbanyak baris pemeriksaan~~ | — | **`DICABUT`** `LAB-DEC-050` 2026-09-14 — terbukti tidak dapat dipenuhi; index unik `(SpecimenId, ProcedureId)` menolak baris kedua |
| `FR-11.7` | Daftar pemeriksaan terkunci saat kelayakan wadah ditetapkan — **hanya untuk penambahan**; pembatalan tetap terbuka (`LAB-DEC-049`) | `VAL-18` pada `LabExaminationService` | **`EXISTING / REUSE`** |
| `FR-11.8` | Menu `Penerimaan Sampling/Specimen` berdiri sendiri; layar `lab-orders` yang ada tidak berubah perilakunya | Layar lab pada `9cd4cd03f` | `EXTEND` |
| `FR-11.9` | Petugas dapat mengusulkan instansi perujuk baru tanpa menahan penerimaan pasien | — | **`OPEN DECISION`** |
| `FR-11.10` | Metode pembayaran ditampilkan baca-saja untuk jalur rujukan | — | **`OPEN DECISION`** |

**`FR-11.7` perlu dibaca dengan teliti.** Ia berdisposisi `EXISTING / REUSE`, bukan
`MISSING / NEW`. `LabExaminationService.cs:123@466a7127` sudah menegakkannya sebagai `VAL-18`.
Pekerjaannya bukan membangun, melainkan **memeriksa bahwa jalur hapus memakai penjagaan yang
sama** dan menuliskan pengujian penjaganya (`T-55d`).

**`FR-11.9` dan `FR-11.10` berstatus `OPEN DECISION`**, sehingga menurut kontrak PRD keduanya
**tidak masuk gelombang pengiriman mana pun** sampai `LAB-REQ-005` dijawab.

### 16.3 Kemampuan yang ditunda beserta penggantinya

| Yang ditunda | Alasan | Yang dipakai selama menunggu |
|---|---|---|
| Pengusulan instansi perujuk (`FR-11.9`) | `LAB-COORD-006` — data induk perujuk tidak punya endpoint tulis sama sekali | `VAL-43` tetap berlaku: pendaftaran ditolak `422`, petugas menghubungi bagian data induk. **Jalan buntunya belum hilang** |
| Metode pembayaran (`FR-11.10`) | `LAB-COORD-007` — `Piutang Mitra` belum punya nilai pada `EncounterPaymentType` | Wilayah metode pembayaran pada layar menampilkan *belum dapat ditentukan* |
| Promo terhadap grand total | Di luar scope `LAB-DEC-037`; pemiliknya belum ditetapkan | Tidak ada. Grand total dihitung tanpa promo |
| Penerimaan uang tunai di laboratorium | Ditolak `LAB-DEC-037`; melanggar `RJ-BIL-GATE-DEC-003` | Pasien membayar lewat kasir seperti biasa |
| Batas volume minimal per jenis pemeriksaan | `LAB-DEC-001` menaruhnya di Rilis 2 sebagai bagian katalog mandiri | Petugas menilai kecukupan sampel lewat penetapan kelayakan |

Tabel ini ditulis apa adanya: dua baris pertama berarti **menu ini belum menyelesaikan masalah
yang melahirkannya**. Sampel dari klinik yang belum terdaftar masih tertahan di meja penerimaan.

### 16.4 Skenario UAT

**Jalur berhasil — `UAT-11.1` penerimaan rujukan luar:**

1. Petugas membuka menu Penerimaan Sampling/Specimen, mencari pasien dengan NIK, dan menemukannya.
2. Ia mengisi data pemeriksaan, memilih instansi perujuk **yang sudah ada di daftar**.
3. Ia mencatat wadah: jenis `Blood`, volume `3` `mL`, waktu penerimaan fisik kemarin pukul 21.10.
4. Ia memilih Hemoglobin, Leukosit, dan Trombosit.
5. Ia melihat tabungnya hanya cukup untuk dua, lalu **menghapus Trombosit** — berhasil.
6. Ia menetapkan `Layak`. Dua fakta kelayakan tagih terbit.
7. Percobaan menambah Trombosit sesudahnya **ditolak** dengan pesan `VAL-18`.

**Jalur berhasil — `UAT-11.2` dua pemeriksaan sejenis dipilih sebagai dua butir katalog:**

> **Diganti `LAB-DEC-050` pada 2026-09-14.** Skenario semula memakai Qty `2` pada Glukosa.
> Skenario itu terbukti mustahil: index unik `(SpecimenId, ProcedureId)` menolak baris kedua.

1. Petugas memilih **Glukosa Puasa** dan **Glukosa 2 Jam PP** — dua butir katalog yang berbeda.
2. Setelah tersimpan, layar detail menampilkan **dua baris**, masing-masing dengan nama,
   tarif, dan batas nilainya sendiri.
3. Analis mengisi baris pertama `96` dan baris kedua `143`. **Keduanya tersimpan utuh.**
4. Petugas mencoba menambahkan Glukosa Puasa untuk kedua kalinya pada wadah yang sama.
   **Ditolak** dengan pesan `VAL-07`.

Langkah 4 adalah inti skenario ini: ia membuktikan aturan yang membatalkan `LAB-DEC-038` memang
ditegakkan, bukan sekadar tertulis.

**Jalur gagal — `UAT-11.3` jenis specimen belum terdaftar:**

1. Sampel cairan kista datang pukul 21.00. Jenisnya belum ada di daftar.
2. Petugas memilih `Lainnya` dan menuliskan "cairan kista" pada keterangan.
3. **Penerimaan berhasil disimpan.** Tidak ada penolakan.
4. Keesokan hari kepala instalasi membuka daftar pantau, melihat "cairan kista" dipakai tiga
   kali dalam sebulan, lalu menaikkannya menjadi jenis tetap.

**Jalur gagal — `UAT-11.4` volume tanpa satuan:**

1. Petugas mengetik `5` pada volume lalu menekan simpan tanpa memilih satuan.
2. Ditolak dengan pesan "Pilih satuan volumenya." (`VAL-56`).

**Jalur gagal — `UAT-11.5` instansi perujuk belum terdaftar:**

1. Sampel dari Klinik Sehat Sentosa datang. Kliniknya belum ada di daftar.
2. Pendaftaran **ditolak** `422` `VAL-43`.
3. **Ini jalur gagal yang belum punya jalan keluar** — lihat 16.3. Petugas menghubungi bagian
   data induk, dan sampelnya menunggu.

`UAT-11.5` sengaja dicantumkan walaupun hasilnya kegagalan. Menyembunyikannya akan membuat
pembaca menyangka menu ini sudah utuh.

### 16.5 Definition of Done — `EPIC-LAB-11`

| Butir | Bukti yang menjawabnya |
|---|---|
| Tabel `LabSpecimenType` berdiri beserta unique parsial `Lainnya` | `T-M3` lulus |
| Lima kolom `LabSpecimen` berdiri dan baris lama tetap terbaca | `T-M1`, `T-M2` lulus |
| Tidak ada satu pun properti `Qty` atau `Quantity` pada model Laboratorium | `T-52b` lulus |
| Menambah jenis pemeriksaan yang sama dua kali pada satu wadah **ditolak** | `T-45a` lulus |
| Fakta kelayakan tagih terbit per baris pemeriksaan | `AC-37` yang sudah ada; tidak tersentuh amandemen |
| Jalur **batal** tetap terbuka sesudah kelayakan, dan layar mengatakannya | `T-55e` lulus |
| Specimen berjenis `Lainnya` **tidak pernah** tertahan | `T-59c` lulus |
| Tidak ada jalur kode yang membandingkan volume terhadap batas minimum | `T-63c` lulus |
| `ReceivedAt` tidak dapat diubah endpoint mana pun | `T-65a`, `T-65b` lulus |
| Wadah malam hari muncul pada laporan hari kedatangannya | `T-67a` lulus |
| Perhitungan keterlambatan cito tidak berubah | `T-17a` lulus |
| Seluruh pengujian layar lab yang sudah ada tetap lulus **tanpa disentuh** | `T-76a` lulus |
| Lima baris satuan `IsForLaboratory` terisi | Dikonfirmasi pemilik `master-data` — **bukan** dikerjakan Laboratorium |

Butir terakhir sengaja tidak dapat dijawab Laboratorium sendiri. Tanpa kelima baris itu, kolom
volume tidak dapat dipakai walaupun seluruh kode sudah benar.

### 16.6 Urutan pengiriman — gelombang `MVP-5`

Ditetapkan pemilik modul 2026-09-14. Berdiri **sebagai gelombang tersendiri**, bukan disisipkan
ke `MVP-1` maupun `MVP-2`.

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-5a`** | `FR-11.1` sampai `FR-11.5`, `FR-11.7`, dan `FR-11.8` — jenis specimen, volume, waktu penerimaan, titik kunci, dan menu. **`FR-11.6` dicabut** `LAB-DEC-050` | `MVP-2` untuk satuan pemeriksaan; `MVP-4` untuk pola layar. Lima baris `MstMeasurement` dari Master Data |
| **belum dijadwalkan** | `FR-11.9` dan `FR-11.10` | **`LAB-REQ-005` dijawab.** Keduanya berstatus `OPEN DECISION`, sehingga **tidak diberi gelombang** sesuai kontrak PRD |

**Kenapa `FR-11.9` dan `FR-11.10` tidak diberi nama gelombang sama sekali.** Memberi nomor
gelombang kepada pekerjaan yang belum diputuskan membuatnya terlihat terjadwal. Ia akan masuk
rencana kapasitas, dihitung dalam perkiraan, dan pada akhirnya dikerjakan seseorang yang
menyangka keputusannya sudah ada. Selama disposisinya `OPEN DECISION`, keduanya tetap tanpa
gelombang.

**Kenapa gelombang tersendiri, bukan disisipkan.** Penahan `LAB-REQ-005` adalah penahan milik
modul lain. Bila `FR-11.9` dan `FR-11.10` disisipkan ke `MVP-1` atau `MVP-2`, kedua gelombang
itu ikut tertahan menunggu jawaban yang tidak dipegang Laboratorium — termasuk pekerjaan di
dalamnya yang sebenarnya sudah siap jalan. Memisahkannya menjaga penahan tetap berada pada
bagian yang memang tertahan.

### 16.6b Gerbang menuju `plan-module-delivery`

Kontrak PRD menyatakan dokumen dengan pertanyaan memblokir yang belum terjawab **tidak boleh
diteruskan** ke perencanaan delivery. Keadaan `EPIC-LAB-11` pada 2026-09-14:

| Bagian | Pertanyaan memblokir | Boleh direncanakan |
|---|---|---|
| `FR-11.1`..`FR-11.5`, `FR-11.7`, `FR-11.8` (`MVP-5a`) | Tidak ada yang menghalangi perancangan task. `FR-11.6` dicabut `LAB-DEC-050` | **Ya** |
| `FR-11.9`, `FR-11.10` | `LAB-COORD-006`, `LAB-COORD-007` | **Tidak** |
| Kolom volume di dalam `MVP-5a` | Lima baris `MstMeasurement` belum diisi | Task boleh disusun; **pengujiannya belum dapat dijalankan** sampai barisnya ada |

Perencanaan `MVP-5a` karena itu boleh berjalan, dengan satu batas yang harus tertulis pada
roadmapnya: task kolom volume berstatus *menunggu data, bukan menunggu kode* — pola yang sama
dengan `FE-LAB-05` yang layarnya selesai 2026-09-07 tetapi verifikasi manualnya tertahan
karena daftar perujuk kosong.

### 16.7 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir |
|---|---|---|
| `LAB-COORD-006` | Pengelolaan data induk instansi perujuk beserta status menunggu persetujuan | **`MVP-5b`** |
| `LAB-COORD-007` | Nilai `EncounterPaymentType` baru untuk piutang mitra | **`MVP-5b`** |
| `LAB-OPEN-024` | Umur usulan, akibat penolakan, dan wewenang penggabungan | `MVP-5b` tahap implementasi |
| Pengisian `MstMeasurement` | Lima baris satuan ber-`IsForLaboratory` | **`MVP-5a`** — memblokir kolom volume, bukan seluruh gelombang |

Tiga yang pertama diajukan sebagai `LAB-REQ-005` pada 2026-09-14. Yang keempat **belum
diajukan** dan perlu dikoordinasikan terpisah dengan pemilik `master-data`.

---

## 17. Amandemen 2026-09-15 — `EPIC-LAB-12` Konfirmasi Pesanan dan Pembatalan Beralasan

**Dasar bukti:** rekonsiliasi putaran 2 atas artifact "Module Artifact - Laboratorium"
(`05-evidence-reconciliation.md` bagian 10). **Dasar keputusan:** `LAB-DEC-061` dan
`LAB-DEC-063`, disetujui pemilik modul 2026-09-15.

### 17.1 Kenapa epic ini berdiri sendiri

Tiga menu pemeriksaan menampilkan kolom **Konfirmasi** dan **Status Pemeriksaan** yang memuat
`Terkonfirmasi` — dua hal yang selama ini tidak punya padanan sama sekali di sistem. `LAB-P0-002`
justru mencatatnya sebagai pertanyaan terbuka sejak 2026-09-01: di mana `Confirmed` berdiri.

Artifact menjawabnya, dan jawabannya membawa serta dua hal lain: **dokter pemeriksa** yang dipilih
saat konfirmasi, dan **alasan pembatalan** yang wajib.

### 17.2 Functional requirement

| ID | Kebutuhan | Turunan |
|---|---|---|
| `FR-11.12` | Petugas mengonfirmasi pesanan **satu kali**, memilih dokter pemeriksa, dan namanya tercatat sebagai konfirmator beserta waktunya | `LAB-DEC-061` |
| `FR-11.13` | Pembatalan pesanan **wajib beralasan**, dan hanya sah selama pesanan belum dikerjakan | `LAB-DEC-063` |

### 17.3 Batas rilis pertama

| Masuk | Tidak masuk |
|---|---|
| Status `Confirmed` beserta konfirmator, waktu, dan dokter pemeriksa | Konfirmasi menjadi **wajib** sebelum `Accepted` — tertahan `LAB-OPEN-027` |
| Endpoint konfirmasi dan layar pop-upnya | Status pembayaran mengunci tombol Proses — tertahan `LAB-COORD-010` |
| Pembatalan beralasan beserta batas statusnya | Aturan **koreksi** hasil — `LAB-P0-003` tetap terbuka untuk bagian itu |
| Print membuka preview lebih dulu | Alert order baru 10 detik |

### 17.4 Definition of Done — `EPIC-LAB-12`

1. `AC-94` sampai `AC-97` terpenuhi dan terbukti.
2. **`T-97c` terbukti**: jalur `Requested` → `Accepted` tanpa konfirmasi masih berjalan. Epic ini
   menambah tahap, bukan menutup jalur yang sudah ada.
3. **`T-97b` terbukti**: pesanan `Requested` dan `Confirmed` tetap dapat dibatalkan.
4. Konfirmator dan waktu konfirmasi **diturunkan server**, tidak pernah dari badan permintaan.
5. Nol permission baru; nol kolom pembayaran pada `LabOrder`.

> **Satu butir DoD sengaja berbentuk ketiadaan perubahan**, sama seperti `EPIC-LAB-11`. Epic ini
> mengandung satu-satunya pengetatan gelombang `MVP-5c` — `VAL-75` — dan pengetatan pada endpoint
> yang sedang dipakai adalah hal yang paling mahal bila tidak dihitung dampaknya lebih dulu.

---

## 18. Amandemen 2026-09-18 — `EPIC-LAB-13` Pengisian hasil Mikrobiologi dan Patologi Anatomi

Menurunkan `02-backend-architecture.md` bagian 14, `erd/` amandemen 2026-09-18, dan usulan
kontrak `LAB-API-v1` `r24`, `LAB-VAL-v1` `r7`, `LAB-PERM-v1` revision 6.

**Seluruh entity, status, permission, dan endpoint yang disebut di bawah sudah tercatat pada
ketiga dokumen itu.** Nol konsep lahir di dokumen ini.

### 18.1 Batas epic ini — titik mulai dan titik akhir

| Batas | Isi |
|---|---|
| **Titik mulai** | Sebuah pemeriksaan Mikrobiologi atau Patologi Anatomi sudah berdiri, wadahnya sudah dinyatakan layak, dan analis membuka layar pengisian hasil |
| **Titik akhir** | Hasilnya tersimpan dan dapat dibaca ulang. **Berhenti di situ** — nol validasi, nol rilis, nol pengiriman |

**Yang dianggap selesai:** analis dapat mengetik hasil kedua disiplin ke dalam sistem, dengan
organisme dan antibiotik terkendali. **Yang tidak berubah sama sekali:** hasilnya masih belum
dapat dinyatakan sah oleh siapa pun, sama seperti Patologi Klinik sejak 2026-09-17.

### 18.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| BR-23 bentuk ketiga | Pengisian hasil Mikrobiologi berstruktur | **`MISSING / NEW`** |
| BR-23 bentuk keempat | Pengisian laporan narasi Patologi Anatomi | **`MISSING / NEW`** |
| `LAB-DEC-084` | Data induk organisme dan antibiotik **beserta pengelolaannya** | **`MISSING / NEW`** |
| `LAB-DEC-027` | Perluasan `LabResultForm` menjadi empat bentuk | **`EXTEND`** |
| `S4a` / `BE-LAB-43` | Pola pengisian hasil, snapshot, dan pemisahan waktu | **`EXISTING / REUSE`** |

### 18.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-13.1` | Analis dapat mencatat status temuan `Normal`/`Positif`/`Negatif` pada pemeriksaan Mikrobiologi | `PUT /lab-examinations/{id}/result/microbiology` | `MISSING / NEW` |
| `FR-13.2` | Analis dapat menambah, menyunting, dan menghapus isolat, masing-masing menunjuk organisme dari daftar terkendali | Endpoint yang sama | `MISSING / NEW` |
| `FR-13.3` | Setiap isolat dapat memuat sejumlah baris kepekaan antibiotik berisi kadar, zona hambat, dan `R`/`I`/`S` | Endpoint yang sama | `MISSING / NEW` |
| `FR-13.4` | Hasil Mikrobiologi tanpa satu pun isolat **diterima** sebagai hasil yang sah | Endpoint yang sama, `isolates` kosong | `MISSING / NEW` |
| `FR-13.5` | Analis dapat mencatat makroskopik, mikroskopik, dan kesimpulan Patologi Anatomi; ketiganya wajib | `PUT /lab-examinations/{id}/result/pathology` | `MISSING / NEW` |
| `FR-13.6` | Kepala instalasi dapat menambah dan menonaktifkan organisme serta antibiotik | Grup Lab Organism dan Lab Antibiotic | `MISSING / NEW` |
| `FR-13.7` | Organisme atau antibiotik yang dinonaktifkan **tidak dapat dipakai pada baris baru**, tetapi hasil lama yang menunjuknya tetap terbaca utuh | `VAL-85`, `VAL-86`, `INV-31` | `MISSING / NEW` |
| `FR-13.8` | Sistem **menolak** pengisian lewat jalur yang tidak sesuai bentuk hasil pemeriksaan | `VAL-84` | `MISSING / NEW` |
| `FR-13.9` | **Nol status hasil** muncul pada basis data maupun jawaban API | `INV-29`, diuji sebagai ketiadaan | `MISSING / NEW` |

### 18.4 Skenario UAT

**Jalur berhasil — Mikrobiologi.** Analis membuka hasil kultur darah pasien Andi. Ia memilih
status temuan `Positif`, menambah isolat `Escherichia coli` dari daftar, lalu menambahkan tiga
baris kepekaan: Ceftriaxone zona 22 mm `S`, Ampicillin zona 8 mm `R`, Ciprofloxacin zona 17 mm
`I`. Ia menekan Simpan. Sistem menyimpan seluruhnya sebagai satu kesatuan, dan hasilnya terbaca
ulang persis seperti yang diketik.

**Jalur gagal — Mikrobiologi.** Analis menambahkan Ceftriaxone dua kali pada isolat yang sama.
Sistem menolak dengan `422` dan pesan *"Antibiotik ini sudah diuji pada kuman tersebut."*
(`VAL-87`). Tidak satu pun baris tersimpan sebagian.

**Jalur berhasil — Patologi Anatomi.** Patolog mengisi ketiga ruas narasi lalu menyimpan.
Hasilnya terbaca ulang utuh.

**Jalur gagal — Patologi Anatomi.** Patolog mengisi makroskopik dan mikroskopik, mengosongkan
kesimpulan, lalu menekan Simpan. Sistem menolak dengan `422` (`VAL-88`). **Tidak** disimpan
sebagai draft.

**Jalur gagal — data induk kosong.** Pada hari pertama, daftar organisme masih kosong. Analis
membuka layar hasil Mikrobiologi dan melihat keterangan *"Daftar organisme belum diisi. Hubungi
kepala instalasi."* — bukan pemilih kosong tanpa penjelasan.

**Jalur gagal — organisme dinonaktifkan.** Kepala instalasi menonaktifkan satu organisme yang
sudah dipakai pada hasil bulan lalu. Hasil lama **tetap terbaca utuh**; yang ditolak hanya
pemakaiannya pada baris baru (`FR-13.7`).

### 18.5 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | Usulan `LAB-API-v1` `r24`, `LAB-VAL-v1` `r7`, dan `LAB-PERM-v1` rev 6 **disetujui pemilik modul** | Ada tanda tangan pada ketiga dokumen kontrak |
| 2 | Empat tabel baru dan empat kolom `LabExamination` berdiri lewat migration | Migration berjalan dan dapat dimundurkan |
| 3 | Index unik `(LabMicrobiologyIsolateId, LabAntibioticId)` **parsial** — dibatasi `IsDelete = false` | Diperiksa langsung pada basis data, bukan pada niat |
| 4 | Kedua data induk **punya endpoint tulisnya** dan **sudah terisi** | Daftar organisme dan antibiotik tidak kosong |
| 5 | `VAL-83` sampai `VAL-91` ditegakkan | Setiap aturan punya bukti pemeriksaan |
| 6 | **Nol status hasil** bertambah pada `LabExaminationStatus` maupun jawaban API | Dibuktikan **terbalik**: pemeriksaan yang membuktikan ketiadaannya |
| 7 | **Nol tombol Validasi/Rilis** muncul pada kedua layar | Diperiksa pada layar berjalan |
| 8 | Ketiga ruas narasi Patologi Anatomi **tidak muncul** pada logger maupun layar non-klinis | Diperiksa pada log dan pada DTO |

> **Butir 6 dan 7 sengaja berbentuk ketiadaan**, sama seperti dua epic sebelumnya. Keduanya
> adalah hal yang paling mungkin ditambahkan implementer dengan niat baik — status terasa rapi,
> dan tombol Rilis terasa melengkapi layar. Keduanya **melanggar keputusan yang sudah diambil**,
> dan satu-satunya cara mencegahnya adalah menuliskan ketiadaannya sebagai syarat selesai.

### 18.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-6a`** | Dua data induk beserta pengelolaannya, lalu **pengisiannya** | Kontrak disetujui |
| **`MVP-6b`** | Pengisian hasil Patologi Anatomi | `MVP-6a` **tidak** menjadi prasyaratnya — PA nol menunjuk data induk |
| **`MVP-6c`** | Pengisian hasil Mikrobiologi | **Wajib sesudah `MVP-6a`**, termasuk pengisian datanya |
| **`POST-MVP`** | Lampiran gambar Patologi Anatomi; antibiogram; validasi dan rilis kedua disiplin | `DEC-LAB-016`; `DEC-LAB-011` |

> **`MVP-6b` sengaja ditempatkan sebelum `MVP-6c`, dan itu keputusan urutan yang berbasis
> risiko.** Patologi Anatomi tidak bergantung pada data induk mana pun, sehingga ia dapat selesai
> penuh tanpa menunggu siapa pun mengisi daftar organisme. Mikrobiologi **tidak bisa** — layar
> yang jadi tetapi daftarnya kosong adalah layar yang tidak dapat dipakai, dan itu keadaan yang
> sudah dua kali terjadi di modul ini lewat `LAB-COORD-006` dan `MST-POS-WRITE`.

### 18.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~Persetujuan `LAB-API-v1` `r24` dan dua kontrak penyertanya~~ | ✅ **Terjawab 2026-09-18** — ketiganya disetujui Yoga Aji Pratama. **Tidak lagi memblokir** | — |
| `DEC-LAB-016` — di mana gambar Patologi Anatomi disimpan | **Tidak** memblokir epic ini; memblokir lampiran gambarnya | Platform + pemilik modul |
| Siapa mengisi daftar organisme dan antibiotik, dan kapan | **Ya** untuk `MVP-6c` | Kepala instalasi + `DR-LAB-002` |
| `DEC-LAB-011` — pemegang kewenangan validasi | **Tidak** memblokir epic ini | Kepala instalasi + manajemen RS |

> ### ✅ Gerbang perencanaan terbuka — 2026-09-18
>
> Butir pertama terjawab: `LAB-API-v1` `r24`, `LAB-VAL-v1` `r7`, dan `LAB-PERM-v1` revision 6
> **disetujui** Yoga Aji Pratama pada 2026-09-18. **`EPIC-LAB-13` boleh diteruskan ke
> `/plan-module-delivery`.**
>
> **Dua butir sisa tetap terbuka dan keduanya bukan penahan epic ini:** `DEC-LAB-016` memblokir
> lampiran gambar Patologi Anatomi saja, dan `DEC-LAB-011` memblokir validasi/rilis yang memang
> di luar scope epic ini.
>
> **Satu butir tetap memblokir gelombang `MVP-6c`, dan ia bukan pekerjaan programmer:** siapa
> mengisi daftar organisme dan antibiotik, dan kapan. Layar Mikrobiologi dengan daftar kosong
> tidak dapat dipakai sama sekali — itu sebabnya `MVP-6b` ditempatkan lebih dulu.

---

## 19. Amandemen 2026-09-18 sore — `EPIC-LAB-13` bagian Patologi Anatomi DIRANCANG ULANG

> **Menggantikan `FR-13.5` dan gelombang `MVP-6b` pada bagian 18.** Bagian Mikrobiologi —
> `FR-13.1`..`FR-13.4`, `FR-13.7`, `FR-13.8`, gelombang `MVP-6a` dan `MVP-6c` — **tetap berlaku
> apa adanya**.

Menurunkan `LAB-DEC-085`..`LAB-DEC-094`, `LAB-DA-001` rev 7 A4, `02-backend-architecture.md`
bagian 15, dan usulan `LAB-API-v1` `r25`.

### 19.1 Batas yang berubah

| Bagian 18 (dicabut) | Bagian 19 (berlaku) |
|---|---|
| Hasil PA = tiga kolom pada `LabExamination` | Laporan PA **per pesanan**, tujuh tabel baru |
| `FR-13.5` tiga ruas wajib | Ruas **bergantung kategori**, kewajibannya dari data induk |
| Titik akhir: hasil tersimpan | Titik akhir: laporan tersimpan **dan dapat dinyatakan selesai** |

### 19.2 Functional requirement — menggantikan `FR-13.5`

| ID | Kebutuhan | Diuji lewat | Disposisi |
|---|---|---|---|
| `FR-13.10` | Dokter pemesan dapat menulis empat ruas konteks klinis pada pesanan PA, dan patolog membacanya | `PUT /lab-orders/{id}/pathology-context` | `MISSING / NEW` |
| `FR-13.11` | Kepala instalasi dapat mengelola parameter, kategori, keberlakuan, dan **pemetaan jenis pemeriksaan** | Grup Lab Pathology Master Data | `MISSING / NEW` |
| `FR-13.12` | Layar laporan menampilkan **hanya parameter yang berlaku** bagi kategori pesanan itu, **tanpa duplikasi** ketika beberapa kategori bertemu | `GET /lab-orders/{id}/pathology-report` | `MISSING / NEW` |
| `FR-13.13` | Patolog dapat menyimpan nilai parameter sebagian, lalu **menyelesaikan** laporan | `PUT` + `POST /finalize` | `MISSING / NEW` |
| `FR-13.14` | `Selesaikan` **ditolak** selama parameter wajib masih kosong, dan jawabannya **menyebut ruas mana saja** | `VAL-95` | `MISSING / NEW` |
| `FR-13.15` | Patolog dapat **membuka kembali** laporan yang sudah selesai, dengan alasan, dan jejaknya tersimpan | `POST /reopen` | `MISSING / NEW` |
| `FR-13.16` | `Waktu Efektif` dan `Waktu Issued` **ditampilkan sebagai turunan**, dan **tidak dapat diketik** | `INV-38` | `MISSING / NEW` |
| `FR-13.17` | Pesanan yang jenis pemeriksaannya **belum dipetakan** menampilkan sebab dan siapa yang mengaturnya — bukan formulir kosong | `VAL-100` | `MISSING / NEW` |
| ~~`FR-13.5`~~ | ~~Tiga ruas narasi wajib~~ | **Dicabut** — digantikan `FR-13.12` sampai `FR-13.14` | — |

### 19.3 Skenario UAT

**Jalur berhasil.** Satu pesanan PA memuat pemeriksaan Histologi **dan** IHK pada jaringan yang
sama. Layar menampilkan **satu** formulir: Makroskopik, Mikroskopik, Kesimpulan, sepuluh ruas
IHK — dan **`Anjuran` muncul sekali**, bukan dua kali. Patolog mengisi seluruhnya, menekan
`Selesaikan`. Laporan terkunci, `Waktu Issued` terisi sendiri.

**Jalur gagal — belum lengkap.** Patolog mengosongkan `Kesimpulan` lalu menekan `Selesaikan`.
Sistem menolak `422` **dan menyebut "Kesimpulan"** — bukan sekadar "laporan belum lengkap".

**Jalur gagal — belum dipetakan.** Hari pertama, pemetaan jenis pemeriksaan belum diisi. Patolog
membuka layar dan melihat *"Jenis pemeriksaan pada pesanan ini belum digolongkan… Hubungi kepala
instalasi."* — bukan formulir kosong tanpa sebab.

**Jalur gagal — sudah selesai.** Patolog mencoba menyunting laporan yang sudah `Selesaikan`.
Ditolak `409`; yang tersedia hanya `Buka Kembali`, dan itu menuntut alasan.

**Jalur gagal — parameter dinonaktifkan.** Kepala instalasi menonaktifkan satu parameter yang
sudah dipakai laporan bulan lalu. **Laporan lama tetap terbaca utuh**; yang ditolak hanya
pemakaiannya pada nilai baru.

### 19.4 Definition of Done — menggantikan butir PA pada 18.5

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `LAB-API-v1` `r25`, `LAB-VAL-v1` `r8`, `LAB-PERM-v1` rev 7 **disetujui** | Tanda tangan pada ketiga kontrak |
| 2 | Tujuh tabel berdiri; **nol `ALTER TABLE`** pada tabel yang sudah berisi data | Migration berjalan dan dapat dimundurkan |
| 3 | **Ketujuh index unik berbentuk PARSIAL** | Diperiksa pada definisi index di database |
| 4 | Tiga data induk **terisi** — kategori 4, parameter 15, keberlakuan 21 | Diperiksa isinya, bukan tabelnya |
| 5 | **Pemetaan jenis pemeriksaan terisi** untuk seluruh pemeriksaan PA di katalog | Diperiksa isinya |
| 6 | `VAL-92`..`VAL-102` ditegakkan; `VAL-95` **menyebut ruas yang kosong** | Bukti per aturan |
| 7 | **Nol kolom `IssuedAt`/`EffectiveAt`**, **nol kolom status hasil**, **nol kolom `Pathology*` pada `LabExamination`** | Dibuktikan **terbalik** |
| 8 | Isi laporan dan konteks klinis **tidak muncul** pada logger maupun DTO layar non-klinis | Diperiksa pada log dan pada DTO |

> **Butir 7 berbentuk ketiadaan rangkap tiga**, dan itu disengaja: ketiganya pernah dirancang
> lalu dicabut dalam hari yang sama. Yang pernah ditulis di dokumen paling mudah dibangun ulang
> oleh pelaksana yang membaca revisi lama.

### 19.5 Urutan pengiriman — menggantikan `MVP-6b`

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-6b1`** | Empat data induk PA beserta endpoint dan **pengisiannya** | Kontrak `r25` disetujui |
| **`MVP-6b2`** | Laporan PA, konteks klinis, dan jalurnya | `MVP-6b1` **termasuk pemetaannya terisi** |
| `POST-MVP` | Gambar, HL7, cetak bilingual, Informasi Specimen, validasi/rilis | `DEC-LAB-016`, `LAB-COORD-012`, `LAB-COORD-013`, `S2b`, `DEC-LAB-011` |

> **`MVP-6b1` dan `MVP-6b2` tidak boleh ditukar.** Layar laporan yang jadi sebelum pemetaan
> terisi akan menampilkan formulir kosong bagi **setiap** pesanan PA — dan itu bukan bug yang
> akan terlihat saat pengujian, sebab pengujiannya memakai data yang sengaja disiapkan.

### 19.6 Pertanyaan terbuka

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| Persetujuan `r25`, `r8`, rev 7 | **Ya** — seluruh bagian PA | Yoga Aji Pratama |
| Siapa mengisi pemetaan jenis pemeriksaan PA, dan kapan | **Ya** untuk `MVP-6b2` | Kepala instalasi + `DR-LAB-003` |
| `DEC-LAB-016`, `LAB-COORD-012`, `LAB-COORD-013`, `S2b` | **Tidak** — masing-masing satu bagian | Platform / pemilik modul |

---

## 20. Amandemen 2026-09-24 — `EPIC-LAB-14` Perluasan hasil Patologi Klinik dan perbaikan `S4b`

Menurunkan `02-backend-architecture.md` bagian 19, `03-frontend-architecture.md` amandemen
2026-09-24, `erd/data-dictionary.md` bagian 16, dan usulan kontrak `LAB-API-v1` `r33`,
`LAB-VAL-v1` `r11`, `LAB-PERM-v1` revision 10, `LAB-STATE-v1` `r4`. Keputusannya berasal dari
amendment pass putaran 14 dan closure pass putaran 15 (decisions rev 71).

**Seluruh entity, permission, dan endpoint yang disebut di bawah sudah tercatat pada dokumen
itu.** Nol konsep lahir di sini. **Nol tabel dan nol kolom baru.**

### 20.1 Batas epic ini — titik mulai dan titik akhir

| Batas | Isi |
|---|---|
| **Titik mulai** | Order Patologi Klinik atau Mikrobiologi sudah berdiri dan wadahnya layak; analis membuka halaman hasil order itu |
| **Titik akhir** | Setiap pemeriksaan tersimpan sebagai Draft atau Final, dengan penanda `L`/`H` dan catatan konsultasi bila ada. **Berhenti di situ** — nol validasi, nol rilis, nol pengiriman |

**Yang dianggap selesai:** analis Patologi Klinik mengisi seluruh pemeriksaan satu order pada
satu halaman dan menyatakannya selesai per pemeriksaan; hanya analis yang dapat menulis hasil;
dan hasil yang sudah Final — Patologi Klinik maupun Mikrobiologi — tidak dapat berubah tanpa
Reopen. **Yang tidak berubah:** hasil masih belum dapat dinyatakan sah oleh siapa pun.

### 20.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P14-01` | Analis mengisi hasil Patologi Klinik, pengisi tercatat otomatis | **`EXISTING / REUSE`** |
| `CAP-P14-02` | Hanya pemegang izin hasil yang menulis hasil | **`EXTEND`** — resource turunan baru |
| `CAP-P14-03` | Draft, Final, Reopen per pemeriksaan untuk Patologi Klinik | **`EXTEND`** — logika Mikrobiologi dipakai ulang |
| `CAP-P14-04` | Hasil Final tidak dapat ditimpa | **`EXTEND`** — perbaikan atas yang sudah berdiri |
| `CAP-P14-08` | Konsultasi Patologi Klinik | **`EXTEND`** — kolom sudah ada |
| `CAP-P14-17` | Penanda `L`/`H` berhuruf | **`EXTEND`** |
| `CAP-P14-18` | Halaman hasil Patologi Klinik per order tanpa modal | **`MISSING / NEW`** |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Validasi, rilis, antrean validasi, *Kembalikan ke analis* | `DEC-LAB-011` `BLOCKING`; `LAB-COORD-016` | Tidak ada pengganti di sistem: hasil belum sah dan **tidak dikirim** ke mana pun — keadaan yang sama dengan hari ini, tidak ada yang hilang |
| Penanda `KRITIS` Patologi Klinik | `S5` — `LAB-P0-004` | Pelaporan nilai kritis tetap berjalan di luar sistem sesuai prosedur yang berlaku hari ini |
| Label order *Selesai* | Bergantung rilis | Daftar pantau menampilkan keadaan per pemeriksaan |

### 20.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-14.1` | Mengisi hasil, Final, Reopen, dan mencatat konsultasi hanya dapat dilakukan pemegang `LabExaminationResult : Update` | `AC-221`, `AC-222` | `EXTEND` |
| `FR-14.2` | Batal, cito, dan duplo tetap memakai `LabExamination : Update`; dokter pemesan tetap dapat menandai cito | `AC-221` | `EXISTING / REUSE` |
| `FR-14.3` | Menyimpan hasil Patologi Klinik atau Mikrobiologi yang sudah Final ditolak `409`, tanpa perubahan setengah jalan | `VAL-120`, `AC-225` | `EXTEND` |
| `FR-14.4` | Mencatat konsultasi pada hasil Final ditolak `409` | `VAL-121`, `AC-226` | `EXTEND` |
| `FR-14.5` | Final, Reopen, dan konsultasi tersedia bagi Patologi Klinik lewat route netral disiplin; Patologi Anatomi ditolak | `r33` 28.2, `VAL-122`, `AC-196`, `AC-197`, `AC-214` | `EXTEND` |
| `FR-14.6` | Route `/result/microbiology/finalize`, `/reopen`, `/consultation` dicabut; halaman Mikrobiologi beralih ke route netral **pada rilis yang sama** | `r33` 28.4 | `EXTEND` — memecah kompatibilitas, butuh persetujuan eksplisit |
| `FR-14.7` | Seluruh pemeriksaan Patologi Klinik yang tidak batal pada satu order terbaca dalam satu panggilan | `GET /by-order/{labOrderId}/results`, `VAL-123`, `AC-234` | `MISSING / NEW` |
| `FR-14.8` | Hasil angka di luar rujukan tampil dengan huruf `L` atau `H` di layar | `referenceFlag`, `AC-219` | `EXTEND` |
| `FR-14.9` | Hasil pilihan di luar rujukan tampil sebagai teks | `referenceFlag = OutOfReference` | ✅ **Diputuskan 2026-10-01 — `LAB-DEC-165`:** `+2 — Di luar rujukan`; masuk gelombang `MVP-8c` lewat `FE-LAB-36`. *Semula `OPEN DECISION` (19.10 butir 2)* |
| `FR-14.10` | Hasil Patologi Klinik diisi pada halaman per order; Final per pemeriksaan tidak mengunci baris lain; isian baris lain tidak hilang | `AC-234`..`AC-237` | `MISSING / NEW` |
| `FR-14.11` | Dialog isi hasil pada Daftar Kerja dicabut; baris membuka halaman order | `AC-235` | `EXTEND` |
| `FR-14.12` | Halaman Mikrobiologi menampilkan `409` dan `403` secara terbaca tanpa menghilangkan isian | `AC-228` | `EXTEND` |
| `FR-14.13` | Kebijakan izin hasil bagi jabatan analis terpasang dalam jendela rilis yang sama | `AC-223`, `02-backend-architecture.md` 19.7 | `MISSING / NEW` — langkah rilis, bukan kode |

### 20.4 Skenario UAT

**Jalur berhasil — halaman Patologi Klinik.** Analis Sari membuka order Andi dari Daftar Kerja
dan melihat 18 pemeriksaan pada satu tabel. Ia mengisi Kalium 6,4 — tampil `H 6,4` — dan
menekan Final pada baris itu. Hemoglobin masih dapat ia isi. Ia mengisi 17 baris sisanya, dan
menekan Final pada masing-masing.

**Jalur gagal — hasil Final ditimpa.** Rekan Sari, dari tab yang terbuka sejak sebelum Final,
mengirim Kalium 6,1. Sistem menjawab *"Hasil ini sudah dinyatakan selesai. Buka kembali lebih
dulu bila perlu diubah."* Kalium tetap 6,4, dan angka 6,1 masih terlihat di isian rekannya
untuk dibandingkan.

**Jalur gagal — bukan analis.** dr. Rina menandai Kalium cito — berhasil. Dari akun yang sama,
panggilan simpan hasil dijawab `403`, dan halaman order baginya tampil baca-saja.

**Jalur gagal — Mikrobiologi setengah jalan.** Hasil kultur urin Final dengan satu isolat dan
dua belas baris antibiogram. Simpan ulang dengan isolat pengganti ditolak `409`; basis data
tetap memuat satu isolat dan dua belas baris.

**Jalur gagal — disiplin keliru.** Petugas membuka order Mikrobiologi lewat halaman Patologi
Klinik. Sistem menjawab `422` dan halaman menawarkan tautan ke halaman Mikrobiologi.

**Jalur berhasil — Reopen.** Sari menekan Reopen pada Kalium dengan alasan *"Satuan salah
ketik"*, membetulkan, dan Final lagi. `ReopenCount` = 1 dan riwayatnya memuat alasan itu.

### 20.5 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `LAB-API-v1` `r33`, `LAB-VAL-v1` `r11`, `LAB-PERM-v1` revision 10, `LAB-STATE-v1` `r4` **disetujui pemilik modul**, termasuk perubahan route yang memecah kompatibilitas | Ada `approved_by`/`approved_at` pada keempatnya |
| 2 | Kelima tindakan hasil memakai `[AccessPermission("LabExaminationResult", "Update")]` berpasangan dengan `[AccessAction]` | Startup Development lolos `PermissionRegistryValidator` |
| 3 | `VAL-120`..`VAL-123` ditegakkan | Setiap aturan punya bukti pemeriksaan |
| 4 | Jalur baca per order memakai **satu** kueri untuk seluruh baris | Diperiksa pada log kueri, bukan niat |
| 5 | Halaman Patologi Klinik per order berdiri; dialog Daftar Kerja **tidak ada lagi** | Diperiksa pada layar berjalan |
| 6 | Kebijakan izin hasil terpasang bagi jabatan analis **saja** | Daftar pemegang pada layar Akses Role; dokter pemesan tidak ada di dalamnya |
| 7 | **Nol kolom dan nol tabel baru**; **nol status hasil baru** | Dibuktikan **terbalik**: nol migration pada rilis ini |
| 8 | **Nol penanda `KRITIS`** dan **nol tombol Validasi/Rilis** pada kedua halaman | Diperiksa pada layar berjalan |
| 9 | **Nol route alias** `/result/microbiology/*` tersisa | Swagger tidak memuatnya |
| 10 | Kebijakan **tidak** disalin otomatis dari `LabExamination : Update` | Nol seeder atau migration kebijakan pada rilis ini |

> **Butir 7-10 sengaja berbentuk ketiadaan.** Keempatnya hal yang paling mungkin ditambahkan
> dengan niat baik: status terasa rapi, tombol Validasi melengkapi layar, alias route terasa
> aman, dan menyalin kebijakan terasa menghemat kerja admin. Yang terakhir **membuka kembali**
> `LAB-CONFLICT-012`.

### 20.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-8a`** | **Perbaikan yang sudah berdiri:** izin hasil pada lima tindakan, penjaga Final Mikrobiologi, route netral, dan halaman Mikrobiologi beralih — **backend dan frontend dirilis bersama**, disusul langkah kebijakan 19.7 | Kontrak disetujui; `UNK-P14-01` dibaca admin sebelum rilis |
| **`MVP-8b`** | Backend perluasan Patologi Klinik: penjaga Final `PUT /result`, penjaga disiplin, jalur baca per order, `referenceFlag` | `MVP-8a` |
| **`MVP-8c`** | Frontend halaman Patologi Klinik per order; dialog Daftar Kerja dicabut | `MVP-8b` |
| **`POST-MVP`** | Validasi dan rilis (`S4`/`S4d`), *Kembalikan ke analis*, kewenangan dari kredensial Human Resource; penanda `KRITIS` (`S5`) | `DEC-LAB-011`; `LAB-COORD-016`; `LAB-P0-004` |

> **`MVP-8a` sengaja didahulukan, dan itu keputusan berbasis risiko.** Isinya menutup dua celah
> pada kode yang **sudah berdiri** — dokter pemesan dapat menulis hasil, dan hasil Final dapat
> ditimpa. Keduanya tetap terbuka selama `MVP-8a` belum rilis, sedangkan `MVP-8b` dan `MVP-8c`
> hanya menambah kemampuan. `FR-14.9` **tidak masuk gelombang mana pun** sampai teksnya
> disetujui.

### 20.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~Persetujuan `r33`, `r11`, revision 10, dan `r4`~~ | ✅ **Terjawab 2026-09-24** — keempatnya disetujui Yoga Aji Pratama. **Tidak lagi memblokir** | — |
| ~~Persetujuan pencabutan tiga route Mikrobiologi (19.10 butir 1)~~ | ✅ **Terjawab 2026-09-24** — disetujui bersama `r33`. `FR-14.6` berlaku | — |
| Teks penanda hasil pilihan di luar rujukan (19.10 butir 2) | ~~**Ya** untuk `FR-14.9` saja~~ ✅ **Terjawab 2026-10-01** — `LAB-DEC-165` | Yoga Aji Pratama |
| Jabatan mana yang analis — `UNK-P14-01` | **Ya** untuk **rilis** `MVP-8a`, bukan pengembangannya | Admin sistem + kepala instalasi |
| `DEC-LAB-011`, `LAB-COORD-016` | **Tidak** memblokir epic ini. *`DEC-LAB-011` dijawab sebagian 2026-09-24 (`LAB-DEC-150`); sisanya `LAB-REQ-014`* | dr. Bima Prasetya, Sp.PK; pemilik `human-resource` |

> ### ✅ Gerbang perencanaan terbuka — 2026-09-24
>
> `LAB-API-v1` `r33`, `LAB-VAL-v1` `r11`, `LAB-PERM-v1` revision 10, dan `LAB-STATE-v1` `r4`
> **disetujui** Yoga Aji Pratama pada 2026-09-24, **termasuk** pencabutan tiga route Mikrobiologi.
> **`EPIC-LAB-14` boleh diteruskan ke `/plan-module-delivery`** untuk `MVP-8a`, `MVP-8b`, dan
> `MVP-8c`.
>
> **Yang tetap di luar gelombang mana pun:** ~~`FR-14.9` — teks penanda hasil pilihan — sampai
> teksnya disetujui~~ — **disetujui 2026-10-01 (`LAB-DEC-165`)**, dikerjakan `FE-LAB-36`. **Yang menahan rilis, bukan pengembangan:** `UNK-P14-01`, jabatan mana yang
> analis, wajib dibaca admin sebelum `MVP-8a` dirilis.

---

## 21. Amandemen 2026-09-25 — `EPIC-LAB-15` Validasi dan rilis hasil Patologi Klinik (`S4`)

Menurunkan `02-backend-architecture.md` bagian 20, `03-frontend-architecture.md` amandemen
2026-09-25, `erd/data-dictionary.md` bagian 17, dan usulan kontrak `LAB-API-v1` `r34`,
`LAB-VAL-v1` `r12`, `LAB-PERM-v1` revision 11, `LAB-STATE-v1` `r5`, serta `LAB-INT-v1` `r4` —
**kelimanya disetujui 2026-09-25** (21.7). Keputusannya berasal dari decisions rev 74; arsitektur domainnya
`LAB-DA-001` rev 8 bagian A5, **`DOMAIN_ARCHITECTURE_READY` untuk desain saja**.

**Seluruh entity, permission, dan endpoint yang disebut di bawah sudah tercatat pada dokumen
itu.** Nol konsep lahir di sini.

> **Ini desain, bukan izin pakai.** Pemakaian nyata `S4` tertahan `DEC-LAB-011` sisa (pemvalidasi
> di luar jam kerja dr. Bima), `DEC-LAB-017` (bolehkah dipakai sebelum pelaporan kritis `S5`),
> `DEC-LAB-018` (siapa perilis), dan `LAB-COORD-016` (dua kode di katalog Human Resource). Epic ini
> dirancang supaya **kode boleh dibangun dan dideploy** tanpa membuka pemakaian: selama kebijakan
> dan penunjukan belum diberikan, tidak seorang pun dapat memvalidasi (`02-backend-architecture.md`
> 20.7).

### 21.1 Batas epic ini — titik mulai dan titik akhir

| Batas | Isi |
|---|---|
| **Titik mulai** | Hasil Patologi Klinik sudah **Final** di halaman hasil per order (`EPIC-LAB-14`) |
| **Titik akhir** | Hasil **dirilis**, tercatat pemvalidasi dan perilisnya beserta jabatan saat itu, dan **terdaftar sebagai dokumen di rekam medis** pasien. Order berlabel *Selesai* bila seluruh pemeriksaannya yang tidak batal sudah dirilis. **Berhenti di situ** — nol cetakan, nol pengiriman ke pasien, nol pelaporan nilai kritis, nol koreksi sesudah rilis |

**Yang dianggap selesai:** dokter berkewenangan laboratorium yang ditunjuk dapat memvalidasi hasil
Final; orang kedua yang ditunjuk dapat merilisnya; hasil yang keliru sebelum rilis dapat
dikembalikan beralasan; dan **tanpa penunjukan pada kredensial Human Resource, tidak seorang pun
dapat mengesahkan hasil** — termasuk admin.

### 21.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi | Kenapa wajib |
|---|---|---|---|
| `CAP-P14-06` | Validasi, rilis, antrean validasi, *Kembalikan ke analis* | **`MISSING / NEW`** | Tanpanya tidak satu pun hasil dapat dinyatakan sah |
| `CAP-P14-09` | Penunjukan per orang, per jenis, per disiplin — dari kredensial Human Resource, **fail-closed** | **`EXISTING / REUSE`** — data Human Resource dipakai apa adanya lewat adapter baca baru | Tanpanya kewenangan hanya per jabatan, bertentangan `LAB-DEC-022` |
| `CAP-P14-10` | Lapis jabatan calon pemvalidasi dan perilis | **`EXISTING / REUSE`** — tiga aksi baru lahir dari atribut | Tanpanya analis dapat memvalidasi (`LAB-DEC-150`) |
| `CAP-P14-07` | Daftar alasan koreksi dan pengembalian | **`MISSING / NEW`** — polanya siap | Tanpa isi, hasil tervalidasi yang keliru **tidak dapat dikembalikan** — analis tidak boleh Reopen sesudah validasi |
| Belum ber-ID di capability map — konsep `LAB-DC-058` (A5.4) | Daftar alasan pengecualian empat mata | **`MISSING / NEW`** | Tanpa isi, dokter tunggal pada malam hari **tidak dapat merilis** hasil yang ia validasi sendiri |
| `UNK-01`, dijawab `LAB-DEC-017` | Pendaftaran dokumen hasil ke rekam medis saat rilis | **`EXTEND`** — satu nilai `ClinicalDocumentKind`; service Rekam Medis dipakai apa adanya | `LAB-DEC-017`. **Catatan jujur:** kemampuan `RegisterSignedAsync` ditelusuri bagian 20, **belum** tercatat sebagai CAP pada capability map — impact scan berikutnya wajib menambahkannya |
| `CAP-P14-05` | Label order *Dalam Pemeriksaan*/*Selesai* | **`MISSING / NEW`** — ruas turunan | `AC-198`, `AC-199` |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Peringatan satu pemegang per shift (`LAB-DEC-022` butir 4) | Butuh data jadwal jaga yang sumbernya belum ditetapkan; bentuknya bergantung jawaban `DEC-LAB-011` sisa | Kepala instalasi memeriksa daftar pemegang kode pada layar kredensial Human Resource yang sudah ada, sebelum menyusun jadwal |
| Cetakan Patologi Klinik dengan *Validasi oleh* dan *Otorisasi oleh* | `S17`; `PRD1-OPEN-01` masih terbuka | Halaman hasil per order menampilkan kedua pengesah beserta penanda pengecualian |
| Validasi dan rilis Mikrobiologi dan Patologi Anatomi | `S4d`, `S4e` — pemegangnya belum ditetapkan (`DEC-LAB-011` sisa) | Hasil keduanya tetap berhenti di Final — keadaan yang sama dengan hari ini, tidak ada yang hilang |
| Pelaporan nilai kritis | `S5` | **Ditentukan `DEC-LAB-017`** — prosedur manual tertulis yang disahkan pihak klinis |
| **Koreksi sesudah rilis** | `S6` — `DEC-LAB-014`, `DEC-LAB-019` | **Belum ada.** Hasil yang sudah dirilis lalu ternyata keliru **tidak dapat diubah di sistem** sampai `S6`. Lihat pertanyaan terbuka 21.7 |

### 21.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-15.1` | Hasil Patologi Klinik **Final** dapat divalidasi oleh pemegang `LabExaminationResult : Validate` yang **ditunjuk** validasi Patologi Klinik; hasil Draft ditolak | `AC-196`, `AC-229`, `VAL-124`, `VAL-128` | `MISSING / NEW` |
| `FR-15.2` | Hasil **tervalidasi** dapat dirilis oleh pemegang `: Release` yang ditunjuk rilis Patologi Klinik, **per pemeriksaan** | `AC-198`, `AC-217`, `VAL-133` | `MISSING / NEW` |
| `FR-15.3` | Pengisi yang memvalidasi, atau pemvalidasi yang merilis, **wajib** memilih alasan pengecualian; hasil membawa penanda yang terlihat | `AC-01`, `AC-02`, `VAL-129`..`VAL-132` | `MISSING / NEW`. **Bunyi penandanya disetujui kata per kata 2026-09-25** (20.10 butir 5) |
| `FR-15.4` | Penolakan kewenangan **menyebut sebabnya**; data kewenangan kosong atau tidak terbaca **selalu menolak**; Laboratorium nol menulis ke Human Resource | `AC-230`..`AC-233`, `INT-07` | `MISSING / NEW` |
| `FR-15.5` | Setiap validasi menyimpan jabatan pemvalidasi saat itu; setiap rilis menyimpan jabatan perilis | `AC-239` | `MISSING / NEW` — jabatan perilis **usulan** 20.10 butir 1 |
| `FR-15.6` | Hasil tervalidasi yang belum dirilis dapat dikembalikan beralasan; riwayat validasinya tetap; hasil dirilis tidak dapat dikembalikan | `AC-205`..`AC-207` | `MISSING / NEW` |
| `FR-15.7` | Reopen ditolak sesudah validasi | `AC-197`, `VAL-136` | `EXTEND` |
| `FR-15.8` | Setiap rilis mendaftarkan **tepat satu** dokumen ke rekam medis; bila pendaftaran gagal, rilis batal seluruhnya | `INT-08`, `VAL-137` | `EXTEND` |
| `FR-15.9` | Antrean dua tahap — menunggu validasi dan menunggu rilis — dengan cito di atas; barisnya membuka halaman hasil order | `AC-196`, `VAL-139` | `MISSING / NEW` |
| `FR-15.10` | Order berlabel *Dalam Pemeriksaan* atau *Selesai* menurut rilis pemeriksaannya | `AC-198`, `AC-199` | `MISSING / NEW` |
| `FR-15.11` | Pemeriksaan yang sudah dirilis keluar dari Daftar Kerja dan dari daftar keterlambatan cito | `AC-17` | `EXTEND` |
| `FR-15.12` | Dua daftar alasan dikelola kepala instalasi lewat layar; penanda wajib catatan hanya oleh admin sistem; nol hapus | `VAL-140`..`VAL-142` | `MISSING / NEW` |
| `FR-15.13` | Pembatalan pemeriksaan yang hasilnya sudah dirilis ditolak | `VAL-143` | `EXTEND` — **arah sementara** sampai `DEC-LAB-019` |
| `FR-15.14` | Halaman hasil per order menampilkan pengesah, jabatannya, dan penanda pengecualian; tiga aksi per baris; pengisi diminta alasan **sebelum** mengirim | `LAB-FE-004`, `AC-02` | `EXTEND` |
| `FR-15.15` | Dua tindakan pada detik yang sama tidak dapat sama-sama berhasil | Uji konkurensi, `02-backend-architecture.md` 20.1 | `EXTEND` |
| `FR-15.16` | Kebijakan `Validate`/`Release`/`Return`, dua kode katalog, dan penunjukan terpasang | `02-backend-architecture.md` 20.7 | `MISSING / NEW` — **langkah rilis, bukan kode**; tertahan keempat penahan pemakaian |

### 21.4 Skenario UAT

**Jalur berhasil — validasi dan rilis dua orang.** Kalium 4,6 pasien rawat jalan sudah Final pukul
09.10. dr. Contoh membuka antrean *Menunggu Validasi*, membuka order itu, dan memvalidasi pukul
09.20. Perilis pagi membuka antrean *Menunggu Rilis* dan merilis pukul 09.25. Halaman hasil
menampilkan *Validasi oleh: dr. Contoh — Dokter Penanggung Jawab Laboratorium* dan *Otorisasi
oleh: {perilis}*; satu dokumen hasil laboratorium tercatat di rekam medis pasien. **Nama pada
skenario adalah samaran.**

**Jalur berhasil — dokter tunggal malam hari.** Kalium 7,2 pasien IGD Final pukul 02.10. dr.
Contoh — satu-satunya yang bertugas, memegang kode validasi **dan** rilis — memvalidasi pukul 02.12,
lalu merilis dengan alasan *Shift tunggal, tidak ada dokter lain bertugas*. Hasil membawa penanda
*"Dirilis oleh pemvalidasi sendiri"*.

**Jalur gagal — analis memvalidasi.** Analis Sari, yang namanya pernah tercatat pada daftar
lama, menekan Validasi lewat alamat endpoint. Sistem menjawab `403`. Kalium tetap Final.

**Jalur gagal — penunjukan ditangguhkan.** Bagian SDM menangguhkan penunjukan dr. Contoh pukul
10.00. Pukul 10.01 ia menekan Validasi dan membaca *"Penunjukan validasi Patologi Klinik Anda
sedang ditangguhkan."* Hasil tetap menunggu; tidak ada jalur pintas.

**Jalur gagal — sampel tertukar sesudah validasi.** Perilis menemukan tabung Hemoglobin tertukar
sebelum merilis. Ia menekan *Kembalikan ke analis* tanpa memilih alasan — ditolak. Ia memilih
*Sampel tertukar* — hasil kembali Draft, dan riwayat tetap menyebut siapa yang pernah
memvalidasinya.

**Jalur gagal — sudah dirilis.** Perilis mencoba mengembalikan Kalium yang sudah dirilis —
*"Hasil yang sudah dirilis hanya dapat diubah lewat koreksi."* Petugas mencoba membatalkan
pemeriksaan itu — juga ditolak.

**Jalur gagal — rekam medis menolak.** Rilis atas hasil yang kunjungannya tidak sah ditolak
dengan sebabnya; hasil tetap tervalidasi, dan **tidak ada** jejak rilis setengah jadi.

### 21.5 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `LAB-API-v1` `r34`, `LAB-VAL-v1` `r12`, `LAB-PERM-v1` revision 11, `LAB-STATE-v1` `r5`, dan `LAB-INT-v1` `r4` **disetujui pemilik modul**, termasuk kesepuluh butir `02-backend-architecture.md` 20.10 | Ada `approved_by`/`approved_at` pada kelimanya |
| 2 | Ketiga aksi memakai `[AccessPermission("LabExaminationResult", "Validate")]`, `"Release"`, dan `"Return"`, masing-masing berpasangan `[AccessAction]` | Startup Development lolos `PermissionRegistryValidator` |
| 3 | `VAL-124`..`VAL-143` ditegakkan | Setiap aturan punya bukti pemeriksaan pada `testing/acceptance-test-matrix.md` amandemen 2026-09-25 |
| 4 | Rilis dan pendaftaran rekam medis tersimpan dalam **satu** penyimpanan | Uji gagal `INT-08`: nol `ReleasedAt` ketika pendaftaran ditolak |
| 5 | Dua tindakan bersamaan menghasilkan satu `200` dan satu `409` | Uji konkurensi berpasangan |
| 6 | Kedua daftar alasan berisi **sekurang-kurangnya satu baris aktif** | Diperiksa pada layar data induk sebelum jendela rilis ditutup |
| 7 | **Nol status hasil baru**; **nol kolom** label order | Dibuktikan **terbalik** pada migration dan `LabExaminationStatus` |
| 8 | **Nol tabel penunjukan milik Laboratorium** dan **nol tulisan** ke tabel Human Resource | Tinjauan kode + `AC-232` |
| 9 | **Nol jalur pintas** saat data kewenangan kosong | Uji `VAL-128` kode belum ada di katalog: setiap validasi ditolak |
| 10 | **Nol tombol Validasi/Rilis di antrean** | Diperiksa pada layar berjalan |
| 11 | Kebijakan `Validate`, `Release`, `Return` **tidak** disalin dari `LabExaminationResult : Update` | Daftar pemegang pada layar Akses Role; nol analis di dalamnya |
| 12 | **Penahan pemakaian terjawab sebelum kebijakan diberikan:** `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016` | Keempatnya berstatus tertutup pada decision log |

> **Butir 7-11 sengaja berbentuk ketiadaan**, pola yang sama dengan `EPIC-LAB-14`. Kelimanya hal
> yang paling mungkin ditambahkan dengan niat baik: status terasa rapi, salinan penunjukan terasa
> lebih cepat, jalur pintas terasa menolong ketika data SDM belum lengkap, tombol di antrean
> terasa menghemat klik, dan menyalin kebijakan terasa menghemat kerja admin. **Tiga yang tengah
> membuat hasil pasien dapat disahkan orang yang tidak ditunjuk.**

### 21.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-9a`** | Backend fondasi: migration, kedua data induk alasan beserta endpoint-nya, `LabClinicalPrivilegeResolver` | `MVP-8` selesai; kontrak `EPIC-LAB-15` disetujui |
| **`MVP-9b`** | Backend tindakan: validasi, rilis beserta pendaftaran rekam medis, pengembalian, penjaga Reopen dan batal, antrean, `resultProgress`, penyesuaian Daftar Kerja | `MVP-9a` |
| **`MVP-9c`** | Frontend: kedua layar data induk, aksi dan pengesah pada halaman hasil per order, antrean validasi | `MVP-9b`; `MVP-8c` |
| **`MVP-9d`** | **Langkah rilis:** isi daftar alasan, dua kode katalog, penunjukan, kebijakan aksi | **`BLOCKED`** — `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016`; lihat juga 21.7 butir koreksi |
| **`POST-MVP`** | `S4d`, `S4e`, `S5`, `S6`, cetakan (`S17`), peringatan per shift | Penahan masing-masing |

> **`MVP-9a`..`MVP-9c` sengaja dapat dikerjakan sebelum penahan terjawab.** Jawaban keempat
> penahan menentukan **siapa** dan **kapan**, bukan **bentuk** (gerbang 0C.5). Yang tertahan
> hanya `MVP-9d` — dan karena resolver fail-closed, deploy `MVP-9a`..`MVP-9c` **tidak membuka**
> pemakaian sedikit pun.

### 21.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~Persetujuan kelima kontrak dan **kesepuluh butir** `02-backend-architecture.md` 20.10~~ | ✅ **Terjawab 2026-09-25** — disetujui Yoga Aji Pratama, termasuk butir 5 kata per kata dan butir 6 pilihan A (perilis). **Tidak lagi memblokir** | — |
| ~~**`LAB-CONFLICT-014`** — order `Completed` manual lewat `PUT /lab-orders/{id}/complete` versus label *Selesai* turunan~~ | ✅ **Terjawab 2026-09-25 — `LAB-DEC-154`**: order hanya `Completed` bila seluruh pemeriksaan tidak batal sudah dirilis. Yang kini menahan langkah 4 `MVP-9d` adalah **pembangunannya** — `FR-15.17` (bagian 23), kontraknya masih `draft` | — |
| ~~**Bolehkah `S4` dipakai sebelum koreksi `S6` berdiri**~~, dan prosedur apa yang berlaku bagi hasil yang sudah dirilis lalu ternyata keliru? | ✅ **Bagian pertama terjawab 2026-09-25 — `LAB-DEC-155`**: boleh; hasil resmi = Tervalidasi dan Dirilis. **Bagian kedua** dibuka sebagai **`LAB-OPEN-045`** — **diusulkan** menahan langkah 4 `MVP-9d` | Yoga Aji Pratama + `DR-LAB-001` |
| ~~`DEC-LAB-011` sisa, `DEC-LAB-018`~~ | ✅ **Terjawab 2026-09-25** — surat tertulis dr. Bima (`LAB-EVD-010`) → `LAB-DEC-152`, `LAB-DEC-153`: validasi di luar jam kerja oleh dokter lain yang ditetapkan pada disiplin yang sama; **perilis tidak wajib dokter**. Yang tersisa dari keduanya adalah **data** — nama pemegang tambahan dicatat di kredensial Human Resource saat `MVP-9d` | — |
| `DEC-LAB-017`, `LAB-COORD-016` | **Tidak** untuk pengembangan; **ya** untuk `MVP-9d` | Yoga Aji Pratama + `DR-LAB-001`; pemilik `human-resource` |
| **`LAB-OPEN-044`** — isi *aturan laboratorium* tentang calon perilis dan penetapnya | **Ya** untuk `MVP-9d` saja | dr. Bima Prasetya, Sp.PK |
| Dua pemegang validasi Patologi Klinik tercatat — `LAB-DEC-022` butir 3 sebagai syarat rilis (`LAB-DEC-152`) | **Ya** untuk `MVP-9d` saja | dr. Bima Prasetya, Sp.PK selaku penetap |
| `DEC-LAB-019` — batal sesudah rilis | **Tidak** — arah sementara `VAL-143` berlaku | Yoga Aji Pratama |
| `UNK-P14-03` — jabatan mana yang dokter berkewenangan laboratorium dan mana yang calon perilis | **Ya** untuk `MVP-9d` saja | Admin sistem + kepala instalasi |
| Isi awal kedua daftar alasan | **Ya** untuk `MVP-9d` saja | Kepala instalasi |

> ### ✅ Gerbang perencanaan terbuka — 2026-09-25
>
> `LAB-API-v1` `r34`, `LAB-VAL-v1` `r12`, `LAB-PERM-v1` revision 11, `LAB-STATE-v1` `r5`, dan
> `LAB-INT-v1` `r4` **disetujui** Yoga Aji Pratama pada 2026-09-25, beserta kesepuluh butir
> `02-backend-architecture.md` 20.10. **`EPIC-LAB-15` boleh diteruskan ke
> `/plan-module-delivery`** untuk `MVP-9a`..`MVP-9d`.
>
> **Yang tetap tertahan — rilis, bukan pengembangan:** `MVP-9d` menunggu `DEC-LAB-017`,
> `LAB-COORD-016`, `UNK-P14-03`, `LAB-OPEN-044`, dua pemegang validasi Patologi Klinik tercatat,
> isi awal kedua daftar alasan, dan — diusulkan — jawaban tentang pemakaian sebelum koreksi `S6`.
> `LAB-CONFLICT-014` wajib dijawab sebelum `MVP-9d`. *`DEC-LAB-011` sisa dan `DEC-LAB-018`
> tertutup 2026-09-25 lewat `LAB-DEC-152` dan `LAB-DEC-153`.*
>
> *Diperbarui 2026-09-25 malam:* `LAB-CONFLICT-014` **terjawab** `LAB-DEC-154` — kini yang menahan
> langkah 4 adalah **pembangunan** penjaganya (`FR-15.17`, bagian 23). Pertanyaan pemakaian sebelum
> `S6` terjawab sebagian `LAB-DEC-155`; sisanya **`LAB-OPEN-045`**, diusulkan menahan langkah 4.

---

## 22. Amandemen 2026-09-25 (kedua) — `EPIC-LAB-16` Validasi dan rilis hasil Mikrobiologi (`S4d-1`)

Menurunkan `02-backend-architecture.md` bagian 21, `03-frontend-architecture.md` amandemen
2026-09-25 (kedua), `erd/data-dictionary.md` bagian 18, dan usulan kontrak `LAB-API-v1` `r35`,
`LAB-VAL-v1` `r13`, `LAB-STATE-v1` `r6`, serta `LAB-INT-v1` `r5` — **keempatnya disetujui
2026-09-25** (22.7); `LAB-PERM-v1` revision 11 berlaku apa adanya. Arsitektur domain `LAB-DA-001` rev 9 bagian A6.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Nol konsep, nol tabel, nol kolom
baru.** Epic ini **memperluas `EPIC-LAB-15`**; ia tidak dapat dibangun sebelum `EPIC-LAB-15`.

### 22.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Hasil Mikrobiologi sudah **Final** di Halaman Hasil Mikrobiologi (`S4b`), dengan kualifikasi `Definitif` **atau kosong** |
| **Titik akhir** | Hasil **dirilis**, pengesahnya tercatat dan terbaca pada respons hasil, dan **satu** dokumen terdaftar di rekam medis. **Berhenti di situ** — nol rilis hasil `Sementara`, nol cetakan, nol pengiriman ke pasien, nol pelaporan kritis |

**Yang dianggap selesai:** dokter yang ditunjuk validasi Mikrobiologi dapat memvalidasi hasil
akhir; orang kedua yang ditunjuk dapat merilisnya; pemegang kewenangan Patologi Klinik **tidak**
dapat memvalidasi Mikrobiologi; hasil `Sementara` **tidak pernah** keluar lewat sistem.

### 22.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P14-06` | Validasi, rilis, antrean, *Kembalikan ke analis* — bagi Mikrobiologi | **`EXTEND`** — rancangan `EPIC-LAB-15` |
| `CAP-P14-09` | Penunjukan per disiplin dari kredensial Human Resource | **`EXISTING / REUSE`** — dua kode Mikrobiologi |
| `CAP-P14-12` | Penanda kritis Mikrobiologi yang sudah menyala | **`EXISTING / REUSE`** — tidak berubah; alasan `DEC-LAB-017` sejenis ikut menahan pemakaian |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Validasi dan rilis hasil `Sementara` | `DEC-LAB-020` — keputusan klinis `DR-LAB-002` | Hasil sementara disampaikan di luar sistem sesuai prosedur yang berlaku hari ini; **nol kemunduran** — hari ini tidak satu pun hasil Mikrobiologi dapat dirilis |
| Cetakan Mikrobiologi berisi pengesah | Belum ada komponen cetak Mikrobiologi — `S17` | Halaman hasil menampilkan kedua pengesah |
| Validasi dan rilis Patologi Anatomi | `DEC-LAB-021` | Laporan PA berhenti di Final seperti hari ini |

### 22.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-16.1` | Ketiga tindakan `EPIC-LAB-15` berlaku bagi Mikrobiologi dengan kode kewenangan **Mikrobiologi** | `AC-241`, `VAL-126` bunyi baru | `EXTEND` |
| `FR-16.2` | Hasil `Sementara` ditolak saat divalidasi maupun dirilis; hasil berkualifikasi kosong diterima | `VAL-144`; `ARCH-GAP-LAB-10` | `EXTEND` — perlakuan kualifikasi kosong **disetujui bersama kontrak** (21.10 butir 2) |
| `FR-16.3` | Isolat, antibiogram, status temuan, dan kualifikasi tidak berubah sesudah validasi | `INV-53`, `VAL-120` | `EXISTING / REUSE` |
| `FR-16.4` | Respons hasil Mikrobiologi memuat pengesah; kosong sebelum pengesahan | `AC-183`; `r35` 30.3 | `EXTEND` |
| `FR-16.5` | Satu dokumen rekam medis per pemeriksaan Mikrobiologi yang dirilis | `INT-08` | `EXTEND` |
| `FR-16.6` | Antrean memuat Patologi Klinik dan Mikrobiologi, tanpa hasil `Sementara` | `VAL-145` | `EXTEND` |
| `FR-16.7` | Label order Mikrobiologi *Dalam Pemeriksaan*/*Selesai* | `AC-199` | `EXTEND` |
| `FR-16.8` | Halaman Hasil Mikrobiologi menampilkan pengesah, penanda, dan tiga tindakan; Validasi tidak ditawarkan pada hasil `Sementara` | `LAB-FE-004` | `EXTEND` |
| `FR-16.9` | Dua kode Mikrobiologi di katalog, penunjukan dr. Nabila dan satu pemegang lain | `02-backend-architecture.md` 21.7 | `MISSING / NEW` — **langkah rilis** |

### 22.4 Skenario UAT

**Jalur berhasil.** Kultur urin *Escherichia coli* `Definitif` Final pukul 09.00. dr. Nabila
memvalidasinya pukul 10.00; perilis merilisnya pukul 10.20. Respons hasil memuat *Validasi oleh:
dr. Nabila* dan *Petugas Otorisasi: {perilis}*; satu dokumen tercatat di rekam medis pasien.

**Jalur gagal — disiplin lain.** dr. Contoh, yang hanya ditunjuk validasi Patologi Klinik, menekan
Validasi pada kultur urin itu → ditolak dengan pesan yang menyebut **Mikrobiologi**.

**Jalur gagal — hasil sementara.** Kultur darah Final `Sementara`. Tombol Validasi tidak
ditawarkan; panggilan langsung ke endpoint dijawab `422`. Hasil itu tidak ada di antrean dokter.

**Jalur gagal — hasil sudah disahkan.** Sesudah kultur urin divalidasi, analis mencoba menambah
isolat kedua → `409`; isolat tetap satu.

### 22.5 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `LAB-API-v1` `r35`, `LAB-VAL-v1` `r13`, `LAB-STATE-v1` `r6`, `LAB-INT-v1` `r5` **disetujui**, termasuk kelima butir `02-backend-architecture.md` 21.10 | `approved_by`/`approved_at` pada keempatnya |
| 2 | `VAL-126` bunyi baru, `VAL-144`, `VAL-145` ditegakkan | Baris masing-masing pada matriks uji |
| 3 | `AC-241` terbukti | Uji integrasi dua pengguna |
| 4 | **Nol migration** pada epic ini | Dibuktikan terbalik |
| 5 | **Nol rilis hasil `Sementara`** dan **nol validasi per isolat** | Dibuktikan terbalik |
| 6 | Dua kode Mikrobiologi di katalog; **dua** pemegang validasi Mikrobiologi tercatat | Katalog dan kredensial Human Resource — **langkah rilis** |
| 7 | Penahan pemakaian terjawab: `DEC-LAB-017` sejenis bagi Mikrobiologi, `LAB-COORD-016`, `LAB-OPEN-044` | Decision log |

### 22.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-10a`** | Backend: penjaga disiplin dan `Sementara`, kode Mikrobiologi, ruas pengesah respons Mikrobiologi, antrean dua disiplin, `resultProgress` Mikrobiologi | **`MVP-9b` selesai**; kontrak `EPIC-LAB-16` disetujui |
| **`MVP-10b`** | Frontend: Halaman Hasil Mikrobiologi, penyaring disiplin antrean, label order Mikrobiologi | `MVP-10a`; `MVP-9c` |
| **`MVP-10c`** | Langkah rilis: dua kode, penunjukan, kebijakan jabatan Mikrobiologi | **`BLOCKED`** — penahan 22.5 butir 6-7 |
| **`POST-MVP`** | `S4d-2`, `S4e`, cetakan Mikrobiologi (`S17`) | `DEC-LAB-020`, `DEC-LAB-021`, `S17` |

### 22.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~Persetujuan keempat kontrak dan kelima butir 21.10~~ | ✅ **Tertutup 2026-09-25** — disetujui termasuk perubahan bunyi `VAL-126` | Yoga Aji Pratama |
| `DEC-LAB-020` beserta titipan `ARCH-GAP-LAB-10` | **Tidak** untuk epic ini — hasil `Sementara` sudah di luar batasnya | `DR-LAB-002` + Yoga Aji Pratama |
| `DEC-LAB-017` sejenis bagi Mikrobiologi; dua pemegang validasi; `LAB-COORD-016`; `LAB-OPEN-044` | **Tidak** untuk pengembangan; **ya** untuk `MVP-10c` | `DR-LAB-002`; dr. Bima; pemilik `human-resource` |

> ### ✅ Gerbang perencanaan terbuka — 2026-09-25
>
> `LAB-API-v1` `r35`, `LAB-VAL-v1` `r13`, `LAB-STATE-v1` `r6`, dan `LAB-INT-v1` `r5` **disetujui**
> Yoga Aji Pratama pada 2026-09-25, beserta kelima butir `02-backend-architecture.md` 21.10 dan
> **perubahan bunyi `VAL-126`**. **`EPIC-LAB-16` boleh diteruskan ke `/plan-module-delivery`**
> untuk `MVP-10a`..`MVP-10c` — roadmap disusun hari yang sama (`backend-roadmap.md` bagian 6al).
>
> **Prasyarat pengerjaan yang ditegaskan pemilik modul:** gelombang ini *"baru bisa dikerjakan
> setelah MVP-9b selesai"* — seluruh `BE-LAB-73`..`BE-LAB-77` selesai lebih dulu.
>
> **Yang tetap tertahan — rilis, bukan pengembangan:** `MVP-10c` menunggu `DEC-LAB-017` sejenis
> bagi Mikrobiologi, `LAB-COORD-016`, `LAB-OPEN-044`, dua pemegang validasi Mikrobiologi tercatat,
> dan `UNK-P14-03` diperluas — ditambah seluruh penahan `MVP-9d`, sebab `MVP-10c` tidak dapat
> mendahuluinya.

## 23. Amandemen 2026-09-25 (ketiga) — Penyelesaian order, hasil resmi, dan label keadaan

Menurunkan decisions rev 77 — `LAB-DEC-154`, `LAB-DEC-155`, `LAB-DEC-156` dari bukti `LAB-EVD-011` —
beserta `02-backend-architecture.md` bagian 22 dan `03-frontend-architecture.md` amandemen
2026-09-25 (ketiga). Kontrak `LAB-API-v1` `r36`, `LAB-VAL-v1` `r14`, dan `LAB-STATE-v1` `r7`
— **ketiganya disetujui 2026-09-25** (23.5). **Bukan epic baru:** ketiga kebutuhan memperluas `EPIC-LAB-15`.

### 23.1 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-15.17` | Order hanya dapat `Completed` bila seluruh pemeriksaan tidak batal sudah **dirilis**; bila tidak, `409` beserta rincian **setiap** pemeriksaan yang menahan. Pemeriksaan tanpa jalur validasi menahan order | `AC-243`, `AC-244`, `AC-245`; `VAL-146` | `EXTEND` — kontrak disetujui; `BE-LAB-81`, gelombang `MVP-9e` |
| `FR-15.18` | Hanya hasil **Tervalidasi dan Dirilis** yang resmi; hasil yang belum dirilis tidak keluar sebagai hasil resmi — nol dokumen rekam medis, nol pengiriman, nol cetak final | `AC-246` | `EXISTING / REUSE` — backend sudah menahannya; **nol kode baru** |
| `FR-15.19` | Keadaan pemeriksaan tampil sebagai *Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi*, *Dirilis*; tombol Final bertuliskan *Pemeriksaan Selesai* | `AC-247` | `EXTEND` — frontend saja, **nol kontrak**; masuk `FE-LAB-36`, `FE-LAB-39`, `FE-LAB-40`, `FE-LAB-41` |

### 23.2 Skenario UAT

**Jalur berhasil — order selesai.** Order berisi Kalium, Hemoglobin, dan Glukosa. Glukosa dibatalkan
pukul 08.30; Kalium dirilis 09.15; Hemoglobin dirilis 09.50. Pukul 10.00 petugas menekan Selesai → order
`Completed`.

**Jalur gagal — masih ada yang belum dirilis.** Pada order yang sama, pukul 09.45 Hemoglobin baru
divalidasi. Petugas menekan Selesai → ditolak; rincian menyebut *Hemoglobin — Tervalidasi*; order tetap
diproses.

**Jalur gagal — disiplin tanpa validasi.** Order Patologi Anatomi dengan laporan Final → ditolak,
rincian *Histopatologi — Menunggu Validasi*, sampai `S4e` berdiri.

**Label.** Analis menekan **Pemeriksaan Selesai** pada Kalium; layar menulis *Menunggu Validasi* dan
Kalium muncul di antrean dokter.

### 23.3 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `r36`, `r14`, `r7` **disetujui**, termasuk keempat butir `02-backend-architecture.md` 22.7 | `approved_by`/`approved_at` pada ketiganya |
| 2 | `VAL-146` ditegakkan; `AC-243`..`AC-245` terbukti | Uji integrasi terhadap aplikasi berjalan |
| 3 | Nol order `Completed` yang masih memuat pemeriksaan tidak batal belum dirilis | Kueri terbalik atas data pengembangan |
| 4 | Kelima label dan tombol *Pemeriksaan Selesai* tampil pada halaman Patologi Klinik dan Mikrobiologi | `AC-247`; laporan task frontend |
| 5 | **Nol migration**, nol permission baru | Dibuktikan terbalik |

### 23.4 Urutan pengiriman

| Kebutuhan | Dibangun kapan | Prasyarat |
|---|---|---|
| `FR-15.17` | `BE-LAB-81`, gelombang **`MVP-9e`** — **sesudah `BE-LAB-76`**, dan **wajib terpasang sebelum langkah 4 `MVP-9d`** | ✅ Kontrak `r36`/`r14`/`r7` disetujui 2026-09-25 |
| `FR-15.18` | Tidak ada pembangunan | — |
| `FR-15.19` | Bersama task frontend yang sudah direncanakan | `LAB-DEC-156` — sudah `approved` |

### 23.5 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~Persetujuan `r36`, `r14`, `r7` beserta keempat butir 22.7~~ | ✅ **Tertutup 2026-09-25** — disetujui; butir 1 kata per kata | Yoga Aji Pratama |
| **`LAB-OPEN-045`** — prosedur bila hasil yang sudah dirilis ternyata keliru sebelum `S6` ada | **Tidak** untuk pengembangan. **Diusulkan** menahan langkah 4 `MVP-9d` dan langkah 3 `MVP-10c` | Yoga Aji Pratama + `DR-LAB-001` |
| Konfirmasi klinis atas pemakaian rilis sebelum `S6` (`LAB-DEC-155` butir 3) | **Tidak** — diusulkan bersama `LAB-OPEN-045` | `DR-LAB-001` |

> ### ✅ Gerbang perencanaan `FR-15.17` terbuka — 2026-09-25
>
> `LAB-API-v1` `r36`, `LAB-VAL-v1` `r14`, dan `LAB-STATE-v1` `r7` **disetujui** Yoga Aji Pratama
> pada 2026-09-25, beserta keempat butir `02-backend-architecture.md` 22.7. `BE-LAB-81` direncanakan
> hari yang sama sebagai gelombang **`MVP-9e`** (`backend-roadmap.md` 6am.1). `FR-15.19` sejak awal
> tidak menunggu gerbang ini.

## 24. Amandemen 2026-09-28 — `EPIC-LAB-17` Tiga laporan operasional (`S16a`)

Menurunkan `02-backend-architecture.md` rev 13 bagian 23, `03-frontend-architecture.md` rev 13
amandemen 2026-09-25 (keempat), `erd/data-dictionary.md` rev 8 bagian 19, dan usulan kontrak
`LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, serta `LAB-PERM-v1` revision 12 — **ketiganya disetujui
2026-09-28** (24.7). `LAB-STATE-v1` `r7` dan `LAB-INT-v1` `r5` berlaku apa adanya: laporan tidak punya
status dan tidak punya integrasi. Arsitektur domain `LAB-DA-001` rev 10 bagian A7; decisions rev 81.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Nol konsep tersimpan, nol tabel,
nol kolom; satu index.** Epic ini **membaca** fakta yang dibangun `EPIC-LAB-15`; angka jumlah
pemeriksaan dan waktu penyelesaian baru terisi sesudah rilis hasil dipakai.

### 24.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Kepala instalasi atau manajemen — pemegang izin `LabOperationalReport : Read` — membuka laporan dan memilih periode (dan, bila perlu, satu disiplin) |
| **Titik akhir** | Ketiga angka terbaca di layar dan, bagi pemegang `Export`, terunduh sebagai berkas CSV yang unduhannya tercatat. **Berhenti di situ** — nol daftar pasien di balik angka, nol laporan tagihan/penjamin/penyakit, nol grafik tren antarperiode, nol angka tersimpan |

**Yang dianggap selesai:** kepala instalasi dapat menjawab tiga pertanyaan untuk periode apa pun
sampai 366 hari — *berapa hasil yang keluar*, *seberapa sering sampel ditolak dan karena apa*, dan
*seberapa cepat hasil keluar, cito dan rutin terpisah* — dengan angka cito terlambat yang **sama**
dengan daftar pantau keterlambatan; analis yang hanya memegang hak baca daftar Laboratorium **tidak**
dapat membukanya.

**Satu perbedaan makna yang wajib diketahui pembaca angka:** jumlah pemeriksaan dihitung pada tanggal
**rilis**, sedangkan Billing menagih pada tanggal **layak tagih**. Pemeriksaan yang layak 30 September
dan dirilis 1 Oktober masuk tagihan September **dan** laporan Oktober — disengaja, bukan selisih
(`LAB-DA-001` A7.2).

### 24.2 Kemampuan `MUST HAVE`

Capability map rev 6 **tidak memuat satu pun laporan agregat Laboratorium**. Yang sudah ada adalah
fakta yang dibacanya:

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| — (A7.4: nol laporan agregat) | Tiga laporan beserta unduhannya | **`MISSING / NEW`** — pandangan baca, nol tabel |
| `CAP-03` → `CAP-P14-06` | Waktu rilis hasil (`ReleasedAt`) | **`EXTEND`** — dibangun `BE-LAB-70`; **belum ada** di kode |
| `CAP-02` | Keputusan kelayakan wadah (`DecidedAt`) dan titik layak pemeriksaan (`ChargeEligibleAt`) | **`EXISTING / REUSE`** — ditambah satu index |
| `CAP-05` | Alasan penolakan wadah | **`EXISTING / REUSE`** |
| `CAP-07` | Batas waktu cito per jenis pemeriksaan | **`EXISTING / REUSE`** — lewat fungsi yang **sama** dengan daftar pantau cito, dipindah ke `LabCitoTurnaroundPolicy` |
| `CAP-13`, `CAP-14` | Izin per aksi dan pendaftaran otomatisnya | **`EXISTING / REUSE`** — satu resource baru `LabOperationalReport` |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Delapan laporan lain (tagihan, penjamin, kelompok penyakit, dan lainnya) | `S16b` — `DEC-LAB-025` | Laporan yang berlaku di luar sistem hari ini |
| Angka jumlah dan TAT Patologi Anatomi | Rilis PA belum ada — `S4e`, `DEC-LAB-021` | Ditulis *"belum dapat dihitung"* (`ARCH-GAP-LAB-11`); **bukan** 0 |
| Angka jumlah dan TAT Mikrobiologi sebelum `MVP-10a` | Rilis Mikrobiologi baru ada sesudah `BE-LAB-78` | Sama — *"belum dapat dihitung"* |
| Unduhan Excel `.xlsx` | Butuh pustaka baru — persetujuan pemilik repository | CSV yang terbuka benar di Excel berbahasa Indonesia (23.10 butir 1) |
| Aturan hitung sesudah koreksi hasil | `S6` belum ada — `ARCH-GAP-LAB-12` | Tidak diperlukan: tanpa `S6`, satu pemeriksaan punya paling banyak satu rilis |

### 24.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-17.1` | Jumlah pemeriksaan menghitung pemeriksaan **dirilis** pada periode itu menurut **tanggal operasional WIB** rilisnya, per disiplin dan per jenis pemeriksaan; batal dan gugur tidak dihitung | `AC-250`; `INV-55` | `MISSING / NEW` — rincian per jenis pemeriksaan **disetujui bersama kontrak** (23.10 butir 4) |
| `FR-17.2` | Angka penolakan = wadah tidak layak ÷ wadah yang diputuskan menurut **tanggal keputusan**, per disiplin, beserta rincian per alasan; kosong — bukan 0 — bila nol wadah diputuskan | `AC-251`; `INV-56` | `MISSING / NEW` |
| `FR-17.3` | TAT dari pemeriksaan layak (`ChargeEligibleAt`) sampai dirilis, per disiplin, cito dan rutin terpisah: rata-rata, jumlah, jumlah terlambat, dan jumlah cito tanpa batas waktu | `AC-252`; `INV-57` | `MISSING / NEW` — bentuk sajian `ARCH-GAP-LAB-13` **disetujui bersama kontrak** |
| `FR-17.4` | Pemeriksaan cito terlambat menurut laporan **sama** dengan daftar pantau keterlambatan, dan sebaliknya — satu fungsi batas waktu, **nol perubahan perilaku** daftar pantau | `AC-252`; `AC-17` | `EXTEND` — pemindahan `BatasWaktuCitoAsync` |
| `FR-17.5` | Disiplin tanpa jalur rilis ditulis *"belum dapat dihitung"* pada jumlah dan TAT; penjaga validasi dan laporan membaca **satu** himpunan disiplin | `ARCH-GAP-LAB-11`; `VAL-126` tetap lulus | `EXTEND` — pemindahan ke `LabReleasableDisciplines` |
| `FR-17.6` | Periode wajib, awal tidak sesudah akhir, paling panjang 366 hari | `VAL-147`, `VAL-148`, `VAL-149` | `MISSING / NEW` — batas 366 hari **disetujui bersama kontrak** (23.10 butir 3) |
| `FR-17.7` | Laporan dibuka lewat `LabOperationalReport : Read`; unduhan lewat `Export` yang **terpisah**; hak baca daftar Laboratorium tidak membukanya | `AC-253`; `LAB-PERM-v1` revision 12 | `MISSING / NEW` — izin unduh terpisah **disetujui bersama kontrak** (23.10 butir 2) |
| `FR-17.8` | Unduhan CSV (UTF-8 BOM, pemisah titik koma, desimal koma) dicatat — jenis laporan, periode, disiplin, jumlah baris, pelaku; **nol** data pasien di payload | `LabOperationalReport.Export`; A7.9 | `MISSING / NEW` — format dan pencatatan **disetujui bersama kontrak** (23.10 butir 1 dan 7) |
| `FR-17.9` | Laporan tidak memuat identitas pasien, nilai hasil, maupun nama petugas | A7.12; 23.11 | `MISSING / NEW` — usulan, **disetujui bersama kontrak** |
| `FR-17.10` | Layar laporan: penyaring periode dan disiplin, tiga laporan, tombol unduh hanya bagi pemegang `Export`, keadaan memuat/kosong/galat per laporan | `03-frontend-architecture.md` amandemen keempat | `MISSING / NEW` — letak menu **disetujui 2026-09-28**: butir *Laporan Operasional* pada menu Laboratorium (23.10 butir 8) |

### 24.4 Skenario UAT

Seluruh data samaran. Periode yang dipakai: **1-30 September 2026**.

**Jalur berhasil — jumlah pemeriksaan.** Kalium A dirilis 12 September 10.00 WIB; Kalium B dipesan
30 September dan dirilis **1 Oktober 06.30 WIB**; Glukosa C dibatalkan 15 September. Laporan September
menulis Patologi Klinik **1** — rincian *Kalium* 1. Laporan Oktober menulis Kalium B.

**Jalur berhasil — penolakan.** Pada September, 400 wadah Patologi Klinik diputuskan dan 12 ditolak
(8 *hemolisis*, 4 *volume kurang*). Laporan menulis **3,0%** beserta kedua alasan. Satu tabung yang
ditolak lalu diganti wadah yang diterima terhitung **dua** keputusan, **satu** penolakan.

**Jalur berhasil — TAT dan daftar pantau.** Kalium cito layak 08.00, dirilis 09.10; batas cito Kalium
60 menit. Laporan TAT menulis selang **70 menit** dan menghitungnya **terlambat**; Kalium yang sama
tercatat terlambat pada daftar pantau keterlambatan cito.

**Jalur berhasil — unduh.** Kepala instalasi menekan unduh laporan penolakan. Berkas terbuka di Excel
dengan kolom terpisah dan angka *3,0*; satu baris log `LabOperationalReport.Export` tercatat tanpa nama
pasien.

**Jalur gagal — izin.** Analis yang memegang `LabExamination : Read` membuka alamat laporan secara
langsung → `403`; menu laporan tidak tampil baginya. Pemegang `Read` tanpa `Export` tidak melihat
tombol unduh, dan panggilan langsung ke unduhan dijawab `403`.

**Jalur gagal — periode.** Periode 30 September sampai 1 September → `400` *"Tanggal awal tidak boleh
melewati tanggal akhir."* Periode 1 Januari 2026 sampai 2 Januari 2027 → `422` *"Periode laporan
paling panjang 366 hari. Persempit rentang tanggalnya."* Periode kosong → `400`.

**Jalur gagal — disiplin tanpa rilis.** Laporan jumlah dengan penyaring Patologi Anatomi, padahal
puluhan laporan PA sudah Final → baris PA menulis *"Rilis hasil Patologi Anatomi belum tersedia."*,
**bukan** 0.

### 24.5 Definition of Done

| # | Butir | Cara menjawabnya |
|---:|---|---|
| 1 | `LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, `LAB-PERM-v1` revision 12 **disetujui**, termasuk kedelapan butir `02-backend-architecture.md` 23.10 | `approved_by`/`approved_at` pada ketiganya |
| 2 | `VAL-147`..`VAL-149` ditegakkan; `AC-250`..`AC-253` terbukti | Baris masing-masing pada matriks uji |
| 3 | Daftar pantau keterlambatan cito dan penjaga `VAL-126` **tidak berubah perilaku** sesudah pemindahan | Uji karakterisasi yang ditulis **sebelum** pemindahan tetap lulus tanpa disunting — daftar pantau cito hari ini belum punya uji otomatis (matriks uji amandemen 2026-09-28) |
| 4 | Satu migration `AddLabSpecimenDecidedAtIndex`, jalur `Down` terbukti; **nol tabel, nol kolom** | Laporan task backend; dibuktikan terbalik |
| 5 | Log unduhan tanpa isi berkas dan tanpa data pasien | Uji integrasi membaca payload log |
| 6 | Kebijakan `LabOperationalReport : Read` dan `: Export` diberikan kepada kepala instalasi dan jabatan manajemen yang ditetapkan admin — **tidak** disalin dari pemegang `LabExamination : Read` | Daftar `SysAccessPolicies` sesudah rilis — **langkah rilis** |
| 7 | Nol angka disimpan | Dibuktikan terbalik — nol tabel ringkasan, nol job terjadwal |

### 24.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| **`MVP-11a`** | Backend: pemindahan `LabCitoTurnaroundPolicy` dan `LabReleasableDisciplines` **lebih dulu dan tersendiri** (bukti nol perubahan perilaku), lalu index, service, controller, DTO, penulis CSV, izin | **`MVP-9b` selesai** — `ReleasedAt` (`BE-LAB-70`), penjaga disiplin (`BE-LAB-73`), dan `BelumSelesai()` yang mengeluarkan pemeriksaan dirilis dari daftar pantau (`BE-LAB-77`) harus sudah ada; ✅ kontrak `EPIC-LAB-17` disetujui 2026-09-28 |
| **`MVP-11b`** | Frontend: layar laporan dan butir menu *Laporan Operasional* pada menu Laboratorium | `MVP-11a`; ✅ letak menu diputuskan 2026-09-28 (23.10 butir 8) |
| **`MVP-11c`** | Langkah rilis: kebijakan izin bagi kepala instalasi dan jabatan manajemen | `MVP-11a` terdeploy; admin menetapkan jabatan *manajemen* |
| **`POST-MVP`** | `S16b`; aturan hitung sesudah koreksi (`ARCH-GAP-LAB-12`, bersama `S6`); angka PA (bersama `S4e`) | `DEC-LAB-025`, `S6`, `DEC-LAB-021` |

**Catatan urutan terhadap `MVP-10a`.** Keduanya boleh dikerjakan dalam urutan mana pun sesudah
`MVP-9b`. Yang datang kedua menyesuaikan satu hal: bila `MVP-11a` lebih dulu, `BE-LAB-78` menambahkan
Mikrobiologi pada `LabReleasableDisciplines` alih-alih pada penjaga `VAL-126`. **Satu himpunan, satu
tempat** — perencana delivery wajib menuliskannya pada task yang datang kedua.

**Kenapa `BE-LAB-77` wajib lebih dulu.** Hari ini (`84383f64`) daftar pantau cito mengeluarkan
pemeriksaan hanya bila **order**-nya `Completed` atau batal (`LabWorklistService.cs:194-204`). Tanpa
`BE-LAB-77`, Kalium cito yang dirilis tepat waktu pukul 08.55 tetap tampil *terlambat* pukul 09.05
selama ordernya belum ditutup — sedangkan laporan menulisnya **tidak** terlambat, dan `AC-252`
(*"dan sebaliknya"*) gugur. `BE-LAB-77` juga menyunting `LabWorklistService.cs`, berkas yang sama
dengan pemindahan batas cito.

**Angka jumlah dan TAT tetap kosong sampai rilis dipakai sungguhan** (langkah 4 `MVP-9d`). Itu bukan
penahan `MVP-11c`: laporan penolakan sudah bermakna sejak hari pertama, karena keputusan kelayakan sudah
tercatat sejak `S2`.

### 24.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir? | Pemilik |
|---|---|---|
| ~~**Persetujuan `r37`, `r15`, revision 12 beserta kedelapan butir 23.10**~~ — format CSV, izin unduh terpisah, 366 hari, rincian per jenis pemeriksaan, batas cito saat ini, tiga usulan arsitektur, pencatatan unduhan, letak menu | ✅ **Tertutup 2026-09-28** — disetujui seluruhnya dalam bunyi usulannya | Yoga Aji Pratama |
| Jabatan mana yang termasuk *manajemen* | **Tidak** untuk pengembangan; **ya** untuk `MVP-11c` — data yang diisi admin, bukan keputusan arsitektur (A7.8) | Admin + Yoga Aji Pratama |
| `ARCH-GAP-LAB-12` — koreksi `S6` memakai rilis pertama | **Tidak** — tidak berlaku sampai `S6` dirancang | Yoga Aji Pratama, saat `S6` |

> ### ✅ Gerbang perencanaan `EPIC-LAB-17` terbuka — 2026-09-28
>
> `LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, dan `LAB-PERM-v1` revision 12 **disetujui** Yoga Aji
> Pratama selaku pemilik modul pada 2026-09-28, beserta kedelapan butir `02-backend-architecture.md`
> 23.10, lewat instruksi *"saya setujui semuanya yaa sebagai pemilik modul lab atas nama yoga aji
> pratama"*. **`EPIC-LAB-17` boleh diteruskan ke `/plan-module-delivery`** untuk `MVP-11a`..`MVP-11c`
> — roadmap disusun hari yang sama: `BE-LAB-82`..`BE-LAB-86` (`backend-roadmap.md` bagian 6an),
> `FE-LAB-44`..`FE-LAB-45` (`frontend-roadmap.md` gelombang `MVP-11`), langkah rilis `MVP-11c` (6an.7).
>
> **Prasyarat pengerjaan tetap berlaku:** `MVP-11a` baru boleh dikerjakan sesudah **`MVP-9b` selesai**
> (`BE-LAB-70`, `BE-LAB-73`, `BE-LAB-77`). **Yang tetap tertahan — rilis, bukan pengembangan:**
> `MVP-11c` menunggu admin menetapkan jabatan *manajemen*.

## 25. Amandemen 2026-10-07 — `EPIC-LAB-18` Urutan kerja v1 di daftar pasien lab

Menurunkan `02-backend-architecture.md` bagian 24, `03-frontend-architecture.md` amandemen 2026-10-07 dan
pencatatan susulan putaran 22, `erd/data-dictionary.md` bagian 20, serta usulan kontrak `LAB-API-v1`
`r40`, `LAB-STATE-v1` `r8`, `LAB-VAL-v1` `r17`, dan `LAB-PERM-v1` revision 13 — **keempatnya `approved`
2026-10-07** lewat `LAB-REQ-016`. Decisions rev 88. **Nol tabel, nol kolom, nol migration; satu aksi izin.**

Epic ini juga **mencatat susulan** putaran 22 (BR-136, BR-137), yang dibangun `FE-LAB-46`..`FE-LAB-49` tanpa
amandemen PRD karena nol kontrak berubah.

### 25.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Pesanan laboratorium muncul di salah satu dari tiga daftar pasien lab berstatus *Diminta* |
| **Titik akhir** | Pesanan *Selesai* lewat urutan v1 — Terima Sampling → Konfirmasi → Proses Pemeriksaan → (hasil dirilis) → Selesaikan — atau lewat urutan V2 lama (Konfirmasi lebih dulu). **Berhenti di situ** — pengisian dan rilis hasil milik epic lain |

**Yang dianggap selesai:** analis dapat menjalankan urutan v1 seluruhnya dari daftar pasien lab; tidak ada
pesanan yang masuk *Sedang Dikerjakan* tanpa dokter pemeriksa tercatat; analis tidak memperoleh hak
membatalkan maupun menulis konteks klinis hanya karena dapat mengonfirmasi.

### 25.2 Kemampuan `MUST HAVE`

| Kemampuan | Asal di capability map rev 7 | Disposisi |
|---|---|---|
| Konfirmasi pesanan beserta dokter pemeriksa | `CAP-P22-15` (izin); `BE-LAB-31` | `EXTEND` — juga pada `Accepted`, izin tersendiri |
| Proses Pemeriksaan dari daftar | `CAP-P22-01`, `CAP-P22-04` | `EXTEND` — wajib terkonfirmasi |
| Penolakan `start-process` status salah `409` | `CAP-P22-03` | `REPAIR` (`BE-LAB-89`, dilebur) |
| Terima Sampling, Selesaikan, menu v1 | `CAP-P22-09`..`-11`, `-07`, `-16`..`-19` | `EXISTING / REUSE` — selesai putaran 22 |

### 25.3 Functional requirement

| ID | Requirement | Disposisi |
|---|---|---|
| `FR-18.1` | Konfirmasi diterima pada pesanan `Requested` atau `Accepted` yang belum pernah dikonfirmasi; pada `Accepted` status tidak berubah | `EXTEND` |
| `FR-18.2` | Proses Pemeriksaan ditolak `409` `VAL-151` pada pesanan `Accepted` yang belum dikonfirmasi | `EXTEND` |
| `FR-18.3` | `start-process` pada status selain `Accepted` menjawab `409` | `REPAIR` |
| `FR-18.4` | Selesaikan tidak memeriksa konfirmasi | `EXISTING / REUSE` (dibuktikan ulang) |
| `FR-18.5` | Konfirmasi dijaga `LabOrder : Confirm`, terpisah dari `LabOrder : Update` | `MISSING / NEW` (aksi izin) |
| `FR-18.6` | Daftar pasien lab: keadaan Konfirmasi dan Proses mengikuti `FR-18.1`/`FR-18.2`; izin Konfirmasi dibaca layar | `EXTEND` |
| `FR-18.7` | Jabatan Analis memegang `LabOrder : Confirm` sesudah rilis | `MISSING / NEW` (data izin) |

### 25.4 Skenario UAT

| No | Skenario | Langkah | Hasil yang diharapkan |
|---:|---|---|---|
| 1 | **Berhasil — urutan v1** | Pesanan *Diminta* → Terima Sampling, wadah layak → Konfirmasi (pilih dokter) → Proses | *Diterima* → tetap *Diterima* dengan kolom Konfirmasi terisi → *Sedang Dikerjakan* |
| 2 | **Berhasil — urutan V2 lama** | Konfirmasi → wadah layak → Proses | *Dikonfirmasi* → *Diterima* → *Sedang Dikerjakan* |
| 3 | **Gagal — Proses sebelum konfirmasi** | Wadah layak, langsung Proses (daftar basi) | `409` *belum dikonfirmasi*; baris tetap *Diterima* |
| 4 | **Gagal — konfirmasi kedua** | Dua petugas mengonfirmasi pesanan yang sama | Yang kedua `409`; nama konfirmator pertama tetap |
| 5 | **Gagal — tanpa izin** | Dokter Umum menekan Konfirmasi | Butir redup; bila dipaksa, `403` |
| 6 | **Berhasil — pesanan lama** | Pesanan *Sedang Dikerjakan* tanpa konfirmasi, seluruh hasil dirilis → Selesaikan | *Selesai* |
| 7 | **Gagal — analis membatalkan** | Analis menekan Batalkan | Redup/`403` — `LAB-OPEN-052` belum memberi hak |

### 25.5 Definition of Done

| Butir | Dijawab ya bila |
|---|---|
| Kontrak | `r40`, `r8`, `r17`, revision 13 berstatus `approved` |
| Backend | `AC-283`..`AC-286`, `AC-288` terbukti lewat HTTP atau harness; `PermissionRegistryValidator` lolos |
| Frontend | `AC-287` terbukti di peramban |
| Rilis | Analis memegang `LabOrder : Confirm` di lingkungan sasaran; set kebijakan lain jabatan itu tidak berubah |
| UAT | Skenario 1–7 dijalankan dengan akun analis asli |

### 25.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-12a` | Backend: `ConfirmAsync`, `StartProcessAsync`, atribut izin — satu task (melebur `BE-LAB-89`) | Kontrak `approved` |
| `MVP-12b` | Frontend: aturan Konfirmasi dan Proses, izin `Confirm` | Kontrak `approved`; boleh sejajar `MVP-12a`, **verifikasi** menunggu `MVP-12a` |
| `MVP-12c` | Langkah rilis: deploy `MVP-12a` → **segera** beri `LabOrder : Confirm` kepada Analis → deploy `MVP-12b` | `MVP-12a`, `MVP-12b` |

### 25.7 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir |
|---|---|---|
| `LAB-REQ-016` | Persetujuan lima butir kontrak (`02-backend-architecture.md` 24.7) | **Ditutup** — disetujui 2026-10-07 |
| `LAB-OPEN-052` | Hak Batalkan bagi analis | Tidak |
| `LAB-OPEN-051` | Prosedur manual pembayaran pasien Tunai | Tidak — go-live Proses bagi pasien Tunai |

## 26. Amandemen 2026-10-07 (kedua) — `EPIC-LAB-18` diperluas: dokter pemeriksa bagi pengonfirmasi

Menurunkan `02-backend-architecture.md` bagian 25, `03-frontend-architecture.md` amandemen 2026-10-07 (kedua),
`erd/data-dictionary.md` bagian 21, serta kontrak `LAB-API-v1` `r41` dan `LAB-PERM-v1` revision 14 —
**keduanya `approved` 2026-10-07** lewat `LAB-REQ-017`. Decisions rev 89 (BR-139). **Nol tabel, nol kolom, nol migration,
nol aksi izin.**

Bagian ini **tidak** membuat epic baru. Dua temuan verifikasi `FE-LAB-50` menunjukkan bahwa titik akhir bagian
25.1 — *"analis dapat menjalankan urutan v1 seluruhnya dari daftar pasien lab"* — belum dapat dicapai: analis tidak
dapat memilih dokter pemeriksa (T2), dan baris baru benar sesudah muat ulang (T1). Keduanya melengkapi
`EPIC-LAB-18`.

### 26.1 Batas epic

Batas bagian 25.1 **tetap**. Tambahan pada *yang dianggap selesai*: analis memilih dokter pemeriksa sendiri tanpa
izin master dokter SDM, dan baris yang dikonfirmasi langsung terbaca benar tanpa muat ulang.

### 26.2 Kemampuan `MUST HAVE` tambahan

| Kemampuan | Asal | Disposisi |
|---|---|---|
| Pilihan dokter pemeriksa bagi pemegang hak Konfirmasi | F24-3; `FE-LAB-15` | `MISSING / NEW` — endpoint baca Lab |
| Jejak konfirmasi pada rincian pesanan | F24-1; `LAB-API-v1` `r13` | `REPAIR` — kesesuaian kontrak |

### 26.3 Functional requirement tambahan

| ID | Requirement | Disposisi |
|---|---|---|
| `FR-18.8` | `GET /lab-orders/examiner-doctor-options` mengembalikan dokter aktif (syarat `VAL-73`) berhalaman dan dapat dicari, dijaga `LabOrder : Confirm` | `MISSING / NEW` |
| `FR-18.9` | Setiap butir daftar hanya memuat `id`, `doctorCode`, `fullName`, `specialistName` | `MISSING / NEW` |
| `FR-18.10` | `LabOrderDetailResponse` dari `GetDetailAsync` membawa lima ruas jejak konfirmasi | `REPAIR` |
| `FR-18.11` | Dialog Konfirmasi memuat pilihan dari `FR-18.8`, dibuka kosong | `EXTEND` |
| `FR-18.12` | `MVP-12` dirilis serempak — tidak ada lingkungan dengan `VAL-151` aktif tanpa `FR-18.8` | Langkah rilis |

### 26.4 Skenario UAT tambahan

| No | Skenario | Langkah | Hasil yang diharapkan |
|---:|---|---|---|
| 8 | **Berhasil — analis memilih dokter** | Analis membuka Konfirmasi pada *Diterima*, mencari nama dokter, memilih, Simpan | Daftar muncul; `200`; baris tetap *Diterima* dengan kolom Konfirmasi terisi; Proses aktif **tanpa muat ulang** |
| 9 | **Gagal — tanpa hak Konfirmasi** | Pengguna tanpa `LabOrder : Confirm` memanggil daftar dokter | `403` |
| 10 | **Gagal — dokter dinonaktifkan di tengah jalan** | Dokter dinonaktifkan SDM sesudah daftar dimuat, lalu Simpan | `422` `VAL-73` di dialog; baris tidak berubah |
| 11 | **Berhasil — pencarian** | Ketik sebagian nama/kode/spesialisasi | Hanya dokter aktif yang cocok |

### 26.5 Definition of Done tambahan

| Butir | Dijawab ya bila |
|---|---|
| Kontrak | `r41` dan revision 14 berstatus `approved` |
| Backend | `AC-289`, `AC-290`, `AC-292` terbukti lewat HTTP atau harness |
| Frontend | `AC-291` dan skenario 8 terbukti di peramban dengan akun analis asli **tanpa** mengganti jawaban mana pun |
| Rilis | `AC-293` — seluruh `MVP-12` dideploy serempak |

### 26.6 Urutan pengiriman — `MVP-12` diperbarui

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-12a` | Backend: `BE-LAB-90` ✅ **ditambah** satu task baru — daftar dokter pemeriksa dan jejak konfirmasi rincian | `r41` `approved` |
| `MVP-12b` | Frontend: `FE-LAB-50` ⚠ **ditambah** satu task baru — pemilih dokter memakai daftar Lab | `r41` `approved`; verifikasi menunggu task backend baru |
| `MVP-12c` | Langkah rilis **serempak** (`LAB-DEC-202`): deploy seluruh `MVP-12a` → beri `LabOrder : Confirm` kepada Analis → deploy seluruh `MVP-12b`, dalam satu jendela rilis | `MVP-12a`, `MVP-12b` |

### 26.7 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Memblokir |
|---|---|---|
| `LAB-REQ-017` | Persetujuan lima butir kontrak (`02-backend-architecture.md` 25.10) | **Ditutup** — disetujui 2026-10-07 |
| — | Pesanan uji `Accepted` belum dikonfirmasi di dev (F24-8) | Tidak — verifikasi akhir |
| `LAB-OPEN-052` | Hak Batalkan bagi analis | Tidak |

## 27. Amandemen 2026-10-08 — Alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141)

**Kontrak** `LAB-API-v1` `r42` dkk. **`approved` 2026-10-08** lewat `LAB-REQ-019`. Decisions rev 91. **Nol tabel, nol kolom, nol
migration.** Implementasi mendahului kontrak atas arahan pemilik modul (BE `6564e04d`, FE `f6f23352e`).

| Epic | Perubahan | Disposisi | AC |
|---|---|---|---|
| `EPIC-LAB-11` kiosk (`MVP-5b`) | Kiosk mendeteksi pesanan Lab; Konfirmasi Kehadiran atau pendaftaran kunjungan | `EXTEND` | `AC-302`..`AC-304` |
| `EPIC-LAB-11` kiosk (`MVP-5b`) | Daftar Pasien OTC | `MISSING / NEW` — dibangun | `AC-305` |
| `EPIC-LAB-11` Penerimaan Sampling/Specimen | Satu halaman, satu Simpan, Umum dan Rujukan; berhenti di `Received` | `EXTEND` | `AC-306`, `AC-307` |
| `EPIC-LAB-18` Alur kerja daftar pasien | Terima Sampling dari daftar (`VAL-09`), centang Konfirmasi, kunci Lunas Proses | `EXTEND` | `AC-308`..`AC-312` |
| Hasil (bagian `S17` tanpa cetak dan WhatsApp) | Menu Hasil dan Riwayat ×3 | `MISSING / NEW` — dibangun | `AC-313` |

**Masih ditunda:** Kirim hasil WhatsApp, cetak dan unduh hasil (`S17`, `POST-MVP`); Tahan/Lanjutkan.

**Definition of Done tambahan:** `LAB-REQ-019` disetujui — **ya** (2026-10-08); cacat status `Confirmed` kiosk diperbaiki —
**ya** (kode BE 2026-10-08, belum di-commit; uji baca sungguhan devYoga: `LAB-RSMMC-000013` dan `000006` *Dikonfirmasi* kini tampil di `kiosk/pending-by-patient`); Proses sesudah pelunasan kasir diuji sungguhan — **belum**; pembayaran OTC tampil baca-saja — **belum**.

## 28. Amandemen 2026-10-08 (kedua) — Lingkup kunci Lunas (putaran 27)

**Kontrak** `LAB-API-v1` `r43`, `LAB-STATE-v1` `r10`, `LAB-VAL-v1` `r19` **`approved` 2026-10-08** lewat `LAB-REQ-020`. Decisions rev 92.
**Nol tabel, nol kolom, nol migration.**

| Epic | Perubahan | Disposisi | AC |
|---|---|---|---|
| `EPIC-LAB-18` Alur kerja daftar pasien | Kunci Lunas Proses dikecualikan bagi rawat inap dan IGD; label *Ditagih Kemudian* | `EXTEND` | `AC-314`..`AC-317` |

**UAT jalur berhasil:** pasien rawat inap Tunai dengan tagihan Lab Rp 85.000 belum dibayar → kolom Pembayaran
*Ditagih Kemudian — Rp 85.000* → Proses Pemeriksaan → *Sedang Dikerjakan*.
**UAT jalur gagal:** pasien rawat jalan Tunai dengan tagihan sama → Proses nonaktif, API `409` *belum lunas*.

**Definition of Done tambahan:** `LAB-REQ-020` disetujui — **ya** (2026-10-08); penjaga jenis kunjungan di backend — **ya** (working tree 2026-10-08, belum di-commit);
label *Ditagih Kemudian* dan *Langsung proses* di frontend — **ya** (working tree, belum di-commit); `AC-314`..`AC-317` lulus uji unit — **ya** (harness BE 11/11, FE 557/557); uji HTTP rawat inap/IGD sungguhan — **belum** (nol data uji).

**Di luar MVP Laboratorium:** tagihan Lab IGD (`LAB-COORD-020`, milik Billing).

## 29. Amandemen 2026-10-08 (ketiga) — `EPIC-LAB-19` Beranda Lab mengikuti susunan v1 (BR-140)

**Kontrak** `LAB-API-v1` `r44`, `LAB-VAL-v1` `r20`, `LAB-PERM-v1` revision 16 — **`approved` 2026-10-08** lewat
[`LAB-REQ-021`](approval-requests/2026-10-08-permintaan-kontrak-beranda.md). Decisions rev 92 (putaran 25,
`LAB-DEC-204`..`LAB-DEC-211`). **Nol tabel, nol kolom, nol migration.**

### 29.1 Batas MVP epic ini

| | Isi |
|---|---|
| **Titik mulai** | Petugas pemegang `LabOrder : Read` membuka menu *Beranda* Laboratorium |
| **Titik akhir** | Petugas melihat keadaan hari ini, antrean validasi, sebaran pemeriksaan setahun, tren bulanan, dan 10 pesanan terbaru dalam satu layar, lalu dapat membuka salah satu pesanan |
| Bukan bagian epic ini | Pembaruan otomatis realtime (`LAB-DEC-210`); dasbor beranda utama aplikasi (`/`); perbaikan cacat CITO di daftar pasien (`02-backend-architecture.md` 28.8) |

**Asal kemampuan:** Beranda V2 as-is (capability map revision 2 bagian `F5`, route `overview`; decision log F25-3) —
disposisi `EXTEND`. Tidak ada ID kemampuan tersendiri di peta.

### 29.2 Functional requirement

| FR | Kebutuhan | Disposisi | Keputusan | AC |
|---|---|---|---|---|
| FR-19.1 | Beranda menampilkan sembilan bagian berurutan, rekap status lama tetap di paling bawah | `EXTEND` | `LAB-DEC-204`, `LAB-FE-035` | `AC-294` |
| FR-19.2 | Kartu hari ini: Pesanan, Menunggu (tanpa batal), Selesai + persentase, CITO — hari WIB menurut waktu diminta | `MISSING / NEW` | `LAB-DEC-205` | `AC-295` |
| FR-19.3 | Kartu fokus: Total pesanan tercatat, Hasil menunggu validasi, Jenis laboratorium, Tingkat penyelesaian | `MISSING / NEW` | `LAB-DEC-208` | `AC-296` |
| FR-19.4 | Grafik pemeriksaan per disiplin dan sebaran untuk tahun terpilih | `MISSING / NEW` | `LAB-DEC-206` | `AC-297` |
| FR-19.5 | Tren pesanan bulanan tahun terpilih vs. tahun sebelumnya | `MISSING / NEW` | `LAB-DEC-207` | `AC-298` |
| FR-19.6 | Tabel 10 pesanan terbaru; klik membuka halaman pesanan | `MISSING / NEW` (halaman tujuan `EXISTING / REUSE`) | `LAB-DEC-209` | `AC-299` |
| FR-19.7 | Waktu muat dan *Perbarui Data*; galat satu bagian terisolasi | `EXTEND` | `LAB-DEC-210` | `AC-300` |
| FR-19.8 | Akses `LabOrder : Read`, nol izin baru | `EXISTING / REUSE` | `LAB-DEC-211` | `AC-301` |
| FR-19.9 | Angka *menunggu validasi* memakai kueri antrean validasi yang sama | `EXISTING / REUSE` (kueri antrean) | `LAB-DEC-208` | `AC-296` |

Entity, endpoint, dan izin di atas seluruhnya tercatat di `02-backend-architecture.md` bagian 28, `LAB-API-v1` `r44`,
dan `LAB-PERM-v1` revision 16. Nol entity lahir dari epic ini.

### 29.3 UAT

**Jalur berhasil.** Analis masuk pukul 09.15 WIB, membuka *Beranda*. Kartu: *Pesanan hari ini 12*, *Menunggu 8*,
*Selesai 3 (25%)*, *CITO 2*; *Hasil menunggu validasi 7* — sama dengan jumlah di menu Antrean Validasi. Ia memilih
tahun 2025; ketiga grafik berubah, kartu hari ini tetap. Ia menekan baris teratas pesanan terbaru dan halaman pesanan
`LAB-RSMMC-000123` terbuka.

**Jalur gagal 1 — tanpa izin.** Petugas gizi membuka alamat Beranda Lab → *Akses Ditolak*; API `403`.

**Jalur gagal 2 — satu bagian gagal.** Server menolak `dashboard/yearly` (`500`). Bagian grafik menampilkan galat dan
tombol *Coba lagi*; kartu hari ini, tabel terbaru, dan rekap status tetap berisi.

**Jalur gagal 3 — batas hari.** Pesanan yang diminta 23.30 WIB kemarin **tidak** ikut kartu hari ini.

### 29.4 Definition of Done

| Butir | Keadaan 2026-10-08 |
|---|---|
| `LAB-REQ-021` disetujui pemilik modul | **Ya** — 2026-10-08, kesebelas butir |
| Tiga endpoint backend tersedia, `VAL-154` ditegakkan | **Belum** |
| Kueri dasar antrean diangkat tanpa perubahan perilaku antrean (uji regresi lulus) | **Belum** |
| Layar Beranda sembilan bagian di frontend | **Belum** |
| `AC-294`..`AC-301` lulus pada lapis uji `testing/acceptance-test-matrix.md` (amandemen 2026-10-08 ketiga) | **Belum** |
| Uji HTTP baca-saja devYoga: `200` analis, `403` tanpa izin, angka *menunggu validasi* = `totalData` antrean | **Belum** |

### 29.5 Urutan pengiriman

| Gelombang | Isi | Syarat |
|---|---|---|
| `MVP-13a` | Backend: `BE-LAB-92` (hari ini, pesanan terbaru, kueri antrean diangkat) lalu `BE-LAB-93` (tahunan, `VAL-154`) | `LAB-REQ-021` disetujui |
| `MVP-13b` | Frontend: `FE-LAB-52` (susunan, kartu, pesanan terbaru, kesiapan, rekap) lalu `FE-LAB-53` (pemilih tahun, grafik) | `MVP-13a` tersedia di lingkungan uji |
| `MVP-13c` | Rilis — backend boleh lebih dulu (aditif); frontend menyusul | `MVP-13a`, `MVP-13b` |
| `POST-MVP` | Pembaruan realtime (`LAB-DEC-210`) | Backend Lab menyiarkan perubahan pesanan |

### 29.6 Pertanyaan terbuka sebelum development lock

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `LAB-REQ-021` | Sebelas butir rincian kontrak | Yoga Aji Pratama | ✅ Ditutup 2026-10-08 — disetujui kesebelas butir |
| ~~Usulan `LAB-CONFLICT-019`~~ | CITO dari pemesanan hilang saat wadah direncanakan (`02-backend-architecture.md` 28.8) | Yoga Aji Pratama, lewat `/grill-me` | ✅ **Diputuskan 2026-10-09** (putaran 28) — lihat bagian 30. Tidak pernah memblokir epic ini |

## 30. Amandemen 2026-10-09 — CITO dari pemesanan sampai ke pemeriksaan (putaran 28)

**Kontrak** `LAB-API-v1` `r45` **`approved` 2026-10-09** lewat `LAB-REQ-022` (*"setuju keenam butir"*). Decisions rev 93 (`LAB-DEC-225`..`LAB-DEC-228`);
`02-backend-architecture.md` bagian 29. **Nol tabel, nol kolom, nol endpoint, nol izin, nol berkas frontend.** Satu
migration data saja.

| Epic | Perubahan | Disposisi | AC |
|---|---|---|---|
| `EPIC-LAB-01` Penandaan Cito | CITO yang dipilih saat memesan sampai ke pemeriksaan; wadah pengganti mempertahankan *Tandai Cito* | `EXTEND` | `AC-318`, `AC-320`, `AC-322` |
| `EPIC-LAB-02` Wadah fisik dan pemeriksaan terpesan | Rencana wadah dan ambil ulang mengisi kesegeraan pemeriksaan | `EXTEND` | `AC-318`, `AC-320` |
| `EPIC-LAB-04` Daftar kerja dan keterlambatan cito | Tidak berubah — kini menerima pemeriksaan CITO dari pemesanan | `EXISTING / REUSE` | `AC-319` |
| Perbaikan data lama | Pekerjaan berjalan yang terlanjur `Routine` → `Cito` — dari permintaan CITO **dan** wadah pengganti yang kehilangan *Tandai Cito* (`LAB-REQ-022` butir 4) — satu baris riwayat | `MISSING / NEW` (migration data) | `AC-321` |

**UAT jalur berhasil:** dr. Arif memesan Hemoglobin CITO lewat kiosk → analis merencanakan wadah → Daftar Pasien
Patologi Klinik berlencana CITO, label tercetak CITO, Hemoglobin di urutan teratas Daftar Kerja; wadah *Layak* pukul
10.00, batas 60 menit → pukul 11.05 muncul di Pantau Keterlambatan Cito.
**UAT jalur gagal:** sampel Hemoglobin hemolisis, diambil ulang → pemeriksaan pengganti **tetap** CITO (bukan
kembali biasa); dr. Budi yang bukan pemesan mencoba mencabut cito → tetap ditolak `403` (`VAL-03`, tidak berubah).

**Definition of Done tambahan:** `LAB-REQ-022` disetujui — **ya** (2026-10-09); `CreateExaminationsAsync` mewarisi kesegeraan
(wadah pertama dan pengganti) — **ya** (`BE-LAB-94`, working tree 2026-10-09); migration data idempoten dengan `Down` — **ya** (SQL 13/13, `ROLLBACK`); harness `AC-318`,
`AC-320`..`AC-322` hijau — **ya** (18/18); hitung kering produksi dicatat sebelum `database update` — **belum**; verifikasi
peramban `AC-318`/`AC-319` dengan pesanan uji ber-CITO (butuh izin tulis) — **belum**.

**Gelombang:** `MVP-14` — satu task backend, nol task frontend; langkah rilis `MVP-14c` (hitung kering, lalu
`database update`). `LAB-REQ-022` disetujui 2026-10-09 — siap direncanakan `/plan-module-delivery`.

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `LAB-REQ-022` | Enam butir bentuk kontrak dan cara perbaikan data, termasuk butir 4 (perluasan ke wadah pengganti yang kehilangan *Tandai Cito*) | Yoga Aji Pratama | ✅ Ditutup 2026-10-09 — disetujui keenam butir |

### 30.1 Tambahan 2026-10-09 — Rencana ulang sesudah wadah dibatalkan (putaran 29)

`LAB-DEC-229`; kontrak `LAB-API-v1` `r46` **`approved` 2026-10-09** lewat `LAB-REQ-023` (*"setuju kelima butir"*); `02-backend-architecture.md` bagian 30.
`EPIC-LAB-01`/`EPIC-LAB-02` `EXTEND`; `AC-323`..`AC-325`. Satu task `BE-LAB-95` di gelombang `MVP-14`, nol task frontend.

**UAT jalur berhasil:** dr. Arif menandai Leukosit CITO; wadahnya dibatalkan karena salah tabung; analis merencanakan wadah
baru → Leukosit tetap CITO dengan nama dr. Arif. **UAT jalur gagal:** dr. Arif mencabut CITO Hemoglobin; wadah dibatalkan;
rencana ulang → Hemoglobin **tetap biasa** (permintaan CITO tidak menghidupkannya kembali).

**Definition of Done tambahan:** `LAB-REQ-023` disetujui — **ya** (2026-10-09); `BE-LAB-95` harness `AC-323`..`AC-325` + regresi
`BE-LAB-94` hijau — **ya** (24/24, 2026-10-09).

## 31. Pencatatan susulan 2026-10-14 — Kolom tabel v1 dan halaman hasil v1 (`r47`, `r48`)

**Kontrak** `LAB-API-v1` `r47` (`LAB-REQ-024`, 2026-10-09) dan `r48` (`LAB-REQ-025`, susulan 2026-10-14). **Nol tabel, nol
kolom, nol migration.** Kodenya sudah ada lebih dulu (BE `36422a4d`, FE `9aba9929d`, 2026-10-13). Tidak melahirkan nomor
task; tercatat di `backend-roadmap.md` dan `frontend-roadmap.md` bagian 0.3.

| Epic | Perubahan | Disposisi | Bukti |
|---|---|---|---|
| `EPIC-LAB-18` Daftar Pasien Lab | Kolom tabel *"samakan persis v1"* | `EXTEND` | Peramban 2026-10-14, Gilang |
| Hasil dan Riwayat (bagian 27) | Kolom Email, Poliklinik, *Terkirim ke Pasien* "Belum Terkirim" | `EXTEND` | Peramban 2026-10-14, Gilang |
| `EPIC-LAB-14`..`EPIC-LAB-16` halaman hasil | Kartu *Informasi Pasien*/*Informasi Pemeriksaan* v1 | `EXTEND` | HTTP dan peramban 2026-10-14, dr. Bima dan Gilang |
| `EPIC-LAB-11` Penerimaan Sampling/Specimen | Bagian pemeriksaan dan pencarian pasien v1 | `EXTEND` | Peramban 2026-10-14 (layar terbuka; tanpa Simpan) |

**Masih ditunda:** pengiriman hasil WhatsApp (`S17`); Unit Layanan bagi Analis pada Penerimaan Sampling (keputusan izin).

**Definition of Done tambahan:** `LAB-REQ-024` disetujui — **ya** (2026-10-09); `LAB-REQ-025` disetujui — **ya** (2026-10-14,
susulan); uji unit `lab-v1-parity-rules` — **ya** (20/20); verifikasi peramban dengan akun asli — **ya** (54/54, 2026-10-14);
Simpan sungguhan pada Penerimaan Sampling v1 — **belum** (uji baca-saja).

## 32. Amandemen 2026-10-20 — `EPIC-LAB-20` Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`)

Menurunkan `02-backend-architecture.md` rev 22 bagian 32, `03-frontend-architecture.md` rev 18 amandemen 2026-10-20,
`erd/data-dictionary.md` rev 13 bagian 23, dan usulan kontrak `LAB-API-v1` `r49`, `LAB-PERM-v1` revision 17,
`LAB-VAL-v1` `r21`, `LAB-STATE-v1` `r11` — **keempatnya `approved` 2026-10-20** oleh Yoga Aji Pratama beserta keenam butir 32.10. `LAB-INT-v1` `r6` berlaku apa adanya: nol integrasi
(A8.10). Arsitektur domain `LAB-DA-001` rev 11 bagian A8; requirement `LAB-RCG-001` rev 13 bagian 0H; decisions rev 115.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Nol konsep tersimpan, nol tabel, nol kolom; satu index
(usulan).**

### 32.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Pemegang izin `Read` laporan itu membuka **Laporan Pembatalan** atau **Statistik Pesanan** dan memilih periode |
| **Titik akhir** | Tabel terbaca di layar; bagi pemegang `Export`, terunduh sebagai `.xlsx` atau tercetak lewat tombol Cetak — **setiap keluaran tercatat**. Ditambah: batal pemeriksaan dan batal wadah menolak alasan kosong. **Berhenti di situ** — nol kolom uang, penjamin, fee, kategori, atau kelompok penyakit |

**Yang dianggap selesai:** kepala instalasi dapat menjawab *"siapa membatalkan apa, kapan, dan mengapa"* untuk periode
apa pun sampai 366 hari, dengan pembatalan lama tanpa alasan terbaca jujur sebagai *Alasan tidak dicatat*; dan dapat
melihat beban permintaan per jenis kunjungan, unit, dan disiplin dengan angka yang **sama** dengan Beranda.

### 32.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P30-06` | Riwayat pembatalan (`LabTransitionHistory`) | **`EXISTING / REUSE`** — ditambah satu index (usulan) |
| `CAP-P30-01` | Pembatalan order beralasan wajib | **`EXISTING / REUSE`** |
| `CAP-P30-02`, `CAP-P30-03` | Alasan wajib batal pemeriksaan dan wadah | **`EXTEND`** (status peta: `Repair`) — `VAL-155` |
| `CAP-P30-07` | Definisi hitung Beranda | **`EXTEND`** — dipindah ke `LabOrderDemandQuery`, dipakai bersama |
| `CAP-P30-08` | Jenis kunjungan dan unit layanan | **`EXISTING / REUSE`** — baca |
| `CAP-P30-10` | Pola laporan operasional (periode, izin, layar) | **`EXISTING / REUSE`** |
| `CAP-P30-11` | `.xlsx` lewat `ClosedXML` | **`EXTEND`** — penulis `.xlsx` Lab baru, pustaka sudah ada |
| `CAP-P30-12` | Cetak lewat `react-to-print` | **`EXTEND`** — ditambah pencatat cetak server |
| — | Laporan Pembatalan, Statistik Pesanan | **`MISSING / NEW`** — pandangan baca, nol tabel |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Delapan laporan `S16b-3` | Kesebelas butir belum diserahkan (`LAB-DEC-181`) | Laporan di luar sistem |
| Rincian per kategori | `LAB-COORD-021` | Rincian per disiplin dan jenis pemeriksaan |
| Asal *via kiosk* dan kamar perawatan | `LAB-OPEN-055` | Unit layanan *Laboratorium Klinik* menampung pasien datang langsung/kiosk |
| Kolom *Tagihan* dan rujukan ke lab luar | `LAB-OPEN-054` | — |
| Aksi batal per pemeriksaan di layar | `LAB-DEC-247` — `VAL-13` | Batalkan order |

### 32.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-20.1` | Laporan Pembatalan: satu baris per peristiwa `Order.Cancel`/`Examination.Cancel` menurut **waktu pembatalan WIB**; wadah bukan baris | `AC-329`, `AC-331`; `T-S16B-05`, `T-S16B-07` | `MISSING / NEW` |
| `FR-20.2` | Dua belas kolom BR-151, termasuk No. RM, nama pasien, *Sudah layak tagih*, pembatal, unit; *Alasan tidak dicatat* bagi alasan kosong | `AC-328`; `T-S16B-04` | `MISSING / NEW` |
| `FR-20.3` | Total per jenis atas seluruh hasil penyaring, sama di setiap halaman dan dengan berkas | `AC-332`; `T-S16B-08` | `MISSING / NEW` |
| `FR-20.4` | Detail baris di bawah izin laporan: pesanan, pemeriksaan dan wadah, riwayat transisi | `r49` 44.2; `T-S16B-05` | `MISSING / NEW` — **usulan** 32.10 no. 4 |
| `FR-20.5` | Statistik Pesanan: jenis kunjungan → unit → disiplin, *Pesanan* dan *Pemeriksaan*, *Sub Total*, *Total*, *Belum terklasifikasi* | `AC-333`..`AC-335`; `T-S16B-09`..`11` | `MISSING / NEW` |
| `FR-20.6` | Definisi hitung **satu sumber** dengan Beranda; batal, `Draft`, gugur tidak dihitung; Beranda tidak berubah | `AC-334`, `AC-336`; `T-S16B-10`, `T-S16B-13` | `EXTEND` |
| `FR-20.7` | Izin per laporan, lihat dan keluaran terpisah; hak baca daftar Lab dan `LabOperationalReport` tidak membukanya | `AC-330`; `T-S16B-06`, `T-S16B-14` | `MISSING / NEW` |
| `FR-20.8` | Unduhan `.xlsx` dari respons yang sama dengan layar; tercatat tanpa identitas pasien dan alasan | `AC-332`; `T-S16B-08` | `EXTEND` |
| `FR-20.9` | Cetak hanya sesudah `POST /print-log` berhasil; fail-closed; tercatat | `AC-337`; `T-S16B-12` | `EXTEND` |
| `FR-20.10` | Batal pemeriksaan dan wadah menolak alasan kosong `422`, sesudah penjaga keadaan | `AC-326`, `AC-327`; `T-S16B-01`..`03` | `EXTEND` |
| `FR-20.11` | Membuka daftar Laporan Pembatalan dicatat `LabCancellationReport.Read` — pelaku, periode, penyaring; tanpa identitas pasien | `T-S16B-15` | `MISSING / NEW` — **disetujui 2026-10-20** (32.10 no. 1, menutup `ARCH-GAP-LAB-14`) |
| `FR-20.12` | Dua layar dan satu halaman detail; menu di grup *Laporan* hanya bagi pemegang `Read` | `03-frontend-architecture.md` amandemen 2026-10-20 | `MISSING / NEW` — letak menu **usulan** 32.10 no. 6 |

### 32.4 Skenario UAT

Seluruh data samaran. Periode: **1–31 Oktober 2026**.

**Jalur berhasil — Laporan Pembatalan.** Order LAB-000031 (lima pemeriksaan) dibatalkan *pasien pulang APS* pada
3 Oktober; Kolesterol pada LAB-000052 dibatalkan sendiri lewat integrasi *pasien puasa belum cukup* pada 31 Oktober.
Laporan menulis **dua** baris, Kolesterol teratas; total *Order 1 · Pemeriksaan 1 · Seluruhnya 2*. Klik LAB-000031 →
detail memuat kelima pemeriksaan dan wadahnya.

**Jalur berhasil — alasan lama.** Pembatalan wadah dan pemeriksaan bulan September yang tersimpan tanpa alasan tampil
*Alasan tidak dicatat* pada laporan September dan tetap terhitung.

**Jalur berhasil — Statistik Pesanan.** Oktober: Kamar Bersalin 30 pesanan · 84 pemeriksaan Patologi Klinik; Poli
Penyakit Dalam 42 · 156. Satu Kalium gugur lalu diambil ulang terhitung **satu** pemeriksaan. Angka Oktober sama dengan
Beranda.

**Jalur berhasil — unduh dan cetak.** dr. Bima mengunduh Statistik Pesanan Oktober (`.xlsx`) lalu menekan Cetak →
pratinjau terbuka; dua baris log tercatat tanpa identitas pasien.

**Jalur gagal — izin.** Gilang (Analis, `LabExamination : Read`) membuka alamat Laporan Pembatalan langsung → `403`; menu
tidak tampil. Koordinator yang diberi `Read` saja tidak melihat Unduh/Cetak; `POST /print-log` dipaksa → `403`.

**Jalur gagal — alasan kosong.** Integrasi memanggil batal Kolesterol tanpa alasan → `422`; Kolesterol tetap aktif; nol
riwayat. Batal Kalium yang sudah dirilis tanpa alasan → `422` pesan rilis.

**Jalur gagal — cetak tidak tercatat.** Jaringan terputus saat menekan Cetak → *"Cetak belum dapat dicatat. Coba lagi."*;
pratinjau tidak terbuka.

**Jalur gagal — periode.** Periode 1 Januari–31 Desember 2026 ditambah satu hari → `422` *"Periode laporan paling panjang
366 hari…"*.

### 32.5 Definition of Done

| Butir | Bukti |
|---|---|
| Kontrak `r49`, `LAB-PERM-v1` rev 17, `LAB-VAL-v1` `r21`, `LAB-STATE-v1` `r11` `approved`, beserta keenam butir 32.10 | Tabel status kontrak dan `approved_by` |
| `T-S16B-01`..`15` lulus | Laporan task dengan keluaran |
| Beranda identik sebelum dan sesudah pemindahan definisi hitung | `T-S16B-13` |
| Aplikasi menyala; validator izin menerima dua resource baru | `T-S16B-14` |
| Log unduhan dan cetak tanpa identitas pasien dan alasan, terbaca di `app.log` | Kutipan log pada laporan task |
| Admin telah memberi izin kepada jabatan pembaca | Kebijakan pada `SysAccessPolicies` |
| Data uji Rawat Inap/IGD/Kamar Bersalin tersedia — dengan izin tulis tersendiri | `T-S16B-16` |

### 32.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-15a` | Pindah definisi hitung Beranda ke `LabOrderDemandQuery` (nol perubahan perilaku) | Kontrak `approved` |
| `MVP-15b` | `VAL-155` pada batal pemeriksaan dan wadah | `MVP-15a` tidak wajib; boleh sejajar |
| `MVP-15c` | Statistik Pesanan BE + FE (`FR-20.5`..`20.9`, `20.12`) | `MVP-15a` |
| `MVP-15d` | Laporan Pembatalan BE + FE (`FR-20.1`..`20.4`, `20.7`..`20.9`, `20.11`, `20.12`), index (disetujui) | `MVP-15b` dianjurkan lebih dulu supaya pembatalan baru selalu beralasan |
| `MVP-15e` | Rilis: admin memberi izin; data uji | `MVP-15c`, `MVP-15d` |
| `POST-MVP` | `S16b-3`; rincian kategori | Keputusan pemilik |

### 32.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir | Pemilik |
|---|---|---|
| ~~Keenam butir `02-backend-architecture.md` 32.10~~ | ✅ **Disetujui 2026-10-20** — tidak lagi memblokir | Yoga Aji Pratama |
| Izin tulis data uji devYoga | Tidak bagi desain; ya bagi `T-S16B-16` | Yoga Aji Pratama |

## 33. Amandemen 2026-11-25 — `EPIC-LAB-21` Penjadwalan ulang pemeriksaan (`S20-1`)

Menurunkan `02-backend-architecture.md` rev 24 bagian 33, `03-frontend-architecture.md` amandemen 2026-11-25,
`erd/data-dictionary.md` rev 14 bagian 24, dan usulan kontrak `LAB-API-v1` `r50`, `LAB-PERM-v1` revision 18,
`LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12` — **keempatnya `approved` 2026-11-25** oleh Yoga Aji Pratama beserta enam butir
33.10. `LAB-INT-v1` `r6` berlaku apa adanya: nol integrasi baru (A9.11). Arsitektur domain `LAB-DA-001` rev 12 bagian A9;
requirement `LAB-RCG-001` rev 14 bagian 0I; decisions rev 143.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Satu kolom (`LabOrder.PlannedDate`), satu tabel
(`LabOrderReschedule`), nol status baru.**

### 33.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Pesanan Lab lahir dengan tanggal rencana (bawaan hari ini WIB); petugas pemegang `LabOrder : Reschedule` membuka Daftar Pasien Lab atau detail pesanan |
| **Titik akhir** | Tanggal rencana berganti beralasan dan tercatat; pesanan tampil di daftar tanggal barunya; pesanan yang tidak datang tampil *Terlewat*; kiosk menampilkan tanggal rencana. **Bukan** bagian epic: pilihan tanggal di layar dokter (`S20-2`) |

**Yang dianggap selesai:** petugas meja penerimaan dapat memindahkan pemeriksaan pasien yang belum siap ke hari lain
tanpa membatalkan pesanan, dengan jejak siapa–kapan–dari-ke–mengapa; sistem menolak memindahkan pesanan yang sampelnya
sudah diambil, yang kunjungannya sudah selesai, yang memuat CITO, atau yang bagian MCU — dengan alasan yang sama di layar
dan di server.

### 33.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P32-01` | Tanggal rencana pada pesanan | **`MISSING / NEW`** — `LabOrder.PlannedDate` |
| `CAP-P32-02` | Riwayat jadwal ulang | **`MISSING / NEW`** — `LabOrderReschedule` (bukan perluasan `LabTransitionHistory`, usulan 33.10 no. 1) |
| `CAP-P32-03` | Aksi izin + pemberian bawaan | **`EXTEND`** — pola atribut dan seeder salin-izin |
| `CAP-P32-05` | Alasan wajib | **`EXISTING / REUSE`** — pola `VAL-74` |
| `CAP-P32-06` | Konkurensi | **`EXISTING / REUSE`** — `LabOrder.Version` |
| `CAP-P32-07` | Penjaga kunjungan selesai | **`EXTEND`** — pola `VAL-67` |
| `CAP-P32-04`, `CAP-P32-08`, `CAP-P32-09` | Jendela status/wadah, CITO, tautan MCU | **`MISSING / NEW`** — `LabRescheduleEligibility` |
| `CAP-P32-10` | Kategori periode *Tanggal Rencana* | **`EXTEND`** |
| `CAP-P32-11` | Penanda kelayakan + *Terlewat* per baris | **`MISSING / NEW`** |
| `CAP-P32-12` | Aksi di detail pesanan | **`EXTEND`** |
| `CAP-P32-13` | Kiosk menampilkan tanggal rencana | **`EXTEND`** |
| `CAP-P32-14` | Ruas opsional pembuatan pesanan | **`EXTEND`** |
| `CAP-P32-15` | Jadwal ulang bukan pembatalan | **`EXISTING / REUSE`** — Laporan Pembatalan tidak disentuh |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Pilihan tanggal di layar dokter poli/IGD/Rawat Inap (`S20-2`) | `LAB-COORD-023` — layar milik modul lain | Dokter menulis *cek {hari}* di catatan; petugas Lab menjadwalkan ulang (`LAB-DEC-269`) |
| Pencabutan CITO pada permintaan | `LAB-DEC-271` | Batal beralasan lalu pesan ulang |
| Laporan jadwal ulang | `LAB-DEC-268` | Riwayat di detail pesanan |
| Pemberitahuan pasien | `S17` | Petugas menghubungi pasien |
| Tombol Tahan/Lanjutkan pesanan di layar | Di luar scope (F32-11) | Lewat API |

### 33.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-21.1` | Setiap pesanan punya tanggal rencana WIB; bawaan hari ini; pemesan boleh mengirim tanggal ke depan; lampau ditolak (`VAL-166`); pesanan lama diisi dari waktu diminta WIB | `AC-339`; `T-S20-01`, `T-S20-02` | `MISSING / NEW` |
| `FR-21.2` | `PUT /lab-orders/{id}/reschedule` mengganti tanggal rencana dan menulis tepat satu riwayat; status, wadah, kunjungan, CITO tidak berubah | `AC-338`, `AC-343`; `T-S20-03` | `MISSING / NEW` |
| `FR-21.3` | Jendela: `Requested`/`Confirmed`/`OnHold`-nya, wadah nihil atau `Planned` (efektif), `Rejected` menolak, `RecollectionRequired`/`Cancelled` diabaikan | `AC-341`, `AC-355`; `T-S20-04`, `T-S20-05` | `MISSING / NEW` |
| `FR-21.4` | Penolakan kunjungan selesai, CITO aktif (termasuk permintaan), dan pesanan bertaut MCU | `AC-347`, `AC-348`, `AC-350`; `T-S20-06`..`T-S20-08` | `MISSING / NEW` |
| `FR-21.5` | Isi: tanggal ≥ hari ini dan ≠ saat ini; alasan wajib; tanpa batas jumlah/jarak | `AC-342`, `AC-349`; `T-S20-09` | `MISSING / NEW` |
| `FR-21.6` | Izin `LabOrder : Reschedule`; seeder salin dari `Hold`; Kepala Instalasi lewat langkah rilis | `AC-340`, `AC-354`; `T-S20-10`, `T-S20-11` | `EXTEND` |
| `FR-21.7` | Penanda `canReschedule` + alasan per pesanan, satu rumus dengan penjaga | `AC-353`; `T-S20-12` | `MISSING / NEW` |
| `FR-21.8` | Daftar pantau: kategori `PlannedDate`, `includeOverdue`, penanda *Terlewat*; bawaan layar daftar kerja *Tanggal Rencana*, Hasil dan Riwayat tetap *Tanggal Order*; API kosong = `OrderDate` | `AC-344`, `AC-346`, `AC-356`; `T-S20-13` | `EXTEND` |
| `FR-21.9` | Riwayat jadwal ulang dibaca pemegang `LabOrder : Read`; tidak masuk Laporan Pembatalan | `AC-352`; `T-S20-15` | `MISSING / NEW` |
| `FR-21.10` | Kiosk menampilkan tanggal rencana, *lebih awal*, *Terlewat*; tetap nol tulis | `AC-351`; `T-S20-16` | `EXTEND` |
| `FR-21.11` | Tanggal rencana tidak menghalangi wadah direncanakan/diambil | `AC-345`; `T-S20-17` | `EXISTING / REUSE` — nol penjaga baru |
| `FR-21.12` | Layar: aksi baris + tombol detail, dialog tanggal + alasan, riwayat, *Dijadwalkan ulang n kali* | `03-frontend-architecture.md` amandemen 2026-11-25; `T-S20-18` | `EXTEND` |
| `FR-21.13` | Versi pada permintaan menolak layar basi | `T-S20-14` | `MISSING / NEW` — disetujui 33.10 no. 2 |

### 33.4 Skenario UAT

Seluruh data samaran. Hari uji: **Senin 2 Desember 2026**.

**Jalur berhasil — pasien belum puasa.** Gula Darah Puasa `LAB-RSMMC-900031` (`Confirmed`, wadah `Planned`) tampil di Daftar
Pasien Lab bawaan hari ini. Gilang memilih *Jadwal Ulang*, mengisi Selasa 3 Desember dan *pasien belum puasa* → pesanan hilang
dari daftar Senin, muncul di daftar Selasa; detail menampilkan *Dijadwalkan ulang 1 kali* dan riwayatnya.

**Jalur berhasil — pasien tidak datang.** Profil Lipid bertanggal Senin tidak diambil sampelnya. Rabu, daftar bawaan memuatnya
dengan *Terlewat 2 hari*; Gilang memindahkannya ke Jumat atas permintaan pasien.

**Jalur berhasil — ambil ulang.** Kalium hemolisis; Gilang meminta ambil ulang lalu memindahkan ke besok → berhasil.

**Jalur berhasil — kiosk.** Pasien datang Jumat untuk rencana Senin → kiosk menampilkan *rencana 02-12-2026 (lebih awal)*;
konfirmasi berjalan.

**Jalur gagal — sampel sudah diambil.** Kolesterol berwadah `Collected` → tombol *Jadwal Ulang* nonaktif *Sampel sudah
diambil…*; panggilan API langsung → `409` pesan yang sama.

**Jalur gagal — CITO.** Troponin CITO belum berwadah → nonaktif *Pesanan memuat pemeriksaan CITO…*; dr. Arif membatalkan
lalu memesan ulang tanpa CITO untuk besok.

**Jalur gagal — MCU dan kunjungan.** HbA1c tambahan MCU → nonaktif *bagian MCU*. Pasien rawat inap sudah pulang → nonaktif
*Kunjungan … sudah selesai*.

**Jalur gagal — izin dan isi.** dr. Nabila (tanpa `Reschedule`) tidak melihat tombol; `PUT` dipaksa → `403`. Gilang memilih
kemarin → `422`; alasan kosong → Simpan nonaktif, dipaksa lewat API → `422`.

### 33.5 Definition of Done

| Butir | Bukti |
|---|---|
| `LAB-API-v1` `r50`, `LAB-PERM-v1` rev 18, `LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12` `approved`, beserta enam butir 33.10 | Tabel status kontrak dan `approved_by` |
| Migration diterapkan ke devYoga atas instruksi; seluruh pesanan lama punya `PlannedDate` = tanggal diminta WIB | Kueri baca-saja hitung `PlannedDate IS NULL` = 0 dan contoh lintas tengah malam |
| `T-S20-01`..`T-S20-18` lulus | Laporan task dengan keluaran |
| Validator izin menerima `LabOrder : Reschedule`; seeder memberi Analis; Kepala Instalasi diberi lewat Role Access | `T-S20-10`, `T-S20-11`; kebijakan pada `SysAccessPolicies` |
| Log jadwal ulang tanpa alasan dan identitas pasien | Kutipan log pada laporan task |
| Laporan Pembatalan dan Beranda tidak berubah angka | Uji regresi `T-S16B-*` terpilih |
| Data uji (pesanan lampau `Confirmed`, MCU di luar paket, CITO pra-wadah, ambil ulang) tersedia — izin tulis tersendiri | `T-S20-*` dengan data asli |

### 33.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-16a` | Migration + `PlannedDate` pada pembuatan pesanan (`FR-21.1`) — rilis bersama, lihat 33.7 `02-backend-architecture.md` | Kontrak `approved` |
| `MVP-16b` | `LabRescheduleEligibility`, `PUT reschedule`, `GET reschedules`, izin + seeder (`FR-21.2`..`21.7`, `21.9`, `21.13`) | `MVP-16a` |
| `MVP-16c` | Daftar pantau + detail + kiosk BE (`FR-21.7`, `21.8`, `21.10`) | `MVP-16b` |
| `MVP-16d` | Frontend: daftar, dialog, detail, kiosk (`FR-21.12`) | `MVP-16c` |
| `MVP-16e` | Rilis: Kepala Instalasi diberi izin; data uji; UAT | `MVP-16d` |
| `POST-MVP` | `S20-2` layar dokter; `LAB-OPEN-056` | `LAB-COORD-023`; keputusan pemilik |

### 33.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Memblokir | Pemilik |
|---|---|---|
| ~~Enam butir `02-backend-architecture.md` 33.10~~ | ✅ **Disetujui 2026-11-25** — tidak lagi memblokir | Yoga Aji Pratama |
| ~~Persetujuan keempat kontrak~~ | ✅ **Disetujui 2026-11-25** | Yoga Aji Pratama |
| Izin tulis data uji devYoga | Tidak bagi desain; ya bagi UAT data asli | Yoga Aji Pratama |
| `LAB-COORD-023` | Tidak — hanya `S20-2` | Pemilik layar poli/IGD/Rawat Inap |

## 34. Amandemen 2026-11-27 — `EPIC-LAB-22` Penyerahan hasil Laboratorium kepada pasien (`S17-1`)

Menurunkan `02-backend-architecture.md` rev 26 bagian 34, `03-frontend-architecture.md` amandemen 2026-11-27,
`erd/data-dictionary.md` rev 15 bagian 25, dan usulan kontrak `LAB-API-v1` `r51`, `LAB-PERM-v1` revision 19,
`LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13` — **keempatnya `approved` 2026-11-27** oleh Yoga Aji Pratama bersama dua belas
butir 34.10 dan butir frontend F-1 (a)/F-2 (a). `LAB-INT-v1` `r6` berlaku apa adanya: nol integrasi otomatis (A10.11). Arsitektur domain
`LAB-DA-001` rev 13 bagian A10; requirement `LAB-RCG-001` rev 16 bagian 0J; decisions rev 147.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Enam tabel baru, nol kolom pada tabel lama, nol status
baru pada pesanan maupun pemeriksaan.**

### 34.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Order Patologi Klinik atau Mikrobiologi berstatus *Selesai* (seluruh pemeriksaan dirilis empat mata) |
| **Titik akhir** | Dokumen hasil versi 1 terarsip; pasien menerima PDF lewat WhatsApp (dicatat *Terkirim*), cetak, atau unduh — hanya bila disiplin sudah diaktifkan dan, bagi pemeriksaan sensitif, sudah disetujui; kolom *Terkirim ke Pasien* berisi angka sebenarnya. **Bukan** titik akhir: halaman verifikasi QR, pengiriman otomatis, versi koreksi |

**Yang dianggap selesai:** sesudah Kepala Instalasi mengaktifkan penyerahan, Analis dapat mengirim hasil final ke nomor
WhatsApp pasien di data induk dalam berkas PDF bersandi tanggal lahir, mencatat berhasil atau gagalnya, dan siapa pun
pembaca hasil melihat berapa kali hasil sudah terkirim. Sebelum aktivasi, seluruh penyerahan tertutup dengan alasan yang
jelas, dan *Preview* tetap tersedia bagi petugas.

### 34.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P34-01` | Pembangkit PDF | **`EXISTING / REUSE`** — `QuestPDF` |
| `CAP-P34-02` | PDF tidak dapat diedit, sandi salinan WhatsApp | **`EXTEND`** — pola `EncryptPdf` Payroll disalin |
| `CAP-P34-03` | Isi dokumen dari hasil dirilis | **`EXTEND`** — `LabPatientResultContentReader` |
| `CAP-P34-04` | Templat lembar hasil pasien | **`MISSING / NEW`** — `LabPatientResultPdfRenderer` |
| `CAP-P34-05` | Order *Selesai* | **`EXISTING / REUSE`** |
| `CAP-P34-06` | Alasan gerbang | **`EXTEND`** — gerbang per order; ruas per pemeriksaan tetap |
| `CAP-P34-08`, `CAP-P34-09`, `CAP-P34-10` | Dokumen berversi, nomor, token QR | **`MISSING / NEW`** — `AGG-LAB-04` |
| `CAP-P34-11` | Arsip privat | **`EXTEND`** — pola Radiologi (34.10 no. 6) |
| `CAP-P34-12`, `CAP-P34-13` | Nomor tujuan ternormalkan, buka WhatsApp | **`EXTEND`** — `LabWhatsAppNumberNormalizer`; `buildWhatsAppUrl` |
| `CAP-P34-14` | Catatan kirim + angka | **`MISSING / NEW`** — `LabPatientResultDelivery` |
| `CAP-P34-15` | Izin tersendiri | **`EXTEND`** — lima aksi + seeder |
| `CAP-P34-16`, `CAP-P34-17` | Kolom/aksi Hasil dan Riwayat, *Preview*/*Print* | **`EXTEND`** |
| `CAP-P34-07` | Persetujuan sebelum penyerahan | **`MISSING / NEW`** — aktivasi per disiplin + persetujuan kedua sensitif (`LAB-DEC-293`..`297`) |

**Yang ditunda, beserta penggantinya selama MVP:**

| Ditunda | Sebab | Pengganti selama MVP |
|---|---|---|
| Halaman verifikasi QR publik (`S17-2`) | `LAB-COORD-015` | QR tercetak dengan token; halaman menyusul |
| Pengiriman WhatsApp otomatis | `LAB-COORD-011` | Kirim manual berbantu (`LAB-DEC-279`) |
| Versi koreksi dan *Perlu kirim ulang* nyata | Pemicu `S6` (`LAB-COORD-018`) | Hanya versi 1; penanda siap |
| Penyerahan hasil Patologi Anatomi | `LAB-DEC-288` | Tetap jalur yang ada |
| Antrean persetujuan tersendiri | F-2 (b) tidak dirancang | Persetujuan di halaman hasil |

### 34.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-22.1` | Order PK/Mikro *Selesai* menerbitkan dokumen versi 1 (nomor `{nomor cetak}-V1`, token acak, arsip privat ber-SHA-256); terbit idempoten; kegagalan PDF tidak menggagalkan `complete`; order lama memperoleh versi 1 saat dibuka | `AC-366`; `T-S17-01` | `MISSING / NEW` |
| `FR-22.2` | Ringkasan dokumen per order: versi, gerbang, angka, *Perlu kirim ulang*, riwayat — `LabExamination : Read` | `AC-360`; `T-S17-02` | `MISSING / NEW` |
| `FR-22.3` | *Preview* bertanda air tanpa QR, tanpa gerbang; PA dan nol rilis ditolak (`VAL-180`) | `AC-358`; `T-S17-03` | `MISSING / NEW` |
| `FR-22.4` | Gerbang satu rumus (lima kode) dipakai cetak, unduh, kirim, dan penanda daftar (`VAL-167`) | `AC-357`, `AC-365`, `AC-370`, `AC-373`; `T-S17-04` | `MISSING / NEW` |
| `FR-22.5` | Cetak/unduh PDF arsip tanpa sandi, terkunci dari pengeditan, teraudit — `LabPatientResult : Print` | `AC-367`; `T-S17-05` | `MISSING / NEW` |
| `FR-22.6` | Persiapan WhatsApp: nomor ternormalkan, teks pesan tanpa nama pasien; nomor kosong/tidak valid/tanggal lahir kosong ditolak (`VAL-168`, `169`) | `AC-359`, `AC-369`; `T-S17-06` | `MISSING / NEW` |
| `FR-22.7` | Salinan WhatsApp bersandi `HHBBTTTT`, tidak disimpan | `AC-367`; `T-S17-07` | `MISSING / NEW` |
| `FR-22.8` | Catat kirim *Terkirim*/*Gagal* + alasan, snapshot nomor, `clientRequestId` idempoten; tanpa batas (`VAL-170`..`172`) | `AC-360`..`AC-362`; `T-S17-08` | `MISSING / NEW` |
| `FR-22.9` | Persetujuan kedua per versi bagi order bersensitif; penyetuju bukan perilis (`VAL-173`..`177`) | `AC-373`..`AC-375`; `T-S17-09` | `MISSING / NEW` |
| `FR-22.10` | Aktivasi per disiplin bawaan nonaktif, beralasan, berjejak, dapat dibalik; aktivasi menuntut penegasan daftar sensitif dan alamat verifikasi (`VAL-178`) | `AC-370`..`AC-372`; `T-S17-10` | `MISSING / NEW` |
| `FR-22.11` | Daftar pemeriksaan sensitif: tambah, cabut beralasan (`VAL-179`) | `AC-373`; `T-S17-11` | `MISSING / NEW` |
| `FR-22.12` | Lima aksi izin; seeder `Send`/`Print` dari `LabOrder : Hold`; `LabPatientDeliverySetting` lewat langkah rilis | `AC-364`, `AC-371`; `T-S17-12` | `EXTEND` |
| `FR-22.13` | Daftar pantau: angka, *Perlu kirim ulang*, ruas gerbang dalam satu proyeksi | `AC-360`, `AC-376`; `T-S17-13` | `EXTEND` |
| `FR-22.14` | Layar: kolom + aksi kirim di Hasil dan Riwayat; *Preview*/*Print*/unduh + ringkasan + persetujuan di halaman hasil; setelan penyerahan (letak F-1) | `03-frontend-architecture.md` amandemen 2026-11-27; `T-S17-14` | `EXTEND` |

### 34.4 Skenario UAT

Seluruh data samaran. Hari uji: **Senin 2 Desember 2026**.

**Jalur berhasil — kirim pertama.** PK diaktifkan dr. Bima pukul 08.00 (*Konfirmasi LAB-SIGN-002*). Order
`LAB-RSMMC-900040` *Selesai* 10.05 → Hasil dan Riwayat: *Terkirim ke Pasien* `0`, aksi aktif. Gilang memilih *Kirim
Hasil ke Pasien* → PDF `PK-26-000123-V1.pdf` terunduh, WhatsApp terbuka ke `6281234567890`; ia melampirkan, mengirim,
memilih **Terkirim** → angka `1`. Berkas terbuka dengan sandi tanggal lahir pasien; tanpa sandi tidak terbuka.

**Jalur berhasil — kirim ulang dan cetak.** Pasien kehilangan pesan → kiriman kedua → angka `2`. Pasien datang ke loket →
*Print Hasil* mencetak versi 1 tanpa sandi; PDF tidak dapat diedit.

**Jalur berhasil — sensitif.** Order PK memuat *Anti-HIV* yang ditandai sensitif → aksi nonaktif *Menunggu persetujuan
penyerahan hasil sensitif*. dr. Bima (bukan perilis) menyetujui di halaman hasil → aksi aktif.

**Jalur gagal — belum aktif.** Mikrobiologi belum diaktifkan → *Print Hasil* dan kirim nonaktif *Penyerahan hasil ke
pasien belum diaktifkan untuk Mikrobiologi*; `GET …/file` dipaksa → `409`. *Preview* tetap terbuka bertanda air.

**Jalur gagal — nomor.** Pasien bernomor `0215551234` → *Nomor WhatsApp pasien tidak valid — perbarui di data pasien*;
tidak ada isian nomor lain. Pasien tanpa nomor → *belum tercatat*.

**Jalur gagal — gagal kirim.** Nomor tidak terdaftar → Gilang memilih **Gagal** + *Nomor tidak terdaftar di WhatsApp* →
catatan tercatat, angka tetap; *Lainnya* tanpa keterangan → Simpan nonaktif, dipaksa → `422`.

**Jalur gagal — persetujuan dan izin.** dr. Aditya (perilis) mencoba menyetujui → `409` *Penyetuju tidak boleh perilis
hasil pada order ini*. dr. Nabila (tanpa `Send`) tidak melihat aksi kirim; `POST deliveries` dipaksa → `403`. Analis
mencoba mengaktifkan → `403`. Klik ganda *Terkirim* → satu catatan.

### 34.5 Definition of Done

| Butir | Bukti |
|---|---|
| `LAB-API-v1` `r51`, `LAB-PERM-v1` rev 19, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13` `approved`, beserta 34.10 dan F-1/F-2 | Tabel status kontrak dan `approved_by` |
| Migration diterapkan ke devYoga atas instruksi; enam tabel ada | Kueri baca-saja `information_schema` |
| `T-S17-01`..`T-S17-14` lulus | Laporan task dengan keluaran |
| PDF arsip terbuka tanpa sandi dan menolak penyuntingan; salinan WhatsApp menolak dibuka tanpa sandi | Uji berkas pada laporan task |
| Validator izin menerima lima aksi; seeder memberi Analis `Send`/`Print`; Kepala Instalasi diberi `LabPatientDeliverySetting` lewat Role Access | `SysAccessPolicies` |
| Log tanpa nomor WhatsApp, tanggal lahir, nilai hasil, alasan bebas, token | Kutipan log pada laporan task |
| `complete` tetap berhasil ketika PDF gagal dibangkitkan | Uji harness |
| Aktivasi nyata **bukan** syarat selesai — menunggu `LAB-OPEN-057` | Dicatat pada laporan rilis |

### 34.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-17a` | Migration + model + konfigurasi; aktivasi dan daftar sensitif (`FR-22.10`, `22.11`); izin + seeder (`FR-22.12`) | Kontrak `approved` |
| `MVP-17b` | Isi dokumen, templat PDF, arsip, terbit versi 1, ringkasan, *Preview*, gerbang, cetak/unduh (`FR-22.1`..`22.5`) | `MVP-17a` |
| `MVP-17c` | Persiapan dan salinan WhatsApp, catat kirim, persetujuan kedua, daftar pantau (`FR-22.6`..`22.9`, `22.13`) | `MVP-17b` |
| `MVP-17d` | Frontend (`FR-22.14`) | `MVP-17c`; F-1/F-2 diputuskan |
| `MVP-17e` | Rilis: langkah rilis izin, data uji, UAT dengan akun asli | `MVP-17d` |
| `POST-MVP` | Aktivasi nyata (`LAB-OPEN-057`, `LAB-SIGN-002`, `LAB-OPEN-048`); `S17-2`; gerbang otomatis; versi koreksi `S6` | Pihak klinis, keamanan, platform |

### 34.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| ~~Dua belas butir 34.10~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-11-27** |
| ~~F-1 letak setelan; F-2 letak persetujuan~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-11-27** — F-1 (a), F-2 (a) |
| `LabPatientResult:VerificationBaseUrl` — alamat halaman verifikasi kelak | Pemilik platform | Tidak bagi pembangunan; **ya** bagi aktivasi (`VAL-178`) |
| Penyimpanan privat per area diterima (`LAB-COORD-019`) | Pemilik platform / Yoga | Diterima lewat 34.10 no. 6 |
| Lisensi `QuestPDF` *Community* (`ARCH-GAP-LAB-26`) | Pemilik platform | Tidak — risiko bersama |
| Nota `LAB-OPEN-057` (konfirmasi, daftar sensitif, penyetuju) | dr. Bima Prasetya, Sp.PK | Tidak bagi pembangunan; **ya** bagi aktivasi |

## 35. Amandemen 2026-12-08 — `EPIC-LAB-23` Jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`)

Menurunkan `03-frontend-architecture.md` amandemen 2026-12-08 (butir `F21-1`..`F21-7`), `02-backend-architecture.md`
bagian 35, `LAB-INT-v1` `r7` bagian 11, dan `LAB-PERM-v1` revision 20 bagian 22 — **kontrak dan butir `F21-*` `approved` 2026-12-08** oleh Yoga Aji Pratama; dokumen tetap `draft`. Decisions rev
149 (`LAB-DEC-299`..`LAB-DEC-309`, `BR-158`); capability map revision 12. `LAB-API-v1`, `LAB-VAL-v1`, dan `LAB-STATE-v1`
tidak berubah.

**Seluruh yang disebut di bawah sudah tercatat pada dokumen itu. Nol tabel, nol endpoint, nol izin baru, nol status
baru.**

### 35.1 Batas epic

| Batas | Isi |
|---|---|
| **Titik mulai** | Petugas Penerimaan Sampling/Specimen mencari pasien lewat filter dan mendapat nol hasil |
| **Titik akhir** | Pasien baru tersimpan oleh Manajemen Pasien dan **sudah terpilih** di Penerimaan, siap dilanjutkan ke pemilihan pemeriksaan. **Bukan** titik akhir: kunjungan dan pesanan — keduanya jalur Penerimaan yang sudah ada |

**Yang dianggap selesai:** pemegang `Patient : Create` yang tidak menemukan pasien cukup menekan satu tombol, melengkapi
data di Tambah Pasien tanpa mengetik ulang nama, NIK, dan tanggal lahir, lalu kembali ke Penerimaan dengan pasien itu
sudah terpilih. Petugas tanpa izin melihat tombol nonaktif beralasan. Laboratorium tetap tidak menulis data pasien.

### 35.2 Kemampuan `MUST HAVE`

| ID kemampuan asal | Kemampuan | Disposisi |
|---|---|---|
| `CAP-P37-01` | Keputusan izin ketat | **`EXISTING / REUSE`** — `useEffectivePermissions().decide` |
| `CAP-P37-02` | Peringatan pencarian tanpa hasil | **`EXTEND`** — teks `LAB-DEC-306` + tombol |
| `CAP-P37-03` | Simpan pasien atas izin `Patient : Create` | **`EXTEND`** (milik Manajemen Pasien) — butir 1 `LAB-COORD-024`, jalur `/admin` yang sudah ada |
| `CAP-P37-04` | Isian awal sekali pakai | **`EXISTING / REUSE`** — pola `FE-MCU-009` |
| `CAP-P37-05` | Kembali membawa pasien baru | **`EXTEND`** (milik Manajemen Pasien) — butir 2 `LAB-COORD-024` |
| `CAP-P37-06` | No. RM terbit saat Simpan | **`EXISTING / REUSE`** |
| `CAP-P37-07` | Pilih pasien dari alamat | **`EXTEND`** — jalur kembali baru: ID saja, pesan gagal, `onSelect` |
| `CAP-P37-08` | Penolakan NIK ganda | **`EXISTING / REUSE`** — Manajemen Pasien |
| `CAP-P37-09` | Konfirmasi sebelum isian hilang | **`MISSING / NEW`** — fungsi `hasReceptionInput` + `ConfirmModal` yang ada |

### 35.3 Functional requirement

| ID | Kebutuhan | Dapat diuji lewat | Disposisi |
|---|---|---|---|
| `FR-23.1` | Peringatan pencarian non-kiosk tanpa hasil berbunyi persis `LAB-DEC-306` dan memuat tombol *Daftarkan Pasien Baru*; tidak tampil di jalur kiosk maupun pencarian berhasil | `AC-377`; `T-S21-01` | `EXTEND` |
| `FR-23.2` | Tombol aktif hanya bila keputusan ketat `Patient : Create` = `allowed`; `denied` nonaktif dengan keterangan `LAB-DEC-301`; `unknown` nonaktif tanpa menyatakan *belum berhak* | `AC-378`; `T-S21-02` | `EXISTING / REUSE` |
| `FR-23.3` | Bila ada isian penerimaan, muncul konfirmasi `LAB-DEC-302`; tanpa isian langsung pindah | `AC-380`; `T-S21-04`, `T-S21-10` | `MISSING / NEW` |
| `FR-23.4` | Tambah Pasien terbuka berisi nama, NIK (+ *KTP* bila 16 digit), tanggal lahir; alamat hanya memuat token | `AC-379`; `T-S21-03` | `EXISTING / REUSE` |
| `FR-23.5` | Sesudah Simpan, pasien ber-ID sama terpilih; tanpa ID, ID beda, atau galat → *Pasien belum dipilih — cari kembali*; parameter dibuang dari alamat | `AC-381`, `AC-382`, `AC-386`; `T-S21-05`, `T-S21-06` | `EXTEND` |
| `FR-23.6` | Jalur kiosk Penerimaan tidak berubah | `T-S21-07` | `EXISTING / REUSE` |
| `FR-23.7` | Tambah Pasien menyimpan lewat `POST …/patients/admin` (butir 1, Manajemen Pasien) | `AC-384`, `AC-385`; `T-S21-08` | `EXTEND` |
| `FR-23.8` | Tambah Pasien menambah `patientId` + `medicalRecordNumber` ke `returnTo` sesudah Simpan (butir 2, Manajemen Pasien) | `AC-381`, `AC-386`; `T-S21-05`, `T-S21-08` | `EXTEND` |
| `FR-23.9` | Source Laboratorium tidak memanggil endpoint tulis pasien | `AC-383`; `T-S21-09` | `EXISTING / REUSE` |

### 35.4 Skenario UAT

**Jalur berhasil.** Dokter Umum (pemegang `Patient : Create`) mencari *Rina Kartika*, NIK `3174055203900002`, lahir
12-03-1990 → nol hasil → *Daftarkan Pasien Baru* → Tambah Pasien sudah berisi ketiganya → melengkapi jenis kelamin,
alamat, HP → Simpan → kembali ke Penerimaan; Rina terpilih dengan No. RM barunya; alamat bersih → memilih *Darah
Lengkap* dan melanjutkan penerimaan seperti biasa.

**Jalur berhasil — ada isian.** Petugas sudah memilih dua pemeriksaan sebelum sadar pasien belum terdaftar → menekan
tombol → konfirmasi *Isian pemeriksaan/specimen yang sudah diketik akan hilang. Lanjutkan?* → *Lanjutkan* → alur di
atas; dua pemeriksaan dipilih ulang sesudah kembali.

**Jalur gagal — tanpa izin.** Gilang (Analis, tanpa `Patient : Create`) → tombol nonaktif dengan keterangan *Anda belum
berhak mendaftarkan pasien baru — minta petugas pendaftaran*; tidak ada perpindahan.

**Jalur gagal — NIK sudah dipakai.** Simpan ditolak *Nomor identitas sudah digunakan oleh patient lain.* → petugas
menekan Batal → Penerimaan menampilkan *Pasien belum dipilih — cari kembali* → mencari dengan NIK → pasien lama
ditemukan.

**Jalur gagal — pencarian sesudah kembali galat.** Server pencarian menjawab `500` → tidak ada pasien terpilih, pesan
*cari kembali*; petugas mencari ulang dengan No. RM.

### 35.5 Definition of Done

| Butir | Bukti |
|---|---|
| Butir `F21-1`..`F21-7` dan kedua kontrak `draft` disetujui pemilik modul | Catatan persetujuan di manifest |
| `LAB-COORD-024` butir 1 disetujui pemegang Manajemen Pasien dan terpasang | Commit/PR Manajemen Pasien; `T-S21-08` (a) |
| Butir 2 terpasang — atau rilis bertahap dicatat (`LAB-DEC-305`) | `T-S21-05` dengan data nyata |
| `T-S21-01`..`T-S21-10` lulus | Laporan task dengan keluaran |
| Bukti `403` sebelum butir 1 dan berhasil sesudahnya dengan akun nyata | `T-S21-08`, tangkapan respons tanpa data pribadi |
| Admin Role Access memberi `Patient : Create` kepada jabatan yang disepakati, termasuk Administrator yang membutuhkannya | `SysAccessPolicies` (baca-saja) |
| Nol panggilan tulis pasien di source Laboratorium | `T-S21-09` |

### 35.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-18a` | Manajemen Pasien: butir 1 (`FR-23.7`) dan butir 2 (`FR-23.8`) | `LAB-COORD-024` disetujui pemegangnya |
| `MVP-18b` | Frontend Laboratorium (`FR-23.1`..`23.6`, `23.9`) | Kontrak dan `F21-*` disetujui; **digabung sesudah** butir 1 `MVP-18a` (`F21-4`) |
| `MVP-18c` | Rilis: pemberian izin oleh admin Role Access, UAT akun nyata (`T-S21-08`) | `MVP-18b` |
| `POST-MVP` | Formulir pendaftaran di modal/laci tanpa pindah halaman (alternatif yang ditolak sementara, putaran 37); penyimpanan draf isian Penerimaan | Keputusan baru |

### 35.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| ~~Butir `F21-1`..`F21-7`~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-08** bersama `LAB-INT-v1` `r7` dan `LAB-PERM-v1` revision 20 |
| `LAB-COORD-024` butir 1 dan 2 | Pemegang Manajemen Pasien (lewat Rivenjxv bila belum jelas) + Yoga Aji Pratama | Butir 1: **ya** bagi rilis `MVP-18b`. Butir 2: tidak — rilis bertahap |
| Jabatan yang diberi `Patient : Create` (Lab, Administrator) | Admin Role Access / manajemen rumah sakit | Tidak bagi pembangunan; **ya** bagi manfaat rilis |

## 36. Amandemen 2026-12-10 — `EPIC-LAB-24` Validasi dan rilis Patologi Anatomi (`S4e`)

Dasar: decisions rev 153 (`LAB-DEC-318`..`323`, BR-160; `LAB-DEC-174`). Rancangan: `02-backend-architecture.md` bagian 36,
`03-frontend-architecture.md` amandemen 2026-12-10. Kontrak `LAB-API-v1` `r52` (`approved` 2026-12-10).

### 36.1 Batas epic

| Titik mulai | Titik akhir |
|---|---|
| Laporan PA sudah Final (`EPIC-LAB-13`) | Laporan dirilis oleh Sp.PA kedua, tercatat di rekam medis, order dapat diselesaikan, dan hasil dapat diserahkan kepada pasien bila PA diaktifkan |

**Bukan bagian epic:** koreksi sesudah rilis (`S6`), nilai kritis PA (`S5`), gambar/HL7/dua bahasa, pemakaian nyata
sebelum `LAB-SIGN-002`/`LAB-REQ-027`/`LAB-REQ-028`.

### 36.2 Kemampuan `MUST HAVE`

1. Validasi laporan PA oleh pemegang kode validasi PA, termasuk penulisnya.
2. Rilis oleh Sp.PA lain, tanpa jalur pengecualian.
3. *Kembalikan ke penulis* beralasan.
4. Antrean Validasi memuat laporan PA; order PA dapat diselesaikan.
5. Dokumen rekam medis PA dan pembacaannya di berkas.
6. Laporan operasional dan Beranda menghitung PA.
7. Penyerahan hasil PA kepada pasien dengan templat PDF PA.

### 36.3 Functional requirement

| ID | Requirement | Keputusan |
|---|---|---|
| `FR-24.1` | `POST …/pathology-report/validate` sesuai BR-160 butir 2 | `LAB-DEC-319` |
| `FR-24.2` | `POST …/pathology-report/release` sesuai BR-160 butir 3, 6, 8 | `LAB-DEC-174`, `319`, `321` |
| `FR-24.3` | `POST …/pathology-report/return` sesuai BR-160 butir 4 | `LAB-DEC-320` |
| `FR-24.4` | Penjaga simpan/buka kembali `VAL-181`/`182`; tambah pemeriksaan `VAL-188` | BR-160 butir 5; `LAB-OPEN-058` |
| `FR-24.5` | Antrean validasi berbutir laporan PA; kartu Beranda | `LAB-DEC-322` |
| `FR-24.6` | Pembaca berkas rekam medis PA | `LAB-DEC-321` |
| `FR-24.7` | PA dalam `LabReleasableDisciplines`: laporan, Beranda, `resultProgress` | `LAB-DEC-322` |
| `FR-24.8` | Penyerahan hasil PA: aktivasi, isi dokumen, templat PDF | `LAB-DEC-323` |
| `FR-24.9` | Layar: tombol halaman laporan PA, antrean, panel hasil pasien | `F22-1`..`F22-6` |

### 36.4 Skenario UAT

| ID | Skenario | Hasil yang diharapkan |
|---|---|---|
| `T-S4E-01` | Sp.PA A memfinalkan lalu memvalidasi laporannya | `200`, tanpa penanda pengecualian |
| `T-S4E-02` | A mencoba merilis | `422` `VAL-186` |
| `T-S4E-03` | Sp.PA B merilis | `200`; pemeriksaan pesanan *Dirilis*; satu dokumen rekam medis |
| `T-S4E-04` | B mengembalikan laporan tervalidasi lain beralasan | Laporan *Draft*; riwayat validasi tetap terbaca |
| `T-S4E-05` | Analis menekan Validasi lewat API | `403` sebab penunjukan |
| `T-S4E-06` | Analis menyelesaikan order PA yang laporannya dirilis | `200` |
| `T-S4E-07` | Laporan jumlah dan waktu penyelesaian bulan berjalan | Angka PA tampil |
| `T-S4E-08` | Kepala Instalasi mengaktifkan PA; analis *Preview*/*Print* | PDF PA sesuai 36.10 butir 7 |
| `T-S4E-09` | Berkas rekam medis pasien | Laporan PA terrilis tampil |

### 36.5 Definition of Done

Harness AC-392..AC-401 lulus beserta dua kontrol negatif; build backend dan frontend bersih; uji unit dan E2E API tiruan
`r52`; migration diterapkan ke devYoga **atas izin tersendiri**; `T-S4E-*` dengan dua akun Sp.PA bila tersedia — bila
belum, dicatat sebagai batas verifikasi.

### 36.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-19a` | Migration + model + kode PA + `LabReleasableDisciplines` + validasi/rilis/kembalikan + penjaga (`FR-24.1`..`24.4`, `24.7`) | Kontrak `r52` `approved`; izin membuat migration |
| `MVP-19b` | Antrean + Beranda, penjaga penyelesaian, rekam medis (`FR-24.5`, `24.6`) | `MVP-19a` |
| `MVP-19c` | Penyerahan hasil PA (`FR-24.8`) | `MVP-19a` |
| `MVP-19d` | Frontend (`FR-24.9`) | `MVP-19a`..`19c` |
| `MVP-19e` | Rilis: Role Access Sp.PA, kode PA HR, dua Sp.PA, aktivasi PA, UAT | `LAB-SIGN-002`, `LAB-REQ-027`, `LAB-REQ-028` |

### 36.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| ~~Kontrak `r52` + butir 36.10 + `F22-*`~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-10** |
| ~~`LAB-OPEN-058` pemeriksaan baru sesudah rilis~~ | Yoga Aji Pratama | ✅ **Ditolak** — `LAB-DEC-324` |
| `LAB-SIGN-002`, `LAB-REQ-027`, `LAB-REQ-028` | `DR-LAB-003`, Human Resource, dr. Bima | Tidak bagi pembangunan; **ya** bagi go-live |

## 37. Amandemen 2026-12-10 (kedua) — `EPIC-LAB-25` Nilai kritis dan pelaporannya (`S5`)

Dasar: decisions rev 156 (`LAB-DEC-326`..`338`, BR-161 + amandemen putaran 42, `AC-402`..`416`); capability map rev 13;
`LAB-DA-001` rev 15 A12. Rancangan: `02-backend-architecture.md` bagian 37, `03-frontend-architecture.md` amandemen
2026-12-10 (kedua). Kontrak `LAB-API-v1` `r53` (`approved` 2026-12-10).

### 37.1 Batas epic

| Titik mulai | Titik akhir |
|---|---|
| Analis menyimpan hasil yang memenuhi aturan kritis yang disetujui dan berlaku | Laporan baca ulang lengkap tercatat untuk setiap hasil kritis yang dirilis, eskalasi berhenti, dan order dapat diselesaikan |

**Bukan bagian epic:** isi klinis aturan MB, kondisi PA, angka batas waktu (`LAB-OPEN-041`/`046`/`047` — diisi lewat layar
epic ini oleh pemiliknya); WhatsApp/email otomatis (`LAB-COORD-017`); koreksi hasil yang menutup kejadian (`S6`);
layar dokter di poliklinik/IGD/Rawat Inap; lonceng navbar (`LAB-COORD-026`); hasil rujukan luar (`S18`).

### 37.2 Kemampuan `MUST HAVE`

| No | Kemampuan | Asal |
|---:|---|---|
| 1 | Penanda kritis PK/MB/PA sejak hasil disimpan; antrean mendahulukannya | `CAP-P41-01`, `02`, `05`, `08`, `10`, `25` |
| 2 | Kejadian kritis dibuka tepat sekali saat rilis, dengan batas waktu dari setelan berlaku | `CAP-P41-11`, `12` |
| 3 | Pemberitahuan dalam aplikasi ke dokter pemesan dan DPJP; WhatsApp manual berbantu | `CAP-P41-14`, `16`..`20` |
| 4 | Laporan baca ulang lima isian dan catatan tambahan | `CAP-P41-12`, `19` |
| 5 | Eskalasi otomatis per tingkat | `CAP-P41-21`, `22` |
| 6 | Daftar pantau kejadian belum tuntas | `CAP-P41-23` |
| 7 | Penjaga penyelesaian order | `CAP-P41-13` |
| 8 | Pengajuan berpenyetuju dan bertanggal berlaku untuk batas kritis PK, setelan batas waktu, aturan MB, kondisi PA | `CAP-P41-03`, `04`, `06`, `07`, `09`, `22` |
| 9 | Izin baru dan seeder | `CAP-P41-24` |

**Ditunda:** pembacaan lonceng oleh dokter — pengganti selama MVP: telepon, WhatsApp manual, daftar pantau, eskalasi
(`LAB-DEC-337`). Penutupan kejadian karena koreksi — pengganti: prosedur manual `LAB-DEC-315` (`ARCH-GAP-LAB-35`).

### 37.3 Functional requirement

| ID | Requirement | Bukti uji | Disposisi |
|---|---|---|---|
| `FR-25.1` | Penilai penanda PK dari riwayat batas **disetujui** menurut `EffectiveAt`; MB per isolat dan per baris; kolom penanda pemeriksaan | `AC-403`, `AC-412`..`414` | `EXTEND` |
| `FR-25.2` | Laporan PA: kondisi kritis terpilih, `VAL-201`; data induk kondisi berpengajuan | `AC-403`, `AC-410` | `MISSING / NEW` |
| `FR-25.3` | Antrean Validasi `isCritical` dan urutan kritis → cito → waktu tunggu | `AC-403` | `EXTEND` |
| `FR-25.4` | Opener kejadian di kedua titik rilis; salinan tingkat; percobaan *Pending* penerima utama (`LAB-DEC-338`, `LAB-OPEN-060`) | `AC-404`, `AC-416` | `MISSING / NEW` |
| `FR-25.5` | Pekerja: kirim lewat `IHrdNotificationService`, kirim ulang, *GaveUp* | `AC-405`, `AC-415` | `MISSING / NEW` (pola `EXISTING / REUSE`) |
| `FR-25.6` | Pekerja: eskalasi satu per tingkat, berhenti saat tuntas | `AC-406`, `AC-407` | `MISSING / NEW` |
| `FR-25.7` | `lab-critical-events`: daftar pantau, rincian, per pesanan, pilihan penerima | `AC-411` | `MISSING / NEW` |
| `FR-25.8` | Laporan baca ulang (+ kelompok sepesanan) dan catatan tambahan; `VAL-191`..`197` | `AC-407`..`409` | `MISSING / NEW` |
| `FR-25.9` | WhatsApp manual: persiapan dan pencatatan, `VAL-203` | `AC-405` | `EXTEND` (pola `S17-1`) |
| `FR-25.10` | Penjaga penyelesaian `VAL-202` | `AC-402` | `EXTEND` |
| `FR-25.11` | Batas kritis PK: `VAL-189` saat buat; *berlaku mulai*; pengesahan nilai lama; terapkan terjadwal; daftar *belum disetujui* | `AC-412`, `AC-413` | `EXTEND` |
| `FR-25.12` | Setelan batas waktu berversi dan berpengajuan | `AC-410`, `AC-413` | `MISSING / NEW` |
| `FR-25.13` | Aturan MB: tulis menjadi pengajuan; data lama menjadi pengajuan | `AC-410`, `AC-414` | `EXTEND` |
| `FR-25.14` | Izin `LabCriticalEvent`, `LabCriticalSla`, `LabPathologyCriticalCondition` + seeder | — | `MISSING / NEW` |
| `FR-25.15` | Layar `F23-1`..`F23-10` | `AC-402`..`416` | `MISSING / NEW` |

### 37.4 Skenario UAT

| ID | Skenario | Hasil yang diharapkan |
|---|---|---|
| `T-S5-01` | Analis membuat batas nilai berisi batas kritis | `422` `VAL-189` |
| `T-S5-02` | Kalium lama (batas *belum disetujui*) diisi 7,2 | Tanpa penanda |
| `T-S5-03` | Kepala Instalasi mengesahkan pengajuan ulang Kalium, *berlaku mulai* +30 menit; Kalium 7,0 diisi sebelum dan 7,1 sesudah | Pertama tanpa penanda; kedua **KRITIS** |
| `T-S5-04` | Pengusul menyetujui pengajuannya sendiri | `403` `VAL-33` |
| `T-S5-05` | Hasil kritis di Antrean Validasi bersama cito biasa | Hasil kritis teratas |
| `T-S5-06` | Hasil kritis dirilis | Satu kejadian; lonceng dokter pemesan/DPJP tercatat *Sent* ≤ 2 menit; rilis ulang tidak membuat kejadian kedua |
| `T-S5-07` | Pesanan rujukan luar tanpa dokter berakun | Percobaan *NoAccount*; kejadian tetap menuntut laporan |
| `T-S5-08` | Order diselesaikan sebelum laporan | `409` `VAL-202`, butir *Kritis belum dilaporkan* |
| `T-S5-09` | Laporan tanpa centang baca ulang / sarana *Lainnya* tanpa keterangan / waktu di masa depan | `422` `VAL-194` / `VAL-193` / `VAL-195` |
| `T-S5-10` | Laporan lengkap dengan penerima ketikan *Perawat ruangan* | Kejadian *Tuntas*; order dapat diselesaikan |
| `T-S5-11` | Batas waktu tingkat 1 lewat tanpa laporan | Satu eskalasi; penerima tingkat 1 dikabari; putaran berikutnya tidak menggandakan |
| `T-S5-12` | Laporan kedua atas kejadian tuntas | `409` `VAL-191`; catatan tambahan diterima, laporan asli utuh |
| `T-S5-13` | Kalium dan Natrium kritis sepesanan dilaporkan sekali | Dua laporan berisi sama, satu `RecordingBatchId` |
| `T-S5-14` | Disiplin tanpa setelan | Daftar pantau *Batas waktu belum disetel*; nol eskalasi |
| `T-S5-15` | Aturan MB *hanya kuman* disetujui; isolat tumbuh tanpa uji kepekaan | Isolat dan pemeriksaan **KRITIS** |
| `T-S5-16` | PA Kritis tanpa kondisi saat daftar kondisi berisi | `422` `VAL-201` |
| `T-S5-17` | Teks WhatsApp dan isi lonceng diperiksa | Tanpa nama pasien, pemeriksaan, nilai |
| `T-S5-18` | Analis tanpa `LabCriticalEvent : Report` mencatat laporan | `403` |

### 37.5 Definition of Done

| Butir | Bukti |
|---|---|
| Harness `AC-402`..`AC-416` lulus beserta tiga kontrol negatif (37.12) | Keluaran uji |
| Build backend dan frontend bersih | Log build |
| Uji unit dan E2E API tiruan `r53` | Keluaran uji |
| Migration `AddLabCriticalEventReporting` diterapkan ke devYoga **atas izin tersendiri** | `migrations list` |
| `T-S5-*` dengan akun asli, pekerja hidup, dua akun pengusul/penyetuju | Catatan UAT; yang tak dapat dijalankan dicatat sebagai batas verifikasi |
| Log audit tanpa nilai/nama pasien | Pemeriksaan log |

### 37.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-20a` | Migration + model + enum + izin/seeder (`FR-25.14`) | Kontrak `r53` `approved`; izin membuat migration |
| `MVP-20b` | Pengajuan bertanggal berlaku empat sasaran (`FR-25.2` data induk, `25.11`..`25.13`) | `MVP-20a` |
| `MVP-20c` | Penilai penanda + antrean + kondisi PA pada laporan (`FR-25.1`..`25.3`) | `MVP-20b` |
| `MVP-20d` | Kejadian, laporan, catatan tambahan, WhatsApp, daftar pantau, penjaga (`FR-25.4`, `25.7`..`25.10`) | `MVP-20c` |
| `MVP-20e` | Pekerja: kirim, eskalasi, terapkan terjadwal (`FR-25.5`, `25.6`) | `MVP-20d` |
| `MVP-20f` | Frontend `F23-*` (`FR-25.15`) | `MVP-20a`..`20e` |
| `MVP-20g` | Rilis: Role Access penyetuju, isi klinis, setelan disetujui, UAT | `LAB-OPEN-041`/`046`/`047`, `LAB-SIGN-002` |
| `POST-MVP` | Lonceng terbaca dokter | `LAB-COORD-026` |

### 37.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| ~~Kontrak `r53` + dua belas butir 37.10 + `F23-*`~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-10** |
| ~~`LAB-OPEN-060` *episode aktif* (37.10 butir 7)~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-10** bersama 37.10 |
| Rute tautan pemberitahuan (37.10 butir 11) | Yoga Aji Pratama | Tidak — dikunci saat `plan-module-delivery` |
| `LAB-OPEN-041`, `046`, `047` isi klinis | `DR-LAB-002`, `DR-LAB-003`, Kepala Instalasi | Tidak bagi pembangunan; **ya** bagi go-live |
| `LAB-COORD-026` izin baca dan lonceng | Human Resource | Tidak; go-live bagian lonceng |

## 38. Amandemen 2026-12-16 — `EPIC-LAB-26` Koreksi ganti nilai sesudah rilis (`S6-1`)

> **Status: kontrak `approved`** 2026-12-16 — `LAB-API-v1` `r55` beserta seluruh pendampingnya, 38.10, dan `F24-*` disetujui
> Yoga Aji Pratama (*"saya setujui lanjutkan"*). Boleh diteruskan ke `plan-module-delivery`.

Dasar: decisions rev 159 (`LAB-DEC-340`..`353`, BR-162 + amandemen putaran 44, `AC-417`..`430`); capability map rev 14
(`CAP-P43-01`..`28`); `LAB-DA-001` rev 16 A13. Rancangan: `02-backend-architecture.md` bagian 38,
`03-frontend-architecture.md` amandemen 2026-12-16, `erd/data-dictionary.md` bagian 27, kontrak `r55`/`r26`/`r16`/rev
23/`r10`.

### 38.1 Batas epic

| Titik mulai | Titik akhir |
|---|---|
| Pemegang kode validasi disiplin menemukan hasil **terrilis** yang keliru, pada disiplin yang koreksinya sudah diaktifkan | Pengajuan diputus (disetujui, ditolak, atau ditarik); bila disetujui: versi baru berlaku, versi lama tetap terbaca, kejadian kritis disesuaikan, dokter diberi tahu, dokumen pasien versi berikutnya dapat diserahkan, dan rekam medis menampilkan versi berlaku bertanda *pernah diralat* |

**Bukan bagian epic:** tarik hasil karena salah pasien (`S6-2`, `DEC-LAB-034`); laporan jumlah dan alasan koreksi
(`LAB-DEC-348`); tampilan riwayat versi dan penolakan addendum di layar Rekam Medis (milik `BC-MRC`, `LAB-COORD-027`);
hasil Mikrobiologi *Sementara* (`S4d-2`); lonceng terbaca dokter (`LAB-COORD-026`); perubahan tagihan.

### 38.2 Kemampuan `MUST HAVE`

| No | Kemampuan | Asal |
|---:|---|---|
| 1 | Aktivasi koreksi per disiplin, bawaan nonaktif; PK/MB hanya dengan konfirmasi `LAB-SIGN-002` | `LAB-DEC-350`; pola `LAB-DC-079` (tanpa baris CAP — kebutuhan lahir di putaran 44) |
| 2 | Pengajuan koreksi berisi isi lengkap dan alasan terkendali, satu terbuka per hasil | `CAP-P43-01`, `02`, `03` |
| 3 | Persetujuan oleh pemegang kode rilis; rangkap PK/MB beralasan; PA dua orang; tolak beralasan; tarik oleh pengaju | `CAP-P43-03`, `04`, `05` |
| 4 | Versi hasil bernomor; versi lama tetap terbaca; fakta rilis pertama tidak berubah | `CAP-P43-06`, `07`, `08`, `09`, `25` |
| 5 | Penilaian ulang kritis saat persetujuan; kejadian baru atau penutupan *digantikan koreksi* | `CAP-P43-10`..`14` |
| 6 | Lonceng koreksi tidak kritis kepada dokter pemesan dan DPJP | `CAP-P43-15` |
| 7 | Penahanan dokumen seluruh order dan penahanan penyelesaian selama menunggu | `CAP-P43-16`, `17` |
| 8 | Dokumen pasien versi berikutnya dengan *Hasil revisi* | `CAP-P43-18`..`21` |
| 9 | Rekam medis: isi versi berlaku + `IsCorrected` | `CAP-P43-22`, `23` |
| 10 | Daftar *Koreksi Menunggu* dan kartu Beranda tersaring kode rilis | `CAP-P43-24`, `26` |
| 11 | Izin baru dan seeder; layar `F24-*`; data koreksi dapat dikueri | `CAP-P43-27`, `28`; izin tanpa baris CAP |

**Ditunda:** laporan jumlah koreksi — pengganti selama MVP: data lengkap tersimpan dan dapat dikueri (`AC-424`). Riwayat
versi di layar Rekam Medis — pengganti: panel *Riwayat Versi* di halaman hasil Lab. Lonceng terbaca dokter — pengganti:
telepon oleh petugas Lab (tidak wajib dicatat, `LAB-DEC-343`).

### 38.3 Functional requirement

| ID | Requirement | Bukti uji | Disposisi |
|---|---|---|---|
| `FR-26.1` | Tabel aktivasi per disiplin; layar setelan; `VAL-219`; disiplin nonaktif menolak pengajuan (`VAL-205`) | `AC-427` | `MISSING / NEW` (pola `EXISTING / REUSE`) |
| `FR-26.2` | Ajukan: sasaran, isi lengkap per disiplin, alasan, kode `LAB-VAL-*`, token; `VAL-206`..`VAL-211`, `VAL-217` | `AC-425` | `MISSING / NEW` |
| `FR-26.3` | Setujui/tolak/tarik dengan kode `LAB-REL-*`, rangkap PK/MB beralasan, PA dua orang; `VAL-212`..`VAL-216` | `AC-421`, `AC-422` | `MISSING / NEW` |
| `FR-26.4` | Versi hasil: versi 1 disalin saat koreksi pertama, versi baru `Current`, kolom hasil diganti tanpa menyentuh fakta isi/validasi/rilis | `AC-425` | `MISSING / NEW` |
| `FR-26.5` | Penilaian kritis versi koreksi pada saat persetujuan; kejadian per (sumber, versi); penutupan *digantikan koreksi*; satu pengertian *aktif* di seluruh pembaca; `VAL-218` | `AC-418` | `EXTEND` |
| `FR-26.6` | Lonceng koreksi tidak kritis lewat pekerja `S5` langkah ke-4 | `AC-419` | `EXTEND` (pola `S5`) |
| `FR-26.7` | Penjaga penyelesaian `CorrectionPending` (`VAL-220`) | `AC-420` | `EXTEND` |
| `FR-26.8` | Gerbang penyerahan `CorrectionPending`; `DocumentNotReady` sampai versi baru terbit (`VAL-221`) | `AC-417`, `AC-430` | `EXTEND` |
| `FR-26.9` | Dokumen pasien versi n+1; isi PDF *Hasil revisi* + nomor yang digantikan | `AC-423`, `AC-428` | `EXTEND` |
| `FR-26.10` | Pembaca rekam medis `IsCorrected` | `AC-426` (bagian Lab) | `EXTEND` — **go-live** menunggu `RM-DEC` |
| `FR-26.11` | Daftar *Koreksi Menunggu*, rincian, riwayat per order; kartu Beranda `awaitingCorrection` | `AC-421`, `AC-429` | `MISSING / NEW` |
| `FR-26.12` | Izin `LabResultCorrection`, `LabResultCorrectionSetting` + seeder; `LabFourEyesExceptionPolicy` diangkat tanpa perubahan perilaku | — | `MISSING / NEW` |
| `FR-26.13` | Data koreksi lengkap dapat dikueri per rentang tanggal dan disiplin (`CAP-P43-28`) | `AC-424` | `MISSING / NEW` |
| `FR-26.14` | Layar `F24-1`..`F24-10` | `AC-417`..`AC-430` | `MISSING / NEW` |
| `FR-26.15` | Riwayat versi di layar Rekam Medis dan penolakan addendum koreksi | `AC-426` (bagian `BC-MRC`) | `OPEN DECISION` — `RM-DEC` (`LAB-COORD-027`); **tidak** masuk gelombang mana pun |

### 38.4 Skenario UAT

Rincian langkah dan hasil yang diharapkan: `testing/acceptance-test-matrix.md` amandemen 2026-12-16 (`T-S6-01`..`T-S6-23`; tabel di bawah meringkas dua puluh yang pertama).

| ID | Skenario | Jalur | Hasil yang diharapkan |
|---|---|---|---|
| `T-S6-01` | Ajukan koreksi PK saat PK belum aktif | Gagal | `409` `VAL-205` arahan prosedur manual; nol baris |
| `T-S6-02` | Aktifkan PK tanpa centang teken | Gagal | `422` `VAL-219` |
| `T-S6-03` | Sp.PK pemegang `LAB-VAL-PK` mengajukan Kalium 7,2 → 4,2 | Berhasil | `201`; tanda *Sedang diajukan koreksi* |
| `T-S6-04` | Ajukan atas hasil belum dirilis / pengajuan kedua / tanpa alasan / isi sama | Gagal | `409` `VAL-206` / `409` `VAL-207` / `422` `VAL-208` / `422` `VAL-210` |
| `T-S6-05` | Cetak dokumen order yang sedang dikoreksi (pemeriksaan lain di order sama) | Gagal | `409` `CorrectionPending` menyebut Kalium |
| `T-S6-06` | Selesaikan order yang punya pengajuan terbuka | Gagal | `409` butir `CorrectionPending` |
| `T-S6-07` | Sp.PK kedua menyetujui | Berhasil | Versi 2 berlaku; versi 1 *Digantikan*; `ReleasedAt` tetap |
| `T-S6-08` | Koreksi kritis → normal, kejadian lama belum dilaporkan | Berhasil | Kejadian *Digantikan koreksi*; order tidak lagi tertahan; lonceng koreksi *Sent* |
| `T-S6-09` | Koreksi normal → kritis | Berhasil | Kejadian baru versi 2, jam mulai saat persetujuan |
| `T-S6-10` | Laporan baca ulang atas kejadian yang digantikan | Gagal | `409` `VAL-218` |
| `T-S6-11` | Pengaju PK menyetujui sendiri tanpa / dengan alasan pengecualian | Gagal / Berhasil | `422` `VAL-213` / `200` `isSelfApproval` |
| `T-S6-12` | Pengaju PA menyetujui sendiri | Gagal | `409` `VAL-213` |
| `T-S6-13` | Penyetuju tanpa `LAB-REL-*` | Gagal | `403` `VAL-212` |
| `T-S6-14` | Tolak tanpa alasan / beralasan; tarik oleh bukan pengaju / oleh pengaju | Gagal / Berhasil | `422` / `200`; `403` / `200`; penahanan lepas tanpa versi baru |
| `T-S6-15` | Koreksi atas order *Selesai* yang dokumennya sudah dikirim | Berhasil | Versi dokumen 2, token versi 1 dicabut, *Perlu kirim ulang*, PDF *Hasil revisi* + *Menggantikan* |
| `T-S6-16` | Order belum Selesai dikoreksi lalu diselesaikan | Berhasil | Dokumen versi 1 bertanda *Hasil revisi* tanpa *Menggantikan* |
| `T-S6-17` | Koreksi MB (isolat diganti) dan PA (isian + tingkat temuan) | Berhasil | Versi baru berisi himpunan isolat/isian baru; versi lama utuh di riwayat |
| `T-S6-18` | Kartu Beranda: pemegang `LAB-REL-PK`, tanpa kode rilis, data kewenangan gagal | — | Angka PK saja / tidak tampil / *tidak dapat dimuat* |
| `T-S6-19` | Berkas rekam medis sesudah koreksi | Berhasil | Nilai versi berlaku, `IsCorrected = true` (bagian Lab) |
| `T-S6-20` | Log audit dan lonceng diperiksa | — | Tanpa nilai, nama pasien, nama pemeriksaan |

### 38.5 Definition of Done

| Butir | Bukti |
|---|---|
| Harness `AC-417`..`AC-430` lulus per disiplin beserta empat kontrol negatif (38.12) | Keluaran uji |
| Uji `S4`/`S4d-1`/`S4e`/`S5` yang ada tetap lulus sesudah `LabFourEyesExceptionPolicy` diangkat dan index kejadian diganti | Keluaran uji |
| Build backend dan frontend bersih | Log build |
| Uji unit dan E2E API tiruan `r55` | Keluaran uji |
| Migration `AddLabResultCorrection` diterapkan ke devYoga **atas izin tersendiri** | `migrations list` |
| `T-S6-*` dengan akun asli, dua pemegang kode rilis, pekerja hidup | Catatan UAT; yang tak dapat dijalankan dicatat sebagai batas verifikasi |
| Log audit tanpa nilai/nama pasien | Pemeriksaan log |
| Go-live per disiplin: `RM-DEC` berlaku; PK/MB `LAB-SIGN-002` diteken; `LAB-OPEN-061` diisi; aktivasi tercatat | Dokumen keputusan + baris aktivasi |

### 38.6 Urutan pengiriman

| Gelombang | Isi | Prasyarat |
|---|---|---|
| `MVP-21a` | Migration + model + enum + izin/seeder (`FR-26.12`); `LabFourEyesExceptionPolicy` diangkat | Kontrak `r55` `approved`; izin membuat migration |
| `MVP-21b` | Aktivasi per disiplin (`FR-26.1`) | `MVP-21a` |
| `MVP-21c` | Ajukan, tarik, daftar, rincian, riwayat per order (`FR-26.2`, `26.11` bagian backend, `26.13`) | `MVP-21b` |
| `MVP-21d` | Setujui/tolak: versi, penanda, kejadian, pengertian *aktif* di seluruh pembaca (`FR-26.3`..`26.5`) | `MVP-21c` |
| `MVP-21e` | Lonceng, penjaga order, gerbang, dokumen n+1, isi PDF, `IsCorrected`, kartu Beranda (`FR-26.6`..`26.10`, `26.11`) | `MVP-21d` |
| `MVP-21f` | Frontend `F24-*` (`FR-26.14`) | `MVP-21a`..`21e` |
| `MVP-21g` | Rilis per disiplin: PA lebih dulu (`LAB-DEC-350`), lalu PK/MB | `RM-DEC` (`LAB-COORD-027`); `LAB-OPEN-061`; `LAB-SIGN-002` bagi PK/MB |
| `POST-MVP` | Riwayat versi di layar Rekam Medis (`FR-26.15`); laporan jumlah koreksi; lonceng terbaca | `RM-DEC`; keputusan baru; `LAB-COORD-026` |

### 38.7 Pertanyaan terbuka sebelum development lock

| Pertanyaan | Pemilik | Memblokir |
|---|---|---|
| ~~Kontrak `r55`/`r26`/`r16`/rev 23/`r10` + enam belas butir 38.10 (termasuk usulan `ARCH-GAP-LAB-37`/`38`/`39`/`42`/`43`) + `F24-*`~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-16** |
| ~~`F24-2` dialog atau halaman; `F24-4` letak menu~~ | Yoga Aji Pratama | ✅ **Disetujui 2026-12-16** — dialog; menu sesudah *Daftar Pantau Kritis* |
| `RM-DEC` koreksi Lab sebagai versi, `IsCorrected`, riwayat versi, penolakan addendum (`LAB-COORD-027`) | Pemilik modul Rekam Medis | Tidak bagi pembangunan `MVP-21a`..`f`; **ya** bagi go-live (`INV-114`) |
| `LAB-OPEN-061` isi daftar alasan koreksi (termasuk nasib `SAMPEL-TERTUKAR`) | Yoga Aji Pratama + dokter penanggung jawab | Tidak bagi pembangunan; **ya** bagi go-live |
| `LAB-SIGN-002` atas `LAB-DEC-346` | `DR-LAB-001` (PK), `DR-LAB-002` (MB) | Tidak bagi pembangunan; **ya** bagi aktivasi PK/MB |
| `LAB-COORD-026` lonceng terbaca | Human Resource | Tidak; go-live bagian lonceng |
| Penunjukan kedua `LAB-REL-PK`/`-MB` untuk UAT dua orang | Yoga Aji Pratama | Tidak; UAT `T-S6-07` |
