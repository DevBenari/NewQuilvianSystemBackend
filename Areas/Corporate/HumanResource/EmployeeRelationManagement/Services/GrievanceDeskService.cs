using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    /// <summary>
    /// Daftar dan isi keluhan pegawai untuk petugas SDM (PLAN-REPAIR-051 M7).
    /// </summary>
    /// <remarks>
    /// Sebelumnya keluhan tersimpan tetapi tidak punya daftar selain milik pelapor sendiri, sehingga petugas SDM tidak pernah
    /// tahu ada keluhan. Laporan rahasia (whistleblower) tidak pernah tampil di sini; salurannya Kotak Masuk Kepatuhan.
    /// </remarks>
    public interface IGrievanceDeskService
    {
        Task<PagedResult<GrievanceDeskListItemDto>> GetGrievancesAsync(GrievanceDeskListQuery query, CancellationToken cancellationToken = default);
        Task<GrievanceDeskDetailDto?> GetGrievanceAsync(Guid grievanceId, CancellationToken cancellationToken = default);
    }

    public class GrievanceDeskService : IGrievanceDeskService
    {
        private readonly ApplicationDbContext _context;

        public GrievanceDeskService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<PagedResult<GrievanceDeskListItemDto>> GetGrievancesAsync(GrievanceDeskListQuery q, CancellationToken cancellationToken = default)
        {
            var (page, size) = HrCrossEmployeeLookup.NormalizePage(q.PageNumber, q.PageSize);
            var pattern = HrCrossEmployeeLookup.LikePattern(q.Search);
            var rows = _context.TrxEmployeeGrievances.AsNoTracking().Where(x => !x.IsDelete && !x.IsWhistleblowerCase);

            if (!string.IsNullOrWhiteSpace(q.Status)) rows = rows.Where(x => x.GrievanceStatus == q.Status);
            if (!string.IsNullOrWhiteSpace(q.Category)) rows = rows.Where(x => x.Category == q.Category);
            if (pattern != null)
            {
                rows = rows.Where(x => EF.Functions.ILike(x.GrievanceNumber, pattern)
                    || (x.ComplainantWorkforceProfile != null && EF.Functions.ILike(x.ComplainantWorkforceProfile.DisplayName, pattern)));
            }

            var total = await rows.CountAsync(cancellationToken);
            var items = await rows
                .OrderBy(x => x.GrievanceStatus == "Resolved")
                .ThenBy(x => x.TargetResolutionDate)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new GrievanceDeskListItemDto
                {
                    GrievanceId = x.Id,
                    TicketNumber = x.GrievanceNumber,
                    ComplainantName = x.ComplainantWorkforceProfile != null ? x.ComplainantWorkforceProfile.DisplayName : "Pegawai tidak ditemukan",
                    ComplainantCode = x.ComplainantEmployee != null ? x.ComplainantEmployee.EmployeeNumber : null,
                    ComplainantUnit = x.ComplainantWorkforceProfile != null && x.ComplainantWorkforceProfile.PrimaryDepartment != null ? x.ComplainantWorkforceProfile.PrimaryDepartment.DepartmentName : null,
                    Category = x.Category ?? x.GrievanceType,
                    TargetUnit = x.TargetUnit,
                    SeverityLevel = x.SeverityLevel,
                    TargetResolutionDate = x.TargetResolutionDate ?? x.GrievanceDate.AddDays(14),
                    Status = x.GrievanceStatus,
                    CreatedAt = x.CreateDateTime
                })
                .ToListAsync(cancellationToken);

            return HrCrossEmployeeLookup.ToPaged(items, total, page, size);
        }

        public Task<GrievanceDeskDetailDto?> GetGrievanceAsync(Guid grievanceId, CancellationToken cancellationToken = default) =>
            _context.TrxEmployeeGrievances.AsNoTracking()
                .Where(x => x.Id == grievanceId && !x.IsDelete && !x.IsWhistleblowerCase)
                .Select(x => new GrievanceDeskDetailDto
                {
                    GrievanceId = x.Id,
                    TicketNumber = x.GrievanceNumber,
                    ComplainantName = x.ComplainantWorkforceProfile != null ? x.ComplainantWorkforceProfile.DisplayName : "Pegawai tidak ditemukan",
                    ComplainantCode = x.ComplainantEmployee != null ? x.ComplainantEmployee.EmployeeNumber : null,
                    ComplainantUnit = x.ComplainantWorkforceProfile != null && x.ComplainantWorkforceProfile.PrimaryDepartment != null ? x.ComplainantWorkforceProfile.PrimaryDepartment.DepartmentName : null,
                    Category = x.Category ?? x.GrievanceType,
                    TargetUnit = x.TargetUnit,
                    SeverityLevel = x.SeverityLevel,
                    TargetResolutionDate = x.TargetResolutionDate ?? x.GrievanceDate.AddDays(14),
                    Status = x.GrievanceStatus,
                    CreatedAt = x.CreateDateTime,
                    Description = x.GrievanceDetailsRestricted ?? x.GrievanceSummary,
                    ResolutionNotes = x.ResolutionNotes,
                    ResolvedAt = x.ResolvedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
    }
}
