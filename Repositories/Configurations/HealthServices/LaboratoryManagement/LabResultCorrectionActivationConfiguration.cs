using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    // Data dictionary 27.3. Tabel peristiwa: keadaan kini = baris terbaru per disiplin; nol baris = nonaktif.
    public class LabResultCorrectionActivationConfiguration : IEntityTypeConfiguration<LabResultCorrectionActivation>
    {
        public void Configure(EntityTypeBuilder<LabResultCorrectionActivation> builder)
        {
            builder.ToTable("LabResultCorrectionActivation", "public", table =>
            {
                // LAB-DEC-350: PK (1) dan MB (3) hanya aktif dengan teken klinis LAB-SIGN-002.
                table.HasCheckConstraint(
                    "CK_LabResultCorrectionActivation_SignOff",
                    "NOT (\"Enabled\" AND \"Discipline\" IN (1, 3)) OR \"ClinicalSignOffConfirmed\"");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Discipline).HasConversion<int>().IsRequired();
            builder.Property(x => x.Enabled).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ClinicalSignOffConfirmed).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.ClinicalSignOffReference).HasMaxLength(200);
            builder.Property(x => x.ChangedByUserId).IsRequired();
            builder.Property(x => x.ChangedAt).HasColumnType("timestamp with time zone").IsRequired();

            builder.HasIndex(x => new { x.Discipline, x.ChangedAt })
                .HasDatabaseName("IX_LabResultCorrectionActivation_Discipline_ChangedAt");

            // ChangedByUserId sengaja tanpa FK (REG-ACTOR-FK; data dictionary 27.3 tidak menetapkan FK).
        }
    }
}
