# Acceptance Test Matrix — Modul Laboratorium

| Field | Value |
|---|---|
| Blueprint ID | `LAB-BP-001` |
| Revision | `25` — 2026-12-16: amandemen `S6-1` koreksi ganti nilai sesudah rilis, `T-S6-01`..`T-S6-23` (kontrak **`approved`** 2026-12-16, seluruhnya *Belum*). `24` — 2026-12-08: status `T-S21-01`..`10` disegarkan dari laporan `FE-LAB-63` dan `FE-LAB-64` — delapan **Lulus**, `T-S21-03` **Lulus sebagian**, `T-S21-08` tetap **Belum** (menunggu `LAB-REQ-026` dan `MVP-18c`). Isi uji dan hasil yang diharapkan tidak berubah. Sebelumnya `23` — 2026-12-08: amandemen jalan pintas pendaftaran pasien baru `S21-1` — `T-S21-01`..`10`, seluruhnya **Belum** (kontrak `approved` 2026-12-08). Sebelumnya `22` — 2026-11-27: amandemen penyerahan hasil kepada pasien `S17-1` — `T-S17-01`..`14`, seluruhnya **Belum** (kontrak `draft`). Sebelumnya `21` — 2026-11-25: amandemen penjadwalan ulang `S20-1` — `T-S20-01`..`18`, seluruhnya **Belum** (kontrak `draft`). Sebelumnya `20` — 2026-10-21: **hasil `T-S16B-01`..`16` dicatat — seluruhnya lulus** (harness `BE-LAB-96`..`100`, HTTP dan peramban dengan akun asli dr. Bima dan Gilang, data uji `MVP-15e`). Sebelumnya `19` — 2026-10-20: uji `T-S16B-01`..`16` untuk Laporan Pembatalan, Statistik Pesanan, dan `VAL-155` (`AC-326`..`AC-337`), belum dapat dijalankan. Sebelumnya `18` — 2026-10-14: uji `T-V1-01`..`T-V1-10` untuk kolom tabel v1 (`r47`) dan kartu halaman hasil v1 (`r48`) dengan akun asli dr. Bima dan Gilang, seluruhnya lulus. Sebelumnya `17` — 2026-10-09: `AC-323`..`AC-325` (rencana ulang sesudah wadah dibatalkan, putaran 29, `r46` `approved` lewat `LAB-REQ-023`). Sebelumnya `16` — amandemen 2026-10-09: lapis uji `AC-318`..`AC-322` (CITO dari pemesanan sampai ke pemeriksaan, putaran 28, `LAB-API-v1` `r45` `approved` lewat `LAB-REQ-022`). Sebelumnya `15` — amandemen 2026-10-08 (ketiga): lapis uji `AC-294`..`AC-301` dan `VAL-154` (BR-140 Beranda, kontrak usulan `LAB-REQ-021`). Sebelumnya `14` — amandemen 2026-10-08 (kedua): `AC-314`..`AC-317` (putaran 27, kontrak usulan `LAB-REQ-020`). Sebelumnya `13` —amandemen 2026-10-08: `AC-302`..`AC-313` (BR-141, kontrak usulan `LAB-REQ-019`). Sebelumnya `12` — amandemen 2026-10-07 (kedua): `AC-289`..`AC-293` (BR-139, kontrak usulan `LAB-REQ-017`). Sebelumnya `11` — amandemen 2026-10-07: `AC-276`..`AC-282` (susulan putaran 22) dan `AC-283`..`AC-288` (BR-138, kontrak usulan `LAB-REQ-016`). Sebelumnya `10` — amandemen 2026-09-28, tiga laporan operasional (`S16a`) — kontraknya disetujui hari yang sama. Sebelumnya `9` — amandemen 2026-09-25 ketiga (penyelesaian order, hasil resmi, label keadaan). Sebelumnya `8` — amandemen 2026-09-25 kedua (`S4d-1`). Sebelumnya `7` — amandemen 2026-09-25 (`S4`). Sebelumnya `6` — amandemen 2026-09-24 |
| Status | `draft` |
| Scope | Slice `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15`. **Revision 4 menambah amandemen Penerimaan Sampling/Specimen** — lihat bagian 11 |
| Backend SHA | Revision 1-3: `c87d9c0`. **Revision 4: `466a7127`**, diverifikasi tidak berubah pada `9067fa73` |
| Frontend SHA | `688daff90` |
| Contract version | `LAB-API-v1` r3, `LAB-STATE-v1` r2, `LAB-VAL-v1` r3, `LAB-INT-v1` r3, `LAB-PERM-v1` r3 — `approved` 2026-09-02 |

Matriks ini memuat **jalur gagal**, bukan hanya jalur berhasil. Pengujian yang hanya membuktikan
jalur berhasil tidak membuktikan apa pun tentang keamanan modul.

Acuan `AC-nn` berasal dari `00-interview-decisions.md`.

---

## 1. Pengujian yang Sudah Ada dan Wajib Tetap Lulus

Tiga puluh pengujian pada `c87d9c0` sudah membuktikan sebagian invariant. Pekerjaan ini
**tidak boleh** memecahkannya; yang boleh berubah hanyalah satuan datanya.

| Berkas | Jumlah | Yang dibuktikan |
|---|---:|---|
| `Tests/QuilvianSystemBackend.BillingTests/Laboratory/LaboratorySpecimenLifecycleTests.cs` | 18 | Siklus hidup sampel, kelayakan tagih, ambil ulang, pembatalan, konkurensi |
| `Tests/QuilvianSystemBackend.BillingTests/Laboratory/LaboratoryAuthorityTests.cs` | 12 | Batas kewenangan finansial, pemisahan permission, bentuk barcode, kesesuaian enum |

> **Angka dikoreksi 2026-09-02.** Revision sebelumnya menulis 31 dan 19. Hitungan sebenarnya
> pada `HEAD` adalah **18** atribut `[Fact]` dan nol `[Theory]` pada berkas siklus hidup — berkas
> itu memuat 19 method publik, satu di antaranya method bantu, bukan pengujian. Totalnya 30.

### Pengujian lama yang **wajib disesuaikan** akibat `LAB-DEC-024`

| Pengujian | Kenapa berubah | Yang harus tetap benar |
|---|---|---|
| `#DuaKomponenLayakSatuDitolak_MenagihTigaRatusLimaPuluhRibu` | Tiga komponen kini menjadi tiga wadah berisi satu pemeriksaan, atau satu wadah berisi beberapa | Jumlah rupiah yang diserahkan tetap Rp350.000 |
| `#PenetapanLayak_MembentukTepatSatuFaktaDanSatuBarisTagihan` | Satu wadah kini dapat menerbitkan lebih dari satu fakta | Jumlah fakta sama dengan jumlah pemeriksaan yang ditopang |
| `#PengambilanUlang_MempertahankanSampelDitolakDanTautanSebabnya` | Ambil ulang kini memindahkan seluruh pemeriksaan | Wadah lama tetap terlihat dan tertaut |

---

## 1b. Alur Pemesanan Lintas Unit

Ditambahkan 2026-09-02 setelah `roadmap/traceability.md` menemukan `AC-11` tidak punya baris uji
mana pun, padahal `LAB-DEC-009` sudah menetapkannya dan `BE-LAB-01` menambah kolom pada
`LabOrder` sehingga jalur pembuatan pesanan ikut tersentuh.

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-11 | Membuat pesanan lab dari kunjungan Rawat Jalan | Integration | Pesanan terbentuk; `EncounterId` menunjuk kunjungan ber-`EncounterType` `Outpatient` |
| AC-11 | Membuat pesanan lab dari kunjungan Rawat Inap | Integration | Alur kerjanya **sama persis**; tidak ada cabang khusus per jenis kunjungan |
| AC-11 | Membuat pesanan lab dari kunjungan IGD | Integration | Alur kerjanya sama persis; `EncounterType` `Emergency` |
| AC-11 | Ketiganya setelah kolom `Discipline` ditambahkan `BE-LAB-01` | Integration | Ketiga alur tetap lulus; kolom baru terisi dan tidak memaksa cabang baru |

**Kenapa ini diuji, padahal kemampuannya sudah ada.** `CAP-08` menyatakan kunjungan dari ketiga
unit sudah tersedia di tingkat data tanpa perubahan apa pun. Yang belum pernah dibuktikan adalah
bahwa **alur kerjanya benar-benar sama** untuk ketiganya, dan bahwa penambahan kolom disiplin
tidak diam-diam melahirkan cabang khusus per jenis kunjungan.

---

## 2. Slice `S1a` — Penandaan Cito

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-18 | Dokter pemesan menandai pesanannya sebagai cito | Integration | `Urgency` menjadi `Cito`; `UrgencyMarkedAt` dan `UrgencyMarkedByUserId` terisi; satu baris riwayat terbentuk |
| AC-18 | **Gagal** — dokter lain mencoba menandai cito pesanan yang bukan miliknya | Integration | `403`, pesan `VAL-03`; tidak ada perubahan data |
| AC-18 | **Gagal** — menandai cito pesanan yang sudah `Completed` | Integration | `409`, pesan `VAL-04` |
| AC-18 | Mengembalikan pesanan cito menjadi biasa | Integration | `Urgency` menjadi `Routine`; riwayat bertambah satu baris |

---

## 3. Slice `S2` — Wadah dan Pemeriksaan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-35 | Merencanakan satu wadah berisi dua pemeriksaan | Integration | Satu baris wadah dengan satu barcode; dua baris pemeriksaan menunjuk wadah itu |
| AC-35 | **Gagal** — merencanakan wadah tanpa satu pun pemeriksaan | Integration | `422`, pesan `VAL-05` |
| AC-35 | **Gagal** — memasukkan jenis pemeriksaan yang sama dua kali pada satu wadah | Integration | `422`, pesan `VAL-07` |
| AC-36 | Menolak wadah yang menopang dua pemeriksaan | Integration | Wadah `Rejected`; **kedua** pemeriksaan `Voided`; tidak ada fakta terbit |
| AC-36 | **Gagal** — mencoba menolak satu pemeriksaan saja pada wadah berisi dua | Integration | `422`, pesan `VAL-13`; tidak ada perubahan status |
| AC-37 | Menyatakan layak wadah yang menopang dua pemeriksaan bertarif Rp150.000 dan Rp120.000 | Integration | Dua fakta kelayakan tagih terbit; masing-masing membawa salinan tarifnya sendiri |
| AC-37 | **Gagal** — menyatakan layak wadah yang belum pernah diterima | Integration | `409`, pesan `VAL-08`; tidak ada fakta terbit |
| AC-38 | Ambil ulang atas wadah yang ditolak | Integration | Wadah baru terbentuk, menampung seluruh pemeriksaan dari wadah lama; wadah lama tetap ada dan tertaut |
| AC-38 | **Gagal** — ambil ulang tanpa mengisi sebab | Integration | `422`, pesan `VAL-14` |
| AC-12 | Fakta kelayakan tagih terbit tepat pada perpindahan ke `Accepted` | Integration | Waktu fakta sama dengan waktu perpindahan; tidak ada fakta sebelum itu |
| `INV-05` | Dua petugas menyatakan layak wadah yang sama bersamaan | Integration | Hanya satu berhasil; yang lain `409` |
| `INV-06` | Menyatakan layak dua kali berturut-turut | Integration | Jumlah fakta tetap sama dengan jumlah pemeriksaan; tidak berlipat |
| AC-13 | Menelusuri seluruh model dan service Laboratorium | Unit | Tidak ditemukan properti maupun method finansial |

---

## 4. Slice `S3` — Batas Nilai dan Batas Kritis

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-24 | Membuat tiga baris batas Hemoglobin: pria dewasa, wanita dewasa, dan anak | Integration | Ketiganya tersimpan; tidak ada yang menolak yang lain |
| AC-24 | **Gagal** — membuat baris keempat dengan kombinasi pemeriksaan, jenis kelamin, dan umur yang sama | Integration | `409`, pesan `VAL-21` |
| AC-25 | Menelusuri skema `MstProcedure` setelah seluruh migration dijalankan | Unit | Tidak ada satu pun kolom baru yang ditambahkan modul Laboratorium |
| AC-28 | Membuat batas nilai protein urin berbentuk pilihan dengan lima pilihan | Integration | Lima baris pilihan tersimpan; `P3` dan `P4` bertanda kritis |
| AC-28 | **Gagal** — membuat batas berbentuk angka tanpa satuan | Integration | `422`, pesan `VAL-22` |
| AC-28 | **Gagal** — membuat batas berbentuk pilihan tanpa satu pun pilihan | Integration | `422`, pesan `VAL-23` |
| AC-28 | **Gagal** — membuat batas berbentuk angka disertai daftar pilihan | Integration | `422`, pesan `VAL-24` |
| — | **Gagal** — batas kritis bawah 4,0 pada Kalium bernormal 3,5–5,1 | Integration | `422`, pesan `VAL-26` |
| AC-33 | Kepala instalasi mengubah batas normal Hemoglobin | Integration | Perubahan langsung berlaku; satu baris riwayat terbentuk tanpa penyetuju |
| AC-33 | Kepala instalasi mengajukan perubahan batas kritis Kalium dari 6,0 menjadi 8,0 | Integration | Pengajuan `Submitted`; **batas pada `LabValueBound` tidak berubah** |
| AC-33 | **Gagal** — mencoba mengubah batas kritis lewat endpoint ubah biasa | Integration | `422`, pesan `VAL-28`; batas tidak berubah |
| AC-33 | Pihak klinis menyetujui pengajuan | Integration | Batas kritis berubah menjadi 8,0; riwayat terbentuk dengan penyetuju terisi |
| AC-33 | **Gagal** — pengaju menyetujui pengajuannya sendiri | Integration | `403`, pesan `VAL-33`; batas tidak berubah |
| AC-33 | **Gagal** — mengajukan perubahan kedua saat pengajuan pertama belum diputuskan | Integration | `409`, pesan `VAL-32` |
| AC-34 | Menelusuri riwayat setelah beberapa perubahan | Integration | Setiap perubahan punya kolom, nilai lama, nilai baru, pelaku, waktu, dan alasan |

---

## 5. Slice `S7` — Daftar Kerja dan Keterlambatan Cito

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-10 | Empat belas pesanan biasa masuk pukul 10.00, satu pesanan cito masuk pukul 10.05 | Integration | Pesanan cito berada di urutan pertama daftar kerja, bukan urutan kelima belas |
| AC-10 | Dua pesanan cito dengan waktu masuk berbeda | Integration | Keduanya di atas pesanan biasa; di antara keduanya diurutkan menurut waktu masuk |
| AC-17 | Kalium cito berbatas 60 menit, wadah layak pukul 09.00, belum dirilis sampai pukul 10.20 | Integration | Muncul pada daftar pantau keterlambatan dengan kelebihan waktu 20 menit |
| AC-17 | Kalium cito berbatas 60 menit, selesai pukul 09.45 | Integration | **Tidak** muncul pada daftar pantau keterlambatan |
| `VAL-39` | Pesanan cito untuk pemeriksaan yang belum punya batas waktu cito | Integration | Tidak dianggap terlambat; ditampilkan berketerangan batas waktu belum diatur |
| — | **Gagal** — pengguna tanpa kewenangan membuka daftar kerja | Integration | `403` |

---

## 6. Slice `S10` — Fakta Kelayakan Tagih

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-37 | Satu wadah dua pemeriksaan dinyatakan layak | Integration | Dua fakta `ChargeEligibility`; `SourceItemId` menunjuk identitas **pemeriksaan**, bukan wadah |
| AC-12 | Wadah ditolak | Integration | Tidak ada fakta apa pun terbit |
| — | Pembatalan pemeriksaan yang sudah layak tagih | Integration | Satu fakta `ClinicalCancellation` terbit; tagihan **tidak** dihapus oleh Laboratorium |
| — | Pembatalan pemeriksaan yang belum pernah layak tagih | Integration | Fakta berstatus `SuppressedNoPriorCharge`, atau tidak terbit sama sekali |
| — | Ambil ulang karena kesalahan internal rumah sakit | Integration | Jumlah fakta kelayakan tagih untuk pemeriksaan itu tetap satu, bukan dua |
| AC-13 | Menelusuri isi fakta yang diterbitkan | Unit | Tidak memuat keputusan tagihan, status pembayaran, refund, maupun pembalikan |

---

## 7. Slice `S11` — Alasan Penolakan Sampel

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-26 | Kepala instalasi menambah alasan "Sampel tidak diberi label" | Integration | Alasan tersimpan; penanda kesalahan internal bernilai bawaan, tidak dapat diisi dari permintaan |
| AC-26 | **Gagal** — kepala instalasi mencoba mengubah penanda kesalahan internal | Integration | `403`, pesan `VAL-37`; penanda tidak berubah |
| AC-26 | Administrator sistem menyetel penanda kesalahan internal | Integration | Penanda berubah; tercatat pada logger |
| AC-26 | **Gagal** — menambah alasan dengan kode yang sudah dipakai | Integration | `409`, pesan `VAL-36` |
| AC-26 | **Gagal** — menonaktifkan alasan terakhir yang masih aktif | Integration | `422`, pesan `VAL-38` |
| — | Menolak wadah memakai alasan yang menuntut catatan, tanpa mengisi catatan | Integration | `422`, pesan `VAL-12` |

---

## 7b. Slice `S1a` — Cito dan Duplo pada Pemeriksaan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-39 | Satu pesanan berisi Kalium bertanda cito dan Kolesterol biasa | Integration | Hanya Kalium naik ke urutan atas daftar kerja; Kolesterol tetap di antrean biasa |
| AC-40 | **Gagal** — mencoba menyetel penanda cito pada pesanan, bukan pemeriksaan | Integration | Ditolak; tidak ada endpoint kesegeraan pada grup Lab Order |
| AC-40 | Menandai satu pemeriksaan dikerjakan ganda | Integration | `IsDuplo` bernilai benar pada baris pemeriksaan itu saja |
| — | **Gagal** — dokter lain menandai cito pemeriksaan pada pesanan yang bukan miliknya | Integration | `403`, pesan `VAL-03` |

---

