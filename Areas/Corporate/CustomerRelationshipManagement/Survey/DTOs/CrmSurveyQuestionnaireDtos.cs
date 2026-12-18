using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;

// =====================================================================
// Permintaan
// =====================================================================

/// <summary>Saringan daftar versi kuesioner (kontrak <c>v4</c> grup Survey Questionnaire).</summary>
public sealed class CrmQuestionnaireListQuery
{
    public CrmArrivalType? ArrivalType { get; set; }

    public CrmQuestionnaireStatus? Status { get; set; }
}

/// <summary>
/// Buat versi Draf baru (<c>INV-CRM-26</c>). Versi baru suatu kode = versi tertinggi kode itu + 1; kode baru mulai dari versi 1.
/// Bila <see cref="CopyFromQuestionnaireId"/> diisi, isian yang dikosongkan diambil dari versi sumber.
/// </summary>
public sealed class CreateCrmQuestionnaireRequest
{
    /// <summary>Versi yang disalin (status apa pun). Kosong = mulai dari awal.</summary>
    public Guid? CopyFromQuestionnaireId { get; set; }

    /// <summary>1–30 huruf besar, angka, garis bawah, atau tanda hubung, mis. <c>IKM-RJ</c>. Satu kode hanya untuk satu jenis kedatangan. Kosong saat menyalin = kode sumber.</summary>
    public string? QuestionnaireCode { get; set; }

    /// <summary>1–150 karakter. Kosong saat menyalin = nama sumber.</summary>
    public string? QuestionnaireName { get; set; }

    /// <summary>Kosong saat menyalin = jenis kedatangan sumber.</summary>
    public CrmArrivalType? ArrivalType { get; set; }

    /// <summary>Urutan daftar = nomor pertanyaan. Kosong saat menyalin = pertanyaan sumber; kosong tanpa sumber = Draf tanpa pertanyaan.</summary>
    public List<CrmQuestionnaireQuestionRequest>? Questions { get; set; }
}

/// <summary>Ubah versi Draf. <see cref="Questions"/> menggantikan seluruh pertanyaan (urutan daftar = nomor pertanyaan); kosong (null) = pertanyaan tidak diubah, daftar kosong = semua pertanyaan dihapus.</summary>
public sealed class UpdateCrmQuestionnaireRequest
{
    public string? QuestionnaireName { get; set; }

    public List<CrmQuestionnaireQuestionRequest>? Questions { get; set; }

    /// <summary><c>RowVersion</c> dari detail yang terakhir dibaca. Berbeda → 409 (<c>VAL-17</c>).</summary>
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Satu pertanyaan kuesioner.</summary>
public sealed class CrmQuestionnaireQuestionRequest
{
    /// <summary>1–20 huruf besar, angka, garis bawah, atau tanda hubung; unik dalam satu versi. Contoh <c>U1</c>–<c>U9</c>, <c>NPS</c>, <c>KOMENTAR</c>.</summary>
    public string? QuestionCode { get; set; }

    /// <summary>1–500 karakter.</summary>
    public string? QuestionText { get; set; }

    public CrmSurveyAnswerType AnswerType { get; set; }

    /// <summary>Nomor unsur IKM 1–9, hanya untuk skala 1–4. Kosong = pertanyaan skala yang tidak dihitung dalam IKM.</summary>
    public int? IkmElementNumber { get; set; }

    public bool IsRequired { get; set; }
}

// =====================================================================
// Respons
// =====================================================================

/// <summary>Satu versi kuesioner di daftar.</summary>
public class CrmQuestionnaireListItemResponse
{
    public Guid Id { get; set; }

    public string QuestionnaireCode { get; set; } = string.Empty;

    public int VersionNumber { get; set; }

    public string QuestionnaireName { get; set; } = string.Empty;

    public CrmArrivalType ArrivalType { get; set; }

    public string ArrivalTypeName { get; set; } = string.Empty;

    public CrmQuestionnaireStatus Status { get; set; }

    public string StatusName { get; set; } = string.Empty;

    public int QuestionCount { get; set; }

    /// <summary>Jumlah jawaban survei yang memakai versi ini.</summary>
    public int ResponseCount { get; set; }

    /// <summary>Draf tanpa jawaban. Selain itu tampil baca-saja (<c>VAL-48</c>).</summary>
    public bool IsEditable { get; set; }

    public DateTime? ActivatedAt { get; set; }

    public DateTime CreateDateTime { get; set; }

    public DateTime? UpdateDateTime { get; set; }

    public Guid RowVersion { get; set; }
}

/// <summary>Detail satu versi beserta pertanyaannya.</summary>
public sealed class CrmQuestionnaireDetailResponse : CrmQuestionnaireListItemResponse
{
    public Guid? ActivatedByUserId { get; set; }

    public List<CrmQuestionnaireQuestionResponse> Questions { get; set; } = [];
}

public sealed class CrmQuestionnaireQuestionResponse
{
    public Guid Id { get; set; }

    public int QuestionNumber { get; set; }

    public string QuestionCode { get; set; } = string.Empty;

    public string QuestionText { get; set; } = string.Empty;

    public CrmSurveyAnswerType AnswerType { get; set; }

    public string AnswerTypeName { get; set; } = string.Empty;

    public int? IkmElementNumber { get; set; }

    public bool IsRequired { get; set; }
}
