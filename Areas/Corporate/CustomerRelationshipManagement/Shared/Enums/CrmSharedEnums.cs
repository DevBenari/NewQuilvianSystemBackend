namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;

/// <summary>Jenis subjek yang dihubungi CRM.</summary>
public enum CrmSubjectType
{
    Patient = 1,
    Lead = 2
}

/// <summary>Saluran kontak pilihan subjek.</summary>
public enum CrmContactChannel
{
    WhatsApp = 1,
    Sms = 2,
    Email = 3,
    Phone = 4
}

/// <summary>
/// Alasan subjek tidak boleh dihubungi, dikembalikan <c>CrmContactEligibilityService</c>
/// (<c>02-backend-architecture.md</c> 24.6) dan disimpan sebagai alasan batal undangan survei.
/// </summary>
public enum CrmContactBlockReason
{
    Deceased = 1,
    DoNotContact = 2,
    Anonymized = 3,
    NoContactAddress = 4,
    NoPromotionConsent = 5,

    /// <summary>Pasien tidak ditemukan, dihapus, nonaktif, atau sudah digabung ke rekam medis lain.</summary>
    SubjectUnavailable = 6
}

/// <summary>Aggregate pemilik baris <c>CrmStatusHistory</c>.</summary>
public enum CrmStatusHistoryAggregate
{
    Lead = 1,
    FollowUpTask = 2,
    Campaign = 3,
    DataErasureRequest = 4,
    SurveyQuestionnaire = 5
}

/// <summary>Sumber percobaan kirim email CRM.</summary>
public enum CrmEmailSourceType
{
    SurveyInvitation = 1,
    CampaignRecipient = 2
}

/// <summary>Hasil satu percobaan kirim email.</summary>
public enum CrmEmailAttemptOutcome
{
    Sent = 1,
    Failed = 2,
    EmailDisabled = 3
}

/// <summary>
/// Jenis pesan yang dinilai <c>CrmContactEligibilityService</c> (<c>DC-21</c>). Tidak disimpan ke tabel.
/// Pesan layanan (survei, pengingat) tidak butuh persetujuan promosi; pesan promosi (kampanye) butuh.
/// </summary>
public enum CrmMessageKind
{
    Service = 1,
    Promotion = 2
}