## 7c. Slice `S13a` dan `S13b` — Pendaftaran Pasien

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-44 | Mendaftarkan pasien datang langsung dari layar Laboratorium | Integration | Kunjungan terbentuk oleh Registrasi dengan `IsWalkIn` benar dan sumber pendaftaran `WalkIn`; pesanan lab menempel padanya |
| AC-45 | Menelusuri seluruh kode Laboratorium | Unit | Tidak ditemukan satu pun penulisan ke tabel kunjungan maupun tabel pasien |
| AC-46 | Mendaftarkan pasien rujukan luar | Integration | Kunjungan menyimpan penunjuk instansi perujuk, penunjuk dokter perujuk, dan nomor surat rujukan |
| AC-50 | **Gagal** — mengetik nama instansi perujuk sebagai teks bebas | Integration | `422`, pesan `VAL-43`; petugas diarahkan memilih dari daftar |
| — | **Gagal** — mendaftarkan pasien rujukan tanpa nomor surat rujukan | Integration | `422`, pesan `VAL-44` |
| — | **Gagal** — Registrasi menolak karena kewenangan | Integration | `403`; **tidak ada** data yang tersimpan di Laboratorium |
| — | **Gagal** — Registrasi tidak dapat dihubungi | Integration | `503`; tidak ada kunjungan setengah jadi, tidak ada pesanan yatim |
| — | Permintaan pendaftaran yang sama dikirim dua kali | Integration | Satu kunjungan saja; permintaan kedua mengembalikan kunjungan yang sama |

**Skenario yang paling penting dibuktikan.** Yang terakhir — kirim ganda. Bila gagal, satu
pasien mendapat dua kunjungan pada hari yang sama, pesanan lab terbelah, hasil tersebar, dan
Billing menerima dua konteks tagihan.

---

## 7d. Slice `S14` — Katalog, Harga, dan Cakupan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-43 | Membuka layar pemesanan dan memilih tiga pemeriksaan | Integration | Harga satuan, subtotal, dan total tampil; **tidak ada** baris tagihan yang terbentuk |
| AC-47 | Menelusuri seluruh tabel milik Laboratorium | Unit | Tidak ditemukan tabel tarif; harga selalu berasal dari `MstTariff` |
| AC-48 | **Gagal** — mengubah tarif lewat endpoint modul Laboratorium | Integration | `403`, pesan `VAL-50`; tidak ada endpoint tulis pada grup Lab Catalog |
| — | Pemeriksaan tanpa kontrak penjamin untuk penjamin pasien | Integration | Ditampilkan **tidak tercakup**; pemeriksaan **tetap dapat** dipesan |
| — | **Gagal** — pemeriksaan tanpa tarif berlaku pada tanggal kejadian | Integration | `422`, pesan `VAL-47` |
| AC-51 | **Gagal** — menambahkan Hemoglobin ke pesanan berdisiplin Mikrobiologi | Integration | `422`, pesan `VAL-46` |
| — | Pemeriksaan berpenanda laboratorium tetapi belum punya disiplin | Integration | Tidak muncul pada daftar disiplin mana pun; ada keterangan bagi kepala instalasi |

---

## 7e. Slice `S15` — Monitoring per Disiplin

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-41 | Membuka tiga daftar pantau dengan data campuran | Integration | Masing-masing hanya menampilkan pesanan berdisiplin sesuai jalurnya |
| AC-42 | Menelusuri seluruh endpoint dan tabel Laboratorium | Unit | Tidak ditemukan satu pun yang melayani Bank Darah |
| AC-19 | Menelusuri seluruh tabel dan endpoint Laboratorium — **ditambahkan 2026-09-02** | Unit | Tidak ditemukan satu pun yang menyimpan stok, pembelian, maupun pemakaian reagen (`LAB-DEC-014`) |
| — | Menyaring daftar pantau menurut penjamin, status, dan penanda cito | Integration | Hasil penyaringan sesuai; penyaring sama pada ketiga jalur |
| — | **Gagal** — pengguna tanpa kewenangan membuka daftar pantau | Integration | `403` |

---

## 7f. Penempatan Berkas

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| AC-49 | Menelusuri struktur folder backend setelah implementasi | Review | `LabValueBound`, `LabValueOption`, `MstLabRejectionReason` berada di `LaboratoryManagement/Models/`; tidak ada data induk global yang disalin ke sana |
| AC-49 | Menelusuri struktur folder frontend | Review | Seluruh menu data induk berada di `health-services/master-data/`; folder `laboratory-management` hanya berisi layar operasional |

---

## 8. Pengujian Migration

| Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|
| Menjalankan `SplitLabSpecimenIntoExamination` atas basis data berisi baris sampel lama | Migration test | Setiap baris lama menjadi satu wadah dan satu pemeriksaan; tidak ada data hilang |
| Identitas baris pemeriksaan hasil pemindahan | Migration test | Sama dengan identitas sampel lama, sehingga `BilChargeLines.SourceItemId` tetap tertaut |
| Salinan tarif setelah pemindahan | Migration test | Berada pada baris pemeriksaan, bukan pada wadah |
| Barcode setelah pemindahan | Migration test | Tetap melekat pada wadah dan tetap unik |
| **Gagal** — menjalankan migration atas basis data yang jumlah barisnya belum diverifikasi | Prosedur | Dihentikan sampai `LAB-OPEN-012` dijawab |

---

## 9. Pengujian Frontend

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `LAB-FE-006` | Membuka daftar kerja berisi pesanan cito dan biasa | Component | Pesanan cito tampil di atas, tanpa memandang waktu masuk |
| `LAB-FE-009` | Membuka layar penolakan wadah berisi dua pemeriksaan | Component | Kedua pemeriksaan terlihat sebelum tombol tolak dapat ditekan |
| `LAB-FE-010` | Menekan tolak pada wadah berisi dua pemeriksaan | Component | Peringatan muncul menyebut kedua pemeriksaan akan gugur |
| `LAB-FE-011` | Mengubah batas kritis di layar batas nilai | Component | Yang tersedia adalah tombol ajukan, bukan tombol simpan |
| `LAB-FE-012` | Membuka layar alasan penolakan sebagai kepala instalasi | Component | Kolom kesalahan internal dan kolom wajib catatan tampil terkunci |
| `LAB-FE-013` | Membuka batas nilai berbentuk pilihan | Component | Isian satuan dan empat batas angka **tidak** ditampilkan |
| — | Menekan tombol menyatakan layak dua kali cepat | Component | Permintaan kedua tidak terkirim; tombol terkunci sejak penekanan pertama |
| — | Server menjawab `409` | Component | Pesan muat ulang muncul; tidak ada pengiriman ulang otomatis |
| — | Pengguna tanpa kewenangan membuka layar | Component | Tombol tindakan tersembunyi atau nonaktif, bukan gagal saat ditekan |

---

## 10. Yang Tidak Diuji pada Rilis Ini

| Yang tidak diuji | Alasan |
|---|---|
| Pengisian, validasi, dan rilis hasil | Slice `S4` terblokir `LAB-SIGN-001` |
| Penandaan dan pelaporan nilai kritis | Slice `S5` terblokir |
| Koreksi hasil dan addendum | Slice `S6` terblokir |
| Pemberitahuan tersimpan | Slice `S8` terblokir `LAB-COORD-001` |
| Pendaftaran hasil ke rekam medis | Slice `S9` terblokir `LAB-COORD-002` |
| Penyuntingan pesanan oleh dokter | Slice `S1b` terblokir `LAB-AMD-001` |

**Yang perlu disadari.** Batas nilai dan batas kritis pada `S3` sudah diuji **bentuk dan
wewenangnya**, tetapi belum diuji **pemakaiannya untuk menilai hasil** — karena hasil belum ada.
Pengujian penilaian kritis baru dapat ditulis setelah `S4` dan `S5` dibuka.

---

## 11. Amandemen 2026-09-14 — Penerimaan Sampling/Specimen

Menutup `AC-52` sampai `AC-67` dan `AC-75` sampai `AC-77` dari decision log revision 26.
`AC-68` sampai `AC-74` dan `AC-78` sampai `AC-82` **tidak diuji di sini** — keduanya menunggu
`LAB-REQ-005`.

### 11.1 ~~Qty memperbanyak baris~~ — **dicabut `LAB-DEC-050`**

> **Seluruh pengujian bagian ini dicabut pada 2026-09-14.** `BE-LAB-23` membuktikan `AC-52`
> tidak dapat dipenuhi: index unik `(SpecimenId, ProcedureId)` yang dipasang atas dasar `BR-20`
> dan `AC-35` menolak baris kedua untuk jenis pemeriksaan yang sama pada satu wadah. Pemilik
> modul mencabut `LAB-DEC-038`; kolom Jumlah tidak dibuat, dan ruas `Quantity` dicabut dari
> kontrak lewat `LAB-API-v1` `r9`.

| ID | Keadaan |
|---|---|
| ~~`T-52a`~~, ~~`T-53a`~~, ~~`T-54a`~~, ~~`T-60a`~~, ~~`T-60b`~~ | **Dicabut.** Menguji perilaku yang tidak jadi dibangun |

**Satu pengujian dipertahankan, dan justru berubah makna:**

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-52b` | Menelusuri seluruh model Laboratorium: **tidak ada satu pun** properti bernama `Qty` atau `Quantity` | Unit, refleksi | BR-45 |

Semula `T-52b` menjaga agar Qty tidak diam-diam menjadi kolom. Kini ia menjaga hal yang lebih
kuat: **Qty tidak pernah ada sama sekali**, termasuk sebagai ruas permintaan. Penjaga yang sama,
alasan yang berbeda.

**Satu pengujian baru menggantikan yang dicabut:**

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-45a` | Menambahkan jenis pemeriksaan yang sama dua kali pada satu wadah ditolak — oleh service dengan pesan `VAL-07`, dan oleh index unik bila keduanya datang bersamaan | Integrasi | BR-45, BR-20, AC-35 |

`T-45a` menjaga justru aturan yang membatalkan `LAB-DEC-038`. Tanpa penjaga itu, index uniknya
dapat dilepas seseorang di kemudian hari tanpa menyadari bahwa satu keputusan bergantung
padanya.

### 11.2 Titik kunci — `LAB-DEC-039`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-55a` | Menambah baris **berhasil** selama kelayakan belum ditetapkan | Integrasi | AC-55 |
| `T-55b` | Menambah baris pada wadah ber-status `Accepted` ditolak `409` `VAL-18` | Integrasi | AC-55 |
| `T-55c` | Menambah baris pada wadah ber-status `Rejected` juga ditolak `409` | Integrasi | AC-55 |
| ~~`T-55d`~~ | **Dicabut `LAB-DEC-049`.** Semula: menghapus baris pada wadah yang sudah diputuskan ditolak | — |
| `T-55e` | **Membatalkan** pemeriksaan pada wadah ber-status `Accepted` **tetap berhasil**; hanya `VAL-19` yang menahannya bila pemeriksaan sudah gugur | Integrasi | AC-55, AC-57, `LAB-INH-006` |
| `T-56a` | Menelusuri seluruh controller Laboratorium: tidak ada route maupun aksi bernama `process`, `diproses`, atau sejenisnya **pada tingkat pemeriksaan** | Unit | AC-56 |

> **`T-55b` dan `T-55c` menguji perilaku yang sudah ada**, bukan perilaku baru.
> `LabExaminationService.cs:123@466a7127` sudah menegakkannya sebagai `VAL-18`. Keduanya tetap
> ditulis sebagai penjaga: `LAB-DEC-039` menaikkan perilaku itu menjadi keputusan, dan keputusan
> tanpa pengujian dapat hilang pada refactor berikutnya tanpa ada yang menyadarinya.
>
> **`T-55d` dicabut, dan `T-55e` mengambil tempatnya dengan arah yang berlawanan.** Pemeriksaan
> `BE-LAB-24` menemukan jalur batal sengaja tidak terkunci: `VAL-18` memang hanya berlaku pada
> penambahan, `LAB-INH-006` mengatur jalur pengajuan pembatalan, dan `LAB-INH-010` menyerahkan
> koreksi tagihan kepada Billing. `LAB-DEC-049` mempersempit `AC-55`/`AC-57` sesuai temuan itu.
>
> `T-55e` karena itu menguji bahwa pembatalan **tetap berhasil** — penjaga terhadap seseorang
> yang kelak menambahkan `VAL-18` ke jalur batal dengan maksud baik, lalu menutup jalur sah
> tanpa ada yang menyadarinya.

### 11.3 Jenis specimen — `LAB-DEC-040`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-58a` | Menyimpan wadah tanpa jenis ditolak `422` `VAL-51` | Unit | AC-58 |
| `T-58b` | Mengirim jenis sebagai teks di luar jalur `Lainnya` ditolak `422` `VAL-52` | Unit | AC-58 |
| `T-58c` | Jenis yang sudah dinonaktifkan ditolak `422` `VAL-55` | Integrasi | AC-58 |
| `T-59a` | Memilih `Lainnya` tanpa keterangan ditolak `422` `VAL-53` | Unit | AC-59 |
| `T-59b` | Keterangan `Lainnya` yang dikirim bersama jenis selain `Lainnya` ditolak `422` `VAL-54` | Unit | AC-59 |
| `T-59c` | **Penerimaan wadah berjenis `Lainnya` berhasil disimpan** — tidak ada `422` yang menahannya | Integrasi | AC-59 |
| `T-60c` | Menambah jenis berkode sama ditolak `409` `VAL-61` | Integrasi | `VAL-61` |
| `T-62a` | Menyetel `IsOtherBucket` pada baris kedua ditolak `422` `VAL-62` | Integrasi | `VAL-62` |
| `T-63a` | Menonaktifkan satu-satunya jenis `Lainnya` yang aktif ditolak `422` `VAL-63` | Integrasi | `VAL-63` |
| `T-60d` | `GET /other-usage` mengembalikan keterangan `Lainnya` beserta jumlah dan pemakaian terakhirnya | Integrasi | AC-60 |
| `T-61a` | Wadah lama yang hanya punya `SpecimenDescription` tetap terbaca setelah migration, dan tidak dihapus | Integrasi | AC-61 |

`T-59c` adalah pengujian yang paling mudah lupa ditulis: seluruh pengujian lain memastikan sistem
**menolak**, sedangkan yang ini memastikan sistem **tidak menolak**. `LAB-DEC-040` memilih
`Lainnya` justru agar sampel tidak tertahan; tanpa `T-59c`, satu validasi yang terlalu ketat
dapat mengembalikan jalan buntu itu tanpa ada pengujian yang gagal.

### 11.4 Volume — `LAB-DEC-041`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-62b` | Volume dikirim tanpa satuan ditolak `422` `VAL-56` | Unit | AC-62 |
| `T-62c` | Satuan yang tidak ber-`IsForLaboratory` ditolak `422` `VAL-57` | Integrasi | AC-62 |
| `T-63b` | Volume bernilai sangat kecil **diterima** tanpa peringatan maupun penolakan | Unit | AC-63 |
| `T-63c` | Tidak ada satu pun jalur kode yang membandingkan volume terhadap batas minimum | Unit, refleksi | AC-63, `RULE-021` |
| `T-64a` | Specimen berjenis Jaringan dapat menyimpan volume bersatuan `gram`, `blok`, atau `slide` | Integrasi | AC-64 |

`T-63b` dan `T-63c` menjaga keputusan yang bentuknya **ketiadaan aturan**. Keputusan semacam ini
paling mudah dilanggar tanpa sengaja: seorang implementer yang bermaksud baik menambahkan
"peringatan volume terlalu sedikit", dan `RULE-021` hilang tanpa seorang pun memutuskannya.

### 11.5 Waktu penerimaan — `LAB-DEC-042`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-65a` | Mengirim `ReceivedAt` dari luar **diabaikan**; nilai yang tersimpan tetap dari server | Integrasi | AC-65 |
| `T-65b` | Menelusuri seluruh DTO Laboratorium: tidak ada ruas permintaan bernama `ReceivedAt` | Unit, refleksi | AC-65 |
| `T-66a` | Waktu penerimaan fisik di masa depan ditolak `422` `VAL-58` | Unit | AC-66 |
| `T-66b` | Waktu penerimaan fisik yang mendahului waktu pengambilan ditolak `422` `VAL-59` | Unit | AC-66 |
| `T-67a` | Wadah yang diterima pukul 21.10 dan dicatat pukul 08.05 keesokan hari muncul pada laporan penerimaan **hari pertama**, bukan hari kedua | Integrasi | AC-67 |
| `T-67b` | Selisih waktu nyata terhadap waktu sistem dapat dibaca kepala instalasi | Integrasi | AC-67 |
| `T-17a` | Perhitungan keterlambatan cito **tidak berubah** — tetap dari sampel `Accepted` sampai hasil `Released` | Integrasi | AC-17, BR-37 butir 6 |

`T-67a` adalah skenario yang menjadi alasan `LAB-DEC-042` dibuat. Bila pengujian ini lulus
dengan menempatkan wadah itu pada hari kedua, keputusannya tidak terpenuhi walaupun kolomnya ada.

`T-17a` adalah penjaga regresi: kolom waktu baru **tidak boleh** diam-diam menjadi dasar
perhitungan keterlambatan cito.

