using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

/// <summary>
/// Riwayat perpindahan status aggregate CRM selain pengaduan. <c>AggregateId</c> polimorfik tanpa FK.
/// <c>Reason</c> sensitif: tidak boleh masuk custom logger maupun pemberitahuan.
/// </summary>
[Table("CrmStatusHistory", Schema = "public")]
public class CrmStatusHistory : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmStatusHistoryAggregate AggregateType { get; set; }

    public Guid AggregateId { get; set; }

    /// <summary>Kosong saat aggregate dibuat.</summary>
    public int? FromStatus { get; set; }

    public int ToStatus { get; set; }

    public string? Reason { get; set; }

    /// <summary>Kosong = sistem.</summary>
    public Guid? ActorUserId { get; set; }

    public DateTime OccurredAt { get; set; }
}
