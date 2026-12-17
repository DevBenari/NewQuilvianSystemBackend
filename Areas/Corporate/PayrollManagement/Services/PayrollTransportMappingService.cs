using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Mapping Tunjangan Transportasi: pengelolaan Kebijakan Tunjangan umum (<see cref="PrlAllowancePolicy"/>) berjenis Transportasi beserta
/// tarif per Grade Gaji (<see cref="PrlAllowancePolicyGradeRate"/>). Tidak ada tabel atau mekanisme tarif baru: tabel yang sama dibaca
/// jalur Tambah Tunjangan (PayrollWorkforceAllowanceService.Policy) dan dibayar mesin hitung hanya setelah ada penetapan pegawai.
///
/// Batas yang sengaja dijaga:
/// - mapping BUKAN pembayaran: tidak ada pegawai yang dibayar sebelum penetapan (Tambah Tunjangan) dibuat dan disetujui;
/// - hanya nominal tetap bulanan (FixedAmount). Per kehadiran, per hari, dan reimbursement belum dihitung mesin hitung, sehingga tidak
///   dapat dibuat di sini; kebijakan lama bermetode itu hanya ditampilkan (read-only) lewat <see cref="GetLegacyPoliciesAsync"/>;
/// - tarif yang sudah dirujuk penetapan pegawai terkunci (nominal, grade, tanggal mulai); perubahan nominal = tarif baru bertanggal
///   mulai lebih baru. Penetapan menyimpan snapshot nominal, jadi payroll historis tidak berubah;
/// - dua tarif aktif untuk jenis, cakupan (legal entity, fasilitas), dan Grade Gaji yang sama tidak boleh beririsan masa berlakunya.
/// </summary>
public sealed class PayrollTransportMappingService
{
    private const string LogCategory = "Corporate.PayrollManagement.TransportMapping";
    private const string LockKey = "HR_PAYROLL_TRANSPORT_MAPPING";
    private const string CodePrefix = "TRM-";
    private const int MaxPageSize = 100;
    private const string TypeFixedMethod = "Fixed";
    private const string LegacyFixedMonthly = "FixedMonthly";

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public PayrollTransportMappingService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // Baca
    // ------------------------------------------------------------------------------------

    private IQueryable<PrlAllowancePolicy> TransportPolicies() =>
        _dbContext.PrlAllowancePolicies.AsNoTracking()
            .Include(x => x.AllowanceType).ThenInclude(t => t!.PayrollComponent)
            .Include(x => x.LegalEntity)
            .Include(x => x.HospitalSite)
            .Include(x => x.GradeRates.Where(r => !r.IsDelete)).ThenInclude(r => r.SalaryGrade)
            .Where(x => !x.IsDelete && x.AllowanceType != null && x.AllowanceType.AllowanceCategory != null
                && x.AllowanceType.AllowanceCategory.ToLower() == "transport");

