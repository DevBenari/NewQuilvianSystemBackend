# 02 — Laporan Implementasi

**Tanggal:** 1 Desember 2026
**Repository:**

| Repo | Lokasi | Branch | HEAD saat dikerjakan | Status |
| --- | --- | --- | --- | --- |
| Backend | `C:\tmp\phm` | `Ikbal` | `e882e0cf` (sudah sinkron dengan `QuilvianIntegrationBackend`) | Perubahan lokal, belum di-commit |
| Frontend | `QuilvianSystemFrontendDev` | `Ikbalv2` | `54f39b48a` (sudah sinkron dengan `QuilvianIntegrationFrontend`) | Perubahan lokal, belum di-commit; termasuk perubahan sebelumnya "Logistik dipindah ke bagian Perusahaan" |

## 1. Ringkasan

- **Lokasi Persediaan:** Tipe menjadi kolom `InventoryLocationType` pada `MstDrugStorageLocation`; tabel profil dihapus dari source; routing `StorageLocationType` tidak disentuh dan default `Pharmacy` dicabut; data lama tampil "Belum diklasifikasikan"; routing diatur lewat Konfigurasi Operasional (form lokasi existing).
- **Master Persediaan:** Produsen dan Bentuk Sediaan (Many-to-One), Generik dan Rute (Many-to-Many) tersimpan bersama data obat; form dan detail memakai master, teks lama tetap ada dan diberi label.
- **Resep racikan:** instruksi peracikan Many-to-Many dengan snapshot dan urutan (`PhmPrescriptionCompoundInstruction`, FIN-13/14); kolom teks existing menjadi catatan bebas.
- **Lokasi:** Konfigurasi Operasional tidak dapat mengubah identitas lokasi (frontend + backend, FIN-15).
- **LatinCode:** tanpa seed; template validasi (BLOCKED_VALIDATION).
- **Dokumentasi:** keputusan, ERD, pemetaan, routing, LatinCode, migrasi, regresi, UAT.

## 2. Perubahan backend

| Status | Berkas | Isi |
| --- | --- | --- |
| Ubah | `Areas/HealthServices/MasterData/Models/MstDrugStorageLocation.cs` | Kolom `InventoryLocationType` |
| Ubah | `Repositories/Configurations/HealthServices/MstDrugStorageLocationConfiguration.cs` | Panjang 20, check constraint, index |
| Ubah | `Areas/HealthServices/MasterData/Models/MstDrug.cs` | `ManufacturerId`, `DosageFormId`, navigasi, koleksi penghubung |
| Ubah | `Repositories/Configurations/HealthServices/MstDrugConfiguration.cs` | FK Restrict + index |
| Ubah | `Areas/HealthServices/MasterData/DTOs/DrugDtos.cs` | Request: `ManufacturerId`, `DosageFormId`, `GenericIds`, `MedicationRouteIds`. Detail: referensi farmasi |
| Ubah | `Areas/HealthServices/MasterData/Services/DrugRegistrationService.cs` | Validasi + penerapan referensi di dalam transaksi create |
| Ubah | `Areas/HealthServices/MasterData/Controllers/DrugController.cs` | Validasi + penerapan saat update; isi referensi di detail |
| Ubah | `Repositories/ApplicationDbContext.cs` | DbSet 5 master + 2 penghubung; DbSet profil dihapus |
| Ubah | `Program.cs` | Registrasi 6 service master (pengerjaan sebelumnya) |
| Baru | `Models/MstDrugGeneric.cs`, `Models/MstDrugMedicationRoute.cs` + konfigurasinya | Penghubung Many-to-Many |
| Baru | `Services/DrugPharmacyReferenceService.cs` | Validasi, sinkron penghubung (soft delete), isi detail |
| Ubah (ditulis ulang) | `Services/InventoryLocationService.cs`, `Controllers/InventoryLocationController.cs`, `DTOs/InventoryLocationDtos.cs` | Memakai kolom baru; `routingType` baca-saja; `unclassifiedCount`; saringan `UNCLASSIFIED`; 503 bila kolom belum ada |
| Hapus | `Models/MstInventoryLocationProfile.cs`, `Configurations/.../MstInventoryLocationProfileConfiguration.cs` | Tidak pernah dimigrasi/di-commit |
| Tetap | 5 master farmasi (model, konfigurasi, DTO, service, controller) dan `MasterDataSchemaGuard` | Dari pengerjaan sebelumnya |
| Baru | `docs/module-blueprints/logistik/master-inventory-finishing/01..09` | Dokumentasi ini |

