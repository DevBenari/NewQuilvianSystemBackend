using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>Label bahasa Indonesia untuk nilai enum survei (kamus data <c>CrmSurveyQuestionnaire</c>, <c>CrmSurveyQuestion</c>).</summary>
public static class CrmSurveyLabels
{
    public static string ArrivalType(CrmArrivalType value) => value switch
    {
        CrmArrivalType.Outpatient => "Rawat jalan",
        CrmArrivalType.Emergency => "IGD",
        CrmArrivalType.Inpatient => "Rawat inap",
        CrmArrivalType.MedicalCheckup => "MCU",
        _ => value.ToString()
    };

    public static string QuestionnaireStatus(CrmQuestionnaireStatus value) => value switch
    {
        CrmQuestionnaireStatus.Draft => "Draf",
        CrmQuestionnaireStatus.Active => "Aktif",
        CrmQuestionnaireStatus.Superseded => "Digantikan",
        _ => value.ToString()
    };

    public static string AnswerType(CrmSurveyAnswerType value) => value switch
    {
        CrmSurveyAnswerType.Likert => "Skala 1–4",
        CrmSurveyAnswerType.Nps => "NPS 0–10",
        CrmSurveyAnswerType.FreeText => "Isian bebas",
        _ => value.ToString()
    };
}
