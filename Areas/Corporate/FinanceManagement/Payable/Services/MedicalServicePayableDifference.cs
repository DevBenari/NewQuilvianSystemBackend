using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>Alasan selisih belum selesai (kamus BE-MDF-ADJ-001). Nilai ini juga dikirim ke FE.</summary>
public static class MedicalServicePayableDifferenceReasons
{
    /// <summary>Ada penyesuaian utang REQUESTED yang menunggu keputusan Finance (selisih sementara).</summary>
    public const string PendingFinanceDecision = "PENDING_FINANCE_DECISION";

    /// <summary>Nilai jasa berbeda dari nilai efektif utang dan ada penyesuaian yang ditolak Finance.</summary>
    public const string FinanceRejected = "FINANCE_REJECTED";

    /// <summary>Nilai jasa berbeda dari nilai efektif utang tanpa penyesuaian yang menjelaskan.</summary>
    public const string Mismatch = "MISMATCH";
}

/// <summary>
/// Selisih antara nilai jasa di Medical Fee dan nilai efektif utang AP (R-1, keputusan pemilik 18 Desember 2026).
/// Selisih adalah keadaan TURUNAN, bukan kolom: <c>DifferenceAmount = fee.FinalAmount − (OriginalAmount − AdjustedAmount)</c>;
/// selisih belum selesai bila nilainya tidak nol ATAU ada penyesuaian utang REQUESTED pada utang itu.
/// Rumus nilai efektif sama dengan <c>MedicalFeePaymentTraceReader</c> (kode AP_PAYABLE_MISMATCH); keduanya memakai
/// <see cref="HasAmountMismatch"/>.
/// </summary>
public sealed record MedicalServicePayableDifference(
    Guid PayableId,
    string PayableNumber,
    decimal? FeeFinalAmount,
    decimal EffectivePayableAmount,
    decimal DifferenceAmount,
    int PendingAdjustmentCount,
    int RejectedAdjustmentCount,
    string? Reason)
{
    public bool HasUnresolvedDifference => Reason is not null;

    /// <summary>Nilai efektif utang: nilai awal dikurangi koreksi bersih (DEBIT menambah Adjusted, CREDIT mengurangi).</summary>
    public static decimal EffectiveAmount(decimal originalAmount, decimal adjustedAmount) => originalAmount - adjustedAmount;

    /// <summary>True bila nilai jasa berbeda dari nilai efektif utang. Satu-satunya rumus perbandingan.</summary>
    public static bool HasAmountMismatch(decimal originalAmount, decimal adjustedAmount, decimal feeFinalAmount) =>
        EffectiveAmount(originalAmount, adjustedAmount) != feeFinalAmount;

    /// <summary>
    /// Penilaian murni. <paramref name="feeFinalAmount"/> null = hasil jasa tidak ditemukan sehingga tidak ada pembanding nilai
    /// (selisih nilai dianggap nol; penyesuaian REQUESTED tetap dihitung). Utang CANCELLED tidak pernah berselisih:
    /// tidak dapat dibayar dan sudah diabaikan jalur hilir Medical Fee.
    /// </summary>
    public static MedicalServicePayableDifference Evaluate(
        Guid payableId, string payableNumber, string payableStatus, decimal originalAmount, decimal adjustedAmount,
        decimal? feeFinalAmount, int pendingAdjustmentCount, int rejectedAdjustmentCount)
    {
        var effective = EffectiveAmount(originalAmount, adjustedAmount);
        if (payableStatus == FinMedicalServicePayableStatuses.Cancelled)
            return new MedicalServicePayableDifference(
                payableId, payableNumber, feeFinalAmount, effective, 0m, 0, rejectedAdjustmentCount, null);

        var difference = feeFinalAmount.HasValue ? feeFinalAmount.Value - effective : 0m;
        string? reason = null;
        if (pendingAdjustmentCount > 0)
            reason = MedicalServicePayableDifferenceReasons.PendingFinanceDecision;
        else if (difference != 0m)
            reason = rejectedAdjustmentCount > 0
                ? MedicalServicePayableDifferenceReasons.FinanceRejected
                : MedicalServicePayableDifferenceReasons.Mismatch;

        return new MedicalServicePayableDifference(
            payableId, payableNumber, feeFinalAmount, effective, difference, pendingAdjustmentCount, rejectedAdjustmentCount, reason);
    }

    /// <summary>Pesan untuk petugas Finance saat pembayaran ditahan karena selisih.</summary>
    public string BuildPaymentBlockedMessage() => Reason switch
    {
        MedicalServicePayableDifferenceReasons.PendingFinanceDecision =>
            $"Utang jasa medis {PayableNumber} tidak dapat dibayar: ada {PendingAdjustmentCount} penyesuaian utang yang menunggu keputusan Finance. " +
            "Putuskan penyesuaian itu lebih dulu.",
        MedicalServicePayableDifferenceReasons.FinanceRejected =>
            $"Utang jasa medis {PayableNumber} tidak dapat dibayar: nilai jasa di Medical Fee berbeda dari nilai utang (selisih Rp {DifferenceAmount:N0}) " +
            "karena penyesuaian utang ditolak. Selesaikan selisihnya di Medical Fee dan Finance lebih dulu.",
        _ =>
            $"Utang jasa medis {PayableNumber} tidak dapat dibayar: nilai jasa di Medical Fee berbeda dari nilai utang (selisih Rp {DifferenceAmount:N0}). " +
            "Selesaikan selisihnya lebih dulu."
    };
}

