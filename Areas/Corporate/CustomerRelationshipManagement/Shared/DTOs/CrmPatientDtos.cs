namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;

/// <summary>
/// Ringkasan identitas pasien untuk layar CRM (<c>J15</c>, <c>INT-18</c>). Tanpa isi klinis maupun
/// tagihan (<c>CRM-DEC-056</c>, <c>AT-75</c>). NIK dan nomor kontak dikirim tersamar.
/// </summary>
public sealed class CrmPatientSummaryResponse
{
    public Guid PatientId { get; set; }

    /// <summary>Nomor rekam medis.</summary>
    public string MedicalRecordNumber { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateTime? BirthDate { get; set; }

    /// <summary>Pasien sudah meninggal. CRM tidak menghubungi keluarganya (<c>CRM-DEC-072</c>).</summary>
    public bool IsDeceased { get; set; }

    /// <summary>NIK tersamar, contoh <c>3174********0001</c>.</summary>
    public string? IdentityNumberMasked { get; set; }

    /// <summary>Nomor telepon tersamar, contoh <c>0812*****789</c>.</summary>
    public string? PhoneNumberMasked { get; set; }

    /// <summary>Nomor WhatsApp tersamar.</summary>
    public string? WhatsAppNumberMasked { get; set; }

    /// <summary>Pasien punya alamat email (alamatnya sendiri tidak dikirim).</summary>
    public bool HasEmail { get; set; }
}

/// <summary>Kueri pencarian pasien CRM: No. RM, NIK, telepon, nomor WA, atau nama.</summary>
public sealed class CrmPatientSearchQuery
{
    /// <summary>Kata kunci, minimal 3 karakter.</summary>
    public string? Keyword { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 25;
}
