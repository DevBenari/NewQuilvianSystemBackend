using System.Globalization;
using System.Linq.Expressions;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Monitoring pelaksanaan kontrak dan termin (BE-PBJ-KP-007; PBJ-KP-API 1.0 <c>stages</c>, <c>reschedule</c>, <c>progress</c>,
/// <c>issues</c>, <c>schedule-changes</c>, <c>terms</c>; PBJ-KP-STATE 1.0 bagian 3–4; PBJ-KP-VAL 1.0 <c>PBJ-VAL-090</c>, <c>160</c>,
/// <c>164</c>, <c>167</c>, <c>177</c>; PBJ-DEC-114, 118, 119, 136).
/// </summary>
/// <remarks>
/// <para><b>Daftar lintas kontrak</b> (menu 7 Termin Pembayaran; menu 8 Jadwal Kirim, Progres Jasa, Keterlambatan, Perubahan
/// Jadwal, Kendala): hanya kontrak yang sudah berjalan (<see cref="ProcurementContractStageTracker.ExecutionStatuses"/>) dalam
/// cakupan unit pengguna. Status tahap dan keterlambatan dihitung <see cref="ProcurementContractStageTracker"/>.</para>
/// <para><b>Geser jadwal</b> (PBJ-DEC-119): kontrak <c>ACTIVE</c>, tahap belum diserahterimakan, tanggal baru di dalam masa
/// kontrak, alasan wajib. Tanggal baru melewati akhir kontrak → 422 <c>PBJ-VAL-167</c> (addendum waktu). Jejak
/// <see cref="PrcContractScheduleChange"/> bersumber <c>MANUAL</c>, riwayat <c>RESCHEDULE</c>; satu <c>SaveChanges</c>. Contoh: tahap
/// 1 dari 10 ke 20 Mei 2027 (akhir kontrak 31 Mei) tersimpan; ke 5 Juni ditolak.</para>
/// <para><b>Progres jasa</b> (PBJ-DEC-136): persen 0–100 pada tahap jasa yang belum diserahterimakan; catatan masuk riwayat
/// <c>PROGRESS</c>.</para>
/// <para><b>Kendala</b> (PBJ-DEC-136): dicatat pada kontrak <c>ACTIVE</c>; Terbuka → Selesai dengan tindak lanjut; <b>tidak
/// mengubah status kontrak</b> dan tidak menyentuh versi data kontrak.</para>
/// <para><b>Termin</b> (PBJ-DEC-118): status syarat tersimpan (dihitung ulang oleh pemeriksaan, <c>BE-PBJ-KP-008</c>); syarat
/// tanggal yang sudah lewat dibaca efektif Syarat terpenuhi (<see cref="ContractMonitoringLabels.EffectiveTermStatus"/>); status bayar
/// "Belum tersedia" sampai Finance dapat mencari PO menurut nomor (<c>PBJ-CAP-014</c>). Nilai termin dan nilai tahap
/// <c>null</c> tanpa <c>ProcurementContract : ReadPrice</c> (PBJ-DEC-131).</para>
/// </remarks>
public sealed class ProcurementContractMonitoringService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string NotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string StageNotFoundMessage = "Tahap kontrak tidak ditemukan.";
    private const string IssueNotFoundMessage = "Kendala tidak ditemukan.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";

    private static readonly CultureInfo IndonesianCulture = CultureInfo.GetCultureInfo("id-ID");

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementContractStageTracker _stageTracker;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly LoggerService _loggerService;

    public ProcurementContractMonitoringService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementContractStageTracker stageTracker,
        ProcurementDocumentHistoryWriter historyWriter,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _stageTracker = stageTracker;
        _historyWriter = historyWriter;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ daftar lintas kontrak

    /// <summary>
    /// Jadwal Kirim, Progres Jasa, dan Keterlambatan. Saringan status hitungan (<c>lateOnly</c>, <c>dueSoonOnly</c>,
    /// <c>deliveryStatus</c>) diterapkan sesudah status dihitung; saringan lainnya di basis data.
    /// </summary>
    public async Task<PagedResult<ContractStageItem>> GetStagesAsync(
        ClaimsPrincipal user, ContractStageQuery request, CancellationToken cancellationToken)
    {
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        var contracts = await ExecutingContractsAsync(user, request.ContractId, cancellationToken);
        var query = FilterStages(
            _dbContext.PrcContractStages.AsNoTracking()
                .Where(x => !x.IsDelete && contracts.Select(c => c.Id).Contains(x.ContractId)),
            request);

        var deliveryStatus = request.DeliveryStatus?.Trim().ToUpperInvariant();
        var filterComputed = request.LateOnly || request.DueSoonOnly || !string.IsNullOrEmpty(deliveryStatus);
        List<Guid> pageStageIds;
        int total;
        ContractTrackingResult tracking;
        if (!filterComputed)
        {
            total = await query.CountAsync(cancellationToken);
            var page = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
                .Select(x => new { x.Id, x.ContractId }).ToListAsync(cancellationToken);
            pageStageIds = page.Select(x => x.Id).ToList();
            tracking = await _stageTracker.TrackAsync(page.Select(x => x.ContractId).ToList(), cancellationToken);
        }
        else
        {
            var candidates = await query.Select(x => new { x.Id, x.ContractId }).ToListAsync(cancellationToken);
            tracking = await _stageTracker.TrackAsync(candidates.Select(x => x.ContractId).ToList(), cancellationToken);
            var matched = candidates
                .Where(x => tracking.Stages.TryGetValue(x.Id, out var stage) && MatchesComputed(stage, request, deliveryStatus))
                .ToList();
            total = matched.Count;
            pageStageIds = matched.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
                .Select(x => x.Id).ToList();
        }

        var rows = await LoadStageRowsAsync(pageStageIds, tracking, canViewPrice, cancellationToken);
        return Paged(rows, total, request.PageNumber, request.PageSize);
    }

    /// <summary>Saringan basis data daftar tahap: periode tanggal janji, jenis, cari, penyaring kasar terlambat/jatuh tempo, urutan.</summary>
    private IQueryable<PrcContractStage> FilterStages(IQueryable<PrcContractStage> query, ContractStageQuery request)
    {
        var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
        if (fromDate.HasValue) query = query.Where(x => x.PromisedDate >= fromDate.Value);
        if (toDateExclusive.HasValue) query = query.Where(x => x.PromisedDate < toDateExclusive.Value);

        var inspectionType = request.InspectionType?.Trim().ToUpperInvariant();
        if (inspectionType == ProcurementStatuses.Inspection.TypeService)
            query = query.Where(x => _dbContext.MstProcurementTypes
                .Any(t => t.TypeCode == x.Contract!.ProcurementTypeCode && !t.IsDelete && !t.IsGoods));
        else if (inspectionType == ProcurementStatuses.Inspection.TypeGoods)
            query = query.Where(x => !_dbContext.MstProcurementTypes
                .Any(t => t.TypeCode == x.Contract!.ProcurementTypeCode && !t.IsDelete && !t.IsGoods));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search)
                || (x.Description != null && x.Description.ToUpper().Contains(search)));
        }

        // Terlambat butuh tanggal janji < hari ini; jatuh tempo butuh 0–3 hari lagi. Penyaring kasar ini memperkecil yang dihitung.
        var today = ProcurementContractStageTracker.Today();
        if (request.LateOnly) query = query.Where(x => x.PromisedDate < today);
        if (request.DueSoonOnly)
        {
            var dueLimit = today.AddDays(ProcurementContractStageTracker.DueSoonDays);
            query = query.Where(x => x.PromisedDate >= today && x.PromisedDate <= dueLimit);
        }

        var descending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        return (request.SortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "contractnumber" => descending
                ? query.OrderByDescending(x => x.Contract!.ContractNumber).ThenBy(x => x.StageNo)
                : query.OrderBy(x => x.Contract!.ContractNumber).ThenBy(x => x.StageNo),
            _ => descending
                ? query.OrderByDescending(x => x.PromisedDate).ThenBy(x => x.StageNo)
                : query.OrderBy(x => x.PromisedDate).ThenBy(x => x.StageNo)
        };
    }

    private static bool MatchesComputed(StageTracking stage, ContractStageQuery request, string? deliveryStatus) =>
        (!request.LateOnly || stage.IsLate)
        && (!request.DueSoonOnly || stage.IsDueSoon)
        && (string.IsNullOrEmpty(deliveryStatus) || stage.DeliveryStatus == deliveryStatus);

    /// <summary>Baris halaman tahap, urut sesuai <paramref name="pageStageIds"/>, lengkap dengan status hitungan.</summary>
    private async Task<List<ContractStageItem>> LoadStageRowsAsync(
        List<Guid> pageStageIds, ContractTrackingResult tracking, bool canViewPrice, CancellationToken cancellationToken)
    {
        var rows = await _dbContext.PrcContractStages.AsNoTracking()
            .Where(x => pageStageIds.Contains(x.Id))
            .Select(x => new ContractStageItem
            {
                StageId = x.Id,
                ContractId = x.ContractId,
                ContractNumber = x.Contract!.ContractNumber,
                ContractType = x.Contract.ContractType,
                ContractStatus = x.Contract.Status,
                PackageId = x.Contract.PackageId,
                PackageNumber = x.Contract.Package!.PackageNumber,
                PackageTitle = x.Contract.Package.Title,
                SupplierName = x.Contract.Supplier!.SupplierName,
                PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                IsGoods = !_dbContext.MstProcurementTypes
                    .Any(t => t.TypeCode == x.Contract.ProcurementTypeCode && !t.IsDelete && !t.IsGoods),
                ContractEndDate = x.Contract.EndDate,
                StageNo = x.StageNo,
                PromisedDate = x.PromisedDate,
                Description = x.Description,
                StageValue = x.StageValue,
                ProgressPercent = x.ProgressPercent,
                ProgressUpdatedAt = x.ProgressUpdatedAt
            })
            .ToListAsync(cancellationToken);
        var stageItems = await _dbContext.PrcContractStageItems.AsNoTracking()
            .Where(x => pageStageIds.Contains(x.StageId) && !x.IsDelete)
            .Select(x => new
            {
                x.StageId,
                Item = new ContractStageItemResponse
                {
                    Id = x.Id,
                    ContractItemId = x.ContractItemId,
                    PackageItemId = x.ContractItem!.PackageItemId,
                    ItemName = x.ContractItem.Item!.ItemName,
                    Quantity = x.Quantity
                }
            })
            .ToListAsync(cancellationToken);

        foreach (var row in rows)
        {
            var stage = tracking.Stages.GetValueOrDefault(row.StageId);
            row.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(row.ContractType);
            row.ContractStatusLabel = ProcurementContractService.LabelOf(row.ContractStatus);
            row.Items = stageItems.Where(x => x.StageId == row.StageId).Select(x => x.Item).OrderBy(x => x.ItemName).ToList();
            foreach (var item in row.Items)
                item.AcceptedQuantity = stage?.AcceptedByContractItem.GetValueOrDefault(item.ContractItemId) ?? 0m;
            row.DeliveryStatus = stage?.DeliveryStatus ?? ProcurementContractStageTracker.NotDelivered;
            row.DeliveryStatusLabel = ProcurementContractStageTracker.DeliveryLabelOf(row.DeliveryStatus);
            row.DeliveredAt = stage?.DeliveredAt;
            row.IsLate = stage?.IsLate ?? false;
            row.LateDays = stage?.LateDays ?? 0;
            row.IsDueSoon = stage?.IsDueSoon ?? false;
            row.DaysUntilDue = stage?.DaysUntilDue;
            if (!canViewPrice) row.StageValue = null;
        }

        var order = pageStageIds.Select((stageId, index) => (stageId, index)).ToDictionary(x => x.stageId, x => x.index);
        return rows.OrderBy(x => order[x.StageId]).ToList();
    }

    public async Task<PagedResult<ScheduleChangeItem>> GetScheduleChangesAsync(
        ClaimsPrincipal user, ScheduleChangeQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var contracts = await ExecutingContractsAsync(user, request.ContractId, cancellationToken);
        var query = _dbContext.PrcContractScheduleChanges.AsNoTracking()
            .Where(x => !x.IsDelete && contracts.Select(c => c.Id).Contains(x.Stage!.ContractId))
            .WhereCreatedWithin(period);
        if (!string.IsNullOrWhiteSpace(request.Source))
        {
            var source = request.Source.Trim().ToUpperInvariant();
            query = query.Where(x => x.Source == source);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.Stage!.Contract!.ContractNumber != null && x.Stage.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Stage.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Stage.Contract.Package.PackageNumber != null && x.Stage.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Stage.Contract.Supplier!.SupplierName.ToUpper().Contains(search)
                || x.Reason.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new ScheduleChangeItem
            {
                Id = x.Id,
                ContractId = x.Stage!.ContractId,
                ContractNumber = x.Stage.Contract!.ContractNumber,
                PackageNumber = x.Stage.Contract.Package!.PackageNumber,
                PackageTitle = x.Stage.Contract.Package.Title,
                SupplierName = x.Stage.Contract.Supplier!.SupplierName,
                StageId = x.StageId,
                StageNo = x.Stage.StageNo,
                OldPromisedDate = x.OldPromisedDate,
                NewPromisedDate = x.NewPromisedDate,
                Source = x.Source,
                AddendumId = x.AddendumId,
                Reason = x.Reason,
                ChangedByUserId = x.ChangedByUserId,
                ChangedByName = _dbContext.Users.Where(u => u.Id == x.ChangedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
                ChangedAt = x.CreateDateTime
            })
            .ToListAsync(cancellationToken);
        foreach (var item in items)
        {
            item.ShiftDays = item.NewPromisedDate.DayNumber - item.OldPromisedDate.DayNumber;
            item.SourceLabel = ContractMonitoringLabels.ScheduleChangeSourceLabelOf(item.Source);
        }

        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    public async Task<PagedResult<ContractIssueItem>> GetIssuesAsync(
        ClaimsPrincipal user, ContractIssueQuery request, CancellationToken cancellationToken)
    {
        var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
        var contracts = await ExecutingContractsAsync(user, request.ContractId, cancellationToken);
        var query = _dbContext.PrcContractIssues.AsNoTracking()
            .Where(x => !x.IsDelete && contracts.Select(c => c.Id).Contains(x.ContractId));
        if (fromDate.HasValue) query = query.Where(x => x.IssueDate >= fromDate.Value);
        if (toDateExclusive.HasValue) query = query.Where(x => x.IssueDate < toDateExclusive.Value);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search)
                || x.Description.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.IssueDate).ThenByDescending(x => x.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(ContractMonitoringLabels.IssueProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var item in items) item.StatusLabel = ContractMonitoringLabels.IssueStatusLabelOf(item.Status);

        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    public async Task<PagedResult<ContractTermItem>> GetTermsAsync(
        ClaimsPrincipal user, ContractTermQuery request, CancellationToken cancellationToken)
    {
        var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        var contracts = await ExecutingContractsAsync(user, request.ContractId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(request.ContractType))
        {
            var contractType = request.ContractType.Trim().ToUpperInvariant();
            contracts = contracts.Where(x => x.ContractType == contractType);
        }

        var query = _dbContext.PrcContractTerms.AsNoTracking()
            .Where(x => !x.IsDelete && contracts.Select(c => c.Id).Contains(x.ContractId));
        if (fromDate.HasValue) query = query.Where(x => x.PlannedDate >= fromDate.Value);
        if (toDateExclusive.HasValue) query = query.Where(x => x.PlannedDate < toDateExclusive.Value);
        if (!string.IsNullOrWhiteSpace(request.Status))
            query = WhereEffectiveTermStatus(query, request.Status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(x => x.PlannedDate).ThenBy(x => x.Contract!.ContractNumber).ThenBy(x => x.TermNo)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new ContractTermItem
            {
                TermId = x.Id,
                ContractId = x.ContractId,
                ContractNumber = x.Contract!.ContractNumber,
                ContractType = x.Contract.ContractType,
                ContractStatus = x.Contract.Status,
                PackageNumber = x.Contract.Package!.PackageNumber,
                PackageTitle = x.Contract.Package.Title,
                SupplierName = x.Contract.Supplier!.SupplierName,
                PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                TermNo = x.TermNo,
                PlannedDate = x.PlannedDate,
                Amount = x.Amount,
                ConditionType = x.ConditionType,
                ConditionBastCount = x.ConditionBastCount,
                Status = x.Status,
                ConditionMetAt = x.ConditionMetAt
            })
            .ToListAsync(cancellationToken);
        var today = ProcurementContractStageTracker.Today();
        foreach (var item in items)
        {
            item.Status = ContractMonitoringLabels.EffectiveTermStatus(item.Status, item.ConditionType, item.PlannedDate, item.ContractStatus, today);
            item.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(item.ContractType);
            item.ContractStatusLabel = ProcurementContractService.LabelOf(item.ContractStatus);
            item.ConditionLabel = ContractMonitoringLabels.ConditionLabelOf(item.ConditionType, item.ConditionBastCount, item.PlannedDate);
            item.StatusLabel = ContractMonitoringLabels.TermStatusLabelOf(item.Status);
            item.PaymentStatus = ContractMonitoringLabels.PaymentNotAvailable;
            item.PaymentStatusLabel = ContractMonitoringLabels.PaymentNotAvailableLabel;
            if (!canViewPrice) item.Amount = null;
        }

        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    /// <summary>
    /// Saringan status termin memakai status efektif (BE-PBJ-KP-008; PBJ-DEC-135): syarat tanggal yang sudah lewat dibaca Syarat
    /// terpenuhi. Daftar termin hanya memuat kontrak berjalan, sehingga cukup memeriksa jenis syarat dan tanggalnya.
    /// </summary>
    private static IQueryable<PrcContractTerm> WhereEffectiveTermStatus(IQueryable<PrcContractTerm> query, string status)
    {
        var today = ProcurementContractStageTracker.Today();
        if (status == ProcurementStatuses.ContractTerm.ConditionMet)
            return query.Where(x => x.Status == ProcurementStatuses.ContractTerm.ConditionMet
                                    || (x.Status == ProcurementStatuses.ContractTerm.Planned
                                        && x.ConditionType == ProcurementStatuses.ContractTerm.ConditionDate
                                        && x.PlannedDate <= today));
        if (status == ProcurementStatuses.ContractTerm.Planned)
            return query.Where(x => x.Status == ProcurementStatuses.ContractTerm.Planned
                                    && !(x.ConditionType == ProcurementStatuses.ContractTerm.ConditionDate && x.PlannedDate <= today));
        return query.Where(x => x.Status == status);
    }

    // ------------------------------------------------------------------ geser jadwal dan progres

    public async Task<ContractResponse> RescheduleStageAsync(
        ClaimsPrincipal user, Guid id, Guid stageId, RescheduleStageRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var (contract, stage) = await LoadStageForChangeAsync(user, id, stageId, request.ExpectedRowVersion, cancellationToken);

        var newDate = request.NewPromisedDate!.Value;
        if (newDate == stage.PromisedDate)
            throw new ProcurementContractBadRequestException("Tanggal baru sama dengan tanggal janji sekarang.");
        var reason = Clean(request.Reason)
                     ?? throw new ProcurementContractValidationException("PBJ-VAL-177", "Tuliskan alasannya.");
        if (newDate > contract.EndDate)
            throw new ProcurementContractValidationException(
                "PBJ-VAL-167", $"Tanggal baru melewati akhir kontrak {FormatDate(contract.EndDate)}. Ajukan addendum waktu.");
        if (newDate < contract.StartDate)
            throw new ProcurementContractValidationException(
                "PBJ-VAL-164", $"Tanggal kontrak tidak sah: tanggal janji baru sebelum tanggal mulai kontrak {FormatDate(contract.StartDate)}.");

        var now = DateTimeOffset.UtcNow;
        var oldDate = stage.PromisedDate;
        stage.PromisedDate = newDate;
        stage.UpdateBy = actorUserId;
        stage.UpdateDateTime = now.UtcDateTime;
        _dbContext.PrcContractScheduleChanges.Add(new PrcContractScheduleChange
        {
            StageId = stage.Id,
            OldPromisedDate = oldDate,
            NewPromisedDate = newDate,
            Source = ProcurementStatuses.ScheduleChangeSource.Manual,
            Reason = reason,
            ChangedByUserId = actorUserId,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        });
        Touch(contract, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Reschedule,
            contract.Status, contract.Status, reason,
            new { stage.StageNo, oldPromisedDate = oldDate, newPromisedDate = newDate, source = ProcurementStatuses.ScheduleChangeSource.Manual },
            actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementContract.Reschedule", contract, actorUserId, new { StageId = stage.Id, stage.StageNo });
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    public async Task<ContractResponse> UpdateStageProgressAsync(
        ClaimsPrincipal user, Guid id, Guid stageId, UpdateStageProgressRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var (contract, stage) = await LoadStageForChangeAsync(user, id, stageId, request.ExpectedRowVersion, cancellationToken);

        var isService = await _dbContext.MstProcurementTypes.AsNoTracking()
            .AnyAsync(t => t.TypeCode == contract.ProcurementTypeCode && !t.IsDelete && !t.IsGoods, cancellationToken);
        if (!isService)
            throw new ProcurementContractBadRequestException("Progres dicatat hanya untuk tahap pekerjaan jasa.");

        var now = DateTimeOffset.UtcNow;
        var percent = Math.Round(request.ProgressPercent!.Value, 2, MidpointRounding.AwayFromZero);
        var note = Clean(request.Note);
        stage.ProgressPercent = percent;
        stage.ProgressUpdatedAt = now;
        stage.UpdateBy = actorUserId;
        stage.UpdateDateTime = now.UtcDateTime;
        Touch(contract, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Progress,
            contract.Status, contract.Status, note, new { stage.StageNo, progressPercent = percent }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementContract.Progress", contract, actorUserId, new { StageId = stage.Id, stage.StageNo });
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    // ------------------------------------------------------------------ kendala

    public async Task<ContractIssueItem> CreateIssueAsync(
        ClaimsPrincipal user, Guid id, CreateIssueRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == id && !x.IsDelete)
            .Select(x => new { x.Id, x.ContractNumber, x.Status })
            .FirstAsync(cancellationToken);
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);

        var description = Clean(request.Description)
                          ?? throw new ProcurementContractBadRequestException("Tuliskan uraian kendala.");
        var issueDate = request.IssueDate ?? ProcurementContractStageTracker.Today();
        EnsureNotFuture(issueDate);

        var now = DateTimeOffset.UtcNow;
        var issue = new PrcContractIssue
        {
            ContractId = contract.Id,
            IssueDate = issueDate,
            Description = description,
            Status = ProcurementStatuses.ContractIssue.Open,
            RecordedByUserId = actorUserId,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        _dbContext.PrcContractIssues.Add(issue);
        // Kendala tidak mengubah status maupun versi data kontrak (PBJ-DEC-136); jejaknya cukup di riwayat.
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Issue,
            contract.Status, contract.Status, description,
            new { issueId = issue.Id, issueStatus = issue.Status, issueDate }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await _loggerService.AuditAsync(LogCategory, "ProcurementContract.IssueCreate", "Kendala kontrak dicatat.", new
        {
            EntityId = contract.Id,
            IssueId = issue.Id,
            contract.Status,
            ActorUserId = actorUserId
        });
        return await GetIssueAsync(issue.Id, cancellationToken);
    }

    public async Task<ContractIssueItem> UpdateIssueAsync(
        ClaimsPrincipal user, Guid id, Guid issueId, UpdateIssueRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var issue = await _dbContext.PrcContractIssues
                        .FirstOrDefaultAsync(x => x.Id == issueId && x.ContractId == id && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException(IssueNotFoundMessage);
        if (issue.Status != ProcurementStatuses.ContractIssue.Open)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada status {ContractMonitoringLabels.IssueStatusLabelOf(issue.Status)}.");

        if (request.Description != null)
            issue.Description = Clean(request.Description)
                                ?? throw new ProcurementContractBadRequestException("Tuliskan uraian kendala.");
        if (request.IssueDate.HasValue)
        {
            EnsureNotFuture(request.IssueDate.Value);
            issue.IssueDate = request.IssueDate.Value;
        }
        if (request.FollowUp != null) issue.FollowUp = Clean(request.FollowUp);

        var now = DateTimeOffset.UtcNow;
        if (request.Resolve)
        {
            if (issue.FollowUp == null)
                throw new ProcurementContractBadRequestException("Tuliskan tindak lanjut sebelum menyelesaikan kendala.");
            issue.Status = ProcurementStatuses.ContractIssue.Resolved;
            issue.ResolvedAt = now;
        }
        issue.UpdateBy = actorUserId;
        issue.UpdateDateTime = now.UtcDateTime;

        var contract = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new { x.Id, x.ContractNumber, x.Status })
            .FirstAsync(cancellationToken);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Issue,
            contract.Status, contract.Status, request.Resolve ? issue.FollowUp : null,
            new { issueId = issue.Id, issueStatus = issue.Status, resolved = request.Resolve }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await _loggerService.AuditAsync(LogCategory,
            request.Resolve ? "ProcurementContract.IssueResolve" : "ProcurementContract.IssueUpdate", "Kendala kontrak diubah.", new
            {
                EntityId = contract.Id,
                IssueId = issue.Id,
                IssueStatus = issue.Status,
                ActorUserId = actorUserId
            });
        return await GetIssueAsync(issue.Id, cancellationToken);
    }

    // ------------------------------------------------------------------ bantu

    /// <summary>
    /// Memuat kontrak (dilacak) dan tahapnya untuk geser jadwal atau progres. Urutan: cakupan (404) → tahap (404) → status
    /// <c>ACTIVE</c> (409 <c>PBJ-VAL-160</c>) → versi data (409 <c>PBJ-VAL-090</c>) → tahap belum diserahterimakan (409
    /// <c>PBJ-VAL-160</c>).
    /// </summary>
    private async Task<(PrcContract Contract, PrcContractStage Stage)> LoadStageForChangeAsync(
        ClaimsPrincipal user, Guid id, Guid stageId, Guid expectedRowVersion, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        var stage = await _dbContext.PrcContractStages
                        .FirstOrDefaultAsync(x => x.Id == stageId && x.ContractId == id && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException(StageNotFoundMessage);
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);
        if (contract.RowVersion != expectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var tracking = await _stageTracker.TrackAsync([id], cancellationToken);
        if (tracking.Stages.TryGetValue(stage.Id, out var tracked) && tracked.DeliveryStatus == ProcurementContractStageTracker.Delivered)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160", $"Tahap {stage.StageNo} sudah diserahterimakan; jadwal dan progresnya tidak dapat diubah lagi.");

        return (contract, stage);
    }

    /// <summary>Kontrak berjalan dalam cakupan unit pengguna, opsional satu kontrak saja.</summary>
    private async Task<IQueryable<PrcContract>> ExecutingContractsAsync(
        ClaimsPrincipal user, Guid? contractId, CancellationToken cancellationToken)
    {
        var statuses = ProcurementContractStageTracker.ExecutionStatuses.ToList();
        var query = (await _contractService.ScopedAsync(user, cancellationToken)).Where(x => statuses.Contains(x.Status));
        if (contractId.HasValue) query = query.Where(x => x.Id == contractId.Value);
        return query;
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await _contractService.IsInScopeAsync(user, id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    private async Task<ContractIssueItem> GetIssueAsync(Guid issueId, CancellationToken cancellationToken)
    {
        var item = await _dbContext.PrcContractIssues.AsNoTracking()
            .Where(x => x.Id == issueId)
            .Select(ContractMonitoringLabels.IssueProjection(_dbContext))
            .FirstAsync(cancellationToken);
        item.StatusLabel = ContractMonitoringLabels.IssueStatusLabelOf(item.Status);
        return item;
    }

    /// <summary>Rentang tanggal (WIB) dari saringan periode; batas akhir eksklusif.</summary>
    private static (DateOnly? From, DateOnly? ToExclusive) ResolveDateRange(DateOnly? startDate, DateOnly? endDate, string? customPeriod)
    {
        var range = ProcurementPeriodFilter.Resolve(startDate, endDate, customPeriod);
        DateOnly? from = range.FromUtc.HasValue ? DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(range.FromUtc.Value)) : null;
        DateOnly? to = range.ToExclusiveUtc.HasValue ? DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(range.ToExclusiveUtc.Value)) : null;
        return (from, to);
    }

    private static void EnsureNotFuture(DateOnly issueDate)
    {
        if (issueDate > ProcurementContractStageTracker.Today())
            throw new ProcurementContractBadRequestException("Tanggal kendala tidak boleh melewati hari ini.");
    }

    private static ProcurementContractConflictException StatusConflict(string status) =>
        new("PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada status {ProcurementContractService.LabelOf(status)}.");

    private static void Touch(PrcContract contract, Guid actorUserId, DateTimeOffset now)
    {
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actorUserId;
        contract.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private Task AuditAsync(string action, PrcContract contract, Guid actorUserId, object detail) =>
        _loggerService.AuditAsync(LogCategory, action, "Pemantauan kontrak pengadaan.", new
        {
            EntityId = contract.Id,
            contract.Status,
            Detail = detail,
            ActorUserId = actorUserId
        });

    private static PagedResult<T> Paged<T>(List<T> items, int total, int pageNumber, int pageSize) => new()
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalData = total,
        TotalPage = pageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize),
        Items = items
    };

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private static string FormatDate(DateOnly value) => value.ToString("d MMMM yyyy", IndonesianCulture);
}

/// <summary>Label dan proyeksi bersama detail kontrak dan daftar monitoring (BE-PBJ-KP-007).</summary>
public static class ContractMonitoringLabels
{
    /// <summary>Status bayar termin: Finance belum dapat mencari PO menurut nomor (PBJ-DEC-118, <c>PBJ-CAP-014</c>).</summary>
    public const string PaymentNotAvailable = "NOT_AVAILABLE";
    public const string PaymentNotAvailableLabel = "Belum tersedia";

    private static readonly CultureInfo IndonesianCulture = CultureInfo.GetCultureInfo("id-ID");

    private static readonly IReadOnlyDictionary<string, string> TermStatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ContractTerm.Planned] = "Direncanakan",
        [ProcurementStatuses.ContractTerm.ConditionMet] = "Syarat terpenuhi",
        [ProcurementStatuses.ContractTerm.NotApplicable] = "Tidak berlaku"
    };

    private static readonly IReadOnlyDictionary<string, string> IssueStatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ContractIssue.Open] = "Terbuka",
        [ProcurementStatuses.ContractIssue.Resolved] = "Selesai"
    };

    private static readonly IReadOnlyDictionary<string, string> SourceLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ScheduleChangeSource.Manual] = "Manual",
        [ProcurementStatuses.ScheduleChangeSource.Addendum] = "Addendum"
    };

    private static readonly IReadOnlyDictionary<string, string> InspectionTypeLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Inspection.TypeGoods] = "Barang",
        [ProcurementStatuses.Inspection.TypeService] = "Jasa"
    };

    public static string TermStatusLabelOf(string? status) => LabelOf(TermStatusLabels, status);

    public static string IssueStatusLabelOf(string? status) => LabelOf(IssueStatusLabels, status);

    public static string ScheduleChangeSourceLabelOf(string? source) => LabelOf(SourceLabels, source);

    public static List<ContractOptionValue> TermStatusOptions() => Options(TermStatusLabels);

    public static List<ContractOptionValue> IssueStatusOptions() => Options(IssueStatusLabels);

    public static List<ContractOptionValue> ScheduleChangeSourceOptions() => Options(SourceLabels);

    public static List<ContractOptionValue> InspectionTypeOptions() => Options(InspectionTypeLabels);

    public static string InspectionTypeLabelOf(string? inspectionType) => LabelOf(InspectionTypeLabels, inspectionType);

    /// <summary>
    /// Status syarat termin yang berlaku saat dibaca (BE-PBJ-KP-008; PBJ-DEC-135). Syarat <c>DATE</c> yang tersimpan
    /// <c>PLANNED</c> pada kontrak berjalan dibaca <c>CONDITION_MET</c> begitu tanggal rencana ≤ hari ini (WIB), walaupun belum ada
    /// kejadian pemeriksaan yang menyimpannya. Contoh: termin 2 "Tanggal 15 Mei 2027" dibaca Syarat terpenuhi mulai 15 Mei 2027.
    /// Status lain dikembalikan apa adanya.
    /// </summary>
    public static string EffectiveTermStatus(string status, string conditionType, DateOnly plannedDate, string contractStatus, DateOnly today) =>
        status == ProcurementStatuses.ContractTerm.Planned
        && conditionType == ProcurementStatuses.ContractTerm.ConditionDate
        && plannedDate <= today
        && ProcurementContractStageTracker.ExecutionStatuses.Contains(contractStatus)
            ? ProcurementStatuses.ContractTerm.ConditionMet
            : status;

    /// <summary>Contoh: <c>BAST_COUNT</c> 2 → "BAST ke-2"; <c>DATE</c> → "Tanggal 15 Mei 2027".</summary>
    public static string ConditionLabelOf(string conditionType, int? conditionBastCount, DateOnly plannedDate) =>
        conditionType == ProcurementStatuses.ContractTerm.ConditionBastCount
            ? $"BAST ke-{conditionBastCount}"
            : $"Tanggal {plannedDate.ToString("d MMMM yyyy", IndonesianCulture)}";

    public static void ApplyTermLabels(ContractTermResponse term)
    {
        term.ConditionLabel = ConditionLabelOf(term.ConditionType, term.ConditionBastCount, term.PlannedDate);
        term.StatusLabel = TermStatusLabelOf(term.Status);
        term.PaymentStatus = PaymentNotAvailable;
        term.PaymentStatusLabel = PaymentNotAvailableLabel;
    }

    public static void ApplyTracking(ContractStageResponse stage, StageTracking? tracking)
    {
        stage.DeliveryStatus = tracking?.DeliveryStatus ?? ProcurementContractStageTracker.NotDelivered;
        stage.DeliveryStatusLabel = ProcurementContractStageTracker.DeliveryLabelOf(stage.DeliveryStatus);
        stage.DeliveredAt = tracking?.DeliveredAt;
        stage.IsLate = tracking?.IsLate ?? false;
        stage.LateDays = tracking?.LateDays ?? 0;
        stage.IsDueSoon = tracking?.IsDueSoon ?? false;
        stage.DaysUntilDue = tracking?.DaysUntilDue;
        foreach (var item in stage.Items)
            item.AcceptedQuantity = tracking?.AcceptedByContractItem.GetValueOrDefault(item.ContractItemId) ?? 0m;
    }

    /// <summary>Proyeksi kendala ke DTO (tanpa label; label diisi sesudah dibaca).</summary>
    public static Expression<Func<PrcContractIssue, ContractIssueItem>> IssueProjection(ApplicationDbContext dbContext) =>
        x => new ContractIssueItem
        {
            Id = x.Id,
            ContractId = x.ContractId,
            ContractNumber = x.Contract!.ContractNumber,
            PackageNumber = x.Contract.Package!.PackageNumber,
            PackageTitle = x.Contract.Package.Title,
            SupplierName = x.Contract.Supplier!.SupplierName,
            IssueDate = x.IssueDate,
            Description = x.Description,
            FollowUp = x.FollowUp,
            Status = x.Status,
            ResolvedAt = x.ResolvedAt,
            RecordedByUserId = x.RecordedByUserId,
            RecordedByName = dbContext.Users.Where(u => u.Id == x.RecordedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
            CreateDateTime = x.CreateDateTime,
            UpdateDateTime = x.UpdateDateTime
        };

    private static string LabelOf(IReadOnlyDictionary<string, string> labels, string? value) =>
        value != null && labels.TryGetValue(value, out var label) ? label : value ?? string.Empty;

    private static List<ContractOptionValue> Options(IReadOnlyDictionary<string, string> labels) =>
        labels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList();
}
