using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Attributes;
using System.Reflection;

namespace QuilvianSystemBackend.Services.Realtime;

/// <summary>
/// Peta domain realtime → kunci resource hak akses yang sah, dibangun SEKALI dari controller yang ada (refleksi atas
/// <see cref="AccessPermissionAttribute"/>). Server memakainya untuk (1) menolak langganan ke resource yang bukan milik
/// domain tersebut dan (2) menentukan domain sebuah controller saat menerbitkan sinyal. Klien tidak dapat menambah
/// domain atau resource lewat nama grup.
///
/// Domain ditentukan dari namespace controller (Areas...BillingManagement / FinanceManagement / PayrollManagement), jadi
/// tidak ada daftar endpoint yang harus dipelihara manual dan controller baru otomatis ikut.
/// </summary>
public sealed class BusinessRealtimeRegistry
{
    private static readonly (string Domain, string NamespacePrefix)[] DomainNamespaces =
    [
        (BusinessRealtimeDomains.Billing, "QuilvianSystemBackend.Areas.HealthServices.BillingManagement."),
        (BusinessRealtimeDomains.Finance, "QuilvianSystemBackend.Areas.Corporate.FinanceManagement."),
        (BusinessRealtimeDomains.Payroll, "QuilvianSystemBackend.Areas.Corporate.PayrollManagement.")
    ];

    // Controller yang melayani layar menu Payroll tetapi berada di area Human Resource (bukan PayrollManagement): penetapan
    // gaji, tarif lembur, dan master data komponen/tunjangan/struktur gaji. Tanpa daftar ini penulisan lewat controller tersebut
    // tidak menerbitkan sinyal ke domain PAYROLL. Daftar eksplisit (bukan seluruh folder) agar controller HR yang tidak terkait
    // Payroll (mis. BenefitPlan, BenefitType) tidak ikut masuk domain Payroll.
    private const string HrControllersNamespace = "QuilvianSystemBackend.Areas.Corporate.HumanResource.";

    private static readonly HashSet<string> PayrollMenuControllers = new(StringComparer.Ordinal)
    {
        HrControllersNamespace + "WorkforceCore.Controllers.WfpSalaryAssignmentController",
        HrControllersNamespace + "MasterData.LeaveAndOvertime.Controllers.OvertimeRateController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.AllowanceTypeController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.DeductionTypeController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.HazardAllowancePolicyController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.OnCallAllowancePolicyController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.PayrollComponentCategoryController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.PayrollComponentController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.PayrollPeriodController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.SalaryGradeController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.SalaryStructureController",
        HrControllersNamespace + "MasterData.PayrollAndBenefit.Controllers.ShiftAllowancePolicyController"
    };

    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _resourcesByDomain;

    public BusinessRealtimeRegistry()
    {
        var build = DomainNamespaces.ToDictionary(
            x => x.Domain,
            _ => new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase));

        foreach (var type in typeof(BusinessRealtimeRegistry).Assembly.GetTypes())
        {
            if (type.IsAbstract || !typeof(ControllerBase).IsAssignableFrom(type))
                continue;

            if (!TryResolveDomain(type, out var domain))
                continue;

            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                foreach (var attribute in method.GetCustomAttributes<AccessPermissionAttribute>(inherit: true))
                {
                    if (TryReadResource(attribute) is { } resource)
                        build[domain][resource] = resource;
                }
            }
        }

        _resourcesByDomain = build.ToDictionary(
            x => x.Key,
            x => (IReadOnlyDictionary<string, string>)x.Value);
    }

    public static bool TryResolveDomain(Type controllerType, out string domain)
    {
        if (controllerType.FullName is { } fullName && PayrollMenuControllers.Contains(fullName))
        {
            domain = BusinessRealtimeDomains.Payroll;
            return true;
        }

        var ns = controllerType.Namespace is null ? string.Empty : controllerType.Namespace + ".";
        foreach (var (candidate, prefix) in DomainNamespaces)
        {
            if (ns.StartsWith(prefix, StringComparison.Ordinal))
            {
                domain = candidate;
                return true;
            }
        }

        domain = string.Empty;
        return false;
    }

    /// <summary>Kunci resource hak akses pada <see cref="AccessPermissionAttribute"/> (argumen pertama konstruktornya).</summary>
    public static string? TryReadResource(AccessPermissionAttribute attribute) =>
        attribute.Arguments is { Length: > 0 } && attribute.Arguments[0] is string resource && !string.IsNullOrWhiteSpace(resource)
            ? resource
            : null;

    /// <summary>Aksi hak akses pada <see cref="AccessPermissionAttribute"/> (argumen kedua konstruktornya).</summary>
    public static string? TryReadAction(AccessPermissionAttribute attribute) =>
        attribute.Arguments is { Length: > 1 } && attribute.Arguments[1] is string action && !string.IsNullOrWhiteSpace(action)
            ? action
            : null;

    /// <summary>True bila resource dikenal pada domain itu. <paramref name="canonical"/> memakai penulisan resmi.</summary>
    public bool TryGetResource(string domain, string resource, out string canonical)
    {
        canonical = string.Empty;
        return _resourcesByDomain.TryGetValue(domain, out var resources)
            && resources.TryGetValue(resource, out canonical!);
    }

    public IReadOnlyCollection<string> GetResources(string domain) =>
        _resourcesByDomain.TryGetValue(domain, out var resources) ? resources.Keys.ToArray() : [];
}
