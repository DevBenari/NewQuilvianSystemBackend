using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Kontak pasien untuk pemakaian internal CRM (kelayakan kontak, kirim email). Bukan respons API:
/// alamat dan nomor utuh tidak pernah dikirim ke layar lewat tipe ini.
/// </summary>
public sealed record CrmPatientContact(
    Guid PatientId,
    string MedicalRecordNumber,
    string FullName,
    bool IsDeceased,
    string? PhoneNumber,
    string? WhatsAppNumber,
    string? Email);

/// <summary>
/// Baca-saja identitas dan kontak pasien dari Patient Management (<c>J15</c>, <c>INT-18</c>).
///
/// <para>
/// Kueri sendiri meniru <c>PatientMembershipService.LookupPatientsAsync</c>, ditambah nomor WA dan
/// nama (<c>FR-CRM-246</c>). Kolom yang dibaca dipilih satu per satu; <c>MstPatient.Notes</c> dan isi
/// klinis lain tidak pernah dimuat. Riwayat kunjungan administratif (<c>DC-35</c>) menyusul di
/// <c>BE-CRM-143</c>.
/// </para>
/// </summary>
public class CrmPatientReadService
{
    public const int MinimumKeywordLength = 3;
    public const int MaxPageSize = 100;

    private readonly ApplicationDbContext _dbContext;

    public CrmPatientReadService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>
    /// Pasien aktif yang No. RM, NIK, telepon, nomor WA, atau namanya memuat kata kunci. Semua yang
    /// cocok ditampilkan, tanpa pilihan otomatis. <c>null</c> bila kata kunci kurang dari 3 karakter.
    /// </summary>
    public async Task<PagedResult<CrmPatientSummaryResponse>?> SearchAsync(
        CrmPatientSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var keyword = query.Keyword?.Trim();
        if (string.IsNullOrEmpty(keyword) || keyword.Length < MinimumKeywordLength)
        {
            return null;
        }

        var pageSize = Math.Clamp(query.PageSize <= 0 ? 25 : query.PageSize, 1, MaxPageSize);
        var pageNumber = Math.Max(query.PageNumber, 1);
        var lowered = keyword.ToLower();

        var patients = ActivePatients()
            .Where(x =>
                x.MedicalRecordNumber.ToLower().Contains(lowered) ||
                x.FullName.ToLower().Contains(lowered) ||
                (x.IdentityNumber != null && x.IdentityNumber.ToLower().Contains(lowered)) ||
                (x.PhoneNumber != null && x.PhoneNumber.ToLower().Contains(lowered)) ||
                (x.WhatsAppNumber != null && x.WhatsAppNumber.ToLower().Contains(lowered)));

        var totalData = await patients.CountAsync(cancellationToken);

        var rows = await patients
            .OrderBy(x => x.FullName)
            .ThenBy(x => x.MedicalRecordNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SummaryRow(
                x.Id, x.MedicalRecordNumber, x.FullName, x.BirthDate, x.IsDeceased,
                x.IdentityNumber, x.PhoneNumber, x.WhatsAppNumber, x.Email != null && x.Email != ""))
            .ToListAsync(cancellationToken);

        return new PagedResult<CrmPatientSummaryResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = totalData,
            TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
            Items = rows.Select(ToSummary).ToList()
        };
    }

    /// <summary>Ringkasan satu pasien, atau <c>null</c> bila tidak ditemukan/dihapus.</summary>
    public async Task<CrmPatientSummaryResponse?> GetSummaryAsync(Guid patientId, CancellationToken cancellationToken = default)
    {
        var row = await _dbContext.Set<MstPatient>()
            .AsNoTracking()
            .Where(x => x.Id == patientId && !x.IsDelete)
            .Select(x => new SummaryRow(
                x.Id, x.MedicalRecordNumber, x.FullName, x.BirthDate, x.IsDeceased,
                x.IdentityNumber, x.PhoneNumber, x.WhatsAppNumber, x.Email != null && x.Email != ""))
            .FirstOrDefaultAsync(cancellationToken);

        return row is null ? null : ToSummary(row);
    }

    /// <summary>
    /// Kontak pasien yang masih dapat dihubungi menurut master: aktif, tidak dihapus, dan tidak digabung
    /// ke rekam medis lain. Pasien di luar syarat itu tidak ada di hasil.
    /// </summary>
    public async Task<IReadOnlyDictionary<Guid, CrmPatientContact>> GetContactsAsync(
        IReadOnlyCollection<Guid> patientIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(patientIds);

        var ids = patientIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, CrmPatientContact>();
        }

        var rows = await ActivePatients()
            .Where(x => ids.Contains(x.Id) && x.MergedToPatientId == null)
            .Select(x => new CrmPatientContact(
                x.Id, x.MedicalRecordNumber, x.FullName, x.IsDeceased, x.PhoneNumber, x.WhatsAppNumber, x.Email))
            .ToListAsync(cancellationToken);

        return rows.ToDictionary(x => x.PatientId);
    }

    /// <summary>Menyamarkan nilai: <paramref name="keepStart"/> awal dan <paramref name="keepEnd"/> akhir terlihat.</summary>
    public static string? Mask(string? value, int keepStart, int keepEnd)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = value.Trim();
        if (text.Length <= keepStart + keepEnd)
        {
            return new string('*', text.Length);
        }

        return string.Concat(
            text.AsSpan(0, keepStart),
            new string('*', text.Length - keepStart - keepEnd),
            text.AsSpan(text.Length - keepEnd));
    }

    private IQueryable<MstPatient> ActivePatients() =>
        _dbContext.Set<MstPatient>().AsNoTracking().Where(x => x.IsActive && !x.IsDelete);

    private static CrmPatientSummaryResponse ToSummary(SummaryRow x) => new()
    {
        PatientId = x.Id,
        MedicalRecordNumber = x.MedicalRecordNumber,
        FullName = x.FullName,
        BirthDate = x.BirthDate,
        IsDeceased = x.IsDeceased,
        IdentityNumberMasked = Mask(x.IdentityNumber, 4, 4),
        PhoneNumberMasked = Mask(x.PhoneNumber, 4, 3),
        WhatsAppNumberMasked = Mask(x.WhatsAppNumber, 4, 3),
        HasEmail = x.HasEmail
    };

    private sealed record SummaryRow(
        Guid Id,
        string MedicalRecordNumber,
        string FullName,
        DateTime? BirthDate,
        bool IsDeceased,
        string? IdentityNumber,
        string? PhoneNumber,
        string? WhatsAppNumber,
        bool HasEmail);
}
