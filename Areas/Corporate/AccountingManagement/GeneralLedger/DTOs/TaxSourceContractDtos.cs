using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs
{
    public class AccTaxSourceQuery
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }

    public class AccTaxSourceResult
    {
        public bool Available { get; set; }

        public string? UnavailableReason { get; set; }

        public List<AccTaxTransactionRow> Rows { get; set; } = new();
    }

    public class AccTaxTransactionRow
    {
        public string RowId { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public string TaxPeriodCode { get; set; } = string.Empty;

        public string DocumentType { get; set; } = string.Empty;

        public string DocumentNumber { get; set; } = string.Empty;

        public AccountTaxType TaxType { get; set; }

        public AccTaxDirection Direction { get; set; }

        public decimal? TaxBase { get; set; }

        public string? TaxBaseEmptyReason { get; set; }

        public decimal? TaxRatePercent { get; set; }

        public string? TaxRateEmptyReason { get; set; }

        public decimal TaxAmount { get; set; }

        public AccTaxRowStatus RowStatus { get; set; }

        public string? CorrectsRowId { get; set; }

        public bool IsCorrected { get; set; }

        public int? DepositStatus { get; set; }

        public DateTime? DepositDate { get; set; }

        public string? Ntpn { get; set; }

        public string? DepositEmptyReason { get; set; }

        public string? WithholdingSlipNumber { get; set; }

        public string? WithholdingSlipEmptyReason { get; set; }

        public string? EventSourceModule { get; set; }

        public string? EventSourceTransactionId { get; set; }

        public string? EventTypeCode { get; set; }

        public string? EventSourceVersion { get; set; }

        public string? EventEmptyReason { get; set; }

        public AccTaxPartyKind PartyKind { get; set; }

        public string PartyName { get; set; } = string.Empty;

        public string? PartyTaxIdMasked { get; set; }

        public string? PartyTaxIdEmptyReason { get; set; }

        public string? Description { get; set; }
    }

    public class AccTaxDepositResult
    {
        public bool Available { get; set; }

        public string? UnavailableReason { get; set; }

        public List<AccTaxDepositRow> Deposits { get; set; } = new();
    }

    public class AccTaxDepositRow
    {
        public string DepositId { get; set; } = string.Empty;

        public AccountTaxType TaxType { get; set; }

        public string TaxPeriodCode { get; set; } = string.Empty;

        public DateTime DepositDate { get; set; }

        public string Ntpn { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public bool IsCancelled { get; set; }

        public string? CancelReason { get; set; }

        public string? EventSourceModule { get; set; }

        public string? EventSourceTransactionId { get; set; }

        public string? EventTypeCode { get; set; }

        public string? EventSourceVersion { get; set; }
    }
}
