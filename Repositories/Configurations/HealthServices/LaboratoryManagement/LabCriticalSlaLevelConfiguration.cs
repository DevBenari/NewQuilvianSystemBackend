using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalSlaLevelConfiguration : IEntityTypeConfiguration<LabCriticalSlaLevel>
    {
        public void Configure(EntityTypeBuilder<LabCriticalSlaLevel> builder)
        {
            builder.ToTable("LabCriticalSlaLevel", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.SlaVersionId).IsRequired();
            builder.Property(x => x.LevelNumber).IsRequired();
            builder.Property(x => x.DelayMinutes).IsRequired();

            builder.HasIndex(x => new { x.SlaVersionId, x.LevelNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasOne(x => x.SlaVersion)
                .WithMany(x => x.Levels)
                .HasForeignKey(x => x.SlaVersionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
