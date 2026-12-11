using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.AccountingPeriod
{
    public class AccPeriodClosingApprovalRoundConfiguration : IEntityTypeConfiguration<AccPeriodClosingApprovalRound>
    {
        public void Configure(EntityTypeBuilder<AccPeriodClosingApprovalRound> entity)
        {
            entity.ToTable("AccPeriodClosingApprovalRound", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.AccountingPeriodId)
                .IsRequired();

            entity.Property(x => x.RoundNumber)
                .IsRequired();

            entity.Property(x => x.RequiredApprovalLevels)
                .IsRequired();

            entity.Property(x => x.SubmittedBy)
                .IsRequired();

            entity.Property(x => x.SubmittedAt)
                .HasColumnType("timestamp with time zone")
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

            entity.HasOne(x => x.AccountingPeriod)
                .WithMany()
                .HasForeignKey(x => x.AccountingPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.AccountingPeriodId, x.RoundNumber })
                .IsUnique();
        }
    }
}
