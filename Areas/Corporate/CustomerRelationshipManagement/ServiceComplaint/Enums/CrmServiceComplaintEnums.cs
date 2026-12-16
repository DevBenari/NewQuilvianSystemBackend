namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;

/// <summary>Tingkat pengaduan. Diduga IKP selalu Merah (<c>INV-CRM-08</c>).</summary>
public enum CrmComplaintLevel
{
    Green = 1,
    Yellow = 2,
    Red = 3
}

public enum CrmComplaintIntakeChannel
{
    Direct = 1,
    Phone = 2,
    WhatsApp = 3,
    Email = 4,
    SuggestionBox = 5,
    SocialMedia = 6,
    Website = 7
}

public enum CrmComplaintReporterType
{
    Patient = 1,
    FamilyOrVisitor = 2,
    Anonymous = 3
}

public enum CrmComplaintStatus
{
    Received = 1,
    Forwarded = 2,
    Answered = 3,
    Closed = 4
}

public enum CrmComplaintClosureType
{
    Resolved = 1,
    Duplicate = 2
}

public enum CrmResultConveyMethod
{
    Phone = 1,
    WhatsApp = 2,
    Email = 3,
    Letter = 4,
    InPerson = 5
}

public enum CrmComplaintEventType
{
    Received = 1,
    LevelChanged = 2,
    Forwarded = 3,
    DepartmentReassigned = 4,
    Answered = 5,
    Returned = 6,
    IncidentFlagged = 7,
    IncidentUnflagged = 8,
    IncidentReportReferenceRecorded = 9,
    InitialResponse = 10,
    ResultConveyed = 11,
    Closed = 12,
    ClosedAsDuplicate = 13,
    ContentCorrected = 14,
    OverdueNotified = 15,
    EscalationNotified = 16,
    IncidentNotified = 17,
    IncidentRecipientMissingWarning = 18
}

public enum CrmComplaintResponseReview
{
    Pending = 1,
    Accepted = 2,
    Returned = 3
}
