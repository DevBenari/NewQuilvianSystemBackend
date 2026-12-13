using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalNotificationAttemptConfiguration : IEntityTypeConfiguration<LabCriticalNotificationAttempt>
    {
        public void Configure(EntityTypeBuilder<LabCriticalNotificationAttempt> builder)
        {
            builder.ToTable("LabCriticalNotificationAttempt", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabCriticalEventId).IsRequired();
            builder.Property(x => x.RecipientRole).HasConversion<int>().IsRequired();
            builder.Property(x => x.RecipientNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Channel).HasConversion<int>().IsRequired();
            builder.Property(x => x.Outcome).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabCriticalNotificationOutcome.Pending);
            builder.Property(x => x.AttemptCount).IsRequired().HasDefaultValue(0);
            builder.Property(x => x.LastAttemptAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.NextAttemptAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.FailureCode).HasMaxLength(60);
            builder.Property(x => x.WhatsAppNumberSnapshot).HasMaxLength(30);
            builder.Property(x => x.Note).HasMaxLength(200);
            builder.Property(x => x.DedupKey).HasMaxLength(150);

            // Satu (kejadian, penerima, tingkat) diberi tahu sekali walau pekerja berjalan ganda.
            builder.HasIndex(x => x.DedupKey)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"DedupKey\" IS NOT NULL");

            // Pekerja kirim ulang: saluran aplikasi, gagal, jadwal sudah tiba.
            builder.HasIndex(x => new { x.Channel, x.Outcome, x.NextAttemptAt });
            builder.HasIndex(x => x.LabCriticalEventId);

            builder.HasOne(x => x.LabCriticalEvent)
                .WithMany(x => x.NotificationAttempts)
                .HasForeignKey(x => x.LabCriticalEventId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<MstDoctor>()
                .WithMany()
                .HasForeignKey(x => x.RecipientDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // RecipientUserId, RecordedByUserId, HrdNotificationId sengaja tanpa FK
            // (REG-ACTOR-FK; notifikasi milik Human Resource).
        }
    }
}
