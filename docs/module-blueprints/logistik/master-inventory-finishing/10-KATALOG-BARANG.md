# 10 — Katalog Barang: Obat, Barang Medis, Barang Umum

**Sumber kebutuhan:** enam task ClickUp di list "Master Barang & Gudang" (folder Logistik & Manajemen Persediaan): Gudang & Lokasi, Master Data, Katalog Barang - Form Input Obat, Input Barang Medis, Input Barang Umum, dan Halaman Utama.
**Tanggal:** 2026-12-03. Pengembangan ini melanjutkan FIN-01..24 atas keputusan user.

## 1. Keputusan yang dipakai

| No. | Pertanyaan | Keputusan |
| --- | --- | --- |
| 1 | Task meminta tabel kategori obat diganti nama menjadi `LogisticCategory`. | **Tidak di-rename.** Ditambah master `MstCategoryType` dan kolom `MstDrugCategory.CategoryTypeId`. Di layar dinamai "Kategori Logistik". Alasannya, `MstDrugCategory` dipakai 39 berkas backend, dan rename tabel termasuk migrasi legacy. |
| 2 | Barang medis dan barang umum disimpan di mana? | Di tabel **`MstDrug` yang sama**, dibedakan lewat kategori, sehingga saldo, penerimaan, opname, dan permintaan langsung bisa dipakai. |
| 4 | Nomor batch, tanggal kadaluarsa, dan serial number: di master barang atau di stok? | **Di penerimaan/stok, bukan di master** (diputuskan 2026-12-03 mengikuti praktik rumah sakit Indonesia). Satu barang datang dalam banyak batch, dan tiap batch punya tanggal kedaluwarsa sendiri. Standar pelayanan kefarmasian rumah sakit (Permenkes 72/2016) mencatat nomor batch dan kedaluwarsa di kartu stok per penerimaan, lalu mengeluarkan barang dengan FEFO. Serial number melekat pada tiap unit fisik. Batch dan kadaluarsa sudah dicatat di `PhmDrugBatch`. Master cukup menyimpan sifat barang: `IsBatchTracked` ("Dilacak per Batch", untuk barang medis) dan `IsExpiryDateTracked` ("Memiliki Kadaluarsa", untuk barang medis/umum). **Obat selalu dilacak per batch dan kadaluarsa.** |
| 3 | 26 parameter yang "tidak digunakan" di form obat. | **Disembunyikan dari form saja.** Kolom database tetap ada dan nilainya tetap ikut terkirim apa adanya, sehingga resep, billing, dan stok yang masih membacanya tidak rusak. |

## 2. Alur pengguna

```
Master Persediaan
 ├─ Filter "Jenis Barang": Obat (default) | Barang Medis | Barang Umum
 │     └─ Filter "Kategori Logistik" hanya menampilkan kategori jenis itu
 ├─ + Tambah Obat           → form obat (tanpa 26 isian lama)
 ├─ + Tambah Barang Medis   → /drug/create?type=medical
 ├─ + Tambah Barang Umum    → /drug/create?type=general
 └─ Detail barang → Ubah Data | Nonaktifkan/Aktifkan | Hapus
```

Saat diubah, form mengikuti jenis barang dari `categoryTypeCode` di respons detail. Kategori lama yang belum punya tipe dianggap Obat.

## 3. Isian per jenis barang

| Isian | Obat | Medis | Umum | Kolom |
| --- | :-: | :-: | :-: | --- |
| Kelayakan Peracikan (Diizinkan/Tidak Diizinkan/Bersyarat/Belum Diverifikasi) | ✓ | | | `CompoundingEligibility` (sinkron ke `IsCompoundIngredientAllowed`: Diizinkan dan Bersyarat = ya) |
| Penggunaan Obat (Single-Dose/Multiple-Dose) + Ketentuan Pemakaian Berulang | ✓ | | | `UsageType`, `RepeatedUseProvision` |
| Resiko Obat pada Kehamilan (A/B/C/D/X/N) | ✓ | | | `PregnancyCategory` (kolom lama, isinya kini kode) |
| Merk, Produsen, Satuan Dasar | ✓ | ✓ | ✓ | `BrandName`, `ManufacturerId`, `BaseUnitMeasurementId` |
| Spesifikasi, Ukuran | | ✓ | ✓ | `ItemSpecification`, `ItemSize` |
| Status Sterilisasi, Jenis Penggunaan (+ Maksimal Penggunaan) | | ✓ | | `SterilityStatus`, `ReuseType`, `MaxUsageCount` |
| Dilacak per Batch (Ya/Tidak) | (selalu ya) | ✓ | | `IsBatchTracked` (kolom lama) |
| Memiliki Kadaluarsa (Ya/Tidak) | (selalu ya) | ✓ | ✓ | `IsExpiryDateTracked` (kolom lama) |
| Ketentuan Penyimpanan, Keterangan Tambahan | ✓ | ✓ | ✓ | `StorageInstruction`, `Description` |

