namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;

/// <summary>Jenis kedatangan yang disurvei (<c>CRM-DEC-071</c>).</summary>
public enum CrmArrivalType
{
    Outpatient = 1,
    Emergency = 2,
    Inpatient = 3,
    MedicalCheckup = 4
}

public enum CrmQuestionnaireStatus
{
    Draft = 1,
    Active = 2,
    Superseded = 3
}

public enum CrmSurveyAnswerType
{
    Likert = 1,
    Nps = 2,
    FreeText = 3
}

public enum CrmSurveyInvitationStatus
{
    Pending = 1,
    Sent = 2,
    Completed = 3,
    Expired = 4,
    Cancelled = 5
}

public enum CrmSurveyFillChannel
{
    EmailLink = 1,
    Tablet = 2,
    QrCode = 3
}
