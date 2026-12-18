using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Data;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>Benturan keadaan (jalur sudah berubah, sudah ada penyerahan/klaim, data berubah) yang dipetakan controller ke 409.</summary>
    public sealed class MedicalFeeHeldRouteConflictException : Exception
    {
        public MedicalFeeHeldRouteConflictException(string message) : base(message) { }
    }

    /// <summary>
    /// Penyelesaian jasa berstatus HELD (HR-BE-04, DEC-12/17, gerbang Fase 6).
    /// 1. <see cref="GetPagedAsync"/> — kesiapan per penerima: penyebab tersimpan, penilaian ulang dari data HR/Payroll terkini, pemilik
    ///    tindakan, dan aksi yang diizinkan. Baca-saja.
    /// 2. <see cref="ReassessAsync"/> — penilaian ulang idempoten. Hanya memindahkan HELD → PAYROLL (profil payroll sudah aktif) atau
    ///    menyegarkan penyebab yang berubah. TIDAK PERNAH memindahkan ke Finance AP: itu keputusan manual. Tidak menyentuh hasil jasa
    ///    yang sudah punya penyerahan Finance atau klaim Payroll aktif.
    /// 3. <see cref="DecideFinanceApAsync"/> — keputusan manual memindahkan HELD ke Finance AP dengan alasan wajib, izin terpisah, dan
    ///    jejak pemutus. Penyerahan dibuat di transaksi yang sama (atau penyerahan Withdrawn dihidupkan lagi; satu baris per hasil jasa).
    /// Nilai hasil jasa tidak pernah diubah di sini.
    /// </summary>
    public class MedicalFeeHeldRouteService
    {
        private const int ReassessMaxItems = 500;
        private const int MaxPageSize = 100;
        private const string ClaimCancelledStatus = "Cancelled";
        private const string ClaimRejectedStatus = "Rejected";

        private readonly ApplicationDbContext _dbContext;
        private readonly MedicalFeePaymentRouteResolver _resolver;
        private readonly ILogger<MedicalFeeHeldRouteService> _logger;

        public MedicalFeeHeldRouteService(
            ApplicationDbContext dbContext,
            MedicalFeePaymentRouteResolver resolver,
            ILogger<MedicalFeeHeldRouteService> logger)
        {
            _dbContext = dbContext;
            _resolver = resolver;
            _logger = logger;
        }

        private IQueryable<MdfServiceFee> HeldFees() =>
            _dbContext.MdfServiceFees.Where(f => !f.IsDelete
                && f.Status == MdfServiceFeeStatuses.Approved
                && f.PaymentRoute == MdfPaymentRoutes.Held);

        // ── Daftar kesiapan ───────────────────────────────────────────────────────────────

        public async Task<PagedResult<HeldRouteItemResponse>> GetPagedAsync(HeldRouteListQuery query, CancellationToken ct = default)
        {
            var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
            var pageNumber = Math.Max(1, query.PageNumber);

            var baseQuery = HeldFees().AsNoTracking();
            if (query.PeriodId.HasValue)
            {
                baseQuery = baseQuery.Where(f => f.PeriodId == query.PeriodId.Value);
            }
            if (!string.IsNullOrWhiteSpace(query.Cause))
            {
                var cause = query.Cause.Trim().ToUpperInvariant();
                baseQuery = baseQuery.Where(f => f.PaymentRouteCause == cause);
            }
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                baseQuery = baseQuery.Where(f => f.FeeNumber.ToLower().Contains(term));
            }

            var total = await baseQuery.CountAsync(ct);
            var rows = await baseQuery
                .OrderBy(f => f.Period!.PeriodEnd).ThenBy(f => f.FeeNumber)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(f => new
                {
                    f.Id, f.FeeNumber, f.PeriodId, PeriodCode = f.Period!.PeriodCode, PeriodEnd = f.Period.PeriodEnd,
                    f.Status, f.PayeeType, f.PayeeReferenceId, f.FinalAmount, f.RowVersion,
                    f.PaymentRouteCause, f.PaymentRouteReason, f.AdministrativeDoctorCategory, f.PaymentRouteDeterminedAt
                })
                .ToListAsync(ct);

            var result = new PagedResult<HeldRouteItemResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = new List<HeldRouteItemResponse>()
            };
            if (rows.Count == 0)
            {
                return result;
            }

            var requests = rows.Select(r => new MedicalFeePaymentRouteRequest(r.Id, r.PayeeType, r.PayeeReferenceId, r.PeriodEnd)).ToList();
            var current = await _resolver.ResolveAsync(requests, ct);
            var blocks = await LoadBlocksAsync(rows.Select(r => r.Id).ToList(), ct);
            var names = await LoadPayeeNamesAsync(rows.Select(r => (r.PayeeType, r.PayeeReferenceId)).Distinct().ToList(), ct);

            var statusIds = current.Values.Where(c => c.EmploymentStatusIdAtPeriodEnd.HasValue).Select(c => c.EmploymentStatusIdAtPeriodEnd!.Value).Distinct().ToList();
            var typeIds = current.Values.Where(c => c.EmploymentTypeIdAtPeriodEnd.HasValue).Select(c => c.EmploymentTypeIdAtPeriodEnd!.Value).Distinct().ToList();
            var statusNames = statusIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.MstEmploymentStatuses.AsNoTracking().Where(s => statusIds.Contains(s.Id))
                    .ToDictionaryAsync(s => s.Id, s => s.EmploymentStatusName, ct);
            var typeNames = typeIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.MstEmploymentTypes.AsNoTracking().Where(t => typeIds.Contains(t.Id))
                    .ToDictionaryAsync(t => t.Id, t => t.EmploymentTypeName, ct);

            foreach (var r in rows)
            {
                current.TryGetValue(r.Id, out var now);
                blocks.TryGetValue(r.Id, out var blockReason);
                var item = new HeldRouteItemResponse
                {
                    ServiceFeeId = r.Id,
                    FeeNumber = r.FeeNumber,
                    PeriodId = r.PeriodId,
                    PeriodCode = r.PeriodCode,
                    PeriodEnd = r.PeriodEnd,
                    FeeStatus = r.Status,
                    PayeeType = r.PayeeType,
                    PayeeReferenceId = r.PayeeReferenceId,
                    PayeeName = names.TryGetValue(r.PayeeReferenceId, out var name) ? name : string.Empty,
                    FinalAmount = r.FinalAmount,
                    RowVersion = r.RowVersion,
                    StoredCause = r.PaymentRouteCause,
                    StoredReason = r.PaymentRouteReason,
                    StoredCategory = r.AdministrativeDoctorCategory,
                    StoredCategoryLabel = MdfDoctorCategories.Label(r.AdministrativeDoctorCategory),
                    DeterminedAt = r.PaymentRouteDeterminedAt,
                    Owner = MdfRouteCauses.OwnerOf(r.PaymentRouteCause),
                    IsBlocked = blockReason is not null,
                    BlockedReason = blockReason
                };

                if (now is not null)
                {
                    item.CurrentRoute = now.PaymentRoute;
                    item.CurrentCause = now.Cause;
                    item.CurrentReason = now.Reason;
                    item.CurrentCategory = now.AdministrativeDoctorCategory;
                    item.CurrentCategoryLabel = MdfDoctorCategories.Label(now.AdministrativeDoctorCategory);
                    item.CurrentOwner = MdfRouteCauses.OwnerOf(now.Cause);
                    item.WorkforceProfileId = now.WorkforceProfileId;
                    item.EmploymentStatusName = now.EmploymentStatusIdAtPeriodEnd.HasValue
                        && statusNames.TryGetValue(now.EmploymentStatusIdAtPeriodEnd.Value, out var sn) ? sn : null;
                    item.EmploymentTypeName = now.EmploymentTypeIdAtPeriodEnd.HasValue
                        && typeNames.TryGetValue(now.EmploymentTypeIdAtPeriodEnd.Value, out var tn) ? tn : null;
                    item.HasChangedSinceDetermined = now.PaymentRoute != MdfPaymentRoutes.Held || now.Cause != r.PaymentRouteCause;
                    item.SuggestedAction = blockReason is not null ? HeldRouteActions.Blocked : SuggestAction(now);
                }

                item.CanReassess = blockReason is null;
                item.CanDecideFinanceAp = blockReason is null;
                result.Items.Add(item);
            }

            return result;
        }

        private static string SuggestAction(MedicalFeePaymentRouteResult now) => now.PaymentRoute switch
        {
            MdfPaymentRoutes.Payroll => HeldRouteActions.ReassessToPayroll,
            MdfPaymentRoutes.FinanceAp => HeldRouteActions.DecideFinanceAp,
            _ => now.Cause == MdfRouteCauses.PayrollProfileInactive ? HeldRouteActions.FixPayrollProfile
                : MdfRouteCauses.OwnerOf(now.Cause) == "HR" ? HeldRouteActions.FixHrData
                : HeldRouteActions.OwnerDecision
        };

        // ── Penilaian ulang idempoten ─────────────────────────────────────────────────────

        public async Task<HeldRouteReassessResponse> ReassessAsync(HeldRouteReassessRequest request, Guid actorUserId, CancellationToken ct = default)
        {
            var dryRun = request.DryRun ?? true;
            var response = new HeldRouteReassessResponse { DryRun = dryRun };

            var query = HeldFees();
            if (request.ServiceFeeIds is { Count: > 0 })
            {
                var ids = request.ServiceFeeIds.Distinct().ToList();
                query = query.Where(f => ids.Contains(f.Id));
            }

            var fees = await query
                .Include(f => f.Period)
                .OrderBy(f => f.Period!.PeriodEnd).ThenBy(f => f.FeeNumber)
                .Take(ReassessMaxItems)
                .ToListAsync(ct);
            response.EvaluatedCount = fees.Count;
            if (fees.Count == 0)
            {
                return response;
            }

            var blocks = await LoadBlocksAsync(fees.Select(f => f.Id).ToList(), ct);
            var routes = await _resolver.ResolveAsync(
                fees.Select(f => new MedicalFeePaymentRouteRequest(f.Id, f.PayeeType, f.PayeeReferenceId, f.Period!.PeriodEnd)).ToList(), ct);

            var now = DateTime.UtcNow;
            foreach (var fee in fees)
            {
                var item = new HeldRouteReassessItemResponse { ServiceFeeId = fee.Id, FeeNumber = fee.FeeNumber };
                response.Items.Add(item);

                if (blocks.TryGetValue(fee.Id, out var blockReason))
                {
                    item.Outcome = HeldRouteReassessOutcomes.Skipped;
                    item.Cause = fee.PaymentRouteCause ?? string.Empty;
                    item.Reason = blockReason;
                    response.SkippedCount++;
                    continue;
                }

                if (!routes.TryGetValue(fee.Id, out var route))
                {
                    item.Outcome = HeldRouteReassessOutcomes.Skipped;
                    item.Reason = "Jalur bayar tidak dapat ditentukan; dibiarkan apa adanya.";
                    response.SkippedCount++;
                    continue;
                }

                item.Cause = route.Cause;
                item.Reason = route.Reason;

                if (route.PaymentRoute == MdfPaymentRoutes.FinanceAp)
                {
                    // Gerbang Fase 6: tidak ada intake AP otomatis dari penilaian ulang; perlu keputusan manual.
                    item.Outcome = HeldRouteReassessOutcomes.SuggestFinanceAp;
                    response.SuggestFinanceApCount++;
                    continue;
                }

                var sameAsStored = route.PaymentRoute == MdfPaymentRoutes.Held
                    && route.Cause == fee.PaymentRouteCause
                    && route.Reason == fee.PaymentRouteReason
                    && route.AdministrativeDoctorCategory == fee.AdministrativeDoctorCategory;
                if (sameAsStored)
                {
                    item.Outcome = HeldRouteReassessOutcomes.Unchanged;
                    response.UnchangedCount++;
                    continue;
                }

                if (route.PaymentRoute == MdfPaymentRoutes.Payroll)
                {
                    item.Outcome = HeldRouteReassessOutcomes.MovedToPayroll;
                    response.MovedToPayrollCount++;
                }
                else
                {
                    item.Outcome = HeldRouteReassessOutcomes.Refreshed;
                    response.RefreshedCount++;
                }

                if (!dryRun)
                {
                    route.ApplyTo(fee, now);
                    fee.RowVersion = Guid.NewGuid();
                    fee.UpdateBy = actorUserId;
                    fee.UpdateDateTime = now;
                }
            }

            if (!dryRun && (response.MovedToPayrollCount > 0 || response.RefreshedCount > 0))
            {
                try
                {
                    await _dbContext.SaveChangesAsync(ct);
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw new MedicalFeeHeldRouteConflictException(
                        "Hasil jasa berubah di tengah penilaian ulang. Muat ulang daftar lalu jalankan lagi.");
                }

                _logger.LogInformation(
                    "Penilaian ulang jasa Ditahan oleh {User}: dinilai {Evaluated}, ke Payroll {ToPayroll}, disegarkan {Refreshed}, tak berubah {Unchanged}, usul Finance {Suggest}, dilewati {Skipped}.",
                    actorUserId, response.EvaluatedCount, response.MovedToPayrollCount, response.RefreshedCount,
                    response.UnchangedCount, response.SuggestFinanceApCount, response.SkippedCount);
            }

            return response;
        }

        // ── Keputusan manual ke Finance AP ────────────────────────────────────────────────

        public async Task<HeldRouteDecisionResponse> DecideFinanceApAsync(
            Guid serviceFeeId, HeldRouteDecisionRequest request, Guid actorUserId, CancellationToken ct = default)
        {
            if (!string.Equals(request.Route?.Trim(), MdfPaymentRoutes.FinanceAp, StringComparison.Ordinal))
            {
                throw new ArgumentException("Keputusan manual hanya untuk jalur FINANCE_AP. Perpindahan ke Payroll dilakukan lewat Nilai Ulang setelah profil payroll aktif.");
            }

            var reason = request.Reason?.Trim() ?? string.Empty;
            if (reason.Length < 10 || reason.Length > 250)
            {
                throw new ArgumentException("Alasan keputusan harus 10-250 karakter.");
            }

            await using var tx = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            try
            {
                // Kunci yang sama dengan intake utang Finance dan penarikan penyerahan: keputusan, klaim, dan pengakuan utang
                // untuk hasil jasa yang sama berjalan bergantian.
                // Hanya PostgreSQL yang punya kunci penasihat; pengujian SQLite dalam memori melewatinya.
                if (_dbContext.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));", new object[] { $"FIN_MSP_INTAKE_{serviceFeeId:N}" }, ct);
                }

                var fee = await _dbContext.MdfServiceFees
                    .Include(f => f.Period)
                    .Include(f => f.FinanceHandoff)
                    .FirstOrDefaultAsync(f => f.Id == serviceFeeId && !f.IsDelete, ct)
                    ?? throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");

                if (request.ExpectedRowVersion.HasValue && fee.RowVersion != request.ExpectedRowVersion.Value)
                {
                    throw new MedicalFeeHeldRouteConflictException("Hasil jasa telah diperbarui pengguna lain. Muat ulang daftar.");
                }

                if (fee.Status != MdfServiceFeeStatuses.Approved || fee.PaymentRoute != MdfPaymentRoutes.Held)
                {
                    throw new MedicalFeeHeldRouteConflictException(
                        $"Hasil jasa berstatus '{fee.Status}' berjalur '{fee.PaymentRoute ?? "-"}'; hanya hasil jasa Approved berjalur Ditahan yang dapat diputuskan.");
                }

                var blocks = await LoadBlocksAsync(new List<Guid> { fee.Id }, ct);
                if (blocks.TryGetValue(fee.Id, out var blockReason))
                {
                    throw new MedicalFeeHeldRouteConflictException(blockReason);
                }

                if (fee.FinalAmount <= 0m)
                {
                    throw new MedicalFeeHeldRouteConflictException("Nilai akhir jasa tidak positif; tidak ada yang dapat diserahkan ke Finance.");
                }

                var now = DateTime.UtcNow;
                var period = fee.Period!;
                var handoff = fee.FinanceHandoff;
                if (handoff is { IsDelete: false })
                {
                    // Penyerahan Withdrawn dari pengalihan sebelumnya dihidupkan lagi: indeks unik hanya mengizinkan satu baris aktif.
                    handoff.Status = MdfFinanceHandoffStatuses.Created;
                    handoff.GrossAmount = fee.FinalAmount;
                    handoff.FailureReason = null;
                    handoff.AcknowledgedAt = null;
                    handoff.WithdrawnAt = null;
                    handoff.WithdrawnBy = null;
                    handoff.WithdrawReason = null;
                    handoff.CorrelationId = Guid.NewGuid();
                    handoff.CausationId = period.Id;
                    handoff.RowVersion = Guid.NewGuid();
                    handoff.UpdateBy = actorUserId;
                    handoff.UpdateDateTime = now;
                }
                else
                {
                    handoff = new MdfFinanceHandoff
                    {
                        Id = Guid.NewGuid(),
                        ServiceFeeId = fee.Id,
                        HandoffKey = Guid.NewGuid(),
                        PayeeType = fee.PayeeType,
                        PayeeReferenceId = fee.PayeeReferenceId,
                        PeriodCode = period.PeriodCode,
                        GrossAmount = fee.FinalAmount,
                        Status = MdfFinanceHandoffStatuses.Created,
                        CorrelationId = Guid.NewGuid(),
                        CausationId = period.Id,
                        RowVersion = Guid.NewGuid(),
                        CreateBy = actorUserId,
                        CreateDateTime = now
                    };
                    _dbContext.MdfFinanceHandoffs.Add(handoff);
                }

                fee.Status = MdfServiceFeeStatuses.HandedOff;
                fee.PaymentRoute = MdfPaymentRoutes.FinanceAp;
                fee.PaymentRouteCause = MdfRouteCauses.OwnerDecision;
                fee.PaymentRouteReason = $"Diputuskan manual ke Finance: {reason}";
                fee.PaymentRouteDeterminedAt = now;
                fee.PaymentRouteDecidedBy = actorUserId;
                fee.RowVersion = Guid.NewGuid();
                fee.UpdateBy = actorUserId;
                fee.UpdateDateTime = now;

                await _dbContext.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                _logger.LogInformation(
                    "Jalur hasil jasa {Fee} diputuskan manual ke FINANCE_AP oleh {User}.", fee.FeeNumber, actorUserId);

                return new HeldRouteDecisionResponse
                {
                    ServiceFeeId = fee.Id,
                    FeeNumber = fee.FeeNumber,
                    Route = fee.PaymentRoute!,
                    Cause = fee.PaymentRouteCause!,
                    FeeStatus = fee.Status,
                    HandoffId = handoff.Id
                };
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync(ct);
                throw new MedicalFeeHeldRouteConflictException("Hasil jasa berubah di tengah proses. Muat ulang daftar.");
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        // ── Pembantu ──────────────────────────────────────────────────────────────────────

        /// <summary>Hasil jasa yang jalurnya tidak boleh diubah dari sini → alasannya (penyerahan Finance aktif atau klaim Payroll aktif).</summary>
        private async Task<Dictionary<Guid, string>> LoadBlocksAsync(List<Guid> feeIds, CancellationToken ct)
        {
            var blocks = new Dictionary<Guid, string>();
            if (feeIds.Count == 0)
            {
                return blocks;
            }

            var handoffs = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
                .Where(h => !h.IsDelete && h.Status != MdfFinanceHandoffStatuses.Withdrawn && feeIds.Contains(h.ServiceFeeId))
                .Select(h => new { h.ServiceFeeId, h.Status })
                .ToListAsync(ct);
            foreach (var h in handoffs)
            {
                blocks[h.ServiceFeeId] = $"Sudah ada penyerahan Finance aktif (status {h.Status}); jalur tidak dapat diubah dari sini.";
            }

            var claimed = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && x.SourceId != null && feeIds.Contains(x.SourceId.Value)
                    && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
                .Select(x => x.SourceId!.Value)
                .Distinct()
                .ToListAsync(ct);
            foreach (var id in claimed)
            {
                blocks[id] = "Sudah diklaim Payroll; jalur tidak dapat diubah dari sini.";
            }

            return blocks;
        }

        private async Task<Dictionary<Guid, string>> LoadPayeeNamesAsync(List<(string PayeeType, Guid PayeeReferenceId)> payees, CancellationToken ct)
        {
            var names = new Dictionary<Guid, string>();

            var doctorIds = payees.Where(p => p.PayeeType == MdfPayeeTypes.Doctor).Select(p => p.PayeeReferenceId).ToList();
            if (doctorIds.Count > 0)
            {
                foreach (var d in await _dbContext.MstDoctors.AsNoTracking().Where(d => doctorIds.Contains(d.Id))
                             .Select(d => new { d.Id, d.FullName }).ToListAsync(ct))
                {
                    names[d.Id] = d.FullName;
                }
            }

            var workforceIds = payees.Where(p => p.PayeeType != MdfPayeeTypes.Doctor).Select(p => p.PayeeReferenceId).ToList();
            if (workforceIds.Count > 0)
            {
                foreach (var w in await _dbContext.MstWorkforceProfiles.AsNoTracking().Where(w => workforceIds.Contains(w.Id))
                             .Select(w => new { w.Id, w.DisplayName }).ToListAsync(ct))
                {
                    names[w.Id] = w.DisplayName;
                }
            }

            return names;
        }
    }
}
