# Laboratorium — Arsitektur Frontend

| Field | Value |
|---|---|
| Blueprint ID | `LAB-BP-001` |
| Revision | `24` — amandemen 2026-12-16: koreksi ganti nilai sesudah rilis (`S6-1`), bagian terakhir dokumen (butir `F24-1`..`F24-11` **disetujui 2026-12-16**). `23` — amandemen 2026-12-10 (kedua): nilai kritis dan pelaporannya (`S5`), bagian terakhir dokumen (butir `F23-1`..`F23-10` **disetujui 2026-12-10**). `22` — amandemen 2026-12-10: validasi dan rilis Patologi Anatomi (`S4e`), bagian terakhir dokumen (butir `F22-1`..`F22-6` **disetujui 2026-12-10**). `21` — amandemen 2026-12-08: jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`), bagian terakhir dokumen (`draft`; butir `F21-1`..`F21-7` **disetujui 2026-12-08**). Sebelumnya `20` — amandemen 2026-11-27: penyerahan hasil kepada pasien (`S17-1`), bagian terakhir dokumen (`draft`); F-1 (a)/F-2 (a) disetujui 2026-11-27. Sebelumnya `19` — amandemen 2026-11-25: penjadwalan ulang pemeriksaan (`S20-1`), bagian terakhir dokumen (`draft`). Sebelumnya `18` — amandemen 2026-10-20: Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`), bagian terakhir dokumen. Sebelumnya `17` — pencatatan susulan 2026-10-14: kolom tabel dan halaman hasil mengikuti v1 (`r47`, `r48`; `LAB-REQ-024`, `LAB-REQ-025`), bagian terakhir dokumen. Sebelumnya `16` — amandemen 2026-10-08: Beranda Lab mengikuti susunan v1 (BR-140), kontrak usulan `LAB-REQ-021`. Sebelumnya `15` — amandemen 2026-10-07 (kedua): pemilih dokter pemeriksa memakai daftar Lab (BR-139). Sebelumnya `14` — amandemen 2026-10-07: urutan Konfirmasi v1 (BR-138) dan pencatatan susulan putaran 22 (menu, aksi baris). Sebelumnya `13` — amandemen 2026-09-25 (keempat), laporan operasional `S16a`. Sebelumnya `12` — amandemen 2026-09-25 (ketiga), label keadaan hasil (`LAB-DEC-156`). Sebelumnya `11` — amandemen 2026-09-25 (kedua), validasi dan rilis Mikrobiologi (`S4d-1`). Sebelumnya `10` — amandemen 2026-09-25, validasi dan rilis Patologi Klinik (`S4`). Sebelumnya `9` — amandemen 2026-09-24, halaman Hasil Patologi Klinik per order |
| Status | `draft` |
| Scope | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S14`, `S15`. **Revision 4 menambah menu Penerimaan Sampling/Specimen** (bagian 10). **Revision 5 menyerap `LAB-DEC-048`**: butir menu Pesanan Laboratorium dicabut, Monitoring dinamai ulang menjadi Pemeriksaan, dan disiplin diturunkan dari pemeriksaan yang dipilih |
| Frontend SHA | Revision 1-3: `688daff90`. **Revision 4: `9cd4cd03f`** — fakta `F5` dicabut capability map revision 3 |
| Wewenang UI | `LAB-DEC-010` |

> **Keadaan awal.** Frontend Laboratorium **tidak ada sama sekali** pada `688daff90`. Tidak ada
> route, tidak ada layar, tidak ada API service. Bukti: `01-existing-capability-map.md#CAP-21`.
> Seluruh isi dokumen ini adalah pembangunan dari nol.
>
> **Batas dokumen ini.** Yang ditetapkan adalah **kontrak fungsional** — layar apa yang
> dibutuhkan, siapa boleh melakukan apa, data dan status apa yang dikonsumsi, dan mana yang
> menjadi keleluasaan developer. Tata letak, warna, dan pilihan komponen **tidak** ditetapkan
> di sini.

---

## 1. Urutan Wewenang

```text
keamanan / privasi / invariant
  → arahan produk/UI yang disetujui
    → konvensi project
      → DEV_DISCRETION
```

| Tingkat | Keadaan pada modul ini |
|---|---|
| Keamanan, privasi, invariant | **Ada dan mengikat.** Lihat bagian 5 |
| Arahan produk/UI yang disetujui | **Tidak ada.** Belum pernah diterbitkan untuk Laboratorium |
| Konvensi project | **Ada dan mengikat** untuk letak menu dan penamaan route (`LAB-DEC-010`) |
| `DEV_DISCRETION` | Berlaku untuk sisanya |

---

## 2. Pola Berlapis yang Wajib Diikuti

`LAB-DEC-010` memerintahkan mengikuti pola modul Health Services yang sudah ada. Modul
`pharmacy-management@688daff90` dipakai sebagai acuan karena polanya paling lengkap.

| Lapis | Lokasi |
|---|---|
| Route halaman | `src/app/health-services/laboratory-management/<menu>/page.jsx` |
| Komponen fitur | `src/components/features/health-services/laboratory-management/<fitur>/` |
| Komponen tampilan | `src/components/view/health-services/laboratory-management/<menu>/` |
| Konstanta dan konfigurasi | `src/lib/constants/health-services/laboratory-management/` |
| Hook | `src/lib/hooks/health-services/laboratory-management/` |
| API service | `src/lib/services/health-services/laboratory-management/` |
| Style | `src/style/health-services/laboratory-management/<menu>/` |

Pemanggilan API memakai `src/lib/axiosInstance@688daff90`. Pengelolaan state memakai potongan
Redux mengikuti pola `src/lib/state/slice/@688daff90`.

**Yang tidak boleh.** Membuat pola penamaan route baru, atau menaruh berkas di luar tujuh lapis
di atas.

### 2.1 Penempatan menu data induk — mengikuti konvensi frontend yang sudah ada

> **Catatan penting.** `LAB-DEC-034` tentang penempatan data induk menurut cakupan pemakaian
> berlaku **hanya untuk backend**. Frontend **tidak mengikutinya**. Menu data induk di frontend
> tetap memakai konvensi yang sudah berjalan.

**Konvensi frontend yang berlaku pada `688daff90`.** Seluruh menu data induk Health Services
berada di satu tempat, tanpa memandang modul mana yang memilikinya:

| Lapis | Lokasi |
|---|---|
| Route halaman | `src/app/health-services/master-data/<menu>/` |
| Komponen tampilan | `src/components/view/health-services/master-data/<menu>/` |
| Konstanta dan konfigurasi | `src/lib/constants/health-services/master-data/` |

**Bukti bahwa ini memang konvensinya.** Folder `master-data` pusat berisi 28 menu, dan di
antaranya terdapat data induk yang sebenarnya milik modul tertentu:

| Menu | Sebenarnya milik | Tetap berada di `master-data` pusat |
|---|---|:---:|
| `drug`, `drug-category`, `drug-unit-conversions`, `drug-stock-policy`, `drug-storage-locations`, `drug-supplier` | Farmasi | Ya |
| `medical-record-access-purposes` | Rekam Medis | Ya |
| `insurance-tariffs`, `insurance-coverage-rules` | Insurance | Ya |
| `diagnosis-*`, `doctor-*`, `measurement*`, `procedure`, `room`, `bed` | Berbagai modul | Ya |

**Penerapan pada modul ini:**

| Menu data induk | Letak berkas frontend |
|---|---|
| Batas nilai pemeriksaan | `…/health-services/master-data/lab-value-bounds/` |
| Pilihan hasil terbatas | Menyatu dengan layar batas nilai di atas |
| Alasan penolakan sampel | `…/health-services/master-data/lab-rejection-reasons/` |
| Jenis pemeriksaan | `…/health-services/master-data/procedure/` — **sudah ada, dipakai ulang** |
| Tarif dan cakupan penjamin | `…/health-services/master-data/insurance-tariffs/` — **sudah ada, dipakai ulang** |

**Yang tetap berada di folder `laboratory-management`.** Hanya layar **operasional** —
pesanan, wadah dan pemeriksaan, daftar kerja, monitoring per disiplin. Layar data induk tidak.

**Dua pengecualian yang ada di kode dan sengaja tidak ditiru.** Terdapat
`src/components/view/health-services/billing-management/master-data/` dan
`src/components/view/health-services/patient-management/master-data/`. Keduanya menyimpang dari
pola dominan. Modul Laboratorium **mengikuti pola dominan**, bukan kedua pengecualian itu.

**Yang tidak boleh diduplikasi.** Pada `688daff90` sudah terdapat
`src/lib/constants/health-services/master-data/procedure-constants.jsx`,
`insurance-tariff-constants.jsx`, dan `tariff-category-constants.jsx`. Modul Laboratorium
**memakai ulang** ketiganya, tidak membuat salinan.

---

## 3. Kebutuhan Layar

### 3.1 Pesanan Laboratorium

| Aspek | Isi |
|---|---|
| Slice | `S1a` |
| Kegunaan | Dokter membuat pesanan, melihat pesanannya, dan menandai cito |
| Data yang dikonsumsi | Daftar dan detail pesanan, daftar jenis pemeriksaan berpenanda laboratorium |
| Status yang ditampilkan | `Requested`, `Accepted`, `InProcess`, `Completed`, `OnHold`, `Cancelled`, dan penanda kesegeraan |
| Endpoint | Grup Lab Order dan Lab Examination |

| Peran | Boleh melakukan |
|---|---|
| Dokter pemesan | Membuat pesanan, menambah pemeriksaan, menandai cito, membatalkan |
| Petugas laboratorium | Melihat saja |

### 3.2 Wadah dan Pemeriksaan

| Aspek | Isi |
|---|---|
| Slice | `S2` |
| Kegunaan | Petugas merencanakan wadah, mencatat pengambilan dan penerimaan, menyatakan layak atau menolak, meminta ambil ulang |
| Data yang dikonsumsi | Daftar wadah beserta pemeriksaan yang ditopangnya, daftar alasan penolakan aktif |
| Status yang ditampilkan | Seluruh status wadah dan status pemeriksaan |
| Endpoint | Grup Lab Specimen dan Lab Examination |

| Peran | Boleh melakukan |
|---|---|
| Perawat atau flebotomis | Mencatat pengambilan |
| Petugas penerimaan | Mencatat penerimaan |
| Petugas berwenang menetapkan kelayakan | Menyatakan layak, menolak, meminta ambil ulang |
| Dokter pemesan | Melihat saja |

**Yang wajib ditampilkan tanpa kecuali:** satu wadah beserta **seluruh** pemeriksaan yang
ditopangnya, dalam satu tampilan. Petugas harus melihat bahwa menolak wadah berarti
menggugurkan semua pemeriksaan itu, **sebelum** ia menekan tombol tolak.

### 3.3 Daftar Kerja

| Aspek | Isi |
|---|---|
| Slice | `S7` |
| Kegunaan | Petugas melihat antrean pekerjaan; kepala instalasi memantau keterlambatan cito |
| Data yang dikonsumsi | Daftar pekerjaan belum selesai, daftar pesanan cito yang lewat batas waktu |
| Status yang ditampilkan | Status wadah, penanda cito, sisa atau kelebihan waktu |
| Endpoint | Grup Lab Worklist |

### 3.4 Batas Nilai

| Aspek | Isi |
|---|---|
| Slice | `S3` |
| Kegunaan | Kepala instalasi mengelola satuan, batas normal, daftar pilihan, dan batas waktu cito. Mengajukan perubahan batas kritis |
| Data yang dikonsumsi | Daftar dan detail batas nilai, daftar pilihan, riwayat perubahan, daftar pengajuan |
| Endpoint | Grup Lab Value Bound dan Lab Critical Bound Approval |

| Peran | Boleh melakukan |
|---|---|
| Kepala instalasi laboratorium | Mengubah satuan, batas normal, pilihan, batas waktu cito. **Mengajukan** perubahan batas kritis |
| Pemegang kewenangan persetujuan batas kritis | Menyetujui atau menolak pengajuan |
| Petugas laboratorium | Melihat saja |

**Bentuk isian mengikuti bentuk hasil.** Bila pemeriksaan berbentuk angka, yang ditampilkan
adalah isian satuan dan empat batas. Bila berbentuk pilihan, yang ditampilkan adalah daftar
pilihan beserta penanda di luar rujukan dan penanda kritis. Keduanya **tidak** ditampilkan
bersamaan.

### 3.5 Alasan Penolakan Sampel

| Aspek | Isi |
|---|---|
| Slice | `S11` |
| Kegunaan | Kepala instalasi mengelola daftar alasan penolakan |
| Data yang dikonsumsi | Daftar alasan beserta penandanya |
| Endpoint | Grup Lab Rejection Reason |

| Peran | Boleh melakukan |
|---|---|
| Kepala instalasi laboratorium | Menambah, mengubah nama dan keterangan, mengatur urutan, mengaktifkan atau menonaktifkan |
| Administrator sistem | Menyetel penanda kesalahan internal dan penanda wajib catatan |

---

## 4. Kontrak Penanganan State

Berlaku untuk seluruh layar di atas.

| Keadaan | Yang harus terjadi |
|---|---|
| Sedang memuat | Penanda muat yang jelas. Tombol tindakan dinonaktifkan selama proses berjalan |
| Kosong | Keterangan yang menjelaskan **kenapa** kosong dan apa langkah berikutnya. Bukan sekadar "tidak ada data" |
| Gagal | Pesan dari server ditampilkan apa adanya, disertai tombol coba lagi |
| Data basi | Setelah setiap tindakan berhasil, daftar terkait dimuat ulang. Daftar kerja dimuat ulang saat layar kembali difokuskan |
| Kirim ganda | Tombol tindakan dikunci sejak ditekan sampai jawaban server datang. Ini mencegah dua permintaan menyatakan layak untuk wadah yang sama |
| Bentrok `409` | Pesan "data baru saja diubah petugas lain" disertai tombol muat ulang. **Tidak boleh** memaksa kirim ulang otomatis |
| Tanpa hak akses `403` | Tombol tindakan yang tidak boleh dipakai **disembunyikan atau dinonaktifkan**, bukan dibiarkan lalu gagal saat ditekan |

**Kenapa "kirim ganda" penting di sini.** Menyatakan wadah layak menerbitkan kelayakan tagih.
Walaupun sisi server sudah idempoten dan terbukti lewat pengujian, mengunci tombol mencegah
petugas ragu apakah tindakannya berhasil.

---

## 5. Matriks Kewenangan UI

| ID | Area | Tingkat wewenang | Ruang gerak |
|---|---|---|---|
| `LAB-FE-001` | Letak menu dan penamaan route | Konvensi project | **Wajib** mengikuti pola Health Services yang ada. Tidak boleh membuat pola baru |
| `LAB-FE-002` | Tata letak, tab/modal/drawer, warna, komponen | Developer | `DEV_DISCRETION`, selama memakai komponen dan gaya yang sudah dipakai modul lain |
| `LAB-FE-006` | Urutan daftar kerja: cito di atas biasa | **Invariant keselamatan** | **Wajib.** Urutannya tidak boleh diserahkan pada selera tampilan |
| `LAB-FE-008` | Penanda cito pada layar pesanan | Konvensi project | `DEV_DISCRETION`, asalkan hanya dokter pemesan yang dapat menandainya |
| `LAB-FE-009` | Menampilkan seluruh pemeriksaan yang ditopang satu wadah sebelum tombol tolak | **Invariant keselamatan** | **Wajib ada.** Bentuk visualnya bebas, keberadaannya tidak |
| `LAB-FE-010` | Peringatan bahwa menolak wadah menggugurkan seluruh pemeriksaannya | **Invariant keselamatan** | **Wajib muncul** sebelum penolakan dikonfirmasi |
| `LAB-FE-011` | Isian batas kritis ditampilkan sebagai **pengajuan**, bukan penyimpanan langsung | **Invariant keselamatan** | **Wajib.** Tidak boleh ada jalur simpan langsung untuk batas kritis |
| `LAB-FE-012` | Penanda terkunci pada kolom kesalahan internal dan kolom wajib catatan | **Invariant keselamatan** | **Wajib terlihat**, bukan sekadar gagal saat disimpan |
| `LAB-FE-013` | Bentuk isian batas nilai mengikuti bentuk hasil | Konvensi project | Wajib mengikuti; bentuk visualnya `DEV_DISCRETION` |
| `LAB-FE-014` | Penempatan menu data induk | Konvensi project — **diamandemen 2026-09-24** (decision log revisi 54) | Data induk yang **khusus Laboratorium** berada di `health-services/laboratory-management/master-data/` dan tampil sebagai sub-grup **Master Data** pada menu Laboratorium, mengikuti pola `billing-management/master-data/`. Data induk **global** yang juga dipakai Laboratorium — Prosedur, Tarif, Satuan Ukur — tetap di `health-services/master-data/`. *(Bunyi semula: seluruh menu data induk di `health-services/master-data/`, dan `LAB-DEC-034` tidak berlaku di frontend.)* |

### Yang **tidak** ditetapkan di sini dan sengaja dibiarkan terbuka

| Hal | Alasan |
|---|---|
| Nama menu yang dibaca pengguna | Belum ada arahan produk. Developer memakai penamaan yang konsisten dengan modul lain |
| Susunan kolom pada tabel | `DEV_DISCRETION` |
| Apakah memakai modal atau halaman terpisah | `DEV_DISCRETION` |
| Warna penanda cito dan penanda kritis | `DEV_DISCRETION`, asalkan dapat dibedakan pengguna dengan gangguan penglihatan warna |

---

## 6. Aksesibilitas dan Perilaku Responsif

| Aspek | Ketentuan |
|---|---|
| Pembedaan penanda | Penanda cito dan penanda kritis **tidak boleh** dibedakan hanya dengan warna. Wajib disertai teks atau ikon |
| Tabel lebar | Daftar kerja dan daftar batas nilai wajib dapat digulir mendatar di layar kecil, tanpa memaksa seluruh halaman ikut bergulir |
| Barcode | Ditampilkan sebagai teks yang dapat disalin, bukan hanya gambar |
| Bahasa | Seluruh label dan pesan dalam Bahasa Indonesia |

---

## 7. Privasi di Sisi Tampilan

| Data | Ketentuan |
|---|---|
| Catatan penolakan dan alasan ambil ulang | Bertanda sensitif pada kamus data. **Tidak** ditampilkan pada layar yang dapat dilihat petugas non-klinis, misalnya papan pemantauan umum |
| Barcode wadah | Tidak memuat identitas pasien. **Tidak boleh** ditambahi nama pasien pada label yang dicetak dari frontend |

---

## 8. Ketergantungan Pengujian

| Yang diuji | Bergantung pada |
|---|---|
| Layar pesanan dan cito | Grup endpoint Lab Order tersedia |
| Layar wadah dan pemeriksaan | Grup endpoint Lab Specimen dan Lab Examination tersedia |
| Layar daftar kerja | Grup endpoint Lab Worklist tersedia, dan data batas waktu cito sudah terisi |
| Layar batas nilai | Grup endpoint Lab Value Bound dan Lab Critical Bound Approval tersedia |
| Layar alasan penolakan | Grup endpoint Lab Rejection Reason tersedia |

Seluruh layar bergantung pada kewenangan yang sudah terdaftar. Karena pendaftarannya otomatis
lewat `AccessMenuSeeder`, layar hanya dapat diuji setelah backend dijalankan sekurang-kurangnya
satu kali dengan controller barunya.

---

## 9. Layar yang Sengaja Tidak Dibuat

| Layar | Alasan |
|---|---|
| ~~Pengisian dan validasi hasil~~ | **Diperbarui 2026-09-18.** `LAB-SIGN-001` ditutup `LAB-DEC-079`. **Pengisian** hasil Patologi Klinik sudah dibangun (`S4a`, `FE-LAB-23`); pengisian Mikrobiologi dan Patologi Anatomi dirancang pada **bagian 12**. **Validasi dan rilis tetap tidak dibuat** — `S4`, `S4d`, `S4e` tertahan `DEC-LAB-011` |
| Daftar pantau nilai kritis dan formulir pelaporan | Slice `S5` terblokir `LAB-P0-004`, `LAB-OPEN-014`, `DEC-LAB-012` |
| Layar koreksi hasil | Slice `S6` terblokir `DEC-LAB-014` |
| Kotak pemberitahuan dokter | Slice `S8` terblokir `LAB-COORD-001`, dan kepemilikannya ada di platform |
| Penyuntingan pesanan oleh dokter | Slice `S1b` terblokir `LAB-AMD-001` |

Kelimanya **tidak boleh** dibangun lebih dulu "sekalian", karena perilakunya belum diputuskan.

---

## 10. Amandemen 2026-09-14 — Menu Penerimaan Sampling/Specimen

Menurunkan `LAB-DEC-045` beserta `LAB-FE-009`, `LAB-FE-010`, dan `LAB-FE-011` dari decision log
revision 26.

> **Keadaan awal sudah berubah total.** Catatan pembuka dokumen ini menyatakan frontend
> Laboratorium tidak ada sama sekali pada `688daff90`. Pada `9cd4cd03f` keadaannya terbalik:
> **31 berkas, 3.751 baris**, dan seluruh layar `MVP-1` sudah berdiri. Capability map revision 3
> mencabut fakta `F5`.

### 10.1 Dua jalur masuk, bukan satu

| Jalur | Menu | Dipakai untuk | Titik kunci daftar pemeriksaan |
|---|---|---|---|
| Pesanan dokter | **Tanpa butir menu sendiri** sejak `LAB-DEC-048`. Layar `lab-orders` dicapai dari ketiga menu `Pemeriksaan` | Pasien poliklinik, rawat inap, dan IGD | Sampel pertama `Collected` |
| **Penerimaan langsung** | **`Penerimaan Sampling/Specimen`, baru** | Pasien rujukan luar dan datang langsung | **Penetapan kelayakan wadah** |

Layar lama **tidak dihapus dan tidak diubah perilakunya** (`AC-76`). Keduanya memakai data dan
aturan yang sama; yang berbeda urutan penyajian dan titik kuncinya (`LAB-DEC-039`).

> **Diamandemen `LAB-DEC-048` pada 2026-09-14.** Butir menu **Pesanan Laboratorium dicabut**,
> dan ketiga menu `Monitoring` dinamai ulang menjadi **`Pemeriksaan`** Patologi Klinik, Patologi
> Anatomi, dan Mikrobiologi. Jalan masuk ke layar `lab-orders` berpindah: pembuatan pesanan dari
> pendaftaran pasien laboratorium, dan detail pesanan dari baris pada ketiga layar `Pemeriksaan`
> (`LAB-FE-012`).
>
> Disiplin pesanan juga berhenti ditanyakan kepada petugas — ia diturunkan dari pemeriksaan yang
> dipilih (`LAB-FE-013`). Sebelumnya disiplin boleh dikosongkan, dan pesanan berdisiplin kosong
> **tidak pernah muncul** di menu disiplin mana pun.

### 10.2 Peta butir menu

| Butir menu | Tingkat | Induk | Route | Layar | Hak akses penjaga |
|---|:---:|---|---|---|---|
| ~~Pesanan Laboratorium~~ | — | — | `.../lab-orders` | **Butir menunya dicabut** `LAB-DEC-048`; layarnya tetap ada dan dicapai dari menu `Pemeriksaan` | `LabOrder : Read` |
| Pemeriksaan Patologi Klinik | 2 | Laboratory Management | `.../lab-monitoring/clinical-pathology` | Daftar pemeriksaan per disiplin | `LabMonitoring : Read` |
| Pemeriksaan Patologi Anatomi | 2 | Laboratory Management | `.../lab-monitoring/anatomic-pathology` | Daftar pemeriksaan per disiplin | `LabMonitoring : Read` |
| Pemeriksaan Mikrobiologi | 2 | Laboratory Management | `.../lab-monitoring/microbiology` | Daftar pemeriksaan per disiplin | `LabMonitoring : Read` |
| Penerimaan Sampling/Specimen | 2 | Laboratory Management | `health-services/laboratory-management/specimen-receptions` | Daftar penerimaan | `LabSpecimen : Read` |
| — (layar anak) | — | Penerimaan Sampling/Specimen | `.../specimen-receptions/create` | Formulir penerimaan | `LabSpecimen : Plan` |
| — (layar anak) | — | Penerimaan Sampling/Specimen | `.../specimen-receptions/[slug]` | Detail penerimaan | `LabSpecimen : Read` |
| Jenis Specimen | 2 | Health Services / Master Data | `health-services/master-data/lab-specimen-types` | Pengelolaan jenis specimen | `LabSpecimenType : Read` |
| — (layar anak) | — | Jenis Specimen | `.../lab-specimen-types/other-usage` | Daftar pantau pemakaian `Lainnya` | `LabSpecimenType : Read` |

**Kenapa Jenis Specimen berada di `master-data/`, bukan di folder Laboratorium.** `AC-49`
membedakan kedua sisi dengan sengaja: di **backend** data induk khusus Laboratorium tinggal di
folder Laboratorium, sedangkan di **frontend** seluruh menu data induk tetap di
`health-services/master-data/` mengikuti konvensi yang sudah ada (`LAB-DEC-034` butir frontend,
dipersempit revision 17). Jadi `LabSpecimenType.cs` ada di folder Laboratorium, tetapi menunya
ada bersama data induk lain.

**Nama route `specimen-receptions` bersifat usulan.** Penamaan akhir mengikuti `LAB-FE-001` —
pola modul Health Services yang sudah ada. Yang **tidak** boleh berubah adalah jumlah menunya:
dua jalur masuk tetap dua butir menu, tidak disatukan (`LAB-FE-009`).

### 10.3 Skema fitur — Formulir Penerimaan

