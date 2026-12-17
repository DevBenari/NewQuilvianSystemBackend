using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;

/// <summary>
/// Pengaturan modul CRM, satu baris <c>SettingCode = DEFAULT</c>. Rentang nilai ditegakkan service
/// master (<c>erd/data-dictionary.md</c> revisi 2), bukan CHECK database.
/// </summary>
[Table("MstCrmSetting", Schema = "public")]
public class MstCrmSetting : IdentityModel
{
    public const string DefaultSettingCode = "DEFAULT";

    public Guid Id { get; set; } = Guid.NewGuid();

    public string SettingCode { get; set; } = DefaultSettingCode;

    /// <summary>Batas tanggapan awal pengaduan, jam; 1–168 (<c>CRM-DEC-059</c>).</summary>
    public int InitialResponseHours { get; set; } = 24;

    /// <summary>Jam sebelum target untuk tanda mendekati target; 1–72 (<c>DSN-CRM-14</c>).</summary>
    public int ComplaintDueSoonHours { get; set; } = 4;

    /// <summary>Masa berlaku tautan survei, hari; 1–30 (<c>G-05</c>).</summary>
    public int SurveyLinkValidityDays { get; set; } = 7;

    /// <summary>Jeda kirim undangan sesudah kedatangan selesai, menit; 0–1440 (<c>G-05</c>).</summary>
    public int SurveySendDelayMinutes { get; set; } = 60;

    /// <summary>Awal jendela kirim, waktu WIB.</summary>
    public TimeOnly SurveySendWindowStart { get; set; } = new(8, 0);

    /// <summary>Akhir jendela kirim, waktu WIB.</summary>
    public TimeOnly SurveySendWindowEnd { get; set; } = new(20, 0);

    /// <summary>NPS pada atau di bawah nilai ini dianggap rendah; 0–10 (<c>CRM-ASM-007</c>).</summary>
    public int LowNpsMax { get; set; } = 6;

    /// <summary>Unsur IKM pada atau di bawah nilai ini dianggap rendah; 1–4 (<c>CRM-ASM-007</c>).</summary>
    public int LowIkmItemMax { get; set; } = 2;

    /// <summary>Hari sebelum membership berakhir untuk pengingat; 1–90 (<c>CRM-DEC-063</c>).</summary>
    public int MembershipExpiryReminderDays { get; set; } = 30;

    /// <summary>Hari calon pasien belum dihubungi sebelum pengingat; 1–30 (<c>CRM-DEC-063</c>).</summary>
    public int LeadUncontactedDays { get; set; } = 3;

    /// <summary>Hari ke-n sesudah pulang untuk telepon pasca pulang; 1–30 (<c>CRM-DEC-063</c>).</summary>
    public int PostDischargeCallDay { get; set; } = 3;

    /// <summary>Batas email kampanye per putaran; 1–500.</summary>
    public int CampaignEmailBatchSize { get; set; } = 50;

    /// <summary>Kalender kerja; kosong = kalender <c>IsDefault</c> (<c>DSN-CRM-17</c>).</summary>
    public Guid? WorkCalendarId { get; set; }

    /// <summary>Kata yang ditolak di label dan kriteria segmen, dipisah koma (<c>VAL-58</c>).</summary>
    public string? ClinicalKeywordBlocklist { get; set; }

    public Guid RowVersion { get; set; } = Guid.NewGuid();
}
