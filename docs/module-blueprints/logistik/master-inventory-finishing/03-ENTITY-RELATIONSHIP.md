# 03 — Struktur Entity dan Relasi

## 1. Sebelum dan sesudah

### MstDrugStorageLocation (Lokasi Persediaan)

| Atribut | Sebelum | Sesudah | Dikelola di |
| --- | --- | --- | --- |
| `Id` | ada | tetap | — (tidak dibuat ulang) |
| `StorageLocationCode` | ada | tetap | Identitas — Lokasi Persediaan |
| `StorageLocationName` | ada | tetap | Identitas — Lokasi Persediaan |
| `InventoryLocationType` | — | **baru**, `varchar(20)` nullable; check constraint NULL atau `WAREHOUSE`/`DEPOT`/`UNIT`; index | Identitas — Lokasi Persediaan |
| `LocationGroupName` | ada (teks bebas) | tetap; dipakai sebagai Grup `Farmasi`/`Umum` | Identitas — Lokasi Persediaan |
| `IsPharmacyLocation` | ada | tetap; mengikuti Grup | Identitas (turunan Grup) |
| `StorageLocationType` | ada (routing) | **tetap, tidak disentuh form identitas** | Konfigurasi Operasional |
| Unit/klinik/ruang, rak/shelf/bin, suhu/kelembapan, izin terima/keluar/transfer, karantina, cold chain, default, gudang utama, deskripsi, status | ada | tetap | Konfigurasi Operasional |

### MstDrug (Master Persediaan)

| Atribut | Sebelum | Sesudah | Keterangan |
| --- | --- | --- | --- |
| `ManufacturerId` | — | **baru**, `uuid` nullable, FK → `MstManufacturer` (Restrict), index | Many-to-One |
| `DosageFormId` | — | **baru**, `uuid` nullable, FK → `MstDosageForm` (Restrict), index | Many-to-One |
| `GenericName`, `ManufacturerName`, `DrugForm`, `Route` | ada (teks bebas) | tetap | Dipertahankan selama transisi (keputusan 08) |
| Koleksi `DrugGenerics`, `DrugMedicationRoutes` | — | navigasi baru | Tidak menambah kolom |

### PhmPrescriptionCompound (Racikan resep)

| Atribut | Sebelum | Sesudah | Keterangan |
| --- | --- | --- | --- |
| `CompoundingInstruction` (teks 1000) | ada | **tetap**; untuk racikan baru maknanya "Catatan Peracikan Tambahan"; pada resep lama tetap teks instruksi asli | Tidak dikosongkan, tidak ditimpa |
| Koleksi `Instructions` | — | navigasi baru ke `PhmPrescriptionCompoundInstruction` | Tidak menambah kolom; tidak di-Include query existing |

### Entity baru

| Entity | Kolom utama | Constraint |
| --- | --- | --- |
| `MstGeneric` | `GenericCode` (50), `GenericName` (200), `IsActive` | Unik kode bersaring `IsDelete = false`; index (`IsActive`, nama) |
| `MstManufacturer` | `ManufacturerCode` (50), `ManufacturerName` (200), `IsActive` | Sama |
| `MstDosageForm` | `DosageFormCode` (50), `DosageFormName` (100), **`LatinCode` (30, wajib)**, `IsActive` | Sama |
| `MstCompoundingInstruction` | `InstructionCode` (50), `LatinCode` (30), `InstructionName` (150), `Description` (500), `IsActive` | Sama |
| `MstMedicationRoute` | `RouteCode` (50), `RouteName` (100), `Description` (500), `IsActive` | Sama |
| `MstDrugGeneric` | `DrugId`, `GenericId` | FK Restrict; unik (`DrugId`, `GenericId`) bersaring; index `GenericId` |
| `MstDrugMedicationRoute` | `DrugId`, `MedicationRouteId` | FK Restrict; unik pasangan bersaring; index `MedicationRouteId` |
| **`PhmPrescriptionCompoundInstruction`** | lihat §3 | FK Restrict ke racikan dan master; unik (`PrescriptionCompoundId`, `CompoundingInstructionId`) bersaring; index (`PrescriptionCompoundId`, `Sequence`) dan `CompoundingInstructionId`; check `Sequence >= 1` |