```text
+-----------------------------------------------------------------+
| A. Identifikasi Pasien                                          |
|    NIK / No. RM . hasil pencarian . tombol daftarkan baru       |
+-----------------------------------------------------------------+
| B. Data Pemeriksaan                                             |
|    kategori lab . instalasi perujuk . dokter . diagnosa awal    |
|    tanggal registrasi . [metode pembayaran - baca-saja]         |
+-------------------------------+---------------------------------+
| C. Wadah / Specimen           | D. Daftar Pemeriksaan           |
|    jenis specimen             |    nama . harga . subtotal      |
|    keterangan (bila Lainnya)  |    cito . hapus                 |
|    volume + satuan            |                                 |
|    waktu penerimaan fisik     |    -- Grand Total --            |
+-------------------------------+---------------------------------+
| E. Penetapan Kelayakan   [ Layak ]  [ Tidak Layak ]             |
|    PERINGATAN: setelah ditetapkan, daftar pemeriksaan terkunci  |
+-----------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Hak akses penjaga tombol | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| A | Pencarian dan identifikasi pasien | `GET /lab-patient-registrations/patient-search` | `LabPatientRegistration : Read`; daftar baru `: Create` | "Belum ada pasien yang cocok. Periksa kembali NIK atau No. RM." | Pesan dari Registrasi diteruskan apa adanya (`VAL-40`) |
| B | Data pemeriksaan dan perujuk | `GET /referral-institutions/options`; grup Lab Catalog | `LabPatientRegistration : Create` | "Daftar instansi perujuk masih kosong." | **Lihat 10.6** — dua bagian masih terbuka |
| C | Wadah dan specimen | `GET /lab-specimen-types/options`; daftar satuan ber-`IsForLaboratory` | `LabSpecimen : Plan` | "Daftar jenis specimen belum diisi. Hubungi kepala instalasi." | `VAL-51` sampai `VAL-59` |
| D | Daftar pemeriksaan | `GET /lab-catalog/examinations`; `POST /lab-examinations` | `LabExamination : Create` dan `: Delete` | "Belum ada pemeriksaan dipilih." | `VAL-46`, `VAL-07` |
| E | Penetapan kelayakan | `POST /lab-specimens/{id}/accept` dan `/reject` | `LabSpecimen : Accept` | — | `VAL-18` bila wadah sudah diputuskan |

### 10.4 Empat hal yang wajib, bukan `DEV_DISCRETION`

| Butir | Yang wajib | Yang bebas |
|---|---|---|
| `LAB-FE-010` | Wilayah **C dan D terlihat berdampingan** sebelum kelayakan ditetapkan | Tata letaknya — berdampingan mendatar, bertumpuk, atau dua kolom |
| `LAB-FE-010` | **Peringatan penguncian** terlihat sebelum tombol kelayakan ditekan | Bentuk visual peringatannya |
| `LAB-FE-011` | Metode pembayaran **baca-saja**; tidak ada kotak pilihan pada jalur rujukan | Bentuk tampilannya |
| `LAB-FE-009` | Penamaan menu membuat jelas siapa memakai jalur yang mana | Kata-kata persisnya |

**Kenapa C dan D wajib berdampingan.** `LAB-DEC-039` mengunci daftar pemeriksaan tepat pada
penetapan kelayakan, dan `AC-37` menerbitkan kelayakan tagih pada detik yang sama. Petugas perlu
melihat tabung dan daftarnya sekaligus: ia memilih tiga pemeriksaan, melihat sampelnya hanya
cukup untuk dua, menghapus satu, **lalu** menetapkan layak. Bila keduanya terpisah layar,
penguncian datang tanpa peringatan yang terlihat.

### 10.5 Kolom Jumlah **tidak dibuat**

> **Diamandemen `LAB-DEC-050` pada 2026-09-14.** Bagian ini semula merancang kolom Jumlah/Qty
> sebagai alat bantu isi cepat yang memecah diri menjadi beberapa baris. **Rancangan itu
> dicabut.**

**Kenapa.** `BE-LAB-23` menemukan `LabExamination` punya index unik `(SpecimenId, ProcedureId)`
di tingkat database, dipasang atas dasar `BR-20` dan `AC-35`. Dua baris untuk jenis pemeriksaan
yang sama pada satu wadah tidak mungkin ada.

**Yang berlaku pada wilayah D:**

| Hal | Keadaan |
|---|---|
| Kolom **Jumlah/Qty** | **Tidak ada.** Tidak di layar, tidak di permintaan API |
| Petugas perlu dua pemeriksaan | Memilih **dua butir katalog** yang berbeda — Glukosa Puasa dan Glukosa 2 Jam PP memang dua butir terpisah |
| Pengerjaan ganda satu pemeriksaan | Penanda **`IsDuplo`** pada baris itu, sesuai `LAB-DEC-026` |

**Penguncian yang dimaksud `RULE-025`** karena itu berarti baris **tidak dapat ditambah** —
dan sesuai `LAB-DEC-049`, pembatalan **tidak ikut terkunci**.

**Satu hal yang wajib terlihat petugas.** Membatalkan pemeriksaan sesudah wadah dinyatakan
`Layak` tidak serta-merta membatalkan tagihannya; kelayakan tagihnya sudah terbit dan
koreksinya dikerjakan Billing. Layar wajib mengatakan itu pada saat tombol batal ditekan,
bukan membiarkannya menjadi kejutan di loket (`BR-44`).

### 10.6 Dua wilayah yang belum dapat diselesaikan

| Wilayah | Keadaan | Yang sudah pasti | Yang menunggu |
|---|---|---|---|
| B — instansi perujuk belum terdaftar | Terblokir `LAB-COORD-006` | Nama perujuk **tidak pernah** diketik bebas (`AC-69`) | Bentuk layar usulan dan endpointnya |
| B — metode pembayaran | Terblokir `LAB-COORD-007` | Baca-saja; saat sumbernya tidak terjawab, wajib menulis *belum dapat ditentukan*, bukan dikosongkan (`LAB-FE-011`) | Sumber datanya |

Keduanya digambar pada skema 10.3 sebagai wilayah yang **ada**, supaya tata letaknya tidak perlu
dirombak ketika `LAB-REQ-005` dijawab. Isinya belum dikunci.

### 10.7 Layar yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| Satu layar untuk kedua jalur masuk | `LAB-DEC-045`. Titik kuncinya berbeda; satu layar yang perilakunya berubah-ubah tanpa alasan yang terlihat lebih membingungkan daripada dua layar |
| Route `lab-specimens` tersendiri | Penanganan wadah per pesanan sudah dicapai lewat `lab-orders/[slug]/specimens`. Menambah jalan kedua ke layar yang sama tidak menambah kemampuan |
| Menu Jenis Specimen di dalam folder Laboratorium | `AC-49` — seluruh menu data induk frontend berada di `health-services/master-data/` |
| Tombol `Pemeriksaan Diproses` tersendiri | `AC-56`. Penguncian melekat pada aksi penetapan kelayakan yang sudah ada |

---

## 11. Amandemen 2026-09-15 — Pemesanan per disiplin dari pendaftaran

Menurunkan `LAB-DEC-055` dan `LAB-DEC-056`. Bagian kiosk **tidak dirancang di sini** karena
`LAB-DEC-051`..`LAB-DEC-054` berstatus `draft` dan tertahan `LAB-COORD-008` serta
`LAB-COORD-009`.

### 11.1 Layar yang berubah

| Layar | Status | Perubahan |
|---|---|---|
| `health-services/laboratory-management/lab-patient-registrations` | `Diperbarui` | Sesudah identitas pasien terisi, petugas memilih **daftar pemeriksaan** pada satu pemilih, lalu menekan simpan **sekali** |
| Ketiga layar Pemeriksaan (PK, PA, Mikrobiologi) | **Tidak berubah** | Sudah menyaring `LabOrder.Discipline`; pemecahan membuat pasien muncul di menu yang benar tanpa satu baris kode layar pun berubah |
| `lab-orders/create` | **Tidak berubah** | Jalur lama tetap ada dan tetap membuat satu pesanan |

### 11.2 Kewenangan UI yang ditetapkan

| Butir | Ketentuan |
|---|---|
| Disiplin | **Tidak ditanyakan sama sekali.** `LAB-DEC-048` butir 6 sudah mencabut kotak pilihannya; layar hanya menampilkan hasil pemecahan sesudah simpan |
| Hasil pemecahan | Layar **wajib memberi tahu** bahwa pilihan tadi menjadi lebih dari satu pesanan, beserta disiplin masing-masing. Petugas yang menekan simpan sekali lalu melihat dua nomor pesanan tanpa penjelasan akan mengira sistemnya salah |
| Pemeriksaan belum digolongkan | Bila ada, layar menyebutkannya apa adanya: pemeriksaan itu tersimpan tetapi **tidak akan muncul di menu disiplin mana pun** sampai katalognya digolongkan (`AC-85`, `AC-87`) |
| Cito | Ditandai per pemeriksaan pada pemilih yang sama, bukan per pesanan (`LAB-DEC-026`) |

**Kenapa butir kedua masuk kewenangan UI, bukan sekadar saran.** Pemecahan adalah satu-satunya
tempat pada modul ini di mana **satu tindakan petugas menghasilkan lebih dari satu objek
bisnis**. Tanpa pemberitahuan, satu-satunya cara petugas mengetahuinya adalah menemukan sendiri
dua baris di layar lain — dan dugaan pertama yang wajar adalah ia tidak sengaja menekan simpan
dua kali.

### 11.3 Yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| Pemilih disiplin pada layar pendaftaran | `LAB-DEC-048` butir 6 mencabutnya; menanyakan ulang jawaban yang sudah ada di katalog hanya menambah kesempatan menjawab keliru |
| Layar tersendiri untuk daftar pemeriksaan terpesan | Isinya sudah terlihat pada detail pesanan dan pada layar penerimaan specimen |
| Tombol "pecah pesanan" manual | Pemecahan diturunkan dari data, bukan dari keputusan petugas. Tombolnya akan menawarkan pilihan yang tidak boleh ada |

---

## 12. Amandemen 2026-09-18 — Pengisian hasil Mikrobiologi dan Patologi Anatomi (`S4b`, `S4c`)

Menurunkan `LAB-DEC-027` (BR-23), `LAB-DEC-080`, `LAB-DEC-081`, dan `LAB-DEC-084`; arsitektur
domain `LAB-DA-001` revision 6. Menyertai usulan `LAB-API-v1` `r24` yang **belum disetujui**.

### 12.1 Batas layar, dan ia sempit

| Yang dirancang | Yang **TIDAK** dirancang |
|---|---|
| Layar **mengisi** hasil Mikrobiologi dan Patologi Anatomi | Tombol **Validasi** dan **Rilis** — `S4`, `S4d`, `S4e` tertahan `DEC-LAB-011` |
| Dua layar data induk baru | Penanda nilai kritis pada hasil — `INV-28` |
| — | Penanda `Definitif` — `LAB-DEC-081` |
| — | **Lampiran gambar** pada laporan Patologi Anatomi — `DEC-LAB-016` |

> **Satu larangan tampilan yang wajib dipegang, dan ia paling mudah dilanggar tanpa sadar.**
> Layar **tidak boleh** menampilkan "status hasil" dalam bentuk apa pun — tidak sebagai lencana,
> tidak sebagai kolom, tidak sebagai penanda alur. `LAB-DEC-080` menetapkan nol status hasil
> disimpan, dan menampilkannya di layar akan **melahirkan status itu di kepala pengguna**
> walaupun tidak ada di basis data. Yang boleh ditampilkan: *"sudah diisi"* / *"belum diisi"*,
> diturunkan dari `resultEnteredAt`.

### 12.2 Peta butir menu

| Butir menu | Tingkat | Induk | Route | Layar | Hak akses penjaga |
|---|:---:|---|---|---|---|
| — (layar anak) | — | Pemeriksaan Mikrobiologi | `.../lab-monitoring/microbiology/[slug]/result` | Pengisian hasil Mikrobiologi | `LabExamination : Update` |
| — (layar anak) | — | Pemeriksaan Patologi Anatomi | `.../lab-monitoring/anatomic-pathology/[slug]/result` | Pengisian laporan Patologi Anatomi | `LabExamination : Update` |
| Organisme | 2 | Health Services / Master Data | `health-services/master-data/lab-organisms` | Pengelolaan daftar organisme | `LabOrganism : Read` |
| Antibiotik | 2 | Health Services / Master Data | `health-services/master-data/lab-antibiotics` | Pengelolaan panel antibiotik | `LabAntibiotic : Read` |

**Nol butir menu baru pada folder Laboratorium.** Kedua layar hasil dicapai dari baris pada menu
`Pemeriksaan` yang sudah ada — jalan masuk yang sama dengan `FE-LAB-23` pada Patologi Klinik.

**Kedua menu data induk berada di `master-data/`**, mengikuti `LAB-FE-014` dan konvensi yang
sudah dipakai `Jenis Specimen`. Modelnya tetap di folder Laboratorium; menunya tidak.

> **Diamandemen 2026-09-24 (decision log revisi 54).** Kedua layar — beserta seluruh data induk
> yang khusus Laboratorium — kini berada di `health-services/laboratory-management/master-data/`
> dan tampil pada sub-grup Master Data menu Laboratorium. Alamat lama diarahkan ke alamat baru.

### 12.3 Skema layar — Pengisian hasil Mikrobiologi

```text
+-----------------------------------------------------------------+
| A. Identitas pemeriksaan  [baca-saja]                           |
|    pasien . no. order . nama pemeriksaan . waktu diperiksa      |
+-----------------------------------------------------------------+
| B. Status temuan   ( ) Normal   ( ) Positif   ( ) Negatif       |
+-----------------------------------------------------------------+
| C. Isolat yang ditemukan                     [ + Tambah isolat ]|
|  +-----------------------------------------------------------+  |
|  | Isolat 1   [ organisme v ]  catatan ........  [ hapus ]   |  |
|  |   Kepekaan antibiotik            [ + Tambah antibiotik ]  |  |
|  |   +-------------------------------------------------+     |  |
|  |   | antibiotik v | kadar | zona (mm) | R/I/S | hapus |     |  |
|  |   +-------------------------------------------------+     |  |
|  +-----------------------------------------------------------+  |
+-----------------------------------------------------------------+
| D. [ Simpan hasil ]                                             |
|    Nol tombol Validasi. Nol tombol Rilis.                       |
+-----------------------------------------------------------------+
```

| Wilayah | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|
| A | `GET /lab-examinations/{id}` | `LabExamination : Read` | — | — |
| B | — | `LabExamination : Update` | — | `VAL-84` bila bentuk hasilnya tidak cocok |
| C organisme | `GET /lab-organisms/options` | `LabOrganism : Read` | "Daftar organisme belum diisi. Hubungi kepala instalasi." | `VAL-85` |
| C antibiotik | `GET /lab-antibiotics/options` | `LabAntibiotic : Read` | "Panel antibiotik belum diisi. Hubungi kepala instalasi." | `VAL-86`, `VAL-87`, `VAL-90` |
| D | `PUT /lab-examinations/{id}/result/microbiology` | `LabExamination : Update` | — | `VAL-83`, `VAL-89` |

> **Nol isolat adalah hasil yang sah.** Layar **tidak boleh** memaksa petugas menambahkan
> sekurang-kurangnya satu baris. Biakan yang tidak menumbuhkan apa pun adalah temuan, bukan
> formulir yang belum selesai — dan memaksa satu baris akan melahirkan isolat palsu.

### 12.4 Skema layar — Pengisian laporan Patologi Anatomi

```text
+-----------------------------------------------------------------+
| A. Identitas pemeriksaan  [baca-saja]                           |
+-----------------------------------------------------------------+
| B. Makroskopik   * wajib                                        |
|    [ area teks panjang ]                                        |
+-----------------------------------------------------------------+
| C. Mikroskopik   * wajib                                        |
|    [ area teks panjang ]                                        |
+-----------------------------------------------------------------+
| D. Kesimpulan    * wajib                                        |
|    [ area teks panjang ]                                        |
+-----------------------------------------------------------------+
| E. [ Simpan laporan ]                                           |
|    Gambar contoh BELUM ADA - lihat DEC-LAB-016                  |
+-----------------------------------------------------------------+
```

**Ketiganya wajib, dan penandanya wajib terlihat sebelum tombol ditekan** — bukan muncul sebagai
pesan galat setelah petugas mengira laporannya tersimpan (`VAL-88`, `INV-25`).

**Nol jalur simpan sebagian.** Tidak ada tombol "Simpan draft" pada layar ini. `INV-25`
menetapkan laporan tanpa kesimpulan tidak sah, dan menyediakan draft berarti menyediakan tempat
bagi laporan yang tidak sah untuk menunggu tanpa batas.

### 12.5 Kewenangan UI yang ditetapkan

| ID | Area | Tingkat wewenang | Ruang gerak |
|---|---|---|---|
| `LAB-FE-015` | **Nol status hasil ditampilkan** dalam bentuk apa pun | **Invariant** | **Wajib.** Turunan `LAB-DEC-080`. "Sudah diisi" diturunkan dari `resultEnteredAt`, bukan dari lencana status |
| `LAB-FE-016` | **Nol tombol Validasi dan Rilis** pada kedua layar | **Invariant keselamatan** | **Wajib.** Menyediakannya berarti menjanjikan wewenang yang belum ditetapkan (`DEC-LAB-011`) |
| `LAB-FE-017` | Organisme dan antibiotik **dipilih dari daftar**, nol pengetikan bebas | **Invariant** | **Wajib.** Turunan `LAB-DEC-084` dan `INV-30`. Komponen pemilihnya `DEV_DISCRETION` |
| `LAB-FE-018` | Ketiga ruas narasi Patologi Anatomi **bertanda wajib sebelum tombol ditekan** | **Invariant** | **Wajib terlihat.** Bentuk visualnya bebas |
| `LAB-FE-019` | Isolat dan kepekaannya **terlihat bersarang**, bukan dua daftar terpisah | Konvensi | Wajib hubungannya terlihat; tata letaknya `DEV_DISCRETION` |
| `LAB-FE-020` | **Penghapusan baris isolat meminta konfirmasi** | **Invariant** | **Wajib.** Baris yang hilang adalah temuan yang hilang; jejaknya menuntut alasan (`permission-audit-matrix` 8.4) |
| `LAB-FE-021` | Ketiga ruas narasi **tidak boleh muncul** pada layar non-klinis | **Privasi** | **Wajib.** Ia isi rekam medis, bukan catatan operasional |

**Kenapa `LAB-FE-019` bukan sekadar selera.** Kepekaan antibiotik **hanya bermakna terhadap satu
isolat tertentu** (`INV-27`). Dua daftar sejajar akan membuat petugas mengira antibiotik diuji
terhadap "pemeriksaan", bukan terhadap kuman tertentu — dan salah baca itu berujung pada terapi
yang keliru.

### 12.6 Kontrak penanganan state — tambahan

| Keadaan | Yang harus terjadi |
|---|---|
| Daftar organisme atau antibiotik kosong | Layar **menyebutkan penyebabnya dan siapa yang mengisinya**, bukan menampilkan pemilih kosong. Ini keadaan yang **pasti terjadi** pada hari pertama, sebelum data induknya diisi |
| Menyimpan hasil yang sudah pernah diisi | Diperlakukan sebagai penggantian utuh, bukan penambahan. Layar wajib memuat ulang isinya sesudah simpan |
| Baris isolat dihapus lalu disimpan | Layar wajib menunjukkan bahwa barisnya benar-benar hilang sesudah muat ulang, bukan hanya hilang dari tampilan |

### 12.7 Layar yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| Tombol Validasi/Rilis pada kedua layar | `DEC-LAB-011` belum dijawab. Tombol yang muncul lalu selalu gagal lebih buruk daripada tombol yang tidak ada |
| Lencana status hasil pada daftar Pemeriksaan | `LAB-FE-015`. Nol status hasil disimpan |
| Unggah gambar pada laporan Patologi Anatomi | `DEC-LAB-016` — privasi penyimpanan berkas klinis belum diputuskan |
| Penanda nilai kritis otomatis pada hasil Mikrobiologi | `INV-28`. Bakteri resisten adalah penilaian klinis, bukan perbandingan angka |
| Layar antibiogram rumah sakit | Ia **laporan**, bukan bagian pengisian hasil. Datanya baru terkumpul setelah slice ini berjalan |

### 12.8 Ketergantungan pengujian

| Yang diuji | Bergantung pada |
|---|---|
| Kedua layar hasil | Usulan `LAB-API-v1` `r24` **disetujui** lalu dibangun |
| Pemilih organisme dan antibiotik | Kedua data induk **sudah terisi** — bukan hanya tabelnya ada |

**Butir kedua bukan formalitas.** Layar pengisian hasil Mikrobiologi dengan daftar organisme
kosong **tidak dapat dipakai sama sekali**, dan tidak dapat diuji selain pada keadaan kosongnya.

---

## 13. Amandemen 2026-09-18 sore — Layar laporan Patologi Anatomi DIRANCANG ULANG

> **Bagian 12.4 dan bagian 12.7 baris gambar DICABUT sejauh menyangkut Patologi Anatomi.**
> Bagian 12 untuk Mikrobiologi — 12.3, `LAB-FE-017`, `LAB-FE-019`, `LAB-FE-020` — **tetap
> berlaku**.

Menurunkan `LAB-DA-001` rev 7 bagian A4 dan usulan `LAB-API-v1` `r25` yang **belum disetujui**.

### 13.1 Apa yang berubah dari rancangan pagi

| Bagian 12.4 (dicabut) | Bagian 13 (berlaku) |
|---|---|
| Satu layar berisi **tiga area teks tetap** | Formulir **dibangkitkan dari daftar parameter** yang dikirim server |
| Dicapai dari baris **pemeriksaan** | Dicapai dari baris **pesanan** — hasil PA melekat pada pesanan |
| Satu tombol `Simpan laporan` | `Simpan`, `Selesaikan`, dan `Buka Kembali` — tiga tindakan berbeda |
| Nol konteks klinis | Konteks klinis **ditampilkan baca-saja**; penulisnya layar pemesanan |

### 13.2 Peta butir menu

| Butir menu | Induk | Route | Layar | Hak akses |
|---|---|---|---|---|
| — (layar anak) | Pemeriksaan Patologi Anatomi | `.../anatomic-pathology/[slug]/pathology-report` | Laporan PA per pesanan | `LabExamination : Update` |
| — (bagian layar) | Pemesanan PA | pada layar pemesanan yang **sudah ada** | Konteks klinis, diisi dokter pemesan | `LabOrder : Update` |
| Parameter Patologi Anatomi | Health Services / Master Data | `.../master-data/lab-pathology-parameters` | Pengelolaan parameter | `LabPathologyParameter : Read` |
| Kategori Patologi Anatomi | Health Services / Master Data | `.../master-data/lab-pathology-categories` | Kategori, keberlakuan parameter, **dan pemetaan jenis pemeriksaan** | `LabPathologyCategory : Read` |

> **Baris kedua menyentuh layar yang SUDAH BERJALAN** (`ARCH-GAP-LAB-07`). Bagian konteks klinis
> muncul pada layar pemesanan **hanya bila disiplin pesanannya Patologi Anatomi**, dan seluruh
> ruasnya opsional — sehingga alur pemesanan disiplin lain **nol berubah**.

### 13.3 Skema layar — Laporan Patologi Anatomi

```text
+-----------------------------------------------------------------+
| A. Identitas pasien dan pesanan        [baca-saja]              |
+-----------------------------------------------------------------+
| B. Konteks klinis dari dokter pemesan  [BACA-SAJA]              |
|    Diagnosa Awal . Riwayat Penyakit . Masa Terakhir Haid        |
|    Keterangan Klinis                                            |
|    (kosong -> "Belum diisi dokter pemesan")                     |
+-----------------------------------------------------------------+
| C. Pemeriksaan pada pesanan ini        [baca-saja]              |
|    nama . kategori PA . (harga mengikuti LAB-DEC-037)           |
|    -> kategori inilah yang menentukan isi wilayah D             |
+-----------------------------------------------------------------+
| D. Isian laporan   -- DIBANGKITKAN dari daftar parameter --     |
|    [ Makroskopik * ]  [ area teks ]                             |
|    [ Mikroskopik * ]  [ area teks ]                             |
|    [ Kesimpulan  * ]  [ area teks ]                             |
|    ... ruas IHK muncul bila pesanan memuat kategori IHK         |
|    * = wajib menurut data induk keberlakuan                     |
+-----------------------------------------------------------------+
| E. Status temuan  ( ) Normal ( ) Perlu Perhatian ( ) Kritis     |
|    Penanggung Jawab Analis [ pilih v ]                          |
+-----------------------------------------------------------------+
| F. [ Simpan ]  [ Selesaikan ]        [ Buka Kembali ]           |
|    Waktu Efektif : {turunan}   Waktu Issued : {turunan}         |
|    Nol tombol Validasi. Nol tombol Rilis. Nol kirim ke pasien.  |
+-----------------------------------------------------------------+
```

| Wilayah | Sumber data | Keadaan kosong | Keadaan gagal |
|---|---|---|---|
| B | `GET /lab-orders/{id}/pathology-context` | "Belum diisi dokter pemesan" — **bukan area kosong tanpa penjelasan** | — |
| C + D | `GET /lab-orders/{id}/pathology-report` | **`VAL-100`** — "Jenis pemeriksaan pada pesanan ini belum digolongkan… Hubungi kepala instalasi." | `VAL-92` |
| D simpan | `PUT /lab-orders/{id}/pathology-report` | — | `VAL-93`, `VAL-94`, `VAL-96`, `VAL-99` |
| F Selesaikan | `POST /…/finalize` | — | **`VAL-95`** — daftar ruas yang masih kosong ditampilkan |
| F Buka Kembali | `POST /…/reopen` | — | `VAL-97`, `VAL-98` |

### 13.4 Kewenangan UI yang ditetapkan

| ID | Area | Tingkat | Ruang gerak |
|---|---|---|---|
| `LAB-FE-022` | **Formulir dibangkitkan dari daftar parameter server**, bukan dari daftar ruas yang ditulis di kode | **Invariant** | **Wajib.** Turunan `LAB-DEC-086`. Menuliskan lima belas ruas di kode membuat parameter ke-16 menuntut rilis frontend |
| `LAB-FE-023` | **Nol tombol Validasi, Rilis, maupun Kirim ke Pasien** | **Invariant keselamatan** | **Wajib.** `S4e` tertahan `DEC-LAB-011` |
| `LAB-FE-024` | **`Selesaikan` terpisah dari `Simpan`**, dan disertai penegasan bahwa ia **bukan** rilis | **Invariant** | **Wajib.** `LAB-DEC-088`. Kata pada tombolnya `DEV_DISCRETION`; keberadaan pemisahannya tidak |
| `LAB-FE-025` | **Konteks klinis BACA-SAJA** pada layar ini | **Invariant** | **Wajib.** `INV-40` — penulisnya dokter pemesan |
| `LAB-FE-026` | **Waktu Efektif dan Waktu Issued baca-saja**, ditandai turunan | **Invariant** | **Wajib.** `INV-38`. Kotak isian untuk keduanya **dilarang** |
| `LAB-FE-027` | Ruas **wajib bertanda sebelum tombol ditekan**, dan `VAL-95` menampilkan daftar yang kosong | **Invariant** | **Wajib.** Formulir sampai lima belas ruas menuntutnya |
| `LAB-FE-028` | **`Buka Kembali` meminta alasan** | **Invariant** | **Wajib.** `VAL-97`; jejaknya wajib |
| `LAB-FE-029` | **Nol lencana status hasil** | **Invariant** | **Wajib.** `INV-36`. "Sudah selesai" diturunkan dari `FinalizedAt` |

**Kenapa `LAB-FE-022` bukan selera.** `LAB-DEC-086` memilih data induk parameter justru agar
bentuk hasil kelima kelak cukup menambah **baris data**. Formulir yang ruasnya ditulis di kode
membatalkan seluruh manfaat itu — dan membuat frontend menjadi tempat kedua yang harus tahu
parameter mana milik kategori mana.

### 13.5 Kontrak penanganan state — tambahan

| Keadaan | Yang harus terjadi |
|---|---|
| Pemetaan kategori belum diisi | **Keadaan yang pasti terjadi hari pertama.** Layar menyebut apa yang belum diatur **dan siapa yang mengaturnya** — bukan formulir kosong |
| Konteks klinis kosong | Ditandai "belum diisi dokter pemesan", **bukan** dibiarkan seolah tidak ada ruasnya |
| Laporan sudah final | Seluruh isian **dikunci**, dan satu-satunya jalan adalah `Buka Kembali` |
| Sesudah `Buka Kembali` | Layar memuat ulang dan menunjukkan bahwa laporan kembali dapat disunting |

### 13.6 Layar yang sengaja tidak dibuat

| Yang dipertimbangkan | Kenapa ditolak |
|---|---|
| Tombol Validasi / Rilis / Kirim ke Pasien | `DEC-LAB-011`; `LAB-FE-023` |
| Kotak isian Waktu Issued dan Waktu Efektif | `INV-38` — keduanya turunan |
| Lencana `Draft`/`Final` sebagai status | `INV-36`; `LAB-FE-029` |
| Unggah gambar pada laporan | `DEC-LAB-016` |
| Ruas HL7 | `LAB-COORD-012` |
| Pilihan bahasa dan preview Inggris | `LAB-COORD-013`, beserta izin privasinya |
| Bagian Informasi Specimen — lokasi, pola, metode | `S2b` belum siap |
| Tombol Konfirmasi DPJP/Dokter Lantai | `S5` |

---

## Amandemen 2026-09-21 — Halaman Hasil Mikrobiologi (`S4b`)

| Field | Nilai |
|---|---|
| Slice | `S4b` pengisian hasil Mikrobiologi |
| Masukan | decisions rev 50; `LAB-API-v1` `r26` |
| Frontend SHA | `ebef7ebe5` |
| Sifat | Halaman **baru**; route daftar pantau Mikrobiologi sudah ada dan tidak diubah |

### Keadaan frontend saat dirancang

Peta kemampuan revision 4 mencabut `F5`: frontend **sudah** punya modul Laboratorium — 17 route
dan 159 berkas. Yang relevan bagi slice ini:

| Sudah ada | Berkas | Dipakai bagaimana |
|---|---|---|
| Daftar pantau Mikrobiologi | `src/app/health-services/laboratory-management/lab-monitoring/microbiology/page.jsx` | Menjadi **titik masuk**; barisnya memperoleh tautan ke halaman hasil |
| Komponen daftar pantau | `components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-view` | Dipakai ulang apa adanya |
| Halaman hasil disiplin mana pun | — | **Nol.** Belum ada satu pun halaman pengisian hasil di frontend |

### Route yang ditambahkan

| Route | Kegunaan |
|---|---|
| `/health-services/laboratory-management/lab-monitoring/microbiology/[slug]` | Halaman Hasil Pemeriksaan Mikrobiologi untuk satu No. Order |

Mengikuti pola `[slug]` yang sudah dipakai `lab-orders/[slug]` dan `lab-reception-reports/[slug]`.

### Susunan halaman

Halaman **bertingkat dua**, dan itu konsekuensi langsung `LAB-DEC-095`.

| Bagian | Isi | Sifat |
|---|---|---|
| Informasi pasien | NIK, nama, No. RM, umur, jenis kelamin, tipe kunjungan, unit layanan, penjamin | Baca-saja |
| Informasi pemeriksaan | No. registrasi, No. order, DPJP, dokter lab, Penanggung Jawab Analis, tanggal mulai | Baca-saja |
| Diagnosa pemeriksaan | Empat ruas konteks klinis | Baca-saja; sumbernya `LAB-OPEN-035` |
| **Informasi Specimen** | Jenis, Spesifik Specimen, volume + satuan, keterangan, waktu terima fisik | **Dapat disunting** sampai Final; tombol riwayat perubahan |
| **Daftar pemeriksaan** | Satu baris per pemeriksaan Mikrobiologi dalam order itu | Pemilih — ini tingkat pertama |
| **Form hasil** | Status temuan, isolat, antibiogram, Cito, Duplo | Tingkat kedua, mengikuti baris yang dipilih |
| Diagnostic Report | Waktu Efektif, Waktu Issued, catatan | Kedua waktu **baca-saja** |
| Konsultasi | Penanda `Definitif`, kepada siapa, kapan | Dapat diisi |
| Tombol aksi | Simpan Draft, Simpan Final, Reopen, Preview, Print | — |

> **Kenapa daftar pemeriksaan menjadi pemilih, bukan pengulangan form.** Satu order dapat
> memuat Kultur Darah dan Kultur Urin. Menampilkan dua form utuh sekaligus membuat layar
> sangat panjang dan membuat petugas mudah mengisi antibiogram pada baris yang salah.
> Pemilih membuat **satu hasil terlihat penuh pada satu waktu**, dan baris mana yang sedang
> diisi selalu terbaca.

### Perilaku yang wajib, dan alasannya

| Perilaku | Dasar |
|---|---|
| Ruas `Analis` tampil **baca-saja**, terisi nama pengguna yang sedang bekerja | `LAB-DEC-105` |
| `Waktu Efektif` dan `Waktu Issued` tampil **baca-saja** | `LAB-DEC-096` |
| Tombol `Simpan Final` **tidak** berlabel "kirim" maupun "sahkan", dan sesudah ditekan layar menyatakan hasil **belum dirilis** | `LAB-DEC-097` |
| Ketika `criticalRuleAvailable` bernilai salah, layar menampilkan keterangan bahwa aturan kritis belum disetel — **bukan** diam | `LAB-DEC-103` butir 5 |
| Ketika `onDutyScheduleAvailable` bernilai salah, pemilih dokter menampilkan pencarian dokter aktif beserta keterangan bahwa jadwal jaga belum tersedia | `LAB-DEC-111` |
| Menyimpan hasil **tanpa satu pun isolat** diizinkan dan tidak memunculkan peringatan | `LAB-DEC-104` |
| Volume specimen selalu berpasangan: satu kotak angka, satu pemilih satuan | `LAB-DEC-100` |
| Tombol riwayat perubahan pada Informasi Specimen menampilkan nilai lama | `LAB-DEC-112` |
| Sesudah Final, seluruh Informasi Specimen menjadi baca-saja | `LAB-DEC-107` butir 3 |

> **Butir "bukan diam" perlu ditekankan.** Penanda kritis yang tidak menyala terlihat **persis
> sama** dengan penanda yang belum punya aturan. Petugas yang melihat layar bersih akan
> menyimpulkan hasilnya aman — padahal yang terjadi adalah `DR-LAB-002` belum mengisi satu pun
> baris aturan. `AC-166` menguji tepat ini.

### Yang TIDAK dibangun pada slice ini

| Yang ditolak | Alasan |
|---|---|
| Tombol validasi dan rilis | `S4d`, tertahan `DEC-LAB-011` |
| Tombol kirim hasil ke pasien | `LAB-COORD-011`; dan `LAB-DEC-097` menegaskan Final bukan rilis |
| Preview dan cetak Bahasa Inggris | `LAB-COORD-013` |
| Pilihan `HL7` | `LAB-DEC-109` |
| Tombol menambah Spesifik Specimen baru dari halaman hasil | `LAB-DEC-098` butir 5 — hanya kepala instalasi yang menaikkan nilai tetap |
| Tata letak cetak yang pasti | `LAB-OPEN-039` — kedua screenshot belum diserahkan |

### Kewenangan keputusan UI

Mengikuti hierarki `LAB-DEC-010`. Yang **bukan** kewenangan developer karena ia menyangkut
keselamatan atau invariant:

- label tombol `Simpan Final` dan pernyataan "belum dirilis" sesudahnya;
- keterangan ketika aturan kritis belum disetel;
- keterangan ketika jadwal jaga belum tersedia;
- sifat baca-saja pada `Analis`, `Waktu Efektif`, dan `Waktu Issued`.

Selebihnya — susunan kolom, jenis kontrol, penempatan tombol riwayat, gaya tabel antibiogram —
**`DEV_DISCRETION`**, mengikuti `page-composition-patterns` dan `base-component-catalog`.

---

## Amandemen 2026-09-21 (kedua) — layar `S4b` sesudah bukti cetak

Menurunkan decision log **rev 52** dan `LAB-API-v1` `r27`.

### Yang bertambah pada layar hasil

| Bagian | Perilaku | Dasar |
|---|---|---|
| Kualifikasi hasil | Pemilih `Definitif` / `Sementara`, tampil dekat judul karena ia yang dicetak paling menonjol | `LAB-DEC-114` |
| Jenis biakan | Pemilih Bakteri / Jamur — **mengubah kata pada pratinjau label**, bukan bentuk tabel | `LAB-DEC-124` |
| Metode uji | Pemilih Difusi cakram / Dilusi — **mengubah kolom mana yang tampil** | `LAB-DEC-124` |
| Tabel antibiogram | Difusi: `Antibiotik`, `UG`, `R-S`, `Zona/mm`, `Hasil`. Dilusi: `Antibiotik`, `Kadar`, `Satuan`, `Hasil` | `LAB-DEC-122`, `124` |
| Kolom `UG` dan `R-S` | **Baca-saja**, terisi dari data induk | `LAB-DEC-122` |
| Kolom `Hasil` | **Terisi sendiri** begitu zona diketik; dapat ditimpa, dan penimpaan **membuka kotak alasan yang wajib** | `LAB-DEC-123` |
| Isolat tanpa uji | Penanda pada baris isolat; mencentangnya **menyembunyikan tabel antibiogram** baris itu | `LAB-DEC-126` |
| Bagian set bakteri | **Tidak tampil sama sekali** bila profil pemeriksaan menyatakan tidak memakainya | `LAB-DEC-125` |

### Perilaku yang wajib, dan alasannya

| Perilaku | Dasar |
|---|---|
| Ketika `breakpointAvailable` bernilai salah, kolom `Hasil` kembali dapat diketik **disertai keterangan** bahwa breakpoint belum disetel | `LAB-DEC-123` |
| Zona `0` dapat diketik dan **berbeda tampilannya** dari kolom yang dikosongkan | `LAB-DEC-128` |
| Kolom `Hasil` yang ditimpa **ditandai terlihat**, beserta nilai hitungan aslinya | `LAB-DEC-123` |
| `Petugas Otorisasi` pada pratinjau cetak tampil **kosong** selama hasil belum dirilis | `LAB-DEC-120` |

> **Dua keterangan "bukan diam" kini ada dua, dan keduanya bukan `DEV_DISCRETION`:** aturan
> kritis belum disetel (`r26`), dan breakpoint belum disetel (`r27`). Keduanya membuat layar
> terlihat bersih padahal sesuatu belum siap.

### Yang TIDAK dibangun

Susunan dua isolat berantibiogram, tampilan hasil nol pertumbuhan, dan pengulangan kop pada
halaman kedua — **ketiganya belum pernah terlihat** (`LAB-OPEN-039`), dan menebaknya berarti
mengulang kesalahan `LAB-DEC-116`.

---

## Amandemen 2026-09-24 — Halaman Hasil Patologi Klinik per order dan perbaikan halaman Mikrobiologi

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Slice | Perluasan `S4a` (Patologi Klinik); perbaikan `S4b` (Mikrobiologi) |
| Masukan | decisions rev 71 (`LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-146`, `LAB-DEC-147`, `LAB-DEC-149`, `LAB-FE-015`..`LAB-FE-017`); capability map rev 5; `LAB-API-v1` `r33`; `LAB-VAL-v1` `r11`; `LAB-PERM-v1` revision 10 |
| Frontend SHA | `72607a087` |
| Sifat | Satu halaman **baru**; Daftar Kerja dan halaman Mikrobiologi **diperbarui** |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Dipakai bagaimana |
|---|---|---|
| Dialog isi hasil Patologi Klinik | `src/components/view/health-services/laboratory-management/lab-worklists/lab-worklist-view.jsx:253-370` (`ConfirmModal`) | **Dicabut** (`LAB-DEC-149`) |
| Daftar pantau Patologi Klinik | `src/app/health-services/laboratory-management/lab-monitoring/clinical-pathology/page.jsx` | Menjadi titik masuk kedua, sejajar daftar pantau Mikrobiologi |
| Halaman hasil Mikrobiologi per order | `lab-monitoring/microbiology/[slug]`, memuat order lewat `fetchLabOrderDetail` dan `fetchLabExaminations` (`use-lab-microbiology-workspace.jsx:78-79`) | **Pola acuan** halaman baru; diperbarui untuk route netral dan `409` |
| Pemeriksa izin | `src/lib/hooks/auth/use-permission.jsx` — `usePermission(resource, action)` | Menyembunyikan kontrol tulis bagi yang tidak memegang `LabExaminationResult : Update` |
| Route Final/Reopen/konsultasi | `src/lib/constants/health-services/laboratory-management/lab-microbiology-result-constants.jsx:16,19,22` | Diganti ke route netral (`LAB-API-v1` `r33` 28.4) |

### Route yang ditambahkan

| Route | Kegunaan |
|---|---|
| `/health-services/laboratory-management/lab-monitoring/clinical-pathology/[slug]` | Halaman Hasil Pemeriksaan Patologi Klinik untuk satu order |

Diturunkan dari **konvensi** `LAB-FE-001`, bukan dipilih: padanan persis route Mikrobiologi
`lab-monitoring/microbiology/[slug]` yang sudah berdiri.

### Susunan halaman

| Bagian | Isi | Sifat |
|---|---|---|
| Informasi pasien | Nama, No. RM, umur, jenis kelamin, tipe kunjungan, unit layanan | Baca-saja — sumbernya sama dengan halaman Mikrobiologi |
| Informasi order | No. order, tanggal order, DPJP, dokter lab | Baca-saja |
| **Tabel isian hasil** | Satu baris per pemeriksaan Patologi Klinik yang tidak batal: parameter, isian hasil, satuan, nilai rujukan, penanda, keadaan Draft/Final, tanda cito | Dapat diisi per baris — `LAB-DEC-149` |
| Aksi per baris | Simpan, Final, Reopen (dengan alasan), Catat konsultasi | Hanya bagi pemegang izin hasil |

Sumber data tabel: **satu** panggilan `GET /lab-examinations/by-order/{labOrderId}/results`
(`r33`). Halaman **tidak** memanggil `GET /{id}/result` per baris.

### Aksi per peran

| Peran | Yang tampil | Yang dapat dilakukan |
|---|---|---|
| Pemegang `LabExaminationResult : Update` — analis | Tabel dengan isian aktif | Isi, Simpan, Final, Reopen, konsultasi |
| Tanpa izin hasil — dokter pemesan, Petugas Lab administrasi, pembaca lain | Tabel **baca-saja**, tanpa tombol tulis | Membaca hasil dan penandanya |

Menyembunyikan tombol **bukan** penjaga. Bila layar keliru menampilkannya, backend tetap
menjawab `403`, dan layar wajib menampilkannya sebagai pesan yang terbaca.

### Penanda hasil — `LAB-FE-015`

| `referenceFlag` dari backend | Tampil |
|---|---|
| `High` | Huruf **`H`** di depan nilai, misalnya `H 6,4` |
| `Low` | Huruf **`L`** di depan nilai, misalnya `L 9,4` |
| `OutOfReference` | Teks **"Di luar rujukan"** — usulan, menunggu persetujuan (`02-backend-architecture.md` 19.10 butir 2) |
| `Normal` atau kosong | Nilai saja |

Warna mengikuti token desain (`--color-warning`) dan **tidak pernah menjadi satu-satunya
penanda**. **Tidak ada penanda `KRITIS`** pada amandemen ini — backend belum menghitungnya
(`S5`), dan layar dilarang menurunkannya sendiri.

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Indikator muat pada tabel; tombol tulis nonaktif |
| Order tanpa pemeriksaan Patologi Klinik | Pesan kosong yang menyebut sebabnya, bukan tabel kosong |
| Pemeriksaan tanpa batas nilai (`canEnterResult = false`) | Baris tampil dengan alasan dari `blockedReason`; isian nonaktif |
| Gagal memuat | Alasan kegagalan beserta tombol muat ulang (`LAB-DEC-069`) |
| `403` | Pesan *tidak punya hak mengisi hasil*; tabel beralih baca-saja |
| `409` | Pesan dari backend tampil **pada baris itu**; **nilai yang sedang diketik tidak hilang**; baris dimuat ulang supaya keadaan Final terbaru terlihat |
| `422` `VAL-123` | Pesan beserta tautan ke halaman hasil disiplin yang benar |
| Klik ganda | Tombol baris nonaktif selama permintaan baris itu berjalan |
| Menyimpan satu baris | **Tidak** menghapus isian baris lain yang belum disimpan (`AC-237`) |

### Daftar Kerja — diperbarui

Dialog isi hasil **dicabut**. Setiap baris Patologi Klinik memperoleh aksi **membuka halaman
hasil ordernya**, dan aksi itu wajib dapat ditemukan tanpa petunjuk tersembunyi — prinsip yang
sama dengan `LAB-FE-012`. Urutan cito di atas tetap `LAB-FE-006`.

### Halaman Mikrobiologi — diperbarui

| Yang berubah | Kenapa |
|---|---|
| Final, Reopen, dan konsultasi memanggil route netral | `r33` 28.4 — dirilis **bersama** backend |
| `409` dari simpan hasil atau konsultasi tampil terbaca, isian tetap | `LAB-DEC-147`, `AC-228` |
| Kontrol tulis tersembunyi bagi yang tidak memegang izin hasil; `403` tampil terbaca | `LAB-DEC-146` |

### Berkas yang terdampak

Lokasi mengikuti `rules/frontend/frontend-architecture.md`. **Nama berkas baru adalah usulan**
dan termasuk `DEV_DISCRETION`; lokasinya tidak.

| Berkas | Status |
|---|---|
| `src/app/health-services/laboratory-management/lab-monitoring/clinical-pathology/[slug]/page.jsx` beserta `route-token.js` | Baru — route tipis, sejajar route Mikrobiologi |
| `src/components/view/health-services/laboratory-management/lab-monitoring/clinical-pathology/` | Baru — komposisi halaman |
| `src/lib/hooks/health-services/laboratory-management/use-lab-clinical-pathology-result-sheet.jsx` dan `lab-clinical-pathology-result-rules.js` | Baru — pengendali halaman dan aturan murni yang dapat diuji |
| `src/lib/services/health-services/laboratory-management/lab-examination.service.js` | Diperbarui — jalur baca per order, route netral |
| `src/lib/constants/health-services/laboratory-management/lab-microbiology-result-constants.jsx` | Diperbarui — route netral |
| `src/components/view/health-services/laboratory-management/lab-worklists/lab-worklist-view.jsx` dan `src/lib/hooks/health-services/laboratory-management/use-lab-worklist.jsx` | Diperbarui — dialog dicabut, aksi membuka halaman |
| `src/lib/hooks/health-services/laboratory-management/use-lab-microbiology-result-editor.jsx` | Diperbarui — penanganan `409` dan `403` |

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Keberadaan halaman per order dan larangan modal | `LAB-FE-016`, `LAB-FE-017` — `decided` |
| Penanda berhuruf, bukan warna saja | `LAB-FE-015` — `decided` |
| Route | Konvensi `LAB-FE-001` |
| Urutan kolom, urutan baris, letak tombol, navigasi papan ketik antarbaris | `DEV_DISCRETION` |

### Ketergantungan pengujian

Aturan murni — pemetaan `referenceFlag` ke teks, pelestarian isian baris yang belum disimpan,
dan penanganan `409` — diuji sebagai unit test pada berkas `*-rules.js`, mengikuti
`rules/frontend/test-policy.md`. Halaman memerlukan backend `r33` berdiri lebih dulu.

### Yang TIDAK dibangun

| Yang ditolak | Alasan |
|---|---|
| Penanda `KRITIS` Patologi Klinik | Belum dihitung backend (`S5`) |
| Isian cepat di Daftar Kerja di samping halaman | Ditolak `LAB-DEC-149` — dua jalur yang harus dijaga konsisten |
| Tombol "Final semua" | Tidak diminta keputusan mana pun |
| Antrean validasi dan tombol Validasi | `S4` dihentikan — `DEC-LAB-011` |

---

## Amandemen 2026-09-25 — Validasi dan rilis hasil Patologi Klinik (`S4`)

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Slice | `S4` — Patologi Klinik saja |
| Masukan | decisions rev 74; `LAB-DA-001` rev 8 bagian A5; `LAB-API-v1` `r34`; `LAB-VAL-v1` `r12`; `LAB-PERM-v1` revision 11; `LAB-STATE-v1` `r5` — **seluruh kontraknya disetujui 2026-09-25** |
| Frontend SHA | `72607a087` |
| Sifat | Halaman Hasil Patologi Klinik per order **diperbarui**; satu route antrean **baru**; dua layar data induk **baru** |
| Ketergantungan | Halaman Hasil Patologi Klinik per order adalah hasil `MVP-8c` — **belum dibangun** pada `72607a087`. Amandemen ini menumpang padanya |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Dipakai bagaimana |
|---|---|---|
| Daftar Kerja dan sub-route keterlambatan cito | `src/app/health-services/laboratory-management/lab-worklists/page.jsx`, `lab-worklists/cito-overdue/` | **Pola acuan** route antrean — sub-route Daftar Kerja yang berpasangan dengan `GET /lab-worklists/cito-overdue` |
| Layar data induk Organisme | `src/app/health-services/laboratory-management/master-data/lab-organisms/` | **Pola acuan** kedua layar alasan — permukaan backend-nya sama (`r31`) |
| Layar alasan penolakan | `master-data/lab-rejection-reasons/` | Pola penanda sistem yang hanya dapat disetel pemegang `SystemFlag` |
| Pemeriksa izin | `src/lib/hooks/auth/use-permission.jsx` — `usePermission(resource, action)` | Menampilkan tombol per aksi `Validate`, `Release`, `Return` |
| Halaman Hasil Patologi Klinik per order | Rencana `MVP-8c` (`lab-monitoring/clinical-pathology/[slug]`) | Tempat seluruh tindakan `S4` |

### Route yang ditambahkan

| Route | Kegunaan | Dasar |
|---|---|---|
| `/health-services/laboratory-management/lab-worklists/validation-queue` | Antrean validasi | **Diturunkan dari konvensi** `LAB-FE-001`: saudara persis `lab-worklists/cito-overdue`, dan backend-nya juga saudara `GET /lab-worklists/cito-overdue` |
| `/health-services/laboratory-management/master-data/lab-result-correction-reasons` | Pengelolaan alasan koreksi dan pengembalian | Konvensi — sejajar `master-data/lab-organisms` |
| `/health-services/laboratory-management/master-data/lab-four-eyes-exception-reasons` | Pengelolaan alasan pengecualian empat mata | Sama |

Butir menunya ditampilkan dengan cara yang sama seperti `cito-overdue` dan data induk lain hari
ini — konvensi, bukan pilihan baru.

### Halaman Hasil Patologi Klinik per order — yang bertambah

| Bagian | Isi | Sumber |
|---|---|---|
| Keadaan per baris | *Draft*, *Final*, *Tervalidasi*, atau *Dirilis* | `resultStatus` — **dibaca, tidak disimpulkan** layar |
| *Validasi oleh* | Nama dan jabatan pemvalidasi | `validatedByName`, `validatedByPositionName` |
| *Otorisasi oleh* | Nama dan jabatan perilis | `releasedByName`, `releasedByPositionName` |
| **Penanda pengecualian** | Teks penanda apa adanya dari backend | `validationExceptionMarker`, `releaseExceptionMarker` — **`LAB-FE-004`: wajib terlihat**, sebagai **teks**, bukan warna saja |
| Label order | *Dalam Pemeriksaan* atau *Selesai* | `resultProgress` pada detail order |
| Aksi per baris | **Validasi** pada baris *Final*; **Rilis** dan ***Kembalikan ke analis*** pada baris *Tervalidasi* | Per izin — tabel berikut |

Layar **tidak pernah** menyusun bunyi penanda sendiri. Bunyinya disetujui kata per kata pada
kontrak (`02-backend-architecture.md` 20.10 butir 5); dua tempat yang menyusunnya pasti suatu
hari berbeda.

### Aksi per peran

| Peran | Yang tampil | Yang dapat dilakukan |
|---|---|---|
| Pemegang `LabExaminationResult : Validate` | Tombol **Validasi** pada baris *Final* | Memvalidasi |
| Pemegang `LabExaminationResult : Release` | Tombol **Rilis** pada baris *Tervalidasi* | Merilis |
| Pemegang `LabExaminationResult : Return` | Tombol ***Kembalikan ke analis*** pada baris *Tervalidasi* | Mengembalikan beralasan |
| Analis — pemegang `: Update` saja | Isian dan Final seperti `MVP-8c`; **Reopen tidak ditawarkan** pada baris *Tervalidasi* dan *Dirilis* | Tidak berubah |
| Lainnya | Baca-saja | Membaca hasil beserta pengesahnya |

**Memegang tombol belum berarti ditunjuk.** Izin di layar hanya lapis jabatan; lapis orang diputus
backend. Dokter yang belum ditunjuk tetap melihat tombol Validasi dan menerima `403` dengan sebab
yang terbaca pada baris itu (`AC-233`). Itu disengaja — endpoint *"kewenangan saya"* tidak dibuat
(`02-backend-architecture.md` 20.9).

### Alur pengecualian dan pengembalian

| Keadaan | Perilaku layar |
|---|---|
| Pengguna menekan **Validasi** pada baris yang **ia isi sendiri** — `resultEnteredByUserId` sama dengan pengguna | **Sebelum** mengirim, layar meminta alasan pengecualian dari `GET /lab-four-eyes-exception-reasons/options`, dan catatan bila alasannya `requiresNote` |
| Pengguna menekan **Rilis** pada baris yang **ia validasi sendiri** — `validatedByUserId` sama dengan pengguna | Sama |
| Selain itu | Validasi dan Rilis dikirim **tanpa** alasan pengecualian — backend menolak alasan yang dikirim tanpa perlu (`VAL-132`) |
| ***Kembalikan ke analis*** | Alasan **wajib** dipilih dari `GET /lab-result-correction-reasons/options`; catatan bila alasannya `requiresNote` |
| Daftar pilihan kosong | Pesan yang menyebut sebabnya — *"Daftar alasan belum diisi kepala instalasi"* — bukan pilihan kosong tanpa keterangan |

Pertanyaan pengecualian **bukan isian hasil utama**, sehingga `LAB-FE-016` tidak melarang wujud
dialog. Wujudnya `DEV_DISCRETION`.

### Antrean validasi

| Bagian | Isi | Sifat |
|---|---|---|
| Dua tahap | *Menunggu Validasi* dan *Menunggu Rilis* | Wajib — `stage` wajib pada backend (`VAL-139`) |
| Kolom | Pasien, No. RM, No. order, pemeriksaan, tanda cito, penanda `L`/`H`, menunggu sejak | Urutan kolom `DEV_DISCRETION` |
| Urutan baris | Cito lebih dulu, lalu yang paling lama menunggu | Dari backend — `LAB-FE-006`; layar **tidak** mengurutkan ulang |
| Aksi baris | **Membuka Halaman Hasil order itu** | Prinsip `LAB-FE-012`: wajib dapat ditemukan tanpa petunjuk tersembunyi |

**Tidak ada tombol Validasi atau Rilis di antrean.** Validasi adalah pernyataan bahwa angka benar
**sesudah dilihat bersama hasil lain pasien itu** (A5.2). Menyediakannya di antrean membuat dua
tempat bertindak atas satu hasil — alasan yang sama dengan `LAB-DEC-149` menolak isian cepat di
Daftar Kerja.

### Layar data induk alasan

Mengikuti layar Organisme: daftar berhalaman, penyaring, ringkasan, tambah, ubah, dan aktif/nonaktif.

| Yang berbeda | Kenapa |
|---|---|
| **Kode baca-saja** pada formulir ubah | `VAL-142` — laporan mutu menghitung per kode |
| Sakelar **wajib catatan** hanya tampil bagi pemegang `SystemFlag`, lewat `PUT /{id}/system-flags` | Pola `LabRejectionReason` (`LAB-DEC-019`) |
| Nol tombol hapus | Alasan yang pernah dipakai tidak boleh hilang dari riwayat |
| Status aktif **hanya** diubah lewat tombol aktif/nonaktif (`PATCH /{id}/status`) | Permintaan ubah **tidak membawa** `IsActive` — sengaja, supaya jebakan yang ditemukan pada layar Organisme (`IsActive` yang tidak dikirim terbaca `true` dan menghidupkan kembali baris nonaktif diam-diam) tidak berulang |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| `403` lapis jabatan | Tombol tidak tampil sejak awal; bila tetap terkirim, pesan *tidak punya hak* pada baris itu |
| `403` lapis orang | Pesan **sebab** dari backend tampil pada baris itu — *belum ditunjuk*, *ditangguhkan*, *masa berlaku habis*, dan seterusnya |
| `409` | Pesan backend pada baris itu; baris **dimuat ulang** supaya keadaan terbaru terlihat — misalnya sudah divalidasi orang lain |
| `422` | Pesan per aturan pada baris itu; pilihan alasan yang sudah dipilih **tidak hilang** |
| `503` | *"Data kewenangan klinis tidak dapat dibaca saat ini. Tindakan tidak dilakukan; coba lagi."* beserta tombol coba lagi |
| Klik ganda | Tombol baris nonaktif selama permintaan baris itu berjalan |
| Sesudah tindakan berhasil | Baris dan label order dimuat ulang; jumlah antrean ikut diperbarui |

### Berkas yang terdampak

Lokasi mengikuti `rules/frontend/frontend-architecture.md`. **Nama berkas baru adalah usulan** dan
termasuk `DEV_DISCRETION`; lokasinya tidak.

| Berkas | Status |
|---|---|
| `src/app/health-services/laboratory-management/lab-worklists/validation-queue/page.jsx` | Baru — route tipis, sejajar `cito-overdue` |
| `src/components/view/health-services/laboratory-management/lab-worklists/` | Diperbarui — komposisi antrean |
| `src/lib/hooks/health-services/laboratory-management/use-lab-validation-queue.jsx` | Baru |
| `src/components/view/health-services/laboratory-management/lab-monitoring/clinical-pathology/` | Diperbarui — kolom pengesah, penanda, tiga aksi |
| `src/lib/hooks/health-services/laboratory-management/use-lab-clinical-pathology-result-sheet.jsx` dan `lab-clinical-pathology-result-rules.js` | Diperbarui — aturan kapan tombol tampil dan kapan alasan pengecualian diminta, sebagai **fungsi murni** yang dapat diuji |
| `src/lib/services/health-services/laboratory-management/lab-examination.service.js` | Diperbarui — `validate`, `release`, `return` |
| `src/lib/services/health-services/laboratory-management/lab-worklist.service.js` | Diperbarui — `validation-queue` |
| `src/app/health-services/laboratory-management/master-data/lab-result-correction-reasons/` dan `lab-four-eyes-exception-reasons/` | Baru — sejajar `lab-organisms` |
| `src/lib/services/health-services/laboratory-management/master-data/` | Diperbarui — dua service data induk |

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Penanda pengecualian wajib terlihat sebagai teks | `LAB-FE-004` — `decided` |
| Tindakan di Halaman Hasil per order, bukan di antrean | Diturunkan dari `LAB-DEC-149` dan `LAB-FE-017` |
| Route antrean dan kedua layar data induk | Konvensi `LAB-FE-001` |
| Urutan antrean | `LAB-FE-006` — dari backend |
| Wujud pertanyaan alasan — dialog, panel, atau baris sisipan; konfirmasi sebelum rilis; tab atau penyaring untuk dua tahap antrean | `DEV_DISCRETION` |

### Ketergantungan pengujian

Aturan murni — kapan tombol Validasi/Rilis/*Kembalikan* tampil menurut `resultStatus` dan izin,
dan kapan alasan pengecualian diminta menurut `resultEnteredByUserId`/`validatedByUserId` —
diuji sebagai unit test pada `lab-clinical-pathology-result-rules.js`, mengikuti
`rules/frontend/test-policy.md`. Halaman memerlukan `MVP-8c` dan backend `r34` berdiri lebih dulu.

### Yang TIDAK dibangun

| Yang ditolak | Alasan |
|---|---|
| Tombol Validasi dan Rilis di antrean | Dua tempat bertindak atas satu hasil (di atas) |
| Tombol "Validasi semua" / "Rilis semua" | Tidak diminta keputusan mana pun; melemahkan empat mata |
| Menyusun bunyi penanda di layar | Bunyinya milik backend dan kontrak |
| Menyembunyikan hasil belum dirilis dari pembaca lain | Nol pembaca di luar Laboratorium hari ini; milik `S17`/`S18` |
| Baris *Validasi oleh* dan *Otorisasi oleh* pada cetakan | Cetakan Patologi Klinik milik `S17` |
| Penanda `KRITIS` dan formulir pelaporan | `S5` |

---

## Amandemen 2026-09-25 (kedua) — Validasi dan rilis Mikrobiologi (`S4d-1`)

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Slice | `S4d-1` — hasil Mikrobiologi yang bukan `Sementara` |
| Masukan | decisions rev 76; `LAB-DA-001` rev 9 bagian A6; `LAB-API-v1` `r35`; `LAB-VAL-v1` `r13` — **seluruh kontraknya disetujui 2026-09-25** |
| Frontend SHA | **`0bcd15724`** — bergeser dari `72607a087`; tujuh commit, **nol berkas Laboratorium** |
| Sifat | Halaman Hasil Mikrobiologi **diperbarui**; antrean validasi dan daftar Pemeriksaan Mikrobiologi **diperbarui**. **Nol route baru** |
| Ketergantungan | Pola tindakan dari amandemen 2026-09-25 (`FE-LAB-39`, `FE-LAB-40`); backend `MVP-9` dan bagian 21 |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Dipakai bagaimana |
|---|---|---|
| Halaman Hasil Mikrobiologi per order | `src/components/view/health-services/laboratory-management/lab-monitoring/microbiology/lab-microbiology-workspace-view.jsx` | Tempat tindakan |
| Batang kelengkapan — Final, Reopen, konsultasi | `lab-microbiology-completion-bar.jsx` | **Tempat alami** tombol Validasi, Rilis, dan *Kembalikan*, di samping Final |
| Isian kualifikasi | `lab-microbiology-result-form.jsx` | Dibaca untuk memutuskan apakah Validasi ditawarkan |
| Cetakan Mikrobiologi | **Tidak ada** — nol komponen memuat *Petugas Otorisasi* atau *Validasi oleh* | Cetakan milik `S17`; amandemen ini **tidak** membangunnya |

### Yang bertambah pada Halaman Hasil Mikrobiologi

Sama dengan Halaman Hasil Patologi Klinik (amandemen 2026-09-25): keadaan dari `resultStatus`,
*Validasi oleh* dan *Petugas Otorisasi* beserta jabatannya, penanda pengecualian **sebagai teks**
(`LAB-FE-004`), tiga tindakan per izin, pertanyaan alasan pengecualian **sebelum** mengirim, alasan
pengembalian wajib.

**Yang khusus Mikrobiologi:**

| Keadaan | Perilaku |
|---|---|
| Hasil Final berkualifikasi `Sementara` | Tombol Validasi **tidak** ditawarkan; keterangan terbaca *"Hasil sementara belum dapat divalidasi"*. Bila tetap terkirim, pesan `VAL-144` tampil pada pemeriksaan itu |
| Hasil tervalidasi atau dirilis | Isian isolat, antibiogram, status temuan, dan kualifikasi **baca-saja** — sama dengan sesudah Final hari ini |
| Pengesah | Dibaca dari `validatedByName` dan `authorizingOfficerName` — **tidak pernah** diisi layar dari pengguna yang sedang membuka halaman |

### Antrean validasi dan daftar Pemeriksaan

| Layar | Perubahan |
|---|---|
| `lab-worklists/validation-queue` | Penyaring **disiplin** — Patologi Klinik, Mikrobiologi, atau keduanya. Wujudnya `DEV_DISCRETION`. Kolom disiplin tampil bila keduanya dipilih. Baris Mikrobiologi membuka Halaman Hasil Mikrobiologi |
| Daftar Pemeriksaan Mikrobiologi | Label *Dalam Pemeriksaan* / *Selesai* dari `resultProgress` |

### Berkas yang terdampak

Lokasi mengikuti `rules/frontend/frontend-architecture.md`; nama berkas baru `DEV_DISCRETION`.

| Berkas | Status |
|---|---|
| `lab-monitoring/microbiology/lab-microbiology-completion-bar.jsx` | Diperbarui — tiga tindakan |
| `lab-monitoring/microbiology/lab-microbiology-result-panel.jsx` | Diperbarui — pengesah dan penanda |
| `src/lib/hooks/health-services/laboratory-management/use-lab-microbiology-result-editor.jsx` beserta berkas aturan murninya | Diperbarui — kapan tindakan tampil, termasuk penolakan `Sementara` |
| Komposisi antrean validasi (`FE-LAB-40`) | Diperbarui — penyaring disiplin |
| Daftar Pemeriksaan Mikrobiologi | Diperbarui — label order |

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Penanda pengecualian sebagai teks | `LAB-FE-004` — `decided` |
| Tindakan di halaman hasil, bukan di antrean | Diturunkan dari `LAB-DEC-149` |
| Wujud penyaring disiplin, letak tombol pada batang kelengkapan | `DEV_DISCRETION` |

### Yang TIDAK dibangun

| Yang ditolak | Alasan |
|---|---|
| Cetakan Mikrobiologi berisi pengesah | Belum ada cetakan Mikrobiologi di frontend; milik `S17` |
| Tombol mengubah kualifikasi saat memvalidasi | Kualifikasi milik analis; jalurnya Reopen |
| Validasi per isolat | `INV-53` |

## Amandemen 2026-09-25 (ketiga) — Label keadaan hasil (`LAB-DEC-156`)

| Field | Nilai |
|---|---|
| Status | **`draft`** — keputusannya `approved`; amandemen ini hanya menurunkannya ke layar |
| Masukan | decisions rev 77 — `LAB-DEC-156` (BR-107), `LAB-DEC-155` (BR-106); bukti `LAB-EVD-011` |
| Frontend SHA | `0bcd15724` |
| Sifat | **Teks layar saja.** Nol route, nol kontrak — `resultStatus` dari backend tidak berubah; yang berubah adalah label yang ditampilkan untuk setiap nilainya |

### Label yang berlaku

| `resultStatus` | Label | Catatan |
|---|---|---|
| `NotEntered` | **Menunggu Hasil** | Baru |
| `Draft` | **Draft** | Tetap |
| `Final` | **Menunggu Validasi** | **Berubah** — sebelumnya *Final* (BR-88) |
| `Validated` | **Tervalidasi** | Baru pada tabel label |
| `Released` | **Dirilis** | Baru pada tabel label — satu-satunya keadaan yang **resmi** bersama validasinya (`LAB-DEC-155`) |

| Tindakan | Teks tombol |
|---|---|
| Draft → Final | **Pemeriksaan Selesai** |

Label **order** tetap *Dalam Pemeriksaan* / *Selesai* dari `resultProgress`; *Dalam Pemeriksaan*
tidak dipakai untuk pemeriksaan. Label diturunkan **hanya** dari `resultStatus` — layar tidak
menghitung sendiri dari tanggal-tanggal hasil. Pemetaan label diletakkan di **satu** konstanta
bersama supaya Patologi Klinik dan Mikrobiologi tidak menulisnya dua kali.

### Layar yang terdampak

| Layar | Keadaan hari ini | Diterapkan oleh |
|---|---|---|
| Halaman Hasil Patologi Klinik per order | Belum dibangun (`FE-LAB-36`, `MVP-8`) | `FE-LAB-36` — tombol **Pemeriksaan Selesai** sejak awal; `FE-LAB-39` — lima label |
| Antrean validasi | Belum dibangun (`FE-LAB-40`) | `FE-LAB-40` — tahap *Menunggu Validasi* memakai kata yang sama |
| Halaman Hasil Mikrobiologi | Tombol *Simpan Final* dan peringatan *"Penulisan selesai — belum dirilis"* (`lab-microbiology-completion-bar.jsx`) | `FE-LAB-41` — tombol menjadi **Pemeriksaan Selesai**, keadaan dari lima label |
| Laporan Patologi Anatomi | Nol lencana keadaan (`LAB-FE-029`); tombol *Selesaikan* (`LAB-FE-024`) | **Tidak diubah** sampai `S4e` |

### Hasil yang belum dirilis — `LAB-DEC-155`

Layar tidak menyajikan hasil yang belum dirilis **sebagai hasil resmi**. Hari ini frontend belum
punya cetakan hasil maupun pengiriman kepada pasien — hanya cetak label dan nota order — sehingga
**nol layar yang perlu diubah**. Aturan ini mengikat cetakan dan pengiriman `S17` kelak: keduanya hanya
untuk hasil *Dirilis*.

### Penyelesaian order — `LAB-DEC-154`

Nol layar memanggil `PUT /lab-orders/{id}/complete` hari ini. **Tidak ada task frontend** untuk
penjaga itu. Bila kelak sebuah tombol *Selesai* order dibangun, ia wajib menampilkan rincian
`errors.details` dari penolakan `409` per pemeriksaan (`LAB-API-v1` `r36` 31.3), bukan hanya pesan
umumnya.

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Kelima label dan teks tombol **Pemeriksaan Selesai** | `LAB-DEC-156` — `decided` |
| Warna, bentuk lencana, dan letak label | `DEV_DISCRETION` |

## Amandemen 2026-09-25 (keempat) — Laporan operasional `S16a`

| Field | Nilai |
|---|---|
| Status | **`draft`** — kontrak dan letak menunya disetujui 2026-09-28 |
| Slice | `S16a` — tiga laporan |
| Masukan | decisions rev 81 (`LAB-DEC-159`, `LAB-DEC-160`); `LAB-DA-001` rev 10 bagian A7; `LAB-API-v1` `r37`; `LAB-VAL-v1` `r15`; `LAB-PERM-v1` revision 12 — **ketiganya `approved` 2026-09-28** (Yoga Aji Pratama) |
| Frontend SHA | **`2083ff36a`** — 38 commit sejak `0bcd15724`, nol berkas Laboratorium |
| Sifat | **Satu layar baru**, satu route baru |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Hubungan dengan laporan ini |
|---|---|---|
| *Ringkasan Laboratorium* | `app/health-services/laboratory-management/overview/` | Rekap **status pesanan** — angka yang berbeda; **tidak** digantikan |
| *Laporan Penerimaan* | `lab-reception-reports/` (`FE-LAB-12`) | **Daftar** wadah per waktu tiba — bukan statistik; **tidak** digantikan |
| Pemilih tanggal dengan aturan rentang modul | `FilterDatePicker` (`LAB-DEC-074`) | Dipakai ulang untuk periode |
| Pustaka grafik | `recharts`, `chart.js`, `react-apexcharts` pada `package.json` | Tersedia bila grafik dipilih — `DEV_DISCRETION` |
| Pustaka ekspor berkas | **Tidak ada** | Unduhan datang dari backend sebagai berkas CSV — layar hanya meminta dan menyimpannya |

### Kebutuhan layar

| Kebutuhan | Perilaku |
|---|---|
| Penyaring | Periode (tanggal awal dan akhir, wajib) dan disiplin (pilihan). Pesan `VAL-147`..`VAL-149` tampil pada penyaring |
| Tiga laporan | Jumlah pemeriksaan (per disiplin, dapat dirinci per jenis pemeriksaan), penolakan wadah (angka dan rincian alasan), waktu penyelesaian (per disiplin, cito dan rutin terpisah) |
| Disiplin yang belum dapat dihitung | Menampilkan **teks** `notCountableReason` — **tidak pernah** angka 0 |
| Angka kosong | Persentase atau rata-rata yang kosong ditulis *"—"* beserta sebabnya (nol wadah diputuskan, nol hasil dirilis) |
| Cito tanpa batas waktu | `withoutLimitCount` terbaca sebagai *"… pemeriksaan cito belum punya batas waktu"* |
| Unduh | Satu tombol per laporan, **tampil hanya** bagi pemegang `LabOperationalReport : Export`; berkas CSV dari backend disimpan apa adanya |
| Privasi | **Nol** daftar pasien, **nol** tautan dari angka ke daftar pasien |

### Aksi per peran

| Peran | Buka | Unduh |
|---|:---:|:---:|
| Kepala instalasi, manajemen (`Read` + `Export`) | Ya | Ya |
| Pemegang `Read` saja | Ya | Tidak — tombol tidak tampil; `403` bila dipaksa |
| Selain itu | Tidak — menu tidak tampil; `403` bila dibuka langsung | Tidak |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Per laporan, tanpa mengosongkan laporan lain |
| Kosong | Kalimat bersebab — misalnya *"Tidak ada hasil yang dirilis pada periode ini."* |
| Galat `400`/`422` | Pesan backend pada penyaring periode |
| Galat `403` | Pesan tidak berwenang; nol angka |
| Unduhan gagal | Pesan pada tombol; permintaan ulang tidak menggandakan unduhan yang berhasil |

### Berkas yang terdampak

Lokasi mengikuti `rules/frontend/frontend-architecture.md`; **nama berkas `DEV_DISCRETION`**.

| Berkas | Status |
|---|---|
| `src/app/health-services/laboratory-management/lab-operational-reports/page.jsx` | Baru — route mengikuti konvensi `LAB-FE-001` |
| `src/components/view/health-services/laboratory-management/lab-operational-reports/` | Baru — komposisi tiga laporan |
| `src/lib/hooks/health-services/laboratory-management/` hook laporan beserta **berkas aturan murni** | Baru — pemformatan persen, menit, dan keadaan *belum dapat dihitung* sebagai fungsi yang dapat diuji |
| `src/lib/services/health-services/laboratory-management/lab-operational-report.service.js` | Baru — tiga baca, tiga unduh (`responseType: blob`) |
| Pendaftaran menu Laboratorium | Diperbarui — satu butir *Laporan Operasional*, tampil hanya bagi pemegang `Read`, lewat **`requiredPermission: { resource: "LabOperationalReport", action: "Read" }`** yang disaring `filterMenuItemsByPermission` (FE-BD-006, fail-closed). **Bukan** properti `permission: "…:Read"` yang dipakai butir Hemodialisa sejak `2083ff36a..696a906a6` — pada `696a906a6` properti itu **tidak dibaca** fungsi mana pun, sehingga butirnya tetap tampil bagi semua orang (impact scan 2026-09-28) |

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Teks *belum dapat dihitung*, nol angka 0 bagi disiplin tanpa rilis | `ARCH-GAP-LAB-11` — ✅ **disetujui 2026-09-28** bersama kontrak (23.10 butir 6) |
| Nol daftar pasien | A7.12 — ✅ **disetujui 2026-09-28** bersama kontrak (23.10 butir 6) |
| **Letak menu** | ✅ **Disetujui 2026-09-28** (23.10 butir 8): **butir baru *Laporan Operasional* pada menu Laboratorium**, tampil hanya bagi pemegang `LabOperationalReport : Read`. **Bukan** bagian di halaman *Ringkasan Laboratorium* |
| Tab, kartu, atau susunan bertumpuk untuk tiga laporan; grafik atau tabel; format menit (*70 menit* atau *1 jam 10 menit*) | `DEV_DISCRETION` |

### Yang TIDAK dibangun

| Yang ditolak | Alasan |
|---|---|
| Pembentukan berkas di layar | Unduhan wajib tercatat (A7.9) — hanya backend yang tahu unduhan terjadi |
| Grafik tren antarperiode | Tidak diminta `LAB-DEC-159` |
| Delapan laporan lain | `S16b` — `DEC-LAB-025` |

## Amandemen 2026-09-30 — Urutan langkah kiosk Pasien Lama (`KSK-OQ-004`)

Mencatat `KSK-DEC-002` dan `KSK-DEC-014` blueprint `kiosk` (Sukma Giri Pratama, `approved` 30 Sep 2026); rincian dan
daftar hal yang tidak berubah ada pada `00-interview-decisions.md` Amendment Pass putaran 20.

| Layar | Sebelum (`FE-LAB-13`) | Sesudah (`FE-KSK-007`) |
|---|---|---|
| Kiosk Pasien Lama — pilihan Poliklinik / Laboratorium + pertanyaan surat dokter | Langkah pertama, sebelum Identifikasi | Langkah ketiga, sesudah Identifikasi dan Review Data |
| Kiosk Pasien Lama — pembentukan sesi `scan-result` | Saat kartu dipindai di Identifikasi | Tepat sekali saat Tujuan Layanan dipilih; Identifikasi tidak membentuk sesi |
| Pendaftaran pasien laboratorium (`FE-LAB-14`) | Membaca sesi bertujuan Laboratorium yang belum terpakai | Tidak berubah |

Layar milik Laboratorium tidak berubah; yang berpindah hanya langkah di alur kiosk milik `registration-management`.


## Pencatatan susulan 2026-10-07 — Menu dan aksi alur kerja v1 (amendment pass putaran 22)

Putaran 22 (`LAB-DEC-188`..`LAB-DEC-192`) dikerjakan `FE-LAB-46`..`FE-LAB-49` tanpa amandemen dokumen ini,
karena nol kontrak berubah. Bagian ini menutup coverage gap tersebut. **Tabel 10.2 di atas dibiarkan sebagai
jejak keadaan lama**; yang berlaku adalah tabel di bawah.

### Peta butir menu Laboratorium yang berlaku (BR-137, `LAB-FE-031`)

| Urutan | Butir menu | Route | Disaring sidebar menurut izin |
|---:|---|---|---|
| 1 | Beranda | `.../overview` | Tidak |
| 2 | Penerimaan Sampling/Specimen | `.../lab-specimen-receptions` | Tidak |
| 3 | Pendaftaran Pasien Laboratorium | `.../lab-patient-registrations` | Tidak |
| 4 | Daftar Pasien Lab Patologi Klinik | `.../lab-monitoring/clinical-pathology` | Tidak |
| 5 | Daftar Pasien Lab Patologi Anatomi | `.../lab-monitoring/anatomic-pathology` | Tidak |
| 6 | Daftar Pasien Lab Mikrobiologi | `.../lab-monitoring/microbiology` | Tidak |
| 7 | Daftar Kerja Laboratorium | `.../lab-worklists` | Tidak |
| 8 | Pantau Keterlambatan Cito | `.../lab-worklists/cito-overdue` | Tidak |
| 9 | Antrean Validasi | `.../lab-worklists/validation-queue` | Tidak |
| 10 | **Laporan** (grup) → Laporan Penerimaan; Laporan Operasional | `.../lab-reception-reports`; `.../lab-operational-reports` | Laporan Operasional saja — `requiredPermission` `LabOperationalReport : Read` |
| 11 | Tarif Laboratorium | `.../lab-tariffs` | Tidak |
| 12 | Master Data (grup) | tidak berubah | Sebagian butir di dalamnya |

### Aksi baris pada ketiga daftar (BR-136, `LAB-FE-030`)

| Aksi | Daftar | Dapat ditekan bila | Task |
|---|---|---|---|
| Terima Sampling | Ketiganya | Pesanan belum selesai/batal — **hanya** membuka layar Wadah | `FE-LAB-47` |
| Proses Pemeriksaan | Ketiganya | `Accepted` (dan, sesudah BR-138, sudah dikonfirmasi) + `LabOrder : Process` | `FE-LAB-47` |
| Selesaikan | PK dan Mikrobiologi | `InProcess` + `resultProgress` `AllReleased` atau kosong + `LabOrder : Process` | `FE-LAB-48` |
| Tahan/Lanjutkan | — | Tidak ada (`LAB-DEC-190`) | — |

## Amandemen 2026-10-07 — Konfirmasi dan Proses Pemeriksaan mengikuti urutan v1 (BR-138)

| Field | Nilai |
|---|---|
| Status | **`draft`** — kontraknya (`r40`/`r8`/`r17`/revision 13) masih usulan `LAB-REQ-016` |
| Keputusan | `LAB-DEC-193`..`LAB-DEC-197`, `LAB-FE-033`; `AC-283`..`AC-288` |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) — memuat `FE-LAB-46`..`FE-LAB-49` |

### Keadaan frontend saat dirancang

| Hal | Hari ini | Bukti |
|---|---|---|
| Konfirmasi dapat ditekan | Hanya `Requested` yang belum dikonfirmasi | `lab-confirmation-rules.js#canConfirmOrder` |
| Proses Pemeriksaan dapat ditekan | `Accepted` saja, tanpa melihat konfirmasi | `lab-order-process-rules.js#resolveStartProcessAction` (`FE-LAB-47`) |
| Izin yang dibaca | `LabOrder : Process` untuk Proses dan Selesaikan; **nol** untuk Konfirmasi | `use-lab-monitoring.jsx` |
| Jejak konfirmasi pada baris | `confirmedAt`, `confirmedByName`, `examinerDoctorName` sudah ada | `LabMonitoringItemResponse` |

