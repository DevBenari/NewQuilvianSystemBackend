using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.CostAllocation
{
    public class AccCostAllocationSettingConfiguration : IEntityTypeConfiguration<AccCostAllocationSetting>
    {
        public void Configure(EntityTypeBuilder<AccCostAllocationSetting> entity)
        {
            entity.ToTable("AccCostAllocationSetting", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.AllocationOutAccountId)
                .IsRequired();

            entity.Property(x => x.AllocationInAccountId)
                .IsRequired();

            entity.Property(x => x.CreateDateTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.UpdateDateTime)
                .HasColumnType("timestamp with time zone")
                .IsRequired(false);

            entity.Property(x => x.DeleteDateTime)
                .HasColumnType("timestamp with time zone")
                .IsRequired(false);

            entity.Property(x => x.CancelDateTime)
                .HasColumnType("timestamp with time zone")
                .IsRequired(false);

            entity.Property(x => x.IsDelete)
                .HasDefaultValue(false);

            entity.Property(x => x.IsCancel)
                .HasDefaultValue(false);

            entity.HasOne(x => x.LegalEntity)
                .WithMany()
                .HasForeignKey(x => x.LegalEntityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AllocationOutAccount)
                .WithMany()
                .HasForeignKey(x => x.AllocationOutAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AllocationInAccount)
                .WithMany()
                .HasForeignKey(x => x.AllocationInAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.LegalEntityId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => x.AllocationOutAccountId);

            entity.HasIndex(x => x.AllocationInAccountId);
        }
    }
}