### 11.5b Pemesanan per disiplin — `LAB-DEC-055` .. `LAB-DEC-057` (`draft`, 2026-09-15)

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-86a` | Memilih Hemoglobin (PK) dan kultur darah (Mikrobiologi) sekaligus menghasilkan **dua pesanan**, masing-masing berdisiplin tunggal | Integrasi | AC-86 |
| `T-86b` | Kedua pesanan itu **muncul pada menu Pemeriksaan-nya masing-masing**, bukan salah satu saja | Integrasi | AC-86, AC-84 |
| `T-86c` | Memilih tiga pemeriksaan yang seluruhnya Patologi Klinik menghasilkan **satu** pesanan, bukan tiga | Integrasi | AC-86 |
| `T-87a` | Pemeriksaan yang `LabDiscipline`-nya kosong berkumpul menjadi **satu** pesanan tanpa disiplin, dan pemeriksaan lain tetap terpesan | Integrasi | AC-87, `AC-85` |
| `T-88a` | `POST /lab-orders` dipanggil dengan muatan lama **tetap mengembalikan tepat satu pesanan** dengan bentuk respons yang sama | Integrasi, regresi | AC-88 |
| `T-91a` | Setiap baris terpesan dapat ditelusuri ke pemeriksaan yang memenuhinya; yang belum berwadah terbaca sebagai menunggu | Integrasi | AC-91 |
| `T-64a2` | Daftar pemeriksaan kosong ditolak `422` `VAL-64` | Unit | `VAL-64` |
| `T-65a2` | Satu jenis pemeriksaan dipilih dua kali ditolak `422` `VAL-65` | Unit | `VAL-65` |
| `T-66a2` | Pemeriksaan nonaktif atau bukan laboratorium ditolak `422` `VAL-66` | Integrasi | `VAL-66` |
| `T-67a2` | Kunjungan yang sudah ditutup ditolak `422` `VAL-67` | Integrasi | `VAL-67` |
| `T-68a` | Wadah yang memuat pemeriksaan di luar daftar terpesan ditolak `422` `VAL-68` | Integrasi | `VAL-68` |
| `T-69a` | Pemeriksaan terpesan yang sudah berwadah, dimasukkan lagi ke wadah lain, ditolak `409` `VAL-69` | Integrasi | `VAL-69` |
| `T-68b` | **Pesanan lama tanpa baris terpesan tetap menerima wadah apa pun seperti sebelumnya** — `VAL-68` dan `VAL-69` tidak menyentuhnya | Integrasi, regresi | 12.5 arsitektur backend |
| `T-94a` | Konfirmasi pertama berhasil: status `Requested` → `Confirmed`, konfirmator dan waktu terekam dari server | Integrasi | AC-94 |
| `T-94b` | Konfirmasi kedua atas pesanan yang sama ditolak `409` `VAL-70` | Integrasi | AC-94, `VAL-70` |
| `T-94c` | Konfirmasi atas pesanan berstatus `Accepted` atau `InProcess` ditolak `409` `VAL-71` | Integrasi | AC-94, `VAL-71` |
| `T-95a` | Konfirmasi tanpa dokter pemeriksa ditolak `422` `VAL-72`; dokter yang tidak aktif ditolak `422` `VAL-73` | Integrasi | AC-95, `VAL-72`, `VAL-73` |
| `T-95b` | Konfirmator dan waktu konfirmasi **tidak dapat dikirim pemanggil** — ruasnya tidak ada pada DTO permintaan | Unit | AC-95 |
| `T-96a` | Pembatalan tanpa alasan ditolak `422` `VAL-74`; alasan yang diterima terbaca kembali sebagai `ReasonNote` pada jejak audit pesanan itu | Integrasi | AC-96, `VAL-74` |
| `T-97a` | Pembatalan atas pesanan `Accepted`, `InProcess`, `Completed`, atau `Cancelled` ditolak `409` `VAL-75` | Integrasi | AC-97, `VAL-75` |
| `T-97b` | **Pesanan `Requested` dan `Confirmed` tetap dapat dibatalkan seperti sebelumnya** — pengetatan `VAL-75` tidak menutup jalur yang sah | Integrasi, regresi | AC-97 |
| `T-97c` | **Jalur `Requested` → `Accepted` tetap berjalan tanpa konfirmasi** — `LAB-STATE-v1` `r3` tidak mewajibkan `Confirmed` | Integrasi, regresi | `LAB-STATE-v1` `r3` bagian 1a |
| `T-90a` | Satu pemeriksaan ditolak berarti **nol pesanan terbentuk** — transaksinya utuh | Integrasi | 12.3 arsitektur backend |
| `T-83a` | `POST /lab-orders` dipanggil **tanpa ruas disiplin** atas prosedur yang sudah digolongkan: pesanan tersimpan **berdisiplin**, dan muncul pada menu Pemeriksaan yang sesuai | Integrasi | AC-83 |
| `T-83b` | `POST /lab-orders` atas prosedur yang **belum digolongkan**: pesanan tetap tersimpan **tanpa disiplin**, dan itu sah | Integrasi | AC-83, `AC-85` |
| `T-83c` | `POST /lab-orders` yang **membawa** disiplin: nilainya dihormati apa adanya, tidak ditimpa hasil penurunan | Integrasi | AC-83 |
| `T-83d` | **Nol permintaan yang sebelumnya berhasil menjadi gagal** — penurunan disiplin tidak menambah satu pun penolakan baru | Integrasi, regresi | AC-83 |

> **`AC-83` semula tidak punya satu pun baris uji.** Ditemukan pada gate `BE-LAB-29`, 2026-09-15,
> dan ditutup di sini. Kelalaiannya berarti: janji *"tidak ada jalan menyimpan pesanan berdisiplin
> kosong"* tercatat sejak revision 27 tanpa pernah ada cara memeriksanya — dan memang tidak
> pernah diperiksa, sampai pembacaan database menemukan 2 dari 5 pesanan tanpa disiplin.
>
### 11.5c Pendaftaran lewat kiosk — `LAB-DEC-051` .. `LAB-DEC-054`, `LAB-DEC-058`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-93a` | **Ke-16 sesi kiosk yang sudah tersimpan tetap terbaca** sesudah kedua ruas baru ditambahkan, dengan kedua ruas itu kosong | Integrasi | AC-93 |
| `T-93b` | Alur kiosk yang **tidak** menyebut tujuan layanan berperilaku persis seperti sebelumnya — nol penolakan baru | Integrasi, regresi | AC-93 |
| `T-93c` | Sesi bertujuan Laboratorium yang belum dipakai registrasi muncul pada jalur baca; yang sudah dipakai **tidak** muncul | Integrasi | AC-93 |
| `T-93d` | Sesi bertujuan **selain** Laboratorium tidak ikut muncul ketika penyaring tujuan dipakai | Integrasi | AC-93 |
| `T-92a` | Pasien memilih Laboratorium di kiosk lalu tidak pernah sampai ke meja lab: kunjungannya **tertutup saat hari layanan berakhir** dengan sebab "tidak dilanjutkan" | Integrasi | AC-92 |
| `T-92b` | **Biaya pendaftaran gugur** bersama kunjungan yang tertutup itu | Integrasi | AC-92, `LAB-DEC-058` |
| `T-92c` | Pasien yang **dilanjutkan** petugas **tidak** ikut tertutup | Integrasi, regresi | AC-92 |
| `T-92d` | Pasien yang batal **tidak menghasilkan satu pun tagihan pemeriksaan laboratorium** | Integrasi | AC-90, `AC-37` |

`T-92c` adalah penjaga yang paling penting pada kelompok ini. Penutupan otomatis yang terlalu
rakus tidak muncul sebagai galat — ia muncul sebagai pasien yang pendaftarannya hilang saat ia
sedang duduk menunggu dipanggil, dan yang pertama mengetahuinya adalah pasien itu.

`T-93a` dan `T-93b` menguji **ketiadaan perubahan** pada tabel milik modul lain yang sudah
berisi data nyata. Keduanya syarat yang membuat klaim "aditif" pada `LAB-REQ-006` dapat
dipercaya.

> **`AC-92` dan `AC-93` semula tidak punya satu pun baris uji.** Ditemukan pada gate `BE-EXT-04`,
> 2026-09-15 — pola yang sama persis dengan `AC-83` sehari sebelumnya. Dua kejadian berturut-turut
> menunjukkan ini bukan kelalaian sekali, melainkan celah proses: acceptance criteria yang ditulis
> pada decision log tidak otomatis memperoleh baris uji, dan tidak ada langkah yang memeriksanya.

---

> `T-83d` adalah baris yang paling penting di antara keempatnya. Penurunan disiplin memperluas
> apa yang **berhasil**, bukan memperketat apa yang ditolak; begitu ia mulai menolak sesuatu, ia
> sudah berubah menjadi hal lain.

`T-88a` dan `T-68b` adalah dua pengujian yang paling mudah lupa ditulis, dan keduanya menguji
**ketiadaan perubahan**. `BE-LAB-21` baru saja membuktikan berapa mahal harga endpoint berjalan
yang diam-diam menjadi lebih ketat: layar wadah menjawab `422` sejak migrationnya diterapkan.
Tanpa kedua pengujian ini, klaim "aditif" pada `r10` tidak pernah benar-benar diperiksa.

`T-90a` menjaga janji transaksi. Pemesanan yang gagal separuh akan meninggalkan pasien dengan
satu disiplin terpesan dan satu disiplin hilang — dan hilangnya tidak terlihat sampai hasil yang
ditunggu tidak pernah keluar.

### 11.6 Menu dan layar — `LAB-DEC-045`

| ID | Skenario | Jenis | Yang membuktikan |
|---|---|---|---|
| `T-75a` | Satu pasien rujukan luar dapat diselesaikan dari identifikasi sampai penetapan kelayakan tanpa berpindah menu | Frontend, ujung ke ujung | AC-75 |
| `T-76a` | Seluruh pengujian `lab-orders` dan layar specimen per pesanan yang sudah ada **tetap lulus tanpa perubahan** | Frontend, regresi | AC-76 |
| `T-77a` | Daftar pemeriksaan dan wadahnya terlihat bersamaan sebelum kelayakan ditetapkan | Frontend | AC-77, `LAB-FE-010` |
| `T-77b` | Peringatan penguncian terlihat sebelum tombol kelayakan dapat ditekan | Frontend | `LAB-FE-010` |

`T-76a` adalah syarat yang membuat `LAB-DEC-045` dapat dipercaya. Keputusan itu menjanjikan
layar lama tidak berubah perilakunya; janji itu hanya bermakna bila pengujiannya dijalankan
kembali dan lulus **tanpa disentuh**.

### 11.7 Pengujian migration

| ID | Skenario | Yang membuktikan |
|---|---|---|
| `T-M1` | Ketiga migration berjalan berurutan pada basis data yang sudah berisi `LabSpecimen` | Rencana migration 11.8 |
| `T-M2` | Baris `LabSpecimen` lama tetap ada, tetap terbaca, dan kelima kolom barunya kosong | AC-61 |
| `T-M3` | Unique parsial `IX_LabSpecimenType_SingleOtherBucket` menolak baris `Lainnya` aktif kedua **di tingkat basis data** | `VAL-62` |
| `T-M4` | Menghapus jenis specimen yang sudah dipakai wadah ditolak `DeleteBehavior.Restrict` | 12.1 |

`T-M3` menguji penjagaan yang **juga** ada di service. Keduanya sengaja: aturan yang hanya
dijaga service akan bocor lewat seeder, skrip perbaikan data, atau migration berikutnya.

### 11.8 Yang tidak diuji pada amandemen ini

| Yang tidak diuji | Kenapa |
|---|---|
| `AC-68` sampai `AC-71` — pengusulan instansi perujuk | Terblokir `LAB-COORD-006`; endpointnya belum ada bentuknya |
| `AC-72` sampai `AC-74` — metode pembayaran | Terblokir `LAB-COORD-007`; sumber datanya belum ditetapkan |
| `AC-78` sampai `AC-82` — perlakuan `PaymentType` per jalur dan nilai enum baru | Menunggu jawaban pemilik `registration-management` |
| Pengisian lima baris `MstMeasurement` | Pekerjaan Master Data. Laboratorium menguji bahwa satuan non-laboratorium ditolak (`T-62c`), bukan bahwa barisnya ada |

---

## Amandemen 2026-09-21 — Strategi pengujian `S4b`

Menurunkan decision log rev 50 dan `LAB-API-v1` `r26`. Mencakup `AC-156` sampai `AC-176`.

### Pemetaan acceptance criteria ke lapis pengujian

| AC | Yang diuji | Lapis | Catatan |
|---|---|---|---|
| `AC-156` | Dua pemeriksaan dalam satu order punya dua tempat hasil terpisah | Integrasi | Isi hasil A, baca hasil B, pastikan nol ruas B berubah |
| `AC-157` | `effectiveAt` dan `issuedAt` tidak dapat diketik | Kontrak + integrasi | Kirim keduanya pada request; pastikan **diabaikan**, bukan diterima |
| `AC-158` | `finalize` mengisi `FinalizedAt`, dan hasil Final tetap ditolak untuk dikirim | Integrasi | Uji penolakan pengirimannya, bukan hanya pengisian kolomnya |
| `AC-159` | `reopen` mengosongkan `FinalizedAt` dan bukan koreksi hasil terrilis | Integrasi | Pastikan nol baris `S6` tercipta |
| `AC-160` | Satu specimen menunjuk lebih dari satu Spesifik Specimen | Integrasi | Termasuk penolakan nilai yang diketik bebas |
| `AC-161` | `Lainnya` tidak membuat nilai tetap baru | Integrasi | Pastikan nol baris `LabSpecimenDetailType` bertambah |
| `AC-162` | `2 swab` tersimpan sebagai angka dan satuan | Unit + integrasi | Uji penjumlahan lintas baris bersatuan sama |
| `AC-163` | Baris kepekaan tanpa MIC dan tanpa zona tetap tersimpan | Integrasi | `VAL-101` tidak boleh menolaknya |
| `AC-164` | Kultur tanpa isolat tersimpan tanpa penolakan | Integrasi | **Kasus uji terpenting slice ini** |
| `AC-165` | Baris kepekaan tanpa interpretasi ditolak beserta sebabnya | Integrasi | `VAL-103` |
| `AC-166` | Penanda kritis tidak menyala ketika aturan kosong, **dan layar menyatakannya** | Integrasi + UI | Uji `criticalRuleAvailable`, bukan hanya ketiadaan penanda |
| `AC-167` | `R` yang tidak cocok aturan tidak menyalakan penanda | Integrasi | Lawan dari `AC-166` |
| `AC-168` | `Analis` tidak dapat dipilih dan sama dengan penyimpan | Kontrak + UI | Kirim `analystUserId` palsu; pastikan diabaikan |
| `AC-169` | `Definitif` menyimpan tiga fakta dan tidak membuka tombol apa pun | Integrasi + UI | Pastikan nol tombol pengiriman berubah keadaan |
| `AC-170` | Koreksi specimen berjejak; sesudah Final menjadi baca-saja | Integrasi | `VAL-109` |
| `AC-171` | Dokter Konfirmator menawarkan DPJP dan dokter bertugas, nol peran baru | Integrasi | Periksa matriks permission tidak bertambah peran |
| `AC-172` | Nol ruas HL7 dalam bentuk apa pun | Kontrak + UI | Termasuk memastikan tiada pilihan kosong yang tak dapat dipilih |
| `AC-173` | Ketika jadwal jaga terisi, hanya dokter itu yang ditawarkan | Integrasi | Butuh data uji `TrxOnCallAssignment` |
| `AC-174` | Ketika jadwal jaga kosong, pemilih tetap dapat dipakai | Integrasi | **Keadaan yang pasti terjadi lebih dulu** — `LAB-COORD-014` |
| `AC-175` | Koreksi menambah satu baris jejak ruas dan **nol** baris jejak status | Integrasi | Menguji pemisahan `LAB-DEC-112` secara langsung |
| `AC-176` | Status temuan menawarkan tepat tiga nilai | Kontrak + UI | Pastikan `NeedsAttention` dan `Critical` **tidak** muncul |

### Tiga kasus uji yang paling mudah terlewat

| Kasus | Kenapa mudah terlewat | Kenapa penting |
|---|---|---|
| `AC-164` kultur steril | Pengujian cenderung memakai data yang "lengkap" | Hasil negatif adalah hasil yang **paling sering** keluar dari kultur, dan `VAL-88` pernah dicabut justru karena kesalahan kelas ini |
| `AC-166` aturan kritis kosong | Layar bersih terlihat seperti lulus | Layar bersih justru **keadaan berbahaya**: petugas menyimpulkan hasil aman padahal aturannya belum ada |
| `AC-174` jadwal jaga kosong | Dianggap keadaan sementara | Ia keadaan **awal** dan mungkin bertahan lama — `TrxOnCallAssignment` nol punya endpoint pengisi |

### Data uji yang harus disiapkan

| Data | Kenapa |
|---|---|
| Satu order berisi **dua** pemeriksaan Mikrobiologi | `AC-156` tidak dapat diuji dengan satu pemeriksaan |
| Satu `LabMicrobiologyCriticalRule` beserta keadaan **nol baris** | `AC-166` dan `AC-167` menguji dua keadaan berlawanan |
| Satu `TrxOnCallAssignment` aktif beserta keadaan **nol baris** | `AC-173` dan `AC-174` |
| Satu `LabSpecimenType` bertanda `IsOtherBucket` | `VAL-104` |

### Yang tidak diuji pada slice ini

Validasi dan rilis (`S4d`), pengiriman hasil (`LAB-COORD-011`), cetak dwibahasa
(`LAB-COORD-013`), dan tata letak cetak (`LAB-OPEN-039`). Keempatnya di luar `S4b`.

---

## Amandemen 2026-09-21 (kedua) — `AC-177`..`AC-191`

| AC | Lapis | Catatan pengujian |
|---|---|---|
| `AC-177` | Integrasi | Kualifikasi tersimpan sebagai nilai; **bukan** disimpulkan dari catatan konsultasi |
| `AC-178` | Integrasi | Kirim kadar tanpa satuan → `422` (`VAL-112`) |
| `AC-179`, `AC-188` | Kontrak + UI | Uji **empat kombinasi** jenis biakan × metode uji, termasuk **jamur + difusi cakram** |
| `AC-180` | Integrasi | Dua nomor berbeda pada satu pesanan, keduanya terbaca |
| `AC-181` | Integrasi | Ambil bahan hari Senin, terima hari Rabu → cetakan menulis Rabu, layar menulis Senin |
| `AC-182` | Integrasi | Ubah nama konsultan → footer berubah, pemegang wewenang klinis **tidak** |
| `AC-183` | Integrasi + UI | Sebelum rilis, ruas kosong — **bukan** nama pencetak maupun penulis hasil |
| `AC-185` | Integrasi | Ubah breakpoint di data induk → baris hasil lama **tetap** memakai snapshot lamanya |
| `AC-186` | Unit + integrasi | **Kasus uji terpenting.** Ketiga batas: zona 11 pada 12-16 → `R`; 13 pada 12-15 → `I`; 32 pada 13-16 → `S` |
| `AC-187` | Integrasi | Timpa tanpa alasan → `422` (`VAL-113`); dengan alasan → tersimpan beserta `ComputedResult` aslinya |
| `AC-189` | Integrasi + UI | Pemeriksaan tanpa profil set bakteri → bagian isolat **nol tampil**, dan mengirimnya → `422` (`VAL-118`) |
| `AC-190` | Integrasi | Isolat tanpa baris kepekaan tersimpan; bertanda tidak diuji **tetapi** punya baris → `422` (`VAL-117`) |
| `AC-191` | Integrasi | Zona `0` → `R`; zona dikosongkan → **nol** interpretasi dihitung dan `result` menjadi wajib |

### Data uji tambahan

