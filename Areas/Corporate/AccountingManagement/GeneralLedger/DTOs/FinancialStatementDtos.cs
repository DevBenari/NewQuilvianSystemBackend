using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs
{
    public class IncomeStatementQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public Guid? CostCenterId { get; set; }

        public bool IncludeZeroAccounts { get; set; }
    }

    public class IncomeStatementResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public DateTime YearToDateStartDate { get; set; }

        public bool ComparisonAvailable { get; set; }

        public string? ComparisonPeriodCode { get; set; }

        public string? ComparisonPeriodName { get; set; }

        public string? ComparisonUnavailableReason { get; set; }

        public Guid? CostCenterId { get; set; }

        public string? CostCenterCode { get; set; }

        public string? CostCenterName { get; set; }

        public string? CostCenterNotice { get; set; }

        public List<FinancialStatementSectionResponse> Sections { get; set; } = new();

        public FinancialStatementAmountsResponse NetIncome { get; set; } = new();
    }

    public class BalanceSheetQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public bool IncludeZeroAccounts { get; set; }
    }

    public class BalanceSheetResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        public DateTime AsOfDate { get; set; }

        public bool ComparisonAvailable { get; set; }

        public DateTime? ComparisonAsOfDate { get; set; }

        public string? ComparisonUnavailableReason { get; set; }

        public List<FinancialStatementSectionResponse> Sections { get; set; } = new();

        public FinancialStatementAmountsResponse TotalLiabilitiesAndEquity { get; set; } = new();

        public bool IsBalanced { get; set; }

        public bool? ComparisonIsBalanced { get; set; }

        public decimal Difference { get; set; }

        public decimal? ComparisonDifference { get; set; }

        public List<int> UnclosedFiscalYears { get; set; } = new();

        public int UnclassifiedAccountCount { get; set; }

        public List<FinancialStatementClassificationGapResponse> ClassificationGaps { get; set; } = new();
    }

    public class FinancialRatioQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class FinancialRatioResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        public DateTime AsOfDate { get; set; }

        public DateTime YearToDateStartDate { get; set; }

        public bool ComparisonAvailable { get; set; }

        public DateTime? ComparisonAsOfDate { get; set; }

        public string? ComparisonUnavailableReason { get; set; }

        public bool IsBalanced { get; set; }

        public bool? ComparisonIsBalanced { get; set; }

        public List<FinancialStatementClassificationGapResponse> ClassificationGaps { get; set; } = new();

        public List<FinancialStatementClassificationGapResponse> ComparisonClassificationGaps { get; set; } = new();

        public List<FinancialRatioRowResponse> Ratios { get; set; } = new();
    }

    public class FinancialRatioRowResponse
    {
        public FinancialRatioCode Code { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Formula { get; set; } = string.Empty;

        public FinancialRatioUnit Unit { get; set; }

        public FinancialRatioValueResponse Current { get; set; } = new();

        public FinancialRatioValueResponse Comparison { get; set; } = new();
    }

    public class FinancialRatioValueResponse
    {
        public FinancialRatioStatus Status { get; set; }

        public decimal? Value { get; set; }

        public decimal? Numerator { get; set; }

        public decimal? Denominator { get; set; }

        public decimal? DenominatorOpening { get; set; }

        public decimal? DenominatorClosing { get; set; }

        public string? Reason { get; set; }

        public string? Note { get; set; }
    }

    public class FinancialStatementClassificationGapResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public ClassificationGapKind GapKind { get; set; }
    }

    public class FinancialStatementSectionResponse
    {
        public AccountType AccountType { get; set; }

        public string Title { get; set; } = string.Empty;

        public List<FinancialStatementRowResponse> Rows { get; set; } = new();

        public FinancialStatementAmountsResponse Total { get; set; } = new();
    }

    public class FinancialStatementRowResponse
    {
        public FinancialStatementRowKind RowKind { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? ParentAccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int Depth { get; set; }

        public bool IsActive { get; set; }

        public FinancialStatementAmountsResponse Amounts { get; set; } = new();
    }

    public class FinancialStatementAmountsResponse
    {
        public decimal Current { get; set; }

        public decimal? Comparison { get; set; }

        public decimal? Variance { get; set; }

        public decimal? CurrentYearToDate { get; set; }

        public decimal? ComparisonYearToDate { get; set; }

        public decimal? VarianceYearToDate { get; set; }
    }

    public class RevenueTargetQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class RevenueTargetResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        public int PeriodMonth { get; set; }

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public DateTime YearToDateStartDate { get; set; }

        public bool TargetAvailable { get; set; }

        public Guid? TargetBudgetId { get; set; }

        public int? TargetVersionNo { get; set; }

        public DateTime? TargetApprovedAt { get; set; }

        public string? TargetUnavailableReason { get; set; }

        public List<RevenueTargetRowResponse> Rows { get; set; } = new();

        public RevenueTargetAmountsResponse Total { get; set; } = new();
    }

    public class RevenueTargetRowResponse
    {
        public FinancialStatementRowKind RowKind { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? ParentAccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int Depth { get; set; }

        public bool IsActive { get; set; }

        public RevenueTargetAmountsResponse Amounts { get; set; } = new();
    }

    public class RevenueTargetAmountsResponse
    {
        public decimal? MonthTarget { get; set; }

        public decimal MonthActual { get; set; }

        public decimal? MonthVariance { get; set; }

        public decimal? MonthAchievement { get; set; }

        public decimal? YearToDateTarget { get; set; }

        public decimal YearToDateActual { get; set; }

        public decimal? YearToDateVariance { get; set; }

        public decimal? YearToDateAchievement { get; set; }

        public decimal? AnnualTarget { get; set; }

        public decimal? RemainingTarget { get; set; }
    }

    public class ExpenseBudgetActualQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public Guid? CostCenterId { get; set; }
    }

    public class ExpenseBudgetActualResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public int FiscalYear { get; set; }

        public int PeriodMonth { get; set; }

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public DateTime YearToDateStartDate { get; set; }

        public bool BudgetAvailable { get; set; }

        public Guid? BudgetId { get; set; }

        public int? BudgetVersionNo { get; set; }

        public DateTime? BudgetApprovedAt { get; set; }

        public string? BudgetUnavailableReason { get; set; }

        public Guid? CostCenterId { get; set; }

        public string? CostCenterCode { get; set; }

        public string? CostCenterName { get; set; }

        public string? CostCenterNotice { get; set; }

        public string? AllocationNotice { get; set; }

        public List<ExpenseBudgetActualRowResponse> Rows { get; set; } = new();

        public ExpenseBudgetActualAmountsResponse Total { get; set; } = new();
    }

    public class ExpenseBudgetActualRowResponse
    {
        public FinancialStatementRowKind RowKind { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? ParentAccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int Depth { get; set; }

        public bool IsActive { get; set; }

        public ExpenseBudgetActualAmountsResponse Amounts { get; set; } = new();
    }

    public class ExpenseBudgetActualAmountsResponse
    {
        public decimal? MonthBudget { get; set; }

        public decimal MonthActual { get; set; }

        public decimal? MonthVariance { get; set; }

        public decimal? MonthUsage { get; set; }

        public BudgetUsageFlag? MonthFlag { get; set; }

        public decimal? YearToDateBudget { get; set; }

        public decimal YearToDateActual { get; set; }

        public decimal? YearToDateVariance { get; set; }

        public decimal? YearToDateUsage { get; set; }

        public BudgetUsageFlag? YearToDateFlag { get; set; }

        public decimal? AnnualBudget { get; set; }

        public decimal? RemainingBudget { get; set; }
    }

    public class TaxAccountSummaryQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class TaxAccountSummaryResponse
    {
        public Guid LegalEntityId { get; set; }

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public int TaggedAccountCount { get; set; }

        public List<TaxAccountSummaryGroupResponse> Groups { get; set; } = new();
    }

    public class TaxAccountSummaryGroupResponse
    {
        public AccountTaxType TaxType { get; set; }

        public string TaxTypeName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public string AccountTypeName { get; set; } = string.Empty;

        public List<TaxAccountSummaryRowResponse> Rows { get; set; } = new();

        public TaxAccountSummaryAmountsResponse Subtotal { get; set; } = new();
    }

    public class TaxAccountSummaryRowResponse
    {
        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public TaxAccountSummaryAmountsResponse Amounts { get; set; } = new();
    }

    public class TaxAccountSummaryAmountsResponse
    {
        public decimal OpeningBalance { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public decimal ClosingBalance { get; set; }
    }

    public class UnitIncomeStatementQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }
    }

    public class UnitIncomeStatementDetailQuery
    {
        public Guid LegalEntityId { get; set; }

        public string? PeriodCode { get; set; }

        public string? RowKey { get; set; }
    }

    public class UnitIncomeStatementResponse
    {
        public Guid LegalEntityId { get; set; }

        public string LegalEntityName { get; set; } = string.Empty;

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public CostAllocationPeriodState AllocationState { get; set; }

        public string AllocationStateName { get; set; } = string.Empty;

        public List<UnitIncomeStatementGroupResponse> Groups { get; set; } = new();

        public UnitIncomeStatementAmountsResponse Total { get; set; } = new();

        public List<string> Notices { get; set; } = new();
    }

    public class UnitIncomeStatementGroupResponse
    {
        public UnitIncomeStatementGroupKind GroupKind { get; set; }

        public string GroupName { get; set; } = string.Empty;

        public List<UnitIncomeStatementRowResponse> Rows { get; set; } = new();

        public UnitIncomeStatementAmountsResponse Subtotal { get; set; } = new();
    }

    public class UnitIncomeStatementAmountsResponse
    {
        public decimal Revenue { get; set; }

        public decimal DirectExpense { get; set; }

        public decimal ProfitBeforeAllocation { get; set; }

        public decimal Allocation { get; set; }

        public decimal ProfitAfterAllocation { get; set; }
    }

    public class UnitIncomeStatementRowResponse : UnitIncomeStatementAmountsResponse
    {
        public string RowKey { get; set; } = string.Empty;

        public Guid? CostCenterId { get; set; }

        public string? CostCenterCode { get; set; }

        public string CostCenterName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public UnitIncomeStatementGroupKind GroupKind { get; set; }

        public string GroupName { get; set; } = string.Empty;
    }

    public class UnitIncomeStatementDetailResponse
    {
        public Guid LegalEntityId { get; set; }

        public string LegalEntityName { get; set; } = string.Empty;

        public string PeriodCode { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty;

        public DateTime PeriodStartDate { get; set; }

        public DateTime PeriodEndDate { get; set; }

        public CostAllocationPeriodState AllocationState { get; set; }

        public string AllocationStateName { get; set; } = string.Empty;

        public UnitIncomeStatementRowResponse Row { get; set; } = new();

        public List<UnitIncomeStatementDetailSectionResponse> Sections { get; set; } = new();

        public decimal ProfitBeforeAllocation { get; set; }

        public decimal ProfitAfterAllocation { get; set; }
    }

    public class UnitIncomeStatementDetailSectionResponse
    {
        public AccountType AccountType { get; set; }

        public string SectionName { get; set; } = string.Empty;

        public List<UnitIncomeStatementDetailLineResponse> Lines { get; set; } = new();

        public decimal TotalBeforeAllocation { get; set; }

        public decimal TotalAfterAllocation { get; set; }
    }

    public class UnitIncomeStatementDetailLineResponse
    {
        public FinancialStatementRowKind RowKind { get; set; }

        public Guid? AccountId { get; set; }

        public Guid? ParentAccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public int AccountLevel { get; set; }

        public bool IsActive { get; set; }

        public bool IsAllocationAccount { get; set; }

        public decimal BeforeAllocation { get; set; }

        public decimal AfterAllocation { get; set; }
    }
}
