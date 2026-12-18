using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

/// <summary>
/// Hak satu kedatangan untuk disurvei sekali. Tepat satu dari <c>EncounterId</c>/<c>InpatientEpisodeId</c>
/// terisi, atau keduanya kosong sesudah anonimisasi (CHECK). Token disimpan sebagai hash SHA-256
/// (<c>DSN-CRM-19</c>) dan bertanda sensitif.
/// </summary>
[Table("CrmSurveyInvitation", Schema = "public")]
public class CrmSurveyInvitation : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public CrmArrivalType ArrivalType { get; set; }

    /// <summary>RJ, IGD, MCU. Dikosongkan saat anonimisasi.</summary>
    public Guid? EncounterId { get; set; }

    /// <summary>Rawat inap. Dikosongkan saat anonimisasi.</summary>
    public Guid? InpatientEpisodeId { get; set; }

    /// <summary>Dikosongkan saat anonimisasi.</summary>
    public Guid? PatientId { get; set; }

    /// <summary>Tetap sesudah anonimisasi.</summary>
    public Guid ServiceUnitId { get; set; }

    /// <summary>Salinan untuk laporan per dokter; bukan FK, dikosongkan saat anonimisasi.</summary>
    public Guid? DoctorId { get; set; }

    /// <summary><c>CompletedAt</c> kunjungan atau <c>PhysicallyLeftAt</c> episode.</summary>
    public DateTime ArrivalCompletedAt { get; set; }

    /// <summary>Salinan <c>InpDischargeType</c>.</summary>
    public int? DischargeType { get; set; }

    /// <summary>Versi Aktif saat undangan dibuat.</summary>
    public Guid QuestionnaireId { get; set; }

    public CrmSurveyQuestionnaire? Questionnaire { get; set; }

    /// <summary>SHA-256 heksadesimal dari token; unik.</summary>
    public string TokenHash { get; set; } = string.Empty;

    public CrmSurveyInvitationStatus Status { get; set; } = CrmSurveyInvitationStatus.Pending;

    public DateTime ScheduledSendAt { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public CrmContactBlockReason? CancelReason { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
