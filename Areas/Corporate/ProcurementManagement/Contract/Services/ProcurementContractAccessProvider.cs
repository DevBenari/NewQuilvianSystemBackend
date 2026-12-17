using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Kategori tetap lampiran dokumen kontrak (BE-PBJ-KP-005; kamus data kontrak-pelaksanaan bagian 6; arsitektur bagian 12:
/// tanpa master kategori). Kategori bertanda tertutup harga hanya terlihat oleh pemegang <c>ProcurementContract : ReadPrice</c>
/// (PBJ-DEC-131).
/// </summary>
/// <remarks>
/// Contoh: SPK-000004 bertanda tangan diunggah berkategori <c>KONTRAK</c>; jaminan pelaksanaan dari bank berkategori
/// <c>JAMINAN</c>; foto kursi roda yang rangkanya bengkok pada NCR-000003 berkategori <c>FOTO</c>.
/// </remarks>
public static class ProcurementContractAttachmentCategories
{
    public const string Contract = "KONTRAK";
    public const string Guarantee = "JAMINAN";
    public const string Addendum = "ADDENDUM";
    public const string Bast = "BAST";
    public const string Photo = "FOTO";
    public const string Other = "LAINNYA";

    /// <summary>Kategori yang memuat nilai kontrak (PBJ-KP-PERM bagian 4; arsitektur bagian 11).</summary>
    public static readonly IReadOnlySet<string> PriceSensitive = new HashSet<string>(StringComparer.Ordinal)
    {
        Contract,
        Guarantee,
        Addendum
    };

    private static readonly IReadOnlyDictionary<string, string[]> ByDocumentType = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        [ProcurementDocumentTypes.Contract] = [Contract, Guarantee, Other],
        [ProcurementDocumentTypes.ContractAddendum] = [Addendum, Other],
        [ProcurementDocumentTypes.Inspection] = [Bast, Photo, Other],
        [ProcurementDocumentTypes.NonConformance] = [Photo, Other]
    };

    /// <summary>
    /// Kategori bawaan bila isian kosong. Hanya dokumen yang kategori pokoknya bernilai yang punya bawaan, supaya berkas yang
    /// lupa diberi kategori jatuh ke kategori tertutup harga (PBJ-KP-PERM bagian 4: <c>KONTRAK</c> bawaan untuk
    /// <c>PBJ_CONTRACT</c>). Pemeriksaan dan NCR wajib memilih.
    /// </summary>
    private static readonly IReadOnlyDictionary<string, string> Defaults = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementDocumentTypes.Contract] = Contract,
        [ProcurementDocumentTypes.ContractAddendum] = Addendum
    };

    /// <summary>Jenis dokumen kontrak yang menerima lampiran.</summary>
    public static bool HasAttachments(string documentType) => ByDocumentType.ContainsKey(documentType);

    /// <summary>Kategori sah untuk jenis dokumen; kosong bila jenis itu tidak menerima lampiran.</summary>
    public static IReadOnlyList<string> For(string documentType) =>
        ByDocumentType.TryGetValue(documentType, out var categories) ? categories : [];

    public static string? DefaultFor(string documentType) =>
        Defaults.TryGetValue(documentType, out var category) ? category : null;
}

