using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>
/// Alur koordinasi pengaduan oleh petugas CRM (<c>BE-CRM-111</c>, state <c>v3</c>, <c>CRM-DEC-060</c>, <c>G-04</c>).
/// Setiap perintah: pengaduan Selesai ditolak (<c>VAL-42</c>), versi data wajib sama (<c>VAL-17</c>), menulis riwayat
/// <see cref="CrmServiceComplaintEvent"/>, memperbarui <c>RowVersion</c>, dan mencatat audit tanpa kolom sensitif.
/// </summary>
public sealed partial class CrmServiceComplaintService
{
    public const int InitialResponseNoteMaxLength = 500;
    public const int ResultConveyedNoteMaxLength = 1000;
    public const int AnonymousClosureNoteMaxLength = 500;
    private const int EventValueMaxLength = 200;

    public const string StaleRowVersionMessage = "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.";
    public const string ClosedComplaintMessage = "Pengaduan ini sudah selesai. Bila pelapor mengeluh lagi, buat pengaduan lanjutan.";
    public const string IncidentMustStayRedMessage = "Pengaduan bertanda Diduga IKP harus tetap Merah. Lepas tanda IKP lebih dulu bila memang bukan insiden.";
    public const string UnitAlreadyAnsweredMessage = "Unit sudah menjawab. Kembalikan jawaban bila perlu, jangan alihkan unit.";
    public const string WaitForUnitAnswerMessage = "Tunggu jawaban unit sebelum menutup, atau tutup sebagai duplikat.";
    public const string ResultNotConveyedMessage = "Catat cara dan waktu penyampaian hasil ke pelapor sebelum menutup.";
    public const string AnonymousClosureNoteMessage = "Isi keterangan penutupan pengaduan anonim.";
    private const string ReasonMessage = "Tulis alasan minimal 10 karakter.";

