# 04 — Rencana Transisi dan Pemetaan Data Lama

**Status:** template, aturan, dan gerbang verifikasi siap; **tidak ada data aktual yang dipetakan**. Database tidak diakses, jadi matriks di bawah sengaja kosong. Tidak ada baris contoh yang boleh dianggap data nyata.

Dasar: keputusan 02 dan 08 (01). Transisi bertahap; kolom baru nullable sampai data diverifikasi; kolom teks lama tidak dihapus.

## 1. Prinsip

1. **Tidak ada yang dibuat ulang.** Primary key, kode lokasi lama, nama, relasi saldo, riwayat mutasi, parameter routing dan operasional, audit trail, serta isi resep lama dipertahankan.
2. **Tidak ada pemetaan otomatis berdasarkan nama atau kemiripan teks** — baik lokasi, obat, maupun instruksi resep. Setiap baris butuh sumber verifikasi.
3. **Kolom teks lama tetap ada** (`LocationGroupName`, `GenericName`, `ManufacturerName`, `DrugForm`, `Route`, `PhmPrescriptionCompound.CompoundingInstruction`).
4. **Nullable selama transisi.** `InventoryLocationType`, `ManufacturerId`, `DosageFormId` nullable; data lama tetap dapat dipakai transaksi.
5. **Data baru tetap wajib sesuai aturan yang disetujui** (§3 Phase 2).
6. **Status pemetaan:**
   - **CONFIRMED** — diverifikasi pihak berwenang (kepala instalasi farmasi / logistik / apoteker), ada sumber.
   - **PROPOSED** — usulan dari konfigurasi existing, belum dikonfirmasi.
   - **UNRESOLVED** — belum dapat ditentukan (karantina, ruang operasi, optik, unit khusus, data ambigu, teks kombinasi).
   - **NOT_APPLICABLE** — tidak perlu dipetakan (mis. barang umum tanpa bentuk sediaan, resep historis yang dipertahankan sebagai teks).

## 2. Fase transisi

| Phase | Isi | Siapa | Status |
| --- | --- | --- | --- |
| 1 — Additive schema | 3 kolom nullable, 8 tabel, FK, index, check constraint (07). Tidak ada perubahan/penghapusan struktur lama | Pihak berwenang (migration) | NOT_STARTED (BLOCKED_SCHEMA) |
| 2 — Validasi data baru | Aturan wajib untuk data yang dibuat setelah schema tersedia (§3) | Sudah di kode | COMPLETED_STATIC_VERIFIED |
| 3 — Pemetaan data | Matriks §4–§6 | Data steward + verifikator | NOT_STARTED (REQUIRES_CONFIRMATION) |
| 4 — Verification gate | 11 butir §7 | Data steward + QA | NOT_STARTED |
| 5 — Constraint final | Rekomendasi §8; hanya setelah gerbang lolos dan pemilik memutuskan | Pemilik + pihak berwenang | NOT_STARTED |
| 6 — Legacy retirement | Inventaris §9; penghentian kolom lama adalah keputusan terpisah | Pemilik | NOT_STARTED (tidak ada tanggal) |

## 3. Phase 2 — Validasi data baru (sudah diterapkan di kode)

| Data | Aturan |
| --- | --- |
| Lokasi baru (form Lokasi Persediaan) | Kode, Nama, Tipe, Grup wajib (frontend + backend 400) |
| Lokasi lama diubah lewat form Lokasi Persediaan | Form mewajibkan Tipe dan Grup → pengguna diarahkan melengkapi klasifikasi |
| Lokasi lama diubah lewat Konfigurasi Operasional | **Tidak** mewajibkan klasifikasi; identitas tidak disentuh (05) |
| Master Persediaan | Referensi farmasi opsional; barang umum tidak dipaksa; Id harus valid, master nonaktif ditolak untuk referensi baru, Id kembar ditolak |
| Racikan baru | Instruksi terstruktur opsional; bila dikirim: Id master valid & aktif, tanpa kembar, Sequence ≥ 1 dan unik |

## 4. Matriks pemetaan Lokasi Persediaan

Isi dari ekspor data aktual (query baca §10). Satu baris per lokasi `IsDelete = false`.

| Location ID | Existing Code | Existing Name | Existing Group (`LocationGroupName`) | Existing Routing (`StorageLocationType`) | Target Inventory Location Type | Target Group | Mapping Status | Verification Source | Verified By | Verified At | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | | | | | | | | | | | |

### Aturan usulan (bukan keputusan)

