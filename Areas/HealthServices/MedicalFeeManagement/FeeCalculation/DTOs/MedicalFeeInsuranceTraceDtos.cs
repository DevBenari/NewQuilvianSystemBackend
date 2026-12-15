namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Jejak penjamin dan cakupan dari satu baris tagihan yang menjadi sumber jasa medis. Baca-saja: diturunkan saat dibaca
    /// dari kalkulasi Billing yang sudah terkunci, tidak disimpan di Medical Fee, dan tidak ikut menghitung jasa.
    /// <para>
    /// Cakupan penjamin (tagihan pasien) berbeda dari bagi hasil dokter: nilai dasar jasa tetap <c>BaseAmount</c> milik rincian,
    /// bukan nominal ditanggung penjamin.
    /// </para>
    /// <para>Properti sesudah <see cref="CoverageReasonCode"/> hanya diisi untuk petugas tanpa pembatasan data.</para>
    /// </summary>
    public class MedicalFeeInsuranceTraceResponse
    {
        /// <summary>Kelengkapan jejak (<see cref="MdfInsuranceTraceStatuses"/>).</summary>
        public string TraceStatus { get; set; } = MdfInsuranceTraceStatuses.NoBillingItem;

        /// <summary>CASH, INSURANCE, atau COMPANY_GUARANTOR menurut kalkulasi terkunci. Null bila kalkulasi tidak mencatatnya.</summary>
        public string? PayerKind { get; set; }

        /// <summary>
        /// Kode alasan cakupan milik Billing untuk baris ini (MATCHED_COVERED, MATCHED_PARTIAL, EXPLICIT_NOT_COVERED,
        /// NO_MATCHING_RULE, PAYER_NOT_ELIGIBLE, COVERAGE_UNRESOLVED, CASH_ASSIGNED_MANUAL, CASH_ASSIGNED_AUTO,
        /// CATEGORY_NOT_COVERABLE). Null pada kalkulasi lama atau bila rincian per baris tidak tersedia.
        /// </summary>
        public string? CoverageReasonCode { get; set; }

        public Guid? InsuranceProviderId { get; set; }

        /// <summary>Nama perusahaan asuransi atau penjamin perusahaan pada kunjungan.</summary>
        public string? PayerName { get; set; }

        public string? InvoiceNumber { get; set; }
        public string? InvoiceStatus { get; set; }
        public int? CalculationVersionNo { get; set; }

        /// <summary>Jumlah × harga satuan baris tagihan (harga yang dipakai Billing saat baris dibuat).</summary>
        public decimal? BillingQuantity { get; set; }
        public decimal? BillingUnitPrice { get; set; }
        public decimal? BillingGrossAmount { get; set; }
        public decimal? BillingDiscountAmount { get; set; }

        /// <summary>Porsi penjamin atas baris ini beserta pajaknya. Bukan bukti klaim sudah dibayar.</summary>
        public decimal? CoveredAmount { get; set; }
        public decimal? PatientPayAmount { get; set; }
        public decimal? UnresolvedCoverageAmount { get; set; }

        /// <summary>Selisih yang menurut kontrak penjamin tidak boleh ditagihkan ke pasien.</summary>
        public decimal? NonBillableAmount { get; set; }

        // Hanya untuk tindakan klinis: nilai yang tercatat saat tindakan DIPESAN (bisa berbeda dari kalkulasi tagihan final).
        public decimal? InsuranceContractPrice { get; set; }
        public string? OrderCoverageStatus { get; set; }
        public bool? OrderNeedsApproval { get; set; }
        public bool? OrderIsApproved { get; set; }
    }

    /// <summary>Kelengkapan jejak penjamin. Tidak disimpan ke database.</summary>
    public static class MdfInsuranceTraceStatuses
    {
        /// <summary>Rincian cakupan baris tagihan terbaca lengkap.</summary>
        public const string Available = "AVAILABLE";

        /// <summary>Jasa tidak terhubung ke baris tagihan.</summary>
        public const string NoBillingItem = "NO_BILLING_ITEM";

        /// <summary>Baris tagihan yang dirujuk tidak ditemukan.</summary>
        public const string BillingItemNotFound = "BILLING_ITEM_NOT_FOUND";

        /// <summary>Baris tagihan sudah dibatalkan sesudah jasa dihitung.</summary>
        public const string BillingItemVoided = "BILLING_ITEM_VOIDED";

        /// <summary>Tagihan tidak (lagi) berstatus final (FINAL, CLOSED, atau SETTLED_BY_WRITE_OFF).</summary>
        public const string InvoiceNotFinal = "INVOICE_NOT_FINAL";

        /// <summary>Kalkulasi tagihan versi berjalan tidak ada atau belum terkunci.</summary>
        public const string SnapshotUnavailable = "SNAPSHOT_UNAVAILABLE";

        /// <summary>Kalkulasi ada, tetapi tidak memuat rincian per baris (kalkulasi lama).</summary>
        public const string ItemBreakdownUnavailable = "ITEM_BREAKDOWN_UNAVAILABLE";
    }
}
