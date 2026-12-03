using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstManufacturerConfiguration : IEntityTypeConfiguration<MstManufacturer>
    {
        public void Configure(EntityTypeBuilder<MstManufacturer> builder)
        {
            builder.ToTable("MstManufacturer", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ManufacturerCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ManufacturerName).HasMaxLength(200).IsRequired();

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.ManufacturerCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.ManufacturerName });
        }
    }
}
