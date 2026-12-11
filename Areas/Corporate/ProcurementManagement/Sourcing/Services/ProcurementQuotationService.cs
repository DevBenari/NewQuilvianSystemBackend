using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Pencatatan penawaran vendor oleh Tim Pengadaan (BE-PBJ-PS-010; PBJ-PS-API 1.0 §Procurement Quotation; PBJ-PS-STATE 1.1
/// bagian 3; PBJ-PS-VAL <c>PBJ-VAL-090</c>, <c>128</c>, <c>133</c>, <c>134</c>, <c>148</c>; PBJ-DEC-067, 074, 081, 084).
/// </summary>
/// <remarks>
/// <para><b>Catat.</b> RFQ <c>SENT</c>/<c>CLOSED</c> dalam cakupan; vendor diundang (422 <c>PBJ-VAL-133</c>); belum ada
/// catatan <c>RECORDED</c> vendor itu di RFQ yang sama (409 <c>PBJ-VAL-134</c>). <c>IsLate</c> = waktu terima &gt; batas waktu
/// RFQ (PBJ-DEC-081); <c>IsComplete</c> = semua barang paket ditawar. PPN bawaan dari <c>MstSupplier</c> (kena pajak →
/// tarifnya, selain itu 0). Harga akhir per baris = round(harga sebelum pajak × (1 + PPN%), 2) dan jumlah baris =
/// round(harga akhir × kuantitas, 2) (PBJ-DEC-084). Contoh <c>AT-PS-25</c>: Rp 2.500.000 + PPN 11% → Rp 2.775.000,00.</para>
/// <para><b>Pencatat tersimpan</b> (<c>RecordedByUserId</c>) untuk pemisahan pencatat dan evaluator (PBJ-DEC-074). Ubah hanya
/// oleh pencatatnya dan hanya sebelum ada hasil evaluasi atau negosiasi; batalkan catatan salah dengan alasan, selama tidak
/// dipakai penetapan yang masih hidup.</para>
/// <para><b>Harga tertutup</b> bagi pengguna tanpa <c>ProcurementPackage : ReadPrice</c> (PBJ-DEC-079) dan tidak pernah masuk
/// logger maupun cuplikan riwayat (NFR-006). Penawaran pada RFQ <c>FAILED</c>/<c>CANCELLED</c> tetap tersimpan sebagai
/// riwayat dan tidak dihitung sah (BE-PBJ-PS-009 D-11).</para>
/// </remarks>
public sealed class ProcurementQuotationService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string NotFoundMessage = "Penawaran tidak ditemukan atau di luar cakupan Anda.";
    private const string RfqNotFoundMessage = "RFQ tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const int ReasonMaxLength = 500;

    /// <summary>Selisih jam perangkat pencatat yang masih diterima untuk "waktu terima tidak di masa depan".</summary>
    private static readonly TimeSpan ClockTolerance = TimeSpan.FromMinutes(2);

    private static readonly HashSet<string> RecordableRfqStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Rfq.Sent,
        ProcurementStatuses.Rfq.Closed
    };

    private static readonly HashSet<string> RecordablePackageStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Package.RfqOpen,
        ProcurementStatuses.Package.Evaluation
    };

    /// <summary>Penetapan yang masih hidup menahan pembatalan catatan penawarannya.</summary>
    private static readonly string[] LiveAwardStatuses =
    [
        ProcurementStatuses.Award.PendingApproval,
        ProcurementStatuses.Award.Returned,
        ProcurementStatuses.Award.Approved
    ];

    private static readonly string[] DeadRfqStatuses = [ProcurementStatuses.Rfq.Failed, ProcurementStatuses.Rfq.Cancelled];

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementPackageService _packageService;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly ProcurementVendorEligibilityService _eligibilityService;
    private readonly LoggerService _loggerService;

    public ProcurementQuotationService(
        ApplicationDbContext dbContext,
        ProcurementPackageService packageService,
        AccessPermissionService accessPermissionService,
        ProcurementDocumentHistoryWriter historyWriter,
        ProcurementVendorEligibilityService eligibilityService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _packageService = packageService;
        _accessPermissionService = accessPermissionService;
        _historyWriter = historyWriter;
        _eligibilityService = eligibilityService;
        _loggerService = loggerService;
    }

    public static string LabelOf(string? status) => status switch
    {
        ProcurementStatuses.Quotation.Recorded => "Tercatat",
        ProcurementStatuses.Quotation.Void => "Dibatalkan",
        _ => status ?? string.Empty
    };

    /// <summary>
    /// Harga akhir dan jumlah satu baris (PBJ-DEC-084). Pembulatan dua desimal menjauhi nol. Contoh: 2.500.000 × 1,11 =
    /// 2.775.000,00; × 15 unit = 41.625.000,00.
    /// </summary>
    public static (decimal FinalUnitPrice, decimal LineAmount) Price(decimal unitPriceBeforeTax, decimal taxPercent, decimal quantity)
    {
        var final = Math.Round(unitPriceBeforeTax * (1m + taxPercent / 100m), 2, MidpointRounding.AwayFromZero);
        return (final, Math.Round(final * quantity, 2, MidpointRounding.AwayFromZero));
    }

    // ------------------------------------------------------------------ baca

    /// <summary>Penawaran per RFQ atau per paket (semua RFQ paket itu, termasuk RFQ gagal sebagai riwayat).</summary>
    public async Task<List<QuotationListItem>> GetListAsync(ClaimsPrincipal user, QuotationQuery request, CancellationToken cancellationToken)
    {
        if (request.RfqId.HasValue == request.PackageId.HasValue)
            throw new ProcurementSourcingBadRequestException("Pilih tepat satu: RFQ atau paket.");

        var query = await ScopedAsync(user, cancellationToken);
        if (request.RfqId.HasValue)
        {
            if (!await (await ScopedRfqIdsAsync(user, cancellationToken)).AnyAsync(x => x == request.RfqId.Value, cancellationToken))
                throw new KeyNotFoundException(RfqNotFoundMessage);
            query = query.Where(x => x.RfqId == request.RfqId.Value);
        }
        else
        {
            if (!await _packageService.IsInScopeAsync(user, request.PackageId!.Value, cancellationToken))
                throw new KeyNotFoundException("Paket tidak ditemukan atau di luar cakupan Anda.");
            query = query.Where(x => x.PackageId == request.PackageId.Value);
        }
        if (!request.IncludeVoid) query = query.Where(x => x.Status == ProcurementStatuses.Quotation.Recorded);

        var canViewPrice = await CanViewPriceAsync(user);
        var items = await query
            .OrderBy(x => x.Rfq!.CreateDateTime).ThenBy(x => x.ReceivedAt)
            .Select(x => new QuotationListItem
            {
                Id = x.Id,
                RfqId = x.RfqId,
                RfqNumber = x.Rfq!.RfqNumber,
                RfqStatus = x.Rfq.Status,
                PackageId = x.PackageId,
                SupplierId = x.SupplierId,
                SupplierCode = x.Supplier!.SupplierCode,
                SupplierName = x.Supplier.SupplierName,
                ReceivedAt = x.ReceivedAt,
                IsLate = x.IsLate,
                IsComplete = x.IsComplete,
                Status = x.Status,
                TaxPercent = x.TaxPercent,
                TotalBeforeTax = x.TotalBeforeTax,
                TaxAmount = x.TaxAmount,
                TotalAmount = x.TotalAmount,
                RecordedByUserId = x.RecordedByUserId,
                RecordedByName = _dbContext.Users.Where(u => u.Id == x.RecordedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
                CreateDateTime = x.CreateDateTime
            })
            .ToListAsync(cancellationToken);
        foreach (var item in items)
        {
            item.StatusLabel = LabelOf(item.Status);
            item.IsValid = IsValid(item.Status, item.IsLate, item.IsComplete, item.RfqStatus);
            if (canViewPrice) continue;
            item.TotalBeforeTax = null;
            item.TaxAmount = null;
            item.TotalAmount = null;
        }

        return items;
    }

    public async Task<QuotationResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    // ------------------------------------------------------------------ tulis

    public async Task<QuotationResponse> RecordAsync(ClaimsPrincipal user, RecordQuotationRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (request.RfqId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih RFQ.");
        if (request.SupplierId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih vendor.");
        if (!await (await ScopedRfqIdsAsync(user, cancellationToken)).AnyAsync(x => x == request.RfqId, cancellationToken))
            throw new KeyNotFoundException(RfqNotFoundMessage);

        var rfq = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == request.RfqId)
            .Select(x => new { x.Id, x.RfqNumber, x.Status, x.Deadline, x.PackageId, PackageStatus = x.Package!.Status })
            .FirstAsync(cancellationToken);
        EnsureRecordable(rfq.Status, rfq.PackageStatus);

        var supplier = await _dbContext.PrcRfqInvitations.AsNoTracking()
            .Where(x => x.RfqId == rfq.Id && x.SupplierId == request.SupplierId && !x.IsDelete)
            .Select(x => new { x.Supplier!.SupplierName, x.Supplier.IsTaxable, x.Supplier.TaxPercent })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ProcurementSourcingValidationException("PBJ-VAL-133", $"Vendor ini tidak diundang pada RFQ {rfq.RfqNumber}.");
        if (await _dbContext.PrcQuotations.AsNoTracking().AnyAsync(x => x.RfqId == rfq.Id && x.SupplierId == request.SupplierId
                && !x.IsDelete && x.Status == ProcurementStatuses.Quotation.Recorded, cancellationToken))
            throw Duplicate(supplier.SupplierName);

        var receivedAt = ResolveReceivedAt(request.ReceivedAt);
        var taxPercent = ResolveTaxPercent(request.TaxPercent, supplier.IsTaxable ? supplier.TaxPercent ?? 0m : 0m);
        var items = await PackageItemsAsync(rfq.PackageId, cancellationToken);
        var prices = ResolveLines(request.Lines, items);

        var now = DateTimeOffset.UtcNow;
        var quotation = new PrcQuotation
        {
            RfqId = rfq.Id,
            PackageId = rfq.PackageId,
            SupplierId = request.SupplierId,
            ReceivedAt = receivedAt,
            RecordedByUserId = actorUserId,
            IsLate = receivedAt > rfq.Deadline,
            IsComplete = prices.Count == items.Count,
            TaxPercent = taxPercent,
            Status = ProcurementStatuses.Quotation.Recorded,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        var lines = prices.Select(p => NewLine(quotation.Id, p.Key, p.Value, taxPercent, items[p.Key], actorUserId, now)).ToList();
        ApplyTotals(quotation, lines, items);

        _dbContext.PrcQuotations.Add(quotation);
        _dbContext.PrcQuotationLines.AddRange(lines);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.QuotationRecord, rfq.Status, rfq.Status, null,
            Snapshot(quotation, lines.Count), actorUserId, now);
        await SaveAsync(supplier.SupplierName, cancellationToken);

        await AuditAsync("ProcurementQuotation.Record", quotation, actorUserId);
        return await BuildResponseAsync(quotation.Id, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>Ubah catatan: hanya pencatatnya, sebelum ada hasil evaluasi maupun negosiasi. Baris yang tidak disebut dilepas.</summary>
    public async Task<QuotationResponse> UpdateAsync(
        ClaimsPrincipal user, Guid id, UpdateQuotationRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var quotation = await _dbContext.PrcQuotations.FirstAsync(x => x.Id == id, cancellationToken);
        var rfq = await RfqOfAsync(quotation.RfqId, cancellationToken);
        if (quotation.Status != ProcurementStatuses.Quotation.Recorded) throw StatusConflict(quotation.Status);
        EnsureRecordable(rfq.Status, rfq.PackageStatus);
        if (quotation.RecordedByUserId != actorUserId)
            throw new ProcurementSourcingForbiddenException("Hanya pencatat yang dapat mengubah catatan penawaran ini.");
        if (quotation.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        if (await IsLockedAsync(id, cancellationToken))
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                "Penawaran ini sudah dievaluasi atau dinegosiasikan, sehingga catatannya tidak dapat diubah lagi.");

        var supplierTax = await _dbContext.MstSuppliers.AsNoTracking()
            .Where(x => x.Id == quotation.SupplierId)
            .Select(x => x.IsTaxable ? x.TaxPercent ?? 0m : 0m)
            .FirstAsync(cancellationToken);
        var receivedAt = ResolveReceivedAt(request.ReceivedAt);
        var taxPercent = ResolveTaxPercent(request.TaxPercent, supplierTax);
        var items = await PackageItemsAsync(quotation.PackageId, cancellationToken);
        var prices = ResolveLines(request.Lines, items);

        var now = DateTimeOffset.UtcNow;
        var existing = await _dbContext.PrcQuotationLines.Where(x => x.QuotationId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var kept = new List<PrcQuotationLine>();
        foreach (var line in existing)
        {
            if (prices.Remove(line.PackageItemId, out var price))
            {
                // Diperbarui di tempat: index unik (QuotationId, PackageItemId) tidak bentrok. Belum ada negosiasi, sehingga
                // harga tawaran dan harga terkini sama.
                var (final, amount) = Price(price, taxPercent, items[line.PackageItemId].Quantity);
                line.OfferedUnitPriceBeforeTax = price;
                line.CurrentUnitPriceBeforeTax = price;
                line.FinalUnitPrice = final;
                line.LineAmount = amount;
                line.UpdateBy = actorUserId;
                line.UpdateDateTime = now.UtcDateTime;
                kept.Add(line);
                continue;
            }

            line.IsDelete = true;
            line.DeleteBy = actorUserId;
            line.DeleteDateTime = now.UtcDateTime;
        }
        var added = prices.Select(p => NewLine(id, p.Key, p.Value, taxPercent, items[p.Key], actorUserId, now)).ToList();
        _dbContext.PrcQuotationLines.AddRange(added);
        kept.AddRange(added);

        quotation.ReceivedAt = receivedAt;
        quotation.IsLate = receivedAt > rfq.Deadline;
        quotation.IsComplete = kept.Count == items.Count;
        quotation.TaxPercent = taxPercent;
        ApplyTotals(quotation, kept, items);
        Touch(quotation, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.QuotationUpdate, rfq.Status, rfq.Status, null,
            Snapshot(quotation, kept.Count), actorUserId, now);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementQuotation.Update", quotation, actorUserId);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>
    /// Batalkan catatan yang salah (<c>RECORDED</c> → <c>VOID</c>) dengan alasan wajib. Catatan yang dipakai penetapan yang
    /// masih hidup ditolak 409 <c>PBJ-VAL-128</c>. Setelah dibatalkan, penawaran vendor itu dapat dicatat ulang.
    /// </summary>
    public async Task<QuotationResponse> VoidAsync(ClaimsPrincipal user, Guid id, VoidQuotationRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var quotation = await _dbContext.PrcQuotations.FirstAsync(x => x.Id == id, cancellationToken);
        var rfq = await RfqOfAsync(quotation.RfqId, cancellationToken);
        if (quotation.Status != ProcurementStatuses.Quotation.Recorded) throw StatusConflict(quotation.Status);
        EnsureRecordable(rfq.Status, rfq.PackageStatus);
        if (quotation.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        var reason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        if (reason == null) throw new ProcurementSourcingValidationException("PBJ-VAL-148", "Tuliskan alasannya.");
        if (reason.Length > ReasonMaxLength)
            throw new ProcurementSourcingBadRequestException($"Alasan paling banyak {ReasonMaxLength} karakter.");
        if (await _dbContext.PrcPackageAwards.AsNoTracking()
                .AnyAsync(x => x.QuotationId == id && !x.IsDelete && LiveAwardStatuses.Contains(x.Status), cancellationToken))
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                "Penawaran ini sedang dipakai penetapan penyedia, sehingga tidak dapat dibatalkan.");

        var now = DateTimeOffset.UtcNow;
        quotation.Status = ProcurementStatuses.Quotation.Void;
        quotation.VoidReason = reason;
        Touch(quotation, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.QuotationVoid, rfq.Status, rfq.Status, reason,
            new { QuotationId = quotation.Id, quotation.SupplierId }, actorUserId, now);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementQuotation.Void", quotation, actorUserId);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    // ------------------------------------------------------------------ negosiasi dan perbandingan (BE-PBJ-PS-012)

    /// <summary>Status evaluasi: semua evaluator aktif menilai semua butir dan semuanya Lulus.</summary>
    public const string EvaluationPass = ProcurementStatuses.TechnicalEvaluationResult.Pass;
    public const string EvaluationFail = ProcurementStatuses.TechnicalEvaluationResult.Fail;
    public const string EvaluationIncomplete = "INCOMPLETE";
    public const string EvaluationNotRequired = "NOT_REQUIRED";

    /// <summary>
    /// Catat satu putaran negosiasi (PBJ-ASM-005). Hanya penawaran sah dan <i>Lulus</i> (422 <c>PBJ-VAL-138</c>); harga baru tidak
    /// boleh lebih tinggi dari harga terkini baris itu (422 <c>PBJ-VAL-137</c>). Harga terkini, harga akhir, jumlah baris, dan
    /// total penawaran dihitung ulang dengan PPN yang sama. Contoh: PT Sehat Medika turun dari 2.850.000 ke 2.750.000 per unit →
    /// harga akhir 3.052.500 (PPN 11%), total Rp 45.787.500.
    /// </summary>
    public async Task<QuotationResponse> NegotiateAsync(
        ClaimsPrincipal user, Guid id, RecordNegotiationRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        if (!await CanViewPriceAsync(user))
            throw new ProcurementSourcingForbiddenException("Mencatat negosiasi membutuhkan izin melihat harga penawaran.");

        var quotation = await _dbContext.PrcQuotations.FirstAsync(x => x.Id == id, cancellationToken);
        var rfq = await RfqOfAsync(quotation.RfqId, cancellationToken);
        if (rfq.PackageStatus != ProcurementStatuses.Package.Evaluation)
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                $"Negosiasi hanya dapat dicatat saat paket berstatus Evaluasi, bukan {ProcurementPackageService.LabelOf(rfq.PackageStatus)}.");
        var status = (await GetEvaluationStatusesAsync(quotation.PackageId, [id], cancellationToken)).GetValueOrDefault(id, EvaluationIncomplete);
        if (!IsValid(quotation.Status, quotation.IsLate, quotation.IsComplete, rfq.Status) || !IsPassed(status))
            throw new ProcurementSourcingValidationException("PBJ-VAL-138", "Negosiasi hanya dengan penawaran yang sah dan lulus evaluasi.");
        if (quotation.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);

        var participants = string.IsNullOrWhiteSpace(request.Participants) ? null : request.Participants.Trim();
        var summary = string.IsNullOrWhiteSpace(request.Summary) ? null : request.Summary.Trim();
        if (participants == null) throw new ProcurementSourcingBadRequestException("Tuliskan peserta negosiasi.");
        if (summary == null) throw new ProcurementSourcingBadRequestException("Tuliskan ringkasan negosiasi.");
        if (participants.Length > 500 || summary.Length > 2000)
            throw new ProcurementSourcingBadRequestException("Peserta paling banyak 500 karakter dan ringkasan paling banyak 2000 karakter.");
        if (!request.NegotiatedAt.HasValue || request.NegotiatedAt.Value == default)
            throw new ProcurementSourcingBadRequestException("Waktu negosiasi wajib diisi.");
        var negotiatedAt = new DateTimeOffset(AppDateTimeHelper.ToUtc(request.NegotiatedAt.Value), TimeSpan.Zero);
        if (negotiatedAt > DateTimeOffset.UtcNow + ClockTolerance)
            throw new ProcurementSourcingBadRequestException("Waktu negosiasi tidak boleh di masa depan.");

        var requested = (request.Lines ?? []).ToList();
        if (requested.Count == 0) throw new ProcurementSourcingBadRequestException("Isi harga baru sekurangnya satu baris.");
        if (requested.Select(x => x.QuotationLineId).Distinct().Count() != requested.Count)
            throw new ProcurementSourcingBadRequestException("Baris yang sama disebut lebih dari sekali.");
        var lines = await _dbContext.PrcQuotationLines.Where(x => x.QuotationId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var items = await PackageItemsAsync(quotation.PackageId, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var roundNo = await _dbContext.PrcNegotiations.Where(x => x.QuotationId == id && !x.IsDelete)
            .Select(x => (int?)x.RoundNo).MaxAsync(cancellationToken) ?? 0;
        var negotiation = new PrcNegotiation
        {
            QuotationId = id,
            // Nomor putaran dalam satu penawaran, bukan nomor bisnis. Dilindungi index unik (QuotationId, RoundNo) dan token
            // konkurensi penawaran yang ikut berubah pada simpan yang sama (QBE-CODE-003).
            RoundNo = roundNo + 1,
            NegotiatedAt = negotiatedAt,
            Participants = participants,
            Summary = summary,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        var negotiationLines = new List<PrcNegotiationLine>();
        foreach (var row in requested)
        {
            var line = lines.FirstOrDefault(x => x.Id == row.QuotationLineId)
                ?? throw new ProcurementSourcingBadRequestException("Baris tidak termasuk penawaran ini. Muat ulang penawaran.");
            var price = Math.Round(row.NewUnitPriceBeforeTax, 2, MidpointRounding.AwayFromZero);
            if (price <= 0) throw new ProcurementSourcingBadRequestException("Harga baru harus lebih dari 0.");
            if (price > line.CurrentUnitPriceBeforeTax)
                throw new ProcurementSourcingValidationException("PBJ-VAL-137", "Harga hasil negosiasi tidak boleh lebih tinggi dari harga sebelumnya.");
            negotiationLines.Add(new PrcNegotiationLine
            {
                NegotiationId = negotiation.Id,
                QuotationLineId = line.Id,
                PreviousUnitPriceBeforeTax = line.CurrentUnitPriceBeforeTax,
                NewUnitPriceBeforeTax = price,
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            });
            var (final, amount) = Price(price, quotation.TaxPercent, items[line.PackageItemId].Quantity);
            line.CurrentUnitPriceBeforeTax = price;
            line.FinalUnitPrice = final;
            line.LineAmount = amount;
            line.UpdateBy = actorUserId;
            line.UpdateDateTime = now.UtcDateTime;
        }

        ApplyTotals(quotation, lines, items);
        Touch(quotation, actorUserId, now);
        _dbContext.PrcNegotiations.Add(negotiation);
        _dbContext.PrcNegotiationLines.AddRange(negotiationLines);
        _historyWriter.Record(
            ProcurementDocumentTypes.Rfq, rfq.Id, rfq.RfqNumber, ProcurementDocumentHistoryActions.Negotiate, rfq.Status, rfq.Status, null,
            new { QuotationId = id, quotation.SupplierId, negotiation.RoundNo, LineCount = negotiationLines.Count }, actorUserId, now);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementQuotation.Negotiate", quotation, actorUserId);
        return await BuildResponseAsync(id, true, cancellationToken);
    }

    /// <summary>
    /// Tabel perbandingan penawaran yang masih berlaku pada paket (RFQ <c>SENT</c>/<c>CLOSED</c>, <c>RECORDED</c>): keabsahan,
    /// hasil evaluasi per evaluator, kelayakan vendor terkini (PBJ-DEC-076), total akhir termasuk PPN, dan peringkat di antara
    /// penawaran yang sah, <i>Lulus</i>, dan layak; terendah ditandai (PBJ-DEC-085). Penawaran terlambat, tidak lengkap, tidak
    /// lulus, atau vendor tidak layak tampil tanpa peringkat.
    /// </summary>
    /// <summary>
    /// Perbandingan tanpa penutup harga dan tanpa pemeriksaan cakupan, untuk penetapan (BE-PBJ-PS-013): aturan terendah, HPS,
    /// minimum penawaran, dan <c>RankingSnapshotJson</c> memakai hitungan yang sama dengan layar perbandingan.
    /// </summary>
    public async Task<QuotationComparisonResponse> BuildComparisonAsync(Guid packageId, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcPackages.AsNoTracking()
            .Where(p => p.Id == packageId)
            .Select(p => new QuotationComparisonResponse
            {
                PackageId = p.Id,
                PackageNumber = p.PackageNumber,
                PackageTitle = p.Title,
                PackageStatus = p.Status,
                MethodName = p.MethodName,
                MethodRequiresTechnicalEvaluation = p.MethodRequiresTechnicalEvaluation,
                MethodMinimumQuotationCount = p.MethodMinimumQuotationCount,
                ApprovedHpsTotal = p.ApprovedHpsTotal
            })
            .FirstAsync(cancellationToken);
        response.PackageStatusLabel = ProcurementPackageService.LabelOf(response.PackageStatus);

        var rows = await _dbContext.PrcQuotations.AsNoTracking()
            .Where(q => q.PackageId == packageId && !q.IsDelete && q.Status == ProcurementStatuses.Quotation.Recorded
                && !DeadRfqStatuses.Contains(q.Rfq!.Status))
            .OrderBy(q => q.ReceivedAt)
            .Select(q => new
            {
                Row = new QuotationComparisonRow
                {
                    QuotationId = q.Id,
                    RfqId = q.RfqId,
                    RfqNumber = q.Rfq!.RfqNumber,
                    SupplierId = q.SupplierId,
                    SupplierCode = q.Supplier!.SupplierCode,
                    SupplierName = q.Supplier.SupplierName,
                    ReceivedAt = q.ReceivedAt,
                    IsLate = q.IsLate,
                    IsComplete = q.IsComplete,
                    TaxPercent = q.TaxPercent,
                    TotalBeforeTax = q.TotalBeforeTax,
                    TaxAmount = q.TaxAmount,
                    TotalAmount = q.TotalAmount,
                    NegotiationRounds = _dbContext.PrcNegotiations.Count(n => n.QuotationId == q.Id && !n.IsDelete)
                },
                RfqStatus = q.Rfq.Status
            })
            .ToListAsync(cancellationToken);

        var ids = rows.Select(x => x.Row.QuotationId).ToList();
        var statuses = await GetEvaluationStatusesAsync(packageId, ids, cancellationToken);
        var conclusions = await GetEvaluatorConclusionsAsync(packageId, ids, cancellationToken);
        var eligibility = await GetVendorEligibilityAsync(packageId, rows.Select(x => x.Row.SupplierId).Distinct().ToList(), cancellationToken);
        foreach (var x in rows)
        {
            var row = x.Row;
            row.IsValid = IsValid(ProcurementStatuses.Quotation.Recorded, row.IsLate, row.IsComplete, x.RfqStatus);
            row.EvaluationStatus = statuses.GetValueOrDefault(row.QuotationId, EvaluationIncomplete);
            row.IsPassed = IsPassed(row.EvaluationStatus);
            row.Evaluators = conclusions.GetValueOrDefault(row.QuotationId) ?? [];
            row.Eligibility = eligibility[row.SupplierId];
            row.IsRankable = row.IsValid && row.IsPassed && row.Eligibility.IsEligible;
            row.IsOverHps = response.ApprovedHpsTotal.HasValue ? row.TotalAmount > response.ApprovedHpsTotal.Value : null;
            response.Rows.Add(row);
        }

        // Peringkat padat: total akhir sama mendapat peringkat sama; terendah = peringkat 1 (PBJ-DEC-085).
        var rank = 0;
        decimal? previous = null;
        foreach (var row in response.Rows.Where(r => r.IsRankable).OrderBy(r => r.TotalAmount).ThenBy(r => r.ReceivedAt))
        {
            if (previous != row.TotalAmount) { rank++; previous = row.TotalAmount; }
            row.Rank = rank;
            row.IsLowest = rank == 1;
        }
        foreach (var row in response.Rows.Where(r => !r.IsRankable)) row.IsLowest = false;

        response.ValidCount = response.Rows.Count(r => r.IsValid);
        response.MeetsMinimum = response.ValidCount >= (response.MethodMinimumQuotationCount ?? 0);
        response.RankableCount = response.Rows.Count(r => r.IsRankable);
        return response;
    }

    public async Task<QuotationComparisonResponse> GetComparisonAsync(ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        if (packageId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih paket.");
        if (!await _packageService.IsInScopeAsync(user, packageId, cancellationToken))
            throw new KeyNotFoundException("Paket tidak ditemukan atau di luar cakupan Anda.");
        var canViewPrice = await CanViewPriceAsync(user);
        var response = await BuildComparisonAsync(packageId, cancellationToken);
        response.CanViewPrice = canViewPrice;
        if (!canViewPrice)
        {
            response.ApprovedHpsTotal = null;
            foreach (var row in response.Rows)
            {
                row.TotalBeforeTax = null;
                row.TaxAmount = null;
                row.TotalAmount = null;
                row.IsOverHps = null;
                row.Rank = null;
                row.IsLowest = null;
            }
        }

        return response;
    }

    public static bool IsPassed(string evaluationStatus) =>
        evaluationStatus == EvaluationPass || evaluationStatus == EvaluationNotRequired;

    /// <summary>
    /// Status evaluasi teknis per penawaran (PBJ-PS-STATE bagian 3). Metode tanpa evaluasi teknis → <c>NOT_REQUIRED</c> (dianggap
    /// <i>Lulus</i>). Selain itu evaluator yang dihitung = evaluator aktif paket <b>kecuali pencatat penawaran itu</b> (ia dilarang
    /// menilai, PBJ-DEC-074): ada satu <c>FAIL</c> → <c>FAIL</c>; semua evaluator menilai semua butir dan semuanya <c>PASS</c>
    /// → <c>PASS</c>; selain itu <c>INCOMPLETE</c>. Barang tanpa kriteria tidak menambah butir. Contoh: dua evaluator, satu
    /// menandai "beban 120 kg" Tidak lulus → <c>FAIL</c>.
    /// </summary>
    public async Task<Dictionary<Guid, string>> GetEvaluationStatusesAsync(
        Guid packageId, IReadOnlyCollection<Guid> quotationIds, CancellationToken cancellationToken)
    {
        var requires = await _dbContext.PrcPackages.AsNoTracking()
            .Where(p => p.Id == packageId).Select(p => p.MethodRequiresTechnicalEvaluation).FirstAsync(cancellationToken);
        if (!requires) return quotationIds.ToDictionary(x => x, _ => EvaluationNotRequired);

        var data = await LoadEvaluationDataAsync(packageId, quotationIds, cancellationToken);
        var result = new Dictionary<Guid, string>();
        foreach (var quotation in data.Quotations)
        {
            var evaluators = data.Evaluators.Where(e => e != quotation.RecordedByUserId).ToList();
            var pairs = quotation.Lines.SelectMany(l => data.CriteriaByItem.GetValueOrDefault(l.PackageItemId, []).Select(c => (l.Id, c))).ToList();
            var mine = data.Results.Where(r => quotation.Lines.Any(l => l.Id == r.QuotationLineId) && evaluators.Contains(r.EvaluatorUserId)).ToList();
            if (mine.Any(r => r.Result == EvaluationFail)) { result[quotation.Id] = EvaluationFail; continue; }
            if (pairs.Count == 0) { result[quotation.Id] = EvaluationPass; continue; }
            var complete = evaluators.Count > 0 && evaluators.All(e => pairs.All(p =>
                mine.Any(r => r.EvaluatorUserId == e && r.QuotationLineId == p.Id && r.CriterionId == p.c && r.Result == EvaluationPass)));
            result[quotation.Id] = complete ? EvaluationPass : EvaluationIncomplete;
        }

        return result;
    }

    private sealed record EvaluationQuotation(Guid Id, Guid RecordedByUserId, List<EvaluationLine> Lines);

    private sealed record EvaluationLine(Guid Id, Guid PackageItemId);

    private sealed record EvaluationResultRow(Guid QuotationLineId, Guid CriterionId, Guid EvaluatorUserId, string Result);

    private sealed record EvaluationData(
        List<EvaluationQuotation> Quotations, List<Guid> Evaluators, Dictionary<Guid, List<Guid>> CriteriaByItem, List<EvaluationResultRow> Results);

    private async Task<EvaluationData> LoadEvaluationDataAsync(
        Guid packageId, IReadOnlyCollection<Guid> quotationIds, CancellationToken cancellationToken)
    {
        var ids = quotationIds.ToList();
        var quotations = (await _dbContext.PrcQuotations.AsNoTracking()
                .Where(q => ids.Contains(q.Id))
                .Select(q => new { q.Id, q.RecordedByUserId, Lines = q.Lines.Where(l => !l.IsDelete).Select(l => new { l.Id, l.PackageItemId }).ToList() })
                .ToListAsync(cancellationToken))
            .Select(q => new EvaluationQuotation(q.Id, q.RecordedByUserId, q.Lines.Select(l => new EvaluationLine(l.Id, l.PackageItemId)).ToList()))
            .ToList();
        var evaluators = await _dbContext.PrcPackageEvaluators.AsNoTracking()
            .Where(e => e.PackageId == packageId && e.IsActive && !e.IsDelete)
            .Select(e => e.EvaluatorUserId).Distinct().ToListAsync(cancellationToken);
        var criteria = (await _dbContext.PrcTechnicalCriteria.AsNoTracking()
                .Where(c => c.PackageItem!.PackageId == packageId && !c.IsDelete)
                .Select(c => new { c.Id, c.PackageItemId })
                .ToListAsync(cancellationToken))
            .GroupBy(c => c.PackageItemId)
            .ToDictionary(g => g.Key, g => g.Select(c => c.Id).ToList());
        var lineIds = quotations.SelectMany(q => q.Lines.Select(l => l.Id)).ToList();
        var results = await _dbContext.PrcTechnicalEvaluationResults.AsNoTracking()
            .Where(r => lineIds.Contains(r.QuotationLineId) && !r.IsDelete && !r.Criterion!.IsDelete)
            .Select(r => new EvaluationResultRow(r.QuotationLineId, r.CriterionId, r.EvaluatorUserId, r.Result))
            .ToListAsync(cancellationToken);
        return new EvaluationData(quotations, evaluators, criteria, results);
    }

    /// <summary>Simpulan tiap evaluator aktif (kecuali pencatat) per penawaran, untuk dibaca Tim Pengadaan dan penyetuju.</summary>
    private async Task<Dictionary<Guid, List<EvaluatorConclusionResponse>>> GetEvaluatorConclusionsAsync(
        Guid packageId, IReadOnlyCollection<Guid> quotationIds, CancellationToken cancellationToken)
    {
        var data = await LoadEvaluationDataAsync(packageId, quotationIds, cancellationToken);
        var names = await _dbContext.Users.AsNoTracking()
            .Where(u => data.Evaluators.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.DisplayName, cancellationToken);
        var result = new Dictionary<Guid, List<EvaluatorConclusionResponse>>();
        foreach (var quotation in data.Quotations)
        {
            var pairs = quotation.Lines.SelectMany(l => data.CriteriaByItem.GetValueOrDefault(l.PackageItemId, []).Select(c => (l.Id, c))).ToList();
            result[quotation.Id] = data.Evaluators.Where(e => e != quotation.RecordedByUserId).Select(e =>
            {
                var mine = data.Results.Where(r => r.EvaluatorUserId == e && quotation.Lines.Any(l => l.Id == r.QuotationLineId)).ToList();
                var conclusion = mine.Any(r => r.Result == EvaluationFail) ? EvaluationFail
                    : pairs.All(p => mine.Any(r => r.QuotationLineId == p.Id && r.CriterionId == p.c)) ? EvaluationPass
                    : EvaluationIncomplete;
                return new EvaluatorConclusionResponse { EvaluatorUserId = e, EvaluatorName = names.GetValueOrDefault(e), Conclusion = conclusion };
            }).ToList();
        }

        return result;
    }

    /// <summary>
    /// Kelayakan terkini setiap vendor untuk semua kategori barang paket (PBJ-DEC-076): tidak layak di satu kategori = tidak
    /// layak; sebab dan peringatan digabung.
    /// </summary>
    public async Task<Dictionary<Guid, ComparisonEligibilityResponse>> GetVendorEligibilityAsync(
        Guid packageId, IReadOnlyCollection<Guid> supplierIds, CancellationToken cancellationToken)
    {
        var categories = await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == packageId && !i.IsDelete)
            .Select(i => new { i.ItemCategoryId, CategoryName = _dbContext.MstProcurementItemCategories.Where(c => c.Id == i.ItemCategoryId).Select(c => c.CategoryName).FirstOrDefault() })
            .Distinct()
            .ToListAsync(cancellationToken);
        var result = new Dictionary<Guid, ComparisonEligibilityResponse>();
        foreach (var supplierId in supplierIds)
        {
            var summary = new ComparisonEligibilityResponse { IsEligible = true };
            foreach (var category in categories)
            {
                VendorEligibilityResponse check;
                try
                {
                    check = await _eligibilityService.CheckAsync(supplierId, category.ItemCategoryId, cancellationToken);
                }
                catch (KeyNotFoundException exception)
                {
                    summary.IsEligible = false;
                    summary.Reasons.Add($"{category.CategoryName}: {exception.Message}");
                    continue;
                }

                if (!check.IsEligible)
                {
                    summary.IsEligible = false;
                    summary.Reasons.AddRange(check.Reasons.Select(r => $"{category.CategoryName}: {r}").Where(r => !summary.Reasons.Contains(r)));
                }
                summary.IsRestricted |= check.IsRestricted;
                summary.Warnings.AddRange(check.Warnings.Where(w => !summary.Warnings.Contains(w)));
            }
            result[supplierId] = summary;
        }

        return result;
    }

    // ------------------------------------------------------------------ bantuan

    private sealed record ItemInfo(decimal Quantity);

    private sealed record RfqInfo(Guid Id, string? RfqNumber, string Status, DateTimeOffset Deadline, string PackageStatus);

    /// <summary>
    /// Sah (PBJ-PS-STATE bagian 3): <c>RECORDED</c>, tidak terlambat, lengkap, dan RFQ-nya tidak gagal/dibatalkan.
    /// </summary>
    public static bool IsValid(string status, bool isLate, bool isComplete, string rfqStatus) =>
        status == ProcurementStatuses.Quotation.Recorded && !isLate && isComplete && !DeadRfqStatuses.Contains(rfqStatus);

    private static void EnsureRecordable(string rfqStatus, string packageStatus)
    {
        if (!RecordableRfqStatuses.Contains(rfqStatus))
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                $"Penawaran hanya dapat dicatat atau dikoreksi pada RFQ Terkirim atau Ditutup, bukan {ProcurementRfqService.LabelOf(rfqStatus)}.");
        if (!RecordablePackageStatuses.Contains(packageStatus))
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                $"Penawaran tidak dapat dicatat atau dikoreksi pada paket berstatus {ProcurementPackageService.LabelOf(packageStatus)}.");
    }

    private Task<RfqInfo> RfqOfAsync(Guid rfqId, CancellationToken cancellationToken) =>
        _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == rfqId)
            .Select(x => new RfqInfo(x.Id, x.RfqNumber, x.Status, x.Deadline, x.Package!.Status))
            .FirstAsync(cancellationToken);

    private async Task<bool> IsLockedAsync(Guid quotationId, CancellationToken cancellationToken) =>
        await _dbContext.PrcTechnicalEvaluationResults.AsNoTracking()
            .AnyAsync(x => !x.IsDelete && x.QuotationLine!.QuotationId == quotationId, cancellationToken)
        || await _dbContext.PrcNegotiations.AsNoTracking().AnyAsync(x => x.QuotationId == quotationId && !x.IsDelete, cancellationToken);

    private async Task<Dictionary<Guid, ItemInfo>> PackageItemsAsync(Guid packageId, CancellationToken cancellationToken) =>
        await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(x => x.PackageId == packageId && !x.IsDelete)
            .ToDictionaryAsync(x => x.Id, x => new ItemInfo(x.Quantity), cancellationToken);

    /// <summary>Harga sebelum pajak per barang paket: sekurangnya satu, tanpa barang ganda, setiap harga &gt; 0.</summary>
    private static Dictionary<Guid, decimal> ResolveLines(IReadOnlyCollection<QuotationLineRequest>? lines, IReadOnlyDictionary<Guid, ItemInfo> items)
    {
        var rows = (lines ?? []).ToList();
        if (rows.Count == 0) throw new ProcurementSourcingBadRequestException("Isi harga sekurangnya satu barang.");
        if (rows.Select(x => x.PackageItemId).Distinct().Count() != rows.Count)
            throw new ProcurementSourcingBadRequestException("Barang yang sama disebut lebih dari sekali.");
        if (rows.Any(x => !items.ContainsKey(x.PackageItemId)))
            throw new ProcurementSourcingBadRequestException("Barang tidak termasuk paket ini. Muat ulang paket.");
        if (rows.Any(x => x.UnitPriceBeforeTax <= 0))
            throw new ProcurementSourcingBadRequestException("Harga satuan sebelum pajak harus lebih dari 0.");
        return rows.ToDictionary(x => x.PackageItemId, x => Math.Round(x.UnitPriceBeforeTax, 2, MidpointRounding.AwayFromZero));
    }

    /// <summary>Waktu terima dari pemanggil; tanpa zona waktu dibaca WIB (NFR-005); tidak boleh di masa depan.</summary>
    private static DateTimeOffset ResolveReceivedAt(DateTime? value)
    {
        if (!value.HasValue || value.Value == default)
            throw new ProcurementSourcingBadRequestException("Waktu penawaran diterima wajib diisi.");
        var received = new DateTimeOffset(AppDateTimeHelper.ToUtc(value.Value), TimeSpan.Zero);
        if (received > DateTimeOffset.UtcNow + ClockTolerance)
            throw new ProcurementSourcingBadRequestException("Waktu penawaran diterima tidak boleh di masa depan.");
        return received;
    }

    private static decimal ResolveTaxPercent(decimal? requested, decimal supplierDefault)
    {
        var value = requested ?? supplierDefault;
        if (value < 0 || value > 100) throw new ProcurementSourcingBadRequestException("PPN harus 0 sampai 100 persen.");
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    private static PrcQuotationLine NewLine(
        Guid quotationId, Guid packageItemId, decimal price, decimal taxPercent, ItemInfo item, Guid actorUserId, DateTimeOffset now)
    {
        var (final, amount) = Price(price, taxPercent, item.Quantity);
        return new PrcQuotationLine
        {
            QuotationId = quotationId,
            PackageItemId = packageItemId,
            OfferedUnitPriceBeforeTax = price,
            CurrentUnitPriceBeforeTax = price,
            FinalUnitPrice = final,
            LineAmount = amount,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
    }

    /// <summary>Total sebelum pajak = Σ round(harga terkini × kuantitas, 2); total = Σ jumlah baris; PPN = selisihnya.</summary>
    private static void ApplyTotals(PrcQuotation quotation, IEnumerable<PrcQuotationLine> lines, IReadOnlyDictionary<Guid, ItemInfo> items)
    {
        var list = lines.ToList();
        quotation.TotalBeforeTax = list.Sum(l => Math.Round(l.CurrentUnitPriceBeforeTax * items[l.PackageItemId].Quantity, 2, MidpointRounding.AwayFromZero));
        quotation.TotalAmount = list.Sum(l => l.LineAmount);
        quotation.TaxAmount = quotation.TotalAmount - quotation.TotalBeforeTax;
    }

    /// <summary>Cuplikan riwayat tanpa harga: riwayat RFQ terbaca oleh pemegang <c>ProcurementRfq : Read</c> (NFR-006).</summary>
    private static object Snapshot(PrcQuotation quotation, int lineCount) => new
    {
        QuotationId = quotation.Id,
        quotation.SupplierId,
        quotation.ReceivedAt,
        quotation.IsLate,
        quotation.IsComplete,
        quotation.TaxPercent,
        LineCount = lineCount
    };

    private static ProcurementSourcingConflictException Duplicate(string supplierName) =>
        new("PBJ-VAL-134", $"Penawaran {supplierName} sudah dicatat. Ubah catatan yang ada.");

    private static ProcurementSourcingConflictException StatusConflict(string status) =>
        new("PBJ-VAL-128", $"Tindakan ini tidak dapat dilakukan pada penawaran berstatus {LabelOf(status)}.");

    private async Task<IQueryable<PrcQuotation>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var packageIds = (await _packageService.GetScopedQueryAsync(user, cancellationToken)).Select(p => p.Id);
        return _dbContext.PrcQuotations.AsNoTracking().Where(x => !x.IsDelete && packageIds.Contains(x.PackageId));
    }

    private async Task<IQueryable<Guid>> ScopedRfqIdsAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var packageIds = (await _packageService.GetScopedQueryAsync(user, cancellationToken)).Select(p => p.Id);
        return _dbContext.PrcRfqs.AsNoTracking().Where(x => !x.IsDelete && packageIds.Contains(x.PackageId)).Select(x => x.Id);
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    private Task<bool> CanViewPriceAsync(ClaimsPrincipal user) =>
        _accessPermissionService.HasAccessAsync(user, ProcurementPermissions.PackageResource, ProcurementPermissions.ReadPriceAction);

    private static void Touch(PrcQuotation quotation, Guid actorUserId, DateTimeOffset now)
    {
        quotation.RowVersion = Guid.NewGuid();
        quotation.UpdateBy = actorUserId;
        quotation.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(string? supplierName, CancellationToken cancellationToken)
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
            // Dua pencatat mencatat vendor yang sama bersamaan; index unik IX_PrcQuotation_RecordedPerRfqSupplier menahan yang kedua.
            throw supplierName != null
                ? Duplicate(supplierName)
                : new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private async Task<QuotationResponse> BuildResponseAsync(Guid id, bool canViewPrice, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcQuotations.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new QuotationResponse
            {
                Id = x.Id,
                RfqId = x.RfqId,
                RfqNumber = x.Rfq!.RfqNumber,
                RfqStatus = x.Rfq.Status,
                RfqDeadline = x.Rfq.Deadline,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                SupplierId = x.SupplierId,
                SupplierCode = x.Supplier!.SupplierCode,
                SupplierName = x.Supplier.SupplierName,
                ReceivedAt = x.ReceivedAt,
                IsLate = x.IsLate,
                IsComplete = x.IsComplete,
                Status = x.Status,
                VoidReason = x.VoidReason,
                TaxPercent = x.TaxPercent,
                TotalBeforeTax = x.TotalBeforeTax,
                TaxAmount = x.TaxAmount,
                TotalAmount = x.TotalAmount,
                RecordedByUserId = x.RecordedByUserId,
                RecordedByName = _dbContext.Users.Where(u => u.Id == x.RecordedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
                RowVersion = x.RowVersion,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        response.Lines = await _dbContext.PrcQuotationLines.AsNoTracking()
            .Where(l => l.QuotationId == id && !l.IsDelete)
            .OrderBy(l => l.PackageItem!.LineNo)
            .Select(l => new QuotationLineResponse
            {
                Id = l.Id,
                PackageItemId = l.PackageItemId,
                LineNo = l.PackageItem!.LineNo,
                ItemCode = l.PackageItem.Item!.ItemCode,
                ItemName = l.PackageItem.Item.ItemName,
                Quantity = l.PackageItem.Quantity,
                MeasurementName = l.PackageItem.Item.Measurement!.MeasurementName,
                OfferedUnitPriceBeforeTax = l.OfferedUnitPriceBeforeTax,
                CurrentUnitPriceBeforeTax = l.CurrentUnitPriceBeforeTax,
                FinalUnitPrice = l.FinalUnitPrice,
                LineAmount = l.LineAmount
            })
            .ToListAsync(cancellationToken);
        response.Negotiations = await _dbContext.PrcNegotiations.AsNoTracking()
            .Where(n => n.QuotationId == id && !n.IsDelete)
            .OrderBy(n => n.RoundNo)
            .Select(n => new QuotationNegotiationResponse
            {
                Id = n.Id,
                RoundNo = n.RoundNo,
                NegotiatedAt = n.NegotiatedAt,
                Participants = n.Participants,
                Summary = n.Summary,
                RecordedByUserId = n.CreateBy,
                RecordedByName = _dbContext.Users.Where(u => u.Id == n.CreateBy).Select(u => u.DisplayName).FirstOrDefault(),
                Lines = n.Lines.Where(l => !l.IsDelete)
                    .Select(l => new QuotationNegotiationLineResponse
                    {
                        QuotationLineId = l.QuotationLineId,
                        PackageItemId = l.QuotationLine!.PackageItemId,
                        PreviousUnitPriceBeforeTax = l.PreviousUnitPriceBeforeTax,
                        NewUnitPriceBeforeTax = l.NewUnitPriceBeforeTax
                    })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        response.StatusLabel = LabelOf(response.Status);
        response.IsValid = IsValid(response.Status, response.IsLate, response.IsComplete, response.RfqStatus);
        response.IsLocked = response.Negotiations.Count > 0 || await _dbContext.PrcTechnicalEvaluationResults.AsNoTracking()
            .AnyAsync(x => !x.IsDelete && x.QuotationLine!.QuotationId == id, cancellationToken);
        response.CanViewPrice = canViewPrice;
        if (!canViewPrice) MaskPrices(response);
        return response;
    }

    /// <summary>Satu-satunya titik penutup harga pada respons penawaran (PBJ-DEC-079).</summary>
    private static void MaskPrices(QuotationResponse response)
    {
        response.TotalBeforeTax = null;
        response.TaxAmount = null;
        response.TotalAmount = null;
        foreach (var line in response.Lines)
        {
            line.OfferedUnitPriceBeforeTax = null;
            line.CurrentUnitPriceBeforeTax = null;
            line.FinalUnitPrice = null;
            line.LineAmount = null;
        }
        foreach (var negotiation in response.Negotiations)
        {
            negotiation.Summary = null;
            foreach (var line in negotiation.Lines)
            {
                line.PreviousUnitPriceBeforeTax = null;
                line.NewUnitPriceBeforeTax = null;
            }
        }
    }

    /// <summary>Jejak audit tanpa harga (NFR-006).</summary>
    private Task AuditAsync(string action, PrcQuotation quotation, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan catatan penawaran pengadaan.", new
        {
            EntityId = quotation.Id,
            quotation.RfqId,
            quotation.SupplierId,
            quotation.Status,
            quotation.IsLate,
            quotation.IsComplete,
            ActorUserId = actorUserId
        });
}
