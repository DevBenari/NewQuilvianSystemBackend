using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.DTOs
{
    public class JournalApprovalRuleQuery
    {
        public Guid? LegalEntityId { get; set; }

        public Guid? JournalTypeId { get; set; }

        public bool? IsActive { get; set; }

        public int? RequiredApprovalLevels { get; set; }

        public string? Search { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? CustomPeriod { get; set; }

        public string? SortBy { get; set; }

        public string? SortDirection { get; set; }

        public int? PageNumber { get; set; }

        public int? PageSize { get; set; }
    }

    public class JournalApprovalRuleLegalEntityQuery
    {
        public Guid? LegalEntityId { get; set; }
    }

    public class JournalApprovalRuleOptionQuery
    {
        public Guid? LegalEntityId { get; set; }

        public Guid? JournalTypeId { get; set; }

        public bool? OnlyActive { get; set; }

        public string? Search { get; set; }
    }

    public class CreateJournalApprovalRuleRequest
    {
        public Guid? LegalEntityId { get; set; }

        public Guid? JournalTypeId { get; set; }

        public decimal? StartAmount { get; set; }

        public int? RequiredApprovalLevels { get; set; }

        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }

    public class UpdateJournalApprovalRuleRequest
    {
        public decimal? StartAmount { get; set; }

        public int? RequiredApprovalLevels { get; set; }

        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }

    public class UpdateJournalApprovalRuleStatusRequest
    {
        public bool? IsActive { get; set; }
    }

    public class JournalApprovalRuleResponse
    {
        public Guid Id { get; set; }

        public Guid LegalEntityId { get; set; }

        public string LegalEntityName { get; set; } = string.Empty;

        public Guid JournalTypeId { get; set; }

        public string JournalTypeCode { get; set; } = string.Empty;

        public string JournalTypeName { get; set; } = string.Empty;

        public bool JournalTypeIsActive { get; set; }

        public decimal StartAmount { get; set; }

        public decimal? NextStartAmount { get; set; }

        public int RequiredApprovalLevels { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreateDateTime { get; set; }

        public Guid CreateBy { get; set; }

        public string? CreateByName { get; set; }

        public DateTime? UpdateDateTime { get; set; }

        public Guid? UpdateBy { get; set; }

        public string? UpdateByName { get; set; }
    }

    public class JournalApprovalRuleOptionResponse
    {
        public Guid Id { get; set; }

        public Guid JournalTypeId { get; set; }

        public string JournalTypeCode { get; set; } = string.Empty;

        public decimal StartAmount { get; set; }

        public int RequiredApprovalLevels { get; set; }

        public bool IsActive { get; set; }

        public string Label { get; set; } = string.Empty;
    }

    public class JournalApprovalRuleSummaryResponse
    {
        public int TotalRule { get; set; }

        public int ActiveRule { get; set; }

        public int InactiveRule { get; set; }

        public int JournalTypeWithActiveRule { get; set; }

        public int ActiveJournalTypeWithoutRule { get; set; }
    }

    public class JournalApprovalRuleDeleteResponse
    {
        public Guid Id { get; set; }

        public string JournalTypeCode { get; set; } = string.Empty;

        public decimal StartAmount { get; set; }

        public bool IsDelete { get; set; }
    }

    public class JournalApprovalRuleDefaultFilterResponse
    {
        public Guid? LegalEntityId { get; set; }

        public Guid? JournalTypeId { get; set; }

        public bool? IsActive { get; set; }

        public int? RequiredApprovalLevels { get; set; }

        public string? Search { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? CustomPeriod { get; set; }

        public string SortBy { get; set; } = "journalTypeCode";

        public string SortDirection { get; set; } = "asc";

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 25;
    }

    public class JournalApprovalRuleCustomPeriodResponse
    {
        public string Value { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool UsesStartDate { get; set; }

        public bool UsesEndDate { get; set; }
    }

    public class JournalApprovalRuleSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;
    }

    public class JournalApprovalRuleLevelOptionResponse
    {
        public int Value { get; set; }

        public string Label { get; set; } = string.Empty;
    }

    public class JournalApprovalRuleQueryParameterResponse
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Required { get; set; } = "No";

        public string Description { get; set; } = string.Empty;

        public string? Example { get; set; }
    }

    public class JournalApprovalRuleFormFieldResponse
    {
        public string Name { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public string Section { get; set; } = string.Empty;

        public string InputType { get; set; } = string.Empty;

        public bool IsRequiredOnCreate { get; set; }

        public bool IsRequiredOnUpdate { get; set; }

        public string RequiredType { get; set; } = "Optional";

        public int? MaxLength { get; set; }

        public string? OptionsSource { get; set; }

        public string? Description { get; set; }

        public string? Example { get; set; }

        public int SortOrder { get; set; }
    }

    public class JournalApprovalRuleFilterMetadataResponse
    {
        public string DateFormat { get; set; } = "yyyy-MM-dd";

        public string ResetButtonLabel { get; set; } = "Reset";

        public JournalApprovalRuleDefaultFilterResponse DefaultFilter { get; set; } = new();

        public List<JournalApprovalRuleCustomPeriodResponse> CustomPeriods { get; set; } = new();

        public List<JournalApprovalRuleSortOptionResponse> SortOptions { get; set; } = new();

        public List<string> SortableFields { get; set; } = new();

        public List<string> SortDirections { get; set; } = new();

        public List<int> PageSizeOptions { get; set; } = new();

        public List<int> LevelOptions { get; set; } = new();

        public List<JournalApprovalRuleLevelOptionResponse> RequiredApprovalLevelOptions { get; set; } = new();

        public int MaxApprovalLevels { get; set; }

        public List<JournalApprovalRuleQueryParameterResponse> QueryParameters { get; set; } = new();

        public List<JournalApprovalRuleFormFieldResponse> CreateFields { get; set; } = new();

        public List<JournalApprovalRuleFormFieldResponse> UpdateFields { get; set; } = new();
    }

    public class UpdateApprovalProcessLevelRequest
    {
        public Guid? LegalEntityId { get; set; }

        public ApprovalLevelProcess? Process { get; set; }

        public int? RequiredApprovalLevels { get; set; }
    }

    public class ApprovalProcessLevelResponse
    {
        public Guid LegalEntityId { get; set; }

        public ApprovalLevelProcess Process { get; set; }

        public string ProcessName { get; set; } = string.Empty;

        public int RequiredApprovalLevels { get; set; }

        public bool IsConfigured { get; set; }

        public string? UpdatedByName { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
