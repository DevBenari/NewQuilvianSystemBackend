using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;

public sealed class AccountingOutboxPagedQuery
{
    public string? Search { get; set; }
    public AccountingOutboxStatus? Status { get; set; }
    public string? EventTypeCode { get; set; }
    public Guid? SourceDocumentId { get; set; }
    public string? SortDirection { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class AccountingOutboxComponentResponse
{
    public string ComponentCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public sealed class AccountingOutboxSubledgerResponse
{
    public string? AccountingPeriodCode { get; set; }
    public string? ControlAccountCode { get; set; }
}

public sealed class AccountingOutboxItemResponse
{
    public Guid Id { get; set; }
    public string EventNumber { get; set; } = string.Empty;
    public string EventTypeCode { get; set; } = string.Empty;
    public string EventTypeLabel { get; set; } = string.Empty;
    public bool IsCodeDispatching { get; set; }
    public string SourceTransactionId { get; set; } = string.Empty;
    public string SourceVersion { get; set; } = string.Empty;
    public DateOnly AccountingDate { get; set; }
    public DateOnly DocumentDate { get; set; }
    public decimal Amount { get; set; }
    public Guid? CostCenterId { get; set; }
    public string? CostCenterCode { get; set; }
    public string? CostCenterName { get; set; }
    public List<AccountingOutboxComponentResponse> Components { get; set; } = [];
    public AccountingOutboxSubledgerResponse? SubledgerBalance { get; set; }
    public string SourceDocumentType { get; set; } = string.Empty;
    public string SourceDocumentTypeLabel { get; set; } = string.Empty;
    public Guid SourceDocumentId { get; set; }
    public string? SourceDocumentNumber { get; set; }
    public AccountingOutboxStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public int AttemptCount { get; set; }
    public int MaxAttempts { get; set; }
    public DateTime? LastAttemptAt { get; set; }
    public string? LastError { get; set; }
    public Guid? AccountingEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool CanRetry { get; set; }
}

public sealed class AccountingOutboxCodeSummaryResponse
{
    public string EventTypeCode { get; set; } = string.Empty;
    public string EventTypeLabel { get; set; } = string.Empty;
    public bool IsListed { get; set; }
    public bool IsDispatching { get; set; }
    public int Pending { get; set; }
    public int Held { get; set; }
    public int Acknowledged { get; set; }
    public int Failed { get; set; }
}

public sealed class AccountingOutboxSummaryResponse
{
    public bool DispatchEnabled { get; set; }
    public int MaxAttempts { get; set; }
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Held { get; set; }
    public int Acknowledged { get; set; }
    public int Failed { get; set; }
    public List<AccountingOutboxCodeSummaryResponse> Codes { get; set; } = [];
}
