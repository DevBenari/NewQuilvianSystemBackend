using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    // =========================================================================
    // Request DTOs
    // =========================================================================

    /// <summary>
    /// Parameter pencarian, filter, dan pengurutan daftar hasil perhitungan jasa medis (MdfServiceFee).
    /// </summary>
    public class ServiceFeePagedQuery
    {
        public Guid? PeriodId { get; set; }
        public string? PayeeType { get; set; }
        public Guid? PayeeReferenceId { get; set; }
        public string? Status { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; } = "GrossAmount";
        public string? SortDirection { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    /// <summary>
    /// Permintaan verifikasi satu hasil jasa medis penerima (MDF-STATE-1.0 §2).
    /// </summary>
    public class VerifyServiceFeeRequest
    {
        public Guid? ExpectedRowVersion { get; set; }
        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Permintaan pengembalian satu hasil jasa medis dari Verified ke Calculated (MDF-STATE-1.0 §2).
    /// </summary>
    public class ReturnServiceFeeRequest
    {
        public Guid? ExpectedRowVersion { get; set; }

        [Required(ErrorMessage = "Alasan pengembalian hasil jasa wajib diisi.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Alasan pengembalian harus 3-500 karakter.")]
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>
    /// Permintaan verifikasi massal seluruh hasil jasa pada satu periode kalkulasi.
    /// </summary>
    public class BatchVerifyServiceFeesRequest
    {
        [Required(ErrorMessage = "ID Periode wajib diisi.")]
        public Guid PeriodId { get; set; }
    }

    /// <summary>
    /// PAY-BE-FIX-049: pengisian manual bruto PPh 21 dokter untuk rincian atau koreksi yang tidak dapat dihitung otomatis.
    /// </summary>
    public class SetServiceFeeTaxGrossRequest
    {
        public Guid? ExpectedRowVersion { get; set; }

        [Required(ErrorMessage = "Baris yang diisi wajib ada.")]
        [MinLength(1, ErrorMessage = "Baris yang diisi wajib ada.")]
        public List<ServiceFeeTaxGrossLine> Lines { get; set; } = new();
    }

    /// <summary>Isi tepat satu dari DetailId atau AdjustmentId.</summary>
    public class ServiceFeeTaxGrossLine
    {
        public Guid? DetailId { get; set; }
        public Guid? AdjustmentId { get; set; }

        /// <summary>Komponen jasa dokter (nilai positif; arah koreksi mengikuti jenis koreksinya).</summary>
        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal GrossAmount { get; set; }

        /// <summary>Diskon yang ditanggung dokter, mengurangi komponen di atas.</summary>
        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal DiscountAmount { get; set; }

        [Required(ErrorMessage = "Alasan wajib diisi.")]
        [StringLength(450, MinimumLength = 10, ErrorMessage = "Alasan harus 10-450 karakter.")]
        public string Reason { get; set; } = string.Empty;
    }

    // =========================================================================
    // Response DTOs
    // =========================================================================

    /// <summary>
    /// Ringkasan hasil perhitungan jasa medis satu penerima (dokter/staf) untuk satu periode.
    /// </summary>
    public class ServiceFeeHeaderResponse
    {
        public Guid Id { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string PayeeType { get; set; } = MdfPayeeTypes.Doctor;
        public Guid PayeeReferenceId { get; set; }
        public string PayeeName { get; set; } = string.Empty;
        public decimal GrossAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string Status { get; set; } = MdfServiceFeeStatuses.Calculated;
        public DateTime CalculatedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public Guid? VerifiedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public Guid? ApprovedBy { get; set; }
        public int DetailCount { get; set; }
        public int AdjustmentCount { get; set; }

        /// <summary>
        /// Jalur bayar yang ditetapkan saat periode disetujui: FINANCE_AP, PAYROLL, atau HELD (MDF-API-1.2, MDF-DES-027).
        /// Null untuk hasil jasa yang belum disetujui atau data lama sebelum pemilahan jalur.
        /// </summary>
        public string? PaymentRoute { get; set; }

        /// <summary>"Dibayar Finance", "Dibayar bersama gaji", atau "Ditahan"; null bila jalur belum ada.</summary>
        public string? PaymentRouteLabel { get; set; }

        /// <summary>Alasan jalur, contoh: "Pegawai per 31 Okt 2027; dibayar bersama gaji".</summary>
        public string? PaymentRouteReason { get; set; }

        /// <summary>Nomor payroll run yang memuat jasa ini, dibaca dari klaim Payroll (baca-saja); null bila belum diambil Payroll.</summary>
        public string? PayrollRunNumber { get; set; }

        public Guid RowVersion { get; set; }
    }

    /// <summary>
    /// Rincian perhitungan per baris tindakan/layanan medis (MDF-API-1.0 §5) — "Dari mana angkanya".
    /// </summary>
    public class ServiceFeeDetailBreakdownResponse
    {
        public Guid Id { get; set; }
        public Guid ServiceFeeId { get; set; }
        public string SourceDomain { get; set; } = string.Empty;
        public string SourceDetailId { get; set; } = string.Empty;
        public Guid? InvoiceItemId { get; set; }
        public DateOnly ServiceDate { get; set; }
        public Guid? TariffId { get; set; }
        public string? TariffName { get; set; }
        public Guid RoleId { get; set; }
        public string RoleCode { get; set; } = string.Empty;
        public string? RoleName { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal SharingPercentage { get; set; }
        public decimal CalculatedAmount { get; set; }

        /// <summary>Komponen jasa dokter dasar PPh 21; <c>null</c> = belum dapat ditentukan (lihat DoctorServiceNote).</summary>
        public decimal? DoctorServiceGrossAmount { get; set; }
        public decimal? DoctorDiscountAmount { get; set; }
        public string? DoctorServiceNote { get; set; }

        public Guid SharingRuleId { get; set; }
        public string AgreementNumber { get; set; } = string.Empty;

        /// <summary>Basis nilai persentase saat dihitung (BILLING_GROSS, COMPONENT_VALUE, CONTRACT_BASIS) — MDF-BE-01.</summary>
        public string SharingBaseType { get; set; } = MdfSharingBaseTypes.BillingGross;
        public string SharingBaseLabel { get; set; } = string.Empty;

        /// <summary>Masa berlaku baris aturan yang dipakai: versi aturan saat hasil dihitung (MDF-BE-02).</summary>
        public DateOnly? RuleEffectiveStart { get; set; }
        public DateOnly? RuleEffectiveEnd { get; set; }

        /// <summary>Dasar harga baris tagihan dan tanggal bisnis invoice; null bila rincian tanpa baris tagihan (MDF-BE-06).</summary>
        public MedicalFeeDetailBasisResponse? Basis { get; set; }

        /// <summary>Jejak penjamin/cakupan baris tagihan sumber; tidak ikut menghitung <see cref="CalculatedAmount"/>.</summary>
        public MedicalFeeInsuranceTraceResponse? Insurance { get; set; }
    }

    /// <summary>Dasar harga (snapshot Billing Fase 4) dan tanggal bisnis invoice untuk satu rincian hasil jasa.</summary>
    public class MedicalFeeDetailBasisResponse
    {
        public string? InvoiceNumber { get; set; }

        /// <summary>Hari kalender WIB finalisasi pertama invoice.</summary>
        public DateOnly? InvoiceBusinessDate { get; set; }

        /// <summary>true bila invoice lama belum punya tanggal bisnis tersimpan dan nilainya diturunkan dari InvoiceDate.</summary>
        public bool InvoiceBusinessDateIsDerived { get; set; }

        /// <summary>false untuk tagihan sebelum Fase 4: dasar harga tidak diketahui, bukan dianggap harga normal tarif.</summary>
        public bool HasPricingSnapshot { get; set; }

        public string? PricingBasis { get; set; }
        public string PricingBasisLabel { get; set; } = string.Empty;
        public string? PricingMode { get; set; }
        public string? PricingTariffCode { get; set; }
        public DateOnly? PricingTariffEffectiveStart { get; set; }
        public DateOnly? PricingTariffEffectiveEnd { get; set; }
        public int? PricingSnapshotVersion { get; set; }
    }

    /// <summary>
    /// Hasil verifikasi massal hasil jasa pada satu periode.
    /// </summary>
    public class BatchVerifyResultResponse
    {
        public Guid PeriodId { get; set; }
        public int TotalFees { get; set; }
        public int VerifiedCount { get; set; }
        public int AlreadyVerifiedCount { get; set; }

        /// <summary>Hasil jasa yang dilewati karena tertahan ACC dokter atau sanggahan terbuka (tidak diverifikasi).</summary>
        public int BlockedCount { get; set; }
    }

    /// <summary>
    /// Metadata konfigurasi filter dan opsi pengurutan tabel hasil jasa medis.
    /// </summary>
    public class ServiceFeeFilterMetadataResponse
    {
        public ServiceFeeDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<ServiceFeeSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new() { "asc", "desc" };
        public List<int> PageSizeOptions { get; set; } = new() { 10, 25, 50, 100 };
        public List<string> StatusOptions { get; set; } = new()
        {
            MdfServiceFeeStatuses.Calculated,
            MdfServiceFeeStatuses.Verified,
            MdfServiceFeeStatuses.Approved,
            MdfServiceFeeStatuses.HandedOff
        };
        public List<string> PayeeTypeOptions { get; set; } = new()
        {
            MdfPayeeTypes.Doctor,
            MdfPayeeTypes.Workforce
        };
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class ServiceFeeDefaultFilterResponse
    {
        public string SortBy { get; set; } = "GrossAmount";
        public string SortDirection { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class ServiceFeeSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Key { get => Value; set => Value = value; }
        public string Label { get; set; } = string.Empty;
    }
}
