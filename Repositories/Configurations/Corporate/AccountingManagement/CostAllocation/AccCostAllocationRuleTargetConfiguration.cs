using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.CostAllocation
{
    public class AccCostAllocationRuleTargetConfiguration : IEntityTypeConfiguration<AccCostAllocationRuleTarget>
    {
        public void Configure(EntityTypeBuilder<AccCostAllocationRuleTarget> entity)
        {
            entity.ToTable("AccCostAllocationRuleTarget", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.RuleId)
                .IsRequired();

            entity.Property(x => x.TargetCostCenterId)
                .IsRequired();

            entity.Property(x => x.BasisValue)
                .HasPrecision(18, 4)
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

            entity.HasOne(x => x.Rule)
                .WithMany(x => x.Targets)
                .HasForeignKey(x => x.RuleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.TargetCostCenter)
                .WithMany()
                .HasForeignKey(x => x.TargetCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.RuleId, x.TargetCostCenterId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => x.TargetCostCenterId);
        }
    }
}
