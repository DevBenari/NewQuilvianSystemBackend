using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstDrugMedicationRouteConfiguration : IEntityTypeConfiguration<MstDrugMedicationRoute>
    {
        public void Configure(EntityTypeBuilder<MstDrugMedicationRoute> builder)
        {
            builder.ToTable("MstDrugMedicationRoute", "public");

            builder.HasKey(x => x.Id);

            // Tidak ada pasangan kembar di antara baris yang belum dihapus.
            builder.HasIndex(x => new { x.DrugId, x.MedicationRouteId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => x.MedicationRouteId);

            builder.HasOne(x => x.Drug)
                .WithMany(x => x.DrugMedicationRoutes)
                .HasForeignKey(x => x.DrugId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MedicationRoute)
                .WithMany()
                .HasForeignKey(x => x.MedicationRouteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
