using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.AccountingManagement.Budget
{
    public class AccBudgetLineConfiguration : IEntityTypeConfiguration<AccBudgetLine>
    {
        public void Configure(EntityTypeBuilder<AccBudgetLine> entity)
        {
            entity.ToTable("AccBudgetLine", "public");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.BudgetId)
                .IsRequired();

            entity.Property(x => x.AccountId)
                .IsRequired();

            entity.Property(x => x.Amount01).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount02).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount03).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount04).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount05).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount06).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount07).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount08).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount09).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount10).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount11).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();
            entity.Property(x => x.Amount12).HasPrecision(18, 2).HasDefaultValue(0m).IsRequired();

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
                .WithMany(x => x.Lines)
                .HasForeignKey(x => x.BudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Account)
                .WithMany()
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CostCenter)
                .WithMany()
                .HasForeignKey(x => x.CostCenterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.BudgetId, x.AccountId, x.CostCenterId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            entity.HasIndex(x => x.AccountId);

            entity.HasIndex(x => x.CostCenterId);
        }
    }
}
