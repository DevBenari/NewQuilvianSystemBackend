using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;

/// <summary>Target penyelesaian dan warna per tingkat pengaduan, satu baris per tingkat (<c>CRM-DEC-059</c>).</summary>
[Table("MstCrmComplaintLevelTarget", Schema = "public")]
public class MstCrmComplaintLevelTarget : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmComplaintLevel Level { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Warna <c>#RRGGBB</c>.</summary>
    public string ColorHex { get; set; } = string.Empty;

    /// <summary>Besaran target; CHECK <c>&gt; 0</c>.</summary>
    public int ResolutionTargetValue { get; set; }

    public CrmTargetUnit ResolutionTargetUnit { get; set; }

    public bool EscalateToManagement { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