| Kondisi pada data existing | Usulan | Status awal |
| --- | --- | --- |
| `IsMainWarehouse = true` dan `IsPharmacyLocation = true` | Tipe Gudang, Grup Farmasi | PROPOSED |
| `StorageLocationType = Pharmacy` | Tipe Depo, Grup Farmasi; routing **tetap** `Pharmacy` | PROPOSED |
| `StorageLocationType = Emergency` | Tipe Depo, Grup Farmasi; routing **tetap** `Emergency` | PROPOSED |
| `IsPharmacyLocation = false` dan bukan lokasi khusus | Grup Umum; Tipe dari konfirmasi | PROPOSED |
| `StorageLocationType` = `Quarantine`, `OperatingRoom`, `ColdStorage`, `NarcoticStorage`, `Clinic`, atau lokasi Optik / unit khusus | Jangan ditebak | **UNRESOLVED** |
| `LocationGroupName` berisi teks selain Farmasi/Umum | Grup dari konfirmasi; teks lama dicatat di Notes | UNRESOLVED |

Pemetaan Tipe/Grup **tidak pernah** mengubah `StorageLocationType`. Penerapan baris CONFIRMED lewat form Lokasi Persediaan juga akan menyelaraskan `IsPharmacyLocation` dengan Grup — periksa dampaknya pada routing Rawat Jalan (05 §4) sebelum menerapkan.

## 5. Matriks pemetaan Master Persediaan

| Kolom lama | Target | Aturan |
| --- | --- | --- |
| `GenericName` | baris `MstDrugGeneric` (bisa lebih dari satu) | Cocokkan ke `MstGeneric` yang sudah diisi apoteker. **Jangan memecah** teks kombinasi secara otomatis; obat kombinasi dipetakan manual. Tidak cocok → UNRESOLVED |
| `ManufacturerName` | `MstDrug.ManufacturerId` | Cocokkan ke `MstManufacturer`. Jangan memakai `MstDrugSupplier` sebagai sumber produsen |
| `DrugForm` | `MstDrug.DosageFormId` | Cocokkan ke `MstDosageForm`. Nilai satuan ("strip", "box") bukan bentuk sediaan → UNRESOLVED |
| `Route` | baris `MstDrugMedicationRoute` (bisa lebih dari satu) | Cocokkan ke `MstMedicationRoute`. Jangan menurunkan rute dari bentuk sediaan |
| Barang umum | — | NOT_APPLICABLE untuk keempat kolom |

| Drug ID | Drug Code | Drug Name | Legacy Column | Existing Value | Target Master | Target Master ID(s) | Mapping Status | Verification Source | Verified By | Verified At | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | | | | | | | | | | | |

## 6. Resep racikan historis

**Default: NOT_APPLICABLE.** Resep lama tetap dibaca dari teks `CompoundingInstruction`; layar menandainya "teks, belum terhubung master". Tidak ada pemetaan otomatis, dan arti instruksi resep lama tidak diubah.

Pemetaan resep historis ke instruksi terstruktur hanya boleh dilakukan bila (a) pemilik memutuskan perlu, (b) apoteker memverifikasi per resep, dan (c) teks asli tetap disimpan. Snapshot untuk baris hasil pemetaan wajib mencatat sumber verifikasi di Notes.

| Prescription Compound ID | Prescription Number | Existing Text | Target Instruction ID(s) + Sequence | Mapping Status | Verification Source | Verified By | Verified At | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| | | | | | | | | |

## 7. Phase 4 — Verification gate

Constraint final **tidak** dipertimbangkan sebelum seluruh butir lolos dan dibuktikan:

| No. | Pemeriksaan | Bukti |
| --- | --- | --- |
| 1 | Lokasi yang wajib diklasifikasikan sudah punya Tipe dan Grup valid | `COUNT(*) WHERE "InventoryLocationType" IS NULL AND "IsDelete" = false AND "IsActive" = true` = 0 untuk lokasi yang ditetapkan wajib |
| 2 | Tidak ada orphan reference | FK obat/penghubung yang menunjuk master terhapus = 0 |
| 3 | Tidak ada relasi duplikat | Pasangan kembar aktif di 3 penghubung = 0 (dijaga index unik) |
| 4 | Primary key existing tetap sama | Daftar `Id` lokasi, obat, racikan sebelum = sesudah |
| 5 | Riwayat persediaan tetap tersedia | Jumlah mutasi/Kartu Stok per lokasi sebelum = sesudah |
| 6 | Saldo tidak berubah akibat pemetaan metadata | Total saldo per lokasi dan per obat sebelum = sesudah |
| 7 | Routing transaksi tetap sesuai | `StorageLocationType`, `ServiceUnitId`, `ClinicId`, `IsPharmacyLocation`, `IsAllowDispensing` per lokasi sebelum = sesudah, kecuali perubahan yang disetujui |
| 8 | Data historis resep tetap tersedia | Teks `CompoundingInstruction` resep lama tidak berubah |
| 9 | Dependency legacy diinventarisasi | §9 lengkap dan ditinjau |
| 10 | Data farmasi diverifikasi pihak berwenang | Template 06 berstatus VERIFIED untuk master yang dipakai |
| 11 | Tidak ada pemetaan klinis berdasarkan asumsi | Setiap baris CONFIRMED punya Verification Source dan Verified By |