## 3. Penanganan entity profil

`MstInventoryLocationProfile` terbukti belum pernah dimigrasi (tidak ada di snapshot), belum di-commit, tidak punya data, dan hanya dipakai Lokasi Persediaan. Implementasinya dihapus seluruhnya; logika dipindah ke kolom entity lokasi. Endpoint `inventory-locations` dipertahankan sebagai kontrak frontend.

## 4. API endpoint dan kontrak

| Endpoint | Perubahan |
| --- | --- |
| `GET/POST/PUT/PATCH api/v1/health-services/master-data/inventory-locations` | Tetap; respons menambah `routingType`; metadata menambah `unclassifiedCount`; `type`/`group` menerima `UNCLASSIFIED` |
| `POST api/v1/health-services/master-data/drugs`, `PUT .../drugs/{id}` | Request menambah `manufacturerId`, `dosageFormId`, `genericIds`, `medicationRouteIds` (opsional; daftar `null` = tidak diubah, `[]` = lepaskan semua) |
| `GET .../drugs/{id}` | Respons menambah `manufacturerId`, `manufacturer`, `dosageFormId`, `dosageFormReference{id,code,name,latinCode,isActive}`, `generics[]`, `medicationRoutes[]`, `isPharmacyReferenceAvailable` |
| 5 master farmasi `.../{generics,manufacturers,dosage-forms,compounding-instructions,medication-routes}` | Tetap (dari pengerjaan sebelumnya) |
| `PUT .../drug-storage-locations/{id}` | Tidak diubah; dipakai sebagai Konfigurasi Operasional |

Tidak ada endpoint duplikat. Izin: `Drug` (existing) untuk Master Persediaan, `DrugStorageLocation` (existing) untuk Lokasi, lima izin master farmasi dari pengerjaan sebelumnya.

## 5. Perubahan frontend

| Berkas | Isi |
| --- | --- |
| `components/view/health-services/master-data/inventory-location/inventory-location-view.jsx` | Label/saringan "Belum diklasifikasikan", jumlah lokasi belum diklasifikasikan, tombol Konfigurasi Operasional, pesan BLOCKED_SCHEMA kolom |
| `lib/services/.../inventory-location.service.js`, `lib/constants/.../pharmacy-master-reference-constants.js` | Kontrak baru, konstanta `UNCLASSIFIED`, URL Konfigurasi Operasional |
| `app/.../drug-storage-locations/[slug]/update/page.jsx` | Dipulihkan sebagai Konfigurasi Operasional (form existing) |
| `components/view/.../drug-storage-locations/add/...form-view.jsx` | Label Konfigurasi Operasional |
| `lib/hooks/.../drug/use-master-data-drug-editor.jsx` | Field Produsen, Bentuk Sediaan, LatinCode (info), Generik & Rute (multi-select); opsi dari master aktif; teks lama berlabel |
| `components/features/health-services/master-data/pharmacy-reference-multi-select.jsx` | Multi-select dari `FilterSelect` + `BaseButton` |
| `components/view/.../base-view/health-services-master-data-editor-view.jsx` | Meneruskan `renderField` opsional |
| `utils/.../drug-utils.jsx`, `lib/constants/.../drug-constants.jsx` | Form & payload referensi farmasi |
| `utils/.../drug-detail-rows.jsx` | Bagian Informasi Farmasi; teks lama dibedakan |
| `components/features/.../prescription-workspace/compounding-instruction-picker.jsx`, `prescription-compound-editor.jsx`, `utils/.../compounding-instruction-utils.js` | Pemilih instruksi peracikan → kolom teks existing |
| `style/.../pharmacy-master-reference.module.css` | Gaya multi-select dan label teks lama |
| `tests/unit/pharmacy-master-data.test.mjs`, `tests/unit/master-data-sidebar-grouping.test.mjs` | Uji baru; ekspektasi grup Farmasi |

