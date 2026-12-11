using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

/// <summary>
/// Register setoran pajak: catat, batalkan, daftar, detail, dan opsi rekening sumber (BE-FIN-159, FIN-DES-151..155,
/// FIN-API-1.15, FIN-VAL-331..343). Setoran tidak pernah diubah atau dihapus (FIN-DES-153): yang keliru dibatalkan
/// lalu dicatat ulang. Layanan ini tidak menerbitkan kejadian akuntansi; Accounting membaca register lewat
/// <c>FinanceTaxDepositSource</c> (menunggu Lampiran A).
/// </summary>
public sealed class FinanceTaxDepositService
{
    private const string LogCategory = "Corporate.FinanceManagement.Tax";
    private const int MaxPageSize = 100;
    private const int MaxOptions = 50;
    private const string StatusActive = "ACTIVE";
    private const string StatusCancelled = "CANCELLED";
    private const string StatusAll = "ALL";

    private static readonly Regex NtpnPattern = new(@"^[A-Z0-9]{16}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly ApplicationDbContext _dbContext;
    private readonly IFinanceTaxDepositNumberGenerator _numberGenerator;
    private readonly LoggerService _loggerService;

    public FinanceTaxDepositService(
        ApplicationDbContext dbContext,
        IFinanceTaxDepositNumberGenerator numberGenerator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _numberGenerator = numberGenerator;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // Baca
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<TaxDepositListItem>> ListAsync(TaxDepositQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize <= 0 ? 20 : query.PageSize, 1, MaxPageSize);

        var rows = _dbContext.FinTaxDeposits.AsNoTracking().Where(x => !x.IsDelete);

        if (!string.IsNullOrWhiteSpace(query.PeriodCode))
        {
            var (year, month) = FinanceTaxPeriod.Parse(query.PeriodCode);
            rows = rows.Where(x => x.TaxPeriodYear == year && x.TaxPeriodMonth == month);
        }

        if (!string.IsNullOrWhiteSpace(query.DepositTaxType))
        {
            var type = NormalizeType(query.DepositTaxType);
            rows = rows.Where(x => x.DepositTaxType == type);
        }

        var status = string.IsNullOrWhiteSpace(query.Status) ? StatusAll : query.Status.Trim().ToUpperInvariant();
        switch (status)
        {
            case StatusAll: break;
            case StatusActive: rows = rows.Where(x => !x.IsCancel); break;
            case StatusCancelled: rows = rows.Where(x => x.IsCancel); break;
            default: throw new TaxDepositBadRequestException("Status harus ACTIVE, CANCELLED, atau ALL.");
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{EscapeLike(query.Search.Trim())}%";
            rows = rows.Where(x => EF.Functions.ILike(x.DepositNumber, pattern, "\\")
                                   || EF.Functions.ILike(x.Ntpn, pattern, "\\"));
        }

        var total = await rows.CountAsync(cancellationToken);
        var page = await rows
            .Include(x => x.SourceBankAccount).ThenInclude(b => b!.Bank)
            .OrderByDescending(x => x.DepositDate)
            .ThenByDescending(x => x.CreateDateTime)
            .ThenBy(x => x.DepositNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var names = await GetUserNamesAsync(page.Select(x => x.CreateBy), cancellationToken);

        return new PagedResult<TaxDepositListItem>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = page.Select(x => MapListItem(x, names)).ToList(),
        };
    }

    public async Task<TaxDepositDetail> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await _dbContext.FinTaxDeposits.AsNoTracking()
            .Include(x => x.SourceBankAccount).ThenInclude(b => b!.Bank)
            .Include(x => x.LegalEntity)
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Setoran pajak tidak ditemukan.");

        return await MapDetailAsync(entity, cancellationToken);
    }

