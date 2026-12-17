using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Tarif Tunjangan Jabatan dan Tunjangan Profesi: nominal tetap per jabatan/profesi dengan tanggal mulai berlaku.
///
/// Aturan yang dijaga Backend:
/// - jenis tunjangan harus sah ditetapkan per pegawai, bermetode Fixed, dan tidak memerlukan persetujuan per penetapan (tarif dibayar
///   otomatis, jadi tidak boleh menjadi jalan melewati persetujuan);
/// - satu jenis tunjangan hanya dipakai untuk jabatan atau untuk profesi, tidak keduanya, supaya tidak ada dua tarif jenis yang sama
///   pada satu pegawai;
/// - nominal &gt; 0 dan tidak melebihi batas maksimum jenis tunjangan; tanggal dalam masa berlaku jenis tunjangan;
/// - satu tanggal mulai per jenis dan sasaran; tanggal mulai yang lebih baru menggantikan tarif lama;
/// - tarif yang sudah menjadi komponen payroll run tidak boleh diubah nominal, sasaran, jenis, atau tanggal mulainya, dan tidak dihapus.
/// </summary>
public sealed class PayrollAllowanceRateService
{
    private const string LogCategory = "Corporate.PayrollManagement.AllowanceRate";
    private const string LockKey = "HR_PAYROLL_ALLOWANCE_RATE";
    private const string FixedMethod = "Fixed";
    private const int MaxPageSize = 100;

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public PayrollAllowanceRateService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // Baca
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollAllowanceRateResponse>> GetPagedAsync(
        PayrollAllowanceRateQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var targetType = RequireTargetType(query.TargetType);
        var rows = await LoadRatesAsync(targetType, cancellationToken);
        var names = await TargetNamesAsync(targetType, cancellationToken);
        var usedIds = await UsedRateIdsAsync(rows.Select(x => x.Id).ToList(), cancellationToken);
        var today = PayrollDateNormalizer.ToUtcDate(DateTime.UtcNow);

        var responses = rows.Select(rate => ToResponse(rate, names, rows, usedIds, today, includeAmounts));
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            responses = responses.Where(x => x.TargetName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || x.AllowanceTypeName.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var filtered = responses
            .OrderBy(x => x.TargetName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.AllowanceTypeName, StringComparer.OrdinalIgnoreCase)
            .ThenByDescending(x => x.EffectiveStartDate)
            .ToList();
        return Page(filtered, query.PageNumber, query.PageSize);
    }

    /// <summary>
    /// Seluruh Jenis Tunjangan aktif pada master. Yang tidak sah untuk tarif tetap tampil dengan alasannya, sehingga petugas tahu apa
    /// yang harus dibetulkan di master. Penyimpanan tetap divalidasi ulang dengan aturan yang sama.
    /// </summary>
    public async Task<List<PayrollAllowanceRateOptionResponse>> GetTypeOptionsAsync(
        string targetType, bool includeAmounts, CancellationToken cancellationToken)
    {
        var target = RequireTargetType(targetType);
        var master = _dbContext.MstAllowanceTypes.AsNoTracking().Where(x => !x.IsDelete && x.IsActive);
        var eligible = (await WorkforceAllowanceEligibilityRules.ApplyEligibleForWorkforceAssignmentFilter(master, _dbContext)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken)).ToHashSet();
        var takenByOther = (await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .Where(x => !x.IsDelete && x.TargetType != target)
            .Select(x => x.AllowanceTypeId)
            .Distinct()
            .ToListAsync(cancellationToken)).ToHashSet();
        var types = await master
            .OrderBy(x => x.AllowanceTypeName)
            .Select(x => new
            {
                x.Id,
                x.AllowanceTypeCode,
                x.AllowanceTypeName,
                x.AllowanceCategory,
                x.CalculationMethod,
                x.IsRecurring,
                x.RequiresApproval,
                x.MaximumAmount,
                PayrollComponentName = x.PayrollComponent != null ? x.PayrollComponent.PayrollComponentName : null
            })
            .ToListAsync(cancellationToken);
        var otherLabel = target == AllowanceRateTargetTypes.Position ? "profesi" : "jabatan";

        return types
            .Select(x =>
            {
                var reason =
                    !string.Equals(x.CalculationMethod, FixedMethod, StringComparison.OrdinalIgnoreCase) ? "metode hitung bukan nominal tetap"
                    : x.RequiresApproval ? "memerlukan persetujuan per pegawai"
                    : !x.IsRecurring ? "opsi Berulang nonaktif"
                    : WorkforceAllowanceEligibilityRules.IsPolicyCategory(x.AllowanceCategory) ? "dihitung dari kebijakan (kategori)"
                    : WorkforceAllowanceEligibilityRules.LooksLikeTransport(x.AllowanceTypeName)
                        || WorkforceAllowanceEligibilityRules.LooksLikeTransport(x.PayrollComponentName) ? "uang transport, pakai kategori Transportasi"
                    : !eligible.Contains(x.Id) ? "terhubung ke kebijakan atau komponen payroll nonaktif"
                    : target == AllowanceRateTargetTypes.Profession && !WorkforceAllowanceEligibilityRules.IsProfessionCategory(x.AllowanceCategory)
                        ? "kategori bukan Profesi (ubah di Master Jenis Tunjangan)"
                    : target == AllowanceRateTargetTypes.Position && !WorkforceAllowanceEligibilityRules.IsPositionCategory(x.AllowanceCategory)
                        ? "kategori bukan Jabatan (ubah di Master Jenis Tunjangan)"
                    : takenByOther.Contains(x.Id) ? $"sudah dipakai tarif {otherLabel}"
                    : null;
                return new PayrollAllowanceRateOptionResponse
                {
                    Id = x.Id,
                    Code = x.AllowanceTypeCode,
                    Name = x.AllowanceTypeName,
                    IsSelectable = reason == null,
                    UnselectableReason = reason,
                    Category = x.AllowanceCategory,
                    MaximumAmount = includeAmounts ? x.MaximumAmount : null
                };
            })
            .OrderByDescending(x => x.IsSelectable)
            .ToList();
    }