## 6. Integrasi resep racikan (FIN-08 → FIN-13/14)

FIN-08 semula menyisipkan teks dari master ke kolom `CompoundingInstruction`. Keputusan 06 menggantinya dengan relasi terstruktur (§10). Picker teks dihapus; kolom teks tetap ada sebagai catatan bebas dan sumber instruksi resep lama. **Status FIN-08 kini COMPLETED_STATIC_VERIFIED** (integrasi referensial tersedia dan diperiksa statis).

## 7. Status FIN-01 s.d. FIN-18

| Task | Pekerjaan | Kode | Runtime | Blocker |
| --- | --- | --- | --- | --- |
| FIN-01 | Entity Lokasi | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-02 | Pemetaan lokasi | COMPLETED_STATIC_VERIFIED (template & aturan) | NOT_RUN | Data aktual & verifikator |
| FIN-03 | Pemisahan routing | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-04..07 | Generik, Produsen, Bentuk Sediaan, Rute | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi, izin |
| FIN-08 | Instruksi Peracikan | COMPLETED_STATIC_VERIFIED (lewat FIN-13/14) | BLOCKED_SCHEMA | Migrasi, LatinCode |
| FIN-09 | LatinCode | COMPLETED_STATIC_VERIFIED (template, tanpa seed) | BLOCKED_VALIDATION | Validasi apoteker |
| FIN-10 | Integrasi FE–BE | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-11 | Regresi | COMPLETED_STATIC_VERIFIED | NOT_RUN | Build & UAT |
| FIN-12 | Migrasi, dokumen, UAT | COMPLETED_STATIC_VERIFIED | NOT_RUN | Build & UAT |
| FIN-13 | Entity & relasi M:N instruksi racikan | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-14 | Integrasi FE/BE resep racikan (snapshot, urutan) | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi, build |
| FIN-15 | Pemisahan Identitas vs Konfigurasi Operasional | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi; gap izin (REQUIRES_CONFIRMATION) |
| FIN-16 | Transisi & pemetaan bertahap | COMPLETED_STATIC_VERIFIED (rencana, gerbang, inventaris) | NOT_RUN | Data aktual |
| FIN-17 | Validasi statis & regresi | COMPLETED_STATIC_VERIFIED | NOT_RUN | Build backend |
| FIN-18 | Dokumentasi, migrasi, rollback, UAT | COMPLETED_STATIC_VERIFIED | NOT_RUN | — |
| FIN-19 | Permission Konfigurasi Operasional | COMPLETED_STATIC_VERIFIED | BLOCKED_PERMISSION | Grant `DrugStorageLocation:ConfigureOperation` |
| FIN-20 | Endpoint legacy + validasi kewenangan routing | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi, grant izin |
| FIN-21 | Cegah duplikasi + DescriptionSnapshot | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-22 | Instruksi terstruktur pada template racikan | COMPLETED_STATIC_VERIFIED (BE penuh; FE: pratinjau & peringatan, template dibuat dari resep) | BLOCKED_SCHEMA | Migrasi |
| FIN-23 | Routing Rawat Jalan: lokasi baru bukan kandidat depo | COMPLETED_STATIC_VERIFIED | BLOCKED_SCHEMA | Migrasi |
| FIN-24 | Kompatibilitas aplikasi lama (teks gabungan) | COMPLETED_STATIC_VERIFIED | NOT_RUN | Build, UAT |

## 8. Blocker