/// <summary>
/// Hak atas dokumen induk lampiran dan linimasa persetujuan sub-modul Kontrak &amp; Pelaksanaan (BE-PBJ-KP-005; arsitektur
/// bagian 4.2; PBJ-KP-PERM 1.0 bagian 2–4) untuk tujuh jenis dokumen: <c>PBJ_CONTRACT</c>, <c>PBJ_CONTRACT_ADDENDUM</c>,
/// <c>PBJ_CONTRACT_COMPLETION</c>, <c>PBJ_CONTRACT_TERMINATION</c>, <c>PBJ_INSPECTION</c>, <c>PBJ_BAST</c>, <c>PBJ_NCR</c>.
/// Dipakai <see cref="ProcurementAttachmentService"/> dan <see cref="ProcurementApprovalTimelineService"/> lewat adaptor
/// <see cref="IProcurementDocumentAccessProvider"/> di bawah.
/// </summary>
/// <remarks>
/// <para><b>Cakupan unit</b> selalu dari kontrak induk: unit penempatan pengguna ada di <c>PrcContractUnit</c>, atau pengguna
/// memegang <c>ProcurementContract : ReadAllUnits</c>. Di luar cakupan → <see cref="ProcurementDocumentAccessLevel.None"/> (404).</para>
/// <para><b>Izin baca/tulis</b> dari resource masing-masing dokumen, dicentang admin di Akses Role (tanpa nama peran):
/// kontrak, penyelesaian, pemutusan → <c>ProcurementContract</c>; addendum → <c>ProcurementContractAddendum</c>; pemeriksaan
/// dan BAST → <c>ProcurementInspection</c>; NCR → <c>ProcurementNonConformance</c>.</para>
/// <para><b>Kapan boleh unggah/tarik</b> (keputusan pengguna sesi 4 Desember 2026, dicatat di laporan BE-PBJ-KP-005):
/// arsip kontrak selama kontrak <c>DRAFT</c>/<c>RETURNED</c>/<c>ACTIVE</c> dengan <c>ProcurementContract : Update</c>
/// (jaminan pelaksanaan sering datang sesudah tanda tangan); addendum selama <c>DRAFT</c>/<c>RETURNED</c> dengan
/// <c>ProcurementContractAddendum : Update</c>; pemeriksaan selama <c>RECORDED</c> dan NCR selama <c>OPEN</c> dengan izin
/// <c>Create</c> resource-nya, keduanya selama kontrak induk belum final. Di luar itu hanya baca.</para>
/// <para>Harga tidak diatur di sini, melainkan oleh <see cref="ProcurementContractAttachmentCategoryPolicy"/>.</para>
/// </remarks>
public sealed class ProcurementContractAccessProvider
{
    private const string ContractResource = ProcurementPermissions.ContractResource;