    public async Task<List<PayrollAllowanceRateOptionResponse>> GetTargetOptionsAsync(string targetType, CancellationToken cancellationToken)
    {
        if (RequireTargetType(targetType) == AllowanceRateTargetTypes.Position)
            return await _dbContext.MstPositions.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive)
                .OrderBy(x => x.PositionName)
                .Select(x => new PayrollAllowanceRateOptionResponse
                {
                    Id = x.Id,
                    Code = x.PositionCode,
                    Name = x.Department != null ? x.PositionName + " - " + x.Department.DepartmentName : x.PositionName
                })
                .ToListAsync(cancellationToken);

        return await _dbContext.MstProfessions.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive)
            .OrderBy(x => x.ProfessionName)
            .Select(x => new PayrollAllowanceRateOptionResponse { Id = x.Id, Code = x.ProfessionCode, Name = x.ProfessionName })
            .ToListAsync(cancellationToken);
    }

    public async Task<PayrollAllowanceRateResponse> GetAsync(Guid id, bool includeAmounts, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Tarif tunjangan tidak ditemukan.");
        var rows = await LoadRatesAsync(entity.TargetType, cancellationToken);
        var names = await TargetNamesAsync(entity.TargetType, cancellationToken);
        var usedIds = await UsedRateIdsAsync(new[] { id }, cancellationToken);
        return ToResponse(rows.First(x => x.Id == id), names, rows, usedIds,
            PayrollDateNormalizer.ToUtcDate(DateTime.UtcNow), includeAmounts);
    }

    public async Task<PagedResult<PayrollAllowanceRateRecipientResponse>> GetRecipientsAsync(
        Guid id, PayrollAllowanceRateRecipientQuery query, CancellationToken cancellationToken)
    {
        var rate = await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Tarif tunjangan tidak ditemukan.");

        // Tanggal acuan: hari ini, atau tanggal mulai bila tarifnya belum berlaku.
        var today = PayrollDateNormalizer.ToUtcDate(DateTime.UtcNow);
        var start = PayrollDateNormalizer.ToUtcDate(rate.EffectiveStartDate);
        var asOf = start > today ? start : today;

        var candidateIds = await CandidateWorkforceIdsAsync(rate, cancellationToken);
        var activeIds = await _dbContext.MstWorkforceProfiles.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && candidateIds.Contains(x.Id))
            .Select(x => new { x.Id, x.DisplayName })
            .ToListAsync(cancellationToken);
        var ids = activeIds.Select(x => x.Id).ToList();
        var projected = await PayrollAllowanceRateProjector.ProjectAsync(_dbContext, ids, asOf, asOf, cancellationToken);
        var holderIds = projected.Where(x => x.Value.Any(a => a.Id == rate.Id)).Select(x => x.Key).ToList();

        var explicitIds = (await _dbContext.PrlWorkforceAllowances.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && x.AllowanceStatus == WorkforceAllowanceStatuses.Approved
                    && x.AllowanceTypeId == rate.AllowanceTypeId && holderIds.Contains(x.WorkforceProfileId)
                    && x.EffectiveStartDate <= asOf && (x.EffectiveEndDate == null || x.EffectiveEndDate >= asOf))
                .Select(x => x.WorkforceProfileId)
                .ToListAsync(cancellationToken))
            .ToHashSet();
        var structureIds = (await _dbContext.WfpSalaryAssignments.AsNoTracking()
                .Where(a => !a.IsDelete && a.IsActive && holderIds.Contains(a.WorkforceProfileId)
                    && a.EffectiveStartDate <= asOf && (a.EffectiveEndDate == null || a.EffectiveEndDate >= asOf)
                    && _dbContext.MstSalaryStructureAllowances.Any(s => !s.IsDelete && s.IsActive
                        && s.SalaryStructureId == a.SalaryStructureId && s.AllowanceTypeId == rate.AllowanceTypeId))
                .Select(a => a.WorkforceProfileId)
                .ToListAsync(cancellationToken))
            .ToHashSet();
        var numbers = (await _dbContext.MstEmployees.AsNoTracking()
                .Where(x => !x.IsDelete && holderIds.Contains(x.WorkforceProfileId))
                .Select(x => new { x.WorkforceProfileId, x.EmployeeNumber })
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.WorkforceProfileId)
            .ToDictionary(g => g.Key, g => g.First().EmployeeNumber);

        var holders = holderIds.ToHashSet();
        var rows = activeIds.Where(x => holders.Contains(x.Id)).Select(x =>
        {
            var reason = structureIds.Contains(x.Id) ? "Jenis tunjangan ini sudah dibayar dari Struktur Gaji."
                : explicitIds.Contains(x.Id) ? "Punya penetapan khusus pegawai untuk jenis tunjangan ini."
                : null;
            return new PayrollAllowanceRateRecipientResponse
            {
                WorkforceProfileId = x.Id,
                EmployeeNumber = numbers.TryGetValue(x.Id, out var number) ? number : null,
                EmployeeName = x.DisplayName,
                WillBePaid = reason is null,
                ExclusionReason = reason
            };
        });
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            rows = rows.Where(x => x.EmployeeName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (x.EmployeeNumber ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        return Page(rows.OrderBy(x => x.EmployeeName, StringComparer.OrdinalIgnoreCase).ToList(), query.PageNumber, query.PageSize);
    }

    // ------------------------------------------------------------------------------------
    // Tulis
    // ------------------------------------------------------------------------------------

    public Task<PayrollAllowanceRateResponse> CreateAsync(
        SavePayrollAllowanceRateRequest request, Guid actorUserId, bool includeAmounts, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = new PrlAllowanceTargetRate
            {
                Id = Guid.NewGuid(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };
            await ApplyAsync(entity, request, cancellationToken);
            _dbContext.PrlAllowanceTargetRates.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("PayrollAllowanceRate.Create", "Tarif tunjangan dibuat.", entity, actorUserId);
            return await GetAsync(entity.Id, includeAmounts, cancellationToken);
        }, cancellationToken);

    public Task<PayrollAllowanceRateResponse> UpdateAsync(
        Guid id, SavePayrollAllowanceRateRequest request, Guid actorUserId, bool includeAmounts, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await FindAsync(id, cancellationToken);
            if ((await UsedRateIdsAsync(new[] { id }, cancellationToken)).Contains(id))
            {
                var targetId = entity.PositionId ?? entity.ProfessionId;
                if (request.AllowanceTypeId != entity.AllowanceTypeId || request.TargetId != targetId
                    || !string.Equals(request.TargetType, entity.TargetType, StringComparison.OrdinalIgnoreCase)
                    || Math.Round(request.Amount, 2) != entity.Amount
                    || PayrollDateNormalizer.ToUtcDate(request.EffectiveStartDate) != PayrollDateNormalizer.ToUtcDate(entity.EffectiveStartDate))
                    throw new PayrollRunConflictException(
                        "Tarif ini sudah dipakai payroll run. Hanya tanggal akhir, catatan, dan status aktif yang bisa diubah; "
                        + "untuk perubahan nominal buat tarif baru dengan tanggal mulai yang lebih baru.");
            }

            await ApplyAsync(entity, request, cancellationToken);
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("PayrollAllowanceRate.Update", "Tarif tunjangan diubah.", entity, actorUserId);
            return await GetAsync(entity.Id, includeAmounts, cancellationToken);
        }, cancellationToken);

    public Task<bool> DeleteAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await FindAsync(id, cancellationToken);
            if ((await UsedRateIdsAsync(new[] { id }, cancellationToken)).Contains(id))
                throw new PayrollRunConflictException("Tarif ini sudah dipakai payroll run sehingga tidak bisa dihapus. Isi tanggal akhir berlakunya.");

            entity.IsDelete = true;
            entity.DeleteDateTime = DateTime.UtcNow;
            entity.DeleteBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("PayrollAllowanceRate.Delete", "Tarif tunjangan dihapus.", entity, actorUserId);
            return true;
        }, cancellationToken);

    // ------------------------------------------------------------------------------------
    // Pembantu
    // ------------------------------------------------------------------------------------

    private async Task ApplyAsync(PrlAllowanceTargetRate entity, SavePayrollAllowanceRateRequest request, CancellationToken cancellationToken)
    {
        var targetType = RequireTargetType(request.TargetType);
        var isPosition = targetType == AllowanceRateTargetTypes.Position;

        var type = await WorkforceAllowanceEligibilityRules.ApplyEligibleForWorkforceAssignmentFilter(
                _dbContext.MstAllowanceTypes.AsNoTracking(), _dbContext)
            .FirstOrDefaultAsync(x => x.Id == request.AllowanceTypeId, cancellationToken)
            ?? throw new ArgumentException("Jenis tunjangan tidak ditemukan, tidak aktif, atau tidak boleh ditetapkan sebagai tunjangan tetap.");
        if (!string.Equals(type.CalculationMethod, FixedMethod, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Tarif jabatan dan profesi memakai nominal tetap. Pilih jenis tunjangan bermetode nominal tetap.");
        if (type.RequiresApproval)
            throw new ArgumentException(
                $"Jenis tunjangan {type.AllowanceTypeName} memerlukan persetujuan per pegawai, sehingga tidak bisa dibayar otomatis dari tarif.");

        var targetExists = isPosition
            ? await _dbContext.MstPositions.AsNoTracking().AnyAsync(x => x.Id == request.TargetId && !x.IsDelete && x.IsActive, cancellationToken)
            : await _dbContext.MstProfessions.AsNoTracking().AnyAsync(x => x.Id == request.TargetId && !x.IsDelete && x.IsActive, cancellationToken);
        if (!targetExists) throw new ArgumentException(isPosition ? "Jabatan tidak ditemukan atau tidak aktif." : "Profesi tidak ditemukan atau tidak aktif.");

        if (await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.Id != entity.Id && x.AllowanceTypeId == type.Id && x.TargetType != targetType, cancellationToken))
            throw new PayrollRunConflictException(
                $"Jenis tunjangan {type.AllowanceTypeName} sudah dipakai untuk tarif {(isPosition ? "profesi" : "jabatan")}. Pakai jenis tunjangan lain.");

        // Kategori Profesi menjadi penanda stabil jenis yang nominalnya hanya dari mapping profesi. Jenis yang sudah dipakai tarif lama
        // tidak diperiksa ulang selama jenisnya tidak diganti, supaya tarif lama tetap bisa diakhiri atau dinonaktifkan.
        if (entity.AllowanceTypeId != type.Id)
        {
            var isProfessionType = WorkforceAllowanceEligibilityRules.IsProfessionCategory(type.AllowanceCategory);
            var isPositionType = WorkforceAllowanceEligibilityRules.IsPositionCategory(type.AllowanceCategory);
            if (!isPosition && !isProfessionType)
                throw new ArgumentException(
                    $"Tarif profesi hanya untuk jenis tunjangan berkategori Profesi. Ubah Kategori Tunjangan {type.AllowanceTypeName} menjadi Profesi di Master Jenis Tunjangan.");
            if (isPosition && !isPositionType)
                throw new ArgumentException(
                    $"Tarif jabatan hanya untuk jenis tunjangan berkategori Jabatan. Ubah Kategori Tunjangan {type.AllowanceTypeName} menjadi Jabatan di Master Jenis Tunjangan.");
        }

        var amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        if (amount <= 0m) throw new ArgumentException("Nominal tunjangan harus lebih dari nol.");
        if (type.MaximumAmount.HasValue && type.MaximumAmount.Value > 0m && amount > type.MaximumAmount.Value)
            throw new ArgumentException($"Nominal melebihi batas maksimum jenis tunjangan {type.AllowanceTypeName}.");

        var start = PayrollDateNormalizer.ToUtcDate(request.EffectiveStartDate);
        var end = PayrollDateNormalizer.ToUtcDate(request.EffectiveEndDate);
        if (end.HasValue && end.Value < start) throw new ArgumentException("Tanggal akhir berlaku tidak boleh lebih awal dari tanggal mulai.");
        if (type.EffectiveStartDate.HasValue && start < PayrollDateNormalizer.ToUtcDate(type.EffectiveStartDate.Value))
            throw new ArgumentException($"Tanggal mulai lebih awal dari masa berlaku jenis tunjangan (mulai {type.EffectiveStartDate.Value:dd MMM yyyy}).");
        if (type.EffectiveEndDate.HasValue)
        {
            var masterEnd = PayrollDateNormalizer.ToUtcDate(type.EffectiveEndDate.Value);
            if (start > masterEnd || !end.HasValue || end.Value > masterEnd)
                throw new ArgumentException($"Masa berlaku jenis tunjangan berakhir pada {masterEnd:dd MMM yyyy}. Isi tanggal dalam masa itu.");
        }

        var sameStart = await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .AnyAsync(x => !x.IsDelete && x.Id != entity.Id && x.AllowanceTypeId == type.Id && x.EffectiveStartDate == start
                && (isPosition ? x.PositionId == request.TargetId : x.ProfessionId == request.TargetId), cancellationToken);
        if (sameStart)
            throw new PayrollRunConflictException("Sudah ada tarif jenis ini untuk sasaran dan tanggal mulai yang sama. Ubah tarif yang ada.");

        entity.AllowanceTypeId = type.Id;
        entity.TargetType = targetType;
        entity.PositionId = isPosition ? request.TargetId : null;
        entity.ProfessionId = isPosition ? null : request.TargetId;
        entity.Amount = amount;
        entity.CurrencyCode = type.CurrencyCode;
        entity.EffectiveStartDate = start;
        entity.EffectiveEndDate = end;
        entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        entity.IsActive = request.IsActive;
    }

    private async Task<List<Guid>> CandidateWorkforceIdsAsync(PrlAllowanceTargetRate rate, CancellationToken cancellationToken)
    {
        if (rate.TargetType == AllowanceRateTargetTypes.Position)
        {
            var fromPosition = await _dbContext.WfpPositionAssignments.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsPrimary && x.PositionId == rate.PositionId)
                .Select(x => x.WorkforceProfileId)
                .ToListAsync(cancellationToken);
            var fromOrganization = await _dbContext.WfpOrganizationAssignments.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsPrimary && x.PositionId == rate.PositionId)
                .Select(x => x.WorkforceProfileId)
                .ToListAsync(cancellationToken);
            return fromPosition.Concat(fromOrganization).Distinct().ToList();
        }

        var employees = await _dbContext.MstEmployees.AsNoTracking()
            .Where(x => !x.IsDelete && x.ProfessionId == rate.ProfessionId)
            .Select(x => x.WorkforceProfileId)
            .ToListAsync(cancellationToken);
        var doctors = await _dbContext.MstDoctors.AsNoTracking()
            .Where(x => !x.IsDelete && x.ProfessionId == rate.ProfessionId)
            .Select(x => x.WorkforceProfileId)
            .ToListAsync(cancellationToken);
        return employees.Concat(doctors).Distinct().ToList();
    }

    private async Task<List<PrlAllowanceTargetRate>> LoadRatesAsync(string targetType, CancellationToken cancellationToken) =>
        await _dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .Include(x => x.AllowanceType)
            .Where(x => !x.IsDelete && x.TargetType == targetType)
            .ToListAsync(cancellationToken);

    private async Task<Dictionary<Guid, string>> TargetNamesAsync(string targetType, CancellationToken cancellationToken) =>
        targetType == AllowanceRateTargetTypes.Position
            ? await _dbContext.MstPositions.AsNoTracking()
                .Where(x => _dbContext.PrlAllowanceTargetRates.Any(r => r.PositionId == x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.PositionName, cancellationToken)
            : await _dbContext.MstProfessions.AsNoTracking()
                .Where(x => _dbContext.PrlAllowanceTargetRates.Any(r => r.ProfessionId == x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.ProfessionName, cancellationToken);

    private async Task<HashSet<Guid>> UsedRateIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0) return new HashSet<Guid>();
        return (await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
                .Where(c => !c.IsDelete && c.SourceType == PayrollEngineComponentSources.WorkforceAllowance
                    && c.SourceId != null && ids.Contains(c.SourceId.Value))
                .Select(c => c.SourceId!.Value)
                .Distinct()
                .ToListAsync(cancellationToken))
            .ToHashSet();
    }

    private static PayrollAllowanceRateResponse ToResponse(
        PrlAllowanceTargetRate rate, IReadOnlyDictionary<Guid, string> names, IReadOnlyCollection<PrlAllowanceTargetRate> all,
        ISet<Guid> usedIds, DateTime today, bool includeAmounts)
    {
        var targetId = rate.PositionId ?? rate.ProfessionId ?? Guid.Empty;
        var replacedToday = all.Any(x => x.Id != rate.Id && x.IsActive && x.AllowanceTypeId == rate.AllowanceTypeId
            && (x.PositionId ?? x.ProfessionId) == targetId
            && x.EffectiveStartDate.Date > rate.EffectiveStartDate.Date && x.EffectiveStartDate.Date <= today.Date);
        var status = !rate.IsActive ? "Inactive"
            : rate.EffectiveStartDate.Date > today.Date ? "Scheduled"
            : replacedToday ? "Replaced"
            : rate.EffectiveEndDate.HasValue && rate.EffectiveEndDate.Value.Date < today.Date ? "Ended"
            : "Active";

        return new PayrollAllowanceRateResponse
        {
            Id = rate.Id,
            AllowanceTypeId = rate.AllowanceTypeId,
            AllowanceTypeName = rate.AllowanceType?.AllowanceTypeName ?? string.Empty,
            TargetType = rate.TargetType,
            TargetId = targetId,
            TargetName = names.TryGetValue(targetId, out var name) ? name : "(tidak ditemukan)",
            Amount = includeAmounts ? rate.Amount : null,
            CurrencyCode = rate.CurrencyCode,
            EffectiveStartDate = rate.EffectiveStartDate,
            EffectiveEndDate = rate.EffectiveEndDate,
            Notes = rate.Notes,
            IsActive = rate.IsActive,
            Status = status,
            UsedInPayroll = usedIds.Contains(rate.Id)
        };
    }

    private async Task<PrlAllowanceTargetRate> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.PrlAllowanceTargetRates.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
        ?? throw new KeyNotFoundException("Tarif tunjangan tidak ditemukan.");

    private static string RequireTargetType(string? value) =>
        AllowanceRateTargetTypes.All.FirstOrDefault(x => string.Equals(x, value?.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException("Jenis sasaran harus Position atau Profession.");

    private static PagedResult<T> Page<T>(IReadOnlyList<T> items, int pageNumber, int pageSize)
    {
        var number = Math.Max(1, pageNumber);
        var size = Math.Clamp(pageSize, 1, MaxPageSize);
        return new PagedResult<T>
        {
            PageNumber = number,
            PageSize = size,
            TotalData = items.Count,
            TotalPage = (int)Math.Ceiling(items.Count / (double)size),
            Items = items.Skip((number - 1) * size).Take(size).ToList()
        };
    }

    private Task AuditAsync(string action, string message, PrlAllowanceTargetRate entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, message,
            new { EntityId = entity.Id, entity.AllowanceTypeId, entity.TargetType, entity.PositionId, entity.ProfessionId, entity.EffectiveStartDate, entity.EffectiveEndDate, entity.IsActive, ActorUserId = actorUserId });
}
