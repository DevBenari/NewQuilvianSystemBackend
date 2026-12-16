using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.PayrollManagement
{
    public class PrlComponentFundingSourceConfiguration : IEntityTypeConfiguration<PrlComponentFundingSource>
    {
        public void Configure(EntityTypeBuilder<PrlComponentFundingSource> entity)
        {
            entity.ToTable("PrlComponentFundingSource", "public", table =>
                table.HasCheckConstraint("CK_PrlComponentFundingSource_OneComponent",
                    "(\"PayrollComponentId\" IS NULL) <> (\"SystemComponentCode\" IS NULL)"));
            entity.HasKey(x => x.Id);

            entity.Property(x => x.SystemComponentCode).HasMaxLength(50);
            entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);

            entity.HasOne(x => x.FundingSource).WithMany().HasForeignKey(x => x.FundingSourceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.PayrollComponent).WithMany().HasForeignKey(x => x.PayrollComponentId).OnDelete(DeleteBehavior.Restrict);

            // Satu komponen paling banyak satu sumber dana.
            entity.HasIndex(x => x.PayrollComponentId).IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"PayrollComponentId\" IS NOT NULL");
            entity.HasIndex(x => x.SystemComponentCode).IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"SystemComponentCode\" IS NOT NULL");
            entity.HasIndex(x => x.FundingSourceId);
        }
    }
}
