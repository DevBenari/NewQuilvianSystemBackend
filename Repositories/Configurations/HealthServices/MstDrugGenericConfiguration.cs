using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstDrugGenericConfiguration : IEntityTypeConfiguration<MstDrugGeneric>
    {
        public void Configure(EntityTypeBuilder<MstDrugGeneric> builder)
        {
            builder.ToTable("MstDrugGeneric", "public");

            builder.HasKey(x => x.Id);

            // Tidak ada pasangan kembar di antara baris yang belum dihapus.
            builder.HasIndex(x => new { x.DrugId, x.GenericId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => x.GenericId);

            builder.HasOne(x => x.Drug)
                .WithMany(x => x.DrugGenerics)
                .HasForeignKey(x => x.DrugId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Generic)
                .WithMany()
                .HasForeignKey(x => x.GenericId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
