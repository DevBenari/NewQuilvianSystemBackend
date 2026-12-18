using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    /// <summary>
    /// PLAN-REPAIR-040: penutupan otomatis pegawai yang tanggal keluarnya sudah lewat.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Waktu.</b> Akun ditutup pukul 09.00 WIB sehari sesudah tanggal keluar, bukan tengah malam. Pegawai shift malam
    /// masih bertugas dan harus absen pulang sampai pukul 07.00, dan presensi hari terakhir baru diproses dini hari
    /// (pemrosesan presensi menolak akun nonaktif). Contoh: tanggal keluar 31 Januari → ditutup 1 Februari 09.00.
    /// </para>
    /// <para>
    /// <b>Syarat.</b> Hanya pemisahan yang sudah disetujui. Exit clearance yang belum selesai tidak menunda penutupan
    /// akun. Pemisahan lewat tanggal yang belum disetujui tidak ditutup; petugas SDM diingatkan satu kali.
    /// </para>
    /// <para>
    /// <b>Penanda.</b> <c>TrxEmployeeSeparation.CompletedAt</c> diisi saat penutupan, sehingga setiap pemisahan ditutup
    /// tepat satu kali dan Data Induk menolak pengaktifan kembali (lihat <c>WorkforceLifecycleGuardService</c>).
    /// Pegawai yang diterima kembali lewat Rekrutmen dan Onboarding tidak tertutup oleh pemisahan lamanya.
    /// </para>
    /// </remarks>
    public class SeparationClosureService : ISeparationClosureService
    {
        /// <summary>Jam penutupan (WIB) pada hari sesudah tanggal keluar.</summary>
        public const int ClosureHour = 9;

        private const string StatusApproved = "Approved";
        private const string HistoryTypeSeparation = "Separation";
        private const int ReasonMaxLength = 250;

        // Proses dibatalkan atau belum diajukan; status lain selain ini dan belum disetujui dianggap menunggu persetujuan.
        private static readonly string[] ClosedOrDraftStatuses = { "Draft", "Cancelled", "Rejected", "Withdrawn" };
        private static readonly string[] ApprovedStatuses = { StatusApproved, "FinalizedCompleted", "Completed" };
        private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

        private readonly ApplicationDbContext _dbContext;
        private readonly OrganizationAuthorizationProjectionService _authorizationProjection;
        private readonly IHrdNotificationService _notificationService;
        private readonly ILogger<SeparationClosureService> _logger;

        public SeparationClosureService(
            ApplicationDbContext dbContext,
            OrganizationAuthorizationProjectionService authorizationProjection,
            IHrdNotificationService notificationService,
            ILogger<SeparationClosureService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _authorizationProjection = authorizationProjection ?? throw new ArgumentNullException(nameof(authorizationProjection));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<SeparationClosureResult> CloseDueSeparationsAsync(DateTime hospitalNow, CancellationToken cancellationToken = default)
        {
            // Tanggal keluar terakhir yang sudah boleh ditutup.
            var lastClosableDate = hospitalNow.Date.AddDays(hospitalNow.Hour >= ClosureHour ? -1 : -2);

            var due = await _dbContext.TrxEmployeeSeparations
                .AsNoTracking()
                .Where(s => !s.IsDelete &&
                            s.CompletedAt == null &&
                            s.EffectiveSeparationDate <= lastClosableDate &&
                            !ClosedOrDraftStatuses.Contains(s.SeparationStatus))
                .OrderBy(s => s.EffectiveSeparationDate)
                .ThenBy(s => s.SeparationNumber)
                .Select(s => new { s.Id, s.SeparationNumber, s.SeparationStatus, s.ApprovalStatus, s.EffectiveSeparationDate })
                .ToListAsync(cancellationToken);

            int closed = 0, rehired = 0, awaiting = 0, failed = 0;
            foreach (var item in due)
            {
                // Satu pemisahan yang bermasalah tidak boleh menahan penutupan akun pegawai lain.
                try
                {
                    if (item.ApprovalStatus != StatusApproved && !ApprovedStatuses.Contains(item.SeparationStatus))
                    {
                        awaiting++;
                        await NotifyAwaitingApprovalAsync(item.Id, item.SeparationNumber, item.EffectiveSeparationDate, cancellationToken);
                        continue;
                    }

                    if (await CloseAsync(item.Id, cancellationToken)) closed++; else rehired++;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    failed++;
                    _logger.LogError(ex, "Penutupan pemisahan {SeparationNumber} gagal; dicoba lagi pada pemeriksaan berikutnya.", item.SeparationNumber);
                }
                finally
                {
                    _dbContext.ChangeTracker.Clear();
                }
            }

            return new SeparationClosureResult(closed, rehired, awaiting, failed);
        }

        /// <returns><c>true</c> bila pegawai ditutup; <c>false</c> bila ia sudah diterima kembali sesudah pemisahan ini.</returns>
        private async Task<bool> CloseAsync(Guid separationId, CancellationToken cancellationToken)
        {
            var separation = await _dbContext.TrxEmployeeSeparations
                .FirstAsync(s => s.Id == separationId, cancellationToken);
            var now = DateTime.UtcNow;
            var lastDay = separation.EffectiveSeparationDate.Date;

            // Sebagian pemisahan hanya menyimpan EmployeeId atau WorkforceProfileId; data lama pernah menukar keduanya.
            var employee = await _dbContext.MstEmployees
                .Where(e => !e.IsDelete &&
                            (e.WorkforceProfileId == separation.WorkforceProfileId ||
                             (separation.EmployeeId != null && e.Id == separation.EmployeeId)))
                .FirstOrDefaultAsync(cancellationToken);
            var profileId = employee?.WorkforceProfileId ?? separation.WorkforceProfileId;
            var doctor = await _dbContext.MstDoctors
                .FirstOrDefaultAsync(d => !d.IsDelete && d.WorkforceProfileId == profileId, cancellationToken);
            var profile = await _dbContext.MstWorkforceProfiles
                .FirstOrDefaultAsync(p => p.Id == profileId && !p.IsDelete, cancellationToken);

            if ((employee is { IsActive: true } && employee.JoinDate.Date > lastDay) ||
                (doctor is { IsActive: true } && doctor.JoinDate?.Date > lastDay))
            {
                separation.CompletedAt = now;
                separation.UpdateDateTime = now;
                await _dbContext.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Pemisahan {SeparationNumber} ditandai selesai tanpa penutupan: pegawai sudah diterima kembali.", separation.SeparationNumber);
                return false;
            }

            var previousStatusId = employee?.EmploymentStatusId ?? doctor?.EmploymentStatusId;
            var finalStatus = await ResolveFinalStatusAsync(separation, cancellationToken);
            var reason = Truncate($"{DescribeType(separation.SeparationType)} ({separation.SeparationNumber})", ReasonMaxLength);

            if (employee != null)
            {
                // Payroll menghitung gaji terakhir dari ResignDate; tanpa tanggal ini pegawai nonaktif dikeluarkan dari periode berjalan.
                employee.ResignDate = employee.IsActive ? lastDay : employee.ResignDate ?? lastDay;
                employee.ResignReason ??= reason;
                if (finalStatus != null) employee.EmploymentStatusId = finalStatus.Id;
                employee.IsActive = false;
                employee.UpdateDateTime = now;
            }

            if (doctor != null)
            {
                doctor.ResignDate = doctor.IsActive ? lastDay : doctor.ResignDate ?? lastDay;
                doctor.ResignReason ??= reason;
                if (finalStatus != null) doctor.EmploymentStatusId = finalStatus.Id;
                doctor.IsActive = false;
                doctor.UpdateDateTime = now;
            }

            if (profile != null)
            {
                profile.IsActive = false;
                profile.UpdateDateTime = now;
            }

            var employeeId = employee?.Id;
            var doctorId = doctor?.Id;
            var users = await _dbContext.Users
                .Where(u => u.WorkforceProfileId == profileId ||
                            (employeeId != null && u.EmployeeId == employeeId) ||
                            (doctorId != null && u.DoctorId == doctorId))
                .ToListAsync(cancellationToken);
            foreach (var user in users)
            {
                // Login dan setiap pemeriksaan hak akses menolak akun nonaktif, jadi sesi yang masih terbuka ikut berakhir.
                user.IsActive = false;
                user.UpdateDateTime = now;
            }

            var organization = await ClosePlacementsAsync(profileId, lastDay, now, cancellationToken);
            await CloseContractsAsync(profileId, lastDay, now, cancellationToken);

            _dbContext.WfpEmploymentHistories.Add(new WfpEmploymentHistory
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = profileId,
                HistoryType = HistoryTypeSeparation,
                OldEmploymentStatusId = previousStatusId,
                NewEmploymentStatusId = finalStatus?.Id,
                OldDepartmentId = organization?.DepartmentId,
                OldPositionId = organization?.PositionId,
                OldOrganizationUnitId = organization?.OrganizationUnitId,
                EffectiveDate = lastDay,
                Reason = reason,
                ReferenceType = nameof(TrxEmployeeSeparation),
                ReferenceId = separation.Id,
                ApprovedByUserId = separation.ApprovedByUserId,
                ApprovedAt = separation.ApprovedDate.HasValue
                    ? DateTime.SpecifyKind(separation.ApprovedDate.Value, DateTimeKind.Utc)
                    : null,
                Description = "Ditutup otomatis karena tanggal keluar sudah lewat; akun login dinonaktifkan.",
                IsActive = true,
                CreateDateTime = now
            });

            separation.PreviousEmploymentStatusId ??= previousStatusId;
            separation.FinalEmploymentStatusId = finalStatus?.Id;
            separation.CompletedAt = now;
            separation.UpdateDateTime = now;

            // Status, akun, penempatan, kontrak, riwayat, dan penanda tersimpan dalam satu transaksi SaveChanges.
            await _dbContext.SaveChangesAsync(cancellationToken);

            var personName = employee?.FullName ?? doctor?.FullName ?? profile?.DisplayName ?? "Pegawai";
            _logger.LogInformation(
                "Pemisahan {SeparationNumber} ditutup: profil {WorkforceProfileId} nonaktif, {UserCount} akun login dinonaktifkan.",
                separation.SeparationNumber, profileId, users.Count);

            // Penutupan di atas sudah mengunci akses; dua langkah berikut hanya pelengkap dan tidak membatalkannya.
            await RunFollowUpAsync(separation.SeparationNumber, "penyelarasan hak akses organisasi", () =>
                _authorizationProjection.ReconcileWorkforceProfileAsync(profileId, Guid.Empty, cancellationToken: cancellationToken));
            await RunFollowUpAsync(separation.SeparationNumber, "pemberitahuan SDM", () =>
                NotifyClosedAsync(separation, personName, finalStatus?.EmploymentStatusName, profileId, users.Count, cancellationToken));

            return true;
        }

        /// <summary>
        /// Mengakhiri penempatan pada hari terakhir. <c>IsActive</c> penempatan yang sudah berjalan sengaja dipertahankan:
        /// payroll dan presensi periode terakhir membaca penempatan aktif yang tanggalnya beririsan, sedangkan hitungan
        /// formasi terisi hanya melihat tanggal sehingga kursinya langsung tercatat kosong.
        /// </summary>
        private async Task<WfpOrganizationAssignment?> ClosePlacementsAsync(Guid profileId, DateTime lastDay, DateTime now, CancellationToken cancellationToken)
        {
            var organizations = await _dbContext.WfpOrganizationAssignments
                .Where(x => x.WorkforceProfileId == profileId && x.IsActive && !x.IsDelete &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate > lastDay))
                .ToListAsync(cancellationToken);
            foreach (var item in organizations)
            {
                var notStarted = item.EffectiveStartDate.Date > lastDay;
                item.EffectiveEndDate = notStarted ? item.EffectiveStartDate.Date : lastDay;
                if (notStarted) item.IsActive = false;
                item.UpdateDateTime = now;
            }

            var positions = await _dbContext.WfpPositionAssignments
                .Where(x => x.WorkforceProfileId == profileId && x.IsActive && !x.IsDelete &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate > lastDay))
                .ToListAsync(cancellationToken);
            foreach (var item in positions)
            {
                var notStarted = item.EffectiveStartDate.Date > lastDay;
                item.EffectiveEndDate = notStarted ? item.EffectiveStartDate.Date : lastDay;
                if (notStarted) item.IsActive = false;
                item.UpdateDateTime = now;
            }

            return organizations.OrderByDescending(x => x.IsPrimary).ThenByDescending(x => x.EffectiveStartDate).FirstOrDefault();
        }

        /// <summary>
        /// Kontrak berjalan diakhiri supaya tidak muncul lagi di daftar kontrak yang perlu diperpanjang. Perpanjangan yang
        /// belum mulai dibatalkan supaya proses harian tidak mengaktifkannya; kontrak penerimaan kembali bukan
        /// perpanjangan (tanpa kontrak sebelumnya), jadi tidak ikut dibatalkan.
        /// </summary>
        private async Task CloseContractsAsync(Guid profileId, DateTime lastDay, DateTime now, CancellationToken cancellationToken)
        {
            var contracts = await _dbContext.WfpContractHistories
                .Where(c => c.WorkforceProfileId == profileId && !c.IsDelete &&
                            ((c.IsCurrent && c.StartDate <= lastDay) ||
                             (c.PreviousContractHistoryId != null && c.StartDate > lastDay &&
                              (c.ContractStatus == EmploymentLifecycleValueConstants.ContractStatusDraft ||
                               c.ContractStatus == EmploymentLifecycleValueConstants.ContractStatusSigned))))
                .ToListAsync(cancellationToken);
            foreach (var contract in contracts)
            {
                var notStarted = contract.StartDate.Date > lastDay;
                if (notStarted)
                {
                    contract.ContractStatus = EmploymentLifecycleValueConstants.ContractStatusCancelled;
                }
                else if (contract.ContractStatus == EmploymentLifecycleValueConstants.ContractStatusActive ||
                         contract.ContractStatus == EmploymentLifecycleValueConstants.ContractStatusSigned)
                {
                    contract.ContractStatus = EmploymentLifecycleValueConstants.ContractStatusEnded;
                }
                contract.IsCurrent = false;
                contract.RowVersion = Guid.NewGuid();
                contract.UpdateDateTime = now;
            }
        }

        /// <summary>
        /// Status akhir: pilihan SDM pada pemisahan, lalu kode sesuai jenis pemisahan, lalu "Pemberhentian Hubungan Kerja".
        /// Bila master tidak memuat satu pun, status lama dibiarkan; penutupan akun tetap jalan.
        /// </summary>
        private async Task<MstEmploymentStatus?> ResolveFinalStatusAsync(TrxEmployeeSeparation separation, CancellationToken cancellationToken)
        {
            var statuses = await _dbContext.MstEmploymentStatuses
                .AsNoTracking()
                .Where(s => !s.IsDelete && s.IsActive && !s.IsActiveEmployment)
                .ToListAsync(cancellationToken);

            var chosen = statuses.FirstOrDefault(s => s.Id == separation.FinalEmploymentStatusId);
            if (chosen != null) return chosen;

            foreach (var code in CandidateStatusCodes(separation.SeparationType))
            {
                var match = statuses.FirstOrDefault(s => string.Equals(s.EmploymentStatusCode, code, StringComparison.OrdinalIgnoreCase));
                if (match != null) return match;
            }

            _logger.LogWarning(
                "Master status kepegawaian belum memuat status untuk pemisahan {SeparationNumber}; status pegawai tidak diubah.",
                separation.SeparationNumber);
            return null;
        }

        private static IEnumerable<string> CandidateStatusCodes(string separationType)
        {
            if (IsType(separationType, "Resign")) yield return "RESIGNED";
            if (IsType(separationType, "Retire")) yield return "RETIRED";
            yield return "TERMINATED";
        }

        private static string DescribeType(string separationType)
        {
            if (IsType(separationType, "Resign")) return "Mengundurkan diri";
            if (IsType(separationType, "Retire")) return "Pensiun";
            if (IsType(separationType, "Contract")) return "Kontrak kerja berakhir";
            if (IsType(separationType, "Probation")) return "Tidak lulus masa percobaan";
            return "Pemutusan hubungan kerja";
        }

        private static bool IsType(string separationType, string keyword) =>
            separationType.Contains(keyword, StringComparison.OrdinalIgnoreCase);

        private async Task NotifyClosedAsync(
            TrxEmployeeSeparation separation, string personName, string? statusName, Guid profileId, int userCount, CancellationToken cancellationToken)
        {
            var directReports = await _dbContext.WfpManagerAssignments
                .AsNoTracking()
                .Where(m => m.ManagerWorkforceProfileId == profileId && m.IsActive && !m.IsDelete)
                .Join(_dbContext.MstWorkforceProfiles.Where(p => p.IsActive && !p.IsDelete),
                    m => m.WorkforceProfileId, p => p.Id, (m, p) => p.Id)
                .Distinct()
                .CountAsync(cancellationToken);

            var body = $"Tanggal keluar {FormatDate(separation.EffectiveSeparationDate)} sudah lewat ({separation.SeparationNumber}). "
                + (userCount > 0 ? "Akun login sudah dinonaktifkan" : "Pegawai ini tidak punya akun login")
                + (statusName == null ? "." : $" dan status kepegawaian menjadi {statusName}.")
                + (directReports > 0
                    ? $" Masih ada {directReports} pegawai yang mencatat orang ini sebagai atasan; tetapkan atasan baru supaya pengajuan mereka tidak tertahan."
                    : string.Empty);

            await _notificationService.NotifyPermissionHoldersAsync(
                "EmployeeSeparation",
                "Initiate",
                BuildNotification(
                    $"{personName} sudah tidak aktif",
                    body,
                    directReports > 0 ? HrdNotificationPriorities.High : HrdNotificationPriorities.Normal,
                    separation.Id,
                    "CLOSED"),
                cancellationToken);
        }

        private Task NotifyAwaitingApprovalAsync(Guid separationId, string separationNumber, DateTime effectiveDate, CancellationToken cancellationToken) =>
            _notificationService.NotifyPermissionHoldersAsync(
                "EmployeeSeparation",
                "Initiate",
                BuildNotification(
                    $"Pemisahan {separationNumber} lewat tanggal dan belum disetujui",
                    $"Tanggal keluar {FormatDate(effectiveDate)} sudah lewat, tetapi pemisahan ini belum disetujui. Akun login pegawai masih aktif sampai pemisahan disetujui.",
                    HrdNotificationPriorities.High,
                    separationId,
                    "AWAITING"),
                cancellationToken);

        private static HrdNotificationRequest BuildNotification(string title, string body, string priority, Guid separationId, string kind) =>
            new(Title: title,
                Body: body,
                Category: HrdNotificationCategories.Separation,
                Priority: priority,
                DeepLinkUrl: $"/hrd/employee-relations/separations/{separationId}",
                SourceModule: "Hrd.Lifecycle.SeparationClosure",
                ReferenceType: nameof(TrxEmployeeSeparation),
                ReferenceId: separationId,
                DedupKey: $"SEPARATION-{kind}|{separationId:N}");

        private async Task RunFollowUpAsync(string separationNumber, string step, Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Pemisahan {SeparationNumber} sudah ditutup, tetapi {Step} gagal.", separationNumber, step);
                _dbContext.ChangeTracker.Clear();
            }
        }

        private static string FormatDate(DateTime date) => date.ToString("d MMMM yyyy", Indonesian);

        private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength];
    }
}
