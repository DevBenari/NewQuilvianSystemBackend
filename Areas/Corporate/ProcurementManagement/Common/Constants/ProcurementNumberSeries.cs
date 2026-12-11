using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants
{
    /// <summary>
    /// Kunci deret nomor bisnis Pengadaan untuk <c>NumberSeriesAllocator</c> (PBJ-DEC-025 bagian
    /// yang tetap berlaku, PBJ-DEC-031). Nomor hanya dialokasikan Module Service; Count+1 atau
    /// Max+1 tidak dipakai (QBE-CODE-002, QBE-CODE-003).
    /// </summary>
    /// <remarks>
    /// Mengikuti invariant Platform <c>INV-PLT-004</c>: deret tidak pernah diulang, tanpa tahun
    /// di nomor. Contoh hasil: <c>PR-000031</c>, <c>RKB-000004</c>, <c>RPK-000002</c>,
    /// <c>KTL-000045</c>. Nomor dialokasikan saat dokumen diajukan, bukan saat draft; nomor dari
    /// transaksi yang gagal hangus dan tidak dipakai ulang (<c>DEC-PLT-008</c>).
    /// </remarks>
    public static class ProcurementNumberSeries
    {
        public const string ResetPolicy = NumberSeriesResetPolicies.Never;
        public const int SequenceDigits = 6;

        public const string PurchaseRequestSequenceKey = "PBJ_PR";
        public const string NeedPlanSequenceKey = "PBJ_NEED_PLAN";
        public const string PackagePlanSequenceKey = "PBJ_PACKAGE_PLAN";
        public const string ItemSequenceKey = "PBJ_ITEM";
        /// <summary>Usulan blokir/buka blokir vendor (BE-PBJ-VD-001). Contoh: <c>UBV-000003</c>.</summary>
        public const string VendorStatusRequestSequenceKey = "PBJ_VENDOR_STATUS";
        /// <summary>Paket pengadaan, dialokasikan saat persiapan pertama kali diajukan (BE-PBJ-PS-001). Contoh: <c>PKT-000012</c>.</summary>
        public const string PackageSequenceKey = "PBJ_PACKAGE";
        /// <summary>Permintaan penawaran, dialokasikan saat RFQ dikirim (BE-PBJ-PS-001). Contoh: <c>RFQ-000007</c>.</summary>
        public const string RfqSequenceKey = "PBJ_RFQ";

        // Kontrak dan pelaksanaan (BE-PBJ-KP-001; arsitektur kontrak-pelaksanaan bagian 9). Kontrak, SPK, dan addendum
        // bernomor saat pertama diajukan; pemeriksaan, BAST, dan NCR saat dicatat. Contoh: KTR-000001, SPK-000004,
        // ADD-000001, PMR-000010, BAST-000012, NCR-000003.
        public const string ContractSequenceKey = "PBJ_CONTRACT";
        public const string SpkSequenceKey = "PBJ_SPK";
        public const string ContractAddendumSequenceKey = "PBJ_CONTRACT_ADDENDUM";
        public const string InspectionSequenceKey = "PBJ_INSPECTION";
        public const string BastSequenceKey = "PBJ_BAST";
        public const string NonConformanceSequenceKey = "PBJ_NCR";

        public const string PurchaseRequestPrefix = "PR";
        public const string NeedPlanPrefix = "RKB";
        public const string PackagePlanPrefix = "RPK";
        public const string ItemPrefix = "KTL";
        public const string VendorStatusRequestPrefix = "UBV";
        public const string PackagePrefix = "PKT";
        public const string RfqPrefix = "RFQ";
        public const string ContractPrefix = "KTR";
        public const string SpkPrefix = "SPK";
        public const string ContractAddendumPrefix = "ADD";
        public const string InspectionPrefix = "PMR";
        public const string BastPrefix = "BAST";
        public const string NonConformancePrefix = "NCR";
    }
}
