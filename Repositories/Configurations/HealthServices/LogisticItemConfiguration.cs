using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    internal static class LogisticItemConfiguration
    {
        public static void ConfigureBase<T>(EntityTypeBuilder<T> builder, string table) where T : LogisticItemBase
        {
            builder.ToTable(table, "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ItemCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.BrandName).HasMaxLength(200);
            builder.Property(x => x.ItemSpecification).HasMaxLength(500);
            builder.Property(x => x.ItemSize).HasMaxLength(100);
            builder.Property(x => x.StorageInstruction).HasMaxLength(2000);
            builder.Property(x => x.Description).HasMaxLength(500);

            builder.Ignore(x => x.ItemCategoryName);
            builder.HasOne(x => x.BaseUnitMeasurement).WithMany().HasForeignKey(x => x.BaseUnitMeasurementId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Manufacturer).WithMany().HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ItemCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => x.ItemCategoryId);
            builder.HasIndex(x => x.BaseUnitMeasurementId);
            builder.HasIndex(x => x.ManufacturerId);
            builder.HasIndex(x => new { x.IsActive, x.ItemName });
        }
    }

    public class MstMedicalItemConfiguration : IEntityTypeConfiguration<MstMedicalItem>
    {
        public void Configure(EntityTypeBuilder<MstMedicalItem> builder)
        {
            LogisticItemConfiguration.ConfigureBase(builder, "MstMedicalItem");
            builder.HasOne(x => x.ItemCategory).WithMany().HasForeignKey(x => x.ItemCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.DistributionPermitNumber).HasMaxLength(100);
            builder.Property(x => x.SterilityStatus).HasMaxLength(30);
            builder.Property(x => x.ReuseType).HasMaxLength(30);
        }
    }

    public class MstGeneralItemConfiguration : IEntityTypeConfiguration<MstGeneralItem>
    {
        public void Configure(EntityTypeBuilder<MstGeneralItem> builder)
        {
            LogisticItemConfiguration.ConfigureBase(builder, "MstGeneralItem");
            builder.HasOne(x => x.ItemCategory).WithMany().HasForeignKey(x => x.ItemCategoryId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    internal static class LogisticItemCategoryConfiguration
    {
        public static void ConfigureBase<T>(EntityTypeBuilder<T> builder, string table) where T : LogisticItemCategoryBase
        {
            builder.ToTable(table, "public");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CategoryCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CategoryName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.HasIndex(x => x.CategoryCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => new { x.IsActive, x.CategoryName });
        }
    }

    public class MstMedicalItemCategoryConfiguration : IEntityTypeConfiguration<MstMedicalItemCategory>
    {
        public void Configure(EntityTypeBuilder<MstMedicalItemCategory> builder)
            => LogisticItemCategoryConfiguration.ConfigureBase(builder, "MstMedicalItemCategory");
    }

    public class MstGeneralItemCategoryConfiguration : IEntityTypeConfiguration<MstGeneralItemCategory>
    {
        public void Configure(EntityTypeBuilder<MstGeneralItemCategory> builder)
            => LogisticItemCategoryConfiguration.ConfigureBase(builder, "MstGeneralItemCategory");
    }
}
