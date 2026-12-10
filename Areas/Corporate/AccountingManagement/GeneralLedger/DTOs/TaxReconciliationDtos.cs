using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs
{
    public class TaxReconciliationQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class TaxTransactionQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public int? TaxType { get; set; }

        public string? SourceModule { get; set; }

        public bool? OnlyUnlinked { get; set; }

        public int? PageNumber { get; set; }

        public int? PageSize { get; set; }
    }

    public class TaxJournalLineQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public int? TaxType { get; set; }
    }

    public class TaxReconciliationResponse
    {
        public Guid LegalEntityId { get; set; }

        public string LegalEntityName { get; set; } = string.Empty;

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public int TaggedAccountCount { get; set; }

        public List<TaxReconciliationSourceResponse> Sources { get; set; } = new();

        public TaxReconciliationSourceResponse DepositSource { get; set; } = new();

        public List<TaxReconciliationRowResponse> Rows { get; set; } = new();

        public List<TaxReconciliationDepositResponse> Deposits { get; set; } = new();

        public List<string> Notices { get; set; } = new();
    }

    public class TaxReconciliationSourceResponse
    {
        public string SourceModule { get; set; } = string.Empty;

        public string SourceName { get; set; } = string.Empty;

        public TaxSourceAvailability Availability { get; set; }

        public string AvailabilityName { get; set; } = string.Empty;

        public string? Message { get; set; }

        public int RowCount { get; set; }

        public int UncountedRowCount { get; set; }

        public bool MaskingCorrected { get; set; }
    }

    public class TaxReconciliationRowResponse
    {
        public AccountTaxType TaxType { get; set; }

        public string TaxTypeName { get; set; } = string.Empty;

        public TaxReconciliationSide Side { get; set; }

        public string SideName { get; set; } = string.Empty;

        public string LedgerSideLabel { get; set; } = string.Empty;

        public List<string> ExpectedSources { get; set; } = new();

        public decimal? SourceAmount { get; set; }

        public decimal? LedgerAmount { get; set; }

        public decimal? Difference { get; set; }

        public TaxReconciliationStatus Status { get; set; }

        public string StatusName { get; set; } = string.Empty;

        public string? StatusNote { get; set; }

        public int UnlinkedTransactionCount { get; set; }

        public int UnreferencedJournalLineCount { get; set; }
    }

    public class TaxReconciliationDepositResponse
    {
        public AccountTaxType TaxType { get; set; }

        public string TaxTypeName { get; set; } = string.Empty;

        public DateTime DepositDate { get; set; }

        public string Ntpn { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public bool IsCancelled { get; set; }

        public string? CancelReason { get; set; }

        public string? JournalNumber { get; set; }
    }

    public class TaxTransactionPagedResponse
    {
        public List<TaxTransactionRowResponse> Items { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalData { get; set; }

        public int TotalPage { get; set; }

        public List<TaxReconciliationSourceResponse> Sources { get; set; } = new();
    }

    public class TaxTransactionRowResponse
    {
        public string SourceModule { get; set; } = string.Empty;

        public string SourceName { get; set; } = string.Empty;

        public string RowId { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public string TaxPeriodCode { get; set; } = string.Empty;

        public string DocumentType { get; set; } = string.Empty;

        public string DocumentNumber { get; set; } = string.Empty;

        public AccountTaxType TaxType { get; set; }

        public string TaxTypeName { get; set; } = string.Empty;

        public AccTaxDirection Direction { get; set; }

        public string DirectionName { get; set; } = string.Empty;

        public TaxReconciliationSide Side { get; set; }

        public string SideName { get; set; } = string.Empty;

        public decimal? TaxBase { get; set; }

        public string? TaxBaseEmptyReason { get; set; }

        public decimal? TaxRatePercent { get; set; }

        public string? TaxRateEmptyReason { get; set; }

        public decimal TaxAmount { get; set; }

        public AccTaxRowStatus RowStatus { get; set; }

        public string RowStatusName { get; set; } = string.Empty;

        public string? CorrectsRowId { get; set; }

        public bool IsCorrected { get; set; }

        public bool Counted { get; set; }

        public string? NotCountedReason { get; set; }

        public TaxDepositStatus DepositStatus { get; set; }

        public string DepositStatusName { get; set; } = string.Empty;

        public DateTime? DepositDate { get; set; }

        public string? Ntpn { get; set; }

        public string? DepositNote { get; set; }

        public string? WithholdingSlipNumber { get; set; }

        public string? WithholdingSlipEmptyReason { get; set; }

        public TaxJournalLinkStatus JournalLinkStatus { get; set; }

        public string JournalLinkStatusName { get; set; } = string.Empty;

        public Guid? JournalId { get; set; }

        public string? JournalNumber { get; set; }

        public string? JournalNote { get; set; }

        public AccTaxPartyKind PartyKind { get; set; }

        public string PartyKindName { get; set; } = string.Empty;

        public string PartyName { get; set; } = string.Empty;

        public string? PartyTaxIdMasked { get; set; }

        public string? PartyTaxIdEmptyReason { get; set; }

        public string? Description { get; set; }
    }

    public class TaxJournalLineListResponse
    {
        public AccountTaxType TaxType { get; set; }

        public string TaxTypeName { get; set; } = string.Empty;

        public List<TaxJournalLineResponse> Items { get; set; } = new();
    }

    public class TaxJournalLineResponse
    {
        public Guid JournalId { get; set; }

        public string JournalNumber { get; set; } = string.Empty;

        public DateTime AccountingDate { get; set; }

        public string JournalTypeCode { get; set; } = string.Empty;

        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public TaxReconciliationSide Side { get; set; }

        public decimal Amount { get; set; }

        public string? LineDescription { get; set; }

        public LedgerSourceKind SourceKind { get; set; }

        public string SourceLabel { get; set; } = string.Empty;
    }
}
