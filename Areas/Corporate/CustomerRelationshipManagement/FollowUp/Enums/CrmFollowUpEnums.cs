namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Enums;

public enum CrmFollowUpTaskType
{
    Manual = 1,
    MembershipExpiry = 2,
    LowSurveyScore = 3,
    ComplaintDue = 4,
    LeadUncontacted = 5,
    PostDischargeCall = 6,
    CheckDischargeType = 7
}

public enum CrmFollowUpTaskStatus
{
    Open = 1,
    Claimed = 2,
    Done = 3,
    Cancelled = 4
}
