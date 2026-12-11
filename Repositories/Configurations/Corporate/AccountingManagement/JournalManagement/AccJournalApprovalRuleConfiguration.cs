using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.JournalManagement
{
    public class AccJournalApprovalRuleConfiguration : IEntityTypeConfiguration<AccJournalApprovalRule>
    {
        public void Configure(EntityTypeBuilder<AccJournalApprovalRule> entity)
        {
            entity.ToTable("AccJournalApprovalRule", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.JournalTypeId)
                .IsRequired();

            entity.Property(x => x.StartAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(x => x.RequiredApprovalLevels)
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

            entity.HasOne(x => x.JournalType)
                .WithMany()
                .HasForeignKey(x => x.JournalTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.LegalEntityId, x.JournalTypeId, x.StartAmount })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => x.JournalTypeId);
        }
    }
}
