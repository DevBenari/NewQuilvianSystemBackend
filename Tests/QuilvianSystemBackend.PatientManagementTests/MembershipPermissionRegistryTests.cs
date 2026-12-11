using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Controllers;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// Endpoint membership baru (termasuk aksi khusus <c>Cancel</c> dan <c>Verify</c>) harus lolos
/// pemeriksa registri izin yang dijalankan saat startup — crm-membership `BE-CRM-011`…`013`.
/// </summary>
public class MembershipPermissionRegistryTests
{
    // Endpoint lama ber-policy KioskRead (metadata, daftar, pilihan, CreatePatientMembership) sudah
    // tanpa [AccessPermission] sebelum crm-membership; yang diperiksa di sini hanya aksi baru.
    private static readonly string[] AksiBaru =
    [
        "RegisterPatientMembershipForAdmin",
        "RenewPatientMembership",
        "UpgradePatientMembership",
        "CancelPatientMembership",
        "VerifyLegacyPatientMembership",
        "UpdatePatientMembershipNotes",
        "GetPatientMembershipStatusHistories",
        "LookupPatientsForMembership",
        "GetPatientActiveMembership",
        "GetFeeRecapFilterMetadata",
        "GetFeeRecap",
        "GetFeeRecapPayments",
        "ExportFeeRecap"
    ];

    private static readonly string[] AksiRekap = ["GetFeeRecapFilterMetadata", "GetFeeRecap", "GetFeeRecapPayments", "ExportFeeRecap"];

    [Fact]
    public void EndpointMembershipBaru_LolosPermissionRegistryValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(PatientMembershipController).Assembly);

        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var hasil = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);

        var temuanMembership = hasil.UnregisterableEndpoints
            .Concat(hasil.DuplicateResourceIdentities)
            .Concat(hasil.InvalidAccessTypes)
            .Concat(hasil.UnenforcedEndpoints)
            .Where(x => AksiBaru.Any(aksi => x.Contains("." + aksi, StringComparison.Ordinal)))
            .ToList();

        Assert.True(temuanMembership.Count == 0, string.Join(Environment.NewLine, temuanMembership));

        // Pastikan endpoint baru memang ikut diperiksa.
        var rute = actions.ActionDescriptors.Items.Select(x => x.AttributeRouteInfo?.Template ?? string.Empty).ToList();
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/{id:guid}/cancel", StringComparison.Ordinal));
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/{id:guid}/verify", StringComparison.Ordinal));
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/fee-recap/filters/metadata", StringComparison.Ordinal));
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/fee-recap", StringComparison.Ordinal));
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/fee-recap/{membershipId:guid}/payments", StringComparison.Ordinal));
        Assert.Contains(rute, x => x.EndsWith("patient-memberships/admin/fee-recap/export", StringComparison.Ordinal));
    }

    // crm-membership BE-CRM-031/032 (AT-52, AT-53 sisi backend, CRM-DEC-041): keempat endpoint rekap hanya dijaga
    // ReadFeeRecap, sedangkan daftar membership (GET /admin) tetap Read. Pemegang ReadFeeRecap saja → 403 di
    // GET /admin; pemegang Read saja → 403 di rekap.
    [Fact]
    public void EndpointRekap_DijagaReadFeeRecap_DanDaftarAdminTetapRead()
    {
        foreach (var nama in AksiRekap)
        {
            var method = typeof(PatientMembershipController).GetMethod(nama)!;
            var izin = Assert.Single(method.GetCustomAttributes(typeof(AccessPermissionAttribute), false).Cast<AccessPermissionAttribute>());
            Assert.Equal(["PatientMembership", "ReadFeeRecap"], izin.Arguments!.Take(2).Cast<string>());

            var aksi = Assert.Single(method.GetCustomAttributes(typeof(AccessActionAttribute), false).Cast<AccessActionAttribute>());
            Assert.Equal("ReadFeeRecap", aksi.ActionName);
            Assert.Equal("Read Membership Fee Recap", aksi.DisplayName);
            Assert.Equal(AccessTypes.Read, aksi.AccessType);
            Assert.Equal(7, aksi.SortOrder);

            // Bukan endpoint kiosk / anonim.
            Assert.Empty(method.GetCustomAttributes(typeof(AllowAnonymousAttribute), false));
            Assert.DoesNotContain(
                method.GetCustomAttributes(typeof(AuthorizeAttribute), false).Cast<AuthorizeAttribute>(),
                x => x.Policy == "KioskRead");
        }

        var daftarAdmin = typeof(PatientMembershipController).GetMethod("GetPatientMembershipsForAdmin")!;
        var izinDaftar = Assert.Single(daftarAdmin.GetCustomAttributes(typeof(AccessPermissionAttribute), false).Cast<AccessPermissionAttribute>());
        Assert.Equal(["PatientMembership", "Read"], izinDaftar.Arguments!.Take(2).Cast<string>());
    }
}
