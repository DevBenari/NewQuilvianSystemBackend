using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

/// <summary>
/// Satu versi kuesioner untuk satu jenis kedatangan. Satu versi Aktif per jenis kedatangan
/// (<c>INV-CRM-27</c>, index unik tersaring). Versi yang sudah punya jawaban tidak diubah (<c>INV-CRM-26</c>).
/// </summary>
[Table("CrmSurveyQuestionnaire", Schema = "public")]
public class CrmSurveyQuestionnaire : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Contoh <c>IKM-RJ</c>; unik bersama <c>VersionNumber</c>.</summary>
    public string QuestionnaireCode { get; set; } = string.Empty;

    /// <summary>Dimulai dari 1.</summary>
    public int VersionNumber { get; set; } = 1;

    public string QuestionnaireName { get; set; } = string.Empty;

    public CrmArrivalType ArrivalType { get; set; }

    public CrmQuestionnaireStatus Status { get; set; } = CrmQuestionnaireStatus.Draft;

    public DateTime? ActivatedAt { get; set; }

    public Guid? ActivatedByUserId { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();

    public ICollection<CrmSurveyQuestion> Questions { get; set; } = new List<CrmSurveyQuestion>();
}
