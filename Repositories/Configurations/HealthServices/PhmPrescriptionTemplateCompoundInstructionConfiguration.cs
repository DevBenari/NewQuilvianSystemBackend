using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class PhmPrescriptionTemplateCompoundInstructionConfiguration
        : IEntityTypeConfiguration<PhmPrescriptionTemplateCompoundInstruction>
    {
        public void Configure(EntityTypeBuilder<PhmPrescriptionTemplateCompoundInstruction> builder)
        {
            builder.ToTable("PhmPrescriptionTemplateCompoundInstruction", "public", table =>
                table.HasCheckConstraint(
                    "CK_PhmPrescriptionTemplateCompoundInstruction_Sequence",
                    "\"Sequence\" >= 1"));

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.PrescriptionTemplateCompoundId, x.CompoundingInstructionId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasIndex(x => x.CompoundingInstructionId);

            builder.HasOne(x => x.PrescriptionTemplateCompound)
                .WithMany(x => x.Instructions)
                .HasForeignKey(x => x.PrescriptionTemplateCompoundId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CompoundingInstruction)
                .WithMany()
                .HasForeignKey(x => x.CompoundingInstructionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
