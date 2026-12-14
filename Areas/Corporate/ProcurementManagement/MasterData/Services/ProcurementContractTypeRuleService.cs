using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Services;

/// <summary>
/// Master aturan SPK/Kontrak (BE-PBJ-KP-002; PBJ-DEC-112; PBJ-KP-API 1.0 §Procurement Contract Type Rule). Kode disimpan huruf
/// besar dan unik di antara data yang belum dihapus.
/// </summary>
/// <remarks>
/// <para>
/// <b>Rentang nilai tidak boleh tumpang tindih di antara aturan aktif dengan metode yang sama</b> (PBJ-KP-VAL bagian 2: 409
/// tanpa <c>errors.code</c>). Aturan umum (tanpa metode) dibandingkan dengan sesama aturan umum; aturan khusus metode dengan
/// aturan khusus metode yang sama. Rentang dibaca <c>MinContractValue &lt; nilai ≤ MaxContractValue</c>, batas kosong = tanpa
/// batas. Contoh: aturan umum SPK (kosong–50 juta) dan Kontrak (50 juta–kosong) tidak tumpang tindih; aturan umum baru
/// 40–60 juta yang diaktifkan ditolak 409. Aturan nonaktif boleh tumpang tindih, sehingga admin dapat menyiapkan aturan SOP,
/// menonaktifkan aturan contoh, lalu mengaktifkan aturan SOP (UAT-KP-01).
/// </para>
/// <para>
/// <b>Resolusi</b> (<see cref="ResolveAsync"/>): untuk paket bermetode <i>m</i> bernilai <i>v</i>, aturan aktif ber-metode
/// <i>m</i> yang rentangnya mencakup <i>v</i> dipakai lebih dulu; bila tidak ada, aturan umum aktif. Tidak ada yang cocok →
/// <c>null</c>; service kontrak menjawabnya 422 <c>PBJ-VAL-163</c>.
/// </para>
/// <para>
/// <b>Nilai contoh.</b> <c>IsSample</c> hanya diisi seeder: aturan yang dibuat lewat API selalu bukan contoh, dan mengubah
/// aturan contoh tidak menghapus tandanya. Aturan yang sudah dirujuk kontrak tidak dapat dihapus (400 <c>PBJ-VAL-071</c>,
/// <c>BE-PBJ-KP-004</c>); cukup dinonaktifkan.
/// </para>
/// </remarks>
public sealed partial class ProcurementContractTypeRuleService
{
    private const string LogCategory = "Corporate.ProcurementManagement.MasterData";
    private const string NotFoundMessage = "Aturan SPK/Kontrak tidak ditemukan atau sudah dihapus.";
    private const string DuplicateCodeMessage = "Kode sudah dipakai aturan lain. Gunakan kode yang berbeda.";

