using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Mengenali tabel/kolom yang belum dimigrasi (PostgreSQL 42P01/42703, SQLite "no such ...").
    /// Master baru menjawab 503 BLOCKED_SCHEMA sampai migrasinya dijalankan pihak berwenang.
    /// </summary>
    public static class MasterDataSchemaGuard
    {
        public const string BlockedSchemaCode = "BLOCKED_SCHEMA";

        public static bool IsMissingSchema(Exception? exception)
        {
            for (var current = exception; current != null; current = current.InnerException)
            {
                if (current is not DbException db) continue;
                if (db.SqlState is "42P01" or "42703") return true;
                if (db.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase) ||
                    db.Message.Contains("no such column", StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        public static IActionResult Unavailable(ControllerBase controller, string tableName)
            => controller.StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                ApiResponse<object>.Fail(
                    StatusCodes.Status503ServiceUnavailable,
                    $"Tabel {tableName} belum tersedia di database. Master ini aktif setelah migrasinya dijalankan.",
                    new { Code = BlockedSchemaCode, Table = tableName }));
    }
}
