using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    // Data dictionary 27.1 (S6-1, AGG-LAB-06).
    public class LabResultCorrectionRequestConfiguration : IEntityTypeConfiguration<LabResultCorrectionRequest>
    {
        public void Configure(EntityTypeBuilder<LabResultCorrectionRequest> builder)
        {
            builder.ToTable("LabResultCorrectionRequest", "public", table =>
            {
                // Tepat satu sasaran: pemeriksaan PK/MB ATAU laporan PA.
                table.HasCheckConstraint(
                    "CK_LabResultCorrectionRequest_OneTarget",
                    "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");

                // LAB-DEC-346: persetujuan oleh pengaju sendiri wajib beralasan pengecualian.
                table.HasCheckConstraint(
                    "CK_LabResultCorrectionRequest_SelfApproval",
                    "NOT \"IsSelfApproval\" OR \"SelfApprovalExceptionReasonId\" IS NOT NULL");
            });
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LabOrderId).IsRequired();
            builder.Property(x => x.Discipline).HasConversion<int>().IsRequired();
            builder.Property(x => x.RequestStatus).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabBoundChangeStatus.Submitted);
            builder.Property(x => x.BaseVersionNumber).IsRequired();
            builder.Property(x => x.ProposedContentSnapshot).HasColumnType("text").IsRequired();
            builder.Property(x => x.ContentSchemaVersion).IsRequired().HasDefaultValue(1);
            builder.Property(x => x.ReasonId).IsRequired();
            builder.Property(x => x.ReasonCodeSnapshot).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ReasonNameSnapshot).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ReasonNote).HasMaxLength(500);
            builder.Property(x => x.ProposedByUserId).IsRequired();
            builder.Property(x => x.ProposedByPositionNameSnapshot).HasMaxLength(200);
            builder.Property(x => x.ProposedByPrivilegeId).IsRequired();
            builder.Property(x => x.ProposedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.DecidedByPositionNameSnapshot).HasMaxLength(200);
            builder.Property(x => x.DecidedAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DecisionNote).HasMaxLength(500);
            builder.Property(x => x.IsSelfApproval).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.SelfApprovalExceptionReasonNameSnapshot).HasMaxLength(200);
            builder.Property(x => x.SelfApprovalExceptionNote).HasMaxLength(500);

            builder.Property(x => x.Version).IsConcurrencyToken();

            // INV-103: paling banyak satu pengajuan terbuka (Submitted = 1) per sasaran. Pengajuan
            // yang sudah ditolak/ditarik/disetujui tidak menghalangi pengajuan berikutnya.
            builder.HasIndex(x => x.LabExaminationId)
                .HasDatabaseName("IX_LabResultCorrectionRequest_OpenPerExamination")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"LabExaminationId\" IS NOT NULL");
            builder.HasIndex(x => x.LabPathologyReportId)
                .HasDatabaseName("IX_LabResultCorrectionRequest_OpenPerReport")
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"LabPathologyReportId\" IS NOT NULL");

            // Gerbang penyerahan, penjaga penyelesaian order, riwayat per order.
            builder.HasIndex(x => x.LabOrderId)
                .HasDatabaseName("IX_LabResultCorrectionRequest_LabOrderId");

            // Daftar Koreksi Menunggu dan kartu Beranda.
            builder.HasIndex(x => new { x.Discipline, x.RequestStatus, x.ProposedAt })
                .HasDatabaseName("IX_LabResultCorrectionRequest_Queue");

            // Kueri per rentang tanggal keputusan (AC-424, LAB-DEC-348).
            builder.HasIndex(x => new { x.RequestStatus, x.DecidedAt })
                .HasDatabaseName("IX_LabResultCorrectionRequest_Decided");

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

            builder.HasOne(x => x.Reason)
                .WithMany()
                .HasForeignKey(x => x.ReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.SelfApprovalExceptionReason)
                .WithMany()
                .HasForeignKey(x => x.SelfApprovalExceptionReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProposedBy*/DecidedBy* (akun, jabatan, penunjukan) sengaja tanpa FK
            // (REG-ACTOR-FK; jabatan dan penunjukan milik Human Resource).
        }
    }
}