Satu `LabSusceptibilityBreakpoint` **beserta keadaan nol baris** — `AC-186` dan jalur manual
`VAL-114` menguji dua keadaan berlawanan, dan keadaan **nol baris** adalah yang pasti terjadi
lebih dulu.

---

## Amandemen 2026-09-24 — Perluasan hasil Patologi Klinik dan perbaikan `S4b`

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Kontrak yang diuji | `LAB-API-v1` `r33`, `LAB-VAL-v1` `r11`, `LAB-PERM-v1` revision 10, `LAB-STATE-v1` `r4` — seluruhnya **`approved` 2026-09-24** |
| Rancangan | `02-backend-architecture.md` bagian 19; `03-frontend-architecture.md` amandemen 2026-09-24 |

### Matriks

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-221` | Pengguna yang hanya memegang `LabExamination : Update` memanggil `PUT /result`, `PUT /result/microbiology`, `POST /result/finalize`, `POST /result/reopen`, `PUT /result/consultation` | Integrasi hak akses | **Kelimanya `403`**; `PUT /urgency` oleh pengguna yang sama tetap `200` |
| `AC-222` | Pengguna yang hanya memegang `LabExaminationResult : Update` mengisi hasil, lalu mencoba batal, cito, duplo | Integrasi hak akses | Isi hasil `200`; batal, cito, duplo `403` |
| `AC-223` | Sesudah deploy dan langkah 19.7, analis yang kemarin mengisi hasil mengisi lagi tanpa campur tangan admin tambahan | Uji rilis manual | Satu hasil tersimpan dalam jendela rilis |
| `AC-224` | Laporan Patologi Anatomi diisi, Final, dan Reopen oleh pemegang izinnya sekarang | Regresi | Ketiganya berjalan seperti sebelum amandemen |
| `AC-225` | Hasil Patologi Klinik dan Mikrobiologi yang sudah Final disimpan ulang | Integrasi | `409` `VAL-120`; isi di basis data **tidak berubah** |
| `AC-225` — jalur gagal setengah jalan | Hasil Mikrobiologi Final dengan satu isolat dan dua belas baris antibiogram, lalu disimpan ulang dengan isolat pengganti | Integrasi | `409`; **tetap** satu isolat dan dua belas baris — nol penghapusan sempat terjadi |
| `AC-226` | Konsultasi dicatat pada hasil Final | Integrasi | `409` `VAL-121` |
| `AC-227` | Reopen beralasan, simpan, Final lagi | Integrasi | `ReopenCount` naik satu; satu baris `LabTransitionHistory` beralasan; `FinalizedAt` baru |
| `AC-228` | Halaman Mikrobiologi menerima `409` | Unit test aturan + UI | Pesan terbaca; nilai yang diketik tetap di isian |
| `AC-196` | Hasil Patologi Klinik Draft | Integrasi | Tidak dapat Reopen (`VAL-107`); belum masuk antrean validasi — **antrean diuji bersama `S4`** |
| `AC-197` | Reopen hasil Patologi Klinik yang Final | Integrasi | `FinalizedAt` kosong, riwayat mencatat pelaku dan waktu |
| `AC-214` | Hasil Patologi Klinik Final tanpa konsultasi; lalu hasil lain dengan konsultasi | Integrasi | Keduanya sah; ketiga fakta konsultasi terbaca; nol pilihan `Definitif` |
| `AC-219` | Kalium 6,4 pada rujukan 3,5-5,1; Hemoglobin 9,4 pada 13,0-17,0; Protein urin `+2` di luar rujukan | Kontrak + UI | `High` → `H 6,4`; `Low` → `L 9,4`; `OutOfReference` → teks — **cetak hitam-putih tetap terbaca** |
| `AC-234` | Buka order Patologi Klinik berisi 19 pemeriksaan, satu dibatalkan | Integrasi + UI | Satu panggilan `GET /by-order/{id}/results` mengembalikan **18** baris |
| `AC-234` — jalur gagal | Buka order Mikrobiologi lewat jalur yang sama | Integrasi | `422` `VAL-123` |
| `AC-235` | Buka Daftar Kerja | UI | Nol dialog isi hasil; aksi baris membuka halaman order |
| `AC-236` | Final Kalium cito, Hemoglobin masih diisi | Integrasi + UI | Kalium Final; Hemoglobin tetap dapat disimpan |
| `AC-237` | Isi dua baris, simpan satu | Unit test aturan | Isian baris kedua tetap ada |
| `VAL-122` | Final atas baris pemeriksaan Patologi Anatomi | Integrasi | `422` dengan pesan yang mengarahkan ke laporan PA |

### Yang tidak diuji pada amandemen ini

| Yang tidak diuji | Alasan |
|---|---|
| Antrean validasi, rilis, *Kembalikan ke analis*, kewenangan dari kredensial Human Resource (`AC-229`..`AC-233`) | `S4` dihentikan — `DEC-LAB-011` |
| Label order *Dalam Pemeriksaan*/*Selesai* (`AC-198`, `AC-199`) | Bergantung rilis |
| Penanda `KRITIS` | `S5` |

---

## Amandemen 2026-09-25 — Validasi dan rilis hasil Patologi Klinik (`S4`)

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Kontrak yang diuji | `LAB-API-v1` `r34`, `LAB-VAL-v1` `r12`, `LAB-PERM-v1` revision 11, `LAB-STATE-v1` `r5`, `LAB-INT-v1` `r4` — **seluruhnya `approved` 2026-09-25** |
| Rancangan | `02-backend-architecture.md` bagian 20; `03-frontend-architecture.md` amandemen 2026-09-25; kamus data bagian 17 |
| Kesiapan | Desain saja — pemakaian nyata tertahan `DEC-LAB-011` sisa, `DEC-LAB-017`, `DEC-LAB-018`, `LAB-COORD-016` |

### Matriks — tindakan dan keadaan hasil

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-196` | Kalium Draft; tahap antrean `AwaitingValidation`; lalu validasi Kalium | Integrasi | Kalium **tidak** ada di antrean; validasi `422` `VAL-124` |
| `AC-197` | Reopen Kalium Final yang belum divalidasi; ulangi sesudah divalidasi | Integrasi | Pertama `200`; kedua `409` `VAL-136`, `FinalizedAt` tetap terisi |
| `AC-01` | Pengguna yang mengisi Kalium sekaligus memegang aksi dan kode validasi menekan Validasi tanpa alasan; lalu dengan alasan | Integrasi | Pertama `422` `VAL-129`; kedua `200`, `ValidationExceptionReasonId` dan salinan namanya terisi |
| `AC-02` | Buka hasil dari `AC-01` | Integrasi + UI | `validationExceptionMarker` berbunyi persis usulan 20.10 butir 5; tampil di halaman hasil; baris riwayat `ValidateResult` membawa kode alasan. **Cetakan menyusul `S17`** |
| `VAL-131` | Pemvalidasi yang memegang kode rilis merilis hasilnya sendiri tanpa alasan; lalu dengan alasan | Integrasi | Pertama `422`; kedua `200` dan `releaseExceptionMarker` berbunyi *"Dirilis oleh pemvalidasi sendiri — …"* |
| `VAL-132` | (a) Alasan pengecualian dikirim padahal pelaku tidak merangkap; (b) alasan nonaktif; (c) alasan `requiresNote` tanpa catatan | Integrasi | Ketiganya `422`; **nol** kolom berubah |
| `VAL-130` | Validasi hasil yang `ResultEnteredByUserId`-nya kosong | Integrasi | `422` dengan pesan yang menyuruh analis menyimpan ulang |
| `VAL-126` | Validasi, rilis, dan *Kembalikan* atas pemeriksaan Mikrobiologi dan Patologi Anatomi | Integrasi | Keenamnya `422` |
| `VAL-127` | Validasi pemeriksaan `Cancelled`, `Voided`, dan pemeriksaan pada order `Cancelled` | Integrasi | Ketiganya `422` |
| `VAL-125`, `VAL-133` | Validasi dua kali; rilis dua kali | Integrasi | Kedua yang kedua `409`; **tetap satu** baris riwayat per tindakan |
| `AC-205` | *Kembalikan* tanpa alasan; lalu dengan alasan *Sampel tertukar* | Integrasi | Pertama `422` `VAL-135`; kedua `200`, hasil **Draft**, `FinalizedAt` dan kolom validasi kosong, `ReopenCount` **tidak** naik |
| `AC-206` | Baca riwayat hasil dari `AC-205` | Integrasi | Baris `ValidateResult` (pelaku, waktu) **masih ada dan tidak berubah**; baris `ReturnResultToAnalyst` berkode alasan; **nol** pemberitahuan, **nol** versi bernomor |
| `AC-207` | *Kembalikan* hasil yang sudah dirilis | Integrasi | `409` `VAL-134` |
| `VAL-143` | Batal pemeriksaan yang sudah dirilis; lalu batal pemeriksaan yang tervalidasi tetapi belum dirilis | Integrasi | Pertama `422`; kedua **tetap berjalan** seperti hari ini |
| `AC-08`, `AC-198` | Order berisi Kalium cito dan Hemoglobin; Kalium dirilis, Hemoglobin masih Draft | Integrasi | Kalium `Released`; `resultProgress` order = `InProgress` |
| `AC-199` | Semua pemeriksaan tidak batal dirilis; satu pemeriksaan lain dibatalkan | Integrasi | `resultProgress` = `AllReleased`; pemeriksaan batal tidak menahannya; **nol kolom** baru pada `LabOrder` — dibuktikan pada migration |

### Matriks — kewenangan dua lapis

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-229` | Dokter berjabatan calon dengan kode validasi PK aktif dalam masa berlaku | Integrasi | `200`; `ValidatedByPrivilegeId` menunjuk baris penunjukan itu |
| `AC-215` | Jabatan calon, **nol** baris penunjukan | Integrasi | `403` *"Anda belum ditunjuk…"* |
| `AC-216` | Punya baris penunjukan, jabatannya **tidak** memegang `Validate` | Integrasi hak akses | `403` dari filter, sebelum service |
| `AC-217`, `AC-231` | Hanya kode validasi → rilis; hanya kode rilis → validasi | Integrasi | Keduanya `403` |
| `AC-230` | Penunjukan `Suspended`, `Revoked`, `Expired`, dan di luar masa berlaku | Integrasi | Keempatnya `403`; `Version` dan seluruh kolom `LabExamination` **tidak berubah** |
| `AC-233` | Delapan sebab `LabPrivilegeDenial`, termasuk akun tanpa `WorkforceProfileId` dan `IsClinicalServiceBlocked` | Integrasi | Delapan pesan berbeda, masing-masing menyebut sebabnya (`LAB-VAL-v1` `r12` 14.2) |
| `VAL-128` — tanggal inklusif | Penunjukan berakhir 30 September; validasi 23.50 WIB tanggal 30, lalu 00.05 WIB tanggal 1 | Unit + integrasi | Pertama diterima; kedua ditolak *"sudah habis pada 30 September 2026"* |
| `VAL-128` — pembacaan gagal | Resolver dipaksa gagal membaca | Unit | `503`; **nol** perubahan tersimpan |
| `VAL-128` — kode belum ada di katalog | Katalog Human Resource belum memuat kode `LabClinicalPrivilegeCodes` | Integrasi | Setiap validasi `403` `NotAppointed` — **fail-closed** |
| `AC-232` | Jalankan seluruh skenario di atas | Integrasi + tinjauan kode | Jumlah dan `UpdateDateTime` baris `WfpClinicalPrivilege` **sama** sebelum dan sesudah; nol `Add`/`Update` entity Human Resource di Laboratorium |
| `AC-238` | Analis yang namanya pernah ditunjuk memvalidasi; dokter yang ditunjuk memvalidasi | Integrasi hak akses | Analis `403`; dokter `200` |
| `AC-239` | Validasi; lalu jabatan dokter dinamai ulang dan ia dipindah jabatan | Integrasi | `validatedByPositionName` hasil lama **tidak berubah** |
| `AC-239` — dua penempatan | Dokter punya dua penempatan aktif; hanya satu yang jabatannya memegang `Validate` | Unit | Snapshot menunjuk penempatan **yang memberi izin**, bukan penempatan utama yang tidak memegangnya |

### Matriks — integrasi, konkurensi, antrean, data induk

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `INT-08` | Rilis satu hasil | Integrasi | **Tepat satu** baris `MrcClinicalDocumentIntegrity` berjenis `LaboratoryResult`, `DocumentId` = id pemeriksaan, `Signed`, `LockedAt` = waktu rilis |
| `INT-08` — gagal | Rilis hasil yang kunjungannya tidak sah (data uji) | Integrasi | `422` `VAL-137`; **nol** `ReleasedAt`, **nol** baris riwayat `ReleaseResult`, **nol** baris rekam medis; hasil tetap `Validated` |
| `INT-08` — kunjungan tertutup | Rilis hasil pasien rawat jalan yang kunjungannya sudah ditutup | Integrasi | `200`; dokumen tertanda tangan dan terkunci |
| Konkurensi — Reopen lawan Validasi | Keduanya dikirim bersamaan pada Kalium Final | Integrasi berpasangan | Satu `200`, satu `409`. **Tidak pernah** ada baris dengan `ValidatedAt` terisi dan `FinalizedAt` kosong |
| Konkurensi — dua validasi | Dua dokter memvalidasi Kalium yang sama bersamaan | Integrasi berpasangan | Satu `200`, satu `409`; satu baris riwayat `ValidateResult` |
| Antrean | Tahap `AwaitingValidation` dan `AwaitingRelease`; tanpa `stage` | Integrasi | Isi tiap tahap sesuai 29.4; cito di atas; tanpa `stage` → `422` `VAL-139` |
| `AC-17` | Kalium cito yang sudah terlambat lalu dirilis | Integrasi | Kalium **hilang** dari `GET /cito-overdue` dan `GET /pending` sesudah rilis |
| `VAL-140`..`VAL-142` | Kode ganda; kode berhuruf kecil; mengubah kode lewat `PUT` | Integrasi | `409`; `422`; `422` |
| Data induk — `requiresNote` | `POST` membawa `requiresNote = true`; lalu `PUT /system-flags` oleh pengguna tanpa `SystemFlag` | Integrasi hak akses | Ruas diabaikan pada `POST`; `403` pada `system-flags` |
| Nol status baru | Bandingkan `LabExaminationStatus` sebelum dan sesudah | Regresi | Tetap empat nilai (`LAB-DEC-080`) |

### Matriks — layar

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `LAB-FE-004` | Hasil berpengecualian dibuka di halaman hasil per order | UI | Penanda **terbaca sebagai teks**, bukan warna saja |
| Peringatan pengisi | Pengisi hasil membuka barisnya sendiri dan menekan Validasi | Unit test aturan + UI | Pilihan alasan pengecualian muncul **sebelum** permintaan dikirim |
| `403` lapis orang | Dokter yang belum ditunjuk menekan Validasi | UI | Pesan sebab dari backend tampil pada baris itu; tombol tidak hilang diam-diam |
| Antrean | Buka `lab-worklists/validation-queue` | UI | Dua tahap; baris membuka halaman hasil ordernya |

### Data uji tambahan

| Data | Isi |
|---|---|
| Pengguna | Analis (`LabExaminationResult : Update`); dokter A (`Validate`, `Return`, kode validasi **dan** rilis PK); perilis B (`Release`, `Return`, kode rilis PK); pengguna tanpa `WorkforceProfileId` |
| Penunjukan Human Resource | Satu baris per keadaan: `Active`, `Pending`, `Suspended`, `Revoked`, `Expired`, belum berlaku, berakhir hari ini, `IsClinicalServiceBlocked` |
| Daftar alasan | Pada kedua daftar: satu aktif, satu nonaktif, satu `requiresNote` |
| Order | Patologi Klinik berisi Kalium cito, Hemoglobin, dan satu pemeriksaan yang dibatalkan |

**Kode kewenangan pada data uji** memakai nilai `LabClinicalPrivilegeCodes` yang sedang berlaku —
jangan menulis `LAB-VAL-PK` langsung di test, sebab nilainya baru final lewat `LAB-COORD-016`.

### Yang tidak diuji pada amandemen ini

| Yang tidak diuji | Alasan |
|---|---|
| Baris *Validasi oleh* dan *Otorisasi oleh* pada cetakan | Cetakan Patologi Klinik milik `S17` |
| `AC-218` — pesan menyebut disiplin yang belum ditunjuk | Baru dapat dibuktikan bersama `S4d` |
| `AC-03`, `AC-04` — hasil kritis dan pelaporannya | `S5` |
| Koreksi sesudah rilis | `S6` |
| Peringatan satu pemegang per shift | Ditunda — `02-backend-architecture.md` 20.9 |
| Simpan hasil, Final, dan konsultasi bersamaan | Milik `MVP-8` (`02-backend-architecture.md` 20.12) |

---

## Amandemen 2026-09-25 (kedua) — Validasi dan rilis Mikrobiologi (`S4d-1`)

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Kontrak yang diuji | `LAB-API-v1` `r35`, `LAB-VAL-v1` `r13`, `LAB-STATE-v1` `r6`, `LAB-INT-v1` `r5` — **seluruhnya `approved` 2026-09-25**; `LAB-PERM-v1` revision 11 apa adanya |
| Rancangan | `02-backend-architecture.md` bagian 21; `03-frontend-architecture.md` amandemen 2026-09-25 (kedua) |

**Seluruh baris amandemen 2026-09-25 berlaku juga bagi Mikrobiologi** — validasi, rilis,
pengembalian, empat mata, dua lapis, konkurensi, `INT-08`. Yang di bawah adalah **tambahan**.

### Matriks

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-241` | Pemegang kode validasi **Patologi Klinik** saja memvalidasi kultur urin; lalu dr. Nabila — pemegang kode validasi **Mikrobiologi** — memvalidasinya | Integrasi | Pertama `403` dengan kata *Mikrobiologi* pada pesannya; kedua `200` |
| `VAL-144` | Validasi hasil berkualifikasi `Sementara` | Integrasi | `422`; **nol** kolom berubah |
| `VAL-144` — jalur Reopen | Hasil `Sementara` dibuka kembali, kualifikasi diubah `Definitif`, Final ulang, lalu divalidasi | Integrasi | Validasi `200` |
| `ARCH-GAP-LAB-10` | Validasi hasil dengan kualifikasi **kosong** | Integrasi | `200` — kosong **tidak** dianggap sementara |
| `INV-53` | Sesudah validasi, simpan hasil dengan isolat pengganti; sesudah rilis, sama | Integrasi | Keduanya `409` `VAL-120`; isolat dan antibiogram **tidak berubah** |
| `INV-53` — pengembalian | *Kembalikan ke analis* atas hasil tervalidasi, lalu ubah isolat | Integrasi | Pengembalian `200`; simpan isolat `200`; baris `ValidateResult` lama tetap ada |
| `INT-08` Mikrobiologi | Rilis kultur urin | Integrasi | **Tepat satu** baris `MrcClinicalDocumentIntegrity` `LaboratoryResult` untuk pemeriksaan itu; **nol** baris untuk isolatnya |
| 30.3 — ruas pengesah | Baca `GET /{id}/result/microbiology` sebelum validasi, sesudah validasi, dan sesudah rilis | Integrasi | Sebelum: kedua ruas kosong (`AC-183`). Sesudah validasi: `validatedByName` terisi, `authorizingOfficerName` kosong. Sesudah rilis: keduanya terisi, `isReleased = true` |
| `VAL-126` bunyi baru | Validasi pemeriksaan Patologi Anatomi | Integrasi | `422` *"…Patologi Anatomi belum tersedia."* |
| `VAL-145` | Antrean dengan `discipline = AnatomicalPathology` | Integrasi | `422` |
| Antrean dua disiplin | Antrean tanpa `discipline`; lalu `discipline = Microbiology` | Integrasi | Pertama memuat kedua disiplin; kedua hanya Mikrobiologi; hasil `Sementara` **tidak ada** di keduanya |
| `AC-199` Mikrobiologi | Order dengan kultur urin dirilis dan kultur darah `Sementara` | Integrasi | `resultProgress = InProgress` |
| Layar — `Sementara` | Buka hasil `Sementara` Final di Halaman Hasil Mikrobiologi | Unit test aturan + UI | Tombol Validasi tidak ditawarkan; keterangan terbaca |

