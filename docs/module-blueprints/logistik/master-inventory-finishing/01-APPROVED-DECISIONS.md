# 01 — Keputusan yang Disetujui Pemilik

**Tanggal persetujuan:** 1 Desember 2026 (keputusan 01–05 untuk FIN-01..12; keputusan 06–08 untuk FIN-13..18)
**Lingkup:** Lokasi Persediaan, Master Persediaan, lima master farmasi (Generik, Produsen, Bentuk Sediaan, Instruksi Peracikan, Rute Pemberian), dan instruksi peracikan pada resep racikan.

Keputusan 01–05 menggantikan usulan sementara pada laporan sebelumnya (tabel profil terpisah untuk Tipe Lokasi dan default routing `Pharmacy`). Keputusan 06 menggantikan penerapan sementara FIN-08 (penyisipan teks ke kolom instruksi). Tidak ada keputusan yang diubah tanpa persetujuan pemilik.

| No. | Keputusan | Penerapan di kode | Status kode |
| --- | --- | --- | --- |
| 01 | Tipe Lokasi Persediaan menjadi kolom pada entity lokasi existing, bukan tabel profil terpisah | Kolom `InventoryLocationType` (nullable, maks. 20) pada `MstDrugStorageLocation`; tabel profil `MstInventoryLocationProfile` dihapus dari source (02 §3) | COMPLETED_STATIC_VERIFIED |
| 02 | Seluruh data lokasi existing dipertahankan; klasifikasi Tipe dan Grup dipetakan secara terkontrol | Tidak ada ID atau kode yang dibuat ulang. Lokasi lama tampil "Belum diklasifikasikan" sampai dipetakan (04) | COMPLETED_STATIC_VERIFIED (data menunggu pemetaan) |
| 03 | Routing operasional tetap terpisah dari Tipe dan Grup; `StorageLocationType` tidak boleh ditimpa Gudang/Depo/Unit | Service Lokasi Persediaan tidak pernah menulis `StorageLocationType`. Default `Pharmacy` dicabut. Routing diatur lewat Konfigurasi Operasional (05) | COMPLETED_STATIC_VERIFIED |
| 04 | Relasi master farmasi: Persediaan–Generik Many-to-Many, Persediaan–Produsen Many-to-One, Persediaan–Bentuk Sediaan Many-to-One, Persediaan–Rute Many-to-Many, Instruksi Peracikan terhubung ke resep racikan | `MstDrug.ManufacturerId`, `MstDrug.DosageFormId`, penghubung `MstDrugGeneric` dan `MstDrugMedicationRoute`. Instruksi Peracikan dirinci keputusan 06 | COMPLETED_STATIC_VERIFIED |
| 05 | Data awal LatinCode hanya dari data yang sudah divalidasi apoteker | Tidak ada seed. Template validasi tersedia (06) | BLOCKED_VALIDATION |
| 06 | Instruksi Peracikan memakai relasi **Many-to-Many** dengan resep racikan; setiap instruksi yang dipakai punya **snapshot historis** dan **urutan** | Penghubung `PhmPrescriptionCompoundInstruction` (`LatinCodeSnapshot`, `InstructionNameSnapshot`, `Sequence`), dibuat backend dari master; kolom teks lama tetap sebagai catatan bebas (02 §10, 03 §3) | COMPLETED_STATIC_VERIFIED |
| 07 | Identitas Lokasi Persediaan dan Konfigurasi Operasional dipisah. Konfigurasi Operasional tidak boleh mengubah kode, nama, tipe, dan grup — di frontend **dan** backend | `PUT drug-storage-locations/{id}` tidak lagi menulis nama, grup, dan `IsPharmacyLocation`; nilai berbeda ditolak 400 `IDENTITY_READ_ONLY`. Form menampilkan identitas baca-saja. `inventory-locations` tidak pernah menulis routing (05) | COMPLETED_STATIC_VERIFIED |
| 08 | Transisi data bertahap: kolom baru nullable selama transisi; constraint final setelah data diverifikasi; kolom teks lama tidak dihapus sebelum dependency dan data historis dinyatakan aman | Semua kolom/FK baru nullable; tidak ada NOT NULL baru; tidak ada kolom lama yang dihapus. Fase, gerbang verifikasi, dan inventaris dependency di 04 dan 07 | COMPLETED_STATIC_VERIFIED (data menunggu pemetaan) |

## Batasan pengerjaan yang berlaku

- Tidak menjalankan `dotnet build`, `dotnet test`, `dotnet ef migrations add`, `dotnet ef database update`, `npm run build`, atau `npm run dev`.
- Tidak membuat file migration, tidak mengubah database, tidak melakukan seed data klinis, tidak melakukan deployment.
- Tidak commit/push tanpa persetujuan.
- Validasi: pemeriksaan statis, pencocokan kontrak, uji unit frontend terisolasi (`node --test`), dan ESLint.
