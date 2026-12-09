using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.CostAllocation
{
    public class AccCostAllocationRunConfiguration : IEntityTypeConfiguration<AccCostAllocationRun>
    {
        public void Configure(EntityTypeBuilder<AccCostAllocationRun> entity)
        {
            entity.ToTable("AccCostAllocationRun", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.AccountingPeriodId)
                .IsRequired();

            entity.Property(x => x.JournalId)
                .IsRequired();

            entity.Property(x => x.RuleCount)
                .IsRequired();

            entity.Property(x => x.TotalAmount)
                .HasPrecision(18, 2)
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

            entity.HasOne(x => x.AccountingPeriod)
                .WithMany()
                .HasForeignKey(x => x.AccountingPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Journal)
                .WithMany()
                .HasForeignKey(x => x.JournalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.JournalId)
                .IsUnique();

            entity.HasIndex(x => new { x.LegalEntityId, x.AccountingPeriodId });
        }
    }
}