### Data uji tambahan

Pengguna: dr. Nabila samaran dengan kode validasi Mikrobiologi; dokter pemegang kode validasi
Patologi Klinik **saja**. Order Mikrobiologi: satu kultur `Definitif`, satu `Sementara`, satu
berkualifikasi kosong.

### Yang tidak diuji

| Yang tidak diuji | Alasan |
|---|---|
| Rilis hasil `Sementara` dan penggantiannya | `S4d-2` — `DEC-LAB-020` |
| Cetakan Mikrobiologi | Belum ada di frontend — `S17` |
| Patologi Anatomi | `S4e` — `DEC-LAB-021` |

## Amandemen 2026-09-25 (ketiga) — Penyelesaian order, hasil resmi, dan label keadaan

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Kontrak yang diuji | `LAB-API-v1` `r36`, `LAB-VAL-v1` `r14`, `LAB-STATE-v1` `r7` — **seluruhnya `approved` 2026-09-25**; label `LAB-DEC-156` tidak berkontrak |
| Rancangan | `02-backend-architecture.md` bagian 22; `03-frontend-architecture.md` amandemen 2026-09-25 (ketiga) |
| Keputusan | `LAB-DEC-154`, `LAB-DEC-155`, `LAB-DEC-156` |

### Matriks

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-243`, `VAL-146` | Order `InProcess` berisi Kalium dirilis, Hemoglobin tervalidasi, Ureum Draft; tekan Selesai | Integrasi | `409`; `errors.code = LAB_ORDER_COMPLETION_BLOCKED`; `errors.details` memuat **dua** baris — Hemoglobin *Tervalidasi* dan Ureum *Draft*; order tetap `InProcess`; `Version` tidak naik |
| `AC-244` | Order yang sama sesudah seluruhnya dirilis, dengan Glukosa dibatalkan | Integrasi | `200`; `Completed`, `CompletedAt` terisi; satu baris riwayat `Order.Complete`; Glukosa tidak disebut di mana pun |
| `AC-244` — kueri terbalik | Hitung order `Completed` yang masih memuat pemeriksaan tidak batal belum dirilis | Data | **Nol** baris untuk order yang diselesaikan sesudah deploy |
| `AC-245` | Order Patologi Anatomi dengan laporan Final; order Mikrobiologi dengan hasil `Sementara` Final | Integrasi | Keduanya `409`; rincian *Menunggu Validasi* |
| 22.7 butir 3 | Order `InProcess` yang seluruh pemeriksaannya dibatalkan | Integrasi | `200` — order tidak terkunci di `InProcess` |
| 22.7 butir 4 | Tekan Selesai pada order `Accepted` | Integrasi | `409` — **bukan** `400` seperti hari ini |
| `AC-246` | Pemeriksaan tervalidasi belum dirilis | Integrasi | Nol baris `MrcClinicalDocumentIntegrity` untuk pemeriksaan itu; `isReleased = false`; `deliveryBlockedReason` terisi |
| `AC-247` | Buka Halaman Hasil Patologi Klinik dan Mikrobiologi dengan kelima keadaan pada satu order | Unit test aturan + UI | Label *Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi*, *Dirilis* tepat per `resultStatus`; tombol Final bertuliskan *Pemeriksaan Selesai*; *Dalam Pemeriksaan* hanya muncul sebagai label order |

### Data uji tambahan

Satu order Patologi Klinik berisi empat pemeriksaan pada empat keadaan berbeda ditambah satu yang
dibatalkan; satu order Patologi Anatomi dengan laporan Final; satu order `InProcess` yang seluruh
pemeriksaannya dibatalkan.

### Yang tidak diuji

| Yang tidak diuji | Alasan |
|---|---|
| Pemeriksaan ditambahkan pada detik yang sama dengan penyelesaian order | Risiko yang disadari — `02-backend-architecture.md` 22.6 |
| Prosedur hasil terrilis yang keliru sebelum `S6` | `LAB-OPEN-045` — belum ada prosedur untuk diuji |
| Tombol *Selesai* order di frontend | Tidak ada — nol layar memanggil endpoint itu |

## Amandemen 2026-09-28 — Tiga laporan operasional (`S16a`)

| Field | Nilai |
|---|---|
| Status | **`draft`** |
| Kontrak yang diuji | `LAB-API-v1` `r37`, `LAB-VAL-v1` `r15`, `LAB-PERM-v1` revision 12 — **seluruhnya `approved` 2026-09-28** |
| Rancangan | `02-backend-architecture.md` bagian 23; `03-frontend-architecture.md` amandemen 2026-09-25 (keempat); `04-prd-to-mvp.md` bagian 24 |
| Keputusan | `LAB-DEC-159`, `LAB-DEC-160`, `LAB-DEC-155`, `LAB-DEC-071`; `INV-55`..`INV-57` |
| Prasyarat data | `MVP-9b` selesai — `ReleasedAt` (`BE-LAB-70`), penjaga disiplin (`BE-LAB-73`), `BelumSelesai()` mengeluarkan pemeriksaan dirilis (`BE-LAB-77`) |

**Seluruh waktu di bawah ditulis WIB** kecuali disebut UTC. Periode uji: **1-30 September 2026**.

### Matriks — arti angka

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-250`, `INV-55` | Kalium A dirilis 12 September 10.00; Kalium B dipesan 30 September, dirilis **1 Oktober 06.30** (30 September 23.30 UTC); Glukosa C dibatalkan 15 September | Integrasi | September: Patologi Klinik `total = 1`, rincian *Kalium* 1. Oktober: Kalium B terhitung. Glukosa C **tidak** di mana pun |
| `AC-250` — batas awal | Pemeriksaan dirilis **1 September 00.10** (31 Agustus 17.10 UTC) | Integrasi | Masuk **September**, bukan Agustus |
| `AC-250` — tervalidasi belum dirilis | Hemoglobin tervalidasi 20 September, belum dirilis | Integrasi | **Tidak** dihitung (`LAB-DEC-155`) |
| `AC-250` — nama tersimpan | Nama jenis pemeriksaan di katalog diubah sesudah pemesanan | Integrasi | `procedureName` memakai nama saat dipesan (`ProcedureNameSnapshot`) |
| `AC-251`, `INV-56` | 400 wadah Patologi Klinik diputuskan pada September, 12 ditolak (8 *hemolisis*, 4 *volume kurang*) | Integrasi | `decidedCount = 400`, `rejectedCount = 12`, `rejectionRatePercent = 3.0`; `reasons[]` memuat 8 dan 4 |
| `INV-56` — wadah pengganti | Tabung hemolisis ditolak 10 September, penggantinya diterima 10 September | Integrasi | **Dua** keputusan, **satu** penolakan |
| `INV-56` — tanggal keputusan | Wadah tiba 30 September, diputuskan tidak layak **1 Oktober 07.00** | Integrasi | Masuk **Oktober** |
| `AC-251` — nol keputusan | Periode tanpa satu pun keputusan untuk Mikrobiologi | Integrasi | Baris Mikrobiologi `decidedCount = 0`, `rejectionRatePercent` **kosong**, bukan 0 |
| `AC-252`, `INV-57` | Kalium cito layak 08.00, dirilis 09.10; batas cito 60 menit | Integrasi | Selang **70** menit; `overdueCount` bertambah 1 |
| `AC-252` — batas persis | Kalium cito layak 08.00, dirilis **09.00** | Integrasi | **Tidak** terlambat — sama dengan daftar pantau, yang menyebut terlambat hanya bila waktu **melewati** tenggat |
| `AC-252` — *dan sebaliknya* | Kalium cito layak 08.00 (batas 60), belum dirilis: buka daftar pantau pukul 09.05; rilis 09.10; buka laporan. Kalium kedua layak 08.00, dirilis 08.55, ordernya masih terbuka: buka daftar pantau 09.05 | Integrasi | Kalium pertama: tampil di daftar pantau **dan** terlambat di laporan. Kalium kedua: **tidak** tampil di daftar pantau **dan tidak** terlambat di laporan |
| `AC-252` — rutin | Pemeriksaan rutin dirilis 5 jam sesudah layak | Integrasi | Masuk rata-rata rutin; `overdueCount` dan `withoutLimitCount` **kosong** pada baris rutin |
| `AC-252` — cito tanpa batas | Pemeriksaan cito tanpa `CitoTurnaroundMinutes` aktif | Integrasi | `withoutLimitCount` bertambah 1; tidak dihitung terlambat; tetap masuk rata-rata |
| `INV-57` — pengambilan ulang | Wadah ditolak 08.00, pengganti layak 09.00, hasil pemeriksaan baru dirilis 09.40 | Integrasi | TAT **40** menit — dari wadah pengganti; pemeriksaan yang digugurkan **tidak** dihitung |
| Batas cito satu sumber | Ubah `CitoTurnaroundMinutes` Kalium dari 60 ke 90, lalu buka laporan dan daftar pantau | Integrasi | Keduanya memakai **90** — batas yang berlaku saat dibuka (23.10 butir 5) |
| `ARCH-GAP-LAB-11` | Laporan jumlah dan TAT dengan laporan PA Final pada periode itu | Integrasi | Baris PA `isCountable = false`, `notCountableReason` terisi, angka **kosong** — bukan 0 |
| `ARCH-GAP-LAB-11` — penolakan | Laporan penolakan dengan wadah PA yang ditolak | Integrasi | Baris PA **terhitung** — keputusan kelayakan ada pada ketiga disiplin |
| Order tanpa disiplin | Order lama berdisiplin kosong dengan pemeriksaan dirilis | Integrasi | Dikelompokkan *Belum tergolong*; tidak hilang |
| Penyaring disiplin | `discipline = ClinicalPathology` | Integrasi | Hanya baris Patologi Klinik |

### Matriks — periode, izin, unduhan

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `VAL-147` | `startDate` kosong; `endDate` kosong | Integrasi | `400` *"Periode laporan wajib diisi."* pada ketujuh endpoint |
| `VAL-148` | 30 September sampai 1 September | Integrasi | `400` — pesan **sama persis** dengan daftar Pemeriksaan |
| `VAL-149` | 1 Januari 2026-1 Januari 2027 (366 hari); lalu sampai 2 Januari 2027 (367 hari) | Integrasi | Pertama `200`; kedua `422` |
| Disiplin tak dikenal | `discipline = Hematology` | Integrasi | `400` dari model binding |
| `AC-253` | Pengguna pemegang `LabExamination : Read` dan `LabWorklist : Read`, tanpa izin laporan, memanggil ketujuh endpoint | Integrasi | Ketujuhnya `403` |
| `AC-253` — `Read` tanpa `Export` | Pemegang `LabOperationalReport : Read` saja | Integrasi | Empat baca `200`; tiga unduh `403` |
| `PermissionRegistryValidator` | Nyalakan aplikasi | Integrasi | Aplikasi mulai; resource `LabOperationalReport` dengan `Read` dan `Export` terdaftar |
| Format CSV | Unduh laporan penolakan | Integrasi | Tiga byte pertama berkas adalah BOM UTF-8; baris pertama periode; pemisah `;`; angka `3,0`; judul kolom Bahasa Indonesia |
| Log unduhan | Unduh ketiga laporan | Integrasi | Tiga baris `LabOperationalReport.Export` berisi jenis laporan, periode, disiplin, jumlah baris, pelaku; **nol** nama pasien, No. RM, nilai hasil, isi berkas |
| Log baca | Buka ketiga laporan | Integrasi | **Nol** baris log |
| Privasi respons | Periksa seluruh ruas ketiga respons | Integrasi | Nol nama pasien, No. RM, nilai hasil, nama petugas |
| Migration | `AddLabSpecimenDecidedAtIndex` naik lalu turun | Migration | Index ada sesudah `Up`, hilang sesudah `Down`; **nol** baris berubah |

### Matriks — pemindahan tanpa perubahan perilaku

**Uji karakterisasi ditulis dan lulus SEBELUM pemindahan, lalu dijalankan ulang tanpa disunting
sesudahnya.** Repository ini belum memuat uji otomatis bagi daftar pantau cito — tanpa uji
karakterisasi, *"nol perubahan perilaku"* tidak punya bukti.

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `AC-17` sesudah pemindahan | Kedua baris `AC-17` pada bagian 5 matriks ini, ditambah pemeriksaan cito tanpa batas waktu | Integrasi | Hasil **identik** sebelum dan sesudah `LabCitoTurnaroundPolicy` |
| Batas cito bertingkat | Batas umum dan batas per kelompok umur pada satu jenis pemeriksaan | Unit | `GetLimitsAsync` memilih nilai yang sama dengan fungsi lama — baris umum (`All`, tanpa kelompok umur); bila baris itu kosong, nilai terkecil di antara baris aktif lain |
| `VAL-126` sesudah pemindahan | Seluruh baris `VAL-126` amandemen `S4` dan `S4d-1` | Integrasi | Hasil **identik** sesudah `LabReleasableDisciplines` |

### Matriks — layar

| Requirement | Skenario | Jenis test | Bukti yang diharapkan |
|---|---|---|---|
| `ARCH-GAP-LAB-11` | Respons dengan `isCountable = false` | Unit test aturan + UI | Teks `notCountableReason` tampil; angka 0 **tidak** tampil |
| Angka kosong | `rejectionRatePercent` atau `averageMinutes` kosong | Unit test aturan | *"—"* beserta sebabnya |
| Pemformatan | `3.0` → *3,0%*; `48.6` → menit sesuai format pilihan `DEV_DISCRETION` | Unit test aturan | Keluaran fungsi murni tepat |
| Tombol unduh | Pengguna tanpa `Export` | UI | Tombol tidak tampil |
| Menu | Pengguna tanpa `Read` | UI | Butir menu tidak tampil; route langsung menampilkan pesan tidak berwenang |
| Memuat per laporan | Satu laporan lambat, dua lainnya cepat | UI | Dua yang cepat tampil lebih dulu |
| Galat periode | Periode 367 hari | UI | Pesan `422` dari backend pada penyaring |

### Data uji tambahan

Satu pengguna kepala instalasi samaran dengan `Read` dan `Export`; satu pengguna manajemen dengan
`Read` saja; satu analis dengan `LabExamination : Read` dan `LabWorklist : Read`. Data September:
Patologi Klinik dengan pemeriksaan dirilis, tervalidasi belum dirilis, dan dibatalkan; pemeriksaan
dirilis di sekitar pergantian hari WIB/UTC; 400 keputusan wadah dengan 12 penolakan; Kalium cito
berbatas 60 menit dengan tiga waktu rilis (08.55, 09.00, 09.10); satu pemeriksaan cito tanpa batas;
satu laporan PA Final; satu order lama tanpa disiplin.

### Yang tidak diuji

| Yang tidak diuji | Alasan |
|---|---|
| Hitungan sesudah koreksi hasil | `S6` belum ada — `ARCH-GAP-LAB-12` |
| Angka Patologi Anatomi | `S4e` — `DEC-LAB-021` |
| Waktu jawab pada data satu tahun penuh | Belum ada ambang kinerja yang diputuskan; diukur dan dilaporkan pada task backend, bukan AC |
| Delapan laporan lain | `S16b` — `DEC-LAB-025` |

## Amandemen 2026-10-07 — Aksi alur kerja v1 (putaran 22) dan urutan Konfirmasi v1 (BR-138)

**Status:** `draft`. Baris putaran 22 (`AC-276`..`AC-282`) dicatat susulan — kontraknya tidak berubah dan
buktinya ada pada laporan `FE-LAB-46`..`FE-LAB-49`. Baris BR-138 (`AC-283`..`AC-288`) menunggu kontrak
`r40`/`r8`/`r17`/revision 13 (`LAB-REQ-016`).

### Matriks — putaran 22 (dicatat susulan)

| AC | Skenario | Hasil yang diharapkan | Bukti saat ini |
|---|---|---|---|
| `AC-276` | Proses Pemeriksaan pada `Accepted`; status lain | Satu `PUT`; baris berubah hanya dari `200`; status lain redup | `FE-LAB-47` ✅ — termasuk satu tulis sungguhan |
| `AC-277` | Penjamin Tunai/Asuransi/Perusahaan | Ketiganya sama | `FE-LAB-47` uji unit |
| `AC-278` (bunyi amandemen `LAB-DEC-198`) | `InProcess` + `AllReleased`; + kosong; + `InProgress`; daftar PA | Aktif; aktif; redup; nol butir | `FE-LAB-48` ⚠ — jalur `200` sungguhan belum |
| `AC-279` | Daftar basi, `complete` ditolak `VAL-146` | Penahan tampil; baris tetap | `FE-LAB-48` — penolakan asli backend |
| `AC-280` | Terima Sampling | Layar Wadah pesanan itu; nol permintaan wadah dari daftar | `FE-LAB-46` ⚠, `FE-LAB-47` ✅ |
| `AC-281` | Isi menu baris | Nol Tahan/Lanjutkan | `FE-LAB-47` ✅ |
| `AC-282` | Sidebar, judul, Nota | Persis BR-137; key/pathname lama tetap | `FE-LAB-49` ✅ |

