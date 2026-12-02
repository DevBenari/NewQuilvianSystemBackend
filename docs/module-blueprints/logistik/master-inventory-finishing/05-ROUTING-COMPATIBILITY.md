# 05 — Identitas Lokasi, Konfigurasi Operasional, dan Kompatibilitas Routing

Dasar: keputusan 03 dan 07 (01).

## 1. Dua kewenangan yang dipisahkan

| Kewenangan | Property | Endpoint | Layar |
| --- | --- | --- | --- |
| **Identitas Lokasi Persediaan** | `StorageLocationCode`, `StorageLocationName`, `InventoryLocationType`, `LocationGroupName` (+ `IsPharmacyLocation` yang mengikuti Grup) | `POST/PUT api/v1/health-services/master-data/inventory-locations` | Lokasi Persediaan (form 4 field) |
| **Konfigurasi Operasional** | `StorageLocationType` (routing), `ParentStorageLocationId`, `ServiceUnitId`, `ClinicId`, `RoomId`, `FloorName`, `RoomName`, `RackCode`, `ShelfCode`, `BinCode`, suhu & kelembapan min/maks, `IsDefault`, `IsMainWarehouse`, `IsColdChain`, `IsControlledDrugStorage`, `IsHighAlertStorage`, `IsQuarantineLocation`, `IsAllowReceiving`, `IsAllowDispensing`, `IsAllowTransferIn`, `IsAllowTransferOut`, `SortOrder`, `Description`, `IsActive` | `PUT api/v1/health-services/master-data/drug-storage-locations/{id}` | `/health-services/master-data/drug-storage-locations/{id}/update` ("Konfigurasi Operasional") |

Daftar parameter operasional diambil dari form dan DTO existing (`UpdateDrugStorageLocationRequest`), tidak ada parameter baru.

## 2. Proteksi backend (explicit mapping, tanpa overposting)

| Endpoint | Menulis | Tidak pernah menulis | Bila klien mengirim property di luar kewenangan |
| --- | --- | --- | --- |
| `inventory-locations` POST/PUT | Kode, nama, tipe, grup, `IsPharmacyLocation` (turunan grup) | `StorageLocationType` dan semua parameter operasional | DTO `SaveInventoryLocationRequest` hanya punya 4 field; property lain tidak terikat (diabaikan oleh model binding) |
| `drug-storage-locations/{id}` PUT | Parameter operasional di §1 | `StorageLocationCode`, `StorageLocationName`, `LocationGroupName`, `IsPharmacyLocation`, `InventoryLocationType` | Nama/grup/`IsPharmacyLocation` **sama** dengan nilai tersimpan → diterima dan diabaikan (klien lama mengirim ulang nilai yang dimuat). **Berbeda** → **400**, `errors.code = "IDENTITY_READ_ONLY"`, pesan mengarahkan ke menu Lokasi Persediaan. Nama/grup kosong dianggap tidak dikirim. `InventoryLocationType` tidak ada di DTO |
| `drug-storage-locations` POST | Semua field lama (kompatibilitas) | `InventoryLocationType` | Halaman create frontend sudah dialihkan ke Lokasi Persediaan. Endpoint dipertahankan untuk klien lain; lokasi yang dibuat lewat jalur ini tampil "Belum diklasifikasikan". **Gap:** endpoint ini masih menggabungkan identitas dan routing — rekomendasi: batasi atau hentikan setelah seluruh pemanggil diperiksa (REQUIRES_CONFIRMATION) |

Alasan memilih "tolak bila berbeda" (bukan "abaikan diam-diam"): perubahan identitas yang dikirim tidak hilang tanpa pemberitahuan, sementara klien lama yang mengirim ulang nilai tersimpan tetap berfungsi.

`GET drug-storage-locations/{id}` menambah `inventoryLocationType` (baca saja) agar halaman Konfigurasi Operasional dapat menampilkan identitas lengkap.

## 3. Nilai routing yang terverifikasi di source

Diterima: `DrugStorageLocationController.AllowedStorageLocationTypes` = `General`, `MainWarehouse`, `Pharmacy`, `Clinic`, `Emergency`, `OperatingRoom`, `ColdStorage`, `NarcoticStorage`, `Quarantine`.

| Pemakai | Nilai yang dibaca | Perilaku |
| --- | --- | --- |
| `PharmacyDepotRoutingService` — IGD | `emergency` (huruf kecil) + `ServiceUnitId` pasien | Depo IGD |
| `PharmacyDepotRoutingService` — Rawat Inap | `pharmacy` + `ServiceUnitId` pasien | Depo rawat inap |
| `PharmacyDepotRoutingService` — Rawat Jalan | **tidak membaca `StorageLocationType`**; memakai `ClinicId` lalu `ServiceUnitId` | Lihat §4 |
| Semua jalur di atas | Prasyarat: `IsPharmacyLocation`, `IsAllowDispensing`, bukan `IsMainWarehouse`, bukan `IsQuarantineLocation`, aktif | Kandidat >1 → `PHA_ROUTE_AMBIGUOUS` |
| `OperatingRoomStockSourceService` | `Quarantine` (atau `IsQuarantineLocation`) | Ditolak sebagai sumber stok Kamar Operasi |
| `DrugStorageLocationSeeder`, entity default | `General` | Lokasi tanpa routing khusus |

