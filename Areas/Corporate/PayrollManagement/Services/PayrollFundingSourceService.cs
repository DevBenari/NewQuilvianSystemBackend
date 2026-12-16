using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Sumber Dana penggajian: daftar buatan pengguna, pemetaan per komponen penghasilan, dan rekap nilai run yang sudah disahkan
/// per sumber dana. Hanya untuk pelaporan: tidak mengubah hitungan, pembayaran, maupun jurnal.
/// </summary>
public sealed class PayrollFundingSourceService
{
    private const string LogCategory = "Corporate.PayrollManagement.FundingSource";
    private const string LockKey = "HR_PAYROLL_FUNDING_SOURCE";
    private const string Unassigned = "Belum ditentukan";
    private const int MaxPageSize = 200;

    private static readonly string[] EarningTypes = { "Earning", "Benefit" };

    private static readonly string[] ReportedRunStatuses =
    {
        PayrollRunStatuses.Approved, PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid,
        PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public PayrollFundingSourceService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // Daftar sumber dana
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollFundingSourceResponse>> GetPagedAsync(
        PayrollFundingSourceQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var sources = _dbContext.PrlFundingSources.AsNoTracking().Where(x => !x.IsDelete);
        if (query.IsActive.HasValue) sources = sources.Where(x => x.IsActive == query.IsActive.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            sources = sources.Where(x => EF.Functions.ILike(x.FundingSourceCode, term) || EF.Functions.ILike(x.FundingSourceName, term));
        }

        var total = await sources.CountAsync(cancellationToken);
        var items = await sources
            .OrderBy(x => x.FundingSourceName).ThenBy(x => x.FundingSourceCode)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(x => new PayrollFundingSourceResponse
            {
                Id = x.Id,
                FundingSourceCode = x.FundingSourceCode,
                FundingSourceName = x.FundingSourceName,
                Description = x.Description,
                IsActive = x.IsActive,
                ComponentCount = _dbContext.PrlComponentFundingSources.Count(m => !m.IsDelete && m.FundingSourceId == x.Id)
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollFundingSourceResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    public Task<PayrollFundingSourceResponse> CreateAsync(
        SavePayrollFundingSourceRequest request, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = new PrlFundingSource
            {
                Id = Guid.NewGuid(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };
            await ApplyAsync(entity, request, cancellationToken);
            _dbContext.PrlFundingSources.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _loggerService.AuditAsync(LogCategory, "PayrollFundingSource.Create", "Sumber dana dibuat.",
                new { EntityId = entity.Id, entity.FundingSourceCode, ActorUserId = actorUserId });
            return ToResponse(entity, componentCount: 0);
        }, cancellationToken);

    public Task<PayrollFundingSourceResponse> UpdateAsync(
        Guid id, SavePayrollFundingSourceRequest request, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await FindAsync(id, cancellationToken);
            await ApplyAsync(entity, request, cancellationToken);
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _loggerService.AuditAsync(LogCategory, "PayrollFundingSource.Update", "Sumber dana diubah.",
                new { EntityId = entity.Id, entity.FundingSourceCode, entity.IsActive, ActorUserId = actorUserId });
            var count = await _dbContext.PrlComponentFundingSources.CountAsync(m => !m.IsDelete && m.FundingSourceId == id, cancellationToken);
            return ToResponse(entity, count);
        }, cancellationToken);

    public Task<bool> DeleteAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await FindAsync(id, cancellationToken);
            if (await _dbContext.PrlComponentFundingSources.AnyAsync(m => !m.IsDelete && m.FundingSourceId == id, cancellationToken))
                throw new PayrollRunConflictException(
                    "Sumber dana masih dipakai komponen penghasilan. Lepas dulu dari komponennya, atau nonaktifkan sumber dananya.");

            entity.IsDelete = true;
            entity.DeleteDateTime = DateTime.UtcNow;
            entity.DeleteBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _loggerService.AuditAsync(LogCategory, "PayrollFundingSource.Delete", "Sumber dana dihapus.",
                new { EntityId = entity.Id, entity.FundingSourceCode, ActorUserId = actorUserId });
            return true;
        }, cancellationToken);

    // ------------------------------------------------------------------------------------
    // Pemetaan komponen
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollFundingComponentResponse>> GetComponentsAsync(
        PayrollFundingComponentQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var mappings = await LoadMappingsAsync(cancellationToken);

        var masters = await _dbContext.MstPayrollComponents.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && EarningTypes.Contains(x.ComponentType))
            .OrderBy(x => x.PayrollComponentName)
            .Select(x => new { x.Id, x.PayrollComponentCode, x.PayrollComponentName })
            .ToListAsync(cancellationToken);

        var rows = FundingSourceSystemComponents.All
            .Select(x =>
            {
                mappings.BySystemCode.TryGetValue(x.Code, out var source);
                return new PayrollFundingComponentResponse
                {
                    SystemComponentCode = x.Code,
                    ComponentCode = x.Code,
                    ComponentName = x.Name,
                    FundingSourceId = source?.Id,
                    FundingSourceName = source?.Name
                };
            })
            .Concat(masters.Select(x =>
            {
                mappings.ByComponentId.TryGetValue(x.Id, out var source);
                return new PayrollFundingComponentResponse
                {
                    PayrollComponentId = x.Id,
                    ComponentCode = x.PayrollComponentCode,
                    ComponentName = x.PayrollComponentName,
                    FundingSourceId = source?.Id,
                    FundingSourceName = source?.Name
                };
            }));

        if (query.UnassignedOnly) rows = rows.Where(x => x.FundingSourceId is null);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            rows = rows.Where(x => x.ComponentName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || x.ComponentCode.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var filtered = rows.ToList();
        return new PagedResult<PayrollFundingComponentResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = filtered.Count,
            TotalPage = (int)Math.Ceiling(filtered.Count / (double)pageSize),
            Items = filtered.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
        };
    }

