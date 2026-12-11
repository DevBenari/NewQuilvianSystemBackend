# 07 — Rencana Migrasi, Deployment, dan Rollback

**Status:** rencana tertulis saja. Tidak ada file migration yang dibuat dan tidak ada migrasi yang dijalankan. `dotnet ef` tidak dapat dijalankan di PC pengembang; migration dibuat pihak berwenang. Seluruh tahapan di bawah adalah rencana, **bukan** perintah eksekusi pada pekerjaan ini.

## Peringatan utama: rilis terkoordinasi wajib

Dua kelompok kolom baru dipetakan pada **entity existing yang dipakai luas**:

| Entity | Berkas yang merujuk (source aktual) | Modul |
| --- | --- | --- |
| `MstDrugStorageLocation` (+ `InventoryLocationType`) | 40 berkas | PharmacyManagement 18, MasterData 10, uji Farmasi 7, Repositories 2, OperatingRoom 2, Optical 1 |
| `MstDrug` (+ `ManufacturerId`, `DosageFormId`) | 83 berkas | PharmacyManagement 30, MasterData 22, Repositories 7, uji 6, Optical 6, Clinical 4, OperatingRoom 3, Procurement 2, Hemodialysis 2, Billing 1 |

EF Core memilih semua kolom yang dipetakan. **Bila aplikasi baru berjalan sebelum kolom ini ada, setiap query lokasi dan obat gagal** (PostgreSQL `42703`). Karena itu skema dan aplikasi wajib dirilis bersamaan, dan PR backend ini **tidak boleh di-deploy tanpa migrasinya**.

Tabel penghubung resep (`PhmPrescriptionCompoundInstruction`) **tidak** menambah kolom pada tabel resep, dan dibaca terpisah dengan penjaga schema: sebelum tabel ada, layar resep tetap terbuka dengan `isStructuredInstructionAvailable = false`. Penyimpanan racikan yang **mengirim** `compoundingInstructions` akan gagal (transaksi dibatalkan utuh) sebelum tabel ada — frontend tidak mengirimnya bila backend melaporkan tabel belum tersedia.

## Inventaris objek skema final (dihitung dari source aktual)

### Struktur yang **belum ada** di database (snapshot migrasi belum memuatnya)

| Jenis | Objek | Jumlah |
| --- | --- | --- |
| Tabel baru | `MstGeneric`, `MstManufacturer`, `MstDosageForm`, `MstCompoundingInstruction`, `MstMedicationRoute`, `MstDrugGeneric`, `MstDrugMedicationRoute`, `PhmPrescriptionCompoundInstruction` (termasuk `DescriptionSnapshot`), `PhmPrescriptionTemplateCompoundInstruction` | **9** |
| Kolom baru di tabel existing | `MstDrugStorageLocation.InventoryLocationType`; `MstDrug.ManufacturerId`; `MstDrug.DosageFormId` (semua nullable, tanpa default) | **3** |
| Foreign key baru | `MstDrug`→`MstManufacturer`; `MstDrug`→`MstDosageForm`; `MstDrugGeneric`→`MstDrug`, →`MstGeneric`; `MstDrugMedicationRoute`→`MstDrug`, →`MstMedicationRoute`; `PhmPrescriptionCompoundInstruction`→`PhmPrescriptionCompound`, →`MstCompoundingInstruction`; `PhmPrescriptionTemplateCompoundInstruction`→`MstPrescriptionTemplateCompound`, →`MstCompoundingInstruction` (semua Restrict) | **10** |
| Unique constraint (index unik bersaring `IsDelete = false`) | Kode di 5 master; pasangan di 4 penghubung | **9** |
| Index biasa (non-unik, di luar primary key) | (`IsActive`, nama) × 5 master; `MstDrugGeneric.GenericId`; `MstDrugMedicationRoute.MedicationRouteId`; `PhmPrescriptionCompoundInstruction` (`PrescriptionCompoundId`, `Sequence`) dan `CompoundingInstructionId`; `MstDrugStorageLocation.InventoryLocationType`; `MstDrug.ManufacturerId`; `MstDrug.DosageFormId`; `PhmPrescriptionTemplateCompoundInstruction.CompoundingInstructionId` | **13** |
| Total index (unik + biasa, tanpa PK) | | **22** |
| Primary key | satu per tabel baru | 9 |
| Check constraint | `CK_MstDrugStorageLocation_InventoryLocationType`; `CK_PhmPrescriptionCompoundInstruction_Sequence`; `CK_PhmPrescriptionTemplateCompoundInstruction_Sequence` | **3** |
| Dihapus dari rancangan | `MstInventoryLocationProfile` | tidak pernah ada di database; tidak perlu `DROP` |