Aturan backend (`DrugItemProfile`):
- Nilai pilihan di luar daftar ditolak (400).
- `REUSABLE` wajib punya `MaxUsageCount` ≥ 1.
- Kategori obat: `IsBatchTracked` dan `IsExpiryDateTracked` dipaksa `true`.
- Isian bersyarat dikosongkan bila syaratnya tidak terpenuhi.
- Satuan dispense dan satuan dosis default yang kosong diisi Satuan Dasar.
- Satuan "untuk obat" (`IsForDrug`) hanya diwajibkan untuk kategori obat.
- **Barang medis/umum selalu disimpan `IsPrescribable = false` dan `IsNeedPrescription = false`.** Akibatnya barang itu tidak muncul di pencarian obat resep (`prescribing-drugs`), item resep, racikan, workspace, dan template, karena semua jalur itu menyaring `IsPrescribable`.
- `GET drugs/options` (dipakai permintaan unit, opname, stok, retur, pemakaian, dan laporan logistik) tetap memuat barang medis/umum: saringan `isPrescribable=true` hanya diterapkan pada kategori obat. Untuk membatasi ke obat saja, kirim `categoryTypeCode=DRUG`.
- Pencarian daftar mencakup juga spesifikasi.

Aturan stok (`DrugStockService.EnsureBatchAsync`, dipakai pencatatan saldo awal):
- Obat (kategori tanpa tipe atau DRUG): nomor batch dan tanggal kedaluwarsa **selalu wajib**, sama seperti sebelumnya.
- Barang medis/umum: kedaluwarsa wajib bila `IsExpiryDateTracked`, dan nomor batch wajib bila `IsBatchTracked`.
- Tanpa nomor batch: batch dicatat sebagai `NON-BATCH`, atau `NON-BATCH-yyyyMMdd` bila ada tanggal kedaluwarsa. Dengan begitu FEFO tetap berjalan dan penerimaan dengan kedaluwarsa berbeda tidak dianggap konflik.
- `GET drugs/options` memuat `categoryTypeCode`, `requiresBatchNumber`, dan `requiresExpiryDate`. Form saldo awal memakainya untuk menentukan isian wajib.

Aturan frontend:
- Satuan Dasar wajib di ketiga form.
- Label tabel, kartu ringkasan, placeholder pencarian, deskripsi detail, dan notifikasi mengikuti jenis barang.

## 4. API (perubahan)

| Method | Endpoint | Perubahan |
| --- | --- | --- |
| GET/POST/PUT/PATCH | `/api/v1/health-services/master-data/category-types[/{id}][/status]`, `/options` | **Baru.** Izin `CategoryType:Read/Create/Update`. |
| GET | `/drug-categories`, `/drug-categories/options` | Parameter baru `categoryTypeId`, `categoryTypeCode`. Respons memuat `categoryTypeId/Code/Name`. |
| POST/PUT | `/drug-categories` | Body opsional `categoryTypeId`, yang harus berupa tipe aktif. |
| GET | `/drugs`, `/drugs/summary` | Parameter baru `categoryTypeCode` (DRUG/MEDICAL/GENERAL). |
| GET | `/drugs/{id}` | Respons memuat `categoryTypeCode` dan seluruh field profil. |
| POST/PUT | `/drugs` | Body memuat field profil (semua opsional). Barang medis/umum dipaksa tidak dapat diresepkan. |
| GET | `/drugs/options` | Parameter baru `categoryTypeCode`. `isPrescribable=true` (default) kini tidak menyembunyikan barang medis/umum. |

## 5. Skema (tambahan, additive)

