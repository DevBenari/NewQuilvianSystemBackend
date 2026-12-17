using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;

/// <summary>Linimasa pengaduan. <c>Reason</c> dan <c>PreviousContent</c> sensitif.</summary>
[Table("CrmServiceComplaintEvent", Schema = "public")]
public class CrmServiceComplaintEvent : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ComplaintId { get; set; }

    public CrmServiceComplaint? Complaint { get; set; }

    public CrmComplaintEventType EventType { get; set; }

    public string? FromValue { get; set; }

    public string? ToValue { get; set; }

    /// <summary>Wajib untuk ubah tingkat, alih unit, kembalikan, dan IKP.</summary>
    public string? Reason { get; set; }

    /// <summary>Isi lama saat koreksi (<c>G-04</c>).</summary>
    public string? PreviousContent { get; set; }

    /// <summary>Jumlah penerima untuk kejadian pemberitahuan.</summary>
    public int? RecipientCount { get; set; }

    /// <summary>Kosong = sistem.</summary>
    public Guid? ActorUserId { get; set; }

    public DateTime OccurredAt { get; set; }
}
