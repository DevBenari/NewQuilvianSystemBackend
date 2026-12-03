# 10 — Katalog Barang: Obat, Barang Medis, Barang Umum

**Sumber kebutuhan:** enam task ClickUp di list "Master Barang & Gudang" (folder Logistik & Manajemen Persediaan): Gudang & Lokasi, Master Data, Katalog Barang - Form Input Obat, Input Barang Medis, Input Barang Umum, dan Halaman Utama.
**Tanggal:** 2026-12-03. Pengembangan ini melanjutkan FIN-01..24 atas keputusan user.

## 1. Keputusan yang dipakai

| No. | Pertanyaan | Keputusan |
| --- | --- | --- |
| 1 | Task meminta tabel kategori obat diganti nama menjadi `LogisticCategory`. | **Tidak di-rename.** Ditambah master `MstCategoryType` dan kolom `MstDrugCategory.CategoryTypeId`. Di layar dinamai "Kategori Logistik". Alasannya, `MstDrugCategory` dipakai 39 berkas backend, dan rename tabel termasuk migrasi legacy. |
| 2 | Barang medis dan barang umum disimpan di mana? | Di tabel **`MstDrug` yang sama**, dibedakan lewat kategori, sehingga saldo, penerimaan, opname, dan permintaan langsung bisa dipakai. |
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
| Batch | | ✓ | | `BatchNumber` |
| Serial Number, Memiliki Kadaluarsa (+ Tanggal) | | ✓ | ✓ | `SerialNumber`, `HasExpiryDate`, `ExpiryDate` |
| Ketentuan Penyimpanan, Keterangan Tambahan | ✓ | ✓ | ✓ | `StorageInstruction`, `Description` |

Aturan backend (`DrugItemProfile`):
- Nilai pilihan di luar daftar ditolak (400).
- `REUSABLE` wajib punya `MaxUsageCount` ≥ 1.
- `HasExpiryDate = true` wajib punya tanggal kadaluarsa.
- Isian bersyarat dikosongkan bila syaratnya tidak terpenuhi.
- Satuan dispense dan satuan dosis default yang kosong diisi Satuan Dasar.
- Satuan "untuk obat" (`IsForDrug`) hanya diwajibkan untuk kategori obat.

## 4. API (perubahan)

| Method | Endpoint | Perubahan |
| --- | --- | --- |
| GET/POST/PUT/PATCH | `/api/v1/health-services/master-data/category-types[/{id}][/status]`, `/options` | **Baru.** Izin `CategoryType:Read/Create/Update`. |
| GET | `/drug-categories`, `/drug-categories/options` | Parameter baru `categoryTypeId`, `categoryTypeCode`. Respons memuat `categoryTypeId/Code/Name`. |
| POST/PUT | `/drug-categories` | Body opsional `categoryTypeId`, yang harus berupa tipe aktif. |
| GET | `/drugs`, `/drugs/summary` | Parameter baru `categoryTypeCode` (DRUG/MEDICAL/GENERAL). |
| GET | `/drugs/{id}` | Respons memuat `categoryTypeCode` dan seluruh field profil. |
| POST/PUT | `/drugs` | Body memuat field profil (semua opsional). |

## 5. Skema (tambahan, additive)

- Tabel baru `MstCategoryType` dengan index unik kode bersaring `IsDelete = false` dan index (`IsActive`, nama).
- `MstDrugCategory.CategoryTypeId uuid NULL`, ditambah FK Restrict ke `MstCategoryType` dan index.
- `MstDrug` mendapat 12 kolom nullable: `CompoundingEligibility`, `UsageType`, `RepeatedUseProvision`, `ItemSpecification`, `ItemSize`, `SterilityStatus`, `ReuseType`, `MaxUsageCount`, `BatchNumber`, `SerialNumber`, `HasExpiryDate`, `ExpiryDate`.

Seeder `CategoryTypeSeeder` (aktif bila `Seeders:RunCategoryTypeSeed=true`) mengisi 3 tipe dan 16 kategori, yaitu 4 medis dan 12 umum. Seeder ini idempoten dan tidak menimpa data yang sudah ada.

## 6. Bukti

| Bukti | Hasil |
| --- | --- |
| Build backend (`SkipMigrationMetadata=true`) | Berhasil |
| QBE Strict (Integration..`Ikbal`) | PASS, 0 pelanggaran |
| Uji backend terisolasi (`KatalogBarangTests` dan `PermissionMatrixTests`) | 306/306 lulus |
| Uji unit frontend `katalog-barang.test.mjs` | 11/11 lulus. Seluruh suite: 254 gagal dari 5985, dibanding 255 gagal dari 5975 tanpa perubahan ini. Kegagalan ada di modul lain. |
| Migrasi lokal `QuilvianNewDevIkbalFr` | Berhasil. Jumlah data lama tidak berubah. |
| Uji API manual (tambah, detail, filter, ringkasan, nonaktif, validasi) | Lulus. Data uji sudah di-soft-delete. |
| Uji tampilan (Playwright lokal) | Daftar, filter Medis, form Obat/Medis/Umum, dan isian bersyarat lulus, tanpa error halaman. |

## 7. Terbuka

1. **Batch dan tanggal kadaluarsa di master barang.** Task Input Barang Medis/Umum memintanya di master, sedangkan task Form Input Obat menyatakan batch dan kadaluarsa seharusnya di data stok. Ini menunggu konfirmasi pemilik task.
2. ~~Satuan non-obat untuk barang umum belum diuji~~. Sekarang dikunci uji `Satuan_bukan_untuk_obat_boleh_untuk_barang_umum_tetapi_ditolak_untuk_obat`.
3. ~~Halaman Tipe Kategori~~. Sekarang sudah tersedia di Master Data > Farmasi > Tipe Kategori (`/health-services/master-data/category-types`) dengan izin `CategoryType:Read`.
