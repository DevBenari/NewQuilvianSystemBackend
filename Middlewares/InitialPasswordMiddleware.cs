using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Middlewares
{
    /// <summary>
    /// Menolak permintaan akun yang belum mengganti sandi awalnya (PLAN-REPAIR-042), supaya aturan ini tidak bisa
    /// dilewati dengan memanggil server langsung tanpa layar.
    /// </summary>
    /// <remarks>
    /// Basis data hanya dibaca untuk sesi yang tokennya bertanda sandi awal; sesi lain lewat tanpa biaya tambahan.
    /// Pembacaan itu membuat tab lain yang tokennya belum diperbarui langsung terbuka begitu sandinya sudah diganti.
    /// </remarks>
    public class InitialPasswordMiddleware
    {
        private readonly RequestDelegate _next;

        public InitialPasswordMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
        {
            if (!InitialPasswordPolicy.HasPendingClaim(context.User) ||
                IsAllowed(context.GetEndpoint()) ||
                !await IsStillPendingAsync(context, dbContext))
            {
                await _next(context);
                return;
            }

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail(
                    StatusCodes.Status403Forbidden,
                    InitialPasswordPolicy.BlockedMessage,
                    new { Code = InitialPasswordPolicy.ErrorCode }),
                context.RequestAborted);
        }

        // Tanpa endpoint = berkas statis atau alamat yang tidak ada; tidak memuat data.
        private static bool IsAllowed(Endpoint? endpoint) =>
            endpoint == null ||
            endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null ||
            endpoint.Metadata.GetMetadata<AllowInitialPasswordAttribute>() != null;

        private static async Task<bool> IsStillPendingAsync(HttpContext context, ApplicationDbContext dbContext) =>
            !Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ||
            await dbContext.Users
                .AsNoTracking()
                .AnyAsync(u => u.Id == userId && u.MustChangePassword, context.RequestAborted);
    }
}
