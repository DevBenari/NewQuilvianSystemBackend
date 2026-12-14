using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// RFQ ke vendor layak (BE-PBJ-PS-009; PBJ-PS-API 1.0 §Procurement RFQ; PBJ-PS-STATE 1.1 bagian 1–2; PBJ-PS-VAL
/// <c>PBJ-VAL-090</c>, <c>128</c>..<c>132</c>, <c>148</c>; PBJ-DEC-054, 075, 081, 087; PBJ-ASM-006).
/// </summary>
/// <remarks>
/// <para><b>Siklus.</b> Buat draf (paket <c>READY_FOR_RFQ</c>, satu RFQ <c>DRAFT</c>/<c>SENT</c> per paket) → kirim (nomor
/// <c>RFQ-…</c>, paket <c>RFQ_OPEN</c>) → perpanjang sebelum lewat → tutup (paket <c>EVALUATION</c>) atau nyatakan gagal (paket
/// kembali <c>READY_FOR_RFQ</c>; RFQ lama <c>FAILED</c> tetap tersimpan, RFQ ulang bernomor baru). Contoh: RFQ-000007 gagal
/// karena penawaran sah 2 dari minimum 3, lalu RFQ-000009 dikirim ke dua vendor lain.</para>
/// <para><b>Vendor layak semua kategori paket</b> (PBJ-ASM-006): kelayakan dibaca dari
/// <see cref="ProcurementVendorEligibilityService"/> per kategori barang paket, lalu diiriskan. Vendor tidak layak → 422
/// <c>PBJ-VAL-130</c>; vendor Dibatasi tanpa alasan → 422 <c>PBJ-VAL-131</c>. Kelayakan diperiksa saat draf disimpan dan
/// diulang saat dikirim, karena undangan baru mengikat saat dikirim (PBJ-DEC-054). RFQ yang sudah terkirim tidak disentuh
/// bila vendornya kemudian tidak layak.</para>
/// <para><b>Batas waktu</b> (PBJ-DEC-081, NFR-005): disimpan sebagai saat UTC; masukan tanpa zona waktu dibaca jam dinding WIB.
/// Harus di masa depan saat dikirim, hanya dapat diperpanjang sebelum lewat, berlaku untuk semua undangan, dan tercatat di
/// riwayat (lama → baru, alasan).</para>
/// <para><b>Tanpa harga.</b> RFQ tidak memuat HPS atau harga apa pun, termasuk dokumen PDF untuk vendor (PBJ-DEC-087).
/// Cakupan unit mengikuti paket induk (<see cref="ProcurementPackageService.GetScopedQueryAsync"/>); di luar cakupan → 404.</para>
/// </remarks>
public sealed class ProcurementRfqService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string NotFoundMessage = "RFQ tidak ditemukan atau di luar cakupan Anda.";
    private const string PackageNotFoundMessage = "Paket tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string NotReadyMessage = "RFQ baru dapat dikirim setelah persiapan disetujui.";
    private const string DeadlineMessage = "Batas waktu harus di masa depan dan hanya dapat diperpanjang sebelum lewat.";
    private const string ReasonMessage = "Tuliskan alasannya.";
    private const int ReasonMaxLength = 500;

    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Rfq.Draft] = "Draf",
        [ProcurementStatuses.Rfq.Sent] = "Terkirim",
        [ProcurementStatuses.Rfq.Closed] = "Ditutup",
        [ProcurementStatuses.Rfq.Failed] = "Gagal",
        [ProcurementStatuses.Rfq.Cancelled] = "Dibatalkan"
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementPackageService _packageService;
    private readonly ProcurementVendorEligibilityService _eligibilityService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly ProcurementRfqDocumentService _documentService;
    private readonly LoggerService _loggerService;

    public ProcurementRfqService(
        ApplicationDbContext dbContext,
        ProcurementPackageService packageService,
        ProcurementVendorEligibilityService eligibilityService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        ProcurementRfqDocumentService documentService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _packageService = packageService;
        _eligibilityService = eligibilityService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _documentService = documentService;
        _loggerService = loggerService;
    }

    public static string LabelOf(string? status) =>
        status != null && StatusLabels.TryGetValue(status, out var label) ? label : status ?? string.Empty;

    // ------------------------------------------------------------------ baca

    public RfqFilterMetadataResponse GetFilterMetadata() => new()
    {
        StatusOptions = StatusLabels.Select(x => new PackageOptionValue { Value = x.Key, Label = x.Value }).ToList(),
        SortOptions =
        [
            new() { Value = "createdAt", Label = "Tanggal dibuat" },
            new() { Value = "rfqNumber", Label = "Nomor RFQ" },
            new() { Value = "deadline", Label = "Batas waktu" }
        ]
    };

    public async Task<PagedResult<RfqListItem>> GetPagedAsync(ClaimsPrincipal user, RfqQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(x => x.Status == request.Status.Trim());
        if (request.PackageId.HasValue) query = query.Where(x => x.PackageId == request.PackageId.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x => (x.RfqNumber != null && x.RfqNumber.ToUpper().Contains(search))
                || x.Package!.Title.ToUpper().Contains(search)
                || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search)));
        }

        var descending = !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        query = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "rfqnumber" => descending ? query.OrderByDescending(x => x.RfqNumber) : query.OrderBy(x => x.RfqNumber),
            "deadline" => descending ? query.OrderByDescending(x => x.Deadline) : query.OrderBy(x => x.Deadline),
            _ => descending ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new RfqListItem
            {
                Id = x.Id,
                RfqNumber = x.RfqNumber,
                Status = x.Status,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                Deadline = x.Deadline,
                SentAt = x.SentAt,
                ClosedAt = x.ClosedAt,
                ExtensionCount = x.ExtensionCount,
                InvitationCount = x.Invitations.Count(i => !i.IsDelete),
                QuotationCount = _dbContext.PrcQuotations.Count(q => q.RfqId == x.Id && !q.IsDelete
                    && q.Status == ProcurementStatuses.Quotation.Recorded),
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .ToListAsync(cancellationToken);
        foreach (var item in items) item.StatusLabel = LabelOf(item.Status);

        return new PagedResult<RfqListItem>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize), Items = items
        };
    }

    /// <summary>
    /// Vendor yang layak untuk <b>semua</b> kategori barang paket (PBJ-ASM-006). Contoh: paket kursi roda (Alat Kesehatan) dan
    /// troli (Umum) hanya menawarkan vendor yang layak untuk keduanya.
    /// </summary>
    public async Task<List<EligibleVendorResponse>> GetEligibleVendorsAsync(
        ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        if (packageId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih paket.");
        await EnsurePackageInScopeAsync(user, packageId, cancellationToken);

        Dictionary<Guid, EligibleVendorResponse>? eligible = null;
        foreach (var categoryId in await PackageCategoryIdsAsync(packageId, cancellationToken))
        {
            List<VendorEligibilityResponse> rows;
            try
            {
                rows = await _eligibilityService.GetEligibleAsync(categoryId, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return []; // kategori barang sudah dihapus: tidak ada vendor yang layak untuk semua kategori.
            }

            if (eligible == null)
            {
                eligible = rows.ToDictionary(x => x.SupplierId, x => new EligibleVendorResponse
                {
                    SupplierId = x.SupplierId,
                    SupplierCode = x.SupplierCode,
                    SupplierName = x.SupplierName,
                    IsRestricted = x.IsRestricted,
                    Warnings = x.Warnings.ToList()
                });
                continue;
            }

            var byId = rows.ToDictionary(x => x.SupplierId);
            foreach (var supplierId in eligible.Keys.ToList())
            {
                if (!byId.TryGetValue(supplierId, out var row))
                {
                    eligible.Remove(supplierId);
                    continue;
                }

                var vendor = eligible[supplierId];
                vendor.IsRestricted |= row.IsRestricted;
                vendor.Warnings.AddRange(row.Warnings.Where(w => !vendor.Warnings.Contains(w)));
            }
        }

        return (eligible?.Values ?? Enumerable.Empty<EligibleVendorResponse>())
            .OrderBy(x => x.SupplierName, StringComparer.CurrentCulture)
            .ToList();
    }

    public async Task<RfqResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await BuildResponseAsync(id, cancellationToken);
    }

    /// <summary>Riwayat RFQ: buat, ubah, kirim, perpanjang (lama → baru, alasan), tutup, gagal, batal.</summary>
    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.Rfq, id, cancellationToken);
    }

    /// <summary>
    /// Dokumen RFQ untuk dikirim ke vendor lewat email di luar sistem (PBJ-DEC-087): barang, spesifikasi, jumlah, kriteria
    /// teknis, dan batas waktu. Tanpa HPS, tanpa harga, dan tanpa nama vendor lain yang diundang.
    /// </summary>
    public async Task<ProcurementRfqDocument> GetDocumentAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        var rfq = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ProcurementRfqDocumentData
            {
                PackageId = x.PackageId,
                RfqNumber = x.RfqNumber,
                Status = x.Status,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                ProcurementTypeName = x.Package.ProcurementType!.TypeName,
                SentAt = x.SentAt,
                Deadline = x.Deadline
            })
            .FirstAsync(cancellationToken);
        rfq.StatusLabel = LabelOf(rfq.Status);
        rfq.Items = await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == rfq.PackageId && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .Select(i => new ProcurementRfqDocumentItem
            {
                LineNo = i.LineNo,
                ItemCode = i.Item!.ItemCode,
                ItemName = i.Item.ItemName,
                Specification = i.Specification,
                Quantity = i.Quantity,
                MeasurementName = i.Item.Measurement!.MeasurementName,
                Criteria = i.Criteria.Where(c => !c.IsDelete).OrderBy(c => c.CriterionNo).Select(c => c.CriterionText).ToList()
            })
            .ToListAsync(cancellationToken);

        var content = _documentService.Render(rfq);
        var fileStem = rfq.RfqNumber ?? $"draf-{id.ToString("N")[..8]}";
        return new ProcurementRfqDocument(content, $"rfq-{fileStem}.pdf");
    }

    // ------------------------------------------------------------------ tulis

    /// <summary>Buat RFQ <c>DRAFT</c>. Nomor <c>RFQ-…</c> belum dialokasikan.</summary>
    public async Task<RfqResponse> CreateAsync(ClaimsPrincipal user, CreateRfqRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (request.PackageId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih paket.");
        await EnsurePackageInScopeAsync(user, request.PackageId, cancellationToken);

        var packageStatus = await _dbContext.PrcPackages.AsNoTracking()
            .Where(x => x.Id == request.PackageId).Select(x => x.Status).FirstAsync(cancellationToken);
        if (packageStatus != ProcurementStatuses.Package.ReadyForRfq)
            throw new ProcurementSourcingConflictException("PBJ-VAL-129", NotReadyMessage);
        await EnsureNoOpenRfqAsync(request.PackageId, cancellationToken);

        var deadline = ResolveDeadline(request.Deadline);
        var plans = await ValidateInvitationsAsync(request.PackageId, request.Invitations, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var rfq = new PrcRfq
        {
            PackageId = request.PackageId,
            Status = ProcurementStatuses.Rfq.Draft,
            Deadline = deadline,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        _dbContext.PrcRfqs.Add(rfq);
        _dbContext.PrcRfqInvitations.AddRange(plans.Select(p => NewInvitation(rfq.Id, p, actorUserId, now)));
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, null, ProcurementDocumentHistoryActions.Create, null, rfq.Status, null,
            new { rfq.PackageId, Deadline = deadline, SupplierIds = plans.Select(p => p.SupplierId).ToList() }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.Create", rfq, actorUserId);
        return await BuildResponseAsync(rfq.Id, cancellationToken);
    }

    /// <summary>Ubah draf: batas waktu dan seluruh daftar undangan. Undangan yang tidak disebut dilepas.</summary>
    public async Task<RfqResponse> UpdateAsync(ClaimsPrincipal user, Guid id, UpdateRfqRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var rfq = await _dbContext.PrcRfqs.FirstAsync(x => x.Id == id, cancellationToken);
        EnsureStatus(rfq, ProcurementStatuses.Rfq.Draft);
        await EnsurePackageStatusAsync(rfq.PackageId, ProcurementStatuses.Package.ReadyForRfq, "PBJ-VAL-129", NotReadyMessage, cancellationToken);
        EnsureRowVersion(rfq, request.ExpectedRowVersion);

        var deadline = ResolveDeadline(request.Deadline);
        var plans = await ValidateInvitationsAsync(rfq.PackageId, request.Invitations, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var existing = await _dbContext.PrcRfqInvitations.Where(x => x.RfqId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var planned = plans.ToDictionary(p => p.SupplierId);
        foreach (var invitation in existing)
        {
            if (planned.Remove(invitation.SupplierId, out var plan))
            {
                // Vendor yang tetap diundang diperbarui di tempat; index unik (RfqId, SupplierId) tidak bentrok.
                invitation.WasRestricted = plan.WasRestricted;
                invitation.RestrictedReason = plan.RestrictedReason;
                invitation.UpdateBy = actorUserId;
                invitation.UpdateDateTime = now.UtcDateTime;
                continue;
            }

            invitation.IsDelete = true;
            invitation.DeleteBy = actorUserId;
            invitation.DeleteDateTime = now.UtcDateTime;
        }
        _dbContext.PrcRfqInvitations.AddRange(planned.Values.Select(p => NewInvitation(id, p, actorUserId, now)));

        var previousDeadline = rfq.Deadline;
        rfq.Deadline = deadline;
        Touch(rfq, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.Update, rfq.Status, rfq.Status, null,
            new { PreviousDeadline = previousDeadline, Deadline = deadline, SupplierIds = plans.Select(p => p.SupplierId).ToList() },
            actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.Update", rfq, actorUserId);
        return await BuildResponseAsync(id, cancellationToken);
    }

    /// <summary>
    /// Kirim RFQ: RFQ wajib <c>DRAFT</c> (409 <c>PBJ-VAL-128</c>), paket wajib <c>READY_FOR_RFQ</c> (409 <c>PBJ-VAL-129</c>), sekurangnya satu undangan, batas waktu di masa
    /// depan (422 <c>PBJ-VAL-132</c>), kelayakan vendor diperiksa ulang. Nomor <c>RFQ-…</c> dialokasikan; paket ke <c>RFQ_OPEN</c>.
    /// </summary>
    public async Task<RfqResponse> SendAsync(
        ClaimsPrincipal user, Guid id, RfqStatusActionRequest request, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.Rfq, id, ProcurementDocumentHistoryActions.Send, idempotencyKey, cancellationToken))
            return await BuildResponseAsync(id, cancellationToken);

        // Status RFQ lebih dulu: RFQ yang sudah terkirim atau dibatalkan dijawab dengan statusnya sendiri (PBJ-VAL-128), bukan
        // "persiapan belum disetujui". Draf hanya ada pada paket READY_FOR_RFQ (buka ulang membatalkannya), sehingga
        // PBJ-VAL-129 di sini menjaga balapan dengan buka ulang; AT-PS-20 dijawab saat RFQ dibuat.
        var rfq = await _dbContext.PrcRfqs.FirstAsync(x => x.Id == id, cancellationToken);
        EnsureStatus(rfq, ProcurementStatuses.Rfq.Draft);
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == rfq.PackageId, cancellationToken);
        if (package.Status != ProcurementStatuses.Package.ReadyForRfq)
            throw new ProcurementSourcingConflictException("PBJ-VAL-129", NotReadyMessage);
        EnsureRowVersion(rfq, request.ExpectedRowVersion);

        var invitations = await _dbContext.PrcRfqInvitations.Where(x => x.RfqId == id && !x.IsDelete).ToListAsync(cancellationToken);
        if (invitations.Count == 0)
            throw new ProcurementSourcingBadRequestException("Undang sekurangnya satu vendor sebelum mengirim RFQ.");
        var now = DateTimeOffset.UtcNow;
        if (rfq.Deadline <= now)
            throw new ProcurementSourcingValidationException("PBJ-VAL-132", DeadlineMessage);

        // Undangan baru mengikat saat dikirim: vendor yang menjadi tidak layak sejak draf disimpan ditolak (PBJ-DEC-054).
        var plans = await ValidateInvitationsAsync(rfq.PackageId,
            invitations.Select(x => new RfqInvitationRequest { SupplierId = x.SupplierId, RestrictedReason = x.RestrictedReason }).ToList(),
            cancellationToken);
        foreach (var invitation in invitations)
        {
            var plan = plans.First(p => p.SupplierId == invitation.SupplierId);
            invitation.WasRestricted = plan.WasRestricted;
            invitation.RestrictedReason = plan.RestrictedReason;
        }

        var number = await AllocateNumberAsync(actorUserId, cancellationToken);
        rfq.RfqNumber = number;
        rfq.Status = ProcurementStatuses.Rfq.Sent;
        rfq.SentAt = now;
        Touch(rfq, actorUserId, now);
        package.Status = ProcurementStatuses.Package.RfqOpen;
        TouchPackage(package, actorUserId, now);

        var snapshot = new
        {
            idempotencyKey = idempotencyKey?.Trim(),
            rfq.Deadline,
            SupplierIds = invitations.Select(x => x.SupplierId).ToList()
        };
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, number, ProcurementDocumentHistoryActions.Send,
            ProcurementStatuses.Rfq.Draft, rfq.Status, null, snapshot, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Send,
            ProcurementStatuses.Package.ReadyForRfq, package.Status, null, new { RfqId = rfq.Id, RfqNumber = number }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.Send", rfq, actorUserId);
        return await BuildResponseAsync(id, cancellationToken);
    }

    /// <summary>
    /// Perpanjang batas waktu RFQ <c>SENT</c> sebelum lewat (PBJ-DEC-081). Berlaku untuk semua undangan; riwayat menyimpan
    /// batas lama, batas baru, dan alasan. Contoh: 10-04-2027 16.00 → 12-04-2027 16.00, "libur nasional".
    /// </summary>
    public async Task<RfqResponse> ExtendDeadlineAsync(
        ClaimsPrincipal user, Guid id, ExtendRfqDeadlineRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var rfq = await _dbContext.PrcRfqs.FirstAsync(x => x.Id == id, cancellationToken);
        EnsureStatus(rfq, ProcurementStatuses.Rfq.Sent);
        EnsureRowVersion(rfq, request.ExpectedRowVersion);

        var now = DateTimeOffset.UtcNow;
        if (rfq.Deadline <= now)
            throw new ProcurementSourcingValidationException("PBJ-VAL-132", DeadlineMessage);
        var reason = RequireReason(request.Reason);
        var newDeadline = ResolveDeadline(request.NewDeadline);
        if (newDeadline <= rfq.Deadline)
            throw new ProcurementSourcingValidationException(
                "PBJ-VAL-132", "Batas waktu baru harus lebih lambat dari batas waktu sekarang.");

        var previousDeadline = rfq.Deadline;
        rfq.Deadline = newDeadline;
        rfq.ExtensionCount++;
        Touch(rfq, actorUserId, now);
        var invitationCount = await _dbContext.PrcRfqInvitations.CountAsync(x => x.RfqId == id && !x.IsDelete, cancellationToken);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.DeadlineExtend,
            rfq.Status, rfq.Status, reason,
            new { PreviousDeadline = previousDeadline, NewDeadline = newDeadline, rfq.ExtensionCount, InvitationCount = invitationCount },
            actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.ExtendDeadline", rfq, actorUserId);
        return await BuildResponseAsync(id, cancellationToken);
    }

    /// <summary>
    /// Tutup penerimaan: batas waktu lewat atau semua undangan sudah punya catatan penawaran; selain itu 409
    /// <c>PBJ-VAL-128</c>. Paket <c>RFQ_OPEN</c> → <c>EVALUATION</c>.
    /// </summary>
    public async Task<RfqResponse> CloseAsync(
        ClaimsPrincipal user, Guid id, RfqStatusActionRequest request, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.Rfq, id, ProcurementDocumentHistoryActions.Close, idempotencyKey, cancellationToken))
            return await BuildResponseAsync(id, cancellationToken);

        var rfq = await _dbContext.PrcRfqs.FirstAsync(x => x.Id == id, cancellationToken);
        EnsureStatus(rfq, ProcurementStatuses.Rfq.Sent);
        EnsureRowVersion(rfq, request.ExpectedRowVersion);
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == rfq.PackageId, cancellationToken);
        if (package.Status != ProcurementStatuses.Package.RfqOpen)
            throw PackageStatusConflict(package.Status);

        var now = DateTimeOffset.UtcNow;
        var invitedIds = await _dbContext.PrcRfqInvitations.AsNoTracking()
            .Where(x => x.RfqId == id && !x.IsDelete).Select(x => x.SupplierId).ToListAsync(cancellationToken);
        var repliedIds = await _dbContext.PrcQuotations.AsNoTracking()
            .Where(x => x.RfqId == id && !x.IsDelete && x.Status == ProcurementStatuses.Quotation.Recorded)
            .Select(x => x.SupplierId).Distinct().ToListAsync(cancellationToken);
        var allReplied = invitedIds.Count > 0 && invitedIds.All(repliedIds.Contains);
        if (rfq.Deadline > now && !allReplied)
            throw new ProcurementSourcingConflictException(
                "PBJ-VAL-128", "RFQ baru dapat ditutup setelah batas waktu lewat atau semua vendor yang diundang membalas.");

        rfq.Status = ProcurementStatuses.Rfq.Closed;
        rfq.ClosedAt = now;
        Touch(rfq, actorUserId, now);
        package.Status = ProcurementStatuses.Package.Evaluation;
        TouchPackage(package, actorUserId, now);
        var snapshot = new
        {
            idempotencyKey = idempotencyKey?.Trim(),
            Cause = allReplied && rfq.Deadline > now ? "ALL_REPLIED" : "DEADLINE_PASSED",
            InvitationCount = invitedIds.Count,
            RepliedCount = repliedIds.Count(invitedIds.Contains)
        };
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.Close,
            ProcurementStatuses.Rfq.Sent, rfq.Status, null, snapshot, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Close,
            ProcurementStatuses.Package.RfqOpen, package.Status, null, new { RfqId = rfq.Id, rfq.RfqNumber }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.Close", rfq, actorUserId);
        return await BuildResponseAsync(id, cancellationToken);
    }

    /// <summary>
    /// Nyatakan RFQ <c>SENT</c>/<c>CLOSED</c> gagal dengan alasan wajib (PBJ-DEC-075). Paket kembali <c>READY_FOR_RFQ</c>
    /// untuk RFQ ulang bernomor baru atau ganti metode lewat buka ulang persiapan; RFQ dan penawaran lama tetap tersimpan.
    /// </summary>
    public async Task<RfqResponse> FailAsync(
        ClaimsPrincipal user, Guid id, FailRfqRequest request, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.Rfq, id, ProcurementDocumentHistoryActions.Fail, idempotencyKey, cancellationToken))
            return await BuildResponseAsync(id, cancellationToken);

        var rfq = await _dbContext.PrcRfqs.FirstAsync(x => x.Id == id, cancellationToken);
        if (rfq.Status != ProcurementStatuses.Rfq.Sent && rfq.Status != ProcurementStatuses.Rfq.Closed)
            throw RfqStatusConflict(rfq.Status);
        EnsureRowVersion(rfq, request.ExpectedRowVersion);
        var reason = RequireReason(request.Reason);
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == rfq.PackageId, cancellationToken);
        if (package.Status != ProcurementStatuses.Package.RfqOpen && package.Status != ProcurementStatuses.Package.Evaluation)
            throw PackageStatusConflict(package.Status);

        var now = DateTimeOffset.UtcNow;
        var rfqFrom = rfq.Status;
        rfq.Status = ProcurementStatuses.Rfq.Failed;
        rfq.FailureReason = reason;
        rfq.ClosedAt ??= now;
        Touch(rfq, actorUserId, now);
        var packageFrom = package.Status;
        package.Status = ProcurementStatuses.Package.ReadyForRfq;
        TouchPackage(package, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.Fail,
            rfqFrom, rfq.Status, reason, new { idempotencyKey = idempotencyKey?.Trim() }, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Fail,
            packageFrom, package.Status, reason, new { RfqId = rfq.Id, rfq.RfqNumber }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementRfq.Fail", rfq, actorUserId);
        return await BuildResponseAsync(id, cancellationToken);
    }

    // ------------------------------------------------------------------ bantuan

    private sealed record InvitationPlan(Guid SupplierId, bool WasRestricted, string? RestrictedReason);

    /// <summary>
    /// Periksa undangan terhadap semua kategori paket. Vendor tidak layak untuk satu kategori saja → 422 <c>PBJ-VAL-130</c>
    /// dengan nama kategori dan sebabnya; vendor Dibatasi tanpa alasan → 422 <c>PBJ-VAL-131</c>.
    /// </summary>
    private async Task<List<InvitationPlan>> ValidateInvitationsAsync(
        Guid packageId, IReadOnlyCollection<RfqInvitationRequest>? requests, CancellationToken cancellationToken)
    {
        var rows = (requests ?? []).ToList();
        if (rows.Any(x => x.SupplierId == Guid.Empty))
            throw new ProcurementSourcingBadRequestException("Pilih vendor yang diundang.");
        if (rows.Select(x => x.SupplierId).Distinct().Count() != rows.Count)
            throw new ProcurementSourcingBadRequestException("Vendor yang sama disebut lebih dari sekali.");
        if (rows.Count == 0) return [];

        var supplierIds = rows.Select(x => x.SupplierId).ToList();
        var known = await _dbContext.MstSuppliers.AsNoTracking()
            .Where(x => supplierIds.Contains(x.Id) && !x.IsDelete)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        if (known.Count != supplierIds.Count)
            throw new ProcurementSourcingBadRequestException("Vendor tidak ditemukan atau sudah dihapus di Master Data.");

        var categoryIds = await PackageCategoryIdsAsync(packageId, cancellationToken);
        var categoryNames = await _dbContext.MstProcurementItemCategories.AsNoTracking()
            .Where(x => categoryIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.CategoryName, cancellationToken);

        var plans = new List<InvitationPlan>();
        foreach (var row in rows)
        {
            var restricted = false;
            var supplierName = string.Empty;
            foreach (var categoryId in categoryIds)
            {
                var categoryName = categoryNames.GetValueOrDefault(categoryId, "(kategori terhapus)");
                VendorEligibilityResponse check;
                try
                {
                    check = await _eligibilityService.CheckAsync(row.SupplierId, categoryId, cancellationToken);
                }
                catch (KeyNotFoundException exception)
                {
                    throw new ProcurementSourcingValidationException(
                        "PBJ-VAL-130", $"Vendor tidak layak untuk kategori {categoryName}: {exception.Message}");
                }

                supplierName = check.SupplierName;
                if (!check.IsEligible)
                    throw new ProcurementSourcingValidationException(
                        "PBJ-VAL-130", $"{check.SupplierName} tidak layak untuk kategori {categoryName}: {string.Join(" ", check.Reasons)}");
                restricted |= check.IsRestricted;
            }

            var reason = string.IsNullOrWhiteSpace(row.RestrictedReason) ? null : row.RestrictedReason.Trim();
            if (reason is { Length: > ReasonMaxLength })
                throw new ProcurementSourcingBadRequestException($"Alasan memilih vendor dibatasi paling banyak {ReasonMaxLength} karakter.");
            if (restricted && reason == null)
                throw new ProcurementSourcingValidationException(
                    "PBJ-VAL-131", $"{supplierName} sedang dibatasi. Tuliskan alasan memilihnya.");
            plans.Add(new InvitationPlan(row.SupplierId, restricted, restricted ? reason : null));
        }

        return plans;
    }

    private Task<List<Guid>> PackageCategoryIdsAsync(Guid packageId, CancellationToken cancellationToken) =>
        _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == packageId && !i.IsDelete)
            .Select(i => i.ItemCategoryId)
            .Distinct()
            .ToListAsync(cancellationToken);

    private static PrcRfqInvitation NewInvitation(Guid rfqId, InvitationPlan plan, Guid actorUserId, DateTimeOffset now) => new()
    {
        RfqId = rfqId,
        SupplierId = plan.SupplierId,
        WasRestricted = plan.WasRestricted,
        RestrictedReason = plan.RestrictedReason,
        CreateBy = actorUserId,
        CreateDateTime = now.UtcDateTime
    };

    /// <summary>
    /// Batas waktu dari pemanggil menjadi saat UTC. Nilai tanpa zona waktu dibaca jam dinding WIB (NFR-005). Contoh:
    /// <c>2027-04-10T16:00:00</c> → <c>2027-04-10T09:00:00Z</c>.
    /// </summary>
    private static DateTimeOffset ResolveDeadline(DateTime? value)
    {
        if (!value.HasValue || value.Value == default)
            throw new ProcurementSourcingBadRequestException("Batas waktu penawaran wajib diisi.");
        return new DateTimeOffset(AppDateTimeHelper.ToUtc(value.Value), TimeSpan.Zero);
    }

    private static string RequireReason(string? value)
    {
        var reason = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (reason == null) throw new ProcurementSourcingValidationException("PBJ-VAL-148", ReasonMessage);
        if (reason.Length > ReasonMaxLength)
            throw new ProcurementSourcingBadRequestException($"Alasan paling banyak {ReasonMaxLength} karakter.");
        return reason;
    }

    private async Task EnsureNoOpenRfqAsync(Guid packageId, CancellationToken cancellationToken)
    {
        var open = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.PackageId == packageId && !x.IsDelete
                && (x.Status == ProcurementStatuses.Rfq.Draft || x.Status == ProcurementStatuses.Rfq.Sent))
            .Select(x => new { x.RfqNumber, x.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (open != null)
            throw new ProcurementSourcingConflictException("PBJ-VAL-128", open.RfqNumber == null
                ? "Paket ini masih memiliki RFQ berstatus Draf. Ubah atau kirim draf itu lebih dulu."
                : $"Paket ini masih memiliki RFQ {open.RfqNumber} berstatus {LabelOf(open.Status)}. Selesaikan RFQ itu lebih dulu.");
    }

    private async Task EnsurePackageStatusAsync(
        Guid packageId, string expected, string code, string message, CancellationToken cancellationToken)
    {
        var status = await _dbContext.PrcPackages.AsNoTracking().Where(x => x.Id == packageId).Select(x => x.Status).FirstAsync(cancellationToken);
        if (status != expected) throw new ProcurementSourcingConflictException(code, message);
    }

    private static void EnsureStatus(PrcRfq rfq, string expected)
    {
        if (rfq.Status != expected) throw RfqStatusConflict(rfq.Status);
    }

    private static void EnsureRowVersion(PrcRfq rfq, Guid expected)
    {
        if (rfq.RowVersion != expected) throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
    }

    private static ProcurementSourcingConflictException RfqStatusConflict(string status) =>
        new("PBJ-VAL-128", $"Tindakan ini tidak dapat dilakukan pada RFQ berstatus {LabelOf(status)}.");

    private static ProcurementSourcingConflictException PackageStatusConflict(string status) =>
        new("PBJ-VAL-128", $"Tindakan ini tidak dapat dilakukan pada paket berstatus {ProcurementPackageService.LabelOf(status)}.");

    private async Task<IQueryable<PrcRfq>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var packageIds = (await _packageService.GetScopedQueryAsync(user, cancellationToken)).Select(p => p.Id);
        return _dbContext.PrcRfqs.AsNoTracking().Where(x => !x.IsDelete && packageIds.Contains(x.PackageId));
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    private async Task EnsurePackageInScopeAsync(ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        if (!await _packageService.IsInScopeAsync(user, packageId, cancellationToken))
            throw new KeyNotFoundException(PackageNotFoundMessage);
    }

    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.RfqSequenceKey,
                    Prefix: ProcurementNumberSeries.RfqPrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-128", "Nomor RFQ gagal dibuat. Silakan coba lagi.");
        }
    }

    private static void Touch(PrcRfq rfq, Guid actorUserId, DateTimeOffset now)
    {
        rfq.RowVersion = Guid.NewGuid();
        rfq.UpdateBy = actorUserId;
        rfq.UpdateDateTime = now.UtcDateTime;
    }

    private static void TouchPackage(PrcPackage package, Guid actorUserId, DateTimeOffset now)
    {
        package.RowVersion = Guid.NewGuid();
        package.UpdateBy = actorUserId;
        package.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        }
        catch (DbUpdateException exception) when ((exception.InnerException as PostgresException)?.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // Dua orang membuat RFQ untuk paket yang sama bersamaan; index unik parsial IX_PrcRfq_OpenPerPackage menahan yang kedua.
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                "Paket ini baru saja mendapat RFQ lain yang belum selesai. Muat ulang paket.");
        }
    }

    private async Task<RfqResponse> BuildResponseAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new RfqResponse
            {
                Id = x.Id,
                RfqNumber = x.RfqNumber,
                Status = x.Status,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                PackageStatus = x.Package.Status,
                Deadline = x.Deadline,
                SentAt = x.SentAt,
                ExtensionCount = x.ExtensionCount,
                ClosedAt = x.ClosedAt,
                FailureReason = x.FailureReason,
                InheritedFromRfqId = x.InheritedFromRfqId,
                RowVersion = x.RowVersion,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        var quotations = await _dbContext.PrcQuotations.AsNoTracking()
            .Where(q => q.RfqId == id && !q.IsDelete)
            .OrderBy(q => q.ReceivedAt)
            .Select(q => new RfqQuotationSummaryResponse
            {
                Id = q.Id,
                SupplierId = q.SupplierId,
                SupplierName = q.Supplier!.SupplierName,
                ReceivedAt = q.ReceivedAt,
                IsLate = q.IsLate,
                IsComplete = q.IsComplete,
                Status = q.Status
            })
            .ToListAsync(cancellationToken);
        var replied = quotations.Where(q => q.Status == ProcurementStatuses.Quotation.Recorded).Select(q => q.SupplierId).ToHashSet();

        response.Invitations = await _dbContext.PrcRfqInvitations.AsNoTracking()
            .Where(i => i.RfqId == id && !i.IsDelete)
            .OrderBy(i => i.Supplier!.SupplierName)
            .Select(i => new RfqInvitationResponse
            {
                Id = i.Id,
                SupplierId = i.SupplierId,
                SupplierCode = i.Supplier!.SupplierCode,
                SupplierName = i.Supplier.SupplierName,
                WasRestricted = i.WasRestricted,
                RestrictedReason = i.RestrictedReason,
                InvitedAt = i.CreateDateTime
            })
            .ToListAsync(cancellationToken);
        foreach (var invitation in response.Invitations) invitation.HasQuotation = replied.Contains(invitation.SupplierId);

        response.Quotations = quotations;
        response.StatusLabel = LabelOf(response.Status);
        response.PackageStatusLabel = ProcurementPackageService.LabelOf(response.PackageStatus);
        response.IsDeadlinePassed = response.Deadline <= DateTimeOffset.UtcNow;
        return response;
    }

    /// <summary>Jejak audit tanpa harga (PBJ-PS-PERM bagian 6).</summary>
    private Task AuditAsync(string action, PrcRfq rfq, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan RFQ pengadaan.", new
        {
            EntityId = rfq.Id,
            rfq.RfqNumber,
            rfq.PackageId,
            rfq.Status,
            ActorUserId = actorUserId
        });
}

/// <summary>Berkas PDF dokumen RFQ beserta nama berkasnya. Contoh: <c>rfq-RFQ-000007.pdf</c>.</summary>
public sealed record ProcurementRfqDocument(byte[] Content, string FileName);
