using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.Budget
{
    public class AccBudgetApprovalRoundConfiguration : IEntityTypeConfiguration<AccBudgetApprovalRound>
    {
        public void Configure(EntityTypeBuilder<AccBudgetApprovalRound> entity)
        {
            entity.ToTable("AccBudgetApprovalRound", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BudgetId)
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

            entity.HasOne(x => x.Budget)
                .WithMany()
                .HasForeignKey(x => x.BudgetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.BudgetId, x.RoundNumber })
                .IsUnique();
        }
    }
}
