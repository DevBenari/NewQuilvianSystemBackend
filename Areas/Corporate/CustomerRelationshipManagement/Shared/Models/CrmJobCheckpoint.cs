using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

/// <summary>Batas data sumber terakhir yang sudah diproses per pekerjaan scheduler CRM.</summary>
[Table("CrmJobCheckpoint", Schema = "public")]
public class CrmJobCheckpoint : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Unik. Contoh <c>SurveyArrivals</c>, <c>PostDischarge</c>, <c>MembershipExpiry</c>.</summary>
    public string JobName { get; set; } = string.Empty;

    public DateTime? LastProcessedAt { get; set; }

    public DateTime? LastRunAt { get; set; }

    /// <summary>Angka saja, contoh "dibuat 12, dilewati 3".</summary>
    public string? LastRunSummary { get; set; }
}
