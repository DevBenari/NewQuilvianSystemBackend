using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;

/// <summary>
/// Profil kontak CRM, satu per pasien atau calon pasien. Di gelombang 1 hanya tanda Jangan dihubungi
/// yang dipakai (<c>CRM-DEC-078</c>, <c>079</c>). <c>LeadId</c> belum ber-FK: FK ke <c>CrmLead</c> dipasang
/// migration <c>AddCrmLeadAndProfile</c> (<c>BE-CRM-140</c>). Alasan dan catatan bertanda sensitif.
/// </summary>
[Table("CrmContactProfile", Schema = "public")]
public class CrmContactProfile : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmSubjectType SubjectType { get; set; }

    public Guid? PatientId { get; set; }

    public Guid? LeadId { get; set; }

    public CrmContactChannel? PreferredChannel { get; set; }

    /// <summary>Contoh "sore setelah 16.00".</summary>
    public string? PreferredContactTime { get; set; }

    /// <summary>Tanda Jangan dihubungi (<c>CRM-DEC-072</c>).</summary>
    public bool IsDoNotContact { get; set; }

    /// <summary>Hanya dari permintaan hapus (<c>INV-CRM-05</c>); butuh <c>IsDoNotContact</c> (CHECK).</summary>
    public bool IsDoNotContactPermanent { get; set; }

    public string? DoNotContactReason { get; set; }

    public DateTime? DoNotContactAt { get; set; }

    /// <summary>Hanya pasien.</summary>
    public bool NeedsContactUpdate { get; set; }

    public string? NeedsContactUpdateNote { get; set; }

    /// <summary>SHA-256 dari telepon + WA + email master saat tanda dipasang.</summary>
    public string? ContactFingerprint { get; set; }

    public bool IsAnonymized { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();

    public ICollection<CrmContactProfileEvent> Events { get; set; } = new List<CrmContactProfileEvent>();
}
