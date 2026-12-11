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
public sealed record PayrollBpjsMembershipCaller(bool CanUpdate, bool CanDelete);

/// <summary>
/// Kepesertaan BPJS per orang dan program (PrlBpjsMembership). Masa dua catatan program yang sama pada satu orang tidak boleh beririsan.
/// Catatan yang sudah dipakai payroll run yang diajukan atau sesudahnya tidak dapat diubah atau dihapus; perubahannya dilakukan dengan
/// mengakhiri catatan itu lalu membuat catatan baru. Nomor kepesertaan dan nominal tidak pernah ditulis ke log.
/// </summary>
public sealed class PayrollBpjsMembershipService
{
    private const string LogCategory = "Corporate.PayrollManagement.BpjsMembership";

    private static readonly string[] LockingRunStatuses =
    {
        PayrollRunStatuses.Submitted, PayrollRunStatuses.Approved, PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid,
        PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed, PayrollRunStatuses.Reversed
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public PayrollBpjsMembershipService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    private static string LockKey(Guid workforceProfileId) => $"PAYROLL_BPJS_MEMBERSHIP_{workforceProfileId:N}";

    public static PayrollBpjsMembershipMetadataResponse Metadata() => new()
    {
        ProgramOptions = PayrollBpjsPrograms.All
            .Select(x => new PayrollBpjsOptionResponse { Value = x, Label = PayrollBpjsPrograms.Label(x) }).ToList(),
        ParticipationStatusOptions = PayrollBpjsParticipationStatuses.All
            .Select(x => new PayrollBpjsOptionResponse { Value = x, Label = PayrollBpjsParticipationStatuses.Label(x) }).ToList()
    };

    public async Task<PayrollBpjsMembershipListResponse> ListAsync(
        Guid workforceProfileId, PayrollBpjsMembershipCaller caller, CancellationToken cancellationToken)
    {
        await EnsureWorkforceAsync(workforceProfileId, cancellationToken);

        var rows = await _dbContext.PrlBpjsMemberships.AsNoTracking()
            .Where(x => !x.IsDelete && x.WorkforceProfileId == workforceProfileId)
            .OrderBy(x => x.ProgramCode).ThenByDescending(x => x.EffectiveStartDate)
            .ToListAsync(cancellationToken);

        var items = new List<PayrollBpjsMembershipResponse>(rows.Count);
        foreach (var row in rows) items.Add(await ToResponseAsync(row, caller, cancellationToken));

        var today = Today;
        var legacy = await _dbContext.PrlInsurances.AsNoTracking()
            .Where(x => !x.IsDelete && x.WorkforceProfileId == workforceProfileId)
            .Select(x => new { x.BpjsKesehatanNumber, x.BpjsKetenagakerjaanNumber })
            .FirstOrDefaultAsync(cancellationToken);

        return new PayrollBpjsMembershipListResponse
        {
            WorkforceProfileId = workforceProfileId,
            Items = items,
            UnrecordedPrograms = PayrollBpjsPrograms.All
                .Where(program => !rows.Any(x => x.ProgramCode == program && x.EffectiveStartDate <= today
                    && (x.EffectiveEndDate == null || x.EffectiveEndDate >= today)))
                .ToList(),
            LegacyHealthNumber = legacy?.BpjsKesehatanNumber,
            LegacyEmploymentNumber = legacy?.BpjsKetenagakerjaanNumber
        };
    }

    public Task<PayrollBpjsMembershipResponse> CreateAsync(
        Guid workforceProfileId, SavePayrollBpjsMembershipRequest request, Guid actorUserId, PayrollBpjsMembershipCaller caller,
        CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey(workforceProfileId), async () =>
        {
            await EnsureWorkforceAsync(workforceProfileId, cancellationToken);
            var entity = new PrlBpjsMembership
            {
                WorkforceProfileId = workforceProfileId, CreateDateTime = DateTime.UtcNow, CreateBy = actorUserId
            };
            Apply(entity, request);
            await EnsureNoOverlapAsync(entity, cancellationToken);
            _dbContext.PrlBpjsMemberships.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsMembership.Create", "Mencatat kepesertaan BPJS.", entity, actorUserId);
            return await ToResponseAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    public Task<PayrollBpjsMembershipResponse> UpdateAsync(
        Guid workforceProfileId, Guid id, UpdatePayrollBpjsMembershipRequest request, Guid actorUserId,
        PayrollBpjsMembershipCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey(workforceProfileId), async () =>
        {
            var entity = await LoadAsync(workforceProfileId, id, cancellationToken);
            PayrollVersionToken.EnsureMatches(request.ExpectedRowVersion, entity.CreateDateTime, entity.UpdateDateTime, "Kepesertaan BPJS");
            await EnsureNotUsedAsync(entity, "diubah; akhiri kepesertaan ini lalu catat yang baru", cancellationToken);
            Apply(entity, request);
            await EnsureNoOverlapAsync(entity, cancellationToken);
            Touch(entity, actorUserId);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsMembership.Update", "Mengubah kepesertaan BPJS.", entity, actorUserId);
            return await ToResponseAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    /// <summary>Mengakhiri kepesertaan. Boleh pada catatan yang sudah dipakai, tetapi tidak mundur melewati periode yang sudah dihitung.</summary>
    public Task<PayrollBpjsMembershipResponse> EndAsync(
        Guid workforceProfileId, Guid id, EndPayrollBpjsMembershipRequest request, Guid actorUserId,
        PayrollBpjsMembershipCaller caller, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey(workforceProfileId), async () =>
        {
            var entity = await LoadAsync(workforceProfileId, id, cancellationToken);
            PayrollVersionToken.EnsureMatches(request.ExpectedRowVersion, entity.CreateDateTime, entity.UpdateDateTime, "Kepesertaan BPJS");
            if (entity.EffectiveEndDate.HasValue)
                throw new PayrollInvalidTransitionException("Kepesertaan sudah memiliki tanggal akhir.");
            if (!request.EndDate.HasValue) throw new PayrollRunValidationException("Tanggal akhir wajib diisi.");
            var reason = RequireText(request.Reason, "Alasan pengakhiran");
            var endDate = request.EndDate.Value;
            if (endDate < entity.EffectiveStartDate)
                throw new PayrollRunValidationException("Tanggal akhir tidak boleh sebelum tanggal mulai.");

            // Iuran dihitung satu bulan penuh, jadi akhir yang sah paling awal adalah awal periode terakhir yang sudah memakainya.
            var lastUsedPeriodStart = await LastUsedPeriodStartAsync(entity, cancellationToken);
            if (lastUsedPeriodStart.HasValue && endDate < lastUsedPeriodStart.Value)
                throw new PayrollRunConflictException(
                    $"Kepesertaan sudah dipakai payroll periode yang mulai {Format(lastUsedPeriodStart.Value)}; "
                    + "tanggal akhir tidak boleh sebelum tanggal itu.");

            entity.EffectiveEndDate = endDate;
            entity.StatusReason = reason;
            Touch(entity, actorUserId);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsMembership.End", "Mengakhiri kepesertaan BPJS.", entity, actorUserId);
            return await ToResponseAsync(entity, caller, cancellationToken);
        }, cancellationToken);

    public Task<bool> DeleteAsync(Guid workforceProfileId, Guid id, Guid actorUserId, CancellationToken cancellationToken) =>
        PayrollTransactionRunner.RunAsync(_dbContext, LockKey(workforceProfileId), async () =>
        {
            var entity = await LoadAsync(workforceProfileId, id, cancellationToken);
            await EnsureNotUsedAsync(entity, "dihapus; akhiri bila tidak berlaku lagi", cancellationToken);
            entity.IsDelete = true;
            entity.DeleteDateTime = DateTime.UtcNow;
            entity.DeleteBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await AuditAsync("BpjsMembership.Delete", "Menghapus kepesertaan BPJS.", entity, actorUserId);
            return true;
        }, cancellationToken);

    // ------------------------------------------------------------------------------------------------------------------------

    private async Task EnsureWorkforceAsync(Guid workforceProfileId, CancellationToken cancellationToken)
    {
        if (!await _dbContext.MstWorkforceProfiles.AsNoTracking()
                .AnyAsync(x => x.Id == workforceProfileId && !x.IsDelete, cancellationToken))
            throw new KeyNotFoundException("Data tenaga kerja tidak ditemukan.");
    }

    private async Task<PrlBpjsMembership> LoadAsync(Guid workforceProfileId, Guid id, CancellationToken cancellationToken) =>
        await _dbContext.PrlBpjsMemberships
            .FirstOrDefaultAsync(x => x.Id == id && x.WorkforceProfileId == workforceProfileId && !x.IsDelete, cancellationToken)
        ?? throw new KeyNotFoundException("Kepesertaan BPJS tidak ditemukan.");

    private static void Apply(PrlBpjsMembership entity, SavePayrollBpjsMembershipRequest request)
    {
        var program = request.ProgramCode?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!PayrollBpjsPrograms.All.Contains(program)) throw new PayrollRunValidationException("Program BPJS tidak dikenali.");
        var status = request.ParticipationStatus?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!PayrollBpjsParticipationStatuses.All.Contains(status))
            throw new PayrollRunValidationException("Status kepesertaan tidak dikenali.");

        if (!request.EffectiveStartDate.HasValue) throw new PayrollRunValidationException("Tanggal mulai wajib diisi.");
        if (request.EffectiveEndDate.HasValue && request.EffectiveEndDate.Value < request.EffectiveStartDate.Value)
            throw new PayrollRunValidationException("Tanggal akhir tidak boleh sebelum tanggal mulai.");

        var number = OptionalText(request.MembershipNumber, 50, "Nomor kepesertaan");
        var statusReason = OptionalText(request.StatusReason, 500, "Alasan");
        var overrideReason = OptionalText(request.OverrideReason, 500, "Alasan nominal khusus");
        var hasOverride = request.EmployerAmountOverride.HasValue || request.EmployeeAmountOverride.HasValue;

        if (status == PayrollBpjsParticipationStatuses.Enrolled)
        {
            RequireAmount(request.RegisteredWageAmount, "Upah terdaftar");
            if (request.RegisteredWageAmount == 0m)
                throw new PayrollRunValidationException("Upah terdaftar harus lebih besar dari 0; kosongkan bila tidak ada.");
            RequireAmount(request.EmployerAmountOverride, "Nominal khusus perusahaan");
            RequireAmount(request.EmployeeAmountOverride, "Nominal khusus pekerja");
            if (!PayrollBpjsPrograms.HasEmployeeShare(program) && request.EmployeeAmountOverride is > 0m)
                throw new PayrollRunValidationException("JKK dan JKM seluruhnya ditanggung perusahaan; nominal khusus pekerja harus 0.");
            if (hasOverride && overrideReason is null)
                throw new PayrollRunValidationException("Alasan nominal khusus wajib diisi.");
        }
        else
        {
            if (statusReason is null)
                throw new PayrollRunValidationException("Alasan tidak ikut atau dikecualikan wajib diisi.");
            if (hasOverride || request.RegisteredWageAmount.HasValue)
                throw new PayrollRunValidationException("Yang tidak ikut tidak memiliki upah terdaftar atau nominal khusus.");
        }

        entity.ProgramCode = program;
        entity.ParticipationStatus = status;
        entity.MembershipNumber = number;
        entity.EffectiveStartDate = request.EffectiveStartDate.Value;
        entity.EffectiveEndDate = request.EffectiveEndDate;
        entity.RegisteredWageAmount = request.RegisteredWageAmount;
        entity.EmployerAmountOverride = request.EmployerAmountOverride;
        entity.EmployeeAmountOverride = request.EmployeeAmountOverride;
        entity.OverrideReason = hasOverride ? overrideReason : null;
        entity.StatusReason = statusReason;
    }

    private static string? OptionalText(string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var text = value.Trim();
        if (text.Length > maxLength) throw new PayrollRunValidationException($"{label} maksimal {maxLength} karakter.");
        return text;
    }

    private static string RequireText(string? value, string label) =>
        OptionalText(value, 500, label) ?? throw new PayrollRunValidationException($"{label} wajib diisi.");

    private static void RequireAmount(decimal? value, string label)
    {
        if (value is { } amount && (amount < 0m || amount >= 10_000_000_000_000_000m || decimal.Round(amount, 2) != amount))
            throw new PayrollRunValidationException($"{label} harus angka nol atau positif dengan paling banyak 2 angka di belakang koma.");
    }

    private async Task EnsureNoOverlapAsync(PrlBpjsMembership entity, CancellationToken cancellationToken)
    {
        var start = entity.EffectiveStartDate;
        var end = entity.EffectiveEndDate;
        var overlap = await _dbContext.PrlBpjsMemberships.AsNoTracking()
            .Where(x => !x.IsDelete && x.Id != entity.Id && x.WorkforceProfileId == entity.WorkforceProfileId
                && x.ProgramCode == entity.ProgramCode
                && (x.EffectiveEndDate == null || x.EffectiveEndDate >= start)
                && (end == null || x.EffectiveStartDate <= end))
            .OrderBy(x => x.EffectiveStartDate)
            .FirstOrDefaultAsync(cancellationToken);
        if (overlap is not null)
            throw new PayrollRunConflictException(
                $"Kepesertaan {entity.ProgramCode} sudah ada untuk rentang {Format(overlap.EffectiveStartDate)}"
                + $"{(overlap.EffectiveEndDate.HasValue ? " sampai " + Format(overlap.EffectiveEndDate.Value) : " dan seterusnya")}. "
                + "Akhiri catatan itu lebih dulu.");
    }

    /// <summary>Baris payroll run terkunci yang rincian iurannya merujuk catatan ini (PAY-BE-FIX-045: Contributions[].MembershipId).</summary>
    private IQueryable<PrlPayrollRunEmployee> UsedBy(PrlBpjsMembership entity)
    {
        var reference = JsonSerializer.Serialize(new { Contributions = new[] { new { MembershipId = entity.Id } } });
        return _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(x => !x.IsDelete && x.WorkforceProfileId == entity.WorkforceProfileId && x.InsuranceSnapshotJson != null
                && EF.Functions.JsonContains(x.InsuranceSnapshotJson, reference)
                && x.PayrollRun != null && !x.PayrollRun.IsDelete && LockingRunStatuses.Contains(x.PayrollRun.RunStatus));
    }

    private async Task EnsureNotUsedAsync(PrlBpjsMembership entity, string refusedAction, CancellationToken cancellationToken)
    {
        if (await UsedBy(entity).AnyAsync(cancellationToken))
            throw new PayrollRunConflictException($"Kepesertaan sudah dipakai payroll run sehingga tidak dapat {refusedAction}.");
    }

    private async Task<DateOnly?> LastUsedPeriodStartAsync(PrlBpjsMembership entity, CancellationToken cancellationToken)
    {
        var last = await UsedBy(entity)
            .Select(x => (DateTime?)x.PayrollRun!.PeriodStartDateSnapshot)
            .MaxAsync(cancellationToken);
        return last.HasValue ? DateOnly.FromDateTime(last.Value) : null;
    }

    private static void Touch(PrlBpjsMembership entity, Guid actorUserId)
    {
        entity.UpdateDateTime = DateTime.UtcNow;
        entity.UpdateBy = actorUserId;
    }

    private static string Format(DateOnly date) => date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

    private async Task<PayrollBpjsMembershipResponse> ToResponseAsync(
        PrlBpjsMembership x, PayrollBpjsMembershipCaller caller, CancellationToken cancellationToken)
    {
        var used = await UsedBy(x).AnyAsync(cancellationToken);
        return new PayrollBpjsMembershipResponse
        {
            Id = x.Id,
            WorkforceProfileId = x.WorkforceProfileId,
            ProgramCode = x.ProgramCode,
            ProgramLabel = PayrollBpjsPrograms.Label(x.ProgramCode),
            ParticipationStatus = x.ParticipationStatus,
            ParticipationStatusLabel = PayrollBpjsParticipationStatuses.Label(x.ParticipationStatus),
            MembershipNumber = x.MembershipNumber,
            EffectiveStartDate = x.EffectiveStartDate,
            EffectiveEndDate = x.EffectiveEndDate,
            RegisteredWageAmount = x.RegisteredWageAmount,
            EmployerAmountOverride = x.EmployerAmountOverride,
            EmployeeAmountOverride = x.EmployeeAmountOverride,
            OverrideReason = x.OverrideReason,
            StatusReason = x.StatusReason,
            IsUsed = used,
            RowVersion = PayrollVersionToken.From(x.CreateDateTime, x.UpdateDateTime),
            Actions = new PayrollBpjsMembershipActionsResponse
            {
                CanUpdate = caller.CanUpdate && !used,
                CanEnd = caller.CanUpdate && !x.EffectiveEndDate.HasValue,
                CanDelete = caller.CanDelete && !used
            }
        };
    }

    // Nomor kepesertaan dan nominal sengaja tidak ikut dicatat.
    private Task AuditAsync(string action, string message, PrlBpjsMembership entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, message, new
        {
            entity.Id,
            entity.WorkforceProfileId,
            entity.ProgramCode,
            entity.ParticipationStatus,
            entity.EffectiveStartDate,
            entity.EffectiveEndDate,
            ActorUserId = actorUserId
        });
}
