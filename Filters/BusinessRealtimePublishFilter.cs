using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Services.Realtime;
using System.Collections;
using System.Reflection;

namespace QuilvianSystemBackend.Filters;

/// <summary>
/// Menerbitkan sinyal perubahan data (<see cref="BusinessRealtimeEvent"/>) SETELAH sebuah aksi tulis Billing, Finance, atau
/// Payroll selesai dengan sukses. Tidak mengubah apa pun pada aksi: tidak ada SaveChanges, transaksi, atau perubahan
/// respons tambahan.
///
/// <para>
/// <b>Mengapa "sesudah commit".</b> Setiap service bisnis menyelesaikan dan meng-commit transaksinya di dalam aksi sebelum
/// aksi mengembalikan hasil. Filter ini berjalan sesudah aksi kembali (<c>await next()</c>), jadi sinyal hanya terbit bila
/// aksi selesai tanpa exception DAN hasilnya 2xx. Validasi gagal (4xx), konflik (409), rollback/exception (5xx), dan penolakan
/// hak akses (aksi tidak pernah dijalankan) tidak menerbitkan apa pun.
/// </para>
/// <para>
/// <b>Yang TIDAK menerbitkan sinyal:</b> GET/HEAD/OPTIONS; aksi berhak akses baca/simulasi (<c>Read</c>, <c>Simulate</c>, ...)
/// dan pratinjau/validasi read-only yang diketahui; unduhan berkas; respons <c>Success=false</c>; dan pengulangan idempoten
/// (<c>IsReplay</c> dsb.) yang tidak menghasilkan perubahan baru.
/// </para>
/// <para>
/// Kegagalan pengiriman tidak pernah memengaruhi respons: <see cref="IBusinessRealtimePublisher"/> menelan dan mencatatnya,
/// dan pengiriman tidak ditunggu (fire-and-forget) agar respons REST tidak tertahan.
/// </para>
/// </summary>
public sealed class BusinessRealtimePublishFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> ReadOnlyPermissionActions = new(StringComparer.OrdinalIgnoreCase)
    {
        "Read", "ReadDetail", "View", "Export", "Print", "Download", "Simulate"
    };

    // Aksi POST yang terbukti hanya membaca/memvalidasi (tidak menyimpan perubahan). Daftar eksplisit, bukan tebakan dari
    // nama rute: pada Finance, "validate" milik OpeningItemBatch justru mengubah status batch, jadi tidak boleh ikut ditekan.
    private static readonly HashSet<string> ReadOnlyActionNames = new(StringComparer.Ordinal)
    {
        "PreviewPayerComparison",
        "ValidateImport",
        "ValidateMajorProcedureDeposit"
    };

    private static readonly string[] ReplayFlagNames = ["IsReplay", "IsIdempotentReplay", "IdempotentReplay", "IsReplayed"];

    private readonly IBusinessRealtimePublisher _publisher;

    public BusinessRealtimePublishFilter(IBusinessRealtimePublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();

        try
        {
            foreach (var realtimeEvent in TryBuildEvents(context, executed))
            {
                // Tidak ditunggu: publisher sendiri tidak pernah melempar.
                _ = _publisher.PublishAsync(realtimeEvent);
            }
        }
        catch
        {
            // Sinyal realtime adalah tambahan. Kesalahan apa pun di sini tidak boleh mengubah hasil aksi bisnis.
        }
    }

    // Resource lain yang MEMBACA data resource ini lewat hak Read-nya sendiri dan karena itu tidak dapat bergabung ke grup
    // resource penulisnya. Contoh: slip gaji. HRD menerbitkan/membuat slip (PayrollPayslip), sedangkan pegawai pemilik slip hanya
    // punya hak Read "MyPayslip". Sinyal tambahan memuat metadata yang sama (tanpa data slip); pembacaan tetap lewat REST dan
    // kepemilikan slip ditegakkan backend. Pemetaan eksplisit agar tidak ada resource yang menerima sinyal secara tidak sengaja.
    private static readonly Dictionary<string, string[]> RelatedResources = new(StringComparer.Ordinal)
    {
        ["PayrollPayslip"] = ["MyPayslip"]
    };

    private static IReadOnlyList<BusinessRealtimeEvent> TryBuildEvents(ActionExecutingContext context, ActionExecutedContext executed)
    {
        var request = context.HttpContext.Request;
        if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method))
            return [];

        if (executed.Exception is not null && !executed.ExceptionHandled)
            return [];

        if (context.ActionDescriptor is not ControllerActionDescriptor descriptor)
            return [];

        if (!BusinessRealtimeRegistry.TryResolveDomain(descriptor.ControllerTypeInfo.AsType(), out var domain))
            return [];

        if (ReadOnlyActionNames.Contains(descriptor.ActionName))
            return [];

        var permission = descriptor.MethodInfo.GetCustomAttributes<AccessPermissionAttribute>(inherit: true).FirstOrDefault();
        var resource = permission is null ? null : BusinessRealtimeRegistry.TryReadResource(permission);
        var action = permission is null ? null : BusinessRealtimeRegistry.TryReadAction(permission);
        if (resource is null || action is null)
            return [];

        if (ReadOnlyPermissionActions.Contains(action))
            return [];

        if (!TryGetSuccessPayload(executed, out var payload))
            return [];

        var data = UnwrapData(payload, out var envelopeSucceeded);
        if (!envelopeSucceeded)
            return [];

        if (IsIdempotentReplay(data))
            return [];

        var entityId = ResolveEntityId(context, data);
        var changeType = ResolveChangeType(request.Method, action);
        var occurredAtUtc = DateTime.UtcNow;

        var events = new List<BusinessRealtimeEvent>
        {
            new(Guid.NewGuid(), domain, resource, entityId, changeType, action, occurredAtUtc)
        };

        if (RelatedResources.TryGetValue(resource, out var related))
        {
            foreach (var relatedResource in related)
                events.Add(new(Guid.NewGuid(), domain, relatedResource, entityId, changeType, action, occurredAtUtc));
        }

        return events;
    }

    private static bool TryGetSuccessPayload(ActionExecutedContext executed, out object? payload)
    {
        payload = null;
        var http = executed.HttpContext;
        int status;

        switch (executed.Result)
        {
            case FileResult:
                return false;
            case ObjectResult objectResult:
                payload = objectResult.Value;
                status = objectResult.StatusCode ?? http.Response.StatusCode;
                break;
            case IStatusCodeActionResult statusResult:
                status = statusResult.StatusCode ?? http.Response.StatusCode;
                break;
            default:
                status = http.Response.StatusCode;
                break;
        }

        return status is >= 200 and < 300;
    }

    // Membuka pembungkus ApiResponse<T>: Success=false (mis. 200 dengan kegagalan bisnis) tidak menerbitkan sinyal.
    private static object? UnwrapData(object? payload, out bool succeeded)
    {
        succeeded = true;
        if (payload is null)
            return null;

        var type = payload.GetType();
        if (!type.IsGenericType || !type.Name.StartsWith("ApiResponse", StringComparison.Ordinal))
            return payload;

        if (type.GetProperty("Success")?.GetValue(payload) is bool success && !success)
            succeeded = false;

        return type.GetProperty("Data")?.GetValue(payload);
    }

    private static bool IsIdempotentReplay(object? data)
    {
        if (data is null)
            return false;

        try
        {
            if (ReadReplayFlag(data))
                return true;

            // Satu tingkat bersarang (mis. AddAmbulanceChargeResponse.Invoice.IsReplay).
            foreach (var property in data.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!property.PropertyType.IsClass
                    || property.PropertyType == typeof(string)
                    || typeof(IEnumerable).IsAssignableFrom(property.PropertyType)
                    || property.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                var nested = property.GetValue(data);
                if (nested is not null && ReadReplayFlag(nested))
                    return true;
            }
        }
        catch
        {
            return false;
        }

        return false;
    }

    private static bool ReadReplayFlag(object value)
    {
        var type = value.GetType();
        foreach (var name in ReplayFlagNames)
        {
            if (type.GetProperty(name)?.GetValue(value) is true)
                return true;
        }

        return false;
    }

    // Id buram dari rute (prefer "id"), atau dari Id respons untuk data yang baru dibuat. Hanya GUID; tidak ada isi data.
    private static Guid? ResolveEntityId(ActionExecutingContext context, object? data)
    {
        var values = context.RouteData.Values;

        if (values.TryGetValue("id", out var routeId) && Guid.TryParse(routeId?.ToString(), out var fromId) && fromId != Guid.Empty)
            return fromId;

        foreach (var value in values.Values)
        {
            if (Guid.TryParse(value?.ToString(), out var guid) && guid != Guid.Empty)
                return guid;
        }

        if (data is not null && data.GetType().GetProperty("Id")?.GetValue(data) is Guid dataId && dataId != Guid.Empty)
            return dataId;

        return null;
    }

    private static string ResolveChangeType(string httpMethod, string permissionAction)
    {
        if (string.Equals(permissionAction, "Delete", StringComparison.OrdinalIgnoreCase) || HttpMethods.IsDelete(httpMethod))
            return BusinessRealtimeChangeTypes.Deleted;

        if (string.Equals(permissionAction, "Create", StringComparison.OrdinalIgnoreCase))
            return BusinessRealtimeChangeTypes.Created;

        return BusinessRealtimeChangeTypes.Updated;
    }
}
