using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>Kemampuan pemanggil menurut Akses Role (bantuan tampilan; pengaman tetap di Backend).</summary>
public sealed record PayrollBpjsRateCaller(bool CanCreate, bool CanUpdate, bool CanRetire, bool CanDelete);

/// <summary>
/// Master tarif iuran BPJS (PrlBpjsProgramRate): satu-satunya sumber tarif dan batas upah iuran. Tanpa pengesahan dua orang (K-10), tetapi
/// versi yang sudah dipakai payroll run yang diajukan atau sesudahnya tidak dapat diubah atau dihapus. Masa berlaku dua versi program yang
/// sama tidak boleh beririsan. Tidak ada angka tarif bawaan.
/// </summary>
public sealed class PayrollBpjsRateService
{
    private const string LogCategory = "Corporate.PayrollManagement.BpjsRate";
    private const string LockKey = "PAYROLL_BPJS_RATE";
    private const int MaxPageSize = 100;

    private static readonly string[] LockingRunStatuses =
    {
        PayrollRunStatuses.Submitted, PayrollRunStatuses.Approved, PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid,
        PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed, PayrollRunStatuses.Reversed
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public PayrollBpjsRateService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public static PayrollBpjsRateMetadataResponse Metadata() => new()
    {
        ProgramOptions = PayrollBpjsPrograms.All
            .Select(x => new PayrollBpjsOptionResponse { Value = x, Label = PayrollBpjsPrograms.Label(x) }).ToList(),
        StatusOptions = PayrollBpjsRateStatuses.All
            .Select(x => new PayrollBpjsOptionResponse { Value = x, Label = x }).ToList(),
        JkkRiskLevelOptions = new[] { "Sangat rendah", "Rendah", "Sedang", "Tinggi", "Sangat tinggi" }
            .Select((label, i) => new PayrollBpjsOptionResponse
            {
                Value = (i + 1).ToString(CultureInfo.InvariantCulture),
                Label = $"Tingkat {i + 1} ({label.ToLowerInvariant()})"
            }).ToList()
    };

    public async Task<PayrollStatutoryPolicyPagedResponse<PayrollBpjsRateResponse>> ListAsync(
        PayrollBpjsRateQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);
        var today = Today;
        var source = _dbContext.PrlBpjsProgramRates.AsNoTracking().Where(x => !x.IsDelete);

        if (!string.IsNullOrWhiteSpace(query.ProgramCode))
        {
            var program = query.ProgramCode.Trim().ToUpperInvariant();
            source = source.Where(x => x.ProgramCode == program);
        }

        source = query.Status?.Trim() switch
        {
            PayrollBpjsRateStatuses.Retired => source.Where(x => x.RetiredAt != null),
            PayrollBpjsRateStatuses.Scheduled => source.Where(x => x.RetiredAt == null && x.EffectiveStartDate > today),
            PayrollBpjsRateStatuses.Active => source.Where(x => x.RetiredAt == null && x.EffectiveStartDate <= today
                && (x.EffectiveEndDate == null || x.EffectiveEndDate >= today)),
            PayrollBpjsRateStatuses.Expired => source.Where(x => x.RetiredAt == null && x.EffectiveEndDate != null && x.EffectiveEndDate < today),
            null or "" => source,
            _ => throw new PayrollRunValidationException("Status tarif tidak dikenali.")
        };

        var total = await source.CountAsync(cancellationToken);
        var rows = await source
            .OrderBy(x => x.ProgramCode).ThenByDescending(x => x.EffectiveStartDate).ThenByDescending(x => x.CreateDateTime)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PayrollStatutoryPolicyPagedResponse<PayrollBpjsRateResponse>
        {
            Items = rows.Select(x => ToResponse(x)).ToList(),
            TotalCount = total,
            TotalPage = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)),
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<PayrollBpjsRateResponse> GetAsync(Guid id, PayrollBpjsRateCaller caller, CancellationToken cancellationToken)
    {
        var entity = await LoadAsync(id, cancellationToken);
        return await ToDetailAsync(entity, caller, cancellationToken);
    }

    /// <summary>Tarif berlaku tiap program pada tanggal itu; <c>Rate</c> null berarti belum diisi.</summary>
    public async Task<List<PayrollBpjsEffectiveRateResponse>> GetEffectiveAsync(DateOnly? asOf, CancellationToken cancellationToken)
    {
        var rates = await LoadEffectiveAsync(asOf ?? Today, cancellationToken);
        return PayrollBpjsPrograms.All.Select(program => new PayrollBpjsEffectiveRateResponse
        {
            ProgramCode = program,
            ProgramLabel = PayrollBpjsPrograms.Label(program),
            Rate = rates.TryGetValue(program, out var rate) ? ToResponse(rate) : null
        }).ToList();
    }

