using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.PayrollManagement
{
    public class PrlAllowanceTargetRateConfiguration : IEntityTypeConfiguration<PrlAllowanceTargetRate>
    {
        public void Configure(EntityTypeBuilder<PrlAllowanceTargetRate> entity)
        {
            entity.ToTable("PrlAllowanceTargetRate", "public", table =>
            {
                table.HasCheckConstraint("CK_PrlAllowanceTargetRate_Target",
                    "(\"TargetType\" = 'Position' AND \"PositionId\" IS NOT NULL AND \"ProfessionId\" IS NULL) OR "
                    + "(\"TargetType\" = 'Profession' AND \"ProfessionId\" IS NOT NULL AND \"PositionId\" IS NULL)");
                table.HasCheckConstraint("CK_PrlAllowanceTargetRate_Amount", "\"Amount\" > 0");
            });
            entity.HasKey(x => x.Id);

            entity.Property(x => x.TargetType).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).HasDefaultValue("IDR").IsRequired();
            entity.Property(x => x.EffectiveStartDate).HasColumnType("timestamp with time zone");
            entity.Property(x => x.EffectiveEndDate).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.Notes).HasMaxLength(500);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);

            entity.HasOne(x => x.AllowanceType).WithMany().HasForeignKey(x => x.AllowanceTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Position).WithMany().HasForeignKey(x => x.PositionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Profession).WithMany().HasForeignKey(x => x.ProfessionId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.AllowanceTypeId, x.PositionId, x.EffectiveStartDate }).IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"PositionId\" IS NOT NULL")
                .HasDatabaseName("UX_PrlAllowanceTargetRate_PositionStart");
            entity.HasIndex(x => new { x.AllowanceTypeId, x.ProfessionId, x.EffectiveStartDate }).IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"ProfessionId\" IS NOT NULL")
                .HasDatabaseName("UX_PrlAllowanceTargetRate_ProfessionStart");
            entity.HasIndex(x => new { x.IsActive, x.IsDelete, x.EffectiveStartDate });
        }
    }
}
