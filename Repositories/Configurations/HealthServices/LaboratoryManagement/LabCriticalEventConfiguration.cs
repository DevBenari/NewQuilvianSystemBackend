using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalEventConfiguration : IEntityTypeConfiguration<LabCriticalEvent>
    {
        public void Configure(EntityTypeBuilder<LabCriticalEvent> builder)
        {
            // Tepat satu sumber: baris pemeriksaan PK/MB ATAU laporan PA. Service memeriksanya
            // lebih dulu; CHECK ini lapis kedua bila ada jalur tulis yang melewatkannya.
            builder.ToTable("LabCriticalEvent", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_LabCriticalEvent_OneSource",
                    "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");

                // S6-1: ditutup digantikan koreksi — waktu dan pengajuannya terisi bersama.
                table.HasCheckConstraint(
                    "CK_LabCriticalEvent_Superseded",
                    "(\"SupersededAt\" IS NULL) = (\"SupersededByCorrectionRequestId\" IS NULL)");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabOrderId).IsRequired();
            builder.Property(x => x.Discipline).HasConversion<int>().IsRequired();
            builder.Property(x => x.OpenedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.CriticalSummarySnapshot).HasMaxLength(500).IsRequired();

            // Laporan baca ulang dan eskalasi berjalan bersamaan pada kejadian yang sama.
            builder.Property(x => x.Version).IsConcurrencyToken();

            builder.Property(x => x.ResultVersionNumber).IsRequired().HasDefaultValue(1);
            builder.Property(x => x.SupersededAt).HasColumnType("timestamp with time zone");

            // INV-110 (mengamandemen INV-89): satu kejadian per (sumber, versi hasil) — rilis ganda
            // tidak membuka kejadian kedua, koreksi kritis membuka kejadian versi berikutnya.
            builder.HasIndex(x => new { x.LabExaminationId, x.ResultVersionNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");
            builder.HasIndex(x => new { x.LabPathologyReportId, x.ResultVersionNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");

            // Penjaga penyelesaian pesanan (INV-95) dan daftar pantau.
            builder.HasIndex(x => x.LabOrderId);
            builder.HasIndex(x => new { x.Discipline, x.OpenedAt });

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

            builder.HasOne(x => x.SlaVersion)
                .WithMany()
                .HasForeignKey(x => x.SlaVersionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SupersededByCorrectionRequest)
                .WithMany()
                .HasForeignKey(x => x.SupersededByCorrectionRequestId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