Semua entity baru mewarisi `IdentityModel` (audit Create/Update/Delete/Cancel, soft delete). Prefix `Mst` untuk master (registry `Master / Reference / MasterData`); prefix `Phm` untuk penghubung resep mengikuti pemilik tabel racikan (`PhmPrescriptionCompound`, modul Farmasi).

### Entity yang dihentikan

| Entity | Status | Alasan aman |
| --- | --- | --- |
| `MstInventoryLocationProfile` | Dihapus dari source | Belum pernah di-commit, tidak ada di snapshot migrasi (tidak pernah ada di database), hanya dipakai Lokasi Persediaan |

## 2. Diagram relasi final

```mermaid
erDiagram
    MstDrugStorageLocation {
        uuid Id PK
        string StorageLocationCode "identitas"
        string StorageLocationName "identitas"
        string InventoryLocationType "BARU identitas: WAREHOUSE/DEPOT/UNIT, nullable"
        string LocationGroupName "identitas: Farmasi/Umum"
        bool IsPharmacyLocation "mengikuti Grup"
        string StorageLocationType "Konfigurasi Operasional (routing)"
    }
    PhmDrugStockBalance }o--|| MstDrugStorageLocation : "saldo per lokasi (existing)"

    MstDrug {
        uuid Id PK
        uuid ManufacturerId FK "BARU, nullable"
        uuid DosageFormId FK "BARU, nullable"
        string GenericName "teks lama"
        string ManufacturerName "teks lama"
        string DrugForm "teks lama"
        string Route "teks lama"
    }
    MstManufacturer ||--o{ MstDrug : "Many-to-One"
    MstDosageForm ||--o{ MstDrug : "Many-to-One"
    MstDrug ||--o{ MstDrugGeneric : ""
    MstGeneric ||--o{ MstDrugGeneric : "Many-to-Many"
    MstDrug ||--o{ MstDrugMedicationRoute : ""
    MstMedicationRoute ||--o{ MstDrugMedicationRoute : "Many-to-Many"
    MstDrugSupplier }o--|| MstDrug : "existing, tidak diubah"

    PhmPrescriptionCompound {
        uuid Id PK
        uuid PrescriptionId FK
        string CompoundingInstruction "teks existing = catatan bebas"
    }
    PhmPrescriptionCompoundInstruction {
        uuid Id PK
        uuid PrescriptionCompoundId FK
        uuid CompoundingInstructionId FK
        string LatinCodeSnapshot "snapshot, maks 30"
        string InstructionNameSnapshot "snapshot, maks 150, wajib"
        int Sequence "1..n, check >= 1"
        datetime CreateDateTime "audit IdentityModel"
        bool IsDelete "soft delete"
    }
    PhmPrescriptionCompound ||--o{ PhmPrescriptionCompoundInstruction : "1 : N"
    MstCompoundingInstruction ||--o{ PhmPrescriptionCompoundInstruction : "1 : N (Many-to-Many)"
    PhmPrescription ||--o{ PhmPrescriptionCompound : "existing"
```

Bentuk ringkas:

```
PhmPrescriptionCompound (1)
    |
    +-- (N) PhmPrescriptionCompoundInstruction  [LatinCodeSnapshot, InstructionNameSnapshot, Sequence]
            |
            +-- (N..1) MstCompoundingInstruction
```

`MstMeasurement` dan `MstDrugUnitConversion` tidak berubah dan tetap terpisah dari `MstDosageForm`.

## 3. Parameter penghubung `PhmPrescriptionCompoundInstruction`