`MainWarehouse`, `Clinic`, `OperatingRoom`, `ColdStorage`, `NarcoticStorage` tidak dibaca logika routing mana pun di source saat ini (hanya validasi dan tampilan).

## 4. Apakah `General` aman untuk lokasi baru

**Rawat Inap dan IGD:** aman — `General` tidak cocok dengan `pharmacy`/`emergency`.

**Rawat Jalan:** aman **selama `ClinicId` dan `ServiceUnitId` kosong**. Lokasi baru dari form Lokasi Persediaan tidak mengisi keduanya, jadi tidak menjadi kandidat. Namun begitu Konfigurasi Operasional mengisi Klinik/Unit Layanan pada lokasi Grup Farmasi (dengan `IsAllowDispensing` bawaan `true`), lokasi itu **langsung menjadi kandidat depo Rawat Jalan walaupun routing-nya `General`**, dan dapat memicu `PHA_ROUTE_AMBIGUOUS` bila sudah ada depo lain di klinik/unit yang sama. Ini perilaku routing existing (bukan perubahan pekerjaan ini) dan dicatat sebagai risiko operasional; mitigasi: atur `IsAllowDispensing`/unit dengan sengaja di Konfigurasi Operasional, dan uji UAT-LOC-10/16. Perubahan aturan routing Rawat Jalan di luar lingkup (REQUIRES_CONFIRMATION bila ingin `StorageLocationType` ikut disaring).

## 5. Aturan yang diterapkan

1. Form Lokasi Persediaan tidak pernah menulis `StorageLocationType`; mengubah identitas tidak mengubah routing.
2. Konfigurasi Operasional tidak pernah menulis identitas; mengubah routing tidak mengubah identitas.
3. Default `Pharmacy` dicabut; lokasi baru `General`.
4. Routing tidak ditetapkan dari nama, tipe, atau grup.
5. Konfigurasi Operasional lokasi lama yang belum diklasifikasikan tetap dapat disimpan tanpa memaksa klasifikasi.

## 6. Permission

| Aksi | Izin existing | Catatan |
| --- | --- | --- |
| Melihat Lokasi Persediaan | `DrugStorageLocation:Read` | |
| Menambah lokasi | `DrugStorageLocation:Create` | |
| Mengubah identitas lokasi | `DrugStorageLocation:Update` | |
| Mengubah Konfigurasi Operasional (termasuk routing) | **`DrugStorageLocation:ConfigureOperation`** (baru, FIN-19) | |
| Status aktif/nonaktif | `DrugStorageLocation:Update` | |

**FIN-19/20 (selesai):** Konfigurasi Operasional kini memakai izin khusus `DrugStorageLocation:ConfigureOperation` (PUT `drug-storage-locations/{id}`; POST dengan routing selain `General` **atau** dengan Unit Layanan/Klinik terisi — keduanya menentukan pemilihan depo). Pemegang `Update` saja hanya dapat mengubah identitas. Izin baru **wajib diberikan** di Akses Role kepada peran yang selama ini mengatur lokasi, karena PUT tidak lagi menerima `Update`. Tombol frontend mengikuti izin, tetapi proteksi utamanya backend.

## 7. Kompatibilitas klien lama

| Klien | Dampak |
| --- | --- |
| Halaman Konfigurasi Operasional (frontend ini) | Mengirim ulang nilai identitas yang dimuat (field baca-saja) → diterima |
| Klien lain yang memanggil `PUT drug-storage-locations/{id}` dan mengubah nama/grup | Sekarang 400 `IDENTITY_READ_ONLY`. Pemeriksaan source frontend: satu-satunya pemanggil adalah halaman Konfigurasi Operasional |
| Klien yang tidak mengirim `isPharmacyLocation` | Nilai bawaan DTO `true`; pada lokasi Grup Umum akan ditolak 400. Klien wajib mengirim nilai yang dimuat |

## 8. Contoh

| Lokasi | Tipe | Grup | Routing |
| --- | --- | --- | --- |
| Depo Rawat Inap | Depo | Farmasi | Tetap nilai existing (mis. `Pharmacy`) |
| Depo IGD | Depo | Farmasi | Tetap nilai existing (mis. `Emergency`) |
| Lokasi karantina | sesuai keputusan pemetaan | sesuai keputusan | Tetap `Quarantine` bila memang dikonfigurasi begitu |
| Depo baru dari form | Depo | Farmasi | `General` sampai diatur di Konfigurasi Operasional |

Contoh di atas menjelaskan aturan, bukan data aktual.

## 9. FIN-23 — Lokasi baru tidak otomatis menjadi kandidat depo

Lokasi baru dari form Lokasi Persediaan dibuat dengan `IsAllowDispensing = false` (field existing). Semua jalur routing depo (Rawat Jalan, IGD, Rawat Inap) mensyaratkan `IsAllowDispensing`, begitu juga sumber stok Kamar Operasi, Optik, dispensing, dan pemakaian obat. Akibatnya lokasi baru tidak dapat menerima resep walaupun Klinik/Unit Layanan diisi, sampai petugas berizin `ConfigureOperation` mengaktifkan "Boleh Dispensing". Risiko pada §4 tertutup untuk lokasi baru. Lokasi existing dan `PharmacyDepotRoutingService` tidak diubah; tidak ada tabel baru.
