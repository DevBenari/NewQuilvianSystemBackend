using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.CostAllocation
{
    public class AccCostAllocationRunLineConfiguration : IEntityTypeConfiguration<AccCostAllocationRunLine>
    {
        public void Configure(EntityTypeBuilder<AccCostAllocationRunLine> entity)
        {
            entity.ToTable("AccCostAllocationRunLine", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.RunId)
                .IsRequired();

            entity.Property(x => x.RuleId)
                .IsRequired();

            entity.Property(x => x.SourceCostCenterId)
                .IsRequired();

            entity.Property(x => x.BasisUnitName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.PoolAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.TotalBasisValue)
                .HasPrecision(22, 4)
                .IsRequired();

            entity.Property(x => x.TargetCostCenterId)
                .IsRequired();

            entity.Property(x => x.BasisValue)
                .HasPrecision(18, 4)
                .IsRequired();

            entity.Property(x => x.Proportion)
                .HasPrecision(18, 10)
                .IsRequired();

            entity.Property(x => x.Amount)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.LineOrder)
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

            entity.HasOne(x => x.Run)
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.RunId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Rule)
                .WithMany()
                .HasForeignKey(x => x.RuleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SourceCostCenter)
                .WithMany()
                .HasForeignKey(x => x.SourceCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.TargetCostCenter)
                .WithMany()
                .HasForeignKey(x => x.TargetCostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.RunId);

            entity.HasIndex(x => x.RuleId);

            entity.HasIndex(x => x.SourceCostCenterId);

            entity.HasIndex(x => x.TargetCostCenterId);
        }
    }
}