| Parameter | Tipe | Wajib | Sumber |
| --- | --- | --- | --- |
| `Id` | `uuid` PK | ya | Backend |
| `PrescriptionCompoundId` | `uuid` FK → `PhmPrescriptionCompound` (Restrict) | ya | Racikan yang sedang disimpan |
| `CompoundingInstructionId` | `uuid` FK → `MstCompoundingInstruction` (Restrict) | ya | Dikirim klien (hanya Id) |
| `LatinCodeSnapshot` | `varchar(30)` | tidak (LatinCode master opsional) | **Backend** dari master saat pemasangan |
| `InstructionNameSnapshot` | `varchar(150)` | ya | **Backend** dari master saat pemasangan |
| `DescriptionSnapshot` | `varchar(500)` | tidak | **Backend** dari `Description` master saat pemasangan (FIN-21) |
| `Sequence` | `int` | ya, ≥ 1 | Dikirim klien, dinormalkan backend menjadi 1..n |
| `CreateDateTime/By`, `UpdateDateTime/By`, `DeleteDateTime/By`, `IsDelete`, `CancelDateTime/By`, `IsCancel` | audit `IdentityModel` | — | Standar project |

`DescriptionSnapshot` ditambahkan (nullable) pada FIN-21.

### Snapshot historis

- Dibuat **sekali** oleh backend saat instruksi pertama kali dipasang pada racikan. Nilai dari klien tidak dibaca.
- Tidak diperbarui saat master diubah atau dinonaktifkan, dan tidak di-refresh saat dibaca. Bacaan selalu dari snapshot.
- Respons menyertakan `isMasterActive` (status master saat ini) hanya sebagai informasi.
- Instruksi yang dilepas di-soft-delete (riwayat tetap ada). Memasang kembali membuat baris baru dengan snapshot dari master saat itu.

### Sequence

- Urutan tampil = urutan simpan. Backend mengurutkan kiriman berdasarkan `Sequence`, lalu menyimpan 1..n.
- Sequence kembar dan instruksi kembar dalam satu permintaan ditolak 400.
- Keunikan Sequence dijaga service, **bukan** index unik: PostgreSQL memeriksa index unik per baris (EF tidak membuatnya deferrable), sehingga menukar urutan dua baris dalam satu `SaveChanges` akan bertabrakan sementara. Index (`PrescriptionCompoundId`, `Sequence`) biasa dipakai untuk pembacaan berurutan.
- Index unik pasangan (`PrescriptionCompoundId`, `CompoundingInstructionId`) bersaring `IsDelete = false`, sehingga baris yang sudah di-soft-delete tidak menghalangi pemasangan ulang.

### Pengulangan instruksi yang sama

Untuk kebutuhan standar, instruksi identik dalam satu racikan ditolak (mencegah pemasangan tidak sengaja dan double submit). Bila apoteker memastikan ada kebutuhan klinis pengulangan instruksi yang sama, index unik pasangan perlu diganti dengan aturan lain — **REQUIRES_CONFIRMATION**.

## 4. Template racikan (FIN-22)

```
MstPrescriptionTemplateCompound (1) ── (N) MstPrescriptionTemplateCompoundInstruction ── (N..1) MstCompoundingInstruction
                                          [Id PK, PrescriptionTemplateCompoundId FK, CompoundingInstructionId FK, Sequence (check >= 1), audit]
```

Unik (`PrescriptionTemplateCompoundId`, `CompoundingInstructionId`) bersaring `IsDelete = false`; index `CompoundingInstructionId`; FK Restrict. Tanpa snapshot: template menampilkan nilai master terkini; snapshot baru dibuat saat template diterapkan ke resep.

## 5. Kolom teks `CompoundingInstruction` (FIN-24)

| Isi kolom | Contoh |
| --- | --- |
| Tanpa instruksi terstruktur | catatan manual apa adanya (perilaku lama) |
| Dengan instruksi terstruktur | `m.f. — Misce fiat; d.t.d. — Da tales doses; aduk rata` (instruksi urut Sequence, lalu catatan manual) |

Sumber kebenaran: urutan & referensi = tabel penghubung; catatan manual = sisa teks setelah awalan instruksi; aplikasi lama = seluruh teks.
