using Microsoft.AspNetCore.Http;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;

public sealed class ValueChangePagedQuery
{
    public string? Search { get; set; }
    public ValueChangeStatus? Status { get; set; }
    public ValueChangeType? ChangeType { get; set; }
    public Guid? AssetId { get; set; }
    public bool? AwaitingMyDecision { get; set; }
    public bool? RequestedByMe { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public string? SortDirection { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class ValueChangeAssetQuery
{
    public string? Search { get; set; }
    public Guid? AssetGroupId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class AssetValueEntryQuery
{
    public ValueEntryType? EntryType { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class ValueChangeCreateRequest
{
    public Guid? AssetId { get; set; }
    public ValueChangeType? ChangeType { get; set; }
    public decimal? Amount { get; set; }
    public int? AdditionalLifeMonths { get; set; }
    public int? NewUsefulLifeMonths { get; set; }
    public decimal? NewResidualValue { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? Reason { get; set; }
    public IFormFile? Evidence { get; set; }
}

public sealed class ValueChangeDecisionRequest
{
    public bool? Approve { get; set; }
    public string? Reason { get; set; }
    public Guid? RowVersion { get; set; }
}

public sealed class ValueChangeActorResponse
{
    public Guid UserId { get; set; }
    public string? Name { get; set; }
    public string? PositionName { get; set; }
    public DateTime At { get; set; }
}

public sealed class ValueChangeAttachmentResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}

public sealed class ValueChangeBookResponse
{
    public bool IsDepreciable { get; set; }
    public decimal CapitalizedCost { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal AccumulatedImpairment { get; set; }
    public decimal NetBookValue { get; set; }
    public decimal ResidualValue { get; set; }
    public decimal MaximumImpairment { get; set; }
    public int UsefulLifeMonths { get; set; }
    public int DepreciatedMonths { get; set; }
    public int RemainingMonths { get; set; }
    public bool HasEstimateOverride { get; set; }
    public decimal MonthlyDepreciation { get; set; }
    public decimal PriceCorrectionAdjustment { get; set; }
    public DateOnly? LastDepreciatedPeriod { get; set; }
    public string? LastDepreciatedPeriodLabel { get; set; }
}

public sealed class AssetValueEntryResponse
{
    public Guid Id { get; set; }
    public Guid AssetId { get; set; }
    public ValueEntryType EntryType { get; set; }
    public string EntryTypeName { get; set; } = string.Empty;
    public DateOnly Period { get; set; }
    public string PeriodLabel { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; }
    public decimal CostDelta { get; set; }
    public decimal AccumulatedDepreciationDelta { get; set; }
    public decimal AccumulatedImpairmentDelta { get; set; }
    public Guid? CostCenterId { get; set; }
    public string? CostCenterCode { get; set; }
    public string? CostCenterName { get; set; }
    public string? SourceDocumentType { get; set; }
    public Guid? SourceDocumentId { get; set; }
    public string? SourceDocumentNumber { get; set; }
    public string? Note { get; set; }
    public Guid ActorUserId { get; set; }
    public string? ActorName { get; set; }
}

public sealed class ValueChangeResponse
{
    public Guid Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    public Guid AssetId { get; set; }
    public string? InventoryNumber { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public Guid AssetGroupId { get; set; }
    public string? InventoryCode { get; set; }
    public string? GroupName { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public string? OrganizationUnitName { get; set; }
    public ValueChangeType ChangeType { get; set; }
    public string ChangeTypeName { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public int? AdditionalLifeMonths { get; set; }
    public int? NewUsefulLifeMonths { get; set; }
    public decimal? NewResidualValue { get; set; }
    public string? InvoiceNumber { get; set; }
    public string Reason { get; set; } = string.Empty;
    public ValueChangeAttachmentResponse? Evidence { get; set; }
    public ValueChangeStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public ValueChangeActorResponse? Requested { get; set; }
    public ValueChangeActorResponse? Decided { get; set; }
    public string? DecisionReason { get; set; }
    public Guid? AppliedEntryId { get; set; }
    public AssetValueEntryResponse? AppliedEntry { get; set; }
    public DateOnly? EffectivePeriod { get; set; }
    public string? EffectivePeriodLabel { get; set; }
    public ValueChangeBookResponse? Book { get; set; }
    public ValueChangeBookResponse? Projection { get; set; }
    public string? ProjectionErrorCode { get; set; }
    public string? ProjectionError { get; set; }
    public Guid RowVersion { get; set; }
    public List<string> AvailableActions { get; set; } = [];
}

public sealed class ValueChangeAssetResponse
{
    public Guid AssetId { get; set; }
    public string? InventoryNumber { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public Guid AssetGroupId { get; set; }
    public string? InventoryCode { get; set; }
    public string? GroupName { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public string? OrganizationUnitName { get; set; }
    public ValueChangeBookResponse Book { get; set; } = new();
    public Guid? OpenRequestId { get; set; }
    public string? OpenRequestNumber { get; set; }
}

public sealed class ValueChangeSummaryResponse
{
    public int Total { get; set; }
    public int Submitted { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
    public int Cancelled { get; set; }
    public int AwaitingMyDecision { get; set; }
    public int MyOpen { get; set; }
}
