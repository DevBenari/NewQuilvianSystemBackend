using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services
{
    /// <summary>
    /// Identitas satu tagihan visite: satu dokter, satu perawatan, satu tanggal WIB.
    /// </summary>
    /// <remarks>
    /// Dua visite nyata pada hari yang sama tetap dua kejadian klinis (<c>RWI-DEC-085</c>), tetapi
    /// menunjuk kunci tagihan yang sama sehingga yang kedua tidak dapat menambah tagihan. Dipakai
    /// bersama oleh penerbit fakta, penetapan tarif Billing, dan hitungan jasa medis.
    /// </remarks>
    public static class PhysicianVisitBillingKey
    {
        public static DateOnly ServiceDate(DateTime visitDateTimeUtc) =>
            DateOnly.FromDateTime(HospitalTimeZone.ToLocal(visitDateTimeUtc));

        public static Guid Create(Guid inpEpisodeId, Guid doctorId, DateTime visitDateTimeUtc)
        {
            var material = FormattableString.Invariant(
                $"{inpEpisodeId:N}|{doctorId:N}|{ServiceDate(visitDateTimeUtc):yyyy-MM-dd}");
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(material));
            return new Guid(hash.AsSpan(0, 16));
        }
    }

    /// <summary>
    /// Dokter dan waktu di balik satu baris tagihan visite.
    /// </summary>
    public sealed record PhysicianVisitCharge(Guid DoctorId, DateTime VisitDateTime, bool IsCancelled);

    /// <summary>
    /// Membaca balik baris tagihan visite ke catatan visitenya, lewat fakta klinis terakhir per
    /// kunci tagihan. Dipakai hitungan jasa medis.
    /// </summary>
    public static class PhysicianVisitBillingSource
    {
        public static async Task<Dictionary<Guid, PhysicianVisitCharge>> LoadAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> dayKeys,
            CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<Guid, PhysicianVisitCharge>();
            if (dayKeys.Count == 0)
                return result;

            var keys = dayKeys.Select(x => (Guid?)x).Distinct().ToList();

            var facts = await dbContext.Set<CliClinicalMilestoneFact>()
                .AsNoTracking()
                .Where(x => x.SourceContext == BillingSourceContract.PhysicianVisitSourceContext &&
                            keys.Contains(x.SourceItemId) &&
                            !x.IsDelete)
                .Select(x => new { x.SourceItemId, x.MilestoneFactVersion, x.MilestoneKind, x.CorrelationId })
                .ToListAsync(cancellationToken);

            var latest = facts
                .GroupBy(x => x.SourceItemId!.Value)
                .Select(g => new { DayKey = g.Key, Fact = g.OrderByDescending(x => x.MilestoneFactVersion).First() })
                .ToList();

            var visitIds = latest.Select(x => x.Fact.CorrelationId).Distinct().ToList();

            var visits = await dbContext.CliPhysicianVisits
                .AsNoTracking()
                .Where(x => visitIds.Contains(x.Id) && !x.IsDelete)
                .Select(x => new { x.Id, x.DoctorId, x.VisitDateTime })
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            foreach (var item in latest)
            {
                if (visits.TryGetValue(item.Fact.CorrelationId, out var visit))
                {
                    result[item.DayKey] = new PhysicianVisitCharge(
                        visit.DoctorId,
                        visit.VisitDateTime,
                        item.Fact.MilestoneKind != ClinicalMilestoneKind.ChargeEligibility);
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Menyamakan tagihan visite dengan keadaan catatan visite (<c>MF-DEC-026</c>, <c>MF-DEC-028</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Aturannya satu: untuk satu dokter, perawatan, dan tanggal, ada tepat satu tagihan bila
    /// sekurang-kurangnya satu visitenya <c>Recorded</c> dan sudah tertaut dokumen; selain itu tidak
    /// ada tagihan. Method ini membandingkan keadaan itu dengan fakta terakhir yang pernah
    /// diterbitkan, sehingga aman dipanggil berulang.
    /// </para>
    /// <para>
    /// Dipanggil setelah perubahan visite tersimpan. Kegagalan Billing tidak membatalkan catatan
    /// klinis; penyebabnya dicatat pada log.
    /// </para>
    /// </remarks>
    public class PhysicianVisitBillingService
    {
        private const string LogCategory = "HealthServices.ClinicalManagement";

        private readonly ApplicationDbContext _dbContext;
        private readonly ClinicalMilestoneFactProducer _factProducer;
        private readonly LoggerService _loggerService;

        public PhysicianVisitBillingService(
            ApplicationDbContext dbContext,
            ClinicalMilestoneFactProducer factProducer,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _factProducer = factProducer;
            _loggerService = loggerService;
        }

        public async Task SyncAsync(
            CliPhysicianVisit visit,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            // Hanya visite rawat inap. Konsultasi di luar rawat inap sudah punya tagihan sendiri.
            if (visit.InpEpisodeId is not { } episodeId)
                return;

            try
            {
                await SyncDayAsync(episodeId, visit, actorUserId, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                await _loggerService.ErrorAsync(
                    LogCategory,
                    "PhysicianVisit.SyncBilling",
                    "Tagihan visite belum dapat disamakan; catatan visite tetap tersimpan.",
                    exception,
                    new { EntityId = visit.Id, visit.InpEpisodeId, visit.DoctorId });
            }
        }

        private async Task SyncDayAsync(
            Guid episodeId,
            CliPhysicianVisit visit,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var dayKey = PhysicianVisitBillingKey.Create(episodeId, visit.DoctorId, visit.VisitDateTime);

            var sameDoctorVisits = await _dbContext.CliPhysicianVisits
                .AsNoTracking()
                .Where(x => x.InpEpisodeId == episodeId && x.DoctorId == visit.DoctorId && !x.IsDelete)
                .ToListAsync(cancellationToken);

            var billable = sameDoctorVisits
                .Where(x => x.VisitStatus == PhysicianVisitStatus.Recorded &&
                            (x.ConsultationId.HasValue || x.ProgressNoteId.HasValue || x.PatientProcedureId.HasValue) &&
                            PhysicianVisitBillingKey.Create(episodeId, x.DoctorId, x.VisitDateTime) == dayKey)
                .OrderBy(x => x.VisitDateTime)
                .FirstOrDefault();

            var latest = await _dbContext.Set<CliClinicalMilestoneFact>()
                .AsNoTracking()
                .Where(x => x.SourceContext == BillingSourceContract.PhysicianVisitSourceContext &&
                            x.SourceAggregateId == episodeId &&
                            x.SourceItemId == dayKey &&
                            !x.IsDelete)
                .OrderByDescending(x => x.MilestoneFactVersion)
                .FirstOrDefaultAsync(cancellationToken);

            var isCharged = latest != null && latest.MilestoneKind == ClinicalMilestoneKind.ChargeEligibility;

            if (billable != null && !isCharged)
            {
                // Dokter yang belum diberi Aturan Layanan Dokter jenis Visite tidak diterbitkan apa
                // pun, supaya perubahan berikutnya masih dapat menerbitkan tagihannya.
                if (!await HasVisitRuleAsync(billable.DoctorId, billable.VisitDateTime, cancellationToken))
                    return;

                await _factProducer.EmitChargeEligibilityAsync(
                    BuildRequest(episodeId, dayKey, billable, "PhysicianVisitDocumented", billable.VisitDateTime),
                    actorUserId,
                    cancellationToken);
            }
            else if (billable == null && isCharged)
            {
                await _factProducer.EmitClinicalCancellationAsync(
                    BuildRequest(episodeId, dayKey, visit, "PhysicianVisitCancelled", DateTime.UtcNow),
                    actorUserId,
                    cancellationToken);
            }
        }

        private Task<bool> HasVisitRuleAsync(
            Guid doctorId,
            DateTime at,
            CancellationToken cancellationToken) =>
            _dbContext.Set<MstDoctorServiceRule>()
                .AsNoTracking()
                .AnyAsync(x => x.DoctorId == doctorId
                    && x.RuleType == DoctorServiceRuleType.Visit
                    && x.IsActive && !x.IsDelete && !x.IsCancel
                    && x.RuleStatus == DoctorServiceRuleStatus.Active
                    && (x.EffectiveStartDate == null || x.EffectiveStartDate <= at)
                    && (x.EffectiveEndDate == null || at < x.EffectiveEndDate),
                    cancellationToken);

        private static ClinicalMilestoneFactRequest BuildRequest(
            Guid episodeId,
            Guid dayKey,
            CliPhysicianVisit visit,
            string milestone,
            DateTime occurredAt) =>
            new()
            {
                SourceContext = BillingSourceContract.PhysicianVisitSourceContext,
                SourceAggregateId = episodeId,
                SourceItemId = dayKey,
                EffectType = BillingSourceContract.PhysicianVisitChargeEffectType,
                EncounterId = visit.EncounterId,
                OccurredAt = DateTime.SpecifyKind(occurredAt, DateTimeKind.Utc),
                Quantity = 1m,
                Unit = "KALI",
                RuleSnapshot = JsonSerializer.Serialize(new
                {
                    milestone,
                    doctorId = visit.DoctorId,
                    physicianVisitId = visit.Id,
                    visitRole = visit.VisitRole.ToString()
                }),
                CorrelationId = visit.Id
            };
    }
}