### Kebutuhan layar

1. Ketiga daftar pasien lab: **Konfirmasi** dapat ditekan pada `Requested` **dan** `Accepted` yang belum
   pernah dikonfirmasi; redup beralasan selainnya.
2. **Proses Pemeriksaan** dapat ditekan hanya pada `Accepted` yang **sudah dikonfirmasi**; pada `Accepted`
   yang belum dikonfirmasi redup dengan alasan yang menunjuk Konfirmasi.
3. Sesudah Konfirmasi berhasil pada pesanan `Accepted`, baris **tetap** *Diterima*; kolom Konfirmasi terisi
   dan Proses Pemeriksaan menjadi dapat ditekan — seluruhnya dari jawaban `200`, bukan tebakan.
4. Penolakan `409` `VAL-151` (daftar basi) ditampilkan di dialog Proses dengan pesan backend; baris tidak berubah.
5. Konfirmasi membaca izin `LabOrder : Confirm`; Proses dan Selesaikan tetap `LabOrder : Process`.

### Aksi per peran

| Jabatan | Konfirmasi | Proses | Selesaikan | Batalkan |
|---|:---:|:---:|:---:|:---:|
| Analis Laboratorium | Ya | Ya | Ya | Redup/tersembunyi — `LAB-OPEN-052` |
| Dokter Umum (pembuka daftar) | Redup — tanpa `Confirm` | Redup | Redup | Ya |

