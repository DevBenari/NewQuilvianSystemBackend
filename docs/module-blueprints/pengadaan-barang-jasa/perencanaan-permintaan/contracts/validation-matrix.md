# Perencanaan & Permintaan — Matriks Validasi

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-PP-VAL` · `last_changed_in: 1.5` (`PBJ-DEC-154`, 2026-12-17; isian Jumlah dan Harga Perkiraan, `PBJ-VAL-003` diperluas, `PBJ-VAL-013`..`015` baru) · status: isi sampai 1.3 `approved` (`PBJ-DEC-034`; 1.3 dari `PBJ-DEC-098`, `099`, 2026-11-30); 1.4 `approved` oleh Pengguna sesi 2026-12-15 (jawaban "lanjutkan" atas pertanyaan approval 2026-12-15); 1.5 `approved` oleh Pengguna sesi 2026-12-17 (`PBJ-DEC-155`; bagian 1.1) |
| Pemilik | Pengguna sesi · `approved_by: Pengguna sesi` · `approved_at: 2026-11-12` |
| Masukan | `PBJ-DEC-007`..`030`; state matrix `PBJ-PP-STATE` 1.0. **1.4:** `PBJ-DEC-152`, `PBJ-ASM-010`; `02-backend-architecture.md` amendment 14 Desember 2026 (tabel sebab per jenis dokumen); penyedia akses lampiran di backend `c07d3052a`. **1.5:** `PBJ-DEC-154`, `PBJ-AC-051` (approved 2026-12-17); kapasitas kolom dari `data/data-dictionary.md` dan model `Prc*` di backend `14a8e3177`; isian layar di frontend `51ec9ca78` (termasuk commit `f4402a80b`) |

Semua validasi dijalankan di **server**. Validasi di frontend hanya membantu pengguna, bukan penjaga.
Kode HTTP: 422 untuk isian tidak memenuhi aturan, 409 untuk bentrok status atau data bersamaan, 404 untuk
data di luar cakupan pengguna, 403 untuk izin yang tidak dimiliki.

## 1. Permintaan Pengadaan

| Kode | Aturan | Berlaku pada | Kondisi ditolak | Pesan bagi pengguna | HTTP |
| --- | --- | --- | --- | --- | --- |
| `PBJ-VAL-001` | Minimal satu baris | Ajukan | Tidak ada baris aktif | "Pengajuan harus berisi minimal satu barang atau jasa." | 422 |
| `PBJ-VAL-002` | Kuantitas positif | Simpan, Ajukan | Kuantitas ≤ 0. **Contoh:** 0 kursi roda | "Jumlah pada baris {n} harus lebih dari 0." | 422 |
| `PBJ-VAL-003` | Desimal sesuai satuan | Simpan | Kuantitas pecahan untuk satuan `IsDecimalAllowed = false`. **Contoh:** 1,5 unit | "Satuan {satuan} tidak boleh pecahan." | 422 |
| `PBJ-VAL-004` | Estimasi harga tidak negatif | Simpan | Harga < 0 | "Perkiraan harga tidak boleh negatif." | 422 |
| `PBJ-VAL-005` | Barang aktif di katalog | Simpan, Ajukan | Barang nonaktif atau tidak ada | "Barang {kode} tidak aktif di katalog. Pilih barang lain atau minta Tim Pengadaan mengaktifkannya." | 422 |
| `PBJ-VAL-006` | Justifikasi wajib | Ajukan | Kosong atau < 10 karakter | "Alasan kebutuhan wajib diisi (minimal 10 karakter)." | 422 |
| `PBJ-VAL-007` | Tanggal kebutuhan | Ajukan | Tanggal dibutuhkan sebelum hari ini | "Tanggal dibutuhkan tidak boleh sebelum hari ini." | 422 |
| `PBJ-VAL-008` | Alasan mendesak (`PBJ-DEC-016`) | Ajukan | Mendesak tanpa alasan atau tanpa batas waktu | "Permintaan mendesak wajib berisi alasan dan batas waktu." | 422 |
| `PBJ-VAL-009` | Alasan di luar rencana (`PBJ-DEC-014`, `029`) | Ajukan | Ada kuantitas di luar rencana tanpa alasan pada baris itu. **Contoh:** sisa rencana 4, diminta 6, alasan kosong | "Baris {n}: {jumlah} {satuan} di luar rencana. Isi alasannya." | 422 |
| `PBJ-VAL-010` | Unit dalam cakupan (`PBJ-DEC-020`) | Buat, Ajukan | Pengguna tidak punya penempatan aktif di unit PR | "Anda tidak terdaftar di unit {unit}." | 404 (cakupan) / 422 (isian) |
| `PBJ-VAL-011` | Sumber dana aktif | Ajukan | Sumber dana nonaktif atau kosong | "Pilih sumber dana yang masih aktif." | 422 |
| `PBJ-VAL-012` | Baris rencana cocok | Ajukan | `NeedPlanLineKey` dipilih tetapi barang, unit, atau tahun berbeda dengan baris rencana | "Baris {n} tidak sesuai dengan rencana yang dipilih." | 422 |
| `PBJ-VAL-020` | Cek stok masuk akal | Catat cek stok | Dipenuhi stok > tersedia, dipenuhi stok > diminta, atau nilai negatif. **Contoh:** diminta 20, tersedia 5, dipenuhi 8 | "Jumlah dipenuhi dari stok tidak boleh melebihi stok tersedia ({tersedia}) maupun jumlah diminta ({diminta})." | 422 |
| `PBJ-VAL-021` | Semua baris sudah dicek | Selesaikan verifikasi | Ada baris tanpa hasil cek stok | "Masih ada {k} baris yang belum dicek stoknya." | 422 |
| `PBJ-VAL-030` | Alasan tindakan | Kembalikan, Tolak, Batal (bernomor) | Kosong | "Alasan wajib diisi." | 422 |
| `PBJ-VAL-090` | Data tidak basi | Ubah | `ExpectedRowVersion` ≠ data saat ini | "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda." | 409 |
| `PBJ-VAL-091` | Konfigurasi approval ada | Selesaikan verifikasi | Definisi `Wfl` tidak aktif, atau tidak ada penyetuju sama sekali | "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator." | 409 |
| `PBJ-VAL-092` | Belum masuk paket | Batal setelah disetujui | PR sudah `CONVERTED_TO_PACKAGE` | "Pengajuan sudah masuk paket dan tidak dapat dibatalkan dari sini." | 409 |
| `PBJ-VAL-093` | Transisi sah | Semua aksi status | Lihat transisi tidak sah di `state-transition-matrix.md` | "Status pengajuan tidak memungkinkan tindakan ini." | 409 |
| `PBJ-VAL-094` | Saringan tanggal sah (1.2, `PBJ-DEC-055`) | Baca daftar | Tanggal akhir sebelum tanggal awal, atau `customPeriod` tidak dikenal. **Contoh:** awal 30-11-2026, akhir 01-11-2026 | "Tanggal akhir tidak boleh sebelum tanggal awal." / "Periode tidak dikenal." | 422 |

**Rumus server (bukan validasi, tetapi menentukan hasil):**
- Kebutuhan beli per baris = diminta − dipenuhi stok.
- Nilai beli per baris = kebutuhan beli × perkiraan harga satuan.
- `PurchaseTotal` = Σ nilai beli.

**Contoh:** 20 kursi roda @Rp 3.000.000, dengan 5 dipenuhi stok → 15 × Rp 3.000.000 = Rp 45.000.000.

**Rumus lewat pagu (`PBJ-DEC-030`):**
- Untuk setiap kategori barang di PR: kelebihan = max(0, nilai beli kategori − sisa pagu(tahun, unit, kategori, sumber dana)).
- Pagu yang tidak ada dianggap sisa 0.
- `IsOverBudget` = ada kelebihan > 0; `OverBudgetAmount` = Σ kelebihan.

**Contoh:** sisa Rp 30 juta, nilai beli Rp 45 juta → kelebihan Rp 15 juta. Ini **bukan** penolakan; PR mendapat
tanda dan kode kondisi `PBJ_OVER_BUDGET`.

### 1.1 Amendment 1.5 — isian Jumlah dan Harga Perkiraan (`PBJ-DEC-154`, 2026-12-17) · `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`)

Status: `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`). Sejak disetujui, baris `PBJ-VAL-002`, `003`, dan `004` di atas
dibaca bersama bagian ini. Perilaku server baru berubah setelah task `BE-PBJ-020` selesai (roadmap backend revisi 6).

Dasar: `PBJ-DEC-154` (approved 2026-12-17) dan kriteria penerimaan `PBJ-AC-051`. Bagian ini menggantikan batas
isian layar dari commit frontend `f4402a80b`: Jumlah paling besar 999.999,99 dengan 2 desimal, Harga paling besar
Rp 9.999.999.999, dan digit berlebih dibuang tanpa pesan. Batas itu tidak pernah tertulis di kontrak.

**Prinsip.**

1. Tidak ada batas bisnis, baik per unit maupun per jumlah. Server hanya menolak nilai yang tidak muat di kolom
   penyimpanan.
2. Desimal Jumlah mengikuti satuan barang. Satuan yang boleh pecahan ditandai `MstMeasurement.IsDecimalAllowed`.
   Jumlah paling banyak 4 desimal.
3. Harga Perkiraan dalam Rupiah penuh, tanpa sen.
4. Server tidak pernah membulatkan atau memotong angka yang diisi pengguna. Angka yang melanggar ditolak 422.
5. Data lama tidak diubah otomatis dan tidak diperbaiki lewat skrip database. Aturan diperiksa saat dokumennya
   disimpan, diajukan, atau dikoreksi lagi.

**Kapasitas kolom.** Angka diambil dari `data/data-dictionary.md` dan dicocokkan dengan model `Prc*` di backend
`14a8e3177`.

| Nilai | Kolom penyimpanan | Tipe | Nilai terbesar yang diterima |
| --- | --- | --- | --- |
| Jumlah | `PrcNeedPlanLine.Quantity`; `PrcPurchaseRequestLine.RequestedQuantity`, `StockAvailableQuantity`, `StockFulfilledQuantity`; `PrcPackagePlanLine.AllocatedQuantity` | `numeric(18,4)` | 99.999.999.999.999,9999 (14 digit bulat, 4 desimal) |
| Harga Perkiraan per satuan | `PrcNeedPlanLine.EstimatedUnitPrice`, `PrcPurchaseRequestLine.EstimatedUnitPrice` | `numeric(18,2)` | Rp 9.999.999.999.999.999 (16 digit, tanpa sen) |
| Nilai baris (Jumlah × Harga) | Tersimpan: `PrcNeedPlanLine.EstimatedTotal`, `PrcPurchaseRequestLine.PurchaseAmount`. Hanya dihitung: nilai diminta baris PR, nilai alokasi baris rencana paket | `numeric(18,2)` | Rp 9.999.999.999.999.999,99 |
| Total dokumen | `PrcNeedPlan.EstimatedTotal`; `PrcPurchaseRequest.RequestedTotal`, `PurchaseTotal`; `PrcPackagePlan.EstimatedValue` | `numeric(18,2)` | Rp 9.999.999.999.999.999,99 |

Nilai turunan lain tidak perlu diperiksa sendiri karena selalu lebih kecil atau sama dengan nilai yang sudah
diperiksa. `InPlanQuantity`, `OutOfPlanQuantity`, dan `PurchaseQuantity` tidak melebihi Jumlah diminta.
`PurchaseAmount` tidak melebihi nilai diminta baris. `OverBudgetAmount` adalah jumlah kelebihan per kategori, sehingga
tidak melebihi `PurchaseTotal`.

**Aturan baru dan yang diperluas.**

| Kode | Aturan | Berlaku pada | Kondisi ditolak | Pesan bagi pengguna | HTTP |
| --- | --- | --- | --- | --- | --- |
| `PBJ-VAL-002` (diperluas 1.5) | Jumlah positif | Seperti semula, ditambah Ajukan rencana kebutuhan (pemeriksaan ulang baris tersimpan). Rencana paket tetap memakai `PBJ-VAL-050` untuk alokasi ≤ 0. Cek stok tetap memakai `PBJ-VAL-020` (boleh 0) | Tidak berubah | Tidak berubah | 422 |
| `PBJ-VAL-003` (diperluas 1.5) | Desimal sesuai satuan | Simpan dan Ajukan PR; Simpan dan Ajukan rencana kebutuhan, termasuk versi revisi; koreksi Keuangan; Simpan dan Ajukan rencana paket (satuan barang baris rencana yang dialokasikan); catat cek stok (Jumlah tersedia dan Jumlah dipenuhi; `PBJ-DEC-155` butir b) | Jumlah pecahan untuk satuan `IsDecimalAllowed = false`. **Contoh:** 1,5 unit | "Baris {n}: satuan {satuan} tidak boleh pecahan." | 422 |
| `PBJ-VAL-004` (diperluas 1.5) | Harga tidak negatif | Seperti semula (Simpan rencana kebutuhan, koreksi Keuangan, Simpan PR), ditambah Ajukan rencana kebutuhan | Tidak berubah | Tidak berubah | 422 |
| `PBJ-VAL-013` (baru 1.5) | Jumlah paling banyak 4 desimal | Sama dengan `PBJ-VAL-003` | Jumlah punya lebih dari 4 angka di belakang koma, termasuk untuk satuan yang boleh pecahan. **Contoh:** 0,12345 kg | "Baris {n}: jumlah paling banyak 4 angka di belakang koma." | 422 |
| `PBJ-VAL-014` (baru 1.5) | Harga Perkiraan dalam Rupiah penuh | Simpan dan Ajukan PR; Simpan dan Ajukan rencana kebutuhan, termasuk versi revisi; koreksi Keuangan | Harga punya sen. **Contoh:** Rp 12.500,50 | "Baris {n}: harga perkiraan harus dalam Rupiah penuh, tanpa sen." | 422 |
| `PBJ-VAL-015` (baru 1.5) | Nilai muat di kolom penyimpanan | Semua titik pemeriksaan `PBJ-VAL-003` dan `014` | Salah satu nilai di tabel kapasitas melebihi batasnya. Urutan periksa: Jumlah, Harga, nilai baris, total dokumen | Per nilai, tabel di bawah | 422 |

**Pesan `PBJ-VAL-015` per nilai.** Satu kode dipakai untuk semua nilai kapasitas, dan pembedanya ada di pesan. Pola
ini sama dengan `PBJ-DEC-152`, yang menetapkan satu kode per sebab.

| Nilai yang melebihi | `errors.lineNo` | Pesan |
| --- | --- | --- |
| Jumlah | Nomor baris | "Baris {n}: jumlah melebihi batas yang dapat disimpan (paling besar 99.999.999.999.999,9999)." |
| Harga Perkiraan | Nomor baris | "Baris {n}: harga perkiraan melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999)." |
| Nilai baris | Nomor baris | "Baris {n}: nilai baris (jumlah × harga) melebihi batas yang dapat disimpan. Pecah menjadi beberapa baris atau dokumen." |
| Total dokumen | `null` | "Total dokumen melebihi batas yang dapat disimpan (paling besar Rp 9.999.999.999.999.999,99). Pecah menjadi beberapa dokumen." |

**Nomor baris.** `{n}` dan `errors.lineNo` memakai urutan baris yang sudah dipakai pesan lain di dokumen yang sama:

- PR memakai `LineNo`.
- Rencana kebutuhan dan rencana paket memakai urutan baris pada request, dimulai dari 1.
- Koreksi Keuangan memakai urutan baris pada rencana.
- Ajukan memakai urutan baris tersimpan.
- Cek stok memakai `LineNo` baris PR.

Galat `PBJ-VAL-002` dan `003` saat Simpan PR kini juga mengisi `errors.lineNo`. Sebelumnya hanya pesannya yang
menyebut baris.

**Pemeriksaan ulang saat Ajukan.** Ajukan PR, rencana kebutuhan, dan rencana paket memeriksa ulang baris yang
tersimpan dengan aturan `PBJ-VAL-003`, `013`, `014`, dan `015`. Hanya dengan cara ini baris lama yang melanggar
tertahan sebelum masuk persetujuan. Pembuatan versi revisi (`POST need-plans/{id}/revisions`) **tidak** memeriksa,
karena request-nya tidak membawa baris. Bila pembuatan revisi ikut menolak, penyusun tidak dapat membuka versi yang
justru dibutuhkan untuk memperbaiki baris lama. Versi revisi diperiksa saat disimpan dan diajukan.

**Koreksi Keuangan** hanya memeriksa baris yang dikirim dalam koreksi, ditambah total dokumen sesudah koreksi. Baris
lain yang tidak dikoreksi tidak ikut diperiksa.

**Contoh lengkap.** Rencana kebutuhan IGD 2027 berisi tiga baris:

| Baris | Barang dan satuan | Jumlah | Harga Perkiraan | Hasil Simpan |
| --- | --- | --- | --- | --- |
| 1 | MRI 1,5 Tesla, unit | 1 | Rp 25.000.000.000 | Diterima. Tidak ada batas per unit |
| 2 | Sarung tangan, pasang | 100.000 | Rp 2.000 | Diterima. Nilai baris Rp 200.000.000 |
| 3 | Kapas, kg | 0,125 | Rp 85.000 | Diterima. Satuan kg boleh pecahan, 3 desimal |

Bila baris 3 diubah menjadi 0,12345 kg, Simpan ditolak 422 `PBJ-VAL-013` "Baris 3: jumlah paling banyak 4 angka di
belakang koma." dengan `errors.lineNo` 3. Bila baris 1 diubah menjadi 1,5 unit, Simpan ditolak `PBJ-VAL-003`. Bila
harga baris 2 diubah menjadi Rp 2.000,50, Simpan ditolak `PBJ-VAL-014`. Tidak ada angka yang dibulatkan server.

**Catatan bagi builder.**

- **Cara memeriksa desimal.** Hitung banyaknya desimal dari nilai `decimal` yang diterima, setelah nol di belakang
  dibuang. Contoh: 0,1250 dihitung 3 desimal dan diterima. Jangan memeriksa dengan membulatkan lalu membandingkan,
  karena cara itu mudah tertukar dengan pembulatan yang justru dilarang.
- **Postgres membulatkan diam-diam.** Kolom `numeric(18,4)` menyimpan 0,12345 sebagai 0,1235 tanpa galat.
  Penolakan `PBJ-VAL-013` harus terjadi di server sebelum data disimpan.
- **Digit bulat berlebih.** Bila lewat dari pemeriksaan, database menolak dengan galat numeric overflow, yang dugaan
  kuat berakhir sebagai 500. Dugaan ini belum diuji runtime. `PBJ-VAL-015` mencegahnya.
- **Perkalian bisa meluap di C#.** Jumlah terbesar dikali Harga terbesar menghasilkan angka 30 digit. Tipe `decimal`
  hanya muat sekitar 7,9 × 10²⁸. Jadi, setelah Jumlah dan Harga lolos, periksa nilai baris lebih dulu dengan
  pembagian (Harga > batas ÷ Jumlah). Hitung perkalian hanya bila pembagian itu lolos. Setelah itu bandingkan nilai
  baris yang sudah dibulatkan 2 desimal dengan batas, karena pembulatan as-is (`MidpointRounding.AwayFromZero`) dapat
  menaikkan nilai tepat di ambang batas.
- **Nilai di luar jangkauan `decimal`** ditolak pengikatan model sebelum masuk service (as-is). Amendment ini tidak
  mengubah perilaku itu.
- **Total dokumen** dijumlahkan dari nilai baris yang sudah lolos. Penjumlahan ini aman dari luapan `decimal`.

**Data lama di dev (SELECT saja, 17 Desember 2026, `QuilvianNewDevSukma`).**

| Tabel | Baris | Baris aktif | Pecahan untuk satuan tak-pecahan (aktif) | Harga bersen (aktif) | Terbesar |
| --- | --- | --- | --- | --- | --- |
| `PrcNeedPlanLine` | 104 | 0 | 0 | 0 | Jumlah 100; Harga Rp 50.000.000 |
| `PrcPurchaseRequestLine` | 250 | 0 | 0 (termasuk isian cek stok) | 0 | Jumlah 40; Harga Rp 50.000.000 |
| `PrcPackagePlanLine` | 6 | 0 | 0 | — | Alokasi 22 |

Semua baris sudah terhapus lunak. Tidak ada baris yang melebihi kapasitas. Akibatnya, dev tidak punya data lama yang
melanggar untuk menguji `AT-PP-96`. Fixture-nya harus dibuat lewat API pada build sebelum amendment ini dibangun.

## 2. Rencana kebutuhan, rencana paket, pagu

| Kode | Aturan | Berlaku pada | Kondisi ditolak | Pesan bagi pengguna | HTTP |
| --- | --- | --- | --- | --- | --- |
| `PBJ-VAL-040` | Satu rencana aktif per unit-tahun | Buat | Sudah ada rencana unit-tahun yang belum `CANCELLED`/`REJECTED` | "Unit {unit} sudah memiliki rencana {tahun}. Buka rencana itu atau buat revisi." | 409 |
| `PBJ-VAL-041` | Satu revisi berjalan | Buat revisi | Ada versi lain `DRAFT`/`PENDING_APPROVAL`/`RETURNED` | "Masih ada revisi yang belum selesai." | 409 |
| `PBJ-VAL-042` | Revisi tidak di bawah pemakaian | Ajukan revisi | Kuantitas baris < kuantitas yang dipakai PR aktif, atau < yang dialokasikan ke rencana paket aktif | "Baris {barang}: sudah dipakai {terpakai} {satuan}, tidak bisa diturunkan ke {baru}." | 422 |
| `PBJ-VAL-043` | Tahun anggaran wajar | Buat | Tahun < tahun berjalan − 1 atau > tahun berjalan + 2 | "Tahun rencana harus antara {min} dan {maks}." | 422 |
| `PBJ-VAL-044` | Barang unik per rencana | Simpan | Barang yang sama muncul dua kali | "Barang {kode} sudah ada di rencana ini. Gabungkan jumlahnya." | 422 |
| `PBJ-VAL-045` (1.3) | Unit rencana = unit HR utama pemohon (`PBJ-DEC-098`) | Ajukan rencana | Departemen rencana berbeda dari departemen utama pemohon pada data kepegawaian. **Contoh:** Rina unit utama IGD mengajukan rencana Rawat Inap | "Unit rencana ({unit}) berbeda dengan unit utama Anda di data kepegawaian. Ajukan dari akun yang unit utamanya {unit} agar persetujuan masuk ke Kepala Departemen yang benar." | 422 |
| `PBJ-VAL-046` (1.3) | Koreksi hanya di tahap Keuangan oleh penyetuju ditugaskan (`PBJ-DEC-099`) | Koreksi Keuangan | Langkah berjalan bukan `PBJ-RKB-02` (409), atau pengguna tidak memegang tugas terbuka di langkah itu (403) | "Koreksi Keuangan hanya dapat dilakukan saat rencana berada di tahap Review Keuangan." / "Anda bukan penyetuju Keuangan yang ditugaskan pada rencana ini." | 409 / 403 |
| `PBJ-VAL-047` (1.3) | Alasan koreksi wajib per baris | Koreksi Keuangan | `reason` kosong | "Alasan koreksi baris {n} wajib diisi." | 422 |
| `PBJ-VAL-048` (1.3) | Koreksi harus mengubah nilai | Koreksi Keuangan | Kuantitas dan harga satuan sama dengan nilai sekarang | "Baris {n} tidak berubah. Hapus baris itu dari koreksi." | 422 |
| `PBJ-VAL-049` (1.3) | Pengusul tidak mengoreksi rencananya sendiri | Koreksi Keuangan | Pengguna = pemohon instance `Wfl` | "Anda tidak dapat mengoreksi rencana yang Anda ajukan sendiri." | 403 |
| `PBJ-VAL-050` | Alokasi tidak melebihi rencana | Simpan, Ajukan rencana paket | Σ alokasi untuk satu baris rencana (semua rencana paket aktif) > kuantitas baris. **Contoh:** baris 10, paket A 6, paket B 5 | "Alokasi {barang} unit {unit} melebihi rencana ({rencana}), sudah dialokasikan {terpakai}." | 422 |
| `PBJ-VAL-051` | Satu jenis per rencana paket | Simpan | Baris dengan jenis pengadaan berbeda dari kepala paket | "Semua baris paket harus berjenis {jenis}." | 422 |
| `PBJ-VAL-060` | Pagu unik per kunci | Buat | Sudah ada pagu aktif untuk tahun × unit × kategori × sumber dana yang sama | "Pagu untuk kombinasi ini sudah ada. Buat revisi." | 409 |
| `PBJ-VAL-061` | Nilai pagu positif | Simpan | ≤ 0 | "Nilai pagu harus lebih dari 0." | 422 |
| `PBJ-VAL-062` | Revisi pagu ≥ komitmen | Ajukan revisi | Nilai baru < komitmen aktif | "Pagu tidak boleh lebih kecil dari komitmen yang sudah berjalan ({komitmen})." | 422 |

## 3. Katalog dan lampiran

| Kode | Aturan | Kondisi ditolak | Pesan bagi pengguna | HTTP |
| --- | --- | --- | --- | --- |
| `PBJ-VAL-070` | Nama barang unik per jenis-kategori-satuan | Kombinasi nama (tanpa beda huruf besar/kecil), jenis, kategori, dan satuan sudah ada | "Barang serupa sudah ada: {kode} {nama}." | 409 |
| `PBJ-VAL-071` | Master terpakai tidak dihapus (barang/jasa, kategori, sumber dana) | Hapus master yang dirujuk dokumen | "Barang/jasa sudah dipakai pada permintaan pengadaan. Nonaktifkan saja agar tidak dipakai lagi." (nama dokumen pemakai disebut) | 400, `errors.code` `PBJ-VAL-071` (1.1, `PBJ-DEC-041`; standar endpoint master data) |
| `PBJ-VAL-072` | Rujukan obat sesuai jenis | `DrugId` diisi untuk jenis `SERVICE` | "Rujukan obat hanya untuk barang, bukan jasa." | 422 |
| `PBJ-VAL-080` | Ekstensi diizinkan | Ekstensi di luar daftar | "Jenis berkas tidak diizinkan. Gunakan PDF, JPG, PNG, DOCX, atau XLSX." | 422 |
| `PBJ-VAL-081` | Isi sesuai ekstensi | Tanda tangan berkas tidak cocok. **Contoh:** `penawaran.pdf` yang isinya HTML | "Isi berkas tidak sesuai dengan jenisnya." | 422 |
| `PBJ-VAL-082` | Ukuran | > batas (bawaan 10 MB) | "Ukuran berkas maksimal {batas} MB." | 422 |
| `PBJ-VAL-083` | Lampiran hanya pada dokumen yang masih bisa diubah | Unggah saat dokumen final | "Dokumen sudah final; lampiran tidak dapat ditambah." | 409 |
| `PBJ-VAL-084` (1.4) | Hanya pengguna berhak ubah yang mengubah lampiran (`PBJ-DEC-152` a) | Unggah, ganti versi, atau tarik lampiran pada dokumen yang masih dalam jendela unggah oleh pengguna yang dapat membaca tetapi tidak berhak mengubahnya. **Contoh:** rekan satu unit mengunggah ke PR draf milik orang lain | "Anda tidak berhak mengubah lampiran dokumen ini." | 403, `errors.code` `PBJ-VAL-084` |

### 3.1 Amendment 1.4 — sebab penolakan ubah lampiran (`PBJ-DEC-152`, 2026-12-14) · `approved` (Pengguna sesi, 2026-12-15)

Status: `approved` (Pengguna sesi, 2026-12-15; jawaban "lanjutkan" atas pertanyaan approval 2026-12-15). Sejak disetujui, baris `PBJ-VAL-083` di atas dibaca bersama
bagian ini. Bunyi pesan lama "… tidak dapat ditambah." pada baris itu sudah lama berbeda dari pesan server "… tidak
dapat diubah."; pesan server yang berlaku.

**Aturan.** Penolakan unggah, ganti versi, dan tarik lampiran `Common` dibedakan menurut sebab. Sebab ditentukan
penyedia akses jenis dokumen (`02-backend-architecture.md` amendment 14 Desember 2026):

| Sebab | Kapan | HTTP | `errors.code` | Pesan |
| --- | --- | --- | --- | --- |
| Dokumen sudah diputuskan | Isi dokumen sudah dikunci keputusan: disetujui, ditolak, dibatalkan, selesai, digantikan | 409 | `PBJ-VAL-083` | "Dokumen sudah final; lampiran tidak dapat diubah." (sama untuk semua jenis dokumen) |
| Dokumen sedang diproses, atau jenisnya tidak menerima lampiran | Dokumen belum diputuskan tetapi berada di luar jendela unggah | 409 | `PBJ-VAL-083` | Pesan per jenis dokumen, tabel di bawah |
| Pengguna tidak berhak mengubah | Dokumen di dalam jendela unggah; pengguna dapat membaca tetapi bukan pemegang hak ubahnya | 403 | `PBJ-VAL-084` | "Anda tidak berhak mengubah lampiran dokumen ini." |
| Lampiran bukan versi berlaku (ganti versi) | Tidak berubah | 409 | `PBJ-VAL-083` | "Lampiran yang akan diganti bukan versi yang berlaku." |
| Lampiran sudah tidak berlaku (tarik) | Tidak berubah | 409 | `PBJ-VAL-083` | "Lampiran ini sudah tidak berlaku." |
| Dokumen tidak ada atau di luar cakupan baca | Tidak berubah | 404 | — | "Dokumen tidak ditemukan atau bukan milik unit Anda." |

**Dua sebab sekaligus (`PBJ-ASM-010`, approved 2026-12-15 bersama 1.4).** Bila dokumen sudah diputuskan atau
sedang diproses dan pengguna juga tidak berhak mengubah, jawabannya 409 `PBJ-VAL-083` dengan pesan sebab keadaan.
**Contoh:** pemeriksa tanpa `ProcurementContract : Update` mengunggah ke SPK yang menunggu persetujuan → 409 dengan pesan
arsip kontrak, bukan 403 `PBJ-VAL-084`.

**Pesan 409 `PBJ-VAL-083` per jenis dokumen (sebab "sedang diproses").** Pesan disusun untuk pemilik setiap jenis
dokumen dan disahkan bersama amendment ini. Keadaan diambil dari tabel sebab di `02-backend-architecture.md`.

| Jenis dokumen | Sub-modul pemilik | Keadaan | Pesan |
| --- | --- | --- | --- |
| `PBJ_PR` | `perencanaan-permintaan` | `SUBMITTED`, `PENDING_APPROVAL` | "Pengajuan sedang diproses; lampiran hanya dapat diubah saat pengajuan Draf atau Dikembalikan." |
| `PBJ_NEED_PLAN` | `perencanaan-permintaan` | `PENDING_APPROVAL` | "Rencana kebutuhan sedang menunggu persetujuan; lampiran hanya dapat diubah saat rencana Draf atau Dikembalikan." |
| `PBJ_PACKAGE_PLAN` | `perencanaan-permintaan` | `PENDING_APPROVAL` | "Rencana paket sedang menunggu persetujuan; lampiran hanya dapat diubah saat rencana paket Draf atau Dikembalikan." |
| `PBJ_BUDGET` | `perencanaan-permintaan` | `PENDING_APPROVAL` | "Pagu sedang menunggu persetujuan; lampiran hanya dapat diubah saat pagu Draf atau Dikembalikan." |
| `PBJ_PACKAGE` | `pemilihan-penyedia` | `PREPARATION_PENDING_APPROVAL` sampai `AWARD_PENDING_APPROVAL` | "Dokumen persiapan paket hanya dapat diubah saat paket Draf atau Dikembalikan." |
| `PBJ_RFQ` | `pemilihan-penyedia` | Paket di luar tahap RFQ/evaluasi dan belum diputuskan | "Lampiran RFQ hanya dapat diubah selama paket berada di tahap RFQ atau evaluasi." |
| `PBJ_PACKAGE_AWARD` | `pemilihan-penyedia` | Selalu | "Penetapan pemenang tidak menerima lampiran." |
| `PBJ_VENDOR_STATUS` | `manajemen-vendor` | `PENDING_APPROVAL` | "Pengajuan perubahan status vendor sedang menunggu persetujuan; lampiran hanya dapat diubah saat pengajuan Draf atau Dikembalikan." |
| `PBJ_CONTRACT` | `kontrak-pelaksanaan` | `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL` | "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif." (`PBJ-DEC-152`) |
| `PBJ_CONTRACT_ADDENDUM` | `kontrak-pelaksanaan` | Addendum `PENDING_APPROVAL`, atau kontrak menunggu persetujuan penyelesaian/pemutusan | "Lampiran addendum hanya dapat diubah saat addendum Draf atau Dikembalikan dan kontraknya Aktif." |
| `PBJ_BAST` | `kontrak-pelaksanaan` | Selalu | "BAST tidak menerima lampiran. Unggah berkas BAST bertanda tangan ke pemeriksaannya." |
| `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION` | `kontrak-pelaksanaan` | Selalu | "Dokumen ini tidak menerima lampiran." |

`PBJ_VENDOR_DOCUMENT`, `PBJ_VENDOR_EVALUATION`, `PBJ_INSPECTION`, dan `PBJ_NCR` tidak punya keadaan "sedang diproses":
di luar jendela berarti sudah diputuskan. Pemeriksaan `CANCELLED` termasuk "sudah diputuskan" (catatan 3 di
`02-backend-architecture.md`).

**Contoh lengkap satu PR:** Rina (pengusul) menyimpan PR draf. Budi, rekan satu unit, mencoba mengunggah → 403
`PBJ-VAL-084`. Rina mengajukan PR; Rina mengunggah → 409 `PBJ-VAL-083` "Pengajuan sedang diproses; …". PR disetujui;
Rina mengunggah → 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah.". Pengguna unit lain
mengunggah kapan pun → 404.
