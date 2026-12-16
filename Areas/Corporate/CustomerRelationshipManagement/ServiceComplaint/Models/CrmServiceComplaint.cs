using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;

/// <summary>
/// Pengaduan pasien atau pengunjung (<c>erd/data-dictionary.md</c> revisi 2). Kolom identitas pelapor,
/// isi, catatan, dan tautan media sosial bertanda sensitif: tidak boleh masuk custom logger,
/// pemberitahuan staf, maupun contoh dokumentasi berisi data asli.
/// </summary>
[Table("CrmServiceComplaint", Schema = "public")]
public class CrmServiceComplaint : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Nomor dari deret <c>PGD-</c>; unik.</summary>
    public string ComplaintNumber { get; set; } = string.Empty;

    /// <summary>Waktu diterima; tidak berubah (<c>INV-CRM-07</c>).</summary>
    public DateTime ReceivedAt { get; set; }

    public CrmComplaintIntakeChannel IntakeChannel { get; set; }

    public CrmComplaintReporterType ReporterType { get; set; }

    /// <summary>Wajib bila pelapor Pasien (CHECK).</summary>
    public Guid? PatientId { get; set; }

    public string? ReporterName { get; set; }

    public string? ReporterRelationship { get; set; }

    public string? ReporterContact { get; set; }

    public DateTime? IncidentAt { get; set; }

    public string? IncidentLocation { get; set; }

    /// <summary>Kata-kata pelapor (<c>CRM-DEC-056</c>).</summary>
    public string Description { get; set; } = string.Empty;

    public string? SocialMediaUrl { get; set; }

    public Guid CategoryId { get; set; }

    public MstCrmComplaintCategory? Category { get; set; }

    /// <summary>Merah bila Diduga IKP (<c>INV-CRM-08</c>, CHECK).</summary>
    public CrmComplaintLevel Level { get; set; }

    public CrmComplaintStatus Status { get; set; } = CrmComplaintStatus.Received;

    /// <summary>Terisi bila dan hanya bila Selesai (CHECK bersama <c>ClosedAt</c>).</summary>
    public CrmComplaintClosureType? ClosureType { get; set; }

    /// <summary>Wajib sejak Diteruskan.</summary>
    public Guid? ResponsibleDepartmentId { get; set; }

    /// <summary>Kosong untuk pengaduan anonim (<c>DSN-CRM-09</c>).</summary>
    public DateTime? InitialResponseDueAt { get; set; }

    public DateTime? InitialResponseAt { get; set; }

    public string? InitialResponseNote { get; set; }

    /// <summary>Target penyelesaian, dihitung saat diterima (<c>02-backend-architecture.md</c> 25.1).</summary>
    public DateTime ResolutionDueAt { get; set; }

    public bool IsSuspectedIncident { get; set; }

    public bool IncidentRecipientMissing { get; set; }

    /// <summary>Nomor laporan IKP dari Tim Mutu.</summary>
    public string? IncidentReportReference { get; set; }

    /// <summary>Pengaduan induk yang sudah Selesai (<c>INV-CRM-11</c>).</summary>
    public Guid? ParentComplaintId { get; set; }

    public Guid? DuplicateOfComplaintId { get; set; }

    public DateTime? ResultConveyedAt { get; set; }

    public CrmResultConveyMethod? ResultConveyedMethod { get; set; }

    public string? ResultConveyedNote { get; set; }

    /// <summary>Wajib saat menutup pengaduan anonim.</summary>
    public string? AnonymousClosureNote { get; set; }

    public DateTime? ClosedAt { get; set; }

    public Guid? ClosedByUserId { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
