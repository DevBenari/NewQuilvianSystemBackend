using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>Label bahasa Indonesia untuk nilai enum pengaduan (kamus data <c>CrmServiceComplaint</c>).</summary>
public static class CrmServiceComplaintLabels
{
    public const string AnonymousReporter = "Anonim";

    public static string Status(CrmComplaintStatus value) => value switch
    {
        CrmComplaintStatus.Received => "Diterima",
        CrmComplaintStatus.Forwarded => "Diteruskan",
        CrmComplaintStatus.Answered => "Dijawab",
        CrmComplaintStatus.Closed => "Selesai",
        _ => value.ToString()
    };

    /// <summary>Nama bawaan bila baris target tingkat tidak ada.</summary>
    public static string Level(CrmComplaintLevel value) => value switch
    {
        CrmComplaintLevel.Green => "Hijau",
        CrmComplaintLevel.Yellow => "Kuning",
        CrmComplaintLevel.Red => "Merah",
        _ => value.ToString()
    };

    public static string ReporterType(CrmComplaintReporterType value) => value switch
    {
        CrmComplaintReporterType.Patient => "Pasien",
        CrmComplaintReporterType.FamilyOrVisitor => "Keluarga/pengunjung",
        CrmComplaintReporterType.Anonymous => AnonymousReporter,
        _ => value.ToString()
    };

    public static string IntakeChannel(CrmComplaintIntakeChannel value) => value switch
    {
        CrmComplaintIntakeChannel.Direct => "Langsung",
        CrmComplaintIntakeChannel.Phone => "Telepon",
        CrmComplaintIntakeChannel.WhatsApp => "WhatsApp",
        CrmComplaintIntakeChannel.Email => "Email",
        CrmComplaintIntakeChannel.SuggestionBox => "Kotak saran",
        CrmComplaintIntakeChannel.SocialMedia => "Media sosial",
        CrmComplaintIntakeChannel.Website => "Website",
        _ => value.ToString()
    };

    public static string ResultConveyMethod(CrmResultConveyMethod value) => value switch
    {
        CrmResultConveyMethod.Phone => "Telepon",
        CrmResultConveyMethod.WhatsApp => "WhatsApp",
        CrmResultConveyMethod.Email => "Email",
        CrmResultConveyMethod.Letter => "Surat",
        CrmResultConveyMethod.InPerson => "Tatap muka",
        _ => value.ToString()
    };

    public static string LateFilter(CrmComplaintLateFilter value) => value switch
    {
        CrmComplaintLateFilter.InitialResponse => "Tanggapan awal terlambat",
        CrmComplaintLateFilter.Resolution => "Penyelesaian terlambat",
        CrmComplaintLateFilter.Any => "Terlambat (salah satu)",
        _ => value.ToString()
    };

    public static string Event(CrmComplaintEventType value) => value switch
    {
        CrmComplaintEventType.Received => "Diterima",
        CrmComplaintEventType.LevelChanged => "Tingkat diubah",
        CrmComplaintEventType.Forwarded => "Diteruskan",
        CrmComplaintEventType.DepartmentReassigned => "Unit dialihkan",
        CrmComplaintEventType.Answered => "Dijawab unit",
        CrmComplaintEventType.Returned => "Jawaban dikembalikan",
        CrmComplaintEventType.IncidentFlagged => "Diduga IKP dipasang",
        CrmComplaintEventType.IncidentUnflagged => "Diduga IKP dilepas",
        CrmComplaintEventType.IncidentReportReferenceRecorded => "Rujukan IKP dicatat",
        CrmComplaintEventType.InitialResponse => "Tanggapan awal",
        CrmComplaintEventType.ResultConveyed => "Hasil disampaikan",
        CrmComplaintEventType.Closed => "Selesai",
        CrmComplaintEventType.ClosedAsDuplicate => "Selesai sebagai duplikat",
        CrmComplaintEventType.ContentCorrected => "Isi dikoreksi",
        CrmComplaintEventType.OverdueNotified => "Pemberitahuan terlambat",
        CrmComplaintEventType.EscalationNotified => "Pemberitahuan eskalasi",
        CrmComplaintEventType.IncidentNotified => "Pemberitahuan IKP",
        CrmComplaintEventType.IncidentRecipientMissingWarning => "Belum ada penerima IKP",
        _ => value.ToString()
    };

    public static string Target(int value, CrmTargetUnit unit) =>
        unit == CrmTargetUnit.Hours ? $"{value} jam" : $"{value} hari kerja";

    public static List<CrmEnumOptionResponse<TEnum>> Options<TEnum>(Func<TEnum, string> label)
        where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(x => new CrmEnumOptionResponse<TEnum> { Value = x, Label = label(x) }).ToList();
}
