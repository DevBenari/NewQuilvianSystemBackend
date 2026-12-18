using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Seeders
{
    public static class WorkflowCategorySeeder
    {
        private sealed record CategorySeed(
            Guid Id,
            string CategoryCode,
            string CategoryName,
            string ModuleCode,
            string Description);

        private static readonly CategorySeed[] Categories =
        [
            new(
                Guid.Parse("77a52a10-0001-4d73-8af0-c31a95a11001"),
                "HumanResource",
                "Sumber Daya Manusia",
                WorkflowCategoryIntegrationRegistry.HumanResourceModuleCode,
                "Kategori workflow dan persetujuan untuk proses Sumber Daya Manusia."),
            new(
                Guid.Parse("77a52a10-0002-4d73-8af0-c31a95a11002"),
                ProcurementWorkflowCodes.WorkflowCategory,
                "Pengadaan Barang & Jasa",
                WorkflowCategoryIntegrationRegistry.ProcurementModuleCode,
                "Kategori workflow dan persetujuan untuk proses Pengadaan Barang & Jasa.")
        ];

        public static async Task SeedAsync(
            IServiceProvider serviceProvider,
            CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            if (!(configuration.GetValue<bool?>("SeedDefaultData:Enabled") ?? true))
                return;

            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var existingCodes = await dbContext.Set<MstWorkflowCategory>()
                .AsNoTracking()
                .Select(x => x.CategoryCode.ToLower())
                .ToListAsync(cancellationToken);
            var existing = existingCodes.ToHashSet(StringComparer.Ordinal);

            foreach (var seed in Categories)
            {
                if (existing.Contains(seed.CategoryCode.ToLowerInvariant()))
                    continue;

                dbContext.Set<MstWorkflowCategory>().Add(new MstWorkflowCategory
                {
                    Id = seed.Id,
                    CategoryCode = seed.CategoryCode,
                    CategoryName = seed.CategoryName,
                    ModuleCode = seed.ModuleCode,
                    Description = seed.Description,
                    IsSystemDefined = true,
                    IsActive = true,
                    IsDelete = false,
                    IsCancel = false,
                    CreateBy = Guid.Empty,
                    CreateDateTime = DateTime.UtcNow
                });
                existing.Add(seed.CategoryCode.ToLowerInvariant());
            }

            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
