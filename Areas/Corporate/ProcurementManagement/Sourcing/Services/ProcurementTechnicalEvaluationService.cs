using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Evaluasi teknis tanpa harga oleh evaluator yang ditunjuk per paket (BE-PBJ-PS-011; PBJ-PS-API 1.0 §Technical Evaluation;
/// PBJ-PS-VAL <c>PBJ-VAL-128</c>, <c>135</c>, <c>136</c>; PBJ-DEC-074, 079, 080).
/// </summary>
/// <remarks>
/// <para><b>Cakupan per penugasan.</b> Hanya paket yang menugaskan pengguna login sebagai evaluator aktif
/// (<c>PrcPackageEvaluator</c>) yang terlihat; paket lain dijawab 404, walaupun pengguna memegang izin paket. Evaluator
/// tidak membutuhkan <c>ProcurementPackage : Read</c>.</para>
/// <para><b>Tanpa harga.</b> Respons hanya memuat barang, spesifikasi, kriteria, vendor, waktu terima, dan hasil penilaian
/// (PBJ-AC-029). Lampiran harga disaring <c>ProcurementSourcingAttachmentCategoryPolicy</c> (BE-PBJ-PS-006).</para>
/// <para><b>Penilaian.</b> <c>PASS</c>/<c>FAIL</c> per baris penawaran × kriteria; <c>FAIL</c> wajib beralasan (422
/// <c>PBJ-VAL-136</c>). Pencatat penawaran tidak boleh menilai penawaran itu (403 <c>PBJ-VAL-135</c>). Hanya saat paket
/// <c>EVALUATION</c> dan penawaran <c>RECORDED</c> pada RFQ yang masih berlaku. Penilaian yang diubah tidak ditimpa: baris lama
/// dihapus lunak dan baris baru ditulis, sehingga evaluator, waktu, dan alasan setiap versi tetap tersimpan (PBJ-DEC-074).
/// Contoh: Dedi menandai penawaran PT Alkes Maju <c>FAIL</c> pada "rangka baja, beban 120 kg" dengan alasan "brosur menyebut
/// beban maksimum 100 kg".</para>
/// </remarks>
public sealed class ProcurementTechnicalEvaluationService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string NotAssignedMessage = "Paket tidak ditemukan atau tidak ditugaskan kepada Anda.";
    private const string QuotationNotFoundMessage = "Penawaran tidak ditemukan pada paket ini.";
    private const int ReasonMaxLength = 500;

    public const string ConclusionPass = ProcurementStatuses.TechnicalEvaluationResult.Pass;
    public const string ConclusionFail = ProcurementStatuses.TechnicalEvaluationResult.Fail;
    public const string ConclusionIncomplete = "INCOMPLETE";

    /// <summary>RFQ yang penawarannya masih dinilai; penawaran RFQ gagal/dibatalkan adalah riwayat (BE-PBJ-PS-009 D-11).</summary>
    private static readonly string[] LiveRfqStatuses = [ProcurementStatuses.Rfq.Sent, ProcurementStatuses.Rfq.Closed];

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public ProcurementTechnicalEvaluationService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ baca

    /// <summary>Paket yang menugaskan saya, beserta kemajuan penilaian saya.</summary>
    public async Task<PagedResult<EvaluationPackageListItem>> GetAssignedAsync(
        ClaimsPrincipal user, TechnicalEvaluationQuery request, CancellationToken cancellationToken)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        var query = _dbContext.PrcPackageEvaluators.AsNoTracking()
            .Where(e => e.EvaluatorUserId == userId && e.IsActive && !e.IsDelete && !e.Package!.IsDelete);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(e => e.Package!.Status == request.Status.Trim());
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(e => e.Package!.Title.ToUpper().Contains(search)
                || (e.Package.PackageNumber != null && e.Package.PackageNumber.ToUpper().Contains(search)));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(e => e.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(e => new EvaluationPackageListItem
            {
                PackageId = e.PackageId,
                PackageNumber = e.Package!.PackageNumber,
                Title = e.Package.Title,
                Status = e.Package.Status,
                MethodName = e.Package.MethodName,
                MethodRequiresTechnicalEvaluation = e.Package.MethodRequiresTechnicalEvaluation,
                ItemCount = e.Package.Items.Count(i => !i.IsDelete),
                AssignedAt = e.CreateDateTime
            })
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            var progress = await ProgressAsync(item.PackageId, userId, cancellationToken);
            item.StatusLabel = ProcurementPackageService.LabelOf(item.Status);
            item.QuotationCount = progress.QuotationCount;
            item.AssessableCount = progress.Assessable;
            item.EvaluatedCount = progress.Evaluated;
            item.CanEvaluate = item.Status == ProcurementStatuses.Package.Evaluation;
        }

        return new PagedResult<EvaluationPackageListItem>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize), Items = items
        };
    }

    /// <summary>Barang, spesifikasi, kriteria, dan penawaran tanpa harga untuk paket yang menugaskan saya.</summary>
    public async Task<EvaluationPackageResponse> GetPackageAsync(ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        await EnsureAssignedAsync(userId, packageId, cancellationToken);
        return await BuildResponseAsync(packageId, userId, cancellationToken);
    }

    // ------------------------------------------------------------------ tulis

    /// <summary>Isi atau perbarui penilaian saya atas satu penawaran (sebagian atau seluruh butir).</summary>
    public async Task<EvaluationPackageResponse> SubmitAsync(
        ClaimsPrincipal user, Guid packageId, Guid quotationId, SubmitEvaluationResultRequest request, CancellationToken cancellationToken)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        await EnsureAssignedAsync(userId, packageId, cancellationToken);
        var quotation = await _dbContext.PrcQuotations.AsNoTracking()
            .Where(q => q.Id == quotationId && q.PackageId == packageId && !q.IsDelete)
            .Select(q => new { q.Id, q.Status, q.RecordedByUserId, RfqStatus = q.Rfq!.Status, PackageStatus = q.Package!.Status })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(QuotationNotFoundMessage);
        if (quotation.RecordedByUserId == userId)
            throw new ProcurementSourcingForbiddenException("Anda mencatat penawaran ini, sehingga tidak dapat mengevaluasinya.", "PBJ-VAL-135");
        if (quotation.PackageStatus != ProcurementStatuses.Package.Evaluation)
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                $"Penilaian hanya dapat diisi saat paket berstatus Evaluasi, bukan {ProcurementPackageService.LabelOf(quotation.PackageStatus)}.");
        if (quotation.Status != ProcurementStatuses.Quotation.Recorded || !LiveRfqStatuses.Contains(quotation.RfqStatus))
            throw new ProcurementSourcingConflictException("PBJ-VAL-128", "Penawaran ini sudah dibatalkan atau RFQ-nya tidak berlaku lagi.");

        var rows = await ValidateAsync(quotationId, request.Results, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var lineIds = rows.Select(r => r.QuotationLineId).Distinct().ToList();
        var existing = await _dbContext.PrcTechnicalEvaluationResults
            .Where(x => lineIds.Contains(x.QuotationLineId) && x.EvaluatorUserId == userId && !x.IsDelete)
            .ToListAsync(cancellationToken);
        var replaced = new List<PrcTechnicalEvaluationResult>();
        var added = new List<PrcTechnicalEvaluationResult>();
        foreach (var row in rows)
        {
            var current = existing.FirstOrDefault(x => x.QuotationLineId == row.QuotationLineId && x.CriterionId == row.CriterionId);
            if (current != null && current.Result == row.Result && current.Reason == row.Reason) continue;
            if (current != null)
            {
                current.IsDelete = true;
                current.DeleteBy = userId;
                current.DeleteDateTime = now.UtcDateTime;
                replaced.Add(current);
            }
            added.Add(new PrcTechnicalEvaluationResult
            {
                QuotationLineId = row.QuotationLineId,
                CriterionId = row.CriterionId,
                EvaluatorUserId = userId,
                Result = row.Result,
                Reason = row.Reason,
                EvaluatedAt = now,
                CreateBy = userId,
                CreateDateTime = now.UtcDateTime
            });
        }

        if (added.Count > 0)
        {
            // Versi lama dihapus lunak lebih dulu, baru versi baru ditulis: index unik (baris, kriteria, evaluator) hanya
            // menghitung baris yang belum dihapus, dan urutan dua simpan ini menjaganya tidak bentrok.
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            if (replaced.Count > 0) await SaveAsync(cancellationToken);
            _dbContext.PrcTechnicalEvaluationResults.AddRange(added);
            await SaveAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        await _loggerService.AuditAsync(LogCategory, "ProcurementTechnicalEvaluation.Submit", "Penilaian teknis penawaran.", new
        {
            PackageId = packageId,
            QuotationId = quotationId,
            EvaluatorUserId = userId,
            Written = added.Count,
            Replaced = replaced.Count,
            FailCount = added.Count(x => x.Result == ConclusionFail)
        });
        return await BuildResponseAsync(packageId, userId, cancellationToken);
    }

    // ------------------------------------------------------------------ bantuan

    private sealed record ResultRow(Guid QuotationLineId, Guid CriterionId, string Result, string? Reason);

    private sealed record Progress(int QuotationCount, int Assessable, int Evaluated);

    /// <summary>
    /// Butir sah: baris milik penawaran ini, kriteria milik barang baris itu, tanpa pasangan ganda, hasil <c>PASS</c>/<c>FAIL</c>,
    /// alasan wajib untuk <c>FAIL</c> (422 <c>PBJ-VAL-136</c>).
    /// </summary>
    private async Task<List<ResultRow>> ValidateAsync(
        Guid quotationId, IReadOnlyCollection<EvaluationResultRequest>? results, CancellationToken cancellationToken)
    {
        var requests = (results ?? []).ToList();
        if (requests.Count == 0) throw new ProcurementSourcingBadRequestException("Isi sekurangnya satu penilaian.");
        if (requests.Select(x => (x.QuotationLineId, x.CriterionId)).Distinct().Count() != requests.Count)
            throw new ProcurementSourcingBadRequestException("Pasangan baris dan kriteria yang sama disebut lebih dari sekali.");

        var lines = await _dbContext.PrcQuotationLines.AsNoTracking()
            .Where(l => l.QuotationId == quotationId && !l.IsDelete)
            .Select(l => new { l.Id, l.PackageItemId })
            .ToDictionaryAsync(l => l.Id, l => l.PackageItemId, cancellationToken);
        var itemIds = lines.Values.Distinct().ToList();
        var criteria = await _dbContext.PrcTechnicalCriteria.AsNoTracking()
            .Where(c => itemIds.Contains(c.PackageItemId) && !c.IsDelete)
            .Select(c => new { c.Id, c.PackageItemId })
            .ToDictionaryAsync(c => c.Id, c => c.PackageItemId, cancellationToken);

        var rows = new List<ResultRow>();
        foreach (var request in requests)
        {
            if (!lines.TryGetValue(request.QuotationLineId, out var itemId))
                throw new ProcurementSourcingBadRequestException("Baris penawaran tidak ditemukan pada penawaran ini. Muat ulang paket.");
            if (!criteria.TryGetValue(request.CriterionId, out var criterionItemId) || criterionItemId != itemId)
                throw new ProcurementSourcingBadRequestException("Kriteria tidak berlaku untuk barang pada baris itu. Muat ulang paket.");

            var result = request.Result?.Trim().ToUpperInvariant() ?? string.Empty;
            if (result != ConclusionPass && result != ConclusionFail)
                throw new ProcurementSourcingBadRequestException("Hasil penilaian harus PASS atau FAIL.");
            var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
            if (reason is { Length: > ReasonMaxLength })
                throw new ProcurementSourcingBadRequestException($"Alasan paling banyak {ReasonMaxLength} karakter.");
            if (result == ConclusionFail && reason == null)
                throw new ProcurementSourcingValidationException("PBJ-VAL-136", "Tuliskan alasan penawaran tidak lulus.");
            rows.Add(new ResultRow(request.QuotationLineId, request.CriterionId, result, reason));
        }

        return rows;
    }

    private async Task EnsureAssignedAsync(Guid userId, Guid packageId, CancellationToken cancellationToken)
    {
        var assigned = userId != Guid.Empty && await _dbContext.PrcPackageEvaluators.AsNoTracking()
            .AnyAsync(e => e.PackageId == packageId && e.EvaluatorUserId == userId && e.IsActive && !e.IsDelete && !e.Package!.IsDelete,
                cancellationToken);
        if (!assigned) throw new KeyNotFoundException(NotAssignedMessage);
    }

    /// <summary>Penawaran yang masih dinilai: <c>RECORDED</c> pada RFQ <c>SENT</c>/<c>CLOSED</c>.</summary>
    private IQueryable<PrcQuotation> LiveQuotations(Guid packageId) =>
        _dbContext.PrcQuotations.AsNoTracking()
            .Where(q => q.PackageId == packageId && !q.IsDelete && q.Status == ProcurementStatuses.Quotation.Recorded
                && LiveRfqStatuses.Contains(q.Rfq!.Status));

    private async Task<Progress> ProgressAsync(Guid packageId, Guid userId, CancellationToken cancellationToken)
    {
        var quotations = await LiveQuotations(packageId).Select(q => new { q.Id, q.RecordedByUserId }).ToListAsync(cancellationToken);
        var mine = quotations.Where(q => q.RecordedByUserId != userId).Select(q => q.Id).ToList();
        var lineItems = await _dbContext.PrcQuotationLines.AsNoTracking()
            .Where(l => mine.Contains(l.QuotationId) && !l.IsDelete)
            .Select(l => l.PackageItemId)
            .ToListAsync(cancellationToken);
        var criteriaPerItem = await _dbContext.PrcTechnicalCriteria.AsNoTracking()
            .Where(c => c.PackageItem!.PackageId == packageId && !c.IsDelete)
            .GroupBy(c => c.PackageItemId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.Count, cancellationToken);
        var assessable = lineItems.Sum(itemId => criteriaPerItem.GetValueOrDefault(itemId));
        var evaluated = await _dbContext.PrcTechnicalEvaluationResults.AsNoTracking()
            .CountAsync(r => r.EvaluatorUserId == userId && !r.IsDelete && mine.Contains(r.QuotationLine!.QuotationId)
                && !r.QuotationLine.IsDelete && !r.Criterion!.IsDelete, cancellationToken);
        return new Progress(quotations.Count, assessable, evaluated);
    }

    private async Task<EvaluationPackageResponse> BuildResponseAsync(Guid packageId, Guid userId, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcPackages.AsNoTracking()
            .Where(p => p.Id == packageId)
            .Select(p => new EvaluationPackageResponse
            {
                PackageId = p.Id,
                PackageNumber = p.PackageNumber,
                Title = p.Title,
                Status = p.Status,
                MethodName = p.MethodName,
                MethodRequiresTechnicalEvaluation = p.MethodRequiresTechnicalEvaluation
            })
            .FirstAsync(cancellationToken);
        response.StatusLabel = ProcurementPackageService.LabelOf(response.Status);
        response.CanEvaluate = response.Status == ProcurementStatuses.Package.Evaluation;

        response.Items = await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == packageId && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .Select(i => new EvaluationItemResponse
            {
                PackageItemId = i.Id,
                LineNo = i.LineNo,
                ItemCode = i.Item!.ItemCode,
                ItemName = i.Item.ItemName,
                Specification = i.Specification,
                Quantity = i.Quantity,
                MeasurementName = i.Item.Measurement!.MeasurementName,
                Criteria = i.Criteria.Where(c => !c.IsDelete).OrderBy(c => c.CriterionNo)
                    .Select(c => new EvaluationCriterionResponse { Id = c.Id, CriterionNo = c.CriterionNo, CriterionText = c.CriterionText })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
        var criteriaByItem = response.Items.ToDictionary(i => i.PackageItemId, i => i.Criteria.Select(c => c.Id).ToList());

        var quotations = await LiveQuotations(packageId)
            .OrderBy(q => q.ReceivedAt)
            .Select(q => new
            {
                q.Id, q.RfqId, q.Rfq!.RfqNumber, RfqStatus = q.Rfq.Status, q.SupplierId, q.Supplier!.SupplierName,
                q.ReceivedAt, q.IsLate, q.IsComplete, q.Status, q.RecordedByUserId,
                Lines = q.Lines.Where(l => !l.IsDelete).Select(l => new { l.Id, l.PackageItemId }).ToList()
            })
            .ToListAsync(cancellationToken);
        var lineIds = quotations.SelectMany(q => q.Lines.Select(l => l.Id)).ToList();
        var myResults = await _dbContext.PrcTechnicalEvaluationResults.AsNoTracking()
            .Where(r => lineIds.Contains(r.QuotationLineId) && r.EvaluatorUserId == userId && !r.IsDelete && !r.Criterion!.IsDelete)
            .Select(r => new { r.QuotationLineId, r.CriterionId, r.Result, r.Reason, r.EvaluatedAt })
            .ToListAsync(cancellationToken);

        foreach (var q in quotations)
        {
            var recordedByMe = q.RecordedByUserId == userId;
            var lines = q.Lines.Select(l => new EvaluationQuotationLineResponse
            {
                QuotationLineId = l.Id,
                PackageItemId = l.PackageItemId,
                MyResults = myResults.Where(r => r.QuotationLineId == l.Id)
                    .Select(r => new EvaluationResultResponse { CriterionId = r.CriterionId, Result = r.Result, Reason = r.Reason, EvaluatedAt = r.EvaluatedAt })
                    .ToList()
            }).ToList();
            var pairs = q.Lines.Sum(l => criteriaByItem.TryGetValue(l.PackageItemId, out var c) ? c.Count : 0);
            var results = lines.SelectMany(l => l.MyResults).ToList();
            response.Quotations.Add(new EvaluationQuotationResponse
            {
                QuotationId = q.Id,
                RfqId = q.RfqId,
                RfqNumber = q.RfqNumber,
                SupplierId = q.SupplierId,
                SupplierName = q.SupplierName,
                ReceivedAt = q.ReceivedAt,
                IsLate = q.IsLate,
                IsComplete = q.IsComplete,
                IsValid = ProcurementQuotationService.IsValid(q.Status, q.IsLate, q.IsComplete, q.RfqStatus),
                RecordedByMe = recordedByMe,
                CanEvaluate = response.CanEvaluate && !recordedByMe,
                MyConclusion = results.Any(r => r.Result == ConclusionFail) ? ConclusionFail
                    : results.Count >= pairs ? ConclusionPass : ConclusionIncomplete,
                Lines = lines
            });
        }

        return response;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when ((exception.InnerException as PostgresException)?.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-090",
                "Penilaian ini baru saja diubah di layar lain. Muat ulang paket lalu ulangi.");
        }
    }
}