    public Task<bool> AssignAsync(AssignPayrollFundingSourceRequest request, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var systemCode = string.IsNullOrWhiteSpace(request.SystemComponentCode) ? null : request.SystemComponentCode.Trim();
            var componentId = request.PayrollComponentId == Guid.Empty ? null : request.PayrollComponentId;
            if ((systemCode is null) == (componentId is null))
                throw new ArgumentException("Pilih tepat satu komponen penghasilan.");

            if (systemCode is not null && FundingSourceSystemComponents.All.All(x => x.Code != systemCode))
                throw new ArgumentException("Komponen sistem tidak dikenal.");
            if (componentId is not null && !await _dbContext.MstPayrollComponents.AsNoTracking()
                    .AnyAsync(x => x.Id == componentId && !x.IsDelete && EarningTypes.Contains(x.ComponentType), cancellationToken))
                throw new ArgumentException("Komponen penghasilan tidak ditemukan.");

            if (request.FundingSourceId.HasValue && !await _dbContext.PrlFundingSources.AsNoTracking()
                    .AnyAsync(x => x.Id == request.FundingSourceId.Value && !x.IsDelete && x.IsActive, cancellationToken))
                throw new ArgumentException("Sumber dana tidak ditemukan atau tidak aktif.");

            var mapping = await _dbContext.PrlComponentFundingSources.FirstOrDefaultAsync(
                x => !x.IsDelete && (componentId != null ? x.PayrollComponentId == componentId : x.SystemComponentCode == systemCode),
                cancellationToken);
            var now = DateTime.UtcNow;

            if (!request.FundingSourceId.HasValue)
            {
                if (mapping is null) return true;
                mapping.IsDelete = true;
                mapping.DeleteDateTime = now;
                mapping.DeleteBy = actorUserId;
            }
            else if (mapping is null)
            {
                _dbContext.PrlComponentFundingSources.Add(new PrlComponentFundingSource
                {
                    Id = Guid.NewGuid(),
                    FundingSourceId = request.FundingSourceId.Value,
                    PayrollComponentId = componentId,
                    SystemComponentCode = systemCode,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }
            else
            {
                mapping.FundingSourceId = request.FundingSourceId.Value;
                mapping.UpdateDateTime = now;
                mapping.UpdateBy = actorUserId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await _loggerService.AuditAsync(LogCategory, "PayrollFundingSource.Assign", "Sumber dana komponen diperbarui.",
                new { PayrollComponentId = componentId, SystemComponentCode = systemCode, request.FundingSourceId, ActorUserId = actorUserId });
            return true;
        }, cancellationToken);

    // ------------------------------------------------------------------------------------
    // Rekap per sumber dana
    // ------------------------------------------------------------------------------------

    /// <summary>Nilai komponen penghasilan run yang sudah disahkan pada satu periode (bawaan: periode sah terbaru).</summary>
    public async Task<PayrollFundingSummaryResponse> GetSummaryAsync(Guid? payrollPeriodId, CancellationToken cancellationToken)
    {
        var response = new PayrollFundingSummaryResponse();
        var approvedRuns = _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(r => !r.IsDelete && ReportedRunStatuses.Contains(r.RunStatus));

        var periodId = payrollPeriodId ?? await approvedRuns
            .OrderByDescending(r => r.PayrollPeriod!.FiscalYear).ThenByDescending(r => r.PayrollPeriod!.PeriodNumber)
            .Select(r => (Guid?)r.PayrollPeriodId)
            .FirstOrDefaultAsync(cancellationToken);
        if (!periodId.HasValue) return response;

        response.PayrollPeriodId = periodId;
        response.PeriodCode = await _dbContext.MstPayrollPeriods.AsNoTracking()
            .Where(p => p.Id == periodId.Value)
            .Select(p => p.PayrollPeriodCode)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Periode payroll tidak ditemukan.");

        var runIds = await approvedRuns.Where(r => r.PayrollPeriodId == periodId.Value).Select(r => r.Id).ToListAsync(cancellationToken);
        if (runIds.Count == 0) return response;

        var lines = await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
            .Where(c => !c.IsDelete && c.IsActive
                && runIds.Contains(c.PayrollRunEmployee!.PayrollRunId)
                && !c.PayrollRunEmployee!.IsDelete && c.PayrollRunEmployee!.IsActive
                && EarningTypes.Contains(c.ComponentTypeSnapshot))
            .Select(c => new
            {
                c.PayrollRunEmployeeId,
                c.PayrollComponentId,
                c.SourceType,
                c.SourceId,
                c.ComponentCodeSnapshot,
                c.ComponentNameSnapshot,
                c.Amount
            })
            .ToListAsync(cancellationToken);

        // Komponen master tiap baris: kolom baris bila terisi, selain itu ditelusuri dari sumber barisnya.
        List<Guid> SourceIds(string sourceType) => lines
            .Where(x => x.PayrollComponentId == null && x.SourceId != null && x.SourceType == sourceType)
            .Select(x => x.SourceId!.Value).Distinct().ToList();

        var bySource = new Dictionary<Guid, Guid?>();

        var variableIds = SourceIds(PayrollEngineComponentSources.VariableInput);
        foreach (var row in await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                     .Where(x => variableIds.Contains(x.Id))
                     .Select(x => new { x.Id, ComponentId = (Guid?)x.PayrollComponentId })
                     .ToListAsync(cancellationToken))
            bySource[row.Id] = row.ComponentId;

        var structureIds = SourceIds(PayrollEngineComponentSources.SalaryStructureAllowance);
        foreach (var row in await _dbContext.MstSalaryStructureAllowances.AsNoTracking()
                     .Where(x => structureIds.Contains(x.Id))
                     .Select(x => new { x.Id, ComponentId = x.AllowanceType!.PayrollComponentId })
                     .ToListAsync(cancellationToken))
            bySource[row.Id] = row.ComponentId;

        var allowanceIds = SourceIds(PayrollEngineComponentSources.WorkforceAllowance);
        foreach (var row in await _dbContext.PrlWorkforceAllowances.AsNoTracking()
                     .Where(x => allowanceIds.Contains(x.Id))
                     .Select(x => new { x.Id, ComponentId = x.PayrollComponentId ?? x.AllowanceType!.PayrollComponentId })
                     .ToListAsync(cancellationToken))
            bySource[row.Id] = row.ComponentId;
        // Baris dari Tarif Jabatan/Profesi memakai Id tarif sebagai SourceId.
        foreach (var row in await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
                     .Where(x => allowanceIds.Contains(x.Id))
                     .Select(x => new { x.Id, ComponentId = x.AllowanceType!.PayrollComponentId })
                     .ToListAsync(cancellationToken))
            bySource[row.Id] = row.ComponentId;

        var transportIds = SourceIds(PayrollEngineComponentSources.TransportAllowance);
        foreach (var row in await _dbContext.PrlTransportAllowances.AsNoTracking()
                     .Where(x => transportIds.Contains(x.Id))
                     .Select(x => new { x.Id, x.PayrollComponentId })
                     .ToListAsync(cancellationToken))
            bySource[row.Id] = row.PayrollComponentId;

        var mappings = await LoadMappingsAsync(cancellationToken);

        response.Items = lines
            .Select(x =>
            {
                var componentId = x.PayrollComponentId;
                if (componentId is null && x.SourceId.HasValue) bySource.TryGetValue(x.SourceId.Value, out componentId);

                FundingRef? source = null;
                if (componentId.HasValue) mappings.ByComponentId.TryGetValue(componentId.Value, out source);
                if (source is null) mappings.BySystemCode.TryGetValue(x.ComponentCodeSnapshot, out source);

                return new { Source = source, x.ComponentNameSnapshot, x.PayrollRunEmployeeId, x.Amount };
            })
            .GroupBy(x => new { SourceId = x.Source?.Id, SourceName = x.Source?.Name ?? Unassigned, x.ComponentNameSnapshot })
            .Select(g => new PayrollFundingSummaryItemResponse
            {
                FundingSourceId = g.Key.SourceId,
                FundingSourceName = g.Key.SourceName,
                ComponentName = g.Key.ComponentNameSnapshot,
                EmployeeCount = g.Select(x => x.PayrollRunEmployeeId).Distinct().Count(),
                Amount = g.Sum(x => x.Amount)
            })
            .OrderBy(x => x.FundingSourceId is null).ThenBy(x => x.FundingSourceName).ThenBy(x => x.ComponentName)
            .ToList();
        response.TotalAmount = response.Items.Sum(x => x.Amount);
        response.UnassignedAmount = response.Items.Where(x => x.FundingSourceId is null).Sum(x => x.Amount);
        return response;
    }

    // ------------------------------------------------------------------------------------
    // Pembantu
    // ------------------------------------------------------------------------------------

    private sealed record FundingRef(Guid Id, string Name);

    private sealed record Mappings(Dictionary<Guid, FundingRef> ByComponentId, Dictionary<string, FundingRef> BySystemCode);

    private async Task<Mappings> LoadMappingsAsync(CancellationToken cancellationToken)
    {
        var rows = await _dbContext.PrlComponentFundingSources.AsNoTracking()
            .Where(x => !x.IsDelete && !x.FundingSource!.IsDelete)
            .Select(x => new { x.PayrollComponentId, x.SystemComponentCode, x.FundingSourceId, x.FundingSource!.FundingSourceName })
            .ToListAsync(cancellationToken);

        return new Mappings(
            rows.Where(x => x.PayrollComponentId.HasValue)
                .GroupBy(x => x.PayrollComponentId!.Value)
                .ToDictionary(g => g.Key, g => new FundingRef(g.First().FundingSourceId, g.First().FundingSourceName)),
            rows.Where(x => x.SystemComponentCode != null)
                .GroupBy(x => x.SystemComponentCode!)
                .ToDictionary(g => g.Key, g => new FundingRef(g.First().FundingSourceId, g.First().FundingSourceName)));
    }

    private async Task<PrlFundingSource> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.PrlFundingSources.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
        ?? throw new KeyNotFoundException("Sumber dana tidak ditemukan.");

    private async Task ApplyAsync(PrlFundingSource entity, SavePayrollFundingSourceRequest request, CancellationToken cancellationToken)
    {
        var code = request.FundingSourceCode?.Trim() ?? string.Empty;
        var name = request.FundingSourceName?.Trim() ?? string.Empty;
        if (code.Length == 0) throw new ArgumentException("Kode sumber dana wajib diisi.");
        if (name.Length == 0) throw new ArgumentException("Nama sumber dana wajib diisi.");

        var lowerCode = code.ToLower();
        if (await _dbContext.PrlFundingSources.AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.Id != entity.Id && x.FundingSourceCode.ToLower() == lowerCode, cancellationToken))
            throw new PayrollRunConflictException($"Kode sumber dana {code} sudah dipakai.");

        entity.FundingSourceCode = code;
        entity.FundingSourceName = name;
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.IsActive = request.IsActive;
    }

    private static PayrollFundingSourceResponse ToResponse(PrlFundingSource entity, int componentCount) => new()
    {
        Id = entity.Id,
        FundingSourceCode = entity.FundingSourceCode,
        FundingSourceName = entity.FundingSourceName,
        Description = entity.Description,
        IsActive = entity.IsActive,
        ComponentCount = componentCount
    };
}