### Penanganan keadaan

| Keadaan | Yang dilihat petugas |
|---|---|
| `Accepted` belum dikonfirmasi | Konfirmasi aktif; Proses redup: *"Konfirmasi pesanan ini lebih dulu."* (bunyi `DEV_DISCRETION`) |
| `Accepted` sudah dikonfirmasi | Konfirmasi redup *sudah dikonfirmasi*; Proses aktif |
| `InProcess` tanpa konfirmasi | Konfirmasi redup; Selesaikan mengikuti `AC-278` — tidak menunggu konfirmasi |
| Dua petugas mengonfirmasi bersamaan | Yang kalah menerima `409` `VAL-70` di dialog Konfirmasi; baris tidak berubah |

### Berkas yang terdampak

| Berkas | Perubahan |
|---|---|
| `src/lib/hooks/.../lab-confirmation-rules.js` | `canConfirmOrder` menerima `Accepted` yang belum dikonfirmasi; bunyi alasan nonaktif |
| `src/lib/hooks/.../lab-order-process-rules.js` | `resolveStartProcessAction` mensyaratkan `isOrderConfirmed`; petunjuk baru |
| `src/lib/hooks/.../use-lab-monitoring.jsx` | `usePermission("LabOrder", "Confirm")` |
| `src/components/view/.../lab-monitoring-table-columns.jsx` | Butir Konfirmasi membaca keadaan dan izin baru |
| Uji unit `lab-confirmation-rules.test.mjs`, `lab-order-process-rules.test.mjs` | Diperbarui sesuai aturan baru |