    private static readonly IReadOnlyDictionary<string, string> ContractTypeLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ContractType.Spk] = "SPK",
        [ProcurementStatuses.ContractType.Contract] = "Kontrak"
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public ProcurementContractTypeRuleService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    public static string LabelOf(string? contractType) =>
        contractType != null && ContractTypeLabels.TryGetValue(contractType, out var label) ? label : contractType ?? string.Empty;

    public async Task<ProcurementContractTypeRuleFilterMetadataResponse> GetFilterMetadataAsync(CancellationToken cancellationToken) =>
        new()
        {
            ContractTypeOptions = ContractTypeLabels
                .Select(x => new ProcurementSourcingValueOptionResponse { Value = x.Key, Label = x.Value })
                .ToList(),
            MethodOptions = await _dbContext.MstProcurementMethods.AsNoTracking()
                .Where(x => !x.IsDelete)
                .OrderBy(x => x.MinHpsAmount.HasValue).ThenBy(x => x.MinHpsAmount).ThenBy(x => x.MethodName)
                .Select(x => new ProcurementContractTypeRuleMethodOption { Id = x.Id, Code = x.MethodCode, Name = x.MethodName, IsActive = x.IsActive })
                .ToListAsync(cancellationToken),
            SortOptions =
            [
                new() { Value = "value", Label = "Batas bawah nilai" },
                new() { Value = "code", Label = "Kode" },
                new() { Value = "name", Label = "Nama" },
                new() { Value = "contractType", Label = "Jenis dokumen" },
                new() { Value = "isActive", Label = "Status aktif" }
            ]
        };

    public async Task<ProcurementContractTypeRuleSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var query = _dbContext.MstProcurementContractTypeRules.AsNoTracking().Where(x => !x.IsDelete);
        return new ProcurementContractTypeRuleSummaryResponse
        {
            Total = await query.CountAsync(cancellationToken),
            Active = await query.CountAsync(x => x.IsActive, cancellationToken),
            Inactive = await query.CountAsync(x => !x.IsActive, cancellationToken),
            ActiveSample = await query.CountAsync(x => x.IsActive && x.IsSample, cancellationToken),
            ActiveSpk = await query.CountAsync(x => x.IsActive && x.ContractType == ProcurementStatuses.ContractType.Spk, cancellationToken),
            ActiveContract = await query.CountAsync(x => x.IsActive && x.ContractType == ProcurementStatuses.ContractType.Contract, cancellationToken)
        };
    }

    public async Task<PagedResult<ProcurementContractTypeRuleResponse>> GetPagedAsync(
        ProcurementContractTypeRuleQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.MstProcurementContractTypeRules.AsNoTracking().Where(x => !x.IsDelete);
        query = query.WhereCreatedWithin(ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod));
        if (request.IsActive.HasValue) query = query.Where(x => x.IsActive == request.IsActive.Value);
        if (request.IsSample.HasValue) query = query.Where(x => x.IsSample == request.IsSample.Value);
        if (!string.IsNullOrWhiteSpace(request.ContractType))
        {
            var type = request.ContractType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ContractType == type);
        }
        if (request.MethodId.HasValue)
        {
            var methodId = request.MethodId.Value;
            query = request.IncludeGeneral
                ? query.Where(x => x.MethodId == methodId || x.MethodId == null)
                : query.Where(x => x.MethodId == methodId);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x => x.RuleCode.ToUpper().Contains(search) || x.RuleName.ToUpper().Contains(search));
        }

        var descending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        query = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "code" => descending ? query.OrderByDescending(x => x.RuleCode) : query.OrderBy(x => x.RuleCode),
            "name" => descending ? query.OrderByDescending(x => x.RuleName) : query.OrderBy(x => x.RuleName),
            "contracttype" => descending
                ? query.OrderByDescending(x => x.ContractType).ThenBy(x => x.RuleName)
                : query.OrderBy(x => x.ContractType).ThenBy(x => x.RuleName),
            "isactive" => descending
                ? query.OrderByDescending(x => x.IsActive).ThenBy(x => x.RuleName)
                : query.OrderBy(x => x.IsActive).ThenBy(x => x.RuleName),
            // Batas bawah kosong (tanpa batas) diurutkan paling awal, lalu menurut nilainya.
            _ => descending
                ? query.OrderByDescending(x => x.MinContractValue.HasValue).ThenByDescending(x => x.MinContractValue).ThenBy(x => x.RuleName)
                : query.OrderBy(x => x.MinContractValue.HasValue).ThenBy(x => x.MinContractValue).ThenBy(x => x.RuleName)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await Project(query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize))
            .ToListAsync(cancellationToken);
        foreach (var item in items) item.ContractTypeLabel = LabelOf(item.ContractType);

        return new PagedResult<ProcurementContractTypeRuleResponse>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = ProcurementMasterDataSupport.TotalPage(total, request.PageSize), Items = items
        };
    }

    public async Task<List<ProcurementContractTypeRuleOptionResponse>> GetOptionsAsync(
        bool onlyActive, string? search, CancellationToken cancellationToken)
    {
        var query = _dbContext.MstProcurementContractTypeRules.AsNoTracking().Where(x => !x.IsDelete);
        if (onlyActive) query = query.Where(x => x.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToUpper();
            query = query.Where(x => x.RuleCode.ToUpper().Contains(keyword) || x.RuleName.ToUpper().Contains(keyword));
        }

        return await query
            .OrderBy(x => x.MinContractValue.HasValue).ThenBy(x => x.MinContractValue).ThenBy(x => x.RuleName)
            .Select(x => new ProcurementContractTypeRuleOptionResponse
            {
                Id = x.Id, Code = x.RuleCode, Name = x.RuleName, ContractType = x.ContractType, MethodId = x.MethodId,
                MethodName = x.Method != null ? x.Method.MethodName : null,
                MinContractValue = x.MinContractValue, MaxContractValue = x.MaxContractValue, IsSample = x.IsSample, IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProcurementContractTypeRuleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await Project(_dbContext.MstProcurementContractTypeRules.AsNoTracking().Where(x => x.Id == id && !x.IsDelete))
                           .FirstOrDefaultAsync(cancellationToken)
                       ?? throw new KeyNotFoundException(NotFoundMessage);
        response.ContractTypeLabel = LabelOf(response.ContractType);
        return response;
    }

    public async Task<ProcurementContractTypeRuleResponse> CreateAsync(
        UpsertProcurementContractTypeRuleRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var input = await ValidateAsync(request, null, cancellationToken);
        if (request.IsActive) await EnsureNoOverlapAsync(null, input.MethodId, input.MinValue, input.MaxValue, cancellationToken);
        var entity = new MstProcurementContractTypeRule
        {
            RuleCode = input.Code, RuleName = input.Name, ContractType = input.ContractType, MethodId = input.MethodId,
            MinContractValue = input.MinValue, MaxContractValue = input.MaxValue, IsSample = false,
            Description = input.Description, IsActive = request.IsActive, CreateDateTime = DateTime.UtcNow, CreateBy = actorUserId
        };
        _dbContext.MstProcurementContractTypeRules.Add(entity);
        await SaveAsync(cancellationToken);
        await AuditAsync("ProcurementContractTypeRule.Create", entity, actorUserId);
        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<ProcurementContractTypeRuleResponse> UpdateAsync(
        Guid id, UpsertProcurementContractTypeRuleRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        var input = await ValidateAsync(request, id, cancellationToken);
        if (request.IsActive) await EnsureNoOverlapAsync(id, input.MethodId, input.MinValue, input.MaxValue, cancellationToken);
        entity.RuleCode = input.Code;
        entity.RuleName = input.Name;
        entity.ContractType = input.ContractType;
        entity.MethodId = input.MethodId;
        entity.MinContractValue = input.MinValue;
        entity.MaxContractValue = input.MaxValue;
        entity.Description = input.Description;
        entity.IsActive = request.IsActive;
        entity.UpdateDateTime = DateTime.UtcNow;
        entity.UpdateBy = actorUserId;
        await SaveAsync(cancellationToken);
        await AuditAsync("ProcurementContractTypeRule.Update", entity, actorUserId);
        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    public async Task<ProcurementContractTypeRuleResponse> UpdateStatusAsync(
        Guid id, UpdateProcurementMasterStatusRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (request.IsActive && !entity.IsActive)
            await EnsureNoOverlapAsync(id, entity.MethodId, entity.MinContractValue, entity.MaxContractValue, cancellationToken);
        entity.IsActive = request.IsActive;
        entity.UpdateDateTime = DateTime.UtcNow;
        entity.UpdateBy = actorUserId;
        await SaveAsync(cancellationToken);
        await AuditAsync(request.IsActive ? "ProcurementContractTypeRule.Activate" : "ProcurementContractTypeRule.Deactivate", entity, actorUserId);
        return await GetByIdAsync(entity.Id, cancellationToken);
    }

    /// <summary>
    /// Hapus lunak. Aturan yang sudah dirujuk kontrak mana pun (termasuk kontrak ditolak, karena jejaknya tetap dibaca) ditolak
    /// 400 <c>PBJ-VAL-071</c> (<c>BE-PBJ-KP-004</c>). Contoh: SPK-000004 dibuat dengan aturan <c>SPK_CONTOH</c> → aturan itu
    /// hanya dapat dinonaktifkan.
    /// </summary>
    public async Task<ProcurementMasterDeleteResponse> DeleteAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (await _dbContext.PrcContracts.AnyAsync(x => x.ContractTypeRuleId == id && !x.IsDelete, cancellationToken))
            throw new ProcurementMasterInUseException(
                "Aturan ini tidak dapat dihapus karena sudah dipakai kontrak. Nonaktifkan saja bila tidak dipakai lagi.");
        entity.IsDelete = true;
        entity.IsActive = false;
        entity.DeleteDateTime = DateTime.UtcNow;
        entity.DeleteBy = actorUserId;
        await SaveAsync(cancellationToken);
        await AuditAsync("ProcurementContractTypeRule.Delete", entity, actorUserId);
        return new ProcurementMasterDeleteResponse { Id = entity.Id, Code = entity.RuleCode, Name = entity.RuleName, IsDelete = true };
    }

    /// <summary>
    /// Aturan yang berlaku untuk paket bermetode <paramref name="methodId"/> dan bernilai <paramref name="contractValue"/>
    /// (termasuk PPN): aturan aktif khusus metode lebih dulu, lalu aturan umum aktif; <c>null</c> bila tidak ada yang cocok.
    /// Dipanggil service server, tanpa cakupan pengguna.
    /// </summary>
    public async Task<ProcurementContractTypeRuleMatch?> ResolveAsync(Guid? methodId, decimal contractValue, CancellationToken cancellationToken)
    {
        var candidates = await _dbContext.MstProcurementContractTypeRules.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && (x.MethodId == null || (methodId != null && x.MethodId == methodId)))
            .Select(x => new { x.Id, x.RuleCode, x.RuleName, x.ContractType, x.MethodId, x.MinContractValue, x.MaxContractValue })
            .ToListAsync(cancellationToken);

        var match = candidates
            .Where(x => (x.MinContractValue == null || contractValue > x.MinContractValue.Value)
                        && (x.MaxContractValue == null || contractValue <= x.MaxContractValue.Value))
            .OrderBy(x => x.MethodId == null)
            .ThenBy(x => x.RuleCode, StringComparer.Ordinal)
            .FirstOrDefault();
        return match == null
            ? null
            : new ProcurementContractTypeRuleMatch
            {
                RuleId = match.Id, RuleCode = match.RuleCode, RuleName = match.RuleName, ContractType = match.ContractType,
                IsMethodSpecific = match.MethodId != null
            };
    }

    /// <summary>
    /// Menolak rentang yang beririsan dengan aturan aktif lain bermetode sama (aturan umum dengan aturan umum). Dua rentang
    /// <c>(a, b]</c> dan <c>(c, d]</c> beririsan bila <c>max(a, c) &lt; min(b, d)</c>, dengan batas kosong dianggap tak terhingga.
    /// </summary>
    private async Task EnsureNoOverlapAsync(
        Guid? excludedId, Guid? methodId, decimal? minValue, decimal? maxValue, CancellationToken cancellationToken)
    {
        var activeRules = await _dbContext.MstProcurementContractTypeRules.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && x.Id != excludedId && x.MethodId == methodId)
            .Select(x => new { x.RuleName, x.MinContractValue, x.MaxContractValue })
            .ToListAsync(cancellationToken);

        var clash = activeRules.FirstOrDefault(x => Overlaps(minValue, maxValue, x.MinContractValue, x.MaxContractValue));
        if (clash != null)
            throw new ProcurementMasterConflictException(
                $"Rentang nilai {DescribeRange(minValue, maxValue)} tumpang tindih dengan aturan aktif {clash.RuleName} ({DescribeRange(clash.MinContractValue, clash.MaxContractValue)}) untuk {(methodId == null ? "semua metode" : "metode yang sama")}. Nonaktifkan salah satunya atau ubah rentangnya.");
    }

    private static bool Overlaps(decimal? aMin, decimal? aMax, decimal? bMin, decimal? bMax)
    {
        var lower = aMin.HasValue && bMin.HasValue ? Math.Max(aMin.Value, bMin.Value) : aMin ?? bMin;
        var upper = aMax.HasValue && bMax.HasValue ? Math.Min(aMax.Value, bMax.Value) : aMax ?? bMax;
        return lower == null || upper == null || lower.Value < upper.Value;
    }

    private static string DescribeRange(decimal? minValue, decimal? maxValue) =>
        (minValue, maxValue) switch
        {
            (null, null) => "tanpa batas",
            (null, { } max) => $"sampai {Rupiah(max)}",
            ({ } min, null) => $"di atas {Rupiah(min)}",
            ({ } min, { } max) => $"di atas {Rupiah(min)} sampai {Rupiah(max)}"
        };

    /// <summary>Contoh: 50000000 → "Rp 50.000.000" (format Indonesia, tidak bergantung budaya server).</summary>
    private static string Rupiah(decimal value) => "Rp " + value.ToString("N0", IndonesianCulture);

    private static readonly CultureInfo IndonesianCulture = CultureInfo.GetCultureInfo("id-ID");

    private async Task<(string Code, string Name, string ContractType, Guid? MethodId, decimal? MinValue, decimal? MaxValue, string? Description)>
        ValidateAsync(UpsertProcurementContractTypeRuleRequest request, Guid? excludedId, CancellationToken cancellationToken)
    {
        var code = ProcurementMasterDataSupport.Required(request.Code, "Kode", 30).ToUpperInvariant();
        if (!CodePattern().IsMatch(code))
            throw new ProcurementMasterValidationException("Kode hanya boleh berisi huruf, angka, dan garis bawah. Contoh: SPK_SAMPAI_100JT.");
        var name = ProcurementMasterDataSupport.Required(request.Name, "Nama", 150);
        var description = ProcurementMasterDataSupport.Optional(request.Description, "Deskripsi", 500);
        var contractType = ProcurementMasterDataSupport.Required(request.ContractType, "Jenis dokumen", 20).ToUpperInvariant();
        if (!ProcurementStatuses.ContractType.All.Contains(contractType))
            throw new ProcurementMasterValidationException("Jenis dokumen harus SPK atau CONTRACT.");

        if (request.MinContractValue is < 0)
            throw new ProcurementMasterValidationException("Batas bawah nilai kontrak tidak boleh negatif.");
        if (request.MaxContractValue is <= 0)
            throw new ProcurementMasterValidationException("Batas atas nilai kontrak harus lebih dari 0.");
        if (request.MinContractValue.HasValue && request.MaxContractValue.HasValue && request.MinContractValue.Value >= request.MaxContractValue.Value)
            throw new ProcurementMasterValidationException("Batas bawah nilai kontrak harus lebih kecil dari batas atas.");

        if (request.MethodId.HasValue
            && !await _dbContext.MstProcurementMethods.AnyAsync(x => x.Id == request.MethodId.Value && !x.IsDelete, cancellationToken))
            throw new ProcurementMasterValidationException("Metode pengadaan tidak ditemukan atau sudah dihapus. Pilih metode lain atau kosongkan untuk semua metode.");

        if (await _dbContext.MstProcurementContractTypeRules.AnyAsync(x => !x.IsDelete && x.Id != excludedId && x.RuleCode == code, cancellationToken))
            throw new ProcurementMasterConflictException(DuplicateCodeMessage);
        return (code, name, contractType, request.MethodId, RoundMoney(request.MinContractValue), RoundMoney(request.MaxContractValue), description);
    }

    private static decimal? RoundMoney(decimal? value) => value.HasValue ? Math.Round(value.Value, 2, MidpointRounding.AwayFromZero) : null;

    [GeneratedRegex("^[A-Z0-9_]+$")]
    private static partial Regex CodePattern();

    private static IQueryable<ProcurementContractTypeRuleResponse> Project(IQueryable<MstProcurementContractTypeRule> query) =>
        query.Select(x => new ProcurementContractTypeRuleResponse
        {
            Id = x.Id, Code = x.RuleCode, Name = x.RuleName, ContractType = x.ContractType, MethodId = x.MethodId,
            MethodCode = x.Method != null ? x.Method.MethodCode : null,
            MethodName = x.Method != null ? x.Method.MethodName : null,
            MinContractValue = x.MinContractValue, MaxContractValue = x.MaxContractValue, IsSample = x.IsSample,
            Description = x.Description, IsActive = x.IsActive,
            CreateDateTime = x.CreateDateTime, CreateBy = x.CreateBy, UpdateDateTime = x.UpdateDateTime, UpdateBy = x.UpdateBy
        });

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try { await _dbContext.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) when (ProcurementMasterDataSupport.IsUniqueViolation(exception))
        {
            throw new ProcurementMasterConflictException(DuplicateCodeMessage);
        }
    }

    private async Task<MstProcurementContractTypeRule> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.MstProcurementContractTypeRules.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
        ?? throw new KeyNotFoundException(NotFoundMessage);

    private Task AuditAsync(string action, MstProcurementContractTypeRule entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan master aturan SPK/Kontrak.", new
        {
            EntityId = entity.Id,
            entity.RuleCode,
            entity.ContractType,
            entity.MethodId,
            entity.IsActive,
            entity.IsSample,
            ActorUserId = actorUserId
        });
}
