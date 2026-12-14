using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.MedicalFeeManagement.FeeCalculation
{
    /// <summary>
    /// Konfigurasi EF Core review (ACC) dokter per versi draf (MdfServiceFeeReview).
    /// </summary>
    public class MdfServiceFeeReviewConfiguration : IEntityTypeConfiguration<MdfServiceFeeReview>
    {
        public void Configure(EntityTypeBuilder<MdfServiceFeeReview> builder)
        {
            builder.ToTable("MdfServiceFeeReview", "public", table =>
            {
                table.HasCheckConstraint("CK_MdfServiceFeeReview_Status",
                    "\"Status\" IN ('PendingReview','Approved','Disputed','Exempted','Superseded')");
                table.HasCheckConstraint("CK_MdfServiceFeeReview_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
                table.HasCheckConstraint("CK_MdfServiceFeeReview_VersionNo", "\"VersionNo\" >= 1");
                table.HasCheckConstraint("CK_MdfServiceFeeReview_FinalAmount", "\"FinalAmount\" = \"GrossAmount\" + \"AdjustmentAmount\"");
                table.HasCheckConstraint("CK_MdfServiceFeeReview_Current", "NOT (\"IsCurrent\" AND \"Status\" = 'Superseded')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PeriodId).IsRequired();
            builder.Property(x => x.PayeeType).HasMaxLength(30).IsRequired();
            builder.Property(x => x.PayeeReferenceId).IsRequired();
            builder.Property(x => x.VersionNo).IsRequired().HasDefaultValue(1);
            builder.Property(x => x.ContentHash).HasMaxLength(64).IsRequired();
            builder.Property(x => x.GrossAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.AdjustmentAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.FinalAmount).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(30).IsRequired().HasDefaultValue(MdfReviewStatuses.PendingReview);
            builder.Property(x => x.IsCurrent).IsRequired().HasDefaultValue(true);
            builder.Property(x => x.RequestedAt).IsRequired();
            builder.Property(x => x.DecisionReason).HasMaxLength(1000);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            // Satu nomor versi per penerima per periode (di antara baris aktif).
            builder.HasIndex(x => new { x.PeriodId, x.PayeeType, x.PayeeReferenceId, x.VersionNo })
                .IsUnique()
                .HasDatabaseName("UX_MdfServiceFeeReview_Payee_Version")
                .HasFilter("\"IsDelete\" = false");

            // Hanya satu versi terbaru per penerima per periode.
            builder.HasIndex(x => new { x.PeriodId, x.PayeeType, x.PayeeReferenceId })
                .IsUnique()
                .HasDatabaseName("UX_MdfServiceFeeReview_Payee_Current")
                .HasFilter("\"IsCurrent\" = true AND \"IsDelete\" = false");

            // Monitoring: daftar review per periode dan status.
            builder.HasIndex(x => new { x.PeriodId, x.Status, x.IsCurrent })
                .HasDatabaseName("IX_MdfServiceFeeReview_Period_Status");

            // Portal dokter: review milik satu penerima.
            builder.HasIndex(x => new { x.PayeeType, x.PayeeReferenceId, x.IsCurrent })
                .HasDatabaseName("IX_MdfServiceFeeReview_Payee");

            builder.HasOne(x => x.Period)
                .WithMany()
                .HasForeignKey(x => x.PeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