    /// <summary>Koreksi uraian, kategori, waktu, atau lokasi kejadian. Uraian lama tersimpan di riwayat (<c>G-04</c>, <c>FR-CRM-164</c>).</summary>
    public async Task<CrmComplaintDetailResponse> CorrectContentAsync(
        Guid id,
        CorrectCrmComplaintContentRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        var errors = new ErrorList();
        var description = Clean(request.Description);
        if (description is null || description.Length < DescriptionMinLength)
        {
            errors.Add("VAL-35", nameof(request.Description), "Tulis uraian pengaduan minimal 10 karakter.");
        }
        else if (description.Length > DescriptionMaxLength)
        {
            errors.Add("VAL-35", nameof(request.Description), $"Uraian pengaduan paling panjang {DescriptionMaxLength} karakter.");
        }

        var categoryChanged = request.CategoryId != complaint.CategoryId;
        if (categoryChanged && !await _context.MstCrmComplaintCategories.AnyAsync(
                x => x.Id == request.CategoryId && x.IsActive && !x.IsDelete, cancellationToken))
        {
            errors.Add("VAL-38", nameof(request.CategoryId), "Kategori ini sudah tidak dipakai. Pilih kategori lain.");
        }

        DateTime? incidentAt = request.IncidentAt is DateTime incident ? CrmTime.ToUtc(incident) : null;
        if (incidentAt > nowUtc + FutureTolerance)
        {
            errors.Add("VAL-37", nameof(request.IncidentAt), "Waktu kejadian tidak boleh di masa depan.");
        }

        var incidentLocation = Clean(request.IncidentLocation);
        if (incidentLocation is { Length: > IncidentLocationMaxLength })
        {
            errors.Add("VAL-35", nameof(request.IncidentLocation), $"Lokasi kejadian paling panjang {IncidentLocationMaxLength} karakter.");
        }

        var reason = ValidateReason(request.Reason, errors);
        errors.ThrowIfAny();

        var fromParts = new List<string>();
        var toParts = new List<string>();
        var changedFields = new List<string>();
        string? previousDescription = null;

        if (!string.Equals(description, complaint.Description, StringComparison.Ordinal))
        {
            previousDescription = complaint.Description;
            fromParts.Add("Uraian");
            toParts.Add("Uraian");
            changedFields.Add("uraian");
        }

        if (categoryChanged)
        {
            var names = await _context.MstCrmComplaintCategories
                .AsNoTracking()
                .Where(x => x.Id == complaint.CategoryId || x.Id == request.CategoryId)
                .ToDictionaryAsync(x => x.Id, x => x.CategoryName, cancellationToken);
            fromParts.Add($"Kategori {names.GetValueOrDefault(complaint.CategoryId, "-")}");
            toParts.Add($"Kategori {names.GetValueOrDefault(request.CategoryId, "-")}");
            changedFields.Add("kategori");
        }

        if (incidentAt != complaint.IncidentAt)
        {
            fromParts.Add($"Waktu kejadian {FormatWib(complaint.IncidentAt)}");
            toParts.Add($"Waktu kejadian {FormatWib(incidentAt)}");
            changedFields.Add("waktu kejadian");
        }

        if (!string.Equals(incidentLocation, complaint.IncidentLocation, StringComparison.Ordinal))
        {
            fromParts.Add($"Lokasi {complaint.IncidentLocation ?? "-"}");
            toParts.Add($"Lokasi {incidentLocation ?? "-"}");
            changedFields.Add("lokasi kejadian");
        }

        if (changedFields.Count == 0)
        {
            throw new CrmValidationException(
                "VAL-NOCHANGE",
                "Tidak ada isi yang berubah.",
                [new CrmFieldError(nameof(request.Description), "Tidak ada isi yang berubah.")]);
        }

        complaint.Description = description!;
        complaint.CategoryId = request.CategoryId;
        complaint.IncidentAt = incidentAt;
        complaint.IncidentLocation = incidentLocation;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.ContentCorrected, string.Join("; ", fromParts), string.Join("; ", toParts),
            reason, actorUserId, nowUtc, previousDescription);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.CorrectContent",
            $"Isi pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dikoreksi: {string.Join(", ", changedFields)}.");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>
    /// Ubah tingkat dengan alasan. Target selesai dihitung ulang dari <c>ReceivedAt</c> (<c>INV-CRM-07</c>, <c>FR-CRM-152</c>);
    /// batas tanggapan awal tidak berubah. Pengaduan Diduga IKP tidak dapat turun dari Merah (<c>VAL-40</c>).
    /// </summary>
    public async Task<CrmComplaintDetailResponse> ChangeLevelAsync(
        Guid id,
        ChangeCrmComplaintLevelRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        var errors = new ErrorList();
        if (!Enum.IsDefined(request.Level))
        {
            errors.Add("VAL-ENUM", nameof(request.Level), "Pilih tingkat pengaduan.");
        }

        var reason = ValidateReason(request.Reason, errors);
        errors.ThrowIfAny();

        if (complaint.IsSuspectedIncident && request.Level != CrmComplaintLevel.Red)
        {
            throw new CrmConflictException(IncidentMustStayRedMessage);
        }

        if (request.Level == complaint.Level)
        {
            throw new CrmValidationException(
                "VAL-NOCHANGE",
                "Tingkat baru sama dengan tingkat sekarang.",
                [new CrmFieldError(nameof(request.Level), "Tingkat baru sama dengan tingkat sekarang.")]);
        }

        var previousLevel = complaint.Level;
        var previousDueAt = complaint.ResolutionDueAt;
        var targets = await CalculateTargetsAsync(complaint.ReceivedAt, request.Level, complaint.ReporterType, cancellationToken);

        complaint.Level = request.Level;
        complaint.ResolutionDueAt = targets.ResolutionDueAt;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.LevelChanged, CrmServiceComplaintLabels.Level(previousLevel),
            CrmServiceComplaintLabels.Level(request.Level), reason, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.ChangeLevel",
            $"Tingkat pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) diubah {CrmServiceComplaintLabels.Level(previousLevel)} → " +
            $"{CrmServiceComplaintLabels.Level(request.Level)}; target selesai {FormatWib(previousDueAt)} → {FormatWib(complaint.ResolutionDueAt)} WIB.");

        // BE-CRM-113: tingkat baru yang dieskalasi (bawaan Merah) memberi tahu manajemen sesudah commit.
        await _alertService.NotifyAfterCommitAsync(complaint.Id, Now(), cancellationToken);

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Teruskan pengaduan Diterima ke satu departemen aktif (<c>CRM-DEC-060</c>).</summary>
    public async Task<CrmComplaintDetailResponse> ForwardAsync(
        Guid id,
        ForwardCrmComplaintRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        if (complaint.Status != CrmComplaintStatus.Received)
        {
            throw new CrmConflictException("Pengaduan sudah diteruskan ke unit. Gunakan Alihkan unit bila unitnya salah.");
        }

        var departmentName = await GetActiveDepartmentNameAsync(request.DepartmentId, cancellationToken);

        complaint.ResponsibleDepartmentId = request.DepartmentId;
        complaint.Status = CrmComplaintStatus.Forwarded;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.Forwarded, CrmServiceComplaintLabels.Status(CrmComplaintStatus.Received),
            departmentName, null, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.Forward",
            $"Pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) diteruskan ke departemen {departmentName} ({request.DepartmentId:D}): " +
            "status Diterima → Diteruskan.");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Alihkan ke departemen lain selama unit belum menjawab (<c>G-04</c>, <c>VAL-43</c>). Target tidak berubah.</summary>
    public async Task<CrmComplaintDetailResponse> ReassignAsync(
        Guid id,
        ReassignCrmComplaintRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        if (complaint.Status == CrmComplaintStatus.Received)
        {
            throw new CrmConflictException("Pengaduan belum diteruskan ke unit. Teruskan lebih dulu.");
        }

        // VAL-43: ada jawaban unit yang menunggu ditinjau atau sudah diterima.
        if (complaint.Status == CrmComplaintStatus.Answered ||
            await _context.CrmServiceComplaintResponses.AnyAsync(
                x => x.ComplaintId == complaint.Id && !x.IsDelete && x.ReviewOutcome != CrmComplaintResponseReview.Returned,
                cancellationToken))
        {
            throw new CrmConflictException(UnitAlreadyAnsweredMessage);
        }

        var errors = new ErrorList();
        var reason = ValidateReason(request.Reason, errors);
        errors.ThrowIfAny();

        if (request.DepartmentId == complaint.ResponsibleDepartmentId)
        {
            throw new CrmValidationException(
                "VAL-NOCHANGE",
                "Pilih departemen lain.",
                [new CrmFieldError(nameof(request.DepartmentId), "Pengaduan sudah diteruskan ke departemen ini.")]);
        }

        var departmentName = await GetActiveDepartmentNameAsync(request.DepartmentId, cancellationToken);
        var previousDepartmentId = complaint.ResponsibleDepartmentId;
        var previousName = previousDepartmentId is Guid previousId
            ? await _context.MstDepartments.AsNoTracking().Where(x => x.Id == previousId).Select(x => x.DepartmentName)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        complaint.ResponsibleDepartmentId = request.DepartmentId;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.DepartmentReassigned, previousName ?? "-", departmentName, reason, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.Reassign",
            $"Pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dialihkan dari departemen {previousName ?? "-"} ({previousDepartmentId:D}) " +
            $"ke {departmentName} ({request.DepartmentId:D}); status tetap Diteruskan.");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Terima jawaban unit yang menunggu ditinjau. Status tetap Dijawab dan pengaduan siap ditutup.</summary>
    public async Task<CrmComplaintDetailResponse> AcceptResponseAsync(
        Guid id,
        Guid responseId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, expectedRowVersion, cancellationToken);
        var response = await LoadPendingResponseAsync(complaint, responseId, cancellationToken);

        response.ReviewOutcome = CrmComplaintResponseReview.Accepted;
        response.ReviewedByUserId = actorUserId;
        response.ReviewedAt = nowUtc;
        response.UpdateDateTime = nowUtc;
        response.UpdateBy = actorUserId;
        Touch(complaint, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.AcceptResponse",
            $"Jawaban unit {response.Id:D} atas pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) diterima; status tetap Dijawab.");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Kembalikan jawaban unit dengan alasan; pengaduan kembali Diteruskan ke unit yang sama dan jawaban lama tetap tersimpan.</summary>
    public async Task<CrmComplaintDetailResponse> ReturnResponseAsync(
        Guid id,
        Guid responseId,
        ReturnCrmComplaintResponseRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);
        var response = await LoadPendingResponseAsync(complaint, responseId, cancellationToken);

        var errors = new ErrorList();
        var reason = ValidateReason(request.Reason, errors);
        errors.ThrowIfAny();

        response.ReviewOutcome = CrmComplaintResponseReview.Returned;
        response.ReturnReason = reason;
        response.ReviewedByUserId = actorUserId;
        response.ReviewedAt = nowUtc;
        response.UpdateDateTime = nowUtc;
        response.UpdateBy = actorUserId;

        complaint.Status = CrmComplaintStatus.Forwarded;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.Returned, CrmServiceComplaintLabels.Status(CrmComplaintStatus.Answered),
            CrmServiceComplaintLabels.Status(CrmComplaintStatus.Forwarded), reason, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.ReturnResponse",
            $"Jawaban unit {response.Id:D} atas pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dikembalikan: status Dijawab → Diteruskan.");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Catat tanggapan awal ke pelapor. Hanya sekali, agar tanda tanggapan awal terlambat tidak bergeser.</summary>
    public async Task<CrmComplaintDetailResponse> RecordInitialResponseAsync(
        Guid id,
        RecordCrmInitialResponseRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        if (complaint.InitialResponseAt is not null)
        {
            throw new CrmConflictException("Tanggapan awal sudah tercatat.");
        }

        var errors = new ErrorList();
        var respondedAt = ValidateEventTime(request.RespondedAt, complaint.ReceivedAt, nowUtc, nameof(request.RespondedAt),
            "Waktu tanggapan awal harus antara waktu pengaduan diterima dan sekarang.", errors);
        var note = Clean(request.Note);
        if (note is null)
        {
            errors.Add("VAL-INPUT", nameof(request.Note), "Tulis cara dan isi tanggapan awal.");
        }
        else if (note.Length > InitialResponseNoteMaxLength)
        {
            errors.Add("VAL-INPUT", nameof(request.Note), $"Tanggapan awal paling panjang {InitialResponseNoteMaxLength} karakter.");
        }

        errors.ThrowIfAny();

        complaint.InitialResponseAt = respondedAt;
        complaint.InitialResponseNote = note;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.InitialResponse, null, FormatWib(respondedAt), null, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.RecordInitialResponse",
            $"Tanggapan awal pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dicatat pada {FormatWib(respondedAt)} WIB" +
            (complaint.InitialResponseDueAt is DateTime due ? $", batas {FormatWib(due)} WIB." : "."));

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>
    /// Catat cara dan waktu penyampaian hasil ke pelapor bernama (<c>INV-CRM-09</c>). Boleh dicatat ulang bila keliru;
    /// nilai lama tersimpan di riwayat. Pelapor anonim memakai keterangan penutupan (<c>CRM-DEC-068</c>).
    /// </summary>
    public async Task<CrmComplaintDetailResponse> RecordResultConveyedAsync(
        Guid id,
        RecordCrmResultConveyedRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        if (complaint.ReporterType == CrmComplaintReporterType.Anonymous)
        {
            throw new CrmConflictException("Pelapor anonim: hasil tidak dapat disampaikan. Isi keterangan penutupan saat menutup pengaduan.");
        }

        var errors = new ErrorList();
        if (!Enum.IsDefined(request.Method))
        {
            errors.Add("VAL-ENUM", nameof(request.Method), "Pilih cara penyampaian hasil.");
        }

        var conveyedAt = ValidateEventTime(request.ConveyedAt, complaint.ReceivedAt, nowUtc, nameof(request.ConveyedAt),
            "Waktu penyampaian hasil harus antara waktu pengaduan diterima dan sekarang.", errors);
        var note = Clean(request.Note);
        if (note is { Length: > ResultConveyedNoteMaxLength })
        {
            errors.Add("VAL-INPUT", nameof(request.Note), $"Keterangan paling panjang {ResultConveyedNoteMaxLength} karakter.");
        }

        errors.ThrowIfAny();

        var previous = complaint.ResultConveyedMethod is CrmResultConveyMethod previousMethod
            ? $"{CrmServiceComplaintLabels.ResultConveyMethod(previousMethod)}, {FormatWib(complaint.ResultConveyedAt)}"
            : null;
        var current = $"{CrmServiceComplaintLabels.ResultConveyMethod(request.Method)}, {FormatWib(conveyedAt)}";

        complaint.ResultConveyedMethod = request.Method;
        complaint.ResultConveyedAt = conveyedAt;
        complaint.ResultConveyedNote = note;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.ResultConveyed, previous, current, null, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.RecordResultConveyed",
            $"Penyampaian hasil pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dicatat: {current} WIB" +
            (previous is null ? "." : $" (sebelumnya {previous})."));

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>
    /// Tutup sebagai Selesai: hanya dari Dijawab dengan jawaban unit Diterima, dan hasil sudah disampaikan ke pelapor bernama
    /// atau keterangan penutupan anonim terisi (<c>VAL-41</c>, <c>CRM-DEC-060</c>, <c>068</c>). Status Selesai bersifat akhir.
    /// </summary>
    public async Task<CrmComplaintDetailResponse> CloseAsync(
        Guid id,
        CloseCrmComplaintRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        if (complaint.Status != CrmComplaintStatus.Answered)
        {
            throw new CrmConflictException(WaitForUnitAnswerMessage);
        }

        var latest = await LatestResponseAsync(complaint.Id, cancellationToken);
        if (latest?.ReviewOutcome != CrmComplaintResponseReview.Accepted)
        {
            throw new CrmConflictException("Terima jawaban unit sebelum menutup pengaduan.");
        }

        string? anonymousNote = null;
        if (complaint.ReporterType == CrmComplaintReporterType.Anonymous)
        {
            anonymousNote = Clean(request.AnonymousClosureNote);
            if (anonymousNote is null || anonymousNote.Length > AnonymousClosureNoteMaxLength)
            {
                var message = anonymousNote is null
                    ? AnonymousClosureNoteMessage
                    : $"Keterangan penutupan paling panjang {AnonymousClosureNoteMaxLength} karakter.";
                throw new CrmValidationException("VAL-41", message,
                    [new CrmFieldError(nameof(request.AnonymousClosureNote), message)]);
            }
        }
        else if (complaint.ResultConveyedAt is null)
        {
            throw new CrmConflictException(ResultNotConveyedMessage);
        }

        complaint.Status = CrmComplaintStatus.Closed;
        complaint.ClosureType = CrmComplaintClosureType.Resolved;
        complaint.ClosedAt = nowUtc;
        complaint.ClosedByUserId = actorUserId;
        complaint.AnonymousClosureNote = anonymousNote;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.Closed, CrmServiceComplaintLabels.Status(CrmComplaintStatus.Answered),
            CrmServiceComplaintLabels.Status(CrmComplaintStatus.Closed), null, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.Close",
            $"Pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) ditutup: status Dijawab → Selesai (Diselesaikan)" +
            (complaint.ClosedAt > complaint.ResolutionDueAt ? ", melewati target selesai." : ", tepat waktu."));

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Tutup sebagai duplikat dari pengaduan lain (<c>G-04</c>, <c>FR-CRM-157</c>) dari Diterima, Diteruskan, atau Dijawab.</summary>
    public async Task<CrmComplaintDetailResponse> CloseAsDuplicateAsync(
        Guid id,
        CloseCrmComplaintAsDuplicateRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        var errors = new ErrorList();
        string? originalNumber = null;
        if (request.DuplicateOfComplaintId == complaint.Id)
        {
            errors.Add("VAL-INPUT", nameof(request.DuplicateOfComplaintId), "Pilih pengaduan induk lain, bukan pengaduan ini sendiri.");
        }
        else
        {
            originalNumber = await _context.CrmServiceComplaints
                .AsNoTracking()
                .Where(x => x.Id == request.DuplicateOfComplaintId && !x.IsDelete)
                .Select(x => x.ComplaintNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (originalNumber is null)
            {
                errors.Add("VAL-INPUT", nameof(request.DuplicateOfComplaintId), "Pengaduan induk tidak ditemukan.");
            }
        }

        var reason = Clean(request.Reason);
        if (reason is { Length: > ReasonMaxLength })
        {
            errors.Add("VAL-INPUT", nameof(request.Reason), $"Keterangan paling panjang {ReasonMaxLength} karakter.");
        }

        errors.ThrowIfAny();

        var previousStatus = complaint.Status;
        complaint.Status = CrmComplaintStatus.Closed;
        complaint.ClosureType = CrmComplaintClosureType.Duplicate;
        complaint.DuplicateOfComplaintId = request.DuplicateOfComplaintId;
        complaint.ClosedAt = nowUtc;
        complaint.ClosedByUserId = actorUserId;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.ClosedAsDuplicate, CrmServiceComplaintLabels.Status(previousStatus),
            $"Duplikat dari {originalNumber}", reason, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.CloseAsDuplicate",
            $"Pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) ditutup sebagai duplikat dari {originalNumber} " +
            $"({request.DuplicateOfComplaintId:D}): status {CrmServiceComplaintLabels.Status(previousStatus)} → Selesai (Duplikat).");

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    // =================================================================
    // Bantuan bersama
    // =================================================================

    private DateTime Now() => _timeProvider.GetUtcNow().UtcDateTime;

    /// <summary>Muat pengaduan untuk diubah: 404 bila tidak ada, <c>VAL-42</c> bila Selesai, <c>VAL-17</c> bila versi berbeda.</summary>
    private async Task<CrmServiceComplaint> LoadForCommandAsync(Guid id, Guid expectedRowVersion, CancellationToken cancellationToken)
    {
        var complaint = await _context.CrmServiceComplaints.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new CrmNotFoundException("Pengaduan tidak ditemukan.");

        if (complaint.Status == CrmComplaintStatus.Closed)
        {
            throw new CrmConflictException(ClosedComplaintMessage);
        }

        if (complaint.RowVersion != expectedRowVersion)
        {
            throw new CrmConflictException(StaleRowVersionMessage);
        }

        return complaint;
    }

    /// <summary>Jawaban unit milik pengaduan ini yang menunggu ditinjau. Hanya jawaban terbaru yang dapat berstatus Menunggu.</summary>
    private async Task<CrmServiceComplaintResponse> LoadPendingResponseAsync(
        CrmServiceComplaint complaint,
        Guid responseId,
        CancellationToken cancellationToken)
    {
        var response = await _context.CrmServiceComplaintResponses
            .FirstOrDefaultAsync(x => x.Id == responseId && x.ComplaintId == complaint.Id && !x.IsDelete, cancellationToken)
            ?? throw new CrmNotFoundException("Jawaban unit tidak ditemukan.");

        if (response.ReviewOutcome != CrmComplaintResponseReview.Pending || complaint.Status != CrmComplaintStatus.Answered)
        {
            throw new CrmConflictException("Jawaban unit ini sudah ditinjau.");
        }

        return response;
    }

    private Task<CrmServiceComplaintResponse?> LatestResponseAsync(Guid complaintId, CancellationToken cancellationToken) =>
        _context.CrmServiceComplaintResponses
            .AsNoTracking()
            .Where(x => x.ComplaintId == complaintId && !x.IsDelete)
            .OrderByDescending(x => x.RespondedAt)
            .ThenByDescending(x => x.CreateDateTime)
            .FirstOrDefaultAsync(cancellationToken);

    private async Task<string> GetActiveDepartmentNameAsync(Guid departmentId, CancellationToken cancellationToken)
    {
        var name = await _context.MstDepartments
            .AsNoTracking()
            .Where(x => x.Id == departmentId && x.IsActive && !x.IsDelete)
            .Select(x => x.DepartmentName)
            .FirstOrDefaultAsync(cancellationToken);

        return name ?? throw new CrmValidationException(
            "VAL-DEPARTMENT",
            "Pilih satu departemen yang aktif.",
            [new CrmFieldError("DepartmentId", "Pilih satu departemen yang aktif.")]);
    }

    private static string? ValidateReason(string? value, ErrorList errors)
    {
        var reason = Clean(value);
        if (reason is null || reason.Length < ReasonMinLength || reason.Length > ReasonMaxLength)
        {
            errors.Add("VAL-44", "Reason", ReasonMessage);
        }

        return reason;
    }

    private static DateTime ValidateEventTime(
        DateTime? value,
        DateTime receivedAt,
        DateTime nowUtc,
        string field,
        string message,
        ErrorList errors)
    {
        if (value is null)
        {
            return nowUtc;
        }

        var at = CrmTime.ToUtc(value.Value);
        if (at < receivedAt || at > nowUtc + FutureTolerance)
        {
            errors.Add("VAL-INPUT", field, message);
        }

        return at > nowUtc ? nowUtc : at;
    }

    private static void Touch(CrmServiceComplaint complaint, Guid actorUserId, DateTime nowUtc)
    {
        complaint.RowVersion = Guid.NewGuid();
        complaint.UpdateDateTime = nowUtc;
        complaint.UpdateBy = actorUserId;
    }

    private void AddEvent(
        CrmServiceComplaint complaint,
        CrmComplaintEventType type,
        string? fromValue,
        string? toValue,
        string? reason,
        Guid actorUserId,
        DateTime nowUtc,
        string? previousContent = null) =>
        _context.CrmServiceComplaintEvents.Add(new CrmServiceComplaintEvent
        {
            ComplaintId = complaint.Id,
            EventType = type,
            FromValue = Truncate(fromValue),
            ToValue = Truncate(toValue),
            Reason = reason,
            PreviousContent = previousContent,
            ActorUserId = actorUserId,
            OccurredAt = nowUtc,
            CreateDateTime = nowUtc,
            CreateBy = actorUserId
        });

    /// <summary>Simpan perintah; tabrakan token <c>RowVersion</c> di basis data = <c>VAL-17</c> (<c>AT-131</c>).</summary>
    private async Task SaveCommandAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new CrmConflictException(StaleRowVersionMessage, exception);
        }
    }

    /// <summary>Audit perintah: nomor, id, dan status dari-ke saja. Uraian, alasan, catatan, dan identitas pelapor tidak ditulis.</summary>
    private Task AuditCommandAsync(string action, string message) =>
        _loggerService.AuditAsync(LogCategory, action, message);

    private static string FormatWib(DateTime? utc) =>
        utc is DateTime value
            ? CrmTime.ToUtc(value).Add(CrmTime.WibOffset).ToString("d MMM yyyy HH.mm", Indonesian)
            : "-";

    private static string? Truncate(string? value) =>
        value is { Length: > EventValueMaxLength } ? string.Concat(value.AsSpan(0, EventValueMaxLength - 1), "…") : value;
}
