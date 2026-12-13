using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

/// <summary>
/// Antarmuka transaksi pajak Finance untuk Accounting (BE-FIN-156, BE-FIN-160 kriteria 9–10; Lampiran A bagian 14).
/// Baca saja; galat tak terduga dibiarkan naik supaya Accounting menampilkan "gagal dibaca", bukan daftar kosong.
/// </summary>
/// <remarks>
/// Konstruktor sengaja ringan: Accounting membangun kelas ini pada setiap endpoint Buku Besar. Sumber modul lain dicari
/// oleh <see cref="FinanceTaxPeriodSummaryService"/> saat dipakai, bukan saat dibangun, sehingga tidak ada siklus DI.
/// </remarks>
public sealed class FinanceTaxTransactionSource : IAccTaxTransactionSource
{
    private readonly FinanceTaxRowReader _reader;
    private readonly FinanceTaxPeriodSummaryService _summaryService;

    public FinanceTaxTransactionSource(FinanceTaxRowReader reader, FinanceTaxPeriodSummaryService summaryService)
    {
        _reader = reader;
        _summaryService = summaryService;
    }

    public string SourceModule => FinanceTaxPeriodSummaryService.FinanceModule;

    public string SourceName => FinanceTaxPeriodSummaryService.FinanceModule;

    public async Task<AccTaxSourceResult> GetTaxTransactionsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken)
    {
        var unavailable = await _reader.GetLegalEntityUnavailableReasonAsync(query.LegalEntityId, cancellationToken);
        if (unavailable is not null)
            return new AccTaxSourceResult { Available = false, UnavailableReason = unavailable };

        var rows = await _reader.ReadAsync(
            query.LegalEntityId,
            DateOnly.FromDateTime(query.StartDate),
            DateOnly.FromDateTime(query.EndDate),
            cancellationToken);

        await _summaryService.ApplyRowDepositStatusAsync(query.LegalEntityId, rows, cancellationToken);

        return new AccTaxSourceResult
        {
            Available = true,
            Rows = rows.OrderBy(x => x.BookingDate)
                .ThenBy(x => x.DocumentNumber, StringComparer.Ordinal)
                .ThenBy(x => x.RowId, StringComparer.Ordinal)
                .ToList()
        };
    }
}