| Jenis | Isi |
| --- | --- |
| BLOCKED_SCHEMA | Migration 8 tabel, 3 kolom, 8 FK, 20 index, 2 check (07), dirilis bersamaan dengan aplikasi |
| BLOCKED_VALIDATION | LatinCode tervalidasi apoteker (06) |
| BLOCKED_PERMISSION | Izin lima master farmasi di Akses Role |
| BLOCKED_BUILD_VERIFICATION | `dotnet build`, uji backend (BE-RAC/BE-LOC di 08), `npm run build` — butuh izin |
| BLOCKED_UAT | UAT DEV 51 skenario (09) dan pemeriksaan browser |
| REQUIRES_CONFIRMATION | (1) izin terpisah untuk routing; (2) nasib `POST drug-storage-locations` (masih menggabungkan identitas & routing); (3) pengulangan instruksi sama per racikan; (4) `DescriptionSnapshot`; (5) relasi instruksi terstruktur pada template; (6) aturan routing Rawat Jalan yang tidak menyaring `StorageLocationType`; (7) kapan `InventoryLocationType` NOT NULL dan kapan kolom teks lama dihentikan |

## 9. Batas verifikasi

Semua status kode di atas berdasar pemeriksaan statis, uji unit frontend terisolasi, dan ESLint. Backend belum dikompilasi; tidak ada migrasi, deployment, maupun UAT yang dijalankan. Tidak ada klaim build, runtime, atau UAT berhasil.

## 10. FIN-13 & FIN-14 — Instruksi Peracikan terstruktur

**Audit jalur resep:**

| Jalur | Komponen | Perlakuan |
| --- | --- | --- |
| Buat/ubah draft (utama) | `PrescriptionWorkspaceService.AutosaveAsync` → `UpsertCompoundAsync` (transaksi) | Validasi + sinkron instruksi |
| Buat/ubah racikan langsung | `PrescriptionCompoundController` POST/PUT | Validasi + sinkron instruksi |
| Detail | `GET workspace` (dipakai editor & detail resep), `GET prescription-compounds/{id}` | Memuat snapshot (dijaga BLOCKED_SCHEMA) |
| Template dari resep | `PrescriptionTemplateService.CreateFromPrescriptionAsync` | Teks kompatibilitas dari snapshot + catatan |
| Terapkan template | `PrescriptionTemplateService.ApplyAsync` | Teks saja; tidak membuat relasi otomatis |
| Salinan resep | `PrescriptionCopyService` | Tidak membaca instruksi racikan (existing, tidak diubah) |
| Finalisasi, verifikasi Farmasi, dispensing | — | Tidak membaca kolom instruksi; tidak diubah |
| Lifecycle | `PrescriptionAggregateService.EnsureEditableAsync` | Dipanggil sebelum setiap perubahan |

**Kontrak:** request `compoundingInstructions: [{ compoundingInstructionId, sequence }]` — tidak dikirim = tidak diubah; `[]` = lepaskan semua; berisi = susunan lengkap. Response `compoundingInstructions: [{ id, compoundingInstructionId, latinCodeSnapshot, instructionNameSnapshot, sequence, isMasterActive }]` + `isStructuredInstructionAvailable`.

**Sumber kebenaran:** instruksi master → penghubung (snapshot); catatan manual → `CompoundingInstruction`; resep lama → `CompoundingInstruction` (tidak dianggap terhubung). Teks legacy **tidak** disusun otomatis ke kolom racikan agar tidak terjadi duplikasi dan catatan manual tidak tertimpa; teks kompatibilitas hanya dibuat untuk template.

**Tidak diubah:** perhitungan dosis, jumlah bahan, Signa, harga, dispensing, pengurangan stok.

## 11. FIN-15 — Pemisahan kewenangan Lokasi

