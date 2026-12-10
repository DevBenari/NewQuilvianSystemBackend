using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public interface IAccTaxDepositSource
    {
        Task<AccTaxDepositResult> GetTaxDepositsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken);
    }
}
