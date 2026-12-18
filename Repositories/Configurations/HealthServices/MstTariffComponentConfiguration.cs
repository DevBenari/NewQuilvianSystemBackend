using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstTariffComponentConfiguration : IEntityTypeConfiguration<MstTariffComponent>
    {
        public const string CodeUniqueIndexName = "UX_MstTariffComponent_Tariff_Code";

        public void Configure(EntityTypeBuilder<MstTariffComponent> entity)
        {
            entity.ToTable("MstTariffComponent", "public", table =>
            {
                table.HasCheckConstraint("CK_MstTariffComponent_ValueType", "\"ValueType\" IN ('NOMINAL','PERCENTAGE')");
                table.HasCheckConstraint("CK_MstTariffComponent_Basis", "\"CalculationBasis\" IN ('UNIT_COST')");
                table.HasCheckConstraint("CK_MstTariffComponent_InputValue", "\"InputValue\" >= 0");
                table.HasCheckConstraint("CK_MstTariffComponent_CalculatedAmount", "\"CalculatedAmount\" >= 0");
            });
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ComponentCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ComponentName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(250);
            entity.Property(x => x.ValueType).HasMaxLength(20).IsRequired();
            entity.Property(x => x.CalculationBasis).HasMaxLength(30).IsRequired();
            entity.Property(x => x.InputValue).HasColumnType("numeric(18,2)");
            entity.Property(x => x.CalculatedAmount).HasColumnType("numeric(18,2)");
            entity.Property(x => x.IsActive).HasDefaultValue(true);
            entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
            entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
            entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
            entity.Property(x => x.IsDelete).HasDefaultValue(false);
            entity.Property(x => x.IsCancel).HasDefaultValue(false);

            entity.HasOne(x => x.Tariff).WithMany(x => x.Components).HasForeignKey(x => x.TariffId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.TariffId, x.ComponentCode })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .HasDatabaseName(CodeUniqueIndexName);
            entity.HasIndex(x => new { x.TariffId, x.SortOrder });
        }
    }
}