Kolom FK pertama pada index unik komposit (`DrugId`, `PrescriptionCompoundId`) tidak membutuhkan index terpisah; EF tidak membuatnya. Angka akhir tetap harus dicocokkan dengan SQL hasil `migrations add` oleh pihak berwenang.

### Struktur existing yang dipakai ulang tanpa perubahan

`MstDrugStorageLocation` (kolom lama), `MstDrug` (kolom lama), `PhmPrescriptionCompound` (termasuk `CompoundingInstruction`), `MstPrescriptionTemplateCompound`, `MstDrugSupplier`, `MstMeasurement`, `MstDrugUnitConversion`.

## Phase 1 — Additive schema

1. Buat **satu** migration khusus untuk objek di atas, terpisah dari migration modul lain.
2. Tinjau SQL: tidak boleh ada `DROP`/`ALTER` pada kolom lama (`StorageLocationType`, `LocationGroupName`, `IsPharmacyLocation`, `GenericName`, `ManufacturerName`, `DrugForm`, `Route`, `CompoundingInstruction`) dan tidak ada `NOT NULL`/default baru pada tabel existing.

## Phase 2–6

Mengikuti 04 (validasi data baru, pemetaan, verification gate, constraint final, legacy retirement).

## Deployment plan (rencana)

| No. | Tahap | Penanggung jawab | Kriteria lanjut |
| --- | --- | --- | --- |
| 1 | Backup penuh database target, termasuk uji restore | Pihak berwenang | Restore terbukti |
| 2 | Pemeriksaan kompatibilitas: build & uji backend lulus, SQL migration ditinjau | Developer + reviewer | Tidak ada perubahan kolom lama |
| 3 | Terapkan additive schema (Phase 1) | Pihak berwenang | Migration sukses |
| 4 | Verifikasi schema: 9 tabel, 3 kolom, 10 FK, 22 index, 3 check ada | Pihak berwenang | Cocok dengan inventaris |
| 5 | Deploy backend versi ini (segera setelah 3–4; jendela sesingkat mungkin, di luar jam layanan farmasi) | DevOps | Endpoint lokasi/obat 200 |
| 6 | Deploy frontend | DevOps | |
| 7 | Konfigurasi izin `Generic`, `Manufacturer`, `DosageForm`, `CompoundingInstruction`, `MedicationRoute` di Akses Role | Admin | |
| 8 | Smoke test: resep (RJ/RI/IGD), saldo, Stock Opname, Kamar Operasi, Optik | QA | Tidak ada 500/503 |
| 9 | UAT (09) | Pengguna | |
| 10 | Pemetaan data existing terkontrol (04) | Data steward | |
| 11 | Verifikasi data (gerbang 04 §7) | Data steward + QA | |
| 12 | Finalisasi constraint pada tahap berikutnya, dengan keputusan pemilik | Pemilik + pihak berwenang | |

**Larangan:** jangan pernah menjalankan versi aplikasi ini di atas skema lama.

## Evaluasi rollback

| Aspek | Temuan | Dampak pada aplikasi versi lama di atas skema baru |
| --- | --- | --- |
| Kolom baru nullable | Ya, tanpa default | Versi lama tidak memetakan kolom → tidak terbaca, tidak error. **Aman** |
| Default value | Tidak ada default baru | Insert versi lama mengisi NULL. **Aman** |
| Foreign key | Hanya dari kolom/tabel baru; Restrict | Versi lama tidak menulis kolom FK. Menghapus master/obat secara fisik akan diblok bila dirujuk — project memakai soft delete, jadi tidak terpengaruh. **Aman** |
| Check constraint | Hanya pada kolom/tabel baru | Versi lama tidak menulis kolom itu. **Aman** |
| Index unik baru | Hanya pada tabel baru | **Aman** |
| Perubahan perilaku API | `PUT drug-storage-locations` kini menolak perubahan identitas; versi lama kembali mengizinkannya | Setelah rollback, identitas dapat diubah lagi lewat form lama (risiko konsistensi Grup/`IsPharmacyLocation`). Dicatat |
| Data dibuat aplikasi baru | Klasifikasi lokasi, referensi farmasi obat, instruksi racikan terstruktur | **FIN-24:** kolom teks menyimpan instruksi terstruktur + catatan manual, jadi versi lama tetap menampilkan seluruh instruksi. Bila versi lama mengubah teks, versi baru menampilkan teks itu utuh sebagai catatan (tidak hilang) |
| Ketergantungan versi lama | Tidak membaca tabel/kolom baru | Tidak ada error teknis |

**Kesimpulan:** rollback aplikasi ke versi lama aman secara teknis dan, sejak FIN-24, tidak menghilangkan informasi instruksi racikan. Skrip penyalinan teks kompatibilitas tidak lagi diperlukan. Satu dampak tersisa: versi lama mengembalikan PUT Konfigurasi Operasional ke izin `Update`.