Nol route, nol menu, nol komponen baru.

### Wewenang keputusan tampilan

`LAB-FE-033`: pola nonaktif beralasan `FE-LAB-15`/`FE-LAB-47`; bunyi petunjuk, urutan butir, dan ikon
`DEV_DISCRETION`. Yang **tidak** boleh: Konfirmasi dapat ditekan pada pesanan yang sudah dikonfirmasi atau
`InProcess`; Proses dapat ditekan sebelum dikonfirmasi; baris berpindah ke *Dikonfirmasi* saat mengonfirmasi
pesanan *Diterima*.

### Yang TIDAK dibangun

| Yang tidak dibangun | Alasan |
|---|---|
| Opsi *langsung proses* di pop-up Konfirmasi | Ditunda `LAB-DEC-188` |
| Centang *sampling diterima* di pop-up Konfirmasi (v1) | Penerimaan sampel tetap lewat layar Wadah (`LAB-DEC-191`) |
| Status atau lencana baru | `LAB-DEC-195` |

## Amandemen 2026-10-07 (kedua) — Daftar dokter pemeriksa bagi pengonfirmasi (BR-139)

| Field | Nilai |
|---|---|
| Status | **`draft`** (artefak kerja) — kontraknya (`r41`, revision 14) **`approved`** 2026-10-07 lewat `LAB-REQ-017` |
| Keputusan | `LAB-DEC-200`..`LAB-DEC-203`, `LAB-FE-034`; `AC-289`..`AC-293` |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) + working tree `FE-LAB-50` |
| Sumber | [`FE-LAB-50.md`](task/report/frontend/FE-LAB-50.md) bagian 8 — T1 dan T2 |

### Keadaan frontend saat dirancang

| Hal | Hari ini | Bukti |
|---|---|---|
| Sumber pilihan dokter pemeriksa | `useSelectResource("doctors")` → `GET /v1/corporate/human-resource/master-data/doctors/options` (SDM, `KioskRead`) → `403` bagi analis | `use-lab-monitoring.jsx` (`examinerSelect`); `hr-select-resources.js` (`doctors`) |
| Komponen pemilih | `ResourceFilterSelect` server-side, `refetchOnOpen` | `lab-monitoring-view.jsx` dialog Konfirmasi |
| Nilai awal | Kosong (`examinerDoctorId = ""`) | `use-lab-monitoring.jsx` |
| Pembaruan baris sesudah `200` | Reducer menyalin `orderStatus`, `confirmedAt`, `confirmedByName`, `examinerDoctorName` dari jawaban — jawaban hari ini membawa ketiganya kosong (T1) | `lab-monitoring-slice.jsx` |

### Kebutuhan layar

1. Pemilih *Dokter Pemeriksa* di dialog Konfirmasi ketiga daftar pasien lab memuat dari
   `GET /v1/health-services/laboratory-management/lab-orders/examiner-doctor-options` (`r41` 36.3), **bukan** dari
   daftar dokter SDM.
2. Alamat itu didaftarkan **satu kali** pada registry pilihan Pelayanan Kesehatan
   (`health-service-select-resources.js`, berdampingan dengan `labOrganisms`), lalu dipakai lewat
   `useSelectResource` — pola yang sudah ada; nol pengambilan tersendiri di slice.
3. Label butir: `fullName`; kode: `doctorCode`; keterangan: `specialistName`. Pencarian dikirim ke server.
4. Dialog dibuka dengan pilihan **kosong** (`LAB-FE-034`); Simpan tetap redup sampai dokter dipilih (`AC-95`).
5. Sesudah Konfirmasi `200`, baris diperbarui dari jawaban yang kini membawa jejak konfirmasi (`r41` 36.4) — nol
   perubahan reducer. Hasil: baris *Diterima* langsung menampilkan kolom Konfirmasi dan Proses dapat ditekan.

### Aksi per peran

| Jabatan | Memuat daftar dokter | Konfirmasi |
|---|:---:|:---:|
| Analis Laboratorium (`LabOrder : Confirm`) | Ya | Ya |
| Pengguna tanpa `LabOrder : Confirm` | Tidak — butir Konfirmasi sudah redup (`FE-LAB-50`), dialog tidak dibuka | Tidak |

### Penanganan keadaan

| Keadaan | Yang dilihat petugas |
|---|---|
| Daftar sedang dimuat | *"Memuat dokter..."* di pemilih (perilaku `ResourceFilterSelect`) |
| Pencarian tanpa hasil | *"Dokter tidak ditemukan"* |
| `403` saat memuat (izin dicabut sesudah layar dibuka) | Pesan kosong/galat pemilih; Simpan tetap redup. Backend tetap penjaga terakhir |
| Dokter dinonaktifkan sesudah dipilih | Simpan → `422` `VAL-73` tampil di dialog (perilaku `FE-LAB-15`) |
| Jawaban `200` tanpa jejak konfirmasi (backend lama) | Baris tetap benar sesudah muat ulang — itulah alasan rilis serempak (`LAB-DEC-202`) |

### Berkas yang terdampak

| Berkas | Perubahan |
|---|---|
| `src/lib/hooks/select/health-service/health-service-select-resources.js` | Entri baru, mis. `labExaminerDoctors` — `endpoint`, `valueKey: "id"`, `labelKeys: ["fullName", "doctorCode"]`, `codeKeys: ["doctorCode"]`, `descriptionKeys: ["specialistName"]` |
| `src/lib/hooks/health-services/laboratory-management/use-lab-monitoring.jsx` | `examinerSelect` memakai entri baru |
| Uji unit | Registry menunjuk endpoint Lab, bukan alamat SDM |

Nol komponen, route, menu, atau slice baru.

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Nilai awal kosong | `LAB-FE-034` — keputusan produk |
| Isi daftar (dokter aktif, tanpa penyaring) | `LAB-DEC-200` |
| Bentuk kotak pilih, teks muat/kosong, susunan label | `DEV_DISCRETION` mengikuti `ResourceFilterSelect` yang sudah ada |

### Yang TIDAK dibangun

| Hal | Alasan |
|---|---|
| Mendahulukan dokter lab seperti v1 | `LAB-DEC-200` |
| Mengisi otomatis dokter pemberi instruksi atau pilihan terakhir | `LAB-FE-034` |
| Memuat ulang daftar pantau sesudah Konfirmasi sebagai tambalan T1 | Diperbaiki di sumbernya (`LAB-DEC-203`) |

## Amandemen 2026-10-08 — Beranda Lab mengikuti susunan v1 (BR-140)

| Field | Nilai |
|---|---|
| Status | **`draft`** (artefak kerja) — kontraknya (`LAB-API-v1` `r44`, `LAB-VAL-v1` `r20`, `LAB-PERM-v1` revision 16) **`approved`** 2026-10-08 lewat `LAB-REQ-021`, termasuk butir 11 (letak kartu rentang lama) |
| Keputusan | `LAB-DEC-204`..`LAB-DEC-211`, `LAB-FE-035`; `AC-294`..`AC-301` |
| Frontend SHA | `9bd8b96fe` (branch `YogaV2`) — nol berkas Beranda berubah sejak `f6f23352e` |
| Rujukan alur | Beranda v1 `C:\Users\Admin\QuilvianSystemFrontendDev\src\components\view\laboratorium\dashboard-laboratorium.jsx` (baca-saja, F25-1) — rujukan susunan, **bukan** gaya |
| Backend | `02-backend-architecture.md` bagian 28 |

### Keadaan frontend saat dirancang

| Hal | Hari ini | Bukti |
|---|---|---|
| Route dan menu | `/health-services/laboratory-management/overview`, label *Beranda* (BR-137) | `menu-items.jsx:1722`; `app/.../overview/page.jsx` |
| Isi | `Hero` *Beranda* + tombol muat ulang; `SummaryCards` lima kartu dari `summary` (Total, tiga disiplin, Tanpa Disiplin); catatan waktu muat; `DataFilter` dua tanggal; tabel *Rekap Status Pesanan* | `laboratory-overview-view.jsx` |
| State | `lab-order-slice` (`summary`, `summaryLoading`, `summaryError`, `summaryLoadedAt`); muat ulang saat jendela kembali difokus bila data > 60 detik | `use-laboratory-overview.jsx` |
| Akses | `AccessDeniedGate` membaca galat `summary` | F25-4 |
| Pustaka grafik terpasang | `react-apexcharts` (dipakai Dasbor Rawat Inap V2 lewat `next/dynamic`), juga `recharts`, `chart.js`, `echarts` | `inpatient-dashboard-widgets.jsx`; `package.json` |
| Label status dan disiplin | `lab-order-constants.jsx` (status), `LAB_DISCIPLINE_LABEL` (disiplin) | — |
| Halaman pesanan tujuan klik | `/health-services/laboratory-management/lab-orders/{id}` — `LabOrderDetailView`, dijaga `LabOrder : Read` | `app/.../lab-orders/[slug]/page.jsx` |

### Susunan layar (urutan wajib BR-140 butir 1, `LAB-FE-035`)

| No | Bagian | Isi | Sumber data |
|---:|---|---|---|
| 1 | **Hero** | Judul *Beranda* (BR-137), eyebrow modul, deskripsi singkat; tombol **Perbarui Data**; teks *Data dimuat pukul HH.mm WIB* | — |
| 2 | **Hari ini** — empat kartu | *Pesanan hari ini* · *Menunggu* · *Selesai* (angka + `completionPercent`%) · *CITO* | `dashboard/today` |
| 3 | **Fokus operasional** — empat kartu | *Total pesanan tercatat* · *Hasil menunggu validasi* · *Jenis laboratorium* (`n` dari 3) · *Tingkat penyelesaian* (`completionPercent`%, hari ini) | `dashboard/today` + `activeDisciplineCount` dari `dashboard/yearly` |
| 4 | **Pemilih tahun** + grafik *Jumlah pemeriksaan per disiplin* | Tiga batang PK, PA, Mikro; *Belum tergolong* hanya tampil bila > 0 | `dashboard/yearly` |
| 5 | Grafik **Sebaran** | Lingkaran/donat proporsi ketiga disiplin pada tahun yang sama | `dashboard/yearly` |
| 6 | Grafik **Tren pesanan bulanan** | Dua seri — tahun terpilih dan tahun sebelumnya — Januari sampai Desember | `dashboard/yearly` |
| 7 | Tabel **Pesanan terbaru** | No. RM · Nama Pasien · Pemeriksaan · Disiplin · Status · Waktu Diminta; maks. 10 baris; **tanpa** halaman, penyaring, maupun pengurutan oleh pengguna | `dashboard/recent-orders` |
| 8 | Panel **Kesiapan operasional** | Waktu data terakhir dimuat; ringkasan progres hari ini (mis. *"3 dari 12 pesanan selesai · 8 menunggu · 2 CITO"*); tombol **Perbarui Data** | `dashboard/today` |
| 9 | **Rekap Status Pesanan** (sudah ada) | Kelima kartu rentang yang ada **dipindah ke dalam bagian ini**, bersama `DataFilter` dua tanggal dan tabel status — perilakunya tidak berubah | `summary` |

**Kenapa kartu rentang lama dipindah, bukan dibuang.** Kelima kartu itu bagian dari rekap per rentang tanggal yang
diputuskan dipertahankan (`LAB-DEC-204`). Bila tetap di atas, Beranda menampilkan dua deret kartu disiplin dengan dua
arti berbeda (30 hari menurut waktu dibuat vs. tahun menurut waktu diminta) berdampingan.

**Pemilih tahun:** satu pemilih untuk bagian 4–6 (`LAB-DEC-206`); bawaan tahun berjalan; pilihan tahun berjalan dan
empat tahun sebelumnya (`DEV_DISCRETION`, di dalam batas `VAL-154`). Mengganti tahun **hanya** memuat ulang
`dashboard/yearly`.

**Klik baris pesanan terbaru** membuka `/health-services/laboratory-management/lab-orders/{labOrderId}` (`LAB-DEC-209`).

### Aksi per peran

| Jabatan | Membuka Beranda | Perbarui Data | Klik pesanan terbaru |
|---|:---:|:---:|:---:|
| Pemegang `LabOrder : Read` (analis, kepala instalasi, dokter penanggung jawab) | Ya | Ya | Ya — halaman tujuan dijaga izin yang sama |
| Tanpa `LabOrder : Read` | **Akses Ditolak** (`AC-301`) | — | — |

Kartu *Hasil menunggu validasi* **hanya angka** — tanpa tautan ke Antrean Validasi (`LAB-DEC-208`); pemegang
`LabOrder : Read` belum tentu memegang `LabWorklist : Read`.

### Data, state, dan cache

| Hal | Aturan |
|---|---|
| Layanan API | Tiga fungsi baru di `lab-order.service.js` (base URL sama dengan `summary`): `getLabDashboardToday`, `getLabDashboardYearly({ year })`, `getLabDashboardRecentOrders` |
| State | Slice baru `lab-dashboard-slice.jsx` dengan **tiga keadaan terpisah** (`today`, `yearly`, `recentOrders`), masing-masing `data`, `loading`, `error`, `errorStatus`, `loadedAt`; ditambah `selectedYear`. `summary` tetap di `lab-order-slice` |
| Hook | `use-laboratory-overview.jsx` diperluas, atau hook baru `use-laboratory-dashboard.jsx` dipakai berdampingan — `DEV_DISCRETION` |
| Perbarui Data | Memuat ulang **keempat** sumber (`today`, `yearly` tahun terpilih, `recentOrders`, `summary`) sekaligus; tombol redup selama salah satu masih dimuat (cegah tekan ganda) |
| Data basi | Aturan 60 detik yang sudah ada berlaku untuk keempat sumber saat jendela kembali difokus |
| Realtime | **Tidak ada** (`LAB-DEC-210`); tidak memakai klien SignalR |
| Waktu muat | Diambil dari waktu terlama di antara sumber yang berhasil; ditulis dalam WIB |

### Penanganan keadaan

| Keadaan | Yang dilihat petugas |
|---|---|
| Memuat pertama kali | Kerangka kartu/grafik/tabel per bagian (`SummaryCards loading`, `DataTable loading`) |
| Satu sumber gagal (`500`, jaringan) | **Hanya bagian itu** menampilkan panel galat + *Coba lagi*; bagian lain tetap berisi (`AC-300`). Contoh: `yearly` gagal → bagian 4–6 dan kartu *Jenis laboratorium* bergalat, kartu hari ini dan tabel terbaru tetap tampil |
| `403` dari sumber mana pun | Seluruh halaman → `AccessDeniedGate` (keempat sumber dijaga izin yang sama) |
| `422` `VAL-154` | Tidak terjadi lewat pemilih; bila terjadi, pesan backend tampil di bagian tahunan |
| Semua angka 0 | Kartu menampilkan 0; grafik menampilkan keadaan kosong *"Belum ada pemeriksaan pada tahun 2024"*; tabel terbaru kosong *"Belum ada pesanan laboratorium"* |
| `completionPercent` saat 0 pesanan | *Selesai 0 (0%)* — bukan `NaN` |
| `discipline` kosong | *Belum tergolong* |
| `patientName`/`medicalRecordNumber` kosong | Tanda `-` |

### Privasi, aksesibilitas, responsif

| Hal | Aturan |
|---|---|
| Privasi | Tabel terbaru memuat nama dan No. RM — setara Daftar Pasien Lab. Nol data pasien di kartu, grafik, judul tab, maupun log konsol |
| Aksesibilitas | Setiap grafik punya judul teks dan angka yang dapat dibaca tanpa warna (label data atau legenda berangka); kartu memakai teks, bukan warna saja; baris tabel dapat dibuka dengan papan ketik |
| Responsif | Kartu membungkus ke baris berikut; grafik selebar layar pada ponsel; tabel memakai gulir horizontal `DataTable` |

### Berkas yang terdampak

| Berkas | Status | Perubahan |
|---|---|---|
| `src/components/view/health-services/laboratory-management/laboratory-overview/laboratory-overview-view.jsx` | Diperbarui | Susunan 1–9 |
| `src/components/view/health-services/laboratory-management/laboratory-overview/laboratory-overview-recent-columns.jsx` | Baru | Kolom tabel pesanan terbaru |
| `src/components/view/health-services/laboratory-management/laboratory-overview/laboratory-overview-charts.jsx` | Baru | Tiga grafik, `react-apexcharts` lewat `next/dynamic` (`ssr: false`) — pola Dasbor Rawat Inap V2 |
| `src/lib/hooks/health-services/laboratory-management/use-laboratory-overview.jsx` | Diperbarui | Memuat keempat sumber; Perbarui Data; data basi |
| `src/lib/hooks/health-services/laboratory-management/laboratory-dashboard-rules.js` | Baru | Fungsi murni: kartu, persentase, ringkasan progres, deret grafik, baris tabel |
| `src/lib/state/slice/health-services/laboratory-management/lab-dashboard-slice.jsx` | Baru | Tiga keadaan terpisah; didaftarkan di store |
| `src/lib/services/health-services/laboratory-management/lab-order.service.js` | Diperbarui | Tiga fungsi GET |
| `src/lib/constants/health-services/laboratory-management/laboratory-constants.jsx` | Diperbarui | Label kartu dan teks keadaan |
| `src/style/health-services/laboratory-management/laboratory-overview/laboratory-overview.module.css` | Diperbarui | Tata letak bagian, memakai token tema V2 |
| `tests/unit/laboratory-dashboard-rules.test.mjs` | Baru | Persentase 0/25%, ringkasan progres, 12 bulan, disiplin kosong, `procedureNames` digabung |

Nol route, nol menu, nol izin baru. Nama berkas baru `DEV_DISCRETION`.

### Wewenang keputusan tampilan

| Hal | Wewenang |
|---|---|
| Urutan dan isi bagian 1–9 | `LAB-DEC-204`, `LAB-FE-035` — keputusan produk |
| Arti setiap angka | `LAB-DEC-205`..`LAB-DEC-209`; rinciannya `LAB-REQ-021` |
| Letak kelima kartu rentang lama di dalam bagian Rekap | **Disetujui** 2026-10-08 — `LAB-REQ-021` butir 11 |
| Jenis grafik (batang, donat, garis/area), warna, ikon, animasi, jumlah pilihan tahun | `DEV_DISCRETION` di dalam tema V2 (`LAB-FE-035`) |
| Gaya CSS v1, indikator koneksi realtime v1 | **Tidak** dipakai (`LAB-FE-035`, `LAB-DEC-210`) |

### Yang TIDAK dibangun

| Hal | Alasan |
|---|---|
| Kartu *Petugas Laboratorium* | Diganti *Hasil menunggu validasi* (`LAB-DEC-208`) |
| Tabel *Data booking* berhalaman v1 | 10 terbaru tanpa halaman (`LAB-DEC-209`); daftar lengkap ada di Daftar Pasien Lab |
| Status koneksi dan pembaruan otomatis | `LAB-DEC-210` |
| Lencana CITO di tabel terbaru | Tidak diminta `LAB-DEC-209`; lencana daftar pasien juga sedang bercacat (`02-backend-architecture.md` 28.8) |

## Pencatatan susulan 2026-10-14 — Kolom tabel dan halaman hasil mengikuti v1 (`r47`, `r48`)

**Wewenang:** `LAB-EVD-013` (paritas v1); `LAB-REQ-024` butir 2–3 (susunan kolom *"samakan persis v1"*, *Terkirim ke Pasien*
berisi "Belum Terkirim"); `LAB-REQ-025` (kartu halaman hasil). Kodenya sudah ada lebih dulu (FE `9aba9929d`, 2026-10-13).
Nol route, nol menu, nol izin baru.

### Layar yang berubah

| Layar | Perubahan |
|---|---|
| Daftar Pasien Lab PK, PA, Mikro | Kolom v1: Order (CITO ditandai di sini), Tanggal (Sampling/Pemeriksaan), Pasien (beserta email), Nama Pemeriksaan (seluruh daftar terpesan), Kunjungan / Poli, Penjamin, User Order. **Dicabut:** Wadah Layak, Kesegeraan, Diminta. Kolom *Keadaan Order* Mikro (`FE-LAB-43`) tetap |
| Hasil dan Riwayat PK, PA, Mikro | Kolom Email, Poliklinik, Selesai Pemeriksaan; *Terkirim ke Pasien* berisi "Belum Terkirim" sampai layanan WhatsApp berdiri |
| Halaman hasil PK, Mikro, PA | Kartu *Informasi Pasien* dan *Informasi Pemeriksaan* bersusunan v1, termasuk Penanggung Jawab Analis dan Dokter Konfirmator |
| Penerimaan Sampling/Specimen | Bagian pemeriksaan dan pencarian pasien terdaftar bersusunan v1 |

### Berkas

| Berkas | Keadaan |
|---|---|
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-result-v1-layout.jsx` | Baru — kartu informasi halaman hasil |
| `src/lib/hooks/health-services/laboratory-management/lab-result-v1-rules.js` | Baru — fungsi murni isian kartu |
| `src/lib/hooks/health-services/laboratory-management/lab-monitoring-rules.js` | Baru — fungsi murni kolom v1 |
| `src/components/view/health-services/laboratory-management/lab-specimen-receptions/lab-reception-examination-section.jsx` | Baru |
| `src/lib/hooks/health-services/laboratory-management/lab-reception-rules.js`, `use-lab-reception-patient-lookup.jsx` | Baru |
| `src/components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-table-columns.jsx` | Diperbarui — kolom v1 |
| `lab-clinical-pathology-result-view.jsx`, `microbiology/lab-microbiology-workspace-view.jsx`, `-result-form.jsx`, `-result-panel.jsx`, `anatomic-pathology/lab-pathology-report-view.jsx` | Diperbarui — memakai susunan v1 |
| `src/style/.../lab-monitoring/lab-result-v1.module.css`, `.../lab-specimen-receptions/lab-specimen-reception.module.css` | Baru |
| `tests/unit/lab-v1-parity-rules.test.mjs` | Baru — 20 uji, lulus 2026-10-14 |

### Yang TIDAK dibangun

| Hal | Alasan |
|---|---|
| Pengiriman hasil WhatsApp dan status konfirmasi dokter lewat WhatsApp | Menunggu layanan WhatsApp (`LAB-REQ-024` bagian 3) |
| Pemilih Unit Layanan bagi Analis pada Penerimaan Sampling | `service-units/options` `403` bagi Analis; keputusan izinnya belum diambil (temuan 2026-10-09) |

**Bukti:** peramban 54/54 dengan akun asli dr. Bima dan Gilang, 2026-10-14 — `roadmap/frontend-roadmap.md` bagian 0.3.

## Amandemen 2026-10-20 — Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`)

| Field | Nilai |
|---|---|
| Status | **`draft`** — kontrak `r49` dan letak menunya (32.10 no. 6) **disetujui 2026-10-20** |
| Slice | `S16b-1` Laporan Pembatalan Order & Pemeriksaan; `S16b-2` Statistik Pesanan Laboratorium |
| Masukan | decisions rev 115 (`LAB-DEC-230`..`249`); `LAB-DA-001` rev 11 bagian A8; `02-backend-architecture.md` bagian 32; `LAB-API-v1` `r49`, `LAB-PERM-v1` revision 17, `LAB-VAL-v1` `r21` — **ketiganya `draft`** |
| Frontend SHA | **`7fb1e1d3e`** (branch `YogaV2`) — sama dengan capability map rev 9 |
| Sifat | **Dua layar laporan baru** dan **satu halaman detail**; dua butir menu baru di grup *Laporan*; **nol** perubahan pada layar yang sudah ada |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Hubungan dengan laporan ini |
|---|---|---|
| *Laporan Operasional* `S16a` | `lab-operational-reports/` — `lab-operational-report-view.jsx`, `use-lab-operational-report.jsx`, `use-lab-operational-report-export.jsx`, `lab-operational-report.service.js` | **Pola** penyaring periode, izin unduh (`usePermission`), unduhan `blob`, galat `400`/`422`/`403` — dipakai ulang, **tidak** diubah |
| *Laporan Penerimaan* dan detailnya | `lab-reception-reports/` dan `lab-reception-reports/[slug]/` (`route-token.js`) | **Konvensi proyek** halaman detail laporan — dipakai bagi detail Laporan Pembatalan |
| Grup menu *Laporan* | `menu-items.jsx` `healthServicesLabReports` (BR-137) | Ditambah dua butir; `requiredPermission` dibaca penyaring menu (`CAP-P22-16`) |
| Cetak dari layar | `react-to-print` ^3.1.1 (`print-resep-component.jsx#useReactToPrint`) | Dipakai ulang untuk Cetak/Print Preview |
| Pemilih tanggal | `FilterDatePicker` (`LAB-DEC-074`) | Periode |
| Aksi batal pemeriksaan/wadah | **Tidak ada, disengaja** (`VAL-13`, `lab-specimen-constants.jsx:15-19`) | **Tidak** dibuka (`LAB-DEC-247`) — `VAL-155` tidak menyentuh layar mana pun |

### Hierarki wewenang yang dipakai

| Tingkat | Yang diputuskan di tingkat itu |
|---|---|
| Keamanan/privasi/invariant | Identitas pasien hanya di Laporan Pembatalan; tidak ada di Statistik Pesanan (`AC-335`); dialog cetak hanya sesudah `POST /print-log` berhasil (`LAB-DEC-248`); tombol Unduh/Cetak hanya bagi pemegang `Export` |
| Brief produk yang disetujui | Kolom, penyaring, urutan, dan teks *Alasan tidak dicatat* (BR-151, BR-152, BR-153); label menu — **diajukan** (32.10 no. 6) |
| Konvensi proyek | Halaman detail terpisah dengan token rute (pola Laporan Penerimaan); penyaring dan unduhan pola `S16a`; `requiredPermission` pada menu |
| `DEV_DISCRETION` | Nama berkas, susunan komponen di dalam halaman, gaya tabel dan tata letak cetak dalam konvensi cetak proyek, ikon menu |

