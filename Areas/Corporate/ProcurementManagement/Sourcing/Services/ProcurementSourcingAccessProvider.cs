using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Hak atas dokumen induk lampiran Pemilihan Penyedia (BE-PBJ-PS-006; arsitektur §6, PBJ-PS-PERM 1.0 bagian 3–4):
/// paket <c>PBJ_PACKAGE</c> dan RFQ <c>PBJ_RFQ</c>. Dipakai <see cref="ProcurementAttachmentService"/> lewat dua adaptor
/// <see cref="IProcurementDocumentAccessProvider"/> di bawah.
/// </summary>
/// <remarks>
/// <para>Kewenangan dibaca dari izin yang dicentang admin di layar Akses Role, bukan dari nama peran. Contoh bundel
/// PBJ-DEC-080: Tim Pengadaan memegang <c>ProcurementPackage : Read, Update</c> → <c>Edit</c> selama persiapan;
/// penyetuju dan Keuangan memegang <c>ProcurementPackage : Read</c> → <c>Read</c>; Unit Peminta hanya
/// <c>ReadSummary</c> → 404.</para>
/// <para><b>Paket:</b> <c>Read</c> bila paket dalam cakupan unit (<c>ReadAllUnits</c>, PBJ-DEC-020) dan pengguna memegang
/// <c>ProcurementPackage : Read</c>; <c>Edit</c> bila juga memegang <c>Update</c> dan paket masih <c>DRAFT</c>/
/// <c>PREPARATION_RETURNED</c>. Evaluator yang ditugaskan aktif (<c>PrcPackageEvaluator</c>, PBJ-DEC-074) mendapat
/// <c>Read</c> walaupun tanpa <c>ProcurementPackage : Read</c>.</para>
/// <para><b>RFQ:</b> <c>Read</c> bila paket induknya dalam cakupan dan pengguna memegang <c>ProcurementRfq : Read</c> atau
/// <c>ProcurementQuotation : Read</c>, atau evaluator paket itu; <c>Edit</c> bila memegang <c>ProcurementRfq : Update</c>,
/// <c>ProcurementQuotation : Create</c>, atau <c>ProcurementQuotation : Update</c> selama RFQ <c>DRAFT</c>/<c>SENT</c>/
/// <c>CLOSED</c> dan paket <c>READY_FOR_RFQ</c>/<c>RFQ_OPEN</c>/<c>EVALUATION</c>.</para>
/// <para>Harga tidak diatur di sini, melainkan oleh <see cref="ProcurementSourcingAttachmentCategoryPolicy"/>.</para>
/// </remarks>
public sealed class ProcurementSourcingAccessProvider
{
    private static readonly HashSet<string> RfqEditableStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Rfq.Draft,
        ProcurementStatuses.Rfq.Sent,
        ProcurementStatuses.Rfq.Closed
    };

    private static readonly HashSet<string> RfqEditablePackageStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Package.ReadyForRfq,
        ProcurementStatuses.Package.RfqOpen,
        ProcurementStatuses.Package.Evaluation
    };

    /// <summary>Paket yang sudah diputuskan: lampiran paket dan RFQ-nya terkunci (BE-PBJ-019).</summary>
    private static readonly HashSet<string> PackageDecidedStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Package.Awarded,
        ProcurementStatuses.Package.Ordered,
        ProcurementStatuses.Package.Rejected,
        ProcurementStatuses.Package.Cancelled
    };

    /// <summary>Paket yang sedang diproses sesudah persiapan: belum diputuskan, di luar jendela unggah dokumen persiapan.</summary>
    private static readonly HashSet<string> PackageInProcessStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Package.PreparationPendingApproval,
        ProcurementStatuses.Package.ReadyForRfq,
        ProcurementStatuses.Package.RfqOpen,
        ProcurementStatuses.Package.Evaluation,
        ProcurementStatuses.Package.AwardPendingApproval
    };

    // Pesan 409 per jenis dokumen Pemilihan Penyedia (PBJ-PP-VAL 1.4 bagian 3.1; PBJ-DEC-152).
    internal const string PackageOutsideWindowMessage =
        "Dokumen persiapan paket hanya dapat diubah saat paket Draf atau Dikembalikan.";
    internal const string RfqOutsideWindowMessage =
        "Lampiran RFQ hanya dapat diubah selama paket berada di tahap RFQ atau evaluasi.";
    internal const string AwardNoAttachmentMessage = "Penetapan pemenang tidak menerima lampiran.";

    private readonly ApplicationDbContext _dbContext;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly ProcurementPackageService _packageService;

    public ProcurementSourcingAccessProvider(
        ApplicationDbContext dbContext,
        AccessPermissionService accessPermissionService,
        ProcurementPackageService packageService)
    {
        _dbContext = dbContext;
        _accessPermissionService = accessPermissionService;
        _packageService = packageService;
    }

    public async Task<ProcurementDocumentAccessLevel> GetPackageAccessAsync(
        ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        var status = await _dbContext.PrcPackages.AsNoTracking()
            .Where(x => x.Id == packageId && !x.IsDelete)
            .Select(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);
        if (status == null) return ProcurementDocumentAccessLevel.None;

        if (await HasAsync(user, ProcurementPermissions.PackageResource, ProcurementPermissions.ReadAction) &&
            await _packageService.IsInScopeAsync(user, packageId, cancellationToken))
        {
            return ProcurementStatuses.Package.IsPreparationEditable(status) &&
                   await HasAsync(user, ProcurementPermissions.PackageResource, ProcurementPermissions.UpdateAction)
                ? ProcurementDocumentAccessLevel.Edit
                : ProcurementDocumentAccessLevel.Read;
        }

        return await IsAssignedEvaluatorAsync(user, packageId, cancellationToken)
            ? ProcurementDocumentAccessLevel.Read
            : ProcurementDocumentAccessLevel.None;
    }

    public async Task<ProcurementDocumentAccessLevel> GetRfqAccessAsync(
        ClaimsPrincipal user, Guid rfqId, CancellationToken cancellationToken)
    {
        var rfq = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == rfqId && !x.IsDelete && !x.Package!.IsDelete)
            .Select(x => new { x.PackageId, x.Status, PackageStatus = x.Package!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (rfq == null) return ProcurementDocumentAccessLevel.None;

        var canRead = await HasAsync(user, ProcurementPermissions.RfqResource, ProcurementPermissions.ReadAction) ||
                      await HasAsync(user, ProcurementPermissions.QuotationResource, ProcurementPermissions.ReadAction);
        if (canRead && await _packageService.IsInScopeAsync(user, rfq.PackageId, cancellationToken))
        {
            var editable = RfqEditableStatuses.Contains(rfq.Status) && RfqEditablePackageStatuses.Contains(rfq.PackageStatus);
            return editable && await CanEditRfqAsync(user)
                ? ProcurementDocumentAccessLevel.Edit
                : ProcurementDocumentAccessLevel.Read;
        }

        return await IsAssignedEvaluatorAsync(user, rfq.PackageId, cancellationToken)
            ? ProcurementDocumentAccessLevel.Read
            : ProcurementDocumentAccessLevel.None;
    }

    /// <summary>
    /// Hak baca penetapan <c>PBJ_PACKAGE_AWARD</c> untuk linimasa persetujuannya (amandemen BE-PBJ-PS-013, 2 Desember 2026):
    /// <c>Read</c> bila pengguna memegang <c>ProcurementPackageAward : Read</c> dan paket penetapan dalam cakupan unitnya —
    /// cakupan yang sama dengan <c>GET /procurement-package-awards/{id}</c>. Tidak pernah <c>Edit</c>.
    /// </summary>
    public async Task<ProcurementDocumentAccessLevel> GetAwardAccessAsync(
        ClaimsPrincipal user, Guid awardId, CancellationToken cancellationToken)
    {
        var packageId = await _dbContext.PrcPackageAwards.AsNoTracking()
            .Where(x => x.Id == awardId && !x.IsDelete && !x.Package!.IsDelete)
            .Select(x => (Guid?)x.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        if (packageId == null) return ProcurementDocumentAccessLevel.None;

        return await HasAsync(user, ProcurementPermissions.PackageAwardResource, ProcurementPermissions.ReadAction) &&
               await _packageService.IsInScopeAsync(user, packageId.Value, cancellationToken)
            ? ProcurementDocumentAccessLevel.Read
            : ProcurementDocumentAccessLevel.None;
    }

    // ── Sebab penolakan ubah lampiran (BE-PBJ-019; PBJ-DEC-152; 02-backend perencanaan-permintaan, tabel sebab) ──
    // Dipanggil hanya sesudah akses dijawab Read. Keadaan dokumen diperiksa lebih dulu, baru hak pengguna (PBJ-ASM-010).
    // Status yang tidak dikenal jatuh ke Final, sama dengan perilaku sebelum task ini.

    /// <summary>
    /// Paket: diputuskan → final; menunggu persetujuan persiapan sampai menunggu persetujuan penetapan → di luar jendela;
    /// <c>DRAFT</c>/<c>PREPARATION_RETURNED</c> → tanpa <c>ProcurementPackage : Update</c>, termasuk evaluator yang ditugaskan.
    /// </summary>
    /// <example>Paket <c>READY_FOR_RFQ</c> → 409 "Dokumen persiapan paket hanya dapat diubah …".</example>
    public async Task<ProcurementAttachmentEditDenial> GetPackageEditDenialAsync(Guid packageId, CancellationToken cancellationToken)
    {
        var status = await _dbContext.PrcPackages.AsNoTracking()
            .Where(x => x.Id == packageId && !x.IsDelete)
            .Select(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);
        if (status != null && ProcurementStatuses.Package.IsPreparationEditable(status))
            return ProcurementAttachmentEditDenial.NotPermitted;
        if (status != null && PackageInProcessStatuses.Contains(status))
            return ProcurementAttachmentEditDenial.OutsideWindow(PackageOutsideWindowMessage);
        return ProcurementAttachmentEditDenial.Final;
    }

    /// <summary>
    /// RFQ: RFQ <c>FAILED</c>/<c>CANCELLED</c> atau paket diputuskan → final; RFQ <c>DRAFT</c>/<c>SENT</c>/<c>CLOSED</c> pada paket
    /// <c>READY_FOR_RFQ</c>/<c>RFQ_OPEN</c>/<c>EVALUATION</c> → tanpa hak ubah RFQ/penawaran, termasuk evaluator; paket lain yang
    /// belum diputuskan → di luar jendela.
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetRfqEditDenialAsync(Guid rfqId, CancellationToken cancellationToken)
    {
        var rfq = await _dbContext.PrcRfqs.AsNoTracking()
            .Where(x => x.Id == rfqId && !x.IsDelete && !x.Package!.IsDelete)
            .Select(x => new { x.Status, PackageStatus = x.Package!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (rfq == null ||
            rfq.Status == ProcurementStatuses.Rfq.Failed ||
            rfq.Status == ProcurementStatuses.Rfq.Cancelled ||
            PackageDecidedStatuses.Contains(rfq.PackageStatus))
            return ProcurementAttachmentEditDenial.Final;
        if (RfqEditableStatuses.Contains(rfq.Status) && RfqEditablePackageStatuses.Contains(rfq.PackageStatus))
            return ProcurementAttachmentEditDenial.NotPermitted;
        return RfqEditableStatuses.Contains(rfq.Status)
            ? ProcurementAttachmentEditDenial.OutsideWindow(RfqOutsideWindowMessage)
            : ProcurementAttachmentEditDenial.Final;
    }

    private async Task<bool> CanEditRfqAsync(ClaimsPrincipal user) =>
        await HasAsync(user, ProcurementPermissions.RfqResource, ProcurementPermissions.UpdateAction) ||
        await HasAsync(user, ProcurementPermissions.QuotationResource, ProcurementPermissions.CreateAction) ||
        await HasAsync(user, ProcurementPermissions.QuotationResource, ProcurementPermissions.UpdateAction);

    private Task<bool> IsAssignedEvaluatorAsync(ClaimsPrincipal user, Guid packageId, CancellationToken cancellationToken)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        return userId == Guid.Empty
            ? Task.FromResult(false)
            : _dbContext.PrcPackageEvaluators.AsNoTracking()
                .AnyAsync(x => x.PackageId == packageId && x.EvaluatorUserId == userId && x.IsActive && !x.IsDelete, cancellationToken);
    }

    private Task<bool> HasAsync(ClaimsPrincipal user, string resource, string action) =>
        _accessPermissionService.HasAccessAsync(user, resource, action);
}

/// <summary>Penyedia akses lampiran paket <c>PBJ_PACKAGE</c> (BE-PBJ-PS-006).</summary>
public sealed class PackageAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementSourcingAccessProvider _provider;

    public PackageAttachmentAccessProvider(ProcurementSourcingAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.Package;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetPackageAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran paket (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetPackageEditDenialAsync(documentId, cancellationToken);
}

/// <summary>Penyedia akses lampiran RFQ dan penawarannya <c>PBJ_RFQ</c> (BE-PBJ-PS-006).</summary>
public sealed class RfqAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementSourcingAccessProvider _provider;

    public RfqAttachmentAccessProvider(ProcurementSourcingAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.Rfq;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetRfqAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran RFQ (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetRfqEditDenialAsync(documentId, cancellationToken);
}

/// <summary>
/// Penyedia akses penetapan <c>PBJ_PACKAGE_AWARD</c> untuk linimasa persetujuan (amandemen BE-PBJ-PS-013, 2 Desember 2026).
/// </summary>
/// <remarks>
/// Hanya membuka baca linimasa lewat <see cref="ProcurementApprovalTimelineService"/>. Penetapan tidak punya lampiran
/// (kontrak <c>PBJ-PS-API</c> 1.0), jadi lampiran jenis ini tetap tertutup: daftar kosong, unduhan 404, unggah ditolak karena
/// aksesnya tidak pernah <c>Edit</c>.
/// </remarks>
public sealed class AwardApprovalAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementSourcingAccessProvider _provider;

    public AwardApprovalAccessProvider(ProcurementSourcingAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.PackageAward;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetAwardAccessAsync(user, documentId, cancellationToken);

    public Task<bool> CanReadAttachmentsAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <summary>Penetapan tidak menerima lampiran: selalu di luar jendela unggah (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(ProcurementAttachmentEditDenial.OutsideWindow(ProcurementSourcingAccessProvider.AwardNoAttachmentMessage));
}

/// <summary>
/// Aturan kategori lampiran paket dan RFQ (BE-PBJ-PS-006; PBJ-DEC-079, PBJ-DEC-095, PBJ-CAP-004).
/// </summary>
/// <remarks>
/// <para><b>Kategori wajib dari daftar jenis dokumen paket.</b> Kategori = <c>DocumentTypeCode</c> jenis dokumen paket yang
/// aktif; kategori bebas ditolak 422 <c>PBJ-VAL-080</c>. Contoh: <c>KAK_TOR</c> diterima, <c>"Lain-lain"</c> ditolak.
/// Huruf kecil dibakukan menjadi huruf besar (<c>kak_tor</c> → <c>KAK_TOR</c>).</para>
/// <para><b>Lampiran harga tertutup.</b> Pengguna tanpa <c>ProcurementPackage : ReadPrice</c> hanya melihat lampiran
/// berkategori jenis dokumen yang <b>bukan</b> <c>IsPriceSensitive</c>. Kategori yang tidak dikenal ikut tersembunyi
/// (fail-closed). Contoh: Keuangan melihat KAK/TOR, tetapi tidak melihat Dasar HPS.</para>
/// </remarks>
public sealed class ProcurementSourcingAttachmentCategoryPolicy : IProcurementAttachmentCategoryPolicy
{
    private readonly ApplicationDbContext _dbContext;
    private readonly AccessPermissionService _accessPermissionService;

    public ProcurementSourcingAttachmentCategoryPolicy(ApplicationDbContext dbContext, AccessPermissionService accessPermissionService)
    {
        _dbContext = dbContext;
        _accessPermissionService = accessPermissionService;
    }

    public bool Handles(string documentType) =>
        string.Equals(documentType, ProcurementDocumentTypes.Package, StringComparison.Ordinal) ||
        string.Equals(documentType, ProcurementDocumentTypes.Rfq, StringComparison.Ordinal);

    public async Task<string> NormalizeCategoryAsync(string documentType, string? category, CancellationToken cancellationToken)
    {
        var code = category?.Trim().ToUpperInvariant() ?? string.Empty;
        if (code.Length == 0)
            throw new ProcurementAttachmentValidationException("PBJ-VAL-080", "Pilih jenis dokumen paket untuk lampiran ini.");

        var known = await _dbContext.MstProcurementPackageDocumentTypes.AsNoTracking()
            .Where(x => x.DocumentTypeCode == code && x.IsActive && !x.IsDelete)
            .Select(x => x.DocumentTypeCode)
            .FirstOrDefaultAsync(cancellationToken);
        return known ?? throw new ProcurementAttachmentValidationException(
            "PBJ-VAL-080", "Jenis dokumen paket tidak dikenal atau sudah tidak aktif. Pilih dari daftar jenis dokumen paket.");
    }

    public async Task<IReadOnlySet<string>?> GetVisibleCategoriesAsync(
        ClaimsPrincipal user, string documentType, CancellationToken cancellationToken)
    {
        if (await _accessPermissionService.HasAccessAsync(user, ProcurementPermissions.PackageResource, ProcurementPermissions.ReadPriceAction))
            return null;

        var codes = await _dbContext.MstProcurementPackageDocumentTypes.AsNoTracking()
            .Where(x => !x.IsDelete && !x.IsPriceSensitive)
            .Select(x => x.DocumentTypeCode)
            .ToListAsync(cancellationToken);
        return new HashSet<string>(codes, StringComparer.Ordinal);
    }
}
