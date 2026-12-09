using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.JournalManagement
{
    public class AccJournalApprovalRoundConfiguration : IEntityTypeConfiguration<AccJournalApprovalRound>
    {
        public void Configure(EntityTypeBuilder<AccJournalApprovalRound> entity)
        {
            entity.ToTable("AccJournalApprovalRound", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.JournalId)
                .IsRequired();

            entity.Property(x => x.RoundNumber)
                .IsRequired();

            entity.Property(x => x.JournalTypeId)
                .IsRequired();

            entity.Property(x => x.BasisAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.RuleStartAmount)
                .HasPrecision(18, 2)
                .IsRequired(false);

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

            entity.HasOne(x => x.Journal)
                .WithMany()
                .HasForeignKey(x => x.JournalId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.JournalType)
                .WithMany()
                .HasForeignKey(x => x.JournalTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.JournalId, x.RoundNumber })
                .IsUnique();

            entity.HasIndex(x => x.JournalTypeId);
        }
    }
}
