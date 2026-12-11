using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstDosageFormConfiguration : IEntityTypeConfiguration<MstDosageForm>
    {
        public void Configure(EntityTypeBuilder<MstDosageForm> builder)
        {
            builder.ToTable("MstDosageForm", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DosageFormCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.DosageFormName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.LatinCode).HasMaxLength(30).IsRequired();

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.DosageFormCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.DosageFormName });
        }
    }
}