### Strategi rollback yang menjaga data

| Situasi | Tindakan |
| --- | --- |
| Aplikasi bermasalah, skema sudah diterapkan | Kembalikan aplikasi ke versi sebelumnya. **Jangan** menghapus tabel/kolom baru. Teks instruksi sudah tersimpan di kolom lama (FIN-24) |
| Skema perlu dibatalkan | **Tidak direkomendasikan sebagai rollback otomatis.** Bila tetap diputuskan pemilik: rollback aplikasi dulu, ekspor penuh 8 tabel dan 3 kolom baru, verifikasi ekspor, baru `Down` migration. Data referensi dan snapshot resep yang tidak diekspor akan hilang |
| Data pemetaan salah | Kosongkan kolom baru atau soft delete baris penghubung; kolom teks lama masih utuh sebagai sumber |

## Checklist

**Sebelum deploy:**
- [ ] Backup dan uji restore.
- [ ] SQL migration ditinjau (tidak ada perubahan pada kolom lama; inventaris cocok).
- [ ] `dotnet build` dan uji backend lulus (butuh izin).
- [ ] Izin lima master farmasi disiapkan.
- [ ] Izin `DrugStorageLocation:ConfigureOperation` diberikan ke peran yang mengatur lokasi.

**Sesudah deploy:**
- [ ] Endpoint lokasi, obat, workspace resep menjawab 200.
- [ ] Saldo per lokasi sama dengan sebelum deploy.
- [ ] Routing depo resep (RJ/RI/IGD) dan sumber stok Kamar Operasi berjalan seperti sebelumnya.
- [ ] UAT (09) dijalankan.

## Tambahan 2026-12-03 — Katalog Barang (lihat 10)

| Jenis | Objek | Jumlah |
| --- | --- | --- |
| Tabel baru | `MstCategoryType` | 1 |
| Kolom baru (nullable, tanpa default) | `MstDrugCategory.CategoryTypeId`; 8 kolom profil di `MstDrug` | 9 |
| Foreign key baru | `MstDrugCategory` → `MstCategoryType` (Restrict) | 1 |
| Index baru | unik kode `MstCategoryType` (bersaring); (`IsActive`, nama); `MstDrugCategory.CategoryTypeId` | 3 |

Inventaris total menjadi **10 tabel, 12 kolom pada tabel existing, 11 FK, dan 25 index**. Peringatan rilis terkoordinasi berlaku juga untuk `MstDrugCategory`: query kategori gagal (`42703`) bila aplikasi berjalan sebelum kolom ini ada. Data awal diisi lewat seeder `CategoryTypeSeeder` (`Seeders:RunCategoryTypeSeed=true`) setelah migrasi.

### Addendum Keputusan 5 (2026-12-04): tabel Barang Medis dan Barang Umum

| Jenis | Isi | Jumlah |
|---|---|---|
| Tabel baru | `MstMedicalItem`, `MstGeneralItem` | 2 |
| Foreign key baru | masing-masing ke `MstDrugCategory`, `MstMeasurement`, `MstManufacturer` (Restrict) | 6 |
| Index baru | unik `ItemCode` (bersaring `IsDelete = false`), `ItemCategoryId`, `BaseUnitMeasurementId`, `ManufacturerId`, (`IsActive`, `ItemName`) per tabel | 10 |

Inventaris total menjadi **12 tabel, 12 kolom pada tabel existing, 17 FK, dan 35 index**. Tabel baru tanpa data awal; kode diterbitkan deret nomor `MST_MEDICAL_ITEM` dan `MST_GENERAL_ITEM`. Izin `MedicalItem` dan `GeneralItem` perlu diberikan ke role terkait.

### Addendum Keputusan 6 (2026-12-04): master kategori barang medis/umum

| Jenis | Isi | Jumlah |
|---|---|---|
| Tabel baru | `MstMedicalItemCategory`, `MstGeneralItemCategory` | 2 |
| Index baru | unik `CategoryCode` (bersaring), (`IsActive`, `CategoryName`) per tabel | 4 |
| FK diganti | `MstMedicalItem`/`MstGeneralItem`.`ItemCategoryId` dari `MstDrugCategory` ke tabel kategori masing-masing | 2 |

Inventaris total menjadi **14 tabel, 12 kolom pada tabel existing, 17 FK, dan 39 index**. Data: salin kategori `LGC-MED-*`/`LGC-GEN-*` ke tabel baru (atau jalankan seeder), pindahkan rujukan barang berdasarkan kode, lalu nonaktifkan kategori `LGC-*` di `MstDrugCategory`.
