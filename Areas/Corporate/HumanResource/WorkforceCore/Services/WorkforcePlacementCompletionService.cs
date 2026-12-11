using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services
{
    /// <summary>
    /// Pelengkapan kolom RS &amp; unit yang masih kosong pada penempatan utama aktif pegawai
    /// (PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI.md bagian 5.1 &amp; Fase 3).
    /// Tidak mengubah departemen, jabatan, atau tanggal, dan tidak menimpa kolom RS/unit yang sudah terisi;
    /// mutasi unit tetap melalui SK Kepegawaian (HRD-DEC-047/048).
    /// </summary>
    public class WorkforcePlacementCompletionService
    {
        private const string LogCategory = "Corporate.HumanResource.WorkforceCore";
        public const int MaxEmployeesPerRequest = 200;

        private readonly ApplicationDbContext _dbContext;
        private readonly LoggerService? _loggerService;

        public WorkforcePlacementCompletionService(
            ApplicationDbContext dbContext,
            LoggerService? loggerService = null)
        {
            _dbContext = dbContext;
            _loggerService = loggerService;
        }

        public async Task<WorkforcePlacementCompletionOptionsResponse> GetOptionsAsync(
            DateTime? utcNow = null,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.SpecifyKind(utcNow ?? DateTime.UtcNow, DateTimeKind.Utc);

            var employees = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.WorkforceProfileId,
                    x.FullName,
                    x.EmployeeNumber,
                    x.PrimaryDepartmentId,
                    x.PrimaryPositionId
                })
                .ToListAsync(cancellationToken);

            var profileIds = employees.Select(x => x.WorkforceProfileId).Distinct().ToList();

            var placements = (await _dbContext.Set<WfpOrganizationAssignment>()
                    .AsNoTracking()
                    .Where(x =>
                        profileIds.Contains(x.WorkforceProfileId) &&
                        x.IsActive &&
                        !x.IsDelete &&
                        !x.IsCancel &&
                        x.IsPrimary &&
                        x.EffectiveStartDate <= now &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                    .Select(x => new
                    {
                        x.WorkforceProfileId,
                        x.DepartmentId,
                        x.PositionId,
                        x.HospitalSiteId,
                        x.OrganizationUnitId,
                        x.EffectiveStartDate
                    })
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveStartDate).First());

            var departmentIds = placements.Values.Select(x => x.DepartmentId)
                .Concat(employees.Select(x => x.PrimaryDepartmentId))
                .Distinct()
                .ToList();
            var positionIds = placements.Values.Select(x => x.PositionId)
                .Concat(employees.Select(x => x.PrimaryPositionId))
                .Distinct()
                .ToList();

            var departmentNames = await _dbContext.Set<MstDepartment>().AsNoTracking()
                .Where(x => departmentIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
            var positionNames = await _dbContext.Set<MstPosition>().AsNoTracking()
                .Where(x => positionIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.PositionName, cancellationToken);

            var incompleteEmployees = new List<WorkforcePlacementCompletionEmployeeOption>();
            foreach (var emp in employees)
            {
                if (!placements.TryGetValue(emp.WorkforceProfileId, out var placement))
                {
                    continue;
                }

                var missingSite = !placement.HospitalSiteId.HasValue;
                var missingUnit = !placement.OrganizationUnitId.HasValue;
                if (!missingSite && !missingUnit)
                {
                    continue;
                }

                var deptId = placement.DepartmentId != Guid.Empty ? placement.DepartmentId : emp.PrimaryDepartmentId;
                var posId = placement.PositionId != Guid.Empty ? placement.PositionId : emp.PrimaryPositionId;

                incompleteEmployees.Add(new WorkforcePlacementCompletionEmployeeOption
                {
                    EmployeeId = emp.Id,
                    WorkforceProfileId = emp.WorkforceProfileId,
                    FullName = emp.FullName,
                    EmployeeNumber = string.IsNullOrWhiteSpace(emp.EmployeeNumber) ? null : emp.EmployeeNumber.Trim(),
                    DepartmentId = deptId,
                    DepartmentName = departmentNames.GetValueOrDefault(deptId, "-"),
                    PositionName = positionNames.GetValueOrDefault(posId, "-"),
                    MissingSite = missingSite,
                    MissingUnit = missingUnit,
                    MissingLabel = missingSite && missingUnit
                        ? "RS & unit kosong"
                        : missingUnit ? "Unit kosong" : "RS kosong",
                    CurrentHospitalSiteId = placement.HospitalSiteId,
                    CurrentOrganizationUnitId = placement.OrganizationUnitId
                });
            }

            incompleteEmployees = incompleteEmployees
                .OrderBy(x => x.DepartmentName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.PositionName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var departments = incompleteEmployees
                .GroupBy(x => new { x.DepartmentId, x.DepartmentName })
                .Select(g => new WorkforcePlacementCompletionDepartmentOption
                {
                    Id = g.Key.DepartmentId,
                    Name = g.Key.DepartmentName,
                    IncompleteCount = g.Count()
                })
                .OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var sites = await _dbContext.Set<MstHospitalSite>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderByDescending(x => x.IsMainSite)
                .ThenBy(x => x.SiteName)
                .Select(x => new WorkforcePlacementCompletionSiteOption
                {
                    Id = x.Id,
                    Code = x.SiteCode,
                    Name = x.SiteName
                })
                .ToListAsync(cancellationToken);

            var activeSiteIds = sites.Select(x => x.Id).ToHashSet();

            var units = await _dbContext.Set<MstOrganizationUnit>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete && x.HospitalSiteId.HasValue && activeSiteIds.Contains(x.HospitalSiteId.Value))
                .OrderBy(x => x.UnitName)
                .Select(x => new WorkforcePlacementCompletionUnitOption
                {
                    Id = x.Id,
                    HospitalSiteId = x.HospitalSiteId,
                    DepartmentId = x.DepartmentId,
                    Code = x.UnitCode,
                    Name = x.UnitName,
                    UnitType = x.UnitType
                })
                .ToListAsync(cancellationToken);

            return new WorkforcePlacementCompletionOptionsResponse
            {
                Departments = departments,
                HospitalSites = sites,
                OrganizationUnits = units,
                Employees = incompleteEmployees
            };
        }

        public async Task<WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>> CompleteAsync(
            CompleteWorkforcePlacementRequest? request,
            Guid actorUserId,
            DateTime? utcNow = null,
            CancellationToken cancellationToken = default)
        {
            if (request == null || request.HospitalSiteId == Guid.Empty || request.OrganizationUnitId == Guid.Empty)
            {
                return WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Rumah sakit dan unit wajib dipilih.");
            }

            if (request.EmployeeIds == null ||
                request.EmployeeIds.Count == 0 ||
                request.EmployeeIds.Count > MaxEmployeesPerRequest ||
                request.EmployeeIds.Any(id => id == Guid.Empty) ||
                request.EmployeeIds.Distinct().Count() != request.EmployeeIds.Count)
            {
                return WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pilih 1 sampai 200 pegawai.");
            }

            var siteExists = await _dbContext.Set<MstHospitalSite>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.HospitalSiteId && x.IsActive && !x.IsDelete, cancellationToken);
            if (!siteExists)
            {
                return WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Unit tidak berada di rumah sakit yang dipilih.");
            }

            var unit = await _dbContext.Set<MstOrganizationUnit>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == request.OrganizationUnitId &&
                    x.IsActive &&
                    !x.IsDelete,
                    cancellationToken);
            if (unit == null || unit.HospitalSiteId != request.HospitalSiteId)
            {
                return WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Unit tidak berada di rumah sakit yang dipilih.");
            }

            var now = DateTime.SpecifyKind(utcNow ?? DateTime.UtcNow, DateTimeKind.Utc);
            var employees = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => request.EmployeeIds.Contains(x.Id) && x.IsActive && !x.IsDelete)
                .Select(x => new { x.Id, x.WorkforceProfileId, x.FullName })
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            var profileIds = employees.Values.Select(x => x.WorkforceProfileId).Distinct().ToList();
            var activePlacements = (await _dbContext.Set<WfpOrganizationAssignment>()
                    .Where(x =>
                        profileIds.Contains(x.WorkforceProfileId) &&
                        x.IsActive &&
                        !x.IsDelete &&
                        !x.IsCancel &&
                        x.IsPrimary &&
                        x.EffectiveStartDate <= now &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveStartDate).First());

            var updatedCount = 0;
            var updatedAssignmentIds = new List<Guid>();
            var skipped = new List<CompleteWorkforcePlacementSkippedItem>();

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                foreach (var employeeId in request.EmployeeIds)
                {
                    if (!employees.TryGetValue(employeeId, out var employee))
                    {
                        skipped.Add(new CompleteWorkforcePlacementSkippedItem
                        {
                            EmployeeId = employeeId,
                            FullName = "-",
                            Reason = "Pegawai tidak ditemukan atau tidak aktif."
                        });
                        continue;
                    }

                    if (!activePlacements.TryGetValue(employee.WorkforceProfileId, out var placement))
                    {
                        skipped.Add(new CompleteWorkforcePlacementSkippedItem
                        {
                            EmployeeId = employee.Id,
                            FullName = employee.FullName,
                            Reason = "Tidak ada penempatan utama berlaku."
                        });
                        continue;
                    }

                    if (placement.HospitalSiteId.HasValue && placement.OrganizationUnitId.HasValue)
                    {
                        skipped.Add(new CompleteWorkforcePlacementSkippedItem
                        {
                            EmployeeId = employee.Id,
                            FullName = employee.FullName,
                            Reason = "Sudah lengkap; pindah unit lewat SK Mutasi."
                        });
                        continue;
                    }

                    if (placement.HospitalSiteId.HasValue && placement.HospitalSiteId.Value != request.HospitalSiteId)
                    {
                        skipped.Add(new CompleteWorkforcePlacementSkippedItem
                        {
                            EmployeeId = employee.Id,
                            FullName = employee.FullName,
                            Reason = "RS penempatan berbeda dengan RS unit."
                        });
                        continue;
                    }

                    var changed = false;
                    if (!placement.HospitalSiteId.HasValue)
                    {
                        placement.HospitalSiteId = request.HospitalSiteId;
                        changed = true;
                    }

                    if (!placement.OrganizationUnitId.HasValue)
                    {
                        placement.OrganizationUnitId = request.OrganizationUnitId;
                        changed = true;
                    }

                    if (changed)
                    {
                        placement.UpdateBy = actorUserId;
                        placement.UpdateDateTime = now;
                        updatedCount++;
                        updatedAssignmentIds.Add(placement.Id);
                    }
                }

                if (updatedCount > 0)
                {
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }

            if (_loggerService != null && updatedCount > 0)
            {
                await _loggerService.InfoAsync(
                    LogCategory,
                    "WfpOrganizationAssignment.CompleteSiteUnit",
                    "RS & unit penempatan utama dilengkapi.",
                    new
                    {
                        request.HospitalSiteId,
                        request.OrganizationUnitId,
                        UpdatedCount = updatedCount,
                        SkippedCount = skipped.Count,
                        AssignmentIds = updatedAssignmentIds
                    });
            }

            return WorkforceDataReadinessResult<CompleteWorkforcePlacementResponse>.Ok(
                new CompleteWorkforcePlacementResponse
                {
                    UpdatedCount = updatedCount,
                    Skipped = skipped
                });
        }
    }
}
