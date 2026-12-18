using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Penelusuran balik dari baris tagihan Billing ke hasil jasa medis yang terbentuk darinya (MDF-BE-12, membuka BIL-FE-03).
    /// Baca-saja. Satu baris tagihan dapat menghasilkan banyak hak (banyak pelaksana/peran), jadi hasilnya berupa daftar.
    /// </summary>
    public class MedicalFeeSourceTraceResponse
    {
        public Guid? InvoiceId { get; set; }
        public Guid? InvoiceItemId { get; set; }

        /// <summary>Hak jasa yang sudah terhitung, satu baris per <c>MdfServiceFeeDetail.Id</c>.</summary>
        public List<MedicalFeeSourceTraceRight> Rights { get; set; } = new();

        /// <summary>Layanan dari baris tagihan ini yang masih tertahan (belum dapat dihitung).</summary>
        public List<MedicalFeeSourceTraceUnresolved> Unresolved { get; set; } = new();

        /// <summary>
        /// Jumlah hak yang terlihat bagi pemanggil. Penerima jasa yang dibatasi hanya melihat haknya sendiri,
        /// sehingga angka ini bukan total seluruh hak pada baris tagihan.
        /// </summary>
        public int VisibleRightCount => Rights.Count;

        public bool IsRestrictedView { get; set; }
    }

    public class MedicalFeeSourceTraceRight
    {
        public Guid DetailId { get; set; }
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string FeeStatus { get; set; } = MdfServiceFeeStatuses.Calculated;
        public string? PaymentRoute { get; set; }
        public Guid InvoiceItemId { get; set; }
        public string SourceDomain { get; set; } = string.Empty;
        public string SourceDetailId { get; set; } = string.Empty;
        public DateOnly ServiceDate { get; set; }
        public string PayeeType { get; set; } = string.Empty;
        public string PayeeName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public string? RoleName { get; set; }
        public string SharingBaseType { get; set; } = string.Empty;
        public decimal BaseAmount { get; set; }
        public decimal SharingPercentage { get; set; }
        public decimal CalculatedAmount { get; set; }
    }

    public class MedicalFeeSourceTraceUnresolved
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public Guid InvoiceItemId { get; set; }
        public string SourceDomain { get; set; } = string.Empty;
        public string SourceDetailId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string? ReasonDetail { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
