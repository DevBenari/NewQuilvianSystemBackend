using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstGenericConfiguration : IEntityTypeConfiguration<MstGeneric>
    {
        public void Configure(EntityTypeBuilder<MstGeneric> builder)
        {
            builder.ToTable("MstGeneric", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.GenericCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.GenericName).HasMaxLength(200).IsRequired();

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.GenericCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.GenericName });
        }
    }
}
