using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalEscalationConfiguration : IEntityTypeConfiguration<LabCriticalEscalation>
    {
        public void Configure(EntityTypeBuilder<LabCriticalEscalation> builder)
        {
            builder.ToTable("LabCriticalEscalation", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabCriticalEventId).IsRequired();
            builder.Property(x => x.DueAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.RecordedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.RecipientsResolvedSnapshot).HasColumnType("text").IsRequired();
            builder.Property(x => x.RecipientCount).IsRequired();

            // INV-94: satu tingkat dijalankan paling banyak sekali per kejadian.
            builder.HasIndex(x => new { x.LabCriticalEventId, x.LevelNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasOne(x => x.LabCriticalEvent)
                .WithMany(x => x.Escalations)
                .HasForeignKey(x => x.LabCriticalEventId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
