using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;

// =====================================================================================
// Hak akses penanda sub-modul Kontrak & Pelaksanaan (PBJ-KP-PERM 1.0 bagian 1–2; PBJ-DEC-131; BE-PBJ-KP-004, bersama endpoint
// pertama resource ProcurementContract karena registry menolak penanda tanpa endpoint pada resource yang sama).
//
// SATU-SATUNYA deklarasi ProcurementContract : ReadAllUnits dan ProcurementContract : ReadPrice. Jangan disalin ke seeder,
// verifier, atau script SQL mana pun.
//
// Keduanya bukan izin endpoint, melainkan penyaring data:
// - ReadAllUnits: ProcurementDataScopeService menanyakannya untuk menjawab "pengguna ini melihat kontrak semua unit atau
//   hanya kontrak yang unit kontraknya memuat unit penempatannya". Contoh: Tim Pengadaan dicentang → melihat semua kontrak;
//   staf IGD tanpa centang → hanya kontrak yang memuat unit IGD.
// - ReadPrice: ProcurementContractService mengosongkan nilai kontrak, harga satuan, nilai barang, nilai tahap, dan nilai termin
//   bagi pengguna tanpa centang ini, serta menolak (403) pengisian termin dan nilai tahap. Contoh: pemeriksa memegang
//   ProcurementContract : Read tanpa ReadPrice → melihat jadwal dan barang tanpa nilai.
//
// Penanda ini membuat kemampuannya DAPAT DIBERIKAN lewat layar Akses Role, bukan otomatis diberikan.
// =====================================================================================

[assembly: AccessExplicitPermission(
    moduleCode: "CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT",
    resourceName: "ProcurementContract",
    actionName: "ReadAllUnits",
    displayName: "Read All Units Procurement Contract",
    accessType: AccessTypes.Read,
    Description = "Melihat SPK/kontrak seluruh unit, bukan hanya kontrak yang memuat unit penempatan sendiri",
    SortOrder = 10)]

[assembly: AccessExplicitPermission(
    moduleCode: "CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT",
    resourceName: "ProcurementContract",
    actionName: "ReadPrice",
    displayName: "Read Price Procurement Contract",
    accessType: AccessTypes.Read,
    Description = "Melihat dan mengisi nilai kontrak, harga satuan, nilai tahap jasa, dan nilai termin",
    SortOrder = 11)]
