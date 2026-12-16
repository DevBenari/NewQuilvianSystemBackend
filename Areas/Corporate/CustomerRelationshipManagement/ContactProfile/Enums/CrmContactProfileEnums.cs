namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Enums;

public enum CrmContactProfileEventType
{
    PreferenceChanged = 1,
    LabelsChanged = 2,
    DoNotContactSet = 3,
    DoNotContactCleared = 4,
    NeedsContactUpdateSet = 5,
    NeedsContactUpdateAutoCleared = 6,
    NeedsContactUpdateClosed = 7,
    Anonymized = 8
}
