# `LAB-REQ-028` — Nota permohonan: pemegang validasi kedua, konfirmasi dua prosedur sementara, dan pernyataan go-live

| Field | Nilai |
| --- | --- |
| Request ID | `LAB-REQ-028` |
| Tanggal | 2026-12-08 |
| Diajukan oleh | Yoga Aji Pratama, pemilik modul Laboratorium |
| Ditujukan kepada | **dr. Bima Prasetya, Sp.PK**, Kepala Instalasi Laboratorium (`DR-LAB-001`) |
| Tembusan | **dr. Nabila Rahmawati, Sp.MK** (`DR-LAB-002`), untuk butir yang menyangkut Mikrobiologi |
| Sifat | Permohonan penetapan dan konfirmasi klinis. **Bukan** artefak desain; tidak masuk daftar hash manifest |
| Status | `disusun, belum dikirim` |
| Yang diminta | Lima butir, masing-masing boleh dijawab terpisah (bagian 7) |
| Rujukan | `LAB-DEC-152`, `LAB-DEC-153`, `LAB-DEC-004`, `LAB-DEC-155`; `LAB-DEC-313`..`LAB-DEC-317` dan `BR-159` (decision log revision 152, closure pass putaran 39) |

Nota ini dapat diteruskan apa adanya. Ia ditulis agar dapat dibaca tanpa membuka dokumen desain lain.

---

## 1. Latar belakang

Validasi dan rilis hasil di sistem sudah dibangun dan **sudah diuji dengan akun dokter sungguhan** di lingkungan uji pada
2026-10-06:

- Patologi Klinik: Hemoglobin pesanan `LAB-RSMMC-000001` divalidasi, dikembalikan, lalu dirilis oleh dr. Bima. Karena
  belum ada dokter kedua, rilis itu memakai **alasan pengecualian empat mata** (lihat butir 1).
- Mikrobiologi: BTA pesanan `LAB-RSMMC-000014` divalidasi dan dirilis oleh dr. Nabila.

Fitur ini **belum dipakai untuk pasien sungguhan**. Masih ada syarat yang jawabannya ada pada dokter, bukan pada sistem.
Nota ini memohon jawaban itu.

Kode kewenangan di Human Resource dimohonkan terpisah kepada pemilik Human Resource (`LAB-REQ-027`).

---

## 2. Butir 1 — Nama pemegang validasi kedua per disiplin

**Aturan yang sudah dr. Bima setujui (`LAB-DEC-152`):** setiap disiplin harus punya **sekurang-kurangnya dua dokter**
pemegang kewenangan validasi sebelum dipakai sungguhan. Kewenangan tidak melintasi disiplin.

**Keadaan sekarang:**

| Disiplin | Pemegang yang sudah disebut | Yang masih dibutuhkan |
| --- | --- | --- |
| Patologi Klinik | dr. Bima Prasetya, Sp.PK | **Satu dokter Sp.PK lain** |
| Mikrobiologi | dr. Nabila Rahmawati, Sp.MK | **Satu dokter lain** pemegang kewenangan Mikrobiologi |
| Patologi Anatomi | dr. Citra Maharani, Sp.PA | **Satu Sp.PA lain**. Validasi PA belum dibangun, jadi nama ini untuk persiapan saja. Rilis PA kelak wajib oleh Sp.PA yang **bukan** penulis laporan |

**Kenapa dua.** Dokter yang memvalidasi suatu hasil hanya boleh merilis hasil yang sama bila ia memilih **alasan
pengecualian empat mata**. Alasan itu tersimpan permanen dan ikut tercetak pada hasil, sehingga terbaca dokter pemesan.
Dengan satu dokter saja, **setiap** hasil akan dirilis lewat pengecualian. Pengecualian semestinya untuk keadaan
terpaksa, bukan kebiasaan.

**Setiap disiplin berjalan sendiri.** Bila nama pemegang kedua Patologi Klinik sudah ada sementara Mikrobiologi belum,
Patologi Klinik boleh lebih dulu dipakai sungguhan (`LAB-DEC-313`).

---

