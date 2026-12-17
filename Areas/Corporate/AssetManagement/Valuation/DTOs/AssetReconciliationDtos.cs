using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;

public sealed class SubledgerReconciliationQuery
{
    public string? Period { get; set; }
}

public sealed class SubledgerResendRequest
{
    public string? Period { get; set; }
}

public sealed class SubledgerReconciliationMetadataResponse
{
    public string CurrentPeriod { get; set; } = string.Empty;
    public string CurrentPeriodLabel { get; set; } = string.Empty;
    public string? LastProcessedPeriod { get; set; }
    public string? LastProcessedPeriodLabel { get; set; }
    public List<AssetBookPeriodOptionResponse> Periods { get; set; } = [];
    public bool DispatchEnabled { get; set; }
    public bool IsCodeDispatching { get; set; }
    public bool CanResend { get; set; }
    public bool CanRetry { get; set; }
    public List<AssetMasterQueryParameterResponse> QueryParameters { get; set; } = [];
}

public sealed class SubledgerBalanceGroupResponse
{
    public Guid AssetGroupId { get; set; }
    public string InventoryCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string RoleLabel { get; set; } = string.Empty;
    public int AssetCount { get; set; }
    public decimal Amount { get; set; }
}

public sealed class SubledgerBalanceResponse
{
    public string ControlAccountCode { get; set; } = string.Empty;
    public string? ControlAccountName { get; set; }
    public bool IsKnownAccount { get; set; }
    public bool IsControlAccount { get; set; }
    public bool IsConfigured { get; set; }
    public decimal Balance { get; set; }
    public List<SubledgerBalanceGroupResponse> Groups { get; set; } = [];
    public string SourceTransactionId { get; set; } = string.Empty;
    public int VersionCount { get; set; }
    public Guid? OutboxId { get; set; }
    public string? EventNumber { get; set; }
    public string? SourceVersion { get; set; }
    public decimal? SentAmount { get; set; }
    public AccountingOutboxStatus? Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public int AttemptCount { get; set; }
    public int MaxAttempts { get; set; }
    public DateTime? LastAttemptAt { get; set; }
    public string? LastError { get; set; }
    public Guid? AccountingEventId { get; set; }
    public DateTime? QueuedAt { get; set; }
    public bool HasChanged { get; set; }
    public bool CanRetry { get; set; }
}

public sealed class SubledgerReconciliationTotalsResponse
{
    public int AssetCount { get; set; }
    public decimal CapitalizedCost { get; set; }
    public decimal AccumulatedDepreciation { get; set; }
    public decimal AccumulatedImpairment { get; set; }
    public decimal NetBookValue { get; set; }
    public int AccountCount { get; set; }
    public int NotQueued { get; set; }
    public int Held { get; set; }
    public int Pending { get; set; }
    public int Acknowledged { get; set; }
    public int Failed { get; set; }
    public int Changed { get; set; }
}

public sealed class SubledgerReconciliationResponse
{
    public DateOnly Period { get; set; }
    public string PeriodCode { get; set; } = string.Empty;
    public string PeriodLabel { get; set; } = string.Empty;
    public DateOnly AccountingDate { get; set; }
    public bool IsProcessed { get; set; }
    public Guid? RunId { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public bool DispatchEnabled { get; set; }
    public bool IsCodeDispatching { get; set; }
    public bool CanResend { get; set; }
    public SubledgerReconciliationTotalsResponse Totals { get; set; } = new();
    public List<SubledgerBalanceResponse> Items { get; set; } = [];
    public List<DepreciationIssueResponse> Warnings { get; set; } = [];
}
