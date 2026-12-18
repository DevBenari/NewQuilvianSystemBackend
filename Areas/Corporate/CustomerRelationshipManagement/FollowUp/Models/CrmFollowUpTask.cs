using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Models;

/// <summary>
/// Pengingat tindak lanjut CRM (<c>CRM-DEC-078</c>). <c>LeadId</c> belum ber-FK: FK ke <c>CrmLead</c>
/// dipasang migration <c>AddCrmLeadAndProfile</c> (<c>BE-CRM-140</c>). <c>Notes</c> dan <c>Outcome</c> sensitif.
/// </summary>
[Table("CrmFollowUpTask", Schema = "public")]
public class CrmFollowUpTask : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmFollowUpTaskType TaskType { get; set; }

    /// <summary>Kosong hanya untuk target pengaduan anonim.</summary>
    public CrmSubjectType? SubjectType { get; set; }

    public Guid? PatientId { get; set; }

    public Guid? LeadId { get; set; }

    /// <summary>Membership, jawaban survei, pengaduan, calon pasien, atau episode; tanpa FK.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Kunci pemicu otomatis; unik bila terisi (<c>INV-CRM-16</c>).</summary>
    public string? TriggerKey { get; set; }

    /// <summary>Tanda APS.</summary>
    public bool IsAgainstMedicalAdvice { get; set; }

    /// <summary>Dibentuk sistem tanpa isi klinis.</summary>
    public string Title { get; set; } = string.Empty;

    public string? Notes { get; set; }

    /// <summary>Tanggal WIB.</summary>
    public DateOnly DueDate { get; set; }

    public CrmFollowUpTaskStatus Status { get; set; } = CrmFollowUpTaskStatus.Open;

    public Guid? ClaimedByUserId { get; set; }

    public DateTime? ClaimedAt { get; set; }

    /// <summary>Wajib saat Selesai (<c>INV-CRM-17</c>, CHECK).</summary>
    public string? Outcome { get; set; }

    /// <summary>Wajib saat Dibatalkan (CHECK).</summary>
    public string? CancelReason { get; set; }

    /// <summary>Dibatalkan sistem karena penyebabnya hilang (<c>DSN-CRM-08</c>).</summary>
    public bool IsCancelledBySystem { get; set; }

    public DateTime? CompletedAt { get; set; }

    public Guid? CompletedByUserId { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
