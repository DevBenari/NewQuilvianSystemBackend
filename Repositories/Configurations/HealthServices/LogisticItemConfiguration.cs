using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstMedicalItemConfiguration : IEntityTypeConfiguration<MstMedicalItem>
    {
        public void Configure(EntityTypeBuilder<MstMedicalItem> builder)
        {
            builder.ToTable("MstMedicalItem", "public");
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.ItemCategoryName);

            builder.Property(x => x.ItemCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.BrandName).HasMaxLength(200);
            builder.Property(x => x.ItemSpecification).HasMaxLength(500);
            builder.Property(x => x.ItemSize).HasMaxLength(100);
            builder.Property(x => x.StorageInstruction).HasMaxLength(2000);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.DistributionPermitNumber).HasMaxLength(100);
            builder.Property(x => x.SterilityStatus).HasMaxLength(30);
            builder.Property(x => x.ReuseType).HasMaxLength(30);

            builder.HasOne(x => x.ItemCategory).WithMany().HasForeignKey(x => x.ItemCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BaseUnitMeasurement).WithMany().HasForeignKey(x => x.BaseUnitMeasurementId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Manufacturer).WithMany().HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ItemCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => x.ItemCategoryId);
            builder.HasIndex(x => x.BaseUnitMeasurementId);
            builder.HasIndex(x => x.ManufacturerId);
            builder.HasIndex(x => new { x.IsActive, x.ItemName });
        }
    }

    public class MstGeneralItemConfiguration : IEntityTypeConfiguration<MstGeneralItem>
    {
        public void Configure(EntityTypeBuilder<MstGeneralItem> builder)
        {
            builder.ToTable("MstGeneralItem", "public");
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.ItemCategoryName);

            builder.Property(x => x.ItemCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.BrandName).HasMaxLength(200);
            builder.Property(x => x.ItemSpecification).HasMaxLength(500);
            builder.Property(x => x.ItemSize).HasMaxLength(100);
            builder.Property(x => x.StorageInstruction).HasMaxLength(2000);
            builder.Property(x => x.Description).HasMaxLength(500);

            builder.HasOne(x => x.ItemCategory).WithMany().HasForeignKey(x => x.ItemCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BaseUnitMeasurement).WithMany().HasForeignKey(x => x.BaseUnitMeasurementId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Manufacturer).WithMany().HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ItemCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => x.ItemCategoryId);
            builder.HasIndex(x => x.BaseUnitMeasurementId);
            builder.HasIndex(x => x.ManufacturerId);
            builder.HasIndex(x => new { x.IsActive, x.ItemName });
        }
    }

    public class MstMedicalItemCategoryConfiguration : IEntityTypeConfiguration<MstMedicalItemCategory>
    {
        public void Configure(EntityTypeBuilder<MstMedicalItemCategory> builder)
        {
            builder.ToTable("MstMedicalItemCategory", "public");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CategoryCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CategoryName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.HasIndex(x => x.CategoryCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => new { x.IsActive, x.CategoryName });
        }
    }

    public class MstGeneralItemCategoryConfiguration : IEntityTypeConfiguration<MstGeneralItemCategory>
    {
        public void Configure(EntityTypeBuilder<MstGeneralItemCategory> builder)
        {
            builder.ToTable("MstGeneralItemCategory", "public");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CategoryCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CategoryName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.HasIndex(x => x.CategoryCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => new { x.IsActive, x.CategoryName });
        }
    }
}