Lihat 05. Ringkas: `PUT drug-storage-locations/{id}` tidak lagi menulis nama/grup/`IsPharmacyLocation`; nilai berbeda → 400 `IDENTITY_READ_ONLY`. `GET drug-storage-locations/{id}` menambah `inventoryLocationType`. Frontend menampilkan identitas baca-saja. Temuan: routing Rawat Jalan tidak menyaring `StorageLocationType` (05 §4).

## 12. FIN-16..18

Rencana transisi 6 fase, gerbang 11 butir, rekomendasi constraint, dan inventaris dependency legacy di 04. Inventaris migrasi dihitung ulang dan rollback dievaluasi ulang di 07 (rollback aplikasi aman secara teknis, tidak aman secara informasi untuk racikan baru → skrip teks kompatibilitas, tanpa drop). Regresi di 08; UAT 51 skenario di 09.

## 13. Perubahan file FIN-13..16

**Backend**

| Status | Berkas | Alasan |
| --- | --- | --- |
| Baru | `Areas/HealthServices/PharmacyManagement/Models/PhmPrescriptionCompoundInstruction.cs` | Penghubung M:N + snapshot + Sequence |
| Baru | `Repositories/Configurations/HealthServices/PhmPrescriptionCompoundInstructionConfiguration.cs` | FK, index, check |
| Baru | `Areas/HealthServices/PharmacyManagement/DTOs/PrescriptionCompoundInstructionDtos.cs` | Request/response instruksi |
| Baru | `Areas/HealthServices/PharmacyManagement/Services/PrescriptionCompoundInstructionService.cs` | Validasi, sinkron, baca (dijaga), teks kompatibilitas |
| Ubah | `.../Models/PhmPrescriptionCompound.cs` | Navigasi `Instructions` |
| Ubah | `Repositories/ApplicationDbContext.cs` | DbSet penghubung |
| Ubah | `.../DTOs/PrescriptionCompoundDtos.cs`, `.../DTOs/PrescriptionWorkspaceDtos.cs` | Field request/response |
| Ubah | `.../Services/PrescriptionWorkspaceService.cs` | Autosave & GET workspace |
| Ubah | `.../Controllers/PrescriptionCompoundController.cs` | Create/Update/Detail |
| Ubah | `.../Services/PrescriptionTemplateService.cs` | Teks kompatibilitas template |
| Ubah | `Areas/HealthServices/MasterData/Controllers/DrugStorageLocationController.cs` | Proteksi identitas; `inventoryLocationType` di detail |
| Ubah | `Areas/HealthServices/MasterData/DTOs/DrugStorageLocationDtos.cs` | `InventoryLocationType` baca-saja |
| Ubah | `docs/.../master-inventory-finishing/01..09` | Dokumentasi |

**Frontend**

| Status | Berkas | Alasan |
| --- | --- | --- |
| Baru | `src/components/features/health-services/pharmacy-management/prescription-workspace/compounding-instruction-list.jsx` | Daftar instruksi + urutan |
| Baru | `src/utils/health-services/master-data/inventory-location-identity-utils.js` | Identitas baca-saja |
| Baru | `tests/unit/prescription-compound-instruction.test.mjs` | 10 uji |
| Hapus | `.../prescription-workspace/compounding-instruction-picker.jsx` | Digantikan keputusan 06 (belum pernah di-commit) |
| Ubah | `src/utils/health-services/pharmacy-management/compounding-instruction-utils.js` | Util daftar terstruktur |
| Ubah | `.../prescription-workspace/prescription-compound-editor.jsx` | Daftar + catatan tambahan |
| Ubah | `src/utils/health-services/pharmacy-management/prescription-workspace-utils.js` | Normalisasi & payload |
| Ubah | `src/components/view/health-services/pharmacy-management/prescription-list/prescription-list-detail-page.jsx` | Tampilan snapshot |
| Ubah | `src/lib/hooks/health-services/master-data/drug-storage-location/use-master-data-drug-storage-locations-editor.jsx` | Identitas baca-saja |
| Ubah | `src/components/view/health-services/master-data/base-view/health-services-master-data-editor-view.jsx` | Meneruskan `afterHero` opsional |
| Ubah | `tests/unit/pharmacy-master-data.test.mjs` | Uji picker diganti (requirement berubah) |

