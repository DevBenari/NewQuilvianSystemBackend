using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;

public sealed class AssetBookPagedQuery
{
    public string? AsOfPeriod { get; set; }
    public string? Search { get; set; }
    public Guid? AssetGroupId { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public bool? IsCapitalized { get; set; }
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class AssetBookListItemResponse
{
    public Guid AssetId { get; set; }
    public string? InventoryNumber { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public Guid AssetGroupId { get; set; }
    public string? InventoryCode { get; set; }
    public string? GroupName { get; set; }
    public string? CategoryName { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public string? OrganizationUnitName { get; set; }
    public AssetAcquisitionType AcquisitionType { get; set; }
    public string AcquisitionTypeName { get; set; } = string.Empty;
    public DateOnly AcquisitionDate { get; set; }
    public bool IsCapitalized { get; set; }
    public bool IsDepreciable { get; set; }
    public AssetBookStatus BookStatus { get; set; }
    public string BookStatusName { get; set; } = string.Empty;
    public decimal AcquisitionCost { get; set; }
    public decimal PriceCorrection { get; set; }
    public decimal CapitalizedImprovement { get; set; }
    public decimal CapitalizedCost { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal AccumulatedImpairment { get; set; }
    public decimal NetBookValue { get; set; }
    public decimal PeriodDepreciation { get; set; }
}

public sealed class AssetBookTotalsResponse
{
    public DateOnly AsOfPeriod { get; set; }
    public string AsOfPeriodLabel { get; set; } = string.Empty;
    public bool IsPeriodProcessed { get; set; }
    public DateOnly? LastProcessedPeriod { get; set; }
    public string? LastProcessedPeriodLabel { get; set; }
    public int AssetCount { get; set; }
    public int CapitalizedCount { get; set; }
    public decimal AcquisitionCost { get; set; }
    public decimal CapitalizedAcquisitionCost { get; set; }
    public decimal PriceCorrection { get; set; }
    public decimal CapitalizedImprovement { get; set; }
    public decimal CapitalizedCost { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal AccumulatedImpairment { get; set; }
    public decimal NetBookValue { get; set; }
    public decimal PeriodDepreciation { get; set; }
}

public sealed class AssetBookDetailResponse
{
    public Guid AssetId { get; set; }
    public string? InventoryNumber { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public Guid AssetGroupId { get; set; }
    public string? InventoryCode { get; set; }
    public string? GroupName { get; set; }
    public string? CategoryName { get; set; }
    public Guid? OrganizationUnitId { get; set; }
    public string? OrganizationUnitName { get; set; }
    public string? LocationName { get; set; }
    public AssetAcquisitionType AcquisitionType { get; set; }
    public string AcquisitionTypeName { get; set; } = string.Empty;
    public DateOnly AcquisitionDate { get; set; }
    public DateOnly ReadyForUseDate { get; set; }
    public bool IsCapitalized { get; set; }
    public bool IsDepreciable { get; set; }
    public AssetBookStatus BookStatus { get; set; }
    public string BookStatusName { get; set; } = string.Empty;
    public DateTime? StoppedAt { get; set; }
    public decimal AcquisitionCost { get; set; }
    public decimal PriceCorrection { get; set; }
    public decimal CapitalizedImprovement { get; set; }
    public decimal CapitalizedCost { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal AccumulatedImpairment { get; set; }
    public decimal NetBookValue { get; set; }
    public decimal ResidualValue { get; set; }
    public int UsefulLifeMonths { get; set; }
    public int DepreciatedMonths { get; set; }
    public int RemainingMonths { get; set; }
    public bool HasEstimateOverride { get; set; }
    public DateOnly DepreciationStartPeriod { get; set; }
    public string DepreciationStartPeriodLabel { get; set; } = string.Empty;
    public DateOnly? LastDepreciatedPeriod { get; set; }
    public string? LastDepreciatedPeriodLabel { get; set; }
    public int EntryCount { get; set; }
    public Guid? OpenValueChangeId { get; set; }
    public string? OpenValueChangeNumber { get; set; }
}

public sealed class AssetBookPeriodOptionResponse
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsProcessed { get; set; }
}

public sealed class AssetBookFilterOptionResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class AssetBookMetadataResponse
{
    public string CurrentPeriod { get; set; } = string.Empty;
    public string CurrentPeriodLabel { get; set; } = string.Empty;
    public string? LastProcessedPeriod { get; set; }
    public string? LastProcessedPeriodLabel { get; set; }
    public List<AssetBookPeriodOptionResponse> Periods { get; set; } = [];
    public List<AssetBookFilterOptionResponse> Groups { get; set; } = [];
    public List<AssetBookFilterOptionResponse> Units { get; set; } = [];
    public List<AssetMasterSortOptionResponse> SortOptions { get; set; } = [];
    public List<AssetMasterSortOptionResponse> ReportSortOptions { get; set; } = [];
    public List<AssetMasterQueryParameterResponse> QueryParameters { get; set; } = [];
    public int MaxExportRows { get; set; }
}
