using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

/// <summary>
/// Antarmuka setoran pajak untuk Accounting (BE-FIN-159 kriteria 8, FIN-DES-157, Lampiran A 14.4). Mengembalikan setoran
/// menurut <b>masa pajak</b> (<c>PeriodCode</c>), bukan tanggal setor, termasuk yang sudah dibatalkan. Baca saja.
/// </summary>
public sealed class FinanceTaxDepositSource : IAccTaxDepositSource
{
    private readonly ApplicationDbContext _dbContext;
    private readonly FinanceTaxRowReader _reader;

    public FinanceTaxDepositSource(ApplicationDbContext dbContext, FinanceTaxRowReader reader)
    {
        _dbContext = dbContext;
        _reader = reader;
    }

    public async Task<AccTaxDepositResult> GetTaxDepositsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken)
    {
        var unavailable = await _reader.GetLegalEntityUnavailableReasonAsync(query.LegalEntityId, cancellationToken);
        if (unavailable is not null)
            return new AccTaxDepositResult { Available = false, UnavailableReason = unavailable };

        int year;
        int month;
        try
        {
            (year, month) = FinanceTaxPeriod.Parse(query.PeriodCode);
        }
        catch (TaxDepositBadRequestException exception)
        {
            return new AccTaxDepositResult { Available = false, UnavailableReason = exception.Message };
        }

        var deposits = await _dbContext.FinTaxDeposits.AsNoTracking()
            .Where(x => !x.IsDelete && x.LegalEntityId == query.LegalEntityId
                        && x.TaxPeriodYear == year && x.TaxPeriodMonth == month)
            .OrderBy(x => x.DepositDate)
            .ThenBy(x => x.CreateDateTime)
            .ToListAsync(cancellationToken);

        var periodCode = FinanceTaxPeriod.Format(year, month);

        return new AccTaxDepositResult
        {
            Available = true,
            Deposits = deposits.Select(x => new AccTaxDepositRow
            {
                DepositId = x.Id.ToString(),
                TaxType = FinTaxDepositTypes.ToInterfaceTaxType(x.DepositTaxType),
                TaxPeriodCode = periodCode,
                DepositDate = x.DepositDate.ToDateTime(TimeOnly.MinValue),
                Ntpn = x.Ntpn,
                Amount = x.Amount,
                IsCancelled = x.IsCancel,
                CancelReason = x.IsCancel ? x.CancelReason : null
            }).ToList()
        };
    }
}