## 3. Butir 2 — Siapa yang merilis sementara daftar jabatan perilis belum ada

dr. Bima sudah menyatakan perilis **tidak wajib dokter**, dan jabatan calon perilis mengikuti *aturan laboratorium*
(`LAB-DEC-153`). Daftar jabatan itu belum kami terima (`LAB-OPEN-044`).

**Supaya pemakaian sungguhan tidak menunggu daftar itu, pemilik modul menetapkan aturan sementara yang lebih ketat
(`LAB-DEC-314`):** selama daftar belum ada, kewenangan rilis suatu disiplin **hanya** diberikan kepada dokter yang juga
memegang kewenangan validasi disiplin yang sama. Kedua dokter pada butir 1 saling merilis hasil yang divalidasi rekannya.

Aturan ini tidak memberi kewenangan baru kepada siapa pun. Begitu daftar jabatan diterima, aturan sementara gugur dan
pejabat non-dokter dalam daftar boleh diberi kewenangan rilis.

**Yang dimohon:** daftar jabatan calon perilis per disiplin menurut *aturan laboratorium*, dan siapa yang menetapkan
perilisnya. Butir ini **tidak menahan** pemakaian sungguhan.

---

## 4. Butir 3 — Prosedur bila hasil yang sudah dirilis ternyata keliru

Hasil yang sudah dirilis adalah hasil resmi pasien (`LAB-DEC-155`) dan masuk rekam medis. Fitur koreksi hasil di sistem
**belum dibangun**, jadi hasil yang sudah dirilis tidak dapat diubah maupun ditarik dari sistem.

**Prosedur sementara yang diusulkan pemilik modul (`LAB-DEC-315`)** — berlaku sampai fitur koreksi ada:

| Urutan | Langkah | Pelaku |
| ---: | --- | --- |
| 1 | Menyatakan hasil keliru | Dokter pemegang kewenangan validasi disiplin itu |
| 2 | Segera memberi tahu dokter pemesan atau DPJP lewat telepon | Dokter yang menyatakan keliru |
| 3 | Mencatat di **buku kejadian Laboratorium**: waktu, No. RM pasien, nomor pesanan, pemeriksaan, nilai yang keliru, alasannya, siapa memberi tahu siapa dan pukul berapa | Dokter yang menyatakan keliru |
| 4 | Melaporkan sebagai insiden keselamatan pasien menurut prosedur rumah sakit | Dokter yang menyatakan keliru, atau Kepala Instalasi |
| 5 | Memeriksa ulang lewat **pesanan baru**. Hasil lama tetap tercatat di sistem sampai fitur koreksi ada | Dokter pemesan dan Laboratorium |

**Contoh.** Kalium 6,4 dirilis pukul 10.00. Pukul 11.00 ketahuan tabungnya milik pasien lain. Dokter pemegang kewenangan
validasi PK menyatakan hasil itu keliru, menelepon DPJP, menulis kejadian di buku kejadian, dan melapor insiden.
Pemeriksaan diulang dengan pesanan baru.

**Karena menyangkut keselamatan pasien, prosedur ini baru berlaku setelah dikonfirmasi tertulis:** oleh dr. Bima untuk
Patologi Klinik, dan oleh dr. Nabila untuk Mikrobiologi.

---

## 5. Butir 4 — Pelaporan nilai kritis sebelum fitur pelaporannya dibangun

Aturan yang sudah diteken pihak klinis (`LAB-DEC-004`): nilai kritis tetap dirilis, dan pelaporannya wajib tercatat
**pelapor, penerima, waktu, sarana, dan bukti baca ulang**. Harus ada pula daftar pantau nilai kritis yang belum
dilaporkan. Formulir dan daftar pantau itu **belum dibangun** di sistem.

**Usulan pemilik modul (`LAB-DEC-316`):** validasi dan rilis boleh dipakai sungguhan sebelum fitur itu ada, dengan
**buku pelaporan nilai kritis manual**:

