using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.CostAllocation
{
    public class AccCostAllocationRuleConfiguration : IEntityTypeConfiguration<AccCostAllocationRule>
    {
        public void Configure(EntityTypeBuilder<AccCostAllocationRule> entity)
        {
            entity.ToTable("AccCostAllocationRule", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.SourceCostCenterId)
                .IsRequired();

            entity.Property(x => x.BasisUnitName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(500);

            entity.Property(x => x.IsActive)
                .HasDefaultValue(true);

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

            entity.HasOne(x => x.SourceCostCenter)
                .WithMany()
                .HasForeignKey(x => x.SourceCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.SourceCostCenterId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => x.LegalEntityId);
        }
    }
}
