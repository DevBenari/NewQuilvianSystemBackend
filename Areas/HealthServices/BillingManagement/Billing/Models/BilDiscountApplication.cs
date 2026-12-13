using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;

[Table("BilDiscountApplication", Schema = "public")]
public sealed class BilDiscountApplication : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid InvoiceId { get; set; }
    public Guid? InvoiceItemId { get; set; }
    public Guid DiscountPolicyId { get; set; }
    [Required, MaxLength(30)] public string DiscountType { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal Amount { get; set; }
    [Required, MaxLength(30)] public string ApprovalStatus { get; set; } = BillingDiscountApprovalStatuses.Approved;
    public Guid RequestedBy { get; set; }
    public Guid? ApprovedBy { get; set; }
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
    [MaxLength(500)] public string? DoctorDiscountMemoFile { get; set; }

    // PAY-BE-FIX-049 / K-19: penanggung diskon dan nominal yang mengurangi jasa dokter. null = baris lama yang belum
    // dicatat (jenis DOCTOR tetap dibaca sebagai ditanggung dokter seluruhnya, jenis lain ditanggung rumah sakit).
    [MaxLength(20)] public string? DiscountBearer { get; set; }
    public decimal? DoctorServicePortionAmount { get; set; }

    public BilInvoice Invoice { get; set; } = null!;
    public BilInvoiceItem? InvoiceItem { get; set; }
    public MstDiscountPolicy DiscountPolicy { get; set; } = null!;
}

public static class BillingDiscountBearers
{
    public const string Doctor = "DOCTOR";
    public const string Hospital = "HOSPITAL";
    public const string Shared = "SHARED";
}

public static class BillingDiscountApprovalStatuses
{
    public const string Approved = "APPROVED";
    public const string PendingDoctor = "PENDING_DOCTOR";
    public const string PendingFinance = "PENDING_FINANCE";
}
