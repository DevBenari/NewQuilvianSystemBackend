using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Constants;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services
{
    /// <summary>
    /// Background Worker reset plafon tahunan per 1 Januari (Slice S-D3, BE-HRD-190; aturan BEN-B6, VR-BEN-22, FR-BEN-24):
    /// sisa plafon berobat RS tahun lalu hangus (tanpa carry-forward) dan plafon tahun baru dipulihkan.
    /// <para>
    /// PLAN-REPAIR-017 (2 Des 2026). Versi lama menulis baris mutasi <c>YearEndExpiryReset</c>/<c>AnnualAllocation</c>/<c>EMPLOYEE</c>
    /// yang melanggar CHECK buku besar (hanya <c>USE</c>/<c>RETURN</c> terkait tagihan, <c>ENROLLMENT</c>/<c>DEPENDENT</c>, Amount &gt; 0),
    /// sehingga seluruh reset gagal; selain itu hanya memproses saldo &gt; 0, tidak menyentuh tanggungan, dan tidak aman dijalankan ulang.
    /// Kini saldo tahun berjalan dihitung ulang dari buku besar: pemakaian bersih = USE sejak 1 Januari 00.00 WIB dikurangi RETURN
    /// yang membalik USE tahun berjalan; sisa = plafon − pemakaian bersih. Perhitungan idempoten (dijalankan berkali-kali hasilnya sama)
    /// dan pembaruan bersyarat agar tidak menimpa pemakaian kasir yang terjadi bersamaan. Jejak audit lewat log terstruktur.
    /// </para>
    /// </summary>
    public class YearEndBenefitExpiryWorker : BackgroundService
    {
        /// <summary>Reset dijalankan pada 1–7 Januari WIB agar tetap terjadi walau server mati pada 1 Januari.</summary>
        public const int ResetWindowDays = 7;

        private static readonly TimeSpan Wib = TimeSpan.FromHours(7);
        private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<YearEndBenefitExpiryWorker> _logger;

        public YearEndBenefitExpiryWorker(
            IServiceProvider serviceProvider,
            ILogger<YearEndBenefitExpiryWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        /// <summary>True bila tanggal WIB berada di jendela reset 1–7 Januari.</summary>
        public static bool IsInResetWindow(DateTimeOffset now)
        {
            var wib = now.ToOffset(Wib);
            return wib.Month == 1 && wib.Day <= ResetWindowDays;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("YearEndBenefitExpiryWorker dimulai.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (IsInResetWindow(DateTimeOffset.UtcNow))
                    {
                        await RunYearEndExpiryResetAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Terjadi kesalahan pada eksekusi YearEndBenefitExpiryWorker.");
                }

                // Periksa setiap 12 jam; perhitungan idempoten sehingga pemeriksaan berulang di jendela reset aman.
                await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
            }
        }

        public async Task<int> RunYearEndExpiryResetAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var year = DateTimeOffset.UtcNow.ToOffset(Wib).Year;
            return await ResetAnnualBalancesAsync(dbContext, year, _logger, cancellationToken);
        }

        /// <summary>
        /// Hitung ulang saldo plafon tahun <paramref name="year"/> untuk kepesertaan Aktif dan tanggungan Terverifikasi.
        /// Mengembalikan jumlah baris (kepesertaan + tanggungan) yang diperbarui.
        /// </summary>
        public static async Task<int> ResetAnnualBalancesAsync(
            ApplicationDbContext dbContext, int year, ILogger logger, CancellationToken cancellationToken)
        {
            var yearStart = new DateTimeOffset(year, 1, 1, 0, 0, 0, Wib);

            var enrollments = await dbContext.TrxEmployeeBenefitEnrollments.AsNoTracking()
                .Where(x => !x.IsDelete && x.EnrollmentStatus == EmployeeBenefitEnrollmentStatuses.Active)
                .Select(x => new { x.Id, x.WorkforceProfileId, x.CoverageLimitAmount, x.UsedAmount, x.RemainingAmount })
                .ToListAsync(cancellationToken);
            var enrollmentIds = enrollments.Select(x => x.Id).ToList();

            var dependents = await dbContext.TrxEmployeeBenefitDependents.AsNoTracking()
                .Where(x => !x.IsDelete && x.DependentStatus == EmployeeBenefitDependentStatuses.Verified
                    && enrollmentIds.Contains(x.EmployeeBenefitEnrollmentId))
                .Select(x => new { x.Id, x.EmployeeBenefitEnrollmentId, x.CoverageLimitAmount, x.UsedAmount, x.RemainingAmount })
                .ToListAsync(cancellationToken);

            // Buku besar kepesertaan aktif; saring tanggal di memori (perbandingan DateTimeOffset tidak didukung semua provider).
            var movements = await dbContext.HrdBenefitBalanceMovements.AsNoTracking()
                .Where(m => enrollmentIds.Contains(m.EmployeeBenefitEnrollmentId))
                .Select(m => new { m.Id, m.EmployeeBenefitEnrollmentId, m.EmployeeBenefitDependentId, m.BenefitPersonKind, m.MovementType, m.Amount, m.OccurredAt, m.ReversesMovementId })
                .ToListAsync(cancellationToken);

            var usesThisYear = movements
                .Where(m => m.MovementType == BenefitMovementTypes.Use && m.OccurredAt >= yearStart)
                .ToDictionary(m => m.Id);
            var returnsThisYear = movements
                .Where(m => m.MovementType == BenefitMovementTypes.Return && m.ReversesMovementId.HasValue && usesThisYear.ContainsKey(m.ReversesMovementId.Value))
                .ToList();

            var updated = 0;
            var skippedNoLimit = 0;
            var now = DateTime.UtcNow;

            foreach (var e in enrollments)
            {
                if (e.CoverageLimitAmount <= 0m) { skippedNoLimit++; continue; }
                var used = Math.Min(NetUsedForEnrollment(e.Id), e.CoverageLimitAmount);
                var remaining = Math.Max(e.CoverageLimitAmount - used, 0m);
                if (e.UsedAmount == used && e.RemainingAmount == remaining) continue;

                var oldUsed = e.UsedAmount;
                var oldRemaining = e.RemainingAmount;
                var rowVersion = Guid.NewGuid();
                var affected = await dbContext.TrxEmployeeBenefitEnrollments
                    .Where(x => x.Id == e.Id && x.UsedAmount == oldUsed && x.RemainingAmount == oldRemaining)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.UsedAmount, used)
                        .SetProperty(x => x.RemainingAmount, remaining)
                        .SetProperty(x => x.RowVersion, rowVersion)
                        .SetProperty(x => x.UpdateDateTime, (DateTime?)now)
                        .SetProperty(x => x.UpdateBy, SystemUserId), cancellationToken);
                if (affected == 0)
                {
                    logger.LogWarning("[BEN-B6] Reset plafon kepesertaan {EnrollmentId} dilewati karena saldo berubah bersamaan; dicoba lagi pada pemeriksaan berikutnya.", e.Id);
                    continue;
                }

                updated++;
                logger.LogInformation(
                    "[BEN-B6] Reset plafon {Year} kepesertaan {EnrollmentId} (profil {WorkforceProfileId}): sisa lama Rp {OldRemaining:N0} hangus; plafon Rp {Limit:N0}, pemakaian tahun berjalan Rp {Used:N0}, sisa baru Rp {Remaining:N0}.",
                    year, e.Id, e.WorkforceProfileId, oldRemaining, e.CoverageLimitAmount, used, remaining);
            }

            foreach (var d in dependents)
            {
                if (d.CoverageLimitAmount <= 0m) { skippedNoLimit++; continue; }
                var used = Math.Min(NetUsedForDependent(d.Id), d.CoverageLimitAmount);
                var remaining = Math.Max(d.CoverageLimitAmount - used, 0m);
                if (d.UsedAmount == used && d.RemainingAmount == remaining) continue;

                var oldUsed = d.UsedAmount;
                var oldRemaining = d.RemainingAmount;
                var rowVersion = Guid.NewGuid();
                var affected = await dbContext.TrxEmployeeBenefitDependents
                    .Where(x => x.Id == d.Id && x.UsedAmount == oldUsed && x.RemainingAmount == oldRemaining)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.UsedAmount, used)
                        .SetProperty(x => x.RemainingAmount, remaining)
                        .SetProperty(x => x.RowVersion, rowVersion)
                        .SetProperty(x => x.UpdateDateTime, (DateTime?)now)
                        .SetProperty(x => x.UpdateBy, SystemUserId), cancellationToken);
                if (affected == 0)
                {
                    logger.LogWarning("[BEN-B6] Reset plafon tanggungan {DependentId} dilewati karena saldo berubah bersamaan; dicoba lagi pada pemeriksaan berikutnya.", d.Id);
                    continue;
                }

                updated++;
                logger.LogInformation(
                    "[BEN-B6] Reset plafon {Year} tanggungan {DependentId} (kepesertaan {EnrollmentId}): sisa lama Rp {OldRemaining:N0} hangus; plafon Rp {Limit:N0}, pemakaian tahun berjalan Rp {Used:N0}, sisa baru Rp {Remaining:N0}.",
                    year, d.Id, d.EmployeeBenefitEnrollmentId, oldRemaining, d.CoverageLimitAmount, used, remaining);
            }

            logger.LogInformation(
                "[BEN-B6] Reset plafon tahun {Year} selesai: {Updated} saldo diperbarui dari {Enrollments} kepesertaan aktif dan {Dependents} tanggungan; {Skipped} dilewati karena plafon 0.",
                year, updated, enrollments.Count, dependents.Count, skippedNoLimit);
            return updated;

            decimal NetUsedForEnrollment(Guid enrollmentId)
            {
                var used = usesThisYear.Values
                    .Where(m => m.EmployeeBenefitEnrollmentId == enrollmentId && m.BenefitPersonKind == BenefitPersonKinds.Enrollment)
                    .Sum(m => m.Amount);
                var returned = returnsThisYear
                    .Where(m => m.EmployeeBenefitEnrollmentId == enrollmentId && m.BenefitPersonKind == BenefitPersonKinds.Enrollment)
                    .Sum(m => m.Amount);
                return Math.Max(used - returned, 0m);
            }

            decimal NetUsedForDependent(Guid dependentId)
            {
                var used = usesThisYear.Values
                    .Where(m => m.EmployeeBenefitDependentId == dependentId && m.BenefitPersonKind == BenefitPersonKinds.Dependent)
                    .Sum(m => m.Amount);
                var returned = returnsThisYear
                    .Where(m => m.EmployeeBenefitDependentId == dependentId && m.BenefitPersonKind == BenefitPersonKinds.Dependent)
                    .Sum(m => m.Amount);
                return Math.Max(used - returned, 0m);
            }
        }
    }
}
