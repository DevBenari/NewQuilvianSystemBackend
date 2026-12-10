using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.Budget
{
    public class AccBudgetApprovalConfiguration : IEntityTypeConfiguration<AccBudgetApproval>
    {
        public void Configure(EntityTypeBuilder<AccBudgetApproval> entity)
        {
            entity.ToTable("AccBudgetApproval", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BudgetId)
                .IsRequired();

            entity.Property(x => x.ApprovalAction)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(x => x.ActionBy)
                .IsRequired();

            entity.Property(x => x.ActionAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            entity.Property(x => x.Reason)
                .HasMaxLength(500);

            entity.Property(x => x.ApprovalRound)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.ApprovalLevel)
                .IsRequired(false);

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
                .WithMany(x => x.Approvals)
                .HasForeignKey(x => x.BudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.BudgetId);

            entity.HasIndex(x => new { x.BudgetId, x.ApprovalRound, x.ApprovalLevel })
                .IsUnique()
                .HasFilter("\"ApprovalAction\" = 3 AND \"ApprovalRound\" > 0");

            entity.HasIndex(x => new { x.BudgetId, x.ApprovalRound, x.ActionBy })
                .IsUnique()
                .HasFilter("\"ApprovalAction\" = 3 AND \"ApprovalRound\" > 0");
        }
    }
}
