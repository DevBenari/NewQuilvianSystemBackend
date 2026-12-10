using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public interface IAccTaxTransactionSource
    {
        string SourceModule { get; }

        string SourceName { get; }

        Task<AccTaxSourceResult> GetTaxTransactionsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken);
    }
}