## 14. FIN-19..24

| Task | Perubahan |
| --- | --- |
| FIN-19 | Aksi izin baru `DrugStorageLocation:ConfigureOperation` (dideklarasikan lewat `AccessAction` pada PUT, jadi masuk katalog izin). Tombol "Konfigurasi Operasional" di frontend hanya tampil untuk pemegang izin ini |
| FIN-20 | Endpoint tetap. `PUT drug-storage-locations/{id}` kini mewajibkan `ConfigureOperation` (sebelumnya `Update`). `POST drug-storage-locations` dengan routing selain `General` mewajibkan `ConfigureOperation` (403 `ROUTING_PERMISSION_REQUIRED`). Pemegang `Update` saja tetap dapat mengubah identitas lewat Lokasi Persediaan |
| FIN-21 | Duplikasi dicegah di validasi service + index unik bersaring (sudah ada); `DescriptionSnapshot` (nullable, 500) ditambahkan pada snapshot resep |
| FIN-22 | Tabel `PhmPrescriptionTemplateCompoundInstruction` (Id master + Sequence, tanpa snapshot karena template bukan dokumen historis). Simpan template: validasi master aktif, tanpa kembar. Buat template dari resep: membawa instruksi yang masternya masih aktif. Terapkan template: hanya master aktif dipasang (snapshot dibuat di resep), yang nonaktif dilaporkan di `skippedInstructions`. Frontend: pratinjau template menampilkan instruksi; pesan setelah menerapkan menyebut instruksi yang dilewati. Editor template Rawat Inap/IGD tidak punya field instruksi peracikan sejak awal — **tidak ditambahkan** (di luar requirement) |
| FIN-23 | Lokasi baru dari Lokasi Persediaan dibuat dengan `IsAllowDispensing = false` (field existing). Routing Rawat Jalan/IGD/Rawat Inap, Kamar Operasi, Optik, dispensing, dan pemakaian obat sudah mensyaratkan `IsAllowDispensing`, sehingga lokasi baru bukan kandidat depo sampai diaktifkan di Konfigurasi Operasional. Lokasi existing tidak berubah. Tanpa tabel baru, tanpa perubahan `PharmacyDepotRoutingService` |
| FIN-24 | Kolom teks `CompoundingInstruction` (resep dan template) menyimpan teks gabungan: instruksi terstruktur urut Sequence ("LatinCode — Nama", dipisah "; ") lalu catatan manual. Aplikasi lama membaca seluruh informasi. Aplikasi baru mengembalikan catatan manual dengan mencocokkan awalan; bila tidak cocok (teks diubah aplikasi lama atau nama master template berubah), seluruh teks tampil sebagai catatan — tidak ada informasi yang hilang. Gabungan > 1000 karakter ditolak 400 (tidak dipotong diam-diam) |

**Tertunda/didokumentasikan:** editor template Rawat Inap/IGD tanpa instruksi peracikan; halaman Konfigurasi Operasional belum menyembunyikan form untuk pengguna tanpa izin (backend menolak 403 saat simpan, pesan tampil di form).

## 15. Review persiapan testing (setelah FIN-24)

Perbaikan dari review (tanpa fitur baru):

| Temuan | Perbaikan |
| --- | --- |
| `POST drug-storage-locations` tanpa `ConfigureOperation` masih bisa membuat lokasi farmasi ber-Klinik/Unit Layanan dengan routing `General` (langsung menjadi kandidat depo Rawat Jalan) | POST kini wajib `ConfigureOperation` bila routing ≠ `General` **atau** Unit Layanan/Klinik diisi |
| Dual-write: nama master berubah setelah template disimpan → teks instruksi bisa tergandakan saat template diterapkan | `TryExtractManualNote`; bila teks tidak cocok susunan, teks template dipakai apa adanya |
| Dual-write: teks resep diubah aplikasi lama → buat template dari resep bisa menggandakan instruksi | Teks dibawa utuh tanpa instruksi terstruktur |
| Dual-write: catatan yang sudah diawali teks instruksi | `ComposeLegacyText` tidak menggandakan awalan yang sama |

