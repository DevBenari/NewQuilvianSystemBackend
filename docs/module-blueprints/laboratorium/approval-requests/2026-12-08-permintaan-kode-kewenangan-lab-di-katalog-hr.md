# `LAB-REQ-027` — Permintaan persetujuan: enam kode kewenangan Laboratorium di katalog kewenangan klinis Human Resource

| Field | Nilai |
| --- | --- |
| Request ID | `LAB-REQ-027` |
| Koordinasi | `LAB-COORD-016` |
| Tanggal | 2026-12-08 |
| Diajukan oleh | Yoga Aji Pratama, pemilik modul Laboratorium |
| Ditujukan kepada | Pemilik modul **Human Resource** (`human-resource`), yaitu pemilik teknis menurut `HRD-DEC-015`. Pemilik kebijakan bisnis Human Resource masih terbuka (`HRD-Q-01`), jadi mohon permintaan ini diteruskan bila ada pihak lain yang berwenang atas katalog kewenangan klinis |
| Sifat | **Permintaan persetujuan dan pemasangan data** di katalog milik Human Resource. Laboratorium **tidak** menulis ke katalog maupun kredensial Human Resource; Laboratorium hanya membacanya |
| Status | `disusun, belum dikirim` |
| Yang diminta | Tiga butir, masing-masing boleh dijawab terpisah (bagian 6) |
| Rujukan Laboratorium | `LAB-DEC-148` (penunjukan pemvalidasi dan perilis disimpan pada kredensial Human Resource), `LAB-DEC-311` dan `BR-159` (decision log revision 152, closure pass putaran 39) |
| Source yang diperiksa | Backend `1a112875` (branch `yoga`) |

---

## 1. Ringkasnya

Di Laboratorium, hasil pemeriksaan pasien baru **resmi** setelah divalidasi dokter dan dirilis oleh orang lain. Siapa yang
boleh memvalidasi dan merilis **tidak** disimpan di Laboratorium. Laboratorium membacanya dari **kredensial kewenangan
klinis di Human Resource** (`WfpClinicalPrivilege`). Polanya sama dengan Kamar Operasi.

Agar bacaan itu bekerja, katalog kewenangan klinis Human Resource (`MstClinicalPrivilegeCatalog`) harus memuat kode
yang **sama persis** dengan kode yang dicari Laboratorium. Selama kodenya belum ada di katalog produksi, setiap validasi
dan rilis ditolak. Penolakan itu memang perilaku yang benar, bukan kerusakan.

Laboratorium meminta tiga hal:

| Butir | Permintaan singkat |
| --- | --- |
| **1** | Menyetujui **enam kode** kewenangan Laboratorium beserta namanya |
| **2** | Memasang keempat kode Patologi Klinik dan Mikrobiologi ke katalog **produksi** lewat jalur milik Human Resource |
| **3** | Memilih cara jangka panjang untuk kode yang tidak dibangkitkan otomatis (lihat bagian 3) |

Laboratorium tidak meminta perubahan aturan kredensial, alur kredensialing, maupun layar Human Resource.

---

## 2. Butir 1 — Enam kode yang dimohon

| Kode | Nama yang diusulkan | Disiplin | Kegunaan | Status di Laboratorium |
| --- | --- | --- | --- | --- |
| `LAB-VAL-PK` | Validasi hasil Patologi Klinik | Patologi Klinik | Dokter pemegangnya boleh memvalidasi hasil PK | Sudah dipakai kode (`LabClinicalPrivilegeCodes`) |
| `LAB-REL-PK` | Rilis hasil Patologi Klinik | Patologi Klinik | Pemegangnya boleh merilis hasil PK yang sudah divalidasi orang lain | Sudah dipakai kode |
| `LAB-VAL-MB` | Validasi hasil Mikrobiologi | Mikrobiologi | Sama, untuk Mikrobiologi | Sudah dipakai kode |
| `LAB-REL-MB` | Rilis hasil Mikrobiologi | Mikrobiologi | Sama, untuk Mikrobiologi | Sudah dipakai kode |
| `LAB-VAL-PA` | Validasi laporan Patologi Anatomi | Patologi Anatomi | Sama, untuk Patologi Anatomi | **Usulan.** Validasi PA belum dibangun |
| `LAB-REL-PA` | Rilis laporan Patologi Anatomi | Patologi Anatomi | Sama, untuk Patologi Anatomi | **Usulan.** Rilis PA belum dibangun |

**Kenapa harus sama persis.** Laboratorium mencocokkan kode huruf demi huruf. Kode `LAB-VAL-PK ` (berspasi di ujung) atau
`lab-val-pk` dianggap kode lain, sehingga dokter pemegangnya tetap ditolak.

**Kenapa kode PA ikut sekarang.** Supaya permintaan ke Human Resource cukup sekali. Kedua kode PA boleh disetujui sekarang
dan **dipasang belakangan**, saat validasi PA dibangun (butir 2 hanya meminta empat kode pertama).

**Yang sudah diketahui Human Resource.** Uji `AT-HRD-OPP-22` pada laporan `BE-HRD-235` (rekredensialing) sudah memakai
`LAB-VAL-PK` dan `LAB-REL-PK`: putusan cabut kewenangan mengunci validasi dan rilis Laboratorium seketika. Jadi kode ini
sudah dikenal alur Human Resource sendiri; yang belum ada adalah persetujuan resminya dan barisnya di katalog produksi.

---

## 3. Butir 2 dan 3 — Cara kode masuk katalog

### Keadaan hari ini

