using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

/// <summary>Satu-satunya jawaban untuk satu undangan (<c>INV-CRM-14</c>).</summary>
[Table("CrmSurveyResponse", Schema = "public")]
public class CrmSurveyResponse : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid InvitationId { get; set; }

    public CrmSurveyInvitation? Invitation { get; set; }

    /// <summary>Versi kuesioner yang dipakai.</summary>
    public Guid QuestionnaireId { get; set; }

    public CrmSurveyQuestionnaire? Questionnaire { get; set; }

    public CrmSurveyFillChannel FillChannel { get; set; }

    public DateTime SubmittedAt { get; set; }

    /// <summary>Petugas yang membuka tablet.</summary>
    public Guid? OpenedByUserId { get; set; }

    /// <summary>Salinan untuk statistik.</summary>
    public CrmArrivalType ArrivalType { get; set; }

    /// <summary>Salinan untuk statistik.</summary>
    public Guid ServiceUnitId { get; set; }

    /// <summary>Tanggal kedatangan menurut kalender WIB.</summary>
    public DateOnly ArrivalDate { get; set; }

    /// <summary>0–10.</summary>
    public int? NpsScore { get; set; }

    /// <summary>Rata-rata unsur × 25.</summary>
    public decimal? IkmScore { get; set; }

    /// <summary>Skor rendah menurut <c>CRM-ASM-007</c>.</summary>
    public bool IsLowScore { get; set; }

    public ICollection<CrmSurveyAnswer> Answers { get; set; } = new List<CrmSurveyAnswer>();
}
