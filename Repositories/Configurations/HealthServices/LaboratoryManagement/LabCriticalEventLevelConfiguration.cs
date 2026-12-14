using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalEventLevelConfiguration : IEntityTypeConfiguration<LabCriticalEventLevel>
    {
        public void Configure(EntityTypeBuilder<LabCriticalEventLevel> builder)
        {
            builder.ToTable("LabCriticalEventLevel", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabCriticalEventId).IsRequired();
            builder.Property(x => x.DueAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.RecipientsSnapshot).HasColumnType("text").IsRequired();

            builder.HasIndex(x => new { x.LabCriticalEventId, x.LevelNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            // Pekerja eskalasi mencari tingkat yang sudah lewat batas waktunya.
            builder.HasIndex(x => x.DueAt);

            builder.HasOne(x => x.LabCriticalEvent)
                .WithMany(x => x.Levels)
                .HasForeignKey(x => x.LabCriticalEventId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
