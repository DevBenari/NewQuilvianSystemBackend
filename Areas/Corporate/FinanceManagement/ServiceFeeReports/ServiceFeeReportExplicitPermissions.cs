using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;

// Fase 9 master plan (F02-BE-07): hak yang tidak menempel pada endpoint sendiri didaftarkan sebagai penanda supaya muncul di layar
// Akses Role. ReadPatientIdentity dan ReadPayeeIdentity membuka nama utuh (tanpa hak: tersamar); ReadFees membuka nilai hak jasa
// per baris transaksi. ReadFees pada tab Jasa Dokter ditegakkan di endpoint.
[assembly: AccessExplicitPermission(
    moduleCode: "CORPORATE_FINANCE_MANAGEMENT_SERVICE_FEE_REPORT",
    resourceName: "FinanceServiceFeeReport",
    actionName: "ReadPatientIdentity",
    displayName: "Read Patient Identity",
    accessType: AccessTypes.Read,
    Description = "Melihat nama dan nomor rekam medis pasien secara utuh pada laporan Periode dan Perhitungan Jasa; tanpa hak ini nama tersamar",
    SortOrder = 3)]
[assembly: AccessExplicitPermission(
    moduleCode: "CORPORATE_FINANCE_MANAGEMENT_SERVICE_FEE_REPORT",
    resourceName: "FinanceServiceFeeReport",
    actionName: "ReadPayeeIdentity",
    displayName: "Read Payee Identity",
    accessType: AccessTypes.Read,
    Description = "Melihat nama penerima jasa secara utuh pada tab Jasa Dokter; tanpa hak ini nama tersamar",
    SortOrder = 4)]