    private static readonly HashSet<string> ArchiveEditableStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Draft,
        ProcurementStatuses.Contract.Returned,
        ProcurementStatuses.Contract.Active
    };

    private static readonly HashSet<string> FinalStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Completed,
        ProcurementStatuses.Contract.Terminated,
        ProcurementStatuses.Contract.Rejected
    };

    private static readonly HashSet<string> AddendumEditableStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.ContractAddendum.Draft,
        ProcurementStatuses.ContractAddendum.Returned
    };

    /// <summary>Kontrak yang sedang menunggu persetujuan: belum diputuskan, tetapi di luar jendela unggah (BE-PBJ-019).</summary>
    private static readonly HashSet<string> PendingStatuses = new(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.PendingApproval,
        ProcurementStatuses.Contract.CompletionPendingApproval,
        ProcurementStatuses.Contract.TerminationPendingApproval
    };

    // Pesan 409 per jenis dokumen kontrak (PBJ-PP-VAL 1.4 bagian 3.1; PBJ-DEC-152).
    internal const string ContractOutsideWindowMessage =
        "Arsip kontrak hanya dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif.";
    internal const string AddendumOutsideWindowMessage =
        "Lampiran addendum hanya dapat diubah saat addendum Draf atau Dikembalikan dan kontraknya Aktif.";
    internal const string BastNoAttachmentMessage =
        "BAST tidak menerima lampiran. Unggah berkas BAST bertanda tangan ke pemeriksaannya.";
    internal const string NoAttachmentMessage = "Dokumen ini tidak menerima lampiran.";

    private readonly ApplicationDbContext _dbContext;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly ProcurementDataScopeService _scopeService;

    public ProcurementContractAccessProvider(
        ApplicationDbContext dbContext,
        AccessPermissionService accessPermissionService,
        ProcurementDataScopeService scopeService)
    {
        _dbContext = dbContext;
        _accessPermissionService = accessPermissionService;
        _scopeService = scopeService;
    }

    /// <summary>Arsip kontrak <c>PBJ_CONTRACT</c>.</summary>
    public async Task<ProcurementDocumentAccessLevel> GetContractAccessAsync(
        ClaimsPrincipal user, Guid contractId, CancellationToken cancellationToken)
    {
        var status = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == contractId && !x.IsDelete)
            .Select(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);
        if (status == null ||
            !await HasAsync(user, ContractResource, ProcurementPermissions.ReadAction) ||
            !await IsContractInScopeAsync(user, contractId, cancellationToken))
            return ProcurementDocumentAccessLevel.None;

        return ArchiveEditableStatuses.Contains(status) &&
               await HasAsync(user, ContractResource, ProcurementPermissions.UpdateAction)
            ? ProcurementDocumentAccessLevel.Edit
            : ProcurementDocumentAccessLevel.Read;
    }

    /// <summary>
    /// Penyelesaian dengan pengecualian (<c>PBJ_CONTRACT_COMPLETION</c>) dan pemutusan (<c>PBJ_CONTRACT_TERMINATION</c>):
    /// nomor dokumennya = id kontrak, karena instance <c>Wfl</c>-nya disimpan di <c>PrcContract</c>. Hanya baca; tanpa lampiran.
    /// </summary>
    public async Task<ProcurementDocumentAccessLevel> GetContractApprovalAccessAsync(
        ClaimsPrincipal user, Guid contractId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.PrcContracts.AsNoTracking()
            .AnyAsync(x => x.Id == contractId && !x.IsDelete, cancellationToken);
        return exists &&
               await HasAsync(user, ContractResource, ProcurementPermissions.ReadAction) &&
               await IsContractInScopeAsync(user, contractId, cancellationToken)
            ? ProcurementDocumentAccessLevel.Read
            : ProcurementDocumentAccessLevel.None;
    }

    /// <summary>Addendum <c>PBJ_CONTRACT_ADDENDUM</c>.</summary>
    public async Task<ProcurementDocumentAccessLevel> GetAddendumAccessAsync(
        ClaimsPrincipal user, Guid addendumId, CancellationToken cancellationToken)
    {
        var addendum = await _dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.Id == addendumId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.ContractId, x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (addendum == null ||
            !await HasAsync(user, ProcurementPermissions.ContractAddendumResource, ProcurementPermissions.ReadAction) ||
            !await IsContractInScopeAsync(user, addendum.ContractId, cancellationToken))
            return ProcurementDocumentAccessLevel.None;

        var editable = AddendumEditableStatuses.Contains(addendum.Status) &&
                       addendum.ContractStatus == ProcurementStatuses.Contract.Active;
        return editable &&
               await HasAsync(user, ProcurementPermissions.ContractAddendumResource, ProcurementPermissions.UpdateAction)
            ? ProcurementDocumentAccessLevel.Edit
            : ProcurementDocumentAccessLevel.Read;
    }

    /// <summary>Pemeriksaan <c>PBJ_INSPECTION</c> (dokumen BAST bertanda tangan dan foto penerimaan).</summary>
    public async Task<ProcurementDocumentAccessLevel> GetInspectionAccessAsync(
        ClaimsPrincipal user, Guid inspectionId, CancellationToken cancellationToken)
    {
        var inspection = await _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.Id == inspectionId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.ContractId, x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (inspection == null ||
            !await HasAsync(user, ProcurementPermissions.InspectionResource, ProcurementPermissions.ReadAction) ||
            !await IsContractInScopeAsync(user, inspection.ContractId, cancellationToken))
            return ProcurementDocumentAccessLevel.None;

        var editable = inspection.Status == ProcurementStatuses.Inspection.Recorded &&
                       !FinalStatuses.Contains(inspection.ContractStatus);
        return editable &&
               await HasAsync(user, ProcurementPermissions.InspectionResource, ProcurementPermissions.CreateAction)
            ? ProcurementDocumentAccessLevel.Edit
            : ProcurementDocumentAccessLevel.Read;
    }

    /// <summary>BAST <c>PBJ_BAST</c>: riwayat saja; berkas BAST bertanda tangan diunggah ke pemeriksaannya. Hanya baca.</summary>
    public async Task<ProcurementDocumentAccessLevel> GetBastAccessAsync(
        ClaimsPrincipal user, Guid bastId, CancellationToken cancellationToken)
    {
        var contractId = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.Id == bastId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => (Guid?)x.ContractId)
            .FirstOrDefaultAsync(cancellationToken);
        return contractId.HasValue &&
               await HasAsync(user, ProcurementPermissions.InspectionResource, ProcurementPermissions.ReadAction) &&
               await IsContractInScopeAsync(user, contractId.Value, cancellationToken)
            ? ProcurementDocumentAccessLevel.Read
            : ProcurementDocumentAccessLevel.None;
    }

    /// <summary>Ketidaksesuaian <c>PBJ_NCR</c> (foto barang bermasalah).</summary>
    public async Task<ProcurementDocumentAccessLevel> GetNonConformanceAccessAsync(
        ClaimsPrincipal user, Guid nonConformanceId, CancellationToken cancellationToken)
    {
        var ncr = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.Id == nonConformanceId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.ContractId, x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (ncr == null ||
            !await HasAsync(user, ProcurementPermissions.NonConformanceResource, ProcurementPermissions.ReadAction) ||
            !await IsContractInScopeAsync(user, ncr.ContractId, cancellationToken))
            return ProcurementDocumentAccessLevel.None;

        var editable = ncr.Status == ProcurementStatuses.NonConformance.Open && !FinalStatuses.Contains(ncr.ContractStatus);
        return editable &&
               await HasAsync(user, ProcurementPermissions.NonConformanceResource, ProcurementPermissions.CreateAction)
            ? ProcurementDocumentAccessLevel.Edit
            : ProcurementDocumentAccessLevel.Read;
    }

    // ── Sebab penolakan ubah lampiran (BE-PBJ-019; PBJ-DEC-152; 02-backend perencanaan-permintaan, tabel sebab) ──
    // Dipanggil hanya sesudah akses dijawab Read. Keadaan dokumen diperiksa lebih dulu, baru hak pengguna (PBJ-ASM-010):
    // dokumen di dalam jendela unggah berarti pengguna tidak memegang izin ubahnya → NotPermitted (403). Status yang
    // tidak dikenal jatuh ke Final, sama dengan perilaku sebelum task ini.

    /// <summary>
    /// Arsip kontrak: <c>COMPLETED</c>/<c>TERMINATED</c>/<c>REJECTED</c> → final; menunggu persetujuan (kontrak, penyelesaian,
    /// pemutusan) → di luar jendela; <c>DRAFT</c>/<c>RETURNED</c>/<c>ACTIVE</c> → tanpa <c>ProcurementContract : Update</c>.
    /// </summary>
    /// <example>Pemeriksa yang hanya memegang Read mengunggah ke SPK <c>DRAFT</c> → NotPermitted (AT-PP-89).</example>
    public async Task<ProcurementAttachmentEditDenial> GetContractEditDenialAsync(Guid contractId, CancellationToken cancellationToken)
    {
        var status = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == contractId && !x.IsDelete)
            .Select(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);
        if (status != null && PendingStatuses.Contains(status))
            return ProcurementAttachmentEditDenial.OutsideWindow(ContractOutsideWindowMessage);
        if (status != null && ArchiveEditableStatuses.Contains(status))
            return ProcurementAttachmentEditDenial.NotPermitted;
        return ProcurementAttachmentEditDenial.Final;
    }

    /// <summary>
    /// Addendum: addendum <c>APPROVED</c>/<c>REJECTED</c> atau kontrak final → final; addendum <c>PENDING_APPROVAL</c> atau
    /// kontrak menunggu persetujuan penyelesaian/pemutusan → di luar jendela; addendum <c>DRAFT</c>/<c>RETURNED</c> pada
    /// kontrak <c>ACTIVE</c> → tanpa <c>ProcurementContractAddendum : Update</c>.
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetAddendumEditDenialAsync(Guid addendumId, CancellationToken cancellationToken)
    {
        var addendum = await _dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.Id == addendumId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        if (addendum == null ||
            addendum.Status == ProcurementStatuses.ContractAddendum.Approved ||
            addendum.Status == ProcurementStatuses.ContractAddendum.Rejected ||
            FinalStatuses.Contains(addendum.ContractStatus))
            return ProcurementAttachmentEditDenial.Final;
        if (AddendumEditableStatuses.Contains(addendum.Status) &&
            addendum.ContractStatus == ProcurementStatuses.Contract.Active)
            return ProcurementAttachmentEditDenial.NotPermitted;
        return ProcurementAttachmentEditDenial.OutsideWindow(AddendumOutsideWindowMessage);
    }

    /// <summary>
    /// Pemeriksaan: <c>RECORDED</c> pada kontrak yang belum final → tanpa <c>ProcurementInspection : Create</c>; selain itu
    /// (<c>CANCELLED</c>, atau kontrak final) → final. Tidak ada keadaan "sedang diproses" (catatan 3 tabel sebab).
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetInspectionEditDenialAsync(Guid inspectionId, CancellationToken cancellationToken)
    {
        var inspection = await _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.Id == inspectionId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        return inspection != null &&
               inspection.Status == ProcurementStatuses.Inspection.Recorded &&
               !FinalStatuses.Contains(inspection.ContractStatus)
            ? ProcurementAttachmentEditDenial.NotPermitted
            : ProcurementAttachmentEditDenial.Final;
    }

    /// <summary>
    /// NCR: <c>OPEN</c> pada kontrak yang belum final → tanpa <c>ProcurementNonConformance : Create</c>; selain itu
    /// (<c>CLOSED</c>, atau kontrak final) → final.
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetNonConformanceEditDenialAsync(Guid nonConformanceId, CancellationToken cancellationToken)
    {
        var ncr = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.Id == nonConformanceId && !x.IsDelete && !x.Contract!.IsDelete)
            .Select(x => new { x.Status, ContractStatus = x.Contract!.Status })
            .FirstOrDefaultAsync(cancellationToken);
        return ncr != null &&
               ncr.Status == ProcurementStatuses.NonConformance.Open &&
               !FinalStatuses.Contains(ncr.ContractStatus)
            ? ProcurementAttachmentEditDenial.NotPermitted
            : ProcurementAttachmentEditDenial.Final;
    }

    /// <summary>Cakupan unit kontrak, sama dengan daftar dan detail kontrak (<c>ProcurementContractService</c>).</summary>
    private async Task<bool> IsContractInScopeAsync(ClaimsPrincipal user, Guid contractId, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, ContractResource, cancellationToken);
        if (scope.IsAllUnits) return true;
        if (scope.IsEmpty) return false;

        var departmentIds = scope.DepartmentIds.ToList();
        return await _dbContext.PrcContractUnits.AsNoTracking()
            .AnyAsync(x => x.ContractId == contractId && !x.IsDelete && departmentIds.Contains(x.DepartmentId), cancellationToken);
    }

    private Task<bool> HasAsync(ClaimsPrincipal user, string resource, string action) =>
        _accessPermissionService.HasAccessAsync(user, resource, action);
}

