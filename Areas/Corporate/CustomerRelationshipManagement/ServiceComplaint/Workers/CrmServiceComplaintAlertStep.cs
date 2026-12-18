using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Workers;

/// <summary>
/// Langkah scheduler pemberitahuan pengaduan (<c>BE-CRM-113</c>, 25.2): Terlambat (tanggapan awal dan
/// penyelesaian) ke pemegang <c>Supervise</c> sekali per pelanggaran, serta pengulangan pemberitahuan IKP dan
/// eskalasi Merah yang gagal atau tertunda sesudah commit. Pengingat "mendekati target" (<c>ComplaintDue</c>)
/// dibuat <c>BE-CRM-131</c>, bukan di sini.
///
/// <para>
/// Keadaan dibaca dari pengaduan dan kejadiannya, bukan dari jendela checkpoint, sehingga putaran yang gagal
/// atau berjalan ulang tidak melewatkan maupun menggandakan pemberitahuan. Pelanggaran sebelum langkah ini
/// aktif tidak diberitahukan.
/// </para>
/// </summary>
public sealed class CrmServiceComplaintAlertStep : ICrmSchedulerStep
{
    public const string StepJobName = "crm-service-complaint-alerts";

    private readonly CrmServiceComplaintAlertService _alertService;

    public CrmServiceComplaintAlertStep(CrmServiceComplaintAlertService alertService)
    {
        _alertService = alertService ?? throw new ArgumentNullException(nameof(alertService));
    }

    public string JobName => StepJobName;

    public int RunOrder => 10;

    public async Task<CrmSchedulerStepResult> RunAsync(CrmSchedulerStepContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var result = await _alertService.RunPendingAsync(context.NowUtc, context.ActivatedAtUtc, cancellationToken);
        return new CrmSchedulerStepResult(context.NowUtc, result.ToSummary());
    }
}