### Matriks — backend BR-138

| AC | Skenario | Hasil yang diharapkan |
|---|---|---|
| `AC-283` | `confirm` pada `Accepted` belum dikonfirmasi | `200`; status tetap `Accepted`; `ConfirmedAt`, konfirmator, dokter terisi; satu riwayat `Order.Confirm` `Accepted`→`Accepted` |
| `AC-284` | `confirm` kedua; `confirm` pada `InProcess`/`Completed`/`Cancelled`/`OnHold`; `confirm` pada `Requested` | `409` `VAL-70`; `409` `VAL-71`; `200` → `Confirmed` |
| `AC-285` | `start-process` pada `Accepted` belum dikonfirmasi; dikonfirmasi sebelum wadah layak; dikonfirmasi sesudah | `409` `VAL-151`; `200`; `200` |
| `AC-285` (urutan) | `start-process` pada `InProcess` yang belum dikonfirmasi | `409` **status**, bukan `VAL-151` — status diperiksa lebih dulu |
| `AC-286` | `complete` pada `InProcess` tanpa konfirmasi, seluruh hasil dirilis | `200` |
| `AC-288` | Pemegang `Confirm` tanpa `Update`: `confirm`, `cancel`, `pathology-context`; pemegang `Update` tanpa `Confirm`: `confirm` | `200`, `403`, `403`; `403` |
| Non-regresi | `hold`/`resume` status salah | Tetap `400` |
| Registrasi | Aplikasi menyala | `PermissionRegistryValidator` lolos; `LabOrder : Confirm` ada di `SysActionAccess` |

### Matriks — layar BR-138

| AC | Skenario | Hasil yang diharapkan |
|---|---|---|
| `AC-287` | Baris `Requested`; `Accepted` belum dikonfirmasi; `Accepted` sudah; `InProcess` | Konfirmasi aktif/aktif/redup/redup; Proses redup/redup *konfirmasi lebih dulu*/aktif/redup |
| `AC-287` | Konfirmasi pada baris `Accepted` | Sesudah `200` baris tetap *Diterima*, kolom Konfirmasi terisi, Proses menjadi aktif |
| `AC-287` | Daftar basi: Proses ditolak `VAL-151` | Pesan backend di dialog; baris tetap |
| `AC-288` | Pengguna tanpa `LabOrder : Confirm` | Konfirmasi redup berpetunjuk izin |

### Data uji tambahan

| Data | Kegunaan |
|---|---|
| Pesanan `Accepted` belum dikonfirmasi (dev: `LAB-RSMMC-000003`) | `AC-283`, `AC-285`, `AC-287` — **menulis**; izin pemilik per sesi |
| Pesanan `InProcess` tanpa konfirmasi (dev: `LAB-RSMMC-000002`) | `AC-284` (`409`, nol tulis), `AC-286` |
| Jabatan Analis dengan `LabOrder : Confirm` sesudah langkah rilis | `AC-288` |

### Yang tidak diuji

Opsi *langsung proses*; pembatalan oleh analis (`LAB-OPEN-052`).

## Amandemen 2026-10-07 (kedua) — Daftar dokter pemeriksa dan jejak konfirmasi (BR-139)

Kontrak `LAB-API-v1` `r41` dan `LAB-PERM-v1` revision 14 — `approved` 2026-10-07 (`LAB-REQ-017`). Decisions rev 89.

### Matriks — backend BR-139

| AC | Skenario | Hasil yang diharapkan |
|---|---|---|
| `AC-289` | Pemegang `LabOrder : Confirm` memanggil `examiner-doctor-options` tanpa pencarian; dengan `search` sebagian nama, kode, spesialisasi | `200`; hanya dokter `IsActive` dan tidak terhapus; urut nama; pencarian tidak membedakan huruf besar/kecil |
| `AC-289` | Dokter nonaktif dan dokter terhapus di data uji | **Tidak** muncul |
| `AC-289` | `pageSize=500`, `pageNumber=0` | Dijepit ke 50 dan 1 |
| `AC-290` | Pengguna tanpa `LabOrder : Confirm` (mis. hanya `Read`, hanya `Update`) | `403` |
| `AC-290` | Bentuk butir | Tepat empat ruas: `id`, `doctorCode`, `fullName`, `specialistName` — nol ruas kontak/pribadi |
| `AC-292` | `confirm` pada `Accepted` → jawaban; lalu `GET /{id}` | Kelima ruas jejak konfirmasi terisi pada keduanya |
| `AC-292` | `GET /{id}` pesanan belum dikonfirmasi | Kelima ruas `null` |
| Kesetaraan predikat | Dokter yang ada di daftar dipakai `confirm` | Tidak pernah `422` `VAL-73` kecuali dinonaktifkan di antaranya |
| Registrasi | Aplikasi menyala | `PermissionRegistryValidator` lolos; nol aksi baru di `SysActionAccess` |

### Matriks — layar BR-139

| AC | Skenario | Hasil yang diharapkan |
|---|---|---|
| `AC-289` | Analis membuka dialog Konfirmasi, membuka pemilih, mengetik nama | Daftar dari endpoint Lab; **nol** panggilan ke `…/human-resource/master-data/doctors/options` |
| `AC-291` | Dialog dibuka | Pilihan kosong; Simpan redup sampai dipilih |
| `AC-292` | Simpan Konfirmasi pada baris *Diterima* | Tanpa muat ulang: baris tetap *Diterima*, kolom Konfirmasi berisi konfirmator, waktu, dokter; Konfirmasi redup; Proses aktif |
| `AC-293` | Langkah rilis | Akun analis di lingkungan sasaran memuat daftar dokter sebelum penjaga `VAL-151` aktif bagi pengguna |

### Data uji tambahan

| Data | Kegunaan |
|---|---|
| Pesanan `Accepted` belum dikonfirmasi — **dev tidak punya lagi** (F24-8) | `AC-292` layar — perlu disiapkan; menulis, izin pemilik per sesi |
| Satu dokter nonaktif dan satu terhapus | `AC-289` penyaring — harness InMemory, bukan DB bersama |
| Akun analis (pemegang `Confirm`) | `AC-289`..`AC-292` |

### Yang tidak diuji

Penyaring dokter lab (`LAB-DEC-200` tidak memintanya); perubahan `KioskRead` (milik SDM).

## Amandemen 2026-10-08 — Alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141)

Kontrak `LAB-API-v1` `r42`, `LAB-PERM-v1` revision 15, `LAB-STATE-v1` `r9`, `LAB-VAL-v1` `r18`, `LAB-INT-v1` `r6` —
**`approved` 2026-10-08** lewat `LAB-REQ-019`. Decisions rev 91. Bukti runtime: `LAB-EVD-013` bagian D.

| AC | Lapis uji | Cara | Keadaan 2026-10-08 |
|---|---|---|---|
| `AC-302` | Peramban (kiosk disamarkan) | Pasien berpesanan aktif → Konfirmasi Kehadiran; satu sesi kiosk, nol kunjungan | ✅ Tiruan tulis + bacaan sungguhan |
| `AC-303` | Peramban, tulis sungguhan | Pasien tanpa pesanan → tiket; kunjungan unit Lab tanpa dokter | ✅ `ENC-RSMMC-00177`, `00178` |
| `AC-304` | Peramban | Bacaan pesanan gagal → jalur pendaftaran | Belum |
| `AC-305` | Peramban, tulis sungguhan | Kunjungan kiosk tampil di OTC; hilang sesudah dipesan | ✅ |
| `AC-306` | Peramban, tulis sungguhan + unit FE | Satu Simpan → kunjungan/pesanan/wadah `Received`; CITO terkirim; Simpan ulang tidak menggandakan | ✅ sebagian (Simpan ulang: unit + tiruan) |
| `AC-307` | Peramban | Pilihan pembayaran pada kunjungan baru; baca-saja pada OTC | ⚠ OTC menyembunyikan, belum baca-saja |
| `AC-308` | Peramban, tiruan tulis | Pesanan dokter tanpa wadah → jenis specimen → plan/collect/receive | ✅ Tiruan |
| `AC-309` | Peramban, tulis sungguhan | Pengambil ditahan; analis kedua Layak/Tidak Layak | ✅ |
| `AC-310` | HTTP + peramban, tulis sungguhan | `409` belum lunas Rp 35.000; asuransi tidak dikunci | ✅ Tunai; asuransi belum |
| `AC-311` | Peramban | Bunyi kolom Pembayaran | ✅ *Belum Ditagih*, *Belum Lunas · Rp 35.000* |
| `AC-312` | Peramban | Centang Konfirmasi; Batal selalu dapat ditekan | ✅ |
| `AC-313` | Peramban + unit menu | Tiga menu Hasil dan Riwayat; Kirim Hasil nonaktif | ✅ |

## Amandemen 2026-10-08 (kedua) — Lingkup kunci Lunas (putaran 27)

Kontrak `LAB-API-v1` `r43`, `LAB-STATE-v1` `r10`, `LAB-VAL-v1` `r19` — **`approved` 2026-10-08** lewat `LAB-REQ-020`. Decisions rev 92.

| AC | Lapis uji | Cara | Keadaan 2026-10-08 |
|---|---|---|---|
| `AC-314` | Unit BE + unit FE | Rawat inap Tunai belum lunas → `Deferred`, sisa tampil, `start-process` `200` | ✅ Unit BE (harness InMemory 11/11 (BE working tree 2026-10-08)) + unit FE (557/557). HTTP rawat inap belum — nol pesanan rawat inap di devYoga |
| `AC-315` | Unit BE + unit FE | IGD Tunai tanpa tagihan → `Deferred` tanpa nominal, `start-process` `200` | ✅ Unit BE + unit FE. HTTP IGD belum — nol pesanan IGD di devYoga |
| `AC-316` | Unit BE + HTTP devYoga | MCU/Telemedicine/`Unknown`/jenis tak terbaca Tunai belum lunas → `409`; rawat jalan tetap `409` (regresi `AC-310`) | ✅ Unit BE (MCU, Telemedicine, `Unknown`, `null`). HTTP devYoga: 21 baris rawat jalan tetap terkunci; `start-process` `LAB-RSMMC-000023` → `409` *sisa Rp 35.000* |
| `AC-317` | Unit BE | Rawat inap/IGD berpenjamin → `Guaranteed` | ✅ Unit BE |

Rawat inap/IGD tidak dapat diuji sungguhan di devYoga selama nol pesanan Lab pada kunjungan jenis itu.

## Amandemen 2026-10-08 (ketiga) — Beranda Lab mengikuti susunan v1 (BR-140)

Kontrak `LAB-API-v1` `r44`, `LAB-VAL-v1` `r20`, `LAB-PERM-v1` revision 16 — **`approved` 2026-10-08** lewat `LAB-REQ-021`.
Decisions rev 92 (putaran 25). Rancangan: `02-backend-architecture.md` bagian 28. Kode belum ada.

| AC | Lapis uji | Cara | Keadaan 2026-10-08 |
|---|---|---|---|
| `AC-294` | Peramban | Beranda menampilkan bagian 1–9 berurutan (`03-frontend-architecture.md`, amandemen 2026-10-08) dengan komponen dan tema V2 | Belum — kode belum ada |
| `AC-295` | Unit BE (harness InMemory) | 12 pesanan hari ini WIB (3 *Selesai*, 1 *Dibatalkan*, 2 CITO — satu CITO hanya pada permintaan tanpa wadah) → 12 / 8 / 3 (25%) / 2; pesanan 23.30 WIB kemarin dan 00.00 WIB besok tidak terhitung; pesanan 06.30 WIB hari ini terhitung | Belum |
| `AC-296` | Unit BE + HTTP devYoga | `awaitingValidationCount` = `totalData` antrean validasi tahap *Menunggu Validasi* pada data yang sama; hasil Mikro *Sementara* dan PA tidak terhitung; nol kueri ke tabel pengguna/SDM | Belum |
| `AC-297` | Unit BE + peramban | Pemeriksaan tidak batal + permintaan belum masuk wadah, pada pesanan tidak batal tahun terpilih; pesanan *Dibatalkan* tidak terhitung walau pemeriksaannya tidak dibatalkan; mengganti tahun mengubah ketiga grafik dan kartu *Jenis laboratorium* | Belum |
| `AC-298` | Unit BE | Selalu 12 bulan dua seri; *Dibatalkan* dan *Draft* tidak terhitung; pesanan 2026-01-31 23.30 WIB masuk Januari | Belum |
| `AC-299` | Unit BE + peramban | Maks. 10 baris urut waktu diminta terbaru, termasuk *Dibatalkan*; klik baris membuka `/lab-orders/{id}` | Belum |
| `AC-300` | Unit FE + peramban | Waktu muat tampil; *Perbarui Data* memuat keempat sumber; `yearly` dipaksa `500` → hanya bagian tahunan bergalat | Belum |
| `AC-301` | HTTP devYoga | Akun tanpa `LabOrder : Read` → ketiga endpoint `403`, layar *Akses Ditolak* | Belum |
| `VAL-154` | Unit BE | `year` 1999 dan tahun depan → `422`; kosong → tahun berjalan WIB; batas pergantian tahun dibaca WIB | Belum |
| Regresi antrean | Unit BE | Antrean validasi: isi, urutan, dan `totalData` sama sebelum dan sesudah kueri dasarnya diangkat | Belum |

## Amandemen 2026-10-09 — CITO dari pemesanan sampai ke pemeriksaan (putaran 28)

Kontrak `LAB-API-v1` `r45` — **`approved` 2026-10-09** lewat `LAB-REQ-022`. Decisions rev 93. Task `BE-LAB-94`.

| AC | Lapis uji | Cara | Keadaan 2026-10-09 |
|---|---|---|---|
| `AC-318` | Unit BE (harness) + HTTP/peramban (tulis, atas izin) | Permintaan Hemoglobin `Cito` + Leukosit `Routine` → rencana wadah → `urgency` `Cito`/`Routine`, penanda `null`; daftar pantau `hasCito`; daftar kerja `onlyCito`; label CITO di peramban | ✅ Harness + peramban 2026-10-09 (analis Gilang, `LAB-RSMMC-000024`: *Memuat CITO*, saringan *Cito*, Nota *Hemoglobin CITO*, Daftar Kerja dan *Hanya Cito*) |
| `AC-319` | Unit BE (`asOf` tetap) + peramban | Sesudah `ChargeEligibleAt` + batas waktu prosedur → muncul di `cito-overdue`; laporan TAT cito | ⚠ Harness ✅ (`cito-overdue` terlambat 30 menit; belum muncul sebelum batas). Peramban tidak dijalankan — butuh Layak (tagihan uji), tidak diizinkan pemilik |
| `AC-320` | Unit BE | Ambil ulang: `Cito` lahir → `Cito` penanda kosong; `Cito` lewat *Tandai Cito* → penanda tersalin; cito dicabut → `Routine` berpenanda | ✅ Harness `BE-LAB-94` |
| `AC-321` | SQL migration (PostgreSQL non-bersama, atau DB dev dalam transaksi `ROLLBACK` atas izin) | Langkah 1–2 dan 3 (termasuk rantai A → B → C); satu riwayat per pemeriksaan; `Version + 1`; jalan kedua 0 baris; `Down` membalik hanya baris berpenanda. Hitung kering baca-saja | ✅ SQL 13/13 di PostgreSQL 15 devYoga dalam transaksi `ROLLBACK` (`BE-LAB-94`); hitung kering dev 0 dan 0. Penerapan sungguhan: langkah rilis `MVP-14c` |
| `AC-322` | Unit BE + HTTP baca-saja | Pesanan tanpa permintaan → `Routine`; kartu CITO Beranda sama sebelum dan sesudah | ✅ Harness + HTTP baca-saja (`dashboard/today` `200`) |
| Tambahan | Unit BE | Dua permintaan aktif prosedur sama (satu `Cito`) → `Cito`; tambah manual tetap `Routine` | ✅ Harness; `AddAsync` tidak disentuh |

### Tambahan 2026-10-09 — Rencana ulang sesudah wadah dibatalkan (putaran 29)

| AC | Lapis uji | Cara | Keadaan 2026-10-09 |
|---|---|---|---|
| `AC-323` | Unit BE | Leukosit Cito berpenanda; wadah dibatalkan; rencana ulang → Cito, penanda sama | ✅ Harness `BE-LAB-95` |
| `AC-324` | Unit BE | Hemoglobin dicabut (berpenanda), permintaan Cito; wadah dibatalkan; rencana ulang → Routine berpenanda | ✅ Harness `BE-LAB-95` |
| `AC-325` | Unit BE | Pendahulu tanpa penanda + permintaan Cito → Cito kosong; tanpa pendahulu → permintaan; ambil ulang dengan pemeriksaan lama tanpa penanda → permintaan | ✅ Harness `BE-LAB-95` |

## Amandemen 2026-10-14 — Kolom tabel v1 (`r47`) dan kartu halaman hasil v1 (`r48`)

Kontrak `LAB-API-v1` `r47` **`approved` 2026-10-09** lewat `LAB-REQ-024`; `r48` **`approved` susulan 2026-10-14** lewat
`LAB-REQ-025`. Kedua permintaan tidak menurunkan nomor AC, jadi uji di bawah memakai nomor `T-V1-*`. Seluruhnya **baca-saja**
terhadap devYoga dengan akun asli dr. Bima (Kepala Instalasi) dan Gilang (Analis); penjaga tulis mencatat nol permintaan tulis.

