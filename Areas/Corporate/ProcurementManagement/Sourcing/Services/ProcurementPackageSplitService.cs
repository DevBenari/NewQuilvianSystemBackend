using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Pecah paket (BE-PBJ-PS-015; PBJ-DEC-083; PBJ-PS-STATE 1.0 bagian 1; PBJ-PS-VAL <c>PBJ-VAL-144</c>, <c>148</c>).
/// </summary>
/// <remarks>
/// <para><b>Kapan boleh.</b> Status <c>DRAFT</c>, <c>PREPARATION_RETURNED</c>, <c>READY_FOR_RFQ</c>, <c>RFQ_OPEN</c>,
/// <c>EVALUATION</c>; belum pernah ada penetapan yang diajukan; tidak semua barang dipilih. Selain itu 409 <c>PBJ-VAL-144</c>.</para>
/// <para><b>Yang dipindah.</b> Barang terpilih beserta sumber baris PR dan kriteria teknisnya pindah ke paket baru (baris tetap,
/// <c>PackageId</c> berganti). Baris PR dipindah lewat service pemilik PR (lepas lalu tandai). Evaluator dan checklist disalin.</para>
/// <para><b>Yang disalin.</b> Setiap RFQ paket sumber menjadi RFQ warisan berstatus sama (<c>InheritedFromRfqId</c>, tanpa nomor
/// karena nomor RFQ unik). Penawaran yang memuat barang terpilih disalin (<c>SourceQuotationId</c>) hanya dengan baris barang itu;
/// hasil evaluasi baris tersebut ikut disalin (<c>SourceResultId</c>). Baris asal dihapus lunak dan total penawaran asal dihitung
/// ulang. Riwayat negosiasi tetap di penawaran asal; harga terkini sesudah negosiasi terbawa pada baris salinan.</para>
/// <para><b>Metode tidak dihitung ulang.</b> Paket baru menyalin metode beserta aturannya; HPS dan HPS disetujui dibagi menurut
/// barang yang dipindah. Paket sumber yang sudah bernomor membuat paket baru langsung bernomor.</para>
/// <para><b>Contoh:</b> PKT-000012 (kursi roda Rp 150.000.000 + tongkat Rp 30.000.000, metode Pembandingan Penawaran, tiga
/// penawaran) dipecah: tongkat pindah ke PKT-000013 bermetode sama, membawa tiga penawaran tongkat; HPS PKT-000012 menjadi
/// Rp 150.000.000.</para>
/// </remarks>
public sealed class ProcurementPackageSplitService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string NotFoundMessage = "Paket tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";

    private static readonly IReadOnlySet<string> SplittableStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Package.Draft,
        ProcurementStatuses.Package.PreparationReturned,
        ProcurementStatuses.Package.ReadyForRfq,
        ProcurementStatuses.Package.RfqOpen,
        ProcurementStatuses.Package.Evaluation
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementPackageService _packageService;
    private readonly ProcurementPurchaseRequestService _purchaseRequestService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementPackageSplitService(
        ApplicationDbContext dbContext,
        ProcurementPackageService packageService,
        ProcurementPurchaseRequestService purchaseRequestService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _packageService = packageService;
        _purchaseRequestService = purchaseRequestService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    public async Task<SplitPackageResponse> SplitAsync(
        ClaimsPrincipal user, Guid id, SplitPackageRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var reason = request.Reason?.Trim();
        if (string.IsNullOrEmpty(reason))
            throw new ProcurementSourcingValidationException("PBJ-VAL-148", "Tuliskan alasannya.");
        var title = request.NewTitle?.Trim() ?? string.Empty;
        if (title.Length == 0) throw new ProcurementSourcingBadRequestException("Judul paket baru wajib diisi.");
        var selectedIds = (request.PackageItemIds ?? new List<Guid>()).Where(x => x != Guid.Empty).Distinct().ToList();
        if (selectedIds.Count == 0) throw new ProcurementSourcingBadRequestException("Pilih barang yang dipindah ke paket baru.");

        if (!await _packageService.IsInScopeAsync(user, id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
        var source = await _dbContext.PrcPackages.FirstAsync(x => x.Id == id, cancellationToken);
        if (!SplittableStatuses.Contains(source.Status))
            throw Refuse($"status {ProcurementPackageService.LabelOf(source.Status)}.");
        if (source.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        if (await _dbContext.PrcPackageAwards.AsNoTracking().AnyAsync(x => x.PackageId == id && !x.IsDelete && x.SubmittedAt != null, cancellationToken))
            throw Refuse("penetapan penyedia sudah pernah diajukan.");

        var items = await _dbContext.PrcPackageItems
            .Where(x => x.PackageId == id && !x.IsDelete)
            .Include(x => x.Sources)
            .ToListAsync(cancellationToken);
        var moved = items.Where(x => selectedIds.Contains(x.Id)).ToList();
        if (moved.Count != selectedIds.Count)
            throw new KeyNotFoundException("Barang paket tidak ditemukan. Muat ulang paket.");
        if (moved.Count == items.Count)
            throw Refuse("semua barang dipilih. Ubah judul paket ini atau batalkan paket bila tidak jadi diproses.");

        // Nomor dibuat lebih dulu; nomor yang terlanjur dialokasikan tidak dipakai ulang bila penyimpanan gagal (PBJ-DEC-031).
        var newNumber = source.PackageNumber == null ? null : await AllocateNumberAsync(actorUserId, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var movedHps = moved.Sum(x => x.HpsAmount);
        var target = new PrcPackage
        {
            PackageNumber = newNumber,
            Title = title,
            ProcurementTypeId = source.ProcurementTypeId,
            FiscalYear = source.FiscalYear,
            PackagePlanId = source.PackagePlanId,
            SplitFromPackageId = source.Id,
            Status = source.Status,
            MethodId = source.MethodId,
            MethodCode = source.MethodCode,
            MethodName = source.MethodName,
            MethodMinHpsAmount = source.MethodMinHpsAmount,
            MethodMaxHpsAmount = source.MethodMaxHpsAmount,
            MethodMinimumQuotationCount = source.MethodMinimumQuotationCount,
            MethodRequiresTechnicalEvaluation = source.MethodRequiresTechnicalEvaluation,
            IsMethodOutOfRange = source.IsMethodOutOfRange,
            MethodDeviationReason = source.MethodDeviationReason,
            HpsTotal = movedHps,
            ApprovedHpsTotal = source.ApprovedHpsTotal.HasValue ? movedHps : null,
            PreparationWorkflowInstanceId = source.PreparationWorkflowInstanceId,
            PreparationSubmissionCount = source.PreparationSubmissionCount,
            PreparationSubmittedAt = source.PreparationSubmittedAt,
            PreparationApprovedAt = source.PreparationApprovedAt,
            PicUserId = source.PicUserId,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        var movedItemIds = moved.Select(x => x.Id).ToHashSet();
        var lineIds = moved.SelectMany(x => x.Sources)
            .Where(s => !s.IsDelete && !s.IsReleased)
            .Select(s => s.PurchaseRequestLineId).Distinct().ToList();

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        _dbContext.PrcPackages.Add(target);
        foreach (var item in moved)
        {
            item.PackageId = target.Id;
            item.UpdateBy = actorUserId;
            item.UpdateDateTime = now.UtcDateTime;
        }
        await CopyEvaluatorsAndChecklistAsync(source.Id, target.Id, actorUserId, now, cancellationToken);
        var copiedQuotations = await CopyRfqsAndQuotationsAsync(source.Id, target.Id, movedItemIds, items, actorUserId, now, cancellationToken);

        // Baris PR pindah paket lewat service pemiliknya (PBJ-PP-INT 1.2 §2): lepas dari paket sumber, tandai ke paket baru.
        await _purchaseRequestService.ReleaseLinesAsync(lineIds, source.Id, actorUserId, now, reason, cancellationToken);
        await _purchaseRequestService.MarkLinesPackagedAsync(lineIds, target.Id, actorUserId, now, cancellationToken);

        source.HpsTotal = items.Where(x => !movedItemIds.Contains(x.Id)).Sum(x => x.HpsAmount);
        if (source.ApprovedHpsTotal.HasValue) source.ApprovedHpsTotal = Math.Max(0, source.ApprovedHpsTotal.Value - movedHps);
        source.RowVersion = Guid.NewGuid();
        source.UpdateBy = actorUserId;
        source.UpdateDateTime = now.UtcDateTime;

        var snapshot = new { SourcePackageId = source.Id, NewPackageId = target.Id, PackageItemIds = moved.Select(x => x.Id).ToList(), PurchaseRequestLineIds = lineIds, CopiedQuotations = copiedQuotations };
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, source.Id, source.PackageNumber, ProcurementDocumentHistoryActions.Split,
            source.Status, source.Status, reason, snapshot, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, target.Id, target.PackageNumber, ProcurementDocumentHistoryActions.Split,
            null, target.Status, reason, snapshot, actorUserId, now);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        }
        await transaction.CommitAsync(cancellationToken);

        await _loggerService.AuditAsync(LogCategory, "ProcurementPackage.Split", "Paket pengadaan dipecah.", new
        {
            EntityId = source.Id,
            NewPackageId = target.Id,
            ItemCount = moved.Count,
            ActorUserId = actorUserId
        });
        return new SplitPackageResponse
        {
            SourcePackage = await _packageService.GetByIdAsync(user, source.Id, cancellationToken),
            NewPackage = await _packageService.GetByIdAsync(user, target.Id, cancellationToken)
        };
    }

    private static ProcurementSourcingConflictException Refuse(string cause) =>
        new("PBJ-VAL-144", $"Paket ini tidak dapat dipecah sekarang: {cause}");

    private async Task CopyEvaluatorsAndChecklistAsync(Guid sourceId, Guid targetId, Guid actorUserId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var evaluators = await _dbContext.PrcPackageEvaluators.AsNoTracking()
            .Where(x => x.PackageId == sourceId && !x.IsDelete)
            .ToListAsync(cancellationToken);
        _dbContext.PrcPackageEvaluators.AddRange(evaluators.Select(x => new PrcPackageEvaluator
        {
            PackageId = targetId,
            EvaluatorUserId = x.EvaluatorUserId,
            AssignedByUserId = x.AssignedByUserId,
            IsActive = x.IsActive,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }));

        var checklist = await _dbContext.PrcPackageChecklistItems.AsNoTracking()
            .Where(x => x.PackageId == sourceId && !x.IsDelete)
            .ToListAsync(cancellationToken);
        _dbContext.PrcPackageChecklistItems.AddRange(checklist.Select(x => new PrcPackageChecklistItem
        {
            PackageId = targetId,
            DocumentTypeId = x.DocumentTypeId,
            DocumentTypeCode = x.DocumentTypeCode,
            DocumentTypeName = x.DocumentTypeName,
            IsRequired = x.IsRequired,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }));
    }

    /// <summary>
    /// Salin RFQ (sebagai RFQ warisan) dan penawaran yang memuat barang terpilih, beserta hasil evaluasi barisnya. Mengembalikan
    /// jumlah penawaran yang disalin.
    /// </summary>
    private async Task<int> CopyRfqsAndQuotationsAsync(
        Guid sourceId, Guid targetId, IReadOnlySet<Guid> movedItemIds, IReadOnlyCollection<PrcPackageItem> items,
        Guid actorUserId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var rfqs = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.PackageId == sourceId && !x.IsDelete)
            .Include(x => x.Invitations.Where(i => !i.IsDelete))
            .ToListAsync(cancellationToken);
        var rfqMap = new Dictionary<Guid, Guid>();
        foreach (var rfq in rfqs)
        {
            var copy = new PrcRfq
            {
                PackageId = targetId,
                RfqNumber = null,
                Status = rfq.Status,
                SentAt = rfq.SentAt,
                Deadline = rfq.Deadline,
                ExtensionCount = rfq.ExtensionCount,
                ClosedAt = rfq.ClosedAt,
                FailureReason = rfq.FailureReason,
                InheritedFromRfqId = rfq.Id,
                RowVersion = Guid.NewGuid(),
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            };
            _dbContext.PrcRfqs.Add(copy);
            _dbContext.PrcRfqInvitations.AddRange(rfq.Invitations.Select(i => new PrcRfqInvitation
            {
                RfqId = copy.Id,
                SupplierId = i.SupplierId,
                WasRestricted = i.WasRestricted,
                RestrictedReason = i.RestrictedReason,
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            }));
            rfqMap[rfq.Id] = copy.Id;
        }

        var quantities = items.ToDictionary(x => x.Id, x => x.Quantity);
        var quotations = await _dbContext.PrcQuotations
            .Where(x => x.PackageId == sourceId && !x.IsDelete && x.Status != ProcurementStatuses.Quotation.Void)
            .Include(x => x.Lines.Where(l => !l.IsDelete))
            .ToListAsync(cancellationToken);
        var copied = 0;
        foreach (var quotation in quotations)
        {
            var movedLines = quotation.Lines.Where(l => movedItemIds.Contains(l.PackageItemId)).ToList();
            if (movedLines.Count == 0 || !rfqMap.TryGetValue(quotation.RfqId, out var targetRfqId)) continue;

            var copy = new PrcQuotation
            {
                RfqId = targetRfqId,
                PackageId = targetId,
                SupplierId = quotation.SupplierId,
                ReceivedAt = quotation.ReceivedAt,
                RecordedByUserId = quotation.RecordedByUserId,
                IsLate = quotation.IsLate,
                IsComplete = movedLines.Count == movedItemIds.Count,
                TaxPercent = quotation.TaxPercent,
                Status = quotation.Status,
                SourceQuotationId = quotation.Id,
                RowVersion = Guid.NewGuid(),
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            };
            _dbContext.PrcQuotations.Add(copy);
            var copiedLines = new List<PrcQuotationLine>();
            foreach (var line in movedLines)
            {
                var lineCopy = new PrcQuotationLine
                {
                    QuotationId = copy.Id,
                    PackageItemId = line.PackageItemId,
                    OfferedUnitPriceBeforeTax = line.OfferedUnitPriceBeforeTax,
                    CurrentUnitPriceBeforeTax = line.CurrentUnitPriceBeforeTax,
                    FinalUnitPrice = line.FinalUnitPrice,
                    LineAmount = line.LineAmount,
                    SourceQuotationLineId = line.Id,
                    CreateBy = actorUserId,
                    CreateDateTime = now.UtcDateTime
                };
                _dbContext.PrcQuotationLines.Add(lineCopy);
                copiedLines.Add(lineCopy);
                await CopyEvaluationResultsAsync(line.Id, lineCopy.Id, actorUserId, now, cancellationToken);

                line.IsDelete = true;
                line.DeleteBy = actorUserId;
                line.DeleteDateTime = now.UtcDateTime;
            }
            ApplyTotals(copy, copiedLines, quantities);

            var remaining = quotation.Lines.Where(l => !movedItemIds.Contains(l.PackageItemId)).ToList();
            quotation.IsComplete = remaining.Count == items.Count - movedItemIds.Count;
            ApplyTotals(quotation, remaining, quantities);
            quotation.RowVersion = Guid.NewGuid();
            quotation.UpdateBy = actorUserId;
            quotation.UpdateDateTime = now.UtcDateTime;
            copied++;
        }

        return copied;
    }

    private async Task CopyEvaluationResultsAsync(Guid sourceLineId, Guid targetLineId, Guid actorUserId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var results = await _dbContext.PrcTechnicalEvaluationResults
            .Where(x => x.QuotationLineId == sourceLineId && !x.IsDelete)
            .ToListAsync(cancellationToken);
        foreach (var result in results)
        {
            _dbContext.PrcTechnicalEvaluationResults.Add(new PrcTechnicalEvaluationResult
            {
                QuotationLineId = targetLineId,
                CriterionId = result.CriterionId,
                EvaluatorUserId = result.EvaluatorUserId,
                Result = result.Result,
                Reason = result.Reason,
                EvaluatedAt = result.EvaluatedAt,
                SourceResultId = result.Id,
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            });
            result.IsDelete = true;
            result.DeleteBy = actorUserId;
            result.DeleteDateTime = now.UtcDateTime;
        }
    }

    /// <summary>Rumus total sama dengan <c>ProcurementQuotationService</c>: sebelum pajak dari harga terkini × jumlah barang.</summary>
    private static void ApplyTotals(PrcQuotation quotation, IReadOnlyCollection<PrcQuotationLine> lines, IReadOnlyDictionary<Guid, decimal> quantities)
    {
        quotation.TotalBeforeTax = lines.Sum(l => Math.Round(l.CurrentUnitPriceBeforeTax * quantities[l.PackageItemId], 2, MidpointRounding.AwayFromZero));
        quotation.TotalAmount = lines.Sum(l => l.LineAmount);
        quotation.TaxAmount = quotation.TotalAmount - quotation.TotalBeforeTax;
    }

    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.PackageSequenceKey,
                    Prefix: ProcurementNumberSeries.PackagePrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-128", "Nomor paket gagal dibuat. Silakan coba lagi.");
        }
    }
}
