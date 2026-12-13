using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.AccountingPeriod
{
    public class AccAccountGroupLockHistoryConfiguration : IEntityTypeConfiguration<AccAccountGroupLockHistory>
    {
        public void Configure(EntityTypeBuilder<AccAccountGroupLockHistory> entity)
        {
            entity.ToTable("AccAccountGroupLockHistory", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.AccountGroupLockId)
                .IsRequired();

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.AccountingPeriodId)
                .IsRequired();

            entity.Property(x => x.AccountId)
                .IsRequired();

            entity.Property(x => x.Action)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(x => x.ActionBy)
                .IsRequired();

            entity.Property(x => x.ActionAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(x => x.Note)
                .HasMaxLength(500);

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

            entity.HasOne(x => x.AccountGroupLock)
                .WithMany()
                .HasForeignKey(x => x.AccountGroupLockId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.LegalEntity)
                .WithMany()
                .HasForeignKey(x => x.LegalEntityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AccountingPeriod)
                .WithMany()
                .HasForeignKey(x => x.AccountingPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Account)
                .WithMany()
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.AccountingPeriodId, x.ActionAt });

            entity.HasIndex(x => x.AccountGroupLockId);

            entity.HasIndex(x => x.ActionBy);
        }
    }
}