/// <summary>Penyedia akses arsip kontrak <c>PBJ_CONTRACT</c> (BE-PBJ-KP-005).</summary>
public sealed class ContractAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public ContractAttachmentAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.Contract;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetContractAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah arsip kontrak (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetContractEditDenialAsync(documentId, cancellationToken);
}

/// <summary>Penyedia akses lampiran addendum <c>PBJ_CONTRACT_ADDENDUM</c> (BE-PBJ-KP-005).</summary>
public sealed class ContractAddendumAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public ContractAddendumAttachmentAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.ContractAddendum;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetAddendumAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran addendum (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetAddendumEditDenialAsync(documentId, cancellationToken);
}

/// <summary>
/// Penyedia akses penyelesaian dengan pengecualian <c>PBJ_CONTRACT_COMPLETION</c> (BE-PBJ-KP-005): baca linimasa saja; lampiran
/// tertutup (daftar kosong, unduhan 404, unggah ditolak karena aksesnya tidak pernah <c>Edit</c>).
/// </summary>
public sealed class ContractCompletionAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public ContractCompletionAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.ContractCompletion;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetContractApprovalAccessAsync(user, documentId, cancellationToken);

    public Task<bool> CanReadAttachmentsAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <summary>Penyelesaian tidak menerima lampiran: selalu di luar jendela unggah (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(ProcurementAttachmentEditDenial.OutsideWindow(ProcurementContractAccessProvider.NoAttachmentMessage));
}