    /// <summary>Dipakai mesin hitung: satu tarif berlaku per program (versi beririsan ditolak saat disimpan).</summary>
    public async Task<Dictionary<string, PrlBpjsProgramRate>> LoadEffectiveAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var rows = await _dbContext.PrlBpjsProgramRates.AsNoTracking()
            .Where(x => !x.IsDelete && x.RetiredAt == null && x.EffectiveStartDate <= asOf
                && (x.EffectiveEndDate == null || x.EffectiveEndDate >= asOf))
            .ToListAsync(cancellationToken);
        return rows.GroupBy(x => x.ProgramCode)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveStartDate).First(), StringComparer.Ordinal);
    }

    public Task<PayrollBpjsRateResponse> CreateAsync(
        SavePayrollBpjsRateRequest request, Guid actorUserId, PayrollBpjsRateCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = new PrlBpjsProgramRate { CreateDateTime = DateTime.UtcNow, CreateBy = actorUserId };
            Apply(entity, request);
            await EnsureUniqueAsync(entity, null, cancellationToken);
            _dbContext.PrlBpjsProgramRates.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsRate.Create", "Menambah tarif BPJS.", entity, actorUserId);
            return await ToDetailAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    public Task<PayrollBpjsRateResponse> UpdateAsync(
        Guid id, UpdatePayrollBpjsRateRequest request, Guid actorUserId, PayrollBpjsRateCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await LoadAsync(id, cancellationToken);
            PayrollVersionToken.EnsureMatches(request.ExpectedRowVersion, entity.CreateDateTime, entity.UpdateDateTime, "Tarif BPJS");
            EnsureNotRetired(entity);
            await EnsureNotUsedAsync(entity, "diubah; buat versi baru", cancellationToken);
            Apply(entity, request);
            await EnsureUniqueAsync(entity, null, cancellationToken);
            Touch(entity, actorUserId);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsRate.Update", "Mengubah tarif BPJS.", entity, actorUserId);
            return await ToDetailAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    /// <summary>Versi baru program yang sama; versi lama berakhir sehari sebelum versi baru mulai. Run yang sudah disahkan tidak berubah.</summary>
    public Task<PayrollBpjsRateResponse> ReviseAsync(
        Guid id, SavePayrollBpjsRateRequest request, Guid actorUserId, PayrollBpjsRateCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var previous = await LoadAsync(id, cancellationToken);
            EnsureNotRetired(previous);
            var entity = new PrlBpjsProgramRate { CreateDateTime = DateTime.UtcNow, CreateBy = actorUserId };
            Apply(entity, request);
            if (entity.ProgramCode != previous.ProgramCode)
                throw new PayrollRunValidationException("Revisi harus untuk program yang sama dengan versi yang direvisi.");
            if (entity.EffectiveStartDate <= previous.EffectiveStartDate)
                throw new PayrollRunValidationException(
                    $"Tanggal mulai versi baru harus sesudah {Format(previous.EffectiveStartDate)}.");

            var newEnd = entity.EffectiveStartDate.AddDays(-1);
            if (!previous.EffectiveEndDate.HasValue || previous.EffectiveEndDate.Value > newEnd)
            {
                previous.EffectiveEndDate = newEnd;
                Touch(previous, actorUserId);
            }

            await EnsureUniqueAsync(entity, previous.Id, cancellationToken);
            _dbContext.PrlBpjsProgramRates.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsRate.Revise", "Membuat versi baru tarif BPJS.", entity, actorUserId);
            return await ToDetailAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    public Task<PayrollBpjsRateResponse> RetireAsync(
        Guid id, string? reason, Guid actorUserId, PayrollBpjsRateCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await LoadAsync(id, cancellationToken);
            EnsureNotRetired(entity);
            if (string.IsNullOrWhiteSpace(reason)) throw new PayrollRunValidationException("Alasan pensiun tarif wajib diisi.");
            entity.RetiredAt = DateTime.UtcNow;
            entity.RetiredByUserId = actorUserId;
            entity.StatusReason = reason.Trim().Length > 500 ? reason.Trim()[..500] : reason.Trim();
            Touch(entity, actorUserId);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsRate.Retire", "Mempensiunkan tarif BPJS.", entity, actorUserId);
            return await ToDetailAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    public Task<bool> DeleteAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey, async () =>
        {
            var entity = await LoadAsync(id, cancellationToken);
            await EnsureNotUsedAsync(entity, "dihapus; pensiunkan bila tidak dipakai lagi", cancellationToken);
            entity.IsDelete = true;
            entity.DeleteDateTime = DateTime.UtcNow;
            entity.DeleteBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsRate.Delete", "Menghapus tarif BPJS.", entity, actorUserId);
            return true;
        }, cancellationToken);

    // ------------------------------------------------------------------------------------------------------------------------

    private async Task<PrlBpjsProgramRate> LoadAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.PrlBpjsProgramRates.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
        ?? throw new KeyNotFoundException("Tarif BPJS tidak ditemukan.");

    private static void EnsureNotRetired(PrlBpjsProgramRate entity)
    {
        if (entity.RetiredAt.HasValue)
            throw new PayrollInvalidTransitionException("Tarif sudah dipensiunkan sehingga tidak dapat diubah.");
    }

    private static void Apply(PrlBpjsProgramRate entity, SavePayrollBpjsRateRequest request)
    {
        var program = request.ProgramCode?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!PayrollBpjsPrograms.All.Contains(program)) throw new PayrollRunValidationException("Program BPJS tidak dikenali.");
        var version = request.PolicyVersion?.Trim() ?? string.Empty;
        if (version.Length is 0 or > 50) throw new PayrollRunValidationException("Nomor versi wajib diisi (maksimal 50 karakter).");
        var legalBasis = request.LegalBasis?.Trim() ?? string.Empty;
        if (legalBasis.Length is 0 or > 1000) throw new PayrollRunValidationException("Dasar hukum wajib diisi (maksimal 1000 karakter).");

        var employer = RequirePercent(request.EmployerRatePercent, "Persen porsi perusahaan");
        var employee = RequirePercent(request.EmployeeRatePercent, "Persen porsi pekerja");
        if (!PayrollBpjsPrograms.HasEmployeeShare(program) && employee != 0m)
            throw new PayrollRunValidationException("JKK dan JKM seluruhnya ditanggung perusahaan; persen porsi pekerja harus 0.");

        RequireAmount(request.WageFloorAmount, "Batas bawah upah");
        RequireAmount(request.WageCapAmount, "Batas atas upah");
        if (request.WageFloorAmount.HasValue && request.WageCapAmount.HasValue && request.WageFloorAmount > request.WageCapAmount)
            throw new PayrollRunValidationException("Batas bawah upah tidak boleh melebihi batas atas.");

        if (program == PayrollBpjsPrograms.WorkAccident)
        {
            if (request.JkkRiskLevel is not (>= 1 and <= 5))
                throw new PayrollRunValidationException("Tingkat risiko JKK wajib diisi (1 sampai 5).");
        }
        else if (request.JkkRiskLevel.HasValue)
        {
            throw new PayrollRunValidationException("Tingkat risiko hanya untuk program JKK.");
        }

        if (!request.EffectiveStartDate.HasValue) throw new PayrollRunValidationException("Tanggal mulai berlaku wajib diisi.");
        if (request.EffectiveEndDate.HasValue && request.EffectiveEndDate.Value < request.EffectiveStartDate.Value)
            throw new PayrollRunValidationException("Tanggal akhir tidak boleh sebelum tanggal mulai.");

        entity.ProgramCode = program;
        entity.PolicyVersion = version;
        entity.LegalBasis = legalBasis;
        entity.EmployerRatePercent = employer;
        entity.EmployeeRatePercent = employee;
        entity.WageFloorAmount = request.WageFloorAmount;
        entity.WageCapAmount = request.WageCapAmount;
        entity.JkkRiskLevel = request.JkkRiskLevel;
        entity.EffectiveStartDate = request.EffectiveStartDate.Value;
        entity.EffectiveEndDate = request.EffectiveEndDate;
    }

    private static decimal RequirePercent(decimal? value, string label)
    {
        if (!value.HasValue) throw new PayrollRunValidationException($"{label} wajib diisi (0 adalah nilai yang sah).");
        if (value.Value < 0m || value.Value > 100m || decimal.Round(value.Value, 4) != value.Value)
            throw new PayrollRunValidationException($"{label} harus 0 sampai 100 dengan paling banyak 4 angka di belakang koma.");
        return value.Value;
    }

    private static void RequireAmount(decimal? value, string label)
    {
        if (value is { } amount && (amount < 0m || amount >= 10_000_000_000_000_000m || decimal.Round(amount, 2) != amount))
            throw new PayrollRunValidationException($"{label} harus angka nol atau positif dengan paling banyak 2 angka di belakang koma.");
    }

    private async Task EnsureUniqueAsync(PrlBpjsProgramRate entity, Guid? replacedId, CancellationToken cancellationToken)
    {
        var others = _dbContext.PrlBpjsProgramRates.AsNoTracking()
            .Where(x => !x.IsDelete && x.Id != entity.Id && x.ProgramCode == entity.ProgramCode);

        if (await others.AnyAsync(x => x.PolicyVersion == entity.PolicyVersion, cancellationToken))
            throw new PayrollRunConflictException($"Nomor versi {entity.PolicyVersion} sudah dipakai untuk program {entity.ProgramCode}.");

        var start = entity.EffectiveStartDate;
        var end = entity.EffectiveEndDate;
        var overlap = await others
            .Where(x => x.RetiredAt == null && (replacedId == null || x.Id != replacedId)
                && (x.EffectiveEndDate == null || x.EffectiveEndDate >= start)
                && (end == null || x.EffectiveStartDate <= end))
            .OrderBy(x => x.EffectiveStartDate)
            .FirstOrDefaultAsync(cancellationToken);
        if (overlap is not null)
            throw new PayrollRunConflictException(
                $"Tarif {entity.ProgramCode} sudah ada untuk rentang {Format(overlap.EffectiveStartDate)}"
                + $"{(overlap.EffectiveEndDate.HasValue ? " sampai " + Format(overlap.EffectiveEndDate.Value) : " dan seterusnya")} (versi {overlap.PolicyVersion}).");
    }

    private Task<bool> IsUsedAsync(Guid rateId, CancellationToken cancellationToken)
    {
        // Rincian iuran per program pada snapshot menyimpan RateId (PAY-BE-FIX-045); kolom jsonb dicari dengan containment.
        var reference = JsonSerializer.Serialize(new { Contributions = new[] { new { RateId = rateId } } });
        return _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .AnyAsync(x => !x.IsDelete && x.InsuranceSnapshotJson != null && EF.Functions.JsonContains(x.InsuranceSnapshotJson, reference)
                && x.PayrollRun != null && !x.PayrollRun.IsDelete && LockingRunStatuses.Contains(x.PayrollRun.RunStatus), cancellationToken);
    }

    private async Task EnsureNotUsedAsync(PrlBpjsProgramRate entity, string refusedAction, CancellationToken cancellationToken)
    {
        if (await IsUsedAsync(entity.Id, cancellationToken))
            throw new PayrollRunConflictException($"Versi {entity.PolicyVersion} sudah dipakai payroll run sehingga tidak dapat {refusedAction}.");
    }

    private static void Touch(PrlBpjsProgramRate entity, Guid actorUserId)
    {
        entity.UpdateDateTime = DateTime.UtcNow;
        entity.UpdateBy = actorUserId;
    }

    private static string Format(DateOnly date) => date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

    private async Task<PayrollBpjsRateResponse> ToDetailAsync(
        PrlBpjsProgramRate entity, PayrollBpjsRateCaller caller, CancellationToken cancellationToken)
    {
        var used = await IsUsedAsync(entity.Id, cancellationToken);
        var retired = entity.RetiredAt.HasValue;
        var response = ToResponse(entity);
        response.IsUsed = used;
        response.Actions = new PayrollBpjsRateActionsResponse
        {
            CanUpdate = caller.CanUpdate && !used && !retired,
            CanRevise = caller.CanCreate && !retired,
            CanRetire = caller.CanRetire && !retired,
            CanDelete = caller.CanDelete && !used
        };
        return response;
    }

    private static PayrollBpjsRateResponse ToResponse(PrlBpjsProgramRate x)
    {
        var today = Today;
        return new PayrollBpjsRateResponse
        {
            Id = x.Id,
            ProgramCode = x.ProgramCode,
            ProgramLabel = PayrollBpjsPrograms.Label(x.ProgramCode),
            PolicyVersion = x.PolicyVersion,
            EmployerRatePercent = x.EmployerRatePercent,
            EmployeeRatePercent = x.EmployeeRatePercent,
            WageFloorAmount = x.WageFloorAmount,
            WageCapAmount = x.WageCapAmount,
            JkkRiskLevel = x.JkkRiskLevel,
            LegalBasis = x.LegalBasis,
            EffectiveStartDate = x.EffectiveStartDate,
            EffectiveEndDate = x.EffectiveEndDate,
            Status = x.RetiredAt.HasValue ? PayrollBpjsRateStatuses.Retired
                : x.EffectiveStartDate > today ? PayrollBpjsRateStatuses.Scheduled
                : x.EffectiveEndDate.HasValue && x.EffectiveEndDate.Value < today ? PayrollBpjsRateStatuses.Expired
                : PayrollBpjsRateStatuses.Active,
            StatusReason = x.StatusReason,
            RowVersion = PayrollVersionToken.From(x.CreateDateTime, x.UpdateDateTime)
        };
    }

    private Task AuditAsync(string action, string message, PrlBpjsProgramRate entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, message, new
        {
            entity.Id,
            entity.ProgramCode,
            entity.PolicyVersion,
            entity.EffectiveStartDate,
            entity.EffectiveEndDate,
            ActorUserId = actorUserId
        });
}
