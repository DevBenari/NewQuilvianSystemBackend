using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

/// <summary>Jawaban satu pertanyaan. <c>TextValue</c> sensitif dan dikosongkan saat anonimisasi.</summary>
[Table("CrmSurveyAnswer", Schema = "public")]
public class CrmSurveyAnswer : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ResponseId { get; set; }

    public CrmSurveyResponse? Response { get; set; }

    public Guid QuestionId { get; set; }

    public CrmSurveyQuestion? Question { get; set; }

    /// <summary>1–4.</summary>
    public int? LikertValue { get; set; }

    /// <summary>0–10.</summary>
    public int? NpsValue { get; set; }

    public string? TextValue { get; set; }
}