| Kolom buku | Contoh isi |
| --- | --- |
| Tanggal dan pukul lapor | 2026-12-15 09.22 |
| Pasien (No. RM) dan nomor pesanan | `00123456`, `LAB-RSMMC-000123` |
| Pemeriksaan dan nilai | Kalium 6,4 mmol/L |
| Pelapor | Nama petugas Laboratorium |
| Penerima | Nama perawat ruangan atau DPJP |
| Sarana | Telepon |
| Baca ulang | "Dibaca ulang: kalium enam koma empat" |

Buku itu sekaligus menjadi **daftar pantau**: baris yang kolom penerimanya masih kosong berarti nilai kritis itu **belum
dilaporkan**. Batas nilai kritis memakai batas yang berlaku di Laboratorium saat ini. Daftar nilai kritis resmi tetap
diajukan terpisah.

**Prosedur ini juga baru berlaku setelah dikonfirmasi tertulis:** oleh dr. Bima untuk Patologi Klinik, dan oleh dr. Nabila
untuk Mikrobiologi.

---

## 6. Butir 5 — Pernyataan go-live per disiplin

Pemilik modul menetapkan (`LAB-DEC-317`) bahwa satu disiplin **dinyatakan siap dipakai sungguhan oleh dr. Bima selaku
Kepala Instalasi**, bagi Mikrobiologi dengan masukan dr. Nabila. Pernyataan itu diberikan setelah pemilik modul
memeriksa daftar berikut dan menyerahkan buktinya:

| # | Syarat | Bukti yang diserahkan |
| ---: | --- | --- |
| a | Kode kewenangan disiplin itu terpasang di katalog Human Resource | Jawaban `LAB-REQ-027`, daftar kode di katalog |
| b | Dua dokter pemegang kewenangan validasi tercatat | Daftar kredensial Human Resource |
| c | Kewenangan rilis hanya pada dokter pemegang kewenangan validasi disiplin yang sama (selama butir 2 belum dijawab) | Daftar kredensial Human Resource |
| d | Prosedur butir 3 dan 4 dikonfirmasi tertulis | Jawaban nota ini |
| e | Izin layar validasi, rilis, dan pengembalian hanya diberikan kepada jabatan dokter di syarat b; tidak satu pun analis | Daftar Role Access |
| f | Satu hasil pasien pertama divalidasi, dirilis, dan tercatat di rekam medis dengan benar | Nomor pesanan, waktu validasi dan rilis, baris rekam medis |

**Yang dimohon:** kesediaan dr. Bima memegang peran ini.

---

## 7. Cara menanggapi

| Butir | Pilihan |
| --- | --- |
| 1 — Nama pemegang validasi kedua | Tuliskan nama dan gelar per disiplin (PK, Mikrobiologi, PA). Boleh dijawab sebagian; disiplin yang sudah lengkap dapat berjalan lebih dulu |
| 2 — Daftar jabatan calon perilis | Tuliskan jabatan per disiplin dan siapa yang menetapkan perilis, atau **belum dapat dijawab** (aturan sementara tetap berlaku) |
| 3 — Prosedur hasil keliru | **Setuju** / **Setuju dengan perubahan** (tuliskan) / **Tolak** (tuliskan alasannya). Dijawab dr. Bima untuk PK dan dr. Nabila untuk Mikrobiologi |
| 4 — Buku pelaporan nilai kritis | **Setuju** / **Setuju dengan perubahan** (tuliskan) / **Tolak**. Dijawab dr. Bima untuk PK dan dr. Nabila untuk Mikrobiologi |
| 5 — Pernyataan go-live oleh Kepala Instalasi | **Bersedia** / **Diserahkan kepada** (tuliskan nama dan jabatan) |

**Bila butir 3 atau 4 ditolak** untuk suatu disiplin, disiplin itu belum dipakai sungguhan sampai fitur koreksi atau
fitur pelaporan nilai kritis dibangun. Disiplin lain tidak terpengaruh.

---

## 8. Riwayat

| Tanggal | Peristiwa |
| --- | --- |
| 2026-12-08 | Disusun Laboratorium atas `LAB-DEC-313`..`LAB-DEC-317` (closure pass putaran 39). Status `disusun, belum dikirim` |