- Tabel baru `MstCategoryType` dengan index unik kode bersaring `IsDelete = false` dan index (`IsActive`, nama).
- `MstDrugCategory.CategoryTypeId uuid NULL`, ditambah FK Restrict ke `MstCategoryType` dan index.
- `MstDrug` mendapat 8 kolom nullable: `CompoundingEligibility`, `UsageType`, `RepeatedUseProvision`, `ItemSpecification`, `ItemSize`, `SterilityStatus`, `ReuseType`, `MaxUsageCount`.
- Catatan DB lokal `QuilvianNewDevIkbalFr`: kolom `BatchNumber`, `SerialNumber`, `HasExpiryDate`, dan `ExpiryDate` sempat ditambahkan sebelum keputusan nomor 4. Kolom itu sudah dihapus dari DB lokal pada 2026-12-03 (tidak ada baris aktif yang berisi data).

Seeder `CategoryTypeSeeder` (aktif bila `Seeders:RunCategoryTypeSeed=true`) mengisi 3 tipe dan 16 kategori, yaitu 4 medis dan 12 umum. Seeder ini idempoten dan tidak menimpa data yang sudah ada.

## 6. Bukti

| Bukti | Hasil |
| --- | --- |
| Build backend (`SkipMigrationMetadata=true`) | Berhasil |
| QBE Strict (Integration..`Ikbal`) | PASS, 0 pelanggaran |
| Uji backend terisolasi (`KatalogBarangTests`, `KatalogBarangStockTests`, dan `PermissionMatrixTests`) | 310/310 lulus |
| Uji logistik terisolasi (permintaan stok, laporan, opname) setelah perubahan `DrugStockService` | 172/172 lulus |
| Uji unit frontend `katalog-barang.test.mjs` | 11/11 lulus. Seluruh suite: 254 gagal dari 5985, dibanding 255 gagal dari 5975 tanpa perubahan ini. Kegagalan ada di modul lain. |
| Migrasi lokal `QuilvianNewDevIkbalFr` | Berhasil. Jumlah data lama tidak berubah. |
| Uji API manual (tambah, detail, filter, ringkasan, nonaktif, validasi) | Lulus. Data uji sudah di-soft-delete. |
| Uji tampilan (Playwright lokal) | Daftar, filter Medis, form Obat/Medis/Umum, dan isian bersyarat lulus, tanpa error halaman. |
| Uji alur lewat browser | Tambah Barang Medis → filter → detail → ubah → nonaktifkan, serta tambah Obat dengan profil baru: lulus, dan data tersimpan sudah dicek lewat API. Satu langkah (detail setelah ubah) sesekali gagal saat semua uji dijalankan berurutan dan belum bisa direproduksi; lihat §7. |
| Barang medis/umum di pencarian resep | `isPrescribable = false` tersimpan; `drugs/options` tetap memuatnya untuk logistik, dan `categoryTypeCode=DRUG` menyaringnya. |

## 7. Terbuka

1. ~~Batch dan tanggal kadaluarsa di master barang~~. Sudah diputuskan: dicatat di penerimaan/stok (keputusan nomor 4).
2. ~~Satuan non-obat untuk barang umum belum diuji~~. Sekarang dikunci uji `Satuan_bukan_untuk_obat_boleh_untuk_barang_umum_tetapi_ditolak_untuk_obat`.
3. ~~Halaman Tipe Kategori~~. Sekarang sudah tersedia di Master Data > Farmasi > Tipe Kategori (`/health-services/master-data/category-types`) dengan izin `CategoryType:Read`.
4. **Uji alur sesekali gagal di langkah "detail setelah ubah".** Ukuran yang baru disimpan tidak tampil dalam 30 detik. Yang sudah diperiksa: respons detail tanpa header cache, ID mentah di URL dikenali, dan state detail dibersihkan sebelum dimuat ulang. Hasilnya 2 dari 3 run gagal pada satu putaran, lalu 3 dari 3 dan 9 dari 9 run lulus. Penyebabnya belum ditemukan.
5. **Sebelum dipakai di lingkungan lain:** beri izin `CategoryType` (Read/Create/Update) ke peran selain SuperAdmin di Akses Role, lalu jalankan seeder sekali (`Seeders:RunCategoryTypeSeed=true`).
6. **Temuan untuk tim Finance (di luar lingkup).** Penerimaan barang dari pembelian (`FinanceGoodsReceiptService`) menyimpan nomor batch dan kedaluwarsa sebagai isian opsional untuk semua barang, termasuk obat, dan tidak membaca `IsBatchTracked`/`IsExpiryDateTracked`. Agar keputusan nomor 4 berlaku penuh, penerimaan pembelian perlu menegakkan aturan yang sama dengan `EnsureBatchAsync`.

