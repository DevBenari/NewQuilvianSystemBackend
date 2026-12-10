using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalReadBackAddendumConfiguration : IEntityTypeConfiguration<LabCriticalReadBackAddendum>
    {
        public void Configure(EntityTypeBuilder<LabCriticalReadBackAddendum> builder)
        {
            builder.ToTable("LabCriticalReadBackAddendum", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReadBackReportId).IsRequired();
            builder.Property(x => x.Content).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ActorUserId).IsRequired();
            builder.Property(x => x.ActorNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.RecordedAt).HasColumnType("timestamp with time zone").IsRequired();

            builder.HasIndex(x => x.ReadBackReportId);

            builder.HasOne(x => x.ReadBackReport)
                .WithMany(x => x.Addenda)
                .HasForeignKey(x => x.ReadBackReportId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
