using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

/// <summary>Satu percobaan kirim email CRM. Tidak menyimpan alamat penerima.</summary>
[Table("CrmEmailAttempt", Schema = "public")]
public class CrmEmailAttempt : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmEmailSourceType SourceType { get; set; }

    /// <summary>Undangan survei atau penerima kampanye; tanpa FK.</summary>
    public Guid SourceId { get; set; }

    public DateTime AttemptedAt { get; set; }

    public CrmEmailAttemptOutcome Outcome { get; set; }

    /// <summary>Kategori kegagalan singkat, tanpa alamat.</summary>
    public string? FailureCategory { get; set; }
}
