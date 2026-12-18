using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    // Data dictionary 27.4 (S6-1, LAB-DC-104).
    public class LabResultCorrectionNotificationAttemptConfiguration : IEntityTypeConfiguration<LabResultCorrectionNotificationAttempt>
    {
        public void Configure(EntityTypeBuilder<LabResultCorrectionNotificationAttempt> builder)
        {
            builder.ToTable("LabResultCorrectionNotificationAttempt", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabResultCorrectionRequestId).IsRequired();
            builder.Property(x => x.RecipientRole).HasConversion<int>().IsRequired();
            builder.Property(x => x.RecipientNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Outcome).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabCriticalNotificationOutcome.Pending);
            builder.Property(x => x.AttemptCount).IsRequired().HasDefaultValue(0);
            builder.Property(x => x.LastAttemptAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.NextAttemptAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.FailureCode).HasMaxLength(100);
            builder.Property(x => x.DedupKey).HasMaxLength(150);

            // Pola INV-96: kirim ulang tidak menggandakan notifikasi.
            builder.HasIndex(x => x.DedupKey)
                .HasDatabaseName("IX_LabResultCorrectionNotificationAttempt_DedupKey")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"DedupKey\" IS NOT NULL");

            // Satu lonceng per akun penerima per pengajuan (dokter pemesan sekaligus DPJP = satu).
            builder.HasIndex(x => new { x.LabResultCorrectionRequestId, x.RecipientUserId })
                .HasDatabaseName("IX_LabResultCorrectionNotificationAttempt_PerRecipient")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RecipientUserId\" IS NOT NULL");

            // Pekerja kirim ulang: gagal/tertunda, jadwal sudah tiba.
            builder.HasIndex(x => new { x.Outcome, x.NextAttemptAt })
                .HasDatabaseName("IX_LabResultCorrectionNotificationAttempt_Due");

            builder.HasOne(x => x.LabResultCorrectionRequest)
                .WithMany(x => x.NotificationAttempts)
                .HasForeignKey(x => x.LabResultCorrectionRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<MstDoctor>()
                .WithMany()
                .HasForeignKey(x => x.RecipientDoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // RecipientUserId dan HrdNotificationId sengaja tanpa FK
            // (REG-ACTOR-FK; notifikasi milik Human Resource).
        }
    }
}