## 8. Phase 5 — Rekomendasi constraint final

| Objek | Rekomendasi |
| --- | --- |
| `InventoryLocationType` | Tetap nullable selama transisi. NOT NULL hanya setelah gerbang §7 butir 1 lolos untuk **semua** baris (termasuk nonaktif) dan pemilik memutuskan. Alternatif bila lokasi nonaktif lama tidak perlu diklasifikasi: tetap nullable + validasi aplikasi |
| `ManufacturerId`, `DosageFormId` | **Jangan** NOT NULL global — Master Persediaan memuat barang umum. Bila perlu, aturan per klasifikasi produk di aplikasi |
| Generik dan Rute | Tidak ada jumlah minimal tanpa requirement. Kelengkapan per klasifikasi produk diputuskan terpisah |
| Instruksi racikan | Tidak ada kewajiban minimal; catatan bebas tetap boleh |

## 9. Phase 6 — Legacy retirement (inventaris, tanpa penghapusan)

Hitungan = berkas `Areas/**.cs` yang memuat nama kolom (di luar migration dan model pemilik), sehingga sudah termasuk DTO/snapshot dengan nama sama. Angka ini untuk perencanaan, bukan daftar final.

| Kolom | Berkas pemakai (source aktual) | Klasifikasi | Alasan |
| --- | --- | --- | --- |
| `MstDrug.GenericName` | PharmacyManagement 22, MasterData 10, Clinical 2 | ACTIVE_DEPENDENCY | Dipakai pencarian obat, snapshot resep, tampilan klinis |
| `MstDrug.ManufacturerName` | MasterData 6, Clinical 1 | ACTIVE_DEPENDENCY | Tampilan & pencarian master |
| `MstDrug.DrugForm` | PharmacyManagement 22, MasterData 3, Clinical 3 | ACTIVE_DEPENDENCY | Snapshot resep, perhitungan tampilan |
| `MstDrug.Route` | PharmacyManagement 6, MasterData 3, Clinical 2, Hemodialysis 2 | ACTIVE_DEPENDENCY | Resep, pemakaian obat Hemodialisa |
| `PhmPrescriptionCompound.CompoundingInstruction` | Workspace, controller racikan, template (service + controller), DTO | ACTIVE_DEPENDENCY + HISTORICAL_ONLY | Sumber kebenaran catatan bebas racikan baru; satu-satunya sumber instruksi resep lama; dibawa template |
| `MstPrescriptionTemplateCompound.CompoundingInstruction` | Template | COMPATIBILITY_REQUIRED | Template belum punya relasi terstruktur |

Tidak ada kolom berstatus SAFE_TO_RETIRE pada tahap ini. Tidak ada tanggal penghentian; menunggu pemetaan, regresi, kebijakan retensi data, dan persetujuan pemilik.

## 10. Query baca untuk mengisi matriks (dijalankan pihak berwenang, bukan pada tahap ini)

```sql
-- Lokasi: hanya membaca.
SELECT "Id", "StorageLocationCode", "StorageLocationName", "LocationGroupName", "InventoryLocationType",
       "StorageLocationType", "ServiceUnitId", "ClinicId", "IsMainWarehouse", "IsPharmacyLocation",
       "IsAllowDispensing", "IsActive"
FROM public."MstDrugStorageLocation"
WHERE "IsDelete" = false
ORDER BY "StorageLocationName";

-- Obat: nilai teks lama yang perlu dipetakan.
SELECT "Id", "DrugCode", "DrugName", "GenericName", "ManufacturerName", "DrugForm", "Route"
FROM public."MstDrug"
WHERE "IsDelete" = false
ORDER BY "DrugName";
```

## 11. Data unresolved

Belum dapat dihitung karena database tidak diakses. Setelah Phase 1, jumlah UNRESOLVED dihitung dengan query §10 dan dicatat di sini sebelum gerbang §7.
