using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.DTOs
{
    public class CostAllocationLegalEntityQuery
    {
        public Guid LegalEntityId { get; set; }
    }

    public class SetCostCenterClassificationRequest
    {
        [Required]
        public Guid LegalEntityId { get; set; }

        public CostCenterClassification? Classification { get; set; }
    }

    public class CostCenterClassificationListResponse
    {
        public Guid LegalEntityId { get; set; }

        public int ProfitCenterCount { get; set; }

        public int SupportUnitCount { get; set; }

        public int UnclassifiedCount { get; set; }

        public List<CostCenterClassificationRowResponse> Items { get; set; } = new();
    }

    public class CostCenterClassificationRowResponse
    {
        public Guid CostCenterId { get; set; }

        public string CostCenterCode { get; set; } = string.Empty;

        public string CostCenterName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public CostCenterClassification? Classification { get; set; }

        public string ClassificationName { get; set; } = string.Empty;

        public bool ActiveRuleAsSource { get; set; }

        public int ActiveRuleTargetCount { get; set; }

        public int RevenueMappingCount { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedByName { get; set; }
    }

    public class SetRevenueAccountMappingRequest
    {
        [Required]
        public Guid LegalEntityId { get; set; }

        public Guid? CostCenterId { get; set; }
    }

    public class RevenueAccountMappingListResponse
    {
        public Guid LegalEntityId { get; set; }

        public int MappedAccountCount { get; set; }

        public List<RevenueAccountMappingRowResponse> Items { get; set; } = new();
    }

    public class RevenueAccountMappingRowResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int AccountLevel { get; set; }

        public Guid? ParentAccountId { get; set; }

        public bool IsPostable { get; set; }

        public bool IsActive { get; set; }

        public Guid? CostCenterId { get; set; }

        public string? CostCenterCode { get; set; }

        public string? CostCenterName { get; set; }

        public Guid? EffectiveCostCenterId { get; set; }

        public string? EffectiveCostCenterCode { get; set; }

        public string? EffectiveCostCenterName { get; set; }

        public string? InheritedFromAccountCode { get; set; }
    }

    public class CreateCostAllocationRuleRequest
    {
        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid SourceCostCenterId { get; set; }

        public string? BasisUnitName { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public List<CostAllocationRuleTargetRequest>? Targets { get; set; }
    }

    public class UpdateCostAllocationRuleRequest
    {
        public string? BasisUnitName { get; set; }

        public string? Description { get; set; }

        public List<CostAllocationRuleTargetRequest>? Targets { get; set; }
    }

    public class CostAllocationRuleTargetRequest
    {
        [Required]
        public Guid TargetCostCenterId { get; set; }

        public decimal? BasisValue { get; set; }
    }

    public class SetCostAllocationRuleStatusRequest
    {
        public bool? IsActive { get; set; }
    }

    public class CostAllocationRuleListItemResponse
    {
        public Guid Id { get; set; }

        public Guid SourceCostCenterId { get; set; }

        public string SourceCostCenterCode { get; set; } = string.Empty;

        public string SourceCostCenterName { get; set; } = string.Empty;

        public string BasisUnitName { get; set; } = string.Empty;

        public int TargetCount { get; set; }

        public bool IsActive { get; set; }

        public bool IsValid { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedByName { get; set; }
    }

    public class CostAllocationRuleDetailResponse : CostAllocationRuleListItemResponse
    {
        public Guid LegalEntityId { get; set; }

        public string? Description { get; set; }

        public decimal TotalBasisValue { get; set; }

        public List<string> InvalidReasons { get; set; } = new();

        public List<CostAllocationRuleTargetResponse> Targets { get; set; } = new();
    }

    public class CostAllocationRuleTargetResponse
    {
        public Guid TargetCostCenterId { get; set; }

        public string TargetCostCenterCode { get; set; } = string.Empty;

        public string TargetCostCenterName { get; set; } = string.Empty;

        public decimal BasisValue { get; set; }

        public decimal Proportion { get; set; }

        public bool IsValid { get; set; }

        public string? InvalidReason { get; set; }
    }

    public class SaveCostAllocationSettingRequest
    {
        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid AllocationOutAccountId { get; set; }

        [Required]
        public Guid AllocationInAccountId { get; set; }
    }

    public class CostAllocationSettingResponse
    {
        public Guid LegalEntityId { get; set; }

        public bool IsConfigured { get; set; }

        public Guid? AllocationOutAccountId { get; set; }

        public string? AllocationOutAccountCode { get; set; }

        public string? AllocationOutAccountName { get; set; }

        public Guid? AllocationInAccountId { get; set; }

        public string? AllocationInAccountCode { get; set; }

        public string? AllocationInAccountName { get; set; }

        public bool IsLocked { get; set; }
    }

    public class CostAllocationPeriodQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class CostAllocationRunListQuery
    {
        public Guid LegalEntityId { get; set; }

        public int? FiscalYear { get; set; }
    }

    public class GenerateCostAllocationRequest
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class ReallocateCostAllocationRequest
    {
        public string? Reason { get; set; }
    }

    public class CostAllocationSimulationResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public AccountingPeriodStatus PeriodStatus { get; set; }

        public string PeriodStatusName { get; set; } = string.Empty;

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public CostAllocationPeriodState PeriodState { get; set; }

        public string PeriodStateName { get; set; } = string.Empty;

        public Guid? CurrentRunId { get; set; }

        public Guid? CurrentJournalId { get; set; }

        public string? CurrentJournalNumber { get; set; }

        public CostAllocationRunStatus? CurrentRunStatus { get; set; }

        public string? CurrentRunStatusName { get; set; }

        public List<CostAllocationStaleUnitResponse> StaleUnits { get; set; } = new();

        public bool CanGenerate { get; set; }

        public List<string> CannotGenerateReasons { get; set; } = new();

        public List<CostAllocationSimulationRuleResponse> Rules { get; set; } = new();

        public List<CostAllocationUnclassifiedUnitResponse> UnclassifiedUnits { get; set; } = new();

        public int RuleCount { get; set; }

        public int SkippedRuleCount { get; set; }

        public int InvalidRuleCount { get; set; }

        public decimal TotalAllocatedAmount { get; set; }
    }

    public class CostAllocationStaleUnitResponse
    {
        public Guid CostCenterId { get; set; }

        public string CostCenterCode { get; set; } = string.Empty;

        public string CostCenterName { get; set; } = string.Empty;

        public decimal? StoredPoolAmount { get; set; }

        public decimal CurrentPoolAmount { get; set; }
    }

    public class CostAllocationUnclassifiedUnitResponse
    {
        public Guid CostCenterId { get; set; }

        public string CostCenterCode { get; set; } = string.Empty;

        public string CostCenterName { get; set; } = string.Empty;

        public decimal ExpenseAmount { get; set; }
    }

    public class CostAllocationSimulationRuleResponse
    {
        public Guid RuleId { get; set; }

        public Guid SourceCostCenterId { get; set; }

        public string SourceCostCenterCode { get; set; } = string.Empty;

        public string SourceCostCenterName { get; set; } = string.Empty;

        public string BasisUnitName { get; set; } = string.Empty;

        public decimal PoolAmount { get; set; }

        public decimal TotalBasisValue { get; set; }

        public bool IsValid { get; set; }

        public string? InvalidReason { get; set; }

        public bool IsSkipped { get; set; }

        public string? SkipReason { get; set; }

        public List<CostAllocationSimulationTargetResponse> Targets { get; set; } = new();
    }

    public class CostAllocationSimulationTargetResponse
    {
        public Guid TargetCostCenterId { get; set; }

        public string TargetCostCenterCode { get; set; } = string.Empty;

        public string TargetCostCenterName { get; set; } = string.Empty;

        public decimal BasisValue { get; set; }

        public decimal Proportion { get; set; }

        public decimal Amount { get; set; }
    }

    public class CostAllocationRunListItemResponse
    {
        public Guid Id { get; set; }

        public Guid LegalEntityId { get; set; }

        public Guid AccountingPeriodId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public Guid JournalId { get; set; }

        public string JournalNumber { get; set; } = string.Empty;

        public JournalStatus JournalStatus { get; set; }

        public string JournalStatusName { get; set; } = string.Empty;

        public CostAllocationRunStatus RunStatus { get; set; }

        public string RunStatusName { get; set; } = string.Empty;

        public bool IsLiving { get; set; }

        public int RuleCount { get; set; }

        public decimal TotalAmount { get; set; }

        public Guid? ReversalJournalId { get; set; }

        public string? ReversalJournalNumber { get; set; }

        public string? ReversalJournalStatusName { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedByName { get; set; }

        public bool CanReallocate { get; set; }
    }

    public class CostAllocationRunDetailResponse : CostAllocationRunListItemResponse
    {
        public List<CostAllocationRunLineResponse> Lines { get; set; } = new();
    }

    public class CostAllocationRunLineResponse
    {
        public Guid RuleId { get; set; }

        public string SourceCostCenterCode { get; set; } = string.Empty;

        public string SourceCostCenterName { get; set; } = string.Empty;

        public string BasisUnitName { get; set; } = string.Empty;

        public decimal PoolAmount { get; set; }

        public decimal TotalBasisValue { get; set; }

        public string TargetCostCenterCode { get; set; } = string.Empty;

        public string TargetCostCenterName { get; set; } = string.Empty;

        public decimal BasisValue { get; set; }

        public decimal Proportion { get; set; }

        public decimal Amount { get; set; }

        public int LineOrder { get; set; }
    }
}