Jalur yang menulis `StorageLocationType`: hanya POST (dijaga) dan PUT (`ConfigureOperation`) `drug-storage-locations`. PATCH status (`Update`) hanya mengubah `IsActive`; `inventory-locations` tidak menulis routing.

## 16. Daftar commit

**Backend (`Ikbal`)** — 20 berkas diubah, 40 berkas kode baru + 9 dokumen:
- Diubah: `Program.cs`, `Repositories/ApplicationDbContext.cs`, `Repositories/Configurations/HealthServices/{MstDrugConfiguration,MstDrugStorageLocationConfiguration}.cs`, `Areas/HealthServices/MasterData/{Controllers/DrugController,Controllers/DrugStorageLocationController,DTOs/DrugDtos,DTOs/DrugStorageLocationDtos,Models/MstDrug,Models/MstDrugStorageLocation,Services/DrugRegistrationService}.cs`, `Areas/HealthServices/PharmacyManagement/{Controllers/PrescriptionCompoundController,Controllers/PrescriptionTemplateController,DTOs/PrescriptionCompoundDtos,DTOs/PrescriptionTemplateDtos,DTOs/PrescriptionWorkspaceDtos,Models/MstPrescriptionTemplateCompound,Models/PhmPrescriptionCompound,Services/PrescriptionTemplateService,Services/PrescriptionWorkspaceService}.cs`.
- Baru: 5 master farmasi (model, konfigurasi, DTO, service, controller = 25 berkas); `MstDrugGeneric`, `MstDrugMedicationRoute`, `PhmPrescriptionCompoundInstruction`, `PhmPrescriptionTemplateCompoundInstruction` (model + konfigurasi = 8); `InventoryLocationController/Service/Dtos`, `DrugPharmacyReferenceService`, `MasterDataSchemaGuard`, `PrescriptionCompoundInstructionService`, `PrescriptionCompoundInstructionDtos` (7); `docs/module-blueprints/logistik/master-inventory-finishing/01..09`.
- **Jangan di-commit:** `SeedData/ICD10/*`, `Storage/uploads/*`. Tidak ada file migration.

**Frontend (`Ikbalv2`)** — 28 berkas diubah, 18 berkas baru (termasuk perubahan "Logistik ke Perusahaan" di `menu-items.jsx`):
- Diubah: halaman `drug-storage-locations/*` (5), `drug/*` (2 halaman + 3 view), `prescription-compound-editor.jsx`, `prescription-template-dialog.jsx`, `health-services-master-data-editor-view.jsx`, form & detail view lokasi lama, `prescription-list-detail-page.jsx`, `drug-constants.jsx`, hook editor lokasi & obat, `use-doctor-prescription.js`, `drug-detail-rows.jsx`, `drug-utils.jsx`, `prescription-workspace-utils.js`, `menu-items.jsx`, 4 uji (`logistics-*`, `master-data-sidebar-grouping`).
- Baru: 5 halaman master farmasi, `pharmacy-reference-multi-select.jsx`, `compounding-instruction-list.jsx`, `inventory-location-view.jsx`, `pharmacy-master-reference-view.jsx`, konstanta/service/util master farmasi & lokasi, `inventory-location-identity-utils.js`, `compounding-instruction-utils.js`, CSS master farmasi, uji `pharmacy-master-data` dan `prescription-compound-instruction`.
- **Jangan di-commit:** `tests/e2e/zz-*`, `test-results/.last-run.json`.

Catatan: perubahan Logistik/Stock Opname sebelumnya sudah di-commit (`971af33a` / `8ab098477`); daftar ini hanya pekerjaan Master Persediaan, Master Farmasi, resep racikan, dan pemindahan menu.
