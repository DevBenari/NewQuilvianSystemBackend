# Tabel dan kolom master farmasi sudah dibuat lewat migration Accounting `AddAccountGroupLock`

| Field | Nilai |
|---|---|
| Untuk | BenariDev02 — pemilik pekerjaan *master persediaan* (commit `4f808a32` 1 Desember 2026 dan `5a5b5031` 2 Desember 2026; blueprint `logistik/master-inventory-finishing/`) |
| Dari | Rizki — pemilik modul Accounting |
| Tanggal | 3 Desember 2026 |
| Migration yang berlaku | `Migrations/20261203022621_AddAccountGroupLock.cs` (branch `rizkiG`; belum di-commit saat catatan ini ditulis) |
| Keputusan | Rizki, 3 Desember 2026 (pertanyaan pilihan saat `BE-ACC-FIN-002-01`): **perubahan skema master farmasi ikut `AddAccountGroupLock`, dan pemiliknya dikabari supaya tidak membuat migration sendiri untuk objek yang sama.** Pola sama dengan keputusan 1 Desember 2026 untuk `PhmStockOpname` (`logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md`) |

## 1. Apa yang terjadi

Model master farmasi masuk ke `QuilvianIntegrationBackend` lewat dua commit di atas **tanpa migration**, lalu
terbawa ke `rizkiG` lewat merge PR #399 (3 Desember 2026). EF Core selalu membandingkan **seluruh** model aplikasi
dengan snapshot, bukan per modul. Akibatnya, siapa pun yang membuat migration sesudah itu otomatis ikut membawa
perubahan farmasi.

Saat menyiapkan migration task Accounting `BE-ACC-FIN-002-01` (kunci grup akun per periode), pemeriksaan model
lawan snapshot menemukan selisih di luar dua tabel Accounting. Rizki memutuskan perubahan itu ikut dibuat, karena
menunggu migration terpisah akan menahan pekerjaan Accounting, dan objeknya sudah lengkap tertulis di rencana
pemiliknya.

## 2. Isi bagian farmasi di `AddAccountGroupLock`

Isinya dihasilkan EF dari model dan konfigurasi farmasi **tanpa disunting**, dan cocok satu per satu dengan
inventaris `logistik/master-inventory-finishing/07-MIGRATION-PLAN.md` bagian *Struktur yang belum ada di database*:

| Jenis | Isi di migration | Rencana pemilik |
|---|---|---|
| Tabel baru | `MstGeneric`, `MstManufacturer`, `MstDosageForm`, `MstCompoundingInstruction`, `MstMedicationRoute`, `MstDrugGeneric`, `MstDrugMedicationRoute`, `PhmPrescriptionCompoundInstruction`, `PhmPrescriptionTemplateCompoundInstruction` | 9 — cocok |
| Kolom baru, semua nullable tanpa default | `MstDrugStorageLocation.InventoryLocationType` (`varchar(20)`), `MstDrug.ManufacturerId`, `MstDrug.DosageFormId` (`uuid`) | 3 — cocok |
| Foreign key, semua `Restrict` | 10 | 10 — cocok |
| Index unik bersaring `"IsDelete" = false` | 9 | 9 — cocok |
| Total index farmasi | 22 | 22 — cocok |
| Check constraint | `CK_MstDrugStorageLocation_InventoryLocationType` (`NULL` atau `WAREHOUSE`/`DEPOT`/`UNIT`), `CK_PhmPrescriptionCompoundInstruction_Sequence`, `CK_PhmPrescriptionTemplateCompoundInstruction_Sequence` (`Sequence >= 1`) | 3 — cocok |
| `DROP`/`ALTER`/`RENAME` pada kolom lama | **Nol** | Rencana mensyaratkan nol — terpenuhi |

Bagian Accounting di migration yang sama: tabel `AccAccountGroupLock` dan `AccAccountGroupLockHistory` beserta FK
dan index-nya. Snapshot bertambah 11 entitas (1118 → 1129), nol entitas hilang.

**Satu selisih dari rencana pemilik:** Phase 1 rencana meminta migration farmasi **terpisah** dari migration modul
lain. Selisih ini akibat keputusan Rizki di atas; isinya tetap utuh dan dapat ditinjau di berkas migration.

## 3. Yang diminta dari pemilik

1. **Jangan membuat migration baru untuk objek di tabel bagian 2.** Sesudah `AddAccountGroupLock` masuk integration,
   tarik ke branch Anda; snapshot sudah memuat seluruh objek itu, sehingga `migrations add` berikutnya tidak membawanya
   lagi.
2. Bila Anda **sudah** membuat migration farmasi di branch sendiri dan belum masuk integration, buang bagian yang sama
   sebelum merge. Dua migration yang sama-sama menjalankan `CreateTable "MstGeneric"` membuat salah satunya gagal
   `42P07 relation already exists`, dan transaksinya ikut membatalkan isi lain di migration itu.
3. Langkah Phase 2 dan seterusnya di rencana Anda (pengisian data, rilis terkoordinasi) tetap milik Anda. Ingat
   peringatan rencana Anda sendiri: aplikasi yang memetakan kolom baru `MstDrug`/`MstDrugStorageLocation` gagal `42703`
   di database yang belum menerapkan migration ini.

## 4. Keadaan di DB dev Rizki

Isi migration diperiksa agent 3 Desember 2026 (bagian 2). Penerapan dengan `dotnet ef database update` dikerjakan
Rizki sesudah pemeriksaan itu; sesudah diterapkan, endpoint master farmasi di DB dev Rizki menemukan tabelnya.
