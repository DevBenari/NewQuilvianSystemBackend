using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalSlaRecipientConfiguration : IEntityTypeConfiguration<LabCriticalSlaRecipient>
    {
        public void Configure(EntityTypeBuilder<LabCriticalSlaRecipient> builder)
        {
            // Kecocokan jenis: Position (1) → departemen dan jabatan terisi, pengguna kosong;
            // User (2) → pengguna terisi, departemen dan jabatan kosong.
            builder.ToTable("LabCriticalSlaRecipient", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_LabCriticalSlaRecipient_KindMatch",
                    "(\"RecipientKind\" = 1 AND \"DepartmentId\" IS NOT NULL AND \"PositionId\" IS NOT NULL AND \"UserId\" IS NULL) "
                    + "OR (\"RecipientKind\" = 2 AND \"UserId\" IS NOT NULL AND \"DepartmentId\" IS NULL AND \"PositionId\" IS NULL)");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SlaLevelId).IsRequired();
            builder.Property(x => x.RecipientKind).HasConversion<int>().IsRequired();
            builder.Property(x => x.NameSnapshot).HasMaxLength(200).IsRequired();

            // Penerima ganda dalam satu tingkat ditolak (VAL-198). Setiap baris selalu punya kolom
            // kosong menurut jenisnya; tanpa NULLS NOT DISTINCT (PostgreSQL 15+, pola
            // ApplicationUserOrganization) dua baris kembar tidak dianggap sama.
            builder.HasIndex(x => new { x.SlaLevelId, x.RecipientKind, x.DepartmentId, x.PositionId, x.UserId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .AreNullsDistinct(false);

            builder.HasOne(x => x.SlaLevel)
                .WithMany(x => x.Recipients)
                .HasForeignKey(x => x.SlaLevelId)
                .OnDelete(DeleteBehavior.Restrict);

            // DepartmentId, PositionId, UserId sengaja tanpa FK lintas modul.
        }
    }
}
