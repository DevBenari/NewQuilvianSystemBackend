using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>Satu kedatangan selesai yang memenuhi syarat survei. Tepat satu dari kunjungan/episode terisi.</summary>
public sealed record CrmArrival(
    CrmArrivalType ArrivalType,
    Guid? EncounterId,
    Guid? InpatientEpisodeId,
    Guid PatientId,
    Guid ServiceUnitId,
    Guid? DoctorId,
    DateTime CompletedAt,
    int? DischargeType);

/// <param name="Arrivals">Kedatangan yang memenuhi syarat 26.1, belum dinilai kelayakan kontak.</param>
/// <param name="UnknownDischargeCount">Rawat inap pulang dengan cara pulang <c>Unknown</c> (<c>CRM-DEC-072</c>).</param>
/// <param name="ContinuedToInpatientCount">IGD yang berlanjut rawat inap.</param>
/// <param name="EmergencyNotYetDueCount">IGD selesai yang jeda kirimnya belum lewat; dinilai di putaran sesudahnya.</param>
public sealed record CrmArrivalReadResult(
    IReadOnlyList<CrmArrival> Arrivals,
    int UnknownDischargeCount,
    int ContinuedToInpatientCount,
    int EmergencyNotYetDueCount);

/// <summary>
/// Pembaca kedatangan selesai (<c>INT-12</c>, <c>CRM-DEC-071</c>, bagian 26.1), baca-saja atas
/// <c>RegPatientEncounter</c> dan <c>InpEpisode</c>.
///
/// <list type="bullet">
/// <item>Rawat jalan dan MCU: <c>EncounterStatus = Completed</c> dengan <c>CompletedAt</c> di jendela baca.</item>
/// <item>IGD: syarat yang sama, tetapi baru dinilai sesudah <c>ScheduledSendAt</c>, agar kunjungan rawat inap hasil
/// transfer sempat terbentuk. IGD yang punya kunjungan lain dengan <c>SourceEncounterId</c> = IGD itu tidak diundang.
/// Karena itu IGD dibaca mundur sejauh <see cref="CrmSurveySchedule.MaxSendLag"/> dari awal jendela.</item>
/// <item>Rawat inap: <c>PhysicallyLeftAt</c> di jendela baca dan <c>DischargeType</c> ∈ {<c>DoctorApproved</c>,
/// <c>AgainstMedicalAdvice</c>, <c>Referred</c>}; episode Batal tidak dibaca. <c>Unknown</c> hanya dihitung (tugas
/// <c>CheckDischargeType</c> milik pemicu pengingat).</item>
/// <item>Telemedicine, Batal, Tidak Hadir: tidak pernah dibaca (bukan jenis yang dibaca, atau bukan <c>Completed</c>).</item>
/// </list>
///
/// Kedatangan sebelum langkah scheduler aktif tidak pernah dibaca. Pembacaan ulang dengan tumpang-tindih aman karena
/// undangan ditahan index unik <c>EncounterId</c>/<c>InpatientEpisodeId</c>.
/// </summary>
public class CrmArrivalReader
{
    private readonly ApplicationDbContext _context;

    public CrmArrivalReader(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<CrmArrivalReadResult> ReadAsync(
        DateTime readFromUtc,
        DateTime activatedAtUtc,
        DateTime nowUtc,
        CrmSurveySchedule schedule,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        var now = CrmTime.ToUtc(nowUtc);
        var activatedAt = CrmTime.ToUtc(activatedAtUtc);
        var from = CrmTime.ToUtc(readFromUtc);
        if (from < activatedAt)
        {
            from = activatedAt;
        }

        var arrivals = new List<CrmArrival>();

        var regular = await _context.RegPatientEncounters
            .AsNoTracking()
            .Where(x => !x.IsDelete
                && (x.EncounterType == EncounterType.Outpatient || x.EncounterType == EncounterType.MedicalCheckup)
                && x.EncounterStatus == EncounterStatus.Completed
                && x.CompletedAt != null && x.CompletedAt >= from && x.CompletedAt <= now)
            .Select(x => new { x.Id, x.EncounterType, x.PatientId, x.ServiceUnitId, x.DoctorId, CompletedAt = x.CompletedAt!.Value })
            .ToListAsync(cancellationToken);

        arrivals.AddRange(regular.Select(x => new CrmArrival(
            x.EncounterType == EncounterType.MedicalCheckup ? CrmArrivalType.MedicalCheckup : CrmArrivalType.Outpatient,
            x.Id, null, x.PatientId, x.ServiceUnitId, x.DoctorId, CrmTime.ToUtc(x.CompletedAt), null)));

        var emergencyFrom = from - schedule.MaxSendLag;
        if (emergencyFrom < activatedAt)
        {
            emergencyFrom = activatedAt;
        }

        var emergency = await _context.RegPatientEncounters
            .AsNoTracking()
            .Where(x => !x.IsDelete
                && x.EncounterType == EncounterType.Emergency
                && x.EncounterStatus == EncounterStatus.Completed
                && x.CompletedAt != null && x.CompletedAt >= emergencyFrom && x.CompletedAt <= now)
            .Select(x => new
            {
                x.Id,
                x.PatientId,
                x.ServiceUnitId,
                x.DoctorId,
                CompletedAt = x.CompletedAt!.Value,
                Continued = _context.RegPatientEncounters.Any(o => o.SourceEncounterId == x.Id && o.Id != x.Id && !o.IsDelete)
            })
            .ToListAsync(cancellationToken);

        var notYetDue = 0;
        var continued = 0;
        foreach (var x in emergency)
        {
            var completedAt = CrmTime.ToUtc(x.CompletedAt);
            if (schedule.ScheduledSendAt(completedAt) > now)
            {
                notYetDue++;
                continue;
            }

            if (x.Continued)
            {
                continued++;
                continue;
            }

            arrivals.Add(new CrmArrival(
                CrmArrivalType.Emergency, x.Id, null, x.PatientId, x.ServiceUnitId, x.DoctorId, completedAt, null));
        }

        var departures = await _context.InpEpisodes
            .AsNoTracking()
            .Where(x => !x.IsDelete
                && x.EpisodeStatus != InpEpisodeStatus.Cancelled
                && x.PhysicallyLeftAt != null && x.PhysicallyLeftAt >= from && x.PhysicallyLeftAt <= now)
            .Select(x => new
            {
                x.Id,
                x.PatientId,
                x.ServiceUnitId,
                DoctorId = x.Encounter == null ? null : x.Encounter.DoctorId,
                LeftAt = x.PhysicallyLeftAt!.Value,
                x.DischargeType
            })
            .ToListAsync(cancellationToken);

        var unknown = 0;
        foreach (var x in departures)
        {
            if (x.DischargeType is not (InpDischargeType.DoctorApproved or InpDischargeType.AgainstMedicalAdvice or InpDischargeType.Referred))
            {
                unknown++;
                continue;
            }

            arrivals.Add(new CrmArrival(
                CrmArrivalType.Inpatient, null, x.Id, x.PatientId, x.ServiceUnitId, x.DoctorId,
                CrmTime.ToUtc(x.LeftAt), (int)x.DischargeType));
        }

        return new CrmArrivalReadResult(arrivals, unknown, continued, notYetDue);
    }
}
