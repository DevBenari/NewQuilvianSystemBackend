using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstCategoryTypeConfiguration : IEntityTypeConfiguration<MstCategoryType>
    {
        public void Configure(EntityTypeBuilder<MstCategoryType> builder)
        {
            builder.ToTable("MstCategoryType", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CategoryTypeCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CategoryTypeName).HasMaxLength(100).IsRequired();

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.CategoryTypeCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.CategoryTypeName });
        }
    }
}
