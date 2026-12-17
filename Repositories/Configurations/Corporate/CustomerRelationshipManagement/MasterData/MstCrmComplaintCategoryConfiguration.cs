using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.MasterData;

/// <summary>Pemetaan <c>MstCrmComplaintCategory</c> — <c>erd/data-dictionary.md</c> revisi 2 (BE-CRM-101).</summary>
public sealed class MstCrmComplaintCategoryConfiguration : IEntityTypeConfiguration<MstCrmComplaintCategory>
{
    public void Configure(EntityTypeBuilder<MstCrmComplaintCategory> entity)
    {
        entity.ToTable("MstCrmComplaintCategory", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.CategoryCode).HasMaxLength(20).IsRequired();
        entity.Property(x => x.CategoryName).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Description).HasMaxLength(300);

        // Sentinel true: tanpa itu EF tidak mengirim false saat INSERT dan default kolom true selalu
        // menang (preseden MstAssetCategory.IsActive).
        entity.Property(x => x.IsActive).HasDefaultValue(true).HasSentinel(true);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => x.CategoryCode)
            .IsUnique()
            .HasFilter("\"IsDelete\" = false")
            .HasDatabaseName("IX_MstCrmComplaintCategory_CategoryCode");
    }
}