| Uji | Lapis | Cara | Keadaan 2026-10-14 |
|---|---|---|---|
| `T-V1-01` | HTTP | Daftar pantau PK, PA, Mikro memuat kedelapan ruas `r47` dan `orderedProcedures` | ✅ Gilang — PK 11, PA 4, Mikro 7 pesanan |
| `T-V1-02` | HTTP | Daftar pantau ditolak bagi jabatan tanpa `LabMonitoring : Read` | ✅ dr. Bima `403` |
| `T-V1-03` | HTTP | `GET /lab-orders/{id}` memuat kedelapan ruas `r48` | ✅ 8/8 pada `LAB-RSMMC-000001`, `000009`, `000014`, `000024`, kedua akun |
| `T-V1-04` | HTTP | `resultEnteredByName` pada jalur hasil PK | ✅ *Vina Aprilianti* pada `000001`; kosong bila hasil belum diisi |
| `T-V1-05` | HTTP | Jalur hasil PK menolak order Mikro/PA | ✅ `422` *"Order ini bukan Patologi Klinik"* — sesuai |
| `T-V1-06` | Peramban | Kartu halaman hasil PK, Mikro, PA cocok dengan API (Kelas, Penjamin, Poli/Kamar, DPJP, tanggal WIB, Penanggung Jawab Analis) | ✅ kedua akun |
| `T-V1-07` | Peramban | Daftar Pasien Lab: kolom v1 ada, tiga kolom lama tidak ada; baris `000024` memuat CITO, dua pemeriksaan, penjamin, user order | ✅ Gilang |
| `T-V1-08` | Peramban | Hasil dan Riwayat: Email, Poliklinik, *Terkirim ke Pasien* "Belum Terkirim" | ✅ Gilang |
| `T-V1-09` | Peramban | Penerimaan Sampling v1 terbuka | ✅ Gilang. Unit Layanan kosong (`service-units/options` `403`) — temuan lama |
| `T-V1-10` | Unit FE | `tests/unit/lab-v1-parity-rules.test.mjs` | ✅ 20/20 |

Peramban total **54/54**. Belum diuji: Simpan sungguhan pada Penerimaan Sampling v1, karena menulis data.

## Amandemen 2026-10-20 — Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`)

Menurunkan `LAB-API-v1` `r49`, `LAB-PERM-v1` revision 17, `LAB-VAL-v1` `r21`, dan `LAB-STATE-v1` `r11` — **keempatnya
`approved` 2026-10-20**. AC berasal dari decision log putaran 30/31 (`AC-326`..`AC-337`). ~~Belum ada yang dapat dijalankan —
kode belum dibangun.~~ **Seluruhnya dijalankan dan lulus per 2026-10-21** — hasil per uji di tabel *Hasil 2026-10-21* di bawah.
Uji yang menulis memakai harness InMemory atau data uji dengan izin tulis tersendiri; uji baca-saja memakai devYoga.

| Uji | AC | Lapis | Cara | Lulus bila |
|---|---|---|---|---|
| `T-S16B-01` | `AC-326` | Harness | Batal pemeriksaan dan batal wadah dengan `reason` kosong, `"  "`, dan baris baru | `422` *"Alasan pembatalan wajib diisi."*; status tidak berubah; **nol** baris `LabTransitionHistory` |
| `T-S16B-02` | `AC-327` | Harness | Batal pemeriksaan yang sudah dirilis **tanpa** alasan | `422` dengan pesan **rilis**, bukan pesan alasan |
| `T-S16B-03` | `AC-326` | Harness | Batal order dengan alasan → wadahnya ikut batal | Lulus tanpa `VAL-155` menolak — jalur ikut-order tidak berubah |
| `T-S16B-04` | `AC-328` | HTTP baca | Peristiwa batal dengan `ReasonNote` kosong pada data uji | Baris tampil, `isReasonRecorded = false`, terhitung di `totals` |
| `T-S16B-05` | `AC-329` | Harness | Order lima pemeriksaan dibatalkan + satu pemeriksaan di order lain dibatalkan sendiri | **Dua** baris (Order 1, Pemeriksaan 1); detail order memuat kelima pemeriksaan dan wadahnya |
| `T-S16B-06` | `AC-330` | HTTP | Akun dengan `LabOrder : Read`/`LabExamination : Read` saja; akun dengan `LabOperationalReport : Read` saja; akun `Read` laporan tanpa `Export` | `403` pada kedua laporan bagi dua akun pertama; akun ketiga: daftar `200`, `/export` dan `/print-log` `403` |
| `T-S16B-07` | `AC-331` | Harness | Pembatalan 1 Oktober 06.30 WIB (30 September 23.30 UTC) dan 1 September 00.10 WIB | Masuk Oktober dan September masing-masing |
| `T-S16B-08` | `AC-332` | HTTP | Laporan Pembatalan 21 baris, `pageSize` 10, halaman 1–3; lalu `/export` dengan penyaring sama | `totals` identik di ketiga halaman; berkas `.xlsx` **21** baris data; satu baris log unduhan tanpa No. RM/nama/alasan |
| `T-S16B-09` | `AC-333` | Harness + HTTP | Data dan periode yang sama di Beranda (`/dashboard/yearly`) dan Statistik Pesanan | Jumlah pesanan per bulan sama; order `Cancelled` tidak terhitung |
| `T-S16B-10` | `AC-334`, `AC-336` | Harness | Per disiplin, termasuk permintaan belum masuk wadah; tambah satu pemeriksaan `Voided` | Jumlah pemeriksaan = grafik disiplin Beranda; menambah satu gugur tidak mengubah keduanya |
| `T-S16B-11` | `AC-335` | Harness + HTTP | Pemeriksaan tanpa disiplin; kunjungan dengan unit terhapus; periksa respons dan berkas | Kolom *Belum terklasifikasi*; *Unit tidak tercatat*; **nol** No. RM/nama pasien pada respons dan `.xlsx` |
| `T-S16B-12` | `AC-337` | HTTP + unit FE | `POST /print-log` pemegang `Export`; pemegang `Read` saja; jaringan gagal (unit FE) | Satu baris log `.Print`; `403`; pratinjau tidak terbuka dan nol log |
| `T-S16B-13` | `INV-59` | Harness | Uji karakterisasi `GET /dashboard/yearly` **sebelum dan sesudah** pemindahan ke `LabOrderDemandQuery` | Seluruh angka identik — nol perubahan perilaku Beranda |
| `T-S16B-14` | — | Startup | Aplikasi menyala | `PermissionRegistryValidator` menerima `LabCancellationReport` dan `LabOrderStatisticsReport`, masing-masing `Read`/`Export` |
| `T-S16B-15` | 32.10 no. 1 | HTTP | `GET /lab-cancellation-reports` (disetujui 2026-10-20) | Satu baris log `.Read` per permintaan tanpa identitas pasien |
| `T-S16B-16` | `LAB-DEC-243` | HTTP baca | Statistik Pesanan pada data uji Kamar Bersalin | Tampil *Kamar Bersalin* di bawah jenis kunjungan kunjungannya |

**Hasil 2026-10-21**

| Uji | Hasil | Bukti |
|---|---|---|
| `T-S16B-01`..`03` | `PASS` | Harness `BE-LAB-97` 15/15; HTTP `422` nol tulis |
| `T-S16B-04` | `PASS` | Harness `BE-LAB-99`; data nyata `LAB-RSMMC-000030` *Alasan tidak dicatat*, terhitung (`FE-LAB-55` bagian 9) |
| `T-S16B-05` | `PASS` | Harness `BE-LAB-99`/`100`; data nyata `LAB-RSMMC-000029`: satu baris, detail lima pemeriksaan (`FE-LAB-56` bagian 9) |
| `T-S16B-06` | `PASS` | Akun asli: dr. Bima bertahap tanpa izin → `Read` → `Export` (2026-10-20); Gilang `403` kesepuluh endpoint (2026-10-21) |
| `T-S16B-07` | `PASS` | Harness `BE-LAB-99`; uji unit layar (batas hari WIB) |
| `T-S16B-08` | `PASS` | HTTP `BE-LAB-100`; peramban halaman 1 = halaman 2 (`FE-LAB-55`) |
| `T-S16B-09`, `10`, `13` | `PASS` | Harness `BE-LAB-96`/`98`; Statistik = Beranda di devYoga |
| `T-S16B-11` | `PASS` | Harness; data nyata kolom *Belum terklasifikasi* di layar dan `.xlsx` (`FE-LAB-54` bagian 9) |
| `T-S16B-12` | `PASS` | HTTP log `.Print`; uji unit FE penjalan cetak; peramban putus → nol pratinjau, akun dr. Bima satu log |
| `T-S16B-14`, `15` | `PASS` | Startup validator; log `.Read` tanpa pasien |
| `T-S16B-16` | `PASS` | Data uji `MVP-15e`: *Kamar Bersalin* di bawah IGD, kelompok Rawat Inap — peramban dr. Bima (`FE-LAB-54` bagian 9) |

**Data uji yang dibutuhkan** (izin tulis tersendiri) — **dibuat 2026-10-21** (`LAB-RSMMC-000025`..`000030`, langkah rilis `MVP-15e` butir 3): satu order per jenis kunjungan Rawat Inap, IGD, dan unit Kamar
Bersalin; satu pembatalan lama tanpa alasan; satu pemeriksaan gugur; satu pemeriksaan tanpa disiplin. devYoga hari ini
hanya memuat order Rawat Jalan (`CAP-P30-08`).

## Amandemen 2026-11-25 — Penjadwalan ulang pemeriksaan (`S20-1`)

Menurunkan `LAB-API-v1` `r50`, `LAB-PERM-v1` revision 18, `LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12` (**`draft`**) dan
`04-prd-to-mvp.md` bagian 33. Seluruh uji **belum dijalankan** — status `Belum`. Data samaran; data asli devYoga hanya
dengan izin tulis tersendiri.

| ID | Skenario | Langkah | Hasil yang diharapkan | AC | Status |
|---|---|---|---|---|---|
| `T-S20-01` | Bawaan tanggal rencana | `POST /lab-orders/by-examinations` tanpa `plannedDate` pukul 00.30 WIB | Setiap pesanan `plannedDate` = tanggal WIB hari itu, bukan sehari sebelumnya | `AC-339` | Belum |
| `T-S20-02` | Isi awal data lama + tanggal lampau | Terapkan migration; pesanan diminta `18:30 UTC`. Lalu `POST` dengan `plannedDate` kemarin | `PlannedDate` = tanggal WIB keesokannya; nol `LabOrderReschedule`. `POST` → `422` `VAL-166`, nol pesanan | `AC-339` | Belum |
| `T-S20-03` | Jadwal ulang berhasil | `PUT reschedule` pesanan `Confirmed` wadah `Planned` | `200`; tanggal baru; tepat satu riwayat; status pesanan dan wadah, kunjungan, CITO sama | `AC-338`, `AC-343` | Belum |
| `T-S20-04` | Jendela status | `Requested` tanpa wadah; `OnHold` dari `Confirmed`; `OnHold` dari `InProcess`; `Accepted` | Dua pertama `200`; dua terakhir `409` `VAL-160`; `OnHold` tetap `OnHold` | `AC-341`, `AC-343` | Belum |
| `T-S20-05` | Wadah efektif | `Cancelled`+`Planned`; `OnHold` dari `Planned`; `OnHold` dari `Collected`; `Rejected`; `RecollectionRequired`+pengganti `Planned` | `200`, `200`, `409`, `409` (pesan ambil ulang), `200` | `AC-341`, `AC-355` | Belum |
| `T-S20-06` | Kunjungan selesai | Kunjungan `Completed`, `Cancelled`, `NoShow` | `409` `VAL-162` ketiganya | `AC-347` | Belum |
| `T-S20-07` | CITO | Permintaan `Ordered` ber-CITO tanpa wadah; pemeriksaan ber-CITO; sesudah dokter mencabut; pemeriksaan CITO gugur | `409`, `409`, `200`, `200` | `AC-348` | Belum |
| `T-S20-08` | MCU | Pesanan ber-`CoveringMcuOrderId`; pesanan komponen MCU di luar paket; pesanan biasa | `409`, `409`, `200` | `AC-350` | Belum |
| `T-S20-09` | Isi dan batas | Tanggal kemarin; tanggal sama; alasan `"  "`; ke 90 hari ke depan; empat kali berturut-turut | `422` `VAL-157`; `422` `VAL-158`; `422` `VAL-159`; `200`; keempatnya `200`, `rescheduleCount` 4 | `AC-342`, `AC-349` | Belum |
| `T-S20-10` | Izin | Tanpa `Reschedule`; hanya `Update`; dengan `Reschedule` | `403`; `403`; `200`. Validator izin startup lulus | `AC-340` | Belum |
| `T-S20-11` | Seeder | Startup pertama; cabut dari Analis lalu startup ulang | Jabatan pemegang `Hold` memperoleh `Reschedule`, jabatan lain tidak; sesudah dicabut tidak diberikan kembali; Kepala Instalasi tidak dari seeder | `AC-354` | Belum |
| `T-S20-12` | Satu rumus | Untuk setiap kasus `T-S20-04`..`08`: bandingkan `canReschedule`/`rescheduleBlockReason` detail dan daftar dengan hasil `PUT` | Selalu sama; pesan `409` = `rescheduleBlockReason` | `AC-353` | Belum |
| `T-S20-13` | Daftar pantau | `dateCategory=PlannedDate` hari ini + `includeOverdue`; tanpa `includeOverdue`; tanpa `dateCategory` | Rencana hari ini + terlewat (`isOverdue`, `overdueDays`); hanya hari ini; perilaku `OrderDate` | `AC-344`, `AC-346`, `AC-356` | Belum |
| `T-S20-14` | Layar basi (bila 33.10 no. 2) | Dua petugas memuat versi 4; A menjadwalkan ulang; B mengirim versi 4 | A `200`; B `409` `VAL-165`; satu riwayat | — | Belum |
| `T-S20-15` | Riwayat dan laporan | `GET reschedules` oleh pemegang `LabOrder : Read`; Laporan Pembatalan periode yang sama | Riwayat lengkap; laporan **tidak** memuat jadwal ulang | `AC-352` | Belum |
| `T-S20-16` | Kiosk | Pesanan rencana ke depan dan terlewat | `isEarly`/`isOverdue` benar; tanpa alasan; konfirmasi nol tulis | `AC-351` | Belum |
| `T-S20-17` | Penanda bukan penghalang | Rencana Senin; rencanakan dan ambil wadah Jumat sebelumnya | Berhasil; tanggal rencana tetap Senin | `AC-345` | Belum |
| `T-S20-18` | Layar | Akun Analis, Kepala Instalasi, dokter `Read`; dialog; `409`; Hasil dan Riwayat | Tombol tampil/nonaktif/tersembunyi sesuai izin dan penanda; pesan server apa adanya; Hasil dan Riwayat bawaan *Tanggal Order* | `AC-344`, `AC-353`, `AC-356` | Belum |

## Amandemen 2026-11-27 — Penyerahan hasil kepada pasien (`S17-1`)

Menurunkan `LAB-API-v1` `r51`, `LAB-PERM-v1` revision 19, `LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13` (**`draft`**) dan
`04-prd-to-mvp.md` bagian 34. Seluruh uji **belum dijalankan** — status `Belum`. Data samaran; data asli devYoga hanya
dengan izin tulis tersendiri.

| ID | Skenario | Langkah | Hasil yang diharapkan | AC | Status |
|---|---|---|---|---|---|
| `T-S17-01` | Terbit versi 1 | `PUT complete` order PK; panggil ringkasan dua kali; ulangi dengan pembangkit PDF dipaksa gagal; buka order lama yang sudah *Selesai* | Satu dokumen + versi 1 (`{nomor cetak}-V1`, token, SHA-256); kedua panggilan tidak menambah versi; `complete` tetap `200` saat PDF gagal dan ringkasan `DocumentNotReady` lalu terbit pada pembacaan berikut; order lama memperoleh versi 1 | `AC-366` | Belum |
| `T-S17-02` | Ringkasan | `GET by-order/{id}` oleh pemegang `LabExamination : Read` | Versi, gerbang, `sentCount`, `needsResend`, riwayat; nomor **tersamar**; token tidak ada di respons | `AC-360` | Belum |
| `T-S17-03` | *Preview* | Order PK sebagian dirilis; order nol rilis; order PA | PDF bertanda air tanpa QR; `409` `NothingReleased`; `409` `DisciplineNotSupported` | `AC-358` | Belum |
| `T-S17-04` | Gerbang | Kelima kode: PA/disiplin kosong, belum *Selesai*, versi belum terbit, disiplin nonaktif, sensitif belum disetujui | Ringkasan, daftar pantau, dan `409` setiap tindakan memberi kode dan pesan yang **sama** | `AC-357`, `AC-365`, `AC-370`, `AC-373` | Belum |
| `T-S17-05` | Cetak/unduh | `GET versions/1/file?purpose=print` dan `download` dengan gerbang terbuka; `purpose` kosong; tanpa `Print` | PDF terbuka tanpa sandi, menolak penyuntingan; tercatat di log; `422`; `403` | `AC-367` | Belum |
| `T-S17-06` | Persiapan WhatsApp | Pasien `+62 812-3456-7890`, `081234567890`, `0215551234`, tanpa nomor, tanpa tanggal lahir | `6281234567890` (dua yang pertama) + teks pesan tanpa nama pasien; `409` `PatientPhoneInvalid`; `409` `PatientPhoneMissing`; `409` `PatientBirthDateMissing` | `AC-359`, `AC-369` | Belum |
| `T-S17-07` | Salinan bersandi | `GET versions/1/whatsapp-file` | PDF meminta sandi; terbuka dengan tanggal lahir `HHBBTTTT`; isi dan nomor = arsip; tidak ada berkas baru di penyimpanan | `AC-367` | Belum |
| `T-S17-08` | Catat kirim | `Sent`; `Failed` + `NotRegisteredOnWhatsApp`; `Failed` tanpa alasan; `Other` tanpa keterangan; `Sent` + alasan; `clientRequestId` sama dua kali; id sama isi beda; kiriman ke-4 | `201` angka 1; `201` angka tetap; `422`; `422`; `422`; `200` satu baris; `409`; `201` | `AC-360`..`AC-362` | Belum |
| `T-S17-09` | Persetujuan | Order bersensitif: perilis menyetujui; penyetuju lain menolak tanpa alasan; menolak beralasan; lalu menyetujui; menyetujui lagi; order tanpa sensitif | `409` `ApproverIsReleaser`; `422`; `201` gerbang tertutup *ditolak*; `201` gerbang terbuka; `409` `AlreadyApproved`; `409` `ApprovalNotRequired` | `AC-373`..`AC-375` | Belum |
| `T-S17-10` | Aktivasi | Aktifkan tanpa centang; tanpa alasan; dengan `VerificationBaseUrl` kosong; dengan lengkap; aktifkan lagi; nonaktifkan; PA | `422`; `422`; `409`; `200` + jejak; `409` `NoChange`; `200`, catatan kirim dan arsip tidak berubah; `422` | `AC-370`..`AC-372` | Belum |
| `T-S17-11` | Daftar sensitif | Tambah; tambah lagi pemeriksaan yang sama; cabut tanpa alasan; cabut beralasan; tandai ulang | `201`; `409`; `422`; `200`; `201` baris baru | `AC-373` | Belum |
| `T-S17-12` | Izin dan seeder | Startup pertama; Analis mengaktifkan; tanpa `Send` mencatat; validator izin | Pemegang `Hold` memperoleh `Send`/`Print`, tidak `Approve`; `403`; `403`; validator lulus | `AC-364`, `AC-371` | Belum |
| `T-S17-13` | Daftar pantau | Hasil dan Riwayat PK berisi order terkirim 2 kali, gagal 1 kali, belum terbit | `patientResultSentCount` 2; ruas gerbang sama dengan ringkasan; jumlah perjalanan basis data tidak bertambah per baris | `AC-360`, `AC-376` | Belum |
| `T-S17-14` | Layar | Lihat `03-frontend-architecture.md` amandemen 2026-11-27 — E2E API tiruan + peramban data asli | Aksi tampil/nonaktif/tersembunyi sesuai izin dan gerbang; alur kirim membuka `wa.me` bernomor backend; angka naik sesudah *Terkirim* | `AC-357`..`AC-364` | Belum |

