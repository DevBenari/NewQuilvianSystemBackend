using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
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
}
