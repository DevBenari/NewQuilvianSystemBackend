namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants
{
    /// <summary>
    /// Jenis dokumen modul Pengadaan (BE-PBJ-002). Nilai yang sama dipakai sebagai
    /// <c>DocumentType</c> pada riwayat dan lampiran, serta sebagai <c>ReferenceType</c> pada
    /// instance workflow bersama (Wfl), sehingga satu dokumen dikenali dengan nama yang sama di
    /// seluruh sistem. Contoh: permintaan pengadaan PR-000031 tercatat sebagai <c>PBJ_PR</c>.
    /// </summary>
    public static class ProcurementDocumentTypes
    {
        /// <summary>Awalan seluruh jenis dokumen Pengadaan; dipakai penangan workflow untuk mengklaim dokumen.</summary>
        public const string Prefix = "PBJ_";

        public const string PurchaseRequest = "PBJ_PR";
        public const string NeedPlan = "PBJ_NEED_PLAN";
        public const string PackagePlan = "PBJ_PACKAGE_PLAN";
        public const string Budget = "PBJ_BUDGET";
        public const string Item = "PBJ_ITEM";

        // Manajemen vendor (BE-PBJ-VD-001; kamus data manajemen-vendor bagian 7).
        public const string Vendor = "PBJ_VENDOR";
        public const string VendorDocument = "PBJ_VENDOR_DOCUMENT";
        public const string VendorStatusRequest = "PBJ_VENDOR_STATUS";
        public const string VendorEvaluation = "PBJ_VENDOR_EVALUATION";

        // Pemilihan penyedia (BE-PBJ-PS-001; kamus data pemilihan-penyedia bagian 7). Contoh: paket PKT-000012
        // tercatat sebagai PBJ_PACKAGE, RFQ-000007 beserta penawarannya sebagai PBJ_RFQ, dan penetapan penyedianya
        // sebagai PBJ_PACKAGE_AWARD (juga sumber komitmen pagu).
        public const string Package = "PBJ_PACKAGE";
        public const string Rfq = "PBJ_RFQ";
        public const string PackageAward = "PBJ_PACKAGE_AWARD";

        // Kontrak dan pelaksanaan (BE-PBJ-KP-001; kamus data kontrak-pelaksanaan bagian 6). Contoh: SPK-000004 tercatat sebagai
        // PBJ_CONTRACT, addendumnya ADD-000001 sebagai PBJ_CONTRACT_ADDENDUM, pemeriksaan PMR-000010 sebagai PBJ_INSPECTION.
        // Contract masuk Known sejak BE-PBJ-KP-004 (riwayat kontrak draf); enam jenis lain sejak BE-PBJ-KP-005, bersama penyedia
        // aksesnya (ProcurementContractAccessProvider) dan aturan kategori arsip. Lampiran hanya diterima PBJ_CONTRACT,
        // PBJ_CONTRACT_ADDENDUM, PBJ_INSPECTION, dan PBJ_NCR; penyelesaian, pemutusan, dan BAST hanya membuka linimasa/riwayat.
        public const string Contract = "PBJ_CONTRACT";
        public const string ContractAddendum = "PBJ_CONTRACT_ADDENDUM";
        public const string ContractTermination = "PBJ_CONTRACT_TERMINATION";
        public const string ContractCompletion = "PBJ_CONTRACT_COMPLETION";
        public const string Inspection = "PBJ_INSPECTION";
        public const string Bast = "PBJ_BAST";
        public const string NonConformance = "PBJ_NCR";

        private static readonly HashSet<string> Known = new(StringComparer.Ordinal)
        {
            PurchaseRequest,
            NeedPlan,
            PackagePlan,
            Budget,
            Item,
            Vendor,
            VendorDocument,
            VendorStatusRequest,
            VendorEvaluation,
            Package,
            Rfq,
            PackageAward,
            Contract,
            ContractAddendum,
            ContractTermination,
            ContractCompletion,
            Inspection,
            Bast,
            NonConformance
        };

        /// <summary>Jenis dokumen yang dikenal sub-modul ini. Jenis lain ditolak (fail-closed).</summary>
        public static bool IsKnown(string? documentType) =>
            !string.IsNullOrWhiteSpace(documentType) && Known.Contains(documentType.Trim());
    }
}
