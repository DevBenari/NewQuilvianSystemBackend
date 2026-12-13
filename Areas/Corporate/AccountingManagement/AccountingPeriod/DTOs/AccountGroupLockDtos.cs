using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.DTOs
{
    public class LockAccountGroupRequest
    {
        public Guid? AccountId { get; set; }

        [MaxLength(500, ErrorMessage = "Catatan paling banyak 500 karakter.")]
        public string? Note { get; set; }
    }

    public class UnlockAccountGroupRequest
    {
        [MaxLength(500, ErrorMessage = "Alasan paling banyak 500 karakter.")]
        public string? Reason { get; set; }
    }

    public class AccountGroupLockOverviewResponse
    {
        public Guid AccountingPeriodId { get; set; }

        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public AccountingPeriodStatus PeriodStatus { get; set; }

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public bool CanChangeLocks { get; set; }

        public int LockedGroupCount { get; set; }

        public List<AccountGroupLockRowResponse> Groups { get; set; } = new();
    }

    public class AccountGroupLockRowResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public int AccountLevel { get; set; }

        public Guid? ParentAccountId { get; set; }

        public bool IsActive { get; set; }

        public bool IsLocked { get; set; }

        public Guid? LockedBy { get; set; }

        public string? LockedByName { get; set; }

        public DateTime? LockedAt { get; set; }

        public string? LockNote { get; set; }

        public AccountGroupLockAncestorResponse? LockedByAncestor { get; set; }
    }

    public class AccountGroupLockAncestorResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;
    }

    public class AccountGroupLockHistoryResponse
    {
        public Guid Id { get; set; }

        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public AccountGroupLockAction Action { get; set; }

        public string ActionName { get; set; } = string.Empty;

        public Guid ActionBy { get; set; }

        public string? ActionByName { get; set; }

        public DateTime ActionAt { get; set; }

        public string? Note { get; set; }
    }

    public class AccountGroupLockPendingJournalResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int DraftCount { get; set; }

        public int PendingApprovalCount { get; set; }

        public int ApprovedCount { get; set; }

        public int RejectedCount { get; set; }

        public int TotalCount { get; set; }

        public List<string> SampleJournalNumbers { get; set; } = new();
    }
}
