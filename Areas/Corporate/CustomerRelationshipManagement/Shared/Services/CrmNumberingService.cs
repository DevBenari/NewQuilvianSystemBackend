using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>Deret nomor dokumen CRM. Penanda deret dan awalan milik CRM (<c>DEC-PLT-005</c>).</summary>
public sealed class CrmNumberSeries
{
    /// <summary>Pengaduan layanan, contoh <c>PGD-000012</c>.</summary>
    public static readonly CrmNumberSeries ServiceComplaint = new("CRM_SERVICE_COMPLAINT", "PGD");

    /// <summary>Calon pasien, contoh <c>CPS-000001</c>.</summary>
    public static readonly CrmNumberSeries Lead = new("CRM_LEAD", "CPS");

    /// <summary>Kampanye, contoh <c>KMP-000004</c>.</summary>
    public static readonly CrmNumberSeries Campaign = new("CRM_CAMPAIGN", "KMP");

    /// <summary>Permintaan hapus data, contoh <c>PHD-000001</c>.</summary>
    public static readonly CrmNumberSeries DataErasureRequest = new("CRM_DATA_ERASURE", "PHD");

    private CrmNumberSeries(string sequenceKey, string prefix)
    {
        SequenceKey = sequenceKey;
        Prefix = prefix;
    }

    public string SequenceKey { get; }

    public string Prefix { get; }
}

/// <summary>
/// Nomor dokumen CRM lewat <see cref="NumberSeriesAllocator"/> (<c>FR-CRM-245</c>,
/// <c>QBE-CODE-006</c>): deret tanpa pengulangan, enam digit, <c>{awalan}-{urut}</c>.
///
/// <para>
/// Alokator memakai transaksinya sendiri. Bila pekerjaan pemanggil batal sesudah nomor terbit,
/// nomornya hangus dan tidak dipakai ulang (<c>INV-PLT-002</c>).
/// </para>
/// </summary>
public class CrmNumberingService
{
    public const int SequenceDigits = 6;

    private readonly NumberSeriesAllocator _allocator;

    public CrmNumberingService(NumberSeriesAllocator allocator)
    {
        _allocator = allocator ?? throw new ArgumentNullException(nameof(allocator));
    }

    /// <summary>Menerbitkan satu nomor. Gagal → <see cref="CrmConflictException"/> (409).</summary>
    public async Task<string> AllocateAsync(
        CrmNumberSeries series,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (actorUserId == Guid.Empty)
        {
            throw new ArgumentException("Pengguna penerbit nomor wajib diisi.", nameof(actorUserId));
        }

        var request = new NumberAllocationRequest(
            SequenceKey: series.SequenceKey,
            Prefix: series.Prefix,
            ResetPolicy: NumberSeriesResetPolicies.Never,
            SequenceDigits: SequenceDigits,
            ActorUserId: actorUserId,
            Instant: DateTimeOffset.UtcNow);

        try
        {
            return await _allocator.AllocateAsync(request, cancellationToken);
        }
        catch (NumberSeriesAllocationException ex)
        {
            throw new CrmConflictException("Nomor dokumen CRM gagal diterbitkan. Coba lagi.", ex);
        }
    }
}
