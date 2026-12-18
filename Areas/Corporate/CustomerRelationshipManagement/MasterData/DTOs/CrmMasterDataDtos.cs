using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.DTOs;

/// <summary>Satu kategori pengaduan (<c>G-06</c>).</summary>
public sealed class CrmComplaintCategoryResponse
{
    public Guid Id { get; set; }

    /// <summary>Kode huruf besar, contoh <c>PLY</c>. Tidak dapat diubah sesudah dibuat.</summary>
    public string CategoryCode { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Kategori nonaktif tidak bisa dipilih untuk pengaduan baru, tetapi tetap tampil di pengaduan lama.</summary>
    public bool IsActive { get; set; }
}

/// <summary>Tambah atau ubah kategori pengaduan.</summary>
public sealed class UpsertCrmComplaintCategoryRequest
{
    /// <summary>
    /// Wajib saat menambah: 1–20 huruf besar, angka, garis bawah, atau tanda hubung. Saat mengubah boleh
    /// dikosongkan; bila diisi wajib sama dengan kode lama.
    /// </summary>
    public string? CategoryCode { get; set; }

    /// <summary>Wajib, paling panjang 100 karakter.</summary>
    public string? CategoryName { get; set; }

    /// <summary>Paling panjang 300 karakter.</summary>
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>Target selesai dan warna satu tingkat pengaduan (<c>CRM-DEC-059</c>).</summary>
public sealed class CrmComplaintLevelTargetResponse
{
    public Guid Id { get; set; }

    /// <summary><c>1</c> Hijau, <c>2</c> Kuning, <c>3</c> Merah.</summary>
    public CrmComplaintLevel Level { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Warna <c>#RRGGBB</c>.</summary>
    public string ColorHex { get; set; } = string.Empty;

    public int ResolutionTargetValue { get; set; }

    /// <summary><c>1</c> Jam, <c>2</c> Hari kerja.</summary>
    public CrmTargetUnit ResolutionTargetUnit { get; set; }

    public bool EscalateToManagement { get; set; }

    public Guid RowVersion { get; set; }
}

/// <summary>
/// Ubah target satu tingkat. Berlaku untuk pengaduan yang diterima sesudah perubahan; target pengaduan
/// yang sudah ada tidak dihitung ulang.
/// </summary>
public sealed class UpdateCrmComplaintLevelTargetRequest
{
    /// <summary>Wajib, paling panjang 30 karakter, contoh "Kuning (sedang)".</summary>
    public string? DisplayName { get; set; }

    /// <summary>Wajib, format <c>#RRGGBB</c>.</summary>
    public string? ColorHex { get; set; }

    /// <summary>Jam: 1–8760. Hari kerja: 1–260.</summary>
    public int ResolutionTargetValue { get; set; }

    public CrmTargetUnit ResolutionTargetUnit { get; set; }

    public bool EscalateToManagement { get; set; }

    /// <summary><c>RowVersion</c> yang terakhir dibaca. Berbeda → 409 (<c>VAL-17</c>).</summary>
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Pengaturan CRM beserta peringatan data (<c>G-05</c>, <c>DSN-CRM-17</c>).</summary>
public sealed class CrmSettingResponse
{
    /// <summary><c>false</c> bila baris pengaturan belum ada; nilai yang tampil adalah nilai bawaan.</summary>
    public bool IsSaved { get; set; }

    public int InitialResponseHours { get; set; }

    public int ComplaintDueSoonHours { get; set; }

    public int SurveyLinkValidityDays { get; set; }

    public int SurveySendDelayMinutes { get; set; }

    /// <summary>Jam mulai jendela kirim survei, WIB.</summary>
    public TimeOnly SurveySendWindowStart { get; set; }

    /// <summary>Jam akhir jendela kirim survei, WIB.</summary>
    public TimeOnly SurveySendWindowEnd { get; set; }

    public int LowNpsMax { get; set; }

    public int LowIkmItemMax { get; set; }

    public int MembershipExpiryReminderDays { get; set; }

    public int LeadUncontactedDays { get; set; }

    public int PostDischargeCallDay { get; set; }

    public int CampaignEmailBatchSize { get; set; }

    /// <summary>Kosong = kalender kerja bawaan (<c>IsDefault</c>).</summary>
    public Guid? WorkCalendarId { get; set; }

    public string? WorkCalendarName { get; set; }

    /// <summary>Kata yang ditolak di label dan kriteria segmen, dipisah koma (<c>VAL-58</c>).</summary>
    public string? ClinicalKeywordBlocklist { get; set; }

    /// <summary>Kosong bila <see cref="IsSaved"/> <c>false</c>.</summary>
    public Guid? RowVersion { get; set; }

    public List<CrmDataWarningResponse> Warnings { get; set; } = [];
}

/// <summary>Satu peringatan data di halaman pengaturan.</summary>
public sealed class CrmDataWarningResponse
{
    /// <summary>
    /// <c>DEFAULT_CALENDAR_MISSING</c>, <c>CONFIGURED_CALENDAR_INACTIVE</c>,
    /// <c>SERVICE_UNIT_WITHOUT_DEPARTMENT</c>, atau <c>EMAIL_DISABLED</c>.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    /// <summary>Jumlah data yang bermasalah, bila relevan.</summary>
    public int? Count { get; set; }
}

/// <summary>Ubah pengaturan CRM. Rentang nilai mengikuti kamus data <c>MstCrmSetting</c> (<c>VAL-64</c>).</summary>
public sealed class UpdateCrmSettingRequest
{
    /// <summary>1–168 jam.</summary>
    public int InitialResponseHours { get; set; }

    /// <summary>1–72 jam.</summary>
    public int ComplaintDueSoonHours { get; set; }

    /// <summary>1–30 hari.</summary>
    public int SurveyLinkValidityDays { get; set; }

    /// <summary>0–1440 menit.</summary>
    public int SurveySendDelayMinutes { get; set; }

    /// <summary>WIB, sebelum jam akhir.</summary>
    public TimeOnly SurveySendWindowStart { get; set; }

    /// <summary>WIB, sesudah jam mulai.</summary>
    public TimeOnly SurveySendWindowEnd { get; set; }

    /// <summary>0–10.</summary>
    public int LowNpsMax { get; set; }

    /// <summary>1–4.</summary>
    public int LowIkmItemMax { get; set; }

    /// <summary>1–90 hari.</summary>
    public int MembershipExpiryReminderDays { get; set; }

    /// <summary>1–30 hari.</summary>
    public int LeadUncontactedDays { get; set; }

    /// <summary>1–30 hari.</summary>
    public int PostDischargeCallDay { get; set; }

    /// <summary>1–500.</summary>
    public int CampaignEmailBatchSize { get; set; }

    /// <summary>Kalender kerja aktif, atau kosong untuk kalender bawaan.</summary>
    public Guid? WorkCalendarId { get; set; }

    /// <summary>Dipisah koma, paling panjang 1000 karakter sesudah dirapikan.</summary>
    public string? ClinicalKeywordBlocklist { get; set; }

    /// <summary>Wajib bila pengaturan sudah tersimpan. Berbeda → 409 (<c>VAL-17</c>).</summary>
    public Guid? ExpectedRowVersion { get; set; }
}
