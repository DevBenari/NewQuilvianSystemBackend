namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Options;

/// <summary>
/// Konfigurasi <c>CustomerRelationshipManagement:Survey</c> (<c>BE-CRM-121</c>).
/// </summary>
public sealed class CrmSurveyOptions
{
    public const string SectionName = "CustomerRelationshipManagement:Survey";

    /// <summary>
    /// Alamat halaman survei publik di frontend; token ditambahkan di belakangnya (<c>{PublicSurveyBaseUrl}/{token}</c>).
    /// Kosong = email undangan tidak dikirim (undangan tetap Menunggu dan tetap dapat diisi lewat tablet), sehingga
    /// lingkungan yang belum punya halaman survei tidak mengirim tautan mati ke pasien.
    /// </summary>
    public string PublicSurveyBaseUrl { get; set; } = string.Empty;

    /// <summary>Paling banyak email undangan per putaran scheduler, 1–500 (bawaan 50).</summary>
    public int MaxEmailsPerRound { get; set; } = 50;

    public string? ResolvePublicSurveyBaseUrl()
    {
        var value = PublicSurveyBaseUrl?.Trim().TrimEnd('/');
        return string.IsNullOrEmpty(value) ? null : value;
    }

    public int ResolveMaxEmailsPerRound() => Math.Clamp(MaxEmailsPerRound, 1, 500);
}
