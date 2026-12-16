using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.HumanResource.MasterData.Workflow
{
    public class MstWorkflowCategoryConfiguration : IEntityTypeConfiguration<MstWorkflowCategory>
    {
        public const string CategoryCodeUniqueIndexName = "IX_MstWorkflowCategory_CategoryCode";

        public void Configure(EntityTypeBuilder<MstWorkflowCategory> entity)
        {
            entity.ToTable("MstWorkflowCategory", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CategoryCode).HasMaxLength(100).IsRequired();
            entity.Property(x => x.CategoryName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ModuleCode).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.IsSystemDefined).HasDefaultValue(false);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);

            entity.Property(x => x.CreateDateTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");

            // Shadow computed column menjaga uniqueness case-insensitive juga pada concurrent
            // write. Kolom ini hanya kebutuhan persistence dan tidak menjadi kontrak entity/API.
            entity.Property<string>("NormalizedCategoryCode")
                .HasMaxLength(100)
                .HasComputedColumnSql("lower(\"CategoryCode\")", stored: true);
            entity.HasIndex("NormalizedCategoryCode")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .HasDatabaseName(CategoryCodeUniqueIndexName);

            entity.HasIndex(x => new { x.ModuleCode, x.IsActive, x.IsDelete });
            entity.HasIndex(x => new { x.IsSystemDefined, x.IsActive, x.IsDelete });
            entity.HasIndex(x => x.CategoryName);
        }
    }
}
