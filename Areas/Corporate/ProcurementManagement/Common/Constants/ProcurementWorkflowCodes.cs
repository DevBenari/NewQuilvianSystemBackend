namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants
{
    /// <summary>
    /// Kode definisi dan kode kondisi mesin workflow bersama (Wfl) yang dipakai Pengadaan —
    /// <c>02-backend-architecture.md</c> bagian 8 (PBJ-DEC-007, 016, 019, 030).
    /// </summary>
    /// <remarks>
    /// Contoh: PR mendesak memakai definisi <c>PBJ-PR-MENDESAK</c>; PR yang nilai belinya melebihi
    /// sisa pagu mengirim kode kondisi <c>PBJ_OVER_BUDGET</c> sehingga langkah Direktur Keuangan
    /// ikut dibuat.
    /// </remarks>
    public static class ProcurementWorkflowCodes
    {
        public const string WorkflowCategory = "Procurement";

        public const string PurchaseRequestDefinition = "PBJ-PR";
        public const string UrgentPurchaseRequestDefinition = "PBJ-PR-MENDESAK";
        public const string NeedPlanDefinition = "PBJ-RKB";

        /// <summary>
        /// Kode langkah <c>PBJ-RKB</c> sebagai kontrak tahap rencana kebutuhan (PBJ-DEC-098): tahap dokumen dibaca dari
        /// kode langkah <c>Wfl</c> yang sedang berjalan, bukan dari status dokumen baru. Contoh: rencana
        /// <c>PENDING_APPROVAL</c> dengan langkah <c>PBJ-RKB-02</c> berjalan = tahap Review Keuangan.
        /// </summary>
        public const string NeedPlanHeadStep = "PBJ-RKB-01";
        public const string NeedPlanFinanceStep = "PBJ-RKB-02";
        public const string NeedPlanFinalStep = "PBJ-RKB-03";

        /// <summary>
        /// Bentuk kode langkah sesudah disunting admin di master Wfl: <c>WorkflowMasterDataSupport.NormalizeCode</c> mengganti
        /// karakter non-alfanumerik dengan <c>_</c> (BE-PBJ-015). Contoh: admin mengganti sumber penyetuju langkah 01 →
        /// kodenya menjadi <c>PBJ_RKB_01</c>. Kedua bentuk dianggap langkah yang sama.
        /// </summary>
        public const string NeedPlanHeadStepEdited = "PBJ_RKB_01";
        public const string NeedPlanFinanceStepEdited = "PBJ_RKB_02";
        public const string NeedPlanFinalStepEdited = "PBJ_RKB_03";

        /// <summary>Bentuk baku pembanding kode langkah: huruf besar, non-alfanumerik → <c>_</c>.</summary>
        public static string NormalizeStepCode(string? code) =>
            System.Text.RegularExpressions.Regex.Replace((code ?? string.Empty).Trim().ToUpperInvariant(), "[^A-Z0-9]+", "_").Trim('_');

        /// <summary>true bila dua kode menunjuk langkah yang sama, mis. <c>PBJ-RKB-01</c> dan <c>PBJ_RKB_01</c>.</summary>
        public static bool IsSameStep(string? left, string? right) =>
            left != null && right != null && NormalizeStepCode(left) == NormalizeStepCode(right);

        public const string PackagePlanDefinition = "PBJ-RPK";
        public const string BudgetDefinition = "PBJ-PAGU";

        // Manajemen vendor (BE-PBJ-VD-001; PBJ-DEC-021, PBJ-ASM-003): usulan blokir dan buka blokir.
        public const string VendorBlockDefinition = "PBJ-VND-BLOKIR";
        public const string VendorUnblockDefinition = "PBJ-VND-BUKA";

        // Pemilihan penyedia (BE-PBJ-PS-001; PBJ-DEC-072): persetujuan persiapan paket dan penetapan penyedia.
        public const string PackagePreparationDefinition = "PBJ-PKT-PERSIAPAN";
        public const string PackageAwardDefinition = "PBJ-PKT-PENETAPAN";

        // Kontrak dan pelaksanaan (BE-PBJ-KP-001; arsitektur kontrak-pelaksanaan bagian 8). Addendum yang menaikkan komitmen
        // melewati sisa pagu salah satu unit mengirim OverBudgetCondition (PBJ-DEC-116, 137). Penyelesaian tanpa NCR kritis
        // terbuka tidak lewat Wfl; PBJ-KTR-SELESAI hanya untuk pengecualian (PBJ-DEC-120, 121).
        public const string ContractDefinition = "PBJ-KTR";
        public const string ContractAddendumDefinition = "PBJ-KTR-ADD";
        public const string ContractTerminationDefinition = "PBJ-KTR-PUTUS";
        public const string ContractCompletionDefinition = "PBJ-KTR-SELESAI";

        public const string OverBudgetCondition = "PBJ_OVER_BUDGET";
        public const string OutOfPlanCondition = "PBJ_OUT_OF_PLAN";

        /// <summary>
        /// Metode paket dipilih di luar rentang HPS-nya dengan alasan (PBJ-DEC-068). Contoh: HPS Rp 42.750.000 tetapi
        /// Tim Pengadaan memilih Pembandingan Penawaran; langkah persetujuan tambahan ikut dibuat.
        /// </summary>
        public const string MethodOutOfRangeCondition = "PBJ_METHOD_OUT_OF_RANGE";

        /// <summary>
        /// Nilai penetapan melebihi HPS yang disetujui, dengan alasan (PBJ-DEC-073). Contoh: penetapan Rp 44.000.000
        /// untuk HPS Rp 42.750.000.
        /// </summary>
        public const string OverHpsCondition = "PBJ_OVER_HPS";
    }
}
