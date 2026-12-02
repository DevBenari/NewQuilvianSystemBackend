using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstMedicationRouteConfiguration : IEntityTypeConfiguration<MstMedicationRoute>
    {
        public void Configure(EntityTypeBuilder<MstMedicationRoute> builder)
        {
            builder.ToTable("MstMedicationRoute", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RouteCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.RouteName).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.RouteCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.RouteName });
        }
    }
}
