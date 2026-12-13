using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

/// <summary>Kontrak generator nomor setoran pajak resmi Finance (SPJ-YYYYMMDD0001, FIN-DES-155).</summary>
public interface IFinanceTaxDepositNumberGenerator
{
    /// <summary>
    /// Menerbitkan nomor setoran pajak baru. Atomic dan aman terhadap permintaan bersamaan
    /// (NumberSeriesAllocator); tidak memakai COUNT/MAX+1.
    /// </summary>
    Task<string> GenerateAsync(Guid actorUserId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Generator nomor setoran pajak: kunci <c>FIN_TAX_DEPOSIT</c>, awalan <c>SPJ</c>, reset harian, empat digit
/// (tumbuh tanpa batas bila melewati 9999), sama polanya dengan <c>FinanceReceivableNumberGenerator</c>.
/// </summary>
public sealed class FinanceTaxDepositNumberGenerator : IFinanceTaxDepositNumberGenerator
{
    private const string SequenceKey = "FIN_TAX_DEPOSIT";
    private const string Prefix = "SPJ";
    private const int SequenceDigits = 4;
    private static readonly Guid SystemFallbackUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    private readonly NumberSeriesAllocator _allocator;

    public FinanceTaxDepositNumberGenerator(NumberSeriesAllocator allocator)
    {
        _allocator = allocator;
    }

    public async Task<string> GenerateAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var effectiveUserId = actorUserId == Guid.Empty ? SystemFallbackUserId : actorUserId;
        var request = new NumberAllocationRequest(
            SequenceKey: SequenceKey,
            Prefix: Prefix,
            ResetPolicy: NumberSeriesResetPolicies.Daily,
            SequenceDigits: SequenceDigits,
            ActorUserId: effectiveUserId,
            Instant: DateTimeOffset.UtcNow,
            MinimumValue: 0,
            CompactScopeFormat: true,
            AllowSequenceOverflow: true);

        return await _allocator.AllocateAsync(request, cancellationToken);
    }
}
