using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Shared.HumanResource.Helpers
{
    /// <summary>
    /// Menjawab galat bisnis modul SDM dengan kode HTTP dan pesan yang dimengerti pengguna, untuk controller
    /// yang tidak menangkap galat sendiri.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Latar belakang (PLAN-REPAIR-018 M2, 2 Desember 2026).</b> Enam controller K3RS tidak punya <c>catch</c>,
    /// sehingga "Pegawai … tidak ditemukan", "Vaksin telah melewati tanggal ED", atau "PEP melewati 72 jam"
    /// sampai ke <c>GlobalExceptionMiddleware</c> dan dijawab 500 "Terjadi kesalahan pada server."
    /// </para>
    /// <para>
    /// Hanya galat yang lolos <see cref="HrSafeError.IsDomain"/> yang dipetakan: <see cref="KeyNotFoundException"/> → 404,
    /// <see cref="UnauthorizedAccessException"/> → 403, galat aturan lain → 400. Galat teknis (EF Core, Npgsql,
    /// pustaka) tidak disentuh dan tetap ditangani middleware global (dicatat di log, pesan umum ke klien).
    /// </para>
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public sealed class HrDomainExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            var ex = context.Exception;
            if (context.ExceptionHandled || !HrSafeError.IsDomain(ex))
            {
                return;
            }

            var statusCode = ex switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedAccessException => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest,
            };

            context.Result = new ObjectResult(ApiResponse<object>.Fail(statusCode, ex.Message)) { StatusCode = statusCode };
            context.ExceptionHandled = true;
        }
    }
}