    /// <summary>Rekening bank aktif untuk form catat. Nomor rekening utuh tidak dikirim.</summary>
    public async Task<List<TaxSourceBankAccountOption>> GetSourceBankAccountOptionsAsync(
        string? search, CancellationToken cancellationToken)
    {
        var accounts = _dbContext.MstBankAccounts
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{EscapeLike(search.Trim())}%";
            accounts = accounts.Where(x => EF.Functions.ILike(x.AccountName, pattern, "\\")
                                           || (x.Bank != null && EF.Functions.ILike(x.Bank.BankName, pattern, "\\")));
        }

        var rows = await accounts
            .Include(x => x.Bank)
            .OrderBy(x => x.Bank!.BankName)
            .ThenBy(x => x.AccountName)
            .Take(MaxOptions)
            .ToListAsync(cancellationToken);

        return rows.Select(x => new TaxSourceBankAccountOption
        {
            Value = x.Id,
            Label = BuildAccountLabel(x.Bank?.BankName, x.AccountName, x.AccountNumber),
            BankName = x.Bank?.BankName,
            AccountName = x.AccountName,
        }).ToList();
    }

    // ------------------------------------------------------------------------------------
    // Catat
    // ------------------------------------------------------------------------------------

    public async Task<TaxDepositDetail> CreateAsync(
        CreateTaxDepositRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        // FIN-VAL-331..336, 343: isian sah sebelum menyentuh database.
        var type = NormalizeType(request.DepositTaxType);
        var (year, month) = FinanceTaxPeriod.Parse(request.PeriodCode);

        if (request.DepositDate is null)
            throw new TaxDepositBadRequestException("Tanggal setor wajib diisi.");
        var depositDate = request.DepositDate.Value;
        if (depositDate > FinanceBusinessDate.Today())
            throw new TaxDepositBadRequestException("Tanggal setor tidak boleh melewati hari ini.");
        if (depositDate < new DateOnly(year, month, 1))
            throw new TaxDepositBadRequestException("Tanggal setor tidak boleh sebelum masa pajak yang disetor.");

        var ntpn = NormalizeNtpn(request.Ntpn);

        if (request.Amount <= 0m || decimal.Truncate(request.Amount) != request.Amount)
            throw new TaxDepositBadRequestException("Nominal setoran harus lebih dari nol dan tanpa sen.");

        var notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        if (notes is { Length: > 500 })
            throw new TaxDepositBadRequestException("Keterangan paling panjang 500 karakter.");

        // FIN-VAL-337: rekening sumber harus ada dan aktif.
        var bankAccountExists = await _dbContext.MstBankAccounts
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.SourceBankAccountId && !x.IsDelete && x.IsActive, cancellationToken);
        if (!bankAccountExists)
            throw new TaxDepositValidationException("Rekening bank sumber tidak ditemukan atau sudah tidak aktif.");

        // FIN-VAL-338: badan hukum diisi server dari badan hukum utama; tidak pernah dari klien.
        var legalEntityId = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_dbContext, cancellationToken);
        if (legalEntityId is null)
        {
            var failure = await AccountingLegalEntityGuard.PeriksaAsync<object>(_dbContext, cancellationToken);
            throw new TaxDepositConflictException(failure?.Message ?? AccountingLegalEntityGuard.PesanTanpaDefault);
        }

        // FIN-VAL-339: NTPN tidak boleh ganda di antara setoran aktif untuk jenis, masa, dan badan hukum yang sama.
        var duplicate = await _dbContext.FinTaxDeposits.AsNoTracking().AnyAsync(x =>
            !x.IsDelete && !x.IsCancel
            && x.LegalEntityId == legalEntityId.Value
            && x.DepositTaxType == type
            && x.TaxPeriodYear == year && x.TaxPeriodMonth == month
            && x.Ntpn == ntpn, cancellationToken);
        if (duplicate) throw DuplicateNtpn();

        var entity = new FinTaxDeposit
        {
            Id = Guid.NewGuid(),
            DepositNumber = await _numberGenerator.GenerateAsync(actorUserId, cancellationToken),
            LegalEntityId = legalEntityId.Value,
            DepositTaxType = type,
            TaxPeriodYear = year,
            TaxPeriodMonth = (short)month,
            DepositDate = depositDate,
            Ntpn = ntpn,
            Amount = request.Amount,
            SourceBankAccountId = request.SourceBankAccountId,
            Notes = notes,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = DateTime.UtcNow,
        };

        _dbContext.FinTaxDeposits.Add(entity);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "UX_FinTaxDeposit_ActiveNtpn"))
        {
            // Dua pencatatan serentak dengan NTPN sama: indeks unik parsial menjadi penjaga terakhir.
            throw DuplicateNtpn(exception);
        }

        await AuditAsync("Created", entity.Id, actorUserId, new
        {
            entity.DepositNumber,
            entity.DepositTaxType,
            PeriodCode = FinanceTaxPeriod.Format(entity.TaxPeriodYear, entity.TaxPeriodMonth),
            entity.DepositDate,
            entity.Amount,
        });

        return await GetAsync(entity.Id, cancellationToken);
    }

    // ------------------------------------------------------------------------------------
    // Batal
    // ------------------------------------------------------------------------------------

    public async Task<TaxDepositDetail> CancelAsync(
        Guid id, CancelTaxDepositRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var reason = request.Reason?.Trim() ?? string.Empty;
        if (reason.Length is < 10 or > 500)
            throw new TaxDepositBadRequestException("Alasan pembatalan minimal 10 karakter.");

        var entity = await _dbContext.FinTaxDeposits
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Setoran pajak tidak ditemukan.");

        if (entity.IsCancel)
            throw new TaxDepositConflictException("Setoran ini sudah dibatalkan.");
        if (request.ExpectedRowVersion == Guid.Empty || request.ExpectedRowVersion != entity.RowVersion)
            throw Stale();

        var now = DateTime.UtcNow;
        entity.IsCancel = true;
        entity.CancelDateTime = now;
        entity.CancelBy = actorUserId;
        entity.CancelReason = reason;
        entity.UpdateDateTime = now;
        entity.UpdateBy = actorUserId;
        entity.RowVersion = Guid.NewGuid();

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw Stale(exception);
        }

        await AuditAsync("Cancelled", entity.Id, actorUserId, new
        {
            entity.DepositNumber,
            entity.DepositTaxType,
            PeriodCode = FinanceTaxPeriod.Format(entity.TaxPeriodYear, entity.TaxPeriodMonth),
            entity.Amount,
            Reason = reason,
        });

        return await GetAsync(entity.Id, cancellationToken);
    }

    // ------------------------------------------------------------------------------------
    // Pembantu
    // ------------------------------------------------------------------------------------

    private static string NormalizeType(string? value)
    {
        var code = value?.Trim().ToUpperInvariant();
        if (!FinTaxDepositTypes.IsKnown(code))
            throw new TaxDepositBadRequestException("Jenis pajak tidak dikenal.");
        return code!;
    }

    /// <summary>Spasi dibuang, huruf dibesarkan, lalu harus tepat 16 huruf atau angka (FIN-VAL-335).</summary>
    private static string NormalizeNtpn(string? value)
    {
        var normalized = new string((value ?? string.Empty).Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
        if (!NtpnPattern.IsMatch(normalized))
            throw new TaxDepositBadRequestException("NTPN harus 16 karakter huruf atau angka.");
        return normalized;
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    /// <summary>Nama bank + empat digit terakhir rekening; nomor utuh tidak pernah keluar dari layanan ini.</summary>
    private static string BuildAccountLabel(string? bankName, string accountName, string accountNumber)
    {
        var digits = new string(accountNumber.Where(char.IsLetterOrDigit).ToArray());
        var last4 = digits.Length <= 4 ? digits : digits[^4..];
        var bank = string.IsNullOrWhiteSpace(bankName) ? accountName : bankName;
        return string.IsNullOrEmpty(last4) ? bank : $"{bank} ****{last4}";
    }

    private static bool IsUniqueViolation(DbUpdateException exception, string constraintName) =>
        exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg
        && string.Equals(pg.ConstraintName, constraintName, StringComparison.Ordinal);

    private static TaxDepositConflictException DuplicateNtpn(Exception? inner = null) =>
        new("NTPN ini sudah tercatat untuk jenis dan masa pajak yang sama.", inner);

    private static TaxDepositConflictException Stale(Exception? inner = null) =>
        new("Data setoran sudah berubah. Muat ulang lalu coba lagi.", inner);

    private async Task<Dictionary<Guid, string?>> GetUserNamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var distinct = ids.Where(x => x != Guid.Empty).Distinct().ToList();
        if (distinct.Count == 0) return new Dictionary<Guid, string?>();

        return await _dbContext.Users.AsNoTracking()
            .Where(u => distinct.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode, cancellationToken);
    }

    private static string? LookupName(IReadOnlyDictionary<Guid, string?> names, Guid id) =>
        id != Guid.Empty && names.TryGetValue(id, out var name) ? name : null;

    private static TaxDepositListItem MapListItem(FinTaxDeposit x, IReadOnlyDictionary<Guid, string?> names)
    {
        var item = new TaxDepositListItem();
        FillListItem(item, x, names);
        return item;
    }

    private static void FillListItem(TaxDepositListItem item, FinTaxDeposit x, IReadOnlyDictionary<Guid, string?> names)
    {
        item.Id = x.Id;
        item.DepositNumber = x.DepositNumber;
        item.DepositTaxType = x.DepositTaxType;
        item.DepositTaxTypeLabel = FinTaxDepositTypes.GetLabel(x.DepositTaxType);
        item.PeriodCode = FinanceTaxPeriod.Format(x.TaxPeriodYear, x.TaxPeriodMonth);
        item.DepositDate = x.DepositDate;
        item.Ntpn = x.Ntpn;
        item.Amount = x.Amount;
        item.SourceBankAccountLabel = x.SourceBankAccount is null
            ? string.Empty
            : BuildAccountLabel(x.SourceBankAccount.Bank?.BankName, x.SourceBankAccount.AccountName, x.SourceBankAccount.AccountNumber);
        item.Status = x.IsCancel ? StatusCancelled : StatusActive;
        item.CreatedAt = x.CreateDateTime;
        item.CreatedByName = LookupName(names, x.CreateBy);
    }

    private async Task<TaxDepositDetail> MapDetailAsync(FinTaxDeposit x, CancellationToken cancellationToken)
    {
        var names = await GetUserNamesAsync([x.CreateBy, x.CancelBy], cancellationToken);
        var detail = new TaxDepositDetail
        {
            LegalEntityName = x.LegalEntity?.LegalEntityName ?? string.Empty,
            Notes = x.Notes,
            CancelReason = x.CancelReason,
            CancelledAt = x.IsCancel ? x.CancelDateTime : null,
            CancelledByName = x.IsCancel ? LookupName(names, x.CancelBy) : null,
            RowVersion = x.RowVersion,
        };
        FillListItem(detail, x, names);
        return detail;
    }

    /// <summary>Jejak audit tanpa nomor rekening (permission-audit-matrix: nomor, jenis, masa, nominal, pelaku).</summary>
    private Task AuditAsync(string action, Guid entityId, Guid actorUserId, object details) =>
        _loggerService.AuditAsync(LogCategory, $"FinanceTaxDeposit.{action}",
            $"Setoran pajak dicatat. EntityId={entityId} ActorUserId={actorUserId}",
            new { EntityId = entityId, ActorUserId = actorUserId, Details = details });
}

/// <summary>Isian tidak sah → 400.</summary>
public sealed class TaxDepositBadRequestException(string message) : Exception(message);

/// <summary>Rekening sumber tidak sah → 422.</summary>
public sealed class TaxDepositValidationException(string message) : Exception(message);

/// <summary>Bentrok keadaan data (badan hukum utama, NTPN ganda, sudah batal, data berubah) → 409.</summary>
public sealed class TaxDepositConflictException(string message, Exception? innerException = null) : Exception(message, innerException);
