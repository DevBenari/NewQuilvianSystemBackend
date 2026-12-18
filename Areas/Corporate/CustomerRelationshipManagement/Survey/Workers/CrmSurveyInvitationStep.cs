using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Workers;

/// <summary>
/// Langkah scheduler undangan survei (<c>BE-CRM-121</c>, <c>INT-12</c>, <c>INT-15</c>): bentuk undangan dari kedatangan
/// selesai sejak <c>ReadFromUtc</c>, batalkan yang subjeknya tidak boleh dihubungi, kedaluwarsakan, lalu kirim email yang
/// jatuh tempo di dalam jendela kirim. Putaran yang gagal tidak memajukan checkpoint, sehingga kedatangan yang sama dibaca
/// ulang; undangan ganda ditahan pengecekan undangan yang sudah ada dan index unik per kedatangan.
/// </summary>
public sealed class CrmSurveyInvitationStep : ICrmSchedulerStep
{
    public const string StepJobName = "crm-survey-invitations";

    private readonly CrmSurveyInvitationService _invitationService;

    public CrmSurveyInvitationStep(CrmSurveyInvitationService invitationService)
    {
        _invitationService = invitationService ?? throw new ArgumentNullException(nameof(invitationService));
    }

    public string JobName => StepJobName;

    public int RunOrder => 20;

    public async Task<CrmSchedulerStepResult> RunAsync(CrmSchedulerStepContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var result = await _invitationService.RunAsync(
            context.ReadFromUtc, context.ActivatedAtUtc, context.NowUtc, cancellationToken);
        return new CrmSchedulerStepResult(context.NowUtc, result.ToSummary());
    }
}
