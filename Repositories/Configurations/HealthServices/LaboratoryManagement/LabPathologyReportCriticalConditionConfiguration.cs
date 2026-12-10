using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabPathologyReportCriticalConditionConfiguration : IEntityTypeConfiguration<LabPathologyReportCriticalCondition>
    {
        public void Configure(EntityTypeBuilder<LabPathologyReportCriticalCondition> builder)
        {
            builder.ToTable("LabPathologyReportCriticalCondition", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabPathologyReportId).IsRequired();
            builder.Property(x => x.LabPathologyCriticalConditionId).IsRequired();

            builder.HasIndex(x => new { x.LabPathologyReportId, x.LabPathologyCriticalConditionId })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasOne(x => x.LabPathologyReport)
                .WithMany()
                .HasForeignKey(x => x.LabPathologyReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LabPathologyCriticalCondition)
                .WithMany()
                .HasForeignKey(x => x.LabPathologyCriticalConditionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
