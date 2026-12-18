using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;

// =====================================================================
// Kotak masuk unit (BE-CRM-112, kontrak v4 grup Service Complaint Unit Inbox, CRM-DEC-060, DSN-CRM-07).
// Unit tidak menerima identitas maupun kontak pelapor, riwayat koordinasi CRM, atau jawaban departemen lain.
// =====================================================================

/// <summary>Kirim jawaban unit (<c>VAL-65</c>): penyebab, tindakan, dan penyelesaian masing-masing 10–2000 karakter.</summary>
public sealed class SubmitCrmUnitResponseRequest : CrmComplaintCommandRequest
{
    /// <summary>Penyebab keluhan menurut unit, 10–2000 karakter.</summary>
    public string? Cause { get; set; }

    /// <summary>Tindakan yang sudah dilakukan unit, 10–2000 karakter.</summary>
    public string? ActionTaken { get; set; }

    /// <summary>Penyelesaian yang dapat disampaikan CRM ke pelapor, 10–2000 karakter.</summary>
    public string? Resolution { get; set; }
}

/// <summary>Filter kotak masuk unit.</summary>
public sealed class CrmUnitComplaintListQuery
{
    /// <summary>Hanya Diteruskan, Dijawab, atau Selesai yang pernah tampil di kotak masuk; status lain menghasilkan daftar kosong.</summary>
    public List<CrmComplaintStatus>? Status { get; set; }

    public List<CrmComplaintLevel>? Level { get; set; }

    public int PageNumber { get; set; } = 1;

    /// <summary>1–100, bawaan 25.</summary>
    public int PageSize { get; set; } = 25;
}

/// <summary>Satu pengaduan di kotak masuk unit. Tanpa identitas pelapor.</summary>
public sealed class CrmUnitComplaintListItemResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CrmComplaintLevel Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public string LevelColorHex { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public Guid DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime ResolutionDueAt { get; set; }

    /// <summary>Dihitung saat diminta: belum Selesai dan lewat target, atau Selesai sesudah target.</summary>
    public bool IsResolutionLate { get; set; }

    /// <summary>Hasil tinjauan CRM atas jawaban terakhir departemen ini; kosong bila belum pernah menjawab.</summary>
    public CrmComplaintResponseReview? LatestAnswerReview { get; set; }

    /// <summary>Pengaduan Diteruskan dan menunggu jawaban (pertama kali atau sesudah dikembalikan).</summary>
    public bool IsAwaitingAnswer { get; set; }

    public Guid RowVersion { get; set; }
}

/// <summary>Satu jawaban departemen ini beserta hasil tinjauan CRM.</summary>
public sealed class CrmUnitComplaintAnswerResponse
{
    public Guid Id { get; set; }
    public string Cause { get; set; } = string.Empty;
    public string ActionTaken { get; set; } = string.Empty;
    public string Resolution { get; set; } = string.Empty;
    public string? RespondedByName { get; set; }
    public DateTime RespondedAt { get; set; }
    public CrmComplaintResponseReview ReviewOutcome { get; set; }

    /// <summary>Alasan CRM mengembalikan jawaban.</summary>
    public string? ReturnReason { get; set; }

    public DateTime? ReviewedAt { get; set; }
}

/// <summary>
/// Detail pengaduan untuk unit: isi pengaduan, tingkat, target, jawaban sebelumnya, dan alasan pengembalian.
/// <b>Tanpa</b> identitas maupun kontak pelapor (<c>CRM-DEC-060</c>, <c>AT-75</c>).
/// </summary>
public sealed class CrmUnitComplaintDetailResponse
{
    public Guid Id { get; set; }
    public string ComplaintNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
    public CrmComplaintReporterType ReporterType { get; set; }
    public DateTime? IncidentAt { get; set; }
    public string? IncidentLocation { get; set; }

    /// <summary>Kata-kata pelapor (<c>CRM-DEC-056</c>).</summary>
    public string Description { get; set; } = string.Empty;

    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CrmComplaintLevel Level { get; set; }
    public string LevelName { get; set; } = string.Empty;
    public string LevelColorHex { get; set; } = string.Empty;
    public CrmComplaintStatus Status { get; set; }
    public Guid DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public DateTime ResolutionDueAt { get; set; }
    public bool IsResolutionLate { get; set; }
    public DateTime? ClosedAt { get; set; }

    /// <summary>Pengaduan Diteruskan dan pengguna memegang <c>CrmServiceComplaintUnit : Respond</c> di departemen ini.</summary>
    public bool CanRespond { get; set; }

    /// <summary>Jawaban departemen penanggung jawab saat ini, urut waktu menjawab.</summary>
    public List<CrmUnitComplaintAnswerResponse> Answers { get; set; } = [];

    public Guid RowVersion { get; set; }
}
