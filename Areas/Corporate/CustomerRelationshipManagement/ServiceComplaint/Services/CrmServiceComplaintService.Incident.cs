using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>Diduga IKP dan nomor laporan IKP (<c>BE-CRM-113</c>, <c>CRM-DEC-061</c>, <c>074</c>).</summary>
public sealed partial class CrmServiceComplaintService
{
    public const int IncidentReportReferenceMaxLength = 100;

    /// <summary>
    /// Pasang atau lepas Diduga IKP dengan alasan (<c>VAL-44</c>). Memasang memaksa Merah dan menghitung ulang target
    /// selesai dari <c>ReceivedAt</c> (<c>INV-CRM-07</c>, <c>08</c>); melepas tidak menurunkan tingkat. Pemberitahuan ke
    /// penerima IKP dan eskalasi Merah dikirim sesudah commit.
    /// </summary>
    public async Task<CrmComplaintDetailResponse> SetSuspectedIncidentAsync(
        Guid id,
        SetCrmSuspectedIncidentRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        var errors = new ErrorList();
        var reason = ValidateReason(request.Reason, errors);
        errors.ThrowIfAny();

        if (request.IsSuspectedIncident == complaint.IsSuspectedIncident)
        {
            var message = complaint.IsSuspectedIncident
                ? "Pengaduan ini sudah bertanda Diduga IKP."
                : "Pengaduan ini tidak bertanda Diduga IKP.";
            throw new CrmValidationException("VAL-NOCHANGE", message, [new CrmFieldError(nameof(request.IsSuspectedIncident), message)]);
        }

        var previousLevel = complaint.Level;
        var previousDueAt = complaint.ResolutionDueAt;
        if (request.IsSuspectedIncident)
        {
            if (complaint.Level != CrmComplaintLevel.Red)
            {
                var targets = await CalculateTargetsAsync(complaint.ReceivedAt, CrmComplaintLevel.Red, complaint.ReporterType, cancellationToken);
                complaint.Level = CrmComplaintLevel.Red;
                complaint.ResolutionDueAt = targets.ResolutionDueAt;
            }

            complaint.IsSuspectedIncident = true;
            AddEvent(complaint, CrmComplaintEventType.IncidentFlagged, CrmServiceComplaintLabels.Level(previousLevel),
                CrmServiceComplaintLabels.Level(CrmComplaintLevel.Red), reason, actorUserId, nowUtc);
        }
        else
        {
            complaint.IsSuspectedIncident = false;
            complaint.IncidentRecipientMissing = false;
            AddEvent(complaint, CrmComplaintEventType.IncidentUnflagged, null, null, reason, actorUserId, nowUtc);
        }

        Touch(complaint, actorUserId, nowUtc);
        await SaveCommandAsync(cancellationToken);

        // Tanpa alasan: alasan bisa memuat isi klinis atau identitas.
        await AuditCommandAsync(
            "ServiceComplaint.SetSuspectedIncident",
            request.IsSuspectedIncident
                ? $"Diduga IKP dipasang pada pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}); tingkat " +
                  $"{CrmServiceComplaintLabels.Level(previousLevel)} → {CrmServiceComplaintLabels.Level(complaint.Level)}" +
                  (previousDueAt != complaint.ResolutionDueAt
                      ? $", target selesai {FormatWib(previousDueAt)} → {FormatWib(complaint.ResolutionDueAt)} WIB."
                      : ".")
                : $"Diduga IKP dilepas dari pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}); tingkat tetap " +
                  $"{CrmServiceComplaintLabels.Level(complaint.Level)}.");

        if (request.IsSuspectedIncident)
        {
            await _alertService.NotifyAfterCommitAsync(complaint.Id, Now(), cancellationToken);
        }

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>Catat atau ganti nomor laporan IKP dari Tim Mutu. Nomor lama tercatat di riwayat.</summary>
    public async Task<CrmComplaintDetailResponse> RecordIncidentReferenceAsync(
        Guid id,
        RecordCrmIncidentReferenceRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var nowUtc = Now();
        var complaint = await LoadForCommandAsync(id, request.ExpectedRowVersion, cancellationToken);

        var reference = Clean(request.IncidentReportReference);
        if (reference is null || reference.Length > IncidentReportReferenceMaxLength)
        {
            var message = $"Isi nomor laporan IKP, paling panjang {IncidentReportReferenceMaxLength} karakter.";
            throw new CrmValidationException("VAL-INPUT", message, [new CrmFieldError(nameof(request.IncidentReportReference), message)]);
        }

        if (string.Equals(reference, complaint.IncidentReportReference, StringComparison.Ordinal))
        {
            const string message = "Nomor laporan IKP sama dengan yang sudah tercatat.";
            throw new CrmValidationException("VAL-NOCHANGE", message, [new CrmFieldError(nameof(request.IncidentReportReference), message)]);
        }

        var previous = complaint.IncidentReportReference;
        complaint.IncidentReportReference = reference;
        Touch(complaint, actorUserId, nowUtc);
        AddEvent(complaint, CrmComplaintEventType.IncidentReportReferenceRecorded, previous, reference, null, actorUserId, nowUtc);

        await SaveCommandAsync(cancellationToken);
        await AuditCommandAsync(
            "ServiceComplaint.RecordIncidentReference",
            $"Nomor laporan IKP pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) " +
            (previous is null ? "dicatat." : "diganti."));

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }
}
