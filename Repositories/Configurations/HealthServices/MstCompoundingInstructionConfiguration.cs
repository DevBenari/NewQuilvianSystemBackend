using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstCompoundingInstructionConfiguration : IEntityTypeConfiguration<MstCompoundingInstruction>
    {
        public void Configure(EntityTypeBuilder<MstCompoundingInstruction> builder)
        {
            builder.ToTable("MstCompoundingInstruction", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.InstructionCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.LatinCode).HasMaxLength(30);
            builder.Property(x => x.InstructionName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);

            // Kode unik di antara baris yang belum dihapus; baris terhapus tidak menahan kodenya.
            builder.HasIndex(x => x.InstructionCode)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => new { x.IsActive, x.InstructionName });
        }
    }
}
