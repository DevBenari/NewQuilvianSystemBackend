using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;

/// <summary>Jawaban unit atas pengaduan beserta hasil tinjauan CRM. Isi jawaban sensitif.</summary>
[Table("CrmServiceComplaintResponse", Schema = "public")]
public class CrmServiceComplaintResponse : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ComplaintId { get; set; }

    public CrmServiceComplaint? Complaint { get; set; }

    /// <summary>Departemen penjawab.</summary>
    public Guid DepartmentId { get; set; }

    public string Cause { get; set; } = string.Empty;

    public string ActionTaken { get; set; } = string.Empty;

    public string Resolution { get; set; } = string.Empty;

    public Guid RespondedByUserId { get; set; }

    public DateTime RespondedAt { get; set; }

    public CrmComplaintResponseReview ReviewOutcome { get; set; } = CrmComplaintResponseReview.Pending;

    /// <summary>Wajib bila dikembalikan.</summary>
    public string? ReturnReason { get; set; }

    public Guid? ReviewedByUserId { get; set; }

    public DateTime? ReviewedAt { get; set; }
}
