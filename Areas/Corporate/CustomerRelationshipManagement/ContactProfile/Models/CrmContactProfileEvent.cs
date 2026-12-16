using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;

/// <summary>Riwayat tanda dan preferensi profil kontak. <c>Reason</c> sensitif.</summary>
[Table("CrmContactProfileEvent", Schema = "public")]
public class CrmContactProfileEvent : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ProfileId { get; set; }

    public CrmContactProfile? Profile { get; set; }

    public CrmContactProfileEventType EventType { get; set; }

    public string? Reason { get; set; }

    /// <summary>Kosong = sistem.</summary>
    public Guid? ActorUserId { get; set; }

    public DateTime OccurredAt { get; set; }
}
