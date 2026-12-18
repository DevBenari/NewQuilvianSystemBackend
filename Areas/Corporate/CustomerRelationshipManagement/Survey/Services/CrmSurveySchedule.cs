using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>
/// Jadwal undangan survei (<c>G-05</c>, <c>FR-CRM-172</c>, bagian 26.1): kirim paling cepat
/// <c>SurveySendDelayMinutes</c> sesudah kedatangan selesai, hanya di dalam jendela kirim WIB, dan tautan berlaku
/// <c>SurveyLinkValidityDays</c> sejak selesai. Aturan murni tanpa basis data.
/// </summary>
public sealed record CrmSurveySchedule(TimeSpan SendDelay, TimeOnly WindowStart, TimeOnly WindowEnd, TimeSpan LinkValidity)
{
    private static readonly MstCrmSetting Defaults = new();

    /// <summary>Selisih terbesar antara selesai dan <see cref="ScheduledSendAt"/>: jeda kirim ditambah satu hari.</summary>
    public TimeSpan MaxSendLag => SendDelay + TimeSpan.FromDays(1);

    /// <summary>
    /// Jadwal dari pengaturan CRM; tanpa baris <c>DEFAULT</c> memakai nilai bawaan. Jendela yang tidak sah (mulai tidak
    /// sebelum akhir, seharusnya sudah ditolak <c>VAL-64</c>) memakai jendela bawaan.
    /// </summary>
    public static CrmSurveySchedule From(MstCrmSetting? setting)
    {
        var values = setting ?? Defaults;
        var start = values.SurveySendWindowStart;
        var end = values.SurveySendWindowEnd;
        if (start >= end)
        {
            start = Defaults.SurveySendWindowStart;
            end = Defaults.SurveySendWindowEnd;
        }

        return new CrmSurveySchedule(
            TimeSpan.FromMinutes(Math.Clamp(values.SurveySendDelayMinutes, 0, 1440)),
            start,
            end,
            TimeSpan.FromDays(Math.Clamp(values.SurveyLinkValidityDays, 1, 30)));
    }

    /// <summary>
    /// Selesai + jeda. Sebelum awal jendela → awal jendela hari itu (WIB); sesudah akhir jendela → awal jendela hari
    /// berikutnya. Contoh <c>AT-129</c>: selesai 19.30, jeda 60 menit → 20.30 → 08.00 WIB keesokan hari.
    /// </summary>
    public DateTime ScheduledSendAt(DateTime completedAtUtc)
    {
        var candidate = CrmTime.ToUtc(completedAtUtc) + SendDelay;
        var date = CrmTime.WibDate(candidate);
        var time = TimeOnly.FromDateTime(candidate.Add(CrmTime.WibOffset));

        if (time < WindowStart)
        {
            return CrmTime.WibToUtc(date, WindowStart);
        }

        return time > WindowEnd ? CrmTime.WibToUtc(date.AddDays(1), WindowStart) : candidate;
    }

    public DateTime ExpiresAt(DateTime completedAtUtc) => CrmTime.ToUtc(completedAtUtc) + LinkValidity;

    /// <summary>Waktu itu berada di jendela kirim WIB (batas awal dan akhir termasuk).</summary>
    public bool IsWithinSendWindow(DateTime utc)
    {
        var time = TimeOnly.FromDateTime(CrmTime.ToUtc(utc).Add(CrmTime.WibOffset));
        return time >= WindowStart && time <= WindowEnd;
    }
}
