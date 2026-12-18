using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers;

/// <summary>
/// Halaman survei publik bertoken (<c>BE-CRM-122</c>; kontrak <c>v4</c> grup Survey Public; <c>INT-17</c>; <c>NFR-018</c>).
/// Satu-satunya endpoint CRM tanpa login: pasien membuka tautan di email undangan.
/// </summary>
/// <remarks>
/// <para>
/// Sengaja tanpa <c>[AccessController]</c> agar tidak muncul di Akses Role (matriks izin <c>v3</c>). Dijaga token acak
/// 256 bit dan batas laju <see cref="PermitPerMinute"/> permintaan per menit per IP (<see cref="RateLimitPolicy"/>).
/// </para>
/// <para>
/// <b>Token ada di path.</b> Setiap action menyamarkan path permintaan sebelum memanggil service
/// (<see cref="RedactRequestPath"/>), sehingga log audit dan log galat hanya memuat <c>{token}</c>. Middleware di
/// <c>Program.cs</c> menyamarkannya lagi sesudah pipeline, sebelum log permintaan HTTP ditulis.
/// </para>
/// </remarks>
[ApiController]
[AllowAnonymous]
[EnableRateLimiting(RateLimitPolicy)]
[Route(RoutePrefix)]
[Tags("Corporate / Customer Relationship Management / Survey Public")]
public sealed class CrmSurveyPublicController : CrmControllerBase
{
    public const string RateLimitPolicy = "CrmSurveyPublic";
    public const string RoutePrefix = "api/v1/corporate/customer-relationship-management/public/surveys";
    public const int PermitPerMinute = 10;
    public const string RateLimitedMessage = "Terlalu banyak permintaan. Silakan coba lagi dalam satu menit.";

    private static readonly PathString RoutePrefixPath = new("/" + RoutePrefix);

    private readonly CrmSurveyResponseService _service;

    public CrmSurveyPublicController(CrmSurveyResponseService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("{token}")]
    [ProducesResponseType(typeof(ApiResponse<CrmSurveyFormResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public Task<IActionResult> GetForm(string token, CancellationToken cancellationToken)
    {
        PrepareResponse();
        return ExecuteAsync(() => _service.GetPublicFormAsync(token, cancellationToken), "Formulir survei berhasil diambil.");
    }

    [HttpPost("{token}/responses")]
    [ProducesResponseType(typeof(ApiResponse<CrmSurveySubmittedResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status429TooManyRequests)]
    public Task<IActionResult> SubmitResponse(string token, [FromBody] SubmitCrmSurveyRequest? request, CancellationToken cancellationToken)
    {
        PrepareResponse();
        var auditPath = HttpContext.Request.Path.Value ?? string.Empty;
        return ExecuteAsync(
            () => _service.SubmitPublicAsync(token, request, auditPath, cancellationToken),
            CrmSurveyResponseService.SubmittedMessage);
    }

    /// <summary>Policy batas laju per IP (<c>NFR-018</c>); didaftarkan <c>Program.cs</c>.</summary>
    public static void AddRateLimitPolicy(RateLimiterOptions options) =>
        options.AddPolicy(RateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = PermitPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

    /// <summary>Jawaban 429 untuk policy ini: path disamarkan lebih dulu, isi tanpa token.</summary>
    public static async Task WriteRateLimitedAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        RedactRequestPath(httpContext);
        httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        httpContext.Response.Headers.CacheControl = "no-store";
        await httpContext.Response.WriteAsJsonAsync(
            ApiResponse<object>.Fail(StatusCodes.Status429TooManyRequests, RateLimitedMessage),
            cancellationToken);
    }

    /// <summary>
    /// Middleware untuk seluruh pipeline permintaan survei publik, dipasang <c>Program.cs</c> sebelum
    /// <c>GlobalExceptionMiddleware</c>. Membuka scope log <c>RequestPath</c> tersamar yang menimpa scope hosting ASP.NET
    /// Core (berisi path asli) untuk setiap log sesudahnya, lalu menyamarkan path permintaan bila routing sudah memilih
    /// endpoint. <c>WebApplication</c> menjalankan routing di awal pipeline, sehingga token sudah ada di nilai rute dan
    /// log galat global pun hanya memuat <c>{token}</c>.
    /// </summary>
    public static async Task ProtectTokenAsync(HttpContext httpContext, Func<Task> next)
    {
        var redacted = RedactedPath(httpContext.Request.Path);
        if (redacted is null)
        {
            await next();
            return;
        }

        var logger = httpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger<CrmSurveyPublicController>();
        using var scope = logger.BeginScope(new Dictionary<string, object?> { ["RequestPath"] = redacted });
        if (httpContext.GetEndpoint() is not null)
        {
            httpContext.Request.Path = new PathString(redacted);
        }

        await next();
    }

    /// <summary>
    /// Menyamarkan token pada path permintaan, mis. <c>/…/public/surveys/Abc…/responses</c> menjadi
    /// <c>/…/public/surveys/{token}/responses</c>. Aman dipanggil berulang.
    /// </summary>
    public static void RedactRequestPath(HttpContext httpContext)
    {
        var redacted = RedactedPath(httpContext.Request.Path);
        if (redacted is not null)
        {
            httpContext.Request.Path = new PathString(redacted);
        }
    }

    /// <summary>Path dengan token disamarkan; kosong bila path bukan milik halaman survei publik.</summary>
    public static string? RedactedPath(PathString path)
    {
        if (!path.StartsWithSegments(RoutePrefixPath, StringComparison.OrdinalIgnoreCase, out var remaining) ||
            !remaining.HasValue ||
            remaining.Value == "/")
        {
            return null;
        }

        var segments = remaining.Value!.Trim('/').Split('/');
        var suffix = segments.Length > 1 ? "/" + string.Join('/', segments.Skip(1)) : string.Empty;

        return RoutePrefixPath.Add(new PathString("/{token}" + suffix)).Value;
    }

    private void PrepareResponse()
    {
        RedactRequestPath(HttpContext);
        Response.Headers.CacheControl = "no-store";
    }
}
