using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;

// =====================================================================
// Permintaan
// =====================================================================

/// <summary>
/// Jawaban survei (kontrak <c>v4</c> <c>SubmitCrmSurveyRequest</c>). Semua pertanyaan wajib harus terisi (<c>VAL-46</c>);
/// skala 1–4, NPS 0–10, teks paling banyak 2000 karakter (<c>VAL-47</c>).
/// </summary>
public sealed class SubmitCrmSurveyRequest
{
    /// <summary>Satu butir per pertanyaan. Pertanyaan yang tidak wajib boleh dilewati.</summary>
    public List<CrmSurveyAnswerRequest>? Answers { get; set; }
}

/// <summary>Jawaban satu pertanyaan. Isi hanya nilai yang sesuai jenis pertanyaannya.</summary>
public sealed class CrmSurveyAnswerRequest
{
    public Guid QuestionId { get; set; }

    /// <summary>Untuk pertanyaan skala: 1–4.</summary>
    public int? LikertValue { get; set; }

    /// <summary>Untuk pertanyaan NPS: 0–10.</summary>
    public int? NpsValue { get; set; }

    /// <summary>Untuk isian bebas: paling banyak 2000 karakter. Spasi di awal dan akhir dibuang; isian kosong dianggap tidak dijawab.</summary>
    public string? TextValue { get; set; }
}

// =====================================================================
// Respons
// =====================================================================

/// <summary>
/// Formulir survei untuk satu kedatangan (<c>J14</c>). <b>Tanpa nama pasien</b> maupun identitas lain: hanya nama rumah sakit,
/// unit, tanggal kedatangan, dan pertanyaan versi kuesioner saat undangan dibuat.
/// </summary>
public sealed class CrmSurveyFormResponse
{
    /// <summary>Nama situs rumah sakit utama di master HR; kosong bila situs utama belum ditetapkan.</summary>
    public string? HospitalName { get; set; }

    public string ServiceUnitName { get; set; } = string.Empty;

    public CrmArrivalType ArrivalType { get; set; }

    public string ArrivalTypeLabel { get; set; } = string.Empty;

    /// <summary>Tanggal kedatangan menurut kalender WIB.</summary>
    public DateOnly ArrivalDate { get; set; }

    /// <summary>Batas berlaku tautan (UTC).</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Urut menurut nomor pertanyaan.</summary>
    public List<CrmSurveyFormQuestionResponse> Questions { get; set; } = new();
}

/// <summary>Satu pertanyaan formulir.</summary>
public sealed class CrmSurveyFormQuestionResponse
{
    public Guid QuestionId { get; set; }

    public int QuestionNumber { get; set; }

    public string QuestionText { get; set; } = string.Empty;

    public CrmSurveyAnswerType AnswerType { get; set; }

    public string AnswerTypeLabel { get; set; } = string.Empty;

    /// <summary>Bertanda bintang di formulir.</summary>
    public bool IsRequired { get; set; }

    /// <summary>Nilai terkecil: 1 untuk skala, 0 untuk NPS; kosong untuk isian bebas.</summary>
    public int? MinValue { get; set; }

    /// <summary>Nilai terbesar: 4 untuk skala, 10 untuk NPS; kosong untuk isian bebas.</summary>
    public int? MaxValue { get; set; }

    /// <summary>Panjang teks terbesar (2000) untuk isian bebas; kosong untuk pertanyaan lain.</summary>
    public int? MaxLength { get; set; }
}

/// <summary>Tanda terima jawaban. Tidak memuat skor maupun isi jawaban.</summary>
public sealed class CrmSurveySubmittedResponse
{
    public DateTime SubmittedAt { get; set; }

    public string Message { get; set; } = string.Empty;
}
