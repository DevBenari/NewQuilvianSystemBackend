using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.MedicalFeeManagement.FeeCalculation
{
    /// <summary>
    /// Konfigurasi EF Core riwayat keputusan review dokter (MdfServiceFeeReviewEvent, append-only).
    /// </summary>
    public class MdfServiceFeeReviewEventConfiguration : IEntityTypeConfiguration<MdfServiceFeeReviewEvent>
    {
        public void Configure(EntityTypeBuilder<MdfServiceFeeReviewEvent> builder)
        {
            builder.ToTable("MdfServiceFeeReviewEvent", "public", table =>
            {
                table.HasCheckConstraint("CK_MdfServiceFeeReviewEvent_EventType",
                    "\"EventType\" IN ('Requested','VersionCreated','Superseded','Approved','Disputed','DisputeRejected','DisputeCorrected','Exempted')");
                table.HasCheckConstraint("CK_MdfServiceFeeReviewEvent_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReviewId).IsRequired();
            builder.Property(x => x.PeriodId).IsRequired();
            builder.Property(x => x.PayeeType).HasMaxLength(30).IsRequired();
            builder.Property(x => x.PayeeReferenceId).IsRequired();
            builder.Property(x => x.VersionNo).IsRequired();
            builder.Property(x => x.EventType).HasMaxLength(30).IsRequired();
            builder.Property(x => x.OccurredAt).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(1000);

            builder.HasIndex(x => new { x.ReviewId, x.OccurredAt })
                .HasDatabaseName("IX_MdfServiceFeeReviewEvent_Review");

            builder.HasIndex(x => new { x.PeriodId, x.PayeeType, x.PayeeReferenceId, x.OccurredAt })
                .HasDatabaseName("IX_MdfServiceFeeReviewEvent_Payee");

            builder.HasOne(x => x.Review)
                .WithMany(x => x.Events)
                .HasForeignKey(x => x.ReviewId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
