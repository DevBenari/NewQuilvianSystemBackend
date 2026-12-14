using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Seeders
{
    /// <summary>
    /// Data awal master kontrak dan pelaksanaan (BE-PBJ-KP-001; <c>kontrak-pelaksanaan/02-backend-architecture.md</c> bagian 10).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Isi: dua aturan SPK/Kontrak contoh bertanda <c>IsSample</c> untuk semua metode — nilai kontrak sampai Rp 50.000.000
    /// memakai SPK, di atasnya memakai Kontrak. Nilai final mengikuti SOP (PBJ-OQ-042); admin mengganti aturan contoh dari
    /// layar Aturan SPK/Kontrak sebelum produksi.
    /// </para>
    /// <para>
    /// <b>Idempoten.</b> Aturan dicari menurut Id atau kodenya, termasuk yang sudah dihapus. Hanya yang belum ada yang
    /// ditambahkan; aturan yang sudah diubah admin tidak ditimpa, dan aturan yang sengaja dihapus admin tidak dihidupkan lagi.
    /// </para>
    /// </remarks>
    public static class ProcurementContractMasterSeeder
    {
        private sealed record RuleSeed(
            Guid Id, string Code, string Name, string ContractType, decimal? MinValue, decimal? MaxValue, string Description);

        private static readonly RuleSeed[] Rules =
        {
            new(Guid.Parse("6b1f2c70-0801-4e0a-9c31-5a7d2e4f8b81"), "SPK_CONTOH", "SPK (contoh)",
                ProcurementStatuses.ContractType.Spk, null, 50_000_000m,
                "Nilai contoh, bukan SOP: semua metode, nilai kontrak sampai Rp 50.000.000 memakai SPK. Ganti dengan aturan SOP sebelum produksi."),
            new(Guid.Parse("6b1f2c70-0802-4e0a-9c31-5a7d2e4f8b82"), "KONTRAK_CONTOH", "Kontrak (contoh)",
                ProcurementStatuses.ContractType.Contract, 50_000_000m, null,
                "Nilai contoh, bukan SOP: semua metode, nilai kontrak di atas Rp 50.000.000 memakai Kontrak. Ganti dengan aturan SOP sebelum produksi.")
        };

        public sealed record SeedResult(int Rule);

        public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = scope.ServiceProvider
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(ProcurementContractMasterSeeder));

            var seedEnabled = configuration.GetValue<bool?>("SeedDefaultData:Enabled") ?? true;
            if (!seedEnabled)
            {
                logger.LogInformation("Seeder master kontrak dan pelaksanaan dilewati karena SeedDefaultData dimatikan.");
                return;
            }

            var result = await SeedAsync(dbContext, cancellationToken);
            logger.LogInformation(
                "Seeder master kontrak dan pelaksanaan: {Rule} aturan SPK/Kontrak contoh ditambahkan.", result.Rule);
        }

        public static async Task<SeedResult> SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var codes = Rules.Select(x => x.Code).ToList();
            var ids = Rules.Select(x => x.Id).ToList();
            var existing = await dbContext.MstProcurementContractTypeRules
                .Where(x => ids.Contains(x.Id) || codes.Contains(x.RuleCode))
                .Select(x => new { x.Id, x.RuleCode })
                .ToListAsync(cancellationToken);

            var added = 0;
            foreach (var seed in Rules.Where(x => !existing.Any(e => e.Id == x.Id || e.RuleCode == x.Code)))
            {
                dbContext.MstProcurementContractTypeRules.Add(new MstProcurementContractTypeRule
                {
                    Id = seed.Id, RuleCode = seed.Code, RuleName = seed.Name, ContractType = seed.ContractType,
                    MethodId = null, MinContractValue = seed.MinValue, MaxContractValue = seed.MaxValue,
                    IsSample = true, Description = seed.Description, IsActive = true, CreateDateTime = now
                });
                added++;
            }

            if (added > 0)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return new SeedResult(added);
        }
    }
}
