using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.Budget
{
    public class AccBudgetConfiguration : IEntityTypeConfiguration<AccBudget>
    {
        public const string NamaIndexVersi = "IX_AccBudget_LegalEntityId_FiscalYear_VersionNo";

        public const string NamaIndexSatuDisetujui = "IX_AccBudget_LegalEntityId_FiscalYear_Approved";

        public const string NamaIndexSatuDalamProses = "IX_AccBudget_LegalEntityId_FiscalYear_InProcess";

        public void Configure(EntityTypeBuilder<AccBudget> entity)
        {
            entity.ToTable("AccBudget", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.LegalEntityId)
                .IsRequired();

            entity.Property(x => x.FiscalYear)
                .IsRequired();

            entity.Property(x => x.VersionNo)
                .IsRequired();

            entity.Property(x => x.BudgetStatus)
                .HasConversion<int>()
                .HasDefaultValue(BudgetStatus.Draft)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(500);

            entity.Property(x => x.SubmittedAt)
                .HasColumnType("timestamp with time zone");

            entity.Property(x => x.ApprovedAt)
                .HasColumnType("timestamp with time zone");

            entity.Property(x => x.RejectedAt)
                .HasColumnType("timestamp with time zone");

            entity.Property(x => x.RejectionReason)
                .HasMaxLength(500);

            entity.Property(x => x.SupersededAt)
                .HasColumnType("timestamp with time zone");

            entity.Property(x => x.ApprovalRound)
                .HasDefaultValue(0)
                .IsRequired();

            entity.Property(x => x.CurrentApprovalLevel)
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

            entity.HasOne(x => x.LegalEntity)
                .WithMany()
                .HasForeignKey(x => x.LegalEntityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.SourceBudget)
                .WithMany()
                .HasForeignKey(x => x.SourceBudgetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.LegalEntityId, x.FiscalYear, x.VersionNo }, NamaIndexVersi)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => new { x.LegalEntityId, x.FiscalYear }, NamaIndexSatuDisetujui)
                .IsUnique()
                .HasFilter("\"BudgetStatus\" = 3 AND \"IsDelete\" = false");

            entity.HasIndex(x => new { x.LegalEntityId, x.FiscalYear }, NamaIndexSatuDalamProses)
                .IsUnique()
                .HasFilter("\"BudgetStatus\" IN (1, 2, 4) AND \"IsDelete\" = false");

            entity.HasIndex(x => x.BudgetStatus);

            entity.HasIndex(x => x.SourceBudgetId);
        }
    }
}
