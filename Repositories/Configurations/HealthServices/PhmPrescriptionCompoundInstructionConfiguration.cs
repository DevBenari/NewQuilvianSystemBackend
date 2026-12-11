using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class PhmPrescriptionCompoundInstructionConfiguration
        : IEntityTypeConfiguration<PhmPrescriptionCompoundInstruction>
    {
        public void Configure(EntityTypeBuilder<PhmPrescriptionCompoundInstruction> builder)
        {
            builder.ToTable("PhmPrescriptionCompoundInstruction", "public", table =>
                table.HasCheckConstraint(
                    "CK_PhmPrescriptionCompoundInstruction_Sequence",
                    "\"Sequence\" >= 1"));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LatinCodeSnapshot).HasMaxLength(30);
            builder.Property(x => x.InstructionNameSnapshot).HasMaxLength(150).IsRequired();
            builder.Property(x => x.DescriptionSnapshot).HasMaxLength(500);

            // Satu instruksi master hanya sekali per racikan di antara baris yang belum dihapus.
            builder.HasIndex(x => new { x.PrescriptionCompoundId, x.CompoundingInstructionId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            // Pembacaan berurutan; keunikan Sequence dijaga service (lihat model).
            builder.HasIndex(x => new { x.PrescriptionCompoundId, x.Sequence });

            builder.HasIndex(x => x.CompoundingInstructionId);

            builder.HasOne(x => x.PrescriptionCompound)
                .WithMany(x => x.Instructions)
                .HasForeignKey(x => x.PrescriptionCompoundId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CompoundingInstruction)
                .WithMany()
                .HasForeignKey(x => x.CompoundingInstructionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
