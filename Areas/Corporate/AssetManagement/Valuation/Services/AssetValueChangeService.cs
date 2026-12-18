using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed partial class AssetValueChangeService
{
    public const string DocumentType = "AstValueChangeRequest";
    public const string PermissionResource = "AssetValueChange";
    public const string CreateAction = "Create";
    public const string ApproveAction = "Approve";
    private const string OpenRequestIndexName = "IX_AstValueChangeRequest_OpenPerAsset";
    private const string LogCategory = "Corporate.AssetManagement.Valuation";
    private const string ImpairmentSourcePrefix = "IMP:";
    private const string FirstSourceVersion = "1";
    private const int MaxReasonLength = 1000;
    private const int MaxDecisionReasonLength = 500;
    private const int MaxHistoryReasonLength = 500;
    private const int MaxInvoiceNumberLength = 60;
    private const int MaxNoteLength = 500;

    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    private readonly ApplicationDbContext _context;
    private readonly AssetEntityResolver _entityResolver;
    private readonly AssetValuationParameterQueryService _parameterQuery;
    private readonly AssetSubledgerSetupService _subledgerService;
    private readonly AssetAccountingEventService _accountingEvents;
    private readonly AssetNumberingService _numberingService;
    private readonly AssetHistoryService _historyService;
    private readonly AssetAttachmentService _attachmentService;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly LoggerService _loggerService;
    private ValueChangePermissions? _permissions;

    public AssetValueChangeService(
        ApplicationDbContext context,
        AssetEntityResolver entityResolver,
        AssetValuationParameterQueryService parameterQuery,
        AssetSubledgerSetupService subledgerService,
        AssetAccountingEventService accountingEvents,
        AssetNumberingService numberingService,
        AssetHistoryService historyService,
        AssetAttachmentService attachmentService,
        AccessPermissionService accessPermissionService,
        IHttpContextAccessor httpContextAccessor,
        LoggerService loggerService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _entityResolver = entityResolver ?? throw new ArgumentNullException(nameof(entityResolver));
        _parameterQuery = parameterQuery ?? throw new ArgumentNullException(nameof(parameterQuery));
        _subledgerService = subledgerService ?? throw new ArgumentNullException(nameof(subledgerService));
        _accountingEvents = accountingEvents ?? throw new ArgumentNullException(nameof(accountingEvents));
        _numberingService = numberingService ?? throw new ArgumentNullException(nameof(numberingService));
        _historyService = historyService ?? throw new ArgumentNullException(nameof(historyService));
        _attachmentService = attachmentService ?? throw new ArgumentNullException(nameof(attachmentService));
        _accessPermissionService = accessPermissionService ?? throw new ArgumentNullException(nameof(accessPermissionService));
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
    }

    public async Task<ValueChangeResponse> CreateAsync(ValueChangeCreateRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureActor(actorUserId);

        if (request.AssetId is not { } assetId || assetId == Guid.Empty)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.ValueChangeAssetRequired);
        }

        if (request.ChangeType is not { } changeType || !Enum.IsDefined(changeType))
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.ValueChangeTypeRequired);
        }

        var reason = RequiredText(request.Reason, MaxReasonLength, AssetValuationMessages.ValueChangeReasonFormat);
        var invoiceNumber = string.IsNullOrWhiteSpace(request.InvoiceNumber) ? null : request.InvoiceNumber.Trim();
        if (invoiceNumber is { Length: > MaxInvoiceNumberLength })
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.Field,
                string.Format(Indonesian, AssetValuationMessages.InvoiceNumberLengthFormat, MaxInvoiceNumberLength));
        }

        if (request.Evidence is not { Length: > 0 } || (changeType == ValueChangeType.PerbaikanBesar && invoiceNumber == null))
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.ValueChangeEvidence, AssetValuationMessages.ValueChangeEvidence);
        }

        var input = ValueChangeCalculator.Normalize(new ValueChangeInput(
            changeType,
            request.Amount,
            request.AdditionalLifeMonths,
            request.NewUsefulLifeMonths,
            request.NewResidualValue));
        ValueChangeCalculator.ValidateInput(input);

        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var created = await InTransactionAsync(async () =>
        {
            var asset = await FindAssetAsync(assetId, entity.LegalEntityId, cancellationToken);
            var book = await LockBookAsync(assetId, cancellationToken);
            if (book == null || asset.RecordStatus != AssetRecordStatus.Terdaftar)
            {
                throw AssetManagementException.Conflict(AssetValuationErrorCodes.ValueChangeNoBook, AssetValuationMessages.ValueChangeNoBook);
            }

            await EnsureNoOpenRequestAsync(assetId, cancellationToken);
            var effectivePeriod = await ResolveEffectivePeriodAsync(entity.LegalEntityId, cancellationToken);
            var state = await BuildStateAsync(book, asset.AssetGroupId, effectivePeriod, cancellationToken);
            ValueChangeCalculator.Apply(state, input);

            var now = DateTime.UtcNow;
            var change = new AstValueChangeRequest
            {
                AssetId = assetId,
                ChangeType = changeType,
                Amount = input.Amount,
                AdditionalLifeMonths = input.AdditionalLifeMonths,
                NewUsefulLifeMonths = input.NewUsefulLifeMonths,
                NewResidualValue = input.NewResidualValue,
                InvoiceNumber = invoiceNumber,
                Reason = reason,
                Status = ValueChangeStatus.Diajukan,
                RequestedBy = actorUserId,
                RequestedAt = now,
                CreateBy = actorUserId,
                CreateDateTime = now
            };

            var evidence = await _attachmentService.SaveAsync(request.Evidence, DocumentType, change.Id, actorUserId, cancellationToken);
            change.EvidenceAttachmentId = evidence.Id;
            change.RequestNumber = await _numberingService.AllocateDocumentNumberAsync(AssetDocumentNumberSeries.ValueChange, actorUserId, cancellationToken);
            _context.AstValueChangeRequests.Add(change);
            await SaveNewRequestAsync(cancellationToken);
            return (change.Id, change.RequestNumber);
        }, cancellationToken);

        await AuditAsync("AssetValueChange.Create",
            $"Perubahan nilai {created.RequestNumber} ({AssetValuationLabels.ValueChangeType(changeType)}) diajukan oleh {actorUserId}.");
        return await GetAsync(created.Id, actorUserId, cancellationToken);
    }

    public async Task<ValueChangeResponse> DecideAsync(Guid id, ValueChangeDecisionRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureActor(actorUserId);

        if (request.Approve is not { } approve)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.DecisionRequired);
        }

        var rowVersion = RequireRowVersion(request.RowVersion);
        var reason = approve
            ? OptionalText(request.Reason, MaxDecisionReasonLength)
            : RequiredText(request.Reason, MaxDecisionReasonLength, AssetValuationMessages.DecisionReasonFormat);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);

        var result = await InTransactionAsync(async () =>
        {
            var change = await LockRequestAsync(id, entity.LegalEntityId, cancellationToken);
            EnsureOpen(change, rowVersion);
            if (change.RequestedBy == actorUserId)
            {
                throw AssetManagementException.Forbidden(AssetValuationErrorCodes.SelfApproval, AssetValuationMessages.SelfApproval);
            }

            var now = DateTime.UtcNow;
            change.DecidedBy = actorUserId;
            change.DecidedAt = now;
            change.DecisionReason = reason;

            if (!approve)
            {
                change.Status = ValueChangeStatus.Ditolak;
                Touch(change, actorUserId, now);
                await _context.SaveChangesAsync(cancellationToken);
                return (change.RequestNumber, change.ChangeType, Approved: false);
            }

            var asset = await _context.AstAssets
                .AsNoTracking()
                .Where(x => x.Id == change.AssetId)
                .Select(x => new
                {
                    x.Id,
                    x.RecordStatus,
                    x.AssetGroupId,
                    x.CurrentOrganizationUnitId,
                    InventoryCode = x.AssetGroup!.InventoryCode
                })
                .FirstAsync(cancellationToken);
            var book = await LockBookAsync(change.AssetId, cancellationToken);
            if (book == null || asset.RecordStatus != AssetRecordStatus.Terdaftar)
            {
                throw AssetManagementException.Conflict(AssetValuationErrorCodes.ValueChangeNoBook, AssetValuationMessages.ValueChangeNoBook);
            }

            var effectivePeriod = await ResolveEffectivePeriodAsync(entity.LegalEntityId, cancellationToken);
            var state = await BuildStateAsync(book, asset.AssetGroupId, effectivePeriod, cancellationToken);
            var outcome = ValueChangeCalculator.Apply(state, ToInput(change));
            var isImpairment = change.ChangeType == ValueChangeType.PenurunanNilai;
            var costCenterId = isImpairment ? await ResolveCostCenterAsync(asset.CurrentOrganizationUnitId, cancellationToken) : null;

            book.CapitalizedCost = outcome.CapitalizedCost;
            book.AccumulatedImpairment = outcome.AccumulatedImpairment;
            book.ResidualValue = outcome.ResidualValue;
            book.UsefulLifeMonths = outcome.UsefulLifeMonths;
            book.HasEstimateOverride = outcome.HasEstimateOverride;
            book.RowVersion = Guid.NewGuid();
            book.UpdateBy = actorUserId;
            book.UpdateDateTime = now;

            var entry = new AstAssetValueEntry
            {
                AssetId = change.AssetId,
                EntryType = ValueChangeCalculator.EntryTypeOf(change.ChangeType),
                Period = effectivePeriod,
                EntryDate = now,
                CostDelta = outcome.CostDelta,
                AccumulatedDepreciationDelta = 0m,
                AccumulatedImpairmentDelta = outcome.ImpairmentDelta,
                CostCenterId = costCenterId,
                SourceDocumentType = DocumentType,
                SourceDocumentId = change.Id,
                SourceDocumentNumber = change.RequestNumber,
                Note = DescribeEntry(change, state, outcome, effectivePeriod),
                ActorUserId = actorUserId,
                CreateBy = actorUserId,
                CreateDateTime = now
            };
            _context.AstAssetValueEntries.Add(entry);

            change.Status = ValueChangeStatus.Disetujui;
            change.AppliedEntryId = entry.Id;
            Touch(change, actorUserId, now);

            if (isImpairment)
            {
                var accountingDate = FinanceBusinessDate.Today();
                await _accountingEvents.QueueAsync(new AssetAccountingEventRequest(
                    AssetAccountingEventCodes.Impairment,
                    ImpairmentSourcePrefix + change.Id,
                    FirstSourceVersion,
                    accountingDate,
                    accountingDate,
                    outcome.ImpairmentDelta,
                    costCenterId,
                    [new AssetAccountingEventComponent(asset.InventoryCode, outcome.ImpairmentDelta)],
                    null,
                    DocumentType,
                    change.Id,
                    actorUserId), cancellationToken);
            }

            _historyService.Append(new AssetHistoryEntry(
                change.AssetId,
                AssetHistoryEventType.NilaiBerubah,
                AssetSubModules.Valuation,
                actorUserId,
                ToValue: AssetValuationLabels.ValueChangeType(change.ChangeType),
                SourceDocumentType: DocumentType,
                SourceDocumentId: change.Id,
                SourceDocumentNumber: change.RequestNumber,
                Reason: Truncate(change.Reason, MaxHistoryReasonLength),
                OccurredAt: now));

            await _context.SaveChangesAsync(cancellationToken);
            return (change.RequestNumber, change.ChangeType, Approved: true);
        }, cancellationToken);

        await AuditAsync(
            result.Approved ? "AssetValueChange.Approve" : "AssetValueChange.Reject",
            $"Perubahan nilai {result.RequestNumber} ({AssetValuationLabels.ValueChangeType(result.ChangeType)}) {(result.Approved ? "disetujui" : "ditolak")} oleh {actorUserId}.");
        return await GetAsync(id, actorUserId, cancellationToken);
    }

    public async Task<ValueChangeResponse> CancelAsync(Guid id, ValueChangeDecisionRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureActor(actorUserId);
        var rowVersion = RequireRowVersion(request.RowVersion);
        var reason = RequiredText(request.Reason, MaxDecisionReasonLength, AssetValuationMessages.DecisionReasonFormat);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);

        var number = await InTransactionAsync(async () =>
        {
            var change = await LockRequestAsync(id, entity.LegalEntityId, cancellationToken);
            EnsureOpen(change, rowVersion);
            if (change.RequestedBy != actorUserId)
            {
                throw AssetManagementException.Forbidden(AssetValuationErrorCodes.NotRequester, AssetValuationMessages.NotRequester);
            }

            var now = DateTime.UtcNow;
            change.Status = ValueChangeStatus.Dibatalkan;
            change.DecidedBy = actorUserId;
            change.DecidedAt = now;
            change.DecisionReason = reason;
            Touch(change, actorUserId, now);
            await _context.SaveChangesAsync(cancellationToken);
            return change.RequestNumber;
        }, cancellationToken);

        await AuditAsync("AssetValueChange.Cancel", $"Perubahan nilai {number} dibatalkan oleh {actorUserId}.");
        return await GetAsync(id, actorUserId, cancellationToken);
    }

    private async Task<AssetRow> FindAssetAsync(Guid assetId, Guid legalEntityId, CancellationToken cancellationToken) =>
        await _context.AstAssets
            .AsNoTracking()
            .Where(x => x.Id == assetId && !x.IsDelete && x.LegalEntityId == legalEntityId)
            .Select(x => new AssetRow(x.Id, x.RecordStatus, x.AssetGroupId))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw AssetManagementException.NotFound(AssetValuationErrorCodes.NotFound, AssetValuationMessages.BookNotFound);

    private async Task<AstAssetBook?> LockBookAsync(Guid assetId, CancellationToken cancellationToken) =>
        await _context.AstAssetBooks
            .FromSqlInterpolated($"SELECT * FROM public.\"AstAssetBook\" WHERE \"AssetId\" = {assetId} AND \"IsDelete\" = false FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);

    private async Task<AstValueChangeRequest> LockRequestAsync(Guid id, Guid legalEntityId, CancellationToken cancellationToken)
    {
        var change = await _context.AstValueChangeRequests
            .FromSqlInterpolated($"SELECT * FROM public.\"AstValueChangeRequest\" WHERE \"Id\" = {id} AND \"IsDelete\" = false FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw RequestNotFound();
        var assetId = change.AssetId;
        if (!await _context.AstAssets.AsNoTracking().AnyAsync(x => x.Id == assetId && x.LegalEntityId == legalEntityId, cancellationToken))
        {
            throw RequestNotFound();
        }

        return change;
    }

    private async Task EnsureNoOpenRequestAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var open = await _context.AstValueChangeRequests
            .AsNoTracking()
            .AnyAsync(x => x.AssetId == assetId && x.Status == ValueChangeStatus.Diajukan && !x.IsDelete, cancellationToken);
        if (open)
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.ValueChangeOpen, AssetValuationMessages.ValueChangeOpen);
        }
    }

    private async Task<DateOnly> ResolveEffectivePeriodAsync(Guid legalEntityId, CancellationToken cancellationToken)
    {
        var current = AssetValuationPeriod.Current();
        var lastRun = await _context.AstDepreciationRuns
            .AsNoTracking()
            .Where(x => x.LegalEntityId == legalEntityId && !x.IsDelete)
            .MaxAsync(x => (DateOnly?)x.Period, cancellationToken);
        var next = lastRun is { } last ? AssetValuationPeriod.Next(last) : current;
        return next > current ? next : current;
    }

    private async Task<ValueChangeBookState> BuildStateAsync(AstAssetBook book, Guid assetGroupId, DateOnly period, CancellationToken cancellationToken)
    {
        var policy = !book.HasEstimateOverride && book.IsDepreciable
            ? await _parameterQuery.GetEstimatePolicyAtAsync(assetGroupId, period, cancellationToken)
            : null;
        return ToState(
            new BookRow(book.AssetId, book.IsCapitalized, book.IsDepreciable, book.BookStatus, book.CapitalizedCost, book.AccumulatedDepreciation,
                book.AccumulatedImpairment, book.ResidualValue, book.UsefulLifeMonths, book.DepreciatedMonths, book.HasEstimateOverride,
                book.LastDepreciatedPeriod),
            policy?.UsefulLifeMonths,
            policy?.ResidualValuePercent);
    }

    private static ValueChangeBookState ToState(BookRow book, int? policyLifeMonths, decimal? policyResidualPercent)
    {
        var usePolicy = !book.HasEstimateOverride && book.IsDepreciable && policyLifeMonths.HasValue && policyResidualPercent.HasValue;
        return new ValueChangeBookState(
            book.IsCapitalized,
            book.IsDepreciable,
            book.BookStatus,
            book.CapitalizedCost,
            book.AccumulatedDepreciation,
            book.AccumulatedImpairment,
            usePolicy ? AssetValuationMoney.Round(book.CapitalizedCost * policyResidualPercent!.Value / 100m) : book.ResidualValue,
            usePolicy ? policyLifeMonths!.Value : book.UsefulLifeMonths,
            book.DepreciatedMonths,
            book.HasEstimateOverride,
            usePolicy ? policyResidualPercent : null);
    }

    private async Task<Guid?> ResolveCostCenterAsync(Guid? organizationUnitId, CancellationToken cancellationToken)
    {
        if (organizationUnitId is not { } unitId)
        {
            return null;
        }

        var resolved = await _subledgerService.ResolveForUnitsAsync([unitId], cancellationToken);
        return resolved.TryGetValue(unitId, out var item) && !item.IsUnclear ? item.CostCenterId : null;
    }

    private static ValueChangeInput ToInput(AstValueChangeRequest change) =>
        new(change.ChangeType, change.Amount, change.AdditionalLifeMonths, change.NewUsefulLifeMonths, change.NewResidualValue);

    private static string DescribeEntry(AstValueChangeRequest change, ValueChangeBookState before, ValueChangeOutcome outcome, DateOnly period)
    {
        var text = change.ChangeType switch
        {
            ValueChangeType.PerbaikanBesar =>
                $"Perbaikan besar {AssetValuationMoney.Format(outcome.CostDelta)}, faktur {change.InvoiceNumber}" +
                (change.AdditionalLifeMonths.HasValue ? $"; umur manfaat {before.UsefulLifeMonths} → {outcome.UsefulLifeMonths} bulan" : string.Empty),
            ValueChangeType.KoreksiHargaPerolehan =>
                $"Koreksi harga perolehan {AssetValuationMoney.Format(before.CapitalizedCost)} → {AssetValuationMoney.Format(outcome.CapitalizedCost)}; " +
                $"penyesuaian penyusutan dihitung pada proses {AssetValuationPeriod.Format(period)}",
            ValueChangeType.PenurunanNilai => $"Penurunan nilai {AssetValuationMoney.Format(outcome.ImpairmentDelta)}",
            _ => $"Umur manfaat {before.UsefulLifeMonths} → {outcome.UsefulLifeMonths} bulan; nilai residu " +
                 $"{AssetValuationMoney.Format(before.ResidualValue)} → {AssetValuationMoney.Format(outcome.ResidualValue)}"
        };

        return Truncate(text, MaxNoteLength)!;
    }

    private static void EnsureOpen(AstValueChangeRequest change, Guid rowVersion)
    {
        if (change.Status != ValueChangeStatus.Diajukan)
        {
            throw AssetManagementException.Conflict(
                AssetValuationErrorCodes.ValueChangeStatus,
                string.Format(Indonesian, AssetValuationMessages.ValueChangeStatusFormat,
                    AssetValuationLabels.ValueChangeStatus(change.Status).ToLowerInvariant()));
        }

        if (rowVersion != change.RowVersion)
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.Concurrent, AssetValuationMessages.Concurrent);
        }
    }

    private static Guid RequireRowVersion(Guid? rowVersion) =>
        rowVersion is { } value && value != Guid.Empty
            ? value
            : throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.RowVersionRequired);

    private static void EnsureActor(Guid actorUserId)
    {
        if (actorUserId == Guid.Empty)
        {
            throw AssetManagementException.Forbidden(AssetRegisterErrorCodes.OutsideUnit, AssetRegisterMessages.OutsideUnit);
        }
    }

    private static string RequiredText(string? value, int maxLength, string messageFormat)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text) || text.Length > maxLength)
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, string.Format(Indonesian, messageFormat, maxLength));
        }

        return text;
    }

    private static string? OptionalText(string? value, int maxLength)
    {
        var text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (text is { } present && present.Length > maxLength)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.Field,
                string.Format(Indonesian, AssetValuationMessages.DecisionReasonLengthFormat, maxLength));
        }

        return text;
    }

    private static string? Truncate(string? value, int maxLength) =>
        value == null || value.Length <= maxLength ? value : value[..(maxLength - 1)] + "…";

    private static void Touch(AstValueChangeRequest change, Guid actorUserId, DateTime now)
    {
        change.UpdateBy = actorUserId;
        change.UpdateDateTime = now;
        change.RowVersion = Guid.NewGuid();
    }

    private async Task SaveNewRequestAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: OpenRequestIndexName })
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.ValueChangeOpen, AssetValuationMessages.ValueChangeOpen, exception);
        }
    }

    private async Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await work();
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (DbUpdateConcurrencyException exception)
        {
            _context.ChangeTracker.Clear();
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.Concurrent, AssetValuationMessages.Concurrent, exception);
        }
        catch
        {
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    private async Task<ValueChangePermissions> GetPermissionsAsync()
    {
        if (_permissions != null)
        {
            return _permissions;
        }

        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null)
        {
            return _permissions = new ValueChangePermissions(false, false);
        }

        var canCreate = await _accessPermissionService.HasAccessAsync(user, PermissionResource, CreateAction);
        var canApprove = await _accessPermissionService.HasAccessAsync(user, PermissionResource, ApproveAction);
        return _permissions = new ValueChangePermissions(canCreate, canApprove);
    }

    private Task AuditAsync(string action, string message) =>
        _loggerService.AuditAsync(LogCategory, action, message);

    private static AssetManagementException RequestNotFound() =>
        AssetManagementException.NotFound(AssetValuationErrorCodes.NotFound, AssetValuationMessages.ValueChangeNotFound);

    private sealed record AssetRow(Guid Id, AssetRecordStatus RecordStatus, Guid AssetGroupId);

    private sealed record BookRow(
        Guid AssetId,
        bool IsCapitalized,
        bool IsDepreciable,
        AssetBookStatus BookStatus,
        decimal CapitalizedCost,
        decimal AccumulatedDepreciation,
        decimal AccumulatedImpairment,
        decimal ResidualValue,
        int UsefulLifeMonths,
        int DepreciatedMonths,
        bool HasEstimateOverride,
        DateOnly? LastDepreciatedPeriod);

    private sealed record ValueChangePermissions(bool CanCreate, bool CanApprove);
}