## Amandemen 2026-12-08 — Jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`)

Menurunkan `03-frontend-architecture.md` amandemen 2026-12-08, `LAB-INT-v1` `r7` bagian 11, `LAB-PERM-v1` revision 20
bagian 22 (**`approved` 2026-12-08**), dan `04-prd-to-mvp.md` bagian 35. Status disegarkan 2026-12-08 (revision 24) dari laporan
`FE-LAB-63` dan `FE-LAB-64`: uji layar memakai **API tiruan** di dev 3000, bukan backend asli; satu-satunya uji akun nyata adalah `T-S21-08`. Data
samaran (*Rina Kartika*, NIK `3174055203900002`); pasien uji di devYoga hanya dengan izin tulis tersendiri.

| ID | Skenario | Langkah | Hasil yang diharapkan | AC | Status |
|---|---|---|---|---|---|
| `T-S21-01` | Tombol dan teks | Pencarian non-kiosk tanpa hasil; pencarian berhasil; jalur kiosk (`encounterId`) | Peringatan berbunyi persis `LAB-DEC-306` + tombol; dua lainnya tanpa tombol | `AC-377` | **Lulus** 2026-12-08 — e2e API tiruan, termasuk jalur kiosk ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) |
| `T-S21-02` | Izin tampilan | API izin tiruan: `Patient : Create` ada; tidak ada; respons izin ditahan (memuat); respons izin `500` | Aktif; nonaktif + *Anda belum berhak mendaftarkan pasien baru — minta petugas pendaftaran*; nonaktif tanpa kalimat itu; nonaktif tanpa kalimat itu. Tombol nonaktif: nol navigasi, nol permintaan | `AC-378` | **Lulus** 2026-12-08 — e2e keempat keadaan izin; klik paksa nol navigasi dan nol permintaan; kontrol mutasi tertangkap ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) |
| `T-S21-03` | Isian awal | Filter nama, NIK 16 digit, tanggal lahir, No. RM, jenis kelamin terisi → tombol; ulangi dengan NIK 15 digit | Tambah Pasien berisi nama, NIK, *KTP*, tanggal lahir; No. RM dan jenis kelamin kosong; alamat hanya `?prefill=<token>`. NIK 15 digit → jenis identitas tidak terisi | `AC-379` | **Lulus sebagian** 2026-12-08 — terbukti: alamat hanya `?prefill=<token>`, isi `sessionStorage` (nama, NIK, `KTP`, tanggal lahir; tanpa No. RM dan jenis kelamin), NIK 15 digit tanpa jenis identitas. **Belum diamati:** isian tampil di formulir Tambah Pasien — dicakup `T-S21-08`. Catatan: formulir Manajemen Pasien tetap menampilkan bawaan *KTP* miliknya sendiri pada NIK 15 digit ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) |
| `T-S21-04` | Konfirmasi | Pilih satu pemeriksaan → tombol → *Batal*; lalu → *Lanjutkan*; ulangi tanpa isian lain | Dialog berbunyi persis `LAB-DEC-302`; *Batal* isian utuh; *Lanjutkan* pindah; tanpa isian langsung pindah | `AC-380` | **Lulus** 2026-12-08 — dialog `LAB-DEC-302`, *Batal* isian utuh, *Lanjutkan* pindah, tanpa isian langsung pindah. Isian e2e memakai *Keterangan*; cabang pemeriksaan dijamin uji unit `hasReceptionInput` ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) |
| `T-S21-05` | Kembali dengan pasien | Buka Penerimaan dengan penanda + `patientId` + `medicalRecordNumber` (API pencarian tiruan mengembalikan pasien ber-ID sama) | Pasien terpilih, `patientId` form terisi, ruas baca-saja terisi; alamat bersih dari ketiga parameter | `AC-381`, `AC-386` | **Lulus (alamat kembali tiruan)** 2026-12-08 — hanya ID sama terpilih walau baris ber-No. RM sama di urutan pertama; pasien pendaftaran terisi; alamat dibersihkan `replaceState`; muat ulang tidak memilih lagi. Verifikasi akhir sesudah `FE-EXT-02` ([`FE-LAB-64.md`](../task/report/frontend/FE-LAB-64.md)) |
| `T-S21-06` | Kembali tanpa pasien | Penanda saja; penanda + No. RM tanpa ID; No. RM cocok tetapi ID beda; pencarian `500`; pencarian nol hasil | Seluruhnya: tidak ada pasien terpilih, *Pasien belum dipilih — cari kembali*; alamat bersih | `AC-382`, `AC-386` | **Lulus** 2026-12-08 — kelima kasus; pasien pendaftaran tetap kosong (ID alamat tidak dipercaya); pesan hilang sesudah petugas mencari ulang ([`FE-LAB-64.md`](../task/report/frontend/FE-LAB-64.md)) |
| `T-S21-07` | Kiosk tidak berubah | Buka dari Daftar Pasien OTC dengan `encounterId` | Perilaku kiosk lama (ringkasan dari query, pencocokan No. RM) tetap; tidak ada pesan *cari kembali* | — (`F21-6`) | **Lulus** 2026-12-08 — banner kiosk, pencocokan No. RM kiosk tetap, `encounterId` tetap di alamat, tanpa pesan baru ([`FE-LAB-64.md`](../task/report/frontend/FE-LAB-64.md)) |
| `T-S21-08` | Rilis dengan akun nyata (dev 3000, devYoga) | (a) Dokter Umum sebelum butir 1 → Simpan di Tambah Pasien; sesudah butir 1 dan 2 → jalan pintas penuh. (b) Analis Laboratorium. (c) SuperAdmin | (a) `403` sebelum; sesudah: pasien tersimpan, No. RM terbit, kembali dan terpilih. (b) tombol nonaktif; `POST …/patients/admin` langsung → `403`. (c) berhasil | `AC-384`, `AC-385` | Belum — menunggu `FE-EXT-01`/`FE-EXT-02` (`LAB-REQ-026`) dan langkah rilis `MVP-18c` (Role Access `Patient : Create`, akun uji). Syarat rilis `LAB-DEC-309` |
| `T-S21-09` | Statis | Cari di source Laboratorium BE dan FE panggilan `POST`/`PUT` ke `…/patient-management/master-data/patients` dan formulir pasien sendiri; sertakan kontrol negatif yang harus kena | Nol temuan di Lab; kontrol negatif kena | `AC-383` | **Lulus** 2026-12-08 — nol temuan di source Lab FE dan BE; kontrol negatif kena (FE: Rawat Inap, IGD, MCU, Optik; BE: 45 berkas modul lain) ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) |
| `T-S21-10` | Unit aturan | `buildReceptionPatientPrefill`, `hasReceptionInput`, `resolveReturnedPatient` | Lihat `03-frontend-architecture.md` amandemen 2026-12-08, *Uji yang dibutuhkan* | `AC-379`, `AC-380`, `AC-386` | **Lulus** 2026-12-08 — unit 13 uji: `buildReceptionPatientPrefill`, `hasReceptionInput` ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)); `parseReceptionReturn`, `resolveReturnedPatient` ([`FE-LAB-64.md`](../task/report/frontend/FE-LAB-64.md)); kontrol mutasi tertangkap |

## Amandemen 2026-12-16 — Koreksi ganti nilai sesudah rilis (`S6-1`)

Menurunkan `LAB-API-v1` `r55`, `LAB-VAL-v1` `r26`, `LAB-STATE-v1` `r16`, `LAB-PERM-v1` revision 23, `LAB-INT-v1` `r10`
(seluruhnya **`approved`** 2026-12-16), `02-backend-architecture.md` bagian 38, dan `04-prd-to-mvp.md` bagian 38. Seluruh uji **belum
dijalankan** — status `Belum`. Data samaran (*Rina Kartika*, order `LAB-RSMMC-000041`); data asli devYoga hanya dengan
izin tulis tersendiri. Uji dua orang PK/MB membutuhkan penunjukan kedua `LAB-REL-PK`/`-MB` (devYoga hari ini satu
pemegang per disiplin, `CAP-P43-05`). Harness: **wajib** `TegakkanKunciUnikAsync` untuk index unik tersaring.

| ID | Skenario | Langkah | Hasil yang diharapkan | AC | Status |
|---|---|---|---|---|---|
| `T-S6-01` | Disiplin belum aktif | `POST lab-result-corrections` atas hasil PK terrilis sebelum PK diaktifkan; ulangi atas laporan PA sesudah hanya PA diaktifkan | PK: `409` `VAL-205` berisi arahan prosedur manual, **nol** baris pengajuan; PA: `201` | `AC-427` | Belum |
| `T-S6-02` | Aktivasi | `PUT lab-result-correction-settings/ClinicalPathology/activation` tanpa alasan; tanpa centang teken; lengkap; ulangi lengkap; nonaktifkan; tanpa `Update` | `422`; `422` `VAL-219`; `200` + riwayat; `409` `VAL-219`; `200`; `403` | `AC-427` | Belum |
| `T-S6-03` | Ajukan PK | Sp.PK pemegang `LAB-VAL-PK` mengajukan Kalium 7,2 → 4,2 alasan *SALAH-KETIK* | `201` `Submitted`, `baseVersionNumber = 1`; respons hasil `correction.openCorrectionId` terisi; nol baris `LabResultVersion` | `AC-417`, `AC-425` | Belum |
| `T-S6-04` | Ajukan ditolak | Hasil belum dirilis; pengajuan kedua atas Kalium; alasan kosong; alasan `RequiresNote` tanpa catatan; isi sama dengan berlaku; `expectedResultVersion` lama; analis tanpa kode `LAB-VAL-PK`; dua pengajuan serentak | `409` `VAL-206`; `409` `VAL-207`; `422` `VAL-208`; `422` `VAL-208`; `422` `VAL-210`; `409` `VAL-217`; `403` `VAL-211`; satu `201` + satu `409` `VAL-207` (index unik) | `AC-425` | Belum |
| `T-S6-05` | Penahanan dokumen | Order *Selesai* berisi Kalium (diajukan) dan Natrium: ringkasan, cetak, unduh, salinan bersandi, catat kirim | Kelimanya `409` `CorrectionPending` *"…Kalium sedang diajukan koreksi"*, termasuk untuk Natrium | `AC-417`, `AC-430` | Belum |
| `T-S6-06` | Penahanan penyelesaian | `PUT lab-orders/{id}/complete` pada order belum *Selesai* yang punya pengajuan terbuka | `409` `LAB_ORDER_COMPLETION_BLOCKED` dengan butir `kind = CorrectionPending` | `AC-420` | Belum |
| `T-S6-07` | Setujui orang kedua | Sp.PK kedua pemegang `LAB-REL-PK` → `approve` | `200` `Approved`, `resultingVersionNumber = 2`; versi 1 `Superseded` (`EffectiveAt = ReleasedAt`), versi 2 `Current`; `ReleasedAt`, `ReleasedByUserId`, `ValidatedAt`, `ResultEnteredAt` **tidak berubah**; satu `LabTransitionHistory` `CorrectResult`; status order tidak berubah | `AC-420`, `AC-425` | Belum |
| `T-S6-08` | Kritis → normal | Kalium 7,2 (kejadian terbuka, percobaan *Pending*) dikoreksi ke 4,2 dan disetujui | Kejadian `SupersededByCorrection`; percobaan `Superseded`; order tidak tertahan olehnya; satu lonceng koreksi per penerima → `Sent` ≤ 2 menit; isi lonceng tanpa nilai | `AC-418`, `AC-419` | Belum |
| `T-S6-09` | Normal → kritis | Kalium 4,2 dikoreksi ke 7,2, aturan kritis disetujui sebelum persetujuan | Kejadian baru `ResultVersionNumber = 2`, `OpenedAt` = saat persetujuan; nol lonceng koreksi; kejadian lama yang sudah *Tuntas* tidak berubah | `AC-418` | Belum |
| `T-S6-10` | Laporan atas kejadian digantikan | `POST lab-critical-events/{id}/read-back-report` pada kejadian `SupersededByCorrection`; daftar pantau `Unresolved`; pekerja eskalasi | `409` `VAL-218`; kejadian tidak tampil; nol eskalasi | `AC-418` | Belum |
| `T-S6-11` | Rangkap PK | Pengaju PK menyetujui sendiri tanpa alasan; dengan `SHIFT-TUNGGAL` | `422` `VAL-213`; `200`, `isSelfApproval = true`, alasan tersalin | `AC-422` | Belum |
| `T-S6-12` | Rangkap PA | Pengaju PA menyetujui sendiri dengan alasan | `409` `VAL-213` | `AC-422` | Belum |
| `T-S6-13` | Tanpa kode rilis | Pemegang `LabResultCorrection : Approve` tanpa `LAB-REL-PK` menyetujui; data kewenangan tidak terbaca | `403` `VAL-212`; `503`, nol perubahan | `AC-422` | Belum |
| `T-S6-14` | Tolak dan tarik | Tolak tanpa alasan; tolak beralasan; pengaju menolak sendiri; tarik oleh bukan pengaju; tarik oleh pengaju; setujui pengajuan yang sudah ditolak | `422` `VAL-215`; `200` `Rejected`, gerbang terbuka, nol versi; `409` `VAL-216`; `403` `VAL-216`; `200` `Withdrawn`; `409` `VAL-214` | `AC-421`, `AC-430` | Belum |
| `T-S6-15` | Dokumen versi 2 | Order *Selesai*, dokumen versi 1 sudah `Sent`; koreksi disetujui | Versi 1 `Superseded` + token dicabut; versi 2 `Current` dengan `LabResultCorrectionRequestId`; *Perlu kirim ulang*; PDF: nilai baru, *Hasil revisi* + tanggal-jam, *Menggantikan dokumen …-V1*, nilai lama tidak tercetak; pembangkit PDF dipaksa gagal → `DocumentNotReady` sampai terbit | `AC-423`, `AC-428` | Belum |
| `T-S6-16` | Dokumen versi 1 sesudah koreksi | Order belum *Selesai* dikoreksi, disetujui, lalu diselesaikan | Versi 1 memuat nilai baru bertanda *Hasil revisi* + tanggal-jam, **tanpa** *Menggantikan*; hasil yang tidak dikoreksi tanpa tanda | `AC-428` | Belum |
| `T-S6-17` | MB dan PA | MB: dua isolat → satu isolat berbeda; PA: isian *Kesimpulan* + tingkat temuan → *Kritis* dengan kondisi | Versi baru memuat himpunan isolat/isian baru; versi lama utuh di `by-order`; PA: token pemeriksaan PA ikut naik, fakta rilis tetap; kejadian PA baru | `AC-418`, `AC-425` | Belum |
| `T-S6-18` | Kartu Beranda | `GET lab-orders/dashboard/today` oleh pemegang `LAB-REL-PK` saja (dua pengajuan PK, satu MB); oleh pengguna tanpa kode rilis; saat pembaca kewenangan dipaksa gagal | `Available`, `count = 2`; `NoReleaseAuthority`, `count = null`; `Unavailable`, `count = null`; `awaitingValidationCount` tidak berubah | `AC-421`, `AC-429` | Belum |
| `T-S6-19` | Rekam medis | Baca berkas pasien dokumen `LaboratoryResult` sesudah `T-S6-07`, kunjungan terbuka dan sudah ditutup | Nilai 4,2; `IsCorrected = true`; pendaftaran keutuhan tetap satu (bagian Lab). Riwayat versi dan penolakan addendum — **menunggu `RM-DEC`** | `AC-426` | Belum |
| `T-S6-20` | Privasi | Periksa log audit dan isi lonceng seluruh uji di atas; daftar *Koreksi Menunggu* | Tanpa nilai, nama pasien, nama pemeriksaan di log dan lonceng; daftar tanpa nilai | `AC-424` | Belum |
| `T-S6-21` | Data laporan kelak | Kueri pengajuan per rentang `DecidedAt` dan disiplin | Seluruh isian `LAB-DEC-348` tersedia tanpa membaca log | `AC-424` | Belum |
| `T-S6-22` | Regresi | Uji `S4`, `S4d-1`, `S4e`, `S5` yang ada sesudah `LabFourEyesExceptionPolicy` diangkat dan index kejadian diganti | Seluruhnya tetap lulus; rilis ulang tetap nol kejadian kedua | `AC-404` | Belum |
| `T-S6-23` | Layar | Lihat `03-frontend-architecture.md` amandemen 2026-12-16 — E2E API tiruan (enum dikirim sebagai angka) + peramban data asli | Tombol dan lencana menurut izin, `canSubmit`, `allowedActions`; kartu tiga keadaan; dialog penyelesaian dan panel pasien menampilkan `CorrectionPending` | `AC-417`..`AC-430` | Belum |

### Yang tidak diuji pada slice ini

Tampilan riwayat versi dan penolakan addendum di layar Rekam Medis (milik `BC-MRC`, menunggu `RM-DEC`); lonceng terbaca
dokter (`LAB-COORD-026`); laporan jumlah koreksi (`LAB-DEC-348`); hasil MB *Sementara* (`S4d-2`).