#### Corporate / Human Resource / Master Data / Clinical Privilege Catalog

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/human-resource/master-data/clinical-privilege-catalogs` | Menambah satu baris katalog | `[AccessPermission("ClinicalPrivilegeCatalog", "Create")]` |
| `PUT` | `/api/v1/corporate/human-resource/master-data/clinical-privilege-catalogs/{id}` | Mengubah satu baris katalog | `[AccessPermission("ClinicalPrivilegeCatalog", "Update")]` |

Jalur tambah **selalu membangkitkan kode sendiri** berbentuk `CPC-RSMMC-#####` (`GenerateCodeAsync`). Isi permintaan
(`CreateClinicalPrivilegeCatalogRequest`) dan jalur ubah **tidak** punya ruas kode. Jadi kode `LAB-VAL-PK` tidak dapat dibuat
lewat layar maupun API Human Resource.

**Contoh.** Admin Human Resource menambah baris *Validasi hasil Patologi Klinik* lewat layar. Baris tersimpan dengan kode
`CPC-RSMMC-00031`, bukan `LAB-VAL-PK`. dr. Bima lalu diberi kewenangan `CPC-RSMMC-00031`, dan Laboratorium tetap menolaknya.

Di lingkungan uji devYoga, empat kode pertama dimasukkan **lewat SQL bertransaksi** pada 2026-10-06, atas persetujuan
pemilik modul Laboratorium. Itu cara uji, bukan cara produksi. Uji nyata validasi dan rilis PK (dr. Bima) serta
Mikrobiologi (dr. Nabila) lulus dengan kode tersebut.

### Butir 2 — Pemasangan di produksi

Laboratorium meminta keempat kode PK dan Mikrobiologi dipasang ke katalog produksi **lewat jalur yang dipilih dan
dijalankan Human Resource**. Contohnya seeder milik Human Resource atau skrip data yang ditinjau Human Resource.
Laboratorium tidak menjalankan SQL ke katalog Human Resource.

### Butir 3 — Cara jangka panjang

| Pilihan | Isi | Akibat |
| --- | --- | --- |
| **A** *(diusulkan Laboratorium)* | Human Resource memasang kode tetap lewat **seeder atau data awal miliknya**, tanpa mengubah layar | Kode sama di semua lingkungan. Layar tetap membangkitkan `CPC-RSMMC-#####` untuk baris lain |
| **B** | Jalur tambah Human Resource **menerima kode manual** bila diisi, dan tetap membangkitkan kode bila dikosongkan | Admin dapat memasang kode sendiri lewat layar. Butuh task backend Human Resource |
| **C** | Laboratorium **mengikuti kode bangkitan** Human Resource | Nilai kode berbeda per lingkungan, sehingga konstanta Laboratorium harus disesuaikan per lingkungan. Laboratorium **tidak** menyarankan pilihan ini: kode kewenangan disimpan sebagai konstanta yang diubah lewat tinjauan kode, agar tidak dapat diarahkan ulang dari layar |

---

## 4. Yang tidak diminta

- Perubahan tabel, alur kredensialing, rekredensialing, atau layar Human Resource (kecuali Human Resource memilih B).
- Penetapan **siapa** pemegang kewenangan. Nama pemvalidasi dan perilis ditetapkan Kepala Instalasi Laboratorium, lalu
  dicatat pada kredensial Human Resource lewat jalur yang sudah ada. Laboratorium meminta namanya secara terpisah
  (`LAB-REQ-028`).
- Izin akses layar Laboratorium (`LabExaminationResult : Validate/Release/Return`). Izin itu diberikan lewat Role Access dan
  bukan urusan katalog.

---

## 5. Apa yang terjadi sesudah kode terpasang

1. Admin Human Resource mencatat kewenangan `LAB-VAL-PK` bagi dr. Bima dan satu dokter Sp.PK lain yang ditetapkan, aktif
   sejak tanggal tertentu.
2. Laboratorium membaca kewenangan itu saat dokter menekan *Validasi*. Kewenangan yang kedaluwarsa, nonaktif, atau dicabut
   membuat tindakan ditolak.
3. Patologi Klinik boleh dipakai sungguhan setelah seluruh syarat go-live Laboratorium terpenuhi (`BR-159`), termasuk dua
   pemegang validasi per disiplin. Mikrobiologi menyusul dengan cara yang sama.

**Bila permintaan ini belum dijawab**, tidak ada disiplin Laboratorium yang dapat memakai validasi dan rilis sungguhan.
Pekerjaan lain Laboratorium tidak tertahan.

---

## 6. Cara menanggapi

Mohon jawab **per butir**:

| Butir | Pilihan |
| --- | --- |
| 1 — Enam kode dan namanya | **Setuju** / **Setuju dengan perubahan nama atau kode** (tuliskan; bila kode berubah, Laboratorium menyesuaikan konstantanya lewat tinjauan kode) / **Tolak** (tuliskan alasannya) |
| 2 — Pemasangan empat kode PK dan Mikrobiologi di produksi | **Dipasang Human Resource** (sebutkan jalurnya dan perkiraan waktunya) / **Minta Laboratorium menyiapkan skrip untuk ditinjau Human Resource** |
| 3 — Cara jangka panjang | **A** / **B** / **C** / pilihan lain (tuliskan) |

Sebutkan juga nama pemilik yang menjawab, supaya registry modul dapat dilengkapi.

---

## 7. Riwayat

| Tanggal | Peristiwa |
| --- | --- |
| 2026-12-08 | Disusun Laboratorium atas `LAB-DEC-311` (closure pass putaran 39). Status `disusun, belum dikirim` |