## 8. Keputusan 5 (2026-12-04): tabel Obat, Barang Medis, dan Barang Umum dipisah

Analis meminta data obat dan barang medis tidak lagi berada di satu tabel. Keputusan 2 ("satu tabel `MstDrug`") **dicabut** untuk master:

| Jenis | Tabel | Endpoint | Kode otomatis |
|---|---|---|---|
| Obat | `MstDrug` | `/api/v1/health-services/master-data/drugs` | `DRG-RSMMC00001` |
| Barang Medis | `MstMedicalItem` | `/api/v1/health-services/master-data/medical-items` | `BMD-RSMMC00001` |
| Barang Umum | `MstGeneralItem` | `/api/v1/health-services/master-data/general-items` | `BUM-RSMMC00001` |

- Kategori tetap satu master (`MstDrugCategory` + Tipe Kategori). Barang medis hanya menerima kategori bertipe MEDICAL, barang umum hanya GENERAL, dan master obat kini **menolak** kategori MEDICAL/GENERAL.
- Endpoint barang: daftar (`search`, `itemCategoryId`, `isActive`, paginasi), `summary`, `options`, detail, tambah, ubah, `PATCH {id}/status`. Izin: `MedicalItem` dan `GeneralItem` (Read/Create/Update).
- Isian Barang Medis: nama, kategori, satuan dasar, merk, produsen, spesifikasi, ukuran, **Nomor Izin Edar** (baru), status sterilisasi, jenis penggunaan, maksimal penggunaan (hanya REUSABLE), dilacak per batch, memiliki kedaluwarsa, ketentuan penyimpanan, keterangan, status aktif. Barang Umum sama tanpa isian khusus medis.
- Halaman Master Persediaan tetap satu. Pilihan **Jenis Barang** (Obat / Barang Medis / Barang Umum) menentukan endpoint yang dipanggil.
- **Tahap 1 hanya master.** Alur stok (saldo awal, batch, permintaan unit, mutasi, opname, laporan) masih menunjuk `MstDrug.Id`; dukungan barang medis/umum di alur stok menjadi tahap 2.
- Data lama: di DB lokal seluruh barang medis/umum di `MstDrug` adalah data uji yang sudah dihapus (soft delete), jadi tidak ada data yang perlu dipindah. Lingkungan lain wajib dicek dulu dengan query per tipe kategori sebelum migrasi.
- Bukti: uji backend `LogisticItemTests` (7) + Katalog 317/317 lulus; uji frontend `logistic-item-adapter.test.mjs` (5) + 45/45 lulus.

## 9. Keputusan 6 (2026-12-04): kategori barang medis dan umum punya master sendiri

Mengikuti pemisahan tabel barang, kategori juga dipisah dari Kategori Obat (`MstDrugCategory`):

| Master | Tabel | Endpoint | Menu |
|---|---|---|---|
| Kategori Barang Medis | `MstMedicalItemCategory` | `/api/v1/health-services/master-data/medical-item-categories` | Farmasi & Persediaan → Kategori Barang Medis |
| Kategori Barang Umum | `MstGeneralItemCategory` | `/api/v1/health-services/master-data/general-item-categories` | Farmasi & Persediaan → Kategori Barang Umum |

- Isian: kode (unik, huruf besar), nama, keterangan, status aktif. Tidak ada hapus. Izin `MedicalItemCategory` / `GeneralItemCategory`.
- `MstMedicalItem.ItemCategoryId` → `MstMedicalItemCategory`; `MstGeneralItem.ItemCategoryId` → `MstGeneralItemCategory`. Barang medis menolak kategori umum dan sebaliknya.
- Seeder `CategoryTypeSeeder` kini mengisi 4 kategori medis dan 12 kategori umum ke tabel baru; Kategori Obat tidak lagi diisi kategori logistik.
- Migrasi lokal (`C:/tmp/ddlgen/item-categories.sql`): 2 tabel + 4 index, salin 16 kategori `LGC-*`, pindahkan rujukan barang berdasarkan kode, ganti 2 FK, nonaktifkan 16 kategori `LGC-*` di Kategori Obat. Lingkungan lain wajib menjalankan langkah yang sama setelah migrasi Keputusan 5.
- Bukti: backend 318/318 (termasuk uji kode kembar per master); E2E halaman kategori + pilihan kategori di form Barang Medis lulus.
