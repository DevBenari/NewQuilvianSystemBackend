using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalReadBackReportConfiguration : IEntityTypeConfiguration<LabCriticalReadBackReport>
    {
        public void Configure(EntityTypeBuilder<LabCriticalReadBackReport> builder)
        {
            // INV-92: laporan tanpa bukti baca ulang bukan laporan.
            builder.ToTable("LabCriticalReadBackReport", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_LabCriticalReadBackReport_ReadBackConfirmed",
                    "\"ReadBackConfirmed\" = true");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabCriticalEventId).IsRequired();
            builder.Property(x => x.ReporterUserId).IsRequired();
            builder.Property(x => x.ReporterNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ReporterPositionNameSnapshot).HasMaxLength(200);
            builder.Property(x => x.RecipientNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.RecipientRoleText).HasMaxLength(100).IsRequired();
            builder.Property(x => x.ReportedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.RecordedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.Channel).HasConversion<int>().IsRequired();
            builder.Property(x => x.ChannelNote).HasMaxLength(200);
            builder.Property(x => x.ReadBackConfirmed).IsRequired();
            builder.Property(x => x.ReadBackText).HasMaxLength(500).IsRequired();

            // INV-93: satu laporan per kejadian; perbaikan lewat catatan tambahan.
            builder.HasIndex(x => x.LabCriticalEventId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            builder.HasOne(x => x.LabCriticalEvent)
                .WithOne(x => x.ReadBackReport)
                .HasForeignKey<LabCriticalReadBackReport>(x => x.LabCriticalEventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<MstDoctor>()
                .WithMany()
                .HasForeignKey(x => x.RecipientDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReporterUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // RecipientUserId sengaja tanpa FK (REG-ACTOR-FK).
        }
    }
}