/// <summary>
/// Pembaca selisih bersama (BE-MDF-ADJ-001) untuk jejak pembayaran Medical Fee, daftar/detail utang, dan gerbang pembayaran.
/// Statis dan hanya memakai <see cref="ApplicationDbContext"/> supaya tidak mengubah konstruktor/DI layanan pemakainya.
/// BACA-SAJA: semua kueri AsNoTracking dan tidak ada tulis.
/// </summary>
public static class MedicalServicePayableDifferenceReader
{
    public static async Task<Dictionary<Guid, MedicalServicePayableDifference>> ReadAsync(
        ApplicationDbContext dbContext, IReadOnlyCollection<Guid> payableIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, MedicalServicePayableDifference>();
        if (payableIds.Count == 0) return result;

        var ids = payableIds.Distinct().ToList();
        var payables = await dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(p => ids.Contains(p.Id) && !p.IsDelete)
            .Select(p => new
            {
                p.Id,
                p.PayableNumber,
                p.Status,
                p.OriginalAmount,
                p.AdjustedAmount,
                p.SourceMedicalServiceFeeId
            })
            .ToListAsync(cancellationToken);
        if (payables.Count == 0) return result;

        var feeIds = payables.Select(p => p.SourceMedicalServiceFeeId).Distinct().ToList();
        var feeAmounts = await dbContext.MdfServiceFees.AsNoTracking()
            .Where(f => feeIds.Contains(f.Id) && !f.IsDelete)
            .Select(f => new { f.Id, f.FinalAmount })
            .ToDictionaryAsync(f => f.Id, f => f.FinalAmount, cancellationToken);

        var counts = await dbContext.FinPayableAdjustments.AsNoTracking()
            .Where(a => !a.IsDelete
                && a.MedicalServicePayableId != null
                && ids.Contains(a.MedicalServicePayableId.Value)
                && (a.Status == FinPayableAdjustmentStatuses.Requested || a.Status == FinPayableAdjustmentStatuses.Rejected))
            .GroupBy(a => new { PayableId = a.MedicalServicePayableId!.Value, a.Status })
            .Select(g => new { g.Key.PayableId, g.Key.Status, Count = g.Count() })
            .ToListAsync(cancellationToken);

        foreach (var payable in payables)
        {
            var pending = counts
                .Where(c => c.PayableId == payable.Id && c.Status == FinPayableAdjustmentStatuses.Requested)
                .Sum(c => c.Count);
            var rejected = counts
                .Where(c => c.PayableId == payable.Id && c.Status == FinPayableAdjustmentStatuses.Rejected)
                .Sum(c => c.Count);
            decimal? feeFinal = feeAmounts.TryGetValue(payable.SourceMedicalServiceFeeId, out var amount) ? amount : null;

            result[payable.Id] = MedicalServicePayableDifference.Evaluate(
                payable.Id, payable.PayableNumber, payable.Status, payable.OriginalAmount, payable.AdjustedAmount,
                feeFinal, pending, rejected);
        }

        return result;
    }

    /// <summary>Selisih satu utang; null bila utangnya tidak ditemukan.</summary>
    public static async Task<MedicalServicePayableDifference?> ReadOneAsync(
        ApplicationDbContext dbContext, Guid payableId, CancellationToken cancellationToken)
    {
        var all = await ReadAsync(dbContext, [payableId], cancellationToken);
        return all.TryGetValue(payableId, out var difference) ? difference : null;
    }

    /// <summary>
    /// Filter daftar utang yang selisihnya belum selesai, diterjemahkan ke SQL (bukan filter klien). Predikat sama dengan
    /// <see cref="MedicalServicePayableDifference.Evaluate"/>: bukan CANCELLED, dan ada penyesuaian REQUESTED atau nilai jasa
    /// berbeda dari nilai efektif utang.
    /// </summary>
    public static IQueryable<FinMedicalServicePayable> WhereUnresolved(
        ApplicationDbContext dbContext, IQueryable<FinMedicalServicePayable> payables) =>
        payables.Where(p => p.Status != FinMedicalServicePayableStatuses.Cancelled
            && (dbContext.FinPayableAdjustments.Any(a => !a.IsDelete
                    && a.MedicalServicePayableId == p.Id
                    && a.Status == FinPayableAdjustmentStatuses.Requested)
                || dbContext.MdfServiceFees.Any(f => !f.IsDelete
                    && f.Id == p.SourceMedicalServiceFeeId
                    && f.FinalAmount != p.OriginalAmount - p.AdjustedAmount)));

    /// <summary>
    /// Gerbang pembayaran (BE-FIN-ADJ-003): melempar <see cref="PaymentUnresolvedDifferenceException"/> bila utang masih berselisih.
    /// Untuk gerbang keras, panggil di dalam kunci <c>FIN_PAYABLE_{id}</c> dan transaksi yang sama dengan penulisan saldo.
    /// </summary>
    public static async Task EnsureNoUnresolvedDifferenceAsync(
        ApplicationDbContext dbContext, Guid payableId, CancellationToken cancellationToken)
    {
        var difference = await ReadOneAsync(dbContext, payableId, cancellationToken);
        if (difference is { HasUnresolvedDifference: true })
            throw new PaymentUnresolvedDifferenceException(
                difference.BuildPaymentBlockedMessage(), difference.PayableId, difference.Reason!);
    }
}
