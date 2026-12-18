using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    // Data dictionary 27.2 (S6-1, anggota AGG-LAB-01).
    public class LabResultVersionConfiguration : IEntityTypeConfiguration<LabResultVersion>
    {
        public void Configure(EntityTypeBuilder<LabResultVersion> builder)
        {
            builder.ToTable("LabResultVersion", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_LabResultVersion_OneTarget",
                    "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");

                // Versi 1 = isi rilis pertama tanpa pengajuan; versi 2 dan seterusnya lahir dari
                // pengajuan koreksi yang disetujui.
                table.HasCheckConstraint(
                    "CK_LabResultVersion_Origin",
                    "(\"Origin\" = 1 AND \"VersionNumber\" = 1 AND \"LabResultCorrectionRequestId\" IS NULL) OR " +
                    "(\"Origin\" = 2 AND \"VersionNumber\" >= 2 AND \"LabResultCorrectionRequestId\" IS NOT NULL)");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabOrderId).IsRequired();
            builder.Property(x => x.Discipline).HasConversion<int>().IsRequired();
            builder.Property(x => x.VersionNumber).IsRequired();
            builder.Property(x => x.Status).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabResultVersionStatus.Current);
            builder.Property(x => x.Origin).HasConversion<int>().IsRequired();
            builder.Property(x => x.ContentSnapshot).HasColumnType("text").IsRequired();
            builder.Property(x => x.ContentSchemaVersion).IsRequired().HasDefaultValue(1);
            builder.Property(x => x.IsCritical).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.CriticalSource).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabCriticalFlagSource.None);
            builder.Property(x => x.CriticalEvaluatedAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.EffectiveAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.ApprovedByUserId).IsRequired();
            builder.Property(x => x.SupersededAt).HasColumnType("timestamp with time zone");

            // INV-107: nomor versi unik per sasaran.
            builder.HasIndex(x => new { x.LabExaminationId, x.VersionNumber })
                .HasDatabaseName("IX_LabResultVersion_Examination_Number")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");
            builder.HasIndex(x => new { x.LabPathologyReportId, x.VersionNumber })
                .HasDatabaseName("IX_LabResultVersion_Report_Number")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");

            // Tepat satu versi berlaku (Current = 1) per sasaran.
            builder.HasIndex(x => x.LabExaminationId)
                .HasDatabaseName("IX_LabResultVersion_CurrentPerExamination")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"Status\" = 1 AND \"LabExaminationId\" IS NOT NULL");
            builder.HasIndex(x => x.LabPathologyReportId)
                .HasDatabaseName("IX_LabResultVersion_CurrentPerReport")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"Status\" = 1 AND \"LabPathologyReportId\" IS NOT NULL");

            // Gerbang penyerahan (DocumentNotReady), isi PDF, pembaca rekam medis.
            builder.HasIndex(x => x.LabOrderId)
                .HasDatabaseName("IX_LabResultVersion_LabOrderId");

            builder.HasOne(x => x.LabOrder)
                .WithMany()
                .HasForeignKey(x => x.LabOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LabExamination)
                .WithMany()
                .HasForeignKey(x => x.LabExaminationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LabPathologyReport)
                .WithMany()
                .HasForeignKey(x => x.LabPathologyReportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LabResultCorrectionRequest)
                .WithMany()
                .HasForeignKey(x => x.LabResultCorrectionRequestId)
                .OnDelete(DeleteBehavior.Restrict);

            // ApprovedByUserId sengaja tanpa FK (REG-ACTOR-FK).
        }
    }
}
