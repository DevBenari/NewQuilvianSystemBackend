using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;

// BE-FIN-150, keputusan pemilik 4 Desember 2026: nama penerima jasa medis tersamar secara bawaan; hanya peran yang
// diberi FinanceMedicalServicePayable : ReadPayeeIdentity di layar Akses Role yang melihat nama utuh. Hak ini tidak
// menempel pada endpoint sendiri — dibaca FinanceMedicalServicePayablesController lewat HasAccessAsync pada daftar dan
// detail — sehingga didaftarkan sebagai penanda (lihat AccessExplicitPermissionAttribute).
[assembly: AccessExplicitPermission(
    moduleCode: "CORPORATE_FINANCE_MANAGEMENT_MEDICAL_SERVICE_PAYABLE",
    resourceName: "FinanceMedicalServicePayable",
    actionName: "ReadPayeeIdentity",
    displayName: "Read Payee Identity",
    accessType: AccessTypes.Read,
    Description = "Melihat nama penerima jasa medis secara utuh pada daftar dan detail utang jasa medis; tanpa hak ini nama tersamar",
    SortOrder = 3)]