/// <summary>Penyedia akses pemutusan <c>PBJ_CONTRACT_TERMINATION</c> (BE-PBJ-KP-005): baca linimasa saja; lampiran tertutup.</summary>
public sealed class ContractTerminationAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public ContractTerminationAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.ContractTermination;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetContractApprovalAccessAsync(user, documentId, cancellationToken);

    public Task<bool> CanReadAttachmentsAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <summary>Pemutusan tidak menerima lampiran: selalu di luar jendela unggah (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(ProcurementAttachmentEditDenial.OutsideWindow(ProcurementContractAccessProvider.NoAttachmentMessage));
}

/// <summary>Penyedia akses lampiran pemeriksaan <c>PBJ_INSPECTION</c> (BE-PBJ-KP-005).</summary>
public sealed class InspectionAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public InspectionAttachmentAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.Inspection;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetInspectionAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran pemeriksaan (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetInspectionEditDenialAsync(documentId, cancellationToken);
}

/// <summary>Penyedia akses BAST <c>PBJ_BAST</c> (BE-PBJ-KP-005): baca riwayat saja; lampiran tertutup (berkasnya di pemeriksaan).</summary>
public sealed class BastAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public BastAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.Bast;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetBastAccessAsync(user, documentId, cancellationToken);

    public Task<bool> CanReadAttachmentsAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <summary>BAST tidak menerima lampiran; berkasnya ke pemeriksaan (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        Task.FromResult(ProcurementAttachmentEditDenial.OutsideWindow(ProcurementContractAccessProvider.BastNoAttachmentMessage));
}

