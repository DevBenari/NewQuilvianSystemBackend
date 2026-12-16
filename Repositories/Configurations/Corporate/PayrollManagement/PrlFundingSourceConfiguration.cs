using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.PayrollManagement
{
    public class PrlFundingSourceConfiguration : IEntityTypeConfiguration<PrlFundingSource>
    {
        public void Configure(EntityTypeBuilder<PrlFundingSource> entity)
        {
            entity.ToTable("PrlFundingSource", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.FundingSourceCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.FundingSourceName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500);
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);

            entity.HasIndex(x => x.FundingSourceCode).IsUnique().HasFilter("\"IsDelete\" = false");
        }
    }
}
