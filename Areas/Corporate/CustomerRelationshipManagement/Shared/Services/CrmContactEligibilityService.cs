using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Hasil penilaian boleh dihubungi.
/// </summary>
/// <param name="IsAllowed">Boleh dihubungi lewat saluran itu sekarang.</param>
/// <param name="Reason">Alasan pertama yang menolak; kosong bila boleh.</param>
/// <param name="ContactAddress">
/// Nomor atau alamat email saluran itu, hanya bila boleh. Untuk pengiriman; tidak untuk respons API.
/// </param>
public sealed record CrmContactEligibility(bool IsAllowed, CrmContactBlockReason? Reason, string? ContactAddress)
{
    public static CrmContactEligibility Allowed(string address) => new(true, null, address);

    public static CrmContactEligibility Blocked(CrmContactBlockReason reason) => new(false, reason, null);
}

/// <summary>
/// Satu-satunya aturan "boleh dihubungi" CRM (<c>DC-21</c>, <c>FR-CRM-203</c>): subjek × jenis pesan ×
/// saluran, dinilai saat dipanggil. Pemanggil menilai ulang tepat sebelum mengirim, karena tanda Jangan
/// dihubungi bisa dipasang di antara pembuatan dan pengiriman (26.6 butir 6).
///
/// <para>Urutan alasan (yang pertama dikembalikan):</para>
/// <list type="number">
/// <item><see cref="CrmContactBlockReason.SubjectUnavailable"/>: pasien tidak ada, dihapus, nonaktif, atau digabung.</item>
/// <item><see cref="CrmContactBlockReason.Deceased"/>: <c>IsDeceased</c>; keluarga tidak dihubungi (<c>CRM-DEC-072</c>).</item>
/// <item><see cref="CrmContactBlockReason.Anonymized"/>: profil kontak sudah dianonimkan.</item>
/// <item><see cref="CrmContactBlockReason.DoNotContact"/>: tanda Jangan dihubungi.</item>
/// <item><see cref="CrmContactBlockReason.NoPromotionConsent"/>: pesan promosi tanpa persetujuan saluran itu.</item>
/// <item><see cref="CrmContactBlockReason.NoContactAddress"/>: nomor atau email saluran itu kosong.</item>
/// </list>
///
/// <para>
/// <b>Persetujuan promosi.</b> Riwayat persetujuan (<c>CrmPromotionConsent</c>) baru dibuat bersama
/// migration <c>AddCrmLeadAndProfile</c>. Sampai saat itu pesan promosi selalu ditolak
/// <see cref="CrmContactBlockReason.NoPromotionConsent"/> (aman-tertutup). Subjek calon pasien
/// menyusul bersama <c>CrmLead</c> (<c>BE-CRM-140</c>).
/// </para>
///
/// <para>
/// Saluran WhatsApp memakai <c>WhatsAppNumber</c> saja (26.3: "WA bila punya nomor WA"); telepon dan
/// SMS memakai <c>PhoneNumber</c>.
/// </para>
/// </summary>
public class CrmContactEligibilityService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CrmPatientReadService _patientReadService;

    public CrmContactEligibilityService(ApplicationDbContext dbContext, CrmPatientReadService patientReadService)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _patientReadService = patientReadService ?? throw new ArgumentNullException(nameof(patientReadService));
    }

    public async Task<CrmContactEligibility> EvaluatePatientAsync(
        Guid patientId,
        CrmMessageKind messageKind,
        CrmContactChannel channel,
        CancellationToken cancellationToken = default)
    {
        var result = await EvaluatePatientsAsync([patientId], messageKind, channel, cancellationToken);
        return result[patientId];
    }

    /// <summary>Penilaian banyak pasien sekaligus, dua kueri untuk seluruh daftar.</summary>
    public async Task<IReadOnlyDictionary<Guid, CrmContactEligibility>> EvaluatePatientsAsync(
        IReadOnlyCollection<Guid> patientIds,
        CrmMessageKind messageKind,
        CrmContactChannel channel,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(patientIds);
        if (!Enum.IsDefined(messageKind))
        {
            throw new ArgumentOutOfRangeException(nameof(messageKind), messageKind, "Jenis pesan tidak dikenal.");
        }

        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel), channel, "Saluran tidak dikenal.");
        }

        var ids = patientIds.Distinct().ToList();
        var contacts = await _patientReadService.GetContactsAsync(ids, cancellationToken);

        var profiles = await _dbContext.CrmContactProfiles
            .AsNoTracking()
            .Where(x => x.PatientId != null && ids.Contains(x.PatientId.Value) && !x.IsDelete)
            .Select(x => new { PatientId = x.PatientId!.Value, x.IsAnonymized, x.IsDoNotContact })
            .ToListAsync(cancellationToken);

        var profileByPatient = profiles
            .GroupBy(x => x.PatientId)
            .ToDictionary(
                g => g.Key,
                g => (IsAnonymized: g.Any(x => x.IsAnonymized), IsDoNotContact: g.Any(x => x.IsDoNotContact)));

        var result = new Dictionary<Guid, CrmContactEligibility>(ids.Count);
        foreach (var id in ids)
        {
            contacts.TryGetValue(id, out var contact);
            profileByPatient.TryGetValue(id, out var profile);
            result[id] = Evaluate(contact, profile.IsAnonymized, profile.IsDoNotContact, messageKind, channel);
        }

        return result;
    }

    /// <summary>Aturan murni tanpa basis data.</summary>
    public static CrmContactEligibility Evaluate(
        CrmPatientContact? contact,
        bool isAnonymized,
        bool isDoNotContact,
        CrmMessageKind messageKind,
        CrmContactChannel channel)
    {
        if (contact is null)
        {
            return CrmContactEligibility.Blocked(CrmContactBlockReason.SubjectUnavailable);
        }

        if (contact.IsDeceased)
        {
            return CrmContactEligibility.Blocked(CrmContactBlockReason.Deceased);
        }

        if (isAnonymized)
        {
            return CrmContactEligibility.Blocked(CrmContactBlockReason.Anonymized);
        }

        if (isDoNotContact)
        {
            return CrmContactEligibility.Blocked(CrmContactBlockReason.DoNotContact);
        }

        if (messageKind == CrmMessageKind.Promotion)
        {
            return CrmContactEligibility.Blocked(CrmContactBlockReason.NoPromotionConsent);
        }

        var address = channel switch
        {
            CrmContactChannel.WhatsApp => contact.WhatsAppNumber,
            CrmContactChannel.Email => contact.Email,
            CrmContactChannel.Sms or CrmContactChannel.Phone => contact.PhoneNumber,
            _ => null
        };

        return string.IsNullOrWhiteSpace(address)
            ? CrmContactEligibility.Blocked(CrmContactBlockReason.NoContactAddress)
            : CrmContactEligibility.Allowed(address.Trim());
    }
}