/// <summary>Penyedia akses lampiran NCR <c>PBJ_NCR</c> (BE-PBJ-KP-005).</summary>
public sealed class NonConformanceAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementContractAccessProvider _provider;

    public NonConformanceAttachmentAccessProvider(ProcurementContractAccessProvider provider) => _provider = provider;

    public string DocumentType => ProcurementDocumentTypes.NonConformance;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetNonConformanceAccessAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran NCR (BE-PBJ-019, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _provider.GetNonConformanceEditDenialAsync(documentId, cancellationToken);
}

/// <summary>
/// Aturan kategori lampiran kontrak, addendum, pemeriksaan, dan NCR (BE-PBJ-KP-005; FR-KP-062; PBJ-DEC-128, PBJ-DEC-131).
/// </summary>
/// <remarks>
/// <para><b>Kategori dari daftar tetap</b> <see cref="ProcurementContractAttachmentCategories"/>; kategori lain ditolak 422
/// <c>PBJ-VAL-080</c>. Huruf kecil dibakukan (<c>jaminan</c> → <c>JAMINAN</c>). Isian kosong pada kontrak menjadi
/// <c>KONTRAK</c> dan pada addendum menjadi <c>ADDENDUM</c> (tertutup harga); pada pemeriksaan dan NCR wajib dipilih.</para>
/// <para><b>Lampiran bernilai tertutup.</b> Tanpa <c>ProcurementContract : ReadPrice</c>, kategori <c>KONTRAK</c>,
/// <c>JAMINAN</c>, <c>ADDENDUM</c> tidak didaftar dan unduhannya 404; kategori yang tidak dikenal ikut tersembunyi
/// (fail-closed). Contoh: pemeriksa IGD melihat <c>LAINNYA</c> pada arsip SPK, tetapi tidak melihat SPK bertanda tangan.</para>
/// </remarks>
public sealed class ProcurementContractAttachmentCategoryPolicy : IProcurementAttachmentCategoryPolicy
{
    private readonly AccessPermissionService _accessPermissionService;

    public ProcurementContractAttachmentCategoryPolicy(AccessPermissionService accessPermissionService)
    {
        _accessPermissionService = accessPermissionService;
    }

    public bool Handles(string documentType) => ProcurementContractAttachmentCategories.HasAttachments(documentType);

    public Task<string> NormalizeCategoryAsync(string documentType, string? category, CancellationToken cancellationToken)
    {
        var allowed = ProcurementContractAttachmentCategories.For(documentType);
        var code = category?.Trim().ToUpperInvariant() ?? string.Empty;
        if (code.Length == 0)
        {
            code = ProcurementContractAttachmentCategories.DefaultFor(documentType)
                ?? throw new ProcurementAttachmentValidationException(
                    "PBJ-VAL-080", $"Pilih kategori lampiran: {string.Join(", ", allowed)}.");
        }

        return allowed.Contains(code, StringComparer.Ordinal)
            ? Task.FromResult(code)
            : throw new ProcurementAttachmentValidationException(
                "PBJ-VAL-080", $"Kategori lampiran tidak dikenal untuk dokumen ini. Pilih salah satu: {string.Join(", ", allowed)}.");
    }

    public async Task<IReadOnlySet<string>?> GetVisibleCategoriesAsync(
        ClaimsPrincipal user, string documentType, CancellationToken cancellationToken)
    {
        if (await _accessPermissionService.HasAccessAsync(
                user, ProcurementPermissions.ContractResource, ProcurementPermissions.ReadPriceAction))
            return null;

        return new HashSet<string>(
            ProcurementContractAttachmentCategories.For(documentType)
                .Where(x => !ProcurementContractAttachmentCategories.PriceSensitive.Contains(x)),
            StringComparer.Ordinal);
    }
}
