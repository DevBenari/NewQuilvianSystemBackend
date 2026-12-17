using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

/// <summary>
/// Satu pertanyaan kuesioner: unsur IKM (skala 1–4), NPS 0–10, atau isian bebas.
/// Urutan memakai <c>QuestionNumber</c> (nomor pertanyaan di kuesioner), bukan <c>SortOrder</c>
/// (keputusan Yoga Aji Pratama 2026-12-16).
/// </summary>
[Table("CrmSurveyQuestion", Schema = "public")]
public class CrmSurveyQuestion : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid QuestionnaireId { get; set; }

    public CrmSurveyQuestionnaire? Questionnaire { get; set; }

    /// <summary><c>U1</c>–<c>U9</c>, <c>NPS</c>, <c>KOMENTAR</c>, atau kode bebas; unik per kuesioner.</summary>
    public string QuestionCode { get; set; } = string.Empty;

    /// <summary>Nomor urut pertanyaan di kuesioner, dimulai dari 1.</summary>
    public int QuestionNumber { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public CrmSurveyAnswerType AnswerType { get; set; }

    /// <summary>1–9; hanya untuk skala 1–4.</summary>
    public int? IkmElementNumber { get; set; }

    public bool IsRequired { get; set; }
}