    public async Task<PagedResult<PayrollTransportMappingResponse>> GetPagedAsync(
        PayrollTransportMappingQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var source = TransportPolicies();
        if (query.IsActive.HasValue) source = source.Where(x => x.IsActive == query.IsActive.Value);
        if (query.SalaryGradeId.HasValue && query.SalaryGradeId.Value != Guid.Empty)
        {
            var gradeId = query.SalaryGradeId.Value;
            source = source.Where(x => x.GradeRates.Any(r => !r.IsDelete && r.SalaryGradeId == gradeId));
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim().ToLower();
            source = source.Where(x => x.PolicyCode.ToLower().Contains(keyword) || x.PolicyName.ToLower().Contains(keyword)
                || (x.AllowanceType != null && x.AllowanceType.AllowanceTypeName.ToLower().Contains(keyword)));
        }

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var total = await source.CountAsync(cancellationToken);
        var rows = await source.OrderBy(x => x.PolicyName).ThenBy(x => x.PolicyCode)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var items = await ToResponsesAsync(rows, includeAmounts, cancellationToken);
        return new PagedResult<PayrollTransportMappingResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    public async Task<PayrollTransportMappingResponse> GetAsync(Guid id, bool includeAmounts, CancellationToken cancellationToken)
    {
        var row = await TransportPolicies().AsSplitQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Mapping tunjangan transportasi tidak ditemukan.");
        return (await ToResponsesAsync(new List<PrlAllowancePolicy> { row }, includeAmounts, cancellationToken))[0];
    }

    public async Task<PayrollTransportMappingOptionsResponse> GetOptionsAsync(bool includeAmounts, CancellationToken cancellationToken)
    {
        var types = await _dbContext.MstAllowanceTypes.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && x.AllowanceCategory != null && x.AllowanceCategory.ToLower() == "transport")
            .OrderBy(x => x.AllowanceTypeName)
            .Select(x => new
            {
                x.Id,
                x.AllowanceTypeCode,
                x.AllowanceTypeName,
                x.CalculationMethod,
                x.AllowanceCategory,
                x.IsRecurring,
                x.MaximumAmount,
                InvalidComponent = x.PayrollComponentId != null
                    && (x.PayrollComponent == null || !x.PayrollComponent.IsActive || x.PayrollComponent.IsDelete)
            })
            .ToListAsync(cancellationToken);

        var response = new PayrollTransportMappingOptionsResponse();
        foreach (var x in types)
        {
            var reason = TypeBlockReason(x.AllowanceCategory, x.CalculationMethod, x.IsRecurring, x.InvalidComponent);
            response.Types.Add(new PayrollTransportMappingTypeOptionResponse
            {
                Id = x.Id,
                Code = x.AllowanceTypeCode,
                Name = x.AllowanceTypeName,
                IsSelectable = reason is null,
                UnselectableReason = reason,
                MaximumAmount = includeAmounts ? x.MaximumAmount : null
            });
        }

        response.SalaryGrades = await _dbContext.MstSalaryGrades.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive).OrderBy(x => x.SalaryGradeName)
            .Select(x => new PayrollTransportMappingOptionResponse { Id = x.Id, Code = x.SalaryGradeCode, Name = x.SalaryGradeName })
            .ToListAsync(cancellationToken);
        response.LegalEntities = await _dbContext.MstLegalEntities.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive).OrderBy(x => x.LegalEntityName)
            .Select(x => new PayrollTransportMappingOptionResponse { Id = x.Id, Code = x.LegalEntityCode, Name = x.LegalEntityName })
            .ToListAsync(cancellationToken);
        response.HospitalSites = await _dbContext.MstHospitalSites.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive).OrderBy(x => x.SiteName)
            .Select(x => new PayrollTransportMappingOptionResponse { Id = x.Id, Code = x.SiteCode, Name = x.SiteName })
            .ToListAsync(cancellationToken);
        return response;
    }

    public async Task<PagedResult<PayrollTransportMappingAssignmentResponse>> GetAssignmentsAsync(
        Guid id, PayrollTransportMappingAssignmentQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        if (!await TransportPolicies().AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException("Mapping tunjangan transportasi tidak ditemukan.");

        var rows = await _dbContext.PrlWorkforceAllowances.AsNoTracking()
            .Where(x => !x.IsDelete && x.AllowancePolicyId == id)
            .Select(x => new
            {
                x.Id,
                x.WorkforceProfileId,
                Name = x.WorkforceProfile != null ? x.WorkforceProfile.DisplayName : null,
                GradeName = x.SalaryGrade != null ? x.SalaryGrade.SalaryGradeName : null,
                x.AllowanceStatus,
                x.Amount,
                x.EffectiveStartDate,
                x.EffectiveEndDate
            })
            .ToListAsync(cancellationToken);

        var workforceIds = rows.Select(x => x.WorkforceProfileId).Distinct().ToList();
        var numbers = (await _dbContext.MstEmployees.AsNoTracking()
                .Where(x => !x.IsDelete && workforceIds.Contains(x.WorkforceProfileId))
                .Select(x => new { x.WorkforceProfileId, x.EmployeeNumber })
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.WorkforceProfileId)
            .ToDictionary(g => g.Key, g => g.First().EmployeeNumber);

        var items = rows.Select(x => new PayrollTransportMappingAssignmentResponse
        {
            Id = x.Id,
            WorkforceProfileId = x.WorkforceProfileId,
            EmployeeNumber = numbers.TryGetValue(x.WorkforceProfileId, out var number) ? number : null,
            EmployeeName = x.Name ?? string.Empty,
            SalaryGradeName = x.GradeName,
            AllowanceStatus = x.AllowanceStatus,
            Amount = includeAmounts ? x.Amount : null,
            EffectiveStartDate = x.EffectiveStartDate,
            EffectiveEndDate = x.EffectiveEndDate
        });
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            items = items.Where(x => x.EmployeeName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (x.EmployeeNumber ?? string.Empty).Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var list = items.OrderBy(x => x.EmployeeName, StringComparer.OrdinalIgnoreCase).ToList();
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        return new PagedResult<PayrollTransportMappingAssignmentResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = list.Count,
            TotalPage = (int)Math.Ceiling(list.Count / (double)pageSize),
            Items = list.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
        };
    }

    /// <summary>
    /// Kebijakan Transportasi lama, hanya baca. Tidak pernah dihitung sebagai mapping aktif; menjelaskan apakah dibayar mesin hitung
    /// dan langkah yang masih diperlukan. Tidak ada data yang diubah atau dihapus.
    /// </summary>
    public async Task<PagedResult<PayrollTransportLegacyPolicyResponse>> GetLegacyPoliciesAsync(
        PayrollTransportMappingQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var source = _dbContext.PrlTransportAllowancePolicies.AsNoTracking()
            .Include(x => x.SalaryGrade).Include(x => x.SalaryStructure).Include(x => x.TransportAllowances)
            .Where(x => !x.IsDelete);
        if (query.IsActive.HasValue) source = source.Where(x => x.IsActive == query.IsActive.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim().ToLower();
            source = source.Where(x => x.PolicyCode.ToLower().Contains(keyword) || x.PolicyName.ToLower().Contains(keyword));
        }

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var total = await source.CountAsync(cancellationToken);
        var rows = await source.OrderBy(x => x.PolicyName).Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .ToListAsync(cancellationToken);

        var migratedCodes = (await _dbContext.PrlAllowancePolicies.AsNoTracking()
                .Where(x => !x.IsDelete && x.PolicyCode.StartsWith("MIG-")).Select(x => x.PolicyCode).ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.Ordinal);

        var items = rows.Select(x =>
        {
            var paid = string.Equals(x.CalculationMethod, LegacyFixedMonthly, StringComparison.OrdinalIgnoreCase) && x.IsIncludedInPayroll;
            var migrated = migratedCodes.Contains(PayrollWorkforceAllowanceService.MigratedPolicyCode(x.PolicyCode));
            string guidance;
            if (!string.Equals(x.CalculationMethod, LegacyFixedMonthly, StringComparison.OrdinalIgnoreCase))
                guidance = $"Metode {x.CalculationMethod} belum dihitung mesin payroll, jadi tidak dapat dibuat sebagai mapping dan tidak dibayar. "
                    + "Mengaktifkannya memerlukan keputusan bisnis dan integrasi (kehadiran/pengajuan) lebih dulu.";
            else if (!x.IsIncludedInPayroll)
                guidance = "Kebijakan ini tidak ikut payroll, sehingga tidak dibayar.";
            else if (migrated)
                guidance = "Sudah ada mapping hasil pemindahan (kode MIG-). Penetapan baru memakai mapping tersebut.";
            else
                guidance = "Dibayar mesin payroll lewat penetapan transportasi lama. Penetapan baru dibuat dari mapping umum; "
                    + "buat mapping setara bila kebijakan ini akan dipensiunkan. Data lama tidak dihapus.";

            return new PayrollTransportLegacyPolicyResponse
            {
                Id = x.Id,
                PolicyCode = x.PolicyCode,
                PolicyName = x.PolicyName,
                CalculationMethod = x.CalculationMethod,
                SalaryGradeName = x.SalaryGrade?.SalaryGradeName,
                SalaryStructureName = x.SalaryStructure?.SalaryStructureName,
                FixedMonthlyAmount = includeAmounts ? x.FixedMonthlyAmount : null,
                PerAttendanceAmount = includeAmounts ? x.PerAttendanceAmount : null,
                DailyLimitAmount = includeAmounts ? x.DailyLimitAmount : null,
                MonthlyLimitAmount = includeAmounts ? x.MonthlyLimitAmount : null,
                EffectiveStartDate = x.EffectiveStartDate,
                EffectiveEndDate = x.EffectiveEndDate,
                IsActive = x.IsActive,
                AssignmentCount = x.TransportAllowances.Count(a => !a.IsDelete),
                PayrollSupport = paid ? "PaidByEngine" : "NotPaidByEngine",
                MigratedToMapping = migrated,
                Guidance = guidance
            };
        }).ToList();

        return new PagedResult<PayrollTransportLegacyPolicyResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    // ------------------------------------------------------------------------------------
    // Tulis
    // ------------------------------------------------------------------------------------

    public Task<PayrollTransportMappingResponse> CreateAsync(
        SavePayrollTransportMappingRequest request, Guid actorUserId, bool includeAmounts, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var now = DateTime.UtcNow;
            var entity = new PrlAllowancePolicy
            {
                Id = Guid.NewGuid(),
                CreateDateTime = now,
                CreateBy = actorUserId,
                PolicyCode = await NextCodeAsync(cancellationToken)
            };
            var plan = await ValidateAsync(entity, request, existingRates: new List<PrlAllowancePolicyGradeRate>(), hasAssignments: false, cancellationToken);
            ApplyHeader(entity, request, plan);
            _dbContext.PrlAllowancePolicies.Add(entity);
            ApplyRates(entity, request, plan, new List<PrlAllowancePolicyGradeRate>(), actorUserId, now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("PayrollTransportMapping.Create", "Mapping tunjangan transportasi dibuat.", entity, actorUserId);
            return await GetAsync(entity.Id, includeAmounts, cancellationToken);
        }, cancellationToken);

    public Task<PayrollTransportMappingResponse> UpdateAsync(
        Guid id, SavePayrollTransportMappingRequest request, Guid actorUserId, bool includeAmounts, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await _dbContext.PrlAllowancePolicies
                .Include(x => x.AllowanceType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && x.AllowanceType != null
                    && x.AllowanceType.AllowanceCategory != null && x.AllowanceType.AllowanceCategory.ToLower() == "transport", cancellationToken)
                ?? throw new KeyNotFoundException("Mapping tunjangan transportasi tidak ditemukan.");
            var existingRates = await _dbContext.PrlAllowancePolicyGradeRates
                .Where(x => x.AllowancePolicyId == id && !x.IsDelete).ToListAsync(cancellationToken);
            var hasAssignments = await _dbContext.PrlWorkforceAllowances.AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.AllowancePolicyId == id, cancellationToken);

            if (hasAssignments)
            {
                // Kebijakan yang sudah dipakai penetapan pegawai tidak boleh berpindah jenis atau cakupan, dan tanggal mulainya tidak mundur
                // maupun maju: perubahan itu mengubah arti penetapan yang sudah disetujui. Buat mapping baru.
                if (request.AllowanceTypeId != entity.AllowanceTypeId
                    || request.LegalEntityId != entity.LegalEntityId
                    || request.HospitalSiteId != entity.HospitalSiteId
                    || PayrollDateNormalizer.ToUtcDate(request.EffectiveStartDate) != PayrollDateNormalizer.ToUtcDate(entity.EffectiveStartDate))
                    throw new PayrollRunConflictException(
                        "Mapping ini sudah dipakai penetapan pegawai. Jenis tunjangan, cakupan, dan tanggal mulai tidak dapat diubah; "
                        + "buat mapping baru, atau ubah nama, tanggal akhir, dan tarif (dengan tarif baru bertanggal mulai lebih baru).");
            }

            var plan = await ValidateAsync(entity, request, existingRates, hasAssignments, cancellationToken);
            ApplyHeader(entity, request, plan);
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;
            ApplyRates(entity, request, plan, existingRates, actorUserId, DateTime.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("PayrollTransportMapping.Update", "Mapping tunjangan transportasi diubah.", entity, actorUserId);
            return await GetAsync(entity.Id, includeAmounts, cancellationToken);
        }, cancellationToken);

    public Task<PayrollTransportMappingResponse> SetStatusAsync(
        Guid id, bool isActive, Guid actorUserId, bool includeAmounts, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await _dbContext.PrlAllowancePolicies
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && x.AllowanceType != null
                    && x.AllowanceType.AllowanceCategory != null && x.AllowanceType.AllowanceCategory.ToLower() == "transport", cancellationToken)
                ?? throw new KeyNotFoundException("Mapping tunjangan transportasi tidak ditemukan.");

            if (isActive && !entity.IsActive)
            {
                // Aktivasi ulang diperiksa penuh agar tidak memunculkan dua tarif aktif yang beririsan.
                var rates = await _dbContext.PrlAllowancePolicyGradeRates.AsNoTracking()
                    .Where(x => x.AllowancePolicyId == id && !x.IsDelete && x.IsActive).ToListAsync(cancellationToken);
                foreach (var rate in rates)
                    await EnsureNoCrossPolicyOverlapAsync(entity, rate.SalaryGradeId, rate.EffectiveStartDate, rate.EffectiveEndDate, cancellationToken);
            }

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync(isActive ? "PayrollTransportMapping.Activate" : "PayrollTransportMapping.Deactivate",
                isActive ? "Mapping tunjangan transportasi diaktifkan." : "Mapping tunjangan transportasi dinonaktifkan.", entity, actorUserId);
            return await GetAsync(entity.Id, includeAmounts, cancellationToken);
        }, cancellationToken);

    // ------------------------------------------------------------------------------------
    // Validasi
    // ------------------------------------------------------------------------------------

    private sealed record Plan(MstTypeFacts Type, List<RatePlan> Rates);

    private sealed record MstTypeFacts(Guid Id, string Name, string CurrencyCode, decimal? MaximumAmount, DateTime? Start, DateTime? End);

    private sealed record RatePlan(
        Guid? Id, Guid SalaryGradeId, decimal Amount, decimal? MaximumAmount, DateTime Start, DateTime? End, bool IsActive);

    /// <summary>Alasan jenis tunjangan tidak dapat dipakai pada mapping; null bila dapat.</summary>
    private static string? TypeBlockReason(string? category, string? method, bool isRecurring, bool invalidComponent)
    {
        var kind = PayrollWorkforceAllowanceService.ClassifyKind(category, method);
        if (kind != WorkforceAllowanceKinds.TransportPolicy) return "bukan jenis tunjangan Transportasi";
        if (!string.Equals(method, TypeFixedMethod, StringComparison.OrdinalIgnoreCase))
            return "metode hitung bukan nominal tetap (hanya nominal tetap bulanan yang dibayar mesin payroll)";
        return PayrollWorkforceAllowanceService.PolicyFlowBlockReason(kind, isRecurring, invalidComponent);
    }

    private async Task<Plan> ValidateAsync(
        PrlAllowancePolicy entity,
        SavePayrollTransportMappingRequest request,
        List<PrlAllowancePolicyGradeRate> existingRates,
        bool hasAssignments,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.PolicyName)) throw new ArgumentException("Nama mapping wajib diisi.");

        var row = await _dbContext.MstAllowanceTypes.AsNoTracking()
            .Where(x => x.Id == request.AllowanceTypeId && !x.IsDelete && x.IsActive)
            .Select(x => new
            {
                x.Id, x.AllowanceTypeName, x.AllowanceCategory, x.CalculationMethod, x.IsRecurring, x.CurrencyCode, x.MaximumAmount,
                x.EffectiveStartDate, x.EffectiveEndDate,
                InvalidComponent = x.PayrollComponentId != null
                    && (x.PayrollComponent == null || !x.PayrollComponent.IsActive || x.PayrollComponent.IsDelete)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentException("Jenis tunjangan tidak ditemukan atau tidak aktif di Master Jenis Tunjangan.");
        var blocked = TypeBlockReason(row.AllowanceCategory, row.CalculationMethod, row.IsRecurring, row.InvalidComponent);
        if (blocked is not null) throw new ArgumentException($"Jenis tunjangan {row.AllowanceTypeName} tidak dapat dipakai: {blocked}.");
        var type = new MstTypeFacts(row.Id, row.AllowanceTypeName, row.CurrencyCode, row.MaximumAmount,
            row.EffectiveStartDate.HasValue ? PayrollDateNormalizer.ToUtcDate(row.EffectiveStartDate.Value) : null,
            row.EffectiveEndDate.HasValue ? PayrollDateNormalizer.ToUtcDate(row.EffectiveEndDate.Value) : null);

        var name = request.PolicyName.Trim();
        var duplicate = await _dbContext.PrlAllowancePolicies.AsNoTracking()
            .AnyAsync(x => !x.IsDelete && x.Id != entity.Id && x.PolicyName.ToLower() == name.ToLower(), cancellationToken);
        if (duplicate) throw new PayrollRunConflictException("Nama mapping sudah dipakai. Gunakan nama lain.");

        var start = PayrollDateNormalizer.ToUtcDate(request.EffectiveStartDate);
        var end = PayrollDateNormalizer.ToUtcDate(request.EffectiveEndDate);
        if (end.HasValue && end.Value < start) throw new ArgumentException("Tanggal akhir berlaku tidak boleh lebih awal dari tanggal mulai.");
        if (type.Start.HasValue && start < type.Start.Value)
            throw new ArgumentException($"Tanggal mulai lebih awal dari masa berlaku jenis tunjangan (mulai {type.Start.Value:dd MMM yyyy}).");
        if (type.End.HasValue && (start > type.End.Value || !end.HasValue || end.Value > type.End.Value))
            throw new ArgumentException($"Masa berlaku jenis tunjangan berakhir pada {type.End.Value:dd MMM yyyy}. Isi tanggal dalam masa itu.");

        if (request.LegalEntityId.HasValue
            && !await _dbContext.MstLegalEntities.AsNoTracking().AnyAsync(x => x.Id == request.LegalEntityId.Value && !x.IsDelete && x.IsActive, cancellationToken))
            throw new ArgumentException("Legal entity tidak ditemukan atau tidak aktif.");
        if (request.HospitalSiteId.HasValue
            && !await _dbContext.MstHospitalSites.AsNoTracking().AnyAsync(x => x.Id == request.HospitalSiteId.Value && !x.IsDelete && x.IsActive, cancellationToken))
            throw new ArgumentException("Fasilitas rumah sakit tidak ditemukan atau tidak aktif.");

        if (request.Rates is null || request.Rates.Count == 0) throw new ArgumentException("Isi minimal satu tarif Grade Gaji.");

        var usedRateIds = hasAssignments
            ? (await _dbContext.PrlWorkforceAllowances.AsNoTracking()
                    .Where(x => !x.IsDelete && x.AllowancePolicyId == entity.Id && x.AllowancePolicyGradeRateId != null)
                    .Select(x => x.AllowancePolicyGradeRateId!.Value).Distinct().ToListAsync(cancellationToken)).ToHashSet()
            : new HashSet<Guid>();

        var requestedIds = request.Rates.Where(r => r.Id.HasValue).Select(r => r.Id!.Value).ToList();
        if (requestedIds.Count != requestedIds.Distinct().Count()) throw new ArgumentException("Satu tarif dikirim lebih dari sekali.");
        var known = existingRates.ToDictionary(x => x.Id);
        foreach (var id in requestedIds)
            if (!known.ContainsKey(id)) throw new ArgumentException("Tarif yang dikirim bukan milik mapping ini.");
        foreach (var used in usedRateIds)
            if (!requestedIds.Contains(used))
                throw new PayrollRunConflictException(
                    "Ada tarif yang sudah dipakai penetapan pegawai dan tidak boleh dihapus. Nonaktifkan atau isi tanggal akhirnya.");

        var gradeIds = request.Rates.Select(r => r.SalaryGradeId).Distinct().ToList();
        var grades = (await _dbContext.MstSalaryGrades.AsNoTracking()
                .Where(x => gradeIds.Contains(x.Id) && !x.IsDelete && x.IsActive)
                .Select(x => new { x.Id, x.SalaryGradeName, x.EffectiveStartDate, x.EffectiveEndDate })
                .ToListAsync(cancellationToken))
            .ToDictionary(x => x.Id);

        var rates = new List<RatePlan>();
        foreach (var item in request.Rates)
        {
            if (!grades.TryGetValue(item.SalaryGradeId, out var grade))
                throw new ArgumentException("Grade Gaji tidak ditemukan atau tidak aktif.");

            var amount = Math.Round(item.Amount, 2, MidpointRounding.AwayFromZero);
            if (amount <= 0m) throw new ArgumentException($"Nominal tarif Grade Gaji {grade.SalaryGradeName} harus lebih dari nol.");
            if (type.MaximumAmount.HasValue && type.MaximumAmount.Value > 0m && amount > type.MaximumAmount.Value)
                throw new ArgumentException($"Nominal Grade Gaji {grade.SalaryGradeName} melebihi batas maksimum jenis tunjangan {type.Name}.");
            if (item.MaximumAmount.HasValue && item.MaximumAmount.Value <= 0m)
                throw new ArgumentException($"Batas maksimum tarif Grade Gaji {grade.SalaryGradeName} harus lebih dari nol atau dikosongkan.");
            if (item.MaximumAmount.HasValue && amount > item.MaximumAmount.Value)
                throw new ArgumentException($"Nominal Grade Gaji {grade.SalaryGradeName} melebihi batas maksimum tarifnya.");

            var rateStart = PayrollDateNormalizer.ToUtcDate(item.EffectiveStartDate);
            var rateEnd = PayrollDateNormalizer.ToUtcDate(item.EffectiveEndDate);
            if (rateEnd.HasValue && rateEnd.Value < rateStart)
                throw new ArgumentException($"Tanggal akhir tarif Grade Gaji {grade.SalaryGradeName} lebih awal dari tanggal mulainya.");
            if (rateStart < start || (end.HasValue && (rateStart > end.Value || (rateEnd.HasValue && rateEnd.Value > end.Value))))
                throw new ArgumentException($"Masa berlaku tarif Grade Gaji {grade.SalaryGradeName} harus berada dalam masa berlaku mapping.");
            if (grade.EffectiveStartDate.HasValue && rateStart < PayrollDateNormalizer.ToUtcDate(grade.EffectiveStartDate.Value))
                throw new ArgumentException($"Tarif Grade Gaji {grade.SalaryGradeName} dimulai sebelum Grade Gaji itu berlaku.");
            if (grade.EffectiveEndDate.HasValue)
            {
                var gradeEnd = PayrollDateNormalizer.ToUtcDate(grade.EffectiveEndDate.Value);
                if (rateStart > gradeEnd || !rateEnd.HasValue || rateEnd.Value > gradeEnd)
                    throw new ArgumentException($"Grade Gaji {grade.SalaryGradeName} berakhir pada {gradeEnd:dd MMM yyyy}. Isi tanggal tarif dalam masa itu.");
            }

            if (item.Id.HasValue && usedRateIds.Contains(item.Id.Value))
            {
                var current = known[item.Id.Value];
                if (current.SalaryGradeId != item.SalaryGradeId || current.Amount != amount
                    || current.MaximumAmount != item.MaximumAmount
                    || PayrollDateNormalizer.ToUtcDate(current.EffectiveStartDate) != rateStart)
                    throw new PayrollRunConflictException(
                        $"Tarif Grade Gaji {grade.SalaryGradeName} sudah dipakai penetapan pegawai. Hanya tanggal akhir dan status aktif yang bisa diubah; "
                        + "untuk nominal baru tambahkan tarif dengan tanggal mulai yang lebih baru.");
            }

            rates.Add(new RatePlan(item.Id, item.SalaryGradeId, amount, item.MaximumAmount, rateStart, rateEnd, item.IsActive));
        }

        // Irisan antar tarif aktif pada Grade Gaji yang sama di dalam satu mapping.
        foreach (var group in rates.Where(x => x.IsActive).GroupBy(x => x.SalaryGradeId))
        {
            var ordered = group.OrderBy(x => x.Start).ToList();
            for (var i = 1; i < ordered.Count; i++)
            {
                var previousEnd = ordered[i - 1].End ?? DateTime.MaxValue.Date;
                if (ordered[i].Start <= previousEnd)
                    throw new PayrollRunConflictException(
                        $"Tarif Grade Gaji {grades[group.Key].SalaryGradeName} beririsan masa berlakunya. Isi tanggal akhir tarif lama sebelum tanggal mulai tarif baru.");
            }
        }

        // Irisan dengan mapping aktif lain pada jenis dan cakupan yang sama.
        if (request.IsActive)
        {
            var scopeProbe = new PrlAllowancePolicy
            {
                Id = entity.Id,
                AllowanceTypeId = request.AllowanceTypeId,
                LegalEntityId = request.LegalEntityId,
                HospitalSiteId = request.HospitalSiteId
            };
            foreach (var rate in rates.Where(x => x.IsActive))
                await EnsureNoCrossPolicyOverlapAsync(scopeProbe, rate.SalaryGradeId, rate.Start, rate.End, cancellationToken);
        }

        return new Plan(type, rates);
    }

    private async Task EnsureNoCrossPolicyOverlapAsync(
        PrlAllowancePolicy scope, Guid salaryGradeId, DateTime start, DateTime? end, CancellationToken cancellationToken)
    {
        var typeId = scope.AllowanceTypeId;
        var legalEntityId = scope.LegalEntityId;
        var hospitalSiteId = scope.HospitalSiteId;
        var selfId = scope.Id;
        var conflicting = await _dbContext.PrlAllowancePolicyGradeRates.AsNoTracking()
            .Where(r => !r.IsDelete && r.IsActive && r.SalaryGradeId == salaryGradeId && r.AllowancePolicyId != selfId
                && r.AllowancePolicy != null && !r.AllowancePolicy.IsDelete && r.AllowancePolicy.IsActive
                && r.AllowancePolicy.AllowanceTypeId == typeId
                && r.AllowancePolicy.LegalEntityId == legalEntityId && r.AllowancePolicy.HospitalSiteId == hospitalSiteId
                && (end == null || r.EffectiveStartDate <= end)
                && (r.EffectiveEndDate == null || r.EffectiveEndDate >= start))
            .Select(r => new { r.AllowancePolicy!.PolicyCode, r.AllowancePolicy.PolicyName })
            .FirstOrDefaultAsync(cancellationToken);
        if (conflicting is not null)
            throw new PayrollRunConflictException(
                $"Mapping {conflicting.PolicyCode} - {conflicting.PolicyName} sudah memiliki tarif aktif untuk jenis, cakupan, dan Grade Gaji yang sama pada masa berlaku yang beririsan. "
                + "Ubah masa berlaku atau nonaktifkan salah satunya.");
    }

    // ------------------------------------------------------------------------------------
    // Penerapan
    // ------------------------------------------------------------------------------------

    private static void ApplyHeader(PrlAllowancePolicy entity, SavePayrollTransportMappingRequest request, Plan plan)
    {
        entity.AllowanceTypeId = plan.Type.Id;
        entity.PolicyName = request.PolicyName.Trim();
        entity.CalculationMethod = SalaryStructureAllowanceCalculationMethods.FixedAmount;
        entity.CurrencyCode = plan.Type.CurrencyCode;
        // Komponen payroll mengikuti Master Jenis Tunjangan (satu sumber), bukan salinan pada kebijakan.
        entity.PayrollComponentId = null;
        entity.LegalEntityId = request.LegalEntityId;
        entity.HospitalSiteId = request.HospitalSiteId;
        entity.EffectiveStartDate = PayrollDateNormalizer.ToUtcDate(request.EffectiveStartDate);
        entity.EffectiveEndDate = PayrollDateNormalizer.ToUtcDate(request.EffectiveEndDate);
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.IsActive = request.IsActive;
    }

    private void ApplyRates(
        PrlAllowancePolicy entity, SavePayrollTransportMappingRequest request, Plan plan,
        List<PrlAllowancePolicyGradeRate> existing, Guid actorUserId, DateTime now)
    {
        var byId = existing.ToDictionary(x => x.Id);
        var kept = new HashSet<Guid>();
        foreach (var rate in plan.Rates)
        {
            if (rate.Id.HasValue && byId.TryGetValue(rate.Id.Value, out var current))
            {
                kept.Add(current.Id);
                current.SalaryGradeId = rate.SalaryGradeId;
                current.Amount = rate.Amount;
                current.Percentage = 0m;
                current.MaximumAmount = rate.MaximumAmount;
                current.EffectiveStartDate = rate.Start;
                current.EffectiveEndDate = rate.End;
                current.IsActive = rate.IsActive;
                current.UpdateDateTime = now;
                current.UpdateBy = actorUserId;
            }
            else
            {
                _dbContext.PrlAllowancePolicyGradeRates.Add(new PrlAllowancePolicyGradeRate
                {
                    Id = Guid.NewGuid(),
                    AllowancePolicyId = entity.Id,
                    SalaryGradeId = rate.SalaryGradeId,
                    Amount = rate.Amount,
                    Percentage = 0m,
                    MaximumAmount = rate.MaximumAmount,
                    EffectiveStartDate = rate.Start,
                    EffectiveEndDate = rate.End,
                    IsActive = rate.IsActive,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }
        }

        // Tarif yang tidak dikirim lagi dan belum dipakai penetapan dihapus lunak (yang dipakai sudah dipastikan ikut terkirim).
        foreach (var removed in existing.Where(x => !kept.Contains(x.Id)))
        {
            removed.IsDelete = true;
            removed.IsActive = false;
            removed.DeleteDateTime = now;
            removed.DeleteBy = actorUserId;
        }
    }

    private async Task<string> NextCodeAsync(CancellationToken cancellationToken)
    {
        var used = (await _dbContext.PrlAllowancePolicies.AsNoTracking()
                .Where(x => x.PolicyCode.StartsWith(CodePrefix)).Select(x => x.PolicyCode).ToListAsync(cancellationToken))
            .Select(x => x[CodePrefix.Length..])
            .Where(x => int.TryParse(x, out _))
            .Select(int.Parse)
            .ToHashSet();
        var next = 1;
        while (used.Contains(next)) next++;
        return CodePrefix + next.ToString().PadLeft(5, '0');
    }

    // ------------------------------------------------------------------------------------
    // Pembentuk respons
    // ------------------------------------------------------------------------------------

    private async Task<List<PayrollTransportMappingResponse>> ToResponsesAsync(
        List<PrlAllowancePolicy> rows, bool includeAmounts, CancellationToken cancellationToken)
    {
        var policyIds = rows.Select(x => x.Id).ToList();
        var rateIds = rows.SelectMany(x => x.GradeRates).Select(r => r.Id).ToList();
        var assignmentCounts = await _dbContext.PrlWorkforceAllowances.AsNoTracking()
            .Where(x => !x.IsDelete && x.AllowancePolicyId != null && policyIds.Contains(x.AllowancePolicyId.Value))
            .GroupBy(x => x.AllowancePolicyId!.Value)
            .Select(g => new { PolicyId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.PolicyId, x => x.Count, cancellationToken);
        var usedRates = (await _dbContext.PrlWorkforceAllowances.AsNoTracking()
                .Where(x => !x.IsDelete && x.AllowancePolicyGradeRateId != null && rateIds.Contains(x.AllowancePolicyGradeRateId.Value))
                .Select(x => x.AllowancePolicyGradeRateId!.Value).Distinct().ToListAsync(cancellationToken))
            .ToHashSet();
        var today = PayrollDateNormalizer.ToUtcDate(DateTime.UtcNow);

        return rows.Select(x =>
        {
            var activeRates = x.GradeRates.Where(r => !r.IsDelete && r.IsActive).ToList();
            var status = !x.IsActive ? "Inactive"
                : PayrollDateNormalizer.ToUtcDate(x.EffectiveStartDate) > today ? "Scheduled"
                : x.EffectiveEndDate.HasValue && PayrollDateNormalizer.ToUtcDate(x.EffectiveEndDate.Value) < today ? "Ended"
                : "Active";
            return new PayrollTransportMappingResponse
            {
                Id = x.Id,
                PolicyCode = x.PolicyCode,
                PolicyName = x.PolicyName,
                AllowanceTypeId = x.AllowanceTypeId,
                AllowanceTypeName = x.AllowanceType?.AllowanceTypeName ?? string.Empty,
                CalculationMethod = x.CalculationMethod,
                CurrencyCode = x.CurrencyCode,
                LegalEntityId = x.LegalEntityId,
                LegalEntityName = x.LegalEntity?.LegalEntityName,
                HospitalSiteId = x.HospitalSiteId,
                HospitalSiteName = x.HospitalSite?.SiteName,
                PayrollComponentName = x.AllowanceType?.PayrollComponent?.PayrollComponentName,
                EffectiveStartDate = x.EffectiveStartDate,
                EffectiveEndDate = x.EffectiveEndDate,
                Description = x.Description,
                IsActive = x.IsActive,
                Status = status,
                MaximumAmount = includeAmounts ? x.AllowanceType?.MaximumAmount : null,
                RateCount = x.GradeRates.Count(r => !r.IsDelete),
                MinAmount = includeAmounts && activeRates.Count > 0 ? activeRates.Min(r => r.Amount) : null,
                MaxAmount = includeAmounts && activeRates.Count > 0 ? activeRates.Max(r => r.Amount) : null,
                AssignmentCount = assignmentCounts.TryGetValue(x.Id, out var count) ? count : 0,
                Rates = x.GradeRates.Where(r => !r.IsDelete)
                    .OrderBy(r => r.SalaryGrade?.SalaryGradeName).ThenByDescending(r => r.EffectiveStartDate)
                    .Select(r => new PayrollTransportMappingRateResponse
                    {
                        Id = r.Id,
                        SalaryGradeId = r.SalaryGradeId,
                        SalaryGradeName = r.SalaryGrade?.SalaryGradeName ?? string.Empty,
                        Amount = includeAmounts ? r.Amount : null,
                        MaximumAmount = includeAmounts ? r.MaximumAmount : null,
                        EffectiveStartDate = r.EffectiveStartDate,
                        EffectiveEndDate = r.EffectiveEndDate,
                        IsActive = r.IsActive,
                        UsedByAssignments = usedRates.Contains(r.Id)
                    }).ToList()
            };
        }).ToList();
    }

    private Task AuditAsync(string action, string message, PrlAllowancePolicy entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, message,
            new { EntityId = entity.Id, entity.PolicyCode, entity.AllowanceTypeId, entity.LegalEntityId, entity.HospitalSiteId, entity.EffectiveStartDate, entity.EffectiveEndDate, entity.IsActive, ActorUserId = actorUserId });
}