### Kebutuhan layar — Laporan Pembatalan

| Kebutuhan | Perilaku |
|---|---|
| Penyaring | Periode (wajib) · disiplin · jenis (*Order*/*Pemeriksaan*) · *Dibatalkan oleh* (pilihan dari `/cancelled-by-options` untuk periode terpilih) · unit layanan. Pesan `VAL-147`..`149` pada penyaring periode |
| Tabel | Dua belas kolom BR-151, urutan waktu batal terbaru di atas, berhalaman. Waktu ditampilkan **WIB** |
| Total | *Order n · Pemeriksaan n · Seluruhnya n* dari `totals` — **sama** di setiap halaman (`AC-332`) |
| *Alasan tidak dicatat* | `isReasonRecorded = false` → teks ***Alasan tidak dicatat*** yang dibedakan dari alasan sungguhan (bukan sel kosong) |
| Detail | Klik nama pemeriksaan (baris *Pemeriksaan*) atau No. order (baris *Order*) → halaman detail `GET /{historyId}`: informasi pemeriksaan dan order induk, daftar pemeriksaan dan wadah beserta statusnya, riwayat transisi |
| Unduh | Tombol **Unduh Excel** → `GET /export` (`blob`, `.xlsx`) — hanya bagi `LabCancellationReport : Export` |
| Cetak | Tombol **Cetak** → `POST /print-log` dengan penyaring aktif → **hanya bila berhasil**, buka pratinjau `react-to-print` atas isi yang sedang tampil; gagal → pesan *"Cetak belum dapat dicatat. Coba lagi."* dan pratinjau **tidak** terbuka (`AC-337`) |

### Kebutuhan layar — Statistik Pesanan

| Kebutuhan | Perilaku |
|---|---|
| Penyaring | Periode (wajib) · jenis kunjungan · unit layanan · disiplin |
| Tabel | Baris dikelompokkan **Jenis kunjungan → Unit layanan**; kolom per disiplin (*Pesanan*, *Pemeriksaan*) ditambah *Belum terklasifikasi* bila ada; baris *Sub Total* per jenis kunjungan dan baris *Total* |
| Keterangan titik hitung | Teks tetap di atas tabel: *"Dihitung menurut waktu pesanan diminta. Pesanan dan pemeriksaan yang dibatalkan atau gugur tidak dihitung — sama dengan Beranda."* (`LAB-DEC-242`, `LAB-DEC-246`) |
| Nama unit | Apa adanya dari respons — *Kamar Bersalin*, bukan *LABOR* (`LAB-DEC-243`) |
| Unduh / Cetak | Sama dengan Laporan Pembatalan, izin `LabOrderStatisticsReport : Export` |
| Privasi | **Nol** identitas pasien, **nol** tautan ke daftar pasien |

### Aksi per peran

| Peran | Buka | Detail | Unduh dan Cetak |
|---|:---:|:---:|:---:|
| Pemegang `Read` + `Export` laporan itu | Ya | Ya (Laporan Pembatalan) | Ya |
| Pemegang `Read` saja | Ya | Ya | **Tidak** — tombol tidak tampil; `403` bila dipaksa |
| Selain itu | Tidak — menu tidak tampil; `403` bila dibuka langsung | Tidak | Tidak |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Tabel memuat tanpa mengosongkan penyaring; tombol Unduh/Cetak nonaktif selama memuat |
| Kosong | Kalimat bersebab — *"Tidak ada pembatalan pada periode ini."* / *"Tidak ada pesanan pada periode ini."* |
| `400`/`422` | Pesan backend pada penyaring periode |
| `403` | Pesan tidak berwenang; nol baris |
| `404` detail | *"Peristiwa pembatalan tidak ditemukan."* dengan jalan kembali ke daftar |
| Unduhan gagal | Pesan di dekat tombol; menekan ulang tidak menggandakan unduhan yang sudah berhasil |
| Tekan Cetak dua kali cepat | Tombol nonaktif sampai `POST /print-log` menjawab — satu tekan, satu log |
| Data basi | Mengubah penyaring memuat ulang tabel dan total; detail selalu dimuat dari server |

### Berkas yang terdampak

Lokasi mengikuti `rules/frontend/frontend-architecture.md`; **nama berkas `DEV_DISCRETION`**.

| Berkas | Status |
|---|---|
| `src/app/health-services/laboratory-management/lab-cancellation-reports/page.jsx` (+ `[slug]/page.jsx`, `route-token.js`) | Baru — daftar dan detail, pola Laporan Penerimaan |
| `src/app/health-services/laboratory-management/lab-order-statistics-reports/page.jsx` | Baru |
| `src/components/view/health-services/laboratory-management/lab-cancellation-reports/` | Baru — daftar, detail, kolom tabel |
| `src/components/view/health-services/laboratory-management/lab-order-statistics-reports/` | Baru |
| `src/lib/hooks/health-services/laboratory-management/` — hook dua laporan, hook cetak bercatat, **berkas aturan murni** (format WIB, *Alasan tidak dicatat*, susun baris statistik) | Baru — aturan murni diuji `node --test` |
| `src/lib/services/health-services/laboratory-management/lab-cancellation-report.service.js`, `lab-order-statistics-report.service.js` | Baru — baca, detail, unduh (`responseType: blob`), `print-log` |
| `src/lib/constants/health-services/laboratory-management/` konstanta dua laporan | Baru |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui — dua butir di grup *Laporan*, masing-masing `requiredPermission: { resource: "<Resource>", action: "Read" }` (32.10 no. 6) |

### Uji yang dibutuhkan

| Uji | Isi |
|---|---|
| Aturan murni | *Alasan tidak dicatat*; format WIB pada batas hari (`AC-331`); penyusunan *Sub Total*/*Total*; kolom *Belum terklasifikasi* |
| Hook cetak | `POST /print-log` gagal → pratinjau tidak terbuka; berhasil → terbuka; tombol nonaktif selama menunggu |
| Menu | Butir tampil hanya bagi pemegang `Read` laporannya; `LabOperationalReport : Read` **tidak** menampilkannya |
| E2E (pola standalone) | Dua laporan dengan API tiruan; satu putaran nyata dengan akun dr. Bima bila izin sudah diberikan |

## Amandemen 2026-11-25 — Penjadwalan ulang pemeriksaan (`S20-1`)

| Field | Nilai |
|---|---|
| Status | **`draft`** — kontrak `r50` dan keenam butir 33.10 **disetujui 2026-11-25** |
| Slice | `S20-1` sisi Laboratorium. **`S20-2`** (pilihan tanggal pada layar dokter poli/IGD/Rawat Inap) **tidak** dirancang — `LAB-COORD-023` |
| Masukan | decisions rev 143 (`LAB-DEC-251`..`277`); `LAB-DA-001` rev 12 A9; `02-backend-architecture.md` bagian 33; `LAB-API-v1` `r50`, `LAB-PERM-v1` revision 18, `LAB-VAL-v1` `r22` — **ketiganya `draft`** |
| Frontend SHA | **`004524f4c`** (branch `YogaV2`) — sama dengan capability map rev 10 |
| Sifat | **Nol layar baru, nol menu baru.** Perluasan tiga layar yang ada: Daftar Pasien Lab (tiga disiplin), detail pesanan, kiosk *Konfirmasi Kehadiran* |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Hubungan |
|---|---|---|
| Daftar Pasien Lab (mode `worklist`) dan Hasil dan Riwayat (mode `results`) | `components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-view.jsx` (prop `mode`), `lab-monitoring-table-columns.jsx`; halaman `app/health-services/laboratory-management/lab-monitoring/*` dan `lab-result-history/*` | Kolom, penyaring periode, aksi baris |
| Bawaan penyaring bersama | `lib/constants/health-services/laboratory-management/lab-monitoring-constants.jsx:56` `dateCategory: "OrderDate"`, `dateCategoryOptions` | Bawaan **dibedakan per `mode`** (`LAB-DEC-277`) |
| Aturan penyaring | `lib/hooks/health-services/laboratory-management/lab-monitoring-rules.js:77-80` — kini hanya meneruskan `SamplingDate`/`ExaminationDate` | Ditambah `PlannedDate` dan `includeOverdue` |
| Dialog Batal pesanan beralasan | `lab-monitoring-slice.jsx#submitLabOrderCancellation`, `lab-cancellation-rules.js` | **Pola** dialog jadwal ulang (`LAB-DEC-267`) |
| Detail pesanan | `components/view/health-services/laboratory-management/lab-orders/detail/lab-order-detail-view.jsx` | Tanggal rencana, tombol, riwayat |
| Kiosk pasien lama | `components/view/kiosk/registration/old-patient/kiosk-old-patient-view.jsx`, `lib/hooks/kiosk/registration/use-kiosk-old-patient-registration.jsx:520-555` | Tampilkan tanggal rencana + penanda |
| Izin | `usePermission(resource, action)` (`lab-monitoring-table-columns.jsx:286-291`) | `usePermission("LabOrder", "Reschedule")` |

### Hierarki wewenang yang dipakai

| Tingkat | Yang diputuskan di tingkat itu |
|---|---|
| Keamanan/privasi/invariant | Tombol hanya bagi pemegang `LabOrder : Reschedule`; tombol **nonaktif beralasan** bila `canReschedule = false` — alasan **dari backend**, tidak dihitung ulang (`INV-67`); alasan jadwal ulang tidak ditampilkan di kiosk; kiosk tidak menolak (`LAB-DEC-266`) |
| Brief produk yang disetujui | Aksi baris Daftar Pasien Lab **dan** tombol di detail, keduanya dialog tanggal + alasan (`LAB-DEC-267`); kolom dan periode *Tanggal Rencana* bawaan **hanya** di Daftar Pasien Lab (`LAB-DEC-258`, `277`); penanda *Terlewat* (`LAB-DEC-260`); *Dijadwalkan ulang n kali* + riwayat di detail (`LAB-DEC-264`, `268`); kiosk *lebih awal*/*Terlewat* (`LAB-DEC-266`) |
| Konvensi proyek | Dialog beralasan pola Batal pesanan; penyaring tanggal `FilterDatePicker`; pesan galat dari `ApiResponse.message` |
| `DEV_DISCRETION` | Warna, ikon, label tombol, susunan isi dialog, bentuk tabel/daftar riwayat, letak kolom *Tanggal Rencana* di tabel, bentuk penanda *Terlewat* (lencana/teks) — dalam pola layar Lab (`LAB-DEC-267`) |

### Kebutuhan layar — Daftar Pasien Lab (mode `worklist`)

| Kebutuhan | Perilaku |
|---|---|
| Bawaan penyaring | `dateCategory = "PlannedDate"`, periode = hari ini, `includeOverdue = true`. Mode `results` **tetap** `OrderDate` |
| Pilihan periode | *Tanggal Order · Tanggal Sampling · Tanggal Pemeriksaan · **Tanggal Rencana*** — di kedua mode |
| Kolom | *Tanggal Rencana* (`dd-MM-yyyy`); penanda *Terlewat {n} hari* bila `isOverdue` |
| Aksi baris *Jadwal Ulang* | Tampil hanya bila `usePermission("LabOrder","Reschedule")`; aktif bila `canReschedule`, selain itu nonaktif dengan `rescheduleBlockReason` sebagai keterangan |
| Sesudah berhasil | Tutup dialog, notifikasi sukses, muat ulang daftar — pesanan pindah ke daftar tanggal barunya |

### Kebutuhan dialog *Jadwal Ulang* (dipakai daftar dan detail)

| Isian | Aturan layar (cermin kontrak, server tetap otoritatif) |
|---|---|
| Tanggal rencana saat ini | Baca saja |
| Tanggal baru | Wajib; pemilih tanggal menolak sebelum hari ini dan tanggal yang sama dengan saat ini (`VAL-157`, `VAL-158`) |
| Alasan | Wajib, teks bebas, maks. 1000 karakter; kosong/spasi → tombol Simpan nonaktif (`VAL-159`) |
| `version` | Dikirim dari data yang dimuat (33.10 no. 2, disetujui) |

### Kebutuhan layar — detail pesanan

| Kebutuhan | Perilaku |
|---|---|
| Ringkasan | *Tanggal Rencana*, penanda *Terlewat*, *Dijadwalkan ulang {n} kali* (`rescheduleCount`) |
| Tombol *Jadwal Ulang* | Aturan sama dengan aksi baris |
| Riwayat | Dimuat dari `GET /lab-orders/{id}/reschedules` saat bagian riwayat dibuka; kolom: tanggal lama → tanggal baru, alasan, pelaku, waktu WIB |

### Kebutuhan layar — kiosk *Konfirmasi Kehadiran*

| Kebutuhan | Perilaku |
|---|---|
| Setiap butir pesanan | Tampilkan *rencana {tanggal}*; tambahkan *(lebih awal)* bila `isEarly`, *(terlewat)* bila `isOverdue` |
| Konfirmasi | **Tidak berubah** — tetap jalan, nol tulis |

### Aksi per peran

| Peran | Daftar Pasien Lab | Detail | Kiosk |
|---|---|---|---|
| Analis (pemegang `Reschedule` lewat seeder) | Lihat + jadwal ulang | Lihat + jadwal ulang + riwayat | — |
| Kepala Instalasi (langkah rilis) | **Tidak dapat membuka** — tanpa `LabMonitoring : Read` | Lihat + jadwal ulang + riwayat | — |
| Pemegang `LabOrder : Read` saja (mis. dokter) | Sesuai izin daftar | Lihat + riwayat, **tanpa** tombol | — |
| Pasien di kiosk | — | — | Lihat tanggal rencana; konfirmasi |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat | Pola daftar/detail yang ada |
| Simpan sedang berjalan | Tombol Simpan nonaktif — cegah kirim ganda |
| `409` | Tampilkan pesan server **apa adanya** (mis. *Sampel sudah diambil…*), dialog tetap terbuka, daftar dimuat ulang — penanda baris ikut berubah |
| `422` | Pesan di bawah isian terkait |
| `403` | Pesan *akses ditolak*; sembunyikan tombol |
| Riwayat kosong | *Belum pernah dijadwalkan ulang* |
| Data basi | Sesudah `409` versi, muat ulang detail sebelum pengguna mencoba lagi |

### Berkas yang terdampak

| Berkas | Perubahan |
|---|---|
| `lib/services/health-services/laboratory-management/lab-order.service.js` | `rescheduleLabOrder(id, payload)`, `getLabOrderReschedules(id)` |
| `lib/state/slice/health-services/laboratory-management/lab-monitoring-slice.jsx` | Thunk jadwal ulang pola `submitLabOrderCancellation` |
| `lib/hooks/health-services/laboratory-management/lab-reschedule-rules.js` (**baru**) | Aturan layar dialog (tanggal minimum, alasan wajib, susun payload) — **tidak** menghitung kelayakan |
| `lib/hooks/health-services/laboratory-management/lab-monitoring-rules.js` | Teruskan `PlannedDate` dan `includeOverdue` |
| `lib/constants/health-services/laboratory-management/lab-monitoring-constants.jsx` | Opsi `PlannedDate`; bawaan per `mode` |
| `components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-view.jsx`, `lab-monitoring-table-columns.jsx` | Kolom, penanda, aksi baris |
| Dialog jadwal ulang (**baru**, nama `DEV_DISCRETION`) | Dipakai daftar dan detail |
| `components/view/health-services/laboratory-management/lab-orders/detail/lab-order-detail-view.jsx` | Ringkasan, tombol, riwayat |
| `components/view/kiosk/registration/old-patient/kiosk-old-patient-view.jsx` | Tanggal rencana + penanda |

### Uji yang dibutuhkan

| Uji | Isi |
|---|---|
| Unit (`node --import ./tests/helpers/register.mjs --test tests/unit/`) | `lab-reschedule-rules`: tanggal minimum, alasan kosong, payload; bawaan penyaring per `mode` |
| E2E (Playwright, API tiruan) | Aksi tampil/nonaktif/tersembunyi menurut izin dan `canReschedule`; dialog berhasil memuat ulang daftar; `409` menampilkan pesan server; Hasil dan Riwayat tetap `OrderDate`; kiosk menampilkan *lebih awal* |
| Peramban data asli | Lewat dev 3000 dengan akun Analis dan Kepala Instalasi, data uji izin tulis tersendiri |

## Amandemen 2026-11-27 — Penyerahan hasil kepada pasien (`S17-1`)

| Field | Nilai |
|---|---|
| Status | **`draft`** — kontrak `r51`, kedua belas butir 34.10, dan F-1 (a)/F-2 (a) **disetujui 2026-11-27** |
| Slice | `S17-1`. **`S17-2`** (halaman verifikasi QR publik) **tidak** dirancang — `LAB-COORD-015` |
| Masukan | decisions rev 147 (`LAB-DEC-278`..`298`); `LAB-DA-001` rev 13 A10; `02-backend-architecture.md` bagian 34; `LAB-API-v1` `r51`, `LAB-PERM-v1` revision 19, `LAB-VAL-v1` `r23` — **ketiganya `approved` 2026-11-27** |
| Frontend SHA | **`48680f6de`** (branch `YogaV2`) |
| Sifat | Perluasan dua layar yang ada (Hasil dan Riwayat tiga disiplin; halaman hasil); **satu tempat setelan baru** yang letaknya diminta diputuskan (butir F-1 di bawah) |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Hubungan |
|---|---|---|
| Hasil dan Riwayat (mode `results`) | `components/view/health-services/laboratory-management/lab-monitoring/lab-monitoring-table-columns.jsx#buildLabResultHistoryColumns` — kolom *Terkirim ke Pasien* statis *Belum Terkirim*, aksi *Kirim Hasil ke Pasien* nonaktif *"Belum tersedia…"* (`CAP-P34-16`) | Kolom membaca angka; aksi bergerbang |
| Halaman hasil | `components/view/health-services/laboratory-management/lab-monitoring/lab-result-v1-layout.jsx#LabResultV1ActionBar` — *Preview Hasil*/*Print Hasil* nonaktif (`CAP-P34-17`) | Diaktifkan |
| Buka WhatsApp | `utils/health-services/registration-management/priority-reservation/priority-reservation.utils.js#buildWhatsAppUrl` (`CAP-P34-13`) | **Dipakai ulang** dengan nomor dari backend — FE **tidak** menormalkan ulang |
| Unduh *blob* | `lib/hooks/finance/receivable/use-ar-payment-report.jsx` dkk. | Pola unduh PDF; nama berkas cadangan dari respons JSON (CORS tanpa `Content-Disposition`) |
| Setelan disiplin | `app/health-services/laboratory-management/master-data/lab-discipline-setting/`, `components/view/…/master-data/lab-discipline-setting/` | Calon letak setelan penyerahan (F-1) |
| Izin | `usePermission(resource, action)` | `LabPatientResult : Send/Print/Approve`, `LabPatientDeliverySetting : Read/Update` |

### Hierarki wewenang yang dipakai

| Tingkat | Yang diputuskan di tingkat itu |
|---|---|
| Keamanan/privasi/invariant | Gerbang **dari backend**, tidak dihitung ulang (`INV-73`); nomor tujuan dari backend, tanpa isian nomor (`LAB-DEC-282`); sandi tidak pernah ditampilkan; *Preview* bertanda air dibuat server; token QR tidak pernah sampai ke layar; nomor tersamar di ringkasan (34.10 no. 10) |
| Brief produk yang disetujui | Kolom *Terkirim ke Pasien* berisi angka + penanda *Perlu kirim ulang* (`LAB-DEC-283`, `285`); aksi *Kirim Hasil ke Pasien* di Hasil dan Riwayat (`LAB-DEC-068`); *Preview*/*Print Hasil* di halaman hasil (`LAB-DEC-287`); pilihan *Terkirim*/*Gagal* + alasan (`LAB-DEC-283`) |
| Konvensi proyek | Dialog beralasan pola Batal pesanan; pesan galat dari `ApiResponse.message`; unduh *blob* |
| `DEV_DISCRETION` | Bentuk dialog kirim (langkah-langkah atau satu dialog), label tombol, ikon, warna lencana *Perlu kirim ulang*, bentuk riwayat kirim/persetujuan — dalam pola layar Lab |
| Brief produk yang disetujui (2026-11-27) | **F-1 (a):** setelan penyerahan = bagian baru pada halaman *Setelan Disiplin*, tampil bagi `LabPatientDeliverySetting : Read`; **F-2 (a):** persetujuan kedua di halaman hasil order |

**F-1 — letak setelan penyerahan.** Pilihan: **(a)** bagian baru pada halaman *Setelan Disiplin* yang ada, tampil hanya
bagi `LabPatientDeliverySetting : Read` — **direkomendasikan**: satu tempat setelan per disiplin, nol menu baru;
**(b)** menu baru di bawah Data Induk Lab. **F-2 — letak persetujuan kedua.** Pilihan: **(a)** di halaman hasil order
(Kepala Instalasi tidak memegang `LabMonitoring : Read`, tetapi membuka hasil lewat detail pesanan) — **direkomendasikan**;
**(b)** daftar antrean persetujuan tersendiri — butuh endpoint daftar yang belum dirancang.

### Kebutuhan layar — Hasil dan Riwayat (mode `results`, PK dan Mikrobiologi)

| Kebutuhan | Perilaku |
|---|---|
| Kolom *Terkirim ke Pasien* | Angka `patientResultSentCount`; bila `patientResultNeedsResend` tampil penanda *Perlu kirim ulang*. Patologi Anatomi tetap *Belum Terkirim* |
| Aksi *Kirim Hasil ke Pasien* | Tampil hanya bila `usePermission("LabPatientResult","Send")`; aktif bila `patientDeliveryAvailable`, selain itu nonaktif dengan `patientDeliveryBlockReason` sebagai keterangan |
| Alur kirim | (1) `GET whatsapp-preparation` — galat `409` nomor/tanggal lahir ditampilkan apa adanya, alur berhenti; (2) unduh `whatsapp-file` (nama dari `fileName`); (3) buka `buildWhatsAppUrl(destination, messageText)` di tab baru; (4) petugas memilih **Terkirim** atau **Gagal** + alasan (*Nomor tidak terdaftar di WhatsApp* / *Pasien menolak dikirim* / *Lainnya* + keterangan wajib); (5) `POST deliveries` dengan `clientRequestId` yang dibuat **sekali** saat dialog dibuka |
| Sesudah tercatat | Tutup dialog, notifikasi, muat ulang daftar |
| Kirim ulang | Aksi yang sama; tanpa batas |

### Kebutuhan layar — halaman hasil order

| Kebutuhan | Perilaku |
|---|---|
| *Preview Hasil* | Aktif bila ada hasil dirilis; membuka `preview` (PDF bertanda air) di tab baru |
| *Print Hasil* | Tampil bila `usePermission("LabPatientResult","Print")`; aktif bila ringkasan `gate.canDeliver`, selain itu nonaktif dengan `gate.blockReason`; membuka `versions/{n}/file?purpose=print` |
| Unduh | Sama dengan cetak, `purpose=download` |
| Ringkasan penyerahan | Versi berlaku + nomor dokumen, angka terkirim, *Perlu kirim ulang*, riwayat kirim (nomor tersamar), riwayat persetujuan |
| Persetujuan kedua (F-2 a) | Tampil bila `usePermission("LabPatientResult","Approve")` **dan** `requiresSensitiveApproval`; tombol *Setujui* / *Tolak* (alasan wajib); `409` `ApproverIsReleaser` ditampilkan apa adanya |

### Kebutuhan layar — setelan penyerahan (F-1 a)

| Kebutuhan | Perilaku |
|---|---|
| Aktivasi per disiplin | Keadaan PK dan Mikrobiologi + perubahan terakhir; tombol *Aktifkan*/*Nonaktifkan* (alasan wajib; mengaktifkan meminta centang *Daftar pemeriksaan sensitif sudah ditetapkan*); tampil bila `Update` |
| Peringatan alamat QR | Bila `verificationBaseUrlConfigured = false`: *Alamat verifikasi QR belum dikonfigurasi* dan *Aktifkan* nonaktif |
| Riwayat aktivasi | Dibuka per disiplin |
| Daftar sensitif | Tabel jenis pemeriksaan + tambah (pemilih jenis pemeriksaan yang ada) + cabut (alasan wajib) |

### Aksi per peran

| Peran | Hasil dan Riwayat | Halaman hasil | Setelan |
|---|---|---|---|
| Analis (seeder `Send`+`Print`) | Lihat angka + kirim | *Preview*, cetak, unduh, ringkasan | — |
| Kepala Instalasi (langkah rilis `LabPatientDeliverySetting`) | Tidak dapat membuka (tanpa `LabMonitoring : Read`) | *Preview*, ringkasan; persetujuan bila ditunjuk | Aktivasi + daftar sensitif |
| Penyetuju yang ditunjuk (`Approve`) | Sesuai izin daftar | Setujui/Tolak | — |
| Pemegang `LabExamination : Read` saja | Lihat angka | *Preview* + ringkasan, tanpa cetak/kirim | — |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Memuat / PDF dibangkitkan | Tombol menampilkan sedang memproses; nonaktif selama permintaan berjalan |
| Simpan catatan sedang berjalan | Tombol nonaktif; `clientRequestId` tetap sama bila dikirim ulang — balasan `200` diperlakukan berhasil |
| `409` | Pesan server apa adanya; ringkasan/daftar dimuat ulang — keadaan gerbang ikut berubah |
| `422` | Pesan di bawah isian terkait |
| `403` | *Akses ditolak*; sembunyikan aksi |
| Riwayat kosong | *Belum pernah dikirim* / *Belum ada keputusan* |
| Tab WhatsApp diblokir peramban | Tampilkan tautan *Buka WhatsApp* yang dapat diklik |

### Berkas yang terdampak

| Berkas | Perubahan |
|---|---|
| `lib/services/health-services/laboratory-management/lab-patient-result.service.js` (**baru**) | Tujuh panggilan 46.2 |
| `lib/services/health-services/laboratory-management/lab-patient-delivery-setting.service.js` (**baru**) | Lima panggilan 46.3 |
| `lib/hooks/health-services/laboratory-management/lab-patient-delivery-rules.js` (**baru**) | Susun payload catat kirim (alasan wajib, keterangan *Lainnya*), pembuat `clientRequestId` — **tidak** menghitung gerbang |
| `lab-monitoring-table-columns.jsx` | Kolom angka + penanda; aksi bergerbang |
| `lab-result-v1-layout.jsx` | *Preview*/*Print* aktif; ringkasan; persetujuan |
| Dialog kirim (**baru**, nama `DEV_DISCRETION`) | Alur lima langkah |
| Setelan penyerahan (**baru**, letak F-1) | Aktivasi, riwayat, daftar sensitif |

### Uji yang dibutuhkan

| Uji | Isi |
|---|---|
| Unit | `lab-patient-delivery-rules`: payload *Terkirim*/*Gagal*/*Lainnya*; `clientRequestId` sekali per dialog |
| E2E (Playwright, API tiruan; predikat memuat `/v1/`) | Aksi tampil/nonaktif/tersembunyi menurut izin dan gerbang; alur kirim membuka `wa.me` berisi nomor backend; `409` nomor kosong menghentikan alur; angka naik sesudah *Terkirim*, tetap sesudah *Gagal*; *Print* nonaktif sebelum aktivasi; setelan menolak aktivasi tanpa centang |
| Peramban data asli | Lewat dev 3000 dengan akun Analis dan Kepala Instalasi; berkas WhatsApp terbuka dengan tanggal lahir, berkas cetak tanpa sandi dan tidak dapat diedit |

## Amandemen 2026-12-08 — Jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`)

| Field | Nilai |
|---|---|
| Status | **`draft`** — ketujuh butir `F21-1`..`F21-7` **disetujui 2026-12-08** oleh Yoga Aji Pratama (`yogaaji452@gmail.com`) / **2026-12-08** — *"setujui semua, lanjut plan-module-delivery"*; `LAB-INT-v1` `r7` dan `LAB-PERM-v1` revision 20 `approved` bersamaan |
| Slice | `S21-1` — jalan pintas *Daftarkan Pasien Baru* dari menu *Penerimaan Sampling/Specimen* ke halaman Tambah Pasien milik Manajemen Pasien, lalu kembali dengan pasien baru terpilih |
| Masukan | decisions rev 149 (`LAB-DEC-299`..`LAB-DEC-309`, `BR-158`, `LAB-FE-037`, `AC-377`..`AC-386`); capability map revision 12 (`CAP-P37-01`..`12`); `02-backend-architecture.md` bagian 35; `LAB-INT-v1` `r7` bagian 11 dan `LAB-PERM-v1` revision 20 bagian 22 — **keduanya `draft`** |
| Gerbang hulu | Tidak diulang. `S21-1` memperluas `S13a` (*pendaftaran pasien datang langsung*, `READY_FOR_DOMAIN_DESIGN`) tanpa konsep, aggregate, status, atau tabel baru; `INV-23` (*Laboratorium tidak menulis ke tabel pasien*) tetap dipenuhi karena pasien dibuat oleh Manajemen Pasien. Diminta disetujui lewat butir `F21-1` |
| Frontend SHA | **`583d7e3a1`** — sama dengan capability map revision 12 |
| Sifat | **Nol layar baru, nol menu baru, nol endpoint baru.** Perluasan satu layar Laboratorium (Penerimaan) dan dua perubahan kecil pada halaman Tambah Pasien milik Manajemen Pasien (`LAB-COORD-024`) |

### Keadaan frontend saat dirancang

| Sudah ada | Berkas | Hubungan |
|---|---|---|
| Peringatan *Data pasien tidak ditemukan* (tanpa tombol) | `components/view/health-services/laboratory-management/lab-specimen-receptions/lab-specimen-reception-view.jsx:372-377`; tampil bila `!fromKiosk && patientLookup.notFound` | Teks diganti `LAB-DEC-306` + tombol |
| Panel *Filter Pasien Terdaftar* | `lib/hooks/health-services/laboratory-management/use-lab-reception-patient-lookup.jsx` — `filters` (`EMPTY_PATIENT_FILTERS`: No. RM, NIK, nama, tanggal lahir, jenis kelamin), `handleSelect(patient)` → `onSelect(patientId)`; pencarian `GET …/lab-patient-registrations/patient-search` (`LabPatientRegistration : Read`) | Sumber isian awal; jalur pemilihan sesudah kembali |
| Pemilihan otomatis dari alamat (jalur kiosk) | Hook yang sama, baris 107-132: mencari `medicalRecordNumber` sekali, memilih baris ber-`patientId` sama **atau, bila tidak ada, baris ber-No. RM sama**; galat diabaikan; **tidak** memanggil `onSelect` | **Tidak dipakai apa adanya** — jalur kembali butuh pencocokan ID saja, pesan gagal, dan `onSelect` (lihat *Kebutuhan layar — Penerimaan sesudah kembali*) |
| Parameter alamat Penerimaan | `lib/hooks/health-services/laboratory-management/use-lab-specimen-reception.jsx:99-110` (`encounterId`, `patientId`, `medicalRecordNumber`, …); mode kiosk bila ada `encounterId` (`fromKiosk`, view baris 145) | Jalur kembali dikenali dari penanda tanpa `encounterId` |
| Isian yang dapat hilang | `use-lab-patient-registration-form.jsx#EMPTY_FORM:39-49`; `use-lab-specimen-reception.jsx:161-188`; `lab-reception-rules.js#EMPTY_MATERIAL_FORM:24-31` | Dasar fungsi "ada isian" (`LAB-DEC-302`) |
| Isian awal sekali pakai | `utils/health-services/patient-management/master-data/patient/patient-prefill-utils.js#storePatientPrefill` — token di `?prefill=`, data di `sessionStorage`, TTL 30 menit, `returnTo` hanya path internal (boleh ber-query) | Dipakai apa adanya (`LAB-DEC-303`) |
| Pemakai pola yang sama | `lib/hooks/health-services/medical-checkup-management/mcu-patients/use-mcu-check-in.jsx:159-164` (`MCU_PATIENT_CREATE_ROUTE`) | Contoh pemanggilan |
| Keputusan izin ketat | `lib/hooks/auth/use-permission.jsx#useEffectivePermissions().decide(resource, action)` → `allowed`/`denied`/`unknown` | **Wajib** dipakai; `usePermission` menjawab *boleh* selama daftar izin belum termuat (`CAP-P37-01`) |
| Halaman Tambah Pasien | `app/health-services/patient-management/master-data/patients/create/page.jsx`; `lib/hooks/health-services/patient-management/master-data/patients/use-master-data-patient-editor.jsx` — Batal → `returnTo` (baris 126-137), Simpan → `router.push(returnTo)` tanpa ID (baris 156) | Milik Manajemen Pasien — diubah hanya lewat `LAB-COORD-024` |
| Simpan pasien | `lib/state/slice/health-services/patient-management/master-data/master-data-patient-slice.jsx#createPatient:99-100` → `POST …/patients` (`KioskRead`); satu-satunya pemakai = editor di atas | Butir 1 `LAB-COORD-024` |

### Hierarki wewenang yang dipakai

| Tingkat | Yang diputuskan di tingkat itu |
|---|---|
| Keamanan/privasi/invariant | Laboratorium **tidak** memanggil endpoint tulis pasien dan tidak punya formulir pasien (`AC-45`, `INV-23`, `AC-383`); tombol aktif **hanya** bila keputusan ketat `Patient : Create` = `allowed` (`LAB-DEC-301`); nama, NIK, dan tanggal lahir **tidak pernah** masuk alamat halaman — hanya token (`LAB-DEC-303`); alamat kembali hanya `patientId` + `medicalRecordNumber` (`LAB-DEC-308`); pemilihan hanya bila ID sama (`LAB-DEC-304`, `308`); jalan pintas tidak dirilis sebelum butir 1 `LAB-COORD-024` (`LAB-DEC-307`) |
| Brief produk yang disetujui | Tombol hanya di peringatan pencarian non-kiosk tanpa hasil (`BR-158` aturan 1); konfirmasi bila ada isian (`LAB-DEC-302`); isian awal tiga ruas (`LAB-DEC-303`); teks peringatan, label tombol, keterangan nonaktif, dan *Pasien belum dipilih — cari kembali* **persis** `LAB-DEC-301`/`304`/`306` |
| Konvensi proyek | Dialog konfirmasi `ConfirmModal` V2; peringatan `InformationAlert`; pola isian awal `FE-MCU-009`; pesan galat dari `ApiResponse.message` |
| `DEV_DISCRETION` (`LAB-FE-037`) | Posisi tombol di dalam peringatan, warna, ikon, judul dan susunan dialog konfirmasi, nama penanda kembali di alamat, bentuk keterangan saat izin `unknown` (asal tidak menyatakan pengguna *belum berhak*) |

### Kebutuhan layar — Penerimaan Sampling/Specimen: tombol dan perpindahan

| Kebutuhan | Perilaku |
|---|---|
| Kapan tombol tampil | Hanya bersama peringatan pencarian tanpa hasil di jalur non-kiosk (`!fromKiosk && notFound`). Jalur kiosk dan pencarian yang berhasil **tidak** menampilkan tombol (`AC-377`) |
| Teks peringatan | Persis `LAB-DEC-306`: *"Data pasien tidak ditemukan. Pasien baru didaftarkan di Manajemen Pasien; nama, NIK, dan tanggal lahir yang sudah Anda ketik ikut terbawa, dan Anda kembali ke sini sesudah menyimpan."* |
| Keadaan tombol | `decide("Patient","Create")`: `allowed` → aktif; `denied` → nonaktif dengan keterangan *"Anda belum berhak mendaftarkan pasien baru — minta petugas pendaftaran"*; `unknown` (daftar izin belum termuat atau gagal dimuat) → **nonaktif**, keterangan `DEV_DISCRETION` tanpa menyatakan *belum berhak* (`F21-5`). Tombol nonaktif tidak memindah halaman dan tidak memicu panggilan apa pun (`AC-378`) |
| Konfirmasi | Bila `hasReceptionInput(...)` benar → `ConfirmModal`: *"Isian pemeriksaan/specimen yang sudah diketik akan hilang. Lanjutkan?"* (teks persis `LAB-DEC-302`); *Batal* → tetap di layar, isian utuh; *Lanjutkan* → pindah. Bila salah → langsung pindah (`LAB-DEC-302`, `AC-380`) |
| Isian awal | `buildReceptionPatientPrefill(filters)` → `{ fullName, identityNumber, identityType, birthDate }`: `fullName` dan `identityNumber` dipangkas; `identityType = "KTP"` **hanya** bila NIK tepat 16 digit angka; `birthDate` hanya bila berbentuk `YYYY-MM-DD`; ruas kosong tidak dikirim; **No. RM dan jenis kelamin tidak dibawa** (`LAB-DEC-303`) |
| Alamat kembali | `returnTo` = path Penerimaan (`/health-services/laboratory-management/lab-specimen-receptions`) **ditambah penanda kembali** — contoh `?newPatient=1`, nama `DEV_DISCRETION` (`F21-2`). Penanda inilah yang membuat Penerimaan tahu ia baru kembali dari Tambah Pasien, termasuk sesudah Batal |
| Perpindahan | `token = storePatientPrefill({ values, returnTo })` → `router.push("/health-services/patient-management/master-data/patients/create?prefill=" + token)`; token kosong (penyimpanan tab tidak tersedia) → buka Tambah Pasien tanpa `?prefill` — halaman terbuka kosong dan tidak kembali otomatis (`BR-158` jalur tidak normal) |

**Contoh.** Gilang mengetik nama *Rina Kartika*, NIK `3174055203900002`, tanggal lahir 12-03-1990 lalu menekan Cari → nol
hasil → peringatan baru tampil. Belum ada pemeriksaan yang dipilih, jadi menekan *Daftarkan Pasien Baru* langsung membuka
`…/patients/create?prefill=9f3c…` (token acak). Alamat itu tidak memuat nama, NIK, maupun tanggal lahir.

### Kebutuhan layar — Penerimaan sesudah kembali

| Alamat yang diterima | Perilaku |
|---|---|
| Penanda kembali + `patientId` + `medicalRecordNumber`, tanpa `encounterId` | Cari `medicalRecordNumber` lewat `patient-search` **sekali**; pilih **hanya** baris yang `patientId`-nya sama persis → `handleSelect(pasien)` (memanggil `onSelect`, sehingga `form.patientId` terisi) dan tampil *Pasien terdaftar telah dipilih*. **Tidak** ada cadangan "No. RM sama" (`LAB-DEC-308`, `AC-386`) |
| Penanda kembali tanpa salah satu dari keduanya (Batal; Simpan sebelum butir 2; isian kedaluwarsa) | Tidak memilih apa pun; tampil *Pasien belum dipilih — cari kembali* (`LAB-DEC-304`, `AC-382`) |
| No. RM ditemukan tetapi ID berbeda; nol hasil; pencarian galat (`500`, jaringan) | Sama: tidak memilih, *Pasien belum dipilih — cari kembali*. Galat **tidak** lagi diabaikan diam-diam (`F38-4`) |
| Ada `encounterId` (jalur kiosk dari Daftar Pasien OTC) | **Tidak berubah** — perilaku kiosk yang ada, termasuk cadangan No. RM, tetap (`S13b`, di luar slice ini) |
| Setelah salah satu di atas diproses | Penanda, `patientId`, dan `medicalRecordNumber` **dibuang dari alamat** dengan `router.replace` tanpa menambah riwayat, sehingga No. RM tidak tertinggal di bilah alamat dan muat ulang tidak memicu pemilihan lagi (`F21-3`) |

**Contoh.** Sesudah Simpan, Manajemen Pasien membuka
`/health-services/laboratory-management/lab-specimen-receptions?newPatient=1&patientId=6f1e…&medicalRecordNumber=00123456`.
Penerimaan mencari `00123456`, menemukan satu baris ber-ID `6f1e…` → Rina terpilih, ruas identitas baca-saja terisi,
lalu alamat menjadi `/health-services/laboratory-management/lab-specimen-receptions` tanpa parameter.

### Kebutuhan halaman Tambah Pasien — usulan `LAB-COORD-024` (milik Manajemen Pasien)

Laboratorium **tidak** menyunting berkas Manajemen Pasien. Dua perubahan di bawah diajukan kepada pemegangnya; desain
Laboratorium bergantung pada **hasil**-nya, bukan cara membangunnya.

| Butir | Perubahan yang diusulkan | Dampak pada pemakai lain |
|---|---|---|
| 1 | `createPatient` di `master-data-patient-slice.jsx` mengirim ke `POST /v1/health-services/patient-management/master-data/patients/admin` (`[AccessPermission("Patient","Create")]`). Permintaan dan jawabannya **sama persis** dengan jalur sekarang, karena `CreatePatientForAdmin` meneruskan ke penangan yang sama (`02-backend-architecture.md` 35.2). Nol perubahan backend | Pemakai satu-satunya adalah halaman Tambah Pasien. Check-in MCU ikut berpindah — petugas non-admin pemegang izin kini berhasil. **Akun Administrator** yang hari ini lolos lewat `KioskRead` butuh `Patient : Create` di jabatannya (`F38-3`) |
| 2 | Sesudah Simpan **dan** bila `returnTo` ada, tambahkan `patientId` (dari `Id` jawaban) dan `medicalRecordNumber` (dari `MedicalRecordNumber` jawaban) ke `returnTo` dengan penggabung yang benar (`?` atau `&`, nilai di-*encode*). Batal tetap kembali ke `returnTo` apa adanya | Check-in MCU dan walk-in MCU tidak membaca parameter alamat — tambahan diabaikan. Tanpa `returnTo`, perilaku tidak berubah |

### Aksi per peran

| Peran | Tombol *Daftarkan Pasien Baru* | Simpan di Tambah Pasien |
|---|---|---|
| Pemegang `Patient : Create` non-admin (hari ini Dokter Umum di devYoga; kelak jabatan penerimaan Lab bila diberi admin Role Access) | Aktif | Berhasil **sesudah** butir 1; sebelum itu `403` — karena itu jalan pintas ditahan (`LAB-DEC-307`) |
| Tanpa `Patient : Create` (hari ini Analis Laboratorium) | Nonaktif beralasan | Tidak sampai ke sana |
| SuperAdmin | Aktif | Berhasil sebelum dan sesudah butir 1 |
| Administrator tanpa `Patient : Create` di jabatannya | Nonaktif beralasan (keputusan izin ketat) | Hari ini berhasil lewat `KioskRead`; sesudah butir 1 `403` — selaras dengan tombolnya |

### Penanganan keadaan

| Keadaan | Perilaku |
|---|---|
| Daftar izin memuat / gagal | Tombol nonaktif (`unknown`), tidak ada perpindahan |
| Tombol ditekan dua kali cepat | Perpindahan dan pembuatan token hanya sekali per tekan yang diterima; dialog konfirmasi terbuka sekali |
| Pencarian pasien sesudah kembali sedang berjalan | Indikator muat pola panel filter; isian lain tetap dapat diketik |
| `sessionStorage` penuh atau dinonaktifkan | Token kosong → Tambah Pasien terbuka tanpa isian awal dan tanpa kembali otomatis; tidak ada galat yang ditampilkan Laboratorium |
| Tab lain | Isian awal tidak terbawa (per tab, `BR-158`) |
| Data basi | Tidak relevan — Laboratorium tidak menulis; pasien dipilih dari hasil pencarian terbaru |

### Berkas yang terdampak

| Berkas | Pemilik | Perubahan |
|---|---|---|
| `components/view/health-services/laboratory-management/lab-specimen-receptions/lab-specimen-reception-view.jsx` | Laboratorium | Teks peringatan `LAB-DEC-306`, tombol, keterangan nonaktif, dialog konfirmasi, pesan *Pasien belum dipilih — cari kembali* |
| `lib/hooks/health-services/laboratory-management/use-lab-specimen-reception.jsx` | Laboratorium | Baca penanda kembali; buang parameter dengan `router.replace`; aksi buka Tambah Pasien |
| `lib/hooks/health-services/laboratory-management/use-lab-reception-patient-lookup.jsx` | Laboratorium | Jalur pemilihan sesudah kembali (ID saja, `handleSelect`, status gagal); jalur kiosk tidak disentuh |
| `lib/hooks/health-services/laboratory-management/lab-reception-rules.js` | Laboratorium | Fungsi murni baru: `buildReceptionPatientPrefill(filters)`, `hasReceptionInput({ registrationForm, selection, citoIds, materialForm, receptionNote, discipline })`, `resolveReturnedPatient({ items, patientId, medicalRecordNumber })` — nama `DEV_DISCRETION` |
| `lib/constants/health-services/laboratory-management/…` (berkas konstanta Penerimaan yang ada) | Laboratorium | Teks terkunci `LAB-DEC-301`/`304`/`306`; route Tambah Pasien |
| `lib/state/slice/health-services/patient-management/master-data/master-data-patient-slice.jsx` | **Manajemen Pasien** | Butir 1 — hanya lewat `LAB-COORD-024` |
| `lib/hooks/health-services/patient-management/master-data/patients/use-master-data-patient-editor.jsx` | **Manajemen Pasien** | Butir 2 — hanya lewat `LAB-COORD-024` |

**Ruas yang dihitung `hasReceptionInput`** (`CAP-P37-09`): `paymentMethodId`, `patientInsuranceId`, `referralNumber`,
`referralInstitutionId`, `referralDoctorId`, `notes` (*Diagnosa Awal*), `discipline` (*Kategori Lab*), baris pemeriksaan
terpilih, `citoIds`, ruas `materialForm` yang berbeda dari `EMPTY_MATERIAL_FORM`, `receptionNote`. **Tidak** dihitung:
filter pencarian, `patientType` bawaan, `paymentType` bawaan *Tunai*, `serviceUnitId` (diisi sistem). Ruas baru kelak
wajib ditambahkan ke fungsi ini — dijaga uji unit. *Tafsir penulis (`F21-7`):* `LAB-DEC-302` menyebut pemeriksaan,
specimen, data rujukan, diagnosa awal, dan keterangan; metode pembayaran, penjamin, dan *Kategori Lab* ikut dihitung karena
ikut hilang saat pindah halaman.

### Butir yang diminta disetujui

| ID | Butir | Rekomendasi | Alasan |
|---|---|---|---|
| `F21-1` | Slice `S21-1` berdiri sebagai perluasan `S13a`; gerbang requirement dan arsitektur domain **tidak** diulang | Setuju | Nol konsep/aggregate/status/tabel baru; `INV-23` tetap |
| `F21-2` | Laboratorium menaruh **penanda kembali** di `returnTo` miliknya sendiri | Setuju | Tanpa penanda, Penerimaan tidak dapat membedakan "kembali sesudah Batal" dari "baru dibuka", sehingga pesan `LAB-DEC-304` tidak dapat tampil; tidak butuh perubahan Manajemen Pasien |
| `F21-3` | Sesudah diproses, parameter kembali dibuang dari alamat (`router.replace`) | Setuju | No. RM tidak tertinggal di bilah alamat; muat ulang tidak memilih ulang |
| `F21-4` | "Tahan rilis" (`LAB-DEC-307`) diwujudkan sebagai **urutan penggabungan**: task frontend Lab bergantung pada task butir 1 Manajemen Pasien; **tanpa** feature flag | Setuju | Paling sederhana; tidak ada konfigurasi yang dapat lupa dimatikan. Konsekuensi: kode Lab tidak boleh masuk cabang rilis lebih dulu |
| `F21-5` | Keadaan izin `unknown` → tombol nonaktif, keterangan bebas asal tidak menyatakan *belum berhak* | Setuju | Tutup-aman tanpa menuduh pengguna yang sebenarnya berhak |
| `F21-6` | Jalur pemilihan sesudah kembali **terpisah** dari jalur kiosk; jalur kiosk (cadangan No. RM, tanpa `onSelect`) tidak diubah | Setuju | `LAB-DEC-308` menuntut ID sama; mengubah jalur kiosk di luar scope putaran 37 |
| `F21-7` | *(Seluruh butir `F21-1`..`F21-7` **disetujui** 2026-12-08 sesuai rekomendasi.)* Fungsi "ada isian" (`LAB-DEC-302`) juga menghitung metode pembayaran, penjamin, dan *Kategori Lab* | Setuju | Ketiganya ikut hilang saat pindah halaman; konfirmasi lebih sering lebih aman daripada isian hilang tanpa peringatan. Bila ditolak, ketiganya dikeluarkan dari fungsi |

### Uji yang dibutuhkan

| Uji | Isi |
|---|---|
| Unit (`node --import ./tests/helpers/register.mjs --test tests/unit/`) | `buildReceptionPatientPrefill`: NIK 16 digit → `KTP`, 15 digit → tanpa jenis identitas, tanggal tak sah dibuang, No. RM dan jenis kelamin tidak pernah ikut. `hasReceptionInput`: setiap ruas terhitung memicu `true`; filter, bawaan *Tunai*, `serviceUnitId` tidak. `resolveReturnedPatient`: ID sama → pasien; No. RM sama ID beda → `null`; daftar kosong → `null` |
| E2E (Playwright, API tiruan; predikat memuat `/v1/`) | `T-S21-01`..`T-S21-07` (`testing/acceptance-test-matrix.md`): tombol tampil/nonaktif/tidak tampil; konfirmasi; alamat Tambah Pasien hanya berisi token; kembali memilih pasien; kembali tanpa ID, ID beda, dan galat menampilkan pesan; parameter hilang dari alamat; jalur kiosk tidak berubah |
| Peramban data asli | `T-S21-08` lewat dev 3000 sesudah butir 1 dan 2 terpasang: akun Dokter Umum (berizin), akun Analis (tanpa izin), SuperAdmin — termasuk bukti `403` sebelum butir 1 (`LAB-DEC-309`, `AC-385`). Pasien uji dibuat hanya dengan izin tulis tersendiri |
| Statis | `T-S21-09`: source Laboratorium (BE dan FE) tidak memuat `POST`/`PUT` ke `…/patient-management/master-data/patients` (`AC-383`) |

## Amandemen 2026-12-10 — Validasi dan rilis Patologi Anatomi (`S4e`)

> **Status: `approved`** 2026-12-10 — butir `F22-1`..`F22-6` disetujui Yoga Aji Pratama bersama kontrak `LAB-API-v1` `r52`.

Masukan: decisions rev 153 (`LAB-DEC-318`..`323`, BR-160); `02-backend-architecture.md` bagian 36; `api-contract.md`
bagian 47. Wewenang UI: konvensi project + `DEV_DISCRETION` (`LAB-DEC-010`) untuk tata letak; aturan bisnis dari BR-160.

### Keadaan frontend saat dirancang

| Layar | Keadaan |
|---|---|
| Halaman laporan PA (`lab-pathology-report-view.jsx`, `use-lab-pathology-report.jsx`) | Simpan, Final, Buka kembali. Nol tombol Validasi/Rilis. Tombol *Preview*/*Print Hasil* nonaktif bertuliskan *"Penyerahan hasil Patologi Anatomi kepada pasien belum tersedia."* |
| Antrean Validasi (`lab-validation-queue-view.jsx`) | Disiplin PK dan Mikro; baris dibuka per `labOrderId` |
| Hasil dan Riwayat PA | Kolom *Terkirim ke Pasien* tanpa aksi kirim |
| Setelan Disiplin (`FE-LAB-60`) | Bagian penyerahan hanya PK dan Mikro — mengikuti respons backend |

### Kebutuhan layar — halaman laporan PA

| Bagian | Isi |
|---|---|
| Penanda keadaan | *Draft*, *Menunggu Validasi*, *Tervalidasi*, *Dirilis* dari `resultStatus` laporan (huruf, bukan warna saja — `LAB-FE-015`) |
| Baris pengesahan | *Ditulis oleh* (penulis), *Divalidasi oleh* nama + jabatan + waktu, *Dirilis oleh* nama + jabatan + waktu |
| Tombol **Validasi** | Tampil bila keadaan *Menunggu Validasi* dan pengguna memegang `LabExaminationResult : Validate`. Konfirmasi satu langkah. Penulis yang memvalidasi **tidak** diminta alasan |
| Tombol **Rilis** | Tampil bila *Tervalidasi* dan memegang `Release`. **Nonaktif beralasan** bila pengguna = penulis atau pemvalidasi: *"Rilis harus oleh Sp.PA lain — Anda menulis atau memvalidasi laporan ini."* Tanpa isian alasan pengecualian |
| Tombol **Kembalikan ke penulis** | Tampil bila *Tervalidasi* dan memegang `Return`. Dialog alasan dari `lab-result-correction-reasons/options`; catatan wajib bila alasannya mewajibkan |
| Isian laporan | Hanya dapat disunting pada *Draft*. *Buka kembali* tidak tampil pada *Tervalidasi*/*Dirilis* |
| Hasil untuk pasien | `LabPatientResultPanel` yang sama dengan PK/Mikro — *Preview*, *Print Hasil*, unduh, ringkasan, persetujuan kedua. Tulisan *belum tersedia* dicabut |

Lapis orang **tidak** ditebak di layar: tombol tampil menurut izin jabatan; penolakan `403` lapis orang ditampilkan apa
adanya dari pesan backend.

### Kebutuhan layar — Antrean Validasi

| Butir | Isi |
|---|---|
| Penyaring disiplin | + *Patologi Anatomi* |
| Baris PA | Satu baris per laporan: kolom Pemeriksaan berisi nama pemeriksaan pesanan; membuka halaman laporan PA (`/lab-monitoring/anatomic-pathology/{token}/pathology-report`) |
| `examinationId` kosong | Tidak dipakai sebagai kunci baris; kunci = `pathologyReportId ?? examinationId` |

### Kebutuhan layar — Hasil dan Riwayat PA dan Setelan Disiplin

Hasil dan Riwayat PA memakai kolom dan dialog kirim yang sama dengan PK/Mikro (`FE-LAB-62`) — tidak ada percabangan PA.
Setelan Disiplin menampilkan baris PA bila backend mengembalikannya (bawaan nonaktif).

### Aksi per peran

| Peran | Validasi | Rilis | Kembalikan | Kirim/cetak hasil |
|---|:---:|:---:|:---:|:---:|
| Sp.PA penulis | ✓ (laporannya sendiri) | ✗ (laporan yang ia tulis/validasi) | ✓ | menurut izin `LabPatientResult` |
| Sp.PA lain | ✓ | ✓ | ✓ | menurut izin |
| Analis PA | ✗ | ✗ | ✗ | menurut izin |

### Penanganan keadaan

| Keadaan | Tampilan |
|---|---|
| `403` lapis orang | Pesan backend apa adanya (sebab penunjukan) |
| `409` bentrok `Version` | *"Laporan ini baru saja diubah orang lain."* + muat ulang |
| `422` `VAL-186` | Pesan backend; tombol tetap |
| `503` | *"Data kewenangan klinis tidak dapat dibaca saat ini. Tindakan tidak dilakukan; coba lagi."* |

### Butir yang diminta disetujui

| No | Butir |
|---|---|
| `F22-1` | Tombol Validasi/Rilis/Kembalikan di bilah aksi halaman laporan PA, bukan di dialog terpisah |
| `F22-2` | Rilis dinonaktifkan di layar bila pengguna = penulis/pemvalidasi (backend tetap menolak `VAL-186`) |
| `F22-3` | Antrean memakai kunci `pathologyReportId ?? examinationId` dan membuka halaman laporan PA |
| `F22-4` | `LabPatientResultPanel` dipasang di halaman laporan PA tanpa percabangan disiplin |
| `F22-5` | Penanda keadaan laporan memakai label PK/Mikro yang sama |
| `F22-6` | Tingkat temuan tetap hanya di layar klinis; tidak ditampilkan di panel hasil pasien |

### Berkas yang terdampak

`lab-pathology-report-view.jsx`, `use-lab-pathology-report.jsx`, `lab-pathology-report-rules.js`,
`lab-pathology-report.service.js` (atau service laporan PA yang ada), `lab-validation-queue-view.jsx`,
`use-lab-validation-queue.jsx`, `lab-worklist-rules.js`, `lab-worklist-constants.jsx`.

### Uji yang dibutuhkan

Uji unit aturan tombol (keadaan × izin × penulis/pemvalidasi) dan kunci antrean; E2E API tiruan `r52` untuk validasi,
rilis ditolak penulis, rilis Sp.PA lain, kembalikan beralasan, antrean PA; uji peramban akun nyata menunggu dua Sp.PA.

## Amandemen 2026-12-10 (kedua) — Nilai kritis dan pelaporannya (`S5`)

> **Status: `approved`** 2026-12-10 — butir `F23-1`..`F23-10` disetujui Yoga Aji Pratama bersama kontrak `LAB-API-v1` `r53`.

Masukan: decisions rev 156 (`LAB-DEC-326`..`338`, BR-161 + amandemen putaran 42); `02-backend-architecture.md` bagian 37;
`api-contract.md` bagian 48. Wewenang UI: konvensi project + `DEV_DISCRETION` (`LAB-DEC-010`) untuk tata letak; aturan
bisnis dari BR-161; letak menu baru adalah **usulan** yang diminta disetujui (`F23-5`).

### Keadaan frontend saat dirancang

| Layar | Keadaan |
|---|---|
| Kolom hasil PK (`lab-clinical-pathology-result-columns.jsx:98`) | Komentar *"penanda kritis — milik S5"*; nol penanda |
| Formulir Mikrobiologi (`lab-microbiology-result-form.jsx`) | Sudah menampilkan `isCritical` per baris kepekaan; nol penanda isolat |
| Halaman hasil v1 (`lab-result-v1-layout.jsx:184-241`) | Tombol *Konfirmasi DPJP / Dokter Lantai* **nonaktif** |
| Antrean Validasi (`lab-validation-queue-view.jsx`, `lab-worklist-rules.js:380`) | Urutan cito; nol penanda kritis |
| Penyelesaian order (`lab-order-process-rules.js`) | Membaca `LAB_ORDER_COMPLETION_BLOCKED` butir belum rilis |
| Batas nilai (`lab-value-option-rows-editor.jsx`, `lab-value-bound-detail-view.jsx`, `[slug]/critical-bound/page.jsx`) | Formulir buat menerima batas kritis dan pilihan kritis; halaman pengajuan tanpa *berlaku mulai* |
| Aturan kritis MB, kondisi kritis PA, setelan batas waktu | **Nol layar** (`CAP-P41-07`) |
| Lonceng navbar (`navbars.jsx`) | Milik platform/HR; tanpa sumber data — **tidak** disentuh `S5` |

### Kebutuhan layar — penanda kritis (`F23-1`, `F23-2`)

| Tempat | Isi |
|---|---|
| Kolom hasil PK dan formulir MB | Lencana **KRITIS** berhuruf (bukan warna saja — `LAB-FE-015`) dari `isCritical`; MB: per isolat dan per baris kepekaan. Penanda muncul **sesudah simpan** (respons backend), tidak dihitung di layar |
| Formulir laporan PA | Bila tingkat temuan = *Kritis* dan `options` kondisi tidak kosong: pilihan kondisi kritis (banyak) wajib; disembunyikan pada tingkat lain |
| Antrean Validasi | Kolom/lencana KRITIS; urutan apa adanya dari backend (kritis → cito → waktu tunggu); penyaring *Hanya kritis* di sisi layar |

### Kebutuhan layar — *Lapor Kritis* di halaman hasil (`F23-3`, `F23-4`)

| Bagian | Isi |
|---|---|
| Panel *Kejadian Kritis* | Dari `GET lab-critical-events/by-order/{labOrderId}`: per kejadian nama pemeriksaan, keadaan (*Terbuka*, *Lewat batas waktu*, *Tereskalasi n*, *Tuntas*), batas waktu berikutnya, *Batas waktu belum disetel*, daftar percobaan (penerima, saluran, hasil, *dibaca* bila ada), eskalasi, laporan, catatan tambahan |
| Tombol **Lapor Kritis** | Menggantikan tombol nonaktif *Konfirmasi DPJP / Dokter Lantai*; tampil bila ada kejadian belum tuntas dan pengguna memegang `LabCriticalEvent : Report` |
| Dialog laporan baca ulang | Penerima: pilihan dari `recipient-options` **atau** sakelar *Penerima di luar daftar* → nama + peran; waktu pelaporan (bawaan sekarang); sarana (*Telepon*, *Langsung*, *Lainnya* + keterangan); centang *Penerima membacakan ulang*; teks yang dibacakan; kotak centang kejadian lain sepesanan yang belum tuntas (bawaan tercentang). Pelapor tampil sebagai teks baca saja (akun login) |
| WhatsApp manual | Di dialog, per dokter terpilih yang bernomor: tombol *Kirim WhatsApp* membuka `whatsAppUrl` di tab baru, lalu menanyakan *Terkirim / Gagal* dan mencatatnya (pola `lab-patient-delivery-rules.js`). Keterangan tetap: *"WhatsApp hanya pengantar; laporan tetap wajib dicatat."* |
| Catatan tambahan | Pada kejadian tuntas: tombol *Tambah Catatan* → isi + alasan |

### Kebutuhan layar — Daftar Pantau Kritis (`F23-5`)

Menu baru **Daftar Pantau Kritis** (usulan: tepat sesudah *Antrean Validasi*, `pathname`
`/health-services/laboratory-management/lab-critical-events`, ikon sejenis `RiAlarmWarningLine`, gerbang
`LabCriticalEvent : Read`). Isi: kartu ringkasan dari `summary`; tabel dari `GET lab-critical-events` — pesanan, pasien,
disiplin, pemeriksaan, menit sejak rilis, keadaan, tingkat eskalasi terakhir, *Pemberitahuan gagal*; penyaring disiplin
dan keadaan (bawaan *Belum tuntas*); baris membuka halaman hasil pesanan pada panel kejadian. **Tanpa nilai** di tabel.
Penyegaran otomatis tiap 60 detik selama tab terlihat.

### Kebutuhan layar — data induk nilai keselamatan (`F23-6`, `F23-7`, `F23-8`)

| Layar | Isi |
|---|---|
| Setelan Batas Waktu Kritis (`F23-6`) | Halaman data induk baru `master-data/lab-critical-sla`: per disiplin versi berlaku, terjadwal, pengajuan terbuka; formulir pengajuan tingkat 1..5 (menit + penerima jabatan/pengguna dari pilihan admin); tombol Setujui/Tolak (`LabCriticalBound : Approve`, nonaktif beralasan bagi pengusul), Tarik (pengusul) |
| Aturan Kritis Mikrobiologi (`F23-7`) | Halaman data induk baru `master-data/lab-microbiology-critical-rules`: daftar berlaku/terjadwal/diajukan, tanda *Isolat* untuk aturan hanya kuman; Ajukan tambah/ganti/pensiun; Setujui/Tolak/Tarik |
| Kondisi Kritis PA (`F23-7`) | Halaman data induk baru `master-data/lab-pathology-critical-conditions`, pola sama |
| Batas nilai (`F23-8`) | Formulir **buat**: isian batas kritis dan centang pilihan kritis **dihapus**, diganti keterangan *"Batas kritis diajukan sesudah batas nilai disimpan."*; rincian menampilkan `criticalApprovalState` (*Belum disetujui*, *Disetujui*, *Terjadwal mulai …*); halaman pengajuan +*Berlaku mulai* (bawaan kosong = saat disetujui; tidak boleh lampau); daftar *Batas kritis belum disetujui* dari `critical-approval-backlog` bagi pemegang `LabCriticalBound : Read` |

Ketiga halaman data induk baru ditempatkan di grup data induk Lab yang ada, mengikuti urutan alfabet grup itu.

### Penyelesaian order (`F23-9`) dan lonceng (`F23-10`)

`F23-9`: dialog `409` `LAB_ORDER_COMPLETION_BLOCKED` membedakan butir `kind = CriticalEventUnreported` (*Kritis belum
dilaporkan* + tautan ke panel kejadian) dari butir belum rilis. `F23-10`: **tidak ada** kotak pemberitahuan di layar Lab;
lonceng navbar menunggu `LAB-COORD-026` (`AC-415`).

### Aksi per peran

| Peran | Lihat penanda | Daftar pantau | Lapor / catatan / WhatsApp | Ajukan nilai keselamatan | Setujui |
|---|:---:|:---:|:---:|:---:|:---:|
| Analis | ✓ | ✓ | ✓ | — | — |
| Dokter lab (Sp.PK/Sp.MK/Sp.PA) | ✓ | ✓ | ✓ | menurut izin data induk | — |
| Kepala Instalasi | ✓ | ✓ | menurut izin | ✓ (setelan) | ✓ (bukan usulannya sendiri) |
| Dokter pemesan/DPJP | — (layar Lab) | — | — | — | — |

### Penanganan keadaan

| Keadaan | Tampilan |
|---|---|
| `409` `VAL-191` | *"Kejadian kritis ini sudah dilaporkan…"* + muat ulang panel |
| `409` `VAL-204` | *"Kejadian kritis ini baru saja berubah…"* + muat ulang |
| `422` `VAL-192`..`VAL-196` | Pesan backend di dekat isian; dialog tetap terbuka berisi isian |
| `422` `VAL-203` | Tombol WhatsApp nonaktif bagi dokter tanpa nomor; bila tetap terjadi, pesan backend |
| `403` | *"Anda tidak memiliki akses untuk tindakan ini."* |
| Kirim ganda | Tombol simpan nonaktif selama permintaan berjalan |

### Butir yang diminta disetujui

| No | Butir |
|---|---|
| `F23-1` | Lencana KRITIS berhuruf pada kolom hasil PK, isolat dan baris MB, dan pilihan kondisi pada laporan PA |
| `F23-2` | Antrean Validasi: lencana + penyaring *Hanya kritis*; urutan dari backend |
| `F23-3` | Tombol *Lapor Kritis* **menggantikan** tombol v1 *Konfirmasi DPJP / Dokter Lantai*; panel kejadian di halaman hasil |
| `F23-4` | WhatsApp manual di dalam dialog laporan, bukan tombol terpisah di halaman |
| `F23-5` | Menu baru *Daftar Pantau Kritis* sesudah *Antrean Validasi* |
| `F23-6` | Halaman data induk *Setelan Batas Waktu Kritis* tersendiri (bukan di Setelan Disiplin) |
| `F23-7` | Halaman data induk *Aturan Kritis Mikrobiologi* dan *Kondisi Kritis PA* |
| `F23-8` | Isian kritis dicabut dari formulir buat batas nilai; *Berlaku mulai* dan keadaan persetujuan di halaman batas kritis |
| `F23-9` | Dialog penyelesaian membedakan *Kritis belum dilaporkan* |
| `F23-10` | Nol kotak pemberitahuan di layar Lab |

### Berkas yang terdampak

Baru: `lab-critical-event.service.js`, `use-lab-critical-events.jsx`, `lab-critical-event-rules.js`,
`lab-critical-event-panel.jsx`, `lab-critical-read-back-dialog.jsx`, `lab-critical-watchlist-view.jsx` + `page.jsx`;
`lab-critical-sla.service.js` + view/page; `lab-microbiology-critical-rule.service.js` + view/page;
`lab-pathology-critical-condition.service.js` + view/page. Diubah: `lab-clinical-pathology-result-columns.jsx`,
`lab-microbiology-result-form.jsx`, `lab-result-v1-layout.jsx`, `lab-pathology-report-view.jsx`,
`lab-validation-queue-view.jsx`, `lab-worklist-rules.js`, `lab-worklist-constants.jsx`, `lab-order-process-rules.js`,
`lab-value-option-rows-editor.jsx`, `lab-value-bound-detail-view.jsx`, `[slug]/critical-bound/page.jsx`,
`master-data-lab-value-bound-slice.jsx`, `menu-items.jsx`.

### Uji yang dibutuhkan

Uji unit aturan (keadaan kejadian × izin, validasi dialog, kunci antrean, butir penyelesaian); E2E API tiruan `r53` untuk
penanda, antrean, lapor kritis (pilihan dan ketikan, kelompok), catatan tambahan, WhatsApp manual, daftar pantau,
penyelesaian tertahan, pengajuan dan penolakan pengusul; uji peramban akun nyata sesudah migration diterapkan dan pekerja
hidup.

## Amandemen 2026-12-16 — Koreksi ganti nilai sesudah rilis (`S6-1`)

> **Status: `approved`** 2026-12-16 — butir `F24-1`..`F24-11` disetujui Yoga Aji Pratama bersama kontrak `LAB-API-v1` `r55`
> (*"saya setujui lanjutkan"*): formulir pengajuan sebagai **dialog** (`F24-2`), menu *Koreksi Menunggu* sesudah *Daftar Pantau Kritis* (`F24-4`).

Masukan: decisions rev 159 (`LAB-DEC-340`..`353`, BR-162 + amandemen putaran 44); `02-backend-architecture.md` bagian 38;
`api-contract.md` bagian 50. Wewenang UI: aturan keselamatan dan privasi dari BR-162 → konvensi project →
`DEV_DISCRETION` (`LAB-DEC-010`) untuk tata letak. **Letak menu baru dan bentuk formulir (dialog atau halaman) adalah
usulan** yang diminta disetujui (`F24-2`, `F24-4`).

### Keadaan frontend saat dirancang (FE `e822eaef3`)

| Layar | Keadaan |
|---|---|
| Halaman hasil PK, MB, PA (`lab-clinical-pathology-result-view.jsx`, `lab-microbiology-result-form.jsx`, `lab-pathology-report-view.jsx`) | Hasil terrilis baca saja; **nol** tombol koreksi, nol riwayat versi (`CAP-P43-27`) |
| Bilah tombol halaman hasil v1 (`lab-result-v1-layout.jsx:243-289`) | *Unduh Hasil*/*Print Hasil* mengikuti gerbang penyerahan |
| Panel hasil pasien (`lab-patient-result-panel.jsx`, `lab-patient-result-rules.js:18`) | Enam kode gerbang; kode tak dikenal → *"Status penyerahan belum dapat dimuat."* |
| Panel kejadian kritis (`lab-critical-event-panel.jsx`), Daftar Pantau Kritis | Empat keadaan; nol *digantikan koreksi* |
| Penyelesaian order (`lab-order-process-rules.js`) | Butir `NotReleased`, `CriticalEventUnreported` |
| Beranda Lab (`laboratory-dashboard-rules.js:79`, `lab-dashboard-slice.jsx`) | Kartu *Menunggu validasi* untuk semua disiplin |
| Setelan Disiplin (`master-data/lab-discipline-setting/`, `lab-patient-delivery-setting-section.jsx`) | Bagian aktivasi penyerahan per disiplin — pola yang dipakai ulang |
| Data induk alasan koreksi (`master-data/lab-result-correction-reasons/`) | Ada; dipakai *Kembalikan ke analis* |

### Kebutuhan layar — hasil terrilis (`F24-1`, `F24-3`)

| Tempat | Isi |
|---|---|
| Baris hasil PK/MB dan kepala laporan PA | Dari `correction` (`r55` 50.6): lencana berhuruf ***Sedang diajukan koreksi*** bila `openCorrectionId` ada; ***Hasil revisi*** + tanggal-jam `lastRevisedAt` bila `isCorrected` (`LAB-FE-015`: bukan warna saja) |
| Tombol **Ajukan Koreksi** | Per baris PK/MB, per laporan PA; tampil bila hasil dirilis dan pengguna memegang `LabResultCorrection : Submit`; **aktif** hanya bila `canSubmit`, selain itu nonaktif dengan `submitBlockedReason` sebagai teks bantuan (mis. *Koreksi PK belum diaktifkan*) |
| Panel **Riwayat Versi** | Dari `GET lab-result-corrections/by-order/{labOrderId}`: per hasil yang pernah dikoreksi atau sedang diajukan — daftar versi (nomor, berlaku sejak, penyetuju, alasan, nilai) dan pengajuan (status, waktu). Versi lama tampil bertanda *Digantikan*. Panel tertutup bawaan; dibuka per hasil |

### Kebutuhan layar — formulir pengajuan (`F24-2`)

| Bagian | Isi |
|---|---|
| Wadah | **Usulan:** dialog dari halaman hasil (pola dialog *Kembalikan ke analis*); alternatif halaman tersendiri bila isian MB terlalu panjang — diminta diputuskan |
| Isi awal | Isi berlaku dari respons hasil; PK: satu isian angka (pakai `DECIMAL_FIELD_PROPS`/`parseDecimal`, **bukan** `type: "number"` yang membuang desimal) atau pilihan; MB: penyunting isolat dan kepekaan yang sama dengan formulir hasil MB; PA: isian laporan, tingkat temuan, kondisi kritis |
| Alasan | Pilihan dari `reasonOptions` (`filters/metadata`); catatan wajib bila `requiresNote` |
| Peringatan tetap | *"Selama pengajuan belum diputuskan, dokumen hasil seluruh order ini tidak dapat dicetak, diunduh, atau dikirim."* |
| Kirim | `POST lab-result-corrections` dengan `expectedResultVersion` dari data yang sedang dilihat; tombol nonaktif selama permintaan berjalan |
| Sesudah berhasil | Tutup, muat ulang hasil dan panel riwayat; tanda *Sedang diajukan koreksi* tampil |

### Kebutuhan layar — daftar dan keputusan (`F24-4`, `F24-5`)

Menu baru **Koreksi Menunggu** (usulan: tepat sesudah *Daftar Pantau Kritis*, `pathname`
`/health-services/laboratory-management/lab-result-corrections`, gerbang `LabResultCorrection : Read`). Tabel dari
`GET lab-result-corrections`: pesanan, pasien, disiplin, pemeriksaan, alasan, pengaju, lama menunggu, status; penyaring
disiplin dan status (bawaan *Menunggu*). **Tanpa nilai** di tabel. Baris membuka rincian.

| Rincian | Isi |
|---|---|
| Perbandingan | *Hasil berlaku* dan *Usulan koreksi* berdampingan; ruas yang berbeda ditandai berhuruf (*berubah*) |
| Tombol | Dari `allowedActions` saja: **Setujui**, **Tolak**, **Tarik**; selain itu tidak tampil. `approveBlockedReason` tampil sebagai teks |
| Setujui oleh pengaju sendiri (PK/MB) | Bila `selfApprovalRequiresReason`: pilihan `exceptionReasonOptions` wajib + catatan bila dituntut, dengan keterangan *"Anda menyetujui pengajuan sendiri. Alasan pengecualian dicatat."* |
| Tolak | Alasan penolakan wajib |
| Konfirmasi Setujui | *"Hasil {pemeriksaan} akan diganti menjadi versi {n+1}. Versi lama tetap tersimpan."* |

### Beranda, setelan, dan titik sentuh (`F24-6`..`F24-10`)

| Butir | Isi |
|---|---|
| `F24-6` Kartu Beranda | *Koreksi menunggu persetujuan* dari `awaitingCorrection`: `Available` → angka (klik membuka *Koreksi Menunggu*); `NoReleaseAuthority` → kartu **tidak tampil**; `Unavailable` → *tidak dapat dimuat* (bukan 0). Kartu *Menunggu validasi* tidak berubah (`AC-429`) |
| `F24-7` Setelan aktivasi | Bagian baru **Koreksi Hasil** di halaman Setelan Disiplin, di samping bagian penyerahan (pola `lab-patient-delivery-setting-section.jsx`): per disiplin sakelar aktif, alasan wajib, dan — khusus PK/MB saat mengaktifkan — centang *Teken klinis LAB-SIGN-002 sudah ada* + rujukan; riwayat perubahan; gerbang `LabResultCorrectionSetting : Read/Update` |
| `F24-8` Panel hasil pasien | Kode `CorrectionPending` → pesan backend (menyebut pemeriksaan) + tautan ke Riwayat Versi; tombol cetak/unduh/kirim nonaktif beralasan |
| `F24-9` Penyelesaian order | Dialog `LAB_ORDER_COMPLETION_BLOCKED` membedakan butir `kind = CorrectionPending` (*Sedang diajukan koreksi* + tautan ke *Koreksi Menunggu*) |
| `F24-10` Kejadian kritis | Keadaan `SupersededByCorrection` → *Digantikan koreksi* (berhuruf); hasil percobaan `Superseded` → *Dihentikan*; tombol *Lapor Kritis* tidak tampil bagi kejadian itu |
| `F24-11` Layar dokter dan rekam medis | **Tidak** disentuh slice ini — tampilan *pernah diralat* dan riwayat versi di berkas pasien milik Rekam Medis (`RM-DEC`, `LAB-COORD-027`) |

### Aksi per peran

| Peran | Lihat tanda dan riwayat | Ajukan / tarik | Daftar *Koreksi Menunggu* | Setujui / tolak | Aktivasi |
|---|:---:|:---:|:---:|:---:|:---:|
| Analis (tanpa kode klinis) | ✓ | — | — | — | — |
| Dokter lab pemegang `LAB-VAL-*` | ✓ | ✓ (disiplinnya) | ✓ | menurut `LAB-REL-*` | — |
| Dokter lab pemegang `LAB-REL-*` | ✓ | menurut `LAB-VAL-*` | ✓ | ✓ (disiplinnya; rangkap hanya PK/MB beralasan) | — |
| Kepala Instalasi | ✓ | menurut kode | ✓ | menurut kode | ✓ |
| Dokter pemesan/DPJP | — (layar Lab) | — | — | — | — |

### Penanganan keadaan

| Keadaan | Tampilan |
|---|---|
| `409` `VAL-205` | Pesan backend (arahan prosedur manual); dialog ditutup |
| `409` `VAL-207`, `VAL-214`, `VAL-217` | Pesan backend + muat ulang data |
| `422` `VAL-208`..`VAL-210`, `VAL-213`, `VAL-215` | Pesan backend di dekat isian; dialog tetap terbuka berisi isian |
| `403` | *"Anda tidak memiliki akses untuk tindakan ini."* |
| `503` | *"Data kewenangan klinis tidak dapat dibaca. Coba lagi beberapa saat."* |
| Kirim ganda | Tombol nonaktif selama permintaan berjalan |
| Data basi | Token `version`/`expectedResultVersion` selalu dari pembacaan terakhir; sesudah keputusan, hasil, panel riwayat, panel pasien, dan kartu Beranda dimuat ulang |

### Butir yang diminta disetujui

| No | Butir |
|---|---|
| `F24-1` | Lencana *Sedang diajukan koreksi* dan *Hasil revisi* + tombol *Ajukan Koreksi* per hasil di halaman hasil |
| `F24-2` | Formulir pengajuan sebagai **dialog** berisi isi berlaku (alternatif: halaman tersendiri) |
| `F24-3` | Panel *Riwayat Versi* di halaman hasil |
| `F24-4` | Menu baru *Koreksi Menunggu* sesudah *Daftar Pantau Kritis* |
| `F24-5` | Rincian berdampingan berlaku vs usulan; tombol dari `allowedActions` |
| `F24-6` | Kartu Beranda tersaring kode rilis; tersembunyi tanpa kode; *tidak dapat dimuat* saat gagal |
| `F24-7` | Bagian *Koreksi Hasil* di Setelan Disiplin, bukan halaman setelan baru |
| `F24-8` | Panel hasil pasien menampilkan `CorrectionPending` |
| `F24-9` | Dialog penyelesaian membedakan *Sedang diajukan koreksi* |
| `F24-10` | Kejadian kritis *Digantikan koreksi* dan percobaan *Dihentikan* |
| `F24-11` | Nol perubahan layar dokter dan rekam medis dalam slice ini |

### Berkas yang terdampak

Baru: `lab-result-correction.service.js`, `use-lab-result-corrections.jsx`, `lab-result-correction-rules.js`,
`lab-result-correction-dialog.jsx`, `lab-result-version-history-panel.jsx`, `lab-result-correction-queue-view.jsx` +
rincian + `page.jsx`; `lab-result-correction-setting.service.js`, `lab-result-correction-setting-section.jsx`. Diubah:
`lab-clinical-pathology-result-columns.jsx`, `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-result-form.jsx`,
`lab-pathology-report-view.jsx`, `lab-result-v1-layout.jsx`, `lab-patient-result-rules.js`, `lab-patient-result-panel.jsx`,
`lab-critical-event-panel.jsx`, `lab-critical-event-rules.js`, `lab-order-process-rules.js`,
`laboratory-dashboard-rules.js`, `lab-dashboard-slice.jsx`, halaman Setelan Disiplin, `menu-items.jsx`.

### Uji yang dibutuhkan

Uji unit aturan (tombol × izin × `canSubmit`, `allowedActions`, perbandingan ruas berubah, kartu tiga keadaan, butir
penyelesaian, kode gerbang); E2E API tiruan `r55` untuk ajukan (PK, MB, PA), tarik, setujui oleh orang kedua, rangkap
PK beralasan, rangkap PA ditolak, tolak beralasan, gerbang tertahan dan terlepas, kartu Beranda, setelan aktivasi —
**enum dikirim sebagai angka** pada API tiruan (`enum-lab-dikirim-angka`); uji peramban akun nyata sesudah migration
diterapkan, dengan dua akun pemegang kode rilis.
