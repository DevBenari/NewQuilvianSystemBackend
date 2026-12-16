using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Menambah satu baris <see cref="CrmStatusHistory"/> untuk calon pasien, pengingat, kampanye,
/// permintaan hapus, dan kuesioner (24.5). Pengaduan dan profil kontak punya tabel riwayat sendiri.
///
/// <para>
/// Hanya menambahkan ke konteks, <b>tidak menyimpan</b>: barisnya tersimpan bersama perubahan status
/// dalam transaksi service pemanggil. Riwayat hanya bertambah.
/// </para>
/// </summary>
public class CrmStatusHistoryWriter
{
    public const int ReasonMaxLength = 1000;

    private readonly ApplicationDbContext _dbContext;

    public CrmStatusHistoryWriter(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>Mencatat perpindahan status bertipe enum. <paramref name="fromStatus"/> kosong untuk status awal.</summary>
    public CrmStatusHistory Append<TStatus>(
        CrmStatusHistoryAggregate aggregateType,
        Guid aggregateId,
        TStatus? fromStatus,
        TStatus toStatus,
        Guid? actorUserId,
        DateTime occurredAtUtc,
        string? reason = null)
        where TStatus : struct, Enum
    {
        return Append(
            aggregateType,
            aggregateId,
            fromStatus.HasValue ? Convert.ToInt32(fromStatus.Value) : null,
            Convert.ToInt32(toStatus),
            actorUserId,
            occurredAtUtc,
            reason);
    }

    public CrmStatusHistory Append(
        CrmStatusHistoryAggregate aggregateType,
        Guid aggregateId,
        int? fromStatus,
        int toStatus,
        Guid? actorUserId,
        DateTime occurredAtUtc,
        string? reason = null)
    {
        if (!Enum.IsDefined(aggregateType))
        {
            throw new ArgumentOutOfRangeException(nameof(aggregateType), aggregateType, "Jenis aggregate tidak dikenal.");
        }

        if (aggregateId == Guid.Empty)
        {
            throw new ArgumentException("Aggregate wajib diisi.", nameof(aggregateId));
        }

        var trimmed = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        if (trimmed is { Length: > ReasonMaxLength })
        {
            throw new ArgumentException($"Alasan paling panjang {ReasonMaxLength} karakter.", nameof(reason));
        }

        var occurredAt = CrmTime.ToUtc(occurredAtUtc);
        var row = new CrmStatusHistory
        {
            AggregateType = aggregateType,
            AggregateId = aggregateId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            Reason = trimmed,
            ActorUserId = actorUserId is Guid actor && actor != Guid.Empty ? actor : null,
            OccurredAt = occurredAt,
            CreateDateTime = occurredAt,
            CreateBy = actorUserId ?? Guid.Empty
        };

        _dbContext.CrmStatusHistories.Add(row);
        return row;
    }
}
